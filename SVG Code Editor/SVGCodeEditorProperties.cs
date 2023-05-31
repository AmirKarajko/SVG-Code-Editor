using System.ComponentModel;
using System.Drawing;

namespace SVG_Code_Editor
{
    internal class SVGCodeEditorProperties
    {
        [Category("Fill")]
        [Description("Fill color for SVG objects.")]
        public Color FillColor
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    return Properties.Settings.Default.FillColor;
                }
                else
                {
                    return Color.Black;
                }
            }
            set
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    Properties.Settings.Default.FillColor = value;
                    Properties.Settings.Default.Save();
                }
            }
        }

        [Category("Fill")]
        [Description("Fill enabled for SVG objects.")]
        public bool FillEnabled
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    return Properties.Settings.Default.FillEnabled;
                }
                else
                {
                    return true;
                }
            }
            set
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    Properties.Settings.Default.FillEnabled = value;
                    Properties.Settings.Default.Save();
                }
            }
        }

        [Category("Stroke")]
        [Description("Stroke color for SVG objects.")]
        public Color StrokeColor
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    return Properties.Settings.Default.StrokeColor;
                }
                else
                {
                    return Color.White;
                }
            }
            set
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    Properties.Settings.Default.StrokeColor = value;
                    Properties.Settings.Default.Save();
                }
            }
        }

        [Category("Stroke")]
        [Description("Stroke enabled for SVG objects.")]
        public bool StrokeEnabled
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    return Properties.Settings.Default.StrokeEnabled;
                }
                else
                {
                    return false;
                }
            }
            set
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    Properties.Settings.Default.StrokeEnabled = value;
                    Properties.Settings.Default.Save();
                }
            }
        }

        [Category("Fill")]
        [Description("Fill opacity for SVG objects.")]
        public double FillOpacity
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    return Properties.Settings.Default.FillOpacity;
                }
                else
                {
                    return 1;
                }
            }
            set
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    Properties.Settings.Default.FillOpacity = value;
                    Properties.Settings.Default.Save();
                }
            }
        }

        [Category("Stroke")]
        [Description("Stroke opacity for SVG objects.")]
        public double StrokeOpacity
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    return Properties.Settings.Default.StrokeOpacity;
                }
                else
                {
                    return 1;
                }
            }
            set
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    Properties.Settings.Default.StrokeOpacity = value;
                    Properties.Settings.Default.Save();
                }
            }
        }

        [Category("Stroke")]
        [Description("Stroke width for SVG objects.")]
        public double StrokeWidth
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    return Properties.Settings.Default.StrokeWidth;
                }
                else
                {
                    return 1;
                }
            }
            set
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    Properties.Settings.Default.StrokeWidth = value;
                    Properties.Settings.Default.Save();
                }
            }
        }

        [Category("Document")]
        [Description("ViewBox min for SVG viewport.")]
        public System.Drawing.Point ViewBoxMin
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    return Properties.Settings.Default.ViewBoxMin;
                }
                else
                {
                    return new System.Drawing.Point();
                }
            }
            set
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    Properties.Settings.Default.ViewBoxMin = value;
                    Properties.Settings.Default.Save();
                }
            }
        }

        [Category("Document")]
        [Description("ViewBox size for SVG viewport.")]
        public System.Drawing.Size ViewBoxSize
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    return Properties.Settings.Default.ViewBoxSize;
                }
                else
                {
                    return new System.Drawing.Size(512, 512);
                }
            }
            set
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    Properties.Settings.Default.ViewBoxSize = value;
                    Properties.Settings.Default.Save();
                }
            }
        }
    }
}
