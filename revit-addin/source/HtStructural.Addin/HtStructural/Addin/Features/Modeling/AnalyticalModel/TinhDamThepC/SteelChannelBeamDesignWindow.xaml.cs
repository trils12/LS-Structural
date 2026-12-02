using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;

public partial class SteelChannelBeamDesignWindow : BaseWindow, IComponentConnector
{
	private bool mfyxgJ1IerV;

	internal static object DVKRC76T33wPsH5oxMvQ;

	public SteelChannelBeamDesignWindow(SteelChannelBeamDesignViewModel steelChannelBeamDesignViewModel_0)
	{
		InitializeComponent();
		DataContext = steelChannelBeamDesignViewModel_0;
	}

	private void KY8xgR98NOK(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool WQZB7B6TZTnANVk9fp9p()
	{
		return DVKRC76T33wPsH5oxMvQ == null;
	}
}
