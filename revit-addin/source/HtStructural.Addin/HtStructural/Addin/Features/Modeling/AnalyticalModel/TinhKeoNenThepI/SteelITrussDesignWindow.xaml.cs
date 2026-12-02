using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepI;

public partial class SteelITrussDesignWindow : BaseWindow, IComponentConnector
{
	private bool LUeM4rDq5yv;

	internal static object sCGjeKQKz6TYfgdG9rks;

	public SteelITrussDesignWindow(SteelITrussDesignViewModel steelITrussDesignViewModel_0)
	{
		InitializeComponent();
		DataContext = steelITrussDesignViewModel_0;
	}

	public SteelITrussDesignWindow(UIDocument uidocument_0)
	{
		InitializeComponent();
		DataContext = new SteelITrussDesignViewModel(uidocument_0);
	}

	private void QBEM46Flyni(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool Q21qbtQEV5pKhpx5gkYV()
	{
		return sCGjeKQKz6TYfgdG9rks == null;
	}
}
