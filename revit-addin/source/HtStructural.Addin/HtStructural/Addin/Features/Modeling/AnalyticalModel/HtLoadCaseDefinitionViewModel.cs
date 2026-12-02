using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class HtLoadCaseDefinitionViewModel : ObservableObject
{
	private readonly ILoadCaseDisplayHost CcgcBMQDPy9;

	private LoadCaseDefinitionItem? zMucB9SPabw;

	[CompilerGenerated]
	private readonly ObservableCollection<LoadCaseDefinitionItem> t0PcBxxehw4;

	[CompilerGenerated]
	private readonly ICommand GcocBmoCPoN;

	[CompilerGenerated]
	private readonly ICommand zSbcBjPfQLe;

	[CompilerGenerated]
	private readonly ICommand mibcBNcpKU3;

	private static object lbXBff6zrjTq3qMoH5Zo;

	public ObservableCollection<LoadCaseDefinitionItem> Items
	{
		[CompilerGenerated]
		get
		{
			return t0PcBxxehw4;
		}
	}

	public LoadCaseDefinitionItem? Selected
	{
		get
		{
			return zMucB9SPabw;
		}
		set
		{
			if (zMucB9SPabw != value)
			{
				zMucB9SPabw = value;
				OnPropertyChanged("Selected");
				OnPropertyChanged("HasSelection");
			}
		}
	}

	public bool HasSelection => zMucB9SPabw != null;

	public ICommand AddCommand
	{
		[CompilerGenerated]
		get
		{
			return GcocBmoCPoN;
		}
	}

	public ICommand DuplicateCommand
	{
		[CompilerGenerated]
		get
		{
			return zSbcBjPfQLe;
		}
	}

	public ICommand DeleteCommand
	{
		[CompilerGenerated]
		get
		{
			return mibcBNcpKU3;
		}
	}

	public HtLoadCaseDefinitionViewModel(ILoadCaseDisplayHost iLoadCaseDisplayHost_1)
	{
		HtLoadCaseDefinitionViewModel lNAG4T0Kvpr = this;
		CcgcBMQDPy9 = iLoadCaseDisplayHost_1 ?? throw new ArgumentNullException("host");
		t0PcBxxehw4 = new ObservableCollection<LoadCaseDefinitionItem>();
		bPLcBiMaCKW();
		GcocBmoCPoN = new RelayCommand((object _) =>
		{
			lNAG4T0Kvpr.Add();
		});
		zSbcBjPfQLe = new RelayCommand((object _) =>
		{
			lNAG4T0Kvpr.Duplicate();
		}, (object _) => lNAG4T0Kvpr.Selected != null);
		mibcBNcpKU3 = new RelayCommand((object _) =>
		{
			lNAG4T0Kvpr.Delete();
		}, (object _) => lNAG4T0Kvpr.Selected != null && !lNAG4T0Kvpr.Selected.IsSelfWeight && lNAG4T0Kvpr.Selected.ComboCount == 0);
		Selected = Items.FirstOrDefault((LoadCaseDefinitionItem i) => i.Source != null && i.Source == iLoadCaseDisplayHost_1.SelectedDisplayLoadCase) ?? Items.FirstOrDefault();
	}

	private void bPLcBiMaCKW()
	{
		Items.Clear();
		int num = 1;
		foreach (HtRevitLoadCase revitLoadCase in CcgcBMQDPy9.Engine.RevitLoadCases)
		{
			LoadCaseDefinitionItem oA369ScvFpAkoltHbuP1 = new LoadCaseDefinitionItem
			{
				Source = revitLoadCase,
				Number = num++,
				Name = revitLoadCase.Name,
				Nature = ((!string.IsNullOrEmpty(revitLoadCase.Nature)) ? revitLoadCase.Nature : "Other"),
				IsSelfWeight = revitLoadCase.IsSelfWeight
			};
			hLlcBewE6Kf(oA369ScvFpAkoltHbuP1, revitLoadCase.LineLoadsCount + revitLoadCase.AreaLoadsCount, revitLoadCase.LineLoadsCount, revitLoadCase.AreaLoadsCount);
			Hook(oA369ScvFpAkoltHbuP1);
			Items.Add(oA369ScvFpAkoltHbuP1);
		}
	}

	private void Hook(LoadCaseDefinitionItem it)
	{
		it.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName != "IsSelfWeight" || !it.IsSelfWeight)
			{
				return;
			}
			foreach (LoadCaseDefinitionItem item in Items)
			{
				if (item != it && item.IsSelfWeight)
				{
					item.IsSelfWeight = false;
				}
			}
		};
	}

	private void hLlcBewE6Kf(LoadCaseDefinitionItem loadCaseDefinitionItem_1, int int_0, int int_1, int int_2)
	{
		loadCaseDefinitionItem_1.LoadCount = int_0;
		loadCaseDefinitionItem_1.ComboCount = Enumerable.Count(CcgcBMQDPy9.Engine.RevitCombinations, (HtRevitLoadCombination c) => c.Components.ContainsKey(loadCaseDefinitionItem_1.Name));
		List<string> list = new List<string>();
		if (int_0 > 0)
		{
			list.Add($"{int_1} tải thanh (q) · {int_2} tải mặt (p)");
		}
		if (loadCaseDefinitionItem_1.ComboCount > 0)
		{
			list.Add($"{loadCaseDefinitionItem_1.ComboCount} tổ hợp");
		}
		loadCaseDefinitionItem_1.UsageText = ((list.Count == 0) ? "chưa có tải, chưa dùng trong tổ hợp" : string.Join(" · ", list));
	}

	private void Add()
	{
		LoadCaseDefinitionItem oA369ScvFpAkoltHbuP1 = new LoadCaseDefinitionItem
		{
			Number = ((Items.Count == 0) ? 1 : (Items.Max((LoadCaseDefinitionItem i) => i.Number) + 1)),
			Name = UniqueName("CASE_1")
		};
		LoadCaseDefinitionItem? selected = Selected;
		object obj;
		if (selected == null)
		{
			obj = null;
		}
		else
		{
			obj = selected.Nature;
			if (obj != null)
			{
				goto IL_0078;
			}
		}
		obj = "Other";
		goto IL_0078;
		IL_0078:
		oA369ScvFpAkoltHbuP1.Nature = (string)obj;
		oA369ScvFpAkoltHbuP1.UsageText = "mới — chưa có tải";
		LoadCaseDefinitionItem oA369ScvFpAkoltHbuP2 = oA369ScvFpAkoltHbuP1;
		Hook(oA369ScvFpAkoltHbuP2);
		Items.Add(oA369ScvFpAkoltHbuP2);
		Selected = oA369ScvFpAkoltHbuP2;
	}

	private void Duplicate()
	{
		if (Selected != null)
		{
			LoadCaseDefinitionItem oA369ScvFpAkoltHbuP1 = new LoadCaseDefinitionItem
			{
				Number = Items.Max((LoadCaseDefinitionItem i) => i.Number) + 1,
				Name = UniqueName(Selected.Name + "_2"),
				Nature = Selected.Nature,
				UsageText = "mới — chưa có tải (tải không được sao chép)"
			};
			Hook(oA369ScvFpAkoltHbuP1);
			Items.Insert(Items.IndexOf(Selected) + 1, oA369ScvFpAkoltHbuP1);
			Selected = oA369ScvFpAkoltHbuP1;
		}
	}

	private void Delete()
	{
		if (Selected != null && !Selected.IsSelfWeight && Selected.ComboCount <= 0)
		{
			int val = Items.IndexOf(Selected);
			Items.Remove(Selected);
			Selected = ((Items.Count == 0) ? null : Items[Math.Min(val, Items.Count - 1)]);
		}
	}

	private string UniqueName(string baseName)
	{
		string gSWG4U48DDE = baseName;
		int num = 2;
		string value = baseName.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9').TrimEnd('_');
		while (Items.Any((LoadCaseDefinitionItem x) => string.Equals(x.Name.Trim(), gSWG4U48DDE, StringComparison.OrdinalIgnoreCase)))
		{
			gSWG4U48DDE = $"{value}_{num++}";
		}
		return gSWG4U48DDE;
	}

	public bool Validate(out string error)
	{
		foreach (LoadCaseDefinitionItem item in Items)
		{
			if (!string.IsNullOrEmpty(item.Error))
			{
				Selected = item;
				error = $"Trường hợp #{item.Number}: {item.Error}";
				return false;
			}
		}
		IGrouping<string, LoadCaseDefinitionItem> grouping = Items.GroupBy((LoadCaseDefinitionItem i) => i.Name.Trim(), StringComparer.OrdinalIgnoreCase).FirstOrDefault((IGrouping<string, LoadCaseDefinitionItem> g) => g.Count() > 1);
		if (grouping != null)
		{
			Selected = grouping.Last();
			error = "Tên trường hợp tải \"" + grouping.Key + "\" bị trùng.";
			return false;
		}
		IEnumerable<string> combos = CcgcBMQDPy9.Engine.RevitCombinations.Select((HtRevitLoadCombination c) => c.Name);
		LoadCaseDefinitionItem oA369ScvFpAkoltHbuP1 = Items.Where((LoadCaseDefinitionItem i) => i.Source == null).FirstOrDefault((LoadCaseDefinitionItem i) => combos.Contains(i.Name.Trim(), StringComparer.OrdinalIgnoreCase));
		if (oA369ScvFpAkoltHbuP1 != null)
		{
			Selected = oA369ScvFpAkoltHbuP1;
			error = "Tên \"" + oA369ScvFpAkoltHbuP1.Name + "\" đã được dùng cho một tổ hợp.";
			return false;
		}
		if (Enumerable.Count(Items, (LoadCaseDefinitionItem i) => i.IsSelfWeight) <= 1)
		{
			error = string.Empty;
			return true;
		}
		error = "Chỉ một trường hợp tải được tính trọng lượng bản thân.";
		return false;
	}

	public void cr1cBl8ci5t()
	{
		CcgcBMQDPy9.y1dhwPJkOZZ("Định nghĩa trường hợp tải");
		HashSet<HtRevitLoadCase> hnZG4erQrsp = new HashSet<HtRevitLoadCase>(from i in Items
			where i.Source != null
			select i.Source);
		foreach (HtRevitLoadCase item in CcgcBMQDPy9.Engine.RevitLoadCases.Where((HtRevitLoadCase c) => !hnZG4erQrsp.Contains(c)).ToList())
		{
			CcgcBMQDPy9.SelectedDisplayLoadCase = item;
			CcgcBMQDPy9.RHThwuH2nq0();
		}
		foreach (LoadCaseDefinitionItem item2 in Items.Where((LoadCaseDefinitionItem i) => i.Source == null))
		{
			CcgcBMQDPy9.tCqhw5ShKHH();
			HtRevitLoadCase selectedDisplayLoadCase = CcgcBMQDPy9.SelectedDisplayLoadCase;
			if (selectedDisplayLoadCase != null)
			{
				string name = selectedDisplayLoadCase.Name;
				selectedDisplayLoadCase.Name = item2.Name.Trim();
				int num = CcgcBMQDPy9.AvailableCaseItems.IndexOf(name);
				if (num >= 0)
				{
					CcgcBMQDPy9.AvailableCaseItems[num] = selectedDisplayLoadCase.Name;
				}
				item2.Source = selectedDisplayLoadCase;
			}
		}
		foreach (LoadCaseDefinitionItem item3 in Items)
		{
			if (item3.Source != null)
			{
				item3.Source.Nature = item3.Nature;
			}
		}
		HtRevitLoadCase htRevitLoadCase = Items.FirstOrDefault((LoadCaseDefinitionItem i) => i.IsSelfWeight)?.Source;
		if (htRevitLoadCase != null && !htRevitLoadCase.IsSelfWeight)
		{
			htRevitLoadCase.IsSelfWeight = true;
		}
		foreach (LoadCaseDefinitionItem item4 in Items.Where((LoadCaseDefinitionItem i) => !i.IsSelfWeight && i.Source != null && i.Source.IsSelfWeight))
		{
			item4.Source.IsSelfWeight = false;
		}
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(CcgcBMQDPy9.DisplayLoadCases);
		if (defaultView != null)
		{
			defaultView.Refresh();
		}
		CcgcBMQDPy9.CkThwIcNTNH();
		CcgcBMQDPy9.lxfhwSHmRO6();
		HtRevitLoadCase fhyG4lVh9io = Selected?.Source;
		bPLcBiMaCKW();
		Selected = Items.FirstOrDefault((LoadCaseDefinitionItem i) => i.Source == fhyG4lVh9io) ?? Items.FirstOrDefault();
	}

	internal static bool eA5bAU6zXODA6wOOM6Zi()
	{
		return lbXBff6zrjTq3qMoH5Zo == null;
	}
}
