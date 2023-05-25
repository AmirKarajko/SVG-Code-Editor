using System;
using System.Windows.Forms;

namespace SVG_Editor
{
    public partial class AddRectangleForm : Form
    {
        public AddRectangleForm()
        {
            InitializeComponent();
        }

        private void AddRectangleForm_Load(object sender, EventArgs e)
        {
            xNumericUpDown.Value = Properties.Settings.Default.RectangleX;
            yNumericUpDown.Value = Properties.Settings.Default.RectangleY;
            widthNumericUpDown.Value = Properties.Settings.Default.RectangleWidth;
            heightNumericUpDown.Value = Properties.Settings.Default.RectangleHeight;
            rxNumericUpDown.Value = Properties.Settings.Default.RectangleX;
        }

        private void okButton_Click(object sender, EventArgs e) { }

        private void xNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.RectangleX = xNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void yNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.RectangleY = yNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void widthNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.RectangleWidth = widthNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void heightNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.RectangleHeight = heightNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void rxNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.RectangleRX = rxNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }
    }
}
