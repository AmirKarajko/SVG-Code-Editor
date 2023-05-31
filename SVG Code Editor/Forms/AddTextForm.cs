using System;
using System.Windows.Forms;

namespace SVG_Code_Editor.Forms
{
    public partial class AddTextForm : Form
    {
        private MainForm mainForm;

        public AddTextForm()
        {
            InitializeComponent();

            xNumericUpDown.Minimum = yNumericUpDown.Minimum = yNumericUpDown.Minimum = decimal.MinValue;
            xNumericUpDown.Maximum = yNumericUpDown.Maximum = yNumericUpDown.Maximum = decimal.MaxValue;
        }

        public AddTextForm(MainForm mainForm) : this()
        {
            this.mainForm = mainForm;
        }

        private void AddTextForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }

        private void AddTextForm_Load(object sender, EventArgs e)
        {
            xNumericUpDown.Value = Properties.Settings.Default.TextX;
            yNumericUpDown.Value = Properties.Settings.Default.TextY;
            textBox.Text = Properties.Settings.Default.Text;
        }

        private void xNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.TextX = xNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void yNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.TextY = yNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void textBox_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.Text = textBox.Text;
            Properties.Settings.Default.Save();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            mainForm.AddText();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
