using System;
using System.Drawing;
using System.Windows.Forms;

namespace SVG_Editor
{
    public partial class AddCircleForm : Form
    {
        public float cx, cy, r;

        private void okButton_Click(object sender, System.EventArgs e)
        {
            cx = float.Parse(cxTextBox.Text);
            cy = float.Parse(cyTextBox.Text);
            r = float.Parse(rTextBox.Text);
        }

        public AddCircleForm()
        {
            InitializeComponent();
        }
    }
}
