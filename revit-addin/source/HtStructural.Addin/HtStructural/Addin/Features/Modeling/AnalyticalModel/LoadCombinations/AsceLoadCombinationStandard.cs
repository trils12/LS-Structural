using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class AsceLoadCombinationStandard : ILoadCombinationStandard
{
	[CompilerGenerated]
	private readonly IReadOnlyList<LoadCategoryDefinition> CuRmpQ2ZYUu = new List<LoadCategoryDefinition>
	{
		new LoadCategoryDefinition
		{
			Key = "NONE",
			DisplayName = "None (Ignore)",
			Tooltip = "This load case will not participate in any combination."
		},
		new LoadCategoryDefinition
		{
			Key = "D",
			DisplayName = "D: Dead load",
			Tooltip = "Dead load: self-weight + superimposed dead (SDL).\nLRFD factor: 1.2 (typical) | 0.9 (counteracting)"
		},
		new LoadCategoryDefinition
		{
			Key = "L",
			DisplayName = "L: Live load (floor)",
			Tooltip = "Floor live load (occupancy).\nLRFD factor: 1.6 (comb. 2) | 1.0 (comb. 4) | 0.5 (reduced in comb. 3)"
		},
		new LoadCategoryDefinition
		{
			Key = "Lr",
			DisplayName = "Lr: Roof live load",
			Tooltip = "Roof live load (maintenance, construction).\nLRFD factor: 1.6 (comb. 3) | 0.5 (others)"
		},
		new LoadCategoryDefinition
		{
			Key = "W",
			DisplayName = "W: Wind load",
			Tooltip = "Wind load. Engine generates both +W and –W combinations.\nLRFD factor: 1.0"
		},
		new LoadCategoryDefinition
		{
			Key = "E",
			DisplayName = "E: Earthquake / Seismic",
			Tooltip = "Seismic load effect.\nLRFD factor: 1.0 (comb. 6&7)"
		},
		new LoadCategoryDefinition
		{
			Key = "S",
			DisplayName = "S: Snow load",
			Tooltip = "Snow load.\nLRFD factor: 1.6 (comb. 3) | 0.5 (others)"
		},
		new LoadCategoryDefinition
		{
			Key = "R",
			DisplayName = "R: Rain load",
			Tooltip = "Rain / ponding load.\nLRFD factor same as Lr/S."
		}
	};

	[CompilerGenerated]
	private readonly IReadOnlyList<ConsequenceClass> xC2mp6sB3Kv = new List<ConsequenceClass>
	{
		new ConsequenceClass
		{
			Key = "I",
			DisplayName = "Risk Cat. I – Low hazard (agricultural, temporary)",
			ImportanceCoefficient = 1.0,
			Description = "Importance factor Ie = 1.00"
		},
		new ConsequenceClass
		{
			Key = "II",
			DisplayName = "Risk Cat. II – Standard occupancy (most buildings)",
			ImportanceCoefficient = 1.0,
			Description = "Importance factor Ie = 1.00  (reference level)"
		},
		new ConsequenceClass
		{
			Key = "III",
			DisplayName = "Risk Cat. III – Substantial hazard to life",
			ImportanceCoefficient = 1.25,
			Description = "Importance factor Ie = 1.25"
		},
		new ConsequenceClass
		{
			Key = "IV",
			DisplayName = "Risk Cat. IV – Essential facilities (hospitals, emergency)",
			ImportanceCoefficient = 1.5,
			Description = "Importance factor Ie = 1.50"
		}
	};

	[CompilerGenerated]
	private readonly IReadOnlyList<ComboGroupDefinition> R92mprlEymb = new List<ComboGroupDefinition>
	{
		new ComboGroupDefinition
		{
			Key = "LRFD",
			EnabledByDefault = true,
			DisplayName = "LRFD – Strength / Ultimate (Section 2.3)",
			Description = "Load and Resistance Factor Design – factored load combinations.\nGenerates Comb. 1–5 (gravity+wind) and 6–7 (seismic)."
		},
		new ComboGroupDefinition
		{
			Key = "ASD",
			EnabledByDefault = false,
			DisplayName = "ASD – Allowable Stress Design (Section 2.4)",
			Description = "Allowable Strength Design – unfactored service-level combinations.\nGenerates Comb. 1–9 (gravity, wind, seismic)."
		}
	};

	private static object E3KysC66yHuO81reQCsR;

	public string Code => "ASCE7-22";

	public string DisplayName => "ASCE 7-22 (USA)";

	public IReadOnlyList<LoadCategoryDefinition> Categories
	{
		[CompilerGenerated]
		get
		{
			return CuRmpQ2ZYUu;
		}
	}

	public IReadOnlyList<ConsequenceClass> ConsequenceClasses
	{
		[CompilerGenerated]
		get
		{
			return xC2mp6sB3Kv;
		}
	}

	public IReadOnlyList<ComboGroupDefinition> ComboGroups
	{
		[CompilerGenerated]
		get
		{
			return R92mprlEymb;
		}
	}

	public string TvThhuZ2Us5(string string_0, string string_1 = null)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "NONE";
		}
		string h = string_0.ToUpperInvariant().Replace(" ", "");
		if (!Contains(h, "DEAD", "DL", "SW", "SELFWEIGHT"))
		{
			if (!Contains(h, "ROOFLIVE", "LR", "ROOFL"))
			{
				if (Contains(h, "LIVE", "LL", "FLOOR"))
				{
					return "L";
				}
				if (!Contains(h, "WIND", "WX", "WY", "GIO"))
				{
					if (!Contains(h, "SEISMIC", "EQ", "EARTHQUAKE"))
					{
						if (Contains(h, "SNOW", "SN", "TUYET"))
						{
							return "S";
						}
						if (Contains(h, "RAIN", "PONDS"))
						{
							return "R";
						}
						return "NONE";
					}
					return "E";
				}
				return "W";
			}
			return "Lr";
		}
		return "D";
	}

	private static bool Contains(string h, params string[] needles)
	{
		return needles.Any((string n) => h.Contains(n));
	}

	public IEnumerable<LoadCombinationDefinition> Generate(IEnumerable<LoadCaseMapping> mappings, string consequenceClassKey, ComboGroupSelection options)
	{
		List<LoadCombinationDefinition> list = new List<LoadCombinationDefinition>();
		List<LoadCaseMapping> KDjvAkPAOQV = mappings.ToList();
		bool flag = options.EnabledGroups.Contains("LRFD");
		bool flag2 = options.EnabledGroups.Contains("ASD");
		List<string> list2 = VXCmpw4uBDg("D");
		List<string> list3 = VXCmpw4uBDg("L");
		List<string> list4 = VXCmpw4uBDg("Lr");
		List<string> list5 = VXCmpw4uBDg("W");
		List<string> list6 = VXCmpw4uBDg("E");
		List<string> list7 = VXCmpw4uBDg("S");
		List<string> list8 = VXCmpw4uBDg("R");
		List<string> list9;
		if (list4.Any())
		{
			list9 = list4;
		}
		else
		{
			list9 = ((!list7.Any()) ? list8 : list7);
		}
		if (flag)
		{
			int num = 1;
			if (list2.Any())
			{
				LoadCombinationDefinition loadCombinationDefinition2 = New($"LRFD{num++}", LoadCombinationState.Ultimate);
				nLbmph1stsA(loadCombinationDefinition2, list2, 1.4);
				list.Add(loadCombinationDefinition2);
			}
			if (list2.Any() || list3.Any() || list9.Any())
			{
				LoadCombinationDefinition loadCombinationDefinition3 = New($"LRFD{num++}", LoadCombinationState.Ultimate);
				nLbmph1stsA(loadCombinationDefinition3, list2, 1.2);
				nLbmph1stsA(loadCombinationDefinition3, list3, 1.6);
				nLbmph1stsA(loadCombinationDefinition3, list9, 0.5);
				list.Add(loadCombinationDefinition3);
			}
			if (list9.Any())
			{
				if (list3.Any())
				{
					LoadCombinationDefinition loadCombinationDefinition4 = New($"LRFD{num++}", LoadCombinationState.Ultimate);
					nLbmph1stsA(loadCombinationDefinition4, list2, 1.2);
					nLbmph1stsA(loadCombinationDefinition4, list9, 1.6);
					nLbmph1stsA(loadCombinationDefinition4, list3, 1.0);
					list.Add(loadCombinationDefinition4);
				}
				if (list5.Any())
				{
					LoadCombinationDefinition loadCombinationDefinition5 = New($"LRFD{num++}", LoadCombinationState.Ultimate);
					nLbmph1stsA(loadCombinationDefinition5, list2, 1.2);
					nLbmph1stsA(loadCombinationDefinition5, list9, 1.6);
					nLbmph1stsA(loadCombinationDefinition5, list5, 0.5);
					list.Add(loadCombinationDefinition5);
					LoadCombinationDefinition loadCombinationDefinition6 = New($"LRFD{num++}", LoadCombinationState.Ultimate);
					nLbmph1stsA(loadCombinationDefinition6, list2, 1.2);
					nLbmph1stsA(loadCombinationDefinition6, list9, 1.6);
					nLbmph1stsA(loadCombinationDefinition6, list5, -0.5);
					list.Add(loadCombinationDefinition6);
				}
			}
			if (list5.Any())
			{
				LoadCombinationDefinition loadCombinationDefinition7 = New($"LRFD{num++}", LoadCombinationState.Ultimate);
				nLbmph1stsA(loadCombinationDefinition7, list2, 1.2);
				nLbmph1stsA(loadCombinationDefinition7, list5, 1.0);
				nLbmph1stsA(loadCombinationDefinition7, list3, 1.0);
				nLbmph1stsA(loadCombinationDefinition7, list9, 0.5);
				list.Add(loadCombinationDefinition7);
				LoadCombinationDefinition loadCombinationDefinition8 = New($"LRFD{num++}", LoadCombinationState.Ultimate);
				nLbmph1stsA(loadCombinationDefinition8, list2, 1.2);
				nLbmph1stsA(loadCombinationDefinition8, list5, -1.0);
				nLbmph1stsA(loadCombinationDefinition8, list3, 1.0);
				nLbmph1stsA(loadCombinationDefinition8, list9, 0.5);
				list.Add(loadCombinationDefinition8);
				LoadCombinationDefinition loadCombinationDefinition9 = New($"LRFD{num++}", LoadCombinationState.Ultimate);
				nLbmph1stsA(loadCombinationDefinition9, list2, 0.9);
				nLbmph1stsA(loadCombinationDefinition9, list5, 1.0);
				list.Add(loadCombinationDefinition9);
				LoadCombinationDefinition loadCombinationDefinition10 = New($"LRFD{num++}", LoadCombinationState.Ultimate);
				nLbmph1stsA(loadCombinationDefinition10, list2, 0.9);
				nLbmph1stsA(loadCombinationDefinition10, list5, -1.0);
				list.Add(loadCombinationDefinition10);
			}
			if (list6.Any())
			{
				LoadCombinationDefinition loadCombinationDefinition11 = New($"LRFD{num++}", LoadCombinationState.Ultimate);
				nLbmph1stsA(loadCombinationDefinition11, list2, 1.2);
				nLbmph1stsA(loadCombinationDefinition11, list6, 1.0);
				nLbmph1stsA(loadCombinationDefinition11, list3, 1.0);
				nLbmph1stsA(loadCombinationDefinition11, list7, 0.2);
				list.Add(loadCombinationDefinition11);
				LoadCombinationDefinition loadCombinationDefinition12 = New($"LRFD{num++}", LoadCombinationState.Ultimate);
				nLbmph1stsA(loadCombinationDefinition12, list2, 1.2);
				nLbmph1stsA(loadCombinationDefinition12, list6, -1.0);
				nLbmph1stsA(loadCombinationDefinition12, list3, 1.0);
				nLbmph1stsA(loadCombinationDefinition12, list7, 0.2);
				list.Add(loadCombinationDefinition12);
				LoadCombinationDefinition loadCombinationDefinition13 = New($"LRFD{num++}", LoadCombinationState.Ultimate);
				nLbmph1stsA(loadCombinationDefinition13, list2, 0.9);
				nLbmph1stsA(loadCombinationDefinition13, list6, 1.0);
				list.Add(loadCombinationDefinition13);
				LoadCombinationDefinition loadCombinationDefinition14 = New($"LRFD{num++}", LoadCombinationState.Ultimate);
				nLbmph1stsA(loadCombinationDefinition14, list2, 0.9);
				nLbmph1stsA(loadCombinationDefinition14, list6, -1.0);
				list.Add(loadCombinationDefinition14);
			}
		}
		if (flag2)
		{
			int num2 = 1;
			if (list2.Any())
			{
				LoadCombinationDefinition loadCombinationDefinition15 = New($"ASD{num2++}", LoadCombinationState.Serviceability);
				nLbmph1stsA(loadCombinationDefinition15, list2, 1.0);
				list.Add(loadCombinationDefinition15);
			}
			if (list3.Any())
			{
				LoadCombinationDefinition loadCombinationDefinition16 = New($"ASD{num2++}", LoadCombinationState.Serviceability);
				nLbmph1stsA(loadCombinationDefinition16, list2, 1.0);
				nLbmph1stsA(loadCombinationDefinition16, list3, 1.0);
				list.Add(loadCombinationDefinition16);
			}
			if (list9.Any())
			{
				LoadCombinationDefinition loadCombinationDefinition17 = New($"ASD{num2++}", LoadCombinationState.Serviceability);
				nLbmph1stsA(loadCombinationDefinition17, list2, 1.0);
				nLbmph1stsA(loadCombinationDefinition17, list9, 1.0);
				list.Add(loadCombinationDefinition17);
			}
			if (list3.Any() || list9.Any())
			{
				LoadCombinationDefinition loadCombinationDefinition18 = New($"ASD{num2++}", LoadCombinationState.Serviceability);
				nLbmph1stsA(loadCombinationDefinition18, list2, 1.0);
				nLbmph1stsA(loadCombinationDefinition18, list3, 0.75);
				nLbmph1stsA(loadCombinationDefinition18, list9, 0.75);
				list.Add(loadCombinationDefinition18);
			}
			if (list5.Any())
			{
				LoadCombinationDefinition loadCombinationDefinition19 = New($"ASD{num2++}", LoadCombinationState.Serviceability);
				nLbmph1stsA(loadCombinationDefinition19, list2, 1.0);
				nLbmph1stsA(loadCombinationDefinition19, list5, 0.6);
				list.Add(loadCombinationDefinition19);
				LoadCombinationDefinition loadCombinationDefinition20 = New($"ASD{num2++}", LoadCombinationState.Serviceability);
				nLbmph1stsA(loadCombinationDefinition20, list2, 1.0);
				nLbmph1stsA(loadCombinationDefinition20, list5, -0.6);
				list.Add(loadCombinationDefinition20);
				if (list3.Any() || list9.Any())
				{
					LoadCombinationDefinition loadCombinationDefinition21 = New($"ASD{num2++}", LoadCombinationState.Serviceability);
					nLbmph1stsA(loadCombinationDefinition21, list2, 1.0);
					nLbmph1stsA(loadCombinationDefinition21, list3, 0.75);
					nLbmph1stsA(loadCombinationDefinition21, list5, 0.44999999999999996);
					nLbmph1stsA(loadCombinationDefinition21, list9, 0.75);
					list.Add(loadCombinationDefinition21);
					LoadCombinationDefinition loadCombinationDefinition22 = New($"ASD{num2++}", LoadCombinationState.Serviceability);
					nLbmph1stsA(loadCombinationDefinition22, list2, 1.0);
					nLbmph1stsA(loadCombinationDefinition22, list3, 0.75);
					nLbmph1stsA(loadCombinationDefinition22, list5, -0.44999999999999996);
					nLbmph1stsA(loadCombinationDefinition22, list9, 0.75);
					list.Add(loadCombinationDefinition22);
				}
				LoadCombinationDefinition loadCombinationDefinition23 = New($"ASD{num2++}", LoadCombinationState.Serviceability);
				nLbmph1stsA(loadCombinationDefinition23, list2, 0.6);
				nLbmph1stsA(loadCombinationDefinition23, list5, 0.6);
				list.Add(loadCombinationDefinition23);
				LoadCombinationDefinition loadCombinationDefinition24 = New($"ASD{num2++}", LoadCombinationState.Serviceability);
				nLbmph1stsA(loadCombinationDefinition24, list2, 0.6);
				nLbmph1stsA(loadCombinationDefinition24, list5, -0.6);
				list.Add(loadCombinationDefinition24);
			}
			if (list6.Any())
			{
				LoadCombinationDefinition loadCombinationDefinition25 = New($"ASD{num2++}", LoadCombinationState.Serviceability);
				nLbmph1stsA(loadCombinationDefinition25, list2, 1.0);
				nLbmph1stsA(loadCombinationDefinition25, list6, 0.7);
				list.Add(loadCombinationDefinition25);
				LoadCombinationDefinition loadCombinationDefinition26 = New($"ASD{num2++}", LoadCombinationState.Serviceability);
				nLbmph1stsA(loadCombinationDefinition26, list2, 1.0);
				nLbmph1stsA(loadCombinationDefinition26, list6, -0.7);
				list.Add(loadCombinationDefinition26);
				LoadCombinationDefinition loadCombinationDefinition27 = New($"ASD{num2++}", LoadCombinationState.Serviceability);
				nLbmph1stsA(loadCombinationDefinition27, list2, 0.6);
				nLbmph1stsA(loadCombinationDefinition27, list6, 0.7);
				list.Add(loadCombinationDefinition27);
				LoadCombinationDefinition loadCombinationDefinition28 = New($"ASD{num2++}", LoadCombinationState.Serviceability);
				nLbmph1stsA(loadCombinationDefinition28, list2, 0.6);
				nLbmph1stsA(loadCombinationDefinition28, list6, -0.7);
				list.Add(loadCombinationDefinition28);
			}
		}
		return list;
		List<string> VXCmpw4uBDg(string string_0)
		{
			return (from m in KDjvAkPAOQV
				where m.LoadCategory == string_0
				select m.Name).ToList();
		}
	}

	private static LoadCombinationDefinition New(string name, LoadCombinationState state)
	{
		return new LoadCombinationDefinition
		{
			Name = name,
			State = state,
			Type = LoadCombinationType.Combination,
			Components = new List<LoadCombinationComponent>()
		};
	}

	private static void nLbmph1stsA(LoadCombinationDefinition loadCombinationDefinition_0, List<string> list_0, double double_0)
	{
		foreach (string item in list_0)
		{
			loadCombinationDefinition_0.Components.Add(new LoadCombinationComponent
			{
				LoadCaseName = item,
				Factor = double_0
			});
		}
	}

	internal static bool z4qxfJ66SJxcXXqACQwa()
	{
		return E3KysC66yHuO81reQCsR == null;
	}
}
