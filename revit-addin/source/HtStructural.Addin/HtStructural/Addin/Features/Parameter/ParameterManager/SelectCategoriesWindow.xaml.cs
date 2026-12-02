using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Parameter.ParameterManager;

public partial class SelectCategoriesWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private List<BuiltInCategory> m4NUB5HLDTj = new List<BuiltInCategory>();

	private bool MLaUBuxsRXA;

	private static object oaxnsBwb7WvvlOKEs6NT;

	public List<BuiltInCategory> SelectedCategories
	{
		[CompilerGenerated]
		get
		{
			return m4NUB5HLDTj;
		}
		[CompilerGenerated]
		private set
		{
			m4NUB5HLDTj = value;
		}
	}

	public SelectCategoriesWindow()
	{
		InitializeComponent();
	}

	private void fElUBIBP2hK(object sender, RoutedEventArgs e)
	{
		((ToggleButton)chk_col).IsChecked = true;
		((ToggleButton)chk_framing).IsChecked = true;
		((ToggleButton)chk_found).IsChecked = true;
		((ToggleButton)chk_floor).IsChecked = true;
		((ToggleButton)chk_wall).IsChecked = true;
		((ToggleButton)chk_rebar).IsChecked = true;
		((ToggleButton)chk_sheet).IsChecked = false;
		((ToggleButton)chk_view).IsChecked = false;
		((ToggleButton)chk_grid).IsChecked = false;
		((ToggleButton)chk_level).IsChecked = false;
		((ToggleButton)chk_detail).IsChecked = false;
	}

	private void aycUBy9NB0j(object sender, RoutedEventArgs e)
	{
		((ToggleButton)chk_col).IsChecked = false;
		((ToggleButton)chk_framing).IsChecked = false;
		((ToggleButton)chk_found).IsChecked = false;
		((ToggleButton)chk_floor).IsChecked = false;
		((ToggleButton)chk_wall).IsChecked = false;
		((ToggleButton)chk_rebar).IsChecked = false;
		((ToggleButton)chk_sheet).IsChecked = false;
		((ToggleButton)chk_view).IsChecked = false;
		((ToggleButton)chk_grid).IsChecked = false;
		((ToggleButton)chk_level).IsChecked = false;
		((ToggleButton)chk_detail).IsChecked = false;
	}

	private void abiUBSWKFlQ(object sender, RoutedEventArgs e)
	{
		aycUBy9NB0j(sender, e);
		((ToggleButton)chk_rebar).IsChecked = true;
	}

	private void m76UBW1tj6q(object sender, RoutedEventArgs e)
	{
		SelectedCategories.Clear();
		if (((ToggleButton)chk_col).IsChecked == true)
		{
			SelectedCategories.Add(BuiltInCategory.OST_StructuralColumns);
		}
		if (((ToggleButton)chk_framing).IsChecked == true)
		{
			SelectedCategories.Add(BuiltInCategory.OST_StructuralFraming);
		}
		if (((ToggleButton)chk_found).IsChecked == true)
		{
			SelectedCategories.Add(BuiltInCategory.OST_StructuralFoundation);
		}
		if (((ToggleButton)chk_floor).IsChecked == true)
		{
			SelectedCategories.Add(BuiltInCategory.OST_Floors);
		}
		if (((ToggleButton)chk_wall).IsChecked == true)
		{
			SelectedCategories.Add(BuiltInCategory.OST_Walls);
		}
		if (((ToggleButton)chk_rebar).IsChecked == true)
		{
			SelectedCategories.Add(BuiltInCategory.OST_Rebar);
		}
		if (((ToggleButton)chk_sheet).IsChecked == true)
		{
			SelectedCategories.Add(BuiltInCategory.OST_Sheets);
		}
		if (((ToggleButton)chk_view).IsChecked == true)
		{
			SelectedCategories.Add(BuiltInCategory.OST_Views);
		}
		if (((ToggleButton)chk_grid).IsChecked == true)
		{
			SelectedCategories.Add(BuiltInCategory.OST_Grids);
		}
		if (((ToggleButton)chk_level).IsChecked == true)
		{
			SelectedCategories.Add(BuiltInCategory.OST_Levels);
		}
		if (((ToggleButton)chk_detail).IsChecked == true)
		{
			SelectedCategories.Add(BuiltInCategory.OST_DetailComponents);
		}
		if (SelectedCategories.Count != 0)
		{
			DialogResult = true;
			Close();
		}
		else
		{
			MessageBox.Show("Vui loong chon it nhat 1 Category de gan parameter!", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void FN0UB8yDKLp(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool OpQxC0wbOSaMyQPZM1ak()
	{
		return oaxnsBwb7WvvlOKEs6NT == null;
	}
}
