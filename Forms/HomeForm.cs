using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            BackColor = Color.White;
            Font = new Font("Segoe UI", 12F);
            RightToLeft = RightToLeft.Yes;

            Controls.Add(MakeLine("اختر إحدى الوظائف من القائمة الجانبية", 12F, 40));
            Controls.Add(MakeLine("إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً", 12F, 50));
            Controls.Add(MakeLine("مرحباً بك في نظام تحويل العملات", 14F, 60));
            Controls.Add(MakeLine("نظام تحويل العملات", 22F, 80));
        }

        private static Label MakeLine(string text, float size, int height)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", size),
                Dock = DockStyle.Top,
                Height = height,
                AutoSize = false,
                RightToLeft = RightToLeft.No,            
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 40, 0)      
            };
        }
    }
}