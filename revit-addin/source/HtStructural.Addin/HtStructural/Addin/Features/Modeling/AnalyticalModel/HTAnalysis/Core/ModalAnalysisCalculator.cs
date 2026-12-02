using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class ModalAnalysisCalculator
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public int MTjGD1vVAty;

		public double ijoGD7psSne;

		public List<HtWall> hJ2GDOKHxUE;

		public double p48GDqbA0nY;

		public double PyxGDgcIPru;

		public double qWNGDa77aMh;

		public double FkOGDKGoEUE;

		public Func<HtNode, bool> soRGDEJnBG1;

		internal static _003C_003Ec__DisplayClass1_0 nnwX1KIghiiRfHhIVC6k;

		internal bool o1YGD29LQ6b(HtLevel l)
		{
			return l.StoryIndex == MTjGD1vVAty - 1;
		}

		internal bool rwrGDfH956i(HtBeam b)
		{
			return b.Story == MTjGD1vVAty;
		}

		internal bool MNjGDINdJwh(HtColumn c)
		{
			return c.Story == MTjGD1vVAty;
		}

		internal bool a10GDyPMvYQ(HtColumn c)
		{
			return c.Story == MTjGD1vVAty + 1;
		}

		internal bool DomGDSuiit4(HtWall w)
		{
			if (!(Math.Abs(Math.Max(w.ZBot, w.ZTop) - ijoGD7psSne) >= 0.15))
			{
				return true;
			}
			if (w.Story != MTjGD1vVAty)
			{
				return false;
			}
			return Math.Abs(w.ZBot - ijoGD7psSne) > 0.15;
		}

		internal bool xb6GDWg80nK(HtWall w)
		{
			if (hJ2GDOKHxUE.Contains(w))
			{
				return false;
			}
			if (Math.Abs(Math.Min(w.ZBot, w.ZTop) - ijoGD7psSne) < 0.15)
			{
				return true;
			}
			return w.Story == MTjGD1vVAty + 1;
		}

		internal bool dDhGD8vNr3E(HtSlab s)
		{
			return s.Story == MTjGD1vVAty;
		}

		internal void QRGGD5VVpUj(double px, double py)
		{
			if (!(px >= p48GDqbA0nY))
			{
				p48GDqbA0nY = px;
			}
			if (!(px <= PyxGDgcIPru))
			{
				PyxGDgcIPru = px;
			}
			if (!(py >= qWNGDa77aMh))
			{
				qWNGDa77aMh = py;
			}
			if (py > FkOGDKGoEUE)
			{
				FkOGDKGoEUE = py;
			}
		}

		internal bool S1bGDuTPOsw(HtNode n)
		{
			if (n.Story == MTjGD1vVAty)
			{
				return true;
			}
			return Math.Abs(n.Z - ijoGD7psSne) < 0.15;
		}

		internal static bool sIkr1pIgwqo8SvIfFunR()
		{
			return nnwX1KIghiiRfHhIVC6k == null;
		}
	}

	private static object PLfXGI6YZMK39OwhAoTx;

	public static List<HtStoryMass> vy7NuWTQ0GL(HtFemEngine yju4XAN5B8vaWQyoLta7_0, double double_0 = 1.0, double double_1 = 0.5)
	{
		List<HtStoryMass> list = new List<HtStoryMass>();
		if (yju4XAN5B8vaWQyoLta7_0.Levels.Count != 0)
		{
			List<HtLevel> list2 = (from l in yju4XAN5B8vaWQyoLta7_0.Levels
				where l.StoryIndex >= 1
				orderby l.StoryIndex
				select l).ToList();
			if (list2.Count == 0 && yju4XAN5B8vaWQyoLta7_0.Levels.Count > 0)
			{
				list2 = yju4XAN5B8vaWQyoLta7_0.Levels.OrderBy((HtLevel l) => l.StoryIndex).ToList();
			}
			for (int num = 0; num < list2.Count; num++)
			{
				_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals45 = new _003C_003Ec__DisplayClass1_0();
				HtLevel htLevel = list2[num];
				CS_0024_003C_003E8__locals45.MTjGD1vVAty = htLevel.StoryIndex;
				CS_0024_003C_003E8__locals45.ijoGD7psSne = htLevel.Elevation;
				double num2 = ((num != 0) ? list2[num - 1].Elevation : (yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == CS_0024_003C_003E8__locals45.MTjGD1vVAty - 1)?.Elevation ?? 0.0));
				double num3 = Math.Max(0.5, CS_0024_003C_003E8__locals45.ijoGD7psSne - num2);
				double num4 = 0.0;
				double num5 = 0.0;
				double num6 = 0.0;
				double num7 = 0.0;
				double num8 = 0.0;
				double num9 = 0.0;
				List<HtBeam> list3 = yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam b) => b.Story == CS_0024_003C_003E8__locals45.MTjGD1vVAty).ToList();
				foreach (HtBeam item in list3)
				{
					double num10 = ((item.L <= 0.0) ? 3.0 : item.L);
					double num11 = ((item.Width <= 0.0) ? 0.2 : item.Width);
					double num12 = ((item.Height <= 0.0) ? 0.35 : item.Height);
					double num13 = num11 * num12 * num10 * 2.5484;
					double num14 = 0.0;
					double num15 = 0.0;
					if (item.N1 != null && item.N2 != null)
					{
						num14 = (item.N1.X + item.N2.X) / 2.0;
						num15 = (item.N1.Y + item.N2.Y) / 2.0;
					}
					double num16;
					if (item.QWall <= 0.001)
					{
						num16 = ((item.CaseLineLoads != null && item.CaseLineLoads.TryGetValue("WALL", out var value)) ? value : 0.0);
					}
					else
					{
						num16 = item.QWall;
					}
					if (!(num16 >= 0.001) && item.PartialLoads != null && item.PartialLoads.Count > 0)
					{
						num16 = item.PartialLoads.Where((HtBeamPartialLoad p) => string.Equals(p.LoadCase, "WALL", StringComparison.OrdinalIgnoreCase)).Sum((HtBeamPartialLoad p) => p.Q * p.Length) / Math.Max(0.1, num10);
					}
					double num17 = num16 * num10 / 9.80665;
					double num18 = num13 + num17;
					num4 += num18;
					num6 += num18 * num14;
					num7 += num18 * num15;
				}
				List<HtColumn> list4 = yju4XAN5B8vaWQyoLta7_0.Columns.Where((HtColumn c) => c.Story == CS_0024_003C_003E8__locals45.MTjGD1vVAty).ToList();
				foreach (HtColumn item2 in list4)
				{
					double num19 = ((item2.L <= 0.0) ? num3 : item2.L);
					double num20 = ((item2.Width <= 0.0) ? 0.22 : item2.Width);
					double num21 = ((item2.Height <= 0.0) ? 0.35 : item2.Height);
					double num22 = 0.5 * (num20 * num21 * num19 * 2.5484);
					double num23 = item2.NTop?.X ?? 0.0;
					double num24 = item2.NTop?.Y ?? 0.0;
					num4 += num22;
					num6 += num22 * num23;
					num7 += num22 * num24;
				}
				foreach (HtColumn item3 in yju4XAN5B8vaWQyoLta7_0.Columns.Where((HtColumn c) => c.Story == CS_0024_003C_003E8__locals45.MTjGD1vVAty + 1).ToList())
				{
					double num25 = ((item3.L <= 0.0) ? num3 : item3.L);
					double num26 = ((item3.Width <= 0.0) ? 0.22 : item3.Width);
					double num27 = ((item3.Height <= 0.0) ? 0.35 : item3.Height);
					double num28 = 0.5 * (num26 * num27 * num25 * 2.5484);
					double num29 = item3.NBot?.X ?? 0.0;
					double num30 = item3.NBot?.Y ?? 0.0;
					num4 += num28;
					num6 += num28 * num29;
					num7 += num28 * num30;
				}
				CS_0024_003C_003E8__locals45.hJ2GDOKHxUE = yju4XAN5B8vaWQyoLta7_0.Walls.Where((HtWall w) =>
				{
					if (!(Math.Abs(Math.Max(w.ZBot, w.ZTop) - CS_0024_003C_003E8__locals45.ijoGD7psSne) >= 0.15))
					{
						return true;
					}
					return w.Story == CS_0024_003C_003E8__locals45.MTjGD1vVAty && Math.Abs(w.ZBot - CS_0024_003C_003E8__locals45.ijoGD7psSne) > 0.15;
				}).ToList();
				foreach (HtWall item4 in CS_0024_003C_003E8__locals45.hJ2GDOKHxUE)
				{
					double length = item4.Length;
					double num31 = ((item4.Height <= 0.05) ? num3 : item4.Height);
					double num32 = ((item4.Thickness <= 0.0) ? 0.2 : item4.Thickness);
					double num33 = ((item4.WeightDensity <= 0.0) ? 2.5484 : (item4.WeightDensity / 9.80665));
					double num34 = 0.5 * (length * num32 * num31 * num33);
					double num35 = 0.5 * (item4.X1 + item4.X2);
					double num36 = 0.5 * (item4.Y1 + item4.Y2);
					num4 += num34;
					num6 += num34 * num35;
					num7 += num34 * num36;
				}
				foreach (HtWall item5 in yju4XAN5B8vaWQyoLta7_0.Walls.Where((HtWall w) =>
				{
					if (CS_0024_003C_003E8__locals45.hJ2GDOKHxUE.Contains(w))
					{
						return false;
					}
					return Math.Abs(Math.Min(w.ZBot, w.ZTop) - CS_0024_003C_003E8__locals45.ijoGD7psSne) < 0.15 || w.Story == CS_0024_003C_003E8__locals45.MTjGD1vVAty + 1;
				}).ToList())
				{
					double length2 = item5.Length;
					double num37 = ((item5.Height <= 0.05) ? num3 : item5.Height);
					double num38 = ((item5.Thickness <= 0.0) ? 0.2 : item5.Thickness);
					double num39 = ((item5.WeightDensity <= 0.0) ? 2.5484 : (item5.WeightDensity / 9.80665));
					double num40 = 0.5 * (length2 * num38 * num37 * num39);
					double num41 = 0.5 * (item5.X1 + item5.X2);
					double num42 = 0.5 * (item5.Y1 + item5.Y2);
					num4 += num40;
					num6 += num40 * num41;
					num7 += num40 * num42;
				}
				List<HtSlab> list5 = yju4XAN5B8vaWQyoLta7_0.Slabs.Where((HtSlab s) => s.Story == CS_0024_003C_003E8__locals45.MTjGD1vVAty).ToList();
				foreach (HtSlab item6 in list5)
				{
					if (item6.IsPureOpening || (item6.HasOpening && (item6.Thickness <= 0.001 || item6.Name.StartsWith("OP", StringComparison.OrdinalIgnoreCase))))
					{
						continue;
					}
					double num43;
					double num44;
					double num45;
					if (item6.Boundary == null || item6.Boundary.Count < 3)
					{
						num43 = Math.Abs(item6.X2 - item6.X1) * Math.Abs(item6.Y2 - item6.Y1);
						num44 = (item6.X1 + item6.X2) * 0.5;
						num45 = (item6.Y1 + item6.Y2) * 0.5;
					}
					else
					{
						num43 = vqTNu7xIxTB(item6.Boundary);
						if (item6.Holes != null)
						{
							foreach (List<HtVec> hole in item6.Holes)
							{
								if (hole != null && hole.Count >= 3)
								{
									num43 = Math.Max(0.0, num43 - vqTNu7xIxTB(hole));
								}
							}
						}
						num44 = item6.Boundary.Average((HtVec p) => p.X);
						num45 = item6.Boundary.Average((HtVec p) => p.Y);
					}
					if (num43 <= 0.01)
					{
						continue;
					}
					double num46 = ((item6.Thickness <= 0.0) ? 0.12 : item6.Thickness);
					double num47 = num43 * num46 * 2.5484;
					double num48 = 0.0;
					double num49 = 0.0;
					if (item6.CaseLoads == null || item6.CaseLoads.Count <= 0)
					{
						num48 = Math.Max(0.0, item6.QDead);
						num49 = Math.Max(0.0, item6.QLive);
					}
					else
					{
						foreach (KeyValuePair<string, double> nHSGDoNLRjD in item6.CaseLoads)
						{
							string text = (nHSGDoNLRjD.Key ?? string.Empty).Trim().ToUpperInvariant();
							HtRevitLoadCase htRevitLoadCase = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => string.Equals(c.Name, nHSGDoNLRjD.Key, StringComparison.OrdinalIgnoreCase));
							if (htRevitLoadCase != null && htRevitLoadCase.IsSelfWeight)
							{
								continue;
							}
							if (htRevitLoadCase == null || !string.Equals(htRevitLoadCase.Nature, "Live", StringComparison.OrdinalIgnoreCase))
							{
								switch (text)
								{
								case "LIVE":
								case "LL":
								case "HT":
									break;
								default:
									goto IL_0cbc;
								}
							}
							int num50 = 1;
							goto IL_0bac;
							IL_0cbc:
							num50 = ((text.IndexOf("HOATTAI", StringComparison.Ordinal) >= 0) ? 1 : 0);
							goto IL_0bac;
							IL_0c2a:
							int num51;
							bool flag = (byte)num51 != 0;
							if (num50 == 0)
							{
								if (flag)
								{
									num48 += Math.Max(0.0, nHSGDoNLRjD.Value);
								}
							}
							else
							{
								num49 += Math.Max(0.0, nHSGDoNLRjD.Value);
							}
							continue;
							IL_0c5c:
							num51 = 1;
							goto IL_0c2a;
							IL_0bac:
							if (htRevitLoadCase == null || (!string.Equals(htRevitLoadCase.Nature, "Dead", StringComparison.OrdinalIgnoreCase) && !string.Equals(htRevitLoadCase.Nature, "SuperDead", StringComparison.OrdinalIgnoreCase)))
							{
								switch (text)
								{
								case "SDL":
								case "TTS":
								case "DEAD":
								case "DL":
								case "WALL":
								case "TTG":
									goto IL_0c5c;
								}
								num51 = ((text.IndexOf("TINHTAI", StringComparison.Ordinal) >= 0) ? 1 : 0);
								goto IL_0c2a;
							}
							goto IL_0c5c;
						}
					}
					double num52 = num48 * num43 / 9.80665;
					double num53 = num49 * num43 / 9.80665;
					double num54 = num47 + num52;
					num4 += num54;
					num6 += num54 * num44;
					num7 += num54 * num45;
					num5 += num53;
					num8 += num53 * num44;
					num9 += num53 * num45;
				}
				if (!(num4 >= 0.1))
				{
					num4 = 10.0;
					num6 = 50.0;
					num7 = 20.0;
				}
				double num55 = double_0 * num4 + double_1 * num5;
				double num56 = double_0 * num6 + double_1 * num8;
				double num57 = double_0 * num7 + double_1 * num9;
				double value2 = ((num55 <= 0.0) ? 0.0 : (num56 / num55));
				double value3 = ((num55 <= 0.0) ? 0.0 : (num57 / num55));
				CS_0024_003C_003E8__locals45.p48GDqbA0nY = double.MaxValue;
				CS_0024_003C_003E8__locals45.PyxGDgcIPru = double.MinValue;
				CS_0024_003C_003E8__locals45.qWNGDa77aMh = double.MaxValue;
				CS_0024_003C_003E8__locals45.FkOGDKGoEUE = double.MinValue;
				foreach (HtNode item7 in yju4XAN5B8vaWQyoLta7_0.Nodes.Where((HtNode n) => n.Story == CS_0024_003C_003E8__locals45.MTjGD1vVAty || Math.Abs(n.Z - CS_0024_003C_003E8__locals45.ijoGD7psSne) < 0.15))
				{
					CS_0024_003C_003E8__locals45.QRGGD5VVpUj(item7.X, item7.Y);
				}
				foreach (HtBeam item8 in list3)
				{
					if (item8.N1 != null)
					{
						CS_0024_003C_003E8__locals45.QRGGD5VVpUj(item8.N1.X, item8.N1.Y);
					}
					if (item8.N2 != null)
					{
						CS_0024_003C_003E8__locals45.QRGGD5VVpUj(item8.N2.X, item8.N2.Y);
					}
				}
				foreach (HtColumn item9 in list4)
				{
					if (item9.NTop != null)
					{
						CS_0024_003C_003E8__locals45.QRGGD5VVpUj(item9.NTop.X, item9.NTop.Y);
					}
				}
				foreach (HtSlab item10 in list5)
				{
					if (item10.Boundary == null || item10.Boundary.Count <= 0)
					{
						CS_0024_003C_003E8__locals45.QRGGD5VVpUj(item10.X1, item10.Y1);
						CS_0024_003C_003E8__locals45.QRGGD5VVpUj(item10.X2, item10.Y2);
						continue;
					}
					foreach (HtVec item11 in item10.Boundary)
					{
						CS_0024_003C_003E8__locals45.QRGGD5VVpUj(item11.X, item11.Y);
					}
				}
				foreach (HtWall item12 in CS_0024_003C_003E8__locals45.hJ2GDOKHxUE)
				{
					CS_0024_003C_003E8__locals45.QRGGD5VVpUj(item12.X1, item12.Y1);
					CS_0024_003C_003E8__locals45.QRGGD5VVpUj(item12.X2, item12.Y2);
				}
				if (!(CS_0024_003C_003E8__locals45.p48GDqbA0nY <= CS_0024_003C_003E8__locals45.PyxGDgcIPru))
				{
					CS_0024_003C_003E8__locals45.p48GDqbA0nY = 0.0;
					CS_0024_003C_003E8__locals45.PyxGDgcIPru = 10.0;
					CS_0024_003C_003E8__locals45.qWNGDa77aMh = 0.0;
					CS_0024_003C_003E8__locals45.FkOGDKGoEUE = 6.0;
				}
				double value4 = Math.Max(1.0, CS_0024_003C_003E8__locals45.PyxGDgcIPru - CS_0024_003C_003E8__locals45.p48GDqbA0nY);
				double value5 = Math.Max(1.0, CS_0024_003C_003E8__locals45.FkOGDKGoEUE - CS_0024_003C_003E8__locals45.qWNGDa77aMh);
				double num58 = 0.0;
				double num59 = 0.0;
				foreach (HtColumn item13 in list4)
				{
					double x = ((item13.L <= 0.0) ? num3 : item13.L);
					double num60 = ((item13.Width <= 0.0) ? 0.22 : item13.Width);
					double num61 = ((item13.Height <= 0.0) ? 0.35 : item13.Height);
					double num62 = ((item13.E <= 0.0) ? 30000000.0 : item13.E);
					double num63 = num60 * Math.Pow(num61, 3.0) / 12.0;
					double num64 = num61 * Math.Pow(num60, 3.0) / 12.0;
					num58 += 12.0 * num62 * num63 / Math.Pow(x, 3.0);
					num59 += 12.0 * num62 * num64 / Math.Pow(x, 3.0);
				}
				foreach (HtWall item14 in CS_0024_003C_003E8__locals45.hJ2GDOKHxUE)
				{
					ETfNuOIhSJw(item14, num3, out var double_2, out var double_3, out var _);
					num58 += double_2;
					num59 += double_3;
				}
				if (!(num58 >= 100.0))
				{
					num58 = 50000.0;
				}
				if (!(num59 >= 100.0))
				{
					num59 = 50000.0;
				}
				list.Add(new HtStoryMass
				{
					StoryIndex = CS_0024_003C_003E8__locals45.MTjGD1vVAty,
					StoryName = htLevel.Name,
					Elevation = Math.Round(CS_0024_003C_003E8__locals45.ijoGD7psSne, 2),
					StoryHeight = Math.Round(num3, 2),
					MassDead = Math.Round(num4, 2),
					MassLive = Math.Round(num5, 2),
					TotalMass = Math.Round(num55, 2),
					Xcm = Math.Round(value2, 2),
					Ycm = Math.Round(value3, 2),
					Bx = Math.Round(value4, 2),
					By = Math.Round(value5, 2),
					Kx = Math.Round(num58, 1),
					Ky = Math.Round(num59, 1)
				});
			}
			return list;
		}
		return list;
	}

	public static ModalAnalysisResult WStNu8M1nbE(List<HtStoryMass> list_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		ModalAnalysisResult modalAnalysisResult = new ModalAnalysisResult
		{
			Stories = list_0
		};
		if (list_0.Count != 0)
		{
			double value = list_0.Sum((HtStoryMass s) => s.TotalMass);
			modalAnalysisResult.TotalBuildingMass = Math.Round(value, 2);
			List<ModalModeItem> source = (modalAnalysisResult.Modes = H4yNu5alMQ3(list_0, yju4XAN5B8vaWQyoLta7_0));
			(double, double, double[], double) tuple = upKNuu3ATpo(list_0, (HtStoryMass s) => s.Kx, (HtStoryMass s) => s.TotalMass);
			double item = tuple.Item1;
			double item2 = tuple.Item2;
			double[] item3 = tuple.Item3;
			double item4 = tuple.Item4;
			(double, double, double[], double) tuple2 = upKNuu3ATpo(list_0, (HtStoryMass s) => s.Ky, (HtStoryMass s) => s.TotalMass);
			double item5 = tuple2.Item1;
			double item6 = tuple2.Item2;
			double[] item7 = tuple2.Item3;
			double item8 = tuple2.Item4;
			ModalModeItem modalModeItem2 = source.FirstOrDefault((ModalModeItem m) => m.IsSelectedX);
			ModalModeItem modalModeItem3 = source.FirstOrDefault((ModalModeItem m) => m.IsSelectedY);
			modalAnalysisResult.T1X = ((modalModeItem2 != null && !(modalModeItem2.Period <= 0.0)) ? Math.Round(modalModeItem2.Period, 3) : Math.Round(item, 3));
			modalAnalysisResult.Freq1X = ((modalModeItem2 != null && !(modalModeItem2.Frequency <= 0.0)) ? Math.Round(modalModeItem2.Frequency, 3) : Math.Round(item2, 3));
			modalAnalysisResult.MassRatioX = ((modalModeItem2 == null) ? Math.Round(item4, 1) : Math.Round(modalModeItem2.MassRatioX, 1));
			modalAnalysisResult.ModeShapeX = item3;
			modalAnalysisResult.T1Y = ((modalModeItem3 != null && !(modalModeItem3.Period <= 0.0)) ? Math.Round(modalModeItem3.Period, 3) : Math.Round(item5, 3));
			modalAnalysisResult.Freq1Y = ((modalModeItem3 != null && !(modalModeItem3.Frequency <= 0.0)) ? Math.Round(modalModeItem3.Frequency, 3) : Math.Round(item6, 3));
			modalAnalysisResult.MassRatioY = ((modalModeItem3 == null) ? Math.Round(item8, 1) : Math.Round(modalModeItem3.MassRatioY, 1));
			modalAnalysisResult.ModeShapeY = item7;
			return modalAnalysisResult;
		}
		return modalAnalysisResult;
	}

	public static List<ModalModeItem> H4yNu5alMQ3(List<HtStoryMass> list_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0 = 10)
	{
		List<ModalModeItem> list = new List<ModalModeItem>();
		int count = list_0.Count;
		if (count != 0)
		{
			int num = 3 * count;
			double[,] array = new double[num, num];
			double[] array2 = new double[num];
			for (int i = 0; i < count; i++)
			{
				HtStoryMass htStoryMass = list_0[i];
				double num2 = Math.Max(0.01, htStoryMass.TotalMass);
				double num3 = Math.Max(1.0, htStoryMass.Bx);
				double num4 = Math.Max(1.0, htStoryMass.By);
				double val = num2 * (num3 * num3 + num4 * num4) / 12.0;
				int num5 = 3 * i;
				int num6 = 3 * i + 1;
				int num7 = 3 * i + 2;
				array2[num5] = num2;
				array2[num6] = num2;
				array2[num7] = Math.Max(0.01, val);
			}
			double[][,] array3 = new double[count][,];
			for (int j = 0; j < count; j++)
			{
				HtStoryMass s = list_0[j];
				array3[j] = new double[3, 3];
				double num8 = 0.0;
				double num9 = 0.0;
				double num10 = 0.0;
				double num11 = 0.0;
				double num12 = 0.0;
				double num13 = 0.0;
				List<HtColumn> list2 = yju4XAN5B8vaWQyoLta7_0.Columns.Where((HtColumn c) => c.Story == s.StoryIndex).ToList();
				if (list2.Count > 0)
				{
					foreach (HtColumn item3 in list2)
					{
						double x = ((item3.L <= 0.0) ? s.StoryHeight : item3.L);
						double num14 = ((item3.Width <= 0.0) ? 0.22 : item3.Width);
						double num15 = ((item3.Height <= 0.0) ? 0.35 : item3.Height);
						double num16 = ((item3.E <= 0.0) ? 30000000.0 : item3.E);
						double num17 = num14 * Math.Pow(num15, 3.0) / 12.0;
						double num18 = num15 * Math.Pow(num14, 3.0) / 12.0;
						double num19 = 12.0 * num16 * num17 / Math.Pow(x, 3.0);
						double num20 = 12.0 * num16 * num18 / Math.Pow(x, 3.0);
						double num21 = item3.NBot?.X ?? item3.NTop?.X ?? s.Xcm;
						double num22 = item3.NBot?.Y ?? item3.NTop?.Y ?? s.Ycm;
						double num23 = num21 - s.Xcm;
						double num24 = num22 - s.Ycm;
						num8 += num19;
						num9 += num20;
						num11 += num19 * num24 * num24 + num20 * num23 * num23;
						num12 += (0.0 - num19) * num24;
						num13 += num20 * num23;
					}
				}
				foreach (HtWall item4 in yju4XAN5B8vaWQyoLta7_0.Walls.Where((HtWall w) => w.Story == s.StoryIndex || Math.Abs(Math.Max(w.ZBot, w.ZTop) - s.Elevation) < 0.15).ToList())
				{
					ETfNuOIhSJw(item4, s.StoryHeight, out var double_, out var double_2, out var double_3);
					double num25 = 0.5 * (item4.X1 + item4.X2);
					double num26 = 0.5 * (item4.Y1 + item4.Y2);
					double num27 = num25 - s.Xcm;
					double num28 = num26 - s.Ycm;
					num8 += double_;
					num9 += double_2;
					num10 += double_3;
					num11 += double_ * num28 * num28 - 2.0 * double_3 * num27 * num28 + double_2 * num27 * num27;
					num12 += (0.0 - double_) * num28 + double_3 * num27;
					num13 += (0.0 - double_3) * num28 + double_2 * num27;
				}
				if (!(num8 >= 100.0))
				{
					num8 = Math.Max(100.0, s.Kx);
				}
				if (!(num9 >= 100.0))
				{
					num9 = Math.Max(100.0, s.Ky);
				}
				if (!(num11 >= 100.0))
				{
					double num29 = Math.Max(1.0, s.Bx);
					double num30 = Math.Max(1.0, s.By);
					num11 = 0.5 * (num8 + num9) * (num29 * num29 + num30 * num30) / 12.0;
				}
				array3[j][0, 0] = num8;
				array3[j][0, 1] = num10;
				array3[j][1, 0] = num10;
				array3[j][1, 1] = num9;
				array3[j][2, 2] = num11;
				array3[j][0, 2] = num12;
				array3[j][2, 0] = num12;
				array3[j][1, 2] = num13;
				array3[j][2, 1] = num13;
			}
			for (int num31 = 0; num31 < count; num31++)
			{
				int num32 = 3 * num31;
				for (int num33 = 0; num33 < 3; num33++)
				{
					for (int num34 = 0; num34 < 3; num34++)
					{
						array[num32 + num33, num32 + num34] += array3[num31][num33, num34];
						if (num31 < count - 1)
						{
							array[num32 + num33, num32 + num34] += array3[num31 + 1][num33, num34];
						}
					}
				}
				if (num31 <= 0)
				{
					continue;
				}
				int num35 = 3 * (num31 - 1);
				for (int num36 = 0; num36 < 3; num36++)
				{
					for (int num37 = 0; num37 < 3; num37++)
					{
						array[num32 + num36, num35 + num37] -= array3[num31][num36, num37];
						array[num35 + num36, num32 + num37] -= array3[num31][num36, num37];
					}
				}
			}
			double[,] array4 = new double[num, num];
			for (int num38 = 0; num38 < num; num38++)
			{
				for (int num39 = 0; num39 < num; num39++)
				{
					array4[num38, num39] = array[num38, num39] / Math.Sqrt(array2[num38] * array2[num39]);
				}
			}
			(double[], double[,]) tuple = lPpNu1hXuxU(array4);
			double[] item = tuple.Item1;
			double[,] item2 = tuple.Item2;
			List<(int, double)> list3 = new List<(int, double)>();
			for (int num40 = 0; num40 < num; num40++)
			{
				if (!(item[num40] <= 1E-06))
				{
					list3.Add((num40, item[num40]));
				}
			}
			list3.Sort(((int Index, double Lambda) a, (int Index, double Lambda) b) => a.Lambda.CompareTo(b.Lambda));
			int num41 = Math.Min(int_0, list3.Count);
			double num42 = list_0.Sum((HtStoryMass htStoryMass2) => htStoryMass2.TotalMass);
			if (!(num42 >= 0.0001))
			{
				num42 = 1.0;
			}
			for (int num43 = 0; num43 < num41; num43++)
			{
				(int, double) tuple2 = list3[num43];
				double num44 = Math.Sqrt(tuple2.Item2);
				double num45 = Math.PI * 2.0 / num44;
				double value = 1.0 / num45;
				double[] array5 = new double[num];
				for (int num46 = 0; num46 < num; num46++)
				{
					array5[num46] = item2[num46, tuple2.Item1] / Math.Sqrt(array2[num46]);
				}
				double num47 = 0.0;
				double num48 = 0.0;
				double num49 = 0.0;
				for (int num50 = 0; num50 < count; num50++)
				{
					double totalMass = list_0[num50].TotalMass;
					double num51 = array2[3 * num50 + 2];
					double num52 = array5[3 * num50];
					double num53 = array5[3 * num50 + 1];
					double num54 = array5[3 * num50 + 2];
					num47 += totalMass * num52;
					num48 += totalMass * num53;
					num49 += totalMass * num52 * num52 + totalMass * num53 * num53 + num51 * num54 * num54;
				}
				double num55 = ((num49 <= 1E-09) ? 0.0 : (num47 * num47 / num49));
				double num56 = ((num49 <= 1E-09) ? 0.0 : (num48 * num48 / num49));
				double value2 = Math.Min(100.0, num55 / num42 * 100.0);
				double value3 = Math.Min(100.0, num56 / num42 * 100.0);
				list.Add(new ModalModeItem
				{
					ModeId = num43 + 1,
					Period = Math.Round(num45, 4),
					Frequency = Math.Round(value, 4),
					MassRatioX = Math.Round(value2, 2),
					MassRatioY = Math.Round(value3, 2),
					IsSelectedX = false,
					IsSelectedY = false
				});
			}
			if (list.Count > 0)
			{
				ModalModeItem modalModeItem2 = list.OrderByDescending((ModalModeItem m) => m.MassRatioX).First();
				if (modalModeItem2.MassRatioX <= 0.01)
				{
					list[0].IsSelectedX = true;
				}
				else
				{
					modalModeItem2.IsSelectedX = true;
				}
				ModalModeItem modalModeItem3 = list.OrderByDescending((ModalModeItem m) => m.MassRatioY).First();
				if (modalModeItem3.MassRatioY <= 0.01)
				{
					if (list.Count <= 1)
					{
						list[0].IsSelectedY = true;
					}
					else
					{
						list[1].IsSelectedY = true;
					}
				}
				else
				{
					modalModeItem3.IsSelectedY = true;
				}
			}
			return list;
		}
		return list;
	}

	private static (double, double, double[], double) upKNuu3ATpo(List<HtStoryMass> list_0, Func<HtStoryMass, double> func_0, Func<HtStoryMass, double> func_1)
	{
		int count = list_0.Count;
		if (count != 1)
		{
			double[,] array = new double[count, count];
			double[] array2 = new double[count];
			for (int i = 0; i < count; i++)
			{
				array2[i] = Math.Max(0.01, func_1(list_0[i]));
				double num = Math.Max(1.0, func_0(list_0[i]));
				double num2 = ((i >= count - 1) ? 0.0 : Math.Max(1.0, func_0(list_0[i + 1])));
				array[i, i] = num + num2;
				if (i > 0)
				{
					array[i, i - 1] = 0.0 - num;
					array[i - 1, i] = 0.0 - num;
				}
			}
			double[,] array3 = new double[count, count];
			for (int j = 0; j < count; j++)
			{
				for (int k = 0; k < count; k++)
				{
					array3[j, k] = array[j, k] / Math.Sqrt(array2[j] * array2[k]);
				}
			}
			(double[], double[,]) tuple = lPpNu1hXuxU(array3);
			double[] item = tuple.Item1;
			double[,] item2 = tuple.Item2;
			int num3 = 0;
			double num4 = double.MaxValue;
			for (int l = 0; l < count; l++)
			{
				if (!(item[l] <= 1E-06) && item[l] < num4)
				{
					num4 = item[l];
					num3 = l;
				}
			}
			if (num4 == double.MaxValue || num4 <= 0.0)
			{
				num4 = 100.0;
			}
			double num5 = Math.Sqrt(num4);
			double num6 = Math.PI * 2.0 / num5;
			double item3 = 1.0 / num6;
			double[] array4 = new double[count];
			for (int m = 0; m < count; m++)
			{
				array4[m] = item2[m, num3] / Math.Sqrt(array2[m]);
			}
			double num7 = array4[count - 1];
			if (!(Math.Abs(num7) <= 1E-06))
			{
				for (int n = 0; n < count; n++)
				{
					array4[n] /= num7;
				}
			}
			double num8 = 0.0;
			double num9 = 0.0;
			double num10 = 0.0;
			for (int num11 = 0; num11 < count; num11++)
			{
				num8 += array2[num11] * array4[num11];
				num9 += array2[num11] * array4[num11] * array4[num11];
				num10 += array2[num11];
			}
			double item4 = ((num9 * num10 <= 1E-06) ? 85.0 : (Math.Pow(num8, 2.0) / (num9 * num10) * 100.0));
			return (num6, item3, array4, item4);
		}
		double num12 = Math.Max(1.0, func_0(list_0[0]));
		double num13 = Math.Max(0.1, func_1(list_0[0]));
		double num14 = Math.Sqrt(num12 / num13);
		double num15 = Math.PI * 2.0 / num14;
		double item5 = 1.0 / num15;
		return (num15, item5, new double[1] { 1.0 }, 100.0);
	}

	public static (double[], double[,]) lPpNu1hXuxU(Array array_0, int int_0 = 100, double double_0 = 1E-10)
	{
		int length = array_0.GetLength(0);
		double[,] array = (double[,])array_0.Clone();
		double[,] array2 = new double[length, length];
		for (int i = 0; i < length; i++)
		{
			array2[i, i] = 1.0;
		}
		for (int j = 0; j < int_0; j++)
		{
			double num = 0.0;
			int num2 = 0;
			int num3 = 1;
			for (int k = 0; k < length; k++)
			{
				for (int l = k + 1; l < length; l++)
				{
					double num4 = Math.Abs(array[k, l]);
					if (!(num4 <= num))
					{
						num = num4;
						num2 = k;
						num3 = l;
					}
				}
			}
			if (!(num >= double_0))
			{
				break;
			}
			double num5 = array[num2, num2];
			double num6 = array[num3, num3];
			double num7 = array[num2, num3];
			double num8 = 0.5 * Math.Atan2(2.0 * num7, num6 - num5);
			double num9 = Math.Cos(num8);
			double num10 = Math.Sin(num8);
			for (int m = 0; m < length; m++)
			{
				if (m != num2 && m != num3)
				{
					double num11 = array[m, num2];
					double num12 = array[m, num3];
					array[m, num2] = num9 * num11 - num10 * num12;
					array[num2, m] = array[m, num2];
					array[m, num3] = num10 * num11 + num9 * num12;
					array[num3, m] = array[m, num3];
				}
			}
			array[num2, num2] = num9 * num9 * num5 - 2.0 * num10 * num9 * num7 + num10 * num10 * num6;
			array[num3, num3] = num10 * num10 * num5 + 2.0 * num10 * num9 * num7 + num9 * num9 * num6;
			array[num2, num3] = 0.0;
			array[num3, num2] = 0.0;
			for (int n = 0; n < length; n++)
			{
				double num13 = array2[n, num2];
				double num14 = array2[n, num3];
				array2[n, num2] = num9 * num13 - num10 * num14;
				array2[n, num3] = num10 * num13 + num9 * num14;
			}
		}
		double[] array3 = new double[length];
		for (int num15 = 0; num15 < length; num15++)
		{
			array3[num15] = array[num15, num15];
		}
		return (array3, array2);
	}

	private static double vqTNu7xIxTB(IList<HtVec> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count < 3)
		{
			return 0.0;
		}
		double num = 0.0;
		for (int i = 0; i < ilist_0.Count; i++)
		{
			HtVec htVec = ilist_0[i];
			HtVec htVec2 = ilist_0[(i + 1) % ilist_0.Count];
			num += htVec.X * htVec2.Y - htVec2.X * htVec.Y;
		}
		return Math.Abs(num) * 0.5;
	}

	private static void ETfNuOIhSJw(HtWall htWall_0, double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_1 = 0.0;
		double_2 = 0.0;
		double_3 = 0.0;
		if (htWall_0 == null)
		{
			return;
		}
		double length = htWall_0.Length;
		if (length >= 0.05)
		{
			double num = ((htWall_0.Height <= 0.05) ? double_0 : htWall_0.Height);
			if (num >= 0.05)
			{
				double num2 = ((htWall_0.Thickness <= 0.0) ? 0.2 : htWall_0.Thickness);
				double num3 = ((htWall_0.E <= 0.0) ? 30000000.0 : htWall_0.E);
				double num4 = ((!(htWall_0.Nu <= 0.0) && !(htWall_0.Nu >= 0.49)) ? htWall_0.Nu : 0.2);
				double num5 = num3 / (2.0 * (1.0 + num4));
				double num6 = num2 * length * length * length / 12.0;
				double num7 = 5.0 / 6.0 * num2 * length;
				double num8 = num * num * num / (12.0 * num3 * num6) + num / (num5 * num7);
				double num9 = ((num8 <= 1E-12) ? 0.0 : (1.0 / num8));
				double num10 = length * num2 * num2 * num2 / 12.0;
				double num11 = 5.0 / 6.0 * length * num2;
				double num12 = num * num * num / (12.0 * num3 * num10) + num / (num5 * num11);
				double num13 = ((num12 <= 1E-12) ? 0.0 : (1.0 / num12));
				double num14 = (htWall_0.X2 - htWall_0.X1) / length;
				double num15 = (htWall_0.Y2 - htWall_0.Y1) / length;
				double_1 = num9 * num14 * num14 + num13 * num15 * num15;
				double_2 = num9 * num15 * num15 + num13 * num14 * num14;
				double_3 = (num9 - num13) * num14 * num15;
			}
		}
	}

	internal static bool CP2d856YPg2AAL2pnSLe()
	{
		return PLfXGI6YZMK39OwhAoTx == null;
	}
}
