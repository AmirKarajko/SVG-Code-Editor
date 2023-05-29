using System.ComponentModel;
using System.Drawing;

namespace SVG_Editor
{
    internal class SVGEditorProperties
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
        [Description("ViewBox min-x for SVG viewport.")]
        public double ViewBoxMinX
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    return Properties.Settings.Default.ViewBoxMinX;
                }
                else
                {
                    return 0;
                }
            }
            set
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    Properties.Settings.Default.ViewBoxMinX = value;
                    Properties.Settings.Default.Save();
                }
            }
        }

        [Category("Document")]
        [Description("ViewBox min-y for SVG viewport.")]
        public double ViewBoxMinY
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    return Properties.Settings.Default.ViewBoxMinY;
                }
                else
                {
                    return 0;
                }
            }
            set
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    Properties.Settings.Default.ViewBoxMinY = value;
                    Properties.Settings.Default.Save();
                }
            }
        }

        [Category("Document")]
        [Description("ViewBox size width for SVG viewport.")]
        public double ViewBoxSizeWidth
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    return Properties.Settings.Default.ViewBoxSizeWidth;
                }
                else
                {
                    return 512;
                }
            }
            set
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    Properties.Settings.Default.ViewBoxSizeWidth = value;
                    Properties.Settings.Default.Save();
                }
            }
        }

        [Category("Document")]
        [Description("ViewBox size height for SVG viewport.")]
        public double ViewBoxSizeHeight
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    return Properties.Settings.Default.ViewBoxSizeHeight;
                }
                else
                {
                    return 512;
                }
            }
            set
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    Properties.Settings.Default.ViewBoxSizeHeight = value;
                    Properties.Settings.Default.Save();
                }
            }
        }
    }
}
