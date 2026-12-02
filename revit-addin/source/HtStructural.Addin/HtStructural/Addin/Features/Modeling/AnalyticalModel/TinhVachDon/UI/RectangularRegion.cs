using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class RectangularRegion : ISectionRegion
{
	[CompilerGenerated]
	private double f8CNUT4YMya;

	[CompilerGenerated]
	private double sLiNU3Me6LQ;

	[CompilerGenerated]
	private double zp7NUZqMyYs;

	[CompilerGenerated]
	private double Rc7NUPwonYH;

	[CompilerGenerated]
	private double FgfNURom4B4;

	[CompilerGenerated]
	private bool te8NUJDNd5O;

	private static object mR8Tv66O8Znce3wfhJch;

	public double L
	{
		[CompilerGenerated]
		get
		{
			return f8CNUT4YMya;
		}
		[CompilerGenerated]
		set
		{
			f8CNUT4YMya = value;
		}
	}

	public double B
	{
		[CompilerGenerated]
		get
		{
			return sLiNU3Me6LQ;
		}
		[CompilerGenerated]
		set
		{
			sLiNU3Me6LQ = value;
		}
	}

	public double X0
	{
		[CompilerGenerated]
		get
		{
			return zp7NUZqMyYs;
		}
		[CompilerGenerated]
		set
		{
			zp7NUZqMyYs = value;
		}
	}

	public double Y0
	{
		[CompilerGenerated]
		get
		{
			return Rc7NUPwonYH;
		}
		[CompilerGenerated]
		set
		{
			Rc7NUPwonYH = value;
		}
	}

	public double AlphaDeg
	{
		[CompilerGenerated]
		get
		{
			return FgfNURom4B4;
		}
		[CompilerGenerated]
		set
		{
			FgfNURom4B4 = value;
		}
	}

	public bool IsHole
	{
		[CompilerGenerated]
		get
		{
			return te8NUJDNd5O;
		}
		[CompilerGenerated]
		set
		{
			te8NUJDNd5O = value;
		}
	}

	public RectangularRegion(double double_5, double double_6, double double_7 = 0.0, double double_8 = 0.0, double double_9 = 0.0)
	{
		L = double_5;
		B = double_6;
		X0 = double_7;
		Y0 = double_8;
		AlphaDeg = double_9;
	}

	public List<(double X, double Y)> Polygon()
	{
		double num = Math.Cos(AlphaDeg * Math.PI / 180.0);
		double num2 = Math.Sin(AlphaDeg * Math.PI / 180.0);
		List<(double, double)> list = new List<(double, double)>();
		(double, double)[] array = new (double, double)[4]
		{
			(0.0, 0.0),
			(B, 0.0),
			(B, L),
			(0.0, L)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (num3, num4) = array[i];
			list.Add((X0 + num3 * num + num4 * num2, Y0 - num3 * num2 + num4 * num));
		}
		return list;
	}

	public RegionFiberGrid Grid(double? dx, double? dy, bool bool_1 = false)
	{
		double num = ((dx.HasValue && !(dx.Value <= 0.0)) ? dx.Value : (B / 6.0));
		double num2 = ((dy.HasValue && !(dy.Value <= 0.0)) ? dy.Value : (L / 60.0));
		int num3 = Math.Max(1, (int)Math.Ceiling(B / num - 1E-12));
		int num4 = Math.Max(1, (int)Math.Ceiling(L / num2 - 1E-12));
		double num5 = B / (double)num3;
		double num6 = L / (double)num4;
		double num7 = num5 * num6;
		int capacity = ((!bool_1) ? (num3 * num4) : (num3 * num4 * 4));
		List<double> list = new List<double>(capacity);
		List<double> list2 = new List<double>(capacity);
		List<double> list3 = new List<double>(capacity);
		List<double> list4 = new List<double>(capacity);
		List<double> list5 = new List<double>(capacity);
		double num8 = Math.Cos(AlphaDeg * Math.PI / 180.0);
		double num9 = Math.Sin(AlphaDeg * Math.PI / 180.0);
		double num10 = num7 * (num9 * num9 * num5 * num5 + num8 * num8 * num6 * num6) / 12.0;
		double num11 = num7 * (num8 * num8 * num5 * num5 + num9 * num9 * num6 * num6) / 12.0;
		if (bool_1)
		{
			double[] array = new double[2] { -0.5773502691896257, 0.5773502691896257 };
			double item = num7 / 4.0;
			double item2 = num10 / 4.0;
			double item3 = num11 / 4.0;
			for (int i = 0; i < num3; i++)
			{
				double num12 = ((double)i + 0.5) * num5;
				for (int j = 0; j < num4; j++)
				{
					double num13 = ((double)j + 0.5) * num6;
					double[] array2 = array;
					foreach (double num14 in array2)
					{
						double num15 = num12 + num14 * num5 * 0.5;
						double[] array3 = array;
						foreach (double num16 in array3)
						{
							double num17 = num13 + num16 * num6 * 0.5;
							double item4 = X0 + num15 * num8 + num17 * num9;
							double item5 = Y0 - num15 * num9 + num17 * num8;
							list.Add(item4);
							list2.Add(item5);
							list3.Add(item);
							list4.Add(item2);
							list5.Add(item3);
						}
					}
				}
			}
		}
		else
		{
			for (int m = 0; m < num3; m++)
			{
				double num18 = ((double)m + 0.5) * num5;
				for (int n = 0; n < num4; n++)
				{
					double num19 = ((double)n + 0.5) * num6;
					double item6 = X0 + num18 * num8 + num19 * num9;
					double item7 = Y0 - num18 * num9 + num19 * num8;
					list.Add(item6);
					list2.Add(item7);
					list3.Add(num7);
					list4.Add(num10);
					list5.Add(num11);
				}
			}
		}
		return new RegionFiberGrid(list.ToArray(), list2.ToArray(), list3.ToArray(), list4.ToArray(), list5.ToArray());
	}

	internal static bool jigpYL6O5sBt2KBDURs3()
	{
		return mR8Tv66O8Znce3wfhJch == null;
	}
}
