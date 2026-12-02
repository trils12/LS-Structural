using System;
using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public static class Polygon2DUtils
{
	internal static object XX3i8hrxbkQGPKxi83Le;

	public static double LIQTJ9ofBZV(double double_0, double double_1, double double_2)
	{
		if (!(double_0 >= double_1))
		{
			return double_1;
		}
		if (double_0 > double_2)
		{
			return double_2;
		}
		return double_0;
	}

	public static double n5STJxCdkEP(IList<V2> ilist_0)
	{
		double num = 0.0;
		int count = ilist_0.Count;
		for (int i = 0; i < count; i++)
		{
			V2 v = ilist_0[i];
			V2 v2 = ilist_0[(i + 1) % count];
			num += v.X * v2.Y - v2.X * v.Y;
		}
		return 0.5 * num;
	}

	public static List<V2> P6FTJmIlNxC(IList<V2> ilist_0, double double_0 = 1E-06)
	{
		List<V2> list = new List<V2>();
		foreach (V2 item in ilist_0)
		{
			if (list.Count == 0 || (item - list[list.Count - 1]).Length > double_0)
			{
				list.Add(item);
			}
		}
		if (list.Count > 2 && (list[0] - list[list.Count - 1]).Length <= double_0)
		{
			list.RemoveAt(list.Count - 1);
		}
		if (list.Count >= 3 && n5STJxCdkEP(list) < 0.0)
		{
			list.Reverse();
		}
		return list;
	}

	public static bool RILTJjwnsS3(IList<V2> ilist_0, V2 v2_0, double double_0 = 1E-06)
	{
		int count = ilist_0.Count;
		if (count >= 3)
		{
			bool flag = false;
			int num = 0;
			int index = count - 1;
			while (num < count)
			{
				V2 v2_1 = ilist_0[num];
				V2 v2_2 = ilist_0[index];
				if (fGVTJNIAcap(v2_0, v2_1, v2_2) > double_0)
				{
					if (v2_1.Y > v2_0.Y != v2_2.Y > v2_0.Y)
					{
						double num2 = (v2_2.X - v2_1.X) * (v2_0.Y - v2_1.Y) / (v2_2.Y - v2_1.Y) + v2_1.X;
						if (v2_0.X < num2)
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
		return false;
	}

	public static double fGVTJNIAcap(V2 v2_0, V2 v2_1, V2 v2_2)
	{
		V2 v = v2_2 - v2_1;
		double num = V2.Dot(v, v);
		if (num >= 1E-09)
		{
			double num2 = LIQTJ9ofBZV(V2.Dot(v2_0 - v2_1, v) / num, 0.0, 1.0);
			return (v2_0 - (v2_1 + v * num2)).Length;
		}
		return (v2_0 - v2_1).Length;
	}

	public static V2 b6rTJcQW0Fl(V2 v2_0, V2 v2_1, V2 v2_2, out double double_0)
	{
		V2 v = v2_2 - v2_1;
		double num = V2.Dot(v, v);
		if (num >= 1E-09)
		{
			double_0 = LIQTJ9ofBZV(V2.Dot(v2_0 - v2_1, v) / num, 0.0, 1.0);
			return v2_1 + v * double_0;
		}
		double_0 = 0.0;
		return v2_1;
	}

	public static bool DMrTJTVIElm(V2 v2_0, V2 v2_1, V2 v2_2, out V2 v2_3)
	{
		v2_3 = v2_1;
		V2 v = v2_2 - v2_1;
		double num = V2.Dot(v, v);
		if (num >= 0.0001)
		{
			double num2 = V2.Dot(v2_0 - v2_1, v) / num;
			if (!(num2 >= -0.02) || !(num2 <= 1.02))
			{
				return false;
			}
			num2 = LIQTJ9ofBZV(num2, 0.0, 1.0);
			v2_3 = v2_1 + v * num2;
			return (v2_0 - v2_3).Length > 0.001;
		}
		return false;
	}

	public static bool DIRTJ34tn3f(V2 v2_0, V2 v2_1, V2 v2_2, V2 v2_3, out V2 v2_4, double double_0 = 0.0001)
	{
		v2_4 = V2.Zero;
		V2 v = v2_1 - v2_0;
		V2 b = v2_3 - v2_2;
		double num = V2.Cross(v, b);
		if (Math.Abs(num) >= 1E-08)
		{
			V2 a = v2_2 - v2_0;
			double num2 = V2.Cross(a, b) / num;
			double num3 = V2.Cross(a, v) / num;
			double num4 = double_0 / Math.Max(v.Length, 1.0);
			double num5 = double_0 / Math.Max(b.Length, 1.0);
			if (!(num2 >= 0.0 - num4) || num2 > 1.0 + num4 || num3 < 0.0 - num5 || !(num3 <= 1.0 + num5))
			{
				return false;
			}
			num2 = LIQTJ9ofBZV(num2, 0.0, 1.0);
			v2_4 = v2_0 + v * num2;
			return true;
		}
		return false;
	}

	public static bool hBATJZqyHXv(V2 v2_0, V2 v2_1, double double_0, double double_1, double double_2, double double_3)
	{
		if (w7jTJPT4OUr(v2_0, double_0, double_1, double_2, double_3) || w7jTJPT4OUr(v2_1, double_0, double_1, double_2, double_3))
		{
			return true;
		}
		if ((v2_0.X >= double_0 || !(v2_1.X < double_0)) && (v2_0.X <= double_2 || !(v2_1.X > double_2)) && (!(v2_0.Y < double_1) || !(v2_1.Y < double_1)) && (v2_0.Y <= double_3 || !(v2_1.Y > double_3)))
		{
			V2 v = new V2(double_0, double_1);
			V2 v2 = new V2(double_2, double_1);
			V2 v3 = new V2(double_2, double_3);
			V2 v4 = new V2(double_0, double_3);
			if (DIRTJ34tn3f(v2_0, v2_1, v, v2, out var v2_2) || DIRTJ34tn3f(v2_0, v2_1, v2, v3, out v2_2) || DIRTJ34tn3f(v2_0, v2_1, v3, v4, out v2_2))
			{
				return true;
			}
			return DIRTJ34tn3f(v2_0, v2_1, v4, v, out v2_2);
		}
		return false;
	}

	public static bool w7jTJPT4OUr(V2 v2_0, double double_0, double double_1, double double_2, double double_3)
	{
		if (v2_0.X < double_0 || !(v2_0.X <= double_2) || !(v2_0.Y >= double_1))
		{
			return false;
		}
		return v2_0.Y <= double_3;
	}

	internal static bool zIXMRkrxvc61EW2QNmkP()
	{
		return XX3i8hrxbkQGPKxi83Le == null;
	}
}
