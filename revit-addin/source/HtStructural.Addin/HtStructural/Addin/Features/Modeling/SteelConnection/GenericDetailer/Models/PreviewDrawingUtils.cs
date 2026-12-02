using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal static class PreviewDrawingUtils
{
	private static object IPcWfuQ8JFDoaJVpyko0;

	public static Brush RsxMDP6urqJ(FrameworkElement frameworkElement_0, object object_1, Color color_0)
	{
		if (frameworkElement_0.TryFindResource(object_1) is Brush result)
		{
			return result;
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	public static FormattedText Text(Visual el, object text, double size, Brush brush, bool bold = false)
	{
		return new FormattedText((string)(text ?? string.Empty), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, (!bold) ? FontWeights.Normal : FontWeights.SemiBold, FontStretches.Normal), size, brush, VisualTreeHelper.GetDpi(el).PixelsPerDip);
	}

	public static Pen Pen(Brush b, double w, DashStyle? dash = null)
	{
		Pen pen = new Pen(b, w);
		if (dash != null)
		{
			pen.DashStyle = dash;
		}
		((Freezable)pen).Freeze();
		return pen;
	}

	internal static bool SLjoG2Q8DKFv3rPOSpjg()
	{
		return IPcWfuQ8JFDoaJVpyko0 == null;
	}
}
