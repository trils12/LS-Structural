using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Windows;

namespace HtStructural.Addin.Features.Geometry.ThreeD;

public partial class MoveArray3DWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private bool AuwrJFUswM = true;

	[CompilerGenerated]
	private MoveArray3DOptions? zrmrD2B5mX;

	private bool TqrrbpZGDU;

	internal static object BT6BIvhuoB8JsA7J3iHF;

	public bool WasCancelled
	{
		[CompilerGenerated]
		get
		{
			return AuwrJFUswM;
		}
		[CompilerGenerated]
		private set
		{
			AuwrJFUswM = value;
		}
	}

	public MoveArray3DOptions? ResultSettings
	{
		[CompilerGenerated]
		get
		{
			return zrmrD2B5mX;
		}
		[CompilerGenerated]
		private set
		{
			zrmrD2B5mX = value;
		}
	}

	public MoveArray3DWindow()
	{
		InitializeComponent();
		((ToggleButton)rb_move).Checked += (object sender, RoutedEventArgs e) =>
		{
			KqFr9m5HeX();
		};
		((ToggleButton)rb_copy).Checked += (object sender, RoutedEventArgs e) =>
		{
			KqFr9m5HeX();
		};
		((ToggleButton)rb_array_by_count).Checked += (object sender, RoutedEventArgs e) =>
		{
			UhFrxgfwlH();
		};
		((ToggleButton)rb_array_by_distance).Checked += (object sender, RoutedEventArgs e) =>
		{
			UhFrxgfwlH();
		};
		KqFr9m5HeX();
		UhFrxgfwlH();
	}

	private void KqFr9m5HeX()
	{
		if (txt_copy_count != null)
		{
			((UIElement)txt_copy_count).IsEnabled = ((ToggleButton)rb_copy).IsChecked == true;
		}
	}

	private void UhFrxgfwlH()
	{
		if (panel_array_count != null && panel_array_distance != null)
		{
			((UIElement)panel_array_count).IsEnabled = ((ToggleButton)rb_array_by_count).IsChecked == true;
			((UIElement)panel_array_distance).IsEnabled = ((ToggleButton)rb_array_by_distance).IsChecked == true;
		}
	}

	private void EVtrmPcjId(object sender, RoutedEventArgs e)
	{
		WasCancelled = true;
		DialogResult = false;
		Close();
	}

	private void Y8RrjhP11p(object sender, RoutedEventArgs e)
	{
		try
		{
			if (((Selector)tabControl).SelectedIndex != 0)
			{
				if (((ToggleButton)rb_array_by_count).IsChecked == true)
				{
					if (!JnxrcVTHWB(txt_array_count, out var int_, 2))
					{
						MessageBox.Show(Strings.Common_Msg_ArrayCountMustBeMin2, Strings.Common_Msg_InputError, MessageBoxButton.OK, MessageBoxImage.Exclamation);
						return;
					}
					ResultSettings = new MoveArray3DOptions
					{
						Mode = OperationMode.ArrayAlongPath,
						ArraySettings = new ArrayMoveSettings
						{
							Mode = ArrayMode.ByCount,
							Count = int_,
							PathSelectionMode = ((((ToggleButton)rb_path_edges).IsChecked == true) ? PathSelectionMode.Edges : PathSelectionMode.Curves)
						}
					};
				}
				else
				{
					if (!uD8rNAMM7Q(txt_array_distance, out var double_, 0.0))
					{
						MessageBox.Show(Strings.Common_Msg_SpacingMustBePositiveNumber, Strings.Common_Msg_InputError, MessageBoxButton.OK, MessageBoxImage.Exclamation);
						return;
					}
					ResultSettings = new MoveArray3DOptions
					{
						Mode = OperationMode.ArrayAlongPath,
						ArraySettings = new ArrayMoveSettings
						{
							Mode = ArrayMode.ByDistance,
							SpacingMillimeters = double_,
							PathSelectionMode = ((((ToggleButton)rb_path_edges).IsChecked == true) ? PathSelectionMode.Edges : PathSelectionMode.Curves)
						}
					};
				}
			}
			else
			{
				if (!uD8rNAMM7Q(txt_distance, out var double_2, 0.0))
				{
					MessageBox.Show(Strings.Common_Msg_SpacingMustBePositiveNumber, Strings.Common_Msg_InputError, MessageBoxButton.OK, MessageBoxImage.Exclamation);
					return;
				}
				AxisMode axisMode = ((((ToggleButton)rb_copy).IsChecked == true) ? AxisMode.Copy : AxisMode.Move);
				int int_2 = 1;
				if (axisMode == AxisMode.Copy && !JnxrcVTHWB((TextBox)txt_copy_count, out int_2, 1))
				{
					MessageBox.Show(Strings.Common_Msg_CopyCountMustBeMin1, Strings.Common_Msg_InputError, MessageBoxButton.OK, MessageBoxImage.Exclamation);
					return;
				}
				AxisDirection axisDirection = rHPrTQZh5Y();
				if (axisDirection == AxisDirection.Unknown)
				{
					MessageBox.Show(Strings.Common_Msg_SelectDirection, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
					return;
				}
				ResultSettings = new MoveArray3DOptions
				{
					Mode = OperationMode.AxisMoveCopy,
					AxisSettings = new AxisMoveSettings
					{
						DistanceMillimeters = double_2,
						Copies = int_2,
						Mode = axisMode,
						Direction = axisDirection
					}
				};
			}
			WasCancelled = false;
			DialogResult = true;
			Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private static bool uD8rNAMM7Q(TextBox textBox_0, out double double_0, double double_1)
	{
		double_0 = 0.0;
		if (textBox_0 != null)
		{
			string text = textBox_0.Text?.Trim();
			if (!string.IsNullOrEmpty(text))
			{
				if (double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out double_0) || double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double_0))
				{
					return double_0 > double_1;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static bool JnxrcVTHWB(TextBox textBox_0, out int int_0, int int_1)
	{
		int_0 = 0;
		if (textBox_0 == null)
		{
			return false;
		}
		string text = textBox_0.Text?.Trim();
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out int_0) && !int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int_0))
		{
			return false;
		}
		return int_0 >= int_1;
	}

	private AxisDirection rHPrTQZh5Y()
	{
		if (((ToggleButton)rb_dir_xp).IsChecked == true)
		{
			return AxisDirection.XPositive;
		}
		if (((ToggleButton)rb_dir_xn).IsChecked == true)
		{
			return AxisDirection.XNegative;
		}
		if (((ToggleButton)rb_dir_yp).IsChecked != true)
		{
			if (((ToggleButton)rb_dir_yn).IsChecked == true)
			{
				return AxisDirection.YNegative;
			}
			if (((ToggleButton)rb_dir_zp).IsChecked == true)
			{
				return AxisDirection.ZPositive;
			}
			if (((ToggleButton)rb_dir_zn).IsChecked == true)
			{
				return AxisDirection.ZNegative;
			}
			return AxisDirection.Unknown;
		}
		return AxisDirection.YPositive;
	}


	[CompilerGenerated]
	private void wyfr3tsk0Y(object sender, RoutedEventArgs e)
	{
		KqFr9m5HeX();
	}

	[CompilerGenerated]
	private void ROkrZpbeqw(object sender, RoutedEventArgs e)
	{
		KqFr9m5HeX();
	}

	[CompilerGenerated]
	private void QrVrPy7EeT(object sender, RoutedEventArgs e)
	{
		UhFrxgfwlH();
	}

	[CompilerGenerated]
	private void DQ0rRB6g1q(object sender, RoutedEventArgs e)
	{
		UhFrxgfwlH();
	}

	internal static bool YS09VfhukBlmObtkJhXJ()
	{
		return BT6BIvhuoB8JsA7J3iHF == null;
	}
}
