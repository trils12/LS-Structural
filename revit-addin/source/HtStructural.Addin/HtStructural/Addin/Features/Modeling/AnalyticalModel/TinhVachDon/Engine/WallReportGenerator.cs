using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public static class WallReportGenerator
{
	private const double kN = 1000.0;

	private const double kNm = 1000000.0;

	internal static object cpB4gi6ae1m2WSZcBygn;

	public static List<ReportBlock> ccTN9ALQkm9(string string_0, List<WallStoryReportSummary> list_0)
	{
		List<ReportBlock> list = new List<ReportBlock>
		{
			new ReportBlock("h1", "THUYẾT MINH CỐT THÉP VÁCH " + string_0),
			new ReportBlock("ref", $"Lập ngày {DateTime.Now:dd/MM/yyyy HH:mm} · {list_0.Count} tầng · các tổ hợp được chọn"),
			new ReportBlock("h2", "1. Tổng hợp các tầng"),
			new ReportBlock("p", "D/C là hệ số sử dụng; D/C lớn nhất là bất lợi nhất. Điều kiện đạt: D/C ≤ 1, đồng thời đạt kiểm tra cấu tạo và ổn định đã xét."),
			new ReportBlock("table", new ReportTable
			{
				Head = new List<string> { "Tầng", "Tiết diện", "Cốt thép", "Combo N–M", "D/C N–M", "Combo cắt / phương", "D/C cắt", "Kết luận" },
				Align = "llllrlrc",
				Rows = list_0.Select((WallStoryReportSummary r) =>
				{
					List<string> list3 = new List<string>
					{
						r.Story,
						r.Dimensions,
						r.Rebar,
						(r.Blocks != null) ? r.Combo : "—",
						(r.Blocks != null) ? r.DC.ToString("F3") : "—",
						r.ShearCombo ?? "—"
					};
					double? shearDC = r.ShearDC;
					object obj;
					if (shearDC.HasValue)
					{
						obj = shearDC.GetValueOrDefault().ToString("F3");
						if (obj != null)
						{
							goto IL_0091;
						}
					}
					else
					{
						obj = null;
					}
					obj = "—";
					goto IL_0091;
					IL_0091:
					list3.Add((string)obj);
					List<string> list4 = list3;
					string item = ((r.Status == "OK") ? "Đạt" : ((!(r.Status == "NG")) ? r.Status : "Không đạt"));
					list4.Add(item);
					return list3;
				}).ToList()
			})
		};
		WallStoryReportSummary wallStoryReportSummary2 = list_0.FirstOrDefault((WallStoryReportSummary r) => r.Blocks != null);
		if (wallStoryReportSummary2 != null)
		{
			list.Add(new ReportBlock("h2", "2. Cơ sở tính và vật liệu"));
			foreach (ReportBlock item2 in wallStoryReportSummary2.Blocks.SkipWhile((ReportBlock b) => b.Kind != "h2").TakeWhile((ReportBlock b) => b.ContentStr != "4. Số liệu tiết diện và kết quả kiểm tra"))
			{
				if (!(item2.Kind == "h2"))
				{
					if (!(item2.Kind == "h3"))
					{
						list.Add(item2);
					}
					else
					{
						list.Add(new ReportBlock("h3", item2.ContentStr.Replace("2.1. ", "").Replace("2.2. ", "")));
					}
				}
			}
			list.Add(new ReportBlock("ref", $"Vật liệu chung: {wallStoryReportSummary2.Concrete} / {wallStoryReportSummary2.Steel}; khác biệt được ghi tại từng tầng."));
		}
		list.Add(new ReportBlock("h2", "3. Kiểm tra từng tầng"));
		int num = 0;
		foreach (WallStoryReportSummary item3 in list_0)
		{
			list.Add(new ReportBlock("h3", $"3.{++num}. Tầng {item3.Story}"));
			if (item3.Blocks != null)
			{
				if (wallStoryReportSummary2 != null && (item3.Concrete != wallStoryReportSummary2.Concrete || item3.Steel != wallStoryReportSummary2.Steel))
				{
					list.Add(new ReportBlock("p", $"**Vật liệu riêng: {item3.Concrete} / {item3.Steel}**"));
					list.AddRange(from b in item3.Blocks.SkipWhile((ReportBlock b) => b.ContentStr != "2. Đặc trưng vật liệu").Skip(1).TakeWhile((ReportBlock b) => b.Kind != "h2")
						select (!(b.Kind == "h3")) ? b : new ReportBlock("p", b.ContentStr.Replace("2.1. ", "").Replace("2.2. ", "")));
				}
				foreach (ReportBlock item4 in item3.Blocks.SkipWhile((ReportBlock b) => b.ContentStr != "4. Số liệu tiết diện và kết quả kiểm tra").Skip(1))
				{
					if (!(item4.Kind == "h3"))
					{
						if (!(item4.ContentStr == "5. Kết luận"))
						{
							list.Add(item4);
						}
						else
						{
							list.Add(new ReportBlock("p", "**Kết luận tầng " + item3.Story + "**"));
						}
					}
				}
			}
			else
			{
				list.Add(new ReportBlock("note", item3.Status + " — chưa đủ dữ liệu kết luận tầng này."));
			}
		}
		list.Add(new ReportBlock("h2", "4. Kết luận toàn vách"));
		int num2 = Enumerable.Count(list_0, (WallStoryReportSummary r) =>
		{
			if (r.Blocks == null)
			{
				return true;
			}
			return r.Status != "OK" && r.Status != "NG";
		});
		int num3 = Enumerable.Count(list_0, (WallStoryReportSummary r) => r.Status == "NG");
		list.Add(new ReportBlock("p", $"{Enumerable.Count(list_0, (WallStoryReportSummary r) => r.Status == "OK")} tầng đạt; {num3} tầng không đạt; {num2} tầng chưa đủ dữ liệu hoặc lỗi."));
		List<ReportBlock> list2 = list;
		string string_1;
		if (num3 > 0)
		{
			string_1 = "**VÁCH KHÔNG ĐẠT — cần xử lý các tầng không đạt.**";
		}
		else
		{
			string_1 = ((num2 <= 0 && list_0.Count != 0) ? "**VÁCH ĐẠT các nội dung đã kiểm tra.**" : "**CHƯA ĐỦ DỮ LIỆU KẾT LUẬN TOÀN VÁCH.**");
		}
		list2.Add(new ReportBlock("p", string_1));
		return list;
	}

	public static List<ReportBlock> Va7N9F21lwi(ConcreteMaterial concreteMaterial_0, WallSteelMaterial wallSteelMaterial_0, Dictionary<string, InteractionAnalysisContext> dictionary_0, List<WallComboCheckResult> list_0, Dictionary<string, string> dictionary_1 = null, Dictionary<string, string> dictionary_2 = null, Dictionary<string, List<DetailingCheckItem>> dictionary_3 = null, Dictionary<(string, string), (double, double, SlendernessResult, SlendernessResult)> dictionary_4 = null, double double_0 = 1.0, bool bool_0 = true, string string_0 = "THUYẾT MINH TÍNH TOÁN CỐT THÉP VÁCH", string string_1 = "", Dictionary<string, List<string>> dictionary_5 = null, Dictionary<string, List<WallShearCheckRow>> dictionary_6 = null, bool bool_1 = true)
	{
		dictionary_1 = dictionary_1 ?? new Dictionary<string, string>();
		dictionary_2 = dictionary_2 ?? new Dictionary<string, string>();
		dictionary_3 = dictionary_3 ?? new Dictionary<string, List<DetailingCheckItem>>();
		dictionary_4 = dictionary_4 ?? new Dictionary<(string, string), (double, double, SlendernessResult, SlendernessResult)>();
		dictionary_5 = dictionary_5 ?? new Dictionary<string, List<string>>();
		dictionary_6 = dictionary_6 ?? new Dictionary<string, List<WallShearCheckRow>>();
		List<ReportBlock> B = new List<ReportBlock>();
		Action<string, string> action = (string k, string v) =>
		{
			B.Add(new ReportBlock(k, v));
		};
		Action<string, ReportTable> action2 = (string k, ReportTable v) =>
		{
			B.Add(new ReportBlock(k, v));
		};
		action("h1", string_0);
		if (!string.IsNullOrEmpty(string_1))
		{
			action("p", "**Công trình:** " + string_1);
		}
		action("ref", $"Lập ngày {DateTime.Now:dd/MM/yyyy HH:mm}");
		action("h2", "1. Cơ sở tính toán");
		action("p", "Tính toán theo **TCVN 5574:2018** — Kết cấu bê tông và bê tông cốt thép, sử dụng **mô hình biến dạng phi tuyến** (mục 8.1.2), tham chiếu “Hướng dẫn tính toán cốt thép kết cấu lõi – vách BTCT theo TCVN 5574:2018”.");
		action("ref", "Quy ước: lực nén âm, lực kéo dương. Đơn vị trình bày: kN, kN·m, mm và MPa.");
		action("p", (!(concreteMaterial_0.Diagram == "trilinear")) ? "Bê tông: biểu đồ hai đoạn." : "Bê tông: biểu đồ ba đoạn theo mô hình v12; bỏ qua bê tông kéo. Cốt thép dùng Rs khi kéo, Rsc khi nén.");
		action("h2", "2. Đặc trưng vật liệu");
		action("h3", "2.1. Bê tông cấp " + concreteMaterial_0.Grade);
		action2("table", new ReportTable
		{
			Head = new List<string> { "Đại lượng", "Ký hiệu", "Giá trị", "Đơn vị" },
			Align = "llrl",
			Rows = new List<List<string>>
			{
				new List<string>
				{
					"Cường độ chịu nén tính toán",
					"Rb",
					$"{concreteMaterial_0.Rb:G}",
					"MPa"
				},
				new List<string>
				{
					"Cường độ chịu kéo tính toán",
					"Rbt",
					$"{concreteMaterial_0.Rbt:G}",
					"MPa"
				},
				new List<string>
				{
					"Mô đun đàn hồi ban đầu",
					"Eb",
					$"{concreteMaterial_0.Eb:N0}",
					"MPa"
				},
				new List<string>
				{
					"Biến dạng khi nén dọc trục",
					"εb0",
					$"{concreteMaterial_0.Eps_b0:G}",
					"–"
				},
				new List<string>
				{
					"Biến dạng nén giới hạn",
					"εb2",
					$"{concreteMaterial_0.Eps_b2:G}",
					"–"
				},
				new List<string>
				{
					"Biến dạng biểu đồ 2 đoạn thẳng",
					"εb1,red",
					$"{concreteMaterial_0.Eps_b1red:G}",
					"–"
				},
				new List<string>
				{
					"Mô đun biến dạng quy đổi",
					"Eb,red",
					$"{concreteMaterial_0.Eb_red:N0}",
					"MPa"
				}
			}
		});
		if (!bool_0)
		{
			action("note", "Tuỳ chọn giảm εb,u theo (3-7) đang TẮT — khả năng vùng nén lớn sẽ thiên về không an toàn.");
		}
		action("h3", "2.2. Cốt thép " + wallSteelMaterial_0.Grade);
		action2("table", new ReportTable
		{
			Head = new List<string> { "Đại lượng", "Ký hiệu", "Giá trị", "Đơn vị" },
			Align = "llrl",
			Rows = new List<List<string>>
			{
				new List<string>
				{
					"Cường độ chịu kéo tính toán",
					"Rs",
					$"{wallSteelMaterial_0.Rs:G}",
					"MPa"
				},
				new List<string>
				{
					"Cường độ chịu nén tính toán",
					"Rsc",
					$"{wallSteelMaterial_0.Rsc:G}",
					"MPa"
				},
				new List<string>
				{
					"Cường độ tính toán cốt ngang",
					"Rsw",
					$"{wallSteelMaterial_0.Rsw:G}",
					"MPa"
				},
				new List<string>
				{
					"Mô đun đàn hồi",
					"Es",
					$"{wallSteelMaterial_0.Es:N0}",
					"MPa"
				},
				new List<string>
				{
					"Biến dạng khi đạt Rs",
					"εs0",
					$"{wallSteelMaterial_0.Eps_s0:F5}",
					"–"
				},
				new List<string>
				{
					"Biến dạng kéo giới hạn",
					"εs,u",
					$"{wallSteelMaterial_0.Eps_su:G}",
					"–"
				}
			}
		});
		action("h2", "3. Điều kiện kiểm tra");
		action("p", "Kiểm tra đồng thời N–Mx–My: **D/C ≤ 1**. Nội lực tính đã xét lệch tâm tối thiểu khi chịu nén và hệ số uốn dọc khi được chọn. Cắt và cấu tạo được kiểm tra riêng bên dưới.");
		action("formula", "UR tại NEd = √(MxEd² + MyEd²) / MRd; MRd là giao tia mô men với lát cắt N = NEd.\nNewton: ε = ε₀ + κx·y + κy·x; ΣF = NEd, ΣF·y = MxEd, ΣF·x = MyEd.\nURεb = εb,max/εb,u ≤ 1; URεs = |εs|max/εs,u ≤ 1. Chưa hội tụ không được kết luận đạt.");
		action("h2", "4. Số liệu tiết diện và kết quả kiểm tra");
		double num = 0.0;
		int num2 = 1;
		foreach (KeyValuePair<string, InteractionAnalysisContext> item in dictionary_0)
		{
			string OPiB4Yj38jF = item.Key;
			InteractionAnalysisContext value = item.Value;
			DiscretizedSection section = value.Section;
			InteractionSurface surface = value.Surface;
			List<WallComboCheckResult> list = list_0.Where((WallComboCheckResult r) => r.StoryName == OPiB4Yj38jF).ToList();
			if (list.Count == 0)
			{
				continue;
			}
			action("h3", $"4.{num2}. Tầng {OPiB4Yj38jF}");
			action2("table", new ReportTable
			{
				Head = new List<string> { "Đại lượng", "Giá trị" },
				Align = "lr",
				Rows = new List<List<string>>
				{
					new List<string>
					{
						"Kích thước tiết diện",
						(!dictionary_1.ContainsKey(OPiB4Yj38jF)) ? "—" : dictionary_1[OPiB4Yj38jF]
					},
					new List<string>
					{
						"Bố trí cốt thép",
						(!dictionary_2.ContainsKey(OPiB4Yj38jF)) ? "—" : dictionary_2[OPiB4Yj38jF]
					},
					new List<string>
					{
						"Diện tích bê tông Ag",
						$"{section.Ag:N0} mm²"
					},
					new List<string>
					{
						"Diện tích cốt thép As",
						$"{section.As:N0} mm²"
					},
					new List<string>
					{
						"Hàm lượng ρ = As/Ag",
						$"{section.Rho * 100.0:F2} %"
					},
					new List<string>
					{
						"Số thanh cốt thép dọc",
						$"{section.Sa.Length}"
					},
					new List<string>
					{
						"Khả năng nén đúng tâm N₀",
						$"{surface.N0Comp / 1000.0:N0} kN"
					},
					new List<string>
					{
						"Khả năng kéo đúng tâm",
						$"{surface.N0Tens / 1000.0:N0} kN"
					}
				}
			});
			WallComboCheckResult GabB4d4i2gB = list.OrderByDescending((WallComboCheckResult r) => r.DCR.DCR).First();
			num = Math.Max(num, GabB4d4i2gB.DCR.DCR);
			List<(string, (double, double, SlendernessResult, SlendernessResult))> list2 = list.Select((WallComboCheckResult r) => new
			{
				ComboName = r.ComboName,
				Key = (OPiB4Yj38jF, r.ComboName)
			}).Where(x => dictionary_4.ContainsKey(x.Key)).Select(x => (x.ComboName, dictionary_4[x.Key]))
				.ToList();
			action("p", $"**Tổ hợp N–Mx–My nguy hiểm nhất: {GabB4d4i2gB.ComboName}** — D/C = {GabB4d4i2gB.DCR.DCR:F3} " + ((!GabB4d4i2gB.DCR.Passed) ? "> 1 → KHÔNG ĐẢM BẢO" : "≤ 1 → ĐẢM BẢO"));
			action("formula", p8MN9zTFlDR(section, surface, concreteMaterial_0, wallSteelMaterial_0, GabB4d4i2gB.Demand, GabB4d4i2gB.DCR, bool_1, bool_0));
			WallDemandEvaluation evaluation = GabB4d4i2gB.Evaluation;
			if (evaluation != null)
			{
				action("p", $"Bậc hai: {evaluation.SecondOrderMode}; L = {evaluation.MemberLength:N0} mm; L₀x = {evaluation.EffectiveLengthX:N0} mm; L₀y = {evaluation.EffectiveLengthY:N0} mm. ea,x = {evaluation.EaX:F2} mm; ea,y = {evaluation.EaY:F2} mm. λx = {evaluation.X.Lam:F2}; λy = {evaluation.Y.Lam:F2}.");
			}
			if (!string.IsNullOrEmpty(GabB4d4i2gB.SourceConvention))
			{
				action("ref", GabB4d4i2gB.SourceConvention);
			}
			action2("table", new ReportTable
			{
				Head = new List<string> { "Tổ hợp", "εb,max", "εb,u", "UR εb", "|εs|max", "εs,u", "UR εs", "Residual", "Cân bằng biến dạng" },
				Align = "lrrrrrrrl",
				Rows = list.Select((WallComboCheckResult r) =>
				{
					StrainEquilibriumResult strain = r.DCR.Strain;
					List<string> list3 = new List<string> { r.ComboName };
					object obj;
					if (strain != null)
					{
						obj = strain.ConcreteMax.ToString("E3");
						if (obj != null)
						{
							goto IL_003e;
						}
					}
					else
					{
						obj = null;
					}
					obj = "—";
					goto IL_003e;
					IL_019f:
					object obj2;
					list3.Add((string)obj2);
					return list3;
					IL_00b0:
					object obj3;
					list3.Add((string)obj3);
					object obj4;
					if (strain != null)
					{
						obj4 = strain.SteelLimit.ToString("E3");
						if (obj4 != null)
						{
							goto IL_00d6;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = "—";
					goto IL_00d6;
					IL_00fc:
					object obj5;
					list3.Add((string)obj5);
					object obj6;
					if (strain != null)
					{
						obj6 = strain.Residual.ToString("E2");
						if (obj6 != null)
						{
							goto IL_0122;
						}
					}
					else
					{
						obj6 = null;
					}
					obj6 = "—";
					goto IL_0122;
					IL_003e:
					list3.Add((string)obj);
					object obj7;
					if (strain != null)
					{
						obj7 = strain.ConcreteLimit.ToString("E3");
						if (obj7 != null)
						{
							goto IL_0064;
						}
					}
					else
					{
						obj7 = null;
					}
					obj7 = "—";
					goto IL_0064;
					IL_0122:
					list3.Add((string)obj6);
					if (strain != null)
					{
						obj2 = strain.Note;
						if (obj2 != null)
						{
							goto IL_019f;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "Chưa kiểm tra";
					goto IL_019f;
					IL_00d6:
					list3.Add((string)obj4);
					if (strain != null)
					{
						obj5 = strain.SteelUR.ToString("F3");
						if (obj5 != null)
						{
							goto IL_00fc;
						}
					}
					else
					{
						obj5 = null;
					}
					obj5 = "—";
					goto IL_00fc;
					IL_008a:
					object obj8;
					list3.Add((string)obj8);
					if (strain != null)
					{
						obj3 = strain.SteelMax.ToString("E3");
						if (obj3 != null)
						{
							goto IL_00b0;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = "—";
					goto IL_00b0;
					IL_0064:
					list3.Add((string)obj7);
					if (strain != null)
					{
						obj8 = strain.ConcreteUR.ToString("F3");
						if (obj8 != null)
						{
							goto IL_008a;
						}
					}
					else
					{
						obj8 = null;
					}
					obj8 = "—";
					goto IL_008a;
				}).ToList()
			});
			if (dictionary_5.ContainsKey(OPiB4Yj38jF))
			{
				foreach (string item2 in dictionary_5[OPiB4Yj38jF])
				{
					B.Add(new ReportBlock("fig", "", item2));
				}
			}
			if (list2.Count > 0)
			{
				B.AddRange(Xn1N9diPG6J(OPiB4Yj38jF, list, dictionary_4));
			}
			if (dictionary_3.ContainsKey(OPiB4Yj38jF))
			{
				B.AddRange(dBfN9teKpLC(dictionary_3[OPiB4Yj38jF]));
			}
			if (dictionary_6.ContainsKey(OPiB4Yj38jF) && dictionary_6[OPiB4Yj38jF].Count > 0)
			{
				B.AddRange(SXdN9pRv9Ca(dictionary_6[OPiB4Yj38jF]));
			}
			action("p", "**Toàn bộ tổ hợp của tầng** — ★: tổ hợp N–M bất lợi nhất; nội lực N, Mx, My thuộc cùng tổ hợp.");
			List<List<string>> rows = (from r in list
				orderby r.DCR.DCR descending
				select new List<string>
				{
					r.ComboName + ((r != GabB4d4i2gB) ? "" : " ★"),
					$"{r.Demand[0] / 1000.0:N1}",
					$"{r.Demand[1] / 1000000.0:N1}",
					$"{r.Demand[2] / 1000000.0:N1}",
					$"{r.DCR.Capacity[0] / 1000.0:N1}",
					$"{r.DCR.Capacity[1] / 1000000.0:N1}",
					$"{r.DCR.Capacity[2] / 1000000.0:N1}",
					$"{r.DCR.DCR:F3}",
					(dictionary_6.ContainsKey(OPiB4Yj38jF) && dictionary_6[OPiB4Yj38jF].Any((WallShearCheckRow q) => q.ComboName == r.ComboName)) ? dictionary_6[OPiB4Yj38jF].Where((WallShearCheckRow q) => q.ComboName == r.ComboName).Max((WallShearCheckRow q) => q.Check.DCR).ToString("F3") : "—",
					(r.DCR.Reviewed && (!dictionary_6.ContainsKey(OPiB4Yj38jF) || !dictionary_6[OPiB4Yj38jF].Any((WallShearCheckRow q) => q.ComboName == r.ComboName && q.Check.Review))) ? ((r.DCR.SectionPassed && (!dictionary_6.ContainsKey(OPiB4Yj38jF) || dictionary_6[OPiB4Yj38jF].Where((WallShearCheckRow q) => q.ComboName == r.ComboName).All((WallShearCheckRow q) => q.Check.Passed))) ? "Đạt" : "Không đạt") : "Cần kiểm tra"
				}).ToList();
			action2("table", new ReportTable
			{
				Head = new List<string> { "Tổ hợp", "N (kN)", "Mx (kN·m)", "My (kN·m)", "Nu (kN)", "Mxu (kN·m)", "Myu (kN·m)", "D/C N–M", "D/C cắt", "KQ N–M/cắt" },
				Align = "lrrrrrrrrc",
				Rows = rows
			});
			num2++;
		}
		action("h2", "5. Kết luận");
		bool flag = list_0 != null && list_0.Count > 0;
		bool flag2 = dictionary_3.Values.SelectMany((List<DetailingCheckItem> x) => x).All((DetailingCheckItem f) => f.Ok);
		bool flag4;
		bool flag3 = !(flag4 = dictionary_6.Values.SelectMany((List<WallShearCheckRow> x) => x).Any()) || dictionary_6.Values.SelectMany((List<WallShearCheckRow> x) => x).All((WallShearCheckRow x) => x.Check != null && x.Check.Passed);
		bool flag6;
		bool flag5 = !(flag6 = dictionary_4.Count > 0) || dictionary_4.Values.All(((double, double, SlendernessResult, SlendernessResult) x) => pOON9YGTqxL(x.Item3) && pOON9YGTqxL(x.Item4));
		double value2 = ((!flag4) ? double.NaN : dictionary_6.Values.SelectMany((List<WallShearCheckRow> x) => x).Max((WallShearCheckRow x) => x.Check?.DCR ?? double.PositiveInfinity));
		WallShearCheckRow wallShearCheckRow = ((!flag4) ? null : (from x in dictionary_6.Values.SelectMany((List<WallShearCheckRow> x) => x)
			orderby x.Check?.DCR ?? double.PositiveInfinity descending
			select x).FirstOrDefault());
		bool flag7 = flag && list_0.All((WallComboCheckResult r) => r.DCR.Strain != null && r.DCR.Strain.Passed);
		bool flag8 = (flag && list_0.Any((WallComboCheckResult r) => !r.DCR.Reviewed)) || dictionary_6.Values.SelectMany((List<WallShearCheckRow> x) => x).Any((WallShearCheckRow x) => x.Check.Review);
		bool flag9 = (flag && num <= 1.0) & flag2 & flag3 & flag5 & flag7;
		action("p", "**Cân bằng và biến dạng:** " + ((!flag7) ? "Chưa đạt / cần kiểm tra — xem từng tổ hợp" : "Đạt") + ".");
		action("p", (!flag) ? "**N–Mx–My: CHƯA KIỂM TRA** — không có tổ hợp nội lực được chọn." : $"**N–Mx–My:** max D/C = {num:F3} → {((num > 1.0) ? "Không đạt" : "Đạt")}.");
		action("p", (!flag4) ? "**Chịu cắt: CHƯA KIỂM TRA.**" : $"**Chịu cắt:** max D/C = {value2:F3} tại {wallShearCheckRow?.ComboName}, {wallShearCheckRow?.Direction} → {((!flag3) ? "Không đạt" : "Đạt")} (bao gồm kiểm tra cường độ và cốt ngang tối thiểu).");
		action("p", $"**Cấu tạo cốt dọc:** {((!flag2) ? "Không đạt" : "Đạt")}. **Ổn định/uốn dọc:** {((!flag6) ? "Chưa xét" : ((!flag5) ? "Không đạt" : "Đạt"))}.");
		Action<string, string> action3 = action;
		string arg;
		if (flag)
		{
			if (flag8 && !(num > 1.0))
			{
				arg = "**KẾT LUẬN TỔNG THỂ: CẦN KIỂM TRA — còn nội dung chưa xác minh.**";
			}
			else
			{
				arg = ((!flag9) ? "**KẾT LUẬN TỔNG THỂ: KHÔNG ĐẢM BẢO.**" : "**KẾT LUẬN TỔNG THỂ: ĐẢM BẢO các nội dung đã kiểm tra.**");
			}
		}
		else
		{
			arg = "**KẾT LUẬN TỔNG THỂ: CHƯA ĐỦ DỮ LIỆU KIỂM TRA.**";
		}
		action3("p", arg);
		action("ref", "Phạm vi kết luận gồm N–Mx–My, lệch tâm tối thiểu và uốn dọc khi được bật, chịu cắt và các điều kiện cấu tạo thể hiện trong thuyết minh.");
		return B;
	}

	private static bool pOON9YGTqxL(SlendernessResult flpTl7Ne7GQ6BPhroH64_0)
	{
		if (flpTl7Ne7GQ6BPhroH64_0 != null)
		{
			if (!double.IsInfinity(flpTl7Ne7GQ6BPhroH64_0.Ncr))
			{
				if (double.IsInfinity(flpTl7Ne7GQ6BPhroH64_0.Eta))
				{
					return false;
				}
				return flpTl7Ne7GQ6BPhroH64_0.Eta >= 1.0;
			}
			return true;
		}
		return false;
	}

	private static List<ReportBlock> Xn1N9diPG6J(object object_1, List<WallComboCheckResult> list_0, Dictionary<(string, string), (double, double, SlendernessResult, SlendernessResult)> dictionary_0)
	{
		List<ReportBlock> list = new List<ReportBlock>();
		list.Add(new ReportBlock("p", "**Kiểm tra lệch tâm tối thiểu và uốn dọc** — chiều dài: mm; mô men: kN·m; Ncr: kN."));
		list.Add(new ReportBlock("formula", "   l0 = ψ·H ;  i = √(I/Ag) ;  Ncr = π²·D/l0² ;  η = 1/(1 − |N|/Ncr)\n   ea = max(l0/600; h/30; 10 mm) ; |M0| ≥ |N|·ea\n   Mtk = η·M0 ; chỉ khuếch đại khi l0/i > 14; nếu |N| ≥ Ncr: cấu kiện mất ổn định."));
		List<List<string>> list2 = new List<List<string>>();
		List<List<string>> list3 = new List<List<string>>();
		foreach (WallComboCheckResult item3 in list_0)
		{
			if (dictionary_0.TryGetValue(((string)object_1, item3.ComboName), out var value))
			{
				SlendernessResult item = value.Item3;
				SlendernessResult item2 = value.Item4;
				double[] array = item3.RawDemand ?? item3.Demand;
				double[] array2 = item3.BeforeAmplification ?? array;
				list2.Add(new List<string>
				{
					item3.ComboName,
					$"{item.H:N0}",
					$"{item.RadI * item.Lam:N0}",
					$"{item.RadI:N0}",
					$"{item.Lam:F1}",
					$"{item3.EaX:N1}",
					$"{array[1] / 1000000.0:N1}",
					$"{array2[1] / 1000000.0:N1}",
					$"{item.Ncr / 1000.0:N0}",
					$"{item.Eta:F3}",
					$"{item3.Demand[1] / 1000000.0:N1}",
					(!pOON9YGTqxL(item)) ? "Không đạt" : "Đạt"
				});
				list3.Add(new List<string>
				{
					item3.ComboName,
					$"{item2.H:N0}",
					$"{item2.RadI * item2.Lam:N0}",
					$"{item2.RadI:N0}",
					$"{item2.Lam:F1}",
					$"{item3.EaY:N1}",
					$"{array[2] / 1000000.0:N1}",
					$"{array2[2] / 1000000.0:N1}",
					$"{item2.Ncr / 1000.0:N0}",
					$"{item2.Eta:F3}",
					$"{item3.Demand[2] / 1000000.0:N1}",
					(!pOON9YGTqxL(item2)) ? "Không đạt" : "Đạt"
				});
			}
		}
		list.Add(new ReportBlock("p", "**Phương Mx:**"));
		list.Add(new ReportBlock("table", new ReportTable
		{
			Head = new List<string>
			{
				"Tổ hợp", "h", "l0", "i", "l0/i", "ea", "M đầu vào", "M0", "Ncr", "η",
				"Mtk", "KQ"
			},
			Align = "lrrrrrrrrrrc",
			Rows = list2
		}));
		list.Add(new ReportBlock("p", "**Phương My:**"));
		list.Add(new ReportBlock("table", new ReportTable
		{
			Head = new List<string>
			{
				"Tổ hợp", "h", "l0", "i", "l0/i", "ea", "M đầu vào", "M0", "Ncr", "η",
				"Mtk", "KQ"
			},
			Align = "lrrrrrrrrrrc",
			Rows = list3
		}));
		return list;
	}

	private static List<ReportBlock> SXdN9pRv9Ca(List<WallShearCheckRow> list_0)
	{
		List<ReportBlock> list = new List<ReportBlock>();
		list.Add(new ReportBlock("p", "**Tính cốt thép ngang chịu cắt** theo TCVN 5574:2018, mục 8.1.3 và mục 5.2 của tài liệu hướng dẫn lõi–vách: kiểm tra đồng thời dải bê tông và mô hình Qb + Qsw."));
		list.Add(new ReportBlock("formula", "Qcap = min(Qbt; Qb + Qsw) ; D/C = |QEd|/Qcap ≤ 1."));
		list.Add(new ReportBlock("ref", "Lực cắt: kN; C: mm; σm: MPa; Asw/s: mm²/mm."));
		list.Add(new ReportBlock("ref", "h₀ được khai báo hoặc dùng giả thiết 0,8Lw trong mặt phẳng; t−2c ngoài mặt phẳng. Các giả thiết h₀ cần được người thiết kế kiểm tra."));
		foreach (WallShearCheckRow item in list_0.Where((WallShearCheckRow r) => r.Check.Review).Take(1))
		{
			list.Add(new ReportBlock("note", item.Check.ReviewNote));
		}
		list.Add(new ReportBlock("table", new ReportTable
		{
			Head = new List<string>
			{
				"Tổ hợp", "Phương", "Bố trí", "h₀", "QEd", "Qbt", "Qb", "Qsw", "Qcap", "D/C",
				"Kết luận"
			},
			Align = "lllrrrrrrrc",
			Rows = list_0.Select((WallShearCheckRow r) => new List<string>
			{
				r.ComboName,
				r.Direction,
				r.RebarText,
				$"{r.Check.EffectiveDepth:N0}",
				$"{r.Check.QEd / 1000.0:N1}",
				$"{r.Check.QConcreteBand / 1000.0:N1}",
				$"{r.Check.QConcreteInclined / 1000.0:N1}",
				$"{r.Check.QSteel / 1000.0:N1}",
				$"{r.Check.QCapacity / 1000.0:N1}",
				(!r.Check.Review) ? $"{r.Check.DCR:F3}" : "—",
				r.Check.Review ? "Cần kiểm tra" : ((!r.Check.Passed) ? "Không đạt" : "Đạt")
			}).ToList()
		}));
		list.Add(new ReportBlock("table", new ReportTable
		{
			Head = new List<string> { "Tổ hợp", "Phương", "C", "σm", "φn", "Asw/s", "(Asw/s)min", "Ø/a", "KQ cấu tạo" },
			Align = "llrrrrrrc",
			Rows = list_0.Select((WallShearCheckRow r) => new List<string>
			{
				r.ComboName,
				r.Direction,
				$"{r.Check.C:N0}",
				$"{r.Check.SigmaM:F2}",
				$"{r.Check.PhiN:F3}",
				$"{r.Check.AswPerS:F4}",
				$"{r.Check.RequiredAswPerS:F4}",
				(!r.Check.DetailingPassed) ? "Không đạt" : "Đạt",
				(!r.Check.MinimumSteelPassed) ? "Không đạt" : "Đạt"
			}).ToList()
		}));
		return list;
	}

	private static List<ReportBlock> dBfN9teKpLC(List<DetailingCheckItem> list_0)
	{
		List<ReportBlock> list = new List<ReportBlock>();
		list.Add(new ReportBlock("p", "**Kiểm tra yêu cầu cấu tạo** (TCVN 5574:2018, mục 10.3):"));
		List<List<string>> rows = list_0.Select((DetailingCheckItem f) => new List<string>
		{
			f.Name + (string.IsNullOrEmpty(f.Note) ? "" : ("  (" + f.Note + ")")),
			$"{f.Value:N2} {f.Unit}",
			$"{((!(f.Kind == "min")) ? "≤" : "≥")} {f.Limit:N2} {f.Unit}",
			f.Status
		}).ToList();
		list.Add(new ReportBlock("table", new ReportTable
		{
			Head = new List<string> { "Điều kiểm tra", "Giá trị", "Giới hạn", "Kết luận" },
			Align = "lrrc",
			Rows = rows
		}));
		if (!WallDetailingChecker.fGdNe1bYd2G(list_0))
		{
			list.Add(new ReportBlock("note", "Có điều kiện cấu tạo chưa đạt — cần điều chỉnh bố trí cốt thép."));
		}
		list.Add(new ReportBlock("ref", "Ngưỡng cấu tạo do người thiết kế đặt theo TCVN 5574:2018 mục 10.3; tài liệu hướng dẫn của BXD không quy định các trị số này."));
		return list;
	}

	private static string p8MN9zTFlDR(DiscretizedSection discretizedSection_0, object object_1, ConcreteMaterial concreteMaterial_0, WallSteelMaterial wallSteelMaterial_0, object object_2, InteractionCheckResult interactionCheckResult_0, bool bool_0, bool bool_1)
	{
		if (interactionCheckResult_0.FixedAxialForce)
		{
			StrainEquilibriumResult strain = interactionCheckResult_0.Strain;
			return $"NEd = {((double[])object_2)[0] / 1000.0:N1} kN (giữ cố định); MEd = {Math.Sqrt(((double[])object_2)[1] * ((double[])object_2)[1] + ((double[])object_2)[2] * ((double[])object_2)[2]) / 1000000.0:N2} kN·m.\nMRd = {Math.Sqrt(interactionCheckResult_0.Capacity[1] * interactionCheckResult_0.Capacity[1] + interactionCheckResult_0.Capacity[2] * interactionCheckResult_0.Capacity[2]) / 1000000.0:N2} kN·m; UR = {interactionCheckResult_0.DCR:F4}. {interactionCheckResult_0.Note}\n" + ((strain != null) ? $"ε₀ = {strain.Epsilon0:E4}; κx = {strain.KappaX:E4} /mm; κy = {strain.KappaY:E4} /mm.\nResidual chuẩn hóa = {strain.Residual:E3}; {strain.Iterations} vòng lặp. {strain.Note}" : "Chưa giải biến dạng của tổ hợp.");
		}
		double num = ((double[])object_2)[0];
		double num2 = ((double[])object_2)[1];
		double num3 = ((double[])object_2)[2];
		double num4 = interactionCheckResult_0.Capacity[0];
		double num5 = interactionCheckResult_0.Capacity[1];
		double num6 = interactionCheckResult_0.Capacity[2];
		double[] SEKBoUmfGig = interactionCheckResult_0.BarycentricWeights;
		double[] vertexBetas = interactionCheckResult_0.VertexBetas;
		double[] vertexPhis = interactionCheckResult_0.VertexPhis;
		if (SEKBoUmfGig == null || vertexBetas == null || vertexPhis == null || SEKBoUmfGig.Length != 3 || vertexBetas.Length != 3 || vertexPhis.Length != 3)
		{
			return $"Nội lực thiết kế L = ({num / 1000.0:N1} kN; {num2 / 1000000.0:N1} kN·m; {num3 / 1000000.0:N1} kN·m)\nĐiểm khả năng C = ({num4 / 1000.0:N1} kN; {num5 / 1000000.0:N1} kN·m; {num6 / 1000000.0:N1} kN·m)\nD/C = {interactionCheckResult_0.DCR:F4} → {((!interactionCheckResult_0.Passed) ? "Không đạt" : "Đạt")}";
		}
		Dictionary<string, object>[] LTOBoHoMImc = new Dictionary<string, object>[3];
		for (int i = 0; i < 3; i++)
		{
			LTOBoHoMImc[i] = SectionNormalizationReporter.gsjNLQpjxwd(discretizedSection_0, concreteMaterial_0, wallSteelMaterial_0, vertexBetas[i], vertexPhis[i], bool_0, bool_1);
		}
		double num7 = jJCNxHntwYm("Nb");
		double num8 = jJCNxHntwYm("Mxb");
		double num9 = jJCNxHntwYm("Myb");
		double num10 = jJCNxHntwYm("Ns");
		double num11 = jJCNxHntwYm("Mxs");
		double num12 = jJCNxHntwYm("Mys");
		double num13 = num7 + num10;
		double num14 = num8 + num11;
		double num15 = num9 + num12;
		double num16 = Math.Max(Math.Abs(num4) / 1000.0, Math.Max(Math.Abs(num5) / 1000000.0, Math.Abs(num6) / 1000000.0));
		double num17 = Math.Max(Math.Abs(num13 - num4) / 1000.0, Math.Max(Math.Abs(num14 - num5) / 1000000.0, Math.Abs(num15 - num6) / 1000000.0));
		double num18 = ((num16 <= 0.0) ? 0.0 : (num17 / num16));
		string text = ((num18 <= 1E-08) ? "" : $"\nCẢNH BÁO: sai lệch cân bằng nội lực {num18 * 100.0:F4}%; cần kiểm tra lại kết quả.");
		return $"Nội lực tính: N = {num / 1000.0:N1} kN; Mx = {num2 / 1000000.0:N1} kN·m; My = {num3 / 1000000.0:N1} kN·m\nKhả năng chịu lực theo hướng nội lực: N = {num4 / 1000.0:N1} kN; Mx = {num5 / 1000000.0:N1} kN·m; My = {num6 / 1000000.0:N1} kN·m\nD/C = {interactionCheckResult_0.DCR:F4} → {((!interactionCheckResult_0.Passed) ? "Không đạt" : "Đạt")}" + text;
		double jJCNxHntwYm(object key)
		{
			double num19 = 0.0;
			for (int j = 0; j < 3; j++)
			{
				if (LTOBoHoMImc[j] != null && LTOBoHoMImc[j].TryGetValue((string)key, out var value) && value != null)
				{
					num19 += SEKBoUmfGig[j] * Convert.ToDouble(value);
				}
			}
			return num19;
		}
	}

	private static string GDMNxVjojVv(string string_0)
	{
		string[] array = WebUtility.HtmlEncode(string_0).Split(new string[1] { "**" }, StringSplitOptions.None);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			if (i % 2 != 0)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder2);
				handler.AppendLiteral("<b>");
				handler.AppendFormatted(array[i]);
				handler.AppendLiteral("</b>");
				stringBuilder2.Append(ref handler);
			}
			else
			{
				stringBuilder.Append(array[i]);
			}
		}
		return stringBuilder.ToString();
	}

	public static string zy3Nxn3u7xO(List<ReportBlock> list_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html>");
		stringBuilder.AppendLine("<html>");
		stringBuilder.AppendLine("<head>");
		stringBuilder.AppendLine("    <meta charset=\"utf-8\"/>");
		stringBuilder.AppendLine("    <meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\"/>");
		stringBuilder.AppendLine("    <style>\r\n/* Tài liệu để IN, phải giữ nền sáng dù trình duyệt đang ở chế độ tối:\r\n   khai báo color-scheme và đặt màu nền TƯỜNG MINH cho mọi khối có chữ. */\r\n:root{color-scheme:light}\r\nhtml{background:#fff}\r\nbody{font-family:\"Segoe UI\",Arial,sans-serif;font-size:13px;line-height:1.55;\r\n     color:#1a1a1a;background:#fff;max-width:960px;margin:24px auto;padding:0 18px}\r\np,li,ol,ul,div,span,td,th{color:inherit}\r\nh1{font-size:20px;border-bottom:2px solid #1a4d80;padding-bottom:6px;color:#1a4d80}\r\nh2{font-size:16px;margin-top:26px;color:#1a4d80;border-bottom:1px solid #cfd8e0;\r\n   padding-bottom:3px}\r\nh3{font-size:14px;margin-top:18px;color:#333}\r\ntable{border-collapse:collapse;margin:8px 0;font-size:11.5px;background:#fff;width:100%;page-break-inside:auto}\r\nthead{display:table-header-group}\r\ntr{page-break-inside:avoid;page-break-after:auto}\r\nth,td{border:1px solid #b9c4cc;padding:4px 6px;background:#fff;overflow-wrap:anywhere}\r\nth{background:#eef3f7;text-align:center;color:#1a1a1a}\r\ntd.r{text-align:right;font-variant-numeric:tabular-nums}\r\ntd.c{text-align:center}\r\n.f{background:#f6f8fa;color:#1a1a1a;border-left:3px solid #1a4d80;\r\n   padding:7px 12px;margin:8px 0;\r\n   font-family:Consolas,\"Courier New\",monospace;font-size:12.5px;white-space:pre-wrap}\r\n.ref{color:#666;font-size:11.5px}\r\n.note{background:#fffbe6;color:#1a1a1a;border-left:3px solid #d4a017;\r\n      padding:7px 12px;margin:8px 0}\r\nimg{max-width:100%;max-height:680px;object-fit:contain;border:1px solid #d0d7dd;margin:6px 0;background:#fff;page-break-inside:avoid}\r\n@page{size:A4 portrait;margin:14mm 12mm 15mm}\r\n@media print{body{margin:0;max-width:none;padding:0;font-size:11.5px} h1,h2,h3{page-break-after:avoid} .f,.note{page-break-inside:avoid}}\r\n</style>");
		stringBuilder.AppendLine("</head>");
		stringBuilder.AppendLine("<body>");
		foreach (ReportBlock item in list_0)
		{
			if (item.Kind == "h1" || item.Kind == "h2" || item.Kind == "h3")
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(5, 3, stringBuilder2);
				handler.AppendLiteral("<");
				handler.AppendFormatted(item.Kind);
				handler.AppendLiteral(">");
				handler.AppendFormatted(WebUtility.HtmlEncode(item.ContentStr));
				handler.AppendLiteral("</");
				handler.AppendFormatted(item.Kind);
				handler.AppendLiteral(">");
				stringBuilder3.AppendLine(ref handler);
			}
			else if (!(item.Kind == "p"))
			{
				if (!(item.Kind == "ref"))
				{
					if (!(item.Kind == "note"))
					{
						if (!(item.Kind == "formula"))
						{
							if (!(item.Kind == "bullets"))
							{
								if (!(item.Kind == "table"))
								{
									if (item.Kind == "fig" && !string.IsNullOrEmpty(item.Base64Image))
									{
										StringBuilder stringBuilder2 = stringBuilder;
										StringBuilder stringBuilder4 = stringBuilder2;
										StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
										handler.AppendLiteral("<img src=\"data:image/png;base64,");
										handler.AppendFormatted(item.Base64Image);
										handler.AppendLiteral("\">");
										stringBuilder4.AppendLine(ref handler);
									}
									continue;
								}
								ReportTable contentTable = item.ContentTable;
								string text = contentTable.Align ?? new string('l', contentTable.Head.Count);
								stringBuilder.Append("<table><thead><tr>");
								foreach (string item2 in contentTable.Head)
								{
									StringBuilder stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder5 = stringBuilder2;
									StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
									handler.AppendLiteral("<th>");
									handler.AppendFormatted(WebUtility.HtmlEncode(item2));
									handler.AppendLiteral("</th>");
									stringBuilder5.Append(ref handler);
								}
								stringBuilder.AppendLine("</tr></thead><tbody>");
								foreach (List<string> row in contentTable.Rows)
								{
									stringBuilder.Append("<tr>");
									for (int i = 0; i < row.Count; i++)
									{
										string value = ((i >= text.Length) ? 'l' : text[i]) switch
										{
											'r' => " class=\"r\"", 
											'c' => " class=\"c\"", 
											_ => "", 
										};
										StringBuilder stringBuilder2 = stringBuilder;
										StringBuilder stringBuilder6 = stringBuilder2;
										StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(9, 2, stringBuilder2);
										handler.AppendLiteral("<td");
										handler.AppendFormatted(value);
										handler.AppendLiteral(">");
										handler.AppendFormatted(WebUtility.HtmlEncode(row[i]));
										handler.AppendLiteral("</td>");
										stringBuilder6.Append(ref handler);
									}
									stringBuilder.AppendLine("</tr>");
								}
								stringBuilder.AppendLine("</tbody></table>");
								continue;
							}
							stringBuilder.Append("<ol>");
							foreach (string content in item.ContentList)
							{
								StringBuilder stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder7 = stringBuilder2;
								StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
								handler.AppendLiteral("<li>");
								handler.AppendFormatted(GDMNxVjojVv(content));
								handler.AppendLiteral("</li>");
								stringBuilder7.Append(ref handler);
							}
							stringBuilder.AppendLine("</ol>");
						}
						else
						{
							StringBuilder stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder8 = stringBuilder2;
							StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder2);
							handler.AppendLiteral("<div class=\"f\">");
							handler.AppendFormatted(WebUtility.HtmlEncode(item.ContentStr));
							handler.AppendLiteral("</div>");
							stringBuilder8.AppendLine(ref handler);
						}
					}
					else
					{
						StringBuilder stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder9 = stringBuilder2;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
						handler.AppendLiteral("<div class=\"note\">⚠ ");
						handler.AppendFormatted(GDMNxVjojVv(item.ContentStr));
						handler.AppendLiteral("</div>");
						stringBuilder9.AppendLine(ref handler);
					}
				}
				else
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder10 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder2);
					handler.AppendLiteral("<p class=\"ref\">");
					handler.AppendFormatted(GDMNxVjojVv(item.ContentStr));
					handler.AppendLiteral("</p>");
					stringBuilder10.AppendLine(ref handler);
				}
			}
			else
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder11 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder2);
				handler.AppendLiteral("<p>");
				handler.AppendFormatted(GDMNxVjojVv(item.ContentStr));
				handler.AppendLiteral("</p>");
				stringBuilder11.AppendLine(ref handler);
			}
		}
		stringBuilder.AppendLine("</body>");
		stringBuilder.AppendLine("</html>");
		return stringBuilder.ToString();
	}

	public static string XxPNxsYXvqT(ConcreteMaterial concreteMaterial_0, WallSteelMaterial wallSteelMaterial_0, Dictionary<string, InteractionAnalysisContext> dictionary_0, List<WallComboCheckResult> list_0, Dictionary<string, string> dictionary_1 = null, Dictionary<string, string> dictionary_2 = null, Dictionary<string, List<DetailingCheckItem>> dictionary_3 = null, Dictionary<(string, string), (double, double, SlendernessResult, SlendernessResult)> dictionary_4 = null, double double_0 = 1.0, bool bool_0 = true, string string_0 = "THUYẾT MINH TÍNH TOÁN CỐT THÉP VÁCH", string string_1 = "", Dictionary<string, List<string>> dictionary_5 = null)
	{
		return zy3Nxn3u7xO(Va7N9F21lwi(concreteMaterial_0, wallSteelMaterial_0, dictionary_0, list_0, dictionary_1, dictionary_2, dictionary_3, dictionary_4, double_0, bool_0, string_0, string_1, dictionary_5));
	}

	internal static bool emr5ce6alZ7N5JsMedVj()
	{
		return cpB4gi6ae1m2WSZcBygn == null;
	}
}
