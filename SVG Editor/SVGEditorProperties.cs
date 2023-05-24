using System.ComponentModel;
using System.Drawing;

namespace SVG_Editor
{
    internal class SVGEditorProperties
    {
        [Category("Color")]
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

        [Category("Color")]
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
        [Description("Viewbox for SVG viewport.")]
        public System.Drawing.Size Viewbox
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    return Properties.Settings.Default.Viewbox;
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
                    Properties.Settings.Default.Viewbox = value;
                    Properties.Settings.Default.Save();
                }
            }
        }
    }
}
