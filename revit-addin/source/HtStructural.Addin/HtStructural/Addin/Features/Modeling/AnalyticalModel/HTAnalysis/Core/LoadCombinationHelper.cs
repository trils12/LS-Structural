using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class LoadCombinationHelper
{
	private static readonly string[] YS6NgeecJgu;

	private static readonly string[] IDZNglXs3Vv;

	private static readonly string[] EEMNgMbe1XU;

	private static readonly string[] t6INg9hF3rP;

	internal static object m7LRaP6djMuDePsNrb5l;

	public static bool YhDNqdawkxU(string? string_4, HtRevitLoadCombination? htRevitLoadCombination_0 = null)
	{
		object obj;
		if (htRevitLoadCombination_0 == null || string.IsNullOrWhiteSpace(htRevitLoadCombination_0.Type) || !htRevitLoadCombination_0.Type.Trim().Equals("Envelope", StringComparison.OrdinalIgnoreCase))
		{
			if (string.IsNullOrWhiteSpace(string_4))
			{
				if (htRevitLoadCombination_0 != null)
				{
					string name = htRevitLoadCombination_0.Name;
					if (name != null)
					{
						obj = name.Trim();
						if (obj != null)
						{
							goto IL_0054;
						}
					}
					else
					{
						obj = null;
					}
				}
				else
				{
					obj = null;
				}
				obj = string.Empty;
			}
			else
			{
				obj = string_4.Trim();
			}
			goto IL_0054;
		}
		return true;
		IL_0054:
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		string text2 = text.ToUpperInvariant();
		if (!(text2 == "BAO") && !(text2 == "ENVELOPE") && !text2.StartsWith("BAO_", StringComparison.Ordinal) && !text2.StartsWith("BAO ", StringComparison.Ordinal) && !text2.StartsWith("BAO-", StringComparison.Ordinal))
		{
			if (text2.IndexOf("ENVELOPE", StringComparison.Ordinal) >= 0 || text2.IndexOf("_BAO", StringComparison.Ordinal) >= 0 || text2.IndexOf("BAO_", StringComparison.Ordinal) >= 0 || text2.IndexOf(" BAO", StringComparison.Ordinal) >= 0)
			{
				return true;
			}
			return text2.IndexOf("BAO ", StringComparison.Ordinal) >= 0;
		}
		return true;
	}

	public static string YiVNqpT8lkb(string? string_4, HtRevitLoadCombination? htRevitLoadCombination_0 = null)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(string_4))
		{
			obj = string_4.Trim();
		}
		else
		{
			if (htRevitLoadCombination_0 == null)
			{
				obj = null;
			}
			else
			{
				string name = htRevitLoadCombination_0.Name;
				if (name != null)
				{
					obj = name.Trim();
					if (obj != null)
					{
						goto IL_0011;
					}
				}
				else
				{
					obj = null;
				}
			}
			obj = string.Empty;
		}
		goto IL_0011;
		IL_0011:
		string text = ((string)obj).ToUpperInvariant();
		int num = 0;
		while (true)
		{
			if (num < YS6NgeecJgu.Length)
			{
				if (text.IndexOf(YS6NgeecJgu[num], StringComparison.Ordinal) < 0)
				{
					num++;
					continue;
				}
				return "LONG_TERM";
			}
			int num2 = 0;
			while (true)
			{
				if (num2 < IDZNglXs3Vv.Length)
				{
					if (text.IndexOf(IDZNglXs3Vv[num2], StringComparison.Ordinal) < 0)
					{
						num2++;
						continue;
					}
					return "SHORT_TERM";
				}
				int num3 = 0;
				while (true)
				{
					if (num3 >= EEMNgMbe1XU.Length)
					{
						if (htRevitLoadCombination_0 != null && htRevitLoadCombination_0.Components != null && htRevitLoadCombination_0.Components.Count > 0)
						{
							bool flag = false;
							bool flag2 = false;
							bool flag3 = false;
							bool flag4 = false;
							foreach (KeyValuePair<string, double> component in htRevitLoadCombination_0.Components)
							{
								if (!(Math.Abs(component.Value) >= 1E-06))
								{
									continue;
								}
								string text2 = (component.Key ?? string.Empty).Trim().ToUpperInvariant();
								bool flag5 = false;
								for (int i = 0; i < EEMNgMbe1XU.Length; i++)
								{
									if (text2.IndexOf(EEMNgMbe1XU[i], StringComparison.Ordinal) >= 0)
									{
										flag5 = true;
										break;
									}
								}
								if (!flag5)
								{
									bool flag6 = false;
									for (int j = 0; j < t6INg9hF3rP.Length; j++)
									{
										if (text2.IndexOf(t6INg9hF3rP[j], StringComparison.Ordinal) >= 0)
										{
											flag6 = true;
											break;
										}
									}
									if (flag6)
									{
										if (Math.Abs(component.Value) <= 0.71)
										{
											flag3 = true;
										}
										else
										{
											flag2 = true;
										}
									}
									else
									{
										flag4 = true;
									}
								}
								else
								{
									flag = true;
								}
							}
							if (flag | flag2)
							{
								break;
							}
							if (flag3 | flag4)
							{
								return "LONG_TERM";
							}
						}
						return "SHORT_TERM";
					}
					if (text.IndexOf(EEMNgMbe1XU[num3], StringComparison.Ordinal) < 0)
					{
						num3++;
						continue;
					}
					return "SHORT_TERM";
				}
				break;
			}
			break;
		}
		return "SHORT_TERM";
	}

	public static string Y7ENqtZs3Qp(string string_4, string string_5, string string_6, bool bool_0)
	{
		string text = dCmNgHSfeHN(string_4);
		bool flag = string.Equals(string_5?.Trim(), "SLS", StringComparison.OrdinalIgnoreCase);
		bool flag2 = string.Equals(string_6?.Trim(), "LONG_TERM", StringComparison.OrdinalIgnoreCase);
		if (bool_0)
		{
			switch (text)
			{
			case "COLUMN_WALL":
			case "SINGLE_FOOTING":
			case "PILE_CAP":
			case "STRIP_FOOTING":
			case "FOUNDATION_BEAM":
				if (!flag)
				{
					return "KHÔNG DÙNG (Bao mất đồng thời N-Mx-My)";
				}
				return "KHÔNG DÙNG (Bao mất đồng thời N-Mx-My SLS)";
			default:
				if (flag)
				{
					return "Dự phòng SLS (ưu tiên tách Ngắn hạn & Dài hạn)";
				}
				return "Dự phòng ULS (chỉ dùng nếu thiếu UCOMBO lẻ)";
			}
		}
		switch (text)
		{
		case "BEAM":
			if (flag)
			{
				if (!flag2)
				{
					return "Võng tức thời f_st, Nứt a_crc <= 0.4mm";
				}
				return "Võng dài hạn f_lt <= L/200, Nứt a_crc <= 0.3mm";
			}
			return "Cốt dọc Mmax/Mmin, Cốt đai Qmax, Xoắn";
		case "FOUNDATION_BEAM":
			if (!flag)
			{
				return "Thép dọc sườn dầm móng, Cốt đai cắt V";
			}
			if (flag2)
			{
				return "Võng & Nứt dài hạn dầm móng a_crc <= 0.3mm";
			}
			return "Nứt ngắn hạn a_crc <= 0.4mm, Kiểm tra áp lực nền";
		case "SINGLE_FOOTING":
			if (!flag)
			{
				return "Thép bản móng, Chọc thủng cột, Cắt";
			}
			return "Áp lực đất đáy móng p_tb/p_max <= R, Lún nền";
		default:
			if (!flag)
			{
				return "Kiểm tra cường độ (ULS)";
			}
			return "Kiểm tra điều kiện sử dụng (SLS)";
		case "STRIP_FOOTING":
			if (flag)
			{
				return "Áp lực đất nền p <= R, Lún & nghiêng (γ_f=1.0)";
			}
			return "Thép bản cánh móng băng, Cắt & Chọc thủng";
		case "PILE_CAP":
			if (flag)
			{
				return "Sức chịu tải đất nền cọc P_max <= R_c,d, Lún";
			}
			return "Thép đài cọc, Chọc thủng cột & cọc, Cắt";
		case "SLAB":
			if (!flag)
			{
				return "Thép sàn Mx/My (nhịp & gối), Chọc thủng";
			}
			if (flag2)
			{
				return "Võng dài hạn sàn, Nứt dài hạn a_crc <= 0.3mm";
			}
			return "Võng tức thời sàn, Nứt ngắn hạn a_crc <= 0.4mm";
		case "COLUMN_WALL":
			if (!flag)
			{
				return "Thép dọc N-Mx-My đồng thời, Cắt, Uốn dọc";
			}
			if (!flag2)
			{
				return "Chuyển vị đỉnh & trôi tầng (H/500, h_s/500)";
			}
			return "Từ biến φ_L, uốn dọc dài hạn η";
		}
	}

	public static string sCLNqz0I9fn(string string_4, string string_5, string string_6, string string_7, bool bool_0)
	{
		string text = dCmNgHSfeHN(string_4);
		string text2 = (string.IsNullOrWhiteSpace(string_5) ? "(Combo)" : string_5.Trim());
		string text3 = text2.ToUpperInvariant();
		bool flag = string.Equals(string_6?.Trim(), "SLS", StringComparison.OrdinalIgnoreCase);
		bool flag2 = string.Equals(string_7?.Trim(), "LONG_TERM", StringComparison.OrdinalIgnoreCase);
		if (!bool_0)
		{
			if (flag)
			{
				switch (text)
				{
				case "BEAM":
				case "SLAB":
					if (flag2)
					{
						return text2 + ": SLS dài hạn (TTTX_TTDH) kiểm tra độ võng từ biến dài hạn f <= L/200 và vết nứt dài hạn <= 0.3mm.";
					}
					return text2 + ": SLS toàn phần ngắn hạn (TTTX_TTTT) kiểm tra võng tức thời và vết nứt ngắn hạn <= 0.4mm.";
				case "SINGLE_FOOTING":
				case "STRIP_FOOTING":
					return text2 + ": Tổ hợp tiêu chuẩn SLS (γ_f=1.0) kiểm tra áp lực đất đáy móng p_tb/p_max <= R và độ lún.";
				case "PILE_CAP":
					return text2 + ": Tổ hợp tiêu chuẩn SLS (γ_f=1.0) kiểm tra sức chịu tải địa kỹ thuật cọc P_max <= R_c,d & nhổ cọc.";
				default:
					if (!flag2)
					{
						return text2 + ": Tổ hợp sử dụng ngắn hạn (SLS Short-Term).";
					}
					return text2 + ": Tổ hợp sử dụng dài hạn (SLS Long-Term).";
				case "FOUNDATION_BEAM":
					if (!flag2)
					{
						return text2 + ": SLS ngắn hạn (γ_f=1.0) kiểm tra nứt ngắn hạn (<= 0.4mm) và áp lực nền dưới dầm móng.";
					}
					return text2 + ": SLS dài hạn kiểm tra nứt dài hạn (<= 0.3mm) và võng dầm móng trên nền đàn hồi.";
				case "COLUMN_WALL":
					if (flag2)
					{
						return text2 + ": SLS dài hạn (tựa thường xuyên) xác định hệ số từ biến φ_L và độ lệch tâm dài hạn cột/vách.";
					}
					return text2 + ": SLS ngắn hạn (γ_f=1.0) kiểm tra chuyển vị đỉnh H/500 và chuyển vị lệch tầng Δ/h_s <= 1/500.";
				}
			}
			bool flag3 = text3.IndexOf("SPEC", StringComparison.Ordinal) >= 0 || text3.IndexOf("EQ", StringComparison.Ordinal) >= 0 || text3.IndexOf("SEIS", StringComparison.Ordinal) >= 0 || text3.IndexOf("DD", StringComparison.Ordinal) >= 0;
			bool flag4 = text3.IndexOf("WIND", StringComparison.Ordinal) >= 0 || text3.IndexOf("GIO", StringComparison.Ordinal) >= 0 || text3.IndexOf("W", StringComparison.Ordinal) == 0;
			switch (text)
			{
			case "SLAB":
				return text2 + ": Tổ hợp ULS kiểm toán mô men uốn 2 phương Mx/My (nhịp, gối) và kiểm tra chọc thủng sàn.";
			case "STRIP_FOOTING":
				return text2 + ": Tổ hợp ULS đồng thời tính thép bản cánh móng băng & kiểm tra cắt/chọc thủng.";
			case "FOUNDATION_BEAM":
				return text2 + ": Tổ hợp ULS đồng thời tính thép dọc chịu uốn & cốt đai dầm móng.";
			default:
				return text2 + ": Tổ hợp cường độ ULS theo TCVN 2737:2023.";
			case "BEAM":
				if (flag4)
				{
					return text2 + ": Tổ hợp ULS (có gió) kiểm toán mô men uốn Mmax/Mmin, lực cắt & đổi dấu đầu dầm.";
				}
				return text2 + ": Tổ hợp ULS cơ bản kiểm toán thép dọc trên/dưới và cốt đai chịu cắt dầm.";
			case "COLUMN_WALL":
				if (flag3)
				{
					return text2 + ": Tổ hợp đặc biệt có động đất (TCVN 9386) kiểm toán N-Mx-My đồng thời cho Cột/Vách.";
				}
				return text2 + ": Tổ hợp cơ bản ULS giữ đồng thời cặp (N, Mx, My, V) để tính thép & uốn dọc Cột/Vách.";
			case "SINGLE_FOOTING":
				return text2 + ": Tổ hợp ULS đồng thời (N, Mx, My) tính thép uốn bản móng đơn & kiểm tra chọc thủng.";
			case "PILE_CAP":
				return text2 + ": Tổ hợp ULS đồng thời phân phối lực cọc để tính thép đài cọc & chọc thủng cột/cọc.";
			}
		}
		switch (text)
		{
		case "SINGLE_FOOTING":
		case "PILE_CAP":
		case "STRIP_FOOTING":
		case "FOUNDATION_BEAM":
			if (!flag)
			{
				return text2 + ": Bỏ chọn cho Móng vì thiết kế BTCT/chọc thủng cần nội lực đồng thời theo từng UCOMBO.";
			}
			return text2 + ": Bỏ chọn cho Móng vì tải đất nền/cọc cần cặp phản lực (N, Mx, My) đồng thời (γ_f=1.0).";
		default:
			if (!flag)
			{
				return text2 + ": Tổ hợp bao ULS; chỉ bật dự phòng khi không có UCOMBO lẻ để giữ nguyên nội lực đồng thời.";
			}
			return text2 + ": Tổ hợp bao SLS không phân biệt ngắn hạn/dài hạn; ưu tiên dùng TTTX_TTTT & TTTX_TTDH.";
		case "COLUMN_WALL":
			if (!flag)
			{
				return text2 + ": BẮT BUỘC BỎ CHỌN cho Cột/Vách vì Bao tách rời N_max, Mx_max, My_max không đồng thời.";
			}
			return text2 + ": Tổ hợp bao SLS không đồng thời N-Δ; bỏ chọn để dùng trực tiếp TTTX_TTDH & TTTX_TTTT/SCOMBO.";
		}
	}

	public static void MLiNgVWUq4y(string string_4, IList<LoadComboItem> ilist_0, IList<LoadComboItem> ilist_1, IList<HtRevitLoadCombination>? allCombos = null, bool bool_0 = false)
	{
		string text = dCmNgHSfeHN(string_4);
		Dictionary<string, HtRevitLoadCombination> dictionary = C71NgU59ZSh(allCombos);
		if (ilist_0 != null && ilist_0.Count > 0)
		{
			bool flag = bool_0 && ilist_0.Any((LoadComboItem x) => x?.IsSelected ?? false);
			bool flag2 = false;
			for (int num = 0; num < ilist_0.Count; num++)
			{
				LoadComboItem loadComboItem = ilist_0[num];
				if (loadComboItem != null)
				{
					dictionary.TryGetValue(loadComboItem.Name ?? string.Empty, out var value);
					if (!YhDNqdawkxU(loadComboItem.Name, value) && !iCVNgLe0p3y(loadComboItem.Name, value))
					{
						flag2 = true;
						break;
					}
				}
			}
			for (int num2 = 0; num2 < ilist_0.Count; num2++)
			{
				LoadComboItem loadComboItem2 = ilist_0[num2];
				if (loadComboItem2 == null)
				{
					continue;
				}
				dictionary.TryGetValue(loadComboItem2.Name ?? string.Empty, out var value2);
				bool flag3 = YhDNqdawkxU(loadComboItem2.Name, value2);
				loadComboItem2.SlsRole = "ULS";
				loadComboItem2.TargetChecks = Y7ENqtZs3Qp(text, "ULS", "ULS", flag3);
				loadComboItem2.Purpose = sCLNqz0I9fn(text, loadComboItem2.Name ?? string.Empty, "ULS", "ULS", flag3);
				if (!flag)
				{
					if (!flag3)
					{
						loadComboItem2.IsSelected = !iCVNgLe0p3y(loadComboItem2.Name, value2);
					}
					else if (text == "BEAM" || text == "SLAB")
					{
						loadComboItem2.IsSelected = !flag2;
					}
					else
					{
						loadComboItem2.IsSelected = false;
					}
				}
			}
		}
		if (ilist_1 == null || ilist_1.Count <= 0)
		{
			return;
		}
		bool flag4 = bool_0 && ilist_1.Any((LoadComboItem x) => x?.IsSelected ?? false);
		bool flag5 = false;
		bool flag6 = false;
		bool flag7 = false;
		bool flag8 = false;
		bool flag9 = false;
		for (int num3 = 0; num3 < ilist_1.Count; num3++)
		{
			LoadComboItem loadComboItem3 = ilist_1[num3];
			if (loadComboItem3 != null)
			{
				dictionary.TryGetValue(loadComboItem3.Name ?? string.Empty, out var value3);
				if (!YhDNqdawkxU(loadComboItem3.Name, value3))
				{
					flag5 = true;
				}
				string text2 = (loadComboItem3.Name ?? string.Empty).Trim().ToUpperInvariant();
				if (text2.IndexOf("TTTX_TTTT", StringComparison.Ordinal) >= 0 || text2 == "TTTT")
				{
					flag6 = true;
					flag8 = true;
				}
				if (text2.IndexOf("TTTX_TTDH", StringComparison.Ordinal) >= 0 || text2 == "TTDH")
				{
					flag7 = true;
					flag8 = true;
				}
				if (text2.StartsWith("TTTX", StringComparison.Ordinal))
				{
					flag8 = true;
				}
				if (text2.StartsWith("SCOMBO", StringComparison.Ordinal))
				{
					flag9 = true;
				}
			}
		}
		for (int num4 = 0; num4 < ilist_1.Count; num4++)
		{
			LoadComboItem loadComboItem4 = ilist_1[num4];
			if (loadComboItem4 == null)
			{
				continue;
			}
			dictionary.TryGetValue(loadComboItem4.Name ?? string.Empty, out var value4);
			bool flag10 = YhDNqdawkxU(loadComboItem4.Name, value4);
			string text3 = (loadComboItem4.SlsRole = YiVNqpT8lkb(loadComboItem4.Name, value4));
			loadComboItem4.TargetChecks = Y7ENqtZs3Qp(text, "SLS", text3, flag10);
			loadComboItem4.Purpose = sCLNqz0I9fn(text, loadComboItem4.Name ?? string.Empty, "SLS", text3, flag10);
			if (flag4)
			{
				continue;
			}
			if (!flag10)
			{
				string text5 = (loadComboItem4.Name ?? string.Empty).Trim().ToUpperInvariant();
				bool flag11 = text5.IndexOf("TTTX_TTTT", StringComparison.Ordinal) >= 0 || text5 == "TTTT";
				bool flag12 = text5.IndexOf("TTTX_TTDH", StringComparison.Ordinal) >= 0 || text5 == "TTDH";
				bool flag13 = text5.StartsWith("SCOMBO", StringComparison.Ordinal);
				if (text != null)
				{
					switch (text.Length)
					{
					case 4:
					{
						char c = text[0];
						if (c == 'B')
						{
							if (!(text == "BEAM"))
							{
								break;
							}
						}
						else if (c != 'S' || !(text == "SLAB"))
						{
							break;
						}
						goto IL_04e1;
					}
					case 15:
						if (!(text == "FOUNDATION_BEAM"))
						{
							break;
						}
						goto IL_04e1;
					case 11:
						if (text == "COLUMN_WALL")
						{
							if (!(flag8 | flag9))
							{
								loadComboItem4.IsSelected = true;
							}
							else
							{
								loadComboItem4.IsSelected = (flag12 | flag11 | flag13) || text3 == "LONG_TERM";
							}
							continue;
						}
						break;
					case 14:
						if (!(text == "SINGLE_FOOTING"))
						{
							break;
						}
						goto IL_059e;
					case 8:
						if (!(text == "PILE_CAP"))
						{
							break;
						}
						goto IL_059e;
					case 13:
						{
							if (!(text == "STRIP_FOOTING"))
							{
								break;
							}
							goto IL_059e;
						}
						IL_059e:
						if (!(flag9 | flag8))
						{
							loadComboItem4.IsSelected = true;
						}
						else
						{
							loadComboItem4.IsSelected = (flag13 | flag11 | flag12) || text5.StartsWith("TTTX", StringComparison.Ordinal);
						}
						continue;
						IL_04e1:
						if (!(flag6 & flag7))
						{
							if (!flag8)
							{
								if (!flag9)
								{
									loadComboItem4.IsSelected = true;
								}
								else
								{
									loadComboItem4.IsSelected = flag13 || text3 == "LONG_TERM";
								}
							}
							else
							{
								loadComboItem4.IsSelected = (flag11 | flag12) || text5.StartsWith("TTTX", StringComparison.Ordinal) || ((!flag6 & flag13) && num4 == u6MNgClGYCL(ilist_1, dictionary));
							}
						}
						else
						{
							loadComboItem4.IsSelected = flag11 | flag12;
						}
						continue;
					}
				}
				loadComboItem4.IsSelected = true;
			}
			else if (text == "BEAM" || text == "SLAB")
			{
				loadComboItem4.IsSelected = !flag5;
			}
			else
			{
				loadComboItem4.IsSelected = false;
			}
		}
	}

	public static void L2RNgneymhi(HTAnalysisViewModel hTAnalysisViewModel_0, bool bool_0 = false)
	{
		if (hTAnalysisViewModel_0 != null)
		{
			List<HtRevitLoadCombination> allCombos = hTAnalysisViewModel_0.Engine?.RevitCombinations;
			MLiNgVWUq4y("COLUMN_WALL", hTAnalysisViewModel_0.ColumnDesignCombos, hTAnalysisViewModel_0.ColumnSlsCombos, allCombos, bool_0);
			MLiNgVWUq4y("BEAM", hTAnalysisViewModel_0.BeamDesignCombos, hTAnalysisViewModel_0.BeamSlsCombos, allCombos, bool_0);
			MLiNgVWUq4y("SLAB", hTAnalysisViewModel_0.SlabDesignCombos, hTAnalysisViewModel_0.SlabSlsCombos, allCombos, bool_0);
			MLiNgVWUq4y("SINGLE_FOOTING", hTAnalysisViewModel_0.FoundationDesignCombos, hTAnalysisViewModel_0.FoundationSlsCombos, allCombos, bool_0);
			MLiNgVWUq4y("PILE_CAP", hTAnalysisViewModel_0.PileCapDesignCombos, hTAnalysisViewModel_0.PileCapSlsCombos, allCombos, bool_0);
			MLiNgVWUq4y("STRIP_FOOTING", hTAnalysisViewModel_0.StripSlabDesignCombos, hTAnalysisViewModel_0.StripSlabSlsCombos, allCombos, bool_0);
			MLiNgVWUq4y("FOUNDATION_BEAM", hTAnalysisViewModel_0.FoundationBeamDesignCombos, hTAnalysisViewModel_0.FoundationBeamSlsCombos, allCombos, bool_0);
		}
	}

	public static string i3lNgsqIFi2(HTAnalysisViewModel hTAnalysisViewModel_0)
	{
		if (hTAnalysisViewModel_0 != null)
		{
			(string, string, ObservableCollection<LoadComboItem>, ObservableCollection<LoadComboItem>)[] array = new (string, string, ObservableCollection<LoadComboItem>, ObservableCollection<LoadComboItem>)[7]
			{
				("Cột & Vách (COLUMN_WALL)", "COLUMN_WALL", hTAnalysisViewModel_0.ColumnDesignCombos, hTAnalysisViewModel_0.ColumnSlsCombos),
				("Dầm khung (BEAM)", "BEAM", hTAnalysisViewModel_0.BeamDesignCombos, hTAnalysisViewModel_0.BeamSlsCombos),
				("Bản sàn (SLAB)", "SLAB", hTAnalysisViewModel_0.SlabDesignCombos, hTAnalysisViewModel_0.SlabSlsCombos),
				("Móng đơn (SINGLE_FOOTING)", "SINGLE_FOOTING", hTAnalysisViewModel_0.FoundationDesignCombos, hTAnalysisViewModel_0.FoundationSlsCombos),
				("Đài cọc (PILE_CAP)", "PILE_CAP", hTAnalysisViewModel_0.PileCapDesignCombos, hTAnalysisViewModel_0.PileCapSlsCombos),
				("Bản móng băng (STRIP_FOOTING)", "STRIP_FOOTING", hTAnalysisViewModel_0.StripSlabDesignCombos, hTAnalysisViewModel_0.StripSlabSlsCombos),
				("Dầm móng (FOUNDATION_BEAM)", "FOUNDATION_BEAM", hTAnalysisViewModel_0.FoundationBeamDesignCombos, hTAnalysisViewModel_0.FoundationBeamSlsCombos)
			};
			bool flag = false;
			for (int i = 0; i < array.Length; i++)
			{
				if ((array[i].Item3 != null && array[i].Item3.Count > 0) || (array[i].Item4 != null && array[i].Item4.Count > 0))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return "- Tổ hợp thiết kế ULS/SLS: Chưa nạp danh sách tổ hợp thiết kế.\n";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("- Tổ hợp thiết kế đang chọn theo cấu kiện (Design Combos):\n");
			string value4;
			string text;
			StringBuilder stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler;
			string item;
			List<string> list;
			ObservableCollection<LoadComboItem> item3;
			string value;
			string value2;
			string value3;
			for (int j = 0; j < array.Length; value4 = text, stringBuilder2 = stringBuilder, handler = new StringBuilder.AppendInterpolatedStringHandler(43, 7, stringBuilder2), handler.AppendLiteral("  + "), handler.AppendFormatted(item), handler.AppendLiteral(": ULS["), handler.AppendFormatted(list.Count), handler.AppendLiteral("/"), handler.AppendFormatted(item3?.Count ?? 0), handler.AppendLiteral("]="), handler.AppendFormatted(value), handler.AppendFormatted(value4), handler.AppendLiteral(" | SLS_NgắnHạn="), handler.AppendFormatted(value2), handler.AppendLiteral(" | SLS_DàiHạn="), handler.AppendFormatted(value3), handler.AppendLiteral("\n"), stringBuilder2.Append(ref handler), j++)
			{
				item = array[j].Item1;
				string item2 = array[j].Item2;
				item3 = array[j].Item3;
				ObservableCollection<LoadComboItem> item4 = array[j].Item4;
				list = new List<string>();
				bool flag2 = false;
				if (item3 != null)
				{
					foreach (LoadComboItem item5 in item3)
					{
						if (item5 != null && item5.IsSelected && !string.IsNullOrWhiteSpace(item5.Name))
						{
							list.Add(item5.Name.Trim());
							if (YhDNqdawkxU(item5.Name))
							{
								flag2 = true;
							}
						}
					}
				}
				List<string> list2 = new List<string>();
				List<string> list3 = new List<string>();
				if (item4 != null)
				{
					foreach (LoadComboItem item6 in item4)
					{
						if (item6 != null && item6.IsSelected && !string.IsNullOrWhiteSpace(item6.Name))
						{
							if (!string.Equals(string.IsNullOrWhiteSpace(item6.SlsRole) ? YiVNqpT8lkb(item6.Name) : item6.SlsRole, "LONG_TERM", StringComparison.OrdinalIgnoreCase))
							{
								list2.Add(item6.Name.Trim());
							}
							else
							{
								list3.Add(item6.Name.Trim());
							}
						}
					}
				}
				value = MuqNgiGNNWn(list, 5);
				value2 = MuqNgiGNNWn(list2, 4);
				value3 = MuqNgiGNNWn(list3, 4);
				if (flag2)
				{
					switch (item2)
					{
					case "COLUMN_WALL":
					case "SINGLE_FOOTING":
					case "PILE_CAP":
					case "STRIP_FOOTING":
					case "FOUNDATION_BEAM":
						goto IL_0387;
					}
				}
				text = string.Empty;
				continue;
				IL_0387:
				text = " [CẢNH BÁO: đang tick BAO_ULS]";
			}
			return stringBuilder.ToString();
		}
		return string.Empty;
	}

	public static string dCmNgHSfeHN(string? targetElement)
	{
		if (!string.IsNullOrWhiteSpace(targetElement))
		{
			string text = targetElement.Trim().ToUpperInvariant().Replace("-", "_")
				.Replace(" ", "_");
			switch (text)
			{
			case "COLUMN_WALL":
			case "COLUMN":
			case "COLUMNS":
			case "WALL":
			case "PIER":
			case "COT":
			case "VACH":
				return "COLUMN_WALL";
			case "SINGLE_FOOTING":
			case "FOUNDATION":
			case "ISOLATED_FOOTING":
			case "MONG_DON":
			case "FOOTING":
				return "SINGLE_FOOTING";
			case "PILE_CAP":
			case "PILECAP":
			case "PILE":
			case "DAI_COC":
			case "MONG_COC":
				return "PILE_CAP";
			case "BEAM":
			case "BEAMS":
			case "DAM":
			case "FRAME_BEAM":
				return "BEAM";
			case "SLAB":
			case "SLABS":
			case "SAN":
			case "FLOOR":
				return "SLAB";
			case "STRIP_FOOTING":
			case "STRIP_SLAB":
			case "STRIP":
			case "BAN_MONG_BANG":
			case "MONG_BANG":
				return "STRIP_FOOTING";
			case "FOUNDATION_BEAM":
			case "DAM_MONG":
			case "TIE_BEAM":
			case "FBEAM":
				return "FOUNDATION_BEAM";
			default:
				return text;
			}
		}
		return "BEAM";
	}

	private static Dictionary<string, HtRevitLoadCombination> C71NgU59ZSh(IList<HtRevitLoadCombination>? allCombos)
	{
		Dictionary<string, HtRevitLoadCombination> dictionary = new Dictionary<string, HtRevitLoadCombination>(StringComparer.OrdinalIgnoreCase);
		if (allCombos != null)
		{
			for (int i = 0; i < allCombos.Count; i++)
			{
				HtRevitLoadCombination htRevitLoadCombination = allCombos[i];
				if (htRevitLoadCombination != null && !string.IsNullOrWhiteSpace(htRevitLoadCombination.Name) && !dictionary.ContainsKey(htRevitLoadCombination.Name))
				{
					dictionary[htRevitLoadCombination.Name] = htRevitLoadCombination;
				}
			}
			return dictionary;
		}
		return dictionary;
	}

	private static bool iCVNgLe0p3y(object? object_1, HtRevitLoadCombination? htRevitLoadCombination_0)
	{
		if (htRevitLoadCombination_0 != null && !string.IsNullOrWhiteSpace(htRevitLoadCombination_0.State))
		{
			if (htRevitLoadCombination_0.State.Trim().Equals("SLS", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (htRevitLoadCombination_0.State.Trim().Equals("ULS", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
		}
		string text = ((string)(object_1 ?? string.Empty)).Trim().ToUpperInvariant();
		if (text.StartsWith("SCOMBO", StringComparison.Ordinal) || text.StartsWith("TTTX_", StringComparison.Ordinal))
		{
			return true;
		}
		return text == "BAO_SLS";
	}

	private static int u6MNgClGYCL(IList<LoadComboItem> ilist_0, Dictionary<string, HtRevitLoadCombination> dictionary_0)
	{
		for (int i = 0; i < ilist_0.Count; i++)
		{
			LoadComboItem loadComboItem = ilist_0[i];
			if (loadComboItem != null)
			{
				dictionary_0.TryGetValue(loadComboItem.Name ?? string.Empty, out HtRevitLoadCombination value);
				if (!YhDNqdawkxU(loadComboItem.Name, value) && (loadComboItem.Name ?? string.Empty).Trim().ToUpperInvariant().StartsWith("SCOMBO", StringComparison.Ordinal) && YiVNqpT8lkb(loadComboItem.Name, value) == "SHORT_TERM")
				{
					return i;
				}
			}
		}
		return -1;
	}

	private static string MuqNgiGNNWn(List<string> list_0, int int_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return "(chưa chọn)";
		}
		if (list_0.Count > int_0)
		{
			IEnumerable<string> values = list_0.Take(int_0);
			return $"{string.Join(", ", values)} (+{list_0.Count - int_0})";
		}
		return string.Join(", ", list_0);
	}

	static LoadCombinationHelper()
	{
		YS6NgeecJgu = new string[10] { "TTDH", "LONG_TERM", "LONGTERM", "DAI_HAN", "DAI HAN", "DAIHAN", "QUASI", "TU_BIEN", "CREEP", "THDH" };
		IDZNglXs3Vv = new string[9] { "TTTT", "SHORT_TERM", "SHORTTERM", "NGAN_HAN", "NGAN HAN", "NGANHAN", "TOAN_PHAN", "TOAN PHAN", "SCOMBO" };
		EEMNgMbe1XU = new string[13]
		{
			"WIND", "GIO", "WX", "WY", "W+", "W-", "W_", "SEIS", "EQ", "DONG_DAT",
			"DONGDAT", "DD", "SPEC"
		};
		t6INg9hF3rP = new string[6] { "LIVE", "HOAT", "LL", "HT", "ROOF_LIVE", "SAN_HT" };
	}

	internal static bool CjIlRh6dN3xbdO2h8HUp()
	{
		return m7LRaP6djMuDePsNrb5l == null;
	}
}
