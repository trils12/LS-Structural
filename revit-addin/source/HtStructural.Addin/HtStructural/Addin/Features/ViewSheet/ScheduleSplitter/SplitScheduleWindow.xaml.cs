using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.ViewSheet.ScheduleSplitter;

public partial class SplitScheduleWindow : BaseWindow, IComponentConnector
{
	private ExternalEvent nd0LeYvLC9E;

	private SplitScheduleHandler LbkLedbycJD;

	private bool yllLepyiMSu;

	internal static object QNns1pw2T3CR5tcxNCwD;

	public SplitScheduleWindow(UIApplication uiapplication_0, ExternalEvent externalEvent_1, SplitScheduleHandler splitScheduleHandler_1)
	{
		InitializeComponent();
		SplitScheduleViewModel viewModel = (SplitScheduleViewModel)(DataContext = new SplitScheduleViewModel(uiapplication_0));
		nd0LeYvLC9E = externalEvent_1;
		LbkLedbycJD = splitScheduleHandler_1;
		LbkLedbycJD.ViewModel = viewModel;
	}

	private void npHLe4KUNaa(object sender, RoutedEventArgs e)
	{
		LbkLedbycJD.Action = SplitScheduleAction.PickRegion;
		nd0LeYvLC9E.Raise();
	}

	private void R8iLeocuiOt(object sender, RoutedEventArgs e)
	{
		if (DataContext is SplitScheduleViewModel splitScheduleViewModel2)
		{
			if (!splitScheduleViewModel2.OdVLeXSpRIs().Any())
			{
				TaskDialog.Show("Thông báo", "Vui lòng chọn ít nhất 1 Bảng thống kê.");
			}
			else if (splitScheduleViewModel2.RGVLe0ta0Kp().Any())
			{
				LbkLedbycJD.Action = SplitScheduleAction.Execute;
				nd0LeYvLC9E.Raise();
			}
			else
			{
				TaskDialog.Show("Thông báo", "Vui lòng chọn ít nhất 1 Sheet để làm mẫu (Option A) hoặc làm đích (Option B).");
			}
		}
	}

	private void fxuLek3lWKN(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox checkBox) || !(DataContext is SplitScheduleViewModel splitScheduleViewModel2))
		{
			return;
		}
		bool valueOrDefault = checkBox.IsChecked == true;
		foreach (SplitScheduleItem item in (IEnumerable)splitScheduleViewModel2.FilteredSchedules)
		{
			item.IsSelected = valueOrDefault;
		}
	}

	private void LGILeAHb8EO(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox checkBox) || !(DataContext is SplitScheduleViewModel splitScheduleViewModel2))
		{
			return;
		}
		bool valueOrDefault = checkBox.IsChecked == true;
		foreach (SplitScheduleSheetItem item in (IEnumerable)splitScheduleViewModel2.FilteredSheets)
		{
			item.IsSelected = valueOrDefault;
		}
	}

	private void Ld6LeFFv8Yt(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key != 18 || !(sender is DataGrid dataGrid))
		{
			return;
		}
		bool? flag = null;
		foreach (object selectedItem in dataGrid.SelectedItems)
		{
			PropertyInfo property = selectedItem.GetType().GetProperty("IsSelected");
			if (property != null)
			{
				if (!flag.HasValue)
				{
					flag = !(bool)property.GetValue(selectedItem);
				}
				property.SetValue(selectedItem, flag.Value);
			}
		}
		e.Handled = true;
	}


	internal static bool EQg48Ow23cF6VUIGTaox()
	{
		return QNns1pw2T3CR5tcxNCwD == null;
	}
}
