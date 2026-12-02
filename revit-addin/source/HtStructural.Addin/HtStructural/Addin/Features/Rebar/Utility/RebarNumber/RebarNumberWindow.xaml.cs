using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarNumber;

public partial class RebarNumberWindow : BaseWindow, IComponentConnector
{
	private bool u58eCBEEO0b;

	private static object BxRvsOQMGsd6NhNB96sr;

	public RebarNumberWindow(RebarNumberViewModel rebarNumberViewModel_0)
	{
		InitializeComponent();
		DataContext = rebarNumberViewModel_0;
	}

	private void QDdeCvFfnVK(object sender, SelectionChangedEventArgs e)
	{
		if (DataContext is RebarNumberViewModel rebarNumberViewModel && sender is DataGrid dataGrid)
		{
			List<RebarNumberGroup> list_ = dataGrid.SelectedItems.Cast<RebarNumberGroup>().ToList();
			rebarNumberViewModel.nNLeLFYefDU(list_);
		}
	}


	internal static bool bSRBNLQMhOXK3B9JPWFC()
	{
		return BxRvsOQMGsd6NhNB96sr == null;
	}
}
