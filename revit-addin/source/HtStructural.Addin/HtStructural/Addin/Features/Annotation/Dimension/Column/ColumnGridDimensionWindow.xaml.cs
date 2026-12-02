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

namespace HtStructural.Addin.Features.Annotation.Dimension.Column;

public partial class ColumnGridDimensionWindow : BaseWindow, IComponentConnector
{
	private static readonly Regex YImZ0iq9fl;

	private bool PXAZ2Z5d6m;

	private static object D9BFZ3h8SNVvFEiNtldX;

	public ColumnGridDimensionWindow()
	{
		InitializeComponent();
	}

	private void EWJZwjbK7w(object sender, RoutedEventArgs e)
	{
		if (!(DataContext is ColumnGridDimensionViewModel nH3s1RHCZqPmbThsxJl4))
		{
			return;
		}
		if (!string.IsNullOrWhiteSpace(((TextBox)DistanceToColumnTextBox).Text) && double.TryParse(((TextBox)DistanceToColumnTextBox).Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && result > 0.0)
		{
			if (string.IsNullOrWhiteSpace(((TextBox)DistanceBetweenRowsTextBox).Text) || !double.TryParse(((TextBox)DistanceBetweenRowsTextBox).Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) || !(result2 > 0.0))
			{
				MessageBox.Show(Strings.Common_Msg_EnterValidDimSpacing, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
				((UIElement)DistanceBetweenRowsTextBox).Focus();
			}
			else if (nH3s1RHCZqPmbThsxJl4.SelectedDimensionType != null)
			{
				nH3s1RHCZqPmbThsxJl4.DistanceToColumn = result;
				nH3s1RHCZqPmbThsxJl4.DistanceBetweenRows = result2;
				nH3s1RHCZqPmbThsxJl4.CxZHCDys5t6();
				DialogResult = true;
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_SelectDimType, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		else
		{
			MessageBox.Show(Strings.Common_Msg_EnterValidDimDistance, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			((UIElement)DistanceToColumnTextBox).Focus();
		}
	}

	private void qyqZQd6qp0(object sender, TextCompositionEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			string string_ = textBox.Text.Insert(textBox.SelectionStart, e.Text);
			e.Handled = !JjgZraL4iR(string_);
		}
	}

	private void fbkZ6SJHUc(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between Unknown and I4
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Invalid comparison between Unknown and I4
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Invalid comparison between Unknown and I4
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Invalid comparison between Unknown and I4
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Invalid comparison between Unknown and I4
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Invalid comparison between Unknown and I4
		if ((int)e.Key != 2 && (int)e.Key != 32 && (int)e.Key != 3 && (int)e.Key != 6 && (int)e.Key != 23 && (int)e.Key != 25 && (int)e.Key != 24 && (int)e.Key != 26 && ((int)e.Key != 65 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2) && ((int)e.Key != 46 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2) && ((int)e.Key != 67 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2) && ((int)e.Key < 34 || (int)e.Key > 43) && ((int)e.Key < 74 || (int)e.Key > 83) && (int)e.Key != 88 && (int)e.Key != 144)
		{
			e.Handled = true;
		}
	}

	private bool JjgZraL4iR(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			if (YImZ0iq9fl.IsMatch(string_0))
			{
				return true;
			}
			double result;
			return double.TryParse(string_0, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
		}
		return true;
	}

	private void oGZZX8x09J(object sender, RoutedEventArgs e)
	{
		if (DataContext is ColumnGridDimensionViewModel nH3s1RHCZqPmbThsxJl4 && sender is TextBox textBox && double.TryParse(textBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			if (result >= 1.0)
			{
				nH3s1RHCZqPmbThsxJl4.TextMoveThreshold = result;
				return;
			}
			MessageBox.Show(Strings.Common_Msg_MoveThresholdMin, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			textBox.Text = "1.0";
			nH3s1RHCZqPmbThsxJl4.TextMoveThreshold = 1.0;
		}
	}


	static ColumnGridDimensionWindow()
	{
		YImZ0iq9fl = new Regex("^[0-9]+(\\.[0-9]*)?$");
	}

	internal static bool xhL6moh8We9jkmNGJa5q()
	{
		return D9BFZ3h8SNVvFEiNtldX == null;
	}
}
