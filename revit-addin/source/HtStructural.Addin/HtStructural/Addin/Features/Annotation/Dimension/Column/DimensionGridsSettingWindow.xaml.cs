using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Annotation.Dimension.Column;

public partial class DimensionGridsSettingWindow : BaseWindow, IComponentConnector
{
	private static readonly Regex msuZ5Mpd9q;

	private bool jhNZuXqi9s;

	internal static object qK8v3ah85MY1ahLk4PZL;

	public DimensionGridsSettingWindow()
	{
		InitializeComponent();
	}

	private void F0kZydlJh4(object sender, RoutedEventArgs e)
	{
		if (DataContext is DimensionGridsSettingViewModel dimensionGridsSettingViewModel2)
		{
			if (string.IsNullOrWhiteSpace(((TextBox)DistanceTextBox).Text) || !double.TryParse(((TextBox)DistanceTextBox).Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || result <= 0.0)
			{
				MessageBox.Show(Strings.Common_Msg_EnterValidDistance, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
				((UIElement)DistanceTextBox).Focus();
			}
			else if (dimensionGridsSettingViewModel2.DimensionType1 == null || dimensionGridsSettingViewModel2.DimensionType2 == null)
			{
				MessageBox.Show(Strings.Common_Msg_SelectFullDimTypes, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else
			{
				dimensionGridsSettingViewModel2.VoOHCSj62rf();
				DialogResult = true;
			}
		}
	}

	private void t39ZSvhkkN(object sender, TextCompositionEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			string string_ = textBox.Text.Insert(textBox.SelectionStart, e.Text);
			e.Handled = !x72Z8aSRAC(string_);
		}
	}

	private void AnvZWuheRr(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Invalid comparison between Unknown and I4
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Invalid comparison between Unknown and I4
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Invalid comparison between Unknown and I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Invalid comparison between Unknown and I4
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Invalid comparison between Unknown and I4
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Invalid comparison between Unknown and I4
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Invalid comparison between Unknown and I4
		if ((int)e.Key != 2 && (int)e.Key != 32 && (int)e.Key != 3 && (int)e.Key != 6 && (int)e.Key != 23 && (int)e.Key != 25 && (int)e.Key != 24 && (int)e.Key != 26 && ((int)e.Key != 65 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2) && ((int)e.Key != 46 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2) && ((int)e.Key != 67 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2) && ((int)e.Key < 34 || (int)e.Key > 43) && ((int)e.Key < 74 || (int)e.Key > 83) && (int)e.Key != 88 && (int)e.Key != 144)
		{
			e.Handled = true;
		}
	}

	private bool x72Z8aSRAC(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return true;
		}
		if (msuZ5Mpd9q.IsMatch(string_0))
		{
			return true;
		}
		double result;
		return double.TryParse(string_0, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
	}


	static DimensionGridsSettingWindow()
	{
		msuZ5Mpd9q = new Regex("^[0-9]+(\\.[0-9]*)?$");
	}

	internal static bool INlZFah8uiB3dd21L234()
	{
		return qK8v3ah85MY1ahLk4PZL == null;
	}
}
