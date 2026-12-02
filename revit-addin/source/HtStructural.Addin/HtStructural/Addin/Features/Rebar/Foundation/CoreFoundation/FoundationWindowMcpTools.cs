using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Rebar.Foundation.Main;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public static class FoundationWindowMcpTools
{
	private static object nkBwKwwKTh00noioj47V;

	public static string wXuCm0PrmXH()
	{
		try
		{
			FoundationSlabDetailingWindow AUsPtoOVypD = McpUiAutomationHelper.caEClXO7P4U<FoundationSlabDetailingWindow>();
			if (AUsPtoOVypD != null)
			{
				return McpUiAutomationHelper.TaGClwl7JjL(() =>
				{
					if (!(AUsPtoOVypD.DataContext is FoundationSlabDetailingViewModel { Model: not null } foundationSlabDetailingViewModel) || foundationSlabDetailingViewModel.Model.FoundationGroups == null || foundationSlabDetailingViewModel.Model.FoundationGroups.Count == 0)
					{
						return string.Empty;
					}
					FoundationSlabModel model = foundationSlabDetailingViewModel.Model;
					StringBuilder stringBuilder = new StringBuilder();
					int num = ((model.FoundationList != null) ? model.FoundationList.Count : 0);
					int value = ((foundationSlabDetailingViewModel.PrimaryFoundationRows != null) ? Enumerable.Count(foundationSlabDetailingViewModel.PrimaryFoundationRows, (FoundationTreeItem r) => r?.IsSelected ?? false) : num);
					string value2 = (foundationSlabDetailingViewModel.IsScheduleManagerMode ? "Bước 3 (Quản lý Thống kê & Xuất Excel)" : ((!foundationSlabDetailingViewModel.IsShopDrawingMode) ? "Bước 1 (Bố trí thép 3D & Preview)" : "Bước 2 (Bản vẽ Revit 2D / Shop Drawing)"));
					stringBuilder.AppendLine("[TRẠNG THÁI LIVE CỬA SỔ VẼ THÉP MÓNG ĐÀI CỌC V1 ĐANG MỞ]:");
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(35, 2, stringBuilder2);
					handler.AppendLiteral("- Chế độ công cụ: ");
					handler.AppendFormatted(foundationSlabDetailingViewModel.IsCoreToolMode ? "Móng Đài Cọc / Giật Cấp (CoreMode)" : "Móng Bè / Đài");
					handler.AppendLiteral(" | Tab hiện tại: ");
					handler.AppendFormatted(value2);
					stringBuilder3.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(75, 4, stringBuilder2);
					handler.AppendLiteral("- Quy mô đã nạp: ");
					handler.AppendFormatted(num);
					handler.AppendLiteral(" đài móng / chia thành ");
					handler.AppendFormatted(model.FoundationGroups.Count);
					handler.AppendLiteral(" nhóm điển hình (Đang tích chọn: ");
					handler.AppendFormatted(value);
					handler.AppendLiteral("/");
					handler.AppendFormatted(num);
					handler.AppendLiteral(")");
					stringBuilder4.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(28, 2, stringBuilder2);
					handler.AppendLiteral("- Nhóm / Móng đang chọn: ");
					FoundationGroupModel selectedGroup = foundationSlabDetailingViewModel.SelectedGroup;
					object obj2;
					if (selectedGroup == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = selectedGroup.Name;
						if (obj2 != null)
						{
							goto IL_0185;
						}
					}
					obj2 = "-";
					goto IL_0185;
					IL_0185:
					handler.AppendFormatted((string?)obj2);
					handler.AppendLiteral(" / ");
					FoundationItemModel selectedFoundation = foundationSlabDetailingViewModel.SelectedFoundation;
					object obj3;
					if (selectedFoundation != null)
					{
						obj3 = selectedFoundation.Mark;
						if (obj3 != null)
						{
							goto IL_01b0;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = "-";
					goto IL_01b0;
					IL_01b0:
					handler.AppendFormatted((string?)obj3);
					stringBuilder5.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(83, 5, stringBuilder2);
					handler.AppendLiteral("- Lớp bảo vệ toàn cục (Cover mm): Trên=");
					handler.AppendFormatted(model.CoverTop, "0");
					handler.AppendLiteral(", Dưới=");
					handler.AppendFormatted(model.CoverBottom, "0");
					handler.AppendLiteral(", Thành bên=");
					handler.AppendFormatted(model.CoverSide, "0");
					handler.AppendLiteral(" | Partition='");
					handler.AppendFormatted(model.Partition);
					handler.AppendLiteral("', Level='");
					handler.AppendFormatted(model.Level);
					handler.AppendLiteral("'");
					stringBuilder6.AppendLine(ref handler);
					stringBuilder.AppendLine("- Chi tiết tất cả các nhóm móng đang mở:");
					foreach (FoundationGroupModel foundationGroup in model.FoundationGroups)
					{
						if (foundationGroup != null)
						{
							FoundationItemModel foundationItemModel = ((foundationGroup.Foundations == null) ? null : foundationGroup.Foundations.FirstOrDefault());
							int value3 = ((foundationGroup.Foundations != null) ? foundationGroup.Foundations.Count : 0);
							int valueOrDefault = (foundationItemModel?.DetectedPiles?.Count).GetValueOrDefault();
							int valueOrDefault2 = (foundationItemModel?.DetectedColumns?.Count).GetValueOrDefault();
							int valueOrDefault3 = (foundationItemModel?.DetectedBeams?.Count).GetValueOrDefault();
							string value4 = ((foundationItemModel == null) ? "Móng" : (foundationItemModel.HasSlopedChamferBottom ? "Vát đáy" : (foundationItemModel.HasCompositeCoreStep ? "Giật cấp ghép" : ((!foundationItemModel.HasCoreUpstand) ? ((valueOrDefault > 0 || foundationItemModel.IsMongCoc) ? $"Đài {valueOrDefault} cọc" : "Móng bè/đơn") : "Lõi giật cấp"))));
							string value5 = ((foundationGroup != foundationSlabDetailingViewModel.SelectedGroup) ? "" : " ★ĐANG CHỌN");
							string value6 = GGNCjUnSDmp(foundationGroup.BottomRebarList, "Chưa bật");
							string value7 = GGNCjUnSDmp(foundationGroup.TopRebarList, "Chưa bật");
							string value8 = ((foundationGroup.BottomReinforceList != null && foundationGroup.BottomReinforceList.Any((FoundationReinforceZone r) => r?.IsEnabled ?? false)) ? string.Join("; ", from r in foundationGroup.BottomReinforceList
								where r?.IsEnabled ?? false
								select $"{r.ZoneName}({r.ZoneLength:0}x{r.ZoneWidth:0}: {((!r.IsXEnabled) ? "-" : r.DiameterX)}/{(r.IsYEnabled ? r.DiameterY : "-")}a{r.Spacing:0})") : "Không");
							string value9 = ((foundationGroup.SideHorizontalRebarList == null || !foundationGroup.SideHorizontalRebarList.Any((FoundationRebarSetting r) => r?.IsEnabled ?? false)) ? "Không" : string.Join("; ", from r in foundationGroup.SideHorizontalRebarList
								where r?.IsEnabled ?? false
								select $"{r.Diameter} n={r.WingQuantity} k={r.BendLength:0}"));
							string value10 = GGNCjUnSDmp(foundationGroup.SideVerticalRebarList, "Không");
							string value11 = ((foundationGroup.ConstructionRebarList != null && foundationGroup.ConstructionRebarList.Any((FoundationChairSetting c) => c?.IsEnabled ?? false)) ? string.Join("; ", from c in foundationGroup.ConstructionRebarList
								where c?.IsEnabled ?? false
								select $"{c.Shape} {c.Diameter}a{c.SpacingX:0}x{c.SpacingY:0}") : "Không");
							double value12 = foundationItemModel?.Length ?? foundationGroup.Length;
							double value13 = foundationItemModel?.Width ?? foundationGroup.Width;
							double value14 = foundationItemModel?.Thickness ?? foundationGroup.Thickness;
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder7 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(44, 11, stringBuilder2);
							handler.AppendLiteral("  • ");
							handler.AppendFormatted(foundationGroup.Name);
							handler.AppendLiteral(" [");
							handler.AppendFormatted(foundationGroup.TypeName);
							handler.AppendLiteral("] (SL=");
							handler.AppendFormatted(value3);
							handler.AppendLiteral(", ");
							handler.AppendFormatted(value12, "0");
							handler.AppendLiteral("x");
							handler.AppendFormatted(value13, "0");
							handler.AppendLiteral("x");
							handler.AppendFormatted(value14, "0");
							handler.AppendLiteral("mm, ");
							handler.AppendFormatted(value4);
							handler.AppendLiteral(", Cọc=");
							handler.AppendFormatted(valueOrDefault);
							handler.AppendLiteral(", CổCột=");
							handler.AppendFormatted(valueOrDefault2);
							handler.AppendLiteral(", Giằng=");
							handler.AppendFormatted(valueOrDefault3);
							handler.AppendLiteral(")");
							handler.AppendFormatted(value5);
							handler.AppendLiteral(":");
							stringBuilder7.AppendLine(ref handler);
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder8 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(86, 6, stringBuilder2);
							handler.AppendLiteral("    Lớp dưới: ");
							handler.AppendFormatted(value6);
							handler.AppendLiteral(" | Lớp trên: ");
							handler.AppendFormatted(value7);
							handler.AppendLiteral(" | Gia cường: ");
							handler.AppendFormatted(value8);
							handler.AppendLiteral(" | Đai hông ngang: ");
							handler.AppendFormatted(value9);
							handler.AppendLiteral(" | Đai đứng: ");
							handler.AppendFormatted(value10);
							handler.AppendLiteral(" | Chân chó: ");
							handler.AppendFormatted(value11);
							stringBuilder8.AppendLine(ref handler);
						}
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

	[McpToolAttribute("revit_foundation_v1_inspect", "Module 1 (Tool Ve Thep Mong Coc V1): Mo hoac ket noi truc tiep cua so 'HT Structural - Bo tri thep Mong Dai Coc', doc hinh hoc dai mong (L x B x H), coc, co cot, giang mong, be tong lot, 7 lop thep hien tai, kiem toan ham luong TCVN 5574:2018 va chup anh Canvas Preview.", "{\"type\":\"object\",\"properties\":{\"scope\":{\"type\":\"string\",\"description\":\"Pham vi nap mong: 'selected' (mac dinh), 'by_mark', 'active_view', 'all'\"},\"apply_scope\":{\"type\":\"string\",\"description\":\"'selected_or_current', 'checked', 'all'\"},\"apply_to_all\":{\"type\":\"boolean\",\"description\":\"Nap va kiem tra toan bo dai mong trong mo hinh, mac dinh false\"},\"foundation_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ElementId dai mong\"},\"marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach Mark dai mong, vi du ['M1', 'M2']\"},\"select_mark\":{\"type\":\"string\",\"description\":\"Chon ngay nhom mong co Mark nay tren UI\"},\"step\":{\"type\":\"integer\",\"description\":\"Chuyen buoc tren UI: 1=Bo tri thep 3D, 2=Ban ve Revit 2D (Shop Drawing), 3=Quan ly thong ke & Excel\"},\"tab_index\":{\"type\":\"integer\",\"description\":\"Alias cua step (0..2 tuong ung buoc 1..3)\"},\"mode\":{\"type\":\"string\",\"description\":\"Tab con Step 1 ('General', 'MainRebar', 'TopRebar', 'BottomRebar', 'BottomReinforce', 'SideVertical', 'SideHorizontal', 'OtherConstruction') hoac 'Shop', 'Schedule'\"},\"capture_target\":{\"type\":\"string\",\"description\":\"Vung can chup anh: 'plan', 'section_x', 'section_y', '3d', 'window'\"},\"reload_model\":{\"type\":\"boolean\",\"description\":\"Quet lai hinh hoc tu Revit ke ca khi cua so dang mo, mac dinh false\"},\"load_saved_configs\":{\"type\":\"boolean\",\"description\":\"Tu dong nap file .mbcfg da luu theo Mark neu co, mac dinh false\"},\"open_window\":{\"type\":\"boolean\",\"description\":\"Hien thi cua so Modeless tren man hinh, mac dinh true\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG Canvas gui vao Chat AI, mac dinh false\"}}}", RequiresTransaction = false)]
	public static void k28Cm23D2VC(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		FoundationSlabDetailingWindow win = null;
		FoundationSlabDetailingViewModel p22PzmF2L8j = null;
		bool bool_ = false;
		try
		{
			JObject jObject = jobject_0;
			bool? flag;
			if (jObject == null)
			{
				flag = null;
			}
			else
			{
				JToken? jToken = jObject["open_window"];
				flag = ((jToken != null) ? new bool?(jToken.Value<bool>()) : ((bool?)null));
			}
			bool bool_2 = flag ?? true;
			JObject jObject2 = jobject_0;
			bool? flag2;
			if (jObject2 != null)
			{
				JToken? jToken2 = jObject2["reload_model"];
				flag2 = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
			}
			else
			{
				flag2 = null;
			}
			bool? flag3 = flag2;
			bool valueOrDefault = flag3 == true;
			JObject jObject3 = jobject_0;
			bool? flag4;
			if (jObject3 == null)
			{
				flag4 = null;
			}
			else
			{
				JToken? jToken3 = jObject3["load_saved_configs"];
				flag4 = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
			}
			flag3 = flag4;
			bool valueOrDefault2 = flag3 == true;
			JObject jObject4 = jobject_0;
			bool? flag5;
			if (jObject4 != null)
			{
				JToken? jToken4 = jObject4["capture_preview"];
				flag5 = ((jToken4 != null) ? new bool?(jToken4.Value<bool>()) : ((bool?)null));
			}
			else
			{
				flag5 = null;
			}
			flag3 = flag5;
			bool valueOrDefault3 = flag3 == true;
			JObject jObject5 = jobject_0;
			object obj;
			if (jObject5 != null)
			{
				JToken? jToken5 = jObject5["capture_target"];
				obj = ((jToken5 == null) ? null : jToken5.Value<string>());
			}
			else
			{
				obj = null;
			}
			string string_ = (string)obj;
			if (!iL1Cm5vSH8S(jobject_0, uiapplication_0, document_0, bool_2, valueOrDefault, valueOrDefault2, out win, out p22PzmF2L8j, out List<FoundationGroupModel> Ay4PzNBceve, out bool_, out string string_2) || p22PzmF2L8j == null)
			{
				mcpToolResult_0.Error = string_2;
				return;
			}
			McpUiAutomationHelper.rORCl6dDccV(() =>
			{
				JObject jObject7 = jobject_0;
				object obj5;
				if (jObject7 != null)
				{
					JToken? jToken6 = jObject7["select_mark"];
					if (jToken6 == null)
					{
						obj5 = null;
					}
					else
					{
						obj5 = jToken6.Value<string>();
						if (obj5 != null)
						{
							goto IL_0038;
						}
					}
				}
				else
				{
					obj5 = null;
				}
				JObject jObject8 = jobject_0;
				if (jObject8 == null)
				{
					obj5 = null;
				}
				else
				{
					JToken? jToken7 = jObject8["mark"];
					obj5 = ((jToken7 != null) ? jToken7.Value<string>() : null);
				}
				goto IL_0038;
				IL_0038:
				string text2 = (string)obj5;
				if (!string.IsNullOrWhiteSpace(text2))
				{
					FoundationGroupModel foundationGroupModel2 = SVRCmE3kDAu(p22PzmF2L8j.Model?.FoundationGroups, text2);
					if (foundationGroupModel2 != null)
					{
						p22PzmF2L8j.SelectedGroup = foundationGroupModel2;
					}
				}
				else if (Ay4PzNBceve.Count > 0 && (p22PzmF2L8j.SelectedGroup == null || !Ay4PzNBceve.Contains(p22PzmF2L8j.SelectedGroup)))
				{
					p22PzmF2L8j.SelectedGroup = Ay4PzNBceve[0];
				}
				zCHCm42n1nD(jobject_0, p22PzmF2L8j);
				p22PzmF2L8j.Y7SsuhtKKXb();
				p22PzmF2L8j.k8JsOvnBgVM();
				McpUiAutomationHelper.J7iClrhDxfR();
			});
			object obj2;
			if (Ay4PzNBceve.Count > 0)
			{
				obj2 = Ay4PzNBceve;
			}
			else
			{
				FoundationSlabModel model = p22PzmF2L8j.Model;
				if (model != null)
				{
					ObservableCollection<FoundationGroupModel> foundationGroups = model.FoundationGroups;
					if (foundationGroups != null)
					{
						obj2 = foundationGroups.ToList();
						if (obj2 != null)
						{
							goto IL_0175;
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
				obj2 = new List<FoundationGroupModel>();
			}
			goto IL_0175;
			IL_0175:
			List<FoundationGroupModel> list = (List<FoundationGroupModel>)obj2;
			JObject jObject6 = gnACm7iirVF(p22PzmF2L8j, list);
			JArray value = urGCjHaQa7b(p22PzmF2L8j, list);
			StringBuilder stringBuilder = new StringBuilder();
			int valueOrDefault4 = (p22PzmF2L8j.Model?.FoundationList?.Count).GetValueOrDefault();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(75, 3, stringBuilder2);
			handler.AppendLiteral("Đã kết nối Tool Vẽ Thép Móng Đài Cọc V1 (");
			handler.AppendFormatted(list.Count);
			handler.AppendLiteral("/");
			handler.AppendFormatted((p22PzmF2L8j.Model?.FoundationGroups?.Count).GetValueOrDefault());
			handler.AppendLiteral(" nhóm điển hình, tổng ");
			handler.AppendFormatted(valueOrDefault4);
			handler.AppendLiteral(" đài móng):");
			stringBuilder3.AppendLine(ref handler);
			foreach (FoundationGroupModel item in list)
			{
				if (item != null)
				{
					FoundationItemModel foundationItemModel = item.Foundations?.FirstOrDefault();
					int valueOrDefault5 = (foundationItemModel?.DetectedPiles?.Count).GetValueOrDefault();
					int valueOrDefault6 = (foundationItemModel?.DetectedColumns?.Count).GetValueOrDefault();
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(36, 8, stringBuilder2);
					handler.AppendLiteral("• **");
					handler.AppendFormatted(item.Name);
					handler.AppendLiteral("** [");
					handler.AppendFormatted(item.TypeName);
					handler.AppendLiteral("] (SL=");
					handler.AppendFormatted(item.Foundations?.Count ?? 0);
					handler.AppendLiteral(", ");
					handler.AppendFormatted(foundationItemModel?.Length ?? item.Length, "0");
					handler.AppendLiteral("×");
					handler.AppendFormatted(foundationItemModel?.Width ?? item.Width, "0");
					handler.AppendLiteral("×");
					handler.AppendFormatted(foundationItemModel?.Thickness ?? item.Thickness, "0");
					handler.AppendLiteral("mm, Cọc=");
					handler.AppendFormatted(valueOrDefault5);
					handler.AppendLiteral(", Cổ cột=");
					handler.AppendFormatted(valueOrDefault6);
					handler.AppendLiteral(")");
					stringBuilder4.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(27, 2, stringBuilder2);
					handler.AppendLiteral("  - Lớp dưới: ");
					handler.AppendFormatted(GGNCjUnSDmp(item.BottomRebarList, "Chưa bật"));
					handler.AppendLiteral(" | Lớp trên: ");
					handler.AppendFormatted(GGNCjUnSDmp(item.TopRebarList, "Chưa bật"));
					stringBuilder5.AppendLine(ref handler);
				}
			}
			string value2 = jObject6.Value<string>("report_text") ?? "";
			if (!string.IsNullOrEmpty(value2))
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendLine(value2);
			}
			if (valueOrDefault3 && win != null)
			{
				string text = ah5CmuULK9J(win, p22PzmF2L8j, string_);
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
					handler.AppendLiteral("[OUTPUT_IMAGE]: ");
					handler.AppendFormatted(text);
					stringBuilder6.AppendLine(ref handler);
					mcpToolResult_0.Data["preview_image_path"] = text;
					mcpToolResult_0.Data["preview_image"] = text;
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["window_open"] = win != null;
			JObject data = mcpToolResult_0.Data;
			FoundationGroupModel selectedGroup = p22PzmF2L8j.SelectedGroup;
			object obj3;
			if (selectedGroup != null)
			{
				obj3 = selectedGroup.Name;
				if (obj3 != null)
				{
					goto IL_0581;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "";
			goto IL_0581;
			IL_05b5:
			JObject data2;
			object obj4;
			data2["selected_foundation"] = (string?)obj4;
			mcpToolResult_0.Data["total_groups"] = (p22PzmF2L8j.Model?.FoundationGroups?.Count).GetValueOrDefault();
			mcpToolResult_0.Data["total_foundations"] = valueOrDefault4;
			mcpToolResult_0.Data["inspected_count"] = list.Count;
			mcpToolResult_0.Data["groups"] = value;
			mcpToolResult_0.Data["audit"] = jObject6;
			mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
			return;
			IL_0581:
			data["selected_group"] = (string?)obj3;
			data2 = mcpToolResult_0.Data;
			FoundationItemModel selectedFoundation = p22PzmF2L8j.SelectedFoundation;
			if (selectedFoundation == null)
			{
				obj4 = null;
			}
			else
			{
				obj4 = selectedFoundation.Mark;
				if (obj4 != null)
				{
					goto IL_05b5;
				}
			}
			obj4 = "";
			goto IL_05b5;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_foundation_v1_inspect: " + ex.Message;
		}
		finally
		{
			if (bool_ && p22PzmF2L8j != null)
			{
				McpUiAutomationHelper.rORCl6dDccV(() =>
				{
					p22PzmF2L8j.Ulks72b85BH();
				});
			}
		}
	}

	[McpToolAttribute("revit_foundation_v1_modify_geometry", "Module 2 (Tool Ve Thep Mong Coc V1): Chinh lop be tong bao ve (CoverTop/Bottom/Side), doi truc rai thep (DirectionX/Y theo canh dai nhat, chi so canh, goc xoay, vuong goc), dao lop X/Y (IsTopSwap/IsBottomSwap), be tong lot, chieu sau coc ngam va tai quet coc/co cot/giang mong.", "{\"type\":\"object\",\"properties\":{\"apply_scope\":{\"type\":\"string\",\"description\":\"'selected_or_current' (mac dinh), 'checked', 'all'\"},\"apply_to_all\":{\"type\":\"boolean\"},\"foundation_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"cover_top_mm\":{\"type\":\"number\",\"description\":\"Lop bao ve mat tren (mm)\"},\"cover_bottom_mm\":{\"type\":\"number\",\"description\":\"Lop bao ve mat day (mm)\"},\"cover_side_mm\":{\"type\":\"number\",\"description\":\"Lop bao ve thanh ben (mm)\"},\"direction_mode\":{\"type\":\"string\",\"description\":\"'auto_longest' | 'edge_index' | 'global_xy' | 'angle_deg'\"},\"edge_index\":{\"type\":\"integer\",\"description\":\"Chi so canh bien 0-based khi direction_mode='edge_index'\"},\"is_perpendicular\":{\"type\":\"boolean\",\"description\":\"Xoay vuong goc 90 do voi canh da chon\"},\"angle_deg\":{\"type\":\"number\",\"description\":\"Goc xoay he truc X cuc bo (do) khi direction_mode='angle_deg'\"},\"is_top_swap\":{\"type\":\"boolean\",\"description\":\"Dao chieu X/Y lop tren\"},\"is_bottom_swap\":{\"type\":\"boolean\",\"description\":\"Dao chieu X/Y lop duoi\"},\"lean_concrete_thickness_mm\":{\"type\":\"number\"},\"lean_concrete_offset_mm\":{\"type\":\"number\"},\"embedment_mm\":{\"type\":\"number\",\"description\":\"Chieu sau coc ngam vao dai (mm)\"},\"top_elevation_m\":{\"type\":\"number\",\"description\":\"Cao do mat dai (m)\"},\"partition\":{\"type\":\"string\"},\"level\":{\"type\":\"string\"},\"ignore_wall_as_column_neck\":{\"type\":\"boolean\"},\"rescan_context\":{\"type\":\"boolean\",\"description\":\"Quet lai coc, co cot, giang mong, be tong lot tu Revit, mac dinh false\"},\"open_window\":{\"type\":\"boolean\",\"description\":\"Mac dinh true\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Mac dinh true\"},\"capture_target\":{\"type\":\"string\"}}}", RequiresTransaction = false)]
	public static void kGcCmfhvC2J(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		FoundationSlabDetailingWindow win = null;
		FoundationSlabDetailingViewModel iYEPz3tWp3Y = null;
		bool bool_ = false;
		try
		{
			JObject jObject = jobject_0;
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
			bool bool_2 = flag ?? true;
			JObject jObject2 = jobject_0;
			bool? flag2;
			if (jObject2 != null)
			{
				JToken? jToken2 = jObject2["capture_preview"];
				flag2 = ((jToken2 != null) ? new bool?(jToken2.Value<bool>()) : ((bool?)null));
			}
			else
			{
				flag2 = null;
			}
			bool flag3 = flag2 ?? true;
			JObject jObject3 = jobject_0;
			object obj;
			if (jObject3 != null)
			{
				JToken? jToken3 = jObject3["capture_target"];
				obj = ((jToken3 == null) ? null : jToken3.Value<string>());
			}
			else
			{
				obj = null;
			}
			string string_ = (string)obj;
			if (iL1Cm5vSH8S(jobject_0, uiapplication_0, document_0, bool_2, bool_1: false, bool_2: false, out win, out iYEPz3tWp3Y, out List<FoundationGroupModel> pwmPzPNSLsA, out bool_, out string string_2) && iYEPz3tWp3Y != null)
			{
				JObject jObject4 = jobject_0;
				bool? flag4;
				if (jObject4 == null)
				{
					flag4 = null;
				}
				else
				{
					JToken? jToken4 = jObject4["rescan_context"];
					flag4 = ((jToken4 != null) ? new bool?(jToken4.Value<bool>()) : ((bool?)null));
				}
				bool? flag5 = flag4;
				bool valueOrDefault = flag5 == true;
				if (valueOrDefault && iYEPz3tWp3Y.Model != null)
				{
					CoreFoundationDetailingCommand.NCRUPwLa975(document_0, iYEPz3tWp3Y.Model);
				}
				List<string> Q0EPzRvu35X = new List<string>();
				McpUiAutomationHelper.rORCl6dDccV(() =>
				{
					iYEPz3tWp3Y.SuppressAutoConfigLoad = true;
					if (iYEPz3tWp3Y.Model != null)
					{
						if (jobject_0?["cover_top_mm"] != null)
						{
							iYEPz3tWp3Y.CoverTop = Math.Max(15.0, jobject_0.Value<double>("cover_top_mm"));
						}
						if (jobject_0?["cover_bottom_mm"] != null)
						{
							iYEPz3tWp3Y.CoverBottom = Math.Max(20.0, jobject_0.Value<double>("cover_bottom_mm"));
						}
						if (jobject_0?["cover_side_mm"] != null)
						{
							iYEPz3tWp3Y.CoverSide = Math.Max(15.0, jobject_0.Value<double>("cover_side_mm"));
						}
						if (jobject_0?["cover"] != null && jobject_0?["cover_bottom_mm"] == null)
						{
							double num = Math.Max(15.0, jobject_0.Value<double>("cover"));
							iYEPz3tWp3Y.CoverBottom = num;
							iYEPz3tWp3Y.CoverTop = Math.Min(num, iYEPz3tWp3Y.CoverTop);
							iYEPz3tWp3Y.CoverSide = Math.Min(num, iYEPz3tWp3Y.CoverSide);
						}
						if (jobject_0?["partition"] != null)
						{
							iYEPz3tWp3Y.Model.Partition = jobject_0.Value<string>("partition") ?? "";
						}
						if (jobject_0?["level"] != null)
						{
							iYEPz3tWp3Y.Model.Level = jobject_0.Value<string>("level") ?? "";
						}
						if (jobject_0?["lean_concrete_offset_mm"] != null)
						{
							iYEPz3tWp3Y.LeanConcreteOffsetMm = Math.Max(0.0, jobject_0.Value<double>("lean_concrete_offset_mm"));
						}
						if (jobject_0?["ignore_wall_as_column_neck"] != null)
						{
							iYEPz3tWp3Y.IgnoreWallAsColumnNeck = jobject_0.Value<bool>("ignore_wall_as_column_neck");
						}
						if (jobject_0?["embedment_mm"] != null)
						{
							iYEPz3tWp3Y.ShopPileEmbedmentMm = Math.Max(50.0, Math.Min(500.0, jobject_0.Value<double>("embedment_mm")));
						}
						JObject jObject5 = jobject_0;
						object obj2;
						if (jObject5 != null)
						{
							JToken? jToken5 = jObject5["direction_mode"];
							obj2 = ((jToken5 == null) ? null : jToken5.Value<string>()?.Trim().ToLowerInvariant());
						}
						else
						{
							obj2 = null;
						}
						string text2 = (string)obj2;
						JObject jObject6 = jobject_0;
						int? num2;
						if (jObject6 == null)
						{
							num2 = null;
						}
						else
						{
							JToken? jToken6 = jObject6["edge_index"];
							num2 = ((jToken6 == null) ? ((int?)null) : jToken6.Value<int?>());
						}
						int? num3 = num2;
						JObject jObject7 = jobject_0;
						bool? flag6;
						if (jObject7 == null)
						{
							flag6 = null;
						}
						else
						{
							JToken? jToken7 = jObject7["is_perpendicular"];
							flag6 = ((jToken7 == null) ? ((bool?)null) : jToken7.Value<bool?>());
						}
						bool? flag7 = flag6;
						JObject jObject8 = jobject_0;
						double? num4;
						if (jObject8 == null)
						{
							num4 = null;
						}
						else
						{
							JToken? jToken8 = jObject8["angle_deg"];
							num4 = ((jToken8 == null) ? ((double?)null) : jToken8.Value<double?>());
						}
						double? num5 = num4;
						foreach (FoundationGroupModel item in pwmPzPNSLsA)
						{
							if (item?.Foundations != null)
							{
								foreach (FoundationItemModel foundation in item.Foundations)
								{
									if (foundation != null)
									{
										foundation.CoverTop = iYEPz3tWp3Y.CoverTop;
										foundation.CoverBottom = iYEPz3tWp3Y.CoverBottom;
										foundation.CoverSide = iYEPz3tWp3Y.CoverSide;
										if (jobject_0?["is_top_swap"] != null)
										{
											foundation.IsTopSwap = jobject_0.Value<bool>("is_top_swap");
										}
										if (jobject_0?["is_bottom_swap"] != null)
										{
											foundation.IsBottomSwap = jobject_0.Value<bool>("is_bottom_swap");
										}
										if (jobject_0?["lean_concrete_thickness_mm"] != null)
										{
											foundation.LeanConcreteThicknessMm = Math.Max(50.0, jobject_0.Value<double>("lean_concrete_thickness_mm"));
										}
										if (jobject_0?["top_elevation_m"] != null)
										{
											foundation.TopElevationMeters = jobject_0.Value<double>("top_elevation_m");
										}
										if (jobject_0?["embedment_mm"] != null && foundation.DetectedPiles != null)
										{
											double embedmentMm = Math.Max(50.0, Math.Min(500.0, jobject_0.Value<double>("embedment_mm")));
											foreach (FoundationPileInfo detectedPile in foundation.DetectedPiles)
											{
												if (detectedPile != null)
												{
													detectedPile.EmbedmentMm = embedmentMm;
												}
											}
										}
										if (!string.IsNullOrEmpty(text2))
										{
											switch (text2)
											{
											case "auto_longest":
												foundation.HasCustomDirection = false;
												foundation.IsPerpendicular = false;
												foundation.Bp0n2TKL1pN();
												break;
											default:
												if (text2 == "angle_deg" && num5.HasValue)
												{
													double num6 = num5.Value * Math.PI / 180.0;
													double num7 = Math.Cos(num6);
													double num8 = Math.Sin(num6);
													foundation.DirectionX = new XYZ(num7, num8, 0.0);
													foundation.DirectionY = new XYZ(0.0 - num8, num7, 0.0);
													foundation.HasCustomDirection = true;
													foundation.SelectedEdgeIndex = -1;
													foundation.IsPerpendicular = false;
												}
												break;
											case "edge_index":
												if (num3.HasValue)
												{
													foundation.HasCustomDirection = false;
													foundation.bTPn2xl2cEV(num3.Value);
													if (flag7.HasValue && foundation.IsPerpendicular != flag7.Value)
													{
														foundation.bTPn2xl2cEV(num3.Value);
													}
													break;
												}
												goto default;
											case "global_xy":
												foundation.Khjn2mK0Qob();
												break;
											}
										}
										else if (flag7.HasValue && foundation.SelectedEdgeIndex >= 0 && foundation.IsPerpendicular != flag7.Value)
										{
											foundation.bTPn2xl2cEV(foundation.SelectedEdgeIndex);
										}
										if (!string.IsNullOrWhiteSpace(foundation.Mark) && !Q0EPzRvu35X.Contains(foundation.Mark))
										{
											Q0EPzRvu35X.Add(foundation.Mark);
										}
									}
								}
							}
						}
						if (pwmPzPNSLsA.Count > 0)
						{
							iYEPz3tWp3Y.SelectedGroup = pwmPzPNSLsA[0];
						}
						iYEPz3tWp3Y.ojVsO99KuYk();
						iYEPz3tWp3Y.UrTsOD85BUY();
						iYEPz3tWp3Y.Y7SsuhtKKXb();
						iYEPz3tWp3Y.k8JsOvnBgVM();
						McpUiAutomationHelper.J7iClrhDxfR();
					}
				});
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
				handler.AppendLiteral("Đã cập nhật hình học & lớp bảo vệ cho ");
				handler.AppendFormatted(pwmPzPNSLsA.Count);
				handler.AppendLiteral(" nhóm móng (");
				handler.AppendFormatted(string.Join(", ", Q0EPzRvu35X));
				handler.AppendLiteral("):");
				stringBuilder3.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(38, 3, stringBuilder2);
				handler.AppendLiteral("• Cover (mm): Trên=");
				handler.AppendFormatted(iYEPz3tWp3Y.CoverTop, "0");
				handler.AppendLiteral(", Dưới=");
				handler.AppendFormatted(iYEPz3tWp3Y.CoverBottom, "0");
				handler.AppendLiteral(", Thành bên=");
				handler.AppendFormatted(iYEPz3tWp3Y.CoverSide, "0");
				stringBuilder4.AppendLine(ref handler);
				if (valueOrDefault)
				{
					stringBuilder.AppendLine("• Đã quét lại ngữ cảnh Cọc / Cổ cột / Giằng móng / Bê tông lót từ Revit.");
				}
				if (flag3 && win != null)
				{
					string text = ah5CmuULK9J(win, iYEPz3tWp3Y, string_);
					if (!string.IsNullOrEmpty(text))
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder5 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
						handler.AppendLiteral("[OUTPUT_IMAGE]: ");
						handler.AppendFormatted(text);
						stringBuilder5.AppendLine(ref handler);
						mcpToolResult_0.Data["preview_image_path"] = text;
						mcpToolResult_0.Data["preview_image"] = text;
					}
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["updated_groups"] = new JArray(pwmPzPNSLsA.Select((FoundationGroupModel g) => g.Name));
				mcpToolResult_0.Data["updated_marks"] = new JArray(Q0EPzRvu35X);
				mcpToolResult_0.Data["groups"] = urGCjHaQa7b(iYEPz3tWp3Y, pwmPzPNSLsA);
				mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
			}
			else
			{
				mcpToolResult_0.Error = string_2;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_foundation_v1_modify_geometry: " + ex.Message;
		}
		finally
		{
			if (bool_ && iYEPz3tWp3Y != null)
			{
				McpUiAutomationHelper.rORCl6dDccV(() =>
				{
					iYEPz3tWp3Y.Ulks72b85BH();
				});
			}
		}
	}

	[McpToolAttribute("revit_foundation_v1_quick_layout", "Module 3 (Tool Ve Thep Mong Coc V1): Bo tri nhanh toan bo lop thep dai mong (day X/Y, tren X/Y, gia cuong dau coc, dai hong ngang/dung, chan cho, lop giua, thep loi giat cap) hoac nap truc tiep tu ket qua tinh toan '.htpile' / 'HT-Analysis'. Mac dinh create_3d_rebar=false de kiem toan TCVN va xem Canvas Preview truoc khi ghi 3D.", "{\"type\":\"object\",\"properties\":{\"apply_scope\":{\"type\":\"string\",\"description\":\"'selected_or_current' (mac dinh), 'checked', 'all'\"},\"apply_to_all\":{\"type\":\"boolean\"},\"foundation_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"design_source\":{\"type\":\"string\",\"description\":\"Nguon thiet ke thuong nguon: 'htpile' hoac 'ht_analysis'\"},\"htpile_path\":{\"type\":\"string\",\"description\":\"Duong dan tep .htpile khi design_source='htpile'\"},\"bot_x\":{\"type\":\"string\",\"description\":\"Thep lop duoi phuong X, vi du 'D16a150' hoac 'none'\"},\"bot_y\":{\"type\":\"string\",\"description\":\"Thep lop duoi phuong Y, vi du 'D16a150'\"},\"top_x\":{\"type\":\"string\",\"description\":\"Thep lop tren phuong X, vi du 'D12a200' hoac 'none'\"},\"top_y\":{\"type\":\"string\",\"description\":\"Thep lop tren phuong Y, vi du 'D12a200'\"},\"bot_bend_mm\":{\"type\":\"number\",\"description\":\"Chieu dai be ke/moc thep lop duoi (mm), 0=tat be ke\"},\"top_bend_mm\":{\"type\":\"number\",\"description\":\"Chieu dai be ke/moc thep lop tren (mm)\"},\"cover_top_mm\":{\"type\":\"number\"},\"cover_bottom_mm\":{\"type\":\"number\"},\"cover_side_mm\":{\"type\":\"number\"},\"reinforce\":{\"type\":\"string\",\"description\":\"Thep gia cuong lop duoi, vi du 'D16a100' hoac 'none'\"},\"auto_pile_reinforce\":{\"type\":\"boolean\",\"description\":\"Tu dong sinh dai thep gia cuong qua vung dau coc\"},\"pile_reinforce_dia\":{\"type\":\"string\"},\"pile_reinforce_spacing_mm\":{\"type\":\"number\"},\"pile_reinforce_extend_mm\":{\"type\":\"number\"},\"side_h\":{\"type\":\"string\",\"description\":\"Dai bo hong ngang, vi du '3D12' hoac 'D12a200' hoac 'none'\"},\"side_h_bend_mm\":{\"type\":\"number\"},\"side_v\":{\"type\":\"string\",\"description\":\"Thep hong dung, vi du 'D12a200' hoac 'none'\"},\"side_v_bend_mm\":{\"type\":\"number\"},\"construction\":{\"type\":\"string\",\"description\":\"Thep chan cho / cau tao bien phap, vi du 'D12a1000'\"},\"construction_shape\":{\"type\":\"string\",\"description\":\"'U' | 'Ghế' | 'L' | 'Đai'\"},\"construction_bend_mm\":{\"type\":\"number\"},\"construction_width_mm\":{\"type\":\"number\"},\"other_construction\":{\"type\":\"string\",\"description\":\"Thep cau tao lop giua, vi du 'D12a200' hoac 'none'\"},\"other_const_layers\":{\"type\":\"integer\"},\"other_const_spacing_z\":{\"type\":\"string\"},\"core_rebar\":{\"type\":\"object\",\"description\":\"Cau hinh thep loi thang giat cap / neo vat day\"},\"create_3d_rebar\":{\"type\":\"boolean\",\"description\":\"Mac dinh false (chi cap nhat RAM + Canvas Preview). Dat true de tao Rebar 3D that trong Revit.\"},\"save_config\":{\"type\":\"boolean\",\"description\":\"Luu file .mbcfg theo Mark, mac dinh false\"},\"open_window\":{\"type\":\"boolean\",\"description\":\"Mac dinh true\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Mac dinh true\"},\"capture_target\":{\"type\":\"string\"}}}", RequiresTransaction = false)]
	public static void peACmI0EewB(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		FoundationSlabDetailingWindow win = null;
		FoundationSlabDetailingViewModel kXtPzG7arKX = null;
		bool bool_ = false;
		try
		{
			JObject jObject = jobject_0;
			bool? flag;
			if (jObject == null)
			{
				flag = null;
			}
			else
			{
				JToken? jToken = jObject["open_window"];
				flag = ((jToken == null) ? ((bool?)null) : new bool?(jToken.Value<bool>()));
			}
			bool bool_2 = flag ?? true;
			JObject jObject2 = jobject_0;
			bool? flag2;
			if (jObject2 == null)
			{
				flag2 = null;
			}
			else
			{
				JToken? jToken2 = jObject2["create_3d_rebar"];
				flag2 = ((jToken2 != null) ? new bool?(jToken2.Value<bool>()) : ((bool?)null));
			}
			bool? flag3 = flag2;
			bool valueOrDefault = flag3 == true;
			JObject jObject3 = jobject_0;
			bool? flag4;
			if (jObject3 == null)
			{
				flag4 = null;
			}
			else
			{
				JToken? jToken3 = jObject3["save_config"];
				flag4 = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
			}
			flag3 = flag4;
			bool valueOrDefault2 = flag3 == true;
			JObject jObject4 = jobject_0;
			bool? flag5;
			if (jObject4 != null)
			{
				JToken? jToken4 = jObject4["capture_preview"];
				flag5 = ((jToken4 == null) ? ((bool?)null) : new bool?(jToken4.Value<bool>()));
			}
			else
			{
				flag5 = null;
			}
			bool flag6 = flag5 ?? true;
			JObject jObject5 = jobject_0;
			object obj;
			if (jObject5 == null)
			{
				obj = null;
			}
			else
			{
				JToken? jToken5 = jObject5["capture_target"];
				obj = ((jToken5 != null) ? jToken5.Value<string>() : null);
			}
			string string_ = (string)obj;
			if (!iL1Cm5vSH8S(jobject_0, uiapplication_0, document_0, bool_2, bool_1: false, bool_2: false, out win, out kXtPzG7arKX, out List<FoundationGroupModel> UymPzwSkI6W, out bool_, out string string_2) || kXtPzG7arKX == null)
			{
				mcpToolResult_0.Error = string_2;
				return;
			}
			JObject jobject_1 = null;
			JObject jObject6 = jobject_0;
			object obj2;
			if (jObject6 == null)
			{
				obj2 = null;
			}
			else
			{
				JToken? jToken6 = jObject6["design_source"];
				if (jToken6 == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = jToken6.Value<string>();
					if (obj2 != null)
					{
						goto IL_0917;
					}
				}
			}
			obj2 = "";
			goto IL_0917;
			IL_01c2:
			object obj3;
			string kMVPzQhDHP8 = (string)obj3;
			JObject jObject7 = jobject_0;
			object obj4;
			if (jObject7 == null)
			{
				obj4 = null;
			}
			else
			{
				JToken? jToken7 = jObject7["bot_y"];
				if (jToken7 == null)
				{
					obj4 = null;
				}
				else
				{
					obj4 = jToken7.Value<string>();
					if (obj4 != null)
					{
						goto IL_01ef;
					}
				}
			}
			JObject jObject8 = jobject_0;
			if (jObject8 == null)
			{
				obj4 = null;
			}
			else
			{
				JToken? jToken8 = jObject8["y_bars"];
				obj4 = ((jToken8 == null) ? null : jToken8.Value<string>());
			}
			goto IL_01ef;
			IL_0917:
			string text = ((string)obj2).Trim().ToLowerInvariant();
			if (!string.IsNullOrEmpty(text) && kXtPzG7arKX.Model != null)
			{
				HashSet<string> hashSet = new HashSet<string>(from n in UymPzwSkI6W.Select((FoundationGroupModel g) =>
					{
						object obj14;
						if (g == null)
						{
							obj14 = null;
						}
						else
						{
							obj14 = g.Name;
							if (obj14 != null)
							{
								goto IL_0015;
							}
						}
						obj14 = "";
						goto IL_0015;
						IL_0015:
						return (string)obj14;
					})
					where !string.IsNullOrWhiteSpace(n)
					select n, StringComparer.OrdinalIgnoreCase);
				ICollection<string> filterMarks = ((hashSet.Count <= 0) ? null : hashSet);
				switch (text)
				{
				case "ht_analysis":
				case "htanalysis":
				case "fem":
				{
					if (!FoundationPileDesignImporter.cXNCmNVtLim(document_0, kXtPzG7arKX.Model, filterMarks, out jobject_1, out string string_4))
					{
						mcpToolResult_0.Error = (string.IsNullOrWhiteSpace(string_4) ? "Khong the nap thiet ke tu HT-Analysis." : string_4);
						return;
					}
					break;
				}
				case "htpile":
				case "tinhmongcoc":
				{
					JObject jObject9 = jobject_0;
					object obj5;
					if (jObject9 == null)
					{
						obj5 = null;
					}
					else
					{
						JToken? jToken9 = jObject9["htpile_path"];
						obj5 = ((jToken9 == null) ? null : jToken9.Value<string>());
					}
					string htpilePath = (string)obj5;
					if (!FoundationPileDesignImporter.jPDCmjsWUXb(document_0, kXtPzG7arKX.Model, htpilePath, filterMarks, out jobject_1, out string string_3))
					{
						mcpToolResult_0.Error = (string.IsNullOrWhiteSpace(string_3) ? "Khong the nap thiet ke tu tep .htpile." : string_3);
						return;
					}
					break;
				}
				}
			}
			JObject jObject10 = jobject_0;
			if (jObject10 == null)
			{
				obj3 = null;
			}
			else
			{
				JToken? jToken10 = jObject10["bot_x"];
				if (jToken10 == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = jToken10.Value<string>();
					if (obj3 != null)
					{
						goto IL_01c2;
					}
				}
			}
			JObject jObject11 = jobject_0;
			if (jObject11 != null)
			{
				JToken? jToken11 = jObject11["x_bars"];
				obj3 = ((jToken11 != null) ? jToken11.Value<string>() : null);
			}
			else
			{
				obj3 = null;
			}
			goto IL_01c2;
			IL_01ef:
			string jcsPz6GdqWc = (string)obj4;
			JObject jObject12 = jobject_0;
			object obj6;
			if (jObject12 == null)
			{
				obj6 = null;
			}
			else
			{
				JToken? jToken12 = jObject12["top_x"];
				obj6 = ((jToken12 == null) ? null : jToken12.Value<string>());
			}
			string oI3PzrlHyf5 = (string)obj6;
			JObject jObject13 = jobject_0;
			object obj7;
			if (jObject13 == null)
			{
				obj7 = null;
			}
			else
			{
				JToken? jToken13 = jObject13["top_y"];
				obj7 = ((jToken13 == null) ? null : jToken13.Value<string>());
			}
			string uDxPzXW2XZZ = (string)obj7;
			JObject jObject14 = jobject_0;
			object obj8;
			if (jObject14 == null)
			{
				obj8 = null;
			}
			else
			{
				JToken? jToken14 = jObject14["reinforce"];
				obj8 = ((jToken14 != null) ? jToken14.Value<string>() : null);
			}
			string xsLPz0Vtx5E = (string)obj8;
			JObject jObject15 = jobject_0;
			object obj9;
			if (jObject15 == null)
			{
				obj9 = null;
			}
			else
			{
				JToken? jToken15 = jObject15["side_h"];
				obj9 = ((jToken15 != null) ? jToken15.Value<string>() : null);
			}
			string PqtPz2hTxbr = (string)obj9;
			JObject jObject16 = jobject_0;
			object obj10;
			if (jObject16 != null)
			{
				JToken? jToken16 = jObject16["side_v"];
				obj10 = ((jToken16 == null) ? null : jToken16.Value<string>());
			}
			else
			{
				obj10 = null;
			}
			string kdnPzfUSgDv = (string)obj10;
			JObject jObject17 = jobject_0;
			object obj11;
			if (jObject17 == null)
			{
				obj11 = null;
			}
			else
			{
				JToken? jToken17 = jObject17["construction"];
				obj11 = ((jToken17 != null) ? jToken17.Value<string>() : null);
			}
			string lGtPzIP9Iq8 = (string)obj11;
			JObject jObject18 = jobject_0;
			object obj12;
			if (jObject18 != null)
			{
				JToken? jToken18 = jObject18["other_construction"];
				obj12 = ((jToken18 == null) ? null : jToken18.Value<string>());
			}
			else
			{
				obj12 = null;
			}
			string qelPzyNu9A1 = (string)obj12;
			JObject jObject19 = jobject_0;
			bool? flag7;
			if (jObject19 != null)
			{
				JToken? jToken19 = jObject19["auto_pile_reinforce"];
				flag7 = ((jToken19 == null) ? ((bool?)null) : new bool?(jToken19.Value<bool>()));
			}
			else
			{
				flag7 = null;
			}
			flag3 = flag7;
			bool ushPzS75K8b = flag3 == true;
			JObject jObject20 = jobject_0;
			object obj13;
			if (jObject20 == null)
			{
				obj13 = null;
			}
			else
			{
				JToken? jToken20 = jObject20["pile_reinforce_dia"];
				obj13 = ((jToken20 == null) ? null : jToken20.Value<string>());
			}
			string yPCPz8Ukg8P = (string)obj13;
			JObject jObject21 = jobject_0;
			double? num;
			if (jObject21 != null)
			{
				JToken? jToken21 = jObject21["pile_reinforce_spacing_mm"];
				num = ((jToken21 != null) ? jToken21.Value<double?>() : ((double?)null));
			}
			else
			{
				num = null;
			}
			double KNCPz5AyIIZ = num ?? 150.0;
			JObject jObject22 = jobject_0;
			double? num2;
			if (jObject22 == null)
			{
				num2 = null;
			}
			else
			{
				JToken? jToken22 = jObject22["pile_reinforce_extend_mm"];
				num2 = ((jToken22 == null) ? ((double?)null) : jToken22.Value<double?>());
			}
			double gjjPzuhMxyU = num2 ?? 250.0;
			int tg2PzW7g9N8 = 0;
			McpUiAutomationHelper.rORCl6dDccV(() =>
			{
				kXtPzG7arKX.SuppressAutoConfigLoad = true;
				if (kXtPzG7arKX.Model != null)
				{
					if (jobject_0?["cover_top_mm"] != null)
					{
						kXtPzG7arKX.CoverTop = Math.Max(15.0, jobject_0.Value<double>("cover_top_mm"));
					}
					if (jobject_0?["cover_bottom_mm"] != null)
					{
						kXtPzG7arKX.CoverBottom = Math.Max(20.0, jobject_0.Value<double>("cover_bottom_mm"));
					}
					if (jobject_0?["cover_side_mm"] != null)
					{
						kXtPzG7arKX.CoverSide = Math.Max(15.0, jobject_0.Value<double>("cover_side_mm"));
					}
					if (jobject_0?["cover"] != null && jobject_0?["cover_bottom_mm"] == null)
					{
						double num5 = Math.Max(15.0, jobject_0.Value<double>("cover"));
						kXtPzG7arKX.CoverBottom = num5;
						kXtPzG7arKX.CoverTop = Math.Min(num5, kXtPzG7arKX.CoverTop);
						kXtPzG7arKX.CoverSide = Math.Min(num5, kXtPzG7arKX.CoverSide);
					}
					List<string> barDiameters = kXtPzG7arKX.BarDiameters;
					foreach (FoundationGroupModel item in UymPzwSkI6W)
					{
						if (item != null)
						{
							int num6 = kXtPzG7arKX.Model.FoundationGroups.IndexOf(item);
							if (num6 >= 0)
							{
								FoundationBulkRebarViewModel foundationBulkRebarViewModel2 = QtUCmo7JWnR(item, barDiameters);
								foundationBulkRebarViewModel2.FoundationGroups.Clear();
								foundationBulkRebarViewModel2.FoundationGroups.Add(new FoundationSelectableItem
								{
									Name = item.Name,
									Index = num6,
									IsSelected = true
								});
								int int_;
								if (kMVPzQhDHP8 != null || jcsPz6GdqWc != null)
								{
									if (!bYKCjigZjNi(kMVPzQhDHP8) || (jcsPz6GdqWc != null && !bYKCjigZjNi(jcsPz6GdqWc)))
									{
										foundationBulkRebarViewModel2.ApplyBottom = true;
										if (!string.IsNullOrWhiteSpace(kMVPzQhDHP8) && !bYKCjigZjNi(kMVPzQhDHP8) && VctCm1JaWu3(kMVPzQhDHP8, out var string_5, out var double_, out int_))
										{
											foundationBulkRebarViewModel2.BottomXDiameter = McpUiAutomationHelper.D7oClOPmiUA(KEuCjeJhvpn(string_5, 16), barDiameters);
											if (double_ > 0.0)
											{
												foundationBulkRebarViewModel2.BottomXSpacing = double_;
											}
										}
										if (string.IsNullOrWhiteSpace(jcsPz6GdqWc) || bYKCjigZjNi(jcsPz6GdqWc) || !VctCm1JaWu3(jcsPz6GdqWc, out var string_6, out var double_2, out int_))
										{
											if (kMVPzQhDHP8 != null && jcsPz6GdqWc == null)
											{
												foundationBulkRebarViewModel2.BottomYDiameter = foundationBulkRebarViewModel2.BottomXDiameter;
												foundationBulkRebarViewModel2.BottomYSpacing = foundationBulkRebarViewModel2.BottomXSpacing;
											}
										}
										else
										{
											foundationBulkRebarViewModel2.BottomYDiameter = McpUiAutomationHelper.D7oClOPmiUA(KEuCjeJhvpn(string_6, 16), barDiameters);
											if (double_2 > 0.0)
											{
												foundationBulkRebarViewModel2.BottomYSpacing = double_2;
											}
										}
									}
									else
									{
										foundationBulkRebarViewModel2.ApplyBottom = false;
									}
								}
								if (jobject_0?["bot_bend_mm"] != null)
								{
									foundationBulkRebarViewModel2.BottomBendLength = Math.Max(0.0, jobject_0.Value<double>("bot_bend_mm"));
								}
								if (oI3PzrlHyf5 != null || uDxPzXW2XZZ != null)
								{
									if (!bYKCjigZjNi(oI3PzrlHyf5) || (uDxPzXW2XZZ != null && !bYKCjigZjNi(uDxPzXW2XZZ)))
									{
										foundationBulkRebarViewModel2.ApplyTop = true;
										if (!string.IsNullOrWhiteSpace(oI3PzrlHyf5) && !bYKCjigZjNi(oI3PzrlHyf5) && VctCm1JaWu3(oI3PzrlHyf5, out var string_7, out var double_3, out int_))
										{
											foundationBulkRebarViewModel2.TopXDiameter = McpUiAutomationHelper.D7oClOPmiUA(KEuCjeJhvpn(string_7, 14), barDiameters);
											if (double_3 > 0.0)
											{
												foundationBulkRebarViewModel2.TopXSpacing = double_3;
											}
										}
										if (string.IsNullOrWhiteSpace(uDxPzXW2XZZ) || bYKCjigZjNi(uDxPzXW2XZZ) || !VctCm1JaWu3(uDxPzXW2XZZ, out var string_8, out var double_4, out int_))
										{
											if (oI3PzrlHyf5 != null && uDxPzXW2XZZ == null)
											{
												foundationBulkRebarViewModel2.TopYDiameter = foundationBulkRebarViewModel2.TopXDiameter;
												foundationBulkRebarViewModel2.TopYSpacing = foundationBulkRebarViewModel2.TopXSpacing;
											}
										}
										else
										{
											foundationBulkRebarViewModel2.TopYDiameter = McpUiAutomationHelper.D7oClOPmiUA(KEuCjeJhvpn(string_8, 14), barDiameters);
											if (double_4 > 0.0)
											{
												foundationBulkRebarViewModel2.TopYSpacing = double_4;
											}
										}
									}
									else
									{
										foundationBulkRebarViewModel2.ApplyTop = false;
									}
								}
								if (jobject_0?["top_bend_mm"] != null)
								{
									foundationBulkRebarViewModel2.TopBendLength = Math.Max(0.0, jobject_0.Value<double>("top_bend_mm"));
								}
								if (xsLPz0Vtx5E != null)
								{
									if (!bYKCjigZjNi(xsLPz0Vtx5E))
									{
										if (VctCm1JaWu3(xsLPz0Vtx5E, out var string_9, out var double_5, out int_))
										{
											foundationBulkRebarViewModel2.ApplyReinforce = true;
											foundationBulkRebarViewModel2.ReinforceDiameter = McpUiAutomationHelper.D7oClOPmiUA(KEuCjeJhvpn(string_9, 16), barDiameters);
											if (double_5 > 0.0)
											{
												foundationBulkRebarViewModel2.ReinforceSpacing = double_5;
											}
										}
									}
									else
									{
										foundationBulkRebarViewModel2.ApplyReinforce = false;
									}
								}
								if (PqtPz2hTxbr != null)
								{
									if (!bYKCjigZjNi(PqtPz2hTxbr))
									{
										if (VctCm1JaWu3(PqtPz2hTxbr, out var string_10, out var double_6, out var int_2))
										{
											foundationBulkRebarViewModel2.ApplySideH = true;
											foundationBulkRebarViewModel2.SideHDiameter = McpUiAutomationHelper.D7oClOPmiUA(KEuCjeJhvpn(string_10, 12), barDiameters);
											if (int_2 <= 0)
											{
												if (!(double_6 <= 0.0))
												{
													double num7 = Math.Max(150.0, item.Thickness - kXtPzG7arKX.CoverTop - kXtPzG7arKX.CoverBottom);
													foundationBulkRebarViewModel2.SideHQuantity = Math.Max(1, (int)Math.Floor(num7 / double_6));
												}
											}
											else
											{
												foundationBulkRebarViewModel2.SideHQuantity = int_2;
											}
										}
									}
									else
									{
										foundationBulkRebarViewModel2.ApplySideH = false;
									}
								}
								if (jobject_0?["side_h_bend_mm"] != null)
								{
									foundationBulkRebarViewModel2.SideHBendLength = Math.Max(0.0, jobject_0.Value<double>("side_h_bend_mm"));
								}
								if (kdnPzfUSgDv != null)
								{
									string string_11;
									double double_7;
									if (bYKCjigZjNi(kdnPzfUSgDv))
									{
										foundationBulkRebarViewModel2.ApplySideV = false;
									}
									else if (VctCm1JaWu3(kdnPzfUSgDv, out string_11, out double_7, out int_))
									{
										foundationBulkRebarViewModel2.ApplySideV = true;
										foundationBulkRebarViewModel2.SideVDiameter = McpUiAutomationHelper.D7oClOPmiUA(KEuCjeJhvpn(string_11, 12), barDiameters);
										if (double_7 > 0.0)
										{
											foundationBulkRebarViewModel2.SideVSpacing = double_7;
										}
									}
								}
								if (jobject_0?["side_v_bend_mm"] != null)
								{
									foundationBulkRebarViewModel2.SideVBendLength = Math.Max(0.0, jobject_0.Value<double>("side_v_bend_mm"));
								}
								if (lGtPzIP9Iq8 != null)
								{
									if (!bYKCjigZjNi(lGtPzIP9Iq8))
									{
										if (VctCm1JaWu3(lGtPzIP9Iq8, out var string_12, out var double_8, out int_))
										{
											foundationBulkRebarViewModel2.ApplyConst = true;
											foundationBulkRebarViewModel2.ConstDiameter = McpUiAutomationHelper.D7oClOPmiUA(KEuCjeJhvpn(string_12, 12), barDiameters);
											if (double_8 > 0.0)
											{
												foundationBulkRebarViewModel2.ConstSpacing = double_8;
											}
										}
									}
									else
									{
										foundationBulkRebarViewModel2.ApplyConst = false;
									}
								}
								if (jobject_0?["construction_shape"] != null)
								{
									foundationBulkRebarViewModel2.ConstShape = jobject_0.Value<string>("construction_shape") ?? foundationBulkRebarViewModel2.ConstShape;
								}
								if (jobject_0?["construction_bend_mm"] != null)
								{
									foundationBulkRebarViewModel2.ConstBendLength = Math.Max(0.0, jobject_0.Value<double>("construction_bend_mm"));
								}
								if (qelPzyNu9A1 != null)
								{
									string string_13;
									double double_9;
									if (bYKCjigZjNi(qelPzyNu9A1))
									{
										foundationBulkRebarViewModel2.ApplyOtherConst = false;
									}
									else if (VctCm1JaWu3(qelPzyNu9A1, out string_13, out double_9, out int_))
									{
										foundationBulkRebarViewModel2.ApplyOtherConst = true;
										string otherConstDiameterY = (foundationBulkRebarViewModel2.OtherConstDiameterX = McpUiAutomationHelper.D7oClOPmiUA(KEuCjeJhvpn(string_13, 12), barDiameters));
										foundationBulkRebarViewModel2.OtherConstDiameterY = otherConstDiameterY;
										if (double_9 > 0.0)
										{
											foundationBulkRebarViewModel2.OtherConstSpacing = double_9;
										}
									}
								}
								kXtPzG7arKX.Xurs7OLu7Y7(foundationBulkRebarViewModel2);
								if (jobject_0?["construction_width_mm"] != null && item.ConstructionRebarList != null)
								{
									double width = Math.Max(100.0, jobject_0.Value<double>("construction_width_mm"));
									foreach (FoundationChairSetting constructionRebar in item.ConstructionRebarList)
									{
										if (constructionRebar != null)
										{
											constructionRebar.Width = width;
										}
									}
								}
								if (item.OtherConstructionRebarList != null && (jobject_0?["other_const_layers"] != null || jobject_0?["other_const_spacing_z"] != null))
								{
									foreach (FoundationMeshLayerSetting otherConstructionRebar in item.OtherConstructionRebarList)
									{
										if (otherConstructionRebar != null)
										{
											if (jobject_0?["other_const_layers"] != null)
											{
												otherConstructionRebar.LayerQuantity = Math.Max(1, jobject_0.Value<int>("other_const_layers"));
											}
											if (jobject_0?["other_const_spacing_z"] != null)
											{
												otherConstructionRebar.SpacingZ = jobject_0.Value<string>("other_const_spacing_z") ?? "400";
											}
										}
									}
								}
								if (jobject_0?["core_rebar"] is JObject object_ && item.CoreRebarSettings != null)
								{
									JpSCmk8cfVa(item.CoreRebarSettings, object_, barDiameters);
								}
								if (ushPzS75K8b)
								{
									FoundationItemModel foundationItemModel = item.Foundations?.FirstOrDefault();
									if (foundationItemModel != null)
									{
										tg2PzW7g9N8 += FoundationPileDesignImporter.jlPCmcFnVH5(foundationItemModel, item, yPCPz8Ukg8P, KNCPz5AyIIZ, gjjPzuhMxyU);
									}
								}
							}
						}
					}
					if (UymPzwSkI6W.Count > 0)
					{
						kXtPzG7arKX.SelectedGroup = UymPzwSkI6W[0];
						kXtPzG7arKX.U9fs77NIams(UymPzwSkI6W[0]);
					}
					zpECmp6bGGW(kXtPzG7arKX, UymPzwSkI6W);
					kXtPzG7arKX.ojVsO99KuYk();
					kXtPzG7arKX.UrTsOD85BUY();
					kXtPzG7arKX.Y7SsuhtKKXb();
					kXtPzG7arKX.k8JsOvnBgVM();
					McpUiAutomationHelper.J7iClrhDxfR();
				}
			});
			int num3 = 0;
			int num4 = 0;
			List<long> list = new List<long>();
			List<string> list2 = new List<string>();
			if (!valueOrDefault)
			{
				if (valueOrDefault2)
				{
					qwICmtZBIo9(kXtPzG7arKX, UymPzwSkI6W);
				}
			}
			else
			{
				List<(FoundationItemModel, FoundationGroupModel)> explicitTargets = lVOCmdr45o7(UymPzwSkI6W);
				(int, int, List<long>, List<string>) tuple = kXtPzG7arKX.iyTsOY8Ly6U(document_0, explicitTargets, valueOrDefault2);
				(num3, num4, _, _) = tuple;
				if (tuple.Item3 != null)
				{
					list.AddRange(tuple.Item3);
				}
				if (tuple.Item4 != null)
				{
					list2.AddRange(tuple.Item4);
				}
			}
			JObject jObject23 = gnACm7iirVF(kXtPzG7arKX, UymPzwSkI6W);
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(50, 2, stringBuilder2);
			handler.AppendLiteral("Đã bố trí cốt thép móng trên Tool V1 cho ");
			handler.AppendFormatted(UymPzwSkI6W.Count);
			handler.AppendLiteral(" nhóm (");
			handler.AppendFormatted(string.Join(", ", UymPzwSkI6W.Select((FoundationGroupModel g) => g.Name)));
			handler.AppendLiteral("):");
			stringBuilder3.AppendLine(ref handler);
			if (jobject_1 != null)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
				handler.AppendLiteral("• Đã nạp thiết kế thượng nguồn (");
				handler.AppendFormatted(text);
				handler.AppendLiteral(").");
				stringBuilder4.AppendLine(ref handler);
			}
			if (ushPzS75K8b)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(49, 1, stringBuilder2);
				handler.AppendLiteral("• Gia cường vùng đầu cọc: đã sinh/cập nhật ");
				handler.AppendFormatted(tg2PzW7g9N8);
				handler.AppendLiteral(" vùng.");
				stringBuilder5.AppendLine(ref handler);
			}
			if (!valueOrDefault)
			{
				stringBuilder.AppendLine("• Trạng thái 3D: Mới cập nhật trên RAM & Canvas V1 (create_3d_rebar = false).");
			}
			else
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(58, 2, stringBuilder2);
				handler.AppendLiteral("• Đã tạo cốt thép 3D Revit: ");
				handler.AppendFormatted(num3);
				handler.AppendLiteral(" phần tử Rebar trên ");
				handler.AppendFormatted(num4);
				handler.AppendLiteral(" đài móng.");
				stringBuilder6.AppendLine(ref handler);
			}
			foreach (string item2 in list2)
			{
				if (!string.IsNullOrWhiteSpace(item2))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder7 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(3, 1, stringBuilder2);
					handler.AppendLiteral("⚠\ufe0f ");
					handler.AppendFormatted(item2);
					stringBuilder7.AppendLine(ref handler);
				}
			}
			string value = jObject23.Value<string>("report_text") ?? "";
			if (!string.IsNullOrEmpty(value))
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendLine(value);
			}
			if (flag6 && win != null)
			{
				string text2 = ah5CmuULK9J(win, kXtPzG7arKX, string_);
				if (!string.IsNullOrEmpty(text2))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder8 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
					handler.AppendLiteral("[OUTPUT_IMAGE]: ");
					handler.AppendFormatted(text2);
					stringBuilder8.AppendLine(ref handler);
					mcpToolResult_0.Data["preview_image_path"] = text2;
					mcpToolResult_0.Data["preview_image"] = text2;
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["create_3d_rebar"] = valueOrDefault;
			mcpToolResult_0.Data["created_3d_rebar_count"] = num3;
			mcpToolResult_0.Data["processed_foundations"] = num4;
			mcpToolResult_0.Data["created_rebar_ids"] = new JArray(list);
			mcpToolResult_0.Data["pile_reinforce_zones"] = tg2PzW7g9N8;
			if (jobject_1 != null)
			{
				mcpToolResult_0.Data["design_bridge"] = jobject_1;
			}
			mcpToolResult_0.Data["groups"] = urGCjHaQa7b(kXtPzG7arKX, UymPzwSkI6W);
			mcpToolResult_0.Data["audit"] = jObject23;
			mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_foundation_v1_quick_layout: " + ex.Message;
		}
		finally
		{
			if (bool_ && kXtPzG7arKX != null)
			{
				McpUiAutomationHelper.rORCl6dDccV(() =>
				{
					kXtPzG7arKX.Ulks72b85BH();
				});
			}
		}
	}

	[McpToolAttribute("revit_foundation_v1_detail_layers", "Module 4 (Tool Ve Thep Mong Coc V1): Tinh chinh chi tiet tung lop thep (Top/Bottom/BottomReinforce/SideHorizontal/SideVertical/Construction/OtherConstruction/Core/ColumnDowel), moc/ke trong-ngoai (BendLength/BendLengthInner), phan vung vat day (WingQuantity/DeepQuantity), SpacingZ, thep cho co cot hoac sao chep cau hinh tu nhom khac.", "{\"type\":\"object\",\"properties\":{\"apply_scope\":{\"type\":\"string\",\"description\":\"'selected_or_current' (mac dinh), 'checked', 'all'\"},\"apply_to_all\":{\"type\":\"boolean\"},\"foundation_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"copy_from_mark\":{\"type\":\"string\",\"description\":\"Sao chep toan bo cau hinh 7 lop thep & CoreSettings tu nhom mong co Mark nay sang target_marks/marks\"},\"target_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach Mark mong dich khi sao chep\"},\"layer\":{\"type\":\"string\",\"description\":\"'Top' | 'Bottom' | 'BottomReinforce' | 'SideHorizontal' | 'SideVertical' | 'Construction' | 'OtherConstruction' | 'Core' | 'ColumnDowel'\"},\"direction\":{\"type\":\"string\",\"description\":\"'X' | 'Y' | 'All'\"},\"is_enabled\":{\"type\":\"boolean\"},\"diameter\":{\"type\":\"string\"},\"spacing_mm\":{\"type\":\"number\"},\"quantity\":{\"type\":\"integer\"},\"wing_quantity\":{\"type\":\"integer\"},\"deep_quantity\":{\"type\":\"integer\"},\"bend_enabled\":{\"type\":\"boolean\"},\"bend_length_mm\":{\"type\":\"number\"},\"bend_length_inner_mm\":{\"type\":\"number\"},\"start_offset_mm\":{\"type\":\"number\"},\"end_offset_mm\":{\"type\":\"number\"},\"shape_type\":{\"type\":\"string\",\"description\":\"'U' | 'Hat' cho SideVertical hoac 'U' | 'Ghe' | 'L' | 'Dai' cho Construction\"},\"layer_quantity\":{\"type\":\"integer\"},\"wing_layer_quantity\":{\"type\":\"integer\"},\"deep_layer_quantity\":{\"type\":\"integer\"},\"spacing_z\":{\"type\":\"string\"},\"layers\":{\"type\":\"array\",\"description\":\"Danh sach cac thao tac chinh nhieu lop cung luc\",\"items\":{\"type\":\"object\"}},\"column_dowel_dia\":{\"type\":\"string\"},\"column_dowel_count_x\":{\"type\":\"integer\"},\"column_dowel_count_y\":{\"type\":\"integer\"},\"column_stirrup_dia\":{\"type\":\"string\"},\"column_stirrup_spacing_mm\":{\"type\":\"number\"},\"create_3d_rebar\":{\"type\":\"boolean\",\"description\":\"Mac dinh false\"},\"save_config\":{\"type\":\"boolean\",\"description\":\"Mac dinh false\"},\"open_window\":{\"type\":\"boolean\",\"description\":\"Mac dinh true\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Mac dinh true\"},\"capture_target\":{\"type\":\"string\"}}}", RequiresTransaction = false)]
	public static void ippCmybGPOZ(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		FoundationSlabDetailingWindow win = null;
		FoundationSlabDetailingViewModel pI3PzOMO9wf = null;
		bool bool_ = false;
		try
		{
			JObject jObject = jobject_0;
			bool? flag;
			if (jObject == null)
			{
				flag = null;
			}
			else
			{
				JToken? jToken = jObject["open_window"];
				flag = ((jToken == null) ? ((bool?)null) : new bool?(jToken.Value<bool>()));
			}
			bool bool_2 = flag ?? true;
			JObject jObject2 = jobject_0;
			bool? flag2;
			if (jObject2 == null)
			{
				flag2 = null;
			}
			else
			{
				JToken? jToken2 = jObject2["create_3d_rebar"];
				flag2 = ((jToken2 != null) ? new bool?(jToken2.Value<bool>()) : ((bool?)null));
			}
			bool? flag3 = flag2;
			bool valueOrDefault = flag3 == true;
			JObject jObject3 = jobject_0;
			bool? flag4;
			if (jObject3 != null)
			{
				JToken? jToken3 = jObject3["save_config"];
				flag4 = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
			}
			else
			{
				flag4 = null;
			}
			flag3 = flag4;
			bool valueOrDefault2 = flag3 == true;
			JObject jObject4 = jobject_0;
			bool? flag5;
			if (jObject4 == null)
			{
				flag5 = null;
			}
			else
			{
				JToken? jToken4 = jObject4["capture_preview"];
				flag5 = ((jToken4 != null) ? new bool?(jToken4.Value<bool>()) : ((bool?)null));
			}
			bool flag6 = flag5 ?? true;
			JObject jObject5 = jobject_0;
			object obj;
			if (jObject5 == null)
			{
				obj = null;
			}
			else
			{
				JToken? jToken5 = jObject5["capture_target"];
				obj = ((jToken5 != null) ? jToken5.Value<string>() : null);
			}
			string string_ = (string)obj;
			JObject jObject6 = ((jobject_0 != null) ? ((JObject)jobject_0.DeepClone()) : new JObject());
			if (jObject6["target_marks"] != null && jObject6["marks"] == null)
			{
				jObject6["marks"] = jObject6["target_marks"];
			}
			if (!iL1Cm5vSH8S(jObject6, uiapplication_0, document_0, bool_2, bool_1: false, bool_2: false, out win, out pI3PzOMO9wf, out List<FoundationGroupModel> FJwPzanXITK, out bool_, out string string_2) || pI3PzOMO9wf == null)
			{
				mcpToolResult_0.Error = string_2;
				return;
			}
			JObject jObject7 = jobject_0;
			object obj2;
			if (jObject7 == null)
			{
				obj2 = null;
			}
			else
			{
				JToken? jToken6 = jObject7["copy_from_mark"];
				obj2 = ((jToken6 == null) ? null : jToken6.Value<string>());
			}
			string oNHPzg9LZOI = (string)obj2;
			McpUiAutomationHelper.rORCl6dDccV(() =>
			{
				pI3PzOMO9wf.SuppressAutoConfigLoad = true;
				if (pI3PzOMO9wf.Model != null)
				{
					if (!string.IsNullOrWhiteSpace(oNHPzg9LZOI))
					{
						FoundationGroupModel foundationGroupModel2 = SVRCmE3kDAu(pI3PzOMO9wf.Model.FoundationGroups, oNHPzg9LZOI);
						if (foundationGroupModel2 != null)
						{
							foreach (FoundationGroupModel item2 in FJwPzanXITK)
							{
								if (item2 != null && item2 != foundationGroupModel2)
								{
									kKdCmYF587h(foundationGroupModel2, item2);
								}
							}
						}
					}
					List<JObject> list2 = new List<JObject>();
					if (jobject_0?["layers"] is JArray jArray)
					{
						foreach (JToken item3 in jArray)
						{
							if (item3 is JObject item)
							{
								list2.Add(item);
							}
						}
					}
					else
					{
						JObject jObject9 = jobject_0;
						object value3;
						if (jObject9 == null)
						{
							value3 = null;
						}
						else
						{
							JToken? jToken7 = jObject9["layer"];
							value3 = ((jToken7 != null) ? jToken7.Value<string>() : null);
						}
						if (!string.IsNullOrWhiteSpace((string?)value3))
						{
							list2.Add(jobject_0);
						}
					}
					List<string> barDiameters = pI3PzOMO9wf.BarDiameters;
					foreach (FoundationGroupModel item4 in FJwPzanXITK)
					{
						if (item4 != null)
						{
							foreach (JObject item5 in list2)
							{
								c40CmAq4UFV(item4, item5, barDiameters);
							}
							if ((jobject_0?["column_dowel_dia"] != null || jobject_0?["column_dowel_count_x"] != null || jobject_0?["column_dowel_count_y"] != null || jobject_0?["column_stirrup_dia"] != null || jobject_0?["column_stirrup_spacing_mm"] != null) && item4.Foundations != null)
							{
								foreach (FoundationItemModel foundation in item4.Foundations)
								{
									if (foundation != null)
									{
										if (jobject_0?["column_dowel_dia"] != null)
										{
											foundation.ColumnDowelDiameter = iduCjMGOXhv(jobject_0.Value<string>("column_dowel_dia"), barDiameters, foundation.ColumnDowelDiameter);
										}
										if (jobject_0?["column_dowel_count_x"] != null)
										{
											foundation.ColumnDowelCountX = Math.Max(2, jobject_0.Value<int>("column_dowel_count_x"));
										}
										if (jobject_0?["column_dowel_count_y"] != null)
										{
											foundation.ColumnDowelCountY = Math.Max(2, jobject_0.Value<int>("column_dowel_count_y"));
										}
										if (jobject_0?["column_stirrup_dia"] != null)
										{
											foundation.ColumnStirrupDiameter = iduCjMGOXhv(jobject_0.Value<string>("column_stirrup_dia"), barDiameters, foundation.ColumnStirrupDiameter);
										}
										if (jobject_0?["column_stirrup_spacing_mm"] != null)
										{
											foundation.ColumnStirrupSpacing = Math.Max(50.0, jobject_0.Value<double>("column_stirrup_spacing_mm"));
										}
									}
								}
							}
						}
					}
					if (FJwPzanXITK.Count > 0)
					{
						pI3PzOMO9wf.SelectedGroup = FJwPzanXITK[0];
						pI3PzOMO9wf.U9fs77NIams(FJwPzanXITK[0]);
					}
					pI3PzOMO9wf.ojVsO99KuYk();
					pI3PzOMO9wf.UrTsOD85BUY();
					pI3PzOMO9wf.Y7SsuhtKKXb();
					pI3PzOMO9wf.k8JsOvnBgVM();
					McpUiAutomationHelper.J7iClrhDxfR();
				}
			});
			int num = 0;
			int value = 0;
			List<long> list = new List<long>();
			if (valueOrDefault)
			{
				(int, int, List<long>, List<string>) tuple = pI3PzOMO9wf.iyTsOY8Ly6U(document_0, lVOCmdr45o7(FJwPzanXITK), valueOrDefault2);
				(num, value, _, _) = tuple;
				if (tuple.Item3 != null)
				{
					list.AddRange(tuple.Item3);
				}
			}
			else if (valueOrDefault2)
			{
				qwICmtZBIo9(pI3PzOMO9wf, FJwPzanXITK);
			}
			JObject jObject8 = gnACm7iirVF(pI3PzOMO9wf, FJwPzanXITK);
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(50, 2, stringBuilder2);
			handler.AppendLiteral("Đã tinh chỉnh chi tiết cốt thép cho ");
			handler.AppendFormatted(FJwPzanXITK.Count);
			handler.AppendLiteral(" nhóm móng (");
			handler.AppendFormatted(string.Join(", ", FJwPzanXITK.Select((FoundationGroupModel g) => g.Name)));
			handler.AppendLiteral(").");
			stringBuilder3.AppendLine(ref handler);
			if (valueOrDefault)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(55, 2, stringBuilder2);
				handler.AppendLiteral("• Đã cập nhật thép 3D Revit: ");
				handler.AppendFormatted(num);
				handler.AppendLiteral(" phần tử Rebar trên ");
				handler.AppendFormatted(value);
				handler.AppendLiteral(" móng.");
				stringBuilder4.AppendLine(ref handler);
			}
			string value2 = jObject8.Value<string>("report_text") ?? "";
			if (!string.IsNullOrEmpty(value2))
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendLine(value2);
			}
			if (flag6 && win != null)
			{
				string text = ah5CmuULK9J(win, pI3PzOMO9wf, string_);
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
					handler.AppendLiteral("[OUTPUT_IMAGE]: ");
					handler.AppendFormatted(text);
					stringBuilder5.AppendLine(ref handler);
					mcpToolResult_0.Data["preview_image_path"] = text;
					mcpToolResult_0.Data["preview_image"] = text;
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["create_3d_rebar"] = valueOrDefault;
			mcpToolResult_0.Data["created_3d_rebar_count"] = num;
			mcpToolResult_0.Data["created_rebar_ids"] = new JArray(list);
			mcpToolResult_0.Data["groups"] = urGCjHaQa7b(pI3PzOMO9wf, FJwPzanXITK);
			mcpToolResult_0.Data["audit"] = jObject8;
			mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_foundation_v1_detail_layers: " + ex.Message;
		}
		finally
		{
			if (bool_ && pI3PzOMO9wf != null)
			{
				McpUiAutomationHelper.rORCl6dDccV(() =>
				{
					pI3PzOMO9wf.Ulks72b85BH();
				});
			}
		}
	}

	[McpToolAttribute("revit_foundation_v1_manage_3d_rebar", "Module 5 (Tool Ve Thep Mong Coc V1): Tao hoac xoa cot thep 3D Revit cho cac dai mong muc tieu, luu/nap cau hinh .mbcfg theo Mark, quan ly mau .mbtpl va chup anh Canvas 2D/3D (plan, section_x, section_y, 3d, window).", "{\"type\":\"object\",\"properties\":{\"action\":{\"type\":\"string\",\"description\":\"'create_3d' (mac dinh), 'delete_3d', 'save_config', 'load_config', 'apply_template', 'save_template', 'list_templates', 'capture_preview'\"},\"apply_scope\":{\"type\":\"string\",\"description\":\"'selected_or_current', 'checked', 'all'\"},\"apply_to_all\":{\"type\":\"boolean\"},\"foundation_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"save_config\":{\"type\":\"boolean\",\"description\":\"Co luu file .mbcfg sau khi tao 3D hay khong, mac dinh false\"},\"template_name\":{\"type\":\"string\",\"description\":\"Ten mau .mbtpl khi apply_template hoac save_template\"},\"config_folder_path\":{\"type\":\"string\",\"description\":\"Thu muc luu/nap file .mbcfg tuy chon\"},\"step\":{\"type\":\"integer\",\"description\":\"Buoc UI 1..3\"},\"capture_target\":{\"type\":\"string\",\"description\":\"'plan' | 'section_x' | 'section_y' | '3d' | 'window'\"},\"open_window\":{\"type\":\"boolean\",\"description\":\"Mac dinh true\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG Canvas gui vao Chat\"}}}", RequiresTransaction = false)]
	public static void Q4LCmStr95B(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		FoundationSlabDetailingWindow win = null;
		FoundationSlabDetailingViewModel WydPzkygBpX = null;
		bool bool_ = false;
		try
		{
			JObject jObject = jobject_0;
			object obj;
			if (jObject != null)
			{
				JToken? jToken = jObject["action"];
				if (jToken != null)
				{
					obj = jToken.Value<string>();
					if (obj != null)
					{
						goto IL_0052;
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
			obj = "create_3d";
			goto IL_0052;
			IL_0052:
			string text = ((string)obj).Trim().ToLowerInvariant();
			JObject jObject2 = jobject_0;
			bool? flag;
			if (jObject2 == null)
			{
				flag = null;
			}
			else
			{
				JToken? jToken2 = jObject2["open_window"];
				flag = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
			}
			bool bool_2 = flag ?? true;
			JObject jObject3 = jobject_0;
			bool? flag2;
			if (jObject3 != null)
			{
				JToken? jToken3 = jObject3["save_config"];
				flag2 = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
			}
			else
			{
				flag2 = null;
			}
			bool? flag3 = flag2;
			bool valueOrDefault = flag3 == true;
			JObject jObject4 = jobject_0;
			bool? flag4;
			if (jObject4 == null)
			{
				flag4 = null;
			}
			else
			{
				JToken? jToken4 = jObject4["capture_preview"];
				flag4 = ((jToken4 != null) ? new bool?(jToken4.Value<bool>()) : ((bool?)null));
			}
			bool flag5 = flag4 ?? (text == "capture_preview");
			JObject jObject5 = jobject_0;
			object obj2;
			if (jObject5 != null)
			{
				JToken? jToken5 = jObject5["capture_target"];
				obj2 = ((jToken5 != null) ? jToken5.Value<string>() : null);
			}
			else
			{
				obj2 = null;
			}
			string text2 = (string)obj2;
			if (!(text == "list_templates"))
			{
				bool bool_3 = text == "load_config";
				if (!iL1Cm5vSH8S(jobject_0, uiapplication_0, document_0, bool_2, bool_1: false, bool_3, out win, out WydPzkygBpX, out List<FoundationGroupModel> VyIPzYqdupV, out bool_, out string string_) || WydPzkygBpX == null)
				{
					mcpToolResult_0.Error = string_;
					return;
				}
				JObject jObject6 = jobject_0;
				object obj3;
				if (jObject6 == null)
				{
					obj3 = null;
				}
				else
				{
					JToken? jToken6 = jObject6["config_folder_path"];
					obj3 = ((jToken6 != null) ? jToken6.Value<string>() : null);
				}
				string tBlPzFj6AfI = (string)obj3;
				if (!string.IsNullOrWhiteSpace(tBlPzFj6AfI))
				{
					McpUiAutomationHelper.rORCl6dDccV(() =>
					{
						WydPzkygBpX.SuppressAutoConfigLoad = true;
						WydPzkygBpX.ConfigFolderPath = tBlPzFj6AfI;
					});
				}
				StringBuilder stringBuilder = new StringBuilder();
				switch (text)
				{
				case "save_config":
				{
					int num4 = qwICmtZBIo9(WydPzkygBpX, VyIPzYqdupV);
					mcpToolResult_0.Data["saved_count"] = num4;
					mcpToolResult_0.Data["config_folder"] = WydPzkygBpX.ConfigFolderPath ?? "";
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder9 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(37, 2, stringBuilder2);
					handler.AppendLiteral("Đã lưu ");
					handler.AppendFormatted(num4);
					handler.AppendLiteral(" cấu hình .mbcfg vào thư mục: ");
					handler.AppendFormatted(WydPzkygBpX.ConfigFolderPath);
					stringBuilder9.AppendLine(ref handler);
					goto IL_022a;
				}
				case "apply_template":
				{
					JObject jObject8 = jobject_0;
					object obj5;
					if (jObject8 != null)
					{
						JToken? jToken8 = jObject8["template_name"];
						obj5 = ((jToken8 == null) ? null : jToken8.Value<string>());
					}
					else
					{
						obj5 = null;
					}
					string text4 = (string)obj5;
					if (!string.IsNullOrWhiteSpace(text4))
					{
						FoundationSlabConfigData lN1RVnqbhjG = FoundationSlabConfigStorage.jXdijzMsgd1(text4);
						if (lN1RVnqbhjG != null)
						{
							McpUiAutomationHelper.rORCl6dDccV(() =>
							{
								WydPzkygBpX.SuppressAutoConfigLoad = true;
								foreach (FoundationGroupModel item in VyIPzYqdupV)
								{
									if (item != null)
									{
										WydPzkygBpX.MjcsuDmiLE0(lN1RVnqbhjG, item);
									}
								}
								if (VyIPzYqdupV.Count > 0)
								{
									WydPzkygBpX.U9fs77NIams(VyIPzYqdupV[0]);
								}
								WydPzkygBpX.ojVsO99KuYk();
								WydPzkygBpX.Y7SsuhtKKXb();
								WydPzkygBpX.k8JsOvnBgVM();
							});
							mcpToolResult_0.Data["template_name"] = text4;
							StringBuilder stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder10 = stringBuilder2;
							StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(33, 2, stringBuilder2);
							handler.AppendLiteral("Đã áp dụng mẫu '");
							handler.AppendFormatted(text4);
							handler.AppendLiteral("' cho ");
							handler.AppendFormatted(VyIPzYqdupV.Count);
							handler.AppendLiteral(" nhóm móng.");
							stringBuilder10.AppendLine(ref handler);
							goto IL_022a;
						}
						mcpToolResult_0.Error = "Khong tim thay mau '" + text4 + "'.";
						break;
					}
					mcpToolResult_0.Error = "Thieu ten mau template_name khi apply_template.";
					break;
				}
				case "load_config":
				{
					int xBWPztcJsTx = 0;
					McpUiAutomationHelper.rORCl6dDccV(() =>
					{
						WydPzkygBpX.SuppressAutoConfigLoad = true;
						string string_2 = (string.IsNullOrWhiteSpace(WydPzkygBpX.ConfigFolderPath) ? FoundationSlabConfigStorage.RR8ij4GSjuL() : WydPzkygBpX.ConfigFolderPath);
						foreach (FoundationGroupModel item2 in VyIPzYqdupV)
						{
							FoundationItemModel foundationItemModel = item2?.Foundations?.FirstOrDefault();
							if (item2 != null && foundationItemModel != null && !string.IsNullOrWhiteSpace(foundationItemModel.Mark))
							{
								FoundationSlabConfigData foundationSlabConfigData = FoundationSlabConfigStorage.E0EijkdGODB(string_2, foundationItemModel.Mark);
								if (foundationSlabConfigData != null)
								{
									WydPzkygBpX.MjcsuDmiLE0(foundationSlabConfigData, item2);
									xBWPztcJsTx++;
								}
							}
						}
						if (VyIPzYqdupV.Count > 0)
						{
							WydPzkygBpX.U9fs77NIams(VyIPzYqdupV[0]);
						}
						WydPzkygBpX.ojVsO99KuYk();
						WydPzkygBpX.Y7SsuhtKKXb();
						WydPzkygBpX.k8JsOvnBgVM();
					});
					mcpToolResult_0.Data["loaded_count"] = xBWPztcJsTx;
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(51, 1, stringBuilder2);
					handler.AppendLiteral("Đã nạp ");
					handler.AppendFormatted(xBWPztcJsTx);
					handler.AppendLiteral(" cấu hình .mbcfg cho các nhóm móng mục tiêu.");
					stringBuilder5.AppendLine(ref handler);
					goto IL_022a;
				}
				case "save_template":
				{
					JObject jObject7 = jobject_0;
					object obj4;
					if (jObject7 != null)
					{
						JToken? jToken7 = jObject7["template_name"];
						obj4 = ((jToken7 == null) ? null : jToken7.Value<string>());
					}
					else
					{
						obj4 = null;
					}
					string text3 = (string)obj4;
					if (string.IsNullOrWhiteSpace(text3))
					{
						text3 = $"MauMong_{DateTime.Now:yyyyMMdd_HHmm}";
					}
					FoundationGroupModel foundationGroupModel2 = VyIPzYqdupV.FirstOrDefault() ?? WydPzkygBpX.SelectedGroup;
					if (foundationGroupModel2 == null)
					{
						mcpToolResult_0.Error = "Khong co nhom mong nao de luu mau.";
						break;
					}
					FoundationSlabConfigData foundationSlabConfigData_ = SqdCmz50pkL(WydPzkygBpX, foundationGroupModel2, text3);
					FoundationSlabConfigStorage.cidijtY7i1U(text3, foundationSlabConfigData_);
					McpUiAutomationHelper.rORCl6dDccV(() =>
					{
						WydPzkygBpX.qFUsuCnuvax();
					});
					mcpToolResult_0.Data["template_name"] = text3;
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder8 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder2);
					handler.AppendLiteral("Đã lưu mẫu cốt thép móng '");
					handler.AppendFormatted(text3);
					handler.AppendLiteral("' (.mbtpl).");
					stringBuilder8.AppendLine(ref handler);
					goto IL_022a;
				}
				case "delete_3d":
				{
					List<Element> list = W68CjVhB8Yl(VyIPzYqdupV);
					int num = AuoCjnQhTMu(document_0, list);
					using (Transaction transaction = new Transaction(document_0, "Xoa thep 3D mong coc"))
					{
						transaction.Start();
						FoundationSlabDetailingViewModel.SkcsOM6mJjW(document_0, list);
						transaction.Commit();
					}
					int num2 = AuoCjnQhTMu(document_0, list);
					int num3 = Math.Max(0, num - num2);
					mcpToolResult_0.Data["deleted_rebar_count"] = num3;
					mcpToolResult_0.Data["host_count"] = list.Count;
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(55, 2, stringBuilder2);
					handler.AppendLiteral("Đã xóa ");
					handler.AppendFormatted(num3);
					handler.AppendLiteral(" phần tử cốt thép 3D trên ");
					handler.AppendFormatted(list.Count);
					handler.AppendLiteral(" đài móng trong Revit.");
					stringBuilder4.AppendLine(ref handler);
					goto IL_022a;
				}
				case "create_3d":
				{
					List<(FoundationItemModel, FoundationGroupModel)> explicitTargets = lVOCmdr45o7(VyIPzYqdupV);
					(int, int, List<long>, List<string>) tuple = WydPzkygBpX.iyTsOY8Ly6U(document_0, explicitTargets, valueOrDefault);
					mcpToolResult_0.Data["created_3d_rebar_count"] = tuple.Item1;
					mcpToolResult_0.Data["processed_foundations"] = tuple.Item2;
					mcpToolResult_0.Data["created_rebar_ids"] = new JArray(tuple.Item3 ?? new List<long>());
					mcpToolResult_0.Data["warnings"] = new JArray(tuple.Item4 ?? new List<string>());
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(51, 2, stringBuilder2);
					handler.AppendLiteral("Đã tạo thành công ");
					handler.AppendFormatted(tuple.Item1);
					handler.AppendLiteral(" phần tử Rebar 3D trên ");
					handler.AppendFormatted(tuple.Item2);
					handler.AppendLiteral(" đài móng.");
					stringBuilder6.AppendLine(ref handler);
					if (tuple.Item4 != null)
					{
						foreach (string item3 in tuple.Item4)
						{
							if (!string.IsNullOrWhiteSpace(item3))
							{
								stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder7 = stringBuilder2;
								handler = new StringBuilder.AppendInterpolatedStringHandler(3, 1, stringBuilder2);
								handler.AppendLiteral("⚠\ufe0f ");
								handler.AppendFormatted(item3);
								stringBuilder7.AppendLine(ref handler);
							}
						}
					}
					goto IL_022a;
				}
				case "capture_preview":
				{
					McpUiAutomationHelper.rORCl6dDccV(() =>
					{
						zCHCm42n1nD(jobject_0, WydPzkygBpX);
						WydPzkygBpX.k8JsOvnBgVM();
					});
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder2);
					handler.AppendLiteral("Đã cập nhật & kết xuất hình ảnh xem trước (");
					handler.AppendFormatted(text2 ?? "plan");
					handler.AppendLiteral(").");
					stringBuilder3.AppendLine(ref handler);
					goto IL_022a;
				}
				default:
					{
						mcpToolResult_0.Error = "Action '" + text + "' khong hop le.";
						break;
					}
					IL_022a:
					if (flag5 && win != null)
					{
						string text5 = ah5CmuULK9J(win, WydPzkygBpX, text2);
						if (!string.IsNullOrEmpty(text5))
						{
							StringBuilder stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder11 = stringBuilder2;
							StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
							handler.AppendLiteral("[OUTPUT_IMAGE]: ");
							handler.AppendFormatted(text5);
							stringBuilder11.AppendLine(ref handler);
							mcpToolResult_0.Data["preview_image_path"] = text5;
							mcpToolResult_0.Data["preview_image"] = text5;
						}
					}
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data["action"] = text;
					mcpToolResult_0.Data["groups"] = urGCjHaQa7b(WydPzkygBpX, VyIPzYqdupV);
					mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
					break;
				}
			}
			else
			{
				List<string> list2 = FoundationSlabConfigStorage.gGyijpEeylE();
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["templates"] = new JArray(list2);
				mcpToolResult_0.Data["message"] = ((list2.Count > 0) ? $"Danh sách {list2.Count} mẫu thép móng (.mbtpl): {string.Join(", ", list2)}" : "Chưa có mẫu thép móng (.mbtpl) nào.");
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_foundation_v1_manage_3d_rebar: " + ex.Message;
		}
		finally
		{
			if (bool_ && WydPzkygBpX != null)
			{
				McpUiAutomationHelper.rORCl6dDccV(() =>
				{
					WydPzkygBpX.Ulks72b85BH();
				});
			}
		}
	}

	[McpToolAttribute("revit_foundation_v1_export_shop_drawing", "Module 6 (Tool Ve Thep Mong Coc V1): Xuat ho so ban ve mong hoan chinh gom 6 che do ('mode'): 'revit_3d_sheets' (Mac dinh: tao Thep 3D + MBCT + MCN + Dan Sheet Revit), 'drafting_view' (Tao Revit Drafting View 2D), 'revit_sheet' (Xuat Drafting View + Bang thong ke dan Sheet Revit), 'autocad_dwg' (Xuat AutoCAD .dwg/.lsp chuan Iso_HT.dwg), 'excel' (Xuat Excel .xlsx thong ke thep mong vao Chat), hoac 'hybrid' (Revit 3D Sheets + AutoCAD DWG + Excel). Kem bao cao tham dinh TCVN 5574:2018.", "{\"type\":\"object\",\"properties\":{\"mode\":{\"type\":\"string\",\"description\":\"'revit_3d_sheets' (mac dinh), 'drafting_view', 'revit_sheet', 'autocad_dwg', 'excel', 'hybrid', 'preview_canvas'\"},\"apply_scope\":{\"type\":\"string\",\"description\":\"'selected_or_current', 'checked', 'all'\"},\"apply_to_all\":{\"type\":\"boolean\",\"description\":\"Xuat tat ca dai mong, mac dinh true neu khong loc marks\"},\"export_all\":{\"type\":\"boolean\"},\"foundation_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"drawing_scale\":{\"type\":\"integer\",\"description\":\"Ty le ban ve (20, 25, 30, 40, 50), mac dinh giu nguyen hoac 25\"},\"auto_fit_scale\":{\"type\":\"boolean\"},\"use_title_block\":{\"type\":\"boolean\"},\"title_block_name\":{\"type\":\"string\"},\"drafting_view_template\":{\"type\":\"string\"},\"include_schedule\":{\"type\":\"boolean\",\"description\":\"Xuat kem bang thong ke thep, mac dinh true\"},\"lean_concrete_offset_mm\":{\"type\":\"number\"},\"pile_embedment_mm\":{\"type\":\"number\"},\"ignore_wall_as_column_neck\":{\"type\":\"boolean\"},\"plan_bottom_config\":{\"type\":\"string\"},\"plan_top_config\":{\"type\":\"string\"},\"section_config\":{\"type\":\"string\"},\"output_file_path\":{\"type\":\"string\",\"description\":\"Duong dan file .xlsx khi mode='excel' hoac file .dwg khi mode='autocad_dwg'\"},\"open_window\":{\"type\":\"boolean\",\"description\":\"Mac dinh true\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Mac dinh false (true khi preview_canvas)\"},\"capture_target\":{\"type\":\"string\"}}}", RequiresTransaction = false)]
	public static void zTbCmWopZS0(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		FoundationSlabDetailingWindow win = null;
		FoundationSlabDetailingViewModel bV0RVU3gcBR = null;
		bool bool_ = false;
		try
		{
			JObject jObject = jobject_0;
			object obj;
			if (jObject == null)
			{
				obj = null;
			}
			else
			{
				JToken? jToken = jObject["mode"];
				if (jToken != null)
				{
					obj = jToken.Value<string>();
					if (obj != null)
					{
						goto IL_003f;
					}
				}
				else
				{
					obj = null;
				}
			}
			obj = "revit_3d_sheets";
			goto IL_003f;
			IL_0564:
			StringBuilder stringBuilder;
			string value;
			stringBuilder.AppendLine(value);
			List<string> list;
			foreach (string item in list)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
				handler.AppendLiteral("• Sheet ");
				handler.AppendFormatted(item);
				stringBuilder3.AppendLine(ref handler);
			}
			goto IL_0248;
			IL_0559:
			object obj2;
			value = "Đã xuất Revit Drafting View 2D: " + (string?)obj2 + ".";
			goto IL_0564;
			IL_0248:
			List<FoundationGroupModel> fkrRVC6nqGx;
			JObject jObject2 = gnACm7iirVF(bV0RVU3gcBR, fkrRVC6nqGx);
			string value2 = jObject2.Value<string>("report_text") ?? "";
			if (!string.IsNullOrEmpty(value2))
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendLine(value2);
			}
			bool flag;
			string text2;
			string vY5RVeVeGnF;
			if (flag && win != null)
			{
				string text = ah5CmuULK9J(win, bV0RVU3gcBR, text2 ?? ((!(vY5RVeVeGnF == "preview_canvas")) ? null : "plan"));
				if (!string.IsNullOrEmpty(text))
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
					handler.AppendLiteral("[OUTPUT_IMAGE]: ");
					handler.AppendFormatted(text);
					stringBuilder4.AppendLine(ref handler);
					mcpToolResult_0.Data["preview_image_path"] = text;
					mcpToolResult_0.Data["preview_image"] = text;
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["mode"] = vY5RVeVeGnF;
			mcpToolResult_0.Data["audit"] = jObject2;
			mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
			return;
			IL_003f:
			string text3 = ((string)obj).Trim().ToLowerInvariant();
			vY5RVeVeGnF = wlnCjC6omgT(text3);
			JObject jObject3 = jobject_0;
			bool? flag2;
			if (jObject3 != null)
			{
				JToken? jToken2 = jObject3["open_window"];
				flag2 = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
			}
			else
			{
				flag2 = null;
			}
			bool bool_2 = flag2 ?? true;
			JObject jObject4 = jobject_0;
			bool? flag3;
			if (jObject4 != null)
			{
				JToken? jToken3 = jObject4["capture_preview"];
				flag3 = ((jToken3 != null) ? new bool?(jToken3.Value<bool>()) : ((bool?)null));
			}
			else
			{
				flag3 = null;
			}
			flag = flag3 ?? (vY5RVeVeGnF == "preview_canvas");
			JObject jObject5 = jobject_0;
			object obj3;
			if (jObject5 == null)
			{
				obj3 = null;
			}
			else
			{
				JToken? jToken4 = jObject5["capture_target"];
				obj3 = ((jToken4 == null) ? null : jToken4.Value<string>());
			}
			text2 = (string)obj3;
			if (!iL1Cm5vSH8S(jobject_0, uiapplication_0, document_0, bool_2, bool_1: false, bool_2: false, out win, out bV0RVU3gcBR, out fkrRVC6nqGx, out bool_, out string string_) || bV0RVU3gcBR == null)
			{
				mcpToolResult_0.Error = string_;
				return;
			}
			bool flag4 = jobject_0?["marks"] is JArray { Count: >0 } || jobject_0?["foundation_marks"] is JArray { Count: >0 } || (jobject_0?["foundation_ids"] is JArray jArray3 && jArray3.Count > 0);
			JObject jObject6 = jobject_0;
			bool? flag5;
			if (jObject6 != null)
			{
				JToken? jToken5 = jObject6["export_all"];
				flag5 = ((jToken5 != null) ? new bool?(jToken5.Value<bool>()) : ((bool?)null));
			}
			else
			{
				flag5 = null;
			}
			bool? flag6 = flag5;
			bool num;
			if (flag6.HasValue)
			{
				num = flag6 == true;
			}
			else
			{
				JObject jObject7 = jobject_0;
				bool? flag7;
				if (jObject7 == null)
				{
					flag7 = null;
				}
				else
				{
					JToken? jToken6 = jObject7["apply_to_all"];
					flag7 = ((jToken6 == null) ? ((bool?)null) : new bool?(jToken6.Value<bool>()));
				}
				bool? flag8 = flag7;
				if (flag8.HasValue)
				{
					num = flag8 == true;
				}
				else
				{
					JObject jObject8 = jobject_0;
					object a;
					if (jObject8 != null)
					{
						JToken? jToken7 = jObject8["apply_scope"];
						a = ((jToken7 != null) ? jToken7.Value<string>() : null);
					}
					else
					{
						a = null;
					}
					num = string.Equals((string?)a, "all", StringComparison.OrdinalIgnoreCase) || fkrRVC6nqGx.Count > 1 || !flag4;
				}
			}
			bool FrQRVi43K5C = num;
			McpUiAutomationHelper.rORCl6dDccV(() =>
			{
				bV0RVU3gcBR.SuppressAutoConfigLoad = true;
				if (jobject_0?["drawing_scale"] != null)
				{
					bV0RVU3gcBR.SelectedDrawingScale = Math.Max(10, jobject_0.Value<int>("drawing_scale"));
				}
				if (jobject_0?["auto_fit_scale"] != null)
				{
					bV0RVU3gcBR.AutoFitDrawingScale = jobject_0.Value<bool>("auto_fit_scale");
				}
				if (jobject_0?["use_title_block"] != null)
				{
					bV0RVU3gcBR.IsUseRevitTitleBlock = jobject_0.Value<bool>("use_title_block");
				}
				if (jobject_0?["title_block_name"] != null)
				{
					c8CCjs7HwPd(bV0RVU3gcBR, jobject_0.Value<string>("title_block_name"));
				}
				if (jobject_0?["drafting_view_template"] != null)
				{
					bV0RVU3gcBR.SelectedDraftingViewTemplate = jobject_0.Value<string>("drafting_view_template") ?? "<Không gán>";
				}
				if (jobject_0?["include_schedule"] != null)
				{
					bV0RVU3gcBR.ShowShopScheduleTable = jobject_0.Value<bool>("include_schedule");
				}
				if (jobject_0?["lean_concrete_offset_mm"] != null)
				{
					bV0RVU3gcBR.LeanConcreteOffsetMm = Math.Max(0.0, jobject_0.Value<double>("lean_concrete_offset_mm"));
				}
				if (jobject_0?["pile_embedment_mm"] != null)
				{
					bV0RVU3gcBR.ShopPileEmbedmentMm = Math.Max(50.0, Math.Min(500.0, jobject_0.Value<double>("pile_embedment_mm")));
				}
				if (jobject_0?["ignore_wall_as_column_neck"] != null)
				{
					bV0RVU3gcBR.IgnoreWallAsColumnNeck = jobject_0.Value<bool>("ignore_wall_as_column_neck");
				}
				if (jobject_0?["plan_bottom_config"] != null)
				{
					bV0RVU3gcBR.RevitPlanBottomConfigName = jobject_0.Value<string>("plan_bottom_config") ?? "Default";
				}
				if (jobject_0?["plan_top_config"] != null)
				{
					bV0RVU3gcBR.RevitPlanTopConfigName = jobject_0.Value<string>("plan_top_config") ?? "Default";
				}
				if (jobject_0?["section_config"] != null)
				{
					bV0RVU3gcBR.RevitSectionConfigName = jobject_0.Value<string>("section_config") ?? "Default";
				}
				if (fkrRVC6nqGx.Count > 0)
				{
					bV0RVU3gcBR.SelectedGroup = fkrRVC6nqGx[0];
					bV0RVU3gcBR.U9fs77NIams(fkrRVC6nqGx[0]);
				}
				zpECmp6bGGW(bV0RVU3gcBR, fkrRVC6nqGx);
				bV0RVU3gcBR.IsExportAllFoundations = FrQRVi43K5C;
				if (vY5RVeVeGnF == "preview_canvas")
				{
					bV0RVU3gcBR.Xxcs5waw2Jw(2);
				}
				else if (vY5RVeVeGnF == "excel")
				{
					bV0RVU3gcBR.Xxcs5waw2Jw(3);
				}
				bV0RVU3gcBR.Y7SsuhtKKXb();
				bV0RVU3gcBR.k8JsOvnBgVM();
				McpUiAutomationHelper.J7iClrhDxfR();
			});
			stringBuilder = new StringBuilder();
			JObject jObject9 = jobject_0;
			object obj4;
			if (jObject9 == null)
			{
				obj4 = null;
			}
			else
			{
				JToken? jToken8 = jObject9["output_file_path"];
				obj4 = ((jToken8 != null) ? jToken8.Value<string>() : null);
			}
			string text4 = (string)obj4;
			if (vY5RVeVeGnF == "preview_canvas")
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(62, 2, stringBuilder2);
				handler.AppendLiteral("Đã dựng bản vẽ triển khai 2D trên Canvas V1 cho ");
				handler.AppendFormatted(fkrRVC6nqGx.Count);
				handler.AppendLiteral(" nhóm móng (");
				handler.AppendFormatted(string.Join(", ", fkrRVC6nqGx.Select((FoundationGroupModel g) => g.Name)));
				handler.AppendLiteral(").");
				stringBuilder5.AppendLine(ref handler);
			}
			else if (!(vY5RVeVeGnF == "revit_3d_sheets"))
			{
				if (vY5RVeVeGnF == "drafting_view" || vY5RVeVeGnF == "revit_sheet")
				{
					bool flag9 = vY5RVeVeGnF == "drafting_view";
					(ViewDrafting, List<ViewSheet>, List<string>) tuple = bV0RVU3gcBR.N9Qs7iC6u8M(uiapplication_0, flag9, FrQRVi43K5C);
					list = (tuple.Item2 ?? new List<ViewSheet>()).Select((ViewSheet s) => s.SheetNumber + " (" + s.Name + ")").ToList();
					if (tuple.Item1 != null)
					{
						mcpToolResult_0.Data["drafting_view_id"] = tuple.Item1.Id.HRlnAakAwKx();
						mcpToolResult_0.Data["drafting_view_name"] = tuple.Item1.Name;
					}
					mcpToolResult_0.Data["created_sheet_count"] = list.Count;
					mcpToolResult_0.Data["created_sheets"] = new JArray(list);
					mcpToolResult_0.Data["warnings"] = new JArray(tuple.Item3 ?? new List<string>());
					if (flag9)
					{
						var (viewDrafting, _, _) = tuple;
						if (viewDrafting != null)
						{
							obj2 = viewDrafting.Name;
							if (obj2 != null)
							{
								goto IL_0559;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = "(không tạo được)";
						goto IL_0559;
					}
					value = $"Đã xuất Drafting View 2D + Bảng thống kê sang {list.Count} Sheet Revit:";
					goto IL_0564;
				}
				if (vY5RVeVeGnF == "autocad_dwg")
				{
					(bool, string, string, int, List<string>, string) tuple3 = bV0RVU3gcBR.UT3s1IJZ7w5(uiapplication_0, FrQRVi43K5C, text4);
					if (!tuple3.Item1)
					{
						mcpToolResult_0.Error = (string.IsNullOrWhiteSpace(tuple3.Item6) ? "Loi xuat ban ve AutoCAD mong." : tuple3.Item6);
						return;
					}
					mcpToolResult_0.Data["lsp_path"] = tuple3.Item2 ?? "";
					mcpToolResult_0.Data["dwg_path"] = tuple3.Item3 ?? "";
					mcpToolResult_0.Data["exported_entity_count"] = tuple3.Item4;
					mcpToolResult_0.Data["overflow_marks"] = new JArray(tuple3.Item5 ?? new List<string>());
					string text5 = ((string.IsNullOrEmpty(tuple3.Item3) || !File.Exists(tuple3.Item3)) ? (tuple3.Item2 ?? "") : tuple3.Item3);
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(64, 1, stringBuilder2);
					handler.AppendLiteral("Đã xuất bản vẽ triển khai móng chuẩn Iso_HT.dwg (");
					handler.AppendFormatted(tuple3.Item4);
					handler.AppendLiteral(" đối tượng 2D).");
					stringBuilder6.AppendLine(ref handler);
					if (!string.IsNullOrEmpty(text5) && File.Exists(text5))
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder7 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
						handler.AppendLiteral("[OUTPUT_FILE]: ");
						handler.AppendFormatted(text5);
						stringBuilder7.AppendLine(ref handler);
					}
				}
				else if (vY5RVeVeGnF == "excel")
				{
					string text6 = oYSCmOQjjUq(bV0RVU3gcBR, text4);
					if (string.IsNullOrEmpty(text6))
					{
						mcpToolResult_0.Error = "Khong co du lieu cot thep mong de xuat Excel.";
						return;
					}
					mcpToolResult_0.Data["excel_path"] = text6;
					mcpToolResult_0.Data["total_weight_kg"] = Math.Round(bV0RVU3gcBR.TotalFoundationRebarWeightKg, 2);
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder8 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(80, 1, stringBuilder2);
					handler.AppendLiteral("Đã xuất Bảng Thống Kê Cốt Thép Móng ra file Excel (Tổng KL nhóm đang chọn: ");
					handler.AppendFormatted(bV0RVU3gcBR.TotalFoundationRebarWeightKg, "0.00");
					handler.AppendLiteral(" kg):");
					stringBuilder8.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder9 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
					handler.AppendLiteral("[OUTPUT_FILE]: ");
					handler.AppendFormatted(text6);
					stringBuilder9.AppendLine(ref handler);
				}
				else
				{
					if (!(vY5RVeVeGnF == "hybrid"))
					{
						mcpToolResult_0.Error = "Mode '" + text3 + "' khong hop le. Dung: 'revit_3d_sheets', 'drafting_view', 'revit_sheet', 'autocad_dwg', 'excel', 'hybrid', 'preview_canvas'.";
						return;
					}
					(List<ViewSheet>, List<View>, List<string>, List<string>) tuple4 = bV0RVU3gcBR.ljrs1NWaSFk(uiapplication_0, FrQRVi43K5C);
					(bool, string, string, int, List<string>, string) tuple5 = bV0RVU3gcBR.UT3s1IJZ7w5(uiapplication_0, FrQRVi43K5C, text4);
					string text7 = (bV0RVU3gcBR.ShowShopScheduleTable ? oYSCmOQjjUq(bV0RVU3gcBR) : null);
					List<string> list2 = (tuple4.Item1 ?? new List<ViewSheet>()).Select((ViewSheet s) => s.SheetNumber + " (" + s.Name + ")").ToList();
					mcpToolResult_0.Data["created_sheet_count"] = list2.Count;
					mcpToolResult_0.Data["created_sheets"] = new JArray(list2);
					mcpToolResult_0.Data["lsp_path"] = tuple5.Item2 ?? "";
					mcpToolResult_0.Data["dwg_path"] = tuple5.Item3 ?? "";
					mcpToolResult_0.Data["excel_path"] = text7 ?? "";
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder10 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(65, 1, stringBuilder2);
					handler.AppendLiteral("Đã thực hiện xuất đồng bộ Hybrid (Revit 3D + AutoCAD Iso_HT.dwg");
					handler.AppendFormatted(string.IsNullOrEmpty(text7) ? "" : " + Excel");
					handler.AppendLiteral("):");
					stringBuilder10.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder11 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(23, 2, stringBuilder2);
					handler.AppendLiteral("• Revit: ");
					handler.AppendFormatted(tuple4.Item2?.Count ?? 0);
					handler.AppendLiteral(" View, ");
					handler.AppendFormatted(list2.Count);
					handler.AppendLiteral(" Sheet.");
					stringBuilder11.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder12 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(28, 2, stringBuilder2);
					handler.AppendLiteral("• AutoCAD: ");
					handler.AppendFormatted(tuple5.Item4);
					handler.AppendLiteral(" đối tượng 2D (");
					handler.AppendFormatted((!string.IsNullOrEmpty(tuple5.Item3)) ? tuple5.Item3 : tuple5.Item2);
					handler.AppendLiteral(").");
					stringBuilder12.AppendLine(ref handler);
					if (!string.IsNullOrEmpty(text7) && File.Exists(text7))
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder13 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
						handler.AppendLiteral("[OUTPUT_FILE]: ");
						handler.AppendFormatted(text7);
						stringBuilder13.AppendLine(ref handler);
					}
					else if (!string.IsNullOrEmpty(tuple5.Item3) && File.Exists(tuple5.Item3))
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder14 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
						handler.AppendLiteral("[OUTPUT_FILE]: ");
						handler.AppendFormatted(tuple5.Item3);
						stringBuilder14.AppendLine(ref handler);
					}
				}
			}
			else
			{
				(List<ViewSheet>, List<View>, List<string>, List<string>) tuple6 = bV0RVU3gcBR.ljrs1NWaSFk(uiapplication_0, FrQRVi43K5C);
				List<string> list3 = (tuple6.Item1 ?? new List<ViewSheet>()).Select((ViewSheet s) => s.SheetNumber + " (" + s.Name + ")").ToList();
				List<string> list4 = (tuple6.Item2 ?? new List<View>()).Select((View v) => v.Name).ToList();
				mcpToolResult_0.Data["created_sheet_count"] = list3.Count;
				mcpToolResult_0.Data["created_sheets"] = new JArray(list3);
				mcpToolResult_0.Data["created_view_count"] = list4.Count;
				mcpToolResult_0.Data["created_views"] = new JArray(list4);
				mcpToolResult_0.Data["overflow_sheets"] = new JArray(tuple6.Item3 ?? new List<string>());
				mcpToolResult_0.Data["warnings"] = new JArray(tuple6.Item4 ?? new List<string>());
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder15 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(72, 2, stringBuilder2);
				handler.AppendLiteral("Đã tạo thép 3D Revit & dựng ");
				handler.AppendFormatted(list4.Count);
				handler.AppendLiteral(" View chi tiết (MBCT + MCN), dàn lên ");
				handler.AppendFormatted(list3.Count);
				handler.AppendLiteral(" Sheet:");
				stringBuilder15.AppendLine(ref handler);
				foreach (string item2 in list3)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder16 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
					handler.AppendLiteral("• Sheet ");
					handler.AppendFormatted(item2);
					stringBuilder16.AppendLine(ref handler);
				}
				if (tuple6.Item4 != null)
				{
					foreach (string item3 in tuple6.Item4)
					{
						if (!string.IsNullOrWhiteSpace(item3))
						{
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder17 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(3, 1, stringBuilder2);
							handler.AppendLiteral("⚠\ufe0f ");
							handler.AppendFormatted(item3);
							stringBuilder17.AppendLine(ref handler);
						}
					}
				}
			}
			goto IL_0248;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_foundation_v1_export_shop_drawing: " + ex.Message;
		}
		finally
		{
			if (bool_ && bV0RVU3gcBR != null)
			{
				McpUiAutomationHelper.rORCl6dDccV(() =>
				{
					bV0RVU3gcBR.Ulks72b85BH();
				});
			}
		}
	}

	public static void mBxCm8lhk5I(JToken jtoken_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		JObject jObject = ((jtoken_0 == null) ? new JObject() : ((JObject)jtoken_0.DeepClone()));
		if (jObject["x_bars"] != null && jObject["bot_x"] == null)
		{
			jObject["bot_x"] = jObject["x_bars"];
		}
		if (jObject["y_bars"] != null && jObject["bot_y"] == null)
		{
			jObject["bot_y"] = jObject["y_bars"];
		}
		if (jObject["cover"] != null && jObject["cover_bottom_mm"] == null)
		{
			jObject["cover_bottom_mm"] = jObject["cover"];
		}
		if (jObject["cover"] != null && jObject["cover_side_mm"] == null)
		{
			jObject["cover_side_mm"] = jObject["cover"];
		}
		if (jObject["element_ids"] != null && jObject["foundation_ids"] == null)
		{
			jObject["foundation_ids"] = jObject["element_ids"];
		}
		if (jObject["create_3d_rebar"] == null)
		{
			jObject["create_3d_rebar"] = true;
		}
		if (jObject["capture_preview"] == null)
		{
			jObject["capture_preview"] = true;
		}
		peACmI0EewB(jObject, uiapplication_0, document_0, mcpToolResult_0);
	}

	internal static bool iL1Cm5vSH8S(JObject? p, UIApplication uiapplication_0, Document document_0, bool bool_0, bool bool_1, bool bool_2, out FoundationSlabDetailingWindow? win, out FoundationSlabDetailingViewModel? vm, out List<FoundationGroupModel> list_0, out bool bool_3, out string string_0)
	{
		win = null;
		vm = null;
		list_0 = new List<FoundationGroupModel>();
		bool_3 = false;
		string_0 = string.Empty;
		if (uiapplication_0?.ActiveUIDocument == null || document_0 == null)
		{
			string_0 = "Khong co tai lieu Revit dang mo.";
			return false;
		}
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		FoundationSlabDetailingWindow gpcRVx0bj0o = McpUiAutomationHelper.caEClXO7P4U<FoundationSlabDetailingWindow>();
		if (gpcRVx0bj0o != null && !bool_1)
		{
			FoundationSlabDetailingViewModel n9yRVRlB7TE = McpUiAutomationHelper.TaGClwl7JjL(() => gpcRVx0bj0o.DataContext as FoundationSlabDetailingViewModel);
			if (n9yRVRlB7TE?.Model?.FoundationGroups != null && n9yRVRlB7TE.Model.FoundationGroups.Count > 0)
			{
				List<FoundationGroupModel> IZDRVJIOnm3 = HuUCmKFyFMx(p, n9yRVRlB7TE, n9yRVRlB7TE.Model);
				if (IZDRVJIOnm3.Count > 0)
				{
					McpUiAutomationHelper.rORCl6dDccV(() =>
					{
						n9yRVRlB7TE.SuppressAutoConfigLoad = !bool_2;
						if (!gpcRVx0bj0o.IsVisible & bool_0)
						{
							gpcRVx0bj0o.Show();
						}
						n9yRVRlB7TE.SelectedGroup = IZDRVJIOnm3[0];
					});
					win = gpcRVx0bj0o;
					vm = n9yRVRlB7TE;
					list_0 = IZDRVJIOnm3;
					bool_3 = false;
					return true;
				}
			}
		}
		List<Element> list = fSbCmqLyVq1(p, activeUIDocument, document_0);
		if (list.Count != 0)
		{
			FoundationSlabModel TW8RVTNYfoo = CoreFoundationDetailingCommand.kqnUPD2WWRr(document_0, list);
			if (TW8RVTNYfoo != null && TW8RVTNYfoo.FoundationGroups != null && TW8RVTNYfoo.FoundationGroups.Count != 0)
			{
				FoundationSlabDetailingWindow Id2RV3pSMIv = gpcRVx0bj0o;
				FoundationSlabDetailingViewModel ShTRVNMl4O4 = null;
				McpUiAutomationHelper.rORCl6dDccV(() =>
				{
					ShTRVNMl4O4 = new FoundationSlabDetailingViewModel(document_0, TW8RVTNYfoo, bool_41: true, bool_2);
					ShTRVNMl4O4.SuppressAutoConfigLoad = !bool_2;
					if (bool_0 || Id2RV3pSMIv != null)
					{
						if (Id2RV3pSMIv != null)
						{
							Id2RV3pSMIv.DataContext = ShTRVNMl4O4;
							if (!Id2RV3pSMIv.IsVisible)
							{
								Id2RV3pSMIv.Show();
							}
						}
						else
						{
							Id2RV3pSMIv = new FoundationSlabDetailingWindow
							{
								Title = "HT Structural - Bố trí thép Móng Đài Cọc",
								DataContext = ShTRVNMl4O4
							};
							WindowOwnerHelper.SetRevitOwner(Id2RV3pSMIv, uiapplication_0);
							Id2RV3pSMIv.Show();
						}
						McpUiAutomationHelper.J7iClrhDxfR();
					}
				});
				if (ShTRVNMl4O4 == null)
				{
					string_0 = "Khong the khoi tao FoundationSlabDetailingViewModel.";
					return false;
				}
				win = Id2RV3pSMIv;
				vm = ShTRVNMl4O4;
				bool_3 = Id2RV3pSMIv == null;
				list_0 = HuUCmKFyFMx(p, ShTRVNMl4O4, TW8RVTNYfoo);
				if (list_0.Count == 0 && TW8RVTNYfoo.FoundationGroups.Count > 0)
				{
					list_0.Add(ShTRVNMl4O4.SelectedGroup ?? TW8RVTNYfoo.FoundationGroups[0]);
				}
				if (list_0.Count > 0)
				{
					FoundationGroupModel iKBRVv446Ri = list_0[0];
					McpUiAutomationHelper.rORCl6dDccV(() =>
					{
						ShTRVNMl4O4.SelectedGroup = iKBRVv446Ri;
					});
				}
				return true;
			}
			string_0 = "Khong the phan tich hinh hoc dai mong va coc tu Revit.";
			return false;
		}
		string_0 = "Khong tim thay dai mong ket cau nao trong lua chon hoac mo hinh Revit.";
		return false;
	}

	internal static string? ah5CmuULK9J(FoundationSlabDetailingWindow? foundationSlabDetailingWindow_0, FoundationSlabDetailingViewModel? foundationSlabDetailingViewModel_0, string? string_0 = null)
	{
		if (foundationSlabDetailingWindow_0 != null)
		{
			return McpUiAutomationHelper.TaGClwl7JjL(() =>
			{
				string text = (string_0 ?? string.Empty).Trim().ToLowerInvariant();
				string text2 = null;
				switch (text)
				{
				case "section_x":
				case "secx":
				case "mc1":
					if (foundationSlabDetailingViewModel_0 != null)
					{
						foundationSlabDetailingViewModel_0.Xxcs5waw2Jw(1);
					}
					McpUiAutomationHelper.eZpClSf3RCv(foundationSlabDetailingWindow_0, "_activeView", "SecX");
					McpUiAutomationHelper.P3SCl2S5AqM(foundationSlabDetailingWindow_0, typeof(FoundationSlabDetailingWindow), "UpdateViewModeVisibility");
					text2 = "SectionXViewPanel";
					break;
				case "section_y":
				case "secy":
				case "mc2":
					if (foundationSlabDetailingViewModel_0 != null)
					{
						foundationSlabDetailingViewModel_0.Xxcs5waw2Jw(1);
					}
					McpUiAutomationHelper.eZpClSf3RCv(foundationSlabDetailingWindow_0, "_activeView", "SecY");
					McpUiAutomationHelper.P3SCl2S5AqM(foundationSlabDetailingWindow_0, typeof(FoundationSlabDetailingWindow), "UpdateViewModeVisibility");
					text2 = "SectionYViewPanel";
					break;
				case "window":
					text2 = null;
					break;
				case "3d":
				case "preview3d":
					if (foundationSlabDetailingViewModel_0 != null)
					{
						foundationSlabDetailingViewModel_0.Xxcs5waw2Jw(1);
					}
					McpUiAutomationHelper.eZpClSf3RCv(foundationSlabDetailingWindow_0, "_activeView", "3D");
					McpUiAutomationHelper.P3SCl2S5AqM(foundationSlabDetailingWindow_0, typeof(FoundationSlabDetailingWindow), "UpdateViewModeVisibility");
					text2 = "Preview3DViewPanel";
					break;
				default:
					if (foundationSlabDetailingViewModel_0 == null || !foundationSlabDetailingViewModel_0.IsScheduleManagerMode)
					{
						string text3 = McpUiAutomationHelper.kGCClfegoaH(foundationSlabDetailingWindow_0, "_activeView", "Plan");
						if (foundationSlabDetailingViewModel_0 != null && foundationSlabDetailingViewModel_0.IsShopDrawingMode)
						{
							text3 = "Plan";
						}
						text2 = text3 switch
						{
							"3D" => "Preview3DViewPanel", 
							"SecX" => "SectionXViewPanel", 
							"SecY" => "SectionYViewPanel", 
							_ => "PlanViewPanel", 
						};
					}
					else
					{
						text2 = null;
					}
					break;
				case "plan":
					if (foundationSlabDetailingViewModel_0 != null && foundationSlabDetailingViewModel_0.IsScheduleManagerMode)
					{
						foundationSlabDetailingViewModel_0.Xxcs5waw2Jw(1);
					}
					McpUiAutomationHelper.eZpClSf3RCv(foundationSlabDetailingWindow_0, "_activeView", "Plan");
					McpUiAutomationHelper.P3SCl2S5AqM(foundationSlabDetailingWindow_0, typeof(FoundationSlabDetailingWindow), "UpdateViewModeVisibility");
					text2 = "PlanViewPanel";
					break;
				}
				McpUiAutomationHelper.J7iClrhDxfR();
				return McpUiAutomationHelper.LVRCl8WY4qv(foundationSlabDetailingWindow_0, text2, "FoundationV1");
			});
		}
		return null;
	}

	internal static bool VctCm1JaWu3(string? spec, out string string_0, out double double_0, out int int_0)
	{
		string_0 = "D16";
		double_0 = 0.0;
		int_0 = 0;
		if (!string.IsNullOrWhiteSpace(spec))
		{
			string input = spec.Trim();
			Match match = Regex.Match(input, "^(?:(\\d+)\\s*)?(?:[dDtTfFøØΦφ]|phi)?\\s*(\\d{1,2})(?:\\s*[aAsS@/\\\\\\-]\\s*(\\d{2,4}))?$", RegexOptions.IgnoreCase);
			if (!match.Success)
			{
				Match match2 = Regex.Match(input, "(?:[dDtTfFøØΦφ]|phi)\\s*(\\d{1,2})\\s*[aAsS@\\-]\\s*(\\d{2,4})", RegexOptions.IgnoreCase);
				if (!match2.Success)
				{
					Match match3 = Regex.Match(input, "^[aAsS@]\\s*(\\d{2,4})$", RegexOptions.IgnoreCase);
					if (!match3.Success || !double.TryParse(match3.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
					{
						Match match4 = Regex.Match(input, "(\\d{1,2})");
						if (!match4.Success || !int.TryParse(match4.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
						{
							return false;
						}
						string_0 = "D" + McpUiAutomationHelper.MSGCl7H316x(result2).ToString(CultureInfo.InvariantCulture);
						return true;
					}
					double_0 = Math.Max(40.0, Math.Min(2000.0, result));
					return true;
				}
				if (int.TryParse(match2.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result3))
				{
					string_0 = "D" + McpUiAutomationHelper.MSGCl7H316x(result3).ToString(CultureInfo.InvariantCulture);
				}
				if (double.TryParse(match2.Groups[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result4))
				{
					double_0 = Math.Max(40.0, Math.Min(2000.0, result4));
				}
				return true;
			}
			if (match.Groups[1].Success && int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result5))
			{
				int_0 = Math.Max(0, result5);
			}
			if (match.Groups[2].Success && int.TryParse(match.Groups[2].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result6))
			{
				string_0 = "D" + McpUiAutomationHelper.MSGCl7H316x(result6).ToString(CultureInfo.InvariantCulture);
			}
			if (match.Groups[3].Success && double.TryParse(match.Groups[3].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result7))
			{
				double_0 = Math.Max(40.0, Math.Min(2000.0, result7));
			}
			return true;
		}
		return false;
	}

	internal static JObject gnACm7iirVF(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, IList<FoundationGroupModel>? groups = null)
	{
		JObject jObject = new JObject();
		JArray jArray = new JArray();
		StringBuilder stringBuilder = new StringBuilder();
		object obj;
		if (groups == null || groups.Count <= 0)
		{
			if (foundationSlabDetailingViewModel_0 != null)
			{
				FoundationSlabModel model = foundationSlabDetailingViewModel_0.Model;
				if (model != null)
				{
					ObservableCollection<FoundationGroupModel> foundationGroups = model.FoundationGroups;
					if (foundationGroups != null)
					{
						obj = foundationGroups.ToList();
						if (obj != null)
						{
							goto IL_0031;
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
			}
			else
			{
				obj = null;
			}
			obj = new List<FoundationGroupModel>();
			goto IL_0031;
		}
		IList<FoundationGroupModel> list = groups;
		goto IL_0035;
		IL_0035:
		IList<FoundationGroupModel> list2 = list;
		if (foundationSlabDetailingViewModel_0?.Model == null || list2.Count == 0)
		{
			jObject["items"] = jArray;
			jObject["warning_count"] = 0;
			jObject["report_text"] = "";
			return jObject;
		}
		Math.Max(15.0, foundationSlabDetailingViewModel_0.Model.CoverTop);
		double num = Math.Max(20.0, foundationSlabDetailingViewModel_0.Model.CoverBottom);
		double num2 = Math.Max(15.0, foundationSlabDetailingViewModel_0.Model.CoverSide);
		int num3 = 0;
		stringBuilder.AppendLine("\ud83d\udcca THẨM ĐỊNH KỸ THUẬT KẾT CẤU MÓNG (TCVN 5574:2018):");
		foreach (FoundationGroupModel item in list2)
		{
			if (item != null)
			{
				FoundationItemModel foundationItemModel = item.Foundations?.FirstOrDefault();
				double num4 = Math.Max(300.0, foundationItemModel?.Length ?? item.Length);
				double num5 = Math.Max(300.0, foundationItemModel?.Width ?? item.Width);
				double num6 = Math.Max(200.0, foundationItemModel?.Thickness ?? item.Thickness);
				FoundationRebarSetting foundationRebarSetting2 = BvhCjLpHQjE(item.BottomRebarList, "X");
				FoundationRebarSetting foundationRebarSetting3 = BvhCjLpHQjE(item.BottomRebarList, "Y");
				FoundationRebarSetting foundationRebarSetting4 = BvhCjLpHQjE(item.TopRebarList, "X");
				FoundationRebarSetting foundationRebarSetting5 = BvhCjLpHQjE(item.TopRebarList, "Y");
				double num7 = ((foundationRebarSetting2 != null && foundationRebarSetting2.IsEnabled) ? OTtCjlRsY6f(foundationRebarSetting2.Diameter, 16.0) : 0.0);
				double num8 = ((foundationRebarSetting3 != null && foundationRebarSetting3.IsEnabled) ? OTtCjlRsY6f(foundationRebarSetting3.Diameter, 16.0) : 0.0);
				double num9 = ((foundationRebarSetting2 != null && foundationRebarSetting2.IsEnabled) ? Math.Max(50.0, foundationRebarSetting2.Spacing) : 0.0);
				double num10 = ((foundationRebarSetting3 != null && foundationRebarSetting3.IsEnabled) ? Math.Max(50.0, foundationRebarSetting3.Spacing) : 0.0);
				double num11 = Math.Max(100.0, num6 - num - Math.Max(num7, num8) * 0.5);
				double num12 = ((!(num7 <= 0.0) && !(num9 <= 0.0)) ? (Math.PI * num7 * num7 * 0.25 * (1000.0 / num9)) : 0.0);
				double num13 = ((!(num8 <= 0.0) && !(num10 <= 0.0)) ? (Math.PI * num8 * num8 * 0.25 * (1000.0 / num10)) : 0.0);
				double num14 = num12 / (1000.0 * num11) * 100.0;
				double num15 = num13 / (1000.0 * num11) * 100.0;
				double num16 = ((foundationRebarSetting4 != null && foundationRebarSetting4.IsEnabled) ? OTtCjlRsY6f(foundationRebarSetting4.Diameter, 12.0) : 0.0);
				double num17 = ((foundationRebarSetting4 != null && foundationRebarSetting4.IsEnabled) ? Math.Max(50.0, foundationRebarSetting4.Spacing) : 0.0);
				double value = ((!(num16 <= 0.0) && !(num17 <= 0.0)) ? (Math.PI * num16 * num16 * 0.25 * (1000.0 / num17)) : 0.0);
				List<string> list3 = new List<string>();
				if (num14 > 0.0 && num14 < 0.05)
				{
					list3.Add($"μ_bot,X={num14:0.000}% < 0.05% (TCVN)");
				}
				if (num15 > 0.0 && num15 < 0.05)
				{
					list3.Add($"μ_bot,Y={num15:0.000}% < 0.05% (TCVN)");
				}
				if (!(num9 <= 200.0) || num10 > 200.0)
				{
					list3.Add($"Bước thép dưới > 200mm ({num9:0}/{num10:0}mm)");
				}
				if ((!(num7 <= 0.0) && !(num9 - num7 >= Math.Max(25.0, num7))) || (!(num8 <= 0.0) && num10 - num8 < Math.Max(25.0, num8)))
				{
					list3.Add("Khoảng hở thông thủy thanh thép hẹp < max(d, 25mm)");
				}
				if (!(num4 - 2.0 * num2 <= 11700.0) || num5 - 2.0 * num2 > 11700.0)
				{
					list3.Add("Chiều dài thanh vượt 11.7m (cần bố trí nối chồng 40d)");
				}
				if (!(num >= 50.0) && (foundationItemModel?.DetectedPiles?.Count).GetValueOrDefault() > 0)
				{
					list3.Add($"Cover đáy cọc ({num:0}mm) nên >= 70..100mm cho đài cọc ngàm đầu cọc");
				}
				num3 += list3.Count;
				string value2 = ((list3.Count != 0) ? ("⚠\ufe0f " + string.Join("; ", list3)) : "✅ Đạt kiểm toán cấu tạo TCVN 5574:2018");
				string value3 = "X:" + ((foundationRebarSetting2 != null && foundationRebarSetting2.IsEnabled) ? $"{foundationRebarSetting2.Diameter}a{foundationRebarSetting2.Spacing:0}" : "Tắt") + ", Y:" + ((foundationRebarSetting3 != null && foundationRebarSetting3.IsEnabled) ? $"{foundationRebarSetting3.Diameter}a{foundationRebarSetting3.Spacing:0}" : "Tắt");
				string value4 = "X:" + ((foundationRebarSetting4 != null && foundationRebarSetting4.IsEnabled) ? $"{foundationRebarSetting4.Diameter}a{foundationRebarSetting4.Spacing:0}" : "Tắt") + ", Y:" + ((foundationRebarSetting5 != null && foundationRebarSetting5.IsEnabled) ? $"{foundationRebarSetting5.Diameter}a{foundationRebarSetting5.Spacing:0}" : "Tắt");
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(61, 12, stringBuilder2);
				handler.AppendLiteral("• **");
				handler.AppendFormatted(item.Name);
				handler.AppendLiteral("** (");
				handler.AppendFormatted(num4, "0");
				handler.AppendLiteral("×");
				handler.AppendFormatted(num5, "0");
				handler.AppendLiteral("×");
				handler.AppendFormatted(num6, "0");
				handler.AppendLiteral("mm, h0=");
				handler.AppendFormatted(num11, "0");
				handler.AppendLiteral("mm): Dưới [");
				handler.AppendFormatted(value3);
				handler.AppendLiteral("] (As=");
				handler.AppendFormatted(num12, "0");
				handler.AppendLiteral("/");
				handler.AppendFormatted(num13, "0");
				handler.AppendLiteral(" mm²/m, μ=");
				handler.AppendFormatted(num14, "0.00");
				handler.AppendLiteral("%/");
				handler.AppendFormatted(num15, "0.00");
				handler.AppendLiteral("%), Trên [");
				handler.AppendFormatted(value4);
				handler.AppendLiteral("] → ");
				handler.AppendFormatted(value2);
				stringBuilder2.AppendLine(ref handler);
				jArray.Add(new JObject
				{
					["mark"] = item.Name ?? "",
					["length_mm"] = Math.Round(num4, 0),
					["width_mm"] = Math.Round(num5, 0),
					["thickness_mm"] = Math.Round(num6, 0),
					["h0_mm"] = Math.Round(num11, 0),
					["as_bot_x_mm2_m"] = Math.Round(num12, 1),
					["as_bot_y_mm2_m"] = Math.Round(num13, 1),
					["as_top_x_mm2_m"] = Math.Round(value, 1),
					["mu_bot_x_percent"] = Math.Round(num14, 3),
					["mu_bot_y_percent"] = Math.Round(num15, 3),
					["warnings"] = new JArray(list3)
				});
			}
		}
		jObject["items"] = jArray;
		jObject["warning_count"] = num3;
		jObject["report_text"] = stringBuilder.ToString().Trim();
		return jObject;
		IL_0031:
		IList<FoundationGroupModel> list4 = (IList<FoundationGroupModel>)obj;
		list = list4;
		goto IL_0035;
	}

	internal static string? oYSCmOQjjUq(FoundationSlabDetailingViewModel vm, string? string_0 = null)
	{
		if (vm?.Model?.FoundationGroups != null && vm.Model.FoundationGroups.Count != 0)
		{
			SimpleXlsxWriter.Sheet nMfPtFHw0Xq = new SimpleXlsxWriter.Sheet
			{
				Name = "ThongKeThepMong"
			};
			nMfPtFHw0Xq.Headers.AddRange(new string[15]
			{
				"Tên cấu kiện", "Lớp thép", "Số hiệu", "Mã hình", "Đường kính (mm)", "Bước rải (mm)", "L1 (mm)", "L2 (mm)", "L3 (mm)", "Chiều dài 1 thanh (mm)",
				"Số móng", "Số thanh / 1 móng", "Tổng số thanh", "Tổng chiều dài (m)", "Khối lượng (kg)"
			});
			SortedDictionary<int, Tuple<double, double>> eKoPtYTJaMX = new SortedDictionary<int, Tuple<double, double>>();
			int rZiPtpbRNdi = 0;
			double S1LPtdg3DkB = 0.0;
			McpUiAutomationHelper.rORCl6dDccV(() =>
			{
				FoundationGroupModel selectedGroup = vm.SelectedGroup;
				FoundationItemModel selectedFoundation = vm.SelectedFoundation;
				try
				{
					List<(FoundationItemModel, FoundationGroupModel)> list = vm.qbhsOl3BCtV();
					List<FoundationGroupModel> list2 = new List<FoundationGroupModel>();
					if (list != null && list.Count > 0)
					{
						foreach (var item in list)
						{
							if (item.Item2 != null && !list2.Contains(item.Item2))
							{
								list2.Add(item.Item2);
							}
						}
					}
					if (list2.Count == 0)
					{
						if (!vm.IsExportAllFoundations)
						{
							if (vm.SelectedGroup != null)
							{
								list2.Add(vm.SelectedGroup);
							}
						}
						else
						{
							list2.AddRange(vm.Model.FoundationGroups.Where((FoundationGroupModel g) => g != null));
						}
					}
					foreach (FoundationGroupModel item2 in list2)
					{
						if (item2 != null)
						{
							vm.U9fs77NIams(item2);
							vm.SelectedGroup = item2;
							vm.Y7SsuhtKKXb();
							string text3 = ((!string.IsNullOrWhiteSpace(item2.Name)) ? item2.Name : "M1");
							if (vm.ShopScheduleRows != null)
							{
								foreach (FoundationBarScheduleItem shopScheduleRow in vm.ShopScheduleRows)
								{
									if (shopScheduleRow != null)
									{
										int num2 = (int)Math.Round((shopScheduleRow.DiameterMm <= 0.0) ? OTtCjlRsY6f(shopScheduleRow.Diameter, 16.0) : shopScheduleRow.DiameterMm);
										nMfPtFHw0Xq.Rows.Add(new object[15]
										{
											text3,
											shopScheduleRow.LayerGroup ?? "Móng",
											shopScheduleRow.BarNumber.ToString(CultureInfo.InvariantCulture),
											shopScheduleRow.ShapeBlockName ?? "HT_04",
											num2,
											Math.Round(shopScheduleRow.SpacingMm, 0),
											Math.Round(shopScheduleRow.LegAMm, 0),
											Math.Round(shopScheduleRow.BodyBMm, 0),
											Math.Round(shopScheduleRow.LegCMm, 0),
											Math.Round(shopScheduleRow.CutLengthMm, 0),
											Math.Max(1, shopScheduleRow.FoundationCount),
											Math.Max(1, shopScheduleRow.CountPerFoundation),
											shopScheduleRow.TotalCount,
											Math.Round(shopScheduleRow.TotalLengthM, 2),
											Math.Round(shopScheduleRow.TotalWeightKg, 2)
										});
										if (num2 > 0)
										{
											if (!eKoPtYTJaMX.TryGetValue(num2, out var value))
											{
												eKoPtYTJaMX[num2] = Tuple.Create(shopScheduleRow.TotalLengthM, shopScheduleRow.TotalWeightKg);
											}
											else
											{
												eKoPtYTJaMX[num2] = Tuple.Create(value.Item1 + shopScheduleRow.TotalLengthM, value.Item2 + shopScheduleRow.TotalWeightKg);
											}
										}
										S1LPtdg3DkB += shopScheduleRow.TotalWeightKg;
										rZiPtpbRNdi++;
									}
								}
							}
						}
					}
					try
					{
						vm.vlis7U4kmgi(bool_41: false);
					}
					catch
					{
					}
				}
				finally
				{
					if (selectedGroup != null)
					{
						vm.SelectedGroup = selectedGroup;
					}
					if (selectedFoundation != null)
					{
						vm.SelectedFoundation = selectedFoundation;
					}
					if (selectedGroup != null)
					{
						vm.U9fs77NIams(selectedGroup);
					}
					vm.Y7SsuhtKKXb();
				}
			});
			if (rZiPtpbRNdi != 0)
			{
				nMfPtFHw0Xq.Rows.Add(new object[15]
				{
					"TỔNG CỘNG KHỐI LƯỢNG THÉP MÓNG",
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
					Math.Round(eKoPtYTJaMX.Values.Sum((Tuple<double, double> v) => v.Item1), 2),
					Math.Round(S1LPtdg3DkB, 2)
				});
				SimpleXlsxWriter.Sheet sheet = new SimpleXlsxWriter.Sheet
				{
					Name = "TongHopTheoPhi"
				};
				sheet.Headers.AddRange(new string[5] { "Đường kính (mm)", "Nhóm thép", "Tổng chiều dài (m)", "Số cây 11.7m ước tính", "Tổng khối lượng (kg)" });
				foreach (KeyValuePair<int, Tuple<double, double>> item3 in eKoPtYTJaMX)
				{
					int num = ((!(item3.Value.Item1 <= 0.0)) ? Math.Max(1, (int)Math.Ceiling(item3.Value.Item1 / 11.7)) : 0);
					sheet.Rows.Add(new object[5]
					{
						"Ø" + item3.Key.ToString(CultureInfo.InvariantCulture),
						(item3.Key >= 10) ? "CB400-V" : "CB240-T",
						Math.Round(item3.Value.Item1, 2),
						num,
						Math.Round(item3.Value.Item2, 2)
					});
				}
				sheet.Rows.Add(new object[5]
				{
					"TỔNG CỘNG",
					"",
					Math.Round(eKoPtYTJaMX.Values.Sum((Tuple<double, double> v) => v.Item1), 2),
					"",
					Math.Round(S1LPtdg3DkB, 2)
				});
				string text2;
				if (string.IsNullOrWhiteSpace(string_0))
				{
					string text = Path.Combine(Path.GetTempPath(), "HtAi_Exports");
					Directory.CreateDirectory(text);
					text2 = Path.Combine(text, $"ThongKeThepMong_V1_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
				}
				else
				{
					text2 = string_0.Trim();
					if (!text2.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
					{
						text2 += ".xlsx";
					}
					string directoryName = Path.GetDirectoryName(text2);
					if (!string.IsNullOrWhiteSpace(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
				}
				SimpleXlsxWriter.Jg6N7YCPCjG(text2, new SimpleXlsxWriter.Sheet[2] { nMfPtFHw0Xq, sheet });
				if (File.Exists(text2))
				{
					return text2;
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private static List<Element> fSbCmqLyVq1(JObject? p, UIDocument uidocument_0, Document document_0)
	{
		List<Element> X8ePtzBfNbU = new List<Element>();
		HashSet<long> nkNPttNQdJ6 = new HashSet<long>();
		object obj;
		if (p != null)
		{
			obj = p["foundation_ids"];
			if (obj != null)
			{
				goto IL_0030;
			}
		}
		else
		{
			obj = null;
		}
		if (p != null)
		{
			obj = p["foundation_id"];
			if (obj != null)
			{
				goto IL_0030;
			}
		}
		else
		{
			obj = null;
		}
		obj = p?["element_ids"];
		goto IL_0030;
		IL_005a:
		object obj2;
		List<string> list = IYJCjxnylBb((JToken?)obj2);
		if (list.Count > 0)
		{
			foreach (Element item2 in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements())
			{
				if (!BXACmgjhxht(item2))
				{
					string DX3PznfuNtg = r6tCmaht0gB(item2);
					if (list.Any((string m) => string.Equals(m, DX3PznfuNtg, StringComparison.OrdinalIgnoreCase)))
					{
						ah6Cjm8uN5v(item2, bool_0: false);
					}
				}
			}
			if (X8ePtzBfNbU.Count > 0)
			{
				return X8ePtzBfNbU;
			}
		}
		object obj3;
		if (p != null)
		{
			JToken? jToken = p["scope"];
			if (jToken != null)
			{
				obj3 = jToken.Value<string>();
				if (obj3 != null)
				{
					goto IL_008f;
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
		if (p != null)
		{
			JToken? jToken2 = p["apply_scope"];
			if (jToken2 != null)
			{
				obj3 = jToken2.Value<string>();
				if (obj3 != null)
				{
					goto IL_008f;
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
		obj3 = "";
		goto IL_008f;
		IL_008f:
		string text = ((string)obj3).Trim().ToLowerInvariant();
		bool? flag;
		if (p != null)
		{
			JToken? jToken3 = p["apply_to_all"];
			flag = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
		}
		else
		{
			flag = null;
		}
		bool? flag2 = flag;
		if (flag2 != true && !(text == "all") && text != "active_view")
		{
			ICollection<ElementId> collection = uidocument_0.Selection?.GetElementIds();
			if (collection != null && collection.Count > 0)
			{
				foreach (ElementId item3 in collection)
				{
					Element element = document_0.GetElement(item3);
					if (element != null && (((element.Category == null) ? 0L : element.Category.Id.HRlnAakAwKx()) == -2001300L || element is Floor))
					{
						ah6Cjm8uN5v(element, bool_0: false);
					}
				}
				if (X8ePtzBfNbU.Count > 0)
				{
					return X8ePtzBfNbU;
				}
			}
		}
		foreach (Element item4 in ((text == "active_view" && document_0.ActiveView != null) ? new FilteredElementCollector(document_0, document_0.ActiveView.Id) : new FilteredElementCollector(document_0)).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements())
		{
			ah6Cjm8uN5v(item4, bool_0: false);
		}
		return X8ePtzBfNbU;
		IL_0030:
		List<long> list2 = qfRCj9qPMhM((JToken?)obj);
		if (list2.Count > 0)
		{
			foreach (long item5 in list2)
			{
				ah6Cjm8uN5v(document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(item5)), bool_0: true);
			}
			if (X8ePtzBfNbU.Count > 0)
			{
				return X8ePtzBfNbU;
			}
		}
		if (p != null)
		{
			obj2 = p["marks"];
			if (obj2 != null)
			{
				goto IL_005a;
			}
		}
		else
		{
			obj2 = null;
		}
		if (p != null)
		{
			obj2 = p["foundation_marks"];
			if (obj2 != null)
			{
				goto IL_005a;
			}
		}
		else
		{
			obj2 = null;
		}
		if (p != null)
		{
			obj2 = p["foundation_mark"];
			if (obj2 != null)
			{
				goto IL_005a;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = p?["mark"];
		goto IL_005a;
		void ah6Cjm8uN5v(Element? element_0, bool bool_0)
		{
			if (element_0 != null && element_0.IsValidObject)
			{
				long item = element_0.Id.HRlnAakAwKx();
				if (!nkNPttNQdJ6.Contains(item) && (bool_0 || !BXACmgjhxht(element_0)))
				{
					nkNPttNQdJ6.Add(item);
					X8ePtzBfNbU.Add(element_0);
				}
			}
		}
	}

	private static bool BXACmgjhxht(Element element_0)
	{
		if (element_0 == null)
		{
			return true;
		}
		if (element_0.Category != null && element_0.Category.Id.HRlnAakAwKx() == -2001300L)
		{
			try
			{
				FamilyInstance obj = element_0 as FamilyInstance;
				object obj2;
				if (obj == null)
				{
					obj2 = null;
				}
				else
				{
					FamilySymbol symbol = obj.Symbol;
					if (symbol == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = symbol.Name;
						if (obj2 != null)
						{
							goto IL_0028;
						}
					}
				}
				obj2 = element_0.Name ?? "";
				goto IL_0028;
				IL_004c:
				object obj3;
				string text2;
				string text = ((string?)obj3 + " " + text2).ToLowerInvariant();
				string input = r6tCmaht0gB(element_0).ToUpperInvariant();
				bool num = text.IndexOf("coc", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("cọc", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("pile", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("btlt", StringComparison.OrdinalIgnoreCase) >= 0;
				bool flag = text.IndexOf("dai", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("đài", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("cap", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("mong", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("móng", StringComparison.OrdinalIgnoreCase) >= 0;
				if (num && !flag)
				{
					return true;
				}
				if (Regex.IsMatch(input, "^P\\d+$") && !flag)
				{
					return true;
				}
				FoundationSolidDetectionResult foundationSolidDetectionResult = FoundationSolidDetector.VJNiNvlqLiZ(element_0);
				if (foundationSolidDetectionResult != null && foundationSolidDetectionResult.Candidates != null && foundationSolidDetectionResult.Candidates.Count == 1)
				{
					FoundationSolidRole role = foundationSolidDetectionResult.Candidates[0].Role;
					if (role == FoundationSolidRole.Pile || role == FoundationSolidRole.LeanConcrete)
					{
						return true;
					}
				}
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					double num2 = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X) * 304.8;
					double num3 = (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) * 304.8;
					double num4 = (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8;
					if (!(num4 < 2000.0) && num2 <= 1200.0 && num3 <= 1200.0 && num4 > 1.5 * Math.Max(num2, num3))
					{
						return true;
					}
				}
				goto end_IL_000d;
				IL_0028:
				text2 = (string)obj2;
				FamilyInstance obj4 = element_0 as FamilyInstance;
				if (obj4 != null)
				{
					FamilySymbol symbol2 = obj4.Symbol;
					if (symbol2 != null)
					{
						obj3 = symbol2.FamilyName;
						if (obj3 != null)
						{
							goto IL_004c;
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
				obj3 = "";
				goto IL_004c;
				end_IL_000d:;
			}
			catch
			{
			}
			return false;
		}
		return false;
	}

	private static string r6tCmaht0gB(Element element_0)
	{
		if (element_0 == null)
		{
			return "";
		}
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj;
		if (parameter == null)
		{
			obj = null;
		}
		else
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_002d;
			}
		}
		obj = "";
		goto IL_002d;
		IL_002d:
		return ((string)obj).Trim();
	}

	private static List<FoundationGroupModel> HuUCmKFyFMx(JObject? jobject_0, FoundationSlabDetailingViewModel? foundationSlabDetailingViewModel_0, FoundationSlabModel? foundationSlabModel_0)
	{
		List<FoundationGroupModel> list = new List<FoundationGroupModel>();
		if (foundationSlabModel_0?.FoundationGroups == null || foundationSlabModel_0.FoundationGroups.Count == 0)
		{
			return list;
		}
		object obj;
		if (jobject_0 != null)
		{
			obj = jobject_0["foundation_ids"];
			if (obj != null)
			{
				goto IL_0042;
			}
		}
		else
		{
			obj = null;
		}
		if (jobject_0 != null)
		{
			obj = jobject_0["foundation_id"];
			if (obj != null)
			{
				goto IL_0042;
			}
		}
		else
		{
			obj = null;
		}
		obj = jobject_0?["element_ids"];
		goto IL_0042;
		IL_0237:
		object obj2;
		string text = ((string)obj2).Trim().ToLowerInvariant();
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
		if (flag2 != true && !(text == "all"))
		{
			if (text == "checked" && foundationSlabDetailingViewModel_0 != null)
			{
				foreach (var item in foundationSlabDetailingViewModel_0.qbhsOl3BCtV())
				{
					if (item.Item2 != null && !list.Contains(item.Item2))
					{
						list.Add(item.Item2);
					}
				}
				if (list.Count > 0)
				{
					return list;
				}
			}
			if (foundationSlabDetailingViewModel_0?.SelectedGroup == null || !foundationSlabModel_0.FoundationGroups.Contains(foundationSlabDetailingViewModel_0.SelectedGroup))
			{
				if (foundationSlabModel_0.FoundationGroups.Count > 0)
				{
					list.Add(foundationSlabModel_0.FoundationGroups[0]);
				}
			}
			else
			{
				list.Add(foundationSlabDetailingViewModel_0.SelectedGroup);
			}
			return list;
		}
		list.AddRange(foundationSlabModel_0.FoundationGroups.Where((FoundationGroupModel g) => g != null));
		return list;
		IL_006a:
		object obj3;
		HashSet<string> wBtPzUACmkq = new HashSet<string>(IYJCjxnylBb((JToken?)obj3), StringComparer.OrdinalIgnoreCase);
		HashSet<long> j43PzL91ibI;
		if (j43PzL91ibI.Count > 0 || wBtPzUACmkq.Count > 0)
		{
			foreach (FoundationGroupModel foundationGroup in foundationSlabModel_0.FoundationGroups)
			{
				if (foundationGroup != null && ((wBtPzUACmkq.Count > 0 && (wBtPzUACmkq.Contains(foundationGroup.Name ?? "") || (foundationGroup.Foundations != null && foundationGroup.Foundations.Any((FoundationItemModel f) =>
				{
					HashSet<string> hashSet = wBtPzUACmkq;
					object obj4;
					if (f == null)
					{
						obj4 = null;
					}
					else
					{
						obj4 = f.Mark;
						if (obj4 != null)
						{
							goto IL_001b;
						}
					}
					obj4 = "";
					goto IL_001b;
					IL_001b:
					return hashSet.Contains((string)obj4);
				})))) | (j43PzL91ibI.Count > 0 && foundationGroup.Foundations != null && foundationGroup.Foundations.Any((FoundationItemModel f) => f?.FoundationElement != null && j43PzL91ibI.Contains(f.FoundationElement.Id.HRlnAakAwKx())))))
				{
					list.Add(foundationGroup);
				}
			}
			return list;
		}
		if (jobject_0 != null)
		{
			JToken? jToken2 = jobject_0["apply_scope"];
			if (jToken2 != null)
			{
				obj2 = jToken2.Value<string>();
				if (obj2 != null)
				{
					goto IL_0237;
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
		if (jobject_0 != null)
		{
			JToken? jToken3 = jobject_0["scope"];
			if (jToken3 != null)
			{
				obj2 = jToken3.Value<string>();
				if (obj2 != null)
				{
					goto IL_0237;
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
		goto IL_0237;
		IL_0042:
		j43PzL91ibI = new HashSet<long>(qfRCj9qPMhM((JToken?)obj));
		if (jobject_0 != null)
		{
			obj3 = jobject_0["marks"];
			if (obj3 != null)
			{
				goto IL_006a;
			}
		}
		else
		{
			obj3 = null;
		}
		if (jobject_0 != null)
		{
			obj3 = jobject_0["foundation_marks"];
			if (obj3 != null)
			{
				goto IL_006a;
			}
		}
		else
		{
			obj3 = null;
		}
		if (jobject_0 != null)
		{
			obj3 = jobject_0["foundation_mark"];
			if (obj3 != null)
			{
				goto IL_006a;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = jobject_0?["mark"];
		goto IL_006a;
	}

	private static FoundationGroupModel? SVRCmE3kDAu(IEnumerable<FoundationGroupModel>? groups, string string_0)
	{
		if (groups == null || string.IsNullOrWhiteSpace(string_0))
		{
			return null;
		}
		string aYkPzMVUCI7 = string_0.Trim();
		return groups.FirstOrDefault((FoundationGroupModel g) =>
		{
			if (g == null)
			{
				return false;
			}
			if (string.Equals(g.Name, aYkPzMVUCI7, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return g.Foundations != null && g.Foundations.Any((FoundationItemModel f) => string.Equals(f?.Mark, aYkPzMVUCI7, StringComparison.OrdinalIgnoreCase));
		});
	}

	private static void zCHCm42n1nD(JObject? p, FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0)
	{
		if (p == null || foundationSlabDetailingViewModel_0 == null)
		{
			return;
		}
		if (p["step"] == null)
		{
			if (p["tab_index"] != null)
			{
				int num = Math.Max(0, Math.Min(2, p.Value<int>("tab_index")));
				foundationSlabDetailingViewModel_0.Xxcs5waw2Jw(num + 1);
			}
		}
		else
		{
			int int_ = Math.Max(1, Math.Min(3, p.Value<int>("step")));
			foundationSlabDetailingViewModel_0.Xxcs5waw2Jw(int_);
		}
		JToken? jToken = p["mode"];
		string text = ((jToken == null) ? null : jToken.Value<string>()?.Trim());
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (text.IndexOf("shop", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				foundationSlabDetailingViewModel_0.Xxcs5waw2Jw(2);
			}
			else if (text.IndexOf("sched", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("excel", StringComparison.OrdinalIgnoreCase) < 0)
			{
				foundationSlabDetailingViewModel_0.Xxcs5waw2Jw(1);
				foundationSlabDetailingViewModel_0.IsTopSettingsExpanded = true;
				foundationSlabDetailingViewModel_0.CurrentMode = text;
			}
			else
			{
				foundationSlabDetailingViewModel_0.Xxcs5waw2Jw(3);
			}
		}
	}

	private static FoundationBulkRebarViewModel QtUCmo7JWnR(FoundationGroupModel foundationGroupModel_0, IList<string> ilist_0)
	{
		FoundationBulkRebarViewModel foundationBulkRebarViewModel2 = new FoundationBulkRebarViewModel(new ObservableCollection<string>(ilist_0 ?? new List<string>()));
		FoundationRebarSetting foundationRebarSetting2 = BvhCjLpHQjE(foundationGroupModel_0.TopRebarList, "X");
		FoundationRebarSetting foundationRebarSetting3 = BvhCjLpHQjE(foundationGroupModel_0.TopRebarList, "Y");
		foundationBulkRebarViewModel2.ApplyTop = foundationGroupModel_0.TopRebarList != null && foundationGroupModel_0.TopRebarList.Any((FoundationRebarSetting x) => x?.IsEnabled ?? false);
		if (foundationRebarSetting2 != null)
		{
			foundationBulkRebarViewModel2.TopXDiameter = foundationRebarSetting2.Diameter;
			foundationBulkRebarViewModel2.TopXSpacing = foundationRebarSetting2.Spacing;
			foundationBulkRebarViewModel2.TopBendLength = ((!foundationRebarSetting2.BendEnabled) ? 0.0 : foundationRebarSetting2.BendLength);
		}
		if (foundationRebarSetting3 != null)
		{
			foundationBulkRebarViewModel2.TopYDiameter = foundationRebarSetting3.Diameter;
			foundationBulkRebarViewModel2.TopYSpacing = foundationRebarSetting3.Spacing;
		}
		FoundationRebarSetting foundationRebarSetting4 = BvhCjLpHQjE(foundationGroupModel_0.BottomRebarList, "X");
		FoundationRebarSetting foundationRebarSetting5 = BvhCjLpHQjE(foundationGroupModel_0.BottomRebarList, "Y");
		foundationBulkRebarViewModel2.ApplyBottom = foundationGroupModel_0.BottomRebarList != null && foundationGroupModel_0.BottomRebarList.Any((FoundationRebarSetting x) => x?.IsEnabled ?? false);
		if (foundationRebarSetting4 != null)
		{
			foundationBulkRebarViewModel2.BottomXDiameter = foundationRebarSetting4.Diameter;
			foundationBulkRebarViewModel2.BottomXSpacing = foundationRebarSetting4.Spacing;
			foundationBulkRebarViewModel2.BottomBendLength = ((!foundationRebarSetting4.BendEnabled) ? 0.0 : foundationRebarSetting4.BendLength);
		}
		if (foundationRebarSetting5 != null)
		{
			foundationBulkRebarViewModel2.BottomYDiameter = foundationRebarSetting5.Diameter;
			foundationBulkRebarViewModel2.BottomYSpacing = foundationRebarSetting5.Spacing;
		}
		FoundationReinforceZone foundationReinforceZone2 = foundationGroupModel_0.BottomReinforceList?.FirstOrDefault();
		foundationBulkRebarViewModel2.ApplyReinforce = foundationGroupModel_0.BottomReinforceList != null && foundationGroupModel_0.BottomReinforceList.Any((FoundationReinforceZone x) => x?.IsEnabled ?? false);
		if (foundationReinforceZone2 != null)
		{
			foundationBulkRebarViewModel2.ReinforceDiameter = foundationReinforceZone2.DiameterX ?? foundationBulkRebarViewModel2.ReinforceDiameter;
			foundationBulkRebarViewModel2.ReinforceSpacing = foundationReinforceZone2.Spacing;
		}
		FoundationRebarSetting foundationRebarSetting6 = foundationGroupModel_0.SideVerticalRebarList?.FirstOrDefault();
		foundationBulkRebarViewModel2.ApplySideV = foundationGroupModel_0.SideVerticalRebarList != null && foundationGroupModel_0.SideVerticalRebarList.Any((FoundationRebarSetting x) => x?.IsEnabled ?? false);
		if (foundationRebarSetting6 != null)
		{
			foundationBulkRebarViewModel2.SideVDiameter = foundationRebarSetting6.Diameter;
			foundationBulkRebarViewModel2.SideVSpacing = foundationRebarSetting6.Spacing;
			foundationBulkRebarViewModel2.SideVBendLength = foundationRebarSetting6.BendLength;
		}
		FoundationRebarSetting foundationRebarSetting7 = foundationGroupModel_0.SideHorizontalRebarList?.FirstOrDefault();
		foundationBulkRebarViewModel2.ApplySideH = foundationGroupModel_0.SideHorizontalRebarList != null && foundationGroupModel_0.SideHorizontalRebarList.Any((FoundationRebarSetting x) => x?.IsEnabled ?? false);
		if (foundationRebarSetting7 != null)
		{
			foundationBulkRebarViewModel2.SideHDiameter = foundationRebarSetting7.Diameter;
			foundationBulkRebarViewModel2.SideHQuantity = Math.Max(1, (foundationRebarSetting7.WingQuantity <= 0) ? foundationRebarSetting7.Quantity : foundationRebarSetting7.WingQuantity);
			foundationBulkRebarViewModel2.SideHBendLength = foundationRebarSetting7.BendLength;
		}
		FoundationChairSetting foundationChairSetting2 = foundationGroupModel_0.ConstructionRebarList?.FirstOrDefault();
		foundationBulkRebarViewModel2.ApplyConst = foundationGroupModel_0.ConstructionRebarList != null && foundationGroupModel_0.ConstructionRebarList.Any((FoundationChairSetting x) => x?.IsEnabled ?? false);
		if (foundationChairSetting2 != null)
		{
			foundationBulkRebarViewModel2.ConstDiameter = foundationChairSetting2.Diameter;
			foundationBulkRebarViewModel2.ConstSpacing = foundationChairSetting2.SpacingX;
			foundationBulkRebarViewModel2.ConstShape = foundationChairSetting2.Shape;
			foundationBulkRebarViewModel2.ConstBendLength = foundationChairSetting2.BendLength;
		}
		FoundationMeshLayerSetting foundationMeshLayerSetting2 = foundationGroupModel_0.OtherConstructionRebarList?.FirstOrDefault();
		foundationBulkRebarViewModel2.ApplyOtherConst = foundationGroupModel_0.OtherConstructionRebarList != null && foundationGroupModel_0.OtherConstructionRebarList.Any((FoundationMeshLayerSetting x) => x?.IsEnabled ?? false);
		if (foundationMeshLayerSetting2 != null)
		{
			foundationBulkRebarViewModel2.OtherConstDiameterX = foundationMeshLayerSetting2.DiameterX;
			foundationBulkRebarViewModel2.OtherConstDiameterY = foundationMeshLayerSetting2.DiameterY;
			foundationBulkRebarViewModel2.OtherConstSpacing = foundationMeshLayerSetting2.Spacing;
			foundationBulkRebarViewModel2.OtherConstBendLength = foundationMeshLayerSetting2.BendLength;
		}
		return foundationBulkRebarViewModel2;
	}

	private static void JpSCmk8cfVa(FoundationStepAnchorSettings foundationStepAnchorSettings_0, object object_1, IList<string> ilist_0)
	{
		if (foundationStepAnchorSettings_0 != null && object_1 != null)
		{
			if (((JObject)object_1)["is_enabled"] != null)
			{
				foundationStepAnchorSettings_0.IsEnabled = ((JToken)object_1).Value<bool>((object)"is_enabled");
			}
			if (((JObject)object_1)["step_anchor_mode"] != null)
			{
				foundationStepAnchorSettings_0.StepAnchorMode = ((JToken)object_1).Value<string>((object)"step_anchor_mode") ?? foundationStepAnchorSettings_0.StepAnchorMode;
			}
			if (((JObject)object_1)["step_top_mult"] != null)
			{
				foundationStepAnchorSettings_0.StepTopDevelopmentMultiplier = ((JToken)object_1).Value<double>((object)"step_top_mult");
			}
			if (((JObject)object_1)["step_top_fixed_mm"] != null)
			{
				foundationStepAnchorSettings_0.StepTopFixedLength = ((JToken)object_1).Value<double>((object)"step_top_fixed_mm");
			}
			if (((JObject)object_1)["pit_anchor_mode"] != null)
			{
				foundationStepAnchorSettings_0.PitAnchorMode = ((JToken)object_1).Value<string>((object)"pit_anchor_mode") ?? foundationStepAnchorSettings_0.PitAnchorMode;
			}
			if (((JObject)object_1)["pit_mult"] != null)
			{
				foundationStepAnchorSettings_0.PitDevelopmentMultiplier = ((JToken)object_1).Value<double>((object)"pit_mult");
			}
			if (((JObject)object_1)["pit_fixed_mm"] != null)
			{
				foundationStepAnchorSettings_0.PitFixedLength = ((JToken)object_1).Value<double>((object)"pit_fixed_mm");
			}
			if (((JObject)object_1)["vertical_dia"] != null)
			{
				foundationStepAnchorSettings_0.VerticalDiameter = iduCjMGOXhv(((JToken)object_1).Value<string>((object)"vertical_dia"), ilist_0, foundationStepAnchorSettings_0.VerticalDiameter);
			}
			if (((JObject)object_1)["vertical_spacing_mm"] != null)
			{
				foundationStepAnchorSettings_0.VerticalSpacing = Math.Max(50.0, ((JToken)object_1).Value<double>((object)"vertical_spacing_mm"));
			}
			if (((JObject)object_1)["vertical_anchor_mm"] != null)
			{
				foundationStepAnchorSettings_0.VerticalAnchorLength = Math.Max(0.0, ((JToken)object_1).Value<double>((object)"vertical_anchor_mm"));
			}
			if (((JObject)object_1)["horizontal_dia"] != null)
			{
				foundationStepAnchorSettings_0.HorizontalDiameter = iduCjMGOXhv(((JToken)object_1).Value<string>((object)"horizontal_dia"), ilist_0, foundationStepAnchorSettings_0.HorizontalDiameter);
			}
			if (((JObject)object_1)["horizontal_spacing_mm"] != null)
			{
				foundationStepAnchorSettings_0.HorizontalSpacing = Math.Max(50.0, ((JToken)object_1).Value<double>((object)"horizontal_spacing_mm"));
			}
			if (((JObject)object_1)["show_concrete"] != null)
			{
				foundationStepAnchorSettings_0.ShowConcrete = ((JToken)object_1).Value<bool>((object)"show_concrete");
			}
		}
	}

	private static void c40CmAq4UFV(FoundationGroupModel foundationGroupModel_0, object object_1, IList<string> ilist_0)
	{
		string text = (((JToken)object_1).Value<string>((object)"layer") ?? "").Trim().ToLowerInvariant();
		string text2 = (((JToken)object_1).Value<string>((object)"direction") ?? "All").Trim();
		switch (text)
		{
		case "top":
		case "bottom":
		case "sidevertical":
		case "side_vertical":
		{
			ObservableCollection<FoundationRebarSetting> observableCollection;
			if (text == "top")
			{
				observableCollection = foundationGroupModel_0.TopRebarList;
			}
			else
			{
				observableCollection = ((!(text == "bottom")) ? foundationGroupModel_0.SideVerticalRebarList : foundationGroupModel_0.BottomRebarList);
			}
			FoundationRebarLayer layer = ((!(text == "top")) ? ((text == "bottom") ? FoundationRebarLayer.Bottom : FoundationRebarLayer.SideVertical) : FoundationRebarLayer.Top);
			if (observableCollection.Count == 0)
			{
				observableCollection.Add(new FoundationRebarSetting
				{
					Layer = layer,
					Direction = "X"
				});
				observableCollection.Add(new FoundationRebarSetting
				{
					Layer = layer,
					Direction = "Y"
				});
			}
			{
				foreach (FoundationRebarSetting item in observableCollection)
				{
					if (item != null && (string.Equals(text2, "All", StringComparison.OrdinalIgnoreCase) || string.Equals(item.Direction, text2, StringComparison.OrdinalIgnoreCase)))
					{
						ubyCmFLGRIr(item, object_1, ilist_0);
					}
				}
				break;
			}
		}
		case "sidehorizontal":
		case "side_horizontal":
			if (foundationGroupModel_0.SideHorizontalRebarList.Count == 0)
			{
				foundationGroupModel_0.SideHorizontalRebarList.Add(new FoundationRebarSetting
				{
					Layer = FoundationRebarLayer.SideHorizontal,
					Direction = "All"
				});
			}
			{
				foreach (FoundationRebarSetting sideHorizontalRebar in foundationGroupModel_0.SideHorizontalRebarList)
				{
					if (sideHorizontalRebar != null)
					{
						ubyCmFLGRIr(sideHorizontalRebar, object_1, ilist_0);
					}
				}
				break;
			}
		case "bottomreinforce":
		case "bottom_reinforce":
		case "reinforce":
		{
			if (foundationGroupModel_0.BottomReinforceList.Count == 0)
			{
				foundationGroupModel_0.BottomReinforceList.Add(new FoundationReinforceZone
				{
					ZoneName = "GC1"
				});
			}
			string text4 = ((JToken)object_1).Value<string>((object)"zone_name");
			{
				foreach (FoundationReinforceZone bottomReinforce in foundationGroupModel_0.BottomReinforceList)
				{
					if (bottomReinforce != null && (string.IsNullOrWhiteSpace(text4) || foundationGroupModel_0.BottomReinforceList.Count <= 1 || string.Equals(bottomReinforce.ZoneName, text4, StringComparison.OrdinalIgnoreCase)))
					{
						if (((JObject)object_1)["is_enabled"] != null)
						{
							bottomReinforce.IsEnabled = ((JToken)object_1).Value<bool>((object)"is_enabled");
						}
						if (((JObject)object_1)["zone_length_mm"] != null)
						{
							bottomReinforce.ZoneLength = Math.Max(200.0, ((JToken)object_1).Value<double>((object)"zone_length_mm"));
						}
						if (((JObject)object_1)["zone_width_mm"] != null)
						{
							bottomReinforce.ZoneWidth = Math.Max(200.0, ((JToken)object_1).Value<double>((object)"zone_width_mm"));
						}
						if (((JObject)object_1)["is_x_enabled"] != null)
						{
							bottomReinforce.IsXEnabled = ((JToken)object_1).Value<bool>((object)"is_x_enabled");
						}
						if (((JObject)object_1)["is_y_enabled"] != null)
						{
							bottomReinforce.IsYEnabled = ((JToken)object_1).Value<bool>((object)"is_y_enabled");
						}
						if (((JObject)object_1)["diameter_x"] != null)
						{
							bottomReinforce.DiameterX = iduCjMGOXhv(((JToken)object_1).Value<string>((object)"diameter_x"), ilist_0, bottomReinforce.DiameterX);
						}
						if (((JObject)object_1)["diameter_y"] != null)
						{
							bottomReinforce.DiameterY = iduCjMGOXhv(((JToken)object_1).Value<string>((object)"diameter_y"), ilist_0, bottomReinforce.DiameterY);
						}
						if (((JObject)object_1)["diameter"] != null)
						{
							string diameterY2 = (bottomReinforce.DiameterX = iduCjMGOXhv(((JToken)object_1).Value<string>((object)"diameter"), ilist_0, bottomReinforce.DiameterX));
							bottomReinforce.DiameterY = diameterY2;
						}
						if (((JObject)object_1)["spacing_mm"] != null)
						{
							bottomReinforce.Spacing = Math.Max(50.0, ((JToken)object_1).Value<double>((object)"spacing_mm"));
						}
						if (((JObject)object_1)["extend_mm"] != null)
						{
							bottomReinforce.Extend = Math.Max(0.0, ((JToken)object_1).Value<double>((object)"extend_mm"));
						}
					}
				}
				break;
			}
		}
		case "construction":
		case "chair":
			if (foundationGroupModel_0.ConstructionRebarList.Count == 0)
			{
				foundationGroupModel_0.ConstructionRebarList.Add(new FoundationChairSetting());
			}
			{
				foreach (FoundationChairSetting constructionRebar in foundationGroupModel_0.ConstructionRebarList)
				{
					if (constructionRebar != null)
					{
						if (((JObject)object_1)["is_enabled"] != null)
						{
							constructionRebar.IsEnabled = ((JToken)object_1).Value<bool>((object)"is_enabled");
						}
						if (((JObject)object_1)["shape_type"] != null || ((JObject)object_1)["shape"] != null)
						{
							constructionRebar.Shape = ((JToken)object_1).Value<string>((object)"shape_type") ?? ((JToken)object_1).Value<string>((object)"shape") ?? constructionRebar.Shape;
						}
						if (((JObject)object_1)["diameter"] != null)
						{
							constructionRebar.Diameter = iduCjMGOXhv(((JToken)object_1).Value<string>((object)"diameter"), ilist_0, constructionRebar.Diameter);
						}
						if (((JObject)object_1)["height_mm"] != null)
						{
							double num = (constructionRebar.Height = ((JToken)object_1).Value<double>((object)"height_mm"));
							constructionRebar.IsAutoHeight = num <= 0.0;
						}
						if (((JObject)object_1)["is_auto_height"] != null)
						{
							constructionRebar.IsAutoHeight = ((JToken)object_1).Value<bool>((object)"is_auto_height");
						}
						if (((JObject)object_1)["width_mm"] != null)
						{
							constructionRebar.Width = Math.Max(100.0, ((JToken)object_1).Value<double>((object)"width_mm"));
						}
						if (((JObject)object_1)["spacing_x_mm"] != null)
						{
							constructionRebar.SpacingX = Math.Max(200.0, ((JToken)object_1).Value<double>((object)"spacing_x_mm"));
						}
						if (((JObject)object_1)["spacing_y_mm"] != null)
						{
							constructionRebar.SpacingY = Math.Max(200.0, ((JToken)object_1).Value<double>((object)"spacing_y_mm"));
						}
						if (((JObject)object_1)["spacing_mm"] != null)
						{
							double spacingY = (constructionRebar.SpacingX = Math.Max(200.0, ((JToken)object_1).Value<double>((object)"spacing_mm")));
							constructionRebar.SpacingY = spacingY;
						}
						if (((JObject)object_1)["bend_length_mm"] != null)
						{
							constructionRebar.BendLength = Math.Max(0.0, ((JToken)object_1).Value<double>((object)"bend_length_mm"));
						}
						if (((JObject)object_1)["bend_enabled"] != null)
						{
							constructionRebar.BendEnabled = ((JToken)object_1).Value<bool>((object)"bend_enabled");
						}
					}
				}
				break;
			}
		case "otherconstruction":
		case "other_construction":
			if (foundationGroupModel_0.OtherConstructionRebarList.Count == 0)
			{
				foundationGroupModel_0.OtherConstructionRebarList.Add(new FoundationMeshLayerSetting());
			}
			{
				foreach (FoundationMeshLayerSetting otherConstructionRebar in foundationGroupModel_0.OtherConstructionRebarList)
				{
					if (otherConstructionRebar != null)
					{
						if (((JObject)object_1)["is_enabled"] != null)
						{
							otherConstructionRebar.IsEnabled = ((JToken)object_1).Value<bool>((object)"is_enabled");
						}
						if (((JObject)object_1)["layer_quantity"] != null)
						{
							otherConstructionRebar.LayerQuantity = Math.Max(1, ((JToken)object_1).Value<int>((object)"layer_quantity"));
						}
						if (((JObject)object_1)["wing_layer_quantity"] != null)
						{
							otherConstructionRebar.WingLayerQuantity = Math.Max(1, ((JToken)object_1).Value<int>((object)"wing_layer_quantity"));
						}
						if (((JObject)object_1)["deep_layer_quantity"] != null)
						{
							otherConstructionRebar.DeepLayerQuantity = Math.Max(1, ((JToken)object_1).Value<int>((object)"deep_layer_quantity"));
						}
						if (((JObject)object_1)["diameter_x"] != null)
						{
							otherConstructionRebar.DiameterX = iduCjMGOXhv(((JToken)object_1).Value<string>((object)"diameter_x"), ilist_0, otherConstructionRebar.DiameterX);
						}
						if (((JObject)object_1)["diameter_y"] != null)
						{
							otherConstructionRebar.DiameterY = iduCjMGOXhv(((JToken)object_1).Value<string>((object)"diameter_y"), ilist_0, otherConstructionRebar.DiameterY);
						}
						if (((JObject)object_1)["diameter"] != null)
						{
							string diameterY = (otherConstructionRebar.DiameterX = iduCjMGOXhv(((JToken)object_1).Value<string>((object)"diameter"), ilist_0, otherConstructionRebar.DiameterX));
							otherConstructionRebar.DiameterY = diameterY;
						}
						if (((JObject)object_1)["spacing_mm"] != null)
						{
							otherConstructionRebar.Spacing = Math.Max(50.0, ((JToken)object_1).Value<double>((object)"spacing_mm"));
						}
						if (((JObject)object_1)["spacing_z"] != null)
						{
							otherConstructionRebar.SpacingZ = ((JToken)object_1).Value<string>((object)"spacing_z") ?? otherConstructionRebar.SpacingZ;
						}
						if (((JObject)object_1)["bend_length_mm"] != null)
						{
							otherConstructionRebar.BendLength = Math.Max(0.0, ((JToken)object_1).Value<double>((object)"bend_length_mm"));
						}
						if (((JObject)object_1)["bend_enabled"] != null)
						{
							otherConstructionRebar.BendEnabled = ((JToken)object_1).Value<bool>((object)"bend_enabled");
						}
					}
				}
				break;
			}
		case "core":
			if (foundationGroupModel_0.CoreRebarSettings != null)
			{
				JpSCmk8cfVa(foundationGroupModel_0.CoreRebarSettings, object_1, ilist_0);
			}
			break;
		}
	}

	private static void ubyCmFLGRIr(FoundationRebarSetting foundationRebarSetting_0, object object_1, IList<string> ilist_0)
	{
		if (((JObject)object_1)["is_enabled"] != null)
		{
			foundationRebarSetting_0.IsEnabled = ((JToken)object_1).Value<bool>((object)"is_enabled");
		}
		if (((JObject)object_1)["diameter"] != null)
		{
			foundationRebarSetting_0.Diameter = iduCjMGOXhv(((JToken)object_1).Value<string>((object)"diameter"), ilist_0, foundationRebarSetting_0.Diameter);
		}
		if (((JObject)object_1)["spacing_mm"] != null)
		{
			foundationRebarSetting_0.Spacing = Math.Max(40.0, ((JToken)object_1).Value<double>((object)"spacing_mm"));
		}
		if (((JObject)object_1)["quantity"] != null)
		{
			foundationRebarSetting_0.Quantity = Math.Max(1, ((JToken)object_1).Value<int>((object)"quantity"));
		}
		if (((JObject)object_1)["wing_quantity"] != null)
		{
			foundationRebarSetting_0.WingQuantity = Math.Max(1, ((JToken)object_1).Value<int>((object)"wing_quantity"));
		}
		if (((JObject)object_1)["deep_quantity"] != null)
		{
			foundationRebarSetting_0.DeepQuantity = Math.Max(1, ((JToken)object_1).Value<int>((object)"deep_quantity"));
		}
		if (((JObject)object_1)["bend_enabled"] != null)
		{
			foundationRebarSetting_0.BendEnabled = ((JToken)object_1).Value<bool>((object)"bend_enabled");
		}
		if (((JObject)object_1)["bend_length_mm"] != null)
		{
			double num = (foundationRebarSetting_0.BendLength = Math.Max(0.0, ((JToken)object_1).Value<double>((object)"bend_length_mm")));
			if (((JObject)object_1)["bend_enabled"] == null)
			{
				foundationRebarSetting_0.BendEnabled = num > 0.0;
			}
		}
		if (((JObject)object_1)["bend_length_inner_mm"] != null)
		{
			foundationRebarSetting_0.BendLengthInner = Math.Max(0.0, ((JToken)object_1).Value<double>((object)"bend_length_inner_mm"));
		}
		if (((JObject)object_1)["start_offset_mm"] != null)
		{
			foundationRebarSetting_0.StartOffset = Math.Max(0.0, ((JToken)object_1).Value<double>((object)"start_offset_mm"));
		}
		if (((JObject)object_1)["end_offset_mm"] != null)
		{
			foundationRebarSetting_0.EndOffset = Math.Max(0.0, ((JToken)object_1).Value<double>((object)"end_offset_mm"));
		}
		if (((JObject)object_1)["shape_type"] != null)
		{
			foundationRebarSetting_0.ShapeType = ((JToken)object_1).Value<string>((object)"shape_type") ?? foundationRebarSetting_0.ShapeType;
		}
	}

	private static void kKdCmYF587h(FoundationGroupModel foundationGroupModel_0, FoundationGroupModel foundationGroupModel_1)
	{
		if (foundationGroupModel_0 == null || foundationGroupModel_1 == null)
		{
			return;
		}
		foundationGroupModel_1.TopRebarList.Clear();
		foreach (FoundationRebarSetting topRebar in foundationGroupModel_0.TopRebarList)
		{
			if (topRebar != null)
			{
				foundationGroupModel_1.TopRebarList.Add(topRebar.rnZnfWLw1mo());
			}
		}
		foundationGroupModel_1.BottomRebarList.Clear();
		foreach (FoundationRebarSetting bottomRebar in foundationGroupModel_0.BottomRebarList)
		{
			if (bottomRebar != null)
			{
				foundationGroupModel_1.BottomRebarList.Add(bottomRebar.rnZnfWLw1mo());
			}
		}
		foundationGroupModel_1.BottomReinforceList.Clear();
		foreach (FoundationReinforceZone bottomReinforce in foundationGroupModel_0.BottomReinforceList)
		{
			if (bottomReinforce != null)
			{
				foundationGroupModel_1.BottomReinforceList.Add(bottomReinforce.vMknfdEeM6W());
			}
		}
		foundationGroupModel_1.SideHorizontalRebarList.Clear();
		foreach (FoundationRebarSetting sideHorizontalRebar in foundationGroupModel_0.SideHorizontalRebarList)
		{
			if (sideHorizontalRebar != null)
			{
				foundationGroupModel_1.SideHorizontalRebarList.Add(sideHorizontalRebar.rnZnfWLw1mo());
			}
		}
		foundationGroupModel_1.SideVerticalRebarList.Clear();
		foreach (FoundationRebarSetting sideVerticalRebar in foundationGroupModel_0.SideVerticalRebarList)
		{
			if (sideVerticalRebar != null)
			{
				foundationGroupModel_1.SideVerticalRebarList.Add(sideVerticalRebar.rnZnfWLw1mo());
			}
		}
		foundationGroupModel_1.ConstructionRebarList.Clear();
		foreach (FoundationChairSetting constructionRebar in foundationGroupModel_0.ConstructionRebarList)
		{
			if (constructionRebar != null)
			{
				foundationGroupModel_1.ConstructionRebarList.Add(constructionRebar.kn7nIlwQIQb());
			}
		}
		foundationGroupModel_1.OtherConstructionRebarList.Clear();
		foreach (FoundationMeshLayerSetting otherConstructionRebar in foundationGroupModel_0.OtherConstructionRebarList)
		{
			if (otherConstructionRebar != null)
			{
				foundationGroupModel_1.OtherConstructionRebarList.Add(otherConstructionRebar.YbrnyPikfXR());
			}
		}
		if (foundationGroupModel_0.CoreRebarSettings != null)
		{
			foundationGroupModel_1.CoreRebarSettings = foundationGroupModel_0.CoreRebarSettings.vM0nyHi60Jh();
		}
	}

	private static List<(FoundationItemModel, FoundationGroupModel)> lVOCmdr45o7(IEnumerable<FoundationGroupModel> ienumerable_0)
	{
		List<(FoundationItemModel, FoundationGroupModel)> list = new List<(FoundationItemModel, FoundationGroupModel)>();
		if (ienumerable_0 != null)
		{
			foreach (FoundationGroupModel item in ienumerable_0)
			{
				if (item?.Foundations != null)
				{
					foreach (FoundationItemModel foundation in item.Foundations)
					{
						if (foundation != null)
						{
							list.Add((foundation, item));
						}
					}
				}
			}
			return list;
		}
		return list;
	}

	private static void zpECmp6bGGW(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, IList<FoundationGroupModel> ilist_0)
	{
		if (foundationSlabDetailingViewModel_0?.PrimaryFoundationRows == null || ilist_0 == null || ilist_0.Count == 0)
		{
			return;
		}
		HashSet<FoundationGroupModel> hashSet = new HashSet<FoundationGroupModel>(ilist_0);
		HashSet<FoundationItemModel> hashSet2 = new HashSet<FoundationItemModel>();
		foreach (FoundationGroupModel item in hashSet)
		{
			if (item?.Foundations == null)
			{
				continue;
			}
			foreach (FoundationItemModel foundation in item.Foundations)
			{
				if (foundation != null)
				{
					hashSet2.Add(foundation);
				}
			}
		}
		foreach (FoundationTreeItem primaryFoundationRow in foundationSlabDetailingViewModel_0.PrimaryFoundationRows)
		{
			if (primaryFoundationRow?.Parent != null)
			{
				primaryFoundationRow.IsSelected = hashSet2.Contains(primaryFoundationRow.Parent);
			}
		}
	}

	private static int qwICmtZBIo9(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, IEnumerable<FoundationGroupModel> ienumerable_0)
	{
		string string_ = (string.IsNullOrWhiteSpace(foundationSlabDetailingViewModel_0.ConfigFolderPath) ? FoundationSlabConfigStorage.RR8ij4GSjuL() : foundationSlabDetailingViewModel_0.ConfigFolderPath);
		int num = 0;
		foreach (FoundationGroupModel item in ienumerable_0)
		{
			if (item?.Foundations == null)
			{
				continue;
			}
			foreach (FoundationItemModel foundation in item.Foundations)
			{
				if (foundation != null && !string.IsNullOrWhiteSpace(foundation.Mark))
				{
					FoundationSlabConfigData foundationSlabConfigData = SqdCmz50pkL(foundationSlabDetailingViewModel_0, item, foundation.Mark);
					foundationSlabConfigData.IsTopSwap = foundation.IsTopSwap;
					foundationSlabConfigData.IsBottomSwap = foundation.IsBottomSwap;
					FoundationSlabConfigStorage.h8cijog2IMh(foundationSlabConfigData, string_);
					num++;
				}
			}
		}
		return num;
	}

	private static FoundationSlabConfigData SqdCmz50pkL(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, FoundationGroupModel foundationGroupModel_0, string string_0)
	{
		FoundationItemModel foundationItemModel = foundationGroupModel_0.Foundations?.FirstOrDefault();
		FoundationSlabConfigData foundationSlabConfigData = new FoundationSlabConfigData
		{
			Mark = string_0,
			CoverTop = (foundationSlabDetailingViewModel_0.Model?.CoverTop ?? 50.0),
			CoverBottom = (foundationSlabDetailingViewModel_0.Model?.CoverBottom ?? 100.0),
			CoverSide = (foundationSlabDetailingViewModel_0.Model?.CoverSide ?? 50.0)
		};
		FoundationSlabModel model = foundationSlabDetailingViewModel_0.Model;
		object obj;
		if (model == null)
		{
			obj = null;
		}
		else
		{
			obj = model.TopLayerName;
			if (obj != null)
			{
				goto IL_007b;
			}
		}
		obj = "Thép lớp trên";
		goto IL_007b;
		IL_00d0:
		object obj2;
		foundationSlabConfigData.SideVerticalLayerName = (string)obj2;
		FoundationSlabModel model2 = foundationSlabDetailingViewModel_0.Model;
		object obj3;
		if (model2 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = model2.SideHorizontalLayerName;
			if (obj3 != null)
			{
				goto IL_00eb;
			}
		}
		obj3 = "Thép hông ngang";
		goto IL_00eb;
		IL_0098:
		object obj4;
		foundationSlabConfigData.BottomLayerName = (string)obj4;
		FoundationSlabModel model3 = foundationSlabDetailingViewModel_0.Model;
		object obj5;
		if (model3 == null)
		{
			obj5 = null;
		}
		else
		{
			obj5 = model3.ReinforceLayerName;
			if (obj5 != null)
			{
				goto IL_00b3;
			}
		}
		obj5 = "Thép gia cường";
		goto IL_00b3;
		IL_0106:
		object obj6;
		foundationSlabConfigData.ConstructionLayerName = (string)obj6;
		foundationSlabConfigData.IsTopSwap = foundationItemModel?.IsTopSwap ?? false;
		foundationSlabConfigData.IsBottomSwap = foundationItemModel?.IsBottomSwap ?? false;
		foundationSlabConfigData.TopRebarList = foundationGroupModel_0.TopRebarList.Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
		{
			Direction = x.Direction,
			Diameter = x.Diameter,
			Spacing = x.Spacing,
			BendEnabled = x.BendEnabled,
			BendLength = x.BendLength,
			BendLengthInner = x.BendLengthInner,
			IsEnabled = x.IsEnabled
		}).ToList();
		foundationSlabConfigData.BottomRebarList = foundationGroupModel_0.BottomRebarList.Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
		{
			Direction = x.Direction,
			Diameter = x.Diameter,
			Spacing = x.Spacing,
			BendEnabled = x.BendEnabled,
			BendLength = x.BendLength,
			BendLengthInner = x.BendLengthInner,
			IsEnabled = x.IsEnabled
		}).ToList();
		foundationSlabConfigData.BottomReinforceList = foundationGroupModel_0.BottomReinforceList.Select((FoundationReinforceZone x) => new FoundationReinforceConfig
		{
			ZoneName = x.ZoneName,
			ZoneLength = x.ZoneLength,
			ZoneWidth = x.ZoneWidth,
			IsXEnabled = x.IsXEnabled,
			DiameterX = x.DiameterX,
			IsYEnabled = x.IsYEnabled,
			DiameterY = x.DiameterY,
			Spacing = x.Spacing,
			IsEnabled = x.IsEnabled
		}).ToList();
		foundationSlabConfigData.SideVerticalRebarList = foundationGroupModel_0.SideVerticalRebarList.Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
		{
			Direction = x.Direction,
			Diameter = x.Diameter,
			Spacing = x.Spacing,
			BendEnabled = x.BendEnabled,
			BendLength = x.BendLength,
			IsEnabled = x.IsEnabled,
			ShapeType = x.ShapeType
		}).ToList();
		foundationSlabConfigData.SideHorizontalRebarList = foundationGroupModel_0.SideHorizontalRebarList.Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
		{
			Diameter = x.Diameter,
			Spacing = x.Spacing,
			Quantity = x.Quantity,
			WingQuantity = x.WingQuantity,
			DeepQuantity = x.DeepQuantity,
			BendEnabled = x.BendEnabled,
			BendLength = x.BendLength,
			IsEnabled = x.IsEnabled
		}).ToList();
		foundationSlabConfigData.ConstructionRebarList = foundationGroupModel_0.ConstructionRebarList.Select((FoundationChairSetting x) => new FoundationConstructionConfig
		{
			Shape = x.Shape,
			Diameter = x.Diameter,
			Height = x.Height,
			Width = x.Width,
			SpacingX = x.SpacingX,
			SpacingY = x.SpacingY,
			BendLength = x.BendLength,
			IsEnabled = x.IsEnabled
		}).ToList();
		foundationSlabConfigData.OtherConstructionRebarList = foundationGroupModel_0.OtherConstructionRebarList.Select((FoundationMeshLayerSetting x) => new FoundationOtherConstructionConfig
		{
			IsEnabled = x.IsEnabled,
			LayerQuantity = x.LayerQuantity,
			WingLayerQuantity = x.WingLayerQuantity,
			DeepLayerQuantity = x.DeepLayerQuantity,
			SpacingZ = x.SpacingZ,
			DiameterX = x.DiameterX,
			DiameterY = x.DiameterY,
			Spacing = x.Spacing,
			BendLength = x.BendLength
		}).ToList();
		foundationSlabConfigData.CoreRebarSettings = ((foundationGroupModel_0.CoreRebarSettings == null) ? null : new FoundationCoreRebarSettingsConfig
		{
			StepAnchorMode = foundationGroupModel_0.CoreRebarSettings.StepAnchorMode,
			StepTopDevelopmentMultiplier = foundationGroupModel_0.CoreRebarSettings.StepTopDevelopmentMultiplier,
			StepTopFixedLength = foundationGroupModel_0.CoreRebarSettings.StepTopFixedLength,
			PitAnchorMode = foundationGroupModel_0.CoreRebarSettings.PitAnchorMode,
			PitDevelopmentMultiplier = foundationGroupModel_0.CoreRebarSettings.PitDevelopmentMultiplier,
			PitFixedLength = foundationGroupModel_0.CoreRebarSettings.PitFixedLength
		});
		return foundationSlabConfigData;
		IL_007b:
		foundationSlabConfigData.TopLayerName = (string)obj;
		FoundationSlabModel model4 = foundationSlabDetailingViewModel_0.Model;
		if (model4 != null)
		{
			obj4 = model4.BottomLayerName;
			if (obj4 != null)
			{
				goto IL_0098;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "Thép lớp dưới";
		goto IL_0098;
		IL_00b3:
		foundationSlabConfigData.ReinforceLayerName = (string)obj5;
		FoundationSlabModel model5 = foundationSlabDetailingViewModel_0.Model;
		if (model5 != null)
		{
			obj2 = model5.SideVerticalLayerName;
			if (obj2 != null)
			{
				goto IL_00d0;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "Thép hông đứng";
		goto IL_00d0;
		IL_00eb:
		foundationSlabConfigData.SideHorizontalLayerName = (string)obj3;
		FoundationSlabModel model6 = foundationSlabDetailingViewModel_0.Model;
		if (model6 == null)
		{
			obj6 = null;
		}
		else
		{
			obj6 = model6.ConstructionLayerName;
			if (obj6 != null)
			{
				goto IL_0106;
			}
		}
		obj6 = "Thép cấu tạo";
		goto IL_0106;
	}

	private static List<Element> W68CjVhB8Yl(IEnumerable<FoundationGroupModel> ienumerable_0)
	{
		List<Element> list = new List<Element>();
		HashSet<long> hashSet = new HashSet<long>();
		foreach (FoundationGroupModel item in ienumerable_0)
		{
			if (item?.Foundations == null)
			{
				continue;
			}
			foreach (FoundationItemModel foundation in item.Foundations)
			{
				if (foundation?.FoundationElement != null && hashSet.Add(foundation.FoundationElement.Id.HRlnAakAwKx()))
				{
					list.Add(foundation.FoundationElement);
				}
				if (foundation?.CompositeInnerFoundation?.FoundationElement != null && hashSet.Add(foundation.CompositeInnerFoundation.FoundationElement.Id.HRlnAakAwKx()))
				{
					list.Add(foundation.CompositeInnerFoundation.FoundationElement);
				}
			}
		}
		return list;
	}

	private static int AuoCjnQhTMu(Document document_0, IEnumerable<Element> ienumerable_0)
	{
		if (document_0 == null || ienumerable_0 == null)
		{
			return 0;
		}
		HashSet<long> hashSet = new HashSet<long>(from h in ienumerable_0
			where h != null
			select h.Id.HRlnAakAwKx());
		if (hashSet.Count != 0)
		{
			int num = 0;
			{
				foreach (Element item in new FilteredElementCollector(document_0).OfClass(typeof(Rebar)).WhereElementIsNotElementType().ToElements())
				{
					if (item is Rebar rebar && hashSet.Contains(rebar.GetHostId().HRlnAakAwKx()))
					{
						num++;
					}
				}
				return num;
			}
		}
		return 0;
	}

	private static void c8CCjs7HwPd(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, string? filterName)
	{
		if (foundationSlabDetailingViewModel_0?.AvailableRevitTitleBlocks == null || string.IsNullOrWhiteSpace(filterName))
		{
			return;
		}
		string q = filterName.Trim();
		TitleBlockMetrics titleBlockMetrics2 = foundationSlabDetailingViewModel_0.AvailableRevitTitleBlocks.FirstOrDefault((TitleBlockMetrics tb) =>
		{
			if (tb == null)
			{
				return false;
			}
			return (tb.DisplayName ?? "").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || (tb.TypeName ?? "").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || (tb.FamilyName ?? "").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0;
		});
		if (titleBlockMetrics2 != null)
		{
			foundationSlabDetailingViewModel_0.SelectedRevitTitleBlock = titleBlockMetrics2;
		}
	}

	private static JArray urGCjHaQa7b(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, IEnumerable<FoundationGroupModel> ienumerable_0)
	{
		JArray jArray = new JArray();
		foreach (FoundationGroupModel item2 in ienumerable_0)
		{
			if (item2 == null)
			{
				continue;
			}
			FoundationItemModel foundationItemModel = item2.Foundations?.FirstOrDefault();
			JObject jObject = new JObject
			{
				["index"] = item2.Index,
				["name"] = item2.Name ?? "",
				["type_name"] = item2.TypeName ?? "",
				["foundation_count"] = item2.Foundations?.Count ?? 0
			};
			IEnumerable<FoundationItemModel> foundations = item2.Foundations;
			jObject["element_ids"] = new JArray(from f in foundations ?? Enumerable.Empty<FoundationItemModel>()
				where f?.FoundationElement != null
				select f.FoundationElement.Id.HRlnAakAwKx());
			jObject["length_mm"] = Math.Round(foundationItemModel?.Length ?? item2.Length, 0);
			jObject["width_mm"] = Math.Round(foundationItemModel?.Width ?? item2.Width, 0);
			jObject["thickness_mm"] = Math.Round(foundationItemModel?.Thickness ?? item2.Thickness, 0);
			object obj;
			if (foundationItemModel != null)
			{
				obj = foundationItemModel.Type.ToString();
				if (obj != null)
				{
					goto IL_017f;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Slab";
			goto IL_017f;
			IL_017f:
			jObject["foundation_type"] = (string?)obj;
			jObject["has_sloped_chamfer"] = foundationItemModel?.HasSlopedChamferBottom ?? false;
			jObject["has_core_upstand"] = foundationItemModel?.HasCoreUpstand ?? false;
			jObject["has_composite_core"] = foundationItemModel?.HasCompositeCoreStep ?? false;
			jObject["pile_count"] = (foundationItemModel?.DetectedPiles?.Count).GetValueOrDefault();
			jObject["column_neck_count"] = (foundationItemModel?.DetectedColumns?.Count).GetValueOrDefault();
			jObject["beam_count"] = (foundationItemModel?.DetectedBeams?.Count).GetValueOrDefault();
			jObject["cover_top_mm"] = foundationSlabDetailingViewModel_0.Model?.CoverTop ?? 50.0;
			jObject["cover_bottom_mm"] = foundationSlabDetailingViewModel_0.Model?.CoverBottom ?? 100.0;
			jObject["cover_side_mm"] = foundationSlabDetailingViewModel_0.Model?.CoverSide ?? 50.0;
			jObject["top_rebar"] = GGNCjUnSDmp(item2.TopRebarList, "Tắt");
			jObject["bottom_rebar"] = GGNCjUnSDmp(item2.BottomRebarList, "Tắt");
			ObservableCollection<FoundationReinforceZone> bottomReinforceList = item2.BottomReinforceList;
			jObject["bottom_reinforce_count"] = ((bottomReinforceList != null) ? Enumerable.Count(bottomReinforceList, (FoundationReinforceZone r) => r?.IsEnabled ?? false) : 0);
			jObject["side_horizontal_rebar"] = ((item2.SideHorizontalRebarList != null && item2.SideHorizontalRebarList.Any((FoundationRebarSetting r) => r?.IsEnabled ?? false)) ? string.Join("; ", from r in item2.SideHorizontalRebarList
				where r?.IsEnabled ?? false
				select $"{r.Diameter} n={r.WingQuantity} k={r.BendLength:0}") : "Tắt");
			jObject["side_vertical_rebar"] = GGNCjUnSDmp(item2.SideVerticalRebarList, "Tắt");
			jObject["construction_rebar"] = ((item2.ConstructionRebarList != null && item2.ConstructionRebarList.Any((FoundationChairSetting c) => c?.IsEnabled ?? false)) ? string.Join("; ", from c in item2.ConstructionRebarList
				where c?.IsEnabled ?? false
				select $"{c.Shape} {c.Diameter}a{c.SpacingX:0}") : "Tắt");
			JObject item = jObject;
			jArray.Add(item);
		}
		return jArray;
	}

	private static string GGNCjUnSDmp(IEnumerable<FoundationRebarSetting>? list, object object_1)
	{
		if (list != null)
		{
			List<FoundationRebarSetting> list2 = list.Where((FoundationRebarSetting r) => r?.IsEnabled ?? false).ToList();
			if (list2.Count != 0)
			{
				return string.Join("; ", list2.Select((FoundationRebarSetting r) =>
				{
					string value = ((r.BendEnabled && r.BendLength > 0.0) ? $" k={r.BendLength:0}" : "");
					return $"{r.Direction}:{r.Diameter}a{r.Spacing:0}{value}";
				}));
			}
			return (string)object_1;
		}
		return (string)object_1;
	}

	private static FoundationRebarSetting? BvhCjLpHQjE(IEnumerable<FoundationRebarSetting>? list, string string_0)
	{
		return list?.FirstOrDefault((FoundationRebarSetting r) => r != null && string.Equals(r.Direction, string_0, StringComparison.OrdinalIgnoreCase));
	}

	private static string wlnCjC6omgT(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "revit_3d_sheets";
		}
		switch (string_0)
		{
		case "xlsx":
		case "schedule":
		case "export_excel_schedule":
			return "excel";
		case "revit_3d":
		case "mcd_mcn":
		case "create_revit_mcd_mcn":
			return "revit_3d_sheets";
		case "autocad":
		case "cad":
		case "export_autocad_dwg":
			return "autocad_dwg";
		case "preview":
		case "canvas":
			return "preview_canvas";
		case "export_drafting_sheet":
			return "revit_sheet";
		default:
			return string_0;
		case "drafting":
		case "revit_drafting":
			return "drafting_view";
		}
	}

	private static bool bYKCjigZjNi(string? string_0)
	{
		if (string_0 == null)
		{
			return false;
		}
		string text = string_0.Trim().ToLowerInvariant();
		switch (text)
		{
		default:
			return text == "khong";
		case "none":
		case "off":
		case "false":
		case "tat":
		case "tắt":
		case "0":
			return true;
		}
	}

	private static int KEuCjeJhvpn(string? string_0, int int_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return int_0;
		}
		Match match = Regex.Match(string_0, "\\d+");
		if (!match.Success || !int.TryParse(match.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return int_0;
		}
		return result;
	}

	private static double OTtCjlRsY6f(string? string_0, double double_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			Match match = Regex.Match(string_0, "\\d+(?:\\.\\d+)?");
			if (!match.Success || !double.TryParse(match.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) || !(result > 0.0))
			{
				return double_0;
			}
			return result;
		}
		return double_0;
	}

	private static string iduCjMGOXhv(string? inputDia, IList<string>? availDias, object object_1)
	{
		if (!string.IsNullOrWhiteSpace(inputDia))
		{
			return McpUiAutomationHelper.D7oClOPmiUA(McpUiAutomationHelper.MSGCl7H316x(KEuCjeJhvpn(inputDia, 16)), availDias);
		}
		return (string)object_1;
	}

	private static List<long> qfRCj9qPMhM(JToken? token)
	{
		List<long> list = new List<long>();
		if (token != null)
		{
			if (!(token is JArray jArray))
			{
				if (long.TryParse(token.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					list.Add(result);
				}
			}
			else
			{
				foreach (JToken item in jArray)
				{
					if (long.TryParse(item?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
					{
						list.Add(result2);
					}
				}
			}
			return list;
		}
		return list;
	}

	private static List<string> IYJCjxnylBb(JToken? token)
	{
		List<string> list = new List<string>();
		if (token != null)
		{
			if (!(token is JArray jArray))
			{
				string text = token.ToString();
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

	internal static bool wyX1IxwK38E444xwiscm()
	{
		return nkBwKwwKTh00noioj47V == null;
	}
}
