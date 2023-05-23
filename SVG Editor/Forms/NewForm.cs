using System.Windows.Forms;

namespace SVG_Editor.Forms
{
    public partial class NewForm : Form
    {
        public float sizeX, sizeY;

        private void okButton_Click(object sender, System.EventArgs e)
        {
            sizeX = float.Parse(sizeXTextBox.Text);
            sizeY = float.Parse(sizeYTextBox.Text);
        }

        public NewForm()
        {
            InitializeComponent();
        }
    }
}
