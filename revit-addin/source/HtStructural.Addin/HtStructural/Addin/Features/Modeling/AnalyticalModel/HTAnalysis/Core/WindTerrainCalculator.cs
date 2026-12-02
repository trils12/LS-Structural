
namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class WindTerrainCalculator
{
	public static readonly WindPressureZone[] WindZones;

	public static readonly WindTerrainCategory[] Terrains;

	private static readonly double[,] i9aNJeLicI8;

	private static readonly double[,] qM5NJl7jOBE;

	private static readonly double[,] BGDNJMioLbE;

	internal static object dFg0yl64LRa6547d80Y4;

	public static double wPENJHjvB0b(double double_3, int int_0)
	{
		int num = int_0 + 1;
		int length = i9aNJeLicI8.GetLength(0);
		if (double_3 > i9aNJeLicI8[0, 0])
		{
			if (double_3 < i9aNJeLicI8[length - 1, 0])
			{
				for (int i = 0; i < length - 1; i++)
				{
					double num2 = i9aNJeLicI8[i, 0];
					double num3 = i9aNJeLicI8[i + 1, 0];
					if (!(double_3 < num2) && double_3 <= num3)
					{
						double num4 = i9aNJeLicI8[i, num];
						double num5 = i9aNJeLicI8[i + 1, num];
						double num6 = (double_3 - num2) / (num3 - num2);
						return num4 + num6 * (num5 - num4);
					}
				}
				return i9aNJeLicI8[length - 1, num];
			}
			return i9aNJeLicI8[length - 1, num];
		}
		return i9aNJeLicI8[0, num];
	}

	public static double BkGNJUrcbQ1(double double_3)
	{
		int length = qM5NJl7jOBE.GetLength(0);
		if (double_3 > qM5NJl7jOBE[0, 0])
		{
			if (double_3 < qM5NJl7jOBE[length - 1, 0])
			{
				for (int i = 0; i < length - 1; i++)
				{
					double num = qM5NJl7jOBE[i, 0];
					double num2 = qM5NJl7jOBE[i + 1, 0];
					if (!(double_3 < num) && double_3 <= num2)
					{
						double num3 = qM5NJl7jOBE[i, 1];
						double num4 = qM5NJl7jOBE[i + 1, 1];
						return num3 + (double_3 - num) / (num2 - num) * (num4 - num3);
					}
				}
				return qM5NJl7jOBE[length - 1, 1];
			}
			return qM5NJl7jOBE[length - 1, 1];
		}
		return qM5NJl7jOBE[0, 1];
	}

	public static double Qs5NJLVNU57(double double_3)
	{
		int length = BGDNJMioLbE.GetLength(0);
		if (double_3 > BGDNJMioLbE[0, 0])
		{
			if (double_3 < BGDNJMioLbE[length - 1, 0])
			{
				for (int i = 0; i < length - 1; i++)
				{
					double num = BGDNJMioLbE[i, 0];
					double num2 = BGDNJMioLbE[i + 1, 0];
					if (!(double_3 < num) && double_3 <= num2)
					{
						double num3 = BGDNJMioLbE[i, 1];
						double num4 = BGDNJMioLbE[i + 1, 1];
						return num3 + (double_3 - num) / (num2 - num) * (num4 - num3);
					}
				}
				return BGDNJMioLbE[length - 1, 1];
			}
			return BGDNJMioLbE[length - 1, 1];
		}
		return BGDNJMioLbE[0, 1];
	}

	public static (double, double) Ns1NJCD5SaX(double double_3)
	{
		double item;
		double item2;
		if (double_3 > 0.25)
		{
			if (double_3 > 1.0)
			{
				if (double_3 > 5.0)
				{
					item = 0.8;
					item2 = -0.7;
				}
				else
				{
					double num = (double_3 - 1.0) / 4.0;
					item = 0.8;
					item2 = -0.5 + num * -0.19999999999999996;
				}
			}
			else
			{
				double num2 = (double_3 - 0.25) / 0.75;
				item = 0.7 + num2 * 0.10000000000000009;
				item2 = -0.3 + num2 * -0.2;
			}
		}
		else
		{
			item = 0.7;
			item2 = -0.3;
		}
		return (item, item2);
	}

	public static double LfpNJi0cLMs(double double_3, double double_4)
	{
		if (!(double_3 > 0.0) || double_4 <= 0.0)
		{
			return 1.0;
		}
		if (!(double_3 > double_4))
		{
			return double_4 / (2.0 * double_3);
		}
		return 2.0 * double_3 / double_4;
	}

	static WindTerrainCalculator()
	{
		WindZones = new WindPressureZone[5]
		{
			new WindPressureZone
			{
				ZoneId = 1,
				ZoneName = "I",
				W0 = 0.65,
				V0 = 20.5,
				W3s10 = 0.554
			},
			new WindPressureZone
			{
				ZoneId = 2,
				ZoneName = "II",
				W0 = 0.95,
				V0 = 24.8,
				W3s10 = 0.809
			},
			new WindPressureZone
			{
				ZoneId = 3,
				ZoneName = "III",
				W0 = 1.25,
				V0 = 28.5,
				W3s10 = 1.065
			},
			new WindPressureZone
			{
				ZoneId = 4,
				ZoneName = "IV",
				W0 = 1.55,
				V0 = 31.7,
				W3s10 = 1.321
			},
			new WindPressureZone
			{
				ZoneId = 5,
				ZoneName = "V",
				W0 = 1.85,
				V0 = 34.6,
				W3s10 = 1.576
			}
		};
		Terrains = new WindTerrainCategory[3]
		{
			new WindTerrainCategory
			{
				TerrainName = "A",
				Description = "Trống trải, ven biển",
				Alpha = 11.5,
				Zg = 213.36,
				Zmin = 2.13,
				Cr = 0.15,
				Zt = 198.12,
				AlphaBar = 0.125,
				Epsilon = 0.8,
				Epsilon1 = 0.111
			},
			new WindTerrainCategory
			{
				TerrainName = "B",
				Description = "Ngoại ô",
				Alpha = 9.5,
				Zg = 274.32,
				Zmin = 4.57,
				Cr = 0.2,
				Zt = 152.4,
				AlphaBar = 0.2,
				Epsilon = 0.65,
				Epsilon1 = 0.154
			},
			new WindTerrainCategory
			{
				TerrainName = "C",
				Description = "Đô thị dày đặc",
				Alpha = 7.0,
				Zg = 365.76,
				Zmin = 9.14,
				Cr = 0.3,
				Zt = 97.54,
				AlphaBar = 0.333,
				Epsilon = 0.45,
				Epsilon1 = 0.25
			}
		};
		i9aNJeLicI8 = new double[16, 4]
		{
			{ 5.0, 1.05, 0.87, 0.59 },
			{ 10.0, 1.18, 1.0, 0.72 },
			{ 15.0, 1.27, 1.09, 0.81 },
			{ 20.0, 1.33, 1.16, 0.88 },
			{ 30.0, 1.43, 1.26, 0.98 },
			{ 40.0, 1.5, 1.34, 1.07 },
			{ 50.0, 1.56, 1.4, 1.14 },
			{ 60.0, 1.61, 1.46, 1.2 },
			{ 80.0, 1.69, 1.55, 1.3 },
			{ 100.0, 1.76, 1.63, 1.39 },
			{ 150.0, 1.89, 1.77, 1.56 },
			{ 200.0, 1.99, 1.88, 1.69 },
			{ 250.0, 1.99, 1.97, 1.8 },
			{ 300.0, 1.99, 1.97, 1.9 },
			{ 350.0, 1.99, 1.97, 1.98 },
			{ 400.0, 1.99, 1.97, 1.98 }
		};
		qM5NJl7jOBE = new double[17, 2]
		{
			{ 0.1, 2.1 },
			{ 0.2, 2.1 },
			{ 0.3, 2.15 },
			{ 0.4, 2.25 },
			{ 0.5, 2.35 },
			{ 0.6, 2.39 },
			{ 0.7, 2.4 },
			{ 0.8, 2.35 },
			{ 0.9, 2.25 },
			{ 1.0, 2.1 },
			{ 1.5, 1.8 },
			{ 2.0, 1.65 },
			{ 3.0, 1.35 },
			{ 4.0, 1.15 },
			{ 5.0, 1.0 },
			{ 7.0, 0.95 },
			{ 10.0, 0.9 }
		};
		BGDNJMioLbE = new double[12, 2]
		{
			{ 1.0, 0.6 },
			{ 2.0, 0.63 },
			{ 5.0, 0.67 },
			{ 10.0, 0.7 },
			{ 20.0, 0.78 },
			{ 30.0, 0.82 },
			{ 40.0, 0.85 },
			{ 50.0, 0.87 },
			{ 70.0, 0.91 },
			{ 100.0, 0.95 },
			{ 150.0, 0.98 },
			{ 200.0, 1.0 }
		};
	}

	internal static bool Sic1xK64C6Bu1DTgc9bZ()
	{
		return dFg0yl64LRa6547d80Y4 == null;
	}
}
