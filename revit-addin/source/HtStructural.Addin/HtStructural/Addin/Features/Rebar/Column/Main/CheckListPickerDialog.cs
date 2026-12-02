using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public static class CheckListPickerDialog
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0<T>
	{
		public Window fFJ3TYYuyFM;

		public List<CheckBox> uAw3TdB4khy;

		public Window lRk3TpElvLf;

		private static object uGI0YLra0UBEZNtIDsYw;

		internal Button jYI3T4JJBcB(string text, bool primary)
		{
			Button button = new Button
			{
				Content = text,
				Height = 26.0,
				Padding = new Thickness(10.0, 0.0, 10.0, 0.0),
				Margin = new Thickness(4.0, 0.0, 0.0, 0.0)
			};
			if (fFJ3TYYuyFM?.TryFindResource(primary ? "PrimaryButtonStyle" : "DefaultButtonStyle") is Style style)
			{
				button.Style = style;
			}
			return button;
		}

		internal void gjv3TogJevM(object sender, RoutedEventArgs e)
		{
			uAw3TdB4khy.ForEach((CheckBox b) =>
			{
				b.IsChecked = true;
			});
		}

		internal void A7P3TknDZI3(object sender, RoutedEventArgs e)
		{
			uAw3TdB4khy.ForEach((CheckBox b) =>
			{
				b.IsChecked = false;
			});
		}

		internal void OMu3TATZSoH(object sender, RoutedEventArgs e)
		{
			lRk3TpElvLf.DialogResult = true;
		}

		internal void eK73TF0TxRf(object sender, RoutedEventArgs e)
		{
			lRk3TpElvLf.DialogResult = false;
		}

		internal static bool msSOJHra2ou6uCrkqY6W()
		{
			return uGI0YLra0UBEZNtIDsYw == null;
		}
	}

	public static List<T> Pick<T>(Window owner, IList<T> items, Func<T, string> label, Func<T, bool> initChecked, string title, string header, string okText = "Xuất")
	{
		_003C_003Ec__DisplayClass0_0<T> CS_0024_003C_003E8__locals28 = new _003C_003Ec__DisplayClass0_0<T>();
		CS_0024_003C_003E8__locals28.fFJ3TYYuyFM = owner;
		CS_0024_003C_003E8__locals28.uAw3TdB4khy = new List<CheckBox>();
		CS_0024_003C_003E8__locals28.lRk3TpElvLf = new Window
		{
			Title = title,
			Width = 360.0,
			Height = 480.0,
			WindowStartupLocation = ((CS_0024_003C_003E8__locals28.fFJ3TYYuyFM == null) ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner),
			ResizeMode = ResizeMode.CanResize,
			ShowInTaskbar = false,
			Owner = CS_0024_003C_003E8__locals28.fFJ3TYYuyFM
		};
		if (CS_0024_003C_003E8__locals28.fFJ3TYYuyFM != null)
		{
			try
			{
				CS_0024_003C_003E8__locals28.lRk3TpElvLf.Resources.MergedDictionaries.Add(CS_0024_003C_003E8__locals28.fFJ3TYYuyFM.Resources);
			}
			catch
			{
			}
			CS_0024_003C_003E8__locals28.lRk3TpElvLf.Background = CS_0024_003C_003E8__locals28.fFJ3TYYuyFM.Background;
			CS_0024_003C_003E8__locals28.lRk3TpElvLf.Foreground = CS_0024_003C_003E8__locals28.fFJ3TYYuyFM.Foreground;
		}
		DockPanel dockPanel = new DockPanel
		{
			Margin = new Thickness(10.0)
		};
		TextBlock textBlock = new TextBlock
		{
			Text = header,
			TextWrapping = TextWrapping.Wrap,
			Margin = new Thickness(0.0, 0.0, 0.0, 8.0)
		};
		if (CS_0024_003C_003E8__locals28.fFJ3TYYuyFM != null)
		{
			textBlock.Foreground = CS_0024_003C_003E8__locals28.fFJ3TYYuyFM.Foreground;
		}
		DockPanel.SetDock(textBlock, Dock.Top);
		dockPanel.Children.Add(textBlock);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right,
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		};
		DockPanel.SetDock(stackPanel, Dock.Bottom);
		dockPanel.Children.Add(stackPanel);
		Button button = CS_0024_003C_003E8__locals28.jYI3T4JJBcB("Chọn tất cả", primary: false);
		Button button2 = CS_0024_003C_003E8__locals28.jYI3T4JJBcB("Bỏ chọn", primary: false);
		Button button3 = CS_0024_003C_003E8__locals28.jYI3T4JJBcB(okText, primary: true);
		Button button4 = CS_0024_003C_003E8__locals28.jYI3T4JJBcB("Huỷ", primary: false);
		Button[] array = new Button[4] { button, button2, button3, button4 };
		foreach (Button element in array)
		{
			stackPanel.Children.Add(element);
		}
		StackPanel stackPanel2 = new StackPanel();
		foreach (T item in items)
		{
			CheckBox checkBox = new CheckBox
			{
				Content = label(item),
				IsChecked = initChecked(item),
				Tag = item,
				Margin = new Thickness(2.0, 3.0, 2.0, 3.0)
			};
			if (CS_0024_003C_003E8__locals28.fFJ3TYYuyFM != null)
			{
				checkBox.Foreground = CS_0024_003C_003E8__locals28.fFJ3TYYuyFM.Foreground;
			}
			CS_0024_003C_003E8__locals28.uAw3TdB4khy.Add(checkBox);
			stackPanel2.Children.Add(checkBox);
		}
		dockPanel.Children.Add(new ScrollViewer
		{
			Content = stackPanel2,
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto
		});
		CS_0024_003C_003E8__locals28.lRk3TpElvLf.Content = dockPanel;
		button.Click += (object sender, RoutedEventArgs e) =>
		{
			CS_0024_003C_003E8__locals28.uAw3TdB4khy.ForEach((CheckBox b) =>
			{
				b.IsChecked = true;
			});
		};
		button2.Click += (object sender, RoutedEventArgs e) =>
		{
			CS_0024_003C_003E8__locals28.uAw3TdB4khy.ForEach((CheckBox b) =>
			{
				b.IsChecked = false;
			});
		};
		button3.Click += (object sender, RoutedEventArgs e) =>
		{
			CS_0024_003C_003E8__locals28.lRk3TpElvLf.DialogResult = true;
		};
		button4.Click += (object sender, RoutedEventArgs e) =>
		{
			CS_0024_003C_003E8__locals28.lRk3TpElvLf.DialogResult = false;
		};
		if (CS_0024_003C_003E8__locals28.lRk3TpElvLf.ShowDialog() == true)
		{
			return (from b in CS_0024_003C_003E8__locals28.uAw3TdB4khy
				where b.IsChecked == true
				select (T)b.Tag).ToList();
		}
		return null;
	}
}
