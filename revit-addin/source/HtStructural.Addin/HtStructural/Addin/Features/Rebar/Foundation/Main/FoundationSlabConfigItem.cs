using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.Main;

public class FoundationSlabConfigItem : ObservableObject
{
	private FoundationSlabConfigData EaoeeJIfRU5;

	private string AHbeeDxBQr8;

	private ObservableCollection<FoundationRebarDetailItem> vLfeebatn7g;

	private static object DjrKCqQ9U0EqQ40Kmu5R;

	public FoundationSlabConfigData OriginalData => EaoeeJIfRU5;

	public string FoundationMark => Path.GetFileNameWithoutExtension(AHbeeDxBQr8);

	public string Mark
	{
		get
		{
			return EaoeeJIfRU5.Mark;
		}
		set
		{
			if (EaoeeJIfRU5.Mark != value)
			{
				EaoeeJIfRU5.Mark = value;
				OnPropertyChanged("Mark");
			}
		}
	}

	public DateTime LastSaved
	{
		get
		{
			return EaoeeJIfRU5.LastSaved;
		}
		set
		{
			if (EaoeeJIfRU5.LastSaved != value)
			{
				EaoeeJIfRU5.LastSaved = value;
				OnPropertyChanged("LastSaved");
			}
		}
	}

	public string FullPath
	{
		get
		{
			return AHbeeDxBQr8;
		}
		set
		{
			AHbeeDxBQr8 = value;
			OnPropertyChanged("FullPath");
		}
	}

	public string CoverSummary => $"T:{EaoeeJIfRU5.CoverTop}/B:{EaoeeJIfRU5.CoverBottom}/S:{EaoeeJIfRU5.CoverSide}";

	public string TopRebarSummary
	{
		get
		{
			if (EaoeeJIfRU5.TopRebarList == null || !EaoeeJIfRU5.TopRebarList.Any((FoundationRebarSetConfig r) => r.IsEnabled))
			{
				return "None";
			}
			return string.Join("; ", from r in EaoeeJIfRU5.TopRebarList
				where r.IsEnabled
				select $"{r.Direction}:D{r.Diameter}@{r.Spacing}");
		}
	}

	public string BottomRebarSummary
	{
		get
		{
			if (EaoeeJIfRU5.BottomRebarList == null || !EaoeeJIfRU5.BottomRebarList.Any((FoundationRebarSetConfig r) => r.IsEnabled))
			{
				return "None";
			}
			return string.Join("; ", from r in EaoeeJIfRU5.BottomRebarList
				where r.IsEnabled
				select $"{r.Direction}:D{r.Diameter}@{r.Spacing}");
		}
	}

	public string ReinforceSummary
	{
		get
		{
			if (EaoeeJIfRU5.BottomReinforceList == null || !EaoeeJIfRU5.BottomReinforceList.Any((FoundationReinforceConfig r) => r.IsEnabled))
			{
				return "None";
			}
			IEnumerable<FoundationReinforceConfig> source = EaoeeJIfRU5.BottomReinforceList.Where((FoundationReinforceConfig r) => r.IsEnabled);
			return $"{source.Count()} zones";
		}
	}

	public ObservableCollection<FoundationRebarDetailItem> SortedRebarDetails
	{
		get
		{
			if (vLfeebatn7g == null)
			{
				JPceeR81JXD();
			}
			return vLfeebatn7g;
		}
	}

	public FoundationSlabConfigItem(FoundationSlabConfigData foundationSlabConfigData_1, string string_1)
	{
		EaoeeJIfRU5 = foundationSlabConfigData_1;
		AHbeeDxBQr8 = string_1;
	}

	public void JPceeR81JXD()
	{
		List<FoundationRebarDetailItem> list = new List<FoundationRebarDetailItem>();
		if (EaoeeJIfRU5?.TopRebarList != null)
		{
			foreach (FoundationRebarSetConfig item in EaoeeJIfRU5.TopRebarList.Where((FoundationRebarSetConfig x) => x.IsEnabled))
			{
				list.Add(new FoundationRebarDetailItem
				{
					Type = "Top",
					Direction = item.Direction,
					SourceRebarSet = item,
					Quantity = item.Quantity,
					IsEnabled = item.IsEnabled,
					Note = (item.BendEnabled ? "Bend" : "")
				});
				FoundationRebarDetailItem foundationRebarDetailItem = list.Last();
				foundationRebarDetailItem._diameter_init = item.Diameter;
				foundationRebarDetailItem._spacing_init = item.Spacing;
				foundationRebarDetailItem._bendLength_init = item.BendLength;
			}
		}
		if (EaoeeJIfRU5?.BottomRebarList != null)
		{
			foreach (FoundationRebarSetConfig item2 in EaoeeJIfRU5.BottomRebarList.Where((FoundationRebarSetConfig x) => x.IsEnabled))
			{
				list.Add(new FoundationRebarDetailItem
				{
					Type = "Bottom",
					Direction = item2.Direction,
					SourceRebarSet = item2,
					Quantity = item2.Quantity,
					IsEnabled = item2.IsEnabled,
					Note = (item2.BendEnabled ? "Bend" : "")
				});
				FoundationRebarDetailItem foundationRebarDetailItem2 = list.Last();
				foundationRebarDetailItem2._diameter_init = item2.Diameter;
				foundationRebarDetailItem2._spacing_init = item2.Spacing;
				foundationRebarDetailItem2._bendLength_init = item2.BendLength;
			}
		}
		if (EaoeeJIfRU5?.BottomReinforceList != null)
		{
			foreach (FoundationReinforceConfig item3 in EaoeeJIfRU5.BottomReinforceList.Where((FoundationReinforceConfig x) => x.IsEnabled))
			{
				if (item3.IsXEnabled)
				{
					list.Add(new FoundationRebarDetailItem
					{
						Type = "Reinforce",
						Direction = "X",
						Diameter = item3.DiameterX,
						Spacing = item3.Spacing,
						Quantity = 0,
						BendLength = 0.0,
						IsEnabled = true,
						Note = $"{item3.ZoneName} ({item3.ZoneLength}x{item3.ZoneWidth})"
					});
				}
				if (item3.IsYEnabled)
				{
					list.Add(new FoundationRebarDetailItem
					{
						Type = "Reinforce",
						Direction = "Y",
						Diameter = item3.DiameterY,
						Spacing = item3.Spacing,
						Quantity = 0,
						BendLength = 0.0,
						IsEnabled = true,
						Note = $"{item3.ZoneName} ({item3.ZoneLength}x{item3.ZoneWidth})"
					});
				}
			}
		}
		if (EaoeeJIfRU5?.SideVerticalRebarList != null)
		{
			foreach (FoundationRebarSetConfig item4 in EaoeeJIfRU5.SideVerticalRebarList.Where((FoundationRebarSetConfig x) => x.IsEnabled))
			{
				list.Add(new FoundationRebarDetailItem
				{
					Type = "SideV",
					Direction = item4.Direction,
					Diameter = item4.Diameter,
					Spacing = item4.Spacing,
					Quantity = item4.Quantity,
					BendLength = item4.BendLength,
					IsEnabled = item4.IsEnabled,
					Note = item4.ShapeType
				});
			}
		}
		if (EaoeeJIfRU5?.SideHorizontalRebarList != null)
		{
			foreach (FoundationRebarSetConfig item5 in EaoeeJIfRU5.SideHorizontalRebarList.Where((FoundationRebarSetConfig x) => x.IsEnabled))
			{
				list.Add(new FoundationRebarDetailItem
				{
					Type = "SideH",
					Direction = item5.Direction,
					Diameter = item5.Diameter,
					Spacing = item5.Spacing,
					Quantity = item5.Quantity,
					BendLength = item5.BendLength,
					IsEnabled = item5.IsEnabled,
					Note = ""
				});
			}
		}
		if (EaoeeJIfRU5?.ConstructionRebarList != null)
		{
			foreach (FoundationConstructionConfig item6 in EaoeeJIfRU5.ConstructionRebarList.Where((FoundationConstructionConfig x) => x.IsEnabled))
			{
				list.Add(new FoundationRebarDetailItem
				{
					Type = "Const",
					Direction = "",
					Diameter = item6.Diameter,
					Spacing = item6.SpacingX,
					Quantity = 0,
					BendLength = item6.BendLength,
					IsEnabled = item6.IsEnabled,
					Note = item6.Shape
				});
			}
		}
		Dictionary<string, int> VgjRtxQYjKp = new Dictionary<string, int>
		{
			{ "Top", 0 },
			{ "Bottom", 1 },
			{ "Reinforce", 2 },
			{ "SideV", 3 },
			{ "SideH", 4 },
			{ "Const", 5 }
		};
		List<FoundationRebarDetailItem> list2 = (from r in list
			orderby VgjRtxQYjKp.TryGetValue(r.Type, out var value) ? value : 99, r.Direction
			select r).ToList();
		vLfeebatn7g = new ObservableCollection<FoundationRebarDetailItem>(list2);
		OnPropertyChanged("SortedRebarDetails");
	}

	internal static bool PK2ih1Q9LLKQUxdRX2Ov()
	{
		return DjrKCqQ9U0EqQ40Kmu5R == null;
	}
}
