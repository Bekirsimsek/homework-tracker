using System;
using System.Data;
using Microsoft.Data.Sqlite;

namespace HomeworkTracker
{
    internal static class ClassService
    {
        public static DataTable GetClasses(int teacherId)
        {
            return Query(@"

                SELECT
                    c.Id AS ClassId,
                    c.Name AS ClassName,
                    c.Description,

                    (
                        SELECT COUNT(*)
                        FROM ClassStudents m
                        WHERE m.ClassId = c.Id
                    ) AS StudentCount,

                    (
                        SELECT COUNT(*)
                        FROM OdevTanimlari a
                        WHERE a.ClassId = c.Id
                    ) AS AssignmentCount

                FROM Classes c

                WHERE c.TeacherId = @teacherId

                ORDER BY c.Name;",

                command =>
                {
                    command.Parameters.AddWithValue(
                        "@teacherId", teacherId);
                });
        }

        public static bool CreateClass(
            int teacherId,
            string name,
            string description)
        {
            name = ValidateClassName(name);

            description =
                (description ?? string.Empty).Trim();

            return Execute(@"

                INSERT INTO Classes
                    (TeacherId, Name, Description)

                SELECT
                    u.Id,
                    @name,
                    @description

                FROM Kullanicilar u

                WHERE u.Id = @teacherId
                    AND u.Rol = 'Ogretmen'

                    AND NOT EXISTS (
                        SELECT 1
                        FROM Classes c

                        WHERE c.TeacherId = @teacherId
                        AND c.Name = @name
                    );",

                command =>
                {
                    command.Parameters.AddWithValue(
                        "@teacherId", teacherId);

                    command.Parameters.AddWithValue(
                        "@name", name);

                    command.Parameters.AddWithValue(
                        "@description", description);
                });
        }

        public static bool UpdateClass(
            int teacherId,
            long classId,
            string name,
            string description)
        {
            name = ValidateClassName(name);

            description =
                (description ?? string.Empty).Trim();

            return Execute(@"

                UPDATE Classes

                SET Name = @name,
                    Description = @description

                WHERE Id = @classId
                    AND TeacherId = @teacherId

                    AND NOT EXISTS (
                        SELECT 1
                        FROM Classes c

                        WHERE c.TeacherId = @teacherId

                        AND c.Name = @name

                        AND c.Id <> @classId
                    );",

                command =>
                {
                    AddClassScope(
                        command, teacherId, classId);

                    command.Parameters.AddWithValue(
                        "@name", name);

                    command.Parameters.AddWithValue(
                        "@description", description);
                });
        }

        public static bool DeleteClass(
            int teacherId,
            long classId)
        {
            return Execute(@"

                DELETE FROM Classes

                WHERE Id = @classId

                    AND TeacherId = @teacherId

                    AND NOT EXISTS (
                        SELECT 1
                        FROM OdevTanimlari a

                        WHERE a.ClassId = @classId
                    );",

                command =>
                {
                    AddClassScope(
                        command, teacherId, classId);
                });
        }

        public static DataTable GetClassStudents(
            int teacherId,
            long classId)
        {
            return Query(@"

                SELECT
                    u.Id AS StudentId,
                    u.AdSoyad AS FullName,
                    u.KullaniciAdi AS Username,
                    m.JoinedAt

                FROM ClassStudents m

                INNER JOIN Classes c
                    ON c.Id = m.ClassId

                INNER JOIN Kullanicilar u
                    ON u.Id = m.StudentId

                WHERE c.Id = @classId

                    AND c.TeacherId = @teacherId

                    AND u.Rol = 'Ogrenci'

                ORDER BY u.AdSoyad;",

                command =>
                {
                    AddClassScope(
                        command, teacherId, classId);
                });
        }

        public static DataTable GetAvailableStudents(
            int teacherId,
            long classId)
        {
            return Query(@"

                SELECT
                    u.Id AS StudentId,
                    u.AdSoyad AS FullName,
                    u.KullaniciAdi AS Username

                FROM Classes c

                CROSS JOIN Kullanicilar u

                WHERE c.Id = @classId

                    AND c.TeacherId = @teacherId

                    AND u.Rol = 'Ogrenci'

                    AND NOT EXISTS (
                        SELECT 1
                        FROM ClassStudents m

                        WHERE m.ClassId = c.Id

                        AND m.StudentId = u.Id
                    )

                ORDER BY u.AdSoyad;",

                command =>
                {
                    AddClassScope(
                        command, teacherId, classId);
                });
        }

        public static bool EnrollStudent(
            int teacherId,
            long classId,
            long studentId)
        {
            return Execute(@"

                INSERT INTO ClassStudents
                    (ClassId, StudentId)

                SELECT c.Id, u.Id

                FROM Classes c

                CROSS JOIN Kullanicilar u

                WHERE c.Id = @classId

                    AND c.TeacherId = @teacherId

                    AND u.Id = @studentId

                    AND u.Rol = 'Ogrenci'

                    AND NOT EXISTS (
                        SELECT 1
                        FROM ClassStudents m

                        WHERE m.ClassId = c.Id

                        AND m.StudentId = u.Id
                    );",

                command =>
                {
                    AddClassScope(
                        command, teacherId, classId);

                    command.Parameters.AddWithValue(
                        "@studentId", studentId);
                });
        }

        public static bool RemoveStudent(
            int teacherId,
            long classId,
            long studentId)
        {
            return Execute(@"

                DELETE FROM ClassStudents

                WHERE ClassId = @classId

                    AND StudentId = @studentId

                    AND EXISTS (
                        SELECT 1
                        FROM Classes c

                        WHERE c.Id = @classId

                        AND c.TeacherId = @teacherId
                    )

                    AND NOT EXISTS (
                        SELECT 1
                        FROM Odevler s

                        INNER JOIN OdevTanimlari a
                            ON a.Id = s.OdevTanimId

                        WHERE a.ClassId = @classId

                        AND s.OgrenciId = @studentId
                    );",

                command =>
                {
                    AddClassScope(
                        command, teacherId, classId);

                    command.Parameters.AddWithValue(
                        "@studentId", studentId);
                });
        }

        private static string ValidateClassName(
            string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Class name cannot be empty."
                );
            }

            return name.Trim();
        }

        private static void AddClassScope(
            SqliteCommand command,
            int teacherId,
            long classId)
        {
            command.Parameters.AddWithValue(
                "@teacherId", teacherId);

            command.Parameters.AddWithValue(
                "@classId", classId);
        }

        private static DataTable Query(
            string sql,
            Action<SqliteCommand> configure)
        {
            using (var connection = Veritabani.OpenConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = sql;

                configure(command);

                using (var reader = command.ExecuteReader())
                {
                    var table = new DataTable();

                    table.Load(reader);

                    return table;
                }
            }
        }

        private static bool Execute(
            string sql,
            Action<SqliteCommand> configure)
        {
            using (var connection = Veritabani.OpenConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = sql;

                configure(command);

                return command.ExecuteNonQuery() == 1;
            }
        }
    }
}