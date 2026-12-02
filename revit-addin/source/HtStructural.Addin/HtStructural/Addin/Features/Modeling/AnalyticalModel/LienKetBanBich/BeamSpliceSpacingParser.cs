using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

public static class BeamSpliceSpacingParser
{
	public static List<double> I39xRGLFQCs(string string_0)
	{
		List<double> list = new List<double>();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string[] array = string_0.Replace(';', ' ').Replace(',', ' ').Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				if (text.Contains("*"))
				{
					string[] array2 = text.Split('*');
					if (array2.Length == 2 && int.TryParse(array2[0].Trim(), out var result) && double.TryParse(array2[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
					{
						for (int j = 0; j < Math.Min(result, 50); j++)
						{
							list.Add(result2);
						}
						continue;
					}
				}
				if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
				{
					list.Add(result3);
				}
			}
			return list;
		}
		return list;
	}

	public static List<double> dIixRhgjomo(double double_0, double double_1, string string_0, string string_1, string string_2)
	{
		List<double> list = new List<double>();
		if (double_0 > 0.0)
		{
			double d = Math.Atan(Math.Abs(double_1) / 100.0);
			double num = double_0 / Math.Cos(d);
			double num2 = num / 2.0;
			double num3 = (0.0 - num) / 2.0;
			List<double> list2 = I39xRGLFQCs(string_0);
			double num4 = num2;
			foreach (double item2 in list2)
			{
				if (item2 <= 0.0)
				{
					if (item2 < 0.0)
					{
						double num5 = num2 + item2;
						list.Add(num5);
						if (num5 < num4)
						{
							num4 = num5;
						}
					}
				}
				else
				{
					list.Add(num2 + item2);
				}
			}
			List<double> list3 = I39xRGLFQCs(string_2);
			double num6 = num3;
			foreach (double item3 in list3)
			{
				if (item3 >= 0.0)
				{
					if (item3 > 0.0)
					{
						double item = num3 - item3;
						list.Add(item);
					}
					continue;
				}
				double num7 = num3 - item3;
				list.Add(num7);
				if (num7 > num6)
				{
					num6 = num7;
				}
			}
			List<double> list4 = I39xRGLFQCs(string_1);
			if (list4.Count > 0)
			{
				double num8 = num4;
				foreach (double item4 in list4)
				{
					double num9 = Math.Abs(item4);
					if (num9 > 0.0)
					{
						num8 -= num9;
						if (num8 > num6 + 10.0)
						{
							list.Add(num8);
						}
					}
				}
			}
			if (list.Count == 0)
			{
				list.Add(num2 + 50.0);
				list.Add(num2 - 70.0);
				list.Add(num3 + 70.0);
			}
			return (from z in list
				group z by Math.Round(z, 1) into g
				select g.First() into z
				orderby z descending
				select z).ToList();
		}
		return list;
	}
}
