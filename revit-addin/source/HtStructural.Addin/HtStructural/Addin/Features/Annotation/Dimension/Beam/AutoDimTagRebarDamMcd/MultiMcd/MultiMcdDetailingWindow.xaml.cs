using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd.MultiMcd;

public partial class MultiMcdDetailingWindow : BaseWindow, IComponentConnector, IStyleConnector
{

	private bool zGdUKoitHLE;

	private static object KoF2fuwQVCkJnWJ9Hx8i;

	public MultiMcdDetailingWindow(UIApplication uiapplication_0, ExternalEvent externalEvent_0, MultiMcdDetailingHandler multiMcdDetailingHandler_0, List<ElementId> list_0 = null)
	{
		InitializeComponent();
		DataContext = new MultiMcdDetailingViewModel(uiapplication_0, externalEvent_0, multiMcdDetailingHandler_0, list_0)
		{
			CloseWindowAction = Close
		};
	}

	private void E9FUKKCujbn(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: McdViewItem dataContext } checkBox) || !((MultiSelector)ViewsDataGrid).SelectedItems.Contains(dataContext))
		{
			return;
		}
		bool valueOrDefault = checkBox.IsChecked == true;
		foreach (object selectedItem in ((MultiSelector)ViewsDataGrid).SelectedItems)
		{
			if (selectedItem is McdViewItem b21FxxUKbfJ6rc9r7vE1)
			{
				b21FxxUKbfJ6rc9r7vE1.IsSelected = valueOrDefault;
			}
		}
	}

	private void GarUKEqIaKy(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key != 18 || !(sender is DataGrid dataGrid) || dataGrid.SelectedItems.Count <= 0)
		{
			return;
		}
		bool isSelected = true;
		if (dataGrid.SelectedItems[0] is McdViewItem b21FxxUKbfJ6rc9r7vE1)
		{
			isSelected = !b21FxxUKbfJ6rc9r7vE1.IsSelected;
		}
		foreach (object selectedItem in dataGrid.SelectedItems)
		{
			if (selectedItem is McdViewItem b21FxxUKbfJ6rc9r7vE2)
			{
				b21FxxUKbfJ6rc9r7vE2.IsSelected = isSelected;
			}
		}
		e.Handled = true;
	}

	private void S6OUK4v7MpG(object sender, SelectionChangedEventArgs e)
	{
		if (sender is System.Windows.Controls.ComboBox comboBox)
		{
			string string_ = comboBox.Tag as string;
			string string_2 = comboBox.SelectedItem as string;
			if (DataContext is MultiMcdDetailingViewModel multiMcdDetailingViewModel)
			{
				multiMcdDetailingViewModel.h5vUK2Mi6Kp(string_, string_2);
			}
		}
	}


	internal static bool EsqYbpwQnXofQdnN8Hnk()
	{
		return KoF2fuwQVCkJnWJ9Hx8i == null;
	}
}
