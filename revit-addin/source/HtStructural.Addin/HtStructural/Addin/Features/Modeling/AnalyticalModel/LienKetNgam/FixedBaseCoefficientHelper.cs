
namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public static class FixedBaseCoefficientHelper
{
	private static readonly double[] EGCxILsDPJ2;

	private static readonly double[] CJwxICr5cS8;

	private static readonly double[] gAFxIippsyD;

	private static readonly double[] BtsxIeLTgcd;

	private static readonly double[] KVxxIl4bkGU;

	internal static object mCCV506jxyChAPddxjrO;

	public static double zZLxfzaeiW7(double double_5, out string string_0)
	{
		if (double_5 <= 2.0)
		{
			if (double_5 > BtsxIeLTgcd[0])
			{
				for (int i = 0; i < BtsxIeLTgcd.Length - 1; i++)
				{
					if (!(double_5 > BtsxIeLTgcd[i + 1]))
					{
						double num = (double_5 - BtsxIeLTgcd[i]) / (BtsxIeLTgcd[i + 1] - BtsxIeLTgcd[i]);
						double num2 = KVxxIl4bkGU[i] + num * (KVxxIl4bkGU[i + 1] - KVxxIl4bkGU[i]);
						string_0 = $"a1/d1 = {double_5:F3} → nội suy Bảng E.2 giữa {BtsxIeLTgcd[i]:F1} ({KVxxIl4bkGU[i]:F3}) và {BtsxIeLTgcd[i + 1]:F1} ({KVxxIl4bkGU[i + 1]:F3}) → α3 = {num2:F4}";
						return num2;
					}
				}
				string_0 = $"α3 = {0.133:F3}";
				return 0.133;
			}
			string_0 = $"a1/d1 = {double_5:F3} ≤ 0.5 → α3 = {KVxxIl4bkGU[0]:F3} (mốc đầu bảng E.2)";
			return KVxxIl4bkGU[0];
		}
		string_0 = $"a1/d1 = {double_5:F3} > 2.0 → α3 = {0.133:F3}";
		return 0.133;
	}

	public static void bVlxIVNWB8f(double double_5, out double double_6, out double double_7, out string string_0)
	{
		if (double_5 <= 2.0)
		{
			if (double_5 > 1.0)
			{
				int num = 0;
				while (true)
				{
					if (num < EGCxILsDPJ2.Length - 1)
					{
						if (!(double_5 > EGCxILsDPJ2[num + 1]))
						{
							break;
						}
						num++;
						continue;
					}
					double_6 = 0.125;
					double_7 = 0.037;
					string_0 = $"α1 = {double_6:F3}, α2 = {double_7:F3}";
					return;
				}
				double num2 = (double_5 - EGCxILsDPJ2[num]) / (EGCxILsDPJ2[num + 1] - EGCxILsDPJ2[num]);
				double_6 = CJwxICr5cS8[num] + num2 * (CJwxICr5cS8[num + 1] - CJwxICr5cS8[num]);
				double_7 = gAFxIippsyD[num] + num2 * (gAFxIippsyD[num + 1] - gAFxIippsyD[num]);
				string_0 = $"b/a = {double_5:F3} → nội suy Bảng E.2 giữa {EGCxILsDPJ2[num]:F1} và {EGCxILsDPJ2[num + 1]:F1} → α1 = {double_6:F4}, α2 = {double_7:F4}";
			}
			else
			{
				double_6 = CJwxICr5cS8[0];
				double_7 = gAFxIippsyD[0];
				string_0 = $"b/a = {double_5:F3} → α1 = {double_6:F3}, α2 = {double_7:F3}";
			}
		}
		else
		{
			double_6 = 0.125;
			double_7 = 0.037;
			string_0 = $"b/a = {double_5:F3} > 2.0 → α1 = {double_6:F3}, α2 = {double_7:F3}";
		}
	}

	public static double OAAxIn231jE(double double_5, double double_6, out string string_0)
	{
		if (double_6 <= 390.0)
		{
			if (double_5 > 40.0)
			{
				if (double_5 > 60.0)
				{
					if (double_5 > 80.0)
					{
						string_0 = "tp > 80 mm → ngoài Bảng 1 mục 9, lấy γc = 1.0";
						return 1.0;
					}
					string_0 = "60 < tp ≤ 80 mm → γc = 1.10 (Bảng 1, mục 9c)";
					return 1.1;
				}
				string_0 = "40 < tp ≤ 60 mm → γc = 1.15 (Bảng 1, mục 9b)";
				return 1.15;
			}
			string_0 = "tp ≤ 40 mm → γc = 1.20 (Bảng 1, mục 9a)";
			return 1.2;
		}
		string_0 = "fy > 390 MPa → không áp dụng Bảng 1 mục 9, lấy γc = 1.0";
		return 1.0;
	}

	public static double XfXxIsRGm4W(double double_5, double double_6, FixedBaseWeldMethod fixedBaseWeldMethod_0)
	{
		bool flag = fixedBaseWeldMethod_0 == FixedBaseWeldMethod.Manual;
		double num;
		if (double_5 > 5.0)
		{
			if (double_5 > 10.0)
			{
				if (double_5 > 16.0)
				{
					if (double_5 > 22.0)
					{
						if (double_5 > 32.0)
						{
							if (double_5 > 40.0)
							{
								num = ((!flag) ? 9.0 : 10.0);
							}
							else
							{
								num = ((!flag) ? 8.0 : 9.0);
							}
						}
						else
						{
							num = ((!flag) ? 7.0 : 8.0);
						}
					}
					else
					{
						num = ((!flag) ? 6.0 : 7.0);
					}
				}
				else
				{
					num = (flag ? 6.0 : 5.0);
				}
			}
			else
			{
				num = (flag ? 5.0 : 4.0);
			}
		}
		else
		{
			num = 3.0;
		}
		if (double_6 > 0.0 && double_6 < 0.6 * double_5)
		{
			double num2 = 1.2 * double_6;
			if (num > num2)
			{
				num = num2;
			}
		}
		return num;
	}

	public static void xcKxIHaubXL(FixedBaseWeldMethod fixedBaseWeldMethod_0, out double double_5, out double double_6)
	{
		switch (fixedBaseWeldMethod_0)
		{
		case FixedBaseWeldMethod.AutoSmallWire:
			double_5 = 0.8;
			double_6 = 1.0;
			break;
		case FixedBaseWeldMethod.AutoLargeWire:
			double_5 = 0.9;
			double_6 = 1.05;
			break;
		default:
			double_5 = 0.7;
			double_6 = 1.0;
			break;
		}
	}

	public static double hfqxIUBZYCu(FixedBaseLoadNature fixedBaseLoadNature_0)
	{
		return fixedBaseLoadNature_0 switch
		{
			FixedBaseLoadNature.Dynamic => 1.35, 
			FixedBaseLoadNature.TallWind => 1.18, 
			_ => 1.05, 
		};
	}

	static FixedBaseCoefficientHelper()
	{
		EGCxILsDPJ2 = new double[11]
		{
			1.0, 1.1, 1.2, 1.3, 1.4, 1.5, 1.6, 1.7, 1.8, 1.9,
			2.0
		};
		CJwxICr5cS8 = new double[11]
		{
			0.048, 0.055, 0.063, 0.069, 0.075, 0.081, 0.086, 0.091, 0.094, 0.098,
			0.1
		};
		gAFxIippsyD = new double[11]
		{
			0.048, 0.049, 0.05, 0.05, 0.05, 0.05, 0.049, 0.048, 0.048, 0.047,
			0.046
		};
		BtsxIeLTgcd = new double[9] { 0.5, 0.6, 0.7, 0.8, 0.9, 1.0, 1.2, 1.4, 2.0 };
		KVxxIl4bkGU = new double[9] { 0.06, 0.074, 0.088, 0.097, 0.107, 0.112, 0.12, 0.126, 0.132 };
	}

	internal static bool NVp3gm6jmuY5YGq6kEO9()
	{
		return mCCV506jxyChAPddxjrO == null;
	}
}
