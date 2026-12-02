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

namespace HtStructural.Addin.Features.Annotation.Dimension.DimColumn;

public partial class DimColumnWindow : BaseWindow, IComponentConnector
{
	private static readonly Regex yw0PchVvq8;

	private bool IvQPTxmtRI;

	private static object afwpkMh8EavKBnvlURpE;

	public DimColumnWindow()
	{
		InitializeComponent();
	}

	private void osqP9CcJjg(object sender, RoutedEventArgs e)
	{
		if (!(DataContext is DimColumnViewModel ojiok9Hik9TkFImjY6y9))
		{
			return;
		}
		if (ojiok9Hik9TkFImjY6y9.DimColumns || ojiok9Hik9TkFImjY6y9.DimWalls)
		{
			if (ojiok9Hik9TkFImjY6y9.DimLeft || ojiok9Hik9TkFImjY6y9.DimRight || ojiok9Hik9TkFImjY6y9.DimTop || ojiok9Hik9TkFImjY6y9.DimBottom)
			{
				double result2;
				if (string.IsNullOrWhiteSpace(((TextBox)DistanceToColumnTextBox).Text) || !double.TryParse(((TextBox)DistanceToColumnTextBox).Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || result <= 0.0)
				{
					MessageBox.Show(Strings.Common_Msg_EnterValidDimDistance, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
					((UIElement)DistanceToColumnTextBox).Focus();
				}
				else if (string.IsNullOrWhiteSpace(((TextBox)DistanceBetweenRowsTextBox).Text) || !double.TryParse(((TextBox)DistanceBetweenRowsTextBox).Text, NumberStyles.Float, CultureInfo.InvariantCulture, out result2) || result2 <= 0.0)
				{
					MessageBox.Show(Strings.Common_Msg_EnterValidDimSpacing, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
					((UIElement)DistanceBetweenRowsTextBox).Focus();
				}
				else if (ojiok9Hik9TkFImjY6y9.SelectedDimensionType != null)
				{
					ojiok9Hik9TkFImjY6y9.DistanceToColumn = result;
					ojiok9Hik9TkFImjY6y9.DistanceBetweenRows = result2;
					DialogResult = true;
				}
				else
				{
					MessageBox.Show(Strings.Common_Msg_SelectDimType, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
			}
			else
			{
				MessageBox.Show("Vui long chon it nhat mot huong dat dim (Trai, Phai, Tren hoac Duoi).", Strings.Common_Dialog_Warning, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		else
		{
			MessageBox.Show("Vui long chon it nhat mot loai cau kien (Cot hoac Vach).", Strings.Common_Dialog_Warning, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void z9iPxn3qXK(object sender, TextCompositionEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			string string_ = textBox.Text.Insert(textBox.SelectionStart, e.Text);
			e.Handled = !CsJPj31SOH(string_);
		}
	}

	private void O6YPmkjPu7(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Invalid comparison between Unknown and I4
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Invalid comparison between Unknown and I4
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Invalid comparison between Unknown and I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Invalid comparison between Unknown and I4
		if ((int)e.Key != 2 && (int)e.Key != 32 && (int)e.Key != 3 && (int)e.Key != 6 && (int)e.Key != 23 && (int)e.Key != 25 && (int)e.Key != 24 && (int)e.Key != 26 && ((int)e.Key != 65 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2) && ((int)e.Key != 46 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2) && ((int)e.Key != 67 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2) && ((int)e.Key < 34 || (int)e.Key > 43) && ((int)e.Key < 74 || (int)e.Key > 83) && (int)e.Key != 88 && (int)e.Key != 144)
		{
			e.Handled = true;
		}
	}

	private bool CsJPj31SOH(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			if (yw0PchVvq8.IsMatch(string_0))
			{
				return true;
			}
			double result;
			return double.TryParse(string_0, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
		}
		return true;
	}

	private void xe5PNWKBZV(object sender, RoutedEventArgs e)
	{
		if (DataContext is DimColumnViewModel ojiok9Hik9TkFImjY6y9 && sender is TextBox textBox && double.TryParse(textBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			if (result >= 1.0)
			{
				ojiok9Hik9TkFImjY6y9.TextMoveThreshold = result;
				return;
			}
			MessageBox.Show(Strings.Common_Msg_MoveThresholdMin, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			textBox.Text = "1.0";
			ojiok9Hik9TkFImjY6y9.TextMoveThreshold = 1.0;
		}
	}


	static DimColumnWindow()
	{
		yw0PchVvq8 = new Regex("^[0-9]+(\\.[0-9]*)?$");
	}

	internal static bool mxgTp3h84Uo4ne206PD9()
	{
		return afwpkMh8EavKBnvlURpE == null;
	}
}
