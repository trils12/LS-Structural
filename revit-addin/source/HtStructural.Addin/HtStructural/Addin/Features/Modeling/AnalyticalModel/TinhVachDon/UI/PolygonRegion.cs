using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class PolygonRegion : ISectionRegion
{
	[CompilerGenerated]
	private List<(double, double)> IZXNUvI1mw2;

	[CompilerGenerated]
	private bool xV9NUBw3T4K;

	private static object WxuZxb6O1hT1Cj7OMpo3;

	public List<(double X, double Y)> Verts
	{
		[CompilerGenerated]
		get
		{
			return IZXNUvI1mw2;
		}
		[CompilerGenerated]
		set
		{
			IZXNUvI1mw2 = value;
		}
	}

	public bool IsHole
	{
		[CompilerGenerated]
		get
		{
			return xV9NUBw3T4K;
		}
		[CompilerGenerated]
		set
		{
			xV9NUBw3T4K = value;
		}
	}

	public PolygonRegion(List<(double, double)> list_1, bool bool_1 = false)
	{
		Verts = list_1;
		IsHole = bool_1;
	}

	public List<(double X, double Y)> Polygon()
	{
		return Verts;
	}

	public RegionFiberGrid Grid(double? dx, double? dy, bool bool_1 = false)
	{
		if (Verts.Count != 0)
		{
			double num = Verts.Min(((double X, double Y) v) => v.X);
			double num2 = Verts.Min(((double X, double Y) v) => v.Y);
			double num3 = Verts.Max(((double X, double Y) v) => v.X);
			double num4 = Verts.Max(((double X, double Y) v) => v.Y);
			double num5 = ((dx.HasValue && !(dx.Value <= 0.0)) ? dx.Value : ((num3 - num) / 40.0));
			double num6 = ((dy.HasValue && !(dy.Value <= 0.0)) ? dy.Value : ((num4 - num2) / 40.0));
			if (!(num5 > 0.0) || !(num6 > 0.0))
			{
				return RegionFiberGrid.Empty;
			}
			int num7 = Math.Max(1, (int)Math.Ceiling((num3 - num) / num5 - 1E-12));
			int num8 = Math.Max(1, (int)Math.Ceiling((num4 - num2) / num6 - 1E-12));
			double num9 = (num3 - num) / (double)num7;
			double num10 = (num4 - num2) / (double)num8;
			double num11 = num9 * num10;
			double num12 = num11 * num10 * num10 / 12.0;
			double num13 = num11 * num9 * num9 / 12.0;
			List<double> list = new List<double>();
			List<double> list2 = new List<double>();
			List<double> list3 = new List<double>();
			List<double> list4 = new List<double>();
			List<double> list5 = new List<double>();
			if (bool_1)
			{
				double[] array = new double[2] { -0.5773502691896257, 0.5773502691896257 };
				double item = num11 / 4.0;
				double item2 = num12 / 4.0;
				double item3 = num13 / 4.0;
				for (int num14 = 0; num14 < num7; num14++)
				{
					double num15 = num + ((double)num14 + 0.5) * num9;
					for (int num16 = 0; num16 < num8; num16++)
					{
						double num17 = num2 + ((double)num16 + 0.5) * num10;
						double[] array2 = array;
						foreach (double num19 in array2)
						{
							double num20 = num15 + num19 * num9 * 0.5;
							double[] array3 = array;
							foreach (double num22 in array3)
							{
								double num23 = num17 + num22 * num10 * 0.5;
								if (PointInPolygonHelper.VmnNU708KaI(num20, num23, Verts))
								{
									list.Add(num20);
									list2.Add(num23);
									list3.Add(item);
									list4.Add(item2);
									list5.Add(item3);
								}
							}
						}
					}
				}
			}
			else
			{
				for (int num24 = 0; num24 < num7; num24++)
				{
					double num25 = num + ((double)num24 + 0.5) * num9;
					for (int num26 = 0; num26 < num8; num26++)
					{
						double num27 = num2 + ((double)num26 + 0.5) * num10;
						if (PointInPolygonHelper.VmnNU708KaI(num25, num27, Verts))
						{
							list.Add(num25);
							list2.Add(num27);
							list3.Add(num11);
							list4.Add(num12);
							list5.Add(num13);
						}
					}
				}
			}
			return new RegionFiberGrid(list.ToArray(), list2.ToArray(), list3.ToArray(), list4.ToArray(), list5.ToArray());
		}
		return RegionFiberGrid.Empty;
	}

	internal static bool COlt656O7TSkXyOOM9Tq()
	{
		return WxuZxb6O1hT1Cj7OMpo3 == null;
	}
}
