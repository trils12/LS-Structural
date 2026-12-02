using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public partial class SteelBeamSelectCombosWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	[CompilerGenerated]
	private readonly ObservableCollection<SteelBeamComboSelectItem> lw8xp3Z7g20 = new ObservableCollection<SteelBeamComboSelectItem>();

	[CompilerGenerated]
	private List<string> tO1xpZ6ajvJ = new List<string>();

	private bool Y8uxpPQ73Og;

	private static object Ax8qy76P3b9xkF5v6Ioo;

	public ObservableCollection<SteelBeamComboSelectItem> Combos
	{
		[CompilerGenerated]
		get
		{
			return lw8xp3Z7g20;
		}
	}

	public List<string> SelectedCombos
	{
		[CompilerGenerated]
		get
		{
			return tO1xpZ6ajvJ;
		}
		[CompilerGenerated]
		private set
		{
			tO1xpZ6ajvJ = value;
		}
	}

	public SteelBeamSelectCombosWindow(IEnumerable<string> ienumerable_0, IEnumerable<string> ienumerable_1 = null)
	{
		InitializeComponent();
		HashSet<string> hashSet = ((ienumerable_1 == null) ? null : new HashSet<string>(ienumerable_1, StringComparer.OrdinalIgnoreCase));
		foreach (string item in ienumerable_0)
		{
			bool flag = false;
			if (hashSet == null || hashSet.Count <= 0)
			{
				string text = item.ToUpperInvariant();
				flag = text.Contains("ULS") || text.Contains("COMB") || text.Contains("TH");
			}
			else
			{
				flag = hashSet.Contains(item);
			}
			Combos.Add(new SteelBeamComboSelectItem
			{
				Name = item,
				IsSelected = flag
			});
		}
		if (Combos.Count > 0 && !Combos.Any((SteelBeamComboSelectItem c) => c.IsSelected))
		{
			foreach (SteelBeamComboSelectItem combo in Combos)
			{
				combo.IsSelected = true;
			}
		}
		CombosItemsControl.ItemsSource = Combos;
		QmPxp9oFbj8();
	}

	private void QmPxp9oFbj8()
	{
		int value = Enumerable.Count(Combos, (SteelBeamComboSelectItem c) => c.IsSelected);
		if (TxtSelectedCount != null)
		{
			TxtSelectedCount.Text = $"Đã chọn: {value}/{Combos.Count}";
		}
	}

	private void amfxpxGsQcV(object sender, RoutedEventArgs e)
	{
		foreach (SteelBeamComboSelectItem combo in Combos)
		{
			combo.IsSelected = true;
		}
		QmPxp9oFbj8();
	}

	private void GfFxpmxV1By(object sender, RoutedEventArgs e)
	{
		foreach (SteelBeamComboSelectItem combo in Combos)
		{
			combo.IsSelected = false;
		}
		QmPxp9oFbj8();
	}

	private void Y3fxpjQkebt(object sender, RoutedEventArgs e)
	{
		foreach (SteelBeamComboSelectItem combo in Combos)
		{
			string text = combo.Name.ToUpperInvariant();
			combo.IsSelected = text.Contains("ULS");
		}
		QmPxp9oFbj8();
	}

	private void lFlxpNukBCh(object sender, RoutedEventArgs e)
	{
		QmPxp9oFbj8();
	}

	private void fNmxpcZiVGh(object sender, RoutedEventArgs e)
	{
		SelectedCombos = (from c in Combos
			where c.IsSelected
			select c.Name).ToList();
		if (SelectedCombos.Count != 0)
		{
			DialogResult = true;
			Close();
		}
		else
		{
			MessageBox.Show("Vui lòng chọn ít nhất một tổ hợp tải trọng để tính toán.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void nKPxpT96x14(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool baqOes6PZIFhfK2K5BpS()
	{
		return Ax8qy76P3b9xkF5v6Ioo == null;
	}
}
