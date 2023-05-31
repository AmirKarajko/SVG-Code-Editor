using System.Windows.Forms;

namespace SVG_Code_Editor
{
    public partial class AddCircleForm : Form
    {
        private MainForm mainForm;

        public AddCircleForm()
        {
            InitializeComponent();

            cxNumericUpDown.Minimum = cyNumericUpDown.Minimum = rNumericUpDown.Minimum = decimal.MinValue;
            cxNumericUpDown.Maximum = cyNumericUpDown.Maximum = rNumericUpDown.Maximum = decimal.MaxValue;
        }

        public AddCircleForm(MainForm mainForm) : this()
        {
            this.mainForm = mainForm;
        }

        private void AddCircleForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }

        private void AddCircleForm_Load(object sender, System.EventArgs e)
        {
            cxNumericUpDown.Value = Properties.Settings.Default.CircleCX;
            cyNumericUpDown.Value = Properties.Settings.Default.CircleCY;
            rNumericUpDown.Value = Properties.Settings.Default.CircleR;
        }

        private void cxNumericUpDown_ValueChanged(object sender, System.EventArgs e)
        {
            Properties.Settings.Default.CircleCX = cxNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void cyNumericUpDown_ValueChanged(object sender, System.EventArgs e)
        {
            Properties.Settings.Default.CircleCY = cyNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void rNumericUpDown_ValueChanged(object sender, System.EventArgs e)
        {
            Properties.Settings.Default.CircleR = rNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void addButton_Click(object sender, System.EventArgs e)
        {
            mainForm.AddCircle();
        }

        private void closeButton_Click(object sender, System.EventArgs e)
        {
            Close();
        }
    }
}
