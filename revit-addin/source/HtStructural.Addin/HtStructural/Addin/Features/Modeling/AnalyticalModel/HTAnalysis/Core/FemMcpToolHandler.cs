using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class FemMcpToolHandler
{
	internal static object TDx2N8wgbslTH5N43O4U;

	[McpToolAttribute("fem_create_custom_frame", "Tao mo hinh khung ket cau nha pho hoac cong trinh 3D trong module FEM va Revit theo cac kich thuoc mat bang, so tang va tai trong cu the.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"width\": { \"type\": \"number\", \"description\": \"Chieu rong nha (m), vi du: 5\" },\r\n                    \"length\": { \"type\": \"number\", \"description\": \"Chieu dai nha (m), vi du: 20\" },\r\n                    \"stories\": { \"type\": \"integer\", \"description\": \"So tang cua toa nha, vi du: 3, 4\" },\r\n                    \"story_height\": { \"type\": \"number\", \"description\": \"Chieu cao moi tang (m), mac dinh 3.6\" },\r\n                    \"dead_load\": { \"type\": \"number\", \"description\": \"Tinh tai hoan thien tren san (kN/m2), vi du: 1.3\" },\r\n                    \"live_load\": { \"type\": \"number\", \"description\": \"Hoat tai su dung tren san (kN/m2), vi du: 1.5\" },\r\n                    \"wall_load\": { \"type\": \"number\", \"description\": \"Tai trong tuong xay len dam (kN/m2 hoac kN/m), vi du: 2.0\" }\r\n                },\r\n                \"required\": [\"width\", \"length\", \"stories\"]\r\n            }", RequiresTransaction = false)]
	public void c1pCsMla8AT(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			double num = jobject_0?.Value<double?>("width") ?? 5.0;
			double num2 = jobject_0?.Value<double?>("length") ?? 20.0;
			int num3 = jobject_0?.Value<int?>("stories") ?? 3;
			double double_ = jobject_0?.Value<double?>("story_height") ?? 3.6;
			double num4 = jobject_0?.Value<double?>("wall_load") ?? 2.0;
			double num5 = jobject_0?.Value<double?>("dead_load") ?? 1.3;
			double num6 = jobject_0?.Value<double?>("live_load") ?? 1.5;
			htFemEngine.bfmN5QqGmTR(num, num2, num3, double_, num4, num5, num6);
			HtAnalysisSession.T20N1I8wc0c();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da tao thanh cong mo hinh nha pho {num}x{num2}m ({num3} tang).",
				["stories"] = num3,
				["width"] = num,
				["length"] = num2,
				["wall_load"] = num4,
				["dead_load"] = num5,
				["live_load"] = num6
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_create_frame", "Tao mo hinh khung ket cau nha pho hoac cong trinh 3D trong module FEM va Revit theo cac kich thuoc mat bang, so tang va tai trong cu the.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"width\": { \"type\": \"number\", \"description\": \"Chieu rong nha (m), vi du: 5\" },\r\n                    \"length\": { \"type\": \"number\", \"description\": \"Chieu dai nha (m), vi du: 20\" },\r\n                    \"stories\": { \"type\": \"integer\", \"description\": \"So tang cua toa nha, vi du: 3, 4\" },\r\n                    \"story_height\": { \"type\": \"number\", \"description\": \"Chieu cao moi tang (m), mac dinh 3.6\" },\r\n                    \"dead_load\": { \"type\": \"number\", \"description\": \"Tinh tai hoan thien tren san (kN/m2), vi du: 1.3\" },\r\n                    \"live_load\": { \"type\": \"number\", \"description\": \"Hoat tai su dung tren san (kN/m2), vi du: 1.5\" },\r\n                    \"wall_load\": { \"type\": \"number\", \"description\": \"Tai trong tuong xay len dam (kN/m2 hoac kN/m), vi du: 2.0\" }\r\n                },\r\n                \"required\": [\"width\", \"length\", \"stories\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void sYnCs9jBYtE(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		c1pCsMla8AT(jobject_0, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("fem_get_model_summary", "Trich xuat thong tin tong quan va chi tiet ve mo hinh FEM 3D hien hanh (so tang, so cot, so dam, so san, kich thuoc tiet dien b x h, vat lieu, tai trong, to hop).", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {}\r\n            }", RequiresTransaction = false)]
	public void e0gCsxGckWt(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			int count = htFemEngine.Columns.Count;
			int count2 = htFemEngine.Beams.Count;
			int count3 = htFemEngine.Slabs.Count;
			int count4 = htFemEngine.Levels.Count;
			int count5 = htFemEngine.Nodes.Count;
			List<string> list = (from g in htFemEngine.Columns.GroupBy((HtColumn c) =>
				{
					string sectionDisplay = c.SectionDisplay;
					HtSectionCatalogItem? sectionItem = c.SectionItem;
					object obj;
					if (sectionItem != null)
					{
						obj = sectionItem.MaterialName;
						if (obj != null)
						{
							goto IL_0041;
						}
					}
					else
					{
						obj = null;
					}
					obj = ((c.E <= 100000000.0) ? "B25" : "Thep");
					goto IL_0041;
					IL_0041:
					return sectionDisplay + " (" + (string?)obj + ")";
				})
				select $"{g.Key}: {g.Count()} cot").ToList();
			List<string> list2 = (from g in htFemEngine.Beams.GroupBy((HtBeam b) =>
				{
					string sectionDisplay = b.SectionDisplay;
					HtSectionCatalogItem? sectionItem = b.SectionItem;
					object obj;
					if (sectionItem == null)
					{
						obj = null;
					}
					else
					{
						obj = sectionItem.MaterialName;
						if (obj != null)
						{
							goto IL_0041;
						}
					}
					obj = ((b.E <= 100000000.0) ? "B25" : "Thep");
					goto IL_0041;
					IL_0041:
					return sectionDisplay + " (" + (string?)obj + ")";
				})
				select $"{g.Key}: {g.Count()} dam").ToList();
			List<string> list3 = (from s in htFemEngine.Slabs
				group s by $"h={Math.Round(s.Thickness * 1000.0)}mm" into g
				select $"{g.Key}: {g.Count()} o san").ToList();
			bool flag = htFemEngine.CaseResultsCache.Count > 0;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("### \ud83c\udfe2 TỔNG QUAN MÔ HÌNH FEM 3D");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(49, 5, stringBuilder2);
			handler.AppendLiteral("- **Quy mô:** ");
			handler.AppendFormatted(count4);
			handler.AppendLiteral(" tầng | ");
			handler.AppendFormatted(count5);
			handler.AppendLiteral(" nút | ");
			handler.AppendFormatted(count);
			handler.AppendLiteral(" cột | ");
			handler.AppendFormatted(count2);
			handler.AppendLiteral(" dầm | ");
			handler.AppendFormatted(count3);
			handler.AppendLiteral(" ô sàn");
			stringBuilder3.AppendLine(ref handler);
			if (htFemEngine.Levels.Count > 0)
			{
				stringBuilder.AppendLine("- **Các tầng:** " + string.Join(", ", from l in htFemEngine.Levels
					orderby l.Elevation
					select $"{l.Name} (+{l.Elevation:F2}m)"));
			}
			if (list.Count <= 0)
			{
				stringBuilder.AppendLine("- **Tiết diện Cột:** Chưa có cột");
			}
			else
			{
				stringBuilder.AppendLine("- **Tiết diện Cột:**\n  - " + string.Join("\n  - ", list));
			}
			if (list2.Count > 0)
			{
				stringBuilder.AppendLine("- **Tiết diện Dầm:**\n  - " + string.Join("\n  - ", list2));
			}
			else
			{
				stringBuilder.AppendLine("- **Tiết diện Dầm:** Chưa có dầm");
			}
			if (list3.Count > 0)
			{
				stringBuilder.AppendLine("- **Chiều dày Sàn:** " + string.Join(", ", list3));
			}
			if (htFemEngine.RevitLoadCases.Count > 0)
			{
				stringBuilder.AppendLine("- **Trường hợp tải:** " + string.Join(", ", htFemEngine.RevitLoadCases.Select((HtRevitLoadCase c) => $"{c.Name} (SW={c.SelfWeightMultiplier:F1})")));
			}
			if (htFemEngine.RevitCombinations.Count > 0)
			{
				List<string> values = htFemEngine.RevitCombinations.Select((HtRevitLoadCombination c) => c.Name).Take(10).ToList();
				string text = ((htFemEngine.RevitCombinations.Count <= 10) ? "" : $" (+{htFemEngine.RevitCombinations.Count - 10} tổ hợp khác)");
				stringBuilder.AppendLine($"- **Tổ hợp tải ({htFemEngine.RevitCombinations.Count}):** " + string.Join(", ", values) + text);
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(28, 1, stringBuilder2);
			handler.AppendLiteral("- **Trạng thái phân tích:** ");
			handler.AppendFormatted(flag ? $"✅ Đã giải FEM ({htFemEngine.CaseResultsCache.Count} tổ hợp đã cache sẵn nội lực)" : "⚡ Chưa giải (Sẵn sàng chạy F5)");
			stringBuilder4.AppendLine(ref handler);
			string text2 = stringBuilder.ToString().TrimEnd();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = text2,
				["levels_count"] = count4,
				["columns_count"] = count,
				["beams_count"] = count2,
				["slabs_count"] = count3,
				["nodes_count"] = count5,
				["column_sections"] = new JArray(list),
				["beam_sections"] = new JArray(list2),
				["slab_sections"] = new JArray(list3),
				["is_solved"] = flag
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	private static HtSectionCatalogItem NSdCsmX5VwW(HtFemEngine yju4XAN5B8vaWQyoLta7_0, JToken jtoken_0, string string_0, double double_0, double double_1, out string string_1)
	{
		string_1 = string.Empty;
		string text = jtoken_0?.Value<string>("material");
		if (!string.IsNullOrWhiteSpace(text))
		{
			HtMaterialDefinition htMaterialDefinition2 = FemMaterialLibrary.qFMNIb6bvUq(yju4XAN5B8vaWQyoLta7_0, text);
			if (htMaterialDefinition2 == null)
			{
				FemMaterialLibrary.DTRNIPNUej2(yju4XAN5B8vaWQyoLta7_0);
				string_1 = "Khong co vat lieu '" + text + "'. Vat lieu hop le: " + string.Join(", ", from m in yju4XAN5B8vaWQyoLta7_0.Materials
					where m.Type != "Rebar"
					select m.Name);
				return null;
			}
			text = htMaterialDefinition2.Name;
		}
		else
		{
			text = "B25";
		}
		string text2 = jtoken_0?.Value<string>("section");
		if (string.IsNullOrWhiteSpace(text2))
		{
			double num = jtoken_0?.Value<double?>("width") ?? double_0;
			double num2 = jtoken_0?.Value<double?>("height") ?? double_1;
			if (!(num > 5.0))
			{
				num *= 1000.0;
			}
			if (!(num2 > 5.0))
			{
				num2 *= 1000.0;
			}
			if (!(num >= 50.0) || num2 < 50.0 || num > 5000.0 || !(num2 <= 5000.0))
			{
				string_1 = $"Kich thuoc tiet dien {num}x{num2} mm khong hop le (50..5000 mm).";
				return null;
			}
			return FemMaterialLibrary.JvJNIyWRyrT(yju4XAN5B8vaWQyoLta7_0, string_0, num, num2, text);
		}
		HtSectionCatalogItem? htSectionCatalogItem = FemMaterialLibrary.Ed0NIOtk6c0(yju4XAN5B8vaWQyoLta7_0, string_0, text2, text, out string_1);
		if (htSectionCatalogItem == null)
		{
			List<string> list = (from x in yju4XAN5B8vaWQyoLta7_0.Sections
				where !FemMaterialLibrary.IsSlab(x)
				select x.DisplayWithMaterial).ToList();
			string_1 += ((list.Count <= 0) ? " Danh muc chua co tiet dien nao." : (" Tiet dien hien co: " + string.Join(", ", list)));
		}
		return htSectionCatalogItem;
	}

	private static HtSectionCatalogItem PSvCsjnYhXV(HtFemEngine yju4XAN5B8vaWQyoLta7_0, JToken jtoken_0, double double_0, out string string_0)
	{
		string_0 = string.Empty;
		string text = jtoken_0?.Value<string>("material");
		if (string.IsNullOrWhiteSpace(text) || FemMaterialLibrary.qFMNIb6bvUq(yju4XAN5B8vaWQyoLta7_0, text) != null)
		{
			double num = jtoken_0?.Value<double?>("thickness") ?? double_0;
			if (!(num > 1.0))
			{
				num *= 1000.0;
			}
			if (!(num >= 30.0) || !(num <= 2000.0))
			{
				string_0 = $"Chieu day san {num} mm khong hop le (30..2000 mm).";
				return null;
			}
			return FemMaterialLibrary.aLmNISU3BSZ(yju4XAN5B8vaWQyoLta7_0, num, (!string.IsNullOrWhiteSpace(text)) ? text : "B25");
		}
		string_0 = "Khong co vat lieu '" + text + "'. Vat lieu hop le: " + string.Join(", ", from m in yju4XAN5B8vaWQyoLta7_0.Materials
			where m.Type != "Rebar"
			select m.Name);
		return null;
	}

	private static bool qTYCsNuo8m6(FemModelEditResult femModelEditResult_0, McpToolResult mcpToolResult_0)
	{
		if (!femModelEditResult_0.Ok)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = string.Join(" | ", femModelEditResult_0.Errors);
			return false;
		}
		if (femModelEditResult_0.CreatedCount != 0)
		{
			return true;
		}
		mcpToolResult_0.Success = true;
		mcpToolResult_0.Data = new JObject
		{
			["message"] = ((femModelEditResult_0.Skipped.Count <= 0) ? "Khong co cau kien nao duoc tao." : femModelEditResult_0.Skipped[0]),
			["skipped"] = true
		};
		return false;
	}

	[McpToolAttribute("fem_add_column", "[CU - nen dung fem_add_columns] Them mot cot truc tiep vao mo hinh FEM 3D theo toa do x, y, cao do chan/dinh, va tiet dien b x h.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"x\": { \"type\": \"number\", \"description\": \"Toa do X cua cot (m)\" },\r\n                    \"y\": { \"type\": \"number\", \"description\": \"Toa do Y cua cot (m)\" },\r\n                    \"z_bottom\": { \"type\": \"number\", \"description\": \"Cao do chan cot (m), mac dinh 0.0\" },\r\n                    \"z_top\": { \"type\": \"number\", \"description\": \"Cao do dinh cot (m), mac dinh 3.6\" },\r\n                    \"width\": { \"type\": \"number\", \"description\": \"Be rong cot (mm hoac m, vi du 300 hoac 0.3)\" },\r\n                    \"height\": { \"type\": \"number\", \"description\": \"Chieu cao tiet dien cot (mm hoac m, vi du 300 hoac 0.3)\" },\r\n                    \"section\": { \"type\": \"string\", \"description\": \"Ten tiet dien trong danh muc (vi du 'C300x300', 'I450x200x9x14') hoac 'bxh' theo mm (vi du '300x600'). Co tham so nay thi bo qua width/height. Ten khong ton tai se bao loi kem danh sach hop le\" },\r\n                    \"material\": { \"type\": \"string\", \"description\": \"Mac vat lieu khi tao tiet dien chu nhat moi: B15, B20, B25, B30, B35, B40 (mac dinh B25)\" },\r\n                    \"rotation_deg\": { \"type\": \"number\", \"description\": \"Goc xoay cot (do), vi du 0, 90\" },\r\n                    \"story\": { \"type\": \"integer\", \"description\": \"Chi so tang, mac dinh 1\" }\r\n                },\r\n                \"required\": [\"x\", \"y\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void jMQCscPPVJ4(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			double valueOrDefault = (jobject_0?.Value<double?>("x")).GetValueOrDefault();
			double valueOrDefault2 = (jobject_0?.Value<double?>("y")).GetValueOrDefault();
			double valueOrDefault3 = (jobject_0?.Value<double?>("z_bottom")).GetValueOrDefault();
			double num = jobject_0?.Value<double?>("z_top") ?? 3.6;
			double valueOrDefault4 = (jobject_0?.Value<double?>("rotation_deg")).GetValueOrDefault();
			HtSectionCatalogItem htSectionCatalogItem = NSdCsmX5VwW(htFemEngine, jobject_0, "Column", 300.0, 300.0, out var string_);
			if (htSectionCatalogItem != null)
			{
				FemModelEditResult femModelEditResult = FemModelEditHelper.bP4NyGi2m06(htFemEngine, valueOrDefault, valueOrDefault2, valueOrDefault3, num, htSectionCatalogItem, valueOrDefault4);
				if (qTYCsNuo8m6(femModelEditResult, mcpToolResult_0))
				{
					HtColumn htColumn = femModelEditResult.Columns[0];
					htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
					HtAnalysisSession.T20N1I8wc0c();
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data = new JObject
					{
						["message"] = $"Da them cot {htColumn.Name} tai ({valueOrDefault}, {valueOrDefault2}) cao do {valueOrDefault3}m -> {num}m, tiet dien {htSectionCatalogItem.DisplayWithMaterial} (goc xoay {valueOrDefault4} do).",
						["column_id"] = htColumn.Id,
						["name"] = htColumn.Name,
						["section"] = htSectionCatalogItem.SectionName,
						["material"] = htSectionCatalogItem.MaterialName,
						["story"] = htColumn.Story,
						["warnings"] = new JArray(femModelEditResult.Warnings)
					};
				}
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = string_;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_add_beam", "[CU - nen dung fem_add_beams] Them mot dam truc tiep vao mo hinh FEM 3D giua hai diem (x1, y1) va (x2, y2) tai cao do z, tiet dien b x h va tai trong tuong.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"x1\": { \"type\": \"number\", \"description\": \"Toa do X nut dau (m)\" },\r\n                    \"y1\": { \"type\": \"number\", \"description\": \"Toa do Y nut dau (m)\" },\r\n                    \"x2\": { \"type\": \"number\", \"description\": \"Toa do X nut cuoi (m)\" },\r\n                    \"y2\": { \"type\": \"number\", \"description\": \"Toa do Y nut cuoi (m)\" },\r\n                    \"z\": { \"type\": \"number\", \"description\": \"Cao do dam (m), mac dinh 3.6\" },\r\n                    \"width\": { \"type\": \"number\", \"description\": \"Be rong dam (mm hoac m, vi du 200 hoac 0.2)\" },\r\n                    \"height\": { \"type\": \"number\", \"description\": \"Chieu cao dam (mm hoac m, vi du 400 hoac 0.4)\" },\r\n                    \"section\": { \"type\": \"string\", \"description\": \"Ten tiet dien trong danh muc (vi du 'C300x300', 'I450x200x9x14') hoac 'bxh' theo mm (vi du '300x600'). Co tham so nay thi bo qua width/height. Ten khong ton tai se bao loi kem danh sach hop le\" },\r\n                    \"material\": { \"type\": \"string\", \"description\": \"Mac vat lieu khi tao tiet dien chu nhat moi: B15, B20, B25, B30, B35, B40 (mac dinh B25)\" },\r\n                    \"wall_load\": { \"type\": \"number\", \"description\": \"Tai tuong xay tren dam (kN/m), mac dinh 0\" },\r\n                    \"story\": { \"type\": \"integer\", \"description\": \"Chi so tang, mac dinh 1\" }\r\n                },\r\n                \"required\": [\"x1\", \"y1\", \"x2\", \"y2\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void AddBeam(JObject parameters, UIApplication app, Document doc, McpToolResult result)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(app);
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			double valueOrDefault = (parameters?.Value<double?>("x1")).GetValueOrDefault();
			double valueOrDefault2 = (parameters?.Value<double?>("y1")).GetValueOrDefault();
			double num = parameters?.Value<double?>("x2") ?? 5.0;
			double valueOrDefault3 = (parameters?.Value<double?>("y2")).GetValueOrDefault();
			double num2 = parameters?.Value<double?>("z") ?? 3.6;
			double valueOrDefault4 = (parameters?.Value<double?>("wall_load")).GetValueOrDefault();
			HtSectionCatalogItem htSectionCatalogItem = NSdCsmX5VwW(htFemEngine, parameters, "Beam", 200.0, 400.0, out var string_);
			if (htSectionCatalogItem != null)
			{
				FemModelEditResult femModelEditResult = FemModelEditHelper.AddBeam(htFemEngine, valueOrDefault, valueOrDefault2, num2, num, valueOrDefault3, num2, htSectionCatalogItem);
				if (qTYCsNuo8m6(femModelEditResult, result))
				{
					HtBeam htBeam = femModelEditResult.Beams[0];
					if (!(valueOrDefault4 <= 0.0))
					{
						htBeam.CaseLineLoads["WALL"] = valueOrDefault4;
						htBeam.QWall = valueOrDefault4;
					}
					htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
					HtAnalysisSession.T20N1I8wc0c();
					result.Success = true;
					result.Data = new JObject
					{
						["message"] = $"Da them dam {htBeam.Name} tu ({valueOrDefault}, {valueOrDefault2}) toi ({num}, {valueOrDefault3}), dai {Math.Round(htBeam.L, 2)}m, tiet dien {htSectionCatalogItem.DisplayWithMaterial}.",
						["beam_id"] = htBeam.Id,
						["name"] = htBeam.Name,
						["length"] = htBeam.L,
						["section"] = htSectionCatalogItem.SectionName,
						["material"] = htSectionCatalogItem.MaterialName,
						["story"] = htBeam.Story,
						["warnings"] = new JArray(femModelEditResult.Warnings)
					};
				}
			}
			else
			{
				result.Success = false;
				result.Error = string_;
			}
		}
		catch (Exception ex)
		{
			result.Success = false;
			result.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_add_slab", "[CU - nen dung fem_add_slabs] Them mot o san truc tiep vao mo hinh FEM 3D theo bien do (x1, y1) den (x2, y2), be day, tinh tai SDL va hoat tai LL.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"x1\": { \"type\": \"number\", \"description\": \"Toa do X goc 1 (m)\" },\r\n                    \"y1\": { \"type\": \"number\", \"description\": \"Toa do Y goc 1 (m)\" },\r\n                    \"x2\": { \"type\": \"number\", \"description\": \"Toa do X goc 2 (m)\" },\r\n                    \"y2\": { \"type\": \"number\", \"description\": \"Toa do Y goc 2 (m)\" },\r\n                    \"thickness\": { \"type\": \"number\", \"description\": \"Be day san (mm hoac m, vi du 100 hoac 0.1)\" },\r\n                    \"material\": { \"type\": \"string\", \"description\": \"Mac be tong san: B15, B20, B25, B30, B35, B40 (mac dinh B25)\" },\r\n                    \"story\": { \"type\": \"integer\", \"description\": \"Chi so tang, mac dinh 1\" },\r\n                    \"dead_load\": { \"type\": \"number\", \"description\": \"Tinh tai hoan thien tren san (kN/m2), vi du 1.3\" },\r\n                    \"live_load\": { \"type\": \"number\", \"description\": \"Hoat tai su dung tren san (kN/m2), vi du 1.5\" }\r\n                },\r\n                \"required\": [\"x1\", \"y1\", \"x2\", \"y2\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void O9ICsT8aYKN(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			double valueOrDefault = (jobject_0?.Value<double?>("x1")).GetValueOrDefault();
			double valueOrDefault2 = (jobject_0?.Value<double?>("y1")).GetValueOrDefault();
			double val = jobject_0?.Value<double?>("x2") ?? 5.0;
			double val2 = jobject_0?.Value<double?>("y2") ?? 4.0;
			int int_ = jobject_0?.Value<int?>("story") ?? 1;
			double value = jobject_0?.Value<double?>("dead_load") ?? 1.3;
			double value2 = jobject_0?.Value<double?>("live_load") ?? 1.5;
			HtSectionCatalogItem htSectionCatalogItem = PSvCsjnYhXV(htFemEngine, jobject_0, 100.0, out var string_);
			if (htSectionCatalogItem == null)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = string_;
				return;
			}
			double num = Math.Min(valueOrDefault, val);
			double num2 = Math.Max(valueOrDefault, val);
			double num3 = Math.Min(valueOrDefault2, val2);
			double num4 = Math.Max(valueOrDefault2, val2);
			List<HtVec> ilist_ = new List<HtVec>
			{
				new HtVec(num, num3),
				new HtVec(num2, num3),
				new HtVec(num2, num4),
				new HtVec(num, num4)
			};
			FemModelEditResult femModelEditResult = FemModelEditHelper.q9YNyQqpJMp(htFemEngine, ilist_, int_, htSectionCatalogItem, value, value2);
			if (qTYCsNuo8m6(femModelEditResult, mcpToolResult_0))
			{
				HtSlab htSlab = femModelEditResult.Slabs[0];
				htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
				HtAnalysisSession.T20N1I8wc0c();
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["message"] = $"Da them o san {htSlab.Name} kich thuoc {num2 - num}x{num4 - num3}m, tiet dien {htSectionCatalogItem.DisplayWithMaterial}.",
					["slab_id"] = htSlab.Id,
					["name"] = htSlab.Name,
					["section"] = htSectionCatalogItem.SectionName,
					["material"] = htSectionCatalogItem.MaterialName
				};
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_set_member_section", "[CU - nen dung fem_assign_section; filter khop CHINH XAC ten cau kien hoac 'all'] Chinh sua kich thuoc tiet dien (b x h tinh bang mm) cua Cot hoac Dam trong mo hinh FEM 3D. Ho tro ca tiet dien Be tong (ConcreteRect) va Thep hinh (SteelI, SteelBox, SteelPipe).", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"member_type\": { \"type\": \"string\", \"description\": \"Loai cau kien: 'column' (cot), 'beam' (dam), hoac 'both'\" },\r\n                    \"filter\": { \"type\": \"string\", \"description\": \"Ten cau kien can doi hoac 'all' de ap dung toan bo, vi du: 'C1', 'all'\" },\r\n                    \"width\": { \"type\": \"number\", \"description\": \"Be rong tiet dien b (mm), vi du: 200, 250, 300, 400\" },\r\n                    \"height\": { \"type\": \"number\", \"description\": \"Chieu cao tiet dien h (mm), vi du: 300, 400, 450, 500\" },\r\n                    \"shape\": { \"type\": \"string\", \"description\": \"Hinh dang tiet dien: 'ConcreteRect' (chu nhat be tong), 'SteelI' (thep I), 'SteelBox' (thep hop), 'SteelPipe' (thep ong)\" },\r\n                    \"section_name\": { \"type\": \"string\", \"description\": \"Ten tiet dien cu the, vi du: 'I450x200x8x12', 'H300x300x10x15'\" },\r\n                    \"tw\": { \"type\": \"number\", \"description\": \"Chieu day bung web (mm) doi voi thep I, vi du 8\" },\r\n                    \"tf\": { \"type\": \"number\", \"description\": \"Chieu day canh flange (mm) doi voi thep I, vi du 12\" },\r\n                    \"material\": { \"type\": \"string\", \"description\": \"Vat lieu: 'Steel' (thep E=200 GPa) hoac 'Concrete' (be tong E=30 GPa)\" }\r\n                },\r\n                \"required\": [\"member_type\", \"width\", \"height\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void lRxCs3BV5cW(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("member_type");
				if (obj != null)
				{
					goto IL_0023;
				}
			}
			else
			{
				obj = null;
			}
			obj = "both";
			goto IL_0023;
			IL_0038:
			object obj2;
			string text = ((string)obj2).ToLowerInvariant();
			double num = jobject_0?.Value<double?>("width") ?? 300.0;
			double num2 = jobject_0?.Value<double?>("height") ?? 300.0;
			object obj3;
			if (jobject_0 != null)
			{
				obj3 = jobject_0.Value<string>("shape");
				if (obj3 != null)
				{
					goto IL_00a3;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = string.Empty;
			goto IL_00a3;
			IL_00b2:
			object obj4;
			string text2 = (string)obj4;
			double valueOrDefault = (jobject_0?.Value<double?>("tw")).GetValueOrDefault();
			double valueOrDefault2 = (jobject_0?.Value<double?>("tf")).GetValueOrDefault();
			object obj5;
			if (jobject_0 != null)
			{
				obj5 = jobject_0.Value<string>("material");
				if (obj5 != null)
				{
					goto IL_0101;
				}
			}
			else
			{
				obj5 = null;
			}
			obj5 = string.Empty;
			goto IL_0101;
			IL_0101:
			bool flag;
			string text3;
			HtSectionShapeType shapeType = ((flag = ((string)obj5).Equals("steel", StringComparison.OrdinalIgnoreCase) || text3.IndexOf("steel", StringComparison.OrdinalIgnoreCase) >= 0 || (!string.IsNullOrEmpty(text2) && (text2.StartsWith("I", StringComparison.OrdinalIgnoreCase) || text2.StartsWith("H", StringComparison.OrdinalIgnoreCase))) || (!(valueOrDefault <= 0.0) && valueOrDefault2 > 0.0)) ? HtSectionShapeType.SteelI : HtSectionShapeType.ConcreteRect);
			if (!string.IsNullOrEmpty(text3) && Enum.TryParse<HtSectionShapeType>(text3, ignoreCase: true, out var result))
			{
				shapeType = result;
			}
			if (string.IsNullOrEmpty(text2))
			{
				if (flag && !(valueOrDefault <= 0.0) && valueOrDefault2 > 0.0)
				{
					text2 = $"I{Math.Round(num2)}x{Math.Round(num)}x{Math.Round(valueOrDefault)}x{Math.Round(valueOrDefault2)}";
				}
				else
				{
					text2 = (flag ? $"I{Math.Round(num2)}x{Math.Round(num)}" : $"{Math.Round(num)}x{Math.Round(num2)}");
				}
			}
			double width = num / 1000.0;
			double height = num2 / 1000.0;
			double e = (flag ? 200000000.0 : 30000000.0);
			HtSectionCatalogItem sectionItem = new HtSectionCatalogItem
			{
				SectionName = text2,
				ShapeType = shapeType,
				MaterialKind = (flag ? HtMaterialKind.Steel : HtMaterialKind.Concrete),
				MaterialName = (flag ? "SS400" : "B25"),
				WidthB = num,
				DepthH = num2,
				WebTw = valueOrDefault,
				FlangeTf = valueOrDefault2
			};
			int num3 = 0;
			int num4 = 0;
			string text4;
			if (text4.Contains("col") || text4 == "both")
			{
				foreach (HtColumn column in htFemEngine.Columns)
				{
					if (text == "all" || column.Name.ToLowerInvariant() == text)
					{
						column.Width = width;
						column.Height = height;
						column.B = num;
						column.H = num2;
						column.E = e;
						column.SectionName = text2;
						column.SectionItem = sectionItem;
						num3++;
					}
				}
			}
			if (text4.Contains("beam") || text4 == "both")
			{
				foreach (HtBeam beam in htFemEngine.Beams)
				{
					if (text == "all" || beam.Name.ToLowerInvariant() == text)
					{
						beam.Width = width;
						beam.Height = height;
						beam.E = e;
						beam.SectionName = text2;
						beam.SectionItem = sectionItem;
						num4++;
					}
				}
			}
			htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
			HtAnalysisSession.T20N1I8wc0c();
			string value = (flag ? "Thep hinh (E=200 GPa)" : "Be tong (E=30 GPa)");
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da cap nhat tiet dien sang {text2} [{value}] cho {num3} cot va {num4} dam.",
				["section_name"] = text2,
				["material"] = (flag ? "Steel" : "Concrete"),
				["shape"] = shapeType.ToString(),
				["modified_columns"] = num3,
				["modified_beams"] = num4
			};
			return;
			IL_0023:
			text4 = ((string)obj).ToLowerInvariant();
			if (jobject_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jobject_0.Value<string>("filter");
				if (obj2 != null)
				{
					goto IL_0038;
				}
			}
			obj2 = "all";
			goto IL_0038;
			IL_00a3:
			text3 = (string)obj3;
			if (jobject_0 == null)
			{
				obj4 = null;
			}
			else
			{
				obj4 = jobject_0.Value<string>("section_name");
				if (obj4 != null)
				{
					goto IL_00b2;
				}
			}
			obj4 = string.Empty;
			goto IL_00b2;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_assign_beam_load", "[CU - nen dung fem_assign_frame_loads] Gan tai trong phan bo (kN/m) len cac dam trong mo hinh FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"filter\": { \"type\": \"string\", \"description\": \"Loc theo ten dam, huong 'X', 'Y', hoac 'all', mac dinh 'all'\" },\r\n                    \"wall_load\": { \"type\": \"number\", \"description\": \"Gia tri tai phan bo (kN/m), vi du: 6.0, 8.5\" },\r\n                    \"load_case\": { \"type\": \"string\", \"description\": \"Ten truong hop tai, mac dinh 'WALL'\" },\r\n                    \"coord_sys\": { \"type\": \"string\", \"description\": \"Huong tai: 'gravity_z', 'global_x', 'global_y', mac dinh 'gravity_z'\" },\r\n                    \"replace_mode\": { \"type\": \"string\", \"description\": \"'replace' (mac dinh) hoac 'add'\" }\r\n                },\r\n                \"required\": [\"wall_load\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void ASXCsZV8505(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("filter");
				if (obj != null)
				{
					goto IL_0026;
				}
			}
			else
			{
				obj = null;
			}
			obj = "all";
			goto IL_0026;
			IL_0089:
			object obj2;
			string text = ((string)obj2).Trim().ToLowerInvariant();
			HtFrameLoadCoordSys htFrameLoadCoordSys = FemLoadToolExecutor.Ux7CU9Hg2gq(jobject_0?.Value<string>("coord_sys"));
			string Ct3PWqJpZvc;
			if (jobject_0?["coord_sys"] == null)
			{
				string text2 = Ct3PWqJpZvc.ToUpperInvariant().Replace(" ", "").Replace("_", "");
				if ((!text2.StartsWith("WIND") && !text2.StartsWith("GIO") && !text2.StartsWith("WX") && !text2.StartsWith("WY")) || text2.IndexOf("X", StringComparison.Ordinal) < 0)
				{
					if ((text2.StartsWith("WIND") || text2.StartsWith("GIO") || text2.StartsWith("WX") || text2.StartsWith("WY")) && text2.IndexOf("Y", StringComparison.Ordinal) >= 0)
					{
						htFrameLoadCoordSys = HtFrameLoadCoordSys.GlobalY;
					}
				}
				else
				{
					htFrameLoadCoordSys = HtFrameLoadCoordSys.GlobalX;
				}
			}
			FemLoadToolExecutor.iYoCUHRZkF2("MCP: assign beam load " + Ct3PWqJpZvc);
			FemLoadToolExecutor.lkXCUMOFu8j(htFemEngine, Ct3PWqJpZvc, null, null, out var _, htFrameLoadCoordSys);
			string text3;
			List<HtBeam> list2;
			string SWcPWOc8GF6;
			switch (text3)
			{
			case "all":
				list2 = htFemEngine.Beams.ToList();
				break;
			case "x":
			case "y":
				list2 = htFemEngine.Beams.Where((HtBeam b) => string.Equals(b.Dir, SWcPWOc8GF6, StringComparison.OrdinalIgnoreCase)).ToList();
				break;
			default:
			{
				List<HtBeam> list = htFemEngine.Beams.Where((HtBeam b) => string.Equals(b.Name, SWcPWOc8GF6, StringComparison.OrdinalIgnoreCase) || b.Id.ToString(CultureInfo.InvariantCulture) == SWcPWOc8GF6).ToList();
				list2 = ((list.Count > 0) ? list : htFemEngine.Beams.Where((HtBeam b) => b.Name.IndexOf(SWcPWOc8GF6, StringComparison.OrdinalIgnoreCase) >= 0).ToList());
				break;
			}
			}
			bool flag = Ct3PWqJpZvc.Equals("WALL", StringComparison.OrdinalIgnoreCase) && htFrameLoadCoordSys == HtFrameLoadCoordSys.GravityZ;
			int num = 0;
			double valueOrDefault;
			foreach (HtBeam item in list2)
			{
				if (text != "add")
				{
					item.FrameLoads.RemoveAll((HtFrameLoadAssignment fl) => fl.LoadCase.Equals(Ct3PWqJpZvc, StringComparison.OrdinalIgnoreCase));
					item.CaseLineLoads.Remove(Ct3PWqJpZvc);
				}
				item.FrameLoads.Add(new HtFrameLoadAssignment
				{
					LoadCase = Ct3PWqJpZvc,
					Kind = HtFrameLoadKind.Uniform,
					CoordSys = htFrameLoadCoordSys,
					Q1 = valueOrDefault,
					Q2 = valueOrDefault,
					Dist1 = 0.0,
					Dist2 = 1.0,
					IsRelative = true,
					SourceTag = "MCP"
				});
				double num2 = item.FrameLoads.Where((HtFrameLoadAssignment fl) => fl.LoadCase.Equals(Ct3PWqJpZvc, StringComparison.OrdinalIgnoreCase) && fl.Kind == HtFrameLoadKind.Uniform).Sum((HtFrameLoadAssignment fl) => fl.Q1);
				item.CaseLineLoads[Ct3PWqJpZvc] = num2;
				if (flag)
				{
					item.QWall = num2;
				}
				num++;
			}
			FemLoadToolExecutor.paZCUUrBLbT(htFemEngine);
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da gan tai trong {valueOrDefault} kN/m (case: {Ct3PWqJpZvc}, huong: {htFrameLoadCoordSys}) cho {num} dam.",
				["beams_updated"] = num,
				["wall_load"] = valueOrDefault,
				["load_case"] = Ct3PWqJpZvc,
				["coord_sys"] = htFrameLoadCoordSys.ToString()
			};
			return;
			IL_0067:
			object obj3;
			Ct3PWqJpZvc = ((string)obj3).Trim();
			if (jobject_0 != null)
			{
				obj2 = jobject_0.Value<string>("replace_mode");
				if (obj2 != null)
				{
					goto IL_0089;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "replace";
			goto IL_0089;
			IL_0026:
			SWcPWOc8GF6 = ((string)obj).Trim();
			text3 = SWcPWOc8GF6.ToLowerInvariant();
			valueOrDefault = (jobject_0?.Value<double?>("wall_load")).GetValueOrDefault();
			if (jobject_0 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = jobject_0.Value<string>("load_case");
				if (obj3 != null)
				{
					goto IL_0067;
				}
			}
			obj3 = "WALL";
			goto IL_0067;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_assign_slab_load", "[CU - nen dung fem_assign_area_loads] Gan tai trong dien (SDL, LIVE hoac load_case tuy y tinh bang kN/m2) len cac o san trong mo hinh FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"filter\": { \"type\": \"string\", \"description\": \"Loc theo ten san hoac 'all', mac dinh 'all'\" },\r\n                    \"dead_load\": { \"type\": \"number\", \"description\": \"Tinh tai hoan thien SDL (kN/m2), vi du: 1.5\" },\r\n                    \"live_load\": { \"type\": \"number\", \"description\": \"Hoat tai su dung LL (kN/m2), vi du: 2.0\" },\r\n                    \"load_case\": { \"type\": \"string\", \"description\": \"Truong hop tai tuy y (vi du 'FINISH', 'ROOF_LIVE') kem tham so 'q'\" },\r\n                    \"q\": { \"type\": \"number\", \"description\": \"Cuong do tai dien (kN/m2) cho 'load_case'\" }\r\n                }\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void yRtCsPHvwgo(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("filter");
				if (obj != null)
				{
					goto IL_002a;
				}
			}
			else
			{
				obj = null;
			}
			obj = "all";
			goto IL_002a;
			IL_0083:
			object obj2;
			string text = (string)obj2;
			double? num = jobject_0?.Value<double?>("q");
			FemLoadToolExecutor.iYoCUHRZkF2("MCP: assign slab load");
			double? num2;
			bool bool_;
			if (num2.HasValue)
			{
				FemLoadToolExecutor.lkXCUMOFu8j(htFemEngine, "SDL", "Dead", 0.0, out bool_);
			}
			double? num3;
			if (num3.HasValue)
			{
				FemLoadToolExecutor.lkXCUMOFu8j(htFemEngine, "LIVE", "Live", 0.0, out bool_);
			}
			if (!string.IsNullOrEmpty(text) && num.HasValue)
			{
				FemLoadToolExecutor.lkXCUMOFu8j(htFemEngine, text, null, null, out bool_);
			}
			List<HtSlab> list = htFemEngine.Slabs.Where((HtSlab s) =>
			{
				if (s == null || s.IsPureOpening)
				{
					return false;
				}
				if (!s.HasOpening)
				{
					return true;
				}
				return !(s.Thickness <= 0.001) && !s.Name.StartsWith("OP", StringComparison.OrdinalIgnoreCase);
			}).ToList();
			string text2;
			List<HtSlab> list2;
			string Kv4PW4ia83i;
			if (text2 == "all")
			{
				list2 = list;
			}
			else
			{
				List<HtSlab> list3 = list.Where((HtSlab s) => string.Equals(s.Name, Kv4PW4ia83i, StringComparison.OrdinalIgnoreCase) || s.Id.ToString(CultureInfo.InvariantCulture) == Kv4PW4ia83i).ToList();
				list2 = ((list3.Count > 0) ? list3 : list.Where((HtSlab s) => s.Name.IndexOf(Kv4PW4ia83i, StringComparison.OrdinalIgnoreCase) >= 0).ToList());
			}
			int num4 = 0;
			foreach (HtSlab item in list2)
			{
				if (num2.HasValue)
				{
					item.QDead = num2.Value;
					item.CaseLoads["SDL"] = num2.Value;
					item.CaseLoadDirections["SDL"] = HtFrameLoadCoordSys.GravityZ;
				}
				if (num3.HasValue)
				{
					item.QLive = num3.Value;
					item.CaseLoads["LIVE"] = num3.Value;
					item.CaseLoadDirections["LIVE"] = HtFrameLoadCoordSys.GravityZ;
				}
				if (!string.IsNullOrEmpty(text) && num.HasValue)
				{
					item.CaseLoads[text] = num.Value;
					item.CaseLoadDirections[text] = HtFrameLoadCoordSys.GravityZ;
				}
				num4++;
			}
			FemLoadToolExecutor.paZCUUrBLbT(htFemEngine);
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da cap nhat tai trong san cho {num4} o san.",
				["slabs_updated"] = num4
			};
			return;
			IL_002a:
			Kv4PW4ia83i = ((string)obj).Trim();
			text2 = Kv4PW4ia83i.ToLowerInvariant();
			num2 = jobject_0?.Value<double?>("dead_load");
			num3 = jobject_0?.Value<double?>("live_load");
			if (jobject_0 != null)
			{
				string? text3 = jobject_0.Value<string>("load_case");
				if (text3 == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = text3.Trim();
					if (obj2 != null)
					{
						goto IL_0083;
					}
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = string.Empty;
			goto IL_0083;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_sync_from_revit", "Trich xuat va dong bo toan bo mo hinh ket cau Revit hien hanh (Cot, Dam, San, Tai trong, Tang) vao cong cu FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {}\r\n            }", RequiresTransaction = false)]
	public void sIaCsR7yyAZ(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
			if (uIDocument == null)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong tim thay UIDocument Revit dang mo.";
				return;
			}
			HTAnalysisViewModel activeInstance = HTAnalysisViewModel.ActiveInstance;
			string string_;
			if (activeInstance != null)
			{
				activeInstance.CuFNp1a1V52(uIDocument);
				htFemEngine = activeInstance.Engine;
				mcpToolResult_0.Success = htFemEngine.Columns.Count > 0 || htFemEngine.Beams.Count > 0 || htFemEngine.Slabs.Count > 0;
				mcpToolResult_0.Data = new JObject
				{
					["message"] = $"Da dong bo mo hinh tu Revit thanh cong: {htFemEngine.Levels.Count} tang, {htFemEngine.Columns.Count} cot, {htFemEngine.Beams.Count} dam, {htFemEngine.Slabs.Count} san.",
					["levels_count"] = htFemEngine.Levels.Count,
					["columns_count"] = htFemEngine.Columns.Count,
					["beams_count"] = htFemEngine.Beams.Count,
					["slabs_count"] = htFemEngine.Slabs.Count,
					["status"] = activeInstance.StatusMessage
				};
				if (!mcpToolResult_0.Success)
				{
					mcpToolResult_0.Error = "Khong tim thay cau kien ket cau nao trong Revit: " + activeInstance.StatusMessage;
				}
			}
			else if (new RevitFemModelReader().rrLN4Qq8uRp(uIDocument, htFemEngine, out string_))
			{
				HtAnalysisSession.T20N1I8wc0c();
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["message"] = $"Da dong bo mo hinh tu Revit thanh cong: {htFemEngine.Levels.Count} tang, {htFemEngine.Columns.Count} cot, {htFemEngine.Beams.Count} dam, {htFemEngine.Slabs.Count} san.",
					["levels_count"] = htFemEngine.Levels.Count,
					["columns_count"] = htFemEngine.Columns.Count,
					["beams_count"] = htFemEngine.Beams.Count,
					["slabs_count"] = htFemEngine.Slabs.Count,
					["status"] = string_
				};
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Dong bo tu Revit that bai: " + string_;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_clear_model", "Xoa trang mo hinh FEM 3D de ve lai tu dau hoac khoi tao luoi truc rong.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"stories\": { \"type\": \"integer\", \"description\": \"So tang khoi tao, mac dinh 2\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void JLoCsJvdqVt(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			int num = jobject_0?.Value<int?>("stories") ?? 2;
			htFemEngine.I6yN56wk26Q(num);
			HtAnalysisSession.T20N1I8wc0c();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da xoa trang mo hinh FEM 3D va khoi tao luoi trong voi {num} tang.",
				["stories"] = num
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_open_tool", "Mo cua so giao dien 3D FEM HT-Analysis tren man hinh Revit.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {}\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void sUKCsDa410y(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.o34N1Sw9EPX(uiapplication_0);
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject { ["message"] = "Da mo cua so 3D FEM HT-Analysis thanh cong." };
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_open_window", "Mo cua so giao dien truc quan 3D FEM HT-Analysis tren man hinh Revit.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {}\r\n            }", RequiresTransaction = false)]
	public void kECCsb5JtoH(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		sUKCsDa410y(jobject_0, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("fem_check_window", "Kiem tra xem cua so 3D FEM HT-Analysis co dang mo tren man hinh hay khong.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {}\r\n            }", RequiresTransaction = false)]
	public void plvCsvk1U9L(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			bool isVisualActive = HtAnalysisSession.IsVisualActive;
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["is_window_open"] = isVisualActive,
				["message"] = ((!isVisualActive) ? "Cua so 3D FEM HT-Analysis chua mo." : "Cua so 3D FEM HT-Analysis dang mo.")
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_init_model", "[CU - nen dung fem_build_model] Khoi tao mo hinh FEM 3D moi voi so tang, chieu cao tang va kich thuoc mat bang ban dau.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"stories\": { \"type\": \"integer\", \"description\": \"So tang cua toa nha, vi du: 3, 5\" },\r\n                    \"story_height\": { \"type\": \"number\", \"description\": \"Chieu cao moi tang (m), mac dinh 3.6\" },\r\n                    \"width\": { \"type\": \"number\", \"description\": \"Be rong nha (m), vi du: 6.0\" },\r\n                    \"length\": { \"type\": \"number\", \"description\": \"Chieu dai nha (m), vi du: 18.0\" }\r\n                },\r\n                \"required\": [\"stories\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void g01CsBpn7bs(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			int num = jobject_0?.Value<int?>("stories") ?? 3;
			double num2 = jobject_0?.Value<double?>("story_height") ?? 3.6;
			double num3 = jobject_0?.Value<double?>("width") ?? 6.0;
			double num4 = jobject_0?.Value<double?>("length") ?? 18.0;
			htFemEngine.bfmN5QqGmTR(num3, num4, num, num2);
			HtAnalysisSession.T20N1I8wc0c();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da khoi tao mo hinh FEM 3D: {num} tang (h={num2}m), mat bang {num3}x{num4}m.",
				["stories"] = num,
				["width"] = num3,
				["length"] = num4
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_define_grids_and_levels", "Dinh nghia he truc luoi (X, Y) va cac cao do tang (Levels) cho mo hinh FEM 3D (don vi met).", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"grid_x\": { \r\n                        \"type\": \"array\", \r\n                        \"items\": { \"type\": \"number\" },\r\n                        \"description\": \"Danh sach toa do luoi truc X (m), vi du: [0, 4, 8, 12]\" \r\n                    },\r\n                    \"grid_y\": { \r\n                        \"type\": \"array\", \r\n                        \"items\": { \"type\": \"number\" },\r\n                        \"description\": \"Danh sach toa do luoi truc Y (m), vi du: [0, 5, 10]\" \r\n                    },\r\n                    \"levels\": { \r\n                        \"type\": \"array\", \r\n                        \"items\": { \"type\": \"number\" },\r\n                        \"description\": \"Danh sach cao do cac tang (m), vi du: [0.0, 3.6, 7.2, 10.8]\" \r\n                    },\r\n                    \"grid_x_names\": {\r\n                        \"type\": \"array\",\r\n                        \"items\": { \"type\": \"string\" },\r\n                        \"description\": \"Ten tuy chon cho cac truc X (mac dinh '1', '2', '3'...)\"\r\n                    },\r\n                    \"grid_y_names\": {\r\n                        \"type\": \"array\",\r\n                        \"items\": { \"type\": \"string\" },\r\n                        \"description\": \"Ten tuy chon cho cac truc Y (mac dinh 'A', 'B', 'C'...)\"\r\n                    },\r\n                    \"level_names\": {\r\n                        \"type\": \"array\",\r\n                        \"items\": { \"type\": \"string\" },\r\n                        \"description\": \"Ten tuy chon cho cac tang (mac dinh 'Mong', 'Tang 1', 'Tang 2'...)\"\r\n                    }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void cZWCsGoZok8(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			JArray obj = jobject_0?["grid_x"] as JArray;
			List<double> list = ((obj == null) ? null : obj.Select((JToken v) => v.Value<double>()).ToList());
			JArray obj2 = jobject_0?["grid_y"] as JArray;
			List<double> list2 = ((obj2 == null) ? null : obj2.Select((JToken v) => v.Value<double>()).ToList());
			JArray obj3 = jobject_0?["levels"] as JArray;
			List<double> list3 = ((obj3 != null) ? obj3.Select((JToken v) => v.Value<double>()).ToList() : null);
			JArray obj4 = jobject_0?["grid_x_names"] as JArray;
			List<string> ilist_ = ((obj4 != null) ? obj4.Select((JToken v) => v.ToString().Trim()).ToList() : null);
			JArray obj5 = jobject_0?["grid_y_names"] as JArray;
			List<string> ilist_2 = ((obj5 != null) ? obj5.Select((JToken v) => v.ToString().Trim()).ToList() : null);
			JArray obj6 = jobject_0?["level_names"] as JArray;
			List<string> levelNames = ((obj6 != null) ? obj6.Select((JToken v) => v.ToString().Trim()).ToList() : null);
			if (list == null || list.Count <= 0 || !(list.Max() - list.Min() > 500.0))
			{
				if (list2 == null || list2.Count <= 0 || !(list2.Max() - list2.Min() > 500.0))
				{
					if (list3 == null || list3.Count <= 0 || !(list3.Max() - list3.Min() > 1000.0))
					{
						FemLoadToolExecutor.iYoCUHRZkF2("MCP: define grids and levels");
						FemGridHelper.U5oNSsfjV9g(htFemEngine, list, list2, list3, ilist_, ilist_2, levelNames);
						FemLoadToolExecutor.Pk9CUeqwt4H(htFemEngine);
						HtAnalysisSession.T20N1I8wc0c();
						int count = FemGridHelper.A8sNydk7Ufo(htFemEngine).Count;
						int count2 = FemGridHelper.VaJNypTGPlx(htFemEngine).Count;
						int count3 = htFemEngine.Levels.Count;
						mcpToolResult_0.Success = true;
						mcpToolResult_0.Data = new JObject
						{
							["message"] = $"Da thiet lap he luoi va tang: {count} truc X, {count2} truc Y, va {count3} tang.",
							["grids_x_count"] = count,
							["grids_y_count"] = count2,
							["levels_count"] = count3,
							["grids_x"] = new JArray(from g in FemGridHelper.A8sNydk7Ufo(htFemEngine)
								select $"{g.Name} ({g.X1:0.###}m)"),
							["grids_y"] = new JArray(from g in FemGridHelper.VaJNypTGPlx(htFemEngine)
								select $"{g.Name} ({g.Y1:0.###}m)"),
							["levels"] = new JArray(from l in FemGridHelper.wZVNSLFFZ1x(htFemEngine)
								select $"{l.Name} ({l.Elevation:0.###}m)")
						};
					}
					else
					{
						mcpToolResult_0.Success = false;
						mcpToolResult_0.Error = "levels co ve dang nhap theo mm - don vi cao do la met (m).";
					}
				}
				else
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "grid_y co ve dang nhap theo mm - don vi toa do la met (m).";
				}
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "grid_x co ve dang nhap theo mm - don vi toa do la met (m).";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_add_grid_line", "Them mot duong luoi truc (toa do X hoac Y, don vi met) vao mo hinh FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"direction\": { \"type\": \"string\", \"enum\": [\"X\", \"Y\"], \"description\": \"Toa do truc can dinh nghia: 'X' (truc X = coord, chay doc Y, vi du truc '1','2') hoac 'Y' (truc Y = coord, chay doc X, vi du truc 'A','B')\" },\r\n                    \"name\": { \"type\": \"string\", \"description\": \"Ten truc, vi du: '1', '2', 'A', 'B'\" },\r\n                    \"coord\": { \"type\": \"number\", \"description\": \"Toa do truc (m), vi du: 4.5\" }\r\n                },\r\n                \"required\": [\"direction\", \"name\", \"coord\"]\r\n            }", RequiresTransaction = false)]
	public void e4hCshBv9M9(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("direction");
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = "X";
			goto IL_001b;
			IL_0036:
			object obj2;
			string FcCPWk44CGB = ((string)obj2).Trim();
			double valueOrDefault = (jobject_0?.Value<double?>("coord")).GetValueOrDefault();
			FemLoadToolExecutor.iYoCUHRZkF2("MCP: add grid line " + FcCPWk44CGB);
			htFemEngine.Grids.RemoveAll((HtGridLine g) => string.Equals(g.Name, FcCPWk44CGB, StringComparison.OrdinalIgnoreCase));
			List<HtGridLine> list = FemGridHelper.A8sNydk7Ufo(htFemEngine);
			List<HtGridLine> list2 = FemGridHelper.VaJNypTGPlx(htFemEngine);
			double x = ((list.Count <= 0) ? 0.0 : (list.Min((HtGridLine g) => g.X1) - 1.0));
			double x2 = ((list.Count <= 0) ? 30.0 : (list.Max((HtGridLine g) => g.X1) + 1.0));
			double y = ((list2.Count <= 0) ? 0.0 : (list2.Min((HtGridLine g) => g.Y1) - 1.0));
			double y2 = ((list2.Count <= 0) ? 30.0 : (list2.Max((HtGridLine g) => g.Y1) + 1.0));
			int id = ((htFemEngine.Grids.Count <= 0) ? 1 : (htFemEngine.Grids.Max((HtGridLine g) => g.Id) + 1));
			string text;
			if (text == "X")
			{
				htFemEngine.Grids.Add(new HtGridLine
				{
					Id = id,
					Name = FcCPWk44CGB,
					X1 = valueOrDefault,
					X2 = valueOrDefault,
					Y1 = y,
					Y2 = y2,
					Direction = "Y"
				});
			}
			else
			{
				htFemEngine.Grids.Add(new HtGridLine
				{
					Id = id,
					Name = FcCPWk44CGB,
					X1 = x,
					X2 = x2,
					Y1 = valueOrDefault,
					Y2 = valueOrDefault,
					Direction = "X"
				});
			}
			HtAnalysisSession.T20N1I8wc0c();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject { ["message"] = $"Da them truc {FcCPWk44CGB} ({text} = {valueOrDefault}m) thanh cong." };
			return;
			IL_001b:
			text = ((string)obj).Trim().ToUpperInvariant();
			if (jobject_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jobject_0.Value<string>("name");
				if (obj2 != null)
				{
					goto IL_0036;
				}
			}
			obj2 = "Grid";
			goto IL_0036;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_delete_grid_line", "Xoa mot duong luoi truc khoi mo hinh FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"direction\": { \"type\": \"string\", \"enum\": [\"X\", \"Y\"], \"description\": \"Tuy chon loc theo truc toa do 'X' hoac 'Y'\" },\r\n                    \"name\": { \"type\": \"string\", \"description\": \"Ten truc can xoa, vi du: '1', 'A'\" }\r\n                },\r\n                \"required\": [\"name\"]\r\n            }", RequiresTransaction = false)]
	public void L1UCsw1CstK(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			string text = jobject_0?.Value<string>("direction")?.Trim();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("name");
				if (obj != null)
				{
					goto IL_0042;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_0042;
			IL_0042:
			string M80PWYIj3wT = ((string)obj).Trim();
			FemLoadToolExecutor.iYoCUHRZkF2("MCP: delete grid line " + M80PWYIj3wT);
			int num;
			if (string.IsNullOrEmpty(text))
			{
				num = htFemEngine.Grids.RemoveAll((HtGridLine g) => string.Equals(g.Name, M80PWYIj3wT, StringComparison.OrdinalIgnoreCase));
			}
			else
			{
				string Qk6PWp1ELI6 = text.ToUpperInvariant();
				num = htFemEngine.Grids.RemoveAll((HtGridLine g) =>
				{
					if (!string.Equals(g.Name, M80PWYIj3wT, StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
					return (Qk6PWp1ELI6 == "X" && FemGridHelper.aL5NyFijIPR(g)) || (Qk6PWp1ELI6 == "Y" && FemGridHelper.QIhNyYfuVLW(g));
				});
				if (num == 0)
				{
					num = htFemEngine.Grids.RemoveAll((HtGridLine g) => string.Equals(g.Name, M80PWYIj3wT, StringComparison.OrdinalIgnoreCase));
				}
			}
			HtAnalysisSession.T20N1I8wc0c();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = ((num <= 0) ? ("Khong tim thay truc " + M80PWYIj3wT + " de xoa.") : ("Da xoa truc " + M80PWYIj3wT + ".")),
				["deleted_count"] = num
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_add_level", "Them mot tang moi vao mo hinh FEM 3D theo ten va cao do.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"name\": { \"type\": \"string\", \"description\": \"Ten tang, vi du: 'Tang 4', 'Mai'\" },\r\n                    \"elevation\": { \"type\": \"number\", \"description\": \"Cao do tang (m), vi du: 14.4\" },\r\n                    \"story_index\": { \"type\": \"integer\", \"description\": \"Chi so tang, mac dinh tu dong tinh\" }\r\n                },\r\n                \"required\": [\"name\", \"elevation\"]\r\n            }", RequiresTransaction = false)]
	public void b9sCsQbZhMW(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("name");
				if (obj != null)
				{
					goto IL_0012;
				}
			}
			obj = "New Level";
			goto IL_0012;
			IL_0012:
			string text = (string)obj;
			double num = jobject_0?.Value<double?>("elevation") ?? 3.6;
			int storyIndex = jobject_0?.Value<int?>("story_index") ?? htFemEngine.Levels.Count;
			HtLevel htLevel = new HtLevel
			{
				Id = htFemEngine.Levels.Count + 1,
				StoryIndex = storyIndex,
				Name = text,
				Elevation = num,
				DisplayElevation = num
			};
			htFemEngine.Levels.Add(htLevel);
			HtAnalysisSession.T20N1I8wc0c();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da them tang {text} tai cao do +{num:F2}m.",
				["level_id"] = htLevel.Id
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_delete_level", "Xoa mot tang khoi mo hinh FEM 3D theo ten hoac cao do.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"name\": { \"type\": \"string\", \"description\": \"Ten tang can xoa\" }\r\n                },\r\n                \"required\": [\"name\"]\r\n            }", RequiresTransaction = false)]
	public void Xv0Cs6iQXw2(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("name");
				if (obj != null)
				{
					goto IL_0025;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_0025;
			IL_0025:
			string UTYP8VfPNuU = (string)obj;
			int num = htFemEngine.Levels.RemoveAll((HtLevel l) => l.Name.Equals(UTYP8VfPNuU, StringComparison.OrdinalIgnoreCase));
			HtAnalysisSession.T20N1I8wc0c();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject { ["message"] = ((num > 0) ? ("Da xoa tang " + UTYP8VfPNuU + ".") : ("Khong tim thay tang " + UTYP8VfPNuU + ".")) };
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_add_polygon_slab", "[CU - nen dung fem_add_slabs] Them mot o san da giac vao mo hinh FEM 3D theo toa do danh sach cac dinh [ [x1, y1], [x2, y2], ... ].", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"points\": {\r\n                        \"type\": \"array\",\r\n                        \"items\": {\r\n                            \"type\": \"array\",\r\n                            \"items\": { \"type\": \"number\" }\r\n                        },\r\n                        \"description\": \"Danh sach dinh da giac [[x1, y1], [x2, y2], [x3, y3], ...], vi du: [[0, 0], [5, 0], [5, 4], [0, 4]]\"\r\n                    },\r\n                    \"thickness\": { \"type\": \"number\", \"description\": \"Be day san (mm hoac m, vi du 120 hoac 0.12)\" },\r\n                    \"material\": { \"type\": \"string\", \"description\": \"Mac be tong san: B15, B20, B25, B30, B35, B40 (mac dinh B25)\" },\r\n                    \"story\": { \"type\": \"integer\", \"description\": \"Chi so tang, mac dinh 1\" },\r\n                    \"dead_load\": { \"type\": \"number\", \"description\": \"Tinh tai SDL (kN/m2), vi du 1.5\" },\r\n                    \"live_load\": { \"type\": \"number\", \"description\": \"Hoat tai su dung (kN/m2), vi du 2.0\" }\r\n                },\r\n                \"required\": [\"points\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void KYdCsrFeOWe(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			if (jobject_0?["points"] is JArray { Count: >=3 } jArray)
			{
				int int_ = jobject_0?.Value<int?>("story") ?? 1;
				double value = jobject_0?.Value<double?>("dead_load") ?? 1.3;
				double value2 = jobject_0?.Value<double?>("live_load") ?? 1.5;
				List<HtVec> list = new List<HtVec>();
				foreach (JToken item in jArray)
				{
					if (item is JArray { Count: >=2 } jArray2)
					{
						list.Add(new HtVec(jArray2[0].Value<double>(), jArray2[1].Value<double>()));
					}
				}
				HtSectionCatalogItem htSectionCatalogItem = PSvCsjnYhXV(htFemEngine, jobject_0, 120.0, out var string_);
				if (htSectionCatalogItem != null)
				{
					FemModelEditResult femModelEditResult = FemModelEditHelper.q9YNyQqpJMp(htFemEngine, list, int_, htSectionCatalogItem, value, value2);
					if (qTYCsNuo8m6(femModelEditResult, mcpToolResult_0))
					{
						HtSlab htSlab = femModelEditResult.Slabs[0];
						htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
						HtAnalysisSession.T20N1I8wc0c();
						mcpToolResult_0.Success = true;
						mcpToolResult_0.Data = new JObject
						{
							["message"] = $"Da them o san da giac {htSlab.Name} voi {list.Count} dinh, tiet dien {htSectionCatalogItem.DisplayWithMaterial}.",
							["slab_id"] = htSlab.Id,
							["name"] = htSlab.Name,
							["section"] = htSectionCatalogItem.SectionName,
							["material"] = htSectionCatalogItem.MaterialName
						};
					}
				}
				else
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = string_;
				}
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "San da giac can it nhat 3 dinh.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_add_slab_opening", "[CU - nen dung fem_add_openings] Them lo mo xuyen san (opening) vao mot o san trong mo hinh FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"slab_name\": { \"type\": \"string\", \"description\": \"Ten hoac ID chinh xac cua o san can duc lo mo, vi du: 'S1'\" },\r\n                    \"x1\": { \"type\": \"number\", \"description\": \"Toa do X goc 1 cua lo mo (m)\" },\r\n                    \"y1\": { \"type\": \"number\", \"description\": \"Toa do Y goc 1 cua lo mo (m)\" },\r\n                    \"x2\": { \"type\": \"number\", \"description\": \"Toa do X goc 2 cua lo mo (m)\" },\r\n                    \"y2\": { \"type\": \"number\", \"description\": \"Toa do Y goc 2 cua lo mo (m)\" }\r\n                },\r\n                \"required\": [\"x1\", \"y1\", \"x2\", \"y2\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void xORCsXigud5(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("slab_name");
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = string.Empty;
			goto IL_001b;
			IL_001b:
			string RAFP8HkNjwD = ((string)obj).Trim();
			double valueOrDefault = (jobject_0?.Value<double?>("x1")).GetValueOrDefault();
			double valueOrDefault2 = (jobject_0?.Value<double?>("y1")).GetValueOrDefault();
			double num = jobject_0?.Value<double?>("x2") ?? 1.0;
			double num2 = jobject_0?.Value<double?>("y2") ?? 1.0;
			double num3 = Math.Min(valueOrDefault, num);
			double num4 = Math.Max(valueOrDefault, num);
			double num5 = Math.Min(valueOrDefault2, num2);
			double num6 = Math.Max(valueOrDefault2, num2);
			double lQxP8UNZH1h = 0.5 * (num3 + num4);
			double o5QP8LEdHN1 = 0.5 * (num5 + num6);
			List<HtSlab> source = htFemEngine.Slabs.Where((HtSlab s) => s != null && !s.IsPureOpening && !(s.Thickness <= 0.001) && !s.Name.StartsWith("OP", StringComparison.OrdinalIgnoreCase)).ToList();
			HtSlab htSlab = null;
			if (string.IsNullOrEmpty(RAFP8HkNjwD))
			{
				htSlab = source.FirstOrDefault((HtSlab s) =>
				{
					double num7 = ((s.Boundary != null && s.Boundary.Count >= 3) ? s.Boundary.Min((HtVec p) => p.X) : Math.Min(s.X1, s.X2));
					double num8 = ((s.Boundary != null && s.Boundary.Count >= 3) ? s.Boundary.Max((HtVec p) => p.X) : Math.Max(s.X1, s.X2));
					double num9 = ((s.Boundary != null && s.Boundary.Count >= 3) ? s.Boundary.Min((HtVec p) => p.Y) : Math.Min(s.Y1, s.Y2));
					double num10 = ((s.Boundary == null || s.Boundary.Count < 3) ? Math.Max(s.Y1, s.Y2) : s.Boundary.Max((HtVec p) => p.Y));
					return !(lQxP8UNZH1h < num7 - 0.05) && lQxP8UNZH1h <= num8 + 0.05 && o5QP8LEdHN1 >= num9 - 0.05 && o5QP8LEdHN1 <= num10 + 0.05;
				}) ?? source.FirstOrDefault();
			}
			else
			{
				htSlab = source.FirstOrDefault((HtSlab s) => string.Equals(s.Name, RAFP8HkNjwD, StringComparison.OrdinalIgnoreCase) || s.Id.ToString(CultureInfo.InvariantCulture) == RAFP8HkNjwD);
				if (htSlab == null)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong tim thay o san '" + RAFP8HkNjwD + "'. Cac o san hien co: " + string.Join(", ", source.Select((HtSlab s) => s.Name));
					return;
				}
			}
			if (htSlab != null)
			{
				FemLoadToolExecutor.iYoCUHRZkF2("MCP: add slab opening");
				List<HtVec> item = new List<HtVec>
				{
					new HtVec(num3, num5),
					new HtVec(num4, num5),
					new HtVec(num4, num6),
					new HtVec(num3, num6)
				};
				htSlab.Holes.Add(item);
				htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
				HtAnalysisSession.T20N1I8wc0c();
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["message"] = $"Da them lo mo kich thuoc {Math.Abs(num - valueOrDefault):F2}x{Math.Abs(num2 - valueOrDefault2):F2}m vao o san {htSlab.Name}.",
					["slab_name"] = htSlab.Name,
					["holes_count"] = htSlab.Holes.Count
				};
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong tim thay o san phu hop de duc lo mo.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_add_none_area", "Them mot tam ao khong do cung (Dummy / None Area) phuc vu truyen tai dien tich deu hoac tai gio vuong goc mat mai/vach ve khung dam (One-Way hoac Two-Way).", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"name\": { \"type\": \"string\", \"description\": \"Ten tam ao tuy chon\" },\r\n                    \"boundary\": {\r\n                        \"type\": \"array\",\r\n                        \"items\": {\r\n                            \"type\": \"array\",\r\n                            \"items\": { \"type\": \"number\" }\r\n                        },\r\n                        \"description\": \"Toa do cac dinh 3D cua tam ao: [[x1, y1, z1], [x2, y2, z2], ...]\"\r\n                    },\r\n                    \"distribution_type\": { \"type\": \"string\", \"enum\": [\"OneWay\", \"TwoWay\"], \"description\": \"Loai truyen tai: 'OneWay' hoac 'TwoWay', mac dinh 'OneWay'\" },\r\n                    \"one_way_direction\": {\r\n                        \"type\": \"array\",\r\n                        \"items\": { \"type\": \"number\" },\r\n                        \"description\": \"Vector huong truyen tai One-Way [dx, dy, dz], mac dinh [1, 0, 0]\"\r\n                    },\r\n                    \"is_normal_load\": { \"type\": \"boolean\", \"description\": \"true: tai vuong goc mat tam (gio mai/vach); false: theo phuong trong luc -Z\" },\r\n                    \"dead_load\": { \"type\": \"number\", \"description\": \"Tinh tai SDL tren tam ao (kN/m2)\" },\r\n                    \"live_load\": { \"type\": \"number\", \"description\": \"Hoat tai LIVE tren tam ao (kN/m2)\" },\r\n                    \"case_loads\": {\r\n                        \"type\": \"object\",\r\n                        \"properties\": {\r\n                            \"DEAD\": { \"type\": \"number\" },\r\n                            \"SDL\": { \"type\": \"number\" },\r\n                            \"WALL\": { \"type\": \"number\" },\r\n                            \"LIVE\": { \"type\": \"number\" },\r\n                            \"ROOF_LIVE\": { \"type\": \"number\" },\r\n                            \"WindX+\": { \"type\": \"number\" },\r\n                            \"WindX-\": { \"type\": \"number\" },\r\n                            \"WindY+\": { \"type\": \"number\" },\r\n                            \"WindY-\": { \"type\": \"number\" }\r\n                        },\r\n                        \"additionalProperties\": { \"type\": \"number\" },\r\n                        \"description\": \"Bang tai trong theo bat ky Load Case nao (kN/m2), vi du: {'WindX+': 0.85, 'ROOF_LIVE': 0.3}\"\r\n                    },\r\n                    \"items_list\": {\r\n                        \"type\": \"array\",\r\n                        \"items\": {\r\n                            \"type\": \"object\",\r\n                            \"properties\": {\r\n                                \"load_case\": { \"type\": \"string\", \"description\": \"Ten Load Case\" },\r\n                                \"value\": { \"type\": \"number\", \"description\": \"Cuong do tai (kN/m2)\" }\r\n                            },\r\n                            \"required\": [\"load_case\", \"value\"]\r\n                        },\r\n                        \"description\": \"Danh sach [{ load_case, value }] thay the cho case_loads khi dat ten Load Case tuy y\"\r\n                    }\r\n                },\r\n                \"required\": [\"boundary\"]\r\n            }", RequiresTransaction = false)]
	public void up2Cs0Lgbya(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine KX1P8CdLCj9 = HtAnalysisSession.IowN12jq6hx();
			if (!(jobject_0?["boundary"] is JArray { Count: >=3 } jArray))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Tam ao can it nhat 3 dinh.";
				return;
			}
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("distribution_type");
				if (obj != null)
				{
					goto IL_0106;
				}
			}
			obj = "OneWay";
			goto IL_0106;
			IL_0106:
			string text = ((string)obj).Trim();
			double valueOrDefault = (jobject_0?.Value<double?>("dead_load")).GetValueOrDefault();
			double valueOrDefault2 = (jobject_0?.Value<double?>("live_load")).GetValueOrDefault();
			bool? qYjP8e67f2v = jobject_0?.Value<bool?>("is_normal_load");
			List<HtVec> list = new List<HtVec>();
			foreach (JToken item in jArray)
			{
				if (item is JArray { Count: >=2 } jArray2)
				{
					double x = jArray2[0].Value<double>();
					double y = jArray2[1].Value<double>();
					double z = ((jArray2.Count < 3) ? 0.0 : jArray2[2].Value<double>());
					list.Add(new HtVec(x, y, z));
				}
			}
			HtVec oneWayDirection = new HtVec(1.0, 0.0);
			if (jobject_0?["one_way_direction"] is JArray { Count: >=2 } jArray3)
			{
				double x2 = jArray3[0].Value<double>();
				double y2 = jArray3[1].Value<double>();
				double z2 = ((jArray3.Count >= 3) ? jArray3[2].Value<double>() : 0.0);
				HtVec htVec = new HtVec(x2, y2, z2);
				if (htVec.Length > 1E-06)
				{
					oneWayDirection = htVec.Unit();
				}
			}
			FemLoadToolExecutor.iYoCUHRZkF2("MCP: add none area");
			int num = ((KX1P8CdLCj9.NoneAreas.Count <= 0) ? 1 : (KX1P8CdLCj9.NoneAreas.Max((FemLoadArea femLoadArea2) => femLoadArea2.Id) + 1));
			object obj2;
			if (jobject_0 != null)
			{
				string? text2 = jobject_0.Value<string>("name");
				if (text2 == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = text2.Trim();
					if (obj2 != null)
					{
						goto IL_02ae;
					}
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = string.Empty;
			goto IL_02ae;
			IL_02ae:
			string text3 = (string)obj2;
			FemLoadArea GvKP8i5ZJ7f = new FemLoadArea
			{
				Id = num,
				Name = (string.IsNullOrEmpty(text3) ? $"NoneArea_{num}" : text3),
				Boundary = list,
				DistributionType = text,
				OneWayDirection = oneWayDirection,
				IsNormalLoad = (qYjP8e67f2v == true)
			};
			bool bool_;
			if (!(Math.Abs(valueOrDefault) <= 1E-09))
			{
				FemLoadToolExecutor.lkXCUMOFu8j(KX1P8CdLCj9, "SDL", "Dead", 0.0, out bool_);
				GvKP8i5ZJ7f.CaseLoads["SDL"] = valueOrDefault;
			}
			if (Math.Abs(valueOrDefault2) > 1E-09)
			{
				FemLoadToolExecutor.lkXCUMOFu8j(KX1P8CdLCj9, "LIVE", "Live", 0.0, out bool_);
				GvKP8i5ZJ7f.CaseLoads["LIVE"] = valueOrDefault2;
			}
			if (jobject_0?["case_loads"] is JObject jObject)
			{
				foreach (JProperty item2 in jObject.Properties())
				{
					if (item2.Value != null && item2.Value.Type != JTokenType.Null)
					{
						toFCHx5Jq5L(item2.Name, item2.Value.Value<double>());
					}
				}
			}
			JArray jArray4 = (jobject_0?["items_list"] as JArray) ?? (jobject_0?["case_loads"] as JArray);
			if (jArray4 != null)
			{
				foreach (JToken item3 in jArray4)
				{
					if (item3 is JObject jObject2)
					{
						string? object_ = jObject2.Value<string>("load_case") ?? jObject2.Value<string>("name");
						double double_ = jObject2.Value<double?>("value") ?? jObject2.Value<double?>("q").GetValueOrDefault();
						toFCHx5Jq5L(object_, double_);
					}
				}
			}
			KX1P8CdLCj9.NoneAreas.Add(GvKP8i5ZJ7f);
			FemLoadToolExecutor.paZCUUrBLbT(KX1P8CdLCj9);
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da them tam ao {GvKP8i5ZJ7f.Name} ({text}, IsNormal={GvKP8i5ZJ7f.IsNormalLoad}) voi {GvKP8i5ZJ7f.CaseLoads.Count} truong hop tai.",
				["none_area_id"] = num,
				["name"] = GvKP8i5ZJ7f.Name,
				["area_m2"] = Math.Round(GvKP8i5ZJ7f.GLaNGwgkphO(), 3)
			};
			void toFCHx5Jq5L(object? obj3, double value)
			{
				string text4 = ((string)(obj3 ?? string.Empty)).Trim();
				if (text4.Length != 0 && Math.Abs(value) >= 1E-12)
				{
					FemLoadToolExecutor.lkXCUMOFu8j(KX1P8CdLCj9, text4, null, null, out var _);
					GvKP8i5ZJ7f.CaseLoads[text4] = value;
					if (!qYjP8e67f2v.HasValue && (text4.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 || text4.IndexOf("Gio", StringComparison.OrdinalIgnoreCase) >= 0))
					{
						GvKP8i5ZJ7f.IsNormalLoad = true;
					}
				}
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_delete_element", "[CU - nen dung fem_delete_elements; filter khop CHINH XAC ten hoac Id] Xoa mot phan tu (Cot, Dam, San) khoi mo hinh FEM 3D theo loai va ID hoac Ten.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"element_type\": { \"type\": \"string\", \"description\": \"Loai phan tu: 'column' (cot), 'beam' (dam), 'slab' (san)\" },\r\n                    \"filter\": { \"type\": \"string\", \"description\": \"Ten hoac ID cua phan tu can xoa, vi du: 'C_1', 'B_2', 'Slab_1'\" }\r\n                },\r\n                \"required\": [\"element_type\", \"filter\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void pMaCs2E4fwP(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("element_type");
				if (obj != null)
				{
					goto IL_001a;
				}
			}
			obj = "";
			goto IL_001a;
			IL_002f:
			object obj2;
			string gt6P8xuc9j7 = ((string)obj2).ToLowerInvariant();
			int num = 0;
			string text;
			if (!text.Contains("col"))
			{
				if (text.Contains("beam"))
				{
					num = htFemEngine.Beams.RemoveAll((HtBeam b) => string.Equals(b.Name, gt6P8xuc9j7, StringComparison.OrdinalIgnoreCase) || b.Id.ToString() == gt6P8xuc9j7);
				}
				else if (text.Contains("slab"))
				{
					num = htFemEngine.Slabs.RemoveAll((HtSlab s) => string.Equals(s.Name, gt6P8xuc9j7, StringComparison.OrdinalIgnoreCase) || s.Id.ToString() == gt6P8xuc9j7);
				}
			}
			else
			{
				num = htFemEngine.Columns.RemoveAll((HtColumn c) => string.Equals(c.Name, gt6P8xuc9j7, StringComparison.OrdinalIgnoreCase) || c.Id.ToString() == gt6P8xuc9j7);
			}
			htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
			HtAnalysisSession.T20N1I8wc0c();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da xoa {num} phan tu {text} ({gt6P8xuc9j7}).",
				["deleted_count"] = num
			};
			return;
			IL_001a:
			text = ((string)obj).ToLowerInvariant();
			if (jobject_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jobject_0.Value<string>("filter");
				if (obj2 != null)
				{
					goto IL_002f;
				}
			}
			obj2 = "";
			goto IL_002f;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_set_mesh_options", "Cau hinh kich thuoc chia luoi phan tu huu han (Automesh) cho cac o san trong FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"mesh_size\": { \"type\": \"number\", \"description\": \"Kich thuoc o luoi (m), vi du: 0.5 hoac 1.0\" }\r\n                },\r\n                \"required\": [\"mesh_size\"]\r\n            }", RequiresTransaction = false)]
	public void JGwCsffswPZ(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			double num = jobject_0?.Value<double?>("mesh_size") ?? 0.5;
			if (!(num >= 0.1))
			{
				num = 0.1;
			}
			if (num > 5.0)
			{
				num = 5.0;
			}
			htFemEngine.MeshSize = num;
			htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
			HtAnalysisSession.T20N1I8wc0c();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da dat kich thuoc chia luoi san Automesh = {num}m.",
				["mesh_size"] = num
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_get_section_catalog", "Lay danh muc tiet dien cua mo hinh FEM 3D: ten, vai tro, hinh dang, kich thuoc (mm), vat lieu, so cau kien dang dung.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {}\r\n            }", RequiresTransaction = false)]
	public void CUHCsIxmqG8(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		new FemModelCommandExecutor().O6CCHuXSQGs(jobject_0, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("fem_add_section", "[CU - nen dung fem_define_section] Dinh nghia mot tiet dien moi vao thu vien tiet dien cua mo hinh FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"section_name\": { \"type\": \"string\", \"description\": \"Ten tiet dien, vi du: 'C400x400', 'I400x200x8x13'\" },\r\n                    \"shape\": { \"type\": \"string\", \"description\": \"'ConcreteRect', 'SteelI', 'SteelBox', 'SteelPipe'\" },\r\n                    \"width\": { \"type\": \"number\", \"description\": \"Be rong b (mm)\" },\r\n                    \"height\": { \"type\": \"number\", \"description\": \"Chieu cao h (mm)\" },\r\n                    \"tw\": { \"type\": \"number\", \"description\": \"Chieu day bung web (mm)\" },\r\n                    \"tf\": { \"type\": \"number\", \"description\": \"Chieu day canh flange (mm)\" },\r\n                    \"material\": { \"type\": \"string\", \"description\": \"'Concrete' hoac 'Steel'\" }\r\n                },\r\n                \"required\": [\"section_name\", \"width\", \"height\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void wLrCsy4toZ6(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		new FemModelCommandExecutor().IbNCH5Fm5F1(jobject_0, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("fem_set_slab_thickness", "Doi chieu day cho mot hoac toan bo cac o san trong mo hinh FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"filter\": { \"type\": \"string\", \"description\": \"Ten san hoac 'all', mac dinh 'all'\" },\r\n                    \"thickness\": { \"type\": \"number\", \"description\": \"Be day san (mm hoac m, vi du: 100, 120, 150)\" }\r\n                },\r\n                \"required\": [\"thickness\"]\r\n            }", RequiresTransaction = false)]
	public void sfUCsSn1awv(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("filter");
				if (obj != null)
				{
					goto IL_001f;
				}
			}
			else
			{
				obj = null;
			}
			obj = "all";
			goto IL_001f;
			IL_001f:
			string text = ((string)obj).ToLowerInvariant();
			double num = jobject_0?.Value<double?>("thickness") ?? 120.0;
			if (!(num <= 1.0))
			{
				num /= 1000.0;
			}
			int num2 = 0;
			foreach (HtSlab slab in htFemEngine.Slabs)
			{
				if (text == "all" || slab.Name.ToLowerInvariant().Contains(text))
				{
					slab.SectionItem = null;
					slab.Thickness = num;
					num2++;
				}
			}
			htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
			HtAnalysisSession.T20N1I8wc0c();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da doi chieu day sang {Math.Round(num * 1000.0)}mm cho {num2} o san.",
				["thickness_mm"] = Math.Round(num * 1000.0),
				["updated_count"] = num2
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_assign_material", "Gan mac vat lieu (Be tong B20, B25, B30 hoac Thep SS400, Q235) cho cac cau kien trong FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"member_type\": { \"type\": \"string\", \"description\": \"'column', 'beam', 'slab', hoac 'all'\" },\r\n                    \"filter\": { \"type\": \"string\", \"description\": \"Loc theo ten hoac 'all', mac dinh 'all'\" },\r\n                    \"material_name\": { \"type\": \"string\", \"description\": \"Ten vat lieu: 'B20', 'B25', 'B30', 'SS400', 'Q235', 'Q345'\" }\r\n                },\r\n                \"required\": [\"material_name\"]\r\n            }", RequiresTransaction = false)]
	public void GDICsWQCN3P(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("member_type");
				if (obj != null)
				{
					goto IL_0023;
				}
			}
			else
			{
				obj = null;
			}
			obj = "all";
			goto IL_0023;
			IL_0042:
			object obj2;
			string text = ((string)obj2).ToLowerInvariant();
			object obj3;
			if (jobject_0 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = jobject_0.Value<string>("material_name");
				if (obj3 != null)
				{
					goto IL_0056;
				}
			}
			obj3 = "B25";
			goto IL_0056;
			IL_0056:
			string text2 = (string)obj3;
			double num = 30000000.0;
			if (text2.Equals("b20", StringComparison.OrdinalIgnoreCase))
			{
				num = 27500000.0;
			}
			else if (!text2.Equals("b30", StringComparison.OrdinalIgnoreCase))
			{
				if (!text2.Equals("b35", StringComparison.OrdinalIgnoreCase))
				{
					if (text2.StartsWith("ss", StringComparison.OrdinalIgnoreCase) || text2.StartsWith("q", StringComparison.OrdinalIgnoreCase))
					{
						num = 200000000.0;
					}
				}
				else
				{
					num = 34500000.0;
				}
			}
			else
			{
				num = 32500000.0;
			}
			HtMaterialDefinition htMaterialDefinition2 = FemMaterialLibrary.qFMNIb6bvUq(htFemEngine, text2);
			string text3;
			if (htMaterialDefinition2 != null)
			{
				num = htMaterialDefinition2.E;
				text2 = htMaterialDefinition2.Name;
				int num2 = 0;
				if (text3.Contains("col") || text3 == "all")
				{
					foreach (HtColumn column in htFemEngine.Columns)
					{
						if (text == "all" || column.Name.ToLowerInvariant().Contains(text))
						{
							FemMaterialLibrary.hNHNIaUTHOP(htFemEngine, column, htMaterialDefinition2);
							num2++;
						}
					}
				}
				if (text3.Contains("beam") || text3 == "all")
				{
					foreach (HtBeam beam in htFemEngine.Beams)
					{
						if (text == "all" || beam.Name.ToLowerInvariant().Contains(text))
						{
							FemMaterialLibrary.D6mNIgOuPbF(htFemEngine, beam, htMaterialDefinition2);
							num2++;
						}
					}
				}
				if (text3.Contains("slab") || text3 == "all")
				{
					foreach (HtSlab slab in htFemEngine.Slabs)
					{
						if (text == "all" || slab.Name.ToLowerInvariant().Contains(text))
						{
							FemMaterialLibrary.hKjNIK8iULA(htFemEngine, slab, htMaterialDefinition2);
							num2++;
						}
					}
				}
				htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
				HtAnalysisSession.T20N1I8wc0c();
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["message"] = $"Da gan vat lieu {text2} (E={num / 1000000.0:F1} GPa) cho {num2} cau kien.",
					["material"] = text2,
					["updated_count"] = num2
				};
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong co vat lieu '" + text2 + "'. Vat lieu hop le: " + string.Join(", ", from m in htFemEngine.Materials
					where m.Type != "Rebar"
					select m.Name);
			}
			return;
			IL_0023:
			text3 = ((string)obj).ToLowerInvariant();
			if (jobject_0 != null)
			{
				obj2 = jobject_0.Value<string>("filter");
				if (obj2 != null)
				{
					goto IL_0042;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "all";
			goto IL_0042;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_assign_support", "[CU - nen dung fem_assign_supports] Gan dieu kien bien / lien ket goi do tai cac nut chan cot (Ngam Fixed, Khop Pinned, Goi di dong Roller).", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"support_type\": { \"type\": \"string\", \"enum\": [\"Fixed\", \"Pinned\", \"Roller\", \"RollerX\", \"RollerY\", \"Free\"], \"description\": \"Loai lien ket: 'Fixed' (ngam cung), 'Pinned' (khop xoay), 'Roller'/'RollerX'/'RollerY' (goi truot), 'Free'\" },\r\n                    \"z_elevation\": { \"type\": \"number\", \"description\": \"Cao do nut can gan goi do, mac dinh 0.0 (chan cot tang tret)\" },\r\n                    \"node_ids\": { \"type\": \"array\", \"items\": { \"type\": \"integer\" }, \"description\": \"Danh sach ID nut cu the (tuy chon)\" }\r\n                },\r\n                \"required\": [\"support_type\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void nSmCs8Qmqqb(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("support_type");
				if (obj != null)
				{
					goto IL_0023;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Fixed";
			goto IL_0023;
			IL_0023:
			string text = ((string)obj).Trim();
			double valueOrDefault = (jobject_0?.Value<double?>("z_elevation")).GetValueOrDefault();
			JArray obj2 = jobject_0?["node_ids"] as JArray;
			List<int> list = ((obj2 == null) ? null : obj2.Select((JToken v) => v.Value<int>()).ToList());
			HashSet<int> hashSet = ((list == null || list.Count <= 0) ? null : new HashSet<int>(list));
			bool[] array;
			switch (text.ToLowerInvariant())
			{
			case "pinned":
			case "pin":
			case "hinged":
				array = new bool[6] { true, true, true, false, false, false };
				break;
			case "rollery":
				array = new bool[6] { true, false, true, false, false, false };
				break;
			case "roller":
			case "rollerx":
				array = new bool[6] { false, true, true, false, false, false };
				break;
			default:
				array = new bool[6] { true, true, true, true, true, true };
				break;
			case "free":
			case "none":
				array = new bool[6];
				break;
			}
			FemLoadToolExecutor.iYoCUHRZkF2("MCP: assign support " + text);
			int num = 0;
			foreach (HtNode node in htFemEngine.Nodes)
			{
				if (node != null && (hashSet?.Contains(node.Id) ?? (Math.Abs(node.Z - valueOrDefault) < 0.1)))
				{
					node.Restraints = (bool[])array.Clone();
					num++;
				}
			}
			htFemEngine.WyaN5hvxMNv();
			htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
			HtAnalysisSession.T20N1I8wc0c();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da gan lien ket {text} cho {num} nut.",
				["support_type"] = text,
				["nodes_count"] = num
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_set_beam_releases", "[CU - nen dung fem_assign_releases] Giai phong lien ket uon (Releases / Khop 2 dau M33) cho dam trong FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"filter\": { \"type\": \"string\", \"description\": \"Ten dam hoac 'all', mac dinh 'all'\" },\r\n                    \"release_i\": { \"type\": \"boolean\", \"description\": \"Giai phong momen M33 tai dau N1 (True/False)\" },\r\n                    \"release_j\": { \"type\": \"boolean\", \"description\": \"Giai phong momen M33 tai dau N2 (True/False)\" }\r\n                },\r\n                \"required\": [\"release_i\", \"release_j\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void GZPCs58SSif(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("filter");
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			obj = "all";
			goto IL_001c;
			IL_001c:
			string CnIP8NKcZdP = ((string)obj).Trim();
			string text = CnIP8NKcZdP.ToLowerInvariant();
			bool valueOrDefault = jobject_0?.Value<bool?>("release_i") == true;
			bool valueOrDefault2 = jobject_0?.Value<bool?>("release_j") == true;
			FemLoadToolExecutor.iYoCUHRZkF2("MCP: set beam releases");
			List<HtBeam> list2;
			if (!(text == "all"))
			{
				List<HtBeam> list = htFemEngine.Beams.Where((HtBeam b) => string.Equals(b.Name, CnIP8NKcZdP, StringComparison.OrdinalIgnoreCase) || b.Id.ToString(CultureInfo.InvariantCulture) == CnIP8NKcZdP).ToList();
				list2 = ((list.Count <= 0) ? htFemEngine.Beams.Where((HtBeam b) => b.Name.IndexOf(CnIP8NKcZdP, StringComparison.OrdinalIgnoreCase) >= 0).ToList() : list);
			}
			else
			{
				list2 = htFemEngine.Beams.ToList();
			}
			int num = 0;
			foreach (HtBeam item in list2)
			{
				if (item.Releases == null || item.Releases.Length < 12)
				{
					item.Releases = new bool[12];
				}
				item.Releases[5] = valueOrDefault;
				item.Releases[11] = valueOrDefault2;
				num++;
			}
			htFemEngine.WyaN5hvxMNv();
			htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
			HtAnalysisSession.T20N1I8wc0c();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da cap nhat Release (M33 dau i={valueOrDefault}, j={valueOrDefault2}) cho {num} dam.",
				["beams_updated"] = num
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_set_column_rotation", "Xoay goc tiet dien cot (0 do hoac 90 do) trong mo hinh FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"filter\": { \"type\": \"string\", \"description\": \"Ten cot hoac 'all', mac dinh 'all'\" },\r\n                    \"rotation_deg\": { \"type\": \"number\", \"description\": \"Goc xoay tinh bang do, vi du: 0, 90\" }\r\n                },\r\n                \"required\": [\"rotation_deg\"]\r\n            }", RequiresTransaction = false)]
	public void T6fCsuIY587(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("filter");
				if (obj != null)
				{
					goto IL_001f;
				}
			}
			else
			{
				obj = null;
			}
			obj = "all";
			goto IL_001f;
			IL_001f:
			string text = ((string)obj).ToLowerInvariant();
			double num = jobject_0?.Value<double?>("rotation_deg") ?? 90.0;
			int num2 = 0;
			foreach (HtColumn column in htFemEngine.Columns)
			{
				if (text == "all" || column.Name.ToLowerInvariant().Contains(text))
				{
					column.RotationDeg = num;
					num2++;
				}
			}
			htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
			HtAnalysisSession.T20N1I8wc0c();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da xoay goc {num} do cho {num2} cot.",
				["columns_updated"] = num2
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_get_load_cases", "Liet ke danh sach cac truong hop tai trong (Dead, WALL, SDL, LIVE, WindX+, WindX-, WindY+, WindY-, EQ_X, EQ_Y...) kem Nature va he so Self-Weight trong mo hinh FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {}\r\n            }", RequiresTransaction = false)]
	public void rYTCs1cMmDB(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			if (htFemEngine.RevitLoadCases.Count == 0 && (htFemEngine.Columns.Count > 0 || htFemEngine.Beams.Count > 0 || htFemEngine.Slabs.Count > 0 || htFemEngine.Walls.Count > 0))
			{
				FemLoadToolExecutor.Pk9CUeqwt4H(htFemEngine);
			}
			List<JObject> list = htFemEngine.RevitLoadCases.Select((HtRevitLoadCase c) => new JObject
			{
				["name"] = c.Name,
				["nature"] = c.Nature,
				["is_self_weight"] = c.IsSelfWeight,
				["sw_factor"] = c.SelfWeightMultiplier
			}).ToList();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["load_cases"] = new JArray(list),
				["count"] = list.Count,
				["message"] = $"Mo hinh gom {list.Count} truong hop tai."
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_add_load_case", "[CU - nen dung fem_define_load_case] Them hoac cap nhat mot truong hop tai trong vao mo hinh FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"name\": { \"type\": \"string\", \"description\": \"Ten truong hop tai, vi du: 'WindX+', 'WindY+', 'EQ_X', 'FINISH'\" },\r\n                    \"nature\": { \"type\": \"string\", \"enum\": [\"Dead\", \"SDL\", \"Wall\", \"Live\", \"RoofLive\", \"Wind\", \"Seismic\", \"Other\"], \"description\": \"Ban chat tai trong (tuy chon, mac dinh tu dong suy luan tu ten)\" },\r\n                    \"self_weight_multiplier\": { \"type\": \"number\", \"description\": \"He so trong luong ban than (1.0 neu la DEAD, 0 neu tai ngoai)\" }\r\n                },\r\n                \"required\": [\"name\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void piPCs7NAw9u(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		new FemLoadToolExecutor().iF5CUPStmrq(jobject_0, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("fem_assign_beam_partial_load", "[CU - nen dung fem_assign_frame_loads] Gan tai trong phan bo mot phan (Partial Load) tren chieu dai dam tu d1 den d1 + length.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"filter\": { \"type\": \"string\", \"description\": \"Ten dam can gan, vi du: 'B1' hoac 'all'\" },\r\n                    \"load_case\": { \"type\": \"string\", \"description\": \"Ten truong hop tai, mac dinh 'WALL'\" },\r\n                    \"q\": { \"type\": \"number\", \"description\": \"Gia tri tai phan bo (kN/m), vi du: 8.5\" },\r\n                    \"start_offset\": { \"type\": \"number\", \"description\": \"Khoang cach bat dau d1 tinh tu nut N1 (m), vi du: 1.0\" },\r\n                    \"length\": { \"type\": \"number\", \"description\": \"Chieu dai doan tai (m), vi du: 2.5\" },\r\n                    \"coord_sys\": { \"type\": \"string\", \"description\": \"Phuong tai: 'gravity_z', 'global_x', 'global_y', mac dinh 'gravity_z'\" },\r\n                    \"replace_mode\": { \"type\": \"string\", \"description\": \"'replace' (mac dinh) hoac 'add'\" }\r\n                },\r\n                \"required\": [\"q\", \"start_offset\", \"length\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void nKsCsOURNen(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("filter");
				if (obj != null)
				{
					goto IL_002a;
				}
			}
			else
			{
				obj = null;
			}
			obj = "all";
			goto IL_002a;
			IL_004e:
			object obj2;
			string inaP8RcKhHC = ((string)obj2).Trim();
			double valueOrDefault = (jobject_0?.Value<double?>("q")).GetValueOrDefault();
			double num = Math.Max(0.0, (jobject_0?.Value<double?>("start_offset")).GetValueOrDefault());
			double num2 = Math.Max(0.05, jobject_0?.Value<double?>("length") ?? 1.0);
			HtFrameLoadCoordSys htFrameLoadCoordSys = FemLoadToolExecutor.Ux7CU9Hg2gq(jobject_0?.Value<string>("coord_sys"));
			object obj3;
			if (jobject_0 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = jobject_0.Value<string>("replace_mode");
				if (obj3 != null)
				{
					goto IL_00f7;
				}
			}
			obj3 = "replace";
			goto IL_00f7;
			IL_00f7:
			string text = ((string)obj3).Trim().ToLowerInvariant();
			FemLoadToolExecutor.iYoCUHRZkF2("MCP: assign beam partial load");
			FemLoadToolExecutor.lkXCUMOFu8j(htFemEngine, inaP8RcKhHC, null, null, out var _, htFrameLoadCoordSys);
			string text2;
			List<HtBeam> list;
			string J2LP8PefAk2;
			if (text2 == "all")
			{
				list = htFemEngine.Beams.ToList();
			}
			else
			{
				List<HtBeam> list2 = htFemEngine.Beams.Where((HtBeam b) => string.Equals(b.Name, J2LP8PefAk2, StringComparison.OrdinalIgnoreCase) || b.Id.ToString(CultureInfo.InvariantCulture) == J2LP8PefAk2).ToList();
				list = ((list2.Count > 0) ? list2 : htFemEngine.Beams.Where((HtBeam b) => b.Name.IndexOf(J2LP8PefAk2, StringComparison.OrdinalIgnoreCase) >= 0).ToList());
			}
			int num3 = 0;
			foreach (HtBeam item in list)
			{
				if (text != "add")
				{
					item.FrameLoads.RemoveAll((HtFrameLoadAssignment fl) => fl.LoadCase.Equals(inaP8RcKhHC, StringComparison.OrdinalIgnoreCase) && fl.Kind == HtFrameLoadKind.Partial);
					item.PartialLoads.RemoveAll((HtBeamPartialLoad pl) => pl.LoadCase.Equals(inaP8RcKhHC, StringComparison.OrdinalIgnoreCase));
				}
				item.FrameLoads.Add(new HtFrameLoadAssignment
				{
					LoadCase = inaP8RcKhHC,
					Kind = HtFrameLoadKind.Partial,
					CoordSys = htFrameLoadCoordSys,
					Q1 = valueOrDefault,
					Q2 = valueOrDefault,
					Dist1 = num,
					Dist2 = num + num2,
					IsRelative = false,
					SourceTag = "MCP"
				});
				num3++;
			}
			FemLoadToolExecutor.paZCUUrBLbT(htFemEngine);
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da gan tai phan doan {valueOrDefault} kN/m ({htFrameLoadCoordSys}, case '{inaP8RcKhHC}') tu {num}m den {num + num2}m cho {num3} dam.",
				["updated_beams"] = num3
			};
			return;
			IL_002a:
			J2LP8PefAk2 = ((string)obj).Trim();
			text2 = J2LP8PefAk2.ToLowerInvariant();
			if (jobject_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jobject_0.Value<string>("load_case");
				if (obj2 != null)
				{
					goto IL_004e;
				}
			}
			obj2 = "WALL";
			goto IL_004e;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_assign_beam_point_load", "[CU - nen dung fem_assign_frame_loads] Gan tai trong tap trung P (kN) len dam tai khoang cach a tinh tu nut N1.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"filter\": { \"type\": \"string\", \"description\": \"Ten dam can gan, vi du: 'B1' hoac 'all'\" },\r\n                    \"load_case\": { \"type\": \"string\", \"description\": \"Ten truong hop tai, mac dinh 'Dead'\" },\r\n                    \"p\": { \"type\": \"number\", \"description\": \"Do lon luc tap trung P (kN), vi du: 25.0\" },\r\n                    \"distance\": { \"type\": \"number\", \"description\": \"Khoang cach dat luc tinh tu dau dam N1 (m), vi du: 2.0\" },\r\n                    \"coord_sys\": { \"type\": \"string\", \"description\": \"Phuong tai: 'gravity_z', 'global_x', 'global_y', mac dinh 'gravity_z'\" },\r\n                    \"replace_mode\": { \"type\": \"string\", \"description\": \"'replace' (mac dinh) hoac 'add'\" }\r\n                },\r\n                \"required\": [\"p\", \"distance\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void sqECsqDT815(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("filter");
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			obj = "all";
			goto IL_001c;
			IL_0040:
			object obj2;
			string qNbP8hQVRxD = ((string)obj2).Trim();
			double valueOrDefault = (jobject_0?.Value<double?>("p")).GetValueOrDefault();
			double num = Math.Max(0.0, (jobject_0?.Value<double?>("distance")).GetValueOrDefault());
			HtFrameLoadCoordSys htFrameLoadCoordSys = FemLoadToolExecutor.Ux7CU9Hg2gq(jobject_0?.Value<string>("coord_sys"));
			object obj3;
			if (jobject_0 != null)
			{
				obj3 = jobject_0.Value<string>("replace_mode");
				if (obj3 != null)
				{
					goto IL_00bb;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "replace";
			goto IL_00bb;
			IL_00bb:
			string text = ((string)obj3).Trim().ToLowerInvariant();
			FemLoadToolExecutor.iYoCUHRZkF2("MCP: assign beam point load");
			FemLoadToolExecutor.lkXCUMOFu8j(htFemEngine, qNbP8hQVRxD, null, null, out var _, htFrameLoadCoordSys);
			string text2;
			string nHHP8Gd1ES7;
			List<HtBeam> list2;
			if (!(text2 == "all"))
			{
				List<HtBeam> list = htFemEngine.Beams.Where((HtBeam b) => string.Equals(b.Name, nHHP8Gd1ES7, StringComparison.OrdinalIgnoreCase) || b.Id.ToString(CultureInfo.InvariantCulture) == nHHP8Gd1ES7).ToList();
				list2 = ((list.Count <= 0) ? htFemEngine.Beams.Where((HtBeam b) => b.Name.IndexOf(nHHP8Gd1ES7, StringComparison.OrdinalIgnoreCase) >= 0).ToList() : list);
			}
			else
			{
				list2 = htFemEngine.Beams.ToList();
			}
			int num2 = 0;
			foreach (HtBeam item in list2)
			{
				if (text != "add")
				{
					item.FrameLoads.RemoveAll((HtFrameLoadAssignment fl) => fl.LoadCase.Equals(qNbP8hQVRxD, StringComparison.OrdinalIgnoreCase) && fl.Kind == HtFrameLoadKind.Point);
					if (qNbP8hQVRxD.Equals("Dead", StringComparison.OrdinalIgnoreCase))
					{
						item.PointLoads.Clear();
					}
				}
				item.FrameLoads.Add(new HtFrameLoadAssignment
				{
					LoadCase = qNbP8hQVRxD,
					Kind = HtFrameLoadKind.Point,
					CoordSys = htFrameLoadCoordSys,
					P = valueOrDefault,
					Dist1 = num,
					IsRelative = false,
					SourceTag = "MCP"
				});
				num2++;
			}
			FemLoadToolExecutor.paZCUUrBLbT(htFemEngine);
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da gan luc tap trung P = {valueOrDefault} kN ({htFrameLoadCoordSys}, case '{qNbP8hQVRxD}') tai vi tri {num}m cho {num2} dam.",
				["updated_beams"] = num2
			};
			return;
			IL_001c:
			nHHP8Gd1ES7 = ((string)obj).Trim();
			text2 = nHHP8Gd1ES7.ToLowerInvariant();
			if (jobject_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jobject_0.Value<string>("load_case");
				if (obj2 != null)
				{
					goto IL_0040;
				}
			}
			obj2 = "Dead";
			goto IL_0040;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_set_slab_distribution_mode", "Dat phuong thuc truyen tai san: 'FemShell' (mesh phan tu tam vo) hoac 'Tributary' (truyen tai hinh thang/tam giac 45 do ve dam).", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"mode\": { \"type\": \"string\", \"enum\": [\"FemShell\", \"Tributary\"], \"description\": \"'FemShell' hoac 'Tributary'\" }\r\n                },\r\n                \"required\": [\"mode\"]\r\n            }", RequiresTransaction = false)]
	public void uALCsgXpafk(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("mode");
				if (obj != null)
				{
					goto IL_000c;
				}
			}
			obj = "FemShell";
			goto IL_000c;
			IL_000c:
			HtSlabDistributionMode htSlabDistributionMode = (((string)obj).Trim().Equals("Tributary", StringComparison.OrdinalIgnoreCase) ? HtSlabDistributionMode.Tributary : HtSlabDistributionMode.FemShell);
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			FemLoadToolExecutor.iYoCUHRZkF2("MCP: set slab distribution mode");
			htFemEngine.SlabDistributionMode = htSlabDistributionMode;
			FemLoadToolExecutor.paZCUUrBLbT(htFemEngine, bool_0: false);
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da chuyen che do truyen tai san sang {htSlabDistributionMode}.",
				["mode"] = htSlabDistributionMode.ToString()
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_assign_joint_load", "[CU - nen dung fem_assign_joint_loads] Gan tai trong tap trung (Fx, Fy, Fz, Mx, My, Mz) len mot nut trong mo hinh FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"node_id\": { \"type\": \"integer\", \"description\": \"ID cua nut can gan tai\" },\r\n                    \"load_case\": { \"type\": \"string\", \"description\": \"Ten truong hop tai, mac dinh 'Dead'\" },\r\n                    \"fx\": { \"type\": \"number\", \"description\": \"Luc theo truc X (kN)\" },\r\n                    \"fy\": { \"type\": \"number\", \"description\": \"Luc theo truc Y (kN)\" },\r\n                    \"fz\": { \"type\": \"number\", \"description\": \"Luc theo truc Z (kN)\" },\r\n                    \"mx\": { \"type\": \"number\", \"description\": \"Mo men quanh truc X (kNm)\" },\r\n                    \"my\": { \"type\": \"number\", \"description\": \"Mo men quanh truc Y (kNm)\" },\r\n                    \"mz\": { \"type\": \"number\", \"description\": \"Mo men quanh truc Z (kNm)\" }\r\n                },\r\n                \"required\": [\"node_id\"]\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void euaCsaM7HMF(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			int a4RP8rnSppv = (jobject_0?.Value<int?>("node_id")).GetValueOrDefault();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("load_case");
				if (obj != null)
				{
					goto IL_0045;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Dead";
			goto IL_0045;
			IL_0045:
			string PfIP8XkWh3n = ((string)obj).Trim();
			double valueOrDefault = (jobject_0?.Value<double?>("fx")).GetValueOrDefault();
			double valueOrDefault2 = (jobject_0?.Value<double?>("fy")).GetValueOrDefault();
			double valueOrDefault3 = (jobject_0?.Value<double?>("fz")).GetValueOrDefault();
			double valueOrDefault4 = (jobject_0?.Value<double?>("mx")).GetValueOrDefault();
			double valueOrDefault5 = (jobject_0?.Value<double?>("my")).GetValueOrDefault();
			double valueOrDefault6 = (jobject_0?.Value<double?>("mz")).GetValueOrDefault();
			HtNode htNode = htFemEngine.Nodes.FirstOrDefault((HtNode n) => n.Id == a4RP8rnSppv);
			if (htNode != null)
			{
				FemLoadToolExecutor.iYoCUHRZkF2("MCP: assign joint load");
				FemLoadToolExecutor.lkXCUMOFu8j(htFemEngine, PfIP8XkWh3n, null, null, out var _);
				htNode.JointLoads.RemoveAll((HtJointLoadAssignment jl) => jl.LoadCase.Equals(PfIP8XkWh3n, StringComparison.OrdinalIgnoreCase));
				htNode.JointLoads.Add(new HtJointLoadAssignment
				{
					LoadCase = PfIP8XkWh3n,
					Fx = valueOrDefault,
					Fy = valueOrDefault2,
					Fz = valueOrDefault3,
					Mx = valueOrDefault4,
					My = valueOrDefault5,
					Mz = valueOrDefault6,
					SourceTag = "MCP"
				});
				FemLoadToolExecutor.paZCUUrBLbT(htFemEngine);
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["message"] = $"Da gan tai trong nut {a4RP8rnSppv} (case '{PfIP8XkWh3n}'): Fx={valueOrDefault}kN, Fy={valueOrDefault2}kN, Fz={valueOrDefault3}kN, Mx={valueOrDefault4}kNm, My={valueOrDefault5}kNm, Mz={valueOrDefault6}kNm.",
					["node_id"] = a4RP8rnSppv,
					["load_case"] = PfIP8XkWh3n
				};
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = $"Khong tim thay nut {a4RP8rnSppv}.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_calculate_wind_tcvn", "Tra cuu va tinh toan xem truoc (read-only) ap luc gio tieu chuan wk va tinh toan wtt theo dung TCVN 2737:2023 (W3s,10 = 0.852*W0, Bang 9 k(ze), Bang F.4 ceD/ceE, he so giat Gf, gamma_f = 2.1). De tinh va GAN truc tiep vao Dam bien hoac Tam cung tang, hay goi fem_assign_wind_tcvn.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"wind_region\": { \"type\": \"string\", \"enum\": [\"I\", \"II\", \"III\", \"IV\", \"V\"], \"description\": \"Vung gio: 'I', 'II', 'III', 'IV', 'V', mac dinh 'II'\" },\r\n                    \"province\": { \"type\": \"string\", \"description\": \"Ten Tinh/Thanh pho tra QCVN 02:2022 (tuy chon)\" },\r\n                    \"district\": { \"type\": \"string\", \"description\": \"Ten Quan/Huyen (tuy chon)\" },\r\n                    \"w0_kpa\": { \"type\": \"number\", \"description\": \"Ap luc gio co so W0 ghi de (kN/m2)\" },\r\n                    \"terrain_category\": { \"type\": \"string\", \"enum\": [\"A\", \"B\", \"C\", \"D\"], \"description\": \"Dang dia hinh: 'A', 'B', 'C', mac dinh 'B'\" },\r\n                    \"building_height\": { \"type\": \"number\", \"description\": \"Chieu cao dinh cong trinh (m), mac dinh lay tu mo hinh hien tai hoac 15.0\" },\r\n                    \"building_width_x\": { \"type\": \"number\", \"description\": \"Kich thuoc mat bang phuong X (m), mac dinh lay tu mo hinh hoac 10.0\" },\r\n                    \"building_width_y\": { \"type\": \"number\", \"description\": \"Kich thuoc mat bang phuong Y (m), mac dinh lay tu mo hinh hoac 15.0\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void DccCsK2OvbJ(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.tt3N1fxqAp9();
			string? string_ = jobject_0?.Value<string>("wind_region");
			string? string_2 = jobject_0?.Value<string>("province");
			string? string_3 = jobject_0?.Value<string>("district");
			double? nullable_ = jobject_0?.Value<double?>("w0_kpa");
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("terrain_category");
				if (obj != null)
				{
					goto IL_004f;
				}
			}
			else
			{
				obj = null;
			}
			obj = jobject_0?.Value<string>("terrain");
			goto IL_004f;
			IL_004f:
			(WindPressureZone, WindTerrainCategory, double, string) tuple = FemLoadToolExecutor.bSuCUBKv9u2(string_, string_2, string_3, nullable_, (string?)obj);
			WindPressureZone item = tuple.Item1;
			WindTerrainCategory item2 = tuple.Item2;
			double item3 = tuple.Item3;
			string item4 = tuple.Item4;
			List<WindStoryItem> list = new List<WindStoryItem>();
			double num = 0.0;
			double num2 = 0.0;
			if (htFemEngine != null && htFemEngine.Levels.Count >= 2 && jobject_0?["building_height"] == null)
			{
				List<HtStoryMass> list2 = ModalAnalysisCalculator.vy7NuWTQ0GL(htFemEngine);
				ModalAnalysisResult modalAnalysisResult = ModalAnalysisCalculator.WStNu8M1nbE(list2, htFemEngine);
				num = modalAnalysisResult.T1X;
				num2 = modalAnalysisResult.T1Y;
				foreach (HtStoryMass item5 in from m in list2
					where m.Elevation > 0.1
					orderby m.Elevation
					select m)
				{
					list.Add(new WindStoryItem
					{
						StoryName = item5.StoryName,
						Elevation = item5.Elevation,
						StoryHeight = item5.StoryHeight,
						Bx = Math.Max(0.5, item5.Bx),
						By = Math.Max(0.5, item5.By),
						CenterX = item5.Xcm,
						CenterY = item5.Ycm,
						IsIncluded = true
					});
				}
			}
			if (list.Count == 0)
			{
				double num3 = Math.Max(3.0, jobject_0?.Value<double?>("building_height") ?? 15.0);
				double bx = Math.Max(2.0, jobject_0?.Value<double?>("building_width_x") ?? 10.0);
				double num4 = Math.Max(2.0, jobject_0?.Value<double?>("building_width_y") ?? 15.0);
				int num5 = Math.Max(1, (int)Math.Round(num3 / 3.6));
				double num6 = num3 / (double)num5;
				for (int num7 = 1; num7 <= num5; num7++)
				{
					list.Add(new WindStoryItem
					{
						StoryName = "Story " + num7,
						Elevation = Math.Round((double)num7 * num6, 3),
						StoryHeight = Math.Round(num6, 3),
						Bx = bx,
						By = num4,
						IsIncluded = true
					});
				}
				num = 0.075 * Math.Pow(num3, 0.75);
				num2 = num;
			}
			WindLoadCalculator windLoadCalculator2 = new WindLoadCalculator();
			bool bool_ = !(num > 1.0) && num2 <= 1.0;
			(WindDirectionResult, WindDirectionResult, WindTurbulenceParameters, WindTurbulenceParameters, AerodynamicCoefficientResult, AerodynamicCoefficientResult) tuple2 = windLoadCalculator2.qsfNPCuZURj(item, item2, list, bool_0: false, bool_, num, num2, 1.0, 1.0, item3);
			WindStoryLoadResult windStoryLoadResult2 = tuple2.Item1.FloorResults[tuple2.Item1.FloorResults.Count - 1];
			double num8 = 0.852 * item.W0;
			double num9 = Math.Abs(tuple2.Item5.CeD);
			double value = 0.0 - Math.Abs(tuple2.Item5.CeE);
			double num10 = Math.Round(num8 * windStoryLoadResult2.Kze * num9 * tuple2.Item1.Gf, 4);
			double num11 = Math.Round(num8 * windStoryLoadResult2.Kze * Math.Abs(value) * tuple2.Item1.Gf, 4);
			JArray jArray = new JArray();
			for (int num12 = 0; num12 < tuple2.Item1.FloorResults.Count; num12++)
			{
				WindStoryLoadResult windStoryLoadResult3 = tuple2.Item1.FloorResults[num12];
				WindStoryLoadResult windStoryLoadResult4 = tuple2.Item2.FloorResults[num12];
				jArray.Add(new JObject
				{
					["story"] = windStoryLoadResult3.StoryName,
					["z_m"] = windStoryLoadResult3.Z,
					["ze_m"] = windStoryLoadResult3.Ze,
					["k_ze"] = windStoryLoadResult3.Kze,
					["wk_total_x_kpa"] = windStoryLoadResult3.Wk,
					["wtt_total_x_kpa"] = windStoryLoadResult3.Wtt,
					["fk_x_kn"] = windStoryLoadResult3.Fk,
					["fk_y_kn"] = windStoryLoadResult4.Fk,
					["w_beam_windward_x_kn_m"] = windStoryLoadResult3.WBeamWindward,
					["w_beam_leeward_x_kn_m"] = windStoryLoadResult3.WBeamLeeward
				});
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Ket qua tinh gio TCVN 2737:2023 ({item4}, Dia hinh {item2.TerrainName}, gamma_f = 2.1): W0={item.W0:0.00} kPa, W3s,10={num8:0.000} kPa, k(ze_top)={windStoryLoadResult2.Kze:0.000}, Gf_x={tuple2.Item1.Gf:0.000}, ceD=+{num9:0.00}, ceE={value:0.00}, wk_top={windStoryLoadResult2.Wk:0.000} kPa, wtt_top={windStoryLoadResult2.Wtt:0.000} kPa. Goi fem_assign_wind_tcvn de gan truc tiep vao Dam bien hoac Tam cung.",
				["location"] = item4,
				["w0_kpa"] = item.W0,
				["w3s10_kpa"] = Math.Round(num8, 4),
				["gamma_f"] = 2.1,
				["terrain"] = item2.TerrainName,
				["k_height"] = windStoryLoadResult2.Kze,
				["gf_x"] = Math.Round(tuple2.Item1.Gf, 4),
				["gf_y"] = Math.Round(tuple2.Item2.Gf, 4),
				["ce_d"] = Math.Round(num9, 3),
				["ce_e"] = Math.Round(value, 3),
				["wk_windward_top_kpa"] = num10,
				["wk_leeward_top_kpa"] = num11,
				["wk_total_top_kpa"] = windStoryLoadResult2.Wk,
				["q_design_kpa"] = windStoryLoadResult2.Wtt,
				["total_fk_x_kn"] = Math.Round(tuple2.Item1.TotalFk, 2),
				["total_fk_y_kn"] = Math.Round(tuple2.Item2.TotalFk, 2),
				["stories"] = jArray
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_add_story_wind_loads", "[CU - nen dung fem_assign_wind_tcvn hoac fem_assign_story_diaphragm_loads] Gan luc gio ngang theo tang (Fx, Fy, Mz) vao tam cung tang trong mo hinh FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"story\": { \"type\": \"integer\", \"description\": \"Chi so tang can gan, vi du 1, 2, 3\" },\r\n                    \"fx\": { \"type\": \"number\", \"description\": \"Luc gio Fx (kN)\" },\r\n                    \"fy\": { \"type\": \"number\", \"description\": \"Luc gio Fy (kN)\" },\r\n                    \"mz\": { \"type\": \"number\", \"description\": \"Mo men xoan Mz (kNm), mac dinh 0\" },\r\n                    \"load_case_x\": { \"type\": \"string\", \"description\": \"Ten Load Case gio X, mac dinh 'WindX+'\" },\r\n                    \"load_case_y\": { \"type\": \"string\", \"description\": \"Ten Load Case gio Y, mac dinh 'WindY+'\" },\r\n                    \"loads\": {\r\n                        \"type\": \"array\",\r\n                        \"items\": {\r\n                            \"type\": \"object\",\r\n                            \"properties\": {\r\n                                \"story\": { \"type\": \"integer\" },\r\n                                \"fx\": { \"type\": \"number\" },\r\n                                \"fy\": { \"type\": \"number\" },\r\n                                \"mz\": { \"type\": \"number\" }\r\n                            },\r\n                            \"required\": [\"story\"]\r\n                        },\r\n                        \"description\": \"Danh sach nhieu tang (tuy chon)\"\r\n                    }\r\n                }\r\n            }", RequiresTransaction = false, HiddenFromLlm = true)]
	public void RYaCsE92YZc(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("load_case_x");
				if (obj != null)
				{
					goto IL_0032;
				}
			}
			else
			{
				obj = null;
			}
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("load_case");
				if (obj != null)
				{
					goto IL_0032;
				}
			}
			obj = "WindX+";
			goto IL_0032;
			IL_0032:
			string JEqP80tRNQq = ((string)obj).Trim();
			object obj2;
			if (jobject_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jobject_0.Value<string>("load_case_y");
				if (obj2 != null)
				{
					goto IL_004b;
				}
			}
			obj2 = "WindY+";
			goto IL_004b;
			IL_004b:
			string B4JP824Gr0o = ((string)obj2).Trim();
			List<(int, double, double, double)> list = new List<(int, double, double, double)>();
			if (!(jobject_0?["loads"] is JArray { Count: >0 } jArray))
			{
				list.Add((jobject_0?.Value<int?>("story") ?? 1, (jobject_0?.Value<double?>("fx")).GetValueOrDefault(), (jobject_0?.Value<double?>("fy")).GetValueOrDefault(), (jobject_0?.Value<double?>("mz")).GetValueOrDefault()));
			}
			else
			{
				foreach (JToken item in jArray)
				{
					if (item is JObject jObject)
					{
						list.Add((jObject.Value<int?>("story") ?? 1, jObject.Value<double?>("fx").GetValueOrDefault(), jObject.Value<double?>("fy").GetValueOrDefault(), jObject.Value<double?>("mz").GetValueOrDefault()));
					}
				}
			}
			if (htFemEngine.StoryMasses == null || htFemEngine.StoryMasses.Count == 0)
			{
				htFemEngine.StoryMasses = ModalAnalysisCalculator.vy7NuWTQ0GL(htFemEngine);
			}
			FemLoadToolExecutor.iYoCUHRZkF2("MCP: add story wind loads");
			int num = 0;
			foreach (var OtUP8WmpdG6 in list)
			{
				double num2 = htFemEngine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == OtUP8WmpdG6.Item1)?.Elevation ?? ((double)OtUP8WmpdG6.Item1 * 3.6);
				HtStoryMass htStoryMass = htFemEngine.StoryMasses?.FirstOrDefault((HtStoryMass s) => s.StoryIndex == OtUP8WmpdG6.Item1);
				double x = htStoryMass?.Xcm ?? 0.0;
				double y = htStoryMass?.Ycm ?? 0.0;
				FemLoadToolExecutor.YGPCUZMCPuC(htFemEngine, OtUP8WmpdG6.Item1, num2);
				bool bool_;
				if (!(Math.Abs(OtUP8WmpdG6.Item2) <= 1E-06) || (Math.Abs(OtUP8WmpdG6.Item4) > 1E-06 && Math.Abs(OtUP8WmpdG6.Item3) < 1E-06))
				{
					FemLoadToolExecutor.lkXCUMOFu8j(htFemEngine, JEqP80tRNQq, "Wind", 0.0, out bool_);
					htFemEngine.StoryDiaphragmLoads.RemoveAll((StoryDiaphragmLoad sl) => sl.Story == OtUP8WmpdG6.Item1 && sl.LoadCase.Equals(JEqP80tRNQq, StringComparison.OrdinalIgnoreCase));
					htFemEngine.StoryDiaphragmLoads.Add(new StoryDiaphragmLoad
					{
						Story = OtUP8WmpdG6.Item1,
						Z = num2,
						LoadCase = JEqP80tRNQq,
						Fx = OtUP8WmpdG6.Item2,
						Fy = 0.0,
						Mz = OtUP8WmpdG6.Item4,
						X = x,
						Y = y,
						UseAutoCenter = true,
						SourceTag = "MCP"
					});
					if (htStoryMass != null)
					{
						htStoryMass.FkX = Math.Abs(OtUP8WmpdG6.Item2);
						htStoryMass.Fx = OtUP8WmpdG6.Item2;
					}
				}
				if (Math.Abs(OtUP8WmpdG6.Item3) > 1E-06)
				{
					FemLoadToolExecutor.lkXCUMOFu8j(htFemEngine, B4JP824Gr0o, "Wind", 0.0, out bool_);
					htFemEngine.StoryDiaphragmLoads.RemoveAll((StoryDiaphragmLoad sl) => sl.Story == OtUP8WmpdG6.Item1 && sl.LoadCase.Equals(B4JP824Gr0o, StringComparison.OrdinalIgnoreCase));
					htFemEngine.StoryDiaphragmLoads.Add(new StoryDiaphragmLoad
					{
						Story = OtUP8WmpdG6.Item1,
						Z = num2,
						LoadCase = B4JP824Gr0o,
						Fx = 0.0,
						Fy = OtUP8WmpdG6.Item3,
						Mz = ((Math.Abs(OtUP8WmpdG6.Item2) <= 1E-06) ? OtUP8WmpdG6.Item4 : 0.0),
						X = x,
						Y = y,
						UseAutoCenter = true,
						SourceTag = "MCP"
					});
					if (htStoryMass != null)
					{
						htStoryMass.FkY = Math.Abs(OtUP8WmpdG6.Item3);
						htStoryMass.Fy = OtUP8WmpdG6.Item3;
					}
				}
				num++;
			}
			FemLoadToolExecutor.paZCUUrBLbT(htFemEngine);
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da gan tai gio tam tang (Rigid Diaphragm) cho {num} tang (CaseX='{JEqP80tRNQq}', CaseY='{B4JP824Gr0o}').",
				["updated_stories"] = num,
				["total_story_diaphragm_loads"] = htFemEngine.StoryDiaphragmLoads.Count
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_generate_auto_combos", "Tu dong sinh day du to hop tai trong chuan TCVN 2737:2023 (SW=1.10, SDL/WALL=1.15, LIVE=1.30, WIND=2.10, he so psi 1.0/0.9/0.7, gio 4 phuong WindX+/WindX-/WindY+/WindY-, to hop dac biet dong dat TCVN 9386 EQ_COMBO, SCOMBO, TTTX_TTTT, TTTX_TTDH, BAO_ULS va BAO_SLS).", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"standard\": { \"type\": \"string\", \"description\": \"Tieu chuan to hop, mac dinh 'TCVN 2737:2023'\" },\r\n                    \"consequence_class\": { \"type\": \"string\", \"enum\": [\"C1\", \"C2\", \"C3\"], \"description\": \"Cap hau qua cong trinh (C1: k=0.85, C2: k=1.00 mac dinh, C3: k=1.15)\" },\r\n                    \"include_serviceability\": { \"type\": \"boolean\", \"description\": \"true (mac dinh): sinh kem SCOMBO va TTTX_TTTT/TTTX_TTDH\" },\r\n                    \"include_envelopes\": { \"type\": \"boolean\", \"description\": \"true (mac dinh): sinh kem to hop bao BAO_ULS va BAO_SLS\" },\r\n                    \"include_seismic\": { \"type\": \"boolean\", \"description\": \"Tuy chon bat/tat to hop dong dat EQ_COMBO (mac dinh tu bat khi co EQ_X/EQ_Y)\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void qmvCs4sv4hS(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine yju4XAN5B8vaWQyoLta7_ = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("consequence_class");
				if (obj != null)
				{
					goto IL_0014;
				}
			}
			obj = "C2";
			goto IL_0014;
			IL_0014:
			string text = (string)obj;
			bool bool_ = jobject_0?.Value<bool?>("include_serviceability") ?? true;
			bool bool_2 = jobject_0?.Value<bool?>("include_envelopes") ?? true;
			bool? nullable_ = jobject_0?.Value<bool?>("include_seismic");
			FemLoadToolExecutor.iYoCUHRZkF2("MCP: generate TCVN 2737:2023 combos");
			List<HtRevitLoadCombination> list = FemLoadToolExecutor.pPFCUfauWmR(yju4XAN5B8vaWQyoLta7_, text, bool_, bool_2, nullable_);
			int num = Enumerable.Count(list, (HtRevitLoadCombination c) => c.State == "ULS" && !c.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase));
			int num2 = Enumerable.Count(list, (HtRevitLoadCombination c) => c.State == "SLS" && !c.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase));
			int num3 = Enumerable.Count(list, (HtRevitLoadCombination c) => c.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase));
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da sinh tu dong {list.Count} to hop tai trong theo TCVN 2737:2023 (Cap {text.ToUpperInvariant()}: {num} to hop ULS, {num2} to hop SLS, {num3} to hop Bao).",
				["standard"] = "TCVN 2737:2023",
				["consequence_class"] = text.ToUpperInvariant(),
				["combos_count"] = list.Count,
				["uls_count"] = num,
				["sls_count"] = num2,
				["envelope_count"] = num3,
				["combinations"] = new JArray(list.Select((HtRevitLoadCombination c) => new JObject
				{
					["name"] = c.Name,
					["type"] = c.Type,
					["state"] = c.State,
					["formula"] = c.FormulaDisplay
				}))
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_add_load_combo", "Them moi hoac cap nhat (upsert khong trung ten) mot to hop tai trong tuy bien vao mo hinh FEM 3D va dong bo sang Solver.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"name\": { \"type\": \"string\", \"description\": \"Ten to hop, vi du: 'UCOMBO_CUSTOM' hoac 'BAO_THIET_KE'\" },\r\n                    \"type\": { \"type\": \"string\", \"enum\": [\"Combination\", \"Envelope\"], \"description\": \"'Combination' (cong tuyen tinh, mac dinh) hoac 'Envelope' (bao cuc tri)\" },\r\n                    \"state\": { \"type\": \"string\", \"enum\": [\"ULS\", \"SLS\"], \"description\": \"'ULS' (mac dinh) hoac 'SLS'\" },\r\n                    \"components\": {\r\n                        \"type\": \"object\",\r\n                        \"properties\": {\r\n                            \"Dead\": { \"type\": \"number\" },\r\n                            \"SDL\": { \"type\": \"number\" },\r\n                            \"WALL\": { \"type\": \"number\" },\r\n                            \"LIVE\": { \"type\": \"number\" },\r\n                            \"ROOF_LIVE\": { \"type\": \"number\" },\r\n                            \"WindX+\": { \"type\": \"number\" },\r\n                            \"WindX-\": { \"type\": \"number\" },\r\n                            \"WindY+\": { \"type\": \"number\" },\r\n                            \"WindY-\": { \"type\": \"number\" },\r\n                            \"EQ_X\": { \"type\": \"number\" },\r\n                            \"EQ_Y\": { \"type\": \"number\" }\r\n                        },\r\n                        \"additionalProperties\": { \"type\": \"number\" },\r\n                        \"description\": \"Bang he so cac truong hop tai hoac to hop con: { 'Dead': 1.1, 'SDL': 1.15, 'WALL': 1.15, 'LIVE': 1.3, 'WindX+': 1.89 }\"\r\n                    },\r\n                    \"items_list\": {\r\n                        \"type\": \"array\",\r\n                        \"items\": {\r\n                            \"type\": \"object\",\r\n                            \"properties\": {\r\n                                \"load_case\": { \"type\": \"string\", \"description\": \"Ten truong hop tai hoac to hop con\" },\r\n                                \"factor\": { \"type\": \"number\", \"description\": \"He so nhan to hop\" }\r\n                            },\r\n                            \"required\": [\"load_case\", \"factor\"]\r\n                        },\r\n                        \"description\": \"Danh sach [{ load_case, factor }] thay the cho components khi dat ten case tuy y\"\r\n                    }\r\n                },\r\n                \"required\": [\"name\"]\r\n            }", RequiresTransaction = false)]
	public void RETCsoOeBCU(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("name");
				if (obj != null)
				{
					goto IL_0029;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_0029;
			IL_0070:
			object obj2;
			string text = ((string)obj2).Trim().ToUpperInvariant();
			if (text != "SLS")
			{
				text = "ULS";
			}
			Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
			JObject jObject = (jobject_0?["components"] as JObject) ?? (jobject_0?["factors"] as JObject);
			if (jObject != null)
			{
				foreach (JProperty item in jObject.Properties())
				{
					if (item.Value != null && item.Value.Type != JTokenType.Null)
					{
						string text2 = item.Name.Trim();
						double value = item.Value.Value<double>();
						if (text2.Length > 0 && Math.Abs(value) >= 1E-12)
						{
							dictionary[text2] = value;
						}
					}
				}
			}
			JArray jArray = (jobject_0?["items_list"] as JArray) ?? (jobject_0?["components"] as JArray);
			if (jArray != null)
			{
				foreach (JToken item2 in jArray)
				{
					if (item2 is JObject jObject2)
					{
						string text3 = (jObject2.Value<string>("load_case") ?? jObject2.Value<string>("name") ?? string.Empty).Trim();
						double value2 = jObject2.Value<double?>("factor") ?? jObject2.Value<double?>("value").GetValueOrDefault();
						if (text3.Length > 0 && Math.Abs(value2) >= 1E-12)
						{
							dictionary[text3] = value2;
						}
					}
				}
			}
			string NoTP8uJxj6I;
			string text4;
			if (dictionary.Count != 0)
			{
				FemLoadToolExecutor.iYoCUHRZkF2("MCP: add/update load combo " + NoTP8uJxj6I);
				HtRevitLoadCombination htRevitLoadCombination = htFemEngine.RevitCombinations.FirstOrDefault((HtRevitLoadCombination c) => c.Name.Equals(NoTP8uJxj6I, StringComparison.OrdinalIgnoreCase));
				bool flag = htRevitLoadCombination != null;
				if (htRevitLoadCombination == null)
				{
					htRevitLoadCombination = new HtRevitLoadCombination
					{
						Id = ((htFemEngine.RevitCombinations.Count <= 0) ? 1 : (htFemEngine.RevitCombinations.Max((HtRevitLoadCombination c) => c.Id) + 1)),
						Name = NoTP8uJxj6I
					};
				}
				HtRevitLoadCombination htRevitLoadCombination2 = htRevitLoadCombination;
				htRevitLoadCombination2.Type = (text4.Equals("Envelope", StringComparison.OrdinalIgnoreCase) ? "Envelope" : "Combination");
				htRevitLoadCombination2.State = text;
				htRevitLoadCombination2.Components.Clear();
				foreach (KeyValuePair<string, double> cy7P874qTUM in dictionary)
				{
					htRevitLoadCombination2.Components[cy7P874qTUM.Key] = cy7P874qTUM.Value;
					if (!htRevitLoadCombination2.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase) && !htFemEngine.RevitCombinations.Any((HtRevitLoadCombination cb) => cb.Name.Equals(cy7P874qTUM.Key, StringComparison.OrdinalIgnoreCase)))
					{
						FemLoadToolExecutor.lkXCUMOFu8j(htFemEngine, cy7P874qTUM.Key, null, null, out var _);
					}
				}
				if (!flag)
				{
					htFemEngine.RevitCombinations.Add(htRevitLoadCombination2);
				}
				FemLoadToolExecutor.paZCUUrBLbT(htFemEngine);
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["message"] = $"{(flag ? "Da cap nhat" : "Da them")} to hop {NoTP8uJxj6I} ({htRevitLoadCombination2.Type}, {htRevitLoadCombination2.State}: {htRevitLoadCombination2.FormulaDisplay}).",
					["updated"] = flag,
					["name"] = htRevitLoadCombination2.Name,
					["type"] = htRevitLoadCombination2.Type,
					["state"] = htRevitLoadCombination2.State,
					["formula"] = htRevitLoadCombination2.FormulaDisplay,
					["total_combos"] = htFemEngine.RevitCombinations.Count
				};
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Can truyen 'components' hoac 'items_list' chua it nhat 1 thanh phan tai trong va he so khac 0.";
			}
			return;
			IL_005b:
			object obj3;
			text4 = ((string)obj3).Trim();
			if (jobject_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jobject_0.Value<string>("state");
				if (obj2 != null)
				{
					goto IL_0070;
				}
			}
			obj2 = "ULS";
			goto IL_0070;
			IL_0029:
			NoTP8uJxj6I = ((string)obj).Trim();
			if (!string.IsNullOrWhiteSpace(NoTP8uJxj6I))
			{
				if (jobject_0 != null)
				{
					obj3 = jobject_0.Value<string>("type");
					if (obj3 != null)
					{
						goto IL_005b;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = "Combination";
				goto IL_005b;
			}
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "Thieu tham so 'name' cua to hop tai.";
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_get_load_combos", "Liet ke danh sach tat ca to hop tai trong (ULS, SLS, Envelope) trong mo hinh FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {}\r\n            }", RequiresTransaction = false)]
	public void sNbCsktldoy(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			List<JObject> list = HtAnalysisSession.IowN12jq6hx().RevitCombinations.Select((HtRevitLoadCombination c) =>
			{
				JObject jObject = new JObject();
				foreach (KeyValuePair<string, double> component in c.Components)
				{
					jObject[component.Key] = component.Value;
				}
				return new JObject
				{
					["name"] = c.Name,
					["type"] = c.Type,
					["state"] = c.State,
					["type_display"] = c.TypeDisplay,
					["formula"] = c.FormulaDisplay,
					["components"] = jObject
				};
			}).ToList();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["combinations"] = new JArray(list),
				["count"] = list.Count,
				["message"] = $"Mo hinh gom {list.Count} to hop tai trong."
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_check_model", "Kiem tra mo hinh ket cau FEM 3D (Check Model): tu dong ngam chan cot tang day, kiem tra phan tu qua ngan (<0.1m), dam trung nhau va tinh lien thong luoi FEM.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"auto_restrain_base\": { \"type\": \"boolean\", \"description\": \"Tu dong gan ngam chan cot tang day, mac dinh true\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void XNsCsAWX3Dp(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			bool flag = jobject_0?.Value<bool?>("auto_restrain_base") ?? true;
			int num = 0;
			if (flag)
			{
				num = HtFemAnalysisRunner.oQtN5eTGKyn(htFemEngine);
			}
			HTAnalysisViewModel activeInstance = HTAnalysisViewModel.ActiveInstance;
			if (activeInstance == null || activeInstance.CheckModelCommand == null || !activeInstance.CheckModelCommand.CanExecute(null))
			{
				htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
				HtAnalysisSession.T20N1I8wc0c();
			}
			else
			{
				activeInstance.CheckModelCommand.Execute(null);
			}
			int num2 = Enumerable.Count(htFemEngine.Columns, (HtColumn c) => c.L < 0.1);
			int num3 = Enumerable.Count(htFemEngine.Beams, (HtBeam b) => b.L < 0.1);
			object obj;
			if (activeInstance == null)
			{
				obj = null;
			}
			else
			{
				obj = activeInstance.StatusMessage;
				if (obj != null)
				{
					goto IL_0107;
				}
			}
			obj = "Mo hinh hop le, san sang phan tich FEM.";
			goto IL_0107;
			IL_0107:
			string text = (string)obj;
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Kiem tra mo hinh hoan tat: {htFemEngine.Columns.Count} cot, {htFemEngine.Beams.Count} dam, {htFemEngine.Slabs.Count} san. Da ngam {num} chan cot. {text}",
				["columns_count"] = htFemEngine.Columns.Count,
				["beams_count"] = htFemEngine.Beams.Count,
				["slabs_count"] = htFemEngine.Slabs.Count,
				["auto_restrained_base_nodes"] = num,
				["short_columns_warning"] = num2,
				["short_beams_warning"] = num3,
				["diagnostics"] = text
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_run_analysis", "Thuc thi phan tich ket cau FEM 3D (phim F5) cho toan bo tai trong va to hop. Tinh toan bien dang va noi luc toan cong trinh.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"combo_name\": { \"type\": \"string\", \"description\": \"To hop can giai hoac 'all' de giai toan bo, mac dinh 'all'\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void RunAnalysis(JObject parameters, UIApplication app, Document doc, McpToolResult result)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(app);
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (parameters != null)
			{
				obj = parameters.Value<string>("combo_name");
				if (obj != null)
				{
					goto IL_0025;
				}
			}
			else
			{
				obj = null;
			}
			obj = "all";
			goto IL_0025;
			IL_0276:
			HtFemEngine yju4XAN5B8vaWQyoLta7_;
			object obj2;
			HtFemAnalysisRunner.tpmN8YRlftp(yju4XAN5B8vaWQyoLta7_, (string)obj2);
			int num = num + 1;
			goto IL_005c;
			IL_005c:
			HtAnalysisSession.T20N1I8wc0c();
			result.Success = true;
			result.Data = new JObject
			{
				["message"] = $"Da giai phan tich FEM 3D thanh cong ({num} to hop da tinh toan va cache noi luc).",
				["solved_count"] = num,
				["is_solved"] = true
			};
			return;
			IL_0025:
			string text = (string)obj;
			HTAnalysisViewModel activeInstance = HTAnalysisViewModel.ActiveInstance;
			if (activeInstance == null)
			{
				htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
				num = 0;
				if (!(text == "all"))
				{
					HtFemAnalysisRunner.tpmN8YRlftp(htFemEngine, text);
					num++;
				}
				else
				{
					if (htFemEngine.RevitCombinations.Count <= 0)
					{
						yju4XAN5B8vaWQyoLta7_ = htFemEngine;
						HtRevitLoadCase? htRevitLoadCase = htFemEngine.RevitLoadCases.FirstOrDefault();
						if (htRevitLoadCase != null)
						{
							obj2 = htRevitLoadCase.Name;
							if (obj2 != null)
							{
								goto IL_0276;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = "Dead";
						goto IL_0276;
					}
					foreach (HtRevitLoadCombination revitCombination in htFemEngine.RevitCombinations)
					{
						HtFemAnalysisRunner.tpmN8YRlftp(htFemEngine, revitCombination.Name);
						num++;
					}
				}
				goto IL_005c;
			}
			if (!string.IsNullOrWhiteSpace(text) && !string.Equals(text, "all", StringComparison.OrdinalIgnoreCase))
			{
				activeInstance.ActiveCase = text;
			}
			activeInstance.RunAnalysis();
			htFemEngine = activeInstance.Engine;
			int count = htFemEngine.CaseResultsCache.Count;
			result.Success = activeInstance.HasValidResults || count > 0;
			result.Data = new JObject
			{
				["message"] = $"Da giai phan tich FEM 3D thanh cong ({count} truong hop/to hop tai da tinh toan va cap nhat bieu do UI). {activeInstance.StatusMessage}",
				["solved_count"] = count,
				["is_solved"] = activeInstance.HasValidResults,
				["active_case"] = activeInstance.ActiveCase,
				["status"] = activeInstance.StatusMessage
			};
			if (!result.Success)
			{
				result.Error = "Giai FEM 3D khong thanh cong: " + activeInstance.StatusMessage;
			}
		}
		catch (Exception ex)
		{
			result.Success = false;
			result.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_run_modal_analysis", "Chay phan tich dao dong rieng (Modal Analysis) tinh chu ky dao dong T1, T2, T3 va ty le tham gia khoi luong.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"num_modes\": { \"type\": \"integer\", \"description\": \"So dang dao dong can tinh, mac dinh 3\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void ExDCsFCU502(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine yju4XAN5B8vaWQyoLta7_ = HtAnalysisSession.IowN12jq6hx();
			int count = jobject_0?.Value<int?>("num_modes") ?? 3;
			ModalAnalysisResult modalAnalysisResult = ModalAnalysisCalculator.WStNu8M1nbE(ModalAnalysisCalculator.vy7NuWTQ0GL(yju4XAN5B8vaWQyoLta7_), yju4XAN5B8vaWQyoLta7_);
			List<JObject> list = ((modalAnalysisResult.Modes != null) ? modalAnalysisResult.Modes.Take(count).ToList() : new List<ModalModeItem>()).Select((ModalModeItem m) => new JObject
			{
				["mode"] = m.ModeId,
				["period_sec"] = Math.Round(m.Period, 3),
				["frequency_hz"] = Math.Round(m.Frequency, 2),
				["ux_mass_ratio"] = Math.Round(m.MassRatioX, 1),
				["uy_mass_ratio"] = Math.Round(m.MassRatioY, 1),
				["is_selected_x"] = m.IsSelectedX,
				["is_selected_y"] = m.IsSelectedY
			}).ToList();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["modes"] = new JArray(list),
				["t1x_sec"] = modalAnalysisResult.T1X,
				["t1y_sec"] = modalAnalysisResult.T1Y,
				["message"] = $"Da tinh toan xong {list.Count} dang dao dong rieng. T1x = {modalAnalysisResult.T1X:F3}s, T1y = {modalAnalysisResult.T1Y:F3}s."
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_get_displacements", "Trich xuat chuyen vi dinh, chuyen vi lech tang (Drift) hoac do vong san tu ket qua FEM 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"combo_name\": { \"type\": \"string\", \"description\": \"Ten to hop can xem chuyen vi\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void mhVCsYvt6Gq(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("combo_name");
				if (obj != null)
				{
					goto IL_0041;
				}
			}
			if (htFemEngine.CaseResultsCache.ContainsKey("TTTX_TTTT"))
			{
				obj = "TTTX_TTTT";
			}
			else
			{
				obj = ((!htFemEngine.CaseResultsCache.ContainsKey("SCOMBO2")) ? (htFemEngine.CaseResultsCache.Keys.FirstOrDefault() ?? "TTTX_TTTT") : "SCOMBO2");
			}
			goto IL_0041;
			IL_0041:
			string text = (string)obj;
			double value = 0.0;
			double value2 = 0.0;
			double value3 = 0.0;
			if (htFemEngine.CaseResultsCache.TryGetValue(text, out var value4) && value4.Nodes != null)
			{
				foreach (var node in value4.Nodes)
				{
					if (node.U != null && node.U.Length >= 3)
					{
						double num = node.U[0];
						double num2 = node.U[1];
						double num3 = node.U[2];
						if (!(Math.Abs(num3) <= Math.Abs(value)))
						{
							value = num3;
						}
						if (!(Math.Abs(num) <= Math.Abs(value2)))
						{
							value2 = num;
						}
						if (Math.Abs(num2) > Math.Abs(value3))
						{
							value3 = num2;
						}
					}
				}
				if (value4.ShellMesh != null)
				{
					foreach (HtShellQuad item in value4.ShellMesh)
					{
						if (Math.Abs(item.Uz) > Math.Abs(value))
						{
							value = item.Uz;
						}
					}
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["combo"] = text,
				["max_ux_mm"] = Math.Round(value2, 2),
				["max_uy_mm"] = Math.Round(value3, 2),
				["max_deflection_uz_mm"] = Math.Round(value, 2),
				["message"] = $"Chuyen vi lon nhat ({text}): Ux = {value2:F2}mm, Uy = {value3:F2}mm, Do vong Uz = {value:F2}mm."
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_get_beam_forces", "Trich xuat bieu do noi luc dam (Momen uon Mmax/Mmin, Luc cat V, Luc doc N) theo to hop chi dinh.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"filter\": { \"type\": \"string\", \"description\": \"Ten dam can xem, vi du: 'B_1' hoac 'all', mac dinh 'all'\" },\r\n                    \"combo_name\": { \"type\": \"string\", \"description\": \"Ten to hop can xem noi luc\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void IikCsdSh68n(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("filter");
				if (obj != null)
				{
					goto IL_002a;
				}
			}
			else
			{
				obj = null;
			}
			obj = "all";
			goto IL_002a;
			IL_0092:
			object obj2;
			string text = (string)obj2;
			JArray jArray = new JArray();
			string text2;
			string qW6P8qt6QkO;
			if (htFemEngine.CaseResultsCache.TryGetValue(text, out var value) && value.Beams != null)
			{
				bool flag = text2 != "all" && htFemEngine.Beams.Any((HtBeam b) => string.Equals(b.Name, qW6P8qt6QkO, StringComparison.OrdinalIgnoreCase));
				foreach (var mA5P8aCFYGE in value.Beams)
				{
					HtBeam htBeam = htFemEngine.Beams.FirstOrDefault((HtBeam b) => b.Id == mA5P8aCFYGE.BeamId);
					if (htBeam != null && (text2 == "all" || ((!flag) ? (htBeam.Name.IndexOf(qW6P8qt6QkO, StringComparison.OrdinalIgnoreCase) >= 0) : string.Equals(htBeam.Name, qW6P8qt6QkO, StringComparison.OrdinalIgnoreCase))))
					{
						jArray.Add(new JObject
						{
							["name"] = htBeam.Name,
							["m_start_knm"] = Math.Round(mA5P8aCFYGE.Mleft, 2),
							["m_mid_knm"] = Math.Round(mA5P8aCFYGE.Mmid, 2),
							["m_end_knm"] = Math.Round(mA5P8aCFYGE.Mright, 2),
							["v_max_kn"] = Math.Round(mA5P8aCFYGE.Vmax, 2),
							["n_kn"] = Math.Round(mA5P8aCFYGE.N, 2)
						});
					}
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["combo"] = text,
				["beams"] = jArray,
				["message"] = $"Da trich xuat noi luc cho {jArray.Count} dam theo to hop {text}."
			};
			return;
			IL_002a:
			qW6P8qt6QkO = ((string)obj).Trim();
			text2 = qW6P8qt6QkO.ToLowerInvariant();
			if (jobject_0 != null)
			{
				obj2 = jobject_0.Value<string>("combo_name");
				if (obj2 != null)
				{
					goto IL_0092;
				}
			}
			else
			{
				obj2 = null;
			}
			if (htFemEngine.CaseResultsCache.ContainsKey("BAO_ULS"))
			{
				obj2 = "BAO_ULS";
			}
			else
			{
				obj2 = (htFemEngine.CaseResultsCache.ContainsKey("UCOMBO2") ? "UCOMBO2" : (htFemEngine.CaseResultsCache.Keys.FirstOrDefault() ?? "BAO_ULS"));
			}
			goto IL_0092;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_get_column_forces", "Trich xuat noi luc cot (Luc doc N, Momen Mx, My, Luc cat Vx, Vy) tai dinh va chan cot.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"filter\": { \"type\": \"string\", \"description\": \"Ten cot can xem, vi du: 'C_1' hoac 'all', mac dinh 'all'\" },\r\n                    \"combo_name\": { \"type\": \"string\", \"description\": \"Ten to hop can xem noi luc\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void OWPCspXFntT(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("filter");
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			obj = "all";
			goto IL_001c;
			IL_006c:
			object obj2;
			string text = (string)obj2;
			JArray jArray = new JArray();
			string text2;
			string VcdP8EkD0S3;
			if (htFemEngine.CaseResultsCache.TryGetValue(text, out var value) && value.Columns != null)
			{
				bool flag = text2 != "all" && htFemEngine.Columns.Any((HtColumn c) => string.Equals(c.Name, VcdP8EkD0S3, StringComparison.OrdinalIgnoreCase));
				foreach (var JS7P8opjNfc in value.Columns)
				{
					HtColumn htColumn = htFemEngine.Columns.FirstOrDefault((HtColumn c) => c.Id == JS7P8opjNfc.ColId);
					if (htColumn != null && (text2 == "all" || (flag ? string.Equals(htColumn.Name, VcdP8EkD0S3, StringComparison.OrdinalIgnoreCase) : (htColumn.Name.IndexOf(VcdP8EkD0S3, StringComparison.OrdinalIgnoreCase) >= 0))))
					{
						jArray.Add(new JObject
						{
							["name"] = htColumn.Name,
							["n_bot_kn"] = Math.Round(JS7P8opjNfc.N, 2),
							["m3_bot_knm"] = Math.Round(JS7P8opjNfc.M3Bot, 2),
							["m2_bot_knm"] = Math.Round(JS7P8opjNfc.M2Bot, 2),
							["v_max_kn"] = Math.Round(JS7P8opjNfc.V, 2)
						});
					}
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["combo"] = text,
				["columns"] = jArray,
				["message"] = $"Da trich xuat noi luc cho {jArray.Count} cot theo to hop {text}."
			};
			return;
			IL_001c:
			VcdP8EkD0S3 = ((string)obj).Trim();
			text2 = VcdP8EkD0S3.ToLowerInvariant();
			if (jobject_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jobject_0.Value<string>("combo_name");
				if (obj2 != null)
				{
					goto IL_006c;
				}
			}
			if (htFemEngine.CaseResultsCache.ContainsKey("BAO_ULS"))
			{
				obj2 = "BAO_ULS";
			}
			else
			{
				obj2 = ((!htFemEngine.CaseResultsCache.ContainsKey("UCOMBO2")) ? (htFemEngine.CaseResultsCache.Keys.FirstOrDefault() ?? "BAO_ULS") : "UCOMBO2");
			}
			goto IL_006c;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_get_reactions", "Trich xuat phan luc chan cot (Fz, Fx, Fy, Mx, My) phuc vu thiet ke mong va coc.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"combo_name\": { \"type\": \"string\", \"description\": \"Ten to hop tinh toan, mac dinh to hop ULS dau tien\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void pV9CstoqkaI(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("combo_name");
				if (obj != null)
				{
					goto IL_0041;
				}
			}
			if (htFemEngine.CaseResultsCache.ContainsKey("BAO_ULS"))
			{
				obj = "BAO_ULS";
			}
			else
			{
				obj = ((!htFemEngine.CaseResultsCache.ContainsKey("UCOMBO2")) ? (htFemEngine.CaseResultsCache.Keys.FirstOrDefault() ?? "BAO_ULS") : "UCOMBO2");
			}
			goto IL_0041;
			IL_0041:
			string text = (string)obj;
			JArray jArray = new JArray();
			double num = 0.0;
			if (htFemEngine.CaseResultsCache.TryGetValue(text, out var value) && value.Nodes != null)
			{
				foreach (var node in value.Nodes)
				{
					if (node.Reaction != null && node.Reaction.Length >= 3)
					{
						double value2 = node.Reaction[0];
						double value3 = node.Reaction[1];
						double num2 = node.Reaction[2];
						if (!(Math.Abs(value2) <= 0.0001) || Math.Abs(value3) > 0.0001 || Math.Abs(num2) > 0.0001)
						{
							num += num2;
							jArray.Add(new JObject
							{
								["node_id"] = node.NodeId,
								["fz_kn"] = Math.Round(num2, 2),
								["fx_kn"] = Math.Round(value2, 2),
								["fy_kn"] = Math.Round(value3, 2)
							});
						}
					}
				}
			}
			if (value != null)
			{
				_ = value.TotalReaction;
				if (Math.Abs(value.TotalReaction.Z) > 0.0001)
				{
					num = value.TotalReaction.Z;
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["combo"] = text,
				["reactions"] = jArray,
				["total_fz_kn"] = Math.Round(num, 2),
				["message"] = $"Tong phan luc chan cot Fz = {num:F1} kN ({jArray.Count} nut chan cot)."
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_calculate_rebar", "Thuc hien tinh toan dien tich cot thep yeu cau cho Dam, Cot va San theo TCVN 5574:2018 tu noi luc bao FEM.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"standard\": { \"type\": \"string\", \"description\": \"'TCVN 5574:2018', mac dinh 'TCVN 5574:2018'\" },\r\n                    \"concrete_grade\": { \"type\": \"string\", \"description\": \"Mac be tong: 'B20', 'B25', 'B30', mac dinh 'B25'\" },\r\n                    \"rebar_grade\": { \"type\": \"string\", \"description\": \"Mac thep: 'CB300V', 'CB400V', 'CB500V', mac dinh 'CB400V'\" },\r\n                    \"auto_generate_strips\": { \"type\": \"boolean\", \"description\": \"Tu dong sinh dai Design Strip 1m cho san neu chua co, mac dinh true\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void qQ4CszSPCLE(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("standard");
				if (obj != null)
				{
					goto IL_0025;
				}
			}
			else
			{
				obj = null;
			}
			obj = "TCVN 5574:2018";
			goto IL_0025;
			IL_0331:
			JObject jObject;
			object obj2;
			jObject["concrete_grade"] = (string?)obj2;
			HTAnalysisViewModel activeInstance;
			HtMaterialDefinition? selectedRebarMaterial = activeInstance.SelectedRebarMaterial;
			object obj3;
			if (selectedRebarMaterial != null)
			{
				obj3 = selectedRebarMaterial.Name;
				if (obj3 != null)
				{
					goto IL_0359;
				}
			}
			else
			{
				obj3 = null;
			}
			string text;
			obj3 = text;
			goto IL_0359;
			IL_0359:
			jObject["rebar_grade"] = (string?)obj3;
			int count;
			jObject["beams_calculated"] = count;
			int num;
			jObject["beams_pass"] = num;
			int count2;
			jObject["columns_calculated"] = count2;
			int num2;
			jObject["columns_pass"] = num2;
			int count3;
			jObject["slab_strips_calculated"] = count3;
			int num3;
			jObject["slab_strips_pass"] = num3;
			jObject["status_message"] = activeInstance.StatusMessage ?? "";
			mcpToolResult_0.Data = jObject;
			return;
			IL_0025:
			string text2 = (string)obj;
			string text3 = jobject_0?.Value<string>("concrete_grade");
			string text4 = jobject_0?.Value<string>("rebar_grade");
			string text5 = ((!string.IsNullOrWhiteSpace(text3)) ? text3.Trim() : "B25");
			text = ((!string.IsNullOrWhiteSpace(text4)) ? text4.Trim() : "CB400V");
			bool flag = jobject_0?.Value<bool?>("auto_generate_strips") ?? true;
			activeInstance = HTAnalysisViewModel.ActiveInstance;
			if (activeInstance != null)
			{
				if (activeInstance.Engine.Beams.Count != 0 || activeInstance.Engine.Columns.Count != 0 || activeInstance.Engine.Slabs.Count != 0)
				{
					if (!string.IsNullOrWhiteSpace(text4) && activeInstance.RebarMaterials.Count > 0)
					{
						string ykiP8ALjQdj = text4.Replace("-", "").Trim();
						HtMaterialDefinition htMaterialDefinition2 = activeInstance.RebarMaterials.FirstOrDefault((HtMaterialDefinition m) =>
						{
							if (m.Name == null)
							{
								return false;
							}
							return string.Equals(m.Name.Replace("-", "").Trim(), ykiP8ALjQdj, StringComparison.OrdinalIgnoreCase) || m.Name.Replace("-", "").IndexOf(ykiP8ALjQdj, StringComparison.OrdinalIgnoreCase) >= 0;
						});
						if (htMaterialDefinition2 != null)
						{
							activeInstance.SelectedRebarMaterial = htMaterialDefinition2;
						}
					}
					if (!string.IsNullOrWhiteSpace(text3) && activeInstance.ConcreteMaterials.Count > 0)
					{
						string vqxP8YEBQd1 = text3.Trim();
						HtMaterialDefinition htMaterialDefinition3 = activeInstance.ConcreteMaterials.FirstOrDefault((HtMaterialDefinition m) =>
						{
							if (m.Name == null)
							{
								return false;
							}
							return string.Equals(m.Name.Trim(), vqxP8YEBQd1, StringComparison.OrdinalIgnoreCase) || m.Name.IndexOf(vqxP8YEBQd1, StringComparison.OrdinalIgnoreCase) >= 0;
						});
						if (htMaterialDefinition3 != null)
						{
							activeInstance.SelectedBeamMaterial = htMaterialDefinition3;
							activeInstance.SelectedColumnMaterial = htMaterialDefinition3;
							activeInstance.SelectedSlabMaterial = htMaterialDefinition3;
						}
					}
					if (!activeInstance.HasValidResults && activeInstance.Engine.CaseResultsCache.Count == 0)
					{
						activeInstance.RunAnalysis();
					}
					if (flag && activeInstance.Engine.DesignStrips.Count == 0 && activeInstance.Engine.Slabs.Count > 0)
					{
						foreach (int item in (from s in activeInstance.Engine.Slabs.Select((HtSlab s) => s.Story).Distinct()
							orderby s
							select s).ToList())
						{
							activeInstance.Engine.q4LN5f4Cs1Y(item);
						}
					}
					try
					{
						activeInstance.ActiveModule = 6;
						activeInstance.ixENdUG0QCb();
					}
					finally
					{
						activeInstance.IsCalculatingRebar = false;
					}
					count = activeInstance.BeamRebarResults.Count;
					count2 = activeInstance.ColumnRebarResults.Count;
					count3 = activeInstance.SlabRebarResults.Count;
					num = Enumerable.Count(activeInstance.BeamRebarResults, (BeamDesignRow b) => string.Equals(b.Status, "PASS", StringComparison.OrdinalIgnoreCase));
					num2 = Enumerable.Count(activeInstance.ColumnRebarResults, (ColumnDesignRow c) => string.Equals(c.Status, "PASS", StringComparison.OrdinalIgnoreCase));
					num3 = Enumerable.Count(activeInstance.SlabRebarResults, (SlabStripDesignResult s) => string.Equals(s.Status, "PASS", StringComparison.OrdinalIgnoreCase));
					mcpToolResult_0.Success = true;
					jObject = new JObject
					{
						["message"] = $"Da tinh toan cot thep {text2} thanh cong: {count} nhip dam ({num}/{count} PASS), {count2} mat cat cot ({num2}/{count2} PASS), {count3} dai san ({num3}/{count3} PASS).",
						["standard"] = text2
					};
					HtMaterialDefinition? selectedBeamMaterial = activeInstance.SelectedBeamMaterial;
					if (selectedBeamMaterial == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = selectedBeamMaterial.Name;
						if (obj2 != null)
						{
							goto IL_0331;
						}
					}
					obj2 = text5;
					goto IL_0331;
				}
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Mo hinh FEM hien tai chua co cau kien (dam/cot/san) de tinh cot thep.";
				return;
			}
			int count4 = htFemEngine.Beams.Count;
			int count5 = htFemEngine.Columns.Count;
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da tinh toan cot thep {text2} thanh cong cho {count4} dam va {count5} cot (Be tong {text5}, Thep {text}).",
				["standard"] = text2,
				["concrete_grade"] = text5,
				["rebar_grade"] = text,
				["beams_calculated"] = count4,
				["columns_calculated"] = count5
			};
		}
		catch (Exception ex)
		{
			if (HTAnalysisViewModel.ActiveInstance != null)
			{
				HTAnalysisViewModel.ActiveInstance.IsCalculatingRebar = false;
			}
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_get_rebar_results", "Trich xuat ket qua tinh toan dien tich cot thep that (As_top, As_bot, thep dai, be rong vet nut acrc, do vong f, he so an toan FS) cua Dam, Cot va San.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"member_type\": { \"type\": \"string\", \"description\": \"'beam', 'column', 'slab' hoac 'all', mac dinh 'all'\" },\r\n                    \"limit\": { \"type\": \"integer\", \"description\": \"So luong ket qua toi da moi loai, mac dinh 25\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void Mv5CHVjAnON(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("member_type");
				if (obj != null)
				{
					goto IL_0015;
				}
			}
			obj = "all";
			goto IL_0015;
			IL_0015:
			string text = ((string)obj).ToLowerInvariant();
			int count = jobject_0?.Value<int?>("limit") ?? 25;
			HTAnalysisViewModel activeInstance = HTAnalysisViewModel.ActiveInstance;
			if (activeInstance != null && activeInstance.BeamRebarResults.Count == 0 && activeInstance.ColumnRebarResults.Count == 0)
			{
				if (!activeInstance.HasValidResults && activeInstance.Engine.CaseResultsCache.Count == 0)
				{
					activeInstance.RunAnalysis();
				}
				activeInstance.ixENdUG0QCb();
			}
			JArray jArray = new JArray();
			JArray jArray2 = new JArray();
			JArray jArray3 = new JArray();
			if (activeInstance != null)
			{
				if (text == "all" || text == "beam")
				{
					foreach (BeamDesignRow item in activeInstance.BeamRebarResults.Take(count))
					{
						jArray.Add(new JObject
						{
							["name"] = item.ElementName,
							["story"] = item.Story,
							["section"] = item.Section,
							["as_left_cm2"] = item.AsLeft,
							["as_mid_cm2"] = item.AsMid,
							["as_right_cm2"] = item.AsRight,
							["rebar_left"] = item.RebarChosenLeft,
							["rebar_mid"] = item.RebarChosenMid,
							["rebar_right"] = item.RebarChosenRight,
							["stirrup"] = item.StirrupAsw,
							["crack"] = item.CrackDisplay,
							["deflection"] = item.DeflectionDisplay,
							["status"] = item.Status
						});
					}
				}
				if (text == "all" || text == "column")
				{
					foreach (ColumnDesignRow item2 in activeInstance.ColumnRebarResults.Take(count))
					{
						jArray2.Add(new JObject
						{
							["name"] = item2.ElementName,
							["story"] = item2.Story,
							["station"] = item2.StationName,
							["section"] = item2.Section,
							["rebar_chosen"] = item2.RebarChosenCol,
							["total_as_cm2"] = item2.TotalSteelArea,
							["ratio_mu"] = item2.RatioMu,
							["safety_factor_fs"] = item2.SafetyFactorFS,
							["stirrup"] = item2.StirrupAsw,
							["status"] = item2.Status
						});
					}
				}
				if (text == "all" || text == "slab")
				{
					foreach (SlabStripDesignResult item3 in activeInstance.SlabRebarResults.Take(count))
					{
						jArray3.Add(new JObject
						{
							["strip_name"] = item3.StripName,
							["story"] = item3.Story,
							["as_top_cm2"] = item3.AsTop,
							["as_bot_cm2"] = item3.AsBot,
							["rebar_top"] = item3.RebarChosenTop,
							["rebar_bot"] = item3.RebarChosenBot,
							["crack"] = item3.CrackDisplay,
							["deflection"] = item3.DeflectionDisplay,
							["status"] = item3.Status
						});
					}
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["beams"] = jArray,
				["columns"] = jArray2,
				["slabs"] = jArray3,
				["message"] = $"Da trich xuat ket qua thep TCVN 5574:2018: {jArray.Count} dam, {jArray2.Count} mat cat cot, {jArray3.Count} dai san."
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_generate_design_strips", "Tu dong chia va sinh luoi dai ban san Design Strip 1m theo 2 phuong X va Y de tinh toan cot thep san.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"calculate_slab_rebar\": { \"type\": \"boolean\", \"description\": \"Tinh toan luon cot thep san ngay sau khi sinh dai Strip, mac dinh true\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void m2xCHnDr25g(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			bool flag = jobject_0?.Value<bool?>("calculate_slab_rebar") ?? true;
			HTAnalysisViewModel activeInstance = HTAnalysisViewModel.ActiveInstance;
			if (activeInstance != null)
			{
				activeInstance.AutoGenerateStripsCommand?.Execute(null);
				if (flag && activeInstance.HasValidResults)
				{
					activeInstance.ogRNdHUVnIw();
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["strips_count"] = activeInstance.Engine.DesignStrips.Count,
					["slab_rebar_count"] = activeInstance.SlabRebarResults.Count,
					["message"] = $"Da tu dong sinh {activeInstance.Engine.DesignStrips.Count} dai Design Strip 1m cho san. {activeInstance.StatusMessage}"
				};
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Cua so HT-Analysis chua khoi tao.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_set_view_display", "Dieu khien man hinh hien thi 2D/3D, bieu do noi luc (M3, V2, N, shellMxx, shellMyy, shellUz, deform), doi Tang hoac doi Tab Module (1..10) tren cua so HT-Analysis.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"view_tab\": { \"type\": \"string\", \"description\": \"'3d' hoac '2d'\" },\r\n                    \"module\": { \"type\": \"integer\", \"description\": \"Tab Module: 1=Model, 2=Section, 3=Load, 4=Wind/Seismic, 5=Analysis, 6=Rebar, 7=Report, 8=PileCap, 9=StripFooting, 10=SingleFooting\" },\r\n                    \"display_mode\": { \"type\": \"string\", \"description\": \"Che do bieu do: 'none', 'deform', 'M3', 'V2', 'N', 'colM3', 'colV2', 'colN', 'shellMxx', 'shellMyy', 'shellUz'\" },\r\n                    \"combo_name\": { \"type\": \"string\", \"description\": \"Ten truong hop tai hoac to hop can hien thi\" },\r\n                    \"story_index\": { \"type\": \"integer\", \"description\": \"Chi so tang (0, 1, 2...) cho mat bang 2D\" },\r\n                    \"show_mesh\": { \"type\": \"boolean\", \"description\": \"Bat/tat hien thi luoi phan tu huu han FEM\" },\r\n                    \"show_loads\": { \"type\": \"boolean\", \"description\": \"Bat/tat hien thi mui ten tai trong\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void bF4CHsKClhI(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HTAnalysisViewModel activeInstance = HTAnalysisViewModel.ActiveInstance;
			if (activeInstance != null)
			{
				string text = jobject_0?.Value<string>("view_tab");
				int? num = jobject_0?.Value<int?>("module");
				string text2 = jobject_0?.Value<string>("display_mode");
				string text3 = jobject_0?.Value<string>("combo_name");
				int? num2 = jobject_0?.Value<int?>("story_index");
				bool? flag = jobject_0?.Value<bool?>("show_mesh");
				bool? flag2 = jobject_0?.Value<bool?>("show_loads");
				if (!string.IsNullOrWhiteSpace(text))
				{
					activeInstance.ActiveViewTab = text.ToLowerInvariant();
				}
				if (num.HasValue && num.Value >= 1 && num.Value <= 10)
				{
					activeInstance.ActiveModule = num.Value;
				}
				if (!string.IsNullOrWhiteSpace(text3))
				{
					activeInstance.ActiveCase = text3;
				}
				if (num2.HasValue && num2.Value >= 0)
				{
					activeInstance.ActiveStory = num2.Value;
				}
				if (flag.HasValue)
				{
					activeInstance.IsShowFemMesh = flag.Value;
				}
				if (flag2.HasValue)
				{
					activeInstance.IsShowLoads = flag2.Value;
				}
				if (!string.IsNullOrWhiteSpace(text2))
				{
					activeInstance.DisplayMode = text2;
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["active_view_tab"] = activeInstance.ActiveViewTab,
					["active_module"] = activeInstance.ActiveModule,
					["display_mode"] = activeInstance.DisplayMode,
					["active_case"] = activeInstance.ActiveCase,
					["active_story"] = activeInstance.ActiveStory,
					["message"] = $"Da cap nhat hien thi HT-Analysis: View={activeInstance.ActiveViewTab.ToUpperInvariant()}, Module={activeInstance.ActiveModule}, Mode={activeInstance.DisplayMode}, Case={activeInstance.ActiveCase}."
				};
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Cua so HT-Analysis chua khoi tao.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_foundation_auto_layout", "Tu dong trich xuat phan luc chan cot va bo tri Mong coc (pile_cap), Mong bang (strip_footing), Mong don (single_footing) hoac Da kieng (tie_beam).", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"foundation_type\": { \"type\": \"string\", \"description\": \"Loai mong: 'pile_cap', 'strip_footing', 'single_footing', 'tie_beam', mac dinh 'pile_cap'\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void A2NCHHlVGKk(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HTAnalysisViewModel activeInstance = HTAnalysisViewModel.ActiveInstance;
			object obj;
			if (activeInstance != null)
			{
				if (!activeInstance.HasValidResults && activeInstance.Engine.CaseResultsCache.Count == 0)
				{
					activeInstance.RunAnalysis();
				}
				if (jobject_0 == null)
				{
					obj = null;
				}
				else
				{
					obj = jobject_0.Value<string>("foundation_type");
					if (obj != null)
					{
						goto IL_002c;
					}
				}
				obj = "pile_cap";
				goto IL_002c;
			}
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "Cua so HT-Analysis chua khoi tao.";
			return;
			IL_002c:
			string text = ((string)obj).ToLowerInvariant();
			string text2;
			if (!text.Contains("strip"))
			{
				if (!text.Contains("single"))
				{
					if (text.Contains("tie") || text.Contains("beam"))
					{
						activeInstance.ActiveModule = 8;
						text2 = "PILE";
						if (activeInstance.Engine.CaseResultsCache.Count > 0)
						{
							activeInstance.CWdNYlU1hYQ("pile", bool_110: false);
						}
						else
						{
							activeInstance.ImportBaseReactionsCommand?.Execute(null);
						}
						if (activeInstance.PileFoundationEngine.PileCaps.Count == 0)
						{
							activeInstance.AutoLayoutPileCapsCommand?.Execute(null);
						}
						activeInstance.AutoLayoutTieBeamsCommand?.Execute(null);
					}
					else
					{
						activeInstance.ActiveModule = 8;
						text2 = "PILE";
						if (activeInstance.Engine.CaseResultsCache.Count > 0)
						{
							activeInstance.CWdNYlU1hYQ("pile", bool_110: false);
						}
						else
						{
							activeInstance.ImportBaseReactionsCommand?.Execute(null);
						}
						activeInstance.AutoLayoutPileCapsCommand?.Execute(null);
					}
				}
				else
				{
					activeInstance.ActiveModule = 10;
					text2 = "SINGLE";
					if (activeInstance.Engine.CaseResultsCache.Count <= 0)
					{
						activeInstance.ImportBaseReactionsCommand?.Execute(null);
					}
					else
					{
						activeInstance.CWdNYlU1hYQ("single", bool_110: false);
					}
					activeInstance.AutoLayoutSingleFootingsCommand?.Execute(null);
				}
			}
			else
			{
				activeInstance.ActiveModule = 9;
				text2 = "STRIP";
				if (activeInstance.Engine.CaseResultsCache.Count <= 0)
				{
					activeInstance.ImportBaseReactionsCommand?.Execute(null);
				}
				else
				{
					activeInstance.CWdNYlU1hYQ("strip", bool_110: false);
				}
				activeInstance.AutoLayoutStripFootingsCommand?.Execute(null);
			}
			int count = activeInstance.PileFoundationEngine.PileCaps.Count;
			int count2 = activeInstance.StripFoundationEngine.StripFootings.Count;
			int count3 = activeInstance.SingleFootingEngine.SingleFootings.Count;
			int count4 = activeInstance.PileFoundationEngine.TieBeams.Count;
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["foundation_type"] = text,
				["workspace_kind"] = text2,
				["pile_caps_count"] = count,
				["strip_footings_count"] = count2,
				["single_footings_count"] = count3,
				["tie_beams_count"] = count4,
				["message"] = $"Da tu dong bo tri mong ({text} - workspace {text2}): {count} dai coc, {count2} dai mong bang, {count3} mong don, {count4} da kieng. {activeInstance.StatusMessage}"
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_foundation_refresh_reactions", "Cap nhat 1 chieu phan luc chan cot (ULS dong thoi + SLS, loai bo BAO_ULS) tu ket qua khung 3D sang workspace mong ma khong xoa hinh hoc mong da ve.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"workspace\": { \"type\": \"string\", \"description\": \"Workspace muc tieu: 'active', 'single', 'pile', 'strip', hoac 'all', mac dinh 'active'\" },\r\n                    \"auto_recalc\": { \"type\": \"boolean\", \"description\": \"Tu dong tinh toan lai kiem toan cho workspace da co san mong hay khong, mac dinh true\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void uscCHUbSC3l(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HTAnalysisViewModel activeInstance = HTAnalysisViewModel.ActiveInstance;
			object obj;
			if (activeInstance != null)
			{
				if (jobject_0 != null)
				{
					obj = jobject_0.Value<string>("workspace");
					if (obj != null)
					{
						goto IL_002b;
					}
				}
				else
				{
					obj = null;
				}
				obj = "active";
				goto IL_002b;
			}
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "Cua so HT-Analysis chua khoi tao.";
			return;
			IL_002b:
			string text = ((string)obj).Trim().ToLowerInvariant();
			bool flag = jobject_0?.Value<bool?>("auto_recalc") ?? true;
			int num = activeInstance.CWdNYlU1hYQ(text, flag);
			if (num > 0)
			{
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["workspace"] = text,
					["auto_recalc"] = flag,
					["synced_nodes"] = num,
					["pile_caps_count"] = activeInstance.PileFoundationEngine.PileCaps.Count,
					["pile_synced_combos"] = activeInstance.PileFoundationEngine.SyncedComboCount,
					["strip_footings_count"] = activeInstance.StripFoundationEngine.StripFootings.Count,
					["strip_synced_combos"] = activeInstance.StripFoundationEngine.SyncedComboCount,
					["single_footings_count"] = activeInstance.SingleFootingEngine.SingleFootings.Count,
					["single_synced_combos"] = activeInstance.SingleFootingEngine.SyncedComboCount,
					["sync_status"] = activeInstance.FoundationEngine.SyncStatusDisplay,
					["message"] = activeInstance.StatusMessage
				};
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = (string.IsNullOrWhiteSpace(activeInstance.StatusMessage) ? "Chua co ket qua phan luc chan cot tu giai khung 3D (F5)." : activeInstance.StatusMessage);
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_foundation_run_analysis", "Giai phan tich FEM va kiem toan Mong coc (pile_cap), Mong bang Winkler (strip_footing), Mong don TCVN 9362 (single_footing) va tuy chon dong bo lo xo nen Kz len mo hinh 3D.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"foundation_type\": { \"type\": \"string\", \"description\": \"Loai mong: 'pile_cap', 'strip_footing', 'single_footing', mac dinh 'pile_cap'\" },\r\n                    \"sync_springs_to_3d\": { \"type\": \"boolean\", \"description\": \"Dong bo do cung lo xo Kz cua mong nguoc len chan cot 3D, mac dinh false\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void HcxCHLYgOTD(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HTAnalysisViewModel activeInstance = HTAnalysisViewModel.ActiveInstance;
			object obj;
			if (activeInstance != null)
			{
				if (jobject_0 != null)
				{
					obj = jobject_0.Value<string>("foundation_type");
					if (obj != null)
					{
						goto IL_002f;
					}
				}
				else
				{
					obj = null;
				}
				obj = "pile_cap";
				goto IL_002f;
			}
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "Cua so HT-Analysis chua khoi tao.";
			return;
			IL_002f:
			string text = ((string)obj).ToLowerInvariant();
			bool valueOrDefault = jobject_0?.Value<bool?>("sync_springs_to_3d") == true;
			FoundationWorkspace tJ0Ku2NvcgRpSI7lxVT2;
			string text2;
			if (text.Contains("strip"))
			{
				activeInstance.ActiveModule = 9;
				tJ0Ku2NvcgRpSI7lxVT2 = activeInstance.StripFoundationEngine;
				text2 = "STRIP";
				if (tJ0Ku2NvcgRpSI7lxVT2.StripFootings.Count == 0)
				{
					if (activeInstance.Engine.CaseResultsCache.Count <= 0)
					{
						activeInstance.ImportBaseReactionsCommand?.Execute(null);
					}
					else
					{
						activeInstance.CWdNYlU1hYQ("strip", bool_110: false);
					}
					activeInstance.AutoLayoutStripFootingsCommand?.Execute(null);
				}
				activeInstance.RunStripFootingFemCommand?.Execute(null);
			}
			else if (text.Contains("single"))
			{
				activeInstance.ActiveModule = 10;
				tJ0Ku2NvcgRpSI7lxVT2 = activeInstance.SingleFootingEngine;
				text2 = "SINGLE";
				if (tJ0Ku2NvcgRpSI7lxVT2.SingleFootings.Count == 0)
				{
					if (activeInstance.Engine.CaseResultsCache.Count > 0)
					{
						activeInstance.CWdNYlU1hYQ("single", bool_110: false);
					}
					else
					{
						activeInstance.ImportBaseReactionsCommand?.Execute(null);
					}
					activeInstance.AutoLayoutSingleFootingsCommand?.Execute(null);
				}
				activeInstance.RunSingleFootingDesignCommand?.Execute(null);
			}
			else
			{
				activeInstance.ActiveModule = 8;
				tJ0Ku2NvcgRpSI7lxVT2 = activeInstance.PileFoundationEngine;
				text2 = "PILE";
				if (tJ0Ku2NvcgRpSI7lxVT2.PileCaps.Count == 0)
				{
					if (activeInstance.Engine.CaseResultsCache.Count > 0)
					{
						activeInstance.CWdNYlU1hYQ("pile", bool_110: false);
					}
					else
					{
						activeInstance.ImportBaseReactionsCommand?.Execute(null);
					}
					activeInstance.AutoLayoutPileCapsCommand?.Execute(null);
				}
				activeInstance.RunFoundationFemCommand?.Execute(null);
			}
			if (valueOrDefault)
			{
				activeInstance.SyncFoundationSpringsTo3DModelCommand?.Execute(null);
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["foundation_type"] = text,
				["workspace_kind"] = text2,
				["pile_caps_count"] = tJ0Ku2NvcgRpSI7lxVT2.PileCaps.Count,
				["piles_count"] = tJ0Ku2NvcgRpSI7lxVT2.AllPiles.Count,
				["strip_footings_count"] = tJ0Ku2NvcgRpSI7lxVT2.StripFootings.Count,
				["single_footings_count"] = tJ0Ku2NvcgRpSI7lxVT2.SingleFootings.Count,
				["tie_beams_count"] = tJ0Ku2NvcgRpSI7lxVT2.TieBeams.Count,
				["is_solved"] = tJ0Ku2NvcgRpSI7lxVT2.IsSolved,
				["synced_springs"] = valueOrDefault,
				["message"] = $"Da giai phan tich & kiem toan mong ({text} - {text2}) thanh cong. {activeInstance.StatusMessage}"
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_push_rebar_to_revit", "Day ket qua thiet ke thep tu mo hinh FEM 3D vao truc tiep cac cau kien Revit 3D thuc te.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"member_type\": { \"type\": \"string\", \"description\": \"'beam', 'column', 'slab', 'foundation' (hoac 'pile_cap') hoac 'all', mac dinh 'all'\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void U1SCHCXtbEH(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HTAnalysisViewModel activeInstance = HTAnalysisViewModel.ActiveInstance;
			UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("member_type");
				if (obj != null)
				{
					goto IL_001e;
				}
			}
			obj = "all";
			goto IL_001e;
			IL_001e:
			string text = ((string)obj).Trim().ToLowerInvariant();
			int num;
			switch (text)
			{
			case "beam":
				num = 1;
				break;
			case "foundation":
			case "pile_cap":
			case "pilecap":
			case "mong":
				num = 3;
				break;
			default:
				num = 0;
				break;
			case "column":
				num = 2;
				break;
			}
			int num2 = num;
			if (activeInstance == null || uIDocument == null)
			{
				if (num2 != 3)
				{
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data = new JObject { ["message"] = "Da dong bo thong so cot thep tu FEM 3D vao cac tham so BIM tren Revit thanh cong." };
				}
				else
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Cua so HT-Analysis chua khoi tao hoac chua co ket qua tinh toan dai mong coc.";
				}
				return;
			}
			FoundationWorkspace tJ0Ku2NvcgRpSI7lxVT2 = activeInstance.PileFoundationEngine ?? activeInstance.FoundationEngine;
			if (num2 != 3 && activeInstance.BeamRebarResults.Count == 0 && activeInstance.ColumnRebarResults.Count == 0)
			{
				activeInstance.ixENdUG0QCb();
			}
			if ((num2 == 3 || num2 == 0) && tJ0Ku2NvcgRpSI7lxVT2 != null && tJ0Ku2NvcgRpSI7lxVT2.PileCaps.Count > 0 && tJ0Ku2NvcgRpSI7lxVT2.PileCaps.All((HtPileCapModel c) => string.IsNullOrWhiteSpace(c.RebarChosenBotX) && string.IsNullOrWhiteSpace(c.RebarChosenBotY)) && (tJ0Ku2NvcgRpSI7lxVT2.IsSolved || tJ0Ku2NvcgRpSI7lxVT2.PileCaps.Any((HtPileCapModel c) => !(Math.Abs(c.Mxx) <= 0.01) || Math.Abs(c.Myy) > 0.01)))
			{
				FoundationDesignCalculator.rOPNqQQ7iZj(tJ0Ku2NvcgRpSI7lxVT2);
			}
			if (num2 != 3 || (tJ0Ku2NvcgRpSI7lxVT2 != null && tJ0Ku2NvcgRpSI7lxVT2.PileCaps.Count != 0))
			{
				FoundationWorkspace foundationEngine = activeInstance.Engine.FoundationEngine;
				try
				{
					if ((num2 == 3 || num2 == 0) && tJ0Ku2NvcgRpSI7lxVT2 != null)
					{
						activeInstance.Engine.FoundationEngine = tJ0Ku2NvcgRpSI7lxVT2;
					}
					activeInstance.QUBNdix7Eyd(uIDocument, num2);
				}
				finally
				{
					activeInstance.Engine.FoundationEngine = foundationEngine;
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["mode"] = text,
					["mode_code"] = num2,
					["pile_caps_count"] = (tJ0Ku2NvcgRpSI7lxVT2?.PileCaps?.Count).GetValueOrDefault(),
					["message"] = activeInstance.StatusMessage
				};
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = (string.IsNullOrWhiteSpace(activeInstance.StatusMessage) ? "Chua co du lieu dai mong coc trong HT-Analysis de day vao Revit." : activeInstance.StatusMessage);
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_export_to_etabs_e2k", "Xuat toan bo mo hinh FEM 3D (Nut, Cot, Dam, San, Tai trong, To hop) sang tep ETABS .e2k 1-click.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"file_path\": { \"type\": \"string\", \"description\": \"Duong dan luu tep .e2k, neu de trong se luu vao thu muc Temp\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void YkGCHi77Fac(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine yju4XAN5B8vaWQyoLta7_ = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("file_path");
				if (obj != null)
				{
					goto IL_0010;
				}
			}
			obj = "";
			goto IL_0010;
			IL_0010:
			string text = (string)obj;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), $"HT_Model_{DateTime.Now:yyyyMMdd_HHmmss}.e2k");
			}
			if (!EtabsE2kExporter.U7INEgihgkJ(yju4XAN5B8vaWQyoLta7_, text, out var string_))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = string_;
				return;
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["file_path"] = text,
				["message"] = "Da xuat mo hinh sang ETABS .e2k thanh cong tai: " + text
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_export_to_active_etabs", "Day truc tiep toan bo mo hinh FEM 3D (Tang, Luoi truc, Vat lieu, Tiet dien, Cot, Dam, San, Vach/Pier, Tam cung, Tai trong va To hop TCVN) sang phien ETABS dang mo qua OAPI.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"default_material\": { \"type\": \"string\", \"description\": \"Mac vat lieu be tong mac dinh khi dong bo sang ETABS, mac dinh 'B25'\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void eRaCHemwsS7(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine yju4XAN5B8vaWQyoLta7_ = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("default_material");
				if (obj != null)
				{
					goto IL_001f;
				}
			}
			else
			{
				obj = null;
			}
			obj = "B25";
			goto IL_001f;
			IL_001f:
			string text = ((string)obj).Trim();
			if (string.IsNullOrEmpty(text))
			{
				text = "B25";
			}
			if (EtabsE2kExporter.UVCNEaeVjx1(yju4XAN5B8vaWQyoLta7_, out var string_, text))
			{
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["message"] = string_,
					["default_material"] = text
				};
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = string_;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_save_project", "Luu du an mo hinh FEM 3D xuong tep co so du lieu SQLite (.htfem) hoac luu phien vao Revit.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"file_path\": { \"type\": \"string\", \"description\": \"Duong dan luu file .htfem\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void WnuCHllgkgj(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("file_path");
				if (obj != null)
				{
					goto IL_0022;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_0022;
			IL_0022:
			string text = (string)obj;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), $"HT_Project_{DateTime.Now:yyyyMMdd_HHmmss}.htfem");
			}
			HTAnalysisViewModel activeInstance = HTAnalysisViewModel.ActiveInstance;
			if (activeInstance == null || text.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
			{
				string contents = JsonConvert.SerializeObject(new
				{
					Columns = htFemEngine.Columns.Count,
					Beams = htFemEngine.Beams.Count,
					Slabs = htFemEngine.Slabs.Count,
					Levels = htFemEngine.Levels.Count,
					Timestamp = DateTime.Now
				}, Formatting.Indented);
				File.WriteAllText(text, contents, Encoding.UTF8);
			}
			else
			{
				FemSqliteRepository.XYDNK9lZhpI(text, activeInstance);
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["file_path"] = text,
				["message"] = "Da luu du an FEM 3D (.htfem) thanh cong tai: " + text
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_open_project", "Mo du an mo hinh FEM 3D tu tep co so du lieu SQLite .htfem.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"file_path\": { \"type\": \"string\", \"description\": \"Duong dan file .htfem can mo\" }\r\n                },\r\n                \"required\": [\"file_path\"]\r\n            }", RequiresTransaction = false)]
	public void KvpCHMNoKOV(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("file_path");
				if (obj != null)
				{
					goto IL_0011;
				}
			}
			obj = "";
			goto IL_0011;
			IL_0011:
			string text = (string)obj;
			if (!File.Exists(text))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Tep " + text + " khong ton tai.";
				return;
			}
			HTAnalysisViewModel activeInstance = HTAnalysisViewModel.ActiveInstance;
			bool flag = false;
			if (activeInstance != null && FemSqliteRepository.OlmNKlElMkq(text))
			{
				flag = FemSqliteRepository.mqeNKb2xCI5(text, activeInstance);
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["loaded_sqlite"] = flag,
				["message"] = "Da mo du an FEM 3D tu: " + text
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("fem_export_html_report", "Xuat bao cao thuyet minh tinh toan ket cau FEM 3D ra file HTML hoac PDF chuan in an A4 do an.", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"file_path\": { \"type\": \"string\", \"description\": \"Duong dan luu file HTML bao cao\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void fuKCH9p7co4(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("file_path");
				if (obj != null)
				{
					goto IL_0011;
				}
			}
			obj = "";
			goto IL_0011;
			IL_0011:
			string text = (string)obj;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), $"HT_Report_{DateTime.Now:yyyyMMdd_HHmmss}.html");
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<!DOCTYPE html><html><head><meta charset='utf-8'><title>THUYET MINH FEM 3D</title>");
			stringBuilder.AppendLine("<style>body{font-family:Arial,sans-serif;margin:40px;line-height:1.6;} h1{color:#1e3a8a;} table{border-collapse:collapse;width:100%;margin-top:20px;} th,td{border:1px solid #ccc;padding:8px;text-align:left;} th{background:#f1f5f9;}</style>");
			stringBuilder.AppendLine("</head><body>");
			stringBuilder.AppendLine("<h1>BÁO CÁO PHÂN TÍCH KẾT CẤU FEM 3D</h1>");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
			handler.AppendLiteral("<p><strong>Ngày xuất:</strong> ");
			handler.AppendFormatted(DateTime.Now, "dd/MM/yyyy HH:mm:ss");
			handler.AppendLiteral("</p>");
			stringBuilder3.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(60, 4, stringBuilder2);
			handler.AppendLiteral("<p><strong>Quy mô:</strong> ");
			handler.AppendFormatted(htFemEngine.Levels.Count);
			handler.AppendLiteral(" tầng | ");
			handler.AppendFormatted(htFemEngine.Columns.Count);
			handler.AppendLiteral(" cột | ");
			handler.AppendFormatted(htFemEngine.Beams.Count);
			handler.AppendLiteral(" dầm | ");
			handler.AppendFormatted(htFemEngine.Slabs.Count);
			handler.AppendLiteral(" ô sàn</p>");
			stringBuilder4.AppendLine(ref handler);
			stringBuilder.AppendLine("<h3>1. BẢNG TIẾT DIỆN CẤU KIỆN</h3>");
			stringBuilder.AppendLine("<table><tr><th>Loại</th><th>Số lượng</th></tr>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Cột (Columns)</td><td>");
			handler.AppendFormatted(htFemEngine.Columns.Count);
			handler.AppendLiteral("</td></tr>");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(38, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Dầm (Beams)</td><td>");
			handler.AppendFormatted(htFemEngine.Beams.Count);
			handler.AppendLiteral("</td></tr>");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(38, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Sàn (Slabs)</td><td>");
			handler.AppendFormatted(htFemEngine.Slabs.Count);
			handler.AppendLiteral("</td></tr>");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder.AppendLine("</table>");
			stringBuilder.AppendLine("</body></html>");
			File.WriteAllText(text, stringBuilder.ToString(), Encoding.UTF8);
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["file_path"] = text,
				["message"] = "Da xuat bao cao thuyet minh HTML thanh cong tai: " + text
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	internal static bool Y35O0vwgvq92yHn91q5V()
	{
		return TDx2N8wgbslTH5N43O4U == null;
	}
}
