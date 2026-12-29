using System;
using Microsoft.Data.Sqlite;

namespace HomeworkTracker
{
    internal static class ClassMigration
    {
        // Creates the class tables and moves old assignments into classes, all in one transaction.
        public static void Apply(SqliteConnection connection)
        {
            using (var transaction = connection.BeginTransaction())
            {
                CreateTables(connection, transaction);

                if (!HasClassId(connection, transaction))
                {
                    MigrateAssignments(connection, transaction);
                }

                CreateConstraints(connection, transaction);

                ValidateMigration(connection, transaction);

                transaction.Commit();
            }
        }

        // Creates the Classes and ClassStudents tables if they do not exist.
        private static void CreateTables(
            SqliteConnection connection,
            SqliteTransaction transaction)
        {
            Execute(connection, transaction, @"

                CREATE TABLE IF NOT EXISTS Classes (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,

                    TeacherId INTEGER NOT NULL
                        REFERENCES Kullanicilar(Id)
                        ON DELETE RESTRICT,

                    Name TEXT COLLATE NOCASE NOT NULL
                        CHECK (length(trim(Name)) > 0),

                    Description TEXT NOT NULL DEFAULT '',

                    UNIQUE (TeacherId, Name)
                );

                CREATE TABLE IF NOT EXISTS ClassStudents (
                    ClassId INTEGER NOT NULL
                        REFERENCES Classes(Id)
                        ON DELETE CASCADE,

                    StudentId INTEGER NOT NULL
                        REFERENCES Kullanicilar(Id)
                        ON DELETE RESTRICT,

                    JoinedAt TEXT NOT NULL
                        DEFAULT (datetime('now', 'localtime')),

                    PRIMARY KEY (ClassId, StudentId)
                );

                CREATE INDEX IF NOT EXISTS
                    IX_ClassStudents_StudentId
                    ON ClassStudents(StudentId, ClassId);
            ");
        }

        // Returns true when the assignments table already has a ClassId column.
        private static bool HasClassId(
            SqliteConnection connection,
            SqliteTransaction transaction)
        {
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;

                command.CommandText =
                    "PRAGMA table_info(OdevTanimlari);";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (reader.GetString(1) == "ClassId")
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        // Puts old assignments into a "General" class for each teacher.
        private static void MigrateAssignments(
            SqliteConnection connection,
            SqliteTransaction transaction)
        {
            Execute(connection, transaction, @"

                ALTER TABLE OdevTanimlari

                ADD COLUMN ClassId INTEGER
                    REFERENCES Classes(Id)
                    ON DELETE RESTRICT;


                INSERT INTO Classes
                    (TeacherId, Name, Description)

                SELECT DISTINCT
                    OgretmenId,
                    'General',
                    'Migrated existing assignments'

                FROM OdevTanimlari

                WHERE ClassId IS NULL;


                INSERT INTO ClassStudents
                    (ClassId, StudentId, JoinedAt)

                SELECT
                    c.Id,
                    u.Id,

                    MIN(
                        MIN(a.BaslangicTarihi),
                        datetime('now', 'localtime')
                    )

                FROM Classes c

                INNER JOIN OdevTanimlari a
                    ON a.OgretmenId = c.TeacherId
                    AND a.ClassId IS NULL

                CROSS JOIN Kullanicilar u

                WHERE c.Name = 'General'
                    AND u.Rol = 'Ogrenci'

                GROUP BY c.Id, u.Id;


                UPDATE OdevTanimlari

                SET ClassId = (
                    SELECT c.Id
                    FROM Classes c

                    WHERE c.TeacherId =
                        OdevTanimlari.OgretmenId

                    AND c.Name = 'General'
                )

                WHERE ClassId IS NULL;
            ");
        }

        // Adds indexes and triggers that keep class data correct.
        private static void CreateConstraints(
            SqliteConnection connection,
            SqliteTransaction transaction)
        {
            Execute(connection, transaction, @"

                CREATE INDEX IF NOT EXISTS
                    IX_Assignments_ClassId

                    ON OdevTanimlari(ClassId);


                CREATE TRIGGER IF NOT EXISTS
                    TR_Classes_ValidTeacher

                BEFORE INSERT ON Classes

                WHEN NOT EXISTS (
                    SELECT 1
                    FROM Kullanicilar

                    WHERE Id = NEW.TeacherId
                    AND Rol = 'Ogretmen'
                )

                BEGIN
                    SELECT RAISE(
                        ABORT, 'Invalid teacher'
                    );
                END;


                CREATE TRIGGER IF NOT EXISTS
                    TR_Classes_ImmutableTeacher

                BEFORE UPDATE OF TeacherId ON Classes

                WHEN NEW.TeacherId <> OLD.TeacherId

                BEGIN
                    SELECT RAISE(
                        ABORT,
                        'Class owner cannot be changed'
                    );
                END;


                CREATE TRIGGER IF NOT EXISTS
                    TR_ClassStudents_ValidStudent

                BEFORE INSERT ON ClassStudents

                WHEN NOT EXISTS (
                    SELECT 1
                    FROM Kullanicilar

                    WHERE Id = NEW.StudentId
                    AND Rol = 'Ogrenci'
                )

                BEGIN
                    SELECT RAISE(
                        ABORT, 'Invalid student'
                    );
                END;


                CREATE TRIGGER IF NOT EXISTS
                    TR_ClassStudents_ImmutableMembership

                BEFORE UPDATE OF
                    ClassId, StudentId ON ClassStudents

                WHEN NEW.ClassId <> OLD.ClassId
                    OR NEW.StudentId <> OLD.StudentId

                BEGIN
                    SELECT RAISE(
                        ABORT,
                        'Membership identity cannot be changed'
                    );
                END;


                CREATE TRIGGER IF NOT EXISTS
                    TR_ClassStudents_ProtectSubmissions

                BEFORE DELETE ON ClassStudents

                WHEN EXISTS (
                    SELECT 1
                    FROM Odevler s

                    INNER JOIN OdevTanimlari a
                        ON a.Id = s.OdevTanimId

                    WHERE a.ClassId = OLD.ClassId
                    AND s.OgrenciId = OLD.StudentId
                )

                BEGIN
                    SELECT RAISE(
                        ABORT,
                        'Student has existing class submissions'
                    );
                END;


                CREATE TRIGGER IF NOT EXISTS
                    TR_Assignments_ValidClass

                BEFORE INSERT ON OdevTanimlari

                WHEN NOT EXISTS (
                    SELECT 1
                    FROM Classes

                    WHERE Id = NEW.ClassId
                    AND TeacherId = NEW.OgretmenId
                )

                BEGIN
                    SELECT RAISE(
                        ABORT,
                        'Assignment requires a class owned by the teacher'
                    );
                END;


                CREATE TRIGGER IF NOT EXISTS
                    TR_Assignments_ImmutableClass

                BEFORE UPDATE OF
                    ClassId, OgretmenId ON OdevTanimlari

                WHEN NEW.ClassId IS NOT OLD.ClassId
                    OR NEW.OgretmenId IS NOT OLD.OgretmenId

                BEGIN
                    SELECT RAISE(
                        ABORT,
                        'Assignment class and teacher cannot be changed'
                    );
                END;


                CREATE TRIGGER IF NOT EXISTS
                    TR_Submissions_ValidMembership

                BEFORE INSERT ON Odevler

                WHEN NOT EXISTS (
                    SELECT 1
                    FROM OdevTanimlari a

                    INNER JOIN ClassStudents m
                        ON m.ClassId = a.ClassId

                    WHERE a.Id = NEW.OdevTanimId
                    AND m.StudentId = NEW.OgrenciId
                )

                BEGIN
                    SELECT RAISE(
                        ABORT,
                        'Student is not enrolled in the assignment class'
                    );
                END;
            ");
        }

        // Checks that every assignment now belongs to a class of its own teacher.
        private static void ValidateMigration(
            SqliteConnection connection,
            SqliteTransaction transaction)
        {
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;

                command.CommandText = @"

                    SELECT COUNT(*)

                    FROM OdevTanimlari a

                    LEFT JOIN Classes c
                        ON c.Id = a.ClassId

                    LEFT JOIN Kullanicilar u
                        ON u.Id = c.TeacherId

                    WHERE c.Id IS NULL

                        OR c.TeacherId <> a.OgretmenId

                        OR COALESCE(u.Rol, '') <> 'Ogretmen';
                ";

                long invalidAssignments =
                    Convert.ToInt64(command.ExecuteScalar());

                if (invalidAssignments > 0)
                {
                    throw new InvalidOperationException(
                        "Class migration validation failed."
                    );
                }
            }
        }

        // Runs one SQL command inside the migration transaction.
        private static void Execute(
            SqliteConnection connection,
            SqliteTransaction transaction,
            string sql)
        {
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;

                command.CommandText = sql;

                command.ExecuteNonQuery();
            }
        }
    }
}