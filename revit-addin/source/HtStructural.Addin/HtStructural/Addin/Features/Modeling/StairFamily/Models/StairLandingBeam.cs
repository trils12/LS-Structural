using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.StairFamily.Models;

public sealed class StairLandingBeam
{
	internal static object VXZ8lfrCbSOuFDPLEafl;

	public StairPlanPoint Start { get; set; } = new StairPlanPoint();

	public StairPlanPoint End { get; set; } = new StairPlanPoint();

	public double WidthMm { get; set; } = 200.0;

	public double HeightMm { get; set; } = 300.0;

	public double StructureTopMm { get; set; }

	public double OutwardX { get; set; }

	public double OutwardY { get; set; }

	public List<StairPlanPoint> TopProfile { get; set; } = new List<StairPlanPoint>();

	public double LengthMm => Math.Sqrt(Math.Pow(End.X - Start.X, 2.0) + Math.Pow(End.Y - Start.Y, 2.0));

	public bool IsValid
	{
		get
		{
			if (LengthMm <= 1.0 || !(WidthMm > 1.0))
			{
				return false;
			}
			return HeightMm > 1.0;
		}
	}

	public List<StairPlanPoint> BuildSideProfile()
	{
		List<StairPlanPoint> list = BuildTopPolyline();
		List<StairPlanPoint> list2 = list.Select((StairPlanPoint point) => new StairPlanPoint(point.X, point.Y)).ToList();
		List<StairPlanPoint> list3 = BuildTrimmedBottom(list, HeightMm);
		for (int num = list3.Count - 1; num >= 0; num--)
		{
			list2.Add(list3[num]);
		}
		return list2;
	}

	public List<StairPlanPoint> BuildTopPolyline()
	{
		return MergeCollinear(CollapseSteepSegments((TopProfile != null && TopProfile.Count >= 2) ? TopProfile : new List<StairPlanPoint>
		{
			new StairPlanPoint(0.0, StructureTopMm),
			new StairPlanPoint(LengthMm, StructureTopMm)
		}));
	}

	private static List<StairPlanPoint> CollapseSteepSegments(List<StairPlanPoint> line)
	{
		List<StairPlanPoint> list = new List<StairPlanPoint>(line);
		for (int i = 0; i + 1 < list.Count; i++)
		{
			double value = list[i + 1].X - list[i].X;
			double value2 = list[i + 1].Y - list[i].Y;
			if (Math.Abs(value) >= 0.5 && !(Math.Abs(value2) <= 4.0 * Math.Abs(value)))
			{
				double x = (list[i].X + list[i + 1].X) / 2.0;
				list[i] = new StairPlanPoint(x, list[i].Y);
				list[i + 1] = new StairPlanPoint(x, list[i + 1].Y);
			}
		}
		return list;
	}

	public List<StairPlanPoint> BuildBottomPolyline()
	{
		return BuildTrimmedBottom(BuildTopPolyline(), HeightMm);
	}

	public static double EvaluateProfile(IReadOnlyList<StairPlanPoint> line, double station)
	{
		if (line == null || line.Count == 0)
		{
			return 0.0;
		}
		for (int i = 0; i + 1 < line.Count; i++)
		{
			double x = line[i].X;
			double x2 = line[i + 1].X;
			if (x2 - x >= 0.001 && !(station < x - 0.001) && !(station > x2 + 0.001))
			{
				return line[i].Y + (line[i + 1].Y - line[i].Y) * (station - x) / (x2 - x);
			}
		}
		if (!(station > line[0].X))
		{
			return line[0].Y;
		}
		return line[line.Count - 1].Y;
	}

	private static List<StairPlanPoint> BuildTrimmedBottom(List<StairPlanPoint> top, double heightMm)
	{
		List<StairPlanPoint> bottom = new List<StairPlanPoint>();
		for (int i = 0; i + 1 < top.Count; i++)
		{
			double num = top[i + 1].X - top[i].X;
			double num2 = top[i + 1].Y - top[i].Y;
			if (Math.Abs(num) >= 0.5)
			{
				double num3 = num2 / num;
				double num4 = heightMm * Math.Sqrt(1.0 + num3 * num3);
				bottom.Add(new StairPlanPoint(top[i].X, top[i].Y - num4));
				bottom.Add(new StairPlanPoint(top[i + 1].X, top[i + 1].Y - num4));
			}
		}
		if (bottom.Count >= 2)
		{
			List<double> list = new List<double>();
			for (int j = 0; j + 1 < top.Count; j++)
			{
				if (!(Math.Abs(top[j + 1].X - top[j].X) >= 0.5) && Math.Abs(top[j + 1].Y - top[j].Y) > 20.0)
				{
					list.Add(top[j].X);
				}
			}
			int index = 1;
			while (index + 2 < bottom.Count)
			{
				bool flag;
				if (!(flag = !(Math.Abs(bottom[index + 1].X - bottom[index].X) >= 0.5) && Math.Abs(bottom[index + 1].Y - bottom[index].Y) > 0.5) || !list.Any((double station) => Math.Abs(station - bottom[index].X) < 0.5))
				{
					if (!flag || !TryIntersect(bottom[index - 1], bottom[index], bottom[index + 1], bottom[index + 2], out var crossing))
					{
						index++;
						continue;
					}
					bottom[index] = crossing;
					bottom.RemoveAt(index + 1);
				}
				else
				{
					OffsetBottomJoint(bottom, index, heightMm);
					index += 2;
				}
			}
			return MergeCollinear(bottom);
		}
		return top.Select((StairPlanPoint point) => new StairPlanPoint(point.X, point.Y - heightMm)).ToList();
	}

	private static void OffsetBottomJoint(List<StairPlanPoint> bottom, int index, double heightMm)
	{
		if (!(heightMm > 1.0) || index < 1 || index + 2 >= bottom.Count)
		{
			return;
		}
		StairPlanPoint stairPlanPoint = bottom[index - 1];
		StairPlanPoint stairPlanPoint2 = bottom[index];
		StairPlanPoint stairPlanPoint3 = bottom[index + 1];
		StairPlanPoint stairPlanPoint4 = bottom[index + 2];
		double num = stairPlanPoint2.X - stairPlanPoint.X;
		double num2 = stairPlanPoint4.X - stairPlanPoint3.X;
		if (Math.Abs(num) >= 0.5 && Math.Abs(num2) >= 0.5)
		{
			double num3 = (stairPlanPoint2.Y - stairPlanPoint.Y) / num;
			double num4 = (stairPlanPoint4.Y - stairPlanPoint3.Y) / num2;
			double x = stairPlanPoint2.X;
			double num5 = ((stairPlanPoint2.Y >= stairPlanPoint3.Y) ? (0.0 - heightMm) : heightMm);
			double num6 = ((num5 <= 0.0) ? Math.Max(x + num5, stairPlanPoint.X + 0.5) : Math.Min(x + num5, stairPlanPoint4.X - 0.5));
			if (Math.Abs(num6 - x) >= 0.5)
			{
				bottom[index] = new StairPlanPoint(num6, stairPlanPoint2.Y + num3 * (num6 - x));
				bottom[index + 1] = new StairPlanPoint(num6, stairPlanPoint3.Y + num4 * (num6 - x));
			}
		}
	}

	private static bool TryIntersect(StairPlanPoint firstStart, StairPlanPoint firstEnd, StairPlanPoint secondStart, StairPlanPoint secondEnd, out StairPlanPoint crossing)
	{
		crossing = null;
		double num = firstEnd.X - firstStart.X;
		double num2 = firstEnd.Y - firstStart.Y;
		double num3 = secondEnd.X - secondStart.X;
		double num4 = secondEnd.Y - secondStart.Y;
		double num5 = num * num4 - num2 * num3;
		if (Math.Abs(num5) >= 1E-09)
		{
			double num6 = ((secondStart.X - firstStart.X) * num4 - (secondStart.Y - firstStart.Y) * num3) / num5;
			double num7 = firstStart.X + num * num6;
			double num8 = Math.Min(Math.Min(firstStart.X, firstEnd.X), Math.Min(secondStart.X, secondEnd.X));
			double num9 = Math.Max(Math.Max(firstStart.X, firstEnd.X), Math.Max(secondStart.X, secondEnd.X));
			if (!(num7 >= num8 - 0.5) || !(num7 <= num9 + 0.5))
			{
				return false;
			}
			crossing = new StairPlanPoint(num7, firstStart.Y + num2 * num6);
			return true;
		}
		return false;
	}

	private static List<StairPlanPoint> MergeCollinear(List<StairPlanPoint> line)
	{
		List<StairPlanPoint> list = new List<StairPlanPoint>();
		foreach (StairPlanPoint item in line)
		{
			if (list.Count > 0 && Math.Abs(list[list.Count - 1].X - item.X) < 0.2 && Math.Abs(list[list.Count - 1].Y - item.Y) < 0.2)
			{
				continue;
			}
			list.Add(item);
			while (list.Count >= 3)
			{
				StairPlanPoint stairPlanPoint = list[list.Count - 3];
				StairPlanPoint stairPlanPoint2 = list[list.Count - 2];
				StairPlanPoint stairPlanPoint3 = list[list.Count - 1];
				double num = stairPlanPoint3.X - stairPlanPoint.X;
				double num2 = stairPlanPoint3.Y - stairPlanPoint.Y;
				double num3 = Math.Sqrt(num * num + num2 * num2);
				if (num3 < 1E-09 || Math.Abs(num * (stairPlanPoint2.Y - stairPlanPoint.Y) - num2 * (stairPlanPoint2.X - stairPlanPoint.X)) / num3 > 0.2)
				{
					break;
				}
				list.RemoveAt(list.Count - 2);
			}
		}
		return list;
	}

	public List<StairPlanPoint> BuildPlanSection()
	{
		return new List<StairPlanPoint>
		{
			new StairPlanPoint(Start.X, Start.Y),
			new StairPlanPoint(End.X, End.Y),
			new StairPlanPoint(End.X + OutwardX * WidthMm, End.Y + OutwardY * WidthMm),
			new StairPlanPoint(Start.X + OutwardX * WidthMm, Start.Y + OutwardY * WidthMm)
		};
	}

	internal static bool dELFkYrCvSBG6JfLQ7Cu()
	{
		return VXZ8lfrCbSOuFDPLEafl == null;
	}
}
