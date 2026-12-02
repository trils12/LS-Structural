using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotHopThep;

public partial class SteelBoxColumnDesignWindow : BaseWindow, IComponentConnector
{
	private bool M5k994lAwIw;

	internal static object HlI0Q5QFW57X5nIxoSJs;

	public SteelBoxColumnDesignWindow(SteelBoxColumnDesignViewModel steelBoxColumnDesignViewModel_0)
	{
		InitializeComponent();
		DataContext = steelBoxColumnDesignViewModel_0;
	}

	private void q8M99EbQ0Zi(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool RndtBMQF8AhpQLdVlMfl()
	{
		return HlI0Q5QFW57X5nIxoSJs == null;
	}
}
