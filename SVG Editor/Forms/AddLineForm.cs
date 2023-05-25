using System;
using System.Windows.Forms;

namespace SVG_Editor.Forms
{
    public partial class AddLineForm : Form
    {
        public AddLineForm()
        {
            InitializeComponent();
        }

        private void AddLineForm_Load(object sender, EventArgs e)
        {
            x1NumericUpDown.Value = Properties.Settings.Default.LineX1;
            y1NumericUpDown.Value = Properties.Settings.Default.LineY1;
            x2NumericUpDown.Value = Properties.Settings.Default.LineX2;
            y2NumericUpDown.Value = Properties.Settings.Default.LineY2;
        }

        private void okButton_Click(object sender, EventArgs e) { }

        private void x1NumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.LineX1 = x1NumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void y1NumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.LineY1 = y1NumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void x2NumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.LineX2 = x2NumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void y2NumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.LineY2 = y2NumericUpDown.Value;
            Properties.Settings.Default.Save();
        }
    }
}
