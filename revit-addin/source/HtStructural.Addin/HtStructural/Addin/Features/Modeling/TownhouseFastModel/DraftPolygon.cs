using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DraftPolygon
{
	private readonly ReadOnlyCollection<DraftPoint> cCHlaewFMnL;

	private static object gJA12LQ0V47BvbFrpjEr;

	public IReadOnlyList<DraftPoint> Vertices => cCHlaewFMnL;

	public int Count => cCHlaewFMnL.Count;

	public double SignedAreaSquareMm => utUlai3g0oe();

	public double AreaSquareMm => Math.Abs(SignedAreaSquareMm);

	public bool IsClockwise => SignedAreaSquareMm < 0.0;

	public DraftPolygon(IEnumerable<DraftPoint> ienumerable_0)
	{
		if (ienumerable_0 != null)
		{
			List<DraftPoint> list = ienumerable_0.ToList();
			if (list.Count > 1 && list[0].hGHlgybdGhL(list[list.Count - 1]))
			{
				list.RemoveAt(list.Count - 1);
			}
			if (list.Count < 3)
			{
				throw new ArgumentException("Polygon phai co it nhat ba dinh.", "vertices");
			}
			cCHlaewFMnL = new ReadOnlyCollection<DraftPoint>(list);
			return;
		}
		throw new ArgumentNullException("vertices");
	}

	public DraftSegment wEElaHyrRgk(int int_0)
	{
		if (int_0 < 0 || int_0 >= Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		return new DraftSegment(cCHlaewFMnL[int_0], cCHlaewFMnL[(int_0 + 1) % Count]);
	}

	public bool CoWlaUhVXPP(double double_0 = 0.1)
	{
		for (int i = 0; i < Count; i++)
		{
			DraftSegment draftSegment = wEElaHyrRgk(i);
			for (int j = i + 1; j < Count; j++)
			{
				if (!pJulaCKTfVr(i, j))
				{
					DraftSegment noge7elgqlsPUyYRUQcm_ = wEElaHyrRgk(j);
					if (draftSegment.U6RlgKwD2eQ(noge7elgqlsPUyYRUQcm_, double_0))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool Contains(DraftPoint point)
	{
		bool flag = false;
		int num = 0;
		int index = Count - 1;
		while (num < Count)
		{
			DraftPoint loI0k5lg2Z3RJo5lEPGj_ = cCHlaewFMnL[num];
			DraftPoint draftPoint_2 = cCHlaewFMnL[index];
			if (!new DraftSegment(loI0k5lg2Z3RJo5lEPGj_, draftPoint_2).Contains(point))
			{
				if (loI0k5lg2Z3RJo5lEPGj_.Y > point.Y != draftPoint_2.Y > point.Y)
				{
					double num2 = (draftPoint_2.X - loI0k5lg2Z3RJo5lEPGj_.X) * (point.Y - loI0k5lg2Z3RJo5lEPGj_.Y) / (draftPoint_2.Y - loI0k5lg2Z3RJo5lEPGj_.Y) + loI0k5lg2Z3RJo5lEPGj_.X;
					if (point.X < num2)
					{
						flag = !flag;
					}
				}
				index = num++;
				continue;
			}
			return true;
		}
		return flag;
	}

	public double W92laLokIW0(DraftPoint draftPoint_0)
	{
		if (Contains(draftPoint_0))
		{
			return 0.0;
		}
		double num = double.MaxValue;
		for (int i = 0; i < Count; i++)
		{
			double num2 = wEElaHyrRgk(i).p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0);
			if (num2 < num)
			{
				num = num2;
			}
		}
		return num;
	}

	private bool pJulaCKTfVr(int int_0, int int_1)
	{
		if (Math.Abs(int_0 - int_1) != 1)
		{
			if (int_0 == 0)
			{
				return int_1 == Count - 1;
			}
			return false;
		}
		return true;
	}

	private double utUlai3g0oe()
	{
		double num = 0.0;
		for (int i = 0; i < Count; i++)
		{
			DraftPoint draftPoint2 = cCHlaewFMnL[i];
			DraftPoint draftPoint3 = cCHlaewFMnL[(i + 1) % Count];
			num += draftPoint2.X * draftPoint3.Y - draftPoint3.X * draftPoint2.Y;
		}
		return num * 0.5;
	}

	internal static bool DgdRMEQ0nBOsuWXv1G0s()
	{
		return gJA12LQ0V47BvbFrpjEr == null;
	}
}
