using CefSharp;
using ScintillaNET;
using SVG_Code_Editor.Forms;
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace SVG_Code_Editor
{
    public partial class MainForm : Form
    {
        private StringBuilder sb;

        private SVGCodeEditorProperties svgCodeEditorProperties;


        private AddCircleForm addCircleForm;
        private AddEllipseForm addEllipseForm;
        private AddImageForm addImageForm;
        private AddLineForm addLineForm;
        private AddPolygonForm addPolygonForm;
        private AddRectangleForm addRectangleForm;
        private AddTextForm addTextForm;


        public MainForm()
        {
            InitializeComponent();

            addCircleForm = new AddCircleForm(this);
            addEllipseForm = new AddEllipseForm(this);
            addImageForm = new AddImageForm(this);
            addLineForm = new AddLineForm(this);
            addPolygonForm = new AddPolygonForm(this);
            addRectangleForm = new AddRectangleForm(this);
            addTextForm = new AddTextForm(this);

            svgCodeEditorProperties = new SVGCodeEditorProperties();
            propertyGrid.SelectedObject = svgCodeEditorProperties;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = false;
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
            sb.Append($"<svg viewBox=\"{svgCodeEditorProperties.ViewBoxMin.X} {svgCodeEditorProperties.ViewBoxMin.Y} {svgCodeEditorProperties.ViewBoxSize.Width} {svgCodeEditorProperties.ViewBoxSize.Height}\"");
            sb.Append($" xmlns=\"http://www.w3.org/2000/svg\">{Environment.NewLine}");

            chromiumWebBrowser.LoadHtml(sb.ToString() + scintilla.Text + $"{Environment.NewLine}</svg>");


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
            if(addCircleForm.Visible)
            {
                addCircleForm.Focus();
            }
            else
            {
                addCircleForm.Show(this);
            }
        }

        public void AddCircle()
        {
            NumberFormatInfo numberFormatInfo = new NumberFormatInfo()
            {
                NumberDecimalSeparator = "."
            };

            string cx = Properties.Settings.Default.CircleCX.ToString(numberFormatInfo);
            string cy = Properties.Settings.Default.CircleCY.ToString(numberFormatInfo);
            string r = Properties.Settings.Default.CircleR.ToString(numberFormatInfo);

            string fillColor = ColorTranslator.ToHtml(svgCodeEditorProperties.FillColor);
            string strokeColor = ColorTranslator.ToHtml(svgCodeEditorProperties.StrokeColor);

            string strokeWidth = Properties.Settings.Default.StrokeWidth.ToString(numberFormatInfo);

            string fillOpacity = Properties.Settings.Default.FillOpacity.ToString(numberFormatInfo);
            string strokeOpacity = Properties.Settings.Default.StrokeOpacity.ToString(numberFormatInfo);

            scintilla.InsertText(scintilla.CurrentPosition, $"<circle cx=\"{cx}\" cy=\"{cy}\" r=\"{r}\" " + (svgCodeEditorProperties.FillEnabled ? $"fill=\"{fillColor}\" fill-opacity=\"{fillOpacity}\" " : "fill=\"none\" ") + (svgCodeEditorProperties.StrokeEnabled ? $"stroke=\"{strokeColor}\" stroke-width=\"{strokeWidth}\" stroke-opacity=\"{strokeOpacity}\" " : "") + $"/>{Environment.NewLine}");
        }

        private void addLineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (addLineForm.Visible)
            {
                addLineForm.Focus();
            }
            else
            {
                addLineForm.Show(this);
            }
        }

        public void AddLine()
        {
            NumberFormatInfo numberFormatInfo = new NumberFormatInfo()
            {
                NumberDecimalSeparator = "."
            };

            string x1 = Properties.Settings.Default.LineX1.ToString(numberFormatInfo);
            string y1 = Properties.Settings.Default.LineY1.ToString(numberFormatInfo);
            string x2 = Properties.Settings.Default.LineX2.ToString(numberFormatInfo);
            string y2 = Properties.Settings.Default.LineY2.ToString(numberFormatInfo);

            string strokeColor = ColorTranslator.ToHtml(svgCodeEditorProperties.StrokeColor);

            string strokeWidth = Properties.Settings.Default.StrokeWidth.ToString(numberFormatInfo);

            string strokeOpacity = Properties.Settings.Default.StrokeOpacity.ToString(numberFormatInfo);

            scintilla.InsertText(scintilla.CurrentPosition, $"<line x1=\"{x1}\" y1=\"{y1}\" x2=\"{x2}\" y2=\"{y2}\" " + (svgCodeEditorProperties.StrokeEnabled ? $"stroke=\"{strokeColor}\" stroke-width=\"{strokeWidth}\" stroke-opacity=\"{strokeOpacity}\" " : "") + $"/>{Environment.NewLine}");
        }

        private void addPolygonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (addPolygonForm.Visible)
            {
                addPolygonForm.Focus();
            }
            else
            {
                addPolygonForm.Show(this);
            }
        }

        public void AddPolygon()
        {
            NumberFormatInfo numberFormatInfo = new NumberFormatInfo()
            {
                NumberDecimalSeparator = "."
            };

            string x1 = Properties.Settings.Default.PolygonPointX1.ToString(numberFormatInfo);
            string y1 = Properties.Settings.Default.PolygonPointY1.ToString(numberFormatInfo);
            string x2 = Properties.Settings.Default.PolygonPointX2.ToString(numberFormatInfo);
            string y2 = Properties.Settings.Default.PolygonPointY2.ToString(numberFormatInfo);
            string x3 = Properties.Settings.Default.PolygonPointX3.ToString(numberFormatInfo);
            string y3 = Properties.Settings.Default.PolygonPointY3.ToString(numberFormatInfo);
            string x4 = Properties.Settings.Default.PolygonPointX4.ToString(numberFormatInfo);
            string y4 = Properties.Settings.Default.PolygonPointY4.ToString(numberFormatInfo);

            string fillColor = ColorTranslator.ToHtml(svgCodeEditorProperties.FillColor);
            string strokeColor = ColorTranslator.ToHtml(svgCodeEditorProperties.StrokeColor);

            string strokeWidth = Properties.Settings.Default.StrokeWidth.ToString(numberFormatInfo);

            string fillOpacity = Properties.Settings.Default.FillOpacity.ToString(numberFormatInfo);
            string strokeOpacity = Properties.Settings.Default.StrokeOpacity.ToString(numberFormatInfo);

            scintilla.InsertText(scintilla.CurrentPosition, $"<polygon points=\"{x1},{y1} {x2},{y2} {x3},{y3} {x4},{y4}\" " + (svgCodeEditorProperties.FillEnabled ? $"fill=\"{fillColor}\" fill-opacity=\"{fillOpacity}\" " : "fill=\"none\" ") + (svgCodeEditorProperties.StrokeEnabled ? $"stroke=\"{strokeColor}\" stroke-opacity=\"{strokeOpacity}\" stroke-width=\"{strokeWidth}\" " : "")  + $"/>{Environment.NewLine}");
        }

        private void addRectangleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (addRectangleForm.Visible)
            {
                addRectangleForm.Focus();
            }
            else
            {
                addRectangleForm.Show(this);
            }
        }

        public void AddRectangle()
        {
            NumberFormatInfo numberFormatInfo = new NumberFormatInfo()
            {
                NumberDecimalSeparator = "."
            };

            string x = Properties.Settings.Default.RectangleX.ToString(numberFormatInfo);
            string y = Properties.Settings.Default.RectangleY.ToString(numberFormatInfo);
            string width = Properties.Settings.Default.RectangleWidth.ToString(numberFormatInfo);
            string height = Properties.Settings.Default.RectangleHeight.ToString(numberFormatInfo);
            string rx = Properties.Settings.Default.RectangleRX.ToString(numberFormatInfo);
            string ry = Properties.Settings.Default.RectangleRY.ToString(numberFormatInfo);

            string fillColor = ColorTranslator.ToHtml(svgCodeEditorProperties.FillColor);
            string strokeColor = ColorTranslator.ToHtml(svgCodeEditorProperties.StrokeColor);

            string strokeWidth = Properties.Settings.Default.StrokeWidth.ToString(numberFormatInfo);

            string fillOpacity = Properties.Settings.Default.FillOpacity.ToString(numberFormatInfo);
            string strokeOpacity = Properties.Settings.Default.StrokeOpacity.ToString(numberFormatInfo);

            scintilla.InsertText(scintilla.CurrentPosition, $"<rect x=\"{x}\" y=\"{y}\" width=\"{width}\" height=\"{height}\" rx=\"{rx}\" ry=\"{ry}\" " + (svgCodeEditorProperties.FillEnabled ? $"fill=\"{fillColor}\" fill-opacity=\"{fillOpacity}\" " : "fill=\"none\" ") + (svgCodeEditorProperties.StrokeEnabled ? $"stroke=\"{strokeColor}\" stroke-width=\"{strokeWidth}\" stroke-opacity=\"{strokeOpacity}\" " : "") + $"/>{Environment.NewLine}");
        }

        private void addTextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (addTextForm.Visible)
            {
                addTextForm.Focus();
            }
            else
            {
                addTextForm.Show(this);
            }
        }

        public void AddText()
        {
            NumberFormatInfo numberFormatInfo = new NumberFormatInfo()
            {
                NumberDecimalSeparator = "."
            };

            string x = Properties.Settings.Default.TextX.ToString(numberFormatInfo);
            string y = Properties.Settings.Default.TextY.ToString(numberFormatInfo);
            string text = Properties.Settings.Default.Text;

            string fillColor = ColorTranslator.ToHtml(svgCodeEditorProperties.FillColor);

            string fillOpacity = Properties.Settings.Default.FillOpacity.ToString(numberFormatInfo);

            scintilla.InsertText(scintilla.CurrentPosition, $"<text x=\"{x}\" y=\"{y}\" " + (svgCodeEditorProperties.FillEnabled ? $"fill=\"{fillColor}\" fill-opacity=\"{fillOpacity}\" " : "fill=\"none\" ") + $">{text}</text>{Environment.NewLine}");
        }

        private void addEllipseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (addEllipseForm.Visible)
            {
                addEllipseForm.Focus();
            }
            else
            {
                addEllipseForm.Show(this);
            }
        }

        public void AddEllipse()
        {
            NumberFormatInfo numberFormatInfo = new NumberFormatInfo()
            {
                NumberDecimalSeparator = "."
            };

            string cx = Properties.Settings.Default.EllipseCX.ToString(numberFormatInfo);
            string cy = Properties.Settings.Default.EllipseCY.ToString(numberFormatInfo);
            string rx = Properties.Settings.Default.EllipseRX.ToString(numberFormatInfo);
            string ry = Properties.Settings.Default.EllipseRY.ToString(numberFormatInfo);

            string fillColor = ColorTranslator.ToHtml(svgCodeEditorProperties.FillColor);
            string strokeColor = ColorTranslator.ToHtml(svgCodeEditorProperties.StrokeColor);

            string strokeWidth = Properties.Settings.Default.StrokeWidth.ToString(numberFormatInfo);

            string fillOpacity = Properties.Settings.Default.FillOpacity.ToString(numberFormatInfo);
            string strokeOpacity = Properties.Settings.Default.StrokeOpacity.ToString(numberFormatInfo);

            scintilla.InsertText(scintilla.CurrentPosition, $"<ellipse cx=\"{cx}\" cy=\"{cy}\" rx=\"{rx}\" ry=\"{ry}\" " + (svgCodeEditorProperties.FillEnabled ? $"fill=\"{fillColor}\" fill-opacity=\"{fillOpacity}\" " : "fill=\"none\" ") + (svgCodeEditorProperties.StrokeEnabled ? $"stroke=\"{strokeColor}\" stroke-width=\"{strokeWidth}\" stroke-opacity=\"{strokeOpacity}\" " : "") + $"/>{Environment.NewLine}");
        }

        private void addImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (addImageForm.Visible)
            {
                addImageForm.Focus();
            }
            else
            {
                addImageForm.Show(this);
            }
        }

        public void AddImage()
        {
            NumberFormatInfo numberFormatInfo = new NumberFormatInfo()
            {
                NumberDecimalSeparator = "."
            };

            string x = Properties.Settings.Default.ImageX.ToString(numberFormatInfo);
            string y = Properties.Settings.Default.ImageY.ToString(numberFormatInfo);
            string width = Properties.Settings.Default.ImageWidth.ToString(numberFormatInfo);
            string height = Properties.Settings.Default.ImageHeight.ToString(numberFormatInfo);
            string href = Properties.Settings.Default.ImageHref.ToString(numberFormatInfo);

            scintilla.InsertText(scintilla.CurrentPosition, $"<image x=\"{x}\" y=\"{y}\" width=\"{width}\" height=\"{height}\" href=\"{href}\" />");
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Scalable Vector Graphics (*.svg)|*.svg";

            if(saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog.FileName, sb.ToString() + scintilla.Text + "</svg>");
            }
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            scintilla.ClearAll();
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            scintilla.Undo();
        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            scintilla.Redo();
        }
    }
}
