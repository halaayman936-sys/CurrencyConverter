using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class ConverterForm : Form
    {
        private readonly ConverterService _service = new ConverterService();
        private DailyRates _day;
        private bool _busy;

        private ComboBox cmbFrom, cmbTo;
        private TextBox txtAmount, txtResult;
        private Label lblDate, lblRate;
        private Button btnSwap, btnConvert, btnFav;

        public ConverterForm() : this(null, null) { }

        public ConverterForm(string from, string to)
        {
            BuildUi();
            AppState.EnsureLoaded();
            _day = AppState.Archive.Latest;

            if (_day == null)
            {
                lblDate.Text = "لا توجد أسعار. افتح شاشة أسعار العملات واستورد ملفاً.";
                foreach (Control c in new Control[] { cmbFrom, cmbTo, txtAmount,
                         btnSwap, btnConvert, btnFav }) c.Enabled = false;
                return;
            }

            lblDate.Text = "\u200E" +
                _day.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) +
                " :\u200Fأحدث تاريخ للأسعار";

            var codes = _day.Rates.Keys.OrderBy(c => c).ToList();
            _busy = true;
            cmbFrom.DataSource = codes;
            cmbTo.DataSource = codes.ToList();
            cmbFrom.SelectedItem = from ?? "USD";
            cmbTo.SelectedItem = to ?? "ILS";
            _busy = false;

            Calculate(false);
        }

        private void BuildUi()
        {
            Font = new Font("Segoe UI", 11F);
            BackColor = Color.White;
            RightToLeft = RightToLeft.Yes;

            var title = new Label
            {
                Text = "تحويل العملات",
                Font = new Font("Segoe UI", 18F),
                Dock = DockStyle.Top,
                Height = 60,
                AutoSize = false,
                RightToLeft = RightToLeft.No,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 40, 0)
            };

            var dateHost = new Panel
            {
                Dock = DockStyle.Top,
                Height = 38,
                Padding = new Padding(0, 0, 40, 0)
            };
            lblDate = new Label
            {
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.No,
                TextAlign = ContentAlignment.MiddleRight
            };
            dateHost.Controls.Add(lblDate);

            cmbFrom = MakeCombo();
            cmbTo = MakeCombo();

            txtAmount = new TextBox
            {
                Text = "100",
                Font = new Font("Segoe UI", 13F),
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Right,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = new Padding(6, 0, 6, 0)
            };

            txtResult = new TextBox
            {
                ReadOnly = true,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 13F),
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Right,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = new Padding(6, 0, 6, 0)
            };

            btnSwap = MakeButton("⇅ تبديل العملات", 0);
            btnSwap.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnSwap.Margin = new Padding(6, 0, 6, 0);

            btnConvert = MakeButton("تحويل", 162);
            btnFav = MakeButton("★ إضافة للمفضلة", 214);

            lblRate = new Label
            {
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.No,
                TextAlign = ContentAlignment.TopCenter,
                Margin = new Padding(0),
                Padding = new Padding(0, 2, 0, 0)
            };

            cmbFrom.SelectedIndexChanged += (s, e) => Calculate(false);
            cmbTo.SelectedIndexChanged += (s, e) => Calculate(false);
            txtAmount.TextChanged += (s, e) => Calculate(false);
            btnSwap.Click += BtnSwap_Click;
            btnConvert.Click += (s, e) => Calculate(true);
            btnFav.Click += BtnFav_Click;

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.Yes,
                WrapContents = false,
                Margin = new Padding(0),
                Padding = new Padding(0, 0, 119, 0)
            };
            buttons.Controls.Add(btnFav);
            buttons.Controls.Add(btnConvert);

            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 520,
                ColumnCount = 2,
                RowCount = 7,
                RightToLeft = RightToLeft.Yes
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 6; i++)
                table.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            table.Controls.Add(MakeLabel("من عملة"), 0, 0);
            table.Controls.Add(cmbFrom, 1, 0);
            table.Controls.Add(MakeLabel("المبلغ"), 0, 1);
            table.Controls.Add(txtAmount, 1, 1);
            table.Controls.Add(btnSwap, 1, 2);
            table.Controls.Add(MakeLabel("إلى عملة"), 0, 3);
            table.Controls.Add(cmbTo, 1, 3);
            table.Controls.Add(MakeLabel("المبلغ بعد التحويل"), 0, 4);
            table.Controls.Add(txtResult, 1, 4);
            table.Controls.Add(buttons, 0, 5);
            table.SetColumnSpan(buttons, 2);
            table.Controls.Add(lblRate, 1, 6);

            var host = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 10, 40, 0)
            };
            host.Controls.Add(table);

            Controls.Add(host);
            Controls.Add(dateHost);
            Controls.Add(title);
        }

        private static Label MakeLabel(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            };
        }

        private static ComboBox MakeCombo()
        {
            var cmb = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 13F),
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = new Padding(6, 0, 6, 0),
                RightToLeft = RightToLeft.No,          
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 24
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

        private static Button MakeButton(string text, int width)
        {
            var b = new Button
            {
                Text = text,
                Height = 32,
                BackColor = Color.FromArgb(31, 95, 155),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(6, 10, 6, 0)
            };
            if (width > 0) b.Width = width;
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private bool TryGetAmount(out decimal amount, bool showError)
        {
            amount = 0m;
            string t = txtAmount.Text.Trim();
            if (t.Length == 0)
            {
                if (showError) Ui.Show("أدخل المبلغ.", "تحويل العملات", MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(t, NumberStyles.Number, CultureInfo.CurrentCulture, out amount) &&
                !decimal.TryParse(t, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
            {
                if (showError) Ui.Show("المبلغ يجب أن يكون رقماً.", "تحويل العملات", MessageBoxIcon.Warning);
                return false;
            }
            if (amount < 0)
            {
                if (showError) Ui.Show("المبلغ لا يمكن أن يكون سالباً.", "تحويل العملات", MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void Calculate(bool showErrors)
        {
            txtResult.Clear();
            lblRate.Text = "";
            if (_day == null || _busy) return;

            string from = cmbFrom.SelectedItem as string;
            string to = cmbTo.SelectedItem as string;
            if (from == null || to == null) return;

            decimal amount;
            if (!TryGetAmount(out amount, showErrors)) return;

            try
            {
                decimal result = _service.Convert(_day, from, to, amount);
                decimal unit = _service.Convert(_day, from, to, 1m);
                txtResult.Text = result.ToString("F4", CultureInfo.InvariantCulture) + " " + to;
                lblRate.Text = "1 " + from + " = " +
                    unit.ToString("F6", CultureInfo.InvariantCulture) + " " + to;
            }
            catch (OverflowException)
            {
                if (showErrors) Ui.Show("المبلغ كبير جداً.", "تحويل العملات", MessageBoxIcon.Warning);
            }
        }

        private void BtnSwap_Click(object sender, EventArgs e)
        {
            if (_day == null) return;
            _busy = true;
            object tmp = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = tmp;
            _busy = false;
            Calculate(false);
        }

        private void BtnFav_Click(object sender, EventArgs e)
        {
            string from = cmbFrom.SelectedItem as string;
            string to = cmbTo.SelectedItem as string;
            if (from == null || to == null) return;

            if (from == to)
            {
                Ui.Show("اختر عملتين مختلفتين.", "المفضلة", MessageBoxIcon.Warning);
                return;
            }
            if (AppState.Favorites.Add(from, to))
                Ui.Show("تمت إضافة " + from + " ← " + to + " للمفضلة.", "المفضلة", MessageBoxIcon.Information);
            else
                Ui.Show("هذا الزوج موجود مسبقاً في المفضلة.", "المفضلة", MessageBoxIcon.Information);
        }
    }
}