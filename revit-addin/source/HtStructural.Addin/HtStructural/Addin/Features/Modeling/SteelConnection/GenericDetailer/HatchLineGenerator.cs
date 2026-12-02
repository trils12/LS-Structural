using System;
using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public static class HatchLineGenerator
{
	public static List<V2[]> Generate(List<List<V2>> loops, double spacing, double angleDeg)
	{
		List<V2[]> list = new List<V2[]>();
		if (loops.Count == 0 || !(spacing > 0.0))
		{
			return list;
		}
		double num = angleDeg * Math.PI / 180.0;
		V2 v = new V2(Math.Cos(num), Math.Sin(num));
		V2 v2 = new V2(0.0 - v.Y, v.X);
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		foreach (List<V2> loop in loops)
		{
			foreach (V2 item in loop)
			{
				double num4 = V2.Dot(item, v2);
				if (!(num4 >= num2))
				{
					num2 = num4;
				}
				if (num4 > num3)
				{
					num3 = num4;
				}
			}
		}
		int num5 = 0;
		double num6 = Math.Floor(num2 / spacing) * spacing + spacing * 0.5;
		while (num6 < num3 && num5 < 5000)
		{
			List<double> list2 = new List<double>();
			foreach (List<V2> loop2 in loops)
			{
				int count = loop2.Count;
				for (int i = 0; i < count; i++)
				{
					V2 v3 = loop2[i];
					V2 v4 = loop2[(i + 1) % count];
					double num7 = V2.Dot(v3, v2) - num6;
					double num8 = V2.Dot(v4, v2) - num6;
					if (num7 > 0.0 != num8 > 0.0)
					{
						double num9 = num7 / (num7 - num8);
						V2 a = v3 + (v4 - v3) * num9;
						list2.Add(V2.Dot(a, v));
					}
				}
			}
			list2.Sort();
			for (int j = 0; j + 1 < list2.Count; j += 2)
			{
				if (list2[j + 1] - list2[j] >= 1E-06)
				{
					V2 v5 = v2 * num6;
					list.Add(new V2[2]
					{
						v5 + v * list2[j],
						v5 + v * list2[j + 1]
					});
				}
			}
			num6 += spacing;
			num5++;
		}
		return list;
	}
}
