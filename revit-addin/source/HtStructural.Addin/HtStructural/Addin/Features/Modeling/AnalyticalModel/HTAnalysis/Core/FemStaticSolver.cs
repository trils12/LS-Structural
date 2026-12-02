using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

internal static class FemStaticSolver
{
	private sealed class WiHHPZGZxkVOObb7opyQ
	{
		public object GmGGZmKHhnl;

		public List<int> fuRGZjiFPrW = new List<int>();

		public int HQsGZNuF1fW = -1;

		public int sMRGZcDpfmK = -1;

		public int a4HGZTmRX6V = -1;

		public double HCbGZ3qMRxM;

		public double mq4GZZNHJuv;

		public double aAnGZPROWGJ;

		private static object NjnVkTI1l0JTYMv5NPsJ;

		internal static bool gxWWxnI1MmxNKNQEIBaf()
		{
			return NjnVkTI1l0JTYMv5NPsJ == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public FemSolverModel m;

		public Dictionary<string, double> ceNGZQ6DsgP;

		public double[] HOLGZ69DXkg;

		public List<WiHHPZGZxkVOObb7opyQ> wwrGZr2BeP7;

		public Dictionary<int, double>[] T4GGZXgO6yS;

		public double[] Ir8GZ0ECuuC;

		public Func<int, HtVec> XxpGZ2eNOZn;

		public Func<FemFrameLoad, bool> iKNGZf29jDQ;

		public Func<StoryDiaphragmLoad, bool> cwNGZIiOAr4;

		public Func<KeyValuePair<int, double>, double> UNLGZya71vW;

		private static _003C_003Ec__DisplayClass0_0 OYZaRPI1Nhn4hEp8WQlo;

		internal double geSGZRbuvnR(KeyValuePair<string, double> c)
		{
			double value;
			return c.Value * ((!m.QBWNWRMVfiI.TryGetValue(c.Key, out value)) ? 0.0 : value);
		}

		internal double urBGZJYZ23o(string key)
		{
			if (ceNGZQ6DsgP.TryGetValue(key, out var value))
			{
				return value;
			}
			return 0.0;
		}

		internal HtVec r2DGZDqhCv9(int i)
		{
			return m.Nodes[i].P;
		}

		internal void UnaGZbVVvLB(int node, HtVec force, HtVec moment)
		{
			for (int i = 0; i < 3; i++)
			{
				HOLGZ69DXkg[node * 6 + i] += force.Dot(m.Nodes[node].Q3UNSNrVQEQ[i]);
				HOLGZ69DXkg[node * 6 + i + 3] += moment.Dot(m.Nodes[node].Q3UNSNrVQEQ[i]);
			}
		}

		internal bool T7lGZvLelvQ(FemFrameLoad l)
		{
			return urBGZJYZ23o(l.Case) != 0.0;
		}

		internal WiHHPZGZxkVOObb7opyQ? b6WGZBLduHR(double z, int storyHint)
		{
			WiHHPZGZxkVOObb7opyQ result = null;
			double num = double.MaxValue;
			foreach (WiHHPZGZxkVOObb7opyQ item in wwrGZr2BeP7)
			{
				double num2 = Math.Abs(((FemSolverDiaphragm)item.GmGGZmKHhnl).Z - z);
				if (!(num2 >= 0.25))
				{
					double num3 = num2 + ((storyHint > 0 && ((FemSolverDiaphragm)item.GmGGZmKHhnl).Story == storyHint) ? 0.0 : 0.05);
					if (num3 < num)
					{
						num = num3;
						result = item;
					}
				}
			}
			return result;
		}

		internal bool AxnGZGBj5EO(StoryDiaphragmLoad s)
		{
			if (s == null)
			{
				return false;
			}
			return urBGZJYZ23o(s.LoadCase) != 0.0;
		}

		internal void TnrGZhn7402(int row, int col, double val)
		{
			if (Math.Abs(val) >= 1E-16)
			{
				T4GGZXgO6yS[row][col] = (T4GGZXgO6yS[row].TryGetValue(col, out var value) ? value : 0.0) + val;
			}
		}

		internal double lsBGZwS0pj7(KeyValuePair<int, double> kv)
		{
			return kv.Value * Ir8GZ0ECuuC[kv.Key];
		}

		internal static bool y4dqU4I1cqCf2GJRlY5I()
		{
			return OYZaRPI1Nhn4hEp8WQlo == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public int[] nrWGPvcw7FN;

		public FemSolverModel m;

		private static _003C_003Ec__DisplayClass8_0 CDW6dNI7U1sk815nYt0H;

		internal int o2xGPbJ4eUO(int i)
		{
			while (nrWGPvcw7FN[i] != i)
			{
				nrWGPvcw7FN[i] = nrWGPvcw7FN[nrWGPvcw7FN[i]];
				i = nrWGPvcw7FN[i];
			}
			return i;
		}

		internal static bool c7Rcb4I7L1oqfHrhOD8j()
		{
			return CDW6dNI7U1sk815nYt0H == null;
		}
	}

	private static object rUSQcV6FYGbZKiyMDfaS;

	public static List<FemElement> zKmN8X7NgVl(FemSolverModel femSolverModel_0, Dictionary<string, double> dictionary_0)
	{
		_003C_003Ec__DisplayClass0_0 CS_0024_003C_003E8__locals98 = new _003C_003Ec__DisplayClass0_0();
		CS_0024_003C_003E8__locals98.m = femSolverModel_0;
		CS_0024_003C_003E8__locals98.ceNGZQ6DsgP = dictionary_0;
		CS_0024_003C_003E8__locals98.m.I16NWZjLyMo.Clear();
		if (CS_0024_003C_003E8__locals98.ceNGZQ6DsgP.Values.Concat(CS_0024_003C_003E8__locals98.m.QBWNWRMVfiI.Values).Any((double v) => !caHN8ut6Phf(v)) || CS_0024_003C_003E8__locals98.m.Loads.Any((FemFrameLoad l) => !l.JndNSqJn3ot.IsFinite || !l.End.IsFinite || !l.Force.IsFinite || !l.GGQNSghhbA2.IsFinite || !l.Moment.IsFinite || !l.FVBNSa2htGn.IsFinite) || CS_0024_003C_003E8__locals98.m.matNWcob2df.Any((FemPanelLoad l) => !l.Force.IsFinite || l.p6eNSYPPZgd.Any((HtVec v) => !v.IsFinite)))
		{
			throw new InvalidOperationException("Tải hoặc hệ số tải không hữu hạn.");
		}
		if (CS_0024_003C_003E8__locals98.m.Supports.Any((FemSupport s) => s.JaTNSzI5tB3.Any((double v) => !caHN8ut6Phf(v) || v < 0.0)) || CS_0024_003C_003E8__locals98.m.Nodes.Any((FemNode n) => n.hpTNSjIAPIk.Any((double v) => !caHN8ut6Phf(v) || v < 0.0)))
		{
			throw new InvalidOperationException("Độ cứng gối phải hữu hạn và không âm.");
		}
		if (CS_0024_003C_003E8__locals98.m.M8eNWPrEdSO < 0)
		{
			CS_0024_003C_003E8__locals98.m.M8eNWPrEdSO = CS_0024_003C_003E8__locals98.m.Nodes.Count;
		}
		if (CS_0024_003C_003E8__locals98.m.Nodes.Count > CS_0024_003C_003E8__locals98.m.M8eNWPrEdSO)
		{
			CS_0024_003C_003E8__locals98.m.Nodes.RemoveRange(CS_0024_003C_003E8__locals98.m.M8eNWPrEdSO, CS_0024_003C_003E8__locals98.m.Nodes.Count - CS_0024_003C_003E8__locals98.m.M8eNWPrEdSO);
		}
		foreach (FemNode node2 in CS_0024_003C_003E8__locals98.m.Nodes)
		{
			Array.Clear(node2.U, 0, 6);
			Array.Clear(node2.svaNScdluyq, 0, 6);
		}
		List<FemElement> list = FemShellMeshBuilder.UkjN8xM3TQo(CS_0024_003C_003E8__locals98.m);
		xVqN8Sgim3N(CS_0024_003C_003E8__locals98.m, list);
		QJFN8WwWMsw(CS_0024_003C_003E8__locals98.m, list);
		if (list.Count != 0)
		{
			int num = CS_0024_003C_003E8__locals98.m.Nodes.Count * 6;
			Dictionary<int, double>[] array = (from _ in Enumerable.Range(0, num)
				select new Dictionary<int, double>()).ToArray();
			CS_0024_003C_003E8__locals98.HOLGZ69DXkg = new double[num];
			HashSet<int> hashSet = new HashSet<int>(list.SelectMany((FemElement e) => e.Nodes));
			List<(HtVec, HtVec, HtVec, string)> list2 = new List<(HtVec, HtVec, HtVec, string)>();
			double num2 = CS_0024_003C_003E8__locals98.ceNGZQ6DsgP.Sum((KeyValuePair<string, double> c) => c.Value * ((!CS_0024_003C_003E8__locals98.m.QBWNWRMVfiI.TryGetValue(c.Key, out var value6)) ? 0.0 : value6));
			using (List<FemElement>.Enumerator enumerator2 = list.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					_003C_003Ec__DisplayClass0_0 lCkGZ7KWKhK = CS_0024_003C_003E8__locals98;
					FemElement QClGZuA6l99 = enumerator2.Current;
					if (QClGZuA6l99.Member == null)
					{
						if (QClGZuA6l99.Panel == null)
						{
							continue;
						}
						FemPanel p = QClGZuA6l99.Panel;
						FemElementFactory.BlONWkVxBqR(QClGZuA6l99, new HtVec(0.0, 0.0, (0.0 - num2) * p.Thickness * p.B0yNSI3XRve));
						HtVec jbPGZ1i2qMr = QClGZuA6l99.Nodes.Select((int i) => lCkGZ7KWKhK.m.Nodes[i].P).Aggregate(default, (HtVec a, HtVec htVec28) => a + htVec28) / 4.0;
						foreach (FemPanelLoad load in lCkGZ7KWKhK.m.matNWcob2df.Where((FemPanelLoad l) => l.PanelId == p.Id && lCkGZ7KWKhK.urBGZJYZ23o(l.Case) != 0.0))
						{
							List<HtVec> list3 = (from v in load.DvKNSk3UHtR
								select QClGZuA6l99.T1eNWf7k3HS(v - jbPGZ1i2qMr) into v
								select new HtVec(v.X, v.Y)).ToList();
							bool flag = load.jqrNSAuhW2D.Any((List<HtVec> h) => FemShellMeshBuilder.P59N8nUXeaX(default, (from v in h
								select QClGZuA6l99.T1eNWf7k3HS(v - jbPGZ1i2qMr) into v
								select new HtVec(v.X, v.Y)).ToList()));
							bool flag2 = list3.Count == 0 || load.DvKNSk3UHtR.Count == p.Uq3NS2pXvGq.Count;
							if (!flag && (flag2 || FemShellMeshBuilder.P59N8nUXeaX(default, list3)))
							{
								FemElementFactory.GwiNWAWlhYP(QClGZuA6l99, (HtVec local) => load.sZ5NSo67Tbj(lCkGZ7KWKhK.m.Nodes[QClGZuA6l99.Nodes[0]].P + QClGZuA6l99.gJ0NWSTWacu[0] * local.X + QClGZuA6l99.gJ0NWSTWacu[1] * local.Y) * lCkGZ7KWKhK.urBGZJYZ23o(load.Case));
							}
						}
					}
					else
					{
						HtVec htVec = new HtVec(0.0, 0.0, (0.0 - num2) * QClGZuA6l99.Member.Section.A * QClGZuA6l99.Member.Section.J8oNSb60Vdb);
						FemElementFactory.B2sNWEW0AiV(QClGZuA6l99, htVec, htVec, default, default);
					}
				}
			}
			using (IEnumerator<FemFrameLoad> enumerator4 = CS_0024_003C_003E8__locals98.m.Loads.Where((FemFrameLoad l) => CS_0024_003C_003E8__locals98.urBGZJYZ23o(l.Case) != 0.0).GetEnumerator())
			{
				while (enumerator4.MoveNext())
				{
					_003C_003Ec__DisplayClass0_0 OknGZFL5MJ0 = CS_0024_003C_003E8__locals98;
					FemFrameLoad load2 = enumerator4.Current;
					double num3 = OknGZFL5MJ0.urBGZJYZ23o(load2.Case);
					if (!load2.lNJNSK8uVjR)
					{
						double length = (load2.End - load2.JndNSqJn3ot).Length;
						if (!(length >= 0.002))
						{
							continue;
						}
						FemMember aK7GZdFxCV7 = OknGZFL5MJ0.m.Members.FirstOrDefault((FemMember femMember2) => femMember2.Id == load2.PqZNSOVyZdB);
						if (aK7GZdFxCV7 == null || aK7GZdFxCV7.DFFNSQLGvUO)
						{
							HtVec htVec2 = (load2.JndNSqJn3ot + load2.End) * 0.5;
							HtVec b = (load2.End - load2.JndNSqJn3ot).Unit();
							FemMember femMember = null;
							double num4 = 0.35;
							foreach (FemMember item in OknGZFL5MJ0.m.Members.Where((FemMember mb) => !mb.DFFNSQLGvUO))
							{
								HtVec p2 = OknGZFL5MJ0.m.Nodes[item.p8INSwraEM3].P;
								HtVec htVec3 = OknGZFL5MJ0.m.Nodes[item.End].P - p2;
								double length2 = htVec3.Length;
								if (!(length2 < 1E-06) && !(Math.Abs((htVec3 / length2).Dot(b)) < 0.85))
								{
									double num5 = Math.Max(0.0, Math.Min(1.0, (htVec2 - p2).Dot(htVec3) / (length2 * length2)));
									HtVec htVec4 = p2 + htVec3 * num5;
									double length3 = (htVec2 - htVec4).Length;
									if (length3 < num4)
									{
										num4 = length3;
										femMember = item;
									}
								}
							}
							if (femMember != null)
							{
								aK7GZdFxCV7 = femMember;
							}
						}
						if (aK7GZdFxCV7 == null || aK7GZdFxCV7.DFFNSQLGvUO)
						{
							List<(int, double)> list4 = new List<(int, double)>();
							for (int num6 = 0; num6 < OknGZFL5MJ0.m.Nodes.Count; num6++)
							{
								if (FemShellMeshBuilder.GoPN8VN33cc(OknGZFL5MJ0.m.Nodes[num6].P, load2.JndNSqJn3ot, load2.End, out var double_))
								{
									list4.Add((num6, double_));
								}
							}
							list4 = list4.OrderBy(((int Node, double T) v) => v.T).ToList();
							double num7 = 0.0;
							for (int num8 = 0; num8 < list4.Count - 1; num8++)
							{
								(int, double) tuple = list4[num8];
								(int, double) tuple2 = list4[num8 + 1];
								double num9 = (tuple2.Item2 - tuple.Item2) * length;
								if (num9 >= 0.002)
								{
									HtVec nlbGPLrSlYL = (OknGZFL5MJ0.m.Nodes[tuple.Item1].P + OknGZFL5MJ0.m.Nodes[tuple2.Item1].P) / 2.0;
									if (list.Any((FemElement e) => e.Panel != null && PmEN884Sat9(e, (List<FemNode>)(object)OknGZFL5MJ0.m, nlbGPLrSlYL)))
									{
										HtVec htVec5 = (load2.Force * (1.0 - tuple.Item2) + load2.GGQNSghhbA2 * tuple.Item2) * num3;
										HtVec htVec6 = (load2.Force * (1.0 - tuple2.Item2) + load2.GGQNSghhbA2 * tuple2.Item2) * num3;
										HtVec htVec7 = (load2.Moment * (1.0 - tuple.Item2) + load2.FVBNSa2htGn * tuple.Item2) * num3;
										HtVec htVec8 = (load2.Moment * (1.0 - tuple2.Item2) + load2.FVBNSa2htGn * tuple2.Item2) * num3;
										OknGZFL5MJ0.UnaGZbVVvLB(tuple.Item1, (htVec5 * 2.0 + htVec6) * (num9 / 6.0), (htVec7 * 2.0 + htVec8) * (num9 / 6.0));
										OknGZFL5MJ0.UnaGZbVVvLB(tuple2.Item1, (htVec5 + htVec6 * 2.0) * (num9 / 6.0), (htVec7 + htVec8 * 2.0) * (num9 / 6.0));
										num7 += num9;
									}
								}
							}
							if (!(Math.Abs(num7 - length) > 0.002))
							{
								continue;
							}
							double num10 = Math.Max(0.0, (length - num7) / length);
							int num11 = 8;
							double num12 = length * num10 / 8.0;
							for (int num13 = 0; num13 < num11; num13++)
							{
								double num14 = ((double)num13 + 0.5) / (double)num11;
								HtVec iiNGPeR6rc6 = load2.JndNSqJn3ot * (1.0 - num14) + load2.End * num14;
								HtVec htVec9 = (load2.Force * (1.0 - num14) + load2.GGQNSghhbA2 * num14) * (num3 * num12);
								HtVec htVec10 = (load2.Moment * (1.0 - num14) + load2.FVBNSa2htGn * num14) * (num3 * num12);
								FemElement femElement2 = list.FirstOrDefault((FemElement e) => e.Panel != null && PmEN884Sat9(e, (List<FemNode>)(object)OknGZFL5MJ0.m, iiNGPeR6rc6));
								if (femElement2 == null || femElement2.Nodes.Length == 0)
								{
									int num15 = -1;
									double num16 = double.MaxValue;
									for (int num17 = 0; num17 < OknGZFL5MJ0.m.Nodes.Count; num17++)
									{
										if (hashSet.Contains(num17))
										{
											double length4 = (OknGZFL5MJ0.m.Nodes[num17].P - iiNGPeR6rc6).Length;
											if (length4 < num16)
											{
												num16 = length4;
												num15 = num17;
											}
										}
									}
									if (num15 >= 0)
									{
										OknGZFL5MJ0.UnaGZbVVvLB(num15, htVec9, htVec10);
									}
								}
								else
								{
									double num18 = 1.0 / (double)femElement2.Nodes.Length;
									int[] nodes = femElement2.Nodes;
									foreach (int node in nodes)
									{
										OknGZFL5MJ0.UnaGZbVVvLB(node, htVec9 * num18, htVec10 * num18);
									}
								}
							}
							OknGZFL5MJ0.m.Warnings.Add("Duong tai tu do (" + load2.Case + ") da duoc quy doi noi suy ve nut san/khung gan nhat.");
							continue;
						}
						double num20 = 0.0;
						HtVec b2 = load2.End - load2.JndNSqJn3ot;
						double num21 = Math.Max(1E-12, b2.Dot(b2));
						foreach (FemElement item2 in list.Where((FemElement e) => e.Member == aK7GZdFxCV7))
						{
							HtVec p3 = OknGZFL5MJ0.m.Nodes[item2.Nodes[0]].P;
							HtVec htVec11 = OknGZFL5MJ0.m.Nodes[item2.Nodes[1]].P - p3;
							double length5 = item2.Length;
							double lr7GPHmyVxU;
							if (!(length5 < 1E-09))
							{
								HtVec htVec12 = htVec11 / length5;
								double val = (load2.JndNSqJn3ot - p3).Dot(htVec12);
								double val2 = (load2.End - p3).Dot(htVec12);
								double num22 = Math.Max(0.0, Math.Min(val, val2));
								double num23 = Math.Min(length5, Math.Max(val, val2));
								double num24 = num23 - num22;
								if (!(num24 <= 1E-05))
								{
									HtVec htVec13 = p3 + htVec12 * num22;
									HtVec htVec14 = p3 + htVec12 * num23;
									double double_2 = Math.Max(0.0, Math.Min(1.0, (htVec13 - load2.JndNSqJn3ot).Dot(b2) / num21));
									double double_3 = Math.Max(0.0, Math.Min(1.0, (htVec14 - load2.JndNSqJn3ot).Dot(b2) / num21));
									lr7GPHmyVxU = num24 / length5 * num3;
									FemElementFactory.B2sNWEW0AiV(item2, KgDN81Mr8oE(load2.Force, load2.GGQNSghhbA2, double_2), KgDN81Mr8oE(load2.Force, load2.GGQNSghhbA2, double_3), KgDN81Mr8oE(load2.Moment, load2.FVBNSa2htGn, double_2), KgDN81Mr8oE(load2.Moment, load2.FVBNSa2htGn, double_3));
									num20 += num24;
								}
							}
							HtVec KgDN81Mr8oE(HtVec htVec28, HtVec htVec29, double num86)
							{
								return (htVec28 * (1.0 - num86) + htVec29 * num86) * lr7GPHmyVxU;
							}
						}
						if (num20 <= 1E-06)
						{
							OknGZFL5MJ0.m.Warnings.Add($"Tai duong {load2.Case} chua khop hoan toan voi phan tu dam {aK7GZdFxCV7.Name}.");
						}
						continue;
					}
					if (load2.PqZNSOVyZdB > 0)
					{
						FemMember Hv7GPs5pse2 = OknGZFL5MJ0.m.Members.FirstOrDefault((FemMember femMember2) => femMember2.Id == load2.PqZNSOVyZdB && !femMember2.DFFNSQLGvUO);
						if (Hv7GPs5pse2 != null)
						{
							List<FemElement> list5 = list.Where((FemElement el) => el.Member == Hv7GPs5pse2).ToList();
							int num25 = -1;
							double num26 = 0.002;
							foreach (FemElement item3 in list5)
							{
								int[] nodes = item3.Nodes;
								foreach (int num27 in nodes)
								{
									double length6 = (OknGZFL5MJ0.m.Nodes[num27].P - load2.JndNSqJn3ot).Length;
									if (!(length6 >= num26))
									{
										num26 = length6;
										num25 = num27;
									}
								}
							}
							if (num25 >= 0)
							{
								OknGZFL5MJ0.UnaGZbVVvLB(num25, load2.Force * num3, load2.Moment * num3);
								continue;
							}
							FemElement femElement3 = null;
							double double_4 = 0.0;
							double num28 = 0.35;
							foreach (FemElement item4 in list5)
							{
								HtVec p4 = OknGZFL5MJ0.m.Nodes[item4.Nodes[0]].P;
								HtVec htVec15 = OknGZFL5MJ0.m.Nodes[item4.Nodes[1]].P - p4;
								double num29 = htVec15.Dot(htVec15);
								if (!(num29 < 1E-12))
								{
									double num30 = Math.Max(0.0, Math.Min(1.0, (load2.JndNSqJn3ot - p4).Dot(htVec15) / num29));
									HtVec htVec16 = p4 + htVec15 * num30;
									double length7 = (load2.JndNSqJn3ot - htVec16).Length;
									if (length7 < num28)
									{
										num28 = length7;
										femElement3 = item4;
										double_4 = num30;
									}
								}
							}
							if (femElement3 != null)
							{
								depN82K6wtO(femElement3, double_4, load2.Force * num3, load2.Moment * num3);
								continue;
							}
						}
					}
					int WKoGPVNSWK5 = OknGZFL5MJ0.m.Nodes.FindIndex((FemNode femNode4) => (femNode4.P - load2.JndNSqJn3ot).Length < 0.002);
					if (WKoGPVNSWK5 < 0 || !hashSet.Contains(WKoGPVNSWK5))
					{
						list2.Add((load2.JndNSqJn3ot, load2.Force * num3, load2.Moment * num3, load2.Case));
						continue;
					}
					bool flag3 = OknGZFL5MJ0.m.VlXNWTSDJuM.Any((FemSolverDiaphragm d) => d.aWFNSu3x6ks && Math.Abs(d.Z - load2.JndNSqJn3ot.Z) < 0.25);
					bool flag4 = list.Where((FemElement el) => Enumerable.Contains(el.Nodes, WKoGPVNSWK5)).All((FemElement el) => el.Panel != null && !el.Panel.rv5NSyLgrw8);
					if (!(!flag3 & flag4) || !(Math.Abs(load2.Moment.Z) > 1E-09))
					{
						OknGZFL5MJ0.UnaGZbVVvLB(WKoGPVNSWK5, load2.Force * num3, load2.Moment * num3);
					}
					else
					{
						list2.Add((load2.JndNSqJn3ot, load2.Force * num3, load2.Moment * num3, load2.Case));
					}
				}
			}
			foreach (FemElement item5 in list)
			{
				item5.cmFNWIejKE7();
				int num31 = item5.F.Length;
				double[,] array2 = SuoN85xfs3u(item5, (List<FemNode>)(object)CS_0024_003C_003E8__locals98.m);
				double[,] array3 = new double[num31, num31];
				for (int num32 = 0; num32 < num31; num32++)
				{
					for (int num33 = 0; num33 < num31; num33++)
					{
						for (int num34 = num33 / 3 * 3; num34 < num33 / 3 * 3 + 3; num34++)
						{
							array3[num32, num33] += item5.K[num32, num34] * array2[num34, num33];
						}
					}
				}
				for (int num35 = 0; num35 < num31; num35++)
				{
					int num36 = item5.Nodes[num35 / 6] * 6 + num35 % 6;
					for (int num37 = num35 / 3 * 3; num37 < num35 / 3 * 3 + 3; num37++)
					{
						CS_0024_003C_003E8__locals98.HOLGZ69DXkg[num36] += array2[num37, num35] * item5.F[num37];
					}
					for (int num38 = 0; num38 < num31; num38++)
					{
						double num39 = 0.0;
						for (int num40 = num35 / 3 * 3; num40 < num35 / 3 * 3 + 3; num40++)
						{
							num39 += array2[num40, num35] * array3[num40, num38];
						}
						if (Math.Abs(num39) >= 1E-16)
						{
							int key = item5.Nodes[num38 / 6] * 6 + num38 % 6;
							array[num36][key] = ((!array[num36].TryGetValue(key, out var value)) ? 0.0 : value) + num39;
						}
					}
				}
			}
			int[] array4 = new int[CS_0024_003C_003E8__locals98.m.Nodes.Count];
			for (int num41 = 0; num41 < array4.Length; num41++)
			{
				array4[num41] = -1;
			}
			List<FemSolverDiaphragm> list6 = CS_0024_003C_003E8__locals98.m.VlXNWTSDJuM.Where((FemSolverDiaphragm d) => d?.aWFNSu3x6ks ?? false).ToList();
			CS_0024_003C_003E8__locals98.wwrGZr2BeP7 = new List<WiHHPZGZxkVOObb7opyQ>();
			if (list6.Count > 0)
			{
				Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
				for (int num42 = 0; num42 < CS_0024_003C_003E8__locals98.m.Nodes.Count; num42++)
				{
					if (!hashSet.Contains(num42))
					{
						continue;
					}
					FemNode femNode = CS_0024_003C_003E8__locals98.m.Nodes[num42];
					if (!XGZN80svDX8((HtVec[])(object)femNode) || femNode.Fixed[0] || femNode.Fixed[1] || femNode.Fixed[5] || femNode.hpTNSjIAPIk[0] != 0.0 || femNode.hpTNSjIAPIk[1] != 0.0 || femNode.hpTNSjIAPIk[5] != 0.0)
					{
						continue;
					}
					int num43 = -1;
					double num44 = 0.15;
					for (int num45 = 0; num45 < list6.Count; num45++)
					{
						double num46 = Math.Abs(femNode.P.Z - list6[num45].Z);
						if (!(num46 >= num44))
						{
							num44 = num46;
							num43 = num45;
						}
					}
					if (num43 >= 0)
					{
						if (!dictionary.TryGetValue(num43, out var value2))
						{
							value2 = (dictionary[num43] = new List<int>());
						}
						value2.Add(num42);
					}
				}
				for (int num47 = 0; num47 < list6.Count; num47++)
				{
					if (!dictionary.TryGetValue(num47, out var value3) || value3.Count < 2)
					{
						continue;
					}
					int count = CS_0024_003C_003E8__locals98.wwrGZr2BeP7.Count;
					CS_0024_003C_003E8__locals98.wwrGZr2BeP7.Add(new WiHHPZGZxkVOObb7opyQ
					{
						GmGGZmKHhnl = list6[num47],
						fuRGZjiFPrW = value3
					});
					foreach (int item6 in value3)
					{
						array4[item6] = count;
					}
				}
			}
			foreach (StoryDiaphragmLoad item7 in CS_0024_003C_003E8__locals98.m.hUcNW38kPi4.Where((StoryDiaphragmLoad s) => s != null && CS_0024_003C_003E8__locals98.urBGZJYZ23o(s.LoadCase) != 0.0))
			{
				double num48 = CS_0024_003C_003E8__locals98.urBGZJYZ23o(item7.LoadCase);
				double num49 = item7.Fx * num48;
				double num50 = item7.Fy * num48;
				double num51 = item7.Mz * num48;
				WiHHPZGZxkVOObb7opyQ wiHHPZGZxkVOObb7opyQ = CS_0024_003C_003E8__locals98.b6WGZBLduHR(item7.Z, item7.Story);
				if (wiHHPZGZxkVOObb7opyQ == null)
				{
					if (!bppN8yVIPKT((List<FemNode>)(object)CS_0024_003C_003E8__locals98.m, array, CS_0024_003C_003E8__locals98.HOLGZ69DXkg, hashSet, item7.Z, item7.UseAutoCenter, item7.X, item7.Y, num49, num50, num51))
					{
						CS_0024_003C_003E8__locals98.m.Warnings.Add($"Tai tang {item7.LoadCase} tai Z={item7.Z:F2}m khong tim thay nut chiu luc.");
					}
				}
				else
				{
					double num52 = ((!item7.UseAutoCenter) ? item7.X : ((FemSolverDiaphragm)wiHHPZGZxkVOObb7opyQ.GmGGZmKHhnl).lSmNS8TcAp1);
					double num53 = ((!item7.UseAutoCenter) ? item7.Y : ((FemSolverDiaphragm)wiHHPZGZxkVOObb7opyQ.GmGGZmKHhnl).wpmNS53b8AT);
					wiHHPZGZxkVOObb7opyQ.HCbGZ3qMRxM += num49;
					wiHHPZGZxkVOObb7opyQ.mq4GZZNHJuv += num50;
					wiHHPZGZxkVOObb7opyQ.aAnGZPROWGJ += num51 - num49 * (num53 - ((FemSolverDiaphragm)wiHHPZGZxkVOObb7opyQ.GmGGZmKHhnl).wpmNS53b8AT) + num50 * (num52 - ((FemSolverDiaphragm)wiHHPZGZxkVOObb7opyQ.GmGGZmKHhnl).lSmNS8TcAp1);
				}
			}
			foreach (var item8 in list2)
			{
				var (htVec_, htVec17, htVec18, _) = item8;
				if (!(Math.Abs(htVec17.Z) <= 1E-12) || Math.Abs(htVec18.X) > 1E-12 || Math.Abs(htVec18.Y) > 1E-12)
				{
					int num54 = l7XN8fDpwkL((List<FemNode>)(object)CS_0024_003C_003E8__locals98.m, hashSet, htVec_, 0.25);
					if (num54 < 0)
					{
						num54 = l7XN8fDpwkL((List<FemNode>)(object)CS_0024_003C_003E8__locals98.m, hashSet, htVec_, double.MaxValue);
					}
					if (num54 >= 0)
					{
						CS_0024_003C_003E8__locals98.UnaGZbVVvLB(num54, new HtVec(0.0, 0.0, htVec17.Z), new HtVec(htVec18.X, htVec18.Y));
					}
				}
				WiHHPZGZxkVOObb7opyQ wiHHPZGZxkVOObb7opyQ2 = CS_0024_003C_003E8__locals98.b6WGZBLduHR(htVec_.Z, -1);
				if (wiHHPZGZxkVOObb7opyQ2 == null)
				{
					if (!bppN8yVIPKT((List<FemNode>)(object)CS_0024_003C_003E8__locals98.m, array, CS_0024_003C_003E8__locals98.HOLGZ69DXkg, hashSet, htVec_.Z, bool_0: false, htVec_.X, htVec_.Y, htVec17.X, htVec17.Y, htVec18.Z))
					{
						int num55 = NhtN8IXrMAQ((List<FemNode>)(object)CS_0024_003C_003E8__locals98.m, hashSet, htVec_, double.MaxValue, out var double_5);
						if (num55 >= 0)
						{
							CS_0024_003C_003E8__locals98.UnaGZbVVvLB(num55, new HtVec(htVec17.X, htVec17.Y), new HtVec(0.0, 0.0, htVec18.Z));
							CS_0024_003C_003E8__locals98.m.Warnings.Add($"Tai diem {item8.Item4} duoc quy ve nut chiu luc gan nhat (d={double_5:F2}m).");
						}
					}
				}
				else
				{
					wiHHPZGZxkVOObb7opyQ2.HCbGZ3qMRxM += htVec17.X;
					wiHHPZGZxkVOObb7opyQ2.mq4GZZNHJuv += htVec17.Y;
					wiHHPZGZxkVOObb7opyQ2.aAnGZPROWGJ += htVec18.Z - htVec17.X * (htVec_.Y - ((FemSolverDiaphragm)wiHHPZGZxkVOObb7opyQ2.GmGGZmKHhnl).wpmNS53b8AT) + htVec17.Y * (htVec_.X - ((FemSolverDiaphragm)wiHHPZGZxkVOObb7opyQ2.GmGGZmKHhnl).lSmNS8TcAp1);
				}
			}
			int[] array5 = new int[num];
			int[] array6 = new int[num];
			double[] array7 = new double[num];
			double[] array8 = new double[num];
			bool[] array9 = new bool[num];
			for (int num56 = 0; num56 < num; num56++)
			{
				array5[num56] = -1;
				array6[num56] = -1;
			}
			double[] array10 = new double[num];
			int num57 = 0;
			for (int num58 = 0; num58 < num; num58++)
			{
				int num59 = num58 / 6;
				int num60 = num58 % 6;
				FemNode femNode2 = CS_0024_003C_003E8__locals98.m.Nodes[num59];
				array10[num58] = femNode2.hpTNSjIAPIk[num60];
				double num61 = ((!array[num58].TryGetValue(num58, out var value4)) ? 0.0 : value4);
				if (femNode2.Fixed[num60])
				{
					continue;
				}
				if (array4[num59] < 0 || (num60 != 0 && num60 != 1 && num60 != 5))
				{
					if (num61 + array10[num58] >= 1E-12)
					{
						array5[num58] = num57++;
						array7[num58] = 1.0;
					}
					else if (Math.Abs(CS_0024_003C_003E8__locals98.HOLGZ69DXkg[num58]) > 1E-08)
					{
						throw new InvalidOperationException($"Nút {num59 + 1}, DOF {num60 + 1}: có tải nhưng không có độ cứng/liên kết.");
					}
				}
				else
				{
					array9[num58] = true;
				}
			}
			if (CS_0024_003C_003E8__locals98.m.Nodes.Any((FemNode femNode4) => femNode4.Fixed.Any((bool v) => v) || femNode4.hpTNSjIAPIk.Any((double v) => v > 0.0)))
			{
				int num62 = num57;
				foreach (WiHHPZGZxkVOObb7opyQ item9 in CS_0024_003C_003E8__locals98.wwrGZr2BeP7)
				{
					item9.HQsGZNuF1fW = num62++;
					item9.sMRGZcDpfmK = num62++;
					item9.a4HGZTmRX6V = num62++;
					foreach (int item10 in item9.fuRGZjiFPrW)
					{
						HtVec p5 = CS_0024_003C_003E8__locals98.m.Nodes[item10].P;
						double num63 = p5.X - ((FemSolverDiaphragm)item9.GmGGZmKHhnl).lSmNS8TcAp1;
						double num64 = p5.Y - ((FemSolverDiaphragm)item9.GmGGZmKHhnl).wpmNS53b8AT;
						int num65 = item10 * 6;
						int num66 = item10 * 6 + 1;
						int num67 = item10 * 6 + 5;
						array5[num65] = item9.HQsGZNuF1fW;
						array7[num65] = 1.0;
						array6[num65] = item9.a4HGZTmRX6V;
						array8[num65] = 0.0 - num64;
						array5[num66] = item9.sMRGZcDpfmK;
						array7[num66] = 1.0;
						array6[num66] = item9.a4HGZTmRX6V;
						array8[num66] = num63;
						array5[num67] = item9.a4HGZTmRX6V;
						array7[num67] = 1.0;
					}
				}
				CS_0024_003C_003E8__locals98.T4GGZXgO6yS = (from _ in Enumerable.Range(0, num62)
					select new Dictionary<int, double>()).ToArray();
				double[] array11 = new double[num62];
				for (int num68 = 0; num68 < num; num68++)
				{
					int num69 = array5[num68];
					if (num69 < 0)
					{
						continue;
					}
					int num70 = array6[num68];
					double num71 = array7[num68];
					double num72 = array8[num68];
					array11[num69] += num71 * CS_0024_003C_003E8__locals98.HOLGZ69DXkg[num68];
					if (num70 >= 0)
					{
						array11[num70] += num72 * CS_0024_003C_003E8__locals98.HOLGZ69DXkg[num68];
					}
					if (!(array10[num68] <= 0.0))
					{
						CS_0024_003C_003E8__locals98.TnrGZhn7402(num69, num69, num71 * num71 * array10[num68]);
						if (num70 >= 0)
						{
							CS_0024_003C_003E8__locals98.TnrGZhn7402(num69, num70, num71 * num72 * array10[num68]);
							CS_0024_003C_003E8__locals98.TnrGZhn7402(num70, num69, num72 * num71 * array10[num68]);
							CS_0024_003C_003E8__locals98.TnrGZhn7402(num70, num70, num72 * num72 * array10[num68]);
						}
					}
					foreach (KeyValuePair<int, double> item11 in array[num68])
					{
						int key2 = item11.Key;
						int num73 = array5[key2];
						if (num73 < 0)
						{
							continue;
						}
						int num74 = array6[key2];
						double num75 = array7[key2];
						double num76 = array8[key2];
						double value5 = item11.Value;
						CS_0024_003C_003E8__locals98.TnrGZhn7402(num69, num73, num71 * value5 * num75);
						if (num74 >= 0)
						{
							CS_0024_003C_003E8__locals98.TnrGZhn7402(num69, num74, num71 * value5 * num76);
						}
						if (num70 >= 0)
						{
							CS_0024_003C_003E8__locals98.TnrGZhn7402(num70, num73, num72 * value5 * num75);
							if (num74 >= 0)
							{
								CS_0024_003C_003E8__locals98.TnrGZhn7402(num70, num74, num72 * value5 * num76);
							}
						}
					}
				}
				foreach (WiHHPZGZxkVOObb7opyQ item12 in CS_0024_003C_003E8__locals98.wwrGZr2BeP7)
				{
					array11[item12.HQsGZNuF1fW] += item12.HCbGZ3qMRxM;
					array11[item12.sMRGZcDpfmK] += item12.mq4GZZNHJuv;
					array11[item12.a4HGZTmRX6V] += item12.aAnGZPROWGJ;
				}
				double[] array12;
				if (num62 <= 0)
				{
					array12 = Array.Empty<double>();
					CS_0024_003C_003E8__locals98.m.y8KNWwmDgQF = 0.0;
				}
				else
				{
					array12 = SparseMatrixSolver.qEYN84IeKsK(CS_0024_003C_003E8__locals98.T4GGZXgO6yS, array11, out var double_6);
					CS_0024_003C_003E8__locals98.m.y8KNWwmDgQF = double_6;
				}
				CS_0024_003C_003E8__locals98.Ir8GZ0ECuuC = new double[num];
				for (int num77 = 0; num77 < num; num77++)
				{
					int num78 = array5[num77];
					if (num78 >= 0)
					{
						double num79 = array7[num77] * array12[num78];
						int num80 = array6[num77];
						if (num80 >= 0)
						{
							num79 += array8[num77] * array12[num80];
						}
						CS_0024_003C_003E8__locals98.Ir8GZ0ECuuC[num77] = num79;
					}
				}
				double[] array13 = new double[num];
				for (int num81 = 0; num81 < num; num81++)
				{
					if (!array9[num81])
					{
						array13[num81] = array[num81].Sum((KeyValuePair<int, double> kv) => kv.Value * CS_0024_003C_003E8__locals98.Ir8GZ0ECuuC[kv.Key]) - CS_0024_003C_003E8__locals98.HOLGZ69DXkg[num81];
					}
					else
					{
						array13[num81] = 0.0;
					}
				}
				CS_0024_003C_003E8__locals98.m.ydvNWQTuM4l = (CS_0024_003C_003E8__locals98.m.jOcNW6uEPre = (CS_0024_003C_003E8__locals98.m.tKwNWrUhEei = (CS_0024_003C_003E8__locals98.m.DlGNWXKOoS4 = default)));
				for (int num82 = 0; num82 < CS_0024_003C_003E8__locals98.m.Nodes.Count; num82++)
				{
					FemNode femNode3 = CS_0024_003C_003E8__locals98.m.Nodes[num82];
					HtVec htVec19 = default;
					HtVec htVec20 = default;
					HtVec htVec21 = default;
					HtVec htVec22 = default;
					HtVec htVec23 = default;
					HtVec htVec24 = default;
					for (int num83 = 0; num83 < 3; num83++)
					{
						htVec19 += femNode3.Q3UNSNrVQEQ[num83] * CS_0024_003C_003E8__locals98.HOLGZ69DXkg[6 * num82 + num83];
						htVec20 += femNode3.Q3UNSNrVQEQ[num83] * CS_0024_003C_003E8__locals98.HOLGZ69DXkg[6 * num82 + num83 + 3];
						htVec21 += femNode3.Q3UNSNrVQEQ[num83] * array13[6 * num82 + num83];
						htVec22 += femNode3.Q3UNSNrVQEQ[num83] * array13[6 * num82 + num83 + 3];
						htVec23 += femNode3.Q3UNSNrVQEQ[num83] * CS_0024_003C_003E8__locals98.Ir8GZ0ECuuC[6 * num82 + num83];
						htVec24 += femNode3.Q3UNSNrVQEQ[num83] * CS_0024_003C_003E8__locals98.Ir8GZ0ECuuC[6 * num82 + num83 + 3];
					}
					femNode3.U = new double[6] { htVec23.X, htVec23.Y, htVec23.Z, htVec24.X, htVec24.Y, htVec24.Z };
					femNode3.svaNScdluyq = new double[6] { htVec21.X, htVec21.Y, htVec21.Z, htVec22.X, htVec22.Y, htVec22.Z };
					CS_0024_003C_003E8__locals98.m.ydvNWQTuM4l += htVec19;
					CS_0024_003C_003E8__locals98.m.tKwNWrUhEei += htVec20 + femNode3.P.Cross(htVec19);
					CS_0024_003C_003E8__locals98.m.jOcNW6uEPre += htVec21;
					CS_0024_003C_003E8__locals98.m.DlGNWXKOoS4 += htVec22 + femNode3.P.Cross(htVec21);
				}
				foreach (WiHHPZGZxkVOObb7opyQ item13 in CS_0024_003C_003E8__locals98.wwrGZr2BeP7)
				{
					HtVec htVec25 = new HtVec(item13.HCbGZ3qMRxM, item13.mq4GZZNHJuv);
					HtVec htVec26 = new HtVec(0.0, 0.0, item13.aAnGZPROWGJ);
					HtVec htVec27 = new HtVec(((FemSolverDiaphragm)item13.GmGGZmKHhnl).lSmNS8TcAp1, ((FemSolverDiaphragm)item13.GmGGZmKHhnl).wpmNS53b8AT, ((FemSolverDiaphragm)item13.GmGGZmKHhnl).Z);
					CS_0024_003C_003E8__locals98.m.ydvNWQTuM4l += htVec25;
					CS_0024_003C_003E8__locals98.m.tKwNWrUhEei += htVec26 + htVec27.Cross(htVec25);
				}
				{
					foreach (FemElement item14 in list)
					{
						double[,] array14 = SuoN85xfs3u(item14, (List<FemNode>)(object)CS_0024_003C_003E8__locals98.m);
						item14.zpyNW1g9ier = new double[item14.F.Length];
						for (int num84 = 0; num84 < item14.F.Length; num84++)
						{
							for (int num85 = num84 / 3 * 3; num85 < num84 / 3 * 3 + 3; num85++)
							{
								item14.zpyNW1g9ier[num84] += array14[num84, num85] * CS_0024_003C_003E8__locals98.Ir8GZ0ECuuC[item14.Nodes[num85 / 6] * 6 + num85 % 6];
							}
						}
						item14.VruNWyb9iu2();
					}
					return list;
				}
			}
			throw new InvalidOperationException("Mô hình chưa có điều kiện biên. Gán gối trong Revit trước khi phân tích.");
		}
		throw new InvalidOperationException("Mô hình không có phần tử chịu lực.");
	}

	private static bool XGZN80svDX8(HtVec[] htVec_0)
	{
		if (((FemNode)(object)htVec_0).Q3UNSNrVQEQ != null && ((FemNode)(object)htVec_0).Q3UNSNrVQEQ.Length >= 3)
		{
			if ((((FemNode)(object)htVec_0).Q3UNSNrVQEQ[0] - new HtVec(1.0, 0.0)).Length >= 1E-06 || !((((FemNode)(object)htVec_0).Q3UNSNrVQEQ[1] - new HtVec(0.0, 1.0)).Length < 1E-06))
			{
				return false;
			}
			return (((FemNode)(object)htVec_0).Q3UNSNrVQEQ[2] - new HtVec(0.0, 0.0, 1.0)).Length < 1E-06;
		}
		return false;
	}

	private static void depN82K6wtO(FemElement femElement_0, double double_0, HtVec htVec_0, HtVec htVec_1)
	{
		double_0 = Math.Max(0.0, Math.Min(1.0, double_0));
		HtVec htVec = femElement_0.T1eNWf7k3HS(htVec_0);
		HtVec htVec2 = femElement_0.T1eNWf7k3HS(htVec_1);
		double T0IGPM90t0G = femElement_0.Length;
		femElement_0.F[0] += (1.0 - double_0) * htVec.X;
		femElement_0.F[6] += double_0 * htVec.X;
		femElement_0.F[3] += (1.0 - double_0) * htVec2.X;
		femElement_0.F[9] += double_0 * htVec2.X;
		DdaN87qSFtq(new int[4] { 1, 5, 7, 11 }, femElement_0.CrjNW5DRGde, htVec.Y, htVec2.Z, 1.0);
		DdaN87qSFtq(new int[4] { 2, 4, 8, 10 }, femElement_0.II1NWurcfvl, htVec.Z, 0.0 - htVec2.Y, -1.0);
		void DdaN87qSFtq(object object_1, double num2, double num6, double num7, double num5)
		{
			double num = 1.0 + num2;
			double num3 = double_0 * double_0;
			double num4 = num3 * double_0;
			double[] array = new double[4]
			{
				(1.0 - 3.0 * num3 + 2.0 * num4 + num2 * (1.0 - double_0)) / num,
				T0IGPM90t0G * (double_0 - 2.0 * num3 + num4 + num2 * (double_0 - num3) * 0.5) / num,
				(3.0 * num3 - 2.0 * num4 + num2 * double_0) / num,
				T0IGPM90t0G * (0.0 - num3 + num4 - num2 * (double_0 - num3) * 0.5) / num
			};
			double[] array2 = new double[4]
			{
				6.0 * (num3 - double_0) / (T0IGPM90t0G * num),
				(1.0 - 4.0 * double_0 + 3.0 * num3 + num2 * (1.0 - double_0)) / num,
				-6.0 * (num3 - double_0) / (T0IGPM90t0G * num),
				(-2.0 * double_0 + 3.0 * num3 + num2 * double_0) / num
			};
			for (int i = 0; i < 4; i++)
			{
				femElement_0.F[((int[])object_1)[i]] += ((i % 2 != 0) ? num5 : 1.0) * (array[i] * num6 + array2[i] * num7);
			}
		}
	}

	private static int l7XN8fDpwkL(List<FemNode> list_0, HashSet<int> hashSet_0, HtVec htVec_0, double double_0)
	{
		double double_1;
		return NhtN8IXrMAQ(list_0, hashSet_0, htVec_0, double_0, out double_1);
	}

	private static int NhtN8IXrMAQ(List<FemNode> list_0, HashSet<int> hashSet_0, HtVec htVec_0, double double_0, out double double_1)
	{
		int result = -1;
		double_1 = double.MaxValue;
		foreach (int item in hashSet_0)
		{
			if (double_0 >= double.MaxValue || !(Math.Abs(((FemSolverModel)(object)list_0).Nodes[item].P.Z - htVec_0.Z) >= double_0))
			{
				double length = (((FemSolverModel)(object)list_0).Nodes[item].P - htVec_0).Length;
				if (length < double_1)
				{
					double_1 = length;
					result = item;
				}
			}
		}
		return result;
	}

	private static bool bppN8yVIPKT(List<FemNode> list_0, object object_1, object object_2, HashSet<int> hashSet_0, double double_0, bool bool_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < ((FemSolverModel)(object)list_0).Nodes.Count; i++)
		{
			if (hashSet_0.Contains(i) && !(Math.Abs(((FemSolverModel)(object)list_0).Nodes[i].P.Z - double_0) >= 0.25))
			{
				list.Add(i);
				FemNode femNode = ((FemSolverModel)(object)list_0).Nodes[i];
				if (!femNode.Fixed[0] || !femNode.Fixed[1])
				{
					list2.Add(i);
				}
			}
		}
		List<int> list3 = ((list2.Count <= 0) ? list : list2);
		if (list3.Count != 0)
		{
			int count = list3.Count;
			double[] array = new double[count];
			double[] array2 = new double[count];
			double num = 0.0;
			double num2 = 0.0;
			for (int j = 0; j < count; j++)
			{
				int num3 = list3[j];
				FemNode femNode2 = ((FemSolverModel)(object)list_0).Nodes[num3];
				int num4 = num3 * 6;
				double num5 = ((!((Dictionary<int, double>)((object[])object_1)[num4]).TryGetValue(num4, out double value)) ? 0.0 : value);
				double num6 = ((!((Dictionary<int, double>)((object[])object_1)[num4 + 1]).TryGetValue(num4 + 1, out double value2)) ? 0.0 : value2);
				if (!XGZN80svDX8((HtVec[])(object)femNode2))
				{
					num6 = (num5 = 0.5 * (num5 + num6));
				}
				array[j] = ((!femNode2.Fixed[0]) ? Math.Max(1E-06, num5) : 0.0);
				array2[j] = ((!femNode2.Fixed[1]) ? Math.Max(1E-06, num6) : 0.0);
				num += array[j];
				num2 += array2[j];
			}
			if (!(num > 1E-12))
			{
				for (int k = 0; k < count; k++)
				{
					array[k] = 1.0;
				}
				num = count;
			}
			if (!(num2 > 1E-12))
			{
				for (int l = 0; l < count; l++)
				{
					array2[l] = 1.0;
				}
				num2 = count;
			}
			double num7 = 0.0;
			double num8 = 0.0;
			for (int m = 0; m < count; m++)
			{
				HtVec p = ((FemSolverModel)(object)list_0).Nodes[list3[m]].P;
				num7 += array[m] * p.Y;
				num8 += array2[m] * p.X;
			}
			double num9 = num8 / num2;
			double num10 = num7 / num;
			double num11 = ((!bool_0) ? double_1 : num9);
			double num12 = ((!bool_0) ? double_2 : num10);
			double num13 = double_5 - double_3 * (num12 - num10) + double_4 * (num11 - num9);
			double num14 = 0.0;
			for (int n = 0; n < count; n++)
			{
				HtVec p2 = ((FemSolverModel)(object)list_0).Nodes[list3[n]].P;
				double num15 = p2.X - num9;
				double num16 = p2.Y - num10;
				num14 += array[n] * num16 * num16 + array2[n] * num15 * num15;
			}
			for (int num17 = 0; num17 < count; num17++)
			{
				int num18 = list3[num17];
				FemNode femNode3 = ((FemSolverModel)(object)list_0).Nodes[num18];
				double num19 = double_3 * (array[num17] / num);
				double num20 = double_4 * (array2[num17] / num2);
				if (!(num14 <= 1E-09) && Math.Abs(num13) > 1E-12)
				{
					double num21 = femNode3.P.X - num9;
					double num22 = femNode3.P.Y - num10;
					num19 += (0.0 - num13) * (array[num17] * num22 / num14);
					num20 += num13 * (array2[num17] * num21 / num14);
				}
				HtVec htVec = new HtVec(num19, num20);
				for (int num23 = 0; num23 < 3; num23++)
				{
					((double[])object_2)[num18 * 6 + num23] += htVec.Dot(femNode3.Q3UNSNrVQEQ[num23]);
				}
			}
			return true;
		}
		return false;
	}

	private static void xVqN8Sgim3N(FemSolverModel femSolverModel_0, List<FemElement> list_0)
	{
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>(list_0.SelectMany((FemElement e) => e.Nodes));
		foreach (FemSupport support in femSolverModel_0.Supports)
		{
			Dictionary<int, double> J3CGPN1YrNV = new Dictionary<int, double>();
			if (support.Kind != 0)
			{
				if (support.Kind != 1)
				{
					foreach (FemElement kCmGPZyp62R in list_0.Where((FemElement e) => e.Panel != null))
					{
						HtVec a7BGPP4brM3 = kCmGPZyp62R.Nodes.Select((int i) => femSolverModel_0.Nodes[i].P).Aggregate(default, (HtVec htVec5, HtVec htVec6) => htVec5 + htVec6) / 4.0;
						List<HtVec> list = support.S16NStV6GDI.Select((HtVec v) => kCmGPZyp62R.T1eNWf7k3HS(v - a7BGPP4brM3)).ToList();
						if (list.Any((HtVec p) => Math.Abs(p.Z) > 0.002) || !FemShellMeshBuilder.P59N8nUXeaX(default, list))
						{
							continue;
						}
						double num = 1.0 / Math.Sqrt(3.0);
						double[] array = new double[2]
						{
							0.0 - num,
							num
						};
						foreach (double r in array)
						{
							double[] array2 = new double[2]
							{
								0.0 - num,
								num
							};
							foreach (double s in array2)
							{
								FemElementFactory.Shape(kCmGPZyp62R.Points, r, s, out var n, out var _, out var _, out var det, out var _);
								for (int num4 = 0; num4 < 4; num4++)
								{
									GjEN8ODFO0o(kCmGPZyp62R.Nodes[num4], n[num4] * det);
								}
							}
						}
					}
				}
				else
				{
					for (int num5 = 0; num5 < support.S16NStV6GDI.Count - 1; num5++)
					{
						HtVec a = support.S16NStV6GDI[num5];
						HtVec b = support.S16NStV6GDI[num5 + 1];
						List<(FemNode, int)> list2 = (from v in femSolverModel_0.Nodes.Select((FemNode p, int i) => (p: p, i: i))
							where FemShellMeshBuilder.GoPN8VN33cc(v.p.P, a, b, out var _)
							orderby (v.p.P - a).Length
							select v).ToList();
						for (int num6 = 0; num6 < list2.Count - 1; num6++)
						{
							double length = (list2[num6 + 1].Item1.P - list2[num6].Item1.P).Length;
							GjEN8ODFO0o(list2[num6].Item2, length / 2.0);
							GjEN8ODFO0o(list2[num6 + 1].Item2, length / 2.0);
						}
					}
					if (J3CGPN1YrNV.Count == 0 && hashSet2.Count > 0)
					{
						for (int num7 = 0; num7 < support.S16NStV6GDI.Count - 1; num7++)
						{
							HtVec htVec = support.S16NStV6GDI[num7];
							HtVec htVec2 = support.S16NStV6GDI[num7 + 1];
							int num8 = -1;
							int num9 = -1;
							double num10 = double.MaxValue;
							double num11 = double.MaxValue;
							foreach (int item in hashSet2)
							{
								double length2 = (femSolverModel_0.Nodes[item].P - htVec).Length;
								if (!(length2 >= num10))
								{
									num10 = length2;
									num8 = item;
								}
								double length3 = (femSolverModel_0.Nodes[item].P - htVec2).Length;
								if (length3 < num11)
								{
									num11 = length3;
									num9 = item;
								}
							}
							if (num8 >= 0 && num9 >= 0 && num10 < 0.6 && num11 < 0.6)
							{
								double length4 = (htVec2 - htVec).Length;
								GjEN8ODFO0o(num8, length4 / 2.0);
								GjEN8ODFO0o(num9, length4 / 2.0);
							}
						}
					}
				}
			}
			else
			{
				int num12 = femSolverModel_0.Nodes.FindIndex((FemNode femNode) => (femNode.P - support.S16NStV6GDI[0]).Length < 0.002);
				if (num12 < 0 || !hashSet2.Contains(num12))
				{
					HtVec htVec3 = support.S16NStV6GDI[0];
					int num13 = -1;
					double num14 = double.MaxValue;
					foreach (int item2 in hashSet2)
					{
						double length5 = (femSolverModel_0.Nodes[item2].P - htVec3).Length;
						if (length5 < num14)
						{
							num14 = length5;
							num13 = item2;
						}
					}
					if (num13 >= 0 && num14 < Math.Max(femSolverModel_0.MeshSize * 2.0, 0.6))
					{
						GjEN8ODFO0o(num13, 1.0);
					}
				}
				else
				{
					GjEN8ODFO0o(num12, 1.0);
				}
			}
			if (J3CGPN1YrNV.Count != 0)
			{
				foreach (KeyValuePair<int, double> item3 in J3CGPN1YrNV)
				{
					FemNode hleGPJowaaP = femSolverModel_0.Nodes[item3.Key];
					if (!hashSet.Contains(item3.Key) || !Enumerable.Range(0, 3).Any((int i) => (hleGPJowaaP.Q3UNSNrVQEQ[i] - support.ifENWVQWcgL[i]).Length > 1E-06))
					{
						if (hashSet.Add(item3.Key))
						{
							hleGPJowaaP.Fixed = new bool[6];
							hleGPJowaaP.hpTNSjIAPIk = new double[6];
						}
						hleGPJowaaP.Q3UNSNrVQEQ = support.ifENWVQWcgL;
						for (int num15 = 0; num15 < 6; num15++)
						{
							ref bool reference = ref hleGPJowaaP.Fixed[num15];
							reference |= support.Fixed[num15];
							hleGPJowaaP.hpTNSjIAPIk[num15] += item3.Value * support.JaTNSzI5tB3[num15];
						}
						continue;
					}
					throw new InvalidOperationException("Nhiều gối khác hệ trục tại cùng một nút chưa được hỗ trợ.");
				}
			}
			else
			{
				HtVec htVec4 = ((support.S16NStV6GDI.Count <= 0) ? default(HtVec) : support.S16NStV6GDI[0]);
				femSolverModel_0.Warnings.Add($"Dieu kien bien tai ({htVec4.X:F2}, {htVec4.Y:F2}, {htVec4.Z:F2}) khong tim thay nut luoi phu hop.");
			}
			void GjEN8ODFO0o(int int_0, double double_0)
			{
				J3CGPN1YrNV[int_0] = (J3CGPN1YrNV.TryGetValue(int_0, out var value) ? value : 0.0) + double_0;
			}
		}
	}

	private static void QJFN8WwWMsw(FemSolverModel femSolverModel_0, List<FemElement> list_0)
	{
		_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals14 = new _003C_003Ec__DisplayClass8_0();
		CS_0024_003C_003E8__locals14.m = femSolverModel_0;
		bool flag = false;
		int num = 0;
		CS_0024_003C_003E8__locals14.nrWGPvcw7FN = Enumerable.Range(0, CS_0024_003C_003E8__locals14.m.Nodes.Count).ToArray();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (FemElement item in list_0)
		{
			int[] nodes = item.Nodes;
			foreach (int num2 in nodes)
			{
				CS_0024_003C_003E8__locals14.nrWGPvcw7FN[CS_0024_003C_003E8__locals14.o2xGPbJ4eUO(num2)] = CS_0024_003C_003E8__locals14.o2xGPbJ4eUO(item.Nodes[0]);
				hashSet.Add(num2);
			}
		}
		foreach (IGrouping<int, int> item2 in hashSet.GroupBy((int num11) =>
		{
			while (CS_0024_003C_003E8__locals14.nrWGPvcw7FN[num11] != num11)
			{
				CS_0024_003C_003E8__locals14.nrWGPvcw7FN[num11] = CS_0024_003C_003E8__locals14.nrWGPvcw7FN[CS_0024_003C_003E8__locals14.nrWGPvcw7FN[num11]];
				num11 = CS_0024_003C_003E8__locals14.nrWGPvcw7FN[num11];
			}
			return num11;
		}))
		{
			_003C_003Ec__DisplayClass8_0 JspGPhVecrs = CS_0024_003C_003E8__locals14;
			List<int> list = item2.ToList();
			HtVec bKDGPGgdDnC = JspGPhVecrs.m.Nodes[list[0]].P;
			double num3 = Math.Max(1.0, list.Max((int index) => (JspGPhVecrs.m.Nodes[index].P - bKDGPGgdDnC).Length));
			List<double[]> list2 = new List<double[]>();
			foreach (int item3 in list)
			{
				FemNode femNode = JspGPhVecrs.m.Nodes[item3];
				for (int num4 = 0; num4 < 6; num4++)
				{
					if (!femNode.Fixed[num4] && femNode.hpTNSjIAPIk[num4] <= 0.0)
					{
						continue;
					}
					HtVec htVec = femNode.Q3UNSNrVQEQ[num4 % 3];
					HtVec htVec2 = ((num4 >= 3) ? default(HtVec) : htVec);
					HtVec htVec3 = ((num4 >= 3) ? htVec : ((femNode.P - bKDGPGgdDnC) / num3).Cross(htVec));
					double[] array = new double[6] { htVec2.X, htVec2.Y, htVec2.Z, htVec3.X, htVec3.Y, htVec3.Z };
					foreach (double[] item4 in list2)
					{
						double num5 = 0.0;
						for (int num6 = 0; num6 < 6; num6++)
						{
							num5 += item4[num6] * array[num6];
						}
						for (int num7 = 0; num7 < 6; num7++)
						{
							array[num7] -= num5 * item4[num7];
						}
					}
					double num8 = Math.Sqrt(array.Sum((double v) => v * v));
					if (!(num8 <= 1E-08))
					{
						for (int num9 = 0; num9 < 6; num9++)
						{
							array[num9] /= num8;
						}
						list2.Add(array);
					}
				}
			}
			if (list2.Count >= 6)
			{
				continue;
			}
			flag = true;
			HashSet<int> nodes2 = new HashSet<int>(list);
			string issue = $"Nhóm tại nút FEM {list[0] + 1}: thiếu {6 - list2.Count} ràng buộc chuyển động cứng";
			using IEnumerator<IGrouping<string, FemElement>> enumerator5 = (from e in list_0
				where nodes2.Contains(e.Nodes[0])
				group e by (e.Member == null) ? ("P" + e.Panel.Id) : ("M" + e.Member.Id)).GetEnumerator();
			FemModelIssue femModelIssue;
			object obj;
			int num10;
			HtVec p;
			List<FemModelIssue> i16NWZjLyMo;
			for (; enumerator5.MoveNext(); femModelIssue.Name = (string)obj, femModelIssue.NodeNumber = num10 + 1, femModelIssue.X = p.X, femModelIssue.Y = p.Y, femModelIssue.Z = p.Z, femModelIssue.Issue = issue, i16NWZjLyMo.Add(femModelIssue))
			{
				FemElement femElement2 = enumerator5.Current.First();
				num10 = femElement2.Nodes[0];
				p = JspGPhVecrs.m.Nodes[num10].P;
				num++;
				i16NWZjLyMo = JspGPhVecrs.m.I16NWZjLyMo;
				femModelIssue = new FemModelIssue
				{
					ElementId = (femElement2.Member?.Id ?? femElement2.Panel.Id),
					Kind = ((femElement2.Panel != null) ? "Sàn/tấm" : ((femElement2.Member.Column == null) ? "Dầm" : "Cột"))
				};
				FemMember? member = femElement2.Member;
				if (member != null)
				{
					obj = member.Name;
					if (obj != null)
					{
						continue;
					}
				}
				else
				{
					obj = null;
				}
				obj = femElement2.Panel.Name;
			}
		}
		if (flag)
		{
			string text = $"Có {num} phần tử thuộc nhóm thiếu ràng buộc chuyển động cứng/gối tựa. Xem tab 'Kiểm tra & Tìm phần tử'.";
			if (!CS_0024_003C_003E8__locals14.m.Warnings.Contains(text))
			{
				CS_0024_003C_003E8__locals14.m.Warnings.Add(text);
			}
			throw new InvalidOperationException(text);
		}
	}

	public static bool PmEN884Sat9(object object_1, List<FemNode> list_0, HtVec htVec_0)
	{
		HtVec htVec = ((FemElement)object_1).T1eNWf7k3HS(htVec_0 - ((FemSolverModel)(object)list_0).Nodes[((FemElement)object_1).Nodes[0]].P);
		if (Math.Abs(htVec.Z) >= 0.002)
		{
			return false;
		}
		return FemShellMeshBuilder.P59N8nUXeaX(new HtVec(htVec.X, htVec.Y), ((FemElement)object_1).Points.Select((HtVec v) => new HtVec(v.X, v.Y)).ToList());
	}

	private static double[,] SuoN85xfs3u(object object_1, List<FemNode> list_0)
	{
		int num = ((FemElement)object_1).F.Length;
		double[,] array = new double[num, num];
		for (int i = 0; i < ((FemElement)object_1).Nodes.Length; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				for (int k = 0; k < 3; k++)
				{
					for (int l = 0; l < 3; l++)
					{
						array[6 * i + 3 * j + k, 6 * i + 3 * j + l] = ((FemElement)object_1).gJ0NWSTWacu[k].Dot(((FemSolverModel)(object)list_0).Nodes[((FemElement)object_1).Nodes[i]].Q3UNSNrVQEQ[l]);
					}
				}
			}
		}
		return array;
	}

	[CompilerGenerated]
	internal static bool caHN8ut6Phf(double double_0)
	{
		if (!double.IsNaN(double_0))
		{
			return !double.IsInfinity(double_0);
		}
		return false;
	}

	internal static bool a0WQKs6FdNy66PxXaFom()
	{
		return rUSQcV6FYGbZKiyMDfaS == null;
	}
}
