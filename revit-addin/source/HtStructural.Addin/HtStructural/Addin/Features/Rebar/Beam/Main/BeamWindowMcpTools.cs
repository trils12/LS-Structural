using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Rebar.Foundation.MongBang;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

internal static class BeamWindowMcpTools
{
	private struct r0HZ8UPAaJMLmx4PMPIc
	{
		public string Name;

		public bool ft9PAKVfWpO;

		public string LyHPAEjsojU;
	}

	internal static object xh4COLwKe9WJPPhAmdRo;

	internal static string pFDCMFkOEL9(object object_1, BeamDetailingViewModel beamDetailingViewModel_0)
	{
		if (object_1 != null && beamDetailingViewModel_0 != null)
		{
			ObservableCollection<BeamGroupModel> observableCollection = McpUiAutomationHelper.kGCClfegoaH<BeamDetailingModel>(beamDetailingViewModel_0, "_model")?.BeamGroups;
			int value = observableCollection?.Count ?? 0;
			int selectedCanvasTabIndex = beamDetailingViewModel_0.SelectedCanvasTabIndex;
			string value2;
			if (selectedCanvasTabIndex != 0)
			{
				if (selectedCanvasTabIndex == 1)
				{
					value2 = "Tab 2 - Chi Tiet Thep Dam (3D & Mat Dung + MCN)";
				}
				else
				{
					value2 = ((selectedCanvasTabIndex != 2) ? "Tab 4 - Quan Ly Thong Ke & Xuat Excel" : "Tab 3 - Ban Ve Trien Khai Dam (Shop Drawing)");
				}
			}
			else
			{
				value2 = "Tab 1 - Mat Bang Dam";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("[TRẠNG THÁI LIVE TOOL VẼ THÉP DẦM V1 — UNCONSTRAINED ENGINE]:");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(34, 2, stringBuilder2);
			handler.AppendLiteral("- Cửa sổ V1: ĐANG MỞ (");
			handler.AppendFormatted(value2);
			handler.AppendLiteral(", TabIndex=");
			handler.AppendFormatted(selectedCanvasTabIndex);
			handler.AppendLiteral(")");
			stringBuilder3.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(75, 2, stringBuilder2);
			handler.AppendLiteral("- Tầng đang chọn trên Mặt bằng V1: ");
			handler.AppendFormatted(beamDetailingViewModel_0.SelectedFloorPlanLevel ?? "Tất cả tầng");
			handler.AppendLiteral(" | Tổng số nhóm dầm đang nạp trong RAM: ");
			handler.AppendFormatted(value);
			stringBuilder4.AppendLine(ref handler);
			object obj;
			if (beamDetailingViewModel_0.FloorPlanLevelBeams == null || beamDetailingViewModel_0.FloorPlanLevelBeams.Count <= 0)
			{
				IList<BeamGroupModel> list = observableCollection;
				obj = list ?? new List<BeamGroupModel>();
			}
			else
			{
				IList<BeamGroupModel> list = beamDetailingViewModel_0.FloorPlanLevelBeams;
				obj = list;
			}
			IList<BeamGroupModel> list2 = (IList<BeamGroupModel>)obj;
			if (list2.Count > 0)
			{
				List<string> list3 = new List<string>();
				List<string> list4 = new List<string>();
				for (int i = 0; i < list2.Count; i++)
				{
					BeamGroupModel beamGroupModel = list2[i];
					if (beamGroupModel != null)
					{
						int value3 = ((beamGroupModel.Spans != null) ? beamGroupModel.Spans.Count : 0);
						int value4 = ((beamGroupModel.RebarSets != null) ? beamGroupModel.RebarSets.Count : 0);
						string item = $"{beamGroupModel.Name}[{beamGroupModel.SectionDisplayText},{value3}N,{value4}RS,{beamGroupModel.ShopDetailModeShortText}]";
						if (BeamMcpTools.GEMCMQSOk7n(beamGroupModel))
						{
							list3.Add(item);
						}
						else
						{
							list4.Add(item);
						}
					}
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(51, 1, stringBuilder2);
				handler.AppendLiteral("- Danh sách toàn bộ nhóm dầm (");
				handler.AppendFormatted(list2.Count);
				handler.AppendLiteral(" nhóm — 100% đầy đủ):");
				stringBuilder5.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
				handler.AppendLiteral("  + DẦM CHÍNH (");
				handler.AppendFormatted(list3.Count);
				handler.AppendLiteral("): ");
				handler.AppendFormatted((list3.Count <= 0) ? "Không có" : string.Join(", ", list3));
				stringBuilder6.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 2, stringBuilder2);
				handler.AppendLiteral("  + DẦM PHỤ (");
				handler.AppendFormatted(list4.Count);
				handler.AppendLiteral("): ");
				handler.AppendFormatted((list4.Count <= 0) ? "Không có" : string.Join(", ", list4));
				stringBuilder7.AppendLine(ref handler);
			}
			BeamGroupModel selectedGroup = beamDetailingViewModel_0.SelectedGroup;
			if (selectedGroup != null)
			{
				bool flag = BeamMcpTools.GEMCMQSOk7n(selectedGroup);
				if (selectedGroup.Spans != null)
				{
					_ = selectedGroup.Spans.Count;
				}
				int num = ((selectedGroup.SecondaryBeams != null) ? selectedGroup.SecondaryBeams.Count : 0);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder8 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(120, 9, stringBuilder2);
				handler.AppendLiteral("- Dầm đang active (SelectedGroup): Mark='");
				handler.AppendFormatted(selectedGroup.Name);
				handler.AppendLiteral("', Index=");
				handler.AppendFormatted(selectedGroup.Index);
				handler.AppendLiteral(", Level='");
				handler.AppendFormatted(selectedGroup.LevelName);
				handler.AppendLiteral("', Dir='");
				handler.AppendFormatted(selectedGroup.Direction);
				handler.AppendLiteral("', Role=");
				handler.AppendFormatted((!flag) ? "Secondary" : "Primary");
				handler.AppendLiteral(", Cover=");
				handler.AppendFormatted(selectedGroup.Cover, "0");
				handler.AppendLiteral("mm, DetailMode=");
				handler.AppendFormatted(selectedGroup.ShopDetailMode);
				handler.AppendLiteral(", IsCurved=");
				handler.AppendFormatted(selectedGroup.IsCurved);
				handler.AppendLiteral(", IsSpline=");
				handler.AppendFormatted(selectedGroup.IsSpline);
				stringBuilder8.AppendLine(ref handler);
				if (selectedGroup.Spans != null && selectedGroup.Spans.Count > 0)
				{
					List<string> list5 = new List<string>();
					for (int j = 0; j < selectedGroup.Spans.Count; j++)
					{
						BeamSpanModel beamSpanModel = selectedGroup.Spans[j];
						if (beamSpanModel != null)
						{
							double value5 = Math.Max(0.0, beamSpanModel.Length - 0.5 * beamSpanModel.LeftSupportWidth - 0.5 * beamSpanModel.RightSupportWidth);
							int num2 = ((beamSpanModel.VirtualSupports != null) ? beamSpanModel.VirtualSupports.Count : 0);
							int num3 = ((beamSpanModel.DropInfos != null) ? beamSpanModel.DropInfos.Count : 0);
							string value6 = ((num2 <= 0 && num3 <= 0) ? "" : $",VS={num2},Drop={num3}");
							list5.Add($"Spans[{j}](N{j + 1}:{beamSpanModel.Width:0}x{beamSpanModel.Height:0},L={beamSpanModel.Length:0},Lclr={value5:0},GL={beamSpanModel.LeftSupportType}:{beamSpanModel.LeftSupportWidth:0},GR={beamSpanModel.RightSupportType}:{beamSpanModel.RightSupportWidth:0}{value6})");
						}
					}
					stringBuilder.AppendLine("  + Hình học nhịp & gối (0-based Spans[i]): " + string.Join(" | ", list5));
				}
				if (num > 0)
				{
					List<SecondaryBeamInfo> list6 = (from x in selectedGroup.SecondaryBeams
						where x != null
						orderby x.CenterParam
						select x).ToList();
					List<string> list7 = new List<string>();
					for (int num4 = 0; num4 < list6.Count; num4++)
					{
						SecondaryBeamInfo secondaryBeamInfo = list6[num4];
						double value7 = secondaryBeamInfo.CenterParam * 304.8;
						list7.Add($"DP{num4 + 1}({secondaryBeamInfo.Mark}:{secondaryBeamInfo.Width:0}x{secondaryBeamInfo.Height:0}@{value7:0}mm)");
					}
					stringBuilder.AppendLine("  + Dầm phụ giao (SecondaryBeams): " + string.Join(", ", list7));
				}
				if (selectedGroup.RebarSets == null || selectedGroup.RebarSets.Count <= 0)
				{
					stringBuilder.AppendLine("  + RebarSets: Chưa bố trí (0 phần tử).");
				}
				else
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder9 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(110, 1, stringBuilder2);
					handler.AppendLiteral("  + Danh sách RebarSets hiện có (");
					handler.AppendFormatted(selectedGroup.RebarSets.Count);
					handler.AppendLiteral(" phần tử đầy đủ 100%, 0-based index dùng trực tiếp cho revit_beam_v1_mutate):");
					stringBuilder9.AppendLine(ref handler);
					for (int num5 = 0; num5 < selectedGroup.RebarSets.Count; num5++)
					{
						RebarSetModel rebarSetModel = selectedGroup.RebarSets[num5];
						if (rebarSetModel == null)
						{
							continue;
						}
						if (rebarSetModel.Type != BeamRebarType.Stirrup)
						{
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder10 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(91, 18, stringBuilder2);
							handler.AppendLiteral("    [");
							handler.AppendFormatted(num5);
							handler.AppendLiteral("] ");
							handler.AppendFormatted(rebarSetModel.Type);
							handler.AppendLiteral(" L");
							handler.AppendFormatted(rebarSetModel.LayerIndex);
							handler.AppendLiteral(": ");
							handler.AppendFormatted(rebarSetModel.Quantity);
							handler.AppendFormatted(rebarSetModel.Diameter);
							handler.AppendLiteral(", Mode=");
							handler.AppendFormatted(rebarSetModel.PlacementMode);
							handler.AppendLiteral(", Sup=");
							handler.AppendFormatted(rebarSetModel.StartSupportIndex);
							handler.AppendLiteral("..");
							handler.AppendFormatted(rebarSetModel.EndSupportIndex);
							handler.AppendLiteral(" (G");
							handler.AppendFormatted(rebarSetModel.StartSupportIndex + 1);
							handler.AppendLiteral("..G");
							handler.AppendFormatted(rebarSetModel.EndSupportIndex + 1);
							handler.AppendLiteral("), AutoAnc=");
							handler.AppendFormatted(rebarSetModel.IsAutoAnchor);
							handler.AppendLiteral(", AncL=");
							handler.AppendFormatted(rebarSetModel.AnchorLeft, "0");
							handler.AppendLiteral("(HookL=");
							handler.AppendFormatted(rebarSetModel.AnchorXLeft, "0");
							handler.AppendLiteral("), AncR=");
							handler.AppendFormatted(rebarSetModel.AnchorRight, "0");
							handler.AppendLiteral("(HookR=");
							handler.AppendFormatted(rebarSetModel.AnchorXRight, "0");
							handler.AppendLiteral("), Dist=");
							handler.AppendFormatted(rebarSetModel.LayerDistributionMode);
							handler.AppendFormatted((!string.IsNullOrEmpty(rebarSetModel.CustomColumnIndices)) ? ("(" + rebarSetModel.CustomColumnIndices + ")") : "");
							handler.AppendLiteral(", SecIdx='");
							handler.AppendFormatted(rebarSetModel.SectionIndex);
							handler.AppendLiteral("'");
							stringBuilder10.AppendLine(ref handler);
							continue;
						}
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder11 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(34, 9, stringBuilder2);
						handler.AppendLiteral("    [");
						handler.AppendFormatted(num5);
						handler.AppendLiteral("] ");
						handler.AppendFormatted(rebarSetModel.Type);
						handler.AppendLiteral(" N");
						handler.AppendFormatted(rebarSetModel.StartSupportIndex + 1);
						handler.AppendLiteral(": ");
						handler.AppendFormatted(rebarSetModel.Diameter);
						handler.AppendLiteral(" (");
						handler.AppendFormatted(rebarSetModel.StirrupDist);
						handler.AppendLiteral(" a");
						handler.AppendFormatted(rebarSetModel.SpacingSupport, "0");
						handler.AppendLiteral("/");
						handler.AppendFormatted(rebarSetModel.SpacingCenter, "0");
						handler.AppendLiteral("mm, Shape=");
						RebarShape selectedShape = rebarSetModel.SelectedShape;
						object obj2;
						if (selectedShape == null)
						{
							obj2 = null;
						}
						else
						{
							obj2 = selectedShape.Name;
							if (obj2 != null)
							{
								goto IL_12d3;
							}
						}
						obj2 = rebarSetModel.SelectedShapeName ?? "Auto";
						goto IL_12d3;
						IL_1319:
						object obj3;
						handler.AppendFormatted((string?)obj3);
						handler.AppendLiteral(")");
						stringBuilder11.AppendLine(ref handler);
						continue;
						IL_12d3:
						handler.AppendFormatted((string?)obj2);
						handler.AppendLiteral(", Hook=");
						RebarHookType selectedHookStart = rebarSetModel.SelectedHookStart;
						if (selectedHookStart != null)
						{
							obj3 = selectedHookStart.Name;
							if (obj3 != null)
							{
								goto IL_1319;
							}
						}
						else
						{
							obj3 = null;
						}
						RebarHookType selectedHook = rebarSetModel.SelectedHook;
						if (selectedHook != null)
						{
							obj3 = selectedHook.Name;
							if (obj3 != null)
							{
								goto IL_1319;
							}
						}
						else
						{
							obj3 = null;
						}
						obj3 = "Auto";
						goto IL_1319;
					}
				}
				if (selectedGroup.StructuralStirrupList != null && selectedGroup.StructuralStirrupList.Count > 0)
				{
					List<string> list8 = new List<string>();
					for (int num6 = 0; num6 < selectedGroup.StructuralStirrupList.Count; num6++)
					{
						BeamStructuralStirrupModel beamStructuralStirrupModel = selectedGroup.StructuralStirrupList[num6];
						if (beamStructuralStirrupModel != null && (!string.IsNullOrWhiteSpace(beamStructuralStirrupModel.VerticalIndicesString) || !string.IsNullOrWhiteSpace(beamStructuralStirrupModel.HorizontalIndicesString) || (beamStructuralStirrupModel.DefinedPairs != null && beamStructuralStirrupModel.DefinedPairs.Count > 0)))
						{
							list8.Add($"N{beamStructuralStirrupModel.SpanIndex + 1}:{((!beamStructuralStirrupModel.UseClosedStirrup) ? "OpenC" : "Closed")}[V='{beamStructuralStirrupModel.VerticalIndicesString}',H='{beamStructuralStirrupModel.HorizontalIndicesString}',Dia={beamStructuralStirrupModel.Diameter},Pairs={beamStructuralStirrupModel.DefinedPairs?.Count ?? 0}]");
						}
					}
					if (list8.Count > 0)
					{
						stringBuilder.AppendLine("  + Đai cấu tạo MCN (StructuralStirrupList): " + string.Join(" | ", list8));
					}
				}
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(154, 18, stringBuilder2);
			handler.AppendLiteral("- Cài đặt chung V1: Cover=");
			handler.AppendFormatted(beamDetailingViewModel_0.ConcreteCover, "0");
			handler.AppendLiteral("mm, LayerSpacing=");
			handler.AppendFormatted(beamDetailingViewModel_0.LayerSpacing, "0");
			handler.AppendLiteral("mm, TopAnc=");
			handler.AppendFormatted(beamDetailingViewModel_0.TopAnchorMultiplier, "0.#");
			handler.AppendLiteral("d, BotAnc=");
			handler.AppendFormatted(beamDetailingViewModel_0.BottomAnchorMultiplier, "0.#");
			handler.AppendLiteral("d, SupDiv=L/");
			handler.AppendFormatted(beamDetailingViewModel_0.SupportReinforcementDivisor, "0.#");
			handler.AppendLiteral(", MidDiv=L/");
			handler.AppendFormatted(beamDetailingViewModel_0.MidspanReinforcementDivisor, "0.#");
			handler.AppendLiteral(", AnchorAtBeamH=");
			handler.AppendFormatted(beamDetailingViewModel_0.AnchorAtBeamHeight);
			handler.AppendLiteral(", Hanger=");
			handler.AppendFormatted(beamDetailingViewModel_0.EnableHangerStirrups);
			handler.AppendLiteral("(");
			handler.AppendFormatted(beamDetailingViewModel_0.HangerStirrupCount);
			handler.AppendLiteral("@");
			handler.AppendFormatted(beamDetailingViewModel_0.HangerStirrupSpacing, "0");
			handler.AppendLiteral(",off=");
			handler.AppendFormatted(beamDetailingViewModel_0.HangerStirrupOffset, "0");
			handler.AppendLiteral("), Diag=");
			handler.AppendFormatted(beamDetailingViewModel_0.EnableDiagonalBars);
			handler.AppendLiteral("(");
			handler.AppendFormatted(beamDetailingViewModel_0.DiagonalBarAngle, "0");
			handler.AppendLiteral("deg,");
			handler.AppendFormatted(beamDetailingViewModel_0.DiagonalBarBottomMultiplier, "0.#");
			handler.AppendLiteral("d/");
			handler.AppendFormatted(beamDetailingViewModel_0.DiagonalBarTopMultiplier, "0.#");
			handler.AppendLiteral("d), SideBar=");
			handler.AppendFormatted(beamDetailingViewModel_0.SideBarLayers);
			handler.AppendLiteral("x2D");
			handler.AppendFormatted(beamDetailingViewModel_0.SideBarDiameter);
			handler.AppendLiteral("(H>=");
			handler.AppendFormatted(beamDetailingViewModel_0.SideBarMinHeight, "0");
			handler.AppendLiteral(")");
			stringBuilder12.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(68, 12, stringBuilder2);
			handler.AppendLiteral("- Ma trận Neo (Col/Wall/Beam/Found): Top=[");
			handler.AppendFormatted(PXHCMYx29bc(beamDetailingViewModel_0, "TopCol"));
			handler.AppendLiteral("/");
			handler.AppendFormatted(PXHCMYx29bc(beamDetailingViewModel_0, "TopWall"));
			handler.AppendLiteral("/");
			handler.AppendFormatted(PXHCMYx29bc(beamDetailingViewModel_0, "TopBeam"));
			handler.AppendLiteral("/");
			handler.AppendFormatted(PXHCMYx29bc(beamDetailingViewModel_0, "TopFound"));
			handler.AppendLiteral("], Bot=[");
			handler.AppendFormatted(PXHCMYx29bc(beamDetailingViewModel_0, "BotCol"));
			handler.AppendLiteral("/");
			handler.AppendFormatted(PXHCMYx29bc(beamDetailingViewModel_0, "BotWall"));
			handler.AppendLiteral("/");
			handler.AppendFormatted(PXHCMYx29bc(beamDetailingViewModel_0, "BotBeam"));
			handler.AppendLiteral("/");
			handler.AppendFormatted(PXHCMYx29bc(beamDetailingViewModel_0, "BotFound"));
			handler.AppendLiteral("], Add=[");
			handler.AppendFormatted(PXHCMYx29bc(beamDetailingViewModel_0, "AddCol"));
			handler.AppendLiteral("/");
			handler.AppendFormatted(PXHCMYx29bc(beamDetailingViewModel_0, "AddWall"));
			handler.AppendLiteral("/");
			handler.AppendFormatted(PXHCMYx29bc(beamDetailingViewModel_0, "AddBeam"));
			handler.AppendLiteral("/");
			handler.AppendFormatted(PXHCMYx29bc(beamDetailingViewModel_0, "AddFound"));
			handler.AppendLiteral("]");
			stringBuilder13.AppendLine(ref handler);
			stringBuilder.AppendLine("- Gợi ý Điều khiển Không Ràng Buộc: Dùng `revit_beam_v1_introspect` (đọc state/schema/catalogs/db_layers), `revit_beam_v1_mutate` (sửa bất kỳ thuộc tính/danh sách RebarSets/Spans/VM với 0% giới hạn lớp/số thanh/neo), `revit_beam_v1_execute` (chạy nối thép 11.7m, xóa thép theo phạm vi, bảng tính .htrebar/Excel, tạo 3D có lọc loại thanh, xuất CAD/Sheet/MCD-MCN).");
			return stringBuilder.ToString().Trim();
		}
		return string.Empty;
	}

	private static string PXHCMYx29bc(object object_1, string string_0)
	{
		if (McpUiAutomationHelper.kGCClfegoaH(object_1, string_0 + "Hook", gparam_0: false))
		{
			return "Hook";
		}
		if (McpUiAutomationHelper.kGCClfegoaH(object_1, string_0 + "Straight", gparam_0: false))
		{
			return "Straight";
		}
		if (!McpUiAutomationHelper.kGCClfegoaH(object_1, string_0 + "Extend", gparam_0: false))
		{
			return "Auto";
		}
		return "Extend";
	}

	internal static void tGvCMdmFCBt(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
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
			if (jObject != null)
			{
				JToken? jToken = jObject["mode"];
				if (jToken == null)
				{
					obj = null;
				}
				else
				{
					obj = jToken.Value<string>();
					if (obj != null)
					{
						goto IL_0313;
					}
				}
			}
			else
			{
				obj = null;
			}
			obj = "state";
			goto IL_0313;
			IL_0313:
			string Q7DPFZHEfTF = ((string)obj).Trim().ToLowerInvariant();
			if (!(Q7DPFZHEfTF == "schema"))
			{
				JObject jObject2 = jobject_0;
				bool? flag;
				if (jObject2 != null)
				{
					JToken? jToken2 = jObject2["open_window"];
					flag = ((jToken2 != null) ? new bool?(jToken2.Value<bool>()) : ((bool?)null));
				}
				else
				{
					flag = null;
				}
				bool bool_ = flag ?? true;
				JObject jObject3 = jobject_0;
				bool? flag2;
				if (jObject3 != null)
				{
					JToken? jToken3 = jObject3["reload_model"];
					flag2 = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
				}
				else
				{
					flag2 = null;
				}
				bool? flag3 = flag2;
				bool valueOrDefault = flag3 == true;
				JObject L3ZPFvC3CF8 = yceC9hQp92L(jobject_0);
				if (BeamMcpTools.hgICM9tMqws(L3ZPFvC3CF8, uiapplication_0, document_0, bool_, valueOrDefault, out var Ho9PFhf8l4q, out var InrPFR2kTg2, out var model, out var WDTPFBr7KNh, out var string_))
				{
					HashSet<string> ItyPFGWlhbY = pgNC94FIFQT(jobject_0?["include_paths"]);
					JObject jObject4 = jobject_0;
					int? num;
					if (jObject4 != null)
					{
						JToken? jToken4 = jObject4["offset"];
						num = ((jToken4 != null) ? new int?(jToken4.Value<int>()) : ((int?)null));
					}
					else
					{
						num = null;
					}
					int? num2 = num;
					int B2cPFDe9LtB = Math.Max(0, num2.GetValueOrDefault());
					JObject jObject5 = jobject_0;
					int? num3;
					if (jObject5 != null)
					{
						JToken? jToken5 = jObject5["limit"];
						num3 = ((jToken5 != null) ? new int?(jToken5.Value<int>()) : ((int?)null));
					}
					else
					{
						num3 = null;
					}
					num2 = num3;
					int valueOrDefault2 = num2.GetValueOrDefault();
					int WjJPFba22Aq = ((valueOrDefault2 <= 0) ? int.MaxValue : valueOrDefault2);
					JObject m7sPFPyl8ju = null;
					string OArPFJlJumR = "";
					BeamMcpTools.bThCMBBrMQZ(InrPFR2kTg2, uiapplication_0.ActiveUIDocument, () =>
					{
						if (Q7DPFZHEfTF == "catalogs")
						{
							m7sPFPyl8ju = LWSC9vmgyBw(document_0, InrPFR2kTg2);
							OArPFJlJumR = $"Da doc danh muc Catalogs cua du an Revit & Tool V1 ({InrPFR2kTg2.BarDiameters.Count} duong kinh, {InrPFR2kTg2.AllRebarShapes.Count} RebarShape, {InrPFR2kTg2.AllHookTypes.Count} HookType, {InrPFR2kTg2.FloorPlanLevels.Count} tang).";
							return;
						}
						if (Q7DPFZHEfTF == "db_layers")
						{
							m7sPFPyl8ju = sR9C9BBt3vU(jobject_0, InrPFR2kTg2, model, B2cPFDe9LtB, WjJPFba22Aq);
							OArPFJlJumR = "Da kiem tra CSDL SQLite (.htrebar) & Bang tinh 29 cot (DESIGN vs DETAILING).";
							return;
						}
						List<BeamGroupModel> list = SyuC9wXShEm(L3ZPFvC3CF8, InrPFR2kTg2, model, WDTPFBr7KNh);
						int count = list.Count;
						List<BeamGroupModel> list2 = list.Skip(B2cPFDe9LtB).Take(WjJPFba22Aq).ToList();
						JArray jArray = new JArray();
						foreach (BeamGroupModel item in list2)
						{
							jArray.Add(gwbC9PDi3kp(InrPFR2kTg2, item, ItyPFGWlhbY));
						}
						JObject jObject7 = new JObject
						{
							["window_open"] = Ho9PFhf8l4q != null,
							["active_tab_index"] = InrPFR2kTg2.SelectedCanvasTabIndex,
							["selected_floor_plan_level"] = InrPFR2kTg2.SelectedFloorPlanLevel ?? ""
						};
						BeamGroupModel selectedGroup = InrPFR2kTg2.SelectedGroup;
						object obj2;
						if (selectedGroup != null)
						{
							obj2 = selectedGroup.Name;
							if (obj2 != null)
							{
								goto IL_0275;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = "";
						goto IL_0275;
						IL_0275:
						jObject7["selected_group_mark"] = (string?)obj2;
						jObject7["total_loaded_groups"] = model.BeamGroups.Count;
						jObject7["matched_group_count"] = count;
						jObject7["offset"] = B2cPFDe9LtB;
						jObject7["limit"] = WjJPFba22Aq;
						jObject7["returned_group_count"] = list2.Count;
						jObject7["has_more"] = B2cPFDe9LtB + list2.Count < count;
						jObject7["groups"] = jArray;
						m7sPFPyl8ju = jObject7;
						if (YMmC9ET3RnB(ItyPFGWlhbY, "general_settings"))
						{
							m7sPFPyl8ju["general_settings"] = OlUC9RR6WCD(InrPFR2kTg2);
						}
						if (YMmC9ET3RnB(ItyPFGWlhbY, "anchor_matrix"))
						{
							m7sPFPyl8ju["anchor_matrix"] = SiOC9JwNwaX(InrPFR2kTg2);
						}
						if (YMmC9ET3RnB(ItyPFGWlhbY, "shop_settings"))
						{
							m7sPFPyl8ju["shop_settings"] = MAXC9D256ak(InrPFR2kTg2);
						}
						if (YMmC9ET3RnB(ItyPFGWlhbY, "schedule_rows"))
						{
							m7sPFPyl8ju["schedule_rows"] = R3kC9bR9FZw(InrPFR2kTg2);
						}
						if (Q7DPFZHEfTF == "all")
						{
							m7sPFPyl8ju["catalogs"] = LWSC9vmgyBw(document_0, InrPFR2kTg2);
							m7sPFPyl8ju["schema"] = dSlC9GhLHZd(InrPFR2kTg2);
						}
						OArPFJlJumR = $"Da truy van trang thai khong mat mat (Lossless State) cho {list2.Count}/{count} nhom dam (offset={B2cPFDe9LtB}, limit={WjJPFba22Aq}).";
					});
					JObject jObject6 = jobject_0;
					bool? flag4;
					if (jObject6 == null)
					{
						flag4 = null;
					}
					else
					{
						JToken? jToken6 = jObject6["capture_preview"];
						flag4 = ((jToken6 == null) ? ((bool?)null) : new bool?(jToken6.Value<bool>()));
					}
					flag3 = flag4;
					if (flag3 == true && Ho9PFhf8l4q != null)
					{
						string text = BeamMcpTools.AxCCM2ZqFvY(Ho9PFhf8l4q, InrPFR2kTg2, "BeamV1_Introspect");
						if (!string.IsNullOrEmpty(text))
						{
							mcpToolResult_0.Data["preview_image_path"] = text;
							mcpToolResult_0.Data["preview_image"] = text;
							OArPFJlJumR = OArPFJlJumR + "\n[OUTPUT_IMAGE]: " + text;
						}
					}
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data["mode"] = Q7DPFZHEfTF;
					if (m7sPFPyl8ju != null)
					{
						foreach (JProperty item2 in m7sPFPyl8ju.Properties())
						{
							mcpToolResult_0.Data[item2.Name] = item2.Value;
						}
					}
					mcpToolResult_0.Data["message"] = OArPFJlJumR;
				}
				else
				{
					mcpToolResult_0.Error = string_;
				}
			}
			else
			{
				BeamDetailingWindow lp0PFQsXW0t = McpUiAutomationHelper.caEClXO7P4U<BeamDetailingWindow>();
				BeamDetailingViewModel object_ = ((lp0PFQsXW0t == null) ? null : McpUiAutomationHelper.TaGClwl7JjL(() => lp0PFQsXW0t.DataContext as BeamDetailingViewModel));
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["mode"] = "schema";
				mcpToolResult_0.Data["schema"] = dSlC9GhLHZd(object_);
				mcpToolResult_0.Data["message"] = "Da trich xuat Schema Reflection day du cua Tool Ve Thep Dam V1 (ViewModel, Group, Span, RebarSet, StructuralStirrup, QuickLayout, Spreadsheet, Schedule).";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_beam_v1_introspect: " + ex.Message;
		}
	}

	internal static void gL4CMp349ab(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (uiapplication_0?.ActiveUIDocument == null || document_0 == null)
			{
				mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
				return;
			}
			JArray qHHPFWbCwZO = jobject_0?["mutations"] as JArray;
			if (qHHPFWbCwZO == null || qHHPFWbCwZO.Count == 0)
			{
				mcpToolResult_0.Error = "Vui long truyen mang 'mutations' chua it nhat 1 thao tac bien doi.";
				return;
			}
			JObject HeVPFI2Kujl = yceC9hQp92L(jobject_0);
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
			if (!BeamMcpTools.hgICM9tMqws(HeVPFI2Kujl, uiapplication_0, document_0, bool_, bool_1: false, out var tu6LBSsbohRDsb059DZY_, out var cbDPFyAWTaD, out var model, out var kIBPFSMMmJA, out var string_))
			{
				mcpToolResult_0.Error = string_;
				return;
			}
			JObject jObject2 = jobject_0;
			int? num;
			if (jObject2 == null)
			{
				num = null;
			}
			else
			{
				JToken? jToken2 = jObject2["index_base"];
				num = ((jToken2 == null) ? ((int?)null) : new int?(jToken2.Value<int>()));
			}
			int? num2 = num;
			int eKBPF81pnGQ = num2.GetValueOrDefault();
			JObject jObject3 = jobject_0;
			bool? flag2;
			if (jObject3 == null)
			{
				flag2 = null;
			}
			else
			{
				JToken? jToken3 = jObject3["recalculate_auto_anchors"];
				flag2 = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
			}
			bool pbFPF7wdXlZ = flag2 ?? true;
			JObject jObject4 = jobject_0;
			bool? flag3;
			if (jObject4 == null)
			{
				flag3 = null;
			}
			else
			{
				JToken? jToken4 = jObject4["save_config"];
				flag3 = ((jToken4 != null) ? new bool?(jToken4.Value<bool>()) : ((bool?)null));
			}
			bool axVPFOGaBwg = flag3 ?? true;
			JObject jObject5 = jobject_0;
			bool? flag4;
			if (jObject5 != null)
			{
				JToken? jToken5 = jObject5["create_3d_rebar"];
				flag4 = ((jToken5 != null) ? new bool?(jToken5.Value<bool>()) : ((bool?)null));
			}
			else
			{
				flag4 = null;
			}
			bool? flag5 = flag4;
			bool Cc8PFa7F05Y = flag5 == true;
			JObject jObject6 = jobject_0;
			bool? flag6;
			if (jObject6 == null)
			{
				flag6 = null;
			}
			else
			{
				JToken? jToken6 = jObject6["capture_preview"];
				flag6 = ((jToken6 == null) ? ((bool?)null) : new bool?(jToken6.Value<bool>()));
			}
			flag5 = flag6;
			bool valueOrDefault = flag5 == true;
			JArray PoCPF1qA6ol = new JArray();
			JArray DMPPFgVmrR5 = new JArray();
			JArray W3SPFqvXKV1 = new JArray();
			int we3PFuIV0We = 0;
			int G4XPFKkZgtH = 0;
			string thfPF5EvEdF = null;
			BeamMcpTools.bThCMBBrMQZ(cbDPFyAWTaD, uiapplication_0.ActiveUIDocument, () =>
			{
				List<BeamGroupModel> list = SyuC9wXShEm(HeVPFI2Kujl, cbDPFyAWTaD, model, kIBPFSMMmJA);
				if (list.Count == 0 && cbDPFyAWTaD.SelectedGroup != null)
				{
					list.Add(cbDPFyAWTaD.SelectedGroup);
				}
				bool flag7 = McpUiAutomationHelper.kGCClfegoaH(cbDPFyAWTaD, "_suppressCalculateReinforcement", gparam_0: false);
				McpUiAutomationHelper.eZpClSf3RCv(cbDPFyAWTaD, "_suppressCalculateReinforcement", true);
				McpUiAutomationHelper.P3SCl2S5AqM(cbDPFyAWTaD, typeof(BeamDetailingViewModel), "SuspendCanvasUpdates");
				try
				{
					List<JObject> list2 = new List<JObject>();
					List<JObject> list3 = new List<JObject>();
					foreach (JObject item in qHHPFWbCwZO.OfType<JObject>())
					{
						if (!OT0C9CGkYgP((item.Value<string>("path") ?? "").Trim()))
						{
							list3.Add(item);
						}
						else
						{
							list2.Add(item);
						}
					}
					foreach (JObject item2 in list2)
					{
						int num3 = Oo7C9iqr2TO(cbDPFyAWTaD, null, item2, eKBPF81pnGQ, out var string_2, out var string_3);
						if (!string.IsNullOrEmpty(string_3))
						{
							thfPF5EvEdF = string_3;
							return;
						}
						we3PFuIV0We += num3;
						if (!string.IsNullOrEmpty(string_2))
						{
							PoCPF1qA6ol.Add(string_2);
						}
					}
					if (list3.Count > 0)
					{
						foreach (BeamGroupModel item3 in list)
						{
							if (item3 != null)
							{
								BeamMcpTools.ntkCMhdeDN7(cbDPFyAWTaD, item3);
								foreach (JObject item4 in list3)
								{
									int num4 = Oo7C9iqr2TO(cbDPFyAWTaD, item3, item4, eKBPF81pnGQ, out var string_4, out var string_5);
									if (!string.IsNullOrEmpty(string_5))
									{
										thfPF5EvEdF = "[" + item3.Name + "] " + string_5;
										return;
									}
									we3PFuIV0We += num4;
									if (!string.IsNullOrEmpty(string_4))
									{
										PoCPF1qA6ol.Add("[" + item3.Name + "] " + string_4);
									}
								}
								OvuC93cVd0B(cbDPFyAWTaD, item3, pbFPF7wdXlZ, axVPFOGaBwg);
								W3SPFqvXKV1.Add(item3.Name ?? "");
								foreach (string item5 in aEZC9ZEbkVp(cbDPFyAWTaD, item3))
								{
									DMPPFgVmrR5.Add("[" + item3.Name + "] " + item5);
								}
							}
						}
					}
					else if (cbDPFyAWTaD.SelectedGroup != null)
					{
						OvuC93cVd0B(cbDPFyAWTaD, cbDPFyAWTaD.SelectedGroup, pbFPF7wdXlZ, axVPFOGaBwg);
						W3SPFqvXKV1.Add(cbDPFyAWTaD.SelectedGroup.Name ?? "");
						foreach (string item6 in aEZC9ZEbkVp(cbDPFyAWTaD, cbDPFyAWTaD.SelectedGroup))
						{
							DMPPFgVmrR5.Add("[" + cbDPFyAWTaD.SelectedGroup.Name + "] " + item6);
						}
					}
					if (list2.Count > 0)
					{
						try
						{
							McpUiAutomationHelper.P3SCl2S5AqM(cbDPFyAWTaD, typeof(BeamDetailingViewModel), "SaveCurrentSettings");
						}
						catch
						{
						}
					}
				}
				finally
				{
					McpUiAutomationHelper.eZpClSf3RCv(cbDPFyAWTaD, "_suppressCalculateReinforcement", flag7);
					McpUiAutomationHelper.P3SCl2S5AqM(cbDPFyAWTaD, typeof(BeamDetailingViewModel), "ResumeCanvasUpdates", true, true);
				}
				if (jobject_0?["switch_to_tab"] != null)
				{
					cbDPFyAWTaD.SelectedCanvasTabIndex = Math.Max(0, Math.Min(3, jobject_0.Value<int>("switch_to_tab")));
				}
				BeamMcpTools.jq5CM0WvMae(cbDPFyAWTaD);
				if (Cc8PFa7F05Y && string.IsNullOrEmpty(thfPF5EvEdF))
				{
					List<BeamGroupModel> list4 = ((list.Count > 0) ? list : ((cbDPFyAWTaD.SelectedGroup != null) ? new List<BeamGroupModel> { cbDPFyAWTaD.SelectedGroup } : new List<BeamGroupModel>()));
					if (list4.Count > 0)
					{
						BeamDetailingViewModel bqrxpxs4cxAXFyV7QtSo_ = cbDPFyAWTaD;
						JArray jcontainer_ = jobject_0?["rebar_types_filter"] as JArray;
						JObject jObject7 = jobject_0;
						bool? nullable_;
						if (jObject7 == null)
						{
							nullable_ = null;
						}
						else
						{
							JToken? jToken7 = jObject7["create_structural_stirrup"];
							nullable_ = ((jToken7 == null) ? ((bool?)null) : jToken7.Value<bool?>());
						}
						mjmC9QGjKwT(bqrxpxs4cxAXFyV7QtSo_, list4, jcontainer_, nullable_);
						G4XPFKkZgtH = BeamMcpTools.HASCMf9MLqk(document_0, list4);
					}
				}
			});
			if (string.IsNullOrEmpty(thfPF5EvEdF))
			{
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(65, 3, stringBuilder2);
				handler.AppendLiteral("Da thuc thi thanh cong ");
				handler.AppendFormatted(qHHPFWbCwZO.Count);
				handler.AppendLiteral(" dot bien (tong ");
				handler.AppendFormatted(we3PFuIV0We);
				handler.AppendLiteral(" tac dong) tren ");
				handler.AppendFormatted(W3SPFqvXKV1.Count);
				handler.AppendLiteral(" nhom dam.");
				stringBuilder3.AppendLine(ref handler);
				foreach (JToken item7 in PoCPF1qA6ol)
				{
					stringBuilder.AppendLine("• " + item7);
				}
				if (Cc8PFa7F05Y)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder2);
					handler.AppendLiteral("• Da cap nhat ");
					handler.AppendFormatted(G4XPFKkZgtH);
					handler.AppendLiteral(" thanh/nhom thep 3D trong Revit.");
					stringBuilder4.AppendLine(ref handler);
				}
				if (DMPPFgVmrR5.Count > 0)
				{
					stringBuilder.AppendLine("Canh bao tham dinh TCVN 5574:2018 (khong chan thao tac):");
					foreach (JToken item8 in DMPPFgVmrR5)
					{
						stringBuilder.AppendLine("  ! " + item8);
					}
				}
				if (valueOrDefault && tu6LBSsbohRDsb059DZY_ != null)
				{
					string text = BeamMcpTools.AxCCM2ZqFvY(tu6LBSsbohRDsb059DZY_, cbDPFyAWTaD, "BeamV1_Mutate");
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
				mcpToolResult_0.Data["applied_count"] = we3PFuIV0We;
				mcpToolResult_0.Data["affected_groups"] = W3SPFqvXKV1;
				mcpToolResult_0.Data["created_3d_rebar_count"] = G4XPFKkZgtH;
				mcpToolResult_0.Data["logs"] = PoCPF1qA6ol;
				mcpToolResult_0.Data["validation_warnings"] = DMPPFgVmrR5;
				mcpToolResult_0.Data["message"] = stringBuilder.ToString().Trim();
			}
			else
			{
				mcpToolResult_0.Error = thfPF5EvEdF;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_beam_v1_mutate: " + ex.Message;
		}
	}

	internal static void W4wCMtLE4hp(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			object obj;
			if (uiapplication_0?.ActiveUIDocument != null && document_0 != null)
			{
				if (jobject_0 != null)
				{
					JToken? jToken = jobject_0["action"];
					if (jToken != null)
					{
						obj = jToken.Value<string>();
						if (obj != null)
						{
							goto IL_0036;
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
				goto IL_0036;
			}
			mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
			return;
			IL_0036:
			string text = ((string)obj).Trim().ToLowerInvariant();
			if (!string.IsNullOrEmpty(text))
			{
				if (!(text == "open_or_rescan"))
				{
					JObject jObject = yceC9hQp92L(jobject_0);
					bool? flag;
					if (jobject_0 == null)
					{
						flag = null;
					}
					else
					{
						JToken? jToken2 = jobject_0["open_window"];
						flag = ((jToken2 != null) ? new bool?(jToken2.Value<bool>()) : ((bool?)null));
					}
					bool bool_ = flag ?? true;
					if (!BeamMcpTools.hgICM9tMqws(jObject, uiapplication_0, document_0, bool_, bool_1: false, out var tu6LBSsbohRDsb059DZY_, out var bqrxpxs4cxAXFyV7QtSo_, out var mjJ5FRnvP6vIa9YZPf8k_, out var list_, out var string_))
					{
						mcpToolResult_0.Error = string_;
						return;
					}
					switch (text)
					{
					case "topology_action":
						iE1C9VtiHHh(jobject_0, jObject, uiapplication_0, document_0, tu6LBSsbohRDsb059DZY_, bqrxpxs4cxAXFyV7QtSo_, mjJ5FRnvP6vIa9YZPf8k_, list_, mcpToolResult_0);
						break;
					case "smart_lap_splice":
						aBPC9sZbmnD(jobject_0, jObject, uiapplication_0, document_0, tu6LBSsbohRDsb059DZY_, bqrxpxs4cxAXFyV7QtSo_, mjJ5FRnvP6vIa9YZPf8k_, list_, mcpToolResult_0);
						break;
					case "spreadsheet_and_persistence":
						MT2C9UpNBgj(jobject_0, jObject, uiapplication_0, document_0, tu6LBSsbohRDsb059DZY_, bqrxpxs4cxAXFyV7QtSo_, mjJ5FRnvP6vIa9YZPf8k_, list_, mcpToolResult_0);
						break;
					case "clear_rebar":
						zeGC9H03RJd(jobject_0, jObject, uiapplication_0, document_0, tu6LBSsbohRDsb059DZY_, bqrxpxs4cxAXFyV7QtSo_, mjJ5FRnvP6vIa9YZPf8k_, list_, mcpToolResult_0);
						break;
					default:
						mcpToolResult_0.Error = "Action '" + text + "' khong duoc ho tro. Cac gia tri hop le: 'open_or_rescan', 'topology_action', 'quick_layout_unconstrained', 'smart_lap_splice', 'clear_rebar', 'spreadsheet_and_persistence', 'generate_3d_and_export'.";
						break;
					case "quick_layout_unconstrained":
						Q4oC9nygx72(jobject_0, jObject, uiapplication_0, document_0, tu6LBSsbohRDsb059DZY_, bqrxpxs4cxAXFyV7QtSo_, mjJ5FRnvP6vIa9YZPf8k_, list_, mcpToolResult_0);
						break;
					case "generate_3d_and_export":
						dJXC9LNCn9r(jobject_0, jObject, uiapplication_0, document_0, tu6LBSsbohRDsb059DZY_, bqrxpxs4cxAXFyV7QtSo_, mjJ5FRnvP6vIa9YZPf8k_, list_, mcpToolResult_0);
						break;
					}
				}
				else
				{
					CcBCMzAn2X2(jobject_0, uiapplication_0, document_0, mcpToolResult_0);
				}
			}
			else
			{
				mcpToolResult_0.Error = "Vui long truyen tham so 'action' ('open_or_rescan', 'topology_action', 'quick_layout_unconstrained', 'smart_lap_splice', 'clear_rebar', 'spreadsheet_and_persistence', 'generate_3d_and_export').";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_beam_v1_execute: " + ex.Message;
		}
	}

	private static void CcBCMzAn2X2(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		UIDocument IAiPFkBjlHs = uiapplication_0.ActiveUIDocument;
		SupportScanOptions supportScanOptions = SupportScanOptionsWindow.ScnsG0y4uj3() ?? new SupportScanOptions();
		JObject jObject = (jobject_0?["scan_options"] as JObject) ?? jobject_0;
		if (jObject != null)
		{
			if (jObject["include_columns"] != null)
			{
				supportScanOptions.IncludeColumns = jObject.Value<bool>("include_columns");
			}
			if (jObject["include_walls"] != null)
			{
				supportScanOptions.IncludeWalls = jObject.Value<bool>("include_walls");
			}
			if (jObject["include_beams"] != null)
			{
				supportScanOptions.IncludeBeams = jObject.Value<bool>("include_beams");
			}
			if (jObject["include_foundations"] != null)
			{
				supportScanOptions.IncludeFoundations = jObject.Value<bool>("include_foundations");
			}
			if (jObject["prioritize_foundation_over_column"] != null)
			{
				supportScanOptions.PrioritizeFoundationOverColumn = jObject.Value<bool>("prioritize_foundation_over_column");
			}
		}
		bool? flag;
		if (jObject == null)
		{
			flag = null;
		}
		else
		{
			JToken? jToken = jObject["only_active_view"];
			flag = ((jToken != null) ? new bool?(jToken.Value<bool>()) : ((bool?)null));
		}
		bool? flag2 = flag;
		bool flag3;
		if (!flag2.HasValue)
		{
			JObject jObject2 = jobject_0;
			object a;
			if (jObject2 != null)
			{
				JToken? jToken2 = jObject2["scope"];
				a = ((jToken2 != null) ? jToken2.Value<string>() : null);
			}
			else
			{
				a = null;
			}
			flag3 = string.Equals((string?)a, "active_view", StringComparison.OrdinalIgnoreCase);
		}
		else
		{
			flag3 = flag2 == true;
		}
		bool flag4 = flag3;
		JObject bXkPFtOkh4S = yceC9hQp92L(jobject_0);
		List<FamilyInstance> list = BeamMcpTools.U8DCMjK3GPi(bXkPFtOkh4S, IAiPFkBjlHs, document_0);
		if (list == null || list.Count == 0)
		{
			mcpToolResult_0.Error = "Khong tim thay dam Structural Framing nao khop pham vi quet.";
			return;
		}
		BeamDetailingModel ciAPFFgoskh = BeamMcpTools.cM1CMmMt9y2(document_0, list, supportScanOptions, flag4, out var string_);
		if (ciAPFFgoskh != null && ciAPFFgoskh.BeamGroups.Count != 0)
		{
			JObject jObject3 = jobject_0;
			bool? flag5;
			if (jObject3 == null)
			{
				flag5 = null;
			}
			else
			{
				JToken? jToken3 = jObject3["open_window"];
				flag5 = ((jToken3 != null) ? new bool?(jToken3.Value<bool>()) : ((bool?)null));
			}
			bool PiYPFYM4Ypf = flag5 ?? true;
			BeamDetailingWindow dFtPFdVYupN = McpUiAutomationHelper.caEClXO7P4U<BeamDetailingWindow>();
			BeamDetailingViewModel DuBPFoXW54p = null;
			McpUiAutomationHelper.rORCl6dDccV(() =>
			{
				DuBPFoXW54p = new BeamDetailingViewModel(IAiPFkBjlHs, document_0, ciAPFFgoskh);
				DuBPFoXW54p.XqFsY5UqwnU();
				if (PiYPFYM4Ypf || dFtPFdVYupN != null)
				{
					if (dFtPFdVYupN != null)
					{
						dFtPFdVYupN.DataContext = DuBPFoXW54p;
						if (!dFtPFdVYupN.IsVisible)
						{
							dFtPFdVYupN.Show();
						}
					}
					else
					{
						dFtPFdVYupN = new BeamDetailingWindow
						{
							DataContext = DuBPFoXW54p
						};
						WindowOwnerHelper.SetRevitOwner(dFtPFdVYupN, uiapplication_0);
						dFtPFdVYupN.Show();
					}
					McpUiAutomationHelper.J7iClrhDxfR();
				}
			});
			BeamMcpTools.bThCMBBrMQZ(DuBPFoXW54p, IAiPFkBjlHs, () =>
			{
				JObject jObject5 = bXkPFtOkh4S;
				object obj;
				if (jObject5 == null)
				{
					obj = null;
				}
				else
				{
					JToken? jToken5 = jObject5["level_name"];
					obj = ((jToken5 == null) ? null : jToken5.Value<string>());
				}
				string text3 = (string)obj;
				if (!string.IsNullOrWhiteSpace(text3))
				{
					BeamMcpTools.tvJCMwlq2yd(DuBPFoXW54p, text3);
				}
				if (jobject_0?["tab_index"] != null)
				{
					DuBPFoXW54p.SelectedCanvasTabIndex = Math.Max(0, Math.Min(3, jobject_0.Value<int>("tab_index")));
				}
				BeamMcpTools.jq5CM0WvMae(DuBPFoXW54p);
			});
			string text = $"Da quet va nap moi {ciAPFFgoskh.BeamGroups.Count} nhom dam voi tuy chon Goi do [Cot={supportScanOptions.IncludeColumns}, Vach={supportScanOptions.IncludeWalls}, Dam={supportScanOptions.IncludeBeams}, Mong={supportScanOptions.IncludeFoundations}, UuTienMong={supportScanOptions.PrioritizeFoundationOverColumn}, ChiActiveView={flag4}].";
			JObject jObject4 = jobject_0;
			bool? flag6;
			if (jObject4 == null)
			{
				flag6 = null;
			}
			else
			{
				JToken? jToken4 = jObject4["capture_preview"];
				flag6 = ((jToken4 != null) ? new bool?(jToken4.Value<bool>()) : ((bool?)null));
			}
			flag2 = flag6;
			if (flag2 == true && dFtPFdVYupN != null)
			{
				string text2 = BeamMcpTools.AxCCM2ZqFvY(dFtPFdVYupN, DuBPFoXW54p, "BeamV1_Rescan");
				if (!string.IsNullOrEmpty(text2))
				{
					mcpToolResult_0.Data["preview_image_path"] = text2;
					mcpToolResult_0.Data["preview_image"] = text2;
					text = text + "\n[OUTPUT_IMAGE]: " + text2;
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["total_groups_loaded"] = ciAPFFgoskh.BeamGroups.Count;
			mcpToolResult_0.Data["scan_options"] = JObject.FromObject(supportScanOptions);
			mcpToolResult_0.Data["message"] = text;
		}
		else
		{
			mcpToolResult_0.Error = (string.IsNullOrEmpty(string_) ? "Khong the phan tich hinh hoc nhip/goi cua dam." : string_);
		}
	}

	private static void iE1C9VtiHHh(JObject jobject_0, JObject jobject_1, UIApplication uiapplication_0, object object_1, Window window_0, BeamDetailingViewModel beamDetailingViewModel_0, BeamDetailingModel beamDetailingModel_0, List<BeamGroupModel> list_0, McpToolResult mcpToolResult_0)
	{
		JObject jObject = jobject_0;
		object obj;
		if (jObject != null)
		{
			JToken? jToken = jObject["sub_action"];
			if (jToken != null)
			{
				obj = jToken.Value<string>();
				if (obj != null)
				{
					goto IL_0055;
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
		JObject jObject2 = jobject_0;
		if (jObject2 != null)
		{
			JToken? jToken2 = jObject2["topology_op"];
			if (jToken2 != null)
			{
				obj = jToken2.Value<string>();
				if (obj != null)
				{
					goto IL_0055;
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
		goto IL_0055;
		IL_0055:
		string uLUPYHvUEIE = ((string)obj).Trim().ToLowerInvariant();
		if (!string.IsNullOrEmpty(uLUPYHvUEIE))
		{
			List<string> jVvPYL5dQrA = new List<string>();
			int VDrPYUbnDU5 = 0;
			string E7aPYC5OO0W = null;
			BeamMcpTools.bThCMBBrMQZ(beamDetailingViewModel_0, uiapplication_0.ActiveUIDocument, () =>
			{
				List<BeamGroupModel> list = SyuC9wXShEm(jobject_1, beamDetailingViewModel_0, beamDetailingModel_0, list_0);
				if (list.Count == 0 && beamDetailingViewModel_0.SelectedGroup != null)
				{
					list.Add(beamDetailingViewModel_0.SelectedGroup);
				}
				List<int> HB3PYea50Yp = zXtC9oFK6H5(jobject_0?["support_indices"]);
				List<int> list2 = zXtC9oFK6H5(jobject_0?["dp_indices"]);
				foreach (BeamGroupModel item in list)
				{
					if (item == null)
					{
						continue;
					}
					BeamMcpTools.ntkCMhdeDN7(beamDetailingViewModel_0, item);
					if (uLUPYHvUEIE == "delete_support")
					{
						item.eAUnbu0d0oI();
						int num = BeamMcpTools.ABeCMRxTY7H(beamDetailingViewModel_0, item, HB3PYea50Yp);
						VDrPYUbnDU5 += num;
						jVvPYL5dQrA.Add($"{item.Name}: xoa {num} goi giua, con {item.Spans.Count} nhip.");
						continue;
					}
					if (uLUPYHvUEIE == "demote_support_to_dp" || uLUPYHvUEIE == "convert_to_dp")
					{
						item.eAUnbu0d0oI();
						int num2 = ((HB3PYea50Yp.Count > 0) ? BeamMcpTools.TwDCMPaG3Vv(beamDetailingViewModel_0, item, HB3PYea50Yp) : ((McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "ConvertSupportsToSecondaryForGroup", item) is int num3) ? num3 : 0));
						VDrPYUbnDU5 += num2;
						jVvPYL5dQrA.Add($"{item.Name}: chuyen {num2} goi thanh Dam phu DP.");
						continue;
					}
					if (uLUPYHvUEIE == "convert_all_beam_supports_to_dp")
					{
						item.eAUnbu0d0oI();
						int num4 = ((McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "ConvertSupportsToSecondaryForGroup", item) is int num5) ? num5 : 0);
						VDrPYUbnDU5 += num4;
						jVvPYL5dQrA.Add($"{item.Name}: chuyen {num4} goi dam thanh Dam phu DP.");
						continue;
					}
					if (uLUPYHvUEIE == "promote_dp_to_support" || uLUPYHvUEIE == "convert_dp_to_support" || uLUPYHvUEIE == "convert_all_dp_to_supports")
					{
						int num6 = 0;
						if (list2.Count != 0 && !(uLUPYHvUEIE == "convert_all_dp_to_supports"))
						{
							foreach (int item2 in (from x in list2.Distinct()
								orderby x descending
								select x).ToList())
							{
								List<SecondaryBeamInfo> list3 = item.SecondaryBeams.OrderBy((SecondaryBeamInfo s) => s.CenterParam).ToList();
								if (item2 - 1 >= 0 && item2 - 1 < list3.Count)
								{
									McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "PromoteSecondaryToSupport", list3[item2 - 1]);
									num6++;
								}
							}
						}
						else
						{
							num6 = ((McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "ConvertSecondaryToSupportForGroup", item) is int num7) ? num7 : 0);
						}
						VDrPYUbnDU5 += num6;
						jVvPYL5dQrA.Add($"{item.Name}: chuyen {num6} DP ve Goi do.");
						continue;
					}
					object obj2;
					if (!(uLUPYHvUEIE == "add_dp_at_mm") && !(uLUPYHvUEIE == "add_dp_at_offset_mm"))
					{
						if (uLUPYHvUEIE == "delete_dp")
						{
							List<SecondaryBeamInfo> list4 = item.SecondaryBeams.OrderBy((SecondaryBeamInfo s) => s.CenterParam).ToList();
							int num8 = 0;
							if (list2.Count == 0)
							{
								num8 = item.SecondaryBeams.Count;
								item.SecondaryBeams.Clear();
							}
							else
							{
								foreach (int item3 in from x in list2.Distinct()
									orderby x descending
									select x)
								{
									if (item3 - 1 >= 0 && item3 - 1 < list4.Count)
									{
										item.SecondaryBeams.Remove(list4[item3 - 1]);
										num8++;
									}
								}
							}
							BeamMcpTools.GWbCMXyt2yC(beamDetailingViewModel_0, item);
							VDrPYUbnDU5 += num8;
							jVvPYL5dQrA.Add($"{item.Name}: xoa {num8} Dam phu DP.");
							continue;
						}
						if (uLUPYHvUEIE == "convert_support_to_virtual")
						{
							item.eAUnbu0d0oI();
							List<BeamDetailingViewModel.SIoXit3SZs7CQ6b6iujt> list5 = beamDetailingViewModel_0.SupportDisplayList.Where((BeamDetailingViewModel.SIoXit3SZs7CQ6b6iujt s) => HB3PYea50Yp.Contains(s.Index + 1)).ToList();
							if (list5.Count > 0)
							{
								McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "ConvertSupportsToVirtual", list5);
								VDrPYUbnDU5 += list5.Count;
								jVvPYL5dQrA.Add($"{item.Name}: chuyen {list5.Count} goi thanh Goi ao.");
							}
							continue;
						}
						if (uLUPYHvUEIE == "add_virtual_support_at_mm")
						{
							JObject jObject4 = jobject_0;
							int? num9;
							if (jObject4 == null)
							{
								num9 = null;
							}
							else
							{
								JToken? jToken4 = jObject4["span_index"];
								num9 = ((jToken4 == null) ? ((int?)null) : new int?(jToken4.Value<int>()));
							}
							int num10 = Math.Max(0, (num9 ?? 1) - 1);
							if (num10 < item.Spans.Count)
							{
								BeamSpanModel beamSpanModel = item.Spans[num10];
								JObject jObject5 = jobject_0;
								double? num11;
								if (jObject5 == null)
								{
									num11 = null;
								}
								else
								{
									JToken? jToken5 = jObject5["distance_from_span_start_mm"];
									num11 = ((jToken5 == null) ? ((double?)null) : new double?(jToken5.Value<double>()));
								}
								double num12 = num11 ?? (beamSpanModel.Length * 0.5);
								JObject jObject6 = jobject_0;
								double? num13;
								if (jObject6 == null)
								{
									num13 = null;
								}
								else
								{
									JToken? jToken6 = jObject6["support_width_mm"];
									num13 = ((jToken6 == null) ? ((double?)null) : new double?(jToken6.Value<double>()));
								}
								double supportWidth = num13 ?? 200.0;
								JObject jObject7 = jobject_0;
								double? num14;
								if (jObject7 != null)
								{
									JToken? jToken7 = jObject7["height_after_mm"];
									num14 = ((jToken7 == null) ? ((double?)null) : new double?(jToken7.Value<double>()));
								}
								else
								{
									num14 = null;
								}
								double heightAfter = num14 ?? beamSpanModel.Height;
								JObject jObject8 = jobject_0;
								double? num15;
								if (jObject8 != null)
								{
									JToken? jToken8 = jObject8["width_after_mm"];
									num15 = ((jToken8 == null) ? ((double?)null) : new double?(jToken8.Value<double>()));
								}
								else
								{
									num15 = null;
								}
								double widthAfter = num15 ?? beamSpanModel.Width;
								if (beamSpanModel.VirtualSupports == null)
								{
									beamSpanModel.VirtualSupports = new List<BeamSectionChangePoint>();
								}
								beamSpanModel.VirtualSupports.Add(new BeamSectionChangePoint
								{
									DistanceFromStart = num12,
									SupportWidth = supportWidth,
									WidthBefore = beamSpanModel.Width,
									HeightBefore = beamSpanModel.Height,
									HeightAfter = heightAfter,
									WidthAfter = widthAfter
								});
								BeamMcpTools.GWbCMXyt2yC(beamDetailingViewModel_0, item);
								VDrPYUbnDU5++;
								jVvPYL5dQrA.Add($"{item.Name}: them Goi ao tai nhip N{num10 + 1} (cach dau nhip {num12:0}mm).");
							}
							continue;
						}
						if (uLUPYHvUEIE == "delete_virtual_support")
						{
							JObject jObject9 = jobject_0;
							int? num16;
							if (jObject9 == null)
							{
								num16 = null;
							}
							else
							{
								JToken? jToken9 = jObject9["span_index"];
								num16 = ((jToken9 != null) ? new int?(jToken9.Value<int>()) : ((int?)null));
							}
							int num17 = Math.Max(0, (num16 ?? 1) - 1);
							if (num17 < item.Spans.Count && item.Spans[num17].VirtualSupports != null)
							{
								int count = item.Spans[num17].VirtualSupports.Count;
								item.Spans[num17].VirtualSupports.Clear();
								BeamMcpTools.GWbCMXyt2yC(beamDetailingViewModel_0, item);
								VDrPYUbnDU5 += count;
								jVvPYL5dQrA.Add($"{item.Name}: xoa {count} Goi ao tren nhip N{num17 + 1}.");
							}
							continue;
						}
						if (uLUPYHvUEIE == "restore_original_spans")
						{
							item.RtUnb1Thv0Z();
							BeamMcpTools.GWbCMXyt2yC(beamDetailingViewModel_0, item);
							VDrPYUbnDU5++;
							jVvPYL5dQrA.Add($"{item.Name}: khoi phuc {item.Spans.Count} nhip goc.");
							continue;
						}
						if (uLUPYHvUEIE == "split_collinear_group_at_span")
						{
							JObject jObject10 = jobject_0;
							int? num18;
							if (jObject10 == null)
							{
								num18 = null;
							}
							else
							{
								JToken? jToken10 = jObject10["split_at_span"];
								num18 = ((jToken10 == null) ? ((int?)null) : new int?(jToken10.Value<int>()));
							}
							int num19 = num18 ?? 2;
							if (McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "SplitBeamGroupAtSpanCore", item, num19 - 1, true) is BeamGroupModel beamGroupModel)
							{
								VDrPYUbnDU5++;
								jVvPYL5dQrA.Add($"Tach '{item.Name}' tai N{num19} -> '{beamGroupModel.Name}'.");
							}
							continue;
						}
						if (uLUPYHvUEIE == "copy_config_to_groups")
						{
							HashSet<string> hashSet = pgNC94FIFQT(jobject_0?["destination_marks"]);
							if (hashSet.Count == 0)
							{
								E7aPYC5OO0W = "Vui long truyen mang 'destination_marks' khi dung copy_config_to_groups.";
								return;
							}
							BeamMcpTools.GWbCMXyt2yC(beamDetailingViewModel_0, item);
							string value = JsonConvert.SerializeObject(item.RebarSets);
							string value2 = JsonConvert.SerializeObject(item.StructuralStirrupList);
							foreach (BeamGroupModel beamGroup in beamDetailingModel_0.BeamGroups)
							{
								if (beamGroup != null && beamGroup != item && (hashSet.Contains(beamGroup.Name ?? "") || hashSet.Contains(McpUiAutomationHelper.RVuClqNxJEY(beamGroup.Name ?? ""))))
								{
									beamGroup.Cover = item.Cover;
									beamGroup.ShopDetailMode = item.ShopDetailMode;
									ObservableCollection<RebarSetModel> observableCollection = JsonConvert.DeserializeObject<ObservableCollection<RebarSetModel>>(value);
									ObservableCollection<BeamStructuralStirrupModel> observableCollection2 = JsonConvert.DeserializeObject<ObservableCollection<BeamStructuralStirrupModel>>(value2);
									if (observableCollection != null)
									{
										int val = ((beamGroup.Spans == null) ? 1 : beamGroup.Spans.Count);
										foreach (RebarSetModel item4 in observableCollection)
										{
											item4.StartSupportIndex = Math.Max(0, Math.Min(val, item4.StartSupportIndex));
											item4.EndSupportIndex = Math.Max(item4.StartSupportIndex, Math.Min(val, item4.EndSupportIndex));
											item4.UpdateName();
										}
										beamGroup.RebarSets = observableCollection;
									}
									if (observableCollection2 != null)
									{
										beamGroup.StructuralStirrupList = observableCollection2;
									}
									OvuC93cVd0B(beamDetailingViewModel_0, beamGroup, bool_0: true, bool_1: true);
									VDrPYUbnDU5++;
									jVvPYL5dQrA.Add($"Sao chep cau hinh thep tu '{item.Name}' sang '{beamGroup.Name}'.");
								}
							}
							continue;
						}
						if (!(uLUPYHvUEIE == "set_detail_mode"))
						{
							E7aPYC5OO0W = "sub_action '" + uLUPYHvUEIE + "' khong hop le.";
							return;
						}
						JObject jObject11 = jobject_0;
						if (jObject11 != null)
						{
							JToken? jToken11 = jObject11["detail_mode"];
							if (jToken11 != null)
							{
								obj2 = jToken11.Value<string>();
								if (obj2 != null)
								{
									goto IL_01a1;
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
						obj2 = "McdAndMcn";
						goto IL_01a1;
					}
					JObject jObject12 = jobject_0;
					double? num20;
					if (jObject12 != null)
					{
						JToken? jToken12 = jObject12["offset_mm"];
						num20 = ((jToken12 == null) ? ((double?)null) : new double?(jToken12.Value<double>()));
					}
					else
					{
						num20 = null;
					}
					double num21 = num20 ?? 1500.0;
					JObject jObject13 = jobject_0;
					double? num22;
					if (jObject13 != null)
					{
						JToken? jToken13 = jObject13["width_mm"];
						num22 = ((jToken13 != null) ? new double?(jToken13.Value<double>()) : ((double?)null));
					}
					else
					{
						num22 = null;
					}
					double num23 = num22 ?? 200.0;
					JObject jObject14 = jobject_0;
					double? num24;
					if (jObject14 == null)
					{
						num24 = null;
					}
					else
					{
						JToken? jToken14 = jObject14["height_mm"];
						num24 = ((jToken14 == null) ? ((double?)null) : new double?(jToken14.Value<double>()));
					}
					double num25 = num24 ?? Math.Max(300.0, item.BeamHeight - 50.0);
					JObject jObject15 = jobject_0;
					object obj3;
					if (jObject15 == null)
					{
						obj3 = null;
					}
					else
					{
						JToken? jToken15 = jObject15["dp_mark"];
						if (jToken15 != null)
						{
							obj3 = jToken15.Value<string>();
							if (obj3 != null)
							{
								goto IL_0819;
							}
						}
						else
						{
							obj3 = null;
						}
					}
					obj3 = "DP";
					goto IL_0819;
					IL_01a1:
					string text3 = ((string)obj2).Trim();
					if (text3.IndexOf("auto", StringComparison.OrdinalIgnoreCase) < 0)
					{
						if (Enum.TryParse<BeamShopDetailMode>(text3, ignoreCase: true, out var result))
						{
							item.ShopDetailMode = result;
						}
					}
					else
					{
						item.ShopDetailMode = ((!BeamMcpTools.GEMCMQSOk7n(item)) ? BeamShopDetailMode.McnOnly : BeamShopDetailMode.McdAndMcn);
					}
					BeamMcpTools.GWbCMXyt2yC(beamDetailingViewModel_0, item);
					VDrPYUbnDU5++;
					jVvPYL5dQrA.Add($"{item.Name}: ShopDetailMode = {item.ShopDetailMode}.");
					continue;
					IL_0819:
					string mark = (string)obj3;
					item.SecondaryBeams.Add(new SecondaryBeamInfo
					{
						CenterParam = num21 / 304.8,
						Width = num23,
						Height = num25,
						Mark = mark
					});
					BeamMcpTools.GWbCMXyt2yC(beamDetailingViewModel_0, item);
					VDrPYUbnDU5++;
					jVvPYL5dQrA.Add($"{item.Name}: them DP ({num23:0}x{num25:0}mm) tai vi tri cach dau dam {num21:0}mm.");
				}
				beamDetailingViewModel_0.T6OsY7BUSQ6();
				BeamMcpTools.jq5CM0WvMae(beamDetailingViewModel_0);
			});
			if (string.IsNullOrEmpty(E7aPYC5OO0W))
			{
				string text = $"Hoan tat topology_action ('{uLUPYHvUEIE}'): {VDrPYUbnDU5} thay doi.\n" + string.Join("\n", jVvPYL5dQrA.Select((string x) => "• " + x));
				JObject jObject3 = jobject_0;
				bool? flag;
				if (jObject3 != null)
				{
					JToken? jToken3 = jObject3["capture_preview"];
					flag = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
				}
				else
				{
					flag = null;
				}
				bool? flag2 = flag;
				if (flag2 == true && window_0 != null)
				{
					string text2 = BeamMcpTools.AxCCM2ZqFvY(window_0, beamDetailingViewModel_0, "BeamV1_Topology");
					if (!string.IsNullOrEmpty(text2))
					{
						mcpToolResult_0.Data["preview_image_path"] = text2;
						mcpToolResult_0.Data["preview_image"] = text2;
						text = text + "\n[OUTPUT_IMAGE]: " + text2;
					}
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["changed_count"] = VDrPYUbnDU5;
				mcpToolResult_0.Data["logs"] = new JArray(jVvPYL5dQrA);
				mcpToolResult_0.Data["message"] = text;
			}
			else
			{
				mcpToolResult_0.Error = E7aPYC5OO0W;
			}
		}
		else
		{
			mcpToolResult_0.Error = "Vui long truyen 'sub_action' cho topology_action.";
		}
	}

	private static void Q4oC9nygx72(JObject jobject_0, JObject jobject_1, UIApplication uiapplication_0, Document document_0, Window window_0, BeamDetailingViewModel beamDetailingViewModel_0, BeamDetailingModel beamDetailingModel_0, List<BeamGroupModel> list_0, McpToolResult mcpToolResult_0)
	{
		JObject jObject = jobject_0;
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
		bool NDePY3oIsIt = flag2 == true;
		JObject jObject2 = jobject_0;
		bool? flag3;
		if (jObject2 != null)
		{
			JToken? jToken2 = jObject2["capture_preview"];
			flag3 = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
		}
		else
		{
			flag3 = null;
		}
		bool flag4 = flag3 ?? true;
		JObject NjpPYj9IqT7 = (jobject_0?["quick_layout_properties"] as JObject) ?? jobject_0;
		JArray cgtPYNV4vI0 = jobject_0?["extra_unconstrained_layers"] as JArray;
		int gbcPYc4uLy3 = 0;
		int Tw9PYZVkDSM = 0;
		JArray PaNPYT0w7JN = new JArray();
		BeamMcpTools.bThCMBBrMQZ(beamDetailingViewModel_0, uiapplication_0.ActiveUIDocument, () =>
		{
			List<BeamGroupModel> list = SyuC9wXShEm(jobject_1, beamDetailingViewModel_0, beamDetailingModel_0, list_0);
			if (list.Count == 0 && beamDetailingViewModel_0.SelectedGroup != null)
			{
				list.Add(beamDetailingViewModel_0.SelectedGroup);
			}
			BeamQuickLayoutViewModel beamQuickLayoutViewModel = new BeamQuickLayoutViewModel(beamDetailingViewModel_0.BarDiameters, beamDetailingViewModel_0.StirrupHookTypes, beamDetailingViewModel_0.StirrupDistributionTypes);
			if (NjpPYj9IqT7 != null)
			{
				foreach (JProperty item in NjpPYj9IqT7.Properties())
				{
					if (!(item.Name == "action") && !(item.Name == "group_selector") && !(item.Name == "extra_unconstrained_layers"))
					{
						JvyC9moBBGE(beamDetailingViewModel_0, beamQuickLayoutViewModel, item.Name, item.Value, out var _);
					}
				}
			}
			bool flag5 = McpUiAutomationHelper.kGCClfegoaH(beamDetailingViewModel_0, "_suppressCalculateReinforcement", gparam_0: false);
			McpUiAutomationHelper.eZpClSf3RCv(beamDetailingViewModel_0, "_suppressCalculateReinforcement", true);
			McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "SuspendCanvasUpdates");
			try
			{
				foreach (BeamGroupModel item2 in list)
				{
					if (item2 != null && item2.Spans != null && item2.Spans.Count != 0)
					{
						McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "ApplyQuickLayoutToSingleGroup", item2, beamQuickLayoutViewModel);
						if (cgtPYNV4vI0 != null && cgtPYNV4vI0.Count > 0)
						{
							foreach (JObject item3 in cgtPYNV4vI0.OfType<JObject>())
							{
								RebarSetModel rebarSetModel = new RebarSetModel();
								t1VC99wMqIY(beamDetailingViewModel_0, rebarSetModel, item3);
								rebarSetModel.UpdateName();
								rebarSetModel.NotifyLayerDistributionChanged();
								item2.RebarSets.Add(rebarSetModel);
							}
						}
						OvuC93cVd0B(beamDetailingViewModel_0, item2, bool_0: true, bool_1: true);
						gbcPYc4uLy3++;
						PaNPYT0w7JN.Add(item2.Name ?? "");
					}
				}
			}
			finally
			{
				McpUiAutomationHelper.eZpClSf3RCv(beamDetailingViewModel_0, "_suppressCalculateReinforcement", flag5);
				McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "ResumeCanvasUpdates", true, true);
			}
			if (list.Count > 0)
			{
				BeamMcpTools.ntkCMhdeDN7(beamDetailingViewModel_0, list[0]);
			}
			beamDetailingViewModel_0.T6OsY7BUSQ6();
			BeamMcpTools.jq5CM0WvMae(beamDetailingViewModel_0);
			if (NDePY3oIsIt && list.Count > 0)
			{
				BeamDetailingViewModel beamDetailingViewModel_1 = beamDetailingViewModel_0;
				JArray jcontainer_ = jobject_0?["rebar_types_filter"] as JArray;
				JObject jObject3 = jobject_0;
				bool? nullable_;
				if (jObject3 != null)
				{
					JToken? jToken3 = jObject3["create_structural_stirrup"];
					nullable_ = ((jToken3 != null) ? jToken3.Value<bool?>() : ((bool?)null));
				}
				else
				{
					nullable_ = null;
				}
				mjmC9QGjKwT(beamDetailingViewModel_1, list, jcontainer_, nullable_);
				Tw9PYZVkDSM = BeamMcpTools.HASCMf9MLqk(document_0, list);
			}
		});
		string text = $"Da ap dung QuickLayout Khong Rang Buoc cho {gbcPYc4uLy3} nhom dam" + ((!NDePY3oIsIt) ? "." : $" va tao {Tw9PYZVkDSM} thanh/nhom thep 3D.");
		if (flag4 && window_0 != null)
		{
			string text2 = BeamMcpTools.AxCCM2ZqFvY(window_0, beamDetailingViewModel_0, "BeamV1_QuickUnconstrained");
			if (!string.IsNullOrEmpty(text2))
			{
				mcpToolResult_0.Data["preview_image_path"] = text2;
				mcpToolResult_0.Data["preview_image"] = text2;
				text = text + "\n[OUTPUT_IMAGE]: " + text2;
			}
		}
		mcpToolResult_0.Success = true;
		mcpToolResult_0.Data["applied_group_count"] = gbcPYc4uLy3;
		mcpToolResult_0.Data["applied_marks"] = PaNPYT0w7JN;
		mcpToolResult_0.Data["created_3d_rebar_count"] = Tw9PYZVkDSM;
		mcpToolResult_0.Data["message"] = text;
	}

	private static void aBPC9sZbmnD(JObject jobject_0, JObject jobject_1, UIApplication uiapplication_0, Document document_0, Window window_0, BeamDetailingViewModel beamDetailingViewModel_0, BeamDetailingModel beamDetailingModel_0, List<BeamGroupModel> list_0, McpToolResult mcpToolResult_0)
	{
		double? num;
		if (jobject_0 != null)
		{
			JToken? jToken = jobject_0["max_bar_length_mm"];
			num = ((jToken == null) ? ((double?)null) : new double?(jToken.Value<double>()));
		}
		else
		{
			num = null;
		}
		double NASPYGrIeey = Math.Max(2000.0, num ?? 11700.0);
		double? num2;
		if (jobject_0 != null)
		{
			JToken? jToken2 = jobject_0["top_lap_multiplier"];
			num2 = ((jToken2 == null) ? ((double?)null) : new double?(jToken2.Value<double>()));
		}
		else
		{
			num2 = null;
		}
		double? num3 = num2;
		double val;
		if (num3.HasValue)
		{
			val = num3.GetValueOrDefault();
		}
		else
		{
			double? num4;
			if (jobject_0 != null)
			{
				JToken? jToken3 = jobject_0["lap_multiplier"];
				num4 = ((jToken3 == null) ? ((double?)null) : new double?(jToken3.Value<double>()));
			}
			else
			{
				num4 = null;
			}
			val = num4 ?? 40.0;
		}
		double cDiPYwHHbBy = Math.Max(10.0, val);
		double? num5;
		if (jobject_0 != null)
		{
			JToken? jToken4 = jobject_0["bottom_lap_multiplier"];
			num5 = ((jToken4 == null) ? ((double?)null) : new double?(jToken4.Value<double>()));
		}
		else
		{
			num5 = null;
		}
		num3 = num5;
		double val2;
		if (num3.HasValue)
		{
			val2 = num3.GetValueOrDefault();
		}
		else
		{
			double? num6;
			if (jobject_0 != null)
			{
				JToken? jToken5 = jobject_0["lap_multiplier"];
				num6 = ((jToken5 == null) ? ((double?)null) : new double?(jToken5.Value<double>()));
			}
			else
			{
				num6 = null;
			}
			val2 = num6 ?? 30.0;
		}
		double Xa5PYQR1tFu = Math.Max(10.0, val2);
		double? num7;
		if (jobject_0 != null)
		{
			JToken? jToken6 = jobject_0["lap_length_mm"];
			num7 = ((jToken6 == null) ? ((double?)null) : jToken6.Value<double?>());
		}
		else
		{
			num7 = null;
		}
		double? CkNPYhfs2gW = num7;
		bool? flag;
		if (jobject_0 != null)
		{
			JToken? jToken7 = jobject_0["splice_top_main"];
			flag = ((jToken7 == null) ? ((bool?)null) : new bool?(jToken7.Value<bool>()));
		}
		else
		{
			flag = null;
		}
		bool XyvPYv1PQUm = flag ?? true;
		bool? flag2;
		if (jobject_0 != null)
		{
			JToken? jToken8 = jobject_0["splice_bottom_main"];
			flag2 = ((jToken8 == null) ? ((bool?)null) : new bool?(jToken8.Value<bool>()));
		}
		else
		{
			flag2 = null;
		}
		bool YABPYBy0HtW = flag2 ?? true;
		bool? flag3;
		if (jobject_0 != null)
		{
			JToken? jToken9 = jobject_0["enable_lap_stirrup_zone"];
			flag3 = ((jToken9 == null) ? ((bool?)null) : new bool?(jToken9.Value<bool>()));
		}
		else
		{
			flag3 = null;
		}
		bool lwdPY0jamfS = flag3 ?? true;
		bool? flag4;
		if (jobject_0 != null)
		{
			JToken? jToken10 = jobject_0["create_3d_rebar"];
			flag4 = ((jToken10 == null) ? ((bool?)null) : new bool?(jToken10.Value<bool>()));
		}
		else
		{
			flag4 = null;
		}
		bool? flag5 = flag4;
		bool x4nPY2RYF8c = flag5 == true;
		bool? flag6;
		if (jobject_0 != null)
		{
			JToken? jToken11 = jobject_0["capture_preview"];
			flag6 = ((jToken11 == null) ? ((bool?)null) : new bool?(jToken11.Value<bool>()));
		}
		else
		{
			flag6 = null;
		}
		bool flag7 = flag6 ?? true;
		int wZNPYrdLjHy = 0;
		int V1WPY62Lsx6 = 0;
		int bNlPYfemdy6 = 0;
		List<string> jkkPYX3EQg1 = new List<string>();
		BeamMcpTools.bThCMBBrMQZ(beamDetailingViewModel_0, uiapplication_0.ActiveUIDocument, () =>
		{
			List<BeamGroupModel> list = SyuC9wXShEm(jobject_1, beamDetailingViewModel_0, beamDetailingModel_0, list_0);
			if (list.Count == 0 && beamDetailingViewModel_0.SelectedGroup != null)
			{
				list.Add(beamDetailingViewModel_0.SelectedGroup);
			}
			foreach (BeamGroupModel item in list)
			{
				if (item?.Spans != null && item.Spans.Count != 0 && item.RebarSets != null)
				{
					BeamMcpTools.ntkCMhdeDN7(beamDetailingViewModel_0, item);
					int count = item.Spans.Count;
					double[] array = new double[count + 1];
					array[0] = 0.0;
					for (int i = 0; i < count; i++)
					{
						array[i + 1] = array[i] + item.Spans[i].Length;
					}
					List<RebarSetModel> list2 = new List<RebarSetModel>();
					bool flag8 = false;
					foreach (RebarSetModel item2 in item.RebarSets.ToList())
					{
						if (item2 != null)
						{
							bool flag9 = (item2.Type == BeamRebarType.TopMain) & XyvPYv1PQUm;
							bool flag10 = (item2.Type == BeamRebarType.BottomMain) & YABPYBy0HtW;
							if (flag9 || flag10)
							{
								int num8 = Math.Max(0, Math.Min(count, item2.StartSupportIndex));
								int num9 = Math.Max(num8, Math.Min(count, item2.EndSupportIndex));
								double num10 = array[num9] - array[num8] + item2.AnchorLeft + item2.AnchorRight;
								if (!(num10 > NASPYGrIeey) || num9 - num8 < 1)
								{
									list2.Add(item2);
								}
								else
								{
									double num11 = KayC9ka9bJJ(item2.Diameter);
									double num12 = CkNPYhfs2gW ?? (Math.Ceiling((flag9 ? cDiPYwHHbBy : Xa5PYQR1tFu) * num11 / 10.0) * 10.0);
									List<int> list3 = fkdC96L7EF4(item, array, num8, num9, item2.AnchorLeft, item2.AnchorRight, num12, NASPYGrIeey);
									if (list3.Count == 0)
									{
										int num13 = ycZC9rVcxfE(item, num8, num9, flag9, NASPYGrIeey);
										if (num13 > 0)
										{
											count = item.Spans.Count;
											array = new double[count + 1];
											for (int j = 0; j < count; j++)
											{
												array[j + 1] = array[j] + item.Spans[j].Length;
											}
											num9 = Math.Min(count, num9 + 1);
											list3.Add(num13);
										}
									}
									if (list3.Count == 0)
									{
										list2.Add(item2);
									}
									else
									{
										List<int> list4 = new List<int> { num8 };
										list4.AddRange(list3);
										list4.Add(num9);
										for (int k = 0; k < list4.Count - 1; k++)
										{
											int num14 = list4[k];
											int num15 = list4[k + 1];
											bool flag11 = k == 0;
											bool flag12 = k == list4.Count - 2;
											double num16 = XcyC9XwfVLb(item, num14);
											double num17 = XcyC9XwfVLb(item, num15);
											double anchorLeft = (flag11 ? item2.AnchorLeft : Math.Round(0.5 * num16 + 0.5 * num12));
											double anchorRight = ((!flag12) ? Math.Round(0.5 * num17 + 0.5 * num12) : item2.AnchorRight);
											double anchorXLeft = (flag11 ? item2.AnchorXLeft : 0.0);
											double anchorXRight = (flag12 ? item2.AnchorXRight : 0.0);
											RebarSetModel rebarSetModel = LWqC90gKF3M(item2);
											rebarSetModel.StartSupportIndex = num14;
											rebarSetModel.EndSupportIndex = num15;
											rebarSetModel.IsAutoAnchor = false;
											rebarSetModel.AnchorLeft = anchorLeft;
											rebarSetModel.AnchorRight = anchorRight;
											rebarSetModel.AnchorXLeft = anchorXLeft;
											rebarSetModel.AnchorXRight = anchorXRight;
											rebarSetModel.SelectedHookStart = ((!flag11) ? null : item2.SelectedHookStart);
											rebarSetModel.SelectedHookEnd = ((!flag12) ? null : item2.SelectedHookEnd);
											rebarSetModel.UpdateName();
											rebarSetModel.NotifyLayerDistributionChanged();
											list2.Add(rebarSetModel);
											V1WPY62Lsx6++;
										}
										wZNPYrdLjHy++;
										flag8 = true;
										jkkPYX3EQg1.Add($"{item.Name}: Cat thanh {item2.Type} L{item2.LayerIndex} ({item2.Quantity}{item2.Diameter}, L_goc~{num10:0}mm > {NASPYGrIeey:0}mm) thanh {list4.Count - 1} doan tai goi [{string.Join(", ", list3.Select((int x) => "G" + (x + 1)))}], L_noi={num12:0}mm.");
									}
								}
							}
							else
							{
								list2.Add(item2);
							}
						}
					}
					if (flag8)
					{
						item.RebarSets = new ObservableCollection<RebarSetModel>(list2);
						if (lwdPY0jamfS)
						{
							foreach (RebarSetModel item3 in item.RebarSets.Where((RebarSetModel x) => x != null && x.Type == BeamRebarType.Stirrup))
							{
								item3.StirrupDist = StirrupDistributionType.LapZone;
								item3.NotifyStirrupUpdate();
							}
						}
						OvuC93cVd0B(beamDetailingViewModel_0, item, bool_0: false, bool_1: true);
					}
				}
			}
			BeamMcpTools.jq5CM0WvMae(beamDetailingViewModel_0);
			if (x4nPY2RYF8c && wZNPYrdLjHy > 0)
			{
				mjmC9QGjKwT(beamDetailingViewModel_0, list, null, null);
				bNlPYfemdy6 = BeamMcpTools.HASCMf9MLqk(document_0, list);
			}
		});
		string text = ((wZNPYrdLjHy <= 0) ? $"Tat ca cac thanh thep chu trong pham vi deu co chieu dai <= {NASPYGrIeey:0}mm, khong can cat noi." : ($"Da tu dong cat va bo tri moi noi chong (max={NASPYGrIeey:0}mm) cho {wZNPYrdLjHy} nhom thanh chu -> sinh {V1WPY62Lsx6} phan doan:\n" + string.Join("\n", jkkPYX3EQg1.Select((string d) => "• " + d))));
		if (flag7 && window_0 != null)
		{
			string text2 = BeamMcpTools.AxCCM2ZqFvY(window_0, beamDetailingViewModel_0, "BeamV1_LapSplice");
			if (!string.IsNullOrEmpty(text2))
			{
				mcpToolResult_0.Data["preview_image_path"] = text2;
				mcpToolResult_0.Data["preview_image"] = text2;
				text = text + "\n[OUTPUT_IMAGE]: " + text2;
			}
		}
		mcpToolResult_0.Success = true;
		mcpToolResult_0.Data["spliced_bar_sets"] = wZNPYrdLjHy;
		mcpToolResult_0.Data["segments_created"] = V1WPY62Lsx6;
		mcpToolResult_0.Data["created_3d_rebar_count"] = bNlPYfemdy6;
		mcpToolResult_0.Data["details"] = new JArray(jkkPYX3EQg1);
		mcpToolResult_0.Data["message"] = text;
	}

	private static void zeGC9H03RJd(JObject jobject_0, JObject jobject_1, UIApplication uiapplication_0, Document document_0, object object_1, BeamDetailingViewModel beamDetailingViewModel_0, BeamDetailingModel beamDetailingModel_0, List<BeamGroupModel> list_0, McpToolResult mcpToolResult_0)
	{
		JObject jObject = jobject_0;
		object obj;
		if (jObject != null)
		{
			JToken? jToken = jObject["clear_scope"];
			if (jToken != null)
			{
				obj = jToken.Value<string>();
				if (obj != null)
				{
					goto IL_005c;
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
		obj = "CurrentBeam";
		goto IL_005c;
		IL_005c:
		string bXgPYSq0fre = ((string)obj).Trim().ToLowerInvariant();
		JObject jObject2 = jobject_0;
		bool? flag;
		if (jObject2 != null)
		{
			JToken? jToken2 = jObject2["clear_rebar_config"];
			flag = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
		}
		else
		{
			flag = null;
		}
		bool BDTPYqUT2qR = flag ?? true;
		JObject jObject3 = jobject_0;
		bool? flag2;
		if (jObject3 != null)
		{
			JToken? jToken3 = jObject3["reset_support_geometry"];
			flag2 = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
		}
		else
		{
			flag2 = null;
		}
		bool? flag3 = flag2;
		bool mMrPYOdPTHF = flag3 == true;
		JObject jObject4 = jobject_0;
		bool? flag4;
		if (jObject4 != null)
		{
			JToken? jToken4 = jObject4["clear_extensible_storage"];
			flag4 = ((jToken4 == null) ? ((bool?)null) : new bool?(jToken4.Value<bool>()));
		}
		else
		{
			flag4 = null;
		}
		flag3 = flag4;
		bool flag5;
		if (flag3.HasValue)
		{
			flag5 = flag3 == true;
		}
		else
		{
			JObject jObject5 = jobject_0;
			bool? flag6;
			if (jObject5 != null)
			{
				JToken? jToken5 = jObject5["clear_sqlite_db"];
				flag6 = ((jToken5 == null) ? ((bool?)null) : new bool?(jToken5.Value<bool>()));
			}
			else
			{
				flag6 = null;
			}
			flag5 = flag6 ?? true;
		}
		bool bg7PYgIH7Q3 = flag5;
		JObject jObject6 = jobject_0;
		bool? flag7;
		if (jObject6 != null)
		{
			JToken? jToken6 = jObject6["clear_disk_files"];
			flag7 = ((jToken6 == null) ? ((bool?)null) : new bool?(jToken6.Value<bool>()));
		}
		else
		{
			flag7 = null;
		}
		flag3 = flag7;
		bool fqrPYaRyVXV = flag3 == true;
		JObject jObject7 = jobject_0;
		bool? flag8;
		if (jObject7 != null)
		{
			JToken? jToken7 = jObject7["delete_3d_revit_rebars"];
			flag8 = ((jToken7 == null) ? ((bool?)null) : new bool?(jToken7.Value<bool>()));
		}
		else
		{
			flag8 = null;
		}
		flag3 = flag8;
		bool VOlPYuOk5pT = flag3 == true;
		int XuPPYKYrRrJ = 0;
		int L4BPY1qscqe = 0;
		BeamMcpTools.bThCMBBrMQZ(beamDetailingViewModel_0, uiapplication_0.ActiveUIDocument, () =>
		{
			List<BeamGroupModel> list;
			object obj2;
			if (bXgPYSq0fre == "all" || bXgPYSq0fre == "allproject" || bXgPYSq0fre == "all_beams")
			{
				list = beamDetailingModel_0.BeamGroups.ToList();
			}
			else
			{
				if (bXgPYSq0fre == "currentlevel" || bXgPYSq0fre == "current_story" || bXgPYSq0fre == "level")
				{
					JObject jObject8 = jobject_0;
					if (jObject8 == null)
					{
						obj2 = null;
					}
					else
					{
						JToken? jToken8 = jObject8["level_name"];
						if (jToken8 == null)
						{
							obj2 = null;
						}
						else
						{
							obj2 = jToken8.Value<string>();
							if (obj2 != null)
							{
								goto IL_0275;
							}
						}
					}
					obj2 = beamDetailingViewModel_0.SelectedFloorPlanLevel;
					goto IL_0275;
				}
				list = ((!(bXgPYSq0fre == "checkedintree") && !(bXgPYSq0fre == "selectedgroups") && !(bXgPYSq0fre == "selected_groups")) ? ((list_0 != null && list_0.Count > 0) ? list_0 : ((beamDetailingViewModel_0.SelectedGroup == null) ? new List<BeamGroupModel>() : new List<BeamGroupModel> { beamDetailingViewModel_0.SelectedGroup })) : SyuC9wXShEm(jobject_1, beamDetailingViewModel_0, beamDetailingModel_0, list_0));
			}
			goto IL_0027;
			IL_0027:
			if (VOlPYuOk5pT && list.Count > 0)
			{
				L4BPY1qscqe = GnfC92kIs1o(document_0, list);
			}
			string text = BeamConfigRepository.qsFnzsnElEu(beamDetailingViewModel_0.ConfigFolderPath);
			foreach (BeamGroupModel item in list)
			{
				if (item != null)
				{
					if (mMrPYOdPTHF)
					{
						item.RtUnb1Thv0Z();
					}
					if (BDTPYqUT2qR)
					{
						item.RebarSets?.Clear();
						item.StructuralStirrupList?.Clear();
					}
					if (bg7PYgIH7Q3)
					{
						if (item.HostElement != null)
						{
							BeamConfigRepository.InMemoryConfigs.Remove(item.HostElement.UniqueId);
							DY8C98CEpHc(item.HostElement);
						}
						if (item.Spans != null)
						{
							foreach (BeamSpanModel span in item.Spans)
							{
								if (span?.BeamElement != null)
								{
									BeamConfigRepository.InMemoryConfigs.Remove(span.BeamElement.UniqueId);
									DY8C98CEpHc(span.BeamElement);
								}
							}
						}
						if (!string.IsNullOrEmpty(text) && File.Exists(text))
						{
							cCoC9fGNnxU(text, item);
						}
					}
					if (fqrPYaRyVXV && !string.IsNullOrEmpty(beamDetailingViewModel_0.ConfigFolderPath) && Directory.Exists(beamDetailingViewModel_0.ConfigFolderPath))
					{
						CpLC9IBolqZ(beamDetailingViewModel_0.ConfigFolderPath, item);
					}
					if (!bg7PYgIH7Q3 & BDTPYqUT2qR)
					{
						BeamMcpTools.GWbCMXyt2yC(beamDetailingViewModel_0, item);
					}
					XuPPYKYrRrJ++;
				}
			}
			beamDetailingViewModel_0.T6OsY7BUSQ6();
			BeamMcpTools.jq5CM0WvMae(beamDetailingViewModel_0);
			return;
			IL_0275:
			string EqxPY4bMcSr = (string)obj2;
			list = beamDetailingModel_0.BeamGroups.Where((BeamGroupModel g) => g != null && McpUiAutomationHelper.XKdClKXXd59(g.LevelName, EqxPY4bMcSr)).ToList();
			goto IL_0027;
		});
		mcpToolResult_0.Success = true;
		mcpToolResult_0.Data["cleared_group_count"] = XuPPYKYrRrJ;
		mcpToolResult_0.Data["deleted_3d_rebar_count"] = L4BPY1qscqe;
		mcpToolResult_0.Data["message"] = $"Da xoa du lieu thep cho {XuPPYKYrRrJ} nhom dam (Scope={bXgPYSq0fre}, ResetGoi={mMrPYOdPTHF}, XoaDB={bg7PYgIH7Q3}, XoaFile={fqrPYaRyVXV}, Xoa3D={L4BPY1qscqe} thanh).";
	}

	private static void MT2C9UpNBgj(JObject jobject_0, object object_1, UIApplication uiapplication_0, object object_2, object object_3, BeamDetailingViewModel beamDetailingViewModel_0, BeamDetailingModel beamDetailingModel_0, List<BeamGroupModel> list_0, McpToolResult mcpToolResult_0)
	{
		JObject jObject = jobject_0;
		object obj;
		if (jObject != null)
		{
			JToken? jToken = jObject["sub_action"];
			if (jToken != null)
			{
				obj = jToken.Value<string>();
				if (obj != null)
				{
					goto IL_004e;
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
		JObject jObject2 = jobject_0;
		if (jObject2 != null)
		{
			JToken? jToken2 = jObject2["persistence_op"];
			if (jToken2 != null)
			{
				obj = jToken2.Value<string>();
				if (obj != null)
				{
					goto IL_004e;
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
		goto IL_004e;
		IL_004e:
		string JmOPAd3jylM = ((string)obj).Trim().ToLowerInvariant();
		JObject jObject3 = jobject_0;
		object obj2;
		if (jObject3 != null)
		{
			JToken? jToken3 = jObject3["file_path"];
			obj2 = ((jToken3 == null) ? null : jToken3.Value<string>());
		}
		else
		{
			obj2 = null;
		}
		string bdePFVAlUYC = (string)obj2;
		JObject jObject4 = jobject_0;
		object value;
		if (jObject4 != null)
		{
			JToken? jToken4 = jObject4["db_path"];
			value = ((jToken4 == null) ? null : jToken4.Value<string>());
		}
		else
		{
			value = null;
		}
		string oLGPAYRXjFw = (string.IsNullOrWhiteSpace((string?)value) ? BeamConfigRepository.qsFnzsnElEu(beamDetailingViewModel_0.ConfigFolderPath) : jobject_0.Value<string>("db_path"));
		string S3lPAzQPtjw = null;
		string wHyPAtFlFL6 = "";
		BeamMcpTools.bThCMBBrMQZ(beamDetailingViewModel_0, uiapplication_0.ActiveUIDocument, () =>
		{
			BeamRebarSpreadsheetViewModel s3mxD9sSqxPawpg802a9 = new BeamRebarSpreadsheetViewModel(beamDetailingViewModel_0, oLGPAYRXjFw);
			JObject jObject5 = jobject_0;
			object obj3;
			if (jObject5 == null)
			{
				obj3 = null;
			}
			else
			{
				JToken? jToken5 = jObject5["layer"];
				if (jToken5 != null)
				{
					obj3 = jToken5.Value<string>();
					if (obj3 != null)
					{
						goto IL_0027;
					}
				}
				else
				{
					obj3 = null;
				}
			}
			obj3 = "detailing";
			goto IL_0027;
			IL_0027:
			string text = ((string)obj3).Trim().ToLowerInvariant();
			if (!(text == "design"))
			{
				McpUiAutomationHelper.eZpClSf3RCv(s3mxD9sSqxPawpg802a9, "IsDetailingLayer", true);
			}
			else
			{
				McpUiAutomationHelper.eZpClSf3RCv(s3mxD9sSqxPawpg802a9, "IsDesignLayer", true);
			}
			s3mxD9sSqxPawpg802a9.mBFsS4SkXS1();
			if (!(JmOPAd3jylM == "read_rows"))
			{
				if (JmOPAd3jylM == "update_rows_and_commit")
				{
					JArray jArray = jobject_0?["row_edits"] as JArray;
					int num = 0;
					if (jArray != null)
					{
						foreach (JObject item in jArray.OfType<JObject>())
						{
							string j3OPFsYe7N8 = item.Value<string>("beam_mark");
							int? num2;
							if (item["span_index"] == null)
							{
								num2 = null;
							}
							else
							{
								int num3 = item.Value<int>("span_index");
								JObject jObject6 = jobject_0;
								int num4;
								if (jObject6 == null)
								{
									num4 = 0;
								}
								else
								{
									JToken? jToken6 = jObject6["index_base"];
									num4 = ((((jToken6 != null) ? new int?(jToken6.Value<int>()) : ((int?)null)) == 1) ? 1 : 0);
								}
								num2 = num3 - ((num4 != 0) ? 1 : 0);
							}
							int? qIDPFHHPcEt = num2;
							JToken? jToken7 = item["row_index"];
							int? num5 = ((jToken7 == null) ? ((int?)null) : jToken7.Value<int?>());
							IEnumerable<BeamRebarSpreadsheetRow> enumerable = ((num5.HasValue && num5.Value >= 0 && num5.Value < s3mxD9sSqxPawpg802a9.AllRows.Count) ? new BeamRebarSpreadsheetRow[1] { s3mxD9sSqxPawpg802a9.AllRows[num5.Value] } : s3mxD9sSqxPawpg802a9.AllRows.Where((BeamRebarSpreadsheetRow r) =>
							{
								if (!string.IsNullOrWhiteSpace(j3OPFsYe7N8) && !string.Equals(r.BeamMark, j3OPFsYe7N8, StringComparison.OrdinalIgnoreCase))
								{
									return false;
								}
								return !qIDPFHHPcEt.HasValue || r.SpanIndex == qIDPFHHPcEt.Value;
							}));
							foreach (BeamRebarSpreadsheetRow item2 in enumerable)
							{
								foreach (JProperty item3 in ((item["fields"] as JObject) ?? item).Properties())
								{
									if (!(item3.Name == "beam_mark") && !(item3.Name == "span_index") && !(item3.Name == "row_index") && !(item3.Name == "fields") && JvyC9moBBGE(beamDetailingViewModel_0, item2, item3.Name, item3.Value, out var _))
									{
										item2.IsModified = true;
										num++;
									}
								}
							}
						}
					}
					McpUiAutomationHelper.P3SCl2S5AqM(s3mxD9sSqxPawpg802a9, typeof(BeamRebarSpreadsheetViewModel), "ExecuteSaveToDbOnly");
					BeamMcpTools.jq5CM0WvMae(beamDetailingViewModel_0);
					mcpToolResult_0.Data["edited_cells"] = num;
					wHyPAtFlFL6 = $"Da cap nhat {num} o tren Bang tinh 29 cot va dong bo vao Model V1 + CSDL .htrebar.";
				}
				else if (JmOPAd3jylM == "sync_design_to_detailing")
				{
					if (!string.IsNullOrEmpty(oLGPAYRXjFw) && File.Exists(oLGPAYRXjFw))
					{
						int num6 = NeXC9yWOWDr(beamDetailingViewModel_0, beamDetailingModel_0, oLGPAYRXjFw);
						BeamMcpTools.jq5CM0WvMae(beamDetailingViewModel_0);
						mcpToolResult_0.Data["synced_group_count"] = num6;
						wHyPAtFlFL6 = $"Da dong bo cap nhat DESIGN (ETABS/FEM) sang DETAILING cho {num6} nhom dam.";
					}
					else
					{
						S3lPAzQPtjw = "Chua tim thay tep HtBeamRebar.htrebar de dong bo DESIGN -> DETAILING.";
					}
				}
				else if (JmOPAd3jylM == "export_excel")
				{
					string text2 = (string.IsNullOrWhiteSpace(bdePFVAlUYC) ? Path.Combine(Path.GetTempPath(), "HtAi_Exports", $"BangThepDam_29Cot_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx") : bdePFVAlUYC);
					string directoryName = Path.GetDirectoryName(text2);
					if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
					mhaC9W0mGxI(s3mxD9sSqxPawpg802a9.AllRows, text2);
					mcpToolResult_0.Data["excel_path"] = text2;
					wHyPAtFlFL6 = $"Da xuat Bang tinh 29 cot ({s3mxD9sSqxPawpg802a9.AllRows.Count} nhip) ra Excel:\n[OUTPUT_FILE]: {text2}";
				}
				else if (!(JmOPAd3jylM == "set_config_folder"))
				{
					S3lPAzQPtjw = "sub_action '" + JmOPAd3jylM + "' khong hop le cho spreadsheet_and_persistence.";
				}
				else if (!string.IsNullOrWhiteSpace(bdePFVAlUYC))
				{
					if (!Directory.Exists(bdePFVAlUYC))
					{
						Directory.CreateDirectory(bdePFVAlUYC);
					}
					beamDetailingViewModel_0.ConfigFolderPath = bdePFVAlUYC;
					beamDetailingViewModel_0.LoadGeneralSettingsFromCurrentFolder(bdePFVAlUYC);
					foreach (BeamGroupModel beamGroup in beamDetailingModel_0.BeamGroups)
					{
						BeamMcpTools.GWbCMXyt2yC(beamDetailingViewModel_0, beamGroup);
					}
					mcpToolResult_0.Data["config_folder_path"] = beamDetailingViewModel_0.ConfigFolderPath;
					wHyPAtFlFL6 = $"Da dat ConfigFolderPath = '{beamDetailingViewModel_0.ConfigFolderPath}' va luu dong bo {beamDetailingModel_0.BeamGroups.Count} nhom dam.";
				}
				else
				{
					S3lPAzQPtjw = "Vui long truyen 'file_path' (duong dan thu muc cau hinh).";
				}
			}
			else
			{
				JObject jObject7 = jobject_0;
				int? num7;
				if (jObject7 == null)
				{
					num7 = null;
				}
				else
				{
					JToken? jToken8 = jObject7["offset"];
					num7 = ((jToken8 == null) ? ((int?)null) : new int?(jToken8.Value<int>()));
				}
				int? num8 = num7;
				int count = Math.Max(0, num8.GetValueOrDefault());
				JObject jObject8 = jobject_0;
				int? num9;
				if (jObject8 != null)
				{
					JToken? jToken9 = jObject8["limit"];
					num9 = ((jToken9 != null) ? new int?(jToken9.Value<int>()) : ((int?)null));
				}
				else
				{
					num9 = null;
				}
				num8 = num9;
				int valueOrDefault = num8.GetValueOrDefault();
				int count2 = ((valueOrDefault > 0) ? valueOrDefault : int.MaxValue);
				JArray jArray2 = new JArray();
				foreach (BeamRebarSpreadsheetRow item4 in s3mxD9sSqxPawpg802a9.AllRows.Skip(count).Take(count2))
				{
					jArray2.Add(O50C9SFF94m(item4));
				}
				mcpToolResult_0.Data["db_path"] = oLGPAYRXjFw ?? "";
				mcpToolResult_0.Data["total_rows"] = s3mxD9sSqxPawpg802a9.AllRows.Count;
				mcpToolResult_0.Data["rows"] = jArray2;
				wHyPAtFlFL6 = $"Da doc {jArray2.Count}/{s3mxD9sSqxPawpg802a9.AllRows.Count} dong nhip tu Bang tinh 29 cot (Layer={text}).";
			}
		});
		if (string.IsNullOrEmpty(S3lPAzQPtjw))
		{
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["message"] = wHyPAtFlFL6;
		}
		else
		{
			mcpToolResult_0.Error = S3lPAzQPtjw;
		}
	}

	private static void dJXC9LNCn9r(JObject jobject_0, JObject jobject_1, UIApplication uiapplication_0, Document document_0, Window window_0, BeamDetailingViewModel beamDetailingViewModel_0, BeamDetailingModel beamDetailingModel_0, List<BeamGroupModel> list_0, McpToolResult mcpToolResult_0)
	{
		JObject jObject = jobject_0;
		object obj;
		if (jObject != null)
		{
			JToken? jToken = jObject["sub_action"];
			if (jToken != null)
			{
				obj = jToken.Value<string>();
				if (obj != null)
				{
					goto IL_006b;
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
		JObject jObject2 = jobject_0;
		if (jObject2 != null)
		{
			JToken? jToken2 = jObject2["export_mode"];
			if (jToken2 != null)
			{
				obj = jToken2.Value<string>();
				if (obj != null)
				{
					goto IL_006b;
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
		goto IL_006b;
		IL_006b:
		string SDpPFMRMrw9 = ((string)obj).Trim().ToLowerInvariant();
		string bySPFeMefmO = null;
		StringBuilder DZiPFxYqxP3 = new StringBuilder();
		BeamMcpTools.bThCMBBrMQZ(beamDetailingViewModel_0, uiapplication_0.ActiveUIDocument, () =>
		{
			List<BeamGroupModel> list = SyuC9wXShEm(jobject_1, beamDetailingViewModel_0, beamDetailingModel_0, list_0);
			if (list.Count == 0 && beamDetailingViewModel_0.SelectedGroup != null)
			{
				list.Add(beamDetailingViewModel_0.SelectedGroup);
			}
			if (list.Count == 0)
			{
				bySPFeMefmO = "Khong co nhom dam muc tieu de thuc thi generate_3d_and_export.";
			}
			else
			{
				arGC95xjXxk(document_0, beamDetailingViewModel_0, jobject_0);
				if (!(SDpPFMRMrw9 == "create_3d_rebar"))
				{
					if (SDpPFMRMrw9 == "export_drafting_sheet")
					{
						List<string> list2 = BeamMcpTools.tnlCMJm349W(uiapplication_0.ActiveUIDocument, document_0, beamDetailingViewModel_0, list, out var int_, out var string_);
						if (!string.IsNullOrEmpty(string_))
						{
							bySPFeMefmO = string_;
						}
						else
						{
							mcpToolResult_0.Data["created_sheets"] = new JArray(list2);
							mcpToolResult_0.Data["drafting_element_count"] = int_;
							DZiPFxYqxP3.AppendLine($"Da xuat {list2.Count} Sheet Drafting View ({int_} doi tuong 2D): " + string.Join("; ", list2));
						}
					}
					else if (!(SDpPFMRMrw9 == "create_revit_mcd_mcn"))
					{
						if (!(SDpPFMRMrw9 == "export_autocad_dwg"))
						{
							if (SDpPFMRMrw9 == "export_excel_schedule")
							{
								string text2 = BeamMcpTools.ljgCMvwGgEG(beamDetailingViewModel_0, list, out var int_2, out var double_);
								if (string.IsNullOrEmpty(text2))
								{
									bySPFeMefmO = "Chua co du lieu thep de xuat bang thong ke Excel.";
								}
								else
								{
									beamDetailingViewModel_0.SelectedCanvasTabIndex = 3;
									mcpToolResult_0.Data["excel_path"] = text2;
									mcpToolResult_0.Data["row_count"] = int_2;
									mcpToolResult_0.Data["total_weight_kg"] = Math.Round(double_, 2);
									StringBuilder stringBuilder2 = DZiPFxYqxP3;
									StringBuilder stringBuilder3 = stringBuilder2;
									StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(64, 3, stringBuilder2);
									handler2.AppendLiteral("Da xuat Bang Thong Ke Cot Thep Dam (");
									handler2.AppendFormatted(int_2);
									handler2.AppendLiteral(" dong, ");
									handler2.AppendFormatted(double_, "F2");
									handler2.AppendLiteral(" kg):\n[OUTPUT_FILE]: ");
									handler2.AppendFormatted(text2);
									stringBuilder3.AppendLine(ref handler2);
								}
							}
							else
							{
								bySPFeMefmO = "sub_action '" + SDpPFMRMrw9 + "' khong hop le cho generate_3d_and_export.";
							}
						}
						else
						{
							string text3 = BeamMcpTools.qlACMb5e4h7(document_0, beamDetailingViewModel_0, list, out var bool_);
							mcpToolResult_0.Data["sent_to_autocad"] = bool_;
							mcpToolResult_0.Data["output_path"] = text3 ?? "";
							DZiPFxYqxP3.AppendLine(bool_ ? $"Da xuat truc tiep ban ve trien khai {list.Count} nhom dam sang AutoCAD chuan Iso_HT.dwg." : ("Da ket xuat file kich ban CAD Iso_HT.dwg tai: " + text3 + "\n[OUTPUT_FILE]: " + text3));
						}
					}
					else
					{
						int num = cHMC9uivhox(document_0, beamDetailingViewModel_0, list, jobject_0?["mcd_options"] as JObject, out var string_2);
						if (string.IsNullOrEmpty(string_2))
						{
							mcpToolResult_0.Data["processed_groups"] = num;
							StringBuilder stringBuilder2 = DZiPFxYqxP3;
							StringBuilder stringBuilder4 = stringBuilder2;
							StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(72, 1, stringBuilder2);
							handler2.AppendLiteral("Da tao View Section MCD + MCN kem Auto Dim/Tag tren Revit cho ");
							handler2.AppendFormatted(num);
							handler2.AppendLiteral(" nhom dam.");
							stringBuilder4.AppendLine(ref handler2);
						}
						else
						{
							bySPFeMefmO = string_2;
						}
					}
				}
				else
				{
					BeamDetailingViewModel beamDetailingViewModel_1 = beamDetailingViewModel_0;
					JArray jcontainer_ = jobject_0?["rebar_types_filter"] as JArray;
					JObject jObject4 = jobject_0;
					bool? nullable_;
					if (jObject4 != null)
					{
						JToken? jToken4 = jObject4["create_structural_stirrup"];
						nullable_ = ((jToken4 == null) ? ((bool?)null) : jToken4.Value<bool?>());
					}
					else
					{
						nullable_ = null;
					}
					mjmC9QGjKwT(beamDetailingViewModel_1, list, jcontainer_, nullable_);
					int num2 = BeamMcpTools.HASCMf9MLqk(document_0, list);
					mcpToolResult_0.Data["created_3d_rebar_count"] = num2;
					StringBuilder stringBuilder2 = DZiPFxYqxP3;
					StringBuilder stringBuilder5 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(62, 2, stringBuilder2);
					handler2.AppendLiteral("Da tao/cap nhat ");
					handler2.AppendFormatted(num2);
					handler2.AppendLiteral(" thanh/nhom thep 3D trong Revit cho ");
					handler2.AppendFormatted(list.Count);
					handler2.AppendLiteral(" nhom dam.");
					stringBuilder5.AppendLine(ref handler2);
				}
			}
		});
		if (string.IsNullOrEmpty(bySPFeMefmO))
		{
			JObject jObject3 = jobject_0;
			bool? flag;
			if (jObject3 != null)
			{
				JToken? jToken3 = jObject3["capture_preview"];
				flag = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
			}
			else
			{
				flag = null;
			}
			bool? flag2 = flag;
			if (flag2 == true && window_0 != null)
			{
				string text = BeamMcpTools.AxCCM2ZqFvY(window_0, beamDetailingViewModel_0, "BeamV1_ExecExport");
				if (!string.IsNullOrEmpty(text))
				{
					mcpToolResult_0.Data["preview_image_path"] = text;
					mcpToolResult_0.Data["preview_image"] = text;
					StringBuilder stringBuilder = DZiPFxYqxP3;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder);
					handler.AppendLiteral("[OUTPUT_IMAGE]: ");
					handler.AppendFormatted(text);
					stringBuilder.AppendLine(ref handler);
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["message"] = DZiPFxYqxP3.ToString().Trim();
		}
		else
		{
			mcpToolResult_0.Error = bySPFeMefmO;
		}
	}

	private static bool OT0C9CGkYgP(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return false;
		}
		if (string_0.StartsWith("VM.", StringComparison.OrdinalIgnoreCase) || string_0.StartsWith("Settings.", StringComparison.OrdinalIgnoreCase) || string_0.StartsWith("TitleBlock.", StringComparison.OrdinalIgnoreCase) || string_0.StartsWith("SelectedRevitTitleBlock.", StringComparison.OrdinalIgnoreCase) || string_0.StartsWith("Schedule.", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return string_0.StartsWith("BeamScheduleManagerVM.", StringComparison.OrdinalIgnoreCase);
	}

	private static int Oo7C9iqr2TO(BeamDetailingViewModel beamDetailingViewModel_0, object object_1, object object_2, int int_0, out string string_0, out string string_1)
	{
		string_0 = null;
		string_1 = null;
		if (object_2 == null)
		{
			return 0;
		}
		string text = (((JToken)object_2).Value<string>((object)"op") ?? "set").Trim().ToLowerInvariant();
		string text2 = (((JToken)object_2).Value<string>((object)"path") ?? "").Trim();
		JToken jToken = ((JObject)object_2)["value"] ?? ((JObject)object_2)["fields"] ?? ((JObject)object_2)["overrides"];
		if (string.IsNullOrEmpty(text2))
		{
			string_1 = "Thieu 'path' trong phan tu mutations[].";
			return 0;
		}
		object obj = object_1 ?? beamDetailingViewModel_0;
		string text3 = text2;
		if (text3.StartsWith("VM.", StringComparison.OrdinalIgnoreCase))
		{
			obj = beamDetailingViewModel_0;
			text3 = text3.Substring(3);
		}
		else if (!text3.StartsWith("Settings.", StringComparison.OrdinalIgnoreCase))
		{
			if (!text3.StartsWith("TitleBlock.", StringComparison.OrdinalIgnoreCase))
			{
				if (text3.StartsWith("Schedule.", StringComparison.OrdinalIgnoreCase))
				{
					obj = beamDetailingViewModel_0.BeamScheduleManagerVM;
					text3 = text3.Substring(9);
				}
				else if (text3.StartsWith("Group.", StringComparison.OrdinalIgnoreCase))
				{
					obj = object_1 ?? beamDetailingViewModel_0.SelectedGroup;
					text3 = text3.Substring(6);
				}
			}
			else
			{
				obj = McpUiAutomationHelper.kGCClfegoaH<object>(beamDetailingViewModel_0, "SelectedRevitTitleBlock");
				text3 = text3.Substring(11);
			}
		}
		else
		{
			obj = beamDetailingViewModel_0;
			text3 = text3.Substring(9);
		}
		if (obj != null)
		{
			List<r0HZ8UPAaJMLmx4PMPIc> list = zkvC9eVZqjS(text3);
			if (list.Count == 0)
			{
				string_1 = "Path '" + text2 + "' khong hop le.";
				return 0;
			}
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
					object obj2 = LmUC91CQhg3(item, list[i].Name);
					if (obj2 == null)
					{
						continue;
					}
					if (!list[i].ft9PAKVfWpO)
					{
						list3.Add(obj2);
						continue;
					}
					foreach (object item2 in qZnC9lZA9Xc(obj2 as IEnumerable, list[i].LyHPAEjsojU, int_0))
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
			r0HZ8UPAaJMLmx4PMPIc r0HZ8UPAaJMLmx4PMPIc2 = list[list.Count - 1];
			int num = 0;
			switch (text)
			{
			case "clone":
				foreach (object item3 in list2)
				{
					if (!(LmUC91CQhg3(item3, r0HZ8UPAaJMLmx4PMPIc2.Name) is IList list5))
					{
						continue;
					}
					foreach (object item4 in (!r0HZ8UPAaJMLmx4PMPIc2.ft9PAKVfWpO) ? list5.Cast<object>().ToList() : qZnC9lZA9Xc(list5, r0HZ8UPAaJMLmx4PMPIc2.LyHPAEjsojU, int_0))
					{
						if (item4 != null)
						{
							object obj3 = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(item4), item4.GetType());
							if (obj3 is RebarSetModel rebarSetModel && item4 is RebarSetModel rebarSetModel2)
							{
								rebarSetModel.SelectedShape = rebarSetModel2.SelectedShape;
								rebarSetModel.SelectedHook = rebarSetModel2.SelectedHook;
								rebarSetModel.SelectedHookStart = rebarSetModel2.SelectedHookStart;
								rebarSetModel.SelectedHookEnd = rebarSetModel2.SelectedHookEnd;
							}
							if (jToken is JObject jobject_)
							{
								t1VC99wMqIY(beamDetailingViewModel_0, obj3, jobject_);
							}
							list5.Add(obj3);
							num++;
						}
					}
				}
				string_0 = $"CLONE {num} phan tu tai '{text2}'.";
				return num;
			case "add":
			case "insert":
				foreach (object item5 in list2)
				{
					object obj5 = (string.IsNullOrEmpty(r0HZ8UPAaJMLmx4PMPIc2.Name) ? item5 : LmUC91CQhg3(item5, r0HZ8UPAaJMLmx4PMPIc2.Name));
					if (!(obj5 is IList list6))
					{
						string_1 = $"Target '{text2}' khong phai danh sach IList de thuc hien '{text}'.";
						return 0;
					}
					Type type = SU8C9gwWeF9(obj5.GetType());
					List<JToken> obj6 = ((!(jToken is JArray source) || !(type != typeof(Tuple<int, int>))) ? new List<JToken> { jToken } : source.ToList());
					JToken? jToken2 = ((JObject)object_2)["insert_index"];
					int? num2 = ((jToken2 != null) ? jToken2.Value<int?>() : ((int?)null));
					foreach (JToken item6 in obj6)
					{
						object obj7 = lSeC9TqjYKg(beamDetailingViewModel_0, type, item6, out var string_3);
						if (!string.IsNullOrEmpty(string_3) || obj7 == null)
						{
							string_1 = string_3 ?? ("Khong khoi tao duoc phan tu kieu " + type?.Name + ".");
							return 0;
						}
						if (!num2.HasValue || num2.Value < 0 || num2.Value > list6.Count)
						{
							list6.Add(obj7);
						}
						else
						{
							list6.Insert(num2.Value, obj7);
							num2 = num2.Value + 1;
						}
						num++;
					}
				}
				string_0 = $"{text.ToUpperInvariant()} {num} phan tu vao '{text2}'.";
				return num;
			case "remove":
			case "delete":
				foreach (object item7 in list2)
				{
					if (!(LmUC91CQhg3(item7, r0HZ8UPAaJMLmx4PMPIc2.Name) is IList list7))
					{
						continue;
					}
					if (!r0HZ8UPAaJMLmx4PMPIc2.ft9PAKVfWpO)
					{
						num += list7.Count;
						list7.Clear();
						continue;
					}
					List<object> list8 = qZnC9lZA9Xc(list7, r0HZ8UPAaJMLmx4PMPIc2.LyHPAEjsojU, int_0);
					for (int num3 = list7.Count - 1; num3 >= 0; num3--)
					{
						if (list8.Contains(list7[num3]))
						{
							list7.RemoveAt(num3);
							num++;
						}
					}
				}
				string_0 = $"REMOVE {num} phan tu khop '{text2}'.";
				return num;
			default:
				foreach (object item8 in list2)
				{
					if (!r0HZ8UPAaJMLmx4PMPIc2.ft9PAKVfWpO)
					{
						object obj4 = LmUC91CQhg3(item8, r0HZ8UPAaJMLmx4PMPIc2.Name);
						if (!(jToken is JObject jobject_2) || obj4 == null || EeWC9aQJpCN(obj4.GetType()))
						{
							if (!JvyC9moBBGE(beamDetailingViewModel_0, item8, r0HZ8UPAaJMLmx4PMPIc2.Name, jToken, out var string_2))
							{
								string_1 = string_2;
								return 0;
							}
							UvBC9xHj1Tf(item8, r0HZ8UPAaJMLmx4PMPIc2.Name, null);
							num++;
						}
						else
						{
							num += t1VC99wMqIY(beamDetailingViewModel_0, obj4, jobject_2);
						}
						continue;
					}
					foreach (object item9 in qZnC9lZA9Xc(LmUC91CQhg3(item8, r0HZ8UPAaJMLmx4PMPIc2.Name) as IEnumerable, r0HZ8UPAaJMLmx4PMPIc2.LyHPAEjsojU, int_0))
					{
						if (item9 != null && jToken is JObject jobject_3)
						{
							num += t1VC99wMqIY(beamDetailingViewModel_0, item9, jobject_3);
						}
					}
				}
				string_0 = $"SET '{text2}' ({num} cap nhat).";
				return num;
			case "clear":
				foreach (object item10 in list2)
				{
					if (((!string.IsNullOrEmpty(r0HZ8UPAaJMLmx4PMPIc2.Name)) ? LmUC91CQhg3(item10, r0HZ8UPAaJMLmx4PMPIc2.Name) : item10) is IList list4)
					{
						num += list4.Count;
						list4.Clear();
					}
				}
				string_0 = $"CLEAR {num} phan tu tai '{text2}'.";
				return num;
			}
		}
		string_1 = "Khong tim thay doi tuong goc cho path '" + text2 + "'.";
		return 0;
	}

	private static List<r0HZ8UPAaJMLmx4PMPIc> zkvC9eVZqjS(string string_0)
	{
		List<r0HZ8UPAaJMLmx4PMPIc> list = new List<r0HZ8UPAaJMLmx4PMPIc>();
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
				bool ft9PAKVfWpO = false;
				string lyHPAEjsojU = null;
				if (i < length && string_0[i] == '[')
				{
					ft9PAKVfWpO = true;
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
					lyHPAEjsojU = string_0.Substring(num3, i - num3).Trim();
					if (i < length && string_0[i] == ']')
					{
						i++;
					}
				}
				list.Add(new r0HZ8UPAaJMLmx4PMPIc
				{
					Name = name,
					ft9PAKVfWpO = ft9PAKVfWpO,
					LyHPAEjsojU = lyHPAEjsojU
				});
			}
			return list;
		}
		return list;
	}

	private static List<object> qZnC9lZA9Xc(IEnumerable ienumerable_0, string string_0, int int_0)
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
								if (!fBKC9MhiQSY(obj, i, text.Trim()))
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

	private static bool fBKC9MhiQSY(object object_1, int int_0, string string_0)
	{
		string text2;
		string text3;
		object obj;
		double result;
		double result2;
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			Match match = Regex.Match(string_0, "^([A-Za-z0-9_]+)\\s*(==|!=|>=|<=|~=|~=|>|<|=)\\s*(.+)$");
			if (match.Success)
			{
				string text = match.Groups[1].Value.Trim();
				text2 = match.Groups[2].Value.Trim();
				text3 = match.Groups[3].Value.Trim().Trim('\'', '"');
				if (!string.Equals(text, "Index0", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "RebarIndex", StringComparison.OrdinalIgnoreCase))
				{
					if (string.Equals(text, "SpanNumber", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "SupportNumber", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "RebarNumber", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "DpNumber", StringComparison.OrdinalIgnoreCase))
					{
						obj = int_0 + 1;
					}
					else if (object_1 is RebarSetModel rebarSetModel && string.Equals(text, "StartSupportNumber", StringComparison.OrdinalIgnoreCase))
					{
						obj = rebarSetModel.StartSupportIndex + 1;
					}
					else
					{
						obj = ((object_1 is RebarSetModel rebarSetModel2 && string.Equals(text, "EndSupportNumber", StringComparison.OrdinalIgnoreCase)) ? ((object)(rebarSetModel2.EndSupportIndex + 1)) : LmUC91CQhg3(object_1, text));
					}
				}
				else
				{
					obj = int_0;
				}
				if (obj == null)
				{
					bool flag = string.Equals(text3, "null", StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(text3);
					if (!(text2 == "==") && !(text2 == "="))
					{
						return !flag;
					}
					return flag;
				}
				if (double.TryParse(Convert.ToString(obj, CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, out result) && double.TryParse(text3, NumberStyles.Float, CultureInfo.InvariantCulture, out result2) && text2 != null)
				{
					int length = text2.Length;
					if (length == 1)
					{
						switch (text2[0])
						{
						case '>':
							return result > result2;
						case '=':
							break;
						case '<':
							return result < result2;
						default:
							goto IL_01e0;
						}
						goto IL_01aa;
					}
					if (length == 2)
					{
						switch (text2[0])
						{
						case '!':
							if (text2 == "!=")
							{
								return Math.Abs(result - result2) >= 0.0001;
							}
							break;
						case '>':
							if (text2 == ">=")
							{
								return result >= result2 - 0.0001;
							}
							break;
						case '<':
							if (text2 == "<=")
							{
								return result <= result2 + 0.0001;
							}
							break;
						case '=':
							goto IL_0353;
						}
					}
				}
				goto IL_01e0;
			}
			return false;
		}
		return true;
		IL_01aa:
		return Math.Abs(result - result2) < 0.0001;
		IL_01e0:
		string text4 = obj.ToString() ?? "";
		if (text2 == "~=")
		{
			return text4.IndexOf(text3, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		if (!(text2 == "!="))
		{
			return string.Equals(text4, text3, StringComparison.OrdinalIgnoreCase);
		}
		return !string.Equals(text4, text3, StringComparison.OrdinalIgnoreCase);
		IL_0353:
		if (text2 == "==")
		{
			goto IL_01aa;
		}
		goto IL_01e0;
	}

	private static int t1VC99wMqIY(BeamDetailingViewModel beamDetailingViewModel_0, object object_1, JObject jobject_0)
	{
		if (object_1 == null || jobject_0 == null)
		{
			return 0;
		}
		int num = 0;
		JToken? jToken = jobject_0["IsAutoAnchor"];
		int num2;
		if (jToken == null || !jToken.Value<bool>())
		{
			JToken? jToken2 = jobject_0["is_auto_anchor"];
			num2 = ((jToken2 != null && jToken2.Value<bool>()) ? 1 : 0);
		}
		else
		{
			num2 = 1;
		}
		bool value = (byte)num2 != 0;
		foreach (JProperty item in jobject_0.Properties())
		{
			if (JvyC9moBBGE(beamDetailingViewModel_0, object_1, item.Name, item.Value, out var _))
			{
				UvBC9xHj1Tf(object_1, item.Name, value);
				num++;
			}
		}
		return num;
	}

	private static void UvBC9xHj1Tf(object object_1, string string_0, bool? nullable_0)
	{
		if (object_1 is RebarSetModel rebarSetModel && nullable_0 != true)
		{
			switch (PCHC9qB5C1R(string_0))
			{
			case "anchorleft":
			case "anchorright":
			case "anchorxleft":
			case "anchorxright":
			case "anchorleftmm":
			case "anchorrightmm":
			case "hookleftmm":
			case "hookrightmm":
				rebarSetModel.IsAutoAnchor = false;
				break;
			}
		}
	}

	private static bool JvyC9moBBGE(BeamDetailingViewModel beamDetailingViewModel_0, object object_1, string string_0, IEnumerable<JToken> ienumerable_0, out string string_1)
	{
		string_1 = null;
		if (object_1 == null || string.IsNullOrWhiteSpace(string_0))
		{
			string_1 = "Target hoac ten thuoc tinh rong.";
			return false;
		}
		if (object_1 is RebarSetModel rebarSetModel_ && YUyC9jU6PG1(beamDetailingViewModel_0, rebarSetModel_, string_0, ienumerable_0))
		{
			return true;
		}
		Type type = object_1.GetType();
		PropertyInfo propertyInfo = Uk7C97ObqdE(type, string_0);
		if (!(propertyInfo != null) || !propertyInfo.CanWrite)
		{
			FieldInfo fieldInfo = WQ5C9Ot3hVD(type, string_0);
			if (fieldInfo != null)
			{
				if (VEQC9N8jvOE(beamDetailingViewModel_0, ienumerable_0, fieldInfo.FieldType, out var object_2, out string_1))
				{
					fieldInfo.SetValue(object_1, object_2);
					return true;
				}
				return false;
			}
			string_1 = $"Khong tim thay thuoc tinh/truong ghi duoc '{string_0}' tren kieu '{type.Name}'.";
			return false;
		}
		if (VEQC9N8jvOE(beamDetailingViewModel_0, ienumerable_0, propertyInfo.PropertyType, out var object_3, out string_1))
		{
			propertyInfo.SetValue(object_1, object_3, null);
			return true;
		}
		return false;
	}

	private static bool YUyC9jU6PG1(BeamDetailingViewModel beamDetailingViewModel_0, RebarSetModel rebarSetModel_0, string string_0, IEnumerable<JToken> ienumerable_0)
	{
		string text = PCHC9qB5C1R(string_0);
		if (!(text == "spec") || ienumerable_0 == null)
		{
			switch (text)
			{
			case "anchorleftmm":
				rebarSetModel_0.IsAutoAnchor = false;
				rebarSetModel_0.AnchorLeft = ienumerable_0.Value<double>();
				return true;
			case "startsupportnumber":
				rebarSetModel_0.StartSupportIndex = Math.Max(0, ienumerable_0.Value<int>() - 1);
				return true;
			case "anchorrightmm":
				rebarSetModel_0.IsAutoAnchor = false;
				rebarSetModel_0.AnchorRight = ienumerable_0.Value<double>();
				return true;
			case "hookrightmm":
				rebarSetModel_0.IsAutoAnchor = false;
				rebarSetModel_0.AnchorXRight = ienumerable_0.Value<double>();
				return true;
			case "endsupportnumber":
				rebarSetModel_0.EndSupportIndex = Math.Max(0, ienumerable_0.Value<int>() - 1);
				return true;
			case "spacingsupportmm":
				rebarSetModel_0.SpacingSupport = ienumerable_0.Value<double>();
				return true;
			default:
				return false;
			case "hookleftmm":
				rebarSetModel_0.IsAutoAnchor = false;
				rebarSetModel_0.AnchorXLeft = ienumerable_0.Value<double>();
				return true;
			case "spacingcentermm":
				rebarSetModel_0.SpacingCenter = ienumerable_0.Value<double>();
				return true;
			}
		}
		string string_1 = ienumerable_0.ToString();
		if (rebarSetModel_0.Type == BeamRebarType.Stirrup)
		{
			McpUiAutomationHelper.NPp0wUPoHKs6w2uTPBXE nPp0wUPoHKs6w2uTPBXE = McpUiAutomationHelper.ebTCl1n93IP(string_1, beamDetailingViewModel_0?.BarDiameters);
			rebarSetModel_0.Diameter = nPp0wUPoHKs6w2uTPBXE.DiameterStr;
			rebarSetModel_0.SpacingSupport = nPp0wUPoHKs6w2uTPBXE.SpacingSupport;
			rebarSetModel_0.SpacingCenter = nPp0wUPoHKs6w2uTPBXE.SpacingCenter;
			rebarSetModel_0.StirrupDist = ((!nPp0wUPoHKs6w2uTPBXE.IsUniform) ? StirrupDistributionType.Files3Zone : StirrupDistributionType.Uniform);
		}
		else
		{
			McpUiAutomationHelper.vaEAerP4tslDMT3ybVHx vaEAerP4tslDMT3ybVHx = McpUiAutomationHelper.AmDCl5nVUZp(string_1, beamDetailingViewModel_0?.BarDiameters, Math.Max(1, rebarSetModel_0.LayerIndex)).FirstOrDefault();
			if (vaEAerP4tslDMT3ybVHx != null)
			{
				rebarSetModel_0.Quantity = vaEAerP4tslDMT3ybVHx.Quantity;
				rebarSetModel_0.Diameter = vaEAerP4tslDMT3ybVHx.DiameterStr;
				rebarSetModel_0.LayerIndex = vaEAerP4tslDMT3ybVHx.LayerIndex;
			}
		}
		return true;
	}

	private static bool VEQC9N8jvOE(BeamDetailingViewModel beamDetailingViewModel_0, object object_1, Type type_0, out object object_2, out string string_0)
	{
		object_2 = null;
		string_0 = null;
		Type type = Nullable.GetUnderlyingType(type_0) ?? type_0;
		if (object_1 == null || ((JToken)object_1).Type == JTokenType.Null)
		{
			if (!type_0.IsValueType || Nullable.GetUnderlyingType(type_0) != null)
			{
				object_2 = null;
				return true;
			}
			object_2 = Activator.CreateInstance(type_0);
			return true;
		}
		try
		{
			if (type == typeof(string))
			{
				object_2 = object_1.ToString();
				return true;
			}
			if (!(type == typeof(bool)))
			{
				if (!(type == typeof(int)))
				{
					if (!(type == typeof(long)))
					{
						if (!(type == typeof(double)))
						{
							if (type.IsEnum)
							{
								if (((JToken)object_1).Type != JTokenType.Integer)
								{
									string text = object_1.ToString().Trim();
									string[] names = Enum.GetNames(type);
									foreach (string text2 in names)
									{
										if (string.Equals(text2, text, StringComparison.OrdinalIgnoreCase) || string.Equals(PCHC9qB5C1R(text2), PCHC9qB5C1R(text), StringComparison.OrdinalIgnoreCase))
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
							if (type == typeof(RebarShape))
							{
								string q = object_1.ToString().Trim();
								if (!string.IsNullOrEmpty(q) && !string.Equals(q, "none", StringComparison.OrdinalIgnoreCase) && !string.Equals(q, "null", StringComparison.OrdinalIgnoreCase))
								{
									object_2 = beamDetailingViewModel_0?.AllRebarShapes?.FirstOrDefault((RebarShape s) => string.Equals(s.Name, q, StringComparison.OrdinalIgnoreCase) || s.Id.bqynAg4Pog4().ToString(CultureInfo.InvariantCulture) == q || s.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
									return true;
								}
								object_2 = null;
								return true;
							}
							if (type == typeof(RebarHookType))
							{
								string q2 = object_1.ToString().Trim();
								if (!string.IsNullOrEmpty(q2) && !string.Equals(q2, "none", StringComparison.OrdinalIgnoreCase) && !string.Equals(q2, "null", StringComparison.OrdinalIgnoreCase))
								{
									object_2 = beamDetailingViewModel_0?.AllHookTypes?.FirstOrDefault((RebarHookType h) => string.Equals(h.Name, q2, StringComparison.OrdinalIgnoreCase) || h.Id.bqynAg4Pog4().ToString(CultureInfo.InvariantCulture) == q2 || h.Name.IndexOf(q2, StringComparison.OrdinalIgnoreCase) >= 0);
									return true;
								}
								object_2 = null;
								return true;
							}
							if (!(type == typeof(List<Tuple<int, int>>)))
							{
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
								if (type.Name.IndexOf("RevitTitleBlockItem", StringComparison.OrdinalIgnoreCase) >= 0)
								{
									string text3 = object_1.ToString().Trim();
									IEnumerable enumerable = McpUiAutomationHelper.kGCClfegoaH<IEnumerable>(beamDetailingViewModel_0, "AvailableRevitTitleBlocks");
									if (enumerable != null)
									{
										foreach (object item in enumerable)
										{
											string text4 = McpUiAutomationHelper.kGCClfegoaH(item, "DisplayName", "");
											if (string.Equals(text4, text3, StringComparison.OrdinalIgnoreCase) || text4.IndexOf(text3, StringComparison.OrdinalIgnoreCase) >= 0)
											{
												object_2 = item;
												return true;
											}
										}
									}
								}
								if (type.Name.IndexOf("DraftingViewTemplateItem", StringComparison.OrdinalIgnoreCase) >= 0)
								{
									string q3 = object_1.ToString().Trim();
									if (beamDetailingViewModel_0?.AvailableDraftingViewTemplates != null)
									{
										object_2 = beamDetailingViewModel_0.AvailableDraftingViewTemplates.FirstOrDefault((MongBangViewTemplateOption t) => string.Equals(t.DisplayName, q3, StringComparison.OrdinalIgnoreCase) || t.DisplayName.IndexOf(q3, StringComparison.OrdinalIgnoreCase) >= 0);
										return true;
									}
								}
								object_2 = ((JToken)object_1).ToObject(type_0);
								return true;
							}
							object_2 = vnuC9cJ2iVP((JToken)object_1);
							return true;
						}
						object_2 = Convert.ToDouble(object_1.ToString(), CultureInfo.InvariantCulture);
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
		catch (Exception ex)
		{
			string_0 = $"Khong the chuyen gia tri '{(JToken)object_1}' sang kieu {type_0.Name}: {ex.Message}";
			return false;
		}
	}

	private static List<Tuple<int, int>> vnuC9cJ2iVP(JToken jtoken_0)
	{
		List<Tuple<int, int>> list = new List<Tuple<int, int>>();
		if (jtoken_0 != null)
		{
			if (jtoken_0.Type != JTokenType.String)
			{
				if (jtoken_0 is JArray jArray)
				{
					foreach (JToken item3 in jArray)
					{
						if (!(item3 is JArray { Count: >=2 } jArray2))
						{
							if (!(item3 is JObject jObject))
							{
								if (item3.Type == JTokenType.String)
								{
									list.AddRange(vnuC9cJ2iVP(item3));
								}
								continue;
							}
							JToken? jToken = jObject["Item1"];
							int item;
							if (jToken != null)
							{
								item = jToken.Value<int>();
							}
							else
							{
								JToken? jToken2 = jObject["first"];
								item = ((jToken2 != null) ? jToken2.Value<int>() : 0);
							}
							JToken? jToken3 = jObject["Item2"];
							int item2;
							if (jToken3 != null)
							{
								item2 = jToken3.Value<int>();
							}
							else
							{
								JToken? jToken4 = jObject["second"];
								item2 = ((jToken4 != null) ? jToken4.Value<int>() : 0);
							}
							list.Add(Tuple.Create(item, item2));
						}
						else
						{
							list.Add(Tuple.Create(jArray2[0].Value<int>(), jArray2[1].Value<int>()));
						}
					}
				}
				return list;
			}
			string[] array = jtoken_0.ToString().Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				Match match = Regex.Match(array[i].Trim(), "(\\d+)\\s*[-:]\\s*(\\d+)");
				if (match.Success && int.TryParse(match.Groups[1].Value, out var result) && int.TryParse(match.Groups[2].Value, out var result2))
				{
					list.Add(Tuple.Create(result, result2));
				}
			}
			return list;
		}
		return list;
	}

	private static object lSeC9TqjYKg(BeamDetailingViewModel beamDetailingViewModel_0, Type type_0, object object_1, out string string_0)
	{
		string_0 = null;
		if (!(type_0 == null) && !(type_0 == typeof(object)))
		{
			if (!EeWC9aQJpCN(type_0))
			{
				object obj = Activator.CreateInstance(type_0);
				if (object_1 is JObject jobject_)
				{
					t1VC99wMqIY(beamDetailingViewModel_0, obj, jobject_);
				}
				if (obj is RebarSetModel rebarSetModel)
				{
					rebarSetModel.UpdateName();
					rebarSetModel.NotifyLayerDistributionChanged();
					if (rebarSetModel.Type == BeamRebarType.Stirrup)
					{
						rebarSetModel.NotifyStirrupUpdate();
					}
				}
				return obj;
			}
			VEQC9N8jvOE(beamDetailingViewModel_0, object_1, type_0, out var object_2, out string_0);
			return object_2;
		}
		string_0 = "Khong xac dinh duoc kieu phan tu cua danh sach.";
		return null;
	}

	private static void OvuC93cVd0B(BeamDetailingViewModel beamDetailingViewModel_0, BeamGroupModel beamGroupModel_0, bool bool_0, bool bool_1)
	{
		if (beamDetailingViewModel_0 == null || beamGroupModel_0 == null)
		{
			return;
		}
		if (beamGroupModel_0.RebarSets != null)
		{
			foreach (RebarSetModel rebarSet in beamGroupModel_0.RebarSets)
			{
				if (rebarSet == null)
				{
					continue;
				}
				if (bool_0 && rebarSet.IsAutoAnchor && rebarSet.Type != BeamRebarType.Stirrup)
				{
					try
					{
						McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "RecalculateAnchorage", rebarSet);
					}
					catch
					{
					}
				}
				rebarSet.UpdateName();
				rebarSet.NotifyLayerDistributionChanged();
				if (rebarSet.Type == BeamRebarType.Stirrup)
				{
					rebarSet.NotifyStirrupUpdate();
				}
			}
		}
		try
		{
			McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "EnsureStructuralStirrupHooksForGroup", beamGroupModel_0);
		}
		catch
		{
		}
		if (bool_1)
		{
			BeamMcpTools.GWbCMXyt2yC(beamDetailingViewModel_0, beamGroupModel_0);
		}
	}

	private static List<string> aEZC9ZEbkVp(BeamDetailingViewModel beamDetailingViewModel_0, BeamGroupModel beamGroupModel_0)
	{
		List<string> list = new List<string>();
		if (beamGroupModel_0 == null || beamGroupModel_0.RebarSets == null || beamGroupModel_0.Spans == null || beamGroupModel_0.Spans.Count == 0)
		{
			return list;
		}
		double num = ((beamGroupModel_0.BeamWidth <= 0.0) ? 220.0 : beamGroupModel_0.BeamWidth);
		double num2 = ((beamGroupModel_0.BeamHeight <= 0.0) ? 400.0 : beamGroupModel_0.BeamHeight);
		double num3 = ((!(beamGroupModel_0.Cover <= 0.0)) ? beamGroupModel_0.Cover : (beamDetailingViewModel_0?.ConcreteCover ?? 25.0));
		double num4 = ((beamDetailingViewModel_0 != null && !(beamDetailingViewModel_0.StirrupDiameter <= 0.0)) ? beamDetailingViewModel_0.StirrupDiameter : 8.0);
		beamGroupModel_0.Spans.Sum((BeamSpanModel s) => s.Length);
		foreach (var item in from r in beamGroupModel_0.RebarSets
			where r != null && (r.Type == BeamRebarType.TopMain || r.Type == BeamRebarType.BottomMain)
			group r by new
			{
				IsTop = (r.Type == BeamRebarType.TopMain),
				LayerIndex = r.LayerIndex
			})
		{
			int num5 = item.Max((RebarSetModel r) => r.Quantity);
			if (num5 >= 2)
			{
				double num6 = item.Max((RebarSetModel r) => KayC9ka9bJJ(r.Diameter));
				double num7 = (num - 2.0 * num3 - 2.0 * num4 - (double)num5 * num6) / (double)(num5 - 1);
				double num8 = Math.Max(num6, (!item.Key.IsTop) ? 25.0 : 30.0);
				if (num7 < num8)
				{
					list.Add($"Khoang ho thong thuy {((!item.Key.IsTop) ? "Thep duoi" : "Thep tren")} Lop {item.Key.LayerIndex} ({num5}D{num6:0} tren b={num:0}mm) dat {num7:F1}mm < {num8:0}mm theo TCVN 5574:2018.");
				}
			}
		}
		double[] array = new double[beamGroupModel_0.Spans.Count + 1];
		for (int num9 = 0; num9 < beamGroupModel_0.Spans.Count; num9++)
		{
			array[num9 + 1] = array[num9] + beamGroupModel_0.Spans[num9].Length;
		}
		for (int num10 = 0; num10 < beamGroupModel_0.RebarSets.Count; num10++)
		{
			RebarSetModel rebarSetModel = beamGroupModel_0.RebarSets[num10];
			if (rebarSetModel == null || rebarSetModel.Type == BeamRebarType.Stirrup)
			{
				continue;
			}
			if (rebarSetModel.Type == BeamRebarType.TopMain || rebarSetModel.Type == BeamRebarType.BottomMain)
			{
				int num11 = Math.Max(0, Math.Min(beamGroupModel_0.Spans.Count, rebarSetModel.StartSupportIndex));
				int num12 = Math.Max(num11, Math.Min(beamGroupModel_0.Spans.Count, rebarSetModel.EndSupportIndex));
				double num13 = array[num12] - array[num11] + rebarSetModel.AnchorLeft + rebarSetModel.AnchorRight;
				if (!(num13 <= 11701.0))
				{
					list.Add($"RebarSets[{num10}] ({rebarSetModel.Type} L{rebarSetModel.LayerIndex}: {rebarSetModel.Quantity}{rebarSetModel.Diameter}) co tong chieu dai uoc tinh {num13:0}mm > 11,700mm (goi y chay revit_beam_v1_execute action='smart_lap_splice').");
				}
			}
			double num14 = num2 - 2.0 * num3;
			if (!(rebarSetModel.AnchorXLeft <= num14 + 1.0) || rebarSetModel.AnchorXRight > num14 + 1.0)
			{
				list.Add($"RebarSets[{num10}] ({rebarSetModel.Type}) co chieu cao be ke ({Math.Max(rebarSetModel.AnchorXLeft, rebarSetModel.AnchorXRight):0}mm) > H - 2*Cover ({num14:0}mm), co nguy co thung bung be tong.");
			}
		}
		return list;
	}

	private static JObject gwbC9PDi3kp(BeamDetailingViewModel beamDetailingViewModel_0, BeamGroupModel beamGroupModel_0, HashSet<string> hashSet_0)
	{
		bool flag = BeamMcpTools.GEMCMQSOk7n(beamGroupModel_0);
		JObject jObject = new JObject
		{
			["index"] = beamGroupModel_0.Index,
			["mark"] = beamGroupModel_0.Name ?? "",
			["level_name"] = beamGroupModel_0.LevelName ?? "",
			["direction"] = beamGroupModel_0.Direction ?? "",
			["structural_role"] = ((!flag) ? "secondary" : "primary"),
			["beam_width_mm"] = beamGroupModel_0.BeamWidth,
			["beam_height_mm"] = beamGroupModel_0.BeamHeight,
			["cover_mm"] = beamGroupModel_0.Cover,
			["shop_detail_mode"] = beamGroupModel_0.ShopDetailMode.ToString(),
			["is_selected_for_drawing"] = beamGroupModel_0.IsSelectedForDrawing,
			["is_curved"] = beamGroupModel_0.IsCurved,
			["is_spline"] = beamGroupModel_0.IsSpline,
			["sweep_angle_deg"] = Math.Round((beamGroupModel_0.Spans == null) ? 0.0 : beamGroupModel_0.Spans.Where((BeamSpanModel x) => x != null).Sum((BeamSpanModel x) => x.SweepAngleDeg), 3),
			["arc_radius_mm"] = Math.Round(beamGroupModel_0.ArcRadiusMm, 1),
			["host_element_id"] = ((beamGroupModel_0.HostElement != null) ? beamGroupModel_0.HostElement.Id.bqynAg4Pog4() : 0),
			["beam_element_ids"] = new JArray(from id in beamGroupModel_0.BeamElementIds ?? new List<ElementId>()
				where id != null
				select id.bqynAg4Pog4()),
			["support_labels"] = new JArray(beamGroupModel_0.SupportLabels ?? new List<string>()),
			["merged_support_params_ft"] = new JArray(beamGroupModel_0.MergedSupportParams ?? new List<double>())
		};
		if (YMmC9ET3RnB(hashSet_0, "spans"))
		{
			JArray jArray = new JArray();
			if (beamGroupModel_0.Spans != null)
			{
				for (int num = 0; num < beamGroupModel_0.Spans.Count; num++)
				{
					BeamSpanModel beamSpanModel = beamGroupModel_0.Spans[num];
					if (beamSpanModel == null)
					{
						continue;
					}
					string text = ((beamGroupModel_0.SupportLabels != null && num < beamGroupModel_0.SupportLabels.Count) ? (beamGroupModel_0.SupportLabels[num] ?? "") : (num + 1).ToString(CultureInfo.InvariantCulture));
					string text2 = ((beamGroupModel_0.SupportLabels != null && num + 1 < beamGroupModel_0.SupportLabels.Count) ? (beamGroupModel_0.SupportLabels[num + 1] ?? "") : (num + 2).ToString(CultureInfo.InvariantCulture));
					JObject jObject2 = new JObject
					{
						["span_index_0"] = num,
						["span_number"] = num + 1,
						["mark"] = beamSpanModel.Mark ?? "",
						["element_id"] = ((beamSpanModel.BeamElement != null) ? beamSpanModel.BeamElement.Id.bqynAg4Pog4() : 0),
						["width_mm"] = beamSpanModel.Width,
						["height_mm"] = beamSpanModel.Height,
						["length_mm"] = beamSpanModel.Length,
						["clear_length_mm"] = Math.Max(0.0, beamSpanModel.Length - 0.5 * beamSpanModel.LeftSupportWidth - 0.5 * beamSpanModel.RightSupportWidth),
						["left_support_type"] = beamSpanModel.LeftSupportType.ToString(),
						["left_support_width_mm"] = beamSpanModel.LeftSupportWidth,
						["left_support_height_mm"] = beamSpanModel.LeftSupportHeight,
						["left_support_label"] = text,
						["right_support_type"] = beamSpanModel.RightSupportType.ToString(),
						["right_support_width_mm"] = beamSpanModel.RightSupportWidth,
						["right_support_height_mm"] = beamSpanModel.RightSupportHeight,
						["right_support_label"] = text2,
						["has_drop_cote"] = beamSpanModel.HasDropCote,
						["is_curved"] = beamSpanModel.IsCurved,
						["is_spline"] = beamSpanModel.IsSpline,
						["sweep_angle_deg"] = Math.Round(beamSpanModel.SweepAngleDeg, 3)
					};
					if (YMmC9ET3RnB(hashSet_0, "virtual_supports") && beamSpanModel.VirtualSupports != null)
					{
						JArray jArray2 = new JArray();
						foreach (BeamSectionChangePoint virtualSupport in beamSpanModel.VirtualSupports)
						{
							if (virtualSupport != null)
							{
								jArray2.Add(new JObject
								{
									["distance_from_start_mm"] = virtualSupport.DistanceFromStart,
									["support_width_mm"] = virtualSupport.SupportWidth,
									["width_before_mm"] = virtualSupport.WidthBefore,
									["height_before_mm"] = virtualSupport.HeightBefore,
									["height_after_mm"] = virtualSupport.HeightAfter,
									["width_after_mm"] = virtualSupport.WidthAfter
								});
							}
						}
						jObject2["virtual_supports"] = jArray2;
					}
					if (YMmC9ET3RnB(hashSet_0, "drops") && beamSpanModel.DropInfos != null)
					{
						JArray jArray3 = new JArray();
						foreach (BeamDropInfo dropInfo in beamSpanModel.DropInfos)
						{
							if (dropInfo != null)
							{
								jArray3.Add(new JObject
								{
									["distance_from_start_mm"] = dropInfo.DistanceFromStart,
									["drop_length_mm"] = dropInfo.DropLength,
									["drop_depth_mm"] = dropInfo.DropDepth
								});
							}
						}
						jObject2["drop_infos"] = jArray3;
					}
					jArray.Add(jObject2);
				}
			}
			jObject["spans"] = jArray;
		}
		if (YMmC9ET3RnB(hashSet_0, "secondary_beams"))
		{
			JArray jArray4 = new JArray();
			if (beamGroupModel_0.SecondaryBeams != null)
			{
				for (int num2 = 0; num2 < beamGroupModel_0.SecondaryBeams.Count; num2++)
				{
					SecondaryBeamInfo secondaryBeamInfo = beamGroupModel_0.SecondaryBeams[num2];
					if (secondaryBeamInfo != null)
					{
						jArray4.Add(new JObject
						{
							["dp_index_0"] = num2,
							["mark"] = secondaryBeamInfo.Mark ?? "",
							["center_param_ft"] = secondaryBeamInfo.CenterParam,
							["distance_from_start_mm"] = Math.Round(secondaryBeamInfo.CenterParam * 304.8, 1),
							["width_mm"] = secondaryBeamInfo.Width,
							["height_mm"] = secondaryBeamInfo.Height
						});
					}
				}
			}
			jObject["secondary_beams"] = jArray4;
		}
		if (YMmC9ET3RnB(hashSet_0, "rebar_sets"))
		{
			JArray jArray5 = new JArray();
			if (beamGroupModel_0.RebarSets != null)
			{
				for (int num3 = 0; num3 < beamGroupModel_0.RebarSets.Count; num3++)
				{
					RebarSetModel rebarSetModel = beamGroupModel_0.RebarSets[num3];
					if (rebarSetModel == null)
					{
						continue;
					}
					JObject jObject3 = new JObject
					{
						["index_0"] = num3,
						["name"] = rebarSetModel.Name ?? "",
						["type"] = rebarSetModel.Type.ToString(),
						["placement_mode"] = rebarSetModel.PlacementMode.ToString(),
						["layer_index"] = rebarSetModel.LayerIndex,
						["quantity"] = rebarSetModel.Quantity,
						["diameter"] = rebarSetModel.Diameter ?? "",
						["start_support_index"] = rebarSetModel.StartSupportIndex,
						["end_support_index"] = rebarSetModel.EndSupportIndex,
						["end_span_index"] = rebarSetModel.EndSpanIndex,
						["is_auto_anchor"] = rebarSetModel.IsAutoAnchor,
						["anchor_left_mm"] = rebarSetModel.AnchorLeft,
						["anchor_right_mm"] = rebarSetModel.AnchorRight,
						["anchor_x_left_mm"] = rebarSetModel.AnchorXLeft,
						["anchor_x_right_mm"] = rebarSetModel.AnchorXRight,
						["layer_distribution_mode"] = rebarSetModel.LayerDistributionMode.ToString(),
						["custom_column_indices"] = rebarSetModel.CustomColumnIndices ?? "",
						["section_index"] = rebarSetModel.SectionIndex ?? "",
						["split_side"] = rebarSetModel.SplitSide.ToString(),
						["stirrup_dist"] = rebarSetModel.StirrupDist.ToString(),
						["spacing_support_mm"] = rebarSetModel.SpacingSupport,
						["spacing_center_mm"] = rebarSetModel.SpacingCenter,
						["stirrup_width_offset_mm"] = rebarSetModel.StirrupWidthOffset,
						["expansion_mode"] = rebarSetModel.ExpansionMode,
						["shape_type"] = rebarSetModel.ShapeType.ToString()
					};
					RebarShape selectedShape = rebarSetModel.SelectedShape;
					object obj;
					if (selectedShape != null)
					{
						obj = selectedShape.Name;
						if (obj != null)
						{
							goto IL_0cf1;
						}
					}
					else
					{
						obj = null;
					}
					obj = rebarSetModel.SelectedShapeName ?? "";
					goto IL_0cf1;
					IL_0cf1:
					jObject3["selected_shape_name"] = (string?)obj;
					RebarHookType selectedHookStart = rebarSetModel.SelectedHookStart;
					object obj2;
					if (selectedHookStart != null)
					{
						obj2 = selectedHookStart.Name;
						if (obj2 != null)
						{
							goto IL_0d1a;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = rebarSetModel.SelectedHookStartName ?? "";
					goto IL_0d1a;
					IL_0d3d:
					object obj3;
					jObject3["selected_hook_end_name"] = (string?)obj3;
					jArray5.Add(jObject3);
					continue;
					IL_0d1a:
					jObject3["selected_hook_start_name"] = (string?)obj2;
					RebarHookType selectedHookEnd = rebarSetModel.SelectedHookEnd;
					if (selectedHookEnd != null)
					{
						obj3 = selectedHookEnd.Name;
						if (obj3 != null)
						{
							goto IL_0d3d;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = rebarSetModel.SelectedHookEndName ?? "";
					goto IL_0d3d;
				}
			}
			jObject["rebar_sets"] = jArray5;
		}
		if (YMmC9ET3RnB(hashSet_0, "structural_stirrups"))
		{
			JArray jArray6 = new JArray();
			if (beamGroupModel_0.StructuralStirrupList != null)
			{
				for (int num4 = 0; num4 < beamGroupModel_0.StructuralStirrupList.Count; num4++)
				{
					BeamStructuralStirrupModel beamStructuralStirrupModel = beamGroupModel_0.StructuralStirrupList[num4];
					if (beamStructuralStirrupModel == null)
					{
						continue;
					}
					JObject jObject4 = new JObject
					{
						["index_0"] = num4,
						["span_index"] = beamStructuralStirrupModel.SpanIndex,
						["diameter"] = beamStructuralStirrupModel.Diameter ?? "D8",
						["use_closed_stirrup"] = beamStructuralStirrupModel.UseClosedStirrup,
						["vertical_indices_string"] = beamStructuralStirrupModel.VerticalIndicesString ?? "",
						["horizontal_indices_string"] = beamStructuralStirrupModel.HorizontalIndicesString ?? "",
						["h_diameter"] = beamStructuralStirrupModel.HDiameter ?? "D8",
						["h_spacing_mm"] = beamStructuralStirrupModel.HSpacing,
						["spacing_support_mm"] = beamStructuralStirrupModel.SpacingSupport,
						["spacing_center_mm"] = beamStructuralStirrupModel.SpacingCenter
					};
					RebarHookType selectedHook = beamStructuralStirrupModel.SelectedHook;
					object obj4;
					if (selectedHook != null)
					{
						obj4 = selectedHook.Name;
						if (obj4 != null)
						{
							goto IL_0f48;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = beamStructuralStirrupModel.SelectedHookName ?? "";
					goto IL_0f48;
					IL_0f71:
					object obj5;
					jObject4["h_selected_hook_name"] = (string?)obj5;
					jObject4["defined_pairs"] = new JArray((beamStructuralStirrupModel.DefinedPairs ?? new List<Tuple<int, int>>()).Select((Tuple<int, int> p) => $"{p.Item1}-{p.Item2}"));
					jObject4["vertical_closed_ranges"] = new JArray((beamStructuralStirrupModel.VerticalClosedRanges ?? new List<Tuple<int, int>>()).Select((Tuple<int, int> p) => $"{p.Item1}-{p.Item2}"));
					jArray6.Add(jObject4);
					continue;
					IL_0f48:
					jObject4["selected_hook_name"] = (string?)obj4;
					RebarHookType hSelectedHook = beamStructuralStirrupModel.HSelectedHook;
					if (hSelectedHook != null)
					{
						obj5 = hSelectedHook.Name;
						if (obj5 != null)
						{
							goto IL_0f71;
						}
					}
					else
					{
						obj5 = null;
					}
					obj5 = beamStructuralStirrupModel.HSelectedHookName ?? "";
					goto IL_0f71;
				}
			}
			jObject["structural_stirrups"] = jArray6;
		}
		if (YMmC9ET3RnB(hashSet_0, "validation"))
		{
			jObject["validation_warnings"] = new JArray(aEZC9ZEbkVp(beamDetailingViewModel_0, beamGroupModel_0));
		}
		return jObject;
	}

	private static JObject OlUC9RR6WCD(BeamDetailingViewModel beamDetailingViewModel_0)
	{
		return new JObject
		{
			["concrete_cover_mm"] = beamDetailingViewModel_0.ConcreteCover,
			["layer_spacing_mm"] = beamDetailingViewModel_0.LayerSpacing,
			["stirrup_diameter_mm"] = beamDetailingViewModel_0.StirrupDiameter,
			["top_anchor_multiplier"] = beamDetailingViewModel_0.TopAnchorMultiplier,
			["bottom_anchor_multiplier"] = beamDetailingViewModel_0.BottomAnchorMultiplier,
			["support_reinforcement_divisor"] = beamDetailingViewModel_0.SupportReinforcementDivisor,
			["midspan_reinforcement_divisor"] = beamDetailingViewModel_0.MidspanReinforcementDivisor,
			["top_add_edge_offset_mm"] = beamDetailingViewModel_0.TopAddEdgeOffset,
			["min_bend_length_mm"] = beamDetailingViewModel_0.MinBendLength,
			["anchor_at_beam_height"] = beamDetailingViewModel_0.AnchorAtBeamHeight,
			["enable_hanger_stirrups"] = beamDetailingViewModel_0.EnableHangerStirrups,
			["hanger_stirrup_count"] = beamDetailingViewModel_0.HangerStirrupCount,
			["hanger_stirrup_spacing_mm"] = beamDetailingViewModel_0.HangerStirrupSpacing,
			["hanger_stirrup_offset_mm"] = beamDetailingViewModel_0.HangerStirrupOffset,
			["enable_diagonal_bars"] = beamDetailingViewModel_0.EnableDiagonalBars,
			["diagonal_bar_angle_deg"] = beamDetailingViewModel_0.DiagonalBarAngle,
			["diagonal_bar_bottom_multiplier"] = beamDetailingViewModel_0.DiagonalBarBottomMultiplier,
			["diagonal_bar_top_multiplier"] = beamDetailingViewModel_0.DiagonalBarTopMultiplier,
			["side_bar_min_height_mm"] = beamDetailingViewModel_0.SideBarMinHeight,
			["side_bar_diameter_mm"] = beamDetailingViewModel_0.SideBarDiameter,
			["side_bar_layers"] = beamDetailingViewModel_0.SideBarLayers,
			["side_bar_anchor_mm"] = beamDetailingViewModel_0.SideBarAnchor,
			["side_bar_continuous"] = beamDetailingViewModel_0.SideBarContinuous,
			["side_bar_tie_diameter"] = beamDetailingViewModel_0.SideBarTieDiameter ?? "",
			["side_bar_tie_spacing_mm"] = beamDetailingViewModel_0.SideBarTieSpacing,
			["create_structural_stirrup"] = beamDetailingViewModel_0.CreateStructuralStirrup,
			["config_folder_path"] = beamDetailingViewModel_0.ConfigFolderPath ?? ""
		};
	}

	private static JObject SiOC9JwNwaX(object object_1)
	{
		return new JObject
		{
			["top_col"] = PXHCMYx29bc(object_1, "TopCol"),
			["bot_col"] = PXHCMYx29bc(object_1, "BotCol"),
			["add_col"] = PXHCMYx29bc(object_1, "AddCol"),
			["top_wall"] = PXHCMYx29bc(object_1, "TopWall"),
			["bot_wall"] = PXHCMYx29bc(object_1, "BotWall"),
			["add_wall"] = PXHCMYx29bc(object_1, "AddWall"),
			["top_beam"] = PXHCMYx29bc(object_1, "TopBeam"),
			["bot_beam"] = PXHCMYx29bc(object_1, "BotBeam"),
			["add_beam"] = PXHCMYx29bc(object_1, "AddBeam"),
			["top_found"] = PXHCMYx29bc(object_1, "TopFound"),
			["bot_found"] = PXHCMYx29bc(object_1, "BotFound"),
			["add_found"] = PXHCMYx29bc(object_1, "AddFound")
		};
	}

	private static JObject MAXC9D256ak(BeamDetailingViewModel beamDetailingViewModel_0)
	{
		object obj = McpUiAutomationHelper.kGCClfegoaH<object>(beamDetailingViewModel_0, "SelectedRevitTitleBlock");
		JObject jObject = new JObject
		{
			["selected_cad_sheet_scale"] = beamDetailingViewModel_0.SelectedCadSheetScale ?? "",
			["allowed_mcd_scales_text"] = beamDetailingViewModel_0.AllowedMcdScalesText ?? "",
			["allowed_mcn_scales_text"] = beamDetailingViewModel_0.AllowedMcnScalesText ?? "",
			["is_use_revit_title_block"] = beamDetailingViewModel_0.IsUseRevitTitleBlock,
			["is_include_mid_span_cut"] = beamDetailingViewModel_0.IsIncludeMidSpanCut,
			["is_auto_create_rebar_before_revit_drawing"] = beamDetailingViewModel_0.IsAutoCreateRebarBeforeRevitDrawing,
			["cad_template_path"] = beamDetailingViewModel_0.CadTemplatePath ?? ""
		};
		MongBangViewTemplateOption selectedDraftingViewTemplate = beamDetailingViewModel_0.SelectedDraftingViewTemplate;
		object obj2;
		if (selectedDraftingViewTemplate == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedDraftingViewTemplate.DisplayName;
			if (obj2 != null)
			{
				goto IL_00ea;
			}
		}
		obj2 = "";
		goto IL_00ea;
		IL_00ea:
		jObject["selected_drafting_view_template"] = (string?)obj2;
		jObject["selected_title_block"] = ((obj == null) ? null : new JObject
		{
			["display_name"] = McpUiAutomationHelper.kGCClfegoaH(obj, "DisplayName", ""),
			["outer_width_mm"] = McpUiAutomationHelper.kGCClfegoaH(obj, "OuterWidthMm", 0.0),
			["outer_height_mm"] = McpUiAutomationHelper.kGCClfegoaH(obj, "OuterHeightMm", 0.0),
			["pad_left_mm"] = McpUiAutomationHelper.kGCClfegoaH(obj, "PadLeftMm", 0.0),
			["pad_bottom_mm"] = McpUiAutomationHelper.kGCClfegoaH(obj, "PadBottomMm", 0.0),
			["pad_right_mm"] = McpUiAutomationHelper.kGCClfegoaH(obj, "PadRightMm", 0.0),
			["pad_top_mm"] = McpUiAutomationHelper.kGCClfegoaH(obj, "PadTopMm", 0.0)
		});
		return jObject;
	}

	private static JArray R3kC9bR9FZw(BeamDetailingViewModel beamDetailingViewModel_0)
	{
		JArray jArray = new JArray();
		RebarScheduleViewModel rebarScheduleViewModel = beamDetailingViewModel_0?.BeamScheduleManagerVM;
		if (rebarScheduleViewModel == null)
		{
			return jArray;
		}
		IEnumerable enumerable = McpUiAutomationHelper.kGCClfegoaH<IEnumerable>(rebarScheduleViewModel, "ScheduleRows") ?? McpUiAutomationHelper.kGCClfegoaH<IEnumerable>(rebarScheduleViewModel, "AllRows") ?? McpUiAutomationHelper.kGCClfegoaH<IEnumerable>(rebarScheduleViewModel, "Items");
		if (enumerable == null)
		{
			PropertyInfo[] properties = rebarScheduleViewModel.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.PropertyType != typeof(string) && typeof(IEnumerable).IsAssignableFrom(propertyInfo.PropertyType) && propertyInfo.PropertyType.IsGenericType && propertyInfo.PropertyType.GetGenericArguments()[0] == typeof(RebarScheduleRowItem))
				{
					enumerable = propertyInfo.GetValue(rebarScheduleViewModel, null) as IEnumerable;
					if (enumerable != null)
					{
						break;
					}
				}
			}
		}
		if (enumerable != null)
		{
			{
				foreach (object item in enumerable)
				{
					if (item != null)
					{
						jArray.Add(new JObject
						{
							["comp_name"] = McpUiAutomationHelper.kGCClfegoaH(item, "CompName", ""),
							["story_name"] = McpUiAutomationHelper.kGCClfegoaH(item, "StoryName", ""),
							["bar_mark"] = McpUiAutomationHelper.kGCClfegoaH(item, "BarMark", ""),
							["shape_code"] = McpUiAutomationHelper.kGCClfegoaH(item, "ShapeCode", ""),
							["dia_mm"] = McpUiAutomationHelper.kGCClfegoaH(item, "DiaMm", 0),
							["length_mm"] = McpUiAutomationHelper.kGCClfegoaH(item, "LengthMm", 0.0),
							["num_comps"] = McpUiAutomationHelper.kGCClfegoaH(item, "NumComps", 0),
							["count_per_comp"] = McpUiAutomationHelper.kGCClfegoaH(item, "CountPerComp", 0),
							["total_weight_kg"] = McpUiAutomationHelper.kGCClfegoaH(item, "TotalWeightKg", 0.0)
						});
					}
				}
				return jArray;
			}
		}
		return jArray;
	}

	private static JObject LWSC9vmgyBw(Document document_0, BeamDetailingViewModel beamDetailingViewModel_0)
	{
		try
		{
			McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "LoadRevitTitleBlocks");
		}
		catch
		{
		}
		JArray jArray = new JArray();
		if (beamDetailingViewModel_0.AllRebarShapes != null)
		{
			foreach (RebarShape allRebarShape in beamDetailingViewModel_0.AllRebarShapes)
			{
				if (allRebarShape != null)
				{
					jArray.Add(new JObject
					{
						["id"] = allRebarShape.Id.bqynAg4Pog4(),
						["name"] = allRebarShape.Name ?? ""
					});
				}
			}
		}
		JArray jArray2 = new JArray();
		if (beamDetailingViewModel_0.AllHookTypes != null)
		{
			foreach (RebarHookType allHookType in beamDetailingViewModel_0.AllHookTypes)
			{
				if (allHookType != null)
				{
					jArray2.Add(new JObject
					{
						["id"] = allHookType.Id.bqynAg4Pog4(),
						["name"] = allHookType.Name ?? ""
					});
				}
			}
		}
		JArray jArray3 = new JArray();
		IEnumerable enumerable = McpUiAutomationHelper.kGCClfegoaH<IEnumerable>(beamDetailingViewModel_0, "AvailableRevitTitleBlocks");
		if (enumerable != null)
		{
			foreach (object item in enumerable)
			{
				if (item != null)
				{
					ElementId elementId = McpUiAutomationHelper.kGCClfegoaH(item, "TitleBlockSymbolId", ElementId.InvalidElementId);
					jArray3.Add(new JObject
					{
						["symbol_id"] = ((elementId != null) ? elementId.bqynAg4Pog4() : 0),
						["display_name"] = McpUiAutomationHelper.kGCClfegoaH(item, "DisplayName", ""),
						["outer_width_mm"] = McpUiAutomationHelper.kGCClfegoaH(item, "OuterWidthMm", 0.0),
						["outer_height_mm"] = McpUiAutomationHelper.kGCClfegoaH(item, "OuterHeightMm", 0.0),
						["pad_left_mm"] = McpUiAutomationHelper.kGCClfegoaH(item, "PadLeftMm", 0.0),
						["pad_bottom_mm"] = McpUiAutomationHelper.kGCClfegoaH(item, "PadBottomMm", 0.0),
						["pad_right_mm"] = McpUiAutomationHelper.kGCClfegoaH(item, "PadRightMm", 0.0),
						["pad_top_mm"] = McpUiAutomationHelper.kGCClfegoaH(item, "PadTopMm", 0.0)
					});
				}
			}
		}
		JArray jArray4 = new JArray();
		if (beamDetailingViewModel_0.AvailableDraftingViewTemplates != null)
		{
			foreach (MongBangViewTemplateOption availableDraftingViewTemplate in beamDetailingViewModel_0.AvailableDraftingViewTemplates)
			{
				if (availableDraftingViewTemplate != null)
				{
					jArray4.Add(new JObject
					{
						["id"] = ((availableDraftingViewTemplate.TemplateId != null) ? availableDraftingViewTemplate.TemplateId.bqynAg4Pog4() : 0),
						["name"] = availableDraftingViewTemplate.DisplayName ?? ""
					});
				}
			}
		}
		JArray jArray5 = new JArray();
		foreach (ViewSheet item2 in (from ViewSheet s in new FilteredElementCollector(document_0).OfClass(typeof(ViewSheet))
			orderby s.SheetNumber
			select s).ToList())
		{
			jArray5.Add(new JObject
			{
				["id"] = item2.Id.bqynAg4Pog4(),
				["sheet_number"] = item2.SheetNumber ?? "",
				["name"] = item2.Name ?? ""
			});
		}
		return new JObject
		{
			["bar_diameters"] = new JArray(beamDetailingViewModel_0.BarDiameters ?? new ObservableCollection<string>()),
			["rebar_shapes"] = jArray,
			["hook_types"] = jArray2,
			["title_blocks"] = jArray3,
			["drafting_view_templates"] = jArray4,
			["floor_plan_levels"] = new JArray(beamDetailingViewModel_0.FloorPlanLevels ?? new ObservableCollection<string>()),
			["view_sheets"] = jArray5
		};
	}

	private static JObject sR9C9BBt3vU(object object_1, BeamDetailingViewModel beamDetailingViewModel_0, object object_2, int int_0, int int_1)
	{
		object value;
		if (object_1 == null)
		{
			value = null;
		}
		else
		{
			JToken? jToken = ((JObject)object_1)["db_path"];
			value = ((jToken != null) ? jToken.Value<string>() : null);
		}
		string text = ((!string.IsNullOrWhiteSpace((string?)value)) ? ((JToken)object_1).Value<string>((object)"db_path") : BeamConfigRepository.qsFnzsnElEu(beamDetailingViewModel_0.ConfigFolderPath));
		JObject jObject = new JObject
		{
			["db_path"] = text ?? "",
			["db_exists"] = !string.IsNullOrEmpty(text) && File.Exists(text)
		};
		JArray jArray = new JArray();
		if (!string.IsNullOrEmpty(text) && File.Exists(text))
		{
			try
			{
				using IDbConnection dbConnection = SqliteConnectionHelper.Open(text);
				using IDbCommand dbCommand = SqliteConnectionHelper.CreateCommand(dbConnection, null, "SELECT group_guid, mark, level_name FROM beam_group ORDER BY mark;");
				using IDataReader dataReader = dbCommand.ExecuteReader();
				List<Tuple<string, string, string>> list = new List<Tuple<string, string, string>>();
				while (dataReader.Read())
				{
					list.Add(Tuple.Create(SqliteConnectionHelper.VJpsJx8iDEu(dataReader, 0), SqliteConnectionHelper.VJpsJx8iDEu(dataReader, 1), SqliteConnectionHelper.VJpsJx8iDEu(dataReader, 2)));
				}
				jObject["total_db_groups"] = list.Count;
				foreach (Tuple<string, string, string> item in list.Skip(int_0).Take(int_1))
				{
					BeamLayerState beamLayerState = BeamLayerDatabase.LB3sJolaQ7F(text, item.Item1);
					BeamConfigRepository.BeamConfigData beamConfigData = BeamConfigSqlMapper.jVxntYhukod(dbConnection, null, item.Item1, "DESIGN");
					BeamConfigRepository.BeamConfigData beamConfigData2 = BeamConfigSqlMapper.jVxntYhukod(dbConnection, null, item.Item1, "DETAILING");
					jArray.Add(new JObject
					{
						["group_guid"] = item.Item1,
						["mark"] = item.Item2 ?? "",
						["level_name"] = item.Item3 ?? "",
						["has_design_layer"] = beamConfigData != null,
						["has_detailing_layer"] = beamConfigData2 != null,
						["is_design_stale"] = beamLayerState?.IsDesignStale ?? false,
						["design_rebar_count"] = (beamConfigData?.RebarSets?.Count).GetValueOrDefault(),
						["detailing_rebar_count"] = (beamConfigData2?.RebarSets?.Count).GetValueOrDefault()
					});
				}
			}
			catch (Exception ex)
			{
				jObject["db_read_warning"] = ex.Message;
			}
		}
		jObject["db_groups"] = jArray;
		BeamRebarSpreadsheetViewModel s3mxD9sSqxPawpg802a9 = new BeamRebarSpreadsheetViewModel(beamDetailingViewModel_0, text);
		object obj;
		if (object_1 == null)
		{
			obj = null;
		}
		else
		{
			JToken? jToken2 = ((JObject)object_1)["layer"];
			if (jToken2 == null)
			{
				obj = null;
			}
			else
			{
				obj = jToken2.Value<string>();
				if (obj != null)
				{
					goto IL_00a6;
				}
			}
		}
		obj = "detailing";
		goto IL_00a6;
		IL_00a6:
		string text2 = ((string)obj).Trim().ToLowerInvariant();
		if (text2 == "design")
		{
			McpUiAutomationHelper.eZpClSf3RCv(s3mxD9sSqxPawpg802a9, "IsDesignLayer", true);
		}
		s3mxD9sSqxPawpg802a9.mBFsS4SkXS1();
		JArray jArray2 = new JArray();
		foreach (BeamRebarSpreadsheetRow item2 in s3mxD9sSqxPawpg802a9.AllRows.Skip(int_0).Take(int_1))
		{
			jArray2.Add(O50C9SFF94m(item2));
		}
		jObject["spreadsheet_layer"] = text2;
		jObject["total_spreadsheet_rows"] = s3mxD9sSqxPawpg802a9.AllRows.Count;
		jObject["spreadsheet_rows"] = jArray2;
		return jObject;
	}

	private static JObject dSlC9GhLHZd(object object_1)
	{
		Type[] array = new Type[11]
		{
			typeof(BeamDetailingViewModel),
			typeof(BeamGroupModel),
			typeof(BeamSpanModel),
			typeof(BeamSectionChangePoint),
			typeof(BeamDropInfo),
			typeof(SecondaryBeamInfo),
			typeof(RebarSetModel),
			typeof(BeamStructuralStirrupModel),
			typeof(BeamQuickLayoutViewModel),
			typeof(BeamRebarSpreadsheetRow),
			typeof(RebarScheduleRowItem)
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
					["type"] = IiRC9KUsc9W(item.PropertyType),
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
			["mutation_path_syntax"] = new JArray { "VM.<PropertyName> (vd: VM.ConcreteCover, VM.TopColHook, VM.LayerSpacing, VM.EnableHangerStirrups)", "Cover, ShopDetailMode, BeamWidth, BeamHeight (truc tiep tren nhom dam muc tieu)", "Spans[0].Width / Spans[SpanNumber==1].LeftSupportType / Spans[0].VirtualSupports / Spans[0].DropInfos", "SecondaryBeams[0].Width / SecondaryBeams[DpNumber==1]", "RebarSets[0] / RebarSets[Type=='TopAdd' && StartSupportIndex==1] / RebarSets[Type=='BottomMain' && LayerIndex==2]", "StructuralStirrupList[SpanIndex==0].DefinedPairs (vd: '2-6,3-7') / VerticalIndicesString / UseClosedStirrup", "TitleBlock.PadLeftMm / Schedule.Rows[0].BarMark" },
			["classes"] = jObject
		};
	}

	private static JObject yceC9hQp92L(object object_1)
	{
		JObject jObject = ((object_1 != null) ? ((JObject)((JToken)object_1).DeepClone()) : new JObject());
		if (((JObject)object_1)?["group_selector"] is JObject jObject2)
		{
			foreach (JProperty item in jObject2.Properties())
			{
				if (jObject[item.Name] == null)
				{
					jObject[item.Name] = item.Value;
				}
			}
		}
		if (jObject["group_names"] != null && jObject["beam_marks"] == null)
		{
			jObject["beam_marks"] = jObject["group_names"];
		}
		if (jObject["beam_mark"] != null && jObject["beam_marks"] == null)
		{
			jObject["beam_marks"] = new JArray(jObject.Value<string>("beam_mark"));
		}
		if (jObject["beam_id"] != null && jObject["beam_ids"] == null)
		{
			jObject["beam_ids"] = new JArray(jObject.Value<long>("beam_id"));
		}
		return jObject;
	}

	private static List<BeamGroupModel> SyuC9wXShEm(JObject jobject_0, BeamDetailingViewModel beamDetailingViewModel_0, BeamDetailingModel beamDetailingModel_0, List<BeamGroupModel> list_0)
	{
		if (beamDetailingModel_0?.BeamGroups == null || beamDetailingModel_0.BeamGroups.Count == 0)
		{
			return new List<BeamGroupModel>();
		}
		object obj;
		if (jobject_0 != null)
		{
			JToken? jToken = jobject_0["apply_scope"];
			if (jToken != null)
			{
				obj = jToken.Value<string>();
				if (obj != null)
				{
					goto IL_004a;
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
		goto IL_004a;
		IL_0091:
		object obj2;
		string text = ((string)obj2).Trim().ToLowerInvariant();
		object obj3;
		if (jobject_0 != null)
		{
			JToken? jToken2 = jobject_0["detail_mode"];
			if (jToken2 != null)
			{
				obj3 = jToken2.Value<string>();
				if (obj3 != null)
				{
					goto IL_00bf;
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
		goto IL_00bf;
		IL_004a:
		string text2 = ((string)obj).Trim();
		object obj4;
		if (jobject_0 != null)
		{
			JToken? jToken3 = jobject_0["mark_regex"];
			obj4 = ((jToken3 == null) ? null : jToken3.Value<string>());
		}
		else
		{
			obj4 = null;
		}
		string text3 = (string)obj4;
		if (jobject_0 != null)
		{
			JToken? jToken4 = jobject_0["structural_role"];
			if (jToken4 != null)
			{
				obj2 = jToken4.Value<string>();
				if (obj2 != null)
				{
					goto IL_0091;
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
		goto IL_0091;
		IL_00bf:
		string value = ((string)obj3).Trim();
		object obj5;
		if (jobject_0 != null)
		{
			JToken? jToken5 = jobject_0["level_name"];
			obj5 = ((jToken5 == null) ? null : jToken5.Value<string>());
		}
		else
		{
			obj5 = null;
		}
		string value2 = (string)obj5;
		bool flag = jobject_0?["beam_marks"] is JArray { Count: >0 } || (jobject_0?["beam_ids"] is JArray jArray2 && jArray2.Count > 0);
		List<BeamGroupModel> source;
		if (string.IsNullOrEmpty(text2))
		{
			if (flag || !string.IsNullOrWhiteSpace(value2))
			{
				object string_;
				if (jobject_0 != null)
				{
					JToken? jToken6 = jobject_0["scope"];
					string_ = ((jToken6 == null) ? null : jToken6.Value<string>());
				}
				else
				{
					string_ = null;
				}
				source = BeamMcpTools.CsxCMTTZhkc(jobject_0, beamDetailingViewModel_0, beamDetailingModel_0, (string)string_);
			}
			else if (string.IsNullOrWhiteSpace(text3) && string.IsNullOrWhiteSpace(text) && string.IsNullOrWhiteSpace(value))
			{
				if (list_0 != null && list_0.Count > 0)
				{
					source = list_0.ToList();
				}
				else
				{
					source = ((beamDetailingViewModel_0.SelectedGroup == null) ? beamDetailingModel_0.BeamGroups.ToList() : new List<BeamGroupModel> { beamDetailingViewModel_0.SelectedGroup });
				}
			}
			else
			{
				source = beamDetailingModel_0.BeamGroups.ToList();
			}
		}
		else
		{
			source = BeamMcpTools.AqfCM3AdBMU(jobject_0, beamDetailingViewModel_0, beamDetailingModel_0, list_0 ?? new List<BeamGroupModel>(), text2);
		}
		if (!string.IsNullOrWhiteSpace(text3))
		{
			try
			{
				Regex JvTPF0NeiDv = new Regex(text3, RegexOptions.IgnoreCase);
				source = source.Where((BeamGroupModel g) => g != null && JvTPF0NeiDv.IsMatch(g.Name ?? "")).ToList();
			}
			catch
			{
			}
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			switch (text)
			{
			case "primary":
			case "dam_chinh":
				source = source.Where(BeamMcpTools.GEMCMQSOk7n).ToList();
				break;
			case "secondary":
			case "dam_phu":
				source = source.Where((BeamGroupModel g) => g != null && !BeamMcpTools.GEMCMQSOk7n(g)).ToList();
				break;
			}
		}
		if (!string.IsNullOrWhiteSpace(value) && Enum.TryParse<BeamShopDetailMode>(value, ignoreCase: true, out var HAiPFrEQRHp))
		{
			source = source.Where((BeamGroupModel g) => g != null && g.ShopDetailMode == HAiPFrEQRHp).ToList();
		}
		return source.Where((BeamGroupModel g) => g != null).Distinct().ToList();
	}

	private static void mjmC9QGjKwT(BeamDetailingViewModel beamDetailingViewModel_0, List<BeamGroupModel> list_0, JContainer jcontainer_0, bool? nullable_0)
	{
		if (beamDetailingViewModel_0 == null || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		List<Tuple<object, bool>> list = new List<Tuple<object, bool>>();
		bool createStructuralStirrup = beamDetailingViewModel_0.CreateStructuralStirrup;
		bool flag = jcontainer_0 != null && jcontainer_0.Count > 0;
		try
		{
			if (flag && beamDetailingViewModel_0.RebarTypeCheckList != null)
			{
				HashSet<string> hashSet = new HashSet<string>(jcontainer_0.Select((JToken t) => PCHC9qB5C1R(t.ToString())), StringComparer.OrdinalIgnoreCase);
				foreach (BeamDetailingViewModel.L5oKPi3SNEdEqOu53wY0 rebarTypeCheck in beamDetailingViewModel_0.RebarTypeCheckList)
				{
					if (rebarTypeCheck != null)
					{
						list.Add(Tuple.Create((object)rebarTypeCheck, rebarTypeCheck.IsChecked));
						string item = PCHC9qB5C1R(rebarTypeCheck.Type.ToString());
						rebarTypeCheck.IsChecked = hashSet.Contains(item);
					}
				}
			}
			if (nullable_0.HasValue)
			{
				beamDetailingViewModel_0.CreateStructuralStirrup = nullable_0.Value;
			}
			beamDetailingViewModel_0.CreateReinforcement(list_0, silent: true);
		}
		finally
		{
			foreach (Tuple<object, bool> item2 in list)
			{
				McpUiAutomationHelper.eZpClSf3RCv(item2.Item1, "IsChecked", item2.Item2);
			}
			beamDetailingViewModel_0.CreateStructuralStirrup = createStructuralStirrup;
		}
	}

	private static List<int> fkdC96L7EF4(BeamGroupModel beamGroupModel_0, object object_1, int int_0, int int_1, double double_0, double double_1, double double_2, double double_3)
	{
		List<int> list = new List<int>();
		int num = int_0;
		while (num < int_1)
		{
			double num2 = ((num != int_0) ? (0.5 * XcyC9XwfVLb(beamGroupModel_0, num) + 0.5 * double_2) : double_0);
			if (((double[])object_1)[int_1] - ((double[])object_1)[num] + num2 + double_1 <= double_3)
			{
				break;
			}
			int num3 = -1;
			int num4 = int_1 - 1;
			while (num4 > num)
			{
				double num5 = 0.5 * XcyC9XwfVLb(beamGroupModel_0, num4) + 0.5 * double_2;
				if (((double[])object_1)[num4] - ((double[])object_1)[num] + num2 + num5 > double_3)
				{
					num4--;
					continue;
				}
				num3 = num4;
				break;
			}
			if (num3 <= num)
			{
				num3 = num + 1;
			}
			if (num3 >= int_1)
			{
				break;
			}
			list.Add(num3);
			num = num3;
		}
		return list;
	}

	private static int ycZC9rVcxfE(BeamGroupModel beamGroupModel_0, int int_0, int int_1, bool bool_0, double double_0)
	{
		if (beamGroupModel_0?.Spans == null || int_1 - int_0 != 1 || int_0 < 0 || int_0 >= beamGroupModel_0.Spans.Count)
		{
			return -1;
		}
		BeamSpanModel beamSpanModel = beamGroupModel_0.Spans[int_0];
		if (beamSpanModel != null && beamSpanModel.Length > 2000.0)
		{
			double num = ((!bool_0) ? 0.25 : 0.5);
			double num2 = Math.Round(beamSpanModel.Length * num / 50.0) * 50.0;
			if (num2 < 1000.0 || beamSpanModel.Length - num2 < 1000.0)
			{
				num2 = Math.Round(beamSpanModel.Length * 0.5 / 50.0) * 50.0;
			}
			XYZ xYZ = beamSpanModel.EndPoint - beamSpanModel.StartPoint;
			XYZ xYZ2 = ((xYZ.GetLength() <= 1E-06) ? new XYZ(1.0, 0.0, 0.0) : xYZ.Normalize());
			XYZ xYZ3 = beamSpanModel.StartPoint + xYZ2 * (num2 / 304.8);
			BeamSpanModel item = new BeamSpanModel
			{
				Index = int_0 + 1,
				BeamElement = beamSpanModel.BeamElement,
				Mark = beamSpanModel.Mark,
				Width = beamSpanModel.Width,
				Height = beamSpanModel.Height,
				Length = beamSpanModel.Length - num2,
				StartPoint = xYZ3,
				EndPoint = beamSpanModel.EndPoint,
				LeftSupportType = BeamDetailSupportType.Beam,
				LeftSupportWidth = 0.0,
				LeftSupportHeight = 0.0,
				RightSupportType = beamSpanModel.RightSupportType,
				RightSupportWidth = beamSpanModel.RightSupportWidth,
				RightSupportHeight = beamSpanModel.RightSupportHeight
			};
			beamSpanModel.Length = num2;
			beamSpanModel.EndPoint = xYZ3;
			beamSpanModel.RightSupportType = BeamDetailSupportType.Beam;
			beamSpanModel.RightSupportWidth = 0.0;
			beamSpanModel.RightSupportHeight = 0.0;
			beamGroupModel_0.Spans.Insert(int_0 + 1, item);
			for (int i = 0; i < beamGroupModel_0.Spans.Count; i++)
			{
				beamGroupModel_0.Spans[i].Index = i;
			}
			beamGroupModel_0.SupportLabels.Clear();
			for (int j = 0; j <= beamGroupModel_0.Spans.Count; j++)
			{
				beamGroupModel_0.SupportLabels.Add((j + 1).ToString(CultureInfo.InvariantCulture));
			}
			foreach (RebarSetModel rebarSet in beamGroupModel_0.RebarSets)
			{
				if (rebarSet != null)
				{
					if (rebarSet.StartSupportIndex > int_0)
					{
						rebarSet.StartSupportIndex++;
					}
					if (rebarSet.EndSupportIndex > int_0)
					{
						rebarSet.EndSupportIndex++;
					}
				}
			}
			return int_0 + 1;
		}
		return -1;
	}

	private static double XcyC9XwfVLb(BeamGroupModel beamGroupModel_0, int int_0)
	{
		if (beamGroupModel_0?.Spans == null || beamGroupModel_0.Spans.Count == 0)
		{
			return 0.0;
		}
		if (int_0 > 0)
		{
			if (int_0 < beamGroupModel_0.Spans.Count)
			{
				return Math.Max(beamGroupModel_0.Spans[int_0 - 1].RightSupportWidth, beamGroupModel_0.Spans[int_0].LeftSupportWidth);
			}
			return beamGroupModel_0.Spans[beamGroupModel_0.Spans.Count - 1].RightSupportWidth;
		}
		return beamGroupModel_0.Spans[0].LeftSupportWidth;
	}

	private static RebarSetModel LWqC90gKF3M(RebarSetModel rebarSetModel_0)
	{
		RebarSetModel? obj = JsonConvert.DeserializeObject<RebarSetModel>(JsonConvert.SerializeObject(rebarSetModel_0)) ?? new RebarSetModel();
		obj.SelectedShape = rebarSetModel_0.SelectedShape;
		obj.SelectedHook = rebarSetModel_0.SelectedHook;
		obj.SelectedHookStart = rebarSetModel_0.SelectedHookStart;
		obj.SelectedHookEnd = rebarSetModel_0.SelectedHookEnd;
		return obj;
	}

	private static int GnfC92kIs1o(Document document_0, IEnumerable<BeamGroupModel> ienumerable_0)
	{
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
		if (hashSet.Count != 0)
		{
			List<ElementId> list = hashSet.Select(ElementIdCompat.pgWnAK5KghJ).ToList();
			using (Transaction transaction = new Transaction(document_0, "HT AI: Xoa cot thep 3D Dam"))
			{
				transaction.Start();
				document_0.Delete(list);
				transaction.Commit();
			}
			return list.Count;
		}
		return 0;
	}

	private static void cCoC9fGNnxU(string string_0, BeamGroupModel beamGroupModel_0)
	{
		try
		{
			using IDbConnection conn = SqliteConnectionHelper.Open(string_0);
			using IDbCommand dbCommand = SqliteConnectionHelper.CreateCommand(conn, null, "DELETE FROM rebar_set WHERE group_guid IN (SELECT group_guid FROM beam_group WHERE mark = @m AND level_name = @lv);");
			SqliteConnectionHelper.huHsJemLhVN(dbCommand, "@m", beamGroupModel_0.Name ?? "");
			SqliteConnectionHelper.huHsJemLhVN(dbCommand, "@lv", beamGroupModel_0.LevelName ?? "");
			dbCommand.ExecuteNonQuery();
		}
		catch
		{
		}
	}

	private static void CpLC9IBolqZ(string string_0, BeamGroupModel beamGroupModel_0)
	{
		try
		{
			string[] files = Directory.GetFiles(string_0, "*.beamcfg");
			foreach (string path in files)
			{
				if (string.Equals(Path.GetFileNameWithoutExtension(path), beamGroupModel_0.Name, StringComparison.OrdinalIgnoreCase))
				{
					File.Delete(path);
				}
			}
		}
		catch
		{
		}
	}

	private static int NeXC9yWOWDr(BeamDetailingViewModel beamDetailingViewModel_0, BeamDetailingModel beamDetailingModel_0, string string_0)
	{
		int num = 0;
		try
		{
			using IDbConnection dbConnection = SqliteConnectionHelper.Open(string_0);
			foreach (BeamGroupModel beamGroup in beamDetailingModel_0.BeamGroups)
			{
				if (beamGroup == null || string.IsNullOrEmpty(beamGroup.Name))
				{
					continue;
				}
				string text = null;
				using (IDbCommand dbCommand = SqliteConnectionHelper.CreateCommand(dbConnection, null, "SELECT group_guid FROM beam_group WHERE mark = @m LIMIT 1;"))
				{
					SqliteConnectionHelper.huHsJemLhVN(dbCommand, "@m", beamGroup.Name);
					using IDataReader dataReader = dbCommand.ExecuteReader();
					if (dataReader.Read())
					{
						text = SqliteConnectionHelper.VJpsJx8iDEu(dataReader, 0);
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				BeamConfigRepository.BeamConfigData beamConfigData = BeamConfigSqlMapper.jVxntYhukod(dbConnection, null, text, "DESIGN");
				BeamConfigRepository.BeamConfigData beamConfigData_ = BeamConfigSqlMapper.jVxntYhukod(dbConnection, null, text, "DETAILING");
				if (beamConfigData != null)
				{
					BeamConfigRepository.BeamConfigData beamConfigData2 = BeamConfigRepository.yvynzxDnGMg(beamConfigData_, beamConfigData);
					if (beamConfigData2?.RebarSets != null && beamConfigData2.RebarSets.Count > 0)
					{
						beamGroup.RebarSets = new ObservableCollection<RebarSetModel>(beamConfigData2.RebarSets);
						OvuC93cVd0B(beamDetailingViewModel_0, beamGroup, bool_0: true, bool_1: true);
						num++;
					}
				}
			}
		}
		catch
		{
		}
		return num;
	}

	private static JObject O50C9SFF94m(BeamRebarSpreadsheetRow beamRebarSpreadsheetRow_0)
	{
		return new JObject
		{
			["level_name"] = beamRebarSpreadsheetRow_0.LevelName ?? "",
			["beam_mark"] = beamRebarSpreadsheetRow_0.BeamMark ?? "",
			["span_index"] = beamRebarSpreadsheetRow_0.SpanIndex,
			["span_name"] = beamRebarSpreadsheetRow_0.SpanName ?? "",
			["dimension"] = beamRebarSpreadsheetRow_0.Dimension ?? "",
			["span_length"] = beamRebarSpreadsheetRow_0.SpanLengthDisplay ?? "",
			["supports"] = beamRebarSpreadsheetRow_0.SupportLeftRightDisplay ?? "",
			["cover"] = beamRebarSpreadsheetRow_0.Cover ?? "",
			["secondary_beams"] = beamRebarSpreadsheetRow_0.SecondaryBeamDisplay ?? "",
			["main1_top"] = beamRebarSpreadsheetRow_0.Main1Top ?? "",
			["main1_bot"] = beamRebarSpreadsheetRow_0.Main1Bot ?? "",
			["main2_top"] = beamRebarSpreadsheetRow_0.Main2Top ?? "",
			["main2_bot"] = beamRebarSpreadsheetRow_0.Main2Bot ?? "",
			["main3_top"] = beamRebarSpreadsheetRow_0.Main3Top ?? "",
			["main3_bot"] = beamRebarSpreadsheetRow_0.Main3Bot ?? "",
			["anchor_left_right"] = beamRebarSpreadsheetRow_0.AnchorLeftRight ?? "",
			["add_l1_left_top"] = beamRebarSpreadsheetRow_0.AddL1LeftTop ?? "",
			["add_l1_mid_bot"] = beamRebarSpreadsheetRow_0.AddL1MidBot ?? "",
			["add_l1_right_top"] = beamRebarSpreadsheetRow_0.AddL1RightTop ?? "",
			["add_l2_left_top"] = beamRebarSpreadsheetRow_0.AddL2LeftTop ?? "",
			["add_l2_mid_bot"] = beamRebarSpreadsheetRow_0.AddL2MidBot ?? "",
			["add_l2_right_top"] = beamRebarSpreadsheetRow_0.AddL2RightTop ?? "",
			["add_l3_left_top"] = beamRebarSpreadsheetRow_0.AddL3LeftTop ?? "",
			["add_l3_mid_bot"] = beamRebarSpreadsheetRow_0.AddL3MidBot ?? "",
			["add_l3_right_top"] = beamRebarSpreadsheetRow_0.AddL3RightTop ?? "",
			["stirrup_left"] = McpUiAutomationHelper.kGCClfegoaH(beamRebarSpreadsheetRow_0, "StirrupLeft", ""),
			["stirrup_middle"] = McpUiAutomationHelper.kGCClfegoaH(beamRebarSpreadsheetRow_0, "StirrupMiddle", ""),
			["stirrup_right"] = McpUiAutomationHelper.kGCClfegoaH(beamRebarSpreadsheetRow_0, "StirrupRight", ""),
			["side_bar"] = McpUiAutomationHelper.kGCClfegoaH(beamRebarSpreadsheetRow_0, "SideBarDisplay", ""),
			["structural_stirrup"] = McpUiAutomationHelper.kGCClfegoaH(beamRebarSpreadsheetRow_0, "StructuralStirrupDisplay", "")
		};
	}

	private static void mhaC9W0mGxI(IEnumerable<BeamRebarSpreadsheetRow> ienumerable_0, string string_0)
	{
		SimpleXlsxWriter.Sheet sheet = new SimpleXlsxWriter.Sheet
		{
			Name = "BangThepDam29Cot"
		};
		sheet.Headers.AddRange(new string[29]
		{
			"Tầng", "Tên Dầm", "Nhịp", "Tiết diện", "Chiều dài", "Gối Trái/Phải", "Cover", "Dầm phụ", "Chủ Trên L1", "Chủ Dưới L1",
			"Chủ Trên L2", "Chủ Dưới L2", "Chủ Trên L3", "Chủ Dưới L3", "Neo Trái/Phải", "GC Trái L1", "GC Nhịp L1", "GC Phải L1", "GC Trái L2", "GC Nhịp L2",
			"GC Phải L2", "GC Trái L3", "GC Nhịp L3", "GC Phải L3", "Đai Gối Trái", "Đai Giữa Nhịp", "Đai Gối Phải", "Thép Giá", "Đai Cấu Tạo"
		});
		foreach (BeamRebarSpreadsheetRow item in ienumerable_0)
		{
			sheet.Rows.Add(new object[29]
			{
				item.LevelName,
				item.BeamMark,
				item.SpanName,
				item.Dimension,
				item.SpanLengthDisplay,
				item.SupportLeftRightDisplay,
				item.Cover,
				item.SecondaryBeamDisplay,
				item.Main1Top,
				item.Main1Bot,
				item.Main2Top,
				item.Main2Bot,
				item.Main3Top,
				item.Main3Bot,
				item.AnchorLeftRight,
				item.AddL1LeftTop,
				item.AddL1MidBot,
				item.AddL1RightTop,
				item.AddL2LeftTop,
				item.AddL2MidBot,
				item.AddL2RightTop,
				item.AddL3LeftTop,
				item.AddL3MidBot,
				item.AddL3RightTop,
				McpUiAutomationHelper.kGCClfegoaH(item, "StirrupLeft", ""),
				McpUiAutomationHelper.kGCClfegoaH(item, "StirrupMiddle", ""),
				McpUiAutomationHelper.kGCClfegoaH(item, "StirrupRight", ""),
				McpUiAutomationHelper.kGCClfegoaH(item, "SideBarDisplay", ""),
				McpUiAutomationHelper.kGCClfegoaH(item, "StructuralStirrupDisplay", "")
			});
		}
		SimpleXlsxWriter.Jg6N7YCPCjG(string_0, new SimpleXlsxWriter.Sheet[1] { sheet });
	}

	private static void DY8C98CEpHc(Element element_0)
	{
		if (element_0 == null || !element_0.IsValidObject)
		{
			return;
		}
		try
		{
			McpUiAutomationHelper.P3SCl2S5AqM(null, typeof(BeamConfigRepository), "DeleteBeamConfig", element_0);
		}
		catch
		{
		}
	}

	private static void arGC95xjXxk(object object_1, BeamDetailingViewModel beamDetailingViewModel_0, object object_2)
	{
		if (object_2 == null)
		{
			return;
		}
		string text = ((JToken)object_2).Value<string>((object)"cad_sheet_scale") ?? ((JToken)object_2).Value<string>((object)"shop_scale") ?? ((JToken)object_2).Value<string>((object)"paper_size");
		if (!string.IsNullOrWhiteSpace(text))
		{
			beamDetailingViewModel_0.SelectedCadSheetScale = text;
		}
		if (!string.IsNullOrWhiteSpace(((JToken)object_2).Value<string>((object)"allowed_mcd_scales")))
		{
			beamDetailingViewModel_0.AllowedMcdScalesText = ((JToken)object_2).Value<string>((object)"allowed_mcd_scales");
		}
		if (!string.IsNullOrWhiteSpace(((JToken)object_2).Value<string>((object)"allowed_mcn_scales")))
		{
			beamDetailingViewModel_0.AllowedMcnScalesText = ((JToken)object_2).Value<string>((object)"allowed_mcn_scales");
		}
		if (((JObject)object_2)["use_revit_title_block"] != null)
		{
			beamDetailingViewModel_0.IsUseRevitTitleBlock = ((JToken)object_2).Value<bool>((object)"use_revit_title_block");
		}
		if (((JObject)object_2)["include_mid_span_cut"] != null)
		{
			beamDetailingViewModel_0.IsIncludeMidSpanCut = ((JToken)object_2).Value<bool>((object)"include_mid_span_cut");
		}
		if (((JObject)object_2)["auto_create_rebar_before_revit_drawing"] != null)
		{
			beamDetailingViewModel_0.IsAutoCreateRebarBeforeRevitDrawing = ((JToken)object_2).Value<bool>((object)"auto_create_rebar_before_revit_drawing");
		}
		string string_;
		if (!string.IsNullOrWhiteSpace(((JToken)object_2).Value<string>((object)"title_block_name")))
		{
			JvyC9moBBGE(beamDetailingViewModel_0, beamDetailingViewModel_0, "SelectedRevitTitleBlock", ((JObject)object_2)["title_block_name"], out string_);
		}
		if (!string.IsNullOrWhiteSpace(((JToken)object_2).Value<string>((object)"drafting_view_template")))
		{
			JvyC9moBBGE(beamDetailingViewModel_0, beamDetailingViewModel_0, "SelectedDraftingViewTemplate", ((JObject)object_2)["drafting_view_template"], out string_);
		}
		if (((JObject)object_2)["title_block_padding"] is JObject jobject_)
		{
			object obj = McpUiAutomationHelper.kGCClfegoaH<object>(beamDetailingViewModel_0, "SelectedRevitTitleBlock");
			if (obj != null)
			{
				t1VC99wMqIY(beamDetailingViewModel_0, obj, jobject_);
			}
		}
	}

	private static int cHMC9uivhox(Document document_0, BeamDetailingViewModel beamDetailingViewModel_0, List<BeamGroupModel> list_0, object object_1, out string string_0)
	{
		if (object_1 != null)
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
					BeamShopViewOptions beamShopViewOptions = new BeamShopViewOptions();
					JToken? jToken = ((JObject)object_1)["ScaleMCD"];
					int scaleMCD;
					if (jToken != null)
					{
						scaleMCD = jToken.Value<int>();
					}
					else
					{
						JToken? jToken2 = ((JObject)object_1)["scale_mcd"];
						scaleMCD = ((jToken2 == null) ? 50 : jToken2.Value<int>());
					}
					beamShopViewOptions.ScaleMCD = scaleMCD;
					JToken? jToken3 = ((JObject)object_1)["McdOffsetTop"];
					beamShopViewOptions.McdOffsetTop = ((jToken3 == null) ? 450.0 : jToken3.Value<double>());
					JToken? jToken4 = ((JObject)object_1)["McdOffsetBottom"];
					beamShopViewOptions.McdOffsetBottom = ((jToken4 == null) ? 450.0 : jToken4.Value<double>());
					JToken? jToken5 = ((JObject)object_1)["McdOffsetSide"];
					beamShopViewOptions.McdOffsetSide = ((jToken5 == null) ? 300.0 : jToken5.Value<double>());
					JToken? jToken6 = ((JObject)object_1)["McdFarClipOffset"];
					beamShopViewOptions.McdFarClipOffset = ((jToken6 == null) ? 300.0 : jToken6.Value<double>());
					beamShopViewOptions.NamingRule = ((JToken)object_1).Value<string>((object)"NamingRule") ?? "CHI TIẾT DẦM {Mark}";
					beamShopViewOptions.SelectedViewTypeX = list[0];
					beamShopViewOptions.SelectedViewTypeY = list[0];
					BeamShopViewOptions beamShopViewOptions2 = beamShopViewOptions;
					t1VC99wMqIY(beamDetailingViewModel_0, beamShopViewOptions2, (JObject)object_1);
					McpUiAutomationHelper.P3SCl2S5AqM(beamDetailingViewModel_0, typeof(BeamDetailingViewModel), "ExecuteCreateRevitBeamDrawingsCore", document_0, list_0, beamShopViewOptions2);
					return list_0.Count;
				}
				string_0 = "Khong tim thay ViewFamilyType Section trong du an Revit.";
				return 0;
			}
			catch (Exception ex)
			{
				string_0 = "Loi tao View MCD+MCN tuy chinh: " + ex.Message;
				return 0;
			}
		}
		return BeamMcpTools.BhRCMD4CBq9(document_0, beamDetailingViewModel_0, list_0, out string_0);
	}

	private static object LmUC91CQhg3(object object_1, string string_0)
	{
		if (object_1 != null && !string.IsNullOrWhiteSpace(string_0))
		{
			Type type = object_1.GetType();
			PropertyInfo propertyInfo = Uk7C97ObqdE(type, string_0);
			if (!(propertyInfo != null) || !propertyInfo.CanRead)
			{
				FieldInfo fieldInfo = WQ5C9Ot3hVD(type, string_0);
				if (!(fieldInfo != null))
				{
					return null;
				}
				return fieldInfo.GetValue(object_1);
			}
			return propertyInfo.GetValue(object_1, null);
		}
		return null;
	}

	private static PropertyInfo Uk7C97ObqdE(Type type_0, string string_0)
	{
		PropertyInfo property = type_0.GetProperty(string_0, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (!(property != null))
		{
			string b = PCHC9qB5C1R(string_0);
			PropertyInfo[] properties = type_0.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (string.Equals(PCHC9qB5C1R(propertyInfo.Name), b, StringComparison.OrdinalIgnoreCase))
				{
					return propertyInfo;
				}
			}
			return null;
		}
		return property;
	}

	private static FieldInfo WQ5C9Ot3hVD(Type type_0, string string_0)
	{
		FieldInfo field = type_0.GetField(string_0, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (field != null)
		{
			return field;
		}
		string b = PCHC9qB5C1R(string_0);
		FieldInfo[] fields = type_0.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		int num = 0;
		FieldInfo fieldInfo;
		while (true)
		{
			if (num < fields.Length)
			{
				fieldInfo = fields[num];
				if (string.Equals(PCHC9qB5C1R(fieldInfo.Name), b, StringComparison.OrdinalIgnoreCase))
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

	private static string PCHC9qB5C1R(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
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
		return string.Empty;
	}

	private static Type SU8C9gwWeF9(Type type_0)
	{
		if (!(type_0 == null))
		{
			if (!type_0.IsArray)
			{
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
			return type_0.GetElementType();
		}
		return typeof(object);
	}

	private static bool EeWC9aQJpCN(Type type_0)
	{
		Type type = Nullable.GetUnderlyingType(type_0) ?? type_0;
		if (type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal) || type == typeof(ElementId) || type == typeof(RebarShape) || type == typeof(RebarHookType))
		{
			return true;
		}
		return type == typeof(XYZ);
	}

	private static string IiRC9KUsc9W(Type type_0)
	{
		Type underlyingType = Nullable.GetUnderlyingType(type_0);
		if (!(underlyingType != null))
		{
			if (type_0.IsGenericType)
			{
				string obj = type_0.Name.Split('`')[0];
				string text = string.Join(", ", type_0.GetGenericArguments().Select(IiRC9KUsc9W));
				return obj + "<" + text + ">";
			}
			return type_0.Name;
		}
		return IiRC9KUsc9W(underlyingType) + "?";
	}

	private static bool YMmC9ET3RnB(HashSet<string> hashSet_0, object object_1)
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

	private static HashSet<string> pgNC94FIFQT(object object_1)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (object_1 is JArray jArray)
		{
			foreach (JToken item in jArray)
			{
				string text = item?.ToString()?.Trim();
				if (!string.IsNullOrEmpty(text))
				{
					hashSet.Add(text);
				}
			}
		}
		return hashSet;
	}

	private static List<int> zXtC9oFK6H5(object object_1)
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

	private static double KayC9ka9bJJ(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			Match match = Regex.Match(string_0, "(\\d+(?:\\.\\d+)?)");
			if (!match.Success || !double.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !(result > 0.0))
			{
				return 16.0;
			}
			return result;
		}
		return 16.0;
	}

	internal static bool jF95fQwKlLynDlyAdjsj()
	{
		return xh4COLwKe9WJPPhAmdRo == null;
	}
}
