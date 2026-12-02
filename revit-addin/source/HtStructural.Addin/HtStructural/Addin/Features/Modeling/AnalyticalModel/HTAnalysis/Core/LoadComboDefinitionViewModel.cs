using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class LoadComboDefinitionViewModel : ObservableObject
{
	private readonly ILoadComboHost pv3cBaZZL80;

	private HTAnalysisLoadComboDefinitionItem? XWFcBKIusgd;

	private List<HtRevitLoadCase> xCEcBEx4n9E = new List<HtRevitLoadCase>();

	[CompilerGenerated]
	private readonly ObservableCollection<HTAnalysisLoadComboDefinitionItem> W0gcB4MYOge;

	[CompilerGenerated]
	private readonly ICommand t3dcBonfdfC;

	[CompilerGenerated]
	private readonly ICommand X1scBkftDbC;

	[CompilerGenerated]
	private readonly ICommand u6ScBAfhpie;

	[CompilerGenerated]
	private readonly ICommand pYbcBFeUPLS;

	[CompilerGenerated]
	private readonly ICommand mhvcBYu2wd6;

	[CompilerGenerated]
	private readonly ICommand KF3cBdcI0G7;

	private static object dqBcpa6z1P2xoZZPwTJA;

	public ObservableCollection<HTAnalysisLoadComboDefinitionItem> Items
	{
		[CompilerGenerated]
		get
		{
			return W0gcB4MYOge;
		}
	}

	public HTAnalysisLoadComboDefinitionItem? Selected
	{
		get
		{
			return XWFcBKIusgd;
		}
		set
		{
			if (XWFcBKIusgd != value)
			{
				XWFcBKIusgd = value;
				OnPropertyChanged("Selected");
				OnPropertyChanged("HasSelection");
				OnPropertyChanged("SelectedUsageText");
			}
		}
	}

	public bool HasSelection => XWFcBKIusgd != null;

	public string SelectedUsageText
	{
		get
		{
			if (XWFcBKIusgd == null)
			{
				return string.Empty;
			}
			HTAnalysisLoadComboDefinitionItem hTAnalysisLoadComboDefinitionItem2 = oPOcB73ThMQ(XWFcBKIusgd);
			string text = ((!XWFcBKIusgd.IsRun) ? "không chạy" : "chạy khi tính toán");
			if (hTAnalysisLoadComboDefinitionItem2 != null)
			{
				return "nằm trong tổ hợp bao " + hTAnalysisLoadComboDefinitionItem2.Name + " · " + text;
			}
			return "chưa nằm trong tổ hợp bao nào · " + text;
		}
	}

	public ICommand AddCommand
	{
		[CompilerGenerated]
		get
		{
			return t3dcBonfdfC;
		}
	}

	public ICommand DuplicateCommand
	{
		[CompilerGenerated]
		get
		{
			return X1scBkftDbC;
		}
	}

	public ICommand DeleteCommand
	{
		[CompilerGenerated]
		get
		{
			return u6ScBAfhpie;
		}
	}

	public ICommand GenerateTcvnCommand
	{
		[CompilerGenerated]
		get
		{
			return pYbcBFeUPLS;
		}
	}

	public ICommand SelectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return mhvcBYu2wd6;
		}
	}

	public ICommand ClearAllCommand
	{
		[CompilerGenerated]
		get
		{
			return KF3cBdcI0G7;
		}
	}

	public LoadComboDefinitionViewModel(ILoadComboHost iLoadComboHost_1)
	{
		LoadComboDefinitionViewModel A3MG45QsQYD = this;
		pv3cBaZZL80 = iLoadComboHost_1 ?? throw new ArgumentNullException("host");
		W0gcB4MYOge = new ObservableCollection<HTAnalysisLoadComboDefinitionItem>();
		Q2jcBuPUM4l();
		t3dcBonfdfC = new RelayCommand((object _) =>
		{
			A3MG45QsQYD.Add();
		});
		X1scBkftDbC = new RelayCommand((object _) =>
		{
			A3MG45QsQYD.Duplicate();
		}, (object _) => A3MG45QsQYD.Selected != null);
		u6ScBAfhpie = new RelayCommand((object _) =>
		{
			A3MG45QsQYD.Delete();
		}, (object _) => A3MG45QsQYD.Selected != null && A3MG45QsQYD.oPOcB73ThMQ(A3MG45QsQYD.Selected) == null);
		pYbcBFeUPLS = new RelayCommand((object _) =>
		{
			A3MG45QsQYD.ihrcBqjjbC8();
		});
		mhvcBYu2wd6 = new RelayCommand((object _) =>
		{
			A3MG45QsQYD.Ym0cBO6Z04q(bool_0: true);
		}, (object _) => A3MG45QsQYD.Selected != null);
		KF3cBdcI0G7 = new RelayCommand((object _) =>
		{
			A3MG45QsQYD.Ym0cBO6Z04q(bool_0: false);
		}, (object _) => A3MG45QsQYD.Selected != null);
		Selected = Items.FirstOrDefault((HTAnalysisLoadComboDefinitionItem i) => i.Source != null && i.Source == iLoadComboHost_1.SelectedCombo) ?? Items.FirstOrDefault();
	}

	private void Q2jcBuPUM4l()
	{
		xCEcBEx4n9E = pv3cBaZZL80.Engine.RevitLoadCases.ToList();
		Items.Clear();
		foreach (HtRevitLoadCombination revitCombination in pv3cBaZZL80.Engine.RevitCombinations)
		{
			HTAnalysisLoadComboDefinitionItem hTAnalysisLoadComboDefinitionItem2 = new HTAnalysisLoadComboDefinitionItem
			{
				Source = revitCombination,
				OriginalName = revitCombination.Name,
				Name = revitCombination.Name,
				Type = (string.Equals(revitCombination.Type, "Envelope", StringComparison.OrdinalIgnoreCase) ? "Envelope" : "Combination"),
				State = (string.Equals(revitCombination.State, "SLS", StringComparison.OrdinalIgnoreCase) ? "SLS" : "ULS"),
				IsRun = revitCombination.IsRun
			};
			foreach (KeyValuePair<string, double> component in revitCombination.Components)
			{
				hTAnalysisLoadComboDefinitionItem2.Factors[component.Key] = component.Value;
			}
			Hook(hTAnalysisLoadComboDefinitionItem2);
			Items.Add(hTAnalysisLoadComboDefinitionItem2);
		}
		foreach (HTAnalysisLoadComboDefinitionItem item in Items)
		{
			HjHcB1G4UDb(item);
		}
	}

	private void Hook(HTAnalysisLoadComboDefinitionItem it)
	{
		it.TypeChanged += (HTAnalysisLoadComboDefinitionItem x) =>
		{
			HjHcB1G4UDb(x);
		};
		it.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "Name")
			{
				it.OlOcBQPyoVR();
			}
			if (e.PropertyName == "IsRun" && it == Selected)
			{
				OnPropertyChanged("SelectedUsageText");
			}
		};
	}

	private void HjHcB1G4UDb(HTAnalysisLoadComboDefinitionItem hTAnalysisLoadComboDefinitionItem_1)
	{
		foreach (LoadComboCaseItem row in hTAnalysisLoadComboDefinitionItem_1.Rows)
		{
			if (!row.Include)
			{
				hTAnalysisLoadComboDefinitionItem_1.Factors.Remove(row.Name);
			}
			else
			{
				hTAnalysisLoadComboDefinitionItem_1.Factors[row.Name] = row.Factor;
			}
		}
		hTAnalysisLoadComboDefinitionItem_1.Rows.Clear();
		IEnumerable<(string Name, string, double)> enumerable2;
		if (hTAnalysisLoadComboDefinitionItem_1.IsEnvelope)
		{
			IEnumerable<(string, string, double)> enumerable = from x in Items
				where x != hTAnalysisLoadComboDefinitionItem_1 && !x.IsEnvelope
				select (Name: x.Name, GroupName: x.GroupName, 1.0);
			enumerable2 = enumerable;
		}
		else
		{
			enumerable2 = xCEcBEx4n9E.Select((HtRevitLoadCase c) => (Name: c.Name, NatureText(c.Nature), (!c.IsSelfWeight) ? 1.0 : 1.1));
		}
		foreach (var item4 in enumerable2)
		{
			string item = item4.Name;
			string item2 = item4.Item2;
			double item3 = item4.Item3;
			bool flag = hTAnalysisLoadComboDefinitionItem_1.Factors.TryGetValue(item, out var value);
			LoadComboCaseItem loadComboCaseItem = new LoadComboCaseItem
			{
				Name = item,
				Kind = item2,
				Include = flag,
				Factor = (flag ? value : item3)
			};
			loadComboCaseItem.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				hTAnalysisLoadComboDefinitionItem_1.OlOcBQPyoVR();
			};
			hTAnalysisLoadComboDefinitionItem_1.Rows.Add(loadComboCaseItem);
		}
		hTAnalysisLoadComboDefinitionItem_1.OlOcBQPyoVR();
	}

	private static string NatureText(string? nature)
	{
		return nature switch
		{
			"Dead" => "Tĩnh tải", 
			"Live" => "Hoạt tải", 
			"Seismic" => "Động đất", 
			"Wind" => "Gió", 
			_ => "Khác", 
		};
	}

	private HTAnalysisLoadComboDefinitionItem? oPOcB73ThMQ(HTAnalysisLoadComboDefinitionItem hTAnalysisLoadComboDefinitionItem_1)
	{
		return Items.FirstOrDefault((HTAnalysisLoadComboDefinitionItem e) => e != hTAnalysisLoadComboDefinitionItem_1 && e.IsEnvelope && e.Rows.Any((LoadComboCaseItem r) => r.Include && string.Equals(r.Name, hTAnalysisLoadComboDefinitionItem_1.Name, StringComparison.OrdinalIgnoreCase)));
	}

	private void Add()
	{
		HTAnalysisLoadComboDefinitionItem hTAnalysisLoadComboDefinitionItem2 = new HTAnalysisLoadComboDefinitionItem
		{
			Name = UniqueName("COMB")
		};
		HTAnalysisLoadComboDefinitionItem? selected = Selected;
		object obj;
		if (selected != null)
		{
			obj = selected.State;
			if (obj != null)
			{
				goto IL_0034;
			}
		}
		else
		{
			obj = null;
		}
		obj = "ULS";
		goto IL_0034;
		IL_0034:
		hTAnalysisLoadComboDefinitionItem2.State = (string)obj;
		HTAnalysisLoadComboDefinitionItem hTAnalysisLoadComboDefinitionItem3 = hTAnalysisLoadComboDefinitionItem2;
		Hook(hTAnalysisLoadComboDefinitionItem3);
		Items.Add(hTAnalysisLoadComboDefinitionItem3);
		HjHcB1G4UDb(hTAnalysisLoadComboDefinitionItem3);
		Selected = hTAnalysisLoadComboDefinitionItem3;
	}

	private void Duplicate()
	{
		if (Selected == null)
		{
			return;
		}
		HTAnalysisLoadComboDefinitionItem selected = Selected;
		HTAnalysisLoadComboDefinitionItem hTAnalysisLoadComboDefinitionItem2 = new HTAnalysisLoadComboDefinitionItem
		{
			Name = UniqueName(selected.Name + "_"),
			Type = selected.Type,
			State = selected.State,
			IsRun = selected.IsRun
		};
		foreach (LoadComboCaseItem item in selected.Rows.Where((LoadComboCaseItem r) => r.Include))
		{
			hTAnalysisLoadComboDefinitionItem2.Factors[item.Name] = item.Factor;
		}
		Hook(hTAnalysisLoadComboDefinitionItem2);
		Items.Insert(Items.IndexOf(selected) + 1, hTAnalysisLoadComboDefinitionItem2);
		HjHcB1G4UDb(hTAnalysisLoadComboDefinitionItem2);
		Selected = hTAnalysisLoadComboDefinitionItem2;
	}

	private void Delete()
	{
		if (Selected == null || oPOcB73ThMQ(Selected) != null)
		{
			return;
		}
		int val = Items.IndexOf(Selected);
		Items.Remove(Selected);
		Selected = ((Items.Count != 0) ? Items[Math.Min(val, Items.Count - 1)] : null);
		foreach (HTAnalysisLoadComboDefinitionItem item in Items.Where((HTAnalysisLoadComboDefinitionItem x) => x.IsEnvelope))
		{
			HjHcB1G4UDb(item);
		}
	}

	private void Ym0cBO6Z04q(bool bool_0)
	{
		if (Selected == null)
		{
			return;
		}
		foreach (LoadComboCaseItem row in Selected.Rows)
		{
			row.Include = bool_0;
		}
	}

	private void ihrcBqjjbC8()
	{
		if (MessageBox.Show("Sinh lại tổ hợp theo TCVN 2737:2023 sẽ thay bộ tổ hợp hiện có trong mô hình và bỏ các thay đổi chưa áp dụng trong hộp thoại này. Tiếp tục?", "Tổ hợp tải trọng", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
		{
			pv3cBaZZL80.h31hwyQkiks();
			Q2jcBuPUM4l();
			Selected = Items.FirstOrDefault();
		}
	}

	private string UniqueName(string stem)
	{
		int num = 1;
		string UZYG4OOHd9B;
		do
		{
			UZYG4OOHd9B = $"{stem}{num++}";
		}
		while (Items.Any((HTAnalysisLoadComboDefinitionItem x) => string.Equals(x.Name.Trim(), UZYG4OOHd9B, StringComparison.OrdinalIgnoreCase)) || xCEcBEx4n9E.Any((HtRevitLoadCase c) => string.Equals(c.Name, UZYG4OOHd9B, StringComparison.OrdinalIgnoreCase)));
		return UZYG4OOHd9B;
	}

	public bool Validate(out string error)
	{
		foreach (HTAnalysisLoadComboDefinitionItem LfTG4gjP2V3 in Items)
		{
			if (!string.IsNullOrWhiteSpace(LfTG4gjP2V3.Name))
			{
				if (LfTG4gjP2V3.Rows.Any((LoadComboCaseItem r) => r.Include))
				{
					if (xCEcBEx4n9E.Any((HtRevitLoadCase c) => string.Equals(c.Name, LfTG4gjP2V3.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
					{
						Selected = LfTG4gjP2V3;
						error = "Tên \"" + LfTG4gjP2V3.Name + "\" trùng với một trường hợp tải.";
						return false;
					}
					continue;
				}
				Selected = LfTG4gjP2V3;
				error = "Tổ hợp \"" + LfTG4gjP2V3.Name + "\" chưa có thành phần nào.";
				return false;
			}
			Selected = LfTG4gjP2V3;
			error = "Tên tổ hợp không được để trống.";
			return false;
		}
		IGrouping<string, HTAnalysisLoadComboDefinitionItem> grouping = Items.GroupBy((HTAnalysisLoadComboDefinitionItem i) => i.Name.Trim(), StringComparer.OrdinalIgnoreCase).FirstOrDefault((IGrouping<string, HTAnalysisLoadComboDefinitionItem> g) => g.Count() > 1);
		if (grouping == null)
		{
			error = string.Empty;
			return true;
		}
		Selected = grouping.Last();
		error = "Tên tổ hợp \"" + grouping.Key + "\" bị trùng.";
		return false;
	}

	public void wSKcBgRVIaH()
	{
		pv3cBaZZL80.y1dhwPJkOZZ("Định nghĩa tổ hợp tải");
		HtFemEngine engine = pv3cBaZZL80.Engine;
		FemSolverModel femModel = engine.FemModel;
		HashSet<HtRevitLoadCombination> HwXG4ElsnEy = new HashSet<HtRevitLoadCombination>(from i in Items
			where i.Source != null
			select i.Source);
		foreach (HtRevitLoadCombination item in engine.RevitCombinations.Where((HtRevitLoadCombination c) => !HwXG4ElsnEy.Contains(c)).ToList())
		{
			pv3cBaZZL80.rUShwOQA65r(item);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (HTAnalysisLoadComboDefinitionItem item2 in Items.Where((HTAnalysisLoadComboDefinitionItem i) => i.Source != null && !string.Equals(i.OriginalName, i.Name.Trim(), StringComparison.Ordinal)))
		{
			dictionary[item2.OriginalName] = item2.Name.Trim();
		}
		int num = ((engine.RevitCombinations.Count == 0) ? 1 : (engine.RevitCombinations.Max((HtRevitLoadCombination c) => c.Id) + 1));
		foreach (HTAnalysisLoadComboDefinitionItem item3 in Items)
		{
			HtRevitLoadCombination htRevitLoadCombination = item3.Source;
			if (htRevitLoadCombination == null)
			{
				htRevitLoadCombination = new HtRevitLoadCombination
				{
					Id = num++
				};
				engine.RevitCombinations.Add(htRevitLoadCombination);
				pv3cBaZZL80.DisplayLoadCombos.Add(htRevitLoadCombination);
				item3.Source = htRevitLoadCombination;
			}
			else if (femModel != null && item3.OriginalName != null)
			{
				femModel.Combinations.Remove(item3.OriginalName);
			}
			htRevitLoadCombination.Name = item3.Name.Trim();
			htRevitLoadCombination.Type = item3.Type;
			htRevitLoadCombination.State = item3.State;
			htRevitLoadCombination.IsRun = item3.IsRun;
			htRevitLoadCombination.FormulaDisplay = null;
			htRevitLoadCombination.Components.Clear();
			foreach (LoadComboCaseItem item4 in item3.Rows.Where((LoadComboCaseItem r) => r.Include))
			{
				string key = (dictionary.TryGetValue(item4.Name, out var value) ? value : item4.Name);
				htRevitLoadCombination.Components[key] = (item3.IsEnvelope ? 1.0 : item4.Factor);
			}
			if (femModel != null)
			{
				femModel.Combinations[htRevitLoadCombination.Name] = htRevitLoadCombination;
			}
			item3.OriginalName = htRevitLoadCombination.Name;
		}
		string activeCase = pv3cBaZZL80.ActiveCase;
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(pv3cBaZZL80.DisplayLoadCombos);
		if (defaultView != null)
		{
			defaultView.Refresh();
		}
		pv3cBaZZL80.mlVhwXq74Hw();
		pv3cBaZZL80.lxfhwSHmRO6();
		if (!string.IsNullOrEmpty(activeCase))
		{
			string text = (dictionary.TryGetValue(activeCase, out var value2) ? value2 : activeCase);
			if (pv3cBaZZL80.AvailableCaseItems.Contains(text))
			{
				pv3cBaZZL80.ActiveCase = text;
			}
		}
		HtRevitLoadCombination G4mG44UDWvj = Selected?.Source;
		Q2jcBuPUM4l();
		Selected = Items.FirstOrDefault((HTAnalysisLoadComboDefinitionItem i) => i.Source == G4mG44UDWvj) ?? Items.FirstOrDefault();
	}

	internal static bool y3wTYo6z7rcYBc1V3Ymo()
	{
		return dqBcpa6z1P2xoZZPwTJA == null;
	}
}
