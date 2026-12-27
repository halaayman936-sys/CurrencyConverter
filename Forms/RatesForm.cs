using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class RatesForm : Form
    {
        private ComboBox cmbDate;
        private Button btnImport;
        private DataGridView grid;
        private Label lblInfo;
        private bool _updating;

        private static readonly CultureInfo EnglishCulture =
            CultureInfo.InvariantCulture;

        public RatesForm()
        {
            BuildUi();

            var errors = AppState.EnsureLoaded();

            RefreshDates(null);

            if (errors.Count > 0)
                Ui.Show(
                    string.Join(Environment.NewLine, errors),
                    "أسعار العملات",
                    MessageBoxIcon.Warning
                );
        }

        private void BuildUi()
        {
            Font = new Font("Segoe UI", 11F);
            BackColor = Color.White;
            RightToLeft = RightToLeft.Yes;

            var lblTitle = new Label
            {
                Text = "أسعار العملات اليومية",
                Font = new Font("Segoe UI", 18F),
                Dock = DockStyle.Top,
                Height = 60,
                AutoSize = false,
                RightToLeft = RightToLeft.No,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 30, 0)
            };

            var top = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(30, 10, 30, 10)
            };

            var lblDate = new Label
            {
                Text = "التاريخ",
                Dock = DockStyle.Right,
                Width = 80,
                TextAlign = ContentAlignment.MiddleCenter
            };

            cmbDate = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Dock = DockStyle.Right,
                Width = 190,
                Margin = new Padding(8, 0, 8, 0),
                FormattingEnabled = true,
                RightToLeft = RightToLeft.No,
                FormatString = "dd-MM-yyyy"
            };

            cmbDate.Format += (s, e) =>
            {
                if (e.ListItem is DateTime)
                {
                    DateTime date = (DateTime)e.ListItem;
                    e.Value = date.ToString("dd-MM-yyyy", EnglishCulture);
                }
            };

            cmbDate.SelectedIndexChanged += (s, e) => ShowSelected();

            btnImport = new Button
            {
                Text = "استيراد JSON",
                Dock = DockStyle.Left,
                Width = 160,
                BackColor = Color.FromArgb(31, 95, 155),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.Click += BtnImport_Click;

            top.Controls.Add(btnImport);
            top.Controls.Add(cmbDate);
            top.Controls.Add(lblDate);

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AllowUserToResizeColumns = false,
                AutoGenerateColumns = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(220, 226, 236),
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 42,
                RightToLeft = RightToLeft.No
            };

            grid.RowTemplate.Height = 36;

            var navy = Color.FromArgb(24, 54, 92);
            var selection = Color.FromArgb(214, 228, 247);

            grid.ColumnHeadersDefaultCellStyle.BackColor = navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = navy;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 11F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            grid.DefaultCellStyle.Font = new Font("Segoe UI", 12F);
            grid.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.SelectionBackColor = selection;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 244, 250);
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = selection;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Black;

            var rateCol = new DataGridViewTextBoxColumn
            {
                HeaderText = "لكل دولار",
                DataPropertyName = "Rate",
                FillWeight = 30,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            rateCol.DefaultCellStyle.Format = "0.0000";
            rateCol.DefaultCellStyle.FormatProvider = EnglishCulture;
            grid.Columns.Add(rateCol);

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "العملة",
                DataPropertyName = "Name",
                FillWeight = 45,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "الرمز",
                DataPropertyName = "Code",
                FillWeight = 25,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

            var gridHost = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(30, 5, 30, 10)
            };

            gridHost.Controls.Add(grid);

            var bottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 45,
                Padding = new Padding(0, 0, 30, 0)
            };

            lblInfo = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Right,
                TextAlign = ContentAlignment.MiddleCenter,
                RightToLeft = RightToLeft.No
            };

            bottom.Controls.Add(lblInfo);

            Controls.Add(gridHost);
            Controls.Add(bottom);
            Controls.Add(top);
            Controls.Add(lblTitle);
        }

        private void RefreshDates(DateTime? keep)
        {
            var dates = AppState.Archive.Dates
                .OrderByDescending(d => d)
                .ToList();

            _updating = true;
            cmbDate.DataSource = null;
            cmbDate.DataSource = dates;
            _updating = false;

            if (dates.Count == 0)
            {
                grid.DataSource = null;
                lblInfo.Text = "لا توجد أسعار متاحة. استورد ملف JSON.";
                return;
            }

            if (keep.HasValue && dates.Contains(keep.Value))
                cmbDate.SelectedItem = keep.Value;
            else
                cmbDate.SelectedIndex = 0;

            ShowSelected();
        }

        private void ShowSelected()
        {
            if (_updating || !(cmbDate.SelectedItem is DateTime))
                return;

            DateTime date = (DateTime)cmbDate.SelectedItem;

            DailyRates day;

            if (!AppState.Archive.TryGet(date, out day))
            {
                grid.DataSource = null;
                lblInfo.Text = "لا توجد أسعار لهذا التاريخ.";
                return;
            }

            var rows = day.Rates.Select(r => new CurrencyRow
            {
                Code = r.Key,
                Name = CurrencyNames.GetArabic(r.Key),
                Rate = r.Value
            }).ToList();

            grid.DataSource = rows;

            grid.ClearSelection();
            grid.CurrentCell = null;

            lblInfo.Text =
                "\u200E" + rows.Count.ToString(EnglishCulture) +
                " :\u200Fعدد العملات";
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "اختر ملفات الأسعار";
                dlg.Filter = "JSON files (*.json)|*.json";
                dlg.Multiselect = true;

                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                DateTime? keep =
                    cmbDate.SelectedItem is DateTime
                    ? (DateTime?)cmbDate.SelectedItem
                    : null;

                var errors = AppState.Archive.LoadFiles(
                    AppState.Loader,
                    dlg.FileNames
                );

                RefreshDates(keep);

                int ok = dlg.FileNames.Length - errors.Count;

                if (errors.Count > 0)
                {
                    Ui.Show(
                        "تم استيراد " + ok.ToString(EnglishCulture) +
                        " ملف.\n\nفشل:\n" + string.Join("\n", errors),
                        "أسعار العملات",
                        MessageBoxIcon.Warning
                    );
                }
                else
                {
                    Ui.Show(
                        "تم استيراد " + ok.ToString(EnglishCulture) +
                        " ملف بنجاح.",
                        "أسعار العملات",
                        MessageBoxIcon.Information
                    );
                }
            }
        }
    }
}