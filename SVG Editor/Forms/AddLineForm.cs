using System;
using System.Windows.Forms;

namespace SVG_Editor.Forms
{
    public partial class AddLineForm : Form
    {
        public float x1, x2, y1, y2;

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        public AddLineForm()
        {
            InitializeComponent();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            x1 = float.Parse(x1TextBox.Text);
            x2 = float.Parse(x2TextBox.Text);
            y1 = float.Parse(y1TextBox.Text);
            y2 = float.Parse(y2TextBox.Text);
        }
    }
}
