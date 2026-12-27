using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class FavoritesForm : Form
    {
        private const int HeaderH = 36;
        private const int RowH = 43;
        private const int MaxRows = 8;
        private const int BtnGap = 24;

        private readonly Action<string, string> _onUse;

        private DataGridView grid;
        private Panel gridHost;

        public FavoritesForm(Action<string, string> onUse)
        {
            _onUse = onUse;

            BuildUi();

            Shown += (s, e) => ClearSelectionLater();

            VisibleChanged += (s, e) =>
            {
                if (Visible)
                    ClearSelectionLater();
            };

            Reload();
        }

        private void BuildUi()
        {
            Font = new Font("Segoe UI", 11F);
            BackColor = Color.White;
            RightToLeft = RightToLeft.Yes;
            Padding = new Padding(30, 10, 30, 0);

            var title = new Label
            {
                Text = "التحويلات المفضلة",
                Font = new Font("Segoe UI", 18F),
                Dock = DockStyle.Top,
                Height = 50,
                AutoSize = false,
                RightToLeft = RightToLeft.No,
                TextAlign = ContentAlignment.MiddleRight
            };

            var btnUse = MakeButton("استخدام الزوج", 205);
            var btnDelete = MakeButton("حذف المحدد", 205);

            btnUse.Click += (s, e) => UseSelected();
            btnDelete.Click += BtnDelete_Click;

            var buttons = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.White,
                RightToLeft = RightToLeft.No
            };

            buttons.Controls.Add(btnUse);
            buttons.Controls.Add(btnDelete);

            Action place = () =>
            {
                btnUse.Top = 6;
                btnDelete.Top = 6;

                btnUse.Left = buttons.ClientSize.Width - btnUse.Width;
                btnDelete.Left =
                    btnUse.Left - BtnGap - btnDelete.Width;
            };

            buttons.Resize += (s, e) => place();
            place();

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

                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,

                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,

                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle =
                    DataGridViewCellBorderStyle.Single,

                GridColor = Color.FromArgb(200, 208, 222),
                EnableHeadersVisualStyles = false,

                ColumnHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.None,

                ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.DisableResizing,

                ColumnHeadersHeight = HeaderH,
                RightToLeft = RightToLeft.Yes
            };

            grid.RowTemplate.Height = RowH;

            var navy = Color.FromArgb(24, 54, 92);

            grid.ColumnHeadersDefaultCellStyle.BackColor = navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = navy;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10.5F, FontStyle.Bold);

            grid.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            grid.DefaultCellStyle.Font =
                new Font("Segoe UI", 11.5F);

            grid.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor =
                Color.FromArgb(40, 40, 40);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 233, 251);

            grid.DefaultCellStyle.SelectionForeColor = Color.Black;

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "من عملة",
                DataPropertyName = "From",
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "إلى عملة",
                DataPropertyName = "To",
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

            grid.DataBindingComplete += (s, e) =>
            {
                ClearSelectionLater();
            };

            grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    UseSelected();
                }
            };

            gridHost = new Panel
            {
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(200, 208, 222),
                Padding = new Padding(1, 1, 1, 0)
            };

            gridHost.Controls.Add(grid);

            var hint = new Label
            {
                Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(60, 60, 60),
                Dock = DockStyle.Top,
                Height = 60,
                AutoSize = false,
                RightToLeft = RightToLeft.No,
                TextAlign = ContentAlignment.TopRight,
                Padding = new Padding(0, 22, 0, 0)
            };

            Controls.Add(hint);
            Controls.Add(gridHost);
            Controls.Add(buttons);
            Controls.Add(title);
        }

        private void ClearSelectionLater()
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            BeginInvoke((MethodInvoker)delegate
            {
                if (IsDisposed || grid == null || grid.IsDisposed)
                    return;

                grid.ClearSelection();
                grid.CurrentCell = null;
                grid.ClearSelection();
            });
        }

        private static Button MakeButton(string text, int width)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(width, 38),
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.FromArgb(37, 104, 163),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
            };

            b.FlatAppearance.BorderSize = 0;

            return b;
        }

        private void Reload()
        {
            grid.DataSource = null;

            var items = AppState.Favorites.Items.ToList();

            grid.DataSource = items;

            grid.ClearSelection();
            grid.CurrentCell = null;

            int rows = Math.Min(grid.Rows.Count, MaxRows);

            int height =
                grid.ColumnHeadersHeight + gridHost.Padding.Vertical;

            for (int i = 0; i < rows; i++)
            {
                height += grid.Rows[i].Height;
            }

            gridHost.Height = height;

            ClearSelectionLater();
        }

        private FavoritePair Selected()
        {
            if (grid.SelectedRows.Count == 0)
                return null;

            return grid.SelectedRows[0].DataBoundItem
                as FavoritePair;
        }

        private void UseSelected()
        {
            var pair = Selected();

            if (pair == null)
            {
                Ui.Show(
                    "يرجى تحديد زوج العملات المراد استخدامه أولاً.",
                    "التحويلات المفضلة",
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (_onUse != null)
            {
                _onUse(pair.From, pair.To);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            var pair = Selected();

            if (pair == null)
            {
                Ui.Show(
                    "يرجى تحديد زوج العملات المراد حذفه أولاً.",
                    "التحويلات المفضلة",
                    MessageBoxIcon.Warning
                );

                return;
            }

            AppState.Favorites.Remove(pair);

            Reload();
        }
    }
}