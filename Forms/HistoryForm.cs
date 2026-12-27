using CurrencyConverter.Models;
using CurrencyConverter.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Charting = System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter.Forms
{
    public partial class HistoryForm : Form
    {
        private ComboBox cmbFromDate, cmbToDate;
        private ComboBox cmbCurrency;
        private Charting.Chart chart;
        private Charting.Series series;
        private Label lblInfo;

        public HistoryForm()
        {
            BuildUi();
            AppState.EnsureLoaded();

            var archive = AppState.Archive;
            if (archive.Count == 0)
            {
                lblInfo.Text = "لا توجد أسعار متاحة.\u200F";
                return;
            }

            List<DateTime> dates = archive.Dates.OrderBy(d => d).ToList();
            cmbFromDate.DataSource = dates.ToList();
            cmbToDate.DataSource = dates.ToList();
            cmbFromDate.SelectedIndex = 0;
            cmbToDate.SelectedIndex = dates.Count - 1;

            cmbCurrency.DataSource = archive.Latest.Rates.Keys
                .Where(c => c != "USD").OrderBy(c => c).ToList();
            if (cmbCurrency.Items.Contains("ILS")) cmbCurrency.SelectedItem = "ILS";

            ShowChart(false);
        }

        private void BuildUi()
        {
            Font = new Font("Segoe UI", 11F);
            BackColor = Color.White;
            RightToLeft = RightToLeft.Yes;
            AutoScroll = true;

            var title = new Label
            {
                Text = "التحليل التاريخي مقابل الدولار",
                Font = new Font("Segoe UI", 18F),
                Dock = DockStyle.Top,
                Height = 55,
                RightToLeft = RightToLeft.No,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 25, 0)
            };

            cmbFromDate = MakeCombo(145);
            cmbToDate = MakeCombo(145);
            cmbCurrency = MakeCombo(150);

            foreach (var cmb in new[] { cmbFromDate, cmbToDate })
            {
                cmb.FormattingEnabled = true;
                cmb.Format += (s, e) =>
                {
                    if (e.ListItem is DateTime)
                        e.Value = ((DateTime)e.ListItem)
                            .ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
                };
            }

            var btnShow = new Button
            {
                Text = "عرض الرسم",
                Size = new Size(150, 34),
                BackColor = Color.FromArgb(31, 95, 155),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.Right,
                Margin = new Padding(3, 3, 8, 3)
            };
            btnShow.FlatAppearance.BorderSize = 0;
            btnShow.Click += (s, e) => ShowChart(true);

            var top = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 95,
                ColumnCount = 5,
                RowCount = 2,
                Padding = new Padding(25, 0, 25, 0),
                RightToLeft = RightToLeft.Yes
            };
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165));
            top.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            top.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));

            top.Controls.Add(Lbl("من تاريخ"), 0, 0);
            top.Controls.Add(cmbFromDate, 1, 0);
            top.Controls.Add(Lbl("العملة"), 3, 0);
            top.Controls.Add(cmbCurrency, 4, 0);
            top.Controls.Add(Lbl("إلى تاريخ"), 0, 1);
            top.Controls.Add(cmbToDate, 1, 1);
            top.Controls.Add(btnShow, 4, 1);

            chart = new Charting.Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                RightToLeft = RightToLeft.No,
                BorderlineDashStyle = Charting.ChartDashStyle.Solid,
                BorderlineColor = Color.Gainsboro
            };

            var area = new Charting.ChartArea("main");
            area.BackColor = Color.White;

            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
            area.AxisX.MajorGrid.Enabled = false;

            area.AxisY.LabelStyle.Format = "0.00";
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 9F);
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            area.AxisY.IsStartedFromZero = false;

            chart.ChartAreas.Add(area);

            series = new Charting.Series("rate")
            {
                ChartType = Charting.SeriesChartType.Line,
                XValueType = Charting.ChartValueType.String,
                YValueType = Charting.ChartValueType.Double,
                BorderWidth = 3,
                Color = Color.FromArgb(31, 95, 155),
                MarkerStyle = Charting.MarkerStyle.Circle,
                MarkerSize = 8
            };
            chart.Series.Add(series);

            var chartHost = new Panel
            {
                Dock = DockStyle.Top,
                Height = 310,
                Padding = new Padding(25, 5, 25, 0)
            };
            chartHost.Controls.Add(chart);

            lblInfo = new Label
            {
                Dock = DockStyle.Top,
                Height = 45,
                RightToLeft = RightToLeft.No,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 25, 0)
            };

            Controls.Add(lblInfo);
            Controls.Add(chartHost);
            Controls.Add(top);
            Controls.Add(title);
        }

        private static Label Lbl(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0)
            };
        }

        private static ComboBox MakeCombo(int width)
        {
            var cmb = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = width,
                Anchor = AnchorStyles.Right,
                Margin = new Padding(3, 3, 8, 3),
                RightToLeft = RightToLeft.No,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 22
            };

            cmb.DrawItem += (s, e) =>
            {
                e.DrawBackground();
                if (e.Index >= 0)
                    TextRenderer.DrawText(
                        e.Graphics,
                        cmb.GetItemText(cmb.Items[e.Index]),
                        e.Font,
                        e.Bounds,
                        e.ForeColor,
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                e.DrawFocusRectangle();
            };

            return cmb;
        }

        private void ShowChart(bool showMessages)
        {
            series.Points.Clear();
            lblInfo.Text = "";

            string code = cmbCurrency.SelectedItem as string;
            if (code == null)
            {
                if (showMessages)
                    Ui.Show("لا توجد عملة للتحليل.", "التحليل التاريخي", MessageBoxIcon.Warning);
                return;
            }

            if (!(cmbFromDate.SelectedItem is DateTime) || !(cmbToDate.SelectedItem is DateTime))
            {
                if (showMessages)
                    Ui.Show("اختر تاريخ البداية وتاريخ النهاية.", "التحليل التاريخي", MessageBoxIcon.Warning);
                return;
            }

            DateTime from = (DateTime)cmbFromDate.SelectedItem;
            DateTime to = (DateTime)cmbToDate.SelectedItem;

            if (from.Date > to.Date)
            {
                if (showMessages)
                    Ui.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية.",
                        "التحليل التاريخي", MessageBoxIcon.Warning);
                return;
            }

            var points = HistoryAnalyzer.GetPoints(AppState.Archive, code, from, to);
            var inv = CultureInfo.InvariantCulture;

            if (points.Count == 0)
            {
                if (showMessages)
                    Ui.Show("لا توجد بيانات ضمن هذه الفترة.", "التحليل التاريخي", MessageBoxIcon.Information);
                lblInfo.Text = "لا توجد بيانات.\u200F";
                return;
            }

            List<string> xs = points.Select(p => p.Date.ToString("dd-MM", inv)).ToList();
            List<double> ys = points.Select(p => (double)p.Rate).ToList();
            series.Points.DataBindXY(xs, ys);

            var st = HistoryAnalyzer.Summarize(points);
            SetAxes((double)st.Min, (double)st.Max, points.Count);

            const string sep = "   |   ";
            lblInfo.Text =
                Part("المتوسط", st.Average.ToString("0.0000", inv)) + sep +
                Part("أعلى", st.Max.ToString("0.0000", inv)) + sep +
                Part("أدنى", st.Min.ToString("0.0000", inv)) + sep +
                Part("عدد الأيام", st.Count.ToString(inv));
        }

        private void SetAxes(double min, double max, int count)
        {
            var area = chart.ChartAreas[0];

            double raw = max == min ? 0.01 : Math.Max((max - min) / 3, 0.0001);
            double mag = Math.Pow(10, Math.Floor(Math.Log10(raw)));
            double n = raw / mag;
            double step = (n <= 1 ? 1 : n <= 2 ? 2 : n <= 5 ? 5 : 10) * mag;

            double low = Math.Floor(min / step) * step;
            double high = Math.Ceiling(max / step) * step;
            if (max == min) { low -= step; high += step; }

            area.AxisY.Minimum = Math.Round(low, 6);
            area.AxisY.Maximum = Math.Round(high, 6);
            area.AxisY.Interval = step;
            area.AxisY.LabelStyle.Format = step >= 0.01 ? "0.00" : "0.0000";

            area.AxisX.Minimum = 0.75;
            area.AxisX.Maximum = count + 0.25;
            area.AxisX.IntervalOffset = 0.25;
            area.AxisX.Interval = Math.Max(1, Math.Ceiling(count / 10.0));
        }

        private static string Part(string name, string value)
        {
            return "\u200E" + value + " :\u200F" + name;
        }
    }
}