using System;
using System.Windows.Forms;

namespace SVG_Code_Editor.Forms
{
    public partial class AddPolygonForm : Form
    {
        private MainForm mainForm;

        public AddPolygonForm()
        {
            InitializeComponent();

            x1NumericUpDown.Minimum = y1NumericUpDown.Minimum = x2NumericUpDown.Minimum = y2NumericUpDown.Minimum = x3NumericUpDown.Minimum = y3NumericUpDown.Minimum = x4NumericUpDown.Minimum = y4NumericUpDown.Minimum = decimal.MinValue;
            x1NumericUpDown.Maximum = y1NumericUpDown.Maximum = x2NumericUpDown.Maximum = y2NumericUpDown.Maximum = x3NumericUpDown.Maximum = y3NumericUpDown.Maximum = x4NumericUpDown.Maximum = y4NumericUpDown.Maximum = decimal.MaxValue;
        }

        public AddPolygonForm(MainForm mainForm) : this()
        {
            this.mainForm = mainForm;
        }

        private void AddPolygonForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }

        private void AddPolygonForm_Load(object sender, EventArgs e)
        {
            x1NumericUpDown.Value = Properties.Settings.Default.PolygonPointX1;
            y1NumericUpDown.Value = Properties.Settings.Default.PolygonPointY1;
            x2NumericUpDown.Value = Properties.Settings.Default.PolygonPointX2;
            y2NumericUpDown.Value = Properties.Settings.Default.PolygonPointY2;
            x3NumericUpDown.Value = Properties.Settings.Default.PolygonPointX3;
            y3NumericUpDown.Value = Properties.Settings.Default.PolygonPointY3;
            x4NumericUpDown.Value = Properties.Settings.Default.PolygonPointX4;
            y4NumericUpDown.Value = Properties.Settings.Default.PolygonPointY4;
        }

        private void x1NumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PolygonPointX1 = x1NumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void y1NumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PolygonPointY1 = y1NumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void x2NumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PolygonPointX2 = x2NumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void y2NumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PolygonPointY2 = y2NumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void x3NumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PolygonPointX3 = x3NumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void y3NumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PolygonPointY3 = y3NumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void x4NumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PolygonPointX4 = x4NumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void y4NumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PolygonPointY4 = y4NumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            mainForm.AddPolygon();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
