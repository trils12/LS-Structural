using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public partial class RebarConfigWindow : BaseWindow, IComponentConnector
{
	private bool F8Zm3zS2q2M;

	private static object nBLrFE6DkprfjMRm1vaI;

	public RebarConfigWindow(object object_2)
	{
		InitializeComponent();
		if (!(object_2 is TinhCotTCVNViewModel tinhCotTCVNViewModel2))
		{
			if (object_2 is ColumnRebarConfigViewModel gXoWwcN69gD9li013VE5 && (gXoWwcN69gD9li013VE5.StirrupDiameterFilters == null || gXoWwcN69gD9li013VE5.StirrupDiameterFilters.Count == 0 || gXoWwcN69gD9li013VE5.StirrupSpacingConfigs == null || gXoWwcN69gD9li013VE5.StirrupSpacingConfigs.Count == 0))
			{
				gXoWwcN69gD9li013VE5.BpDN6mgwNrr();
			}
		}
		else if (tinhCotTCVNViewModel2.StirrupDiameterFilters == null || tinhCotTCVNViewModel2.StirrupDiameterFilters.Count == 0 || tinhCotTCVNViewModel2.StirrupSpacingConfigs == null || tinhCotTCVNViewModel2.StirrupSpacingConfigs.Count == 0)
		{
			tinhCotTCVNViewModel2.fNemPn4SGwi();
		}
		DataContext = object_2;
	}

	private void zZim3tvEGgd(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool a02s9k6DACMNk6tnGaS2()
	{
		return nBLrFE6DkprfjMRm1vaI == null;
	}
}
