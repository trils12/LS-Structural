using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public partial class HtRunSolverDialog : HtDialogShell, IComponentConnector, IStyleConnector
{
	private readonly List<HtRevitLoadCombination> xXqcTK0WIZy;

	private bool yUccTEdlsvk;

	private static object sGgkp76tvchPD69aNH5u;

	public HtRunSolverDialog(IEnumerable<HtRevitLoadCombination> ienumerable_0)
	{
		InitializeComponent();
		Applying += ISIcTqdBZol;
		object obj;
		if (ienumerable_0 != null)
		{
			obj = ienumerable_0.ToList();
			if (obj != null)
			{
				goto IL_0034;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<HtRevitLoadCombination>();
		goto IL_0034;
		IL_0034:
		xXqcTK0WIZy = (List<HtRevitLoadCombination>)obj;
		((ItemsControl)GridCombos).ItemsSource = xXqcTK0WIZy;
		FPLcTWIMRsW();
	}

	private void FPLcTWIMRsW()
	{
		int count = xXqcTK0WIZy.Count;
		int num = Enumerable.Count(xXqcTK0WIZy, (HtRevitLoadCombination c) => c.IsRun);
		TxtSummary.Text = $"Đã chọn: {num} / {count} tổ hợp";
		if (ChkHeaderAll == null)
		{
			return;
		}
		if (num != count || count <= 0)
		{
			if (num != 0)
			{
				((ToggleButton)ChkHeaderAll).IsChecked = null;
			}
			else
			{
				((ToggleButton)ChkHeaderAll).IsChecked = false;
			}
		}
		else
		{
			((ToggleButton)ChkHeaderAll).IsChecked = true;
		}
	}

	private void igocT8rteod(object sender, RoutedEventArgs e)
	{
		foreach (HtRevitLoadCombination item in xXqcTK0WIZy)
		{
			item.IsRun = true;
		}
		FPLcTWIMRsW();
	}

	private void cmecT5GOCbY(object sender, RoutedEventArgs e)
	{
		foreach (HtRevitLoadCombination item in xXqcTK0WIZy)
		{
			item.IsRun = false;
		}
		FPLcTWIMRsW();
	}

	private void lDZcTudEB2f(object sender, RoutedEventArgs e)
	{
		foreach (HtRevitLoadCombination item in xXqcTK0WIZy)
		{
			item.IsRun = item.Name.StartsWith("UCOMBO", StringComparison.OrdinalIgnoreCase);
		}
		FPLcTWIMRsW();
	}

	private void LeDcT11xbaj(object sender, RoutedEventArgs e)
	{
		foreach (HtRevitLoadCombination item in xXqcTK0WIZy)
		{
			item.IsRun = item.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase);
		}
		FPLcTWIMRsW();
	}

	private void yUEcT7Oy90G(object sender, RoutedEventArgs e)
	{
		bool valueOrDefault = ((ToggleButton)ChkHeaderAll).IsChecked == true;
		foreach (HtRevitLoadCombination item in xXqcTK0WIZy)
		{
			item.IsRun = valueOrDefault;
		}
		FPLcTWIMRsW();
	}

	private void t9HcTOMOgBK(object sender, RoutedEventArgs e)
	{
		FPLcTWIMRsW();
	}

	private void ISIcTqdBZol(object? sender, DialogApplyEventArgs dialogApplyEventArgs_0)
	{
		if (xXqcTK0WIZy.Any((HtRevitLoadCombination c) => c.IsRun))
		{
			return;
		}
		if (MessageBox.Show("Bạn chưa tick chọn tổ hợp nào. Bạn có muốn tự động chọn tất cả để giải không?", "Xác nhận phân tích", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			dialogApplyEventArgs_0.Cancel = true;
			return;
		}
		foreach (HtRevitLoadCombination item in xXqcTK0WIZy)
		{
			item.IsRun = true;
		}
	}

	private void mXfcTgWh8WZ(object sender, RoutedEventArgs e)
	{
		if (!xXqcTK0WIZy.Any((HtRevitLoadCombination c) => c.IsRun))
		{
			if (MessageBox.Show("Bạn chưa tick chọn tổ hợp nào. Bạn có muốn tự động chọn tất cả để giải không?", "Xác nhận phân tích", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
			foreach (HtRevitLoadCombination item in xXqcTK0WIZy)
			{
				item.IsRun = true;
			}
		}
		DialogResult = true;
		Close();
	}

	private void mWQcTaIwQvp(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool Ncj3sy6tBPgPkarcZDr4()
	{
		return sGgkp76tvchPD69aNH5u == null;
	}
}
