using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamHopThep;

public partial class SteelBoxBeamDesignWindow : BaseWindow, IComponentConnector
{
	private readonly SteelBoxBeamDesignViewModel aw9xEGTApR8;

	private bool NvMxEhh2FQf;

	internal static object puYwtS63i1oi4A4iDNAE;

	public SteelBoxBeamDesignWindow(SteelBoxBeamDesignViewModel scbpNJxKMaRshK1weG16_1)
	{
		aw9xEGTApR8 = scbpNJxKMaRshK1weG16_1;
		InitializeComponent();
		DataContext = scbpNJxKMaRshK1weG16_1;
	}

	private void tv7xEBCT4bD(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox { SelectedItem: string selectedItem })
		{
			aw9xEGTApR8?.db5xKxqlTAp(selectedItem);
		}
	}


	internal static bool JRbAZR63egl5fy4VAH4L()
	{
		return puYwtS63i1oi4A4iDNAE == null;
	}
}
