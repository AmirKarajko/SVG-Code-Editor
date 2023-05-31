using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SVG_Code_Editor.Forms
{
    public partial class AddEllipseForm : Form
    {
        private MainForm mainForm;

        public AddEllipseForm()
        {
            InitializeComponent();

            cxNumericUpDown.Minimum = cyNumericUpDown.Minimum = rxNumericUpDown.Minimum = ryNumericUpDown.Minimum = decimal.MinValue;
            cxNumericUpDown.Maximum = cyNumericUpDown.Maximum = rxNumericUpDown.Maximum = ryNumericUpDown.Maximum = decimal.MaxValue;
        }

        public AddEllipseForm(MainForm mainForm) : this()
        {
            this.mainForm = mainForm;
        }

        private void AddEllipseForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }

        private void AddEllipseForm_Load(object sender, EventArgs e)
        {
            cxNumericUpDown.Value = Properties.Settings.Default.EllipseCX;
            cyNumericUpDown.Value = Properties.Settings.Default.EllipseCY;
            rxNumericUpDown.Value = Properties.Settings.Default.EllipseRX;
            ryNumericUpDown.Value = Properties.Settings.Default.EllipseRY;
        }

        private void cxNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.EllipseCX = cxNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void cyNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.EllipseCY = cyNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void rxNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.EllipseRX = rxNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void ryNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.EllipseRY = ryNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            mainForm.AddEllipse();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
