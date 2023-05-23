using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SVG_Editor.Forms
{
    public partial class StrokeForm : Form
    {
        public Color color = Color.Black;
        public int width = 10;

        public StrokeForm()
        {
            InitializeComponent();
        }

        private void colorButton_Click(object sender, EventArgs e)
        {
            if(colorDialog.ShowDialog() == DialogResult.OK)
            {
                color = colorDialog.Color;
                width = int.Parse(strokeWidthTextBox.Text);
            }
        }
    }
}
