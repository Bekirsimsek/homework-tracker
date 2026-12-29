using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace HomeworkTracker
{
    internal sealed class AccountException : Exception
    {
        public string TurkishMessage { get; }

        // Creates an account error that has the same message in Turkish and in English.
        public AccountException(string turkishMessage, string englishMessage)
            : base(englishMessage)
        {
            TurkishMessage = turkishMessage;
        }
    }

    internal sealed class UserAccount
    {
        public int Id { get; }
        public string Username { get; }
        public string FullName { get; }
        public string Role { get; }
        public bool IsActive { get; }

        // Creates a user object with the id, username, full name, role and active state.
        public UserAccount(int id, string username, string fullName, string role, bool isActive)
        {
            Id = id;
            Username = username;
            FullName = fullName;
            Role = role;
            IsActive = isActive;
        }
    }

    internal static class AccountService
    {
        // Keep the existing database role values to preserve all class and assignment relations.
        public const string AdminRole = "Admin";
        public const string TeacherRole = "Ogretmen";
        public const string StudentRole = "Ogrenci";
        public const int MinimumManagedPasswordLength = 12;

        // Returns true when there is no administrator yet, so the first admin must be created.
        public static bool NeedsAdminSetup()
        {
            using (var connection = Database.OpenConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT COUNT(*) FROM Kullanicilar WHERE Rol = @role;";
                command.Parameters.AddWithValue("@role", AdminRole);
                return Convert.ToInt64(command.ExecuteScalar()) == 0;
            }
        }

        // Checks the username and password and returns the user, or null when the login is wrong.
        public static UserAccount Authenticate(string username, string password)
        {
            using (var connection = Database.OpenConnection())
            {
                UserAccount account;
                string legacyPassword;
                string passwordHash;
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"SELECT Id, KullaniciAdi, AdSoyad, Rol, IsActive, Sifre, PasswordHash
                        FROM Kullanicilar WHERE KullaniciAdi = @username;";
                    command.Parameters.AddWithValue("@username", username);
                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read()) return null;
                        account = ReadAccount(reader);
                        legacyPassword = reader.GetString(5);
                        passwordHash = reader.IsDBNull(6) ? null : reader.GetString(6);
                    }
                }

                if (!account.IsActive || !IsKnownRole(account.Role))
                    return null;

                if (passwordHash != null)
                    return PasswordService.Verify(password, passwordHash) ? account : null;

                // Existing accounts keep their passwords. Upgrade only after a successful sign-in.
                // An administrator must always have a hashed password.
                if (account.Role == AdminRole || !string.Equals(password, legacyPassword, StringComparison.Ordinal))
                    return null;

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"UPDATE Kullanicilar SET Sifre = '', PasswordHash = @hash
                        WHERE Id = @id AND IsActive = 1 AND Rol = @role
                        AND PasswordHash IS NULL AND Sifre = @legacy;";
                    command.Parameters.AddWithValue("@hash", PasswordService.Hash(password));
                    command.Parameters.AddWithValue("@id", account.Id);
                    command.Parameters.AddWithValue("@role", account.Role);
                    command.Parameters.AddWithValue("@legacy", legacyPassword);
                    return command.ExecuteNonQuery() == 1 ? account : null;
                }
            }
        }

        // Creates the first administrator account. It only works when no admin exists yet.
        public static void CreateFirstAdmin(string fullName, string username, string password)
        {
            ValidateIdentity(fullName, username);
            ValidatePassword(password);
            string hash = PasswordService.Hash(password);

            using (var connection = Database.OpenConnection())
            using (var transaction = connection.BeginTransaction())
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "SELECT COUNT(*) FROM Kullanicilar WHERE Rol = @role;";
                command.Parameters.AddWithValue("@role", AdminRole);
                if (Convert.ToInt64(command.ExecuteScalar()) != 0)
                    throw new AccountException("Yönetici hesabı zaten oluşturulmuş.", "An administrator account already exists.");

                InsertAccount(connection, transaction, fullName, username, hash, AdminRole);
                transaction.Commit();
            }
        }

        // Returns all teacher and student accounts for the admin panel.
        public static List<UserAccount> GetManagedAccounts(int adminId)
        {
            using (var connection = Database.OpenConnection())
            using (var transaction = connection.BeginTransaction())
            using (var command = connection.CreateCommand())
            {
                RequireAdmin(connection, transaction, adminId);
                command.Transaction = transaction;
                command.CommandText = @"SELECT Id, KullaniciAdi, AdSoyad, Rol, IsActive
                    FROM Kullanicilar WHERE Rol IN ('Ogretmen', 'Ogrenci') ORDER BY AdSoyad, Id;";
                var accounts = new List<UserAccount>();
                using (var reader = command.ExecuteReader())
                    while (reader.Read()) accounts.Add(ReadAccount(reader));
                transaction.Commit();
                return accounts;
            }
        }

        // Lets an admin create a new teacher or student account.
        public static void CreateAccount(int adminId, string fullName, string username, string password, string role)
        {
            if (role != TeacherRole && role != StudentRole)
                throw new AccountException("Geçersiz kullanıcı rolü.", "Invalid account role.");
            ValidateIdentity(fullName, username);
            ValidatePassword(password);
            string hash = PasswordService.Hash(password);
            using (var connection = Database.OpenConnection())
            using (var transaction = connection.BeginTransaction())
            {
                RequireAdmin(connection, transaction, adminId);
                InsertAccount(connection, transaction, fullName, username, hash, role);
                transaction.Commit();
            }
        }

        // Lets an admin change the full name and username of an account.
        public static void UpdateAccount(int adminId, int accountId, string fullName, string username)
        {
            ValidateIdentity(fullName, username);
            ExecuteManagedUpdate(adminId, accountId,
                "AdSoyad = @name, KullaniciAdi = @username",
                command =>
                {
                    command.Parameters.AddWithValue("@name", fullName.Trim());
                    command.Parameters.AddWithValue("@username", username.Trim());
                });
        }

        // Lets an admin give an account a new password.
        public static void ResetPassword(int adminId, int accountId, string password)
        {
            ValidatePassword(password);
            string hash = PasswordService.Hash(password);
            ExecuteManagedUpdate(adminId, accountId, "Sifre = '', PasswordHash = @hash",
                command => command.Parameters.AddWithValue("@hash", hash));
        }

        // Lets an admin turn an account on or off. A turned-off account cannot sign in.
        public static void SetActive(int adminId, int accountId, bool active)
        {
            ExecuteManagedUpdate(adminId, accountId, "IsActive = @active",
                command => command.Parameters.AddWithValue("@active", active ? 1 : 0));
        }

        // Runs one admin change on an account inside a transaction, after checking the admin.
        private static void ExecuteManagedUpdate(int adminId, int accountId, string update, Action<SqliteCommand> bind)
        {
            using (var connection = Database.OpenConnection())
            using (var transaction = connection.BeginTransaction())
            using (var command = connection.CreateCommand())
            {
                RequireAdmin(connection, transaction, adminId);
                command.Transaction = transaction;
                // The assignment is supplied only by the fixed, internal callers above.
                command.CommandText = "UPDATE Kullanicilar SET " + update +
                    " WHERE Id = @id AND Rol IN ('Ogretmen', 'Ogrenci');";
                command.Parameters.AddWithValue("@id", accountId);
                bind(command);
                if (command.ExecuteNonQuery() != 1)
                    throw new AccountException("Kullanıcı bulunamadı.", "Account not found.");
                transaction.Commit();
            }
        }

        // Saves a new account row with a hashed password.
        private static void InsertAccount(SqliteConnection connection, SqliteTransaction transaction,
            string fullName, string username, string passwordHash, string role)
        {
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = @"INSERT INTO Kullanicilar
                    (AdSoyad, KullaniciAdi, Sifre, PasswordHash, Rol, IsActive)
                    VALUES (@name, @username, '', @hash, @role, 1);";
                command.Parameters.AddWithValue("@name", fullName.Trim());
                command.Parameters.AddWithValue("@username", username.Trim());
                command.Parameters.AddWithValue("@hash", passwordHash);
                command.Parameters.AddWithValue("@role", role);
                command.ExecuteNonQuery();
            }
        }

        // Stops the action with an error if the user is not an active administrator.
        private static void RequireAdmin(SqliteConnection connection, SqliteTransaction transaction, int adminId)
        {
            RequireActiveRole(connection, transaction, adminId, AdminRole,
                "Bu işlem için yönetici yetkisi gerekir.", "Administrator authorization is required.");
        }

        // Stops the action with an error if the user is not an active teacher.
        internal static void RequireTeacher(SqliteConnection connection, SqliteTransaction transaction, int teacherId)
        {
            RequireActiveRole(connection, transaction, teacherId, TeacherRole,
                "Bu işlem için aktif bir öğretmen hesabı gerekir.", "An active teacher account is required.");
        }

        // Checks in the database that the user exists, is active and has the given role.
        private static void RequireActiveRole(SqliteConnection connection, SqliteTransaction transaction,
            int userId, string role, string turkishMessage, string englishMessage)
        {
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "SELECT COUNT(*) FROM Kullanicilar WHERE Id = @id AND Rol = @role AND IsActive = 1;";
                command.Parameters.AddWithValue("@id", userId);
                command.Parameters.AddWithValue("@role", role);
                if (Convert.ToInt64(command.ExecuteScalar()) != 1)
                    throw new AccountException(turkishMessage, englishMessage);
            }
        }

        // Turns one database row into a UserAccount object.
        private static UserAccount ReadAccount(SqliteDataReader reader)
        {
            return new UserAccount(reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
                reader.GetString(3), reader.GetInt32(4) == 1);
        }

        // Returns true when the role is teacher or student.
        private static bool IsKnownRole(string role)
        {
            return role == AdminRole || role == TeacherRole || role == StudentRole;
        }

        // Checks that the full name and username have 1 to 100 characters.
        private static void ValidateIdentity(string fullName, string username)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username)
                || fullName.Trim().Length > 100 || username.Trim().Length > 100)
                throw new AccountException("Ad soyad ve kullanıcı adı 1–100 karakter olmalıdır.",
                    "Full name and username must contain 1–100 characters.");
        }

        // Checks that a new password is at least 12 characters long.
        private static void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < MinimumManagedPasswordLength || password.Length > 100)
                throw new AccountException("Şifre 12–100 karakter olmalıdır.", "Password must contain 12–100 characters.");
        }
    }
}
