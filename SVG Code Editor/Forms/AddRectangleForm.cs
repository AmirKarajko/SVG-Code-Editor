using System;
using System.Windows.Forms;

namespace SVG_Code_Editor
{
    public partial class AddRectangleForm : Form
    {
        private MainForm mainForm;

        public AddRectangleForm()
        {
            InitializeComponent();

            xNumericUpDown.Minimum = yNumericUpDown.Minimum = widthNumericUpDown.Minimum = heightNumericUpDown.Minimum = rxNumericUpDown.Minimum = ryNumericUpDown.Minimum = decimal.MinValue;
            xNumericUpDown.Maximum = yNumericUpDown.Maximum = widthNumericUpDown.Maximum = heightNumericUpDown.Maximum = rxNumericUpDown.Maximum = ryNumericUpDown.Maximum = decimal.MaxValue;
        }

        public AddRectangleForm(MainForm mainForm) : this()
        {
            this.mainForm = mainForm;
        }

        private void AddRectangleForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }

        private void AddRectangleForm_Load(object sender, EventArgs e)
        {
            xNumericUpDown.Value = Properties.Settings.Default.RectangleX;
            yNumericUpDown.Value = Properties.Settings.Default.RectangleY;
            widthNumericUpDown.Value = Properties.Settings.Default.RectangleWidth;
            heightNumericUpDown.Value = Properties.Settings.Default.RectangleHeight;
            rxNumericUpDown.Value = Properties.Settings.Default.RectangleX;
            ryNumericUpDown.Value = Properties.Settings.Default.RectangleRY;
        }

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

        private void ryNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.RectangleRY = ryNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            mainForm.AddRectangle();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
