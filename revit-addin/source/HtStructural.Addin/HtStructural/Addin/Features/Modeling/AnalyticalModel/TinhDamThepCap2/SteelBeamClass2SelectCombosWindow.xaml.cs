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

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepCap2;

public partial class SteelBeamClass2SelectCombosWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	[CompilerGenerated]
	private readonly ObservableCollection<SteelBeamClass2ComboSelectItem> xe9xAPuLCiP = new ObservableCollection<SteelBeamClass2ComboSelectItem>();

	[CompilerGenerated]
	private List<string> GHWxARXlo45 = new List<string>();

	private bool RmuxAJCRe95;

	internal static object u5rcK16ZLgjT0h3Qe0vu;

	public ObservableCollection<SteelBeamClass2ComboSelectItem> Combos
	{
		[CompilerGenerated]
		get
		{
			return xe9xAPuLCiP;
		}
	}

	public List<string> SelectedCombos
	{
		[CompilerGenerated]
		get
		{
			return GHWxARXlo45;
		}
		[CompilerGenerated]
		private set
		{
			GHWxARXlo45 = value;
		}
	}

	public SteelBeamClass2SelectCombosWindow(IEnumerable<string> ienumerable_0, IEnumerable<string> ienumerable_1 = null)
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
			Combos.Add(new SteelBeamClass2ComboSelectItem
			{
				Name = item,
				IsSelected = flag
			});
		}
		if (Combos.Count > 0 && !Combos.Any((SteelBeamClass2ComboSelectItem c) => c.IsSelected))
		{
			foreach (SteelBeamClass2ComboSelectItem combo in Combos)
			{
				combo.IsSelected = true;
			}
		}
		CombosItemsControl.ItemsSource = Combos;
		EEWxAmRd9nV();
	}

	private void EEWxAmRd9nV()
	{
		int value = Enumerable.Count(Combos, (SteelBeamClass2ComboSelectItem c) => c.IsSelected);
		if (TxtSelectedCount != null)
		{
			TxtSelectedCount.Text = $"Đã chọn: {value}/{Combos.Count}";
		}
	}

	private void FLLxAjItcFO(object sender, RoutedEventArgs e)
	{
		foreach (SteelBeamClass2ComboSelectItem combo in Combos)
		{
			combo.IsSelected = true;
		}
		EEWxAmRd9nV();
	}

	private void Gj4xAN7Hmwp(object sender, RoutedEventArgs e)
	{
		foreach (SteelBeamClass2ComboSelectItem combo in Combos)
		{
			combo.IsSelected = false;
		}
		EEWxAmRd9nV();
	}

	private void C6VxAc7rVJi(object sender, RoutedEventArgs e)
	{
		foreach (SteelBeamClass2ComboSelectItem combo in Combos)
		{
			string text = combo.Name.ToUpperInvariant();
			combo.IsSelected = text.Contains("ULS");
		}
		EEWxAmRd9nV();
	}

	private void WQFxATiZ4gB(object sender, RoutedEventArgs e)
	{
		EEWxAmRd9nV();
	}

	private void wcExA3Q6B9O(object sender, RoutedEventArgs e)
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

	private void EHyxAZh6pYO(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool X2JVN56ZCyTSyspvXJYp()
	{
		return u5rcK16ZLgjT0h3Qe0vu == null;
	}
}
