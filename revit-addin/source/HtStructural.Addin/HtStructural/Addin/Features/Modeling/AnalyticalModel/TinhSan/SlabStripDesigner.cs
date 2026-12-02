using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

internal class SlabStripDesigner
{
	internal static object QBhXRNQpmcXnftLSQAyR;

	public SlabDesignResult NMZ9hadV3UV(EtabsForceResult etabsForceResult_0, SlabMaterial slabMaterial_0, SlabDetailingConfig slabDetailingConfig_0, bool bool_0)
	{
		double moment = 0.0;
		if (!bool_0 || !(etabsForceResult_0.NegativeMoment < 0.0))
		{
			if (!bool_0 && etabsForceResult_0.PositiveMoment > 0.0)
			{
				moment = etabsForceResult_0.PositiveMoment;
			}
		}
		else
		{
			moment = Math.Abs(etabsForceResult_0.NegativeMoment);
		}
		SlabDesignResult slabDesignResult = new SlabDesignResult
		{
			StripData = etabsForceResult_0,
			Location = (bool_0 ? "Gối (-)" : "Nhịp (+)"),
			Moment = moment
		};
		double num = ((etabsForceResult_0.StripWidth <= 0.001) ? 1.0 : etabsForceResult_0.StripWidth);
		double num2 = num * 1000.0;
		double num3 = (bool_0 ? slabDetailingConfig_0.CoverTop : slabDetailingConfig_0.CoverBot);
		double num4 = (slabDesignResult.H0 = etabsForceResult_0.StripThickness - num3 - 10.0);
		if (slabDesignResult.Moment > 0.0)
		{
			double item = qqE9hKVWqvK(slabMaterial_0.ConcreteGrade).Item1;
			(double, double, double, double) tuple = lyL9hETnY3y(slabMaterial_0.SteelGradeMain);
			double item2 = tuple.Item1;
			double item3 = tuple.Item4;
			double num6 = item * slabMaterial_0.GammaB;
			double num7 = ((!bool_0) ? slabDetailingConfig_0.SafetyFactorBot : slabDetailingConfig_0.SafetyFactorTop);
			double num8 = slabDesignResult.Moment * num7;
			double num9 = num8 * 1000000.0 / (num6 * num2 * num4 * num4);
			slabDesignResult.Alpha_m = Math.Round(num9, 3);
			double num10 = item3 * (1.0 - 0.5 * item3);
			if (!(num9 <= num10))
			{
				slabDesignResult.IsOk = false;
				slabDesignResult.StatusMessage = "Tiết diện bị phá hoại (αm > αR). Cần tăng b, h hoặc mác Bê tông.";
			}
			else
			{
				double num11 = 1.0 - Math.Sqrt(1.0 - 2.0 * num9);
				slabDesignResult.Xi = Math.Round(num11, 3);
				double num12 = 1.0 - 0.5 * num11;
				slabDesignResult.Zeta = Math.Round(num12, 3);
				double num13 = num8 * 1000000.0 / (item2 * num12 * num4) / num;
				slabDesignResult.As_req = Math.Round(num13, 0);
				slabDesignResult.Rho = Math.Round(num13 / (1000.0 * num4) * 100.0, 3);
				slabDesignResult.IsOk = true;
				slabDesignResult.StatusMessage = "ĐẠT";
			}
		}
		return slabDesignResult;
	}

	private (double, double, double) qqE9hKVWqvK(string string_0)
	{
		if (string_0 != null)
		{
			int length = string_0.Length;
			if (length == 3)
			{
				switch (string_0[1])
				{
				case '5':
					if (string_0 == "B50")
					{
						return (27.5, 1.6, 39000.0);
					}
					break;
				case '1':
					if (string_0 == "B15")
					{
						return (8.5, 0.75, 24000.0);
					}
					break;
				case '2':
					if (string_0 == "B20")
					{
						return (11.5, 0.9, 27500.0);
					}
					if (string_0 == "B25")
					{
						return (14.5, 1.05, 30000.0);
					}
					break;
				case '3':
					if (string_0 == "B30")
					{
						return (17.0, 1.15, 32500.0);
					}
					if (string_0 == "B35")
					{
						return (19.5, 1.3, 34500.0);
					}
					break;
				case '4':
					if (string_0 == "B40")
					{
						return (22.0, 1.4, 36000.0);
					}
					if (string_0 == "B45")
					{
						return (25.0, 1.5, 37500.0);
					}
					break;
				}
			}
			else if (length == 5 && string_0 == "B22.5")
			{
				return (13.0, 1.0, 28500.0);
			}
		}
		return (17.0, 1.15, 32500.0);
	}

	private (double, double, double, double) lyL9hETnY3y(string string_0)
	{
		return string_0 switch
		{
			"CB240-T" => (210.0, 210.0, 200000.0, 0.615), 
			"CB300-V" => (280.0, 280.0, 200000.0, 0.571), 
			"CB400-V" => (350.0, 350.0, 200000.0, 0.533), 
			"CB500-V" => (435.0, 400.0, 200000.0, 0.493), 
			_ => (350.0, 350.0, 200000.0, 0.533), 
		};
	}

	internal static bool KkgXewQpjTRpIelVJ0Xf()
	{
		return QBhXRNQpmcXnftLSQAyR == null;
	}
}
