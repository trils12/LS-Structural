using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace HtStructural.Addin.UI.Controls;

public partial class InteractiveGuideWindow : Window, IComponentConnector
{
	public struct oh2Ms4TbWGWDlHbjj2jj
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private readonly nint vcA9PPaZAb;

	private bool Xqg9R6Pc2R;

	internal static object ssOtKXhy5EROPsOq0LHt;

	[DllImport("user32.dll", EntryPoint = "GetWindowLong")]
	private static extern int KyG9m9NZ7b(nint intptr_1, int int_0);

	[DllImport("user32.dll", EntryPoint = "SetWindowLong")]
	private static extern int hyN9jx9Q6U(nint intptr_1, int int_0, int int_1);

	[DllImport("user32.dll", EntryPoint = "GetWindowRect")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool e9G9NiRWee(nint intptr_1, out oh2Ms4TbWGWDlHbjj2jj oh2Ms4TbWGWDlHbjj2jj_0);

	public InteractiveGuideWindow(nint intptr_1, string string_0, string string_1, string string_2)
	{
		try
		{
			InitializeComponent();
		}
		catch (Exception)
		{
			VBD9c1cMHO();
		}
		vcA9PPaZAb = intptr_1;
		TitleBlock.Text = string_0.ToUpper();
		InstructionBlock.Text = string_1;
		HintBlock.Text = string_2;
		new WindowInteropHelper(this).Owner = vcA9PPaZAb;
		Loaded += v0b9Td3HpP;
	}

	private void VBD9c1cMHO()
	{
		ResourceDictionary resourceDictionary = UiThemeManager.SYKMJmiw8X();
		if (resourceDictionary != null && !Resources.MergedDictionaries.Contains(resourceDictionary))
		{
			Resources.MergedDictionaries.Insert(0, resourceDictionary);
		}
		SizeToContent = SizeToContent.WidthAndHeight;
		MinWidth = 420.0;
		MaxWidth = 750.0;
		WindowStyle = WindowStyle.None;
		AllowsTransparency = true;
		Background = Brushes.Transparent;
		Topmost = true;
		ShowInTaskbar = false;
		Border border = new Border
		{
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(12.0),
			Padding = new Thickness(16.0, 8.0, 16.0, 8.0),
			Margin = new Thickness(5.0),
			Effect = new DropShadowEffect
			{
				BlurRadius = 12.0,
				Color = Colors.Black,
				Opacity = 0.5,
				ShadowDepth = 2.0
			}
		};
		border.SetResourceReference(Border.BackgroundProperty, "PrimaryDarkBrush");
		border.SetResourceReference(Border.BorderBrushProperty, "BorderBrush");
		Grid grid = new Grid();
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		TitleBlock = new TextBlock
		{
			Text = "TEN CONG CU",
			FontWeight = FontWeights.Bold,
			FontSize = 13.0,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		TitleBlock.SetResourceReference(TextBlock.ForegroundProperty, "GoldBrush");
		grid.Children.Add(TitleBlock);
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetRow(stackPanel, 1);
		InstructionBlock = new TextBlock
		{
			Text = "Click chuot de chon doi tuong | Nhan giu Shift de bo chon",
			FontSize = 11.5,
			HorizontalAlignment = HorizontalAlignment.Center,
			TextAlignment = TextAlignment.Center,
			TextWrapping = TextWrapping.Wrap
		};
		InstructionBlock.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimaryBrush");
		stackPanel.Children.Add(InstructionBlock);
		HintBlock = new TextBlock
		{
			Text = "Nhan ESC de hoan tat thao tac",
			FontSize = 10.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 3.0, 0.0, 0.0),
			FontStyle = FontStyles.Italic
		};
		HintBlock.SetResourceReference(TextBlock.ForegroundProperty, "TextSecondaryBrush");
		stackPanel.Children.Add(HintBlock);
		grid.Children.Add(stackPanel);
		border.Child = grid;
		Content = border;
	}

	private void v0b9Td3HpP(object sender, RoutedEventArgs e)
	{
		otL93qcLfr();
		UpdateLayout();
		pVw9Zj7HKq();
	}

	private void otL93qcLfr()
	{
		nint handle = new WindowInteropHelper(this).Handle;
		int num = KyG9m9NZ7b(handle, -20);
		hyN9jx9Q6U(handle, -20, num | 0x20 | 0x80000);
	}

	public void pVw9Zj7HKq()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (vcA9PPaZAb != IntPtr.Zero && e9G9NiRWee(vcA9PPaZAb, out var oh2Ms4TbWGWDlHbjj2jj_))
		{
			double num = oh2Ms4TbWGWDlHbjj2jj_.Right - oh2Ms4TbWGWDlHbjj2jj_.Left;
			double num2 = oh2Ms4TbWGWDlHbjj2jj_.Bottom - oh2Ms4TbWGWDlHbjj2jj_.Top;
			PresentationSource presentationSource = PresentationSource.FromVisual(this);
			double num3 = 1.0;
			double num4 = 1.0;
			if (presentationSource?.CompositionTarget != null)
			{
				Matrix transformToDevice = presentationSource.CompositionTarget.TransformToDevice;
				num3 = transformToDevice.M11;
				transformToDevice = presentationSource.CompositionTarget.TransformToDevice;
				num4 = transformToDevice.M22;
			}
			double actualWidth = ActualWidth;
			double actualHeight = ActualHeight;
			double left = (double)oh2Ms4TbWGWDlHbjj2jj_.Left + (num / num3 - actualWidth) / 2.0;
			double top = (double)oh2Ms4TbWGWDlHbjj2jj_.Top + num2 / num4 - actualHeight - 85.0 / num4;
			Left = left;
			Top = top;
		}
	}

	internal static bool nomx2ohyubwQws95SM8Z()
	{
		return ssOtKXhy5EROPsOq0LHt == null;
	}
}
