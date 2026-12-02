using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSanRobot;

internal class RobotSlabRebarCalculator
{
	private static object n5g4CBQdXylSldViXvlI;

	public void wiE9v1PGnqp(double double_0, double double_1, double double_2, out double double_3, out double double_4, out double double_5, out double double_6)
	{
		double num = Math.Abs(double_2);
		double num2 = double_0 + num;
		double num3 = double_1 + num;
		if (!(num2 > 0.0))
		{
			num2 = 0.0;
			if (Math.Abs(double_0) > 0.0001)
			{
				num3 = double_1 + double_2 * double_2 / Math.Abs(double_0);
			}
		}
		if (!(num3 > 0.0))
		{
			num3 = 0.0;
			if (Math.Abs(double_1) > 0.0001)
			{
				num2 = double_0 + double_2 * double_2 / Math.Abs(double_1);
			}
		}
		if (!(num2 >= 0.0))
		{
			num2 = 0.0;
		}
		if (!(num3 >= 0.0))
		{
			num3 = 0.0;
		}
		double num4 = double_0 - num;
		double num5 = double_1 - num;
		if (!(num4 < 0.0))
		{
			num4 = 0.0;
			if (Math.Abs(double_0) > 0.0001)
			{
				num5 = double_1 - double_2 * double_2 / Math.Abs(double_0);
			}
		}
		if (!(num5 < 0.0))
		{
			num5 = 0.0;
			if (Math.Abs(double_1) > 0.0001)
			{
				num4 = double_0 - double_2 * double_2 / Math.Abs(double_1);
			}
		}
		if (!(num4 <= 0.0))
		{
			num4 = 0.0;
		}
		if (num5 > 0.0)
		{
			num5 = 0.0;
		}
		double_5 = num2;
		double_6 = num3;
		double_3 = Math.Abs(num4);
		double_4 = Math.Abs(num5);
	}

	public double L6i9v7OL460(double double_0, double double_1, double double_2, string string_0, string string_1, double double_3)
	{
		if (double_0 > 0.0)
		{
			double item = quG9vOA09nF(string_0).Item1;
			(double, double, double, double) tuple = Lof9vqngIIA(string_1);
			double item2 = tuple.Item1;
			double item3 = tuple.Item4;
			double num = item * double_3;
			double num2 = double_2 + 5.0;
			double num3 = double_1 - num2;
			double num4 = 1000.0;
			double num5 = double_0 * 1000000.0 / (num * num4 * num3 * num3);
			double num6 = item3 * (1.0 - 0.5 * item3);
			if (num5 > num6)
			{
				return Math.Round(item3 * num * num4 * num3 / item2, 1);
			}
			return Math.Round((1.0 - Math.Sqrt(1.0 - 2.0 * num5)) * num * num4 * num3 / item2, 1);
		}
		return 0.0;
	}

	private (double, double, double) quG9vOA09nF(string string_0)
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
					break;
				}
			}
			else if (length == 5 && string_0 == "B22.5")
			{
				return (13.0, 1.0, 28500.0);
			}
		}
		return (14.5, 1.05, 30000.0);
	}

	private (double, double, double, double) Lof9vqngIIA(string string_0)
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

	internal static bool wLETiwQd0TAJEh2WclGD()
	{
		return n5g4CBQdXylSldViXvlI == null;
	}
}
