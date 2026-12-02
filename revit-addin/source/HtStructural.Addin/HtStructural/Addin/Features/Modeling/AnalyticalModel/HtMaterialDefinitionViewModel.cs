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

public class HtMaterialDefinitionViewModel : ObservableObject
{
	private readonly IMaterialDefinitionHost yt2cv8lfW9C;

	private MaterialDefinitionItem? KD3cv5WVSGU;

	[CompilerGenerated]
	private readonly ObservableCollection<MaterialDefinitionItem> TrscvubSx4E;

	[CompilerGenerated]
	private readonly ICommand DSNcv1s6vjb;

	[CompilerGenerated]
	private readonly ICommand WpMcv75qX9A;

	[CompilerGenerated]
	private readonly ICommand hMvcvOW3PqC;

	[CompilerGenerated]
	private readonly ICommand mFCcvqbfpW4;

	private static object kTKQgP6zDg2mRAc1V79Y;

	public ObservableCollection<MaterialDefinitionItem> Items
	{
		[CompilerGenerated]
		get
		{
			return TrscvubSx4E;
		}
	}

	public MaterialDefinitionItem? Selected
	{
		get
		{
			return KD3cv5WVSGU;
		}
		set
		{
			if (KD3cv5WVSGU != value)
			{
				KD3cv5WVSGU = value;
				OnPropertyChanged("Selected");
				OnPropertyChanged("HasSelection");
			}
		}
	}

	public bool HasSelection => KD3cv5WVSGU != null;

	public ICommand AddCommand
	{
		[CompilerGenerated]
		get
		{
			return DSNcv1s6vjb;
		}
	}

	public ICommand DuplicateCommand
	{
		[CompilerGenerated]
		get
		{
			return WpMcv75qX9A;
		}
	}

	public ICommand DeleteCommand
	{
		[CompilerGenerated]
		get
		{
			return hMvcvOW3PqC;
		}
	}

	public ICommand LibraryCommand
	{
		[CompilerGenerated]
		get
		{
			return mFCcvqbfpW4;
		}
	}

	public HtMaterialDefinitionViewModel(IMaterialDefinitionHost iMaterialDefinitionHost_1)
	{
		HtMaterialDefinitionViewModel xYsGEoIpe5Q = this;
		yt2cv8lfW9C = iMaterialDefinitionHost_1 ?? throw new ArgumentNullException("host");
		TrscvubSx4E = new ObservableCollection<MaterialDefinitionItem>(iMaterialDefinitionHost_1.DefinedMaterials.Select(MaterialDefinitionItem.YXUcv9UyyRf));
		eQfcvfVTQhg();
		DSNcv1s6vjb = new RelayCommand((object _) =>
		{
			xYsGEoIpe5Q.Add();
		});
		WpMcv75qX9A = new RelayCommand((object _) =>
		{
			xYsGEoIpe5Q.Duplicate();
		}, (object _) => xYsGEoIpe5Q.Selected != null);
		hMvcvOW3PqC = new RelayCommand((object _) =>
		{
			xYsGEoIpe5Q.Delete();
		}, (object _) => xYsGEoIpe5Q.Selected != null && xYsGEoIpe5Q.Selected.UsageCount == 0);
		mFCcvqbfpW4 = new RelayCommand((object _) =>
		{
			xYsGEoIpe5Q.GuOcv2kPZZg();
		});
		Selected = Items.FirstOrDefault((MaterialDefinitionItem i) => i.Source != null && i.Source == iMaterialDefinitionHost_1.SelectedBeamMaterial) ?? Items.FirstOrDefault();
	}

	private void Add()
	{
		MaterialDefinitionItem? selected = Selected;
		object obj;
		if (selected == null)
		{
			obj = null;
		}
		else
		{
			obj = selected.Kind;
			if (obj != null)
			{
				goto IL_0012;
			}
		}
		obj = "Concrete";
		goto IL_0012;
		IL_0012:
		string text = (string)obj;
		MaterialDefinitionItem materialDefinitionItem = MaterialDefinitionItem.YXUcv9UyyRf(HMNcvSRL8n2(text).First());
		materialDefinitionItem.Source = null;
		materialDefinitionItem.OriginalName = null;
		MaterialDefinitionItem materialDefinitionItem2 = materialDefinitionItem;
		HtMaterialDefinitionViewModel htMaterialDefinitionViewModel2 = this;
		string baseName;
		if (text == "Concrete")
		{
			baseName = "BT_moi";
		}
		else
		{
			baseName = ((!(text == "Steel")) ? "CT_moi" : "Thep_moi");
		}
		materialDefinitionItem2.Name = htMaterialDefinitionViewModel2.UniqueName(baseName);
		Items.Add(materialDefinitionItem);
		Selected = materialDefinitionItem;
	}

	private void Duplicate()
	{
		if (Selected != null)
		{
			MaterialDefinitionItem materialDefinitionItem = Selected.LoTcvxcZI1j(UniqueName(Selected.Name + " (sao)"));
			Items.Insert(Items.IndexOf(Selected) + 1, materialDefinitionItem);
			Selected = materialDefinitionItem;
		}
	}

	private void Delete()
	{
		if (Selected != null && Selected.UsageCount <= 0)
		{
			int val = Items.IndexOf(Selected);
			Items.Remove(Selected);
			Selected = ((Items.Count == 0) ? null : Items[Math.Min(val, Items.Count - 1)]);
		}
	}

	private void GuOcv2kPZZg()
	{
		MaterialDefinitionItem materialDefinitionItem = null;
		foreach (HtMaterialDefinition m in yX3cvWGheNj())
		{
			if (!Items.Any((MaterialDefinitionItem i) => string.Equals(i.Name.Trim(), m.Name, StringComparison.OrdinalIgnoreCase)))
			{
				MaterialDefinitionItem materialDefinitionItem2 = MaterialDefinitionItem.YXUcv9UyyRf(m);
				materialDefinitionItem2.Source = null;
				materialDefinitionItem2.OriginalName = null;
				Items.Add(materialDefinitionItem2);
				materialDefinitionItem = materialDefinitionItem2;
			}
		}
		if (materialDefinitionItem != null)
		{
			Selected = materialDefinitionItem;
		}
	}

	private string UniqueName(string baseName)
	{
		string b3fGEut6LTq = baseName;
		int num = 2;
		while (Items.Any((MaterialDefinitionItem x) => string.Equals(x.Name.Trim(), b3fGEut6LTq, StringComparison.OrdinalIgnoreCase)))
		{
			b3fGEut6LTq = $"{baseName} {num++}";
		}
		return b3fGEut6LTq;
	}

	private void eQfcvfVTQhg()
	{
		foreach (MaterialDefinitionItem item in Items)
		{
			string JGlGE7WS9pZ = item.OriginalName ?? item.Name;
			List<HtSectionCatalogItem> list = yt2cv8lfW9C.CatalogSections.Where((HtSectionCatalogItem s) => string.Equals(s.MaterialName, JGlGE7WS9pZ, StringComparison.OrdinalIgnoreCase)).ToList();
			List<string> list2 = new List<string>();
			if (list.Count > 0)
			{
				list2.Add($"{list.Count} tiết diện ({list.Sum((HtSectionCatalogItem s) => s.Count)} phần tử)");
			}
			List<string> list3 = new List<string>();
			if (item.Source != null)
			{
				if (item.Source == yt2cv8lfW9C.SelectedBeamMaterial)
				{
					list3.Add("dầm");
				}
				if (item.Source == yt2cv8lfW9C.SelectedColumnMaterial)
				{
					list3.Add("cột");
				}
				if (item.Source == yt2cv8lfW9C.SelectedSlabMaterial)
				{
					list3.Add("sàn");
				}
				if (item.Source == yt2cv8lfW9C.SelectedRebarMaterial)
				{
					list3.Add("cốt thép");
				}
			}
			if (list3.Count > 0)
			{
				list2.Add("mặc định cho " + string.Join(", ", list3));
			}
			item.UsageCount = list.Count + list3.Count;
			item.UsageText = ((list2.Count != 0) ? string.Join(" · ", list2) : "chưa dùng — có thể xóa");
		}
	}

	public bool Validate(out string error)
	{
		foreach (MaterialDefinitionItem item in Items)
		{
			string error2 = item.Error;
			if (!string.IsNullOrEmpty(error2))
			{
				Selected = item;
				error = "Vật liệu \"" + item.Name + "\": " + error2;
				return false;
			}
		}
		IGrouping<string, MaterialDefinitionItem> grouping = Items.GroupBy((MaterialDefinitionItem i) => i.Name.Trim(), StringComparer.OrdinalIgnoreCase).FirstOrDefault((IGrouping<string, MaterialDefinitionItem> g) => g.Count() > 1);
		if (grouping != null)
		{
			Selected = grouping.Last();
			error = "Tên vật liệu \"" + grouping.Key + "\" bị trùng.";
			return false;
		}
		error = string.Empty;
		return true;
	}

	public void xbHcvIatrqC()
	{
		yt2cv8lfW9C.y1dhwPJkOZZ("Định nghĩa vật liệu");
		List<HtMaterialDefinition> list = new List<HtMaterialDefinition>();
		foreach (MaterialDefinitionItem item in Items)
		{
			HtMaterialDefinition htMaterialDefinition2 = item.Source ?? new HtMaterialDefinition();
			string fJ6GEFAC0O8 = item.OriginalName;
			item.gLhcvmZlhMs(htMaterialDefinition2);
			if (!string.IsNullOrEmpty(fJ6GEFAC0O8) && !string.Equals(fJ6GEFAC0O8, htMaterialDefinition2.Name, StringComparison.Ordinal))
			{
				foreach (HtSectionCatalogItem item2 in yt2cv8lfW9C.CatalogSections.Where((HtSectionCatalogItem s) => s.MaterialName == fJ6GEFAC0O8))
				{
					item2.MaterialName = htMaterialDefinition2.Name;
					item2.ConcreteMaterial = htMaterialDefinition2.ComboDisplay;
				}
			}
			item.Source = htMaterialDefinition2;
			item.OriginalName = htMaterialDefinition2.Name;
			list.Add(htMaterialDefinition2);
		}
		DVicvy55for(yt2cv8lfW9C.DefinedMaterials, list);
		DVicvy55for(yt2cv8lfW9C.ConcreteMaterials, list.Where((HtMaterialDefinition m) => m.Type == "Concrete"));
		DVicvy55for(yt2cv8lfW9C.SteelMaterials, list.Where((HtMaterialDefinition m) => m.Type == "Steel"));
		DVicvy55for(yt2cv8lfW9C.RebarMaterials, list.Where((HtMaterialDefinition m) => m.Type == "Rebar"));
		DVicvy55for(yt2cv8lfW9C.AllStructuralMaterials, list.Where((HtMaterialDefinition m) => m.Type != "Rebar"));
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(yt2cv8lfW9C.DefinedMaterials);
		if (defaultView != null)
		{
			defaultView.Refresh();
		}
		ICollectionView defaultView2 = CollectionViewSource.GetDefaultView(yt2cv8lfW9C.ConcreteMaterials);
		if (defaultView2 != null)
		{
			defaultView2.Refresh();
		}
		ICollectionView defaultView3 = CollectionViewSource.GetDefaultView(yt2cv8lfW9C.SteelMaterials);
		if (defaultView3 != null)
		{
			defaultView3.Refresh();
		}
		ICollectionView defaultView4 = CollectionViewSource.GetDefaultView(yt2cv8lfW9C.RebarMaterials);
		if (defaultView4 != null)
		{
			defaultView4.Refresh();
		}
		ICollectionView defaultView5 = CollectionViewSource.GetDefaultView(yt2cv8lfW9C.AllStructuralMaterials);
		if (defaultView5 != null)
		{
			defaultView5.Refresh();
		}
		yt2cv8lfW9C.VoshwQOq6hx();
		eQfcvfVTQhg();
	}

	private static void DVicvy55for(ObservableCollection<HtMaterialDefinition> observableCollection_1, IEnumerable<HtMaterialDefinition> ienumerable_0)
	{
		List<HtMaterialDefinition> list = ienumerable_0.ToList();
		for (int num = observableCollection_1.Count - 1; num >= 0; num--)
		{
			if (!list.Contains(observableCollection_1[num]))
			{
				observableCollection_1.RemoveAt(num);
			}
		}
		foreach (HtMaterialDefinition item in list)
		{
			if (!observableCollection_1.Contains(item))
			{
				observableCollection_1.Add(item);
			}
		}
	}

	private static IEnumerable<HtMaterialDefinition> HMNcvSRL8n2(string string_0)
	{
		return from m in yX3cvWGheNj()
			where m.Type == string_0
			select m;
	}

	public static IEnumerable<HtMaterialDefinition> yX3cvWGheNj()
	{
		yield return new HtMaterialDefinition
		{
			Name = "B20",
			Type = "Concrete",
			E = 27500000.0,
			Nu = 0.2,
			Density = 25.0,
			Rb = 11.5,
			Rbt = 0.9
		};
		yield return new HtMaterialDefinition
		{
			Name = "B15",
			Type = "Concrete",
			E = 24000000.0,
			Nu = 0.2,
			Density = 25.0,
			Rb = 8.5,
			Rbt = 0.75
		};
		yield return new HtMaterialDefinition
		{
			Name = "B22.5 (M300)",
			Type = "Concrete",
			E = 29000000.0,
			Nu = 0.2,
			Density = 25.0,
			Rb = 13.0,
			Rbt = 0.98
		};
		yield return new HtMaterialDefinition
		{
			Name = "B25",
			Type = "Concrete",
			E = 30000000.0,
			Nu = 0.2,
			Density = 25.0,
			Rb = 14.5,
			Rbt = 1.05
		};
		yield return new HtMaterialDefinition
		{
			Name = "B30",
			Type = "Concrete",
			E = 32500000.0,
			Nu = 0.2,
			Density = 25.0,
			Rb = 17.0,
			Rbt = 1.15
		};
		yield return new HtMaterialDefinition
		{
			Name = "B35",
			Type = "Concrete",
			E = 34500000.0,
			Nu = 0.2,
			Density = 25.0,
			Rb = 19.5,
			Rbt = 1.3
		};
		yield return new HtMaterialDefinition
		{
			Name = "B40",
			Type = "Concrete",
			E = 36000000.0,
			Nu = 0.2,
			Density = 25.0,
			Rb = 22.0,
			Rbt = 1.4
		};
		yield return new HtMaterialDefinition
		{
			Name = "CB400-V",
			Type = "Rebar",
			E = 200000000.0,
			Rs = 350.0
		};
		yield return new HtMaterialDefinition
		{
			Name = "CB240-T",
			Type = "Rebar",
			E = 200000000.0,
			Rs = 210.0
		};
		yield return new HtMaterialDefinition
		{
			Name = "CB300-V",
			Type = "Rebar",
			E = 200000000.0,
			Rs = 260.0
		};
		yield return new HtMaterialDefinition
		{
			Name = "CB500-V",
			Type = "Rebar",
			E = 200000000.0,
			Rs = 435.0
		};
		yield return new HtMaterialDefinition
		{
			Name = "SS400",
			Type = "Steel",
			E = 206000000.0,
			Nu = 0.3,
			Density = 78.5,
			Fy = 235.0,
			Fu = 400.0
		};
		yield return new HtMaterialDefinition
		{
			Name = "Q235",
			Type = "Steel",
			E = 206000000.0,
			Nu = 0.3,
			Density = 78.5,
			Fy = 235.0,
			Fu = 370.0
		};
		yield return new HtMaterialDefinition
		{
			Name = "Q345",
			Type = "Steel",
			E = 206000000.0,
			Nu = 0.3,
			Density = 78.5,
			Fy = 345.0,
			Fu = 490.0
		};
		yield return new HtMaterialDefinition
		{
			Name = "A36",
			Type = "Steel",
			E = 200000000.0,
			Nu = 0.3,
			Density = 78.5,
			Fy = 250.0,
			Fu = 400.0
		};
		yield return new HtMaterialDefinition
		{
			Name = "A572 Gr50",
			Type = "Steel",
			E = 200000000.0,
			Nu = 0.3,
			Density = 78.5,
			Fy = 345.0,
			Fu = 450.0
		};
	}

	internal static bool Rtgt276zbB47a1bIUx5g()
	{
		return kTKQgP6zDg2mRAc1V79Y == null;
	}
}
