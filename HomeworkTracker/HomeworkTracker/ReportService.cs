using System;
using System.Collections.Generic;
using System.Globalization;

namespace HomeworkTracker
{
    internal class AssignmentReport
    {
        public string Title { get; set; }

        public long SubmissionCount { get; set; }

        public double? AverageGrade { get; set; }
    }

    internal class TeacherReport
    {
        public long TotalAssignments { get; set; }

        public long StartedAssignments { get; set; }

        public long StudentCount { get; set; }

        public long TotalSubmissions { get; set; }

        public long GradedSubmissions { get; set; }

        public long TotalGrades { get; set; }

        public long UngradedSubmissions
        {
            get
            {
                return TotalSubmissions - GradedSubmissions;
            }
        }

        public long ExpectedSubmissions
        {
            get
            {
                return StartedAssignments * StudentCount;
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
        public static TeacherReport Load(int teacherId)
        {
            var report = new TeacherReport();

            using (var connection = Veritabani.BaglantiAc())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    SELECT
                        (SELECT COUNT(*)
                         FROM OdevTanimlari
                         WHERE OgretmenId = @teacherId),

                        (SELECT COUNT(*)
                         FROM Kullanicilar
                         WHERE Rol = 'Ogrenci');";

                command.Parameters.AddWithValue(
                    "@teacherId", teacherId);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        report.TotalAssignments =
                            reader.GetInt64(0);

                        report.StudentCount =
                            reader.GetInt64(1);
                    }
                }

                command.CommandText = @"
                    SELECT
                        a.Baslik AS Title,
                        COUNT(s.Id) AS SubmissionCount,
                        COUNT(s.Puan) AS GradedCount,
                        COALESCE(SUM(s.Puan), 0) AS TotalGrades,
                        AVG(s.Puan) AS AverageGrade,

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

                    LEFT JOIN Odevler s
                        ON s.OdevTanimId = a.Id
                        AND EXISTS (
                            SELECT 1
                            FROM Kullanicilar u
                            WHERE u.Id = s.OgrenciId
                            AND u.Rol = 'Ogrenci'
                        )

                    WHERE a.OgretmenId = @teacherId
                        AND a.BaslangicTarihi <= @currentTime

                    GROUP BY a.Id, a.Baslik

                    ORDER BY a.Id;";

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
                            reader.GetInt64(1);

                        long gradedCount =
                            reader.GetInt64(2);

                        report.TotalSubmissions +=
                            submissionCount;

                        report.GradedSubmissions +=
                            gradedCount;

                        report.TotalGrades +=
                            reader.GetInt64(3);

                        report.Assignments.Add(
                            new AssignmentReport
                            {
                                Title = reader.GetString(0),

                                SubmissionCount = submissionCount,

                                AverageGrade = reader.IsDBNull(4)
                                ? (double?)null
                                : reader.GetDouble(4)
                            });

                        for (int i = 0; i < 6; i++)
                        {
                            report.GradeDistribution[i] +=
                                reader.GetInt64(5 + i);
                        }
                    }
                }
            }

            return report;
        }
    }
}