using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.Beam.LanhTo;

public partial class LanhToWindow : BaseWindow, IComponentConnector
{
	private LanhToViewModel g55lrpP5hQ5;

	private bool XbflrtgxOk2;

	internal static object p8XE9wQ6tSKZN4aAjUe7;

	public LanhToWindow(LanhToViewModel lanhToViewModel_1)
	{
		InitializeComponent();
		DataContext = lanhToViewModel_1;
		g55lrpP5hQ5 = lanhToViewModel_1;
	}

	private void ebslrFicTKW(object sender, RoutedEventArgs e)
	{
		List<OpeningGroup> list = ((MultiSelector)DataGridOpenings).SelectedItems.Cast<OpeningGroup>().ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (OpeningGroup item in list)
		{
			g55lrpP5hQ5.OpeningGroups.Remove(item);
		}
		g55lrpP5hQ5.StatusMessage = string.Format(Strings.Common_Msg_DeletedGroups, list.Count);
	}

	private void LaHlrYwQ63E(object sender, RoutedEventArgs e)
	{
		foreach (OpeningGroup openingGroup in g55lrpP5hQ5.OpeningGroups)
		{
			openingGroup.IsChecked = true;
		}
	}

	private void kWvlrdExNx4(object sender, RoutedEventArgs e)
	{
		foreach (OpeningGroup openingGroup in g55lrpP5hQ5.OpeningGroups)
		{
			openingGroup.IsChecked = false;
		}
	}


	internal static bool KuSkruQ6zBVaeMd2euo7()
	{
		return p8XE9wQ6tSKZN4aAjUe7 == null;
	}
}
