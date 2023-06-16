using System.Windows.Forms;

namespace SVG_Code_Editor.Forms
{
    public partial class AddImageForm : Form
    {
        private MainForm mainForm;

        public AddImageForm()
        {
            InitializeComponent();

            xNumericUpDown.Minimum = yNumericUpDown.Minimum = widthNumericUpDown.Minimum = heightNumericUpDown.Minimum = decimal.MinValue;
            xNumericUpDown.Maximum = yNumericUpDown.Maximum = widthNumericUpDown.Maximum = heightNumericUpDown.Maximum = decimal.MaxValue;
        }

        public AddImageForm(MainForm mainForm) : this()
        {
            this.mainForm = mainForm;
        }

        private void AddImageForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }

        private void AddImageForm_Load(object sender, System.EventArgs e)
        {
            xNumericUpDown.Value = Properties.Settings.Default.ImageX;
            yNumericUpDown.Value = Properties.Settings.Default.ImageY;
            widthNumericUpDown.Value = Properties.Settings.Default.ImageWidth;
            heightNumericUpDown.Value = Properties.Settings.Default.ImageHeight;
            hrefTextBox.Text = Properties.Settings.Default.ImageHref;
        }

        private void xNumericUpDown_ValueChanged(object sender, System.EventArgs e)
        {
            Properties.Settings.Default.ImageX = xNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void yNumericUpDown_ValueChanged(object sender, System.EventArgs e)
        {
            Properties.Settings.Default.ImageY = yNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void widthNumericUpDown_ValueChanged(object sender, System.EventArgs e)
        {
            Properties.Settings.Default.ImageWidth = widthNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void heightNumericUpDown_ValueChanged(object sender, System.EventArgs e)
        {
            Properties.Settings.Default.ImageHeight = heightNumericUpDown.Value;
            Properties.Settings.Default.Save();
        }

        private void hrefTextBox_TextChanged(object sender, System.EventArgs e)
        {
            Properties.Settings.Default.ImageHref = hrefTextBox.Text;
            Properties.Settings.Default.Save();
        }

        private void addButton_Click(object sender, System.EventArgs e)
        {
            mainForm.AddImage();
        }

        private void closeButton_Click(object sender, System.EventArgs e)
        {
            Close();
        }
    }
}
