using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public static class PileGroupGeometryHelper
{
	public static (List<(double, double)>, List<(double, double)>) KbmmogWgwym(int int_0, double double_0, double double_1, double double_2, int int_1 = 2, int int_2 = 2)
	{
		List<(double, double)> list = new List<(double, double)>();
		List<(double, double)> list2 = new List<(double, double)>();
		double num = double_2 / 2.0;
		double num2 = double_0 / 2.0;
		double num3 = num + double_1;
		switch (int_0)
		{
		case 11:
		{
			if (int_1 < 1)
			{
				int_1 = 1;
			}
			if (int_2 < 1)
			{
				int_2 = 1;
			}
			double num54 = (double)(-(int_1 - 1)) * double_0 / 2.0;
			double num55 = (double)(-(int_2 - 1)) * double_0 / 2.0;
			for (int i = 0; i < int_1; i++)
			{
				for (int j = 0; j < int_2; j++)
				{
					double item24 = num54 + (double)i * double_0;
					double item25 = num55 + (double)j * double_0;
					list.Add((item24, item25));
				}
			}
			double num56 = (double)(int_1 - 1) * double_0;
			double num57 = (double)(int_2 - 1) * double_0;
			double item26 = num54 - num3;
			double item27 = num54 + num56 + num3;
			double item28 = num55 - num3;
			double item29 = num55 + num57 + num3;
			list2.Add((item26, item28));
			list2.Add((item27, item28));
			list2.Add((item27, item29));
			list2.Add((item26, item29));
			break;
		}
		default:
			list.Add((0.0, 0.0));
			list2.Add((0.0 - num3, 0.0 - num3));
			list2.Add((num3, 0.0 - num3));
			list2.Add((num3, num3));
			list2.Add((0.0 - num3, num3));
			break;
		case 1:
			list.Add((0.0, 0.0));
			list2.Add((0.0 - num3, 0.0 - num3));
			list2.Add((num3, 0.0 - num3));
			list2.Add((num3, num3));
			list2.Add((0.0 - num3, num3));
			break;
		case 2:
			list.Add((0.0, num2));
			list.Add((0.0, 0.0 - num2));
			list2.Add((0.0 - num3, 0.0 - num2 - num3));
			list2.Add((num3, 0.0 - num2 - num3));
			list2.Add((num3, num2 + num3));
			list2.Add((0.0 - num3, num2 + num3));
			break;
		case 3:
			list.Add((0.0, double_0));
			list.Add((0.0, 0.0));
			list.Add((0.0, 0.0 - double_0));
			list2.Add((0.0 - num3, 0.0 - double_0 - num3));
			list2.Add((num3, 0.0 - double_0 - num3));
			list2.Add((num3, double_0 + num3));
			list2.Add((0.0 - num3, double_0 + num3));
			break;
		case 4:
		{
			double num50 = double_0 * Math.Sqrt(3.0) / 2.0;
			double num51 = (0.0 - num50) / 3.0;
			double num52 = 2.0 * num50 / 3.0;
			list.Add((num51, double_0 / 2.0));
			list.Add((num51, (0.0 - double_0) / 2.0));
			list.Add((num52, 0.0));
			double item19 = num51 - num3;
			double item20 = double_0 / 2.0 + num3;
			double item21 = (0.0 - double_0) / 2.0 - num3;
			double item22 = num52 + num3;
			double num53 = num3 / Math.Sqrt(3.0);
			double item23 = num52 - double_0 * Math.Sqrt(3.0) / 2.0 + num3 * (2.0 - Math.Sqrt(3.0));
			list2.Add((item19, item20));
			list2.Add((item23, item20));
			list2.Add((item22, num53));
			list2.Add((item22, 0.0 - num53));
			list2.Add((item23, item21));
			list2.Add((item19, item21));
			break;
		}
		case 5:
		{
			list.Add((0.0 - num2, num2));
			list.Add((0.0 - num2, 0.0 - num2));
			list.Add((num2, 0.0 - num2));
			double item15 = 0.0 - num2 - num3;
			double item16 = num2 + num3;
			double item17 = 0.0 - num2 - num3;
			double item18 = num2 + num3;
			double num49 = num3 * (Math.Sqrt(2.0) - 1.0) - num2;
			list2.Add((item15, item18));
			list2.Add((num49, item18));
			list2.Add((item16, num49));
			list2.Add((item16, item17));
			list2.Add((item15, item17));
			break;
		}
		case 6:
			list.Add((0.0 - num2, num2));
			list.Add((num2, num2));
			list.Add((0.0 - num2, 0.0 - num2));
			list.Add((num2, 0.0 - num2));
			list2.Add((0.0 - num2 - num3, 0.0 - num2 - num3));
			list2.Add((num2 + num3, 0.0 - num2 - num3));
			list2.Add((num2 + num3, num2 + num3));
			list2.Add((0.0 - num2 - num3, num2 + num3));
			break;
		case 7:
		{
			double num48 = double_0 / Math.Sqrt(2.0);
			list.Add((0.0 - num48, num48));
			list.Add((num48, num48));
			list.Add((0.0, 0.0));
			list.Add((0.0 - num48, 0.0 - num48));
			list.Add((num48, 0.0 - num48));
			list2.Add((0.0 - num48 - num3, 0.0 - num48 - num3));
			list2.Add((num48 + num3, 0.0 - num48 - num3));
			list2.Add((num48 + num3, num48 + num3));
			list2.Add((0.0 - num48 - num3, num48 + num3));
			break;
		}
		case 8:
		{
			list.Add((0.0 - num2, double_0));
			list.Add((0.0 - num2, 0.0));
			list.Add((0.0 - num2, 0.0 - double_0));
			list.Add((num2, 0.0));
			double item10 = 0.0 - num2 - num3;
			double num28 = num2 + num3;
			double num29 = double_0 + num3;
			double num30 = 0.0 - double_0 - num3;
			double num31 = 0.0 - double_0;
			double num32 = 0.0 - num31;
			double num33 = Math.Sqrt(num32 * num32 + double_0 * double_0);
			double num34 = num32 / num33;
			double num35 = double_0 / num33;
			double num36 = double_0 / 2.0;
			double num37 = 0.0 + num3 * num34;
			double num38 = num36 + num3 * num35;
			double num39 = num31 / double_0;
			double item11 = num37 + (num29 - num38) / num39;
			double item12 = num38 + num39 * (num28 - num37);
			double num40 = 0.0 - double_0;
			double num41 = Math.Sqrt(double_0 * double_0 + num40 * num40);
			double num42 = double_0 / num41;
			double num43 = num40 / num41;
			double num44 = (0.0 - double_0) / 2.0;
			double num45 = 0.0 + num3 * num42;
			double num46 = num44 + num3 * num43;
			double num47 = double_0 / double_0;
			double item13 = num45 + (num30 - num46) / num47;
			double item14 = num46 + num47 * (num28 - num45);
			list2.Add((item10, num29));
			list2.Add((item11, num29));
			list2.Add((num28, item12));
			list2.Add((num28, item14));
			list2.Add((item13, num30));
			list2.Add((item10, num30));
			break;
		}
		case 9:
		{
			list.Add((0.0 - double_0, num2));
			list.Add((0.0, num2));
			list.Add((double_0, num2));
			list.Add((0.0 - double_0, 0.0 - num2));
			list.Add((0.0, 0.0 - num2));
			list.Add((double_0, 0.0 - num2));
			double item6 = 0.0 - double_0 - num3;
			double item7 = double_0 + num3;
			double item8 = num2 + num3;
			double item9 = 0.0 - num2 - num3;
			list2.Add((item6, item9));
			list2.Add((item7, item9));
			list2.Add((item7, item8));
			list2.Add((item6, item8));
			break;
		}
		case 10:
		{
			list.Add((0.0 - num2, double_0));
			list.Add((0.0 - num2, 0.0));
			list.Add((0.0 - num2, 0.0 - double_0));
			double num4 = double_0 / 2.0;
			double num5 = (0.0 - double_0) / 2.0;
			list.Add((num2, num4));
			list.Add((num2, num5));
			double item = 0.0 - num2 - num3;
			double num6 = num2 + num3;
			double num7 = double_0 + num3;
			double num8 = 0.0 - double_0 - num3;
			double num9 = num4 - double_0;
			double num10 = 0.0 - num9;
			double num11 = Math.Sqrt(num10 * num10 + double_0 * double_0);
			double num12 = num10 / num11;
			double num13 = double_0 / num11;
			double num14 = (double_0 + num4) / 2.0;
			double num15 = 0.0 + num3 * num12;
			double num16 = num14 + num3 * num13;
			double num17 = num9 / double_0;
			double item2 = num15 + (num7 - num16) / num17;
			double item3 = num16 + num17 * (num6 - num15);
			double num18 = num5 - (0.0 - double_0);
			double num19 = 0.0 - double_0;
			double num20 = Math.Sqrt(num18 * num18 + num19 * num19);
			double num21 = num18 / num20;
			double num22 = num19 / num20;
			double num23 = 0.0;
			double num24 = (0.0 - double_0 + num5) / 2.0;
			double num25 = num23 + num3 * num21;
			double num26 = num24 + num3 * num22;
			double num27 = num18 / double_0;
			double item4 = num25 + (num8 - num26) / num27;
			double item5 = num26 + num27 * (num6 - num25);
			list2.Add((item, num7));
			list2.Add((item2, num7));
			list2.Add((num6, item3));
			list2.Add((num6, item5));
			list2.Add((item4, num8));
			list2.Add((item, num8));
			break;
		}
		}
		return (list2, list);
	}

	public static (double, double) kfKmoaNkCSs(string string_0, string string_1, double double_0, double double_1, List<(double, double)> list_0, int int_0)
	{
		if (!(double_0 > 0.0) || double_1 <= 0.0 || list_0 == null || list_0.Count < 3)
		{
			return (0.0, 0.0);
		}
		if (int_0 != 4 && int_0 != 5 && int_0 != 8 && int_0 != 10)
		{
			double double_2 = list_0.Min(((double X, double Y) p) => p.X);
			double double_3 = list_0.Max(((double X, double Y) p) => p.X);
			double double_4 = list_0.Min(((double X, double Y) p) => p.Y);
			double double_5 = list_0.Max(((double X, double Y) p) => p.Y);
			return E3RmoEeKLM6(string_0, string_1, double_0, double_1, double_2, double_3, double_4, double_5);
		}
		return F0cmoK1Kp7N(string_0, string_1, double_0, double_1, list_0);
	}

	private static (double, double) F0cmoK1Kp7N(string string_0, string string_1, double double_0, double double_1, List<(double, double)> list_0)
	{
		if (!(double_0 > 0.0) || double_1 <= 0.0 || list_0 == null || list_0.Count < 3)
		{
			return (0.0, 0.0);
		}
		double num = double_0 / 2.0;
		double num2 = double_1 / 2.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		switch (string_0)
		{
		case "Bottom":
		{
			double dKovo7u4plA = list_0.Min(((double X, double Y) pt) => pt.Y);
			List<(double, double)> list = list_0.Where(((double X, double Y) p) => Math.Abs(p.Y - dKovo7u4plA) < 0.001).ToList();
			if (list.Count == 0)
			{
				List<(double, double)> list4 = list_0.OrderBy(((double X, double Y) p) => p.Y).ToList();
				double lfBvoKQ7nfj = list4[0].Item2;
				list = list4.Where(((double X, double Y) p) => Math.Abs(p.Y - lfBvoKQ7nfj) < 0.01).ToList();
			}
			list = list.OrderBy(((double X, double Y) p) => p.X).ToList();
			if (!(string_1 == "Left"))
			{
				if (!(string_1 == "Right"))
				{
					num5 = list.Average(((double X, double Y) p) => p.X);
					num6 = dKovo7u4plA;
				}
				else
				{
					(num5, num6) = list[list.Count - 1];
				}
			}
			else
			{
				(num5, num6) = list[0];
			}
			break;
		}
		case "Top":
		{
			double mBjvoOHs4k4 = list_0.Max(((double X, double Y) pt) => pt.Y);
			List<(double, double)> list = list_0.Where(((double X, double Y) p) => Math.Abs(p.Y - mBjvoOHs4k4) < 0.001).ToList();
			if (list.Count == 0)
			{
				List<(double, double)> list5 = list_0.OrderByDescending(((double X, double Y) p) => p.Y).ToList();
				double TERvo4ZuSDK = list5[0].Item2;
				list = list5.Where(((double X, double Y) p) => Math.Abs(p.Y - TERvo4ZuSDK) < 0.01).ToList();
			}
			list = list.OrderBy(((double X, double Y) p) => p.X).ToList();
			if (!(string_1 == "Left"))
			{
				if (!(string_1 == "Right"))
				{
					num5 = list.Average(((double X, double Y) p) => p.X);
					num6 = mBjvoOHs4k4;
				}
				else
				{
					(num5, num6) = list[list.Count - 1];
				}
			}
			else
			{
				(num5, num6) = list[0];
			}
			break;
		}
		case "Left":
		{
			double w6ivoquuW29 = list_0.Min(((double X, double Y) pt) => pt.X);
			List<(double, double)> list = list_0.Where(((double X, double Y) p) => Math.Abs(p.X - w6ivoquuW29) < 0.001).ToList();
			if (list.Count == 0)
			{
				List<(double, double)> list3 = list_0.OrderBy(((double X, double Y) p) => p.X).ToList();
				double oObvokiwNjb = list3[0].Item1;
				list = list3.Where(((double X, double Y) p) => Math.Abs(p.X - oObvokiwNjb) < 0.01).ToList();
			}
			list = list.OrderBy(((double X, double Y) p) => p.Y).ToList();
			if (!(string_1 == "Bottom"))
			{
				if (!(string_1 == "Top"))
				{
					num5 = w6ivoquuW29;
					num6 = list.Average(((double X, double Y) p) => p.Y);
				}
				else
				{
					(num5, num6) = list[list.Count - 1];
				}
			}
			else
			{
				(num5, num6) = list[0];
			}
			break;
		}
		case "Right":
		{
			double Lahvogpw8Mj = list_0.Max(((double X, double Y) pt) => pt.X);
			List<(double, double)> list = list_0.Where(((double X, double Y) p) => Math.Abs(p.X - Lahvogpw8Mj) < 0.001).ToList();
			if (list.Count == 0)
			{
				List<(double, double)> list2 = list_0.OrderByDescending(((double X, double Y) p) => p.X).ToList();
				double CbSvoFM09BG = list2[0].Item1;
				list = list2.Where(((double X, double Y) p) => Math.Abs(p.X - CbSvoFM09BG) < 0.01).ToList();
			}
			list = list.OrderBy(((double X, double Y) p) => p.Y).ToList();
			if (!(string_1 == "Bottom"))
			{
				if (!(string_1 == "Top"))
				{
					num5 = Lahvogpw8Mj;
					num6 = list.Average(((double X, double Y) p) => p.Y);
				}
				else
				{
					(num5, num6) = list[list.Count - 1];
				}
			}
			else
			{
				(num5, num6) = list[0];
			}
			break;
		}
		}
		switch (string_0)
		{
		case "Bottom":
			switch (string_1)
			{
			case "Middle":
				num4 = num6 + num2;
				break;
			case "Left":
				num3 = num5 + num;
				num4 = num6 + num2;
				break;
			case "Right":
				num3 = num5 - num;
				num4 = num6 + num2;
				break;
			}
			break;
		case "Top":
			switch (string_1)
			{
			case "Right":
				num3 = num5 - num;
				num4 = num6 - num2;
				break;
			case "Middle":
				num4 = num6 - num2;
				break;
			case "Left":
				num3 = num5 + num;
				num4 = num6 - num2;
				break;
			}
			break;
		case "Left":
			switch (string_1)
			{
			case "Top":
				num3 = num5 + num;
				num4 = num6 - num2;
				break;
			case "Middle":
				num3 = num5 + num;
				break;
			case "Bottom":
				num3 = num5 + num;
				num4 = num6 + num2;
				break;
			}
			break;
		case "Right":
			switch (string_1)
			{
			case "Top":
				num3 = num5 - num;
				num4 = num6 - num2;
				break;
			case "Middle":
				num3 = num5 - num;
				break;
			case "Bottom":
				num3 = num5 - num;
				num4 = num6 + num2;
				break;
			}
			break;
		}
		return (0.0 - num3, 0.0 - num4);
	}

	private static (double, double) E3RmoEeKLM6(string string_0, string string_1, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		if (!(double_0 > 0.0) || !(double_1 > 0.0))
		{
			return (0.0, 0.0);
		}
		double num = double_0 / 2.0;
		double num2 = double_1 / 2.0;
		double item = 0.0;
		double item2 = 0.0;
		switch (string_0)
		{
		case "Bottom":
			switch (string_1)
			{
			case "Middle":
				item2 = double_4 + num2;
				break;
			case "Left":
				item = double_2 + num;
				item2 = double_4 + num2;
				break;
			case "Right":
				item = double_3 - num;
				item2 = double_4 + num2;
				break;
			}
			break;
		case "Top":
			switch (string_1)
			{
			case "Right":
				item = double_3 - num;
				item2 = double_5 - num2;
				break;
			case "Middle":
				item2 = double_5 - num2;
				break;
			case "Left":
				item = double_2 + num;
				item2 = double_5 - num2;
				break;
			}
			break;
		case "Left":
			switch (string_1)
			{
			case "Top":
				item = double_2 + num;
				item2 = double_5 - num2;
				break;
			case "Middle":
				item = double_2 + num;
				break;
			case "Bottom":
				item = double_2 + num;
				item2 = double_4 + num2;
				break;
			}
			break;
		case "Right":
			switch (string_1)
			{
			case "Top":
				item = double_3 - num;
				item2 = double_5 - num2;
				break;
			case "Middle":
				item = double_3 - num;
				break;
			case "Bottom":
				item = double_3 - num;
				item2 = double_4 + num2;
				break;
			}
			break;
		}
		return (item, item2);
	}

	public static ((double, double), (double, double), (double, double)) Pk3mo4oMk5E(string string_0, List<(double, double)> list_0)
	{
		if (list_0 == null || list_0.Count < 3)
		{
			return ((0.0, 0.0), (0.0, 0.0), (0.0, 0.0));
		}
		double num = list_0.Min(((double X, double Y) p) => p.X);
		double num2 = list_0.Max(((double X, double Y) p) => p.X);
		double num3 = list_0.Min(((double X, double Y) p) => p.Y);
		double num4 = list_0.Max(((double X, double Y) p) => p.Y);
		double item = (num + num2) / 2.0;
		double item2 = (num3 + num4) / 2.0;
		return string_0 switch
		{
			"Bottom" => ((num, num3), (item, num3), (num2, num3)), 
			"Top" => ((num, num4), (item, num4), (num2, num4)), 
			"Left" => ((num, num3), (num, item2), (num, num4)), 
			"Right" => ((num2, num3), (num2, item2), (num2, num4)), 
			_ => ((num, num3), (item, num3), (num2, num3)), 
		};
	}

	public static (double, double) pJMmoosj4AV(string string_0, string string_1, List<(double, double)> list_0)
	{
		if (list_0 == null || list_0.Count < 3)
		{
			return (0.0, 0.0);
		}
		((double, double), (double, double), (double, double)) tuple = Pk3mo4oMk5E(string_0, list_0);
		(double, double) tuple2;
		if (!(string_1 == "Left"))
		{
			tuple2 = ((!(string_1 == "Right")) ? tuple.Item2 : tuple.Item3);
		}
		else
		{
			(tuple2, _, _) = tuple;
		}
		var (num, num2) = tuple2;
		return (0.0 - num, 0.0 - num2);
	}

	public static List<(double, double)> BJImokuAE3s(List<(double, double)> list_0, double double_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return new List<(double, double)>();
		}
		if (list_0.Count != 1)
		{
			return J9smoYVF7Eq(z9omoAOlbed(list_0), double_0);
		}
		(double, double) tuple = list_0[0];
		return new List<(double, double)>
		{
			(tuple.Item1 - double_0, tuple.Item2 - double_0),
			(tuple.Item1 + double_0, tuple.Item2 - double_0),
			(tuple.Item1 + double_0, tuple.Item2 + double_0),
			(tuple.Item1 - double_0, tuple.Item2 + double_0)
		};
	}

	private static List<(double, double)> z9omoAOlbed(List<(double, double)> list_0)
	{
		if (list_0.Count > 2)
		{
			List<(double, double)> list = list_0.OrderBy(((double X, double Y) p) => p.X).ThenBy(((double X, double Y) p) => p.Y).ToList();
			List<(double, double)> list2 = new List<(double, double)>();
			foreach (var item in list)
			{
				while (list2.Count >= 2 && yEhmoFBKAnL(list2[list2.Count - 2], list2[list2.Count - 1], item) <= 0.0)
				{
					list2.RemoveAt(list2.Count - 1);
				}
				list2.Add(item);
			}
			int num = list2.Count + 1;
			for (int num2 = list.Count - 2; num2 >= 0; num2--)
			{
				(double, double) tuple = list[num2];
				while (list2.Count >= num && yEhmoFBKAnL(list2[list2.Count - 2], list2[list2.Count - 1], tuple) <= 0.0)
				{
					list2.RemoveAt(list2.Count - 1);
				}
				list2.Add(tuple);
			}
			list2.RemoveAt(list2.Count - 1);
			return list2;
		}
		return new List<(double, double)>(list_0);
	}

	private static double yEhmoFBKAnL((double, double) valueTuple_0, (double, double) valueTuple_1, (double, double) valueTuple_2)
	{
		return (valueTuple_1.Item1 - valueTuple_0.Item1) * (valueTuple_2.Item2 - valueTuple_0.Item2) - (valueTuple_1.Item2 - valueTuple_0.Item2) * (valueTuple_2.Item1 - valueTuple_0.Item1);
	}

	private static List<(double, double)> J9smoYVF7Eq(List<(double, double)> list_0, double double_0)
	{
		if (list_0.Count != 2)
		{
			List<((double, double), (double, double))> list = new List<((double, double), (double, double))>();
			for (int i = 0; i < list_0.Count; i++)
			{
				(double, double) tuple = list_0[i];
				(double, double) tuple2 = list_0[(i + 1) % list_0.Count];
				double num = tuple2.Item1 - tuple.Item1;
				double num2 = tuple2.Item2 - tuple.Item2;
				double num3 = Math.Sqrt(num * num + num2 * num2);
				double num4 = num2 / num3;
				double num5 = (0.0 - num) / num3;
				list.Add(((tuple.Item1 + num4 * double_0, tuple.Item2 + num5 * double_0), (tuple2.Item1 + num4 * double_0, tuple2.Item2 + num5 * double_0)));
			}
			List<(double, double)> list2 = new List<(double, double)>();
			for (int j = 0; j < list.Count; j++)
			{
				((double, double), (double, double)) tuple3 = list[(j - 1 + list.Count) % list.Count];
				((double, double), (double, double)) tuple4 = list[j];
				(double, double) item = DuVmodGNS5n(tuple3.Item1, tuple3.Item2, tuple4.Item1, tuple4.Item2);
				list2.Add(item);
			}
			return list2;
		}
		(double, double) tuple5 = list_0[0];
		(double, double) tuple6 = list_0[1];
		double num6 = tuple6.Item1 - tuple5.Item1;
		double num7 = tuple6.Item2 - tuple5.Item2;
		double num8 = Math.Sqrt(num6 * num6 + num7 * num7);
		double num9 = num6 / num8;
		double num10 = num7 / num8;
		double num11 = 0.0 - num10;
		double num12 = num9;
		return new List<(double, double)>
		{
			(tuple5.Item1 - double_0 * num9 - double_0 * num11, tuple5.Item2 - double_0 * num10 - double_0 * num12),
			(tuple6.Item1 + double_0 * num9 - double_0 * num11, tuple6.Item2 + double_0 * num10 - double_0 * num12),
			(tuple6.Item1 + double_0 * num9 + double_0 * num11, tuple6.Item2 + double_0 * num10 + double_0 * num12),
			(tuple5.Item1 - double_0 * num9 + double_0 * num11, tuple5.Item2 - double_0 * num10 + double_0 * num12)
		};
	}

	private static (double, double) DuVmodGNS5n((double, double) valueTuple_0, (double, double) valueTuple_1, (double, double) valueTuple_2, (double, double) valueTuple_3)
	{
		double num = valueTuple_1.Item2 - valueTuple_0.Item2;
		double num2 = valueTuple_0.Item1 - valueTuple_1.Item1;
		double num3 = num * valueTuple_0.Item1 + num2 * valueTuple_0.Item2;
		double num4 = valueTuple_3.Item2 - valueTuple_2.Item2;
		double num5 = valueTuple_2.Item1 - valueTuple_3.Item1;
		double num6 = num4 * valueTuple_2.Item1 + num5 * valueTuple_2.Item2;
		double num7 = num * num5 - num4 * num2;
		if (Math.Abs(num7) >= 1E-10)
		{
			double item = (num5 * num3 - num2 * num6) / num7;
			double item2 = (num * num6 - num4 * num3) / num7;
			return (item, item2);
		}
		return valueTuple_1;
	}

	public static double FdnmopANhya(List<(double, double)> list_0)
	{
		if (list_0 == null || list_0.Count < 3)
		{
			return 0.0;
		}
		double num = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			(double, double) tuple = list_0[i];
			(double, double) tuple2 = list_0[(i + 1) % list_0.Count];
			num += tuple.Item1 * tuple2.Item2 - tuple2.Item1 * tuple.Item2;
		}
		return Math.Abs(num / 2.0);
	}
}
