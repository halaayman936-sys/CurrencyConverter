using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class MainForm : Form
    {
        private const int ExpandedWidth = 200;
        private const int CollapsedWidth = 56;

        private static readonly Color MenuColor =
            Color.FromArgb(27, 58, 99);

        private static readonly Color HoverColor =
            Color.FromArgb(40, 78, 128);

        private static readonly Color SelectedColor =
            Color.FromArgb(44, 113, 175);

        private Panel menuPanel;
        private Panel contentPanel;
        private Button btnToggle;
        private Button[] menuButtons;
        private Form currentChild;

        private bool collapsed;
        private int selectedIndex = -1;

        private readonly ToolTip tip = new ToolTip
        {
            InitialDelay = 150,
            ReshowDelay = 100
        };

        private readonly Font textFont =
            new Font("Segoe UI", 11F);

        private readonly Font iconFont =
            new Font("Segoe UI Symbol", 16F);

        private readonly string[,] items =
        {
            { "الرئيسية",         "⌂" },
            { "أسعار العملات",    "≡" },
            { "تحويل العملات",    "⇄" },
            { "المفضلة",          "★" },
            { "التحليل التاريخي", "↗️" },
            { "تسجيل الخروج",     "↪" }
        };

        public bool LoggedOut { get; private set; }

        public MainForm()
        {
            BuildUi();
            Navigate(0);
        }

        private void BuildUi()
        {
            Text = "Currency Converter Application";
            RightToLeft = RightToLeft.Yes;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1000, 620);
            MinimumSize = new Size(850, 550);
            Font = new Font("Segoe UI", 11F);

            menuPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = ExpandedWidth,
                BackColor = MenuColor
            };

            btnToggle = MakeMenuButton(
                "القائمة",
                "القائمة  ☰",
                "☰",
                6
            );

            btnToggle.Click += (s, e) => ToggleMenu();

            menuPanel.Controls.Add(btnToggle);

            menuButtons = new Button[items.GetLength(0)];

            for (int i = 0; i < menuButtons.Length; i++)
            {
                int index = i;

                string name = items[i, 0];
                string icon = items[i, 1];

                var b = MakeMenuButton(
                    name,
                    name + "  " + icon,
                    icon,
                    56 + i * 44
                );

                b.Click += (s, e) => Navigate(index);

                menuButtons[i] = b;

                menuPanel.Controls.Add(b);
            }

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            Controls.Add(contentPanel);
            Controls.Add(menuPanel);
        }

        private Button MakeMenuButton(
            string name,
            string expandedText,
            string icon,
            int top)
        {
            var b = new Button
            {
                Text = expandedText,
                Font = textFont,

                Tag = new[]
                {
                    name,
                    icon,
                    expandedText
                },

                Location = new Point(0, top),

                Size = new Size(ExpandedWidth, 40),

                FlatStyle = FlatStyle.Flat,

                ForeColor = Color.White,
                BackColor = MenuColor,

                RightToLeft = RightToLeft.No,

                TextAlign = ContentAlignment.MiddleRight,

                Padding = new Padding(0, 0, 18, 0),

                UseVisualStyleBackColor = false,

                Cursor = Cursors.Hand
            };

            b.FlatAppearance.BorderSize = 0;

            b.FlatAppearance.MouseOverBackColor =
                HoverColor;

            b.FlatAppearance.MouseDownBackColor =
                SelectedColor;

            return b;
        }

        private void ToggleMenu()
        {
            collapsed = !collapsed;

            menuPanel.Width =
                collapsed ? CollapsedWidth : ExpandedWidth;

            var all = new List<Button> { btnToggle };

            all.AddRange(menuButtons);

            foreach (var b in all)
            {
                var info = (string[])b.Tag;

                b.Width = menuPanel.Width;

                if (collapsed)
                {
                    b.Font = iconFont;
                    b.Text = info[1];

                    b.TextAlign =
                        ContentAlignment.MiddleCenter;

                    b.Padding = Padding.Empty;

                    tip.SetToolTip(b, info[0]);
                }
                else
                {
                    b.Font = textFont;
                    b.Text = info[2];

                    b.TextAlign =
                        ContentAlignment.MiddleRight;

                    b.Padding =
                        new Padding(0, 0, 18, 0);

                    tip.SetToolTip(b, "");
                }
            }
        }

        private void Highlight(int index)
        {
            selectedIndex = index;

            for (int i = 0; i < menuButtons.Length; i++)
            {
                bool sel = (i == index);

                menuButtons[i].BackColor =
                    sel ? SelectedColor : MenuColor;

                menuButtons[i].FlatAppearance.MouseOverBackColor =
                    sel ? SelectedColor : HoverColor;
            }
        }

        private void Navigate(int index)
        {
            if (index == menuButtons.Length - 1)
            {
                DialogResult result = MessageBox.Show(
                    this,
                    "هل أنت متأكد من تسجيل الخروج؟",
                    "تسجيل الخروج",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2,
                    MessageBoxOptions.RightAlign |
                    MessageBoxOptions.RtlReading
                );

                if (result != DialogResult.Yes)
                {
                    return;
                }

                AppState.Favorites.Clear();

                LoggedOut = true;

                Close();

                return;
            }

            Highlight(index);

            switch (index)
            {
                case 0:
                    OpenChild(new HomeForm());
                    break;

                case 1:
                    OpenChild(new RatesForm());
                    break;

                case 2:
                    OpenChild(new ConverterForm());
                    break;

                case 3:
                    OpenChild(
                        new FavoritesForm(UseFavoritePair)
                    );
                    break;

                case 4:
                    OpenChild(new HistoryForm());
                    break;
            }
        }

        private void UseFavoritePair(string from, string to)
        {
            BeginInvoke(new Action(() =>
            {
                Highlight(2);

                OpenChild(new ConverterForm(from, to));
            }));
        }

        public void OpenChild(Form child)
        {
            if (currentChild != null)
            {
                currentChild.Close();
                currentChild.Dispose();
            }

            currentChild = child;

            child.TopLevel = false;

            child.FormBorderStyle =
                FormBorderStyle.None;

            child.Dock = DockStyle.Fill;

            child.RightToLeft = RightToLeft.Yes;

            contentPanel.Controls.Add(child);

            child.Show();
        }
    }
}