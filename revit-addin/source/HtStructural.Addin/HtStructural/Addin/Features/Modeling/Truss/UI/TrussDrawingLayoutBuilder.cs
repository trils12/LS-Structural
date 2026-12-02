using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.Truss.Models;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public static class TrussDrawingLayoutBuilder
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public double VDyJBbXQRIO;

		public TrussShopDrawingData dLdJBvmRwiK;

		public double k;

		public double KgkJBBcy9Kv;

		internal static _003C_003Ec__DisplayClass13_0 fWZKctfnxf2Cqei2iJMa;

		internal Point OudJBJ2yIsQ(double xMm, double yMm)
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			return new Point(VDyJBbXQRIO + (xMm - dLdJBvmRwiK.MinX) * k, KgkJBBcy9Kv + (yMm - dLdJBvmRwiK.MinY) * k);
		}

		internal bool htFJBDS1qdk(GussetJointDetail j)
		{
			return Math.Abs(j.NodeGlobal.X - dLdJBvmRwiK.MinX) <= 50.0;
		}

		internal static bool tqQIdRfnmOVdmMbKAQF0()
		{
			return fWZKctfnxf2Cqei2iJMa == null;
		}
	}

	internal static object fwgDGqQB4eOPrr3XAqeK;

	public static void i81l3s1VpqQ(ConnectionModel connectionModel_0, int int_0, int int_1, bool bool_0, bool bool_1, bool bool_2, bool bool_3, bool bool_4, bool bool_5)
	{
		if (connectionModel_0 == null)
		{
			return;
		}
		int num = ((int_1 <= 0) ? 10 : int_1);
		connectionModel_0.Sheet.FrameScale = num;
		connectionModel_0.Sheet.ShowSectionCallouts = bool_0;
		connectionModel_0.Sheet.ShowAutoWeldTags = bool_4;
		connectionModel_0.Sheet.IncludePlateDetails = bool_2;
		connectionModel_0.Sheet.ShowBomTable = bool_3;
		string name = $"MẶT ĐỨNG NÚT J{int_0}";
		DrawingViewDef drawingViewDef = connectionModel_0.Views.FirstOrDefault((DrawingViewDef v) => v.Kind == DrawingViewKind.Front && !v.IsSection);
		if (drawingViewDef == null)
		{
			drawingViewDef = new DrawingViewDef
			{
				Name = name,
				Kind = DrawingViewKind.Front,
				Scale = num,
				ShowDims = true,
				ShowTags = true,
				ShowHidden = bool_5
			};
			connectionModel_0.Views.Insert(0, drawingViewDef);
		}
		else
		{
			drawingViewDef.Scale = num;
			drawingViewDef.ShowHidden = bool_5;
		}
		DrawingViewDef drawingViewDef2 = connectionModel_0.Views.FirstOrDefault((DrawingViewDef v) => v.Kind == DrawingViewKind.Right);
		if (bool_0)
		{
			if (drawingViewDef2 == null)
			{
				drawingViewDef2 = new DrawingViewDef
				{
					Name = $"MẶT CẠNH 1-1 (NÚT J{int_0})",
					Kind = DrawingViewKind.Right,
					Scale = num,
					IsSection = true,
					SectionPos = 0.0,
					SectionDepth = 260.0,
					ParentViewName = drawingViewDef.Name,
					ShowDims = true,
					ShowTags = true,
					ShowHidden = bool_5
				};
				connectionModel_0.Views.Add(drawingViewDef2);
			}
			else
			{
				drawingViewDef2.Scale = num;
				drawingViewDef2.ShowHidden = bool_5;
				drawingViewDef2.ParentViewName = drawingViewDef.Name;
			}
		}
		else if (drawingViewDef2 != null)
		{
			connectionModel_0.Views.Remove(drawingViewDef2);
		}
		DrawingViewDef drawingViewDef3 = connectionModel_0.Views.FirstOrDefault((DrawingViewDef v) => v.Kind == DrawingViewKind.Iso);
		if (!bool_1)
		{
			if (drawingViewDef3 != null)
			{
				connectionModel_0.Views.Remove(drawingViewDef3);
			}
			return;
		}
		if (drawingViewDef3 != null)
		{
			drawingViewDef3.Scale = num;
			return;
		}
		drawingViewDef3 = new DrawingViewDef
		{
			Name = $"PHỐI CẢNH 3D NÚT J{int_0}",
			Kind = DrawingViewKind.Iso,
			Scale = num,
			IsSection = false,
			ShowDims = false,
			ShowTags = false,
			ShowHidden = false
		};
		connectionModel_0.Views.Add(drawingViewDef3);
	}

	public static List<DrawingSheetPage> Gm6l3H41MwT(ConnectionModel connectionModel_0)
	{
		if (connectionModel_0 != null)
		{
			List<PartSolid> ilist_ = GussetConnectionModelBuilder.iIBlmOitrRg(connectionModel_0, out var list_);
			List<ProjectedDrawingView> list = new List<ProjectedDrawingView>();
			for (int i = 0; i < connectionModel_0.Views.Count; i++)
			{
				DrawingViewDef drawingViewDef_ = connectionModel_0.Views[i];
				list.Add(ConnectionDrawingAnnotator.jfwTc0lu9vc(connectionModel_0, ilist_, list_, drawingViewDef_, connectionModel_0.Sheet, i));
			}
			ConnectionDrawingAnnotator.rVqTc2akBTD(list, connectionModel_0.Sheet);
			if (connectionModel_0.Sheet.IncludePlateDetails)
			{
				list.AddRange(ConnectionBomBuilder.CvCTTu1XGjH(connectionModel_0, list_, connectionModel_0.Sheet, list.Count));
			}
			ConnectionBomResult connectionBomResult = null;
			if (connectionModel_0.Sheet.ShowBomTable)
			{
				connectionBomResult = ConnectionBomBuilder.FcbTTWAb5rp(connectionModel_0, list_, connectionModel_0.Sheet.GroupIdenticalPlates);
				connectionBomResult.Rows.RemoveAll((ConnectionBomRow r) => r.RowKind == PartKind.Member);
			}
			return DrawingSheetLayoutEngine.OCST3prSsYo(list, connectionModel_0.Sheet, connectionModel_0.Name, connectionBomResult);
		}
		return new List<DrawingSheetPage>();
	}

	public static List<DrawingSheetPage> tPDl3U8TifN(TrussShopDrawingPayload trussShopDrawingPayload_0, bool bool_0, out TrussShopDrawingData trussShopDrawingData_0)
	{
		TrussShopDrawingDataBuilder trussShopDrawingDataBuilder2 = new TrussShopDrawingDataBuilder();
		trussShopDrawingData_0 = trussShopDrawingDataBuilder2.UjDlmVJkEva(trussShopDrawingPayload_0);
		int int_ = (int)Math.Max(1.0, Math.Round(trussShopDrawingPayload_0.Options?.GussetDetailScale ?? 10.0));
		int int_2 = (int)Math.Max(1.0, Math.Round(trussShopDrawingPayload_0.Options?.ElevationScale ?? 50.0));
		bool bool_1 = trussShopDrawingPayload_0?.Options == null || trussShopDrawingPayload_0.Options.ShowElevationIso3D;
		DrawingSheetPage item = OQ6l3NIdtBo(trussShopDrawingData_0, trussShopDrawingPayload_0, int_, int_2, bool_0, bool_0, bool_2: true, bool_1, out var _);
		return new List<DrawingSheetPage> { item };
	}

	public static List<TrussSheetLayout> ukPl3Lfhd5k(TrussShopDrawingData trussShopDrawingData_0, TrussShopDrawingPayload trussShopDrawingPayload_0, bool bool_0)
	{
		List<TrussSheetLayout> list = new List<TrussSheetLayout>();
		bool num = trussShopDrawingPayload_0?.Options == null || trussShopDrawingPayload_0.Options.ShowElevationIso3D;
		TrussSheetLayout zcqH3NlJbD8h8C91q418 = new TrussSheetLayout
		{
			Title = "Tờ 1 — Mặt đứng Khung & Thống kê"
		};
		zcqH3NlJbD8h8C91q418.ViewKeys.Add("ELEV_MAIN");
		if (num)
		{
			zcqH3NlJbD8h8C91q418.ViewKeys.Add("ELEV_ISO3D");
		}
		if (bool_0)
		{
			zcqH3NlJbD8h8C91q418.ViewKeys.Add("ELEV_BOM_MEMBERS");
			zcqH3NlJbD8h8C91q418.ViewKeys.Add("ELEV_BOM_PLATES");
		}
		list.Add(zcqH3NlJbD8h8C91q418);
		if (trussShopDrawingData_0?.Joints == null || trussShopDrawingData_0.Joints.Count == 0)
		{
			return list;
		}
		int num2 = Math.Max(1, Math.Min(4, trussShopDrawingPayload_0?.Options?.NodesPerSheet ?? 2));
		for (int i = 0; i < trussShopDrawingData_0.Joints.Count; i += num2)
		{
			List<GussetJointDetail> list2 = trussShopDrawingData_0.Joints.Skip(i).Take(num2).ToList();
			string value = string.Join(", ", list2.Select((GussetJointDetail j) => $"J{j.NodeId}"));
			TrussSheetLayout zcqH3NlJbD8h8C91q419 = new TrussSheetLayout
			{
				Title = $"Tờ {list.Count + 1} — Chi tiết Nút ({value})"
			};
			foreach (GussetJointDetail item in list2)
			{
				zcqH3NlJbD8h8C91q419.ViewKeys.Add($"NODE:{item.NodeId}");
			}
			list.Add(zcqH3NlJbD8h8C91q419);
		}
		return list;
	}

	public static List<DrawingSheetPage> bAJl3CDywDi(TrussShopDrawingPayload trussShopDrawingPayload_0, IDictionary<int, ConnectionModel>? nodeModelsCache, bool bool_0, bool bool_1, bool bool_2, bool bool_3, bool bool_4, bool bool_5, out TrussShopDrawingData trussShopDrawingData_0)
	{
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		TrussShopDrawingDataBuilder trussShopDrawingDataBuilder2 = new TrussShopDrawingDataBuilder();
		trussShopDrawingData_0 = trussShopDrawingDataBuilder2.UjDlmVJkEva(trussShopDrawingPayload_0);
		int num = (int)Math.Max(1.0, Math.Round(trussShopDrawingPayload_0.Options?.GussetDetailScale ?? 10.0));
		int int_ = (int)Math.Max(1.0, Math.Round(trussShopDrawingPayload_0.Options?.ElevationScale ?? 50.0));
		double num2 = Math.Max(1.0, num);
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (TrussMemberBody body in trussShopDrawingData_0.Bodies)
		{
			if (!string.IsNullOrWhiteSpace(body.Mark))
			{
				dictionary[body.MemberId] = body.Mark;
			}
		}
		Dictionary<int, TrussNodeData> dictionary2 = trussShopDrawingPayload_0.Nodes.ToDictionary((TrussNodeData n) => n.Id);
		Dictionary<int, GussetJointDetail> dictionary3 = new Dictionary<int, GussetJointDetail>();
		if (trussShopDrawingData_0.AllJoints != null)
		{
			foreach (GussetJointDetail allJoint in trussShopDrawingData_0.AllJoints)
			{
				dictionary3[allJoint.NodeId] = allJoint;
			}
		}
		if (trussShopDrawingData_0.Joints != null)
		{
			foreach (GussetJointDetail joint in trussShopDrawingData_0.Joints)
			{
				dictionary3[joint.NodeId] = joint;
			}
		}
		GussetPlateCalculator lFpeeTlMcbvVIcpEHXkh_ = new GussetPlateCalculator();
		int int_2 = 10;
		List<TrussSheetLayout> list = ((trussShopDrawingPayload_0.Options?.CustomSheets != null && trussShopDrawingPayload_0.Options.CustomSheets.Count > 0) ? trussShopDrawingPayload_0.Options.CustomSheets : ukPl3Lfhd5k(trussShopDrawingData_0, trussShopDrawingPayload_0, bool_3));
		List<DrawingSheetPage> list2 = new List<DrawingSheetPage>();
		double double_ = 25.0 * num2;
		double double_2 = 410.0 * num2;
		double double_3 = 40.0 * num2;
		double double_4 = 287.0 * num2;
		foreach (TrussSheetLayout item2 in list)
		{
			List<string> list3 = item2.ViewKeys ?? new List<string>();
			bool flag = list3.Any((string k) => string.Equals(k, "ELEV_MAIN", StringComparison.OrdinalIgnoreCase));
			bool flag2 = list3.Any((string k) => string.Equals(k, "ELEV_ISO3D", StringComparison.OrdinalIgnoreCase));
			bool flag3 = list3.Any((string k) => string.Equals(k, "ELEV_BOM", StringComparison.OrdinalIgnoreCase));
			bool flag4 = flag3 || list3.Any((string k) => string.Equals(k, "ELEV_BOM_MEMBERS", StringComparison.OrdinalIgnoreCase));
			bool flag5 = flag3 || list3.Any((string k) => string.Equals(k, "ELEV_BOM_PLATES", StringComparison.OrdinalIgnoreCase));
			List<int> list4 = new List<int>();
			foreach (string item3 in list3)
			{
				if (item3 != null && item3.StartsWith("NODE:", StringComparison.OrdinalIgnoreCase) && int.TryParse(item3.Substring("NODE:".Length), out var result) && dictionary2.ContainsKey(result) && !list4.Contains(result))
				{
					list4.Add(result);
				}
			}
			bool flag6;
			DrawingSheetPage drawingSheetPage;
			List<Rect> list_;
			if (!(flag6 = flag | flag2 | flag4 | flag5))
			{
				drawingSheetPage = new DrawingSheetPage
				{
					Index = list2.Count + 1,
					FrameWidth = 420.0 * num2,
					FrameHeight = 297.0 * num2,
					FrameScale = num2
				};
				list_ = new List<Rect>();
			}
			else
			{
				drawingSheetPage = OQ6l3NIdtBo(trussShopDrawingData_0, trussShopDrawingPayload_0, num, int_, flag4, flag5, flag, flag2, out list_);
			}
			if (list4.Count > 0)
			{
				int count = list4.Count;
				bool bool_6;
				double double_5 = ((!(bool_6 = (count >= 3) | flag6)) ? 380.0 : 184.0);
				for (int num3 = 0; num3 < count; num3++)
				{
					int num4 = list4[num3];
					if (!dictionary2.TryGetValue(num4, out var value))
					{
						continue;
					}
					dictionary3.TryGetValue(num4, out var value2);
					string string_ = ((value2 != null && !string.IsNullOrWhiteSpace(value2.PlateMark)) ? value2.PlateMark : $"BM{num4}");
					DrawingSheetPage x5AtIPT3SQekUNVf6eF3_ = eV1l3iXFLHm(value, value2, string_, trussShopDrawingPayload_0, nodeModelsCache, dictionary, lFpeeTlMcbvVIcpEHXkh_, num, bool_0, bool_1, bool_2, bool_4, bool_5, bool_6, double_5, ref int_2, out var rect_);
					double num5 = 28.0 * num2;
					double num6 = 283.0 * num2;
					if (flag6 || count != 1)
					{
						if (flag6 || count != 2)
						{
							if (flag6 || count < 3)
							{
								num5 = ((num3 % 2 != 0) ? 220.0 : 27.0) * num2;
								num6 = 283.0 * num2;
							}
							else
							{
								int num7 = num3 % 2;
								int num8 = num3 / 2;
								num5 = ((num7 != 0) ? 220.0 : 27.0) * num2;
								num6 = ((num8 != 0) ? 158.0 : 284.0) * num2;
							}
						}
						else
						{
							num5 = 28.0 * num2;
							num6 = ((num3 != 0) ? (158.0 * num2) : (284.0 * num2));
						}
					}
					else
					{
						num5 = 28.0 * num2;
						num6 = 278.0 * num2;
					}
					Rect item = mshl390eHYH(rect_.Width, rect_.Height, num5, num6, list_, double_, double_3, double_2, double_4, num2);
					double double_6 = item.X - rect_.X;
					double double_7 = item.Y + item.Height - (rect_.Y + rect_.Height);
					Qdel3xhlC4j(drawingSheetPage, x5AtIPT3SQekUNVf6eF3_, value.Id, double_6, double_7);
					list_.Add(item);
				}
				if (!flag6 && count >= 2)
				{
					double num9 = 163.0 * num2;
					drawingSheetPage.Scene.Lines.Add(new SceneLine
					{
						X1 = 25.0 * num2,
						Y1 = num9,
						X2 = 410.0 * num2,
						Y2 = num9,
						Layer = "HT_net manh",
						fswsmQdDQEI = "DASHED",
						Symbol = true
					});
					if (count >= 3)
					{
						double num10 = 217.5 * num2;
						drawingSheetPage.Scene.Lines.Add(new SceneLine
						{
							X1 = num10,
							Y1 = 40.0 * num2,
							X2 = num10,
							Y2 = 287.0 * num2,
							Layer = "HT_net manh",
							fswsmQdDQEI = "DASHED",
							Symbol = true
						});
					}
				}
			}
			if (drawingSheetPage.ViewNames.Count == 0)
			{
				drawingSheetPage.ViewNames.Add(string.IsNullOrWhiteSpace(item2.Title) ? $"Tờ {list2.Count + 1}" : item2.Title);
			}
			drawingSheetPage.Index = list2.Count + 1;
			list2.Add(drawingSheetPage);
		}
		return list2;
	}

	private static DrawingSheetPage eV1l3iXFLHm(TrussNodeData trussNodeData_0, GussetJointDetail? jd, string string_0, TrussShopDrawingPayload trussShopDrawingPayload_0, IDictionary<int, ConnectionModel>? nodeModelsCache, Dictionary<int, string> dictionary_0, GussetPlateCalculator gussetPlateCalculator_0, int int_0, bool bool_0, bool bool_1, bool bool_2, bool bool_3, bool bool_4, bool bool_5, double double_0, ref int int_1, out Rect rect_0)
	{
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(1.0, int_0);
		int num2 = ((!bool_5) ? Math.Max(1, int_0) : Math.Max(1, (int)Math.Round((double)int_0 * 1.35)));
		ConnectionModel connectionModel = null;
		if (nodeModelsCache == null || !nodeModelsCache.TryGetValue(trussNodeData_0.Id, out var value) || value == null)
		{
			GussetJointConfig gussetJointConfig = null;
			if (trussShopDrawingPayload_0.JointsCache != null && trussShopDrawingPayload_0.JointsCache.TryGetValue(trussNodeData_0.Id, out var value2))
			{
				gussetJointConfig = value2;
			}
			if (gussetJointConfig == null || gussetJointConfig.PolygonPoints == null || gussetJointConfig.PolygonPoints.Count == 0)
			{
				GussetJointConfig cxqapSl3fEgs2y81ec5k_ = new GussetJointConfig
				{
					PlateThickness = trussShopDrawingPayload_0.GussetPlateThickness,
					MemberClearanceGap = trussShopDrawingPayload_0.GussetMemberClearanceGap,
					EdgeClearanceGap = trussShopDrawingPayload_0.GussetEdgeClearanceGap,
					DefaultLapLength = trussShopDrawingPayload_0.GussetLapLength,
					LayoutMode = (trussShopDrawingPayload_0.GussetLayoutMode ?? "Đa giác tự động (Convex Polygon)"),
					ChordAttachment = trussShopDrawingPayload_0.GussetChordAttachment,
					EdgeProtrusionTopChord = trussShopDrawingPayload_0.GussetEdgeProtrusionTop,
					EdgeProtrusionBottomChord = trussShopDrawingPayload_0.GussetEdgeProtrusionBottom
				};
				gussetJointConfig = gussetPlateCalculator_0.Aj8lM34q14O(trussNodeData_0, trussShopDrawingPayload_0.Members, trussShopDrawingPayload_0.Nodes, cxqapSl3fEgs2y81ec5k_);
			}
			connectionModel = GussetConnectionModelBuilder.x3klm1iOg90(trussNodeData_0, trussShopDrawingPayload_0.Members, trussShopDrawingPayload_0.Nodes, gussetJointConfig, dictionary_0, string_0, num2, bool_0, bool_1, bool_2: false, bool_3, bool_4);
			if (nodeModelsCache != null)
			{
				nodeModelsCache[trussNodeData_0.Id] = connectionModel;
			}
		}
		else
		{
			connectionModel = value;
			i81l3s1VpqQ(connectionModel, trussNodeData_0.Id, num2, bool_0, bool_1, bool_2, bool_3: false, bool_3, bool_4);
		}
		DrawingViewDef drawingViewDef = connectionModel.Views.FirstOrDefault((DrawingViewDef v) => v.Kind == DrawingViewKind.Front && !v.IsSection);
		if (drawingViewDef != null)
		{
			string value3 = ((jd != null && jd.MirrorOfKeys != null && jd.MirrorOfKeys.Count > 0) ? (" (ĐX: " + string.Join(",", jd.MirrorOfKeys) + ")") : string.Empty);
			drawingViewDef.Name = $"MẶT ĐỨNG NÚT J{trussNodeData_0.Id} - {string_0}{value3}";
		}
		List<PartSolid> ilist_ = GussetConnectionModelBuilder.iIBlmOitrRg(connectionModel, out var list_);
		List<ProjectedDrawingView> list = new List<ProjectedDrawingView>();
		foreach (DrawingViewDef view in connectionModel.Views)
		{
			ProjectedDrawingView item = ConnectionDrawingAnnotator.jfwTc0lu9vc(connectionModel, ilist_, list_, view, connectionModel.Sheet, int_1++);
			list.Add(item);
		}
		ConnectionDrawingAnnotator.rVqTc2akBTD(list, connectionModel.Sheet);
		if (bool_2)
		{
			List<ProjectedDrawingView> list2 = ConnectionBomBuilder.CvCTTu1XGjH(connectionModel, list_, connectionModel.Sheet, int_1);
			foreach (ProjectedDrawingView item2 in list2)
			{
				item2.Def.Scale = num2;
			}
			int_1 += list2.Count;
			list.AddRange(list2);
		}
		DrawingSheetSettings drawingSheetSettings_ = new DrawingSheetSettings
		{
			Paper = "A3",
			FrameScale = int_0,
			TrimMembers = true,
			TrimMargin = 95.0,
			SimpleBolts = true,
			CenterLines = true,
			ShowSectionCallouts = bool_0,
			ShowAutoWeldTags = bool_3,
			IncludePlateDetails = bool_2,
			SeparatePlateShopSheet = false,
			ShowBomTable = false,
			GroupIdenticalPlates = true
		};
		DrawingSheetPage drawingSheetPage = new DrawingSheetPage
		{
			Index = 1,
			FrameWidth = 420.0 * num,
			FrameHeight = 297.0 * num,
			FrameScale = num
		};
		double num3 = Math.Max(120.0, double_0) * num;
		double num4 = ((!bool_5) ? 7.5 : 4.5) * num;
		double num5 = 6.5 * num;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		rect_0 = Rect.Empty;
		foreach (ProjectedDrawingView item3 in list)
		{
			if (item3.IsEmpty)
			{
				continue;
			}
			DrawingSheetPage drawingSheetPage2 = DrawingSheetLayoutEngine.OCST3prSsYo(new List<ProjectedDrawingView> { item3 }, drawingSheetSettings_, $"J{trussNodeData_0.Id}").FirstOrDefault();
			if (drawingSheetPage2 == null)
			{
				continue;
			}
			Rect val = elfl3eZVpBN(drawingSheetPage2);
			if (!val.IsEmpty)
			{
				if (num6 > 0.001 && num6 + val.Width > num3)
				{
					num6 = 0.0;
					num7 -= num8 + num5;
					num8 = 0.0;
				}
				double num9 = num6 - val.X;
				double num10 = num7 - (val.Y + val.Height);
				Rect val2 = new Rect(num6, num7 - val.Height, val.Width, val.Height);
				if (!rect_0.IsEmpty)
				{
					rect_0.Union(val2);
				}
				else
				{
					rect_0 = val2;
				}
				num6 += val.Width + num4;
				num8 = Math.Max(num8, val.Height);
				double num11 = 0.0;
				double num12 = 0.0;
				string key = "V|" + item3.Def.Name;
				if (connectionModel.Sheet.BlockOffsets != null && connectionModel.Sheet.BlockOffsets.TryGetValue(key, out var value4))
				{
					num11 = value4.X * num;
					num12 = value4.Y * num;
				}
				Qdel3xhlC4j(drawingSheetPage, drawingSheetPage2, trussNodeData_0.Id, num9 + num11, num10 + num12, bool_0: false);
			}
		}
		if (rect_0.IsEmpty)
		{
			rect_0 = new Rect(0.0, -80.0 * num, 150.0 * num, 80.0 * num);
		}
		return drawingSheetPage;
	}

	private static Rect elfl3eZVpBN(DrawingSheetPage? x5AtIPT3SQekUNVf6eF3_0)
	{
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		if (x5AtIPT3SQekUNVf6eF3_0 == null)
		{
			return Rect.Empty;
		}
		Rect result = Rect.Empty;
		foreach (SheetViewPlacement placement in x5AtIPT3SQekUNVf6eF3_0.Placements)
		{
			if (!placement.x5IT3yhYw7K.IsEmpty && !(placement.x5IT3yhYw7K.Width < 0.001) && !(placement.x5IT3yhYw7K.Height < 0.001))
			{
				if (!result.IsEmpty)
				{
					result.Union(placement.x5IT3yhYw7K);
				}
				else
				{
					result = placement.x5IT3yhYw7K;
				}
			}
		}
		foreach (SceneText text in x5AtIPT3SQekUNVf6eF3_0.Scene.Texts)
		{
			double num = Math.Max(4.0, (double)(text.Text?.Length ?? 4) * text.Height * 0.32);
			double num2 = Math.Max(2.0, text.Height);
			Rect val = new Rect(text.X - num, text.Y - num2 * 0.5, num * 2.0, num2 * 1.4);
			if (!result.IsEmpty)
			{
				result.Union(val);
			}
			else
			{
				result = val;
			}
		}
		return result;
	}

	private static bool wtdl3lPJELY(Rect rect_0, Rect rect_1, double double_0)
	{
		if (rect_0.IsEmpty || rect_1.IsEmpty)
		{
			return false;
		}
		double num = rect_0.X - double_0;
		double num2 = rect_0.X + rect_0.Width + double_0;
		double num3 = rect_0.Y - double_0;
		double num4 = rect_0.Y + rect_0.Height + double_0;
		double x = rect_1.X;
		double num5 = rect_1.X + rect_1.Width;
		double y = rect_1.Y;
		double num6 = rect_1.Y + rect_1.Height;
		if (!(num < num5) || !(num2 > x) || num3 >= num6)
		{
			return false;
		}
		return num4 > y;
	}

	private static double P8Hl3MU9O7K(Rect rect_0, Rect rect_1, double double_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (wtdl3lPJELY(rect_0, rect_1, double_0))
		{
			double num = Math.Max(0.0, Math.Min(rect_0.X + rect_0.Width + double_0, rect_1.X + rect_1.Width) - Math.Max(rect_0.X - double_0, rect_1.X));
			double num2 = Math.Max(0.0, Math.Min(rect_0.Y + rect_0.Height + double_0, rect_1.Y + rect_1.Height) - Math.Max(rect_0.Y - double_0, rect_1.Y));
			return num * num2;
		}
		return 0.0;
	}

	private static Rect mshl390eHYH(double double_0, double double_1, double double_2, double double_3, List<Rect> list_0, double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		double vS4JBXdCGqQ = 4.5 * double_8;
		double num = Math.Max(double_4, Math.Min(Math.Max(double_4, double_6 - double_0), double_2));
		double num2 = Math.Max(double_5 + double_1, Math.Min(double_7, double_3));
		Rect L5OJBrF6Qva = new Rect(num, num2 - double_1, double_0, double_1);
		if (list_0 == null || list_0.Count == 0 || !list_0.Any((Rect r) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return wtdl3lPJELY(L5OJBrF6Qva, r, vS4JBXdCGqQ);
		}))
		{
			return L5OJBrF6Qva;
		}
		double num3 = 7.0 * double_8;
		double num4 = 10.0 * double_8;
		double num5 = double_4 + 2.0 * double_8;
		double num6 = Math.Max(num5, double_6 - double_0);
		double num7 = double_7 - 2.0 * double_8;
		double num8 = Math.Max(double_5 + 15.0 * double_8, double_5 + double_1);
		Rect result = L5OJBrF6Qva;
		double num9 = double.MaxValue;
		double num10 = num7;
		while (!(num10 < num8 - 0.001))
		{
			for (double num11 = num5; num11 <= num6 + 0.001; num11 += num4)
			{
				Rect val = new Rect(num11, num10 - double_1, double_0, double_1);
				double num12 = 0.0;
				foreach (Rect item in list_0)
				{
					num12 += P8Hl3MU9O7K(val, item, vS4JBXdCGqQ);
				}
				if (num12 > 0.001)
				{
					double num13 = Math.Abs(num11 - num) * 0.2 + Math.Abs(num10 - num2) * 0.2;
					double num14 = num12 + num13 * double_8;
					if (!(num14 >= num9))
					{
						num9 = num14;
						result = val;
					}
					continue;
				}
				return val;
			}
			num10 -= num3;
		}
		return result;
	}

	private static void Qdel3xhlC4j(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, DrawingSheetPage x5AtIPT3SQekUNVf6eF3_1, int int_0, double double_0, double double_1, bool bool_0 = true)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		if (x5AtIPT3SQekUNVf6eF3_1 == null)
		{
			return;
		}
		DrawingScene scene = x5AtIPT3SQekUNVf6eF3_1.Scene;
		DrawingScene scene2 = x5AtIPT3SQekUNVf6eF3_0.Scene;
		foreach (SceneLine line in scene.Lines)
		{
			line.X1 += double_0;
			line.X2 += double_0;
			line.Y1 += double_1;
			line.Y2 += double_1;
			scene2.Lines.Add(line);
		}
		Point val;
		foreach (ScenePolyline poly in scene.Polys)
		{
			for (int i = 0; i < poly.gl8sm2foyLO.Count; i++)
			{
				List<Point> gl8sm2foyLO = poly.gl8sm2foyLO;
				int index = i;
				val = poly.gl8sm2foyLO[i];
				double num = val.X + double_0;
				val = poly.gl8sm2foyLO[i];
				gl8sm2foyLO[index] = new Point(num, val.Y + double_1);
			}
			scene2.Polys.Add(poly);
		}
		foreach (SceneCircle circle in scene.Circles)
		{
			circle.CX += double_0;
			circle.CY += double_1;
			scene2.Circles.Add(circle);
		}
		foreach (SceneText text in scene.Texts)
		{
			text.X += double_0;
			text.Y += double_1;
			scene2.Texts.Add(text);
		}
		foreach (SceneLeader leader in scene.Leaders)
		{
			for (int j = 0; j < leader.gY6smd5Z7uL.Count; j++)
			{
				List<Point> gY6smd5Z7uL = leader.gY6smd5Z7uL;
				int index2 = j;
				val = leader.gY6smd5Z7uL[j];
				double num2 = val.X + double_0;
				val = leader.gY6smd5Z7uL[j];
				gY6smd5Z7uL[index2] = new Point(num2, val.Y + double_1);
			}
			scene2.Leaders.Add(leader);
		}
		foreach (SceneDimension dim in scene.Dims)
		{
			dim.X1 += double_0;
			dim.X2 += double_0;
			dim.Y1 += double_1;
			dim.Y2 += double_1;
			dim.N0AsmoeEyRh += ((dim.Orientation == "V") ? double_0 : double_1);
			scene2.Dims.Add(dim);
		}
		foreach (SheetAnnotationLayer annotation in x5AtIPT3SQekUNVf6eF3_1.Annotations)
		{
			annotation.P7FT3U6AnGI(double_0, double_1);
			x5AtIPT3SQekUNVf6eF3_0.Annotations.Add(annotation);
		}
		foreach (SheetViewPlacement placement in x5AtIPT3SQekUNVf6eF3_1.Placements)
		{
			placement.SufT30BaJOO += double_0;
			placement.ugcT32IDRCI += double_1;
			Rect x5IT3yhYw7K = placement.x5IT3yhYw7K;
			x5IT3yhYw7K.Offset(double_0, double_1);
			placement.x5IT3yhYw7K = x5IT3yhYw7K;
			if (bool_0 && !string.IsNullOrEmpty(placement.lfqT36P49bV) && !placement.lfqT36P49bV.StartsWith($"N{int_0}|", StringComparison.Ordinal))
			{
				placement.lfqT36P49bV = $"N{int_0}|{placement.lfqT36P49bV}";
			}
			x5AtIPT3SQekUNVf6eF3_0.Placements.Add(placement);
		}
		foreach (string viewName in x5AtIPT3SQekUNVf6eF3_1.ViewNames)
		{
			if (!string.IsNullOrWhiteSpace(viewName) && viewName != "(trống)")
			{
				x5AtIPT3SQekUNVf6eF3_0.ViewNames.Add(viewName);
			}
		}
	}

	private static void XpGl3m8l1ko(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, int int_0, int int_1, int int_2, int int_3, int int_4, int int_5, int int_6, int int_7, double double_0, double double_1)
	{
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		if (!(Math.Abs(double_0) >= 1E-06) && Math.Abs(double_1) < 1E-06)
		{
			return;
		}
		DrawingScene scene = x5AtIPT3SQekUNVf6eF3_0.Scene;
		for (int i = int_0; i < scene.Lines.Count; i++)
		{
			SceneLine sceneLine = scene.Lines[i];
			sceneLine.X1 += double_0;
			sceneLine.X2 += double_0;
			sceneLine.Y1 += double_1;
			sceneLine.Y2 += double_1;
		}
		Point val;
		for (int j = int_1; j < scene.Polys.Count; j++)
		{
			ScenePolyline scenePolyline = scene.Polys[j];
			for (int k = 0; k < scenePolyline.gl8sm2foyLO.Count; k++)
			{
				List<Point> gl8sm2foyLO = scenePolyline.gl8sm2foyLO;
				int index = k;
				val = scenePolyline.gl8sm2foyLO[k];
				double num = val.X + double_0;
				val = scenePolyline.gl8sm2foyLO[k];
				gl8sm2foyLO[index] = new Point(num, val.Y + double_1);
			}
		}
		for (int l = int_2; l < scene.Circles.Count; l++)
		{
			SceneCircle sceneCircle = scene.Circles[l];
			sceneCircle.CX += double_0;
			sceneCircle.CY += double_1;
		}
		for (int m = int_3; m < scene.Texts.Count; m++)
		{
			SceneText sceneText = scene.Texts[m];
			sceneText.X += double_0;
			sceneText.Y += double_1;
		}
		for (int n = int_4; n < scene.Leaders.Count; n++)
		{
			SceneLeader sceneLeader = scene.Leaders[n];
			for (int num2 = 0; num2 < sceneLeader.gY6smd5Z7uL.Count; num2++)
			{
				List<Point> gY6smd5Z7uL = sceneLeader.gY6smd5Z7uL;
				int index2 = num2;
				val = sceneLeader.gY6smd5Z7uL[num2];
				double num3 = val.X + double_0;
				val = sceneLeader.gY6smd5Z7uL[num2];
				gY6smd5Z7uL[index2] = new Point(num3, val.Y + double_1);
			}
		}
		for (int num4 = int_5; num4 < scene.Dims.Count; num4++)
		{
			SceneDimension iwGfUosmEKvn1UoNYvB9 = scene.Dims[num4];
			iwGfUosmEKvn1UoNYvB9.X1 += double_0;
			iwGfUosmEKvn1UoNYvB9.X2 += double_0;
			iwGfUosmEKvn1UoNYvB9.Y1 += double_1;
			iwGfUosmEKvn1UoNYvB9.Y2 += double_1;
			iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh += ((iwGfUosmEKvn1UoNYvB9.Orientation == "V") ? double_0 : double_1);
		}
		for (int num5 = int_6; num5 < x5AtIPT3SQekUNVf6eF3_0.Annotations.Count; num5++)
		{
			x5AtIPT3SQekUNVf6eF3_0.Annotations[num5].P7FT3U6AnGI(double_0, double_1);
		}
		for (int num6 = int_7; num6 < x5AtIPT3SQekUNVf6eF3_0.Placements.Count; num6++)
		{
			SheetViewPlacement sheetViewPlacement = x5AtIPT3SQekUNVf6eF3_0.Placements[num6];
			sheetViewPlacement.SufT30BaJOO += double_0;
			sheetViewPlacement.ugcT32IDRCI += double_1;
			Rect x5IT3yhYw7K = sheetViewPlacement.x5IT3yhYw7K;
			x5IT3yhYw7K.Offset(double_0, double_1);
			sheetViewPlacement.x5IT3yhYw7K = x5IT3yhYw7K;
		}
	}

	private static bool G2rl3jWrGR0(TrussShopDrawingPayload? trussShopDrawingPayload_0, string blockKey, string? string_0, out Point point_0)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		point_0 = new Point(0.0, 0.0);
		Dictionary<string, Point> dictionary = trussShopDrawingPayload_0?.Options?.ElevationBlockOffsets;
		if (dictionary == null || dictionary.Count == 0)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(blockKey) && dictionary.TryGetValue(blockKey, out point_0))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(string_0) && dictionary.TryGetValue(string_0, out point_0))
		{
			return true;
		}
		return false;
	}

	private static DrawingSheetPage OQ6l3NIdtBo(TrussShopDrawingData trussShopDrawingData_0, TrussShopDrawingPayload trussShopDrawingPayload_0, int int_0, int int_1, bool bool_0, bool bool_1, bool bool_2, bool bool_3, out List<Rect> list_0)
	{
		//IL_188e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1893: Unknown result type (might be due to invalid IL or missing references)
		//IL_191b: Unknown result type (might be due to invalid IL or missing references)
		//IL_191d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1947: Unknown result type (might be due to invalid IL or missing references)
		//IL_1949: Unknown result type (might be due to invalid IL or missing references)
		//IL_1734: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_120a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e37: Unknown result type (might be due to invalid IL or missing references)
		//IL_136b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1370: Unknown result type (might be due to invalid IL or missing references)
		//IL_1633: Unknown result type (might be due to invalid IL or missing references)
		//IL_1650: Unknown result type (might be due to invalid IL or missing references)
		//IL_166d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a44: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals79 = new _003C_003Ec__DisplayClass13_0();
		CS_0024_003C_003E8__locals79.dLdJBvmRwiK = trussShopDrawingData_0;
		list_0 = new List<Rect>();
		double num = Math.Max(1.0, int_0);
		double num2 = 420.0;
		double num3 = 297.0;
		double num4 = ((trussShopDrawingPayload_0?.Options == null || trussShopDrawingPayload_0.Options.TextHeightMm <= 0.5) ? 2.0 : Math.Max(1.2, Math.Min(4.5, trussShopDrawingPayload_0.Options.TextHeightMm)));
		double num5 = Math.Max(2.6, num4 * 1.35);
		int valueOrDefault = (trussShopDrawingPayload_0?.Options?.MemberLabelMode).GetValueOrDefault();
		int valueOrDefault2 = (trussShopDrawingPayload_0?.Options?.NodeLabelMode).GetValueOrDefault();
		bool flag = bool_3 && (trussShopDrawingPayload_0?.Options == null || trussShopDrawingPayload_0.Options.ShowElevationIso3D);
		bool flag2 = bool_0 | bool_1;
		DrawingSheetPage drawingSheetPage = new DrawingSheetPage
		{
			Index = 1,
			FrameWidth = num2 * num,
			FrameHeight = num3 * num,
			FrameScale = num
		};
		double num6 = 25.0 * num;
		double num7 = (num2 - 10.0) * num;
		double num8 = 40.0 * num;
		double num9 = (num3 - 10.0) * num;
		double num10 = num8;
		double num11 = num7;
		if (flag2 && CS_0024_003C_003E8__locals79.dLdJBvmRwiK != null)
		{
			int num12 = (bool_0 ? 1 : 0) + (bool_1 ? 1 : 0) + (flag ? 1 : 0);
			double double_;
			if (num12 >= 3)
			{
				double_ = 0.72;
			}
			else
			{
				double_ = ((num12 != 2) ? 1.0 : 0.9);
			}
			if (bool_1)
			{
				ConnectionBomResult connectionBomResult = UY1l33DyyeD(CS_0024_003C_003E8__locals79.dLdJBvmRwiK, trussShopDrawingPayload_0);
				if (connectionBomResult.Rows.Count > 0)
				{
					int count = drawingSheetPage.Scene.Lines.Count;
					int count2 = drawingSheetPage.Scene.Polys.Count;
					int count3 = drawingSheetPage.Scene.Circles.Count;
					int count4 = drawingSheetPage.Scene.Texts.Count;
					int count5 = drawingSheetPage.Scene.Leaders.Count;
					int count6 = drawingSheetPage.Scene.Dims.Count;
					int count7 = drawingSheetPage.Annotations.Count;
					int count8 = drawingSheetPage.Placements.Count;
					Rect val = ConnectionBomBuilder.nI0TT8vNCde(drawingSheetPage.Scene, connectionBomResult, num7, num8, num, num4, num5, "BẢNG THỐNG KÊ VẬT TƯ & PHỤ KIỆN LIÊN KẾT", "TỔNG CỘNG VẬT TƯ LIÊN KẾT (Bản mã + Hàn)", double_);
					drawingSheetPage.Placements.Add(new SheetViewPlacement
					{
						JiVT3QQGQI8 = -100,
						lfqT36P49bV = "__BOM_PLATES__",
						lBET3rWG4Ne = true,
						uJWT3XIls78 = new DrawingViewDef
						{
							Name = "BẢNG THỐNG KÊ VẬT TƯ LIÊN KẾT"
						},
						SufT30BaJOO = 0.0,
						ugcT32IDRCI = 0.0,
						K = 1.0,
						Width = val.Width,
						Height = val.Height,
						x5IT3yhYw7K = val
					});
					num10 = Math.Max(num10, val.Bottom);
					num11 = Math.Min(num11, val.Left);
					Rect item = val;
					if (G2rl3jWrGR0(trussShopDrawingPayload_0, "__BOM_PLATES__", "__BOM__", out var point_))
					{
						XpGl3m8l1ko(drawingSheetPage, count, count2, count3, count4, count5, count6, count7, count8, point_.X * num, point_.Y * num);
						item.Offset(point_.X * num, point_.Y * num);
					}
					list_0.Add(item);
				}
			}
			if (bool_0)
			{
				ConnectionBomResult connectionBomResult2 = yxZl3T65d8F(CS_0024_003C_003E8__locals79.dLdJBvmRwiK, trussShopDrawingPayload_0);
				if (connectionBomResult2.Rows.Count > 0)
				{
					int count9 = drawingSheetPage.Scene.Lines.Count;
					int count10 = drawingSheetPage.Scene.Polys.Count;
					int count11 = drawingSheetPage.Scene.Circles.Count;
					int count12 = drawingSheetPage.Scene.Texts.Count;
					int count13 = drawingSheetPage.Scene.Leaders.Count;
					int count14 = drawingSheetPage.Scene.Dims.Count;
					int count15 = drawingSheetPage.Annotations.Count;
					int count16 = drawingSheetPage.Placements.Count;
					double double_2 = (bool_1 ? Math.Max(num6 + 130.0 * num, num11 - 5.5 * num) : num7);
					Rect val2 = ConnectionBomBuilder.nI0TT8vNCde(drawingSheetPage.Scene, connectionBomResult2, double_2, num8, num, num4, num5, "BẢNG THỐNG KÊ CẤU KIỆN THANH DÀN", "TỔNG CỘNG CẤU KIỆN THANH DÀN", double_);
					drawingSheetPage.Placements.Add(new SheetViewPlacement
					{
						JiVT3QQGQI8 = -101,
						lfqT36P49bV = "__BOM_MEMBERS__",
						lBET3rWG4Ne = true,
						uJWT3XIls78 = new DrawingViewDef
						{
							Name = "BẢNG THỐNG KÊ CẤU KIỆN THANH DÀN"
						},
						SufT30BaJOO = 0.0,
						ugcT32IDRCI = 0.0,
						K = 1.0,
						Width = val2.Width,
						Height = val2.Height,
						x5IT3yhYw7K = val2
					});
					num10 = Math.Max(num10, val2.Bottom);
					num11 = Math.Min(num11, val2.Left);
					Rect item2 = val2;
					if (G2rl3jWrGR0(trussShopDrawingPayload_0, "__BOM_MEMBERS__", null, out var point_2))
					{
						XpGl3m8l1ko(drawingSheetPage, count9, count10, count11, count12, count13, count14, count15, count16, point_2.X * num, point_2.Y * num);
						item2.Offset(point_2.X * num, point_2.Y * num);
					}
					list_0.Add(item2);
				}
			}
		}
		if (flag && CS_0024_003C_003E8__locals79.dLdJBvmRwiK != null && trussShopDrawingPayload_0 != null && trussShopDrawingPayload_0.Nodes != null && trussShopDrawingPayload_0.Members != null)
		{
			double double_3 = ((!flag2) ? num7 : Math.Max(num6 + 108.0 * num, num11 - 6.0 * num));
			double double_4 = (flag2 ? Math.Max(num8 + 75.0 * num, Math.Min(num8 + 105.0 * num, num10)) : (num8 + 92.0 * num));
			Rect item3 = XqGl3cOGkUg(drawingSheetPage, CS_0024_003C_003E8__locals79.dLdJBvmRwiK, trussShopDrawingPayload_0, num6, num8, double_3, double_4, num, num4, num5);
			if (!item3.IsEmpty)
			{
				num10 = Math.Max(num10, item3.Bottom);
				list_0.Add(item3);
			}
		}
		if (bool_2)
		{
			if (CS_0024_003C_003E8__locals79.dLdJBvmRwiK == null || CS_0024_003C_003E8__locals79.dLdJBvmRwiK.Bodies == null || CS_0024_003C_003E8__locals79.dLdJBvmRwiK.Bodies.Count == 0)
			{
				drawingSheetPage.ViewNames.Add("MẶT ĐỨNG TỔNG THỂ KHUNG DÀN THÉP");
				return drawingSheetPage;
			}
			int num13 = ((int_1 <= 0) ? 50 : int_1);
			double num14 = Math.Max(1000.0, CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MaxX - CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MinX);
			double num15 = Math.Max(400.0, CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MaxY - CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MinY);
			double num16 = (((flag2 | flag) && num10 > num8 + 5.0 * num) ? (num10 + 26.0 * num) : (num8 + 32.0 * num));
			double num17 = num9 - 12.0 * num;
			double num18 = Math.Max(45.0 * num, num17 - num16);
			int num19 = num13;
			CS_0024_003C_003E8__locals79.k = num / (double)num19;
			int count17 = drawingSheetPage.Scene.Lines.Count;
			int count18 = drawingSheetPage.Scene.Polys.Count;
			int count19 = drawingSheetPage.Scene.Circles.Count;
			int count20 = drawingSheetPage.Scene.Texts.Count;
			int count21 = drawingSheetPage.Scene.Leaders.Count;
			int count22 = drawingSheetPage.Scene.Dims.Count;
			int count23 = drawingSheetPage.Annotations.Count;
			int count24 = drawingSheetPage.Placements.Count;
			double num20 = num14 * CS_0024_003C_003E8__locals79.k;
			double num21 = num15 * CS_0024_003C_003E8__locals79.k;
			CS_0024_003C_003E8__locals79.VDyJBbXQRIO = 0.5 * (num6 + num7) - 0.5 * num20;
			CS_0024_003C_003E8__locals79.KgkJBBcy9Kv = num16 + Math.Max(4.0 * num, 0.5 * (num18 - num21));
			DrawingScene scene = drawingSheetPage.Scene;
			double num22 = num4 * num;
			double height = num5 * num;
			if (CS_0024_003C_003E8__locals79.dLdJBvmRwiK.AllJoints != null)
			{
				foreach (GussetJointDetail allJoint in CS_0024_003C_003E8__locals79.dLdJBvmRwiK.AllJoints)
				{
					if (allJoint.PlatePolygon != null && allJoint.PlatePolygon.Length >= 3)
					{
						ScenePolyline scenePolyline = new ScenePolyline
						{
							kjdsmf7ri0R = true,
							Layer = "HT_net thay"
						};
						TrussPoint2D[] platePolygon = allJoint.PlatePolygon;
						for (int i = 0; i < platePolygon.Length; i++)
						{
							TrussPoint2D trussPoint2D2 = platePolygon[i];
							scenePolyline.gl8sm2foyLO.Add(CS_0024_003C_003E8__locals79.OudJBJ2yIsQ(allJoint.NodeGlobal.X + trussPoint2D2.X, allJoint.NodeGlobal.Y + trussPoint2D2.Y));
						}
						scene.Polys.Add(scenePolyline);
					}
				}
			}
			HashSet<int> hashSet = new HashSet<int>();
			if (valueOrDefault == 1)
			{
				foreach (IGrouping<string, TrussMemberBody> item5 in CS_0024_003C_003E8__locals79.dLdJBvmRwiK.Bodies.Where((TrussMemberBody b) => !string.IsNullOrWhiteSpace(b.Mark)).GroupBy((TrussMemberBody b) => b.Mark, StringComparer.Ordinal))
				{
					TrussMemberBody trussMemberBody2 = (from b in item5
						orderby b.GeomLengthMm descending, b.MidPoint.X
						select b).FirstOrDefault();
					if (trussMemberBody2 != null && (trussMemberBody2.Type == TrussMemberType.TopChord || trussMemberBody2.Type == TrussMemberType.BottomChord))
					{
						hashSet.Add(trussMemberBody2.MemberId);
					}
				}
			}
			foreach (TrussMemberBody body in CS_0024_003C_003E8__locals79.dLdJBvmRwiK.Bodies)
			{
				Vector val5;
				if (body.Corners != null && body.Corners.Length >= 4)
				{
					for (int num23 = 0; num23 < body.Corners.Length; num23++)
					{
						TrussPoint2D trussPoint2D3 = body.Corners[num23];
						TrussPoint2D trussPoint2D4 = body.Corners[(num23 + 1) % body.Corners.Length];
						Point val3 = CS_0024_003C_003E8__locals79.OudJBJ2yIsQ(trussPoint2D3.X, trussPoint2D3.Y);
						Point val4 = CS_0024_003C_003E8__locals79.OudJBJ2yIsQ(trussPoint2D4.X, trussPoint2D4.Y);
						val5 = val4 - val3;
						if (!(val5.Length <= 0.0001))
						{
							scene.Lines.Add(new SceneLine
							{
								X1 = val3.X,
								Y1 = val3.Y,
								X2 = val4.X,
								Y2 = val4.Y,
								Layer = "HT_net thay"
							});
						}
					}
				}
				Point val6 = CS_0024_003C_003E8__locals79.OudJBJ2yIsQ(body.CenterStart.X, body.CenterStart.Y);
				Point val7 = CS_0024_003C_003E8__locals79.OudJBJ2yIsQ(body.CenterEnd.X, body.CenterEnd.Y);
				val5 = val7 - val6;
				if (!(val5.Length <= 0.0001))
				{
					scene.Lines.Add(new SceneLine
					{
						X1 = val6.X,
						Y1 = val6.Y,
						X2 = val7.X,
						Y2 = val7.Y,
						Layer = "HT_grid",
						fswsmQdDQEI = "CENTER",
						Symbol = true
					});
				}
				if (valueOrDefault == 4 || string.IsNullOrWhiteSpace(body.Mark))
				{
					continue;
				}
				Point val8 = CS_0024_003C_003E8__locals79.OudJBJ2yIsQ(body.MidPoint.X, body.MidPoint.Y);
				double x = val7.X - val6.X;
				double num24 = Math.Atan2(val7.Y - val6.Y, x) * 180.0 / Math.PI;
				if (num24 <= 90.5)
				{
					if (!(num24 >= -89.5))
					{
						num24 += 180.0;
					}
				}
				else
				{
					num24 -= 180.0;
				}
				double num25 = num24 * Math.PI / 180.0;
				double num26 = 0.0 - Math.Sin(num25);
				double num27 = Math.Cos(num25);
				double num28 = Math.Max(0.7 * num, 0.5 * body.ProfileDepthMm * CS_0024_003C_003E8__locals79.k) + 0.55 * num22 + 0.6 * num;
				string text = valueOrDefault switch
				{
					3 => string.IsNullOrWhiteSpace(body.ProfileName) ? body.Mark : body.ProfileName, 
					2 => (!string.IsNullOrWhiteSpace(body.ProfileName)) ? (body.Mark + " (" + body.ProfileName + ")") : body.Mark, 
					1 => (!hashSet.Contains(body.MemberId) || string.IsNullOrWhiteSpace(body.ProfileName)) ? body.Mark : (body.Mark + " (" + body.ProfileName + ")"), 
					_ => body.Mark, 
				};
				if (!string.IsNullOrWhiteSpace(text))
				{
					double x2 = val8.X + num26 * num28;
					double y = val8.Y + num27 * num28;
					scene.Texts.Add(new SceneText
					{
						X = x2,
						Y = y,
						Text = text,
						Height = num22 * 0.9,
						omusmaMeFcL = Math.Round(num24, 1),
						Layer = "HT_text",
						Align = "CENTER"
					});
				}
			}
			HashSet<int> hashSet2 = new HashSet<int>();
			if (trussShopDrawingPayload_0?.Nodes != null)
			{
				foreach (TrussNodeData node in trussShopDrawingPayload_0.Nodes)
				{
					if (node.IsSupport)
					{
						hashSet2.Add(node.Id);
					}
				}
			}
			double num29 = 0.5 * (CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MinY + CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MaxY);
			if (CS_0024_003C_003E8__locals79.dLdJBvmRwiK.AllJoints != null)
			{
				foreach (GussetJointDetail allJoint2 in CS_0024_003C_003E8__locals79.dLdJBvmRwiK.AllJoints)
				{
					Point val9 = CS_0024_003C_003E8__locals79.OudJBJ2yIsQ(allJoint2.NodeGlobal.X, allJoint2.NodeGlobal.Y);
					scene.Circles.Add(new SceneCircle
					{
						CX = val9.X,
						CY = val9.Y,
						R = 1.0 * num,
						Layer = "HT_net manh",
						Symbol = true
					});
					if (hashSet2.Contains(allJoint2.NodeId))
					{
						double num30 = 3.2 * num;
						double num31 = 2.4 * num;
						double num32 = val9.Y - 1.5 * num - num30;
						ScenePolyline scenePolyline2 = new ScenePolyline
						{
							kjdsmf7ri0R = true,
							Layer = "HT_net thay",
							Symbol = true
						};
						scenePolyline2.gl8sm2foyLO.Add(new Point(val9.X, val9.Y - 1.5 * num));
						scenePolyline2.gl8sm2foyLO.Add(new Point(val9.X - num31, num32));
						scenePolyline2.gl8sm2foyLO.Add(new Point(val9.X + num31, num32));
						scene.Polys.Add(scenePolyline2);
						scene.Lines.Add(new SceneLine
						{
							X1 = val9.X - num31 - 1.2 * num,
							Y1 = num32,
							X2 = val9.X + num31 + 1.2 * num,
							Y2 = num32,
							Layer = "HT_net manh",
							Symbol = true
						});
					}
					if (valueOrDefault2 != 3)
					{
						double y2 = ((allJoint2.NodeGlobal.Y > num29 + 10.0) ? (val9.Y + 3.8 * num) : (val9.Y - (hashSet2.Contains(allJoint2.NodeId) ? (6.5 * num) : (3.8 * num))));
						bool flag3 = !string.IsNullOrWhiteSpace(allJoint2.PlateMark) && allJoint2.PlateMark != "-";
						string text2;
						if (valueOrDefault2 == 1)
						{
							text2 = (flag3 ? allJoint2.PlateMark : $"J{allJoint2.NodeId}");
						}
						else if (valueOrDefault2 == 2)
						{
							text2 = $"J{allJoint2.NodeId}";
						}
						else
						{
							text2 = ((!flag3) ? $"J{allJoint2.NodeId}" : $"J{allJoint2.NodeId} ({allJoint2.PlateMark})");
						}
						scene.Texts.Add(new SceneText
						{
							X = val9.X,
							Y = y2,
							Text = text2,
							Height = num22 * 0.9,
							Layer = "HT_Name",
							Align = "CENTER"
						});
					}
				}
			}
			List<double> list = ((CS_0024_003C_003E8__locals79.dLdJBvmRwiK.BottomChordStationsMm != null && CS_0024_003C_003E8__locals79.dLdJBvmRwiK.BottomChordStationsMm.Count >= 2) ? CS_0024_003C_003E8__locals79.dLdJBvmRwiK.BottomChordStationsMm : new List<double>
			{
				CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MinX,
				CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MaxX
			});
			double num33 = CS_0024_003C_003E8__locals79.KgkJBBcy9Kv;
			double num34 = num33 - 10.5 * num;
			double num35 = num33 - 17.5 * num;
			for (int num36 = 0; num36 < list.Count - 1; num36++)
			{
				double num37 = list[num36];
				double num38 = list[num36 + 1];
				if (num38 - num37 >= 10.0)
				{
					Point val10 = CS_0024_003C_003E8__locals79.OudJBJ2yIsQ(num37, CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MinY);
					Point val11 = CS_0024_003C_003E8__locals79.OudJBJ2yIsQ(num38, CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MinY);
					scene.Dims.Add(new SceneDimension
					{
						X1 = val10.X,
						Y1 = val10.Y - 2.0 * num,
						X2 = val11.X,
						Y2 = val11.Y - 2.0 * num,
						N0AsmoeEyRh = num34,
						Orientation = "H",
						Layer = "HT_dim",
						XYSsmklBOOc = 1.0 / CS_0024_003C_003E8__locals79.k,
						Text = Math.Round(num38 - num37).ToString("0", CultureInfo.InvariantCulture)
					});
				}
			}
			if (list.Count >= 2)
			{
				double num39 = list[0];
				double num40 = list[list.Count - 1];
				Point val12 = CS_0024_003C_003E8__locals79.OudJBJ2yIsQ(num39, CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MinY);
				Point val13 = CS_0024_003C_003E8__locals79.OudJBJ2yIsQ(num40, CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MinY);
				scene.Dims.Add(new SceneDimension
				{
					X1 = val12.X,
					Y1 = val12.Y - 2.0 * num,
					X2 = val13.X,
					Y2 = val13.Y - 2.0 * num,
					N0AsmoeEyRh = ((list.Count <= 2) ? num34 : num35),
					Orientation = "H",
					Layer = "HT_dim",
					XYSsmklBOOc = 1.0 / CS_0024_003C_003E8__locals79.k,
					Text = Math.Round(num40 - num39).ToString("0", CultureInfo.InvariantCulture)
				});
			}
			if (!(CS_0024_003C_003E8__locals79.dLdJBvmRwiK.HeightMaxMm <= 10.0))
			{
				Point val14 = CS_0024_003C_003E8__locals79.OudJBJ2yIsQ(CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MaxX, CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MinY);
				Point val15 = CS_0024_003C_003E8__locals79.OudJBJ2yIsQ(CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MaxX, CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MaxY);
				scene.Dims.Add(new SceneDimension
				{
					X1 = val14.X + 2.0 * num,
					Y1 = val14.Y,
					X2 = val15.X + 2.0 * num,
					Y2 = val15.Y,
					N0AsmoeEyRh = CS_0024_003C_003E8__locals79.VDyJBbXQRIO + num20 + 11.0 * num,
					Orientation = "V",
					Layer = "HT_dim",
					XYSsmklBOOc = 1.0 / CS_0024_003C_003E8__locals79.k,
					Text = Math.Round(CS_0024_003C_003E8__locals79.dLdJBvmRwiK.HeightMaxMm).ToString("0", CultureInfo.InvariantCulture)
				});
			}
			if (CS_0024_003C_003E8__locals79.dLdJBvmRwiK.AllJoints != null && CS_0024_003C_003E8__locals79.dLdJBvmRwiK.AllJoints.Count >= 2)
			{
				List<GussetJointDetail> list2 = (from j in CS_0024_003C_003E8__locals79.dLdJBvmRwiK.AllJoints
					where Math.Abs(j.NodeGlobal.X - CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MinX) <= 50.0
					orderby j.NodeGlobal.Y
					select j).ToList();
				if (list2.Count >= 2)
				{
					double y3 = list2.First().NodeGlobal.Y;
					double y4 = list2.Last().NodeGlobal.Y;
					if (y4 - y3 > 50.0 && Math.Abs(y4 - y3 - CS_0024_003C_003E8__locals79.dLdJBvmRwiK.HeightMaxMm) > 20.0)
					{
						Point val16 = CS_0024_003C_003E8__locals79.OudJBJ2yIsQ(CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MinX, y3);
						Point val17 = CS_0024_003C_003E8__locals79.OudJBJ2yIsQ(CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MinX, y4);
						scene.Dims.Add(new SceneDimension
						{
							X1 = val16.X - 2.0 * num,
							Y1 = val16.Y,
							X2 = val17.X - 2.0 * num,
							Y2 = val17.Y,
							N0AsmoeEyRh = CS_0024_003C_003E8__locals79.VDyJBbXQRIO - 11.0 * num,
							Orientation = "V",
							Layer = "HT_dim",
							XYSsmklBOOc = 1.0 / CS_0024_003C_003E8__locals79.k,
							Text = Math.Round(y4 - y3).ToString("0", CultureInfo.InvariantCulture)
						});
					}
				}
			}
			double num41 = ((list.Count <= 2) ? num34 : num35) - 6.0 * num;
			string text3 = (string.IsNullOrWhiteSpace(trussShopDrawingPayload_0?.TrussName) ? "MẶT ĐỨNG TỔNG THỂ KHUNG DÀN THÉP" : ("MẶT ĐỨNG TỔNG THỂ KHUNG DÀN " + trussShopDrawingPayload_0.TrussName.ToUpperInvariant()));
			scene.Texts.Add(new SceneText
			{
				X = CS_0024_003C_003E8__locals79.VDyJBbXQRIO + 0.5 * num20,
				Y = num41,
				Text = string.Format(CultureInfo.InvariantCulture, "{0}   TL 1:{1}", text3, num19),
				Height = height,
				Layer = "HT_Name",
				Align = "CENTER",
				Underline = true
			});
			Rect val18 = new Rect(CS_0024_003C_003E8__locals79.VDyJBbXQRIO - 15.0 * num, num41 - 2.0 * num, num20 + 30.0 * num, CS_0024_003C_003E8__locals79.KgkJBBcy9Kv + num21 + 8.0 * num - (num41 - 2.0 * num));
			DrawingViewDef uJWT3XIls = new DrawingViewDef
			{
				Name = text3,
				Kind = DrawingViewKind.Front,
				Scale = num19,
				IsSection = false,
				ShowDims = true,
				ShowTags = true,
				ShowHidden = false
			};
			drawingSheetPage.Placements.Add(new SheetViewPlacement
			{
				JiVT3QQGQI8 = 0,
				lfqT36P49bV = "__ELEV__",
				lBET3rWG4Ne = false,
				uJWT3XIls78 = uJWT3XIls,
				SufT30BaJOO = CS_0024_003C_003E8__locals79.VDyJBbXQRIO,
				ugcT32IDRCI = CS_0024_003C_003E8__locals79.KgkJBBcy9Kv,
				K = CS_0024_003C_003E8__locals79.k,
				XBKT3fr89jI = CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MinX,
				hwsT3ID7vAx = CS_0024_003C_003E8__locals79.dLdJBvmRwiK.MinY,
				Width = num14,
				Height = num15,
				x5IT3yhYw7K = val18
			});
			drawingSheetPage.ViewNames.Add(text3);
			Rect item4 = val18;
			if (G2rl3jWrGR0(trussShopDrawingPayload_0, "__ELEV__", "V|" + text3, out var point_3))
			{
				XpGl3m8l1ko(drawingSheetPage, count17, count18, count19, count20, count21, count22, count23, count24, point_3.X * num, point_3.Y * num);
				item4.Offset(point_3.X * num, point_3.Y * num);
			}
			list_0.Add(item4);
			return drawingSheetPage;
		}
		return drawingSheetPage;
	}

	private static Rect XqGl3cOGkUg(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, TrussShopDrawingData trussShopDrawingData_0, TrussShopDrawingPayload trussShopDrawingPayload_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c75: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		double num = double_2 - double_0;
		double num2 = double_3 - double_1;
		if (!(num >= 40.0 * double_4) || !(num2 >= 25.0 * double_4))
		{
			return Rect.Empty;
		}
		GussetJointConfig cxqapSl3fEgs2y81ec5k_ = new GussetJointConfig
		{
			PlateThickness = ((trussShopDrawingPayload_0.GussetPlateThickness <= 0.0) ? 10.0 : trussShopDrawingPayload_0.GussetPlateThickness),
			MemberClearanceGap = ((trussShopDrawingPayload_0.GussetMemberClearanceGap <= 0.0) ? 40.0 : trussShopDrawingPayload_0.GussetMemberClearanceGap),
			EdgeClearanceGap = ((trussShopDrawingPayload_0.GussetEdgeClearanceGap <= 0.0) ? 20.0 : trussShopDrawingPayload_0.GussetEdgeClearanceGap),
			DefaultLapLength = ((trussShopDrawingPayload_0.GussetLapLength <= 0.0) ? 150.0 : trussShopDrawingPayload_0.GussetLapLength),
			LayoutMode = (trussShopDrawingPayload_0.GussetLayoutMode ?? "Đa giác tự động (Convex Polygon)"),
			ChordAttachment = trussShopDrawingPayload_0.GussetChordAttachment,
			EdgeProtrusionTopChord = trussShopDrawingPayload_0.GussetEdgeProtrusionTop,
			EdgeProtrusionBottomChord = trussShopDrawingPayload_0.GussetEdgeProtrusionBottom
		};
		List<PartSolid> list = GussetConnectionModelBuilder.t08lmgckND4(trussShopDrawingPayload_0.Nodes, trussShopDrawingPayload_0.Members, trussShopDrawingPayload_0.JointsCache, (trussShopDrawingPayload_0.GussetMemberClearanceGap <= 0.0) ? 40.0 : trussShopDrawingPayload_0.GussetMemberClearanceGap, trussShopDrawingPayload_0.MemberExtensionMm, cxqapSl3fEgs2y81ec5k_);
		if (list != null && list.Count != 0)
		{
			foreach (PartSolid item in list)
			{
				for (int i = 0; i < item.Faces.Count; i++)
				{
					SolidFace solidFace2 = item.Faces[i];
					List<V3> list2 = new List<V3>(solidFace2.Vertices.Count);
					for (int j = 0; j < solidFace2.Vertices.Count; j++)
					{
						V3 v = solidFace2.Vertices[j];
						list2.Add(new V3(v.X, v.Y * 2.0, v.Z));
					}
					item.Faces[i] = new SolidFace(list2);
				}
			}
			ViewProjectionFrame dtZql0TDrji3ljh9Mvi5_ = ViewProjectionFrame.RI3TD0Xx5id(-58.0, 24.0);
			List<DrawingSegment> list3 = SolidEdgeProjector.NIOTDqZc1Xj(list, dtZql0TDrji3ljh9Mvi5_, null);
			if (list3 != null && list3.Count != 0)
			{
				double num3 = double.MaxValue;
				double num4 = double.MaxValue;
				double num5 = double.MinValue;
				double num6 = double.MinValue;
				foreach (DrawingSegment item2 in list3)
				{
					if (!item2.Hidden)
					{
						if (!(item2.A.X >= num3))
						{
							num3 = item2.A.X;
						}
						if (!(item2.A.Y >= num4))
						{
							num4 = item2.A.Y;
						}
						if (!(item2.A.X <= num5))
						{
							num5 = item2.A.X;
						}
						if (!(item2.A.Y <= num6))
						{
							num6 = item2.A.Y;
						}
						if (!(item2.B.X >= num3))
						{
							num3 = item2.B.X;
						}
						if (!(item2.B.Y >= num4))
						{
							num4 = item2.B.Y;
						}
						if (!(item2.B.X <= num5))
						{
							num5 = item2.B.X;
						}
						if (item2.B.Y > num6)
						{
							num6 = item2.B.Y;
						}
					}
				}
				double num7 = Math.Max(100.0, num5 - num3);
				double num8 = Math.Max(100.0, num6 - num4);
				double num9 = 6.0 * double_4;
				double num10 = 10.0 * double_4;
				double num11 = 4.0 * double_4;
				double num12 = Math.Max(30.0 * double_4, num - 2.0 * num9);
				double num13 = Math.Max(20.0 * double_4, num2 - num10 - num11);
				double valueOrDefault = (trussShopDrawingPayload_0?.Options?.Iso3DScale).GetValueOrDefault();
				double num14 = ((valueOrDefault <= 0.5) ? Math.Min(num12 / num7, num13 / num8) : (double_4 / valueOrDefault));
				double num15 = num7 * num14;
				double num16 = num8 * num14;
				double num17 = double_0 + num9 + 0.5 * (num12 - num15);
				double num18 = double_1 + num10 + 0.35 * (num13 - num16);
				int count = x5AtIPT3SQekUNVf6eF3_0.Scene.Lines.Count;
				int count2 = x5AtIPT3SQekUNVf6eF3_0.Scene.Polys.Count;
				int count3 = x5AtIPT3SQekUNVf6eF3_0.Scene.Circles.Count;
				int count4 = x5AtIPT3SQekUNVf6eF3_0.Scene.Texts.Count;
				int count5 = x5AtIPT3SQekUNVf6eF3_0.Scene.Leaders.Count;
				int count6 = x5AtIPT3SQekUNVf6eF3_0.Scene.Dims.Count;
				int count7 = x5AtIPT3SQekUNVf6eF3_0.Annotations.Count;
				int count8 = x5AtIPT3SQekUNVf6eF3_0.Placements.Count;
				DrawingScene scene = x5AtIPT3SQekUNVf6eF3_0.Scene;
				foreach (DrawingSegment item3 in list3)
				{
					if (!item3.Hidden)
					{
						double num19 = num17 + (item3.A.X - num3) * num14;
						double num20 = num18 + (item3.A.Y - num4) * num14;
						double num21 = num17 + (item3.B.X - num3) * num14;
						double num22 = num18 + (item3.B.Y - num4) * num14;
						if (Math.Abs(num21 - num19) >= 0.0001 || !(Math.Abs(num22 - num20) < 0.0001))
						{
							scene.Lines.Add(new SceneLine
							{
								X1 = num19,
								Y1 = num20,
								X2 = num21,
								Y2 = num22,
								Layer = ((item3.Kind != PartKind.Plate) ? "HT_net thay" : "HT_net manh")
							});
						}
					}
				}
				if (trussShopDrawingData_0.AllJoints != null && trussShopDrawingData_0.AllJoints.Count > 0)
				{
					List<GussetJointDetail> list4 = new List<GussetJointDetail>();
					GussetJointDetail gussetJointDetail = trussShopDrawingData_0.AllJoints.OrderBy((GussetJointDetail gussetJointDetail2) => gussetJointDetail2.NodeGlobal.X).FirstOrDefault();
					GussetJointDetail ec7JBQ7L4rt = trussShopDrawingData_0.AllJoints.OrderByDescending((GussetJointDetail gussetJointDetail2) => gussetJointDetail2.NodeGlobal.X).FirstOrDefault();
					GussetJointDetail JqdJBwMUTB4 = trussShopDrawingData_0.AllJoints.OrderByDescending((GussetJointDetail gussetJointDetail2) => gussetJointDetail2.NodeGlobal.Y).FirstOrDefault();
					if (gussetJointDetail != null)
					{
						list4.Add(gussetJointDetail);
					}
					if (JqdJBwMUTB4 != null && !list4.Any((GussetJointDetail gussetJointDetail2) => gussetJointDetail2.NodeId == JqdJBwMUTB4.NodeId))
					{
						list4.Add(JqdJBwMUTB4);
					}
					if (ec7JBQ7L4rt != null && !list4.Any((GussetJointDetail gussetJointDetail2) => gussetJointDetail2.NodeId == ec7JBQ7L4rt.NodeId))
					{
						list4.Add(ec7JBQ7L4rt);
					}
					double height = Math.Max(1.5, double_5 * 0.85) * double_4;
					foreach (GussetJointDetail item4 in list4)
					{
						V2 v2 = dtZql0TDrji3ljh9Mvi5_.Project(new V3(item4.NodeGlobal.X, 0.0, item4.NodeGlobal.Y));
						double x = num17 + (v2.X - num3) * num14;
						double num23 = num18 + (v2.Y - num4) * num14;
						bool flag = item4.NodeGlobal.Y > 0.5 * (trussShopDrawingData_0.MinY + trussShopDrawingData_0.MaxY);
						string text = ((!string.IsNullOrWhiteSpace(item4.PlateMark) && item4.PlateMark != "-") ? $"J{item4.NodeId} ({item4.PlateMark})" : $"J{item4.NodeId}");
						scene.Texts.Add(new SceneText
						{
							X = x,
							Y = (flag ? (num23 + 2.8 * double_4) : (num23 - 3.6 * double_4)),
							Text = text,
							Height = height,
							Layer = "HT_text",
							Align = "CENTER"
						});
					}
				}
				string text2 = "PHỐI CẢNH 3D TRỤC ĐO KHUNG DÀN THÉP";
				string text3 = ((valueOrDefault <= 0.5) ? text2 : string.Format(CultureInfo.InvariantCulture, "{0}   TL 1:{1:0}", text2, valueOrDefault));
				double num24 = num18 - 5.5 * double_4;
				scene.Texts.Add(new SceneText
				{
					X = num17 + 0.5 * num15,
					Y = num24,
					Text = text3,
					Height = double_6 * 0.92 * double_4,
					Layer = "HT_Name",
					Align = "CENTER",
					Underline = true
				});
				Rect val = new Rect(num17 - 2.0 * double_4, num24 - 1.5 * double_4, num15 + 4.0 * double_4, num18 + num16 + 3.0 * double_4 - (num24 - 1.5 * double_4));
				x5AtIPT3SQekUNVf6eF3_0.Placements.Add(new SheetViewPlacement
				{
					JiVT3QQGQI8 = 1,
					lfqT36P49bV = "__ISO3D__",
					lBET3rWG4Ne = false,
					uJWT3XIls78 = new DrawingViewDef
					{
						Name = text2,
						Kind = DrawingViewKind.Iso,
						ShowDims = false,
						ShowTags = false,
						ShowHidden = false
					},
					SufT30BaJOO = num17,
					ugcT32IDRCI = num18,
					K = num14,
					XBKT3fr89jI = num3,
					hwsT3ID7vAx = num4,
					Width = num7,
					Height = num8,
					x5IT3yhYw7K = val
				});
				x5AtIPT3SQekUNVf6eF3_0.ViewNames.Add(text2);
				Rect result = val;
				if (G2rl3jWrGR0(trussShopDrawingPayload_0, "__ISO3D__", "V|" + text2, out var point_))
				{
					XpGl3m8l1ko(x5AtIPT3SQekUNVf6eF3_0, count, count2, count3, count4, count5, count6, count7, count8, point_.X * double_4, point_.Y * double_4);
					result.Offset(point_.X * double_4, point_.Y * double_4);
				}
				return result;
			}
			return Rect.Empty;
		}
		return Rect.Empty;
	}

	private static ConnectionBomResult yxZl3T65d8F(TrussShopDrawingData trussShopDrawingData_0, TrussShopDrawingPayload trussShopDrawingPayload_0)
	{
		ConnectionBomResult connectionBomResult = new ConnectionBomResult();
		if (trussShopDrawingData_0 != null && trussShopDrawingData_0.Marks != null)
		{
			Dictionary<int, TrussMemberData> dictionary = ((trussShopDrawingPayload_0?.Members != null) ? trussShopDrawingPayload_0.Members.ToDictionary((TrussMemberData m) => m.Id) : new Dictionary<int, TrussMemberData>());
			{
				foreach (TrussMemberMark mark in trussShopDrawingData_0.Marks)
				{
					TrussMemberData value = null;
					if (mark.MemberIds != null && mark.MemberIds.Count > 0)
					{
						dictionary.TryGetValue(mark.MemberIds[0], out value);
					}
					SteelProfile steelProfile = value?.Profile;
					string text = gY3l3ZPefGs(steelProfile?.Category);
					double num = (steelProfile?.Height ?? 80.0) / 1000.0;
					double num2 = (steelProfile?.Width ?? 80.0) / 1000.0;
					double num3 = mark.CutLengthMm / 1000.0;
					double num4 = Math.Round(((!(text == "2L")) ? (2.0 * (num + num2)) : (4.0 * (num + num2))) * num3 * (double)mark.Quantity, 3);
					connectionBomResult.Rows.Add(new ConnectionBomRow
					{
						RowKind = PartKind.Member,
						MemberProfile = GussetConnectionModelBuilder.maNlm4gjfjA(steelProfile?.Category),
						Mark = mark.Mark,
						Spec = ((!string.IsNullOrWhiteSpace(mark.ProfileName)) ? mark.ProfileName : "2L"),
						SizeText = string.Format(CultureInfo.InvariantCulture, "L = {0:0}", Math.Round(mark.CutLengthMm)),
						QuantityText = mark.Quantity.ToString(CultureInfo.InvariantCulture),
						Material = "CCT34",
						UnitWeightText = string.Format(CultureInfo.InvariantCulture, "{0:0.00}", mark.UnitWeightKg),
						TotalWeightText = string.Format(CultureInfo.InvariantCulture, "{0:0.00}", mark.TotalWeightKg),
						PaintAreaText = string.Format(CultureInfo.InvariantCulture, "{0:0.000}", num4)
					});
					connectionBomResult.TotalConnectionWeightKg += mark.TotalWeightKg;
					connectionBomResult.TotalConnectionPaintM2 += num4;
					connectionBomResult.TotalAllWeightKg += mark.TotalWeightKg;
					connectionBomResult.TotalAllPaintM2 += num4;
				}
				return connectionBomResult;
			}
		}
		return connectionBomResult;
	}

	private static ConnectionBomResult UY1l33DyyeD(TrussShopDrawingData trussShopDrawingData_0, object object_1)
	{
		ConnectionBomResult connectionBomResult = new ConnectionBomResult();
		if (trussShopDrawingData_0 == null)
		{
			return connectionBomResult;
		}
		if (trussShopDrawingData_0.PlateBom != null)
		{
			foreach (TrussPlateBomItem item in trussShopDrawingData_0.PlateBom)
			{
				double num = 2.0 * (item.AreaCm2 / 10000.0);
				double num2 = item.WeightKg * (double)item.Quantity;
				double num3 = Math.Round(num * (double)item.Quantity, 3);
				connectionBomResult.Rows.Add(new ConnectionBomRow
				{
					RowKind = PartKind.Plate,
					Mark = item.PlateMark,
					Spec = string.Format(CultureInfo.InvariantCulture, "PL{0:0}", item.ThicknessMm),
					SizeText = string.Format(CultureInfo.InvariantCulture, "{0:0} x {1:0}", Math.Round(item.WidthMm), Math.Round(item.HeightMm)),
					QuantityText = item.Quantity.ToString(CultureInfo.InvariantCulture),
					Material = "CCT34",
					UnitWeightText = string.Format(CultureInfo.InvariantCulture, "{0:0.00}", item.WeightKg),
					TotalWeightText = string.Format(CultureInfo.InvariantCulture, "{0:0.00}", num2),
					PaintAreaText = string.Format(CultureInfo.InvariantCulture, "{0:0.000}", num3)
				});
				connectionBomResult.TotalConnectionWeightKg += num2;
				connectionBomResult.TotalConnectionPaintM2 += num3;
				connectionBomResult.TotalAllWeightKg += num2;
				connectionBomResult.TotalAllPaintM2 += num3;
			}
		}
		if (trussShopDrawingData_0.AllJoints != null && trussShopDrawingData_0.AllJoints.Count > 0)
		{
			double num4 = 0.0;
			int num5 = 0;
			foreach (GussetJointDetail allJoint in trussShopDrawingData_0.AllJoints)
			{
				if (allJoint.Stubs == null)
				{
					continue;
				}
				foreach (GussetMemberStub stub in allJoint.Stubs)
				{
					double num6;
					if (stub.WeldContactLengthMm <= 10.0)
					{
						num6 = ((stub.LapLengthMm <= 10.0) ? 120.0 : stub.LapLengthMm);
					}
					else
					{
						num6 = stub.WeldContactLengthMm;
					}
					int num7 = ((stub.ProfileCategory == null || stub.ProfileCategory.IndexOf("DOUBLE", StringComparison.OrdinalIgnoreCase) < 0) ? 2 : 4);
					num4 += num6 * (double)num7;
					num5 += num7;
				}
			}
			if (num4 > 10.0)
			{
				double num8 = 18.0 * num4 * 7.85E-06;
				connectionBomResult.Rows.Add(new ConnectionBomRow
				{
					RowKind = PartKind.Weld,
					Mark = "Hàn hf=6",
					Spec = "Hàn góc z=6",
					SizeText = string.Format(CultureInfo.InvariantCulture, "ΣL = {0:0.0} m", num4 / 1000.0),
					QuantityText = num5.ToString(CultureInfo.InvariantCulture),
					Material = "E42",
					UnitWeightText = "-",
					TotalWeightText = string.Format(CultureInfo.InvariantCulture, "{0:0.00}", num8),
					PaintAreaText = "-"
				});
				connectionBomResult.TotalConnectionWeightKg += num8;
				connectionBomResult.TotalAllWeightKg += num8;
			}
		}
		return connectionBomResult;
	}

	private static string gY3l3ZPefGs(string? category)
	{
		if (string.IsNullOrWhiteSpace(category))
		{
			return "2L";
		}
		switch (category.Trim().ToUpperInvariant())
		{
		default:
			return "2L";
		case "H_BEAM":
		case "I_BEAM":
			return "I";
		case "L_ANGLE":
			return "L";
		case "C_CHANNEL":
			return "C";
		case "BOX_RECT":
			return "BOX";
		case "PIPE_ROUND":
			return "PIPE";
		case "LL_DOUBLE_ANGLE":
			return "2L";
		}
	}

	internal static bool v70PxMQBoOR6wgPAAv7Q()
	{
		return fwgDGqQB4eOPrr3XAqeK == null;
	}
}
