using System;
using System.Collections.Generic;
using System.Globalization;

namespace HomeworkTracker
{
    internal class AssignmentReport
    {
        public string Title { get; set; }

        public string ClassName { get; set; }

        public long SubmissionCount { get; set; }

        public double? AverageGrade { get; set; }
    }

    internal class TeacherReport
    {
        public long TotalAssignments { get; set; }

        public long StartedAssignments { get; set; }

        public long TotalSubmissions { get; set; }

        public long GradedSubmissions { get; set; }

        public long TotalGrades { get; set; }

        public long ExpectedSubmissions { get; set; }

        public long UngradedSubmissions
        {
            get
            {
                return TotalSubmissions - GradedSubmissions;
            }
        }

        public long MissingSubmissions
        {
            get
            {
                return Math.Max(
                    0,
                    ExpectedSubmissions - TotalSubmissions);
            }
        }

        public double? AverageGrade
        {
            get
            {
                return GradedSubmissions == 0
                    ? (double?)null
                    : (double)TotalGrades / GradedSubmissions;
            }
        }

        public List<AssignmentReport> Assignments { get; }
            = new List<AssignmentReport>();

        public long[] GradeDistribution { get; }
            = new long[6];
    }

    internal static class ReportService
    {
        // Collects the numbers for the teacher's reports: counts, averages and grade groups.
        public static TeacherReport Load(
            int teacherId,
            long classId = 0)
        {
            var report = new TeacherReport();

            using (var connection = Database.OpenConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    SELECT COUNT(*)

                    FROM OdevTanimlari a

                    INNER JOIN Classes c
                        ON c.Id = a.ClassId
                        AND c.TeacherId = a.OgretmenId

                    WHERE a.OgretmenId = @teacherId

                    AND (@classId = 0
                        OR a.ClassId = @classId);";

                command.Parameters.AddWithValue(
                    "@teacherId", teacherId);

                command.Parameters.AddWithValue(
                    "@classId", classId);

                report.TotalAssignments =
                    Convert.ToInt64(command.ExecuteScalar());

                command.CommandText = @"
                    SELECT
                        a.Baslik AS Title,
                        c.Name AS ClassName,
                        COUNT(s.Id) AS SubmissionCount,
                        COUNT(s.Puan) AS GradedCount,
                        COALESCE(SUM(s.Puan), 0) AS TotalGrades,
                        AVG(s.Puan) AS AverageGrade,

                        (
                            SELECT COUNT(*)

                            FROM ClassStudents m

                            INNER JOIN Kullanicilar u
                                ON u.Id = m.StudentId
                                AND u.Rol = 'Ogrenci'

                            WHERE m.ClassId = a.ClassId

                            AND (
                                m.JoinedAt <= a.BitisTarihi

                                OR EXISTS (
                                    SELECT 1
                                    FROM Odevler h
                                    WHERE h.OdevTanimId = a.Id
                                    AND h.OgrenciId = m.StudentId
                                )
                            )
                        ) AS ExpectedCount,

                        SUM(CASE WHEN s.Puan BETWEEN 0 AND 49
                            THEN 1 ELSE 0 END),

                        SUM(CASE WHEN s.Puan BETWEEN 50 AND 59
                            THEN 1 ELSE 0 END),

                        SUM(CASE WHEN s.Puan BETWEEN 60 AND 69
                            THEN 1 ELSE 0 END),

                        SUM(CASE WHEN s.Puan BETWEEN 70 AND 79
                            THEN 1 ELSE 0 END),

                        SUM(CASE WHEN s.Puan BETWEEN 80 AND 89
                            THEN 1 ELSE 0 END),

                        SUM(CASE WHEN s.Puan BETWEEN 90 AND 100
                            THEN 1 ELSE 0 END)

                    FROM OdevTanimlari a

                    INNER JOIN Classes c
                        ON c.Id = a.ClassId
                        AND c.TeacherId = a.OgretmenId

                    LEFT JOIN Odevler s
                        ON s.OdevTanimId = a.Id

                        AND EXISTS (
                            SELECT 1

                            FROM ClassStudents m

                            INNER JOIN Kullanicilar u
                                ON u.Id = m.StudentId
                                AND u.Rol = 'Ogrenci'

                            WHERE m.ClassId = a.ClassId
                            AND m.StudentId = s.OgrenciId
                        )

                    WHERE a.OgretmenId = @teacherId

                        AND (
                            @classId = 0
                            OR a.ClassId = @classId
                        )

                        AND a.BaslangicTarihi <= @currentTime

                    GROUP BY
                        a.Id,
                        a.Baslik,
                        a.ClassId,
                        c.Name,
                        a.BitisTarihi

                    ORDER BY c.Name, a.Id;";

                command.Parameters.AddWithValue(
                    "@currentTime",
                    DateTime.Now.ToString(
                        "yyyy-MM-dd HH:mm:ss",
                        CultureInfo.InvariantCulture));

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        report.StartedAssignments++;

                        long submissionCount =
                            reader.GetInt64(2);

                        long gradedCount =
                            reader.GetInt64(3);

                        report.TotalSubmissions +=
                            submissionCount;

                        report.GradedSubmissions +=
                            gradedCount;

                        report.TotalGrades +=
                            reader.GetInt64(4);

                        report.ExpectedSubmissions +=
                            reader.GetInt64(6);

                        report.Assignments.Add(
                            new AssignmentReport
                            {
                                Title = reader.GetString(0),

                                ClassName = reader.GetString(1),

                                SubmissionCount = submissionCount,

                                AverageGrade = reader.IsDBNull(5)
                                    ? (double?)null
                                    : reader.GetDouble(5)
                            });

                        for (int i = 0; i < 6; i++)
                        {
                            report.GradeDistribution[i] +=
                                reader.GetInt64(7 + i);
                        }
                    }
                }
            }

            return report;
        }
    }
}