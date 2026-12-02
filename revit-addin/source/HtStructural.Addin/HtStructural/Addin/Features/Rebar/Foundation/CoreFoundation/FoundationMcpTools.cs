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
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Rebar.Foundation.Main;
using HtStructural.Addin.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Setup.HtMCP.UI;
using HtStructural.Addin.Features.Rebar.Foundation;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public static class FoundationMcpTools
{
	private struct mju5J6RV6skmJwJgh7v3
	{
		public string Name;

		public bool LKMRVrgqP1T;

		public string? C5sRVXesEWB;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass48_0
	{
		public JObject ojMRnYb7fLt;

		public FoundationSlabDetailingViewModel bfJRnd9yGpa;

		public FoundationBulkRebarViewModel GigRnpZoiS8;

		private static _003C_003Ec__DisplayClass48_0 CHDPJA04D8JQRjgOjUSE;

		internal void Y7lRnqRKyMZ(string key, Action<string, double, int> setter)
		{
			JToken? jToken = ojMRnYb7fLt[key];
			string text = ((jToken == null) ? null : jToken.Value<string>());
			if (!string.IsNullOrWhiteSpace(text) && FoundationWindowMcpTools.VctCm1JaWu3(text, out var string_, out var double_, out var int_))
			{
				setter(GP6CNxQOU0D(bfJRnd9yGpa, string_), double_, int_);
			}
		}

		internal void ym6RngVt23V(string d, double s, int _)
		{
			GigRnpZoiS8.ApplyBottom = true;
			if (!string.IsNullOrEmpty(d))
			{
				GigRnpZoiS8.BottomXDiameter = d;
			}
			if (s > 0.0)
			{
				GigRnpZoiS8.BottomXSpacing = s;
			}
		}

		internal void qseRnaULs5D(string d, double s, int _)
		{
			GigRnpZoiS8.ApplyBottom = true;
			if (!string.IsNullOrEmpty(d))
			{
				GigRnpZoiS8.BottomYDiameter = d;
			}
			if (s > 0.0)
			{
				GigRnpZoiS8.BottomYSpacing = s;
			}
		}

		internal void GLBRnKER68x(string d, double s, int _)
		{
			GigRnpZoiS8.ApplyTop = true;
			if (!string.IsNullOrEmpty(d))
			{
				GigRnpZoiS8.TopXDiameter = d;
			}
			if (s > 0.0)
			{
				GigRnpZoiS8.TopXSpacing = s;
			}
		}

		internal void QmsRnEDAMU5(string d, double s, int _)
		{
			GigRnpZoiS8.ApplyTop = true;
			if (!string.IsNullOrEmpty(d))
			{
				GigRnpZoiS8.TopYDiameter = d;
			}
			if (s > 0.0)
			{
				GigRnpZoiS8.TopYSpacing = s;
			}
		}

		internal void G4JRn42bXoO(string d, double s, int _)
		{
			GigRnpZoiS8.ApplyReinforce = true;
			if (!string.IsNullOrEmpty(d))
			{
				GigRnpZoiS8.ReinforceDiameter = d;
			}
			if (s > 0.0)
			{
				GigRnpZoiS8.ReinforceSpacing = s;
			}
		}

		internal void XRtRnoocPVn(string d, double s, int _)
		{
			GigRnpZoiS8.ApplySideV = true;
			if (!string.IsNullOrEmpty(d))
			{
				GigRnpZoiS8.SideVDiameter = d;
			}
			if (s > 0.0)
			{
				GigRnpZoiS8.SideVSpacing = s;
			}
		}

		internal void s7lRnkP82SJ(string d, double _, int q)
		{
			GigRnpZoiS8.ApplySideH = true;
			if (!string.IsNullOrEmpty(d))
			{
				GigRnpZoiS8.SideHDiameter = d;
			}
			if (q > 0)
			{
				GigRnpZoiS8.SideHQuantity = q;
			}
		}

		internal void kEGRnAPchYa(string d, double s, int _)
		{
			GigRnpZoiS8.ApplyConst = true;
			if (!string.IsNullOrEmpty(d))
			{
				GigRnpZoiS8.ConstDiameter = d;
			}
			if (s > 0.0)
			{
				GigRnpZoiS8.ConstSpacing = s;
			}
		}

		internal void VYYRnFK04By(string d, double s, int _)
		{
			GigRnpZoiS8.ApplyOtherConst = true;
			if (!string.IsNullOrEmpty(d))
			{
				GigRnpZoiS8.OtherConstDiameterX = d;
				GigRnpZoiS8.OtherConstDiameterY = d;
			}
			if (s > 0.0)
			{
				GigRnpZoiS8.OtherConstSpacing = s;
			}
		}

		internal static bool enZ7wT04bA5LXR9WmJR7()
		{
			return CHDPJA04D8JQRjgOjUSE == null;
		}
	}

	private static object UIPAJXwKPa9TFnVcATeO;

	[McpToolAttribute("revit_foundation_v1_introspect", "Tang 2 (Unconstrained Introspection) cho Tool Ve Thep Mong Coc: Doc Lossless JSON day du KHONG cat bot (0% Take(25)) cua FoundationGroups, FoundationList, DetectedPiles, DetectedColumns, DetectedBeams, DetectedGrids, 7 danh sach lop thep (TopRebarList, BottomRebarList, BottomReinforceList, SideHorizontalRebarList, SideVerticalRebarList, ConstructionRebarList, OtherConstructionRebarList), CoreRebarSettings, ShopScheduleRows, AvailableRevitTitleBlocks, AvailableDraftingViewTemplates, BarDiameters, HookTypes, ConfigFolderPath, hoac Schema Reflection (mode='schema'), Revit Catalogs (mode='catalogs'), va cau hinh .mbcfg/.mbtpl (mode='db_layers').", "{\"type\":\"object\",\"properties\":{\"mode\":{\"type\":\"string\",\"description\":\"Che do truy van: 'state' (mac dinh), 'schema' (reflection thuoc tinh va enum), 'catalogs' (duong kinh, hook, khung ten, view template, sheet), 'db_layers' (kiem tra file .mbcfg/.mbtpl va so sanh voi RAM), hoac 'all'\"},\"marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach Mark dai mong can loc, vi du ['M1','M2']. De trong = tra ve tat ca\"},\"foundation_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ElementId dai mong tuy chon\"},\"mark_regex\":{\"type\":\"string\",\"description\":\"Regex loc Mark dai mong\"},\"apply_scope\":{\"type\":\"string\",\"description\":\"'all', 'selected_or_current', 'checked'\"},\"summary_only\":{\"type\":\"boolean\",\"description\":\"Neu true: tra ve tom tat gon cac nhom dai va lop thep (khong gom mang toa do chi tiet), mac dinh false\"},\"open_window\":{\"type\":\"boolean\",\"description\":\"Mo cua so Tool Mong Coc neu chua mo, mac dinh false (chay headless an toan)\"},\"reload_model\":{\"type\":\"boolean\",\"description\":\"Quet lai hinh hoc tu Revit neu true, mac dinh false\"},\"load_saved_configs\":{\"type\":\"boolean\",\"description\":\"Nap file .mbcfg cu neu true, mac dinh false de khong ghi de thiet lap\"},\"include_paths\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Tuy chon loc phan muc can tra ve: 'groups', 'foundations', 'rebar_lists', 'schedule_rows', 'catalogs', 'title_blocks', 'validation'\"},\"offset\":{\"type\":\"integer\",\"description\":\"Vi tri bat dau (mac dinh 0)\"},\"limit\":{\"type\":\"integer\",\"description\":\"Gioi han so nhom tra ve (mac dinh 0 = tra ve 100% khong cat bot)\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG Canvas hien tai neu cua so dang mo, mac dinh false\"},\"capture_target\":{\"type\":\"string\",\"description\":\"Vung chup PNG: 'plan', 'section_x', 'section_y', '3d', 'window'\"}}}", RequiresTransaction = false)]
	public static void eltCjcxX39f(JObject? p, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		FoundationSlabDetailingWindow o9WRVIDaJ09 = null;
		FoundationSlabDetailingViewModel ji7RVfonJ7R = null;
		bool bool_ = false;
		try
		{
			if (uiapplication_0?.ActiveUIDocument == null || document_0 == null)
			{
				mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
				return;
			}
			object obj;
			if (p != null)
			{
				JToken? jToken = p["mode"];
				if (jToken != null)
				{
					obj = jToken.Value<string>();
					if (obj != null)
					{
						goto IL_0336;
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
			obj = "state";
			goto IL_0336;
			IL_0336:
			string IR7RV85hCFo = ((string)obj).Trim().ToLowerInvariant();
			bool? flag;
			if (p != null)
			{
				JToken? jToken2 = p["open_window"];
				flag = ((jToken2 != null) ? new bool?(jToken2.Value<bool>()) : ((bool?)null));
			}
			else
			{
				flag = null;
			}
			bool? flag2 = flag;
			bool valueOrDefault = flag2 == true;
			if (!(IR7RV85hCFo == "schema") || valueOrDefault)
			{
				JObject PiPRVOTFOnk = jmtCjkC49fD(p);
				bool? flag3;
				if (p == null)
				{
					flag3 = null;
				}
				else
				{
					JToken? jToken3 = p["reload_model"];
					flag3 = ((jToken3 != null) ? new bool?(jToken3.Value<bool>()) : ((bool?)null));
				}
				flag2 = flag3;
				bool valueOrDefault2 = flag2 == true;
				bool? flag4;
				if (p != null)
				{
					JToken? jToken4 = p["load_saved_configs"];
					flag4 = ((jToken4 != null) ? new bool?(jToken4.Value<bool>()) : ((bool?)null));
				}
				else
				{
					flag4 = null;
				}
				flag2 = flag4;
				bool hD2RVWe4fEo = flag2 == true;
				bool? flag5;
				if (p == null)
				{
					flag5 = null;
				}
				else
				{
					JToken? jToken5 = p["summary_only"];
					flag5 = ((jToken5 == null) ? ((bool?)null) : new bool?(jToken5.Value<bool>()));
				}
				flag2 = flag5;
				bool pJwRVgX3gtd = flag2 == true;
				if (FoundationWindowMcpTools.iL1Cm5vSH8S(PiPRVOTFOnk, uiapplication_0, document_0, valueOrDefault, valueOrDefault2, hD2RVWe4fEo, out o9WRVIDaJ09, out ji7RVfonJ7R, out List<FoundationGroupModel> yPGRVqUXyx5, out bool_, out string string_))
				{
					if (ji7RVfonJ7R != null)
					{
						HashSet<string> jv4RVaXviob = BiJCND1U2GL(p?["include_paths"]);
						int? num;
						if (p != null)
						{
							JToken? jToken6 = p["offset"];
							num = ((jToken6 != null) ? new int?(jToken6.Value<int>()) : ((int?)null));
						}
						else
						{
							num = null;
						}
						int? num2 = num;
						int n7gRV1OR1IS = Math.Max(0, num2.GetValueOrDefault());
						int? num3;
						if (p != null)
						{
							JToken? jToken7 = p["limit"];
							num3 = ((jToken7 != null) ? new int?(jToken7.Value<int>()) : ((int?)null));
						}
						else
						{
							num3 = null;
						}
						num2 = num3;
						int valueOrDefault3 = num2.GetValueOrDefault();
						int eK5RV7thBdh = ((valueOrDefault3 <= 0) ? int.MaxValue : valueOrDefault3);
						JObject mteRV5b8T5J = null;
						string AflRVu5onOL = "";
						McpUiAutomationHelper.rORCl6dDccV(() =>
						{
							ji7RVfonJ7R.SuppressAutoConfigLoad = !hD2RVWe4fEo;
							if (!(IR7RV85hCFo == "schema"))
							{
								if (!(IR7RV85hCFo == "catalogs"))
								{
									if (IR7RV85hCFo == "db_layers")
									{
										mteRV5b8T5J = DPqCj4oXSZU(ji7RVfonJ7R, n7gRV1OR1IS, eK5RV7thBdh);
										AflRVu5onOL = "Da kiem tra thu muc cau hinh .mbcfg / .mbtpl va doi chieu voi trang thai RAM hien tai.";
									}
									else
									{
										ji7RVfonJ7R.Y7SsuhtKKXb();
										List<FoundationGroupModel> list = fbcCjYncnCt(PiPRVOTFOnk, ji7RVfonJ7R, yPGRVqUXyx5);
										int count = list.Count;
										List<FoundationGroupModel> list2 = list.Skip(n7gRV1OR1IS).Take(eK5RV7thBdh).ToList();
										mteRV5b8T5J = PTZCj87djPi(document_0, ji7RVfonJ7R, o9WRVIDaJ09, list, list2, count, n7gRV1OR1IS, eK5RV7thBdh, pJwRVgX3gtd, jv4RVaXviob);
										if (IR7RV85hCFo == "all")
										{
											mteRV5b8T5J["catalogs"] = N4jCjEp7Nnm(document_0, ji7RVfonJ7R);
											mteRV5b8T5J["db_layers"] = DPqCj4oXSZU(ji7RVfonJ7R, n7gRV1OR1IS, eK5RV7thBdh);
											mteRV5b8T5J["schema"] = uhZCjoUPVq6(ji7RVfonJ7R);
										}
										AflRVu5onOL = $"Da truy van trang thai khong mat mat (Lossless State) cho {list2.Count}/{count} nhom mong (tong {(ji7RVfonJ7R.Model?.FoundationList?.Count).GetValueOrDefault()} dai mong, summary_only={pJwRVgX3gtd}).";
									}
								}
								else
								{
									mteRV5b8T5J = N4jCjEp7Nnm(document_0, ji7RVfonJ7R);
									AflRVu5onOL = $"Da doc danh muc Catalogs Tool Mong Coc ({ji7RVfonJ7R.BarDiameters?.Count ?? 0} duong kinh, {ji7RVfonJ7R.HookTypes?.Count ?? 0} HookType, {ji7RVfonJ7R.AvailableRevitTitleBlocks?.Count ?? 0} khung ten, {ji7RVfonJ7R.AvailableDraftingViewTemplates?.Count ?? 0} ViewTemplate).";
								}
							}
							else
							{
								mteRV5b8T5J = new JObject
								{
									["window_open"] = o9WRVIDaJ09 != null,
									["schema"] = uhZCjoUPVq6(ji7RVfonJ7R)
								};
								AflRVu5onOL = "Da trich xuat Schema Reflection day du cua Tool Ve Thep Mong Coc.";
							}
						});
						bool? flag6;
						if (p != null)
						{
							JToken? jToken8 = p["capture_preview"];
							flag6 = ((jToken8 == null) ? ((bool?)null) : new bool?(jToken8.Value<bool>()));
						}
						else
						{
							flag6 = null;
						}
						flag2 = flag6;
						if (flag2 == true && o9WRVIDaJ09 != null)
						{
							object obj2;
							if (p != null)
							{
								JToken? jToken9 = p["capture_target"];
								obj2 = ((jToken9 != null) ? jToken9.Value<string>() : null);
							}
							else
							{
								obj2 = null;
							}
							string string_2 = (string)obj2;
							string text = FoundationWindowMcpTools.ah5CmuULK9J(o9WRVIDaJ09, ji7RVfonJ7R, string_2);
							if (!string.IsNullOrEmpty(text))
							{
								mcpToolResult_0.Data["preview_image_path"] = text;
								mcpToolResult_0.Data["preview_image"] = text;
								AflRVu5onOL = AflRVu5onOL + "\n[OUTPUT_IMAGE]: " + text;
							}
						}
						mcpToolResult_0.Success = true;
						mcpToolResult_0.Data["mode"] = IR7RV85hCFo;
						if (mteRV5b8T5J != null)
						{
							foreach (JProperty item in mteRV5b8T5J.Properties())
							{
								mcpToolResult_0.Data[item.Name] = item.Value;
							}
						}
						mcpToolResult_0.Data["message"] = AflRVu5onOL;
					}
					else
					{
						mcpToolResult_0.Error = "ViewModel Tool Mong Coc khong hop le.";
					}
				}
				else
				{
					mcpToolResult_0.Error = ((!string.IsNullOrWhiteSpace(string_)) ? string_ : "Khong the khoi tao phien Tool Ve Thep Mong Coc.");
				}
			}
			else
			{
				FoundationSlabDetailingWindow dIrRV4cj9VZ = McpUiAutomationHelper.caEClXO7P4U<FoundationSlabDetailingWindow>();
				FoundationSlabDetailingViewModel liveVm = ((dIrRV4cj9VZ != null) ? McpUiAutomationHelper.TaGClwl7JjL(() => dIrRV4cj9VZ.DataContext as FoundationSlabDetailingViewModel) : null);
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["mode"] = "schema";
				mcpToolResult_0.Data["schema"] = uhZCjoUPVq6(liveVm);
				mcpToolResult_0.Data["message"] = "Da trich xuat Schema Reflection day du cua Tool Ve Thep Mong Coc (ViewModel, DetailModel, Group, FoundationSlab, RebarSet, Reinforce, Construction, OtherConstruction, CoreRebarSettings, QuickLayout, ScheduleRow, TitleBlock).";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_foundation_v1_introspect: " + ex.Message;
		}
		finally
		{
			if (bool_ && ji7RVfonJ7R != null)
			{
				McpUiAutomationHelper.rORCl6dDccV(() =>
				{
					try
					{
						ji7RVfonJ7R.Ulks72b85BH();
					}
					catch
					{
					}
				});
			}
		}
	}

	[McpToolAttribute("revit_foundation_v1_mutate", "Tang 2 (Universal Path & Predicate Mutator, 0% Clamp) cho Tool Ve Thep Mong Coc: Cho phep AI set/update/add/insert/remove/delete/clear/clone BAT KY thuoc tinh hoac danh sach con nao qua roots VM.*, Model.*, Settings.*, Group.*, Foundation.*, Schedule.*, TitleBlock.* va bo loc predicate [Direction==X], [Layer==Bottom && Direction==Y], [Mark==M1]. Sau mutate tu dong dong bo SyncGroupToActiveListsInternal, RecalculateShopDrawingSchedule, UpdateAllCanvas va tra ve canh bao kiem toan TCVN non-blocking (mu_min=0.05%, khoang ho, neo 40d, thanh >11.7m).", "{\"type\":\"object\",\"properties\":{\"marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach Mark dai mong muc tieu (de trong = nhom dang chon hoac toan bo pham vi)\"},\"foundation_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"mark_regex\":{\"type\":\"string\"},\"apply_scope\":{\"type\":\"string\",\"description\":\"'selected_or_current', 'checked', 'all'\"},\"index_base\":{\"type\":\"integer\",\"description\":\"He chi so cho [i] thuan tuy: 0 (mac dinh) hoac 1\"},\"mutations\":{\"type\":\"array\",\"description\":\"Danh sach cac dot bien tuan tu\",\"items\":{\"type\":\"object\",\"properties\":{\"op\":{\"type\":\"string\",\"description\":\"'set' (mac dinh), 'update', 'add', 'insert', 'remove', 'delete', 'clear', 'clone'\"},\"path\":{\"type\":\"string\",\"description\":\"Duong dan va predicate, vd: 'VM.CoverBottom', 'Model.CoverTop', 'Group.BottomRebarList[Direction==X].Diameter', 'Group.TopRebarList[Layer==Top && Direction==Y]', 'Foundation.LeanConcreteThicknessMm', 'Group.CoreRebarSettings.StepTopDevelopmentMultiplier', 'TitleBlock.InnerMinXRatio'\"},\"value\":{\"description\":\"Gia tri moi (so, chuoi, bool, mang hoac object)\"},\"insert_index\":{\"type\":\"integer\",\"description\":\"Vi tri chen 0-based khi op='insert'\"}}}},\"open_window\":{\"type\":\"boolean\",\"description\":\"Mo cua so Modeless neu chua mo, mac dinh true de giu trang thai RAM qua nhieu luot\"},\"load_saved_configs\":{\"type\":\"boolean\",\"description\":\"Nap file .mbcfg cu hay khong, mac dinh false\"},\"save_config\":{\"type\":\"boolean\",\"description\":\"Luu cau hinh .mbcfg sau khi mutate, mac dinh false\"},\"create_3d_rebar\":{\"type\":\"boolean\",\"description\":\"Dung ngay thep 3D Revit sau mutate, mac dinh false\"},\"workflow_step\":{\"type\":\"integer\",\"description\":\"Chuyen buoc giao dien: 1=Bo tri thep, 2=Ban ve 2D, 3=Thong ke\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG Canvas sau khi mutate, mac dinh false\"},\"capture_target\":{\"type\":\"string\",\"description\":\"'plan', 'section_x', 'section_y', '3d', 'window'\"}},\"required\":[\"mutations\"]}", RequiresTransaction = false)]
	public static void j4nCjT1aCwg(JObject? p, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		FoundationSlabDetailingWindow win = null;
		FoundationSlabDetailingViewModel vXsRnn9XZ4v = null;
		bool bool_ = false;
		try
		{
			if (uiapplication_0?.ActiveUIDocument == null || document_0 == null)
			{
				mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
				return;
			}
			JArray YCrRnCJfTry = p?["mutations"] as JArray;
			if (YCrRnCJfTry == null || YCrRnCJfTry.Count == 0)
			{
				mcpToolResult_0.Error = "Vui long truyen mang 'mutations' chua it nhat 1 thao tac bien doi.";
				return;
			}
			JObject oPiRnHqiZv0 = jmtCjkC49fD(p);
			bool? flag;
			if (p != null)
			{
				JToken? jToken = p["open_window"];
				flag = ((jToken != null) ? new bool?(jToken.Value<bool>()) : ((bool?)null));
			}
			else
			{
				flag = null;
			}
			bool bool_2 = flag ?? true;
			bool? flag2;
			if (p == null)
			{
				flag2 = null;
			}
			else
			{
				JToken? jToken2 = p["load_saved_configs"];
				flag2 = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
			}
			bool? flag3 = flag2;
			bool valueOrDefault = flag3 == true;
			if (!FoundationWindowMcpTools.iL1Cm5vSH8S(oPiRnHqiZv0, uiapplication_0, document_0, bool_2, bool_1: false, valueOrDefault, out win, out vXsRnn9XZ4v, out List<FoundationGroupModel> MWIRnUxgTrL, out bool_, out string string_))
			{
				mcpToolResult_0.Error = ((!string.IsNullOrWhiteSpace(string_)) ? string_ : "Khong the khoi tao phien Tool Mong Coc.");
			}
			else if (vXsRnn9XZ4v != null)
			{
				int? num;
				if (p == null)
				{
					num = null;
				}
				else
				{
					JToken? jToken3 = p["index_base"];
					num = ((jToken3 == null) ? ((int?)null) : new int?(jToken3.Value<int>()));
				}
				int? num2 = num;
				int yMrRniPoyK3 = num2.GetValueOrDefault();
				bool? flag4;
				if (p == null)
				{
					flag4 = null;
				}
				else
				{
					JToken? jToken4 = p["save_config"];
					flag4 = ((jToken4 == null) ? ((bool?)null) : new bool?(jToken4.Value<bool>()));
				}
				flag3 = flag4;
				bool fYVRnm0Ctty = flag3 == true;
				bool? flag5;
				if (p == null)
				{
					flag5 = null;
				}
				else
				{
					JToken? jToken5 = p["create_3d_rebar"];
					flag5 = ((jToken5 != null) ? new bool?(jToken5.Value<bool>()) : ((bool?)null));
				}
				flag3 = flag5;
				bool valueOrDefault2 = flag3 == true;
				bool? flag6;
				if (p != null)
				{
					JToken? jToken6 = p["capture_preview"];
					flag6 = ((jToken6 == null) ? ((bool?)null) : new bool?(jToken6.Value<bool>()));
				}
				else
				{
					flag6 = null;
				}
				flag3 = flag6;
				bool valueOrDefault3 = flag3 == true;
				object obj;
				if (p != null)
				{
					JToken? jToken7 = p["capture_target"];
					obj = ((jToken7 == null) ? null : jToken7.Value<string>());
				}
				else
				{
					obj = null;
				}
				string string_2 = (string)obj;
				int? num3;
				if (p == null)
				{
					num3 = null;
				}
				else
				{
					JToken? jToken8 = p["workflow_step"];
					num3 = ((jToken8 != null) ? jToken8.Value<int?>() : ((int?)null));
				}
				int? GLgRnjdUGrt = num3;
				JArray b0CRnM1QS6b = new JArray();
				JArray VubRnx6WXqJ = new JArray();
				JArray YGMRn9ulfTu = new JArray();
				List<FoundationGroupModel> EXtRnL39vI3 = new List<FoundationGroupModel>();
				int CPQRnlvh04w = 0;
				string waURnemMa9P = null;
				McpUiAutomationHelper.rORCl6dDccV(() =>
				{
					bool suppressAutoConfigLoad = vXsRnn9XZ4v.SuppressAutoConfigLoad;
					int num6 = McpUiAutomationHelper.kGCClfegoaH(vXsRnn9XZ4v, "_suspendCanvasUpdate", 0);
					vXsRnn9XZ4v.SuppressAutoConfigLoad = true;
					McpUiAutomationHelper.eZpClSf3RCv(vXsRnn9XZ4v, "_suspendCanvasUpdate", num6 + 1);
					try
					{
						List<FoundationGroupModel> list3 = fbcCjYncnCt(oPiRnHqiZv0, vXsRnn9XZ4v, MWIRnUxgTrL);
						if (list3.Count == 0 && vXsRnn9XZ4v.SelectedGroup != null)
						{
							list3.Add(vXsRnn9XZ4v.SelectedGroup);
						}
						EXtRnL39vI3.AddRange(list3);
						List<JObject> list4 = new List<JObject>();
						List<JObject> list5 = new List<JObject>();
						HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
						bool bool_3 = false;
						foreach (JObject item in YCrRnCJfTry.OfType<JObject>())
						{
							if (WXPCjGKjVtA((item.Value<string>("path") ?? "").Trim()))
							{
								list4.Add(item);
							}
							else
							{
								list5.Add(item);
							}
						}
						foreach (JObject item2 in list4)
						{
							X6CCjt9MfbD((item2.Value<string>("path") ?? "").Trim(), hashSet, ref bool_3);
							int num7 = lcdCjhkLnG7(vXsRnn9XZ4v, vXsRnn9XZ4v.SelectedGroup, item2, yMrRniPoyK3, out string string_3, out string string_4);
							if (!string.IsNullOrEmpty(string_4))
							{
								waURnemMa9P = string_4;
								return;
							}
							CPQRnlvh04w += num7;
							if (!string.IsNullOrEmpty(string_3))
							{
								b0CRnM1QS6b.Add(string_3);
							}
						}
						if (hashSet.Count > 0)
						{
							OT0Cjzhjei1(vXsRnn9XZ4v, list3, hashSet);
						}
						if (bool_3 && vXsRnn9XZ4v.Model != null)
						{
							qHuCNVqXITD(vXsRnn9XZ4v.Model, list3);
						}
						if (list5.Count > 0)
						{
							foreach (FoundationGroupModel item3 in list3)
							{
								if (item3 != null)
								{
									j9UCjp5AU1Z(vXsRnn9XZ4v, item3);
									foreach (JObject item4 in list5)
									{
										if ((item4.Value<string>("path") ?? "").Trim().StartsWith("Foundation.", StringComparison.OrdinalIgnoreCase))
										{
											List<FoundationItemModel> list6 = ((item3.Foundations != null && item3.Foundations.Count > 0) ? item3.Foundations.Where((FoundationItemModel x) => x != null).ToList() : ((vXsRnn9XZ4v.SelectedFoundation == null) ? new List<FoundationItemModel>() : new List<FoundationItemModel> { vXsRnn9XZ4v.SelectedFoundation }));
											foreach (FoundationItemModel item5 in list6)
											{
												int num8 = lcdCjhkLnG7(vXsRnn9XZ4v, item3, item4, yMrRniPoyK3, out string string_5, out string string_6, item5);
												if (!string.IsNullOrEmpty(string_6))
												{
													waURnemMa9P = $"[{item3.Name}/{item5.Mark}] {string_6}";
													return;
												}
												CPQRnlvh04w += num8;
												if (!string.IsNullOrEmpty(string_5))
												{
													b0CRnM1QS6b.Add($"[{item3.Name}/{item5.Mark}] {string_5}");
												}
											}
										}
										else
										{
											int num9 = lcdCjhkLnG7(vXsRnn9XZ4v, item3, item4, yMrRniPoyK3, out string string_7, out string string_8);
											if (!string.IsNullOrEmpty(string_8))
											{
												waURnemMa9P = "[" + item3.Name + "] " + string_8;
												return;
											}
											CPQRnlvh04w += num9;
											if (!string.IsNullOrEmpty(string_7))
											{
												b0CRnM1QS6b.Add("[" + item3.Name + "] " + string_7);
											}
										}
									}
									vXsRnn9XZ4v.U9fs77NIams(item3);
								}
							}
						}
						HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
						foreach (FoundationGroupModel item6 in list3)
						{
							if (item6 != null)
							{
								vXsRnn9XZ4v.U9fs77NIams(item6);
								string text2 = item6.Name ?? "";
								if (hashSet2.Add(text2))
								{
									YGMRn9ulfTu.Add(text2);
								}
								foreach (string item7 in JS8CjWqblG7(vXsRnn9XZ4v, item6))
								{
									VubRnx6WXqJ.Add("[" + text2 + "] " + item7);
								}
							}
						}
						if (list3.Count > 0 && list3[0] != null)
						{
							j9UCjp5AU1Z(vXsRnn9XZ4v, list3[0]);
							vXsRnn9XZ4v.U9fs77NIams(list3[0]);
						}
						else if (vXsRnn9XZ4v.SelectedGroup != null)
						{
							vXsRnn9XZ4v.U9fs77NIams(vXsRnn9XZ4v.SelectedGroup);
						}
						vXsRnn9XZ4v.ojVsO99KuYk();
						if (fYVRnm0Ctty)
						{
							jH5CNeUOWxV(vXsRnn9XZ4v, list3);
						}
						if (GLgRnjdUGrt.HasValue && GLgRnjdUGrt.Value >= 1 && GLgRnjdUGrt.Value <= 3)
						{
							vXsRnn9XZ4v.Xxcs5waw2Jw(GLgRnjdUGrt.Value);
						}
					}
					finally
					{
						McpUiAutomationHelper.eZpClSf3RCv(vXsRnn9XZ4v, "_suspendCanvasUpdate", num6);
						vXsRnn9XZ4v.SuppressAutoConfigLoad = suppressAutoConfigLoad;
					}
					if (string.IsNullOrEmpty(waURnemMa9P))
					{
						vXsRnn9XZ4v.Y7SsuhtKKXb();
						vXsRnn9XZ4v.k8JsOvnBgVM();
					}
				});
				if (string.IsNullOrEmpty(waURnemMa9P))
				{
					int num4 = 0;
					int num5 = 0;
					JArray jArray = new JArray();
					List<string> list = new List<string>();
					if (valueOrDefault2)
					{
						List<(FoundationItemModel, FoundationGroupModel)> list2 = lxiCjdnyDss(vXsRnn9XZ4v, EXtRnL39vI3);
						if (list2.Count > 0)
						{
							(int, int, List<long>, List<string>) tuple = vXsRnn9XZ4v.iyTsOY8Ly6U(document_0, list2, fYVRnm0Ctty);
							(num4, num5, _, _) = tuple;
							if (tuple.Item3 != null)
							{
								foreach (long item8 in tuple.Item3)
								{
									jArray.Add(item8);
								}
							}
							if (tuple.Item4 != null)
							{
								list.AddRange(tuple.Item4);
							}
						}
					}
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(64, 3, stringBuilder2);
					handler.AppendLiteral("Da thuc thi thanh cong ");
					handler.AppendFormatted(YCrRnCJfTry.Count);
					handler.AppendLiteral(" lenh mutate (");
					handler.AppendFormatted(CPQRnlvh04w);
					handler.AppendLiteral(" tac dong) tren ");
					handler.AppendFormatted(EXtRnL39vI3.Count);
					handler.AppendLiteral(" nhom mong.");
					stringBuilder3.AppendLine(ref handler);
					foreach (JToken item9 in b0CRnM1QS6b)
					{
						stringBuilder.AppendLine("• " + item9);
					}
					if (valueOrDefault2)
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder4 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(44, 2, stringBuilder2);
						handler.AppendLiteral("• Da dung ");
						handler.AppendFormatted(num4);
						handler.AppendLiteral(" thanh/nhom thep 3D cho ");
						handler.AppendFormatted(num5);
						handler.AppendLiteral(" dai mong.");
						stringBuilder4.AppendLine(ref handler);
					}
					if (fYVRnm0Ctty)
					{
						stringBuilder.AppendLine("• Da luu cau hinh .mbcfg ra o dia.");
					}
					foreach (string item10 in list)
					{
						VubRnx6WXqJ.Add(item10);
					}
					if (VubRnx6WXqJ.Count > 0)
					{
						stringBuilder.AppendLine("Canh bao kiem toan TCVN 5574:2018 (non-blocking):");
						foreach (JToken item11 in VubRnx6WXqJ)
						{
							stringBuilder.AppendLine("  ! " + item11);
						}
					}
					if (valueOrDefault3 && win != null)
					{
						string text = FoundationWindowMcpTools.ah5CmuULK9J(win, vXsRnn9XZ4v, string_2);
						if (!string.IsNullOrEmpty(text))
						{
							mcpToolResult_0.Data["preview_image_path"] = text;
							mcpToolResult_0.Data["preview_image"] = text;
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder5 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
							handler.AppendLiteral("[OUTPUT_IMAGE]: ");
							handler.AppendFormatted(text);
							stringBuilder5.AppendLine(ref handler);
						}
					}
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data["applied_count"] = CPQRnlvh04w;
					mcpToolResult_0.Data["affected_marks"] = YGMRn9ulfTu;
					mcpToolResult_0.Data["created_3d_rebar_count"] = num4;
					mcpToolResult_0.Data["processed_foundations"] = num5;
					mcpToolResult_0.Data["created_rebar_ids"] = jArray;
					mcpToolResult_0.Data["logs"] = b0CRnM1QS6b;
					mcpToolResult_0.Data["validation_warnings"] = VubRnx6WXqJ;
					mcpToolResult_0.Data["engineering_audit"] = FoundationWindowMcpTools.gnACm7iirVF(vXsRnn9XZ4v, EXtRnL39vI3);
					mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
				}
				else
				{
					mcpToolResult_0.Error = waURnemMa9P;
				}
			}
			else
			{
				mcpToolResult_0.Error = "ViewModel Tool Mong Coc khong hop le.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_foundation_v1_mutate: " + ex.Message;
		}
		finally
		{
			if (bool_ && vXsRnn9XZ4v != null)
			{
				McpUiAutomationHelper.rORCl6dDccV(() =>
				{
					try
					{
						vXsRnn9XZ4v.Ulks72b85BH();
					}
					catch
					{
					}
				});
			}
		}
	}

	[McpToolAttribute("revit_foundation_v1_execute", "Tang 2 (Non-Modal Action & Workflow Executor) cho Tool Ve Thep Mong Coc: Thuc thi phi hop thoai 8 action nang cao — 'open_or_rescan' (quet lai hinh hoc/coc/co cot/dam giao/truc), 'quick_layout_unconstrained' (anh xa toan bo FoundationQuickLayoutViewModel + extra_unconstrained_layers), 'auto_reinforce_pile_zones' (tu dong tao dai gia cuong vung dau coc), 'smart_lap_splice' (tinh chieu dai noi chong 40d va tach doan so le cho dai > 11.7m), 'import_design' (nap ket qua tinh toan tu *.htpile hoac HT-Analysis FEM), 'clear_rebar' (xoa thep 3D trong Transaction rieng qua DeleteExistingRebarsOnHosts), 'spreadsheet_and_persistence' (doc bang thong ke, xuat Excel, luu/nap .mbcfg va .mbtpl), 'generate_3d_and_export' (tao 3D headless, xuat Drafting View/Sheet, Revit Views+Sheet, AutoCAD DWG/LSP, Excel).", "{\"type\":\"object\",\"properties\":{\"action\":{\"type\":\"string\",\"description\":\"Ten hanh dong chinh: 'open_or_rescan', 'quick_layout_unconstrained', 'auto_reinforce_pile_zones', 'smart_lap_splice', 'import_design', 'clear_rebar', 'spreadsheet_and_persistence', 'generate_3d_and_export'\"},\"sub_action\":{\"type\":\"string\",\"description\":\"Hanh dong phu: voi 'spreadsheet_and_persistence' la 'read_rows'|'export_excel'|'save_config'|'load_config'|'list_templates'|'load_template'|'save_template'|'delete_template'|'set_config_folder'; voi 'generate_3d_and_export' la 'create_3d_rebar'|'export_drafting_view'|'export_drafting_sheet'|'create_revit_sheets'|'export_autocad_dwg'|'export_excel_schedule'\"},\"marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"foundation_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"mark_regex\":{\"type\":\"string\"},\"apply_scope\":{\"type\":\"string\"},\"open_window\":{\"type\":\"boolean\"},\"load_saved_configs\":{\"type\":\"boolean\"},\"save_config\":{\"type\":\"boolean\"},\"create_3d_rebar\":{\"type\":\"boolean\"},\"capture_preview\":{\"type\":\"boolean\"},\"capture_target\":{\"type\":\"string\"},\"workflow_step\":{\"type\":\"integer\"},\"quick_layout_properties\":{\"type\":\"object\",\"description\":\"Cac thuoc tinh cua FoundationQuickLayoutViewModel hoac shorthand 'bot_x','bot_y','top_x','top_y','reinforce','side_v','side_h','const','other_const'\"},\"extra_unconstrained_layers\":{\"type\":\"array\",\"items\":{\"type\":\"object\"}},\"diameter\":{\"type\":\"string\",\"description\":\"Duong kinh cho auto_reinforce_pile_zones, vd 'D16'\"},\"spacing_mm\":{\"type\":\"number\",\"description\":\"Buoc rai gia cuong dau coc, mac dinh 150\"},\"extend_mm\":{\"type\":\"number\",\"description\":\"Doan keo dai vuon qua vung coc, mac dinh 250\"},\"auto_reinforce_pile_zones\":{\"type\":\"boolean\"},\"max_bar_length_mm\":{\"type\":\"number\",\"description\":\"Chieu dai thanh toi da khi smart_lap_splice, mac dinh 11700\"},\"lap_multiplier\":{\"type\":\"number\",\"description\":\"He so noi chong, mac dinh 40 (40d)\"},\"lap_length_mm\":{\"type\":\"number\"},\"source\":{\"type\":\"string\",\"description\":\"Khi action='import_design': 'htpile', 'ht_analysis', hoac 'auto'\"},\"htpile_path\":{\"type\":\"string\",\"description\":\"Duong dan file *.htpile\"},\"clear_scope\":{\"type\":\"string\",\"description\":\"Khi action='clear_rebar': 'current', 'checked', 'all'\"},\"delete_3d_revit_rebars\":{\"type\":\"boolean\",\"description\":\"Xoa thanh thep 3D trong Revit, mac dinh true\"},\"clear_rebar_config\":{\"type\":\"boolean\",\"description\":\"Xoa cau hinh lop thep tren RAM, mac dinh false\"},\"clear_disk_files\":{\"type\":\"boolean\",\"description\":\"Xoa file .mbcfg tren o dia, mac dinh false\"},\"file_path\":{\"type\":\"string\",\"description\":\"Duong dan file .xlsx / .dwg / thu muc config tuy chon\"},\"template_name\":{\"type\":\"string\",\"description\":\"Ten mau .mbtpl cho load_template/save_template/delete_template\"},\"export_all\":{\"type\":\"boolean\",\"description\":\"Xuat tat ca mong trong pham vi hay chi 1 mong dang chon\"},\"drawing_scale\":{\"type\":\"integer\"},\"title_block_name\":{\"type\":\"string\"},\"drafting_view_template\":{\"type\":\"string\"},\"use_revit_title_block\":{\"type\":\"boolean\"},\"show_schedule_table\":{\"type\":\"boolean\"},\"ignore_wall_as_column_neck\":{\"type\":\"boolean\"},\"pile_embedment_mm\":{\"type\":\"number\"},\"lean_concrete_offset_mm\":{\"type\":\"number\"}},\"required\":[\"action\"]}", RequiresTransaction = false)]
	public static void Ap8Cj3p74LK(JObject? p, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		FoundationSlabDetailingWindow win = null;
		FoundationSlabDetailingViewModel IV5RnGuASxu = null;
		bool bool_ = false;
		try
		{
			if (uiapplication_0?.ActiveUIDocument == null || document_0 == null)
			{
				mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
				return;
			}
			object obj;
			if (p == null)
			{
				obj = null;
			}
			else
			{
				JToken? jToken = p["action"];
				if (jToken != null)
				{
					obj = jToken.Value<string>();
					if (obj != null)
					{
						goto IL_02ef;
					}
				}
				else
				{
					obj = null;
				}
			}
			obj = "";
			goto IL_02ef;
			IL_02ef:
			string text = ((string)obj).Trim().ToLowerInvariant();
			if (string.IsNullOrEmpty(text))
			{
				mcpToolResult_0.Error = "Vui long truyen tham so 'action' ('open_or_rescan', 'quick_layout_unconstrained', 'auto_reinforce_pile_zones', 'smart_lap_splice', 'import_design', 'clear_rebar', 'spreadsheet_and_persistence', 'generate_3d_and_export').";
				return;
			}
			JObject jObject = jmtCjkC49fD(p);
			bool? flag;
			if (p != null)
			{
				JToken? jToken2 = p["capture_preview"];
				flag = ((jToken2 != null) ? new bool?(jToken2.Value<bool>()) : ((bool?)null));
			}
			else
			{
				flag = null;
			}
			bool? flag2 = flag;
			bool valueOrDefault = flag2 == true;
			int num;
			switch (text)
			{
			default:
				num = ((text == "import_design") ? 1 : 0);
				break;
			case "open_or_rescan":
			case "quick_layout_unconstrained":
			case "auto_reinforce_pile_zones":
			case "smart_lap_splice":
				num = 1;
				break;
			}
			bool flag3 = (byte)((uint)num | (valueOrDefault ? 1u : 0u)) != 0;
			bool? flag4;
			if (p == null)
			{
				flag4 = null;
			}
			else
			{
				JToken? jToken3 = p["open_window"];
				flag4 = ((jToken3 != null) ? new bool?(jToken3.Value<bool>()) : ((bool?)null));
			}
			bool bool_2 = flag4 ?? flag3;
			int num2;
			if (!(text == "open_or_rescan"))
			{
				bool? flag5;
				if (p != null)
				{
					JToken? jToken4 = p["reload_model"];
					flag5 = ((jToken4 == null) ? ((bool?)null) : new bool?(jToken4.Value<bool>()));
				}
				else
				{
					flag5 = null;
				}
				flag2 = flag5;
				num2 = ((flag2 == true) ? 1 : 0);
			}
			else
			{
				num2 = 1;
			}
			bool bool_3 = (byte)num2 != 0;
			bool? flag6;
			if (p != null)
			{
				JToken? jToken5 = p["load_saved_configs"];
				flag6 = ((jToken5 == null) ? ((bool?)null) : new bool?(jToken5.Value<bool>()));
			}
			else
			{
				flag6 = null;
			}
			flag2 = flag6;
			bool valueOrDefault2 = flag2 == true;
			if (!FoundationWindowMcpTools.iL1Cm5vSH8S(jObject, uiapplication_0, document_0, bool_2, bool_3, valueOrDefault2, out win, out IV5RnGuASxu, out List<FoundationGroupModel> list_, out bool_, out string string_))
			{
				mcpToolResult_0.Error = ((!string.IsNullOrWhiteSpace(string_)) ? string_ : "Khong the khoi tao phien Tool Mong Coc.");
				return;
			}
			string text2;
			object obj3;
			if (IV5RnGuASxu != null)
			{
				switch (text)
				{
				default:
					mcpToolResult_0.Error = "Action '" + text + "' khong hop le. Cac gia tri ho tro: 'open_or_rescan', 'quick_layout_unconstrained', 'auto_reinforce_pile_zones', 'smart_lap_splice', 'import_design', 'clear_rebar', 'spreadsheet_and_persistence', 'generate_3d_and_export'.";
					return;
				case "clear_rebar":
					g8bCjbpEl3j(p, jObject, document_0, win, IV5RnGuASxu, list_, mcpToolResult_0);
					break;
				case "spreadsheet_and_persistence":
					CMNCjv0Ncan(p, jObject, IV5RnGuASxu, list_, mcpToolResult_0);
					break;
				case "generate_3d_and_export":
					rrjCjBtLYCW(p, jObject, uiapplication_0, document_0, win, IV5RnGuASxu, list_, mcpToolResult_0);
					break;
				case "import_design":
					QvBCjDbgNOL(p, jObject, document_0, win, IV5RnGuASxu, list_, mcpToolResult_0);
					break;
				case "open_or_rescan":
					ugECjZsJnHG(p, jObject, document_0, win, IV5RnGuASxu, list_, mcpToolResult_0);
					break;
				case "smart_lap_splice":
					WewCjJXJMgm(p, jObject, document_0, win, IV5RnGuASxu, list_, mcpToolResult_0);
					break;
				case "auto_reinforce_pile_zones":
					BSHCjRHkQSM(p, jObject, document_0, win, IV5RnGuASxu, list_, mcpToolResult_0);
					break;
				case "quick_layout_unconstrained":
					I91CjPD1bPc(p, jObject, document_0, win, IV5RnGuASxu, list_, mcpToolResult_0);
					break;
				}
				if (!(mcpToolResult_0.Success & valueOrDefault) || win == null || mcpToolResult_0.Data["preview_image_path"] != null)
				{
					return;
				}
				object obj2;
				if (p != null)
				{
					JToken? jToken6 = p["capture_target"];
					obj2 = ((jToken6 != null) ? jToken6.Value<string>() : null);
				}
				else
				{
					obj2 = null;
				}
				string string_2 = (string)obj2;
				text2 = FoundationWindowMcpTools.ah5CmuULK9J(win, IV5RnGuASxu, string_2);
				if (string.IsNullOrEmpty(text2))
				{
					return;
				}
				mcpToolResult_0.Data["preview_image_path"] = text2;
				mcpToolResult_0.Data["preview_image"] = text2;
				JToken? jToken7 = mcpToolResult_0.Data["message"];
				if (jToken7 == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = jToken7.Value<string>();
					if (obj3 != null)
					{
						goto IL_01f6;
					}
				}
				obj3 = "";
				goto IL_01f6;
			}
			mcpToolResult_0.Error = "ViewModel Tool Mong Coc khong hop le.";
			return;
			IL_01f6:
			string text3 = (string)obj3;
			mcpToolResult_0.Data["message"] = ((!string.IsNullOrEmpty(text3)) ? (text3 + "\n[OUTPUT_IMAGE]: " + text2) : ("[OUTPUT_IMAGE]: " + text2));
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_foundation_v1_execute: " + ex.Message;
		}
		finally
		{
			if (bool_ && IV5RnGuASxu != null)
			{
				McpUiAutomationHelper.rORCl6dDccV(() =>
				{
					try
					{
						IV5RnGuASxu.Ulks72b85BH();
					}
					catch
					{
					}
				});
			}
		}
	}

	private static void ugECjZsJnHG(JObject? p, JObject jobject_0, Document document_0, FoundationSlabDetailingWindow? win, FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, List<FoundationGroupModel> list_0, McpToolResult mcpToolResult_0)
	{
		List<FoundationGroupModel> GI1Rn67LdSN = new List<FoundationGroupModel>();
		int vcPRn0QHkiB = 0;
		McpUiAutomationHelper.rORCl6dDccV(() =>
		{
			foundationSlabDetailingViewModel_0.SuppressAutoConfigLoad = true;
			if (p?["ignore_wall_as_column_neck"] != null)
			{
				foundationSlabDetailingViewModel_0.IgnoreWallAsColumnNeck = p.Value<bool>("ignore_wall_as_column_neck");
			}
			if (p?["pile_embedment_mm"] != null)
			{
				foundationSlabDetailingViewModel_0.ShopPileEmbedmentMm = p.Value<double>("pile_embedment_mm");
			}
			if (p?["lean_concrete_offset_mm"] != null)
			{
				foundationSlabDetailingViewModel_0.LeanConcreteOffsetMm = p.Value<double>("lean_concrete_offset_mm");
			}
			JObject? jObject = p;
			if (jObject != null)
			{
				JToken? jToken = jObject["rescan_context_only"];
				if (((jToken != null) ? new bool?(jToken.Value<bool>()) : ((bool?)null)) == true && foundationSlabDetailingViewModel_0.Model != null)
				{
					CoreFoundationDetailingCommand.NCRUPwLa975(document_0, foundationSlabDetailingViewModel_0.Model);
				}
			}
			GI1Rn67LdSN = fbcCjYncnCt(jobject_0, foundationSlabDetailingViewModel_0, list_0);
			vcPRn0QHkiB = (foundationSlabDetailingViewModel_0.Model?.FoundationList?.Count).GetValueOrDefault();
			if (GI1Rn67LdSN.Count > 0 && GI1Rn67LdSN[0] != null)
			{
				j9UCjp5AU1Z(foundationSlabDetailingViewModel_0, GI1Rn67LdSN[0]);
				foundationSlabDetailingViewModel_0.U9fs77NIams(GI1Rn67LdSN[0]);
			}
			JObject? jObject2 = p;
			int? num;
			if (jObject2 == null)
			{
				num = null;
			}
			else
			{
				JToken? jToken2 = jObject2["workflow_step"];
				num = ((jToken2 != null) ? jToken2.Value<int?>() : ((int?)null));
			}
			int? num2 = num;
			if (num2.HasValue && num2.Value >= 1 && num2.Value <= 3)
			{
				foundationSlabDetailingViewModel_0.Xxcs5waw2Jw(num2.Value);
			}
			foundationSlabDetailingViewModel_0.ojVsO99KuYk();
			foundationSlabDetailingViewModel_0.Y7SsuhtKKXb();
			foundationSlabDetailingViewModel_0.k8JsOvnBgVM();
		});
		JArray value = new JArray(GI1Rn67LdSN.Select((FoundationGroupModel g) => g.Name ?? ""));
		mcpToolResult_0.Success = true;
		mcpToolResult_0.Data["window_open"] = win != null;
		mcpToolResult_0.Data["total_foundations"] = vcPRn0QHkiB;
		mcpToolResult_0.Data["matched_group_count"] = GI1Rn67LdSN.Count;
		mcpToolResult_0.Data["matched_marks"] = value;
		mcpToolResult_0.Data["message"] = $"Da quet/gan ket phien Tool Ve Thep Mong Coc: {GI1Rn67LdSN.Count} nhom dai ({vcPRn0QHkiB} dai mong).";
	}

	private static void I91CjPD1bPc(JObject? p, JObject jobject_0, Document document_0, FoundationSlabDetailingWindow? win, FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, List<FoundationGroupModel> list_0, McpToolResult mcpToolResult_0)
	{
		JObject? jObject = p;
		bool? flag;
		if (jObject != null)
		{
			JToken? jToken = jObject["create_3d_rebar"];
			flag = ((jToken == null) ? ((bool?)null) : new bool?(jToken.Value<bool>()));
		}
		else
		{
			flag = null;
		}
		bool? flag2 = flag;
		bool valueOrDefault = flag2 == true;
		JObject? jObject2 = p;
		bool? flag3;
		if (jObject2 != null)
		{
			JToken? jToken2 = jObject2["save_config"];
			flag3 = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
		}
		else
		{
			flag3 = null;
		}
		flag2 = flag3;
		bool d3jRslni0S8 = flag2 == true;
		JObject? jObject3 = p;
		bool? flag4;
		if (jObject3 != null)
		{
			JToken? jToken3 = jObject3["auto_reinforce_pile_zones"];
			flag4 = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
		}
		else
		{
			flag4 = null;
		}
		flag2 = flag4;
		bool UUCRsLsOpKn = flag2 == true;
		JObject OS7RsHnxUPL = (p?["quick_layout_properties"] as JObject) ?? p;
		JArray k1fRsUFsFoN = p?["extra_unconstrained_layers"] as JArray;
		List<FoundationGroupModel> hUIRsVmSkcU = new List<FoundationGroupModel>();
		JArray XfTRsi55qL2 = new JArray();
		JArray so9Rsep54a7 = new JArray();
		int nawRsCw3jZg = 0;
		McpUiAutomationHelper.rORCl6dDccV(() =>
		{
			bool suppressAutoConfigLoad = foundationSlabDetailingViewModel_0.SuppressAutoConfigLoad;
			int num2 = McpUiAutomationHelper.kGCClfegoaH(foundationSlabDetailingViewModel_0, "_suspendCanvasUpdate", 0);
			foundationSlabDetailingViewModel_0.SuppressAutoConfigLoad = true;
			McpUiAutomationHelper.eZpClSf3RCv(foundationSlabDetailingViewModel_0, "_suspendCanvasUpdate", num2 + 1);
			try
			{
				hUIRsVmSkcU = fbcCjYncnCt(jobject_0, foundationSlabDetailingViewModel_0, list_0);
				if (hUIRsVmSkcU.Count == 0 && foundationSlabDetailingViewModel_0.SelectedGroup != null)
				{
					hUIRsVmSkcU.Add(foundationSlabDetailingViewModel_0.SelectedGroup);
				}
				ObservableCollection<string> observableCollection = new ObservableCollection<string>(foundationSlabDetailingViewModel_0.BarDiameters ?? new List<string>());
				if (observableCollection.Count == 0)
				{
					string[] array = new string[10] { "D10", "D12", "D14", "D16", "D18", "D20", "D22", "D25", "D28", "D32" };
					foreach (string item in array)
					{
						observableCollection.Add(item);
					}
				}
				FoundationBulkRebarViewModel foundationBulkRebarViewModel2 = new FoundationBulkRebarViewModel(observableCollection);
				fubCNnY9RVK(foundationSlabDetailingViewModel_0, foundationBulkRebarViewModel2, OS7RsHnxUPL);
				ObservableCollection<FoundationGroupModel> observableCollection2 = foundationSlabDetailingViewModel_0.Model?.FoundationGroups;
				if (observableCollection2 != null)
				{
					foreach (FoundationGroupModel item2 in hUIRsVmSkcU)
					{
						if (item2 != null)
						{
							int num3 = observableCollection2.IndexOf(item2);
							if (num3 >= 0)
							{
								foundationBulkRebarViewModel2.FoundationGroups.Add(new FoundationSelectableItem
								{
									Name = (item2.Name ?? $"M{num3 + 1}"),
									Index = num3,
									IsSelected = true
								});
							}
						}
					}
				}
				if (foundationBulkRebarViewModel2.FoundationGroups.Count > 0)
				{
					foundationSlabDetailingViewModel_0.Xurs7OLu7Y7(foundationBulkRebarViewModel2);
				}
				foreach (FoundationGroupModel item3 in hUIRsVmSkcU)
				{
					if (item3 != null)
					{
						if (k1fRsUFsFoN != null && k1fRsUFsFoN.Count > 0)
						{
							RGTCNsXjpWJ(foundationSlabDetailingViewModel_0, item3, k1fRsUFsFoN);
						}
						if (UUCRsLsOpKn && item3.Foundations != null)
						{
							JObject? jObject4 = p;
							double? num4;
							if (jObject4 == null)
							{
								num4 = null;
							}
							else
							{
								JToken? jToken4 = jObject4["spacing_mm"];
								num4 = ((jToken4 == null) ? ((double?)null) : new double?(jToken4.Value<double>()));
							}
							double double_ = num4 ?? foundationBulkRebarViewModel2.ReinforceSpacing;
							JObject? jObject5 = p;
							double? num5;
							if (jObject5 != null)
							{
								JToken? jToken5 = jObject5["extend_mm"];
								num5 = ((jToken5 != null) ? new double?(jToken5.Value<double>()) : ((double?)null));
							}
							else
							{
								num5 = null;
							}
							double double_2 = num5 ?? 250.0;
							JObject? jObject6 = p;
							object obj;
							if (jObject6 != null)
							{
								JToken? jToken6 = jObject6["diameter"];
								obj = ((jToken6 != null) ? jToken6.Value<string>() : null);
							}
							else
							{
								obj = null;
							}
							string diameterOverride = (string)obj;
							foreach (FoundationItemModel foundation in item3.Foundations)
							{
								if (foundation != null)
								{
									nawRsCw3jZg += FoundationPileDesignImporter.jlPCmcFnVH5(foundation, item3, diameterOverride, double_, double_2);
								}
							}
						}
						foundationSlabDetailingViewModel_0.U9fs77NIams(item3);
						XfTRsi55qL2.Add(item3.Name ?? "");
						foreach (string item4 in JS8CjWqblG7(foundationSlabDetailingViewModel_0, item3))
						{
							so9Rsep54a7.Add("[" + item3.Name + "] " + item4);
						}
					}
				}
				if (hUIRsVmSkcU.Count > 0 && hUIRsVmSkcU[0] != null)
				{
					j9UCjp5AU1Z(foundationSlabDetailingViewModel_0, hUIRsVmSkcU[0]);
					foundationSlabDetailingViewModel_0.U9fs77NIams(hUIRsVmSkcU[0]);
				}
				foundationSlabDetailingViewModel_0.ojVsO99KuYk();
				if (d3jRslni0S8)
				{
					jH5CNeUOWxV(foundationSlabDetailingViewModel_0, hUIRsVmSkcU);
				}
				JObject? jObject7 = p;
				int? num6;
				if (jObject7 != null)
				{
					JToken? jToken7 = jObject7["workflow_step"];
					num6 = ((jToken7 != null) ? jToken7.Value<int?>() : ((int?)null));
				}
				else
				{
					num6 = null;
				}
				int? num7 = num6;
				if (num7.HasValue && num7.Value >= 1 && num7.Value <= 3)
				{
					foundationSlabDetailingViewModel_0.Xxcs5waw2Jw(num7.Value);
				}
			}
			finally
			{
				McpUiAutomationHelper.eZpClSf3RCv(foundationSlabDetailingViewModel_0, "_suspendCanvasUpdate", num2);
				foundationSlabDetailingViewModel_0.SuppressAutoConfigLoad = suppressAutoConfigLoad;
			}
			foundationSlabDetailingViewModel_0.Y7SsuhtKKXb();
			foundationSlabDetailingViewModel_0.k8JsOvnBgVM();
		});
		int num = 0;
		int value = 0;
		JArray jArray = new JArray();
		if (valueOrDefault && hUIRsVmSkcU.Count > 0)
		{
			List<(FoundationItemModel, FoundationGroupModel)> explicitTargets = lxiCjdnyDss(foundationSlabDetailingViewModel_0, hUIRsVmSkcU);
			(int, int, List<long>, List<string>) tuple = foundationSlabDetailingViewModel_0.iyTsOY8Ly6U(document_0, explicitTargets, d3jRslni0S8);
			(num, value, _, _) = tuple;
			if (tuple.Item3 != null)
			{
				foreach (long item5 in tuple.Item3)
				{
					jArray.Add(item5);
				}
			}
			if (tuple.Item4 != null)
			{
				foreach (string item6 in tuple.Item4)
				{
					so9Rsep54a7.Add(item6);
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(53, 1, stringBuilder2);
		handler.AppendLiteral("Da ap dung QuickLayout Khong Rang Buoc cho ");
		handler.AppendFormatted(hUIRsVmSkcU.Count);
		handler.AppendLiteral(" nhom mong");
		stringBuilder3.Append(ref handler);
		if (nawRsCw3jZg > 0)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder2);
			handler.AppendLiteral(", tu dong tao ");
			handler.AppendFormatted(nawRsCw3jZg);
			handler.AppendLiteral(" vung gia cuong dau coc");
			stringBuilder4.Append(ref handler);
		}
		stringBuilder.Append((!valueOrDefault) ? "." : $" va tao {num} thanh/nhom thep 3D cho {value} dai.");
		if (so9Rsep54a7.Count > 0)
		{
			stringBuilder.AppendLine("\nCanh bao kiem toan TCVN 5574:2018:");
			foreach (JToken item7 in so9Rsep54a7)
			{
				stringBuilder.AppendLine("  ! " + item7);
			}
		}
		mcpToolResult_0.Success = true;
		mcpToolResult_0.Data["applied_group_count"] = hUIRsVmSkcU.Count;
		mcpToolResult_0.Data["applied_marks"] = XfTRsi55qL2;
		mcpToolResult_0.Data["pile_zones_created"] = nawRsCw3jZg;
		mcpToolResult_0.Data["created_3d_rebar_count"] = num;
		mcpToolResult_0.Data["created_rebar_ids"] = jArray;
		mcpToolResult_0.Data["validation_warnings"] = so9Rsep54a7;
		mcpToolResult_0.Data["engineering_audit"] = FoundationWindowMcpTools.gnACm7iirVF(foundationSlabDetailingViewModel_0, hUIRsVmSkcU);
		mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
	}

	private static void BSHCjRHkQSM(JObject? p, JObject jobject_0, Document document_0, FoundationSlabDetailingWindow? win, FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, List<FoundationGroupModel> list_0, McpToolResult mcpToolResult_0)
	{
		object obj;
		if (p != null)
		{
			JToken? jToken = p["diameter"];
			if (jToken != null)
			{
				obj = jToken.Value<string>();
				if (obj != null)
				{
					goto IL_0041;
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
		if (p != null)
		{
			JToken? jToken2 = p["diameter_override"];
			obj = ((jToken2 == null) ? null : jToken2.Value<string>());
		}
		else
		{
			obj = null;
		}
		goto IL_0041;
		IL_0041:
		string VbiRsb0AonQ = (string)obj;
		double? num;
		if (p != null)
		{
			JToken? jToken3 = p["spacing_mm"];
			num = ((jToken3 == null) ? ((double?)null) : new double?(jToken3.Value<double>()));
		}
		else
		{
			num = null;
		}
		double JlnRsv1IOEM = num ?? 150.0;
		double? num2;
		if (p != null)
		{
			JToken? jToken4 = p["extend_mm"];
			num2 = ((jToken4 == null) ? ((double?)null) : new double?(jToken4.Value<double>()));
		}
		else
		{
			num2 = null;
		}
		double lq7RsBfPBTC = num2 ?? 250.0;
		bool? flag;
		if (p != null)
		{
			JToken? jToken5 = p["create_3d_rebar"];
			flag = ((jToken5 == null) ? ((bool?)null) : new bool?(jToken5.Value<bool>()));
		}
		else
		{
			flag = null;
		}
		bool? flag2 = flag;
		bool valueOrDefault = flag2 == true;
		bool? flag3;
		if (p != null)
		{
			JToken? jToken6 = p["save_config"];
			flag3 = ((jToken6 == null) ? ((bool?)null) : new bool?(jToken6.Value<bool>()));
		}
		else
		{
			flag3 = null;
		}
		flag2 = flag3;
		bool lbjRswOtvkY = flag2 == true;
		List<FoundationGroupModel> nrPRsRV8efH = new List<FoundationGroupModel>();
		int MkGRsGh0ILa = 0;
		JArray zEcRshuRAMA = new JArray();
		McpUiAutomationHelper.rORCl6dDccV(() =>
		{
			foundationSlabDetailingViewModel_0.SuppressAutoConfigLoad = true;
			nrPRsRV8efH = fbcCjYncnCt(jobject_0, foundationSlabDetailingViewModel_0, list_0);
			if (nrPRsRV8efH.Count == 0 && foundationSlabDetailingViewModel_0.SelectedGroup != null)
			{
				nrPRsRV8efH.Add(foundationSlabDetailingViewModel_0.SelectedGroup);
			}
			foreach (FoundationGroupModel item in nrPRsRV8efH)
			{
				if (item?.Foundations != null)
				{
					int num4 = 0;
					foreach (FoundationItemModel foundation in item.Foundations)
					{
						if (foundation != null)
						{
							num4 += FoundationPileDesignImporter.jlPCmcFnVH5(foundation, item, VbiRsb0AonQ, JlnRsv1IOEM, lq7RsBfPBTC);
						}
					}
					MkGRsGh0ILa += num4;
					foundationSlabDetailingViewModel_0.U9fs77NIams(item);
					zEcRshuRAMA.Add(new JObject
					{
						["mark"] = item.Name ?? "",
						["zones_created"] = num4,
						["total_reinforce_items"] = item.BottomReinforceList?.Count ?? 0
					});
				}
			}
			if (nrPRsRV8efH.Count > 0 && nrPRsRV8efH[0] != null)
			{
				j9UCjp5AU1Z(foundationSlabDetailingViewModel_0, nrPRsRV8efH[0]);
				foundationSlabDetailingViewModel_0.U9fs77NIams(nrPRsRV8efH[0]);
			}
			foundationSlabDetailingViewModel_0.ojVsO99KuYk();
			if (lbjRswOtvkY)
			{
				jH5CNeUOWxV(foundationSlabDetailingViewModel_0, nrPRsRV8efH);
			}
			foundationSlabDetailingViewModel_0.Y7SsuhtKKXb();
			foundationSlabDetailingViewModel_0.k8JsOvnBgVM();
		});
		int num3 = 0;
		if (valueOrDefault && nrPRsRV8efH.Count > 0)
		{
			List<(FoundationItemModel, FoundationGroupModel)> explicitTargets = lxiCjdnyDss(foundationSlabDetailingViewModel_0, nrPRsRV8efH);
			num3 = foundationSlabDetailingViewModel_0.iyTsOY8Ly6U(document_0, explicitTargets, lbjRswOtvkY).Item1;
		}
		mcpToolResult_0.Success = true;
		mcpToolResult_0.Data["zones_created"] = MkGRsGh0ILa;
		mcpToolResult_0.Data["details"] = zEcRshuRAMA;
		mcpToolResult_0.Data["created_3d_rebar_count"] = num3;
		mcpToolResult_0.Data["message"] = $"Da tu dong sinh {MkGRsGh0ILa} vung thep gia cuong dau coc (spacing={JlnRsv1IOEM:F0}mm, extend={lq7RsBfPBTC:F0}mm) cho {nrPRsRV8efH.Count} nhom mong" + ((!valueOrDefault) ? "." : $" va dung {num3} thanh 3D.");
	}

	private static void WewCjJXJMgm(JObject? p, JObject jobject_0, Document document_0, FoundationSlabDetailingWindow? win, FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, List<FoundationGroupModel> list_0, McpToolResult mcpToolResult_0)
	{
		double? num;
		if (p != null)
		{
			JToken? jToken = p["max_bar_length_mm"];
			num = ((jToken == null) ? ((double?)null) : new double?(jToken.Value<double>()));
		}
		else
		{
			num = null;
		}
		double U5jRsyt1uB9 = Math.Max(2000.0, num ?? 11700.0);
		double? num2;
		if (p != null)
		{
			JToken? jToken2 = p["lap_multiplier"];
			num2 = ((jToken2 == null) ? ((double?)null) : new double?(jToken2.Value<double>()));
		}
		else
		{
			num2 = null;
		}
		double XSFRsfKQQpX = Math.Max(15.0, num2 ?? 40.0);
		double? num3;
		if (p != null)
		{
			JToken? jToken3 = p["lap_length_mm"];
			num3 = ((jToken3 == null) ? ((double?)null) : jToken3.Value<double?>());
		}
		else
		{
			num3 = null;
		}
		double? VOeRsI9Ae24 = num3;
		bool? flag;
		if (p != null)
		{
			JToken? jToken4 = p["create_3d_rebar"];
			flag = ((jToken4 == null) ? ((bool?)null) : new bool?(jToken4.Value<bool>()));
		}
		else
		{
			flag = null;
		}
		bool? flag2 = flag;
		bool valueOrDefault = flag2 == true;
		bool? flag3;
		if (p != null)
		{
			JToken? jToken5 = p["save_config"];
			flag3 = ((jToken5 == null) ? ((bool?)null) : new bool?(jToken5.Value<bool>()));
		}
		else
		{
			flag3 = null;
		}
		flag2 = flag3;
		bool FhGRs5xgQVE = flag2 == true;
		JArray rHiRsWDnZ2H = new JArray();
		List<string> glERs8L3O7n = new List<string>();
		List<FoundationGroupModel> WpvRsXykkgM = new List<FoundationGroupModel>();
		double gEnRsSxZtUS = 0.0;
		McpUiAutomationHelper.rORCl6dDccV(() =>
		{
			foundationSlabDetailingViewModel_0.SuppressAutoConfigLoad = true;
			WpvRsXykkgM = fbcCjYncnCt(jobject_0, foundationSlabDetailingViewModel_0, list_0);
			if (WpvRsXykkgM.Count == 0 && foundationSlabDetailingViewModel_0.SelectedGroup != null)
			{
				WpvRsXykkgM.Add(foundationSlabDetailingViewModel_0.SelectedGroup);
			}
			double U7ZRs16LLKp = ((foundationSlabDetailingViewModel_0.Model != null) ? foundationSlabDetailingViewModel_0.Model.CoverTop : 50.0);
			double eS1Rs7adrUC = ((foundationSlabDetailingViewModel_0.Model == null) ? 100.0 : foundationSlabDetailingViewModel_0.Model.CoverBottom);
			double J4iRsuQ1xFv = ((foundationSlabDetailingViewModel_0.Model != null) ? foundationSlabDetailingViewModel_0.Model.CoverSide : 50.0);
			foreach (FoundationGroupModel item in WpvRsXykkgM)
			{
				FoundationGroupModel chjRsO8WdEe = item;
				double L;
				double W;
				double H;
				bool oAxRsgjl8JW;
				double CEHRsqKK7Yy;
				if (chjRsO8WdEe != null)
				{
					FoundationItemModel foundationItemModel = chjRsO8WdEe.Foundations?.FirstOrDefault();
					L = ((foundationItemModel == null || foundationItemModel.Length <= 0.0) ? chjRsO8WdEe.Length : foundationItemModel.Length);
					W = ((foundationItemModel != null && !(foundationItemModel.Width <= 0.0)) ? foundationItemModel.Width : chjRsO8WdEe.Width);
					H = ((foundationItemModel != null && !(foundationItemModel.Thickness <= 0.0)) ? foundationItemModel.Thickness : chjRsO8WdEe.Thickness);
					oAxRsgjl8JW = foundationItemModel?.DetectedPiles != null && foundationItemModel.DetectedPiles.Count > 0;
					CEHRsqKK7Yy = (((foundationItemModel != null) & oAxRsgjl8JW) ? foundationSlabDetailingViewModel_0.lt5s5Ilgkc2(foundationItemModel) : 0.0);
					if (chjRsO8WdEe.CoreRebarSettings != null)
					{
						if (!(chjRsO8WdEe.CoreRebarSettings.StepTopDevelopmentMultiplier >= XSFRsfKQQpX))
						{
							chjRsO8WdEe.CoreRebarSettings.StepTopDevelopmentMultiplier = XSFRsfKQQpX;
						}
						if (!(chjRsO8WdEe.CoreRebarSettings.PitDevelopmentMultiplier >= XSFRsfKQQpX))
						{
							chjRsO8WdEe.CoreRebarSettings.PitDevelopmentMultiplier = XSFRsfKQQpX;
						}
					}
					JkFRs6EjTd3(chjRsO8WdEe.BottomRebarList, "Bottom", isBottom: true);
					JkFRs6EjTd3(chjRsO8WdEe.TopRebarList, "Top", isBottom: false);
					foundationSlabDetailingViewModel_0.U9fs77NIams(chjRsO8WdEe);
				}
				void JkFRs6EjTd3(IEnumerable<FoundationRebarSetting>? sets, string layerLabel, bool isBottom)
				{
					if (sets != null)
					{
						foreach (FoundationRebarSetting set in sets)
						{
							if (set != null && set.IsEnabled)
							{
								double num5 = QP5CNbBM78O(set.Diameter);
								double num6 = VOeRsI9Ae24 ?? (Math.Ceiling(XSFRsfKQQpX * num5 / 10.0) * 10.0);
								if (isBottom && set.BendLengthInner < num6)
								{
									set.BendLengthInner = num6;
								}
								bool flag4 = !string.Equals(set.Direction, "Y", StringComparison.OrdinalIgnoreCase);
								double num7 = Math.Max(100.0, ((!flag4) ? W : L) - 2.0 * J4iRsuQ1xFv);
								double num8 = Math.Max(100.0, ((!flag4) ? L : W) - 2.0 * J4iRsuQ1xFv);
								double num9 = ((!set.BendEnabled) ? 0.0 : Math.Round(foundationSlabDetailingViewModel_0.Hvhs5yKYbLl(set, H, U7ZRs16LLKp, eS1Rs7adrUC, CEHRsqKK7Yy, oAxRsgjl8JW)));
								double num10 = num7 + 2.0 * num9;
								if (!(num10 <= U5jRsyt1uB9 + 1.0))
								{
									double num11 = Math.Max(1000.0, U5jRsyt1uB9 - num6);
									int num12 = Math.Max(1, (int)Math.Ceiling((num10 - U5jRsyt1uB9) / num11));
									int num13 = num12 + 1;
									List<double> list = SYVCNH7uo0e(num10, num13, num6, U5jRsyt1uB9, 0.0);
									double double_ = Math.Min(1500.0, Math.Max(num6 * 1.5, 800.0));
									List<double> list2 = SYVCNH7uo0e(num10, num13, num6, U5jRsyt1uB9, double_);
									int num14 = Math.Max(2, (int)Math.Ceiling(num8 / Math.Max(50.0, set.Spacing)) + 1);
									int num15 = Math.Max(1, chjRsO8WdEe.Foundations?.Count ?? 1);
									double num16 = (double)num12 * num6 * (double)num14 * (double)num15 / 1000.0;
									double num17 = num5 * num5 * 0.006165;
									double num18 = Math.Round(num16 * num17, 2);
									gEnRsSxZtUS += num18;
									rHiRsWDnZ2H.Add(new JObject
									{
										["mark"] = chjRsO8WdEe.Name ?? "",
										["layer"] = layerLabel,
										["direction"] = set.Direction ?? "X",
										["diameter"] = set.Diameter ?? "D16",
										["raw_cut_length_mm"] = Math.Round(num10, 0),
										["max_bar_length_mm"] = Math.Round(U5jRsyt1uB9, 0),
										["lap_length_mm"] = Math.Round(num6, 0),
										["lap_multiplier"] = Math.Round(num6 / Math.Max(1.0, num5), 1),
										["lap_count_per_bar"] = num12,
										["segment_count"] = num13,
										["segments_pattern_a_mm"] = new JArray(list),
										["segments_pattern_b_mm"] = new JArray(list2),
										["bar_count_per_foundation"] = num14,
										["added_lap_weight_kg"] = num18,
										["splice_zone_note"] = ((!isBottom) ? "Lop tren: noi tai vung giua nhip (1/3..1/2) va so le >= 1.3*L_noi giua A/B." : "Lop duoi: noi tai vung goi/dau coc hoac <= 50% mat cat theo TCVN 5574:2018 (so le A/B).")
									});
									glERs8L3O7n.Add($"{chjRsO8WdEe.Name} [{layerLabel} {set.Direction} {set.Diameter}]: L_goc={num10:F0}mm > {U5jRsyt1uB9:F0}mm -> cat {num13} doan, L_noi={num6:F0}mm ({XSFRsfKQQpX:0.#}d), so le A[{string.Join("+", list)}] / B[{string.Join("+", list2)}], +{num18:F2}kg.");
								}
							}
						}
					}
				}
			}
			if (WpvRsXykkgM.Count > 0 && WpvRsXykkgM[0] != null)
			{
				j9UCjp5AU1Z(foundationSlabDetailingViewModel_0, WpvRsXykkgM[0]);
				foundationSlabDetailingViewModel_0.U9fs77NIams(WpvRsXykkgM[0]);
			}
			if (FhGRs5xgQVE)
			{
				jH5CNeUOWxV(foundationSlabDetailingViewModel_0, WpvRsXykkgM);
			}
			foundationSlabDetailingViewModel_0.ojVsO99KuYk();
			foundationSlabDetailingViewModel_0.Y7SsuhtKKXb();
			foundationSlabDetailingViewModel_0.k8JsOvnBgVM();
		});
		int num4 = 0;
		if (valueOrDefault && WpvRsXykkgM.Count > 0)
		{
			List<(FoundationItemModel, FoundationGroupModel)> explicitTargets = lxiCjdnyDss(foundationSlabDetailingViewModel_0, WpvRsXykkgM);
			num4 = foundationSlabDetailingViewModel_0.iyTsOY8Ly6U(document_0, explicitTargets, FhGRs5xgQVE).Item1;
		}
		string text = ((rHiRsWDnZ2H.Count <= 0) ? $"Tat ca cac thanh thep trong {WpvRsXykkgM.Count} nhom mong muc tieu deu co chieu dai <= {U5jRsyt1uB9:F0}mm, khong can cat noi." : ($"Da lap phuong an noi chong {XSFRsfKQQpX:0.#}d cho {rHiRsWDnZ2H.Count} nhom thanh vuot {U5jRsyt1uB9:F0}mm (+{gEnRsSxZtUS:F2} kg moi noi trong bang thong ke; neo BendLengthInner & CoreRebarSettings da cap nhat >= {XSFRsfKQQpX:0.#}d; luu y 3D Revit van tao theo bar set lien tuc cua core):\n" + string.Join("\n", glERs8L3O7n.Select((string d) => "• " + d))));
		mcpToolResult_0.Success = true;
		mcpToolResult_0.Data["max_bar_length_mm"] = U5jRsyt1uB9;
		mcpToolResult_0.Data["lap_multiplier"] = XSFRsfKQQpX;
		mcpToolResult_0.Data["spliced_set_count"] = rHiRsWDnZ2H.Count;
		mcpToolResult_0.Data["total_added_lap_weight_kg"] = Math.Round(gEnRsSxZtUS, 2);
		mcpToolResult_0.Data["splice_plan"] = rHiRsWDnZ2H;
		mcpToolResult_0.Data["created_3d_rebar_count"] = num4;
		mcpToolResult_0.Data["message"] = text;
	}

	private static void QvBCjDbgNOL(JObject? p, JObject jobject_0, Document document_0, FoundationSlabDetailingWindow? win, FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, List<FoundationGroupModel> list_0, McpToolResult mcpToolResult_0)
	{
		object obj;
		if (p != null)
		{
			JToken? jToken = p["source"];
			if (jToken != null)
			{
				obj = jToken.Value<string>();
				if (obj != null)
				{
					goto IL_0040;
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
		obj = "auto";
		goto IL_0040;
		IL_006e:
		object obj2;
		string text = (string)obj2;
		bool? flag;
		if (p != null)
		{
			JToken? jToken2 = p["create_3d_rebar"];
			flag = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
		}
		else
		{
			flag = null;
		}
		bool? flag2 = flag;
		bool valueOrDefault = flag2 == true;
		bool? flag3;
		if (p != null)
		{
			JToken? jToken3 = p["save_config"];
			flag3 = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
		}
		else
		{
			flag3 = null;
		}
		flag2 = flag3;
		bool FRpRsYk7s2g = flag2 == true;
		bool? flag4;
		if (p != null)
		{
			JToken? jToken4 = p["auto_reinforce_pile_zones"];
			flag4 = ((jToken4 == null) ? ((bool?)null) : new bool?(jToken4.Value<bool>()));
		}
		else
		{
			flag4 = null;
		}
		flag2 = flag4;
		bool pE3Rsk7HhVS = flag2 == true;
		string text2;
		if (text2 == "auto")
		{
			text2 = (string.IsNullOrWhiteSpace(text) ? "ht_analysis" : "htpile");
		}
		List<FoundationGroupModel> xuIRsEL4MHQ = new List<FoundationGroupModel>();
		ICollection<string> filterMarks = VYlCjF4iCyT(jobject_0);
		if (foundationSlabDetailingViewModel_0.Model != null)
		{
			JObject jobject_1 = new JObject();
			string string_ = "";
			bool flag5 = false;
			switch (text2)
			{
			case "htpile":
			case "tinhmongcoc":
				flag5 = FoundationPileDesignImporter.jPDCmjsWUXb(document_0, foundationSlabDetailingViewModel_0.Model, text, filterMarks, out jobject_1, out string_);
				goto IL_0172;
			case "ht_analysis":
			case "htanalysis":
			case "fem":
				flag5 = FoundationPileDesignImporter.cXNCmNVtLim(document_0, foundationSlabDetailingViewModel_0.Model, filterMarks, out jobject_1, out string_);
				goto IL_0172;
			default:
				{
					mcpToolResult_0.Error = "Nguon thiet ke '" + text2 + "' khong hop le. Dung 'htpile' hoac 'ht_analysis'.";
					break;
				}
				IL_0172:
				if (flag5)
				{
					int ttKRsADATRS = 0;
					JArray kgTRsFpbkSA = new JArray();
					McpUiAutomationHelper.rORCl6dDccV(() =>
					{
						foundationSlabDetailingViewModel_0.SuppressAutoConfigLoad = true;
						xuIRsEL4MHQ = fbcCjYncnCt(jobject_0, foundationSlabDetailingViewModel_0, list_0);
						if (xuIRsEL4MHQ.Count == 0 && foundationSlabDetailingViewModel_0.Model.FoundationGroups != null)
						{
							xuIRsEL4MHQ.AddRange(foundationSlabDetailingViewModel_0.Model.FoundationGroups.Where((FoundationGroupModel g) => g != null));
						}
						foreach (FoundationGroupModel item in xuIRsEL4MHQ)
						{
							if (item != null)
							{
								if (pE3Rsk7HhVS && item.Foundations != null)
								{
									foreach (FoundationItemModel foundation in item.Foundations)
									{
										if (foundation != null)
										{
											ttKRsADATRS += FoundationPileDesignImporter.jlPCmcFnVH5(foundation, item);
										}
									}
								}
								foundationSlabDetailingViewModel_0.U9fs77NIams(item);
								foreach (string item2 in JS8CjWqblG7(foundationSlabDetailingViewModel_0, item))
								{
									kgTRsFpbkSA.Add("[" + item.Name + "] " + item2);
								}
							}
						}
						if (xuIRsEL4MHQ.Count > 0 && xuIRsEL4MHQ[0] != null)
						{
							j9UCjp5AU1Z(foundationSlabDetailingViewModel_0, xuIRsEL4MHQ[0]);
							foundationSlabDetailingViewModel_0.U9fs77NIams(xuIRsEL4MHQ[0]);
						}
						foundationSlabDetailingViewModel_0.ojVsO99KuYk();
						if (FRpRsYk7s2g)
						{
							jH5CNeUOWxV(foundationSlabDetailingViewModel_0, xuIRsEL4MHQ);
						}
						foundationSlabDetailingViewModel_0.Y7SsuhtKKXb();
						foundationSlabDetailingViewModel_0.k8JsOvnBgVM();
					});
					int num = 0;
					if (valueOrDefault && xuIRsEL4MHQ.Count > 0)
					{
						List<(FoundationItemModel, FoundationGroupModel)> explicitTargets = lxiCjdnyDss(foundationSlabDetailingViewModel_0, xuIRsEL4MHQ);
						(int, int, List<long>, List<string>) tuple = foundationSlabDetailingViewModel_0.iyTsOY8Ly6U(document_0, explicitTargets, FRpRsYk7s2g);
						(num, _, _, _) = tuple;
						if (tuple.Item4 != null)
						{
							foreach (string item3 in tuple.Item4)
							{
								kgTRsFpbkSA.Add(item3);
							}
						}
					}
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data["source"] = text2;
					mcpToolResult_0.Data["bridge_summary"] = jobject_1 ?? new JObject();
					mcpToolResult_0.Data["pile_zones_created"] = ttKRsADATRS;
					mcpToolResult_0.Data["created_3d_rebar_count"] = num;
					mcpToolResult_0.Data["validation_warnings"] = kgTRsFpbkSA;
					mcpToolResult_0.Data["message"] = $"Da nap du lieu thiet ke thep mong tu nguon '{text2}' cho {xuIRsEL4MHQ.Count} nhom mong" + ((ttKRsADATRS <= 0) ? "" : $" (+{ttKRsADATRS} vung gia cuong dau coc)") + ((!valueOrDefault) ? " (chua tao 3D, co the xem truoc hoac chay create_3d_rebar)." : $" va dung {num} thanh 3D.");
				}
				else
				{
					mcpToolResult_0.Error = ((!string.IsNullOrWhiteSpace(string_)) ? string_ : ("Khong nap duoc ket qua thiet ke tu nguon '" + text2 + "'."));
					if (jobject_1 != null && jobject_1.Count > 0)
					{
						mcpToolResult_0.Data["bridge_summary"] = jobject_1;
					}
				}
				break;
			}
		}
		else
		{
			mcpToolResult_0.Error = "Model mong coc chua duoc khoi tao.";
		}
		return;
		IL_0040:
		text2 = ((string)obj).Trim().ToLowerInvariant();
		if (p != null)
		{
			JToken? jToken5 = p["htpile_path"];
			if (jToken5 != null)
			{
				obj2 = jToken5.Value<string>();
				if (obj2 != null)
				{
					goto IL_006e;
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
		if (p != null)
		{
			JToken? jToken6 = p["file_path"];
			obj2 = ((jToken6 == null) ? null : jToken6.Value<string>());
		}
		else
		{
			obj2 = null;
		}
		goto IL_006e;
	}

	private static void g8bCjbpEl3j(JObject? p, JObject jobject_0, Document document_0, FoundationSlabDetailingWindow? win, FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, List<FoundationGroupModel> list_0, McpToolResult mcpToolResult_0)
	{
		object obj;
		if (p != null)
		{
			JToken? jToken = p["clear_scope"];
			if (jToken != null)
			{
				obj = jToken.Value<string>();
				if (obj != null)
				{
					goto IL_0041;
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
		obj = "current";
		goto IL_0041;
		IL_0041:
		string j9LRszUIJaY = ((string)obj).Trim().ToLowerInvariant();
		bool? flag;
		if (p != null)
		{
			JToken? jToken2 = p["delete_3d_revit_rebars"];
			flag = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
		}
		else
		{
			flag = null;
		}
		bool flag2 = flag ?? true;
		bool? flag3;
		if (p != null)
		{
			JToken? jToken3 = p["clear_rebar_config"];
			flag3 = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
		}
		else
		{
			flag3 = null;
		}
		bool? flag4 = flag3;
		bool SWIRHUTc7l2 = flag4 == true;
		bool? flag5;
		if (p != null)
		{
			JToken? jToken4 = p["clear_disk_files"];
			flag5 = ((jToken4 == null) ? ((bool?)null) : new bool?(jToken4.Value<bool>()));
		}
		else
		{
			flag5 = null;
		}
		flag4 = flag5;
		bool cLURHCxqcBS = flag4 == true;
		List<FoundationGroupModel> kM9RHVMXgAQ = new List<FoundationGroupModel>();
		List<Element> yVRRHHGllYl = new List<Element>();
		McpUiAutomationHelper.rORCl6dDccV(() =>
		{
			foundationSlabDetailingViewModel_0.SuppressAutoConfigLoad = true;
			if (!(j9LRszUIJaY == "all") && !(j9LRszUIJaY == "all_project") && !(j9LRszUIJaY == "allproject"))
			{
				if (j9LRszUIJaY == "checked" || j9LRszUIJaY == "selected_groups")
				{
					List<(FoundationItemModel, FoundationGroupModel)> list = foundationSlabDetailingViewModel_0.qbhsOl3BCtV();
					HashSet<FoundationGroupModel> hashSet = new HashSet<FoundationGroupModel>();
					foreach (var item in list)
					{
						if (item.Item2 != null && hashSet.Add(item.Item2))
						{
							kM9RHVMXgAQ.Add(item.Item2);
						}
					}
					if (kM9RHVMXgAQ.Count == 0)
					{
						kM9RHVMXgAQ = fbcCjYncnCt(jobject_0, foundationSlabDetailingViewModel_0, list_0);
					}
				}
				else
				{
					kM9RHVMXgAQ = fbcCjYncnCt(jobject_0, foundationSlabDetailingViewModel_0, list_0);
					if (kM9RHVMXgAQ.Count == 0 && foundationSlabDetailingViewModel_0.SelectedGroup != null)
					{
						kM9RHVMXgAQ.Add(foundationSlabDetailingViewModel_0.SelectedGroup);
					}
				}
			}
			else if (foundationSlabDetailingViewModel_0.Model?.FoundationGroups != null)
			{
				kM9RHVMXgAQ.AddRange(foundationSlabDetailingViewModel_0.Model.FoundationGroups.Where((FoundationGroupModel g) => g != null));
			}
			HashSet<long> hashSet2 = new HashSet<long>();
			foreach (FoundationGroupModel item2 in kM9RHVMXgAQ)
			{
				if (item2?.Foundations != null)
				{
					foreach (FoundationItemModel foundation in item2.Foundations)
					{
						if (foundation != null)
						{
							if (foundation.FoundationElement != null && foundation.FoundationElement.IsValidObject && hashSet2.Add(foundation.FoundationElement.Id.HRlnAakAwKx()))
							{
								yVRRHHGllYl.Add(foundation.FoundationElement);
							}
							if (foundation.CompositeInnerFoundation?.FoundationElement != null && foundation.CompositeInnerFoundation.FoundationElement.IsValidObject && hashSet2.Add(foundation.CompositeInnerFoundation.FoundationElement.Id.HRlnAakAwKx()))
							{
								yVRRHHGllYl.Add(foundation.CompositeInnerFoundation.FoundationElement);
							}
						}
					}
				}
			}
		});
		int num = 0;
		if (flag2 && yVRRHHGllYl.Count > 0)
		{
			num = HO0CNUZVUb4(document_0, yVRRHHGllYl);
			if (num > 0)
			{
				using Transaction transaction = new Transaction(document_0, "HT AI: Xoa cot thep 3D Mong Coc");
				transaction.Start();
				FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
				failureHandlingOptions.SetFailuresPreprocessor(new McpFailuresPreprocessor());
				transaction.SetFailureHandlingOptions(failureHandlingOptions);
				FoundationSlabDetailingViewModel.SkcsOM6mJjW(document_0, yVRRHHGllYl);
				transaction.Commit();
			}
		}
		int QyERHLVZkBx = 0;
		int gkXRHiuDyV2 = 0;
		McpUiAutomationHelper.rORCl6dDccV(() =>
		{
			string string_ = (string.IsNullOrEmpty(foundationSlabDetailingViewModel_0.ConfigFolderPath) ? FoundationSlabConfigStorage.RR8ij4GSjuL() : foundationSlabDetailingViewModel_0.ConfigFolderPath);
			foreach (FoundationGroupModel item3 in kM9RHVMXgAQ)
			{
				if (item3 != null)
				{
					if (SWIRHUTc7l2)
					{
						Xe4CNLhkuFt(item3);
						foundationSlabDetailingViewModel_0.U9fs77NIams(item3);
						QyERHLVZkBx++;
					}
					if (cLURHCxqcBS && item3.Foundations != null)
					{
						foreach (FoundationItemModel foundation2 in item3.Foundations)
						{
							if (foundation2 != null && !string.IsNullOrWhiteSpace(foundation2.Mark))
							{
								FoundationSlabConfigStorage.o8sijF7X6RV(string_, foundation2.Mark);
								gkXRHiuDyV2++;
							}
						}
					}
				}
			}
			if (kM9RHVMXgAQ.Count > 0 && kM9RHVMXgAQ[0] != null)
			{
				foundationSlabDetailingViewModel_0.U9fs77NIams(kM9RHVMXgAQ[0]);
			}
			foundationSlabDetailingViewModel_0.ojVsO99KuYk();
			foundationSlabDetailingViewModel_0.Y7SsuhtKKXb();
			foundationSlabDetailingViewModel_0.k8JsOvnBgVM();
		});
		mcpToolResult_0.Success = true;
		mcpToolResult_0.Data["target_group_count"] = kM9RHVMXgAQ.Count;
		mcpToolResult_0.Data["deleted_3d_rebar_count"] = num;
		mcpToolResult_0.Data["cleared_ram_groups"] = QyERHLVZkBx;
		mcpToolResult_0.Data["deleted_disk_files"] = gkXRHiuDyV2;
		mcpToolResult_0.Data["message"] = $"Da xoa thep mong (Scope={j9LRszUIJaY}): xoa {num} thanh thep 3D tren {yVRRHHGllYl.Count} host, xoa RAM={QyERHLVZkBx} nhom, xoa .mbcfg={gkXRHiuDyV2} file.";
	}

	private static void CMNCjv0Ncan(JObject? p, JObject jobject_0, FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, List<FoundationGroupModel> list_0, McpToolResult mcpToolResult_0)
	{
		object obj;
		if (p != null)
		{
			JToken? jToken = p["sub_action"];
			if (jToken != null)
			{
				obj = jToken.Value<string>();
				if (obj != null)
				{
					goto IL_0047;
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
		if (p != null)
		{
			JToken? jToken2 = p["persistence_op"];
			if (jToken2 != null)
			{
				obj = jToken2.Value<string>();
				if (obj != null)
				{
					goto IL_0047;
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
		obj = "read_rows";
		goto IL_0047;
		IL_0047:
		string SWYRHxjW3R1 = ((string)obj).Trim().ToLowerInvariant();
		object obj2;
		if (p != null)
		{
			JToken? jToken3 = p["file_path"];
			obj2 = ((jToken3 == null) ? null : jToken3.Value<string>());
		}
		else
		{
			obj2 = null;
		}
		string CsfRHNQhnJ5 = (string)obj2;
		object obj3;
		if (p != null)
		{
			JToken? jToken4 = p["template_name"];
			if (jToken4 != null)
			{
				obj3 = jToken4.Value<string>();
				if (obj3 != null)
				{
					goto IL_009d;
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
		obj3 = foundationSlabDetailingViewModel_0.SelectedPresetName;
		goto IL_009d;
		IL_009d:
		string U4HRHT7O1UE = (string)obj3;
		string XaGRHcwBJ6H = null;
		string IUrRHjwyEjS = "";
		McpUiAutomationHelper.rORCl6dDccV(() =>
		{
			foundationSlabDetailingViewModel_0.SuppressAutoConfigLoad = true;
			List<FoundationGroupModel> list = fbcCjYncnCt(jobject_0, foundationSlabDetailingViewModel_0, list_0);
			if (list.Count == 0 && foundationSlabDetailingViewModel_0.SelectedGroup != null)
			{
				list.Add(foundationSlabDetailingViewModel_0.SelectedGroup);
			}
			string text = (string.IsNullOrEmpty(foundationSlabDetailingViewModel_0.ConfigFolderPath) ? FoundationSlabConfigStorage.RR8ij4GSjuL() : foundationSlabDetailingViewModel_0.ConfigFolderPath);
			if (!(SWYRHxjW3R1 == "read_rows"))
			{
				if (!(SWYRHxjW3R1 == "export_excel"))
				{
					if (SWYRHxjW3R1 == "save_config")
					{
						if (!Directory.Exists(text))
						{
							Directory.CreateDirectory(text);
						}
						List<string> list2 = jH5CNeUOWxV(foundationSlabDetailingViewModel_0, list);
						mcpToolResult_0.Data["config_folder_path"] = text;
						mcpToolResult_0.Data["saved_files"] = new JArray(list2);
						IUrRHjwyEjS = $"Da luu {list2.Count} file cau hinh .mbcfg vao '{text}'.";
					}
					else if (SWYRHxjW3R1 == "load_config")
					{
						int num = 0;
						foreach (FoundationGroupModel item in list)
						{
							ObservableCollection<FoundationItemModel> foundations = item.Foundations;
							object obj4;
							if (foundations == null)
							{
								obj4 = null;
							}
							else
							{
								FoundationItemModel? foundationItemModel = foundations.FirstOrDefault();
								if (foundationItemModel == null)
								{
									obj4 = null;
								}
								else
								{
									obj4 = foundationItemModel.Mark;
									if (obj4 != null)
									{
										goto IL_0187;
									}
								}
							}
							obj4 = item.Name ?? "";
							goto IL_0187;
							IL_0187:
							string text2 = (string)obj4;
							if (!string.IsNullOrWhiteSpace(text2))
							{
								FoundationSlabConfigData foundationSlabConfigData = FoundationSlabConfigStorage.E0EijkdGODB(text, text2);
								if (foundationSlabConfigData != null)
								{
									gABCNi3lKgE(foundationSlabDetailingViewModel_0, foundationSlabConfigData, item);
									foundationSlabDetailingViewModel_0.U9fs77NIams(item);
									num++;
								}
							}
						}
						foundationSlabDetailingViewModel_0.ojVsO99KuYk();
						foundationSlabDetailingViewModel_0.Y7SsuhtKKXb();
						foundationSlabDetailingViewModel_0.k8JsOvnBgVM();
						mcpToolResult_0.Data["loaded_count"] = num;
						IUrRHjwyEjS = $"Da nap cau hinh .mbcfg cho {num}/{list.Count} nhom mong.";
					}
					else if (SWYRHxjW3R1 == "list_templates")
					{
						List<string> list3 = FoundationSlabConfigStorage.gGyijpEeylE();
						mcpToolResult_0.Data["templates"] = new JArray(list3);
						mcpToolResult_0.Data["presets"] = new JArray(foundationSlabDetailingViewModel_0.SavedPresetNames ?? new ObservableCollection<string>());
						IUrRHjwyEjS = $"Tim thay {list3.Count} mau .mbtpl va {foundationSlabDetailingViewModel_0.SavedPresetNames?.Count ?? 0} preset.";
					}
					else if (!(SWYRHxjW3R1 == "load_template"))
					{
						if (!(SWYRHxjW3R1 == "save_template"))
						{
							if (!(SWYRHxjW3R1 == "delete_template"))
							{
								if (SWYRHxjW3R1 == "set_config_folder")
								{
									if (string.IsNullOrWhiteSpace(CsfRHNQhnJ5))
									{
										XaGRHcwBJ6H = "Vui long truyen 'file_path' (duong dan thu muc cau hinh).";
									}
									else
									{
										if (!Directory.Exists(CsfRHNQhnJ5))
										{
											Directory.CreateDirectory(CsfRHNQhnJ5);
										}
										foundationSlabDetailingViewModel_0.ConfigFolderPath = CsfRHNQhnJ5;
										jH5CNeUOWxV(foundationSlabDetailingViewModel_0, list);
										mcpToolResult_0.Data["config_folder_path"] = foundationSlabDetailingViewModel_0.ConfigFolderPath;
										IUrRHjwyEjS = $"Da dat ConfigFolderPath = '{foundationSlabDetailingViewModel_0.ConfigFolderPath}' va dong bo {list.Count} nhom.";
									}
								}
								else
								{
									XaGRHcwBJ6H = "sub_action '" + SWYRHxjW3R1 + "' khong hop le cho spreadsheet_and_persistence.";
								}
							}
							else if (string.IsNullOrWhiteSpace(U4HRHT7O1UE))
							{
								XaGRHcwBJ6H = "Vui long truyen 'template_name' de xoa mau .mbtpl.";
							}
							else
							{
								bool flag = FoundationSlabConfigStorage.UGtiNVGWDo0(U4HRHT7O1UE);
								mcpToolResult_0.Data["deleted"] = flag;
								IUrRHjwyEjS = (flag ? ("Da xoa mau '" + U4HRHT7O1UE + "'.") : ("Khong tim thay mau '" + U4HRHT7O1UE + "' de xoa."));
							}
						}
						else if (string.IsNullOrWhiteSpace(U4HRHT7O1UE))
						{
							XaGRHcwBJ6H = "Vui long truyen 'template_name' de luu mau .mbtpl.";
						}
						else
						{
							FoundationGroupModel foundationGroupModel2 = list.FirstOrDefault() ?? foundationSlabDetailingViewModel_0.SelectedGroup;
							if (foundationGroupModel2 == null)
							{
								XaGRHcwBJ6H = "Khong co nhom mong nguon de luu mau.";
							}
							else
							{
								FoundationSlabConfigData foundationSlabConfigData_ = cPoCNCiEfOb(foundationSlabDetailingViewModel_0, foundationGroupModel2, foundationGroupModel2.Foundations?.FirstOrDefault());
								FoundationSlabConfigStorage.cidijtY7i1U(U4HRHT7O1UE, foundationSlabConfigData_);
								mcpToolResult_0.Data["template_name"] = U4HRHT7O1UE;
								IUrRHjwyEjS = "Da luu mau '" + U4HRHT7O1UE + ".mbtpl' thanh cong.";
							}
						}
					}
					else if (!string.IsNullOrWhiteSpace(U4HRHT7O1UE))
					{
						FoundationSlabConfigData foundationSlabConfigData2 = FoundationSlabConfigStorage.jXdijzMsgd1(U4HRHT7O1UE);
						if (foundationSlabConfigData2 != null)
						{
							foreach (FoundationGroupModel item2 in list)
							{
								if (item2 != null)
								{
									gABCNi3lKgE(foundationSlabDetailingViewModel_0, foundationSlabConfigData2, item2);
									foundationSlabDetailingViewModel_0.U9fs77NIams(item2);
								}
							}
							foundationSlabDetailingViewModel_0.ojVsO99KuYk();
							foundationSlabDetailingViewModel_0.Y7SsuhtKKXb();
							foundationSlabDetailingViewModel_0.k8JsOvnBgVM();
							mcpToolResult_0.Data["template_name"] = U4HRHT7O1UE;
							mcpToolResult_0.Data["applied_group_count"] = list.Count;
							IUrRHjwyEjS = $"Da ap dung mau '{U4HRHT7O1UE}' cho {list.Count} nhom mong.";
						}
						else
						{
							XaGRHcwBJ6H = "Khong tim thay mau '" + U4HRHT7O1UE + "'.";
						}
					}
					else
					{
						XaGRHcwBJ6H = "Vui long truyen 'template_name' de nap mau .mbtpl.";
					}
				}
				else
				{
					foundationSlabDetailingViewModel_0.Y7SsuhtKKXb();
					foundationSlabDetailingViewModel_0.vlis7U4kmgi(bool_41: false);
					string text3 = FoundationWindowMcpTools.oYSCmOQjjUq(foundationSlabDetailingViewModel_0, CsfRHNQhnJ5);
					if (!string.IsNullOrEmpty(text3))
					{
						mcpToolResult_0.Data["excel_path"] = text3;
						mcpToolResult_0.Data["total_weight_kg"] = foundationSlabDetailingViewModel_0.TotalFoundationRebarWeightKg;
						IUrRHjwyEjS = "Da xuat bang thong ke cot thep mong ra Excel:\n[OUTPUT_FILE]: " + text3;
					}
					else
					{
						XaGRHcwBJ6H = "Chua co du lieu bang thong ke thep mong de xuat Excel.";
					}
				}
			}
			else
			{
				foundationSlabDetailingViewModel_0.Y7SsuhtKKXb();
				foundationSlabDetailingViewModel_0.vlis7U4kmgi(bool_41: false);
				JArray jArray = fd7CjKV88O2(foundationSlabDetailingViewModel_0);
				mcpToolResult_0.Data["total_rows"] = jArray.Count;
				mcpToolResult_0.Data["total_weight_kg"] = foundationSlabDetailingViewModel_0.TotalFoundationRebarWeightKg;
				mcpToolResult_0.Data["rows"] = jArray;
				IUrRHjwyEjS = $"Da doc {jArray.Count} dong bang thong ke thep mong (Tong KL = {foundationSlabDetailingViewModel_0.TotalFoundationRebarWeightKg:F2} kg).";
			}
		});
		if (string.IsNullOrEmpty(XaGRHcwBJ6H))
		{
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["message"] = IUrRHjwyEjS;
		}
		else
		{
			mcpToolResult_0.Error = XaGRHcwBJ6H;
		}
	}

	private static void rrjCjBtLYCW(JObject? p, JObject jobject_0, UIApplication uiapplication_0, Document document_0, FoundationSlabDetailingWindow? win, FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, List<FoundationGroupModel> list_0, McpToolResult mcpToolResult_0)
	{
		JObject? jObject = p;
		object obj;
		if (jObject != null)
		{
			JToken? jToken = jObject["sub_action"];
			if (jToken != null)
			{
				obj = jToken.Value<string>();
				if (obj != null)
				{
					goto IL_004c;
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
		JObject? jObject2 = p;
		if (jObject2 != null)
		{
			JToken? jToken2 = jObject2["export_mode"];
			if (jToken2 != null)
			{
				obj = jToken2.Value<string>();
				if (obj != null)
				{
					goto IL_004c;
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
		obj = "create_3d_rebar";
		goto IL_004c;
		IL_004c:
		string text = ((string)obj).Trim().ToLowerInvariant();
		JObject? jObject3 = p;
		bool? flag;
		if (jObject3 != null)
		{
			JToken? jToken3 = jObject3["save_config"];
			flag = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
		}
		else
		{
			flag = null;
		}
		bool? flag2 = flag;
		bool valueOrDefault = flag2 == true;
		JObject? jObject4 = p;
		object obj2;
		if (jObject4 != null)
		{
			JToken? jToken4 = jObject4["file_path"];
			obj2 = ((jToken4 == null) ? null : jToken4.Value<string>());
		}
		else
		{
			obj2 = null;
		}
		string AfTRVd0jYBY = (string)obj2;
		List<FoundationGroupModel> AHXRVA2NShm = new List<FoundationGroupModel>();
		bool flag3 = XjTCjApioIe(jobject_0);
		McpUiAutomationHelper.rORCl6dDccV(() =>
		{
			foundationSlabDetailingViewModel_0.SuppressAutoConfigLoad = true;
			AHXRVA2NShm = fbcCjYncnCt(jobject_0, foundationSlabDetailingViewModel_0, list_0);
			if (AHXRVA2NShm.Count == 0 && foundationSlabDetailingViewModel_0.SelectedGroup != null)
			{
				AHXRVA2NShm.Add(foundationSlabDetailingViewModel_0.SelectedGroup);
			}
			JB6CNl10DrV(foundationSlabDetailingViewModel_0, p);
			if (AHXRVA2NShm.Count > 0 && AHXRVA2NShm[0] != null)
			{
				j9UCjp5AU1Z(foundationSlabDetailingViewModel_0, AHXRVA2NShm[0]);
				foundationSlabDetailingViewModel_0.U9fs77NIams(AHXRVA2NShm[0]);
			}
			foundationSlabDetailingViewModel_0.Y7SsuhtKKXb();
		});
		JObject? jObject5 = p;
		bool? flag4;
		if (jObject5 != null)
		{
			JToken? jToken5 = jObject5["export_all"];
			flag4 = ((jToken5 == null) ? ((bool?)null) : new bool?(jToken5.Value<bool>()));
		}
		else
		{
			flag4 = null;
		}
		bool flag5 = flag4 ?? ((!flag3) ? foundationSlabDetailingViewModel_0.IsExportAllFoundations : (AHXRVA2NShm.Count > 1 || AHXRVA2NShm.Sum((FoundationGroupModel g) => g.Foundations?.Count ?? 0) > 1));
		if (!(text == "create_3d_rebar"))
		{
			if (!(text == "export_excel_schedule"))
			{
				List<(FoundationTreeItem, bool)> backup = plFCNMwTrF3(foundationSlabDetailingViewModel_0, AHXRVA2NShm, flag3);
				try
				{
					bool flag6;
					(ViewDrafting, List<ViewSheet>, List<string>) tuple2;
					JArray jArray;
					JObject data;
					object obj3;
					JObject data2;
					object obj4;
					string text2;
					switch (text)
					{
					case "export_drafting_view":
					case "export_drafting_sheet":
						flag6 = text == "export_drafting_view";
						tuple2 = foundationSlabDetailingViewModel_0.N9Qs7iC6u8M(uiapplication_0, flag6, flag5 && !flag6);
						jArray = new JArray();
						if (tuple2.Item2 != null)
						{
							foreach (ViewSheet item in tuple2.Item2)
							{
								if (item != null)
								{
									jArray.Add(new JObject
									{
										["id"] = item.Id.HRlnAakAwKx(),
										["sheet_number"] = item.SheetNumber ?? "",
										["name"] = item.Name ?? ""
									});
								}
							}
						}
						mcpToolResult_0.Success = true;
						mcpToolResult_0.Data["drafting_view_id"] = ((tuple2.Item1 == null) ? 0L : tuple2.Item1.Id.HRlnAakAwKx());
						data = mcpToolResult_0.Data;
						var (viewDrafting2, _, _) = tuple2;
						if (viewDrafting2 != null)
						{
							obj3 = viewDrafting2.Name;
							if (obj3 != null)
							{
								goto IL_01f7;
							}
						}
						else
						{
							obj3 = null;
						}
						obj3 = "";
						goto IL_01f7;
					case "create_revit_sheets":
					case "create_revit_views_and_sheet":
					case "create_revit_mcd_mcn":
					{
						(List<ViewSheet>, List<View>, List<string>, List<string>) tuple4 = foundationSlabDetailingViewModel_0.ljrs1NWaSFk(uiapplication_0, flag5);
						JArray jArray2 = new JArray();
						if (tuple4.Item1 != null)
						{
							foreach (ViewSheet item2 in tuple4.Item1)
							{
								if (item2 != null)
								{
									jArray2.Add(new JObject
									{
										["id"] = item2.Id.HRlnAakAwKx(),
										["sheet_number"] = item2.SheetNumber ?? "",
										["name"] = item2.Name ?? ""
									});
								}
							}
						}
						JArray jArray3 = new JArray();
						if (tuple4.Item2 != null)
						{
							foreach (View item3 in tuple4.Item2)
							{
								if (item3 != null)
								{
									jArray3.Add(new JObject
									{
										["id"] = item3.Id.HRlnAakAwKx(),
										["name"] = item3.Name ?? "",
										["view_type"] = item3.ViewType.ToString()
									});
								}
							}
						}
						mcpToolResult_0.Success = true;
						mcpToolResult_0.Data["created_sheets"] = jArray2;
						mcpToolResult_0.Data["created_views"] = jArray3;
						mcpToolResult_0.Data["overflow_sheets"] = new JArray(tuple4.Item3 ?? new List<string>());
						mcpToolResult_0.Data["warnings"] = new JArray(tuple4.Item4 ?? new List<string>());
						mcpToolResult_0.Data["message"] = $"Da tao {jArray3.Count} Revit View (MBCT + MCN) va {jArray2.Count} ViewSheet cho he thong mong coc.";
						break;
					}
					default:
						mcpToolResult_0.Error = "sub_action '" + text + "' khong hop le cho generate_3d_and_export.";
						break;
					case "export_autocad_dwg":
						{
							(bool, string, string, int, List<string>, string) tuple = foundationSlabDetailingViewModel_0.UT3s1IJZ7w5(uiapplication_0, flag5, AfTRVd0jYBY);
							if (tuple.Item1 || !string.IsNullOrEmpty(tuple.Item2))
							{
								string value = (string.IsNullOrEmpty(tuple.Item3) ? tuple.Item2 : tuple.Item3);
								StringBuilder stringBuilder = new StringBuilder();
								StringBuilder stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder3 = stringBuilder2;
								StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(50, 1, stringBuilder2);
								handler.AppendLiteral("Da ket xuat ban ve AutoCAD Iso_HT.dwg (");
								handler.AppendFormatted(tuple.Item4);
								handler.AppendLiteral(" doi tuong)");
								stringBuilder3.Append(ref handler);
								if (!string.IsNullOrEmpty(tuple.Item3))
								{
									stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder4 = stringBuilder2;
									handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
									handler.AppendLiteral(" -> DWG: ");
									handler.AppendFormatted(tuple.Item3);
									stringBuilder4.Append(ref handler);
								}
								if (!string.IsNullOrEmpty(tuple.Item2))
								{
									stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder5 = stringBuilder2;
									handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
									handler.AppendLiteral(" | LSP: ");
									handler.AppendFormatted(tuple.Item2);
									stringBuilder5.Append(ref handler);
								}
								if (!string.IsNullOrEmpty(value))
								{
									stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder6 = stringBuilder2;
									handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
									handler.AppendLiteral("\n[OUTPUT_FILE]: ");
									handler.AppendFormatted(value);
									stringBuilder6.Append(ref handler);
								}
								mcpToolResult_0.Success = true;
								mcpToolResult_0.Data["lisp_path"] = tuple.Item2 ?? "";
								mcpToolResult_0.Data["dwg_save_path"] = tuple.Item3 ?? "";
								mcpToolResult_0.Data["exported_entity_count"] = tuple.Item4;
								mcpToolResult_0.Data["overflow_marks"] = new JArray(tuple.Item5 ?? new List<string>());
								if (!string.IsNullOrEmpty(tuple.Item6))
								{
									mcpToolResult_0.Data["warning"] = tuple.Item6;
								}
								mcpToolResult_0.Data["message"] = stringBuilder.ToString();
							}
							else
							{
								mcpToolResult_0.Error = ((!string.IsNullOrWhiteSpace(tuple.Item6)) ? tuple.Item6 : "Xuat AutoCAD DWG/LSP that bai.");
							}
							break;
						}
						IL_01f7:
						data["drafting_view_name"] = (string?)obj3;
						mcpToolResult_0.Data["created_sheets"] = jArray;
						mcpToolResult_0.Data["warnings"] = new JArray(tuple2.Item3 ?? new List<string>());
						data2 = mcpToolResult_0.Data;
						if (flag6)
						{
							var (viewDrafting, _, _) = tuple2;
							if (viewDrafting != null)
							{
								obj4 = viewDrafting.Name;
								if (obj4 != null)
								{
									goto IL_026b;
								}
							}
							else
							{
								obj4 = null;
							}
							obj4 = "HT_TK MONG";
							goto IL_026b;
						}
						text2 = $"Da xuat {jArray.Count} Revit Drafting Sheet thanh cong.";
						goto IL_0276;
						IL_0276:
						data2["message"] = text2;
						break;
						IL_026b:
						text2 = "Da tao Drafting View '" + (string?)obj4 + "' thanh cong.";
						goto IL_0276;
					}
					return;
				}
				finally
				{
					cT5CN9NjKD3(foundationSlabDetailingViewModel_0, backup);
				}
			}
			string MVXRVtNOgPQ = null;
			McpUiAutomationHelper.rORCl6dDccV(() =>
			{
				foundationSlabDetailingViewModel_0.vlis7U4kmgi(bool_41: false);
				MVXRVtNOgPQ = FoundationWindowMcpTools.oYSCmOQjjUq(foundationSlabDetailingViewModel_0, AfTRVd0jYBY);
			});
			if (!string.IsNullOrEmpty(MVXRVtNOgPQ))
			{
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["excel_path"] = MVXRVtNOgPQ;
				mcpToolResult_0.Data["total_weight_kg"] = foundationSlabDetailingViewModel_0.TotalFoundationRebarWeightKg;
				mcpToolResult_0.Data["message"] = $"Da xuat Bang Thong Ke Cot Thep Mong (Tong {foundationSlabDetailingViewModel_0.TotalFoundationRebarWeightKg:F2} kg):\n[OUTPUT_FILE]: {MVXRVtNOgPQ}";
			}
			else
			{
				mcpToolResult_0.Error = "Chua co du lieu bang thong ke de xuat Excel.";
			}
			return;
		}
		List<(FoundationItemModel, FoundationGroupModel)> list = lxiCjdnyDss(foundationSlabDetailingViewModel_0, AHXRVA2NShm);
		if (list.Count != 0)
		{
			(int, int, List<long>, List<string>) tuple6 = foundationSlabDetailingViewModel_0.iyTsOY8Ly6U(document_0, list, valueOrDefault);
			JArray jArray4 = new JArray();
			if (tuple6.Item3 != null)
			{
				foreach (long item4 in tuple6.Item3)
				{
					jArray4.Add(item4);
				}
			}
			StringBuilder stringBuilder7 = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder7;
			StringBuilder stringBuilder8 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(50, 2, stringBuilder2);
			handler.AppendLiteral("Da tao/cap nhat ");
			handler.AppendFormatted(tuple6.Item1);
			handler.AppendLiteral(" thanh/nhom thep 3D cho ");
			handler.AppendFormatted(tuple6.Item2);
			handler.AppendLiteral(" dai mong.");
			stringBuilder8.Append(ref handler);
			if (tuple6.Item4 != null && tuple6.Item4.Count > 0)
			{
				stringBuilder7.AppendLine("\nLuu y:");
				foreach (string item5 in tuple6.Item4)
				{
					stringBuilder7.AppendLine("  ! " + item5);
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["created_3d_rebar_count"] = tuple6.Item1;
			mcpToolResult_0.Data["processed_foundations"] = tuple6.Item2;
			mcpToolResult_0.Data["created_rebar_ids"] = jArray4;
			mcpToolResult_0.Data["warnings"] = new JArray(tuple6.Item4 ?? new List<string>());
			mcpToolResult_0.Data["engineering_audit"] = FoundationWindowMcpTools.gnACm7iirVF(foundationSlabDetailingViewModel_0, AHXRVA2NShm);
			mcpToolResult_0.Data["message"] = stringBuilder7.ToString().Trim();
		}
		else
		{
			mcpToolResult_0.Error = "Khong co dai mong muc tieu de tao thep 3D.";
		}
	}

	private static bool WXPCjGKjVtA(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return false;
		}
		if (!string_0.StartsWith("Settings.", StringComparison.OrdinalIgnoreCase))
		{
			if (string_0.StartsWith("VM.", StringComparison.OrdinalIgnoreCase) || string_0.StartsWith("Model.", StringComparison.OrdinalIgnoreCase) || string_0.StartsWith("TitleBlock.", StringComparison.OrdinalIgnoreCase) || string_0.StartsWith("SelectedRevitTitleBlock.", StringComparison.OrdinalIgnoreCase) || string_0.StartsWith("Schedule.", StringComparison.OrdinalIgnoreCase) || string_0.StartsWith("Schedule[", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return string_0.StartsWith("FoundationScheduleManagerVM.", StringComparison.OrdinalIgnoreCase);
		}
		string text = string_0.Substring(9);
		if (!text.StartsWith("Core.", StringComparison.OrdinalIgnoreCase))
		{
			string text2 = fqECjwpO8cY(text).FirstOrDefault().Name ?? "";
			if (!string.IsNullOrEmpty(text2) && KEICNcCILrj(typeof(FoundationStepAnchorSettings), text2) != null)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private static int lcdCjhkLnG7(FoundationSlabDetailingViewModel vm, FoundationGroupModel? foundationGroupModel_0, JObject mutObj, int int_0, out string? string_0, out string? string_1, FoundationItemModel? efj1Pjn2Mp6NNsuaeNp6_0 = null)
	{
		string_0 = null;
		string_1 = null;
		string text;
		string text2;
		JToken jToken;
		string text3;
		object obj;
		string text4;
		string text5;
		object obj2;
		object obj3;
		object obj4;
		string text7;
		object obj5;
		if (mutObj != null)
		{
			text = (mutObj.Value<string>("op") ?? "set").Trim().ToLowerInvariant();
			text2 = (mutObj.Value<string>("path") ?? "").Trim();
			jToken = mutObj["value"] ?? mutObj["fields"] ?? mutObj["overrides"];
			if (!string.IsNullOrEmpty(text2))
			{
				obj = ((object)foundationGroupModel_0) ?? ((object)vm);
				text3 = text2;
				if (text3.StartsWith("VM.", StringComparison.OrdinalIgnoreCase))
				{
					obj = vm;
					text3 = text3.Substring(3);
				}
				else if (!text3.StartsWith("Model.", StringComparison.OrdinalIgnoreCase))
				{
					if (text3.StartsWith("Settings.", StringComparison.OrdinalIgnoreCase))
					{
						text4 = text3.Substring(9);
						text3 = text4;
						if (!text4.StartsWith("Core.", StringComparison.OrdinalIgnoreCase))
						{
							text5 = fqECjwpO8cY(text4).FirstOrDefault().Name ?? "";
							if (string.IsNullOrEmpty(text5) || !(KEICNcCILrj(typeof(FoundationStepAnchorSettings), text5) != null))
							{
								goto IL_011d;
							}
							if (foundationGroupModel_0 != null)
							{
								obj2 = foundationGroupModel_0.CoreRebarSettings;
								if (obj2 != null)
								{
									goto IL_01e0;
								}
							}
							else
							{
								obj2 = null;
							}
							obj2 = vm.CoreRebarSettings;
							goto IL_01e0;
						}
						if (foundationGroupModel_0 == null)
						{
							obj3 = null;
						}
						else
						{
							obj3 = foundationGroupModel_0.CoreRebarSettings;
							if (obj3 != null)
							{
								goto IL_0795;
							}
						}
						obj3 = vm.CoreRebarSettings;
						goto IL_0795;
					}
					if (!text3.StartsWith("TitleBlock.", StringComparison.OrdinalIgnoreCase))
					{
						if (text3.StartsWith("SelectedRevitTitleBlock.", StringComparison.OrdinalIgnoreCase))
						{
							obj = vm.SelectedRevitTitleBlock;
							text3 = text3.Substring(24);
						}
						else if (text3.StartsWith("Schedule.", StringComparison.OrdinalIgnoreCase))
						{
							string text6 = text3.Substring(9);
							if (text6.StartsWith("Rows", StringComparison.OrdinalIgnoreCase))
							{
								obj = vm;
								text3 = "ShopScheduleRows" + text6.Substring(4);
							}
							else
							{
								obj = vm.FoundationScheduleManagerVM;
								text3 = text6;
							}
						}
						else if (!text3.StartsWith("Schedule[", StringComparison.OrdinalIgnoreCase))
						{
							if (text3.StartsWith("FoundationScheduleManagerVM.", StringComparison.OrdinalIgnoreCase))
							{
								obj = vm.FoundationScheduleManagerVM;
								text3 = text3.Substring(28);
							}
							else if (!text3.StartsWith("Group.", StringComparison.OrdinalIgnoreCase))
							{
								if (text3.StartsWith("Foundation.", StringComparison.OrdinalIgnoreCase))
								{
									obj4 = efj1Pjn2Mp6NNsuaeNp6_0;
									if (obj4 == null)
									{
										if (foundationGroupModel_0 != null)
										{
											ObservableCollection<FoundationItemModel> foundations = foundationGroupModel_0.Foundations;
											if (foundations == null)
											{
												obj4 = null;
											}
											else
											{
												obj4 = foundations.FirstOrDefault();
												if (obj4 != null)
												{
													goto IL_05c2;
												}
											}
										}
										else
										{
											obj4 = null;
										}
										obj4 = vm.SelectedFoundation;
									}
									goto IL_05c2;
								}
								text7 = fqECjwpO8cY(text3).FirstOrDefault().Name ?? "";
								if (foundationGroupModel_0 == null || string.IsNullOrEmpty(text7) || !XpvCNj5NVJo(foundationGroupModel_0, text7))
								{
									obj5 = efj1Pjn2Mp6NNsuaeNp6_0;
									if (obj5 == null)
									{
										if (foundationGroupModel_0 == null)
										{
											obj5 = null;
										}
										else
										{
											ObservableCollection<FoundationItemModel> foundations2 = foundationGroupModel_0.Foundations;
											if (foundations2 != null)
											{
												obj5 = foundations2.FirstOrDefault();
												if (obj5 != null)
												{
													goto IL_019b;
												}
											}
											else
											{
												obj5 = null;
											}
										}
										obj5 = vm.SelectedFoundation;
									}
									goto IL_019b;
								}
								obj = foundationGroupModel_0;
							}
							else
							{
								obj = foundationGroupModel_0 ?? vm.SelectedGroup;
								text3 = text3.Substring(6);
							}
						}
						else
						{
							obj = vm;
							text3 = "ShopScheduleRows" + text3.Substring(8);
						}
					}
					else
					{
						obj = vm.SelectedRevitTitleBlock;
						text3 = text3.Substring(11);
					}
				}
				else
				{
					obj = vm.Model;
					text3 = text3.Substring(6);
				}
				goto IL_008f;
			}
			string_1 = "Thieu 'path' trong phan tu mutations[].";
			return 0;
		}
		return 0;
		IL_05c2:
		obj = obj4;
		text3 = text3.Substring(11);
		goto IL_008f;
		IL_011d:
		obj = ((string.IsNullOrEmpty(text5) || !(KEICNcCILrj(typeof(FoundationSlabDetailingViewModel), text5) == null) || !(KEICNcCILrj(typeof(FoundationSlabModel), text5) != null)) ? ((ObservableObject)vm) : ((ObservableObject)vm.Model));
		goto IL_008f;
		IL_008f:
		if (obj == null)
		{
			string_1 = "Khong tim thay doi tuong goc cho path '" + text2 + "'.";
			return 0;
		}
		List<mju5J6RV6skmJwJgh7v3> list = fqECjwpO8cY(text3);
		if (list.Count != 0)
		{
			List<object> list2 = new List<object> { obj };
			for (int i = 0; i < list.Count - 1; i++)
			{
				List<object> list3 = new List<object>();
				foreach (object item in list2)
				{
					if (item == null)
					{
						continue;
					}
					object obj6 = ndlCNNmjfJa(item, list[i].Name);
					if (obj6 == null)
					{
						continue;
					}
					if (!list[i].LKMRVrgqP1T)
					{
						list3.Add(obj6);
						continue;
					}
					foreach (object item2 in jhmCjQ0mPVb(obj6 as IEnumerable, list[i].C5sRVXesEWB, int_0))
					{
						if (item2 != null)
						{
							list3.Add(item2);
						}
					}
				}
				list2 = list3;
			}
			if (list2.Count == 0)
			{
				string_0 = "0 khop cho path '" + text2 + "' (bo qua an toan).";
				return 0;
			}
			mju5J6RV6skmJwJgh7v3 mju5J6RV6skmJwJgh7v4 = list[list.Count - 1];
			int num = 0;
			switch (text)
			{
			case "add":
			case "insert":
				foreach (object item3 in list2)
				{
					object obj7 = ((!string.IsNullOrEmpty(mju5J6RV6skmJwJgh7v4.Name)) ? ndlCNNmjfJa(item3, mju5J6RV6skmJwJgh7v4.Name) : item3);
					if (obj7 is IList list5)
					{
						Type type = uZTCNZ3YuOX(obj7.GetType());
						List<JToken> list6;
						if (jToken is JArray source && type != typeof(Tuple<int, int>))
						{
							list6 = source.ToList();
						}
						else
						{
							list6 = ((jToken != null) ? new List<JToken> { jToken } : new List<JToken>());
						}
						if (list6.Count == 0)
						{
							string_1 = $"Thieu 'value' de {text} vao '{text2}'.";
							return 0;
						}
						JToken? jToken2 = mutObj["insert_index"];
						int? num2 = ((jToken2 != null) ? jToken2.Value<int?>() : ((int?)null));
						foreach (JToken item4 in list6)
						{
							object obj8 = IulCjywCheR(vm, type, item4, mju5J6RV6skmJwJgh7v4.Name, out string error);
							if (!string.IsNullOrEmpty(error) || obj8 == null)
							{
								string_1 = error ?? ("Khong khoi tao duoc phan tu kieu " + type.Name + ".");
								return 0;
							}
							if (!num2.HasValue || num2.Value < 0 || num2.Value > list5.Count)
							{
								list5.Add(obj8);
							}
							else
							{
								list5.Insert(num2.Value, obj8);
								num2 = num2.Value + 1;
							}
							num++;
						}
						continue;
					}
					string_1 = $"Target '{text2}' khong phai danh sach IList de thuc hien '{text}'.";
					return 0;
				}
				string_0 = $"{text.ToUpperInvariant()} {num} phan tu vao '{text2}'.";
				return num;
			case "remove":
			case "delete":
				foreach (object item5 in list2)
				{
					if (!(ndlCNNmjfJa(item5, mju5J6RV6skmJwJgh7v4.Name) is IList list8))
					{
						continue;
					}
					if (!mju5J6RV6skmJwJgh7v4.LKMRVrgqP1T)
					{
						num += list8.Count;
						list8.Clear();
						continue;
					}
					List<object> list9 = jhmCjQ0mPVb(list8, mju5J6RV6skmJwJgh7v4.C5sRVXesEWB, int_0);
					for (int num3 = list8.Count - 1; num3 >= 0; num3--)
					{
						if (list9.Contains(list8[num3]))
						{
							list8.RemoveAt(num3);
							num++;
						}
					}
				}
				string_0 = $"REMOVE {num} phan tu khop '{text2}'.";
				return num;
			default:
				foreach (object item6 in list2)
				{
					if (mju5J6RV6skmJwJgh7v4.LKMRVrgqP1T)
					{
						foreach (object item7 in jhmCjQ0mPVb(ndlCNNmjfJa(item6, mju5J6RV6skmJwJgh7v4.Name) as IEnumerable, mju5J6RV6skmJwJgh7v4.C5sRVXesEWB, int_0))
						{
							if (item7 != null && jToken is JObject jobject_2)
							{
								num += E64CjrYM5dQ(vm, item7, jobject_2);
							}
						}
						continue;
					}
					object obj10 = ndlCNNmjfJa(item6, mju5J6RV6skmJwJgh7v4.Name);
					if (!(jToken is JObject jobject_3) || obj10 == null || ijbCNPJxBoB(obj10.GetType()))
					{
						if (!xoRCjXQNsZ5(vm, item6, mju5J6RV6skmJwJgh7v4.Name, jToken, out string error2))
						{
							string_1 = error2;
							return 0;
						}
						num++;
					}
					else
					{
						num += E64CjrYM5dQ(vm, obj10, jobject_3);
					}
				}
				string_0 = $"SET '{text2}' ({num} cap nhat).";
				return num;
			case "clone":
				foreach (object item8 in list2)
				{
					if (!(ndlCNNmjfJa(item8, mju5J6RV6skmJwJgh7v4.Name) is IList list7))
					{
						continue;
					}
					foreach (object item9 in (!mju5J6RV6skmJwJgh7v4.LKMRVrgqP1T) ? list7.Cast<object>().ToList() : jhmCjQ0mPVb(list7, mju5J6RV6skmJwJgh7v4.C5sRVXesEWB, int_0))
					{
						if (item9 == null)
						{
							continue;
						}
						object obj9 = HkcCjSO0dXS(item9);
						if (obj9 != null)
						{
							if (jToken is JObject jobject_)
							{
								E64CjrYM5dQ(vm, obj9, jobject_);
							}
							list7.Add(obj9);
							num++;
						}
					}
				}
				string_0 = $"CLONE {num} phan tu tai '{text2}'.";
				return num;
			case "clear":
				foreach (object item10 in list2)
				{
					if (((!string.IsNullOrEmpty(mju5J6RV6skmJwJgh7v4.Name)) ? ndlCNNmjfJa(item10, mju5J6RV6skmJwJgh7v4.Name) : item10) is IList list4)
					{
						num += list4.Count;
						list4.Clear();
					}
				}
				string_0 = $"CLEAR {num} phan tu tai '{text2}'.";
				return num;
			}
		}
		string_1 = "Path '" + text2 + "' khong hop le.";
		return 0;
		IL_01f3:
		object obj11;
		obj = obj11;
		goto IL_008f;
		IL_0795:
		obj = obj3;
		text3 = text4.Substring(5);
		goto IL_008f;
		IL_019b:
		FoundationItemModel foundationItemModel = (FoundationItemModel)obj5;
		if (foundationItemModel != null && !string.IsNullOrEmpty(text7) && XpvCNj5NVJo(foundationItemModel, text7))
		{
			obj = foundationItemModel;
		}
		else
		{
			obj = ((vm.Model == null || string.IsNullOrEmpty(text7) || !XpvCNj5NVJo(vm.Model, text7)) ? ((ObservableObject)vm) : ((ObservableObject)vm.Model));
		}
		goto IL_008f;
		IL_01e0:
		if (obj2 == null)
		{
			goto IL_011d;
		}
		if (foundationGroupModel_0 == null)
		{
			obj11 = null;
		}
		else
		{
			obj11 = foundationGroupModel_0.CoreRebarSettings;
			if (obj11 != null)
			{
				goto IL_01f3;
			}
		}
		obj11 = vm.CoreRebarSettings;
		goto IL_01f3;
	}

	private static List<mju5J6RV6skmJwJgh7v3> fqECjwpO8cY(string string_0)
	{
		List<mju5J6RV6skmJwJgh7v3> list = new List<mju5J6RV6skmJwJgh7v3>();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			int i = 0;
			int length = string_0.Length;
			while (i < length)
			{
				for (; i < length && string_0[i] == '.'; i++)
				{
				}
				if (i >= length)
				{
					break;
				}
				int num = i;
				for (; i < length && string_0[i] != '.' && string_0[i] != '['; i++)
				{
				}
				string name = string_0.Substring(num, i - num).Trim();
				bool lKMRVrgqP1T = false;
				string c5sRVXesEWB = null;
				if (i < length && string_0[i] == '[')
				{
					lKMRVrgqP1T = true;
					i++;
					int num2 = 1;
					int num3 = i;
					bool flag = false;
					char c = '\0';
					while (i < length && num2 > 0)
					{
						char c2 = string_0[i];
						if ((c2 == '\'' || c2 == '"') && (i == 0 || string_0[i - 1] != '\\'))
						{
							if (flag)
							{
								if (c2 == c)
								{
									flag = false;
								}
							}
							else
							{
								flag = true;
								c = c2;
							}
						}
						else if (!flag)
						{
							if (c2 != '[')
							{
								if (c2 == ']')
								{
									num2--;
								}
							}
							else
							{
								num2++;
							}
						}
						if (num2 > 0)
						{
							i++;
						}
					}
					c5sRVXesEWB = string_0.Substring(num3, i - num3).Trim();
					if (i < length && string_0[i] == ']')
					{
						i++;
					}
				}
				list.Add(new mju5J6RV6skmJwJgh7v3
				{
					Name = name,
					LKMRVrgqP1T = lKMRVrgqP1T,
					C5sRVXesEWB = c5sRVXesEWB
				});
			}
			return list;
		}
		return list;
	}

	private static List<object> jhmCjQ0mPVb(IEnumerable? ienumerable_0, string? string_0, int int_0)
	{
		List<object> list = new List<object>();
		if (ienumerable_0 != null)
		{
			List<object> list2 = ienumerable_0.Cast<object>().ToList();
			if (list2.Count != 0)
			{
				if (string.IsNullOrWhiteSpace(string_0) || string_0 == "*")
				{
					return list2;
				}
				if (!int.TryParse(string_0, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					string[] array = string_0.Split(new string[1] { "||" }, StringSplitOptions.RemoveEmptyEntries);
					for (int i = 0; i < list2.Count; i++)
					{
						object obj = list2[i];
						if (obj == null)
						{
							continue;
						}
						bool flag = false;
						string[] array2 = array;
						for (int j = 0; j < array2.Length; j++)
						{
							string[] array3 = array2[j].Split(new string[1] { "&&" }, StringSplitOptions.RemoveEmptyEntries);
							bool flag2 = true;
							string[] array4 = array3;
							foreach (string text in array4)
							{
								if (!xBJCj6T0gmY(obj, i, text.Trim()))
								{
									flag2 = false;
									break;
								}
							}
							if (flag2)
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							list.Add(obj);
						}
					}
					return list;
				}
				int num = ((result >= 0) ? (result - ((int_0 == 1) ? 1 : 0)) : (list2.Count + result));
				if (num >= 0 && num < list2.Count)
				{
					list.Add(list2[num]);
				}
				return list;
			}
			return list;
		}
		return list;
	}

	private static bool xBJCj6T0gmY(object object_1, int int_0, string string_0)
	{
		string text2;
		string text3;
		object obj;
		double result2;
		double result3;
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			Match match = Regex.Match(string_0, "^([A-Za-z0-9_]+)\\s*(==|!=|>=|<=|~=|~=|>|<|=)\\s*(.+)$");
			if (!match.Success)
			{
				return false;
			}
			string text = match.Groups[1].Value.Trim();
			text2 = match.Groups[2].Value.Trim();
			text3 = match.Groups[3].Value.Trim().Trim('\'', '"');
			if (string.Equals(text, "Index0", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "ItemIndex", StringComparison.OrdinalIgnoreCase))
			{
				obj = int_0;
			}
			else
			{
				obj = ((string.Equals(text, "Number", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "GroupNumber", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "FoundationNumber", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "PileNumber", StringComparison.OrdinalIgnoreCase)) ? ((object)(int_0 + 1)) : ndlCNNmjfJa(object_1, text));
			}
			if (obj != null)
			{
				if (obj is bool flag && bool.TryParse(text3, out var result))
				{
					if (text2 == "!=")
					{
						return flag != result;
					}
					return flag == result;
				}
				if (double.TryParse(Convert.ToString(obj, CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, out result2) && double.TryParse(text3, NumberStyles.Float, CultureInfo.InvariantCulture, out result3) && text2 != null)
				{
					int length = text2.Length;
					if (length == 1)
					{
						switch (text2[0])
						{
						case '>':
							return result2 > result3;
						case '=':
							goto IL_02e0;
						case '<':
							return result2 < result3;
						}
					}
					else if (length == 2)
					{
						switch (text2[0])
						{
						case '!':
							if (text2 == "!=")
							{
								return Math.Abs(result2 - result3) >= 0.0001;
							}
							break;
						case '<':
							if (text2 == "<=")
							{
								return result2 <= result3 + 0.0001;
							}
							break;
						case '=':
							goto IL_02cf;
						case '>':
							if (text2 == ">=")
							{
								return result2 >= result3 - 0.0001;
							}
							break;
						}
					}
				}
				goto IL_004a;
			}
			bool flag2 = string.Equals(text3, "null", StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(text3);
			if (!(text2 == "==") && !(text2 == "="))
			{
				return !flag2;
			}
			return flag2;
		}
		return true;
		IL_02e0:
		return Math.Abs(result2 - result3) < 0.0001;
		IL_004a:
		string text4 = obj.ToString() ?? "";
		if (!(text2 == "~="))
		{
			if (text2 == "!=")
			{
				return !string.Equals(text4, text3, StringComparison.OrdinalIgnoreCase);
			}
			return string.Equals(text4, text3, StringComparison.OrdinalIgnoreCase);
		}
		return text4.IndexOf(text3, StringComparison.OrdinalIgnoreCase) >= 0;
		IL_02cf:
		if (!(text2 == "=="))
		{
			goto IL_004a;
		}
		goto IL_02e0;
	}

	private static int E64CjrYM5dQ(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, object object_1, JObject jobject_0)
	{
		if (object_1 == null || jobject_0 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (JProperty item in jobject_0.Properties())
		{
			if (xoRCjXQNsZ5(foundationSlabDetailingViewModel_0, object_1, item.Name, item.Value, out string _))
			{
				num++;
			}
		}
		return num;
	}

	private static bool xoRCjXQNsZ5(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, object object_1, string string_0, JToken? valTok, out string? error)
	{
		error = null;
		if (object_1 == null || string.IsNullOrWhiteSpace(string_0))
		{
			error = "Target hoac ten thuoc tinh rong.";
			return false;
		}
		if (!(object_1 is FoundationRebarSetting jt3YOJnfIaibehPx7HOP_) || !VdKCj0dFXFf(foundationSlabDetailingViewModel_0, jt3YOJnfIaibehPx7HOP_, string_0, valTok))
		{
			if (object_1 is FoundationReinforceZone q8rRXcnfF63YPZ8gUTJW_ && uyxCj2QwZPK(foundationSlabDetailingViewModel_0, q8rRXcnfF63YPZ8gUTJW_, string_0, valTok))
			{
				return true;
			}
			Type type = object_1.GetType();
			PropertyInfo propertyInfo = KEICNcCILrj(type, string_0);
			if (propertyInfo != null && propertyInfo.CanWrite)
			{
				if (HrdCjfh9PtN(foundationSlabDetailingViewModel_0, valTok, propertyInfo.PropertyType, out object object_2, out error))
				{
					propertyInfo.SetValue(object_1, object_2, null);
					if (!(object_1 is FoundationRebarSetting foundationRebarSetting2) || !string.Equals(propertyInfo.Name, "Quantity", StringComparison.OrdinalIgnoreCase) || foundationRebarSetting2.Layer != FoundationRebarLayer.SideHorizontal)
					{
						if (object_1 is FoundationRebarSetting foundationRebarSetting3 && string.Equals(propertyInfo.Name, "WingQuantity", StringComparison.OrdinalIgnoreCase) && foundationRebarSetting3.Layer == FoundationRebarLayer.SideHorizontal)
						{
							foundationRebarSetting3.Quantity = foundationRebarSetting3.WingQuantity;
						}
					}
					else
					{
						foundationRebarSetting2.WingQuantity = foundationRebarSetting2.Quantity;
					}
					return true;
				}
				return false;
			}
			FieldInfo fieldInfo = kARCNTt2OyJ(type, string_0);
			if (fieldInfo != null)
			{
				if (!HrdCjfh9PtN(foundationSlabDetailingViewModel_0, valTok, fieldInfo.FieldType, out object object_3, out error))
				{
					return false;
				}
				fieldInfo.SetValue(object_1, object_3);
				return true;
			}
			error = $"Khong tim thay thuoc tinh/truong ghi duoc '{string_0}' tren kieu '{type.Name}'.";
			return false;
		}
		return true;
	}

	private static bool VdKCj0dFXFf(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, FoundationRebarSetting foundationRebarSetting_0, string string_0, JToken? valTok)
	{
		if (valTok == null)
		{
			return false;
		}
		string text = RSsCN3BhXHS(string_0);
		if ((!(text == "spec") && !(text == "rebarspec")) || !FoundationWindowMcpTools.VctCm1JaWu3(valTok.ToString(), out var string_1, out var double_, out var int_))
		{
			switch (text)
			{
			default:
				return false;
			case "bendlengthmm":
				foundationRebarSetting_0.BendLength = Convert.ToDouble(valTok.ToString(), CultureInfo.InvariantCulture);
				foundationRebarSetting_0.BendEnabled = foundationRebarSetting_0.BendLength > 0.0;
				return true;
			case "bendlengthinnermm":
				foundationRebarSetting_0.BendLengthInner = Convert.ToDouble(valTok.ToString(), CultureInfo.InvariantCulture);
				return true;
			case "spacingmm":
				foundationRebarSetting_0.Spacing = Convert.ToDouble(valTok.ToString(), CultureInfo.InvariantCulture);
				return true;
			case "diameter":
			case "diametermm":
			case "dia":
				foundationRebarSetting_0.Diameter = GP6CNxQOU0D(foundationSlabDetailingViewModel_0, valTok.ToString());
				return true;
			}
		}
		if (!string.IsNullOrEmpty(string_1))
		{
			foundationRebarSetting_0.Diameter = GP6CNxQOU0D(foundationSlabDetailingViewModel_0, string_1);
		}
		if (!(double_ <= 0.0))
		{
			foundationRebarSetting_0.Spacing = double_;
		}
		if (int_ > 0)
		{
			foundationRebarSetting_0.Quantity = int_;
			if (foundationRebarSetting_0.Layer == FoundationRebarLayer.SideHorizontal)
			{
				foundationRebarSetting_0.WingQuantity = int_;
			}
		}
		foundationRebarSetting_0.IsEnabled = true;
		return true;
	}

	private static bool uyxCj2QwZPK(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, FoundationReinforceZone foundationReinforceZone_0, string string_0, JToken? valTok)
	{
		if (valTok != null)
		{
			string text = RSsCN3BhXHS(string_0);
			if ((text == "spec" || text == "rebarspec") && FoundationWindowMcpTools.VctCm1JaWu3(valTok.ToString(), out var string_1, out var double_, out var _))
			{
				if (!string.IsNullOrEmpty(string_1))
				{
					string diameterY = (foundationReinforceZone_0.DiameterX = GP6CNxQOU0D(foundationSlabDetailingViewModel_0, string_1));
					foundationReinforceZone_0.DiameterY = diameterY;
				}
				if (!(double_ <= 0.0))
				{
					foundationReinforceZone_0.Spacing = double_;
				}
				foundationReinforceZone_0.IsEnabled = true;
				return true;
			}
			if (!(text == "diameter"))
			{
				if (text == "spacingmm")
				{
					foundationReinforceZone_0.Spacing = Convert.ToDouble(valTok.ToString(), CultureInfo.InvariantCulture);
					return true;
				}
				return false;
			}
			string diameterY2 = (foundationReinforceZone_0.DiameterX = GP6CNxQOU0D(foundationSlabDetailingViewModel_0, valTok.ToString()));
			foundationReinforceZone_0.DiameterY = diameterY2;
			return true;
		}
		return false;
	}

	private static bool HrdCjfh9PtN(FoundationSlabDetailingViewModel vm, object? object_1, Type targetType, out object? object_2, out string? string_0)
	{
		object_2 = null;
		string_0 = null;
		Type type = Nullable.GetUnderlyingType(targetType) ?? targetType;
		if (object_1 != null && ((JToken)object_1).Type != JTokenType.Null)
		{
			try
			{
				if (!(type == typeof(string)))
				{
					if (!(type == typeof(bool)))
					{
						if (!(type == typeof(int)))
						{
							if (!(type == typeof(long)))
							{
								if (type == typeof(double))
								{
									object_2 = Convert.ToDouble(object_1.ToString(), CultureInfo.InvariantCulture);
									return true;
								}
								if (type == typeof(decimal))
								{
									object_2 = Convert.ToDecimal(object_1.ToString(), CultureInfo.InvariantCulture);
									return true;
								}
								if (type.IsEnum)
								{
									if (((JToken)object_1).Type != JTokenType.Integer)
									{
										string text = object_1.ToString().Trim();
										string[] names = Enum.GetNames(type);
										foreach (string text2 in names)
										{
											if (string.Equals(text2, text, StringComparison.OrdinalIgnoreCase) || string.Equals(RSsCN3BhXHS(text2), RSsCN3BhXHS(text), StringComparison.OrdinalIgnoreCase))
											{
												object_2 = Enum.Parse(type, text2);
												return true;
											}
										}
										string_0 = $"Gia tri '{text}' khong khop Enum {type.Name} [{string.Join(", ", Enum.GetNames(type))}].";
										return false;
									}
									object_2 = Enum.ToObject(type, ((IEnumerable<JToken>)object_1).Value<int>());
									return true;
								}
								if (type == typeof(ElementId))
								{
									long num = Convert.ToInt64(object_1.ToString(), CultureInfo.InvariantCulture);
									object_2 = ((num > 0L) ? ElementIdCompat.pgWnAK5KghJ(num) : ElementId.InvalidElementId);
									return true;
								}
								if (type == typeof(XYZ))
								{
									if (object_1 is JArray { Count: >=3 } jArray)
									{
										object_2 = new XYZ(jArray[0].Value<double>(), jArray[1].Value<double>(), jArray[2].Value<double>());
										return true;
									}
									if (object_1 is JObject jObject)
									{
										JToken? jToken = jObject["X"];
										double x;
										if (jToken != null)
										{
											x = jToken.Value<double>();
										}
										else
										{
											JToken? jToken2 = jObject["x"];
											x = ((jToken2 == null) ? 0.0 : jToken2.Value<double>());
										}
										JToken? jToken3 = jObject["Y"];
										double y;
										if (jToken3 == null)
										{
											JToken? jToken4 = jObject["y"];
											y = ((jToken4 == null) ? 0.0 : jToken4.Value<double>());
										}
										else
										{
											y = jToken3.Value<double>();
										}
										JToken? jToken5 = jObject["Z"];
										double z;
										if (jToken5 == null)
										{
											JToken? jToken6 = jObject["z"];
											z = ((jToken6 != null) ? jToken6.Value<double>() : 0.0);
										}
										else
										{
											z = jToken5.Value<double>();
										}
										object_2 = new XYZ(x, y, z);
										return true;
									}
								}
								if (!(type == typeof(List<(double, double)>)))
								{
									if (type == typeof(TitleBlockMetrics))
									{
										string text3 = object_1.ToString().Trim();
										if (vm.AvailableRevitTitleBlocks != null)
										{
											TitleBlockMetrics titleBlockMetrics2 = null;
											foreach (TitleBlockMetrics availableRevitTitleBlock in vm.AvailableRevitTitleBlocks)
											{
												if (availableRevitTitleBlock != null)
												{
													if (string.Equals(availableRevitTitleBlock.DisplayName, text3, StringComparison.OrdinalIgnoreCase) || availableRevitTitleBlock.SymbolId.HRlnAakAwKx().ToString(CultureInfo.InvariantCulture) == text3)
													{
														titleBlockMetrics2 = availableRevitTitleBlock;
														break;
													}
													if (titleBlockMetrics2 == null && ((availableRevitTitleBlock.DisplayName ?? "").IndexOf(text3, StringComparison.OrdinalIgnoreCase) >= 0 || (availableRevitTitleBlock.TypeName ?? "").IndexOf(text3, StringComparison.OrdinalIgnoreCase) >= 0))
													{
														titleBlockMetrics2 = availableRevitTitleBlock;
													}
												}
											}
											if (titleBlockMetrics2 != null)
											{
												object_2 = titleBlockMetrics2;
												return true;
											}
										}
									}
									if (type == typeof(FoundationSheetOption))
									{
										string text4 = object_1.ToString().Trim();
										if (vm.AvailableSheets != null)
										{
											FoundationSheetOption foundationSheetOption = null;
											foreach (FoundationSheetOption availableSheet in vm.AvailableSheets)
											{
												if (availableSheet != null)
												{
													if ((string.Equals(text4, "new", StringComparison.OrdinalIgnoreCase) || string.Equals(text4, "auto", StringComparison.OrdinalIgnoreCase)) && availableSheet.IsCreateNew)
													{
														foundationSheetOption = availableSheet;
														break;
													}
													if (string.Equals(availableSheet.SheetNumber, text4, StringComparison.OrdinalIgnoreCase) || string.Equals(availableSheet.DisplayName, text4, StringComparison.OrdinalIgnoreCase) || availableSheet.SheetId.HRlnAakAwKx().ToString(CultureInfo.InvariantCulture) == text4)
													{
														foundationSheetOption = availableSheet;
														break;
													}
													if (foundationSheetOption == null && (availableSheet.DisplayName ?? "").IndexOf(text4, StringComparison.OrdinalIgnoreCase) >= 0)
													{
														foundationSheetOption = availableSheet;
													}
												}
											}
											if (foundationSheetOption != null)
											{
												object_2 = foundationSheetOption;
												return true;
											}
										}
									}
									if (type == typeof(FoundationGroupModel) && vm.Model?.FoundationGroups != null)
									{
										string q = object_1.ToString().Trim();
										object_2 = vm.Model.FoundationGroups.FirstOrDefault((FoundationGroupModel g) =>
										{
											if (g == null)
											{
												return false;
											}
											return string.Equals(g.Name, q, StringComparison.OrdinalIgnoreCase) || g.Index.ToString(CultureInfo.InvariantCulture) == q;
										});
										if (object_2 != null)
										{
											return true;
										}
									}
									if (type == typeof(FoundationItemModel) && vm.Model?.FoundationList != null)
									{
										string q2 = object_1.ToString().Trim();
										object_2 = vm.Model.FoundationList.FirstOrDefault((FoundationItemModel f) =>
										{
											if (f == null)
											{
												return false;
											}
											return string.Equals(f.Mark, q2, StringComparison.OrdinalIgnoreCase) || (f.FoundationElement != null && f.FoundationElement.Id.HRlnAakAwKx().ToString(CultureInfo.InvariantCulture) == q2);
										});
										if (object_2 != null)
										{
											return true;
										}
									}
									object_2 = ((JToken)object_1).ToObject(targetType);
									return true;
								}
								object_2 = qEECjIUQ1ON(object_1);
								return true;
							}
							object_2 = Convert.ToInt64(object_1.ToString(), CultureInfo.InvariantCulture);
							return true;
						}
						object_2 = (int)Math.Round(Convert.ToDouble(object_1.ToString(), CultureInfo.InvariantCulture));
						return true;
					}
					object_2 = ((((JToken)object_1).Type != JTokenType.Boolean) ? bool.Parse(object_1.ToString().Trim()) : ((IEnumerable<JToken>)object_1).Value<bool>());
					return true;
				}
				object_2 = object_1.ToString();
				return true;
			}
			catch (Exception ex)
			{
				string_0 = $"Khong the chuyen gia tri '{(JToken)object_1}' sang kieu {targetType.Name}: {ex.Message}";
				return false;
			}
		}
		if (!targetType.IsValueType || Nullable.GetUnderlyingType(targetType) != null)
		{
			object_2 = null;
			return true;
		}
		object_2 = Activator.CreateInstance(targetType);
		return true;
	}

	private static List<(double, double)> qEECjIUQ1ON(object object_1)
	{
		List<(double, double)> list = new List<(double, double)>();
		if (object_1 is JArray jArray)
		{
			foreach (JToken item3 in jArray)
			{
				if (!(item3 is JArray { Count: >=2 } jArray2))
				{
					if (item3 is JObject jObject)
					{
						JToken? jToken = jObject["X"];
						double item;
						if (jToken != null)
						{
							item = jToken.Value<double>();
						}
						else
						{
							JToken? jToken2 = jObject["x"];
							item = ((jToken2 == null) ? 0.0 : jToken2.Value<double>());
						}
						JToken? jToken3 = jObject["Y"];
						double item2;
						if (jToken3 != null)
						{
							item2 = jToken3.Value<double>();
						}
						else
						{
							JToken? jToken4 = jObject["y"];
							item2 = ((jToken4 == null) ? 0.0 : jToken4.Value<double>());
						}
						list.Add((item, item2));
					}
				}
				else
				{
					list.Add((jArray2[0].Value<double>(), jArray2[1].Value<double>()));
				}
			}
		}
		return list;
	}

	private static object? IulCjywCheR(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, Type type_0, object object_1, string? collectionPropName, out string? error)
	{
		error = null;
		if (type_0 == null || type_0 == typeof(object))
		{
			error = "Khong xac dinh duoc kieu phan tu cua danh sach.";
			return null;
		}
		if (!ijbCNPJxBoB(type_0))
		{
			object obj = Activator.CreateInstance(type_0);
			if (obj != null)
			{
				if (obj is FoundationRebarSetting foundationRebarSetting2 && !string.IsNullOrEmpty(collectionPropName))
				{
					if (collectionPropName.IndexOf("TopRebar", StringComparison.OrdinalIgnoreCase) < 0)
					{
						if (collectionPropName.IndexOf("BottomRebar", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							foundationRebarSetting2.Layer = FoundationRebarLayer.Bottom;
						}
						else if (collectionPropName.IndexOf("SideHorizontal", StringComparison.OrdinalIgnoreCase) < 0)
						{
							if (collectionPropName.IndexOf("SideVertical", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								foundationRebarSetting2.Layer = FoundationRebarLayer.SideVertical;
							}
						}
						else
						{
							foundationRebarSetting2.Layer = FoundationRebarLayer.SideHorizontal;
						}
					}
					else
					{
						foundationRebarSetting2.Layer = FoundationRebarLayer.Top;
					}
				}
				if (object_1 is JObject jobject_)
				{
					E64CjrYM5dQ(foundationSlabDetailingViewModel_0, obj, jobject_);
				}
				return obj;
			}
			error = "Khong tao duoc instance kieu " + type_0.Name + ".";
			return null;
		}
		HrdCjfh9PtN(foundationSlabDetailingViewModel_0, object_1, type_0, out object object_2, out error);
		return object_2;
	}

	private static object? HkcCjSO0dXS(object object_1)
	{
		if (!(object_1 is FoundationRebarSetting foundationRebarSetting2))
		{
			if (object_1 is FoundationReinforceZone foundationReinforceZone2)
			{
				return foundationReinforceZone2.vMknfdEeM6W();
			}
			if (!(object_1 is FoundationChairSetting foundationChairSetting2))
			{
				if (object_1 is FoundationMeshLayerSetting foundationMeshLayerSetting2)
				{
					return foundationMeshLayerSetting2.YbrnyPikfXR();
				}
				if (object_1 is FoundationStepAnchorSettings foundationStepAnchorSettings)
				{
					return foundationStepAnchorSettings.vM0nyHi60Jh();
				}
				return JsonConvert.DeserializeObject(JsonConvert.SerializeObject(object_1), object_1.GetType());
			}
			return foundationChairSetting2.kn7nIlwQIQb();
		}
		return foundationRebarSetting2.rnZnfWLw1mo();
	}

	private static List<string> JS8CjWqblG7(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, FoundationGroupModel foundationGroupModel_0)
	{
		List<string> TWVRnPSMvyk = new List<string>();
		FoundationItemModel TeWRnRRU7UL;
		double L;
		double W;
		double H;
		double JuERnZMEYeb;
		double EwdRn3hXB0Y;
		double LHhRnDNVyV5;
		bool vCuRnbyHnv8;
		double XGjRnvIbtrm;
		if (foundationGroupModel_0 != null)
		{
			TeWRnRRU7UL = foundationGroupModel_0.Foundations?.FirstOrDefault();
			if (TeWRnRRU7UL != null && !(TeWRnRRU7UL.Length <= 0.0))
			{
				L = TeWRnRRU7UL.Length;
			}
			else
			{
				L = ((foundationGroupModel_0.Length <= 0.0) ? 1500.0 : foundationGroupModel_0.Length);
			}
			if (TeWRnRRU7UL != null && !(TeWRnRRU7UL.Width <= 0.0))
			{
				W = TeWRnRRU7UL.Width;
			}
			else
			{
				W = ((foundationGroupModel_0.Width <= 0.0) ? 1500.0 : foundationGroupModel_0.Width);
			}
			if (TeWRnRRU7UL != null && !(TeWRnRRU7UL.Thickness <= 0.0))
			{
				H = TeWRnRRU7UL.Thickness;
			}
			else
			{
				H = ((foundationGroupModel_0.Thickness <= 0.0) ? 600.0 : foundationGroupModel_0.Thickness);
			}
			if (foundationSlabDetailingViewModel_0?.Model != null)
			{
				JuERnZMEYeb = foundationSlabDetailingViewModel_0.Model.CoverTop;
			}
			else
			{
				JuERnZMEYeb = ((TeWRnRRU7UL == null) ? 50.0 : TeWRnRRU7UL.CoverTop);
			}
			if (foundationSlabDetailingViewModel_0?.Model != null)
			{
				EwdRn3hXB0Y = foundationSlabDetailingViewModel_0.Model.CoverBottom;
			}
			else
			{
				EwdRn3hXB0Y = ((TeWRnRRU7UL == null) ? 100.0 : TeWRnRRU7UL.CoverBottom);
			}
			if (foundationSlabDetailingViewModel_0?.Model != null)
			{
				LHhRnDNVyV5 = foundationSlabDetailingViewModel_0.Model.CoverSide;
			}
			else
			{
				LHhRnDNVyV5 = ((TeWRnRRU7UL == null) ? 50.0 : TeWRnRRU7UL.CoverSide);
			}
			vCuRnbyHnv8 = TeWRnRRU7UL?.DetectedPiles != null && TeWRnRRU7UL.DetectedPiles.Count > 0;
			XGjRnvIbtrm = ((!((foundationSlabDetailingViewModel_0 != null && TeWRnRRU7UL != null) & vCuRnbyHnv8)) ? 0.0 : foundationSlabDetailingViewModel_0.lt5s5Ilgkc2(TeWRnRRU7UL));
			if (vCuRnbyHnv8 && EwdRn3hXB0Y < 70.0)
			{
				TWVRnPSMvyk.Add($"Lop bao ve day CoverBottom={EwdRn3hXB0Y:F0}mm < 70mm cho dai coc co be tong lot (hoac < 70..100mm theo TCVN 5574:2018).");
			}
			if (!(JuERnZMEYeb >= 30.0))
			{
				TWVRnPSMvyk.Add($"Lop bao ve mat tren CoverTop={JuERnZMEYeb:F0}mm < 30mm.");
			}
			if (!(LHhRnDNVyV5 >= 35.0))
			{
				TWVRnPSMvyk.Add($"Lop bao ve canh ben CoverSide={LHhRnDNVyV5:F0}mm < 35mm.");
			}
			bJDCNv4f7E6(foundationGroupModel_0.BottomRebarList, "Thep duoi", bool_0: true);
			bJDCNv4f7E6(foundationGroupModel_0.TopRebarList, "Thep tren", bool_0: false);
			if (foundationGroupModel_0.CoreRebarSettings != null && TeWRnRRU7UL != null && (TeWRnRRU7UL.HasCoreStep || TeWRnRRU7UL.HasSlopedChamferBottom))
			{
				if (foundationGroupModel_0.CoreRebarSettings.IsStepMultiplierMode && foundationGroupModel_0.CoreRebarSettings.StepTopDevelopmentMultiplier < 40.0)
				{
					TWVRnPSMvyk.Add($"CoreRebarSettings.StepTopDevelopmentMultiplier={foundationGroupModel_0.CoreRebarSettings.StepTopDevelopmentMultiplier:F0}d < 40d.");
				}
				if (foundationGroupModel_0.CoreRebarSettings.IsPitMultiplierMode && foundationGroupModel_0.CoreRebarSettings.PitDevelopmentMultiplier < 40.0)
				{
					TWVRnPSMvyk.Add($"CoreRebarSettings.PitDevelopmentMultiplier={foundationGroupModel_0.CoreRebarSettings.PitDevelopmentMultiplier:F0}d < 40d.");
				}
			}
			if (foundationGroupModel_0.SideHorizontalRebarList != null)
			{
				foreach (FoundationRebarSetting sideHorizontalRebar in foundationGroupModel_0.SideHorizontalRebarList)
				{
					if (sideHorizontalRebar != null && sideHorizontalRebar.IsEnabled)
					{
						double num = QP5CNbBM78O(sideHorizontalRebar.Diameter);
						double num2 = ((sideHorizontalRebar.BendLength <= 0.0) ? Math.Max(150.0, 10.0 * num) : sideHorizontalRebar.BendLength);
						double num3 = 2.0 * (Math.Max(100.0, L - 2.0 * LHhRnDNVyV5) + Math.Max(100.0, W - 2.0 * LHhRnDNVyV5)) + 2.0 * num2;
						if (num3 > 11701.0)
						{
							TWVRnPSMvyk.Add($"Dai hong ngang ({sideHorizontalRebar.Diameter}): chu vi cat {num3:F0}mm > 11,700mm (can bo tri noi so le dai bo chu vi).");
						}
					}
				}
			}
			return TWVRnPSMvyk;
		}
		return TWVRnPSMvyk;
		void bJDCNv4f7E6(IEnumerable<FoundationRebarSetting>? sets, string string_0, bool bool_0)
		{
			if (sets != null)
			{
				foreach (FoundationRebarSetting set in sets)
				{
					if (set != null && set.IsEnabled)
					{
						double num4 = QP5CNbBM78O(set.Diameter);
						double spacing = set.Spacing;
						bool flag = !string.Equals(set.Direction, "Y", StringComparison.OrdinalIgnoreCase);
						double num5 = ((!bool_0) ? JuERnZMEYeb : EwdRn3hXB0Y);
						double num6 = Math.Max(50.0, H - num5 - 0.5 * num4);
						if (!(spacing <= 0.0))
						{
							double num7 = 1000.0 / spacing * (Math.PI * num4 * num4 * 0.25);
							double num8 = num7 / (1000.0 * num6) * 100.0;
							if (!(num8 >= 0.049999))
							{
								TWVRnPSMvyk.Add($"{string_0} ({set.Direction}: {set.Diameter}a{spacing:F0}): ham luong thep mu = {num8:F4}% (As={num7:F1}mm2/m, h0={num6:F0}mm) < mu_min = 0.05% theo TCVN 5574:2018.");
							}
							double num9 = spacing - num4;
							double num10 = Math.Max(30.0, num4);
							if (!(spacing >= 50.0) || num9 < num10)
							{
								TWVRnPSMvyk.Add($"{string_0} ({set.Direction}: {set.Diameter}a{spacing:F0}): khoang ho thong thuy = {num9:F1}mm < {num10:F0}mm (can >= max(d, 30mm) de dam bao do be tong).");
							}
							double num11 = Math.Min(400.0, Math.Max(200.0, 1.5 * H));
							if (spacing > num11)
							{
								TWVRnPSMvyk.Add($"{string_0} ({set.Direction}: {set.Diameter}a{spacing:F0}): buoc thep a={spacing:F0}mm > {num11:F0}mm theo TCVN 5574:2018.");
							}
						}
						double num12 = 40.0 * num4;
						if (bool_0 && TeWRnRRU7UL != null && (TeWRnRRU7UL.HasSlopedChamferBottom || TeWRnRRU7UL.HasCoreStep) && set.BendLengthInner < num12 - 1.0)
						{
							TWVRnPSMvyk.Add($"{string_0} ({set.Direction} {set.Diameter}): chieu dai neo trong/vat day BendLengthInner={set.BendLengthInner:F0}mm < 40d ({num12:F0}mm).");
						}
						if (TeWRnRRU7UL?.DetectedColumns != null && TeWRnRRU7UL.DetectedColumns.Count > 0)
						{
							FoundationColumnNeck foundationColumnNeck2 = TeWRnRRU7UL.pFan2jjsKRU(foundationSlabDetailingViewModel_0 != null && foundationSlabDetailingViewModel_0.IgnoreWallAsColumnNeck).FirstOrDefault();
							if (foundationColumnNeck2 != null)
							{
								double num13 = ((!flag) ? W : L);
								double num14 = ((!flag) ? foundationColumnNeck2.WidthYMm : foundationColumnNeck2.WidthXMm);
								double num15 = Math.Max(0.0, 0.5 * (num13 - num14) - LHhRnDNVyV5);
								double num16 = ((!set.BendEnabled) ? 0.0 : Math.Max(0.0, set.BendLength));
								if (num15 + num16 < num12 - 1.0)
								{
									TWVRnPSMvyk.Add($"{string_0} ({set.Direction} {set.Diameter}): tong chieu dai neo tu mep co cot ({num15:F0} + {num16:F0} = {num15 + num16:F0}mm) < 40d ({num12:F0}mm).");
								}
							}
						}
						double num17 = ((!vCuRnbyHnv8) ? EwdRn3hXB0Y : Math.Max(EwdRn3hXB0Y, XGjRnvIbtrm + 10.0));
						double num18 = Math.Max(50.0, H - JuERnZMEYeb - num17);
						if (set.BendEnabled && set.BendLength > num18 + 5.0)
						{
							TWVRnPSMvyk.Add($"{string_0} ({set.Direction} {set.Diameter}): chieu dai be ke BendLength={set.BendLength:F0}mm > chieu cao thong thuy long thep ({num18:F0}mm).");
						}
						double num19 = Math.Max(100.0, ((!flag) ? W : L) - 2.0 * LHhRnDNVyV5);
						double num20;
						if (set.BendEnabled)
						{
							num20 = ((set.BendLength <= 0.0) ? num18 : set.BendLength);
						}
						else
						{
							num20 = 0.0;
						}
						double num21 = num19 + 2.0 * num20;
						if (num21 > 11701.0)
						{
							TWVRnPSMvyk.Add($"{string_0} ({set.Direction} {set.Diameter}): chieu dai cat uoc tinh {num21:F0}mm > 11,700mm (goi y chay revit_foundation_v1_execute action='smart_lap_splice').");
						}
					}
				}
			}
		}
	}

	private static JObject PTZCj87djPi(Document document_0, FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, FoundationSlabDetailingWindow? win, List<FoundationGroupModel> list_0, List<FoundationGroupModel> list_1, int int_0, int int_1, int int_2, bool bool_0, HashSet<string> hashSet_0)
	{
		FoundationSlabModel model = foundationSlabDetailingViewModel_0.Model;
		int num = (foundationSlabDetailingViewModel_0.IsScheduleManagerMode ? 3 : ((!foundationSlabDetailingViewModel_0.IsShopDrawingMode) ? 1 : 2));
		JObject jObject = new JObject
		{
			["window_open"] = win != null,
			["is_core_tool_mode"] = foundationSlabDetailingViewModel_0.IsCoreToolMode,
			["workflow_step"] = num
		};
		FoundationGroupModel selectedGroup = foundationSlabDetailingViewModel_0.SelectedGroup;
		object obj;
		if (selectedGroup != null)
		{
			obj = selectedGroup.Name;
			if (obj != null)
			{
				goto IL_0075;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_0075;
		IL_01b9:
		JObject jObject2;
		object obj2;
		jObject2["top"] = (string?)obj2;
		object obj3;
		if (model != null)
		{
			obj3 = model.BottomLayerName;
			if (obj3 != null)
			{
				goto IL_01dc;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "";
		goto IL_01dc;
		IL_009d:
		object obj4;
		jObject["selected_foundation_mark"] = (string?)obj4;
		jObject["selected_drawing_scale"] = foundationSlabDetailingViewModel_0.SelectedDrawingScale;
		jObject["auto_fit_drawing_scale"] = foundationSlabDetailingViewModel_0.AutoFitDrawingScale;
		jObject["is_use_revit_title_block"] = foundationSlabDetailingViewModel_0.IsUseRevitTitleBlock;
		jObject["is_export_all_foundations"] = foundationSlabDetailingViewModel_0.IsExportAllFoundations;
		jObject["selected_drafting_view_template"] = foundationSlabDetailingViewModel_0.SelectedDraftingViewTemplate ?? "<Khong gan>";
		jObject["config_folder_path"] = foundationSlabDetailingViewModel_0.ConfigFolderPath ?? "";
		jObject["cover_top_mm"] = model?.CoverTop ?? foundationSlabDetailingViewModel_0.CoverTop;
		jObject["cover_bottom_mm"] = model?.CoverBottom ?? foundationSlabDetailingViewModel_0.CoverBottom;
		jObject["cover_side_mm"] = model?.CoverSide ?? foundationSlabDetailingViewModel_0.CoverSide;
		jObject2 = new JObject();
		if (model != null)
		{
			obj2 = model.TopLayerName;
			if (obj2 != null)
			{
				goto IL_01b9;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_01b9;
		IL_01dc:
		jObject2["bottom"] = (string?)obj3;
		object obj5;
		if (model != null)
		{
			obj5 = model.ReinforceLayerName;
			if (obj5 != null)
			{
				goto IL_01ff;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = "";
		goto IL_01ff;
		IL_01ff:
		jObject2["reinforce"] = (string?)obj5;
		object obj6;
		if (model != null)
		{
			obj6 = model.SideVerticalLayerName;
			if (obj6 != null)
			{
				goto IL_0222;
			}
		}
		else
		{
			obj6 = null;
		}
		obj6 = "";
		goto IL_0222;
		IL_0075:
		jObject["selected_group_mark"] = (string?)obj;
		FoundationItemModel selectedFoundation = foundationSlabDetailingViewModel_0.SelectedFoundation;
		if (selectedFoundation != null)
		{
			obj4 = selectedFoundation.Mark;
			if (obj4 != null)
			{
				goto IL_009d;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "";
		goto IL_009d;
		IL_0222:
		jObject2["side_vertical"] = (string?)obj6;
		object obj7;
		if (model != null)
		{
			obj7 = model.SideHorizontalLayerName;
			if (obj7 != null)
			{
				goto IL_0245;
			}
		}
		else
		{
			obj7 = null;
		}
		obj7 = "";
		goto IL_0245;
		IL_0245:
		jObject2["side_horizontal"] = (string?)obj7;
		object obj8;
		if (model != null)
		{
			obj8 = model.ConstructionLayerName;
			if (obj8 != null)
			{
				goto IL_0268;
			}
		}
		else
		{
			obj8 = null;
		}
		obj8 = "";
		goto IL_0268;
		IL_0268:
		jObject2["construction"] = (string?)obj8;
		jObject["layer_names"] = jObject2;
		jObject["total_loaded_groups"] = (model?.FoundationGroups?.Count).GetValueOrDefault();
		jObject["total_loaded_foundations"] = (model?.FoundationList?.Count).GetValueOrDefault();
		jObject["matched_group_count"] = int_0;
		jObject["offset"] = int_1;
		jObject["limit"] = int_2;
		jObject["returned_group_count"] = list_1.Count;
		jObject["has_more"] = int_1 + list_1.Count < int_0;
		JObject jObject3 = jObject;
		if (voWCNJZrR83(hashSet_0, "groups"))
		{
			JArray jArray = new JArray();
			foreach (FoundationGroupModel item in list_1)
			{
				jArray.Add(h9dCj5VO8sJ(foundationSlabDetailingViewModel_0, item, bool_0, voWCNJZrR83(hashSet_0, "validation")));
			}
			jObject3["foundation_groups"] = jArray;
		}
		if (!bool_0 && voWCNJZrR83(hashSet_0, "foundations"))
		{
			JArray jArray2 = new JArray();
			HashSet<FoundationItemModel> hashSet = new HashSet<FoundationItemModel>();
			foreach (FoundationGroupModel item2 in list_1)
			{
				if (item2?.Foundations == null)
				{
					continue;
				}
				foreach (FoundationItemModel foundation in item2.Foundations)
				{
					if (foundation != null && hashSet.Add(foundation))
					{
						jArray2.Add(cPlCjuvljl5(document_0, foundation));
					}
				}
			}
			jObject3["foundation_list"] = jArray2;
		}
		if (voWCNJZrR83(hashSet_0, "rebar_lists") && model != null)
		{
			jObject3["active_model_rebar_lists"] = new JObject
			{
				["TopRebarList"] = dSZCj1Q2fw5(model.TopRebarList),
				["BottomRebarList"] = dSZCj1Q2fw5(model.BottomRebarList),
				["BottomReinforceList"] = b7XCj7EopZg(model.BottomReinforceList),
				["SideHorizontalRebarList"] = dSZCj1Q2fw5(model.SideHorizontalRebarList),
				["SideVerticalRebarList"] = dSZCj1Q2fw5(model.SideVerticalRebarList),
				["ConstructionRebarList"] = QogCjOxORLv(model.ConstructionRebarList),
				["OtherConstructionRebarList"] = kkWCjq4BmuY(model.OtherConstructionRebarList)
			};
		}
		if (voWCNJZrR83(hashSet_0, "schedule_rows"))
		{
			jObject3["total_foundation_rebar_weight_kg"] = foundationSlabDetailingViewModel_0.TotalFoundationRebarWeightKg;
			jObject3["shop_schedule_rows"] = fd7CjKV88O2(foundationSlabDetailingViewModel_0);
		}
		if (!bool_0 && voWCNJZrR83(hashSet_0, "title_blocks"))
		{
			jObject3["available_revit_title_blocks"] = QJiCjaGZMbc(foundationSlabDetailingViewModel_0);
			jObject3["available_drafting_view_templates"] = new JArray(foundationSlabDetailingViewModel_0.AvailableDraftingViewTemplates ?? new ObservableCollection<string>());
			jObject3["bar_diameters"] = new JArray(foundationSlabDetailingViewModel_0.BarDiameters ?? new List<string>());
			jObject3["hook_types"] = new JArray(foundationSlabDetailingViewModel_0.HookTypes ?? new List<string>());
		}
		jObject3["engineering_audit"] = FoundationWindowMcpTools.gnACm7iirVF(foundationSlabDetailingViewModel_0, list_0);
		return jObject3;
	}

	private static JObject h9dCj5VO8sJ(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, FoundationGroupModel foundationGroupModel_0, bool bool_0, bool bool_1)
	{
		JArray jArray = new JArray();
		JArray jArray2 = new JArray();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (foundationGroupModel_0.Foundations != null)
		{
			foreach (FoundationItemModel foundation in foundationGroupModel_0.Foundations)
			{
				if (foundation != null)
				{
					jArray.Add(foundation.Mark ?? "");
					jArray2.Add((foundation.FoundationElement != null && foundation.FoundationElement.IsValidObject) ? foundation.FoundationElement.Id.HRlnAakAwKx() : 0L);
					num += foundation.DetectedPiles?.Count ?? 0;
					num2 += foundation.DetectedColumns?.Count ?? 0;
					num3 += foundation.DetectedBeams?.Count ?? 0;
				}
			}
		}
		JObject jObject = new JObject
		{
			["index"] = foundationGroupModel_0.Index,
			["name"] = foundationGroupModel_0.Name ?? "",
			["type_name"] = foundationGroupModel_0.TypeName ?? "",
			["length_mm"] = foundationGroupModel_0.Length,
			["width_mm"] = foundationGroupModel_0.Width,
			["thickness_mm"] = foundationGroupModel_0.Thickness,
			["foundation_count"] = foundationGroupModel_0.Foundations?.Count ?? 0,
			["foundation_marks"] = jArray,
			["foundation_element_ids"] = jArray2,
			["detected_piles_total"] = num,
			["detected_columns_total"] = num2,
			["detected_beams_total"] = num3,
			["TopRebarList"] = dSZCj1Q2fw5(foundationGroupModel_0.TopRebarList),
			["BottomRebarList"] = dSZCj1Q2fw5(foundationGroupModel_0.BottomRebarList),
			["BottomReinforceList"] = b7XCj7EopZg(foundationGroupModel_0.BottomReinforceList),
			["SideHorizontalRebarList"] = dSZCj1Q2fw5(foundationGroupModel_0.SideHorizontalRebarList),
			["SideVerticalRebarList"] = dSZCj1Q2fw5(foundationGroupModel_0.SideVerticalRebarList),
			["ConstructionRebarList"] = QogCjOxORLv(foundationGroupModel_0.ConstructionRebarList),
			["OtherConstructionRebarList"] = kkWCjq4BmuY(foundationGroupModel_0.OtherConstructionRebarList),
			["CoreRebarSettings"] = bBSCjg8KyNb(foundationGroupModel_0.CoreRebarSettings)
		};
		if (!bool_0 && foundationGroupModel_0.Foundations != null)
		{
			JArray jArray3 = new JArray();
			foreach (FoundationItemModel foundation2 in foundationGroupModel_0.Foundations)
			{
				if (foundation2 != null)
				{
					jArray3.Add(new JObject
					{
						["element_id"] = ((foundation2.FoundationElement != null && foundation2.FoundationElement.IsValidObject) ? foundation2.FoundationElement.Id.HRlnAakAwKx() : 0L),
						["mark"] = foundation2.Mark ?? "",
						["type"] = foundation2.Type.ToString(),
						["length_mm"] = foundation2.Length,
						["width_mm"] = foundation2.Width,
						["thickness_mm"] = foundation2.Thickness,
						["pile_count"] = foundation2.DetectedPiles?.Count ?? 0,
						["column_count"] = foundation2.DetectedColumns?.Count ?? 0,
						["beam_count"] = foundation2.DetectedBeams?.Count ?? 0,
						["has_core_step"] = foundation2.HasCoreStep,
						["has_sloped_chamfer"] = foundation2.HasSlopedChamferBottom
					});
				}
			}
			jObject["foundations_summary"] = jArray3;
		}
		if (bool_1)
		{
			jObject["validation_warnings"] = new JArray(JS8CjWqblG7(foundationSlabDetailingViewModel_0, foundationGroupModel_0));
		}
		return jObject;
	}

	private static JObject cPlCjuvljl5(Document document_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		long num = ((efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement != null && efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement.IsValidObject) ? efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement.Id.HRlnAakAwKx() : 0L);
		int num2 = ((efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement != null && efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement.IsValidObject) ? HO0CNUZVUb4(document_0, new Element[1] { efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement }) : 0);
		JArray jArray = new JArray();
		if (efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles != null)
		{
			for (int i = 0; i < efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles.Count; i++)
			{
				FoundationPileInfo fOEVEYnyFc7vCOFX9XH5 = efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles[i];
				if (fOEVEYnyFc7vCOFX9XH5 != null)
				{
					jArray.Add(new JObject
					{
						["index_0"] = i,
						["element_id"] = ((fOEVEYnyFc7vCOFX9XH5.ElementId != null) ? fOEVEYnyFc7vCOFX9XH5.ElementId.HRlnAakAwKx() : 0L),
						["mark"] = fOEVEYnyFc7vCOFX9XH5.Mark ?? "",
						["center_x_mm"] = fOEVEYnyFc7vCOFX9XH5.CenterXMm,
						["center_y_mm"] = fOEVEYnyFc7vCOFX9XH5.CenterYMm,
						["width_x_mm"] = fOEVEYnyFc7vCOFX9XH5.WidthXMm,
						["width_y_mm"] = fOEVEYnyFc7vCOFX9XH5.WidthYMm,
						["embedment_mm"] = fOEVEYnyFc7vCOFX9XH5.EmbedmentMm,
						["visible_depth_mm"] = fOEVEYnyFc7vCOFX9XH5.VisibleDepthMm,
						["is_circular"] = fOEVEYnyFc7vCOFX9XH5.IsCircular
					});
				}
			}
		}
		JArray jArray2 = new JArray();
		if (efj1Pjn2Mp6NNsuaeNp6_0.DetectedColumns != null)
		{
			for (int j = 0; j < efj1Pjn2Mp6NNsuaeNp6_0.DetectedColumns.Count; j++)
			{
				FoundationColumnNeck foundationColumnNeck2 = efj1Pjn2Mp6NNsuaeNp6_0.DetectedColumns[j];
				if (foundationColumnNeck2 != null)
				{
					jArray2.Add(new JObject
					{
						["index_0"] = j,
						["element_id"] = ((foundationColumnNeck2.ElementId != null) ? foundationColumnNeck2.ElementId.HRlnAakAwKx() : 0L),
						["is_wall"] = foundationColumnNeck2.IsWall,
						["mark"] = foundationColumnNeck2.Mark ?? "",
						["center_x_mm"] = foundationColumnNeck2.CenterXMm,
						["center_y_mm"] = foundationColumnNeck2.CenterYMm,
						["width_x_mm"] = foundationColumnNeck2.WidthXMm,
						["width_y_mm"] = foundationColumnNeck2.WidthYMm,
						["neck_height_mm"] = foundationColumnNeck2.NeckHeightMm,
						["cover_mm"] = foundationColumnNeck2.CoverMm,
						["bars_count_b"] = foundationColumnNeck2.BarsCountB,
						["bars_count_h"] = foundationColumnNeck2.BarsCountH,
						["bars_along_x"] = foundationColumnNeck2.BarsAlongX,
						["bars_along_y"] = foundationColumnNeck2.BarsAlongY,
						["total_main_bars"] = foundationColumnNeck2.TotalMainBars,
						["main_bar_dia_mm"] = foundationColumnNeck2.MainBarDiaMm,
						["stirrup_dia_mm"] = foundationColumnNeck2.StirrupDiaMm,
						["stirrup_spacing_mm"] = foundationColumnNeck2.StirrupSpacingMm,
						["lap_multiplier"] = foundationColumnNeck2.LapMultiplier,
						["rebar_source"] = foundationColumnNeck2.RebarSource ?? ""
					});
				}
			}
		}
		JArray jArray3 = new JArray();
		if (efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams != null)
		{
			for (int k = 0; k < efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams.Count; k++)
			{
				FoundationBeamCrossing foundationBeamCrossing2 = efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams[k];
				if (foundationBeamCrossing2 != null)
				{
					jArray3.Add(new JObject
					{
						["index_0"] = k,
						["element_id"] = ((!(foundationBeamCrossing2.ElementId != null)) ? 0L : foundationBeamCrossing2.ElementId.HRlnAakAwKx()),
						["mark"] = foundationBeamCrossing2.Mark ?? "",
						["section_text"] = foundationBeamCrossing2.SectionText ?? "",
						["is_along_x"] = foundationBeamCrossing2.IsAlongX,
						["center_coord_mm"] = foundationBeamCrossing2.CenterCoordMm,
						["width_mm"] = foundationBeamCrossing2.WidthMm,
						["height_mm"] = foundationBeamCrossing2.HeightMm,
						["min_x_mm"] = foundationBeamCrossing2.MinXMm,
						["max_x_mm"] = foundationBeamCrossing2.MaxXMm,
						["min_y_mm"] = foundationBeamCrossing2.MinYMm,
						["max_y_mm"] = foundationBeamCrossing2.MaxYMm,
						["top_z_from_cap_base_mm"] = foundationBeamCrossing2.TopZFromCapBaseMm,
						["bottom_z_from_cap_base_mm"] = foundationBeamCrossing2.BottomZFromCapBaseMm,
						["enters_left"] = foundationBeamCrossing2.EntersLeft,
						["enters_right"] = foundationBeamCrossing2.EntersRight,
						["enters_bottom"] = foundationBeamCrossing2.EntersBottom,
						["enters_top"] = foundationBeamCrossing2.EntersTop
					});
				}
			}
		}
		JArray jArray4 = new JArray();
		if (efj1Pjn2Mp6NNsuaeNp6_0.DetectedGrids != null)
		{
			foreach (FoundationGridLine detectedGrid in efj1Pjn2Mp6NNsuaeNp6_0.DetectedGrids)
			{
				if (detectedGrid != null)
				{
					jArray4.Add(new JObject
					{
						["name"] = detectedGrid.Name ?? "",
						["is_along_x"] = detectedGrid.IsAlongX,
						["coord_mm"] = detectedGrid.CoordMm,
						["start_x_mm"] = detectedGrid.StartXMm,
						["start_y_mm"] = detectedGrid.StartYMm,
						["end_x_mm"] = detectedGrid.EndXMm,
						["end_y_mm"] = detectedGrid.EndYMm
					});
				}
			}
		}
		JArray jArray5 = new JArray();
		if (efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices != null)
		{
			foreach (var boundaryVertex in efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices)
			{
				jArray5.Add(new JArray(Math.Round(boundaryVertex.X, 1), Math.Round(boundaryVertex.Y, 1)));
			}
		}
		return new JObject
		{
			["element_id"] = num,
			["mark"] = efj1Pjn2Mp6NNsuaeNp6_0.Mark ?? "",
			["display_name"] = efj1Pjn2Mp6NNsuaeNp6_0.DisplayName ?? "",
			["type"] = efj1Pjn2Mp6NNsuaeNp6_0.Type.ToString(),
			["is_mong_coc"] = efj1Pjn2Mp6NNsuaeNp6_0.IsMongCoc,
			["existing_3d_rebar_count"] = num2,
			["length_mm"] = efj1Pjn2Mp6NNsuaeNp6_0.Length,
			["width_mm"] = efj1Pjn2Mp6NNsuaeNp6_0.Width,
			["thickness_mm"] = efj1Pjn2Mp6NNsuaeNp6_0.Thickness,
			["base_point_ft"] = bCYCNmgTWNn(efj1Pjn2Mp6NNsuaeNp6_0.BasePoint),
			["top_point_ft"] = bCYCNmgTWNn(efj1Pjn2Mp6NNsuaeNp6_0.TopPoint),
			["direction_x"] = bCYCNmgTWNn(efj1Pjn2Mp6NNsuaeNp6_0.DirectionX),
			["direction_y"] = bCYCNmgTWNn(efj1Pjn2Mp6NNsuaeNp6_0.DirectionY),
			["has_custom_direction"] = efj1Pjn2Mp6NNsuaeNp6_0.HasCustomDirection,
			["selected_edge_index"] = efj1Pjn2Mp6NNsuaeNp6_0.SelectedEdgeIndex,
			["is_perpendicular"] = efj1Pjn2Mp6NNsuaeNp6_0.IsPerpendicular,
			["is_top_swap"] = efj1Pjn2Mp6NNsuaeNp6_0.IsTopSwap,
			["is_bottom_swap"] = efj1Pjn2Mp6NNsuaeNp6_0.IsBottomSwap,
			["detection_info"] = efj1Pjn2Mp6NNsuaeNp6_0.DetectionInfo ?? "",
			["core_detection_info"] = efj1Pjn2Mp6NNsuaeNp6_0.CoreDetectionInfo ?? "",
			["has_core_upstand"] = efj1Pjn2Mp6NNsuaeNp6_0.HasCoreUpstand,
			["core_top_elevation_mm"] = efj1Pjn2Mp6NNsuaeNp6_0.CoreTopElevationMm,
			["core_rise_height_mm"] = efj1Pjn2Mp6NNsuaeNp6_0.CoreRiseHeightMm,
			["has_composite_core_step"] = efj1Pjn2Mp6NNsuaeNp6_0.HasCompositeCoreStep,
			["has_core_step"] = efj1Pjn2Mp6NNsuaeNp6_0.HasCoreStep,
			["has_sloped_chamfer_bottom"] = efj1Pjn2Mp6NNsuaeNp6_0.HasSlopedChamferBottom,
			["wing_thickness_mm"] = efj1Pjn2Mp6NNsuaeNp6_0.WingThickness,
			["deep_bottom_length_x_mm"] = efj1Pjn2Mp6NNsuaeNp6_0.DeepBottomLengthX,
			["deep_bottom_length_y_mm"] = efj1Pjn2Mp6NNsuaeNp6_0.DeepBottomLengthY,
			["section_cut_u_mm"] = efj1Pjn2Mp6NNsuaeNp6_0.SectionCutU,
			["section_cut_v_mm"] = efj1Pjn2Mp6NNsuaeNp6_0.SectionCutV,
			["section_far_clip_x_mm"] = efj1Pjn2Mp6NNsuaeNp6_0.SectionFarClipX,
			["section_far_clip_y_mm"] = efj1Pjn2Mp6NNsuaeNp6_0.SectionFarClipY,
			["section_look_sign_x"] = efj1Pjn2Mp6NNsuaeNp6_0.SectionLookSignX,
			["section_look_sign_y"] = efj1Pjn2Mp6NNsuaeNp6_0.SectionLookSignY,
			["show_section_cut_x"] = efj1Pjn2Mp6NNsuaeNp6_0.ShowSectionCutX,
			["show_section_cut_y"] = efj1Pjn2Mp6NNsuaeNp6_0.ShowSectionCutY,
			["lean_concrete_thickness_mm"] = efj1Pjn2Mp6NNsuaeNp6_0.LeanConcreteThicknessMm,
			["top_elevation_meters"] = efj1Pjn2Mp6NNsuaeNp6_0.TopElevationMeters,
			["ground_elevation_meters"] = efj1Pjn2Mp6NNsuaeNp6_0.GroundElevationMeters,
			["column_dowel_diameter"] = efj1Pjn2Mp6NNsuaeNp6_0.ColumnDowelDiameter ?? "",
			["column_dowel_count_x"] = efj1Pjn2Mp6NNsuaeNp6_0.ColumnDowelCountX,
			["column_dowel_count_y"] = efj1Pjn2Mp6NNsuaeNp6_0.ColumnDowelCountY,
			["column_stirrup_diameter"] = efj1Pjn2Mp6NNsuaeNp6_0.ColumnStirrupDiameter ?? "",
			["column_stirrup_spacing_mm"] = efj1Pjn2Mp6NNsuaeNp6_0.ColumnStirrupSpacing,
			["boundary_vertices_mm"] = jArray5,
			["detected_piles"] = jArray,
			["detected_columns"] = jArray2,
			["detected_beams"] = jArray3,
			["detected_grids"] = jArray4
		};
	}

	private static JArray dSZCj1Q2fw5(IEnumerable<FoundationRebarSetting>? list)
	{
		JArray jArray = new JArray();
		if (list != null)
		{
			int num = 0;
			{
				foreach (FoundationRebarSetting item in list)
				{
					if (item != null)
					{
						jArray.Add(new JObject
						{
							["index_0"] = num++,
							["layer"] = item.Layer.ToString(),
							["is_enabled"] = item.IsEnabled,
							["direction"] = item.Direction ?? "",
							["diameter"] = item.Diameter ?? "",
							["spacing_mm"] = item.Spacing,
							["quantity"] = item.Quantity,
							["wing_quantity"] = item.WingQuantity,
							["deep_quantity"] = item.DeepQuantity,
							["actual_spacing_mm"] = item.ActualSpacing,
							["bend_enabled"] = item.BendEnabled,
							["bend_length_mm"] = item.BendLength,
							["bend_length_inner_mm"] = item.BendLengthInner,
							["start_offset_mm"] = item.StartOffset,
							["end_offset_mm"] = item.EndOffset,
							["shape_type"] = item.ShapeType ?? ""
						});
					}
					else
					{
						num++;
					}
				}
				return jArray;
			}
		}
		return jArray;
	}

	private static JArray b7XCj7EopZg(IEnumerable<FoundationReinforceZone>? list)
	{
		JArray jArray = new JArray();
		if (list != null)
		{
			int num = 0;
			{
				foreach (FoundationReinforceZone item in list)
				{
					if (item != null)
					{
						jArray.Add(new JObject
						{
							["index_0"] = num++,
							["is_enabled"] = item.IsEnabled,
							["zone_name"] = item.ZoneName ?? "",
							["zone_length_mm"] = item.ZoneLength,
							["zone_width_mm"] = item.ZoneWidth,
							["is_x_enabled"] = item.IsXEnabled,
							["diameter_x"] = item.DiameterX ?? "",
							["is_y_enabled"] = item.IsYEnabled,
							["diameter_y"] = item.DiameterY ?? "",
							["spacing_mm"] = item.Spacing,
							["extend_mm"] = item.Extend
						});
					}
					else
					{
						num++;
					}
				}
				return jArray;
			}
		}
		return jArray;
	}

	private static JArray QogCjOxORLv(IEnumerable<FoundationChairSetting>? list)
	{
		JArray jArray = new JArray();
		if (list != null)
		{
			int num = 0;
			{
				foreach (FoundationChairSetting item in list)
				{
					if (item != null)
					{
						jArray.Add(new JObject
						{
							["index_0"] = num++,
							["is_enabled"] = item.IsEnabled,
							["shape"] = item.Shape ?? "",
							["diameter"] = item.Diameter ?? "",
							["height_mm"] = item.Height,
							["is_auto_height"] = item.IsAutoHeight,
							["width_mm"] = item.Width,
							["spacing_x_mm"] = item.SpacingX,
							["spacing_y_mm"] = item.SpacingY,
							["bend_length_mm"] = item.BendLength,
							["bend_enabled"] = item.BendEnabled
						});
					}
					else
					{
						num++;
					}
				}
				return jArray;
			}
		}
		return jArray;
	}

	private static JArray kkWCjq4BmuY(IEnumerable<FoundationMeshLayerSetting>? list)
	{
		JArray jArray = new JArray();
		if (list != null)
		{
			int num = 0;
			{
				foreach (FoundationMeshLayerSetting item in list)
				{
					if (item != null)
					{
						jArray.Add(new JObject
						{
							["index_0"] = num++,
							["is_enabled"] = item.IsEnabled,
							["layer_quantity"] = item.LayerQuantity,
							["wing_layer_quantity"] = item.WingLayerQuantity,
							["deep_layer_quantity"] = item.DeepLayerQuantity,
							["spacing_z"] = item.SpacingZ ?? "",
							["diameter_x"] = item.DiameterX ?? "",
							["diameter_y"] = item.DiameterY ?? "",
							["spacing_mm"] = item.Spacing,
							["bend_length_mm"] = item.BendLength,
							["bend_enabled"] = item.BendEnabled
						});
					}
					else
					{
						num++;
					}
				}
				return jArray;
			}
		}
		return jArray;
	}

	private static JObject bBSCjg8KyNb(FoundationStepAnchorSettings? c)
	{
		if (c != null)
		{
			return new JObject
			{
				["step_anchor_mode"] = c.StepAnchorMode ?? "Multiplier",
				["step_top_development_multiplier"] = c.StepTopDevelopmentMultiplier,
				["step_top_fixed_length_mm"] = c.StepTopFixedLength,
				["pit_anchor_mode"] = c.PitAnchorMode ?? "Multiplier",
				["pit_development_multiplier"] = c.PitDevelopmentMultiplier,
				["pit_fixed_length_mm"] = c.PitFixedLength,
				["is_enabled"] = c.IsEnabled,
				["vertical_diameter"] = c.VerticalDiameter ?? "",
				["vertical_spacing_mm"] = c.VerticalSpacing,
				["vertical_anchor_length_mm"] = c.VerticalAnchorLength,
				["horizontal_diameter"] = c.HorizontalDiameter ?? "",
				["horizontal_spacing_mm"] = c.HorizontalSpacing,
				["show_concrete"] = c.ShowConcrete
			};
		}
		return new JObject();
	}

	private static JArray QJiCjaGZMbc(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0)
	{
		JArray jArray = new JArray();
		if (foundationSlabDetailingViewModel_0.AvailableRevitTitleBlocks != null)
		{
			foreach (TitleBlockMetrics availableRevitTitleBlock in foundationSlabDetailingViewModel_0.AvailableRevitTitleBlocks)
			{
				if (availableRevitTitleBlock != null)
				{
					jArray.Add(new JObject
					{
						["symbol_id"] = ((!(availableRevitTitleBlock.SymbolId != null)) ? 0L : availableRevitTitleBlock.SymbolId.HRlnAakAwKx()),
						["family_name"] = availableRevitTitleBlock.FamilyName ?? "",
						["type_name"] = availableRevitTitleBlock.TypeName ?? "",
						["display_name"] = availableRevitTitleBlock.DisplayName ?? "",
						["width_mm"] = availableRevitTitleBlock.WidthMm,
						["height_mm"] = availableRevitTitleBlock.HeightMm,
						["inner_width_mm"] = availableRevitTitleBlock.InnerWidthMm,
						["inner_height_mm"] = availableRevitTitleBlock.InnerHeightMm,
						["inner_min_x_ratio"] = availableRevitTitleBlock.InnerMinXRatio,
						["inner_min_y_ratio"] = availableRevitTitleBlock.InnerMinYRatio,
						["inner_max_x_ratio"] = availableRevitTitleBlock.InnerMaxXRatio,
						["inner_max_y_ratio"] = availableRevitTitleBlock.InnerMaxYRatio,
						["has_custom_picked_region"] = availableRevitTitleBlock.HasCustomPickedRegion,
						["is_metrics_measured"] = availableRevitTitleBlock.IsMetricsMeasured,
						["is_selected"] = availableRevitTitleBlock == foundationSlabDetailingViewModel_0.SelectedRevitTitleBlock
					});
				}
			}
			return jArray;
		}
		return jArray;
	}

	private static JArray fd7CjKV88O2(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0)
	{
		JArray jArray = new JArray();
		if (foundationSlabDetailingViewModel_0.ShopScheduleRows == null)
		{
			return jArray;
		}
		foreach (FoundationBarScheduleItem shopScheduleRow in foundationSlabDetailingViewModel_0.ShopScheduleRows)
		{
			if (shopScheduleRow != null)
			{
				jArray.Add(new JObject
				{
					["bar_number"] = shopScheduleRow.BarNumber,
					["layer_group"] = shopScheduleRow.LayerGroup ?? "",
					["shape_code"] = shopScheduleRow.ShapeCode ?? "",
					["shape_block_name"] = shopScheduleRow.ShapeBlockName ?? "",
					["diameter"] = shopScheduleRow.Diameter ?? "",
					["diameter_mm"] = shopScheduleRow.DiameterMm,
					["spacing_mm"] = shopScheduleRow.SpacingMm,
					["leg_a_mm"] = shopScheduleRow.LegAMm,
					["body_b_mm"] = shopScheduleRow.BodyBMm,
					["leg_c_mm"] = shopScheduleRow.LegCMm,
					["cut_length_mm"] = shopScheduleRow.CutLengthMm,
					["count_per_foundation"] = shopScheduleRow.CountPerFoundation,
					["foundation_count"] = shopScheduleRow.FoundationCount,
					["total_count"] = shopScheduleRow.TotalCount,
					["total_length_m"] = shopScheduleRow.TotalLengthM,
					["total_weight_kg"] = shopScheduleRow.TotalWeightKg
				});
			}
		}
		return jArray;
	}

	private static JObject N4jCjEp7Nnm(Document document_0, FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0)
	{
		JArray jArray = new JArray();
		if (foundationSlabDetailingViewModel_0.AvailableSheets != null)
		{
			foreach (FoundationSheetOption availableSheet in foundationSlabDetailingViewModel_0.AvailableSheets)
			{
				if (availableSheet != null)
				{
					jArray.Add(new JObject
					{
						["sheet_id"] = ((availableSheet.SheetId != null) ? availableSheet.SheetId.HRlnAakAwKx() : 0L),
						["sheet_number"] = availableSheet.SheetNumber ?? "",
						["sheet_name"] = availableSheet.SheetName ?? "",
						["is_create_new"] = availableSheet.IsCreateNew,
						["display_name"] = availableSheet.DisplayName ?? ""
					});
				}
			}
		}
		JArray jArray2 = new JArray();
		try
		{
			foreach (RebarShape item in (from RebarShape s in new FilteredElementCollector(document_0).OfClass(typeof(RebarShape))
				orderby s.Name
				select s).ToList())
			{
				jArray2.Add(new JObject
				{
					["id"] = item.Id.HRlnAakAwKx(),
					["name"] = item.Name ?? ""
				});
			}
		}
		catch
		{
		}
		return new JObject
		{
			["config_folder_path"] = foundationSlabDetailingViewModel_0.ConfigFolderPath ?? "",
			["bar_diameters"] = new JArray(foundationSlabDetailingViewModel_0.BarDiameters ?? new List<string>()),
			["hook_types"] = new JArray(foundationSlabDetailingViewModel_0.HookTypes ?? new List<string>()),
			["rebar_shapes"] = jArray2,
			["available_revit_title_blocks"] = QJiCjaGZMbc(foundationSlabDetailingViewModel_0),
			["available_drafting_view_templates"] = new JArray(foundationSlabDetailingViewModel_0.AvailableDraftingViewTemplates ?? new ObservableCollection<string>()),
			["available_sheets"] = jArray,
			["available_drawing_scales"] = new JArray(foundationSlabDetailingViewModel_0.AvailableDrawingScales ?? new List<int>()),
			["template_names_mbtpl"] = new JArray(FoundationSlabConfigStorage.gGyijpEeylE()),
			["saved_presets_json"] = new JArray(foundationSlabDetailingViewModel_0.SavedPresetNames ?? new ObservableCollection<string>()),
			["available_mb_configs"] = new JArray(foundationSlabDetailingViewModel_0.AvailableMbConfigs ?? new ObservableCollection<string>()),
			["available_mcn_configs"] = new JArray(foundationSlabDetailingViewModel_0.AvailableMcnConfigs ?? new ObservableCollection<string>())
		};
	}

	private static JObject DPqCj4oXSZU(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, int int_0, int int_1)
	{
		string text = (string.IsNullOrEmpty(foundationSlabDetailingViewModel_0.ConfigFolderPath) ? FoundationSlabConfigStorage.RR8ij4GSjuL() : foundationSlabDetailingViewModel_0.ConfigFolderPath);
		JArray jArray = new JArray();
		try
		{
			if (Directory.Exists(text))
			{
				foreach (string item in (from f in Directory.GetFiles(text, "*.mbcfg")
					orderby f
					select f).Skip(int_0).Take(int_1).ToList())
				{
					JObject jObject = new JObject
					{
						["file_name"] = Path.GetFileName(item),
						["full_path"] = item
					};
					try
					{
						FoundationSlabConfigData foundationSlabConfigData = JsonSerializerHelper.cGBnYC0I6N9<FoundationSlabConfigData>(File.ReadAllText(item));
						if (foundationSlabConfigData != null)
						{
							jObject["mark"] = foundationSlabConfigData.Mark ?? "";
							jObject["last_saved"] = foundationSlabConfigData.LastSaved.ToString("O");
							jObject["cover_top_mm"] = foundationSlabConfigData.CoverTop;
							jObject["cover_bottom_mm"] = foundationSlabConfigData.CoverBottom;
							jObject["cover_side_mm"] = foundationSlabConfigData.CoverSide;
							jObject["top_count"] = foundationSlabConfigData.TopRebarList?.Count ?? 0;
							jObject["bottom_count"] = foundationSlabConfigData.BottomRebarList?.Count ?? 0;
							jObject["reinforce_count"] = foundationSlabConfigData.BottomReinforceList?.Count ?? 0;
						}
					}
					catch (Exception ex)
					{
						jObject["parse_error"] = ex.Message;
					}
					jArray.Add(jObject);
				}
			}
		}
		catch
		{
		}
		JArray value = new JArray(FoundationSlabConfigStorage.gGyijpEeylE());
		JArray jArray2 = new JArray();
		if (foundationSlabDetailingViewModel_0.Model?.FoundationGroups != null)
		{
			foreach (FoundationGroupModel item2 in foundationSlabDetailingViewModel_0.Model.FoundationGroups.Skip(int_0).Take(int_1))
			{
				if (item2 == null)
				{
					continue;
				}
				ObservableCollection<FoundationItemModel> foundations = item2.Foundations;
				object obj2;
				if (foundations == null)
				{
					obj2 = null;
				}
				else
				{
					FoundationItemModel? foundationItemModel = foundations.FirstOrDefault();
					if (foundationItemModel != null)
					{
						obj2 = foundationItemModel.Mark;
						if (obj2 != null)
						{
							goto IL_027d;
						}
					}
					else
					{
						obj2 = null;
					}
				}
				obj2 = item2.Name ?? "";
				goto IL_027d;
				IL_027d:
				string text2 = (string)obj2;
				FoundationSlabConfigData foundationSlabConfigData2 = (string.IsNullOrWhiteSpace(text2) ? null : FoundationSlabConfigStorage.E0EijkdGODB(text, text2));
				JObject jObject2 = new JObject
				{
					["mark"] = text2,
					["has_disk_mbcfg"] = foundationSlabConfigData2 != null
				};
				ObservableCollection<FoundationRebarSetting> topRebarList = item2.TopRebarList;
				jObject2["ram_top_enabled"] = ((topRebarList != null) ? Enumerable.Count(topRebarList, (FoundationRebarSetting r) => r?.IsEnabled ?? false) : 0);
				ObservableCollection<FoundationRebarSetting> bottomRebarList = item2.BottomRebarList;
				jObject2["ram_bottom_enabled"] = ((bottomRebarList != null) ? Enumerable.Count(bottomRebarList, (FoundationRebarSetting r) => r?.IsEnabled ?? false) : 0);
				ObservableCollection<FoundationReinforceZone> bottomReinforceList = item2.BottomReinforceList;
				jObject2["ram_reinforce_enabled"] = ((bottomReinforceList != null) ? Enumerable.Count(bottomReinforceList, (FoundationReinforceZone r) => r?.IsEnabled ?? false) : 0);
				jObject2["disk_last_saved"] = ((foundationSlabConfigData2 != null) ? foundationSlabConfigData2.LastSaved.ToString("O") : "");
				jArray2.Add(jObject2);
			}
		}
		return new JObject
		{
			["config_folder_path"] = text,
			["mbcfg_files"] = jArray,
			["templates_mbtpl"] = value,
			["ram_vs_disk_groups"] = jArray2
		};
	}

	private static JObject uhZCjoUPVq6(FoundationSlabDetailingViewModel? liveVm)
	{
		Type[] array = new Type[16]
		{
			typeof(FoundationSlabDetailingViewModel),
			typeof(FoundationSlabModel),
			typeof(FoundationGroupModel),
			typeof(FoundationItemModel),
			typeof(FoundationRebarSetting),
			typeof(FoundationReinforceZone),
			typeof(FoundationChairSetting),
			typeof(FoundationMeshLayerSetting),
			typeof(FoundationStepAnchorSettings),
			typeof(FoundationPileInfo),
			typeof(FoundationColumnNeck),
			typeof(FoundationBeamCrossing),
			typeof(FoundationGridLine),
			typeof(FoundationBulkRebarViewModel),
			typeof(FoundationBarScheduleItem),
			typeof(TitleBlockMetrics)
		};
		JObject jObject = new JObject();
		Type[] array2 = array;
		foreach (Type type in array2)
		{
			JArray jArray = new JArray();
			JArray jArray2 = new JArray();
			foreach (PropertyInfo item in from x in type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
				orderby x.Name
				select x)
			{
				if (typeof(ICommand).IsAssignableFrom(item.PropertyType))
				{
					jArray2.Add(item.Name);
					continue;
				}
				Type type2 = Nullable.GetUnderlyingType(item.PropertyType) ?? item.PropertyType;
				JObject jObject2 = new JObject
				{
					["name"] = item.Name,
					["type"] = F2RCNRo66FG(item.PropertyType),
					["writable"] = item.CanWrite && item.GetSetMethod(nonPublic: false) != null
				};
				if (type2.IsEnum)
				{
					object[] names = Enum.GetNames(type2);
					jObject2["enum_values"] = new JArray(names);
				}
				jArray.Add(jObject2);
			}
			JObject jObject3 = new JObject { ["properties"] = jArray };
			if (jArray2.Count > 0)
			{
				jObject3["commands"] = jArray2;
			}
			jObject[type.Name] = jObject3;
		}
		return new JObject
		{
			["live_vm_attached"] = liveVm != null,
			["mutation_path_syntax"] = new JArray { "VM.CoverBottom / VM.SelectedDrawingScale / VM.SelectedDraftingViewTemplate / VM.ShopPileEmbedmentMm", "Model.CoverTop / Model.CoverBottom / Model.CoverSide / Model.TopLayerName", "Settings.Core.StepTopDevelopmentMultiplier / Settings.Core.PitAnchorMode", "Group.BottomRebarList[Direction==X].Diameter / Group.TopRebarList[Layer==Top && Direction==Y]", "Group.BottomReinforceList[0] / Group.SideHorizontalRebarList[0].WingQuantity / Group.OtherConstructionRebarList[0].SpacingZ", "Foundation.LeanConcreteThicknessMm / Foundation.SectionCutU / Foundation.IsTopSwap / Foundation.ColumnDowelDiameter", "TitleBlock.InnerMinXRatio / VM.SelectedRevitTitleBlock / Schedule.Rows[0].ShapeBlockName" },
			["classes"] = jObject
		};
	}

	private static JObject jmtCjkC49fD(JObject? p)
	{
		JObject jObject = ((p == null) ? new JObject() : ((JObject)p.DeepClone()));
		if (p?["group_selector"] is JObject jObject2)
		{
			foreach (JProperty item in jObject2.Properties())
			{
				if (jObject[item.Name] == null)
				{
					jObject[item.Name] = item.Value;
				}
			}
		}
		if (jObject["marks"] == null && jObject["foundation_marks"] != null)
		{
			jObject["marks"] = jObject["foundation_marks"];
		}
		if (jObject["marks"] == null && jObject["group_names"] != null)
		{
			jObject["marks"] = jObject["group_names"];
		}
		if (jObject["marks"] == null)
		{
			JToken? jToken = jObject["mark"];
			string text = ((jToken != null) ? jToken.Value<string>() : null);
			if (!string.IsNullOrWhiteSpace(text))
			{
				jObject["marks"] = new JArray(text);
			}
			else
			{
				JToken? jToken2 = jObject["foundation_mark"];
				string text2 = ((jToken2 == null) ? null : jToken2.Value<string>());
				if (!string.IsNullOrWhiteSpace(text2))
				{
					jObject["marks"] = new JArray(text2);
				}
			}
		}
		if (jObject["foundation_marks"] == null && jObject["marks"] != null)
		{
			jObject["foundation_marks"] = jObject["marks"];
		}
		if (jObject["foundation_ids"] == null && jObject["foundation_id"] != null && long.TryParse(jObject["foundation_id"]?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result != 0L)
		{
			jObject["foundation_ids"] = new JArray(result);
		}
		return jObject;
	}

	private static bool XjTCjApioIe(JObject jobject_0)
	{
		if (jobject_0 == null)
		{
			return false;
		}
		if (!(jobject_0["marks"] is JArray { Count: >0 }))
		{
			if (jobject_0["foundation_ids"] is JArray { Count: >0 })
			{
				return true;
			}
			JToken? jToken = jobject_0["mark_regex"];
			if (string.IsNullOrWhiteSpace((jToken != null) ? jToken.Value<string>() : null))
			{
				JToken? jToken2 = jobject_0["apply_scope"];
				if (!string.IsNullOrWhiteSpace((jToken2 == null) ? null : jToken2.Value<string>()))
				{
					return true;
				}
				return false;
			}
			return true;
		}
		return true;
	}

	private static ICollection<string>? VYlCjF4iCyT(JObject? jobject_0)
	{
		if (jobject_0?["marks"] is JArray { Count: >0 } jArray)
		{
			List<string> list = new List<string>();
			foreach (JToken item in jArray)
			{
				object obj;
				if (item != null)
				{
					obj = item.ToString();
					if (obj != null)
					{
						goto IL_0047;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_0047;
				IL_0047:
				string text = ((string)obj).Trim();
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(text);
				}
			}
			if (list.Count > 0)
			{
				return list;
			}
		}
		return null;
	}

	private static List<FoundationGroupModel> fbcCjYncnCt(JObject? selectorObj, FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, List<FoundationGroupModel>? initialTargets)
	{
		ObservableCollection<FoundationGroupModel> observableCollection = foundationSlabDetailingViewModel_0.Model?.FoundationGroups;
		if (observableCollection == null || observableCollection.Count == 0)
		{
			return new List<FoundationGroupModel>();
		}
		object obj;
		if (selectorObj != null)
		{
			JToken? jToken = selectorObj["apply_scope"];
			if (jToken != null)
			{
				obj = jToken.Value<string>();
				if (obj != null)
				{
					goto IL_004d;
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
		goto IL_004d;
		IL_02ba:
		List<FoundationGroupModel> list = ((initialTargets != null && initialTargets.Count > 0) ? initialTargets.Where((FoundationGroupModel g) => g != null).ToList() : observableCollection.Where((FoundationGroupModel g) => g != null).ToList());
		goto IL_00fa;
		IL_00fa:
		HashSet<string> oIWRnSXkluw;
		if (oIWRnSXkluw.Count > 0)
		{
			list = list.Where((FoundationGroupModel g) => oIWRnSXkluw.Contains(g.Name ?? "") || (g.Foundations != null && g.Foundations.Any((FoundationItemModel f) => f != null && oIWRnSXkluw.Contains(f.Mark ?? "")))).ToList();
		}
		HashSet<long> PvIRnWiIR21;
		if (PvIRnWiIR21.Count > 0)
		{
			list = list.Where((FoundationGroupModel g) => g.Foundations != null && g.Foundations.Any((FoundationItemModel f) => f?.FoundationElement != null && PvIRnWiIR21.Contains(f.FoundationElement.Id.HRlnAakAwKx()))).ToList();
		}
		string text;
		if (!string.IsNullOrWhiteSpace(text))
		{
			try
			{
				Regex PLHRn7BYCLA = new Regex(text, RegexOptions.IgnoreCase);
				list = list.Where((FoundationGroupModel g) => PLHRn7BYCLA.IsMatch(g.Name ?? "") || (g.Foundations != null && g.Foundations.Any((FoundationItemModel f) => f != null && PLHRn7BYCLA.IsMatch(f.Mark ?? "")))).ToList();
			}
			catch
			{
			}
		}
		HashSet<FoundationGroupModel> hashSet = new HashSet<FoundationGroupModel>();
		List<FoundationGroupModel> list2 = new List<FoundationGroupModel>();
		foreach (FoundationGroupModel item in list)
		{
			if (item != null && hashSet.Add(item))
			{
				list2.Add(item);
			}
		}
		return list2;
		IL_02f9:
		HashSet<FoundationGroupModel> hashSet2 = new HashSet<FoundationGroupModel>();
		foreach (var item2 in foundationSlabDetailingViewModel_0.qbhsOl3BCtV())
		{
			if (item2.Item2 != null)
			{
				hashSet2.Add(item2.Item2);
			}
		}
		list = ((hashSet2.Count <= 0) ? observableCollection.Where((FoundationGroupModel g) => g != null).ToList() : hashSet2.ToList());
		goto IL_00fa;
		IL_0390:
		list = ((foundationSlabDetailingViewModel_0.SelectedGroup == null) ? observableCollection.Where((FoundationGroupModel g) => g != null).ToList() : new List<FoundationGroupModel> { foundationSlabDetailingViewModel_0.SelectedGroup });
		goto IL_00fa;
		IL_004d:
		string text2 = ((string)obj).Trim().ToLowerInvariant();
		object obj3;
		if (selectorObj != null)
		{
			JToken? jToken2 = selectorObj["mark_regex"];
			obj3 = ((jToken2 == null) ? null : jToken2.Value<string>());
		}
		else
		{
			obj3 = null;
		}
		text = (string)obj3;
		oIWRnSXkluw = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (selectorObj?["marks"] is JArray jArray)
		{
			foreach (JToken item3 in jArray)
			{
				object obj4;
				if (item3 != null)
				{
					obj4 = item3.ToString();
					if (obj4 != null)
					{
						goto IL_01bf;
					}
				}
				else
				{
					obj4 = null;
				}
				obj4 = "";
				goto IL_01bf;
				IL_01bf:
				string text3 = ((string)obj4).Trim();
				if (!string.IsNullOrEmpty(text3))
				{
					oIWRnSXkluw.Add(text3);
				}
			}
		}
		PvIRnWiIR21 = new HashSet<long>();
		if (selectorObj?["foundation_ids"] is JArray jArray2)
		{
			foreach (JToken item4 in jArray2)
			{
				if (long.TryParse(item4?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result > 0L)
				{
					PvIRnWiIR21.Add(result);
				}
			}
		}
		if (oIWRnSXkluw.Count <= 0 && PvIRnWiIR21.Count <= 0 && string.IsNullOrWhiteSpace(text))
		{
			switch (text2)
			{
			case "all":
				break;
			default:
				goto IL_02ba;
			case "checked":
				goto IL_02f9;
			case "selected_or_current":
				goto IL_0390;
			}
		}
		list = observableCollection.Where((FoundationGroupModel g) => g != null).ToList();
		goto IL_00fa;
	}

	private static List<(FoundationItemModel, FoundationGroupModel)> lxiCjdnyDss(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, List<FoundationGroupModel> list_0)
	{
		List<(FoundationItemModel, FoundationGroupModel)> list = new List<(FoundationItemModel, FoundationGroupModel)>();
		HashSet<FoundationItemModel> hashSet = new HashSet<FoundationItemModel>();
		if (list_0 != null && list_0.Count > 0)
		{
			foreach (FoundationGroupModel item in list_0)
			{
				if (item?.Foundations == null)
				{
					continue;
				}
				foreach (FoundationItemModel foundation in item.Foundations)
				{
					if (foundation != null && foundation.FoundationElement != null && hashSet.Add(foundation))
					{
						list.Add((foundation, item));
					}
				}
			}
		}
		if (list.Count != 0)
		{
			return list;
		}
		return foundationSlabDetailingViewModel_0.qbhsOl3BCtV();
	}

	private static void j9UCjp5AU1Z(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, FoundationGroupModel foundationGroupModel_0)
	{
		if (foundationSlabDetailingViewModel_0 != null && foundationGroupModel_0 != null)
		{
			foundationSlabDetailingViewModel_0.SelectedGroup = foundationGroupModel_0;
			FoundationItemModel foundationItemModel = foundationGroupModel_0.Foundations?.FirstOrDefault();
			if (foundationItemModel != null && foundationSlabDetailingViewModel_0.SelectedFoundation != foundationItemModel)
			{
				foundationSlabDetailingViewModel_0.SelectedFoundation = foundationItemModel;
			}
		}
	}

	private static void X6CCjt9MfbD(string string_0, HashSet<string> hashSet_0, ref bool bool_0)
	{
		string text = string_0 ?? "";
		if (text.IndexOf("TopRebarList", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			hashSet_0.Add("TopRebarList");
		}
		if (text.IndexOf("BottomRebarList", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			hashSet_0.Add("BottomRebarList");
		}
		if (text.IndexOf("BottomReinforceList", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			hashSet_0.Add("BottomReinforceList");
		}
		if (text.IndexOf("SideHorizontalRebarList", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			hashSet_0.Add("SideHorizontalRebarList");
		}
		if (text.IndexOf("SideVerticalRebarList", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			hashSet_0.Add("SideVerticalRebarList");
		}
		if (text.IndexOf("ConstructionRebarList", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			hashSet_0.Add("ConstructionRebarList");
		}
		if (text.IndexOf("OtherConstructionRebarList", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			hashSet_0.Add("OtherConstructionRebarList");
		}
		if (text.IndexOf("CoverTop", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("CoverBottom", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("CoverSide", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			bool_0 = true;
		}
	}

	private static void OT0Cjzhjei1(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, List<FoundationGroupModel> list_0, HashSet<string> hashSet_0)
	{
		if (foundationSlabDetailingViewModel_0.Model == null || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		foreach (FoundationGroupModel item in list_0)
		{
			if (item == null)
			{
				continue;
			}
			bool flag = item == foundationSlabDetailingViewModel_0.SelectedGroup;
			if (hashSet_0.Contains("TopRebarList"))
			{
				item.TopRebarList.Clear();
				foreach (FoundationRebarSetting topRebar in foundationSlabDetailingViewModel_0.Model.TopRebarList)
				{
					item.TopRebarList.Add((!flag) ? topRebar.rnZnfWLw1mo() : topRebar);
				}
			}
			if (hashSet_0.Contains("BottomRebarList"))
			{
				item.BottomRebarList.Clear();
				foreach (FoundationRebarSetting bottomRebar in foundationSlabDetailingViewModel_0.Model.BottomRebarList)
				{
					item.BottomRebarList.Add((!flag) ? bottomRebar.rnZnfWLw1mo() : bottomRebar);
				}
			}
			if (hashSet_0.Contains("BottomReinforceList"))
			{
				item.BottomReinforceList.Clear();
				foreach (FoundationReinforceZone bottomReinforce in foundationSlabDetailingViewModel_0.Model.BottomReinforceList)
				{
					item.BottomReinforceList.Add((!flag) ? bottomReinforce.vMknfdEeM6W() : bottomReinforce);
				}
			}
			if (hashSet_0.Contains("SideHorizontalRebarList"))
			{
				item.SideHorizontalRebarList.Clear();
				foreach (FoundationRebarSetting sideHorizontalRebar in foundationSlabDetailingViewModel_0.Model.SideHorizontalRebarList)
				{
					item.SideHorizontalRebarList.Add((!flag) ? sideHorizontalRebar.rnZnfWLw1mo() : sideHorizontalRebar);
				}
			}
			if (hashSet_0.Contains("SideVerticalRebarList"))
			{
				item.SideVerticalRebarList.Clear();
				foreach (FoundationRebarSetting sideVerticalRebar in foundationSlabDetailingViewModel_0.Model.SideVerticalRebarList)
				{
					item.SideVerticalRebarList.Add((!flag) ? sideVerticalRebar.rnZnfWLw1mo() : sideVerticalRebar);
				}
			}
			if (hashSet_0.Contains("ConstructionRebarList"))
			{
				item.ConstructionRebarList.Clear();
				foreach (FoundationChairSetting constructionRebar in foundationSlabDetailingViewModel_0.Model.ConstructionRebarList)
				{
					item.ConstructionRebarList.Add((!flag) ? constructionRebar.kn7nIlwQIQb() : constructionRebar);
				}
			}
			if (!hashSet_0.Contains("OtherConstructionRebarList"))
			{
				continue;
			}
			item.OtherConstructionRebarList.Clear();
			foreach (FoundationMeshLayerSetting otherConstructionRebar in foundationSlabDetailingViewModel_0.Model.OtherConstructionRebarList)
			{
				item.OtherConstructionRebarList.Add((!flag) ? otherConstructionRebar.YbrnyPikfXR() : otherConstructionRebar);
			}
		}
	}

	private static void qHuCNVqXITD(FoundationSlabModel foundationSlabModel_0, List<FoundationGroupModel> list_0)
	{
		if (foundationSlabModel_0 == null || list_0 == null)
		{
			return;
		}
		foreach (FoundationGroupModel item in list_0)
		{
			if (item?.Foundations == null)
			{
				continue;
			}
			foreach (FoundationItemModel foundation in item.Foundations)
			{
				if (foundation != null)
				{
					foundation.CoverTop = foundationSlabModel_0.CoverTop;
					foundation.CoverBottom = foundationSlabModel_0.CoverBottom;
					foundation.CoverSide = foundationSlabModel_0.CoverSide;
				}
			}
		}
	}

	private static void fubCNnY9RVK(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, FoundationBulkRebarViewModel foundationBulkRebarViewModel_0, JObject? qlProps)
	{
		_003C_003Ec__DisplayClass48_0 CS_0024_003C_003E8__locals44 = new _003C_003Ec__DisplayClass48_0();
		CS_0024_003C_003E8__locals44.ojMRnYb7fLt = qlProps;
		CS_0024_003C_003E8__locals44.bfJRnd9yGpa = foundationSlabDetailingViewModel_0;
		CS_0024_003C_003E8__locals44.GigRnpZoiS8 = foundationBulkRebarViewModel_0;
		if (CS_0024_003C_003E8__locals44.ojMRnYb7fLt == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"action", "marks", "foundation_ids", "mark_regex", "apply_scope", "extra_unconstrained_layers", "open_window", "load_saved_configs", "save_config", "create_3d_rebar",
			"capture_preview", "capture_target", "auto_reinforce_pile_zones", "spacing_mm", "extend_mm", "diameter", "workflow_step"
		};
		foreach (JProperty item in CS_0024_003C_003E8__locals44.ojMRnYb7fLt.Properties())
		{
			if (!hashSet.Contains(item.Name))
			{
				xoRCjXQNsZ5(CS_0024_003C_003E8__locals44.bfJRnd9yGpa, CS_0024_003C_003E8__locals44.GigRnpZoiS8, item.Name, item.Value, out string _);
			}
		}
		CS_0024_003C_003E8__locals44.Y7lRnqRKyMZ("bot_x", (string d, double s, int _) =>
		{
			CS_0024_003C_003E8__locals44.GigRnpZoiS8.ApplyBottom = true;
			if (!string.IsNullOrEmpty(d))
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.BottomXDiameter = d;
			}
			if (s > 0.0)
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.BottomXSpacing = s;
			}
		});
		CS_0024_003C_003E8__locals44.Y7lRnqRKyMZ("bot_y", (string d, double s, int _) =>
		{
			CS_0024_003C_003E8__locals44.GigRnpZoiS8.ApplyBottom = true;
			if (!string.IsNullOrEmpty(d))
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.BottomYDiameter = d;
			}
			if (s > 0.0)
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.BottomYSpacing = s;
			}
		});
		CS_0024_003C_003E8__locals44.Y7lRnqRKyMZ("top_x", (string d, double s, int _) =>
		{
			CS_0024_003C_003E8__locals44.GigRnpZoiS8.ApplyTop = true;
			if (!string.IsNullOrEmpty(d))
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.TopXDiameter = d;
			}
			if (s > 0.0)
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.TopXSpacing = s;
			}
		});
		CS_0024_003C_003E8__locals44.Y7lRnqRKyMZ("top_y", (string d, double s, int _) =>
		{
			CS_0024_003C_003E8__locals44.GigRnpZoiS8.ApplyTop = true;
			if (!string.IsNullOrEmpty(d))
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.TopYDiameter = d;
			}
			if (s > 0.0)
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.TopYSpacing = s;
			}
		});
		CS_0024_003C_003E8__locals44.Y7lRnqRKyMZ("reinforce", (string d, double s, int _) =>
		{
			CS_0024_003C_003E8__locals44.GigRnpZoiS8.ApplyReinforce = true;
			if (!string.IsNullOrEmpty(d))
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.ReinforceDiameter = d;
			}
			if (s > 0.0)
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.ReinforceSpacing = s;
			}
		});
		CS_0024_003C_003E8__locals44.Y7lRnqRKyMZ("side_v", (string d, double s, int _) =>
		{
			CS_0024_003C_003E8__locals44.GigRnpZoiS8.ApplySideV = true;
			if (!string.IsNullOrEmpty(d))
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.SideVDiameter = d;
			}
			if (s > 0.0)
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.SideVSpacing = s;
			}
		});
		CS_0024_003C_003E8__locals44.Y7lRnqRKyMZ("side_h", (string d, double _, int q) =>
		{
			CS_0024_003C_003E8__locals44.GigRnpZoiS8.ApplySideH = true;
			if (!string.IsNullOrEmpty(d))
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.SideHDiameter = d;
			}
			if (q > 0)
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.SideHQuantity = q;
			}
		});
		CS_0024_003C_003E8__locals44.Y7lRnqRKyMZ("const", (string d, double s, int _) =>
		{
			CS_0024_003C_003E8__locals44.GigRnpZoiS8.ApplyConst = true;
			if (!string.IsNullOrEmpty(d))
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.ConstDiameter = d;
			}
			if (s > 0.0)
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.ConstSpacing = s;
			}
		});
		CS_0024_003C_003E8__locals44.Y7lRnqRKyMZ("other_const", (string d, double s, int _) =>
		{
			CS_0024_003C_003E8__locals44.GigRnpZoiS8.ApplyOtherConst = true;
			if (!string.IsNullOrEmpty(d))
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.OtherConstDiameterX = d;
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.OtherConstDiameterY = d;
			}
			if (s > 0.0)
			{
				CS_0024_003C_003E8__locals44.GigRnpZoiS8.OtherConstSpacing = s;
			}
		});
	}

	private static void RGTCNsXjpWJ(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, FoundationGroupModel foundationGroupModel_0, IEnumerable ienumerable_0)
	{
		foreach (JObject item in ienumerable_0.OfType<JObject>())
		{
			string text = (item.Value<string>("layer") ?? item.Value<string>("target_list") ?? "Bottom").Trim().ToLowerInvariant();
			if (text.IndexOf("reinforce", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (text.IndexOf("other", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					FoundationMeshLayerSetting foundationMeshLayerSetting2 = new FoundationMeshLayerSetting();
					E64CjrYM5dQ(foundationSlabDetailingViewModel_0, foundationMeshLayerSetting2, item);
					foundationGroupModel_0.OtherConstructionRebarList.Add(foundationMeshLayerSetting2);
					continue;
				}
				if (text.IndexOf("const", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("chair", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					FoundationChairSetting foundationChairSetting2 = new FoundationChairSetting();
					E64CjrYM5dQ(foundationSlabDetailingViewModel_0, foundationChairSetting2, item);
					foundationGroupModel_0.ConstructionRebarList.Add(foundationChairSetting2);
					continue;
				}
				FoundationRebarSetting foundationRebarSetting2 = new FoundationRebarSetting();
				if (text.IndexOf("top", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					foundationRebarSetting2.Layer = FoundationRebarLayer.Top;
					E64CjrYM5dQ(foundationSlabDetailingViewModel_0, foundationRebarSetting2, item);
					foundationGroupModel_0.TopRebarList.Add(foundationRebarSetting2);
				}
				else if (text.IndexOf("sideh", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("side_h", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (text.IndexOf("sidev", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("side_v", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						foundationRebarSetting2.Layer = FoundationRebarLayer.SideVertical;
						E64CjrYM5dQ(foundationSlabDetailingViewModel_0, foundationRebarSetting2, item);
						foundationGroupModel_0.SideVerticalRebarList.Add(foundationRebarSetting2);
					}
					else
					{
						foundationRebarSetting2.Layer = FoundationRebarLayer.Bottom;
						E64CjrYM5dQ(foundationSlabDetailingViewModel_0, foundationRebarSetting2, item);
						foundationGroupModel_0.BottomRebarList.Add(foundationRebarSetting2);
					}
				}
				else
				{
					foundationRebarSetting2.Layer = FoundationRebarLayer.SideHorizontal;
					E64CjrYM5dQ(foundationSlabDetailingViewModel_0, foundationRebarSetting2, item);
					foundationGroupModel_0.SideHorizontalRebarList.Add(foundationRebarSetting2);
				}
			}
			else
			{
				FoundationReinforceZone foundationReinforceZone2 = new FoundationReinforceZone();
				E64CjrYM5dQ(foundationSlabDetailingViewModel_0, foundationReinforceZone2, item);
				foundationGroupModel_0.BottomReinforceList.Add(foundationReinforceZone2);
			}
		}
	}

	private static List<double> SYVCNH7uo0e(double double_0, int int_0, double double_1, double double_2, double double_3)
	{
		List<double> list = new List<double>();
		if (int_0 > 1)
		{
			double num = double_0 + (double)(int_0 - 1) * double_1;
			double num2 = num / (double)int_0;
			double num3 = Math.Max(1500.0, Math.Min(double_2, Math.Round((num2 - double_3) / 50.0) * 50.0));
			if (!(double_3 <= 0.0) && int_0 == 2 && num - num3 > double_2)
			{
				num3 = Math.Max(1500.0, Math.Round((num - double_2 + 100.0) / 50.0) * 50.0);
			}
			list.Add(num3);
			double num4 = num - num3;
			for (int i = 1; i < int_0; i++)
			{
				if (i != int_0 - 1)
				{
					double num5 = Math.Min(double_2, Math.Round(num4 / (double)(int_0 - i) / 50.0) * 50.0);
					list.Add(num5);
					num4 -= num5;
				}
				else
				{
					list.Add(Math.Round(num4, 0));
				}
			}
			return list;
		}
		list.Add(Math.Round(double_0, 0));
		return list;
	}

	private static int HO0CNUZVUb4(Document document_0, IEnumerable<Element> ienumerable_0)
	{
		if (document_0 == null || ienumerable_0 == null)
		{
			return 0;
		}
		HashSet<long> hashSet = new HashSet<long>();
		List<Element> list = new List<Element>();
		foreach (Element item in ienumerable_0)
		{
			if (item != null && item.IsValidObject && hashSet.Add(item.Id.HRlnAakAwKx()))
			{
				list.Add(item);
			}
		}
		if (hashSet.Count != 0)
		{
			HashSet<long> hashSet2 = new HashSet<long>();
			foreach (Element item2 in list)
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
							hashSet2.Add(item3.Id.HRlnAakAwKx());
						}
					}
				}
				catch
				{
				}
			}
			try
			{
				foreach (Element item4 in new FilteredElementCollector(document_0).OfClass(typeof(Rebar)).WhereElementIsNotElementType().ToElements())
				{
					if (!(item4 is Rebar rebar))
					{
						continue;
					}
					try
					{
						if (hashSet.Contains(rebar.GetHostId().HRlnAakAwKx()))
						{
							hashSet2.Add(rebar.Id.HRlnAakAwKx());
						}
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
			return hashSet2.Count;
		}
		return 0;
	}

	private static void Xe4CNLhkuFt(FoundationGroupModel foundationGroupModel_0)
	{
		if (foundationGroupModel_0 == null)
		{
			return;
		}
		if (foundationGroupModel_0.TopRebarList != null)
		{
			foreach (FoundationRebarSetting topRebar in foundationGroupModel_0.TopRebarList)
			{
				if (topRebar != null)
				{
					topRebar.IsEnabled = false;
				}
			}
		}
		if (foundationGroupModel_0.BottomRebarList != null)
		{
			foreach (FoundationRebarSetting bottomRebar in foundationGroupModel_0.BottomRebarList)
			{
				if (bottomRebar != null)
				{
					bottomRebar.IsEnabled = false;
				}
			}
		}
		if (foundationGroupModel_0.SideHorizontalRebarList != null)
		{
			foreach (FoundationRebarSetting sideHorizontalRebar in foundationGroupModel_0.SideHorizontalRebarList)
			{
				if (sideHorizontalRebar != null)
				{
					sideHorizontalRebar.IsEnabled = false;
				}
			}
		}
		if (foundationGroupModel_0.SideVerticalRebarList != null)
		{
			foreach (FoundationRebarSetting sideVerticalRebar in foundationGroupModel_0.SideVerticalRebarList)
			{
				if (sideVerticalRebar != null)
				{
					sideVerticalRebar.IsEnabled = false;
				}
			}
		}
		foundationGroupModel_0.BottomReinforceList?.Clear();
		if (foundationGroupModel_0.ConstructionRebarList != null)
		{
			foreach (FoundationChairSetting constructionRebar in foundationGroupModel_0.ConstructionRebarList)
			{
				if (constructionRebar != null)
				{
					constructionRebar.IsEnabled = false;
				}
			}
		}
		if (foundationGroupModel_0.OtherConstructionRebarList != null)
		{
			foreach (FoundationMeshLayerSetting otherConstructionRebar in foundationGroupModel_0.OtherConstructionRebarList)
			{
				if (otherConstructionRebar != null)
				{
					otherConstructionRebar.IsEnabled = false;
				}
			}
		}
		if (foundationGroupModel_0.CoreRebarSettings != null)
		{
			foundationGroupModel_0.CoreRebarSettings.IsEnabled = false;
		}
	}

	private static FoundationSlabConfigData cPoCNCiEfOb(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, FoundationGroupModel foundationGroupModel_0, FoundationItemModel? f)
	{
		FoundationSlabConfigData foundationSlabConfigData = new FoundationSlabConfigData();
		object obj;
		if (f != null)
		{
			obj = f.Mark;
			if (obj != null)
			{
				goto IL_0026;
			}
		}
		else
		{
			obj = null;
		}
		obj = foundationGroupModel_0.Name ?? "M1";
		goto IL_0026;
		IL_00b4:
		object obj2;
		foundationSlabConfigData.BottomLayerName = (string)obj2;
		FoundationSlabModel model = foundationSlabDetailingViewModel_0.Model;
		object obj3;
		if (model == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = model.ReinforceLayerName;
			if (obj3 != null)
			{
				goto IL_00ce;
			}
		}
		obj3 = "";
		goto IL_00ce;
		IL_0122:
		object obj4;
		foundationSlabConfigData.ConstructionLayerName = (string)obj4;
		foundationSlabConfigData.IsTopSwap = f?.IsTopSwap ?? false;
		foundationSlabConfigData.IsBottomSwap = f?.IsBottomSwap ?? false;
		foundationSlabConfigData.TopRebarList = (foundationGroupModel_0.TopRebarList ?? new ObservableCollection<FoundationRebarSetting>()).Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
		{
			Direction = x.Direction,
			Diameter = x.Diameter,
			Spacing = x.Spacing,
			Quantity = x.Quantity,
			WingQuantity = x.WingQuantity,
			DeepQuantity = x.DeepQuantity,
			BendEnabled = x.BendEnabled,
			BendLength = x.BendLength,
			BendLengthInner = x.BendLengthInner,
			IsEnabled = x.IsEnabled,
			ShapeType = x.ShapeType
		}).ToList();
		foundationSlabConfigData.BottomRebarList = (foundationGroupModel_0.BottomRebarList ?? new ObservableCollection<FoundationRebarSetting>()).Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
		{
			Direction = x.Direction,
			Diameter = x.Diameter,
			Spacing = x.Spacing,
			Quantity = x.Quantity,
			WingQuantity = x.WingQuantity,
			DeepQuantity = x.DeepQuantity,
			BendEnabled = x.BendEnabled,
			BendLength = x.BendLength,
			BendLengthInner = x.BendLengthInner,
			IsEnabled = x.IsEnabled,
			ShapeType = x.ShapeType
		}).ToList();
		foundationSlabConfigData.BottomReinforceList = (foundationGroupModel_0.BottomReinforceList ?? new ObservableCollection<FoundationReinforceZone>()).Select((FoundationReinforceZone x) => new FoundationReinforceConfig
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
		foundationSlabConfigData.SideVerticalRebarList = (foundationGroupModel_0.SideVerticalRebarList ?? new ObservableCollection<FoundationRebarSetting>()).Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
		{
			Direction = x.Direction,
			Diameter = x.Diameter,
			Spacing = x.Spacing,
			BendEnabled = x.BendEnabled,
			BendLength = x.BendLength,
			IsEnabled = x.IsEnabled,
			ShapeType = x.ShapeType
		}).ToList();
		foundationSlabConfigData.SideHorizontalRebarList = (foundationGroupModel_0.SideHorizontalRebarList ?? new ObservableCollection<FoundationRebarSetting>()).Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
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
		foundationSlabConfigData.ConstructionRebarList = (foundationGroupModel_0.ConstructionRebarList ?? new ObservableCollection<FoundationChairSetting>()).Select((FoundationChairSetting x) => new FoundationConstructionConfig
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
		foundationSlabConfigData.OtherConstructionRebarList = (foundationGroupModel_0.OtherConstructionRebarList ?? new ObservableCollection<FoundationMeshLayerSetting>()).Select((FoundationMeshLayerSetting x) => new FoundationOtherConstructionConfig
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
		IL_0108:
		object obj5;
		foundationSlabConfigData.SideHorizontalLayerName = (string)obj5;
		FoundationSlabModel model2 = foundationSlabDetailingViewModel_0.Model;
		if (model2 == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = model2.ConstructionLayerName;
			if (obj4 != null)
			{
				goto IL_0122;
			}
		}
		obj4 = "";
		goto IL_0122;
		IL_00e8:
		object obj6;
		foundationSlabConfigData.SideVerticalLayerName = (string)obj6;
		FoundationSlabModel model3 = foundationSlabDetailingViewModel_0.Model;
		if (model3 != null)
		{
			obj5 = model3.SideHorizontalLayerName;
			if (obj5 != null)
			{
				goto IL_0108;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = "";
		goto IL_0108;
		IL_0026:
		foundationSlabConfigData.Mark = (string)obj;
		foundationSlabConfigData.LastSaved = DateTime.Now;
		foundationSlabConfigData.CoverTop = foundationSlabDetailingViewModel_0.Model?.CoverTop ?? foundationSlabDetailingViewModel_0.CoverTop;
		foundationSlabConfigData.CoverBottom = foundationSlabDetailingViewModel_0.Model?.CoverBottom ?? foundationSlabDetailingViewModel_0.CoverBottom;
		foundationSlabConfigData.CoverSide = foundationSlabDetailingViewModel_0.Model?.CoverSide ?? foundationSlabDetailingViewModel_0.CoverSide;
		FoundationSlabModel model4 = foundationSlabDetailingViewModel_0.Model;
		object obj7;
		if (model4 == null)
		{
			obj7 = null;
		}
		else
		{
			obj7 = model4.TopLayerName;
			if (obj7 != null)
			{
				goto IL_0094;
			}
		}
		obj7 = "";
		goto IL_0094;
		IL_0094:
		foundationSlabConfigData.TopLayerName = (string)obj7;
		FoundationSlabModel model5 = foundationSlabDetailingViewModel_0.Model;
		if (model5 != null)
		{
			obj2 = model5.BottomLayerName;
			if (obj2 != null)
			{
				goto IL_00b4;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_00b4;
		IL_00ce:
		foundationSlabConfigData.ReinforceLayerName = (string)obj3;
		FoundationSlabModel model6 = foundationSlabDetailingViewModel_0.Model;
		if (model6 == null)
		{
			obj6 = null;
		}
		else
		{
			obj6 = model6.SideVerticalLayerName;
			if (obj6 != null)
			{
				goto IL_00e8;
			}
		}
		obj6 = "";
		goto IL_00e8;
	}

	private static void gABCNi3lKgE(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, FoundationSlabConfigData foundationSlabConfigData_0, FoundationGroupModel foundationGroupModel_0)
	{
		if (foundationSlabConfigData_0 == null || foundationGroupModel_0 == null)
		{
			return;
		}
		if (foundationSlabConfigData_0.CoverTop > 0.0)
		{
			foundationSlabDetailingViewModel_0.CoverTop = foundationSlabConfigData_0.CoverTop;
		}
		if (!(foundationSlabConfigData_0.CoverBottom <= 0.0))
		{
			foundationSlabDetailingViewModel_0.CoverBottom = foundationSlabConfigData_0.CoverBottom;
		}
		if (!(foundationSlabConfigData_0.CoverSide <= 0.0))
		{
			foundationSlabDetailingViewModel_0.CoverSide = foundationSlabConfigData_0.CoverSide;
		}
		if (foundationGroupModel_0.Foundations != null)
		{
			foreach (FoundationItemModel foundation in foundationGroupModel_0.Foundations)
			{
				if (foundation != null)
				{
					foundation.IsTopSwap = foundationSlabConfigData_0.IsTopSwap;
					foundation.IsBottomSwap = foundationSlabConfigData_0.IsBottomSwap;
				}
			}
		}
		foundationSlabDetailingViewModel_0.MjcsuDmiLE0(foundationSlabConfigData_0, foundationGroupModel_0);
	}

	private static List<string> jH5CNeUOWxV(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, List<FoundationGroupModel> list_0)
	{
		List<string> list = new List<string>();
		if (foundationSlabDetailingViewModel_0 == null || list_0 == null)
		{
			return list;
		}
		string string_ = (string.IsNullOrEmpty(foundationSlabDetailingViewModel_0.ConfigFolderPath) ? FoundationSlabConfigStorage.RR8ij4GSjuL() : foundationSlabDetailingViewModel_0.ConfigFolderPath);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (FoundationGroupModel item in list_0)
		{
			if (item == null)
			{
				continue;
			}
			FoundationItemModel foundationItemModel = item.Foundations?.FirstOrDefault();
			object obj;
			if (foundationItemModel != null)
			{
				obj = foundationItemModel.Mark;
				if (obj != null)
				{
					goto IL_0093;
				}
			}
			else
			{
				obj = null;
			}
			obj = item.Name ?? "";
			goto IL_0093;
			IL_0093:
			string text = (string)obj;
			if (!string.IsNullOrWhiteSpace(text) && hashSet.Add(text))
			{
				FoundationSlabConfigStorage.h8cijog2IMh(cPoCNCiEfOb(foundationSlabDetailingViewModel_0, item, foundationItemModel), string_);
				list.Add(text);
			}
		}
		foundationSlabDetailingViewModel_0.ConfigStatusMessage = $"Da luu {list.Count} cau hinh luc {DateTime.Now:HH:mm:ss}";
		return list;
	}

	private static void JB6CNl10DrV(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, JObject? p)
	{
		if (foundationSlabDetailingViewModel_0 == null || p == null)
		{
			return;
		}
		if (p["drawing_scale"] == null)
		{
			if (p["scale"] != null)
			{
				foundationSlabDetailingViewModel_0.SelectedDrawingScale = Math.Max(10, p.Value<int>("scale"));
			}
		}
		else
		{
			foundationSlabDetailingViewModel_0.SelectedDrawingScale = Math.Max(10, p.Value<int>("drawing_scale"));
		}
		if (p["auto_fit_drawing_scale"] != null)
		{
			foundationSlabDetailingViewModel_0.AutoFitDrawingScale = p.Value<bool>("auto_fit_drawing_scale");
		}
		if (p["use_revit_title_block"] != null)
		{
			foundationSlabDetailingViewModel_0.IsUseRevitTitleBlock = p.Value<bool>("use_revit_title_block");
		}
		if (p["show_schedule_table"] != null)
		{
			foundationSlabDetailingViewModel_0.ShowShopScheduleTable = p.Value<bool>("show_schedule_table");
		}
		string value = p.Value<string>("title_block_name");
		string error;
		if (!string.IsNullOrWhiteSpace(value))
		{
			xoRCjXQNsZ5(foundationSlabDetailingViewModel_0, foundationSlabDetailingViewModel_0, "SelectedRevitTitleBlock", JValue.CreateString(value), out error);
		}
		string text = p.Value<string>("drafting_view_template");
		if (!string.IsNullOrWhiteSpace(text))
		{
			foundationSlabDetailingViewModel_0.SelectedDraftingViewTemplate = text;
		}
		string value2 = p.Value<string>("sheet_number") ?? p.Value<string>("target_sheet");
		if (!string.IsNullOrWhiteSpace(value2))
		{
			xoRCjXQNsZ5(foundationSlabDetailingViewModel_0, foundationSlabDetailingViewModel_0, "SelectedSheetOption", JValue.CreateString(value2), out error);
		}
		if (p["title_block_padding"] is JObject jobject_ && foundationSlabDetailingViewModel_0.SelectedRevitTitleBlock != null)
		{
			E64CjrYM5dQ(foundationSlabDetailingViewModel_0, foundationSlabDetailingViewModel_0.SelectedRevitTitleBlock, jobject_);
		}
		JToken? jToken = p["workflow_step"];
		int? num = ((jToken == null) ? ((int?)null) : jToken.Value<int?>());
		if (num.HasValue && num.Value >= 1 && num.Value <= 3)
		{
			foundationSlabDetailingViewModel_0.Xxcs5waw2Jw(num.Value);
		}
	}

	private static List<(FoundationTreeItem, bool)>? plFCNMwTrF3(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, List<FoundationGroupModel> list_0, bool bool_0)
	{
		if (!bool_0 || foundationSlabDetailingViewModel_0.PrimaryFoundationRows == null || foundationSlabDetailingViewModel_0.PrimaryFoundationRows.Count == 0)
		{
			return null;
		}
		HashSet<FoundationItemModel> K1qRsmmfamw = new HashSet<FoundationItemModel>();
		foreach (FoundationGroupModel item in list_0)
		{
			if (item?.Foundations == null)
			{
				continue;
			}
			foreach (FoundationItemModel foundation in item.Foundations)
			{
				if (foundation != null)
				{
					K1qRsmmfamw.Add(foundation);
				}
			}
		}
		if (K1qRsmmfamw.Count != 0)
		{
			List<(FoundationTreeItem, bool)> IY5Rsxudidl = new List<(FoundationTreeItem, bool)>();
			McpUiAutomationHelper.rORCl6dDccV(() =>
			{
				foreach (FoundationTreeItem primaryFoundationRow in foundationSlabDetailingViewModel_0.PrimaryFoundationRows)
				{
					if (primaryFoundationRow != null)
					{
						IY5Rsxudidl.Add((primaryFoundationRow, primaryFoundationRow.IsSelected));
						primaryFoundationRow.IsSelected = primaryFoundationRow.Parent != null && K1qRsmmfamw.Contains(primaryFoundationRow.Parent);
					}
				}
			});
			return IY5Rsxudidl;
		}
		return null;
	}

	private static void cT5CN9NjKD3(object object_1, List<(FoundationTreeItem, bool)>? backup)
	{
		if (backup == null || backup.Count == 0)
		{
			return;
		}
		McpUiAutomationHelper.rORCl6dDccV(() =>
		{
			foreach (var item in backup)
			{
				try
				{
					item.Item1.IsSelected = item.Item2;
				}
				catch
				{
				}
			}
		});
	}

	private static string GP6CNxQOU0D(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, string string_0)
	{
		string s = (string_0 ?? "").Trim();
		if (string.IsNullOrEmpty(s))
		{
			return "D16";
		}
		if (foundationSlabDetailingViewModel_0?.BarDiameters != null)
		{
			string text = foundationSlabDetailingViewModel_0.BarDiameters.FirstOrDefault((string x) => string.Equals(x, s, StringComparison.OrdinalIgnoreCase));
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			string XMfRs3GeQ3Q = "D" + QP5CNbBM78O(s).ToString("0", CultureInfo.InvariantCulture);
			string text2 = foundationSlabDetailingViewModel_0.BarDiameters.FirstOrDefault((string x) => string.Equals(x, XMfRs3GeQ3Q, StringComparison.OrdinalIgnoreCase));
			if (!string.IsNullOrEmpty(text2))
			{
				return text2;
			}
		}
		double num = QP5CNbBM78O(s);
		if (s.IndexOf("D", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return s;
		}
		return "D" + num.ToString("0", CultureInfo.InvariantCulture);
	}

	private static JObject? bCYCNmgTWNn(XYZ? xyz_0)
	{
		if (xyz_0 != null)
		{
			return new JObject
			{
				["x"] = Math.Round(xyz_0.X, 6),
				["y"] = Math.Round(xyz_0.Y, 6),
				["z"] = Math.Round(xyz_0.Z, 6)
			};
		}
		return null;
	}

	private static bool XpvCNj5NVJo(object object_1, string string_0)
	{
		if (object_1 == null || string.IsNullOrWhiteSpace(string_0))
		{
			return false;
		}
		Type type = object_1.GetType();
		if (KEICNcCILrj(type, string_0) != null)
		{
			return true;
		}
		return kARCNTt2OyJ(type, string_0) != null;
	}

	private static object? ndlCNNmjfJa(object object_1, string string_0)
	{
		if (object_1 != null && !string.IsNullOrWhiteSpace(string_0))
		{
			Type type = object_1.GetType();
			PropertyInfo propertyInfo = KEICNcCILrj(type, string_0);
			if (!(propertyInfo != null) || !propertyInfo.CanRead)
			{
				FieldInfo fieldInfo = kARCNTt2OyJ(type, string_0);
				if (fieldInfo != null)
				{
					return fieldInfo.GetValue(object_1);
				}
				return null;
			}
			return propertyInfo.GetValue(object_1, null);
		}
		return null;
	}

	private static PropertyInfo? KEICNcCILrj(Type type_0, string string_0)
	{
		PropertyInfo property = type_0.GetProperty(string_0, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (property != null)
		{
			return property;
		}
		string b = RSsCN3BhXHS(string_0);
		PropertyInfo[] properties = type_0.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		int num = 0;
		PropertyInfo propertyInfo;
		while (true)
		{
			if (num >= properties.Length)
			{
				return null;
			}
			propertyInfo = properties[num];
			if (string.Equals(RSsCN3BhXHS(propertyInfo.Name), b, StringComparison.OrdinalIgnoreCase))
			{
				break;
			}
			num++;
		}
		return propertyInfo;
	}

	private static FieldInfo? kARCNTt2OyJ(Type type_0, string string_0)
	{
		FieldInfo field = type_0.GetField(string_0, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (field != null)
		{
			return field;
		}
		string b = RSsCN3BhXHS(string_0);
		FieldInfo[] fields = type_0.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		int num = 0;
		FieldInfo fieldInfo;
		while (true)
		{
			if (num < fields.Length)
			{
				fieldInfo = fields[num];
				if (string.Equals(RSsCN3BhXHS(fieldInfo.Name), b, StringComparison.OrdinalIgnoreCase))
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		return fieldInfo;
	}

	private static string RSsCN3BhXHS(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(string_0.Length);
		foreach (char c in string_0)
		{
			if (char.IsLetterOrDigit(c))
			{
				stringBuilder.Append(char.ToLowerInvariant(c));
			}
		}
		return stringBuilder.ToString();
	}

	private static Type uZTCNZ3YuOX(Type type_0)
	{
		if (type_0 == null)
		{
			return typeof(object);
		}
		if (type_0.IsArray)
		{
			return type_0.GetElementType() ?? typeof(object);
		}
		if (!type_0.IsGenericType)
		{
			Type[] interfaces = type_0.GetInterfaces();
			int num = 0;
			Type type;
			while (true)
			{
				if (num >= interfaces.Length)
				{
					return typeof(object);
				}
				type = interfaces[num];
				if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IList<>))
				{
					break;
				}
				num++;
			}
			return type.GetGenericArguments()[0];
		}
		return type_0.GetGenericArguments()[0];
	}

	private static bool ijbCNPJxBoB(Type type_0)
	{
		Type type = Nullable.GetUnderlyingType(type_0) ?? type_0;
		if (type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal) || type == typeof(ElementId) || type == typeof(XYZ) || type == typeof(TitleBlockMetrics))
		{
			return true;
		}
		return type == typeof(FoundationSheetOption);
	}

	private static string F2RCNRo66FG(Type type_0)
	{
		Type underlyingType = Nullable.GetUnderlyingType(type_0);
		if (!(underlyingType != null))
		{
			if (type_0.IsGenericType)
			{
				string obj = type_0.Name.Split(new char[1] { '`' }, StringSplitOptions.RemoveEmptyEntries)[0];
				string text = string.Join(", ", type_0.GetGenericArguments().Select(F2RCNRo66FG));
				return obj + "<" + text + ">";
			}
			return type_0.Name;
		}
		return F2RCNRo66FG(underlyingType) + "?";
	}

	private static bool voWCNJZrR83(HashSet<string> hashSet_0, object object_1)
	{
		if (hashSet_0 == null || hashSet_0.Count == 0)
		{
			return true;
		}
		if (hashSet_0.Contains((string)object_1))
		{
			return true;
		}
		return hashSet_0.Contains("all");
	}

	private static HashSet<string> BiJCND1U2GL(JToken? tok)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (tok is JArray jArray)
		{
			foreach (JToken item in jArray)
			{
				object obj;
				if (item != null)
				{
					obj = item.ToString();
					if (obj != null)
					{
						goto IL_0030;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_0030;
				IL_0030:
				string text = ((string)obj).Trim();
				if (!string.IsNullOrEmpty(text))
				{
					hashSet.Add(text);
				}
			}
		}
		return hashSet;
	}

	private static double QP5CNbBM78O(string? string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return 16.0;
		}
		Match match = Regex.Match(string_0, "(\\d+(?:\\.\\d+)?)");
		if (!match.Success || !double.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !(result > 0.0))
		{
			return 16.0;
		}
		return result;
	}

	internal static bool zks8PswKRXVHtrq8BQlN()
	{
		return UIPAJXwKPa9TFnVcATeO == null;
	}
}
