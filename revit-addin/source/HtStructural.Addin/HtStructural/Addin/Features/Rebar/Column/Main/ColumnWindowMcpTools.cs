using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Events;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public static class ColumnWindowMcpTools
{
	private static bool b63CmMhLOWp;

	private static int YuqCm9S2NgV;

	internal static object HFGiEBwK9N29LjtVbOEO;

	public static string BgmC9Yyu3VO()
	{
		try
		{
			ColumnDetailingWindow SrVPdKASILh = McpUiAutomationHelper.caEClXO7P4U<ColumnDetailingWindow>();
			if (SrVPdKASILh != null)
			{
				return McpUiAutomationHelper.TaGClwl7JjL(() =>
				{
					if (!(SrVPdKASILh.DataContext is ColumnDetailingViewModel { ColumnModels: not null } columnDetailingViewModel) || columnDetailingViewModel.ColumnModels.Count == 0)
					{
						return string.Empty;
					}
					StringBuilder stringBuilder = new StringBuilder();
					ColumnGroupModel columnGroupModel2 = columnDetailingViewModel.SelectedColumnModel ?? columnDetailingViewModel.ColumnModels.FirstOrDefault();
					int value = ((columnDetailingViewModel.dxjHWZxXfRi != null) ? columnDetailingViewModel.dxjHWZxXfRi.Count : columnDetailingViewModel.ColumnModels.Sum((ColumnGroupModel c) => Math.Max(1, c?.GroupCount ?? 1)));
					stringBuilder.AppendLine("[TRẠNG THÁI LIVE CỬA SỔ VẼ THÉP CỘT V1 ĐANG MỞ]");
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(84, 3, stringBuilder2);
					handler.AppendLiteral("- Tổng số cột vật lý đang nạp: ");
					handler.AppendFormatted(value);
					handler.AppendLiteral(" chuỗi cột / chia thành ");
					handler.AppendFormatted(columnDetailingViewModel.ColumnModels.Count);
					handler.AppendLiteral(" nhóm điển hình (Toàn dự án=");
					handler.AppendFormatted(b63CmMhLOWp ? "Có" : "Theo lựa chọn");
					handler.AppendLiteral(")");
					stringBuilder3.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(64, 1, stringBuilder2);
					handler.AppendLiteral("- Chế độ Chỉ vẽ cột đại diện mỗi nhóm (DrawRepresentativeOnly): ");
					handler.AppendFormatted((!columnDetailingViewModel.DrawRepresentativeOnly) ? "TẮT (tạo thép 3D cho TẤT CẢ các cột trong nhóm)" : "BẬT (chỉ tạo 3D 1 cột đại diện/nhóm)");
					stringBuilder4.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(95, 1, stringBuilder2);
					handler.AppendLiteral("- Tab đang mở: Tab ");
					handler.AppendFormatted(columnDetailingViewModel.SelectedCanvasTabIndex + 1);
					handler.AppendLiteral(" (0=Bố trí thép 3D, 1=Bản vẽ triển khai 2D, 2=Quản lý thống kê & Xuất Excel)");
					stringBuilder5.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(25, 1, stringBuilder2);
					handler.AppendLiteral("- Cột đang chọn trên UI: ");
					object obj2;
					if (columnGroupModel2 != null)
					{
						obj2 = columnGroupModel2.HostMark;
						if (obj2 != null)
						{
							goto IL_01be;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "-";
					goto IL_01be;
					IL_01be:
					handler.AppendFormatted((string?)obj2);
					stringBuilder6.AppendLine(ref handler);
					stringBuilder.AppendLine("- Chi tiết tất cả các nhóm cột đang mở:");
					foreach (ColumnGroupModel ouRPd4cgFQx in columnDetailingViewModel.ColumnModels.Take(25))
					{
						if (ouRPd4cgFQx != null)
						{
							string value2 = ((ouRPd4cgFQx.Stories != null && ouRPd4cgFQx.Stories.Count > 0) ? string.Join(" -> ", ouRPd4cgFQx.Stories.Select((ColumnStoryModel s, int idx) =>
							{
								ColumnMainRebarItem e1PfANn6ROr4BGvUDCjF_ = ((idx >= ouRPd4cgFQx.MainRebarList.Count) ? ouRPd4cgFQx.MainRebarList.LastOrDefault() : ouRPd4cgFQx.MainRebarList[idx]);
								ColumnStirrupItem? bSw4IAn6fLWYJ4oxSRhW_ = ((idx >= ouRPd4cgFQx.StirrupList.Count) ? ouRPd4cgFQx.StirrupList.LastOrDefault() : ouRPd4cgFQx.StirrupList[idx]);
								string value5 = yyVCxt9tVsP(s, e1PfANn6ROr4BGvUDCjF_);
								string value6 = KYSCxzylOZX(bSw4IAn6fLWYJ4oxSRhW_);
								return $"{s.LevelName}[{s.SectionB:0}x{s.SectionH:0}, H={s.Height:0}: {value5}, {value6}]";
							})) : "Chưa có tầng");
							string value3 = ((ouRPd4cgFQx != columnGroupModel2) ? "" : " ★ĐANG CHỌN");
							string value4 = ((ouRPd4cgFQx.SplicePositionMode != ColumnSplicePositionMode.MidStory) ? "Chân cột" : "Giữa tầng");
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder7 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(44, 8, stringBuilder2);
							handler.AppendLiteral("  • ");
							handler.AppendFormatted(ouRPd4cgFQx.HostMark);
							handler.AppendLiteral(" (SL=");
							handler.AppendFormatted(ouRPd4cgFQx.GroupCount);
							handler.AppendLiteral(" cột, Cover=");
							handler.AppendFormatted(ouRPd4cgFQx.Cover, "0");
							handler.AppendLiteral("mm, Nối=");
							handler.AppendFormatted(ouRPd4cgFQx.LapLengthMultiplier, "0");
							handler.AppendLiteral("d @ ");
							handler.AppendFormatted(value4);
							handler.AppendLiteral(", So le=");
							handler.AppendFormatted((!ouRPd4cgFQx.EnableSoleSplicing) ? "Tắt" : "Bật");
							handler.AppendLiteral(")");
							handler.AppendFormatted(value3);
							handler.AppendLiteral(": ");
							handler.AppendFormatted(value2);
							stringBuilder7.AppendLine(ref handler);
							if (ouRPd4cgFQx.LevelBoundaries != null && ouRPd4cgFQx.LevelBoundaries.Count > 0)
							{
								List<string> list = (from b in ouRPd4cgFQx.LevelBoundaries
									where b.IsIgnored || b.IsDirectRebar || b.IsNoStagger
									select $"{b.LevelName}:{((!b.IsIgnored) ? "" : "BỏSàn ")}{((!b.IsDirectRebar) ? "" : "ĐiThẳng ")}{(b.IsNoStagger ? "KhôngSoLe" : "")}".Trim()).ToList();
								if (list.Count > 0)
								{
									stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder8 = stringBuilder2;
									handler = new StringBuilder.AppendInterpolatedStringHandler(28, 2, stringBuilder2);
									handler.AppendLiteral("    + Nút sàn tùy chỉnh (");
									handler.AppendFormatted(ouRPd4cgFQx.HostMark);
									handler.AppendLiteral("): ");
									handler.AppendFormatted(string.Join(", ", list));
									stringBuilder8.AppendLine(ref handler);
								}
							}
						}
					}
					if (columnDetailingViewModel.ColumnModels.Count > 25)
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder9 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
						handler.AppendLiteral("  ... và ");
						handler.AppendFormatted(columnDetailingViewModel.ColumnModels.Count - 25);
						handler.AppendLiteral(" nhóm cột khác.");
						stringBuilder9.AppendLine(ref handler);
					}
					return stringBuilder.ToString();
				});
			}
			return string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	[McpToolAttribute("revit_column_v1_inspect", "Module 1 (Tool Ve Thep Cot V1): Mo hoac ket noi truc tiep cua so 'HT Structural - Bo tri Thep Cot Chi Tiet' (V1), tu dong gom chuoi cot theo truc dung (X,Y) tu mong len mai (ke ca cot chua danh Mark), doc tiet dien B x H, chieu cao H, dam giao, ranh gioi san va bo thep hien tai.", "{\"type\":\"object\",\"properties\":{\"scope\":{\"type\":\"string\",\"description\":\"Pham vi nap cot: 'selected' (mac dinh), 'by_mark', 'by_section', 'by_level', 'active_view', 'all'\"},\"apply_scope\":{\"type\":\"string\",\"description\":\"Pham vi loc: 'selected_or_current', 'same_section', 'by_section', 'level', 'all'\"},\"apply_to_all\":{\"type\":\"boolean\",\"description\":\"Nap va kiem tra toan bo cac chuoi cot trong mo hinh, mac dinh false\"},\"column_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ElementId cot cu the (tuy chon)\"},\"column_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach Mark cot can kiem tra hoac nap, vi du ['C1', 'C2']\"},\"target_section\":{\"type\":\"string\",\"description\":\"Loc theo tiet dien B x H (mm), vi du '200x300', '200x400'\"},\"match_rotated_section\":{\"type\":\"boolean\",\"description\":\"Cho phep khop ca cot xoay 90 do (300x200 ~ 200x300), mac dinh true\"},\"level_name\":{\"type\":\"string\",\"description\":\"Ten tang can loc (tu dong mo rong toan bo chuoi cot thang dung chua tang do)\"},\"select_mark\":{\"type\":\"string\",\"description\":\"Chon ngay cot co Mark nay tren giao dien V1\"},\"tab_index\":{\"type\":\"integer\",\"description\":\"Chuyen sang Tab tren cua so V1: 0=Bo tri thep 3D, 1=Ban ve trien khai 2D (Shop Drawing), 2=Quan ly thong ke & Xuat Excel\"},\"mode\":{\"type\":\"string\",\"description\":\"Chuyen bang con tren Tab 0 ('General', 'Main', 'Stirrup', 'Dowel', 'Drawing', 'Config') hoac Tab ('Shop', 'Schedule')\"},\"reload_model\":{\"type\":\"boolean\",\"description\":\"Bat buoc quet lai hinh hoc tu Revit ke ca khi cua so V1 dang mo, mac dinh false\"},\"open_window\":{\"type\":\"boolean\",\"description\":\"Hien thi cua so Tool Ve Thep Cot V1 tren man hinh, mac dinh true\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG giao dien Canvas V1 gui vao khung Chat AI, mac dinh false\"}}}", RequiresTransaction = false)]
	public static void E8KC9dYsuuY(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		JObject jObject = default(JObject);
		jObject = default(JObject);
		jObject = default(JObject);
		try
		{
			ColumnDetailingViewModel DDuPp9qVqO4;
			List<ColumnGroupModel> list;
			int num;
			JArray jArray;
			StringBuilder stringBuilder;
			JObject data;
			object obj;
			if (uiapplication_0?.ActiveUIDocument != null && document_0 != null)
			{
				jObject = jobject_0;
				bool? flag;
				if (jObject != null)
				{
					JToken? jToken = jObject["open_window"];
					flag = ((jToken != null) ? new bool?(jToken.Value<bool>()) : ((bool?)null));
				}
				else
				{
					flag = null;
				}
				bool bool_ = flag ?? true;
				JObject jObject2 = jobject_0;
				bool? flag2;
				if (jObject2 == null)
				{
					flag2 = null;
				}
				else
				{
					JToken? jToken2 = jObject2["reload_model"];
					flag2 = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
				}
				bool? flag3 = flag2;
				bool valueOrDefault = flag3 == true;
				JObject jObject3 = jobject_0;
				bool? flag4;
				if (jObject3 != null)
				{
					JToken? jToken3 = jObject3["capture_preview"];
					flag4 = ((jToken3 != null) ? new bool?(jToken3.Value<bool>()) : ((bool?)null));
				}
				else
				{
					flag4 = null;
				}
				flag3 = flag4;
				bool valueOrDefault2 = flag3 == true;
				if (WTZCxiLbtr0(jobject_0, uiapplication_0, document_0, bool_, valueOrDefault, out var jpInlfsQLJ514kVo32Da_, out DDuPp9qVqO4, out var NLqPpxM2DE0, out var string_))
				{
					McpUiAutomationHelper.rORCl6dDccV(() =>
					{
						DDuPp9qVqO4.nU9H0bItX38(uiapplication_0.ActiveUIDocument);
						JObject jObject4 = jobject_0;
						object obj2;
						if (jObject4 != null)
						{
							JToken? jToken4 = jObject4["select_mark"];
							if (jToken4 != null)
							{
								obj2 = jToken4.Value<string>();
								if (obj2 != null)
								{
									goto IL_004a;
								}
							}
							else
							{
								obj2 = null;
							}
						}
						else
						{
							obj2 = null;
						}
						JObject jObject5 = jobject_0;
						if (jObject5 == null)
						{
							obj2 = null;
						}
						else
						{
							JToken? jToken5 = jObject5["column_mark"];
							obj2 = ((jToken5 != null) ? jToken5.Value<string>() : null);
						}
						goto IL_004a;
						IL_004a:
						string text2 = (string)obj2;
						if (!string.IsNullOrWhiteSpace(text2))
						{
							ColumnGroupModel columnGroupModel2 = w2dCxceEm1r(DDuPp9qVqO4.ColumnModels, text2).FirstOrDefault();
							if (columnGroupModel2 != null)
							{
								DDuPp9qVqO4.SelectedColumnModel = columnGroupModel2;
							}
						}
						else if (NLqPpxM2DE0.Count > 0 && (DDuPp9qVqO4.SelectedColumnModel == null || !NLqPpxM2DE0.Contains(DDuPp9qVqO4.SelectedColumnModel)))
						{
							DDuPp9qVqO4.SelectedColumnModel = NLqPpxM2DE0[0];
						}
						JObject jObject6 = jobject_0;
						object obj3;
						if (jObject6 != null)
						{
							JToken? jToken6 = jObject6["mode"];
							obj3 = ((jToken6 == null) ? null : jToken6.Value<string>()?.Trim());
						}
						else
						{
							obj3 = null;
						}
						string text3 = (string)obj3;
						if (!string.IsNullOrWhiteSpace(text3))
						{
							if (text3.IndexOf("shop", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								DDuPp9qVqO4.SelectedCanvasTabIndex = 1;
							}
							else if (text3.IndexOf("sched", StringComparison.OrdinalIgnoreCase) < 0 && text3.IndexOf("summary", StringComparison.OrdinalIgnoreCase) < 0 && text3.IndexOf("excel", StringComparison.OrdinalIgnoreCase) < 0)
							{
								DDuPp9qVqO4.SelectedCanvasTabIndex = 0;
								if (text3.Equals("Detail", StringComparison.OrdinalIgnoreCase))
								{
									text3 = "Main";
								}
								DDuPp9qVqO4.CurrentMode = text3;
							}
							else
							{
								DDuPp9qVqO4.SelectedCanvasTabIndex = 2;
							}
						}
						if (jobject_0?["tab_index"] != null)
						{
							int selectedCanvasTabIndex = Math.Max(0, Math.Min(2, jobject_0.Value<int>("tab_index")));
							DDuPp9qVqO4.SelectedCanvasTabIndex = selectedCanvasTabIndex;
						}
						NgWCxawiFsY(DDuPp9qVqO4);
					});
					list = ((NLqPpxM2DE0.Count <= 0) ? DDuPp9qVqO4.ColumnModels.ToList() : NLqPpxM2DE0);
					num = ((DDuPp9qVqO4.dxjHWZxXfRi == null) ? DDuPp9qVqO4.ColumnModels.Sum((ColumnGroupModel c) => Math.Max(1, c?.GroupCount ?? 1)) : DDuPp9qVqO4.dxjHWZxXfRi.Count);
					jArray = new JArray();
					stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(92, 4, stringBuilder2);
					handler.AppendLiteral("Đã kết nối Tool Vẽ Thép Cột V1 (");
					handler.AppendFormatted(list.Count);
					handler.AppendLiteral("/");
					handler.AppendFormatted(DDuPp9qVqO4.ColumnModels.Count);
					handler.AppendLiteral(" nhóm điển hình, tổng ");
					handler.AppendFormatted(num);
					handler.AppendLiteral(" chuỗi cột vật lý, Chỉ vẽ đại diện=");
					handler.AppendFormatted(DDuPp9qVqO4.DrawRepresentativeOnly ? "Bật" : "Tắt");
					handler.AppendLiteral("):");
					stringBuilder3.AppendLine(ref handler);
					foreach (ColumnGroupModel b1vPpjeJtNK in list.Take(20))
					{
						jArray.Add(DKtCmUaVf0E(b1vPpjeJtNK));
						int value = ((b1vPpjeJtNK.Stories != null) ? b1vPpjeJtNK.Stories.Count : 0);
						string value2 = ((b1vPpjeJtNK.Stories == null || b1vPpjeJtNK.Stories.Count <= 0) ? "-" : string.Join(" → ", b1vPpjeJtNK.Stories.Select((ColumnStoryModel s, int idx) =>
						{
							ColumnMainRebarItem columnMainRebarItem2 = ((idx >= b1vPpjeJtNK.MainRebarList.Count) ? b1vPpjeJtNK.MainRebarList.LastOrDefault() : b1vPpjeJtNK.MainRebarList[idx]);
							ColumnStirrupItem bSw4IAn6fLWYJ4oxSRhW_ = ((idx >= b1vPpjeJtNK.StirrupList.Count) ? b1vPpjeJtNK.StirrupList.LastOrDefault() : b1vPpjeJtNK.StirrupList[idx]);
							double value4 = SZlCmsuNCEM(s, columnMainRebarItem2);
							return $"{s.LevelName}({s.SectionB:0}x{s.SectionH:0}, H={s.Height:0}mm: {yyVCxt9tVsP(s, columnMainRebarItem2)} [{columnMainRebarItem2?.QuantityB ?? 2}x{columnMainRebarItem2?.QuantityH ?? 2}, μ={value4:0.00}%], đai {KYSCxzylOZX(bSw4IAn6fLWYJ4oxSRhW_)})";
						})));
						string value3 = ((b1vPpjeJtNK.SplicePositionMode != ColumnSplicePositionMode.MidStory) ? "Chân cột" : "Giữa tầng");
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder4 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(53, 8, stringBuilder2);
						handler.AppendLiteral("• **");
						handler.AppendFormatted(b1vPpjeJtNK.HostMark);
						handler.AppendLiteral("** (SL=");
						handler.AppendFormatted(b1vPpjeJtNK.GroupCount);
						handler.AppendLiteral(" cột, ");
						handler.AppendFormatted(value);
						handler.AppendLiteral(" tầng, Cover=");
						handler.AppendFormatted(b1vPpjeJtNK.Cover, "0");
						handler.AppendLiteral("mm, Nối=");
						handler.AppendFormatted(b1vPpjeJtNK.LapLengthMultiplier, "0");
						handler.AppendLiteral("d @ ");
						handler.AppendFormatted(value3);
						handler.AppendLiteral(", So le=");
						handler.AppendFormatted(b1vPpjeJtNK.EnableSoleSplicing ? "Bật" : "Tắt");
						handler.AppendLiteral("): ");
						handler.AppendFormatted(value2);
						stringBuilder4.AppendLine(ref handler);
					}
					if (list.Count > 20)
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder5 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder2);
						handler.AppendLiteral("... và ");
						handler.AppendFormatted(list.Count - 20);
						handler.AppendLiteral(" nhóm cột khác.");
						stringBuilder5.AppendLine(ref handler);
					}
					if (valueOrDefault2 && jpInlfsQLJ514kVo32Da_ != null)
					{
						string text = YhHCmLyVOeC(jpInlfsQLJ514kVo32Da_, DDuPp9qVqO4, "ColumnV1_Inspect");
						if (!string.IsNullOrEmpty(text))
						{
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder6 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
							handler.AppendLiteral("[OUTPUT_IMAGE]: ");
							handler.AppendFormatted(text);
							stringBuilder6.AppendLine(ref handler);
							mcpToolResult_0.Data["preview_image"] = text;
						}
					}
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data["window_open"] = jpInlfsQLJ514kVo32Da_ != null;
					data = mcpToolResult_0.Data;
					ColumnGroupModel selectedColumnModel = DDuPp9qVqO4.SelectedColumnModel;
					if (selectedColumnModel != null)
					{
						obj = selectedColumnModel.HostMark;
						if (obj != null)
						{
							goto IL_045d;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
					goto IL_045d;
				}
				mcpToolResult_0.Error = string_;
				return;
			}
			mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
			return;
			IL_045d:
			data["selected_column"] = (string?)obj;
			mcpToolResult_0.Data["active_tab_index"] = DDuPp9qVqO4.SelectedCanvasTabIndex;
			mcpToolResult_0.Data["draw_representative_only"] = DDuPp9qVqO4.DrawRepresentativeOnly;
			mcpToolResult_0.Data["total_columns_loaded"] = DDuPp9qVqO4.ColumnModels.Count;
			mcpToolResult_0.Data["total_physical_columns"] = num;
			mcpToolResult_0.Data["inspected_count"] = list.Count;
			mcpToolResult_0.Data["column_marks"] = new JArray(list.Select((ColumnGroupModel c) => c.HostMark));
			mcpToolResult_0.Data["columns"] = jArray;
			mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_column_v1_inspect: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_column_v1_modify_boundaries", "Module 2 (Tool Ve Thep Cot V1): Dieu khien 3 tuy chon xu ly nut san giua cac tang cot tren Canvas V1: (1) Bo qua san / Gop tang thong tang ('ignore_floor'), (2) Di thang thep qua san khong cat noi ('direct_rebar'), (3) Khong noi so le / Cat bang dau cung 1 cao do ('no_stagger'), hoac 'reset_all'.", "{\"type\":\"object\",\"properties\":{\"column_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach Mark cot can ap dung (bo trong = cot dang chon hoac tat ca neu apply_to_all=true)\"},\"target_section\":{\"type\":\"string\",\"description\":\"Loc theo tiet dien B x H (mm), vi du '200x300'\"},\"apply_scope\":{\"type\":\"string\",\"description\":\"Pham vi: 'selected_or_current', 'same_section', 'by_section', 'all'\"},\"apply_to_all\":{\"type\":\"boolean\",\"description\":\"Ap dung cho toan bo cac chuoi cot dang mo, mac dinh false\"},\"action\":{\"type\":\"string\",\"description\":\"Che do chinh nut san: 'set' (mac dinh - dat theo cac co ben duoi), 'ignore_floor', 'direct_rebar', 'no_stagger', 'reset_all'\"},\"reset_all\":{\"type\":\"boolean\",\"description\":\"Dat lai toan bo nut san ve mac dinh (false)\"},\"boundary_indices\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Chi so ranh gioi san 0-based (0 = san giua tang 1 va tang 2)\"},\"boundary_index\":{\"type\":\"integer\",\"description\":\"Chi so 1 ranh gioi san 0-based\"},\"level_names\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Ten tang/san can chinh, vi du ['T2', 'Tầng 2', 'L2']\"},\"level_name\":{\"type\":\"string\",\"description\":\"Ten 1 tang/san can chinh\"},\"is_ignored\":{\"type\":\"boolean\",\"description\":\"Co Bo qua san / Gop 2 tang lien ke thanh 1 tang thong tang\"},\"is_direct_rebar\":{\"type\":\"boolean\",\"description\":\"Co Thep di thang xuyen qua san (khong cat noi lap tai san nay)\"},\"is_no_stagger\":{\"type\":\"boolean\",\"description\":\"Co Khong noi so le tai san nay (cat bang dau cung 1 cao do)\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG Canvas sau khi chinh nut san, mac dinh false\"}}}", RequiresTransaction = false)]
	public static void BkoC9p4SFF8(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		JObject jObject = default(JObject);
		jObject = default(JObject);
		jObject = default(JObject);
		try
		{
			if (uiapplication_0?.ActiveUIDocument == null || document_0 == null)
			{
				mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
				return;
			}
			jObject = ((object_1 != null) ? ((JObject)((JToken)object_1).DeepClone()) : new JObject());
			jObject.Remove("level_name");
			jObject.Remove("level_names");
			jObject.Remove("story_levels");
			if (!WTZCxiLbtr0(jObject, uiapplication_0, document_0, bool_1: true, bool_2: false, out var jpInlfsQLJ514kVo32Da_, out var y52PpREIVG3, out var aBoPpJmR3M2, out var string_))
			{
				mcpToolResult_0.Error = string_;
				return;
			}
			object obj;
			if (object_1 == null)
			{
				obj = null;
			}
			else
			{
				JToken? jToken = ((JObject)object_1)["action"];
				if (jToken == null)
				{
					obj = null;
				}
				else
				{
					obj = jToken.Value<string>();
					if (obj != null)
					{
						goto IL_05bc;
					}
				}
			}
			obj = "set";
			goto IL_05bc;
			IL_05bc:
			string q67PpDNos3l = ((string)obj).Trim().ToLowerInvariant();
			if (object_1 != null)
			{
				JToken? jToken2 = ((JObject)object_1)["reset_all"];
				if (((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>())) == true)
				{
					q67PpDNos3l = "reset_all";
				}
			}
			List<int> bB1Ppv2qV9u = YeKCmCjJxqI(((JObject)object_1)?["boundary_indices"]);
			if (((JObject)object_1)?["boundary_index"] != null)
			{
				foreach (int item2 in YeKCmCjJxqI(((JObject)object_1)["boundary_index"]))
				{
					if (!bB1Ppv2qV9u.Contains(item2))
					{
						bB1Ppv2qV9u.Add(item2);
					}
				}
			}
			object obj2;
			if (object_1 != null)
			{
				obj2 = ((JObject)object_1)["level_names"];
				if (obj2 != null)
				{
					goto IL_034f;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = ((JObject)object_1)?["story_levels"];
			goto IL_034f;
			IL_034f:
			List<string> at1PpBt5QVr = kjnCmi0eJ0I(obj2);
			object obj3;
			if (object_1 == null)
			{
				obj3 = null;
			}
			else
			{
				JToken? jToken3 = ((JObject)object_1)["level_name"];
				obj3 = ((jToken3 == null) ? null : jToken3.Value<string>());
			}
			string YeoPpPOxW4M = (string)obj3;
			if (!string.IsNullOrWhiteSpace(YeoPpPOxW4M) && !at1PpBt5QVr.Any((string x) => string.Equals(x, YeoPpPOxW4M.Trim(), StringComparison.OrdinalIgnoreCase)))
			{
				at1PpBt5QVr.Add(YeoPpPOxW4M.Trim());
			}
			bool flag;
			if (flag = at1PpBt5QVr.Any((string x) => string.Equals(x, "all", StringComparison.OrdinalIgnoreCase) || x == "*"))
			{
				at1PpBt5QVr.RemoveAll((string x) => string.Equals(x, "all", StringComparison.OrdinalIgnoreCase) || x == "*");
			}
			bool d2OPpb79PL3 = !flag && (bB1Ppv2qV9u.Count > 0 || at1PpBt5QVr.Count > 0);
			bool? flag2;
			if (object_1 == null)
			{
				flag2 = null;
			}
			else
			{
				JToken? jToken4 = ((JObject)object_1)["is_ignored"];
				flag2 = ((jToken4 != null) ? new bool?(jToken4.Value<bool>()) : ((bool?)null));
			}
			bool? AThPpGVkWpm = flag2;
			bool? flag3;
			if (object_1 == null)
			{
				flag3 = null;
			}
			else
			{
				JToken? jToken5 = ((JObject)object_1)["is_direct_rebar"];
				flag3 = ((jToken5 == null) ? ((bool?)null) : new bool?(jToken5.Value<bool>()));
			}
			bool? lASPphO7r2x = flag3;
			bool? flag4;
			if (object_1 == null)
			{
				flag4 = null;
			}
			else
			{
				JToken? jToken6 = ((JObject)object_1)["is_no_stagger"];
				flag4 = ((jToken6 == null) ? ((bool?)null) : new bool?(jToken6.Value<bool>()));
			}
			bool? ViePpwiXest = flag4;
			if (q67PpDNos3l == "ignore_floor" || q67PpDNos3l == "merge_floor")
			{
				AThPpGVkWpm = AThPpGVkWpm ?? true;
			}
			else if (q67PpDNos3l == "direct_rebar" || q67PpDNos3l == "pass_through")
			{
				lASPphO7r2x = lASPphO7r2x ?? true;
			}
			else if (q67PpDNos3l == "no_stagger" || q67PpDNos3l == "equal_cut")
			{
				ViePpwiXest = ViePpwiXest ?? true;
			}
			int XmYPpQTgMQD = 0;
			List<string> OR5Pp64ZBG4 = new List<string>();
			McpUiAutomationHelper.rORCl6dDccV(() =>
			{
				y52PpREIVG3.nU9H0bItX38(uiapplication_0.ActiveUIDocument);
				foreach (ColumnGroupModel item3 in aBoPpJmR3M2)
				{
					if (item3?.LevelBoundaries != null && item3.LevelBoundaries.Count != 0)
					{
						List<ColumnLevelBoundary> list = new List<ColumnLevelBoundary>();
						if (!(q67PpDNos3l == "reset_all") || d2OPpb79PL3)
						{
							if (!d2OPpb79PL3)
							{
								list.AddRange(item3.LevelBoundaries);
							}
							else
							{
								foreach (ColumnLevelBoundary b in item3.LevelBoundaries)
								{
									int item = b.BoundaryIndex - item3.LevelBoundaries.Count;
									if ((bB1Ppv2qV9u.Contains(b.BoundaryIndex) || bB1Ppv2qV9u.Contains(item)) | at1PpBt5QVr.Any((string n) => DOvCx3aCTL0(b.LevelName, n)))
									{
										list.Add(b);
									}
								}
							}
						}
						else
						{
							list.AddRange(item3.LevelBoundaries);
						}
						if (list.Count != 0)
						{
							Dictionary<ColumnLevelBoundary, Action> dictionary = new Dictionary<ColumnLevelBoundary, Action>();
							foreach (ColumnLevelBoundary item4 in list)
							{
								dictionary[item4] = item4.OnIgnoredChanged;
								item4.OnIgnoredChanged = null;
							}
							try
							{
								foreach (ColumnLevelBoundary item5 in list)
								{
									if (!(q67PpDNos3l == "reset_all"))
									{
										if (AThPpGVkWpm.HasValue)
										{
											item5.IsIgnored = AThPpGVkWpm.Value;
										}
										if (lASPphO7r2x.HasValue)
										{
											item5.IsDirectRebar = lASPphO7r2x.Value;
										}
										if (ViePpwiXest.HasValue)
										{
											item5.IsNoStagger = ViePpwiXest.Value;
										}
									}
									else
									{
										item5.IsIgnored = false;
										item5.IsDirectRebar = false;
										item5.IsNoStagger = false;
									}
									XmYPpQTgMQD++;
								}
							}
							finally
							{
								foreach (KeyValuePair<ColumnLevelBoundary, Action> item6 in dictionary)
								{
									item6.Key.OnIgnoredChanged = item6.Value;
								}
							}
							McpUiAutomationHelper.P3SCl2S5AqM(y52PpREIVG3, typeof(ColumnDetailingViewModel), "OnLevelBoundaryChanged", item3);
							item3.a7YnrijRegA();
							QJ7CxqeQ0jU((List<ColumnGroupModel>)(object)y52PpREIVG3, item3);
							xMRCxgNWbg6(y52PpREIVG3, item3);
							OR5Pp64ZBG4.Add($"{item3.HostMark}: {item3.Stories.Count} tầng sau khi cập nhật nút sàn");
						}
					}
				}
				NgWCxawiFsY(y52PpREIVG3);
			});
			if (!d2OPpb79PL3 || XmYPpQTgMQD != 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(46, 3, stringBuilder2);
				handler.AppendLiteral("Đã cập nhật ");
				handler.AppendFormatted(XmYPpQTgMQD);
				handler.AppendLiteral(" vị trí nút sàn cho ");
				handler.AppendFormatted(aBoPpJmR3M2.Count);
				handler.AppendLiteral(" chuỗi cột (");
				handler.AppendFormatted(string.Join("; ", OR5Pp64ZBG4));
				handler.AppendLiteral(").");
				stringBuilder3.AppendLine(ref handler);
				bool? flag5;
				if (object_1 != null)
				{
					JToken? jToken7 = ((JObject)object_1)["capture_preview"];
					flag5 = ((jToken7 != null) ? new bool?(jToken7.Value<bool>()) : ((bool?)null));
				}
				else
				{
					flag5 = null;
				}
				bool? flag6 = flag5;
				if (flag6 == true && jpInlfsQLJ514kVo32Da_ != null)
				{
					string text = YhHCmLyVOeC(jpInlfsQLJ514kVo32Da_, y52PpREIVG3, "ColumnV1_Boundaries");
					if (!string.IsNullOrEmpty(text))
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder4 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
						handler.AppendLiteral("[OUTPUT_IMAGE]: ");
						handler.AppendFormatted(text);
						stringBuilder4.AppendLine(ref handler);
						mcpToolResult_0.Data["preview_image"] = text;
					}
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["modified_boundaries"] = XmYPpQTgMQD;
				mcpToolResult_0.Data["columns"] = new JArray(aBoPpJmR3M2.Select(DKtCmUaVf0E));
				mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
				return;
			}
			string text2 = string.Join(", ", aBoPpJmR3M2.Where((ColumnGroupModel c) => c?.LevelBoundaries != null).SelectMany((ColumnGroupModel c) => c.LevelBoundaries.Select((ColumnLevelBoundary b) => $"[{b.BoundaryIndex}] {b.LevelName}")).Distinct(StringComparer.OrdinalIgnoreCase));
			mcpToolResult_0.Error = "Khong tim thay ranh gioi nut san khop yeu cau. Cac nut san hien co: " + ((!string.IsNullOrEmpty(text2)) ? text2 : "(khong co)") + ".";
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_column_v1_modify_boundaries: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_column_v1_quick_layout", "Module 3 (Tool Ve Thep Cot V1): Bo tri nhanh thep doc, dai chinh, dai cau tao (C/Kin), thep cho mong va neo dinh cho 1 cot, nhom tiet dien ('200x300', '200x400'), hoac da nhom cung luc qua 'column_configs'. Ho tro xet huong xoay B x H tung cot ('prefer_axis'), pha 2 duong kinh goc + bung ('4D22+4D18'), nap thiet ke FEM 3D / TCVN, va tao thep 3D Revit ton trong co Chi ve dai dien ('draw_representative_only').", "{\"type\":\"object\",\"properties\":{\"column_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach Mark cot can bo tri (vi du ['C1', 'C2']). Neu bo trong va apply_to_all=false thi ap dung cho cot dang chon\"},\"column_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ElementId cot muc tieu\"},\"target_section\":{\"type\":\"string\",\"description\":\"Loc theo tiet dien B x H (mm), vi du '200x300', '200x400'\"},\"match_rotated_section\":{\"type\":\"boolean\",\"description\":\"Cho phep khop ca cot xoay 90 do (300x200 ~ 200x300), mac dinh true\"},\"apply_scope\":{\"type\":\"string\",\"description\":\"Pham vi ap dung: 'selected_or_current', 'same_section', 'by_section', 'level', 'all'\"},\"apply_to_all\":{\"type\":\"boolean\",\"description\":\"Ap dung cho TOAN BO cac chuoi cot trong du an/cua so, mac dinh false\"},\"column_configs\":{\"type\":\"array\",\"items\":{\"type\":\"object\"},\"description\":\"Danh sach quy tac bo tri rieng cho nhieu nhom cot/tiet dien/tang trong 1 lan goi (moi phan tu co target_section, column_marks, story_levels, main_bars/main_bar_spec, prefer_axis, nb, nh, corner_bars, side_bars, stirrups/stirrup_spec, auto_section_stirrup, cover_mm, story_overrides...)\"},\"layout_source\":{\"type\":\"string\",\"description\":\"Nguon bo tri thep: 'custom' (mac dinh - theo tham so truyen vao), 'side_rules' (ap quy tac nhan dien theo kich thuoc canh B x H), 'revit_design' (nap tu FEM 3D / TCVN / Shared Parameters tren cot Revit)\"},\"main_bars\":{\"type\":\"string\",\"description\":\"Chuoi thep chu nhanh, vi du '8D20', '10D22', '3x4 D20', '4D22+4D18'\"},\"prefer_axis\":{\"type\":\"string\",\"description\":\"Huong uu tien chia thanh thep theo tiet dien thuc te tung cot: 'long_side' (mac dinh - uu tien canh dai, vi du 6 thanh -> 3 thanh canh dai x 2 thanh canh ngan), 'short_side' (uu tien canh ngan), 'exact_bh' (giu nguyen qty_b x qty_h)\"},\"qty_b\":{\"type\":\"integer\",\"description\":\"So thanh thep tren canh B (ngang, >= 2, hoac alias nb)\"},\"qty_h\":{\"type\":\"integer\",\"description\":\"So thanh thep tren canh H (dung, >= 2, hoac alias nh)\"},\"main_dia\":{\"type\":\"string\",\"description\":\"Duong kinh thep goc/chinh, vi du 'D20', 'D22' (alias corner_dia)\"},\"corner_bars\":{\"type\":\"string\",\"description\":\"Thep 4 goc, vi du '4D20'\"},\"side_bars\":{\"type\":\"string\",\"description\":\"Thep giua canh/bung, vi du '4D16' hoac '2D16'\"},\"side_b_dia\":{\"type\":\"string\",\"description\":\"Duong kinh rieng cho thep giua canh B (tuy chon)\"},\"side_h_dia\":{\"type\":\"string\",\"description\":\"Duong kinh rieng cho thep giua canh H (tuy chon)\"},\"stirrups\":{\"type\":\"string\",\"description\":\"Chuoi thep dai chinh nhanh, vi du 'D8a100/200', 'D10a100/150', 'D8a150'\"},\"stirrup_dia\":{\"type\":\"string\",\"description\":\"Duong kinh dai chinh, vi du 'D8', 'D10'\"},\"spacing_support\":{\"type\":\"number\",\"description\":\"Buoc dai vung dau cot / vung noi s1 (mm), vi du 100\"},\"spacing_center\":{\"type\":\"number\",\"description\":\"Buoc dai vung giua cot s2 (mm), vi du 200\"},\"distribution_type\":{\"type\":\"string\",\"description\":\"Kieu phan bo dai: 'ThreeZone' (3 vung, mac dinh), 'TwoZone', 'LapZone', 'Uniform' (rai deu)\"},\"auto_section_stirrup\":{\"type\":\"string\",\"description\":\"Tu dong bo tri dai cau tao MCN khi canh co >= 3 thanh: 'none', 'auto_c' (dai C moc 180/135), 'auto_closed' (dai long kin)\"},\"structural_stirrup_dia\":{\"type\":\"string\",\"description\":\"Duong kinh dai cau tao, mac dinh bang dai chinh\"},\"cover_mm\":{\"type\":\"number\",\"description\":\"Lop be tong bao ve (mm), vi du 25 hoac 30\"},\"lap_multiplier\":{\"type\":\"number\",\"description\":\"He so chieu dai noi chong (so lan d, mac dinh 40)\"},\"splice_position\":{\"type\":\"string\",\"description\":\"Vi tri noi chong thep doc: 'Chan cot' (mac dinh) hoac 'Giua tang'\"},\"enable_sole_splicing\":{\"type\":\"boolean\",\"description\":\"Bat/tat noi thep so le 50% (Sole Splicing)\"},\"use_splice_gap_auto\":{\"type\":\"boolean\",\"description\":\"Tu dong tinh khoang cach 2 moi noi so le = 10d\"},\"splice_gap_mm\":{\"type\":\"number\",\"description\":\"Khoang cach giua 2 moi noi so le nhap tay (mm)\"},\"enable_splice_crank\":{\"type\":\"boolean\",\"description\":\"Bat/tat nhan co chai tai moi noi ke ca khi cot khong doi tiet dien\"},\"foundation_height_mm\":{\"type\":\"number\",\"description\":\"Chieu cao thep cho trong mong HM (mm), vi du 700\"},\"dowel_bend_mm\":{\"type\":\"number\",\"description\":\"Doan be ke ngang thep cho mong KM (mm), vi du 400\"},\"top_anchor_mm\":{\"type\":\"number\",\"description\":\"Doan be ke neo dinh cot KD (mm), vi du 300\"},\"anchor_top_bar_at_roof\":{\"type\":\"boolean\",\"description\":\"Bat/tat be ke neo thep cot tai dinh mai\"},\"separate_dowels\":{\"type\":\"boolean\",\"description\":\"Tach rieng thep cho mong thanh thanh doc lap\"},\"enable_dowel_stirrups\":{\"type\":\"boolean\",\"description\":\"Bo tri dai dinh vi cho doan thep cho trong mong\"},\"enable_beam_joint_stirrups\":{\"type\":\"boolean\",\"description\":\"Bo tri dai xuyen qua nut giao dam-cot\"},\"draw_representative_only\":{\"type\":\"boolean\",\"description\":\"Co Chi tao thep 3D cho 1 cot dai dien moi nhom Mark. Neu khong truyen (null) se giu nguyen trang thai checkbox tren UI; false = tao 3D cho 100% cot that; true = chi 1 cot dai dien/nhom\"},\"create_3d_rebar\":{\"type\":\"boolean\",\"description\":\"Tu dong dung thep 3D that trong Revit sau khi bo tri tren Canvas V1 (false = chi Preview 2D tren Canvas), mac dinh true\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG Canvas V1 sau khi bo tri, mac dinh true\"}}}", RequiresTransaction = false)]
	public static void KbsC9tQfqBl(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		JObject jObject = default(JObject);
		jObject = default(JObject);
		jObject = default(JObject);
		try
		{
			ColumnDetailingWindow jpInlfsQLJ514kVo32Da_;
			ColumnDetailingViewModel GUtPpyIFQM7;
			List<ColumnGroupModel> T32Ppus1RNh;
			object obj;
			if (uiapplication_0?.ActiveUIDocument != null && document_0 != null)
			{
				if (WTZCxiLbtr0(jobject_0, uiapplication_0, document_0, bool_1: true, bool_2: false, out jpInlfsQLJ514kVo32Da_, out GUtPpyIFQM7, out T32Ppus1RNh, out var string_))
				{
					jObject = jobject_0;
					if (jObject == null)
					{
						obj = null;
					}
					else
					{
						JToken? jToken = jObject["layout_source"];
						if (jToken == null)
						{
							obj = null;
						}
						else
						{
							obj = jToken.Value<string>();
							if (obj != null)
							{
								goto IL_006c;
							}
						}
					}
					obj = "custom";
					goto IL_006c;
				}
				mcpToolResult_0.Error = string_;
				return;
			}
			mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
			return;
			IL_006c:
			string qn2Pp5sjEn1 = ((string)obj).Trim().ToLowerInvariant();
			JObject jObject2 = jobject_0;
			bool? flag;
			if (jObject2 != null)
			{
				JToken? jToken2 = jObject2["create_3d_rebar"];
				flag = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
			}
			else
			{
				flag = null;
			}
			bool flag2 = flag ?? true;
			JObject jObject3 = jobject_0;
			bool? flag3;
			if (jObject3 == null)
			{
				flag3 = null;
			}
			else
			{
				JToken? jToken3 = jObject3["capture_preview"];
				flag3 = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
			}
			bool flag4 = flag3 ?? true;
			JObject jObject4 = jobject_0;
			object obj2;
			if (jObject4 != null)
			{
				obj2 = jObject4["draw_representative_only"];
				if (obj2 != null)
				{
					goto IL_00ef;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = jobject_0?["representative_only"];
			goto IL_00ef;
			IL_00ef:
			JToken hdkPpSMwJfX = (JToken)obj2;
			bool gA2PpWkLBjf = ((hdkPpSMwJfX != null) ? hdkPpSMwJfX.Value<bool>() : GUtPpyIFQM7.DrawRepresentativeOnly);
			JArray AkpPp8X6Bp2 = z17CxJfhiuO(jobject_0);
			List<ColumnGroupModel> HW1Pp7lssFe = new List<ColumnGroupModel>();
			List<string> CAlPpO2Vo8i = new List<string>();
			List<string> zuxPp1t62ic = new List<string>();
			McpUiAutomationHelper.rORCl6dDccV(() =>
			{
				GUtPpyIFQM7.nU9H0bItX38(uiapplication_0.ActiveUIDocument);
				if (hdkPpSMwJfX != null)
				{
					GUtPpyIFQM7.DrawRepresentativeOnly = gA2PpWkLBjf;
				}
				else
				{
					gA2PpWkLBjf = GUtPpyIFQM7.DrawRepresentativeOnly;
				}
				if (AkpPp8X6Bp2 == null || AkpPp8X6Bp2.Count <= 0)
				{
					foreach (ColumnGroupModel item2 in T32Ppus1RNh)
					{
						if (item2 != null)
						{
							s6RCxBtXrHF(GUtPpyIFQM7, item2, jobject_0, null, qn2Pp5sjEn1);
							item2.a7YnrijRegA();
							QJ7CxqeQ0jU((List<ColumnGroupModel>)(object)GUtPpyIFQM7, item2);
							xMRCxgNWbg6(GUtPpyIFQM7, item2);
							if (!HW1Pp7lssFe.Contains(item2))
							{
								HW1Pp7lssFe.Add(item2);
							}
							CAlPpO2Vo8i.Add(V3VCxv3hXeZ(item2));
						}
					}
				}
				else
				{
					foreach (JToken item3 in AkpPp8X6Bp2)
					{
						if (!(item3 is JObject jObject5))
						{
							continue;
						}
						JObject jObject6 = Nd9CxDpUeVv(jobject_0, jObject5);
						JToken? jToken4 = jObject6["layout_source"];
						object obj3;
						if (jToken4 == null)
						{
							obj3 = null;
						}
						else
						{
							obj3 = jToken4.Value<string>();
							if (obj3 != null)
							{
								goto IL_01b5;
							}
						}
						obj3 = qn2Pp5sjEn1;
						goto IL_01b5;
						IL_01b5:
						string string_2 = ((string)obj3).Trim().ToLowerInvariant();
						List<ColumnGroupModel> list = hlrCxbMHsZh(jObject5, GUtPpyIFQM7, T32Ppus1RNh);
						if (list.Count != 0)
						{
							List<int> list2 = YeKCmCjJxqI(jObject5["story_indices"] ?? jObject5["story_index"]);
							List<string> list3 = kjnCmi0eJ0I(jObject5["story_levels"] ?? jObject5["level_names"] ?? jObject5["level_name"]);
							bool flag5 = list2.Count > 0 || list3.Count > 0;
							foreach (ColumnGroupModel item4 in list)
							{
								if (item4 != null)
								{
									List<int> list4 = (flag5 ? qT6CxWXMrTf(item4, list2, list3) : null);
									if (!flag5 || (list4 != null && list4.Count != 0))
									{
										s6RCxBtXrHF(GUtPpyIFQM7, item4, jObject6, list4, string_2);
										if (!HW1Pp7lssFe.Contains(item4))
										{
											HW1Pp7lssFe.Add(item4);
										}
									}
								}
							}
							continue;
						}
						JToken? jToken5 = jObject5["target_section"];
						object obj4;
						if (jToken5 != null)
						{
							obj4 = jToken5.ToString();
							if (obj4 != null)
							{
								goto IL_034f;
							}
						}
						else
						{
							obj4 = null;
						}
						JToken? jToken6 = jObject5["section"];
						if (jToken6 != null)
						{
							obj4 = jToken6.ToString();
							if (obj4 != null)
							{
								goto IL_034f;
							}
						}
						else
						{
							obj4 = null;
						}
						JToken? jToken7 = jObject5["column_marks"];
						if (jToken7 == null)
						{
							obj4 = null;
						}
						else
						{
							obj4 = jToken7.ToString();
							if (obj4 != null)
							{
								goto IL_034f;
							}
						}
						JToken? jToken8 = jObject5["column_mark"];
						if (jToken8 == null)
						{
							obj4 = null;
						}
						else
						{
							obj4 = jToken8.ToString();
							if (obj4 != null)
							{
								goto IL_034f;
							}
						}
						obj4 = "rule";
						goto IL_034f;
						IL_034f:
						string item = (string)obj4;
						zuxPp1t62ic.Add(item);
					}
					foreach (ColumnGroupModel item5 in HW1Pp7lssFe)
					{
						item5.a7YnrijRegA();
						QJ7CxqeQ0jU((List<ColumnGroupModel>)(object)GUtPpyIFQM7, item5);
						xMRCxgNWbg6(GUtPpyIFQM7, item5);
						CAlPpO2Vo8i.Add(V3VCxv3hXeZ(item5));
					}
				}
				if (HW1Pp7lssFe.Count > 0)
				{
					GUtPpyIFQM7.SelectedColumnModel = HW1Pp7lssFe[0];
				}
				NgWCxawiFsY(GUtPpyIFQM7);
			});
			if (HW1Pp7lssFe.Count == 0)
			{
				string text = zLXCxC8BBi6(GUtPpyIFQM7);
				mcpToolResult_0.Error = ((zuxPp1t62ic.Count <= 0) ? ("Khong tim thay chuoi cot muc tieu de bo tri thep. Cac nhom cot hien co: " + text) : ("Khong co chuoi cot nao khop voi column_configs (" + string.Join(", ", zuxPp1t62ic) + "). Cac nhom cot hien co: " + text));
				return;
			}
			int num = 0;
			int count = CHVCx44MuX2((List<ColumnGroupModel>)(object)GUtPpyIFQM7, HW1Pp7lssFe, gA2PpWkLBjf).Count;
			if (flag2)
			{
				num = NESCxKiE3ux(document_0, (List<ColumnGroupModel>)(object)GUtPpyIFQM7, HW1Pp7lssFe, gA2PpWkLBjf);
			}
			string value = LWmCmVdLYyf(HW1Pp7lssFe);
			StringBuilder stringBuilder = new StringBuilder();
			string value2;
			if (flag2)
			{
				value2 = (gA2PpWkLBjf ? $" và dựng {num} thanh thép 3D (Chế độ: Chỉ vẽ 1 cột đại diện/nhóm — {count} cột)" : $" và dựng {num} thanh thép 3D (Chế độ: Tất cả các cột trong nhóm — {count} cột vật lý)");
			}
			else
			{
				value2 = " (Chế độ Xem trước 2D trên Canvas — chưa tạo thép 3D Revit)";
			}
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(60, 2, stringBuilder2);
			handler.AppendLiteral("Đã bố trí thép cho ");
			handler.AppendFormatted(HW1Pp7lssFe.Count);
			handler.AppendLiteral(" nhóm chuỗi cột trên Tool Vẽ Thép Cột V1");
			handler.AppendFormatted(value2);
			handler.AppendLiteral(":");
			stringBuilder3.AppendLine(ref handler);
			foreach (string item6 in CAlPpO2Vo8i)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
				handler.AppendLiteral("• ");
				handler.AppendFormatted(item6);
				stringBuilder4.AppendLine(ref handler);
			}
			if (zuxPp1t62ic.Count > 0)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
				handler.AppendLiteral("⚠\ufe0f Lưu ý: Bỏ qua cấu hình không khớp mô hình: ");
				handler.AppendFormatted(string.Join(", ", zuxPp1t62ic));
				handler.AppendLiteral(".");
				stringBuilder5.AppendLine(ref handler);
			}
			if (!string.IsNullOrWhiteSpace(value))
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendLine(value);
			}
			if (flag4 && jpInlfsQLJ514kVo32Da_ != null)
			{
				string text2 = YhHCmLyVOeC(jpInlfsQLJ514kVo32Da_, GUtPpyIFQM7, "ColumnV1_QuickLayout");
				if (!string.IsNullOrEmpty(text2))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
					handler.AppendLiteral("[OUTPUT_IMAGE]: ");
					handler.AppendFormatted(text2);
					stringBuilder6.AppendLine(ref handler);
					mcpToolResult_0.Data["preview_image"] = text2;
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["updated_columns"] = HW1Pp7lssFe.Count;
			mcpToolResult_0.Data["physical_columns_3d"] = (flag2 ? count : 0);
			mcpToolResult_0.Data["draw_representative_only"] = gA2PpWkLBjf;
			mcpToolResult_0.Data["created_3d_rebar_count"] = num;
			mcpToolResult_0.Data["columns"] = new JArray(HW1Pp7lssFe.Select(DKtCmUaVf0E));
			mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_column_v1_quick_layout: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_column_v1_detail_stories", "Module 4 (Tool Ve Thep Cot V1): Tinh chinh chi tiet thep chu (QuantityB, QuantityH, Diameter, SideBDiameter, SideHDiameter, Cover, IsDowel, HasTopAnchor), dai chinh (Diameter, SpacingSupport, SpacingCenter, DistributionType), va dai cau tao MCN (DefinedPairs C/Kin, auto_c, auto_closed, custom_pairs, clear_pairs) cho tung tang cu the, theo danh sach story_overrides, hoac sao chep giua cac tang.", "{\"type\":\"object\",\"properties\":{\"column_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach Mark cot can tinh chinh (bo trong = cot dang chon)\"},\"target_section\":{\"type\":\"string\",\"description\":\"Loc cot theo tiet dien B x H (mm), vi du '200x300'\"},\"apply_scope\":{\"type\":\"string\",\"description\":\"Pham vi cot: 'selected_or_current', 'same_section', 'by_section', 'all'\"},\"apply_to_all\":{\"type\":\"boolean\",\"description\":\"Ap dung cho toan bo cac chuoi cot dang mo, mac dinh false\"},\"story_indices\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach chi so tang 0-based (0 = tang duoi cung, -1 = tang dinh). Bo trong va khong co level_names thi ap dung cho tat ca tang\"},\"story_index\":{\"type\":\"integer\",\"description\":\"Chi so 1 tang 0-based (-1 = tang dinh)\"},\"level_names\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach ten tang can tinh chinh, vi du ['MÓNG', 'T1', 'T2']\"},\"level_name\":{\"type\":\"string\",\"description\":\"Ten 1 tang can tinh chinh\"},\"story_overrides\":{\"type\":\"array\",\"items\":{\"type\":\"object\"},\"description\":\"Danh sach cau hinh rieng tung tang trong 1 lan goi (moi phan tu co story_index/level_name + main_bars/stirrups/structural_action...)\"},\"main_bars\":{\"type\":\"string\",\"description\":\"Chuoi thep chu cho tang nay, vi du '8D22', '3x4 D20', '4D22+4D18'\"},\"prefer_axis\":{\"type\":\"string\",\"description\":\"Huong uu tien chia thanh thep: 'long_side' (mac dinh), 'short_side', 'exact_bh'\"},\"qty_b\":{\"type\":\"integer\",\"description\":\"So thanh thep tren canh B (ngang, hoac alias nb)\"},\"qty_h\":{\"type\":\"integer\",\"description\":\"So thanh thep tren canh H (dung, hoac alias nh)\"},\"main_dia\":{\"type\":\"string\",\"description\":\"Duong kinh thep goc/chinh, vi du 'D20'\"},\"corner_bars\":{\"type\":\"string\",\"description\":\"Thep 4 goc, vi du '4D20'\"},\"side_bars\":{\"type\":\"string\",\"description\":\"Thep giua canh, vi du '4D16'\"},\"side_b_dia\":{\"type\":\"string\",\"description\":\"Duong kinh rieng cho thep giua canh B\"},\"side_h_dia\":{\"type\":\"string\",\"description\":\"Duong kinh rieng cho thep giua canh H\"},\"cover_mm\":{\"type\":\"number\",\"description\":\"Lop be tong bao ve rieng cua tang nay (mm)\"},\"is_dowel\":{\"type\":\"boolean\",\"description\":\"Co be chan thep cho mong o tang duoi cung\"},\"has_top_anchor\":{\"type\":\"boolean\",\"description\":\"Co be ke neo dinh cot o tang nay\"},\"stirrups\":{\"type\":\"string\",\"description\":\"Chuoi thep dai chinh cho tang nay, vi du 'D8a100/200'\"},\"stirrup_dia\":{\"type\":\"string\",\"description\":\"Duong kinh dai chinh\"},\"spacing_support\":{\"type\":\"number\",\"description\":\"Buoc dai vung dau cot / vung noi (mm)\"},\"spacing_center\":{\"type\":\"number\",\"description\":\"Buoc dai vung giua cot (mm)\"},\"distribution_type\":{\"type\":\"string\",\"description\":\"Kieu phan bo dai: 'ThreeZone', 'TwoZone', 'LapZone', 'Uniform'\"},\"structural_action\":{\"type\":\"string\",\"description\":\"Thao tac dai cau tao MCN: 'auto_c' (tu dong cap dai C), 'auto_closed' (tu dong dai long kin), 'toggle_pair' (bat/tat cap thanh bar_idx_1 va bar_idx_2), 'custom_pairs', 'clear_pairs' (xoa dai cau tao)\"},\"bar_idx_1\":{\"type\":\"integer\",\"description\":\"Chi so thanh thep thu 1 (0-based) khi dung toggle_pair\"},\"bar_idx_2\":{\"type\":\"integer\",\"description\":\"Chi so thanh thep thu 2 (0-based) khi dung toggle_pair\"},\"pair_type\":{\"type\":\"integer\",\"description\":\"Loai dai cau tao khi toggle_pair: 0 = Dai C, 1 = Dai kin\"},\"custom_pairs\":{\"type\":\"array\",\"items\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"description\":\"Danh sach cap dai cau tao [[bar1, bar2, pairType], ...]\"},\"structural_stirrup_dia\":{\"type\":\"string\",\"description\":\"Duong kinh dai cau tao\"},\"structural_spacing_support\":{\"type\":\"number\",\"description\":\"Buoc dai cau tao vung goi (mm)\"},\"structural_spacing_center\":{\"type\":\"number\",\"description\":\"Buoc dai cau tao vung giua (mm)\"},\"copy_to_same_section\":{\"type\":\"boolean\",\"description\":\"Sao chep cau hinh tang vua chinh sang tat ca cac tang/cot co cung tiet dien B x H\"},\"draw_representative_only\":{\"type\":\"boolean\",\"description\":\"Co Chi ve cot dai dien khi create_3d_rebar=true (bo trong = giu nguyen UI)\"},\"create_3d_rebar\":{\"type\":\"boolean\",\"description\":\"Cap nhat lai thep 3D trong Revit sau khi chinh tang, mac dinh false\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG Canvas sau khi tinh chinh, mac dinh false\"}}}", RequiresTransaction = false)]
	public static void FOYC9zgJhwc(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		JObject jObject = default(JObject);
		jObject = default(JObject);
		jObject = default(JObject);
		try
		{
			if (uiapplication_0?.ActiveUIDocument == null || document_0 == null)
			{
				mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
				return;
			}
			jObject = ((jobject_0 != null) ? ((JObject)jobject_0.DeepClone()) : new JObject());
			jObject.Remove("level_name");
			jObject.Remove("level_names");
			jObject.Remove("story_levels");
			if (!WTZCxiLbtr0(jObject, uiapplication_0, document_0, bool_1: true, bool_2: false, out var jpInlfsQLJ514kVo32Da_, out var oqLPtU1FMaW, out var BUvPtiNeNaG, out var string_))
			{
				mcpToolResult_0.Error = string_;
				return;
			}
			List<int> ljUPtMs0tZk = YeKCmCjJxqI(jobject_0?["story_indices"]);
			if (jobject_0?["story_index"] != null)
			{
				foreach (int item in YeKCmCjJxqI(jobject_0["story_index"]))
				{
					if (!ljUPtMs0tZk.Contains(item))
					{
						ljUPtMs0tZk.Add(item);
					}
				}
			}
			JObject jObject2 = jobject_0;
			object obj;
			if (jObject2 != null)
			{
				obj = jObject2["level_names"];
				if (obj != null)
				{
					goto IL_024a;
				}
			}
			else
			{
				obj = null;
			}
			obj = jobject_0?["story_levels"];
			goto IL_024a;
			IL_024a:
			List<string> Vm0Pt9cbbTE = kjnCmi0eJ0I(obj);
			JObject jObject3 = jobject_0;
			object obj2;
			if (jObject3 == null)
			{
				obj2 = null;
			}
			else
			{
				JToken? jToken = jObject3["level_name"];
				obj2 = ((jToken == null) ? null : jToken.Value<string>());
			}
			string DwyPtHUmlyH = (string)obj2;
			if (!string.IsNullOrWhiteSpace(DwyPtHUmlyH) && !Vm0Pt9cbbTE.Any((string x) => string.Equals(x, DwyPtHUmlyH.Trim(), StringComparison.OrdinalIgnoreCase)))
			{
				Vm0Pt9cbbTE.Add(DwyPtHUmlyH.Trim());
			}
			bool flag;
			if (flag = Vm0Pt9cbbTE.Any((string x) => string.Equals(x, "all", StringComparison.OrdinalIgnoreCase) || x == "*"))
			{
				Vm0Pt9cbbTE.RemoveAll((string x) => string.Equals(x, "all", StringComparison.OrdinalIgnoreCase) || x == "*");
			}
			bool hPGPtxf0MQW = !flag && (ljUPtMs0tZk.Count > 0 || Vm0Pt9cbbTE.Count > 0);
			JArray W7JPteA7kZr = jobject_0?["story_overrides"] as JArray;
			JObject jObject4 = jobject_0;
			bool? flag2;
			if (jObject4 == null)
			{
				flag2 = null;
			}
			else
			{
				JToken? jToken2 = jObject4["copy_to_same_section"];
				flag2 = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
			}
			bool? flag3 = flag2;
			bool ytqPtmkMx3l = flag3 == true;
			JObject jObject5 = jobject_0;
			bool? flag4;
			if (jObject5 == null)
			{
				flag4 = null;
			}
			else
			{
				JToken? jToken3 = jObject5["copy_to_all_columns"];
				flag4 = ((jToken3 != null) ? new bool?(jToken3.Value<bool>()) : ((bool?)null));
			}
			flag3 = flag4;
			bool ggfPtNPoMjJ = flag3 == true;
			JObject jObject6 = jobject_0;
			bool? flag5;
			if (jObject6 != null)
			{
				JToken? jToken4 = jObject6["create_3d_rebar"];
				flag5 = ((jToken4 == null) ? ((bool?)null) : new bool?(jToken4.Value<bool>()));
			}
			else
			{
				flag5 = null;
			}
			flag3 = flag5;
			bool valueOrDefault = flag3 == true;
			JObject jObject7 = jobject_0;
			bool? flag6;
			if (jObject7 == null)
			{
				flag6 = null;
			}
			else
			{
				JToken? jToken5 = jObject7["capture_preview"];
				flag6 = ((jToken5 != null) ? new bool?(jToken5.Value<bool>()) : ((bool?)null));
			}
			flag3 = flag6;
			bool valueOrDefault2 = flag3 == true;
			JObject jObject8 = jobject_0;
			object obj3;
			if (jObject8 != null)
			{
				obj3 = jObject8["draw_representative_only"];
				if (obj3 != null)
				{
					goto IL_03ce;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = jobject_0?["representative_only"];
			goto IL_03ce;
			IL_03ce:
			JToken JHDPtLveZLI = (JToken)obj3;
			bool l9CPtCU9Xwg = ((JHDPtLveZLI == null) ? oqLPtU1FMaW.DrawRepresentativeOnly : JHDPtLveZLI.Value<bool>());
			int Fl9PtllMso6 = 0;
			List<ColumnGroupModel> YSOPtjDYYVq = new List<ColumnGroupModel>();
			McpUiAutomationHelper.rORCl6dDccV(() =>
			{
				oqLPtU1FMaW.nU9H0bItX38(uiapplication_0.ActiveUIDocument);
				if (JHDPtLveZLI != null)
				{
					oqLPtU1FMaW.DrawRepresentativeOnly = l9CPtCU9Xwg;
				}
				else
				{
					l9CPtCU9Xwg = oqLPtU1FMaW.DrawRepresentativeOnly;
				}
				foreach (ColumnGroupModel item2 in BUvPtiNeNaG)
				{
					if (item2?.Stories != null && item2.Stories.Count != 0)
					{
						List<int> list2 = new List<int>();
						if (W7JPteA7kZr == null || W7JPteA7kZr.Count <= 0)
						{
							List<int> list3 = qT6CxWXMrTf(item2, ljUPtMs0tZk, Vm0Pt9cbbTE);
							if (hPGPtxf0MQW && list3.Count == 0)
							{
								continue;
							}
							zHLCxXraJBk(oqLPtU1FMaW, item2, jobject_0);
							t8ICxGCsItk(oqLPtU1FMaW, item2, jobject_0, list3);
							foreach (int item3 in list3)
							{
								if (!list2.Contains(item3))
								{
									list2.Add(item3);
								}
								Fl9PtllMso6++;
							}
						}
						else
						{
							zHLCxXraJBk(oqLPtU1FMaW, item2, jobject_0);
							foreach (JToken item4 in W7JPteA7kZr)
							{
								if (item4 is JObject jObject9)
								{
									List<int> list4 = YeKCmCjJxqI(jObject9["story_indices"] ?? jObject9["story_index"]);
									List<string> list5 = kjnCmi0eJ0I(jObject9["level_names"] ?? jObject9["story_levels"] ?? jObject9["level_name"]);
									bool num2 = list4.Count > 0 || list5.Count > 0;
									List<int> list6 = qT6CxWXMrTf(item2, list4, list5);
									if (!num2 || list6.Count != 0)
									{
										t8ICxGCsItk(oqLPtU1FMaW, item2, jObject9, list6);
										foreach (int item5 in list6)
										{
											if (!list2.Contains(item5))
											{
												list2.Add(item5);
											}
											Fl9PtllMso6++;
										}
									}
								}
							}
						}
						if (list2.Count != 0)
						{
							if (ytqPtmkMx3l)
							{
								foreach (int item6 in list2)
								{
									nOJCx8VVyqM(item2, item6);
									foreach (ColumnGroupModel item7 in Pr1Cx5rfQBk(oqLPtU1FMaW, item2, item6))
									{
										if (!YSOPtjDYYVq.Contains(item7))
										{
											YSOPtjDYYVq.Add(item7);
										}
									}
								}
							}
							if (ggfPtNPoMjJ)
							{
								foreach (int item8 in list2)
								{
									foreach (ColumnGroupModel item9 in vkmCxu4JQAZ(oqLPtU1FMaW, item2, item8))
									{
										if (!YSOPtjDYYVq.Contains(item9))
										{
											YSOPtjDYYVq.Add(item9);
										}
									}
								}
							}
							item2.a7YnrijRegA();
							QJ7CxqeQ0jU((List<ColumnGroupModel>)(object)oqLPtU1FMaW, item2);
							xMRCxgNWbg6(oqLPtU1FMaW, item2);
							if (!YSOPtjDYYVq.Contains(item2))
							{
								YSOPtjDYYVq.Add(item2);
							}
						}
					}
				}
				NgWCxawiFsY(oqLPtU1FMaW);
			});
			if (!hPGPtxf0MQW || Fl9PtllMso6 != 0)
			{
				List<ColumnGroupModel> list = ((YSOPtjDYYVq.Count > 0) ? YSOPtjDYYVq : BUvPtiNeNaG);
				int num = 0;
				if (valueOrDefault && list.Count > 0)
				{
					num = NESCxKiE3ux(document_0, (List<ColumnGroupModel>)(object)oqLPtU1FMaW, list, l9CPtCU9Xwg);
				}
				string value = LWmCmVdLYyf(list);
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(51, 3, stringBuilder2);
				handler.AppendLiteral("Đã tinh chỉnh ");
				handler.AppendFormatted(Fl9PtllMso6);
				handler.AppendLiteral(" phân đoạn tầng trên ");
				handler.AppendFormatted(list.Count);
				handler.AppendLiteral(" nhóm chuỗi cột");
				handler.AppendFormatted(valueOrDefault ? $" và cập nhật {num} thanh thép 3D (Chỉ vẽ đại diện={((!l9CPtCU9Xwg) ? "Tắt" : "Bật")})" : "");
				handler.AppendLiteral(".");
				stringBuilder3.AppendLine(ref handler);
				if (!string.IsNullOrWhiteSpace(value))
				{
					stringBuilder.AppendLine();
					stringBuilder.AppendLine(value);
				}
				if (valueOrDefault2 && jpInlfsQLJ514kVo32Da_ != null)
				{
					string text = YhHCmLyVOeC(jpInlfsQLJ514kVo32Da_, oqLPtU1FMaW, "ColumnV1_DetailStories");
					if (!string.IsNullOrEmpty(text))
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder4 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
						handler.AppendLiteral("[OUTPUT_IMAGE]: ");
						handler.AppendFormatted(text);
						stringBuilder4.AppendLine(ref handler);
						mcpToolResult_0.Data["preview_image"] = text;
					}
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["updated_stories"] = Fl9PtllMso6;
				mcpToolResult_0.Data["draw_representative_only"] = l9CPtCU9Xwg;
				mcpToolResult_0.Data["created_3d_rebar_count"] = num;
				mcpToolResult_0.Data["columns"] = new JArray(list.Select(DKtCmUaVf0E));
				mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
				return;
			}
			string text2 = string.Join(", ", BUvPtiNeNaG.Where((ColumnGroupModel c) => c?.Stories != null).SelectMany((ColumnGroupModel c) => c.Stories.Select((ColumnStoryModel s, int idx) => $"[{idx}] {s.LevelName}")).Distinct(StringComparer.OrdinalIgnoreCase));
			mcpToolResult_0.Error = "Khong tim thay tang khop yeu cau. Cac tang hien co: " + text2;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_column_v1_detail_stories: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_column_v1_manage_3d_rebar", "Module 5 (Tool Ve Thep Cot V1): Tao thep 3D that trong Revit ('create_3d'), xoa thep 3D cua cot ('delete_3d'), hoac luu/nap/xoa cau hinh .columncfg & SQLite ('save_config', 'load_config', 'delete_config').", "{\"type\":\"object\",\"properties\":{\"action\":{\"type\":\"string\",\"description\":\"Thao tac: 'create_3d' (mac dinh), 'delete_3d', 'save_config', 'load_config', 'delete_config'\"},\"column_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach Mark cot can thuc hien (bo trong = cot dang chon hoac tat ca neu apply_to_all=true)\"},\"target_section\":{\"type\":\"string\",\"description\":\"Loc theo tiet dien B x H (mm), vi du '200x300'\"},\"apply_scope\":{\"type\":\"string\",\"description\":\"Pham vi: 'selected_or_current', 'same_section', 'by_section', 'all'\"},\"apply_to_all\":{\"type\":\"boolean\",\"description\":\"Ap dung cho toan bo cac chuoi cot dang mo, mac dinh false\"},\"draw_representative_only\":{\"type\":\"boolean\",\"description\":\"Co Chi ve thep 3D cho 1 cot dai dien moi nhom Mark (bo trong = giu nguyen trang thai checkbox tren UI)\"},\"group_rebar_per_column\":{\"type\":\"boolean\",\"description\":\"Gom toan bo thep 3D cua moi cot thanh Revit Group\"},\"config_folder_path\":{\"type\":\"string\",\"description\":\"Duong dan thu muc luu/nap file cau hinh .columncfg tuy chon\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG Canvas sau khi thuc hien, mac dinh false\"}}}", RequiresTransaction = false)]
	public static void I74CxVdPmjX(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (uiapplication_0?.ActiveUIDocument == null || document_0 == null)
			{
				mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
				return;
			}
			object obj;
			if (WTZCxiLbtr0(jobject_0, uiapplication_0, document_0, bool_1: true, bool_2: false, out var jpInlfsQLJ514kVo32Da_, out var nGsPtRDMsBu, out var gHwPtBxhv2v, out var string_))
			{
				if (jobject_0 != null)
				{
					JToken? jToken = jobject_0["action"];
					if (jToken == null)
					{
						obj = null;
					}
					else
					{
						obj = jToken.Value<string>();
						if (obj != null)
						{
							goto IL_0302;
						}
					}
				}
				else
				{
					obj = null;
				}
				obj = "create_3d";
				goto IL_0302;
			}
			mcpToolResult_0.Error = string_;
			return;
			IL_0302:
			string text = ((string)obj).Trim().ToLowerInvariant();
			object obj2;
			if (jobject_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jobject_0["draw_representative_only"];
				if (obj2 != null)
				{
					goto IL_031d;
				}
			}
			obj2 = jobject_0?["representative_only"];
			goto IL_031d;
			IL_031d:
			JToken geDPtDCMm4j = (JToken)obj2;
			bool re7Ptbr4rku = ((geDPtDCMm4j == null) ? nGsPtRDMsBu.DrawRepresentativeOnly : geDPtDCMm4j.Value<bool>());
			bool? flag;
			if (jobject_0 == null)
			{
				flag = null;
			}
			else
			{
				JToken? jToken2 = jobject_0["group_rebar_per_column"];
				flag = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
			}
			bool? iqGPtvZcECR = flag;
			object obj3;
			if (jobject_0 == null)
			{
				obj3 = null;
			}
			else
			{
				JToken? jToken3 = jobject_0["config_folder_path"];
				obj3 = ((jToken3 != null) ? jToken3.Value<string>() : null);
			}
			string DdKPtJorbKH = (string)obj3;
			McpUiAutomationHelper.rORCl6dDccV(() =>
			{
				nGsPtRDMsBu.nU9H0bItX38(uiapplication_0.ActiveUIDocument);
				if (!string.IsNullOrWhiteSpace(DdKPtJorbKH))
				{
					try
					{
						Directory.CreateDirectory(DdKPtJorbKH);
						nGsPtRDMsBu.ConfigFolderPath = DdKPtJorbKH;
					}
					catch
					{
					}
				}
				if (geDPtDCMm4j == null)
				{
					re7Ptbr4rku = nGsPtRDMsBu.DrawRepresentativeOnly;
				}
				else
				{
					nGsPtRDMsBu.DrawRepresentativeOnly = re7Ptbr4rku;
				}
				if (iqGPtvZcECR.HasValue)
				{
					foreach (ColumnGroupModel item in gHwPtBxhv2v)
					{
						if (item != null)
						{
							item.GroupRebarPerColumn = iqGPtvZcECR.Value;
							QJ7CxqeQ0jU((List<ColumnGroupModel>)(object)nGsPtRDMsBu, item);
						}
					}
				}
			});
			StringBuilder stringBuilder = new StringBuilder();
			int icNPtGGQ1OR = 0;
			bool? flag2;
			bool? flag3;
			switch (text)
			{
			case "delete_3d":
			case "delete_rebar":
			case "clear_3d":
			{
				icNPtGGQ1OR = QTyCxENJt88(document_0, (List<ColumnGroupModel>)(object)nGsPtRDMsBu, gHwPtBxhv2v, re7Ptbr4rku);
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder8 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(38, 2, stringBuilder2);
				handler.AppendLiteral("Đã xóa ");
				handler.AppendFormatted(icNPtGGQ1OR);
				handler.AppendLiteral(" thanh thép 3D khỏi các cột (");
				handler.AppendFormatted(string.Join(", ", gHwPtBxhv2v.Select((ColumnGroupModel c) => c.HostMark)));
				handler.AppendLiteral(").");
				stringBuilder8.AppendLine(ref handler);
				mcpToolResult_0.Data["deleted_3d_rebar_count"] = icNPtGGQ1OR;
				goto IL_00f2;
			}
			case "load_config":
			case "load":
			{
				McpUiAutomationHelper.rORCl6dDccV(() =>
				{
					foreach (ColumnGroupModel item2 in gHwPtBxhv2v)
					{
						if ((bool)(McpUiAutomationHelper.P3SCl2S5AqM(nGsPtRDMsBu, typeof(ColumnDetailingViewModel), "TryLoadColumnConfig", item2, true) ?? ((object)false)))
						{
							item2.a7YnrijRegA();
							QJ7CxqeQ0jU((List<ColumnGroupModel>)(object)nGsPtRDMsBu, item2);
							icNPtGGQ1OR++;
						}
					}
					NgWCxawiFsY(nGsPtRDMsBu);
				});
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(36, 2, stringBuilder2);
				handler.AppendLiteral("Đã nạp lại cấu hình cho ");
				handler.AppendFormatted(icNPtGGQ1OR);
				handler.AppendLiteral("/");
				handler.AppendFormatted(gHwPtBxhv2v.Count);
				handler.AppendLiteral(" chuỗi cột.");
				stringBuilder6.AppendLine(ref handler);
				goto IL_00f2;
			}
			case "delete_config":
			{
				McpUiAutomationHelper.rORCl6dDccV(() =>
				{
					foreach (ColumnGroupModel item3 in gHwPtBxhv2v)
					{
						if (!string.IsNullOrEmpty(nGsPtRDMsBu.ConfigFolderPath))
						{
							List<Element> ienumerable_ = aNHCxOyXPjg(item3);
							ColumnConfigRepository.eDTsLfBhvna(nGsPtRDMsBu.ConfigFolderPath, item3.HostMark, ienumerable_);
							icNPtGGQ1OR++;
						}
					}
					NgWCxawiFsY(nGsPtRDMsBu);
				});
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
				handler.AppendLiteral("Đã xóa file cấu hình của ");
				handler.AppendFormatted(icNPtGGQ1OR);
				handler.AppendLiteral(" chuỗi cột.");
				stringBuilder5.AppendLine(ref handler);
				goto IL_00f2;
			}
			default:
				mcpToolResult_0.Error = "Action '" + text + "' khong hop le. Dung: 'create_3d', 'delete_3d', 'save_config', 'load_config', 'delete_config'.";
				break;
			case "create_3d":
			case "create":
			case "apply":
			{
				int count = CHVCx44MuX2((List<ColumnGroupModel>)(object)nGsPtRDMsBu, gHwPtBxhv2v, re7Ptbr4rku).Count;
				icNPtGGQ1OR = NESCxKiE3ux(document_0, (List<ColumnGroupModel>)(object)nGsPtRDMsBu, gHwPtBxhv2v, re7Ptbr4rku);
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(100, 5, stringBuilder2);
				handler.AppendLiteral("Đã dựng thành công ");
				handler.AppendFormatted(icNPtGGQ1OR);
				handler.AppendLiteral(" thanh thép 3D trong Revit cho ");
				handler.AppendFormatted(gHwPtBxhv2v.Count);
				handler.AppendLiteral(" nhóm chuỗi cột (");
				handler.AppendFormatted(count);
				handler.AppendLiteral(" cột vật lý, Chỉ vẽ đại diện=");
				handler.AppendFormatted(re7Ptbr4rku ? "Bật" : "Tắt");
				handler.AppendLiteral(": ");
				handler.AppendFormatted(string.Join(", ", gHwPtBxhv2v.Select((ColumnGroupModel c) => c.HostMark)));
				handler.AppendLiteral(").");
				stringBuilder4.AppendLine(ref handler);
				mcpToolResult_0.Data["created_3d_rebar_count"] = icNPtGGQ1OR;
				mcpToolResult_0.Data["physical_columns_3d"] = count;
				goto IL_00f2;
			}
			case "save_config":
			case "save":
				{
					McpUiAutomationHelper.rORCl6dDccV(() =>
					{
						foreach (ColumnGroupModel item4 in gHwPtBxhv2v)
						{
							QJ7CxqeQ0jU((List<ColumnGroupModel>)(object)nGsPtRDMsBu, item4);
							xMRCxgNWbg6(nGsPtRDMsBu, item4);
							icNPtGGQ1OR++;
						}
						NgWCxawiFsY(nGsPtRDMsBu);
					});
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(31, 1, stringBuilder2);
					handler.AppendLiteral("Đã lưu cấu hình cho ");
					handler.AppendFormatted(icNPtGGQ1OR);
					handler.AppendLiteral(" chuỗi cột.");
					stringBuilder3.AppendLine(ref handler);
					goto IL_00f2;
				}
				IL_00f2:
				if (jobject_0 != null)
				{
					JToken? jToken4 = jobject_0["capture_preview"];
					flag2 = ((jToken4 != null) ? new bool?(jToken4.Value<bool>()) : ((bool?)null));
				}
				else
				{
					flag2 = null;
				}
				flag3 = flag2;
				if (flag3 == true && jpInlfsQLJ514kVo32Da_ != null)
				{
					string text2 = YhHCmLyVOeC(jpInlfsQLJ514kVo32Da_, nGsPtRDMsBu, "ColumnV1_Manage3D");
					if (!string.IsNullOrEmpty(text2))
					{
						StringBuilder stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder7 = stringBuilder2;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
						handler.AppendLiteral("[OUTPUT_IMAGE]: ");
						handler.AppendFormatted(text2);
						stringBuilder7.AppendLine(ref handler);
						mcpToolResult_0.Data["preview_image"] = text2;
					}
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["action"] = text;
				mcpToolResult_0.Data["affected_count"] = icNPtGGQ1OR;
				mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
				break;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_column_v1_manage_3d_rebar: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_column_v1_export_shop_drawing", "Module 6 (Tool Ve Thep Cot V1): Dieu khien Tab 2 'Ban Ve Trien Khai Cot (Shop Drawing)' & Tab 3 'Quan Ly Thong Ke & Xuat Excel'. Ho tro 5 che do ('mode'): (1) 'preview_canvas' (ve & chup anh ban ve 2D Chi tiet cot hoac Ma tran cot), (2) 'export_autocad_dwg' (xuat sang AutoCAD chuan Iso_HT.dwg + Khung ten Revit + Bang thong ke), (3) 'export_drafting_sheet' (xuat 2D Canvas + Bang thong ke sang Revit Drafting View & dan vao Sheet), (4) 'create_revit_mcd_mcn' (cat Section 3D MCD/MCN + AutoDim/Tag + chia doan & dan Sheet), (5) 'export_excel_schedule' (xuat file Excel .xlsx thong ke thep cot 2D).", "{\"type\":\"object\",\"properties\":{\"mode\":{\"type\":\"string\",\"description\":\"Che do xuat: 'preview_canvas' (mac dinh), 'export_autocad_dwg', 'export_drafting_sheet', 'create_revit_mcd_mcn', 'export_excel_schedule'\"},\"column_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach Mark cot can xuat (bo trong = cot dang chon, hoac tat ca neu apply_to_all=true)\"},\"target_section\":{\"type\":\"string\",\"description\":\"Loc theo tiet dien B x H (mm), vi du '200x300'\"},\"apply_scope\":{\"type\":\"string\",\"description\":\"Pham vi: 'selected_or_current', 'same_section', 'by_section', 'all'\"},\"apply_to_all\":{\"type\":\"boolean\",\"description\":\"Xuat cho TOAN BO cac chuoi cot dang mo, mac dinh false\"},\"layout_style\":{\"type\":\"string\",\"description\":\"Kieu trinh bay ban ve 2D: 'SingleColumnDetailed' (Chi tiet tung cot, mac dinh) hoac 'MultiColumnMatrix' (Ma tran nhieu cot)\"},\"shop_layout_mode\":{\"type\":\"string\",\"description\":\"Alias cua layout_style: 'SingleColumnDetailed' (Chi tiet tung cot) hoac 'MultiColumnMatrix' (Ma tran nhieu cot)\"},\"schedule_group_mode\":{\"type\":\"string\",\"description\":\"Che do gom bang thong ke: 'ByStoryAndColumn' (Theo tang), 'ByColumnAndStory' (Cot - Tang), 'ByColumn' (Gop cot)\"},\"rebar_schedule\":{\"type\":\"boolean\",\"description\":\"Xuat kem to Bang thong ke thep cot khi xuat Drafting Sheet / CAD, mac dinh true\"},\"sheet_scale\":{\"type\":\"string\",\"description\":\"Ti le khung ban ve (vi du '1/25' hoac '10', '15', '20', '25', '30', '50'), mac dinh '25'\"},\"mcd_scale\":{\"type\":\"string\",\"description\":\"Ti le Mat cat doc MCD (vi du '1/25' hoac '25', '50')\"},\"mcn_scale\":{\"type\":\"string\",\"description\":\"Ti le Mat cat ngang MCN (vi du '1/20' hoac '20', '25')\"},\"use_title_block\":{\"type\":\"boolean\",\"description\":\"Su dung Khung ten Revit khi ve/xuat, mac dinh true\"},\"title_block_name\":{\"type\":\"string\",\"description\":\"Ten Khung ten Revit can chon (vi du 'A3')\"},\"auto_split_mcd\":{\"type\":\"boolean\",\"description\":\"Tu dong chia doan MCD cao vuot khung ten khi dan Sheet 3D, mac dinh true\"},\"output_file_path\":{\"type\":\"string\",\"description\":\"Duong dan file .xlsx dau ra tuy chon khi mode='export_excel_schedule'\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG ban ve 2D Shop Drawing gui vao khung Chat AI, mac dinh true\"}}}", RequiresTransaction = false)]
	public static void UKGCxnR5Pqj(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		JObject jObject = default(JObject);
		jObject = default(JObject);
		jObject = default(JObject);
		try
		{
			if (uiapplication_0?.ActiveUIDocument == null || document_0 == null)
			{
				mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
				return;
			}
			object obj;
			if (WTZCxiLbtr0(jobject_0, uiapplication_0, document_0, bool_1: true, bool_2: false, out var jpInlfsQLJ514kVo32Da_, out var Gg5PtQahPY1, out var list_, out var string_))
			{
				jObject = jobject_0;
				if (jObject != null)
				{
					JToken? jToken = jObject["mode"];
					if (jToken != null)
					{
						obj = jToken.Value<string>();
						if (obj != null)
						{
							goto IL_098e;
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
				obj = "preview_canvas";
				goto IL_098e;
			}
			mcpToolResult_0.Error = string_;
			return;
			IL_098e:
			string u5IPtXVsR1G = ((string)obj).Trim().ToLowerInvariant();
			JObject jObject2 = jobject_0;
			object obj2;
			if (jObject2 != null)
			{
				JToken? jToken2 = jObject2["apply_scope"];
				if (jToken2 != null)
				{
					obj2 = jToken2.Value<string>();
					if (obj2 != null)
					{
						goto IL_09c8;
					}
				}
				else
				{
					obj2 = null;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
			goto IL_09c8;
			IL_09c8:
			string text = ((string)obj2).Trim().ToLowerInvariant();
			JObject jObject3 = jobject_0;
			bool? flag;
			if (jObject3 == null)
			{
				flag = null;
			}
			else
			{
				JToken? jToken3 = jObject3["apply_to_all"];
				flag = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
			}
			bool? flag2 = flag;
			bool ImyPt6cQt1q = flag2 == true || text == "all";
			JObject jObject4 = jobject_0;
			bool? flag3;
			if (jObject4 != null)
			{
				JToken? jToken4 = jObject4["capture_preview"];
				flag3 = ((jToken4 == null) ? ((bool?)null) : new bool?(jToken4.Value<bool>()));
			}
			else
			{
				flag3 = null;
			}
			bool flag4 = flag3 ?? true;
			JObject jObject5 = jobject_0;
			bool? flag5;
			if (jObject5 == null)
			{
				flag5 = null;
			}
			else
			{
				JToken? jToken5 = jObject5["rebar_schedule"];
				flag5 = ((jToken5 != null) ? new bool?(jToken5.Value<bool>()) : ((bool?)null));
			}
			flag2 = flag5;
			bool flag7;
			if (!flag2.HasValue)
			{
				JObject jObject6 = jobject_0;
				bool? flag6;
				if (jObject6 == null)
				{
					flag6 = null;
				}
				else
				{
					JToken? jToken6 = jObject6["include_schedule"];
					flag6 = ((jToken6 == null) ? ((bool?)null) : new bool?(jToken6.Value<bool>()));
				}
				flag7 = flag6 ?? true;
			}
			else
			{
				flag7 = flag2 == true;
			}
			bool flag8 = flag7;
			JObject jObject7 = jobject_0;
			object obj3;
			if (jObject7 != null)
			{
				JToken? jToken7 = jObject7["output_file_path"];
				obj3 = ((jToken7 != null) ? jToken7.Value<string>() : null);
			}
			else
			{
				obj3 = null;
			}
			string string_2 = (string)obj3;
			List<ColumnGroupModel> xlyPtrZ8a1O = ((!ImyPt6cQt1q) ? list_ : Gg5PtQahPY1.ColumnModels.Where((ColumnGroupModel c) => c != null).ToList());
			if (xlyPtrZ8a1O.Count == 0 && Gg5PtQahPY1.SelectedColumnModel != null)
			{
				xlyPtrZ8a1O.Add(Gg5PtQahPY1.SelectedColumnModel);
			}
			try
			{
				McpUiAutomationHelper.rORCl6dDccV(() =>
				{
					Gg5PtQahPY1.nU9H0bItX38(uiapplication_0.ActiveUIDocument);
					Gg5PtQahPY1.ExplicitShopExportTargets = ((!ImyPt6cQt1q) ? new List<ColumnGroupModel>(xlyPtrZ8a1O) : null);
					JObject jObject8 = jobject_0;
					object obj4;
					if (jObject8 == null)
					{
						obj4 = null;
					}
					else
					{
						JToken? jToken8 = jObject8["layout_style"];
						if (jToken8 != null)
						{
							obj4 = jToken8.Value<string>();
							if (obj4 != null)
							{
								goto IL_004a;
							}
						}
						else
						{
							obj4 = null;
						}
					}
					JObject jObject9 = jobject_0;
					if (jObject9 == null)
					{
						obj4 = null;
					}
					else
					{
						JToken? jToken9 = jObject9["shop_layout_mode"];
						obj4 = ((jToken9 == null) ? null : jToken9.Value<string>());
					}
					goto IL_004a;
					IL_004a:
					string text5 = (string)obj4;
					if (!string.IsNullOrWhiteSpace(text5))
					{
						if (text5.IndexOf("matrix", StringComparison.OrdinalIgnoreCase) >= 0 || text5.IndexOf("ma tran", StringComparison.OrdinalIgnoreCase) >= 0 || text5.IndexOf("matran", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							Gg5PtQahPY1.SelectedShopLayoutStyle = ColumnDetailingViewModel.ShopColumnLayoutStyle.MultiColumnMatrix;
						}
						else
						{
							Gg5PtQahPY1.SelectedShopLayoutStyle = ColumnDetailingViewModel.ShopColumnLayoutStyle.SingleColumnDetailed;
						}
					}
					JObject jObject10 = jobject_0;
					object obj5;
					if (jObject10 != null)
					{
						JToken? jToken10 = jObject10["schedule_group_mode"];
						obj5 = ((jToken10 != null) ? jToken10.Value<string>() : null);
					}
					else
					{
						obj5 = null;
					}
					string text6 = (string)obj5;
					if (!string.IsNullOrWhiteSpace(text6))
					{
						if (text6.IndexOf("bycolumnandstory", StringComparison.OrdinalIgnoreCase) < 0)
						{
							if (text6.IndexOf("bycolumn", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								Gg5PtQahPY1.SelectedShopScheduleGroupMode = ColumnDetailingViewModel.ShopScheduleGroupMode.ByColumn;
							}
							else
							{
								Gg5PtQahPY1.SelectedShopScheduleGroupMode = ColumnDetailingViewModel.ShopScheduleGroupMode.ByStoryAndColumn;
							}
						}
						else
						{
							Gg5PtQahPY1.SelectedShopScheduleGroupMode = ColumnDetailingViewModel.ShopScheduleGroupMode.ByColumnAndStory;
						}
					}
					if (jobject_0?["sheet_scale"] != null)
					{
						Gg5PtQahPY1.SelectedCadSheetScale = Math.Max(10, M1LCxrg1UJp(jobject_0["sheet_scale"], 25));
					}
					if (jobject_0?["mcd_scale"] != null)
					{
						int shopMcdScale = Math.Max(10, M1LCxrg1UJp(jobject_0["mcd_scale"], 25));
						Gg5PtQahPY1.AllowedMcdScalesText = shopMcdScale.ToString(CultureInfo.InvariantCulture);
						Gg5PtQahPY1.ShopMcdScale = shopMcdScale;
					}
					if (jobject_0?["mcn_scale"] != null)
					{
						int shopMcnScale = Math.Max(10, M1LCxrg1UJp(jobject_0["mcn_scale"], 20));
						Gg5PtQahPY1.AllowedMcnScalesText = shopMcnScale.ToString(CultureInfo.InvariantCulture);
						Gg5PtQahPY1.ShopMcnScale = shopMcnScale;
					}
					if (jobject_0?["use_title_block"] != null)
					{
						Gg5PtQahPY1.IsUseRevitTitleBlock = jobject_0.Value<bool>("use_title_block");
					}
					if (jobject_0?["auto_split_mcd"] != null)
					{
						Gg5PtQahPY1.IsAutoSplitMcdToFitSheet = jobject_0.Value<bool>("auto_split_mcd");
					}
					JObject jObject11 = jobject_0;
					object obj6;
					if (jObject11 != null)
					{
						JToken? jToken11 = jObject11["title_block_name"];
						obj6 = ((jToken11 == null) ? null : jToken11.Value<string>());
					}
					else
					{
						obj6 = null;
					}
					string text7 = (string)obj6;
					if (!string.IsNullOrWhiteSpace(text7))
					{
						blNCxon7C2f(Gg5PtQahPY1, text7);
					}
					if (xlyPtrZ8a1O.Count > 0)
					{
						Gg5PtQahPY1.SelectedColumnModel = xlyPtrZ8a1O[0];
					}
					Gg5PtQahPY1.SelectedCanvasTabIndex = ((!(u5IPtXVsR1G == "export_excel_schedule") && !(u5IPtXVsR1G == "excel")) ? 1 : 2);
					McpUiAutomationHelper.P3SCl2S5AqM(Gg5PtQahPY1, typeof(ColumnDetailingViewModel), "UpdateShopDrawingCanvas", true);
					McpUiAutomationHelper.J7iClrhDxfR();
				});
				StringBuilder stringBuilder = new StringBuilder();
				if (u5IPtXVsR1G == "preview_canvas" || u5IPtXVsR1G == "preview" || u5IPtXVsR1G == "canvas")
				{
					string value = ((Gg5PtQahPY1.SelectedShopLayoutStyle != ColumnDetailingViewModel.ShopColumnLayoutStyle.MultiColumnMatrix) ? "Chi tiết cột" : "Ma trận cột");
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(65, 3, stringBuilder2);
					handler.AppendLiteral("Đã dựng bản vẽ triển khai 2D (");
					handler.AppendFormatted(value);
					handler.AppendLiteral(") trên Canvas V1 cho ");
					handler.AppendFormatted(xlyPtrZ8a1O.Count);
					handler.AppendLiteral(" chuỗi cột (");
					handler.AppendFormatted(string.Join(", ", xlyPtrZ8a1O.Select((ColumnGroupModel c) => c.HostMark)));
					handler.AppendLiteral(").");
					stringBuilder3.AppendLine(ref handler);
					flag4 = true;
				}
				else if (u5IPtXVsR1G == "export_autocad_dwg" || u5IPtXVsR1G == "autocad" || u5IPtXVsR1G == "cad")
				{
					Gg5PtQahPY1.SelectedShopOutputMode = ColumnDetailingViewModel.ShopDrawingOutputMode.AutoCad;
					string text2 = aTLCxkTdkhn(document_0, Gg5PtQahPY1, xlyPtrZ8a1O, out var bool_, out var string_3);
					if (!string.IsNullOrEmpty(string_3))
					{
						mcpToolResult_0.Error = string_3;
						return;
					}
					stringBuilder.AppendLine(bool_ ? $"Đã xuất bản vẽ triển khai 2D + Bảng MCN + Bảng thống kê thép của {xlyPtrZ8a1O.Count} cột ({string.Join(", ", xlyPtrZ8a1O.Select((ColumnGroupModel c) => c.HostMark))}) trực tiếp vào AutoCAD đang mở (chuẩn Template Iso_HT.dwg)!" : ("Đã sinh kịch bản AutoLISP bản vẽ triển khai cột tại: " + text2));
					mcpToolResult_0.Data["lsp_path"] = text2;
					mcpToolResult_0.Data["sent_to_autocad"] = bool_;
				}
				else if (u5IPtXVsR1G == "export_drafting_sheet" || u5IPtXVsR1G == "drafting" || u5IPtXVsR1G == "revit_drafting")
				{
					Gg5PtQahPY1.SelectedShopOutputMode = ColumnDetailingViewModel.ShopDrawingOutputMode.RevitDrafting;
					List<string> list = yxSCxA3tS4Q(uiapplication_0.ActiveUIDocument, document_0, Gg5PtQahPY1, xlyPtrZ8a1O, flag8, out var int_, out var string_4);
					if (!string.IsNullOrEmpty(string_4))
					{
						mcpToolResult_0.Error = string_4;
						return;
					}
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(80, 3, stringBuilder2);
					handler.AppendLiteral("Đã xuất bản vẽ 2D cột");
					handler.AppendFormatted(flag8 ? " + Bảng thống kê thép" : "");
					handler.AppendLiteral(" sang ");
					handler.AppendFormatted(list.Count);
					handler.AppendLiteral(" Revit Drafting View & dàn vào Sheet (");
					handler.AppendFormatted(int_);
					handler.AppendLiteral(" đối tượng 2D):");
					stringBuilder4.AppendLine(ref handler);
					foreach (string item in list)
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder5 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
						handler.AppendLiteral("• ");
						handler.AppendFormatted(item);
						stringBuilder5.AppendLine(ref handler);
					}
					mcpToolResult_0.Data["sheets"] = new JArray(list);
					mcpToolResult_0.Data["total_elements"] = int_;
				}
				else if (!(u5IPtXVsR1G == "create_revit_mcd_mcn") && !(u5IPtXVsR1G == "revit_3d") && !(u5IPtXVsR1G == "mcd_mcn"))
				{
					if (!(u5IPtXVsR1G == "export_excel_schedule") && !(u5IPtXVsR1G == "excel") && !(u5IPtXVsR1G == "schedule"))
					{
						mcpToolResult_0.Error = "Mode '" + u5IPtXVsR1G + "' khong hop le. Dung: 'preview_canvas', 'export_autocad_dwg', 'export_drafting_sheet', 'create_revit_mcd_mcn', 'export_excel_schedule'.";
						return;
					}
					string text3 = UuXCxdGenyL(Gg5PtQahPY1, xlyPtrZ8a1O, string_2, out var int_2, out var double_, out var string_5);
					if (!string.IsNullOrEmpty(string_5))
					{
						mcpToolResult_0.Error = string_5;
						return;
					}
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(80, 2, stringBuilder2);
					handler.AppendLiteral("Đã xuất bảng thống kê cốt thép cột ra file Excel (");
					handler.AppendFormatted(int_2);
					handler.AppendLiteral(" dòng, Tổng khối lượng = ");
					handler.AppendFormatted(double_, "0.00");
					handler.AppendLiteral(" kg):");
					stringBuilder6.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder7 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
					handler.AppendLiteral("[OUTPUT_FILE]: ");
					handler.AppendFormatted(text3);
					stringBuilder7.AppendLine(ref handler);
					mcpToolResult_0.Data["excel_file"] = text3;
					mcpToolResult_0.Data["row_count"] = int_2;
					mcpToolResult_0.Data["total_weight_kg"] = Math.Round(double_, 2);
				}
				else
				{
					Gg5PtQahPY1.SelectedShopOutputMode = ColumnDetailingViewModel.ShopDrawingOutputMode.Revit3D;
					List<string> list2 = wbkCxYDwxhM(uiapplication_0.ActiveUIDocument, document_0, Gg5PtQahPY1, xlyPtrZ8a1O, out var int_3, out var int_4, out var string_6);
					if (!string.IsNullOrEmpty(string_6))
					{
						mcpToolResult_0.Error = string_6;
						return;
					}
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder8 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(92, 3, stringBuilder2);
					handler.AppendLiteral("Đã tạo ");
					handler.AppendFormatted(int_3);
					handler.AppendLiteral(" mặt cắt dọc (MCD) + ");
					handler.AppendFormatted(int_4);
					handler.AppendLiteral(" mặt cắt ngang (MCN), tự động Dim/Tag và dàn lên Sheet cho ");
					handler.AppendFormatted(xlyPtrZ8a1O.Count);
					handler.AppendLiteral(" cột:");
					stringBuilder8.AppendLine(ref handler);
					foreach (string item2 in list2)
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder9 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
						handler.AppendLiteral("• ");
						handler.AppendFormatted(item2);
						stringBuilder9.AppendLine(ref handler);
					}
					mcpToolResult_0.Data["mcd_count"] = int_3;
					mcpToolResult_0.Data["mcn_count"] = int_4;
					mcpToolResult_0.Data["arranged_sheets"] = new JArray(list2);
				}
				if (flag4 && jpInlfsQLJ514kVo32Da_ != null)
				{
					string text4 = YhHCmLyVOeC(jpInlfsQLJ514kVo32Da_, Gg5PtQahPY1, "ColumnV1_ShopExport");
					if (!string.IsNullOrEmpty(text4))
					{
						StringBuilder stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder10 = stringBuilder2;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
						handler.AppendLiteral("[OUTPUT_IMAGE]: ");
						handler.AppendFormatted(text4);
						stringBuilder10.AppendLine(ref handler);
						mcpToolResult_0.Data["preview_image"] = text4;
					}
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["mode"] = u5IPtXVsR1G;
				mcpToolResult_0.Data["column_count"] = xlyPtrZ8a1O.Count;
				mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
			}
			finally
			{
				if (Gg5PtQahPY1 != null && u5IPtXVsR1G != "preview_canvas" && u5IPtXVsR1G != "preview" && u5IPtXVsR1G != "canvas")
				{
					Gg5PtQahPY1.ExplicitShopExportTargets = null;
				}
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_column_v1_export_shop_drawing: " + ex.Message;
		}
	}

	public static void ieCCxsXyOrA(JToken jtoken_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		JObject jObject = default(JObject);
		jObject = default(JObject);
		jObject = default(JObject);
		jObject = ((jtoken_0 == null) ? new JObject() : ((JObject)jtoken_0.DeepClone()));
		if (jObject["element_ids"] != null && jObject["column_ids"] == null)
		{
			jObject["column_ids"] = jObject["element_ids"];
		}
		if (jObject["cover"] != null && jObject["cover_mm"] == null)
		{
			jObject["cover_mm"] = jObject["cover"];
		}
		if (jObject["main_bar_spec"] != null && jObject["main_bars"] == null)
		{
			jObject["main_bars"] = jObject["main_bar_spec"];
		}
		if (jObject["stirrup_spec"] != null && jObject["stirrups"] == null)
		{
			jObject["stirrups"] = jObject["stirrup_spec"];
		}
		if (jObject["section_rules"] != null && jObject["column_configs"] == null)
		{
			jObject["column_configs"] = jObject["section_rules"];
		}
		if (jObject["create_3d_rebar"] == null)
		{
			jObject["create_3d_rebar"] = true;
		}
		if (jObject["capture_preview"] == null)
		{
			jObject["capture_preview"] = true;
		}
		KbsC9tQfqBl(jObject, uiapplication_0, document_0, mcpToolResult_0);
	}

	private static bool fpYCxH7TYfM(ColumnDetailingViewModel columnDetailingViewModel_0, object object_1)
	{
		if (columnDetailingViewModel_0 == null || object_1 == null || columnDetailingViewModel_0.ColumnModels == null || columnDetailingViewModel_0.ColumnModels.Count == 0)
		{
			return false;
		}
		if (columnDetailingViewModel_0.ActiveDocument == null || !columnDetailingViewModel_0.ActiveDocument.Equals(object_1))
		{
			return false;
		}
		foreach (ColumnGroupModel columnModel in columnDetailingViewModel_0.ColumnModels)
		{
			if (columnModel?.Stories != null && columnModel.Stories.Count != 0)
			{
				ColumnStoryModel columnStoryModel = columnModel.Stories[0];
				if (columnStoryModel?.ColumnElement == null || !columnStoryModel.ColumnElement.IsValidObject)
				{
					return false;
				}
				if (columnStoryModel.ColumnElement.Document == null || !columnStoryModel.ColumnElement.Document.Equals(object_1))
				{
					return false;
				}
			}
		}
		return true;
	}

	private static bool XcPCxUuI4wS(JObject jobject_0, ColumnDetailingViewModel columnDetailingViewModel_0)
	{
		if (jobject_0 == null)
		{
			return false;
		}
		JToken? jToken = jobject_0["apply_to_all"];
		object obj;
		if (jToken == null || !jToken.Value<bool>())
		{
			JToken? jToken2 = jobject_0["copy_to_same_section"];
			if (jToken2 == null || !jToken2.Value<bool>())
			{
				JToken? jToken3 = jobject_0["copy_to_all_columns"];
				if (jToken3 == null || !jToken3.Value<bool>())
				{
					JToken? jToken4 = jobject_0["apply_scope"];
					if (jToken4 == null)
					{
						obj = null;
					}
					else
					{
						obj = jToken4.Value<string>();
						if (obj != null)
						{
							goto IL_00ab;
						}
					}
					obj = "";
					goto IL_00ab;
				}
			}
			return true;
		}
		return true;
		IL_00ab:
		object obj2;
		object obj3;
		switch (((string)obj).Trim().ToLowerInvariant())
		{
		case "all":
		case "same_section":
		case "by_section":
		case "level":
		case "by_level":
			return true;
		default:
			{
				JToken? jToken5 = jobject_0["scope"];
				if (jToken5 == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = jToken5.Value<string>();
					if (obj2 != null)
					{
						goto IL_0191;
					}
				}
				obj2 = "";
				goto IL_0191;
			}
			IL_0191:
			switch (((string)obj2).Trim().ToLowerInvariant())
			{
			case "all":
			case "by_section":
			case "by_level":
			case "level":
			case "active_view":
				return true;
			default:
				{
					JArray jArray = z17CxJfhiuO(jobject_0);
					if (jArray != null && jArray.Count > 0)
					{
						return true;
					}
					JToken? jToken6 = jobject_0["target_section"];
					if (jToken6 != null)
					{
						obj3 = jToken6.Value<string>();
						if (obj3 != null)
						{
							goto IL_0046;
						}
					}
					else
					{
						obj3 = null;
					}
					JToken? jToken7 = jobject_0["section"];
					obj3 = ((jToken7 == null) ? null : jToken7.Value<string>());
					goto IL_0046;
				}
				IL_0046:
				if (string.IsNullOrWhiteSpace((string?)obj3))
				{
					if (jobject_0["section_b_mm"] != null || jobject_0["section_h_mm"] != null)
					{
						return true;
					}
					if (columnDetailingViewModel_0?.ColumnModels != null && columnDetailingViewModel_0.ColumnModels.Count > 0)
					{
						foreach (string item in CbHCx9oQH4I(jobject_0))
						{
							if (w2dCxceEm1r(columnDetailingViewModel_0.ColumnModels, item).Count == 0)
							{
								return true;
							}
						}
						List<int> list = YeKCmCjJxqI(jobject_0["column_ids"] ?? jobject_0["column_id"] ?? jobject_0["element_ids"]);
						if (list.Count > 0 && !new HashSet<int>(list).All((int reqId) => (columnDetailingViewModel_0.dxjHWZxXfRi == null) ? columnDetailingViewModel_0.ColumnModels.Any((ColumnGroupModel cm) => wgWCxLSby8d(cm, reqId)) : columnDetailingViewModel_0.dxjHWZxXfRi.Any((ColumnGroupModel cm) => wgWCxLSby8d(cm, reqId))))
						{
							return true;
						}
					}
					return false;
				}
				return true;
			}
		}
	}

	private static bool wgWCxLSby8d(ColumnGroupModel columnGroupModel_0, int int_1)
	{
		if (columnGroupModel_0 != null)
		{
			if (columnGroupModel_0.RawStories != null && columnGroupModel_0.RawStories.Any((ColumnStoryModel s) => s?.ColumnElement != null && s.ColumnElement.Id.bqynAg4Pog4() == int_1))
			{
				return true;
			}
			if (columnGroupModel_0.Stories != null && columnGroupModel_0.Stories.Any((ColumnStoryModel s) => s?.ColumnElement != null && s.ColumnElement.Id.bqynAg4Pog4() == int_1))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private static string zLXCxC8BBi6(ColumnDetailingViewModel columnDetailingViewModel_0)
	{
		if (columnDetailingViewModel_0?.ColumnModels != null && columnDetailingViewModel_0.ColumnModels.Count != 0)
		{
			return string.Join(", ", columnDetailingViewModel_0.ColumnModels.Where((ColumnGroupModel c) => c != null).Select((ColumnGroupModel c) =>
			{
				ColumnStoryModel columnStoryModel = c.Stories?.FirstOrDefault();
				string value = ((columnStoryModel != null) ? $"{columnStoryModel.SectionB:0}x{columnStoryModel.SectionH:0}" : "?");
				return $"{c.HostMark}({value}, SL={c.GroupCount})";
			}));
		}
		return "(chua co nhom cot nao)";
	}

	private static bool WTZCxiLbtr0(JObject jobject_0, UIApplication uiapplication_0, Document document_0, bool bool_1, bool bool_2, out ColumnDetailingWindow columnDetailingWindow_0, out ColumnDetailingViewModel columnDetailingViewModel_0, out List<ColumnGroupModel> list_0, out string string_0)
	{
		columnDetailingWindow_0 = null;
		columnDetailingViewModel_0 = null;
		list_0 = new List<ColumnGroupModel>();
		string_0 = null;
		UIDocument h3iPdH34G5l = uiapplication_0.ActiveUIDocument;
		int hashCode = document_0.GetHashCode();
		ColumnDetailingWindow lKZPdsTSfPN = McpUiAutomationHelper.caEClXO7P4U<ColumnDetailingWindow>();
		if (lKZPdsTSfPN != null && !bool_2)
		{
			ColumnDetailingViewModel XjZPd9qraph = McpUiAutomationHelper.TaGClwl7JjL(() => lKZPdsTSfPN.DataContext as ColumnDetailingViewModel);
			if (fpYCxH7TYfM(XjZPd9qraph, document_0))
			{
				if (XcPCxUuI4wS(jobject_0, XjZPd9qraph) && (!b63CmMhLOWp || YuqCm9S2NgV != hashCode))
				{
					List<Element> MIiPdjEH8JH = nIoCxlGofFL(document_0);
					if (MIiPdjEH8JH.Count > 0)
					{
						McpUiAutomationHelper.rORCl6dDccV(() =>
						{
							XjZPd9qraph.FRMH0PRbeQM(h3iPdH34G5l, MIiPdjEH8JH);
							McpUiAutomationHelper.J7iClrhDxfR();
						});
						b63CmMhLOWp = true;
						YuqCm9S2NgV = hashCode;
					}
				}
				List<ColumnGroupModel> list = OduCxxn22v3(jobject_0, XjZPd9qraph, out var bool_3);
				if (((list.Count == 0) & bool_3) && !b63CmMhLOWp)
				{
					List<Element> eShPdTq9UMT = nIoCxlGofFL(document_0);
					if (eShPdTq9UMT.Count > 0)
					{
						McpUiAutomationHelper.rORCl6dDccV(() =>
						{
							XjZPd9qraph.FRMH0PRbeQM(h3iPdH34G5l, eShPdTq9UMT);
							McpUiAutomationHelper.J7iClrhDxfR();
						});
						b63CmMhLOWp = true;
						YuqCm9S2NgV = hashCode;
						list = OduCxxn22v3(jobject_0, XjZPd9qraph, out bool_3);
					}
				}
				if (list.Count > 0)
				{
					columnDetailingWindow_0 = lKZPdsTSfPN;
					columnDetailingViewModel_0 = XjZPd9qraph;
					list_0 = list;
					return true;
				}
				if (bool_3)
				{
					columnDetailingWindow_0 = lKZPdsTSfPN;
					columnDetailingViewModel_0 = XjZPd9qraph;
					string_0 = "Khong tim thay chuoi cot nao khop bo loc yeu cau. Cac nhom cot hien co trong mo hinh: " + zLXCxC8BBi6(XjZPd9qraph) + ".";
					return false;
				}
			}
		}
		List<Element> MBkPdiWVAkm = NnrCxMqQea2(jobject_0, h3iPdH34G5l, document_0, out var bool_4);
		if (MBkPdiWVAkm.Count == 0)
		{
			string_0 = "Khong tim thay cot ket cau (Structural Columns) nao trong lua chon hoac mo hinh Revit.";
			return false;
		}
		ColumnDetailingWindow osxPdUnNbyF = lKZPdsTSfPN;
		ColumnDetailingViewModel YbCPdCEqQ9t = null;
		string KfwPdMBTXSE = null;
		McpUiAutomationHelper.rORCl6dDccV(() =>
		{
			try
			{
				if (osxPdUnNbyF == null || !(osxPdUnNbyF.DataContext is ColumnDetailingViewModel columnDetailingViewModel) || !fpYCxH7TYfM(columnDetailingViewModel, document_0))
				{
					YbCPdCEqQ9t = U07Cxemu70l(h3iPdH34G5l, MBkPdiWVAkm);
				}
				else
				{
					YbCPdCEqQ9t = columnDetailingViewModel;
					YbCPdCEqQ9t.FRMH0PRbeQM(h3iPdH34G5l, MBkPdiWVAkm);
				}
				if (YbCPdCEqQ9t != null && (bool_1 || osxPdUnNbyF != null))
				{
					if (osxPdUnNbyF != null)
					{
						osxPdUnNbyF.DataContext = YbCPdCEqQ9t;
						if (!osxPdUnNbyF.IsVisible)
						{
							osxPdUnNbyF.Show();
						}
					}
					else
					{
						osxPdUnNbyF = new ColumnDetailingWindow
						{
							DataContext = YbCPdCEqQ9t
						};
						WindowOwnerHelper.SetRevitOwner(osxPdUnNbyF, uiapplication_0);
						osxPdUnNbyF.Show();
					}
					McpUiAutomationHelper.J7iClrhDxfR();
				}
			}
			catch (Exception ex)
			{
				KfwPdMBTXSE = ((ex.InnerException == null) ? ex.Message : ex.InnerException.Message);
			}
		});
		if (YbCPdCEqQ9t == null || YbCPdCEqQ9t.ColumnModels == null || YbCPdCEqQ9t.ColumnModels.Count == 0)
		{
			string_0 = ((!string.IsNullOrEmpty(KfwPdMBTXSE)) ? ("Khong the khoi tao ColumnDetailingViewModel: " + KfwPdMBTXSE) : "Khong the phan tich chuoi cot tu danh sach cot da chon.");
			return false;
		}
		b63CmMhLOWp = bool_4;
		YuqCm9S2NgV = hashCode;
		columnDetailingWindow_0 = osxPdUnNbyF;
		columnDetailingViewModel_0 = YbCPdCEqQ9t;
		list_0 = OduCxxn22v3(jobject_0, YbCPdCEqQ9t, out var bool_5);
		if (list_0.Count == 0)
		{
			if (bool_5)
			{
				string_0 = "Khong tim thay chuoi cot nao khop bo loc yeu cau. Cac nhom cot hien co trong mo hinh: " + zLXCxC8BBi6(YbCPdCEqQ9t) + ".";
				return false;
			}
			if (YbCPdCEqQ9t.ColumnModels.Count > 0)
			{
				list_0.Add(YbCPdCEqQ9t.SelectedColumnModel ?? YbCPdCEqQ9t.ColumnModels[0]);
			}
		}
		return true;
	}

	private static ColumnDetailingViewModel U07Cxemu70l(UIDocument uidocument_0, List<Element> list_0)
	{
		return new ColumnDetailingViewModel(uidocument_0, list_0);
	}

	private static List<Element> nIoCxlGofFL(Document document_0)
	{
		if (document_0 != null)
		{
			return (from e in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements()
				where e != null && e.IsValidObject && e.Location is LocationPoint
				select e).ToList();
		}
		return new List<Element>();
	}

	private static List<Element> NnrCxMqQea2(JObject jobject_0, UIDocument uidocument_0, Document document_0, out bool bool_1)
	{
		bool_1 = false;
		List<Element> list = nIoCxlGofFL(document_0);
		object obj;
		if (list.Count != 0)
		{
			if (!XcPCxUuI4wS(jobject_0, null))
			{
				if (jobject_0 != null)
				{
					JToken? jToken = jobject_0["scope"];
					if (jToken != null)
					{
						obj = jToken.Value<string>();
						if (obj != null)
						{
							goto IL_0044;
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
				obj = "selected";
				goto IL_0044;
			}
			bool_1 = true;
			return list;
		}
		return new List<Element>();
		IL_0067:
		object obj2;
		List<int> list2 = YeKCmCjJxqI(obj2);
		List<string> list3 = CbHCx9oQH4I(jobject_0);
		object obj3;
		if (jobject_0 != null)
		{
			JToken? jToken2 = jobject_0["level_name"];
			obj3 = ((jToken2 == null) ? null : jToken2.Value<string>());
		}
		else
		{
			obj3 = null;
		}
		string text = (string)obj3;
		List<Element> list4 = new List<Element>();
		if (list2.Count > 0)
		{
			HashSet<int> l4lPdP0huJi = new HashSet<int>(list2);
			list4.AddRange(list.Where((Element c) => l4lPdP0huJi.Contains(c.Id.bqynAg4Pog4())));
		}
		if (list4.Count == 0 && list3.Count > 0)
		{
			foreach (Element item2 in list)
			{
				string Ai1PdJhfqMV = tYFCxZond58(item2);
				if (!ColumnDetailingViewModel.kCfH0R1nXPY(Ai1PdJhfqMV) && list3.Any((string rm) => LXYCxTtqe7w(Ai1PdJhfqMV, rm)))
				{
					list4.Add(item2);
				}
			}
			if (list4.Count == 0)
			{
				bool_1 = true;
				return list;
			}
		}
		string text2;
		if (list4.Count == 0 && text2 != "all" && text2 != "by_level" && text2 != "active_view")
		{
			ICollection<ElementId> collection = uidocument_0?.Selection?.GetElementIds();
			if (collection != null && collection.Count > 0)
			{
				HashSet<int> YkkPdbhBhGY = new HashSet<int>(collection.Select((ElementId id) => id.bqynAg4Pog4()));
				list4.AddRange(list.Where((Element c) => YkkPdbhBhGY.Contains(c.Id.bqynAg4Pog4())));
			}
		}
		if (list4.Count == 0 && !string.IsNullOrWhiteSpace(text))
		{
			foreach (Element item3 in list)
			{
				if (DOvCx3aCTL0(vaKCxRYEbjr(document_0, item3), text))
				{
					list4.Add(item3);
				}
			}
		}
		if (list4.Count == 0 && text2 == "active_view" && document_0.ActiveView != null)
		{
			List<Element> collection2 = (from e in new FilteredElementCollector(document_0, document_0.ActiveView.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements()
				where e != null && e.IsValidObject && e.Location is LocationPoint
				select e).ToList();
			list4.AddRange(collection2);
		}
		if (list4.Count != 0)
		{
			HashSet<int> hashSet = new HashSet<int>();
			List<Element> list5 = new List<Element>();
			List<XYZ> list6 = new List<XYZ>();
			HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (Element item4 in list4)
			{
				if (item4.Location is LocationPoint { Point: not null } locationPoint)
				{
					list6.Add(locationPoint.Point);
				}
				string text3 = tYFCxZond58(item4);
				if (!ColumnDetailingViewModel.kCfH0R1nXPY(text3))
				{
					hashSet2.Add(text3.Trim());
				}
			}
			foreach (Element item5 in list)
			{
				int item = item5.Id.bqynAg4Pog4();
				if (hashSet.Contains(item))
				{
					continue;
				}
				bool flag = false;
				if (item5.Location is LocationPoint { Point: not null } locationPoint2)
				{
					XYZ qaKPdBljqtn = locationPoint2.Point;
					flag = list6.Any((XYZ sPt) => !(Math.Abs(sPt.X - qaKPdBljqtn.X) >= 1.5) && Math.Abs(sPt.Y - qaKPdBljqtn.Y) < 1.5);
				}
				string text4 = tYFCxZond58(item5);
				bool flag2 = !ColumnDetailingViewModel.kCfH0R1nXPY(text4) && hashSet2.Contains(text4.Trim());
				if (flag | flag2)
				{
					hashSet.Add(item);
					list5.Add(item5);
				}
			}
			if (list5.Count >= list.Count)
			{
				bool_1 = true;
			}
			if (list5.Count > 0)
			{
				return list5;
			}
			return list;
		}
		bool_1 = true;
		return list;
		IL_0044:
		text2 = ((string)obj).Trim().ToLowerInvariant();
		if (jobject_0 != null)
		{
			obj2 = jobject_0["column_ids"];
			if (obj2 != null)
			{
				goto IL_0067;
			}
		}
		else
		{
			obj2 = null;
		}
		if (jobject_0 != null)
		{
			obj2 = jobject_0["column_id"];
			if (obj2 != null)
			{
				goto IL_0067;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = jobject_0?["element_ids"];
		goto IL_0067;
	}

	private static List<string> CbHCx9oQH4I(JObject jobject_0)
	{
		List<string> list = kjnCmi0eJ0I(jobject_0?["column_marks"]);
		string[] array = new string[3] { "column_mark", "select_mark", "mark" };
		foreach (string propertyName in array)
		{
			object obj;
			if (jobject_0 != null)
			{
				JToken? jToken = jobject_0[propertyName];
				obj = ((jToken == null) ? null : jToken.Value<string>());
			}
			else
			{
				obj = null;
			}
			string m = (string)obj;
			if (!string.IsNullOrWhiteSpace(m) && !list.Any((string x) => string.Equals(x, m.Trim(), StringComparison.OrdinalIgnoreCase)))
			{
				list.Add(m.Trim());
			}
		}
		return list;
	}

	private static List<ColumnGroupModel> OduCxxn22v3(JObject jobject_0, object object_1, out bool bool_1)
	{
		bool_1 = false;
		List<ColumnGroupModel> list = new List<ColumnGroupModel>();
		if (((ColumnDetailingViewModel)object_1)?.ColumnModels == null || ((ColumnDetailingViewModel)object_1).ColumnModels.Count == 0)
		{
			return list;
		}
		bool? flag;
		if (jobject_0 != null)
		{
			JToken? jToken = jobject_0["apply_to_all"];
			flag = ((jToken == null) ? ((bool?)null) : new bool?(jToken.Value<bool>()));
		}
		else
		{
			flag = null;
		}
		bool? flag2 = flag;
		bool valueOrDefault = flag2 == true;
		object obj;
		if (jobject_0 != null)
		{
			JToken? jToken2 = jobject_0["scope"];
			if (jToken2 != null)
			{
				obj = jToken2.Value<string>();
				if (obj != null)
				{
					goto IL_0077;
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
		obj = "";
		goto IL_0077;
		IL_009c:
		object obj2;
		string text = ((string)obj2).Trim().ToLowerInvariant();
		string text2;
		if (valueOrDefault || text2 == "all" || text == "all")
		{
			return ((ColumnDetailingViewModel)object_1).ColumnModels.Where((ColumnGroupModel c) => c != null).ToList();
		}
		JArray jArray = z17CxJfhiuO(jobject_0);
		object obj3;
		if (jArray == null || jArray.Count <= 0)
		{
			List<string> list2 = CbHCx9oQH4I(jobject_0);
			if (!list2.Any((string m) => string.Equals(m, "all", StringComparison.OrdinalIgnoreCase) || m == "*"))
			{
				if (list2.Count > 0)
				{
					bool_1 = true;
					foreach (string item in list2)
					{
						foreach (ColumnGroupModel item2 in w2dCxceEm1r(((ColumnDetailingViewModel)object_1).ColumnModels, item))
						{
							if (!list.Contains(item2))
							{
								list.Add(item2);
							}
						}
					}
				}
				if (jobject_0 != null)
				{
					obj3 = jobject_0["column_ids"];
					if (obj3 != null)
					{
						goto IL_016d;
					}
				}
				else
				{
					obj3 = null;
				}
				if (jobject_0 != null)
				{
					obj3 = jobject_0["column_id"];
					if (obj3 != null)
					{
						goto IL_016d;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = jobject_0?["element_ids"];
				goto IL_016d;
			}
			return ((ColumnDetailingViewModel)object_1).ColumnModels.Where((ColumnGroupModel c) => c != null).ToList();
		}
		bool_1 = true;
		foreach (JToken item3 in jArray)
		{
			if (!(item3 is JObject jobject_1))
			{
				continue;
			}
			foreach (ColumnGroupModel item4 in hlrCxbMHsZh(jobject_1, object_1, ((ColumnDetailingViewModel)object_1).ColumnModels.Where((ColumnGroupModel x) => x != null).ToList()))
			{
				if (item4 != null && !list.Contains(item4))
				{
					list.Add(item4);
				}
			}
		}
		return list;
		IL_026c:
		object obj4;
		if (jobject_0 != null)
		{
			JToken? jToken3 = jobject_0["level_name"];
			obj4 = ((jToken3 == null) ? null : jToken3.Value<string>());
		}
		else
		{
			obj4 = null;
		}
		string cRJPd210Eqk = (string)obj4;
		if (!string.IsNullOrWhiteSpace(cRJPd210Eqk) && (text2 == "by_level" || text2 == "level" || text == "level" || text == "by_level"))
		{
			bool_1 = true;
			List<ColumnGroupModel> bh9PdO9vZVM = ((ColumnDetailingViewModel)object_1).ColumnModels.Where((ColumnGroupModel columnGroupModel2) => columnGroupModel2?.Stories != null && columnGroupModel2.Stories.Any((ColumnStoryModel s) => DOvCx3aCTL0(s.LevelName, cRJPd210Eqk))).ToList();
			if (list.Count <= 0)
			{
				list.AddRange(bh9PdO9vZVM);
			}
			else
			{
				list = list.Where((ColumnGroupModel c) => bh9PdO9vZVM.Contains(c)).ToList();
			}
		}
		if (!bool_1)
		{
			if (((ColumnDetailingViewModel)object_1).SelectedColumnModel == null)
			{
				if (((ColumnDetailingViewModel)object_1).ColumnModels.Count > 0)
				{
					list.Add(((ColumnDetailingViewModel)object_1).ColumnModels[0]);
				}
			}
			else
			{
				list.Add(((ColumnDetailingViewModel)object_1).SelectedColumnModel);
			}
			return list;
		}
		return list;
		IL_061a:
		object obj5;
		ColumnStoryModel columnStoryModel = (ColumnStoryModel)obj5;
		bool onfPd0VkBWo;
		if (columnStoryModel != null)
		{
			bool_1 = true;
			foreach (ColumnGroupModel columnModel in ((ColumnDetailingViewModel)object_1).ColumnModels)
			{
				if (columnModel != null && FhOCxNKVYiu(columnModel, null, columnStoryModel.SectionB, columnStoryModel.SectionH, onfPd0VkBWo) && !list.Contains(columnModel))
				{
					list.Add(columnModel);
				}
			}
		}
		goto IL_026c;
		IL_01a5:
		object obj6;
		string rULPd6EEnFp = (string)obj6;
		double? l0CPdrWQyLn = NGpCxwcSw13(jobject_0?["section_b_mm"]);
		double? osrPdXRMTeg = NGpCxwcSw13(jobject_0?["section_h_mm"]);
		bool? flag3;
		if (jobject_0 != null)
		{
			JToken? jToken4 = jobject_0["match_rotated_section"];
			flag3 = ((jToken4 == null) ? ((bool?)null) : new bool?(jToken4.Value<bool>()));
		}
		else
		{
			flag3 = null;
		}
		onfPd0VkBWo = flag3 ?? true;
		ColumnGroupModel? obj7;
		if (!string.IsNullOrWhiteSpace(rULPd6EEnFp) || (l0CPdrWQyLn.HasValue && osrPdXRMTeg.HasValue))
		{
			bool_1 = true;
			List<ColumnGroupModel> kSVPd1EtGR9 = ((ColumnDetailingViewModel)object_1).ColumnModels.Where((ColumnGroupModel columnGroupModel2) => columnGroupModel2 != null && FhOCxNKVYiu(columnGroupModel2, rULPd6EEnFp, l0CPdrWQyLn, osrPdXRMTeg, onfPd0VkBWo)).ToList();
			if (list.Count <= 0)
			{
				list.AddRange(kSVPd1EtGR9);
			}
			else
			{
				list = list.Where((ColumnGroupModel c) => kSVPd1EtGR9.Contains(c)).ToList();
			}
		}
		else if (text == "same_section" || text == "by_section" || text2 == "by_section")
		{
			obj7 = ((ColumnDetailingViewModel)object_1).SelectedColumnModel;
			if (obj7 != null)
			{
				if (obj7 != null)
				{
					goto IL_060a;
				}
			}
			else
			{
				obj7 = ((ColumnDetailingViewModel)object_1).ColumnModels.FirstOrDefault();
				if (obj7 != null)
				{
					goto IL_060a;
				}
			}
			obj5 = null;
			goto IL_061a;
		}
		goto IL_026c;
		IL_016d:
		List<int> list3 = YeKCmCjJxqI(obj3);
		if (list3.Count > 0)
		{
			bool_1 = true;
			HashSet<int> qrZPdIUBbua = new HashSet<int>(list3);
			foreach (ColumnGroupModel cm in ((ColumnDetailingViewModel)object_1).ColumnModels)
			{
				if (cm == null)
				{
					continue;
				}
				bool flag4;
				if (!(flag4 = qrZPdIUBbua.Any((int id) => wgWCxLSby8d(cm, id))) && ((ColumnDetailingViewModel)object_1).dxjHWZxXfRi != null)
				{
					flag4 = ((ColumnDetailingViewModel)object_1).dxjHWZxXfRi.Any((ColumnGroupModel dup) => dup != null && H5qCx7x2vPG(cm, dup) && qrZPdIUBbua.Any((int id) => wgWCxLSby8d(dup, id)));
				}
				if (flag4 && !list.Contains(cm))
				{
					list.Add(cm);
				}
			}
		}
		if (jobject_0 != null)
		{
			JToken? jToken5 = jobject_0["target_section"];
			if (jToken5 != null)
			{
				obj6 = jToken5.Value<string>();
				if (obj6 != null)
				{
					goto IL_01a5;
				}
			}
			else
			{
				obj6 = null;
			}
		}
		else
		{
			obj6 = null;
		}
		if (jobject_0 != null)
		{
			JToken? jToken6 = jobject_0["section"];
			obj6 = ((jToken6 == null) ? null : jToken6.Value<string>());
		}
		else
		{
			obj6 = null;
		}
		goto IL_01a5;
		IL_0077:
		text2 = ((string)obj).Trim().ToLowerInvariant();
		if (jobject_0 != null)
		{
			JToken? jToken7 = jobject_0["apply_scope"];
			if (jToken7 != null)
			{
				obj2 = jToken7.Value<string>();
				if (obj2 != null)
				{
					goto IL_009c;
				}
			}
			else
			{
				obj2 = null;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_009c;
		IL_060a:
		obj5 = obj7.Stories?.FirstOrDefault();
		goto IL_061a;
	}

	private static bool ulICxmZDyov(string string_0, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return false;
		}
		Match match = Regex.Match(string_0.Trim(), "(\\d+(?:\\.\\d+)?)\\s*[xX\\*×]\\s*(\\d+(?:\\.\\d+)?)");
		if (!match.Success)
		{
			return false;
		}
		if (!double.TryParse(match.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double_0) || !double.TryParse(match.Groups[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double_1) || !(double_0 > 0.0))
		{
			return false;
		}
		return double_1 > 0.0;
	}

	private static bool BvxCxjIFSt4(ColumnStoryModel columnStoryModel_0, double double_0, double double_1, bool bool_1, double double_2 = 5.0)
	{
		if (columnStoryModel_0 == null)
		{
			return false;
		}
		if (!(Math.Abs(columnStoryModel_0.SectionB - double_0) > double_2) && Math.Abs(columnStoryModel_0.SectionH - double_1) <= double_2)
		{
			return true;
		}
		if (!bool_1 || Math.Abs(columnStoryModel_0.SectionB - double_1) > double_2 || !(Math.Abs(columnStoryModel_0.SectionH - double_0) <= double_2))
		{
			return false;
		}
		return true;
	}

	private static bool FhOCxNKVYiu(ColumnGroupModel columnGroupModel_0, string string_0, double? nullable_0, double? nullable_1, bool bool_1)
	{
		if (columnGroupModel_0?.Stories == null || columnGroupModel_0.Stories.Count == 0)
		{
			return false;
		}
		double b = 0.0;
		double h = 0.0;
		if (!nullable_0.HasValue || !nullable_1.HasValue || !(nullable_0.Value > 0.0) || !(nullable_1.Value > 0.0))
		{
			if (!ulICxmZDyov(string_0, out b, out h))
			{
				return false;
			}
		}
		else
		{
			b = nullable_0.Value;
			h = nullable_1.Value;
		}
		return columnGroupModel_0.Stories.Any((ColumnStoryModel s) => BvxCxjIFSt4(s, b, h, bool_1));
	}

	private static List<ColumnGroupModel> w2dCxceEm1r(IEnumerable<ColumnGroupModel> ienumerable_0, string string_0)
	{
		List<ColumnGroupModel> list = new List<ColumnGroupModel>();
		if (ienumerable_0 == null || string.IsNullOrWhiteSpace(string_0))
		{
			return list;
		}
		string string_1 = string_0.Trim();
		foreach (ColumnGroupModel item in ienumerable_0)
		{
			if (item != null && !string.IsNullOrWhiteSpace(item.HostMark) && LXYCxTtqe7w(item.HostMark, string_1))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static bool LXYCxTtqe7w(string string_0, string string_1)
	{
		if (ColumnDetailingViewModel.kCfH0R1nXPY(string_0) || ColumnDetailingViewModel.kCfH0R1nXPY(string_1))
		{
			return false;
		}
		string text = string_0.Trim();
		string text2 = string_1.Trim();
		if (!string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
		{
			string text3 = Regex.Replace(text, "[\\s\\-_]+", "");
			string text4 = Regex.Replace(text2, "[\\s\\-_]+", "");
			if (text3.Length == 0 || text4.Length == 0)
			{
				return false;
			}
			return string.Equals(text3, text4, StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static bool DOvCx3aCTL0(string string_0, string string_1)
	{
		if (string.IsNullOrWhiteSpace(string_0) || string.IsNullOrWhiteSpace(string_1))
		{
			return false;
		}
		string text = string_0.Trim();
		string text2 = string_1.Trim();
		if (string.Equals(text2, "all", StringComparison.OrdinalIgnoreCase) || text2 == "*")
		{
			return true;
		}
		if (!string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
		{
			MatchCollection matchCollection = Regex.Matches(text, "\\d+");
			MatchCollection matchCollection2 = Regex.Matches(text2, "\\d+");
			if (matchCollection.Count > 0 && matchCollection2.Count > 0)
			{
				if (matchCollection.Count == matchCollection2.Count)
				{
					for (int i = 0; i < matchCollection.Count; i++)
					{
						if (!int.TryParse(matchCollection[i].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || !int.TryParse(matchCollection2[i].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2) || result != result2)
						{
							return false;
						}
					}
					return Regex.IsMatch(text, "(?:\\bB\\d|\\bHAM|\\bHẦM)", RegexOptions.IgnoreCase) == Regex.IsMatch(text2, "(?:\\bB\\d|\\bHAM|\\bHẦM)", RegexOptions.IgnoreCase);
				}
				return false;
			}
			if (matchCollection.Count == 0 && matchCollection2.Count == 0)
			{
				if (text.IndexOf(text2, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
				return text2.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return false;
		}
		return true;
	}

	private static string tYFCxZond58(Element element_0)
	{
		object obj;
		if (element_0 != null)
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter == null)
			{
				obj = null;
			}
			else
			{
				string text = parameter.AsString();
				if (text == null)
				{
					obj = null;
				}
				else
				{
					obj = text.Trim();
					if (obj != null)
					{
						goto IL_001d;
					}
				}
			}
			obj = "";
			goto IL_001d;
		}
		return "";
		IL_001d:
		return (string)obj;
	}

	private static string i1hCxPtJ11C(Element element_0)
	{
		if (element_0 == null)
		{
			return "";
		}
		string text = tYFCxZond58(element_0);
		if (ColumnDetailingViewModel.kCfH0R1nXPY(text))
		{
			return $"C_{element_0.Id.bqynAg4Pog4()}";
		}
		return text;
	}

	private static string vaKCxRYEbjr(Document document_0, Element element_0)
	{
		if (document_0 == null || element_0 == null)
		{
			return "";
		}
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM) ?? element_0.get_Parameter(BuiltInParameter.SCHEDULE_LEVEL_PARAM);
		if (parameter != null && parameter.AsElementId() != ElementId.InvalidElementId && document_0.GetElement(parameter.AsElementId()) is Level { Name: var text })
		{
			if (text == null)
			{
				text = "";
			}
			return text;
		}
		return "";
	}

	private static JArray z17CxJfhiuO(JObject jobject_0)
	{
		if (jobject_0 == null)
		{
			return null;
		}
		JArray jArray = (jobject_0["column_configs"] as JArray) ?? (jobject_0["section_rules"] as JArray) ?? (jobject_0["rules"] as JArray) ?? (jobject_0["groups"] as JArray);
		if (jArray == null || jArray.Count <= 0)
		{
			return null;
		}
		return jArray;
	}

	private static JObject Nd9CxDpUeVv(JObject jobject_0, JObject jobject_1)
	{
		JObject jObject = default(JObject);
		jObject = default(JObject);
		jObject = default(JObject);
		jObject = new JObject();
		if (jobject_0 != null)
		{
			string[] array = new string[36]
			{
				"layout_source", "prefer_axis", "prefer_long_side", "cover", "cover_mm", "lap_multiplier", "lap_length_factor", "lap_factor", "splice_position", "splice_zone",
				"enable_sole_splicing", "staggered_splice", "is_staggered", "use_splice_gap_auto", "splice_gap_mm", "enable_splice_crank", "crank_slope", "foundation_height_mm", "foundation_depth_mm", "dowel_bend_mm",
				"dowel_type", "include_dowels", "top_anchor_mm", "top_anchor_length", "top_anchor_factor", "roof_anchor_mode", "top_anchor_mode", "anchor_top_bar_at_roof", "separate_dowels", "enable_dowel_stirrups",
				"enable_beam_joint_stirrups", "joint_spacing_mm", "l1_mm", "l2_mm", "auto_section_stirrup", "structural_stirrup_dia"
			};
			foreach (string propertyName in array)
			{
				if (jobject_0[propertyName] != null)
				{
					jObject[propertyName] = jobject_0[propertyName].DeepClone();
				}
			}
		}
		if (jobject_1 != null)
		{
			foreach (JProperty item in jobject_1.Properties())
			{
				jObject[item.Name] = item.Value?.DeepClone();
			}
		}
		return jObject;
	}

	private static List<ColumnGroupModel> hlrCxbMHsZh(JObject jobject_0, object object_1, List<ColumnGroupModel> list_0)
	{
		List<ColumnGroupModel> list = new List<ColumnGroupModel>();
		if (((ColumnDetailingViewModel)object_1)?.ColumnModels == null || ((ColumnDetailingViewModel)object_1).ColumnModels.Count == 0 || jobject_0 == null)
		{
			return list;
		}
		JToken? jToken = jobject_0["apply_to_all"];
		bool flag;
		List<ColumnGroupModel> list2;
		object obj;
		if (jToken == null || !jToken.Value<bool>())
		{
			JToken? jToken2 = jobject_0["apply_scope"];
			if (!string.Equals((jToken2 == null) ? null : jToken2.Value<string>(), "all", StringComparison.OrdinalIgnoreCase))
			{
				flag = false;
				list2 = ((ColumnDetailingViewModel)object_1).ColumnModels.Where((ColumnGroupModel c) => c != null).ToList();
				List<string> list3 = CbHCx9oQH4I(jobject_0);
				if (list3.Count > 0)
				{
					flag = true;
					foreach (string item in list3)
					{
						foreach (ColumnGroupModel item2 in w2dCxceEm1r(list2, item))
						{
							if (!list.Contains(item2))
							{
								list.Add(item2);
							}
						}
					}
				}
				List<int> list4 = YeKCmCjJxqI(jobject_0["column_ids"] ?? jobject_0["column_id"] ?? jobject_0["element_ids"]);
				if (list4.Count > 0)
				{
					flag = true;
					HashSet<int> RwrPddumaU4 = new HashSet<int>(list4);
					foreach (ColumnGroupModel cm in list2)
					{
						if ((RwrPddumaU4.Any((int id) => wgWCxLSby8d(cm, id)) || (((ColumnDetailingViewModel)object_1).dxjHWZxXfRi != null && ((ColumnDetailingViewModel)object_1).dxjHWZxXfRi.Any((ColumnGroupModel dup) => dup != null && H5qCx7x2vPG(cm, dup) && RwrPddumaU4.Any((int id) => wgWCxLSby8d(dup, id))))) && !list.Contains(cm))
						{
							list.Add(cm);
						}
					}
				}
				JToken? jToken3 = jobject_0["target_section"];
				if (jToken3 != null)
				{
					obj = jToken3.Value<string>();
					if (obj != null)
					{
						goto IL_00fe;
					}
				}
				else
				{
					obj = null;
				}
				JToken? jToken4 = jobject_0["section"];
				obj = ((jToken4 == null) ? null : jToken4.Value<string>());
				goto IL_00fe;
			}
		}
		return ((ColumnDetailingViewModel)object_1).ColumnModels.Where((ColumnGroupModel c) => c != null).ToList();
		IL_00fe:
		string Ia9Pdk9XQBS = (string)obj;
		double? biaPdAF8F55 = NGpCxwcSw13(jobject_0["section_b_mm"]);
		double? q93PdFJ2N4W = NGpCxwcSw13(jobject_0["section_h_mm"]);
		JToken? jToken5 = jobject_0["match_rotated_section"];
		bool WrfPdYva6BA = jToken5 == null || jToken5.Value<bool>();
		if (!string.IsNullOrWhiteSpace(Ia9Pdk9XQBS) || (biaPdAF8F55.HasValue && q93PdFJ2N4W.HasValue))
		{
			flag = true;
			List<ColumnGroupModel> nARPpHJajGk = list2.Where((ColumnGroupModel lcifHCnrH3HFPe5YYg2L_) => FhOCxNKVYiu(lcifHCnrH3HFPe5YYg2L_, Ia9Pdk9XQBS, biaPdAF8F55, q93PdFJ2N4W, WrfPdYva6BA)).ToList();
			if (list.Count <= 0)
			{
				list.AddRange(nARPpHJajGk);
			}
			else
			{
				list = list.Where((ColumnGroupModel c) => nARPpHJajGk.Contains(c)).ToList();
			}
		}
		if (!flag)
		{
			if (list_0 != null)
			{
				return list_0.Where((ColumnGroupModel c) => c != null).ToList();
			}
			return list;
		}
		return list;
	}

	private static string V3VCxv3hXeZ(ColumnGroupModel columnGroupModel_0)
	{
		object obj;
		if (columnGroupModel_0 == null || columnGroupModel_0.Stories == null || columnGroupModel_0.Stories.Count == 0)
		{
			ColumnGroupModel columnGroupModel2 = columnGroupModel_0;
			if (columnGroupModel2 == null)
			{
				obj = null;
			}
			else
			{
				obj = columnGroupModel2.HostMark;
				if (obj != null)
				{
					goto IL_002d;
				}
			}
			obj = "-";
			goto IL_002d;
		}
		ColumnStoryModel columnStoryModel = columnGroupModel_0.Stories[0];
		ColumnMainRebarItem gryPpC26Jrr = columnGroupModel_0.MainRebarList.FirstOrDefault();
		ColumnStirrupItem bSw4IAn6fLWYJ4oxSRhW_ = columnGroupModel_0.StirrupList.FirstOrDefault();
		bool flag = true;
		for (int i = 1; i < columnGroupModel_0.Stories.Count; i++)
		{
			ColumnStoryModel columnStoryModel2 = columnGroupModel_0.Stories[i];
			ColumnMainRebarItem e1PfANn6ROr4BGvUDCjF_ = ((i < columnGroupModel_0.MainRebarList.Count) ? columnGroupModel_0.MainRebarList[i] : gryPpC26Jrr);
			if (Math.Abs(columnStoryModel2.SectionB - columnStoryModel.SectionB) > 1.0 || !(Math.Abs(columnStoryModel2.SectionH - columnStoryModel.SectionH) <= 1.0) || yyVCxt9tVsP(columnStoryModel2, e1PfANn6ROr4BGvUDCjF_) != yyVCxt9tVsP(columnStoryModel, gryPpC26Jrr))
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			string value = string.Join(" → ", columnGroupModel_0.Stories.Select((ColumnStoryModel s, int idx) =>
			{
				ColumnMainRebarItem columnMainRebarItem2 = ((idx >= columnGroupModel_0.MainRebarList.Count) ? gryPpC26Jrr : columnGroupModel_0.MainRebarList[idx]);
				return $"{s.LevelName}({s.SectionB:0}x{s.SectionH:0}: {yyVCxt9tVsP(s, columnMainRebarItem2)} [{columnMainRebarItem2?.QuantityB ?? 2}x{columnMainRebarItem2?.QuantityH ?? 2}])";
			}));
			return $"{columnGroupModel_0.HostMark} (SL={columnGroupModel_0.GroupCount}, đai {KYSCxzylOZX(bSw4IAn6fLWYJ4oxSRhW_)}): {value}";
		}
		return $"{columnGroupModel_0.HostMark} (SL={columnGroupModel_0.GroupCount}, {columnGroupModel_0.Stories.Count} tầng [{columnStoryModel.SectionB:0}x{columnStoryModel.SectionH:0}]: {yyVCxt9tVsP(columnStoryModel, gryPpC26Jrr)} [{gryPpC26Jrr?.QuantityB ?? 2}x{gryPpC26Jrr?.QuantityH ?? 2}], đai {KYSCxzylOZX(bSw4IAn6fLWYJ4oxSRhW_)})";
		IL_002d:
		return (string)obj;
	}

	private static void s6RCxBtXrHF(object object_1, ColumnGroupModel columnGroupModel_0, JObject jobject_0, List<int> list_0, string string_0)
	{
		if (columnGroupModel_0?.Stories == null || columnGroupModel_0.Stories.Count == 0 || jobject_0 == null)
		{
			return;
		}
		zHLCxXraJBk(object_1, columnGroupModel_0, jobject_0);
		if (list_0 == null)
		{
			switch (string_0)
			{
			case "revit_design":
			case "fem":
			case "tcvn":
			{
				bool flag;
				if (!(flag = (bool)(McpUiAutomationHelper.P3SCl2S5AqM(object_1, typeof(ColumnDetailingViewModel), "TryApplyDesignFromExtensibleStorage", columnGroupModel_0) ?? ((object)false))))
				{
					flag = (bool)(McpUiAutomationHelper.P3SCl2S5AqM(object_1, typeof(ColumnDetailingViewModel), "TryLoadFromRevitSharedParameters", columnGroupModel_0) ?? ((object)false));
				}
				if (!flag)
				{
					McpUiAutomationHelper.P3SCl2S5AqM(object_1, typeof(ColumnDetailingViewModel), "ApplyRulesToColumn", columnGroupModel_0);
				}
				break;
			}
			case "side_rules":
			case "rules":
			case "auto_rules":
				McpUiAutomationHelper.P3SCl2S5AqM(object_1, typeof(ColumnDetailingViewModel), "ApplyRulesToColumn", columnGroupModel_0);
				break;
			}
		}
		List<int> list = list_0;
		if (list != null)
		{
			goto IL_004f;
		}
		JToken? jToken = jobject_0["target_section"];
		object obj;
		if (jToken != null)
		{
			obj = jToken.Value<string>();
			if (obj != null)
			{
				goto IL_01e3;
			}
		}
		else
		{
			obj = null;
		}
		JToken? jToken2 = jobject_0["section"];
		obj = ((jToken2 == null) ? null : jToken2.Value<string>());
		goto IL_01e3;
		IL_01e3:
		string text = (string)obj;
		double? num = NGpCxwcSw13(jobject_0["section_b_mm"]);
		double? num2 = NGpCxwcSw13(jobject_0["section_h_mm"]);
		JToken? jToken3 = jobject_0["match_rotated_section"];
		bool bool_ = jToken3 == null || jToken3.Value<bool>();
		if (columnGroupModel_0.Stories.Count > 1 && columnGroupModel_0.Stories.Any((ColumnStoryModel s) => !(Math.Abs(s.SectionB - columnGroupModel_0.Stories[0].SectionB) <= 5.0) || Math.Abs(s.SectionH - columnGroupModel_0.Stories[0].SectionH) > 5.0) && (!string.IsNullOrWhiteSpace(text) || (num.HasValue && num2.HasValue)))
		{
			double double_ = 0.0;
			double double_2 = 0.0;
			bool num3;
			if (!num.HasValue || !num2.HasValue)
			{
				num3 = ulICxmZDyov(text, out double_, out double_2);
			}
			else
			{
				if ((double_ = num.Value) <= 0.0)
				{
					goto IL_004f;
				}
				num3 = (double_2 = num2.Value) > 0.0;
			}
			if (num3)
			{
				List<int> list2 = new List<int>();
				for (int num4 = 0; num4 < columnGroupModel_0.Stories.Count; num4++)
				{
					if (BvxCxjIFSt4(columnGroupModel_0.Stories[num4], double_, double_2, bool_))
					{
						list2.Add(num4);
					}
				}
				if (list2.Count > 0)
				{
					list = list2;
				}
			}
		}
		goto IL_004f;
		IL_004f:
		if (list == null)
		{
			list = Enumerable.Range(0, columnGroupModel_0.Stories.Count).ToList();
		}
		t8ICxGCsItk(object_1, columnGroupModel_0, jobject_0, list);
		if (!(jobject_0["story_overrides"] is JArray { Count: >0 } jArray))
		{
			return;
		}
		foreach (JToken item in jArray)
		{
			if (item is JObject jObject)
			{
				List<int> list3 = YeKCmCjJxqI(jObject["story_indices"] ?? jObject["story_index"]);
				List<string> list4 = kjnCmi0eJ0I(jObject["level_names"] ?? jObject["story_levels"] ?? jObject["level_name"]);
				List<int> list5 = qT6CxWXMrTf(columnGroupModel_0, list3, list4);
				if ((list3.Count <= 0 && list4.Count <= 0) || list5.Count != 0)
				{
					t8ICxGCsItk(object_1, columnGroupModel_0, jObject, list5);
				}
			}
		}
	}

	private static void t8ICxGCsItk(object object_1, ColumnGroupModel columnGroupModel_0, object object_2, List<int> list_0)
	{
		JObject jObject = null;
		if (columnGroupModel_0?.Stories == null || object_2 == null || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		g7ICx0Z87wN((JObject)object_2, out var nullable_, out var nullable_2, out var nullable_3, out var string_, out var string_2, out var string_3, out var bool_);
		v5rCx22EabL((JObject)object_2, out var string_4, out var nullable_4, out var nullable_5, out var nullable_6);
		string string_5 = QTpCxhWoMse(object_2, bool_);
		double? num = NGpCxwcSw13(((JObject)object_2)["cover_mm"] ?? ((JObject)object_2)["cover"]);
		JToken? jToken = ((JObject)object_2)["is_dowel"];
		bool? flag;
		if (jToken != null)
		{
			flag = jToken.Value<bool>();
		}
		else
		{
			JToken? jToken2 = ((JObject)object_2)["include_dowels"];
			flag = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
		}
		bool? flag2 = flag;
		JToken? jToken3 = ((JObject)object_2)["has_top_anchor"];
		bool? flag3;
		if (jToken3 != null)
		{
			flag3 = jToken3.Value<bool>();
		}
		else
		{
			JToken? jToken4 = ((JObject)object_2)["anchor_top_bar_at_roof"];
			flag3 = ((jToken4 == null) ? ((bool?)null) : new bool?(jToken4.Value<bool>()));
		}
		bool? flag4 = flag3;
		JToken? jToken5 = ((JObject)object_2)["structural_action"];
		object obj;
		if (jToken5 != null)
		{
			obj = jToken5.Value<string>();
			if (obj != null)
			{
				goto IL_00bb;
			}
		}
		else
		{
			obj = null;
		}
		JToken? jToken6 = ((JObject)object_2)["auto_section_stirrup"];
		if (jToken6 != null)
		{
			obj = jToken6.Value<string>();
			if (obj != null)
			{
				goto IL_00bb;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_00bb;
		IL_00bb:
		string text = ((string)obj).Trim().ToLowerInvariant();
		JToken? jToken7 = ((JObject)object_2)["structural_stirrup_dia"];
		string text2 = ((jToken7 == null) ? null : jToken7.Value<string>());
		double? num2 = NGpCxwcSw13(((JObject)object_2)["structural_spacing_support"]);
		double? num3 = NGpCxwcSw13(((JObject)object_2)["structural_spacing_center"]);
		JArray jArray = ((JObject)object_2)["custom_pairs"] as JArray;
		foreach (int item in list_0)
		{
			if (item < 0 || item >= columnGroupModel_0.Stories.Count)
			{
				continue;
			}
			ColumnStoryModel columnStoryModel = columnGroupModel_0.Stories[item];
			ColumnMainRebarItem columnMainRebarItem2 = ((item >= columnGroupModel_0.MainRebarList.Count) ? null : columnGroupModel_0.MainRebarList[item]);
			ColumnStirrupItem columnStirrupItem2 = ((item >= columnGroupModel_0.StirrupList.Count) ? null : columnGroupModel_0.StirrupList[item]);
			ColumnStructuralStirrupItem columnStructuralStirrupItem = ((item >= columnGroupModel_0.StructuralStirrupList.Count) ? null : columnGroupModel_0.StructuralStirrupList[item]);
			bool flag5 = ((!columnStoryModel.IsRotatedRelative) ? columnStoryModel.SectionB : columnStoryModel.SectionH) < 150.0;
			if (columnMainRebarItem2 != null)
			{
				if (num.HasValue)
				{
					columnMainRebarItem2.Cover = Math.Max(15.0, num.Value);
				}
				if (string.IsNullOrWhiteSpace(string_))
				{
					if (!string.IsNullOrWhiteSpace(string_2))
					{
						columnMainRebarItem2.SideBDiameter = tD5CxSLrTyi(object_1, string_2);
					}
					if (!string.IsNullOrWhiteSpace(string_3))
					{
						columnMainRebarItem2.SideHDiameter = tD5CxSLrTyi(object_1, string_3);
					}
				}
				else
				{
					string text3 = (columnMainRebarItem2.Diameter = tD5CxSLrTyi(object_1, string_));
					if (!string.IsNullOrWhiteSpace(string_2) || !string.IsNullOrWhiteSpace(string_3))
					{
						columnMainRebarItem2.SideBDiameter = (string.IsNullOrWhiteSpace(string_2) ? text3 : tD5CxSLrTyi(object_1, string_2));
						columnMainRebarItem2.SideHDiameter = (string.IsNullOrWhiteSpace(string_3) ? text3 : tD5CxSLrTyi(object_1, string_3));
					}
					else
					{
						columnMainRebarItem2.Ukqn6Dyvbwm();
					}
				}
				if (!nullable_.HasValue || !nullable_2.HasValue)
				{
					if (!nullable_3.HasValue || nullable_3.Value < 4)
					{
						if (nullable_.HasValue)
						{
							columnMainRebarItem2.QuantityB = (flag5 ? 1 : Math.Max(2, nullable_.Value));
						}
						if (nullable_2.HasValue)
						{
							columnMainRebarItem2.QuantityH = Math.Max(2, nullable_2.Value);
						}
					}
					else
					{
						qJUCxIwujW0(columnStoryModel.SectionB, columnStoryModel.SectionH, flag5, nullable_3.Value, string_5, out var int_, out var int_2);
						columnMainRebarItem2.QuantityB = int_;
						columnMainRebarItem2.QuantityH = int_2;
					}
				}
				else
				{
					t97CxfT88j3(columnStoryModel.SectionB, columnStoryModel.SectionH, flag5, nullable_.Value, nullable_2.Value, string_5, out var int_3, out var int_4);
					columnMainRebarItem2.QuantityB = int_3;
					columnMainRebarItem2.QuantityH = int_4;
				}
				if (((JObject)object_2)["is_dowel"] == null)
				{
					if (flag2.HasValue && item == 0)
					{
						columnMainRebarItem2.IsDowel = flag2.Value;
					}
				}
				else
				{
					columnMainRebarItem2.IsDowel = ((JToken)object_2).Value<bool>((object)"is_dowel");
				}
				if (((JObject)object_2)["has_top_anchor"] == null)
				{
					if (flag4.HasValue && item == columnGroupModel_0.Stories.Count - 1)
					{
						columnMainRebarItem2.HasTopAnchor = flag4.Value;
					}
				}
				else
				{
					columnMainRebarItem2.HasTopAnchor = ((JToken)object_2).Value<bool>((object)"has_top_anchor");
				}
			}
			if (columnStirrupItem2 != null)
			{
				if (!string.IsNullOrWhiteSpace(string_4))
				{
					columnStirrupItem2.Diameter = tD5CxSLrTyi(object_1, string_4);
				}
				if (nullable_4.HasValue && nullable_4.Value > 0.0)
				{
					columnStirrupItem2.SpacingSupport = nullable_4.Value;
				}
				if (nullable_5.HasValue && nullable_5.Value > 0.0)
				{
					columnStirrupItem2.SpacingCenter = nullable_5.Value;
				}
				if (nullable_6.HasValue)
				{
					columnStirrupItem2.DistributionType = nullable_6.Value;
				}
			}
			if (columnStructuralStirrupItem == null)
			{
				continue;
			}
			if (string.IsNullOrWhiteSpace(text2))
			{
				if (!string.IsNullOrWhiteSpace(string_4))
				{
					columnStructuralStirrupItem.Diameter = tD5CxSLrTyi(object_1, string_4);
				}
			}
			else
			{
				columnStructuralStirrupItem.Diameter = tD5CxSLrTyi(object_1, text2);
			}
			if (!num2.HasValue || !(num2.Value >= 50.0))
			{
				if (columnStirrupItem2 != null && (nullable_4.HasValue || !string.IsNullOrWhiteSpace(text)))
				{
					columnStructuralStirrupItem.SpacingSupport = columnStirrupItem2.SpacingSupport;
				}
			}
			else
			{
				columnStructuralStirrupItem.SpacingSupport = num2.Value;
			}
			if (!num3.HasValue || !(num3.Value >= 50.0))
			{
				if (columnStirrupItem2 != null && (nullable_5.HasValue || !string.IsNullOrWhiteSpace(text)))
				{
					columnStructuralStirrupItem.SpacingCenter = columnStirrupItem2.SpacingCenter;
				}
			}
			else
			{
				columnStructuralStirrupItem.SpacingCenter = num3.Value;
			}
			if (jArray == null || jArray.Count <= 0)
			{
				int? num4;
				int? num5;
				switch (text)
				{
				case "clear_pairs":
				case "clear":
				case "none":
					columnStructuralStirrupItem.tlEn6El0jJa();
					columnStructuralStirrupItem.vpgn647fGmY();
					break;
				case "auto_c":
				case "auto_closed":
					if (columnMainRebarItem2 != null)
					{
						ag9CxyAMnYB(columnStructuralStirrupItem, columnMainRebarItem2.QuantityB, columnMainRebarItem2.QuantityH, flag5, text);
						break;
					}
					goto IL_08fe;
				default:
					{
						if (text.IndexOf("auto", StringComparison.OrdinalIgnoreCase) < 0)
						{
							switch (text)
							{
							case "c":
							case "closed":
							case "kin":
								break;
							default:
								goto IL_08fe;
							}
						}
						goto case "auto_c";
					}
					IL_08fe:
					if (!(text == "toggle_pair"))
					{
						break;
					}
					num4 = Q06CxQ2Xxrf(((JObject)object_2)["bar1"] ?? ((JObject)object_2)["bar_idx_1"] ?? ((JObject)object_2)["idx1"]);
					num5 = Q06CxQ2Xxrf(((JObject)object_2)["bar2"] ?? ((JObject)object_2)["bar_idx_2"] ?? ((JObject)object_2)["idx2"]);
					if (num4.HasValue && num5.HasValue)
					{
						int num6 = pRKCmeloCMf(((JObject)object_2)["type"] ?? ((JObject)object_2)["pair_type"]);
						if (num6 == 1)
						{
							columnStructuralStirrupItem.IsClosedStirrup = true;
						}
						columnStructuralStirrupItem.Lnin6gHJ26C(num4.Value, num5.Value, num6);
						columnStructuralStirrupItem.vpgn647fGmY();
					}
					break;
				}
				continue;
			}
			columnStructuralStirrupItem.tlEn6El0jJa();
			bool flag6 = false;
			foreach (JToken item2 in jArray)
			{
				int? num7;
				int? num8;
				object obj2;
				if (!(item2 is JArray { Count: >=2 } jArray2))
				{
					if ((jObject = item2 as JObject) == null)
					{
						continue;
					}
					num7 = Q06CxQ2Xxrf(jObject["bar1"] ?? jObject["bar_idx_1"] ?? jObject["idx1"]);
					num8 = Q06CxQ2Xxrf(jObject["bar2"] ?? jObject["bar_idx_2"] ?? jObject["idx2"]);
					JToken? jToken8 = jObject["dia"];
					if (jToken8 != null)
					{
						obj2 = jToken8.Value<string>();
						if (obj2 != null)
						{
							goto IL_0709;
						}
					}
					else
					{
						obj2 = null;
					}
					JToken? jToken9 = jObject["diameter"];
					obj2 = ((jToken9 == null) ? null : jToken9.Value<string>());
					goto IL_0709;
				}
				int? num9 = Q06CxQ2Xxrf(jArray2[0]);
				int? num10 = Q06CxQ2Xxrf(jArray2[1]);
				if (num9.HasValue && num10.HasValue)
				{
					int num11 = ((jArray2.Count >= 3) ? pRKCmeloCMf(jArray2[2]) : 0);
					if (num11 == 1)
					{
						flag6 = true;
					}
					columnStructuralStirrupItem.Lnin6gHJ26C(num9.Value, num10.Value, num11);
				}
				continue;
				IL_0709:
				string text5 = (string)obj2;
				if (!string.IsNullOrWhiteSpace(text5))
				{
					columnStructuralStirrupItem.Diameter = tD5CxSLrTyi(object_1, text5);
				}
				if (num7.HasValue && num8.HasValue)
				{
					int num12 = pRKCmeloCMf(jObject["type"] ?? jObject["pair_type"]);
					if (num12 == 1)
					{
						flag6 = true;
					}
					columnStructuralStirrupItem.Lnin6gHJ26C(num7.Value, num8.Value, num12);
				}
			}
			if (flag6)
			{
				columnStructuralStirrupItem.IsClosedStirrup = true;
			}
			columnStructuralStirrupItem.vpgn647fGmY();
		}
	}

	private static string QTpCxhWoMse(object object_1, bool bool_1)
	{
		if (object_1 != null)
		{
			JToken? jToken = ((JObject)object_1)["prefer_axis"];
			string text = ((jToken == null) ? null : jToken.Value<string>()?.Trim().ToLowerInvariant());
			if (!string.IsNullOrWhiteSpace(text))
			{
				if (text.IndexOf("short", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("ngan", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return "short_side";
				}
				if (text.IndexOf("exact", StringComparison.OrdinalIgnoreCase) < 0)
				{
					switch (text)
					{
					case "bh":
					case "fixed":
						break;
					case "b":
					case "width":
						return "axis_b";
					case "h":
					case "depth":
						return "axis_h";
					default:
						return "long_side";
					}
				}
				return "exact_bh";
			}
			if (((JObject)object_1)["prefer_long_side"] != null)
			{
				if (!((JToken)object_1).Value<bool>((object)"prefer_long_side"))
				{
					return "short_side";
				}
				return "long_side";
			}
			if (!bool_1 && (((JObject)object_1)["qty_b"] == null || ((JObject)object_1)["qty_h"] == null) && (((JObject)object_1)["nb"] == null || ((JObject)object_1)["nh"] == null))
			{
				return "long_side";
			}
			return "exact_bh";
		}
		return "long_side";
	}

	private static double? NGpCxwcSw13(object object_1)
	{
		if (AgGCx602SqI(object_1, out var double_))
		{
			return double_;
		}
		return null;
	}

	private static int? Q06CxQ2Xxrf(object object_1)
	{
		if (object_1 == null || ((JToken)object_1).Type == JTokenType.Null)
		{
			return null;
		}
		if (((JToken)object_1).Type != JTokenType.Integer)
		{
			if (!AgGCx602SqI(object_1, out var double_))
			{
				return null;
			}
			return (int)Math.Round(double_);
		}
		return ((IEnumerable<JToken>)object_1).Value<int>();
	}

	private static bool AgGCx602SqI(object object_1, out double double_0)
	{
		double_0 = 0.0;
		if (object_1 != null && ((JToken)object_1).Type != JTokenType.Null)
		{
			if (((JToken)object_1).Type == JTokenType.Float || ((JToken)object_1).Type == JTokenType.Integer)
			{
				double_0 = ((IEnumerable<JToken>)object_1).Value<double>();
				if (double.IsNaN(double_0))
				{
					return false;
				}
				return !double.IsInfinity(double_0);
			}
			string text = object_1.ToString().Trim();
			if (!string.IsNullOrEmpty(text))
			{
				Match match = Regex.Match(text, "^1\\s*[:/]\\s*(\\d+(?:\\.\\d+)?)$");
				if (!match.Success || !double.TryParse(match.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double_0))
				{
					Match match2 = Regex.Match(text.Replace(',', '.'), "-?\\d+(?:\\.\\d+)?");
					if (!match2.Success || !double.TryParse(match2.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double_0))
					{
						return false;
					}
					return true;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private static int M1LCxrg1UJp(object object_1, int int_1)
	{
		if (!AgGCx602SqI(object_1, out var double_) || double_ < 5.0 || !(double_ <= 500.0))
		{
			return int_1;
		}
		return (int)Math.Round(double_);
	}

	private static void zHLCxXraJBk(object object_1, ColumnGroupModel columnGroupModel_0, object object_2)
	{
		if (columnGroupModel_0 == null || object_2 == null)
		{
			return;
		}
		double? num = NGpCxwcSw13(((JObject)object_2)["cover_mm"] ?? ((JObject)object_2)["cover"]);
		if (num.HasValue)
		{
			columnGroupModel_0.Cover = Math.Max(15.0, num.Value);
		}
		double? num2 = NGpCxwcSw13(((JObject)object_2)["lap_multiplier"] ?? ((JObject)object_2)["lap_length_factor"] ?? ((JObject)object_2)["lap_factor"]);
		if (num2.HasValue)
		{
			columnGroupModel_0.LapLengthMultiplier = Math.Max(20.0, num2.Value);
		}
		JToken jToken = ((JObject)object_2)["enable_sole_splicing"] ?? ((JObject)object_2)["staggered_splice"] ?? ((JObject)object_2)["is_staggered"];
		if (jToken != null && jToken.Type == JTokenType.Boolean)
		{
			columnGroupModel_0.EnableSoleSplicing = jToken.Value<bool>();
		}
		if (((JObject)object_2)["use_splice_gap_auto"] != null && ((JObject)object_2)["use_splice_gap_auto"].Type == JTokenType.Boolean)
		{
			columnGroupModel_0.UseSpliceGapAuto = ((JToken)object_2).Value<bool>((object)"use_splice_gap_auto");
		}
		double? num3 = NGpCxwcSw13(((JObject)object_2)["splice_gap_mm"]);
		if (num3.HasValue)
		{
			columnGroupModel_0.SpliceGap = Math.Max(0.0, num3.Value);
			if (((JObject)object_2)["use_splice_gap_auto"] == null)
			{
				columnGroupModel_0.UseSpliceGapAuto = false;
			}
		}
		if (((JObject)object_2)["enable_splice_crank"] != null && ((JObject)object_2)["enable_splice_crank"].Type == JTokenType.Boolean)
		{
			columnGroupModel_0.EnableSpliceCrank = ((JToken)object_2).Value<bool>((object)"enable_splice_crank");
		}
		double? num4 = NGpCxwcSw13(((JObject)object_2)["crank_slope"] ?? ((JObject)object_2)["splice_crank_slope"]);
		if (num4.HasValue && num4.Value > 0.5)
		{
			columnGroupModel_0.SpliceCrankSlope = num4.Value;
		}
		JToken? jToken2 = ((JObject)object_2)["splice_position"];
		object obj;
		if (jToken2 == null)
		{
			obj = null;
		}
		else
		{
			obj = jToken2.Value<string>();
			if (obj != null)
			{
				goto IL_0477;
			}
		}
		JToken? jToken3 = ((JObject)object_2)["splice_zone"];
		if (jToken3 != null)
		{
			obj = jToken3.Value<string>();
			if (obj != null)
			{
				goto IL_0477;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_0477;
		IL_0477:
		string text = ((string)obj).Trim();
		if (!string.IsNullOrEmpty(text))
		{
			if (text.IndexOf("giua", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("giữa", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("mid", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("center", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				columnGroupModel_0.SplicePositionMode = ColumnSplicePositionMode.MidStory;
			}
			else if (text.IndexOf("chan", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("chân", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("bot", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("floor", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				columnGroupModel_0.SplicePositionMode = ColumnSplicePositionMode.Bottom;
			}
		}
		double? num5 = NGpCxwcSw13(((JObject)object_2)["foundation_height_mm"] ?? ((JObject)object_2)["foundation_depth_mm"]);
		if (num5.HasValue)
		{
			columnGroupModel_0.FoundationHeight = Math.Max(200.0, num5.Value);
		}
		double? num6 = NGpCxwcSw13(((JObject)object_2)["dowel_bend_mm"]);
		if (num6.HasValue)
		{
			columnGroupModel_0.DowelHorizontalBend = Math.Max(0.0, num6.Value);
		}
		JToken? jToken4 = ((JObject)object_2)["dowel_type"];
		object obj2;
		if (jToken4 != null)
		{
			obj2 = jToken4.Value<string>();
			if (obj2 != null)
			{
				goto IL_00be;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_00be;
		IL_00be:
		string text2 = ((string)obj2).Trim();
		if (!string.IsNullOrEmpty(text2))
		{
			if (text2.IndexOf("thang", StringComparison.OrdinalIgnoreCase) < 0 && text2.IndexOf("thẳng", StringComparison.OrdinalIgnoreCase) < 0 && text2.IndexOf("straight", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if ((text2.IndexOf("be", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("bẻ", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("hook", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("l", StringComparison.OrdinalIgnoreCase) >= 0) && columnGroupModel_0.DowelHorizontalBend < 100.0)
				{
					columnGroupModel_0.DowelHorizontalBend = 300.0;
				}
			}
			else
			{
				columnGroupModel_0.DowelHorizontalBend = 0.0;
			}
		}
		ObservableCollection<ColumnMainRebarItem> mainRebarList = columnGroupModel_0.MainRebarList;
		object obj3;
		if (mainRebarList != null)
		{
			ColumnMainRebarItem? columnMainRebarItem2 = mainRebarList.LastOrDefault();
			if (columnMainRebarItem2 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = columnMainRebarItem2.Diameter;
				if (obj3 != null)
				{
					goto IL_00ef;
				}
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "D20";
		goto IL_00ef;
		IL_0185:
		object obj4;
		string text3 = ((string)obj4).Trim();
		double num7;
		if (!string.IsNullOrEmpty(text3))
		{
			if (text3.IndexOf("thang", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("thẳng", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("straight", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("none", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				columnGroupModel_0.TopAnchorLength = 0.0;
				if (columnGroupModel_0.MainRebarList != null && columnGroupModel_0.MainRebarList.Count > 0)
				{
					columnGroupModel_0.MainRebarList[columnGroupModel_0.MainRebarList.Count - 1].HasTopAnchor = false;
				}
			}
			else
			{
				if (!(columnGroupModel_0.TopAnchorLength >= 100.0))
				{
					columnGroupModel_0.TopAnchorLength = Math.Max(250.0, Math.Round(15.0 * num7, 0));
				}
				if (columnGroupModel_0.MainRebarList != null && columnGroupModel_0.MainRebarList.Count > 0)
				{
					columnGroupModel_0.MainRebarList[columnGroupModel_0.MainRebarList.Count - 1].HasTopAnchor = true;
				}
			}
		}
		if (((JObject)object_2)["anchor_top_bar_at_roof"] != null && ((JObject)object_2)["anchor_top_bar_at_roof"].Type == JTokenType.Boolean)
		{
			bool flag = ((JToken)object_2).Value<bool>((object)"anchor_top_bar_at_roof");
			if (columnGroupModel_0.MainRebarList != null && columnGroupModel_0.MainRebarList.Count > 0)
			{
				columnGroupModel_0.MainRebarList[columnGroupModel_0.MainRebarList.Count - 1].HasTopAnchor = flag;
			}
			if (flag && columnGroupModel_0.TopAnchorLength < 100.0)
			{
				columnGroupModel_0.TopAnchorLength = 300.0;
			}
		}
		if (((JObject)object_2)["include_dowels"] != null && ((JObject)object_2)["include_dowels"].Type == JTokenType.Boolean)
		{
			bool isDowel = ((JToken)object_2).Value<bool>((object)"include_dowels");
			if (columnGroupModel_0.MainRebarList != null && columnGroupModel_0.MainRebarList.Count > 0)
			{
				columnGroupModel_0.MainRebarList[0].IsDowel = isDowel;
			}
		}
		if (((JObject)object_2)["separate_dowels"] != null && ((JObject)object_2)["separate_dowels"].Type == JTokenType.Boolean)
		{
			columnGroupModel_0.SeparateFoundationDowels = ((JToken)object_2).Value<bool>((object)"separate_dowels");
		}
		if (((JObject)object_2)["enable_dowel_stirrups"] != null && ((JObject)object_2)["enable_dowel_stirrups"].Type == JTokenType.Boolean)
		{
			columnGroupModel_0.EnableFoundationDowelStirrup = ((JToken)object_2).Value<bool>((object)"enable_dowel_stirrups");
		}
		if (((JObject)object_2)["enable_beam_joint_stirrups"] == null || ((JObject)object_2)["enable_beam_joint_stirrups"].Type != JTokenType.Boolean)
		{
			double? num8 = NGpCxwcSw13(((JObject)object_2)["joint_spacing_mm"]);
			if (num8.HasValue)
			{
				double valueOrDefault = num8.GetValueOrDefault();
				if (!(valueOrDefault <= 0.0))
				{
					columnGroupModel_0.EnableBeamJointStirrups = true;
				}
			}
		}
		else
		{
			columnGroupModel_0.EnableBeamJointStirrups = ((JToken)object_2).Value<bool>((object)"enable_beam_joint_stirrups");
		}
		double? num9 = NGpCxwcSw13(((JObject)object_2)["l1_mm"] ?? ((JObject)object_2)["l2_mm"]);
		if (num9.HasValue && num9.Value >= 300.0 && columnGroupModel_0.Stories != null && columnGroupModel_0.Stories.Count > 0)
		{
			double num10 = Math.Round(columnGroupModel_0.Stories.Average((ColumnStoryModel s) => Math.Max(1500.0, s.ClearHeight)) / num9.Value, 1);
			if (num10 >= 2.5 && num10 <= 10.0)
			{
				columnGroupModel_0.SupportZoneDivisor = num10;
			}
		}
		return;
		IL_00ef:
		num7 = L99CmHRgske((string)obj3);
		double? num11 = NGpCxwcSw13(((JObject)object_2)["top_anchor_mm"] ?? ((JObject)object_2)["top_anchor_length"]);
		double? num12 = NGpCxwcSw13(((JObject)object_2)["top_anchor_factor"]);
		if (!num11.HasValue)
		{
			if (num12.HasValue && !(num12.Value <= 0.0))
			{
				columnGroupModel_0.TopAnchorLength = Math.Round(num12.Value * num7, 0);
			}
		}
		else
		{
			columnGroupModel_0.TopAnchorLength = Math.Max(0.0, num11.Value);
		}
		JToken? jToken5 = ((JObject)object_2)["roof_anchor_mode"];
		if (jToken5 == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = jToken5.Value<string>();
			if (obj4 != null)
			{
				goto IL_0185;
			}
		}
		JToken? jToken6 = ((JObject)object_2)["top_anchor_mode"];
		if (jToken6 == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = jToken6.Value<string>();
			if (obj4 != null)
			{
				goto IL_0185;
			}
		}
		obj4 = "";
		goto IL_0185;
	}

	private static void g7ICx0Z87wN(JObject jobject_0, out int? nullable_0, out int? nullable_1, out int? nullable_2, out string string_0, out string string_1, out string string_2, out bool bool_1)
	{
		bool_1 = false;
		object obj;
		if (jobject_0 == null)
		{
			obj = null;
		}
		else
		{
			obj = jobject_0["qty_b"];
			if (obj != null)
			{
				goto IL_001f;
			}
		}
		obj = jobject_0?["nb"];
		goto IL_001f;
		IL_0042:
		object obj2;
		nullable_1 = Q06CxQ2Xxrf(obj2);
		nullable_2 = Q06CxQ2Xxrf(jobject_0?["total_bars"]);
		object obj3;
		if (jobject_0 != null)
		{
			JToken? jToken = jobject_0["main_dia"];
			if (jToken == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = jToken.Value<string>();
				if (obj3 != null)
				{
					goto IL_00b3;
				}
			}
		}
		else
		{
			obj3 = null;
		}
		if (jobject_0 != null)
		{
			JToken? jToken2 = jobject_0["corner_dia"];
			if (jToken2 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = jToken2.Value<string>();
				if (obj3 != null)
				{
					goto IL_00b3;
				}
			}
		}
		else
		{
			obj3 = null;
		}
		if (jobject_0 != null)
		{
			JToken? jToken3 = jobject_0["diameter"];
			obj3 = ((jToken3 == null) ? null : jToken3.Value<string>());
		}
		else
		{
			obj3 = null;
		}
		goto IL_00b3;
		IL_001f:
		nullable_0 = Q06CxQ2Xxrf(obj);
		if (jobject_0 != null)
		{
			obj2 = jobject_0["qty_h"];
			if (obj2 != null)
			{
				goto IL_0042;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = jobject_0?["nh"];
		goto IL_0042;
		IL_0153:
		object obj4;
		string text = (string)obj4;
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		string input = text.Trim();
		Match match = Regex.Match(input, "(\\d+)\\s*[xX\\*×]\\s*(\\d+)\\s*(?:[dDØøΦ]\\s*(\\d+))?");
		if (match.Success)
		{
			bool_1 = true;
			if (!nullable_0.HasValue && int.TryParse(match.Groups[1].Value, out var result))
			{
				nullable_0 = result;
			}
			if (!nullable_1.HasValue && int.TryParse(match.Groups[2].Value, out var result2))
			{
				nullable_1 = result2;
			}
			if (string.IsNullOrWhiteSpace(string_0) && match.Groups[3].Success)
			{
				string_0 = "D" + match.Groups[3].Value;
			}
			return;
		}
		Match match2 = Regex.Match(input, "(\\d+)\\s*[dDØøΦ]\\s*(\\d+)\\s*\\+\\s*(\\d+)\\s*[dDØøΦ]\\s*(\\d+)");
		if (match2.Success)
		{
			int num = int.Parse(match2.Groups[1].Value, CultureInfo.InvariantCulture);
			string text2 = "D" + match2.Groups[2].Value;
			int num2 = int.Parse(match2.Groups[3].Value, CultureInfo.InvariantCulture);
			string text3 = "D" + match2.Groups[4].Value;
			if (!nullable_2.HasValue)
			{
				nullable_2 = num + num2;
			}
			if (string.IsNullOrWhiteSpace(string_0))
			{
				string_0 = text2;
			}
			if (string.IsNullOrWhiteSpace(string_1))
			{
				string_1 = text3;
			}
			if (string.IsNullOrWhiteSpace(string_2))
			{
				string_2 = text3;
			}
			return;
		}
		Match match3 = Regex.Match(input, "(\\d+)\\s*[dDØøΦ]\\s*(\\d+)");
		if (match3.Success)
		{
			if (!nullable_2.HasValue && int.TryParse(match3.Groups[1].Value, out var result3))
			{
				nullable_2 = result3;
			}
			if (string.IsNullOrWhiteSpace(string_0))
			{
				string_0 = "D" + match3.Groups[2].Value;
			}
		}
		return;
		IL_00b3:
		string_0 = (string)obj3;
		object obj5;
		if (jobject_0 != null)
		{
			JToken? jToken4 = jobject_0["side_b_dia"];
			obj5 = ((jToken4 == null) ? null : jToken4.Value<string>());
		}
		else
		{
			obj5 = null;
		}
		string_1 = (string)obj5;
		object obj6;
		if (jobject_0 == null)
		{
			obj6 = null;
		}
		else
		{
			JToken? jToken5 = jobject_0["side_h_dia"];
			obj6 = ((jToken5 == null) ? null : jToken5.Value<string>());
		}
		string_2 = (string)obj6;
		object obj7;
		if (jobject_0 == null)
		{
			obj7 = null;
		}
		else
		{
			JToken? jToken6 = jobject_0["corner_bars"];
			obj7 = ((jToken6 != null) ? jToken6.Value<string>() : null);
		}
		string text4 = (string)obj7;
		object obj8;
		if (jobject_0 == null)
		{
			obj8 = null;
		}
		else
		{
			JToken? jToken7 = jobject_0["side_bars"];
			obj8 = ((jToken7 != null) ? jToken7.Value<string>() : null);
		}
		string text5 = (string)obj8;
		int result4 = 0;
		int result5 = 0;
		if (!string.IsNullOrWhiteSpace(text4))
		{
			Match match4 = Regex.Match(text4.Trim(), "(\\d+)\\s*[dDØøΦ]\\s*(\\d+)");
			if (match4.Success)
			{
				int.TryParse(match4.Groups[1].Value, out result4);
				if (string.IsNullOrWhiteSpace(string_0))
				{
					string_0 = "D" + match4.Groups[2].Value;
				}
			}
		}
		if (!string.IsNullOrWhiteSpace(text5))
		{
			Match match5 = Regex.Match(text5.Trim(), "(\\d+)\\s*[dDØøΦ]\\s*(\\d+)");
			if (match5.Success)
			{
				int.TryParse(match5.Groups[1].Value, out result5);
				string text6 = "D" + match5.Groups[2].Value;
				if (string.IsNullOrWhiteSpace(string_1))
				{
					string_1 = text6;
				}
				if (string.IsNullOrWhiteSpace(string_2))
				{
					string_2 = text6;
				}
			}
		}
		if (!nullable_2.HasValue && result4 > 0 && result5 >= 0 && !string.IsNullOrWhiteSpace(text5))
		{
			nullable_2 = result4 + result5;
		}
		if (jobject_0 == null)
		{
			obj4 = null;
		}
		else
		{
			JToken? jToken8 = jobject_0["main_bars"];
			if (jToken8 != null)
			{
				obj4 = jToken8.Value<string>();
				if (obj4 != null)
				{
					goto IL_0153;
				}
			}
			else
			{
				obj4 = null;
			}
		}
		if (jobject_0 != null)
		{
			JToken? jToken9 = jobject_0["main_bar_spec"];
			obj4 = ((jToken9 == null) ? null : jToken9.Value<string>());
		}
		else
		{
			obj4 = null;
		}
		goto IL_0153;
	}

	private static void v5rCx22EabL(JObject jobject_0, out string string_0, out double? nullable_0, out double? nullable_1, out StirrupDistributionType? nullable_2)
	{
		object obj;
		if (jobject_0 != null)
		{
			JToken? jToken = jobject_0["stirrup_dia"];
			obj = ((jToken == null) ? null : jToken.Value<string>());
		}
		else
		{
			obj = null;
		}
		string_0 = (string)obj;
		object obj2;
		if (jobject_0 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = jobject_0["spacing_support"];
			if (obj2 != null)
			{
				goto IL_0042;
			}
		}
		if (jobject_0 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = jobject_0["s1_mm"];
			if (obj2 != null)
			{
				goto IL_0042;
			}
		}
		obj2 = jobject_0?["stirrup_end_spacing"];
		goto IL_0042;
		IL_007b:
		object obj3;
		nullable_1 = NGpCxwcSw13(obj3);
		nullable_2 = null;
		object obj4;
		if (jobject_0 == null)
		{
			obj4 = null;
		}
		else
		{
			JToken? jToken2 = jobject_0["distribution_type"];
			obj4 = ((jToken2 == null) ? null : jToken2.Value<string>());
		}
		string text = (string)obj4;
		if (!string.IsNullOrWhiteSpace(text) && Enum.TryParse<StirrupDistributionType>(text.Trim(), ignoreCase: true, out var result))
		{
			nullable_2 = result;
		}
		object obj5;
		if (jobject_0 != null)
		{
			JToken? jToken3 = jobject_0["stirrups"];
			if (jToken3 == null)
			{
				obj5 = null;
			}
			else
			{
				obj5 = jToken3.Value<string>();
				if (obj5 != null)
				{
					goto IL_00d8;
				}
			}
		}
		else
		{
			obj5 = null;
		}
		if (jobject_0 != null)
		{
			JToken? jToken4 = jobject_0["stirrup_spec"];
			obj5 = ((jToken4 == null) ? null : jToken4.Value<string>());
		}
		else
		{
			obj5 = null;
		}
		goto IL_00d8;
		IL_00d8:
		string text2 = (string)obj5;
		if (string.IsNullOrWhiteSpace(text2))
		{
			if (nullable_0.HasValue && nullable_1.HasValue && !nullable_2.HasValue)
			{
				nullable_2 = ((Math.Abs(nullable_0.Value - nullable_1.Value) >= 1.0) ? StirrupDistributionType.ThreeZone : StirrupDistributionType.Uniform);
			}
			return;
		}
		Match match = Regex.Match(text2.Trim(), "[dDØøΦ]?\\s*(\\d+)\\s*[aA@\\-]\\s*(\\d+)(?:\\s*[/\\-]\\s*(\\d+))?");
		if (!match.Success)
		{
			return;
		}
		if (string.IsNullOrWhiteSpace(string_0))
		{
			string_0 = "D" + match.Groups[1].Value;
		}
		if (!nullable_0.HasValue && double.TryParse(match.Groups[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
		{
			nullable_0 = result2;
		}
		if (match.Groups[3].Success && double.TryParse(match.Groups[3].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result3))
		{
			if (!nullable_1.HasValue)
			{
				nullable_1 = result3;
			}
			if (!nullable_2.HasValue)
			{
				nullable_2 = StirrupDistributionType.ThreeZone;
			}
		}
		else if (nullable_0.HasValue)
		{
			if (!nullable_1.HasValue)
			{
				nullable_1 = nullable_0.Value;
			}
			if (!nullable_2.HasValue)
			{
				nullable_2 = StirrupDistributionType.Uniform;
			}
		}
		return;
		IL_0042:
		nullable_0 = NGpCxwcSw13(obj2);
		if (jobject_0 != null)
		{
			obj3 = jobject_0["spacing_center"];
			if (obj3 != null)
			{
				goto IL_007b;
			}
		}
		else
		{
			obj3 = null;
		}
		if (jobject_0 != null)
		{
			obj3 = jobject_0["s2_mm"];
			if (obj3 != null)
			{
				goto IL_007b;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = jobject_0?["stirrup_mid_spacing"];
		goto IL_007b;
	}

	private static void t97CxfT88j3(double double_0, double double_1, bool bool_1, int int_1, int int_2, string string_0, out int int_3, out int int_4)
	{
		if (bool_1 || double_0 < 150.0)
		{
			int_3 = 1;
			int_4 = Math.Max(2, Math.Max(int_1, int_2));
			return;
		}
		int num = Math.Max(2, int_1);
		int num2 = Math.Max(2, int_2);
		if (num != num2 && !(string_0 == "exact_bh"))
		{
			int num3 = Math.Max(num, num2);
			int num4 = Math.Min(num, num2);
			switch (string_0)
			{
			case "short_side":
				if (double_0 > double_1)
				{
					int_3 = num4;
					int_4 = num3;
				}
				else
				{
					int_3 = num3;
					int_4 = num4;
				}
				return;
			case "axis_b":
				int_3 = num3;
				int_4 = num4;
				return;
			case "axis_h":
				int_3 = num4;
				int_4 = num3;
				return;
			}
			if (double_0 <= double_1)
			{
				if (double_1 <= double_0)
				{
					int_3 = num;
					int_4 = num2;
				}
				else
				{
					int_3 = num4;
					int_4 = num3;
				}
			}
			else
			{
				int_3 = num3;
				int_4 = num4;
			}
		}
		else
		{
			int_3 = num;
			int_4 = num2;
		}
	}

	private static void qJUCxIwujW0(double double_0, double double_1, bool bool_1, int int_1, string string_0, out int int_2, out int int_3)
	{
		if (!bool_1 && double_0 >= 150.0)
		{
			int num = Math.Max(4, int_1);
			if (num % 2 != 0)
			{
				num++;
			}
			int num2 = num / 2 + 2;
			int val;
			int num6;
			if (!(Math.Abs(double_0 - double_1) < 40.0))
			{
				double num3 = Math.Max(double_0, double_1);
				double num4 = Math.Min(double_0, double_1);
				if (num != 8 || !(num4 <= 250.0))
				{
					double num5 = num3 / Math.Max(1.0, num3 + num4);
					val = (int)Math.Round((double)num2 * num5);
					val = Math.Max(2, Math.Min(num2 - 2, val));
					num6 = Math.Max(2, num2 - val);
					if (val < num6)
					{
						int num7 = val;
						val = num6;
						num6 = num7;
					}
					if (val == num6 && num3 - num4 >= 120.0 && num4 <= 260.0 && num6 > 2)
					{
						val++;
						num6--;
					}
				}
				else
				{
					val = 4;
					num6 = 2;
				}
			}
			else
			{
				num6 = num2 / 2;
				val = num2 - num6;
			}
			switch (string_0)
			{
			case "axis_h":
				int_2 = num6;
				int_3 = val;
				break;
			case "short_side":
				if (double_0 > double_1)
				{
					int_2 = num6;
					int_3 = val;
				}
				else
				{
					int_2 = val;
					int_3 = num6;
				}
				break;
			default:
				if (!(double_0 > double_1))
				{
					int_2 = num6;
					int_3 = val;
				}
				else
				{
					int_2 = val;
					int_3 = num6;
				}
				break;
			case "axis_b":
				int_2 = val;
				int_3 = num6;
				break;
			}
		}
		else
		{
			int_2 = 1;
			int_3 = Math.Max(2, int_1);
		}
	}

	private static void ag9CxyAMnYB(ColumnStructuralStirrupItem columnStructuralStirrupItem_0, int int_1, int int_2, bool bool_1, string string_0)
	{
		if (columnStructuralStirrupItem_0 == null)
		{
			return;
		}
		columnStructuralStirrupItem_0.tlEn6El0jJa();
		if (bool_1 || string.IsNullOrWhiteSpace(string_0) || string_0 == "none" || string_0 == "clear")
		{
			return;
		}
		if (!(columnStructuralStirrupItem_0.IsClosedStirrup = string_0.IndexOf("closed", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("kin", StringComparison.OrdinalIgnoreCase) >= 0))
		{
			for (int i = 1; i < int_1 - 1; i++)
			{
				columnStructuralStirrupItem_0.Lnin6gHJ26C(2 * i, 2 * i + 1);
			}
			for (int j = 1; j < int_2 - 1; j++)
			{
				int num = 2 * int_1 + 2 * (j - 1);
				columnStructuralStirrupItem_0.Lnin6gHJ26C(num, num + 1);
			}
		}
		else
		{
			if (int_1 < 4)
			{
				if (int_1 == 3)
				{
					columnStructuralStirrupItem_0.Lnin6gHJ26C(2, 3);
				}
			}
			else
			{
				int int_3 = 2 * (int_1 - 2) + 1;
				columnStructuralStirrupItem_0.Lnin6gHJ26C(2, int_3, 1);
			}
			if (int_2 >= 4)
			{
				int int_4 = 2 * int_1;
				int int_5 = 2 * int_1 + 2 * (int_2 - 3) + 1;
				columnStructuralStirrupItem_0.Lnin6gHJ26C(int_4, int_5, 1);
			}
			else if (int_2 == 3)
			{
				columnStructuralStirrupItem_0.Lnin6gHJ26C(2 * int_1, 2 * int_1 + 1);
			}
		}
		columnStructuralStirrupItem_0.vpgn647fGmY();
	}

	private static string tD5CxSLrTyi(object object_1, string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string value = Regex.Match(string_0, "\\d+").Value;
			if (string.IsNullOrEmpty(value))
			{
				return string_0.Trim();
			}
			if (object_1 != null)
			{
				string text = McpUiAutomationHelper.P3SCl2S5AqM(object_1, typeof(ColumnDetailingViewModel), "MatchRebarType", value) as string;
				if (!string.IsNullOrWhiteSpace(text))
				{
					return text;
				}
			}
			return "D" + value;
		}
		return "D20";
	}

	private static List<int> qT6CxWXMrTf(ColumnGroupModel columnGroupModel_0, List<int> list_0, List<string> list_1)
	{
		List<int> list = new List<int>();
		if (columnGroupModel_0?.Stories == null || columnGroupModel_0.Stories.Count == 0)
		{
			return list;
		}
		if (list_0.Count != 0 || list_1.Count != 0)
		{
			foreach (int item in list_0)
			{
				int num = ((item >= 0) ? item : (columnGroupModel_0.Stories.Count + item));
				if (num >= 0 && num < columnGroupModel_0.Stories.Count && !list.Contains(num))
				{
					list.Add(num);
				}
			}
			if (list_1.Count > 0)
			{
				for (int i = 0; i < columnGroupModel_0.Stories.Count; i++)
				{
					string zEQPpc0uE2h = columnGroupModel_0.Stories[i].LevelName ?? "";
					if (list_1.Any((string q) => DOvCx3aCTL0(zEQPpc0uE2h, q)) && !list.Contains(i))
					{
						list.Add(i);
					}
				}
			}
			return list;
		}
		for (int num2 = 0; num2 < columnGroupModel_0.Stories.Count; num2++)
		{
			list.Add(num2);
		}
		return list;
	}

	private static void nOJCx8VVyqM(ColumnGroupModel columnGroupModel_0, int int_1)
	{
		if (columnGroupModel_0?.Stories == null || int_1 < 0 || int_1 >= columnGroupModel_0.Stories.Count)
		{
			return;
		}
		ColumnStoryModel columnStoryModel = columnGroupModel_0.Stories[int_1];
		ColumnMainRebarItem e1PfANn6ROr4BGvUDCjF_ = ((int_1 >= columnGroupModel_0.MainRebarList.Count) ? null : columnGroupModel_0.MainRebarList[int_1]);
		ColumnStirrupItem bSw4IAn6fLWYJ4oxSRhW_ = ((int_1 >= columnGroupModel_0.StirrupList.Count) ? null : columnGroupModel_0.StirrupList[int_1]);
		ColumnStructuralStirrupItem odm2XPn6OA1aUorGCn1K_ = ((int_1 < columnGroupModel_0.StructuralStirrupList.Count) ? columnGroupModel_0.StructuralStirrupList[int_1] : null);
		for (int i = 0; i < columnGroupModel_0.Stories.Count; i++)
		{
			if (i == int_1)
			{
				continue;
			}
			ColumnStoryModel columnStoryModel2 = columnGroupModel_0.Stories[i];
			if (columnStoryModel2 == null)
			{
				continue;
			}
			int num;
			if (!(Math.Abs(columnStoryModel2.SectionB - columnStoryModel.SectionB) > 5.0))
			{
				num = ((Math.Abs(columnStoryModel2.SectionH - columnStoryModel.SectionH) <= 5.0) ? 1 : 0);
				if (num != 0)
				{
					goto IL_007a;
				}
			}
			else
			{
				num = 0;
			}
			if (Math.Abs(columnStoryModel2.SectionB - columnStoryModel.SectionH) > 5.0)
			{
				goto IL_007a;
			}
			int num2 = ((Math.Abs(columnStoryModel2.SectionH - columnStoryModel.SectionB) <= 5.0) ? 1 : 0);
			goto IL_007b;
			IL_007a:
			num2 = 0;
			goto IL_007b;
			IL_007b:
			bool flag = (byte)num2 != 0;
			if (num != 0 || flag)
			{
				YHvCx1tdjjk(e1PfANn6ROr4BGvUDCjF_, bSw4IAn6fLWYJ4oxSRhW_, odm2XPn6OA1aUorGCn1K_, columnGroupModel_0, i, flag);
			}
		}
	}

	private static List<ColumnGroupModel> Pr1Cx5rfQBk(ColumnDetailingViewModel columnDetailingViewModel_0, ColumnGroupModel columnGroupModel_0, int int_1)
	{
		List<ColumnGroupModel> list = new List<ColumnGroupModel>();
		if (columnDetailingViewModel_0?.ColumnModels == null || columnGroupModel_0?.Stories == null || int_1 < 0 || int_1 >= columnGroupModel_0.Stories.Count)
		{
			return list;
		}
		ColumnStoryModel columnStoryModel = columnGroupModel_0.Stories[int_1];
		ColumnMainRebarItem e1PfANn6ROr4BGvUDCjF_ = ((int_1 >= columnGroupModel_0.MainRebarList.Count) ? null : columnGroupModel_0.MainRebarList[int_1]);
		ColumnStirrupItem bSw4IAn6fLWYJ4oxSRhW_ = ((int_1 >= columnGroupModel_0.StirrupList.Count) ? null : columnGroupModel_0.StirrupList[int_1]);
		ColumnStructuralStirrupItem odm2XPn6OA1aUorGCn1K_ = ((int_1 >= columnGroupModel_0.StructuralStirrupList.Count) ? null : columnGroupModel_0.StructuralStirrupList[int_1]);
		foreach (ColumnGroupModel columnModel in columnDetailingViewModel_0.ColumnModels)
		{
			if (columnModel == null || columnModel == columnGroupModel_0 || columnModel.Stories == null)
			{
				continue;
			}
			bool flag = false;
			for (int i = 0; i < columnModel.Stories.Count; i++)
			{
				ColumnStoryModel columnStoryModel2 = columnModel.Stories[i];
				if (columnStoryModel2 == null)
				{
					continue;
				}
				int num;
				if (Math.Abs(columnStoryModel2.SectionB - columnStoryModel.SectionB) > 5.0)
				{
					num = 0;
				}
				else
				{
					num = ((Math.Abs(columnStoryModel2.SectionH - columnStoryModel.SectionH) <= 5.0) ? 1 : 0);
					if (num != 0)
					{
						goto IL_0149;
					}
				}
				if (Math.Abs(columnStoryModel2.SectionB - columnStoryModel.SectionH) > 5.0)
				{
					goto IL_0149;
				}
				int num2 = ((Math.Abs(columnStoryModel2.SectionH - columnStoryModel.SectionB) <= 5.0) ? 1 : 0);
				goto IL_014a;
				IL_014a:
				bool flag2 = (byte)num2 != 0;
				if (num != 0 || flag2)
				{
					YHvCx1tdjjk(e1PfANn6ROr4BGvUDCjF_, bSw4IAn6fLWYJ4oxSRhW_, odm2XPn6OA1aUorGCn1K_, columnModel, i, flag2);
					flag = true;
				}
				continue;
				IL_0149:
				num2 = 0;
				goto IL_014a;
			}
			if (flag)
			{
				columnModel.a7YnrijRegA();
				QJ7CxqeQ0jU((List<ColumnGroupModel>)(object)columnDetailingViewModel_0, columnModel);
				xMRCxgNWbg6(columnDetailingViewModel_0, columnModel);
				list.Add(columnModel);
			}
		}
		return list;
	}

	private static List<ColumnGroupModel> vkmCxu4JQAZ(ColumnDetailingViewModel columnDetailingViewModel_0, ColumnGroupModel columnGroupModel_0, int int_1)
	{
		List<ColumnGroupModel> list = new List<ColumnGroupModel>();
		if (columnDetailingViewModel_0?.ColumnModels == null || columnGroupModel_0?.Stories == null || int_1 < 0 || int_1 >= columnGroupModel_0.Stories.Count)
		{
			return list;
		}
		ColumnStoryModel columnStoryModel = columnGroupModel_0.Stories[int_1];
		ColumnMainRebarItem e1PfANn6ROr4BGvUDCjF_ = ((int_1 >= columnGroupModel_0.MainRebarList.Count) ? null : columnGroupModel_0.MainRebarList[int_1]);
		ColumnStirrupItem bSw4IAn6fLWYJ4oxSRhW_ = ((int_1 >= columnGroupModel_0.StirrupList.Count) ? null : columnGroupModel_0.StirrupList[int_1]);
		ColumnStructuralStirrupItem odm2XPn6OA1aUorGCn1K_ = ((int_1 >= columnGroupModel_0.StructuralStirrupList.Count) ? null : columnGroupModel_0.StructuralStirrupList[int_1]);
		foreach (ColumnGroupModel columnModel in columnDetailingViewModel_0.ColumnModels)
		{
			if (columnModel == null || columnModel == columnGroupModel_0 || columnModel.Stories == null)
			{
				continue;
			}
			bool flag = false;
			for (int i = 0; i < columnModel.Stories.Count; i++)
			{
				ColumnStoryModel columnStoryModel2 = columnModel.Stories[i];
				if (columnStoryModel2 != null && ((!string.IsNullOrWhiteSpace(columnStoryModel.LevelName) && DOvCx3aCTL0(columnStoryModel2.LevelName, columnStoryModel.LevelName)) || i == int_1))
				{
					bool bool_ = !(Math.Abs(columnStoryModel.SectionB - columnStoryModel.SectionH) <= 5.0) && ((!(columnStoryModel.SectionB <= columnStoryModel.SectionH) && !(columnStoryModel2.SectionB >= columnStoryModel2.SectionH)) || (!(columnStoryModel.SectionB >= columnStoryModel.SectionH) && columnStoryModel2.SectionB > columnStoryModel2.SectionH));
					YHvCx1tdjjk(e1PfANn6ROr4BGvUDCjF_, bSw4IAn6fLWYJ4oxSRhW_, odm2XPn6OA1aUorGCn1K_, columnModel, i, bool_);
					flag = true;
				}
			}
			if (flag)
			{
				columnModel.a7YnrijRegA();
				QJ7CxqeQ0jU((List<ColumnGroupModel>)(object)columnDetailingViewModel_0, columnModel);
				xMRCxgNWbg6(columnDetailingViewModel_0, columnModel);
				list.Add(columnModel);
			}
		}
		return list;
	}

	private static void YHvCx1tdjjk(ColumnMainRebarItem columnMainRebarItem_0, ColumnStirrupItem columnStirrupItem_0, ColumnStructuralStirrupItem columnStructuralStirrupItem_0, ColumnGroupModel columnGroupModel_0, int int_1, bool bool_1 = false)
	{
		ColumnStoryModel columnStoryModel = ((columnGroupModel_0?.Stories != null && int_1 >= 0 && int_1 < columnGroupModel_0.Stories.Count) ? columnGroupModel_0.Stories[int_1] : null);
		bool bool_2 = columnStoryModel != null && (columnStoryModel.IsRotatedRelative ? columnStoryModel.SectionH : columnStoryModel.SectionB) < 150.0;
		if (columnMainRebarItem_0 != null && int_1 < columnGroupModel_0.MainRebarList.Count)
		{
			ColumnMainRebarItem columnMainRebarItem2 = columnGroupModel_0.MainRebarList[int_1];
			columnMainRebarItem2.Diameter = columnMainRebarItem_0.Diameter;
			columnMainRebarItem2.SideBDiameter = ((!bool_1) ? columnMainRebarItem_0.SideBDiameter : columnMainRebarItem_0.SideHDiameter);
			columnMainRebarItem2.SideHDiameter = (bool_1 ? columnMainRebarItem_0.SideBDiameter : columnMainRebarItem_0.SideHDiameter);
			columnMainRebarItem2.QuantityB = (bool_1 ? columnMainRebarItem_0.QuantityH : columnMainRebarItem_0.QuantityB);
			columnMainRebarItem2.QuantityH = ((!bool_1) ? columnMainRebarItem_0.QuantityH : columnMainRebarItem_0.QuantityB);
			columnMainRebarItem2.Cover = columnMainRebarItem_0.Cover;
		}
		if (columnStirrupItem_0 != null && int_1 < columnGroupModel_0.StirrupList.Count)
		{
			ColumnStirrupItem columnStirrupItem2 = columnGroupModel_0.StirrupList[int_1];
			columnStirrupItem2.Diameter = columnStirrupItem_0.Diameter;
			columnStirrupItem2.SpacingSupport = columnStirrupItem_0.SpacingSupport;
			columnStirrupItem2.SpacingCenter = columnStirrupItem_0.SpacingCenter;
			columnStirrupItem2.DistributionType = columnStirrupItem_0.DistributionType;
		}
		if (columnStructuralStirrupItem_0 == null || int_1 >= columnGroupModel_0.StructuralStirrupList.Count)
		{
			return;
		}
		ColumnStructuralStirrupItem columnStructuralStirrupItem = columnGroupModel_0.StructuralStirrupList[int_1];
		columnStructuralStirrupItem.Diameter = columnStructuralStirrupItem_0.Diameter;
		columnStructuralStirrupItem.SpacingSupport = columnStructuralStirrupItem_0.SpacingSupport;
		columnStructuralStirrupItem.SpacingCenter = columnStructuralStirrupItem_0.SpacingCenter;
		columnStructuralStirrupItem.IsClosedStirrup = columnStructuralStirrupItem_0.IsClosedStirrup;
		if (bool_1)
		{
			if (columnStructuralStirrupItem_0.DefinedPairs == null || columnStructuralStirrupItem_0.DefinedPairs.Count <= 0 || int_1 >= columnGroupModel_0.MainRebarList.Count)
			{
				columnStructuralStirrupItem.tlEn6El0jJa();
				columnStructuralStirrupItem.vpgn647fGmY();
			}
			else
			{
				ColumnMainRebarItem columnMainRebarItem3 = columnGroupModel_0.MainRebarList[int_1];
				ag9CxyAMnYB(columnStructuralStirrupItem, columnMainRebarItem3.QuantityB, columnMainRebarItem3.QuantityH, bool_2, (!columnStructuralStirrupItem_0.IsClosedStirrup) ? "auto_c" : "auto_closed");
			}
		}
		else
		{
			columnStructuralStirrupItem.DefinedPairs = ((columnStructuralStirrupItem_0.DefinedPairs == null) ? new List<int[]>() : columnStructuralStirrupItem_0.DefinedPairs.Select((int[] arr) => (int[])arr.Clone()).ToList());
			columnStructuralStirrupItem.vpgn647fGmY();
		}
	}

	private static bool H5qCx7x2vPG(ColumnGroupModel columnGroupModel_0, ColumnGroupModel columnGroupModel_1)
	{
		if (columnGroupModel_0 == null || columnGroupModel_1 == null)
		{
			return false;
		}
		if (columnGroupModel_0 != columnGroupModel_1)
		{
			if (!string.IsNullOrWhiteSpace(columnGroupModel_0.MasterGroupKey) && !string.IsNullOrWhiteSpace(columnGroupModel_1.MasterGroupKey))
			{
				return string.Equals(columnGroupModel_0.MasterGroupKey, columnGroupModel_1.MasterGroupKey, StringComparison.OrdinalIgnoreCase);
			}
			if (string.IsNullOrWhiteSpace(columnGroupModel_0.HostMark) || string.IsNullOrWhiteSpace(columnGroupModel_1.HostMark))
			{
				return false;
			}
			return string.Equals(columnGroupModel_0.HostMark, columnGroupModel_1.HostMark, StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static List<Element> aNHCxOyXPjg(ColumnGroupModel columnGroupModel_0)
	{
		List<Element> list = new List<Element>();
		if (columnGroupModel_0 != null)
		{
			HashSet<long> hashSet = new HashSet<long>();
			if (columnGroupModel_0.RawStories != null)
			{
				foreach (ColumnStoryModel rawStory in columnGroupModel_0.RawStories)
				{
					Element element = rawStory?.ColumnElement;
					if (element != null && element.IsValidObject && hashSet.Add(element.Id.bqynAg4Pog4()))
					{
						list.Add(element);
					}
				}
			}
			if (columnGroupModel_0.Stories != null)
			{
				foreach (ColumnStoryModel story in columnGroupModel_0.Stories)
				{
					Element element2 = story?.ColumnElement;
					if (element2 != null && element2.IsValidObject && hashSet.Add(element2.Id.bqynAg4Pog4()))
					{
						list.Add(element2);
					}
				}
			}
			return list;
		}
		return list;
	}

	private static void QJ7CxqeQ0jU(List<ColumnGroupModel> list_0, ColumnGroupModel columnGroupModel_0)
	{
		if (((ColumnDetailingViewModel)(object)list_0)?.dxjHWZxXfRi == null || columnGroupModel_0 == null)
		{
			return;
		}
		foreach (ColumnGroupModel item in ((ColumnDetailingViewModel)(object)list_0).dxjHWZxXfRi)
		{
			if (item != null && item != columnGroupModel_0 && H5qCx7x2vPG(columnGroupModel_0, item))
			{
				McpUiAutomationHelper.P3SCl2S5AqM(list_0, typeof(ColumnDetailingViewModel), "SyncSettings", columnGroupModel_0, item);
			}
		}
	}

	private static void xMRCxgNWbg6(object object_1, object object_2)
	{
		if (object_1 == null || object_2 == null)
		{
			return;
		}
		try
		{
			McpUiAutomationHelper.P3SCl2S5AqM(object_1, typeof(ColumnDetailingViewModel), "SaveCurrentColumnConfig", object_2, null, null);
		}
		catch
		{
		}
	}

	private static void NgWCxawiFsY(ColumnDetailingViewModel columnDetailingViewModel_0)
	{
		if (columnDetailingViewModel_0 == null)
		{
			return;
		}
		try
		{
			McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "UpdateCanvas");
			int num = McpUiAutomationHelper.kGCClfegoaH(columnDetailingViewModel_0, "_selectedStoryIndex", 0);
			McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "DrawSection", num);
			McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "BuildColumnTree");
			McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "BuildConfiguredSummary");
			if (columnDetailingViewModel_0.SelectedCanvasTabIndex != 1)
			{
				if (columnDetailingViewModel_0.SelectedCanvasTabIndex == 2)
				{
					McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "RefreshColumnScheduleManagerRows", false);
				}
			}
			else
			{
				McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "UpdateShopDrawingCanvas", false);
			}
			McpUiAutomationHelper.J7iClrhDxfR();
		}
		catch
		{
		}
	}

	private static int NESCxKiE3ux(Document document_0, List<ColumnGroupModel> list_0, List<ColumnGroupModel> list_1, bool bool_1)
	{
		if (document_0 == null || list_0 == null || list_1 == null || list_1.Count == 0)
		{
			return 0;
		}
		List<ColumnGroupModel> list = CHVCx44MuX2(list_0, list_1, bool_1);
		if (list.Count != 0)
		{
			EventHandler<FailuresProcessingEventArgs> handler = (object? sender, FailuresProcessingEventArgs e) =>
			{
				try
				{
					e.GetFailuresAccessor()?.DeleteAllWarnings();
				}
				catch
				{
				}
			};
			try
			{
				document_0.Application.FailuresProcessing += handler;
				QTyCxENJt88(document_0, list_0, list_1, bool_1);
				McpUiAutomationHelper.P3SCl2S5AqM(list_0, typeof(ColumnDetailingViewModel), "Ensure3DRebarCreatedForColumns", list);
			}
			finally
			{
				try
				{
					document_0.Application.FailuresProcessing -= handler;
				}
				catch
				{
				}
			}
			List<Rebar> list2 = McpUiAutomationHelper.kGCClfegoaH<List<Rebar>>(list_0, "_newlyCreatedRebars");
			if (list2 != null)
			{
				return Enumerable.Count(list2, (Rebar r) => r?.IsValidObject ?? false);
			}
			return 0;
		}
		return 0;
	}

	private static int QTyCxENJt88(Document document_0, List<ColumnGroupModel> list_0, List<ColumnGroupModel> list_1, bool bool_1)
	{
		if (document_0 == null || list_0 == null || list_1 == null || list_1.Count == 0)
		{
			return 0;
		}
		List<ColumnGroupModel> list = CHVCx44MuX2(list_0, list_1, bool_1);
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		HashSet<ElementId> hashSet2 = new HashSet<ElementId>();
		foreach (ColumnGroupModel item in list)
		{
			foreach (Element item2 in aNHCxOyXPjg(item))
			{
				try
				{
					IList<Rebar> list2 = RebarHostData.GetRebarHostData(item2)?.GetRebarsInHost();
					if (list2 == null)
					{
						continue;
					}
					foreach (Rebar item3 in list2)
					{
						if (item3 != null && item3.IsValidObject)
						{
							hashSet.Add(item3.Id);
							if (item3.GroupId != null && item3.GroupId != ElementId.InvalidElementId)
							{
								hashSet2.Add(item3.GroupId);
							}
						}
					}
				}
				catch
				{
				}
			}
		}
		if (hashSet.Count != 0)
		{
			int result = 0;
			using (Transaction transaction = new Transaction(document_0, "HT AI: Xoa thep 3D cot cu"))
			{
				FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
				failureHandlingOptions.SetClearAfterRollback(bFlag: true);
				transaction.SetFailureHandlingOptions(failureHandlingOptions);
				transaction.Start();
				try
				{
					foreach (ElementId item4 in hashSet2)
					{
						try
						{
							if (!(document_0.GetElement(item4) is Autodesk.Revit.DB.Group { IsValidObject: not false } obj2))
							{
								continue;
							}
							ElementId typeId = obj2.GetTypeId();
							obj2.UngroupMembers();
							if (typeId != null && typeId != ElementId.InvalidElementId)
							{
								try
								{
									document_0.Delete(typeId);
								}
								catch
								{
								}
							}
						}
						catch
						{
						}
					}
					List<ElementId> list3 = hashSet.Where((ElementId id) => document_0.GetElement(id) != null).ToList();
					if (list3.Count > 0)
					{
						document_0.Delete(list3);
						result = list3.Count;
					}
					transaction.Commit();
				}
				catch
				{
					if (transaction.GetStatus() == TransactionStatus.Started)
					{
						transaction.RollBack();
					}
				}
			}
			return result;
		}
		return 0;
	}

	private static List<ColumnGroupModel> CHVCx44MuX2(List<ColumnGroupModel> list_0, List<ColumnGroupModel> list_1, bool bool_1)
	{
		List<ColumnGroupModel> list = ((list_1 == null) ? new List<ColumnGroupModel>() : list_1.Where((ColumnGroupModel columnGroupModel2) => columnGroupModel2 != null).ToList());
		if (bool_1 || ((ColumnDetailingViewModel)(object)list_0)?.dxjHWZxXfRi == null || ((ColumnDetailingViewModel)(object)list_0).dxjHWZxXfRi.Count == 0 || list.Count == 0)
		{
			return list;
		}
		List<ColumnGroupModel> list2 = new List<ColumnGroupModel>();
		foreach (ColumnGroupModel m in ((ColumnDetailingViewModel)(object)list_0).dxjHWZxXfRi)
		{
			if (m != null && list.Any((ColumnGroupModel master) => H5qCx7x2vPG(master, m)) && !list2.Contains(m))
			{
				list2.Add(m);
			}
		}
		foreach (ColumnGroupModel item in list)
		{
			if (!list2.Contains(item))
			{
				list2.Add(item);
			}
		}
		if (list2.Count > 0)
		{
			return list2;
		}
		return list;
	}

	private static void blNCxon7C2f(object object_1, string string_0)
	{
		if (object_1 == null || string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		IEnumerable enumerable = McpUiAutomationHelper.kGCClfegoaH<IEnumerable>(object_1, "RevitTitleBlockOptions");
		if (enumerable == null)
		{
			return;
		}
		foreach (object item in enumerable)
		{
			string text = McpUiAutomationHelper.kGCClfegoaH(item, "DisplayName", "");
			if (!string.IsNullOrEmpty(text) && text.IndexOf(string_0.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
			{
				McpUiAutomationHelper.eZpClSf3RCv(object_1, "SelectedRevitTitleBlock", item);
				break;
			}
		}
	}

	private static string aTLCxkTdkhn(object object_1, object object_2, List<ColumnGroupModel> list_0, out bool bool_1, out string string_0)
	{
		bool_1 = false;
		string_0 = null;
		string text = McpUiAutomationHelper.P3SCl2S5AqM(null, typeof(ColumnDetailingViewModel), "ResolveColumnCadTemplatePath") as string;
		if (string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			string_0 = "Khong tim thay file template Iso_HT.dwg trong thu muc Template cua bo cai.";
			return null;
		}
		string text2 = (McpUiAutomationHelper.P3SCl2S5AqM(null, typeof(ColumnDetailingViewModel), "GetWritableTemplateOutputDir") as string) ?? Path.Combine(Path.GetTempPath(), "HtAi_Exports");
		object obj = ((!McpUiAutomationHelper.kGCClfegoaH(object_2, "IsUseRevitTitleBlock", gparam_0: true)) ? null : McpUiAutomationHelper.kGCClfegoaH<object>(object_2, "SelectedRevitTitleBlock"));
		string text3 = null;
		if (obj != null && object_1 != null)
		{
			text3 = McpUiAutomationHelper.P3SCl2S5AqM(object_2, typeof(ColumnDetailingViewModel), "ExportRevitTitleBlockToDwg", object_1, obj, text2, list_0) as string;
		}
		try
		{
			McpUiAutomationHelper.P3SCl2S5AqM(object_2, typeof(ColumnDetailingViewModel), "RunExportColumnCadCore", list_0, text, text2, text3, obj, true);
		}
		catch (Exception ex)
		{
			string_0 = "Loi xuat ban ve AutoCAD cot: " + ((ex.InnerException == null) ? ex.Message : ex.InnerException.Message);
			return null;
		}
		string text4 = Path.Combine(text2, "ht_column_detail_export.lsp");
		bool_1 = File.Exists(text4);
		return text4;
	}

	private static List<string> yxSCxA3tS4Q(UIDocument uidocument_0, Document document_0, ColumnDetailingViewModel columnDetailingViewModel_0, List<ColumnGroupModel> list_0, bool bool_1, out int int_1, out string string_0)
	{
		int_1 = 0;
		string_0 = null;
		List<string> list = new List<string>();
		List<string> list_1 = new List<string>();
		object obj = McpUiAutomationHelper.kGCClfegoaH<object>(columnDetailingViewModel_0, "SelectedRevitTitleBlock");
		if (obj == null)
		{
			McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "LoadRevitTitleBlockOptions");
			obj = McpUiAutomationHelper.kGCClfegoaH<object>(columnDetailingViewModel_0, "SelectedRevitTitleBlock");
		}
		McpUiAutomationHelper.eZpClSf3RCv(columnDetailingViewModel_0, "IsUseRevitTitleBlock", true);
		ElementId elementId = ((obj == null) ? ElementId.InvalidElementId : McpUiAutomationHelper.kGCClfegoaH(obj, "TitleBlockSymbolId", ElementId.InvalidElementId));
		if (obj == null || elementId == null || elementId == ElementId.InvalidElementId)
		{
			FamilySymbol familySymbol = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().OfClass(typeof(FamilySymbol))
				.Cast<FamilySymbol>()
				.FirstOrDefault();
			if (familySymbol == null)
			{
				string_0 = "Du an Revit chua co Family Khung ten (TitleBlock) nao de dan Sheet Drafting View.";
				return list;
			}
			elementId = familySymbol.Id;
			if (obj != null)
			{
				McpUiAutomationHelper.eZpClSf3RCv(obj, "TitleBlockSymbolId", elementId);
			}
		}
		ViewSheet viewSheet_ = null;
		using (TransactionGroup transactionGroup = new TransactionGroup(document_0, "HT AI: Xuat ban ve cot sang Drafting View & Sheet"))
		{
			transactionGroup.Start();
			try
			{
				double num = Math.Max(10.0, columnDetailingViewModel_0.SelectedCadSheetScale);
				RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(document_0, num);
				revitDraftingRenderer.T4ysjDrZVID();
				Queue<ViewSheet> queue = new Queue<ViewSheet>(columnDetailingViewModel_0.P3KHfCGQeq9());
				int num2 = McpUiAutomationHelper.kGCClfegoaH(columnDetailingViewModel_0, "ShopMcdScale", 25);
				int num3 = McpUiAutomationHelper.kGCClfegoaH(columnDetailingViewModel_0, "ShopMcnScale", 20);
				List<KeyValuePair<object, int>> list2 = new List<KeyValuePair<object, int>>();
				double num4 = 0.0;
				double num5 = 0.0;
				List<ColumnGroupModel> N4wPpg4MYkp = new List<ColumnGroupModel>(list_0);
				if (columnDetailingViewModel_0.SelectedShopLayoutStyle == ColumnDetailingViewModel.ShopColumnLayoutStyle.MultiColumnMatrix)
				{
					List<object> list3 = new List<object>();
					foreach (ColumnGroupModel item in N4wPpg4MYkp)
					{
						object obj2 = McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "BuildShopColumnModel", item);
						if (obj2 == null)
						{
							continue;
						}
						list3.Add(obj2);
						object[] args = new object[2] { obj2, null };
						IEnumerable enumerable = McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "ComputeColumnRebarSchedule", args) as IEnumerable;
						int num6 = 0;
						if (enumerable != null)
						{
							foreach (object item2 in enumerable)
							{
								if (item2 != null)
								{
									num6++;
									num4 += McpUiAutomationHelper.kGCClfegoaH(item2, "TotalLengthM", 0.0);
									num5 += McpUiAutomationHelper.kGCClfegoaH(item2, "TotalWeightKg", 0.0);
								}
							}
						}
						if (num6 > 0)
						{
							list2.Add(new KeyValuePair<object, int>(obj2, num6));
						}
					}
					object obj3 = qV8Cxpu0xvl(list3);
					if (obj3 != null)
					{
						object[] args2 = new object[5]
						{
							obj3,
							num,
							(double)num3,
							obj,
							null
						};
						if (McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "GenerateMultiColumnMatrixPageScenes", args2) is IEnumerable source)
						{
							List<object> list4 = source.Cast<object>().ToList();
							for (int i = 0; i < list4.Count; i++)
							{
								string text = ((list4.Count <= 1) ? "HT_TK COT MA TRAN" : $"HT_TK COT MA TRAN - TO {i + 1}");
								if (!(McpUiAutomationHelper.P3SCl2S5AqM(null, typeof(ColumnDetailingViewModel), "ToDraftScene", list4[i]) is DrawingScene tmcTvYsmzVDt6gxiuBxi_))
								{
									continue;
								}
								ViewSheet viewSheet_2 = ((queue.Count <= 0) ? null : queue.Dequeue());
								int xwsPpEmXjEY = i + 1;
								int jamPpK2dye0 = list4.Count;
								DraftingSheetResult draftingSheetResult2 = revitDraftingRenderer.vJ4sjvsTXyd(tmcTvYsmzVDt6gxiuBxi_, text, elementId, viewSheet_2, (ViewSheet sheet) =>
								{
									McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "AssignUniqueColumnSheetNumberAndName", sheet, N4wPpg4MYkp);
									if (jamPpK2dye0 > 1)
									{
										try
										{
											sheet.Name = $"{sheet.Name} - TỜ {xwsPpEmXjEY}/{jamPpK2dye0}";
										}
										catch
										{
										}
									}
								});
								int_1 += draftingSheetResult2.ElementCount;
								if (draftingSheetResult2.Sheet != null)
								{
									viewSheet_ = draftingSheetResult2.Sheet;
									list.Add($"{text} → Sheet {draftingSheetResult2.Sheet.SheetNumber} ({draftingSheetResult2.Sheet.Name})");
								}
							}
						}
					}
					N4wPpg4MYkp.Clear();
				}
				foreach (ColumnGroupModel VFmPpoFY51w in N4wPpg4MYkp)
				{
					object obj4 = McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "BuildShopColumnModel", VFmPpoFY51w);
					if (obj4 == null)
					{
						continue;
					}
					object[] array = new object[2] { obj4, null };
					IEnumerable enumerable2 = McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "ComputeColumnRebarSchedule", array) as IEnumerable;
					object obj5 = array[1];
					int num7 = 0;
					if (enumerable2 != null)
					{
						foreach (object item3 in enumerable2)
						{
							if (item3 != null)
							{
								num7++;
								num4 += McpUiAutomationHelper.kGCClfegoaH(item3, "TotalLengthM", 0.0);
								num5 += McpUiAutomationHelper.kGCClfegoaH(item3, "TotalWeightKg", 0.0);
							}
						}
					}
					if (num7 > 0)
					{
						list2.Add(new KeyValuePair<object, int>(obj4, num7));
					}
					object[] args3 = new object[7]
					{
						obj4,
						num,
						(double)num2,
						(double)num3,
						obj,
						obj5,
						null
					};
					if (!(McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "GenerateColumnShopPageScenes", args3) is IEnumerable source2))
					{
						continue;
					}
					List<object> list5 = source2.Cast<object>().ToList();
					string text2 = ((!string.IsNullOrWhiteSpace(VFmPpoFY51w.HostMark)) ? VFmPpoFY51w.HostMark.Trim() : "C");
					for (int num8 = 0; num8 < list5.Count; num8++)
					{
						string text3 = ((list5.Count <= 1) ? ("HT_TK COT " + text2) : $"HT_TK COT {text2} - TO {num8 + 1}");
						if (!(McpUiAutomationHelper.P3SCl2S5AqM(null, typeof(ColumnDetailingViewModel), "ToDraftScene", list5[num8]) is DrawingScene drawingScene_2))
						{
							continue;
						}
						ViewSheet viewSheet_3 = ((queue.Count <= 0) ? null : queue.Dequeue());
						int IJsPpY9Fv5u = num8 + 1;
						int jSBPpFNGL09 = list5.Count;
						DraftingSheetResult draftingSheetResult3 = revitDraftingRenderer.vJ4sjvsTXyd(drawingScene_2, text3, elementId, viewSheet_3, (ViewSheet sheet) =>
						{
							McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "AssignUniqueColumnSheetNumberAndName", sheet, new List<ColumnGroupModel> { VFmPpoFY51w });
							if (jSBPpFNGL09 > 1)
							{
								try
								{
									sheet.Name = $"{sheet.Name} - TỜ {IJsPpY9Fv5u}/{jSBPpFNGL09}";
								}
								catch
								{
								}
							}
						});
						int_1 += draftingSheetResult3.ElementCount;
						if (draftingSheetResult3.Sheet != null)
						{
							viewSheet_ = draftingSheetResult3.Sheet;
							list.Add($"{text3} → Sheet {draftingSheetResult3.Sheet.SheetNumber} ({draftingSheetResult3.Sheet.Name})");
						}
					}
				}
				if (bool_1 && obj != null && list2.Count > 0)
				{
					S9OCxFs3Z6n(columnDetailingViewModel_0, revitDraftingRenderer, obj, num, list2, num4, num5, list, list_1, ref int_1, ref viewSheet_, queue);
				}
				transactionGroup.Assimilate();
			}
			catch (Exception ex)
			{
				if (transactionGroup.GetStatus() == TransactionStatus.Started)
				{
					transactionGroup.RollBack();
				}
				string_0 = "Loi xuat Drafting View cot: " + ex.Message;
				return list;
			}
		}
		if (viewSheet_ != null && uidocument_0 != null)
		{
			try
			{
				uidocument_0.ActiveView = viewSheet_;
			}
			catch
			{
			}
		}
		return list;
	}

	private static void S9OCxFs3Z6n(object object_1, object object_2, object object_3, double double_0, List<KeyValuePair<object, int>> list_0, double double_1, double double_2, List<string> list_1, List<string> list_2, ref int int_1, ref ViewSheet viewSheet_0, Queue<ViewSheet> queue_0)
	{
		if (object_1 == null || object_2 == null || object_3 == null || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		try
		{
			Type type = list_0[0].Key?.GetType();
			if (type == null)
			{
				return;
			}
			Type type2 = typeof(Tuple<, >).MakeGenericType(type, typeof(int));
			if (!(Activator.CreateInstance(typeof(List<>).MakeGenericType(type2)) is IList list))
			{
				return;
			}
			ConstructorInfo constructor = type2.GetConstructor(new Type[2]
			{
				type,
				typeof(int)
			});
			if (constructor == null)
			{
				return;
			}
			foreach (KeyValuePair<object, int> item in list_0)
			{
				if (item.Key != null && type.IsAssignableFrom(item.Key.GetType()))
				{
					list.Add(constructor.Invoke(new object[2] { item.Key, item.Value }));
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			MethodInfo method = typeof(ColumnDetailingViewModel).GetMethod("ExportColumnScheduleDraftingSheets", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (!(method == null))
			{
				object[] array = new object[11]
				{
					object_2, object_3, double_0, list, double_1, double_2, list_1, list_2, int_1, viewSheet_0,
					queue_0
				};
				method.Invoke(object_1, array);
				if (array[8] is int num)
				{
					int_1 = num;
				}
				if (array[9] is ViewSheet viewSheet)
				{
					viewSheet_0 = viewSheet;
				}
			}
		}
		catch
		{
		}
	}

	private static List<string> wbkCxYDwxhM(UIDocument uidocument_0, Document document_0, ColumnDetailingViewModel columnDetailingViewModel_0, List<ColumnGroupModel> list_0, out int int_1, out int int_2, out string string_0)
	{
		int_1 = 0;
		int_2 = 0;
		string_0 = null;
		List<string> list = new List<string>();
		ColumnGroupModel selectedColumnModel = columnDetailingViewModel_0.SelectedColumnModel;
		List<ViewSection> list2 = new List<ViewSection>();
		List<ViewSection> list3 = new List<ViewSection>();
		List<Tuple<string, ViewSection, List<ViewSection>>> list4 = new List<Tuple<string, ViewSection, List<ViewSection>>>();
		try
		{
			if (McpUiAutomationHelper.kGCClfegoaH(columnDetailingViewModel_0, "IsAutoCreateRebarBeforeRevitDrawing", gparam_0: true))
			{
				NESCxKiE3ux(document_0, (List<ColumnGroupModel>)(object)columnDetailingViewModel_0, list_0, columnDetailingViewModel_0.DrawRepresentativeOnly);
			}
			ColumnDetailingViewModel.edThKUZNTc79VmphdCSE selectedRevitSectionType = columnDetailingViewModel_0.SelectedRevitSectionType;
			object obj;
			if (selectedRevitSectionType != null)
			{
				Element element = selectedRevitSectionType.Element;
				if (element != null)
				{
					obj = element.Id;
					if (obj != null)
					{
						goto IL_0057;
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
			ColumnDetailingViewModel.edThKUZNTc79VmphdCSE? edThKUZNTc79VmphdCSE = columnDetailingViewModel_0.RevitSectionTypeOptions.FirstOrDefault();
			if (edThKUZNTc79VmphdCSE != null)
			{
				Element element2 = edThKUZNTc79VmphdCSE.Element;
				if (element2 != null)
				{
					obj = element2.Id;
					if (obj != null)
					{
						goto IL_0057;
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
			ColumnDetailingViewModel.bwcgFiZjYwQ7ioH0X5cR? bwcgFiZjYwQ7ioH0X5cR = columnDetailingViewModel_0.SectionTypeOptions.FirstOrDefault();
			if (bwcgFiZjYwQ7ioH0X5cR != null)
			{
				Element element3 = bwcgFiZjYwQ7ioH0X5cR.Element;
				if (element3 != null)
				{
					obj = element3.Id;
					if (obj != null)
					{
						goto IL_0057;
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
			obj = ElementId.InvalidElementId;
			goto IL_0057;
			IL_01aa:
			object obj2;
			ElementId elementId = (ElementId)obj2;
			ColumnDetailingViewModel.edThKUZNTc79VmphdCSE selectedRevitMcnTemplate = columnDetailingViewModel_0.SelectedRevitMcnTemplate;
			object obj3;
			if (selectedRevitMcnTemplate != null)
			{
				Element element4 = selectedRevitMcnTemplate.Element;
				if (element4 != null)
				{
					obj3 = element4.Id;
					if (obj3 != null)
					{
						goto IL_01ce;
					}
				}
				else
				{
					obj3 = null;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = ElementId.InvalidElementId;
			goto IL_01ce;
			IL_01ce:
			ElementId elementId2 = (ElementId)obj3;
			int num = McpUiAutomationHelper.kGCClfegoaH(columnDetailingViewModel_0, "ShopMcdScale", 25);
			int num2 = McpUiAutomationHelper.kGCClfegoaH(columnDetailingViewModel_0, "ShopMcnScale", 20);
			if (num <= 0)
			{
				num = 25;
			}
			if (num2 <= 0)
			{
				num2 = 20;
			}
			ElementId elementId3;
			ElementId elementId4;
			foreach (ColumnGroupModel item in list_0)
			{
				McpUiAutomationHelper.eZpClSf3RCv(columnDetailingViewModel_0, "_model", item);
				using Transaction transaction = new Transaction(document_0, "HT AI: Tao View MCD/MCN cot " + item.HostMark);
				transaction.Start();
				try
				{
					string text = item.HostMark ?? "C";
					string text2 = (McpUiAutomationHelper.P3SCl2S5AqM(null, typeof(ColumnDetailingViewModel), "FormatColumnViewName", columnDetailingViewModel_0.VerticalNamingRule, text, null, 0) as string) ?? ("CHI TIẾT CỘT " + text);
					McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "DeleteOldColumnSectionViewsByBaseName", text2);
					ViewSection viewSection = McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "CreateColumnMcdView", item, elementId3, elementId) as ViewSection;
					if (viewSection != null)
					{
						try
						{
							viewSection.Scale = num;
						}
						catch
						{
						}
						McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "SetUniqueViewName", viewSection, text2);
						list2.Add(viewSection);
					}
					List<ViewSection> list5 = new List<ViewSection>();
					int value = 1;
					foreach (ColumnStoryModel story in item.Stories)
					{
						string text3 = (McpUiAutomationHelper.P3SCl2S5AqM(null, typeof(ColumnDetailingViewModel), "FormatColumnViewName", columnDetailingViewModel_0.HorizontalNamingRule, text, story.LevelName, value++) as string) ?? $"{text}_MCN{value}";
						McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "DeleteOldColumnSectionViewsByBaseName", text3);
						if (McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "CreateColumnMcnView", item, story, elementId4, elementId2) is ViewSection viewSection2)
						{
							try
							{
								viewSection2.Scale = num2;
							}
							catch
							{
							}
							McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "SetUniqueViewName", viewSection2, text3);
							list5.Add(viewSection2);
							list3.Add(viewSection2);
						}
					}
					transaction.Commit();
					if (viewSection != null)
					{
						list4.Add(Tuple.Create(text, viewSection, list5));
					}
				}
				catch
				{
					if (transaction.GetStatus() == TransactionStatus.Started)
					{
						transaction.RollBack();
					}
				}
			}
			int_1 = list2.Count;
			int_2 = list3.Count;
			if (int_1 + int_2 == 0)
			{
				string_0 = "Khong tao duoc View mat cat doc/ngang nao cho cot da chon.";
				return list;
			}
			McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "RunAutoDimMcdOnViews", list2);
			McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "RunAutoDimMcnOnViews", list3);
			object[] array = new object[2] { list_0, false };
			List<ViewSheet> list6 = McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "ResolveOrCreateTargetSheets", array) as List<ViewSheet>;
			object obj7 = array[1];
			int num3;
			bool flag = default;
			if (!(obj7 is bool))
			{
				num3 = 0;
			}
			else
			{
				flag = (bool)obj7;
				num3 = 1;
			}
			bool flag2 = (byte)((uint)num3 & (flag ? 1u : 0u)) != 0;
			if (list6 != null && list6.Count > 0 && list4.Count > 0 && McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "ArrangeCreatedColumnViewsOnSheet", list4, list6, flag2) is List<ViewSheet> { Count: >0 } list7)
			{
				foreach (ViewSheet item2 in list7)
				{
					list.Add("Sheet " + item2.SheetNumber + " - " + item2.Name);
				}
				if (uidocument_0 != null)
				{
					try
					{
						uidocument_0.ActiveView = list7[0];
					}
					catch
					{
					}
				}
			}
			goto end_IL_002c;
			IL_007b:
			object obj9;
			elementId4 = (ElementId)obj9;
			if (elementId3 == ElementId.InvalidElementId || elementId4 == ElementId.InvalidElementId)
			{
				string_0 = "Khong tim thay ViewFamilyType Section/Detail hop le trong du an Revit.";
				return list;
			}
			ColumnDetailingViewModel.edThKUZNTc79VmphdCSE selectedRevitMcdTemplate = columnDetailingViewModel_0.SelectedRevitMcdTemplate;
			if (selectedRevitMcdTemplate != null)
			{
				Element element5 = selectedRevitMcdTemplate.Element;
				if (element5 != null)
				{
					obj2 = element5.Id;
					if (obj2 != null)
					{
						goto IL_01aa;
					}
				}
				else
				{
					obj2 = null;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = ElementId.InvalidElementId;
			goto IL_01aa;
			IL_0057:
			elementId3 = (ElementId)obj;
			ColumnDetailingViewModel.edThKUZNTc79VmphdCSE selectedRevitDetailType = columnDetailingViewModel_0.SelectedRevitDetailType;
			if (selectedRevitDetailType != null)
			{
				Element element6 = selectedRevitDetailType.Element;
				if (element6 != null)
				{
					obj9 = element6.Id;
					if (obj9 != null)
					{
						goto IL_007b;
					}
				}
				else
				{
					obj9 = null;
				}
			}
			else
			{
				obj9 = null;
			}
			ColumnDetailingViewModel.edThKUZNTc79VmphdCSE? edThKUZNTc79VmphdCSE2 = columnDetailingViewModel_0.RevitDetailTypeOptions.FirstOrDefault();
			if (edThKUZNTc79VmphdCSE2 != null)
			{
				Element element7 = edThKUZNTc79VmphdCSE2.Element;
				if (element7 != null)
				{
					obj9 = element7.Id;
					if (obj9 != null)
					{
						goto IL_007b;
					}
				}
				else
				{
					obj9 = null;
				}
			}
			else
			{
				obj9 = null;
			}
			ColumnDetailingViewModel.bwcgFiZjYwQ7ioH0X5cR? bwcgFiZjYwQ7ioH0X5cR2 = columnDetailingViewModel_0.SectionTypeOptions.FirstOrDefault();
			if (bwcgFiZjYwQ7ioH0X5cR2 != null)
			{
				Element element8 = bwcgFiZjYwQ7ioH0X5cR2.Element;
				if (element8 != null)
				{
					obj9 = element8.Id;
					if (obj9 != null)
					{
						goto IL_007b;
					}
				}
				else
				{
					obj9 = null;
				}
			}
			else
			{
				obj9 = null;
			}
			obj9 = ElementId.InvalidElementId;
			goto IL_007b;
			end_IL_002c:;
		}
		catch (Exception ex)
		{
			string_0 = "Loi tao va dan ban ve Revit 3D cho cot: " + ex.Message;
		}
		finally
		{
			McpUiAutomationHelper.eZpClSf3RCv(columnDetailingViewModel_0, "_model", selectedColumnModel);
		}
		return list;
	}

	private static string UuXCxdGenyL(ColumnDetailingViewModel columnDetailingViewModel_0, List<ColumnGroupModel> list_0, string string_0, out int int_1, out double double_0, out string string_1)
	{
		int_1 = 0;
		double_0 = 0.0;
		string_1 = null;
		try
		{
			McpUiAutomationHelper.rORCl6dDccV(() =>
			{
				McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "RefreshColumnScheduleManagerRows", false);
			});
			SimpleXlsxWriter.Sheet sheet = new SimpleXlsxWriter.Sheet
			{
				Name = "ThongKeThepCot"
			};
			sheet.Headers.AddRange(new string[16]
			{
				"Tên cấu kiện", "Tầng", "Số hiệu", "Mã hình", "Đường kính (mm)", "Chiều dài 1 thanh (mm)", "Số cấu kiện", "Số thanh / 1 CK", "Tổng số thanh", "L1 (mm)",
				"L2 (mm)", "L3 (mm)", "L4 (mm)", "L5 (mm)", "Tổng chiều dài (m)", "Khối lượng (kg)"
			});
			SortedDictionary<int, Tuple<double, double>> sortedDictionary = new SortedDictionary<int, Tuple<double, double>>();
			foreach (ColumnGroupModel item in list_0)
			{
				if (item == null)
				{
					continue;
				}
				object obj = McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "BuildShopColumnModel", item);
				if (obj == null)
				{
					continue;
				}
				object[] args = new object[2] { obj, null };
				if (!(McpUiAutomationHelper.P3SCl2S5AqM(columnDetailingViewModel_0, typeof(ColumnDetailingViewModel), "ComputeColumnRebarSchedule", args) is IEnumerable enumerable))
				{
					continue;
				}
				foreach (object item2 in enumerable)
				{
					if (item2 == null || (McpUiAutomationHelper.kGCClfegoaH(item2, "IsStorySubtotalRow", gparam_0: false) | McpUiAutomationHelper.kGCClfegoaH(item2, "IsGroupHeaderRow", gparam_0: false)))
					{
						continue;
					}
					string text = McpUiAutomationHelper.kGCClfegoaH(item2, "CompName", item.HostMark ?? "C1");
					string text2 = McpUiAutomationHelper.kGCClfegoaH(item2, "BarMark", "");
					string text3 = McpUiAutomationHelper.kGCClfegoaH(item2, "ShapeCode", "01");
					int num = McpUiAutomationHelper.kGCClfegoaH(item2, "DiaMm", 0);
					double value = McpUiAutomationHelper.kGCClfegoaH(item2, "LengthMm", 0.0);
					int num2 = Math.Max(1, McpUiAutomationHelper.kGCClfegoaH(item2, "NumComps", 1));
					int num3 = Math.Max(1, McpUiAutomationHelper.kGCClfegoaH(item2, "CountPerComp", 1));
					int num4 = num2 * num3;
					double value2 = McpUiAutomationHelper.kGCClfegoaH(item2, "L1Mm", 0.0);
					double value3 = McpUiAutomationHelper.kGCClfegoaH(item2, "L2Mm", 0.0);
					double value4 = McpUiAutomationHelper.kGCClfegoaH(item2, "L3Mm", 0.0);
					double value5 = McpUiAutomationHelper.kGCClfegoaH(item2, "L4Mm", 0.0);
					double value6 = McpUiAutomationHelper.kGCClfegoaH(item2, "L5Mm", 0.0);
					double num5 = McpUiAutomationHelper.kGCClfegoaH(item2, "TotalLengthM", 0.0);
					double num6 = McpUiAutomationHelper.kGCClfegoaH(item2, "TotalWeightKg", 0.0);
					sheet.Rows.Add(new object[16]
					{
						item.HostMark ?? "C1",
						text,
						text2,
						text3,
						num,
						Math.Round(value, 0),
						num2,
						num3,
						num4,
						Math.Round(value2, 0),
						Math.Round(value3, 0),
						Math.Round(value4, 0),
						Math.Round(value5, 0),
						Math.Round(value6, 0),
						Math.Round(num5, 2),
						Math.Round(num6, 2)
					});
					int_1++;
					double_0 += num6;
					if (num > 0)
					{
						if (!sortedDictionary.TryGetValue(num, out var value7))
						{
							sortedDictionary[num] = Tuple.Create(num5, num6);
						}
						else
						{
							sortedDictionary[num] = Tuple.Create(value7.Item1 + num5, value7.Item2 + num6);
						}
					}
				}
			}
			sheet.Rows.Add(new object[16]
			{
				"TỔNG CỘNG KHỐI LƯỢNG THÉP CỘT",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				Math.Round(sortedDictionary.Values.Sum((Tuple<double, double> x) => x.Item1), 2),
				Math.Round(double_0, 2)
			});
			SimpleXlsxWriter.Sheet sheet2 = new SimpleXlsxWriter.Sheet
			{
				Name = "TongHopDuongKinh"
			};
			sheet2.Headers.AddRange(new string[4] { "Đường kính", "Loại thép", "Tổng chiều dài (m)", "Tổng khối lượng (kg)" });
			foreach (KeyValuePair<int, Tuple<double, double>> item3 in sortedDictionary)
			{
				sheet2.Rows.Add(new object[4]
				{
					$"Φ{item3.Key}",
					(item3.Key >= 10) ? "CB400-V" : "CB240-T",
					Math.Round(item3.Value.Item1, 2),
					Math.Round(item3.Value.Item2, 2)
				});
			}
			sheet2.Rows.Add(new object[4]
			{
				"TỔNG CỘNG",
				"",
				Math.Round(sortedDictionary.Values.Sum((Tuple<double, double> x) => x.Item1), 2),
				Math.Round(double_0, 2)
			});
			string text5;
			if (string.IsNullOrWhiteSpace(string_0))
			{
				string text4 = Path.Combine(Path.GetTempPath(), "HtAi_Exports");
				Directory.CreateDirectory(text4);
				text5 = Path.Combine(text4, $"ThongKeThepCot_V1_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
			}
			else
			{
				text5 = string_0.Trim();
				if (!text5.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
				{
					text5 += ".xlsx";
				}
				string directoryName = Path.GetDirectoryName(text5);
				if (!string.IsNullOrWhiteSpace(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
			}
			SimpleXlsxWriter.Jg6N7YCPCjG(text5, new SimpleXlsxWriter.Sheet[2] { sheet, sheet2 });
			return text5;
		}
		catch (Exception ex)
		{
			string_1 = "Loi xuat Excel thong ke thep cot: " + ex.Message;
			return null;
		}
	}

	private static object qV8Cxpu0xvl(List<object> list_0)
	{
		if (list_0 == null || list_0.Count == 0 || list_0[0] == null)
		{
			return null;
		}
		Type type = list_0[0].GetType();
		if (Activator.CreateInstance(typeof(List<>).MakeGenericType(type)) is IList list)
		{
			{
				foreach (object item in list_0)
				{
					if (item != null && type.IsAssignableFrom(item.GetType()))
					{
						list.Add(item);
					}
				}
				return list;
			}
		}
		return null;
	}

	private static string yyVCxt9tVsP(ColumnStoryModel columnStoryModel_0, ColumnMainRebarItem columnMainRebarItem_0)
	{
		List<KeyValuePair<string, int>> gj1PpzVtOnD;
		if (columnMainRebarItem_0 != null)
		{
			string effectiveCornerDia = columnMainRebarItem_0.EffectiveCornerDia;
			string effectiveSideBDia = columnMainRebarItem_0.EffectiveSideBDia;
			string effectiveSideHDia = columnMainRebarItem_0.EffectiveSideHDia;
			if ((columnStoryModel_0 != null) ? ((columnStoryModel_0.IsRotatedRelative ? columnStoryModel_0.SectionH : columnStoryModel_0.SectionB) < 150.0) : (columnMainRebarItem_0.QuantityB == 1))
			{
				int num = Math.Max(2, columnMainRebarItem_0.QuantityH);
				int value = 2;
				int num2 = Math.Max(0, num - 2);
				if (num2 > 0 && !string.Equals(effectiveCornerDia, effectiveSideHDia, StringComparison.OrdinalIgnoreCase))
				{
					return $"{value}{effectiveCornerDia}+{num2}{effectiveSideHDia}";
				}
				return $"{num}{effectiveCornerDia}";
			}
			gj1PpzVtOnD = new List<KeyValuePair<string, int>>();
			HGuCmlZf3wp(effectiveCornerDia, 4);
			HGuCmlZf3wp(effectiveSideBDia, Math.Max(0, (columnMainRebarItem_0.QuantityB - 2) * 2));
			HGuCmlZf3wp(effectiveSideHDia, Math.Max(0, (columnMainRebarItem_0.QuantityH - 2) * 2));
			return string.Join("+", gj1PpzVtOnD.Select((KeyValuePair<string, int> g) => $"{g.Value}{g.Key}"));
		}
		return "?";
		void HGuCmlZf3wp(string string_0, int int_1)
		{
			if (int_1 > 0)
			{
				int num3 = 0;
				while (true)
				{
					if (num3 >= gj1PpzVtOnD.Count)
					{
						gj1PpzVtOnD.Add(new KeyValuePair<string, int>(string_0, int_1));
						return;
					}
					if (string.Equals(gj1PpzVtOnD[num3].Key, string_0, StringComparison.OrdinalIgnoreCase))
					{
						break;
					}
					num3++;
				}
				gj1PpzVtOnD[num3] = new KeyValuePair<string, int>(gj1PpzVtOnD[num3].Key, gj1PpzVtOnD[num3].Value + int_1);
			}
		}
	}

	private static string KYSCxzylOZX(ColumnStirrupItem columnStirrupItem_0)
	{
		if (columnStirrupItem_0 == null)
		{
			return "D8a100/200";
		}
		if (columnStirrupItem_0.DistributionType != StirrupDistributionType.Uniform && !(Math.Abs(columnStirrupItem_0.SpacingSupport - columnStirrupItem_0.SpacingCenter) < 1.0))
		{
			return $"{columnStirrupItem_0.Diameter}a{columnStirrupItem_0.SpacingSupport:0}/{columnStirrupItem_0.SpacingCenter:0}";
		}
		return $"{columnStirrupItem_0.Diameter}a{columnStirrupItem_0.SpacingCenter:0}";
	}

	private static string LWmCmVdLYyf(List<ColumnGroupModel> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("\ud83d\udcca THẨM ĐỊNH KỸ THUẬT KẾT CẤU CỘT (TCVN 5574:2018 — Mục 10.3.3):");
		foreach (ColumnGroupModel item in list_0.Take(10))
		{
			if (item?.Stories == null || item.Stories.Count == 0)
			{
				continue;
			}
			string value = ((item.SplicePositionMode != ColumnSplicePositionMode.MidStory) ? "Chân cột" : "Giữa tầng");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(54, 6, stringBuilder2);
			handler.AppendLiteral("• **Chuỗi cột ");
			handler.AppendFormatted(item.HostMark);
			handler.AppendLiteral("** (");
			handler.AppendFormatted(item.Stories.Count);
			handler.AppendLiteral(" tầng, SL=");
			handler.AppendFormatted(item.GroupCount);
			handler.AppendLiteral(" cột, Cover=");
			handler.AppendFormatted(item.Cover, "0");
			handler.AppendLiteral("mm, Nối=");
			handler.AppendFormatted(item.LapLengthMultiplier, "0");
			handler.AppendLiteral("d @ ");
			handler.AppendFormatted(value);
			handler.AppendLiteral("):");
			stringBuilder3.AppendLine(ref handler);
			for (int i = 0; i < item.Stories.Count; i++)
			{
				ColumnStoryModel columnStoryModel = item.Stories[i];
				ColumnMainRebarItem columnMainRebarItem2 = ((i >= item.MainRebarList.Count) ? item.MainRebarList.LastOrDefault() : item.MainRebarList[i]);
				ColumnStirrupItem bSw4IAn6fLWYJ4oxSRhW_ = ((i >= item.StirrupList.Count) ? item.StirrupList.LastOrDefault() : item.StirrupList[i]);
				ColumnStructuralStirrupItem columnStructuralStirrupItem = ((i >= item.StructuralStirrupList.Count) ? null : item.StructuralStirrupList[i]);
				if (columnMainRebarItem2 != null)
				{
					double num = i7rCmnjdKB6(columnStoryModel, columnMainRebarItem2);
					double num2 = columnStoryModel.SectionB * columnStoryModel.SectionH / 100.0;
					double num3 = ((num2 <= 0.0) ? 0.0 : (num / num2 * 100.0));
					double val = ((!(((!columnStoryModel.IsRotatedRelative) ? columnStoryModel.SectionB : columnStoryModel.SectionH) < 150.0) && columnMainRebarItem2.QuantityB > 1) ? ((columnStoryModel.SectionB - 2.0 * columnMainRebarItem2.Cover - 16.0 - 2.0 * L99CmHRgske(columnMainRebarItem2.EffectiveCornerDia) - (double)Math.Max(0, columnMainRebarItem2.QuantityB - 2) * L99CmHRgske(columnMainRebarItem2.EffectiveSideBDia)) / (double)(columnMainRebarItem2.QuantityB - 1)) : columnStoryModel.SectionB);
					double val2 = ((columnMainRebarItem2.QuantityH <= 1) ? columnStoryModel.SectionH : ((columnStoryModel.SectionH - 2.0 * columnMainRebarItem2.Cover - 16.0 - 2.0 * L99CmHRgske(columnMainRebarItem2.EffectiveCornerDia) - (double)Math.Max(0, columnMainRebarItem2.QuantityH - 2) * L99CmHRgske(columnMainRebarItem2.EffectiveSideHDia)) / (double)(columnMainRebarItem2.QuantityH - 1)));
					double num4 = Math.Min(val, val2);
					string value2;
					if (num3 >= 0.2)
					{
						if (num3 <= 6.0)
						{
							if (num3 <= 3.0)
							{
								value2 = ((!(num4 >= 50.0)) ? $"⚠\ufe0f Khoảng thông thủy cốt dọc hẹp ({num4:0}mm < 50mm)" : "✅ Đạt chuẩn TCVN 5574:2018 (0.4% ≤ μ ≤ 3.0%)");
							}
							else
							{
								value2 = "⚡ Hàm lượng cao (3% < μ ≤ 6%, khuyến nghị nối so le 50% hoặc dùng Coupler)";
							}
						}
						else
						{
							value2 = "⚠\ufe0f VƯỢT HÀM LƯỢNG TỐI ĐA (μ > 6.0%, nguy cơ nghẽn bê tông tại vùng nối chồng)";
						}
					}
					else
					{
						value2 = "⚠\ufe0f THIẾU THÉP TỐI THIỂU (μ < 0.2% theo TCVN 5574:2018)";
					}
					string value3;
					if (columnStructuralStirrupItem?.DefinedPairs != null && columnStructuralStirrupItem.DefinedPairs.Count > 0)
					{
						value3 = ", Đai CT: " + columnStructuralStirrupItem.PositionDesc;
					}
					else
					{
						value3 = (((columnStoryModel.SectionB <= 400.0 && columnStoryModel.SectionH <= 400.0) || (columnMainRebarItem2.QuantityB < 3 && columnMainRebarItem2.QuantityH < 3)) ? "" : ", \ud83d\udca1 Khuyến nghị thêm đai C/Kín (cạnh > 400mm)");
					}
					string value4 = yyVCxt9tVsP(columnStoryModel, columnMainRebarItem2);
					string value5 = KYSCxzylOZX(bSw4IAn6fLWYJ4oxSRhW_);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(67, 12, stringBuilder2);
					handler.AppendLiteral("  - Tầng **");
					handler.AppendFormatted(columnStoryModel.LevelName);
					handler.AppendLiteral("** (");
					handler.AppendFormatted(columnStoryModel.SectionB, "0");
					handler.AppendLiteral("x");
					handler.AppendFormatted(columnStoryModel.SectionH, "0");
					handler.AppendLiteral(", H=");
					handler.AppendFormatted(columnStoryModel.Height, "0");
					handler.AppendLiteral("mm): Bố trí **");
					handler.AppendFormatted(value4);
					handler.AppendLiteral("** (");
					handler.AppendFormatted(columnMainRebarItem2.QuantityB);
					handler.AppendLiteral("x");
					handler.AppendFormatted(columnMainRebarItem2.QuantityH);
					handler.AppendLiteral(", As=");
					handler.AppendFormatted(num, "0.00");
					handler.AppendLiteral(" cm², **μ=");
					handler.AppendFormatted(num3, "0.00");
					handler.AppendLiteral("%**), Đai ");
					handler.AppendFormatted(value5);
					handler.AppendFormatted(value3);
					handler.AppendLiteral(" → ");
					handler.AppendFormatted(value2);
					stringBuilder4.AppendLine(ref handler);
				}
			}
		}
		return stringBuilder.ToString().Trim();
	}

	private static double i7rCmnjdKB6(ColumnStoryModel columnStoryModel_0, ColumnMainRebarItem columnMainRebarItem_0)
	{
		if (columnStoryModel_0 == null || columnMainRebarItem_0 == null)
		{
			return 0.0;
		}
		double num = L99CmHRgske(columnMainRebarItem_0.EffectiveCornerDia);
		double num2 = L99CmHRgske(columnMainRebarItem_0.EffectiveSideBDia);
		double num3 = L99CmHRgske(columnMainRebarItem_0.EffectiveSideHDia);
		if (!((columnStoryModel_0.IsRotatedRelative ? columnStoryModel_0.SectionH : columnStoryModel_0.SectionB) < 150.0))
		{
			int num4 = Math.Max(0, (columnMainRebarItem_0.QuantityB - 2) * 2);
			int num5 = Math.Max(0, (columnMainRebarItem_0.QuantityH - 2) * 2);
			return 4.0 * (Math.PI * num * num / 400.0) + (double)num4 * (Math.PI * num2 * num2 / 400.0) + (double)num5 * (Math.PI * num3 * num3 / 400.0);
		}
		int num6 = Math.Max(2, columnMainRebarItem_0.QuantityH);
		double num7 = 2.0 * (Math.PI * num * num / 400.0);
		double num8 = (double)Math.Max(0, num6 - 2) * (Math.PI * num3 * num3 / 400.0);
		return num7 + num8;
	}

	private static double SZlCmsuNCEM(ColumnStoryModel columnStoryModel_0, ColumnMainRebarItem columnMainRebarItem_0)
	{
		if (columnStoryModel_0 == null || columnMainRebarItem_0 == null)
		{
			return 0.0;
		}
		double num = i7rCmnjdKB6(columnStoryModel_0, columnMainRebarItem_0);
		double num2 = columnStoryModel_0.SectionB * columnStoryModel_0.SectionH / 100.0;
		if (!(num2 <= 0.0))
		{
			return Math.Round(num / num2 * 100.0, 2);
		}
		return 0.0;
	}

	private static double L99CmHRgske(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			Match match = Regex.Match(string_0, "\\d+(\\.\\d+)?");
			if (!match.Success || !double.TryParse(match.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) || !(result > 0.0))
			{
				return 20.0;
			}
			return result;
		}
		return 20.0;
	}

	private static JObject DKtCmUaVf0E(ColumnGroupModel columnGroupModel_0)
	{
		JObject jObject = default(JObject);
		jObject = default(JObject);
		jObject = default(JObject);
		jObject = new JObject();
		object obj;
		if (columnGroupModel_0 != null)
		{
			obj = columnGroupModel_0.HostMark;
			if (obj != null)
			{
				goto IL_001e;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_001e;
		IL_0041:
		object obj2;
		jObject["master_group_key"] = (string?)obj2;
		jObject["group_count"] = columnGroupModel_0?.GroupCount ?? 1;
		jObject["story_count"] = (columnGroupModel_0?.Stories?.Count).GetValueOrDefault();
		jObject["cover_mm"] = columnGroupModel_0?.Cover ?? 25.0;
		jObject["lap_multiplier"] = columnGroupModel_0?.LapLengthMultiplier ?? 40.0;
		jObject["splice_position"] = ((columnGroupModel_0 != null && columnGroupModel_0.SplicePositionMode == ColumnSplicePositionMode.MidStory) ? "Giua tang" : "Chan cot");
		jObject["enable_sole_splicing"] = columnGroupModel_0?.EnableSoleSplicing ?? true;
		jObject["foundation_height_mm"] = columnGroupModel_0?.FoundationHeight ?? 700.0;
		jObject["dowel_bend_mm"] = columnGroupModel_0?.DowelHorizontalBend ?? 400.0;
		jObject["top_anchor_mm"] = columnGroupModel_0?.TopAnchorLength ?? 300.0;
		JObject jObject2 = jObject;
		JArray jArray = new JArray();
		if (columnGroupModel_0?.Stories != null)
		{
			JObject jObject3;
			object obj5;
			for (int i = 0; i < columnGroupModel_0.Stories.Count; jObject3["structural_stirrup"] = (string?)obj5, jArray.Add(jObject3), i++)
			{
				ColumnStoryModel columnStoryModel = columnGroupModel_0.Stories[i];
				ColumnMainRebarItem columnMainRebarItem2 = ((i >= columnGroupModel_0.MainRebarList.Count) ? columnGroupModel_0.MainRebarList.LastOrDefault() : columnGroupModel_0.MainRebarList[i]);
				ColumnStirrupItem columnStirrupItem2 = ((i < columnGroupModel_0.StirrupList.Count) ? columnGroupModel_0.StirrupList[i] : columnGroupModel_0.StirrupList.LastOrDefault());
				ColumnStructuralStirrupItem columnStructuralStirrupItem = ((i >= columnGroupModel_0.StructuralStirrupList.Count) ? null : columnGroupModel_0.StructuralStirrupList[i]);
				jObject3 = new JObject
				{
					["story_index"] = i,
					["level_name"] = columnStoryModel.LevelName ?? "",
					["top_level_name"] = columnStoryModel.TopLevelName ?? "",
					["section_b_mm"] = Math.Round(columnStoryModel.SectionB, 0),
					["section_h_mm"] = Math.Round(columnStoryModel.SectionH, 0),
					["height_mm"] = Math.Round(columnStoryModel.Height, 0),
					["beam_depth_top_mm"] = Math.Round(columnStoryModel.BeamDepthTop, 0),
					["main_rebar"] = ((columnMainRebarItem2 != null) ? $"{yyVCxt9tVsP(columnStoryModel, columnMainRebarItem2)} ({columnMainRebarItem2.QuantityB}x{columnMainRebarItem2.QuantityH})" : ""),
					["qty_b"] = columnMainRebarItem2?.QuantityB ?? 2,
					["qty_h"] = columnMainRebarItem2?.QuantityH ?? 2,
					["total_bars"] = columnMainRebarItem2?.TotalBars ?? 4
				};
				object obj3;
				if (columnMainRebarItem2 != null)
				{
					obj3 = columnMainRebarItem2.Diameter;
					if (obj3 != null)
					{
						goto IL_03eb;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = "D20";
				goto IL_03eb;
				IL_042b:
				object obj4;
				jObject3["side_h_diameter"] = (string?)obj4;
				jObject3["rho_percent"] = SZlCmsuNCEM(columnStoryModel, columnMainRebarItem2);
				jObject3["stirrup"] = ((columnStirrupItem2 == null) ? "" : $"{KYSCxzylOZX(columnStirrupItem2)} ({columnStirrupItem2.DistributionType})");
				if (columnStructuralStirrupItem == null)
				{
					obj5 = null;
				}
				else
				{
					obj5 = columnStructuralStirrupItem.PositionDesc;
					if (obj5 != null)
					{
						continue;
					}
				}
				obj5 = "";
				continue;
				IL_03eb:
				jObject3["diameter"] = (string?)obj3;
				object obj6;
				if (columnMainRebarItem2 == null)
				{
					obj6 = null;
				}
				else
				{
					obj6 = columnMainRebarItem2.EffectiveSideBDia;
					if (obj6 != null)
					{
						goto IL_040b;
					}
				}
				obj6 = "D20";
				goto IL_040b;
				IL_040b:
				jObject3["side_b_diameter"] = (string?)obj6;
				if (columnMainRebarItem2 == null)
				{
					obj4 = null;
				}
				else
				{
					obj4 = columnMainRebarItem2.EffectiveSideHDia;
					if (obj4 != null)
					{
						goto IL_042b;
					}
				}
				obj4 = "D20";
				goto IL_042b;
			}
		}
		jObject2["stories"] = jArray;
		JArray jArray2 = new JArray();
		if (columnGroupModel_0?.LevelBoundaries != null)
		{
			foreach (ColumnLevelBoundary levelBoundary in columnGroupModel_0.LevelBoundaries)
			{
				jArray2.Add(new JObject
				{
					["boundary_index"] = levelBoundary.BoundaryIndex,
					["level_name"] = levelBoundary.LevelName ?? "",
					["is_ignored"] = levelBoundary.IsIgnored,
					["is_direct_rebar"] = levelBoundary.IsDirectRebar,
					["is_no_stagger"] = levelBoundary.IsNoStagger
				});
			}
		}
		jObject2["level_boundaries"] = jArray2;
		return jObject2;
		IL_001e:
		jObject["mark"] = (string?)obj;
		if (columnGroupModel_0 != null)
		{
			obj2 = columnGroupModel_0.MasterGroupKey;
			if (obj2 != null)
			{
				goto IL_0041;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_0041;
	}

	private static string YhHCmLyVOeC(Window window_0, ColumnDetailingViewModel columnDetailingViewModel_0, string string_0)
	{
		if (window_0 != null)
		{
			string string_1 = ((columnDetailingViewModel_0 != null && columnDetailingViewModel_0.SelectedCanvasTabIndex == 1) ? "ShopViewBorder" : null);
			return McpUiAutomationHelper.LVRCl8WY4qv(window_0, string_1, string_0);
		}
		return null;
	}

	private static List<int> YeKCmCjJxqI(object object_1)
	{
		List<int> list = new List<int>();
		if (object_1 != null)
		{
			if (!(object_1 is JArray jArray))
			{
				if (int.TryParse(object_1.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
				{
					list.Add(result);
				}
			}
			else
			{
				foreach (JToken item in jArray)
				{
					if (int.TryParse(item?.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
					{
						list.Add(result2);
					}
				}
			}
			return list;
		}
		return list;
	}

	private static List<string> kjnCmi0eJ0I(object object_1)
	{
		List<string> list = new List<string>();
		if (object_1 != null)
		{
			if (!(object_1 is JArray jArray))
			{
				string text = object_1.ToString();
				if (!string.IsNullOrWhiteSpace(text))
				{
					string[] array = text.Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
					for (int i = 0; i < array.Length; i++)
					{
						string text2 = array[i].Trim();
						if (!string.IsNullOrWhiteSpace(text2))
						{
							list.Add(text2);
						}
					}
				}
			}
			else
			{
				foreach (JToken item in jArray)
				{
					string text3 = item?.ToString()?.Trim();
					if (!string.IsNullOrWhiteSpace(text3))
					{
						list.Add(text3);
					}
				}
			}
			return list;
		}
		return list;
	}

	[CompilerGenerated]
	internal static int pRKCmeloCMf(object object_1)
	{
		if (object_1 == null)
		{
			return 0;
		}
		int? num = Q06CxQ2Xxrf(object_1);
		if (!num.HasValue)
		{
			string text = object_1.ToString().Trim();
			if (text.IndexOf("closed", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("kin", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return 1;
			}
			return 0;
		}
		return (num.Value == 1) ? 1 : 0;
	}

	internal static bool zfR5oXwKxECKcqKfl5vn()
	{
		return HFGiEBwK9N29LjtVbOEO == null;
	}
}
