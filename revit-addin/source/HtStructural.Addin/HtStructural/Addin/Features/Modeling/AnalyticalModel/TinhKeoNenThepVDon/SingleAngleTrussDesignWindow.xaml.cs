using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon;

public partial class SingleAngleTrussDesignWindow : BaseWindow, IComponentConnector
{
	private bool eg4MAYLURho;

	private static object cQoPmSQEFOKMCwkYiBIO;

	public SingleAngleTrussDesignWindow(SingleAngleTrussDesignViewModel singleAngleTrussDesignViewModel_0)
	{
		InitializeComponent();
		DataContext = singleAngleTrussDesignViewModel_0;
	}

	public SingleAngleTrussDesignWindow(UIDocument uidocument_0)
	{
		InitializeComponent();
		DataContext = new SingleAngleTrussDesignViewModel(uidocument_0);
	}

	private void qWTMAFIYWdb(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool h3cgcUQEYeMp1Zm09cu8()
	{
		return cQoPmSQEFOKMCwkYiBIO == null;
	}
}
