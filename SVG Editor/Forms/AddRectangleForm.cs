using System;
using System.Windows.Forms;

namespace SVG_Editor
{
    public partial class AddRectangleForm : Form
    {
        public float x, y, width, height, rx;

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            x = float.Parse(xTextBox.Text);
            y = float.Parse(yTextBox.Text);
            width = float.Parse(widthTextBox.Text);
            height = float.Parse(heightTextBox.Text);
            rx = float.Parse(rxTextBox.Text);
        }

        public AddRectangleForm()
        {
            InitializeComponent();
        }
    }
}
