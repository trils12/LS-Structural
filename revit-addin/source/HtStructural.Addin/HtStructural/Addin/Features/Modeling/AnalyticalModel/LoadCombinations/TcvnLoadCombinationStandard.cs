using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class TcvnLoadCombinationStandard : ILoadCombinationStandard
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public string FMwvFeyR0e0;

		public List<LoadCaseMapping> TZwvFlrOkQC;

		internal static _003C_003Ec__DisplayClass15_0 eOIyqHIxOZku0PVdeSRW;

		internal bool ahlvFCHQPj0(ConsequenceClass c)
		{
			return c.Key == FMwvFeyR0e0;
		}

		internal List<string> G7LvFiRfsaD(string key)
		{
			return (from m in TZwvFlrOkQC
				where m.LoadCategory == key
				select m.Name).ToList();
		}

		internal static bool nPWQslIxq0w2XPghm9kH()
		{
			return eOIyqHIxOZku0PVdeSRW == null;
		}
	}

	[CompilerGenerated]
	private readonly IReadOnlyList<LoadCategoryDefinition> STamt9jhE01 = new List<LoadCategoryDefinition>
	{
		new LoadCategoryDefinition
		{
			Key = "NONE",
			DisplayName = "Không gán (Bỏ qua)",
			Tooltip = "Load case này sẽ không tham gia vào bất kỳ tổ hợp nào."
		},
		new LoadCategoryDefinition
		{
			Key = "SW",
			DisplayName = "SW: Tải bản thân",
			Tooltip = "Self-weight – Tải bản thân kết cấu.\nHệ số γf = 1.10 (TTGH1)  |  1.0 (TTGH2)"
		},
		new LoadCategoryDefinition
		{
			Key = "TTG",
			DisplayName = "TTG/TTS: Tường, Hoàn thiện",
			Tooltip = "Tĩnh tải tường xây và lớp hoàn thiện (siêu tĩnh tải).\nHệ số γf = 1.15 (TTGH1)  |  1.0 (TTGH2)"
		},
		new LoadCategoryDefinition
		{
			Key = "HT_AL",
			DisplayName = "HT_AL: Nhóm A, B, H, I, L",
			Tooltip = "Hoạt tải sàn nhóm A (nhà ở), B (văn phòng), H (mái), I (trực thăng), L (nhà kho nhỏ).\nHệ số γf = 1.30 (TTGH1)  |  1.0 (TTGH2)  |  ψ dài hạn = 0.35"
		},
		new LoadCategoryDefinition
		{
			Key = "HT_CD",
			DisplayName = "HT_CD: Nhóm C, D",
			Tooltip = "Hoạt tải sàn nhóm C (hội họp, nhà hàng), D (thương mại, cửa hàng).\nHệ số γf = 1.30 (TTGH1)  |  1.0 (TTGH2)  |  ψ dài hạn = 0.35"
		},
		new LoadCategoryDefinition
		{
			Key = "HT_E",
			DisplayName = "HT_E: Nhóm E",
			Tooltip = "Hoạt tải nhóm E (kho, vận hành nặng).\nHệ số γf = 1.30 (TTGH1)  |  1.0 (TTGH2)  |  ψ dài hạn = 0.35"
		},
		new LoadCategoryDefinition
		{
			Key = "HT_F",
			DisplayName = "HT_F: Bãi đỗ xe ≤3T",
			Tooltip = "Hoạt tải bãi đỗ xe nhẹ (phương tiện ≤ 3 tấn – nhóm F).\nHệ số γf = 1.30 (TTGH1)  |  1.0 (TTGH2)  |  ψ dài hạn = 0.60"
		},
		new LoadCategoryDefinition
		{
			Key = "W_X",
			DisplayName = "W_X: Gió X (+)",
			Tooltip = "Tải gió phương X (chiều dương). Engine sẽ tự sinh tổ hợp âm (±).\nHệ số γf = 2.10 (TTGH1)  |  1.0 (TTGH2)"
		},
		new LoadCategoryDefinition
		{
			Key = "W_Y",
			DisplayName = "W_Y: Gió Y (+)",
			Tooltip = "Tải gió phương Y (chiều dương). Engine sẽ tự sinh tổ hợp âm (±).\nHệ số γf = 2.10 (TTGH1)  |  1.0 (TTGH2)"
		},
		new LoadCategoryDefinition
		{
			Key = "W_XX",
			DisplayName = "W_XX: Gió XX (–)",
			Tooltip = "Tải gió phương X (chiều âm / ngược lại). Engine sẽ tự sinh tổ hợp âm (±).\nHệ số γf = 2.10 (TTGH1)  |  1.0 (TTGH2)"
		},
		new LoadCategoryDefinition
		{
			Key = "W_YY",
			DisplayName = "W_YY: Gió YY (–)",
			Tooltip = "Tải gió phương Y (chiều âm / ngược lại). Engine sẽ tự sinh tổ hợp âm (±).\nHệ số γf = 2.10 (TTGH1)  |  1.0 (TTGH2)"
		},
		new LoadCategoryDefinition
		{
			Key = "EQ_X",
			DisplayName = "EQ_X: Động đất X",
			Tooltip = "Tải động đất phương X theo TCVN 9386:2012. Dùng cho tổ hợp đặc biệt."
		},
		new LoadCategoryDefinition
		{
			Key = "EQ_Y",
			DisplayName = "EQ_Y: Động đất Y",
			Tooltip = "Tải động đất phương Y theo TCVN 9386:2012. Dùng cho tổ hợp đặc biệt."
		}
	};

	[CompilerGenerated]
	private readonly IReadOnlyList<ConsequenceClass> UOgmtxGWGI8 = new List<ConsequenceClass>
	{
		new ConsequenceClass
		{
			Key = "C1",
			DisplayName = "C1 – Nhà phụ trợ, kho, công trình tạm",
			ImportanceCoefficient = 0.85,
			Description = "Hệ số tầm quan trọng  k = 0.85"
		},
		new ConsequenceClass
		{
			Key = "C2",
			DisplayName = "C2 – Nhà dân dụng / công nghiệp thông thường",
			ImportanceCoefficient = 1.0,
			Description = "Hệ số tầm quan trọng  k = 1.0  (mặc định)"
		},
		new ConsequenceClass
		{
			Key = "C3",
			DisplayName = "C3 – Công trình quan trọng, đông người",
			ImportanceCoefficient = 1.15,
			Description = "Hệ số tầm quan trọng  k = 1.15"
		}
	};

	[CompilerGenerated]
	private readonly IReadOnlyList<ComboGroupDefinition> is8mtmH491A = new List<ComboGroupDefinition>
	{
		new ComboGroupDefinition
		{
			Key = "UCOMBO",
			EnabledByDefault = true,
			DisplayName = "UCOMBO – TTGH1 (Độ Bền / Cường độ)",
			Description = "Tổ hợp giới hạn độ bền – dùng cho tính toán tiết diện kết cấu (dầm, cột, móng).\nHệ số tải: γf_SW=1.10, γf_TTG=1.15, γf_HT=1.30, γf_W=2.10.\nHệ số tổ hợp ψ=1.0 (đơn) | ψ=0.9 (từ 2 tải trở lên) × k."
		},
		new ComboGroupDefinition
		{
			Key = "SCOMBO",
			EnabledByDefault = true,
			DisplayName = "SCOMBO – TTGH2 (Áp lực nền / Lún)",
			Description = "Tổ hợp kiểm tra áp lực nền và độ lún – dùng hệ số tải γf = 1.0.\nHệ số tổ hợp ψ=1.0 (đơn) | ψ=0.9 (từ 2 tải trở lên)."
		},
		new ComboGroupDefinition
		{
			Key = "SERV",
			EnabledByDefault = true,
			DisplayName = "TTTX – Tổ hợp Khai thác (Võng, Nứt)",
			Description = "TTTX_TTTT (tiêu chuẩn): γf=1.0 với tất cả tải.\nTTTX_TTDH (dài hạn): ψ=0.35 (HT_AL/CD) | ψ=0.60 (HT_F)."
		},
		new ComboGroupDefinition
		{
			Key = "SPECIAL",
			EnabledByDefault = false,
			DisplayName = "EQ_COMBO – Tổ hợp Đặc biệt (Động đất)",
			Description = "Tổ hợp có tải động đất theo TCVN 9386:2012.\nCông thức: G + 0.3·Q ± EQ."
		}
	};

	internal static object XFXbX66rV49wc069aCeO;

	public string Code => "TCVN2737:2023";

	public string DisplayName => "TCVN 2737:2023 (Việt Nam)";

	public IReadOnlyList<LoadCategoryDefinition> Categories
	{
		[CompilerGenerated]
		get
		{
			return STamt9jhE01;
		}
	}

	public IReadOnlyList<ConsequenceClass> ConsequenceClasses
	{
		[CompilerGenerated]
		get
		{
			return UOgmtxGWGI8;
		}
	}

	public IReadOnlyList<ComboGroupDefinition> ComboGroups
	{
		[CompilerGenerated]
		get
		{
			return is8mtmH491A;
		}
	}

	public string TvThhuZ2Us5(string string_0, string string_1 = null)
	{
		string text;
		object obj;
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			text = string_0.ToUpperInvariant().Replace(" ", "").Replace("_", "");
			if (string_1 != null)
			{
				obj = string_1.ToUpperInvariant().Trim();
				if (obj != null)
				{
					goto IL_004c;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_004c;
		}
		return "NONE";
		IL_004c:
		string text2 = (string)obj;
		if (text2.Contains("WIND") || text2.Contains("GIO"))
		{
			if (Contains(text, "XX", "-X", "X-", "XNEG", "XAM"))
			{
				return "W_XX";
			}
			if (Contains(text, "YY", "-Y", "Y-", "YNEG", "YAM"))
			{
				return "W_YY";
			}
			if (text.Contains("X"))
			{
				return "W_X";
			}
			if (text.Contains("Y"))
			{
				return "W_Y";
			}
		}
		else
		{
			if (text2.Contains("SEISMIC") || text2.Contains("QUAKE") || text2.Contains("EARTHQUAKE") || text2.Contains("DONGDAT"))
			{
				if (text.Contains("Y"))
				{
					return "EQ_Y";
				}
				return "EQ_X";
			}
			if (text2.Contains("LIVE") || text2.Contains("HOATTAI"))
			{
				if (Contains(text, "HTF", "PARKING", "BAIDOXE"))
				{
					return "HT_F";
				}
				if (!Contains(text, "HTCD"))
				{
					if (!Contains(text, "HTE"))
					{
						return "HT_AL";
					}
					return "HT_E";
				}
				return "HT_CD";
			}
			if (text2.Contains("DEAD") || text2.Contains("TINHTAI"))
			{
				if (!Contains(text, "SW", "SELFWEIGHT", "BANTHAN"))
				{
					return "TTG";
				}
				return "SW";
			}
		}
		if (Contains(text, "SW", "SELFWEIGHT", "BANTHAN"))
		{
			return "SW";
		}
		if (Contains(text, "TTG", "TTS", "TUONG", "HOANTH", "DEAD", "DL", "TINHTAI", "SDL", "WALL"))
		{
			return "TTG";
		}
		if (Contains(text, "HTCD"))
		{
			return "HT_CD";
		}
		if (Contains(text, "HTE"))
		{
			return "HT_E";
		}
		if (Contains(text, "HTF", "PARKING", "BAIDOXE"))
		{
			return "HT_F";
		}
		if (!Contains(text, "HTAL", "LIVE", "LL", "HOATTAI", "HT"))
		{
			if (Contains(text, "WXX", "WINDXX", "GXX", "WINXX", "W-X", "WIN-X", "WIND-X", "GIO-X", "WX-", "WINX-"))
			{
				return "W_XX";
			}
			if (Contains(text, "WYY", "WINDYY", "GYY", "WINYY", "W-Y", "WIN-Y", "WIND-Y", "GIO-Y", "WY-", "WINY-"))
			{
				return "W_YY";
			}
			if (!Contains(text, "WX", "WINDX", "GX", "GIOX", "WINX", "W+X", "WIN+X", "WIND+X", "GIO+X", "WX+", "WINX+"))
			{
				if (!Contains(text, "WY", "WINDY", "GY", "GIOY", "WINY", "W+Y", "WIN+Y", "WIND+Y", "GIO+Y", "WY+", "WINY+"))
				{
					if (Contains(text, "EQX", "DONGDATX", "EQ+X", "EQ-X"))
					{
						return "EQ_X";
					}
					if (!Contains(text, "EQY", "DONGDATY", "EQ+Y", "EQ-Y"))
					{
						return "NONE";
					}
					return "EQ_Y";
				}
				return "W_Y";
			}
			return "W_X";
		}
		return "HT_AL";
	}

	private static bool Contains(string haystack, params string[] needles)
	{
		return needles.Any((string n) => haystack.Contains(n));
	}

	public IEnumerable<LoadCombinationDefinition> Generate(IEnumerable<LoadCaseMapping> mappings, string consequenceClassKey, ComboGroupSelection options)
	{
		_003C_003Ec__DisplayClass15_0 CS_0024_003C_003E8__locals15 = new _003C_003Ec__DisplayClass15_0();
		CS_0024_003C_003E8__locals15.FMwvFeyR0e0 = consequenceClassKey;
		List<LoadCombinationDefinition> list = new List<LoadCombinationDefinition>();
		CS_0024_003C_003E8__locals15.TZwvFlrOkQC = mappings.ToList();
		double importanceCoefficient = (ConsequenceClasses.FirstOrDefault((ConsequenceClass c) => c.Key == CS_0024_003C_003E8__locals15.FMwvFeyR0e0) ?? ConsequenceClasses[1]).ImportanceCoefficient;
		bool flag = options.EnabledGroups.Contains("UCOMBO");
		bool flag2 = options.EnabledGroups.Contains("SCOMBO");
		bool flag3 = options.EnabledGroups.Contains("SERV");
		bool flag4 = options.EnabledGroups.Contains("SPECIAL");
		List<string> list_ = CS_0024_003C_003E8__locals15.G7LvFiRfsaD("SW");
		List<string> list_2 = CS_0024_003C_003E8__locals15.G7LvFiRfsaD("TTG");
		List<string> list2 = CS_0024_003C_003E8__locals15.G7LvFiRfsaD("HT_AL");
		List<string> list3 = CS_0024_003C_003E8__locals15.G7LvFiRfsaD("HT_CD");
		List<string> list4 = CS_0024_003C_003E8__locals15.G7LvFiRfsaD("HT_E");
		List<string> list5 = CS_0024_003C_003E8__locals15.G7LvFiRfsaD("HT_F");
		List<string> list6 = CS_0024_003C_003E8__locals15.G7LvFiRfsaD("W_X");
		List<string> list7 = CS_0024_003C_003E8__locals15.G7LvFiRfsaD("W_Y");
		List<string> list8 = CS_0024_003C_003E8__locals15.G7LvFiRfsaD("W_XX");
		List<string> list9 = CS_0024_003C_003E8__locals15.G7LvFiRfsaD("W_YY");
		List<string> list10 = CS_0024_003C_003E8__locals15.G7LvFiRfsaD("EQ_X");
		List<string> list11 = CS_0024_003C_003E8__locals15.G7LvFiRfsaD("EQ_Y");
		List<(string, List<string>)> list12 = new List<(string, List<string>)>();
		if (list2.Any())
		{
			list12.Add(("HT_AL", list2));
		}
		if (list3.Any())
		{
			list12.Add(("HT_CD", list3));
		}
		if (list4.Any())
		{
			list12.Add(("HT_E", list4));
		}
		if (list5.Any())
		{
			list12.Add(("HT_F", list5));
		}
		List<(string, List<string>, bool)> list13 = new List<(string, List<string>, bool)>();
		bool flag5 = list6.Any() && list8.Any();
		if (list6.Any())
		{
			list13.Add(("W_X", list6, !flag5));
		}
		if (list8.Any())
		{
			list13.Add(("W_XX", list8, !flag5));
		}
		bool flag6 = list7.Any() && list9.Any();
		if (list7.Any())
		{
			list13.Add(("W_Y", list7, !flag6));
		}
		if (list9.Any())
		{
			list13.Add(("W_YY", list9, !flag6));
		}
		if (flag)
		{
			int num = 1;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
			defaultInterpolatedStringHandler.AppendLiteral("UCOMBO");
			num = 2;
			defaultInterpolatedStringHandler.AppendFormatted(1);
			list.Add(xJ5mteDB7hA(defaultInterpolatedStringHandler.ToStringAndClear(), list_, list_2, importanceCoefficient));
			if (list12.Count != 1)
			{
				if (list12.Count > 1)
				{
					foreach (var item in list12)
					{
						LoadCombinationDefinition loadCombinationDefinition2 = xJ5mteDB7hA($"UCOMBO{num++}", list_, list_2, importanceCoefficient);
						PHrmtMNtJNP(loadCombinationDefinition2, item.Item2, 1.3 * importanceCoefficient);
						int num2 = 0;
						foreach (var item2 in list12)
						{
							if (!(item2.Item1 == item.Item1))
							{
								double num3 = ((num2 != 0) ? 0.7 : 0.9);
								PHrmtMNtJNP(loadCombinationDefinition2, item2.Item2, 1.3 * num3 * importanceCoefficient);
								num2++;
							}
						}
						list.Add(loadCombinationDefinition2);
					}
				}
			}
			else
			{
				(string, List<string>) tuple = list12[0];
				LoadCombinationDefinition loadCombinationDefinition3 = xJ5mteDB7hA($"UCOMBO{num++}", list_, list_2, importanceCoefficient);
				PHrmtMNtJNP(loadCombinationDefinition3, tuple.Item2, 1.3 * importanceCoefficient);
				list.Add(loadCombinationDefinition3);
			}
			foreach (var item3 in list13)
			{
				LoadCombinationDefinition loadCombinationDefinition4 = xJ5mteDB7hA($"UCOMBO{num++}", list_, list_2, importanceCoefficient);
				PHrmtMNtJNP(loadCombinationDefinition4, item3.Item2, 2.1 * importanceCoefficient);
				list.Add(loadCombinationDefinition4);
				if (item3.Item3)
				{
					LoadCombinationDefinition loadCombinationDefinition5 = xJ5mteDB7hA($"UCOMBO{num++}", list_, list_2, importanceCoefficient);
					PHrmtMNtJNP(loadCombinationDefinition5, item3.Item2, -2.1 * importanceCoefficient);
					list.Add(loadCombinationDefinition5);
				}
			}
			if (list12.Count > 0 && list13.Count > 0)
			{
				foreach (var item4 in list13)
				{
					foreach (var item5 in list12)
					{
						double double_ = 1.3 * importanceCoefficient;
						List<(string, List<string>, double)> list14 = new List<(string, List<string>, double)>();
						foreach (var item6 in list12)
						{
							if (item6.Item1 != item5.Item1)
							{
								list14.Add((item6.Item1, item6.Item2, 1.3));
							}
						}
						list14.Add((item4.Item1, item4.Item2, 2.1));
						LoadCombinationDefinition loadCombinationDefinition6 = xJ5mteDB7hA($"UCOMBO{num++}", list_, list_2, importanceCoefficient);
						PHrmtMNtJNP(loadCombinationDefinition6, item5.Item2, double_);
						for (int num4 = 0; num4 < list14.Count; num4++)
						{
							double num5 = ((num4 != 0) ? 0.7 : 0.9);
							PHrmtMNtJNP(loadCombinationDefinition6, list14[num4].Item2, list14[num4].Item3 * num5 * importanceCoefficient);
						}
						list.Add(loadCombinationDefinition6);
						if (item4.Item3)
						{
							LoadCombinationDefinition loadCombinationDefinition7 = xJ5mteDB7hA($"UCOMBO{num++}", list_, list_2, importanceCoefficient);
							PHrmtMNtJNP(loadCombinationDefinition7, item5.Item2, double_);
							for (int num6 = 0; num6 < list14.Count; num6++)
							{
								double num7 = ((num6 != 0) ? 0.7 : 0.9);
								double num8 = ((!list14[num6].Item1.StartsWith("W_")) ? 1.0 : (-1.0));
								PHrmtMNtJNP(loadCombinationDefinition7, list14[num6].Item2, num8 * list14[num6].Item3 * num7 * importanceCoefficient);
							}
							list.Add(loadCombinationDefinition7);
						}
					}
					List<(string, List<string>, double)> list15 = new List<(string, List<string>, double)>();
					foreach (var item7 in list12)
					{
						list15.Add((item7.Item1, item7.Item2, 1.3));
					}
					LoadCombinationDefinition loadCombinationDefinition8 = xJ5mteDB7hA($"UCOMBO{num++}", list_, list_2, importanceCoefficient);
					PHrmtMNtJNP(loadCombinationDefinition8, item4.Item2, 2.1 * importanceCoefficient);
					for (int num9 = 0; num9 < list15.Count; num9++)
					{
						double num10 = ((num9 != 0) ? 0.7 : 0.9);
						PHrmtMNtJNP(loadCombinationDefinition8, list15[num9].Item2, list15[num9].Item3 * num10 * importanceCoefficient);
					}
					list.Add(loadCombinationDefinition8);
					if (item4.Item3)
					{
						LoadCombinationDefinition loadCombinationDefinition9 = xJ5mteDB7hA($"UCOMBO{num++}", list_, list_2, importanceCoefficient);
						PHrmtMNtJNP(loadCombinationDefinition9, item4.Item2, -2.1 * importanceCoefficient);
						for (int num11 = 0; num11 < list15.Count; num11++)
						{
							double num12 = ((num11 != 0) ? 0.7 : 0.9);
							PHrmtMNtJNP(loadCombinationDefinition9, list15[num11].Item2, list15[num11].Item3 * num12 * importanceCoefficient);
						}
						list.Add(loadCombinationDefinition9);
					}
				}
			}
		}
		if (flag2)
		{
			int num13 = 1;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(6, 1);
			defaultInterpolatedStringHandler2.AppendLiteral("SCOMBO");
			num13 = 2;
			defaultInterpolatedStringHandler2.AppendFormatted(1);
			list.Add(E1qmtlVSRCF(defaultInterpolatedStringHandler2.ToStringAndClear(), list_, list_2));
			if (list12.Count != 1)
			{
				if (list12.Count > 1)
				{
					foreach (var item8 in list12)
					{
						LoadCombinationDefinition loadCombinationDefinition10 = E1qmtlVSRCF($"SCOMBO{num13++}", list_, list_2);
						PHrmtMNtJNP(loadCombinationDefinition10, item8.Item2, 1.0);
						int num14 = 0;
						foreach (var item9 in list12)
						{
							if (!(item9.Item1 == item8.Item1))
							{
								double num15 = ((num14 != 0) ? 0.7 : 0.9);
								PHrmtMNtJNP(loadCombinationDefinition10, item9.Item2, 1.0 * num15);
								num14++;
							}
						}
						list.Add(loadCombinationDefinition10);
					}
				}
			}
			else
			{
				(string, List<string>) tuple2 = list12[0];
				LoadCombinationDefinition loadCombinationDefinition11 = E1qmtlVSRCF($"SCOMBO{num13++}", list_, list_2);
				PHrmtMNtJNP(loadCombinationDefinition11, tuple2.Item2, 1.0);
				list.Add(loadCombinationDefinition11);
			}
			foreach (var item10 in list13)
			{
				LoadCombinationDefinition loadCombinationDefinition12 = E1qmtlVSRCF($"SCOMBO{num13++}", list_, list_2);
				PHrmtMNtJNP(loadCombinationDefinition12, item10.Item2, 1.0);
				list.Add(loadCombinationDefinition12);
				if (item10.Item3)
				{
					LoadCombinationDefinition loadCombinationDefinition13 = E1qmtlVSRCF($"SCOMBO{num13++}", list_, list_2);
					PHrmtMNtJNP(loadCombinationDefinition13, item10.Item2, -1.0);
					list.Add(loadCombinationDefinition13);
				}
			}
			if (list12.Count > 0 && list13.Count > 0)
			{
				foreach (var item11 in list13)
				{
					foreach (var item12 in list12)
					{
						double double_2 = 1.0;
						List<(string, List<string>)> list16 = new List<(string, List<string>)>();
						foreach (var item13 in list12)
						{
							if (item13.Item1 != item12.Item1)
							{
								list16.Add((item13.Item1, item13.Item2));
							}
						}
						list16.Add((item11.Item1, item11.Item2));
						LoadCombinationDefinition loadCombinationDefinition14 = E1qmtlVSRCF($"SCOMBO{num13++}", list_, list_2);
						PHrmtMNtJNP(loadCombinationDefinition14, item12.Item2, double_2);
						for (int num16 = 0; num16 < list16.Count; num16++)
						{
							double num17 = ((num16 != 0) ? 0.7 : 0.9);
							PHrmtMNtJNP(loadCombinationDefinition14, list16[num16].Item2, 1.0 * num17);
						}
						list.Add(loadCombinationDefinition14);
						if (item11.Item3)
						{
							LoadCombinationDefinition loadCombinationDefinition15 = E1qmtlVSRCF($"SCOMBO{num13++}", list_, list_2);
							PHrmtMNtJNP(loadCombinationDefinition15, item12.Item2, double_2);
							for (int num18 = 0; num18 < list16.Count; num18++)
							{
								double num19 = ((num18 != 0) ? 0.7 : 0.9);
								double num20 = ((!list16[num18].Item1.StartsWith("W_")) ? 1.0 : (-1.0));
								PHrmtMNtJNP(loadCombinationDefinition15, list16[num18].Item2, num20 * 1.0 * num19);
							}
							list.Add(loadCombinationDefinition15);
						}
					}
					List<(string, List<string>)> list17 = new List<(string, List<string>)>();
					foreach (var item14 in list12)
					{
						list17.Add((item14.Item1, item14.Item2));
					}
					LoadCombinationDefinition loadCombinationDefinition16 = E1qmtlVSRCF($"SCOMBO{num13++}", list_, list_2);
					PHrmtMNtJNP(loadCombinationDefinition16, item11.Item2, 1.0);
					for (int num21 = 0; num21 < list17.Count; num21++)
					{
						double num22 = ((num21 != 0) ? 0.7 : 0.9);
						PHrmtMNtJNP(loadCombinationDefinition16, list17[num21].Item2, 1.0 * num22);
					}
					list.Add(loadCombinationDefinition16);
					if (item11.Item3)
					{
						LoadCombinationDefinition loadCombinationDefinition17 = E1qmtlVSRCF($"SCOMBO{num13++}", list_, list_2);
						PHrmtMNtJNP(loadCombinationDefinition17, item11.Item2, -1.0);
						for (int num23 = 0; num23 < list17.Count; num23++)
						{
							double num24 = ((num23 != 0) ? 0.7 : 0.9);
							PHrmtMNtJNP(loadCombinationDefinition17, list17[num23].Item2, 1.0 * num24);
						}
						list.Add(loadCombinationDefinition17);
					}
				}
			}
		}
		if (flag3)
		{
			LoadCombinationDefinition loadCombinationDefinition18 = E1qmtlVSRCF("TTTX_TTTT", list_, list_2);
			foreach (var item15 in list12)
			{
				PHrmtMNtJNP(loadCombinationDefinition18, item15.Item2, 1.0);
			}
			list.Add(loadCombinationDefinition18);
			LoadCombinationDefinition loadCombinationDefinition19 = E1qmtlVSRCF("TTTX_TTDH", list_, list_2);
			foreach (var item16 in list12)
			{
				double num25 = K4dmtiICitr(item16.Item1);
				if (num25 > 0.0)
				{
					PHrmtMNtJNP(loadCombinationDefinition19, item16.Item2, num25);
				}
			}
			list.Add(loadCombinationDefinition19);
		}
		if (flag4)
		{
			int num26 = 1;
			List<string>[] array = new List<string>[2] { list10, list11 };
			foreach (List<string> list18 in array)
			{
				if (!list18.Any())
				{
					continue;
				}
				LoadCombinationDefinition loadCombinationDefinition20 = E1qmtlVSRCF($"EQ_COMBO{num26++}", list_, list_2);
				foreach (var item17 in list12)
				{
					double num28 = K4dmtiICitr(item17.Item1);
					if (num28 > 0.0)
					{
						PHrmtMNtJNP(loadCombinationDefinition20, item17.Item2, num28);
					}
				}
				PHrmtMNtJNP(loadCombinationDefinition20, list18, 1.0);
				loadCombinationDefinition20.State = LoadCombinationState.Ultimate;
				list.Add(loadCombinationDefinition20);
				LoadCombinationDefinition loadCombinationDefinition21 = E1qmtlVSRCF($"EQ_COMBO{num26++}", list_, list_2);
				foreach (var item18 in list12)
				{
					double num29 = K4dmtiICitr(item18.Item1);
					if (num29 > 0.0)
					{
						PHrmtMNtJNP(loadCombinationDefinition21, item18.Item2, num29);
					}
				}
				PHrmtMNtJNP(loadCombinationDefinition21, list18, -1.0);
				loadCombinationDefinition21.State = LoadCombinationState.Ultimate;
				list.Add(loadCombinationDefinition21);
			}
		}
		return list;
	}

	private static double K4dmtiICitr(string string_0)
	{
		switch (string_0)
		{
		case "HT_AL":
		case "HT_CD":
		case "HT_E":
			return 0.35;
		case "HT_F":
			return 0.6;
		default:
			return 0.0;
		}
	}

	private static LoadCombinationDefinition xJ5mteDB7hA(string string_0, List<string> list_0, List<string> list_1, double double_0)
	{
		LoadCombinationDefinition loadCombinationDefinition2 = New(string_0, LoadCombinationState.Ultimate);
		PHrmtMNtJNP(loadCombinationDefinition2, list_0, 1.1 * double_0);
		PHrmtMNtJNP(loadCombinationDefinition2, list_1, 1.15 * double_0);
		return loadCombinationDefinition2;
	}

	private static LoadCombinationDefinition E1qmtlVSRCF(string string_0, List<string> list_0, List<string> list_1)
	{
		LoadCombinationDefinition loadCombinationDefinition2 = New(string_0, LoadCombinationState.Serviceability);
		PHrmtMNtJNP(loadCombinationDefinition2, list_0, 1.0);
		PHrmtMNtJNP(loadCombinationDefinition2, list_1, 1.0);
		return loadCombinationDefinition2;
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

	private static void PHrmtMNtJNP(LoadCombinationDefinition loadCombinationDefinition_0, List<string> list_0, double double_0)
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

	internal static bool lmcOhj6rnvwI26riOIFX()
	{
		return XFXbX66rV49wc069aCeO == null;
	}
}
