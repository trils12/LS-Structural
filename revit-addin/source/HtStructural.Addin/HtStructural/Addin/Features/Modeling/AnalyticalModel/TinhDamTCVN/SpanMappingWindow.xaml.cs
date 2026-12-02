using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public partial class SpanMappingWindow : BaseWindow, IComponentConnector
{
	private bool Keyj6kiepT0;

	internal static object xtNNfj6Wwt1nfUlx8WtK;

	public SpanMappingWindow(SpanMappingViewModel spanMappingViewModel_0)
	{
		InitializeComponent();
		DataContext = spanMappingViewModel_0;
	}

	private void oHYj642UJ8i(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void N5Qj6oFYAE3(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool L0Mlhb6WQVkML0cqr3Fo()
	{
		return xtNNfj6Wwt1nfUlx8WtK == null;
	}
}
