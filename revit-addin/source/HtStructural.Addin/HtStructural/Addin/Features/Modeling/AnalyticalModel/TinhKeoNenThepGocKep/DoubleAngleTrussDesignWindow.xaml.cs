using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep;

public partial class DoubleAngleTrussDesignWindow : BaseWindow, IComponentConnector
{
	private bool dF5MpGDj1V3;

	internal static object hjofkCQ4EsMePWFepHAL;

	public DoubleAngleTrussDesignWindow(DoubleAngleTrussDesignViewModel doubleAngleTrussDesignViewModel_0)
	{
		InitializeComponent();
		DataContext = doubleAngleTrussDesignViewModel_0;
	}

	public DoubleAngleTrussDesignWindow(UIDocument uidocument_0)
	{
		InitializeComponent();
		DataContext = new DoubleAngleTrussDesignViewModel(uidocument_0);
	}

	private void nQ1MpBEV2KS(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool nA4qRdQ44Ji2PqZ105Zn()
	{
		return hjofkCQ4EsMePWFepHAL == null;
	}
}
