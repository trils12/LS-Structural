using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public static class TriangleClipper
{
	internal static object g2FGsp6a1PnqvUM1lDNC;

	public static List<SectionTriangle> PPGNmJH5LXO(List<SectionTriangle> list_0, double double_0, double double_1, double double_2, bool bool_0 = false)
	{
		List<SectionTriangle> list = new List<SectionTriangle>(list_0.Count);
		double num = ((!bool_0) ? 1.0 : (-1.0));
		double double_3 = double_0 * num;
		double double_4 = double_1 * num;
		double double_5 = double_2 * num;
		foreach (SectionTriangle item in list_0)
		{
			D7hNmD1jaAa(item, double_3, double_4, double_5, list);
		}
		return list;
	}

	private static void D7hNmD1jaAa(SectionTriangle sectionTriangle_0, double double_0, double double_1, double double_2, List<SectionTriangle> list_0)
	{
		SectionPoint2D[] array = new SectionPoint2D[3] { sectionTriangle_0.P1, sectionTriangle_0.P2, sectionTriangle_0.P3 };
		double[] array2 = new double[3]
		{
			double_0 * array[0].X + double_1 * array[0].Y + double_2,
			double_0 * array[1].X + double_1 * array[1].Y + double_2,
			double_0 * array[2].X + double_1 * array[2].Y + double_2
		};
		bool[] array3 = new bool[3]
		{
			array2[0] >= -1E-07,
			array2[1] >= -1E-07,
			array2[2] >= -1E-07
		};
		switch ((array3[0] ? 1 : 0) + (array3[1] ? 1 : 0) + (array3[2] ? 1 : 0))
		{
		case 0:
			return;
		case 3:
			list_0.Add(sectionTriangle_0);
			return;
		}
		List<SectionPoint2D> list = new List<SectionPoint2D>(4);
		for (int i = 0; i < 3; i++)
		{
			int num = (i + 1) % 3;
			SectionPoint2D sectionPoint2D2 = array[i];
			SectionPoint2D p = array[num];
			double num2 = array2[i];
			double num3 = array2[num];
			if (!array3[i])
			{
				if (array3[num])
				{
					double t = num2 / (num2 - num3);
					list.Add(Intersect(sectionPoint2D2, p, t));
				}
				continue;
			}
			list.Add(sectionPoint2D2);
			if (!array3[num])
			{
				double t2 = num2 / (num2 - num3);
				list.Add(Intersect(sectionPoint2D2, p, t2));
			}
		}
		if (list.Count != 3)
		{
			if (list.Count >= 4)
			{
				SectionTriangle sectionTriangle2 = new SectionTriangle(list[0], list[1], list[2]);
				SectionTriangle sectionTriangle3 = new SectionTriangle(list[0], list[2], list[3]);
				if (!(sectionTriangle2.Area <= 0.0001))
				{
					list_0.Add(sectionTriangle2);
				}
				if (sectionTriangle3.Area > 0.0001)
				{
					list_0.Add(sectionTriangle3);
				}
			}
		}
		else
		{
			SectionTriangle sectionTriangle4 = new SectionTriangle(list[0], list[1], list[2]);
			if (sectionTriangle4.Area > 0.0001)
			{
				list_0.Add(sectionTriangle4);
			}
		}
	}

	private static SectionPoint2D Intersect(SectionPoint2D p1, SectionPoint2D p2, double t)
	{
		if (!(t >= 0.0))
		{
			t = 0.0;
		}
		if (t > 1.0)
		{
			t = 1.0;
		}
		return new SectionPoint2D(p1.X + t * (p2.X - p1.X), p1.Y + t * (p2.Y - p1.Y));
	}

	internal static bool x7tVpe6a7B0seylZDGCM()
	{
		return g2FGsp6a1PnqvUM1lDNC == null;
	}
}
