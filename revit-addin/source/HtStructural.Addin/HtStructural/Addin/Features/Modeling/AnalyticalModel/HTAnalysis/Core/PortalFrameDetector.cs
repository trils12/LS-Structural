using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class PortalFrameDetector
{
	private static object NUuUxp6YWeoBG61fJ2IW;

	public static List<PortalFrame> aVsN1tC2mNE(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		List<PortalFrame> list = new List<PortalFrame>();
		if (yju4XAN5B8vaWQyoLta7_0 == null || (yju4XAN5B8vaWQyoLta7_0.Columns.Count == 0 && yju4XAN5B8vaWQyoLta7_0.Beams.Count == 0))
		{
			return list;
		}
		List<HtBeam> list2 = yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam b) => b.N1 != null && b.N2 != null && Math.Abs(b.N2.Z - b.N1.Z) > 0.05).ToList();
		string WD7GbCaWH7T;
		if (list2.Count <= 0)
		{
			int num = (from c in yju4XAN5B8vaWQyoLta7_0.Columns
				where c.NBot != null
				select Math.Round(c.NBot.X, 1)).Distinct().Count();
			int num2 = (from c in yju4XAN5B8vaWQyoLta7_0.Columns
				where c.NBot != null
				select Math.Round(c.NBot.Y, 1)).Distinct().Count();
			WD7GbCaWH7T = ((num2 < num) ? "X" : "Y");
		}
		else
		{
			int num3 = Enumerable.Count(list2, (HtBeam b) => Math.Abs(b.N2.X - b.N1.X) > Math.Abs(b.N2.Y - b.N1.Y));
			int num4 = Enumerable.Count(list2, (HtBeam b) => Math.Abs(b.N2.Y - b.N1.Y) > Math.Abs(b.N2.X - b.N1.X));
			WD7GbCaWH7T = ((num3 < num4) ? "X" : "Y");
		}
		List<double> list3 = new List<double>();
		foreach (HtColumn column in yju4XAN5B8vaWQyoLta7_0.Columns)
		{
			if (column.NBot != null)
			{
				list3.Add((!(WD7GbCaWH7T == "Y")) ? column.NBot.X : column.NBot.Y);
			}
			if (column.NTop != null)
			{
				list3.Add((!(WD7GbCaWH7T == "Y")) ? column.NTop.X : column.NTop.Y);
			}
		}
		foreach (HtBeam beam in yju4XAN5B8vaWQyoLta7_0.Beams)
		{
			if (beam.N1 != null && beam.N2 != null)
			{
				double num5 = ((!(WD7GbCaWH7T == "Y")) ? beam.N1.X : beam.N1.Y);
				double num6 = ((!(WD7GbCaWH7T == "Y")) ? beam.N2.X : beam.N2.Y);
				if (Math.Abs(num5 - num6) < 0.15)
				{
					list3.Add((num5 + num6) * 0.5);
				}
			}
		}
		if (list3.Count != 0)
		{
			list3.Sort();
			List<double> list4 = new List<double>();
			foreach (double item in list3)
			{
				if (list4.Count == 0 || !(Math.Abs(item - list4.Last()) < 0.15))
				{
					list4.Add(item);
				}
				else
				{
					list4[list4.Count - 1] = (list4.Last() + item) * 0.5;
				}
			}
			for (int num7 = 0; num7 < list4.Count; num7++)
			{
				double num8 = list4[num7];
				PortalFrame portalFrame2 = new PortalFrame
				{
					FrameIndex = num7 + 1,
					Name = $"Khung_Truc_{num7 + 1}",
					PlaneCoord = num8,
					PlaneAxis = WD7GbCaWH7T
				};
				foreach (HtColumn column2 in yju4XAN5B8vaWQyoLta7_0.Columns)
				{
					if (column2.NBot != null && column2.NTop != null)
					{
						double num9 = ((!(WD7GbCaWH7T == "Y")) ? column2.NBot.X : column2.NBot.Y);
						double num10 = ((!(WD7GbCaWH7T == "Y")) ? column2.NTop.X : column2.NTop.Y);
						if (Math.Abs(num9 - num8) < 0.15 && Math.Abs(num10 - num8) < 0.15)
						{
							portalFrame2.Columns.Add(column2);
						}
					}
				}
				foreach (HtBeam beam2 in yju4XAN5B8vaWQyoLta7_0.Beams)
				{
					if (beam2.N1 == null || beam2.N2 == null)
					{
						continue;
					}
					double num11 = ((!(WD7GbCaWH7T == "Y")) ? beam2.N1.X : beam2.N1.Y);
					double num12 = ((!(WD7GbCaWH7T == "Y")) ? beam2.N2.X : beam2.N2.Y);
					if (Math.Abs(num11 - num8) < 0.15 && Math.Abs(num12 - num8) < 0.15)
					{
						if (((beam2.L <= 0.0) ? Math.Sqrt(Math.Pow(beam2.N2.X - beam2.N1.X, 2.0) + Math.Pow(beam2.N2.Y - beam2.N1.Y, 2.0) + Math.Pow(beam2.N2.Z - beam2.N1.Z, 2.0)) : beam2.L) <= 0.5)
						{
							portalFrame2.GirtsOrOthers.Add(beam2);
						}
						else
						{
							portalFrame2.Rafters.Add(beam2);
						}
					}
				}
				if (portalFrame2.Columns.Count > 0)
				{
					double num13 = portalFrame2.Columns.Min((HtColumn c) => (WD7GbCaWH7T == "Y") ? (c.NBot?.X ?? 0.0) : (c.NBot?.Y ?? 0.0));
					double num14 = portalFrame2.Columns.Max((HtColumn c) => (WD7GbCaWH7T == "Y") ? (c.NBot?.X ?? 0.0) : (c.NBot?.Y ?? 0.0));
					portalFrame2.TotalSpan = Math.Max(1.0, num14 - num13);
					portalFrame2.EaveHeight = portalFrame2.Columns.Max((HtColumn c) => c.NTop?.Z ?? 0.0);
				}
				if (portalFrame2.Rafters.Count <= 0)
				{
					portalFrame2.RidgeHeight = portalFrame2.EaveHeight;
				}
				else
				{
					portalFrame2.RidgeHeight = portalFrame2.Rafters.Max((HtBeam r) => Math.Max(r.N1?.Z ?? 0.0, r.N2?.Z ?? 0.0));
				}
				if (portalFrame2.Columns.Count > 0 || portalFrame2.Rafters.Count > 0)
				{
					list.Add(portalFrame2);
				}
			}
			int count = list.Count;
			switch (count)
			{
			default:
			{
				for (int num16 = 0; num16 < count; num16++)
				{
					if (num16 != 0)
					{
						if (num16 != count - 1)
						{
							double num17 = Math.Abs(list[num16].PlaneCoord - list[num16 - 1].PlaneCoord);
							double num18 = Math.Abs(list[num16 + 1].PlaneCoord - list[num16].PlaneCoord);
							list[num16].TributaryWidth = (num17 + num18) * 0.5;
							list[num16].IsGableFrame = false;
						}
						else
						{
							double num19 = Math.Abs(list[count - 1].PlaneCoord - list[count - 2].PlaneCoord);
							list[num16].TributaryWidth = num19 * 0.5;
							list[num16].IsGableFrame = true;
						}
					}
					else
					{
						double num20 = Math.Abs(list[1].PlaneCoord - list[0].PlaneCoord);
						list[num16].TributaryWidth = num20 * 0.5;
						list[num16].IsGableFrame = true;
					}
				}
				break;
			}
			case 1:
				list[0].TributaryWidth = 6.0;
				list[0].IsGableFrame = false;
				break;
			case 2:
			{
				double num15 = Math.Abs(list[1].PlaneCoord - list[0].PlaneCoord);
				list[0].TributaryWidth = num15 * 0.5;
				list[0].IsGableFrame = true;
				list[1].TributaryWidth = num15 * 0.5;
				list[1].IsGableFrame = true;
				break;
			}
			}
			yju4XAN5B8vaWQyoLta7_0.PortalFrames.Clear();
			yju4XAN5B8vaWQyoLta7_0.PortalFrames.AddRange(list);
			return list;
		}
		return list;
	}

	public static void nmkN1zAxMZJ(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string string_0, double double_0, double double_1 = 0.0, double double_2 = 0.0, bool bool_0 = true)
	{
		List<PortalFrame> list = aVsN1tC2mNE(yju4XAN5B8vaWQyoLta7_0);
		if (list.Count == 0)
		{
			return;
		}
		foreach (PortalFrame item in list)
		{
			double tributaryWidth = item.TributaryWidth;
			if (!(Math.Abs(double_0) <= 0.0001))
			{
				double num = double_0 * tributaryWidth;
				foreach (HtBeam rafter in item.Rafters)
				{
					rafter.CaseLineLoads[string_0] = num;
					if (bool_0 && (string_0.Equals("DEAD", StringComparison.OrdinalIgnoreCase) || string_0.Equals("SDL", StringComparison.OrdinalIgnoreCase)))
					{
						rafter.QSlab = num;
					}
				}
			}
			if (Math.Abs(double_1) > 0.0001 && item.Columns.Count > 0)
			{
				HtColumn htColumn = item.Columns.OrderBy((HtColumn c) => c.NBot?.X ?? 0.0).First();
				double x = (htColumn.V = double_1 * tributaryWidth);
				if (yju4XAN5B8vaWQyoLta7_0.FemModel != null && htColumn.NBot != null && htColumn.NTop != null)
				{
					yju4XAN5B8vaWQyoLta7_0.FemModel.Loads.Add(new FemFrameLoad
					{
						PqZNSOVyZdB = htColumn.Id,
						Case = string_0,
						JndNSqJn3ot = new HtVec(htColumn.NBot.X, htColumn.NBot.Y, htColumn.NBot.Z),
						End = new HtVec(htColumn.NTop.X, htColumn.NTop.Y, htColumn.NTop.Z),
						Force = new HtVec(x, 0.0),
						GGQNSghhbA2 = new HtVec(x, 0.0),
						lNJNSK8uVjR = false
					});
				}
			}
			if (Math.Abs(double_2) > 0.0001 && item.Columns.Count > 1)
			{
				HtColumn htColumn2 = item.Columns.OrderByDescending((HtColumn c) => c.NBot?.X ?? 0.0).First();
				double x2 = (htColumn2.V = double_2 * tributaryWidth);
				if (yju4XAN5B8vaWQyoLta7_0.FemModel != null && htColumn2.NBot != null && htColumn2.NTop != null)
				{
					yju4XAN5B8vaWQyoLta7_0.FemModel.Loads.Add(new FemFrameLoad
					{
						PqZNSOVyZdB = htColumn2.Id,
						Case = string_0,
						JndNSqJn3ot = new HtVec(htColumn2.NBot.X, htColumn2.NBot.Y, htColumn2.NBot.Z),
						End = new HtVec(htColumn2.NTop.X, htColumn2.NTop.Y, htColumn2.NTop.Z),
						Force = new HtVec(x2, 0.0),
						GGQNSghhbA2 = new HtVec(x2, 0.0),
						lNJNSK8uVjR = false
					});
				}
			}
		}
	}

	internal static bool GehFEv6Y8Ud3Q37wh907()
	{
		return NUuUxp6YWeoBG61fJ2IW == null;
	}
}
