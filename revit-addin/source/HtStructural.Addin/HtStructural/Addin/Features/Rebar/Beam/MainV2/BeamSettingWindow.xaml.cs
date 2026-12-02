using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

public partial class BeamSettingWindow : BaseWindow, IComponentConnector
{
	private bool wdAsyz2pwRl;

	internal static object A1I9hZw9DjGCMZ63WZBj;

	public BeamSettingWindow()
	{
		InitializeComponent();
	}

	private void gtbsypFZmvH(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void oOOsytFjefU(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamDetailingViewModelV2 beamDetailingViewModelV2)
		{
			beamDetailingViewModelV2.PdCUlWgKvuV();
		}
	}


	internal static bool qTpbfSw9b8OJiFRNpxK5()
	{
		return A1I9hZw9DjGCMZ63WZBj == null;
	}
}
