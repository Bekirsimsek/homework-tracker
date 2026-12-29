using Microsoft.Data.Sqlite;
using System.Collections.Generic;

namespace HomeworkTracker
{
    internal static class AccountMigration
    {
        // Adds missing account columns and the unique student-number index without replacing old rows.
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
                // NULL preserves legacy students until an administrator enters the real number.
                if (!columns.Contains("StudentNumber"))
                {
                    command.CommandText = @"ALTER TABLE Kullanicilar ADD COLUMN StudentNumber TEXT
                        COLLATE NOCASE CHECK (StudentNumber IS NULL OR
                            (Rol = 'Ogrenci' AND length(StudentNumber) BETWEEN 1 AND 32
                             AND StudentNumber GLOB '[A-Za-z0-9]*'
                             AND StudentNumber NOT GLOB '*[^A-Za-z0-9-]*'));";
                    command.ExecuteNonQuery();
                }
                command.CommandText = @"CREATE UNIQUE INDEX IF NOT EXISTS UX_Users_StudentNumber
                    ON Kullanicilar(StudentNumber COLLATE NOCASE)
                    WHERE StudentNumber IS NOT NULL;";
                command.ExecuteNonQuery();
                transaction.Commit();
            }
        }
    }
}
