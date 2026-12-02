using System.Windows;
using System.Windows.Controls;

namespace HtStructural.Addin.Unsorted;

internal static class CanvasPositionExtensions
{
	internal static T eCalLCfPBZQ<T>(this T gparam_0, double double_0, double double_1) where T : UIElement
	{
		Canvas.SetLeft(gparam_0, double_0);
		Canvas.SetTop(gparam_0, double_1);
		return gparam_0;
	}
}
