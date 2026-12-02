using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.Features.Rebar.Slab.Main;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Slab.QuickLayout;
using HtStructural.Addin.Features.Rebar.Slab;

namespace HtStructural.Addin.Features.Rebar.Slab.Summary;

public partial class SlabRebarInfoSummaryWindow : BaseWindow, IComponentConnector
{
	private SlabDetailingViewModel NbvsfNA26Du;

	private bool ojlsfcVoA7y;

	private static object M3acfrwMdpkLR9fFJ6pB;

	public SlabRebarInfoSummaryWindow(SlabDetailingViewModel slabDetailingViewModel_1, List<SlabRebarSummaryRow> list_0)
	{
		InitializeComponent();
		NbvsfNA26Du = slabDetailingViewModel_1;
		((ItemsControl)SummaryGrid).ItemsSource = list_0;
	}

	private void pQEsflhyD9u(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void lLosfMdjbEW(object sender, RoutedEventArgs e)
	{
		if (!(((ItemsControl)SummaryGrid).ItemsSource is List<SlabRebarSummaryRow> list))
		{
			return;
		}
		foreach (SlabRebarSummaryRow item in list)
		{
			item.IsSelected = true;
		}
	}

	private void Khcsf9ZGBZ0(object sender, RoutedEventArgs e)
	{
		if (!(((ItemsControl)SummaryGrid).ItemsSource is List<SlabRebarSummaryRow> list))
		{
			return;
		}
		foreach (SlabRebarSummaryRow item in list)
		{
			item.IsSelected = false;
		}
	}

	private void pPYsfxU1Y3W(object sender, RoutedEventArgs e)
	{
		if (!(((ItemsControl)SummaryGrid).ItemsSource is List<SlabRebarSummaryRow> list))
		{
			return;
		}
		List<SlabRebarSummaryRow> list2 = list.FindAll((SlabRebarSummaryRow x) => x.IsSelected);
		if (list2.Count != 0)
		{
			SlabQuickLayoutViewModel slabQuickLayoutViewModel = new SlabQuickLayoutViewModel();
			if (NbvsfNA26Du != null)
			{
				foreach (string hookType in NbvsfNA26Du.HookTypes)
				{
					slabQuickLayoutViewModel.HookTypes.Add(hookType);
				}
			}
			List<SlabDetailingSlab> list_ = list2.ConvertAll((SlabRebarSummaryRow x) => x.Slab);
			slabQuickLayoutViewModel.AJaH4jfxmx4(list_);
			SlabQuickLayoutWindow slabQuickLayoutWindow2 = new SlabQuickLayoutWindow(slabQuickLayoutViewModel);
			slabQuickLayoutWindow2.Owner = this;
			slabQuickLayoutWindow2.ShowDialog();
			foreach (SlabRebarSummaryRow item in list2)
			{
				wrfsfm6RhQY(item);
			}
			((ItemsControl)SummaryGrid).Items.Refresh();
		}
		else
		{
			MessageBox.Show("Vui lòng tích chọn các sàn cần bố trí nhanh.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void wrfsfm6RhQY(SlabRebarSummaryRow slabRebarSummaryRow_0)
	{
		SlabDetailingSlab slab;
		if (slabRebarSummaryRow_0.Slab != null)
		{
			slab = slabRebarSummaryRow_0.Slab;
			slabRebarSummaryRow_0.Cover = slab.Cover;
			slabRebarSummaryRow_0.HatFactor = slab.HatLengthFactor;
			slabRebarSummaryRow_0.DistributionRebar = (slab.IsCreateTopAddDistribution ? $"D{slab.TopAddDistributionDiameter}a{slab.TopAddDistributionSpacing}" : "-");
			slabRebarSummaryRow_0.SpacerRebar = ((!slab.IsCreateSpacer) ? "-" : $"D{slab.SpacerDiameter}a{slab.SpacerSpacingX}x{slab.SpacerSpacingY}");
			slabRebarSummaryRow_0.BottomRebarX = jyisfjdjOBc(SlabRebarLayer.Bottom, "X");
			slabRebarSummaryRow_0.BottomRebarY = jyisfjdjOBc(SlabRebarLayer.Bottom, "Y");
			slabRebarSummaryRow_0.TopRebarX = jyisfjdjOBc(SlabRebarLayer.Top, "X");
			slabRebarSummaryRow_0.TopRebarY = jyisfjdjOBc(SlabRebarLayer.Top, "Y");
			slabRebarSummaryRow_0.TopAddRebarX = jyisfjdjOBc(SlabRebarLayer.TopAdd, "X");
			slabRebarSummaryRow_0.TopAddRebarY = jyisfjdjOBc(SlabRebarLayer.TopAdd, "Y");
		}
		string jyisfjdjOBc(SlabRebarLayer slabRebarLayer_0, string string_0)
		{
			SlabRebarSetItem slabRebarSetItem = slab.RebarSets.FirstOrDefault((SlabRebarSetItem x) => x.Layer == slabRebarLayer_0 && x.Direction == string_0);
			if (slabRebarSetItem != null)
			{
				if (slabRebarLayer_0 == SlabRebarLayer.Top && !slab.IsCreateTop)
				{
					return "-";
				}
				if (slabRebarLayer_0 == SlabRebarLayer.Bottom && !slab.IsCreateBottom)
				{
					return "-";
				}
				if (slabRebarLayer_0 != SlabRebarLayer.TopAdd || slab.IsCreateTopAdd)
				{
					return $"{slabRebarSetItem.Diameter}a{slabRebarSetItem.Spacing}";
				}
				return "-";
			}
			return "-";
		}
	}


	internal static bool PAn4jOwMpBJYJ43sXaT1()
	{
		return M3acfrwMdpkLR9fFJ6pB == null;
	}
}
