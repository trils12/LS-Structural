using System.Windows;
using System.Windows.Controls;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairInputPrompt
{
	internal static object dOq44wQPnNUKJk3kJYq2;

	public static bool W18eE58lutT(DependencyObject dependencyObject_0, object object_1, string string_0, object object_2, out string string_1)
	{
		string_1 = (string)(object_2 ?? string.Empty);
		TextBox l3TJjKQGxAY = new TextBox
		{
			Text = (string)(object_2 ?? string.Empty),
			MinWidth = 380.0,
			Margin = new Thickness(0.0, 6.0, 0.0, 10.0),
			Padding = new Thickness(4.0, 3.0, 4.0, 3.0)
		};
		Button button = new Button
		{
			Content = "Đồng ý",
			IsDefault = true,
			MinWidth = 84.0,
			Margin = new Thickness(0.0, 0.0, 8.0, 0.0),
			Padding = new Thickness(8.0, 3.0, 8.0, 3.0)
		};
		Button element = new Button
		{
			Content = "Hủy",
			IsCancel = true,
			MinWidth = 84.0,
			Padding = new Thickness(8.0, 3.0, 8.0, 3.0)
		};
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right
		};
		stackPanel.Children.Add(button);
		stackPanel.Children.Add(element);
		StackPanel stackPanel2 = new StackPanel
		{
			Margin = new Thickness(14.0)
		};
		stackPanel2.Children.Add(new TextBlock
		{
			Text = (string_0 ?? string.Empty),
			TextWrapping = TextWrapping.Wrap,
			MaxWidth = 420.0
		});
		stackPanel2.Children.Add(l3TJjKQGxAY);
		stackPanel2.Children.Add(stackPanel);
		Window evXJjadow79 = new Window
		{
			Title = (string)(object_1 ?? string.Empty),
			Content = stackPanel2,
			SizeToContent = SizeToContent.WidthAndHeight,
			ResizeMode = ResizeMode.NoResize,
			ShowInTaskbar = false,
			WindowStyle = WindowStyle.ToolWindow,
			WindowStartupLocation = WindowStartupLocation.CenterOwner
		};
		Window window = ((dependencyObject_0 != null) ? Window.GetWindow(dependencyObject_0) : null);
		if (window == null)
		{
			evXJjadow79.WindowStartupLocation = WindowStartupLocation.CenterScreen;
		}
		else
		{
			evXJjadow79.Owner = window;
		}
		button.Click += (object sender, RoutedEventArgs e) =>
		{
			evXJjadow79.DialogResult = true;
		};
		evXJjadow79.Loaded += (object sender, RoutedEventArgs e) =>
		{
			l3TJjKQGxAY.Focus();
			l3TJjKQGxAY.SelectAll();
		};
		if (evXJjadow79.ShowDialog() != true)
		{
			return false;
		}
		string_1 = l3TJjKQGxAY.Text ?? string.Empty;
		return true;
	}

	internal static bool oLak0xQPsiNeydPNo0qN()
	{
		return dOq44wQPnNUKJk3kJYq2 == null;
	}
}
