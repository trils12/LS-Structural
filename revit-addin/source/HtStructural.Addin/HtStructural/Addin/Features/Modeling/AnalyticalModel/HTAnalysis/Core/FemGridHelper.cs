using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class FemGridHelper
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		public List<FemValidationMessage> SGtGjabH8a1;

		public HashSet<int> TMbGjK5KqYw;

		internal static _003C_003Ec__DisplayClass21_0 Yk1pOqI8fVUwbQRAs146;

		internal void Wi1Gjqdj6Jt(string severity, string type, string name, string message)
		{
			SGtGjabH8a1.Add(new FemValidationMessage
			{
				Severity = severity,
				ElementType = type,
				Name = name,
				Message = message
			});
		}

		internal bool r8PGjgN4Sbi(HtNode n)
		{
			return !TMbGjK5KqYw.Contains(n.Id);
		}

		internal static bool saBKKtI8IjRKwiJQ8qpU()
		{
			return Yk1pOqI8fVUwbQRAs146 == null;
		}
	}

	private static object aLITU56FlyjJ3RIZZIcq;

	private static string F(double v)
	{
		return v.ToString("0.###", CultureInfo.InvariantCulture);
	}

	private static bool MpqNyAjXtuY(string? string_0, object? object_1)
	{
		return string.Equals((string_0 ?? string.Empty).Trim(), ((string)(object_1 ?? string.Empty)).Trim(), StringComparison.OrdinalIgnoreCase);
	}

	public static bool aL5NyFijIPR(HtGridLine htGridLine_0)
	{
		if (Math.Abs(htGridLine_0.X1 - htGridLine_0.X2) >= 0.0001)
		{
			return false;
		}
		return Math.Abs(htGridLine_0.Y1 - htGridLine_0.Y2) > 0.0001;
	}

	public static bool QIhNyYfuVLW(HtGridLine htGridLine_0)
	{
		if (Math.Abs(htGridLine_0.Y1 - htGridLine_0.Y2) >= 0.0001)
		{
			return false;
		}
		return Math.Abs(htGridLine_0.X1 - htGridLine_0.X2) > 0.0001;
	}

	public static List<HtGridLine> A8sNydk7Ufo(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		return (from g in yju4XAN5B8vaWQyoLta7_0.Grids.Where(aL5NyFijIPR)
			orderby g.X1
			select g).ToList();
	}

	public static List<HtGridLine> VaJNypTGPlx(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		return (from g in yju4XAN5B8vaWQyoLta7_0.Grids.Where(QIhNyYfuVLW)
			orderby g.Y1
			select g).ToList();
	}

	public static HtGridLine? LtmNytpln6D(HtFemEngine e, string? string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			return e.Grids.FirstOrDefault((HtGridLine g) => MpqNyAjXtuY(g.Name, string_0));
		}
		return null;
	}

	public static string COCNyzYoqir(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		if (yju4XAN5B8vaWQyoLta7_0.Grids.Count == 0)
		{
			return "Mô hình chưa có trục nào.";
		}
		return "Trục hiện có: " + string.Join(", ", yju4XAN5B8vaWQyoLta7_0.Grids.Select((HtGridLine g) => g.Name));
	}

	private static bool Intersect(HtGridLine a, HtGridLine b, out double x, out double y)
	{
		x = 0.0;
		y = 0.0;
		double num = a.X2 - a.X1;
		double num2 = a.Y2 - a.Y1;
		double num3 = b.X2 - b.X1;
		double num4 = b.Y2 - b.Y1;
		double num5 = num * num4 - num2 * num3;
		if (Math.Abs(num5) >= 1E-09)
		{
			double num6 = ((b.X1 - a.X1) * num4 - (b.Y1 - a.Y1) * num3) / num5;
			x = a.X1 + num6 * num;
			y = a.Y1 + num6 * num2;
			return true;
		}
		return false;
	}

	public static bool ep6NSVkt6l9(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string? reference, out double double_0, out double double_1, out string string_0)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		string_0 = string.Empty;
		string[] array = (from p in (reference ?? string.Empty).Split(new char[3] { '-', '/', ',' }, StringSplitOptions.RemoveEmptyEntries)
			select p.Trim() into p
			where p.Length > 0
			select p).ToArray();
		if (array.Length == 2)
		{
			HtGridLine htGridLine = LtmNytpln6D(yju4XAN5B8vaWQyoLta7_0, array[0]);
			HtGridLine htGridLine2 = LtmNytpln6D(yju4XAN5B8vaWQyoLta7_0, array[1]);
			if (htGridLine == null || htGridLine2 == null)
			{
				string_0 = "Không có trục '" + ((htGridLine == null) ? array[0] : array[1]) + "'. " + COCNyzYoqir(yju4XAN5B8vaWQyoLta7_0);
				return false;
			}
			if (!Intersect(htGridLine, htGridLine2, out double_0, out double_1))
			{
				string_0 = $"Trục {htGridLine.Name} và {htGridLine2.Name} song song, không có giao điểm.";
				return false;
			}
			double_0 = Math.Round(double_0, 4);
			double_1 = Math.Round(double_1, 4);
			return true;
		}
		string_0 = "Tham chiếu trục '" + reference + "' không hợp lệ — viết dạng 'A-1'. " + COCNyzYoqir(yju4XAN5B8vaWQyoLta7_0);
		return false;
	}

	public static void ilXNSnAwm0j(HtFemEngine e, IList<double>? ilist_0, IList<double>? ilist_1, IList<double>? ilist_2)
	{
		U5oNSsfjV9g(e, ilist_0, ilist_1, ilist_2);
	}

	public static void U5oNSsfjV9g(HtFemEngine e, IList<double>? ilist_0, IList<double>? ilist_1, IList<double>? ilist_2, IList<string>? ilist_3 = null, IList<string>? ilist_4 = null, IList<string>? levelNames = null)
	{
		List<(double, string)> list = new List<(double, string)>();
		if (ilist_0 != null)
		{
			for (int i = 0; i < ilist_0.Count; i++)
			{
				string item = ((ilist_3 != null && i < ilist_3.Count && !string.IsNullOrWhiteSpace(ilist_3[i])) ? ilist_3[i].Trim() : null);
				list.Add((ilist_0[i], item));
			}
		}
		List<(double, string)> list2 = (from it in list.GroupBy(((double Coord, string Name) it) => Math.Round(it.Coord, 4)).Select((IGrouping<double, (double Coord, string Name)> g) => g.First())
			orderby it.Coord
			select it).ToList();
		List<(double, string)> list3 = new List<(double, string)>();
		if (ilist_1 != null)
		{
			for (int num = 0; num < ilist_1.Count; num++)
			{
				string item2 = ((ilist_4 != null && num < ilist_4.Count && !string.IsNullOrWhiteSpace(ilist_4[num])) ? ilist_4[num].Trim() : null);
				list3.Add((ilist_1[num], item2));
			}
		}
		List<(double, string)> list4 = (from it in list3.GroupBy(((double Coord, string Name) it) => Math.Round(it.Coord, 4)).Select((IGrouping<double, (double Coord, string Name)> g) => g.First())
			orderby it.Coord
			select it).ToList();
		if (list2.Count > 0 || list4.Count > 0)
		{
			if (list2.Count == 0)
			{
				list2 = (from g in A8sNydk7Ufo(e)
					select (X1: g.X1, g.Name)).ToList();
			}
			if (list4.Count == 0)
			{
				list4 = (from g in VaJNypTGPlx(e)
					select (Y1: g.Y1, g.Name)).ToList();
			}
			double x = ((list2.Count <= 0) ? 0.0 : (list2.First().Item1 - 1.0));
			double x2 = ((list2.Count <= 0) ? 20.0 : (list2.Last().Item1 + 1.0));
			double y = ((list4.Count <= 0) ? 0.0 : (list4.First().Item1 - 1.0));
			double y2 = ((list4.Count <= 0) ? 20.0 : (list4.Last().Item1 + 1.0));
			e.Grids.Clear();
			int num2 = 1;
			for (int num3 = 0; num3 < list2.Count; num3++)
			{
				e.Grids.Add(new HtGridLine
				{
					Id = num2++,
					Name = (string.IsNullOrWhiteSpace(list2[num3].Item2) ? (num3 + 1).ToString(CultureInfo.InvariantCulture) : list2[num3].Item2),
					X1 = list2[num3].Item1,
					X2 = list2[num3].Item1,
					Y1 = y,
					Y2 = y2,
					Direction = "Y"
				});
			}
			for (int num4 = 0; num4 < list4.Count; num4++)
			{
				e.Grids.Add(new HtGridLine
				{
					Id = num2++,
					Name = (string.IsNullOrWhiteSpace(list4[num4].Item2) ? p4vNSHxcR0K(num4) : list4[num4].Item2),
					X1 = x,
					X2 = x2,
					Y1 = list4[num4].Item1,
					Y2 = list4[num4].Item1,
					Direction = "X"
				});
			}
		}
		if (ilist_2 == null || ilist_2.Count <= 0)
		{
			return;
		}
		List<(double, string)> list5 = new List<(double, string)>();
		for (int num5 = 0; num5 < ilist_2.Count; num5++)
		{
			string item3 = ((levelNames != null && num5 < levelNames.Count && !string.IsNullOrWhiteSpace(levelNames[num5])) ? levelNames[num5].Trim() : null);
			list5.Add((ilist_2[num5], item3));
		}
		List<(double, string)> list6 = (from it in list5.GroupBy(((double Z, string Name) it) => Math.Round(it.Z, 4)).Select((IGrouping<double, (double Z, string Name)> g) => g.First())
			orderby it.Z
			select it).ToList();
		if (list6.Count > 0)
		{
			e.Levels.Clear();
			for (int num6 = 0; num6 < list6.Count; num6++)
			{
				string text = ((num6 != 0) ? ("Tang " + num6.ToString(CultureInfo.InvariantCulture)) : "Mong");
				e.Levels.Add(new HtLevel
				{
					Id = num6 + 1,
					StoryIndex = num6,
					Name = (string.IsNullOrWhiteSpace(list6[num6].Item2) ? text : list6[num6].Item2),
					Elevation = list6[num6].Item1,
					DisplayElevation = list6[num6].Item1
				});
			}
		}
	}

	private static string p4vNSHxcR0K(int int_0)
	{
		string text = string.Empty;
		for (int_0++; int_0 > 0; int_0 = (int_0 - 1) / 26)
		{
			int num = (int_0 - 1) % 26;
			text = (char)(65 + num) + text;
		}
		return text;
	}

	private static string H8kNSUF1y36(string? input)
	{
		if (string.IsNullOrWhiteSpace(input))
		{
			return string.Empty;
		}
		string text = input.Trim().Normalize(NormalizationForm.FormD);
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		bool flag = false;
		string text2 = text;
		foreach (char c in text2)
		{
			if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
			{
				continue;
			}
			char c2 = c;
			if (c2 == 'đ' || c2 == 'Đ')
			{
				c2 = 'd';
			}
			c2 = char.ToLowerInvariant(c2);
			if (char.IsWhiteSpace(c2))
			{
				if (!flag && stringBuilder.Length > 0)
				{
					stringBuilder.Append(' ');
				}
				flag = true;
			}
			else
			{
				stringBuilder.Append(c2);
				flag = false;
			}
		}
		return stringBuilder.ToString().Trim();
	}

	public static List<HtLevel> wZVNSLFFZ1x(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		return yju4XAN5B8vaWQyoLta7_0.Levels.OrderBy((HtLevel l) => l.Elevation).ToList();
	}

	public static HtLevel? YncNSCI2Lrq(HtFemEngine e, string? string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0) || e.Levels.Count == 0)
		{
			return null;
		}
		HtLevel htLevel = e.Levels.FirstOrDefault((HtLevel l) => MpqNyAjXtuY(l.Name, string_0));
		if (htLevel == null)
		{
			string BJ7GjfVLiv5 = H8kNSUF1y36(string_0);
			HtLevel htLevel2 = e.Levels.FirstOrDefault((HtLevel l) => H8kNSUF1y36(l.Name) == BJ7GjfVLiv5);
			if (htLevel2 == null)
			{
				string text = string_0.Trim();
				if (text.EndsWith("m", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(0, text.Length - 1).Trim();
				}
				if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var LhgGjI8WORJ))
				{
					HtLevel htLevel3 = e.Levels.OrderBy((HtLevel l) => Math.Abs(l.Elevation - LhgGjI8WORJ)).FirstOrDefault((HtLevel l) => Math.Abs(l.Elevation - LhgGjI8WORJ) <= 0.05);
					if (htLevel3 != null)
					{
						return htLevel3;
					}
				}
				List<HtLevel> list = wZVNSLFFZ1x(e);
				if (BJ7GjfVLiv5 == "mong" || BJ7GjfVLiv5 == "base" || BJ7GjfVLiv5 == "tret" || BJ7GjfVLiv5 == "tang 0" || BJ7GjfVLiv5 == "tang0" || BJ7GjfVLiv5 == "tang mong")
				{
					return e.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == 0) ?? list.FirstOrDefault();
				}
				if (!(BJ7GjfVLiv5 == "mai") && !(BJ7GjfVLiv5 == "roof") && !(BJ7GjfVLiv5 == "ap mai"))
				{
					if (!BJ7GjfVLiv5.StartsWith("tang "))
					{
						if (!BJ7GjfVLiv5.StartsWith("tang"))
						{
							if (BJ7GjfVLiv5.StartsWith("story "))
							{
								BJ7GjfVLiv5 = BJ7GjfVLiv5.Substring(6).Trim();
							}
							else if (!BJ7GjfVLiv5.StartsWith("story"))
							{
								if (!BJ7GjfVLiv5.StartsWith("t") || BJ7GjfVLiv5.Length <= 1 || !char.IsDigit(BJ7GjfVLiv5[1]))
								{
									if (!BJ7GjfVLiv5.StartsWith("s") || BJ7GjfVLiv5.Length <= 1 || !char.IsDigit(BJ7GjfVLiv5[1]))
									{
										if (BJ7GjfVLiv5.StartsWith("floor ") || (BJ7GjfVLiv5.StartsWith("f") && BJ7GjfVLiv5.Length > 1 && char.IsDigit(BJ7GjfVLiv5[1])))
										{
											if (int.TryParse(BJ7GjfVLiv5.StartsWith("floor ") ? BJ7GjfVLiv5.Substring(6).Trim() : BJ7GjfVLiv5.Substring(1), NumberStyles.Integer, CultureInfo.InvariantCulture, out var AdBGjW1wreL) && AdBGjW1wreL >= 1)
											{
												if (AdBGjW1wreL - 1 < list.Count)
												{
													return list[AdBGjW1wreL - 1];
												}
												return e.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == AdBGjW1wreL);
											}
										}
									}
									else
									{
										BJ7GjfVLiv5 = BJ7GjfVLiv5.Substring(1);
									}
								}
								else
								{
									BJ7GjfVLiv5 = BJ7GjfVLiv5.Substring(1);
								}
							}
							else
							{
								BJ7GjfVLiv5 = BJ7GjfVLiv5.Substring(5).Trim();
							}
						}
						else
						{
							BJ7GjfVLiv5 = BJ7GjfVLiv5.Substring(4).Trim();
						}
					}
					else
					{
						BJ7GjfVLiv5 = BJ7GjfVLiv5.Substring(5).Trim();
					}
					if (!int.TryParse(BJ7GjfVLiv5, NumberStyles.Integer, CultureInfo.InvariantCulture, out var muuGjyU4No1))
					{
						return null;
					}
					return e.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == muuGjyU4No1);
				}
				return list.LastOrDefault();
			}
			return htLevel2;
		}
		return htLevel;
	}

	public static string QobNSiJ8nWk(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		if (yju4XAN5B8vaWQyoLta7_0.Levels.Count == 0)
		{
			return "Mô hình chưa có tầng nào.";
		}
		return "Tầng hiện có: " + string.Join(", ", from l in wZVNSLFFZ1x(yju4XAN5B8vaWQyoLta7_0)
			select $"'{l.Name}' ({F(l.Elevation)} m)");
	}

	public static FemModelEditResult wSxNSe721MG(HtFemEngine yju4XAN5B8vaWQyoLta7_0, double double_0, double double_1, HtLevel htLevel_0, HtLevel htLevel_1, HtSectionCatalogItem htSectionCatalogItem_0, double double_2 = 0.0)
	{
		FemModelEditResult femModelEditResult = new FemModelEditResult();
		if (!(htLevel_1.Elevation >= htLevel_0.Elevation))
		{
			HtLevel htLevel = htLevel_1;
			htLevel_1 = htLevel_0;
			htLevel_0 = htLevel;
		}
		List<HtLevel> list = (from l in wZVNSLFFZ1x(yju4XAN5B8vaWQyoLta7_0)
			where !(l.Elevation < htLevel_0.Elevation - 1E-06) && l.Elevation <= htLevel_1.Elevation + 1E-06
			select l).ToList();
		if (list.Count >= 2)
		{
			for (int num = 1; num < list.Count; num++)
			{
				femModelEditResult.Merge(FemModelEditHelper.bP4NyGi2m06(yju4XAN5B8vaWQyoLta7_0, double_0, double_1, list[num - 1].Elevation, list[num].Elevation, htSectionCatalogItem_0, double_2, list[num].StoryIndex));
			}
			return femModelEditResult;
		}
		return femModelEditResult.Fail($"Cột cần ít nhất 2 tầng khác cao độ (từ '{htLevel_0.Name}' đến '{htLevel_1.Name}').");
	}

	public static FemModelEditResult VIiNSlqxhEP(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string string_0, string? from, string? to, HtLevel htLevel_0, HtSectionCatalogItem htSectionCatalogItem_0, bool bool_0 = true)
	{
		FemModelEditResult femModelEditResult = new FemModelEditResult();
		HtGridLine htGridLine = LtmNytpln6D(yju4XAN5B8vaWQyoLta7_0, string_0);
		if (htGridLine != null)
		{
			double num = htGridLine.X2 - htGridLine.X1;
			double num2 = htGridLine.Y2 - htGridLine.Y1;
			double num3 = num * num + num2 * num2;
			if (num3 >= 1E-12)
			{
				List<(HtGridLine, double, double, double)> list = new List<(HtGridLine, double, double, double)>();
				foreach (HtGridLine grid in yju4XAN5B8vaWQyoLta7_0.Grids)
				{
					if (grid != htGridLine && Intersect(htGridLine, grid, out var x, out var y))
					{
						list.Add((grid, ((x - htGridLine.X1) * num + (y - htGridLine.Y1) * num2) / num3, Math.Round(x, 4), Math.Round(y, 4)));
					}
				}
				list = list.OrderBy(((HtGridLine Grid, double T, double X, double Y) c) => c.T).ToList();
				if (list.Count >= 2)
				{
					int num4 = 0;
					int num5 = list.Count - 1;
					if (!string.IsNullOrWhiteSpace(from))
					{
						num4 = list.FindIndex(((HtGridLine Grid, double T, double X, double Y) c) => MpqNyAjXtuY(c.Grid.Name, from));
						if (num4 < 0)
						{
							return femModelEditResult.Fail($"Trục '{from}' không cắt trục '{string_0}'. " + COCNyzYoqir(yju4XAN5B8vaWQyoLta7_0));
						}
					}
					if (!string.IsNullOrWhiteSpace(to))
					{
						num5 = list.FindIndex(((HtGridLine Grid, double T, double X, double Y) c) => MpqNyAjXtuY(c.Grid.Name, to));
						if (num5 < 0)
						{
							return femModelEditResult.Fail($"Trục '{to}' không cắt trục '{string_0}'. " + COCNyzYoqir(yju4XAN5B8vaWQyoLta7_0));
						}
					}
					if (num4 > num5)
					{
						int num6 = num4;
						num4 = num5;
						num5 = num6;
					}
					if (num4 != num5)
					{
						if (bool_0)
						{
							for (int num7 = num4; num7 < num5; num7++)
							{
								femModelEditResult.Merge(FemModelEditHelper.EYpNyvtJVBY(yju4XAN5B8vaWQyoLta7_0, list[num7].Item3, list[num7].Item4, list[num7 + 1].Item3, list[num7 + 1].Item4, htLevel_0.StoryIndex, htSectionCatalogItem_0));
							}
							return femModelEditResult;
						}
						femModelEditResult.Merge(FemModelEditHelper.EYpNyvtJVBY(yju4XAN5B8vaWQyoLta7_0, list[num4].Item3, list[num4].Item4, list[num5].Item3, list[num5].Item4, htLevel_0.StoryIndex, htSectionCatalogItem_0));
						return femModelEditResult;
					}
					return femModelEditResult.Fail("Điểm đầu và điểm cuối dầm trùng nhau.");
				}
				return femModelEditResult.Fail("Trục '" + string_0 + "' cần ít nhất 2 trục cắt qua để xác định dầm.");
			}
			return femModelEditResult.Fail("Trục '" + string_0 + "' có chiều dài bằng 0.");
		}
		return femModelEditResult.Fail("Không có trục '" + string_0 + "'. " + COCNyzYoqir(yju4XAN5B8vaWQyoLta7_0));
	}

	public static FemModelEditResult uGCNSMh3V61(HtFemEngine yju4XAN5B8vaWQyoLta7_0, object object_1, object object_2, object object_3, object object_4, HtLevel htLevel_0, HtSectionCatalogItem htSectionCatalogItem_0, double? nullable_0 = null, double? nullable_1 = null)
	{
		FemModelEditResult femModelEditResult = new FemModelEditResult();
		List<HtVec> list = new List<HtVec>();
		string[][] array = new string[4][]
		{
			new string[2]
			{
				(string)object_1,
				(string)object_3
			},
			new string[2]
			{
				(string)object_2,
				(string)object_3
			},
			new string[2]
			{
				(string)object_2,
				(string)object_4
			},
			new string[2]
			{
				(string)object_1,
				(string)object_4
			}
		};
		foreach (string[] array2 in array)
		{
			if (ep6NSVkt6l9(yju4XAN5B8vaWQyoLta7_0, array2[0] + "-" + array2[1], out var double_, out var double_2, out var string_))
			{
				list.Add(new HtVec(double_, double_2));
				continue;
			}
			return femModelEditResult.Fail(string_);
		}
		femModelEditResult.Merge(FemModelEditHelper.q9YNyQqpJMp(yju4XAN5B8vaWQyoLta7_0, list, htLevel_0.StoryIndex, htSectionCatalogItem_0, nullable_0, nullable_1));
		return femModelEditResult;
	}

	public static FemModelEditResult ANYNS9jQvsa(HtFemEngine yju4XAN5B8vaWQyoLta7_0, FemFrameGenerationSpec femFrameGenerationSpec_0)
	{
		FemModelEditResult femModelEditResult = new FemModelEditResult();
		if (femFrameGenerationSpec_0.GridX.Distinct().Count() < 2 || femFrameGenerationSpec_0.GridY.Distinct().Count() < 2)
		{
			return femModelEditResult.Fail("Cần ít nhất 2 trục theo mỗi phương (grid_x, grid_y).");
		}
		if (femFrameGenerationSpec_0.LevelElevations.Distinct().Count() >= 2)
		{
			if (femFrameGenerationSpec_0.ColumnSection != null)
			{
				if (femFrameGenerationSpec_0.BeamSectionX != null || femFrameGenerationSpec_0.BeamSectionY != null)
				{
					HtSectionCatalogItem htSectionCatalogItem_ = femFrameGenerationSpec_0.BeamSectionX ?? femFrameGenerationSpec_0.BeamSectionY;
					HtSectionCatalogItem htSectionCatalogItem_2 = femFrameGenerationSpec_0.BeamSectionY ?? femFrameGenerationSpec_0.BeamSectionX;
					if (femFrameGenerationSpec_0.ClearExisting)
					{
						yju4XAN5B8vaWQyoLta7_0.I6yN56wk26Q(1);
						yju4XAN5B8vaWQyoLta7_0.Grids.Clear();
						yju4XAN5B8vaWQyoLta7_0.Levels.Clear();
					}
					U5oNSsfjV9g(yju4XAN5B8vaWQyoLta7_0, femFrameGenerationSpec_0.GridX, femFrameGenerationSpec_0.GridY, femFrameGenerationSpec_0.LevelElevations, femFrameGenerationSpec_0.GridXNames, femFrameGenerationSpec_0.GridYNames, femFrameGenerationSpec_0.LevelNames);
					List<HtLevel> source = wZVNSLFFZ1x(yju4XAN5B8vaWQyoLta7_0);
					List<HtGridLine> list = A8sNydk7Ufo(yju4XAN5B8vaWQyoLta7_0);
					List<HtGridLine> list2 = VaJNypTGPlx(yju4XAN5B8vaWQyoLta7_0);
					foreach (HtGridLine item in list)
					{
						foreach (HtGridLine item2 in list2)
						{
							femModelEditResult.Merge(wSxNSe721MG(yju4XAN5B8vaWQyoLta7_0, item.X1, item2.Y1, source.First(), source.Last(), femFrameGenerationSpec_0.ColumnSection));
						}
					}
					{
						foreach (HtLevel item3 in source.Skip(1))
						{
							int count = femModelEditResult.Beams.Count;
							foreach (HtGridLine item4 in list2)
							{
								femModelEditResult.Merge(VIiNSlqxhEP(yju4XAN5B8vaWQyoLta7_0, item4.Name, null, null, item3, htSectionCatalogItem_));
							}
							foreach (HtGridLine item5 in list)
							{
								femModelEditResult.Merge(VIiNSlqxhEP(yju4XAN5B8vaWQyoLta7_0, item5.Name, null, null, item3, htSectionCatalogItem_2));
							}
							if (!(femFrameGenerationSpec_0.BeamWallLoad <= 0.0))
							{
								foreach (HtBeam item6 in femModelEditResult.Beams.Skip(count))
								{
									item6.CaseLineLoads["WALL"] = femFrameGenerationSpec_0.BeamWallLoad;
									item6.QWall = femFrameGenerationSpec_0.BeamWallLoad;
								}
							}
							if (femFrameGenerationSpec_0.SlabSection == null)
							{
								continue;
							}
							for (int i = 0; i + 1 < list.Count; i++)
							{
								for (int j = 0; j + 1 < list2.Count; j++)
								{
									femModelEditResult.Merge(uGCNSMh3V61(yju4XAN5B8vaWQyoLta7_0, list[i].Name, list[i + 1].Name, list2[j].Name, list2[j + 1].Name, item3, femFrameGenerationSpec_0.SlabSection, femFrameGenerationSpec_0.SlabDeadLoad, femFrameGenerationSpec_0.SlabLiveLoad));
								}
							}
						}
						return femModelEditResult;
					}
				}
				return femModelEditResult.Fail("Thiếu tiết diện dầm.");
			}
			return femModelEditResult.Fail("Thiếu tiết diện cột.");
		}
		return femModelEditResult.Fail("Cần ít nhất 2 cao độ tầng (chân cột và 1 tầng).");
	}

	public static List<FemValidationMessage> Validate(HtFemEngine e)
	{
		_003C_003Ec__DisplayClass21_0 CS_0024_003C_003E8__locals31 = new _003C_003Ec__DisplayClass21_0();
		CS_0024_003C_003E8__locals31.SGtGjabH8a1 = new List<FemValidationMessage>();
		foreach (string warning in FemMaterialLibrary.SSBNItimGwo(e).Warnings)
		{
			CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("warning", "section", string.Empty, warning);
		}
		if (e.Levels.Count < 2)
		{
			CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "model", string.Empty, "Mô hình cần ít nhất 2 tầng (chân cột và 1 tầng).");
		}
		if (e.Columns.Count == 0 && e.Beams.Count == 0 && e.Walls.Count == 0)
		{
			CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "model", string.Empty, "Mô hình chưa có cột, dầm hoặc vách.");
		}
		foreach (HtBeam beam in e.Beams)
		{
			if (beam.N1 == null || beam.N2 == null)
			{
				CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "beam", beam.Name, "Dầm thiếu nút đầu / cuối.");
				continue;
			}
			double num = beam.N2.X - beam.N1.X;
			double num2 = beam.N2.Y - beam.N1.Y;
			double num3 = beam.N2.Z - beam.N1.Z;
			double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
			if (!(num4 >= 0.1))
			{
				CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "beam", beam.Name, "Dầm quá ngắn (" + F(num4) + " m).");
			}
			if (!beam.IsNullSection && beam.SectionItem == null)
			{
				CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "beam", beam.Name, "Dầm chưa có tiết diện.");
			}
		}
		foreach (IGrouping<string, HtBeam> item3 in from htBeam3 in e.Beams
			where htBeam3.N1 != null && htBeam3.N2 != null
			group htBeam3 by Math.Min(htBeam3.N1.Id, htBeam3.N2.Id) + "_" + Math.Max(htBeam3.N1.Id, htBeam3.N2.Id) into g
			where g.Count() > 1
			select g)
		{
			CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "beam", string.Join(", ", item3.Select((HtBeam htBeam3) => htBeam3.Name)), "Các dầm trùng nhau (cùng 2 nút).");
		}
		for (int num5 = 0; num5 < e.Beams.Count; num5++)
		{
			HtBeam htBeam = e.Beams[num5];
			if (htBeam.N1 == null || htBeam.N2 == null)
			{
				continue;
			}
			HtVec htVec = new HtVec(htBeam.N1.X, htBeam.N1.Y, htBeam.N1.Z);
			HtVec htVec2 = new HtVec(htBeam.N2.X, htBeam.N2.Y, htBeam.N2.Z) - htVec;
			double length = htVec2.Length;
			if (length < 0.1)
			{
				continue;
			}
			HtVec htVec3 = htVec2 / length;
			for (int num6 = num5 + 1; num6 < e.Beams.Count; num6++)
			{
				HtBeam htBeam2 = e.Beams[num6];
				if (htBeam2.N1 == null || htBeam2.N2 == null || (Math.Min(htBeam.N1.Id, htBeam.N2.Id) == Math.Min(htBeam2.N1.Id, htBeam2.N2.Id) && Math.Max(htBeam.N1.Id, htBeam.N2.Id) == Math.Max(htBeam2.N1.Id, htBeam2.N2.Id)))
				{
					continue;
				}
				HtVec htVec4 = new HtVec(htBeam2.N1.X, htBeam2.N1.Y, htBeam2.N1.Z);
				HtVec htVec5 = new HtVec(htBeam2.N2.X, htBeam2.N2.Y, htBeam2.N2.Z);
				HtVec htVec6 = htVec5 - htVec4;
				double length2 = htVec6.Length;
				if (length2 < 0.1)
				{
					continue;
				}
				HtVec b = htVec6 / length2;
				if (htVec3.Cross(b).Length >= 0.02)
				{
					continue;
				}
				HtVec htVec7 = htVec4 - htVec;
				double num7 = htVec7.Dot(htVec3);
				if (!((htVec7 - htVec3 * num7).Length >= 0.02))
				{
					double val = (htVec5 - htVec).Dot(htVec3);
					double num8 = Math.Min(length, Math.Max(num7, val)) - Math.Max(0.0, Math.Min(num7, val));
					if (num8 > 0.05)
					{
						CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "beam", htBeam.Name + ", " + htBeam2.Name, "Dam chong lap cung phuong (doan chong " + F(num8) + " m).");
					}
				}
			}
		}
		foreach (HtColumn column in e.Columns)
		{
			if (column.NBot == null || column.NTop == null)
			{
				CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "column", column.Name, "Cột thiếu nút chân / đỉnh.");
				continue;
			}
			if (!(Math.Abs(column.NTop.Z - column.NBot.Z) >= 0.1))
			{
				CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "column", column.Name, "Cột quá ngắn (" + F(Math.Abs(column.NTop.Z - column.NBot.Z)) + " m).");
			}
			if (column.SectionItem == null)
			{
				CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "column", column.Name, "Cột chưa có tiết diện.");
			}
		}
		foreach (IGrouping<string, HtColumn> item4 in from c in e.Columns
			where c.NBot != null && c.NTop != null
			group c by c.NBot.Id + "_" + c.NTop.Id into g
			where g.Count() > 1
			select g)
		{
			CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "column", string.Join(", ", item4.Select((HtColumn c) => c.Name)), "Các cột trùng nhau (cùng 2 nút).");
		}
		for (int num9 = 0; num9 < e.Walls.Count; num9++)
		{
			HtWall htWall = e.Walls[num9];
			if (!(htWall.Length >= 0.1))
			{
				CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "wall", htWall.Name, "Vach qua ngan (" + F(htWall.Length) + " m).");
			}
			if (!(htWall.Height >= 0.1))
			{
				CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "wall", htWall.Name, "Chieu cao vach qua nho (" + F(htWall.Height) + " m).");
			}
			if (!(htWall.Thickness > 0.01))
			{
				CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "wall", htWall.Name, "Chieu day vach khong hop le.");
			}
			if (htWall.SectionItem == null)
			{
				CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("warning", "wall", htWall.Name, "Vach chua co tiet dien.");
			}
			for (int num10 = num9 + 1; num10 < e.Walls.Count; num10++)
			{
				HtWall htWall2 = e.Walls[num10];
				if (((Math.Abs(htWall.X1 - htWall2.X1) <= 0.02 && Math.Abs(htWall.Y1 - htWall2.Y1) <= 0.02 && Math.Abs(htWall.X2 - htWall2.X2) <= 0.02 && !(Math.Abs(htWall.Y2 - htWall2.Y2) > 0.02)) || (Math.Abs(htWall.X1 - htWall2.X2) <= 0.02 && Math.Abs(htWall.Y1 - htWall2.Y2) <= 0.02 && Math.Abs(htWall.X2 - htWall2.X1) <= 0.02 && Math.Abs(htWall.Y2 - htWall2.Y1) <= 0.02)) & (!(Math.Abs(Math.Min(htWall.ZBot, htWall.ZTop) - Math.Min(htWall2.ZBot, htWall2.ZTop)) > 0.05) && Math.Abs(Math.Max(htWall.ZBot, htWall.ZTop) - Math.Max(htWall2.ZBot, htWall2.ZTop)) <= 0.05))
				{
					CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "wall", htWall.Name + ", " + htWall2.Name, "Cac vach trung nhau cung toa do.");
				}
			}
		}
		if (e.Columns.Count > 0)
		{
			double kAqGj4iHTYk = double.MaxValue;
			foreach (HtColumn column2 in e.Columns)
			{
				if (column2.NBot != null && column2.NBot.Z < kAqGj4iHTYk)
				{
					kAqGj4iHTYk = column2.NBot.Z;
				}
			}
			foreach (HtWall wall in e.Walls)
			{
				double num11 = Math.Min(wall.ZBot, wall.ZTop);
				if (num11 < kAqGj4iHTYk)
				{
					kAqGj4iHTYk = num11;
				}
			}
			if (kAqGj4iHTYk == double.MaxValue)
			{
				kAqGj4iHTYk = 0.0;
			}
			HashSet<int> L8rGjox9eqo = new HashSet<int>(from c in e.Columns
				where c.NTop != null
				select c.NTop.Id);
			foreach (HtBeam beam2 in e.Beams)
			{
				if (beam2.N1 != null)
				{
					L8rGjox9eqo.Add(beam2.N1.Id);
				}
				if (beam2.N2 != null)
				{
					L8rGjox9eqo.Add(beam2.N2.Id);
				}
			}
			foreach (HtWall wall2 in e.Walls)
			{
				double double_ = Math.Max(wall2.ZBot, wall2.ZTop);
				HtNode htNode = FemModelEditHelper.ewiNycSwZQ6(e, wall2.X1, wall2.Y1, double_);
				HtNode htNode2 = FemModelEditHelper.ewiNycSwZQ6(e, wall2.X2, wall2.Y2, double_);
				if (htNode != null)
				{
					L8rGjox9eqo.Add(htNode.Id);
				}
				if (htNode2 != null)
				{
					L8rGjox9eqo.Add(htNode2.Id);
				}
			}
			foreach (HtColumn item5 in e.Columns.Where((HtColumn c) => c.NBot != null && !(c.NBot.Z <= kAqGj4iHTYk + 0.05) && !L8rGjox9eqo.Contains(c.NBot.Id)))
			{
				CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("warning", "column", item5.Name, "Chân cột ở cao độ " + F(item5.NBot.Z) + " m không có cột hay dầm đỡ bên dưới.");
			}
		}
		foreach (HtSlab item6 in e.Slabs.Where((HtSlab s) => !(s.Thickness <= 0.01) && !s.IsPureOpening))
		{
			if (item6.SectionItem == null)
			{
				CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "slab", item6.Name, "Sàn chưa có tiết diện.");
			}
			if (item6.Boundary.Count > 0 && item6.Boundary.Count < 3)
			{
				CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "slab", item6.Name, "Biên sàn có dưới 3 đỉnh.");
			}
		}
		CS_0024_003C_003E8__locals31.TMbGjK5KqYw = new HashSet<int>();
		foreach (HtBeam beam3 in e.Beams)
		{
			if (beam3.N1 != null)
			{
				CS_0024_003C_003E8__locals31.TMbGjK5KqYw.Add(beam3.N1.Id);
			}
			if (beam3.N2 != null)
			{
				CS_0024_003C_003E8__locals31.TMbGjK5KqYw.Add(beam3.N2.Id);
			}
		}
		foreach (HtColumn column3 in e.Columns)
		{
			if (column3.NBot != null)
			{
				CS_0024_003C_003E8__locals31.TMbGjK5KqYw.Add(column3.NBot.Id);
			}
			if (column3.NTop != null)
			{
				CS_0024_003C_003E8__locals31.TMbGjK5KqYw.Add(column3.NTop.Id);
			}
		}
		foreach (HtWall wall3 in e.Walls)
		{
			double item = Math.Min(wall3.ZBot, wall3.ZTop);
			double item2 = Math.Max(wall3.ZBot, wall3.ZTop);
			(double, double, double)[] array = new (double, double, double)[4]
			{
				(wall3.X1, wall3.Y1, item),
				(wall3.X2, wall3.Y2, item),
				(wall3.X2, wall3.Y2, item2),
				(wall3.X1, wall3.Y1, item2)
			};
			for (int num12 = 0; num12 < array.Length; num12++)
			{
				(double, double, double) tuple = array[num12];
				HtNode htNode3 = FemModelEditHelper.ewiNycSwZQ6(e, tuple.Item1, tuple.Item2, tuple.Item3);
				if (htNode3 != null)
				{
					CS_0024_003C_003E8__locals31.TMbGjK5KqYw.Add(htNode3.Id);
				}
			}
		}
		int num13 = Enumerable.Count(e.Nodes, (HtNode n) => !CS_0024_003C_003E8__locals31.TMbGjK5KqYw.Contains(n.Id));
		if (num13 > 0)
		{
			CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("warning", "node", string.Empty, $"{num13} nút không thuộc dầm / cột nào.");
		}
		if (e.Nodes.Select((HtNode n) => n.Id).Distinct().Count() != e.Nodes.Count)
		{
			CS_0024_003C_003E8__locals31.Wi1Gjqdj6Jt("error", "node", string.Empty, "Có nút trùng Id.");
		}
		return CS_0024_003C_003E8__locals31.SGtGjabH8a1;
	}

	internal static bool v0yXo66FMc3XCgqeaGUq()
	{
		return aLITU56FlyjJ3RIZZIcq == null;
	}
}
