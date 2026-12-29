using Microsoft.Data.Sqlite;
using System.Collections.Generic;

namespace HomeworkTracker
{
    internal static class AccountMigration
    {
        // Adds the IsActive and PasswordHash columns to the users table of an old database.
        public static void Apply(SqliteConnection connection)
        {
            using (var transaction = connection.BeginTransaction())
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "PRAGMA table_info(Kullanicilar);";
                var columns = new HashSet<string>();
                using (var reader = command.ExecuteReader())
                    while (reader.Read()) columns.Add(reader.GetString(1));

                if (!columns.Contains("IsActive"))
                {
                    command.CommandText = @"ALTER TABLE Kullanicilar
                        ADD COLUMN IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1));";
                    command.ExecuteNonQuery();
                }
                if (!columns.Contains("PasswordHash"))
                {
                    command.CommandText = "ALTER TABLE Kullanicilar ADD COLUMN PasswordHash TEXT;";
                    command.ExecuteNonQuery();
                }
                transaction.Commit();
            }
        }
    }
}
