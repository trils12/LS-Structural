using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public partial class TemplateCasesWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private TemplateCasesViewModel C23mpb1PVsL;

	private bool Jf5mpvEksfr;

	private static object loQ6ac662eS9gZ4MN4f6;

	public bool Confirmed => C23mpb1PVsL?.Confirmed ?? false;

	public bool OverwriteExisting => C23mpb1PVsL?.OverwriteExisting ?? false;

	public TemplateCasesWindow(IEnumerable<string> ienumerable_0)
	{
		InitializeComponent();
		C23mpb1PVsL = new TemplateCasesViewModel(this, ienumerable_0);
		DataContext = C23mpb1PVsL;
	}

	public List<TemplateCaseItem> KhympJ3KGSZ()
	{
		TemplateCasesViewModel c23mpb1PVsL = C23mpb1PVsL;
		object obj;
		if (c23mpb1PVsL != null)
		{
			obj = c23mpb1PVsL.exampeKDjdx();
			if (obj != null)
			{
				goto IL_001b;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<TemplateCaseItem>();
		goto IL_001b;
		IL_001b:
		return (List<TemplateCaseItem>)obj;
	}

	private void vlgmpDd1aC4(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: TemplateCaseItem dataContext } checkBox) || !((MultiSelector)TemplateDataGrid).SelectedItems.Contains(dataContext))
		{
			return;
		}
		bool valueOrDefault = checkBox.IsChecked == true;
		foreach (object selectedItem in ((MultiSelector)TemplateDataGrid).SelectedItems)
		{
			if (selectedItem is TemplateCaseItem templateCaseItem2)
			{
				templateCaseItem2.IsSelected = valueOrDefault;
			}
		}
	}


	internal static bool VAohGf66f6KLqk0MMLhc()
	{
		return loQ6ac662eS9gZ4MN4f6 == null;
	}
}
