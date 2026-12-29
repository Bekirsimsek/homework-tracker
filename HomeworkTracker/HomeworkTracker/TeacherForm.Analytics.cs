using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using MaterialSkin;
using MaterialSkin.Controls;

namespace HomeworkTracker
{
    public partial class TeacherForm
    {
        private TabPage tabAnalytics;
        private Panel analyticsPanel;
        private TableLayoutPanel analyticsLayout;
        private MaterialComboBox analyticsClassPicker;
        private bool loadingAnalyticsClasses;

        private readonly MaterialLabel[] analyticsTitles =
            new MaterialLabel[7];

        private readonly MaterialLabel[] summaryValues =
            new MaterialLabel[4];

        private Chart submissionChart;
        private Chart averageGradeChart;
        private Chart gradeDistributionChart;

        private Color AnalyticsPrimaryColor
        {
            get
            {
                return MaterialSkinManager.Instance
                    .ColorScheme.PrimaryColor;
            }
        }

        // Builds the analytics tab with the class picker, summary cards and charts.
        private void InitializeAnalyticsTab()
        {
            tabAnalytics = new TabPage
            {
                Name = "tabAnalytics",
                Text = "Analytics & Reports"
            };

            analyticsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true
            };

            analyticsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 2,
                RowCount = 4,
                Height = 650,
                Margin = new Padding(0)
            };
            analyticsLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 42));

            analyticsLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 58));

            analyticsLayout.RowStyles.Add(
      new RowStyle(SizeType.Absolute, 80));

            analyticsLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 90));

            analyticsLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 240));

            analyticsLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 240));

            // Create the four summary cards.
            var summaryLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0)
            };

            summaryLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            for (int i = 0; i < 4; i++)
            {
                summaryLayout.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 25));

                summaryValues[i] = new MaterialLabel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = false,
                    FontType = MaterialSkinManager.fontType.H6,
                    Text = "—"
                };

                MaterialCard card = CreateAnalyticsCard(
                    summaryValues[i], i, 24);

                card.Padding =
                    new Padding(12, 6, 12, 6);

                summaryLayout.Controls.Add(card, i, 0);
            }

            analyticsLayout.Controls.Add(summaryLayout, 0, 1);

            analyticsLayout.SetColumnSpan(summaryLayout, 2);

            // Create chart controls.
            submissionChart = CreateChart();
            averageGradeChart = CreateChart();
            gradeDistributionChart = CreateChart();

            MaterialCard submissionCard =
                CreateAnalyticsCard(submissionChart, 4, 28);

            MaterialCard distributionCard =
                CreateAnalyticsCard(
                    gradeDistributionChart, 5, 28);

            MaterialCard averageCard =
                CreateAnalyticsCard(
                    averageGradeChart, 6, 28);

            analyticsLayout.Controls.Add(
                submissionCard, 0, 2);

            analyticsLayout.Controls.Add(
                distributionCard, 1, 2);

            analyticsLayout.Controls.Add(
                averageCard, 0, 3);

            analyticsLayout.SetColumnSpan(averageCard, 2);


            analyticsClassPicker = new MaterialComboBox
            {
                Name = "analyticsClassPicker",
                Hint = Localization.SelectText("Sınıf", "Class"),
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0)
            };

            var filterCard = new MaterialCard
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(8),
                Padding = new Padding(12, 4, 12, 4)
            };

            filterCard.Controls.Add(analyticsClassPicker);

            analyticsLayout.Controls.Add(filterCard, 0, 0);
            analyticsLayout.SetColumnSpan(filterCard, 2);

            analyticsClassPicker.SelectedIndexChanged +=
                (sender, e) =>
                {
                    if (!loadingAnalyticsClasses &&
                        tabOgretmen.SelectedTab == tabAnalytics)
                    {
                        RefreshAnalytics();
                    }
                };

            analyticsPanel.Controls.Add(analyticsLayout);

            analyticsPanel.AutoScrollMinSize =
                new Size(0, analyticsLayout.Height);

            tabAnalytics.Controls.Add(analyticsPanel);

            tabOgretmen.TabPages.Add(tabAnalytics);

            // Refresh the report when the tab is selected.
            tabOgretmen.SelectedIndexChanged += (sender, e) =>
            {
                if (tabOgretmen.SelectedTab == tabAnalytics)
                {
                    RefreshAnalytics(true);
                }
            };
        }

        // Creates one card that holds a title and a value or a chart.
        private MaterialCard CreateAnalyticsCard(
            Control content,
            int titleIndex,
            int titleHeight)
        {
            var card = new MaterialCard
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(8),
                Padding = new Padding(12, 8, 12, 8)
            };

            analyticsTitles[titleIndex] = new MaterialLabel
            {
                Dock = DockStyle.Top,
                Height = titleHeight,
                AutoSize = false,

                FontType =
                    MaterialSkinManager.fontType.Subtitle1
            };

            card.Controls.Add(content);

            card.Controls.Add(
                analyticsTitles[titleIndex]);

            return card;
        }

        // Creates an empty chart with the shared style.
        private Chart CreateChart()
        {
            var chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Palette = ChartColorPalette.None,
                AntiAliasing = AntiAliasingStyles.All
            };

            var chartArea = new ChartArea("MainArea")
            {
                BackColor = Color.White
            };

            chartArea.AxisX.MajorGrid.Enabled = false;

            chartArea.AxisX.Interval = 1;

            chartArea.AxisX.LabelStyle.Font =
                new Font("Segoe UI", 9);

            chartArea.AxisY.LabelStyle.Font =
                new Font("Segoe UI", 9);

            chartArea.AxisY.Minimum = 0;

            chartArea.AxisY.MajorGrid.LineColor =
                Color.Gainsboro;

            chartArea.AxisX.LineColor = Color.LightGray;

            chartArea.AxisY.LineColor = Color.LightGray;

            chart.ChartAreas.Add(chartArea);

            return chart;
        }

        // Writes the texts of the analytics tab in the selected language.
        private void ApplyAnalyticsLanguage()
        {
            if (tabAnalytics == null)
                return;

            tabAnalytics.Text = Localization.SelectText(
                "Raporlar", "Analytics & Reports");

            analyticsTitles[0].Text = Localization.SelectText(
                "Toplam Ödev", "Total Assignments");

            analyticsTitles[1].Text = Localization.SelectText(
                "Toplam Teslim", "Total Submissions");

            analyticsTitles[2].Text = Localization.SelectText(
                "Puan Bekleyen", "Ungraded");

            analyticsTitles[3].Text = Localization.SelectText(
                "Puan Ortalaması", "Average Grade");

            analyticsTitles[4].Text = Localization.SelectText(
                "Teslim Durumu", "Submission Status");

            analyticsTitles[5].Text = Localization.SelectText(
                "Puan Dağılımı", "Grade Distribution");

            analyticsTitles[6].Text = Localization.SelectText(
                "Ödevlere Göre Ortalama",
                "Average Grade by Assignment");

            secSekmeler.Invalidate();

            if (tabOgretmen.SelectedTab == tabAnalytics)
            {
                RefreshAnalytics(true);
            }
        }

        // Loads the report numbers again and redraws the summary and the charts.
        private void RefreshAnalytics(bool refreshClasses = false)
        {
            try
            {
                if (refreshClasses ||
    analyticsClassPicker.DataSource == null)
                {
                    RefreshAnalyticsClasses();
                }

                TeacherReport report = ReportService.Load(
                    ogretmenId,
                    GetSelectedAnalyticsClassId());

                summaryValues[0].Text =
                    report.TotalAssignments.ToString();

                summaryValues[1].Text =
                    report.TotalSubmissions.ToString();

                summaryValues[2].Text =
                    report.UngradedSubmissions.ToString();

                summaryValues[3].Text =
                    report.AverageGrade.HasValue
                    ? report.AverageGrade.Value.ToString("F1")
                    : "—";

                PopulateSubmissionChart(report);

                PopulateGradeDistributionChart(report);

                PopulateAverageGradeChart(report);
            }
            catch (Exception ex)
            {
                foreach (var value in summaryValues)
                {
                    value.Text = "—";
                }

                ClearChart(submissionChart);
                ClearChart(gradeDistributionChart);
                ClearChart(averageGradeChart);

                MessageBox.Show(
                    Localization.SelectText(
                        "Rapor yüklenemedi: ",
                        "Report could not be loaded: ")
                    + ex.Message,
                    Localization.SelectText("Hata", "Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Removes all data from a chart.
        private void ClearChart(Chart chart)
        {
            chart.Series.Clear();
            chart.Titles.Clear();
            chart.Legends.Clear();
        }

        // Shows a "No data available" title in an empty chart.
        private void ShowEmptyChart(Chart chart)
        {
            chart.ChartAreas[0].AxisX.Enabled =
                AxisEnabled.False;

            chart.ChartAreas[0].AxisY.Enabled =
                AxisEnabled.False;

            chart.Titles.Add(new Title
            {
                Text = Localization.SelectText(
                    "Görüntülenecek veri yok",
                    "No data available"),

                ForeColor = Color.Gray,

                Font = new Font("Segoe UI", 10)
            });
        }

        // Draws the doughnut chart of submitted and missing work.
        private void PopulateSubmissionChart(TeacherReport report)
        {
            ClearChart(submissionChart);

            if (report.ExpectedSubmissions == 0)
            {
                ShowEmptyChart(submissionChart);
                return;
            }

            submissionChart.ChartAreas[0].AxisX.Enabled =
                AxisEnabled.Auto;

            submissionChart.ChartAreas[0].AxisY.Enabled =
                AxisEnabled.Auto;

            submissionChart.Legends.Add(
                new Legend("SubmissionStatus")
                {
                    Docking = Docking.Bottom,
                    Alignment = StringAlignment.Center,
                    Font = new Font("Segoe UI", 9)
                });

            var series = new Series("Submissions")
            {
                ChartType = SeriesChartType.Doughnut,
                Legend = "SubmissionStatus",
                ChartArea = "MainArea",
                IsValueShownAsLabel = false
            };

            double total = (double)report.TotalSubmissions
                           + report.MissingSubmissions;

            string submittedText =
                Localization.SelectText("Teslim Edildi", "Submitted");

            string missingText =
                Localization.SelectText("Teslim Edilmedi", "Not Submitted");

            int submittedIndex = series.Points.AddXY(
                submittedText, report.TotalSubmissions);

            int missingIndex = series.Points.AddXY(
                missingText, report.MissingSubmissions);

            var submittedPoint = series.Points[submittedIndex];
            var missingPoint = series.Points[missingIndex];

            submittedPoint.Color = Color.SeaGreen;
            missingPoint.Color = Color.Firebrick;

            submittedPoint.LegendText =
                $"{submittedText} ({report.TotalSubmissions})";

            missingPoint.LegendText =
                $"{missingText} ({report.MissingSubmissions})";

            submittedPoint.LabelForeColor = Color.White;
            missingPoint.LabelForeColor = Color.White;
            submittedPoint.Label = " ";
            missingPoint.Label = " ";

            if (report.TotalSubmissions > 0 && total > 0)
            {
                submittedPoint.Label =
                    (report.TotalSubmissions / total).ToString("P0");
            }

            if (report.MissingSubmissions > 0 && total > 0)
            {
                missingPoint.Label =
                    (report.MissingSubmissions / total).ToString("P0");
            }

            submittedPoint.ToolTip = submittedPoint.LegendText;
            missingPoint.ToolTip = missingPoint.LegendText;

            submissionChart.Series.Add(series);
        }

        // Draws the column chart that shows how many grades are in each range.
        private void PopulateGradeDistributionChart(
            TeacherReport report)
        {
            ClearChart(gradeDistributionChart);

            if (report.GradedSubmissions == 0)
            {
                ShowEmptyChart(gradeDistributionChart);
                return;
            }

            gradeDistributionChart.ChartAreas[0].AxisX.Enabled =
                AxisEnabled.True;

            gradeDistributionChart.ChartAreas[0].AxisY.Enabled =
                AxisEnabled.True;

            double maxCount = report.GradeDistribution.Max();

            double interval = Math.Max(
                1, Math.Ceiling(maxCount / 5.0));

            gradeDistributionChart.ChartAreas[0].AxisY.Interval =
                interval;

            gradeDistributionChart.ChartAreas[0].AxisY.Maximum =
                Math.Ceiling(maxCount / interval) * interval + interval;

            var series = new Series("GradeDistribution")
            {
                ChartType = SeriesChartType.Column,

                ChartArea = "MainArea",

                Color = AnalyticsPrimaryColor,

                IsValueShownAsLabel = true
            };

            string[] gradeRanges =
            {
                "0-49",
                "50-59",
                "60-69",
                "70-79",
                "80-89",
                "90-100"
            };

            for (int i = 0; i < gradeRanges.Length; i++)
            {
                series.Points.AddXY(
                    gradeRanges[i],
                    report.GradeDistribution[i]);
            }

            gradeDistributionChart.Series.Add(series);
        }

        // Draws the bar chart with the average grade of each assignment.
        private void PopulateAverageGradeChart(
            TeacherReport report)
        {
            ClearChart(averageGradeChart);

            var gradedAssignments = report.Assignments
                .Where(a => a.AverageGrade.HasValue)
                .ToList();

            int chartHeight = Math.Max(
                240,
                85 + gradedAssignments.Count * 30);

            analyticsLayout.RowStyles[3].Height =
                chartHeight;

            analyticsLayout.Height = 410 + chartHeight;

            analyticsPanel.AutoScrollMinSize =
                new Size(0, analyticsLayout.Height);

            if (gradedAssignments.Count == 0)
            {
                ShowEmptyChart(averageGradeChart);
                return;
            }

            averageGradeChart.ChartAreas[0].AxisX.Enabled =
                AxisEnabled.True;

            averageGradeChart.ChartAreas[0].AxisY.Enabled =
                AxisEnabled.True;

            averageGradeChart.ChartAreas[0].AxisY.Maximum =
                100;

            averageGradeChart.ChartAreas[0].AxisY.Interval =
                20;

            var series = new Series("AverageGrade")
            {
                ChartType = SeriesChartType.Bar,

                ChartArea = "MainArea",

                Color = AnalyticsPrimaryColor,

                IsValueShownAsLabel = true,

                LabelFormat = "0.0"
            };

            foreach (var assignment in gradedAssignments)
            {
                string fullTitle =
                    GetSelectedAnalyticsClassId() == 0
                    ? assignment.ClassName + " / " + assignment.Title
                    : assignment.Title;

                string title = fullTitle.Length > 28
                    ? fullTitle.Substring(0, 28) + "..."
                    : fullTitle;

                int index = series.Points.AddXY(
                    title, assignment.AverageGrade.Value);

                series.Points[index].ToolTip =
                    assignment.ClassName + " / " +
                    assignment.Title + ": " +
                    assignment.AverageGrade.Value.ToString("F1");
            }

            averageGradeChart.Series.Add(series);
        }
        // Runs when the teacher screen loads. It does nothing at the moment.
        private void HandleTeacherFormLoad(object sender, EventArgs e)
        {

        }

        // Returns the class chosen in the analytics tab, or 0 for all classes.
        private long GetSelectedAnalyticsClassId()
        {
            long classId;

            if (analyticsClassPicker != null &&
                long.TryParse(
                    Convert.ToString(
                        analyticsClassPicker.SelectedValue),
                    out classId))
            {
                return classId;
            }

            return 0;
        }


        // Fills the class picker of the analytics tab.
        private void RefreshAnalyticsClasses()
        {
            long selectedClassId =
                GetSelectedAnalyticsClassId();

            loadingAnalyticsClasses = true;

            try
            {
                DataTable options = new DataTable();

                options.Columns.Add("ClassId", typeof(long));
                options.Columns.Add("ClassName", typeof(string));

                options.Rows.Add(
                    0L,
                    Localization.SelectText("Tüm Sınıflar", "All Classes"));

                DataTable classes =
                    ClassService.GetClasses(ogretmenId);

                foreach (DataRow row in classes.Rows)
                {
                    options.Rows.Add(
                        Convert.ToInt64(row["ClassId"]),
                        Convert.ToString(row["ClassName"]));
                }

                analyticsClassPicker.Hint =
                    Localization.SelectText("Sınıf", "Class");

                analyticsClassPicker.DisplayMember = "ClassName";
                analyticsClassPicker.ValueMember = "ClassId";
                analyticsClassPicker.DataSource = options;

                analyticsClassPicker.SelectedValue = selectedClassId;

                if (analyticsClassPicker.SelectedIndex < 0)
                {
                    analyticsClassPicker.SelectedIndex = 0;
                }
            }
            finally
            {
                loadingAnalyticsClasses = false;
            }
        }

    }
}