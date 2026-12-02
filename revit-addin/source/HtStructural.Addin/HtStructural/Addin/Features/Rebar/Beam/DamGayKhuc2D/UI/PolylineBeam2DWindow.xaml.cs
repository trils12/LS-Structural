using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.UI;

public partial class PolylineBeam2DWindow : BaseWindow, IComponentConnector
{
	private readonly PolylineBeam2DViewModel SZUePNJLHeF;

	private bool xLtePcVPV1r;

	internal static object y2FFvvQxoHf2lSF1V8Nn;

	public PolylineBeam2DWindow(PolylineBeam2DViewModel polylineBeam2DViewModel_1)
	{
		InitializeComponent();
		SZUePNJLHeF = polylineBeam2DViewModel_1;
		DataContext = SZUePNJLHeF;
		if (SZUePNJLHeF != null)
		{
			SZUePNJLHeF.PageUpdated += ldCePxlZJv6;
		}
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			if (SZUePNJLHeF != null)
			{
				SZUePNJLHeF.XqRe3FUTcFE(bool_2: true);
			}
		};
	}

	private void ldCePxlZJv6(PolylineBeamDrawingPage polylineBeamDrawingPage_0, bool bool_2)
	{
		PreviewCanvas?.jO9eTk5867n(polylineBeamDrawingPage_0, bool_2);
	}

	private void zf2ePmkDJly(object sender, RoutedEventArgs e)
	{
		Close();
	}


	[CompilerGenerated]
	private void nj8ePjfiG6q(object sender, RoutedEventArgs e)
	{
		if (SZUePNJLHeF != null)
		{
			SZUePNJLHeF.XqRe3FUTcFE(bool_2: true);
		}
	}

	internal static bool pjYHt8Qxk0IsJQ9P6xqG()
	{
		return y2FFvvQxoHf2lSF1V8Nn == null;
	}
}
