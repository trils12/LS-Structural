using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class FoundationDesignCalculator
{
	private class f4dVaQGGZ7C7I0Eph4ji
	{
		[CompilerGenerated]
		private HtStripFootingModel eFXGGPaIlif;

		[CompilerGenerated]
		private bool T7yGGRZqgGI;

		[CompilerGenerated]
		private double jyIGGJ6BIP4;

		[CompilerGenerated]
		private double Y9RGGDYZlVE;

		[CompilerGenerated]
		private double iE1GGbFEZ05;

		[CompilerGenerated]
		private double rfNGGvaB3AM;

		[CompilerGenerated]
		private double thjGGBuWs7n;

		[CompilerGenerated]
		private double RXIGGG0o4dq;

		[CompilerGenerated]
		private double tjfGGhw7t9a;

		[CompilerGenerated]
		private double MuCGGwKujps;

		[CompilerGenerated]
		private HtVec amfGGQ8l6Fi;

		[CompilerGenerated]
		private HtVec FNeGG6yg3Ej;

		[CompilerGenerated]
		private bool kwbGGrHuefp;

		[CompilerGenerated]
		private bool RkoGGXY23NL;

		internal static object IOFdr9I4Pc0PLlpG7LV0;

		public HtStripFootingModel Footing
		{
			[CompilerGenerated]
			get
			{
				return eFXGGPaIlif;
			}
			[CompilerGenerated]
			set
			{
				eFXGGPaIlif = value;
			}
		}

		public bool IsStart
		{
			[CompilerGenerated]
			get
			{
				return T7yGGRZqgGI;
			}
			[CompilerGenerated]
			set
			{
				T7yGGRZqgGI = value;
			}
		}

		public double Length
		{
			[CompilerGenerated]
			get
			{
				return jyIGGJ6BIP4;
			}
			[CompilerGenerated]
			set
			{
				jyIGGJ6BIP4 = value;
			}
		}

		public double Ux
		{
			[CompilerGenerated]
			get
			{
				return Y9RGGDYZlVE;
			}
			[CompilerGenerated]
			set
			{
				Y9RGGDYZlVE = value;
			}
		}

		public double Uy
		{
			[CompilerGenerated]
			get
			{
				return iE1GGbFEZ05;
			}
			[CompilerGenerated]
			set
			{
				iE1GGbFEZ05 = value;
			}
		}

		public double Nx
		{
			[CompilerGenerated]
			get
			{
				return rfNGGvaB3AM;
			}
			[CompilerGenerated]
			set
			{
				rfNGGvaB3AM = value;
			}
		}

		public double Ny
		{
			[CompilerGenerated]
			get
			{
				return thjGGBuWs7n;
			}
			[CompilerGenerated]
			set
			{
				thjGGBuWs7n = value;
			}
		}

		public double AngleRad
		{
			[CompilerGenerated]
			get
			{
				return RXIGGG0o4dq;
			}
			[CompilerGenerated]
			set
			{
				RXIGGG0o4dq = value;
			}
		}

		public double WingLeft
		{
			[CompilerGenerated]
			get
			{
				return tjfGGhw7t9a;
			}
			[CompilerGenerated]
			set
			{
				tjfGGhw7t9a = value;
			}
		}

		public double WingRight
		{
			[CompilerGenerated]
			get
			{
				return MuCGGwKujps;
			}
			[CompilerGenerated]
			set
			{
				MuCGGwKujps = value;
			}
		}

		public HtVec CornerLeft
		{
			[CompilerGenerated]
			get
			{
				return amfGGQ8l6Fi;
			}
			[CompilerGenerated]
			set
			{
				amfGGQ8l6Fi = value;
			}
		}

		public HtVec CornerRight
		{
			[CompilerGenerated]
			get
			{
				return FNeGG6yg3Ej;
			}
			[CompilerGenerated]
			set
			{
				FNeGG6yg3Ej = value;
			}
		}

		public bool HasLeftMiter
		{
			[CompilerGenerated]
			get
			{
				return kwbGGrHuefp;
			}
			[CompilerGenerated]
			set
			{
				kwbGGrHuefp = value;
			}
		}

		public bool HasRightMiter
		{
			[CompilerGenerated]
			get
			{
				return RkoGGXY23NL;
			}
			[CompilerGenerated]
			set
			{
				RkoGGXY23NL = value;
			}
		}

		internal static bool GhQXhkI4R5eWH9grk4op()
		{
			return IOFdr9I4Pc0PLlpG7LV0 == null;
		}
	}

	private static bool J57NqucwchT;

	private static object ntQeu66derXqdS8Zff6i;

	public static int ExENO4JcMCk(HtFemEngine yju4XAN5B8vaWQyoLta7_0, FoundationWorkspace foundationWorkspace_0)
	{
		if (J57NqucwchT)
		{
			return 0;
		}
		if (yju4XAN5B8vaWQyoLta7_0 != null && yju4XAN5B8vaWQyoLta7_0.Columns.Count != 0)
		{
			try
			{
				J57NqucwchT = true;
				double EjBGGznaEqW = (from c in yju4XAN5B8vaWQyoLta7_0.Columns
					where c.NBot != null
					select c.NBot.Z).DefaultIfEmpty(0.0).Min();
				List<HtColumn> list = yju4XAN5B8vaWQyoLta7_0.Columns.Where((HtColumn c) => c.NBot != null && Math.Abs(c.NBot.Z - EjBGGznaEqW) < 0.2).ToList();
				if (list.Count == 0)
				{
					return 0;
				}
				if (foundationWorkspace_0.FoundationCombos.Count == 0)
				{
					if (yju4XAN5B8vaWQyoLta7_0.RevitCombinations == null || yju4XAN5B8vaWQyoLta7_0.RevitCombinations.Count <= 0)
					{
						if (yju4XAN5B8vaWQyoLta7_0.CaseResultsCache.Keys.Count <= 0)
						{
							HtFoundationComboItem htFoundationComboItem = new HtFoundationComboItem
							{
								Name = "UCOMBO1",
								Type = "ULS",
								FormulaDisplay = "1.2*SW + 1.2*TTT + 1.3*HT",
								IsSelected = true,
								IsSelectedULS = true,
								IsSelectedSLS = false
							};
							htFoundationComboItem.Components["Dead"] = 1.2;
							htFoundationComboItem.Components["WALL"] = 1.2;
							htFoundationComboItem.Components["LIVE"] = 1.3;
							foundationWorkspace_0.FoundationCombos.Add(htFoundationComboItem);
							HtFoundationComboItem htFoundationComboItem2 = new HtFoundationComboItem
							{
								Name = "SCOMBO1",
								Type = "SLS",
								FormulaDisplay = "1.0*SW + 1.0*TTT + 1.0*HT",
								IsSelected = true,
								IsSelectedULS = false,
								IsSelectedSLS = true
							};
							htFoundationComboItem2.Components["Dead"] = 1.0;
							htFoundationComboItem2.Components["WALL"] = 1.0;
							htFoundationComboItem2.Components["LIVE"] = 1.0;
							foundationWorkspace_0.FoundationCombos.Add(htFoundationComboItem2);
						}
						else
						{
							foreach (string key in yju4XAN5B8vaWQyoLta7_0.CaseResultsCache.Keys)
							{
								bool flag = key.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) >= 0 || key.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || key.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) || key.StartsWith("SERV", StringComparison.OrdinalIgnoreCase) || key.IndexOf("TC", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("LUN", StringComparison.OrdinalIgnoreCase) >= 0;
								foundationWorkspace_0.FoundationCombos.Add(new HtFoundationComboItem
								{
									Name = key,
									Type = ((!flag) ? "ULS" : "SLS"),
									FormulaDisplay = key,
									IsSelected = true,
									IsSelectedULS = !flag,
									IsSelectedSLS = flag
								});
							}
						}
					}
					else
					{
						foreach (HtRevitLoadCombination revitCombination in yju4XAN5B8vaWQyoLta7_0.RevitCombinations)
						{
							bool flag2 = revitCombination.Name.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) >= 0 || revitCombination.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || revitCombination.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) || revitCombination.Name.StartsWith("SERV", StringComparison.OrdinalIgnoreCase) || revitCombination.Name.IndexOf("TC", StringComparison.OrdinalIgnoreCase) >= 0 || revitCombination.Name.IndexOf("LUN", StringComparison.OrdinalIgnoreCase) >= 0 || string.Equals(revitCombination.State, "SLS", StringComparison.OrdinalIgnoreCase);
							string formulaDisplay = (string.IsNullOrEmpty(revitCombination.FormulaDisplay) ? revitCombination.Name : revitCombination.FormulaDisplay);
							HtFoundationComboItem htFoundationComboItem3 = new HtFoundationComboItem
							{
								Name = revitCombination.Name,
								Type = (flag2 ? "SLS" : "ULS"),
								FormulaDisplay = formulaDisplay,
								IsSelected = true,
								IsSelectedULS = !flag2,
								IsSelectedSLS = flag2
							};
							if (revitCombination.Components != null)
							{
								foreach (KeyValuePair<string, double> component in revitCombination.Components)
								{
									htFoundationComboItem3.Components[component.Key] = component.Value;
								}
							}
							foundationWorkspace_0.FoundationCombos.Add(htFoundationComboItem3);
						}
					}
				}
				else
				{
					foreach (HtFoundationComboItem mLSGhs5hWPI in foundationWorkspace_0.FoundationCombos)
					{
						bool flag3 = mLSGhs5hWPI.Name.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) >= 0 || mLSGhs5hWPI.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || mLSGhs5hWPI.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) || mLSGhs5hWPI.Name.StartsWith("SERV", StringComparison.OrdinalIgnoreCase) || mLSGhs5hWPI.Name.IndexOf("TC", StringComparison.OrdinalIgnoreCase) >= 0 || mLSGhs5hWPI.Name.IndexOf("LUN", StringComparison.OrdinalIgnoreCase) >= 0;
						mLSGhs5hWPI.Type = (flag3 ? "SLS" : "ULS");
						if (yju4XAN5B8vaWQyoLta7_0.RevitCombinations != null)
						{
							HtRevitLoadCombination htRevitLoadCombination = yju4XAN5B8vaWQyoLta7_0.RevitCombinations.FirstOrDefault((HtRevitLoadCombination r) => r.Name.Equals(mLSGhs5hWPI.Name, StringComparison.OrdinalIgnoreCase));
							if (htRevitLoadCombination != null && htRevitLoadCombination.Components != null && htRevitLoadCombination.Components.Count > 0)
							{
								foreach (KeyValuePair<string, double> component2 in htRevitLoadCombination.Components)
								{
									mLSGhs5hWPI.Components[component2.Key] = component2.Value;
								}
							}
						}
					}
					HashSet<string> hashSet = new HashSet<string>(foundationWorkspace_0.FoundationCombos.Select((HtFoundationComboItem c) => c.Name), StringComparer.OrdinalIgnoreCase);
					if (yju4XAN5B8vaWQyoLta7_0.RevitCombinations != null)
					{
						foreach (HtRevitLoadCombination revitCombination2 in yju4XAN5B8vaWQyoLta7_0.RevitCombinations)
						{
							if (!hashSet.Contains(revitCombination2.Name))
							{
								bool flag4 = revitCombination2.Name.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) >= 0 || revitCombination2.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || revitCombination2.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) || revitCombination2.Name.StartsWith("SERV", StringComparison.OrdinalIgnoreCase) || revitCombination2.Name.IndexOf("TC", StringComparison.OrdinalIgnoreCase) >= 0 || revitCombination2.Name.IndexOf("LUN", StringComparison.OrdinalIgnoreCase) >= 0 || string.Equals(revitCombination2.State, "SLS", StringComparison.OrdinalIgnoreCase);
								HtFoundationComboItem htFoundationComboItem4 = new HtFoundationComboItem
								{
									Name = revitCombination2.Name,
									Type = (flag4 ? "SLS" : "ULS"),
									FormulaDisplay = ((!string.IsNullOrEmpty(revitCombination2.FormulaDisplay)) ? revitCombination2.FormulaDisplay : revitCombination2.Name),
									IsSelected = false
								};
								if (revitCombination2.Components != null)
								{
									foreach (KeyValuePair<string, double> component3 in revitCombination2.Components)
									{
										htFoundationComboItem4.Components[component3.Key] = component3.Value;
									}
								}
								foundationWorkspace_0.FoundationCombos.Add(htFoundationComboItem4);
							}
						}
					}
				}
				if (foundationWorkspace_0.ComboFilterOptions.Count != foundationWorkspace_0.FoundationCombos.Count + 1)
				{
					foundationWorkspace_0.ComboFilterOptions.Clear();
					foundationWorkspace_0.ComboFilterOptions.Add("TAT CA");
					foreach (HtFoundationComboItem foundationCombo in foundationWorkspace_0.FoundationCombos)
					{
						foundationWorkspace_0.ComboFilterOptions.Add(foundationCombo.Name);
					}
				}
				foundationWorkspace_0.AllBaseReactions.Clear();
				foundationWorkspace_0.BaseReactions.Clear();
				List<HtFoundationComboItem> list2 = foundationWorkspace_0.FoundationCombos.Where((HtFoundationComboItem c) => c.IsSelected).ToList();
				if (list2.Count == 0)
				{
					list2 = foundationWorkspace_0.FoundationCombos.Where((HtFoundationComboItem c) => c.Type == "ULS").ToList();
					if (list2.Count == 0)
					{
						list2 = foundationWorkspace_0.FoundationCombos.ToList();
					}
				}
				List<string> second = ((yju4XAN5B8vaWQyoLta7_0.RevitLoadCases != null && yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Count > 0) ? (from c in yju4XAN5B8vaWQyoLta7_0.RevitLoadCases
					select c.Name into n
					where !string.IsNullOrEmpty(n)
					select n).Distinct().ToList() : yju4XAN5B8vaWQyoLta7_0.CaseResultsCache.Keys.Where((string k) => !k.StartsWith("UCOMBO", StringComparison.OrdinalIgnoreCase) && !k.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) && !k.StartsWith("BAO", StringComparison.OrdinalIgnoreCase) && !k.StartsWith("COMBO", StringComparison.OrdinalIgnoreCase)).ToList());
				List<string> list3 = list2.Select((HtFoundationComboItem c) => c.Name).ToList();
				List<string> list4 = list3.Concat(second).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
				if (foundationWorkspace_0.ComboFilterOptions.Count != list4.Count + 1)
				{
					foundationWorkspace_0.ComboFilterOptions.Clear();
					foundationWorkspace_0.ComboFilterOptions.Add("TAT CA");
					foreach (string item in list4)
					{
						foundationWorkspace_0.ComboFilterOptions.Add(item);
					}
				}
				foreach (HtColumn zqkGhLEvGHy in list)
				{
					foreach (string item2 in list4)
					{
						double num = 0.0;
						double num2 = 0.0;
						double num3 = 0.0;
						double num4 = 0.0;
						double num5 = 0.0;
						if (!yju4XAN5B8vaWQyoLta7_0.CaseResultsCache.TryGetValue(item2, out var value))
						{
							num = Math.Abs(zqkGhLEvGHy.N);
							num4 = zqkGhLEvGHy.Mbot;
							num5 = zqkGhLEvGHy.M2_bot;
							num2 = zqkGhLEvGHy.V;
						}
						else
						{
							(int, double[], double[]) tuple = value.Nodes.FirstOrDefault(((int NodeId, double[] U, double[] Reaction) nd) =>
							{
								if (yju4XAN5B8vaWQyoLta7_0.FemModel == null || nd.NodeId >= yju4XAN5B8vaWQyoLta7_0.FemModel.Nodes.Count)
								{
									return false;
								}
								HtVec p = yju4XAN5B8vaWQyoLta7_0.FemModel.Nodes[nd.NodeId].P;
								return !(Math.Abs(p.X - zqkGhLEvGHy.NBot.X) >= 0.05) && Math.Abs(p.Y - zqkGhLEvGHy.NBot.Y) < 0.05 && Math.Abs(p.Z - zqkGhLEvGHy.NBot.Z) < 0.05;
							});
							if (tuple.Item3 != null && tuple.Item3.Length >= 6 && (Math.Abs(tuple.Item3[0]) > 0.0001 || Math.Abs(tuple.Item3[1]) > 0.0001 || Math.Abs(tuple.Item3[2]) > 0.0001 || !(Math.Abs(tuple.Item3[3]) <= 0.0001) || Math.Abs(tuple.Item3[4]) > 0.0001 || Math.Abs(tuple.Item3[5]) > 0.0001))
							{
								num = Math.Abs(tuple.Item3[2]);
								num2 = 0.0 - tuple.Item3[0];
								num3 = 0.0 - tuple.Item3[1];
								num4 = tuple.Item3[3];
								num5 = tuple.Item3[4];
							}
							else
							{
								(int, double, double, double, double, double, double, double, double) tuple2 = value.Columns.FirstOrDefault(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) cf) => cf.ColId == zqkGhLEvGHy.Id);
								if (tuple2.Item1 != zqkGhLEvGHy.Id || (!(Math.Abs(tuple2.Item2) > 0.0001) && !(Math.Abs(tuple2.Item4) > 0.0001)))
								{
									num = Math.Abs(zqkGhLEvGHy.N);
									num4 = zqkGhLEvGHy.Mbot;
									num5 = zqkGhLEvGHy.M2_bot;
									num2 = zqkGhLEvGHy.V;
								}
								else
								{
									num = Math.Abs(tuple2.Item2);
									num4 = tuple2.Item4;
									num5 = tuple2.Item9;
									num2 = tuple2.Item5;
								}
							}
						}
						bool isSelected = list3.Contains(item2, StringComparer.OrdinalIgnoreCase);
						HtColumnBaseReaction htColumnBaseReaction = new HtColumnBaseReaction
						{
							IsSelected = isSelected,
							ColumnId = zqkGhLEvGHy.Id,
							ColumnName = (string.IsNullOrEmpty(zqkGhLEvGHy.Name) ? $"C{zqkGhLEvGHy.Id}" : zqkGhLEvGHy.Name),
							ComboName = item2,
							X = zqkGhLEvGHy.NBot.X,
							Y = zqkGhLEvGHy.NBot.Y,
							Z = zqkGhLEvGHy.NBot.Z,
							Width = ((zqkGhLEvGHy.Width <= 0.0) ? 0.22 : zqkGhLEvGHy.Width),
							Height = ((zqkGhLEvGHy.Height <= 0.0) ? 0.35 : zqkGhLEvGHy.Height),
							RotationDeg = zqkGhLEvGHy.RotationDeg,
							N = num,
							Vx = num2,
							Vy = num3,
							Mx = num4,
							My = num5
						};
						htColumnBaseReaction.ComboReactions[item2] = (num, num2, num3, num4, num5);
						foundationWorkspace_0.AllBaseReactions.Add(htColumnBaseReaction);
					}
				}
				foundationWorkspace_0.SelectedComboFilter = "TAT CA";
				foundationWorkspace_0.e5YNvhfw7mI();
				FoundationWorkspace tJ0Ku2NvcgRpSI7lxVT2 = foundationWorkspace_0;
				HtFoundationComboItem? htFoundationComboItem5 = list2.FirstOrDefault();
				object obj;
				if (htFoundationComboItem5 == null)
				{
					obj = null;
				}
				else
				{
					obj = htFoundationComboItem5.Name;
					if (obj != null)
					{
						goto IL_096c;
					}
				}
				obj = "UCOMBO1";
				goto IL_096c;
				IL_096c:
				tJ0Ku2NvcgRpSI7lxVT2.SelectedCombo = (string)obj;
				foundationWorkspace_0.SummaryText = $"Da trich xuat {foundationWorkspace_0.AllBaseReactions.Count} ban ghi phan luc chan cot ({list.Count} cot x {list2.Count} to hop da chon).";
				foreach (HtFoundationComboItem foundationCombo2 in foundationWorkspace_0.FoundationCombos)
				{
					if (foundationCombo2.SelectionChanged == null)
					{
						foundationCombo2.SelectionChanged = () =>
						{
							if (!foundationWorkspace_0.IsBatchUpdatingCombos && !J57NqucwchT && foundationWorkspace_0.AllBaseReactions.Count > 0)
							{
								ExENO4JcMCk(yju4XAN5B8vaWQyoLta7_0, foundationWorkspace_0);
							}
						};
					}
				}
				return foundationWorkspace_0.AllBaseReactions.Count;
			}
			finally
			{
				J57NqucwchT = false;
			}
		}
		return 0;
	}

	public static int cVhNOok2dEe(FoundationWorkspace foundationWorkspace_0, double double_0 = 400.0, double double_1 = 25000.0, double double_2 = 0.3)
	{
		var list = (from r in (foundationWorkspace_0.AllBaseReactions.Count <= 0) ? foundationWorkspace_0.BaseReactions.ToList() : foundationWorkspace_0.AllBaseReactions
			where r.IsSelected
			group r by r.ColumnId).Select((IGrouping<int, HtColumnBaseReaction> g) =>
		{
			HtColumnBaseReaction htColumnBaseReaction = g.First();
			double maxN = g.Max((HtColumnBaseReaction r) => r.N);
			return new
			{
				ColumnId = htColumnBaseReaction.ColumnId,
				ColumnName = htColumnBaseReaction.ColumnName,
				X = htColumnBaseReaction.X,
				Y = htColumnBaseReaction.Y,
				Width = htColumnBaseReaction.Width,
				Height = htColumnBaseReaction.Height,
				MaxN = maxN
			};
		}).ToList();
		if (list.Count != 0)
		{
			foundationWorkspace_0.PileCaps.Clear();
			foreach (HtTieBeamModel item in foundationWorkspace_0.TieBeams.Where((HtTieBeamModel tb) => tb.StartCapId > 0 || tb.EndCapId > 0).ToList())
			{
				foundationWorkspace_0.TieBeams.Remove(item);
			}
			int num = 1;
			double thickness = ((foundationWorkspace_0.DefaultCapHeight <= 0.0) ? 0.7 : foundationWorkspace_0.DefaultCapHeight);
			double num2 = ((foundationWorkspace_0.DefaultPileDiameter <= 0.0) ? double_2 : foundationWorkspace_0.DefaultPileDiameter);
			double pileSpacing = ((foundationWorkspace_0.DefaultPileSpacing <= 0.0) ? Math.Max(0.75, 3.0 * num2) : foundationWorkspace_0.DefaultPileSpacing);
			double edgeDistanceC = ((foundationWorkspace_0.DefaultEdgeDistanceC0 <= 0.0) ? 0.25 : foundationWorkspace_0.DefaultEdgeDistanceC0);
			double pileKz = ((foundationWorkspace_0.DefaultPileKz <= 0.0) ? double_1 : foundationWorkspace_0.DefaultPileKz);
			double num3 = ((foundationWorkspace_0.DefaultRallow <= 0.0) ? double_0 : foundationWorkspace_0.DefaultRallow);
			foreach (var item2 in list)
			{
				double num4 = ((item2.MaxN <= 10.0) ? 250.0 : item2.MaxN);
				int num5 = (int)Math.Ceiling(1.15 * num4 / Math.Max(100.0, num3));
				if (num5 < 1)
				{
					num5 = 1;
				}
				string text = "1P";
				if (num5 == 1)
				{
					text = "1P";
				}
				else if (num5 == 2)
				{
					text = ((item2.Width < item2.Height) ? "2PY" : "2PX");
				}
				else if (num5 == 3)
				{
					text = "3P";
				}
				else if (num5 == 4)
				{
					text = "4P";
				}
				else
				{
					text = ((num5 == 5) ? "5P" : "6P");
				}
				HtPileCapModel htPileCapModel = new HtPileCapModel
				{
					Id = num++,
					Name = $"DC{item2.ColumnId}",
					ColumnId = item2.ColumnId,
					ColumnName = item2.ColumnName,
					ColumnCenterX = item2.X,
					ColumnCenterY = item2.Y,
					ColumnWidth = ((item2.Width <= 0.0) ? 0.22 : item2.Width),
					ColumnHeight = ((item2.Height <= 0.0) ? 0.35 : item2.Height),
					Thickness = thickness,
					EdgeDistanceC0 = edgeDistanceC,
					PileSpacing = pileSpacing,
					PileDiameter = num2,
					PileShape = foundationWorkspace_0.DefaultPileShape,
					PileKz = pileKz,
					PileRallow = num3,
					ConcreteGrade = "B25",
					EccentricityType = "Centric",
					EccentricityX = 0.0,
					EccentricityY = 0.0
				};
				htPileCapModel.PresetType = text;
				htPileCapModel.RecomputeGeometry();
				foundationWorkspace_0.PileCaps.Add(htPileCapModel);
			}
			foundationWorkspace_0.mGWNvBkRXhy();
			foundationWorkspace_0.CapMeshQuads.Clear();
			foundationWorkspace_0.IsSolved = false;
			foundationWorkspace_0.SummaryText = $"Da tu dong bo tri {foundationWorkspace_0.PileCaps.Count} dai mong voi tong cong {foundationWorkspace_0.AllPiles.Count} coc.";
			return foundationWorkspace_0.PileCaps.Count;
		}
		return 0;
	}

	public static int NrKNOkwvYYm(FoundationWorkspace foundationWorkspace_0, double double_0 = 0.3, double double_1 = 0.6)
	{
		if (foundationWorkspace_0.PileCaps.Count >= 2)
		{
			foundationWorkspace_0.TieBeams.Clear();
			int id = 1;
			List<HtPileCapModel> list = foundationWorkspace_0.PileCaps.ToList();
			HashSet<string> hashSet = new HashSet<string>();
			List<List<HtPileCapModel>> list2 = new List<List<HtPileCapModel>>();
			foreach (HtPileCapModel fQoGwGx9f0m in list)
			{
				List<HtPileCapModel> list3 = list2.FirstOrDefault((List<HtPileCapModel> r) => Math.Abs(r[0].ColumnCenterY - fQoGwGx9f0m.ColumnCenterY) < 0.25);
				if (list3 == null)
				{
					list2.Add(new List<HtPileCapModel> { fQoGwGx9f0m });
				}
				else
				{
					list3.Add(fQoGwGx9f0m);
				}
			}
			foreach (List<HtPileCapModel> item3 in list2)
			{
				List<HtPileCapModel> list4 = item3.OrderBy((HtPileCapModel c) => c.ColumnCenterX).ToList();
				for (int num = 0; num < list4.Count - 1; num++)
				{
					HtPileCapModel htPileCapModel = list4[num];
					HtPileCapModel htPileCapModel2 = list4[num + 1];
					double num2 = Math.Abs(htPileCapModel.ColumnCenterX - htPileCapModel2.ColumnCenterX);
					if (!(num2 <= 0.5) && num2 <= 12.0)
					{
						string item = $"{Math.Min(htPileCapModel.Id, htPileCapModel2.Id)}_{Math.Max(htPileCapModel.Id, htPileCapModel2.Id)}";
						if (hashSet.Add(item))
						{
							foundationWorkspace_0.TieBeams.Add(new HtTieBeamModel
							{
								Id = id,
								Name = $"Gm{id++}",
								StartCapId = htPileCapModel.Id,
								EndCapId = htPileCapModel2.Id,
								X1 = htPileCapModel.ColumnCenterX,
								Y1 = htPileCapModel.ColumnCenterY,
								X2 = htPileCapModel2.ColumnCenterX,
								Y2 = htPileCapModel2.ColumnCenterY,
								Width = double_0,
								Height = double_1,
								ConcreteGrade = "B25"
							});
						}
					}
				}
			}
			List<List<HtPileCapModel>> list5 = new List<List<HtPileCapModel>>();
			foreach (HtPileCapModel WIAGwwd8Xo8 in list)
			{
				List<HtPileCapModel> list6 = list5.FirstOrDefault((List<HtPileCapModel> c) => Math.Abs(c[0].ColumnCenterX - WIAGwwd8Xo8.ColumnCenterX) < 0.25);
				if (list6 == null)
				{
					list5.Add(new List<HtPileCapModel> { WIAGwwd8Xo8 });
				}
				else
				{
					list6.Add(WIAGwwd8Xo8);
				}
			}
			foreach (List<HtPileCapModel> item4 in list5)
			{
				List<HtPileCapModel> list7 = item4.OrderBy((HtPileCapModel c) => c.ColumnCenterY).ToList();
				for (int num3 = 0; num3 < list7.Count - 1; num3++)
				{
					HtPileCapModel htPileCapModel3 = list7[num3];
					HtPileCapModel htPileCapModel4 = list7[num3 + 1];
					double num4 = Math.Abs(htPileCapModel3.ColumnCenterY - htPileCapModel4.ColumnCenterY);
					if (!(num4 <= 0.5) && num4 <= 12.0)
					{
						string item2 = $"{Math.Min(htPileCapModel3.Id, htPileCapModel4.Id)}_{Math.Max(htPileCapModel3.Id, htPileCapModel4.Id)}";
						if (hashSet.Add(item2))
						{
							foundationWorkspace_0.TieBeams.Add(new HtTieBeamModel
							{
								Id = id,
								Name = $"Gm{id++}",
								StartCapId = htPileCapModel3.Id,
								EndCapId = htPileCapModel4.Id,
								X1 = htPileCapModel3.ColumnCenterX,
								Y1 = htPileCapModel3.ColumnCenterY,
								X2 = htPileCapModel4.ColumnCenterX,
								Y2 = htPileCapModel4.ColumnCenterY,
								Width = double_0,
								Height = double_1,
								ConcreteGrade = "B25"
							});
						}
					}
				}
			}
			W5NNOAoZnyd(foundationWorkspace_0);
			foundationWorkspace_0.SummaryText = $"Da tu dong tao {foundationWorkspace_0.TieBeams.Count} dam giang mong lien ket cac dai coc.";
			return foundationWorkspace_0.TieBeams.Count;
		}
		return 0;
	}

	public static void W5NNOAoZnyd(FoundationWorkspace foundationWorkspace_0)
	{
		foundationWorkspace_0.XdXNvGO2aal();
		if (foundationWorkspace_0.TieBeams.Count <= 1)
		{
			return;
		}
		List<HtTieBeamModel> list = new List<HtTieBeamModel>();
		foreach (HtTieBeamModel item in foundationWorkspace_0.TieBeams.OrderBy((HtTieBeamModel htTieBeamModel) => htTieBeamModel.Length).ToList())
		{
			HtVec htVec = new HtVec(item.X1, item.Y1);
			HtVec htVec2 = new HtVec(item.X2, item.Y2);
			HtVec htVec3 = htVec2 - htVec;
			double length = htVec3.Length;
			if (length < 0.2)
			{
				continue;
			}
			bool flag = false;
			foreach (HtTieBeamModel item2 in list)
			{
				HtVec htVec4 = new HtVec(item2.X1, item2.Y1);
				HtVec b = new HtVec(item2.X2, item2.Y2) - htVec4;
				double length2 = b.Length;
				if (length2 < 0.2 || !(Math.Abs(htVec3.X * b.Y - htVec3.Y * b.X) / (length * length2) < 0.05))
				{
					continue;
				}
				double num = Math.Abs((htVec.X - htVec4.X) * b.Y - (htVec.Y - htVec4.Y) * b.X) / length2;
				double num2 = Math.Abs((htVec2.X - htVec4.X) * b.Y - (htVec2.Y - htVec4.Y) * b.X) / length2;
				if (num < 0.15 && num2 < 0.15)
				{
					double val = (htVec - htVec4).Dot(b) / (length2 * length2);
					double val2 = (htVec2 - htVec4).Dot(b) / (length2 * length2);
					double val3 = Math.Min(val, val2);
					double val4 = Math.Max(val, val2);
					if (!((Math.Min(1.0, val4) - Math.Max(0.0, val3)) * length2 <= 0.1))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				list.Add(item);
			}
		}
		if (list.Count == foundationWorkspace_0.TieBeams.Count)
		{
			return;
		}
		foundationWorkspace_0.TieBeams.Clear();
		int id = 1;
		foreach (HtTieBeamModel item3 in list)
		{
			item3.Id = id;
			item3.Name = $"Gm{id++}";
			foundationWorkspace_0.TieBeams.Add(item3);
		}
	}

	public static HtTieBeamModel? n7qNOFv6mGt(FoundationWorkspace foundationWorkspace_0, HtPileCapModel htPileCapModel_0, HtPileCapModel htPileCapModel_1, double double_0 = 0.3, double double_1 = 0.6)
	{
		if (htPileCapModel_0 == null || htPileCapModel_1 == null || htPileCapModel_0.Id == htPileCapModel_1.Id)
		{
			return null;
		}
		int num = ((foundationWorkspace_0.TieBeams.Count <= 0) ? 1 : (foundationWorkspace_0.TieBeams.Max((HtTieBeamModel b) => b.Id) + 1));
		HtTieBeamModel htTieBeamModel = new HtTieBeamModel
		{
			Id = num,
			Name = $"Gm{num}",
			StartCapId = htPileCapModel_0.Id,
			EndCapId = htPileCapModel_1.Id,
			X1 = htPileCapModel_0.ColumnCenterX,
			Y1 = htPileCapModel_0.ColumnCenterY,
			X2 = htPileCapModel_1.ColumnCenterX,
			Y2 = htPileCapModel_1.ColumnCenterY,
			Width = double_0,
			Height = double_1,
			ConcreteGrade = "B25"
		};
		foundationWorkspace_0.TieBeams.Add(htTieBeamModel);
		foundationWorkspace_0.SelectedTieBeam = htTieBeamModel;
		return htTieBeamModel;
	}

	public static List<HtVec> PJXNOYf1FHf(HtVec htVec_0, HtVec htVec_1, List<HtVec> list_0)
	{
		List<(double, HtVec)> list = new List<(double, HtVec)>();
		if (list_0 == null || list_0.Count < 3)
		{
			return new List<HtVec>();
		}
		HtVec htVec = htVec_1.Unit();
		for (int i = 0; i < list_0.Count; i++)
		{
			HtVec htVec2 = list_0[i];
			HtVec htVec3 = list_0[(i + 1) % list_0.Count] - htVec2;
			double num = htVec.X * htVec3.Y - htVec.Y * htVec3.X;
			if (Math.Abs(num) >= 1E-08)
			{
				double num2 = htVec2.X - htVec_0.X;
				double num3 = htVec2.Y - htVec_0.Y;
				double num4 = (num2 * htVec3.Y - num3 * htVec3.X) / num;
				double num5 = (num2 * htVec.Y - num3 * htVec.X) / num;
				if (num4 > 0.005 && num5 >= -0.0001 && num5 <= 1.0001)
				{
					list.Add((num4, new HtVec(htVec_0.X + num4 * htVec.X, htVec_0.Y + num4 * htVec.Y)));
				}
			}
		}
		return list.OrderBy(((double T, HtVec Pt) r) => r.T).Select(((double T, HtVec Pt) r) => r.Pt).ToList();
	}

	public static void fYPNOdZnDMC(List<HtVec> list_0, HtVec htVec_0, double double_0 = 0.02)
	{
		if (list_0 == null || list_0.Count < 3)
		{
			return;
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			if (!((list_0[i] - htVec_0).Length >= double_0))
			{
				return;
			}
		}
		for (int j = 0; j < list_0.Count; j++)
		{
			HtVec htVec = list_0[j];
			HtVec htVec2 = list_0[(j + 1) % list_0.Count] - htVec;
			double length = htVec2.Length;
			if (length >= 1E-06)
			{
				HtVec htVec3 = htVec_0 - htVec;
				double num = (htVec3.X * htVec2.X + htVec3.Y * htVec2.Y) / (length * length);
				if (num > 0.02 && num < 0.98 && Math.Abs(htVec3.X * htVec2.Y - htVec3.Y * htVec2.X) / length < double_0)
				{
					list_0.Insert(j + 1, htVec_0);
					break;
				}
			}
		}
	}

	public static bool h7mNOpalLVZ(HtTieBeamModel tb, HtPileCapModel? htPileCapModel_0, HtPileCapModel? htPileCapModel_1, out HtVec htVec_0, out HtVec htVec_1)
	{
		htVec_0 = new HtVec(tb.X1, tb.Y1);
		htVec_1 = new HtVec(tb.X2, tb.Y2);
		double num = tb.X2 - tb.X1;
		double num2 = tb.Y2 - tb.Y1;
		if (Math.Sqrt(num * num + num2 * num2) >= 0.05)
		{
			List<HtVec> list = htPileCapModel_0?.GetBoundaryPolygon();
			List<HtVec> list2 = htPileCapModel_1?.GetBoundaryPolygon();
			if (list == null || list.Count < 3 || list2 == null || list2.Count < 3)
			{
				return false;
			}
			double num3 = 0.0;
			List<double> list3 = ftiNOt7ZmtG(tb.X1, tb.Y1, tb.X2, tb.Y2, list);
			if (list3.Count > 0)
			{
				List<double> list4 = list3.Where((double t) => t < 0.95).ToList();
				if (list4.Count > 0)
				{
					num3 = list4.Max();
				}
			}
			double num4 = 1.0;
			List<double> list5 = ftiNOt7ZmtG(tb.X1, tb.Y1, tb.X2, tb.Y2, list2);
			if (list5.Count > 0)
			{
				List<double> list6 = list5.Where((double t) => t > 0.05).ToList();
				if (list6.Count > 0)
				{
					num4 = list6.Min();
				}
			}
			if (num4 > num3 + 0.0001)
			{
				htVec_0 = new HtVec(tb.X1 + num3 * num, tb.Y1 + num3 * num2);
				htVec_1 = new HtVec(tb.X1 + num4 * num, tb.Y1 + num4 * num2);
				if ((htVec_1 - htVec_0).Length < 0.05)
				{
					tb.ClearX1 = tb.X1;
					tb.ClearY1 = tb.Y1;
					tb.ClearX2 = tb.X2;
					tb.ClearY2 = tb.Y2;
					tb.HasClearSpan = false;
					return false;
				}
				tb.ClearX1 = htVec_0.X;
				tb.ClearY1 = htVec_0.Y;
				tb.ClearX2 = htVec_1.X;
				tb.ClearY2 = htVec_1.Y;
				tb.HasClearSpan = true;
				return true;
			}
			tb.ClearX1 = tb.X1;
			tb.ClearY1 = tb.Y1;
			tb.ClearX2 = tb.X2;
			tb.ClearY2 = tb.Y2;
			tb.HasClearSpan = false;
			return false;
		}
		return false;
	}

	public static List<double> ftiNOt7ZmtG(double double_0, double double_1, double double_2, double double_3, List<HtVec> list_0)
	{
		List<double> list = new List<double>();
		if (list_0 == null || list_0.Count < 3)
		{
			return list;
		}
		double num = double_2 - double_0;
		double num2 = double_3 - double_1;
		int count = list_0.Count;
		for (int i = 0; i < count; i++)
		{
			HtVec htVec = list_0[i];
			HtVec htVec2 = list_0[(i + 1) % count];
			double num3 = htVec2.X - htVec.X;
			double num4 = htVec2.Y - htVec.Y;
			double num5 = (0.0 - num) * num4 + num2 * num3;
			if (Math.Abs(num5) >= 1E-09)
			{
				double num6 = htVec.X - double_0;
				double num7 = htVec.Y - double_1;
				double num8 = ((0.0 - num6) * num4 + num7 * num3) / num5;
				double num9 = (num * num7 - num2 * num6) / num5;
				if (num8 >= -0.0001 && num8 <= 1.0001 && num9 >= -0.0001 && num9 <= 1.0001)
				{
					list.Add(Math.Max(0.0, Math.Min(1.0, num8)));
				}
			}
		}
		return list;
	}

	public static int dBQNOzGVCxX(FoundationWorkspace foundationWorkspace_0, double double_0 = 0.3, double double_1 = 0.7, double double_2 = 1.2, double double_3 = 0.3, double double_4 = 30000.0, double double_5 = 180.0, string string_0 = "both", bool bool_1 = true)
	{
		List<HtColumnBaseReaction> source = ((foundationWorkspace_0.AllBaseReactions.Count <= 0) ? foundationWorkspace_0.BaseReactions.ToList() : foundationWorkspace_0.AllBaseReactions);
		List<HtColumnBaseReaction> list = source.Where((HtColumnBaseReaction r) => r.IsSelected).ToList();
		if (list.Count == 0)
		{
			list = source.ToList();
		}
		List<HtColumnBaseReaction> list2 = (from r in list
			group r by r.ColumnId into g
			select g.First()).ToList();
		if (list2.Count >= 2)
		{
			foundationWorkspace_0.StripFootings.Clear();
			foundationWorkspace_0.SoilBays.Clear();
			foundationWorkspace_0.OuterPolygon.Clear();
			foreach (HtTieBeamModel item in foundationWorkspace_0.TieBeams.Where((HtTieBeamModel tb) => tb.StartCapId == 0 && tb.EndCapId == 0).ToList())
			{
				foundationWorkspace_0.TieBeams.Remove(item);
			}
			int num = 1;
			int num2 = 1;
			double num3 = list2.Min((HtColumnBaseReaction htColumnBaseReaction5) => htColumnBaseReaction5.X);
			double num4 = list2.Max((HtColumnBaseReaction htColumnBaseReaction5) => htColumnBaseReaction5.X);
			double num5 = list2.Min((HtColumnBaseReaction htColumnBaseReaction5) => htColumnBaseReaction5.Y);
			double num6 = list2.Max((HtColumnBaseReaction htColumnBaseReaction5) => htColumnBaseReaction5.Y);
			bool flag = string_0 == "both" || string_0.Equals("X", StringComparison.OrdinalIgnoreCase);
			bool flag2 = string_0.Equals("Y", StringComparison.OrdinalIgnoreCase);
			List<List<HtColumnBaseReaction>> list3 = new List<List<HtColumnBaseReaction>>();
			foreach (HtColumnBaseReaction c in list2)
			{
				List<HtColumnBaseReaction> list4 = list3.FirstOrDefault((List<HtColumnBaseReaction> g) => Math.Abs(g[0].Y - c.Y) < 0.2);
				if (list4 == null)
				{
					list4 = new List<HtColumnBaseReaction>();
					list3.Add(list4);
				}
				list4.Add(c);
			}
			foreach (List<HtColumnBaseReaction> item2 in list3)
			{
				List<HtColumnBaseReaction> list5 = item2.OrderBy((HtColumnBaseReaction htColumnBaseReaction5) => htColumnBaseReaction5.X).ToList();
				double num7 = list5.Average((HtColumnBaseReaction htColumnBaseReaction5) => htColumnBaseReaction5.Y);
				bool flag3 = Math.Abs(num7 - num5) < 0.25;
				bool flag4 = Math.Abs(num7 - num6) < 0.25;
				string text;
				if (flag3)
				{
					text = "Bottom";
				}
				else
				{
					text = (flag4 ? "Top" : "None");
				}
				bool isCentric = bool_1 || text == "None";
				for (int num8 = 0; num8 < list5.Count - 1; num8++)
				{
					HtColumnBaseReaction htColumnBaseReaction = list5[num8];
					HtColumnBaseReaction htColumnBaseReaction2 = list5[num8 + 1];
					double num9 = Math.Abs(htColumnBaseReaction2.X - htColumnBaseReaction.X);
					if (!(num9 <= 0.5) && num9 < 12.0)
					{
						if (flag)
						{
							foundationWorkspace_0.StripFootings.Add(new HtStripFootingModel
							{
								Id = num++,
								Name = "ĐM-X_" + htColumnBaseReaction.ColumnName + "_" + htColumnBaseReaction2.ColumnName,
								AxisName = $"Trục Y={num7:F2}",
								StartColumnId = htColumnBaseReaction.ColumnId,
								EndColumnId = htColumnBaseReaction2.ColumnId,
								X1 = htColumnBaseReaction.X,
								Y1 = htColumnBaseReaction.Y,
								X2 = htColumnBaseReaction2.X,
								Y2 = htColumnBaseReaction2.Y,
								BeamWidth = double_0,
								BeamHeight = double_1,
								FlangeWidth = double_2,
								FlangeThickness = double_3,
								SoilModulusCz = double_4,
								SoilCapacityRtc = double_5,
								BoundarySide = text,
								IsCentric = isCentric
							});
						}
						else if (flag2)
						{
							foundationWorkspace_0.TieBeams.Add(new HtTieBeamModel
							{
								Id = num2++,
								Name = "GM-X_" + htColumnBaseReaction.ColumnName + "_" + htColumnBaseReaction2.ColumnName,
								X1 = htColumnBaseReaction.X,
								Y1 = htColumnBaseReaction.Y,
								X2 = htColumnBaseReaction2.X,
								Y2 = htColumnBaseReaction2.Y,
								Width = double_0,
								Height = double_1
							});
						}
					}
				}
			}
			bool flag5 = string_0 == "both" || string_0.Equals("Y", StringComparison.OrdinalIgnoreCase);
			bool flag6 = string_0.Equals("X", StringComparison.OrdinalIgnoreCase);
			List<List<HtColumnBaseReaction>> list6 = new List<List<HtColumnBaseReaction>>();
			foreach (HtColumnBaseReaction c2 in list2)
			{
				List<HtColumnBaseReaction> list7 = list6.FirstOrDefault((List<HtColumnBaseReaction> g) => Math.Abs(g[0].X - c2.X) < 0.2);
				if (list7 == null)
				{
					list7 = new List<HtColumnBaseReaction>();
					list6.Add(list7);
				}
				list7.Add(c2);
			}
			foreach (List<HtColumnBaseReaction> item3 in list6)
			{
				List<HtColumnBaseReaction> list8 = item3.OrderBy((HtColumnBaseReaction htColumnBaseReaction5) => htColumnBaseReaction5.Y).ToList();
				double num10 = list8.Average((HtColumnBaseReaction htColumnBaseReaction5) => htColumnBaseReaction5.X);
				bool flag7 = Math.Abs(num10 - num3) < 0.25;
				bool flag8 = Math.Abs(num10 - num4) < 0.25;
				string text2;
				if (flag7)
				{
					text2 = "Left";
				}
				else
				{
					text2 = ((!flag8) ? "None" : "Right");
				}
				bool isCentric2 = bool_1 || text2 == "None";
				for (int num11 = 0; num11 < list8.Count - 1; num11++)
				{
					HtColumnBaseReaction htColumnBaseReaction3 = list8[num11];
					HtColumnBaseReaction htColumnBaseReaction4 = list8[num11 + 1];
					double num12 = Math.Abs(htColumnBaseReaction4.Y - htColumnBaseReaction3.Y);
					if (num12 <= 0.5 || !(num12 < 12.0))
					{
						continue;
					}
					if (!flag5)
					{
						if (flag6)
						{
							foundationWorkspace_0.TieBeams.Add(new HtTieBeamModel
							{
								Id = num2++,
								Name = "GM-Y_" + htColumnBaseReaction3.ColumnName + "_" + htColumnBaseReaction4.ColumnName,
								X1 = htColumnBaseReaction3.X,
								Y1 = htColumnBaseReaction3.Y,
								X2 = htColumnBaseReaction4.X,
								Y2 = htColumnBaseReaction4.Y,
								Width = double_0,
								Height = double_1
							});
						}
					}
					else
					{
						foundationWorkspace_0.StripFootings.Add(new HtStripFootingModel
						{
							Id = num++,
							Name = "ĐM-Y_" + htColumnBaseReaction3.ColumnName + "_" + htColumnBaseReaction4.ColumnName,
							AxisName = $"Trục X={num10:F2}",
							StartColumnId = htColumnBaseReaction3.ColumnId,
							EndColumnId = htColumnBaseReaction4.ColumnId,
							X1 = htColumnBaseReaction3.X,
							Y1 = htColumnBaseReaction3.Y,
							X2 = htColumnBaseReaction4.X,
							Y2 = htColumnBaseReaction4.Y,
							BeamWidth = double_0,
							BeamHeight = double_1,
							FlangeWidth = double_2,
							FlangeThickness = double_3,
							SoilModulusCz = double_4,
							SoilCapacityRtc = double_5,
							BoundarySide = text2,
							IsCentric = isCentric2
						});
					}
				}
			}
			if (string_0 == "both")
			{
				qb1NqC3jaFD(list2, foundationWorkspace_0);
			}
			foreach (HtStripFootingModel stripFooting in foundationWorkspace_0.StripFootings)
			{
				stripFooting.SlabBoundary = F81NqHMwcef(stripFooting, foundationWorkspace_0);
			}
			if (string_0 == "both")
			{
				UdJNqV9W2Qp(foundationWorkspace_0);
			}
			string value = ((foundationWorkspace_0.TieBeams.Count <= 0) ? "" : $" + {foundationWorkspace_0.TieBeams.Count} dầm giằng");
			foundationWorkspace_0.SummaryText = $"Đã tự động tạo {foundationWorkspace_0.StripFootings.Count} đoạn dầm móng băng{value} ({foundationWorkspace_0.SoilBays.Count} ô đất).";
			return foundationWorkspace_0.StripFootings.Count;
		}
		return 0;
	}

	public static void UdJNqV9W2Qp(FoundationWorkspace foundationWorkspace_0)
	{
		foundationWorkspace_0.SoilBays.Clear();
		ObservableCollection<HtColumnBaseReaction> baseReactions = foundationWorkspace_0.BaseReactions;
		if (baseReactions.Count < 4 || foundationWorkspace_0.StripFootings.Count == 0 || foundationWorkspace_0.StripDirectionMode != "both")
		{
			return;
		}
		List<double> list = (from result in baseReactions.Select((HtColumnBaseReaction c) => Math.Round(c.X, 2)).Distinct()
			orderby result
			select result).ToList();
		List<double> list2 = (from result in baseReactions.Select((HtColumnBaseReaction c) => Math.Round(c.Y, 2)).Distinct()
			orderby result
			select result).ToList();
		int value = 1;
		for (int num = 0; num < list.Count - 1; num++)
		{
			double oGxGGfc4byL = list[num];
			double avpGGIsga7m = list[num + 1];
			for (int num2 = 0; num2 < list2.Count - 1; num2++)
			{
				double XVhGGurI1W0 = list2[num2];
				double djAGG1J2qTs = list2[num2 + 1];
				HtStripFootingModel htStripFootingModel = foundationWorkspace_0.StripFootings.FirstOrDefault((HtStripFootingModel s) => !(Math.Abs(s.Y1 - XVhGGurI1W0) >= 0.25) && Math.Abs(s.Y2 - XVhGGurI1W0) < 0.25 && Math.Min(s.X1, s.X2) <= oGxGGfc4byL + 0.25 && Math.Max(s.X1, s.X2) >= avpGGIsga7m - 0.25);
				HtStripFootingModel htStripFootingModel2 = foundationWorkspace_0.StripFootings.FirstOrDefault((HtStripFootingModel s) => !(Math.Abs(s.Y1 - djAGG1J2qTs) >= 0.25) && Math.Abs(s.Y2 - djAGG1J2qTs) < 0.25 && Math.Min(s.X1, s.X2) <= oGxGGfc4byL + 0.25 && Math.Max(s.X1, s.X2) >= avpGGIsga7m - 0.25);
				HtStripFootingModel htStripFootingModel3 = foundationWorkspace_0.StripFootings.FirstOrDefault((HtStripFootingModel s) => !(Math.Abs(s.X1 - oGxGGfc4byL) >= 0.25) && Math.Abs(s.X2 - oGxGGfc4byL) < 0.25 && Math.Min(s.Y1, s.Y2) <= XVhGGurI1W0 + 0.25 && Math.Max(s.Y1, s.Y2) >= djAGG1J2qTs - 0.25);
				HtStripFootingModel htStripFootingModel4 = foundationWorkspace_0.StripFootings.FirstOrDefault((HtStripFootingModel s) => !(Math.Abs(s.X1 - avpGGIsga7m) >= 0.25) && Math.Abs(s.X2 - avpGGIsga7m) < 0.25 && Math.Min(s.Y1, s.Y2) <= XVhGGurI1W0 + 0.25 && Math.Max(s.Y1, s.Y2) >= djAGG1J2qTs - 0.25);
				if (htStripFootingModel != null && htStripFootingModel2 != null && htStripFootingModel3 != null && htStripFootingModel4 != null && !foundationWorkspace_0.StripFootings.Any((HtStripFootingModel s) => !(Math.Abs(s.X1 - s.X2) <= 0.05) && Math.Abs(s.Y1 - s.Y2) > 0.05 && Math.Max(s.X1, s.X2) > oGxGGfc4byL + 0.1 && Math.Min(s.X1, s.X2) < avpGGIsga7m - 0.1 && Math.Max(s.Y1, s.Y2) > XVhGGurI1W0 + 0.1 && Math.Min(s.Y1, s.Y2) < djAGG1J2qTs - 0.1))
				{
					double num3 = htStripFootingModel?.BeamWidth ?? foundationWorkspace_0.DefaultStripBeamWidth;
					double num4 = htStripFootingModel2?.BeamWidth ?? foundationWorkspace_0.DefaultStripBeamWidth;
					double num5 = htStripFootingModel3?.BeamWidth ?? foundationWorkspace_0.DefaultStripBeamWidth;
					double num6 = htStripFootingModel4?.BeamWidth ?? foundationWorkspace_0.DefaultStripBeamWidth;
					double x = oGxGGfc4byL + num5 * 0.5;
					double x2 = avpGGIsga7m - num6 * 0.5;
					double y = XVhGGurI1W0 + num3 * 0.5;
					double y2 = djAGG1J2qTs - num4 * 0.5;
					double val = ((htStripFootingModel3 != null) ? urKNqn6XFG0(htStripFootingModel3, 1.0, 0.0) : (foundationWorkspace_0.DefaultStripFlangeWidth * 0.5));
					double val2 = ((htStripFootingModel4 == null) ? (foundationWorkspace_0.DefaultStripFlangeWidth * 0.5) : urKNqn6XFG0(htStripFootingModel4, -1.0, 0.0));
					double val3 = ((htStripFootingModel == null) ? (foundationWorkspace_0.DefaultStripFlangeWidth * 0.5) : urKNqn6XFG0(htStripFootingModel, 0.0, 1.0));
					double val4 = ((htStripFootingModel2 == null) ? (foundationWorkspace_0.DefaultStripFlangeWidth * 0.5) : urKNqn6XFG0(htStripFootingModel2, 0.0, -1.0));
					double num7 = oGxGGfc4byL + Math.Max(num5 * 0.5, val);
					double num8 = avpGGIsga7m - Math.Max(num6 * 0.5, val2);
					double num9 = XVhGGurI1W0 + Math.Max(num3 * 0.5, val3);
					double num10 = djAGG1J2qTs - Math.Max(num4 * 0.5, val4);
					if (!(num8 <= num7 + 0.1) && num10 > num9 + 0.1)
					{
						HtSoilBay htSoilBay = new HtSoilBay
						{
							Id = $"Bay_{value}",
							Label = $"O dat {value++} ({oGxGGfc4byL:F1}-{avpGGIsga7m:F1}m, {XVhGGurI1W0:F1}-{djAGG1J2qTs:F1}m)",
							X1 = x,
							X2 = x2,
							Y1 = y,
							Y2 = y2,
							HoleX1 = num7,
							HoleX2 = num8,
							HoleY1 = num9,
							HoleY2 = num10
						};
						htSoilBay.MiterLines.Add((num7, num10, oGxGGfc4byL, djAGG1J2qTs));
						htSoilBay.MiterLines.Add((num8, num10, avpGGIsga7m, djAGG1J2qTs));
						htSoilBay.MiterLines.Add((num8, num9, avpGGIsga7m, XVhGGurI1W0));
						htSoilBay.MiterLines.Add((num7, num9, oGxGGfc4byL, XVhGGurI1W0));
						foundationWorkspace_0.SoilBays.Add(htSoilBay);
					}
				}
			}
		}
	}

	public static double urKNqn6XFG0(HtStripFootingModel htStripFootingModel_0, double double_0, double double_1)
	{
		double num = htStripFootingModel_0.X2 - htStripFootingModel_0.X1;
		double num2 = htStripFootingModel_0.Y2 - htStripFootingModel_0.Y1;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 0.0001)
		{
			double num4 = (0.0 - num2) / num3;
			double num5 = num / num3;
			double num6 = num4 * double_0 + num5 * double_1;
			if (num6 <= 0.3)
			{
				if (num6 >= -0.3)
				{
					return htStripFootingModel_0.FlangeWidth * 0.5;
				}
				return htStripFootingModel_0.WingRight;
			}
			return htStripFootingModel_0.WingLeft;
		}
		return htStripFootingModel_0.FlangeWidth * 0.5;
	}

	public static void pLfNqsQhQTE(FoundationWorkspace foundationWorkspace_0)
	{
		if (foundationWorkspace_0 == null || foundationWorkspace_0.StripFootings.Count == 0)
		{
			return;
		}
		foundationWorkspace_0.AllMiterLines.Clear();
		foundationWorkspace_0.ExteriorFlangeRingPolygon.Clear();
		List<(HtVec, List<f4dVaQGGZ7C7I0Eph4ji>)> zc9GGOTb6yl = new List<(HtVec, List<f4dVaQGGZ7C7I0Eph4ji>)>();
		List<f4dVaQGGZ7C7I0Eph4ji> list = new List<f4dVaQGGZ7C7I0Eph4ji>();
		foreach (HtStripFootingModel stripFooting in foundationWorkspace_0.StripFootings)
		{
			double num = stripFooting.X2 - stripFooting.X1;
			double num2 = stripFooting.Y2 - stripFooting.Y1;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			if (!(num3 < 0.05))
			{
				double num4 = num / num3;
				double num5 = num2 / num3;
				double num6 = 0.0 - num5;
				double num7 = num4;
				double num8 = ((stripFooting.WingLeft <= 0.0) ? (stripFooting.FlangeWidth * 0.5) : stripFooting.WingLeft);
				double num9 = ((stripFooting.WingRight <= 0.0) ? (stripFooting.FlangeWidth * 0.5) : stripFooting.WingRight);
				(HtVec, List<f4dVaQGGZ7C7I0Eph4ji>) tuple = DVBNq0wx69V(stripFooting.X1, stripFooting.Y1);
				HtVec item = tuple.Item1;
				f4dVaQGGZ7C7I0Eph4ji item2 = new f4dVaQGGZ7C7I0Eph4ji
				{
					Footing = stripFooting,
					IsStart = true,
					Length = num3,
					Ux = num4,
					Uy = num5,
					Nx = num6,
					Ny = num7,
					AngleRad = Math.Atan2(num5, num4),
					WingLeft = num8,
					WingRight = num9,
					CornerLeft = new HtVec(item.X + num8 * num6, item.Y + num8 * num7),
					CornerRight = new HtVec(item.X - num9 * num6, item.Y - num9 * num7)
				};
				tuple.Item2.Add(item2);
				list.Add(item2);
				(HtVec, List<f4dVaQGGZ7C7I0Eph4ji>) tuple2 = DVBNq0wx69V(stripFooting.X2, stripFooting.Y2);
				HtVec item3 = tuple2.Item1;
				f4dVaQGGZ7C7I0Eph4ji item4 = new f4dVaQGGZ7C7I0Eph4ji
				{
					Footing = stripFooting,
					IsStart = false,
					Length = num3,
					Ux = 0.0 - num4,
					Uy = 0.0 - num5,
					Nx = num5,
					Ny = 0.0 - num4,
					AngleRad = Math.Atan2(0.0 - num5, 0.0 - num4),
					WingLeft = num9,
					WingRight = num8,
					CornerLeft = new HtVec(item3.X - num9 * num6, item3.Y - num9 * num7),
					CornerRight = new HtVec(item3.X + num8 * num6, item3.Y + num8 * num7)
				};
				tuple2.Item2.Add(item4);
				list.Add(item4);
			}
		}
		List<HtVec> list2 = new List<HtVec>();
		foreach (var item8 in zc9GGOTb6yl)
		{
			HtVec item5 = item8.Item1;
			List<f4dVaQGGZ7C7I0Eph4ji> item6 = item8.Item2;
			int count = item6.Count;
			if (count > 1)
			{
				List<f4dVaQGGZ7C7I0Eph4ji> list3 = item6.OrderBy((f4dVaQGGZ7C7I0Eph4ji b) => b.AngleRad).ToList();
				for (int num10 = 0; num10 < count; num10++)
				{
					f4dVaQGGZ7C7I0Eph4ji f4dVaQGGZ7C7I0Eph4ji2 = list3[num10];
					f4dVaQGGZ7C7I0Eph4ji f4dVaQGGZ7C7I0Eph4ji3 = list3[(num10 + 1) % count];
					double num11 = f4dVaQGGZ7C7I0Eph4ji3.AngleRad - f4dVaQGGZ7C7I0Eph4ji2.AngleRad;
					if (!(num11 >= 0.0))
					{
						num11 += Math.PI * 2.0;
					}
					double wingLeft = f4dVaQGGZ7C7I0Eph4ji2.WingLeft;
					double wingRight = f4dVaQGGZ7C7I0Eph4ji3.WingRight;
					if (Math.Abs(num11 - Math.PI) >= 0.09)
					{
						if (num11 >= 3.061592653589793)
						{
							double num12 = Math.PI * 2.0 - num11;
							double num13 = Math.Sin(num12);
							if (!(num13 >= 0.05))
							{
								num13 = 0.05;
							}
							double num14 = Math.Cos(num12);
							double val = (wingRight + wingLeft * num14) / num13;
							double val2 = (wingLeft + wingRight * num14) / num13;
							double val3 = Math.Max(wingLeft, wingRight) * 2.0;
							val = Math.Max(0.0, Math.Min(val, val3));
							val2 = Math.Max(0.0, Math.Min(val2, val3));
							HtVec item7 = (f4dVaQGGZ7C7I0Eph4ji3.CornerRight = (f4dVaQGGZ7C7I0Eph4ji2.CornerLeft = new HtVec(item5.X + wingLeft * f4dVaQGGZ7C7I0Eph4ji2.Nx - val * f4dVaQGGZ7C7I0Eph4ji2.Ux, item5.Y + wingLeft * f4dVaQGGZ7C7I0Eph4ji2.Ny - val * f4dVaQGGZ7C7I0Eph4ji2.Uy)));
							f4dVaQGGZ7C7I0Eph4ji2.HasLeftMiter = true;
							f4dVaQGGZ7C7I0Eph4ji3.HasRightMiter = true;
							foundationWorkspace_0.AllMiterLines.Add((item7.X, item7.Y, item5.X, item5.Y));
							list2.Add(item7);
						}
						else
						{
							double num15 = Math.Sin(num11);
							if (num15 < 0.05)
							{
								num15 = 0.05;
							}
							double num16 = Math.Cos(num11);
							double val4 = (wingRight + wingLeft * num16) / num15;
							double val5 = (wingLeft + wingRight * num16) / num15;
							double val6 = Math.Max(0.1, f4dVaQGGZ7C7I0Eph4ji2.Length * 0.45);
							double val7 = Math.Max(0.1, f4dVaQGGZ7C7I0Eph4ji3.Length * 0.45);
							val4 = Math.Max(0.0, Math.Min(val4, val6));
							val5 = Math.Max(0.0, Math.Min(val5, val7));
							HtVec htVec3 = (f4dVaQGGZ7C7I0Eph4ji3.CornerRight = (f4dVaQGGZ7C7I0Eph4ji2.CornerLeft = new HtVec(item5.X + wingLeft * f4dVaQGGZ7C7I0Eph4ji2.Nx + val4 * f4dVaQGGZ7C7I0Eph4ji2.Ux, item5.Y + wingLeft * f4dVaQGGZ7C7I0Eph4ji2.Ny + val4 * f4dVaQGGZ7C7I0Eph4ji2.Uy)));
							f4dVaQGGZ7C7I0Eph4ji2.HasLeftMiter = true;
							f4dVaQGGZ7C7I0Eph4ji3.HasRightMiter = true;
							foundationWorkspace_0.AllMiterLines.Add((htVec3.X, htVec3.Y, item5.X, item5.Y));
						}
					}
					else
					{
						double num17 = (wingLeft + wingRight) * 0.5;
						HtVec cornerRight = (f4dVaQGGZ7C7I0Eph4ji2.CornerLeft = new HtVec(item5.X + num17 * f4dVaQGGZ7C7I0Eph4ji2.Nx, item5.Y + num17 * f4dVaQGGZ7C7I0Eph4ji2.Ny));
						f4dVaQGGZ7C7I0Eph4ji3.CornerRight = cornerRight;
					}
				}
			}
			else if (count == 1)
			{
				f4dVaQGGZ7C7I0Eph4ji f4dVaQGGZ7C7I0Eph4ji4 = item6[0];
				double num18;
				if (foundationWorkspace_0.StripOuterWingMode)
				{
					if (f4dVaQGGZ7C7I0Eph4ji4.IsStart)
					{
						num18 = ((f4dVaQGGZ7C7I0Eph4ji4.Footing.OverhangStart <= 0.0) ? (f4dVaQGGZ7C7I0Eph4ji4.Footing.FlangeWidth * 0.5) : f4dVaQGGZ7C7I0Eph4ji4.Footing.OverhangStart);
					}
					else
					{
						num18 = ((f4dVaQGGZ7C7I0Eph4ji4.Footing.OverhangEnd <= 0.0) ? (f4dVaQGGZ7C7I0Eph4ji4.Footing.FlangeWidth * 0.5) : f4dVaQGGZ7C7I0Eph4ji4.Footing.OverhangEnd);
					}
				}
				else
				{
					num18 = 0.0;
				}
				f4dVaQGGZ7C7I0Eph4ji4.CornerLeft = new HtVec(item5.X - num18 * f4dVaQGGZ7C7I0Eph4ji4.Ux + f4dVaQGGZ7C7I0Eph4ji4.WingLeft * f4dVaQGGZ7C7I0Eph4ji4.Nx, item5.Y - num18 * f4dVaQGGZ7C7I0Eph4ji4.Uy + f4dVaQGGZ7C7I0Eph4ji4.WingLeft * f4dVaQGGZ7C7I0Eph4ji4.Ny);
				f4dVaQGGZ7C7I0Eph4ji4.CornerRight = new HtVec(item5.X - num18 * f4dVaQGGZ7C7I0Eph4ji4.Ux - f4dVaQGGZ7C7I0Eph4ji4.WingRight * f4dVaQGGZ7C7I0Eph4ji4.Nx, item5.Y - num18 * f4dVaQGGZ7C7I0Eph4ji4.Uy - f4dVaQGGZ7C7I0Eph4ji4.WingRight * f4dVaQGGZ7C7I0Eph4ji4.Ny);
			}
		}
		foreach (HtStripFootingModel GltGGaBrKPj in foundationWorkspace_0.StripFootings)
		{
			f4dVaQGGZ7C7I0Eph4ji f4dVaQGGZ7C7I0Eph4ji5 = list.FirstOrDefault((f4dVaQGGZ7C7I0Eph4ji b) => b.Footing == GltGGaBrKPj && b.IsStart);
			f4dVaQGGZ7C7I0Eph4ji f4dVaQGGZ7C7I0Eph4ji6 = list.FirstOrDefault((f4dVaQGGZ7C7I0Eph4ji b) => b.Footing == GltGGaBrKPj && !b.IsStart);
			if (f4dVaQGGZ7C7I0Eph4ji5 != null && f4dVaQGGZ7C7I0Eph4ji6 != null)
			{
				HtVec cornerLeft = f4dVaQGGZ7C7I0Eph4ji5.CornerLeft;
				HtVec cornerRight2 = f4dVaQGGZ7C7I0Eph4ji5.CornerRight;
				HtVec cornerRight3 = f4dVaQGGZ7C7I0Eph4ji6.CornerRight;
				HtVec cornerLeft2 = f4dVaQGGZ7C7I0Eph4ji6.CornerLeft;
				bool num19 = f4dVaQGGZ7C7I0Eph4ji5.HasLeftMiter || f4dVaQGGZ7C7I0Eph4ji5.HasRightMiter;
				bool flag = f4dVaQGGZ7C7I0Eph4ji6.HasLeftMiter || f4dVaQGGZ7C7I0Eph4ji6.HasRightMiter;
				List<HtVec> list4 = new List<HtVec> { cornerLeft };
				if (num19)
				{
					list4.Add(new HtVec(GltGGaBrKPj.X1, GltGGaBrKPj.Y1));
				}
				list4.Add(cornerRight2);
				list4.Add(cornerLeft2);
				if (flag)
				{
					list4.Add(new HtVec(GltGGaBrKPj.X2, GltGGaBrKPj.Y2));
				}
				list4.Add(cornerRight3);
				GltGGaBrKPj.SlabBoundary = list4;
			}
		}
		if (list2.Count >= 3)
		{
			double Ns7GG4Dneeq = list2.Average((HtVec p) => p.X);
			double hG2GGEe3T4T = list2.Average((HtVec p) => p.Y);
			foundationWorkspace_0.ExteriorFlangeRingPolygon.AddRange(list2.OrderBy((HtVec p) => Math.Atan2(p.Y - hG2GGEe3T4T, p.X - Ns7GG4Dneeq)).ToList());
		}
		(HtVec, List<f4dVaQGGZ7C7I0Eph4ji>) DVBNq0wx69V(double double_0, double double_1)
		{
			foreach (var item9 in zc9GGOTb6yl)
			{
				if (Math.Abs(item9.Item1.X - double_0) < 0.25 && !(Math.Abs(item9.Item1.Y - double_1) >= 0.25))
				{
					return item9;
				}
			}
			(HtVec, List<f4dVaQGGZ7C7I0Eph4ji>) tuple3 = (new HtVec(double_0, double_1), new List<f4dVaQGGZ7C7I0Eph4ji>());
			zc9GGOTb6yl.Add(tuple3);
			return tuple3;
		}
	}

	public static List<HtVec> F81NqHMwcef(HtStripFootingModel htStripFootingModel_0, FoundationWorkspace foundationWorkspace_0)
	{
		if (foundationWorkspace_0 != null)
		{
			if (htStripFootingModel_0.SlabBoundary == null || htStripFootingModel_0.SlabBoundary.Count < 3)
			{
				pLfNqsQhQTE(foundationWorkspace_0);
			}
			if (htStripFootingModel_0.SlabBoundary != null && htStripFootingModel_0.SlabBoundary.Count >= 3)
			{
				return htStripFootingModel_0.SlabBoundary;
			}
		}
		List<HtVec> list = new List<HtVec>();
		double num = htStripFootingModel_0.X2 - htStripFootingModel_0.X1;
		double num2 = htStripFootingModel_0.Y2 - htStripFootingModel_0.Y1;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 0.05)
		{
			double num4 = num / num3;
			double num5 = 0.0 - num2 / num3;
			double num6 = num4;
			double num7 = ((htStripFootingModel_0.WingLeft <= 0.0) ? (htStripFootingModel_0.FlangeWidth * 0.5) : htStripFootingModel_0.WingLeft);
			double num8 = ((htStripFootingModel_0.WingRight <= 0.0) ? (htStripFootingModel_0.FlangeWidth * 0.5) : htStripFootingModel_0.WingRight);
			list.Add(new HtVec(htStripFootingModel_0.X1 + num7 * num5, htStripFootingModel_0.Y1 + num7 * num6));
			list.Add(new HtVec(htStripFootingModel_0.X2 + num7 * num5, htStripFootingModel_0.Y2 + num7 * num6));
			list.Add(new HtVec(htStripFootingModel_0.X2 - num8 * num5, htStripFootingModel_0.Y2 - num8 * num6));
			list.Add(new HtVec(htStripFootingModel_0.X1 - num8 * num5, htStripFootingModel_0.Y1 - num8 * num6));
			return list;
		}
		return list;
	}

	public static void R3FNqUeX6GZ(HtStripFootingModel htStripFootingModel_0, FoundationWorkspace foundationWorkspace_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, out double double_7, out double double_8, out double double_9, out double double_10, out bool bool_1, out bool bool_2, out double double_11, out double double_12)
	{
		if (htStripFootingModel_0.SlabBoundary == null || htStripFootingModel_0.SlabBoundary.Count < 3)
		{
			pLfNqsQhQTE(foundationWorkspace_0);
		}
		double num = ((htStripFootingModel_0.OverhangStart <= 0.0) ? (htStripFootingModel_0.FlangeWidth * 0.5) : htStripFootingModel_0.OverhangStart);
		double num2 = ((htStripFootingModel_0.OverhangEnd <= 0.0) ? (htStripFootingModel_0.FlangeWidth * 0.5) : htStripFootingModel_0.OverhangEnd);
		double_11 = 0.0 - num;
		double_12 = double_0 + num2;
		if (htStripFootingModel_0.SlabBoundary == null || htStripFootingModel_0.SlabBoundary.Count < 4)
		{
			double_7 = 0.0 - num;
			double_8 = 0.0 - num;
			double_9 = 0.0 - num2;
			double_10 = 0.0 - num2;
			bool_1 = false;
			bool_2 = false;
		}
		else
		{
			HtVec htVec = htStripFootingModel_0.SlabBoundary[0];
			HtVec htVec2 = htStripFootingModel_0.SlabBoundary[1];
			HtVec htVec3 = htStripFootingModel_0.SlabBoundary[htStripFootingModel_0.SlabBoundary.Count - 2];
			HtVec htVec4 = htStripFootingModel_0.SlabBoundary[htStripFootingModel_0.SlabBoundary.Count - 1];
			double_7 = (htVec.X - htStripFootingModel_0.X1) * double_1 + (htVec.Y - htStripFootingModel_0.Y1) * double_2;
			double_8 = (htVec4.X - htStripFootingModel_0.X1) * double_1 + (htVec4.Y - htStripFootingModel_0.Y1) * double_2;
			double_9 = (htStripFootingModel_0.X2 - htVec2.X) * double_1 + (htStripFootingModel_0.Y2 - htVec2.Y) * double_2;
			double_10 = (htStripFootingModel_0.X2 - htVec3.X) * double_1 + (htStripFootingModel_0.Y2 - htVec3.Y) * double_2;
			bool_1 = !(Math.Abs(double_7) <= 0.05) || Math.Abs(double_8) > 0.05;
			bool_2 = !(Math.Abs(double_9) <= 0.05) || Math.Abs(double_10) > 0.05;
		}
	}

	public static void sXvNqLPomha(HtStripFootingModel htStripFootingModel_0, FoundationWorkspace foundationWorkspace_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, out double double_6, out double double_7, out double double_8, out double double_9, out bool bool_1, out bool bool_2, out double double_10, out double double_11)
	{
		R3FNqUeX6GZ(htStripFootingModel_0, foundationWorkspace_0, double_0, double_1, double_2, double_3, double_4, double_5, double_5, out double_6, out double_7, out double_8, out double_9, out bool_1, out bool_2, out double_10, out double_11);
	}

	private static void qb1NqC3jaFD(List<HtColumnBaseReaction> list_0, FoundationWorkspace foundationWorkspace_0)
	{
		foundationWorkspace_0.OuterPolygon.Clear();
		if (list_0.Count < 3)
		{
			return;
		}
		double num = list_0.Min((HtColumnBaseReaction c) => c.X);
		double num2 = list_0.Max((HtColumnBaseReaction c) => c.X);
		double Y93GGABxFlr = list_0.Min((HtColumnBaseReaction c) => c.Y);
		double y = list_0.Max((HtColumnBaseReaction c) => c.Y);
		List<HtColumnBaseReaction> list = (from c in list_0
			where Math.Abs(c.Y - Y93GGABxFlr) < 0.25
			orderby c.X
			select c).ToList();
		if (list.Count <= 0 || (list.Min((HtColumnBaseReaction c) => c.X) <= num + 0.5 && !(list.Max((HtColumnBaseReaction c) => c.X) < num2 - 0.5)))
		{
			foundationWorkspace_0.OuterPolygon.Add(new HtOuterVertex
			{
				X = num,
				Y = y,
				Type = "corner-TL"
			});
			foundationWorkspace_0.OuterPolygon.Add(new HtOuterVertex
			{
				X = num2,
				Y = y,
				Type = "corner-TR"
			});
			foundationWorkspace_0.OuterPolygon.Add(new HtOuterVertex
			{
				X = num2,
				Y = Y93GGABxFlr,
				Type = "corner-BR"
			});
			foundationWorkspace_0.OuterPolygon.Add(new HtOuterVertex
			{
				X = num,
				Y = Y93GGABxFlr,
				Type = "corner-BL"
			});
			return;
		}
		List<HtColumnBaseReaction> list2 = list_0.Where((HtColumnBaseReaction c) => c.Y > Y93GGABxFlr + 0.25).ToList();
		double y2 = ((list2.Count <= 0) ? Y93GGABxFlr : list2.Min((HtColumnBaseReaction c) => c.Y));
		double x = list.Max((HtColumnBaseReaction c) => c.X);
		double x2 = list.Min((HtColumnBaseReaction c) => c.X);
		foundationWorkspace_0.OuterPolygon.Add(new HtOuterVertex
		{
			X = num,
			Y = y,
			Type = "corner-TL"
		});
		foundationWorkspace_0.OuterPolygon.Add(new HtOuterVertex
		{
			X = num2,
			Y = y,
			Type = "corner-TR"
		});
		foundationWorkspace_0.OuterPolygon.Add(new HtOuterVertex
		{
			X = num2,
			Y = y2,
			Type = "corner-BR"
		});
		foundationWorkspace_0.OuterPolygon.Add(new HtOuterVertex
		{
			X = x,
			Y = y2,
			Type = "step-inner-R"
		});
		foundationWorkspace_0.OuterPolygon.Add(new HtOuterVertex
		{
			X = x,
			Y = Y93GGABxFlr,
			Type = "step-outer-R"
		});
		foundationWorkspace_0.OuterPolygon.Add(new HtOuterVertex
		{
			X = x2,
			Y = Y93GGABxFlr,
			Type = "step-outer-L"
		});
		foundationWorkspace_0.OuterPolygon.Add(new HtOuterVertex
		{
			X = x2,
			Y = y2,
			Type = "step-inner-L"
		});
		foundationWorkspace_0.OuterPolygon.Add(new HtOuterVertex
		{
			X = num,
			Y = y2,
			Type = "corner-BL"
		});
	}

	public static int cBiNqi1B7m3(FoundationWorkspace foundationWorkspace_0)
	{
		W5NNOAoZnyd(foundationWorkspace_0);
		pEuNqReugwy(foundationWorkspace_0);
		foundationWorkspace_0.ShowCapMesh = true;
		foundationWorkspace_0.ShowCapStressContour = false;
		return foundationWorkspace_0.CapMeshQuads.Count;
	}

	public static bool XptNqecJgIJ(FoundationWorkspace foundationWorkspace_0, out string string_0)
	{
		W5NNOAoZnyd(foundationWorkspace_0);
		List<HtColumnBaseReaction> list = ((foundationWorkspace_0.AllBaseReactions.Count <= 0) ? foundationWorkspace_0.BaseReactions.ToList() : foundationWorkspace_0.AllBaseReactions);
		if (list.Count != 0)
		{
			List<string> yArGhMrh6fs = (from c in foundationWorkspace_0.FoundationCombos
				where c.IsSelected
				select c.Name).Distinct().ToList();
			if (yArGhMrh6fs.Count == 0)
			{
				if (!string.IsNullOrEmpty(foundationWorkspace_0.SelectedCombo))
				{
					yArGhMrh6fs.Add(foundationWorkspace_0.SelectedCombo);
				}
				else
				{
					yArGhMrh6fs.Add("UCOMBO1");
				}
			}
			List<string> list2 = (from r in foundationWorkspace_0.AllBaseReactions
				select r.ComboName into name
				where !yArGhMrh6fs.Contains(name, StringComparer.OrdinalIgnoreCase)
				select name).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
			bool flag;
			List<string> list3 = ((!(flag = list2.Count > 0)) ? yArGhMrh6fs : list2);
			List<string> list4 = list2.Concat(yArGhMrh6fs).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
			try
			{
				FemSolverModel femSolverModel2 = new FemSolverModel();
				foreach (HtTieBeamModel EaEGhmy1ak5 in foundationWorkspace_0.TieBeams)
				{
					HtPileCapModel htPileCapModel = foundationWorkspace_0.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == EaEGhmy1ak5.StartCapId);
					HtPileCapModel htPileCapModel2 = foundationWorkspace_0.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == EaEGhmy1ak5.EndCapId);
					if (htPileCapModel != null && htPileCapModel2 != null)
					{
						h7mNOpalLVZ(EaEGhmy1ak5, htPileCapModel, htPileCapModel2, out var _, out var _);
					}
				}
				foreach (HtPileCapModel nyfGhNx8A7Y in foundationWorkspace_0.PileCaps)
				{
					List<HtVec> boundaryPolygon = nyfGhNx8A7Y.GetBoundaryPolygon();
					foreach (HtTieBeamModel tieBeam in foundationWorkspace_0.TieBeams)
					{
						if (tieBeam.HasClearSpan)
						{
							if (tieBeam.StartCapId == nyfGhNx8A7Y.Id)
							{
								fYPNOdZnDMC(boundaryPolygon, new HtVec(tieBeam.ClearX1, tieBeam.ClearY1));
							}
							if (tieBeam.EndCapId == nyfGhNx8A7Y.Id)
							{
								fYPNOdZnDMC(boundaryPolygon, new HtVec(tieBeam.ClearX2, tieBeam.ClearY2));
							}
						}
					}
					foreach (HtVec item5 in boundaryPolygon)
					{
						femSolverModel2.AddNode(item5);
					}
					femSolverModel2.AddNode(new HtVec(nyfGhNx8A7Y.Cx, nyfGhNx8A7Y.Cy));
					HtVec htVec = new HtVec(nyfGhNx8A7Y.ColumnCenterX, nyfGhNx8A7Y.ColumnCenterY);
					femSolverModel2.AddNode(htVec);
					FemPanel item = new FemPanel
					{
						Id = nyfGhNx8A7Y.Id,
						Name = nyfGhNx8A7Y.Name,
						Thickness = nyfGhNx8A7Y.Thickness,
						E = 30000000.0,
						Nu = 0.2,
						B0yNSI3XRve = 25.0,
						Uq3NS2pXvGq = boundaryPolygon
					};
					femSolverModel2.Panels.Add(item);
					bool flag2 = foundationWorkspace_0.TieBeams.Any((HtTieBeamModel tb) => tb.StartCapId == nyfGhNx8A7Y.Id || tb.EndCapId == nyfGhNx8A7Y.Id);
					foreach (HtPileModel pile in nyfGhNx8A7Y.Piles)
					{
						HtVec htVec2 = new HtVec(pile.X, pile.Y);
						femSolverModel2.AddNode(htVec2);
						FemSupport femSupport2 = new FemSupport
						{
							Kind = 0,
							S16NStV6GDI = new List<HtVec> { htVec2 }
						};
						femSupport2.JaTNSzI5tB3[2] = pile.Kz;
						femSupport2.Fixed[0] = true;
						femSupport2.Fixed[1] = true;
						femSupport2.Fixed[5] = true;
						if (!flag2 && nyfGhNx8A7Y.Piles.Count <= 2)
						{
							femSupport2.Fixed[3] = true;
							femSupport2.Fixed[4] = true;
						}
						femSolverModel2.Supports.Add(femSupport2);
					}
					foreach (string cp8Gh3XSJwt in list4)
					{
						HtColumnBaseReaction htColumnBaseReaction = list.FirstOrDefault((HtColumnBaseReaction r) => r.ColumnId == nyfGhNx8A7Y.ColumnId && r.ComboName.Equals(cp8Gh3XSJwt, StringComparison.OrdinalIgnoreCase) && r.IsSelected) ?? list.FirstOrDefault((HtColumnBaseReaction r) => r.ColumnId == nyfGhNx8A7Y.ColumnId && r.ComboName.Equals(cp8Gh3XSJwt, StringComparison.OrdinalIgnoreCase));
						if (htColumnBaseReaction != null)
						{
							double x = htColumnBaseReaction.Mx;
							double y = htColumnBaseReaction.My;
							if (foundationWorkspace_0.AutoRelease1PPileCapMoments && nyfGhNx8A7Y.PresetType == "1P")
							{
								x = 0.0;
								y = 0.0;
							}
							femSolverModel2.Loads.Add(new FemFrameLoad
							{
								Case = cp8Gh3XSJwt,
								lNJNSK8uVjR = true,
								JndNSqJn3ot = htVec,
								Force = new HtVec(htColumnBaseReaction.Vx, htColumnBaseReaction.Vy, 0.0 - Math.Abs(htColumnBaseReaction.N)),
								Moment = new HtVec(x, y)
							});
						}
					}
				}
				foreach (HtTieBeamModel tieBeam2 in foundationWorkspace_0.TieBeams)
				{
					HtVec htVec3 = (tieBeam2.HasClearSpan ? new HtVec(tieBeam2.ClearX1, tieBeam2.ClearY1) : new HtVec(tieBeam2.X1, tieBeam2.Y1));
					HtVec htVec4 = (tieBeam2.HasClearSpan ? new HtVec(tieBeam2.ClearX2, tieBeam2.ClearY2) : new HtVec(tieBeam2.X2, tieBeam2.Y2));
					if (!((htVec4 - htVec3).Length < 0.05))
					{
						int p8INSwraEM = femSolverModel2.AddNode(htVec3);
						int end = femSolverModel2.AddNode(htVec4);
						FemSectionProperties section = FemSectionProperties.Rectangle(tieBeam2.Width, tieBeam2.Height, 30000000.0, 0.2, 25.0);
						FemMember item2 = new FemMember
						{
							Id = 1000 + tieBeam2.Id,
							Name = tieBeam2.Name,
							p8INSwraEM3 = p8INSwraEM,
							End = end,
							Section = section
						};
						femSolverModel2.Members.Add(item2);
					}
				}
				if (foundationWorkspace_0.StripFootings.Any((HtStripFootingModel s) => s.SlabBoundary == null || s.SlabBoundary.Count < 3))
				{
					pLfNqsQhQTE(foundationWorkspace_0);
				}
				foreach (HtStripFootingModel stripFooting in foundationWorkspace_0.StripFootings)
				{
					HtVec htVec5 = new HtVec(stripFooting.X1, stripFooting.Y1);
					HtVec htVec6 = new HtVec(stripFooting.X2, stripFooting.Y2);
					int p8INSwraEM2 = femSolverModel2.AddNode(htVec5);
					int end2 = femSolverModel2.AddNode(htVec6);
					FemSectionProperties section2 = FemSectionProperties.Rectangle(stripFooting.BeamWidth, stripFooting.BeamHeight, 30000000.0, 0.2, 25.0);
					FemMember item3 = new FemMember
					{
						Id = stripFooting.Id,
						Name = stripFooting.Name,
						p8INSwraEM3 = p8INSwraEM2,
						End = end2,
						Section = section2
					};
					femSolverModel2.Members.Add(item3);
					if (stripFooting.SlabBoundary == null || stripFooting.SlabBoundary.Count < 3)
					{
						stripFooting.SlabBoundary = F81NqHMwcef(stripFooting, foundationWorkspace_0);
					}
					if (stripFooting.SlabBoundary.Count >= 3)
					{
						foreach (HtVec item6 in stripFooting.SlabBoundary)
						{
							femSolverModel2.AddNode(item6);
						}
						FemPanel item4 = new FemPanel
						{
							Id = 5000 + stripFooting.Id,
							Name = "Flange_" + stripFooting.Name,
							Thickness = ((stripFooting.FlangeThickness <= 0.05) ? 0.25 : stripFooting.FlangeThickness),
							E = 30000000.0,
							Nu = 0.2,
							B0yNSI3XRve = 25.0,
							Uq3NS2pXvGq = stripFooting.SlabBoundary
						};
						femSolverModel2.Panels.Add(item4);
						FemSupport femSupport3 = new FemSupport
						{
							Kind = 2,
							S16NStV6GDI = stripFooting.SlabBoundary
						};
						femSupport3.JaTNSzI5tB3[2] = stripFooting.SoilModulusCz;
						femSolverModel2.Supports.Add(femSupport3);
					}
					FemSupport femSupport4 = new FemSupport
					{
						Kind = 1,
						S16NStV6GDI = new List<HtVec> { htVec5, htVec6 }
					};
					femSupport4.JaTNSzI5tB3[2] = 0.0;
					femSupport4.Fixed[0] = true;
					femSupport4.Fixed[1] = true;
					femSupport4.Fixed[2] = false;
					femSupport4.Fixed[3] = false;
					femSupport4.Fixed[4] = false;
					femSupport4.Fixed[5] = true;
					femSolverModel2.Supports.Add(femSupport4);
					int[] array = new int[2] { stripFooting.StartColumnId, stripFooting.EndColumnId };
					foreach (int KvKGhRqhKdk in array)
					{
						if (foundationWorkspace_0.PileCaps.Any((HtPileCapModel cp) => cp.ColumnId == KvKGhRqhKdk))
						{
							continue;
						}
						foreach (string pW6GhbCjFb8 in list4)
						{
							HtColumnBaseReaction htColumnBaseReaction2 = list.FirstOrDefault((HtColumnBaseReaction r) => r.ColumnId == KvKGhRqhKdk && r.ComboName.Equals(pW6GhbCjFb8, StringComparison.OrdinalIgnoreCase) && r.IsSelected) ?? list.FirstOrDefault((HtColumnBaseReaction r) => r.ColumnId == KvKGhRqhKdk && r.ComboName.Equals(pW6GhbCjFb8, StringComparison.OrdinalIgnoreCase));
							if (htColumnBaseReaction2 != null)
							{
								HtVec eUiGhGg7MmY = new HtVec(htColumnBaseReaction2.X, htColumnBaseReaction2.Y);
								if (!femSolverModel2.Loads.Any((FemFrameLoad l) => l.Case == pW6GhbCjFb8 && (l.JndNSqJn3ot - eUiGhGg7MmY).Length < 0.1))
								{
									femSolverModel2.Loads.Add(new FemFrameLoad
									{
										Case = pW6GhbCjFb8,
										lNJNSK8uVjR = true,
										JndNSqJn3ot = eUiGhGg7MmY,
										Force = new HtVec(htColumnBaseReaction2.Vx, htColumnBaseReaction2.Vy, 0.0 - Math.Abs(htColumnBaseReaction2.N)),
										Moment = new HtVec(htColumnBaseReaction2.Mx, htColumnBaseReaction2.My)
									});
								}
							}
						}
					}
				}
				femSolverModel2.MeshSize = ((foundationWorkspace_0.MeshElementSize <= 0.02) ? 0.25 : foundationWorkspace_0.MeshElementSize);
				Dictionary<string, List<(double, double, double, double, double[], double[], double[], double[])>> dictionary = new Dictionary<string, List<(double, double, double, double, double[], double[], double[], double[])>>(StringComparer.OrdinalIgnoreCase);
				bool flag3 = true;
				bool flag4 = true;
				foreach (string item7 in list3)
				{
					bool flag5 = yArGhMrh6fs.Contains(item7, StringComparer.OrdinalIgnoreCase);
					Dictionary<string, double> dictionary_ = new Dictionary<string, double> { { item7, 1.0 } };
					List<FemElement> list5 = FemStaticSolver.zKmN8X7NgVl(femSolverModel2, dictionary_);
					if (flag3 && list5 != null)
					{
						nUkNq9MimCa(foundationWorkspace_0, femSolverModel2, list5);
					}
					if (list5 != null && foundationWorkspace_0.CapMeshQuads.Count > 0)
					{
						List<(double, double, double, double, double[], double[], double[], double[])> value = wBMNqxkuJpv(foundationWorkspace_0, femSolverModel2, list5);
						dictionary[item7] = value;
					}
					nmANqMHngEO(foundationWorkspace_0, (List<FemNode>)(object)femSolverModel2, list5, item7, flag5 && flag4, flag5);
					if (flag5)
					{
						flag4 = false;
					}
					flag3 = false;
				}
				if (flag)
				{
					foreach (string item8 in yArGhMrh6fs)
					{
						Dictionary<string, double> dictionary2 = cHRNqjcx5O0(foundationWorkspace_0, item8, list2);
						if (dictionary2.Count <= 0)
						{
							Dictionary<string, double> dictionary_2 = new Dictionary<string, double> { { item8, 1.0 } };
							List<FemElement> femElements = FemStaticSolver.zKmN8X7NgVl(femSolverModel2, dictionary_2);
							nmANqMHngEO(foundationWorkspace_0, (List<FemNode>)(object)femSolverModel2, femElements, item8, flag4);
							flag4 = false;
						}
						else
						{
							kCNNqTre2ov(foundationWorkspace_0, item8, dictionary2, flag4);
							flag4 = false;
						}
					}
					string string_1 = foundationWorkspace_0.SelectedCombo ?? yArGhMrh6fs.FirstOrDefault() ?? "UCOMBO1";
					QxkNqmBfSgO(foundationWorkspace_0, string_1, list2, dictionary);
				}
				foreach (HtTieBeamModel c4AGhQSYdvs in foundationWorkspace_0.TieBeams)
				{
					if (c4AGhQSYdvs.ComboStations.Count <= 0)
					{
						continue;
					}
					List<HtStationForce> list6 = c4AGhQSYdvs.ComboStations.Values.First();
					List<HtStationForce> list7 = new List<HtStationForce>();
					List<string> list8 = yArGhMrh6fs.Where((string c) => c4AGhQSYdvs.ComboStations.ContainsKey(c)).ToList();
					if (list8.Count == 0)
					{
						list8 = c4AGhQSYdvs.ComboStations.Keys.ToList();
					}
					for (int num2 = 0; num2 < list6.Count; num2++)
					{
						double x2 = list6[num2].X;
						double m = 0.0;
						double v = 0.0;
						double n = 0.0;
						double num3 = -1.0;
						foreach (string item9 in list8)
						{
							if (c4AGhQSYdvs.ComboStations.TryGetValue(item9, out var value2) && num2 < value2.Count && Math.Abs(value2[num2].M) > num3)
							{
								num3 = Math.Abs(value2[num2].M);
								m = value2[num2].M;
								v = value2[num2].V;
								n = value2[num2].N;
							}
						}
						list7.Add(new HtStationForce
						{
							X = x2,
							M = m,
							V = v,
							N = n,
							IsMeshNode = list6[num2].IsMeshNode
						});
					}
					c4AGhQSYdvs.EnvelopeStations = list7;
				}
				foreach (HtStripFootingModel HolGhrlBJes in foundationWorkspace_0.StripFootings)
				{
					if (HolGhrlBJes.ComboStations.Count <= 0)
					{
						continue;
					}
					List<HtStationForce> list9 = HolGhrlBJes.ComboStations.Values.First();
					List<HtStationForce> list10 = new List<HtStationForce>();
					List<string> list11 = yArGhMrh6fs.Where((string c) => HolGhrlBJes.ComboStations.ContainsKey(c)).ToList();
					if (list11.Count == 0)
					{
						list11 = HolGhrlBJes.ComboStations.Keys.ToList();
					}
					for (int num4 = 0; num4 < list9.Count; num4++)
					{
						double x3 = list9[num4].X;
						double m2 = 0.0;
						double v2 = 0.0;
						double n2 = 0.0;
						double num5 = -1.0;
						foreach (string item10 in list11)
						{
							if (HolGhrlBJes.ComboStations.TryGetValue(item10, out var value3) && num4 < value3.Count && Math.Abs(value3[num4].M) > num5)
							{
								num5 = Math.Abs(value3[num4].M);
								m2 = value3[num4].M;
								v2 = value3[num4].V;
								n2 = value3[num4].N;
							}
						}
						list10.Add(new HtStationForce
						{
							X = x3,
							M = m2,
							V = v2,
							N = n2,
							IsMeshNode = list9[num4].IsMeshNode
						});
					}
					HolGhrlBJes.EnvelopeStations = list10;
				}
				if (foundationWorkspace_0.CapMeshQuads.Count == 0)
				{
					pEuNqReugwy(foundationWorkspace_0);
				}
				foundationWorkspace_0.IsSolved = true;
				foundationWorkspace_0.ShowCapMesh = true;
				foundationWorkspace_0.LM4Nvf63GYN(foundationWorkspace_0.SelectedCombo ?? yArGhMrh6fs.FirstOrDefault() ?? "UCOMBO1");
				string_0 = $"Giai FEM Mong sieu toc thanh cong cho {yArGhMrh6fs.Count} to hop (giai {list3.Count} Base Cases + Superposition)! {foundationWorkspace_0.PileCaps.Count} dai coc, {foundationWorkspace_0.TieBeams.Count} giang mong, {foundationWorkspace_0.StripFootings.Count} dam mong bang da duoc kiem toan.";
				foundationWorkspace_0.SummaryText = string_0;
				return true;
			}
			catch (Exception ex)
			{
				string_0 = "Loi giai FEM Mong: " + ex.Message;
				foundationWorkspace_0.SummaryText = string_0;
				return false;
			}
		}
		string_0 = "Chua co du lieu phan luc chan cot de giai mong.";
		return false;
	}

	public static bool uTENqlUowqU(FoundationWorkspace foundationWorkspace_0, out string string_0)
	{
		if (foundationWorkspace_0 == null || foundationWorkspace_0.StripFootings.Count == 0)
		{
			string_0 = "Khong tim thay dai mong bang nao de tinh lap hoi tu.";
			return false;
		}
		try
		{
			int num = 8;
			double num2 = 2.0;
			double num3 = 0.5;
			int value = 0;
			double num4 = 0.0;
			foreach (HtStripFootingModel stripFooting in foundationWorkspace_0.StripFootings)
			{
				double num5 = ((stripFooting.SoilE0 <= 0.0) ? 20000.0 : (stripFooting.SoilE0 * 1000.0));
				double num6 = ((!(stripFooting.SoilNu <= 0.0) && !(stripFooting.SoilNu >= 0.5)) ? stripFooting.SoilNu : 0.28);
				double num7 = Math.Max(0.5, stripFooting.FlangeWidth);
				double num8 = 1.0;
				double value2 = num5 / (num7 * (1.0 - num6 * num6) * num8);
				if (!(stripFooting.SoilModulusCz > 100.0) || Math.Abs(stripFooting.SoilModulusCz - 30000.0) < 1.0)
				{
					stripFooting.SoilModulusCz = Math.Round(value2, 0);
					stripFooting.SoilCz = stripFooting.SoilModulusCz;
				}
			}
			int num9 = 1;
			string string_1;
			while (true)
			{
				if (num9 <= num)
				{
					value = num9;
					if (!XptNqecJgIJ(foundationWorkspace_0, out string_1))
					{
						break;
					}
					double num10 = 0.0;
					foreach (HtStripFootingModel stripFooting2 in foundationWorkspace_0.StripFootings)
					{
						double num11 = ((stripFooting2.SoilE0 <= 0.0) ? 20000.0 : (stripFooting2.SoilE0 * 1000.0));
						double num12 = ((!(stripFooting2.SoilNu <= 0.0) && !(stripFooting2.SoilNu >= 0.5)) ? stripFooting2.SoilNu : 0.28);
						double num13 = Math.Max(0.5, stripFooting2.FlangeWidth);
						double num14 = Math.Max(num13, stripFooting2.Length);
						double val;
						if (stripFooting2.PAvg <= 0.0)
						{
							val = ((stripFooting2.PMax <= 0.0) ? 100.0 : (stripFooting2.PMax * 0.75));
						}
						else
						{
							val = stripFooting2.PAvg;
						}
						double num15 = Math.Max(1.0, val);
						double num16 = num15 / Math.Max(100.0, stripFooting2.SoilModulusCz) * 1000.0;
						double val2 = num14 / num13;
						double num17 = 1.0 + 0.12 * Math.Min(3.0, Math.Log10(Math.Max(1.0, val2)));
						double num18 = num15 * num13 * (1.0 - num12 * num12) / num11 * num17;
						double num19 = Math.Max(0.1, num18 * 1000.0);
						stripFooting2.SettlementGeoMm = Math.Round(num19, 1);
						double val3 = Math.Abs(num16 - num19) / Math.Max(0.5, num19) * 100.0;
						double val4 = num15 / Math.Max(0.0001, num18);
						val4 = Math.Max(5000.0, Math.Min(150000.0, val4));
						double num20 = (1.0 - num3) * stripFooting2.SoilModulusCz + num3 * val4;
						double val5 = Math.Abs(num20 - stripFooting2.SoilModulusCz) / Math.Max(100.0, stripFooting2.SoilModulusCz) * 100.0;
						double num21 = Math.Max(val3, val5);
						if (num21 > num10)
						{
							num10 = num21;
						}
						stripFooting2.SoilModulusCz = Math.Round(num20, 0);
						stripFooting2.SoilCz = stripFooting2.SoilModulusCz;
						stripFooting2.ConvergenceError = Math.Round(num21, 1);
					}
					num4 = num10;
					if (num10 > num2)
					{
						foreach (HtStripFootingModel stripFooting3 in foundationWorkspace_0.StripFootings)
						{
							stripFooting3.IsConverged = num9 == num && num10 <= 5.0;
							stripFooting3.IterationCount = num9;
							stripFooting3.NotifyForcesUpdated();
						}
						num9++;
						continue;
					}
					foreach (HtStripFootingModel stripFooting4 in foundationWorkspace_0.StripFootings)
					{
						stripFooting4.IsConverged = true;
						stripFooting4.IterationCount = num9;
						stripFooting4.NotifyForcesUpdated();
					}
				}
				XptNqecJgIJ(foundationWorkspace_0, out var _);
				double value3 = foundationWorkspace_0.StripFootings.Average((HtStripFootingModel s) => s.SettlementMm);
				double value4 = foundationWorkspace_0.StripFootings.Max((HtStripFootingModel s) => s.SettlementMm);
				double value5 = foundationWorkspace_0.StripFootings.Min((HtStripFootingModel s) => s.SoilModulusCz);
				double value6 = foundationWorkspace_0.StripFootings.Max((HtStripFootingModel s) => s.SoilModulusCz);
				bool flag = num4 <= num2;
				if (flag)
				{
					string_0 = $"Lap hoi tu do lun SSI thanh cong sau {value} buoc! Sai so hoi tu: {num4:F1}% (dat muc tieu <= {num2}%). Do lun S = {value3:F1} ~ {value4:F1} mm, Cz toi uu = {value5:F0} ~ {value6:F0} kN/m3.";
				}
				else
				{
					string_0 = $"Da thuc hien {value} buoc lap SSI (sai so: {num4:F1}%, muc tieu <= {num2}%). Do lun S = {value3:F1} ~ {value4:F1} mm, Cz hien tai = {value5:F0} ~ {value6:F0} kN/m3.";
				}
				foundationWorkspace_0.SummaryText = string_0;
				return flag;
			}
			string_0 = $"Loi tai buoc lap {num9}: {string_1}";
			return false;
		}
		catch (Exception ex)
		{
			string_0 = "Loi tinh lap hoi tu do lun: " + ex.Message;
			foundationWorkspace_0.SummaryText = string_0;
			return false;
		}
	}

	private static void nmANqMHngEO(FoundationWorkspace foundationWorkspace_0, List<FemNode> list_0, List<FemElement>? femElements, string string_0, bool bool_1, bool bool_2 = true)
	{
		List<HtColumnBaseReaction> source = ((foundationWorkspace_0.AllBaseReactions.Count <= 0) ? foundationWorkspace_0.BaseReactions.ToList() : foundationWorkspace_0.AllBaseReactions);
		foreach (HtPileCapModel l0fGhWkiRsA in foundationWorkspace_0.PileCaps)
		{
			HtColumnBaseReaction htColumnBaseReaction = source.FirstOrDefault((HtColumnBaseReaction r) => r.ColumnId == l0fGhWkiRsA.ColumnId && r.ComboName.Equals(string_0, StringComparison.OrdinalIgnoreCase));
			double num = ((htColumnBaseReaction == null) ? 0.0 : Math.Abs(htColumnBaseReaction.N));
			List<double> list = new List<double>();
			List<double> list2 = new List<double>();
			foreach (HtPileModel RKLGhuLjTMN in l0fGhWkiRsA.Piles)
			{
				int num2 = ((FemSolverModel)(object)list_0).Nodes.FindIndex((FemNode femNode) => (femNode.P - new HtVec(RKLGhuLjTMN.X, RKLGhuLjTMN.Y)).Length < 0.1);
				double num3 = 0.003;
				double item = 0.0;
				if (num2 >= 0)
				{
					num3 = Math.Abs(((FemSolverModel)(object)list_0).Nodes[num2].U[2]);
					item = num3 * RKLGhuLjTMN.Kz;
				}
				list.Add(item);
				list2.Add(num3);
			}
			double num4 = list.Sum();
			if (((l0fGhWkiRsA.Piles.Count > 1 && list.Any((double f) => f < 1.0)) || (num > 10.0 && num4 < 0.3 * num)) && l0fGhWkiRsA.Piles.Count > 0)
			{
				double num5 = Math.Max(num, (num4 <= 0.0) ? 300.0 : num4);
				double num6 = l0fGhWkiRsA.Piles.Sum((HtPileModel p) => (p.X - l0fGhWkiRsA.Cx) * (p.X - l0fGhWkiRsA.Cx));
				double num7 = l0fGhWkiRsA.Piles.Sum((HtPileModel p) => (p.Y - l0fGhWkiRsA.Cy) * (p.Y - l0fGhWkiRsA.Cy));
				double num8 = (htColumnBaseReaction?.Mx ?? 0.0) + num5 * l0fGhWkiRsA.EccentricityY;
				double num9 = (htColumnBaseReaction?.My ?? 0.0) + num5 * l0fGhWkiRsA.EccentricityX;
				for (int num10 = 0; num10 < l0fGhWkiRsA.Piles.Count; num10++)
				{
					HtPileModel htPileModel = l0fGhWkiRsA.Piles[num10];
					double num11 = num5 / (double)l0fGhWkiRsA.Piles.Count;
					if (!(num7 <= 0.0001))
					{
						num11 += num8 * (htPileModel.Y - l0fGhWkiRsA.Cy) / num7;
					}
					if (!(num6 <= 0.0001))
					{
						num11 += num9 * (htPileModel.X - l0fGhWkiRsA.Cx) / num6;
					}
					num11 = Math.Max(10.0, num11);
					list[num10] = Math.Max(list[num10], num11);
					list2[num10] = Math.Max(list2[num10], list[num10] / htPileModel.Kz);
				}
			}
			double num12 = list.Sum();
			for (int num13 = 0; num13 < l0fGhWkiRsA.Piles.Count; num13++)
			{
				HtPileModel htPileModel2 = l0fGhWkiRsA.Piles[num13];
				double num14 = list[num13];
				double num15 = list2[num13];
				htPileModel2.ComboResults[string_0] = (num14, num15 * 1000.0);
				if (bool_2)
				{
					if (bool_1 || num14 > htPileModel2.MaxEnvelopeForce)
					{
						htPileModel2.MaxEnvelopeForce = num14;
						htPileModel2.MaxEnvelopeSettlementMm = num15 * 1000.0;
						htPileModel2.MaxGoverningCombo = string_0;
					}
					if (bool_1 || num14 > htPileModel2.ActualForce)
					{
						htPileModel2.ActualForce = num14;
						htPileModel2.SettlementMm = num15 * 1000.0;
						htPileModel2.GoverningCombo = string_0;
					}
				}
			}
			double num16 = Math.Max(0.2, (l0fGhWkiRsA.Length - 0.3) / 2.0);
			double num17 = Math.Max(0.2, (l0fGhWkiRsA.Width - 0.3) / 2.0);
			double num18 = num12 / 2.0 * num16 + num12 * Math.Abs(l0fGhWkiRsA.EccentricityX) * 0.5;
			double num19 = num12 / 2.0 * num17 + num12 * Math.Abs(l0fGhWkiRsA.EccentricityY) * 0.5;
			double num20 = Math.Max(0.3, l0fGhWkiRsA.Thickness - 0.05);
			double num21 = num18 * 100.0 / (0.9 * num20 * 100.0 * 35.0);
			double num22 = num19 * 100.0 / (0.9 * num20 * 100.0 * 35.0);
			double num23 = num12 / (double)Math.Max(1, l0fGhWkiRsA.Piles.Count) / (l0fGhWkiRsA.Piles.FirstOrDefault()?.Kz ?? 25000.0) * 1000.0;
			l0fGhWkiRsA.ComboResults[string_0] = (num18, num19, num21, num22, num23);
			if (bool_2)
			{
				if (bool_1 || num18 + num19 > l0fGhWkiRsA.MaxEnvelopeMxx + l0fGhWkiRsA.MaxEnvelopeMyy)
				{
					l0fGhWkiRsA.MaxEnvelopeMxx = num18;
					l0fGhWkiRsA.MaxEnvelopeMyy = num19;
					l0fGhWkiRsA.MaxEnvelopeAsX = num21;
					l0fGhWkiRsA.MaxEnvelopeAsY = num22;
					l0fGhWkiRsA.MaxEnvelopeSettlementMm = num23;
					l0fGhWkiRsA.MaxGoverningCombo = string_0;
				}
				if (bool_1 || num18 + num19 > l0fGhWkiRsA.Mxx + l0fGhWkiRsA.Myy)
				{
					l0fGhWkiRsA.Mxx = num18;
					l0fGhWkiRsA.Myy = num19;
					l0fGhWkiRsA.AsX = num21;
					l0fGhWkiRsA.AsY = num22;
					l0fGhWkiRsA.SettlementMm = num23;
					l0fGhWkiRsA.GoverningCombo = string_0;
				}
			}
			l0fGhWkiRsA.NotifyForcesUpdated();
		}
		foundationWorkspace_0.mGWNvBkRXhy();
		foreach (HtTieBeamModel B0EGhqyYta9 in foundationWorkspace_0.TieBeams)
		{
			double num24 = 0.0;
			double num25 = 0.0;
			double num26 = 0.0;
			double num27 = 0.0;
			double num28 = 0.0;
			double num29 = 0.0;
			HtPileCapModel htPileCapModel = foundationWorkspace_0.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == B0EGhqyYta9.StartCapId);
			HtPileCapModel htPileCapModel2 = foundationWorkspace_0.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == B0EGhqyYta9.EndCapId);
			double num30 = 0.0;
			if (htPileCapModel == null || !htPileCapModel.ComboResults.TryGetValue(string_0, out (double, double, double, double, double) value))
			{
				if (htPileCapModel != null)
				{
					num30 = htPileCapModel.SettlementMm / 1000.0;
				}
			}
			else
			{
				num30 = value.Item5 / 1000.0;
			}
			double num31 = 0.0;
			if (htPileCapModel2 == null || !htPileCapModel2.ComboResults.TryGetValue(string_0, out (double, double, double, double, double) value2))
			{
				if (htPileCapModel2 != null)
				{
					num31 = htPileCapModel2.SettlementMm / 1000.0;
				}
			}
			else
			{
				num31 = value2.Item5 / 1000.0;
			}
			double num32 = htPileCapModel?.Piles.Sum((HtPileModel p) => (!p.ComboResults.TryGetValue(string_0, out (double, double) value7)) ? p.ActualForce : value7.Item1) ?? 0.0;
			double num33 = htPileCapModel2?.Piles.Sum((HtPileModel p) => p.ComboResults.TryGetValue(string_0, out (double, double) value7) ? value7.Item1 : p.ActualForce) ?? 0.0;
			double num34 = B0EGhqyYta9.X2 - B0EGhqyYta9.X1;
			double num35 = B0EGhqyYta9.Y2 - B0EGhqyYta9.Y1;
			double num36 = Math.Sqrt(num34 * num34 + num35 * num35);
			if (!(num36 >= 0.1))
			{
				num36 = 1.0;
			}
			double num37 = num34 / num36;
			double num38 = num35 / num36;
			double value3 = ((htPileCapModel == null) ? 0.0 : (htPileCapModel.EccentricityX * num37 + htPileCapModel.EccentricityY * num38));
			double value4 = ((htPileCapModel2 == null) ? 0.0 : (0.0 - (htPileCapModel2.EccentricityX * num37 + htPileCapModel2.EccentricityY * num38)));
			double val = 0.0;
			double val2 = 0.0;
			if (htPileCapModel != null && (htPileCapModel.PresetType == "1P" || htPileCapModel.Piles.Count <= 2) && Math.Abs(value3) > 0.01 && num32 > 10.0)
			{
				val = num32 * Math.Abs(value3);
			}
			if (htPileCapModel2 != null && (htPileCapModel2.PresetType == "1P" || htPileCapModel2.Piles.Count <= 2) && Math.Abs(value4) > 0.01 && num33 > 10.0)
			{
				val2 = num33 * Math.Abs(value4);
			}
			double num39 = Math.Abs(num30 - num31);
			double num40 = B0EGhqyYta9.Width * Math.Pow(B0EGhqyYta9.Height, 3.0) / 12.0;
			double val3 = 180000000.0 * num40 / (num36 * num36) * num39;
			val3 = Math.Min(val3, 60.0);
			List<FemElement> list3 = femElements?.Where((FemElement e) => e.Member != null && (e.Member.Id == 1000 + B0EGhqyYta9.Id || e.Member.Name == B0EGhqyYta9.Name)).OrderBy((FemElement e) => e.Offset).ToList();
			B0EGhqyYta9.Stations.Clear();
			if (list3 != null && list3.Count > 0)
			{
				foreach (FemElement item2 in list3)
				{
					if (item2.O9FNWWDuOEh == null || item2.bjnNW8rWlr6 == null || item2.zpyNW1g9ier == null)
					{
						continue;
					}
					double[,] o9FNWWDuOEh = item2.O9FNWWDuOEh;
					double[] bjnNW8rWlr = item2.bjnNW8rWlr6;
					double[] array = new double[12];
					for (int num41 = 0; num41 < 12; num41++)
					{
						array[num41] = 0.0 - bjnNW8rWlr[num41];
						for (int num42 = 0; num42 < 12; num42++)
						{
							array[num41] += o9FNWWDuOEh[num41, num42] * item2.zpyNW1g9ier[num42];
						}
					}
					double length = item2.Length;
					int num43 = 10;
					for (int num44 = 0; num44 <= num43; num44++)
					{
						double num45 = length * ((double)num44 / (double)num43);
						double num46 = item2.Offset + num45;
						double m = 0.0 - array[5] + array[1] * num45;
						double v = array[1];
						double n = 0.0 - array[0];
						if (B0EGhqyYta9.Stations.Count <= 0 || !(Math.Abs(B0EGhqyYta9.Stations.Last().X - num46) < 0.0001))
						{
							B0EGhqyYta9.Stations.Add(new HtStationForce
							{
								X = num46,
								M = m,
								V = v,
								N = n,
								IsMeshNode = (num44 == 0 || num44 == num43)
							});
						}
					}
				}
				if (B0EGhqyYta9.Stations.Count > 1)
				{
					B0EGhqyYta9.Stations = B0EGhqyYta9.Stations.OrderBy((HtStationForce s) => s.X).ToList();
				}
			}
			if (B0EGhqyYta9.Stations.Count <= 0)
			{
				int valueOrDefault = (htPileCapModel?.Piles?.Count).GetValueOrDefault();
				int valueOrDefault2 = (htPileCapModel2?.Piles?.Count).GetValueOrDefault();
				if (valueOrDefault > 2 || valueOrDefault2 <= valueOrDefault)
				{
					if (valueOrDefault2 > 2 || valueOrDefault <= valueOrDefault2)
					{
						num27 = Math.Max(val, 0.5 * val3);
						num28 = Math.Max(val2, 0.5 * val3);
					}
					else
					{
						num27 = Math.Max(val, 0.5 * val3);
						num28 = 0.0;
					}
				}
				else
				{
					num27 = 0.0;
					num28 = Math.Max(val2, 0.5 * val3);
				}
				num29 = 0.5 * (num27 + num28);
				num24 = Math.Max(num27, num28);
				num25 = Math.Abs(num27 - num28) / Math.Max(1.0, num36);
				num26 = Math.Max(5.0, 0.02 * Math.Max(num32, num33));
				double num47 = ((B0EGhqyYta9.ClearLength <= 0.05) ? 1.0 : B0EGhqyYta9.ClearLength);
				for (int num48 = 0; num48 <= 10; num48++)
				{
					double num49 = (double)num48 / 10.0;
					B0EGhqyYta9.Stations.Add(new HtStationForce
					{
						X = num49 * num47,
						M = num27 * (1.0 - num49) + num28 * num49,
						V = num25,
						N = num26,
						IsMeshNode = (num48 == 0 || num48 == 10)
					});
				}
			}
			else
			{
				num27 = B0EGhqyYta9.Stations.First().M3;
				num28 = B0EGhqyYta9.Stations.Last().M3;
				num29 = B0EGhqyYta9.Stations[B0EGhqyYta9.Stations.Count / 2].M3;
				num24 = B0EGhqyYta9.Stations.Max((HtStationForce s) => Math.Abs(s.M3));
				num25 = B0EGhqyYta9.Stations.Max((HtStationForce s) => Math.Abs(s.V2));
				num26 = B0EGhqyYta9.Stations.Max((HtStationForce s) => Math.Abs(s.N));
			}
			double num50 = Math.Max(0.25, B0EGhqyYta9.Height - 0.05);
			double val4 = num24 * 100.0 / (0.9 * num50 * 100.0 * 35.0);
			B0EGhqyYta9.AsTop = Math.Max(B0EGhqyYta9.Width * B0EGhqyYta9.Height * 10000.0 * 0.0015, val4);
			B0EGhqyYta9.AsBottom = B0EGhqyYta9.AsTop;
			List<HtStationForce> value5 = B0EGhqyYta9.Stations.Select((HtStationForce s) => new HtStationForce
			{
				X = s.X,
				M = s.M,
				V = s.V,
				N = s.N,
				IsMeshNode = s.IsMeshNode
			}).ToList();
			B0EGhqyYta9.ComboStations[string_0] = value5;
			B0EGhqyYta9.ComboResults[string_0] = (num24, num25, num27, num28, num29);
			if (bool_2)
			{
				if (bool_1 || num24 > B0EGhqyYta9.MaxEnvelopeMMax)
				{
					B0EGhqyYta9.MaxEnvelopeMMax = num24;
					B0EGhqyYta9.MaxEnvelopeVMax = num25;
					B0EGhqyYta9.MaxEnvelopeMStart = num27;
					B0EGhqyYta9.MaxEnvelopeMEnd = num28;
					B0EGhqyYta9.MaxEnvelopeMMid = num29;
					B0EGhqyYta9.MaxGoverningCombo = string_0;
				}
				if (bool_1 || num24 > B0EGhqyYta9.MMax)
				{
					B0EGhqyYta9.MMax = num24;
					B0EGhqyYta9.MStart = num27;
					B0EGhqyYta9.MEnd = num28;
					B0EGhqyYta9.MMid = num29;
					B0EGhqyYta9.VMax = num25;
					B0EGhqyYta9.NAxial = num26;
					B0EGhqyYta9.GoverningCombo = string_0;
				}
			}
		}
		foreach (HtStripFootingModel KQ2GhE1StYS in foundationWorkspace_0.StripFootings)
		{
			int num51 = ((FemSolverModel)(object)list_0).Nodes.FindIndex((FemNode femNode) => (femNode.P - new HtVec(KQ2GhE1StYS.X1, KQ2GhE1StYS.Y1)).Length < 0.1);
			int num52 = ((FemSolverModel)(object)list_0).Nodes.FindIndex((FemNode femNode) => (femNode.P - new HtVec(KQ2GhE1StYS.X2, KQ2GhE1StYS.Y2)).Length < 0.1);
			double val5 = ((num51 < 0) ? 0.003 : Math.Abs(((FemSolverModel)(object)list_0).Nodes[num51].U[2]));
			double val6 = ((num52 < 0) ? 0.003 : Math.Abs(((FemSolverModel)(object)list_0).Nodes[num52].U[2]));
			double num53 = KQ2GhE1StYS.SoilModulusCz * Math.Max(val5, val6);
			double num54 = KQ2GhE1StYS.SoilModulusCz * Math.Min(val5, val6);
			double num55 = (num53 + num54) / 2.0;
			double L = Math.Sqrt((KQ2GhE1StYS.X2 - KQ2GhE1StYS.X1) * (KQ2GhE1StYS.X2 - KQ2GhE1StYS.X1) + (KQ2GhE1StYS.Y2 - KQ2GhE1StYS.Y1) * (KQ2GhE1StYS.Y2 - KQ2GhE1StYS.Y1));
			double num56 = num55 * KQ2GhE1StYS.FlangeWidth;
			List<FemElement> list4 = femElements?.Where((FemElement e) => e.Member != null && (e.Member.Id == KQ2GhE1StYS.Id || e.Member.Name == KQ2GhE1StYS.Name)).OrderBy((FemElement e) => e.Offset).ToList();
			KQ2GhE1StYS.Stations.Clear();
			double num57 = 0.0;
			double num58 = 0.0;
			double num59 = 0.0;
			double num60 = 0.0;
			if (list4 == null || list4.Count <= 0)
			{
				num57 = num56 * L * L / 12.0;
				num58 = num56 * L * L / 10.0;
				num59 = num58;
				num60 = num56 * L / 2.0;
				for (int num61 = 0; num61 <= 10; num61++)
				{
					double num62 = (double)num61 / 10.0;
					KQ2GhE1StYS.Stations.Add(new HtStationForce
					{
						X = num62 * L,
						M = num58 * (1.0 - num62) + num59 * num62,
						V = num60,
						N = 0.0,
						IsMeshNode = (num61 == 0 || num61 == 10)
					});
				}
			}
			else
			{
				foreach (FemElement item3 in list4)
				{
					if (item3.O9FNWWDuOEh == null || item3.bjnNW8rWlr6 == null || item3.zpyNW1g9ier == null)
					{
						continue;
					}
					double[,] o9FNWWDuOEh2 = item3.O9FNWWDuOEh;
					double[] bjnNW8rWlr2 = item3.bjnNW8rWlr6;
					double[] array2 = new double[12];
					for (int num63 = 0; num63 < 12; num63++)
					{
						array2[num63] = 0.0 - bjnNW8rWlr2[num63];
						for (int num64 = 0; num64 < 12; num64++)
						{
							array2[num63] += o9FNWWDuOEh2[num63, num64] * item3.zpyNW1g9ier[num64];
						}
					}
					double length2 = item3.Length;
					int num65 = 10;
					for (int num66 = 0; num66 <= num65; num66++)
					{
						double num67 = length2 * ((double)num66 / (double)num65);
						double num68 = item3.Offset + num67;
						double m2 = 0.0 - array2[5] + array2[1] * num67;
						double v2 = array2[1];
						double n2 = 0.0 - array2[0];
						if (KQ2GhE1StYS.Stations.Count <= 0 || !(Math.Abs(KQ2GhE1StYS.Stations.Last().X - num68) < 0.0001))
						{
							KQ2GhE1StYS.Stations.Add(new HtStationForce
							{
								X = num68,
								M = m2,
								V = v2,
								N = n2,
								IsMeshNode = (num66 == 0 || num66 == num65)
							});
						}
					}
				}
				if (KQ2GhE1StYS.Stations.Count > 1)
				{
					KQ2GhE1StYS.Stations = KQ2GhE1StYS.Stations.OrderBy((HtStationForce s) => s.X).ToList();
				}
				if (KQ2GhE1StYS.Stations.Count <= 0)
				{
					num57 = num56 * L * L / 12.0;
					num58 = num56 * L * L / 10.0;
					num59 = num58;
					num60 = num56 * L / 2.0;
				}
				else
				{
					num58 = KQ2GhE1StYS.Stations.First().M3;
					num59 = KQ2GhE1StYS.Stations.Last().M3;
					num57 = KQ2GhE1StYS.Stations.OrderBy((HtStationForce s) => Math.Abs(s.X - L * 0.5)).FirstOrDefault()?.M3 ?? (0.5 * (num58 + num59));
					num60 = KQ2GhE1StYS.Stations.Max((HtStationForce s) => Math.Abs(s.V2));
				}
			}
			double num69 = Math.Max(val5, val6) * 1000.0;
			KQ2GhE1StYS.SettlementMm = num69;
			List<HtStationForce> value6 = KQ2GhE1StYS.Stations.Select((HtStationForce s) => new HtStationForce
			{
				X = s.X,
				M = s.M,
				V = s.V,
				N = s.N,
				IsMeshNode = s.IsMeshNode
			}).ToList();
			KQ2GhE1StYS.ComboStations[string_0] = value6;
			KQ2GhE1StYS.ComboResults[string_0] = (num57, num58, num59, num60, num55, num53, num54, num69);
			if (bool_2)
			{
				if (bool_1 || num53 > KQ2GhE1StYS.MaxEnvelopePMax)
				{
					KQ2GhE1StYS.MaxEnvelopePMax = num53;
					KQ2GhE1StYS.MaxEnvelopePMin = num54;
					KQ2GhE1StYS.MaxEnvelopePAvg = num55;
					KQ2GhE1StYS.MaxEnvelopeMMid = num57;
					KQ2GhE1StYS.MaxEnvelopeMLeft = num58;
					KQ2GhE1StYS.MaxEnvelopeMRight = num59;
					KQ2GhE1StYS.MaxEnvelopeVMax = num60;
					KQ2GhE1StYS.MaxEnvelopeSettlementMm = num69;
					KQ2GhE1StYS.MaxGoverningCombo = string_0;
				}
				if (bool_1 || num53 > KQ2GhE1StYS.PMax)
				{
					KQ2GhE1StYS.PMax = num53;
					KQ2GhE1StYS.PMin = num54;
					KQ2GhE1StYS.PAvg = num55;
					KQ2GhE1StYS.MMid = num57;
					KQ2GhE1StYS.MLeft = num58;
					KQ2GhE1StYS.MRight = num59;
					KQ2GhE1StYS.VMax = num60;
					KQ2GhE1StYS.SettlementMm = num69;
					KQ2GhE1StYS.GoverningCombo = string_0;
				}
			}
			KQ2GhE1StYS.NotifyForcesUpdated();
		}
	}

	private static void nUkNq9MimCa(FoundationWorkspace foundationWorkspace_0, FemSolverModel femSolverModel_0, List<FemElement> list_0)
	{
		List<FemElement> list = list_0.Where((FemElement e) => e.Panel != null && e.Nodes.Length >= 4).ToList();
		if (list.Count == 0)
		{
			return;
		}
		foundationWorkspace_0.CapMeshQuads.Clear();
		foreach (FemElement iL6GhdOPI7C in list)
		{
			HtVec[] array = (from nid in iL6GhdOPI7C.Nodes.Take(4)
				select femSolverModel_0.Nodes[nid].P).ToArray();
			double cx = array.Average((HtVec v) => v.X);
			double cy = array.Average((HtVec v) => v.Y);
			HtPileCapModel htPileCapModel = foundationWorkspace_0.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == iL6GhdOPI7C.Panel?.Id);
			HtStripFootingModel htStripFootingModel = ((iL6GhdOPI7C.Panel != null && iL6GhdOPI7C.Panel.Id >= 5000) ? foundationWorkspace_0.StripFootings.FirstOrDefault((HtStripFootingModel s) => 5000 + s.Id == iL6GhdOPI7C.Panel.Id) : null);
			foundationWorkspace_0.CapMeshQuads.Add(new HtShellQuad
			{
				CapId = (htPileCapModel?.Id ?? ((iL6GhdOPI7C.Panel != null) ? iL6GhdOPI7C.Panel.Id : 0)),
				Cz = (htStripFootingModel?.SoilModulusCz ?? foundationWorkspace_0.DefaultSoilCz),
				P1 = (X: array[0].X, Y: array[0].Y),
				P2 = (X: array[1].X, Y: array[1].Y),
				P3 = (X: array[2].X, Y: array[2].Y),
				P4 = (X: array[3].X, Y: array[3].Y),
				Vertices = array,
				Cx = cx,
				Cy = cy,
				Mxx = 0.0,
				Myy = 0.0,
				Mxy = 0.0,
				Uz = 0.0,
				MxxNodes = new double[4],
				MyyNodes = new double[4],
				MxyNodes = new double[4],
				UzNodes = new double[4]
			});
		}
	}

	private static List<(double, double, double, double, double[], double[], double[], double[])> wBMNqxkuJpv(FoundationWorkspace foundationWorkspace_0, FemSolverModel femSolverModel_0, List<FemElement> list_0)
	{
		List<(double, double, double, double, double[], double[], double[], double[])> list = new List<(double, double, double, double, double[], double[], double[], double[])>();
		foreach (FemElement aU7GwH4htem in list_0.Where((FemElement e) => e.Panel != null && e.Nodes.Length >= 4).ToList())
		{
			HtVec[] array = (from nid in aU7GwH4htem.Nodes.Take(4)
				select femSolverModel_0.Nodes[nid].P).ToArray();
			double num = array.Average((HtVec v) => v.X);
			double num2 = array.Average((HtVec v) => v.Y);
			double num3 = aU7GwH4htem.Nodes.Take(4).Average((int nid) => Math.Abs(femSolverModel_0.Nodes[nid].U[2])) * 1000.0;
			double[] array2 = new double[4];
			double[] array3 = new double[4];
			double[] array4 = new double[4];
			double[] array5 = new double[4];
			if (aU7GwH4htem.Panel != null && aU7GwH4htem.Points != null && aU7GwH4htem.zpyNW1g9ier != null)
			{
				try
				{
					double[,] array6 = FemElementFactory.hEpNWoy4MKU((string)(object)aU7GwH4htem.Panel);
					int[] array7 = new int[4] { -1, 1, 1, -1 };
					int[] array8 = new int[4] { -1, -1, 1, 1 };
					for (int num4 = 0; num4 < 4; num4++)
					{
						double[,] array9 = FemElementFactory.DyfNW4VpvYD(aU7GwH4htem.Points, array7[num4], array8[num4]);
						double[] array10 = new double[9];
						for (int num5 = 0; num5 < 9; num5++)
						{
							for (int num6 = 0; num6 < 24 && num6 < aU7GwH4htem.zpyNW1g9ier.Length; num6++)
							{
								array10[num5] += array9[num5, num6] * aU7GwH4htem.zpyNW1g9ier[num6];
							}
						}
						double num7 = 0.0;
						double num8 = 0.0;
						double num9 = 0.0;
						for (int num10 = 0; num10 < 9; num10++)
						{
							num7 += array6[3, num10] * array10[num10];
							num8 += array6[4, num10] * array10[num10];
							num9 += array6[5, num10] * array10[num10];
						}
						array2[num4] = num7;
						array3[num4] = num8;
						array4[num4] = num9;
						array5[num4] = Math.Abs(femSolverModel_0.Nodes[aU7GwH4htem.Nodes[num4]].U[2]) * 1000.0;
					}
				}
				catch
				{
				}
			}
			HtStripFootingModel htStripFootingModel = ((aU7GwH4htem.Panel != null && aU7GwH4htem.Panel.Id >= 5000) ? foundationWorkspace_0.StripFootings.FirstOrDefault((HtStripFootingModel s) => 5000 + s.Id == aU7GwH4htem.Panel.Id) : null);
			if (htStripFootingModel != null)
			{
				double num11 = htStripFootingModel.X2 - htStripFootingModel.X1;
				double num12 = htStripFootingModel.Y2 - htStripFootingModel.Y1;
				double num13 = Math.Sqrt(num11 * num11 + num12 * num12);
				if (num13 > 0.01)
				{
					double num14 = num11 / num13;
					double num15 = num12 / num13;
					double num16 = 0.0 - num15;
					double num17 = num14;
					double num18 = Math.Abs((num - htStripFootingModel.X1) * num16 + (num2 - htStripFootingModel.Y1) * num17);
					double num19 = Math.Max(0.0, num18 - htStripFootingModel.BeamWidth * 0.5);
					_ = htStripFootingModel.SoilModulusCz * (num3 / 1000.0) * (num19 * num19) / 2.0;
					for (int num20 = 0; num20 < 4; num20++)
					{
						double num21 = Math.Abs((array[num20].X - htStripFootingModel.X1) * num16 + (array[num20].Y - htStripFootingModel.Y1) * num17);
						double num22 = Math.Max(0.0, num21 - htStripFootingModel.BeamWidth * 0.5);
						double num23 = htStripFootingModel.SoilModulusCz * (array5[num20] / 1000.0) * (num22 * num22) / 2.0;
						array2[num20] = ((Math.Abs(num14) <= Math.Abs(num15)) ? num23 : (htStripFootingModel.MMid / Math.Max(1.0, htStripFootingModel.FlangeWidth)));
						array3[num20] = ((Math.Abs(num14) <= Math.Abs(num15)) ? (htStripFootingModel.MMid / Math.Max(1.0, htStripFootingModel.FlangeWidth)) : num23);
					}
				}
			}
			list.Add((array2.Average(), array3.Average(), array4.Average(), num3, array2, array3, array4, array5));
		}
		return list;
	}

	private static void QxkNqmBfSgO(FoundationWorkspace foundationWorkspace_0, string string_0, List<string> list_0, Dictionary<string, List<(double, double, double, double, double[], double[], double[], double[])>> dictionary_0)
	{
		if (foundationWorkspace_0.CapMeshQuads.Count == 0 || dictionary_0.Count == 0)
		{
			return;
		}
		Dictionary<string, double> dictionary = cHRNqjcx5O0(foundationWorkspace_0, string_0, list_0);
		if (dictionary.Count == 0)
		{
			return;
		}
		for (int i = 0; i < foundationWorkspace_0.CapMeshQuads.Count; i++)
		{
			HtShellQuad htShellQuad = foundationWorkspace_0.CapMeshQuads[i];
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			double[] array = new double[4];
			double[] array2 = new double[4];
			double[] array3 = new double[4];
			double[] array4 = new double[4];
			foreach (KeyValuePair<string, double> item in dictionary)
			{
				string key = item.Key;
				double value = item.Value;
				if (dictionary_0.TryGetValue(key, out var value2) && i < value2.Count)
				{
					(double, double, double, double, double[], double[], double[], double[]) tuple = value2[i];
					num += tuple.Item1 * value;
					num2 += tuple.Item2 * value;
					num3 += tuple.Item3 * value;
					num4 += tuple.Item4 * value;
					for (int j = 0; j < 4; j++)
					{
						array[j] += tuple.Item5[j] * value;
						array2[j] += tuple.Item6[j] * value;
						array3[j] += tuple.Item7[j] * value;
						array4[j] += tuple.Item8[j] * value;
					}
				}
			}
			htShellQuad.Mxx = num;
			htShellQuad.Myy = num2;
			htShellQuad.Mxy = num3;
			htShellQuad.Uz = num4;
			htShellQuad.MxxNodes = array;
			htShellQuad.MyyNodes = array2;
			htShellQuad.MxyNodes = array3;
			htShellQuad.UzNodes = array4;
		}
	}

	private static Dictionary<string, double> cHRNqjcx5O0(FoundationWorkspace foundationWorkspace_0, string string_0, List<string> list_0)
	{
		Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		HtFoundationComboItem htFoundationComboItem = foundationWorkspace_0.FoundationCombos.FirstOrDefault((HtFoundationComboItem c) => c.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
		if (htFoundationComboItem != null && htFoundationComboItem.Components.Count > 0)
		{
			foreach (KeyValuePair<string, double> component in htFoundationComboItem.Components)
			{
				string text = IqWNqNIlbaS(component.Key, list_0);
				if (!string.IsNullOrEmpty(text))
				{
					dictionary[text] = ((!dictionary.TryGetValue(text, out var value)) ? 0.0 : value) + component.Value;
				}
			}
			if (dictionary.Count > 0)
			{
				return dictionary;
			}
		}
		object obj;
		if (htFoundationComboItem != null)
		{
			obj = htFoundationComboItem.FormulaDisplay;
			if (obj != null)
			{
				goto IL_0045;
			}
		}
		else
		{
			obj = null;
		}
		obj = string_0;
		goto IL_0045;
		IL_0045:
		return huxNqc6374v((string)obj, list_0);
	}

	private static string IqWNqNIlbaS(string string_0, List<string> list_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = list_0.FirstOrDefault((string c) => c.Equals(string_0, StringComparison.OrdinalIgnoreCase));
			if (text == null)
			{
				string text2 = string_0.ToUpperInvariant().Trim();
				switch (text2)
				{
				case "SW":
				case "TT":
				case "DL":
				case "DEAD":
				case "DEADLOAD":
				{
					string text3 = list_0.FirstOrDefault((string c) => c.IndexOf("DEAD", StringComparison.OrdinalIgnoreCase) >= 0 || c.Equals("SW", StringComparison.OrdinalIgnoreCase) || c.Equals("TT", StringComparison.OrdinalIgnoreCase) || c.Equals("DL", StringComparison.OrdinalIgnoreCase));
					if (text3 != null)
					{
						return text3;
					}
					goto default;
				}
				default:
					switch (text2)
					{
					case "TTT":
					case "TUONG":
					case "WALL":
					case "WALLS":
					{
						string text4 = list_0.FirstOrDefault((string c) => c.IndexOf("WALL", StringComparison.OrdinalIgnoreCase) >= 0 || c.IndexOf("TUONG", StringComparison.OrdinalIgnoreCase) >= 0 || c.Equals("TTT", StringComparison.OrdinalIgnoreCase));
						if (text4 != null)
						{
							return text4;
						}
						goto default;
					}
					default:
						if (text2 == "SDL" || text2 == "HOANTHIEN")
						{
							string text5 = list_0.FirstOrDefault((string c) => c.IndexOf("SDL", StringComparison.OrdinalIgnoreCase) >= 0 || c.IndexOf("HOANTHIEN", StringComparison.OrdinalIgnoreCase) >= 0);
							if (text5 != null)
							{
								return text5;
							}
						}
						switch (text2)
						{
						case "HT":
						case "LIVE":
						case "LL":
						case "LIVELOAD":
						{
							string text6 = list_0.FirstOrDefault((string c) => c.IndexOf("LIVE", StringComparison.OrdinalIgnoreCase) >= 0 || c.Equals("HT", StringComparison.OrdinalIgnoreCase) || c.Equals("LL", StringComparison.OrdinalIgnoreCase));
							if (text6 != null)
							{
								return text6;
							}
							goto default;
						}
						default:
							if (text2.StartsWith("WINDX") || text2 == "GX" || text2 == "W_X")
							{
								string text7 = list_0.FirstOrDefault((string c) => c.IndexOf("WINDX", StringComparison.OrdinalIgnoreCase) >= 0 || c.IndexOf("GX", StringComparison.OrdinalIgnoreCase) >= 0);
								if (text7 != null)
								{
									return text7;
								}
							}
							if (text2.StartsWith("WINDY") || text2 == "GY" || text2 == "W_Y")
							{
								string text8 = list_0.FirstOrDefault((string c) => c.IndexOf("WINDY", StringComparison.OrdinalIgnoreCase) >= 0 || c.IndexOf("GY", StringComparison.OrdinalIgnoreCase) >= 0);
								if (text8 != null)
								{
									return text8;
								}
							}
							return list_0.FirstOrDefault((string c) => c.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0) ?? "";
						}
					}
				}
			}
			return text;
		}
		return "";
	}

	public static Dictionary<string, double> huxNqc6374v(string string_0, List<string> list_0)
	{
		Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = string_0.Replace(" ", "");
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < text.Length; i++)
			{
				if (text[i] == '-' && i > 0 && text[i - 1] != '+' && text[i - 1] != '*' && text[i - 1] != '(')
				{
					stringBuilder.Append('+');
				}
				stringBuilder.Append(text[i]);
			}
			string[] array = stringBuilder.ToString().Split(new char[1] { '+' }, StringSplitOptions.RemoveEmptyEntries);
			for (int j = 0; j < array.Length; j++)
			{
				string text2 = array[j].Trim();
				if (string.IsNullOrEmpty(text2))
				{
					continue;
				}
				double num = 1.0;
				string string_1 = text2;
				int num2 = text2.IndexOf('*');
				if (num2 < 0)
				{
					num2 = text2.IndexOf('x');
				}
				if (num2 < 0)
				{
					num2 = text2.IndexOf('X');
				}
				if (num2 < 0)
				{
					int k = 0;
					if (text2.StartsWith("-") || text2.StartsWith("+"))
					{
						k = 1;
					}
					for (; k < text2.Length && (char.IsDigit(text2[k]) || text2[k] == '.' || text2[k] == ','); k++)
					{
					}
					if (k <= ((text2.StartsWith("-") || text2.StartsWith("+")) ? 1 : 0))
					{
						if (text2.StartsWith("-"))
						{
							num = -1.0;
							string_1 = text2.Substring(1);
						}
					}
					else
					{
						string s = text2.Substring(0, k).Replace(',', '.');
						string_1 = text2.Substring(k);
						if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
						{
							num = result;
						}
					}
				}
				else
				{
					string s2 = text2.Substring(0, num2);
					string_1 = text2.Substring(num2 + 1);
					if (double.TryParse(s2, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
					{
						num = result2;
					}
				}
				string text3 = IqWNqNIlbaS(string_1, list_0);
				if (!string.IsNullOrEmpty(text3))
				{
					dictionary[text3] = ((!dictionary.TryGetValue(text3, out var value)) ? 0.0 : value) + num;
				}
			}
			return dictionary;
		}
		return dictionary;
	}

	private static void kCNNqTre2ov(FoundationWorkspace foundationWorkspace_0, string string_0, Dictionary<string, double> dictionary_0, bool bool_1)
	{
		foreach (HtPileCapModel pileCap in foundationWorkspace_0.PileCaps)
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			foreach (HtPileModel pile in pileCap.Piles)
			{
				double num4 = 0.0;
				double num5 = 0.0;
				foreach (KeyValuePair<string, double> item in dictionary_0)
				{
					string key = item.Key;
					double value = item.Value;
					if (pile.ComboResults.TryGetValue(key, out (double, double) value2))
					{
						num4 += value2.Item1 * value;
						num5 += value2.Item2 * value;
					}
				}
				pile.ComboResults[string_0] = (num4, num5);
				if (bool_1 || num4 > pile.MaxEnvelopeForce)
				{
					pile.MaxEnvelopeForce = num4;
					pile.MaxEnvelopeSettlementMm = num5;
					pile.MaxGoverningCombo = string_0;
				}
				if (bool_1 || num4 > pile.ActualForce)
				{
					pile.ActualForce = num4;
					pile.SettlementMm = num5;
					pile.GoverningCombo = string_0;
				}
			}
			double num6 = pileCap.Piles.Sum((HtPileModel p) => p.ComboResults.TryGetValue(string_0, out (double, double) value11) ? value11.Item1 : p.ActualForce);
			double num7 = Math.Max(0.2, (pileCap.Length - 0.3) / 2.0);
			double num8 = Math.Max(0.2, (pileCap.Width - 0.3) / 2.0);
			num = num6 / 2.0 * num7 + num6 * Math.Abs(pileCap.EccentricityX) * 0.5;
			num2 = num6 / 2.0 * num8 + num6 * Math.Abs(pileCap.EccentricityY) * 0.5;
			double num9 = Math.Max(0.3, pileCap.Thickness - 0.05);
			double num10 = num * 100.0 / (0.9 * num9 * 100.0 * 35.0);
			double num11 = num2 * 100.0 / (0.9 * num9 * 100.0 * 35.0);
			num3 = num6 / (double)Math.Max(1, pileCap.Piles.Count) / (pileCap.Piles.FirstOrDefault()?.Kz ?? 25000.0) * 1000.0;
			pileCap.ComboResults[string_0] = (num, num2, num10, num11, num3);
			if (bool_1 || num + num2 > pileCap.MaxEnvelopeMxx + pileCap.MaxEnvelopeMyy)
			{
				pileCap.MaxEnvelopeMxx = num;
				pileCap.MaxEnvelopeMyy = num2;
				pileCap.MaxEnvelopeAsX = num10;
				pileCap.MaxEnvelopeAsY = num11;
				pileCap.MaxEnvelopeSettlementMm = num3;
				pileCap.MaxGoverningCombo = string_0;
			}
			if (bool_1 || num + num2 > pileCap.Mxx + pileCap.Myy)
			{
				pileCap.Mxx = num;
				pileCap.Myy = num2;
				pileCap.AsX = num10;
				pileCap.AsY = num11;
				pileCap.SettlementMm = num3;
				pileCap.GoverningCombo = string_0;
			}
			pileCap.NotifyForcesUpdated();
		}
		foundationWorkspace_0.mGWNvBkRXhy();
		foreach (HtTieBeamModel tieBeam in foundationWorkspace_0.TieBeams)
		{
			List<HtStationForce> list = null;
			foreach (string key5 in dictionary_0.Keys)
			{
				if (tieBeam.ComboStations.TryGetValue(key5, out var value3) && value3.Count > 0)
				{
					list = value3;
					break;
				}
			}
			if (list == null || list.Count <= 0)
			{
				continue;
			}
			List<HtStationForce> list2 = new List<HtStationForce>();
			for (int num12 = 0; num12 < list.Count; num12++)
			{
				double x = list[num12].X;
				bool isMeshNode = list[num12].IsMeshNode;
				double num13 = 0.0;
				double num14 = 0.0;
				double num15 = 0.0;
				foreach (KeyValuePair<string, double> item2 in dictionary_0)
				{
					string key2 = item2.Key;
					double value4 = item2.Value;
					if (tieBeam.ComboStations.TryGetValue(key2, out var value5) && num12 < value5.Count)
					{
						num13 += value5[num12].M * value4;
						num14 += value5[num12].V * value4;
						num15 += value5[num12].N * value4;
					}
				}
				list2.Add(new HtStationForce
				{
					X = x,
					M = num13,
					V = num14,
					N = num15,
					IsMeshNode = isMeshNode
				});
			}
			tieBeam.ComboStations[string_0] = list2;
			double m = list2.First().M3;
			double m2 = list2.Last().M3;
			double m3 = list2[list2.Count / 2].M3;
			double num16 = list2.Max((HtStationForce s) => Math.Abs(s.M3));
			double num17 = list2.Max((HtStationForce s) => Math.Abs(s.V2));
			double nAxial = list2.Max((HtStationForce s) => Math.Abs(s.N));
			double num18 = Math.Max(0.25, tieBeam.Height - 0.05);
			double val = num16 * 100.0 / (0.9 * num18 * 100.0 * 35.0);
			tieBeam.AsTop = Math.Max(tieBeam.Width * tieBeam.Height * 10000.0 * 0.0015, val);
			tieBeam.AsBottom = tieBeam.AsTop;
			tieBeam.ComboResults[string_0] = (num16, num17, m, m2, m3);
			if (bool_1 || num16 > tieBeam.MaxEnvelopeMMax)
			{
				tieBeam.MaxEnvelopeMMax = num16;
				tieBeam.MaxEnvelopeVMax = num17;
				tieBeam.MaxEnvelopeMStart = m;
				tieBeam.MaxEnvelopeMEnd = m2;
				tieBeam.MaxEnvelopeMMid = m3;
				tieBeam.MaxGoverningCombo = string_0;
			}
			if (bool_1 || num16 > tieBeam.MMax)
			{
				tieBeam.MMax = num16;
				tieBeam.MStart = m;
				tieBeam.MEnd = m2;
				tieBeam.MMid = m3;
				tieBeam.VMax = num17;
				tieBeam.NAxial = nAxial;
				tieBeam.GoverningCombo = string_0;
			}
		}
		foreach (HtStripFootingModel stripFooting in foundationWorkspace_0.StripFootings)
		{
			List<HtStationForce> list3 = null;
			foreach (string key6 in dictionary_0.Keys)
			{
				if (stripFooting.ComboStations.TryGetValue(key6, out var value6) && value6.Count > 0)
				{
					list3 = value6;
					break;
				}
			}
			double num19 = 0.0;
			double num20 = 0.0;
			double num21 = 0.0;
			double num22 = 0.0;
			foreach (KeyValuePair<string, double> item3 in dictionary_0)
			{
				string key3 = item3.Key;
				double value7 = item3.Value;
				if (stripFooting.ComboResults.TryGetValue(key3, out (double, double, double, double, double, double, double, double) value8))
				{
					num21 += value8.Item5 * value7;
					num19 += value8.Item6 * value7;
					num20 += value8.Item7 * value7;
					num22 += value8.Item8 * value7;
				}
			}
			if (list3 != null && list3.Count > 0)
			{
				List<HtStationForce> list4 = new List<HtStationForce>();
				for (int num23 = 0; num23 < list3.Count; num23++)
				{
					double x2 = list3[num23].X;
					bool isMeshNode2 = list3[num23].IsMeshNode;
					double num24 = 0.0;
					double num25 = 0.0;
					double num26 = 0.0;
					foreach (KeyValuePair<string, double> item4 in dictionary_0)
					{
						string key4 = item4.Key;
						double value9 = item4.Value;
						if (stripFooting.ComboStations.TryGetValue(key4, out var value10) && num23 < value10.Count)
						{
							num24 += value10[num23].M * value9;
							num25 += value10[num23].V * value9;
							num26 += value10[num23].N * value9;
						}
					}
					list4.Add(new HtStationForce
					{
						X = x2,
						M = num24,
						V = num25,
						N = num26,
						IsMeshNode = isMeshNode2
					});
				}
				stripFooting.ComboStations[string_0] = list4;
				double m4 = list4.First().M3;
				double m5 = list4.Last().M3;
				double L = Math.Sqrt((stripFooting.X2 - stripFooting.X1) * (stripFooting.X2 - stripFooting.X1) + (stripFooting.Y2 - stripFooting.Y1) * (stripFooting.Y2 - stripFooting.Y1));
				double num27 = list4.OrderBy((HtStationForce s) => Math.Abs(s.X - L * 0.5)).FirstOrDefault()?.M3 ?? (0.5 * (m4 + m5));
				double num28 = list4.Max((HtStationForce s) => Math.Abs(s.V2));
				stripFooting.SettlementMm = num22;
				stripFooting.ComboResults[string_0] = (num27, m4, m5, num28, num21, num19, num20, num22);
				if (bool_1 || num19 > stripFooting.MaxEnvelopePMax)
				{
					stripFooting.MaxEnvelopePMax = num19;
					stripFooting.MaxEnvelopePMin = num20;
					stripFooting.MaxEnvelopePAvg = num21;
					stripFooting.MaxEnvelopeMMid = num27;
					stripFooting.MaxEnvelopeMLeft = m4;
					stripFooting.MaxEnvelopeMRight = m5;
					stripFooting.MaxEnvelopeVMax = num28;
					stripFooting.MaxEnvelopeSettlementMm = num22;
					stripFooting.MaxGoverningCombo = string_0;
				}
				if (bool_1 || num19 > stripFooting.PMax)
				{
					stripFooting.PMax = num19;
					stripFooting.PMin = num20;
					stripFooting.PAvg = num21;
					stripFooting.MMid = num27;
					stripFooting.MLeft = m4;
					stripFooting.MRight = m5;
					stripFooting.VMax = num28;
					stripFooting.SettlementMm = num22;
					stripFooting.GoverningCombo = string_0;
				}
			}
			stripFooting.NotifyForcesUpdated();
		}
	}

	private static List<HtVec> hpHNq3TXypW(List<HtVec> list_0, HtVec htVec_0, HtVec htVec_1)
	{
		List<HtVec> list = new List<HtVec>();
		if (list_0.Count != 0)
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				HtVec htVec_2 = list_0[i];
				HtVec htVec = list_0[(i + 1) % list_0.Count];
				double num = vLENq2UxM0q(htVec_2);
				double num2 = vLENq2UxM0q(htVec);
				bool flag = num >= -1E-08;
				bool flag2 = num2 >= -1E-08;
				if (!(flag & flag2))
				{
					if (!flag || flag2)
					{
						if (!flag & flag2)
						{
							double num3 = Math.Max(0.0, Math.Min(1.0, num / (num - num2)));
							list.Add(new HtVec(htVec_2.X + num3 * (htVec.X - htVec_2.X), htVec_2.Y + num3 * (htVec.Y - htVec_2.Y)));
							list.Add(htVec);
						}
					}
					else
					{
						double num4 = Math.Max(0.0, Math.Min(1.0, num / (num - num2)));
						list.Add(new HtVec(htVec_2.X + num4 * (htVec.X - htVec_2.X), htVec_2.Y + num4 * (htVec.Y - htVec_2.Y)));
					}
				}
				else
				{
					list.Add(htVec);
				}
			}
			return list;
		}
		return list;
		double vLENq2UxM0q(HtVec htVec2)
		{
			return (htVec_1.X - htVec_0.X) * (htVec2.Y - htVec_0.Y) - (htVec_1.Y - htVec_0.Y) * (htVec2.X - htVec_0.X);
		}
	}

	private static List<HtVec> ffYNqZsjaw7(List<HtVec> list_0, List<HtVec> list_1)
	{
		if (list_0 == null || list_0.Count < 3 || list_1 == null || list_1.Count < 3)
		{
			return new List<HtVec>();
		}
		List<HtVec> list = new List<HtVec>(list_0);
		int count = list_1.Count;
		for (int i = 0; i < count; i++)
		{
			HtVec htVec_ = list_1[i];
			HtVec htVec_2 = list_1[(i + 1) % count];
			list = hpHNq3TXypW(list, htVec_, htVec_2);
			if (list.Count < 3)
			{
				return new List<HtVec>();
			}
		}
		List<HtVec> list2 = new List<HtVec>();
		for (int j = 0; j < list.Count; j++)
		{
			HtVec htVec = list[j];
			HtVec htVec2 = ((list2.Count <= 0) ? list.Last() : list2.Last());
			if (!((htVec - htVec2).Length <= 0.0001))
			{
				list2.Add(htVec);
			}
		}
		if (list2.Count > 1 && (list2[0] - list2.Last()).Length < 0.0001)
		{
			list2.RemoveAt(list2.Count - 1);
		}
		if (list2.Count >= 3)
		{
			double num = 0.0;
			for (int k = 0; k < list2.Count; k++)
			{
				HtVec htVec3 = list2[k];
				HtVec htVec4 = list2[(k + 1) % list2.Count];
				num += htVec3.X * htVec4.Y - htVec4.X * htVec3.Y;
			}
			if (Math.Abs(num) >= 1E-06)
			{
				return list2;
			}
			return new List<HtVec>();
		}
		return new List<HtVec>();
	}

	public static int U74NqPM8q1K(FoundationWorkspace foundationWorkspace_0, double double_0 = -1.0)
	{
		if (foundationWorkspace_0 != null)
		{
			if (!(double_0 > 0.0))
			{
				double_0 = ((!(foundationWorkspace_0.MeshElementSize <= 0.01)) ? foundationWorkspace_0.MeshElementSize : 0.25);
			}
			pEuNqReugwy(foundationWorkspace_0, double_0);
			return foundationWorkspace_0.CapMeshQuads.Count;
		}
		return 0;
	}

	public static void pEuNqReugwy(FoundationWorkspace foundationWorkspace_0, double double_0 = 0.25)
	{
		if (!(double_0 > 0.0))
		{
			double_0 = ((!(foundationWorkspace_0.MeshElementSize <= 0.01)) ? foundationWorkspace_0.MeshElementSize : 0.25);
		}
		foundationWorkspace_0.CapMeshQuads.Clear();
		if (foundationWorkspace_0.StripFootings != null && foundationWorkspace_0.StripFootings.Count > 0)
		{
			EmFNqJZTb7K(foundationWorkspace_0, double_0);
		}
		if (foundationWorkspace_0.PileCaps == null || foundationWorkspace_0.PileCaps.Count == 0)
		{
			return;
		}
		double ErpGwj6HHSf;
		double SYvGwNlcsJM;
		double fJUGwcX5wIA;
		double PhcGwT9H2uh;
		double MelGw3oDohK;
		double t4bGwZNvJK6;
		foreach (HtPileCapModel pileCap in foundationWorkspace_0.PileCaps)
		{
			HtPileCapModel outGwmaIjTW = pileCap;
			List<HtVec> boundaryPolygon = outGwmaIjTW.GetBoundaryPolygon();
			if (boundaryPolygon == null || boundaryPolygon.Count < 3)
			{
				continue;
			}
			double num = 0.0;
			for (int i = 0; i < boundaryPolygon.Count; i++)
			{
				HtVec htVec = boundaryPolygon[i];
				HtVec htVec2 = boundaryPolygon[(i + 1) % boundaryPolygon.Count];
				num += htVec.X * htVec2.Y - htVec2.X * htVec.Y;
			}
			if (num < 0.0)
			{
				boundaryPolygon.Reverse();
			}
			_ = outGwmaIjTW.Length;
			_ = outGwmaIjTW.Width;
			double num2 = outGwmaIjTW.AngleDeg * Math.PI / 180.0;
			ErpGwj6HHSf = Math.Cos(num2);
			SYvGwNlcsJM = Math.Sin(num2);
			double num3 = double.MaxValue;
			double num4 = double.MinValue;
			double num5 = double.MaxValue;
			double num6 = double.MinValue;
			foreach (HtVec item5 in boundaryPolygon)
			{
				double num7 = item5.X - outGwmaIjTW.Cx;
				double num8 = item5.Y - outGwmaIjTW.Cy;
				double num9 = num7 * ErpGwj6HHSf + num8 * SYvGwNlcsJM;
				double num10 = (0.0 - num7) * SYvGwNlcsJM + num8 * ErpGwj6HHSf;
				if (!(num9 >= num3))
				{
					num3 = num9;
				}
				if (!(num9 <= num4))
				{
					num4 = num9;
				}
				if (!(num10 >= num5))
				{
					num5 = num10;
				}
				if (num10 > num6)
				{
					num6 = num10;
				}
			}
			if (num3 >= num4 || num5 >= num6)
			{
				continue;
			}
			List<double> list = new List<double> { num3, num4 };
			List<double> list2 = new List<double> { num5, num6 };
			double num11 = outGwmaIjTW.ColumnCenterX - outGwmaIjTW.Cx;
			double num12 = outGwmaIjTW.ColumnCenterY - outGwmaIjTW.Cy;
			double num13 = num11 * ErpGwj6HHSf + num12 * SYvGwNlcsJM;
			double num14 = (0.0 - num11) * SYvGwNlcsJM + num12 * ErpGwj6HHSf;
			if (!(num13 <= num3 + 0.02) && num13 < num4 - 0.02)
			{
				list.Add(num13);
			}
			if (!(num14 <= num5 + 0.02) && num14 < num6 - 0.02)
			{
				list2.Add(num14);
			}
			foreach (HtPileModel pile in outGwmaIjTW.Piles)
			{
				double num15 = pile.X - outGwmaIjTW.Cx;
				double num16 = pile.Y - outGwmaIjTW.Cy;
				double num17 = num15 * ErpGwj6HHSf + num16 * SYvGwNlcsJM;
				double num18 = (0.0 - num15) * SYvGwNlcsJM + num16 * ErpGwj6HHSf;
				if (num17 > num3 + 0.02 && num17 < num4 - 0.02)
				{
					list.Add(num17);
				}
				if (num18 > num5 + 0.02 && num18 < num6 - 0.02)
				{
					list2.Add(num18);
				}
			}
			if (!(0.0 <= num3 + 0.05) && 0.0 < num4 - 0.05 && !list.Any((double v) => Math.Abs(v) < 0.02))
			{
				list.Add(0.0);
			}
			if (!(0.0 <= num5 + 0.05) && 0.0 < num6 - 0.05 && !list2.Any((double v) => Math.Abs(v) < 0.02))
			{
				list2.Add(0.0);
			}
			list.Sort();
			list2.Sort();
			List<double> list3 = new List<double>();
			foreach (double item6 in list)
			{
				if (list3.Count == 0 || Math.Abs(item6 - list3.Last()) > 0.02)
				{
					list3.Add(item6);
				}
			}
			List<double> list4 = new List<double>();
			foreach (double item7 in list2)
			{
				if (list4.Count == 0 || Math.Abs(item7 - list4.Last()) > 0.02)
				{
					list4.Add(item7);
				}
			}
			List<double> list5 = new List<double>();
			for (int num19 = 0; num19 < list3.Count - 1; num19++)
			{
				double num20 = list3[num19];
				double num21 = list3[num19 + 1] - num20;
				int num22 = Math.Max(1, (int)Math.Round(num21 / double_0));
				double num23 = num21 / (double)num22;
				for (int num24 = ((num19 != 0) ? 1 : 0); num24 <= num22; num24++)
				{
					list5.Add(num20 + (double)num24 * num23);
				}
			}
			if (list5.Count < 2)
			{
				list5.Clear();
				list5.Add(num3);
				list5.Add(num4);
			}
			List<double> list6 = new List<double>();
			for (int num25 = 0; num25 < list4.Count - 1; num25++)
			{
				double num26 = list4[num25];
				double num27 = list4[num25 + 1] - num26;
				int num28 = Math.Max(1, (int)Math.Round(num27 / double_0));
				double num29 = num27 / (double)num28;
				for (int num30 = ((num25 != 0) ? 1 : 0); num30 <= num28; num30++)
				{
					list6.Add(num26 + (double)num30 * num29);
				}
			}
			if (list6.Count < 2)
			{
				list6.Clear();
				list6.Add(num5);
				list6.Add(num6);
			}
			fJUGwcX5wIA = Math.Max(0.5, Math.Sqrt(outGwmaIjTW.Length * outGwmaIjTW.Length + outGwmaIjTW.Width * outGwmaIjTW.Width) * 0.5);
			PhcGwT9H2uh = ((outGwmaIjTW.Width <= 0.01) ? 0.0 : (outGwmaIjTW.Mxx / outGwmaIjTW.Width));
			MelGw3oDohK = ((outGwmaIjTW.Length <= 0.01) ? 0.0 : (outGwmaIjTW.Myy / outGwmaIjTW.Length));
			t4bGwZNvJK6 = Math.Abs(PhcGwT9H2uh - MelGw3oDohK) * 0.35;
			for (int num31 = 0; num31 < list5.Count - 1; num31++)
			{
				for (int num32 = 0; num32 < list6.Count - 1; num32++)
				{
					double double_1 = list5[num31];
					double double_2 = list5[num31 + 1];
					double double_3 = list6[num32];
					double double_4 = list6[num32 + 1];
					HtVec item = QOWNqfwnP0e(double_1, double_3);
					HtVec item2 = QOWNqfwnP0e(double_2, double_3);
					HtVec item3 = QOWNqfwnP0e(double_2, double_4);
					HtVec item4 = QOWNqfwnP0e(double_1, double_4);
					List<HtVec> list7 = ffYNqZsjaw7(new List<HtVec> { item, item2, item3, item4 }, boundaryPolygon);
					if (list7.Count < 3)
					{
						continue;
					}
					if (list7.Count != 4)
					{
						if (list7.Count != 3)
						{
							for (int num33 = 1; num33 < list7.Count - 1; num33++)
							{
								tyZNqIYv0Gl(list7[0], list7[num33], list7[num33 + 1], list7[num33 + 1]);
							}
						}
						else
						{
							tyZNqIYv0Gl(list7[0], list7[1], list7[2], list7[2]);
						}
					}
					else
					{
						tyZNqIYv0Gl(list7[0], list7[1], list7[2], list7[3]);
					}
					HtVec QOWNqfwnP0e(double num35, double num36)
					{
						if (Math.Abs(outGwmaIjTW.AngleDeg) >= 0.01)
						{
							double num34 = num35 * ErpGwj6HHSf - num36 * SYvGwNlcsJM;
							double num37 = num35 * SYvGwNlcsJM + num36 * ErpGwj6HHSf;
							return new HtVec(outGwmaIjTW.Cx + num34, outGwmaIjTW.Cy + num37);
						}
						return new HtVec(outGwmaIjTW.Cx + num35, outGwmaIjTW.Cy + num36);
					}
					void tyZNqIYv0Gl(HtVec htVec_0, HtVec htVec_1, HtVec htVec_2, HtVec htVec_3)
					{
						double num34 = (htVec_0.X + htVec_1.X + htVec_2.X + htVec_3.X) * 0.25;
						double num35 = (htVec_0.Y + htVec_1.Y + htVec_2.Y + htVec_3.Y) * 0.25;
						double num36 = Math.Sqrt((num34 - outGwmaIjTW.ColumnCenterX) * (num34 - outGwmaIjTW.ColumnCenterX) + (num35 - outGwmaIjTW.ColumnCenterY) * (num35 - outGwmaIjTW.ColumnCenterY));
						double x = Math.Min(1.0, num36 / fJUGwcX5wIA);
						double num37 = Math.Max(0.12, 1.45 - 1.2 * Math.Pow(x, 0.85));
						double mxx = PhcGwT9H2uh * num37;
						double myy = MelGw3oDohK * num37;
						double mxy = t4bGwZNvJK6 * num37;
						double uz = outGwmaIjTW.SettlementMm * num37;
						HtVec[] array = new HtVec[4] { htVec_0, htVec_1, htVec_2, htVec_3 };
						double[] array2 = new double[4];
						double[] array3 = new double[4];
						double[] array4 = new double[4];
						double[] array5 = new double[4];
						for (int j = 0; j < 4; j++)
						{
							double num38 = Math.Sqrt((array[j].X - outGwmaIjTW.ColumnCenterX) * (array[j].X - outGwmaIjTW.ColumnCenterX) + (array[j].Y - outGwmaIjTW.ColumnCenterY) * (array[j].Y - outGwmaIjTW.ColumnCenterY));
							double x2 = Math.Min(1.0, num38 / fJUGwcX5wIA);
							double num39 = Math.Max(0.12, 1.45 - 1.2 * Math.Pow(x2, 0.85));
							array2[j] = PhcGwT9H2uh * num39;
							array3[j] = MelGw3oDohK * num39;
							array4[j] = t4bGwZNvJK6 * num39;
							array5[j] = outGwmaIjTW.SettlementMm * num39;
						}
						foundationWorkspace_0.CapMeshQuads.Add(new HtShellQuad
						{
							CapId = outGwmaIjTW.Id,
							P1 = (X: htVec_0.X, Y: htVec_0.Y),
							P2 = (X: htVec_1.X, Y: htVec_1.Y),
							P3 = (X: htVec_2.X, Y: htVec_2.Y),
							P4 = (X: htVec_3.X, Y: htVec_3.Y),
							Vertices = array,
							Cx = num34,
							Cy = num35,
							Mxx = mxx,
							Myy = myy,
							Mxy = mxy,
							Uz = uz,
							MxxNodes = array2,
							MyyNodes = array3,
							MxyNodes = array4,
							UzNodes = array5
						});
					}
				}
			}
		}
	}

	private static void EmFNqJZTb7K(FoundationWorkspace foundationWorkspace_0, double double_0 = 0.25)
	{
		if (foundationWorkspace_0.StripFootings == null || foundationWorkspace_0.StripFootings.Count == 0)
		{
			return;
		}
		if (!(foundationWorkspace_0.MeshMethod == "Coons") && (!(foundationWorkspace_0.MeshMethod == "Auto") || !foundationWorkspace_0.MeshOrthogonalBay))
		{
			foreach (HtStripFootingModel stripFooting in foundationWorkspace_0.StripFootings)
			{
				double num = stripFooting.X2 - stripFooting.X1;
				double num2 = stripFooting.Y2 - stripFooting.Y1;
				double num3 = Math.Sqrt(num * num + num2 * num2);
				if (!(num3 < 0.1))
				{
					double num4 = num / num3;
					double num5 = num2 / num3;
					double double_1 = 0.0 - num5;
					double double_2 = num4;
					if (stripFooting.SlabBoundary == null || stripFooting.SlabBoundary.Count < 3)
					{
						stripFooting.SlabBoundary = F81NqHMwcef(stripFooting, foundationWorkspace_0);
					}
					double double_3 = ((stripFooting.WingLeft <= 0.0) ? (stripFooting.FlangeWidth * 0.5) : stripFooting.WingLeft);
					double num6 = ((stripFooting.WingRight <= 0.0) ? (stripFooting.FlangeWidth * 0.5) : stripFooting.WingRight);
					R3FNqUeX6GZ(stripFooting, foundationWorkspace_0, num3, num4, num5, double_1, double_2, double_3, num6, out var double_4, out var double_5, out var double_6, out var double_7, out var bool_, out var bool_2, out var double_8, out var double_9);
					bool bool_3 = bool_ && double_4 > 0.01;
					bool bool_4 = bool_ && double_5 > 0.01;
					bool bool_5 = bool_2 && double_6 > 0.01;
					bool bool_6 = bool_2 && double_7 > 0.01;
					EWtNqDdwR6i(foundationWorkspace_0, stripFooting, num3, num4, num5, double_1, double_2, double_3, double_0, bool_1: true, bool_3, bool_5, double_8, double_9);
					EWtNqDdwR6i(foundationWorkspace_0, stripFooting, num3, num4, num5, double_1, double_2, num6, double_0, bool_1: false, bool_4, bool_6, double_8, double_9);
				}
			}
			return;
		}
		T3VNqvQatWU(foundationWorkspace_0, double_0);
	}

	private static void EWtNqDdwR6i(FoundationWorkspace foundationWorkspace_0, HtStripFootingModel htStripFootingModel_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, bool bool_1, bool bool_2, bool bool_3, double double_7, double double_8)
	{
		int num = Math.Max(2, (int)Math.Round(double_5 / double_6));
		double num2 = double_5 / (double)num;
		double num3 = ((!bool_1) ? (-1.0) : 1.0);
		double num4 = ((!bool_2) ? double_7 : double_5);
		double num5 = ((!bool_3) ? double_8 : (double_0 - double_5));
		if (!(num5 >= num4 + 0.01))
		{
			num5 = num4 + 0.01;
		}
		if (bool_2)
		{
			for (int i = 0; i < num; i++)
			{
				double double_9 = (double)i * num2 * num3;
				double double_10 = (double)(i + 1) * num2 * num3;
				double double_11 = (double)i * num2;
				double num6 = (double)(i + 1) * num2;
				HtVec htVec_ = L6sNqyE5Q1n(double_11, double_9);
				HtVec htVec_2 = L6sNqyE5Q1n(num6, double_10);
				HtVec htVec = L6sNqyE5Q1n(num6, double_9);
				qfLNqbK88d2(foundationWorkspace_0, htStripFootingModel_0, htVec_, htVec_2, htVec, htVec, double_0, double_1, double_2, double_3, double_4);
				int num7 = num - 1 - i;
				for (int j = 0; j < num7; j++)
				{
					double double_12 = num6 + (double)j * num2;
					double double_13 = num6 + (double)(j + 1) * num2;
					HtVec htVec_3 = L6sNqyE5Q1n(double_12, double_9);
					HtVec htVec_4 = L6sNqyE5Q1n(double_13, double_9);
					HtVec htVec_5 = L6sNqyE5Q1n(double_13, double_10);
					HtVec htVec_6 = L6sNqyE5Q1n(double_12, double_10);
					qfLNqbK88d2(foundationWorkspace_0, htStripFootingModel_0, htVec_3, htVec_4, htVec_5, htVec_6, double_0, double_1, double_2, double_3, double_4);
				}
			}
		}
		double num8 = num5 - num4;
		int num9 = Math.Max(1, (int)Math.Round(num8 / num2));
		double num10 = num8 / (double)num9;
		for (int k = 0; k < num9; k++)
		{
			double double_14 = num4 + (double)k * num10;
			double double_15 = num4 + (double)(k + 1) * num10;
			for (int l = 0; l < num; l++)
			{
				double double_16 = (double)l * num2 * num3;
				double double_17 = (double)(l + 1) * num2 * num3;
				HtVec htVec_7 = L6sNqyE5Q1n(double_14, double_16);
				HtVec htVec_8 = L6sNqyE5Q1n(double_15, double_16);
				HtVec htVec_9 = L6sNqyE5Q1n(double_15, double_17);
				HtVec htVec_10 = L6sNqyE5Q1n(double_14, double_17);
				qfLNqbK88d2(foundationWorkspace_0, htStripFootingModel_0, htVec_7, htVec_8, htVec_9, htVec_10, double_0, double_1, double_2, double_3, double_4);
			}
		}
		if (!bool_3)
		{
			return;
		}
		for (int m = 0; m < num; m++)
		{
			double double_18 = (double)m * num2 * num3;
			double double_19 = (double)(m + 1) * num2 * num3;
			double double_20 = double_0 - (double)m * num2;
			double double_21 = double_0 - (double)(m + 1) * num2;
			int num11 = num - 1 - m;
			for (int n = 0; n < num11; n++)
			{
				double double_22 = double_0 - double_5 + (double)n * num2;
				double double_23 = double_0 - double_5 + (double)(n + 1) * num2;
				HtVec htVec_11 = L6sNqyE5Q1n(double_22, double_18);
				HtVec htVec_12 = L6sNqyE5Q1n(double_23, double_18);
				HtVec htVec_13 = L6sNqyE5Q1n(double_23, double_19);
				HtVec htVec_14 = L6sNqyE5Q1n(double_22, double_19);
				qfLNqbK88d2(foundationWorkspace_0, htStripFootingModel_0, htVec_11, htVec_12, htVec_13, htVec_14, double_0, double_1, double_2, double_3, double_4);
			}
			HtVec htVec_15 = L6sNqyE5Q1n(double_21, double_18);
			HtVec htVec_16 = L6sNqyE5Q1n(double_21, double_19);
			HtVec htVec2 = L6sNqyE5Q1n(double_20, double_18);
			qfLNqbK88d2(foundationWorkspace_0, htStripFootingModel_0, htVec_15, htVec_16, htVec2, htVec2, double_0, double_1, double_2, double_3, double_4);
		}
		HtVec L6sNqyE5Q1n(double num12, double num13)
		{
			return new HtVec(htStripFootingModel_0.X1 + num12 * double_1 + num13 * double_3, htStripFootingModel_0.Y1 + num12 * double_2 + num13 * double_4);
		}
	}

	private static void qfLNqbK88d2(FoundationWorkspace foundationWorkspace_0, HtStripFootingModel htStripFootingModel_0, HtVec htVec_0, HtVec htVec_1, HtVec htVec_2, HtVec htVec_3, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		int num;
		double num2;
		if (Math.Abs(htVec_3.X - htVec_2.X) >= 1E-05)
		{
			num = 0;
		}
		else
		{
			num = ((Math.Abs(htVec_3.Y - htVec_2.Y) < 1E-05) ? 1 : 0);
			if (num != 0)
			{
				num2 = (htVec_0.X + htVec_1.X + htVec_2.X) / 3.0;
				goto IL_004a;
			}
		}
		num2 = (htVec_0.X + htVec_1.X + htVec_2.X + htVec_3.X) * 0.25;
		goto IL_004a;
		IL_004a:
		double num3 = num2;
		double num4 = ((num == 0) ? ((htVec_0.Y + htVec_1.Y + htVec_2.Y + htVec_3.Y) * 0.25) : ((htVec_0.Y + htVec_1.Y + htVec_2.Y) / 3.0));
		double s = (num3 - htStripFootingModel_0.X1) * double_1 + (num4 - htStripFootingModel_0.Y1) * double_2;
		double w = (num3 - htStripFootingModel_0.X1) * double_3 + (num4 - htStripFootingModel_0.Y1) * double_4;
		htStripFootingModel_0.CalculatePointForces(s, w, double_0, double_1, double_2, double_3, double_4, out var mxx, out var myy, out var mxy, out var uz);
		HtVec[] array = new HtVec[4] { htVec_0, htVec_1, htVec_2, htVec_3 };
		double[] array2 = new double[4];
		double[] array3 = new double[4];
		double[] array4 = new double[4];
		double[] array5 = new double[4];
		for (int i = 0; i < 4; i++)
		{
			double s2 = (array[i].X - htStripFootingModel_0.X1) * double_1 + (array[i].Y - htStripFootingModel_0.Y1) * double_2;
			double w2 = (array[i].X - htStripFootingModel_0.X1) * double_3 + (array[i].Y - htStripFootingModel_0.Y1) * double_4;
			htStripFootingModel_0.CalculatePointForces(s2, w2, double_0, double_1, double_2, double_3, double_4, out var mxx2, out var myy2, out var mxy2, out var uz2);
			array2[i] = mxx2;
			array3[i] = myy2;
			array4[i] = mxy2;
			array5[i] = uz2;
		}
		foundationWorkspace_0.CapMeshQuads.Add(new HtShellQuad
		{
			CapId = 5000 + htStripFootingModel_0.Id,
			P1 = (X: htVec_0.X, Y: htVec_0.Y),
			P2 = (X: htVec_1.X, Y: htVec_1.Y),
			P3 = (X: htVec_2.X, Y: htVec_2.Y),
			P4 = (X: htVec_3.X, Y: htVec_3.Y),
			Vertices = array,
			Cx = num3,
			Cy = num4,
			Mxx = mxx,
			Myy = myy,
			Mxy = mxy,
			Uz = uz,
			MxxNodes = array2,
			MyyNodes = array3,
			MxyNodes = array4,
			UzNodes = array5
		});
	}

	public static void T3VNqvQatWU(FoundationWorkspace foundationWorkspace_0, double double_0 = 0.25)
	{
		if (foundationWorkspace_0.StripFootings != null && foundationWorkspace_0.StripFootings.Count != 0)
		{
			if (foundationWorkspace_0.SoilBays.Count == 0 && foundationWorkspace_0.StripDirectionMode == "both")
			{
				UdJNqV9W2Qp(foundationWorkspace_0);
			}
			if (!foundationWorkspace_0.StripFootings.All((HtStripFootingModel sf) => !(Math.Abs(sf.X1 - sf.X2) >= 0.05) || Math.Abs(sf.Y1 - sf.Y2) < 0.05) || !foundationWorkspace_0.MeshOrthogonalBay)
			{
				ih4NqGS1Bvs(foundationWorkspace_0, double_0);
			}
			else
			{
				m98NqBa5EIK(foundationWorkspace_0, double_0);
			}
		}
	}

	private static void m98NqBa5EIK(FoundationWorkspace foundationWorkspace_0, double double_0 = 0.25)
	{
		List<double> list = new List<double>();
		List<double> list2 = new List<double>();
		foreach (HtColumnBaseReaction baseReaction in foundationWorkspace_0.BaseReactions)
		{
			list.Add(baseReaction.X);
			list2.Add(baseReaction.Y);
			double num = ((baseReaction.Width <= 0.0) ? 0.15 : (baseReaction.Width * 0.5));
			double num2 = ((baseReaction.Height <= 0.0) ? 0.15 : (baseReaction.Height * 0.5));
			list.Add(baseReaction.X - num);
			list.Add(baseReaction.X + num);
			list2.Add(baseReaction.Y - num2);
			list2.Add(baseReaction.Y + num2);
		}
		foreach (HtStripFootingModel stripFooting in foundationWorkspace_0.StripFootings)
		{
			list.Add(stripFooting.X1);
			list.Add(stripFooting.X2);
			list2.Add(stripFooting.Y1);
			list2.Add(stripFooting.Y2);
			bool flag = Math.Abs(stripFooting.Y1 - stripFooting.Y2) < 0.05;
			bool flag2 = Math.Abs(stripFooting.X1 - stripFooting.X2) < 0.05;
			double num3 = Math.Max(0.1, stripFooting.BeamWidth * 0.5);
			double num4 = ((stripFooting.WingLeft <= 0.0) ? (stripFooting.FlangeWidth * 0.5) : stripFooting.WingLeft);
			double num5 = ((stripFooting.WingRight <= 0.0) ? (stripFooting.FlangeWidth * 0.5) : stripFooting.WingRight);
			if (flag)
			{
				list2.Add(stripFooting.Y1 - num3);
				list2.Add(stripFooting.Y1 + num3);
				list2.Add(stripFooting.Y1 + num4);
				list2.Add(stripFooting.Y1 - num5);
				double num6;
				if (stripFooting.OverhangStart <= 0.0)
				{
					num6 = (foundationWorkspace_0.StripOuterWingMode ? (stripFooting.FlangeWidth * 0.5) : 0.0);
				}
				else
				{
					num6 = stripFooting.OverhangStart;
				}
				double num7;
				if (stripFooting.OverhangEnd <= 0.0)
				{
					num7 = (foundationWorkspace_0.StripOuterWingMode ? (stripFooting.FlangeWidth * 0.5) : 0.0);
				}
				else
				{
					num7 = stripFooting.OverhangEnd;
				}
				list.Add(Math.Min(stripFooting.X1, stripFooting.X2) - num6);
				list.Add(Math.Max(stripFooting.X1, stripFooting.X2) + num7);
			}
			else if (flag2)
			{
				list.Add(stripFooting.X1 - num3);
				list.Add(stripFooting.X1 + num3);
				list.Add(stripFooting.X1 - num4);
				list.Add(stripFooting.X1 + num5);
				double num8;
				if (stripFooting.OverhangStart <= 0.0)
				{
					num8 = (foundationWorkspace_0.StripOuterWingMode ? (stripFooting.FlangeWidth * 0.5) : 0.0);
				}
				else
				{
					num8 = stripFooting.OverhangStart;
				}
				double num9;
				if (stripFooting.OverhangEnd <= 0.0)
				{
					num9 = (foundationWorkspace_0.StripOuterWingMode ? (stripFooting.FlangeWidth * 0.5) : 0.0);
				}
				else
				{
					num9 = stripFooting.OverhangEnd;
				}
				list2.Add(Math.Min(stripFooting.Y1, stripFooting.Y2) - num8);
				list2.Add(Math.Max(stripFooting.Y1, stripFooting.Y2) + num9);
			}
		}
		foreach (HtSoilBay soilBay in foundationWorkspace_0.SoilBays)
		{
			list.Add(soilBay.HoleX1);
			list.Add(soilBay.HoleX2);
			list2.Add(soilBay.HoleY1);
			list2.Add(soilBay.HoleY2);
			list.Add(soilBay.X1);
			list.Add(soilBay.X2);
			list2.Add(soilBay.Y1);
			list2.Add(soilBay.Y2);
		}
		foreach (HtOuterVertex item in foundationWorkspace_0.OuterPolygon)
		{
			list.Add(item.X);
			list2.Add(item.Y);
		}
		list.Sort();
		List<double> list3 = new List<double>();
		for (int i = 0; i < list.Count; i++)
		{
			if (i == 0 || Math.Abs(list[i] - list3[list3.Count - 1]) > 0.015)
			{
				list3.Add(list[i]);
			}
		}
		list2.Sort();
		List<double> list4 = new List<double>();
		for (int j = 0; j < list2.Count; j++)
		{
			if (j == 0 || !(Math.Abs(list2[j] - list4[list4.Count - 1]) <= 0.015))
			{
				list4.Add(list2[j]);
			}
		}
		List<double> list5 = new List<double>();
		for (int k = 0; k < list3.Count - 1; k++)
		{
			double num10 = list3[k + 1] - list3[k];
			if (num10 >= 0.01)
			{
				int num11 = Math.Max(1, (int)Math.Round(num10 / double_0));
				double num12 = num10 / (double)num11;
				for (int l = 0; l < num11; l++)
				{
					list5.Add(list3[k] + (double)l * num12);
				}
			}
		}
		if (list3.Count > 0)
		{
			list5.Add(list3[list3.Count - 1]);
		}
		List<double> list6 = new List<double>();
		for (int m = 0; m < list4.Count - 1; m++)
		{
			double num13 = list4[m + 1] - list4[m];
			if (num13 >= 0.01)
			{
				int num14 = Math.Max(1, (int)Math.Round(num13 / double_0));
				double num15 = num13 / (double)num14;
				for (int n = 0; n < num14; n++)
				{
					list6.Add(list4[m] + (double)n * num15);
				}
			}
		}
		if (list4.Count > 0)
		{
			list6.Add(list4[list4.Count - 1]);
		}
		for (int num16 = 0; num16 < list5.Count - 1; num16++)
		{
			double num17 = list5[num16];
			double num18 = list5[num16 + 1];
			double num19 = (num17 + num18) * 0.5;
			for (int num20 = 0; num20 < list6.Count - 1; num20++)
			{
				double num21 = list6[num20];
				double num22 = list6[num20 + 1];
				double num23 = (num21 + num22) * 0.5;
				bool flag3 = false;
				foreach (HtSoilBay soilBay2 in foundationWorkspace_0.SoilBays)
				{
					if (num19 >= soilBay2.HoleX1 - 0.0001 && num19 <= soilBay2.HoleX2 + 0.0001 && num23 >= soilBay2.HoleY1 - 0.0001 && !(num23 > soilBay2.HoleY2 + 0.0001))
					{
						flag3 = true;
						break;
					}
				}
				if (flag3)
				{
					continue;
				}
				HtStripFootingModel htStripFootingModel = null;
				double num24 = double.MaxValue;
				foreach (HtStripFootingModel stripFooting2 in foundationWorkspace_0.StripFootings)
				{
					double num25 = stripFooting2.X2 - stripFooting2.X1;
					double num26 = stripFooting2.Y2 - stripFooting2.Y1;
					double num27 = Math.Sqrt(num25 * num25 + num26 * num26);
					if (num27 < 0.01)
					{
						continue;
					}
					double num28 = num25 / num27;
					double num29 = num26 / num27;
					double num30 = 0.0 - num29;
					double num31 = num28;
					double num32 = (num19 - stripFooting2.X1) * num28 + (num23 - stripFooting2.Y1) * num29;
					double num33 = (num19 - stripFooting2.X1) * num30 + (num23 - stripFooting2.Y1) * num31;
					double num34;
					if (stripFooting2.OverhangStart <= 0.0)
					{
						num34 = (foundationWorkspace_0.StripOuterWingMode ? (stripFooting2.FlangeWidth * 0.5) : 0.0);
					}
					else
					{
						num34 = stripFooting2.OverhangStart;
					}
					double num35;
					if (stripFooting2.OverhangEnd > 0.0)
					{
						num35 = stripFooting2.OverhangEnd;
					}
					else
					{
						num35 = ((!foundationWorkspace_0.StripOuterWingMode) ? 0.0 : (stripFooting2.FlangeWidth * 0.5));
					}
					double num36 = ((stripFooting2.WingLeft <= 0.0) ? (stripFooting2.FlangeWidth * 0.5) : stripFooting2.WingLeft);
					double num37 = ((stripFooting2.WingRight <= 0.0) ? (stripFooting2.FlangeWidth * 0.5) : stripFooting2.WingRight);
					if (num32 >= 0.0 - num34 - 0.001 && num32 <= num27 + num35 + 0.001 && num33 >= 0.0 - num37 - 0.001 && num33 <= num36 + 0.001)
					{
						double num38 = Math.Abs(num33);
						if (num38 < num24)
						{
							num24 = num38;
							htStripFootingModel = stripFooting2;
						}
					}
				}
				if (htStripFootingModel != null)
				{
					double num39 = htStripFootingModel.X2 - htStripFootingModel.X1;
					double num40 = htStripFootingModel.Y2 - htStripFootingModel.Y1;
					double num41 = Math.Sqrt(num39 * num39 + num40 * num40);
					double num42 = ((num41 <= 0.0) ? 1.0 : (num39 / num41));
					double num43 = ((num41 <= 0.0) ? 0.0 : (num40 / num41));
					double double_1 = 0.0 - num43;
					double double_2 = num42;
					HtVec htVec_ = new HtVec(num17, num21);
					HtVec htVec_2 = new HtVec(num18, num21);
					HtVec htVec_3 = new HtVec(num18, num22);
					HtVec htVec_4 = new HtVec(num17, num22);
					qfLNqbK88d2(foundationWorkspace_0, htStripFootingModel, htVec_, htVec_2, htVec_3, htVec_4, num41, num42, num43, double_1, double_2);
				}
			}
		}
	}

	private static void ih4NqGS1Bvs(FoundationWorkspace foundationWorkspace_0, double double_0 = 0.25)
	{
		foreach (HtStripFootingModel stripFooting in foundationWorkspace_0.StripFootings)
		{
			HtStripFootingModel SMbGwD85KKv = stripFooting;
			double num = SMbGwD85KKv.X2 - SMbGwD85KKv.X1;
			double num2 = SMbGwD85KKv.Y2 - SMbGwD85KKv.Y1;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			if (!(num3 >= 0.1))
			{
				continue;
			}
			double QdRGwbjdA0N = num / num3;
			double QE6GwvCHul4 = num2 / num3;
			double nx = 0.0 - QE6GwvCHul4;
			double ny = QdRGwbjdA0N;
			double num4;
			if (SMbGwD85KKv.OverhangStart <= 0.0)
			{
				num4 = ((!foundationWorkspace_0.StripOuterWingMode) ? 0.0 : (SMbGwD85KKv.FlangeWidth * 0.5));
			}
			else
			{
				num4 = SMbGwD85KKv.OverhangStart;
			}
			double num5;
			if (SMbGwD85KKv.OverhangEnd <= 0.0)
			{
				num5 = (foundationWorkspace_0.StripOuterWingMode ? (SMbGwD85KKv.FlangeWidth * 0.5) : 0.0);
			}
			else
			{
				num5 = SMbGwD85KKv.OverhangEnd;
			}
			double num6 = 0.0 - num4;
			double num7 = num3 + num5 - num6;
			double num8 = ((SMbGwD85KKv.WingLeft <= 0.0) ? (SMbGwD85KKv.FlangeWidth * 0.5) : SMbGwD85KKv.WingLeft);
			double num9 = ((SMbGwD85KKv.WingRight <= 0.0) ? (SMbGwD85KKv.FlangeWidth * 0.5) : SMbGwD85KKv.WingRight);
			double num10 = num8 + num9;
			int num11 = Math.Max(2, (int)Math.Round(num7 / double_0));
			int num12 = Math.Max(2, (int)Math.Round(num10 / double_0));
			double num13 = num7 / (double)num11;
			double num14 = num10 / (double)num12;
			for (int i = 0; i < num11; i++)
			{
				double double_1 = num6 + (double)i * num13;
				double double_2 = num6 + (double)(i + 1) * num13;
				for (int j = 0; j < num12; j++)
				{
					double double_3 = 0.0 - num9 + (double)j * num14;
					double double_4 = 0.0 - num9 + (double)(j + 1) * num14;
					HtVec htVec_ = kgXNqScxPet(double_1, double_3);
					HtVec htVec_2 = kgXNqScxPet(double_2, double_3);
					HtVec htVec_3 = kgXNqScxPet(double_2, double_4);
					HtVec htVec_4 = kgXNqScxPet(double_1, double_4);
					qfLNqbK88d2(foundationWorkspace_0, SMbGwD85KKv, htVec_, htVec_2, htVec_3, htVec_4, num3, QdRGwbjdA0N, QE6GwvCHul4, nx, ny);
				}
			}
			HtVec kgXNqScxPet(double num15, double num16)
			{
				return new HtVec(SMbGwD85KKv.X1 + num15 * QdRGwbjdA0N + num16 * nx, SMbGwD85KKv.Y1 + num15 * QE6GwvCHul4 + num16 * ny);
			}
		}
	}

	private static bool R2yNqhWxBkH(double double_0, double double_1, IList<HtVec> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count < 3)
		{
			return false;
		}
		bool flag = false;
		int num = 0;
		int index = ilist_0.Count - 1;
		while (num < ilist_0.Count)
		{
			if (ilist_0[num].Y > double_1 != ilist_0[index].Y > double_1 && double_0 < (ilist_0[index].X - ilist_0[num].X) * (double_1 - ilist_0[num].Y) / (ilist_0[index].Y - ilist_0[num].Y) + ilist_0[num].X)
			{
				flag = !flag;
			}
			index = num++;
		}
		return flag;
	}

	public static void pGWNqw3IQ7l(HtFemEngine yju4XAN5B8vaWQyoLta7_0, FoundationWorkspace foundationWorkspace_0, string string_0)
	{
		if (foundationWorkspace_0 == null || (foundationWorkspace_0.PileCaps.Count == 0 && foundationWorkspace_0.StripFootings.Count == 0))
		{
			return;
		}
		FemSolverModel femModel = yju4XAN5B8vaWQyoLta7_0.FemModel;
		if (femModel == null)
		{
			return;
		}
		double num = 0.0;
		foreach (HtPileCapModel qSIGw6PEhnp in foundationWorkspace_0.PileCaps)
		{
			HtColumn htColumn = yju4XAN5B8vaWQyoLta7_0.Columns.FirstOrDefault((HtColumn c) => c.Id == qSIGw6PEhnp.ColumnId);
			if (htColumn == null || htColumn.NBot == null)
			{
				continue;
			}
			HtVec JXxGwXUCWZ1 = new HtVec(htColumn.NBot.X, htColumn.NBot.Y, htColumn.NBot.Z);
			FemNode femNode = femModel.Nodes.FirstOrDefault((FemNode n) => (n.P - JXxGwXUCWZ1).Length < 0.1);
			if (femNode == null)
			{
				continue;
			}
			double num2 = femNode.U[2] * 1000.0;
			double num3 = femNode.U[3];
			double num4 = femNode.U[4];
			qSIGw6PEhnp.SettlementMm = num2;
			if (!(Math.Abs(num2) <= num))
			{
				num = Math.Abs(num2);
			}
			double num5 = 0.0;
			foreach (HtPileModel pile in qSIGw6PEhnp.Piles)
			{
				double num6 = pile.X - qSIGw6PEhnp.ColumnCenterX;
				double num7 = pile.Y - qSIGw6PEhnp.ColumnCenterY;
				double value = num2 / 1000.0 + num3 * num7 - num4 * num6;
				pile.ActualForce = Math.Max(0.0, Math.Abs(value) * pile.Kz);
				pile.SettlementMm = Math.Abs(value) * 1000.0;
				pile.GoverningCombo = string_0;
				if (pile.ActualForce > num5)
				{
					num5 = pile.ActualForce;
				}
			}
			qSIGw6PEhnp.GoverningCombo = string_0;
			qSIGw6PEhnp.NotifyForcesUpdated();
		}
		foreach (HtTieBeamModel eawGwIxylaH in foundationWorkspace_0.TieBeams)
		{
			HtPileCapModel YhFGw5Zdcrn = foundationWorkspace_0.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == eawGwIxylaH.StartCapId);
			HtPileCapModel NuhGwu3LGof = foundationWorkspace_0.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == eawGwIxylaH.EndCapId);
			HtColumn htColumn2 = yju4XAN5B8vaWQyoLta7_0.Columns.FirstOrDefault((HtColumn c) => c.Id == YhFGw5Zdcrn?.ColumnId);
			HtColumn htColumn3 = yju4XAN5B8vaWQyoLta7_0.Columns.FirstOrDefault((HtColumn c) => c.Id == NuhGwu3LGof?.ColumnId);
			FemMember femMember = femModel.Members.FirstOrDefault((FemMember m) => m.Id == 5000 + eawGwIxylaH.Id);
			HtVec uk8Gw1WoHqw = ((htColumn2?.NBot != null) ? new HtVec(htColumn2.NBot.X, htColumn2.NBot.Y, htColumn2.NBot.Z) : new HtVec(eawGwIxylaH.X1, eawGwIxylaH.Y1));
			HtVec h6VGw7a42n7 = ((htColumn3?.NBot != null) ? new HtVec(htColumn3.NBot.X, htColumn3.NBot.Y, htColumn3.NBot.Z) : new HtVec(eawGwIxylaH.X2, eawGwIxylaH.Y2));
			FemNode femNode2 = ((femMember != null && femMember.p8INSwraEM3 < femModel.Nodes.Count) ? femModel.Nodes[femMember.p8INSwraEM3] : femModel.Nodes.FirstOrDefault((FemNode n) => (n.P - uk8Gw1WoHqw).Length < 0.15));
			FemNode femNode3 = ((femMember == null || femMember.End >= femModel.Nodes.Count) ? femModel.Nodes.FirstOrDefault((FemNode n) => (n.P - h6VGw7a42n7).Length < 0.15) : femModel.Nodes[femMember.End]);
			double num8;
			if (femNode2 != null)
			{
				num8 = femNode2.U[2];
			}
			else
			{
				num8 = ((YhFGw5Zdcrn == null || !(Math.Abs(YhFGw5Zdcrn.SettlementMm) > 0.0001)) ? ((htColumn2?.NBot?.Uz).GetValueOrDefault() / 1000.0) : ((0.0 - Math.Abs(YhFGw5Zdcrn.SettlementMm)) / 1000.0));
			}
			double num9;
			if (femNode3 != null)
			{
				num9 = femNode3.U[2];
			}
			else
			{
				num9 = ((NuhGwu3LGof != null && Math.Abs(NuhGwu3LGof.SettlementMm) > 0.0001) ? ((0.0 - Math.Abs(NuhGwu3LGof.SettlementMm)) / 1000.0) : ((htColumn3?.NBot?.Uz).GetValueOrDefault() / 1000.0));
			}
			double num10 = ((femNode2 != null) ? femNode2.U[0] : ((htColumn2?.NBot?.Ux).GetValueOrDefault() / 1000.0));
			double num11 = ((femNode3 != null) ? femNode3.U[0] : ((htColumn3?.NBot?.Ux).GetValueOrDefault() / 1000.0));
			double num12 = ((femNode2 == null) ? ((htColumn2?.NBot?.Uy).GetValueOrDefault() / 1000.0) : femNode2.U[1]);
			double num13 = ((femNode3 == null) ? ((htColumn3?.NBot?.Uy).GetValueOrDefault() / 1000.0) : femNode3.U[1]);
			double num14 = ((femNode2 == null) ? 0.0 : femNode2.U[4]);
			double num15 = ((femNode3 == null) ? 0.0 : femNode3.U[4]);
			double num16 = Math.Abs(num9 - num8);
			double num17 = Math.Max(0.5, eawGwIxylaH.Length);
			double num18 = eawGwIxylaH.Width * Math.Pow(eawGwIxylaH.Height, 3.0) / 12.0;
			double num19 = 180000000.0 * num18 * num16 / (num17 * num17);
			double vMax = 360000000.0 * num18 * num16 / (num17 * num17 * num17);
			eawGwIxylaH.MStart = num19;
			eawGwIxylaH.MEnd = num19;
			eawGwIxylaH.MMax = num19;
			eawGwIxylaH.VMax = vMax;
			eawGwIxylaH.GoverningCombo = string_0;
			eawGwIxylaH.DeformedPoints.Clear();
			int num20 = 12;
			for (int num21 = 0; num21 <= num20; num21++)
			{
				double num22 = (double)num21 / (double)num20;
				HtVec item = uk8Gw1WoHqw * (1.0 - num22) + h6VGw7a42n7 * num22;
				double num23 = (1.0 + 2.0 * num22) * (1.0 - num22) * (1.0 - num22);
				double num24 = num22 * (1.0 - num22) * (1.0 - num22);
				double num25 = num22 * num22 * (3.0 - 2.0 * num22);
				double num26 = num22 * num22 * (num22 - 1.0);
				double x = (num10 * (1.0 - num22) + num11 * num22) * 1000.0;
				double y = (num12 * (1.0 - num22) + num13 * num22) * 1000.0;
				double z = (num23 * num8 + num24 * num17 * num14 + num25 * num9 + num26 * num17 * num15) * 1000.0;
				eawGwIxylaH.DeformedPoints.Add((item, new HtVec(x, y, z)));
			}
		}
		foundationWorkspace_0.IsSolved = true;
		foundationWorkspace_0.SummaryText = $"Phan tich dong thoi Khung 3D + Mong (Coupled SSI) hoan tat. Max lun Uz: {num:F2} mm | TH: {string_0}.";
	}

	public static void rOPNqQQ7iZj(FoundationWorkspace foundationWorkspace_0)
	{
		if (foundationWorkspace_0 == null)
		{
			return;
		}
		BeamRebarConfig beamRebarConfig2;
		try
		{
			beamRebarConfig2 = new BeamRebarConfigViewModel().Config ?? BeamRebarConfigViewModel.M3cjSs89Ujv();
		}
		catch
		{
			beamRebarConfig2 = BeamRebarConfigViewModel.M3cjSs89Ujv();
		}
		if (beamRebarConfig2.AvailableLongRebars == null || beamRebarConfig2.AvailableLongRebars.Count == 0)
		{
			beamRebarConfig2.AvailableLongRebars = new List<int> { 14, 16, 18, 20, 22, 25 };
		}
		if (beamRebarConfig2.AvailableStirrupRebars == null || beamRebarConfig2.AvailableStirrupRebars.Count == 0)
		{
			beamRebarConfig2.AvailableStirrupRebars = new List<int> { 8, 10 };
		}
		double o8yGwOW9CAP = 365.0;
		foreach (HtStripFootingModel stripFooting in foundationWorkspace_0.StripFootings)
		{
			double num = Math.Max(150.0, stripFooting.BeamWidth * 1000.0);
			double num2 = Math.Max(200.0, stripFooting.BeamHeight * 1000.0);
			double McIGwqs4b7a = Math.Max(0.15, (num2 - 50.0) / 1000.0);
			double mLeft = stripFooting.MLeft;
			double mMid = stripFooting.MMid;
			double mRight = stripFooting.MRight;
			double num3 = Math.Max(0.0, stripFooting.VMax);
			double num4 = 0.0015 * num * num2 / 100.0;
			if (mLeft >= 0.0)
			{
				stripFooting.AsBotLeft = Math.Max(num4, IkSNqWpUfGy(mLeft));
				stripFooting.AsTopLeft = num4;
			}
			else
			{
				stripFooting.AsTopLeft = Math.Max(num4, IkSNqWpUfGy(mLeft));
				stripFooting.AsBotLeft = num4;
			}
			if (mMid <= 0.0)
			{
				stripFooting.AsTopMid = Math.Max(num4, IkSNqWpUfGy(mMid));
				stripFooting.AsBotMid = num4;
			}
			else
			{
				stripFooting.AsBotMid = Math.Max(num4, IkSNqWpUfGy(mMid));
				stripFooting.AsTopMid = num4;
			}
			if (mRight >= 0.0)
			{
				stripFooting.AsBotRight = Math.Max(num4, IkSNqWpUfGy(mRight));
				stripFooting.AsTopRight = num4;
			}
			else
			{
				stripFooting.AsTopRight = Math.Max(num4, IkSNqWpUfGy(mRight));
				stripFooting.AsBotRight = num4;
			}
			stripFooting.RebarTopLeft = BeamRebarArranger.TKhjwy4WyQH(num, stripFooting.AsTopLeft, beamRebarConfig2);
			stripFooting.RebarTopMid = BeamRebarArranger.TKhjwy4WyQH(num, stripFooting.AsTopMid, beamRebarConfig2);
			stripFooting.RebarTopRight = BeamRebarArranger.TKhjwy4WyQH(num, stripFooting.AsTopRight, beamRebarConfig2);
			stripFooting.RebarBottomLeft = BeamRebarArranger.TKhjwy4WyQH(num, stripFooting.AsBotLeft, beamRebarConfig2);
			stripFooting.RebarBottomMid = BeamRebarArranger.TKhjwy4WyQH(num, stripFooting.AsBotMid, beamRebarConfig2);
			stripFooting.RebarBottomRight = BeamRebarArranger.TKhjwy4WyQH(num, stripFooting.AsBotRight, beamRebarConfig2);
			BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH = BeamRebarArranger.u5bjwWiO0qa(num, num2, num3, beamRebarConfig2, "Start");
			BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH2 = BeamRebarArranger.u5bjwWiO0qa(num, num2, num3 * 0.5, beamRebarConfig2);
			BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH3 = BeamRebarArranger.u5bjwWiO0qa(num, num2, num3, beamRebarConfig2, "End");
			stripFooting.RebarStirrupLeft = $"φ{ihEFFOBcapKuAA1X8AH.Diameter} a{ihEFFOBcapKuAA1X8AH.Spacing}";
			stripFooting.RebarStirrupMid = $"φ{ihEFFOBcapKuAA1X8AH2.Diameter} a{ihEFFOBcapKuAA1X8AH2.Spacing}";
			stripFooting.RebarStirrupRight = $"φ{ihEFFOBcapKuAA1X8AH3.Diameter} a{ihEFFOBcapKuAA1X8AH3.Spacing}";
			stripFooting.RebarStirrup = stripFooting.RebarStirrupLeft;
			double num5 = Math.Max(0.1, (stripFooting.FlangeWidth - stripFooting.BeamWidth) * 0.5);
			double num6;
			if (stripFooting.PMax <= 0.0)
			{
				num6 = ((!(stripFooting.PAvg > 0.0)) ? 100.0 : stripFooting.PAvg);
			}
			else
			{
				num6 = stripFooting.PMax;
			}
			stripFooting.FlangeM = num6 * num5 * num5 / 2.0;
			double num7 = Math.Max(0.05, stripFooting.FlangeThickness - 0.035);
			double val = stripFooting.FlangeM * 1000000.0 / (o8yGwOW9CAP * 0.9 * (num7 * 1000.0) * 1000.0) / 100.0;
			double val2 = 0.1 * (num7 * 100.0);
			stripFooting.AsFlange = Math.Max(val2, val);
			if (stripFooting.AsFlange > 4.2)
			{
				if (stripFooting.AsFlange > 6.0)
				{
					if (stripFooting.AsFlange > 8.5)
					{
						if (stripFooting.AsFlange > 11.5)
						{
							stripFooting.RebarFlangeChosen = "D18a150";
						}
						else
						{
							stripFooting.RebarFlangeChosen = "D16a150";
						}
					}
					else
					{
						stripFooting.RebarFlangeChosen = "D14a150";
					}
				}
				else
				{
					stripFooting.RebarFlangeChosen = "D12a150";
				}
			}
			else
			{
				stripFooting.RebarFlangeChosen = "D10a150";
			}
			double IkSNqWpUfGy(double double_0)
			{
				if (!(Math.Abs(double_0) <= 0.001))
				{
					return Math.Abs(double_0) * 1000000.0 / (o8yGwOW9CAP * 0.9 * (McIGwqs4b7a * 1000.0) * 1000.0) / 100.0;
				}
				return 0.0;
			}
		}
		foreach (HtTieBeamModel tieBeam in foundationWorkspace_0.TieBeams)
		{
			double num8 = Math.Max(150.0, tieBeam.Width * 1000.0);
			double num9 = Math.Max(200.0, tieBeam.Height * 1000.0);
			double gj4Gwg65KUp = Math.Max(0.15, (num9 - 50.0) / 1000.0);
			double mStart = tieBeam.MStart;
			double mMid2 = tieBeam.MMid;
			double mEnd = tieBeam.MEnd;
			double num10 = Math.Max(0.0, tieBeam.VMax);
			double num11 = 0.0015 * num8 * num9 / 100.0;
			if (mStart >= 0.0)
			{
				tieBeam.AsBotStart = Math.Max(num11, h62Nq80rONC(mStart));
				tieBeam.AsTopStart = num11;
			}
			else
			{
				tieBeam.AsTopStart = Math.Max(num11, h62Nq80rONC(mStart));
				tieBeam.AsBotStart = num11;
			}
			if (mMid2 <= 0.0)
			{
				tieBeam.AsTopMid = Math.Max(num11, h62Nq80rONC(mMid2));
				tieBeam.AsBotMid = num11;
			}
			else
			{
				tieBeam.AsBotMid = Math.Max(num11, h62Nq80rONC(mMid2));
				tieBeam.AsTopMid = num11;
			}
			if (mEnd >= 0.0)
			{
				tieBeam.AsBotEnd = Math.Max(num11, h62Nq80rONC(mEnd));
				tieBeam.AsTopEnd = num11;
			}
			else
			{
				tieBeam.AsTopEnd = Math.Max(num11, h62Nq80rONC(mEnd));
				tieBeam.AsBotEnd = num11;
			}
			tieBeam.AsTop = Math.Max(tieBeam.AsTopStart, Math.Max(tieBeam.AsTopMid, tieBeam.AsTopEnd));
			tieBeam.AsBottom = Math.Max(tieBeam.AsBotStart, Math.Max(tieBeam.AsBotMid, tieBeam.AsBotEnd));
			tieBeam.RebarTopStart = BeamRebarArranger.TKhjwy4WyQH(num8, tieBeam.AsTopStart, beamRebarConfig2);
			tieBeam.RebarTopMid = BeamRebarArranger.TKhjwy4WyQH(num8, tieBeam.AsTopMid, beamRebarConfig2);
			tieBeam.RebarTopEnd = BeamRebarArranger.TKhjwy4WyQH(num8, tieBeam.AsTopEnd, beamRebarConfig2);
			tieBeam.RebarBottomStart = BeamRebarArranger.TKhjwy4WyQH(num8, tieBeam.AsBotStart, beamRebarConfig2);
			tieBeam.RebarBottomMid = BeamRebarArranger.TKhjwy4WyQH(num8, tieBeam.AsBotMid, beamRebarConfig2);
			tieBeam.RebarBottomEnd = BeamRebarArranger.TKhjwy4WyQH(num8, tieBeam.AsBotEnd, beamRebarConfig2);
			BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH4 = BeamRebarArranger.u5bjwWiO0qa(num8, num9, num10, beamRebarConfig2, "Start");
			BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH5 = BeamRebarArranger.u5bjwWiO0qa(num8, num9, num10 * 0.5, beamRebarConfig2);
			BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH6 = BeamRebarArranger.u5bjwWiO0qa(num8, num9, num10, beamRebarConfig2, "End");
			tieBeam.RebarStirrupStart = $"φ{ihEFFOBcapKuAA1X8AH4.Diameter} a{ihEFFOBcapKuAA1X8AH4.Spacing}";
			tieBeam.RebarStirrupMid = $"φ{ihEFFOBcapKuAA1X8AH5.Diameter} a{ihEFFOBcapKuAA1X8AH5.Spacing}";
			tieBeam.RebarStirrupEnd = $"φ{ihEFFOBcapKuAA1X8AH6.Diameter} a{ihEFFOBcapKuAA1X8AH6.Spacing}";
			tieBeam.RebarStirrup = tieBeam.RebarStirrupStart;
			double h62Nq80rONC(double double_0)
			{
				if (!(Math.Abs(double_0) <= 0.001))
				{
					return Math.Abs(double_0) * 1000000.0 / (o8yGwOW9CAP * 0.9 * (gj4Gwg65KUp * 1000.0) * 1000.0) / 100.0;
				}
				return 0.0;
			}
		}
		foreach (HtPileCapModel pileCap in foundationWorkspace_0.PileCaps)
		{
			double num12 = Math.Max(0.25, pileCap.Thickness - 0.05);
			double num13 = Math.Max(0.5, pileCap.Width);
			double num14 = Math.Max(0.5, pileCap.Length);
			pileCap.MxxBot = Math.Max(0.0, pileCap.Mxx);
			pileCap.MyyBot = Math.Max(0.0, pileCap.Myy);
			pileCap.MxxTop = ((0.0 - pileCap.Mxx <= 0.5) ? 0.0 : (0.0 - pileCap.Mxx));
			pileCap.MyyTop = ((0.0 - pileCap.Myy <= 0.5) ? 0.0 : (0.0 - pileCap.Myy));
			double num15 = 0.1 * (num12 * 100.0);
			double val3 = pileCap.MxxBot * 100.0 / (0.9 * num12 * 100.0 * 35.0);
			double val4 = pileCap.MyyBot * 100.0 / (0.9 * num12 * 100.0 * 35.0);
			double val5 = ((pileCap.MxxTop <= 0.0) ? 0.0 : (pileCap.MxxTop * 100.0 / (0.9 * num12 * 100.0 * 35.0)));
			double val6 = ((pileCap.MyyTop <= 0.0) ? 0.0 : (pileCap.MyyTop * 100.0 / (0.9 * num12 * 100.0 * 35.0)));
			pileCap.AsBotX = ((pileCap.MxxBot <= 0.0) ? 0.0 : Math.Max(num15 * num13, val3));
			pileCap.AsBotY = ((pileCap.MyyBot <= 0.0) ? 0.0 : Math.Max(num15 * num14, val4));
			pileCap.AsTopX = ((pileCap.MxxTop <= 0.0) ? 0.0 : Math.Max(num15 * num13, val5));
			pileCap.AsTopY = ((pileCap.MyyTop <= 0.0) ? 0.0 : Math.Max(num15 * num14, val6));
			pileCap.RebarChosenBotX = Qo0Nq5JULoh(pileCap.AsBotX, num13);
			pileCap.RebarChosenBotY = Qo0Nq5JULoh(pileCap.AsBotY, num14);
			pileCap.RebarChosenTopX = Qo0Nq5JULoh(pileCap.AsTopX, num13);
			pileCap.RebarChosenTopY = Qo0Nq5JULoh(pileCap.AsTopY, num14);
			pileCap.NotifyForcesUpdated();
		}
	}

	public static int e3CNq6qyjKy(FoundationWorkspace foundationWorkspace_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, double double_0 = 0.6, double double_1 = 1.5, double double_2 = 180.0)
	{
		if (foundationWorkspace_0 != null)
		{
			foundationWorkspace_0.SingleFootings.Clear();
			List<HtColumnBaseReaction> list = ((foundationWorkspace_0.AllBaseReactions.Count <= 0) ? foundationWorkspace_0.BaseReactions.ToList() : foundationWorkspace_0.AllBaseReactions);
			if (list.Count == 0)
			{
				return 0;
			}
			List<IGrouping<int, HtColumnBaseReaction>> list2 = (from r in list
				group r by r.ColumnId).ToList();
			int num = 0;
			foreach (IGrouping<int, HtColumnBaseReaction> item2 in list2)
			{
				HtColumnBaseReaction htColumnBaseReaction = item2.First();
				int BwuGw4LfZgS = item2.Key;
				string columnName = htColumnBaseReaction.ColumnName;
				HtColumn htColumn = yju4XAN5B8vaWQyoLta7_0?.Columns?.FirstOrDefault((HtColumn c) => c.Id == BwuGw4LfZgS);
				double num2;
				if (htColumn != null && !(htColumn.Width <= 0.0))
				{
					num2 = htColumn.Width;
				}
				else
				{
					num2 = ((htColumnBaseReaction.Width <= 0.0) ? 0.22 : htColumnBaseReaction.Width);
				}
				double num3;
				if (htColumn != null && !(htColumn.Height <= 0.0))
				{
					num3 = htColumn.Height;
				}
				else
				{
					num3 = ((htColumnBaseReaction.Height <= 0.0) ? 0.35 : htColumnBaseReaction.Height);
				}
				double colRotationDeg = htColumn?.RotationDeg ?? htColumnBaseReaction.RotationDeg;
				double num4 = item2.Max((HtColumnBaseReaction r) => r.N);
				if (!(num4 >= 50.0))
				{
					num4 = 50.0;
				}
				double num5 = ((double_2 <= 0.0) ? 180.0 : double_2);
				double num6 = num4 / (0.85 * num5);
				if (!(num6 >= 1.0))
				{
					num6 = 1.0;
				}
				double num7 = ((num3 <= 0.05) ? 1.0 : (num2 / num3));
				if (!(num7 >= 0.5))
				{
					num7 = 0.5;
				}
				if (!(num7 <= 2.0))
				{
					num7 = 2.0;
				}
				double num8 = Math.Max(1.0, Math.Ceiling(Math.Sqrt(num6 * num7) * 10.0) / 10.0);
				double num9 = Math.Max(1.0, Math.Ceiling(num6 / num8 * 10.0) / 10.0);
				double num10 = ((double_0 <= 0.0) ? 0.5 : double_0);
				double num11 = ((double_1 <= 0.0) ? 1.5 : double_1);
				int num12 = 0;
				List<HtColumnBaseReaction> list3 = item2.ToList();
				HashSet<string> qMqGwox3BRm = (from c in foundationWorkspace_0.FoundationCombos
					where c.IsSelectedULS
					select c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
				HashSet<string> lUWGwkwoWsX = (from c in foundationWorkspace_0.FoundationCombos
					where c.IsSelectedSLS
					select c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
				List<HtColumnBaseReaction> list4 = list3.Where((HtColumnBaseReaction r) => qMqGwox3BRm.Contains(r.ComboName)).ToList();
				if (list4.Count == 0)
				{
					list4 = list3.Where((HtColumnBaseReaction r) => !r.ComboName.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase)).ToList();
				}
				if (list4.Count == 0)
				{
					list4 = list3;
				}
				List<HtColumnBaseReaction> list5 = list3.Where((HtColumnBaseReaction r) => lUWGwkwoWsX.Contains(r.ComboName)).ToList();
				if (list5.Count == 0)
				{
					list5 = list3.Where((HtColumnBaseReaction r) => r.ComboName.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase)).ToList();
				}
				if (list5.Count == 0)
				{
					list5 = list3;
				}
				FootingDesigner footingDesigner = new FootingDesigner();
				while (num12 < 25)
				{
					num12++;
					FootingConfig cfg = new FootingConfig
					{
						Lx_mm = num8 * 1000.0,
						Ly_mm = num9 * 1000.0,
						Hr_mm = num10 * 1000.0,
						Df_mm = num11 * 1000.0,
						bc_mm = num2 * 1000.0,
						hc_mm = num3 * 1000.0,
						Cover_mm = foundationWorkspace_0.DefaultSingleFootingCover,
						UseAssumedRtc = true,
						AssumedRtc_kN_m2 = num5,
						GammaII = foundationWorkspace_0.DefaultSingleFootingGamma,
						GammaTB = Math.Max(20.0, foundationWorkspace_0.DefaultSingleFootingGamma + 1.5),
						GammaII_top = foundationWorkspace_0.DefaultSingleFootingGamma,
						PhiII_deg = foundationWorkspace_0.DefaultSingleFootingPhi,
						cII = foundationWorkspace_0.DefaultSingleFootingC,
						m1 = 1.2,
						m2 = 1.0,
						ktc = 1.0,
						Rb_MPa = ((foundationWorkspace_0.DefaultSingleFootingConcrete == "B30") ? 17.0 : ((foundationWorkspace_0.DefaultSingleFootingConcrete == "B25") ? 14.5 : ((!(foundationWorkspace_0.DefaultSingleFootingConcrete == "B15")) ? 11.5 : 8.5))),
						Rbt_MPa = ((foundationWorkspace_0.DefaultSingleFootingConcrete == "B30") ? 1.2 : ((foundationWorkspace_0.DefaultSingleFootingConcrete == "B25") ? 1.05 : ((foundationWorkspace_0.DefaultSingleFootingConcrete == "B15") ? 0.75 : 0.9))),
						Rs_MPa = ((foundationWorkspace_0.DefaultSingleFootingSteel == "CB400-V") ? 350.0 : ((foundationWorkspace_0.DefaultSingleFootingSteel == "CB240-T") ? 210.0 : 260.0))
					};
					HtColumnBaseReaction htColumnBaseReaction2 = list4.OrderByDescending((HtColumnBaseReaction r) => r.N).FirstOrDefault() ?? list3.First();
					HtColumnBaseReaction htColumnBaseReaction3 = list5.OrderByDescending((HtColumnBaseReaction r) => r.N).FirstOrDefault() ?? htColumnBaseReaction2;
					ForceSet uls = new ForceSet
					{
						NodeId = columnName,
						LoadCase = htColumnBaseReaction2.ComboName,
						Type = LoadCaseType.ULS,
						Nz = Math.Max(0.0, htColumnBaseReaction2.N),
						Qx = htColumnBaseReaction2.Vx,
						Qy = htColumnBaseReaction2.Vy,
						Mx = htColumnBaseReaction2.Mx,
						My = htColumnBaseReaction2.My
					};
					ForceSet sls = new ForceSet
					{
						NodeId = columnName,
						LoadCase = htColumnBaseReaction3.ComboName,
						Type = LoadCaseType.SLS,
						Nz = Math.Max(0.0, (htColumnBaseReaction3.N <= 0.0) ? (htColumnBaseReaction2.N / 1.15) : htColumnBaseReaction3.N),
						Qx = htColumnBaseReaction3.Vx,
						Qy = htColumnBaseReaction3.Vy,
						Mx = htColumnBaseReaction3.Mx,
						My = htColumnBaseReaction3.My
					};
					FootingResult footingResult = footingDesigner.Design(uls, sls, cfg);
					bool flag = !(footingResult.ptb > num5 * 1.02) && footingResult.pmax <= 1.2 * num5 * 1.02 && footingResult.pmin >= -2.0;
					bool flag2 = !(footingResult.Nkt_TH1 <= 0.0) && footingResult.Nct_TH1 <= footingResult.Nkt_TH1;
					bool flag3 = footingResult.k_sliding >= 1.18;
					bool flag4 = !(footingResult.ki_x < 1.48) && footingResult.ki_y >= 1.48;
					if (flag & flag2 & flag3 & flag4)
					{
						break;
					}
					if (!flag || !flag3 || !flag4)
					{
						num8 = Math.Round(num8 + 0.1, 2);
						num9 = Math.Round(num9 + 0.1, 2);
					}
					if (!flag2)
					{
						num10 = Math.Round(num10 + 0.05, 2);
					}
				}
				IsolatedFootingDesignRow item = new IsolatedFootingDesignRow
				{
					ColumnId = BwuGw4LfZgS,
					ColumnName = columnName,
					X = htColumnBaseReaction.X,
					Y = htColumnBaseReaction.Y,
					Z = htColumnBaseReaction.Z,
					ColWidth = num2,
					ColHeight = num3,
					ColRotationDeg = colRotationDeg,
					Lx = num8,
					Ly = num9,
					ThicknessH = num10,
					DepthDf = num11,
					CoverMm = foundationWorkspace_0.DefaultSingleFootingCover,
					SoilCapacityRtc = num5,
					UseAssumedRtc = true,
					ConcreteGrade = foundationWorkspace_0.DefaultSingleFootingConcrete,
					SteelGrade = foundationWorkspace_0.DefaultSingleFootingSteel,
					SoilGamma = foundationWorkspace_0.DefaultSingleFootingGamma,
					SoilPhi = foundationWorkspace_0.DefaultSingleFootingPhi,
					SoilC = foundationWorkspace_0.DefaultSingleFootingC,
					Status = "CHUA TINH"
				};
				foundationWorkspace_0.SingleFootings.Add(item);
				num++;
			}
			foundationWorkspace_0.SummaryText = $"Da tu dong tinh toi uu kich thuoc {num} mong don.";
			CZ8Nqr7732b(foundationWorkspace_0);
			return num;
		}
		return 0;
	}

	public static int CZ8Nqr7732b(FoundationWorkspace foundationWorkspace_0)
	{
		if (foundationWorkspace_0 == null || foundationWorkspace_0.SingleFootings.Count == 0)
		{
			return 0;
		}
		List<HtColumnBaseReaction> list = ((foundationWorkspace_0.AllBaseReactions.Count <= 0) ? foundationWorkspace_0.BaseReactions.ToList() : foundationWorkspace_0.AllBaseReactions);
		if (list.Count != 0)
		{
			HashSet<string> bfyGwYeFOeZ = (from c in foundationWorkspace_0.FoundationCombos
				where c.IsSelectedULS
				select c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
			HashSet<string> mQoGwdVHadl = (from c in foundationWorkspace_0.FoundationCombos
				where c.IsSelectedSLS
				select c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
			int num = 0;
			FootingDesigner footingDesigner = new FootingDesigner();
			foreach (IsolatedFootingDesignRow U2NGQVF0qdA in foundationWorkspace_0.SingleFootings)
			{
				List<HtColumnBaseReaction> list2 = list.Where((HtColumnBaseReaction r) => r.ColumnId == U2NGQVF0qdA.ColumnId || r.ColumnName == U2NGQVF0qdA.ColumnName).ToList();
				if (list2.Count == 0)
				{
					continue;
				}
				List<HtColumnBaseReaction> list3 = list2.Where((HtColumnBaseReaction r) => bfyGwYeFOeZ.Contains(r.ComboName)).ToList();
				if (list3.Count == 0)
				{
					list3 = list2.Where((HtColumnBaseReaction r) => !r.ComboName.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase)).ToList();
				}
				if (list3.Count == 0)
				{
					list3 = list2;
				}
				List<HtColumnBaseReaction> list4 = list2.Where((HtColumnBaseReaction r) => mQoGwdVHadl.Contains(r.ComboName)).ToList();
				if (list4.Count == 0)
				{
					list4 = list2.Where((HtColumnBaseReaction r) => r.ComboName.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase)).ToList();
				}
				if (list4.Count == 0)
				{
					list4 = list2;
				}
				FootingConfig footingConfig = new FootingConfig
				{
					Lx_mm = U2NGQVF0qdA.Lx * 1000.0,
					Ly_mm = U2NGQVF0qdA.Ly * 1000.0,
					Hr_mm = U2NGQVF0qdA.ThicknessH * 1000.0,
					Df_mm = U2NGQVF0qdA.DepthDf * 1000.0,
					bc_mm = U2NGQVF0qdA.ColWidth * 1000.0,
					hc_mm = U2NGQVF0qdA.ColHeight * 1000.0,
					Cover_mm = U2NGQVF0qdA.CoverMm,
					UseAssumedRtc = U2NGQVF0qdA.UseAssumedRtc,
					AssumedRtc_kN_m2 = U2NGQVF0qdA.SoilCapacityRtc,
					GammaII = U2NGQVF0qdA.SoilGamma,
					GammaTB = 20.0,
					GammaII_top = U2NGQVF0qdA.SoilGamma,
					PhiII_deg = U2NGQVF0qdA.SoilPhi,
					cII = U2NGQVF0qdA.SoilC,
					m1 = 1.2,
					m2 = 1.0,
					ktc = 1.0,
					Rb_MPa = ((U2NGQVF0qdA.ConcreteGrade == "B30") ? 17.0 : ((!(U2NGQVF0qdA.ConcreteGrade == "B25")) ? ((U2NGQVF0qdA.ConcreteGrade == "B15") ? 8.5 : 11.5) : 14.5)),
					Rbt_MPa = ((U2NGQVF0qdA.ConcreteGrade == "B30") ? 1.2 : ((U2NGQVF0qdA.ConcreteGrade == "B25") ? 1.05 : ((!(U2NGQVF0qdA.ConcreteGrade == "B15")) ? 0.9 : 0.75))),
					Rs_MPa = ((U2NGQVF0qdA.SteelGrade == "CB400-V") ? 350.0 : ((U2NGQVF0qdA.SteelGrade == "CB240-T") ? 210.0 : 260.0))
				};
				footingConfig.PreferredBars.Clear();
				footingConfig.PreferredBars.Add(new SteelBar
				{
					Diameter_mm = 10,
					Spacing_mm = 150
				});
				footingConfig.PreferredBars.Add(new SteelBar
				{
					Diameter_mm = 12,
					Spacing_mm = 150
				});
				footingConfig.PreferredBars.Add(new SteelBar
				{
					Diameter_mm = 14,
					Spacing_mm = 150
				});
				footingConfig.PreferredBars.Add(new SteelBar
				{
					Diameter_mm = 16,
					Spacing_mm = 150
				});
				footingConfig.PreferredBars.Add(new SteelBar
				{
					Diameter_mm = 18,
					Spacing_mm = 150
				});
				footingConfig.PreferredBars.Add(new SteelBar
				{
					Diameter_mm = 20,
					Spacing_mm = 150
				});
				ForceSet forceSet = null;
				string text = "-";
				double num2 = -1.0;
				foreach (HtColumnBaseReaction item in list4)
				{
					ForceSet forceSet2 = new ForceSet
					{
						NodeId = U2NGQVF0qdA.ColumnName,
						LoadCase = item.ComboName,
						Type = LoadCaseType.SLS,
						Nz = Math.Max(0.0, item.N),
						Qx = item.Vx,
						Qy = item.Vy,
						Mx = item.Mx,
						My = item.My
					};
					(double, double, double) tuple = FootingForceTransformer.dlP9uapEoJF(forceSet2, footingConfig);
					double num3 = footingConfig.Lx_m * footingConfig.Ly_m;
					double val = footingConfig.Lx_m * footingConfig.Ly_m * footingConfig.Ly_m / 6.0;
					double val2 = footingConfig.Ly_m * footingConfig.Lx_m * footingConfig.Lx_m / 6.0;
					double num4 = ((num3 <= 0.0) ? 0.0 : (tuple.Item1 / num3 + Math.Abs(tuple.Item2) / Math.Max(val, 0.01) + Math.Abs(tuple.Item3) / Math.Max(val2, 0.01)));
					if (forceSet == null || num4 > num2)
					{
						num2 = num4;
						forceSet = forceSet2;
						text = item.ComboName;
					}
				}
				ForceSet forceSet3 = null;
				string text2 = "-";
				double num5 = -1.0;
				foreach (HtColumnBaseReaction item2 in list3)
				{
					ForceSet forceSet4 = new ForceSet
					{
						NodeId = U2NGQVF0qdA.ColumnName,
						LoadCase = item2.ComboName,
						Type = LoadCaseType.ULS,
						Nz = Math.Max(0.0, item2.N),
						Qx = item2.Vx,
						Qy = item2.Vy,
						Mx = item2.Mx,
						My = item2.My
					};
					double num6 = forceSet4.Nz + (Math.Abs(forceSet4.Mx) + Math.Abs(forceSet4.My)) / 0.5 + Math.Sqrt(forceSet4.Qx * forceSet4.Qx + forceSet4.Qy * forceSet4.Qy);
					if (forceSet3 == null || num6 > num5)
					{
						num5 = num6;
						forceSet3 = forceSet4;
						text2 = item2.ComboName;
					}
				}
				if (forceSet3 == null)
				{
					HtColumnBaseReaction htColumnBaseReaction = list2.First();
					forceSet3 = new ForceSet
					{
						NodeId = U2NGQVF0qdA.ColumnName,
						LoadCase = htColumnBaseReaction.ComboName,
						Type = LoadCaseType.ULS,
						Nz = Math.Max(0.0, htColumnBaseReaction.N),
						Qx = htColumnBaseReaction.Vx,
						Qy = htColumnBaseReaction.Vy,
						Mx = htColumnBaseReaction.Mx,
						My = htColumnBaseReaction.My
					};
					text2 = htColumnBaseReaction.ComboName;
				}
				if (forceSet == null)
				{
					forceSet = new ForceSet
					{
						NodeId = U2NGQVF0qdA.ColumnName,
						LoadCase = text2,
						Type = LoadCaseType.SLS,
						Nz = Math.Max(0.0, forceSet3.Nz / 1.15),
						Qx = forceSet3.Qx / 1.15,
						Qy = forceSet3.Qy / 1.15,
						Mx = forceSet3.Mx / 1.15,
						My = forceSet3.My / 1.15
					};
					text = text2;
				}
				FootingResult footingResult = footingDesigner.Design(forceSet3, forceSet, footingConfig);
				U2NGQVF0qdA.GoverningCombo_ULS = text2;
				U2NGQVF0qdA.GoverningCombo_SLS = text;
				U2NGQVF0qdA.GoverningCombo = ((!(text2 == text)) ? (text2 + " | " + text) : text2);
				U2NGQVF0qdA.N_ULS = forceSet3.Nz;
				U2NGQVF0qdA.Mx_ULS = forceSet3.Mx;
				U2NGQVF0qdA.My_ULS = forceSet3.My;
				U2NGQVF0qdA.N_SLS = forceSet.Nz;
				U2NGQVF0qdA.Mx_SLS = forceSet.Mx;
				U2NGQVF0qdA.My_SLS = forceSet.My;
				U2NGQVF0qdA.Ptb = footingResult.ptb;
				U2NGQVF0qdA.Pmax = footingResult.pmax;
				U2NGQVF0qdA.Pmin = footingResult.pmin;
				U2NGQVF0qdA.R12 = footingResult.R_12_kN_m2;
				U2NGQVF0qdA.PunchRatioTH1 = ((footingResult.Nkt_TH1 <= 0.0) ? 0.0 : (footingResult.Nct_TH1 / footingResult.Nkt_TH1));
				U2NGQVF0qdA.PunchRatioTH2 = ((footingResult.Nkt_TH2 <= 0.0) ? 0.0 : (footingResult.Nct_TH2_max / footingResult.Nkt_TH2));
				U2NGQVF0qdA.SlideSafety = footingResult.k_sliding;
				U2NGQVF0qdA.OverturnSafetyX = footingResult.ki_x;
				U2NGQVF0qdA.OverturnSafetyY = footingResult.ki_y;
				U2NGQVF0qdA.SettlementMm = footingResult.TotalSettlement_cm * 10.0;
				U2NGQVF0qdA.AsReqX = footingResult.As_req_x / 100.0;
				U2NGQVF0qdA.AsReqY = footingResult.As_req_y / 100.0;
				U2NGQVF0qdA.RebarChosenX = ((footingResult.Chosen_x != null) ? $"{footingResult.Chosen_x.Name} ({footingResult.Chosen_x.As_per_m / 100.0:F1}cm²/m)" : "-");
				U2NGQVF0qdA.RebarChosenY = ((footingResult.Chosen_y == null) ? "-" : $"{footingResult.Chosen_y.Name} ({footingResult.Chosen_y.As_per_m / 100.0:F1}cm²/m)");
				U2NGQVF0qdA.IsPass = footingResult.AllPass;
				U2NGQVF0qdA.Status = (footingResult.AllPass ? "DAT" : "KO DAT");
				U2NGQVF0qdA.LastResult = footingResult;
				U2NGQVF0qdA.LastConfig = footingConfig;
				U2NGQVF0qdA.Checklist.Clear();
				if (footingResult.AllChecks != null)
				{
					foreach (CheckResult allCheck in footingResult.AllChecks)
					{
						U2NGQVF0qdA.Checklist.Add(allCheck);
					}
				}
				num++;
			}
			foundationWorkspace_0.IsSolved = true;
			foundationWorkspace_0.SummaryText = $"Da kiem toan {num}/{foundationWorkspace_0.SingleFootings.Count} mong don TCVN.";
			return num;
		}
		return 0;
	}

	public static bool dgoNqXbJB6N(IsolatedFootingDesignRow isolatedFootingDesignRow_0, FoundationWorkspace foundationWorkspace_0)
	{
		if (isolatedFootingDesignRow_0 == null || foundationWorkspace_0 == null)
		{
			return false;
		}
		List<HtColumnBaseReaction> list = ((foundationWorkspace_0.AllBaseReactions.Count > 0) ? foundationWorkspace_0.AllBaseReactions : foundationWorkspace_0.BaseReactions.ToList()).Where((HtColumnBaseReaction r) => r.ColumnId == isolatedFootingDesignRow_0.ColumnId || r.ColumnName == isolatedFootingDesignRow_0.ColumnName).ToList();
		if (list.Count != 0)
		{
			HashSet<string> JJkGQLeXmaI = (from c in foundationWorkspace_0.FoundationCombos
				where c.IsSelectedULS
				select c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
			HashSet<string> zIKGQC6a6ww = (from c in foundationWorkspace_0.FoundationCombos
				where c.IsSelectedSLS
				select c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
			List<HtColumnBaseReaction> list2 = list.Where((HtColumnBaseReaction r) => JJkGQLeXmaI.Contains(r.ComboName)).ToList();
			if (list2.Count == 0)
			{
				list2 = list.Where((HtColumnBaseReaction r) => !r.ComboName.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase)).ToList();
			}
			if (list2.Count == 0)
			{
				list2 = list;
			}
			List<HtColumnBaseReaction> list3 = list.Where((HtColumnBaseReaction r) => zIKGQC6a6ww.Contains(r.ComboName)).ToList();
			if (list3.Count == 0)
			{
				list3 = list.Where((HtColumnBaseReaction r) => r.ComboName.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase)).ToList();
			}
			if (list3.Count == 0)
			{
				list3 = list;
			}
			FootingConfig footingConfig = new FootingConfig
			{
				Lx_mm = isolatedFootingDesignRow_0.Lx * 1000.0,
				Ly_mm = isolatedFootingDesignRow_0.Ly * 1000.0,
				Hr_mm = isolatedFootingDesignRow_0.ThicknessH * 1000.0,
				Df_mm = isolatedFootingDesignRow_0.DepthDf * 1000.0,
				bc_mm = isolatedFootingDesignRow_0.ColWidth * 1000.0,
				hc_mm = isolatedFootingDesignRow_0.ColHeight * 1000.0,
				Cover_mm = ((isolatedFootingDesignRow_0.CoverMm <= 0.0) ? 50.0 : isolatedFootingDesignRow_0.CoverMm),
				UseAssumedRtc = isolatedFootingDesignRow_0.UseAssumedRtc,
				AssumedRtc_kN_m2 = ((isolatedFootingDesignRow_0.SoilCapacityRtc <= 0.0) ? 180.0 : isolatedFootingDesignRow_0.SoilCapacityRtc),
				GammaII = ((isolatedFootingDesignRow_0.SoilGamma <= 0.0) ? 18.5 : isolatedFootingDesignRow_0.SoilGamma),
				GammaTB = 20.0,
				GammaII_top = ((isolatedFootingDesignRow_0.SoilGamma <= 0.0) ? 18.5 : isolatedFootingDesignRow_0.SoilGamma),
				PhiII_deg = ((isolatedFootingDesignRow_0.SoilPhi <= 0.0) ? 18.0 : isolatedFootingDesignRow_0.SoilPhi),
				cII = ((isolatedFootingDesignRow_0.SoilC <= 0.0) ? 15.0 : isolatedFootingDesignRow_0.SoilC),
				m1 = 1.2,
				m2 = 1.0,
				ktc = 1.0,
				Rb_MPa = ((isolatedFootingDesignRow_0.ConcreteGrade == "B30") ? 17.0 : ((isolatedFootingDesignRow_0.ConcreteGrade == "B25") ? 14.5 : ((!(isolatedFootingDesignRow_0.ConcreteGrade == "B15")) ? 11.5 : 8.5))),
				Rbt_MPa = ((isolatedFootingDesignRow_0.ConcreteGrade == "B30") ? 1.2 : ((isolatedFootingDesignRow_0.ConcreteGrade == "B25") ? 1.05 : ((!(isolatedFootingDesignRow_0.ConcreteGrade == "B15")) ? 0.9 : 0.75))),
				Rs_MPa = ((isolatedFootingDesignRow_0.SteelGrade == "CB400-V") ? 350.0 : ((isolatedFootingDesignRow_0.SteelGrade == "CB240-T") ? 210.0 : 260.0))
			};
			ForceSet forceSet = null;
			string text = "-";
			double num = -1.0;
			foreach (HtColumnBaseReaction item in list3)
			{
				ForceSet forceSet2 = new ForceSet
				{
					NodeId = isolatedFootingDesignRow_0.ColumnName,
					LoadCase = item.ComboName,
					Type = LoadCaseType.SLS,
					Nz = Math.Max(0.0, item.N),
					Qx = item.Vx,
					Qy = item.Vy,
					Mx = item.Mx,
					My = item.My
				};
				(double, double, double) tuple = FootingForceTransformer.dlP9uapEoJF(forceSet2, footingConfig);
				double num2 = footingConfig.Lx_m * footingConfig.Ly_m;
				double val = footingConfig.Lx_m * footingConfig.Ly_m * footingConfig.Ly_m / 6.0;
				double val2 = footingConfig.Ly_m * footingConfig.Lx_m * footingConfig.Lx_m / 6.0;
				double num3 = ((num2 <= 0.0) ? 0.0 : (tuple.Item1 / num2 + Math.Abs(tuple.Item2) / Math.Max(val, 0.01) + Math.Abs(tuple.Item3) / Math.Max(val2, 0.01)));
				if (forceSet == null || num3 > num)
				{
					num = num3;
					forceSet = forceSet2;
					text = item.ComboName;
				}
			}
			ForceSet forceSet3 = null;
			string text2 = "-";
			double num4 = -1.0;
			foreach (HtColumnBaseReaction item2 in list2)
			{
				ForceSet forceSet4 = new ForceSet
				{
					NodeId = isolatedFootingDesignRow_0.ColumnName,
					LoadCase = item2.ComboName,
					Type = LoadCaseType.ULS,
					Nz = Math.Max(0.0, item2.N),
					Qx = item2.Vx,
					Qy = item2.Vy,
					Mx = item2.Mx,
					My = item2.My
				};
				double num5 = forceSet4.Nz + (Math.Abs(forceSet4.Mx) + Math.Abs(forceSet4.My)) / 0.5 + Math.Sqrt(forceSet4.Qx * forceSet4.Qx + forceSet4.Qy * forceSet4.Qy);
				if (forceSet3 == null || num5 > num4)
				{
					num4 = num5;
					forceSet3 = forceSet4;
					text2 = item2.ComboName;
				}
			}
			if (forceSet3 == null)
			{
				HtColumnBaseReaction htColumnBaseReaction = list.First();
				forceSet3 = new ForceSet
				{
					NodeId = isolatedFootingDesignRow_0.ColumnName,
					LoadCase = htColumnBaseReaction.ComboName,
					Type = LoadCaseType.ULS,
					Nz = Math.Max(0.0, htColumnBaseReaction.N),
					Qx = htColumnBaseReaction.Vx,
					Qy = htColumnBaseReaction.Vy,
					Mx = htColumnBaseReaction.Mx,
					My = htColumnBaseReaction.My
				};
				text2 = htColumnBaseReaction.ComboName;
			}
			if (forceSet == null)
			{
				forceSet = new ForceSet
				{
					NodeId = isolatedFootingDesignRow_0.ColumnName,
					LoadCase = text2,
					Type = LoadCaseType.SLS,
					Nz = Math.Max(0.0, forceSet3.Nz / 1.15),
					Qx = forceSet3.Qx / 1.15,
					Qy = forceSet3.Qy / 1.15,
					Mx = forceSet3.Mx / 1.15,
					My = forceSet3.My / 1.15
				};
				text = text2;
			}
			FootingResult footingResult = new FootingDesigner().Design(forceSet3, forceSet, footingConfig);
			isolatedFootingDesignRow_0.GoverningCombo_ULS = text2;
			isolatedFootingDesignRow_0.GoverningCombo_SLS = text;
			isolatedFootingDesignRow_0.GoverningCombo = ((!(text2 == text)) ? (text2 + " | " + text) : text2);
			isolatedFootingDesignRow_0.N_ULS = forceSet3.Nz;
			isolatedFootingDesignRow_0.Mx_ULS = forceSet3.Mx;
			isolatedFootingDesignRow_0.My_ULS = forceSet3.My;
			isolatedFootingDesignRow_0.N_SLS = forceSet.Nz;
			isolatedFootingDesignRow_0.Mx_SLS = forceSet.Mx;
			isolatedFootingDesignRow_0.My_SLS = forceSet.My;
			isolatedFootingDesignRow_0.Ptb = footingResult.ptb;
			isolatedFootingDesignRow_0.Pmax = footingResult.pmax;
			isolatedFootingDesignRow_0.Pmin = footingResult.pmin;
			isolatedFootingDesignRow_0.R12 = footingResult.R_12_kN_m2;
			isolatedFootingDesignRow_0.PunchRatioTH1 = ((footingResult.Nkt_TH1 <= 0.0) ? 0.0 : (footingResult.Nct_TH1 / footingResult.Nkt_TH1));
			isolatedFootingDesignRow_0.PunchRatioTH2 = ((footingResult.Nkt_TH2 <= 0.0) ? 0.0 : (footingResult.Nct_TH2_max / footingResult.Nkt_TH2));
			isolatedFootingDesignRow_0.SlideSafety = footingResult.k_sliding;
			isolatedFootingDesignRow_0.OverturnSafetyX = footingResult.ki_x;
			isolatedFootingDesignRow_0.OverturnSafetyY = footingResult.ki_y;
			isolatedFootingDesignRow_0.SettlementMm = footingResult.TotalSettlement_cm * 10.0;
			isolatedFootingDesignRow_0.AsReqX = footingResult.As_req_x / 100.0;
			isolatedFootingDesignRow_0.AsReqY = footingResult.As_req_y / 100.0;
			isolatedFootingDesignRow_0.RebarChosenX = ((footingResult.Chosen_x != null) ? $"{footingResult.Chosen_x.Name} ({footingResult.Chosen_x.As_per_m / 100.0:F1}cm²/m)" : "-");
			isolatedFootingDesignRow_0.RebarChosenY = ((footingResult.Chosen_y == null) ? "-" : $"{footingResult.Chosen_y.Name} ({footingResult.Chosen_y.As_per_m / 100.0:F1}cm²/m)");
			isolatedFootingDesignRow_0.IsPass = footingResult.AllPass;
			isolatedFootingDesignRow_0.Status = ((!footingResult.AllPass) ? "KO DAT" : "DAT");
			isolatedFootingDesignRow_0.LastResult = footingResult;
			isolatedFootingDesignRow_0.LastConfig = footingConfig;
			isolatedFootingDesignRow_0.Checklist.Clear();
			if (footingResult.AllChecks != null)
			{
				foreach (CheckResult allCheck in footingResult.AllChecks)
				{
					isolatedFootingDesignRow_0.Checklist.Add(allCheck);
				}
			}
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	internal static string Qo0Nq5JULoh(double double_0, double double_1)
	{
		if (double_0 > 0.01)
		{
			double num = double_0 / Math.Max(0.3, double_1);
			if (num > 5.5)
			{
				if (num > 7.8)
				{
					if (num > 10.5)
					{
						if (num > 14.0)
						{
							if (num > 18.0)
							{
								if (num > 23.0)
								{
									return "D25a150";
								}
								return "D22a150";
							}
							return "D20a150";
						}
						return "D18a150";
					}
					return "D16a150";
				}
				return "D14a150";
			}
			return "D12a150";
		}
		return string.Empty;
	}

	internal static bool oxxKGr6dlYI7Wk2J5u5w()
	{
		return ntQeu66derXqdS8Zff6i == null;
	}
}
