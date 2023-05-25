using System.Windows.Forms;

namespace SVG_Editor
{
    public partial class AddCircleForm : Form
    {
        private void AddCircleForm_Load(object sender, System.EventArgs e)
        {
            cxNumericUpDown.Value = Properties.Settings.Default.CircleCX;
            cyNumericUpDown.Value = Properties.Settings.Default.CircleCY;
            rNumericUpDown.Value = Properties.Settings.Default.CircleR;
        }

        private void okButton_Click(object sender, System.EventArgs e) { }

        public AddCircleForm()
        {
            InitializeComponent();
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
    }
}
