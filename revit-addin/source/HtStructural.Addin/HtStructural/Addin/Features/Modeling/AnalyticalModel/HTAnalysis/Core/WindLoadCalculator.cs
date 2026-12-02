using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

internal class WindLoadCalculator
{
	private static object hXbmom6E6ZJZt3jrEXJ8;

	public double MTJNZd9Aaim(double double_0)
	{
		return 0.852 * double_0;
	}

	public double dy1NZpeIHqm(double double_0, double double_1, double double_2)
	{
		if (double_0 > double_1)
		{
			if (double_0 > 2.0 * double_1)
			{
				if (double_2 < double_0 - double_1)
				{
					if (double_2 <= double_1)
					{
						return double_1;
					}
					return double_2;
				}
				return double_0;
			}
			if (!(double_2 > double_1))
			{
				return double_1;
			}
			return double_0;
		}
		return double_0;
	}

	public double rwTNZts2jtX(double double_0, WindTerrainCategory windTerrainCategory_0)
	{
		double double_1 = Math.Max(double_0, windTerrainCategory_0.Zmin);
		int int_ = 0;
		if (windTerrainCategory_0.TerrainName == "B")
		{
			int_ = 1;
		}
		else if (windTerrainCategory_0.TerrainName == "C")
		{
			int_ = 2;
		}
		return WindTerrainCalculator.wPENJHjvB0b(double_1, int_);
	}

	public double c6TNZzQ8aAK(double double_0, double double_1)
	{
		var (num, value) = WindTerrainCalculator.Ns1NJCD5SaX((double_1 <= 0.0) ? 1.0 : (double_0 / double_1));
		return num + Math.Abs(value);
	}

	public double yMXNPVlFHvv(double double_0, double double_1, double double_2, double double_3 = 1.0)
	{
		double num = WindTerrainCalculator.BkGNJUrcbQ1((double_1 <= 0.0) ? 1.0 : (double_2 / double_1));
		double val = WindTerrainCalculator.LfpNJi0cLMs(double_0, double_1);
		val = Math.Max(1.0, Math.Min(val, 200.0));
		return WindTerrainCalculator.Qs5NJLVNU57(val) * num;
	}

	public AerodynamicCoefficientResult In4NPnoq6q9(double double_0, double double_1, double double_2, bool bool_0)
	{
		AerodynamicCoefficientResult aerodynamicCoefficientResult2 = new AerodynamicCoefficientResult
		{
			UseF16 = bool_0
		};
		double num = ((double_2 <= 0.0) ? 1.0 : (double_0 / double_2));
		(double, double) tuple = WindTerrainCalculator.Ns1NJCD5SaX(num);
		double item = tuple.Item1;
		double item2 = tuple.Item2;
		aerodynamicCoefficientResult2.HdRatio = Math.Round(num, 3);
		aerodynamicCoefficientResult2.CeD = item;
		aerodynamicCoefficientResult2.CeE = item2;
		aerodynamicCoefficientResult2.CF4 = Math.Round(item + Math.Abs(item2), 3);
		double num2 = ((double_1 <= 0.0) ? 1.0 : (double_2 / double_1));
		double num3 = WindTerrainCalculator.BkGNJUrcbQ1(num2);
		double val = WindTerrainCalculator.LfpNJi0cLMs(double_0, double_1);
		val = Math.Max(1.0, Math.Min(val, 200.0));
		double num4 = WindTerrainCalculator.Qs5NJLVNU57(val);
		double value = num4 * num3;
		aerodynamicCoefficientResult2.DbRatio = Math.Round(num2, 3);
		aerodynamicCoefficientResult2.CxInf = Math.Round(num3, 3);
		aerodynamicCoefficientResult2.Lambda = Math.Round(double_0 / Math.Max(double_1, 0.01), 3);
		aerodynamicCoefficientResult2.LambdaE = Math.Round(val, 3);
		aerodynamicCoefficientResult2.KLambda = Math.Round(num4, 3);
		aerodynamicCoefficientResult2.CxF16 = Math.Round(value, 3);
		aerodynamicCoefficientResult2.CFinal = (bool_0 ? Math.Round(value, 3) : Math.Round(item + Math.Abs(item2), 3));
		return aerodynamicCoefficientResult2;
	}

	private double fDhNPsrM1Hk(double double_0)
	{
		if (double_0 >= 1E-10)
		{
			return 1.0 / double_0 - 1.0 / (2.0 * double_0 * double_0) * (1.0 - Math.Exp(-2.0 * double_0));
		}
		return 1.0;
	}

	public WindTurbulenceParameters UwcNPHMyhtE(WindTerrainCategory windTerrainCategory_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		WindTurbulenceParameters windTurbulenceParameters2 = new WindTurbulenceParameters();
		bool flag = (windTurbulenceParameters2.IsRigid = double_3 <= 1.0);
		double num = ((double_3 <= 0.001) ? 1000.0 : (1.0 / double_3));
		double num2 = Math.Max(0.6 * double_0, windTerrainCategory_0.Zmin);
		windTurbulenceParameters2.Zs = Math.Round(num2, 2);
		double cr = windTerrainCategory_0.Cr;
		double zt = windTerrainCategory_0.Zt;
		double epsilon = windTerrainCategory_0.Epsilon;
		double epsilon2 = windTerrainCategory_0.Epsilon;
		double alphaBar = windTerrainCategory_0.AlphaBar;
		epsilon = windTerrainCategory_0.AlphaBar;
		epsilon2 = windTerrainCategory_0.Epsilon;
		alphaBar = windTerrainCategory_0.Epsilon1;
		windTurbulenceParameters2.Cr = cr;
		windTurbulenceParameters2.Lstar = zt;
		windTurbulenceParameters2.EpsilonVal = epsilon;
		windTurbulenceParameters2.BBar = epsilon2;
		windTurbulenceParameters2.AlphaBarVal = alphaBar;
		windTurbulenceParameters2.V3s50 = double_4;
		windTurbulenceParameters2.Beta = double_5;
		double num3 = cr * Math.Pow(10.0 / num2, 1.0 / 6.0);
		windTurbulenceParameters2.Izs = Math.Round(num3, 4);
		double num4 = zt * Math.Pow(num2 / 10.0, epsilon);
		windTurbulenceParameters2.Lzs = Math.Round(num4, 2);
		double num5 = epsilon2 * Math.Pow(num2 / 10.0, alphaBar) * double_4;
		windTurbulenceParameters2.Vzs = Math.Round(num5, 2);
		double num6 = num * num4 / num5;
		windTurbulenceParameters2.N1 = Math.Round(num6, 4);
		double num7 = 2.0 * Math.Log(3600.0 * num);
		double num8 = ((num7 <= 0.0) ? 3.4 : (Math.Sqrt(num7) + 0.577 / Math.Sqrt(num7)));
		windTurbulenceParameters2.GR = Math.Round(num8, 3);
		double num9 = 7.47 * num6 / Math.Pow(1.0 + 10.3 * num6, 1.6666666666666667);
		windTurbulenceParameters2.Rn = Math.Round(num9, 4);
		double num10 = 4.6 * num * double_0 / num5;
		double num11 = 4.6 * num * double_1 / num5;
		double num12 = 15.4 * num * double_2 / num5;
		windTurbulenceParameters2.EtaH = Math.Round(num10, 3);
		windTurbulenceParameters2.EtaB = Math.Round(num11, 3);
		windTurbulenceParameters2.EtaD = Math.Round(num12, 3);
		double num13 = fDhNPsrM1Hk(num10);
		double num14 = fDhNPsrM1Hk(num11);
		double num15 = fDhNPsrM1Hk(num12);
		windTurbulenceParameters2.Rh = Math.Round(num13, 4);
		windTurbulenceParameters2.RB = Math.Round(num14, 4);
		windTurbulenceParameters2.Rd = Math.Round(num15, 4);
		double num16 = Math.Sqrt(1.0 / (1.0 + 0.63 * Math.Pow((double_1 + double_0) / num4, 0.63)));
		windTurbulenceParameters2.Q = Math.Round(num16, 4);
		double num17 = Math.Sqrt(num9 * num13 * num14 * (0.53 + 0.47 * num15) / double_5);
		windTurbulenceParameters2.R = Math.Round(num17, 4);
		double num18 = 1.0 + 1.7 * num3 * Math.Sqrt(11.559999999999999 * num16 * num16 + num8 * num8 * num17 * num17);
		double num19 = 1.0 + 5.779999999999999 * num3;
		double value = 0.925 * num18 / num19;
		windTurbulenceParameters2.Gf = Math.Round(value, 3);
		if (flag)
		{
			windTurbulenceParameters2.Gf = 0.85;
		}
		return windTurbulenceParameters2;
	}

	public double k89NPU2xkAg(bool bool_0, double double_0, double double_1 = 0.0)
	{
		if (bool_0)
		{
			return 0.85;
		}
		return 0.85 + double_0 / 2840.0;
	}

	private WindDirectionResult qsdNPLl5woB(string string_0, List<WindStoryItem> list_0, WindTerrainCategory windTerrainCategory_0, double double_0, Func<WindStoryItem, double> func_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6 = 0.0, double double_7 = 0.5)
	{
		WindDirectionResult windDirectionResult2 = new WindDirectionResult
		{
			DirectionName = string_0,
			C = double_2,
			Gf = double_3
		};
		double num = 1.0 - double_7;
		for (int i = 0; i < list_0.Count; i++)
		{
			WindStoryItem windStoryItem2 = list_0[i];
			double elevation = windStoryItem2.Elevation;
			double num2 = func_0(windStoryItem2);
			double num3 = dy1NZpeIHqm(double_1, num2, elevation);
			double num4 = rwTNZts2jtX(num3, windTerrainCategory_0);
			double num5 = double_0 * num4 * double_2 * double_3;
			double num6 = 0.0;
			double storyHeight = windStoryItem2.StoryHeight;
			if (i < list_0.Count - 1)
			{
				num6 = list_0[i + 1].StoryHeight;
			}
			double num7;
			if (i == list_0.Count - 1)
			{
				num7 = storyHeight / 2.0 + double_6;
			}
			else
			{
				num7 = ((i == 0) ? ((storyHeight + num6) / 2.0) : ((storyHeight + num6) / 2.0));
			}
			double num8 = num7 * num2;
			double value = num5 * num8;
			double num9 = 2.1 * double_4 * double_5 * num5;
			double value2 = num9 * num8;
			double num10 = num5 * num7;
			double value3 = num9 * num7;
			double value4 = num10 * double_7;
			double value5 = num10 * num;
			windDirectionResult2.FloorResults.Add(new WindStoryLoadResult
			{
				StoryName = windStoryItem2.StoryName,
				Hi = Math.Round(windStoryItem2.StoryHeight, 2),
				Z = Math.Round(elevation, 2),
				Ze = Math.Round(num3, 2),
				Kze = Math.Round(num4, 4),
				Wk = Math.Round(num5, 4),
				BWidth = Math.Round(num2, 2),
				Wtt = Math.Round(num9, 4),
				TributaryH = Math.Round(num7, 2),
				S = Math.Round(num8, 2),
				Fk = Math.Round(value, 2),
				Ftt = Math.Round(value2, 2),
				WBeamTc = Math.Round(num10, 4),
				WBeamTt = Math.Round(value3, 4),
				WBeamWindward = Math.Round(value4, 4),
				WBeamLeeward = Math.Round(value5, 4)
			});
		}
		return windDirectionResult2;
	}

	public (WindDirectionResult, WindDirectionResult, WindTurbulenceParameters, WindTurbulenceParameters, AerodynamicCoefficientResult, AerodynamicCoefficientResult) qsfNPCuZURj(WindPressureZone windPressureZone_0, WindTerrainCategory windTerrainCategory_0, List<WindStoryItem> list_0, bool bool_0, bool bool_1, double double_0, double double_1, double double_2, double double_3, double double_4 = 0.0, double double_5 = 0.02, double double_6 = 0.0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			throw new ArgumentException("Danh sach tang trong.");
		}
		double elevation = list_0[list_0.Count - 1].Elevation;
		double double_7 = MTJNZd9Aaim(windPressureZone_0.W0);
		double num = 0.0;
		double num2 = 0.0;
		foreach (WindStoryItem item in list_0)
		{
			num += item.Bx;
			num2 += item.By;
		}
		num /= (double)list_0.Count;
		num2 /= (double)list_0.Count;
		double num3;
		double num4;
		if (!bool_0)
		{
			num3 = c6TNZzQ8aAK(elevation, num);
			num4 = c6TNZzQ8aAK(elevation, num2);
		}
		else
		{
			num3 = yMXNPVlFHvv(elevation, num2, num);
			num4 = yMXNPVlFHvv(elevation, num, num2);
		}
		AerodynamicCoefficientResult aerodynamicCoefficientResult2 = In4NPnoq6q9(elevation, num2, num, bool_0);
		AerodynamicCoefficientResult aerodynamicCoefficientResult3 = In4NPnoq6q9(elevation, num, num2, bool_0);
		double num5;
		double num6;
		WindTurbulenceParameters windTurbulenceParameters2;
		WindTurbulenceParameters windTurbulenceParameters3;
		if (double_4 <= 0.0)
		{
			bool flag = double_0 <= 1.0;
			bool flag2 = double_1 <= 1.0;
			num5 = k89NPU2xkAg(flag, elevation, double_0);
			num6 = k89NPU2xkAg(flag2, elevation, double_1);
			windTurbulenceParameters2 = new WindTurbulenceParameters
			{
				Gf = num5,
				IsRigid = flag,
				Zs = 0.6 * elevation
			};
			windTurbulenceParameters3 = new WindTurbulenceParameters
			{
				Gf = num6,
				IsRigid = flag2,
				Zs = 0.6 * elevation
			};
		}
		else
		{
			windTurbulenceParameters2 = UwcNPHMyhtE(windTerrainCategory_0, elevation, num2, num, double_0, double_4, double_5);
			windTurbulenceParameters3 = UwcNPHMyhtE(windTerrainCategory_0, elevation, num, num2, double_1, double_4, double_5);
			num5 = windTurbulenceParameters2.Gf;
			num6 = windTurbulenceParameters3.Gf;
		}
		double num7 = Math.Abs(aerodynamicCoefficientResult2.CeD) + Math.Abs(aerodynamicCoefficientResult2.CeE);
		double double_8 = ((num7 <= 0.0) ? 0.6 : (Math.Abs(aerodynamicCoefficientResult2.CeD) / num7));
		double num8 = Math.Abs(aerodynamicCoefficientResult3.CeD) + Math.Abs(aerodynamicCoefficientResult3.CeE);
		double double_9 = ((num8 <= 0.0) ? 0.6 : (Math.Abs(aerodynamicCoefficientResult3.CeD) / num8));
		WindDirectionResult windDirectionResult2 = qsdNPLl5woB("Phuong X", list_0, windTerrainCategory_0, double_7, (WindStoryItem s) => s.By, elevation, (!bool_0) ? num3 : aerodynamicCoefficientResult2.CFinal, num5, double_2, double_3, double_6, double_8);
		windDirectionResult2.B = num2;
		windDirectionResult2.D = num;
		WindDirectionResult windDirectionResult3 = qsdNPLl5woB("Phuong Y", list_0, windTerrainCategory_0, double_7, (WindStoryItem s) => s.Bx, elevation, (!bool_0) ? num4 : aerodynamicCoefficientResult3.CFinal, num6, double_2, double_3, double_6, double_9);
		windDirectionResult3.B = num;
		windDirectionResult3.D = num2;
		return (windDirectionResult2, windDirectionResult3, windTurbulenceParameters2, windTurbulenceParameters3, aerodynamicCoefficientResult2, aerodynamicCoefficientResult3);
	}

	internal static bool OxRt0f6ErDEq3WdKIJS6()
	{
		return hXbmom6E6ZJZt3jrEXJ8 == null;
	}
}
