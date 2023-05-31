using System;
using System.Windows.Forms;

namespace SVG_Code_Editor.Forms
{
    public partial class AddLineForm : Form
    {
        private MainForm mainForm;

        public AddLineForm()
        {
            InitializeComponent();

            x1NumericUpDown.Minimum = y1NumericUpDown.Minimum = x2NumericUpDown.Minimum = y2NumericUpDown.Minimum = decimal.MinValue;
            x1NumericUpDown.Maximum = y1NumericUpDown.Maximum = x2NumericUpDown.Maximum = y2NumericUpDown.Maximum = decimal.MaxValue;
        }

        public AddLineForm(MainForm mainForm) : this()
        {
            this.mainForm = mainForm;
        }

        private void AddLineForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }

        private void AddLineForm_Load(object sender, EventArgs e)
        {
            x1NumericUpDown.Value = Properties.Settings.Default.LineX1;
            y1NumericUpDown.Value = Properties.Settings.Default.LineY1;
            x2NumericUpDown.Value = Properties.Settings.Default.LineX2;
            y2NumericUpDown.Value = Properties.Settings.Default.LineY2;
        }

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

        private void addButton_Click(object sender, EventArgs e)
        {
            mainForm.AddLine();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
