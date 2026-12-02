using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public readonly struct DraftSegment(DraftPoint draftPoint_1, DraftPoint draftPoint_2)
{
	[CompilerGenerated]
	private readonly DraftPoint iZvlg4vTvdA = draftPoint_1;

	[CompilerGenerated]
	private readonly DraftPoint xrZlgoypEj1 = draftPoint_2;

	internal static object Yfq8w8QXFwSl6VderFRe;

	public DraftPoint Start
	{
		[CompilerGenerated]
		get
		{
			return iZvlg4vTvdA;
		}
	}

	public DraftPoint End
	{
		[CompilerGenerated]
		get
		{
			return xrZlgoypEj1;
		}
	}

	public DraftVector2 Direction => End - Start;

	public double Length => Start.ED3lgIV0hQa(End);

	public DraftPoint Midpoint()
	{
		return new DraftPoint((Start.X + End.X) * 0.5, (Start.Y + End.Y) * 0.5);
	}

	public DraftPoint p46lgaOtppR(DraftPoint draftPoint_1)
	{
		DraftVector2 direction = Direction;
		double num = direction.Dot(direction);
		if (num > 0.01)
		{
			double num2 = (draftPoint_1 - Start).Dot(direction) / num;
			if (!(num2 >= 0.0))
			{
				num2 = 0.0;
			}
			if (!(num2 <= 1.0))
			{
				num2 = 1.0;
			}
			return Start + direction * num2;
		}
		return Start;
	}

	public bool Contains(DraftPoint point, double tolerance = 0.1)
	{
		return p46lgaOtppR(point).ED3lgIV0hQa(point) <= tolerance;
	}

	public bool U6RlgKwD2eQ(DraftSegment draftSegment_0, double double_0 = 0.1)
	{
		double num = Orientation(Start, End, draftSegment_0.Start);
		double num2 = Orientation(Start, End, draftSegment_0.End);
		double num3 = Orientation(draftSegment_0.Start, draftSegment_0.End, Start);
		double num4 = Orientation(draftSegment_0.Start, draftSegment_0.End, End);
		if (((num <= double_0 || num2 >= 0.0 - double_0) && (num >= 0.0 - double_0 || !(num2 > double_0))) || ((num3 <= double_0 || num4 >= 0.0 - double_0) && (num3 >= 0.0 - double_0 || !(num4 > double_0))))
		{
			if ((Math.Abs(num) > double_0 || !qarlgEeHN0n(Start, End, draftSegment_0.Start, double_0)) && (Math.Abs(num2) > double_0 || !qarlgEeHN0n(Start, End, draftSegment_0.End, double_0)) && (Math.Abs(num3) > double_0 || !qarlgEeHN0n(draftSegment_0.Start, draftSegment_0.End, Start, double_0)))
			{
				if (Math.Abs(num4) > double_0)
				{
					return false;
				}
				return qarlgEeHN0n(draftSegment_0.Start, draftSegment_0.End, End, double_0);
			}
			return true;
		}
		return true;
	}

	private static double Orientation(DraftPoint first, DraftPoint second, DraftPoint third)
	{
		return (second - first).Cross(third - first);
	}

	private static bool qarlgEeHN0n(DraftPoint draftPoint_1, DraftPoint draftPoint_2, DraftPoint draftPoint_3, double double_0)
	{
		if (draftPoint_3.X < Math.Min(draftPoint_1.X, draftPoint_2.X) - double_0 || !(draftPoint_3.X <= Math.Max(draftPoint_1.X, draftPoint_2.X) + double_0) || !(draftPoint_3.Y >= Math.Min(draftPoint_1.Y, draftPoint_2.Y) - double_0))
		{
			return false;
		}
		return draftPoint_3.Y <= Math.Max(draftPoint_1.Y, draftPoint_2.Y) + double_0;
	}

	internal static bool LtSpMdQXYwviQL1M1VE4()
	{
		return Yfq8w8QXFwSl6VderFRe == null;
	}
}
