using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using HtStructural.Addin.Features.Modeling.Truss.Models;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public sealed class TrussShopDrawingDataBuilder
{
	private sealed class k5e3GdJv9a7PRN9Qy1fk
	{
		public List<TrussMemberData> Members = new List<TrussMemberData>();

		public double LengthMm;

		internal static object k8alnD2zJuqhOGm10Csc;

		internal static bool fuh8yY2zDwfpBBjB9vNn()
		{
			return k8alnD2zJuqhOGm10Csc == null;
		}
	}

	internal static object hjL6UeQvgLy36iX4UXcu;

	public TrussShopDrawingData UjDlmVJkEva(TrussShopDrawingPayload trussShopDrawingPayload_0)
	{
		TrussShopDrawingData trussShopDrawingData = new TrussShopDrawingData();
		if (trussShopDrawingPayload_0 == null || trussShopDrawingPayload_0.Nodes == null || trussShopDrawingPayload_0.Members == null || trussShopDrawingPayload_0.Nodes.Count == 0 || trussShopDrawingPayload_0.Members.Count == 0)
		{
			trussShopDrawingData.Warnings.Add("Không có hình học dàn để dựng bản vẽ.");
			return trussShopDrawingData;
		}
		TrussShopDrawingOptions trussShopDrawingOptions = trussShopDrawingPayload_0.Options ?? new TrussShopDrawingOptions();
		trussShopDrawingData.TrussName = trussShopDrawingPayload_0.TrussName;
		trussShopDrawingData.MemberExtensionMm = trussShopDrawingPayload_0.MemberExtensionMm;
		Dictionary<int, TrussMemberData> dictionary = trussShopDrawingPayload_0.Members.ToDictionary((TrussMemberData m) => m.Id);
		Dictionary<int, TrussNodeData> dictionary_ = trussShopDrawingPayload_0.Nodes.ToDictionary((TrussNodeData n) => n.Id);
		trussShopDrawingData.Bodies = TrussMemberBodyBuilder.mw8lxOcwSut(trussShopDrawingPayload_0.Members, trussShopDrawingPayload_0.Nodes, trussShopDrawingPayload_0.GussetMemberClearanceGap, trussShopDrawingPayload_0.MemberExtensionMm);
		if (trussShopDrawingData.Bodies.Count != 0)
		{
			trussShopDrawingData.Marks = TrussMarkHelper.FqxlxkAxXgN(trussShopDrawingData.Bodies, dictionary, trussShopDrawingPayload_0.Members, trussShopDrawingPayload_0.Nodes, trussShopDrawingOptions, out var dictionary_2);
			foreach (TrussMemberBody body in trussShopDrawingData.Bodies)
			{
				body.Mark = ((!dictionary_2.TryGetValue(body.MemberId, out var value)) ? "?" : value);
			}
			if (trussShopDrawingOptions.MergeCollinearChordRuns)
			{
				GGNlmsgN5Tl(trussShopDrawingData, trussShopDrawingPayload_0, dictionary_, dictionary_2);
			}
			trussShopDrawingData.AllJoints = hTnlmeT338N(trussShopDrawingPayload_0, dictionary_2, trussShopDrawingData.Warnings);
			trussShopDrawingData.Joints = ((!trussShopDrawingOptions.MergeIdenticalJoints) ? trussShopDrawingData.AllJoints.ToList() : KT8lmj0nSVT(trussShopDrawingData.AllJoints));
			double u61JvchbWx6 = ((trussShopDrawingPayload_0.Nodes.Count <= 0) ? 0.0 : (0.5 * (trussShopDrawingPayload_0.Nodes.Min((TrussNodeData n) => n.Y) + trussShopDrawingPayload_0.Nodes.Max((TrussNodeData n) => n.Y))));
			List<GussetJointDetail> list = (from d in trussShopDrawingData.Joints
				orderby (d.NodeGlobal.Y > u61JvchbWx6 + 10.0) ? 1 : 0, Math.Round(d.NodeGlobal.X, 1), Math.Round(d.NodeGlobal.Y, 1)
				select d).ToList();
			for (int num = 0; num < list.Count; num++)
			{
				list[num].PlateMark = "BM" + (num + 1);
			}
			trussShopDrawingData.Joints = list;
			Dictionary<string, string> dictionary2 = trussShopDrawingData.Joints.ToDictionary((GussetJointDetail d) => d.Signature, (GussetJointDetail d) => d.PlateMark, StringComparer.Ordinal);
			foreach (GussetJointDetail AyVJv3iFbPq in trussShopDrawingData.AllJoints)
			{
				if (!string.IsNullOrEmpty(AyVJv3iFbPq.PlateMark))
				{
					continue;
				}
				GussetJointDetail gussetJointDetail2;
				object obj;
				if (!dictionary2.TryGetValue(AyVJv3iFbPq.Signature, out var value2))
				{
					GussetJointDetail gussetJointDetail = trussShopDrawingData.Joints.FirstOrDefault((GussetJointDetail d) => d.MirrorOfKeys.Contains(AyVJv3iFbPq.NodeKey));
					gussetJointDetail2 = AyVJv3iFbPq;
					if (gussetJointDetail == null)
					{
						obj = null;
					}
					else
					{
						obj = gussetJointDetail.PlateMark;
						if (obj != null)
						{
							goto IL_04ef;
						}
					}
					obj = "-";
					goto IL_04ef;
				}
				AyVJv3iFbPq.PlateMark = value2;
				continue;
				IL_04ef:
				gussetJointDetail2.PlateMark = (string)obj;
			}
			trussShopDrawingData.Bom = WuhlmNYdexa(trussShopDrawingData.Marks, dictionary, trussShopDrawingData.Bodies);
			trussShopDrawingData.PlateBom = GiAlmc44CMZ(trussShopDrawingData.Joints);
			trussShopDrawingData.TotalSteelWeightKg = trussShopDrawingData.Marks.Sum((TrussMemberMark m) => m.TotalWeightKg);
			trussShopDrawingData.TotalPlateWeightKg = trussShopDrawingData.PlateBom.Sum((TrussPlateBomItem r) => r.WeightKg * (double)r.Quantity);
			trussShopDrawingData.MinX = trussShopDrawingPayload_0.Nodes.Min((TrussNodeData n) => n.X);
			trussShopDrawingData.MaxX = trussShopDrawingPayload_0.Nodes.Max((TrussNodeData n) => n.X);
			trussShopDrawingData.MinY = trussShopDrawingPayload_0.Nodes.Min((TrussNodeData n) => n.Y);
			trussShopDrawingData.MaxY = trussShopDrawingPayload_0.Nodes.Max((TrussNodeData n) => n.Y);
			trussShopDrawingData.SpanMm = trussShopDrawingData.MaxX - trussShopDrawingData.MinX;
			trussShopDrawingData.HeightMaxMm = trussShopDrawingData.MaxY - trussShopDrawingData.MinY;
			trussShopDrawingData.BottomChordStationsMm = w76lmnmwH0Z(trussShopDrawingPayload_0.Nodes, (TrussNodeData n) => n.Role == TrussNodeRole.BottomChord || n.Role == TrussNodeRole.BottomOverhang);
			trussShopDrawingData.TopChordStationsMm = w76lmnmwH0Z(trussShopDrawingPayload_0.Nodes, (TrussNodeData n) => n.Role == TrussNodeRole.TopChord || n.Role == TrussNodeRole.TopOverhang);
			trussShopDrawingData.HeightStationsMm = (from v in trussShopDrawingPayload_0.Nodes.Select((TrussNodeData n) => Math.Round(n.Y, 1)).Distinct()
				orderby v
				select v).ToList();
			return trussShopDrawingData;
		}
		trussShopDrawingData.Warnings.Add("Không dựng được thân thanh nào (thanh suy biến?).");
		return trussShopDrawingData;
	}

	private static List<double> w76lmnmwH0Z(List<TrussNodeData> list_0, Func<TrussNodeData, bool> func_0)
	{
		return (from v in (from n in list_0.Where(func_0)
				select Math.Round(n.X, 1)).Distinct()
			orderby v
			select v).ToList();
	}

	private void GGNlmsgN5Tl(TrussShopDrawingData trussShopDrawingData_0, TrussShopDrawingPayload trussShopDrawingPayload_0, Dictionary<int, TrussNodeData> dictionary_0, Dictionary<int, string> dictionary_1)
	{
		TrussMemberType[] kEFJvRRWwRt = new TrussMemberType[2]
		{
			TrussMemberType.TopChord,
			TrussMemberType.BottomChord
		};
		List<TrussMemberMark> list = trussShopDrawingData_0.Marks.Where((TrussMemberMark m) => !Enumerable.Contains(kEFJvRRWwRt, m.Type)).ToList();
		TrussMemberType[] array = kEFJvRRWwRt;
		foreach (TrussMemberType hjCJvva1Vw4 in array)
		{
			List<TrussMemberData> list2 = trussShopDrawingPayload_0.Members.Where((TrussMemberData m) => m.Type == hjCJvva1Vw4).ToList();
			if (list2.Count == 0)
			{
				continue;
			}
			List<k5e3GdJv9a7PRN9Qy1fk> list3 = obQlmHTHabH(list2, dictionary_0);
			Dictionary<string, TrussMemberMark> dictionary = new Dictionary<string, TrussMemberMark>(StringComparer.Ordinal);
			foreach (k5e3GdJv9a7PRN9Qy1fk item in list3)
			{
				TrussMemberData trussMemberData = item.Members[0];
				SteelProfile profile = trussMemberData.Profile;
				object obj;
				if (profile != null)
				{
					obj = profile.Name;
					if (obj != null)
					{
						goto IL_00e9;
					}
				}
				else
				{
					obj = null;
				}
				obj = "(chưa gán)";
				goto IL_00e9;
				IL_00e9:
				string text = (string)obj;
				double num2 = trussMemberData.Profile?.WeightKgM ?? 0.0;
				double num3 = item.LengthMm + trussShopDrawingPayload_0.MemberExtensionMm;
				string text2 = string.Format(CultureInfo.InvariantCulture, "{0}|{1}|L{2:F0}", hjCJvva1Vw4, text, Math.Round(num3));
				if (!dictionary.TryGetValue(text2, out var value))
				{
					double num4 = num3 / 1000.0 * num2;
					double firstAppearXMm = item.Members.Min((TrussMemberData m) =>
					{
						double val = ((!dictionary_0.ContainsKey(m.StartNodeId)) ? 0.0 : dictionary_0[m.StartNodeId].X);
						double val2 = (dictionary_0.ContainsKey(m.EndNodeId) ? dictionary_0[m.EndNodeId].X : 0.0);
						return Math.Min(val, val2);
					});
					value = (dictionary[text2] = new TrussMemberMark
					{
						Type = hjCJvva1Vw4,
						ProfileName = text,
						CutLengthMm = num3,
						CutLengthMinMm = num3,
						CutLengthMaxMm = num3,
						AngleStartDeg = 0.0,
						AngleEndDeg = 0.0,
						Quantity = 1,
						UnitWeightKg = num4,
						TotalWeightKg = num4,
						MemberIds = item.Members.Select((TrussMemberData m) => m.Id).ToList(),
						FirstAppearXMm = firstAppearXMm,
						GroupKey = text2,
						IsMergedChordRun = true,
						SegmentsPerRun = item.Members.Count
					});
				}
				else
				{
					value.Quantity++;
					value.SegmentsPerRun = Math.Max(value.SegmentsPerRun, item.Members.Count);
					value.MemberIds.AddRange(item.Members.Select((TrussMemberData m) => m.Id));
					value.TotalWeightKg = value.UnitWeightKg * (double)value.Quantity;
				}
			}
			list.AddRange(dictionary.Values);
		}
		List<TrussMemberMark> list4 = (from m in list
			orderby oMhlmiDfgEB(m.Type), Math.Round(m.FirstAppearXMm / 10.0), m.CutLengthMm
			select m).ThenBy((TrussMemberMark m) => m.ProfileName, StringComparer.Ordinal).ThenBy((TrussMemberMark m) => m.AngleStartDeg).ThenBy((TrussMemberMark m) => m.AngleEndDeg)
			.ToList();
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		foreach (TrussMemberMark item2 in list4)
		{
			string text3 = TrussMarkHelper.gYulxE57WLo(item2.Type);
			item2.Mark = text3 + (dictionary2[text3] = ((!dictionary2.ContainsKey(text3)) ? 1 : (dictionary2[text3] + 1)));
			foreach (int memberId in item2.MemberIds)
			{
				dictionary_1[memberId] = item2.Mark;
			}
		}
		trussShopDrawingData_0.Marks = list4;
		foreach (TrussMemberBody body in trussShopDrawingData_0.Bodies)
		{
			body.Mark = ((!dictionary_1.TryGetValue(body.MemberId, out var value2)) ? body.Mark : value2);
		}
	}

	private List<k5e3GdJv9a7PRN9Qy1fk> obQlmHTHabH(List<TrussMemberData> list_0, Dictionary<int, TrussNodeData> dictionary_0)
	{
		List<k5e3GdJv9a7PRN9Qy1fk> list = new List<k5e3GdJv9a7PRN9Qy1fk>();
		List<TrussMemberData> list2 = (from m in new List<TrussMemberData>(list_0)
			where dictionary_0.ContainsKey(m.StartNodeId) && dictionary_0.ContainsKey(m.EndNodeId)
			orderby (dictionary_0[m.StartNodeId].X + dictionary_0[m.EndNodeId].X) / 2.0
			select m).ToList();
		k5e3GdJv9a7PRN9Qy1fk k5e3GdJv9a7PRN9Qy1fk2 = null;
		TrussMemberData trussMemberData = null;
		foreach (TrussMemberData item in list2)
		{
			TrussNodeData trussNodeData = dictionary_0[item.StartNodeId];
			TrussNodeData trussNodeData2 = dictionary_0[item.EndNodeId];
			double num = Math.Sqrt((trussNodeData2.X - trussNodeData.X) * (trussNodeData2.X - trussNodeData.X) + (trussNodeData2.Y - trussNodeData.Y) * (trussNodeData2.Y - trussNodeData.Y));
			if (k5e3GdJv9a7PRN9Qy1fk2 == null || trussMemberData == null || !FChlmU4iiSM(trussMemberData, item) || !q6slmL98jbH(trussMemberData, item) || !lrxlmCCkEIY(trussMemberData, item, dictionary_0))
			{
				k5e3GdJv9a7PRN9Qy1fk2 = new k5e3GdJv9a7PRN9Qy1fk();
				list.Add(k5e3GdJv9a7PRN9Qy1fk2);
			}
			k5e3GdJv9a7PRN9Qy1fk2.Members.Add(item);
			k5e3GdJv9a7PRN9Qy1fk2.LengthMm += num;
			trussMemberData = item;
		}
		return list;
	}

	private static bool FChlmU4iiSM(TrussMemberData trussMemberData_0, TrussMemberData trussMemberData_1)
	{
		if (trussMemberData_0.StartNodeId == trussMemberData_1.StartNodeId || trussMemberData_0.StartNodeId == trussMemberData_1.EndNodeId || trussMemberData_0.EndNodeId == trussMemberData_1.StartNodeId)
		{
			return true;
		}
		return trussMemberData_0.EndNodeId == trussMemberData_1.EndNodeId;
	}

	private static bool q6slmL98jbH(TrussMemberData trussMemberData_0, TrussMemberData trussMemberData_1)
	{
		SteelProfile profile = trussMemberData_0.Profile;
		object obj;
		if (profile == null)
		{
			obj = null;
		}
		else
		{
			obj = profile.Name;
			if (obj != null)
			{
				goto IL_0011;
			}
		}
		obj = string.Empty;
		goto IL_0011;
		IL_0038:
		object obj2;
		return string.Equals((string?)obj, (string?)obj2, StringComparison.Ordinal);
		IL_0011:
		SteelProfile profile2 = trussMemberData_1.Profile;
		if (profile2 != null)
		{
			obj2 = profile2.Name;
			if (obj2 != null)
			{
				goto IL_0038;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = string.Empty;
		goto IL_0038;
	}

	private static bool lrxlmCCkEIY(TrussMemberData trussMemberData_0, TrussMemberData trussMemberData_1, Dictionary<int, TrussNodeData> dictionary_0)
	{
		TrussNodeData trussNodeData = dictionary_0[trussMemberData_0.StartNodeId];
		TrussNodeData trussNodeData2 = dictionary_0[trussMemberData_0.EndNodeId];
		TrussNodeData trussNodeData3 = dictionary_0[trussMemberData_1.StartNodeId];
		TrussNodeData trussNodeData4 = dictionary_0[trussMemberData_1.EndNodeId];
		double num = trussNodeData2.X - trussNodeData.X;
		double num2 = trussNodeData2.Y - trussNodeData.Y;
		double num3 = trussNodeData4.X - trussNodeData3.X;
		double num4 = trussNodeData4.Y - trussNodeData3.Y;
		double num5 = Math.Sqrt(num * num + num2 * num2);
		double num6 = Math.Sqrt(num3 * num3 + num4 * num4);
		if (!(num5 >= 1E-06) || !(num6 >= 1E-06))
		{
			return true;
		}
		return Math.Abs(num / num5 * num4 / num6 - num2 / num5 * num3 / num6) * Math.Max(num5, num6) < 1.0;
	}

	private static int oMhlmiDfgEB(TrussMemberType trussMemberType_0)
	{
		return trussMemberType_0 switch
		{
			TrussMemberType.VerticalWeb => 2, 
			TrussMemberType.TopChord => 0, 
			TrussMemberType.BottomChord => 1, 
			_ => 3, 
		};
	}

	private List<GussetJointDetail> hTnlmeT338N(TrussShopDrawingPayload trussShopDrawingPayload_0, Dictionary<int, string> dictionary_0, List<string> list_0)
	{
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		GussetPlateCalculator gussetPlateCalculator2 = new GussetPlateCalculator();
		List<GussetJointDetail> list = new List<GussetJointDetail>();
		int num = 0;
		Dictionary<int, TrussMemberBody> dictionary = TrussMemberBodyBuilder.mw8lxOcwSut(trussShopDrawingPayload_0.Members, trussShopDrawingPayload_0.Nodes, trussShopDrawingPayload_0.GussetMemberClearanceGap, trussShopDrawingPayload_0.MemberExtensionMm).ToDictionary((TrussMemberBody b) => b.MemberId);
		foreach (TrussNodeData node in trussShopDrawingPayload_0.Nodes)
		{
			GussetJointConfig value = null;
			if (trussShopDrawingPayload_0.JointsCache != null && trussShopDrawingPayload_0.JointsCache.TryGetValue(node.Id, out value) && (value?.PolygonPoints == null || value.PolygonPoints.Count < 3))
			{
				value = null;
			}
			if (value == null)
			{
				GussetJointConfig cxqapSl3fEgs2y81ec5k_ = new GussetJointConfig
				{
					NodeId = node.Id,
					PlateThickness = trussShopDrawingPayload_0.GussetPlateThickness,
					MemberClearanceGap = trussShopDrawingPayload_0.GussetMemberClearanceGap,
					EdgeClearanceGap = trussShopDrawingPayload_0.GussetEdgeClearanceGap,
					DefaultLapLength = trussShopDrawingPayload_0.GussetLapLength,
					LayoutMode = trussShopDrawingPayload_0.GussetLayoutMode,
					ChordAttachment = trussShopDrawingPayload_0.GussetChordAttachment,
					EdgeProtrusionTopChord = trussShopDrawingPayload_0.GussetEdgeProtrusionTop,
					EdgeProtrusionBottomChord = trussShopDrawingPayload_0.GussetEdgeProtrusionBottom
				};
				value = gussetPlateCalculator2.Aj8lM34q14O(node, trussShopDrawingPayload_0.Members, trussShopDrawingPayload_0.Nodes, cxqapSl3fEgs2y81ec5k_);
			}
			if (value?.PolygonPoints == null || value.PolygonPoints.Count < 3)
			{
				num++;
				continue;
			}
			GussetJointDetail gussetJointDetail = new GussetJointDetail
			{
				NodeId = node.Id,
				NodeKey = (node.Key ?? ("J" + node.Id)),
				NodeType = value.NodeType,
				NodeGlobal = new TrussPoint2D(node.X, node.Y),
				PlatePolygon = value.PolygonPoints.Select(TrussPoint2D.sOWlPTYVfXe).ToArray(),
				PlateThicknessMm = value.PlateThickness,
				PlateWidthMm = value.CalculatedPlateWidth,
				PlateHeightMm = value.CalculatedPlateHeight,
				PlateWeightKg = value.CalculatedPlateWeightKg
			};
			Dictionary<int, TrussMemberData> dictionary2 = trussShopDrawingPayload_0.Members.ToDictionary((TrussMemberData m) => m.Id);
			foreach (GussetMemberInfo item in value.MemberConnections ?? new List<GussetMemberInfo>())
			{
				SteelProfile steelProfile = ((!dictionary2.TryGetValue(item.MemberId, out var value2)) ? null : value2.Profile);
				gussetJointDetail.Stubs.Add(new GussetMemberStub
				{
					MemberId = item.MemberId,
					Mark = ((!dictionary_0.TryGetValue(item.MemberId, out var value3)) ? "?" : value3),
					ProfileName = item.ProfileName,
					Type = item.MemberType,
					ProfileCategory = (item.ProfileCategory ?? steelProfile?.Category),
					ProfileHeightMm = ((item.ProfileHeight <= 0.0) ? (steelProfile?.Height ?? 0.0) : item.ProfileHeight),
					LegThicknessMm = (steelProfile?.WebThickness ?? 0.0),
					GapMm = (steelProfile?.Gap ?? 0.0),
					Attachment = item.ResolvedAttachment,
					AngleDeg = item.AngleDeg,
					SetbackMm = item.SetbackMm,
					LapLengthMm = item.LapLengthMm,
					WeldContactLengthMm = item.WeldContactLengthMm,
					Corners = ((item.CornerPoints != null && item.CornerPoints.Count >= 4) ? item.CornerPoints.Select(TrussPoint2D.sOWlPTYVfXe).ToArray() : ((!dictionary.TryGetValue(item.MemberId, out var value4)) ? new TrussPoint2D[0] : TrussMemberBodyBuilder.wnYlxgvoZOx(value4, node, 260.0))),
					AxisStart = TrussPoint2D.sOWlPTYVfXe(item.StartPoint),
					AxisEnd = TrussPoint2D.sOWlPTYVfXe(item.EndPoint)
				});
			}
			gussetJointDetail.Signature = euelm9KO3Ju(gussetJointDetail);
			list.Add(gussetJointDetail);
		}
		if (num > 0)
		{
			list_0.Add($"{num} nút không cần bản mã (nút nối cánh) — đã bỏ qua khi vẽ chi tiết.");
		}
		return (from d in list
			orderby d.NodeGlobal.X, d.NodeGlobal.Y
			select d).ToList();
	}

	private static double Sfilml3CPXD(double double_0)
	{
		double num = Math.Round(UsIlmmsbCsl(double_0) * 2.0, MidpointRounding.AwayFromZero) / 2.0;
		if (num >= 360.0)
		{
			num -= 360.0;
		}
		return num;
	}

	private static string suFlmMPUgFS(GussetJointDetail gussetJointDetail_0, Func<double, double> func_0)
	{
		IOrderedEnumerable<string> values = gussetJointDetail_0.Stubs.Select((GussetMemberStub s) => s.ProfileName + "@" + Sfilml3CPXD(func_0(s.AngleDeg)).ToString("F1", CultureInfo.InvariantCulture)).OrderBy((string s) => s, StringComparer.Ordinal);
		double val = Math.Round(gussetJointDetail_0.PlateWidthMm / 5.0, MidpointRounding.AwayFromZero) * 5.0;
		double val2 = Math.Round(gussetJointDetail_0.PlateHeightMm / 5.0, MidpointRounding.AwayFromZero) * 5.0;
		double num = Math.Min(val, val2);
		double num2 = Math.Max(val, val2);
		return string.Format(CultureInfo.InvariantCulture, "{0}|{1:F0}x{2:F0}x{3:F0}", string.Join(";", values), num2, num, gussetJointDetail_0.PlateThicknessMm);
	}

	private static string euelm9KO3Ju(GussetJointDetail gussetJointDetail_0)
	{
		return new string[4]
		{
			suFlmMPUgFS(gussetJointDetail_0, (double a) => a),
			suFlmMPUgFS(gussetJointDetail_0, (double a) => 180.0 - a),
			suFlmMPUgFS(gussetJointDetail_0, (double a) => 0.0 - a),
			suFlmMPUgFS(gussetJointDetail_0, (double a) => 180.0 + a)
		}.OrderBy((string c) => c, StringComparer.Ordinal).First();
	}

	private static double UsIlmmsbCsl(double double_0)
	{
		while (double_0 < 0.0)
		{
			double_0 += 360.0;
		}
		while (double_0 >= 360.0)
		{
			double_0 -= 360.0;
		}
		return double_0;
	}

	private static List<GussetJointDetail> KT8lmj0nSVT(List<GussetJointDetail> list_0)
	{
		List<GussetJointDetail> list = new List<GussetJointDetail>();
		Dictionary<string, GussetJointDetail> dictionary = new Dictionary<string, GussetJointDetail>(StringComparer.Ordinal);
		foreach (GussetJointDetail item in from x in list_0
			orderby x.NodeGlobal.X, x.NodeGlobal.Y
			select x)
		{
			if (dictionary.TryGetValue(item.Signature, out var value) || dictionary.TryGetValue(euelm9KO3Ju(item), out value))
			{
				value.MirrorOfKeys.Add(item.NodeKey);
				continue;
			}
			dictionary[item.Signature] = item;
			list.Add(item);
		}
		return list;
	}

	private List<TrussMemberBomItem> WuhlmNYdexa(List<TrussMemberMark> list_0, Dictionary<int, TrussMemberData> dictionary_0, List<TrussMemberBody> list_1)
	{
		List<TrussMemberBomItem> list = new List<TrussMemberBomItem>();
		int num = 1;
		foreach (IGrouping<string, TrussMemberMark> item in list_0.GroupBy((TrussMemberMark m) => m.ProfileName, StringComparer.Ordinal).OrderBy((IGrouping<string, TrussMemberMark> g) => g.Key, StringComparer.Ordinal))
		{
			double unitWeightKgM = 0.0;
			int key = item.SelectMany((TrussMemberMark m) => m.MemberIds).FirstOrDefault();
			if (dictionary_0.TryGetValue(key, out var value) && value.Profile != null)
			{
				unitWeightKgM = value.Profile.WeightKgM;
			}
			list.Add(new TrussMemberBomItem
			{
				No = num++,
				ProfileName = item.Key,
				Marks = string.Join(", ", from m in item.OrderBy((TrussMemberMark m) => m.Mark, StringComparer.Ordinal)
					select m.Mark),
				Quantity = item.Sum((TrussMemberMark m) => m.Quantity),
				TotalLengthM = item.Sum((TrussMemberMark m) => m.CutLengthMm * (double)m.Quantity) / 1000.0,
				UnitWeightKgM = unitWeightKgM,
				TotalWeightKg = item.Sum((TrussMemberMark m) => m.TotalWeightKg)
			});
		}
		return list;
	}

	private List<TrussPlateBomItem> GiAlmc44CMZ(List<GussetJointDetail> list_0)
	{
		List<TrussPlateBomItem> list = new List<TrussPlateBomItem>();
		int num = 1;
		foreach (GussetJointDetail item in list_0.OrderBy((GussetJointDetail x) => (string.IsNullOrEmpty(x.PlateMark) || x.PlateMark.Length <= 2 || !int.TryParse(x.PlateMark.Substring(2), out var result)) ? 999 : result).ThenBy((GussetJointDetail x) => x.PlateMark, StringComparer.Ordinal))
		{
			List<string> list2 = new List<string> { item.NodeKey };
			list2.AddRange(item.MirrorOfKeys);
			list.Add(new TrussPlateBomItem
			{
				No = num++,
				PlateMark = item.PlateMark,
				ThicknessMm = item.PlateThicknessMm,
				WidthMm = item.PlateWidthMm,
				HeightMm = item.PlateHeightMm,
				AreaCm2 = item.PlateWidthMm * item.PlateHeightMm / 100.0,
				WeightKg = item.PlateWeightKg,
				Quantity = list2.Count,
				JointKeys = string.Join(", ", list2)
			});
		}
		return list;
	}

	public static string rvZlmT90DxS(TrussShopDrawingData trussShopDrawingData_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
		handler.AppendLiteral("=== BAN VE CHE TAO: ");
		handler.AppendFormatted(trussShopDrawingData_0.TrussName);
		handler.AppendLiteral(" ===");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(43, 4, stringBuilder2);
		handler.AppendLiteral("Khau do ");
		handler.AppendFormatted(trussShopDrawingData_0.SpanMm, "F0");
		handler.AppendLiteral(" mm, cao ");
		handler.AppendFormatted(trussShopDrawingData_0.HeightMaxMm, "F0");
		handler.AppendLiteral(" mm, ");
		handler.AppendFormatted(trussShopDrawingData_0.Bodies.Count);
		handler.AppendLiteral(" thanh, ");
		handler.AppendFormatted(trussShopDrawingData_0.Joints.Count);
		handler.AppendLiteral(" nut chi tiet");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(TrussMarkHelper.vMXlxps8n7e(trussShopDrawingData_0.Marks));
		stringBuilder.AppendLine("--- BOM ---");
		foreach (TrussMemberBomItem item in trussShopDrawingData_0.Bom)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(23, 6, stringBuilder2);
			handler.AppendFormatted(item.No, 2);
			handler.AppendLiteral(" | ");
			handler.AppendFormatted<string>(item.ProfileName, -22);
			handler.AppendLiteral(" | ");
			handler.AppendFormatted<string>(item.Marks, -18);
			handler.AppendLiteral(" | SL ");
			handler.AppendFormatted(item.Quantity, 3);
			handler.AppendLiteral(" | ");
			handler.AppendFormatted(item.TotalLengthM, 8, "F2");
			handler.AppendLiteral(" m | ");
			handler.AppendFormatted(item.TotalWeightKg, 9, "F1");
			handler.AppendLiteral(" kg");
			stringBuilder5.AppendLine(ref handler);
		}
		stringBuilder.AppendLine("--- BAN MA ---");
		foreach (TrussPlateBomItem item2 in trussShopDrawingData_0.PlateBom)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(24, 7, stringBuilder2);
			handler.AppendFormatted<string>(item2.PlateMark, -5);
			handler.AppendLiteral(" | t=");
			handler.AppendFormatted(item2.ThicknessMm, 4, "F0");
			handler.AppendLiteral(" | ");
			handler.AppendFormatted(item2.WidthMm, 6, "F0");
			handler.AppendLiteral("x");
			handler.AppendFormatted(item2.HeightMm, -6, "F0");
			handler.AppendLiteral(" | SL ");
			handler.AppendFormatted(item2.Quantity, 2);
			handler.AppendLiteral(" | ");
			handler.AppendFormatted(item2.WeightKg, 7, "F2");
			handler.AppendLiteral(" kg | ");
			handler.AppendFormatted(item2.JointKeys);
			stringBuilder6.AppendLine(ref handler);
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(39, 2, stringBuilder2);
		handler.AppendLiteral("TONG THEP THANH: ");
		handler.AppendFormatted(trussShopDrawingData_0.TotalSteelWeightKg, "F1");
		handler.AppendLiteral(" kg | TONG BAN MA: ");
		handler.AppendFormatted(trussShopDrawingData_0.TotalPlateWeightKg, "F1");
		handler.AppendLiteral(" kg");
		stringBuilder7.AppendLine(ref handler);
		foreach (string warning in trussShopDrawingData_0.Warnings)
		{
			stringBuilder.AppendLine("[WARN] " + warning);
		}
		return stringBuilder.ToString();
	}

	internal static bool jCK7iVQvas3BAdg2GdYK()
	{
		return hjL6UeQvgLy36iX4UXcu == null;
	}
}
