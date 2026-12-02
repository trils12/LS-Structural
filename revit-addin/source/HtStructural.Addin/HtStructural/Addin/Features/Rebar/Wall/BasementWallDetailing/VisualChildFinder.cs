using System.Windows;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;

public static class VisualChildFinder
{
	public static T SeVntXrlrqB<T>(DependencyObject dependencyObject_0) where T : DependencyObject
	{
		if (dependencyObject_0 != null)
		{
			for (int i = 0; i < VisualTreeHelper.GetChildrenCount(dependencyObject_0); i++)
			{
				DependencyObject child = VisualTreeHelper.GetChild(dependencyObject_0, i);
				if (child != null)
				{
					T val = (T)(object)((child is T) ? child : null);
					if (val != null)
					{
						return val;
					}
				}
				T val2 = SeVntXrlrqB<T>(child);
				if (val2 != null)
				{
					return val2;
				}
			}
			return default;
		}
		return default;
	}
}
