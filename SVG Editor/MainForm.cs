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

        private void MainForm_Load(object sender, EventArgs e)
        {
            scintilla.Lexer = Lexer.Xml;

            scintilla.Styles[Style.Xml.Tag].ForeColor = Color.Red;
            scintilla.Styles[Style.Xml.TagUnknown].ForeColor = Color.Lime;
            scintilla.Styles[Style.Xml.Attribute].ForeColor = Color.Blue;
            scintilla.Styles[Style.Xml.AttributeUnknown].ForeColor = Color.Yellow;
            scintilla.Styles[Style.Xml.Number].ForeColor = Color.Fuchsia;
            scintilla.Styles[Style.Xml.DoubleString].ForeColor = Color.Purple;
            scintilla.Styles[Style.Xml.SingleString].ForeColor = Color.Maroon;
            scintilla.Styles[Style.Xml.Other].ForeColor = Color.Green;
            scintilla.Styles[Style.Xml.Comment].ForeColor = Color.Green;
            scintilla.Styles[Style.Xml.Comment].Italic = true;
            scintilla.Styles[Style.Xml.Entity].ForeColor = Color.Olive;
            scintilla.Styles[Style.Xml.TagEnd].ForeColor = Color.Purple;
            scintilla.Styles[Style.Xml.XmlStart].ForeColor = Color.Teal;
            scintilla.Styles[Style.Xml.XmlEnd].ForeColor = Color.Gray;
            scintilla.Styles[Style.Xml.Script].ForeColor = Color.FromArgb(-4194304);
            scintilla.Styles[Style.Xml.Asp].ForeColor = Color.FromArgb(-16728064);
            scintilla.Styles[Style.Xml.AspAt].ForeColor = Color.FromArgb(-16777024);
            scintilla.Styles[Style.Xml.CData].ForeColor = Color.FromArgb(-4145152);
            scintilla.Styles[Style.Xml.Question].ForeColor = Color.FromArgb(-4194112);
            scintilla.Styles[Style.Xml.Value].ForeColor = Color.FromArgb(-16727872);
            scintilla.Styles[Style.Xml.XcComment].ForeColor = Color.Silver;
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

        private void addLineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using(AddLineForm form = new AddLineForm())
            {
                if(form.ShowDialog() == DialogResult.OK)
                {
                    scintilla.InsertText(scintilla.CurrentPosition, "<line x1=\"" + form.x1 + "\" y1=\"" + form.y1 + "\" x2=\"" + form.x2 + "\" y2=\"" + form.y2 + "\" stroke=\"" + ColorTranslator.ToHtml(stroke) + "\" />");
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
