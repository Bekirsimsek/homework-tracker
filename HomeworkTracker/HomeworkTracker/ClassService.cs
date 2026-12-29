using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace HomeworkTracker
{
    internal static class ClassService
    {
        // Returns the classes of a teacher with their student and assignment counts.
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

        // Creates a new class for a teacher. Returns true when it was saved.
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

        // Changes the name and description of a class.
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

        // Deletes a class when it has no assignments.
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

        // A student enrolled in several classes appears only once in the teacher's roster.
        // Keep inactive enrolled students visible so historical membership is not lost.
        public static DataTable GetTeacherStudents(int teacherId)
        {
            using (var connection = Database.OpenConnection())
            using (var transaction = connection.BeginTransaction())
            using (var command = connection.CreateCommand())
            {
                AccountService.RequireTeacher(connection, transaction, teacherId);
                command.Transaction = transaction;
                command.CommandText = @"
                    SELECT student.StudentNumber AS StudentNumber,
                           student.AdSoyad AS FullName,
                           student.KullaniciAdi AS Username,
                           COUNT(DISTINCT c.Id) AS ClassCount,
                           student.IsActive AS IsActive
                    FROM Classes c
                    INNER JOIN ClassStudents enrollment ON enrollment.ClassId = c.Id
                    INNER JOIN Kullanicilar student ON student.Id = enrollment.StudentId
                    WHERE c.TeacherId = @teacherId
                      AND student.Rol = @studentRole
                    GROUP BY student.Id, student.StudentNumber, student.AdSoyad, student.KullaniciAdi, student.IsActive
                    ORDER BY student.AdSoyad, student.Id;";
                command.Parameters.AddWithValue("@teacherId", teacherId);
                command.Parameters.AddWithValue("@studentRole", AccountService.StudentRole);

                var table = new DataTable();
                using (var reader = command.ExecuteReader())
                    table.Load(reader);
                transaction.Commit();
                return table;
            }
        }

        // Returns the students of one class.
        public static DataTable GetClassStudents(
            int teacherId,
            long classId)
        {
            return QueryForTeacher(teacherId, @"

                SELECT
                    u.Id AS StudentId,
                    u.StudentNumber AS StudentNumber,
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

                ORDER BY u.AdSoyad, u.Id;",

                command =>
                {
                    AddClassScope(
                        command, teacherId, classId);
                });
        }

        // Returns active students who are not in this class yet.
        public static DataTable GetAvailableStudents(
            int teacherId,
            long classId)
        {
            return QueryForTeacher(teacherId, @"

                SELECT
                    u.Id AS StudentId,
                    u.StudentNumber AS StudentNumber,
                    u.AdSoyad AS FullName,
                    u.KullaniciAdi AS Username

                FROM Classes c

                CROSS JOIN Kullanicilar u

                WHERE c.Id = @classId

                    AND c.TeacherId = @teacherId

                    AND u.Rol = 'Ogrenci'

                    AND u.IsActive = 1

                    AND NOT EXISTS (
                        SELECT 1
                        FROM ClassStudents m

                        WHERE m.ClassId = c.Id

                        AND m.StudentId = u.Id
                    )

                ORDER BY u.AdSoyad, u.Id;",

                command =>
                {
                    AddClassScope(
                        command, teacherId, classId);
                });
        }

        // One transaction for the whole selection. A stale, inactive or unauthorized
        // row aborts the batch; earlier inserts in the same batch are rolled back.
        public static int EnrollStudents(int teacherId, long classId, IEnumerable<long> studentIds)
        {
            if (studentIds == null) throw new ArgumentNullException(nameof(studentIds));
            var uniqueIds = new HashSet<long>(studentIds);
            if (uniqueIds.Count == 0) return 0;

            using (var connection = Database.OpenConnection())
            using (var transaction = connection.BeginTransaction())
            using (var command = connection.CreateCommand())
            {
                AccountService.RequireTeacher(connection, transaction, teacherId);
                command.Transaction = transaction;
                command.CommandText = @"
                    INSERT INTO ClassStudents (ClassId, StudentId)
                    SELECT c.Id, u.Id
                    FROM Classes c
                    CROSS JOIN Kullanicilar u
                    WHERE c.Id = @classId
                      AND c.TeacherId = @teacherId
                      AND u.Id = @studentId
                      AND u.Rol = 'Ogrenci'
                      AND u.IsActive = 1
                      AND NOT EXISTS (
                          SELECT 1 FROM ClassStudents m
                          WHERE m.ClassId = c.Id AND m.StudentId = u.Id
                      );";
                AddClassScope(command, teacherId, classId);
                var studentParameter = command.Parameters.AddWithValue("@studentId", 0L);
                foreach (long studentId in uniqueIds)
                {
                    studentParameter.Value = studentId;
                    if (command.ExecuteNonQuery() != 1)
                        throw new AccountException(
                            "Seçimde geçersiz, pasif veya zaten kayıtlı bir öğrenci var ya da sınıf size ait değil. Hiçbir öğrenci eklenmedi.",
                            "A student is invalid, inactive or already enrolled, or the class is not yours. No students were added.");
                }
                transaction.Commit();
                return uniqueIds.Count;
            }
        }

        // Removes a student from a class when they have no submission in it.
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

        // Search locally without SQL or DataView expression interpolation.
        public static DataTable FilterStudentRows(DataTable source, string searchText)
        {
            string search = (searchText ?? string.Empty).Trim();
            if (search.Length == 0) return source;

            var result = source.Clone();
            foreach (DataRow row in source.Rows)
            {
                if (Convert.ToString(row["StudentNumber"]).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    Convert.ToString(row["FullName"]).IndexOf(search, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    Convert.ToString(row["Username"]).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                    result.ImportRow(row);
            }
            return result;
        }

        // Checks that the class name is not empty and removes extra spaces.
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

        // Adds the teacher id and class id parameters to a command.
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

        private static DataTable QueryForTeacher(int teacherId, string sql, Action<SqliteCommand> configure)
        {
            using (var connection = Database.OpenConnection())
            using (var transaction = connection.BeginTransaction())
            using (var command = connection.CreateCommand())
            {
                AccountService.RequireTeacher(connection, transaction, teacherId);
                command.Transaction = transaction;
                command.CommandText = sql;
                configure(command);
                var table = new DataTable();
                using (var reader = command.ExecuteReader())
                    table.Load(reader);
                transaction.Commit();
                return table;
            }
        }

        // Runs a SELECT command and returns the result as a table.
        private static DataTable Query(
            string sql,
            Action<SqliteCommand> configure)
        {
            using (var connection = Database.OpenConnection())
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

        // Runs a command that changes data and returns true when one row changed.
        private static bool Execute(
            string sql,
            Action<SqliteCommand> configure)
        {
            using (var connection = Database.OpenConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = sql;

                configure(command);

                return command.ExecuteNonQuery() == 1;
            }
        }
    }
}
