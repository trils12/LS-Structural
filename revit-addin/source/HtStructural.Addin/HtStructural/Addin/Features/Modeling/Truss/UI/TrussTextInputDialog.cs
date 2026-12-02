using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public class TrussTextInputDialog : BaseWindow
{
	private readonly TextBox rvCTikxWSc2;

	private static object am9O3VrlGwQSyMhDUAUT;

	public string Value => rvCTikxWSc2.Text;

	public TrussTextInputDialog(string string_0, string string_1, string string_2)
	{
		Resources.MergedDictionaries.Add(new ResourceDictionary
		{
			Source = new Uri("/LSTool;component/UI/Themes/Theme.xaml", UriKind.Relative)
		});
		Title = string_0;
		Width = 380.0;
		SizeToContent = SizeToContent.Height;
		ResizeMode = ResizeMode.NoResize;
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(12.0)
		};
		stackPanel.SetResourceReference(Panel.BackgroundProperty, "BodyBgBrush");
		TextBlock textBlock = new TextBlock
		{
			Text = string_1,
			Margin = new Thickness(0.0, 0.0, 0.0, 6.0),
			TextWrapping = TextWrapping.Wrap
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, "TextSecondaryBrush");
		rvCTikxWSc2 = new TextBox
		{
			Text = (string_2 ?? string.Empty),
			Height = 26.0,
			VerticalContentAlignment = VerticalAlignment.Center
		};
		rvCTikxWSc2.KeyDown += (object sender, KeyEventArgs e) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Invalid comparison between Unknown and I4
			if ((int)e.Key == 6)
			{
				DialogResult = true;
				e.Handled = true;
			}
			if ((int)e.Key == 13)
			{
				DialogResult = false;
				e.Handled = true;
			}
		};
		UniformGrid uniformGrid = new UniformGrid
		{
			Rows = 1,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		Button button = new Button
		{
			Content = "Đồng ý",
			Height = 26.0,
			Margin = new Thickness(0.0, 0.0, 3.0, 0.0),
			IsDefault = true
		};
		button.SetResourceReference(FrameworkElement.StyleProperty, "PrimaryButtonStyle");
		button.Click += (object sender, RoutedEventArgs e) =>
		{
			DialogResult = true;
		};
		Button button2 = new Button
		{
			Content = "Hủy",
			Height = 26.0,
			Margin = new Thickness(3.0, 0.0, 0.0, 0.0),
			IsCancel = true
		};
		button2.SetResourceReference(FrameworkElement.StyleProperty, "DefaultButtonStyle");
		uniformGrid.Children.Add(button);
		uniformGrid.Children.Add(button2);
		stackPanel.Children.Add(textBlock);
		stackPanel.Children.Add(rvCTikxWSc2);
		stackPanel.Children.Add(uniformGrid);
		Content = stackPanel;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			rvCTikxWSc2.Focus();
			rvCTikxWSc2.SelectAll();
		};
	}

	[CompilerGenerated]
	private void ov1TiEmjrFn(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if ((int)e.Key == 6)
		{
			DialogResult = true;
			e.Handled = true;
		}
		if ((int)e.Key == 13)
		{
			DialogResult = false;
			e.Handled = true;
		}
	}

	[CompilerGenerated]
	private void PFPTi4LupLZ(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
	}

	[CompilerGenerated]
	private void EiKTioMd6dr(object sender, RoutedEventArgs e)
	{
		rvCTikxWSc2.Focus();
		rvCTikxWSc2.SelectAll();
	}

	internal static bool Gq8UdRrlhpCbGslGZdRb()
	{
		return am9O3VrlGwQSyMhDUAUT == null;
	}
}
