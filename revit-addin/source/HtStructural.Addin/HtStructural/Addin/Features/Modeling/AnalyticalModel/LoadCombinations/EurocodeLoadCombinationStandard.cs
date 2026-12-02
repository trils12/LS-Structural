using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class EurocodeLoadCombinationStandard : ILoadCombinationStandard
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public string taBvAtMIhvD;

		public List<LoadCaseMapping> Nt0vAzvBmvx;

		internal static _003C_003Ec__DisplayClass17_0 GjjmF5Ix6F1cl5kdSETu;

		internal bool Y8OvAdNykwA(ConsequenceClass c)
		{
			return c.Key == taBvAtMIhvD;
		}

		internal List<string> GXKvApCN49c(string key)
		{
			return (from m in Nt0vAzvBmvx
				where m.LoadCategory == key
				select m.Name).ToList();
		}

		internal static bool Da0hmTIxrrOrjjkuSwCG()
		{
			return GjjmF5Ix6F1cl5kdSETu == null;
		}
	}

	[CompilerGenerated]
	private readonly IReadOnlyList<LoadCategoryDefinition> DfKmpIkqpYF = new List<LoadCategoryDefinition>
	{
		new LoadCategoryDefinition
		{
			Key = "NONE",
			DisplayName = "None (Ignore)",
			Tooltip = "This load case will not participate in any combination."
		},
		new LoadCategoryDefinition
		{
			Key = "G",
			DisplayName = "G: Permanent / Dead load",
			Tooltip = "Permanent actions (self-weight + superimposed dead).\nγG = 1.35 (unfav.) | 1.0 (fav.)"
		},
		new LoadCategoryDefinition
		{
			Key = "Q_A",
			DisplayName = "Q_A: Live – Cat A (Domestic / Residential)",
			Tooltip = "Variable action Category A: Floors in domestic/residential buildings.\nψ0=0.7 | ψ1=0.5 | ψ2=0.3 | γQ=1.5"
		},
		new LoadCategoryDefinition
		{
			Key = "Q_B",
			DisplayName = "Q_B: Live – Cat B (Office)",
			Tooltip = "Variable action Category B: Office areas.\nψ0=0.7 | ψ1=0.5 | ψ2=0.3 | γQ=1.5"
		},
		new LoadCategoryDefinition
		{
			Key = "Q_C",
			DisplayName = "Q_C: Live – Cat C (Congregation areas)",
			Tooltip = "Variable action Category C: Areas susceptible to overcrowding.\nψ0=0.7 | ψ1=0.7 | ψ2=0.6 | γQ=1.5"
		},
		new LoadCategoryDefinition
		{
			Key = "Q_D",
			DisplayName = "Q_D: Live – Cat D (Shopping)",
			Tooltip = "Variable action Category D: Shopping areas.\nψ0=0.7 | ψ1=0.7 | ψ2=0.6 | γQ=1.5"
		},
		new LoadCategoryDefinition
		{
			Key = "Q_E",
			DisplayName = "Q_E: Live – Cat E (Storage / Industrial)",
			Tooltip = "Variable action Category E: Storage areas (heavy loads).\nψ0=1.0 | ψ1=0.9 | ψ2=0.8 | γQ=1.5"
		},
		new LoadCategoryDefinition
		{
			Key = "W",
			DisplayName = "W: Wind",
			Tooltip = "Wind action. Engine generates ±W combinations automatically.\nψ0=0.6 | ψ1=0.2 | ψ2=0.0 | γQ=1.5"
		},
		new LoadCategoryDefinition
		{
			Key = "S",
			DisplayName = "S: Snow",
			Tooltip = "Snow load.\nψ0=0.5 | ψ1=0.2 | ψ2=0.0 | γQ=1.5"
		},
		new LoadCategoryDefinition
		{
			Key = "E_SEISMIC",
			DisplayName = "E: Earthquake / Seismic",
			Tooltip = "Seismic action (EN 1998). Used in accidental combinations."
		}
	};

	[CompilerGenerated]
	private readonly IReadOnlyList<ConsequenceClass> IqwmpyUO2P1 = new List<ConsequenceClass>
	{
		new ConsequenceClass
		{
			Key = "CC1",
			DisplayName = "CC1 – Low consequence (small buildings, agricultural)",
			ImportanceCoefficient = 0.9,
			Description = "Importance factor γI = 0.90"
		},
		new ConsequenceClass
		{
			Key = "CC2",
			DisplayName = "CC2 – Medium consequence (residential, offices)",
			ImportanceCoefficient = 1.0,
			Description = "Importance factor γI = 1.00  (reference level)"
		},
		new ConsequenceClass
		{
			Key = "CC3",
			DisplayName = "CC3 – High consequence (public, large span, complex)",
			ImportanceCoefficient = 1.1,
			Description = "Importance factor γI = 1.10"
		}
	};

	[CompilerGenerated]
	private readonly IReadOnlyList<ComboGroupDefinition> mCkmpSNL3aJ = new List<ComboGroupDefinition>
	{
		new ComboGroupDefinition
		{
			Key = "ULS",
			EnabledByDefault = true,
			DisplayName = "ULS – Ultimate Limit State (STR/GEO)",
			Description = "Equation 6.10: γI·(1.35·G + 1.5·Q1 + Σ1.5·ψ0,i·Qi)\nEach variable action leads one combination in turn."
		},
		new ComboGroupDefinition
		{
			Key = "SLS_CHAR",
			EnabledByDefault = true,
			DisplayName = "SLS – Characteristic (irreversible)",
			Description = "G + Q1 + Σψ0,i·Qi\nUsed for cracking, irreversible deformations."
		},
		new ComboGroupDefinition
		{
			Key = "SLS_QUASI",
			EnabledByDefault = true,
			DisplayName = "SLS – Quasi-permanent (long-term)",
			Description = "G + Σψ2,i·Qi\nUsed for creep, long-term deflection."
		},
		new ComboGroupDefinition
		{
			Key = "ACC",
			EnabledByDefault = false,
			DisplayName = "ACC – Accidental / Seismic",
			Description = "G + ψ2·Q ± E  (EN 1998 approach)."
		}
	};

	internal static object TQFCMq668MWQlaUq8lHg;

	public string Code => "EN1990:2002";

	public string DisplayName => "EN 1990:2002 – Eurocode (EU)";

	public IReadOnlyList<LoadCategoryDefinition> Categories
	{
		[CompilerGenerated]
		get
		{
			return DfKmpIkqpYF;
		}
	}

	public IReadOnlyList<ConsequenceClass> ConsequenceClasses
	{
		[CompilerGenerated]
		get
		{
			return IqwmpyUO2P1;
		}
	}

	public IReadOnlyList<ComboGroupDefinition> ComboGroups
	{
		[CompilerGenerated]
		get
		{
			return mCkmpSNL3aJ;
		}
	}

	private static double jI5mp2P7Ji5(string string_0)
	{
		if (string_0 != null)
		{
			int length = string_0.Length;
			if (length == 1)
			{
				switch (string_0[0])
				{
				case 'W':
					return 0.6;
				case 'S':
					return 0.5;
				}
			}
			else if (length == 3)
			{
				switch (string_0[2])
				{
				case 'D':
					if (!(string_0 == "Q_D"))
					{
						break;
					}
					goto IL_002c;
				case 'E':
					if (string_0 == "Q_E")
					{
						return 1.0;
					}
					break;
				case 'B':
					if (!(string_0 == "Q_B"))
					{
						break;
					}
					goto IL_00e4;
				case 'C':
					if (!(string_0 == "Q_C"))
					{
						break;
					}
					goto IL_002c;
				case 'A':
					{
						if (!(string_0 == "Q_A"))
						{
							break;
						}
						goto IL_00e4;
					}
					IL_00e4:
					return 0.7;
					IL_002c:
					return 0.7;
				}
			}
		}
		return 0.7;
	}

	private static double Psi2(string key)
	{
		if (key != null)
		{
			int length = key.Length;
			if (length == 1)
			{
				char c = key[0];
				if (c == 'S' || c == 'W')
				{
					return 0.0;
				}
			}
			else if (length == 3)
			{
				switch (key[2])
				{
				case 'C':
					if (!(key == "Q_C"))
					{
						break;
					}
					goto IL_001e;
				case 'D':
					if (!(key == "Q_D"))
					{
						break;
					}
					goto IL_001e;
				case 'E':
					if (key == "Q_E")
					{
						return 0.8;
					}
					break;
				case 'B':
					if (!(key == "Q_B"))
					{
						break;
					}
					goto IL_0088;
				case 'A':
					{
						if (!(key == "Q_A"))
						{
							break;
						}
						goto IL_0088;
					}
					IL_0088:
					return 0.3;
					IL_001e:
					return 0.6;
				}
			}
		}
		return 0.3;
	}

	public string TvThhuZ2Us5(string string_0, string string_1 = null)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string h = string_0.ToUpperInvariant().Replace(" ", "");
			if (!Contains(h, "DEAD", "DL", "SW", "SELFWEIGHT", "PERM", "G"))
			{
				if (!Contains(h, "LIVE", "LL", "FLOOR"))
				{
					if (Contains(h, "OFFICE", "QB"))
					{
						return "Q_B";
					}
					if (Contains(h, "CROWD", "CONGREGATION", "QC"))
					{
						return "Q_C";
					}
					if (!Contains(h, "SHOP", "RETAIL", "QD"))
					{
						if (!Contains(h, "STORAGE", "WAREHOUSE", "QE"))
						{
							if (Contains(h, "WIND", "WX", "WY", "GIO"))
							{
								return "W";
							}
							if (Contains(h, "SNOW", "TUYET"))
							{
								return "S";
							}
							if (!Contains(h, "EQ", "SEISMIC", "DONGDAT"))
							{
								return "NONE";
							}
							return "E_SEISMIC";
						}
						return "Q_E";
					}
					return "Q_D";
				}
				return "Q_A";
			}
			return "G";
		}
		return "NONE";
	}

	private static bool Contains(string h, params string[] needles)
	{
		return needles.Any((string n) => h.Contains(n));
	}

	public IEnumerable<LoadCombinationDefinition> Generate(IEnumerable<LoadCaseMapping> mappings, string consequenceClassKey, ComboGroupSelection options)
	{
		_003C_003Ec__DisplayClass17_0 CS_0024_003C_003E8__locals12 = new _003C_003Ec__DisplayClass17_0();
		CS_0024_003C_003E8__locals12.taBvAtMIhvD = consequenceClassKey;
		List<LoadCombinationDefinition> list = new List<LoadCombinationDefinition>();
		CS_0024_003C_003E8__locals12.Nt0vAzvBmvx = mappings.ToList();
		double importanceCoefficient = (ConsequenceClasses.FirstOrDefault((ConsequenceClass c) => c.Key == CS_0024_003C_003E8__locals12.taBvAtMIhvD) ?? ConsequenceClasses[1]).ImportanceCoefficient;
		bool flag = options.EnabledGroups.Contains("ULS");
		bool flag2 = options.EnabledGroups.Contains("SLS_CHAR");
		bool flag3 = options.EnabledGroups.Contains("SLS_QUASI");
		bool flag4 = options.EnabledGroups.Contains("ACC");
		List<string> list_ = CS_0024_003C_003E8__locals12.GXKvApCN49c("G");
		List<string> item = CS_0024_003C_003E8__locals12.GXKvApCN49c("Q_A");
		List<string> item2 = CS_0024_003C_003E8__locals12.GXKvApCN49c("Q_B");
		List<string> item3 = CS_0024_003C_003E8__locals12.GXKvApCN49c("Q_C");
		List<string> item4 = CS_0024_003C_003E8__locals12.GXKvApCN49c("Q_D");
		List<string> item5 = CS_0024_003C_003E8__locals12.GXKvApCN49c("Q_E");
		List<string> item6 = CS_0024_003C_003E8__locals12.GXKvApCN49c("W");
		List<string> item7 = CS_0024_003C_003E8__locals12.GXKvApCN49c("S");
		List<string> list2 = CS_0024_003C_003E8__locals12.GXKvApCN49c("E_SEISMIC");
		List<(string, List<string>)> list3 = new List<(string, List<string>)>
		{
			("Q_A", item),
			("Q_B", item2),
			("Q_C", item3),
			("Q_D", item4),
			("Q_E", item5),
			("W", item6),
			("S", item7)
		}.Where(((string Key, List<string> Cases) vg) => vg.Cases.Any()).ToList();
		if (flag)
		{
			int num = 1;
			if (list3.Any())
			{
				foreach (var item14 in list3)
				{
					string item8 = item14.Item1;
					List<string> item9 = item14.Item2;
					bool flag5 = item8 == "W";
					LoadCombinationDefinition loadCombinationDefinition2 = New($"ULS{num++}", LoadCombinationState.Ultimate);
					h8WmpfoMnow(loadCombinationDefinition2, list_, 1.35 * importanceCoefficient);
					h8WmpfoMnow(loadCombinationDefinition2, item9, 1.5 * importanceCoefficient);
					foreach (var (text, list_2) in list3)
					{
						if (!(text == item8))
						{
							h8WmpfoMnow(loadCombinationDefinition2, list_2, 1.5 * jI5mp2P7Ji5(text) * importanceCoefficient);
						}
					}
					list.Add(loadCombinationDefinition2);
					if (!flag5)
					{
						continue;
					}
					LoadCombinationDefinition loadCombinationDefinition3 = New($"ULS{num++}", LoadCombinationState.Ultimate);
					h8WmpfoMnow(loadCombinationDefinition3, list_, 1.35 * importanceCoefficient);
					h8WmpfoMnow(loadCombinationDefinition3, item9, -1.5 * importanceCoefficient);
					foreach (var (text2, list_3) in list3)
					{
						if (!(text2 == item8))
						{
							h8WmpfoMnow(loadCombinationDefinition3, list_3, 1.5 * jI5mp2P7Ji5(text2) * importanceCoefficient);
						}
					}
					list.Add(loadCombinationDefinition3);
				}
			}
			else
			{
				LoadCombinationDefinition loadCombinationDefinition4 = New($"ULS{num++}", LoadCombinationState.Ultimate);
				h8WmpfoMnow(loadCombinationDefinition4, list_, 1.35 * importanceCoefficient);
				list.Add(loadCombinationDefinition4);
			}
		}
		if (flag2)
		{
			int num2 = 1;
			if (list3.Any())
			{
				foreach (var item15 in list3)
				{
					string item10 = item15.Item1;
					List<string> item11 = item15.Item2;
					bool flag6 = item10 == "W";
					LoadCombinationDefinition loadCombinationDefinition5 = New($"SLS_CH{num2++}", LoadCombinationState.Serviceability);
					h8WmpfoMnow(loadCombinationDefinition5, list_, 1.0);
					h8WmpfoMnow(loadCombinationDefinition5, item11, 1.0);
					foreach (var (text3, list_4) in list3)
					{
						if (!(text3 == item10))
						{
							h8WmpfoMnow(loadCombinationDefinition5, list_4, jI5mp2P7Ji5(text3));
						}
					}
					list.Add(loadCombinationDefinition5);
					if (!flag6)
					{
						continue;
					}
					LoadCombinationDefinition loadCombinationDefinition6 = New($"SLS_CH{num2++}", LoadCombinationState.Serviceability);
					h8WmpfoMnow(loadCombinationDefinition6, list_, 1.0);
					h8WmpfoMnow(loadCombinationDefinition6, item11, -1.0);
					foreach (var (text4, list_5) in list3)
					{
						if (!(text4 == item10))
						{
							h8WmpfoMnow(loadCombinationDefinition6, list_5, jI5mp2P7Ji5(text4));
						}
					}
					list.Add(loadCombinationDefinition6);
				}
			}
			else
			{
				LoadCombinationDefinition loadCombinationDefinition7 = New($"SLS_CH{num2++}", LoadCombinationState.Serviceability);
				h8WmpfoMnow(loadCombinationDefinition7, list_, 1.0);
				list.Add(loadCombinationDefinition7);
			}
		}
		if (flag3)
		{
			LoadCombinationDefinition loadCombinationDefinition8 = New("SLS_QP1", LoadCombinationState.Serviceability);
			h8WmpfoMnow(loadCombinationDefinition8, list_, 1.0);
			foreach (var item16 in list3)
			{
				string item12 = item16.Item1;
				List<string> item13 = item16.Item2;
				double num3 = Psi2(item12);
				if (num3 > 0.0)
				{
					h8WmpfoMnow(loadCombinationDefinition8, item13, num3);
				}
			}
			list.Add(loadCombinationDefinition8);
		}
		if (flag4 && list2.Any())
		{
			LoadCombinationDefinition loadCombinationDefinition9 = New("ACC_EQ_POS", LoadCombinationState.Ultimate);
			h8WmpfoMnow(loadCombinationDefinition9, list_, 1.0);
			foreach (var (text5, list_6) in list3)
			{
				if (!(text5 == "W") && !(text5 == "S"))
				{
					double num4 = Psi2(text5);
					if (num4 > 0.0)
					{
						h8WmpfoMnow(loadCombinationDefinition9, list_6, num4);
					}
				}
			}
			h8WmpfoMnow(loadCombinationDefinition9, list2, 1.0);
			list.Add(loadCombinationDefinition9);
			LoadCombinationDefinition loadCombinationDefinition10 = New("ACC_EQ_NEG", LoadCombinationState.Ultimate);
			h8WmpfoMnow(loadCombinationDefinition10, list_, 1.0);
			foreach (var (text6, list_7) in list3)
			{
				if (!(text6 == "W") && !(text6 == "S"))
				{
					double num5 = Psi2(text6);
					if (num5 > 0.0)
					{
						h8WmpfoMnow(loadCombinationDefinition10, list_7, num5);
					}
				}
			}
			h8WmpfoMnow(loadCombinationDefinition10, list2, -1.0);
			list.Add(loadCombinationDefinition10);
		}
		return list;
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

	private static void h8WmpfoMnow(LoadCombinationDefinition loadCombinationDefinition_0, List<string> list_0, double double_0)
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

	internal static bool ldQK1c665tHvwEhPE8ie()
	{
		return TQFCMq668MWQlaUq8lHg == null;
	}
}
