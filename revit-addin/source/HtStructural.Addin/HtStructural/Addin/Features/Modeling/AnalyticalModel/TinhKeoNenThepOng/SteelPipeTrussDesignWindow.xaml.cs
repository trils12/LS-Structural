using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepOng;

public partial class SteelPipeTrussDesignWindow : BaseWindow, IComponentConnector
{
	private bool pc69n9pDtkd;

	internal static object n9o3EKQoAaJOWQKgNIfQ;

	public SteelPipeTrussDesignWindow(SteelPipeTrussDesignViewModel steelPipeTrussDesignViewModel_0)
	{
		InitializeComponent();
		DataContext = steelPipeTrussDesignViewModel_0;
	}

	public SteelPipeTrussDesignWindow(UIDocument uidocument_0)
	{
		InitializeComponent();
		DataContext = new SteelPipeTrussDesignViewModel(uidocument_0);
	}

	private void z2I9nMrXe3m(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool zf8SjcQoFafsV6mXuend()
	{
		return n9o3EKQoAaJOWQKgNIfQ == null;
	}
}
