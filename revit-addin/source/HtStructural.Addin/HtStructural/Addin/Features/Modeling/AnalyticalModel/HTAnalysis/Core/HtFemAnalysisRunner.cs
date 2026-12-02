using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

internal static class HtFemAnalysisRunner
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public FemSolverModel m;

		private static _003C_003Ec__DisplayClass7_0 V8MPYgIO2AUUpcaw56o7;

		internal int Bf2GJeaYEm5(HtNode n)
		{
			return m.AddNode(new HtVec(n.X, n.Y, n.Z));
		}

		internal static bool biNwsvIOfycbffaRBA4R()
		{
			return V8MPYgIO2AUUpcaw56o7 == null;
		}
	}

	private static object N6IvFd6YnQofWoTjPtGx;

	public static void tpmN8YRlftp(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string string_0)
	{
		FemSolverModel model = yju4XAN5B8vaWQyoLta7_0.FemModel ?? AwFN5nfovyq(yju4XAN5B8vaWQyoLta7_0);
		if (!yju4XAN5B8vaWQyoLta7_0.CaseResultsCache.TryGetValue(string_0, out var value))
		{
			HtRevitLoadCombination htRevitLoadCombination = yju4XAN5B8vaWQyoLta7_0.RevitCombinations.FirstOrDefault((HtRevitLoadCombination c) => c.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
			bool num = htRevitLoadCombination?.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase) ?? false;
			bool flag = num;
			if (!num && model.Combinations.TryGetValue(string_0, out var value2))
			{
				flag = string.Equals(value2.Type, "Envelope", StringComparison.OrdinalIgnoreCase) || string.Equals(value2.Type, "1", StringComparison.OrdinalIgnoreCase);
			}
			if (!flag && string_0.StartsWith("BAO", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			if (!flag)
			{
				Dictionary<string, double> dictionary_ = model.JbBNWj5qtRG(string_0);
				if (yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Any((HtRevitLoadCase c) => c.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase)) || ((htRevitLoadCombination == null || htRevitLoadCombination.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase)) && (!model.Combinations.TryGetValue(string_0, out var value3) || string.Equals(value3.Type, "Envelope", StringComparison.OrdinalIgnoreCase))))
				{
					Clear(yju4XAN5B8vaWQyoLta7_0);
					bool flag2 = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Any((HtRevitLoadCase lc) => lc.IsSelfWeight || lc.SelfWeightMultiplier > 0.0);
					foreach (HtRevitLoadCase revitLoadCase in yju4XAN5B8vaWQyoLta7_0.RevitLoadCases)
					{
						if (!double.IsNaN(revitLoadCase.SelfWeightMultiplier) && !double.IsInfinity(revitLoadCase.SelfWeightMultiplier) && revitLoadCase.SelfWeightMultiplier >= 0.0)
						{
							bool flag3 = !flag2 && (revitLoadCase.Name.Equals("Dead", StringComparison.OrdinalIgnoreCase) || revitLoadCase.Name.Equals("SW", StringComparison.OrdinalIgnoreCase) || revitLoadCase.Name.Equals("TLBT", StringComparison.OrdinalIgnoreCase));
							double value4;
							if (revitLoadCase.IsSelfWeight | flag3)
							{
								value4 = ((revitLoadCase.SelfWeightMultiplier <= 0.0) ? 1.0 : revitLoadCase.SelfWeightMultiplier);
							}
							else
							{
								value4 = revitLoadCase.SelfWeightMultiplier;
							}
							model.QBWNWRMVfiI[revitLoadCase.Name] = value4;
							continue;
						}
						throw new InvalidOperationException("Hệ số tự trọng không hợp lệ: " + revitLoadCase.Name + ".");
					}
					List<FemElement> list = FemStaticSolver.zKmN8X7NgVl(model, model.JbBNWj5qtRG(string_0));
					foreach (IGrouping<FemMember, FemElement> item14 in from e in list
						where e.Member != null
						group e by e.Member)
					{
						FemMember key = item14.Key;
						List<HtStationForce> list2 = new List<HtStationForce>();
						if (key.Beam != null)
						{
							HtBeam b = key.Beam;
							List<FemElement> list3 = item14.OrderBy((FemElement e) => e.Offset).ToList();
							int count = list3.Count;
							List<(FemElement, double, double, double, double, double, double, double, double, double, double, double, double)> list4 = new List<(FemElement, double, double, double, double, double, double, double, double, double, double, double, double)>();
							for (int num2 = 0; num2 < count; num2++)
							{
								FemElement femElement2 = list3[num2];
								double[,] o9FNWWDuOEh = femElement2.O9FNWWDuOEh;
								double[] bjnNW8rWlr = femElement2.bjnNW8rWlr6;
								double[] array = new double[12];
								for (int num3 = 0; num3 < 12; num3++)
								{
									array[num3] = 0.0 - bjnNW8rWlr[num3];
									for (int num4 = 0; num4 < 12; num4++)
									{
										array[num3] += o9FNWWDuOEh[num3, num4] * femElement2.zpyNW1g9ier[num4];
									}
								}
								HtVec htVec = default;
								HtVec htVec2 = default;
								HtVec htVec3 = default;
								foreach (var item15 in femElement2.FFcNWqnc9b4)
								{
									HtVec htVec4 = (item15.Item2 - item15.Item1) / femElement2.Length;
									HtVec htVec5 = (item15.Item4 - item15.Item3) / femElement2.Length;
									htVec += item15.Item1 * femElement2.Length + htVec4 * (femElement2.Length * femElement2.Length / 2.0);
									htVec2 += item15.Item1 * (femElement2.Length * femElement2.Length / 2.0) + htVec4 * (femElement2.Length * femElement2.Length * femElement2.Length / 6.0);
									htVec3 += item15.Item3 * femElement2.Length + htVec5 * (femElement2.Length * femElement2.Length / 2.0);
								}
								double item = 0.0 - array[5];
								double item2 = 0.0 - array[5] + array[1] * femElement2.Length + htVec2.Y - htVec3.Z;
								double item3 = array[1];
								double item4 = array[1] + htVec.Y;
								double item5 = 0.0 - array[0];
								double item6 = 0.0 - array[0] - htVec.X;
								double item7 = 0.0 - array[4];
								double item8 = 0.0 - array[4] - array[2] * femElement2.Length - htVec2.Z - htVec3.Y;
								double item9 = array[2];
								double item10 = array[2] + htVec.Z;
								double item11 = 0.0 - array[3];
								double item12 = 0.0 - array[3] - htVec3.X;
								list4.Add((femElement2, item, item2, item3, item4, item5, item6, item7, item8, item9, item10, item11, item12));
							}
							int num5 = count + 1;
							double[] array2 = new double[num5];
							double[] array3 = new double[num5];
							double[] array4 = new double[num5];
							double[] array5 = new double[num5];
							double[] array6 = new double[num5];
							array6[0] = list3[0].Offset;
							array2[0] = list4[0].Item2;
							array3[0] = list4[0].Item8;
							array4[0] = list4[0].Item12;
							array5[0] = list4[0].Item6;
							for (int num6 = 1; num6 < count; num6++)
							{
								array6[num6] = list3[num6].Offset;
								array2[num6] = (list4[num6 - 1].Item3 + list4[num6].Item2) / 2.0;
								array3[num6] = (list4[num6 - 1].Item9 + list4[num6].Item8) / 2.0;
								array4[num6] = (list4[num6 - 1].Item13 + list4[num6].Item12) / 2.0;
								array5[num6] = (list4[num6 - 1].Item7 + list4[num6].Item6) / 2.0;
							}
							array6[count] = list3[count - 1].Offset + list3[count - 1].Length;
							array2[count] = list4[count - 1].Item3;
							array3[count] = list4[count - 1].Item9;
							array4[count] = list4[count - 1].Item13;
							array5[count] = list4[count - 1].Item7;
							for (int num7 = 0; num7 < count; num7++)
							{
								(FemElement, double, double, double, double, double, double, double, double, double, double, double, double) tuple = list4[num7];
								FemElement item13 = tuple.Item1;
								double num8 = array6[num7];
								double length = item13.Length;
								if (length <= 1E-06)
								{
									continue;
								}
								double num9 = array2[num7];
								double num10 = array2[num7 + 1];
								double num11 = array3[num7];
								double num12 = array3[num7 + 1];
								double num13 = array4[num7];
								double num14 = array4[num7 + 1];
								double num15 = array5[num7];
								double num16 = array5[num7 + 1];
								double num17 = num9 - tuple.Item2;
								double num18 = num10 - tuple.Item3;
								double num19 = num11 - tuple.Item8;
								double num20 = num12 - tuple.Item9;
								if (num7 > 0 && list2.Count > 0 && Math.Abs(tuple.Item4 - list4[num7 - 1].Item5) > 0.0001)
								{
									list2.Add(new HtStationForce(num8 + 1E-05, num9, tuple.Item4, num15)
									{
										M2 = num11,
										V3 = tuple.Item10,
										T = num13,
										IsMeshNode = true
									});
								}
								int num21 = 10;
								for (int num22 = ((num7 != 0) ? 1 : 0); num22 <= num21; num22++)
								{
									double num23 = (double)num22 * length / (double)num21;
									double x = num8 + num23;
									double num24 = num23 / length;
									double num25 = 0.0;
									double num26 = 0.0;
									double num27 = 0.0;
									double num28 = 0.0;
									double num29 = 0.0;
									double num30 = 0.0;
									foreach (var item16 in item13.FFcNWqnc9b4)
									{
										HtVec htVec6 = (item16.Item2 - item16.Item1) / length;
										HtVec htVec7 = (item16.Item4 - item16.Item3) / length;
										num25 += item16.Item1.Y * num23 + htVec6.Y * (num23 * num23 / 2.0);
										num26 += item16.Item1.Y * (num23 * num23 / 2.0) + htVec6.Y * (num23 * num23 * num23 / 6.0);
										num27 += item16.Item3.Z * num23 + htVec7.Z * (num23 * num23 / 2.0);
										num28 += item16.Item1.Z * num23 + htVec6.Z * (num23 * num23 / 2.0);
										num29 += item16.Item1.Z * (num23 * num23 / 2.0) + htVec6.Z * (num23 * num23 * num23 / 6.0);
										num30 += item16.Item3.Y * num23 + htVec7.Y * (num23 * num23 / 2.0);
									}
									double m = tuple.Item2 + tuple.Item4 * num23 + num26 - num27 + num17 * (1.0 - num24) + num18 * num24;
									double m2 = tuple.Item8 - tuple.Item10 * num23 - num29 - num30 + num19 * (1.0 - num24) + num20 * num24;
									double v = tuple.Item4 + num25;
									double v2 = tuple.Item10 + num28;
									double t = (1.0 - num24) * num13 + num24 * num14;
									double n = (1.0 - num24) * num15 + num24 * num16;
									bool isMeshNode = num22 == 0 || num22 == num21;
									list2.Add(new HtStationForce(x, m, v, n)
									{
										M2 = m2,
										V3 = v2,
										T = t,
										IsMeshNode = isMeshNode
									});
								}
							}
							b.Stations = list2;
							b.MleftCenter = ((list2.Count <= 0) ? 0.0 : list2.First().M3);
							b.MrightCenter = ((list2.Count <= 0) ? 0.0 : list2.Last().M3);
							double guCGPzsxOiG = 0.0;
							double xfxGRVOPUaa = 0.0;
							HtVec xo5GPpa9Y2S = model.Nodes[key.p8INSwraEM3].P;
							HtVec AQwGPt5jstY = model.Nodes[key.End].P;
							double num31 = AQwGPt5jstY.X - xo5GPpa9Y2S.X;
							double num32 = AQwGPt5jstY.Y - xo5GPpa9Y2S.Y;
							HtColumn htColumn = yju4XAN5B8vaWQyoLta7_0.Columns.FirstOrDefault((HtColumn c) =>
							{
								if (c.Story != b.Story && Math.Abs(c.Story - b.Story) > 1)
								{
									return false;
								}
								if (c.NTop != null && Math.Abs(c.NTop.X - xo5GPpa9Y2S.X) < 0.35 && !(Math.Abs(c.NTop.Y - xo5GPpa9Y2S.Y) >= 0.35))
								{
									return true;
								}
								return c.NBot != null && Math.Abs(c.NBot.X - xo5GPpa9Y2S.X) < 0.35 && Math.Abs(c.NBot.Y - xo5GPpa9Y2S.Y) < 0.35;
							});
							if (htColumn != null)
							{
								guCGPzsxOiG = OD0N5TtJD0i(htColumn, num31, num32);
							}
							else
							{
								guCGPzsxOiG = 0.0;
							}
							HtColumn htColumn2 = yju4XAN5B8vaWQyoLta7_0.Columns.FirstOrDefault((HtColumn c) =>
							{
								if (c.Story != b.Story && Math.Abs(c.Story - b.Story) > 1)
								{
									return false;
								}
								return (c.NTop != null && Math.Abs(c.NTop.X - AQwGPt5jstY.X) < 0.35 && Math.Abs(c.NTop.Y - AQwGPt5jstY.Y) < 0.35) || (c.NBot != null && !(Math.Abs(c.NBot.X - AQwGPt5jstY.X) >= 0.35) && Math.Abs(c.NBot.Y - AQwGPt5jstY.Y) < 0.35);
							});
							if (htColumn2 != null)
							{
								xfxGRVOPUaa = OD0N5TtJD0i(htColumn2, 0.0 - num31, 0.0 - num32);
							}
							else
							{
								xfxGRVOPUaa = 0.0;
							}
							guCGPzsxOiG = Math.Min(guCGPzsxOiG, b.L * 0.35);
							xfxGRVOPUaa = Math.Min(xfxGRVOPUaa, b.L * 0.35);
							b.ClipStart = guCGPzsxOiG;
							b.ClipEnd = xfxGRVOPUaa;
							b.Mleft = wUGN8drtE7K(list2, guCGPzsxOiG, (HtStationForce s) => s.M3);
							b.Mright = wUGN8drtE7K(list2, b.L - xfxGRVOPUaa, (HtStationForce s) => s.M3);
							b.Vleft = wUGN8drtE7K(list2, guCGPzsxOiG, (HtStationForce s) => s.V2);
							b.Vright = wUGN8drtE7K(list2, b.L - xfxGRVOPUaa, (HtStationForce s) => s.V2);
							b.MleftCenter = ((list2.Count <= 0) ? 0.0 : list2.First().M3);
							b.MrightCenter = ((list2.Count <= 0) ? 0.0 : list2.Last().M3);
							List<HtStationForce> list5 = list2.Where((HtStationForce s) => !(s.X < guCGPzsxOiG - 0.0001) && s.X <= b.L - xfxGRVOPUaa + 0.0001).ToList();
							if (list5.Count <= 0)
							{
								b.Mmid = ((list2.Count <= 0) ? 0.0 : list2.Max((HtStationForce s) => s.M3));
							}
							else
							{
								double num33 = list5.Max((HtStationForce s) => s.M3);
								double num34 = list5.Min((HtStationForce s) => s.M3);
								b.Mmid = ((num33 <= 0.0) ? num34 : num33);
							}
							b.Mmax = Math.Max(Math.Abs(b.Mleft), Math.Max(Math.Abs(b.Mmid), Math.Abs(b.Mright)));
							b.Vmax = Math.Max(Math.Abs(b.Vleft), Math.Abs(b.Vright));
							b.QTotal = item14.Sum((FemElement e) => e.FFcNWqnc9b4.Sum(((HtVec Q0, HtVec Q1, HtVec M0, HtVec M1) q) => 0.0 - (e.gJ0NWSTWacu[0] * q.Q0.X + e.gJ0NWSTWacu[1] * q.Q0.Y + e.gJ0NWSTWacu[2] * q.Q0.Z).Z - (e.gJ0NWSTWacu[0] * q.Q1.X + e.gJ0NWSTWacu[1] * q.Q1.Y + e.gJ0NWSTWacu[2] * q.Q1.Z).Z) * e.Length / 2.0) / b.L;
							b.DeformedPoints.Clear();
							int int_ = Math.Max(3, 12 / Math.Max(1, item14.Count()));
							foreach (FemElement item17 in item14.OrderBy((FemElement e) => e.Offset))
							{
								List<(HtVec, HtVec)> list6 = MV8N5VucAq5(item17, (List<FemNode>)(object)model, int_);
								for (int num35 = 0; num35 < list6.Count; num35++)
								{
									if (b.DeformedPoints.Count <= 0 || num35 != 0)
									{
										b.DeformedPoints.Add(list6[num35]);
									}
								}
							}
						}
						else
						{
							if (key.Column == null)
							{
								continue;
							}
							foreach (FemElement uQFGRLti779 in item14.OrderBy((FemElement e) => e.Offset))
							{
								double[,] o9FNWWDuOEh2 = uQFGRLti779.O9FNWWDuOEh;
								double[] bjnNW8rWlr2 = uQFGRLti779.bjnNW8rWlr6;
								double[] array7 = new double[12];
								for (int num36 = 0; num36 < 12; num36++)
								{
									array7[num36] = 0.0 - bjnNW8rWlr2[num36];
									for (int num37 = 0; num37 < 12; num37++)
									{
										array7[num36] += o9FNWWDuOEh2[num36, num37] * uQFGRLti779.zpyNW1g9ier[num37];
									}
								}
								foreach (double item18 in from result in (from num68 in (from i in Enumerable.Range(0, 21)
											select (double)i * uQFGRLti779.Length / 20.0).ToList()
										where !(num68 < 0.0) && num68 <= uQFGRLti779.Length
										select num68).Distinct()
									orderby result
									select result)
								{
									HtVec htVec8 = default;
									HtVec htVec9 = default;
									HtVec htVec10 = default;
									foreach (var item19 in uQFGRLti779.FFcNWqnc9b4)
									{
										HtVec htVec11 = (item19.Item2 - item19.Item1) / uQFGRLti779.Length;
										HtVec htVec12 = (item19.Item4 - item19.Item3) / uQFGRLti779.Length;
										htVec8 += item19.Item1 * item18 + htVec11 * (item18 * item18 / 2.0);
										htVec9 += item19.Item1 * (item18 * item18 / 2.0) + htVec11 * (item18 * item18 * item18 / 6.0);
										htVec10 += item19.Item3 * item18 + htVec12 * (item18 * item18 / 2.0);
									}
									double m3 = 0.0 - array7[5] + array7[1] * item18 + htVec9.Y - htVec10.Z;
									double v3 = array7[1] + htVec8.Y;
									double n2 = 0.0 - array7[0] - htVec8.X;
									double m4 = 0.0 - array7[4] - array7[2] * item18 - htVec9.Z - htVec10.Y;
									double v4 = array7[2] + htVec8.Z;
									double t2 = 0.0 - array7[3] - htVec10.X;
									HtStationForce htStationForce = new HtStationForce(uQFGRLti779.Offset + item18, m3, v3, n2)
									{
										M2 = m4,
										V3 = v4,
										T = t2
									};
									if (list2.Count <= 0 || !(Math.Abs(htStationForce.X - list2.Last().X) < 1E-06))
									{
										list2.Add(htStationForce);
										continue;
									}
									HtStationForce htStationForce2 = list2.Last();
									list2[list2.Count - 1] = new HtStationForce(htStationForce.X, (htStationForce2.M3 + htStationForce.M3) / 2.0, (htStationForce2.V2 + htStationForce.V2) / 2.0, (htStationForce2.N + htStationForce.N) / 2.0)
									{
										M2 = (htStationForce2.M2 + htStationForce.M2) / 2.0,
										V3 = (htStationForce2.V3 + htStationForce.V3) / 2.0,
										T = (htStationForce2.T + htStationForce.T) / 2.0
									};
								}
							}
							HtColumn column = key.Column;
							bool flag4;
							HtStationForce htStationForce3 = ((flag4 = model.Nodes[key.p8INSwraEM3].P.Z <= model.Nodes[key.End].P.Z) ? list2.First() : list2.Last());
							HtStationForce htStationForce4 = (flag4 ? list2.Last() : list2.First());
							double num38 = ((list2.Count <= 0) ? column.L : list2.Last().X);
							if (num38 <= 0.0001 && column.NBot != null && column.NTop != null)
							{
								num38 = Math.Sqrt(Math.Pow(column.NTop.X - column.NBot.X, 2.0) + Math.Pow(column.NTop.Y - column.NBot.Y, 2.0) + Math.Pow(column.NTop.Z - column.NBot.Z, 2.0));
							}
							if (!(num38 <= 0.0001))
							{
								column.L = num38;
							}
							double num39 = 0.0;
							HtVec htVec13 = ((!flag4) ? model.Nodes[key.p8INSwraEM3].P : model.Nodes[key.End].P);
							foreach (HtBeam beam in yju4XAN5B8vaWQyoLta7_0.Beams)
							{
								if (Math.Abs(beam.Story - column.Story) <= 1 && ((beam.N1 != null && !(Math.Abs(beam.N1.X - htVec13.X) >= 0.25) && Math.Abs(beam.N1.Y - htVec13.Y) < 0.25) || (beam.N2 != null && Math.Abs(beam.N2.X - htVec13.X) < 0.25 && Math.Abs(beam.N2.Y - htVec13.Y) < 0.25)) && beam.Height > num39)
								{
									num39 = beam.Height;
								}
							}
							num39 = (column.TopBeamH = Math.Min(num39, column.L * 0.35));
							double double_ = (flag4 ? Math.Max(0.0, column.L - num39) : Math.Min(column.L, num39));
							column.M3_top = wUGN8drtE7K(list2, double_, (HtStationForce s) => s.M3);
							column.M2_top = wUGN8drtE7K(list2, double_, (HtStationForce s) => s.M2);
							column.M3_bot = htStationForce3.M3;
							column.M2_bot = htStationForce3.M2;
							column.Mtop = Math.Max(Math.Abs(column.M3_top), Math.Abs(column.M2_top));
							column.Mbot = Math.Max(Math.Abs(column.M3_bot), Math.Abs(column.M2_bot));
							double num41 = Math.Max(0.2, column.L - num39);
							HtColumn htColumn3 = column;
							double v5;
							if (list2.Count > 0)
							{
								v5 = list2.First().V2;
							}
							else
							{
								v5 = ((num41 <= 0.0001) ? 0.0 : ((column.M3_top - column.M3_bot) / num41));
							}
							htColumn3.V2 = v5;
							HtColumn htColumn4 = column;
							double v6;
							if (list2.Count > 0)
							{
								v6 = list2.First().V3;
							}
							else
							{
								v6 = ((num41 <= 0.0001) ? 0.0 : ((column.M2_top - column.M2_bot) / num41));
							}
							htColumn4.V3 = v6;
							if (!(Math.Abs(column.V2) >= 1E-06) && num41 > 0.0001)
							{
								column.V2 = (column.M3_top - column.M3_bot) / num41;
							}
							if (!(Math.Abs(column.V3) >= 1E-06) && num41 > 0.0001)
							{
								column.V3 = (column.M2_top - column.M2_bot) / num41;
							}
							column.V = Math.Max(Math.Abs(column.V2), Math.Abs(column.V3));
							column.N_top = htStationForce4.N;
							column.N_bot = htStationForce3.N;
							column.N = ((Math.Abs(column.N_bot) < Math.Abs(column.N_top)) ? column.N_top : column.N_bot);
							column.Stations = new List<HtStationForce>(list2);
							column.DeformedPoints.Clear();
							int int_2 = Math.Max(10, 12 / Math.Max(1, item14.Count()));
							foreach (FemElement item20 in item14.OrderBy((FemElement e) => e.Offset))
							{
								List<(HtVec, HtVec)> list7 = MV8N5VucAq5(item20, (List<FemNode>)(object)model, int_2);
								for (int num42 = 0; num42 < list7.Count; num42++)
								{
									if (column.DeformedPoints.Count <= 0 || num42 != 0)
									{
										column.DeformedPoints.Add(list7[num42]);
									}
								}
							}
							if (!flag4)
							{
								column.DeformedPoints.Reverse();
							}
						}
					}
					int[] array8 = new int[4] { -1, 1, 1, -1 };
					int[] array9 = new int[4] { -1, -1, 1, 1 };
					foreach (FemElement item21 in list.Where((FemElement e) => e.Panel != null))
					{
						double[,] array10 = FemElementFactory.hEpNWoy4MKU((string)(object)item21.Panel);
						HtVec[] array11 = item21.Nodes.Select((int i) => model.Nodes[i].P).ToArray();
						HtVec htVec14 = item21.gJ0NWSTWacu[0];
						HtVec htVec15 = item21.gJ0NWSTWacu[1];
						HtVec localEz = ((item21.gJ0NWSTWacu.Length < 3) ? htVec14.Cross(htVec15).Unit() : item21.gJ0NWSTWacu[2]);
						bool rv5NSyLgrw;
						bool flag5 = (rv5NSyLgrw = item21.Panel.rv5NSyLgrw8) || Math.Abs(localEz.Z) < 0.98 || array11.Max((HtVec htVec17) => htVec17.Z) - array11.Min((HtVec htVec17) => htVec17.Z) > 0.05;
						double[] array12 = new double[4];
						double[] array13 = new double[4];
						double[] array14 = new double[4];
						double[] array15 = new double[4];
						double[] array16 = new double[4];
						double[] array17 = new double[4];
						double[,] array18;
						try
						{
							array18 = FemElementFactory.DyfNW4VpvYD(item21.Points, 0.0, 0.0);
						}
						catch
						{
							continue;
						}
						double[] array19 = new double[9];
						double[] array20 = new double[9];
						for (int num43 = 0; num43 < 9; num43++)
						{
							for (int num44 = 0; num44 < 24; num44++)
							{
								array19[num43] += array18[num43, num44] * item21.zpyNW1g9ier[num44];
							}
						}
						for (int num45 = 0; num45 < 9; num45++)
						{
							for (int num46 = 0; num46 < 9; num46++)
							{
								array20[num45] += array10[num45, num46] * array19[num46];
							}
						}
						double num47 = 0.0 - array20[3];
						double num48 = 0.0 - array20[4];
						double num49 = 0.0 - array20[5];
						double num50 = ((!flag5) ? (num47 * htVec14.X * htVec14.X + num48 * htVec15.X * htVec15.X + 2.0 * num49 * htVec14.X * htVec15.X) : num47);
						double num51 = (flag5 ? num48 : (num47 * htVec14.Y * htVec14.Y + num48 * htVec15.Y * htVec15.Y + 2.0 * num49 * htVec14.Y * htVec15.Y));
						double num52 = ((!flag5) ? (num47 * htVec14.X * htVec14.Y + num48 * htVec15.X * htVec15.Y + num49 * (htVec14.X * htVec15.Y + htVec15.X * htVec14.Y)) : num49);
						double f;
						double f2;
						double f3;
						if (rv5NSyLgrw && item21.Panel.Wall != null)
						{
							HtWall wall = item21.Panel.Wall;
							HtVec htVec16 = new HtVec(wall.X2 - wall.X1, wall.Y2 - wall.Y1);
							htVec16 = ((htVec16.Length <= 1E-06) ? htVec14 : htVec16.Unit());
							HtVec b2 = new HtVec(0.0, 0.0, 1.0);
							double num53 = htVec14.Dot(htVec16);
							double num54 = htVec14.Dot(b2);
							double num55 = htVec15.Dot(htVec16);
							double num56 = htVec15.Dot(b2);
							f = array20[0] * num53 * num53 + array20[1] * num55 * num55 + 2.0 * array20[2] * num53 * num55;
							f2 = array20[0] * num54 * num54 + array20[1] * num56 * num56 + 2.0 * array20[2] * num54 * num56;
							f3 = array20[0] * num53 * num54 + array20[1] * num55 * num56 + array20[2] * (num53 * num56 + num55 * num54);
						}
						else if (flag5)
						{
							f = array20[0];
							f2 = array20[1];
							f3 = array20[2];
						}
						else
						{
							f = array20[0] * htVec14.X * htVec14.X + array20[1] * htVec15.X * htVec15.X + 2.0 * array20[2] * htVec14.X * htVec15.X;
							f2 = array20[0] * htVec14.Y * htVec14.Y + array20[1] * htVec15.Y * htVec15.Y + 2.0 * array20[2] * htVec14.Y * htVec15.Y;
							f3 = array20[0] * htVec14.X * htVec14.Y + array20[1] * htVec15.X * htVec15.Y + array20[2] * (htVec14.X * htVec15.Y + htVec15.X * htVec14.Y);
						}
						double num57 = CiYN8p4t8S2(item21.Points);
						double num58 = ((num57 < 0.92) ? (0.577350269 * num57 * num57) : 1.0);
						for (int num59 = 0; num59 < 4; num59++)
						{
							double double_2 = (double)array8[num59] * num58;
							double double_3 = (double)array9[num59] * num58;
							array15[num59] = model.Nodes[item21.Nodes[num59]].U[2] * 1000.0;
							array16[num59] = model.Nodes[item21.Nodes[num59]].U[0] * 1000.0;
							array17[num59] = model.Nodes[item21.Nodes[num59]].U[1] * 1000.0;
							try
							{
								double[,] array21 = FemElementFactory.DyfNW4VpvYD(item21.Points, double_2, double_3);
								double[] array22 = new double[9];
								double[] array23 = new double[9];
								for (int num60 = 0; num60 < 9; num60++)
								{
									for (int num61 = 0; num61 < 24; num61++)
									{
										array22[num60] += array21[num60, num61] * item21.zpyNW1g9ier[num61];
									}
								}
								for (int num62 = 0; num62 < 9; num62++)
								{
									for (int num63 = 0; num63 < 9; num63++)
									{
										array23[num62] += array10[num62, num63] * array22[num63];
									}
								}
								double num64 = 0.0 - array23[3];
								double num65 = 0.0 - array23[4];
								double num66 = 0.0 - array23[5];
								array12[num59] = (flag5 ? num64 : (num64 * htVec14.X * htVec14.X + num65 * htVec15.X * htVec15.X + 2.0 * num66 * htVec14.X * htVec15.X));
								array13[num59] = ((!flag5) ? (num64 * htVec14.Y * htVec14.Y + num65 * htVec15.Y * htVec15.Y + 2.0 * num66 * htVec14.Y * htVec15.Y) : num65);
								array14[num59] = (flag5 ? num66 : (num64 * htVec14.X * htVec14.Y + num65 * htVec15.X * htVec15.Y + num66 * (htVec14.X * htVec15.Y + htVec15.X * htVec14.Y)));
							}
							catch
							{
								array12[num59] = num50;
								array13[num59] = num51;
								array14[num59] = num52;
							}
						}
						List<HtShellQuad> shellMesh = yju4XAN5B8vaWQyoLta7_0.ShellMesh;
						HtShellQuad htShellQuad = new HtShellQuad
						{
							Story = item21.Panel.Story,
							Bay = item21.Panel.Id,
							Z = array11.Average((HtVec htVec17) => htVec17.Z),
							Vertices = array11,
							P1 = (X: array11[0].X, Y: array11[0].Y),
							P2 = (X: array11[1].X, Y: array11[1].Y),
							P3 = (X: array11[2].X, Y: array11[2].Y),
							P4 = (X: array11[3].X, Y: array11[3].Y),
							Cx = array11.Average((HtVec htVec17) => htVec17.X),
							Cy = array11.Average((HtVec htVec17) => htVec17.Y),
							Uz = item21.Nodes.Average((int i) => model.Nodes[i].U[2]) * 1000.0,
							Mxx = num50,
							Myy = num51,
							Mxy = num52,
							Vxz = (flag5 ? array20[6] : (array20[6] * htVec14.X + array20[7] * htVec15.X)),
							Vyz = ((!flag5) ? (array20[6] * htVec14.Y + array20[7] * htVec15.Y) : array20[7]),
							F11 = f,
							F22 = f2,
							F12 = f3,
							IsWall = rv5NSyLgrw,
							WallId = (item21.Panel.Wall?.Id ?? 0)
						};
						HtWall? wall2 = item21.Panel.Wall;
						object obj3;
						if (wall2 != null)
						{
							obj3 = wall2.PierLabel;
							if (obj3 != null)
							{
								goto IL_26fa;
							}
						}
						else
						{
							obj3 = null;
						}
						obj3 = string.Empty;
						goto IL_26fa;
						IL_26fa:
						htShellQuad.PierLabel = (string)obj3;
						htShellQuad.LocalEx = htVec14;
						htShellQuad.LocalEy = htVec15;
						htShellQuad.LocalEz = localEz;
						htShellQuad.MxxNodes = array12;
						htShellQuad.MyyNodes = array13;
						htShellQuad.MxyNodes = array14;
						htShellQuad.UzNodes = array15;
						htShellQuad.UxNodes = array16;
						htShellQuad.UyNodes = array17;
						shellMesh.Add(htShellQuad);
					}
					re6N8tt4149(yju4XAN5B8vaWQyoLta7_0.ShellMesh, model);
					qbHN8zudDlR(yju4XAN5B8vaWQyoLta7_0, (List<FemNode>)(object)model);
					HtCaseResultSnapshot htCaseResultSnapshot = new HtCaseResultSnapshot
					{
						Residual = model.y8KNWwmDgQF,
						TotalForce = model.ydvNWQTuM4l,
						TotalReaction = model.jOcNW6uEPre,
						ShellMesh = new List<HtShellQuad>(yju4XAN5B8vaWQyoLta7_0.ShellMesh),
						PierForces = oeqN5M3D7dX(yju4XAN5B8vaWQyoLta7_0, (List<FemNode>)(object)model, list, string_0)
					};
					foreach (HtBeam beam2 in yju4XAN5B8vaWQyoLta7_0.Beams)
					{
						htCaseResultSnapshot.Beams.Add((beam2.Id, new List<HtStationForce>(beam2.Stations), beam2.Mleft, beam2.Mright, beam2.Mmid, beam2.Vleft, beam2.Vright, beam2.N, beam2.Mmax, beam2.Vmax, beam2.MleftCenter, beam2.MrightCenter));
						htCaseResultSnapshot.BeamDeformedPoints[beam2.Id] = new List<(HtVec, HtVec)>(beam2.DeformedPoints);
					}
					foreach (HtColumn column2 in yju4XAN5B8vaWQyoLta7_0.Columns)
					{
						htCaseResultSnapshot.Columns.Add((column2.Id, column2.N, column2.Mtop, column2.Mbot, column2.V, column2.M3_top, column2.M3_bot, column2.M2_top, column2.M2_bot));
						htCaseResultSnapshot.ColumnEndForces[column2.Id] = (column2.N_top, column2.N_bot, column2.V2, column2.V3);
						htCaseResultSnapshot.ColumnStations[column2.Id] = new List<HtStationForce>(column2.Stations);
						htCaseResultSnapshot.ColumnDeformedPoints[column2.Id] = new List<(HtVec, HtVec)>(column2.DeformedPoints);
					}
					for (int num67 = 0; num67 < model.Nodes.Count; num67++)
					{
						htCaseResultSnapshot.Nodes.Add((num67, (double[])model.Nodes[num67].U.Clone(), (double[])model.Nodes[num67].svaNScdluyq.Clone()));
					}
					yju4XAN5B8vaWQyoLta7_0.CaseResultsCache[string_0] = htCaseResultSnapshot;
				}
				else
				{
					HtCaseResultSnapshot htCaseResultSnapshot2 = joqN5LwOFFx(yju4XAN5B8vaWQyoLta7_0, model, string_0, dictionary_);
					yju4XAN5B8vaWQyoLta7_0.CaseResultsCache[string_0] = htCaseResultSnapshot2;
					ghGN5C1lF6Z(yju4XAN5B8vaWQyoLta7_0, model, htCaseResultSnapshot2);
				}
			}
			else
			{
				m4YN5iZ0QIc(yju4XAN5B8vaWQyoLta7_0, (List<FemNode>)(object)model, string_0, htRevitLoadCombination);
			}
		}
		else
		{
			ghGN5C1lF6Z(yju4XAN5B8vaWQyoLta7_0, model, value);
		}
	}

	private static double wUGN8drtE7K(List<HtStationForce> list_0, double double_0, Func<HtStationForce, double> func_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return 0.0;
		}
		if (double_0 > list_0.First().X)
		{
			if (double_0 < list_0.Last().X)
			{
				for (int i = 0; i < list_0.Count - 1; i++)
				{
					HtStationForce htStationForce = list_0[i];
					HtStationForce htStationForce2 = list_0[i + 1];
					if (!(double_0 < htStationForce.X) && double_0 <= htStationForce2.X)
					{
						double num = htStationForce2.X - htStationForce.X;
						if (num >= 1E-09)
						{
							double num2 = (double_0 - htStationForce.X) / num;
							return func_0(htStationForce) + num2 * (func_0(htStationForce2) - func_0(htStationForce));
						}
						return func_0(htStationForce);
					}
				}
				return func_0(list_0.Last());
			}
			return func_0(list_0.Last());
		}
		return func_0(list_0.First());
	}

	private static double CiYN8p4t8S2(object object_1)
	{
		if (object_1 != null && ((Array)object_1).Length >= 4)
		{
			double num = double.MaxValue;
			double num2 = double.MinValue;
			double num3 = 1.0;
			for (int i = 0; i < 4; i++)
			{
				HtVec htVec = ((HtVec[])object_1)[(i + 3) % 4];
				HtVec htVec2 = ((HtVec[])object_1)[i];
				HtVec htVec3 = ((HtVec[])object_1)[(i + 1) % 4];
				double num4 = htVec2.X - htVec.X;
				double num5 = htVec2.Y - htVec.Y;
				double num6 = htVec3.X - htVec2.X;
				double num7 = htVec3.Y - htVec2.Y;
				double num8 = Math.Sqrt(num4 * num4 + num5 * num5);
				double num9 = Math.Sqrt(num6 * num6 + num7 * num7);
				if (!(num8 >= 1E-09) || num9 < 1E-09)
				{
					return 0.1;
				}
				double num10 = Math.Abs(num4 * num7 - num5 * num6);
				double num11 = num10 / (num8 * num9);
				if (num11 < num3)
				{
					num3 = num11;
				}
				if (!(num10 >= num))
				{
					num = num10;
				}
				if (num10 > num2)
				{
					num2 = num10;
				}
			}
			if (num2 > 1E-12)
			{
				double num12 = Math.Max(0.0, Math.Min(1.0, num / num2));
				return Math.Max(0.1, Math.Min(1.0, num12 * num3));
			}
			return 0.1;
		}
		return 0.5;
	}

	private static void re6N8tt4149(List<HtShellQuad> list_0, object object_1)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (FemSupport item in ((FemSolverModel)object_1).Supports.Where((FemSupport s) => s.Kind == 0 && s.S16NStV6GDI.Count > 0))
		{
			hashSet.Add(KCpN53fCu7d(item.S16NStV6GDI[0]));
		}
		foreach (FemMember item2 in ((FemSolverModel)object_1).Members.Where((FemMember mb) => mb.Column != null))
		{
			hashSet.Add(KCpN53fCu7d(((FemSolverModel)object_1).Nodes[item2.p8INSwraEM3].P));
			hashSet.Add(KCpN53fCu7d(((FemSolverModel)object_1).Nodes[item2.End].P));
		}
		foreach (IGrouping<int, HtShellQuad> item3 in from q in list_0
			group q by q.Story)
		{
			List<HtShellQuad> list = item3.Where((HtShellQuad q) => !q.IsWall && q.Vertices != null && q.Vertices.Length == 4).ToList();
			if (list.Count == 0)
			{
				continue;
			}
			Dictionary<string, double> dictionary = new Dictionary<string, double>();
			Dictionary<string, double> dictionary2 = new Dictionary<string, double>();
			Dictionary<string, double> dictionary3 = new Dictionary<string, double>();
			Dictionary<string, double> dictionary4 = new Dictionary<string, double>();
			Dictionary<string, HashSet<string>> dictionary5 = new Dictionary<string, HashSet<string>>();
			double num = 1.0;
			foreach (HtShellQuad item4 in list)
			{
				HtVec[] vertices = item4.Vertices;
				HtVec[] array = new HtVec[4]
				{
					new HtVec(item4.P1.X, item4.P1.Y),
					new HtVec(item4.P2.X, item4.P2.Y),
					new HtVec(item4.P3.X, item4.P3.Y),
					new HtVec(item4.P4.X, item4.P4.Y)
				};
				double num2 = CiYN8p4t8S2(array);
				if (!(num2 >= num))
				{
					num = num2;
				}
				double num3 = Math.Abs(array[0].X * array[1].Y - array[1].X * array[0].Y + (array[1].X * array[2].Y - array[2].X * array[1].Y) + (array[2].X * array[3].Y - array[3].X * array[2].Y) + (array[3].X * array[0].Y - array[0].X * array[3].Y));
				double num4 = Math.Max(0.0001, num3 * num2 * num2);
				string[] array2 = new string[4];
				for (int num5 = 0; num5 < 4; num5++)
				{
					string key = (array2[num5] = KCpN53fCu7d(vertices[num5]));
					if (!dictionary4.ContainsKey(key))
					{
						dictionary4[key] = 0.0;
						dictionary[key] = 0.0;
						dictionary2[key] = 0.0;
						dictionary3[key] = 0.0;
						dictionary5[key] = new HashSet<string>();
					}
					dictionary4[key] += num4;
					dictionary[key] += num4 * item4.MxxNodes[num5];
					dictionary2[key] += num4 * item4.MyyNodes[num5];
					dictionary3[key] += num4 * item4.MxyNodes[num5];
				}
				for (int num6 = 0; num6 < 4; num6++)
				{
					string text = array2[num6];
					string text2 = array2[(num6 + 1) % 4];
					if (text != text2)
					{
						dictionary5[text].Add(text2);
						dictionary5[text2].Add(text);
					}
				}
			}
			Dictionary<string, double> dictionary6 = new Dictionary<string, double>();
			Dictionary<string, double> dictionary7 = new Dictionary<string, double>();
			Dictionary<string, double> dictionary8 = new Dictionary<string, double>();
			foreach (string key4 in dictionary4.Keys)
			{
				double num7 = 1.0 / dictionary4[key4];
				dictionary6[key4] = dictionary[key4] * num7;
				dictionary7[key4] = dictionary2[key4] * num7;
				dictionary8[key4] = dictionary3[key4] * num7;
			}
			int num8 = ((!(num >= 0.9)) ? 2 : 0);
			for (int num9 = 0; num9 < num8; num9++)
			{
				Dictionary<string, double> dictionary9 = new Dictionary<string, double>(dictionary6.Count);
				Dictionary<string, double> dictionary10 = new Dictionary<string, double>(dictionary7.Count);
				Dictionary<string, double> dictionary11 = new Dictionary<string, double>(dictionary8.Count);
				foreach (KeyValuePair<string, HashSet<string>> item5 in dictionary5)
				{
					string key2 = item5.Key;
					HashSet<string> value = item5.Value;
					if (value.Count == 0 || hashSet.Contains(key2))
					{
						dictionary9[key2] = dictionary6[key2];
						dictionary10[key2] = dictionary7[key2];
						dictionary11[key2] = dictionary8[key2];
						continue;
					}
					double num10 = 0.0;
					double num11 = 0.0;
					double num12 = 0.0;
					foreach (string item6 in value)
					{
						num10 += dictionary6[item6];
						num11 += dictionary7[item6];
						num12 += dictionary8[item6];
					}
					double num13 = 1.0 / (double)value.Count;
					dictionary9[key2] = 0.65 * dictionary6[key2] + 0.35 * (num10 * num13);
					dictionary10[key2] = 0.65 * dictionary7[key2] + 0.35 * (num11 * num13);
					dictionary11[key2] = 0.65 * dictionary8[key2] + 0.35 * (num12 * num13);
				}
				dictionary6 = dictionary9;
				dictionary7 = dictionary10;
				dictionary8 = dictionary11;
			}
			foreach (HtShellQuad item7 in list)
			{
				for (int num14 = 0; num14 < 4; num14++)
				{
					string key3 = KCpN53fCu7d(item7.Vertices[num14]);
					if (dictionary6.TryGetValue(key3, out var value2))
					{
						item7.MxxNodes[num14] = value2;
					}
					if (dictionary7.TryGetValue(key3, out var value3))
					{
						item7.MyyNodes[num14] = value3;
					}
					if (dictionary8.TryGetValue(key3, out var value4))
					{
						item7.MxyNodes[num14] = value4;
					}
				}
				item7.Mxx = 0.25 * (item7.MxxNodes[0] + item7.MxxNodes[1] + item7.MxxNodes[2] + item7.MxxNodes[3]);
				item7.Myy = 0.25 * (item7.MyyNodes[0] + item7.MyyNodes[1] + item7.MyyNodes[2] + item7.MyyNodes[3]);
				item7.Mxy = 0.25 * (item7.MxyNodes[0] + item7.MxyNodes[1] + item7.MxyNodes[2] + item7.MxyNodes[3]);
			}
		}
	}

	private static void qbHN8zudDlR(HtFemEngine yju4XAN5B8vaWQyoLta7_0, List<FemNode> list_0)
	{
		foreach (HtNode n in yju4XAN5B8vaWQyoLta7_0.Nodes)
		{
			FemNode femNode = ((FemSolverModel)(object)list_0).Nodes.FirstOrDefault((FemNode p) => (p.P - new HtVec(n.X, n.Y, n.Z)).Length < 0.002);
			if (femNode != null)
			{
				n.Ux = femNode.U[0] * 1000.0;
				n.Uy = femNode.U[1] * 1000.0;
				n.Uz = femNode.U[2] * 1000.0;
			}
		}
		foreach (HtColumn c in yju4XAN5B8vaWQyoLta7_0.Columns)
		{
			if (c.NBot != null)
			{
				FemNode femNode2 = ((FemSolverModel)(object)list_0).Nodes.FirstOrDefault((FemNode p) => (p.P - new HtVec(c.NBot.X, c.NBot.Y, c.NBot.Z)).Length < 0.002);
				if (femNode2 != null)
				{
					c.NBot.Ux = femNode2.U[0] * 1000.0;
					c.NBot.Uy = femNode2.U[1] * 1000.0;
					c.NBot.Uz = femNode2.U[2] * 1000.0;
				}
			}
			if (c.NTop != null)
			{
				FemNode femNode3 = ((FemSolverModel)(object)list_0).Nodes.FirstOrDefault((FemNode p) => (p.P - new HtVec(c.NTop.X, c.NTop.Y, c.NTop.Z)).Length < 0.002);
				if (femNode3 != null)
				{
					c.NTop.Ux = femNode3.U[0] * 1000.0;
					c.NTop.Uy = femNode3.U[1] * 1000.0;
					c.NTop.Uz = femNode3.U[2] * 1000.0;
				}
			}
		}
		foreach (HtBeam b in yju4XAN5B8vaWQyoLta7_0.Beams)
		{
			if (b.N1 != null)
			{
				FemNode femNode4 = ((FemSolverModel)(object)list_0).Nodes.FirstOrDefault((FemNode p) => (p.P - new HtVec(b.N1.X, b.N1.Y, b.N1.Z)).Length < 0.002);
				if (femNode4 != null)
				{
					b.N1.Ux = femNode4.U[0] * 1000.0;
					b.N1.Uy = femNode4.U[1] * 1000.0;
					b.N1.Uz = femNode4.U[2] * 1000.0;
				}
			}
			if (b.N2 != null)
			{
				FemNode femNode5 = ((FemSolverModel)(object)list_0).Nodes.FirstOrDefault((FemNode p) => (p.P - new HtVec(b.N2.X, b.N2.Y, b.N2.Z)).Length < 0.002);
				if (femNode5 != null)
				{
					b.N2.Ux = femNode5.U[0] * 1000.0;
					b.N2.Uy = femNode5.U[1] * 1000.0;
					b.N2.Uz = femNode5.U[2] * 1000.0;
				}
			}
		}
	}

	private static List<(HtVec, HtVec)> MV8N5VucAq5(object object_1, List<FemNode> list_0, int int_0)
	{
		List<(HtVec, HtVec)> list = new List<(HtVec, HtVec)>();
		if (!(((FemElement)object_1).Length > 1E-06) || ((FemElement)object_1).zpyNW1g9ier == null || ((FemElement)object_1).zpyNW1g9ier.Length < 12)
		{
			FemNode femNode = ((FemSolverModel)(object)list_0).Nodes[((FemElement)object_1).Nodes[0]];
			FemNode femNode2 = ((FemSolverModel)(object)list_0).Nodes[((FemElement)object_1).Nodes[1]];
			list.Add((femNode.P, new HtVec(femNode.U[0] * 1000.0, femNode.U[1] * 1000.0, femNode.U[2] * 1000.0)));
			list.Add((femNode2.P, new HtVec(femNode2.U[0] * 1000.0, femNode2.U[1] * 1000.0, femNode2.U[2] * 1000.0)));
			return list;
		}
		HtVec p = ((FemSolverModel)(object)list_0).Nodes[((FemElement)object_1).Nodes[0]].P;
		HtVec p2 = ((FemSolverModel)(object)list_0).Nodes[((FemElement)object_1).Nodes[1]].P;
		double[] zpyNW1g9ier = ((FemElement)object_1).zpyNW1g9ier;
		double length = ((FemElement)object_1).Length;
		HtVec htVec = ((FemElement)object_1).gJ0NWSTWacu[0];
		HtVec htVec2 = ((FemElement)object_1).gJ0NWSTWacu[1];
		HtVec htVec3 = ((FemElement)object_1).gJ0NWSTWacu[2];
		double crjNW5DRGde = ((FemElement)object_1).CrjNW5DRGde;
		double num = 1.0 + crjNW5DRGde;
		double iI1NWurcfvl = ((FemElement)object_1).II1NWurcfvl;
		double num2 = 1.0 + iI1NWurcfvl;
		for (int i = 0; i <= int_0; i++)
		{
			double num3 = (double)i / (double)int_0;
			HtVec item = p * (1.0 - num3) + p2 * num3;
			double num4 = (1.0 - num3) * zpyNW1g9ier[0] + num3 * zpyNW1g9ier[6];
			double num5 = (1.0 - 3.0 * num3 * num3 + 2.0 * num3 * num3 * num3 + crjNW5DRGde * (1.0 - num3)) / num;
			double num6 = length * (num3 - 2.0 * num3 * num3 + num3 * num3 * num3 + crjNW5DRGde * (num3 - num3 * num3) / 2.0) / num;
			double num7 = (3.0 * num3 * num3 - 2.0 * num3 * num3 * num3 + crjNW5DRGde * num3) / num;
			double num8 = length * ((0.0 - num3) * num3 + num3 * num3 * num3 - crjNW5DRGde * (num3 - num3 * num3) / 2.0) / num;
			double num9 = num5 * zpyNW1g9ier[1] + num6 * zpyNW1g9ier[5] + num7 * zpyNW1g9ier[7] + num8 * zpyNW1g9ier[11];
			double num10 = (1.0 - 3.0 * num3 * num3 + 2.0 * num3 * num3 * num3 + iI1NWurcfvl * (1.0 - num3)) / num2;
			double num11 = length * (num3 - 2.0 * num3 * num3 + num3 * num3 * num3 + iI1NWurcfvl * (num3 - num3 * num3) / 2.0) / num2;
			double num12 = (3.0 * num3 * num3 - 2.0 * num3 * num3 * num3 + iI1NWurcfvl * num3) / num2;
			double num13 = length * ((0.0 - num3) * num3 + num3 * num3 * num3 - iI1NWurcfvl * (num3 - num3 * num3) / 2.0) / num2;
			double num14 = num10 * zpyNW1g9ier[2] - num11 * zpyNW1g9ier[4] + num12 * zpyNW1g9ier[8] - num13 * zpyNW1g9ier[10];
			HtVec item2 = (htVec * num4 + htVec2 * num9 + htVec3 * num14) * 1000.0;
			list.Add((item, item2));
		}
		return list;
	}

	public static void Clear(HtFemEngine e)
	{
		e.ShellMesh.Clear();
		foreach (HtBeam beam in e.Beams)
		{
			beam.Stations.Clear();
			beam.DeformedPoints.Clear();
			double num = 0.0;
			beam.QTotal = 0.0;
			double vright = num;
			double num2 = 0.0;
			beam.Vright = vright;
			double vleft = num2;
			double num3 = 0.0;
			beam.Vleft = vleft;
			double mright = num3;
			double num4 = 0.0;
			beam.Mright = mright;
			double mmid = num4;
			double mleft = 0.0;
			beam.Mmid = mmid;
			beam.Mleft = mleft;
			mleft = 0.0;
			beam.MrightCenter = 0.0;
			beam.MleftCenter = mleft;
			if (beam.N1 != null)
			{
				HtNode? n = beam.N1;
				HtNode? n2 = beam.N1;
				HtNode? n3 = beam.N1;
				num4 = 0.0;
				n3.Uz = 0.0;
				double uy = num4;
				mleft = 0.0;
				n2.Uy = uy;
				n.Ux = mleft;
			}
			if (beam.N2 != null)
			{
				HtNode? n4 = beam.N2;
				HtNode? n5 = beam.N2;
				HtNode? n6 = beam.N2;
				num4 = 0.0;
				n6.Uz = 0.0;
				double uy2 = num4;
				mleft = 0.0;
				n5.Uy = uy2;
				n4.Ux = mleft;
			}
		}
		foreach (HtColumn column in e.Columns)
		{
			column.Stations.Clear();
			column.DeformedPoints.Clear();
			double m3_bot = 0.0;
			column.M3_top = 0.0;
			double m2_top = 0.0;
			column.M3_bot = m3_bot;
			double m2_bot = 0.0;
			column.M2_top = m2_top;
			double mbot = 0.0;
			column.M2_bot = m2_bot;
			double mtop = 0.0;
			column.Mbot = mbot;
			double v = 0.0;
			column.Mtop = mtop;
			double num = 0.0;
			column.V3 = v;
			double v2 = num;
			double num2 = 0.0;
			column.V2 = v2;
			double v3 = num2;
			double num3 = 0.0;
			column.V = v3;
			double n_bot = num3;
			double num4 = 0.0;
			column.N_bot = n_bot;
			double n_top = num4;
			double mleft = 0.0;
			column.N_top = n_top;
			column.N = mleft;
			if (column.NBot != null)
			{
				HtNode? nBot = column.NBot;
				HtNode? nBot2 = column.NBot;
				HtNode? nBot3 = column.NBot;
				num4 = 0.0;
				nBot3.Uz = 0.0;
				double uy3 = num4;
				mleft = 0.0;
				nBot2.Uy = uy3;
				nBot.Ux = mleft;
			}
			if (column.NTop != null)
			{
				HtNode? nTop = column.NTop;
				HtNode? nTop2 = column.NTop;
				HtNode? nTop3 = column.NTop;
				num4 = 0.0;
				nTop3.Uz = 0.0;
				double uy4 = num4;
				mleft = 0.0;
				nTop2.Uy = uy4;
				nTop.Ux = mleft;
			}
		}
		foreach (HtNode node in e.Nodes)
		{
			double num4 = 0.0;
			node.Uz = 0.0;
			double uy5 = num4;
			double mleft = 0.0;
			node.Uy = uy5;
			node.Ux = mleft;
		}
	}

	public static FemSolverModel AwFN5nfovyq(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		_003C_003Ec__DisplayClass7_0 obj = new _003C_003Ec__DisplayClass7_0();
		FemMaterialLibrary.SSBNItimGwo(yju4XAN5B8vaWQyoLta7_0);
		FemSolverModel femModel = yju4XAN5B8vaWQyoLta7_0.FemModel;
		obj.m = new FemSolverModel();
		obj.m.MeshSize = ((yju4XAN5B8vaWQyoLta7_0.MeshSize <= 0.0) ? 0.5 : yju4XAN5B8vaWQyoLta7_0.MeshSize);
		obj.m.MeshMethod = yju4XAN5B8vaWQyoLta7_0.MeshMethod ?? "Auto";
		obj.m.xOtNWJtpdEW = yju4XAN5B8vaWQyoLta7_0.MeshOrthogonalBay;
		obj.m.VIDNWDrFbFJ = yju4XAN5B8vaWQyoLta7_0.MeshUseEmitters;
		obj.m.C6BNWbObYBs = yju4XAN5B8vaWQyoLta7_0.MeshEmitterH0;
		obj.m.T0rNWvLPVbP = yju4XAN5B8vaWQyoLta7_0.MeshGrowthQ;
		obj.m.EbvNWBpT1N8 = yju4XAN5B8vaWQyoLta7_0.MeshPreferQuad;
		obj.m.JcoNWGHutyX = yju4XAN5B8vaWQyoLta7_0.MeshConforming;
		obj.m.foFNWhv6yxI = yju4XAN5B8vaWQyoLta7_0.MeshSmoothing;
		if (yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Count == 0)
		{
			yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
			{
				Id = 1,
				Name = "Dead",
				Nature = "Dead",
				IsSelfWeight = true,
				SelfWeightMultiplier = 1.0
			});
			yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
			{
				Id = 2,
				Name = "WALL",
				Nature = "Dead",
				IsSelfWeight = false,
				SelfWeightMultiplier = 0.0
			});
			yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
			{
				Id = 3,
				Name = "SDL",
				Nature = "Dead",
				IsSelfWeight = false,
				SelfWeightMultiplier = 0.0
			});
			yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
			{
				Id = 4,
				Name = "LIVE",
				Nature = "Live",
				IsSelfWeight = false,
				SelfWeightMultiplier = 0.0
			});
			yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
			{
				Id = 5,
				Name = "WINDX",
				Nature = "Wind",
				IsSelfWeight = false,
				SelfWeightMultiplier = 0.0
			});
			yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
			{
				Id = 6,
				Name = "WINDY",
				Nature = "Wind",
				IsSelfWeight = false,
				SelfWeightMultiplier = 0.0
			});
		}
		if (!yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Any((HtRevitLoadCase lc) => lc.IsSelfWeight || lc.SelfWeightMultiplier > 0.0))
		{
			HtRevitLoadCase htRevitLoadCase = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault((HtRevitLoadCase lc) => lc.Name.Equals("Dead", StringComparison.OrdinalIgnoreCase) || lc.Name.Equals("SW", StringComparison.OrdinalIgnoreCase) || lc.Name.Equals("TLBT", StringComparison.OrdinalIgnoreCase) || string.Equals(lc.Nature, "Dead", StringComparison.OrdinalIgnoreCase)) ?? yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault();
			if (htRevitLoadCase != null)
			{
				htRevitLoadCase.IsSelfWeight = true;
				if (!(htRevitLoadCase.SelfWeightMultiplier > 0.0))
				{
					htRevitLoadCase.SelfWeightMultiplier = 1.0;
				}
			}
		}
		foreach (HtRevitLoadCase revitLoadCase in yju4XAN5B8vaWQyoLta7_0.RevitLoadCases)
		{
			if (revitLoadCase.IsSelfWeight && revitLoadCase.SelfWeightMultiplier <= 0.0)
			{
				revitLoadCase.SelfWeightMultiplier = 1.0;
			}
			obj.m.QBWNWRMVfiI[revitLoadCase.Name] = ((!revitLoadCase.IsSelfWeight) ? 0.0 : revitLoadCase.SelfWeightMultiplier);
		}
		if (yju4XAN5B8vaWQyoLta7_0.RevitCombinations.Count <= 0)
		{
			QM3N5HXEsvK(yju4XAN5B8vaWQyoLta7_0, (Dictionary<string, HtRevitLoadCombination>)(object)obj.m);
		}
		else
		{
			foreach (HtRevitLoadCombination revitCombination in yju4XAN5B8vaWQyoLta7_0.RevitCombinations)
			{
				obj.m.Combinations[revitCombination.Name] = revitCombination;
			}
		}
		HtRevitLoadCase? htRevitLoadCase2 = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => c.IsSelfWeight || c.Name.Equals("Dead", StringComparison.OrdinalIgnoreCase));
		object obj2;
		if (htRevitLoadCase2 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = htRevitLoadCase2.Name;
			if (obj2 != null)
			{
				goto IL_022b;
			}
		}
		obj2 = "Dead";
		goto IL_022b;
		IL_2cde:
		object obj3;
		string loadCase = (string)obj3;
		HtRevitLoadCase? htRevitLoadCase3 = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => c.Nature == "Wind" && c.Name.EndsWith("Y", StringComparison.OrdinalIgnoreCase));
		object obj4;
		if (htRevitLoadCase3 == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = htRevitLoadCase3.Name;
			if (obj4 != null)
			{
				goto IL_2d05;
			}
		}
		obj4 = "WINDY";
		goto IL_2d05;
		IL_0268:
		object obj5;
		string text = (string)obj5;
		HtRevitLoadCase? htRevitLoadCase4 = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => c.Nature == "Live" || c.Name.Equals("LIVE", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("LL", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("HT", StringComparison.OrdinalIgnoreCase));
		object obj6;
		if (htRevitLoadCase4 != null)
		{
			obj6 = htRevitLoadCase4.Name;
			if (obj6 != null)
			{
				goto IL_02a5;
			}
		}
		else
		{
			obj6 = null;
		}
		obj6 = "LIVE";
		goto IL_02a5;
		IL_2d05:
		string loadCase2 = (string)obj4;
		HashSet<int> hashSet;
		List<double> list;
		foreach (HtStoryMass sfTGJJyEJsl in yju4XAN5B8vaWQyoLta7_0.StoryMasses)
		{
			if (!hashSet.Contains(sfTGJJyEJsl.StoryIndex) && !list.Any((double zSl) => Math.Abs(zSl - sfTGJJyEJsl.Elevation) < 0.25))
			{
				if (!(Math.Abs(sfTGJJyEJsl.Fx) <= 0.0001))
				{
					obj.m.hUcNW38kPi4.Add(new StoryDiaphragmLoad
					{
						Story = sfTGJJyEJsl.StoryIndex,
						Z = sfTGJJyEJsl.Elevation,
						LoadCase = loadCase,
						Fx = sfTGJJyEJsl.Fx,
						Fy = 0.0,
						Mz = 0.0,
						X = sfTGJJyEJsl.Xcm,
						Y = sfTGJJyEJsl.Ycm,
						UseAutoCenter = false,
						SourceTag = "StoryMasses"
					});
				}
				if (Math.Abs(sfTGJJyEJsl.Fy) > 0.0001)
				{
					obj.m.hUcNW38kPi4.Add(new StoryDiaphragmLoad
					{
						Story = sfTGJJyEJsl.StoryIndex,
						Z = sfTGJJyEJsl.Elevation,
						LoadCase = loadCase2,
						Fx = 0.0,
						Fy = sfTGJJyEJsl.Fy,
						Mz = 0.0,
						X = sfTGJJyEJsl.Xcm,
						Y = sfTGJJyEJsl.Ycm,
						UseAutoCenter = false,
						SourceTag = "StoryMasses"
					});
				}
			}
		}
		goto IL_2afd;
		IL_022b:
		string text2 = (string)obj2;
		HtRevitLoadCase? htRevitLoadCase5 = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => c.Name.Equals("SDL", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("TTS", StringComparison.OrdinalIgnoreCase));
		if (htRevitLoadCase5 != null)
		{
			obj5 = htRevitLoadCase5.Name;
			if (obj5 != null)
			{
				goto IL_0268;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = "SDL";
		goto IL_0268;
		IL_02a5:
		string text3 = (string)obj6;
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (HtNode node in yju4XAN5B8vaWQyoLta7_0.Nodes)
		{
			if (node == null)
			{
				continue;
			}
			bool num = node.Restraints != null && node.Restraints.Length != 0 && node.Restraints.Any((bool v) => v);
			bool flag = node.Restraints != null && node.Restraints.Length >= 6;
			if (num | (node.Springs != null && node.Springs.Length != 0 && node.Springs.Any((double v) => v > 0.0)) | flag)
			{
				bool[] array = new bool[6];
				double[] array2 = new double[6];
				if (node.Restraints != null)
				{
					for (int num2 = 0; num2 < Math.Min(6, node.Restraints.Length); num2++)
					{
						array[num2] = node.Restraints[num2];
					}
				}
				if (node.Springs != null)
				{
					for (int num3 = 0; num3 < Math.Min(6, node.Springs.Length); num3++)
					{
						double num4 = node.Springs[num3];
						if (!double.IsNaN(num4) && !double.IsInfinity(num4) && num4 > 0.0)
						{
							array2[num3] = num4;
						}
					}
				}
				int num5 = obj.Bf2GJeaYEm5(node);
				obj.m.Nodes[num5].Fixed = (bool[])array.Clone();
				obj.m.Nodes[num5].hpTNSjIAPIk = (double[])array2.Clone();
				hashSet2.Add(num5);
				obj.m.Supports.Add(new FemSupport
				{
					Kind = 0,
					S16NStV6GDI = new List<HtVec>
					{
						new HtVec(node.X, node.Y, node.Z)
					},
					Fixed = array,
					JaTNSzI5tB3 = array2
				});
			}
			if (node.JointLoads == null || node.JointLoads.Count <= 0)
			{
				continue;
			}
			HtVec jndNSqJn3ot = new HtVec(node.X, node.Y, node.Z);
			foreach (HtJointLoadAssignment jointLoad in node.JointLoads)
			{
				if (jointLoad != null && !string.IsNullOrWhiteSpace(jointLoad.LoadCase) && (Math.Abs(jointLoad.Fx) >= 1E-12 || !(Math.Abs(jointLoad.Fy) < 1E-12) || !(Math.Abs(jointLoad.Fz) < 1E-12) || !(Math.Abs(jointLoad.Mx) < 1E-12) || !(Math.Abs(jointLoad.My) < 1E-12) || !(Math.Abs(jointLoad.Mz) < 1E-12)))
				{
					obj.m.Loads.Add(new FemFrameLoad
					{
						Case = jointLoad.LoadCase,
						PqZNSOVyZdB = 0,
						lNJNSK8uVjR = true,
						JndNSqJn3ot = jndNSqJn3ot,
						Force = new HtVec(jointLoad.Fx, jointLoad.Fy, jointLoad.Fz),
						Moment = new HtVec(jointLoad.Mx, jointLoad.My, jointLoad.Mz)
					});
				}
			}
		}
		double num6 = double.MaxValue;
		foreach (HtColumn column in yju4XAN5B8vaWQyoLta7_0.Columns)
		{
			if (column.NBot != null && column.NBot.Z < num6)
			{
				num6 = column.NBot.Z;
			}
		}
		foreach (HtWall wall in yju4XAN5B8vaWQyoLta7_0.Walls)
		{
			double num7 = Math.Min(wall.ZBot, wall.ZTop);
			if (num7 < num6)
			{
				num6 = num7;
			}
		}
		if (num6 == double.MaxValue)
		{
			num6 = 0.0;
		}
		HashSet<int> hashSet3 = new HashSet<int>();
		HtVec htVec_;
		foreach (HtBeam b in yju4XAN5B8vaWQyoLta7_0.Beams)
		{
			if (b.N1 == null || b.N2 == null)
			{
				continue;
			}
			int num8 = ((b.Id > 0 && hashSet3.Add(b.Id)) ? b.Id : wLbN59ijN5w(hashSet3, 100001));
			FemSectionProperties section = ((b.SectionItem != null) ? FemMaterialLibrary.s5aNIzVDgmJ(yju4XAN5B8vaWQyoLta7_0, b.SectionItem, bool_0: false) : FemSectionProperties.Rectangle((b.Width <= 0.0) ? 0.22 : b.Width, (b.Height <= 0.0) ? 0.4 : b.Height, (b.E <= 0.0) ? 30000000.0 : b.E, 0.2, 25.0));
			FemMember femMember = femModel?.Members.FirstOrDefault((FemMember mb) =>
			{
				if (mb.Beam == b)
				{
					return true;
				}
				return mb.Beam != null && mb.Id == b.Id;
			});
			htVec_ = b.LocalY;
			HtVec by4NS6TFQK;
			if (htVec_.Length <= 0.1)
			{
				by4NS6TFQK = ((femMember == null || femMember.By4NS6TFQK1.Length <= 0.1) ? new HtVec(0.0, 0.0, 1.0) : femMember.By4NS6TFQK1);
			}
			else
			{
				by4NS6TFQK = b.LocalY;
			}
			FemMember femMember2 = new FemMember
			{
				Id = num8,
				Name = b.Name,
				DFFNSQLGvUO = b.IsNullSection,
				Beam = b,
				p8INSwraEM3 = obj.Bf2GJeaYEm5(b.N1),
				End = obj.Bf2GJeaYEm5(b.N2),
				Section = section,
				By4NS6TFQK1 = by4NS6TFQK
			};
			if (b.Releases != null)
			{
				Array.Copy(b.Releases, femMember2.cElNSr6x3uh, Math.Min(12, b.Releases.Length));
			}
			obj.m.Members.Add(femMember2);
			HtVec p = obj.m.Nodes[femMember2.p8INSwraEM3].P;
			HtVec p2 = obj.m.Nodes[femMember2.End].P;
			htVec_ = p2 - p;
			double num9 = Math.Max(0.1, htVec_.Length);
			HashSet<string> hashSet4 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			if (b.FrameLoads != null && b.FrameLoads.Count > 0)
			{
				foreach (HtFrameLoadAssignment frameLoad in b.FrameLoads)
				{
					if (frameLoad != null && !string.IsNullOrWhiteSpace(frameLoad.LoadCase))
					{
						hashSet4.Add(frameLoad.LoadCase);
						YjRN5NSyP3U(obj.m, femMember2, frameLoad, num9);
					}
				}
			}
			if (b.PartialLoads.Count > 0)
			{
				HtVec htVec = p2 - p;
				double num10 = Math.Max(0.1, (b.L <= 0.0) ? num9 : b.L);
				foreach (HtBeamPartialLoad partialLoad in b.PartialLoads)
				{
					if (!hashSet4.Contains(partialLoad.LoadCase))
					{
						double num11 = Math.Max(0.0, Math.Min(1.0, partialLoad.StartOffset / num10));
						double num12 = Math.Max(0.0, Math.Min(1.0, (partialLoad.StartOffset + partialLoad.Length) / num10));
						if (!(num12 <= num11))
						{
							HtVec jndNSqJn3ot2 = p + htVec * num11;
							HtVec end = p + htVec * num12;
							obj.m.Loads.Add(new FemFrameLoad
							{
								PqZNSOVyZdB = num8,
								Case = partialLoad.LoadCase,
								JndNSqJn3ot = jndNSqJn3ot2,
								End = end,
								Force = new HtVec(0.0, 0.0, 0.0 - partialLoad.Q),
								GGQNSghhbA2 = new HtVec(0.0, 0.0, 0.0 - partialLoad.Q)
							});
						}
					}
				}
			}
			if (b.CaseLineLoads.Count > 0)
			{
				foreach (KeyValuePair<string, double> K7tGJmqPLhy in b.CaseLineLoads)
				{
					if (!hashSet4.Contains(K7tGJmqPLhy.Key) && (b.PartialLoads.Count <= 0 || !b.PartialLoads.Any((HtBeamPartialLoad pl) => pl.LoadCase.Equals(K7tGJmqPLhy.Key, StringComparison.OrdinalIgnoreCase))))
					{
						HtVec htVec2 = (gWFN5mEtLH9(K7tGJmqPLhy.Key, out var htVec_2) ? (htVec_2 * K7tGJmqPLhy.Value) : new HtVec(0.0, 0.0, 0.0 - K7tGJmqPLhy.Value));
						obj.m.Loads.Add(new FemFrameLoad
						{
							PqZNSOVyZdB = num8,
							Case = K7tGJmqPLhy.Key,
							JndNSqJn3ot = p,
							End = p2,
							Force = htVec2,
							GGQNSghhbA2 = htVec2
						});
					}
				}
			}
			HtRevitLoadCase? htRevitLoadCase6 = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => c.Name.Equals("TTG", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("WALL", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("TUONG", StringComparison.OrdinalIgnoreCase));
			object obj7;
			if (htRevitLoadCase6 != null)
			{
				obj7 = htRevitLoadCase6.Name;
				if (obj7 != null)
				{
					goto IL_0a4b;
				}
			}
			else
			{
				obj7 = null;
			}
			obj7 = "WALL";
			goto IL_0a4b;
			IL_0a4b:
			string GYBGJ922uFq = (string)obj7;
			bool num13 = hashSet4.Contains(GYBGJ922uFq) || hashSet4.Contains("WALL") || hashSet4.Contains("TTG");
			bool flag2 = b.PartialLoads.Count > 0 && b.PartialLoads.Any((HtBeamPartialLoad pl) => pl.LoadCase.Equals(GYBGJ922uFq, StringComparison.OrdinalIgnoreCase) || pl.LoadCase.Equals("WALL", StringComparison.OrdinalIgnoreCase) || pl.LoadCase.Equals("TTG", StringComparison.OrdinalIgnoreCase));
			bool flag3 = b.CaseLineLoads.ContainsKey(GYBGJ922uFq) || b.CaseLineLoads.ContainsKey("WALL") || b.CaseLineLoads.ContainsKey("TTG");
			if (!num13 && !flag2 && !flag3 && !(b.QWall <= 0.001))
			{
				obj.m.Loads.Add(new FemFrameLoad
				{
					PqZNSOVyZdB = num8,
					Case = GYBGJ922uFq,
					JndNSqJn3ot = p,
					End = p2,
					Force = new HtVec(0.0, 0.0, 0.0 - b.QWall),
					GGQNSghhbA2 = new HtVec(0.0, 0.0, 0.0 - b.QWall)
				});
			}
			if (b.PointLoads == null || b.PointLoads.Count <= 0)
			{
				continue;
			}
			HtVec htVec3 = p2 - p;
			double num14 = Math.Max(0.1, (b.L <= 0.0) ? num9 : b.L);
			foreach (HtPointLoad pointLoad in b.PointLoads)
			{
				if (pointLoad != null && !(Math.Abs(pointLoad.P) < 1E-12))
				{
					HtVec jndNSqJn3ot3;
					if (pointLoad.Node == null)
					{
						double num15 = Math.Max(0.0, Math.Min(1.0, pointLoad.DistanceFromN1 / num14));
						jndNSqJn3ot3 = p + htVec3 * num15;
					}
					else
					{
						jndNSqJn3ot3 = new HtVec(pointLoad.Node.X, pointLoad.Node.Y, pointLoad.Node.Z);
					}
					obj.m.Loads.Add(new FemFrameLoad
					{
						PqZNSOVyZdB = num8,
						Case = text2,
						lNJNSK8uVjR = true,
						JndNSqJn3ot = jndNSqJn3ot3,
						Force = new HtVec(0.0, 0.0, 0.0 - pointLoad.P)
					});
				}
			}
		}
		foreach (HtColumn column2 in yju4XAN5B8vaWQyoLta7_0.Columns)
		{
			if (column2.NBot == null || column2.NTop == null)
			{
				continue;
			}
			int num16 = obj.Bf2GJeaYEm5(column2.NBot);
			int num17 = obj.Bf2GJeaYEm5(column2.NTop);
			int id = ((column2.Id > 0 && hashSet3.Add(column2.Id)) ? column2.Id : wLbN59ijN5w(hashSet3, 500001));
			FemSectionProperties section2 = ((column2.SectionItem != null) ? FemMaterialLibrary.s5aNIzVDgmJ(yju4XAN5B8vaWQyoLta7_0, column2.SectionItem, bool_0: true) : FemSectionProperties.nAxNSZMl7dp((column2.Width <= 0.0) ? 0.22 : column2.Width, (column2.Height <= 0.0) ? 0.35 : column2.Height, (column2.E <= 0.0) ? 30000000.0 : column2.E, 0.2, 25.0));
			double num18 = column2.RotationDeg * Math.PI / 180.0;
			HtVec by4NS6TFQK2 = new HtVec(Math.Cos(num18), Math.Sin(num18));
			FemMember femMember3 = new FemMember
			{
				Id = id,
				Name = column2.Name,
				Column = column2,
				p8INSwraEM3 = num16,
				End = num17,
				By4NS6TFQK1 = by4NS6TFQK2,
				Section = section2
			};
			if (column2.Releases != null)
			{
				Array.Copy(column2.Releases, femMember3.cElNSr6x3uh, Math.Min(12, column2.Releases.Length));
			}
			obj.m.Members.Add(femMember3);
			if (column2.FrameLoads != null && column2.FrameLoads.Count > 0)
			{
				htVec_ = obj.m.Nodes[num17].P - obj.m.Nodes[num16].P;
				double double_ = Math.Max(0.1, htVec_.Length);
				foreach (HtFrameLoadAssignment frameLoad2 in column2.FrameLoads)
				{
					if (frameLoad2 != null && !string.IsNullOrWhiteSpace(frameLoad2.LoadCase))
					{
						YjRN5NSyP3U(obj.m, femMember3, frameLoad2, double_);
					}
				}
			}
			if (!hashSet2.Contains(num16) && (!(Math.Abs(obj.m.Nodes[num16].P.Z - num6) >= 0.05) || Math.Abs(obj.m.Nodes[num16].P.Z) < 1E-06))
			{
				obj.m.Nodes[num16].Fixed = Enumerable.Repeat(element: true, 6).ToArray();
			}
		}
		if (yju4XAN5B8vaWQyoLta7_0.Columns.Count == 0 && yju4XAN5B8vaWQyoLta7_0.Walls.Count == 0 && obj.m.Nodes.Count > 0)
		{
			double num19 = obj.m.Nodes.Min((FemNode n) => n.P.Z);
			for (int num20 = 0; num20 < obj.m.Nodes.Count; num20++)
			{
				if (!hashSet2.Contains(num20) && !(Math.Abs(obj.m.Nodes[num20].P.Z - num19) >= 0.05))
				{
					obj.m.Nodes[num20].Fixed = Enumerable.Repeat(element: true, 6).ToArray();
				}
			}
		}
		HashSet<int> hashSet5 = new HashSet<int>();
		if (yju4XAN5B8vaWQyoLta7_0.SlabDistributionMode != HtSlabDistributionMode.Tributary)
		{
			List<HtSlab> list2 = yju4XAN5B8vaWQyoLta7_0.Slabs.Where((HtSlab htSlab_) => !ppAN5xx7gCJ(htSlab_)).ToList();
			List<HtSlab> list3 = yju4XAN5B8vaWQyoLta7_0.Slabs.Where(ppAN5xx7gCJ).ToList();
			int num21 = 1000000;
			foreach (HtSlab s in list2)
			{
				double jTGGJ3raaAt = yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == s.Story)?.Elevation ?? ((double)s.Story * 3.42);
				List<HtVec> list4 = ((s.Boundary != null && s.Boundary.Count >= 3) ? s.Boundary.Select((HtVec htVec18) => new HtVec(htVec18.X, htVec18.Y, (Math.Abs(htVec18.Z) <= 0.0001) ? jTGGJ3raaAt : htVec18.Z)).ToList() : new List<HtVec>
				{
					new HtVec(s.X1, s.Y1, jTGGJ3raaAt),
					new HtVec(s.X2, s.Y1, jTGGJ3raaAt),
					new HtVec(s.X2, s.Y2, jTGGJ3raaAt),
					new HtVec(s.X1, s.Y2, jTGGJ3raaAt)
				});
				List<List<HtVec>> list5 = new List<List<HtVec>>();
				if (s.Holes != null)
				{
					foreach (List<HtVec> hole in s.Holes)
					{
						if (hole.Count >= 3)
						{
							list5.Add(hole.Select((HtVec htVec18) => new HtVec(htVec18.X, htVec18.Y, (Math.Abs(htVec18.Z) <= 0.0001) ? jTGGJ3raaAt : htVec18.Z)).ToList());
						}
					}
				}
				double num22 = list4.Min((HtVec htVec18) => htVec18.X);
				double num23 = list4.Max((HtVec htVec18) => htVec18.X);
				double num24 = list4.Min((HtVec htVec18) => htVec18.Y);
				double num25 = list4.Max((HtVec htVec18) => htVec18.Y);
				foreach (HtSlab item3 in list3)
				{
					if (item3.Story != s.Story)
					{
						continue;
					}
					if (item3.Boundary == null || item3.Boundary.Count < 3)
					{
						double num26 = Math.Min(item3.X1, item3.X2);
						double num27 = Math.Max(item3.X1, item3.X2);
						double num28 = Math.Min(item3.Y1, item3.Y2);
						double num29 = Math.Max(item3.Y1, item3.Y2);
						if (num26 >= num22 - 0.1 && num27 <= num23 + 0.1 && num28 >= num24 - 0.1 && num29 <= num25 + 0.1)
						{
							List<HtVec> item = new List<HtVec>
							{
								new HtVec(num26, num28, jTGGJ3raaAt),
								new HtVec(num27, num28, jTGGJ3raaAt),
								new HtVec(num27, num29, jTGGJ3raaAt),
								new HtVec(num26, num29, jTGGJ3raaAt)
							};
							list5.Add(item);
						}
						continue;
					}
					double num30 = item3.Boundary.Min((HtVec htVec18) => htVec18.X);
					double num31 = item3.Boundary.Max((HtVec htVec18) => htVec18.X);
					double num32 = item3.Boundary.Min((HtVec htVec18) => htVec18.Y);
					double num33 = item3.Boundary.Max((HtVec htVec18) => htVec18.Y);
					if (num30 >= num22 - 0.1 && num31 <= num23 + 0.1 && num32 >= num24 - 0.1 && num33 <= num25 + 0.1)
					{
						list5.Add(item3.Boundary.Select((HtVec htVec18) => new HtVec(htVec18.X, htVec18.Y, (Math.Abs(htVec18.Z) <= 0.0001) ? jTGGJ3raaAt : htVec18.Z)).ToList());
					}
				}
				int num34 = ((s.Id > 0 && hashSet5.Add(s.Id)) ? s.Id : wLbN59ijN5w(hashSet5, num21));
				num21 = Math.Max(num21, num34 + 1);
				FemPanel femPanel2 = new FemPanel
				{
					Id = num34,
					Name = (string.IsNullOrEmpty(s.Name) ? $"S{num34}" : s.Name),
					Story = s.Story,
					Uq3NS2pXvGq = list4,
					Ux9NSfne4ph = list5,
					Thickness = ((s.Thickness <= 0.0) ? 0.12 : s.Thickness),
					E = ((s.E <= 0.0) ? 30000000.0 : s.E),
					Nu = 0.2,
					B0yNSI3XRve = 25.0
				};
				obj.m.Panels.Add(femPanel2);
				HtVec htVec4 = new HtVec(0.0, 0.0, 1.0);
				if (list4.Count >= 3)
				{
					HtVec htVec5 = default;
					HtVec htVec6 = list4[0];
					for (int num35 = 1; num35 < list4.Count - 1; num35++)
					{
						HtVec htVec7 = htVec5;
						htVec_ = list4[num35] - htVec6;
						htVec5 = htVec7 + htVec_.Cross(list4[num35 + 1] - htVec6);
					}
					if (htVec5.Length > 1E-08)
					{
						htVec4 = htVec5.Unit();
						if (htVec4.Z < 0.0)
						{
							htVec4 *= -1.0;
						}
					}
				}
				if (s.CaseLoads.Count <= 0)
				{
					if (!(s.QDead <= 0.001))
					{
						obj.m.matNWcob2df.Add(new FemPanelLoad
						{
							PanelId = femPanel2.Id,
							DvKNSk3UHtR = new List<HtVec>(femPanel2.Uq3NS2pXvGq),
							Case = text,
							Force = new HtVec(0.0, 0.0, 0.0 - s.QDead)
						});
					}
					if (s.QLive > 0.001)
					{
						obj.m.matNWcob2df.Add(new FemPanelLoad
						{
							PanelId = femPanel2.Id,
							DvKNSk3UHtR = new List<HtVec>(femPanel2.Uq3NS2pXvGq),
							Case = text3,
							Force = new HtVec(0.0, 0.0, 0.0 - s.QLive)
						});
					}
					continue;
				}
				HtVec htVec8 = ((Math.Abs(htVec4.X) >= 0.9) ? new HtVec(0.0, 1.0) : new HtVec(1.0, 0.0));
				htVec_ = htVec8 - htVec4 * htVec8.Dot(htVec4);
				HtVec htVec9 = htVec_.Unit();
				htVec_ = htVec4.Cross(htVec9);
				HtVec htVec10 = htVec_.Unit();
				foreach (KeyValuePair<string, double> caseLoad in s.CaseLoads)
				{
					HtVec force = new HtVec(0.0, 0.0, 0.0 - caseLoad.Value);
					if (s.CaseLoadDirections != null && s.CaseLoadDirections.TryGetValue(caseLoad.Key, out var value))
					{
						HtVec htVec11;
						if (value == HtFrameLoadCoordSys.Local3)
						{
							htVec11 = htVec4;
						}
						else if (value == HtFrameLoadCoordSys.Local1)
						{
							htVec11 = htVec9;
						}
						else
						{
							htVec11 = ((value == HtFrameLoadCoordSys.Local2) ? htVec10 : ulbN5jCku6L(value, new HtVec(1.0, 0.0), new HtVec(0.0, 0.0, 1.0)));
						}
						double num36 = ((value != HtFrameLoadCoordSys.ProjectedZ) ? 1.0 : Math.Abs(htVec4.Z));
						force = htVec11 * (caseLoad.Value * num36);
					}
					obj.m.matNWcob2df.Add(new FemPanelLoad
					{
						PanelId = femPanel2.Id,
						DvKNSk3UHtR = new List<HtVec>(femPanel2.Uq3NS2pXvGq),
						Case = caseLoad.Key,
						Force = force
					});
				}
			}
		}
		else
		{
			iIDN5ssIuNO(yju4XAN5B8vaWQyoLta7_0, (List<FemFrameLoad>)(object)obj.m);
		}
		int int_ = 2000000;
		foreach (HtWall wall2 in yju4XAN5B8vaWQyoLta7_0.Walls)
		{
			if (wall2 == null || wall2.Length < 0.05 || wall2.Height < 0.05)
			{
				continue;
			}
			double num37 = Math.Min(wall2.ZBot, wall2.ZTop);
			double num38 = Math.Max(wall2.ZBot, wall2.ZTop);
			HtVec htVec12 = new HtVec(wall2.X1, wall2.Y1, num37);
			HtVec htVec13 = new HtVec(wall2.X2, wall2.Y2, num37);
			HtVec htVec14 = new HtVec(wall2.X2, wall2.Y2, num38);
			HtVec item2 = new HtVec(wall2.X1, wall2.Y1, num38);
			List<HtVec> list6 = new List<HtVec> { htVec12, htVec13, htVec14, item2 };
			List<List<HtVec>> list7 = new List<List<HtVec>>();
			if (wall2.Holes != null)
			{
				foreach (List<HtVec> hole2 in wall2.Holes)
				{
					if (hole2 != null && hole2.Count >= 3)
					{
						list7.Add(new List<HtVec>(hole2));
					}
				}
			}
			if (wall2.Openings != null && wall2.Openings.Count > 0)
			{
				htVec_ = htVec13 - htVec12;
				HtVec htVec15 = htVec_.Unit();
				double length = wall2.Length;
				_ = wall2.Height;
				foreach (FemWallOpening opening in wall2.Openings)
				{
					if (opening == null)
					{
						continue;
					}
					double num39;
					double num40;
					double num42;
					int num43;
					double num44;
					if (opening.Boundary == null || opening.Boundary.Count < 3)
					{
						num39 = Math.Max(0.02, Math.Min(length - 0.02, Math.Min(opening.X1, opening.X2)));
						num40 = Math.Max(0.02, Math.Min(length - 0.02, Math.Max(opening.X1, opening.X2)));
						double num41 = Math.Min(opening.Z1, opening.Z2);
						num42 = Math.Max(opening.Z1, opening.Z2);
						if (num41 < num37 - 0.0001)
						{
							num43 = 0;
						}
						else
						{
							num43 = ((num42 <= num38 + 0.0001) ? 1 : 0);
							if (num43 != 0)
							{
								num44 = num41;
								goto IL_280a;
							}
						}
						num44 = num37 + num41;
						goto IL_280a;
					}
					list7.Add(new List<HtVec>(opening.Boundary));
					continue;
					IL_280a:
					double val = num44;
					double val2 = ((num43 != 0) ? num42 : (num37 + num42));
					val = Math.Max(num37 + 0.02, Math.Min(num38 - 0.02, val));
					val2 = Math.Max(num37 + 0.02, Math.Min(num38 - 0.02, val2));
					if (num40 - num39 > 0.05 && val2 - val > 0.05)
					{
						list7.Add(new List<HtVec>
						{
							new HtVec(wall2.X1 + htVec15.X * num39, wall2.Y1 + htVec15.Y * num39, val),
							new HtVec(wall2.X1 + htVec15.X * num40, wall2.Y1 + htVec15.Y * num40, val),
							new HtVec(wall2.X1 + htVec15.X * num40, wall2.Y1 + htVec15.Y * num40, val2),
							new HtVec(wall2.X1 + htVec15.X * num39, wall2.Y1 + htVec15.Y * num39, val2)
						});
					}
				}
			}
			HtMaterialDefinition htMaterialDefinition2 = ((wall2.SectionItem == null) ? null : FemMaterialLibrary.DMNNIvv6F6B(yju4XAN5B8vaWQyoLta7_0, wall2.SectionItem));
			double thickness;
			if (wall2.Thickness <= 0.0)
			{
				thickness = ((wall2.SectionItem == null || wall2.SectionItem.DepthH <= 10.0) ? 0.2 : (wall2.SectionItem.DepthH / 1000.0));
			}
			else
			{
				thickness = wall2.Thickness;
			}
			double e;
			if (htMaterialDefinition2 != null && !(htMaterialDefinition2.E <= 0.0))
			{
				e = htMaterialDefinition2.E;
			}
			else
			{
				e = ((wall2.E <= 0.0) ? 30000000.0 : wall2.E);
			}
			double nu;
			if (htMaterialDefinition2 != null && !(htMaterialDefinition2.Nu <= -1.0) && !(htMaterialDefinition2.Nu >= 0.5))
			{
				nu = htMaterialDefinition2.Nu;
			}
			else
			{
				nu = ((!(wall2.Nu <= 0.0) && wall2.Nu < 0.5) ? wall2.Nu : 0.2);
			}
			double b0yNSI3XRve;
			if (htMaterialDefinition2 != null && !(htMaterialDefinition2.Density < 0.0))
			{
				b0yNSI3XRve = htMaterialDefinition2.Density;
			}
			else
			{
				b0yNSI3XRve = ((wall2.WeightDensity < 0.0) ? 25.0 : wall2.WeightDensity);
			}
			int num45 = wLbN59ijN5w(hashSet5, int_);
			int_ = num45 + 1;
			FemPanel femPanel3 = new FemPanel
			{
				Id = num45,
				Name = ((!string.IsNullOrEmpty(wall2.Name)) ? wall2.Name : (string.IsNullOrEmpty(wall2.PierLabel) ? $"W{num45}" : wall2.PierLabel)),
				Story = wall2.Story,
				Uq3NS2pXvGq = list6,
				Ux9NSfne4ph = list7,
				Thickness = thickness,
				E = e,
				Nu = nu,
				B0yNSI3XRve = b0yNSI3XRve,
				rv5NSyLgrw8 = true,
				Wall = wall2
			};
			obj.m.Panels.Add(femPanel3);
			if (wall2.CaseLoads != null && wall2.CaseLoads.Count > 0)
			{
				htVec_ = htVec13 - htVec12;
				htVec_ = htVec_.Cross(htVec14 - htVec12);
				HtVec htVec16 = htVec_.Unit();
				HtVec htVec_3 = htVec13 - htVec12;
				HtVec htVec_4 = new HtVec(0.0, 0.0, 1.0);
				foreach (KeyValuePair<string, double> caseLoad2 in wall2.CaseLoads)
				{
					if (!(Math.Abs(caseLoad2.Value) < 1E-12))
					{
						HtFrameLoadCoordSys htFrameLoadCoordSys = HtFrameLoadCoordSys.Local3;
						if (wall2.CaseLoadDirections != null && wall2.CaseLoadDirections.TryGetValue(caseLoad2.Key, out var value2))
						{
							htFrameLoadCoordSys = value2;
						}
						HtVec htVec17 = ((htFrameLoadCoordSys != HtFrameLoadCoordSys.Local3) ? ulbN5jCku6L(htFrameLoadCoordSys, htVec_3, htVec_4) : htVec16);
						obj.m.matNWcob2df.Add(new FemPanelLoad
						{
							PanelId = femPanel3.Id,
							DvKNSk3UHtR = new List<HtVec>(list6),
							Case = caseLoad2.Key,
							Force = htVec17 * caseLoad2.Value
						});
					}
				}
			}
			if (wall2.AutoRestrainBase && (!(Math.Abs(num37 - num6) >= 0.05) || Math.Abs(num37) < 1E-06))
			{
				int num46 = obj.m.AddNode(htVec12);
				int num47 = obj.m.AddNode(htVec13);
				if (!hashSet2.Contains(num46) && !hashSet2.Contains(num47))
				{
					obj.m.Nodes[num46].Fixed = Enumerable.Repeat(element: true, 6).ToArray();
					obj.m.Nodes[num47].Fixed = Enumerable.Repeat(element: true, 6).ToArray();
					obj.m.Supports.Add(new FemSupport
					{
						Kind = 1,
						S16NStV6GDI = new List<HtVec> { htVec12, htVec13 },
						Fixed = new bool[6] { true, true, true, true, true, true }
					});
				}
			}
		}
		if (yju4XAN5B8vaWQyoLta7_0.Diaphragms != null && yju4XAN5B8vaWQyoLta7_0.Diaphragms.Count > 0)
		{
			foreach (StoryDiaphragm diaphragm in yju4XAN5B8vaWQyoLta7_0.Diaphragms)
			{
				if (diaphragm != null)
				{
					double double_2 = diaphragm.MasterX;
					double double_3 = diaphragm.MasterY;
					if (diaphragm.AutoCenter)
					{
						n7jN5cxFyZt(yju4XAN5B8vaWQyoLta7_0, diaphragm.Story, diaphragm.Z, out double_2, out double_3);
						diaphragm.MasterX = double_2;
						diaphragm.MasterY = double_3;
					}
					obj.m.VlXNWTSDJuM.Add(new FemSolverDiaphragm
					{
						Name = ((!string.IsNullOrWhiteSpace(diaphragm.Name)) ? diaphragm.Name : "D1"),
						Story = diaphragm.Story,
						Z = diaphragm.Z,
						lSmNS8TcAp1 = double_2,
						wpmNS53b8AT = double_3,
						aWFNSu3x6ks = (diaphragm.Mode == HtDiaphragmMode.Rigid)
					});
				}
			}
		}
		hashSet = new HashSet<int>();
		list = new List<double>();
		if (yju4XAN5B8vaWQyoLta7_0.StoryDiaphragmLoads != null && yju4XAN5B8vaWQyoLta7_0.StoryDiaphragmLoads.Count > 0)
		{
			foreach (StoryDiaphragmLoad storyDiaphragmLoad in yju4XAN5B8vaWQyoLta7_0.StoryDiaphragmLoads)
			{
				if (storyDiaphragmLoad != null && !string.IsNullOrWhiteSpace(storyDiaphragmLoad.LoadCase))
				{
					obj.m.hUcNW38kPi4.Add(new StoryDiaphragmLoad
					{
						Story = storyDiaphragmLoad.Story,
						Z = storyDiaphragmLoad.Z,
						LoadCase = storyDiaphragmLoad.LoadCase,
						Fx = storyDiaphragmLoad.Fx,
						Fy = storyDiaphragmLoad.Fy,
						Mz = storyDiaphragmLoad.Mz,
						X = storyDiaphragmLoad.X,
						Y = storyDiaphragmLoad.Y,
						UseAutoCenter = storyDiaphragmLoad.UseAutoCenter,
						EccentricityRatio = storyDiaphragmLoad.EccentricityRatio,
						SourceTag = storyDiaphragmLoad.SourceTag
					});
					hashSet.Add(storyDiaphragmLoad.Story);
					list.Add(storyDiaphragmLoad.Z);
				}
			}
		}
		if (yju4XAN5B8vaWQyoLta7_0.Beams.Any((HtBeam htBeam) =>
		{
			if (htBeam.CaseLineLoads.Keys.Any((string k) => gWFN5mEtLH9(k, out var _)))
			{
				return true;
			}
			return htBeam.FrameLoads != null && htBeam.FrameLoads.Any((HtFrameLoadAssignment fl) => gWFN5mEtLH9(fl.LoadCase, out var _));
		}) || yju4XAN5B8vaWQyoLta7_0.StoryMasses == null || yju4XAN5B8vaWQyoLta7_0.StoryMasses.Count <= 0)
		{
			goto IL_2afd;
		}
		HtRevitLoadCase? htRevitLoadCase7 = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => c.Nature == "Wind" && c.Name.EndsWith("X", StringComparison.OrdinalIgnoreCase));
		if (htRevitLoadCase7 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = htRevitLoadCase7.Name;
			if (obj3 != null)
			{
				goto IL_2cde;
			}
		}
		obj3 = "WINDX";
		goto IL_2cde;
		IL_2afd:
		if (femModel != null)
		{
			foreach (FemFrameLoad load in femModel.Loads)
			{
				if (load.lNJNSK8uVjR)
				{
					if (!gWFN5mEtLH9(load.Case, out htVec_))
					{
						obj.m.Loads.Add(load);
					}
				}
				else if (load.PqZNSOVyZdB == 0)
				{
					obj.m.Loads.Add(load);
				}
			}
			using List<FemSupport>.Enumerator enumerator20 = femModel.Supports.GetEnumerator();
			while (enumerator20.MoveNext())
			{
				_003C_003Ec__DisplayClass7_0 mhSGJvGoTVa = obj;
				FemSupport qq8GJbBl9KH = enumerator20.Current;
				if (qq8GJbBl9KH.Kind != 0 || qq8GJbBl9KH.S16NStV6GDI.Count <= 0 || !hashSet2.Any((int idx) => (mhSGJvGoTVa.m.Nodes[idx].P - qq8GJbBl9KH.S16NStV6GDI[0]).Length < 0.002))
				{
					mhSGJvGoTVa.m.Supports.Add(qq8GJbBl9KH);
				}
			}
		}
		FemLoadApplier.BEDN17ky6mm(yju4XAN5B8vaWQyoLta7_0, obj.m);
		yju4XAN5B8vaWQyoLta7_0.FemModel = obj.m;
		oQtN5eTGKyn(yju4XAN5B8vaWQyoLta7_0);
		return obj.m;
	}

	public static void iIDN5ssIuNO(HtFemEngine yju4XAN5B8vaWQyoLta7_0, List<FemFrameLoad> list_0)
	{
		if (yju4XAN5B8vaWQyoLta7_0 == null || list_0 == null || yju4XAN5B8vaWQyoLta7_0.Slabs == null || yju4XAN5B8vaWQyoLta7_0.Slabs.Count == 0)
		{
			return;
		}
		HtRevitLoadCase? htRevitLoadCase = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => c.IsSelfWeight || c.Name.Equals("Dead", StringComparison.OrdinalIgnoreCase));
		object obj;
		if (htRevitLoadCase == null)
		{
			obj = null;
		}
		else
		{
			obj = htRevitLoadCase.Name;
			if (obj != null)
			{
				goto IL_0055;
			}
		}
		obj = "Dead";
		goto IL_0055;
		IL_00b7:
		object obj2;
		string key = (string)obj2;
		string key2;
		string key3;
		double Gu8GJwqqZtW;
		double f57GJQPrk1g;
		bool SvRGJ66ilg6;
		foreach (HtSlab s in yju4XAN5B8vaWQyoLta7_0.Slabs)
		{
			if (ppAN5xx7gCJ(s) || !(s.Thickness > 0.001))
			{
				continue;
			}
			double E2RGJhaZrY2 = yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == s.Story)?.Elevation ?? ((double)s.Story * 3.42);
			List<HtVec> list = ((s.Boundary != null && s.Boundary.Count >= 3) ? s.Boundary.Select((HtVec p) => new HtVec(p.X, p.Y, (Math.Abs(p.Z) <= 0.0001) ? E2RGJhaZrY2 : p.Z)).ToList() : new List<HtVec>
			{
				new HtVec(s.X1, s.Y1, E2RGJhaZrY2),
				new HtVec(s.X2, s.Y1, E2RGJhaZrY2),
				new HtVec(s.X2, s.Y2, E2RGJhaZrY2),
				new HtVec(s.X1, s.Y2, E2RGJhaZrY2)
			});
			Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
			double num = 25.0;
			double num2 = s.Thickness * num;
			if (!(num2 <= 0.01))
			{
				dictionary[key2] = num2;
			}
			if (s.CaseLoads.Count <= 0)
			{
				if (!(s.QDead <= 0.001))
				{
					if (!dictionary.ContainsKey(key3))
					{
						dictionary[key3] = s.QDead;
					}
					else
					{
						dictionary[key3] += s.QDead;
					}
				}
				if (!(s.QLive <= 0.001))
				{
					if (!dictionary.ContainsKey(key))
					{
						dictionary[key] = s.QLive;
					}
					else
					{
						dictionary[key] += s.QLive;
					}
				}
			}
			else
			{
				foreach (KeyValuePair<string, double> caseLoad in s.CaseLoads)
				{
					double num3 = caseLoad.Value;
					if (s.CaseLoadDirections != null && s.CaseLoadDirections.TryGetValue(caseLoad.Key, out var value))
					{
						if (value == HtFrameLoadCoordSys.GlobalX || value == HtFrameLoadCoordSys.GlobalY || value == HtFrameLoadCoordSys.Local1 || value == HtFrameLoadCoordSys.Local2)
						{
							continue;
						}
						if (value == HtFrameLoadCoordSys.GlobalZ || value == HtFrameLoadCoordSys.Local3)
						{
							num3 = 0.0 - caseLoad.Value;
						}
					}
					if (!dictionary.ContainsKey(caseLoad.Key))
					{
						dictionary[caseLoad.Key] = num3;
					}
					else
					{
						dictionary[caseLoad.Key] += num3;
					}
				}
			}
			if (dictionary.Count == 0)
			{
				continue;
			}
			int count = list.Count;
			if (count != 4)
			{
				double num4 = FemShellMeshBuilder.Area(list);
				double num5 = 0.0;
				for (int num6 = 0; num6 < count; num6++)
				{
					num5 += (list[(num6 + 1) % count] - list[num6]).Length;
				}
				double num7 = ((!(num5 <= 0.0)) ? (num4 / num5 * 2.0) : 1.5);
				for (int num8 = 0; num8 < count; num8++)
				{
					HtVec htVec_ = list[num8];
					HtVec htVec_2 = list[(num8 + 1) % count];
					foreach (var (femMember, jndNSqJn3ot, end) in FemLoadApplier.Kt3N1K90afA(list_0, htVec_, htVec_2))
					{
						foreach (KeyValuePair<string, double> item4 in dictionary)
						{
							double num9 = item4.Value * num7 * 0.5;
							((FemSolverModel)(object)list_0).Loads.Add(new FemFrameLoad
							{
								PqZNSOVyZdB = femMember.Id,
								Case = item4.Key,
								JndNSqJn3ot = jndNSqJn3ot,
								End = end,
								Force = new HtVec(0.0, 0.0, 0.0 - num9),
								GGQNSghhbA2 = new HtVec(0.0, 0.0, 0.0 - num9),
								lNJNSK8uVjR = false
							});
						}
					}
				}
				continue;
			}
			HtVec htVec = list[0];
			HtVec htVec2 = list[1];
			HtVec htVec3 = list[2];
			HtVec htVec4 = list[3];
			double length = (htVec2 - htVec).Length;
			double length2 = (htVec3 - htVec2).Length;
			double length3 = (htVec4 - htVec3).Length;
			double length4 = (htVec - htVec4).Length;
			double val = (length + length3) * 0.5;
			double val2 = (length2 + length4) * 0.5;
			double num10 = Math.Max(val, val2);
			double num11 = Math.Min(val, val2);
			Gu8GJwqqZtW = num11 * 0.5;
			for (int num12 = 0; num12 < 4; num12++)
			{
				HtVec htVec5 = list[num12];
				HtVec htVec6 = list[(num12 + 1) % 4];
				HtVec htVec7 = htVec6 - htVec5;
				f57GJQPrk1g = htVec7.Length;
				if (!(f57GJQPrk1g >= 0.1))
				{
					continue;
				}
				HtVec htVec8 = htVec7.Unit();
				SvRGJ66ilg6 = f57GJQPrk1g >= num10 - 0.15;
				List<(FemMember, HtVec, HtVec)> list2 = FemLoadApplier.Kt3N1K90afA(list_0, htVec5, htVec6);
				if (list2.Count == 0)
				{
					continue;
				}
				foreach (var item5 in list2)
				{
					FemMember item = item5.Item1;
					HtVec item2 = item5.Item2;
					HtVec item3 = item5.Item3;
					double val3 = (item2 - htVec5).Dot(htVec8) / f57GJQPrk1g;
					double val4 = (item3 - htVec5).Dot(htVec8) / f57GJQPrk1g;
					val3 = Math.Max(0.0, Math.Min(1.0, val3));
					val4 = Math.Max(0.0, Math.Min(1.0, val4));
					if (!(Math.Abs(val4 - val3) >= 0.01))
					{
						continue;
					}
					int num13 = 6;
					double num14 = (val4 - val3) / 6.0;
					for (int num15 = 0; num15 < num13; num15++)
					{
						double num16 = val3 + (double)num15 * num14;
						double num17 = num16 + num14;
						HtVec jndNSqJn3ot2 = htVec5 + htVec8 * (num16 * f57GJQPrk1g);
						HtVec end2 = htVec5 + htVec8 * (num17 * f57GJQPrk1g);
						double num18 = HG4N5ZMdR2i(num16);
						double num19 = HG4N5ZMdR2i(num17);
						foreach (KeyValuePair<string, double> item6 in dictionary)
						{
							string key4 = item6.Key;
							double value2 = item6.Value;
							double num20 = value2 * num18;
							double num21 = value2 * num19;
							((FemSolverModel)(object)list_0).Loads.Add(new FemFrameLoad
							{
								PqZNSOVyZdB = item.Id,
								Case = key4,
								JndNSqJn3ot = jndNSqJn3ot2,
								End = end2,
								Force = new HtVec(0.0, 0.0, 0.0 - num20),
								GGQNSghhbA2 = new HtVec(0.0, 0.0, 0.0 - num21),
								lNJNSK8uVjR = false
							});
						}
						double HG4N5ZMdR2i(double double_0)
						{
							if (!(double_0 >= 0.0))
							{
								double_0 = 0.0;
							}
							if (!(double_0 <= 1.0))
							{
								double_0 = 1.0;
							}
							double num22 = double_0 * f57GJQPrk1g;
							if (!SvRGJ66ilg6)
							{
								double num23 = f57GJQPrk1g * 0.5;
								if (!(num22 > num23))
								{
									return num22 / num23 * Gu8GJwqqZtW;
								}
								return (f57GJQPrk1g - num22) / num23 * Gu8GJwqqZtW;
							}
							double num24 = Math.Min(Gu8GJwqqZtW, f57GJQPrk1g * 0.5);
							if (!(num22 > num24))
							{
								return num22 / num24 * Gu8GJwqqZtW;
							}
							if (num22 < f57GJQPrk1g - num24)
							{
								return Gu8GJwqqZtW;
							}
							return (f57GJQPrk1g - num22) / num24 * Gu8GJwqqZtW;
						}
					}
				}
			}
		}
		return;
		IL_0055:
		key2 = (string)obj;
		HtRevitLoadCase? htRevitLoadCase2 = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => c.Name.Equals("SDL", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("TTS", StringComparison.OrdinalIgnoreCase));
		object obj3;
		if (htRevitLoadCase2 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = htRevitLoadCase2.Name;
			if (obj3 != null)
			{
				goto IL_0090;
			}
		}
		obj3 = "SDL";
		goto IL_0090;
		IL_0090:
		key3 = (string)obj3;
		HtRevitLoadCase? htRevitLoadCase3 = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => c.Nature == "Live" || c.Name.Equals("LIVE", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("LL", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("HT", StringComparison.OrdinalIgnoreCase));
		if (htRevitLoadCase3 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = htRevitLoadCase3.Name;
			if (obj2 != null)
			{
				goto IL_00b7;
			}
		}
		obj2 = "LIVE";
		goto IL_00b7;
	}

	public static void QM3N5HXEsvK(HtFemEngine yju4XAN5B8vaWQyoLta7_0, Dictionary<string, HtRevitLoadCombination> dictionary_0)
	{
		List<HtRevitLoadCombination> list = new List<HtRevitLoadCombination>();
		HtRevitLoadCombination htRevitLoadCombination = new HtRevitLoadCombination
		{
			Id = 1,
			Name = "UCOMBO1",
			Type = "Combination"
		};
		htRevitLoadCombination.Components["Dead"] = 1.1;
		htRevitLoadCombination.Components["WALL"] = 1.15;
		htRevitLoadCombination.Components["SDL"] = 1.15;
		list.Add(htRevitLoadCombination);
		HtRevitLoadCombination htRevitLoadCombination2 = new HtRevitLoadCombination
		{
			Id = 2,
			Name = "UCOMBO2",
			Type = "Combination"
		};
		htRevitLoadCombination2.Components["Dead"] = 1.1;
		htRevitLoadCombination2.Components["WALL"] = 1.15;
		htRevitLoadCombination2.Components["SDL"] = 1.15;
		htRevitLoadCombination2.Components["LIVE"] = 1.3;
		list.Add(htRevitLoadCombination2);
		HtRevitLoadCombination htRevitLoadCombination3 = new HtRevitLoadCombination
		{
			Id = 3,
			Name = "SCOMBO1",
			Type = "Combination"
		};
		htRevitLoadCombination3.Components["Dead"] = 1.0;
		htRevitLoadCombination3.Components["WALL"] = 1.0;
		htRevitLoadCombination3.Components["SDL"] = 1.0;
		list.Add(htRevitLoadCombination3);
		HtRevitLoadCombination htRevitLoadCombination4 = new HtRevitLoadCombination
		{
			Id = 4,
			Name = "SCOMBO2",
			Type = "Combination"
		};
		htRevitLoadCombination4.Components["Dead"] = 1.0;
		htRevitLoadCombination4.Components["WALL"] = 1.0;
		htRevitLoadCombination4.Components["SDL"] = 1.0;
		htRevitLoadCombination4.Components["LIVE"] = 1.0;
		list.Add(htRevitLoadCombination4);
		HtRevitLoadCombination htRevitLoadCombination5 = new HtRevitLoadCombination
		{
			Id = 5,
			Name = "TTTX_TTTT",
			Type = "Combination"
		};
		htRevitLoadCombination5.Components["Dead"] = 1.0;
		htRevitLoadCombination5.Components["WALL"] = 1.0;
		htRevitLoadCombination5.Components["SDL"] = 1.0;
		htRevitLoadCombination5.Components["LIVE"] = 1.0;
		list.Add(htRevitLoadCombination5);
		HtRevitLoadCombination htRevitLoadCombination6 = new HtRevitLoadCombination
		{
			Id = 6,
			Name = "TTTX_TTDH",
			Type = "Combination"
		};
		htRevitLoadCombination6.Components["Dead"] = 1.0;
		htRevitLoadCombination6.Components["WALL"] = 1.0;
		htRevitLoadCombination6.Components["SDL"] = 1.0;
		htRevitLoadCombination6.Components["LIVE"] = 0.35;
		list.Add(htRevitLoadCombination6);
		HtRevitLoadCombination htRevitLoadCombination7 = new HtRevitLoadCombination
		{
			Id = 7,
			Name = "BAO_ULS",
			Type = "Envelope"
		};
		htRevitLoadCombination7.Components["UCOMBO1"] = 1.0;
		htRevitLoadCombination7.Components["UCOMBO2"] = 1.0;
		list.Add(htRevitLoadCombination7);
		HtRevitLoadCombination htRevitLoadCombination8 = new HtRevitLoadCombination
		{
			Id = 8,
			Name = "BAO_SLS",
			Type = "Envelope"
		};
		htRevitLoadCombination8.Components["TTTX_TTTT"] = 1.0;
		htRevitLoadCombination8.Components["TTTX_TTDH"] = 1.0;
		list.Add(htRevitLoadCombination8);
		foreach (HtRevitLoadCombination item in list)
		{
			((FemSolverModel)(object)dictionary_0).Combinations[item.Name] = item;
			yju4XAN5B8vaWQyoLta7_0.RevitCombinations.Add(item);
		}
	}

	public static void HQZN5UwQUoU(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		FemSolverModel model = yju4XAN5B8vaWQyoLta7_0.FemModel ?? AwFN5nfovyq(yju4XAN5B8vaWQyoLta7_0);
		model.MeshSize = ((yju4XAN5B8vaWQyoLta7_0.MeshSize <= 0.0) ? 0.5 : yju4XAN5B8vaWQyoLta7_0.MeshSize);
		model.MeshMethod = yju4XAN5B8vaWQyoLta7_0.MeshMethod ?? "Auto";
		model.xOtNWJtpdEW = yju4XAN5B8vaWQyoLta7_0.MeshOrthogonalBay;
		model.VIDNWDrFbFJ = yju4XAN5B8vaWQyoLta7_0.MeshUseEmitters;
		model.C6BNWbObYBs = yju4XAN5B8vaWQyoLta7_0.MeshEmitterH0;
		model.T0rNWvLPVbP = yju4XAN5B8vaWQyoLta7_0.MeshGrowthQ;
		model.EbvNWBpT1N8 = yju4XAN5B8vaWQyoLta7_0.MeshPreferQuad;
		model.JcoNWGHutyX = yju4XAN5B8vaWQyoLta7_0.MeshConforming;
		model.foFNWhv6yxI = yju4XAN5B8vaWQyoLta7_0.MeshSmoothing;
		List<FemElement> source = FemShellMeshBuilder.UkjN8xM3TQo(model);
		yju4XAN5B8vaWQyoLta7_0.ShellMesh.Clear();
		foreach (FemElement item in source.Where((FemElement e) => e.Panel != null))
		{
			HtVec[] array = item.Nodes.Select((int i) => model.Nodes[i].P).ToArray();
			yju4XAN5B8vaWQyoLta7_0.ShellMesh.Add(new HtShellQuad
			{
				Story = item.Panel.Story,
				Bay = item.Panel.Id,
				Z = array.Average((HtVec v) => v.Z),
				Vertices = array,
				P1 = (X: array[0].X, Y: array[0].Y),
				P2 = (X: array[1].X, Y: array[1].Y),
				P3 = (X: array[2].X, Y: array[2].Y),
				P4 = (X: array[3].X, Y: array[3].Y),
				Cx = array.Average((HtVec v) => v.X),
				Cy = array.Average((HtVec v) => v.Y)
			});
		}
	}

	public static HtCaseResultSnapshot joqN5LwOFFx(HtFemEngine yju4XAN5B8vaWQyoLta7_0, object object_1, string string_0, Dictionary<string, double> dictionary_0)
	{
		List<(HtCaseResultSnapshot, double)> list = new List<(HtCaseResultSnapshot, double)>();
		foreach (KeyValuePair<string, double> item13 in dictionary_0)
		{
			string key = item13.Key;
			double value = item13.Value;
			if (Math.Abs(value) < 1E-12 || string.Equals(key, string_0, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			if (!yju4XAN5B8vaWQyoLta7_0.CaseResultsCache.TryGetValue(key, out var value2))
			{
				tpmN8YRlftp(yju4XAN5B8vaWQyoLta7_0, key);
				if (!yju4XAN5B8vaWQyoLta7_0.CaseResultsCache.TryGetValue(key, out value2))
				{
					continue;
				}
			}
			list.Add((value2, value));
		}
		if (list.Count != 0)
		{
			HtCaseResultSnapshot item = list[0].Item1;
			HtCaseResultSnapshot htCaseResultSnapshot = new HtCaseResultSnapshot
			{
				Residual = list.Max(((HtCaseResultSnapshot Snap, double Factor) s) => s.Snap.Residual)
			};
			HtVec totalForce = default;
			HtVec totalReaction = default;
			foreach (var (htCaseResultSnapshot2, num) in list)
			{
				totalForce += htCaseResultSnapshot2.TotalForce * num;
				totalReaction += htCaseResultSnapshot2.TotalReaction * num;
			}
			htCaseResultSnapshot.TotalForce = totalForce;
			htCaseResultSnapshot.TotalReaction = totalReaction;
			foreach (HtBeam b in yju4XAN5B8vaWQyoLta7_0.Beams)
			{
				int tMIGR9O5v9B = b.Id;
				double num2 = 0.0;
				double num3 = 0.0;
				double num4 = 0.0;
				double num5 = 0.0;
				double num6 = 0.0;
				double num7 = 0.0;
				double num8 = 0.0;
				double num9 = 0.0;
				List<HtStationForce> item2 = item.Beams.FirstOrDefault(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple11) => tuple11.BeamId == tMIGR9O5v9B).Stations;
				List<HtStationForce> list2 = new List<HtStationForce>();
				if (item2 != null && item2.Count > 0)
				{
					for (int num10 = 0; num10 < item2.Count; num10++)
					{
						HtStationForce htStationForce = item2[num10];
						list2.Add(new HtStationForce(htStationForce.X, 0.0)
						{
							IsMeshNode = htStationForce.IsMeshNode
						});
					}
				}
				foreach (var item14 in list)
				{
					HtCaseResultSnapshot item3 = item14.Item1;
					double item4 = item14.Item2;
					(int, List<HtStationForce>, double, double, double, double, double, double, double, double, double, double) tuple2 = item3.Beams.FirstOrDefault(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple11) => tuple11.BeamId == tMIGR9O5v9B);
					if (tuple2.Item1 != tMIGR9O5v9B)
					{
						continue;
					}
					num2 += tuple2.Item3 * item4;
					num3 += tuple2.Item4 * item4;
					num4 += tuple2.Item5 * item4;
					num5 += tuple2.Item6 * item4;
					num6 += tuple2.Item7 * item4;
					num7 += tuple2.Item8 * item4;
					num8 += tuple2.Item11 * item4;
					num9 += tuple2.Item12 * item4;
					if (list2.Count <= 0 || tuple2.Item2 == null || tuple2.Item2.Count <= 0)
					{
						continue;
					}
					bool flag;
					if (flag = tuple2.Item2.Count == list2.Count)
					{
						for (int num11 = 0; num11 < list2.Count; num11++)
						{
							if (!(Math.Abs(list2[num11].X - tuple2.Item2[num11].X) <= 0.0001))
							{
								flag = false;
								break;
							}
						}
					}
					if (!flag)
					{
						for (int num12 = 0; num12 < list2.Count; num12++)
						{
							double x = list2[num12].X;
							list2[num12].M3 += wUGN8drtE7K(tuple2.Item2, x, (HtStationForce st) => st.M3) * item4;
							list2[num12].V2 += wUGN8drtE7K(tuple2.Item2, x, (HtStationForce st) => st.V2) * item4;
							list2[num12].N += wUGN8drtE7K(tuple2.Item2, x, (HtStationForce st) => st.N) * item4;
							list2[num12].M2 += wUGN8drtE7K(tuple2.Item2, x, (HtStationForce st) => st.M2) * item4;
							list2[num12].V3 += wUGN8drtE7K(tuple2.Item2, x, (HtStationForce st) => st.V3) * item4;
							list2[num12].T += wUGN8drtE7K(tuple2.Item2, x, (HtStationForce st) => st.T) * item4;
						}
					}
					else
					{
						for (int num13 = 0; num13 < list2.Count; num13++)
						{
							HtStationForce htStationForce2 = tuple2.Item2[num13];
							list2[num13].M3 += htStationForce2.M3 * item4;
							list2[num13].V2 += htStationForce2.V2 * item4;
							list2[num13].N += htStationForce2.N * item4;
							list2[num13].M2 += htStationForce2.M2 * item4;
							list2[num13].V3 += htStationForce2.V3 * item4;
							list2[num13].T += htStationForce2.T * item4;
						}
					}
				}
				if (list2.Count > 0)
				{
					double h0lGRjRSD0y = b.ClipStart;
					double e7oGRNqHXKK = b.ClipEnd;
					h0lGRjRSD0y = Math.Min(h0lGRjRSD0y, b.L * 0.35);
					e7oGRNqHXKK = Math.Min(e7oGRNqHXKK, b.L * 0.35);
					num2 = wUGN8drtE7K(list2, h0lGRjRSD0y, (HtStationForce s) => s.M3);
					num3 = wUGN8drtE7K(list2, b.L - e7oGRNqHXKK, (HtStationForce s) => s.M3);
					num5 = wUGN8drtE7K(list2, h0lGRjRSD0y, (HtStationForce s) => s.V2);
					num6 = wUGN8drtE7K(list2, b.L - e7oGRNqHXKK, (HtStationForce s) => s.V2);
					List<HtStationForce> list3 = list2.Where((HtStationForce s) => !(s.X < h0lGRjRSD0y) && s.X <= b.L - e7oGRNqHXKK).ToList();
					if (list3.Count <= 0)
					{
						num4 = list2.Max((HtStationForce s) => s.M3);
					}
					else
					{
						double num14 = list3.Max((HtStationForce s) => s.M3);
						double num15 = list3.Min((HtStationForce s) => s.M3);
						num4 = ((num14 <= 0.0) ? num15 : num14);
					}
					num8 = list2.First().M3;
					num9 = list2.Last().M3;
				}
				double num16 = Math.Max(Math.Abs(num2), Math.Max(Math.Abs(num4), Math.Abs(num3)));
				if (list2.Count > 0)
				{
					double num17 = list2.Max((HtStationForce st) => Math.Abs(st.M3));
					if (num17 > num16)
					{
						num16 = num17;
					}
				}
				double num18 = Math.Max(Math.Abs(num5), Math.Abs(num6));
				if (list2.Count > 0)
				{
					double num19 = list2.Max((HtStationForce st) => Math.Abs(st.V2));
					if (num19 > num18)
					{
						num18 = num19;
					}
				}
				htCaseResultSnapshot.Beams.Add((tMIGR9O5v9B, list2, num2, num3, num4, num5, num6, num7, num16, num18, num8, num9));
				if (item.BeamDeformedPoints == null || !item.BeamDeformedPoints.TryGetValue(tMIGR9O5v9B, out List<(HtVec, HtVec)> value3))
				{
					continue;
				}
				List<(HtVec, HtVec)> list4 = new List<(HtVec, HtVec)>(value3.Count);
				for (int num20 = 0; num20 < value3.Count; num20++)
				{
					(HtVec, HtVec) tuple3 = value3[num20];
					HtVec item5 = default;
					foreach (var (htCaseResultSnapshot3, num21) in list)
					{
						if (htCaseResultSnapshot3.BeamDeformedPoints != null && htCaseResultSnapshot3.BeamDeformedPoints.TryGetValue(tMIGR9O5v9B, out List<(HtVec, HtVec)> value4) && num20 < value4.Count)
						{
							item5 += value4[num20].Item2 * num21;
						}
					}
					list4.Add((tuple3.Item1, item5));
				}
				htCaseResultSnapshot.BeamDeformedPoints[tMIGR9O5v9B] = list4;
			}
			foreach (HtColumn column in yju4XAN5B8vaWQyoLta7_0.Columns)
			{
				int XDBGR3OlboE = column.Id;
				double num22 = 0.0;
				double num23 = 0.0;
				double num24 = 0.0;
				double num25 = 0.0;
				double num26 = 0.0;
				double num27 = 0.0;
				double num28 = 0.0;
				double num29 = 0.0;
				double num30 = 0.0;
				double num31 = 0.0;
				List<HtStationForce> list5 = new List<HtStationForce>();
				if (item.ColumnStations != null && item.ColumnStations.TryGetValue(XDBGR3OlboE, out var value5) && value5.Count > 0)
				{
					foreach (HtStationForce item15 in value5)
					{
						list5.Add(new HtStationForce(item15.X, 0.0)
						{
							IsMeshNode = item15.IsMeshNode
						});
					}
				}
				foreach (var item16 in list)
				{
					HtCaseResultSnapshot item6 = item16.Item1;
					double item7 = item16.Item2;
					(int, double, double, double, double, double, double, double, double) tuple5 = item6.Columns.FirstOrDefault(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) tuple11) => tuple11.ColId == XDBGR3OlboE);
					if (tuple5.Item1 == XDBGR3OlboE)
					{
						num28 += tuple5.Item6 * item7;
						num29 += tuple5.Item7 * item7;
						num30 += tuple5.Item8 * item7;
						num31 += tuple5.Item9 * item7;
						if (item6.ColumnEndForces == null || !item6.ColumnEndForces.TryGetValue(XDBGR3OlboE, out (double, double, double, double) value6))
						{
							num23 += tuple5.Item2 * item7;
							num24 += tuple5.Item2 * item7;
							num26 += tuple5.Item5 * item7;
						}
						else
						{
							num23 += value6.Item1 * item7;
							num24 += value6.Item2 * item7;
							num26 += value6.Item3 * item7;
							num27 += value6.Item4 * item7;
						}
					}
					if (list5.Count > 0 && item6.ColumnStations != null && item6.ColumnStations.TryGetValue(XDBGR3OlboE, out var value7) && value7.Count == list5.Count)
					{
						for (int num32 = 0; num32 < list5.Count; num32++)
						{
							list5[num32].M3 += value7[num32].M3 * item7;
							list5[num32].V2 += value7[num32].V2 * item7;
							list5[num32].N += value7[num32].N * item7;
							list5[num32].M2 += value7[num32].M2 * item7;
							list5[num32].V3 += value7[num32].V3 * item7;
							list5[num32].T += value7[num32].T * item7;
						}
					}
				}
				num22 = ((Math.Abs(num24) < Math.Abs(num23)) ? num23 : num24);
				double num33 = Math.Max(0.2, column.L - column.TopBeamH);
				if (!(Math.Abs(num26) >= 1E-06) && num33 > 0.0001)
				{
					num26 = (num28 - num29) / num33;
				}
				if (!(Math.Abs(num27) >= 1E-06) && num33 > 0.0001)
				{
					num27 = (num30 - num31) / num33;
				}
				num25 = Math.Max(Math.Abs(num26), Math.Abs(num27));
				double item8 = Math.Max(Math.Abs(num28), Math.Abs(num30));
				double item9 = Math.Max(Math.Abs(num29), Math.Abs(num31));
				htCaseResultSnapshot.Columns.Add((XDBGR3OlboE, num22, item8, item9, num25, num28, num29, num30, num31));
				htCaseResultSnapshot.ColumnEndForces[XDBGR3OlboE] = (num23, num24, num26, num27);
				if (list5.Count > 0)
				{
					htCaseResultSnapshot.ColumnStations[XDBGR3OlboE] = list5;
				}
				if (item.ColumnDeformedPoints == null || !item.ColumnDeformedPoints.TryGetValue(XDBGR3OlboE, out List<(HtVec, HtVec)> value8))
				{
					continue;
				}
				List<(HtVec, HtVec)> list6 = new List<(HtVec, HtVec)>(value8.Count);
				for (int num34 = 0; num34 < value8.Count; num34++)
				{
					(HtVec, HtVec) tuple6 = value8[num34];
					HtVec item10 = default;
					foreach (var (htCaseResultSnapshot4, num35) in list)
					{
						if (htCaseResultSnapshot4.ColumnDeformedPoints != null && htCaseResultSnapshot4.ColumnDeformedPoints.TryGetValue(XDBGR3OlboE, out List<(HtVec, HtVec)> value9) && num34 < value9.Count)
						{
							item10 += value9[num34].Item2 * num35;
						}
					}
					list6.Add((tuple6.Item1, item10));
				}
				htCaseResultSnapshot.ColumnDeformedPoints[XDBGR3OlboE] = list6;
			}
			int count = item.ShellMesh.Count;
			for (int num36 = 0; num36 < count; num36++)
			{
				HtShellQuad htShellQuad = item.ShellMesh[num36];
				HtShellQuad htShellQuad2 = new HtShellQuad
				{
					Story = htShellQuad.Story,
					Bay = htShellQuad.Bay,
					Z = htShellQuad.Z,
					Vertices = htShellQuad.Vertices,
					P1 = htShellQuad.P1,
					P2 = htShellQuad.P2,
					P3 = htShellQuad.P3,
					P4 = htShellQuad.P4,
					Cx = htShellQuad.Cx,
					Cy = htShellQuad.Cy,
					IsWall = htShellQuad.IsWall,
					WallId = htShellQuad.WallId,
					PierLabel = htShellQuad.PierLabel,
					LocalEx = htShellQuad.LocalEx,
					LocalEy = htShellQuad.LocalEy,
					LocalEz = htShellQuad.LocalEz,
					MxxNodes = new double[4],
					MyyNodes = new double[4],
					MxyNodes = new double[4],
					UzNodes = new double[4],
					UxNodes = new double[4],
					UyNodes = new double[4]
				};
				foreach (var (htCaseResultSnapshot5, num37) in list)
				{
					if (num36 >= htCaseResultSnapshot5.ShellMesh.Count)
					{
						continue;
					}
					HtShellQuad htShellQuad3 = htCaseResultSnapshot5.ShellMesh[num36];
					htShellQuad2.Uz += htShellQuad3.Uz * num37;
					htShellQuad2.Mxx += htShellQuad3.Mxx * num37;
					htShellQuad2.Myy += htShellQuad3.Myy * num37;
					htShellQuad2.Mxy += htShellQuad3.Mxy * num37;
					htShellQuad2.Vxz += htShellQuad3.Vxz * num37;
					htShellQuad2.Vyz += htShellQuad3.Vyz * num37;
					htShellQuad2.F11 += htShellQuad3.F11 * num37;
					htShellQuad2.F22 += htShellQuad3.F22 * num37;
					htShellQuad2.F12 += htShellQuad3.F12 * num37;
					if (htShellQuad3.MxxNodes != null && htShellQuad3.MxxNodes.Length >= 4)
					{
						for (int num38 = 0; num38 < 4; num38++)
						{
							htShellQuad2.MxxNodes[num38] += htShellQuad3.MxxNodes[num38] * num37;
							htShellQuad2.MyyNodes[num38] += htShellQuad3.MyyNodes[num38] * num37;
							htShellQuad2.MxyNodes[num38] += htShellQuad3.MxyNodes[num38] * num37;
							htShellQuad2.UzNodes[num38] += htShellQuad3.UzNodes[num38] * num37;
							htShellQuad2.UxNodes[num38] += htShellQuad3.UxNodes[num38] * num37;
							htShellQuad2.UyNodes[num38] += htShellQuad3.UyNodes[num38] * num37;
						}
					}
				}
				htCaseResultSnapshot.ShellMesh.Add(htShellQuad2);
			}
			if (item.PierForces != null && item.PierForces.Count > 0)
			{
				List<Dictionary<string, HtPierForceResult>> list7 = list.Select(((HtCaseResultSnapshot Snap, double Factor) s) => (from htPierForceResult_0 in s.Snap.PierForces ?? new List<HtPierForceResult>()
					group htPierForceResult_0 by $"{htPierForceResult_0.PierLabel}|{htPierForceResult_0.Story}|{(int)Math.Round(htPierForceResult_0.ZBot * 1000.0)}").ToDictionary((IGrouping<string, HtPierForceResult> g) => g.Key, (IGrouping<string, HtPierForceResult> g) => g.First())).ToList();
				foreach (HtPierForceResult pierForce in item.PierForces)
				{
					string key2 = y1NN5P6AWhs(pierForce);
					HtPierForceResult htPierForceResult = new HtPierForceResult
					{
						PierLabel = pierForce.PierLabel,
						Story = pierForce.Story,
						LevelName = pierForce.LevelName,
						LoadCase = string_0,
						ZBot = pierForce.ZBot,
						ZTop = pierForce.ZTop,
						Length = pierForce.Length,
						Thickness = pierForce.Thickness
					};
					for (int num39 = 0; num39 < list.Count; num39++)
					{
						double item11 = list[num39].Item2;
						if (list7[num39].TryGetValue(key2, out var value10))
						{
							htPierForceResult.P_Bot += value10.P_Bot * item11;
							htPierForceResult.V2_Bot += value10.V2_Bot * item11;
							htPierForceResult.V3_Bot += value10.V3_Bot * item11;
							htPierForceResult.M2_Bot += value10.M2_Bot * item11;
							htPierForceResult.M3_Bot += value10.M3_Bot * item11;
							htPierForceResult.P_Top += value10.P_Top * item11;
							htPierForceResult.V2_Top += value10.V2_Top * item11;
							htPierForceResult.V3_Top += value10.V3_Top * item11;
							htPierForceResult.M2_Top += value10.M2_Top * item11;
							htPierForceResult.M3_Top += value10.M3_Top * item11;
						}
					}
					htCaseResultSnapshot.PierForces.Add(htPierForceResult);
				}
			}
			int count2 = item.Nodes.Count;
			for (int num40 = 0; num40 < count2; num40++)
			{
				int item12 = item.Nodes[num40].NodeId;
				double[] array = new double[6];
				double[] array2 = new double[6];
				foreach (var (htCaseResultSnapshot6, num41) in list)
				{
					if (num40 < htCaseResultSnapshot6.Nodes.Count)
					{
						(int, double[], double[]) tuple10 = htCaseResultSnapshot6.Nodes[num40];
						for (int num42 = 0; num42 < 6; num42++)
						{
							array[num42] += tuple10.Item2[num42] * num41;
							array2[num42] += tuple10.Item3[num42] * num41;
						}
					}
				}
				htCaseResultSnapshot.Nodes.Add((item12, array, array2));
			}
			return htCaseResultSnapshot;
		}
		return new HtCaseResultSnapshot();
	}

	public static void ghGN5C1lF6Z(HtFemEngine yju4XAN5B8vaWQyoLta7_0, object object_1, HtCaseResultSnapshot htCaseResultSnapshot_0)
	{
		Clear(yju4XAN5B8vaWQyoLta7_0);
		Dictionary<int, HtBeam> dictionary = yju4XAN5B8vaWQyoLta7_0.Beams.ToDictionary((HtBeam b) => b.Id);
		foreach (var beam in htCaseResultSnapshot_0.Beams)
		{
			if (dictionary.TryGetValue(beam.BeamId, out var value))
			{
				value.Stations = new List<HtStationForce>(beam.Stations);
				value.Mleft = beam.Mleft;
				value.Mright = beam.Mright;
				value.Mmid = beam.Mmid;
				value.Vleft = beam.Vleft;
				value.Vright = beam.Vright;
				value.N = beam.N;
				value.Mmax = beam.Mmax;
				value.Vmax = beam.Vmax;
				value.MleftCenter = beam.MleftCenter;
				value.MrightCenter = beam.MrightCenter;
				if (htCaseResultSnapshot_0.BeamDeformedPoints != null && htCaseResultSnapshot_0.BeamDeformedPoints.TryGetValue(value.Id, out List<(HtVec, HtVec)> value2))
				{
					value.DeformedPoints = new List<(HtVec, HtVec)>(value2);
				}
			}
		}
		Dictionary<int, HtColumn> dictionary2 = yju4XAN5B8vaWQyoLta7_0.Columns.ToDictionary((HtColumn c) => c.Id);
		foreach (var column in htCaseResultSnapshot_0.Columns)
		{
			if (dictionary2.TryGetValue(column.ColId, out var value3))
			{
				value3.N = column.N;
				value3.Mtop = column.Mtop;
				value3.Mbot = column.Mbot;
				value3.V = column.V;
				value3.M3_top = column.M3Top;
				value3.M3_bot = column.M3Bot;
				value3.M2_top = column.M2Top;
				value3.M2_bot = column.M2Bot;
				if (htCaseResultSnapshot_0.ColumnEndForces == null || !htCaseResultSnapshot_0.ColumnEndForces.TryGetValue(value3.Id, out (double, double, double, double) value4))
				{
					double num = Math.Max(0.2, value3.L - value3.TopBeamH);
					value3.V2 = ((num <= 0.0001) ? 0.0 : ((value3.M3_top - value3.M3_bot) / num));
					value3.V3 = ((num <= 0.0001) ? 0.0 : ((value3.M2_top - value3.M2_bot) / num));
					value3.N_top = value3.N;
					value3.N_bot = value3.N;
				}
				else
				{
					(value3.N_top, value3.N_bot, value3.V2, value3.V3) = value4;
				}
				if (!(Math.Abs(value3.V) >= 1E-06))
				{
					value3.V = Math.Max(Math.Abs(value3.V2), Math.Abs(value3.V3));
				}
				if (htCaseResultSnapshot_0.ColumnStations != null && htCaseResultSnapshot_0.ColumnStations.TryGetValue(value3.Id, out var value5))
				{
					value3.Stations = new List<HtStationForce>(value5);
				}
				if (htCaseResultSnapshot_0.ColumnDeformedPoints != null && htCaseResultSnapshot_0.ColumnDeformedPoints.TryGetValue(value3.Id, out List<(HtVec, HtVec)> value6))
				{
					value3.DeformedPoints = new List<(HtVec, HtVec)>(value6);
				}
			}
		}
		yju4XAN5B8vaWQyoLta7_0.ShellMesh.AddRange(htCaseResultSnapshot_0.ShellMesh);
		foreach (var node in htCaseResultSnapshot_0.Nodes)
		{
			if (node.NodeId < ((FemSolverModel)object_1).Nodes.Count)
			{
				Array.Copy(node.U, ((FemSolverModel)object_1).Nodes[node.NodeId].U, 6);
				Array.Copy(node.Reaction, ((FemSolverModel)object_1).Nodes[node.NodeId].svaNScdluyq, 6);
			}
		}
		qbHN8zudDlR(yju4XAN5B8vaWQyoLta7_0, (List<FemNode>)object_1);
		((FemSolverModel)object_1).y8KNWwmDgQF = htCaseResultSnapshot_0.Residual;
		((FemSolverModel)object_1).ydvNWQTuM4l = htCaseResultSnapshot_0.TotalForce;
		((FemSolverModel)object_1).jOcNW6uEPre = htCaseResultSnapshot_0.TotalReaction;
	}

	private static void m4YN5iZ0QIc(HtFemEngine yju4XAN5B8vaWQyoLta7_0, List<FemNode> list_0, string string_0, HtRevitLoadCombination? revitCombo)
	{
		List<string> list = new List<string>();
		if (revitCombo == null || revitCombo.Components.Count <= 0)
		{
			if (!string_0.Equals("BAO_ULS", StringComparison.OrdinalIgnoreCase))
			{
				if (string_0.Equals("BAO_SLS", StringComparison.OrdinalIgnoreCase))
				{
					list = (from htRevitLoadCombination in yju4XAN5B8vaWQyoLta7_0.RevitCombinations
						where (htRevitLoadCombination.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || htRevitLoadCombination.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase)) && !htRevitLoadCombination.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase)
						select htRevitLoadCombination.Name).ToList();
				}
			}
			else
			{
				list = (from htRevitLoadCombination in yju4XAN5B8vaWQyoLta7_0.RevitCombinations
					where (htRevitLoadCombination.Name.StartsWith("UCOMBO", StringComparison.OrdinalIgnoreCase) || htRevitLoadCombination.Name.StartsWith("COMB_", StringComparison.OrdinalIgnoreCase)) && !htRevitLoadCombination.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase)
					select htRevitLoadCombination.Name).ToList();
			}
		}
		else
		{
			list.AddRange(revitCombo.Components.Keys);
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (string item18 in list)
		{
			if (!yju4XAN5B8vaWQyoLta7_0.CaseResultsCache.ContainsKey(item18))
			{
				try
				{
					tpmN8YRlftp(yju4XAN5B8vaWQyoLta7_0, item18);
				}
				catch
				{
				}
			}
		}
		List<HtCaseResultSnapshot> list2 = new List<HtCaseResultSnapshot>();
		foreach (string item19 in list)
		{
			if (yju4XAN5B8vaWQyoLta7_0.CaseResultsCache.TryGetValue(item19, out var value))
			{
				list2.Add(value);
			}
		}
		if (list2.Count == 0)
		{
			return;
		}
		HtCaseResultSnapshot htCaseResultSnapshot = new HtCaseResultSnapshot
		{
			Residual = list2.Max((HtCaseResultSnapshot s) => s.Residual),
			TotalForce = list2[0].TotalForce,
			TotalReaction = list2[0].TotalReaction
		};
		foreach (HtBeam b in yju4XAN5B8vaWQyoLta7_0.Beams)
		{
			List<(int, List<HtStationForce>, double, double, double, double, double, double, double, double, double, double)> list3 = list2.Select((HtCaseResultSnapshot s) => ((int, List<HtStationForce>, double, double, double, double, double, double, double, double, double, double))s.Beams.FirstOrDefault(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple) => tuple.BeamId == b.Id)).Where(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple) => tuple.BeamId == b.Id).ToList();
			if (list3.Count == 0)
			{
				continue;
			}
			double num = list3.Min(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple) => tuple.Mleft);
			double num2 = list3.Max(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple) => tuple.Mleft);
			double num3 = ((Math.Abs(num) < Math.Abs(num2)) ? num2 : num);
			double num4 = list3.Min(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple) => tuple.Mright);
			double num5 = list3.Max(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple) => tuple.Mright);
			double num6 = ((Math.Abs(num4) < Math.Abs(num5)) ? num5 : num4);
			double num7 = list3.Max(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple) => tuple.Mmid);
			double num8 = list3.Min(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple) => tuple.Mmid);
			double num9 = ((num7 <= 0.0) ? num8 : num7);
			double item = list3.OrderByDescending(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple) => Math.Abs(tuple.Vleft)).First().Item6;
			double item2 = list3.OrderByDescending(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple) => Math.Abs(tuple.Vright)).First().Item7;
			double item3 = list3.OrderByDescending(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple) => Math.Abs(tuple.N)).First().Item8;
			double item4 = Math.Max(Math.Abs(num3), Math.Max(Math.Abs(num9), Math.Abs(num6)));
			double item5 = Math.Max(Math.Abs(item), Math.Abs(item2));
			double num10 = list3.Min(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple) => tuple.MleftCenter);
			double num11 = list3.Max(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple) => tuple.MleftCenter);
			double item6 = ((Math.Abs(num10) < Math.Abs(num11)) ? num11 : num10);
			double num12 = list3.Min(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple) => tuple.MrightCenter);
			double num13 = list3.Max(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) tuple) => tuple.MrightCenter);
			double item7 = ((Math.Abs(num12) < Math.Abs(num13)) ? num13 : num12);
			List<HtStationForce> HM8GRbE5IEr = list3[0].Item2;
			List<HtStationForce> list4 = new List<HtStationForce>();
			if (HM8GRbE5IEr == null || HM8GRbE5IEr.Count <= 0)
			{
				list4.Add(new HtStationForce(0.0, num3, item, item3));
				list4.Add(new HtStationForce(b.L / 2.0, num9, 0.0, item3));
				list4.Add(new HtStationForce(b.L, num6, item2, item3));
			}
			else
			{
				for (int k = 0; k < HM8GRbE5IEr.Count; k++)
				{
					double x = HM8GRbE5IEr[k].X;
					double num14 = ((!(b.L <= 0.01)) ? (x / b.L) : 0.5);
					List<double> source = list3.Select(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) s) => (s.Stations == null || s.Stations.Count != HM8GRbE5IEr.Count || !(Math.Abs(s.Stations[k].X - x) < 0.0001)) ? wUGN8drtE7K(s.Stations, x, (HtStationForce st) => st.M3) : s.Stations[k].M3).ToList();
					double num15 = source.Min();
					double num16 = source.Max();
					double m;
					if (!(num14 < 0.25) && num14 <= 0.75)
					{
						m = ((num16 <= 0.0) ? num15 : num16);
					}
					else
					{
						m = ((num15 >= 0.0) ? num16 : num15);
					}
					double v = (from value5 in list3.Select(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) s) => (s.Stations == null || s.Stations.Count != HM8GRbE5IEr.Count || !(Math.Abs(s.Stations[k].X - x) < 0.0001)) ? wUGN8drtE7K(s.Stations, x, (HtStationForce st) => st.V2) : s.Stations[k].V2).ToList()
						orderby Math.Abs(value5) descending
						select value5).First();
					double n = (from value5 in list3.Select(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) s) => (s.Stations == null || s.Stations.Count != HM8GRbE5IEr.Count || !(Math.Abs(s.Stations[k].X - x) < 0.0001)) ? wUGN8drtE7K(s.Stations, x, (HtStationForce st) => st.N) : s.Stations[k].N).ToList()
						orderby Math.Abs(value5) descending
						select value5).First();
					list4.Add(new HtStationForce(x, m, v, n)
					{
						IsMeshNode = HM8GRbE5IEr[k].IsMeshNode
					});
				}
			}
			htCaseResultSnapshot.Beams.Add((b.Id, list4, num3, num6, num9, item, item2, item3, item4, item5, item6, item7));
			if (list2[0].BeamDeformedPoints.TryGetValue(b.Id, out List<(HtVec, HtVec)> value2))
			{
				htCaseResultSnapshot.BeamDeformedPoints[b.Id] = new List<(HtVec, HtVec)>(value2);
			}
		}
		foreach (HtColumn c in yju4XAN5B8vaWQyoLta7_0.Columns)
		{
			List<(int, double, double, double, double, double, double, double, double)> list5 = list2.Select((HtCaseResultSnapshot s) => ((int, double, double, double, double, double, double, double, double))s.Columns.FirstOrDefault(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) tuple) => tuple.ColId == c.Id)).Where(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) tuple) => tuple.ColId == c.Id).ToList();
			if (list5.Count == 0)
			{
				continue;
			}
			double item8 = list5.OrderByDescending(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) tuple) => Math.Abs(tuple.N)).First().Item2;
			double item9 = list5.OrderByDescending(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) tuple) => Math.Abs(tuple.M3Top)).First().Item6;
			double item10 = list5.OrderByDescending(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) tuple) => Math.Abs(tuple.M3Bot)).First().Item7;
			double item11 = list5.OrderByDescending(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) tuple) => Math.Abs(tuple.M2Top)).First().Item8;
			double item12 = list5.OrderByDescending(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) tuple) => Math.Abs(tuple.M2Bot)).First().Item9;
			double item13 = list5.Max(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) tuple) => Math.Abs(tuple.V));
			double item14 = list5.OrderByDescending(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) tuple) => Math.Abs(tuple.Mtop)).First().Item3;
			double item15 = list5.OrderByDescending(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) tuple) => Math.Abs(tuple.Mbot)).First().Item4;
			double item16 = item8;
			double item17 = item8;
			double num17 = 0.0;
			double num18 = 0.0;
			List<(double, double, double, double)> list6 = (from s in list2
				where s.ColumnEndForces != null && s.ColumnEndForces.ContainsKey(c.Id)
				select ((double, double, double, double))s.ColumnEndForces[c.Id]).ToList();
			if (list6.Count <= 0)
			{
				double num19 = Math.Max(0.2, c.L - c.TopBeamH);
				num17 = ((num19 <= 0.0001) ? 0.0 : ((item9 - item10) / num19));
				num18 = ((num19 <= 0.0001) ? 0.0 : ((item11 - item12) / num19));
			}
			else
			{
				item16 = list6.OrderByDescending(((double NTop, double NBot, double V2, double V3) tuple) => Math.Abs(tuple.NTop)).First().Item1;
				item17 = list6.OrderByDescending(((double NTop, double NBot, double V2, double V3) tuple) => Math.Abs(tuple.NBot)).First().Item2;
				num17 = list6.OrderByDescending(((double NTop, double NBot, double V2, double V3) tuple) => Math.Abs(tuple.V2)).First().Item3;
				num18 = list6.OrderByDescending(((double NTop, double NBot, double V2, double V3) tuple) => Math.Abs(tuple.V3)).First().Item4;
			}
			htCaseResultSnapshot.Columns.Add((c.Id, item8, item14, item15, item13, item9, item10, item11, item12));
			htCaseResultSnapshot.ColumnEndForces[c.Id] = (item16, item17, num17, num18);
			if (list2[0].ColumnDeformedPoints.TryGetValue(c.Id, out List<(HtVec, HtVec)> value3))
			{
				htCaseResultSnapshot.ColumnDeformedPoints[c.Id] = new List<(HtVec, HtVec)>(value3);
			}
		}
		if (list2[0].ShellMesh.Count > 0)
		{
			int dB0GRIk3iVk;
			for (dB0GRIk3iVk = 0; dB0GRIk3iVk < list2[0].ShellMesh.Count; dB0GRIk3iVk++)
			{
				HtShellQuad htShellQuad = list2[0].ShellMesh[dB0GRIk3iVk];
				List<HtShellQuad> source2 = (from s in list2
					where s.ShellMesh.Count > dB0GRIk3iVk
					select s.ShellMesh[dB0GRIk3iVk]).ToList();
				HtShellQuad htShellQuad2 = new HtShellQuad
				{
					Vertices = htShellQuad.Vertices,
					Story = htShellQuad.Story,
					Z = htShellQuad.Z,
					P1 = htShellQuad.P1,
					P2 = htShellQuad.P2,
					P3 = htShellQuad.P3,
					P4 = htShellQuad.P4,
					Cx = htShellQuad.Cx,
					Cy = htShellQuad.Cy,
					Bay = htShellQuad.Bay,
					IsWall = htShellQuad.IsWall,
					WallId = htShellQuad.WallId,
					PierLabel = htShellQuad.PierLabel,
					LocalEx = htShellQuad.LocalEx,
					LocalEy = htShellQuad.LocalEy,
					LocalEz = htShellQuad.LocalEz,
					Uz = source2.OrderByDescending((HtShellQuad q) => Math.Abs(q.Uz)).First().Uz,
					Mxx = source2.OrderByDescending((HtShellQuad q) => Math.Abs(q.Mxx)).First().Mxx,
					Myy = source2.OrderByDescending((HtShellQuad q) => Math.Abs(q.Myy)).First().Myy,
					Mxy = source2.OrderByDescending((HtShellQuad q) => Math.Abs(q.Mxy)).First().Mxy,
					Vxz = source2.OrderByDescending((HtShellQuad q) => Math.Abs(q.Vxz)).First().Vxz,
					Vyz = source2.OrderByDescending((HtShellQuad q) => Math.Abs(q.Vyz)).First().Vyz,
					F11 = source2.OrderByDescending((HtShellQuad q) => Math.Abs(q.F11)).First().F11,
					F22 = source2.OrderByDescending((HtShellQuad q) => Math.Abs(q.F22)).First().F22,
					F12 = source2.OrderByDescending((HtShellQuad q) => Math.Abs(q.F12)).First().F12
				};
				if (htShellQuad.MxxNodes != null)
				{
					int YAqGR51r5ZT;
					for (YAqGR51r5ZT = 0; YAqGR51r5ZT < 4; YAqGR51r5ZT++)
					{
						double[] mxxNodes = htShellQuad2.MxxNodes;
						int num20 = YAqGR51r5ZT;
						double[] mxxNodes2 = source2.OrderByDescending((HtShellQuad q) => Math.Abs((q.MxxNodes == null || q.MxxNodes.Length <= YAqGR51r5ZT) ? 0.0 : q.MxxNodes[YAqGR51r5ZT])).First().MxxNodes;
						mxxNodes[num20] = ((mxxNodes2 == null) ? 0.0 : mxxNodes2[YAqGR51r5ZT]);
						double[] myyNodes = htShellQuad2.MyyNodes;
						int num21 = YAqGR51r5ZT;
						double[] myyNodes2 = source2.OrderByDescending((HtShellQuad q) => Math.Abs((q.MyyNodes == null || q.MyyNodes.Length <= YAqGR51r5ZT) ? 0.0 : q.MyyNodes[YAqGR51r5ZT])).First().MyyNodes;
						myyNodes[num21] = ((myyNodes2 == null) ? 0.0 : myyNodes2[YAqGR51r5ZT]);
						double[] mxyNodes = htShellQuad2.MxyNodes;
						int num22 = YAqGR51r5ZT;
						double[] mxyNodes2 = source2.OrderByDescending((HtShellQuad q) => Math.Abs((q.MxyNodes == null || q.MxyNodes.Length <= YAqGR51r5ZT) ? 0.0 : q.MxyNodes[YAqGR51r5ZT])).First().MxyNodes;
						mxyNodes[num22] = ((mxyNodes2 == null) ? 0.0 : mxyNodes2[YAqGR51r5ZT]);
						double[] uzNodes = htShellQuad2.UzNodes;
						int num23 = YAqGR51r5ZT;
						double[] uzNodes2 = source2.OrderByDescending((HtShellQuad q) => Math.Abs((q.UzNodes != null && q.UzNodes.Length > YAqGR51r5ZT) ? q.UzNodes[YAqGR51r5ZT] : 0.0)).First().UzNodes;
						uzNodes[num23] = ((uzNodes2 == null) ? 0.0 : uzNodes2[YAqGR51r5ZT]);
					}
				}
				htCaseResultSnapshot.ShellMesh.Add(htShellQuad2);
			}
		}
		if (list2[0].PierForces != null && list2[0].PierForces.Count > 0)
		{
			List<Dictionary<string, HtPierForceResult>> list7 = list2.Select((HtCaseResultSnapshot s) => (from htPierForceResult_0 in s.PierForces ?? new List<HtPierForceResult>()
				group htPierForceResult_0 by $"{htPierForceResult_0.PierLabel}|{htPierForceResult_0.Story}|{(int)Math.Round(htPierForceResult_0.ZBot * 1000.0)}").ToDictionary((IGrouping<string, HtPierForceResult> g) => g.Key, (IGrouping<string, HtPierForceResult> g) => g.First())).ToList();
			foreach (HtPierForceResult pierForce in list2[0].PierForces)
			{
				string key = LZKN5RXydrh(pierForce);
				List<HtPierForceResult> list8 = new List<HtPierForceResult>();
				foreach (Dictionary<string, HtPierForceResult> item20 in list7)
				{
					if (item20.TryGetValue(key, out var value4))
					{
						list8.Add(value4);
					}
				}
				if (list8.Count != 0)
				{
					htCaseResultSnapshot.PierForces.Add(new HtPierForceResult
					{
						PierLabel = pierForce.PierLabel,
						Story = pierForce.Story,
						LevelName = pierForce.LevelName,
						LoadCase = string_0,
						ZBot = pierForce.ZBot,
						ZTop = pierForce.ZTop,
						Length = pierForce.Length,
						Thickness = pierForce.Thickness,
						P_Bot = list8.OrderByDescending((HtPierForceResult htPierForceResult) => Math.Abs(htPierForceResult.P_Bot)).First().P_Bot,
						V2_Bot = list8.OrderByDescending((HtPierForceResult htPierForceResult) => Math.Abs(htPierForceResult.V2_Bot)).First().V2_Bot,
						V3_Bot = list8.OrderByDescending((HtPierForceResult htPierForceResult) => Math.Abs(htPierForceResult.V3_Bot)).First().V3_Bot,
						M2_Bot = list8.OrderByDescending((HtPierForceResult htPierForceResult) => Math.Abs(htPierForceResult.M2_Bot)).First().M2_Bot,
						M3_Bot = list8.OrderByDescending((HtPierForceResult htPierForceResult) => Math.Abs(htPierForceResult.M3_Bot)).First().M3_Bot,
						P_Top = list8.OrderByDescending((HtPierForceResult htPierForceResult) => Math.Abs(htPierForceResult.P_Top)).First().P_Top,
						V2_Top = list8.OrderByDescending((HtPierForceResult htPierForceResult) => Math.Abs(htPierForceResult.V2_Top)).First().V2_Top,
						V3_Top = list8.OrderByDescending((HtPierForceResult htPierForceResult) => Math.Abs(htPierForceResult.V3_Top)).First().V3_Top,
						M2_Top = list8.OrderByDescending((HtPierForceResult htPierForceResult) => Math.Abs(htPierForceResult.M2_Top)).First().M2_Top,
						M3_Top = list8.OrderByDescending((HtPierForceResult htPierForceResult) => Math.Abs(htPierForceResult.M3_Top)).First().M3_Top
					});
				}
			}
		}
		int OWGGROJFJMS;
		for (OWGGROJFJMS = 0; OWGGROJFJMS < ((FemSolverModel)(object)list_0).Nodes.Count; OWGGROJFJMS++)
		{
			List<(int, double[], double[])> list9 = list2.Select((HtCaseResultSnapshot s) => ((int, double[], double[]))s.Nodes.FirstOrDefault(((int NodeId, double[] U, double[] Reaction) tuple) => tuple.NodeId == OWGGROJFJMS)).Where(((int NodeId, double[] U, double[] Reaction) tuple) => tuple.NodeId == OWGGROJFJMS && tuple.U != null).ToList();
			if (list9.Count <= 0)
			{
				continue;
			}
			double[] array = new double[6];
			double[] array2 = new double[6];
			int d;
			for (d = 0; d < 6; d++)
			{
				array[d] = list9.OrderByDescending(((int NodeId, double[] U, double[] Reaction) tuple) => Math.Abs(tuple.U[d])).First().Item2[d];
				array2[d] = list9.OrderByDescending(((int NodeId, double[] U, double[] Reaction) tuple) => Math.Abs(tuple.Reaction[d])).First().Item3[d];
			}
			htCaseResultSnapshot.Nodes.Add((OWGGROJFJMS, array, array2));
		}
		yju4XAN5B8vaWQyoLta7_0.CaseResultsCache[string_0] = htCaseResultSnapshot;
		ghGN5C1lF6Z(yju4XAN5B8vaWQyoLta7_0, list_0, htCaseResultSnapshot);
	}

	public static int oQtN5eTGKyn(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		if (yju4XAN5B8vaWQyoLta7_0.Columns.Count != 0 || yju4XAN5B8vaWQyoLta7_0.Walls.Count != 0)
		{
			double num = double.MaxValue;
			foreach (HtColumn column in yju4XAN5B8vaWQyoLta7_0.Columns)
			{
				if (column.NBot != null && column.NBot.Z < num)
				{
					num = column.NBot.Z;
				}
			}
			foreach (HtWall wall in yju4XAN5B8vaWQyoLta7_0.Walls)
			{
				double num2 = Math.Min(wall.ZBot, wall.ZTop);
				if (num2 < num)
				{
					num = num2;
				}
			}
			if (num == double.MaxValue)
			{
				num = 0.0;
			}
			FemSolverModel femModel = yju4XAN5B8vaWQyoLta7_0.FemModel;
			if (femModel == null)
			{
				return 0;
			}
			int num3 = 0;
			foreach (HtColumn column2 in yju4XAN5B8vaWQyoLta7_0.Columns)
			{
				if (column2.NBot != null && !(Math.Abs(column2.NBot.Z - num) >= 0.1))
				{
					HtVec p = new HtVec(column2.NBot.X, column2.NBot.Y, column2.NBot.Z);
					if (!femModel.Supports.Any((FemSupport s) => s.Kind == 0 && s.S16NStV6GDI.Any((HtVec b) => (b - p).Length < 0.002)))
					{
						int index = femModel.AddNode(p);
						femModel.Nodes[index].Fixed = new bool[6] { true, true, true, true, true, true };
						femModel.Supports.Add(new FemSupport
						{
							Kind = 0,
							S16NStV6GDI = new List<HtVec> { p },
							Fixed = new bool[6] { true, true, true, true, true, true }
						});
						num3++;
					}
				}
			}
			foreach (HtWall wall2 in yju4XAN5B8vaWQyoLta7_0.Walls)
			{
				if (!wall2.AutoRestrainBase)
				{
					continue;
				}
				double num4 = Math.Min(wall2.ZBot, wall2.ZTop);
				if (!(Math.Abs(num4 - num) >= 0.1))
				{
					HtVec bJ3GRFoAkZK = new HtVec(wall2.X1, wall2.Y1, num4);
					HtVec yQ4GRYRQEhy = new HtVec(wall2.X2, wall2.Y2, num4);
					if (!femModel.Supports.Any((FemSupport s) => s.Kind == 0 && s.S16NStV6GDI.Any((HtVec b) => !((b - bJ3GRFoAkZK).Length >= 0.002) || (b - yQ4GRYRQEhy).Length < 0.002)) && !femModel.Supports.Any((FemSupport s) =>
					{
						if (s.Kind != 1 || s.S16NStV6GDI.Count < 2)
						{
							return false;
						}
						if ((s.S16NStV6GDI[0] - bJ3GRFoAkZK).Length < 0.002 && (s.S16NStV6GDI[1] - yQ4GRYRQEhy).Length < 0.002)
						{
							return true;
						}
						return (s.S16NStV6GDI[0] - yQ4GRYRQEhy).Length < 0.002 && (s.S16NStV6GDI[1] - bJ3GRFoAkZK).Length < 0.002;
					}))
					{
						int index2 = femModel.AddNode(bJ3GRFoAkZK);
						int index3 = femModel.AddNode(yQ4GRYRQEhy);
						femModel.Nodes[index2].Fixed = new bool[6] { true, true, true, true, true, true };
						femModel.Nodes[index3].Fixed = new bool[6] { true, true, true, true, true, true };
						femModel.Supports.Add(new FemSupport
						{
							Kind = 1,
							S16NStV6GDI = new List<HtVec> { bJ3GRFoAkZK, yQ4GRYRQEhy },
							Fixed = new bool[6] { true, true, true, true, true, true }
						});
						num3++;
					}
				}
			}
			femModel.I16NWZjLyMo.RemoveAll((FemModelIssue d) => d.Issue.Contains("gối tựa") || d.Issue.Contains("ràng buộc") || d.Issue.Contains("rigid"));
			return num3;
		}
		return 0;
	}

	public static List<HtPierForceResult> VUkN5lOIgEy(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string? comboOrCase = null, string? pierFilter = null)
	{
		object obj;
		if (yju4XAN5B8vaWQyoLta7_0 != null)
		{
			if (string.IsNullOrWhiteSpace(comboOrCase))
			{
				obj = yju4XAN5B8vaWQyoLta7_0.CaseResultsCache.Keys.FirstOrDefault();
				if (obj == null)
				{
					HtRevitLoadCombination? htRevitLoadCombination = yju4XAN5B8vaWQyoLta7_0.RevitCombinations.FirstOrDefault((HtRevitLoadCombination c) => c.IsRun);
					if (htRevitLoadCombination != null)
					{
						obj = htRevitLoadCombination.Name;
						if (obj != null)
						{
							goto IL_002c;
						}
					}
					else
					{
						obj = null;
					}
					HtRevitLoadCase? htRevitLoadCase = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault();
					if (htRevitLoadCase != null)
					{
						obj = htRevitLoadCase.Name;
						if (obj != null)
						{
							goto IL_002c;
						}
					}
					else
					{
						obj = null;
					}
					obj = "Dead";
				}
			}
			else
			{
				obj = comboOrCase;
			}
			goto IL_002c;
		}
		return new List<HtPierForceResult>();
		IL_002c:
		string lSYGJVqM1MO = (string)obj;
		if (!yju4XAN5B8vaWQyoLta7_0.CaseResultsCache.TryGetValue(lSYGJVqM1MO, out var value) || value == null)
		{
			tpmN8YRlftp(yju4XAN5B8vaWQyoLta7_0, lSYGJVqM1MO);
			if (!yju4XAN5B8vaWQyoLta7_0.CaseResultsCache.TryGetValue(lSYGJVqM1MO, out value) || value == null)
			{
				return new List<HtPierForceResult>();
			}
		}
		return (from pf in value.PierForces ?? new List<HtPierForceResult>()
			where string.IsNullOrWhiteSpace(pierFilter) || string.Equals(pf.PierLabel, pierFilter, StringComparison.OrdinalIgnoreCase)
			select new HtPierForceResult
			{
				PierLabel = pf.PierLabel,
				Story = pf.Story,
				LevelName = pf.LevelName,
				LoadCase = lSYGJVqM1MO,
				ZBot = pf.ZBot,
				ZTop = pf.ZTop,
				Length = pf.Length,
				Thickness = pf.Thickness,
				P_Bot = pf.P_Bot,
				V2_Bot = pf.V2_Bot,
				V3_Bot = pf.V3_Bot,
				M2_Bot = pf.M2_Bot,
				M3_Bot = pf.M3_Bot,
				P_Top = pf.P_Top,
				V2_Top = pf.V2_Top,
				V3_Top = pf.V3_Top,
				M2_Top = pf.M2_Top,
				M3_Top = pf.M3_Top
			}).OrderBy((HtPierForceResult pf) => pf.PierLabel, StringComparer.OrdinalIgnoreCase).ThenBy((HtPierForceResult pf) => pf.Story).ThenBy((HtPierForceResult pf) => pf.ZBot)
			.ToList();
	}

	private static List<HtPierForceResult> oeqN5M3D7dX(HtFemEngine yju4XAN5B8vaWQyoLta7_0, List<FemNode> list_0, List<FemElement> list_1, string string_0)
	{
		List<HtPierForceResult> list = new List<HtPierForceResult>();
		List<FemElement> list2 = list_1.Where((FemElement el) => el.Panel != null && el.Panel.rv5NSyLgrw8 && el.Panel.Wall != null && el.zpyNW1g9ier != null && el.zpyNW1g9ier.Length >= 24).ToList();
		if (list2.Count != 0)
		{
			foreach (IGrouping<string, FemElement> item in from el in list2
				group el by AjqN5JCvO7E(el.Panel.Wall))
			{
				List<FemElement> list3 = item.ToList();
				List<HtWall> list4 = (from el in list3
					select el.Panel.Wall into w
					group w by w.Id into g
					select g.First()).ToList();
				HtWall htWall = list4[0];
				int Bw0GJsui964 = htWall.Story;
				string pierLabel;
				if (string.IsNullOrWhiteSpace(htWall.PierLabel))
				{
					pierLabel = (string.IsNullOrWhiteSpace(htWall.Name) ? $"W{htWall.Id}" : htWall.Name);
				}
				else
				{
					pierLabel = htWall.PierLabel;
				}
				HtLevel? htLevel = yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == Bw0GJsui964);
				object obj;
				if (htLevel != null)
				{
					obj = htLevel.Name;
					if (obj != null)
					{
						goto IL_00ed;
					}
				}
				else
				{
					obj = null;
				}
				obj = $"T{Bw0GJsui964}";
				goto IL_00ed;
				IL_00ed:
				string levelName = (string)obj;
				double num = list4.Min((HtWall w) => Math.Min(w.ZBot, w.ZTop));
				double num2 = list4.Max((HtWall w) => Math.Max(w.ZBot, w.ZTop));
				double num3 = 0.0;
				double num4 = 0.0;
				double num5 = 0.0;
				double num6 = 0.0;
				double num7 = 0.0;
				double num8 = 0.0;
				foreach (HtWall item2 in list4)
				{
					double num9 = Math.Max(1E-06, item2.Length);
					num3 += num9;
					num4 += 0.5 * (item2.X1 + item2.X2) * num9;
					num5 += 0.5 * (item2.Y1 + item2.Y2) * num9;
					num6 += ((item2.Thickness <= 0.0) ? 0.2 : item2.Thickness) * num9;
					double num10 = item2.X2 - item2.X1;
					double num11 = item2.Y2 - item2.Y1;
					if (!(num7 * num10 + num8 * num11 >= 0.0) && Math.Abs(num7) + Math.Abs(num8) > 1E-06)
					{
						num10 = 0.0 - num10;
						num11 = 0.0 - num11;
					}
					num7 += num10;
					num8 += num11;
				}
				double x = num4 / Math.Max(1E-06, num3);
				double y = num5 / Math.Max(1E-06, num3);
				double thickness = num6 / Math.Max(1E-06, num3);
				HtVec htVec = new HtVec(num7, num8);
				if (!(htVec.Length >= 1E-06))
				{
					htVec = new HtVec(htWall.X2 - htWall.X1, htWall.Y2 - htWall.Y1);
				}
				htVec = ((htVec.Length <= 1E-06) ? new HtVec(1.0, 0.0) : htVec.Unit());
				HtVec b = new HtVec(0.0, 0.0, 1.0).Cross(htVec).Unit();
				HtVec htVec2 = new HtVec(x, y, num);
				HtVec htVec3 = new HtVec(x, y, num2);
				HtVec htVec4 = default;
				HtVec htVec5 = default;
				HtVec htVec6 = default;
				HtVec htVec7 = default;
				foreach (FemElement item3 in list3)
				{
					double[] array = new double[24];
					for (int num12 = 0; num12 < 24; num12++)
					{
						double num13 = 0.0 - item3.F[num12];
						for (int num14 = 0; num14 < 24; num14++)
						{
							num13 += item3.K[num12, num14] * item3.zpyNW1g9ier[num14];
						}
						array[num12] = num13;
					}
					for (int num15 = 0; num15 < 4; num15++)
					{
						HtVec p = ((FemSolverModel)(object)list_0).Nodes[item3.Nodes[num15]].P;
						int num16 = num15 * 6;
						HtVec htVec8 = item3.gJ0NWSTWacu[0] * array[num16] + item3.gJ0NWSTWacu[1] * array[num16 + 1] + item3.gJ0NWSTWacu[2] * array[num16 + 2];
						HtVec htVec9 = item3.gJ0NWSTWacu[0] * array[num16 + 3] + item3.gJ0NWSTWacu[1] * array[num16 + 4] + item3.gJ0NWSTWacu[2] * array[num16 + 5];
						if (!(Math.Abs(p.Z - num) >= 0.05))
						{
							htVec4 += htVec8;
							htVec5 += htVec9 + (p - htVec2).Cross(htVec8);
						}
						if (!(Math.Abs(p.Z - num2) >= 0.05))
						{
							htVec6 += htVec8;
							htVec7 += htVec9 + (p - htVec3).Cross(htVec8);
						}
					}
				}
				list.Add(new HtPierForceResult
				{
					PierLabel = pierLabel,
					Story = Bw0GJsui964,
					LevelName = levelName,
					LoadCase = string_0,
					ZBot = num,
					ZTop = num2,
					Length = num3,
					Thickness = thickness,
					P_Bot = 0.0 - htVec4.Z,
					V2_Bot = 0.0 - htVec4.Dot(htVec),
					V3_Bot = 0.0 - htVec4.Dot(b),
					M2_Bot = 0.0 - htVec5.Dot(htVec),
					M3_Bot = 0.0 - htVec5.Dot(b),
					P_Top = htVec6.Z,
					V2_Top = htVec6.Dot(htVec),
					V3_Top = htVec6.Dot(b),
					M2_Top = htVec7.Dot(htVec),
					M3_Top = htVec7.Dot(b)
				});
			}
			return list.OrderBy((HtPierForceResult r) => r.PierLabel, StringComparer.OrdinalIgnoreCase).ThenBy((HtPierForceResult r) => r.Story).ThenBy((HtPierForceResult r) => r.ZBot)
				.ToList();
		}
		return list;
	}

	private static int wLbN59ijN5w(HashSet<int> hashSet_0, int int_0)
	{
		int i;
		for (i = Math.Max(1, int_0); !hashSet_0.Add(i); i++)
		{
		}
		return i;
	}

	private static bool ppAN5xx7gCJ(HtSlab? htSlab_0)
	{
		if (htSlab_0 == null)
		{
			return false;
		}
		if (!htSlab_0.IsPureOpening)
		{
			if (!htSlab_0.HasOpening)
			{
				return false;
			}
			if (htSlab_0.Thickness <= 0.001)
			{
				return true;
			}
			return htSlab_0.Name.StartsWith("OP", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static bool gWFN5mEtLH9(string? string_0, out HtVec htVec_0)
	{
		htVec_0 = default;
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = string_0.Trim().ToUpperInvariant();
			if (text.StartsWith("WALL") || text.StartsWith("TUONG") || text.StartsWith("GRAV") || text.StartsWith("DEAD") || text.StartsWith("SDL"))
			{
				return false;
			}
			string text2 = text.Replace(" ", "").Replace("_", "").Replace("-", "")
				.Replace("+", "");
			double num = ((text.IndexOf("-", StringComparison.Ordinal) >= 0 && text.IndexOf("+", StringComparison.Ordinal) < 0) ? (-1.0) : 1.0);
			if (text2.StartsWith("WIND") || text2.StartsWith("GIO") || text2 == "WX" || text2 == "WY" || text.StartsWith("W_") || text.StartsWith("W-") || text.StartsWith("W+"))
			{
				bool flag = text2.EndsWith("X") || text2.IndexOf("WINDX", StringComparison.Ordinal) >= 0 || text2.IndexOf("GIOX", StringComparison.Ordinal) >= 0;
				bool flag2 = text2.EndsWith("Y") || text2.IndexOf("WINDY", StringComparison.Ordinal) >= 0 || text2.IndexOf("GIOY", StringComparison.Ordinal) >= 0;
				if (!flag && !flag2)
				{
					flag = text2.IndexOf("X", StringComparison.Ordinal) >= 0 && text2.IndexOf("Y", StringComparison.Ordinal) < 0;
					flag2 = text2.IndexOf("Y", StringComparison.Ordinal) >= 0 && text2.IndexOf("X", StringComparison.Ordinal) < 0;
				}
				if (!flag || flag2)
				{
					if (!flag2 || flag)
					{
						return false;
					}
					htVec_0 = new HtVec(0.0, num);
					return true;
				}
				htVec_0 = new HtVec(num, 0.0);
				return true;
			}
			return false;
		}
		return false;
	}

	private static HtVec ulbN5jCku6L(HtFrameLoadCoordSys htFrameLoadCoordSys_0, HtVec htVec_0, HtVec htVec_1)
	{
		HtVec htVec = ((htVec_0.Length <= 1E-09) ? new HtVec(1.0, 0.0) : htVec_0.Unit());
		HtVec htVec2 = htVec_1 - htVec * htVec_1.Dot(htVec);
		if (!(htVec2.Length >= 1E-08))
		{
			HtVec htVec3 = ((Math.Abs(htVec.Z) >= 0.9) ? new HtVec(1.0, 0.0) : new HtVec(0.0, 0.0, 1.0));
			htVec2 = htVec3 - htVec * htVec3.Dot(htVec);
		}
		htVec2 = htVec2.Unit();
		HtVec htVec4 = htVec.Cross(htVec2).Unit();
		return htFrameLoadCoordSys_0 switch
		{
			HtFrameLoadCoordSys.GlobalX => new HtVec(1.0, 0.0), 
			HtFrameLoadCoordSys.GlobalY => new HtVec(0.0, 1.0), 
			HtFrameLoadCoordSys.GlobalZ => new HtVec(0.0, 0.0, 1.0), 
			HtFrameLoadCoordSys.Local1 => htVec, 
			HtFrameLoadCoordSys.Local2 => htVec2, 
			HtFrameLoadCoordSys.Local3 => htVec4, 
			_ => new HtVec(0.0, 0.0, -1.0), 
		};
	}

	private static void YjRN5NSyP3U(object object_1, object object_2, HtFrameLoadAssignment htFrameLoadAssignment_0, double double_0)
	{
		HtVec p = ((FemSolverModel)object_1).Nodes[((FemMember)object_2).p8INSwraEM3].P;
		HtVec htVec = ((FemSolverModel)object_1).Nodes[((FemMember)object_2).End].P - p;
		double num = Math.Max(1E-06, (htVec.Length <= 1E-06) ? double_0 : htVec.Length);
		HtVec htVec2 = ulbN5jCku6L(htFrameLoadAssignment_0.CoordSys, htVec, ((FemMember)object_2).By4NS6TFQK1);
		double num2 = 1.0;
		if (htFrameLoadAssignment_0.CoordSys == HtFrameLoadCoordSys.ProjectedZ)
		{
			num2 = Math.Sqrt(htVec.X * htVec.X + htVec.Y * htVec.Y) / num;
		}
		if (htFrameLoadAssignment_0.Kind != HtFrameLoadKind.Point)
		{
			double val;
			double val2;
			if (htFrameLoadAssignment_0.Kind != HtFrameLoadKind.Uniform && (htFrameLoadAssignment_0.Kind != HtFrameLoadKind.Trapezoidal || !(Math.Abs(htFrameLoadAssignment_0.Dist1) < 1E-09) || !(Math.Abs(htFrameLoadAssignment_0.Dist2) < 1E-09)))
			{
				if (htFrameLoadAssignment_0.IsRelative)
				{
					val = htFrameLoadAssignment_0.Dist1;
				}
				else
				{
					val = ((num <= 1E-06) ? 0.0 : (htFrameLoadAssignment_0.Dist1 / num));
				}
				if (htFrameLoadAssignment_0.IsRelative)
				{
					val2 = htFrameLoadAssignment_0.Dist2;
				}
				else
				{
					val2 = ((num <= 1E-06) ? 1.0 : (htFrameLoadAssignment_0.Dist2 / num));
				}
				val = Math.Max(0.0, Math.Min(1.0, val));
				val2 = Math.Max(0.0, Math.Min(1.0, val2));
			}
			else
			{
				val = 0.0;
				val2 = 1.0;
			}
			if (val2 > val + 1E-06)
			{
				double num3 = htFrameLoadAssignment_0.Q1 * num2;
				double num4;
				if (htFrameLoadAssignment_0.Kind != HtFrameLoadKind.Uniform)
				{
					num4 = ((htFrameLoadAssignment_0.Kind == HtFrameLoadKind.Partial && !(Math.Abs(htFrameLoadAssignment_0.Q2) >= 1E-12)) ? num3 : (htFrameLoadAssignment_0.Q2 * num2));
				}
				else
				{
					num4 = num3;
				}
				if (Math.Abs(num3) >= 1E-12 || !(Math.Abs(num4) < 1E-12))
				{
					((FemSolverModel)object_1).Loads.Add(new FemFrameLoad
					{
						PqZNSOVyZdB = ((FemMember)object_2).Id,
						Case = htFrameLoadAssignment_0.LoadCase,
						lNJNSK8uVjR = false,
						JndNSqJn3ot = p + htVec * val,
						End = p + htVec * val2,
						Force = htVec2 * num3,
						GGQNSghhbA2 = htVec2 * num4
					});
				}
			}
		}
		else
		{
			double val3;
			if (htFrameLoadAssignment_0.IsRelative)
			{
				val3 = htFrameLoadAssignment_0.Dist1;
			}
			else
			{
				val3 = ((!(num > 1E-06)) ? 0.0 : (htFrameLoadAssignment_0.Dist1 / num));
			}
			val3 = Math.Max(0.0, Math.Min(1.0, val3));
			double num5 = ((Math.Abs(htFrameLoadAssignment_0.P) <= 1E-12) ? htFrameLoadAssignment_0.Q1 : htFrameLoadAssignment_0.P) * num2;
			if (Math.Abs(num5) >= 1E-12)
			{
				((FemSolverModel)object_1).Loads.Add(new FemFrameLoad
				{
					PqZNSOVyZdB = ((FemMember)object_2).Id,
					Case = htFrameLoadAssignment_0.LoadCase,
					lNJNSK8uVjR = true,
					JndNSqJn3ot = p + htVec * val3,
					Force = htVec2 * num5
				});
			}
		}
	}

	private static void n7jN5cxFyZt(HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0, double double_0, out double double_1, out double double_2)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		foreach (HtSlab slab in yju4XAN5B8vaWQyoLta7_0.Slabs)
		{
			if (ppAN5xx7gCJ(slab) || slab.Thickness <= 0.001)
			{
				continue;
			}
			bool flag;
			if (!(flag = slab.Story == int_0) && slab.Boundary != null && slab.Boundary.Count > 0)
			{
				flag = Math.Abs(slab.Boundary.Average((HtVec p) => p.Z) - double_0) < 0.25;
			}
			if (!flag)
			{
				continue;
			}
			List<HtVec> list = ((slab.Boundary != null && slab.Boundary.Count >= 3) ? slab.Boundary : new List<HtVec>
			{
				new HtVec(slab.X1, slab.Y1, double_0),
				new HtVec(slab.X2, slab.Y1, double_0),
				new HtVec(slab.X2, slab.Y2, double_0),
				new HtVec(slab.X1, slab.Y2, double_0)
			});
			double num4 = Math.Abs(FemShellMeshBuilder.Area(list));
			if (!(num4 < 1E-06))
			{
				double num5 = list.Average((HtVec p) => p.X);
				double num6 = list.Average((HtVec p) => p.Y);
				num += num4;
				num2 += num4 * num5;
				num3 += num4 * num6;
			}
		}
		if (num <= 1E-06)
		{
			double num7 = 0.0;
			double num8 = 0.0;
			int num9 = 0;
			foreach (HtBeam beam in yju4XAN5B8vaWQyoLta7_0.Beams)
			{
				if (beam.N1 != null && beam.N2 != null && (beam.Story == int_0 || Math.Abs(0.5 * (beam.N1.Z + beam.N2.Z) - double_0) < 0.25))
				{
					num7 += beam.N1.X + beam.N2.X;
					num8 += beam.N1.Y + beam.N2.Y;
					num9 += 2;
				}
			}
			foreach (HtColumn column in yju4XAN5B8vaWQyoLta7_0.Columns)
			{
				if (column.NTop != null && Math.Abs(column.NTop.Z - double_0) < 0.25)
				{
					num7 += column.NTop.X;
					num8 += column.NTop.Y;
					num9++;
				}
			}
			foreach (HtWall wall in yju4XAN5B8vaWQyoLta7_0.Walls)
			{
				if (wall.Story == int_0 || Math.Abs(wall.ZTop - double_0) < 0.25)
				{
					num7 += wall.X1 + wall.X2;
					num8 += wall.Y1 + wall.Y2;
					num9 += 2;
				}
			}
			if (num9 <= 0)
			{
				double_1 = 0.0;
				double_2 = 0.0;
			}
			else
			{
				double_1 = num7 / (double)num9;
				double_2 = num8 / (double)num9;
			}
		}
		else
		{
			double_1 = num2 / num;
			double_2 = num3 / num;
		}
	}

	public static double OD0N5TtJD0i(HtColumn htColumn_0, double double_0, double double_1)
	{
		if (htColumn_0 != null)
		{
			double num = ((htColumn_0.Width <= 0.0) ? 0.22 : htColumn_0.Width);
			double num2 = ((htColumn_0.Height <= 0.0) ? 0.22 : htColumn_0.Height);
			double num3 = Math.Sqrt(double_0 * double_0 + double_1 * double_1);
			if (num3 >= 0.0001)
			{
				double num4 = double_0 / num3;
				double num5 = double_1 / num3;
				double num6 = htColumn_0.RotationDeg * Math.PI / 180.0;
				double num7 = Math.Cos(num6);
				double num8 = Math.Sin(num6);
				double value = num4 * num7 + num5 * num8;
				double value2 = (0.0 - num4) * num8 + num5 * num7;
				double num9 = num * 0.5;
				double num10 = num2 * 0.5;
				double num11 = double.MaxValue;
				if (!(Math.Abs(value) <= 1E-05))
				{
					double val = num9 / Math.Abs(value);
					num11 = Math.Min(num11, val);
				}
				if (!(Math.Abs(value2) <= 1E-05))
				{
					double val2 = num10 / Math.Abs(value2);
					num11 = Math.Min(num11, val2);
				}
				if (num11 == double.MaxValue || num11 < 0.02)
				{
					num11 = Math.Max(0.05, Math.Min(num9, num10));
				}
				return num11;
			}
			return Math.Max(num, num2) * 0.5;
		}
		return 0.0;
	}

	[CompilerGenerated]
	internal static string KCpN53fCu7d(HtVec htVec_0)
	{
		return $"{Math.Round(htVec_0.X, 3):F3}_{Math.Round(htVec_0.Y, 3):F3}_{Math.Round(htVec_0.Z, 3):F3}";
	}

	[CompilerGenerated]
	internal static string y1NN5P6AWhs(HtPierForceResult htPierForceResult_0)
	{
		return $"{htPierForceResult_0.PierLabel}|{htPierForceResult_0.Story}|{(int)Math.Round(htPierForceResult_0.ZBot * 1000.0)}";
	}

	[CompilerGenerated]
	internal static string LZKN5RXydrh(HtPierForceResult htPierForceResult_0)
	{
		return $"{htPierForceResult_0.PierLabel}|{htPierForceResult_0.Story}|{(int)Math.Round(htPierForceResult_0.ZBot * 1000.0)}";
	}

	[CompilerGenerated]
	internal static string AjqN5JCvO7E(HtWall htWall_0)
	{
		if (!string.IsNullOrWhiteSpace(htWall_0.PierLabel))
		{
			return $"S{htWall_0.Story}_P_{htWall_0.PierLabel.Trim().ToUpperInvariant()}";
		}
		return $"S{htWall_0.Story}_W_{htWall_0.Id}";
	}

	internal static bool QiVbda6Ys7iGquNfdHiC()
	{
		return N6IvFd6YnQofWoTjPtGx == null;
	}
}
