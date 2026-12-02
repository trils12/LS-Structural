using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepHop;

public partial class SteelBoxTrussDesignWindow : BaseWindow, IComponentConnector
{
	private bool lpv9UONpqF8;

	internal static object J2ogvbQkKd3IBwMJcbUP;

	public SteelBoxTrussDesignWindow(SteelBoxTrussDesignViewModel steelBoxTrussDesignViewModel_0)
	{
		InitializeComponent();
		DataContext = steelBoxTrussDesignViewModel_0;
	}

	public SteelBoxTrussDesignWindow(UIDocument uidocument_0)
	{
		InitializeComponent();
		DataContext = new SteelBoxTrussDesignViewModel(uidocument_0);
	}

	private void kjN9U7KLwjL(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool CFdl38QkEm3oR86icI9K()
	{
		return J2ogvbQkKd3IBwMJcbUP == null;
	}
}
