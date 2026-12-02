using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public static class PinnedBaseCoefficientHelper
{
	private static readonly double[] RKwx5bplPuX;

	private static readonly double[] FGkx5vn4n5J;

	private static readonly double[] IGMx5BG4cSl;

	private static readonly double[] f9nx5G3JUMN;

	private static readonly double[] J4dx5hq0R0D;

	private static object pi9UGS6NaXvonBe8JiWC;

	public static double DlQx5lbNSJ7(double double_5, out string string_0)
	{
		if (double_5 <= 2.0)
		{
			if (double_5 > f9nx5G3JUMN[0])
			{
				for (int i = 0; i < f9nx5G3JUMN.Length - 1; i++)
				{
					if (!(double_5 > f9nx5G3JUMN[i + 1]))
					{
						double num = (double_5 - f9nx5G3JUMN[i]) / (f9nx5G3JUMN[i + 1] - f9nx5G3JUMN[i]);
						double num2 = J4dx5hq0R0D[i] + num * (J4dx5hq0R0D[i + 1] - J4dx5hq0R0D[i]);
						string_0 = $"a1/d1 = {double_5:F3} → nội suy giữa {f9nx5G3JUMN[i]:F1} ({J4dx5hq0R0D[i]:F3}) và {f9nx5G3JUMN[i + 1]:F1} ({J4dx5hq0R0D[i + 1]:F3}) → α3 = {num2:F4}";
						return num2;
					}
				}
				string_0 = $"α3 = {0.133:F3}";
				return 0.133;
			}
			string_0 = $"a1/d1 = {double_5:F3} ≤ 0.5 → α3 = {J4dx5hq0R0D[0]:F3} (mốc đầu bảng)";
			return J4dx5hq0R0D[0];
		}
		string_0 = $"a1/d1 = {double_5:F3} > 2.0 → α3 = {0.133:F3}";
		return 0.133;
	}

	public static void vISx5MsXvf9(double double_5, out double double_6, out double double_7, out string string_0)
	{
		if (double_5 <= 2.0)
		{
			if (double_5 > 1.0)
			{
				int num = 0;
				while (true)
				{
					if (num < RKwx5bplPuX.Length - 1)
					{
						if (!(double_5 > RKwx5bplPuX[num + 1]))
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
				double num2 = (double_5 - RKwx5bplPuX[num]) / (RKwx5bplPuX[num + 1] - RKwx5bplPuX[num]);
				double_6 = FGkx5vn4n5J[num] + num2 * (FGkx5vn4n5J[num + 1] - FGkx5vn4n5J[num]);
				double_7 = IGMx5BG4cSl[num] + num2 * (IGMx5BG4cSl[num + 1] - IGMx5BG4cSl[num]);
				string_0 = $"b/a = {double_5:F3} → nội suy giữa {RKwx5bplPuX[num]:F1} và {RKwx5bplPuX[num + 1]:F1} → α1 = {double_6:F4}, α2 = {double_7:F4}";
			}
			else
			{
				double_6 = FGkx5vn4n5J[0];
				double_7 = IGMx5BG4cSl[0];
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

	public static double fFjx59SUd9r(double double_5, double double_6, out string string_0)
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

	public static double isWx5xyEVxK(double double_5, double double_6, PinnedBaseWeldMethod pinnedBaseWeldMethod_0, bool bool_0)
	{
		bool flag = pinnedBaseWeldMethod_0 == PinnedBaseWeldMethod.Manual;
		double[] array = new double[6] { 5.0, 10.0, 16.0, 22.0, 32.0, 40.0 };
		double[] array2 = new double[6] { 4.0, 5.0, 6.0, 7.0, 8.0, 9.0 };
		double[] array3 = new double[6] { 3.0, 4.0, 5.0, 6.0, 7.0, 8.0 };
		double[] array4 = new double[6] { 5.0, 6.0, 7.0, 8.0, 9.0, 10.0 };
		double[] array5 = new double[6] { 4.0, 5.0, 6.0, 7.0, 8.0, 9.0 };
		double[] array6;
		if (bool_0)
		{
			array6 = (flag ? array2 : array3);
		}
		else
		{
			array6 = ((!flag) ? array5 : array4);
		}
		double val = array6[^1] + ((!flag) ? 1.0 : 1.0);
		for (int i = 0; i < array.Length; i++)
		{
			if (!(double_5 > array[i]))
			{
				val = array6[i];
				break;
			}
		}
		if (double_6 < 0.6 * double_5)
		{
			double val2 = array6[^1] + ((!flag) ? 1.0 : 1.0);
			for (int j = 0; j < array.Length; j++)
			{
				if (double_6 <= array[j])
				{
					val2 = array6[j];
					break;
				}
			}
			val = Math.Min(val, val2);
		}
		return Math.Min(val, 1.2 * double_6);
	}

	public static double xBqx5mAAniA(double double_5, bool bool_0)
	{
		return isWx5xyEVxK(double_5, double_5, PinnedBaseWeldMethod.Manual, bool_0);
	}

	public static void Beta(PinnedBaseWeldMethod method, double hfMm, out double betaF, out double betaS)
	{
		switch (method)
		{
		case PinnedBaseWeldMethod.AutoSmallWire:
			if (hfMm > 8.0)
			{
				if (hfMm > 12.0)
				{
					betaF = 0.7;
					betaS = 1.0;
				}
				else
				{
					betaF = 0.8;
					betaS = 1.0;
				}
			}
			else
			{
				betaF = 0.9;
				betaS = 1.05;
			}
			break;
		default:
			betaF = 0.7;
			betaS = 1.0;
			break;
		case PinnedBaseWeldMethod.AutoLargeWire:
			if (!(hfMm > 8.0))
			{
				betaF = 1.1;
				betaS = 1.15;
			}
			else if (hfMm > 12.0)
			{
				betaF = 0.7;
				betaS = 1.0;
			}
			else
			{
				betaF = 0.9;
				betaS = 1.05;
			}
			break;
		}
	}

	public static double G14x5jJPeW1(double double_5)
	{
		if (double_5 < 590.0)
		{
			if (double_5 > 490.0)
			{
				return 1.25 + (double_5 - 490.0) / 100.0 * 0.1;
			}
			return 1.25;
		}
		return 1.35;
	}

	public static double K0(PinnedBaseLoadNature nature, PinnedBaseAnchorType anchor)
	{
		switch (nature)
		{
		case PinnedBaseLoadNature.Dynamic:
			if (anchor == PinnedBaseAnchorType.PlateRemovable)
			{
				return 1.15;
			}
			return 1.35;
		default:
			return 1.05;
		case PinnedBaseLoadNature.TallWind:
			return 1.18;
		}
	}

	public static double jNkx5Nr8eCM(PinnedBaseLoadNature pinnedBaseLoadNature_0)
	{
		if (pinnedBaseLoadNature_0 == PinnedBaseLoadNature.Dynamic)
		{
			return 1.1;
		}
		return 0.75;
	}

	public static double fp9x5c0OYAB(PinnedBaseAnchorType pinnedBaseAnchorType_0, PinnedBaseLoadNature pinnedBaseLoadNature_0)
	{
		bool flag = pinnedBaseLoadNature_0 == PinnedBaseLoadNature.Dynamic;
		switch (pinnedBaseAnchorType_0)
		{
		case PinnedBaseAnchorType.Cone:
			if (!flag)
			{
				return 1.8;
			}
			return 2.3;
		case PinnedBaseAnchorType.LShaped:
			if (flag)
			{
				return 1.9;
			}
			return 1.3;
		case PinnedBaseAnchorType.PlateRemovable:
			return 1.5;
		case PinnedBaseAnchorType.Straight:
			if (!flag)
			{
				return 2.0;
			}
			return 2.5;
		default:
			return 1.3;
		case PinnedBaseAnchorType.PlateFixed:
			if (flag)
			{
				return 1.9;
			}
			return 1.3;
		}
	}

	public static double jEPx5TBvVQ2(PinnedBaseAnchorType pinnedBaseAnchorType_0)
	{
		return pinnedBaseAnchorType_0 switch
		{
			PinnedBaseAnchorType.Cone => 0.55, 
			PinnedBaseAnchorType.LShaped => 0.4, 
			PinnedBaseAnchorType.PlateFixed => 0.4, 
			PinnedBaseAnchorType.PlateRemovable => 0.25, 
			PinnedBaseAnchorType.Straight => 0.6, 
			_ => 0.4, 
		};
	}

	public static double Zeta(double dbMm)
	{
		if (dbMm > 12.0)
		{
			if (dbMm > 16.0)
			{
				if (dbMm > 24.0)
				{
					if (dbMm > 36.0)
					{
						if (dbMm > 48.0)
						{
							if (dbMm > 72.0)
							{
								if (dbMm > 90.0)
								{
									if (dbMm > 125.0)
									{
										return 2.5;
									}
									return 2.2;
								}
								return 2.0;
							}
							return 1.8;
						}
						return 1.6;
					}
					return 1.3;
				}
				return 1.1;
			}
			return 1.0;
		}
		return 0.9;
	}

	public static double Xsix53AlaGs(double double_5)
	{
		double[] array = new double[5] { 0.05, 0.2, 0.8, 2.0, 5.0 };
		double[] array2 = new double[5] { 3.15, 2.25, 1.57, 1.25, 1.0 };
		if (double_5 > array[0])
		{
			if (double_5 < array[^1])
			{
				int num = 0;
				while (true)
				{
					if (num < array.Length - 1)
					{
						if (!(double_5 > array[num + 1]))
						{
							break;
						}
						num++;
						continue;
					}
					return 1.0;
				}
				double num2 = (Math.Log10(double_5) - Math.Log10(array[num])) / (Math.Log10(array[num + 1]) - Math.Log10(array[num]));
				return array2[num] + num2 * (array2[num + 1] - array2[num]);
			}
			return array2[^1];
		}
		return array2[0];
	}

	public static double PA7x5Zg2YuK(PinnedBaseAnchorType pinnedBaseAnchorType_0, double double_5, bool bool_0, out string string_0)
	{
		if (!bool_0)
		{
			switch (pinnedBaseAnchorType_0)
			{
			case PinnedBaseAnchorType.LShaped:
				string_0 = "L.5.2: bu lông cấu tạo chữ L → H = 15db";
				return 15.0;
			case PinnedBaseAnchorType.PlateFixed:
			case PinnedBaseAnchorType.PlateRemovable:
				string_0 = "L.5.2: bu lông cấu tạo có bản neo → H = 10db";
				return 10.0;
			default:
				string_0 = "L.5.2: bu lông cấu tạo lắp vào lỗ khoan → H = 5db";
				return 5.0;
			}
		}
		switch (pinnedBaseAnchorType_0)
		{
		case PinnedBaseAnchorType.PlateRemovable:
			string_0 = "Bảng L.1: bản neo tháo được → H = 30db";
			return 30.0;
		case PinnedBaseAnchorType.Cone:
			if (double_5 >= 16.0)
			{
				string_0 = "Bảng L.1: đầu côn → H = 10db";
				return 10.0;
			}
			string_0 = "Bảng L.1: đầu côn db < 16 → H = 8db";
			return 8.0;
		case PinnedBaseAnchorType.LShaped:
			string_0 = "Bảng L.1: chữ L → H = 25db";
			return 25.0;
		case PinnedBaseAnchorType.Straight:
			string_0 = "Bảng L.1: thẳng → H = 10db";
			return 10.0;
		default:
			string_0 = "H = 25db";
			return 25.0;
		case PinnedBaseAnchorType.PlateFixed:
			string_0 = "Bảng L.1: bản neo không tháo → H = 15db";
			return 15.0;
		}
	}

	public static double AHhx5PSedQb(PinnedBaseAnchorType pinnedBaseAnchorType_0)
	{
		return pinnedBaseAnchorType_0 switch
		{
			PinnedBaseAnchorType.Cone => 8.0, 
			PinnedBaseAnchorType.LShaped => 6.0, 
			PinnedBaseAnchorType.PlateFixed => 8.0, 
			PinnedBaseAnchorType.PlateRemovable => 10.0, 
			PinnedBaseAnchorType.Straight => 5.0, 
			_ => 6.0, 
		};
	}

	public static double gD6x5RfSF8t(PinnedBaseAnchorType pinnedBaseAnchorType_0)
	{
		return pinnedBaseAnchorType_0 switch
		{
			PinnedBaseAnchorType.Cone => 8.0, 
			PinnedBaseAnchorType.LShaped => 4.0, 
			PinnedBaseAnchorType.PlateFixed => 6.0, 
			PinnedBaseAnchorType.PlateRemovable => 6.0, 
			PinnedBaseAnchorType.Straight => 5.0, 
			_ => 4.0, 
		};
	}

	public static double gKRx5JmQPLr(double double_5)
	{
		if (double_5 > 30.0)
		{
			if (double_5 > 48.0)
			{
				return 200.0;
			}
			return 150.0;
		}
		return 100.0;
	}

	public static string Hh5x5DnA20q(PinnedBaseAnchorType pinnedBaseAnchorType_0)
	{
		return pinnedBaseAnchorType_0 switch
		{
			PinnedBaseAnchorType.Cone => "đầu côn", 
			PinnedBaseAnchorType.LShaped => "chữ L", 
			PinnedBaseAnchorType.PlateFixed => "bản neo không tháo", 
			PinnedBaseAnchorType.PlateRemovable => "bản neo tháo được", 
			PinnedBaseAnchorType.Straight => "thẳng (lỗ khoan)", 
			_ => pinnedBaseAnchorType_0.ToString(), 
		};
	}

	static PinnedBaseCoefficientHelper()
	{
		RKwx5bplPuX = new double[11]
		{
			1.0, 1.1, 1.2, 1.3, 1.4, 1.5, 1.6, 1.7, 1.8, 1.9,
			2.0
		};
		FGkx5vn4n5J = new double[11]
		{
			0.048, 0.055, 0.063, 0.069, 0.075, 0.081, 0.086, 0.091, 0.094, 0.098,
			0.1
		};
		IGMx5BG4cSl = new double[11]
		{
			0.048, 0.049, 0.05, 0.05, 0.05, 0.05, 0.049, 0.048, 0.048, 0.047,
			0.046
		};
		f9nx5G3JUMN = new double[9] { 0.5, 0.6, 0.7, 0.8, 0.9, 1.0, 1.2, 1.4, 2.0 };
		J4dx5hq0R0D = new double[9] { 0.06, 0.074, 0.088, 0.097, 0.107, 0.112, 0.12, 0.126, 0.132 };
	}

	internal static bool jZq2Ou6NK6Zlx222PjdE()
	{
		return pi9UGS6NaXvonBe8JiWC == null;
	}
}
