using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class FemLoadApplier
{
	internal static object B7U6cF6YIwodtiPSkTiE;

	public static void BEDN17ky6mm(HtFemEngine yju4XAN5B8vaWQyoLta7_0, object object_1)
	{
		if (yju4XAN5B8vaWQyoLta7_0 == null || object_1 == null || yju4XAN5B8vaWQyoLta7_0.NoneAreas == null || yju4XAN5B8vaWQyoLta7_0.NoneAreas.Count == 0)
		{
			return;
		}
		btwN1OYBm5n(yju4XAN5B8vaWQyoLta7_0, (List<FemNode>)object_1, out var double_, out var double_2);
		foreach (FemLoadArea noneArea in yju4XAN5B8vaWQyoLta7_0.NoneAreas)
		{
			if (noneArea.Boundary != null && noneArea.Boundary.Count >= 3 && noneArea.CaseLoads.Count != 0)
			{
				if (string.Equals(noneArea.DistributionType, "TwoWay", StringComparison.OrdinalIgnoreCase))
				{
					PQsN1gf5ZFi(noneArea, (List<FemFrameLoad>)object_1, double_, double_2);
				}
				else
				{
					i1ON1qp1lb7(noneArea, (List<FemFrameLoad>)object_1, double_, double_2);
				}
			}
		}
	}

	private static void btwN1OYBm5n(HtFemEngine yju4XAN5B8vaWQyoLta7_0, List<FemNode> list_0, out double double_0, out double double_1)
	{
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		if (((FemSolverModel)(object)list_0).Nodes == null || ((FemSolverModel)(object)list_0).Nodes.Count <= 0)
		{
			if (yju4XAN5B8vaWQyoLta7_0.Nodes != null && yju4XAN5B8vaWQyoLta7_0.Nodes.Count > 0)
			{
				foreach (HtNode node in yju4XAN5B8vaWQyoLta7_0.Nodes)
				{
					if (!(node.X >= num))
					{
						num = node.X;
					}
					if (!(node.X <= num2))
					{
						num2 = node.X;
					}
					if (!(node.Y >= num3))
					{
						num3 = node.Y;
					}
					if (node.Y > num4)
					{
						num4 = node.Y;
					}
				}
			}
		}
		else
		{
			foreach (FemNode node2 in ((FemSolverModel)(object)list_0).Nodes)
			{
				if (!(node2.P.X >= num))
				{
					num = node2.P.X;
				}
				if (!(node2.P.X <= num2))
				{
					num2 = node2.P.X;
				}
				if (!(node2.P.Y >= num3))
				{
					num3 = node2.P.Y;
				}
				if (node2.P.Y > num4)
				{
					num4 = node2.P.Y;
				}
			}
		}
		if (!(num <= num2) && yju4XAN5B8vaWQyoLta7_0.NoneAreas != null)
		{
			foreach (FemLoadArea noneArea in yju4XAN5B8vaWQyoLta7_0.NoneAreas)
			{
				if (noneArea.Boundary == null)
				{
					continue;
				}
				foreach (HtVec item in noneArea.Boundary)
				{
					if (!(item.X >= num))
					{
						num = item.X;
					}
					if (!(item.X <= num2))
					{
						num2 = item.X;
					}
					if (!(item.Y >= num3))
					{
						num3 = item.Y;
					}
					if (item.Y > num4)
					{
						num4 = item.Y;
					}
				}
			}
		}
		double_0 = ((num > num2) ? 0.0 : (0.5 * (num + num2)));
		double_1 = ((num3 > num4) ? 0.0 : (0.5 * (num3 + num4)));
	}

	private static void i1ON1qp1lb7(FemLoadArea femLoadArea_0, List<FemFrameLoad> list_0, double double_0, double double_1)
	{
		List<HtVec> boundary = femLoadArea_0.Boundary;
		int count = boundary.Count;
		if (count < 3)
		{
			return;
		}
		HtVec htVec_ = femLoadArea_0.ARWNGhsWi4f();
		List<(HtVec, HtVec, double, HtVec)> list = new List<(HtVec, HtVec, double, HtVec)>();
		for (int i = 0; i < count; i++)
		{
			HtVec htVec = boundary[i];
			HtVec htVec2 = boundary[(i + 1) % count];
			HtVec htVec3 = htVec2 - htVec;
			double length = htVec3.Length;
			if (!(length <= 0.05))
			{
				list.Add((htVec, htVec2, length, htVec3.Unit()));
			}
		}
		if (list.Count < 2)
		{
			return;
		}
		HtVec RkiGbnbsHOi = ((femLoadArea_0.OneWayDirection.Length <= 0.1) ? list[0].Item4 : femLoadArea_0.OneWayDirection.Unit());
		List<(HtVec, HtVec, double, HtVec)> list2 = list.Where(((HtVec P1, HtVec P2, double Len, HtVec Dir) e) => Math.Abs(e.Dir.Dot(RkiGbnbsHOi)) > 0.707).ToList();
		if (list2.Count < 2)
		{
			list2 = list.OrderByDescending(((HtVec P1, HtVec P2, double Len, HtVec Dir) e) => e.Len).Take(2).ToList();
		}
		double num = 0.0;
		if (list2.Count >= 2)
		{
			HtVec htVec4 = (list2[0].Item1 + list2[0].Item2) * 0.5;
			num = ((list2[1].Item1 + list2[1].Item2) * 0.5 - htVec4).Length;
		}
		if (!(num > 0.05))
		{
			num = 6.0;
		}
		double double_2 = num * 0.5;
		int num2 = 0;
		foreach (var item in list2)
		{
			if (Kt3N1K90afA(list_0, item.Item1, item.Item2).Count > 0)
			{
				num2++;
			}
		}
		if (num2 >= 2)
		{
			foreach (var item2 in list2)
			{
				List<(FemMember, HtVec, HtVec)> list3 = Kt3N1K90afA(list_0, item2.Item1, item2.Item2);
				if (list3.Count != 0)
				{
					foreach (var (femMember, htVec5, htVec6) in list3)
					{
						if (!((htVec6 - htVec5).Length < 0.05))
						{
							foreach (KeyValuePair<string, double> caseLoad in femLoadArea_0.CaseLoads)
							{
								string key = caseLoad.Key;
								double value = caseLoad.Value;
								HtVec htVec7 = IvAN1aL7ctD(key, value, double_2, htVec_, femLoadArea_0.Boundary, femLoadArea_0.IsNormalLoad, double_0, double_1);
								((FemSolverModel)(object)list_0).Loads.Add(new FemFrameLoad
								{
									PqZNSOVyZdB = femMember.Id,
									Case = key,
									JndNSqJn3ot = htVec5,
									End = htVec6,
									Force = htVec7,
									GGQNSghhbA2 = htVec7,
									lNJNSK8uVjR = false
								});
							}
						}
					}
				}
			}
			return;
		}
		XlPN1ErsZcp(femLoadArea_0, list_0, htVec_, double_0, double_1);
	}

	private static void PQsN1gf5ZFi(FemLoadArea femLoadArea_0, List<FemFrameLoad> list_0, double double_0, double double_1)
	{
		List<HtVec> boundary = femLoadArea_0.Boundary;
		int count = boundary.Count;
		if (count < 3)
		{
			return;
		}
		HtVec htVec_ = femLoadArea_0.ARWNGhsWi4f();
		double num = femLoadArea_0.GLaNGwgkphO();
		if (!(num > 0.01))
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			HtVec htVec = boundary[i];
			HtVec htVec2 = boundary[(i + 1) % count];
			if (!((htVec2 - htVec).Length >= 0.05))
			{
				continue;
			}
			double num2 = 0.0;
			for (int j = 0; j < count; j++)
			{
				num2 += (boundary[(j + 1) % count] - boundary[j]).Length;
			}
			double num3 = ((!(num2 <= 0.0)) ? (num / num2 * 2.0) : 1.5);
			foreach (var (femMember, jndNSqJn3ot, end) in Kt3N1K90afA(list_0, htVec, htVec2))
			{
				foreach (KeyValuePair<string, double> caseLoad in femLoadArea_0.CaseLoads)
				{
					string key = caseLoad.Key;
					double value = caseLoad.Value;
					double double_2 = num3 * 0.5;
					HtVec htVec3 = IvAN1aL7ctD(key, value, double_2, htVec_, femLoadArea_0.Boundary, femLoadArea_0.IsNormalLoad, double_0, double_1);
					((FemSolverModel)(object)list_0).Loads.Add(new FemFrameLoad
					{
						PqZNSOVyZdB = femMember.Id,
						Case = key,
						JndNSqJn3ot = jndNSqJn3ot,
						End = end,
						Force = htVec3,
						GGQNSghhbA2 = htVec3,
						lNJNSK8uVjR = false
					});
				}
			}
		}
	}

	private static HtVec IvAN1aL7ctD(string string_0, double double_0, double double_1, HtVec htVec_0, List<HtVec> list_0, bool bool_0, double double_2, double double_3)
	{
		double num = Math.Abs(double_0) * double_1;
		if (num >= 1E-06)
		{
			string text = (string_0 ?? "").Trim().ToUpperInvariant();
			if (text.Contains("DEAD") || text.Contains("SDL") || text.Contains("LIVE") || text.Contains("TINHTAI") || text.Contains("HOATTAI") || !bool_0)
			{
				return new HtVec(0.0, 0.0, 0.0 - num);
			}
			bool flag = Math.Abs(htVec_0.Z) > 0.5;
			bool flag2 = Math.Abs(htVec_0.X) > 0.5;
			bool flag3 = Math.Abs(htVec_0.Y) > 0.5;
			if (text.Contains("WIND_X") || text.Contains("WINDX") || text.Contains("GIO_X") || text.Contains("GIOX"))
			{
				bool flag4 = text.Contains("NEG") || text.Contains("AM") || text.Contains("-");
				if (flag)
				{
					return new HtVec(0.0, 0.0, num);
				}
				if (flag2)
				{
					if (flag4)
					{
						return new HtVec(0.0 - num, 0.0);
					}
					return new HtVec(num, 0.0);
				}
				if (flag3)
				{
					if (!(((list_0 != null && list_0.Count > 0) ? list_0.Average((HtVec p) => p.Y) : double_3) >= double_3))
					{
						return new HtVec(0.0, 0.0 - num);
					}
					return new HtVec(0.0, num);
				}
			}
			if (text.Contains("WIND_Y") || text.Contains("WINDY") || text.Contains("GIO_Y") || text.Contains("GIOY"))
			{
				bool flag5 = text.Contains("NEG") || text.Contains("AM") || text.Contains("-");
				if (flag)
				{
					return new HtVec(0.0, 0.0, num);
				}
				if (flag3)
				{
					if (flag5)
					{
						return new HtVec(0.0, 0.0 - num);
					}
					return new HtVec(0.0, num);
				}
				if (flag2)
				{
					if (!(((list_0 != null && list_0.Count > 0) ? list_0.Average((HtVec p) => p.X) : double_2) >= double_2))
					{
						return new HtVec(0.0 - num, 0.0);
					}
					return new HtVec(num, 0.0);
				}
			}
			return htVec_0 * (double_0 * double_1);
		}
		return new HtVec(0.0, 0.0);
	}

	public static List<(FemMember, HtVec, HtVec)> Kt3N1K90afA(object object_1, HtVec htVec_0, HtVec htVec_1)
	{
		List<(FemMember, HtVec, HtVec)> list = new List<(FemMember, HtVec, HtVec)>();
		HtVec htVec = htVec_1 - htVec_0;
		double length = htVec.Length;
		if (length >= 0.05)
		{
			HtVec htVec2 = htVec.Unit();
			{
				foreach (FemMember member in ((FemSolverModel)object_1).Members)
				{
					if (member.p8INSwraEM3 < 0 || member.p8INSwraEM3 >= ((FemSolverModel)object_1).Nodes.Count || member.End < 0 || member.End >= ((FemSolverModel)object_1).Nodes.Count)
					{
						continue;
					}
					HtVec p = ((FemSolverModel)object_1).Nodes[member.p8INSwraEM3].P;
					HtVec p2 = ((FemSolverModel)object_1).Nodes[member.End].P;
					HtVec htVec3 = p2 - p;
					if (htVec3.Length < 0.05 || Math.Abs(htVec3.Unit().Dot(htVec2)) < 0.95)
					{
						continue;
					}
					double num = (p - htVec_0).Dot(htVec2);
					double num2 = (p2 - htVec_0).Dot(htVec2);
					HtVec htVec4 = htVec_0 + htVec2 * num;
					HtVec htVec5 = htVec_0 + htVec2 * num2;
					double length2 = (p - htVec4).Length;
					double length3 = (p2 - htVec5).Length;
					if (!(length2 > 0.08) && !(length3 > 0.08))
					{
						double val = Math.Min(num, num2);
						double val2 = Math.Max(num, num2);
						double num3 = Math.Max(0.0, val);
						double num4 = Math.Min(length, val2);
						if (num4 - num3 > 0.05)
						{
							HtVec item = htVec_0 + htVec2 * num3;
							HtVec item2 = htVec_0 + htVec2 * num4;
							list.Add((member, item, item2));
						}
					}
				}
				return list;
			}
		}
		return list;
	}

	private static void XlPN1ErsZcp(FemLoadArea femLoadArea_0, object object_1, HtVec htVec_0, double double_0, double double_1)
	{
		if (Math.Abs(htVec_0.Z) <= 0.5)
		{
			if (Math.Abs(htVec_0.X) <= 0.5)
			{
				if (!(Math.Abs(htVec_0.Y) <= 0.5))
				{
					lrWN1FMEMFX(femLoadArea_0, object_1, htVec_0, double_0, double_1);
				}
			}
			else
			{
				H9yN1k9fw6X(femLoadArea_0, object_1, htVec_0, double_0, double_1);
			}
		}
		else
		{
			VIpN14f3C3o(femLoadArea_0, object_1, htVec_0, double_0, double_1);
		}
	}

	private static void VIpN14f3C3o(FemLoadArea femLoadArea_0, object object_1, HtVec htVec_0, double double_0, double double_1)
	{
		List<HtVec> boundary = femLoadArea_0.Boundary;
		double num = boundary.Min((HtVec htVec) => htVec.Y);
		double num2 = boundary.Max((HtVec htVec) => htVec.Y);
		double num3 = boundary.Min((HtVec htVec) => htVec.X);
		double num4 = boundary.Max((HtVec htVec) => htVec.X);
		if (!(num2 - num >= 0.05) || num4 - num3 < 0.05)
		{
			return;
		}
		List<(FemMember, HtVec, HtVec, double, double, double)> list = new List<(FemMember, HtVec, HtVec, double, double, double)>();
		foreach (FemMember member in ((FemSolverModel)object_1).Members)
		{
			if (member.p8INSwraEM3 < 0 || member.p8INSwraEM3 >= ((FemSolverModel)object_1).Nodes.Count || member.End < 0 || member.End >= ((FemSolverModel)object_1).Nodes.Count)
			{
				continue;
			}
			HtVec p = ((FemSolverModel)object_1).Nodes[member.p8INSwraEM3].P;
			HtVec p2 = ((FemSolverModel)object_1).Nodes[member.End].P;
			if (!(p.Z < 6.0) && !(p2.Z < 6.0))
			{
				double num5 = Math.Abs(p2.X - p.X);
				double num6 = Math.Abs(p2.Y - p.Y);
				if (!(num5 < 0.5) && !(num6 > 0.2))
				{
					double item = (p.Y + p2.Y) * 0.5;
					double item2 = Math.Min(p.X, p2.X);
					double item3 = Math.Max(p.X, p2.X);
					list.Add((member, p, p2, item, item2, item3));
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		List<double> list2 = (from y in list.Select(((FemMember Mem, HtVec NA, HtVec NB, double Y, double X1, double X2) r) => Math.Round(r.Y, 2)).Distinct()
			orderby y
			select y).ToList();
		if (list2.Count < 2)
		{
			return;
		}
		for (int num7 = 0; num7 < list2.Count - 1; num7++)
		{
			double num8 = list2[num7];
			double num9 = list2[num7 + 1];
			if (num2 <= num8 + 0.01 || num >= num9 - 0.01)
			{
				continue;
			}
			double num10 = Math.Max(num, num8);
			double num11 = Math.Min(num2, num9);
			double num12 = num11 - num10;
			if (!(num12 < 0.05))
			{
				double num13 = (num10 + num11) * 0.5;
				double num14 = num9 - num8;
				if (!(num14 < 0.1))
				{
					double double_2 = num12 * ((num9 - num13) / num14);
					double double_3 = num12 * ((num13 - num8) / num14);
					OaZN1o6Kluw((List<FemFrameLoad>)object_1, femLoadArea_0, list, num8, num3, num4, double_2, htVec_0, double_0, double_1);
					OaZN1o6Kluw((List<FemFrameLoad>)object_1, femLoadArea_0, list, num9, num3, num4, double_3, htVec_0, double_0, double_1);
				}
			}
		}
	}

	private static void OaZN1o6Kluw(List<FemFrameLoad> list_0, FemLoadArea femLoadArea_0, List<(FemMember, HtVec, HtVec, double, double, double)> list_1, double double_0, double double_1, double double_2, double double_3, HtVec htVec_0, double double_4, double double_5)
	{
		if (!(double_3 >= 0.01))
		{
			return;
		}
		foreach (var item3 in list_1.Where(((FemMember Mem, HtVec NA, HtVec NB, double Y, double X1, double X2) r) => Math.Abs(r.Y - double_0) < 0.1).ToList())
		{
			double num = Math.Max(item3.Item5, double_1);
			double num2 = Math.Min(item3.Item6, double_2);
			if (num2 - num < 0.05)
			{
				continue;
			}
			HtVec item = item3.Item2;
			HtVec item2 = item3.Item3;
			double num3 = item2.X - item.X;
			if (Math.Abs(num3) < 0.0001)
			{
				continue;
			}
			double val = (num - item.X) / num3;
			double val2 = (num2 - item.X) / num3;
			HtVec jndNSqJn3ot = item + (item2 - item) * Math.Min(val, val2);
			HtVec end = item + (item2 - item) * Math.Max(val, val2);
			foreach (KeyValuePair<string, double> caseLoad in femLoadArea_0.CaseLoads)
			{
				string key = caseLoad.Key;
				double value = caseLoad.Value;
				HtVec htVec = IvAN1aL7ctD(key, value, double_3, htVec_0, femLoadArea_0.Boundary, femLoadArea_0.IsNormalLoad, double_4, double_5);
				((FemSolverModel)(object)list_0).Loads.Add(new FemFrameLoad
				{
					PqZNSOVyZdB = item3.Item1.Id,
					Case = key,
					JndNSqJn3ot = jndNSqJn3ot,
					End = end,
					Force = htVec,
					GGQNSghhbA2 = htVec,
					lNJNSK8uVjR = false
				});
			}
		}
	}

	private static void H9yN1k9fw6X(FemLoadArea femLoadArea_0, object object_1, HtVec htVec_0, double double_0, double double_1)
	{
		List<HtVec> boundary = femLoadArea_0.Boundary;
		double num = boundary.Min((HtVec htVec) => htVec.Y);
		double num2 = boundary.Max((HtVec htVec) => htVec.Y);
		double num3 = boundary.Min((HtVec htVec) => htVec.Z);
		double num4 = boundary.Max((HtVec htVec) => htVec.Z);
		double num5 = boundary.Average((HtVec htVec) => htVec.X);
		if (!(num2 - num >= 0.05) || num4 - num3 < 0.05)
		{
			return;
		}
		List<(FemMember, HtVec, HtVec, double)> list = new List<(FemMember, HtVec, HtVec, double)>();
		foreach (FemMember member in ((FemSolverModel)object_1).Members)
		{
			if (member.p8INSwraEM3 < 0 || member.p8INSwraEM3 >= ((FemSolverModel)object_1).Nodes.Count || member.End < 0 || member.End >= ((FemSolverModel)object_1).Nodes.Count)
			{
				continue;
			}
			HtVec p = ((FemSolverModel)object_1).Nodes[member.p8INSwraEM3].P;
			HtVec p2 = ((FemSolverModel)object_1).Nodes[member.End].P;
			if (!(Math.Abs(p.X - num5) > 0.3) && !(Math.Abs(p2.X - num5) > 0.3))
			{
				double num6 = Math.Abs(p2.Z - p.Z);
				double num7 = Math.Abs(p2.Y - p.Y);
				if (!(num6 < 1.0) && !(num7 > 0.2))
				{
					double item = (p.Y + p2.Y) * 0.5;
					list.Add((member, p, p2, item));
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		List<double> list2 = (from y in list.Select(((FemMember Mem, HtVec NA, HtVec NB, double Y) c) => Math.Round(c.Y, 2)).Distinct()
			orderby y
			select y).ToList();
		if (list2.Count < 2)
		{
			return;
		}
		for (int num8 = 0; num8 < list2.Count - 1; num8++)
		{
			double num9 = list2[num8];
			double num10 = list2[num8 + 1];
			if (!(num2 > num9 + 0.01) || num >= num10 - 0.01)
			{
				continue;
			}
			double num11 = Math.Max(num, num9);
			double num12 = Math.Min(num2, num10);
			double num13 = num12 - num11;
			if (!(num13 < 0.05))
			{
				double num14 = (num11 + num12) * 0.5;
				double num15 = num10 - num9;
				if (!(num15 < 0.1))
				{
					double double_2 = num13 * ((num10 - num14) / num15);
					double double_3 = num13 * ((num14 - num9) / num15);
					n35N1AHBsnC((List<FemFrameLoad>)object_1, femLoadArea_0, list, num9, num3, num4, double_2, htVec_0, double_0, double_1);
					n35N1AHBsnC((List<FemFrameLoad>)object_1, femLoadArea_0, list, num10, num3, num4, double_3, htVec_0, double_0, double_1);
				}
			}
		}
	}

	private static void n35N1AHBsnC(List<FemFrameLoad> list_0, FemLoadArea femLoadArea_0, List<(FemMember, HtVec, HtVec, double)> list_1, double double_0, double double_1, double double_2, double double_3, HtVec htVec_0, double double_4, double double_5)
	{
		if (!(double_3 >= 0.01))
		{
			return;
		}
		foreach (var item3 in list_1.Where(((FemMember Mem, HtVec NA, HtVec NB, double Y) c) => Math.Abs(c.Y - double_0) < 0.1).ToList())
		{
			HtVec item = item3.Item2;
			HtVec item2 = item3.Item3;
			double val = Math.Min(item.Z, item2.Z);
			double val2 = Math.Max(item.Z, item2.Z);
			double num = Math.Max(val, double_1);
			double num2 = Math.Min(val2, double_2);
			if (num2 - num < 0.05)
			{
				continue;
			}
			double num3 = item2.Z - item.Z;
			if (Math.Abs(num3) < 0.0001)
			{
				continue;
			}
			double val3 = (num - item.Z) / num3;
			double val4 = (num2 - item.Z) / num3;
			HtVec jndNSqJn3ot = item + (item2 - item) * Math.Min(val3, val4);
			HtVec end = item + (item2 - item) * Math.Max(val3, val4);
			foreach (KeyValuePair<string, double> caseLoad in femLoadArea_0.CaseLoads)
			{
				string key = caseLoad.Key;
				double value = caseLoad.Value;
				HtVec htVec = IvAN1aL7ctD(key, value, double_3, htVec_0, femLoadArea_0.Boundary, femLoadArea_0.IsNormalLoad, double_4, double_5);
				((FemSolverModel)(object)list_0).Loads.Add(new FemFrameLoad
				{
					PqZNSOVyZdB = item3.Item1.Id,
					Case = key,
					JndNSqJn3ot = jndNSqJn3ot,
					End = end,
					Force = htVec,
					GGQNSghhbA2 = htVec,
					lNJNSK8uVjR = false
				});
			}
		}
	}

	private static void lrWN1FMEMFX(FemLoadArea femLoadArea_0, object object_1, HtVec htVec_0, double double_0, double double_1)
	{
		List<HtVec> boundary = femLoadArea_0.Boundary;
		double num = boundary.Min((HtVec htVec) => htVec.X);
		double num2 = boundary.Max((HtVec htVec) => htVec.X);
		double num3 = boundary.Min((HtVec htVec) => htVec.Z);
		double num4 = boundary.Max((HtVec htVec) => htVec.Z);
		double num5 = boundary.Average((HtVec htVec) => htVec.Y);
		if (!(num2 - num >= 0.05) || num4 - num3 < 0.05)
		{
			return;
		}
		List<(FemMember, HtVec, HtVec, double)> list = new List<(FemMember, HtVec, HtVec, double)>();
		foreach (FemMember member in ((FemSolverModel)object_1).Members)
		{
			if (member.p8INSwraEM3 < 0 || member.p8INSwraEM3 >= ((FemSolverModel)object_1).Nodes.Count || member.End < 0 || member.End >= ((FemSolverModel)object_1).Nodes.Count)
			{
				continue;
			}
			HtVec p = ((FemSolverModel)object_1).Nodes[member.p8INSwraEM3].P;
			HtVec p2 = ((FemSolverModel)object_1).Nodes[member.End].P;
			if (!(Math.Abs(p.Y - num5) > 0.3) && !(Math.Abs(p2.Y - num5) > 0.3))
			{
				double num6 = Math.Abs(p2.Z - p.Z);
				double num7 = Math.Abs(p2.X - p.X);
				if (!(num6 < 1.0) && !(num7 > 0.2))
				{
					double item = (p.X + p2.X) * 0.5;
					list.Add((member, p, p2, item));
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		List<double> list2 = (from x in list.Select(((FemMember Mem, HtVec NA, HtVec NB, double X) c) => Math.Round(c.X, 2)).Distinct()
			orderby x
			select x).ToList();
		if (list2.Count < 2)
		{
			return;
		}
		for (int num8 = 0; num8 < list2.Count - 1; num8++)
		{
			double num9 = list2[num8];
			double num10 = list2[num8 + 1];
			if (num2 <= num9 + 0.01 || num >= num10 - 0.01)
			{
				continue;
			}
			double num11 = Math.Max(num, num9);
			double num12 = Math.Min(num2, num10);
			double num13 = num12 - num11;
			if (!(num13 < 0.05))
			{
				double num14 = (num11 + num12) * 0.5;
				double num15 = num10 - num9;
				if (num15 >= 0.1)
				{
					double double_2 = num13 * ((num10 - num14) / num15);
					double double_3 = num13 * ((num14 - num9) / num15);
					bKPN1Yt0ElS((List<FemFrameLoad>)object_1, femLoadArea_0, list, num9, num3, num4, double_2, htVec_0, double_0, double_1);
					bKPN1Yt0ElS((List<FemFrameLoad>)object_1, femLoadArea_0, list, num10, num3, num4, double_3, htVec_0, double_0, double_1);
				}
			}
		}
	}

	private static void bKPN1Yt0ElS(List<FemFrameLoad> list_0, FemLoadArea femLoadArea_0, List<(FemMember, HtVec, HtVec, double)> list_1, double double_0, double double_1, double double_2, double double_3, HtVec htVec_0, double double_4, double double_5)
	{
		if (!(double_3 >= 0.01))
		{
			return;
		}
		foreach (var item3 in list_1.Where(((FemMember Mem, HtVec NA, HtVec NB, double X) c) => Math.Abs(c.X - double_0) < 0.1).ToList())
		{
			HtVec item = item3.Item2;
			HtVec item2 = item3.Item3;
			double val = Math.Min(item.Z, item2.Z);
			double val2 = Math.Max(item.Z, item2.Z);
			double num = Math.Max(val, double_1);
			double num2 = Math.Min(val2, double_2);
			if (num2 - num < 0.05)
			{
				continue;
			}
			double num3 = item2.Z - item.Z;
			if (Math.Abs(num3) < 0.0001)
			{
				continue;
			}
			double val3 = (num - item.Z) / num3;
			double val4 = (num2 - item.Z) / num3;
			HtVec jndNSqJn3ot = item + (item2 - item) * Math.Min(val3, val4);
			HtVec end = item + (item2 - item) * Math.Max(val3, val4);
			foreach (KeyValuePair<string, double> caseLoad in femLoadArea_0.CaseLoads)
			{
				string key = caseLoad.Key;
				double value = caseLoad.Value;
				HtVec htVec = IvAN1aL7ctD(key, value, double_3, htVec_0, femLoadArea_0.Boundary, femLoadArea_0.IsNormalLoad, double_4, double_5);
				((FemSolverModel)(object)list_0).Loads.Add(new FemFrameLoad
				{
					PqZNSOVyZdB = item3.Item1.Id,
					Case = key,
					JndNSqJn3ot = jndNSqJn3ot,
					End = end,
					Force = htVec,
					GGQNSghhbA2 = htVec,
					lNJNSK8uVjR = false
				});
			}
		}
	}

	internal static bool uM1yMx6YyqxyA1gNMHsj()
	{
		return B7U6cF6YIwodtiPSkTiE == null;
	}
}
