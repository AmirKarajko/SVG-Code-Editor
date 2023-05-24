using CefSharp;
using ScintillaNET;
using SVG_Editor.Forms;
using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace SVG_Editor
{
    public partial class MainForm : Form
    {
        private StringBuilder sb;
        private float viewBoxSizeX = 512, viewBoxSizeY = 512;

        private Color fill = Color.Black;
        private Color stroke = Color.Black;
        private int strokeWidth;

        public MainForm()
        {
            InitializeComponent();
        }

        private void scintilla_TextChanged(object sender, EventArgs e)
        {
            sb = new StringBuilder();
            sb.Append("<svg viewBox=\"0 0 " + viewBoxSizeX + " " + viewBoxSizeY + "\"");
            sb.Append(" xmlns=\"http://www.w3.org/2000/svg\">\n");

            chromiumWebBrowser.LoadHtml(sb.ToString() + scintilla.Text + "\n</svg>");


            var maxLineNumberCharLength = scintilla.Lines.Count.ToString().Length;

            int padding = 2;
            scintilla.Margins[0].Width = scintilla.TextWidth(Style.LineNumber, new string('9', maxLineNumberCharLength + 1)) + padding;
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string about = "Program: " + Application.CompanyName
                            + "\nVersion: 1.0.0"
                            + "\n\nDeveloper: Amir Karajko"
                            + "\n\nCopyright © 2023";
            MessageBox.Show(about, "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void addCircleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using(AddCircleForm form = new AddCircleForm())
            {
                if(form.ShowDialog() == DialogResult.OK)
                {
                    scintilla.InsertText(scintilla.CurrentPosition, "<circle cx=\"" + form.cx + "\" cy=\"" + form.cy + "\" r=\"" + form.r + "\" fill=\"" + ColorTranslator.ToHtml(fill) + "\" stroke=\"" + ColorTranslator.ToHtml(stroke) + "\" stroke-width=\"" + strokeWidth + "\" />\n");
                }
            }
        }

        private void addRectangleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using(AddRectangleForm form = new AddRectangleForm())
            {
                if(form.ShowDialog() == DialogResult.OK)
                {
                    scintilla.InsertText(scintilla.CurrentPosition, "<rect x=\"" + form.x + "\" y=\"" + form.y + "\" width=\"" + form.width + "\" height=\"" + form.height + "\" rx=\"" + form.rx + "\" fill=\"" + ColorTranslator.ToHtml(fill) + "\" stroke=\"" + ColorTranslator.ToHtml(stroke) + "\" stroke-width=\"" + strokeWidth + "\" />\n");
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            if(saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog.FileName, sb.ToString() + scintilla.Text + "</svg>");
            }
        }

        private void fillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                fill = colorDialog.Color;
            }
        }

        private void strokeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using(StrokeForm form = new StrokeForm())
            {
                if(form.ShowDialog() == DialogResult.OK)
                {
                    strokeWidth = form.width;
                    stroke = form.color;
                }
            }
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using(NewForm form = new NewForm())
            {
                if(form.ShowDialog() == DialogResult.OK)
                {
                    viewBoxSizeX = form.sizeX;
                    viewBoxSizeY = form.sizeY;
                }
            }
        }
    }
}
