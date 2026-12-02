using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Rebar.Foundation.MongBang;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public static class BeamMcpTools
{
	internal static object Ak1ciOwKL0UEdarNQPIS;

	public static string LhVCMVBQDaT()
	{
		try
		{
			BeamDetailingWindow qEGPovdB3wm = McpUiAutomationHelper.caEClXO7P4U<BeamDetailingWindow>();
			if (qEGPovdB3wm != null)
			{
				return McpUiAutomationHelper.TaGClwl7JjL(() => (!(qEGPovdB3wm.DataContext is BeamDetailingViewModel bqrxpxs4cxAXFyV7QtSo_)) ? string.Empty : BeamWindowMcpTools.pFDCMFkOEL9(qEGPovdB3wm, bqrxpxs4cxAXFyV7QtSo_));
			}
			return string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	[McpToolAttribute("revit_beam_v1_introspect", "Cong cu Truy van Khong Rang Buoc (Unconstrained Introspection) cho Tool Ve Thep Dam V1: Doc toan ven 100% trang thai Lossless JSON khong cat bot cua tat ca nhom dam (mode='state', mac dinh tra ve toan bo 100% nhom dam khop dieu kien kem VirtualSupports, DropInfos, Curved/Spline, 100% thuoc tinh RebarSetModel & StructuralStirrupList, Cai dat chung, Ma tran Neo 12 o, Shop Settings, Schedule Rows, va Canh bao TCVN), hoac truy van Schema Reflection dong (mode='schema'), Danh muc Revit Catalogs live (mode='catalogs': BarDiameters, RebarShapes, HookTypes, TitleBlocks, Templates, Sheets), hoac so sanh CSDL SQLite .htrebar DESIGN vs DETAILING & Bang tinh 29 cot day du (mode='db_layers').", "{\"type\":\"object\",\"properties\":{\"mode\":{\"type\":\"string\",\"description\":\"Che do truy van: 'state' (mac dinh), 'schema' (reflection toan bo thuoc tinh & enum cua V1), 'catalogs' (danh muc duong kinh, shape, hook, khung ten, view template, sheet), 'db_layers' (kiem tra DESIGN vs DETAILING trong .htrebar & bang tinh 29 cot), hoac 'all'\"},\"group_selector\":{\"type\":\"object\",\"description\":\"Bo loc nhom dam linh hoat\",\"properties\":{\"apply_scope\":{\"type\":\"string\",\"description\":\"'selected_or_current', 'level', 'primary_beams', 'secondary_beams', 'mcd_mcn_only', 'mcn_only', 'checked_shop', 'all'\"},\"beam_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"beam_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"mark_regex\":{\"type\":\"string\",\"description\":\"Bieu thuc Regex loc ten dam, vi du '^D2-(1|2|5)$'\"},\"level_name\":{\"type\":\"string\"},\"structural_role\":{\"type\":\"string\",\"description\":\"'primary' hoac 'secondary'\"},\"detail_mode\":{\"type\":\"string\",\"description\":\"'McdAndMcn', 'McnOnly', 'None'\"}}},\"beam_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"beam_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"level_name\":{\"type\":\"string\"},\"include_paths\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach phan muc can lay (de trong = lay tat ca 100%): 'spans', 'virtual_supports', 'drops', 'secondary_beams', 'rebar_sets', 'structural_stirrups', 'general_settings', 'anchor_matrix', 'shop_settings', 'schedule_rows', 'validation'\"},\"layer\":{\"type\":\"string\",\"description\":\"Khi mode='db_layers': 'detailing' (mac dinh) hoac 'design'\"},\"db_path\":{\"type\":\"string\",\"description\":\"Duong dan file .htrebar tuy chon\"},\"offset\":{\"type\":\"integer\",\"description\":\"Vi tri bat dau tuy chon (mac dinh 0)\"},\"limit\":{\"type\":\"integer\",\"description\":\"Gioi han tuy chon (mac dinh 0 = tra ve toan bo 100% khong gioi han)\"},\"reload_model\":{\"type\":\"boolean\",\"description\":\"Quet lai hinh hoc tu Revit neu true, mac dinh false\"},\"open_window\":{\"type\":\"boolean\",\"description\":\"Mo cua so V1 neu chua mo, mac dinh true\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG giao dien V1 dinh kem ket qua, mac dinh false\"}}}", RequiresTransaction = false)]
	public static void uJnCMn76tyZ(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		BeamWindowMcpTools.tGvCMdmFCBt(jobject_0, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("revit_beam_v1_mutate", "Cong cu Bien doi Van nang Khong Rang Buoc (Universal Path & Predicate Mutator) cho Tool Ve Thep Dam V1: Cho phep AI set/update/add/insert/remove/clear/clone BAT KY thuoc tinh hoac danh sach con nao tren BeamDetailingViewModel (VM.*), BeamGroupModel, Spans[i], VirtualSupports, DropInfos, SecondaryBeams, RebarSets[predicate], StructuralStirrupList[predicate], TitleBlock.*, va Schedule.Rows[*] voi 0% gioi han lop thep (L1..Ln), 0% gioi han so thanh/duong kinh/neo thu cong, tu dong phan giai RebarShape/RebarHookType/Enum va tu dong khoa IsAutoAnchor=false khi chinh neo thu cong.", "{\"type\":\"object\",\"properties\":{\"group_selector\":{\"type\":\"object\",\"description\":\"Bo loc nhom dam muc tieu (de trong = dam dang chon tren V1)\",\"properties\":{\"apply_scope\":{\"type\":\"string\"},\"beam_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"beam_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"mark_regex\":{\"type\":\"string\"},\"level_name\":{\"type\":\"string\"},\"structural_role\":{\"type\":\"string\"},\"detail_mode\":{\"type\":\"string\"}}},\"beam_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"beam_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"level_name\":{\"type\":\"string\"},\"index_base\":{\"type\":\"integer\",\"description\":\"He chi so cho [i] thuan tuy: 0 (mac dinh, 0-based) hoac 1 (1-based). Khuyen nghi dung 0-based hoac bieu thuc dieu kien [SpanNumber==1], [Type=='TopAdd' && StartSupportIndex==1]\"},\"mutations\":{\"type\":\"array\",\"description\":\"Danh sach cac thao tac dot bien tuan tu\",\"items\":{\"type\":\"object\",\"properties\":{\"op\":{\"type\":\"string\",\"description\":\"'set' (mac dinh), 'update', 'add', 'insert', 'remove', 'clear', 'clone'\"},\"path\":{\"type\":\"string\",\"description\":\"Duong dan + dieu kien loc, vi du: 'VM.ConcreteCover', 'Cover', 'RebarSets[0]', 'RebarSets[Type==\\'TopAdd\\' && StartSupportIndex==1]', 'RebarSets', 'Spans[0].VirtualSupports', 'StructuralStirrupList[SpanIndex==0].DefinedPairs'\"},\"value\":{\"description\":\"Gia tri moi (so, chuoi, bool, mang hoac object chua cac thuoc tinh can gan/tao moi)\"},\"insert_index\":{\"type\":\"integer\",\"description\":\"Vi tri chen 0-based khi op='insert'\"}}}},\"recalculate_auto_anchors\":{\"type\":\"boolean\",\"description\":\"Chi tinh lai neo cho cac thanh dang de IsAutoAnchor=true, mac dinh true\"},\"save_config\":{\"type\":\"boolean\",\"description\":\"Luu ngay cau hinh nhom dam sau khi sua, mac dinh true\"},\"create_3d_rebar\":{\"type\":\"boolean\",\"description\":\"Tao/cap nhat ngay thep 3D Revit sau khi dot bien, mac dinh false\"},\"rebar_types_filter\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Neu create_3d_rebar=true, chi tao cac loai thanh nay (vd ['TopMain','BottomMain','Stirrup']), de trong = tao tat ca\"},\"create_structural_stirrup\":{\"type\":\"boolean\"},\"switch_to_tab\":{\"type\":\"integer\",\"description\":\"0..3\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG Canvas V1 sau khi dot bien, mac dinh false\"}},\"required\":[\"mutations\"]}", RequiresTransaction = false)]
	public static void bsjCMsOxsb3(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		BeamWindowMcpTools.gL4CMp349ab(jobject_0, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("revit_beam_v1_execute", "Cong cu Thuc thi Quy trinh & Hanh dong Phi Hop Thoai (Non-Modal Action & Workflow Executor) cho Tool Ve Thep Dam V1: Thuc thi 100% tinh nang nang cao cua V1 ma khong bi chan boi hop thoai Modal — bao gom 'open_or_rescan' (tuy bien SupportScanOptions Cot/Vach/Dam/Mong), 'topology_action' (them/xoa Goi, Goi ao, Dam phu DP, tach nhom dam, sao chep cau hinh), 'quick_layout_unconstrained' (anh xa 100% BeamQuickLayoutViewModel + lop >= 4), 'smart_lap_splice' (tu dong cat noi thep chu > 11.7m voi chieu dai noi 40d/30d va vung dai LapZone), 'clear_rebar' (xoa thep theo 4 pham vi + xoa DB/file/thep 3D Revit), 'spreadsheet_and_persistence' (doc/sua Bang tinh 29 cot, dong bo DESIGN->DETAILING, xuat Excel), va 'generate_3d_and_export' (tao 3D co loc RebarTypeCheckList, xuat Sheet, MCD/MCN tuy chinh, AutoCAD Iso_HT, Excel Schedule).", "{\"type\":\"object\",\"properties\":{\"action\":{\"type\":\"string\",\"description\":\"Ten hanh dong chinh: 'open_or_rescan', 'topology_action', 'quick_layout_unconstrained', 'smart_lap_splice', 'clear_rebar', 'spreadsheet_and_persistence', 'generate_3d_and_export'\"},\"sub_action\":{\"type\":\"string\",\"description\":\"Hanh dong phu chi tiet theo tung nhom action (vd: 'delete_dp', 'add_dp_at_mm', 'add_virtual_support_at_mm', 'copy_config_to_groups', 'read_rows', 'update_rows_and_commit', 'sync_design_to_detailing', 'create_3d_rebar', 'export_drafting_sheet', 'create_revit_mcd_mcn', 'export_autocad_dwg', 'export_excel_schedule')\"},\"group_selector\":{\"type\":\"object\",\"properties\":{\"apply_scope\":{\"type\":\"string\"},\"beam_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"beam_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"mark_regex\":{\"type\":\"string\"},\"level_name\":{\"type\":\"string\"},\"structural_role\":{\"type\":\"string\"}}},\"beam_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"beam_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"level_name\":{\"type\":\"string\"},\"scan_options\":{\"type\":\"object\",\"properties\":{\"include_columns\":{\"type\":\"boolean\"},\"include_walls\":{\"type\":\"boolean\"},\"include_beams\":{\"type\":\"boolean\"},\"include_foundations\":{\"type\":\"boolean\"},\"prioritize_foundation_over_column\":{\"type\":\"boolean\"},\"only_active_view\":{\"type\":\"boolean\"}}},\"support_indices\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"dp_indices\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"span_index\":{\"type\":\"integer\"},\"split_at_span\":{\"type\":\"integer\"},\"offset_mm\":{\"type\":\"number\"},\"width_mm\":{\"type\":\"number\"},\"height_mm\":{\"type\":\"number\"},\"destination_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"quick_layout_properties\":{\"type\":\"object\",\"description\":\"Bat ky thuoc tinh nao cua BeamQuickLayoutViewModel\"},\"extra_unconstrained_layers\":{\"type\":\"array\",\"items\":{\"type\":\"object\"}},\"max_bar_length_mm\":{\"type\":\"number\",\"description\":\"Chieu dai thanh toi da khi action='smart_lap_splice', mac dinh 11700\"},\"top_lap_multiplier\":{\"type\":\"number\",\"description\":\"He so noi thep tren, mac dinh 40 (40d)\"},\"bottom_lap_multiplier\":{\"type\":\"number\",\"description\":\"He so noi thep duoi, mac dinh 30 (30d)\"},\"lap_length_mm\":{\"type\":\"number\"},\"enable_lap_stirrup_zone\":{\"type\":\"boolean\"},\"clear_scope\":{\"type\":\"string\",\"description\":\"Khi action='clear_rebar': 'CurrentBeam', 'SelectedGroups', 'CurrentLevel', 'AllProject'\"},\"clear_rebar_config\":{\"type\":\"boolean\"},\"reset_support_geometry\":{\"type\":\"boolean\"},\"clear_extensible_storage\":{\"type\":\"boolean\"},\"clear_disk_files\":{\"type\":\"boolean\"},\"delete_3d_revit_rebars\":{\"type\":\"boolean\"},\"layer\":{\"type\":\"string\",\"description\":\"'detailing' hoac 'design'\"},\"db_path\":{\"type\":\"string\"},\"file_path\":{\"type\":\"string\"},\"row_edits\":{\"type\":\"array\",\"items\":{\"type\":\"object\"}},\"rebar_types_filter\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"create_structural_stirrup\":{\"type\":\"boolean\"},\"mcd_options\":{\"type\":\"object\"},\"title_block_name\":{\"type\":\"string\"},\"title_block_padding\":{\"type\":\"object\"},\"drafting_view_template\":{\"type\":\"string\"},\"create_3d_rebar\":{\"type\":\"boolean\"},\"capture_preview\":{\"type\":\"boolean\"}},\"required\":[\"action\"]}", RequiresTransaction = false)]
	public static void FDOCMHpNLOE(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		BeamWindowMcpTools.W4wCMtLE4hp(jobject_0, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("revit_beam_v1_inspect", "Module 1 (Tool Ve Thep Dam V1): Mo hoac ket noi truc tiep cua so 'HT Structural - Bo tri Thep Dam Chi Tiet' (V1), nap dam theo lua chon/ID/Mark/Tang va phan tich day du so do truyen tai (Dam chinh goi Cot/Vach vs Dam phu 100% goi Dam), nhip Lmax/h, dam phu (DP) va bo thep hien tai.", "{\"type\":\"object\",\"properties\":{\"scope\":{\"type\":\"string\",\"description\":\"Pham vi nap dam neu cua so V1 chua mo hoac can nap lai: 'selected' (mac dinh), 'level', 'active_view', 'all'\"},\"beam_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ElementId dam cu the (tuy chon)\"},\"beam_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach Mark dam can kiem tra hoac chon, vi du ['D2-8']\"},\"level_name\":{\"type\":\"string\",\"description\":\"Ten tang can loc hoac nap, vi du 'T2', 'T3', 'Tầng 3'\"},\"select_mark\":{\"type\":\"string\",\"description\":\"Chon ngay dam co Mark nay tren giao dien V1\"},\"tab_index\":{\"type\":\"integer\",\"description\":\"Chuyen sang Tab tren cua so V1: 0=Mat Bang, 1=Chi Tiet 3D/Mat Dung, 2=Shop Drawing, 3=Thong Ke Excel\"},\"offset\":{\"type\":\"integer\",\"description\":\"Vi tri bat dau tuy chon, mac dinh 0\"},\"limit\":{\"type\":\"integer\",\"description\":\"Gioi han tuy chon (mac dinh 0 = tra ve toan bo 100% nhom dam khong gioi han)\"},\"reload_model\":{\"type\":\"boolean\",\"description\":\"Bat buoc quet lai hinh hoc tu Revit ke ca khi cua so V1 dang mo, mac dinh false\"},\"open_window\":{\"type\":\"boolean\",\"description\":\"Hien thi cua so Tool Ve Thep Dam V1 tren man hinh, mac dinh true\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG giao dien Canvas V1 gui vao khung Chat AI, mac dinh false\"}}}", RequiresTransaction = false)]
	public static void pXBCMUFswIo(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			BeamDetailingViewModel R4APkrqfiaw;
			BeamDetailingModel model;
			List<BeamGroupModel> list;
			List<BeamGroupModel> list2;
			List<BeamGroupModel> list3;
			JArray jArray;
			StringBuilder stringBuilder;
			JObject data;
			object obj;
			if (uiapplication_0?.ActiveUIDocument != null && document_0 != null)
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
				bool bool_ = flag ?? true;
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
					JToken? jToken3 = jObject3["capture_preview"];
					flag4 = ((jToken3 != null) ? new bool?(jToken3.Value<bool>()) : ((bool?)null));
				}
				flag3 = flag4;
				bool valueOrDefault2 = flag3 == true;
				if (!hgICM9tMqws(jobject_0, uiapplication_0, document_0, bool_, valueOrDefault, out var tu6LBSsbohRDsb059DZY_, out R4APkrqfiaw, out model, out var vCjPkXlNxwx, out var string_))
				{
					mcpToolResult_0.Error = string_;
					return;
				}
				bThCMBBrMQZ(R4APkrqfiaw, uiapplication_0.ActiveUIDocument, () =>
				{
					JObject jObject6 = jobject_0;
					object obj2;
					if (jObject6 == null)
					{
						obj2 = null;
					}
					else
					{
						JToken? jToken6 = jObject6["level_name"];
						obj2 = ((jToken6 != null) ? jToken6.Value<string>() : null);
					}
					string text3 = (string)obj2;
					if (!string.IsNullOrWhiteSpace(text3))
					{
						tvJCMwlq2yd(R4APkrqfiaw, text3);
					}
					else if (vCjPkXlNxwx.Count > 0 && !string.IsNullOrWhiteSpace(vCjPkXlNxwx[0].LevelName))
					{
						tvJCMwlq2yd(R4APkrqfiaw, vCjPkXlNxwx[0].LevelName);
					}
					JObject jObject7 = jobject_0;
					object obj3;
					if (jObject7 == null)
					{
						obj3 = null;
					}
					else
					{
						JToken? jToken7 = jObject7["select_mark"];
						obj3 = ((jToken7 == null) ? null : jToken7.Value<string>());
					}
					string text4 = (string)obj3;
					if (string.IsNullOrWhiteSpace(text4))
					{
						if (vCjPkXlNxwx.Count > 0 && (R4APkrqfiaw.SelectedGroup == null || !vCjPkXlNxwx.Contains(R4APkrqfiaw.SelectedGroup)))
						{
							ntkCMhdeDN7(R4APkrqfiaw, vCjPkXlNxwx[0]);
						}
					}
					else
					{
						BeamDetailingModel mjJ5FRnvP6vIa9YZPf8k_ = model;
						JObject jObject8 = jobject_0;
						object string_2;
						if (jObject8 != null)
						{
							JToken? jToken8 = jObject8["level_name"];
							string_2 = ((jToken8 != null) ? jToken8.Value<string>() : null);
						}
						else
						{
							string_2 = null;
						}
						BeamGroupModel beamGroupModel = I5YCMgobEE2(mjJ5FRnvP6vIa9YZPf8k_, text4, (string)string_2).FirstOrDefault();
						if (beamGroupModel != null)
						{
							ntkCMhdeDN7(R4APkrqfiaw, beamGroupModel);
						}
					}
					if (jobject_0?["tab_index"] != null)
					{
						int selectedCanvasTabIndex = Math.Max(0, Math.Min(3, jobject_0.Value<int>("tab_index")));
						R4APkrqfiaw.SelectedCanvasTabIndex = selectedCanvasTabIndex;
					}
					jq5CM0WvMae(R4APkrqfiaw);
				});
				list = ((vCjPkXlNxwx.Count > 0) ? vCjPkXlNxwx : model.BeamGroups.ToList());
				list2 = list.Where(GEMCMQSOk7n).ToList();
				list3 = list.Where((BeamGroupModel g) => !GEMCMQSOk7n(g)).ToList();
				JObject jObject4 = jobject_0;
				int? num;
				if (jObject4 == null)
				{
					num = null;
				}
				else
				{
					JToken? jToken4 = jObject4["offset"];
					num = ((jToken4 != null) ? new int?(jToken4.Value<int>()) : ((int?)null));
				}
				int? num2 = num;
				int num3 = Math.Max(0, num2.GetValueOrDefault());
				JObject jObject5 = jobject_0;
				int? num4;
				if (jObject5 != null)
				{
					JToken? jToken5 = jObject5["limit"];
					num4 = ((jToken5 != null) ? new int?(jToken5.Value<int>()) : ((int?)null));
				}
				else
				{
					num4 = null;
				}
				num2 = num4;
				int valueOrDefault3 = num2.GetValueOrDefault();
				int count = ((valueOrDefault3 <= 0) ? int.MaxValue : valueOrDefault3);
				List<BeamGroupModel> list4 = list.Skip(num3).Take(count).ToList();
				jArray = new JArray();
				stringBuilder = new StringBuilder();
				string text = list.Select((BeamGroupModel g) => g.LevelName).FirstOrDefault((string l) => !string.IsNullOrWhiteSpace(l)) ?? R4APkrqfiaw.SelectedFloorPlanLevel ?? "Hiện tại";
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(51, 2, stringBuilder2);
				handler.AppendLiteral("Đã kết nối Tool Vẽ Thép Dầm V1 — Tầng ");
				handler.AppendFormatted(text);
				handler.AppendLiteral(" (");
				handler.AppendFormatted(list.Count);
				handler.AppendLiteral(" nhóm dầm):");
				stringBuilder3.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder2);
				handler.AppendLiteral("\ud83d\udccc Phân tích Sơ đồ Truyền tải tự động (Tầng ");
				handler.AppendFormatted(text);
				handler.AppendLiteral("):");
				stringBuilder4.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(38, 2, stringBuilder2);
				handler.AppendLiteral("  • DẦM CHÍNH (Gối Cột/Vách — ");
				handler.AppendFormatted(list2.Count);
				handler.AppendLiteral(" nhóm): ");
				handler.AppendFormatted((list2.Count <= 0) ? "Không có" : string.Join(", ", list2.Select((BeamGroupModel g) => g.Name + "(" + g.SectionDisplayText + ")")));
				stringBuilder5.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(36, 2, stringBuilder2);
				handler.AppendLiteral("  • DẦM PHỤ (100% Gối Dầm — ");
				handler.AppendFormatted(list3.Count);
				handler.AppendLiteral(" nhóm): ");
				handler.AppendFormatted((list3.Count <= 0) ? "Không có" : string.Join(", ", list3.Select((BeamGroupModel g) => g.Name + "(" + g.SectionDisplayText + ")")));
				stringBuilder6.AppendLine(ref handler);
				foreach (BeamGroupModel item in list4)
				{
					jArray.Add(IctCMSph5Ma(R4APkrqfiaw, item));
					int value = ((item.Spans != null) ? item.Spans.Count : 0);
					int num5 = ((item.SecondaryBeams != null) ? item.SecondaryBeams.Count : 0);
					string value2 = ((!GEMCMQSOk7n(item)) ? "DẦM PHỤ" : "DẦM CHÍNH");
					double num6 = ((item.Spans != null && item.Spans.Count > 0) ? item.Spans.Max((BeamSpanModel s) => s.Length) : 0.0);
					double value3 = ((item.BeamHeight <= 1.0) ? 0.0 : (num6 / item.BeamHeight));
					string value4 = ((item.Spans == null || item.Spans.Count <= 0) ? "-" : string.Join(" + ", item.Spans.Select((BeamSpanModel s, int idx) => $"N{idx + 1}:{Math.Round(s.Length):0}mm({Math.Round(s.Width):0}x{Math.Round(s.Height):0})")));
					string value5 = sueCMyv1QoO(item);
					stringBuilder.AppendLine($"• {item.Name} [{item.LevelName}] [{value2} | Lmax/h={value3:0.0}]: {value} nhịp [{value4}] | Gối: {value5}" + ((num5 <= 0) ? "" : $" | Đỡ DP: {num5} vị trí") + " | Thép: " + p7cCMI8LEym(item));
				}
				if (num3 + list4.Count < list.Count)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder7 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(51, 2, stringBuilder2);
					handler.AppendLiteral("... và ");
					handler.AppendFormatted(list.Count - (num3 + list4.Count));
					handler.AppendLiteral(" nhóm dầm khác (truyền offset=");
					handler.AppendFormatted(num3 + list4.Count);
					handler.AppendLiteral(" để xem tiếp).");
					stringBuilder7.AppendLine(ref handler);
				}
				if (valueOrDefault2 && tu6LBSsbohRDsb059DZY_ != null)
				{
					string text2 = AxCCM2ZqFvY(tu6LBSsbohRDsb059DZY_, R4APkrqfiaw, "BeamV1_Inspect");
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
				mcpToolResult_0.Data["window_open"] = tu6LBSsbohRDsb059DZY_ != null;
				mcpToolResult_0.Data["level_name"] = text;
				data = mcpToolResult_0.Data;
				BeamGroupModel selectedGroup = R4APkrqfiaw.SelectedGroup;
				if (selectedGroup != null)
				{
					obj = selectedGroup.Name;
					if (obj != null)
					{
						goto IL_069c;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_069c;
			}
			mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
			return;
			IL_069c:
			data["selected_group"] = (string?)obj;
			mcpToolResult_0.Data["active_tab_index"] = R4APkrqfiaw.SelectedCanvasTabIndex;
			mcpToolResult_0.Data["total_groups_loaded"] = model.BeamGroups.Count;
			mcpToolResult_0.Data["inspected_count"] = list.Count;
			mcpToolResult_0.Data["primary_beam_marks"] = new JArray(list2.Select((BeamGroupModel g) => g.Name));
			mcpToolResult_0.Data["secondary_beam_marks"] = new JArray(list3.Select((BeamGroupModel g) => g.Name));
			mcpToolResult_0.Data["groups"] = jArray;
			mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_beam_v1_inspect: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_beam_v1_modify_supports", "Module 2 (Tool Ve Thep Dam V1): Chinh sua ket cau nhip/goi va phan loai tren Tab 1 & Tab 2: chuyen goi dam thanh Dam Phu (DP) de thep chay thong suot + treo dai, chuyen DP ve Goi, chuyen Goi Ao, xoa goi gop nhip, khoi phuc nhip goc, tach chuoi dam dong truc tai nhip N, hoac dat che do trien khai (MCD+MCN / Chi MCN / Bo qua / AutoClassify).", "{\"type\":\"object\",\"properties\":{\"action\":{\"type\":\"string\",\"description\":\"Hanh dong: 'convert_to_dp' (Goi -> Dam phu DP), 'convert_dp_to_support' (DP -> Goi), 'convert_to_virtual_support' (Goi -> Goi ao), 'delete_support' (Xoa goi gop nhip), 'restore_original_spans' (Khoi phuc nhip goc), 'split_collinear_group' (Tach chuoi dam tai nhip split_at_span), 'set_detail_mode' (Doi che do MCD+MCN / Chi MCN)\"},\"beam_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach Mark dam muc tieu (de trong = dam dang chon trong V1)\"},\"beam_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"level_name\":{\"type\":\"string\"},\"apply_all_in_level\":{\"type\":\"boolean\",\"description\":\"Ap dung cho toan bo dam trong tang hien tai (huu ich voi convert_to_dp all_beam_supports hoac set_detail_mode)\"},\"support_indices\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach chi so Goi (1-based: 2 la Goi 2, 3 la Goi 3...) can chuyen thanh DP / Goi ao / Xoa\"},\"all_beam_supports\":{\"type\":\"boolean\",\"description\":\"Tu dong chuyen tat ca goi la Dam (khong phai Cot/Vach) thanh Dam phu DP, mac dinh false\"},\"dp_indices\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach chi so Dam phu DP (1-based: 1 la DP 1...) can chuyen nguoc ve Goi\"},\"split_at_span\":{\"type\":\"integer\",\"description\":\"Chi so nhip (1-based, >= 2) de tach chuoi dam dong truc thanh 2 dam rieng biet\"},\"detail_mode\":{\"type\":\"string\",\"description\":\"Khi action='set_detail_mode': 'McdAndMcn', 'McnOnly', 'None', hoac 'AutoClassify'\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG Canvas sau khi chinh sua, mac dinh false\"}},\"required\":[\"action\"]}", RequiresTransaction = false)]
	public static void J8XCMLMpak7(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (uiapplication_0?.ActiveUIDocument == null || document_0 == null)
			{
				mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
				return;
			}
			JObject jObject = jobject_0;
			object obj;
			if (jObject == null)
			{
				obj = null;
			}
			else
			{
				JToken? jToken = jObject["action"];
				if (jToken == null)
				{
					obj = null;
				}
				else
				{
					obj = jToken.Value<string>();
					if (obj != null)
					{
						goto IL_03a7;
					}
				}
			}
			obj = "";
			goto IL_03a7;
			IL_0195:
			List<BeamGroupModel> o7aPkItBV6y;
			if (o7aPkItBV6y.Count == 0)
			{
				mcpToolResult_0.Error = "Khong xac dinh duoc nhom dam muc tieu trong Tool V1.";
				return;
			}
			List<int> Wk0PkSCadn4 = GoRCMErTj5c(jobject_0?["support_indices"]);
			List<int> qSrPkuB0UAl = GoRCMErTj5c(jobject_0?["dp_indices"]);
			JObject jObject2 = jobject_0;
			bool? flag;
			if (jObject2 == null)
			{
				flag = null;
			}
			else
			{
				JToken? jToken2 = jObject2["all_beam_supports"];
				flag = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
			}
			bool? flag2 = flag;
			bool gEAPkyYFoJM = flag2 == true;
			int M3aPk88kiIN = 0;
			List<string> dFJPk5BonkZ = new List<string>();
			BeamDetailingViewModel BmnPkWF549D;
			string dWLPkfvglkQ;
			string NioPk1kkgP0;
			bThCMBBrMQZ(BmnPkWF549D, uiapplication_0.ActiveUIDocument, () =>
			{
				object obj3;
				if (dWLPkfvglkQ == "convert_to_dp")
				{
					foreach (BeamGroupModel item in o7aPkItBV6y)
					{
						item.eAUnbu0d0oI();
						int num = 0;
						num = ((!gEAPkyYFoJM && Wk0PkSCadn4.Count != 0) ? TwDCMPaG3Vv(BmnPkWF549D, item, Wk0PkSCadn4) : ((McpUiAutomationHelper.P3SCl2S5AqM(BmnPkWF549D, typeof(BeamDetailingViewModel), "ConvertSupportsToSecondaryForGroup", item) is int num2) ? num2 : 0));
						if (num > 0)
						{
							M3aPk88kiIN += num;
							dFJPk5BonkZ.Add($"{item.Name}: chuyển {num} gối thành Dầm phụ (còn {item.Spans.Count} nhịp, {item.SecondaryBeams.Count} DP)");
						}
					}
				}
				else if (!(dWLPkfvglkQ == "convert_dp_to_support"))
				{
					if (dWLPkfvglkQ == "convert_to_virtual_support")
					{
						foreach (BeamGroupModel item2 in o7aPkItBV6y)
						{
							if (Wk0PkSCadn4.Count != 0)
							{
								item2.eAUnbu0d0oI();
								ntkCMhdeDN7(BmnPkWF549D, item2);
								List<BeamDetailingViewModel.SIoXit3SZs7CQ6b6iujt> list = BmnPkWF549D.SupportDisplayList.Where((BeamDetailingViewModel.SIoXit3SZs7CQ6b6iujt s) => Wk0PkSCadn4.Contains(s.Index + 1)).ToList();
								if (list.Count > 0)
								{
									McpUiAutomationHelper.P3SCl2S5AqM(BmnPkWF549D, typeof(BeamDetailingViewModel), "ConvertSupportsToVirtual", list);
									M3aPk88kiIN += list.Count;
									dFJPk5BonkZ.Add($"{item2.Name}: chuyển {list.Count} gối thành Gối ảo (còn {item2.Spans.Count} nhịp)");
								}
							}
						}
					}
					else if (!(dWLPkfvglkQ == "delete_support"))
					{
						if (dWLPkfvglkQ == "restore_original_spans")
						{
							foreach (BeamGroupModel item3 in o7aPkItBV6y)
							{
								item3.RtUnb1Thv0Z();
								M3aPk88kiIN++;
								GWbCMXyt2yC(BmnPkWF549D, item3);
								dFJPk5BonkZ.Add($"{item3.Name}: khôi phục {item3.Spans.Count} nhịp gốc từ Revit");
							}
						}
						else if (dWLPkfvglkQ == "split_collinear_group")
						{
							JObject jObject6 = jobject_0;
							int? num3;
							if (jObject6 == null)
							{
								num3 = null;
							}
							else
							{
								JToken? jToken6 = jObject6["split_at_span"];
								num3 = ((jToken6 != null) ? new int?(jToken6.Value<int>()) : ((int?)null));
							}
							int num4 = num3 ?? 2;
							BeamGroupModel beamGroupModel = o7aPkItBV6y[0];
							int num5 = num4 - 1;
							if (num5 <= 0 || num5 >= beamGroupModel.Spans.Count)
							{
								NioPk1kkgP0 = $"Chi so split_at_span={num4} khong hop le (dam {beamGroupModel.Name} co {beamGroupModel.Spans.Count} nhip, can >= 2 va <= {beamGroupModel.Spans.Count}).";
								return;
							}
							BeamSpanTreeItem nBwI7vnBXrrX1Citw5O5 = new BeamSpanTreeItem
							{
								GroupIndex = beamGroupModel.Index,
								SpanIndex = num5
							};
							McpUiAutomationHelper.P3SCl2S5AqM(BmnPkWF549D, typeof(BeamDetailingViewModel), "ExecuteSplitCollinearGroup", nBwI7vnBXrrX1Citw5O5);
							auGCMGhWHrA(BmnPkWF549D);
							M3aPk88kiIN = 1;
							dFJPk5BonkZ.Add($"Đã tách chuỗi dầm {beamGroupModel.Name} tại nhịp {num4} thành {beamGroupModel.Name}a và {beamGroupModel.Name}b.");
						}
						else
						{
							if (dWLPkfvglkQ == "set_detail_mode")
							{
								JObject jObject7 = jobject_0;
								if (jObject7 != null)
								{
									JToken? jToken7 = jObject7["detail_mode"];
									if (jToken7 != null)
									{
										obj3 = jToken7.Value<string>();
										if (obj3 != null)
										{
											goto IL_0596;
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
								obj3 = "McdAndMcn";
								goto IL_0596;
							}
							if (!(dWLPkfvglkQ == "delete_dp"))
							{
								NioPk1kkgP0 = "Action '" + dWLPkfvglkQ + "' khong hop le.";
								return;
							}
							foreach (BeamGroupModel item4 in o7aPkItBV6y)
							{
								List<SecondaryBeamInfo> list2 = item4.SecondaryBeams.OrderBy((SecondaryBeamInfo s) => s.CenterParam).ToList();
								int num6 = 0;
								if (qSrPkuB0UAl.Count == 0)
								{
									num6 = item4.SecondaryBeams.Count;
									item4.SecondaryBeams.Clear();
								}
								else
								{
									foreach (int item5 in from x in qSrPkuB0UAl.Distinct()
										orderby x descending
										select x)
									{
										if (item5 - 1 >= 0 && item5 - 1 < list2.Count)
										{
											item4.SecondaryBeams.Remove(list2[item5 - 1]);
											num6++;
										}
									}
								}
								if (num6 > 0)
								{
									GWbCMXyt2yC(BmnPkWF549D, item4);
									M3aPk88kiIN += num6;
									dFJPk5BonkZ.Add($"{item4.Name}: xóa {num6} Dầm phụ DP.");
								}
							}
						}
					}
					else
					{
						foreach (BeamGroupModel item6 in o7aPkItBV6y)
						{
							if (Wk0PkSCadn4.Count != 0)
							{
								item6.eAUnbu0d0oI();
								int num7 = ABeCMRxTY7H(BmnPkWF549D, item6, Wk0PkSCadn4);
								if (num7 > 0)
								{
									M3aPk88kiIN += num7;
									dFJPk5BonkZ.Add($"{item6.Name}: xóa {num7} gối giữa, gộp thành {item6.Spans.Count} nhịp");
								}
							}
						}
					}
				}
				else
				{
					foreach (BeamGroupModel item7 in o7aPkItBV6y)
					{
						int num8 = 0;
						if (qSrPkuB0UAl.Count == 0)
						{
							num8 = ((McpUiAutomationHelper.P3SCl2S5AqM(BmnPkWF549D, typeof(BeamDetailingViewModel), "ConvertSecondaryToSupportForGroup", item7) is int num9) ? num9 : 0);
						}
						else
						{
							ntkCMhdeDN7(BmnPkWF549D, item7);
							foreach (int item8 in (from x in qSrPkuB0UAl.Distinct()
								orderby x descending
								select x).ToList())
							{
								int num10 = item8 - 1;
								List<SecondaryBeamInfo> list3 = item7.SecondaryBeams.OrderBy((SecondaryBeamInfo s) => s.CenterParam).ToList();
								if (num10 >= 0 && num10 < list3.Count)
								{
									McpUiAutomationHelper.P3SCl2S5AqM(BmnPkWF549D, typeof(BeamDetailingViewModel), "PromoteSecondaryToSupport", list3[num10]);
									num8++;
								}
							}
						}
						if (num8 > 0)
						{
							M3aPk88kiIN += num8;
							dFJPk5BonkZ.Add($"{item7.Name}: chuyển {num8} DP về Gối đỡ (hiện có {item7.Spans.Count} nhịp)");
						}
					}
				}
				goto IL_0176;
				IL_0176:
				jq5CM0WvMae(BmnPkWF549D);
				return;
				IL_0596:
				string text2 = ((string)obj3).Trim();
				if (!string.Equals(text2, "AutoClassify", StringComparison.OrdinalIgnoreCase) && !string.Equals(text2, "auto", StringComparison.OrdinalIgnoreCase))
				{
					BeamShopDetailMode beamShopDetailMode = bFTCM4JxCcd(text2);
					foreach (BeamGroupModel item9 in o7aPkItBV6y)
					{
						McpUiAutomationHelper.P3SCl2S5AqM(BmnPkWF549D, typeof(BeamDetailingViewModel), "ApplyDetailModeToGroupAndSiblings", item9, beamShopDetailMode);
						M3aPk88kiIN++;
					}
					BmnPkWF549D.T6OsY7BUSQ6();
					dFJPk5BonkZ.Add($"Đã đặt chế độ '{beamShopDetailMode}' cho {M3aPk88kiIN} nhóm dầm.");
				}
				else
				{
					BmnPkWF549D.AutoClassifyFloorPlanBeamsCommand?.Execute(null);
					M3aPk88kiIN = o7aPkItBV6y.Count;
					dFJPk5BonkZ.Add($"Đã tự động phân loại chế độ triển khai (Dầm chính → MCD+MCN, Dầm phụ 1 nhịp → Chỉ MCN) cho {M3aPk88kiIN} dầm.");
				}
				goto IL_0176;
			});
			BeamDetailingWindow tu6LBSsbohRDsb059DZY_;
			if (string.IsNullOrEmpty(NioPk1kkgP0))
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (dFJPk5BonkZ.Count <= 0)
				{
					stringBuilder.AppendLine("Không có gối / dầm phụ nào thỏa điều kiện chuyển đổi (lưu ý không gộp qua gối bị giật cấp tiết diện).");
				}
				else
				{
					stringBuilder.AppendLine("Đã cập nhật kết cấu gối / nhịp trên Tool Vẽ Thép Dầm V1:");
					foreach (string item10 in dFJPk5BonkZ)
					{
						stringBuilder.AppendLine("• " + item10);
					}
				}
				JObject jObject3 = jobject_0;
				bool? flag3;
				if (jObject3 != null)
				{
					JToken? jToken3 = jObject3["capture_preview"];
					flag3 = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
				}
				else
				{
					flag3 = null;
				}
				flag2 = flag3;
				if (flag2 == true && tu6LBSsbohRDsb059DZY_ != null)
				{
					string text = AxCCM2ZqFvY(tu6LBSsbohRDsb059DZY_, BmnPkWF549D, "BeamV1_Supports");
					if (!string.IsNullOrEmpty(text))
					{
						StringBuilder stringBuilder2 = stringBuilder;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
						handler.AppendLiteral("[OUTPUT_IMAGE]: ");
						handler.AppendFormatted(text);
						stringBuilder2.AppendLine(ref handler);
						mcpToolResult_0.Data["preview_image_path"] = text;
						mcpToolResult_0.Data["preview_image"] = text;
					}
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["changed_count"] = M3aPk88kiIN;
				mcpToolResult_0.Data["details"] = new JArray(dFJPk5BonkZ);
				mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
			}
			else
			{
				mcpToolResult_0.Error = NioPk1kkgP0;
			}
			return;
			IL_03a7:
			dWLPkfvglkQ = ((string)obj).Trim().ToLowerInvariant();
			BeamDetailingModel mjJ5FRnvP6vIa9YZPf8k_;
			object obj2;
			if (!string.IsNullOrEmpty(dWLPkfvglkQ))
			{
				if (!hgICM9tMqws(jobject_0, uiapplication_0, document_0, bool_0: true, bool_1: false, out tu6LBSsbohRDsb059DZY_, out BmnPkWF549D, out mjJ5FRnvP6vIa9YZPf8k_, out o7aPkItBV6y, out NioPk1kkgP0))
				{
					mcpToolResult_0.Error = NioPk1kkgP0;
					return;
				}
				JObject jObject4 = jobject_0;
				bool? flag4;
				if (jObject4 == null)
				{
					flag4 = null;
				}
				else
				{
					JToken? jToken4 = jObject4["apply_all_in_level"];
					flag4 = ((jToken4 == null) ? ((bool?)null) : new bool?(jToken4.Value<bool>()));
				}
				flag2 = flag4;
				if (flag2 != true)
				{
					if (o7aPkItBV6y.Count == 0 && BmnPkWF549D.SelectedGroup != null)
					{
						o7aPkItBV6y.Add(BmnPkWF549D.SelectedGroup);
					}
					goto IL_0195;
				}
				JObject jObject5 = jobject_0;
				if (jObject5 == null)
				{
					obj2 = null;
				}
				else
				{
					JToken? jToken5 = jObject5["level_name"];
					if (jToken5 != null)
					{
						obj2 = jToken5.Value<string>();
						if (obj2 != null)
						{
							goto IL_034d;
						}
					}
					else
					{
						obj2 = null;
					}
				}
				obj2 = BmnPkWF549D.SelectedFloorPlanLevel;
				goto IL_034d;
			}
			mcpToolResult_0.Error = "Vui long truyen tham so 'action'.";
			return;
			IL_034d:
			string value = (string)obj2;
			o7aPkItBV6y = CsxCMTTZhkc(jobject_0, BmnPkWF549D, mjJ5FRnvP6vIa9YZPf8k_, (!string.IsNullOrWhiteSpace(value)) ? "level" : "all");
			goto IL_0195;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_beam_v1_modify_supports: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_beam_v1_quick_layout", "Module 3 (Tool Ve Thep Dam V1): Bo tri thep nhanh da lop (L1/L2/L3) qua BeamQuickLayoutViewModel chinh goc cua Tool Dam V1 cho 1 dam, nhieu dam, ca tang hoac toan bo du an — ho tro phan tang Dam Chinh (goi Cot/Vach) & Dam Phu (goi Dam), thep chu tren/duoi nhieu lop (vi du '2D18+2D16' hoac 'L1:2D18+L2:2D16'), thep gia cuong goi (Ln/4) & bung nhip (Ln/6) kem tuy chon dat o Lop 1/2/3 (top_add_layer, bot_add_layer hoac 'L2:2D18'), dieu kien bo qua gia cuong cho nhip ngan (min_span_for_add_mm, vi du 2000mm), kieu phan bo thanh Lop 2/3 tren MCN (BunchedSides/EvenColumns/CustomPick), dai 3 vung/deu, dai cau tao MCN (Dai C, Long kin, Dai ngang), thep gia (SideBar), dai treo + vai bo DP va tao ngay thep 3D Revit + chup anh Canvas.", "{\"type\":\"object\",\"properties\":{\"apply_scope\":{\"type\":\"string\",\"description\":\"Pham vi ap dung: 'selected_or_current' (mac dinh), 'level' (ca tang), 'primary_beams' (chi Dam chinh goi Cot/Vach), 'secondary_beams' (chi Dam phu goi Dam), 'all', 'mcd_mcn_only', 'mcn_only'\"},\"beam_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ElementId dam cu the (tuy chon)\"},\"beam_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach Mark dam, vi du ['D2-8'] hoac ['Dm-5']\"},\"level_name\":{\"type\":\"string\",\"description\":\"Ten tang ap dung, vi du 'T2', 'T3', 'MÁI'\"},\"top_bars\":{\"type\":\"string\",\"description\":\"Thep chu tren (hoac thep chu tren cua Dam Chinh), vi du '2D18', '3D20+2D18', 'L1:3D20+L2:2D18'\"},\"bot_bars\":{\"type\":\"string\",\"description\":\"Thep chu duoi (hoac thep chu duoi cua Dam Chinh), vi du '2D18', '3D20+2D18'\"},\"top_add_bars\":{\"type\":\"string\",\"description\":\"Thep gia cuong goi tren (vi du '2D18', 'L2:2D18', '2D18+2D16', hoac 'none' de khong dat)\"},\"bot_add_bars\":{\"type\":\"string\",\"description\":\"Thep gia cuong bung duoi (vi du '2D18', 'L2:2D18', '2D18+2D16', hoac 'none' de khong dat)\"},\"top_add_layer\":{\"type\":\"integer\",\"description\":\"Lop dat thep gia cuong goi tren (1=Lop 1 nam cung hang thep chu, 2=Lop 2 nam hang duoi thep chu tren, 3=Lop 3). Mac dinh 1 (hoac tu doc tu 'L2:2D18')\"},\"bot_add_layer\":{\"type\":\"integer\",\"description\":\"Lop dat thep gia cuong bung nhip duoi (1=Lop 1 nam cung hang thep chu, 2=Lop 2 nam hang tren thep chu duoi, 3=Lop 3). Mac dinh 1 (hoac tu doc tu 'L2:2D18')\"},\"stirrups\":{\"type\":\"string\",\"description\":\"Thep dai chinh (hoac dai Dam Chinh), vi du 'D8a100/200', 'd6a100/200', 'D8a150'\"},\"secondary_top_bars\":{\"type\":\"string\",\"description\":\"(Tuy chon khi rai ca tang) Thep chu tren danh rieng cho Dam Phu (100% goi Dam), vi du '2D16'\"},\"secondary_bot_bars\":{\"type\":\"string\",\"description\":\"(Tuy chon khi rai ca tang) Thep chu duoi danh rieng cho Dam Phu, vi du '2D16'\"},\"secondary_top_add_bars\":{\"type\":\"string\",\"description\":\"(Tuy chon khi rai ca tang) Thep gia cuong goi cho Dam Phu, mac dinh 'none'\"},\"secondary_bot_add_bars\":{\"type\":\"string\",\"description\":\"(Tuy chon khi rai ca tang) Thep gia cuong nhip cho Dam Phu, mac dinh 'none'\"},\"secondary_top_add_layer\":{\"type\":\"integer\",\"description\":\"Lop dat thep gia cuong goi cho Dam Phu (1, 2 hoac 3)\"},\"secondary_bot_add_layer\":{\"type\":\"integer\",\"description\":\"Lop dat thep gia cuong nhip cho Dam Phu (1, 2 hoac 3)\"},\"secondary_stirrups\":{\"type\":\"string\",\"description\":\"(Tuy chon khi rai ca tang) Thep dai danh rieng cho Dam Phu, vi du 'd6a150', 'D8a150'\"},\"top_layer2_mode\":{\"type\":\"string\",\"description\":\"Kieu rai thanh Lop 2/3 tren MCN: 'BunchedSides' (Don 2 ben - mac dinh), 'EvenColumns' (Chia deu), 'CustomPick'\"},\"bot_layer2_mode\":{\"type\":\"string\",\"description\":\"Kieu rai thanh Lop 2/3 duoi MCN: 'BunchedSides', 'EvenColumns', 'CustomPick'\"},\"top_layer2_custom_cols\":{\"type\":\"string\",\"description\":\"Chi so cot (1-based) cho thanh Lop 2/3 tren khi chon CustomPick, vi du '1,4' hoac '2,3'\"},\"bot_layer2_custom_cols\":{\"type\":\"string\",\"description\":\"Chi so cot (1-based) cho thanh Lop 2/3 duoi khi chon CustomPick, vi du '1,4' hoac '2,3'\"},\"support_divisor\":{\"type\":\"number\",\"description\":\"He so vuon thep gia cuong goi Ln/n (mac dinh 4 -> Ln/4)\"},\"midspan_divisor\":{\"type\":\"number\",\"description\":\"He so cat thep gia cuong nhip Ln/n (mac dinh 6 -> cach goi Ln/6)\"},\"min_span_for_add_mm\":{\"type\":\"number\",\"description\":\"Chieu dai nhip toi thieu (mm) de bo tri thep gia cuong (nhip < gia tri nay se tu dong khong bo tri gia cuong, vi du 2000)\"},\"limit_add_rebar_span_mm\":{\"type\":\"number\",\"description\":\"Chi dat thep gia cuong khi nhip >= gia tri nay (mm), vi du 2000 (0 = tat gioi han)\"},\"smart_stirrup_limit_mm\":{\"type\":\"number\",\"description\":\"Nhip ngan nho hon gia tri nay (mm) tu dong rai dai deu (vi du 1800)\"},\"smart_stirrup_spacing_mm\":{\"type\":\"number\",\"description\":\"Buoc dai deu cho nhip ngan SmartStirrup (mm), mac dinh 100\"},\"auto_section_stirrup\":{\"type\":\"string\",\"description\":\"Tu dong bo tri dai cau tao tren MCN khi co >=3 thanh/hang: 'none', 'auto_c' (Dai C), 'auto_closed' (Dai long kin)\"},\"vertical_stirrup_indices\":{\"type\":\"string\",\"description\":\"Chi so cot dai phu MCN thu cong (1-based), vi du '2,3' (Dai C) hoac '2-3' (Dai kin)\"},\"horizontal_stirrup_indices\":{\"type\":\"string\",\"description\":\"Chi so hang dai ngang cau tao tren MCN (1-based), vi du '1' hoac '1,2'\"},\"horizontal_stirrup_dia\":{\"type\":\"string\",\"description\":\"Duong kinh dai ngang cau tao MCN, vi du 'D8'\"},\"horizontal_stirrup_spacing_mm\":{\"type\":\"number\",\"description\":\"Buoc dai ngang cau tao MCN (mm), mac dinh 300\"},\"sidebar_layers\":{\"type\":\"integer\",\"description\":\"So lop thep gia ben hong (0..5, vi du 1 -> 2D12)\"},\"sidebar_dia\":{\"type\":\"string\",\"description\":\"Duong kinh thep gia, vi du 'D12'\"},\"sidebar_min_height_mm\":{\"type\":\"number\",\"description\":\"Chieu cao dam toi thieu dat thep gia (mm), mac dinh 450\"},\"cover_mm\":{\"type\":\"number\",\"description\":\"Lop be tong bao ve (mm), mac dinh giu theo V1 (25mm)\"},\"convert_beam_supports_to_dp\":{\"type\":\"boolean\",\"description\":\"Tu dong chuyen cac goi do la Dam giao nhau thanh Dam phu (DP) truoc khi rai thep de thep chay suot, mac dinh false\"},\"enable_hanger_stirrups\":{\"type\":\"boolean\",\"description\":\"Tu dong tao dai treo tai vi tri Dam phu DP, mac dinh true\"},\"enable_diagonal_bars\":{\"type\":\"boolean\",\"description\":\"Tu dong tao thep vai bo nghiêng tai vi tri Dam phu DP\"},\"create_3d_rebar\":{\"type\":\"boolean\",\"description\":\"Tao ngay cot thep 3D that trong mo hinh Revit (tuong duong bam nut Ok tren V1), mac dinh true\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG Canvas V1 dinh kem vao khung Chat AI, mac dinh true\"}}}", RequiresTransaction = false)]
	public static void ulVCMCkAJ3Y(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			bool JnlPA9XEt1e;
			bool flag3;
			bool RTIPkK44Kse;
			object obj;
			if (uiapplication_0?.ActiveUIDocument != null && document_0 != null)
			{
				JObject jObject = jobject_0;
				bool? flag;
				if (jObject == null)
				{
					flag = null;
				}
				else
				{
					JToken? jToken = jObject["create_3d_rebar"];
					flag = ((jToken == null) ? ((bool?)null) : new bool?(jToken.Value<bool>()));
				}
				JnlPA9XEt1e = flag ?? true;
				JObject jObject2 = jobject_0;
				bool? flag2;
				if (jObject2 == null)
				{
					flag2 = null;
				}
				else
				{
					JToken? jToken2 = jObject2["capture_preview"];
					flag2 = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
				}
				flag3 = flag2 ?? true;
				JObject jObject3 = jobject_0;
				bool? flag4;
				if (jObject3 == null)
				{
					flag4 = null;
				}
				else
				{
					JToken? jToken3 = jObject3["convert_beam_supports_to_dp"];
					flag4 = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
				}
				bool? flag5 = flag4;
				RTIPkK44Kse = flag5 == true;
				JObject jObject4 = jobject_0;
				if (jObject4 != null)
				{
					JToken? jToken4 = jObject4["apply_scope"];
					if (jToken4 != null)
					{
						obj = jToken4.Value<string>();
						if (obj != null)
						{
							goto IL_00c3;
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
				obj = "selected_or_current";
				goto IL_00c3;
			}
			mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
			return;
			IL_062a:
			object obj2;
			string DQwPkz1gYvb = (string)obj2;
			JObject jObject5 = jobject_0;
			object obj3;
			if (jObject5 != null)
			{
				JToken? jToken5 = jObject5["secondary_top_add_bars"];
				if (jToken5 == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = jToken5.Value<string>();
					if (obj3 != null)
					{
						goto IL_0656;
					}
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "none";
			goto IL_0656;
			IL_00c3:
			string string_ = ((string)obj).Trim();
			if (!hgICM9tMqws(jobject_0, uiapplication_0, document_0, bool_0: true, bool_1: false, out var tu6LBSsbohRDsb059DZY_, out var PU3PkgubcFC, out var mjJ5FRnvP6vIa9YZPf8k_, out var QPDPkaypcG4, out var string_2))
			{
				mcpToolResult_0.Error = string_2;
				return;
			}
			QPDPkaypcG4 = AqfCM3AdBMU(jobject_0, PU3PkgubcFC, mjJ5FRnvP6vIa9YZPf8k_, QPDPkaypcG4, string_);
			if (QPDPkaypcG4.Count == 0)
			{
				mcpToolResult_0.Error = "Khong tim thay nhom dam nao phu hop de bo tri thep.";
				return;
			}
			double num = QPDPkaypcG4.Average((BeamGroupModel g) => g.BeamHeight);
			bool aYjPAMwVtCq = jobject_0?["top_bars"] == null && jobject_0?["bot_bars"] == null && jobject_0?["top_add_bars"] == null && jobject_0?["bot_add_bars"] == null && jobject_0?["stirrups"] == null && jobject_0?["stirrup_spec"] == null;
			bool flag6 = jobject_0?["secondary_top_bars"] != null || jobject_0?["secondary_bot_bars"] != null || jobject_0?["secondary_top_add_bars"] != null || jobject_0?["secondary_bot_add_bars"] != null || jobject_0?["secondary_stirrups"] != null;
			JObject jObject6 = jobject_0;
			int? num2;
			if (jObject6 == null)
			{
				num2 = null;
			}
			else
			{
				JToken? jToken6 = jObject6["top_add_layer"];
				num2 = ((jToken6 != null) ? jToken6.Value<int?>() : ((int?)null));
			}
			int? ySOPAC6XVy8 = num2;
			JObject jObject7 = jobject_0;
			int? num3;
			if (jObject7 != null)
			{
				JToken? jToken7 = jObject7["bot_add_layer"];
				num3 = ((jToken7 != null) ? jToken7.Value<int?>() : ((int?)null));
			}
			else
			{
				num3 = null;
			}
			int? TXsPAiqr4Ci = num3;
			int WoyPkY46I90 = Math.Max(1, Math.Min(3, ySOPAC6XVy8 ?? 1));
			int NHAPkdDxIR1 = Math.Max(1, Math.Min(3, TXsPAiqr4Ci ?? 1));
			JObject jObject8 = jobject_0;
			int? num4;
			if (jObject8 == null)
			{
				num4 = null;
			}
			else
			{
				JToken? jToken8 = jObject8["secondary_top_add_layer"];
				num4 = ((jToken8 == null) ? ((int?)null) : jToken8.Value<int?>());
			}
			int? num5 = num4;
			int lR5PAHdKbO2 = Math.Max(1, Math.Min(3, num5.GetValueOrDefault(WoyPkY46I90)));
			JObject jObject9 = jobject_0;
			int? num6;
			if (jObject9 == null)
			{
				num6 = null;
			}
			else
			{
				JToken? jToken9 = jObject9["secondary_bot_add_layer"];
				num6 = ((jToken9 != null) ? jToken9.Value<int?>() : ((int?)null));
			}
			num5 = num6;
			int AhGPAUba0SE = Math.Max(1, Math.Min(3, num5.GetValueOrDefault(NHAPkdDxIR1)));
			JObject jObject10 = jobject_0;
			double? num7;
			if (jObject10 == null)
			{
				num7 = null;
			}
			else
			{
				JToken? jToken10 = jObject10["min_span_for_add_mm"];
				num7 = ((jToken10 == null) ? ((double?)null) : jToken10.Value<double?>());
			}
			double? num8 = num7;
			double? num9;
			if (!num8.HasValue)
			{
				JObject jObject11 = jobject_0;
				if (jObject11 == null)
				{
					num9 = null;
				}
				else
				{
					JToken? jToken11 = jObject11["limit_add_rebar_span_mm"];
					num9 = ((jToken11 == null) ? ((double?)null) : jToken11.Value<double?>());
				}
			}
			else
			{
				num9 = num8;
			}
			double? TAFPAlvkYLI = num9;
			JObject jObject12 = jobject_0;
			object obj4;
			if (jObject12 != null)
			{
				JToken? jToken12 = jObject12["auto_section_stirrup"];
				if (jToken12 != null)
				{
					obj4 = jToken12.Value<string>();
					if (obj4 != null)
					{
						goto IL_0427;
					}
				}
				else
				{
					obj4 = null;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = "";
			goto IL_0427;
			IL_0671:
			object obj5;
			string haUPAn2282r = (string)obj5;
			JObject jObject13 = jobject_0;
			object obj6;
			if (jObject13 != null)
			{
				JToken? jToken13 = jObject13["secondary_stirrups"];
				if (jToken13 == null)
				{
					obj6 = null;
				}
				else
				{
					obj6 = jToken13.Value<string>();
					if (obj6 != null)
					{
						goto IL_06a8;
					}
				}
			}
			else
			{
				obj6 = null;
			}
			string j1ePkFNh1wT;
			obj6 = ((!aYjPAMwVtCq) ? j1ePkFNh1wT : "D8a150");
			goto IL_06a8;
			IL_049e:
			object obj7;
			string wvFPk4nSpEX = (string)obj7;
			JObject jObject14 = jobject_0;
			object obj8;
			if (jObject14 == null)
			{
				obj8 = null;
			}
			else
			{
				JToken? jToken14 = jObject14["bot_bars"];
				if (jToken14 == null)
				{
					obj8 = null;
				}
				else
				{
					obj8 = jToken14.Value<string>();
					if (obj8 != null)
					{
						goto IL_04b9;
					}
				}
			}
			obj8 = wvFPk4nSpEX;
			goto IL_04b9;
			IL_04f1:
			object obj9;
			string fXQPkkkYXKf = (string)obj9;
			JObject jObject15 = jobject_0;
			object obj10;
			if (jObject15 != null)
			{
				JToken? jToken15 = jObject15["bot_add_bars"];
				if (jToken15 != null)
				{
					obj10 = jToken15.Value<string>();
					if (obj10 != null)
					{
						goto IL_0529;
					}
				}
				else
				{
					obj10 = null;
				}
			}
			else
			{
				obj10 = null;
			}
			bool flag7;
			obj10 = ((aYjPAMwVtCq && !flag7 && !(num < 400.0)) ? "2D16" : null);
			goto IL_0529;
			IL_04b9:
			string Nx5PkolCtRG = (string)obj8;
			JObject jObject16 = jobject_0;
			if (jObject16 != null)
			{
				JToken? jToken16 = jObject16["top_add_bars"];
				if (jToken16 != null)
				{
					obj9 = jToken16.Value<string>();
					if (obj9 != null)
					{
						goto IL_04f1;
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
			obj9 = ((aYjPAMwVtCq && !flag7 && !(num < 400.0)) ? "2D16" : null);
			goto IL_04f1;
			IL_0656:
			string FZHPAVXQgft = (string)obj3;
			JObject jObject17 = jobject_0;
			if (jObject17 == null)
			{
				obj5 = null;
			}
			else
			{
				JToken? jToken17 = jObject17["secondary_bot_add_bars"];
				if (jToken17 != null)
				{
					obj5 = jToken17.Value<string>();
					if (obj5 != null)
					{
						goto IL_0671;
					}
				}
				else
				{
					obj5 = null;
				}
			}
			obj5 = "none";
			goto IL_0671;
			IL_056b:
			object obj11;
			j1ePkFNh1wT = (string)obj11;
			bool flag8 = QPDPkaypcG4.Any(GEMCMQSOk7n) && QPDPkaypcG4.Any((BeamGroupModel g) => !GEMCMQSOk7n(g));
			bool RfkPALD8Uvq;
			bool TqdPkppCvDA = flag8 && (flag6 || (aYjPAMwVtCq && !RfkPALD8Uvq));
			JObject jObject18 = jobject_0;
			object obj12;
			if (jObject18 == null)
			{
				obj12 = null;
			}
			else
			{
				JToken? jToken18 = jObject18["secondary_top_bars"];
				if (jToken18 == null)
				{
					obj12 = null;
				}
				else
				{
					obj12 = jToken18.Value<string>();
					if (obj12 != null)
					{
						goto IL_05fc;
					}
				}
			}
			obj12 = (aYjPAMwVtCq ? "2D16" : wvFPk4nSpEX);
			goto IL_05fc;
			IL_05fc:
			string ijZPkt6w7ch = (string)obj12;
			JObject jObject19 = jobject_0;
			if (jObject19 != null)
			{
				JToken? jToken19 = jObject19["secondary_bot_bars"];
				if (jToken19 != null)
				{
					obj2 = jToken19.Value<string>();
					if (obj2 != null)
					{
						goto IL_062a;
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
			obj2 = (aYjPAMwVtCq ? "2D16" : ijZPkt6w7ch);
			goto IL_062a;
			IL_0529:
			string FHSPkAkahcd = (string)obj10;
			JObject jObject20 = jobject_0;
			if (jObject20 == null)
			{
				obj11 = null;
			}
			else
			{
				JToken? jToken20 = jObject20["stirrups"];
				if (jToken20 == null)
				{
					obj11 = null;
				}
				else
				{
					obj11 = jToken20.Value<string>();
					if (obj11 != null)
					{
						goto IL_056b;
					}
				}
			}
			JObject jObject21 = jobject_0;
			if (jObject21 != null)
			{
				JToken? jToken21 = jObject21["stirrup_spec"];
				if (jToken21 == null)
				{
					obj11 = null;
				}
				else
				{
					obj11 = jToken21.Value<string>();
					if (obj11 != null)
					{
						goto IL_056b;
					}
				}
			}
			else
			{
				obj11 = null;
			}
			obj11 = ((!flag7) ? "D8a100/200" : "D8a150");
			goto IL_056b;
			IL_0427:
			string OlaPAeEGgpB = ((string)obj4).Trim().ToLowerInvariant();
			RfkPALD8Uvq = aYjPAMwVtCq && !flag6 && (ySOPAC6XVy8.HasValue || TXsPAiqr4Ci.HasValue || (TAFPAlvkYLI.HasValue && TAFPAlvkYLI.Value > 100.0) || jobject_0?["top_layer2_mode"] != null || jobject_0?["bot_layer2_mode"] != null || jobject_0?["top_layer2_custom_cols"] != null || jobject_0?["bot_layer2_custom_cols"] != null || !string.IsNullOrEmpty(OlaPAeEGgpB) || jobject_0?["vertical_stirrup_indices"] != null || jobject_0?["horizontal_stirrup_indices"] != null || jobject_0?["sidebar_layers"] != null);
			flag7 = QPDPkaypcG4.All((BeamGroupModel g) => !GEMCMQSOk7n(g));
			JObject jObject22 = jobject_0;
			if (jObject22 == null)
			{
				obj7 = null;
			}
			else
			{
				JToken? jToken22 = jObject22["top_bars"];
				if (jToken22 != null)
				{
					obj7 = jToken22.Value<string>();
					if (obj7 != null)
					{
						goto IL_049e;
					}
				}
				else
				{
					obj7 = null;
				}
			}
			obj7 = ((!(num < 450.0) && !flag7) ? "2D18" : "2D16");
			goto IL_049e;
			IL_06a8:
			string KrqPAs64dIp = (string)obj6;
			int UHmPAxrvob2 = 0;
			int cvOPkEa5jYJ = 0;
			bThCMBBrMQZ(PU3PkgubcFC, uiapplication_0.ActiveUIDocument, () =>
			{
				JObject jObject23 = jobject_0;
				object obj13;
				if (jObject23 != null)
				{
					JToken? jToken23 = jObject23["level_name"];
					obj13 = ((jToken23 == null) ? null : jToken23.Value<string>());
				}
				else
				{
					obj13 = null;
				}
				string text4 = (string)obj13;
				if (string.IsNullOrWhiteSpace(text4))
				{
					if (QPDPkaypcG4.Count > 0 && !string.IsNullOrWhiteSpace(QPDPkaypcG4[0].LevelName))
					{
						tvJCMwlq2yd(PU3PkgubcFC, QPDPkaypcG4[0].LevelName);
					}
				}
				else
				{
					tvJCMwlq2yd(PU3PkgubcFC, text4);
				}
				if (jobject_0?["cover_mm"] != null || jobject_0?["cover"] != null)
				{
					JToken? jToken24 = jobject_0["cover_mm"];
					double num10 = ((jToken24 != null) ? jToken24.Value<double>() : jobject_0["cover"].Value<double>());
					if (num10 >= 10.0 && num10 <= 100.0)
					{
						PU3PkgubcFC.ConcreteCover = num10;
					}
				}
				if (jobject_0?["support_divisor"] != null)
				{
					double num11 = jobject_0.Value<double>("support_divisor");
					if (num11 >= 2.0 && num11 <= 10.0)
					{
						PU3PkgubcFC.SupportReinforcementDivisor = num11;
					}
				}
				if (jobject_0?["midspan_divisor"] != null)
				{
					double num12 = jobject_0.Value<double>("midspan_divisor");
					if (num12 >= 3.0 && num12 <= 16.0)
					{
						PU3PkgubcFC.MidspanReinforcementDivisor = num12;
					}
				}
				if (jobject_0?["enable_hanger_stirrups"] != null)
				{
					PU3PkgubcFC.EnableHangerStirrups = jobject_0.Value<bool>("enable_hanger_stirrups");
				}
				if (jobject_0?["enable_diagonal_bars"] != null)
				{
					PU3PkgubcFC.EnableDiagonalBars = jobject_0.Value<bool>("enable_diagonal_bars");
				}
				if (RTIPkK44Kse)
				{
					foreach (BeamGroupModel item in QPDPkaypcG4)
					{
						item.eAUnbu0d0oI();
						if (McpUiAutomationHelper.P3SCl2S5AqM(PU3PkgubcFC, typeof(BeamDetailingViewModel), "ConvertSupportsToSecondaryForGroup", item) is int num13 && num13 > 0)
						{
							cvOPkEa5jYJ += num13;
						}
					}
				}
				BeamQuickLayoutViewModel beamQuickLayoutViewModel = AGNCMZVKDXq(PU3PkgubcFC, jobject_0, wvFPk4nSpEX, Nx5PkolCtRG, fXQPkkkYXKf, FHSPkAkahcd, j1ePkFNh1wT, WoyPkY46I90, NHAPkdDxIR1);
				BeamQuickLayoutViewModel beamQuickLayoutViewModel2 = ((!TqdPkppCvDA) ? beamQuickLayoutViewModel : AGNCMZVKDXq(PU3PkgubcFC, jobject_0, ijZPkt6w7ch, DQwPkz1gYvb, FZHPAVXQgft, haUPAn2282r, KrqPAs64dIp, lR5PAHdKbO2, AhGPAUba0SE));
				RebarShape rebarShape = PU3PkgubcFC.AllRebarShapes.FirstOrDefault((RebarShape x) => x.Name != null && x.Name.IndexOf("M_T1", StringComparison.OrdinalIgnoreCase) >= 0) ?? PU3PkgubcFC.AllRebarShapes.FirstOrDefault();
				foreach (BeamGroupModel item2 in QPDPkaypcG4)
				{
					if (item2 != null && item2.Spans != null && item2.Spans.Count != 0)
					{
						if (jobject_0?["cover_mm"] != null || jobject_0?["cover"] != null)
						{
							item2.Cover = PU3PkgubcFC.ConcreteCover;
						}
						bool flag9 = GEMCMQSOk7n(item2);
						BeamQuickLayoutViewModel beamQuickLayoutViewModel3 = ((TqdPkppCvDA && !flag9) ? beamQuickLayoutViewModel2 : beamQuickLayoutViewModel);
						int num14 = ((TqdPkppCvDA && !flag9) ? lR5PAHdKbO2 : WoyPkY46I90);
						int num15 = ((TqdPkppCvDA && !flag9) ? AhGPAUba0SE : NHAPkdDxIR1);
						if (!RfkPALD8Uvq || item2.RebarSets == null || item2.RebarSets.Count <= 0)
						{
							if (TqdPkppCvDA)
							{
								item2.ShopDetailMode = ((!flag9 && item2.Spans.Count == 1) ? BeamShopDetailMode.McnOnly : BeamShopDetailMode.McdAndMcn);
							}
							bool flag10 = item2.RebarSets != null && item2.RebarSets.Any((RebarSetModel r) =>
							{
								if (r == null)
								{
									return false;
								}
								return r.Type == BeamRebarType.TopMain || r.Type == BeamRebarType.BottomMain;
							});
							bool applyTopMain = ((jobject_0?["top_bars"] != null) | aYjPAMwVtCq) || !flag10;
							bool applyBottomMain = ((jobject_0?["bot_bars"] != null || jobject_0?["top_bars"] != null) | aYjPAMwVtCq) || !flag10;
							bool flag11 = ((jobject_0?["top_add_bars"] != null) | aYjPAMwVtCq) || !flag10;
							bool flag12 = ((jobject_0?["bot_add_bars"] != null) | aYjPAMwVtCq) || !flag10;
							bool flag13 = ((jobject_0?["stirrups"] != null || jobject_0?["stirrup_spec"] != null) | aYjPAMwVtCq) || !flag10;
							beamQuickLayoutViewModel3.ApplyTopMain = applyTopMain;
							beamQuickLayoutViewModel3.ApplyBottomMain = applyBottomMain;
							beamQuickLayoutViewModel3.ApplyTopAdd = flag11 && (beamQuickLayoutViewModel3.IsTopAddL1 || beamQuickLayoutViewModel3.IsTopAddL2);
							beamQuickLayoutViewModel3.ApplyBottomAdd = flag12 && (beamQuickLayoutViewModel3.IsBottomAddL1 || beamQuickLayoutViewModel3.IsBottomAddL2);
							beamQuickLayoutViewModel3.ApplyStirrup = flag13;
							for (int num16 = item2.RebarSets.Count - 1; num16 >= 0; num16--)
							{
								RebarSetModel rebarSetModel = item2.RebarSets[num16];
								if (rebarSetModel != null && (((rebarSetModel.Type == BeamRebarType.TopAdd) & flag11) || ((rebarSetModel.Type == BeamRebarType.BottomAdd) & flag12) || ((rebarSetModel.Type == BeamRebarType.Stirrup) & flag13)))
								{
									item2.RebarSets.RemoveAt(num16);
								}
							}
							McpUiAutomationHelper.P3SCl2S5AqM(PU3PkgubcFC, typeof(BeamDetailingViewModel), "ApplyQuickLayoutToGroup", item2, beamQuickLayoutViewModel3);
							foreach (RebarSetModel rebarSet in item2.RebarSets)
							{
								if (rebarSet != null)
								{
									if (rebarSet.Type != BeamRebarType.TopAdd || ((flag11 || !ySOPAC6XVy8.HasValue) && (num14 != 3 || rebarSet.LayerIndex != 2)))
									{
										if (rebarSet.Type == BeamRebarType.BottomAdd && ((!flag12 && TXsPAiqr4Ci.HasValue) || (num15 == 3 && rebarSet.LayerIndex == 2)))
										{
											rebarSet.LayerIndex = num15;
										}
									}
									else
									{
										rebarSet.LayerIndex = num14;
									}
									rebarSet.UpdateName();
									rebarSet.NotifyLayerDistributionChanged();
								}
							}
							if (TAFPAlvkYLI.HasValue && TAFPAlvkYLI.Value > 100.0)
							{
								bEmCM8A7NEu(PU3PkgubcFC, item2, TAFPAlvkYLI.Value);
							}
							if (rebarShape != null)
							{
								foreach (RebarSetModel rebarSet2 in item2.RebarSets)
								{
									if (rebarSet2 != null && rebarSet2.Type == BeamRebarType.Stirrup && rebarSet2.SelectedShape == null)
									{
										rebarSet2.SelectedShape = rebarShape;
									}
								}
							}
							if (OlaPAeEGgpB == "auto_c" || OlaPAeEGgpB == "auto_closed")
							{
								ntkCMhdeDN7(PU3PkgubcFC, item2);
								McpUiAutomationHelper.P3SCl2S5AqM(PU3PkgubcFC, typeof(BeamDetailingViewModel), "ApplySectionAutoStirrupPreset", OlaPAeEGgpB == "auto_closed");
							}
							GWbCMXyt2yC(PU3PkgubcFC, item2);
						}
						else
						{
							wQoCMW0xsPo(PU3PkgubcFC, item2, jobject_0, ySOPAC6XVy8, TXsPAiqr4Ci, OlaPAeEGgpB);
							if (TAFPAlvkYLI.HasValue && !(TAFPAlvkYLI.Value <= 100.0))
							{
								bEmCM8A7NEu(PU3PkgubcFC, item2, TAFPAlvkYLI.Value);
							}
							GWbCMXyt2yC(PU3PkgubcFC, item2);
						}
					}
				}
				PU3PkgubcFC.T6OsY7BUSQ6();
				ntkCMhdeDN7(PU3PkgubcFC, QPDPkaypcG4[0]);
				JObject jObject24 = jobject_0;
				int? num17;
				if (jObject24 != null)
				{
					JToken? jToken25 = jObject24["switch_to_tab"];
					num17 = ((jToken25 == null) ? ((int?)null) : new int?(jToken25.Value<int>()));
				}
				else
				{
					num17 = null;
				}
				int val = num17 ?? 1;
				PU3PkgubcFC.SelectedCanvasTabIndex = Math.Max(0, Math.Min(3, val));
				jq5CM0WvMae(PU3PkgubcFC);
				if (JnlPA9XEt1e)
				{
					PU3PkgubcFC.CreateReinforcement(QPDPkaypcG4, silent: true);
					UHmPAxrvob2 = HASCMf9MLqk(document_0, QPDPkaypcG4);
				}
			});
			StringBuilder stringBuilder = new StringBuilder();
			string text = QPDPkaypcG4.Select((BeamGroupModel g) => g.LevelName).FirstOrDefault((string l) => !string.IsNullOrWhiteSpace(l)) ?? "";
			stringBuilder.AppendLine($"Đã bố trí thép bằng Tool Vẽ Thép Dầm V1 cho {QPDPkaypcG4.Count} nhóm dầm{(string.IsNullOrEmpty(text) ? "" : (" (Tầng " + text + ")"))}" + (JnlPA9XEt1e ? $" và tạo thành công {UHmPAxrvob2} thanh/nhóm thép 3D trong Revit:" : " (đã cập nhật lên Canvas V1):"));
			if (cvOPkEa5jYJ > 0)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(71, 1, stringBuilder2);
				handler.AppendLiteral("• Đã tự động chuyển ");
				handler.AppendFormatted(cvOPkEa5jYJ);
				handler.AppendLiteral(" gối dầm giao nhau thành Dầm phụ (DP) kèm đai treo.");
				stringBuilder3.AppendLine(ref handler);
			}
			JArray jArray = new JArray();
			foreach (BeamGroupModel item3 in QPDPkaypcG4.Take(15))
			{
				jArray.Add(item3.Name);
				string value = ((!GEMCMQSOk7n(item3)) ? "Dầm phụ" : "Dầm chính");
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(17, 5, stringBuilder2);
				handler.AppendLiteral("• ");
				handler.AppendFormatted(item3.Name);
				handler.AppendLiteral(" [");
				handler.AppendFormatted(value);
				handler.AppendLiteral(" | ");
				handler.AppendFormatted(item3.SectionDisplayText);
				handler.AppendLiteral(", ");
				handler.AppendFormatted(item3.Spans.Count);
				handler.AppendLiteral(" nhịp]: ");
				handler.AppendFormatted(p7cCMI8LEym(item3));
				stringBuilder4.AppendLine(ref handler);
			}
			if (QPDPkaypcG4.Count > 15)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder2);
				handler.AppendLiteral("... và ");
				handler.AppendFormatted(QPDPkaypcG4.Count - 15);
				handler.AppendLiteral(" nhóm dầm khác.");
				stringBuilder5.AppendLine(ref handler);
			}
			string text2 = dqDCMrGj46V(QPDPkaypcG4);
			if (!string.IsNullOrWhiteSpace(text2))
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendLine(text2);
				mcpToolResult_0.Data["engineering_audit"] = text2;
			}
			if (flag3 && tu6LBSsbohRDsb059DZY_ != null)
			{
				string text3 = AxCCM2ZqFvY(tu6LBSsbohRDsb059DZY_, PU3PkgubcFC, "BeamV1_QuickLayout");
				if (!string.IsNullOrEmpty(text3))
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
					handler.AppendLiteral("[OUTPUT_IMAGE]: ");
					handler.AppendFormatted(text3);
					stringBuilder6.AppendLine(ref handler);
					mcpToolResult_0.Data["preview_image_path"] = text3;
					mcpToolResult_0.Data["preview_image"] = text3;
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["level_name"] = text;
			mcpToolResult_0.Data["applied_group_count"] = QPDPkaypcG4.Count;
			mcpToolResult_0.Data["applied_marks"] = jArray;
			mcpToolResult_0.Data["created_3d_rebar_count"] = UHmPAxrvob2;
			mcpToolResult_0.Data["converted_dp_count"] = cvOPkEa5jYJ;
			mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_beam_v1_quick_layout: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_beam_v1_detail_spans", "Module 4 (Tool Ve Thep Dam V1 - Tab 2 Chi Tiet Sau & Chinh Sua Van Nang): Chinh sua moi thuoc tinh cot thep cua 1 dam, nhieu dam hoac ca tang — bao gom doi Lop thep (L1/L2/L3) cho thep gia cuong goi/nhip (top_add_layer, bot_add_layer), loc bo gia cuong cho nhip ngan (min_span_for_add_mm, vi du 2000mm), Them/Sua/Xoa bat ky thanh nao qua rebar_ops[], kieu phan bo cot MCN (BunchedSides/EvenColumns/CustomPick + custom_cols + section_index), tinh chinh rieng TUNG GOI (G1..Gn), TUNG NHIP (N1..Nn), neo thu cong (be ke/neo thang), Dai cau tao MCN (Auto Dai C, Auto Long kin, Dai ngang giu bung, cap cham thep DefinedPairs) va Thep gia SideBar.", "{\"type\":\"object\",\"properties\":{\"apply_scope\":{\"type\":\"string\",\"description\":\"Pham vi ap dung: 'selected_or_current' (mac dinh), 'level', 'primary_beams', 'secondary_beams', 'all'\"},\"beam_mark\":{\"type\":\"string\",\"description\":\"Mark nhom dam can tinh chinh (de trong = dam dang chon trong V1), vi du 'Dm-5' hoac 'D2-8'\"},\"beam_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach nhieu Mark dam can chinh sua cung luc\"},\"beam_id\":{\"type\":\"integer\",\"description\":\"ElementId cua dam (tuy chon)\"},\"level_name\":{\"type\":\"string\",\"description\":\"Ten tang, vi du 'T2', 'T3', 'MÁI'\"},\"clear_existing_add_bars\":{\"type\":\"boolean\",\"description\":\"Xoa thep gia cuong cu truoc khi dat lai theo danh sach moi, mac dinh false\"},\"min_span_for_add_mm\":{\"type\":\"number\",\"description\":\"Chieu dai nhip toi thieu (mm) de giu/bo tri thep gia cuong (cac nhip < gia tri nay se tu dong xoa/bo qua thep gia cuong, vi du 2000)\"},\"top_add_layer\":{\"type\":\"integer\",\"description\":\"Chuyen tat ca thep gia cuong goi tren (TopAdd) hien co sang Lop nay (1, 2 hoac 3)\"},\"bot_add_layer\":{\"type\":\"integer\",\"description\":\"Chuyen tat ca thep gia cuong nhip duoi (BottomAdd) hien co sang Lop nay (1, 2 hoac 3)\"},\"top_layer2_mode\":{\"type\":\"string\",\"description\":\"Kieu phan bo thanh Lop 2/3 tren MCN: 'BunchedSides', 'EvenColumns', 'CustomPick'\"},\"bot_layer2_mode\":{\"type\":\"string\",\"description\":\"Kieu phan bo thanh Lop 2/3 duoi MCN: 'BunchedSides', 'EvenColumns', 'CustomPick'\"},\"top_layer2_custom_cols\":{\"type\":\"string\",\"description\":\"Chi so cot 1-based cho thanh Lop 2/3 tren khi CustomPick, vi du '1,4'\"},\"bot_layer2_custom_cols\":{\"type\":\"string\",\"description\":\"Chi so cot 1-based cho thanh Lop 2/3 duoi khi CustomPick, vi du '1,4'\"},\"rebar_ops\":{\"type\":\"array\",\"description\":\"Cong cu van nang (Universal CRUD) de Them / Sua / Xoa bat ky thanh RebarSetModel nao trong dam theo chi so hoac bo loc\",\"items\":{\"type\":\"object\",\"properties\":{\"op\":{\"type\":\"string\",\"description\":\"'update' (mac dinh), 'add', hoac 'delete'\"},\"rebar_index\":{\"type\":\"integer\",\"description\":\"Chi so 0-based cua RebarSet trong danh sach rebar_sets (tu inspect)\"},\"rebar_number\":{\"type\":\"integer\",\"description\":\"Chi so 1-based cua RebarSet (1..N)\"},\"type\":{\"type\":\"string\",\"description\":\"Loc hoac tao theo loai: 'TopMain', 'BottomMain', 'TopAdd', 'BottomAdd', 'Stirrup', 'SideBar'\"},\"from_layer\":{\"type\":\"integer\",\"description\":\"Loc cac thanh dang o lop nay (1, 2, 3) de cap nhat/xoa\"},\"layer_index\":{\"type\":\"integer\",\"description\":\"Lop thep moi can dat (1, 2, hoac 3)\"},\"quantity\":{\"type\":\"integer\",\"description\":\"So luong thanh moi\"},\"diameter\":{\"type\":\"string\",\"description\":\"Duong kinh moi, vi du 'D18'\"},\"spec\":{\"type\":\"string\",\"description\":\"Quy cach nhanh, vi du '2D18' hoac 'L2:2D18'\"},\"placement_mode\":{\"type\":\"string\",\"description\":\"'BySupport' hoac 'BySpan'\"},\"support_index\":{\"type\":\"integer\",\"description\":\"Loc hoac dat tai Goi (1-based: 1=G1...)\"},\"start_support\":{\"type\":\"integer\",\"description\":\"Goi bat dau (1-based)\"},\"end_support\":{\"type\":\"integer\",\"description\":\"Goi ket thuc (1-based)\"},\"span_index\":{\"type\":\"integer\",\"description\":\"Loc hoac dat tai Nhip bat dau (1-based: 1=N1...)\"},\"end_span_index\":{\"type\":\"integer\",\"description\":\"Nhip ket thuc (1-based)\"},\"layer2_mode\":{\"type\":\"string\",\"description\":\"'BunchedSides', 'EvenColumns', 'CustomPick'\"},\"custom_cols\":{\"type\":\"string\",\"description\":\"Vi tri cot 1-based tren MCN, vi du '1,4'\"},\"section_index\":{\"type\":\"string\",\"description\":\"Vi tri cot 0-based tren MCN, vi du '0,1,2'\"},\"is_auto_anchor\":{\"type\":\"boolean\"},\"anchor_left_mm\":{\"type\":\"number\"},\"anchor_right_mm\":{\"type\":\"number\"},\"hook_left_mm\":{\"type\":\"number\"},\"hook_right_mm\":{\"type\":\"number\"},\"spacing_support_mm\":{\"type\":\"number\"},\"spacing_center_mm\":{\"type\":\"number\"},\"stirrup_dist\":{\"type\":\"string\",\"description\":\"'Files3Zone', 'Uniform', 'TwoZone', 'ThreeZone', 'LapZone'\"},\"split_side\":{\"type\":\"string\",\"description\":\"'None', 'Left', 'Right'\"}}}},\"main_bars\":{\"type\":\"array\",\"description\":\"Danh sach thep chu tuy chinh theo doan goi\",\"items\":{\"type\":\"object\",\"properties\":{\"position\":{\"type\":\"string\",\"description\":\"'top' hoac 'bottom'\"},\"spec\":{\"type\":\"string\",\"description\":\"Vi du '2D18', '3D20+2D18', 'L2:2D18'\"},\"layer\":{\"type\":\"integer\",\"description\":\"Lop mac dinh (1, 2, 3)\"},\"start_support\":{\"type\":\"integer\",\"description\":\"Goi bat dau (1-based, mac dinh 1)\"},\"end_support\":{\"type\":\"integer\",\"description\":\"Goi ket thuc (1-based, mac dinh goi cuoi)\"},\"anchor_left_mm\":{\"type\":\"number\"},\"hook_left_mm\":{\"type\":\"number\"},\"anchor_right_mm\":{\"type\":\"number\"},\"hook_right_mm\":{\"type\":\"number\"},\"layer2_mode\":{\"type\":\"string\",\"description\":\"'BunchedSides', 'EvenColumns', 'CustomPick'\"},\"custom_cols\":{\"type\":\"string\"},\"section_index\":{\"type\":\"string\"}}}},\"support_top_adds\":{\"type\":\"array\",\"description\":\"Danh sach thep gia cuong goi tren cho tung Goi rieng biet\",\"items\":{\"type\":\"object\",\"properties\":{\"support_index\":{\"type\":\"integer\",\"description\":\"Chi so Goi (1-based: 1=G1, 2=G2...)\"},\"spec\":{\"type\":\"string\",\"description\":\"Vi du '2D18', 'L2:2D18', '2D20+2D18' (bo trong neu chi doi layer/neo cua thanh hien co; truyen 'none' de xoa)\"},\"layer\":{\"type\":\"integer\",\"description\":\"Lop dat thep gia cuong goi (1, 2 hoac 3)\"},\"layer2_mode\":{\"type\":\"string\",\"description\":\"'BunchedSides', 'EvenColumns', 'CustomPick'\"},\"custom_cols\":{\"type\":\"string\"},\"section_index\":{\"type\":\"string\"},\"extend_left_mm\":{\"type\":\"number\",\"description\":\"Chieu dai vuon sang nhip trai (mm, bo trong = tu tinh Ln/4)\"},\"extend_right_mm\":{\"type\":\"number\",\"description\":\"Chieu dai vuon sang nhip phai (mm, bo trong = tu tinh Ln/4)\"},\"hook_left_mm\":{\"type\":\"number\"},\"hook_right_mm\":{\"type\":\"number\"}}}},\"span_bottom_adds\":{\"type\":\"array\",\"description\":\"Danh sach thep gia cuong bung duoi cho tung Nhip rieng biet\",\"items\":{\"type\":\"object\",\"properties\":{\"span_index\":{\"type\":\"integer\",\"description\":\"Chi so Nhip bat dau (1-based: 1=N1, 2=N2...)\"},\"end_span_index\":{\"type\":\"integer\",\"description\":\"Chi so Nhip ket thuc (1-based, mac dinh = span_index)\"},\"spec\":{\"type\":\"string\",\"description\":\"Vi du '2D18', 'L2:2D18', '3D20+2D18' (bo trong neu chi doi layer/chieu dai cua thanh hien co; truyen 'none' de xoa)\"},\"layer\":{\"type\":\"integer\",\"description\":\"Lop dat thep gia cuong bung duoi (1, 2 hoac 3)\"},\"layer2_mode\":{\"type\":\"string\",\"description\":\"'BunchedSides', 'EvenColumns', 'CustomPick'\"},\"custom_cols\":{\"type\":\"string\"},\"section_index\":{\"type\":\"string\"},\"half_length_mm\":{\"type\":\"number\",\"description\":\"Nua chieu dai thanh gia cuong duoi (mm, bo trong = tu tinh theo Ln - 2*Ln/6)\"},\"hook_left_mm\":{\"type\":\"number\"},\"hook_right_mm\":{\"type\":\"number\"}}}},\"span_stirrups\":{\"type\":\"array\",\"description\":\"Danh sach thep dai chinh cho tung Nhip rieng biet\",\"items\":{\"type\":\"object\",\"properties\":{\"span_index\":{\"type\":\"integer\",\"description\":\"Chi so Nhip (1-based: 1=N1...)\"},\"spec\":{\"type\":\"string\",\"description\":\"Vi du 'D8a100/200' hoac 'D10a100/150'\"},\"stirrup_dist\":{\"type\":\"string\",\"description\":\"'Files3Zone', 'Uniform', 'TwoZone', 'ThreeZone', 'LapZone'\"}}}},\"section_stirrup\":{\"type\":\"object\",\"description\":\"Cau hinh dai cau tao tren Mat Cat Ngang (MCN)\",\"properties\":{\"mode\":{\"type\":\"string\",\"description\":\"'auto_c', 'auto_closed', 'custom', hoac 'clear'\"},\"span_index\":{\"type\":\"integer\",\"description\":\"Nhip ap dung (1-based, mac dinh 1)\"},\"vertical_indices\":{\"type\":\"string\",\"description\":\"Vi du '2,3' (Dai C) hoac '2-3' (Dai long kin)\"},\"horizontal_indices\":{\"type\":\"string\",\"description\":\"Vi du '1' hoac '1,2' (Dai ngang)\"},\"defined_pairs\":{\"type\":\"string\",\"description\":\"Cac cap cham thep 1-based tren MCN, vi du '2-6,3-7'\"},\"dia\":{\"type\":\"string\",\"description\":\"Vi du 'D8'\"},\"h_dia\":{\"type\":\"string\",\"description\":\"Vi du 'D8'\"},\"h_spacing_mm\":{\"type\":\"number\",\"description\":\"Vi du 300\"},\"spacing_support_mm\":{\"type\":\"number\"},\"spacing_center_mm\":{\"type\":\"number\"},\"sync_all_spans\":{\"type\":\"boolean\",\"description\":\"Dong bo sang tat ca cac nhip cua dam, mac dinh true\"}}},\"sidebars\":{\"type\":\"object\",\"description\":\"Cau hinh thep gia ben hong dam cao\",\"properties\":{\"layers\":{\"type\":\"integer\",\"description\":\"So lop thep gia (0..5)\"},\"dia_mm\":{\"type\":\"integer\",\"description\":\"Duong kinh mm, vi du 12 hoac 14\"},\"min_height_mm\":{\"type\":\"number\",\"description\":\"Chieu cao dam toi thieu dat thep gia (mm), mac dinh 450\"},\"continuous\":{\"type\":\"boolean\",\"description\":\"Chay suot qua goi, mac dinh true\"},\"anchor_mm\":{\"type\":\"number\",\"description\":\"Neo vao goi (mm), mac dinh 200\"},\"tie_dia\":{\"type\":\"string\",\"description\":\"Duong kinh dai giu thep gia, vi du 'D8'\"},\"tie_spacing_mm\":{\"type\":\"number\",\"description\":\"Buoc dai giu thep gia (mm), mac dinh 300\"}}},\"create_3d_rebar\":{\"type\":\"boolean\",\"description\":\"Tao/cap nhat ngay thep 3D Revit cho dam nay, mac dinh true\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG Tab 2 (Mat dung + MCN) gui vao Chat, mac dinh true\"}}}", RequiresTransaction = false)]
	public static void zqVCMiS3tA7(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (uiapplication_0?.ActiveUIDocument == null || document_0 == null)
			{
				mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
				return;
			}
			JObject jObject = ((jobject_0 != null) ? ((JObject)jobject_0.DeepClone()) : new JObject());
			if (jObject["beam_mark"] != null && jObject["beam_marks"] == null)
			{
				jObject["beam_marks"] = new JArray(jObject.Value<string>("beam_mark"));
			}
			if (jObject["beam_id"] != null && jObject["beam_ids"] == null)
			{
				jObject["beam_ids"] = new JArray(jObject.Value<int>("beam_id"));
			}
			if (!hgICM9tMqws(jObject, uiapplication_0, document_0, bool_0: true, bool_1: false, out var tu6LBSsbohRDsb059DZY_, out var vecPAcpH78T, out var mjJ5FRnvP6vIa9YZPf8k_, out var list_, out var string_))
			{
				mcpToolResult_0.Error = string_;
				return;
			}
			JObject jObject2 = jobject_0;
			object obj;
			if (jObject2 != null)
			{
				JToken? jToken = jObject2["apply_scope"];
				if (jToken != null)
				{
					obj = jToken.Value<string>();
					if (obj != null)
					{
						goto IL_0258;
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
			goto IL_0258;
			IL_0258:
			string text = ((string)obj).Trim();
			if (!string.IsNullOrWhiteSpace(text))
			{
				list_ = AqfCM3AdBMU(jObject, vecPAcpH78T, mjJ5FRnvP6vIa9YZPf8k_, list_, text);
			}
			if (list_ == null || list_.Count == 0)
			{
				BeamGroupModel beamGroupModel = vecPAcpH78T.SelectedGroup ?? mjJ5FRnvP6vIa9YZPf8k_.BeamGroups.FirstOrDefault();
				if (beamGroupModel != null)
				{
					list_ = new List<BeamGroupModel> { beamGroupModel };
				}
			}
			List<BeamGroupModel> O3yPANC9aWp = (list_ ?? new List<BeamGroupModel>()).Where((BeamGroupModel g) => g != null && g.Spans != null && g.Spans.Count > 0).ToList();
			if (O3yPANC9aWp.Count != 0)
			{
				JObject jObject3 = jobject_0;
				bool? flag;
				if (jObject3 == null)
				{
					flag = null;
				}
				else
				{
					JToken? jToken2 = jObject3["create_3d_rebar"];
					flag = ((jToken2 != null) ? new bool?(jToken2.Value<bool>()) : ((bool?)null));
				}
				bool hhLPARSQOO1 = flag ?? true;
				JObject jObject4 = jobject_0;
				bool? flag2;
				if (jObject4 == null)
				{
					flag2 = null;
				}
				else
				{
					JToken? jToken3 = jObject4["capture_preview"];
					flag2 = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
				}
				bool flag3 = flag2 ?? true;
				JObject jObject5 = jobject_0;
				bool? flag4;
				if (jObject5 == null)
				{
					flag4 = null;
				}
				else
				{
					JToken? jToken4 = jObject5["clear_existing_add_bars"];
					flag4 = ((jToken4 != null) ? new bool?(jToken4.Value<bool>()) : ((bool?)null));
				}
				bool? flag5 = flag4;
				bool r5qPATVpjPv = flag5 == true;
				JObject jObject6 = jobject_0;
				int? num;
				if (jObject6 != null)
				{
					JToken? jToken5 = jObject6["top_add_layer"];
					num = ((jToken5 == null) ? ((int?)null) : jToken5.Value<int?>());
				}
				else
				{
					num = null;
				}
				int? NepPA3UvmiQ = num;
				JObject jObject7 = jobject_0;
				int? num2;
				if (jObject7 != null)
				{
					JToken? jToken6 = jObject7["bot_add_layer"];
					num2 = ((jToken6 != null) ? jToken6.Value<int?>() : ((int?)null));
				}
				else
				{
					num2 = null;
				}
				int? keDPAZdUPLN = num2;
				JObject jObject8 = jobject_0;
				double? num3;
				if (jObject8 == null)
				{
					num3 = null;
				}
				else
				{
					JToken? jToken7 = jObject8["min_span_for_add_mm"];
					num3 = ((jToken7 != null) ? jToken7.Value<double?>() : ((double?)null));
				}
				double? num4 = num3;
				double? num5;
				if (num4.HasValue)
				{
					num5 = num4;
				}
				else
				{
					JObject jObject9 = jobject_0;
					if (jObject9 != null)
					{
						JToken? jToken8 = jObject9["limit_add_rebar_span_mm"];
						num5 = ((jToken8 != null) ? jToken8.Value<double?>() : ((double?)null));
					}
					else
					{
						num5 = null;
					}
				}
				double? ffvPAPViOft = num5;
				int nsLPAJ4AWCd = 0;
				bThCMBBrMQZ(vecPAcpH78T, uiapplication_0.ActiveUIDocument, () =>
				{
					foreach (BeamGroupModel item in O3yPANC9aWp)
					{
						ntkCMhdeDN7(vecPAcpH78T, item);
						if (item.RebarSets.Count == 0)
						{
							McpUiAutomationHelper.P3SCl2S5AqM(vecPAcpH78T, typeof(BeamDetailingViewModel), "InitializeDefaultRebarForGroup", item);
						}
						if (r5qPATVpjPv)
						{
							for (int num6 = item.RebarSets.Count - 1; num6 >= 0; num6--)
							{
								RebarSetModel rebarSetModel = item.RebarSets[num6];
								if (rebarSetModel != null && (rebarSetModel.Type == BeamRebarType.TopAdd || rebarSetModel.Type == BeamRebarType.BottomAdd))
								{
									item.RebarSets.RemoveAt(num6);
								}
							}
						}
						if (NepPA3UvmiQ.HasValue || keDPAZdUPLN.HasValue || jobject_0?["top_layer2_mode"] != null || jobject_0?["bot_layer2_mode"] != null || jobject_0?["top_layer2_custom_cols"] != null || jobject_0?["bot_layer2_custom_cols"] != null)
						{
							wQoCMW0xsPo(vecPAcpH78T, item, jobject_0, NepPA3UvmiQ, keDPAZdUPLN, null);
						}
						int count = item.Spans.Count;
						int num7 = count;
						if (jobject_0?["main_bars"] is JArray { Count: >0 } jArray)
						{
							foreach (JObject item2 in jArray.OfType<JObject>())
							{
								bool flag6;
								BeamRebarType beamRebarType = ((!(flag6 = !string.Equals(item2.Value<string>("position"), "bottom", StringComparison.OrdinalIgnoreCase))) ? BeamRebarType.BottomMain : BeamRebarType.TopMain);
								int val = num7 - 1;
								JToken? jToken9 = item2["start_support"];
								int num8 = Math.Max(0, Math.Min(val, (jToken9 != null) ? jToken9.Value<int>() : 0));
								int val2 = num8 + 1;
								JToken? jToken10 = item2["end_support"];
								int num9 = Math.Max(val2, Math.Min(num7, ((jToken10 != null) ? jToken10.Value<int>() : (num7 + 1)) - 1));
								JToken? jToken11 = item2["layer"];
								int val3;
								if (jToken11 != null)
								{
									val3 = jToken11.Value<int>();
								}
								else
								{
									JToken? jToken12 = item2["layer_index"];
									val3 = ((jToken12 == null) ? 1 : jToken12.Value<int>());
								}
								int num10 = Math.Max(1, val3);
								for (int num11 = item.RebarSets.Count - 1; num11 >= 0; num11--)
								{
									RebarSetModel rebarSetModel2 = item.RebarSets[num11];
									if (rebarSetModel2 != null && rebarSetModel2.Type == beamRebarType && rebarSetModel2.StartSupportIndex == num8 && rebarSetModel2.EndSupportIndex == num9 && ((item2["layer"] == null && item2["layer_index"] == null) || rebarSetModel2.LayerIndex == num10))
									{
										item.RebarSets.RemoveAt(num11);
									}
								}
								List<McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx> list = McpUiAutomationHelper.AmDCl5nVUZp(item2.Value<string>("spec"), vecPAcpH78T.BarDiameters, num10);
								object obj2 = item2.Value<string>("layer2_mode");
								if (obj2 == null)
								{
									if (!flag6)
									{
										JObject jObject10 = jobject_0;
										if (jObject10 == null)
										{
											obj2 = null;
										}
										else
										{
											JToken? jToken13 = jObject10["bot_layer2_mode"];
											obj2 = ((jToken13 != null) ? jToken13.Value<string>() : null);
										}
									}
									else
									{
										JObject jObject11 = jobject_0;
										if (jObject11 == null)
										{
											obj2 = null;
										}
										else
										{
											JToken? jToken14 = jObject11["top_layer2_mode"];
											obj2 = ((jToken14 != null) ? jToken14.Value<string>() : null);
										}
									}
								}
								LayerBarDistributionMode layerBarDistributionMode = UpSCMoeoLun((string)obj2);
								object obj3 = item2.Value<string>("custom_cols");
								if (obj3 == null)
								{
									if (flag6)
									{
										JObject jObject12 = jobject_0;
										if (jObject12 != null)
										{
											JToken? jToken15 = jObject12["top_layer2_custom_cols"];
											if (jToken15 != null)
											{
												obj3 = jToken15.Value<string>();
												if (obj3 != null)
												{
													goto IL_1773;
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
									}
									else
									{
										JObject jObject13 = jobject_0;
										if (jObject13 != null)
										{
											JToken? jToken16 = jObject13["bot_layer2_custom_cols"];
											if (jToken16 == null)
											{
												obj3 = null;
											}
											else
											{
												obj3 = jToken16.Value<string>();
												if (obj3 != null)
												{
													goto IL_1773;
												}
											}
										}
										else
										{
											obj3 = null;
										}
									}
									obj3 = "";
								}
								goto IL_1773;
								IL_1773:
								string text3 = (string)obj3;
								string text4 = item2.Value<string>("section_index");
								bool flag7 = item2["anchor_left_mm"] != null || item2["anchor_right_mm"] != null || item2["hook_left_mm"] != null || item2["hook_right_mm"] != null;
								foreach (McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx item3 in list)
								{
									RebarSetModel rebarSetModel3 = new RebarSetModel
									{
										Type = beamRebarType,
										Diameter = item3.DiameterStr,
										Quantity = item3.Quantity,
										LayerIndex = item3.LayerIndex,
										StartSupportIndex = num8,
										EndSupportIndex = num9,
										LayerDistributionMode = ((item3.LayerIndex >= 2) ? layerBarDistributionMode : LayerBarDistributionMode.BunchedSides),
										CustomColumnIndices = ((item3.LayerIndex < 2) ? "" : text3),
										IsAutoAnchor = !flag7
									};
									if (!string.IsNullOrWhiteSpace(text4))
									{
										rebarSetModel3.SectionIndex = text4;
									}
									if (!string.IsNullOrWhiteSpace(item2.Value<string>("split_side")))
									{
										rebarSetModel3.SplitSide = pL4CMqdbhol(item2.Value<string>("split_side"));
									}
									if (flag7)
									{
										JToken? jToken17 = item2["anchor_left_mm"];
										rebarSetModel3.AnchorLeft = ((jToken17 != null) ? jToken17.Value<double>() : 0.0);
										JToken? jToken18 = item2["hook_left_mm"];
										rebarSetModel3.AnchorXLeft = ((jToken18 != null) ? jToken18.Value<double>() : 0.0);
										JToken? jToken19 = item2["anchor_right_mm"];
										rebarSetModel3.AnchorRight = ((jToken19 == null) ? 0.0 : jToken19.Value<double>());
										JToken? jToken20 = item2["hook_right_mm"];
										rebarSetModel3.AnchorXRight = ((jToken20 == null) ? 0.0 : jToken20.Value<double>());
									}
									rebarSetModel3.UpdateName();
									rebarSetModel3.NotifyLayerDistributionChanged();
									item.RebarSets.Add(rebarSetModel3);
								}
							}
						}
						if (jobject_0?["support_top_adds"] is JArray { Count: >0 } jArray2)
						{
							double num12 = ((vecPAcpH78T.SupportReinforcementDivisor <= 0.0) ? 4.0 : vecPAcpH78T.SupportReinforcementDivisor);
							foreach (JObject item4 in jArray2.OfType<JObject>())
							{
								JToken? jToken21 = item4["support_index"];
								int UwwPAbGuNbh = Math.Max(0, Math.Min(num7, ((jToken21 == null) ? 1 : jToken21.Value<int>()) - 1));
								JToken? jToken22 = item4["layer"];
								int val4;
								if (jToken22 == null)
								{
									JToken? jToken23 = item4["layer_index"];
									val4 = ((jToken23 == null) ? (NepPA3UvmiQ ?? 1) : jToken23.Value<int>());
								}
								else
								{
									val4 = jToken22.Value<int>();
								}
								int num13 = Math.Max(1, val4);
								string text5 = item4.Value<string>("spec");
								if (string.IsNullOrWhiteSpace(text5))
								{
									foreach (RebarSetModel item5 in item.RebarSets.Where((RebarSetModel r) => r != null && r.Type == BeamRebarType.TopAdd && r.StartSupportIndex == UwwPAbGuNbh && r.EndSupportIndex == UwwPAbGuNbh))
									{
										if (item4["layer"] != null || item4["layer_index"] != null || NepPA3UvmiQ.HasValue)
										{
											item5.LayerIndex = num13;
										}
										if (item4["layer2_mode"] != null)
										{
											item5.LayerDistributionMode = UpSCMoeoLun(item4.Value<string>("layer2_mode"));
										}
										if (item4["custom_cols"] != null)
										{
											item5.CustomColumnIndices = item4.Value<string>("custom_cols") ?? "";
										}
										if (item4["section_index"] != null)
										{
											item5.SectionIndex = item4.Value<string>("section_index") ?? item5.SectionIndex;
										}
										if (item4["extend_left_mm"] != null || item4["extend_right_mm"] != null || item4["hook_left_mm"] != null || item4["hook_right_mm"] != null)
										{
											item5.IsAutoAnchor = false;
											if (item4["extend_left_mm"] != null)
											{
												item5.AnchorLeft = item4.Value<double>("extend_left_mm");
											}
											if (item4["extend_right_mm"] != null)
											{
												item5.AnchorRight = item4.Value<double>("extend_right_mm");
											}
											if (item4["hook_left_mm"] != null)
											{
												item5.AnchorXLeft = item4.Value<double>("hook_left_mm");
											}
											if (item4["hook_right_mm"] != null)
											{
												item5.AnchorXRight = item4.Value<double>("hook_right_mm");
											}
										}
										item5.UpdateName();
										item5.NotifyLayerDistributionChanged();
									}
									continue;
								}
								for (int num14 = item.RebarSets.Count - 1; num14 >= 0; num14--)
								{
									RebarSetModel rebarSetModel4 = item.RebarSets[num14];
									if (rebarSetModel4 != null && rebarSetModel4.Type == BeamRebarType.TopAdd && rebarSetModel4.StartSupportIndex == UwwPAbGuNbh && rebarSetModel4.EndSupportIndex == UwwPAbGuNbh)
									{
										item.RebarSets.RemoveAt(num14);
									}
								}
								List<McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx> list2 = McpUiAutomationHelper.AmDCl5nVUZp(text5, vecPAcpH78T.BarDiameters, num13);
								if (list2.Count == 0)
								{
									continue;
								}
								bool flag8 = item4["extend_left_mm"] != null || item4["extend_right_mm"] != null || item4["hook_left_mm"] != null || item4["hook_right_mm"] != null;
								object obj4 = item4.Value<string>("layer2_mode");
								if (obj4 == null)
								{
									JObject jObject14 = jobject_0;
									if (jObject14 != null)
									{
										JToken? jToken24 = jObject14["top_layer2_mode"];
										obj4 = ((jToken24 == null) ? null : jToken24.Value<string>());
									}
									else
									{
										obj4 = null;
									}
								}
								LayerBarDistributionMode layerBarDistributionMode2 = UpSCMoeoLun((string)obj4);
								object obj5 = item4.Value<string>("custom_cols");
								if (obj5 == null)
								{
									JObject jObject15 = jobject_0;
									if (jObject15 == null)
									{
										obj5 = null;
									}
									else
									{
										JToken? jToken25 = jObject15["top_layer2_custom_cols"];
										if (jToken25 != null)
										{
											obj5 = jToken25.Value<string>();
											if (obj5 != null)
											{
												goto IL_0b2f;
											}
										}
										else
										{
											obj5 = null;
										}
									}
									obj5 = "";
								}
								goto IL_0b2f;
								IL_0b2f:
								string text6 = (string)obj5;
								string text7 = item4.Value<string>("section_index");
								double num15 = 0.0;
								double num16 = 0.0;
								if (UwwPAbGuNbh > 0)
								{
									BeamSpanModel beamSpanModel = item.Spans[UwwPAbGuNbh - 1];
									num15 = Math.Round(Math.Max(0.0, beamSpanModel.Length - 0.5 * beamSpanModel.LeftSupportWidth - 0.5 * beamSpanModel.RightSupportWidth) / num12 / 50.0) * 50.0;
								}
								if (UwwPAbGuNbh < count)
								{
									BeamSpanModel beamSpanModel2 = item.Spans[UwwPAbGuNbh];
									num16 = Math.Round(Math.Max(0.0, beamSpanModel2.Length - 0.5 * beamSpanModel2.LeftSupportWidth - 0.5 * beamSpanModel2.RightSupportWidth) / num12 / 50.0) * 50.0;
								}
								foreach (McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx item6 in list2)
								{
									RebarSetModel rebarSetModel5 = new RebarSetModel
									{
										Type = BeamRebarType.TopAdd,
										PlacementMode = RebarPlacementMode.BySupport,
										Diameter = item6.DiameterStr,
										Quantity = item6.Quantity,
										LayerIndex = item6.LayerIndex,
										StartSupportIndex = UwwPAbGuNbh,
										EndSupportIndex = UwwPAbGuNbh,
										LayerDistributionMode = ((item6.LayerIndex >= 2) ? layerBarDistributionMode2 : LayerBarDistributionMode.BunchedSides),
										CustomColumnIndices = ((item6.LayerIndex < 2) ? "" : text6),
										IsAutoAnchor = !flag8
									};
									JToken? jToken26 = item4["extend_left_mm"];
									rebarSetModel5.AnchorLeft = ((jToken26 == null) ? num15 : jToken26.Value<double>());
									JToken? jToken27 = item4["extend_right_mm"];
									rebarSetModel5.AnchorRight = ((jToken27 != null) ? jToken27.Value<double>() : num16);
									JToken? jToken28 = item4["hook_left_mm"];
									rebarSetModel5.AnchorXLeft = ((jToken28 == null) ? 0.0 : jToken28.Value<double>());
									JToken? jToken29 = item4["hook_right_mm"];
									rebarSetModel5.AnchorXRight = ((jToken29 != null) ? jToken29.Value<double>() : 0.0);
									RebarSetModel rebarSetModel6 = rebarSetModel5;
									if (!string.IsNullOrWhiteSpace(text7))
									{
										rebarSetModel6.SectionIndex = text7;
									}
									rebarSetModel6.UpdateName();
									rebarSetModel6.NotifyLayerDistributionChanged();
									item.RebarSets.Add(rebarSetModel6);
								}
							}
						}
						if (jobject_0?["span_bottom_adds"] is JArray { Count: >0 } jArray3)
						{
							double num17 = ((!(vecPAcpH78T.MidspanReinforcementDivisor <= 0.0)) ? vecPAcpH78T.MidspanReinforcementDivisor : 6.0);
							foreach (JObject item7 in jArray3.OfType<JObject>())
							{
								int val5 = count - 1;
								JToken? jToken30 = item7["span_index"];
								int SjVPAGyDjo5 = Math.Max(0, Math.Min(val5, (jToken30 != null) ? jToken30.Value<int>() : 0));
								int val6 = SjVPAGyDjo5;
								int val7 = count - 1;
								JToken? jToken31 = item7["end_span_index"];
								int hI2PAhpSFUP = Math.Max(val6, Math.Min(val7, ((jToken31 != null) ? jToken31.Value<int>() : (SjVPAGyDjo5 + 1)) - 1));
								JToken? jToken32 = item7["layer"];
								int val8;
								if (jToken32 != null)
								{
									val8 = jToken32.Value<int>();
								}
								else
								{
									JToken? jToken33 = item7["layer_index"];
									val8 = ((jToken33 != null) ? jToken33.Value<int>() : (keDPAZdUPLN ?? 1));
								}
								int num18 = Math.Max(1, val8);
								string text8 = item7.Value<string>("spec");
								if (string.IsNullOrWhiteSpace(text8))
								{
									foreach (RebarSetModel item8 in item.RebarSets.Where((RebarSetModel r) => r != null && r.Type == BeamRebarType.BottomAdd && r.StartSupportIndex == SjVPAGyDjo5 && r.EndSupportIndex == hI2PAhpSFUP + 1))
									{
										if (item7["layer"] != null || item7["layer_index"] != null || keDPAZdUPLN.HasValue)
										{
											item8.LayerIndex = num18;
										}
										if (item7["layer2_mode"] != null)
										{
											item8.LayerDistributionMode = UpSCMoeoLun(item7.Value<string>("layer2_mode"));
										}
										if (item7["custom_cols"] != null)
										{
											item8.CustomColumnIndices = item7.Value<string>("custom_cols") ?? "";
										}
										if (item7["section_index"] != null)
										{
											item8.SectionIndex = item7.Value<string>("section_index") ?? item8.SectionIndex;
										}
										if (item7["half_length_mm"] != null)
										{
											item8.IsAutoAnchor = false;
											double anchorRight = (item8.AnchorLeft = item7.Value<double>("half_length_mm"));
											item8.AnchorRight = anchorRight;
										}
										if (item7["hook_left_mm"] != null)
										{
											item8.AnchorXLeft = item7.Value<double>("hook_left_mm");
										}
										if (item7["hook_right_mm"] != null)
										{
											item8.AnchorXRight = item7.Value<double>("hook_right_mm");
										}
										item8.UpdateName();
										item8.NotifyLayerDistributionChanged();
									}
									continue;
								}
								for (int num20 = item.RebarSets.Count - 1; num20 >= 0; num20--)
								{
									RebarSetModel rebarSetModel7 = item.RebarSets[num20];
									if (rebarSetModel7 != null && rebarSetModel7.Type == BeamRebarType.BottomAdd && rebarSetModel7.StartSupportIndex == SjVPAGyDjo5 && rebarSetModel7.EndSupportIndex == hI2PAhpSFUP + 1)
									{
										item.RebarSets.RemoveAt(num20);
									}
								}
								List<McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx> list3 = McpUiAutomationHelper.AmDCl5nVUZp(text8, vecPAcpH78T.BarDiameters, num18);
								if (list3.Count == 0)
								{
									continue;
								}
								double num21 = 0.0;
								for (int num22 = SjVPAGyDjo5; num22 <= hI2PAhpSFUP; num22++)
								{
									num21 += item.Spans[num22].Length;
								}
								double num23 = Math.Max(0.0, num21 - 0.5 * item.Spans[SjVPAGyDjo5].LeftSupportWidth - 0.5 * item.Spans[hI2PAhpSFUP].RightSupportWidth);
								double num24 = Math.Round((num23 - 2.0 * (num23 / num17)) * 0.5 / 50.0) * 50.0;
								bool flag9 = item7["half_length_mm"] != null;
								JToken? jToken34 = item7["half_length_mm"];
								double num25 = ((jToken34 != null) ? jToken34.Value<double>() : num24);
								object obj6 = item7.Value<string>("layer2_mode");
								if (obj6 == null)
								{
									JObject jObject16 = jobject_0;
									if (jObject16 == null)
									{
										obj6 = null;
									}
									else
									{
										JToken? jToken35 = jObject16["bot_layer2_mode"];
										obj6 = ((jToken35 == null) ? null : jToken35.Value<string>());
									}
								}
								LayerBarDistributionMode layerBarDistributionMode3 = UpSCMoeoLun((string)obj6);
								object obj7 = item7.Value<string>("custom_cols");
								if (obj7 == null)
								{
									JObject jObject17 = jobject_0;
									if (jObject17 != null)
									{
										JToken? jToken36 = jObject17["bot_layer2_custom_cols"];
										if (jToken36 == null)
										{
											obj7 = null;
										}
										else
										{
											obj7 = jToken36.Value<string>();
											if (obj7 != null)
											{
												goto IL_124f;
											}
										}
									}
									else
									{
										obj7 = null;
									}
									obj7 = "";
								}
								goto IL_124f;
								IL_124f:
								string text9 = (string)obj7;
								string text10 = item7.Value<string>("section_index");
								foreach (McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx item9 in list3)
								{
									RebarSetModel rebarSetModel8 = new RebarSetModel
									{
										Type = BeamRebarType.BottomAdd,
										PlacementMode = RebarPlacementMode.BySpan,
										Diameter = item9.DiameterStr,
										Quantity = item9.Quantity,
										LayerIndex = item9.LayerIndex,
										StartSupportIndex = SjVPAGyDjo5,
										EndSupportIndex = hI2PAhpSFUP + 1,
										LayerDistributionMode = ((item9.LayerIndex >= 2) ? layerBarDistributionMode3 : LayerBarDistributionMode.BunchedSides),
										CustomColumnIndices = ((item9.LayerIndex < 2) ? "" : text9),
										IsAutoAnchor = !flag9,
										AnchorLeft = num25,
										AnchorRight = num25
									};
									JToken? jToken37 = item7["hook_left_mm"];
									rebarSetModel8.AnchorXLeft = ((jToken37 == null) ? 0.0 : jToken37.Value<double>());
									JToken? jToken38 = item7["hook_right_mm"];
									rebarSetModel8.AnchorXRight = ((jToken38 == null) ? 0.0 : jToken38.Value<double>());
									RebarSetModel rebarSetModel9 = rebarSetModel8;
									if (!string.IsNullOrWhiteSpace(text10))
									{
										rebarSetModel9.SectionIndex = text10;
									}
									rebarSetModel9.UpdateName();
									rebarSetModel9.NotifyLayerDistributionChanged();
									item.RebarSets.Add(rebarSetModel9);
								}
							}
						}
						if (jobject_0?["span_stirrups"] is JArray { Count: >0 } jArray4)
						{
							RebarHookType selectedHook = vecPAcpH78T.SelectedClosedStirrupHook ?? vecPAcpH78T.AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.IndexOf("135", StringComparison.OrdinalIgnoreCase) >= 0) ?? vecPAcpH78T.AllHookTypes.FirstOrDefault();
							foreach (JObject item10 in jArray4.OfType<JObject>())
							{
								int val9 = count - 1;
								JToken? jToken39 = item10["span_index"];
								int Xv6PA6mRKMp = Math.Max(0, Math.Min(val9, (jToken39 != null) ? jToken39.Value<int>() : 0));
								McpUiAutomationHelper.NPp0wUPoHKs6w2uTPBXE nPp0wUPoHKs6w2uTPBXE = McpUiAutomationHelper.ebTCl1n93IP(item10.Value<string>("spec"), vecPAcpH78T.BarDiameters);
								RebarSetModel rebarSetModel10 = item.RebarSets.FirstOrDefault((RebarSetModel r) => r != null && r.Type == BeamRebarType.Stirrup && r.StartSupportIndex == Xv6PA6mRKMp);
								if (rebarSetModel10 == null)
								{
									rebarSetModel10 = new RebarSetModel
									{
										Type = BeamRebarType.Stirrup,
										StartSupportIndex = Xv6PA6mRKMp,
										EndSupportIndex = Xv6PA6mRKMp + 1,
										SelectedHook = selectedHook
									};
									item.RebarSets.Add(rebarSetModel10);
								}
								rebarSetModel10.Diameter = nPp0wUPoHKs6w2uTPBXE.DiameterStr;
								rebarSetModel10.SpacingSupport = nPp0wUPoHKs6w2uTPBXE.SpacingSupport;
								rebarSetModel10.SpacingCenter = nPp0wUPoHKs6w2uTPBXE.SpacingCenter;
								rebarSetModel10.StirrupDist = ((!string.IsNullOrWhiteSpace(item10.Value<string>("stirrup_dist"))) ? Ns7CMOrnK8o(item10.Value<string>("stirrup_dist")) : ((!nPp0wUPoHKs6w2uTPBXE.IsUniform) ? StirrupDistributionType.Files3Zone : StirrupDistributionType.Uniform));
								rebarSetModel10.NotifyStirrupUpdate();
								rebarSetModel10.UpdateName();
							}
						}
						if (jobject_0?["rebar_ops"] is JArray { Count: >0 } jArray5)
						{
							wL9CM5Wr2pq(vecPAcpH78T, item, jArray5);
						}
						if (ffvPAPViOft.HasValue && !(ffvPAPViOft.Value <= 100.0))
						{
							bEmCM8A7NEu(vecPAcpH78T, item, ffvPAPViOft.Value);
						}
						McpUiAutomationHelper.P3SCl2S5AqM(vecPAcpH78T, typeof(BeamDetailingViewModel), "RecalculateAnchorsForGroup", item);
						if (jobject_0?["sidebars"] is JObject jObject18)
						{
							if (jObject18["min_height_mm"] != null)
							{
								vecPAcpH78T.SideBarMinHeight = jObject18.Value<double>("min_height_mm");
							}
							if (jObject18["dia_mm"] != null)
							{
								vecPAcpH78T.SideBarDiameter = McpUiAutomationHelper.MSGCl7H316x(jObject18.Value<int>("dia_mm"));
							}
							if (jObject18["continuous"] != null)
							{
								vecPAcpH78T.SideBarContinuous = jObject18.Value<bool>("continuous");
							}
							if (jObject18["anchor_mm"] != null)
							{
								vecPAcpH78T.SideBarAnchor = jObject18.Value<double>("anchor_mm");
							}
							if (jObject18["tie_dia"] != null)
							{
								vecPAcpH78T.SideBarTieDiameter = jObject18.Value<string>("tie_dia");
							}
							if (jObject18["tie_spacing_mm"] != null)
							{
								vecPAcpH78T.SideBarTieSpacing = jObject18.Value<double>("tie_spacing_mm");
							}
							if (jObject18["layers"] != null)
							{
								vecPAcpH78T.SideBarLayers = Math.Max(0, Math.Min(5, jObject18.Value<int>("layers")));
								if (vecPAcpH78T.SideBarLayers <= 0)
								{
									vecPAcpH78T.ClearSideBarCommand?.Execute(null);
								}
								else
								{
									vecPAcpH78T.ApplySideBarCommand?.Execute(null);
								}
								McpUiAutomationHelper.P3SCl2S5AqM(vecPAcpH78T, typeof(BeamDetailingViewModel), "EnsureSectionSideBarsForSpan", 0);
							}
						}
						if (jobject_0?["section_stirrup"] is JObject jObject19)
						{
							string text11 = (jObject19.Value<string>("mode") ?? "custom").Trim().ToLowerInvariant();
							int val10 = count - 1;
							JToken? jToken40 = jObject19["span_index"];
							int num26 = Math.Max(0, Math.Min(val10, (jToken40 != null) ? jToken40.Value<int>() : 0));
							string text12 = $"Span {num26 + 1}";
							if (vecPAcpH78T.SectionViews.Contains(text12))
							{
								vecPAcpH78T.SelectedSectionView = text12;
							}
							switch (text11)
							{
							default:
								if (McpUiAutomationHelper.P3SCl2S5AqM(vecPAcpH78T, typeof(BeamDetailingViewModel), "GetOrCreateCurrentSpanStirrup", num26) is BeamStructuralStirrupModel beamStructuralStirrupModel)
								{
									if (jObject19["vertical_indices"] != null)
									{
										string text13 = jObject19.Value<string>("vertical_indices") ?? "";
										beamStructuralStirrupModel.UseClosedStirrup = text13.IndexOf("-", StringComparison.Ordinal) >= 0;
										beamStructuralStirrupModel.VerticalIndicesString = text13;
									}
									if (jObject19["horizontal_indices"] != null)
									{
										beamStructuralStirrupModel.HorizontalIndicesString = jObject19.Value<string>("horizontal_indices") ?? "";
									}
									if (!string.IsNullOrWhiteSpace(jObject19.Value<string>("defined_pairs")))
									{
										beamStructuralStirrupModel.DefinedPairs.Clear();
										string[] array = jObject19.Value<string>("defined_pairs").Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
										for (int num27 = 0; num27 < array.Length; num27++)
										{
											string[] array2 = array[num27].Split(new char[1] { '-' }, StringSplitOptions.RemoveEmptyEntries);
											if (array2.Length == 2 && int.TryParse(array2[0].Trim(), out var result) && int.TryParse(array2[1].Trim(), out var result2))
											{
												beamStructuralStirrupModel.DefinedPairs.Add(Tuple.Create(result, result2));
											}
										}
									}
									if (!string.IsNullOrWhiteSpace(jObject19.Value<string>("dia")))
									{
										beamStructuralStirrupModel.Diameter = jObject19.Value<string>("dia");
									}
									if (!string.IsNullOrWhiteSpace(jObject19.Value<string>("h_dia")))
									{
										beamStructuralStirrupModel.HDiameter = jObject19.Value<string>("h_dia");
									}
									if (jObject19["h_spacing_mm"] != null)
									{
										beamStructuralStirrupModel.HSpacing = jObject19.Value<double>("h_spacing_mm");
									}
									if (jObject19["spacing_support_mm"] != null)
									{
										beamStructuralStirrupModel.SpacingSupport = jObject19.Value<double>("spacing_support_mm");
									}
									if (jObject19["spacing_center_mm"] != null)
									{
										beamStructuralStirrupModel.SpacingCenter = jObject19.Value<double>("spacing_center_mm");
									}
									JToken? jToken41 = jObject19["sync_all_spans"];
									if (jToken41 == null || jToken41.Value<bool>())
									{
										McpUiAutomationHelper.P3SCl2S5AqM(vecPAcpH78T, typeof(BeamDetailingViewModel), "SyncStructuralStirrupAcrossAllSpans", beamStructuralStirrupModel, true, true);
									}
								}
								break;
							case "auto_closed":
								vecPAcpH78T.SectionAutoClosedCommand?.Execute(null);
								break;
							case "clear":
							case "none":
								vecPAcpH78T.SectionClearStirrupCommand?.Execute(null);
								break;
							case "auto_c":
								vecPAcpH78T.SectionAutoCCommand?.Execute(null);
								break;
							}
						}
						GWbCMXyt2yC(vecPAcpH78T, item);
					}
					ntkCMhdeDN7(vecPAcpH78T, O3yPANC9aWp[0]);
					vecPAcpH78T.SelectedCanvasTabIndex = 1;
					jq5CM0WvMae(vecPAcpH78T);
					if (hhLPARSQOO1)
					{
						vecPAcpH78T.CreateReinforcement(O3yPANC9aWp, silent: true);
						nsLPAJ4AWCd = HASCMf9MLqk(document_0, O3yPANC9aWp);
					}
				});
				BeamGroupModel beamGroupModel2 = O3yPANC9aWp[0];
				StringBuilder stringBuilder = new StringBuilder();
				if (O3yPANC9aWp.Count != 1)
				{
					stringBuilder.AppendLine($"Đã tinh chỉnh chi tiết cốt thép cho {O3yPANC9aWp.Count} nhóm dầm trên Tool V1" + (hhLPARSQOO1 ? $" và cập nhật {nsLPAJ4AWCd} thanh/nhóm thép 3D Revit:" : ":"));
					foreach (BeamGroupModel item11 in O3yPANC9aWp.Take(12))
					{
						StringBuilder stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder3 = stringBuilder2;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(14, 4, stringBuilder2);
						handler.AppendLiteral("• ");
						handler.AppendFormatted(item11.Name);
						handler.AppendLiteral(" (");
						handler.AppendFormatted(item11.SectionDisplayText);
						handler.AppendLiteral(", ");
						handler.AppendFormatted(item11.Spans.Count);
						handler.AppendLiteral(" nhịp): ");
						handler.AppendFormatted(p7cCMI8LEym(item11));
						stringBuilder3.AppendLine(ref handler);
					}
				}
				else
				{
					stringBuilder.AppendLine($"Đã tinh chỉnh chi tiết cốt thép dầm {beamGroupModel2.Name} ({beamGroupModel2.SectionDisplayText}, {beamGroupModel2.Spans.Count} nhịp) trên Tool V1" + ((!hhLPARSQOO1) ? ":" : $" và cập nhật {nsLPAJ4AWCd} thanh/nhóm thép 3D Revit:"));
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
					handler.AppendLiteral("• Tổ hợp thép hiện tại: ");
					handler.AppendFormatted(p7cCMI8LEym(beamGroupModel2));
					stringBuilder4.AppendLine(ref handler);
				}
				if (flag3 && tu6LBSsbohRDsb059DZY_ != null)
				{
					string text2 = AxCCM2ZqFvY(tu6LBSsbohRDsb059DZY_, vecPAcpH78T, "BeamV1_DetailSpans");
					if (!string.IsNullOrEmpty(text2))
					{
						StringBuilder stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder5 = stringBuilder2;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
						handler.AppendLiteral("[OUTPUT_IMAGE]: ");
						handler.AppendFormatted(text2);
						stringBuilder5.AppendLine(ref handler);
						mcpToolResult_0.Data["preview_image_path"] = text2;
						mcpToolResult_0.Data["preview_image"] = text2;
					}
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["beam_mark"] = beamGroupModel2.Name;
				mcpToolResult_0.Data["applied_group_count"] = O3yPANC9aWp.Count;
				mcpToolResult_0.Data["rebar_summary"] = p7cCMI8LEym(beamGroupModel2);
				mcpToolResult_0.Data["created_3d_rebar_count"] = nsLPAJ4AWCd;
				mcpToolResult_0.Data["group_detail"] = IctCMSph5Ma(vecPAcpH78T, beamGroupModel2);
				mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay nhom dam hop le de tinh chinh chi tiet.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_beam_v1_detail_spans: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_beam_v1_config_and_preview", "Module 5 (Tool Ve Thep Dam V1): Chinh 100% Cai Dat Chung & Ma Tran Neo 12 O (Cover, khoang cach lop LayerSpacing, he so neo Top/Bottom 40d/25d, be ke thep duoi, he so cat gia cuong goi Ln/4 & nhip Ln/6, buoc dai & vung goi, dai treo DP & thep vai bo Fx, gom nhom Rebar, Preset TCVN hoac anchor_matrix 12 o), nap cau hinh tu thu muc .htrebar/.beamcfg, chuyen Tab (1..4) / doi Dam / doi Nhip MCN va chup anh PNG sac net.", "{\"type\":\"object\",\"properties\":{\"select_mark\":{\"type\":\"string\",\"description\":\"Chon dam co Mark nay de xem tren Canvas, vi du 'Dm-5' hoac 'D2-8'\"},\"level_name\":{\"type\":\"string\",\"description\":\"Chon tang tren Mat bang Tab 1, vi du 'T2', 'MÁI'\"},\"tab\":{\"type\":\"string\",\"description\":\"Chuyen Tab va chup anh: 'floor_plan' (Tab 1), 'elevation_3d' (Tab 2), 'section' (MCN Tab 2), 'shop_drawing' (Tab 3), 'schedule' (Tab 4), hoac 'window' (toan cua so)\"},\"section_span_index\":{\"type\":\"integer\",\"description\":\"Chon Nhip xem Mat Cat Ngang (1-based: 1=Span 1, 2=Span 2...)\"},\"cover_mm\":{\"type\":\"number\",\"description\":\"Lop be tong bao ve (mm), mac dinh 25\"},\"layer_spacing_mm\":{\"type\":\"number\",\"description\":\"Khoang cach tim giua 2 lop thep L1-L2 (mm), mac dinh 40\"},\"top_anchor_mult\":{\"type\":\"number\",\"description\":\"He so chieu dai neo thep tren (vi du 40 -> 40d)\"},\"bot_anchor_mult\":{\"type\":\"number\",\"description\":\"He so chieu dai neo thep duoi (vi du 25 -> 25d)\"},\"min_bend_length_mm\":{\"type\":\"number\",\"description\":\"Chieu dai be ke toi thieu thep tren (mm), mac dinh 150\"},\"bottom_bend_length_mm\":{\"type\":\"number\",\"description\":\"Chieu dai doan be ke thep duoi (mm), mac dinh 200\"},\"top_add_edge_offset_mm\":{\"type\":\"number\",\"description\":\"Khoang cach mep goi den diem uon thep gia cuong (mm), mac dinh 40\"},\"support_divisor\":{\"type\":\"number\",\"description\":\"He so vuon thep gia cuong goi Ln/n (mac dinh 4)\"},\"midspan_divisor\":{\"type\":\"number\",\"description\":\"He so cat thep gia cuong nhip Ln/n (mac dinh 6)\"},\"extend_top_add_at_consol\":{\"type\":\"boolean\",\"description\":\"Keo dai thep gia cuong goi ra dau mut Consol\"},\"anchor_at_beam_height\":{\"type\":\"boolean\",\"description\":\"Neo thep trong pham vi chieu cao dam\"},\"force_bottom_hook\":{\"type\":\"boolean\",\"description\":\"Bat buoc be ke ngua len cho thep duoi tai goi bien\"},\"stirrup_offset_mm\":{\"type\":\"number\",\"description\":\"Khoang cach dai dau tien cach mep goi (mm), mac dinh 50\"},\"support_zone_divisor\":{\"type\":\"number\",\"description\":\"He so chieu dai vung dai day o goi L/n (mac dinh 4)\"},\"support_rounding_mm\":{\"type\":\"number\",\"description\":\"Lam tron vung dai goi (mm)\"},\"enable_hanger_stirrups\":{\"type\":\"boolean\",\"description\":\"Bat/tat dai treo tai vi tri Dam phu DP\"},\"hanger_count\":{\"type\":\"integer\",\"description\":\"So luong dai treo DP (mac dinh 5)\"},\"hanger_spacing_mm\":{\"type\":\"number\",\"description\":\"Buoc dai treo DP (mm, mac dinh 50)\"},\"hanger_offset_mm\":{\"type\":\"number\",\"description\":\"Khoang lui dai treo DP (mm, mac dinh 50)\"},\"enable_diagonal_bars\":{\"type\":\"boolean\",\"description\":\"Bat/tat thep vai bo nghiêng tai Dam phu DP\"},\"diagonal_angle_deg\":{\"type\":\"number\",\"description\":\"Goc nghiêng thep vai bo (do, mac dinh 45)\"},\"diagonal_bot_mult\":{\"type\":\"number\",\"description\":\"He so neo duoi thep vai bo (mac dinh 30)\"},\"diagonal_top_mult\":{\"type\":\"number\",\"description\":\"He so neo tren thep vai bo (mac dinh 35)\"},\"group_rebar\":{\"type\":\"boolean\",\"description\":\"Gop nhom cot thep khi tao 3D\"},\"group_rebar_prefix\":{\"type\":\"string\",\"description\":\"Tien to nhom thep\"},\"group_rebar_pattern\":{\"type\":\"string\",\"description\":\"Mau danh ten nhom thep\"},\"anchor_preset\":{\"type\":\"string\",\"description\":\"Preset ma tran neo: 'TCVN_Seismic' (Chuan khang chan TCVN) hoac 'Wall_Straight_40d' (Neo thang vao vach 40d)\"},\"anchor_matrix\":{\"type\":\"object\",\"description\":\"Ma tran neo 12 o (Gia tri moi o: 'Straight', 'Hook', hoac 'Extend')\",\"properties\":{\"top_col\":{\"type\":\"string\"},\"bot_col\":{\"type\":\"string\"},\"add_col\":{\"type\":\"string\"},\"top_wall\":{\"type\":\"string\"},\"bot_wall\":{\"type\":\"string\"},\"add_wall\":{\"type\":\"string\"},\"top_beam\":{\"type\":\"string\"},\"bot_beam\":{\"type\":\"string\"},\"add_beam\":{\"type\":\"string\"},\"top_found\":{\"type\":\"string\"},\"bot_found\":{\"type\":\"string\"},\"add_found\":{\"type\":\"string\"}}},\"apply_settings_to_all_groups\":{\"type\":\"boolean\",\"description\":\"Tinh lai neo theo cai dat moi cho toan bo cac dam trong danh sach, mac dinh true\"},\"create_3d_rebar\":{\"type\":\"boolean\",\"description\":\"Tao/cap nhat lai thep 3D Revit sau khi doi cai dat, mac dinh false\"},\"config_folder_path\":{\"type\":\"string\",\"description\":\"Duong dan thu muc chua HtBeamRebar.htrebar hoac cac file .beamcfg can nap vao V1\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG gui vao khung Chat AI, mac dinh true\"}}}", RequiresTransaction = false)]
	public static void swCCMeVeUIv(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (uiapplication_0?.ActiveUIDocument == null || document_0 == null)
			{
				mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
				return;
			}
			if (!hgICM9tMqws(jobject_0, uiapplication_0, document_0, bool_0: true, bool_1: false, out var tu6LBSsbohRDsb059DZY_, out var WYkPA0duLsK, out var model, out var _, out var string_))
			{
				mcpToolResult_0.Error = string_;
				return;
			}
			bool npjPAf4JOSq = false;
			int K6uPA2XnDHp = 0;
			int u9UPAIeMf5o = 0;
			string RF6PAyeM8fx = null;
			bThCMBBrMQZ(WYkPA0duLsK, uiapplication_0.ActiveUIDocument, () =>
			{
				JObject jObject2 = jobject_0;
				object obj3;
				if (jObject2 == null)
				{
					obj3 = null;
				}
				else
				{
					JToken? jToken2 = jObject2["config_folder_path"];
					obj3 = ((jToken2 == null) ? null : jToken2.Value<string>());
				}
				string text2 = (string)obj3;
				if (!string.IsNullOrWhiteSpace(text2) && Directory.Exists(text2))
				{
					McpUiAutomationHelper.eZpClSf3RCv(WYkPA0duLsK, "_configFolderPath", text2);
					McpUiAutomationHelper.P3SCl2S5AqM(WYkPA0duLsK, typeof(BeamDetailingViewModel), "LoadGeneralSettingsFromCurrentFolder", text2);
					BeamConfigRepository.InMemoryConfigs.Clear();
					bool flag2 = default;
					foreach (BeamGroupModel beamGroup in model.BeamGroups)
					{
						object obj4 = McpUiAutomationHelper.P3SCl2S5AqM(WYkPA0duLsK, typeof(BeamDetailingViewModel), "TryLoadFromConfigFolder", beamGroup, text2);
						int num;
						if (obj4 is bool)
						{
							flag2 = (bool)obj4;
							num = 1;
						}
						else
						{
							num = 0;
						}
						if (((uint)num & (flag2 ? 1u : 0u)) != 0)
						{
							K6uPA2XnDHp++;
							GWbCMXyt2yC(WYkPA0duLsK, beamGroup);
						}
					}
				}
				WYkPA0duLsK.fuSsAeaMYum();
				try
				{
					if (jobject_0?["cover_mm"] != null)
					{
						WYkPA0duLsK.ConcreteCover = jobject_0.Value<double>("cover_mm");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["layer_spacing_mm"] != null)
					{
						WYkPA0duLsK.LayerSpacing = jobject_0.Value<double>("layer_spacing_mm");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["top_anchor_mult"] != null)
					{
						WYkPA0duLsK.TopAnchorMultiplier = jobject_0.Value<double>("top_anchor_mult");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["bot_anchor_mult"] != null)
					{
						WYkPA0duLsK.BottomAnchorMultiplier = jobject_0.Value<double>("bot_anchor_mult");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["min_bend_length_mm"] != null)
					{
						WYkPA0duLsK.MinBendLength = jobject_0.Value<double>("min_bend_length_mm");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["bottom_bend_length_mm"] != null)
					{
						WYkPA0duLsK.BottomBendLength = jobject_0.Value<double>("bottom_bend_length_mm");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["top_add_edge_offset_mm"] != null)
					{
						WYkPA0duLsK.TopAddEdgeOffset = jobject_0.Value<double>("top_add_edge_offset_mm");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["support_divisor"] != null)
					{
						WYkPA0duLsK.SupportReinforcementDivisor = jobject_0.Value<double>("support_divisor");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["midspan_divisor"] != null)
					{
						WYkPA0duLsK.MidspanReinforcementDivisor = jobject_0.Value<double>("midspan_divisor");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["extend_top_add_at_consol"] != null)
					{
						WYkPA0duLsK.ExtendTopAddAtConsol = jobject_0.Value<bool>("extend_top_add_at_consol");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["anchor_at_beam_height"] != null)
					{
						WYkPA0duLsK.AnchorAtBeamHeight = jobject_0.Value<bool>("anchor_at_beam_height");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["force_bottom_hook"] != null)
					{
						WYkPA0duLsK.ForceBottomBendHook = jobject_0.Value<bool>("force_bottom_hook");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["stirrup_offset_mm"] != null)
					{
						WYkPA0duLsK.StirrupOffset = jobject_0.Value<double>("stirrup_offset_mm");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["support_zone_divisor"] != null)
					{
						WYkPA0duLsK.SupportZoneDivisor = jobject_0.Value<double>("support_zone_divisor");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["support_rounding_mm"] != null)
					{
						WYkPA0duLsK.SupportRounding = jobject_0.Value<double>("support_rounding_mm");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["enable_hanger_stirrups"] != null)
					{
						WYkPA0duLsK.EnableHangerStirrups = jobject_0.Value<bool>("enable_hanger_stirrups");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["hanger_count"] != null)
					{
						WYkPA0duLsK.HangerStirrupCount = jobject_0.Value<int>("hanger_count");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["hanger_spacing_mm"] != null)
					{
						WYkPA0duLsK.HangerStirrupSpacing = jobject_0.Value<double>("hanger_spacing_mm");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["hanger_offset_mm"] != null)
					{
						WYkPA0duLsK.HangerStirrupOffset = jobject_0.Value<double>("hanger_offset_mm");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["enable_diagonal_bars"] != null)
					{
						WYkPA0duLsK.EnableDiagonalBars = jobject_0.Value<bool>("enable_diagonal_bars");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["diagonal_angle_deg"] != null)
					{
						WYkPA0duLsK.DiagonalBarAngle = jobject_0.Value<double>("diagonal_angle_deg");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["diagonal_bot_mult"] != null)
					{
						WYkPA0duLsK.DiagonalBarBottomMultiplier = jobject_0.Value<double>("diagonal_bot_mult");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["diagonal_top_mult"] != null)
					{
						WYkPA0duLsK.DiagonalBarTopMultiplier = jobject_0.Value<double>("diagonal_top_mult");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["group_rebar"] != null)
					{
						WYkPA0duLsK.GroupRebar = jobject_0.Value<bool>("group_rebar");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["group_rebar_prefix"] != null)
					{
						WYkPA0duLsK.GroupRebarPrefix = jobject_0.Value<string>("group_rebar_prefix");
						npjPAf4JOSq = true;
					}
					if (jobject_0?["group_rebar_pattern"] != null)
					{
						WYkPA0duLsK.GroupRebarPattern = jobject_0.Value<string>("group_rebar_pattern");
						npjPAf4JOSq = true;
					}
					JObject jObject3 = jobject_0;
					object obj5;
					if (jObject3 == null)
					{
						obj5 = null;
					}
					else
					{
						JToken? jToken3 = jObject3["anchor_preset"];
						if (jToken3 != null)
						{
							obj5 = jToken3.Value<string>();
							if (obj5 != null)
							{
								goto IL_0536;
							}
						}
						else
						{
							obj5 = null;
						}
					}
					obj5 = "";
					goto IL_0536;
					IL_0536:
					string text3 = ((string)obj5).Trim().ToLowerInvariant();
					if (text3.Contains("tcvn") || text3.Contains("seismic"))
					{
						WYkPA0duLsK.TopColExtend = true;
						WYkPA0duLsK.TopColHook = true;
						WYkPA0duLsK.TopColStraight = false;
						WYkPA0duLsK.TopWallExtend = false;
						WYkPA0duLsK.TopWallHook = false;
						WYkPA0duLsK.TopWallStraight = true;
						WYkPA0duLsK.TopBeamExtend = true;
						WYkPA0duLsK.TopBeamHook = true;
						WYkPA0duLsK.TopBeamStraight = false;
						WYkPA0duLsK.TopFoundExtend = false;
						WYkPA0duLsK.TopFoundHook = false;
						WYkPA0duLsK.TopFoundStraight = true;
						WYkPA0duLsK.BotColExtend = true;
						WYkPA0duLsK.BotColHook = true;
						WYkPA0duLsK.BotColStraight = false;
						WYkPA0duLsK.BotWallExtend = false;
						WYkPA0duLsK.BotWallHook = false;
						WYkPA0duLsK.BotWallStraight = true;
						WYkPA0duLsK.BotBeamExtend = false;
						WYkPA0duLsK.BotBeamHook = false;
						WYkPA0duLsK.BotBeamStraight = true;
						WYkPA0duLsK.BotFoundExtend = false;
						WYkPA0duLsK.BotFoundHook = false;
						WYkPA0duLsK.BotFoundStraight = true;
						WYkPA0duLsK.AddColExtend = true;
						WYkPA0duLsK.AddColHook = true;
						WYkPA0duLsK.AddColStraight = false;
						WYkPA0duLsK.AddWallExtend = false;
						WYkPA0duLsK.AddWallHook = false;
						WYkPA0duLsK.AddWallStraight = true;
						WYkPA0duLsK.AddBeamExtend = true;
						WYkPA0duLsK.AddBeamHook = true;
						WYkPA0duLsK.AddBeamStraight = false;
						WYkPA0duLsK.AddFoundExtend = false;
						WYkPA0duLsK.AddFoundHook = false;
						WYkPA0duLsK.AddFoundStraight = true;
						npjPAf4JOSq = true;
					}
					else if (text3.Contains("wall") || text3.Contains("40d"))
					{
						WYkPA0duLsK.TopColExtend = true;
						WYkPA0duLsK.TopColHook = true;
						WYkPA0duLsK.TopColStraight = false;
						WYkPA0duLsK.TopWallExtend = false;
						WYkPA0duLsK.TopWallHook = false;
						WYkPA0duLsK.TopWallStraight = true;
						WYkPA0duLsK.TopBeamExtend = true;
						WYkPA0duLsK.TopBeamHook = true;
						WYkPA0duLsK.TopBeamStraight = false;
						WYkPA0duLsK.TopFoundExtend = false;
						WYkPA0duLsK.TopFoundHook = false;
						WYkPA0duLsK.TopFoundStraight = true;
						WYkPA0duLsK.BotColExtend = true;
						WYkPA0duLsK.BotColHook = true;
						WYkPA0duLsK.BotColStraight = false;
						WYkPA0duLsK.BotWallExtend = false;
						WYkPA0duLsK.BotWallHook = false;
						WYkPA0duLsK.BotWallStraight = true;
						WYkPA0duLsK.BotBeamExtend = true;
						WYkPA0duLsK.BotBeamHook = false;
						WYkPA0duLsK.BotBeamStraight = false;
						WYkPA0duLsK.BotFoundExtend = false;
						WYkPA0duLsK.BotFoundHook = false;
						WYkPA0duLsK.BotFoundStraight = true;
						WYkPA0duLsK.AddColExtend = true;
						WYkPA0duLsK.AddColHook = true;
						WYkPA0duLsK.AddColStraight = false;
						WYkPA0duLsK.AddWallExtend = false;
						WYkPA0duLsK.AddWallHook = false;
						WYkPA0duLsK.AddWallStraight = true;
						WYkPA0duLsK.AddBeamExtend = true;
						WYkPA0duLsK.AddBeamHook = true;
						WYkPA0duLsK.AddBeamStraight = false;
						WYkPA0duLsK.AddFoundExtend = false;
						WYkPA0duLsK.AddFoundHook = false;
						WYkPA0duLsK.AddFoundStraight = true;
						npjPAf4JOSq = true;
					}
					if (jobject_0?["anchor_matrix"] is JObject jtoken_)
					{
						iH9CM1Zbnv0(WYkPA0duLsK, jtoken_);
						npjPAf4JOSq = true;
					}
				}
				finally
				{
					WYkPA0duLsK.loFsAlBmXxj();
				}
				if (npjPAf4JOSq)
				{
					JObject jObject4 = jobject_0;
					bool? flag3;
					if (jObject4 == null)
					{
						flag3 = null;
					}
					else
					{
						JToken? jToken4 = jObject4["apply_settings_to_all_groups"];
						flag3 = ((jToken4 != null) ? new bool?(jToken4.Value<bool>()) : ((bool?)null));
					}
					List<BeamGroupModel> list = ((flag3 ?? true) ? model.BeamGroups.ToList() : ((WYkPA0duLsK.SelectedGroup == null) ? new List<BeamGroupModel>() : new List<BeamGroupModel> { WYkPA0duLsK.SelectedGroup }));
					foreach (BeamGroupModel item in list)
					{
						if (jobject_0?["cover_mm"] != null)
						{
							item.Cover = WYkPA0duLsK.ConcreteCover;
						}
						McpUiAutomationHelper.P3SCl2S5AqM(WYkPA0duLsK, typeof(BeamDetailingViewModel), "RecalculateAnchorsForGroup", item);
						GWbCMXyt2yC(WYkPA0duLsK, item);
					}
					JObject jObject5 = jobject_0;
					if (jObject5 != null)
					{
						JToken? jToken5 = jObject5["create_3d_rebar"];
						if (((jToken5 != null) ? new bool?(jToken5.Value<bool>()) : ((bool?)null)) == true && list.Count > 0)
						{
							WYkPA0duLsK.CreateReinforcement(list, silent: true);
							u9UPAIeMf5o = HASCMf9MLqk(document_0, list);
						}
					}
				}
				JObject jObject6 = jobject_0;
				object obj6;
				if (jObject6 != null)
				{
					JToken? jToken6 = jObject6["level_name"];
					obj6 = ((jToken6 != null) ? jToken6.Value<string>() : null);
				}
				else
				{
					obj6 = null;
				}
				string text4 = (string)obj6;
				if (!string.IsNullOrWhiteSpace(text4))
				{
					tvJCMwlq2yd(WYkPA0duLsK, text4);
				}
				JObject jObject7 = jobject_0;
				object obj7;
				if (jObject7 != null)
				{
					JToken? jToken7 = jObject7["select_mark"];
					obj7 = ((jToken7 != null) ? jToken7.Value<string>() : null);
				}
				else
				{
					obj7 = null;
				}
				string text5 = (string)obj7;
				if (!string.IsNullOrWhiteSpace(text5))
				{
					BeamGroupModel beamGroupModel = I5YCMgobEE2(model, text5, text4).FirstOrDefault();
					if (beamGroupModel != null)
					{
						ntkCMhdeDN7(WYkPA0duLsK, beamGroupModel);
					}
				}
				if (jobject_0?["section_span_index"] != null)
				{
					int value = Math.Max(1, jobject_0.Value<int>("section_span_index"));
					string text6 = $"Span {value}";
					if (WYkPA0duLsK.SectionViews.Contains(text6))
					{
						WYkPA0duLsK.SelectedSectionView = text6;
					}
				}
				JObject jObject8 = jobject_0;
				object obj8;
				if (jObject8 != null)
				{
					JToken? jToken8 = jObject8["tab"];
					if (jToken8 == null)
					{
						obj8 = null;
					}
					else
					{
						obj8 = jToken8.Value<string>();
						if (obj8 != null)
						{
							goto IL_0db1;
						}
					}
				}
				else
				{
					obj8 = null;
				}
				obj8 = "";
				goto IL_0db1;
				IL_0db1:
				switch (((string)obj8).Trim().ToLowerInvariant())
				{
				case "shop_drawing":
				case "shop":
				case "tab3":
				case "3":
					WYkPA0duLsK.SelectedCanvasTabIndex = 2;
					McpUiAutomationHelper.P3SCl2S5AqM(WYkPA0duLsK, typeof(BeamDetailingViewModel), "UpdateShopDrawingCanvas", true);
					WYkPA0duLsK.FitShopViewRequested?.Invoke();
					RF6PAyeM8fx = "ShopViewBorder";
					break;
				case "schedule":
				case "excel":
				case "tab4":
				case "4":
					WYkPA0duLsK.SelectedCanvasTabIndex = 3;
					McpUiAutomationHelper.P3SCl2S5AqM(WYkPA0duLsK, typeof(BeamDetailingViewModel), "RefreshBeamScheduleManagerRows", false);
					RF6PAyeM8fx = null;
					break;
				case "floor_plan":
				case "tab1":
				case "1":
					WYkPA0duLsK.SelectedCanvasTabIndex = 0;
					RF6PAyeM8fx = "FloorPlanViewBorder";
					break;
				case "elevation_3d":
				case "tab2":
				case "2":
					WYkPA0duLsK.SelectedCanvasTabIndex = 1;
					RF6PAyeM8fx = null;
					break;
				case "section":
				case "mcn":
					WYkPA0duLsK.SelectedCanvasTabIndex = 1;
					RF6PAyeM8fx = "SectionCanvas";
					break;
				}
				jq5CM0WvMae(WYkPA0duLsK);
			});
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(76, 2, stringBuilder2);
			handler.AppendLiteral("Đã đồng bộ cấu hình & giao diện Tool Vẽ Thép Dầm V1 (Dầm đang chọn: ");
			BeamGroupModel selectedGroup = WYkPA0duLsK.SelectedGroup;
			object obj;
			if (selectedGroup == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedGroup.Name;
				if (obj != null)
				{
					goto IL_00e5;
				}
			}
			obj = "-";
			goto IL_00e5;
			IL_00e5:
			handler.AppendFormatted((string?)obj);
			handler.AppendLiteral(", Tab ");
			handler.AppendFormatted(WYkPA0duLsK.SelectedCanvasTabIndex + 1);
			handler.AppendLiteral(").");
			stringBuilder3.AppendLine(ref handler);
			if (K6uPA2XnDHp > 0)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(39, 2, stringBuilder2);
				handler.AppendLiteral("• Đã nạp cấu hình ngoài cho ");
				handler.AppendFormatted(K6uPA2XnDHp);
				handler.AppendLiteral("/");
				handler.AppendFormatted(model.BeamGroups.Count);
				handler.AppendLiteral(" nhóm dầm.");
				stringBuilder4.AppendLine(ref handler);
			}
			if (npjPAf4JOSq)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(142, 8, stringBuilder2);
				handler.AppendLiteral("• Cài đặt chung hiện hành: Cover=");
				handler.AppendFormatted(WYkPA0duLsK.ConcreteCover);
				handler.AppendLiteral("mm, Khoảng cách lớp=");
				handler.AppendFormatted(WYkPA0duLsK.LayerSpacing);
				handler.AppendLiteral("mm, Neo trên=");
				handler.AppendFormatted(WYkPA0duLsK.TopAnchorMultiplier);
				handler.AppendLiteral("d, Neo dưới=");
				handler.AppendFormatted(WYkPA0duLsK.BottomAnchorMultiplier);
				handler.AppendLiteral("d, Gia cường gối=Ln/");
				handler.AppendFormatted(WYkPA0duLsK.SupportReinforcementDivisor);
				handler.AppendLiteral(", Gia cường nhịp=Ln/");
				handler.AppendFormatted(WYkPA0duLsK.MidspanReinforcementDivisor);
				handler.AppendLiteral(", Đai treo DP=");
				handler.AppendFormatted(WYkPA0duLsK.EnableHangerStirrups ? $"{WYkPA0duLsK.HangerStirrupCount} đai a{WYkPA0duLsK.HangerStirrupSpacing}" : "Tắt");
				handler.AppendLiteral(", Vai bò=");
				handler.AppendFormatted(WYkPA0duLsK.EnableDiagonalBars ? "Bật" : "Tắt");
				handler.AppendLiteral(".");
				stringBuilder5.AppendLine(ref handler);
				if (u9UPAIeMf5o > 0)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder2);
					handler.AppendLiteral("• Đã cập nhật ");
					handler.AppendFormatted(u9UPAIeMf5o);
					handler.AppendLiteral(" thanh/nhóm thép 3D trong Revit.");
					stringBuilder6.AppendLine(ref handler);
				}
			}
			JObject jObject = jobject_0;
			bool? flag;
			if (jObject == null)
			{
				flag = null;
			}
			else
			{
				JToken? jToken = jObject["capture_preview"];
				flag = ((jToken != null) ? new bool?(jToken.Value<bool>()) : ((bool?)null));
			}
			if ((flag ?? true) && tu6LBSsbohRDsb059DZY_ != null)
			{
				McpUiAutomationHelper.J7iClrhDxfR();
				string text = McpUiAutomationHelper.LVRCl8WY4qv(tu6LBSsbohRDsb059DZY_, RF6PAyeM8fx, "BeamV1_Preview");
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder7 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
					handler.AppendLiteral("[OUTPUT_IMAGE]: ");
					handler.AppendFormatted(text);
					stringBuilder7.AppendLine(ref handler);
					mcpToolResult_0.Data["preview_image_path"] = text;
					mcpToolResult_0.Data["preview_image"] = text;
				}
			}
			mcpToolResult_0.Success = true;
			JObject data = mcpToolResult_0.Data;
			BeamGroupModel selectedGroup2 = WYkPA0duLsK.SelectedGroup;
			object obj2;
			if (selectedGroup2 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = selectedGroup2.Name;
				if (obj2 != null)
				{
					goto IL_04b2;
				}
			}
			obj2 = "";
			goto IL_04b2;
			IL_04b2:
			data["selected_group"] = (string?)obj2;
			mcpToolResult_0.Data["active_tab"] = WYkPA0duLsK.SelectedCanvasTabIndex + 1;
			mcpToolResult_0.Data["loaded_config_groups"] = K6uPA2XnDHp;
			mcpToolResult_0.Data["created_3d_rebar_count"] = u9UPAIeMf5o;
			mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_beam_v1_config_and_preview: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_beam_v1_generate_and_export", "Module 6 (Tool Ve Thep Dam V1 - Tab 3 & Tab 4): Thuc thi dau ra san xuat cua Tool Dam V1 khong qua hop thoai chan: 'create_3d_rebar' (Tao thep 3D Revit that), 'export_drafting_sheet' (Xuat ban ve Shop Drawing 2D + Bang thong ke sang Drafting View & dan Sheet Revit), 'create_revit_mcd_mcn' (Tao View Section MCD + MCN kem Auto Dim/Tag), 'export_autocad_dwg' (Xuat ban ve AutoCAD chuan Iso_HT.dwg), hoac 'export_excel_schedule' (Xuat file Excel .xlsx bang thong ke thep dam dinh kem vao Chat).", "{\"type\":\"object\",\"properties\":{\"mode\":{\"type\":\"string\",\"description\":\"Che do xuat: 'create_3d_rebar', 'export_drafting_sheet', 'create_revit_mcd_mcn', 'export_autocad_dwg', 'export_excel_schedule'\"},\"apply_scope\":{\"type\":\"string\",\"description\":\"Pham vi dam: 'selected_or_current' (mac dinh), 'checked_shop' (cac dam duoc tich chon xuat ban ve), 'level', 'all'\"},\"beam_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"beam_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"level_name\":{\"type\":\"string\"},\"sheet_scale\":{\"type\":\"string\",\"description\":\"Ty le khung ban ve khi xuat Sheet/CAD, vi du 'TL 1:25' hoac '1 Dầm/Khung'\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh ket qua gui vao Chat, mac dinh false\"}},\"required\":[\"mode\"]}", RequiresTransaction = false)]
	public static void jkVCMlFNhcM(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (uiapplication_0?.ActiveUIDocument == null || document_0 == null)
			{
				mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
				return;
			}
			object obj;
			if (jobject_0 != null)
			{
				JToken? jToken = jobject_0["mode"];
				if (jToken == null)
				{
					obj = null;
				}
				else
				{
					obj = jToken.Value<string>();
					if (obj != null)
					{
						goto IL_02a4;
					}
				}
			}
			else
			{
				obj = null;
			}
			obj = "create_3d_rebar";
			goto IL_02a4;
			IL_0203:
			object obj2;
			string string_ = ((string)obj2).Trim();
			string DB0PA7ERas0;
			if (hgICM9tMqws(jobject_0, uiapplication_0, document_0, bool_0: true, bool_1: false, out var tu6LBSsbohRDsb059DZY_, out var HJMPA1DEbRd, out var mjJ5FRnvP6vIa9YZPf8k_, out var RtKPAOt1bw9, out var Bw1PAggeHWt))
			{
				RtKPAOt1bw9 = AqfCM3AdBMU(jobject_0, HJMPA1DEbRd, mjJ5FRnvP6vIa9YZPf8k_, RtKPAOt1bw9, string_);
				if (RtKPAOt1bw9.Count != 0)
				{
					object obj3;
					if (jobject_0 != null)
					{
						JToken? jToken2 = jobject_0["sheet_scale"];
						obj3 = ((jToken2 == null) ? null : jToken2.Value<string>());
					}
					else
					{
						obj3 = null;
					}
					string KX2PAudUUq1 = (string)obj3;
					StringBuilder BBfPAqROqqk = new StringBuilder();
					bThCMBBrMQZ(HJMPA1DEbRd, uiapplication_0.ActiveUIDocument, () =>
					{
						if (!string.IsNullOrWhiteSpace(KX2PAudUUq1))
						{
							McpUiAutomationHelper.eZpClSf3RCv(HJMPA1DEbRd, "SelectedCadSheetScale", KX2PAudUUq1);
						}
						if (DB0PA7ERas0 == "create_3d_rebar")
						{
							HJMPA1DEbRd.CreateReinforcement(RtKPAOt1bw9, silent: true);
							int num = HASCMf9MLqk(document_0, RtKPAOt1bw9);
							mcpToolResult_0.Data["created_3d_rebar_count"] = num;
							mcpToolResult_0.Data["group_count"] = RtKPAOt1bw9.Count;
							StringBuilder stringBuilder2 = BBfPAqROqqk;
							StringBuilder stringBuilder3 = stringBuilder2;
							StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(85, 2, stringBuilder2);
							handler2.AppendLiteral("Đã tạo thành công cốt thép 3D Revit cho ");
							handler2.AppendFormatted(RtKPAOt1bw9.Count);
							handler2.AppendLiteral(" nhóm dầm (Tổng ");
							handler2.AppendFormatted(num);
							handler2.AppendLiteral(" phần tử Rebar trên mô hình).");
							stringBuilder3.AppendLine(ref handler2);
						}
						else if (!(DB0PA7ERas0 == "export_drafting_sheet"))
						{
							if (!(DB0PA7ERas0 == "create_revit_mcd_mcn"))
							{
								if (DB0PA7ERas0 == "export_autocad_dwg")
								{
									string text2 = qlACMb5e4h7(document_0, HJMPA1DEbRd, RtKPAOt1bw9, out var bool_);
									mcpToolResult_0.Data["sent_to_autocad"] = bool_;
									mcpToolResult_0.Data["output_path"] = text2 ?? "";
									BBfPAqROqqk.AppendLine((!bool_) ? $"Đã kết xuất kịch bản bản vẽ triển khai {RtKPAOt1bw9.Count} nhóm dầm chuẩn Iso_HT.dwg (AutoCAD hiện chưa mở COM): {text2}" : $"Đã xuất trực tiếp bản vẽ triển khai {RtKPAOt1bw9.Count} nhóm dầm sang AutoCAD theo chuẩn Template Iso_HT.dwg!");
									if (!string.IsNullOrEmpty(text2) && File.Exists(text2) && !bool_)
									{
										StringBuilder stringBuilder2 = BBfPAqROqqk;
										StringBuilder stringBuilder4 = stringBuilder2;
										StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
										handler2.AppendLiteral("[OUTPUT_FILE]: ");
										handler2.AppendFormatted(text2);
										stringBuilder4.AppendLine(ref handler2);
									}
								}
								else if (DB0PA7ERas0 == "export_excel_schedule")
								{
									string text3 = ljgCMvwGgEG(HJMPA1DEbRd, RtKPAOt1bw9, out var int_, out var double_);
									if (!string.IsNullOrEmpty(text3))
									{
										HJMPA1DEbRd.SelectedCanvasTabIndex = 3;
										mcpToolResult_0.Data["excel_path"] = text3;
										mcpToolResult_0.Data["row_count"] = int_;
										mcpToolResult_0.Data["total_weight_kg"] = Math.Round(double_, 2);
										StringBuilder stringBuilder2 = BBfPAqROqqk;
										StringBuilder stringBuilder5 = stringBuilder2;
										StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(100, 3, stringBuilder2);
										handler2.AppendLiteral("Đã xuất Bảng Thống Kê Cốt Thép Dầm (");
										handler2.AppendFormatted(RtKPAOt1bw9.Count);
										handler2.AppendLiteral(" nhóm dầm, ");
										handler2.AppendFormatted(int_);
										handler2.AppendLiteral(" dòng thanh thép, tổng khối lượng ");
										handler2.AppendFormatted(double_, "F2");
										handler2.AppendLiteral(" kg) ra file Excel:");
										stringBuilder5.AppendLine(ref handler2);
										stringBuilder2 = BBfPAqROqqk;
										StringBuilder stringBuilder6 = stringBuilder2;
										handler2 = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
										handler2.AppendLiteral("[OUTPUT_FILE]: ");
										handler2.AppendFormatted(text3);
										stringBuilder6.AppendLine(ref handler2);
									}
									else
									{
										Bw1PAggeHWt = "Chua co du lieu cot thep dam de xuat bang thong ke Excel.";
									}
								}
								else
								{
									Bw1PAggeHWt = "Che do mode='" + DB0PA7ERas0 + "' khong hop le.";
								}
							}
							else
							{
								int num2 = BhRCMD4CBq9(document_0, HJMPA1DEbRd, RtKPAOt1bw9, out var string_2);
								if (string.IsNullOrEmpty(string_2))
								{
									mcpToolResult_0.Data["processed_groups"] = num2;
									StringBuilder stringBuilder2 = BBfPAqROqqk;
									StringBuilder stringBuilder7 = stringBuilder2;
									StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(74, 1, stringBuilder2);
									handler2.AppendLiteral("Đã triển khai mặt cắt MCD + MCN kèm Auto Dim/Tag trên Revit cho ");
									handler2.AppendFormatted(num2);
									handler2.AppendLiteral(" nhóm dầm.");
									stringBuilder7.AppendLine(ref handler2);
								}
								else
								{
									Bw1PAggeHWt = string_2;
								}
							}
						}
						else
						{
							List<string> list = tnlCMJm349W(uiapplication_0.ActiveUIDocument, document_0, HJMPA1DEbRd, RtKPAOt1bw9, out var int_2, out var string_3);
							if (string.IsNullOrEmpty(string_3))
							{
								mcpToolResult_0.Data["sheet_count"] = list.Count;
								mcpToolResult_0.Data["element_count"] = int_2;
								mcpToolResult_0.Data["sheets"] = new JArray(list);
								StringBuilder stringBuilder2 = BBfPAqROqqk;
								StringBuilder stringBuilder8 = stringBuilder2;
								StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(75, 2, stringBuilder2);
								handler2.AppendLiteral("Đã xuất thành công ");
								handler2.AppendFormatted(list.Count);
								handler2.AppendLiteral(" tờ Drafting View & dàn vào Sheet Revit (");
								handler2.AppendFormatted(int_2);
								handler2.AppendLiteral(" đối tượng 2D):");
								stringBuilder8.AppendLine(ref handler2);
								{
									foreach (string item in list)
									{
										BBfPAqROqqk.AppendLine("• " + item);
									}
									return;
								}
							}
							Bw1PAggeHWt = string_3;
						}
					});
					if (string.IsNullOrEmpty(Bw1PAggeHWt))
					{
						bool? flag;
						if (jobject_0 == null)
						{
							flag = null;
						}
						else
						{
							JToken? jToken3 = jobject_0["capture_preview"];
							flag = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
						}
						bool? flag2 = flag;
						if (flag2 == true && tu6LBSsbohRDsb059DZY_ != null)
						{
							string text = AxCCM2ZqFvY(tu6LBSsbohRDsb059DZY_, HJMPA1DEbRd, "BeamV1_Export");
							if (!string.IsNullOrEmpty(text))
							{
								StringBuilder stringBuilder = BBfPAqROqqk;
								StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder);
								handler.AppendLiteral("[OUTPUT_IMAGE]: ");
								handler.AppendFormatted(text);
								stringBuilder.AppendLine(ref handler);
								mcpToolResult_0.Data["preview_image_path"] = text;
								mcpToolResult_0.Data["preview_image"] = text;
							}
						}
						mcpToolResult_0.Success = true;
						mcpToolResult_0.Data["message"] = BBfPAqROqqk.ToString().Trim();
					}
					else
					{
						mcpToolResult_0.Error = Bw1PAggeHWt;
					}
				}
				else
				{
					mcpToolResult_0.Error = "Khong co nhom dam nao trong danh sach xuat.";
				}
			}
			else
			{
				mcpToolResult_0.Error = Bw1PAggeHWt;
			}
			return;
			IL_02a4:
			DB0PA7ERas0 = ((string)obj).Trim().ToLowerInvariant();
			if (jobject_0 != null)
			{
				JToken? jToken4 = jobject_0["apply_scope"];
				if (jToken4 == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = jToken4.Value<string>();
					if (obj2 != null)
					{
						goto IL_0203;
					}
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "selected_or_current";
			goto IL_0203;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_beam_v1_generate_and_export: " + ex.Message;
		}
	}

	public static void nK4CMMFuG9G(JToken jtoken_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		JObject jObject = ((jtoken_0 == null) ? new JObject() : ((JObject)jtoken_0.DeepClone()));
		if (jObject["cover"] != null && jObject["cover_mm"] == null)
		{
			jObject["cover_mm"] = jObject["cover"];
		}
		if (jObject["stirrup_spec"] != null && jObject["stirrups"] == null)
		{
			jObject["stirrups"] = jObject["stirrup_spec"];
		}
		if (jObject["create_3d_rebar"] == null)
		{
			jObject["create_3d_rebar"] = true;
		}
		if (jObject["capture_preview"] == null)
		{
			jObject["capture_preview"] = true;
		}
		ulVCMCkAJ3Y(jObject, uiapplication_0, document_0, mcpToolResult_0);
	}

	internal static bool hgICM9tMqws(JObject jobject_0, UIApplication uiapplication_0, Document document_0, bool bool_0, bool bool_1, out BeamDetailingWindow beamDetailingWindow_0, out BeamDetailingViewModel beamDetailingViewModel_0, out BeamDetailingModel beamDetailingModel_0, out List<BeamGroupModel> list_0, out string string_0)
	{
		beamDetailingWindow_0 = null;
		beamDetailingViewModel_0 = null;
		beamDetailingModel_0 = null;
		list_0 = new List<BeamGroupModel>();
		string_0 = null;
		UIDocument tadPoQmJHFd = uiapplication_0.ActiveUIDocument;
		BeamDetailingWindow Dx6Poh0Ilax = McpUiAutomationHelper.caEClXO7P4U<BeamDetailingWindow>();
		if (Dx6Poh0Ilax != null && !bool_1)
		{
			BeamDetailingViewModel AAKPoIaTIB8 = McpUiAutomationHelper.TaGClwl7JjL(() => Dx6Poh0Ilax.DataContext as BeamDetailingViewModel);
			BeamDetailingModel beamDetailingModel = ((AAKPoIaTIB8 == null) ? null : McpUiAutomationHelper.kGCClfegoaH<BeamDetailingModel>(AAKPoIaTIB8, "_model"));
			if (AAKPoIaTIB8 != null && beamDetailingModel != null && beamDetailingModel.BeamGroups != null && beamDetailingModel.BeamGroups.Count > 0)
			{
				BeamDetailingViewModel beamDetailingViewModel_1 = AAKPoIaTIB8;
				object string_1;
				if (jobject_0 != null)
				{
					JToken? jToken = jobject_0["scope"];
					string_1 = ((jToken != null) ? jToken.Value<string>() : null);
				}
				else
				{
					string_1 = null;
				}
				List<BeamGroupModel> mFYPoyAMpeB = CsxCMTTZhkc(jobject_0, beamDetailingViewModel_1, beamDetailingModel, (string)string_1);
				if (mFYPoyAMpeB.Count > 0)
				{
					beamDetailingWindow_0 = Dx6Poh0Ilax;
					beamDetailingViewModel_0 = AAKPoIaTIB8;
					beamDetailingModel_0 = beamDetailingModel;
					list_0 = mFYPoyAMpeB;
					object obj;
					if (jobject_0 == null)
					{
						obj = null;
					}
					else
					{
						JToken? jToken2 = jobject_0["level_name"];
						obj = ((jToken2 != null) ? jToken2.Value<string>() : null);
					}
					string text = (string)obj;
					string J1xPoS4JC9Q = ((!string.IsNullOrWhiteSpace(text)) ? text : mFYPoyAMpeB[0]?.LevelName);
					if (!string.IsNullOrWhiteSpace(J1xPoS4JC9Q))
					{
						bThCMBBrMQZ(AAKPoIaTIB8, tadPoQmJHFd, () =>
						{
							tvJCMwlq2yd(AAKPoIaTIB8, J1xPoS4JC9Q);
							ntkCMhdeDN7(AAKPoIaTIB8, mFYPoyAMpeB[0]);
						});
					}
					return true;
				}
			}
		}
		List<FamilyInstance> list = U8DCMjK3GPi(jobject_0, tadPoQmJHFd, document_0);
		if (list.Count != 0)
		{
			BeamDetailingModel fsDPorpklLs = fDlCMxPtBtX(document_0, list, out var string_2);
			if (fsDPorpklLs != null && fsDPorpklLs.BeamGroups.Count != 0)
			{
				BeamDetailingWindow FSdPo0qQrjy = Dx6Poh0Ilax;
				BeamDetailingViewModel zS2PowRiJOJ = null;
				McpUiAutomationHelper.rORCl6dDccV(() =>
				{
					zS2PowRiJOJ = new BeamDetailingViewModel(tadPoQmJHFd, document_0, fsDPorpklLs);
					zS2PowRiJOJ.XqFsY5UqwnU();
					if (bool_0 || FSdPo0qQrjy != null)
					{
						if (FSdPo0qQrjy == null)
						{
							FSdPo0qQrjy = new BeamDetailingWindow
							{
								DataContext = zS2PowRiJOJ
							};
							WindowOwnerHelper.SetRevitOwner(FSdPo0qQrjy, uiapplication_0);
							FSdPo0qQrjy.Show();
						}
						else
						{
							FSdPo0qQrjy.DataContext = zS2PowRiJOJ;
							if (!FSdPo0qQrjy.IsVisible)
							{
								FSdPo0qQrjy.Show();
							}
						}
						McpUiAutomationHelper.J7iClrhDxfR();
					}
				});
				beamDetailingWindow_0 = FSdPo0qQrjy;
				beamDetailingViewModel_0 = zS2PowRiJOJ;
				beamDetailingModel_0 = fsDPorpklLs;
				BeamDetailingViewModel beamDetailingViewModel_2 = beamDetailingViewModel_0;
				BeamDetailingModel beamDetailingModel_1 = beamDetailingModel_0;
				object string_3;
				if (jobject_0 != null)
				{
					JToken? jToken3 = jobject_0["scope"];
					string_3 = ((jToken3 == null) ? null : jToken3.Value<string>());
				}
				else
				{
					string_3 = null;
				}
				list_0 = CsxCMTTZhkc(jobject_0, beamDetailingViewModel_2, beamDetailingModel_1, (string)string_3);
				if (list_0.Count != 0 || beamDetailingModel_0.BeamGroups.Count <= 0)
				{
					if (list_0.Count > 0)
					{
						BeamDetailingViewModel d5IPo5rEpkL = zS2PowRiJOJ;
						BeamGroupModel hCVPo8t1GgX = list_0[0];
						bThCMBBrMQZ(d5IPo5rEpkL, tadPoQmJHFd, () =>
						{
							if (!string.IsNullOrWhiteSpace(hCVPo8t1GgX.LevelName))
							{
								tvJCMwlq2yd(d5IPo5rEpkL, hCVPo8t1GgX.LevelName);
							}
							ntkCMhdeDN7(d5IPo5rEpkL, hCVPo8t1GgX);
						});
					}
				}
				else
				{
					list_0.Add(beamDetailingViewModel_0.SelectedGroup ?? beamDetailingModel_0.BeamGroups[0]);
				}
				return true;
			}
			string_0 = ((!string.IsNullOrEmpty(string_2)) ? string_2 : "Khong the phan tich hinh hoc nhip/goi cua dam.");
			return false;
		}
		string_0 = "Khong tim thay dam ket cau (Structural Framing) nao trong lua chon hoac mo hinh Revit.";
		return false;
	}

	internal static BeamDetailingModel fDlCMxPtBtX(Document document_0, List<FamilyInstance> list_0, out string string_0)
	{
		return cM1CMmMt9y2(document_0, list_0, null, bool_0: false, out string_0);
	}

	internal static BeamDetailingModel cM1CMmMt9y2(Document document_0, List<FamilyInstance> list_0, SupportScanOptions supportScanOptions_0, bool bool_0, out string string_0)
	{
		string_0 = null;
		try
		{
			BeamDetailingCommand BVKPoOL39p7 = new BeamDetailingCommand();
			Type vULPoqcXUkQ = typeof(BeamDetailingCommand);
			SupportScanOptions supportScanOptions_1 = supportScanOptions_0 ?? SupportScanOptionsWindow.ScnsG0y4uj3();
			List<FamilyInstance> list = BeamChainGroupingHelper.caBsUc2UoZu(document_0, from b in list_0
				where b != null
				select b.Id);
			if (list == null || list.Count == 0)
			{
				list = list_0;
			}
			List<List<FamilyInstance>> obj = (McpUiAutomationHelper.P3SCl2S5AqM(BVKPoOL39p7, vULPoqcXUkQ, "GroupConnectedBeams", document_0, list) as List<List<FamilyInstance>>) ?? new List<List<FamilyInstance>>();
			Func<Element, double> func_ = (Element el) => (double)McpUiAutomationHelper.P3SCl2S5AqM(BVKPoOL39p7, vULPoqcXUkQ, "GetBeamWidth", el);
			Func<Element, double> func_2 = (Element el) => (double)McpUiAutomationHelper.P3SCl2S5AqM(BVKPoOL39p7, vULPoqcXUkQ, "GetBeamHeight", el);
			Func<Element, string> func = (Element el) => (string)McpUiAutomationHelper.P3SCl2S5AqM(BVKPoOL39p7, vULPoqcXUkQ, "GetLevelName", el);
			List<List<BeamChainGroupingHelper.TXPEIX3UQL4cYVHfYAUw>> list2 = BeamChainGroupingHelper.x98sUJhKUlw(document_0, list, func_, func_2);
			BeamDetailingModel beamDetailingModel = new BeamDetailingModel();
			int num = 0;
			foreach (List<FamilyInstance> item in obj)
			{
				if (item == null || item.Count == 0 || !(item[0].Location is LocationCurve { Curve: Line curve }))
				{
					continue;
				}
				XYZ Ya4PoKStfgu = curve.Direction;
				XYZ tgePoacYj0s = curve.GetEndPoint(0);
				List<FamilyInstance> list3 = item.OrderBy((FamilyInstance b) => ((b.Location as LocationCurve).Curve.GetEndPoint(0) - tgePoacYj0s).DotProduct(Ya4PoKStfgu)).ToList();
				BVKPoOL39p7.IGSUZ9Kih4d(document_0, list3, bool_0, out var list_1, out var _, supportScanOptions_1);
				BeamDetailingModel beamDetailingModel2 = BVKPoOL39p7.tBoUZRJQmcf(document_0, list3, list_1);
				if (beamDetailingModel2 != null && beamDetailingModel2.Spans != null && beamDetailingModel2.Spans.Count != 0)
				{
					FamilyInstance familyInstance = list3[0];
					string levelName = func(familyInstance);
					string name = (string)McpUiAutomationHelper.P3SCl2S5AqM(BVKPoOL39p7, vULPoqcXUkQ, "CreateGroupName", list3);
					string direction = (string)McpUiAutomationHelper.P3SCl2S5AqM(BVKPoOL39p7, vULPoqcXUkQ, "DetermineGroupDirection", list3);
					BeamGroupModel beamGroupModel = new BeamGroupModel
					{
						Index = num,
						Name = name,
						Direction = direction,
						BeamWidth = beamDetailingModel2.BeamWidth,
						BeamHeight = beamDetailingModel2.BeamHeight,
						Cover = beamDetailingModel2.Cover,
						LevelName = levelName,
						Spans = beamDetailingModel2.Spans,
						SupportLabels = beamDetailingModel2.SupportLabels,
						RebarSets = beamDetailingModel2.RebarSets,
						StructuralStirrupList = beamDetailingModel2.StructuralStirrupList,
						SecondaryBeams = beamDetailingModel2.SecondaryBeams,
						HostElement = familyInstance,
						BeamElementIds = list3.Select((FamilyInstance b) => b.Id).ToList()
					};
					beamGroupModel.puenbgQ8S64();
					beamDetailingModel.BeamGroups.Add(beamGroupModel);
					num++;
				}
			}
			if (list2 != null)
			{
				foreach (List<BeamChainGroupingHelper.TXPEIX3UQL4cYVHfYAUw> item2 in list2)
				{
					BeamGroupModel beamGroupModel2 = BeamChainGroupingHelper.mWasUw7Fcpo(document_0, item2, bool_0, supportScanOptions_1, num, func_, func_2, func);
					if (beamGroupModel2 != null && beamGroupModel2.Spans != null && beamGroupModel2.Spans.Count != 0)
					{
						beamDetailingModel.BeamGroups.Add(beamGroupModel2);
						num++;
					}
				}
			}
			if (beamDetailingModel.BeamGroups.Count > 0)
			{
				BeamNaturalStringComparer oarPo4tLUYS = new BeamNaturalStringComparer();
				List<BeamGroupModel> list4 = (from g in beamDetailingModel.BeamGroups
					group g by g.LevelName ?? "Unknown").SelectMany((IGrouping<string, BeamGroupModel> grp) => grp.OrderBy((BeamGroupModel g) => g.Name, oarPo4tLUYS)).ToList();
				beamDetailingModel.BeamGroups.Clear();
				for (int num2 = 0; num2 < list4.Count; num2++)
				{
					list4[num2].Index = num2;
					beamDetailingModel.BeamGroups.Add(list4[num2]);
				}
				BeamGroupModel beamGroupModel3 = beamDetailingModel.BeamGroups[0];
				beamDetailingModel.Spans = beamGroupModel3.Spans;
				beamDetailingModel.BeamWidth = beamGroupModel3.BeamWidth;
				beamDetailingModel.BeamHeight = beamGroupModel3.BeamHeight;
				beamDetailingModel.Cover = beamGroupModel3.Cover;
				beamDetailingModel.SupportLabels = beamGroupModel3.SupportLabels;
				beamDetailingModel.RebarSets = beamGroupModel3.RebarSets;
				beamDetailingModel.StructuralStirrupList = beamGroupModel3.StructuralStirrupList;
				beamDetailingModel.SecondaryBeams = beamGroupModel3.SecondaryBeams;
				beamDetailingModel.HostElement = beamGroupModel3.HostElement;
				beamDetailingModel.HostMark = beamGroupModel3.Name;
			}
			return beamDetailingModel;
		}
		catch (Exception ex)
		{
			string_0 = "Loi khoi tao model V1: " + ex.Message;
			return null;
		}
	}

	internal static List<FamilyInstance> U8DCMjK3GPi(JObject jobject_0, UIDocument uidocument_0, Document document_0)
	{
		List<FamilyInstance> list = new List<FamilyInstance>();
		HashSet<long> hashSet = JvkCMa79UnZ(jobject_0?["beam_ids"]);
		HashSet<string> hashSet2 = mntCMKsqPn6(jobject_0?["beam_marks"]);
		object obj;
		if (jobject_0 != null)
		{
			JToken? jToken = jobject_0["select_mark"];
			obj = ((jToken == null) ? null : jToken.Value<string>());
		}
		else
		{
			obj = null;
		}
		string text = (string)obj;
		if (!string.IsNullOrWhiteSpace(text))
		{
			hashSet2.Add(McpUiAutomationHelper.RVuClqNxJEY(text));
		}
		object obj2;
		if (jobject_0 != null)
		{
			JToken? jToken2 = jobject_0["level_name"];
			obj2 = ((jToken2 == null) ? null : jToken2.Value<string>());
		}
		else
		{
			obj2 = null;
		}
		string K0JPoAX5AiI = (string)obj2;
		object obj3;
		if (jobject_0 != null)
		{
			JToken? jToken3 = jobject_0["scope"];
			if (jToken3 != null)
			{
				obj3 = jToken3.Value<string>();
				if (obj3 != null)
				{
					goto IL_00b4;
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
		obj3 = "selected";
		goto IL_00b4;
		IL_00b4:
		string text2 = ((string)obj3).Trim().ToLowerInvariant();
		if (string.IsNullOrWhiteSpace(K0JPoAX5AiI) || string.Equals(K0JPoAX5AiI.Trim(), "all", StringComparison.OrdinalIgnoreCase))
		{
			if (hashSet.Count <= 0)
			{
				if (hashSet2.Count <= 0)
				{
					if (text2 == "selected")
					{
						ICollection<ElementId> collection = uidocument_0?.Selection?.GetElementIds();
						if (collection != null && collection.Count > 0)
						{
							List<FamilyInstance> list2 = BeamChainGroupingHelper.caBsUc2UoZu(document_0, collection);
							if (list2 != null && list2.Count > 0)
							{
								list.AddRange(list2);
							}
						}
					}
				}
				else
				{
					foreach (FamilyInstance item in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().OfClass(typeof(FamilyInstance))
						.Cast<FamilyInstance>()
						.ToList())
					{
						Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.DOOR_NUMBER);
						object obj4;
						if (parameter != null)
						{
							obj4 = parameter.AsString();
							if (obj4 != null)
							{
								goto IL_02fc;
							}
						}
						else
						{
							obj4 = null;
						}
						obj4 = item.Name ?? string.Empty;
						goto IL_02fc;
						IL_02fc:
						string text3 = McpUiAutomationHelper.RVuClqNxJEY((string)obj4);
						if (!string.IsNullOrEmpty(text3) && hashSet2.Contains(text3))
						{
							list.Add(item);
						}
					}
				}
			}
			else
			{
				foreach (long item2 in hashSet)
				{
					if (document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(item2)) is FamilyInstance { Category: not null } familyInstance && familyInstance.Category.Id.bqynAg4Pog4() == -2001320)
					{
						list.Add(familyInstance);
					}
				}
			}
			if (list.Count <= 0)
			{
				return ((text2 == "active_view" && document_0.ActiveView != null && !(document_0.ActiveView is ViewSheet)) ? new FilteredElementCollector(document_0, document_0.ActiveView.Id) : new FilteredElementCollector(document_0)).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().OfClass(typeof(FamilyInstance))
					.Cast<FamilyInstance>()
					.ToList();
			}
			HashSet<string> iHcPoYS5inN = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (FamilyInstance item3 in list)
			{
				string text4 = bJvCMNsAK6a(document_0, item3);
				if (!string.IsNullOrWhiteSpace(text4))
				{
					iHcPoYS5inN.Add(text4.Trim());
				}
			}
			if (iHcPoYS5inN.Count > 0)
			{
				List<FamilyInstance> list3 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().OfClass(typeof(FamilyInstance))
					.Cast<FamilyInstance>()
					.ToList()
					.Where((FamilyInstance fi) =>
					{
						string jiLPotVGFla = bJvCMNsAK6a(document_0, fi);
						return iHcPoYS5inN.Any((string sl) => McpUiAutomationHelper.XKdClKXXd59(jiLPotVGFla, sl));
					})
					.ToList();
				HashSet<long> hashSet3 = new HashSet<long>(((IEnumerable<FamilyInstance>)list3).Select((Func<FamilyInstance, long>)((FamilyInstance x) => x.Id.bqynAg4Pog4())));
				foreach (FamilyInstance item4 in list)
				{
					if (hashSet3.Add(item4.Id.bqynAg4Pog4()))
					{
						list3.Add(item4);
					}
				}
				if (list3.Count > 0)
				{
					return list3;
				}
			}
			return list;
		}
		return (from fi in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().OfClass(typeof(FamilyInstance))
				.Cast<FamilyInstance>()
				.ToList()
			where McpUiAutomationHelper.XKdClKXXd59(bJvCMNsAK6a(document_0, fi), K0JPoAX5AiI)
			select fi).ToList();
	}

	private static string bJvCMNsAK6a(Document document_0, Element element_0)
	{
		if (element_0 != null)
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
			if (parameter == null || !(parameter.AsElementId() != ElementId.InvalidElementId) || !(document_0.GetElement(parameter.AsElementId()) is Level level))
			{
				if (!(element_0.LevelId != ElementId.InvalidElementId) || !(document_0.GetElement(element_0.LevelId) is Level level2))
				{
					return string.Empty;
				}
				return level2.Name ?? string.Empty;
			}
			return level.Name ?? string.Empty;
		}
		return string.Empty;
	}

	private static bool NRgCMc9xktg(object object_1)
	{
		if (object_1 != null)
		{
			if (((JObject)object_1)["beam_ids"] is JArray { Count: >0 })
			{
				return true;
			}
			if (((JObject)object_1)["beam_marks"] is JArray { Count: >0 })
			{
				return true;
			}
			if (!string.IsNullOrWhiteSpace(((JToken)object_1).Value<string>((object)"level_name")))
			{
				return true;
			}
			if (string.IsNullOrWhiteSpace(((JToken)object_1).Value<string>((object)"select_mark")))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	internal static List<BeamGroupModel> CsxCMTTZhkc(JObject jobject_0, BeamDetailingViewModel beamDetailingViewModel_0, BeamDetailingModel beamDetailingModel_0, string string_0)
	{
		List<BeamGroupModel> list = new List<BeamGroupModel>();
		if (beamDetailingModel_0?.BeamGroups == null || beamDetailingModel_0.BeamGroups.Count == 0)
		{
			return list;
		}
		HashSet<long> hashSet = JvkCMa79UnZ(jobject_0?["beam_ids"]);
		HashSet<string> hashSet2 = mntCMKsqPn6(jobject_0?["beam_marks"]);
		object obj;
		if (jobject_0 != null)
		{
			JToken? jToken = jobject_0["select_mark"];
			obj = ((jToken == null) ? null : jToken.Value<string>());
		}
		else
		{
			obj = null;
		}
		string text = (string)obj;
		if (!string.IsNullOrWhiteSpace(text))
		{
			hashSet2.Add(McpUiAutomationHelper.RVuClqNxJEY(text));
		}
		object obj2;
		if (jobject_0 != null)
		{
			JToken? jToken2 = jobject_0["level_name"];
			obj2 = ((jToken2 == null) ? null : jToken2.Value<string>());
		}
		else
		{
			obj2 = null;
		}
		string text2 = (string)obj2;
		if (hashSet.Count == 0 && hashSet2.Count == 0 && string.IsNullOrWhiteSpace(text2))
		{
			try
			{
				ICollection<ElementId> collection = McpUiAutomationHelper.kGCClfegoaH<UIDocument>(beamDetailingViewModel_0, "_uidoc")?.Selection?.GetElementIds();
				if (collection != null && collection.Count > 0)
				{
					foreach (ElementId item in collection)
					{
						if (item != null)
						{
							hashSet.Add(item.bqynAg4Pog4());
						}
					}
				}
			}
			catch
			{
			}
		}
		if (hashSet.Count > 0 || hashSet2.Count > 0 || !string.IsNullOrWhiteSpace(text2))
		{
			foreach (BeamGroupModel beamGroup in beamDetailingModel_0.BeamGroups)
			{
				if (McpUiAutomationHelper.jCuClARhPt6(beamGroup, hashSet2, hashSet, text2))
				{
					list.Add(beamGroup);
				}
			}
			return list;
		}
		string text3 = (string_0 ?? "").Trim().ToLowerInvariant();
		if (!(text3 == "all"))
		{
			if (!(text3 == "level") || beamDetailingViewModel_0?.FloorPlanLevelBeams == null || beamDetailingViewModel_0.FloorPlanLevelBeams.Count <= 0)
			{
				if (beamDetailingViewModel_0?.SelectedGroup == null)
				{
					list.Add(beamDetailingModel_0.BeamGroups[0]);
				}
				else
				{
					list.Add(beamDetailingViewModel_0.SelectedGroup);
				}
				return list;
			}
			return beamDetailingViewModel_0.FloorPlanLevelBeams.ToList();
		}
		return beamDetailingModel_0.BeamGroups.ToList();
	}

	internal static List<BeamGroupModel> AqfCM3AdBMU(JObject jobject_0, BeamDetailingViewModel beamDetailingViewModel_0, BeamDetailingModel beamDetailingModel_0, List<BeamGroupModel> list_0, string string_0)
	{
		string text = (string_0 ?? "selected_or_current").Trim().ToLowerInvariant();
		object obj;
		if ((!(jobject_0?["beam_ids"] is JArray { Count: >0 }) && !(jobject_0?["beam_marks"] is JArray { Count: >0 })) || list_0.Count <= 0)
		{
			if (!(text == "all"))
			{
				if (jobject_0 != null)
				{
					JToken? jToken = jobject_0["level_name"];
					if (jToken != null)
					{
						obj = jToken.Value<string>();
						if (obj != null)
						{
							goto IL_0090;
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
				obj = beamDetailingViewModel_0.SelectedFloorPlanLevel;
				goto IL_0090;
			}
			return beamDetailingModel_0.BeamGroups.Where((BeamGroupModel g) => g != null && g.Spans != null && g.Spans.Count > 0).ToList();
		}
		List<BeamGroupModel> list = new List<BeamGroupModel>();
		foreach (BeamGroupModel item in list_0)
		{
			if (!list.Contains(item))
			{
				list.Add(item);
			}
			List<BeamGroupModel> list2 = beamDetailingViewModel_0.rGLsYfg13fv(item);
			if (list2 == null)
			{
				continue;
			}
			foreach (BeamGroupModel item2 in list2)
			{
				if (item2 != null && !list.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
		return list;
		IL_0090:
		string dWEPkVmSvet = (string)obj;
		List<BeamGroupModel> list3;
		if (!string.IsNullOrWhiteSpace(dWEPkVmSvet) && dWEPkVmSvet.IndexOf("Tất cả", StringComparison.OrdinalIgnoreCase) < 0)
		{
			list3 = beamDetailingModel_0.BeamGroups.Where((BeamGroupModel g) => g != null && McpUiAutomationHelper.XKdClKXXd59(g.LevelName, dWEPkVmSvet)).ToList();
		}
		else
		{
			list3 = ((beamDetailingViewModel_0.FloorPlanLevelBeams.Count <= 0) ? beamDetailingModel_0.BeamGroups.ToList() : beamDetailingViewModel_0.FloorPlanLevelBeams.ToList());
		}
		switch (text)
		{
		case "primary_beams":
		case "dam_chinh":
		case "primary":
			return list3.Where(GEMCMQSOk7n).ToList();
		case "level":
			if (list3.Count > 0)
			{
				return list3;
			}
			return beamDetailingModel_0.BeamGroups.ToList();
		case "secondary_beams":
		case "dam_phu":
		case "secondary":
			return list3.Where((BeamGroupModel g) => g != null && !GEMCMQSOk7n(g)).ToList();
		default:
			return list_0;
		case "mcd_mcn_only":
			return list3.Where((BeamGroupModel g) => g != null && g.ShopDetailMode == BeamShopDetailMode.McdAndMcn).ToList();
		case "mcn_only":
			return list3.Where((BeamGroupModel g) => g != null && g.ShopDetailMode == BeamShopDetailMode.McnOnly).ToList();
		case "checked_shop":
			if (McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "GetTargetBeamGroupsForShopAction", true) is List<BeamGroupModel> { Count: >0 } list4)
			{
				return list4;
			}
			goto default;
		}
	}

	private static BeamQuickLayoutViewModel AGNCMZVKDXq(BeamDetailingViewModel beamDetailingViewModel_0, object object_1, string string_0, string string_1, string string_2, string string_3, string string_4, int int_0 = 1, int int_1 = 1)
	{
		BeamQuickLayoutViewModel beamQuickLayoutViewModel = new BeamQuickLayoutViewModel(beamDetailingViewModel_0.BarDiameters, beamDetailingViewModel_0.StirrupHookTypes, beamDetailingViewModel_0.StirrupDistributionTypes);
		List<McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx> list = McpUiAutomationHelper.AmDCl5nVUZp(string_0, beamDetailingViewModel_0.BarDiameters);
		if (list.Count == 0)
		{
			list = McpUiAutomationHelper.AmDCl5nVUZp("2D18", beamDetailingViewModel_0.BarDiameters);
		}
		McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx vaEAerP4tslDMT3ybVHx = list.FirstOrDefault((McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx x) => x.LayerIndex == 1);
		McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx vaEAerP4tslDMT3ybVHx2 = list.FirstOrDefault((McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx x) => x.LayerIndex == 2);
		McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx vaEAerP4tslDMT3ybVHx3 = list.FirstOrDefault((McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx x) => x.LayerIndex >= 3);
		beamQuickLayoutViewModel.ApplyTopMain = true;
		beamQuickLayoutViewModel.IsTopMainL1 = vaEAerP4tslDMT3ybVHx != null;
		if (vaEAerP4tslDMT3ybVHx != null)
		{
			beamQuickLayoutViewModel.TopMainL1Quantity = vaEAerP4tslDMT3ybVHx.Quantity;
			beamQuickLayoutViewModel.TopMainL1Diameter = vaEAerP4tslDMT3ybVHx.DiameterStr;
		}
		beamQuickLayoutViewModel.IsTopMainL2 = vaEAerP4tslDMT3ybVHx2 != null;
		if (vaEAerP4tslDMT3ybVHx2 != null)
		{
			beamQuickLayoutViewModel.TopMainL2Quantity = vaEAerP4tslDMT3ybVHx2.Quantity;
			beamQuickLayoutViewModel.TopMainL2Diameter = vaEAerP4tslDMT3ybVHx2.DiameterStr;
		}
		beamQuickLayoutViewModel.IsTopMainL3 = vaEAerP4tslDMT3ybVHx3 != null;
		if (vaEAerP4tslDMT3ybVHx3 != null)
		{
			beamQuickLayoutViewModel.TopMainL3Quantity = vaEAerP4tslDMT3ybVHx3.Quantity;
			beamQuickLayoutViewModel.TopMainL3Diameter = vaEAerP4tslDMT3ybVHx3.DiameterStr;
		}
		object string_5;
		if (object_1 == null)
		{
			string_5 = null;
		}
		else
		{
			JToken? jToken = ((JObject)object_1)["top_layer2_mode"];
			string_5 = ((jToken == null) ? null : jToken.Value<string>());
		}
		beamQuickLayoutViewModel.TopLayer2DistributionMode = UpSCMoeoLun((string)string_5);
		object value;
		if (object_1 != null)
		{
			JToken? jToken2 = ((JObject)object_1)["top_layer2_custom_cols"];
			value = ((jToken2 == null) ? null : jToken2.Value<string>());
		}
		else
		{
			value = null;
		}
		if (!string.IsNullOrWhiteSpace((string?)value))
		{
			beamQuickLayoutViewModel.TopLayer2CustomCols = ((JToken)object_1).Value<string>((object)"top_layer2_custom_cols");
		}
		List<McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx> list2 = McpUiAutomationHelper.AmDCl5nVUZp(string_1, beamDetailingViewModel_0.BarDiameters);
		if (list2.Count == 0)
		{
			list2 = list;
		}
		McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx vaEAerP4tslDMT3ybVHx4 = list2.FirstOrDefault((McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx x) => x.LayerIndex == 1);
		McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx vaEAerP4tslDMT3ybVHx5 = list2.FirstOrDefault((McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx x) => x.LayerIndex == 2);
		McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx vaEAerP4tslDMT3ybVHx6 = list2.FirstOrDefault((McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx x) => x.LayerIndex >= 3);
		beamQuickLayoutViewModel.ApplyBottomMain = true;
		beamQuickLayoutViewModel.IsBottomMainL1 = vaEAerP4tslDMT3ybVHx4 != null;
		if (vaEAerP4tslDMT3ybVHx4 != null)
		{
			beamQuickLayoutViewModel.BottomMainL1Quantity = vaEAerP4tslDMT3ybVHx4.Quantity;
			beamQuickLayoutViewModel.BottomMainL1Diameter = vaEAerP4tslDMT3ybVHx4.DiameterStr;
		}
		beamQuickLayoutViewModel.IsBottomMainL2 = vaEAerP4tslDMT3ybVHx5 != null;
		if (vaEAerP4tslDMT3ybVHx5 != null)
		{
			beamQuickLayoutViewModel.BottomMainL2Quantity = vaEAerP4tslDMT3ybVHx5.Quantity;
			beamQuickLayoutViewModel.BottomMainL2Diameter = vaEAerP4tslDMT3ybVHx5.DiameterStr;
		}
		beamQuickLayoutViewModel.IsBottomMainL3 = vaEAerP4tslDMT3ybVHx6 != null;
		if (vaEAerP4tslDMT3ybVHx6 != null)
		{
			beamQuickLayoutViewModel.BottomMainL3Quantity = vaEAerP4tslDMT3ybVHx6.Quantity;
			beamQuickLayoutViewModel.BottomMainL3Diameter = vaEAerP4tslDMT3ybVHx6.DiameterStr;
		}
		object string_6;
		if (object_1 != null)
		{
			JToken? jToken3 = ((JObject)object_1)["bot_layer2_mode"];
			string_6 = ((jToken3 != null) ? jToken3.Value<string>() : null);
		}
		else
		{
			string_6 = null;
		}
		beamQuickLayoutViewModel.BottomLayer2DistributionMode = UpSCMoeoLun((string)string_6);
		object value2;
		if (object_1 != null)
		{
			JToken? jToken4 = ((JObject)object_1)["bot_layer2_custom_cols"];
			value2 = ((jToken4 == null) ? null : jToken4.Value<string>());
		}
		else
		{
			value2 = null;
		}
		if (!string.IsNullOrWhiteSpace((string?)value2))
		{
			beamQuickLayoutViewModel.BottomLayer2CustomCols = ((JToken)object_1).Value<string>((object)"bot_layer2_custom_cols");
		}
		List<McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx> list3 = (string.IsNullOrWhiteSpace(string_2) ? new List<McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx>() : McpUiAutomationHelper.AmDCl5nVUZp(string_2, beamDetailingViewModel_0.BarDiameters, int_0));
		if (list3.Count <= 0)
		{
			beamQuickLayoutViewModel.ApplyTopAdd = false;
			beamQuickLayoutViewModel.IsTopAddL1 = false;
			beamQuickLayoutViewModel.IsTopAddL2 = false;
		}
		else
		{
			McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx vaEAerP4tslDMT3ybVHx7 = list3.FirstOrDefault((McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx x) => x.LayerIndex == 1);
			McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx vaEAerP4tslDMT3ybVHx8 = list3.FirstOrDefault((McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx x) => x.LayerIndex >= 2);
			beamQuickLayoutViewModel.ApplyTopAdd = true;
			beamQuickLayoutViewModel.IsTopAddL1 = vaEAerP4tslDMT3ybVHx7 != null;
			if (vaEAerP4tslDMT3ybVHx7 != null)
			{
				beamQuickLayoutViewModel.TopAddL1Quantity = vaEAerP4tslDMT3ybVHx7.Quantity;
				beamQuickLayoutViewModel.TopAddL1Diameter = vaEAerP4tslDMT3ybVHx7.DiameterStr;
			}
			beamQuickLayoutViewModel.IsTopAddL2 = vaEAerP4tslDMT3ybVHx8 != null;
			if (vaEAerP4tslDMT3ybVHx8 != null)
			{
				beamQuickLayoutViewModel.TopAddL2Quantity = vaEAerP4tslDMT3ybVHx8.Quantity;
				beamQuickLayoutViewModel.TopAddL2Diameter = vaEAerP4tslDMT3ybVHx8.DiameterStr;
			}
		}
		List<McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx> list4 = ((!string.IsNullOrWhiteSpace(string_3)) ? McpUiAutomationHelper.AmDCl5nVUZp(string_3, beamDetailingViewModel_0.BarDiameters, int_1) : new List<McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx>());
		if (list4.Count <= 0)
		{
			beamQuickLayoutViewModel.ApplyBottomAdd = false;
			beamQuickLayoutViewModel.IsBottomAddL1 = false;
			beamQuickLayoutViewModel.IsBottomAddL2 = false;
		}
		else
		{
			McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx vaEAerP4tslDMT3ybVHx9 = list4.FirstOrDefault((McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx x) => x.LayerIndex == 1);
			McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx vaEAerP4tslDMT3ybVHx10 = list4.FirstOrDefault((McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx x) => x.LayerIndex >= 2);
			beamQuickLayoutViewModel.ApplyBottomAdd = true;
			beamQuickLayoutViewModel.IsBottomAddL1 = vaEAerP4tslDMT3ybVHx9 != null;
			if (vaEAerP4tslDMT3ybVHx9 != null)
			{
				beamQuickLayoutViewModel.BottomAddL1Quantity = vaEAerP4tslDMT3ybVHx9.Quantity;
				beamQuickLayoutViewModel.BottomAddL1Diameter = vaEAerP4tslDMT3ybVHx9.DiameterStr;
			}
			beamQuickLayoutViewModel.IsBottomAddL2 = vaEAerP4tslDMT3ybVHx10 != null;
			if (vaEAerP4tslDMT3ybVHx10 != null)
			{
				beamQuickLayoutViewModel.BottomAddL2Quantity = vaEAerP4tslDMT3ybVHx10.Quantity;
				beamQuickLayoutViewModel.BottomAddL2Diameter = vaEAerP4tslDMT3ybVHx10.DiameterStr;
			}
		}
		double? num;
		if (object_1 == null)
		{
			num = null;
		}
		else
		{
			JToken? jToken5 = ((JObject)object_1)["min_span_for_add_mm"];
			num = ((jToken5 != null) ? jToken5.Value<double?>() : ((double?)null));
		}
		double? num2 = num;
		double? num3;
		if (num2.HasValue)
		{
			num3 = num2;
		}
		else if (object_1 == null)
		{
			num3 = null;
		}
		else
		{
			JToken? jToken6 = ((JObject)object_1)["limit_add_rebar_span_mm"];
			num3 = ((jToken6 != null) ? jToken6.Value<double?>() : ((double?)null));
		}
		double? num4 = num3;
		if (!num4.HasValue)
		{
			beamQuickLayoutViewModel.IsLimitAddRebar = false;
		}
		else
		{
			double value3 = num4.Value;
			beamQuickLayoutViewModel.IsLimitAddRebar = value3 > 100.0;
			if (value3 > 100.0)
			{
				beamQuickLayoutViewModel.AddRebarLimit = value3;
			}
		}
		McpUiAutomationHelper.NPp0wUPoHKs6w2uTPBXE nPp0wUPoHKs6w2uTPBXE = McpUiAutomationHelper.ebTCl1n93IP(string_4, beamDetailingViewModel_0.BarDiameters);
		beamQuickLayoutViewModel.ApplyStirrup = true;
		beamQuickLayoutViewModel.StirrupDiameter = nPp0wUPoHKs6w2uTPBXE.DiameterStr;
		beamQuickLayoutViewModel.StirrupSpacingSupport = nPp0wUPoHKs6w2uTPBXE.SpacingSupport;
		beamQuickLayoutViewModel.StirrupSpacingCenter = nPp0wUPoHKs6w2uTPBXE.SpacingCenter;
		beamQuickLayoutViewModel.StirrupDistribution = ((!nPp0wUPoHKs6w2uTPBXE.IsUniform) ? StirrupDistributionType.Files3Zone : StirrupDistributionType.Uniform);
		beamQuickLayoutViewModel.StirrupHook = beamDetailingViewModel_0.SelectedClosedStirrupHook ?? beamDetailingViewModel_0.AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.IndexOf("135", StringComparison.OrdinalIgnoreCase) >= 0) ?? beamDetailingViewModel_0.AllHookTypes.FirstOrDefault();
		if (((JObject)object_1)?["smart_stirrup_limit_mm"] == null)
		{
			if (!string.IsNullOrWhiteSpace(string_4))
			{
				beamQuickLayoutViewModel.IsSmartStirrup = false;
			}
		}
		else
		{
			double num5 = ((JToken)object_1).Value<double>((object)"smart_stirrup_limit_mm");
			beamQuickLayoutViewModel.IsSmartStirrup = num5 > 100.0;
			if (num5 > 100.0)
			{
				beamQuickLayoutViewModel.SmartStirrupLimit = num5;
				double? num6;
				if (object_1 == null)
				{
					num6 = null;
				}
				else
				{
					JToken? jToken7 = ((JObject)object_1)["smart_stirrup_spacing_mm"];
					num6 = ((jToken7 == null) ? ((double?)null) : new double?(jToken7.Value<double>()));
				}
				beamQuickLayoutViewModel.SmartStirrupSpacing = num6 ?? 100.0;
			}
		}
		object obj;
		if (object_1 == null)
		{
			obj = null;
		}
		else
		{
			JToken? jToken8 = ((JObject)object_1)["vertical_stirrup_indices"];
			obj = ((jToken8 != null) ? jToken8.Value<string>() : null);
		}
		string text = (string)obj;
		if (!string.IsNullOrWhiteSpace(text))
		{
			beamQuickLayoutViewModel.ApplyStructuralStirrup = true;
			beamQuickLayoutViewModel.VerticalStirrupIndices = text;
			beamQuickLayoutViewModel.UseClosedStirrup = text.IndexOf("-", StringComparison.Ordinal) >= 0;
			beamQuickLayoutViewModel.StructuralStirrupHook = beamDetailingViewModel_0.SelectedOpenStirrupHook ?? beamQuickLayoutViewModel.StirrupHook;
		}
		object obj2;
		if (object_1 == null)
		{
			obj2 = null;
		}
		else
		{
			JToken? jToken9 = ((JObject)object_1)["horizontal_stirrup_indices"];
			obj2 = ((jToken9 != null) ? jToken9.Value<string>() : null);
		}
		string text2 = (string)obj2;
		if (!string.IsNullOrWhiteSpace(text2))
		{
			beamQuickLayoutViewModel.ApplyHorizontalStirrup = true;
			beamQuickLayoutViewModel.HorizontalStirrupIndices = text2;
			object value4;
			if (object_1 == null)
			{
				value4 = null;
			}
			else
			{
				JToken? jToken10 = ((JObject)object_1)["horizontal_stirrup_dia"];
				value4 = ((jToken10 == null) ? null : jToken10.Value<string>());
			}
			if (!string.IsNullOrWhiteSpace((string?)value4))
			{
				beamQuickLayoutViewModel.HorizontalStirrupDiameter = ((JToken)object_1).Value<string>((object)"horizontal_stirrup_dia");
			}
			if (((JObject)object_1)?["horizontal_stirrup_spacing_mm"] != null)
			{
				beamQuickLayoutViewModel.HorizontalStirrupSpacing = ((JToken)object_1).Value<double>((object)"horizontal_stirrup_spacing_mm");
			}
			beamQuickLayoutViewModel.StructuralStirrupHook = beamDetailingViewModel_0.SelectedOpenStirrupHook ?? beamQuickLayoutViewModel.StirrupHook;
		}
		if (((JObject)object_1)?["sidebar_layers"] != null)
		{
			int num7 = Math.Max(0, Math.Min(5, ((JToken)object_1).Value<int>((object)"sidebar_layers")));
			beamQuickLayoutViewModel.ApplySideBar = true;
			beamQuickLayoutViewModel.SideBarLayers = num7;
			if (!string.IsNullOrWhiteSpace(((JToken)object_1).Value<string>((object)"sidebar_dia")))
			{
				List<McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx> list5 = McpUiAutomationHelper.AmDCl5nVUZp("2" + ((JToken)object_1).Value<string>((object)"sidebar_dia"), beamDetailingViewModel_0.BarDiameters);
				if (list5.Count > 0)
				{
					beamQuickLayoutViewModel.SideBarDiameter = list5[0].DiameterStr;
				}
			}
			if (((JObject)object_1)["sidebar_min_height_mm"] != null)
			{
				beamQuickLayoutViewModel.SideBarMinHeight = ((JToken)object_1).Value<double>((object)"sidebar_min_height_mm");
			}
			beamQuickLayoutViewModel.ApplySideBarTie = num7 > 0;
		}
		return beamQuickLayoutViewModel;
	}

	internal static int TwDCMPaG3Vv(BeamDetailingViewModel beamDetailingViewModel_0, BeamGroupModel beamGroupModel_0, List<int> list_0)
	{
		if (beamGroupModel_0?.Spans == null || beamGroupModel_0.Spans.Count < 2)
		{
			return 0;
		}
		List<int> list = (from x in (from x in list_0
				select x - 1 into idx
				where idx > 0 && idx < beamGroupModel_0.Spans.Count
				select idx).Distinct()
			orderby x descending
			select x).ToList();
		int num = 0;
		foreach (int item in list)
		{
			if (item <= 0 || item >= beamGroupModel_0.Spans.Count)
			{
				continue;
			}
			BeamSpanModel beamSpanModel = beamGroupModel_0.Spans[item - 1];
			BeamSpanModel beamSpanModel2 = beamGroupModel_0.Spans[item];
			if (!(Math.Abs(beamSpanModel.Height - beamSpanModel2.Height) > 1.0) && Math.Abs(beamSpanModel.Width - beamSpanModel2.Width) <= 1.0)
			{
				double num2 = 0.0;
				for (int num3 = 0; num3 < item - 1; num3++)
				{
					num2 += beamGroupModel_0.Spans[num3].Length / 304.8;
				}
				double centerParam = num2 + beamSpanModel.Length / 304.8;
				beamGroupModel_0.SecondaryBeams.Add(new SecondaryBeamInfo
				{
					CenterParam = centerParam,
					Width = beamSpanModel.RightSupportWidth,
					Height = ((beamSpanModel.RightSupportHeight <= 0.0) ? beamGroupModel_0.BeamHeight : beamSpanModel.RightSupportHeight),
					Mark = ""
				});
				beamSpanModel.RightSupportType = BeamDetailSupportType.Beam;
				beamSpanModel2.LeftSupportType = BeamDetailSupportType.Beam;
				McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "MergeSpanRightIntoLeft", beamSpanModel, beamSpanModel2);
				beamGroupModel_0.Spans.RemoveAt(item);
				for (int num4 = 0; num4 < beamGroupModel_0.Spans.Count; num4++)
				{
					beamGroupModel_0.Spans[num4].Index = num4;
				}
				McpUiAutomationHelper.P3SCl2S5AqM(null, typeof(BeamDetailingViewModel), "RemapRebarAfterMergingSupport", beamGroupModel_0.RebarSets, beamGroupModel_0.StructuralStirrupList, item, beamGroupModel_0.Spans.Count);
				beamGroupModel_0.SupportLabels.Clear();
				for (int num5 = 0; num5 <= beamGroupModel_0.Spans.Count; num5++)
				{
					beamGroupModel_0.SupportLabels.Add((num5 + 1).ToString(CultureInfo.InvariantCulture));
				}
				num++;
			}
		}
		if (num > 0)
		{
			McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "RecalculateAnchorsForGroup", beamGroupModel_0);
			GWbCMXyt2yC(beamDetailingViewModel_0, beamGroupModel_0);
		}
		return num;
	}

	internal static int ABeCMRxTY7H(BeamDetailingViewModel beamDetailingViewModel_0, BeamGroupModel beamGroupModel_0, List<int> list_0)
	{
		if (beamGroupModel_0?.Spans == null || beamGroupModel_0.Spans.Count < 2)
		{
			return 0;
		}
		List<int> list = (from x in (from x in list_0
				select x - 1 into idx
				where idx > 0 && idx < beamGroupModel_0.Spans.Count
				select idx).Distinct()
			orderby x descending
			select x).ToList();
		int num = 0;
		foreach (int item in list)
		{
			if (item <= 0 || item >= beamGroupModel_0.Spans.Count)
			{
				continue;
			}
			BeamSpanModel beamSpanModel = beamGroupModel_0.Spans[item - 1];
			BeamSpanModel beamSpanModel2 = beamGroupModel_0.Spans[item];
			if (!(Math.Abs(beamSpanModel.Height - beamSpanModel2.Height) > 1.0) && Math.Abs(beamSpanModel.Width - beamSpanModel2.Width) <= 1.0)
			{
				double num2 = 0.0;
				for (int num3 = 0; num3 < item; num3++)
				{
					num2 += beamGroupModel_0.Spans[num3].Length / 304.8;
				}
				if (!beamGroupModel_0.MergedSupportParams.Contains(num2))
				{
					beamGroupModel_0.MergedSupportParams.Add(num2);
				}
				McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "MergeSpanRightIntoLeft", beamSpanModel, beamSpanModel2);
				beamGroupModel_0.Spans.RemoveAt(item);
				for (int num4 = 0; num4 < beamGroupModel_0.Spans.Count; num4++)
				{
					beamGroupModel_0.Spans[num4].Index = num4;
				}
				McpUiAutomationHelper.P3SCl2S5AqM(null, typeof(BeamDetailingViewModel), "RemapRebarAfterMergingSupport", beamGroupModel_0.RebarSets, beamGroupModel_0.StructuralStirrupList, item, beamGroupModel_0.Spans.Count);
				beamGroupModel_0.SupportLabels.Clear();
				for (int num5 = 0; num5 <= beamGroupModel_0.Spans.Count; num5++)
				{
					beamGroupModel_0.SupportLabels.Add((num5 + 1).ToString(CultureInfo.InvariantCulture));
				}
				num++;
			}
		}
		if (num > 0)
		{
			McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "RecalculateAnchorsForGroup", beamGroupModel_0);
			GWbCMXyt2yC(beamDetailingViewModel_0, beamGroupModel_0);
		}
		return num;
	}

	internal static List<string> tnlCMJm349W(UIDocument uidocument_0, Document document_0, BeamDetailingViewModel beamDetailingViewModel_0, List<BeamGroupModel> list_0, out int int_0, out string string_0)
	{
		int_0 = 0;
		string_0 = null;
		List<string> list = new List<string>();
		object obj = McpUiAutomationHelper.kGCClfegoaH<object>(beamDetailingViewModel_0, "SelectedRevitTitleBlock");
		if (obj == null)
		{
			McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "LoadRevitTitleBlocks");
			obj = McpUiAutomationHelper.kGCClfegoaH<object>(beamDetailingViewModel_0, "SelectedRevitTitleBlock");
		}
		McpUiAutomationHelper.eZpClSf3RCv(beamDetailingViewModel_0, "IsUseRevitTitleBlock", true);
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
			McpUiAutomationHelper.eZpClSf3RCv(obj, "TitleBlockSymbolId", elementId);
		}
		foreach (BeamGroupModel item in list_0)
		{
			McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "EnsureGroupRebarLoadedForShop", item);
		}
		ViewSheet viewSheet = null;
		using (TransactionGroup transactionGroup = new TransactionGroup(document_0, "HT AI: Xuat ban ve dam sang Drafting View & Sheet"))
		{
			transactionGroup.Start();
			try
			{
				double num = (double)McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "GetUniformFrameScaleFactor");
				RevitDraftingRenderer revitDraftingRenderer;
				Dictionary<string, int> dictionary;
				object obj2;
				if (McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "BuildBeamDraftingSheetLayouts", list_0, obj, num) is IEnumerable enumerable)
				{
					revitDraftingRenderer = new RevitDraftingRenderer(document_0, num);
					revitDraftingRenderer.T4ysjDrZVID();
					dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
					MongBangViewTemplateOption selectedDraftingViewTemplate = beamDetailingViewModel_0.SelectedDraftingViewTemplate;
					if (selectedDraftingViewTemplate != null)
					{
						obj2 = selectedDraftingViewTemplate.TemplateId;
						if (obj2 != null)
						{
							goto IL_01c9;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = ElementId.InvalidElementId;
					goto IL_01c9;
				}
				transactionGroup.RollBack();
				string_0 = "Khong tao duoc bo cuc trang Drafting View.";
				return list;
				IL_01c9:
				ElementId elementId_ = (ElementId)obj2;
				foreach (object item2 in enumerable)
				{
					if (item2 == null)
					{
						continue;
					}
					object obj3 = McpUiAutomationHelper.kGCClfegoaH<object>(item2, "Item1");
					List<BeamGroupModel> list2 = McpUiAutomationHelper.kGCClfegoaH<List<BeamGroupModel>>(item2, "Item2");
					if (obj3 == null)
					{
						continue;
					}
					bool GLkPkeS8L1a = list2 == null || list2.Count == 0;
					List<string> WG7PkiISW6w = ((!GLkPkeS8L1a) ? list2.Select((BeamGroupModel g) => (string)McpUiAutomationHelper.P3SCl2S5AqM(null, typeof(BeamDetailingViewModel), "BeamShortMark", g)).Distinct().ToList() : new List<string>());
					string text = ((!GLkPkeS8L1a) ? ("HT_TK DAM " + string.Join(" + ", WG7PkiISW6w)) : "HT_TK DAM - THONG KE THEP");
					if (text.Length > 120)
					{
						text = text.Substring(0, 117) + "...";
					}
					dictionary.TryGetValue(text, out var value);
					dictionary[text] = value + 1;
					string text2 = ((value != 0) ? $"{text} - TO {value + 1}" : text);
					if (McpUiAutomationHelper.P3SCl2S5AqM(null, typeof(BeamDetailingViewModel), "ToDraftScene", obj3) is DrawingScene tmcTvYsmzVDt6gxiuBxi_)
					{
						int neXPklfJakj = value + 1;
						DraftingSheetResult draftingSheetResult2 = revitDraftingRenderer.vJ4sjvsTXyd(tmcTvYsmzVDt6gxiuBxi_, text2, elementId, null, (ViewSheet sheet) =>
						{
							McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "AssignUniqueBeamSheetNumberAndName", sheet, WG7PkiISW6w, GLkPkeS8L1a, neXPklfJakj);
						}, elementId_);
						int_0 += draftingSheetResult2.ElementCount;
						if (draftingSheetResult2.Sheet != null)
						{
							viewSheet = draftingSheetResult2.Sheet;
							list.Add($"{text2} → Sheet {draftingSheetResult2.Sheet.SheetNumber} ({draftingSheetResult2.Sheet.Name})");
						}
					}
				}
				transactionGroup.Assimilate();
			}
			catch (Exception ex)
			{
				if (transactionGroup.GetStatus() == TransactionStatus.Started)
				{
					transactionGroup.RollBack();
				}
				string_0 = "Loi xuat Drafting View dam: " + ex.Message;
				return list;
			}
		}
		if (viewSheet != null && uidocument_0 != null)
		{
			try
			{
				uidocument_0.ActiveView = viewSheet;
			}
			catch
			{
			}
		}
		return list;
	}

	internal static int BhRCMD4CBq9(Document document_0, BeamDetailingViewModel beamDetailingViewModel_0, List<BeamGroupModel> list_0, out string string_0)
	{
		string_0 = null;
		try
		{
			foreach (BeamGroupModel item in list_0)
			{
				McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "EnsureGroupRebarLoadedForShop", item);
			}
			beamDetailingViewModel_0.CreateReinforcement(list_0, silent: true);
			List<ViewFamilyType> list = (from ViewFamilyType x in new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType))
				where x.ViewFamily == ViewFamily.Section
				orderby x.Name
				select x).ToList();
			if (list.Count != 0)
			{
				object object_ = McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "LoadSavedLongitudinalSectionSettings");
				ViewFamilyType viewFamilyType = list[0];
				BeamShopViewOptions beamShopViewOptions = new BeamShopViewOptions
				{
					ScaleMCD = ((McpUiAutomationHelper.kGCClfegoaH(object_, "ScaleMCD", 50) <= 0) ? 50 : McpUiAutomationHelper.kGCClfegoaH(object_, "ScaleMCD", 50)),
					McdOffsetTop = 450.0,
					McdOffsetBottom = 450.0,
					McdOffsetSide = 300.0,
					McdFarClipOffset = 300.0,
					NamingRule = "CHI TIẾT DẦM {Mark}",
					SelectedViewTypeX = viewFamilyType,
					SelectedViewTypeY = viewFamilyType
				};
				McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "ExecuteCreateRevitBeamDrawingsCore", document_0, list_0, beamShopViewOptions);
				return list_0.Count;
			}
			string_0 = "Khong tim thay ViewFamilyType Section trong du an Revit.";
			return 0;
		}
		catch (Exception ex)
		{
			string_0 = "Loi tao View MCD+MCN Revit: " + ex.Message;
			return 0;
		}
	}

	internal static string qlACMb5e4h7(object object_1, BeamDetailingViewModel beamDetailingViewModel_0, List<BeamGroupModel> list_0, out bool bool_0)
	{
		bool_0 = false;
		foreach (BeamGroupModel item in list_0)
		{
			McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "EnsureGroupRebarLoadedForShop", item);
		}
		string text = McpUiAutomationHelper.P3SCl2S5AqM(null, typeof(BeamDetailingViewModel), "ResolveIsoHtTemplatePath", beamDetailingViewModel_0.CadTemplatePath) as string;
		string text2 = (McpUiAutomationHelper.P3SCl2S5AqM(null, typeof(BeamDetailingViewModel), "GetWritableTemplateOutputDir") as string) ?? Path.Combine(Path.GetTempPath(), "HtAi_Exports");
		if (McpUiAutomationHelper.P3SCl2S5AqM(null, typeof(BeamDetailingViewModel), "GetActiveComObject", "AutoCAD.Application") == null || string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			return Path.Combine(text2, "ht_beam_detail_export.lsp");
		}
		object obj = ((!McpUiAutomationHelper.kGCClfegoaH(beamDetailingViewModel_0, "IsUseRevitTitleBlock", gparam_0: false)) ? null : McpUiAutomationHelper.kGCClfegoaH<object>(beamDetailingViewModel_0, "SelectedRevitTitleBlock"));
		string text3 = ((obj == null) ? null : (McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "ExportRevitTitleBlockToDwg", object_1, obj, text2, list_0) as string));
		McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "RunExportBeamCadCore", list_0, text, text2, text3, obj);
		bool_0 = true;
		return Path.Combine(text2, "ht_beam_detail_export.lsp");
	}

	internal static string ljgCMvwGgEG(BeamDetailingViewModel beamDetailingViewModel_0, List<BeamGroupModel> list_0, out int int_0, out double double_0)
	{
		int_0 = 0;
		double_0 = 0.0;
		SimpleXlsxWriter.Sheet sheet = new SimpleXlsxWriter.Sheet
		{
			Name = "ThongKeChiTiet"
		};
		sheet.Headers.AddRange(new string[16]
		{
			"Tên cấu kiện", "Tầng", "Số hiệu", "Mã hình", "Đường kính (mm)", "Chiều dài 1 thanh (mm)", "Số cấu kiện", "Số thanh / 1 CK", "Tổng số thanh", "L1 (mm)",
			"L2 (mm)", "L3 (mm)", "L4 (mm)", "L5 (mm)", "Tổng chiều dài (m)", "Khối lượng (kg)"
		});
		SortedDictionary<int, Tuple<double, double>> sortedDictionary = new SortedDictionary<int, Tuple<double, double>>();
		List<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
		foreach (BeamGroupModel item in list_0)
		{
			if (item == null)
			{
				continue;
			}
			McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "EnsureGroupRebarLoadedForShop", item);
			object obj = McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "ConvertGroupToShopBeam", item);
			if (obj == null || !(McpUiAutomationHelper.P3SCl2S5AqM(null, typeof(BeamDetailingViewModel), "ComputeBeamRebarSchedule", obj) is IEnumerable enumerable))
			{
				continue;
			}
			foreach (object item2 in enumerable)
			{
				if (item2 == null)
				{
					continue;
				}
				string text = McpUiAutomationHelper.kGCClfegoaH(item2, "BarMark", "");
				string text2 = McpUiAutomationHelper.kGCClfegoaH(item2, "ShapeCode", "01");
				int num = McpUiAutomationHelper.kGCClfegoaH(item2, "DiaMm", 0);
				double num2 = McpUiAutomationHelper.kGCClfegoaH(item2, "LengthMm", 0.0);
				int num3 = Math.Max(1, McpUiAutomationHelper.kGCClfegoaH(item2, "NumComps", 1));
				int num4 = Math.Max(1, McpUiAutomationHelper.kGCClfegoaH(item2, "CountPerComp", 1));
				int num5 = McpUiAutomationHelper.kGCClfegoaH(item2, "TotalCount", num3 * num4);
				double num6 = McpUiAutomationHelper.kGCClfegoaH(item2, "L1Mm", 0.0);
				double num7 = McpUiAutomationHelper.kGCClfegoaH(item2, "L2Mm", 0.0);
				double num8 = McpUiAutomationHelper.kGCClfegoaH(item2, "L3Mm", 0.0);
				double num9 = McpUiAutomationHelper.kGCClfegoaH(item2, "L4Mm", 0.0);
				double num10 = McpUiAutomationHelper.kGCClfegoaH(item2, "L5Mm", 0.0);
				double num11 = McpUiAutomationHelper.kGCClfegoaH(item2, "TotalLengthM", 0.0);
				double num12 = McpUiAutomationHelper.kGCClfegoaH(item2, "TotalWeightKg", 0.0);
				sheet.Rows.Add(new object[16]
				{
					item.Name ?? "Dầm",
					item.LevelName ?? "",
					text,
					text2,
					num,
					Math.Round(num2),
					num3,
					num4,
					num5,
					Math.Round(num6),
					Math.Round(num7),
					Math.Round(num8),
					Math.Round(num9),
					Math.Round(num10),
					Math.Round(num11, 2),
					Math.Round(num12, 2)
				});
				list.Add(new RebarScheduleRowItem
				{
					CompName = (item.Name ?? "Dầm"),
					StoryName = (item.LevelName ?? ""),
					BarMark = text,
					ShapeCode = text2,
					DiaMm = num,
					LengthMm = num2,
					NumComps = num3,
					CountPerComp = num4,
					L1Mm = num6,
					L2Mm = num7,
					L3Mm = num8,
					L4Mm = num9,
					L5Mm = num10
				});
				if (num > 0)
				{
					if (!sortedDictionary.TryGetValue(num, out var value))
					{
						sortedDictionary[num] = Tuple.Create(num11, num12);
					}
					else
					{
						sortedDictionary[num] = Tuple.Create(value.Item1 + num11, value.Item2 + num12);
					}
				}
				double_0 += num12;
				int_0++;
			}
		}
		if (int_0 != 0)
		{
			try
			{
				beamDetailingViewModel_0.BeamScheduleManagerVM.Y4gsTtxB1Hs(list, "BẢNG THỐNG KÊ CỐT THÉP DẦM", "TỔNG CỘNG KHỐI LƯỢNG THÉP DẦM", "ThongKeThepDam_2D.xlsx");
			}
			catch
			{
			}
			SimpleXlsxWriter.Sheet sheet2 = new SimpleXlsxWriter.Sheet
			{
				Name = "TongHopTheoPhi"
			};
			sheet2.Headers.AddRange(new string[5] { "Đường kính (mm)", "Nhóm thép", "Tổng chiều dài (m)", "Số cây 11.7m ước tính", "Tổng khối lượng (kg)" });
			foreach (KeyValuePair<int, Tuple<double, double>> item3 in sortedDictionary)
			{
				int num13 = ((!(item3.Value.Item1 <= 0.0)) ? Math.Max(1, (int)Math.Ceiling(item3.Value.Item1 / 11.7)) : 0);
				sheet2.Rows.Add(new object[5]
				{
					"Ø" + item3.Key.ToString(CultureInfo.InvariantCulture),
					(item3.Key > 10) ? "CB400-V / CB500-V (Ø > 10)" : "CB240-T (Ø <= 10)",
					Math.Round(item3.Value.Item1, 2),
					num13,
					Math.Round(item3.Value.Item2, 2)
				});
			}
			sheet2.Rows.Add(new object[5]
			{
				"TỔNG CỘNG",
				"",
				Math.Round(sortedDictionary.Values.Sum((Tuple<double, double> v) => v.Item1), 2),
				"",
				Math.Round(double_0, 2)
			});
			string text3 = Path.Combine(Path.GetTempPath(), "HtAi_Exports");
			if (!Directory.Exists(text3))
			{
				Directory.CreateDirectory(text3);
			}
			string text4 = Path.Combine(text3, $"ThongKeThepDam_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
			SimpleXlsxWriter.Jg6N7YCPCjG(text4, new SimpleXlsxWriter.Sheet[2] { sheet, sheet2 });
			if (File.Exists(text4))
			{
				return text4;
			}
			return null;
		}
		return null;
	}

	internal static void bThCMBBrMQZ(BeamDetailingViewModel beamDetailingViewModel_0, UIDocument uidocument_0, Action action_0)
	{
		if (beamDetailingViewModel_0 == null || action_0 == null)
		{
			return;
		}
		McpUiAutomationHelper.rORCl6dDccV(() =>
		{
			bool flag = McpUiAutomationHelper.kGCClfegoaH(beamDetailingViewModel_0, "IsInRevitApiContext", gparam_0: false);
			McpUiAutomationHelper.eZpClSf3RCv(beamDetailingViewModel_0, "IsInRevitApiContext", true);
			if (uidocument_0 != null)
			{
				beamDetailingViewModel_0.xKRsoMcYFZw(uidocument_0);
			}
			try
			{
				action_0();
			}
			finally
			{
				McpUiAutomationHelper.eZpClSf3RCv(beamDetailingViewModel_0, "IsInRevitApiContext", flag);
			}
		});
	}

	private static void auGCMGhWHrA(BeamDetailingViewModel beamDetailingViewModel_0)
	{
		if (beamDetailingViewModel_0 != null && beamDetailingViewModel_0.Handler?.CustomAction != null)
		{
			Action customAction = beamDetailingViewModel_0.Handler.CustomAction;
			beamDetailingViewModel_0.Handler.CustomAction = null;
			customAction();
		}
	}

	internal static void ntkCMhdeDN7(BeamDetailingViewModel beamDetailingViewModel_0, BeamGroupModel beamGroupModel_0)
	{
		if (beamDetailingViewModel_0 != null && beamGroupModel_0 != null)
		{
			beamDetailingViewModel_0.SelectedGroup = beamGroupModel_0;
			BeamGroupTreeItem beamGroupTreeItem2 = beamDetailingViewModel_0.BeamListItems?.FirstOrDefault((BeamGroupTreeItem x) => x.GroupIndex == beamGroupModel_0.Index && x.ItemType == BeamListItemType.Group);
			if (beamGroupTreeItem2 != null)
			{
				beamDetailingViewModel_0.SelectedBeamListItem = beamGroupTreeItem2;
			}
		}
	}

	internal static void tvJCMwlq2yd(BeamDetailingViewModel beamDetailingViewModel_0, string string_0)
	{
		if (beamDetailingViewModel_0 != null && !string.IsNullOrWhiteSpace(string_0))
		{
			beamDetailingViewModel_0.XqFsY5UqwnU();
			string text = beamDetailingViewModel_0.FloorPlanLevels.FirstOrDefault((string l) => McpUiAutomationHelper.XKdClKXXd59(l, string_0) || string.Equals(l, string_0.Trim(), StringComparison.OrdinalIgnoreCase) || l.IndexOf(string_0.Trim(), StringComparison.OrdinalIgnoreCase) >= 0);
			if (!string.IsNullOrEmpty(text))
			{
				beamDetailingViewModel_0.SelectedFloorPlanLevel = text;
			}
		}
	}

	public static bool GEMCMQSOk7n(BeamGroupModel beamGroupModel_0)
	{
		if (beamGroupModel_0 != null)
		{
			if (beamGroupModel_0.SecondaryBeams != null && beamGroupModel_0.SecondaryBeams.Count > 0)
			{
				return true;
			}
			if (beamGroupModel_0.Spans != null && beamGroupModel_0.Spans.Count != 0)
			{
				foreach (BeamSpanModel span in beamGroupModel_0.Spans)
				{
					if (span != null && (span.LeftSupportType == BeamDetailSupportType.Column || span.LeftSupportType == BeamDetailSupportType.Wall || span.RightSupportType == BeamDetailSupportType.Column || span.RightSupportType == BeamDetailSupportType.Wall))
					{
						return true;
					}
				}
				return false;
			}
			return beamGroupModel_0.ShopDetailMode == BeamShopDetailMode.McdAndMcn;
		}
		return true;
	}

	private static double avfCM6Y6XyZ(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			Match match = Regex.Match(string_0, "(\\d{1,2})");
			if (!match.Success || !double.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || result <= 0.0)
			{
				return 16.0;
			}
			return result;
		}
		return 16.0;
	}

	private static string dqDCMrGj46V(List<BeamGroupModel> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("\ud83d\udcca THẨM ĐỊNH KỸ THUẬT KẾT CẤU DẦM (TCVN 5574:2018 — μ_min = 0.10%, μ_hợp_lý = 0.60%÷2.00%, μ_max = 2.50%):");
		foreach (BeamGroupModel item in list_0)
		{
			if (item == null)
			{
				continue;
			}
			bool flag;
			string value = ((!(flag = GEMCMQSOk7n(item))) ? "Dầm phụ" : "Dầm chính");
			double num = ((item.BeamWidth <= 0.0) ? 220.0 : item.BeamWidth);
			double num2 = ((item.BeamHeight <= 0.0) ? 400.0 : item.BeamHeight);
			double num3 = Math.Max(35.0, item.Cover + 18.0);
			double num4 = Math.Max(100.0, num2 - num3);
			double num5 = ((item.Spans != null && item.Spans.Count > 0) ? item.Spans.Max((BeamSpanModel s) => s.Length) : 0.0);
			double value2 = ((num2 <= 0.0) ? 0.0 : (num5 / num2));
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			double num9 = 0.0;
			if (item.RebarSets != null)
			{
				foreach (RebarSetModel rebarSet in item.RebarSets)
				{
					if (rebarSet == null)
					{
						continue;
					}
					double num10 = avfCM6Y6XyZ(rebarSet.Diameter);
					double num11 = (double)rebarSet.Quantity * Math.PI * num10 * num10 / 4.0;
					if (rebarSet.Type != BeamRebarType.TopMain)
					{
						if (rebarSet.Type == BeamRebarType.BottomMain)
						{
							num7 += num11;
						}
					}
					else
					{
						num6 += num11;
					}
				}
				List<double> list = (from r in item.RebarSets
					where r != null && r.Type == BeamRebarType.TopAdd
					group r by r.StartSupportIndex into g
					select g.Sum((RebarSetModel r) =>
					{
						double num16 = avfCM6Y6XyZ(r.Diameter);
						return (double)r.Quantity * Math.PI * num16 * num16 / 4.0;
					})).ToList();
				if (list.Count > 0)
				{
					num8 = list.Max();
				}
				List<double> list2 = (from r in item.RebarSets
					where r != null && r.Type == BeamRebarType.BottomAdd
					group r by r.StartSupportIndex into g
					select g.Sum((RebarSetModel r) =>
					{
						double num16 = avfCM6Y6XyZ(r.Diameter);
						return (double)r.Quantity * Math.PI * num16 * num16 / 4.0;
					})).ToList();
				if (list2.Count > 0)
				{
					num9 = list2.Max();
				}
			}
			double num12 = num6 + num8;
			double num13 = num7 + num9;
			double num14 = ((num * num4 <= 0.0) ? 0.0 : (num12 / (num * num4) * 100.0));
			double num15 = ((num * num4 <= 0.0) ? 0.0 : (num13 / (num * num4) * 100.0));
			string value3;
			if (flag && num5 >= 4500.0 && num14 < 0.65)
			{
				value3 = $"⚠\ufe0f CẢNH BÁO: Nhịp L_max={num5:0}mm (L/h={value2:F1}) nhưng μ_gối={num14:F2}% khá thấp (<0.65%). Khuyến nghị nâng thép chủ hoặc gia cường gối lên 2D18÷2D20.";
			}
			else if (num14 <= 2.5 && num15 <= 2.5)
			{
				value3 = ((num14 >= 0.15 && num15 >= 0.15) ? "✓ Đạt vùng hàm lượng hợp lý TCVN 5574:2018." : "⚠\ufe0f CẢNH BÁO: Hàm lượng thép sát ngưỡng tối thiểu cấu tạo μ_min = 0.10%.");
			}
			else
			{
				value3 = "⚠\ufe0f CẢNH BÁO: Hàm lượng thép vượt ngưỡng khuyến nghị μ_max = 2.50% (nguy cơ phá hoại giòn vùng nén).";
			}
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(91, 11, stringBuilder2);
			handler.AppendLiteral("  • ");
			handler.AppendFormatted(item.Name);
			handler.AppendLiteral(" [");
			handler.AppendFormatted(value);
			handler.AppendLiteral(", ");
			handler.AppendFormatted(num, "0");
			handler.AppendLiteral("x");
			handler.AppendFormatted(num2, "0");
			handler.AppendLiteral("mm, L_max=");
			handler.AppendFormatted(num5, "0");
			handler.AppendLiteral("mm, L/h=");
			handler.AppendFormatted(value2, "F1");
			handler.AppendLiteral("]: ");
			handler.AppendLiteral("A_s,gối = ");
			handler.AppendFormatted(num12 / 100.0, "F2");
			handler.AppendLiteral(" cm² (μ_gối = ");
			handler.AppendFormatted(num14, "F2");
			handler.AppendLiteral("%) | ");
			handler.AppendLiteral("A_s,nhịp = ");
			handler.AppendFormatted(num13 / 100.0, "F2");
			handler.AppendLiteral(" cm² (μ_nhịp = ");
			handler.AppendFormatted(num15, "F2");
			handler.AppendLiteral("%) -> ");
			handler.AppendFormatted(value3);
			stringBuilder2.AppendLine(ref handler);
		}
		return stringBuilder.ToString().Trim();
	}

	internal static void GWbCMXyt2yC(BeamDetailingViewModel beamDetailingViewModel_0, object object_1)
	{
		if (beamDetailingViewModel_0 == null || object_1 == null)
		{
			return;
		}
		try
		{
			McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "SaveGroupConfig", object_1, object_1 == beamDetailingViewModel_0.SelectedGroup);
		}
		catch
		{
		}
	}

	internal static void jq5CM0WvMae(BeamDetailingViewModel beamDetailingViewModel_0)
	{
		if (beamDetailingViewModel_0 != null)
		{
			try
			{
				McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "SyncSelectedGroupToModel");
			}
			catch
			{
			}
			try
			{
				McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "PopulateSupportDisplayList");
			}
			catch
			{
			}
			try
			{
				McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "RefreshRebarList");
			}
			catch
			{
			}
			try
			{
				McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "PopulateBeamListItems");
			}
			catch
			{
			}
			try
			{
				McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "UpdateFloorPlanCanvas", true);
			}
			catch
			{
			}
			try
			{
				McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "UpdateCanvas");
			}
			catch
			{
			}
			try
			{
				McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "MarkShopDrawingDirtyAndRefreshIfVisible");
			}
			catch
			{
			}
			try
			{
				beamDetailingViewModel_0.FitViewRequested?.Invoke();
			}
			catch
			{
			}
			McpUiAutomationHelper.J7iClrhDxfR();
		}
	}

	internal static string AxCCM2ZqFvY(Window window_0, object object_1, string string_0)
	{
		if (window_0 == null)
		{
			return null;
		}
		McpUiAutomationHelper.J7iClrhDxfR();
		return McpUiAutomationHelper.LVRCl8WY4qv(window_0, null, string_0);
	}

	internal static int HASCMf9MLqk(Document document_0, IEnumerable<BeamGroupModel> ienumerable_0)
	{
		if (document_0 == null || ienumerable_0 == null)
		{
			return 0;
		}
		HashSet<long> hashSet = new HashSet<long>();
		foreach (BeamGroupModel item in ienumerable_0)
		{
			if (item == null)
			{
				continue;
			}
			HashSet<long> hashSet2 = new HashSet<long>();
			if (item.HostElement != null)
			{
				hashSet2.Add(item.HostElement.Id.bqynAg4Pog4());
			}
			if (item.BeamElementIds != null)
			{
				foreach (ElementId beamElementId in item.BeamElementIds)
				{
					if (beamElementId != null)
					{
						hashSet2.Add(beamElementId.bqynAg4Pog4());
					}
				}
			}
			if (item.Spans != null)
			{
				foreach (BeamSpanModel span in item.Spans)
				{
					if (span?.BeamElement != null)
					{
						hashSet2.Add(span.BeamElement.Id.bqynAg4Pog4());
					}
				}
			}
			foreach (long item2 in hashSet2)
			{
				if (!(document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(item2)) is FamilyInstance { IsValidObject: not false } familyInstance))
				{
					continue;
				}
				try
				{
					RebarHostData rebarHostData = RebarHostData.GetRebarHostData(familyInstance);
					if (rebarHostData == null)
					{
						continue;
					}
					foreach (Rebar item3 in rebarHostData.GetRebarsInHost())
					{
						if (item3 != null)
						{
							hashSet.Add(item3.Id.bqynAg4Pog4());
						}
					}
				}
				catch
				{
				}
			}
		}
		return hashSet.Count;
	}

	private static string p7cCMI8LEym(BeamGroupModel beamGroupModel_0)
	{
		if (beamGroupModel_0?.RebarSets == null || beamGroupModel_0.RebarSets.Count == 0)
		{
			return "Chưa bố trí";
		}
		List<string> list = (from r in beamGroupModel_0.RebarSets
			where r != null && r.Type == BeamRebarType.TopMain
			orderby r.LayerIndex
			select $"{r.Quantity}{r.Diameter}(L{r.LayerIndex})").Distinct().ToList();
		List<string> list2 = (from r in beamGroupModel_0.RebarSets
			where r != null && r.Type == BeamRebarType.BottomMain
			orderby r.LayerIndex
			select $"{r.Quantity}{r.Diameter}(L{r.LayerIndex})").Distinct().ToList();
		List<string> list3 = (from r in beamGroupModel_0.RebarSets
			where r != null && r.Type == BeamRebarType.TopAdd
			orderby r.StartSupportIndex, r.LayerIndex
			select $"G{r.StartSupportIndex + 1}:{r.Quantity}{r.Diameter}(L{r.LayerIndex})").ToList();
		List<string> list4 = (from r in beamGroupModel_0.RebarSets
			where r != null && r.Type == BeamRebarType.BottomAdd
			orderby r.StartSupportIndex, r.LayerIndex
			select $"N{r.StartSupportIndex + 1}:{r.Quantity}{r.Diameter}(L{r.LayerIndex})").ToList();
		List<RebarSetModel> list5 = beamGroupModel_0.RebarSets.Where((RebarSetModel r) => r != null && r.Type == BeamRebarType.SideBar).ToList();
		RebarSetModel rebarSetModel = beamGroupModel_0.RebarSets.FirstOrDefault((RebarSetModel r) => r != null && r.Type == BeamRebarType.Stirrup);
		string text;
		if (rebarSetModel != null)
		{
			text = ((rebarSetModel.StirrupDist == StirrupDistributionType.Uniform) ? $"{rebarSetModel.Diameter}a{rebarSetModel.SpacingSupport:0}" : $"{rebarSetModel.Diameter}a{rebarSetModel.SpacingSupport:0}/{rebarSetModel.SpacingCenter:0}");
		}
		else
		{
			text = "-";
		}
		List<string> list6 = new List<string>();
		if (list.Count > 0)
		{
			list6.Add("Trên " + string.Join("+", list));
		}
		if (list2.Count > 0)
		{
			list6.Add("Dưới " + string.Join("+", list2));
		}
		if (list3.Count > 0)
		{
			list6.Add("GC gối [" + string.Join(", ", list3) + "]");
		}
		if (list4.Count > 0)
		{
			list6.Add("GC nhịp [" + string.Join(", ", list4) + "]");
		}
		list6.Add("Đai " + text);
		if (list5.Count > 0)
		{
			int num = list5.Max((RebarSetModel x) => x.LayerIndex);
			list6.Add($"Thép giá {num * 2}{list5[0].Diameter}");
		}
		if (beamGroupModel_0.StructuralStirrupList != null && beamGroupModel_0.StructuralStirrupList.Any((BeamStructuralStirrupModel x) =>
		{
			if (x == null)
			{
				return false;
			}
			return !string.IsNullOrWhiteSpace(x.VerticalIndicesString) || !string.IsNullOrWhiteSpace(x.HorizontalIndicesString);
		}))
		{
			BeamStructuralStirrupModel beamStructuralStirrupModel = beamGroupModel_0.StructuralStirrupList.First((BeamStructuralStirrupModel x) => x != null && (!string.IsNullOrWhiteSpace(x.VerticalIndicesString) || !string.IsNullOrWhiteSpace(x.HorizontalIndicesString)));
			list6.Add($"Đai CT ({((!beamStructuralStirrupModel.UseClosedStirrup) ? "Đai C" : "Lồng kín")} {beamStructuralStirrupModel.VerticalIndicesString})");
		}
		return string.Join(" | ", list6);
	}

	private static string sueCMyv1QoO(BeamGroupModel beamGroupModel_0)
	{
		if (beamGroupModel_0?.Spans == null || beamGroupModel_0.Spans.Count == 0)
		{
			return "-";
		}
		List<string> list = new List<string>();
		for (int i = 0; i <= beamGroupModel_0.Spans.Count; i++)
		{
			BeamDetailSupportType beamDetailSupportType;
			double a;
			if (i == 0)
			{
				beamDetailSupportType = beamGroupModel_0.Spans[0].LeftSupportType;
				a = beamGroupModel_0.Spans[0].LeftSupportWidth;
			}
			else
			{
				beamDetailSupportType = beamGroupModel_0.Spans[i - 1].RightSupportType;
				a = ((i >= beamGroupModel_0.Spans.Count) ? beamGroupModel_0.Spans[i - 1].RightSupportWidth : Math.Max(beamGroupModel_0.Spans[i - 1].RightSupportWidth, beamGroupModel_0.Spans[i].LeftSupportWidth));
			}
			string value = beamDetailSupportType switch
			{
				BeamDetailSupportType.Beam => "Dầm", 
				BeamDetailSupportType.Wall => "Vách", 
				BeamDetailSupportType.Cantilever => "Consol", 
				_ => "Cột", 
			};
			list.Add($"G{i + 1}({value} {Math.Round(a):0})");
		}
		return string.Join(", ", list);
	}

	private static JObject IctCMSph5Ma(BeamDetailingViewModel beamDetailingViewModel_0, BeamGroupModel beamGroupModel_0)
	{
		bool flag = GEMCMQSOk7n(beamGroupModel_0);
		double num = ((beamGroupModel_0.Spans != null && beamGroupModel_0.Spans.Count > 0) ? beamGroupModel_0.Spans.Max((BeamSpanModel s) => s.Length) : 0.0);
		double num2 = ((beamGroupModel_0.BeamHeight <= 0.0) ? 0.0 : Math.Round(num / beamGroupModel_0.BeamHeight, 1));
		JObject jObject = new JObject
		{
			["index"] = beamGroupModel_0.Index,
			["mark"] = beamGroupModel_0.Name ?? "",
			["level"] = beamGroupModel_0.LevelName ?? "",
			["direction"] = beamGroupModel_0.Direction ?? "",
			["structural_role"] = ((!flag) ? "secondary" : "primary"),
			["is_primary_beam"] = flag,
			["width_mm"] = Math.Round(beamGroupModel_0.BeamWidth),
			["height_mm"] = Math.Round(beamGroupModel_0.BeamHeight),
			["max_span_mm"] = Math.Round(num),
			["max_span_over_h"] = num2,
			["cover_mm"] = beamGroupModel_0.Cover,
			["detail_mode"] = beamGroupModel_0.ShopDetailMode.ToString(),
			["detail_mode_label"] = beamGroupModel_0.ShopDetailModeShortText,
			["support_summary"] = beamGroupModel_0.SupportSummaryText,
			["span_count"] = beamGroupModel_0.Spans?.Count ?? 0,
			["secondary_beam_count"] = beamGroupModel_0.SecondaryBeams?.Count ?? 0,
			["rebar_summary"] = p7cCMI8LEym(beamGroupModel_0)
		};
		JArray jArray = new JArray();
		if (beamGroupModel_0.Spans != null)
		{
			for (int num3 = 0; num3 < beamGroupModel_0.Spans.Count; num3++)
			{
				BeamSpanModel beamSpanModel = beamGroupModel_0.Spans[num3];
				if (beamSpanModel != null)
				{
					jArray.Add(new JObject
					{
						["span_number"] = num3 + 1,
						["mark"] = beamSpanModel.Mark ?? "",
						["element_id"] = ((beamSpanModel.BeamElement != null) ? beamSpanModel.BeamElement.Id.bqynAg4Pog4() : 0),
						["width_mm"] = Math.Round(beamSpanModel.Width),
						["height_mm"] = Math.Round(beamSpanModel.Height),
						["length_mm"] = Math.Round(beamSpanModel.Length),
						["clear_length_mm"] = Math.Round(Math.Max(0.0, beamSpanModel.Length - 0.5 * beamSpanModel.LeftSupportWidth - 0.5 * beamSpanModel.RightSupportWidth)),
						["left_support_type"] = beamSpanModel.LeftSupportType.ToString(),
						["left_support_width_mm"] = Math.Round(beamSpanModel.LeftSupportWidth),
						["right_support_type"] = beamSpanModel.RightSupportType.ToString(),
						["right_support_width_mm"] = Math.Round(beamSpanModel.RightSupportWidth)
					});
				}
			}
		}
		jObject["spans"] = jArray;
		JArray jArray2 = new JArray();
		if (beamGroupModel_0.SecondaryBeams != null)
		{
			List<SecondaryBeamInfo> list = beamGroupModel_0.SecondaryBeams.OrderBy((SecondaryBeamInfo x) => x.CenterParam).ToList();
			for (int num4 = 0; num4 < list.Count; num4++)
			{
				SecondaryBeamInfo secondaryBeamInfo = list[num4];
				jArray2.Add(new JObject
				{
					["dp_number"] = num4 + 1,
					["mark"] = secondaryBeamInfo.Mark ?? "",
					["width_mm"] = Math.Round(secondaryBeamInfo.Width),
					["height_mm"] = Math.Round(secondaryBeamInfo.Height),
					["distance_from_start_mm"] = Math.Round(secondaryBeamInfo.CenterParam * 304.8)
				});
			}
		}
		jObject["secondary_beams"] = jArray2;
		JArray jArray3 = new JArray();
		if (beamGroupModel_0.RebarSets != null)
		{
			for (int num5 = 0; num5 < beamGroupModel_0.RebarSets.Count; num5++)
			{
				RebarSetModel rebarSetModel = beamGroupModel_0.RebarSets[num5];
				if (rebarSetModel != null)
				{
					JObject jObject2 = new JObject
					{
						["rebar_index"] = num5,
						["rebar_number"] = num5 + 1,
						["name"] = rebarSetModel.Name ?? "",
						["type"] = rebarSetModel.Type.ToString(),
						["layer_index"] = rebarSetModel.LayerIndex,
						["quantity"] = rebarSetModel.Quantity,
						["diameter"] = rebarSetModel.Diameter ?? "",
						["placement_mode"] = rebarSetModel.PlacementMode.ToString(),
						["start_support"] = rebarSetModel.StartSupportIndex + 1,
						["end_support"] = rebarSetModel.EndSupportIndex + 1
					};
					if (rebarSetModel.PlacementMode == RebarPlacementMode.BySpan || rebarSetModel.Type == BeamRebarType.BottomAdd || rebarSetModel.Type == BeamRebarType.Stirrup)
					{
						jObject2["span_index"] = rebarSetModel.StartSupportIndex + 1;
						jObject2["end_span_index"] = Math.Max(rebarSetModel.StartSupportIndex + 1, rebarSetModel.EndSupportIndex);
					}
					if (rebarSetModel.Type == BeamRebarType.Stirrup)
					{
						jObject2["stirrup_dist"] = rebarSetModel.StirrupDist.ToString();
						jObject2["spacing_support_mm"] = Math.Round(rebarSetModel.SpacingSupport);
						jObject2["spacing_center_mm"] = Math.Round(rebarSetModel.SpacingCenter);
					}
					else
					{
						jObject2["layer2_mode"] = rebarSetModel.LayerDistributionMode.ToString();
						jObject2["custom_cols"] = rebarSetModel.CustomColumnIndices ?? "";
						jObject2["section_index"] = rebarSetModel.SectionIndex ?? "";
						jObject2["is_auto_anchor"] = rebarSetModel.IsAutoAnchor;
						jObject2["anchor_left_mm"] = Math.Round(rebarSetModel.AnchorLeft);
						jObject2["anchor_right_mm"] = Math.Round(rebarSetModel.AnchorRight);
						jObject2["hook_left_mm"] = Math.Round(rebarSetModel.AnchorXLeft);
						jObject2["hook_right_mm"] = Math.Round(rebarSetModel.AnchorXRight);
						jObject2["split_side"] = rebarSetModel.SplitSide.ToString();
					}
					jArray3.Add(jObject2);
				}
			}
		}
		jObject["rebar_sets"] = jArray3;
		JArray jArray4 = new JArray();
		if (beamGroupModel_0.StructuralStirrupList != null)
		{
			foreach (BeamStructuralStirrupModel structuralStirrup in beamGroupModel_0.StructuralStirrupList)
			{
				if (structuralStirrup != null)
				{
					jArray4.Add(new JObject
					{
						["span_number"] = structuralStirrup.SpanIndex + 1,
						["dia"] = structuralStirrup.Diameter ?? "D8",
						["use_closed"] = structuralStirrup.UseClosedStirrup,
						["vertical_indices"] = structuralStirrup.VerticalIndicesString ?? "",
						["horizontal_indices"] = structuralStirrup.HorizontalIndicesString ?? "",
						["h_dia"] = structuralStirrup.HDiameter ?? "D8",
						["h_spacing_mm"] = Math.Round(structuralStirrup.HSpacing),
						["spacing_support_mm"] = Math.Round(structuralStirrup.SpacingSupport),
						["spacing_center_mm"] = Math.Round(structuralStirrup.SpacingCenter)
					});
				}
			}
		}
		jObject["structural_stirrups"] = jArray4;
		if (beamDetailingViewModel_0 != null)
		{
			jObject["general_settings"] = new JObject
			{
				["cover_mm"] = beamDetailingViewModel_0.ConcreteCover,
				["layer_spacing_mm"] = beamDetailingViewModel_0.LayerSpacing,
				["top_anchor_mult"] = beamDetailingViewModel_0.TopAnchorMultiplier,
				["bot_anchor_mult"] = beamDetailingViewModel_0.BottomAnchorMultiplier,
				["support_divisor"] = beamDetailingViewModel_0.SupportReinforcementDivisor,
				["midspan_divisor"] = beamDetailingViewModel_0.MidspanReinforcementDivisor,
				["enable_hanger_stirrups"] = beamDetailingViewModel_0.EnableHangerStirrups,
				["hanger_count"] = beamDetailingViewModel_0.HangerStirrupCount,
				["hanger_spacing_mm"] = beamDetailingViewModel_0.HangerStirrupSpacing,
				["enable_diagonal_bars"] = beamDetailingViewModel_0.EnableDiagonalBars,
				["sidebar_layers"] = beamDetailingViewModel_0.SideBarLayers,
				["sidebar_dia_mm"] = beamDetailingViewModel_0.SideBarDiameter
			};
		}
		return jObject;
	}

	private static void wQoCMW0xsPo(BeamDetailingViewModel beamDetailingViewModel_0, BeamGroupModel beamGroupModel_0, object object_1, int? nullable_0, int? nullable_1, string string_0)
	{
		if (beamGroupModel_0?.RebarSets == null)
		{
			return;
		}
		bool flag = ((JObject)object_1)?["top_layer2_mode"] != null;
		object string_1;
		if (object_1 != null)
		{
			JToken? jToken = ((JObject)object_1)["top_layer2_mode"];
			string_1 = ((jToken == null) ? null : jToken.Value<string>());
		}
		else
		{
			string_1 = null;
		}
		LayerBarDistributionMode layerDistributionMode = UpSCMoeoLun((string)string_1);
		object obj;
		if (object_1 != null)
		{
			JToken? jToken2 = ((JObject)object_1)["top_layer2_custom_cols"];
			obj = ((jToken2 == null) ? null : jToken2.Value<string>());
		}
		else
		{
			obj = null;
		}
		string text = (string)obj;
		bool flag2 = ((JObject)object_1)?["bot_layer2_mode"] != null;
		object string_2;
		if (object_1 != null)
		{
			JToken? jToken3 = ((JObject)object_1)["bot_layer2_mode"];
			string_2 = ((jToken3 == null) ? null : jToken3.Value<string>());
		}
		else
		{
			string_2 = null;
		}
		LayerBarDistributionMode layerDistributionMode2 = UpSCMoeoLun((string)string_2);
		object obj2;
		if (object_1 != null)
		{
			JToken? jToken4 = ((JObject)object_1)["bot_layer2_custom_cols"];
			obj2 = ((jToken4 == null) ? null : jToken4.Value<string>());
		}
		else
		{
			obj2 = null;
		}
		string text2 = (string)obj2;
		foreach (RebarSetModel rebarSet in beamGroupModel_0.RebarSets)
		{
			if (rebarSet == null)
			{
				continue;
			}
			if (rebarSet.Type != BeamRebarType.TopAdd || !nullable_0.HasValue)
			{
				if (rebarSet.Type == BeamRebarType.BottomAdd && nullable_1.HasValue)
				{
					rebarSet.LayerIndex = Math.Max(1, nullable_1.Value);
				}
			}
			else
			{
				rebarSet.LayerIndex = Math.Max(1, nullable_0.Value);
			}
			bool num = rebarSet.Type == BeamRebarType.TopMain || rebarSet.Type == BeamRebarType.TopAdd;
			bool flag3 = rebarSet.Type == BeamRebarType.BottomMain || rebarSet.Type == BeamRebarType.BottomAdd;
			if (!num || rebarSet.LayerIndex < 2)
			{
				if (flag3 && rebarSet.LayerIndex >= 2)
				{
					if (flag2)
					{
						rebarSet.LayerDistributionMode = layerDistributionMode2;
					}
					if (text2 != null)
					{
						rebarSet.CustomColumnIndices = text2;
					}
				}
			}
			else
			{
				if (flag)
				{
					rebarSet.LayerDistributionMode = layerDistributionMode;
				}
				if (text != null)
				{
					rebarSet.CustomColumnIndices = text;
				}
			}
			rebarSet.UpdateName();
			rebarSet.NotifyLayerDistributionChanged();
		}
		if (((JObject)object_1)?["sidebar_layers"] != null)
		{
			beamDetailingViewModel_0.SideBarLayers = Math.Max(0, Math.Min(5, ((JToken)object_1).Value<int>((object)"sidebar_layers")));
			if (beamDetailingViewModel_0.SideBarLayers > 0)
			{
				beamDetailingViewModel_0.ApplySideBarCommand?.Execute(null);
			}
			else
			{
				beamDetailingViewModel_0.ClearSideBarCommand?.Execute(null);
			}
			McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "EnsureSectionSideBarsForSpan", 0);
		}
		if (!string.IsNullOrEmpty(string_0))
		{
			ntkCMhdeDN7(beamDetailingViewModel_0, beamGroupModel_0);
			switch (string_0)
			{
			case "clear":
			case "none":
				beamDetailingViewModel_0.SectionClearStirrupCommand?.Execute(null);
				break;
			case "auto_c":
			case "auto_closed":
				McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "ApplySectionAutoStirrupPreset", string_0 == "auto_closed");
				break;
			}
		}
		McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "RecalculateAnchorsForGroup", beamGroupModel_0);
	}

	private static void bEmCM8A7NEu(object object_1, BeamGroupModel beamGroupModel_0, double double_0)
	{
		if (beamGroupModel_0?.RebarSets == null || beamGroupModel_0.Spans == null || beamGroupModel_0.Spans.Count == 0 || !(double_0 > 100.0))
		{
			return;
		}
		int count = beamGroupModel_0.Spans.Count;
		bool flag = false;
		for (int num = beamGroupModel_0.RebarSets.Count - 1; num >= 0; num--)
		{
			RebarSetModel rebarSetModel = beamGroupModel_0.RebarSets[num];
			if (rebarSetModel != null)
			{
				if (rebarSetModel.Type != BeamRebarType.BottomAdd)
				{
					if (rebarSetModel.Type == BeamRebarType.TopAdd)
					{
						int startSupportIndex = rebarSetModel.StartSupportIndex;
						BeamSpanModel beamSpanModel = ((startSupportIndex > 0 && startSupportIndex - 1 < count) ? beamGroupModel_0.Spans[startSupportIndex - 1] : null);
						BeamSpanModel beamSpanModel2 = ((startSupportIndex >= 0 && startSupportIndex < count) ? beamGroupModel_0.Spans[startSupportIndex] : null);
						bool num2 = beamSpanModel != null && beamSpanModel.Length >= double_0;
						bool flag2 = beamSpanModel2 != null && beamSpanModel2.Length >= double_0;
						if (!num2 && !flag2)
						{
							beamGroupModel_0.RebarSets.RemoveAt(num);
							flag = true;
						}
					}
				}
				else
				{
					int index = Math.Max(0, Math.Min(count - 1, rebarSetModel.StartSupportIndex));
					if (beamGroupModel_0.Spans[index] != null && beamGroupModel_0.Spans[index].Length < double_0)
					{
						beamGroupModel_0.RebarSets.RemoveAt(num);
						flag = true;
					}
				}
			}
		}
		if (flag && object_1 != null)
		{
			McpUiAutomationHelper.P3SCl2S5AqM(object_1, typeof(BeamDetailingViewModel), "RecalculateAnchorsForGroup", beamGroupModel_0);
		}
	}

	private static void wL9CM5Wr2pq(BeamDetailingViewModel beamDetailingViewModel_0, BeamGroupModel beamGroupModel_0, IEnumerable ienumerable_0)
	{
		if (beamGroupModel_0?.RebarSets == null || ienumerable_0 == null)
		{
			return;
		}
		int num = beamGroupModel_0.Spans?.Count ?? 1;
		int int_ = num;
		foreach (JObject item in ienumerable_0.OfType<JObject>())
		{
			string text = (item.Value<string>("op") ?? "update").Trim().ToLowerInvariant();
			if (!(text == "add") && !(text == "create"))
			{
				List<RebarSetModel> list = new List<RebarSetModel>();
				JToken? jToken = item["rebar_index"];
				int? num2 = ((jToken != null) ? jToken.Value<int?>() : ((int?)null));
				JToken? jToken2 = item["rebar_number"];
				int? num3 = ((jToken2 != null) ? jToken2.Value<int?>() : ((int?)null));
				if (!num2.HasValue || num2.Value < 0 || num2.Value >= beamGroupModel_0.RebarSets.Count)
				{
					if (!num3.HasValue || num3.Value < 1 || num3.Value > beamGroupModel_0.RebarSets.Count)
					{
						string text2 = item.Value<string>("type");
						JToken? jToken3 = item["from_layer"];
						int? num4 = ((jToken3 != null) ? jToken3.Value<int?>() : ((int?)null));
						JToken? jToken4 = item["support_index"];
						int? num5 = ((jToken4 == null) ? ((int?)null) : jToken4.Value<int?>());
						JToken? jToken5 = item["span_index"];
						int? num6 = ((jToken5 != null) ? jToken5.Value<int?>() : ((int?)null));
						foreach (RebarSetModel rebarSet in beamGroupModel_0.RebarSets)
						{
							if (rebarSet != null && (string.IsNullOrWhiteSpace(text2) || rebarSet.Type == z4vCM7qfidT(text2)) && (!num4.HasValue || rebarSet.LayerIndex == num4.Value) && (!num5.HasValue || rebarSet.StartSupportIndex == num5.Value - 1) && (!num6.HasValue || rebarSet.StartSupportIndex == num6.Value - 1))
							{
								list.Add(rebarSet);
							}
						}
					}
					else
					{
						list.Add(beamGroupModel_0.RebarSets[num3.Value - 1]);
					}
				}
				else
				{
					list.Add(beamGroupModel_0.RebarSets[num2.Value]);
				}
				if (text == "delete" || text == "remove")
				{
					foreach (RebarSetModel item2 in list)
					{
						beamGroupModel_0.RebarSets.Remove(item2);
					}
					continue;
				}
				foreach (RebarSetModel item3 in list)
				{
					ysbCMuFm8ho(beamDetailingViewModel_0, beamGroupModel_0, item3, item, int_, num);
				}
				continue;
			}
			BeamRebarType type = z4vCM7qfidT(item.Value<string>("type") ?? "TopAdd");
			JToken? jToken6 = item["layer_index"];
			int val;
			if (jToken6 == null)
			{
				JToken? jToken7 = item["layer"];
				val = ((jToken7 == null) ? 1 : jToken7.Value<int>());
			}
			else
			{
				val = jToken6.Value<int>();
			}
			int num7 = Math.Max(1, val);
			string text3 = item.Value<string>("spec");
			if (text3 == null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 2);
				JToken? jToken8 = item["quantity"];
				defaultInterpolatedStringHandler.AppendFormatted((jToken8 != null) ? jToken8.Value<int>() : 2);
				defaultInterpolatedStringHandler.AppendFormatted(item.Value<string>("diameter") ?? "D18");
				text3 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx vaEAerP4tslDMT3ybVHx = McpUiAutomationHelper.AmDCl5nVUZp(text3, beamDetailingViewModel_0.BarDiameters, num7).FirstOrDefault();
			if (vaEAerP4tslDMT3ybVHx == null)
			{
				vaEAerP4tslDMT3ybVHx = new McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx
				{
					LayerIndex = num7
				};
				McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx vaEAerP4tslDMT3ybVHx2 = vaEAerP4tslDMT3ybVHx;
				JToken? jToken9 = item["quantity"];
				vaEAerP4tslDMT3ybVHx2.Quantity = ((jToken9 != null) ? jToken9.Value<int>() : 2);
				vaEAerP4tslDMT3ybVHx.DiameterStr = item.Value<string>("diameter") ?? "D18";
			}
			McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx vaEAerP4tslDMT3ybVHx3 = vaEAerP4tslDMT3ybVHx;
			RebarSetModel rebarSetModel = new RebarSetModel
			{
				Type = type,
				LayerIndex = vaEAerP4tslDMT3ybVHx3.LayerIndex
			};
			JToken? jToken10 = item["quantity"];
			rebarSetModel.Quantity = ((jToken10 != null) ? jToken10.Value<int>() : vaEAerP4tslDMT3ybVHx3.Quantity);
			rebarSetModel.Diameter = (string.IsNullOrWhiteSpace(item.Value<string>("diameter")) ? vaEAerP4tslDMT3ybVHx3.DiameterStr : item.Value<string>("diameter"));
			RebarSetModel rebarSetModel2 = rebarSetModel;
			ysbCMuFm8ho(beamDetailingViewModel_0, beamGroupModel_0, rebarSetModel2, item, int_, num);
			beamGroupModel_0.RebarSets.Add(rebarSetModel2);
		}
	}

	private static void ysbCMuFm8ho(BeamDetailingViewModel beamDetailingViewModel_0, object object_1, RebarSetModel rebarSetModel_0, object object_2, int int_0, int int_1)
	{
		if (rebarSetModel_0 == null || object_2 == null)
		{
			return;
		}
		if (!string.IsNullOrWhiteSpace(((JToken)object_2).Value<string>((object)"spec")))
		{
			JToken? jToken = ((JObject)object_2)["layer_index"];
			int num;
			if (jToken == null)
			{
				JToken? jToken2 = ((JObject)object_2)["layer"];
				num = ((jToken2 != null) ? jToken2.Value<int>() : rebarSetModel_0.LayerIndex);
			}
			else
			{
				num = jToken.Value<int>();
			}
			int int_2 = num;
			if (rebarSetModel_0.Type != BeamRebarType.Stirrup)
			{
				McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx vaEAerP4tslDMT3ybVHx = McpUiAutomationHelper.AmDCl5nVUZp(((JToken)object_2).Value<string>((object)"spec"), beamDetailingViewModel_0.BarDiameters, int_2).FirstOrDefault();
				if (vaEAerP4tslDMT3ybVHx != null)
				{
					rebarSetModel_0.Quantity = vaEAerP4tslDMT3ybVHx.Quantity;
					rebarSetModel_0.Diameter = vaEAerP4tslDMT3ybVHx.DiameterStr;
					rebarSetModel_0.LayerIndex = vaEAerP4tslDMT3ybVHx.LayerIndex;
				}
			}
			else
			{
				McpUiAutomationHelper.NPp0wUPoHKs6w2uTPBXE nPp0wUPoHKs6w2uTPBXE = McpUiAutomationHelper.ebTCl1n93IP(((JToken)object_2).Value<string>((object)"spec"), beamDetailingViewModel_0.BarDiameters);
				rebarSetModel_0.Diameter = nPp0wUPoHKs6w2uTPBXE.DiameterStr;
				rebarSetModel_0.SpacingSupport = nPp0wUPoHKs6w2uTPBXE.SpacingSupport;
				rebarSetModel_0.SpacingCenter = nPp0wUPoHKs6w2uTPBXE.SpacingCenter;
				rebarSetModel_0.StirrupDist = ((!nPp0wUPoHKs6w2uTPBXE.IsUniform) ? StirrupDistributionType.Files3Zone : StirrupDistributionType.Uniform);
			}
		}
		if (((JObject)object_2)["layer_index"] != null || ((JObject)object_2)["layer"] != null)
		{
			JToken? jToken3 = ((JObject)object_2)["layer_index"];
			rebarSetModel_0.LayerIndex = Math.Max(1, (jToken3 == null) ? ((JToken)object_2).Value<int>((object)"layer") : jToken3.Value<int>());
		}
		if (((JObject)object_2)["quantity"] != null)
		{
			rebarSetModel_0.Quantity = Math.Max(1, ((JToken)object_2).Value<int>((object)"quantity"));
		}
		if (!string.IsNullOrWhiteSpace(((JToken)object_2).Value<string>((object)"diameter")))
		{
			string s0SPkRVpMT2 = ((JToken)object_2).Value<string>((object)"diameter").Trim();
			if (beamDetailingViewModel_0?.BarDiameters == null || !beamDetailingViewModel_0.BarDiameters.Any((string x) => string.Equals(x, s0SPkRVpMT2, StringComparison.OrdinalIgnoreCase)))
			{
				s0SPkRVpMT2 = s0SPkRVpMT2.ToUpperInvariant();
				if (!s0SPkRVpMT2.StartsWith("D", StringComparison.Ordinal))
				{
					s0SPkRVpMT2 = "D" + s0SPkRVpMT2.TrimStart('T', 'Φ', 'Ø');
				}
				rebarSetModel_0.Diameter = s0SPkRVpMT2;
			}
			else
			{
				rebarSetModel_0.Diameter = beamDetailingViewModel_0.BarDiameters.First((string x) => string.Equals(x, s0SPkRVpMT2, StringComparison.OrdinalIgnoreCase));
			}
		}
		if (!string.IsNullOrWhiteSpace(((JToken)object_2).Value<string>((object)"placement_mode")))
		{
			string text = ((JToken)object_2).Value<string>((object)"placement_mode").Trim();
			rebarSetModel_0.PlacementMode = ((text.IndexOf("span", StringComparison.OrdinalIgnoreCase) >= 0) ? RebarPlacementMode.BySpan : RebarPlacementMode.BySupport);
		}
		if (((JObject)object_2)["support_index"] != null && ((JObject)object_2)["start_support"] == null)
		{
			int endSupportIndex = (rebarSetModel_0.StartSupportIndex = Math.Max(0, Math.Min(int_0, ((JToken)object_2).Value<int>((object)"support_index") - 1)));
			if (rebarSetModel_0.Type == BeamRebarType.TopAdd && ((JObject)object_2)["end_support"] == null)
			{
				rebarSetModel_0.EndSupportIndex = endSupportIndex;
			}
		}
		if (((JObject)object_2)["start_support"] != null)
		{
			rebarSetModel_0.StartSupportIndex = Math.Max(0, Math.Min(int_0, ((JToken)object_2).Value<int>((object)"start_support") - 1));
		}
		if (((JObject)object_2)["end_support"] != null)
		{
			rebarSetModel_0.EndSupportIndex = Math.Max(rebarSetModel_0.StartSupportIndex, Math.Min(int_0, ((JToken)object_2).Value<int>((object)"end_support") - 1));
		}
		if (((JObject)object_2)["span_index"] != null && ((JObject)object_2)["start_support"] == null)
		{
			int num3 = (rebarSetModel_0.StartSupportIndex = Math.Max(0, Math.Min(int_1 - 1, ((JToken)object_2).Value<int>((object)"span_index") - 1)));
			int num5 = ((((JObject)object_2)["end_span_index"] != null) ? Math.Max(num3, Math.Min(int_1 - 1, ((JToken)object_2).Value<int>((object)"end_span_index") - 1)) : num3);
			rebarSetModel_0.EndSupportIndex = num5 + 1;
		}
		if (((JObject)object_2)["end_span_index"] != null)
		{
			int num6 = Math.Max(rebarSetModel_0.StartSupportIndex, Math.Min(int_1 - 1, ((JToken)object_2).Value<int>((object)"end_span_index") - 1));
			rebarSetModel_0.EndSupportIndex = num6 + 1;
		}
		if (!string.IsNullOrWhiteSpace(((JToken)object_2).Value<string>((object)"layer2_mode")))
		{
			rebarSetModel_0.LayerDistributionMode = UpSCMoeoLun(((JToken)object_2).Value<string>((object)"layer2_mode"));
		}
		if (((JObject)object_2)["custom_cols"] != null)
		{
			rebarSetModel_0.CustomColumnIndices = ((JToken)object_2).Value<string>((object)"custom_cols") ?? "";
		}
		if (((JObject)object_2)["section_index"] != null)
		{
			rebarSetModel_0.SectionIndex = ((JToken)object_2).Value<string>((object)"section_index") ?? rebarSetModel_0.SectionIndex;
		}
		if (((JObject)object_2)["is_auto_anchor"] != null)
		{
			rebarSetModel_0.IsAutoAnchor = ((JToken)object_2).Value<bool>((object)"is_auto_anchor");
		}
		if (((JObject)object_2)["anchor_left_mm"] != null)
		{
			rebarSetModel_0.IsAutoAnchor = false;
			rebarSetModel_0.AnchorLeft = ((JToken)object_2).Value<double>((object)"anchor_left_mm");
		}
		if (((JObject)object_2)["anchor_right_mm"] != null)
		{
			rebarSetModel_0.IsAutoAnchor = false;
			rebarSetModel_0.AnchorRight = ((JToken)object_2).Value<double>((object)"anchor_right_mm");
		}
		if (((JObject)object_2)["hook_left_mm"] != null)
		{
			rebarSetModel_0.IsAutoAnchor = false;
			rebarSetModel_0.AnchorXLeft = ((JToken)object_2).Value<double>((object)"hook_left_mm");
		}
		if (((JObject)object_2)["hook_right_mm"] != null)
		{
			rebarSetModel_0.IsAutoAnchor = false;
			rebarSetModel_0.AnchorXRight = ((JToken)object_2).Value<double>((object)"hook_right_mm");
		}
		if (((JObject)object_2)["spacing_support_mm"] != null)
		{
			rebarSetModel_0.SpacingSupport = ((JToken)object_2).Value<double>((object)"spacing_support_mm");
		}
		if (((JObject)object_2)["spacing_center_mm"] != null)
		{
			rebarSetModel_0.SpacingCenter = ((JToken)object_2).Value<double>((object)"spacing_center_mm");
		}
		if (!string.IsNullOrWhiteSpace(((JToken)object_2).Value<string>((object)"stirrup_dist")))
		{
			rebarSetModel_0.StirrupDist = Ns7CMOrnK8o(((JToken)object_2).Value<string>((object)"stirrup_dist"));
		}
		if (!string.IsNullOrWhiteSpace(((JToken)object_2).Value<string>((object)"split_side")))
		{
			rebarSetModel_0.SplitSide = pL4CMqdbhol(((JToken)object_2).Value<string>((object)"split_side"));
		}
		if (((JObject)object_2)["stirrup_width_offset_mm"] != null)
		{
			rebarSetModel_0.StirrupWidthOffset = ((JToken)object_2).Value<double>((object)"stirrup_width_offset_mm");
		}
		if (((JObject)object_2)["expansion_mode"] != null)
		{
			rebarSetModel_0.ExpansionMode = ((JToken)object_2).Value<int>((object)"expansion_mode");
		}
		if (!string.IsNullOrWhiteSpace(((JToken)object_2).Value<string>((object)"shape_type")) && Enum.TryParse<StirrupShapeType>(((JToken)object_2).Value<string>((object)"shape_type"), ignoreCase: true, out var result))
		{
			rebarSetModel_0.ShapeType = result;
		}
		if (!string.IsNullOrWhiteSpace(((JToken)object_2).Value<string>((object)"selected_shape")))
		{
			string XFCPkDClu0e = ((JToken)object_2).Value<string>((object)"selected_shape").Trim();
			rebarSetModel_0.SelectedShape = beamDetailingViewModel_0?.AllRebarShapes?.FirstOrDefault((RebarShape s) => string.Equals(s.Name, XFCPkDClu0e, StringComparison.OrdinalIgnoreCase) || s.Name.IndexOf(XFCPkDClu0e, StringComparison.OrdinalIgnoreCase) >= 0);
		}
		if (((JObject)object_2)["selected_hook_start"] == null)
		{
			goto IL_0364;
		}
		string? text2 = ((JToken)object_2).Value<string>((object)"selected_hook_start");
		object obj;
		if (text2 == null)
		{
			obj = null;
		}
		else
		{
			obj = text2.Trim();
			if (obj != null)
			{
				goto IL_068b;
			}
		}
		obj = "";
		goto IL_068b;
		IL_039b:
		object obj2;
		string IYpPkG57CME = (string)obj2;
		rebarSetModel_0.SelectedHookEnd = ((string.IsNullOrEmpty(IYpPkG57CME) || string.Equals(IYpPkG57CME, "none", StringComparison.OrdinalIgnoreCase)) ? null : beamDetailingViewModel_0?.AllHookTypes?.FirstOrDefault((RebarHookType h) => string.Equals(h.Name, IYpPkG57CME, StringComparison.OrdinalIgnoreCase) || h.Name.IndexOf(IYpPkG57CME, StringComparison.OrdinalIgnoreCase) >= 0));
		goto IL_03d6;
		IL_068b:
		string j2ePkviiUM6 = (string)obj;
		rebarSetModel_0.SelectedHookStart = ((!string.IsNullOrEmpty(j2ePkviiUM6) && !string.Equals(j2ePkviiUM6, "none", StringComparison.OrdinalIgnoreCase)) ? beamDetailingViewModel_0?.AllHookTypes?.FirstOrDefault((RebarHookType h) => string.Equals(h.Name, j2ePkviiUM6, StringComparison.OrdinalIgnoreCase) || h.Name.IndexOf(j2ePkviiUM6, StringComparison.OrdinalIgnoreCase) >= 0) : null);
		goto IL_0364;
		IL_03d6:
		rebarSetModel_0.UpdateName();
		rebarSetModel_0.NotifyLayerDistributionChanged();
		if (rebarSetModel_0.Type == BeamRebarType.Stirrup)
		{
			rebarSetModel_0.NotifyStirrupUpdate();
		}
		return;
		IL_0364:
		if (((JObject)object_2)["selected_hook_end"] != null)
		{
			string? text3 = ((JToken)object_2).Value<string>((object)"selected_hook_end");
			if (text3 != null)
			{
				obj2 = text3.Trim();
				if (obj2 != null)
				{
					goto IL_039b;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
			goto IL_039b;
		}
		goto IL_03d6;
	}

	private static void iH9CM1Zbnv0(object object_1, JToken jtoken_0)
	{
		if (object_1 == null || jtoken_0 == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			["top_col"] = "TopCol",
			["bot_col"] = "BotCol",
			["add_col"] = "AddCol",
			["top_wall"] = "TopWall",
			["bot_wall"] = "BotWall",
			["add_wall"] = "AddWall",
			["top_beam"] = "TopBeam",
			["bot_beam"] = "BotBeam",
			["add_beam"] = "AddBeam",
			["top_found"] = "TopFound",
			["bot_found"] = "BotFound",
			["add_found"] = "AddFound"
		})
		{
			string text = jtoken_0.Value<string>(item.Key);
			if (string.IsNullOrWhiteSpace(text))
			{
				continue;
			}
			string text2 = text.Trim().ToLowerInvariant();
			if (text2.Contains("hook") || text2.Contains("ke") || text2.Contains("bẻ"))
			{
				McpUiAutomationHelper.eZpClSf3RCv(object_1, item.Value + "Hook", true);
			}
			else if (!text2.Contains("straight") && !text2.Contains("thang") && !text2.Contains("thẳng") && !text2.Contains("40d"))
			{
				if (text2.Contains("extend") || text2.Contains("keo") || text2.Contains("kéo"))
				{
					McpUiAutomationHelper.eZpClSf3RCv(object_1, item.Value + "Extend", true);
				}
			}
			else
			{
				McpUiAutomationHelper.eZpClSf3RCv(object_1, item.Value + "Straight", true);
			}
		}
	}

	private static BeamRebarType z4vCM7qfidT(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return BeamRebarType.TopMain;
		}
		string text = string_0.Trim().ToLowerInvariant();
		if (text.Contains("topadd") || text.Contains("top_add") || (text.Contains("top") && text.Contains("add")) || text.Contains("gc goi"))
		{
			return BeamRebarType.TopAdd;
		}
		if (text.Contains("botadd") || text.Contains("bottomadd") || text.Contains("bot_add") || text.Contains("bottom_add") || (text.Contains("bot") && text.Contains("add")) || text.Contains("gc nhip"))
		{
			return BeamRebarType.BottomAdd;
		}
		if (text.Contains("bot") || text.Contains("duoi"))
		{
			return BeamRebarType.BottomMain;
		}
		if (text.Contains("stirrup") || text.Contains("dai"))
		{
			return BeamRebarType.Stirrup;
		}
		if (text.Contains("side") || text.Contains("gia"))
		{
			return BeamRebarType.SideBar;
		}
		return BeamRebarType.TopMain;
	}

	private static StirrupDistributionType Ns7CMOrnK8o(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = string_0.Trim().ToLowerInvariant();
			if (text.Contains("uniform") || text.Contains("deu") || text.Contains("đều"))
			{
				return StirrupDistributionType.Uniform;
			}
			if (text.Contains("two") || text.Contains("2"))
			{
				return StirrupDistributionType.TwoZone;
			}
			if (text.Contains("lap") || text.Contains("noi"))
			{
				return StirrupDistributionType.LapZone;
			}
			if (text.Contains("three"))
			{
				return StirrupDistributionType.ThreeZone;
			}
			return StirrupDistributionType.Files3Zone;
		}
		return StirrupDistributionType.Files3Zone;
	}

	private static RebarSplitSide pL4CMqdbhol(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = string_0.Trim().ToLowerInvariant();
			if (text.Contains("left") || text.Contains("trai"))
			{
				return RebarSplitSide.Left;
			}
			if (text.Contains("right") || text.Contains("phai"))
			{
				return RebarSplitSide.Right;
			}
			return RebarSplitSide.None;
		}
		return RebarSplitSide.None;
	}

	private static List<BeamGroupModel> I5YCMgobEE2(BeamDetailingModel beamDetailingModel_0, string string_0, string string_1)
	{
		HashSet<string> Wn7PkwP2FEC = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { McpUiAutomationHelper.RVuClqNxJEY(string_0) };
		return beamDetailingModel_0.BeamGroups.Where((BeamGroupModel g) => McpUiAutomationHelper.jCuClARhPt6(g, Wn7PkwP2FEC, null, string_1)).ToList();
	}

	private static HashSet<long> JvkCMa79UnZ(object object_1)
	{
		HashSet<long> hashSet = new HashSet<long>();
		if (object_1 is JArray jArray)
		{
			foreach (JToken item in jArray)
			{
				if (long.TryParse(item.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					hashSet.Add(result);
				}
			}
		}
		return hashSet;
	}

	private static HashSet<string> mntCMKsqPn6(object object_1)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (object_1 is JArray jArray)
		{
			foreach (JToken item in jArray)
			{
				string text = McpUiAutomationHelper.RVuClqNxJEY(item.ToString());
				if (!string.IsNullOrEmpty(text))
				{
					hashSet.Add(text);
				}
			}
		}
		return hashSet;
	}

	private static List<int> GoRCMErTj5c(object object_1)
	{
		List<int> list = new List<int>();
		if (object_1 is JArray jArray)
		{
			foreach (JToken item in jArray)
			{
				if (int.TryParse(item.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					list.Add(result);
				}
			}
		}
		return list;
	}

	private static BeamShopDetailMode bFTCM4JxCcd(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return BeamShopDetailMode.McdAndMcn;
		}
		string text = string_0.Trim().ToLowerInvariant();
		if (!text.Contains("mcnonly") && !text.Contains("mcn_only") && !text.Contains("chi mcn") && !text.Contains("chỉ mcn"))
		{
			if (text == "none" || text.Contains("bo qua") || text.Contains("bỏ qua"))
			{
				return BeamShopDetailMode.None;
			}
			return BeamShopDetailMode.McdAndMcn;
		}
		return BeamShopDetailMode.McnOnly;
	}

	private static LayerBarDistributionMode UpSCMoeoLun(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return LayerBarDistributionMode.BunchedSides;
		}
		string text = string_0.Trim().ToLowerInvariant();
		if (!text.Contains("even") && !text.Contains("deu") && !text.Contains("đều"))
		{
			if (text.Contains("custom") || text.Contains("pick"))
			{
				return LayerBarDistributionMode.CustomPick;
			}
			return LayerBarDistributionMode.BunchedSides;
		}
		return LayerBarDistributionMode.EvenColumns;
	}

	internal static bool Qfupq3wKCdWPNR7q8Mmi()
	{
		return Ak1ciOwKL0UEdarNQPIS == null;
	}
}
