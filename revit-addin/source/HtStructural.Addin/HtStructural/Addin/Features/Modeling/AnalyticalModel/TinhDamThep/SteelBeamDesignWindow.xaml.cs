using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public partial class SteelBeamDesignWindow : BaseWindow, IComponentConnector
{
	private bool i5txpUbfSi4;

	internal static object UJPOYN6Pxtc7tSraFyIW;

	public SteelBeamDesignWindow(SteelBeamDesignViewModel steelBeamDesignViewModel_0)
	{
		InitializeComponent();
		DataContext = steelBeamDesignViewModel_0;
	}

	private void wIuxpH3Tw4Y(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool uxDy2E6PmMQfH8jQhhHo()
	{
		return UJPOYN6Pxtc7tSraFyIW == null;
	}
}
