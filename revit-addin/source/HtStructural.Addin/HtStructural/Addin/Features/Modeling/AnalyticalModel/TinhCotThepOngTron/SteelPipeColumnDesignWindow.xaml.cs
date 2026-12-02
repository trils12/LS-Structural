using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThepOngTron;

public partial class SteelPipeColumnDesignWindow : BaseWindow, IComponentConnector
{
	private bool UqU9e3ykXcY;

	internal static object MWGYnmQA74VrBnhsH1t8;

	public SteelPipeColumnDesignWindow(SteelPipeColumnDesignViewModel steelPipeColumnDesignViewModel_0)
	{
		InitializeComponent();
		DataContext = steelPipeColumnDesignViewModel_0;
	}

	private void FLb9eT4TyMO(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool EPOmcfQAOa3MATp1SX8A()
	{
		return MWGYnmQA74VrBnhsH1t8 == null;
	}
}
