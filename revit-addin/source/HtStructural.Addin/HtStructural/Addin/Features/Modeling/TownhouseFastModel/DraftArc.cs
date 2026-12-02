using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public readonly struct DraftArc(DraftPoint draftPoint_3, DraftPoint draftPoint_4, DraftPoint draftPoint_5) : IEquatable<DraftArc>
{
	[CompilerGenerated]
	private readonly DraftPoint zX9lgtePyg2 = draftPoint_3;

	[CompilerGenerated]
	private readonly DraftPoint xOulgzLI44f = draftPoint_4;

	[CompilerGenerated]
	private readonly DraftPoint rmslaVF5WS6 = draftPoint_5;

	internal static object Vv2yd2QXpOZjXAXhIrDr;

	public DraftPoint Start
	{
		[CompilerGenerated]
		get
		{
			return zX9lgtePyg2;
		}
	}

	public DraftPoint Mid
	{
		[CompilerGenerated]
		get
		{
			return xOulgzLI44f;
		}
	}

	public DraftPoint End
	{
		[CompilerGenerated]
		get
		{
			return rmslaVF5WS6;
		}
	}

	public bool G89lgFZ2GWg(out DraftPoint draftPoint_3, out double double_0, out double double_1, out double double_2)
	{
		draftPoint_3 = new DraftPoint(0.0, 0.0);
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		double x = Start.X;
		double y = Start.Y;
		double x2 = Mid.X;
		double y2 = Mid.Y;
		double x3 = End.X;
		double y3 = End.Y;
		double num = 2.0 * (x * (y2 - y3) + x2 * (y3 - y) + x3 * (y - y2));
		if (Math.Abs(num) >= 0.0001)
		{
			double num2 = ((x * x + y * y) * (y2 - y3) + (x2 * x2 + y2 * y2) * (y3 - y) + (x3 * x3 + y3 * y3) * (y - y2)) / num;
			double num3 = ((x * x + y * y) * (x3 - x2) + (x2 * x2 + y2 * y2) * (x - x3) + (x3 * x3 + y3 * y3) * (x2 - x)) / num;
			draftPoint_3 = new DraftPoint(num2, num3);
			double_0 = Math.Sqrt((x - num2) * (x - num2) + (y - num3) * (y - num3));
			double num4 = Math.Atan2(y - num3, x - num2);
			double num5 = Math.Atan2(y2 - num3, x2 - num2);
			double num6 = Math.Atan2(y3 - num3, x3 - num2);
			double num7 = JbZlgYf1tWn(num5 - num4);
			double num8 = JbZlgYf1tWn(num6 - num4);
			if (num7 >= num8)
			{
				double_1 = num4;
				double_2 = num8 - Math.PI * 2.0;
			}
			else
			{
				double_1 = num4;
				double_2 = num8;
			}
			return true;
		}
		return false;
	}

	private static double JbZlgYf1tWn(double double_0)
	{
		while (double_0 < 0.0)
		{
			double_0 += Math.PI * 2.0;
		}
		while (double_0 >= Math.PI * 2.0)
		{
			double_0 -= Math.PI * 2.0;
		}
		return double_0;
	}

	public IReadOnlyList<DraftPoint> KkClgdJC6Lt(int int_0 = 24)
	{
		if (int_0 < 2)
		{
			int_0 = 2;
		}
		List<DraftPoint> list = new List<DraftPoint>(int_0 + 1);
		if (!G89lgFZ2GWg(out var loI0k5lg2Z3RJo5lEPGj_, out var double_, out var double_2, out var double_3))
		{
			for (int i = 0; i <= int_0; i++)
			{
				double num = (double)i / (double)int_0;
				double double_4 = Start.X + (End.X - Start.X) * num;
				double double_5 = Start.Y + (End.Y - Start.Y) * num;
				list.Add(new DraftPoint(double_4, double_5));
			}
		}
		else
		{
			for (int j = 0; j <= int_0; j++)
			{
				double num2 = (double)j / (double)int_0;
				double num3 = double_2 + double_3 * num2;
				double double_6 = loI0k5lg2Z3RJo5lEPGj_.X + double_ * Math.Cos(num3);
				double double_7 = loI0k5lg2Z3RJo5lEPGj_.Y + double_ * Math.Sin(num3);
				list.Add(new DraftPoint(double_6, double_7));
			}
		}
		return list;
	}

	public IReadOnlyList<DraftPoint> dHslgpLvOwG(double double_0, ElementAlignment elementAlignment_0 = ElementAlignment.Center, int int_0 = 24)
	{
		IReadOnlyList<DraftPoint> readOnlyList = KkClgdJC6Lt(int_0);
		if (readOnlyList.Count >= 2)
		{
			List<DraftPoint> list = new List<DraftPoint>(readOnlyList.Count);
			List<DraftPoint> list2 = new List<DraftPoint>(readOnlyList.Count);
			double num;
			double num2;
			switch (elementAlignment_0)
			{
			case ElementAlignment.RightFace:
			case ElementAlignment.BottomFace:
				num = 0.0;
				num2 = 0.0 - double_0;
				break;
			default:
				num = double_0 * 0.5;
				num2 = (0.0 - double_0) * 0.5;
				break;
			case ElementAlignment.LeftFace:
			case ElementAlignment.TopFace:
				num = double_0;
				num2 = 0.0;
				break;
			}
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				DraftVector2 draftVector2 = ((i == 0) ? (readOnlyList[1] - readOnlyList[0]).Mt9lgurumdG() : ((i == readOnlyList.Count - 1) ? (readOnlyList[i] - readOnlyList[i - 1]).Mt9lgurumdG() : (readOnlyList[i + 1] - readOnlyList[i - 1]).Mt9lgurumdG())).SV0lg1UGYiP();
				list.Add(readOnlyList[i] + draftVector2 * num);
				list2.Add(readOnlyList[i] + draftVector2 * num2);
			}
			List<DraftPoint> list3 = new List<DraftPoint>(readOnlyList.Count * 2);
			list3.AddRange(list);
			for (int num3 = list2.Count - 1; num3 >= 0; num3--)
			{
				list3.Add(list2[num3]);
			}
			return list3;
		}
		return readOnlyList;
	}

	public DraftArc Offset(double distance)
	{
		if (Math.Abs(distance) >= 0.0001)
		{
			DraftVector2 draftVector2 = (Mid - Start).Mt9lgurumdG().SV0lg1UGYiP();
			DraftVector2 draftVector22 = (End - Start).Mt9lgurumdG().SV0lg1UGYiP();
			DraftVector2 draftVector23 = (End - Mid).Mt9lgurumdG().SV0lg1UGYiP();
			if (!G89lgFZ2GWg(out var loI0k5lg2Z3RJo5lEPGj_, out var double_, out var _, out var _))
			{
				return new DraftArc(Start + draftVector2 * distance, Mid + draftVector22 * distance, End + draftVector23 * distance);
			}
			DraftVector2 draftVector24 = (Start - loI0k5lg2Z3RJo5lEPGj_).Mt9lgurumdG();
			DraftVector2 draftVector25 = (Mid - loI0k5lg2Z3RJo5lEPGj_).Mt9lgurumdG();
			DraftVector2 draftVector26 = (End - loI0k5lg2Z3RJo5lEPGj_).Mt9lgurumdG();
			double num = ((draftVector2.Dot(draftVector24) < 0.0) ? (-1.0) : 1.0);
			double num2 = Math.Max(10.0, double_ + distance * num);
			return new DraftArc(loI0k5lg2Z3RJo5lEPGj_ + draftVector24 * num2, loI0k5lg2Z3RJo5lEPGj_ + draftVector25 * num2, loI0k5lg2Z3RJo5lEPGj_ + draftVector26 * num2);
		}
		return this;
	}

	public bool Equals(DraftArc other)
	{
		if (!Start.Equals(other.Start) || !Mid.Equals(other.Mid))
		{
			return false;
		}
		return End.Equals(other.End);
	}

	public override bool Equals(object? obj)
	{
		if (obj is DraftArc other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((Start.GetHashCode() * 397) ^ Mid.GetHashCode()) * 397) ^ End.GetHashCode();
	}

	internal static bool x9siNTQXtKvDl8qyl3B5()
	{
		return Vv2yd2QXpOZjXAXhIrDr == null;
	}
}
