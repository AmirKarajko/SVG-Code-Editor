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
    }
}
