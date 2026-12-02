using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class BeamRebarArranger
{
	public struct ihEFFOBcapKuAA1X8AH8
	{
		public int wIcBcKCwBUx;

		public int Diameter;

		public int Spacing;

		private static object iWflJIIJwHCNurp5tReC;

		public override string ToString()
		{
			return $"{wIcBcKCwBUx}d{Diameter}a{Spacing}";
		}

		internal static bool kUpOXQIJQkwDDa7Ge5QA()
		{
			return iWflJIIJwHCNurp5tReC == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public BeamRebarConfig KGFBcogky0b;

		public int? AN0BckSYdiu;

		public double kQABcAtQ7H7;

		public List<int> eWrBcFk5J7n;

		public LongitudinalRebarRule yuEBcYMmhI7;

		public double xTBBcdvNk8p;

		private static _003C_003Ec__DisplayClass0_0 YYYI5YIJ2vdMN7opf8OQ;

		internal string nLhBcEoLnPK(List<int> diams)
		{
			foreach (int item in eWrBcFk5J7n)
			{
				foreach (int diam in diams)
				{
					if (AN0BckSYdiu.HasValue && diam != AN0BckSYdiu.Value)
					{
						continue;
					}
					double num = (double)item * egljwSgV3Le(diam);
					if (num < kQABcAtQ7H7)
					{
						if (yuEBcYMmhI7.L1_Count > 0)
						{
							foreach (int item2 in MvUBc4OjrfA(yuEBcYMmhI7.L1_Count, diam))
							{
								if (!(num + (double)yuEBcYMmhI7.L1_Count * egljwSgV3Le(item2) < kQABcAtQ7H7))
								{
									return $"{item}d{diam}+{yuEBcYMmhI7.L1_Count}d{item2}";
								}
							}
						}
						if (yuEBcYMmhI7.L2_Count <= 0)
						{
							continue;
						}
						foreach (int item3 in (yuEBcYMmhI7.L1_Count <= 0) ? new List<int> { diam } : MvUBc4OjrfA(yuEBcYMmhI7.L1_Count, diam))
						{
							double num2 = num + ((yuEBcYMmhI7.L1_Count <= 0) ? 0.0 : ((double)yuEBcYMmhI7.L1_Count * egljwSgV3Le(item3)));
							foreach (int item4 in MvUBc4OjrfA(yuEBcYMmhI7.L2_Count, item3))
							{
								double num3 = num2 + (double)yuEBcYMmhI7.L2_Count * egljwSgV3Le(item4);
								if (num3 < kQABcAtQ7H7)
								{
									int num4;
									if (yuEBcYMmhI7.L3_Count > 0)
									{
										num4 = yuEBcYMmhI7.L3_Count;
									}
									else
									{
										num4 = ((yuEBcYMmhI7.L2_Count <= 0) ? 2 : yuEBcYMmhI7.L2_Count);
									}
									if (!(xTBBcdvNk8p >= 150.0))
									{
										num4 = 1;
									}
									foreach (int item5 in MvUBc4OjrfA(num4, item4))
									{
										if (!(num3 + (double)num4 * egljwSgV3Le(item5) < kQABcAtQ7H7))
										{
											string text = $"{item}d{diam}";
											if (yuEBcYMmhI7.L1_Count > 0)
											{
												text += $"+{yuEBcYMmhI7.L1_Count}d{item3}";
											}
											if (yuEBcYMmhI7.L2_Count > 0)
											{
												text += $"+{yuEBcYMmhI7.L2_Count}d{item4}";
											}
											return text + $"+{num4}d{item5}";
										}
									}
									continue;
								}
								string text2 = $"{item}d{diam}";
								if (yuEBcYMmhI7.L1_Count > 0)
								{
									text2 += $"+{yuEBcYMmhI7.L1_Count}d{item3}";
								}
								return text2 + $"+{yuEBcYMmhI7.L2_Count}d{item4}";
							}
						}
						continue;
					}
					return $"{item}d{diam}";
				}
			}
			return null;
			List<int> MvUBc4OjrfA(int count, int dRef)
			{
				if (count == 0 || diams.Count == 0)
				{
					return new List<int> { dRef };
				}
				bool num5 = KGFBcogky0b.AllowBiggerAddRebar || AN0BckSYdiu.HasValue || kQABcAtQ7H7 > 8.0;
				int LNyBTnU1KjC = Math.Max(KGFBcogky0b.MaxDiameterDiffBetweenLayers, 6);
				if (num5)
				{
					return (from x in diams
						where Math.Abs(dRef - x) <= LNyBTnU1KjC
						orderby x
						select x).ToList();
				}
				return (from x in diams
					where x <= dRef && Math.Abs(dRef - x) <= KGFBcogky0b.MaxDiameterDiffBetweenLayers
					orderby x
					select x).ToList();
			}
		}

		internal static bool K0bXrYIJf1wueEN5JRAY()
		{
			return YYYI5YIJ2vdMN7opf8OQ == null;
		}
	}

	private static object IUjq7x6SJK2nr9gwg8cx;

	public static string TKhjwy4WyQH(double double_0, double double_1, BeamRebarConfig beamRebarConfig_0, int? nullable_0 = null)
	{
		_003C_003Ec__DisplayClass0_0 obj = new _003C_003Ec__DisplayClass0_0();
		obj.KGFBcogky0b = beamRebarConfig_0;
		obj.AN0BckSYdiu = nullable_0;
		obj.kQABcAtQ7H7 = double_1;
		obj.xTBBcdvNk8p = double_0;
		obj.yuEBcYMmhI7 = obj.KGFBcogky0b.cuJjSgQwqRd(obj.xTBBcdvNk8p);
		if (!(obj.xTBBcdvNk8p >= 150.0))
		{
			obj.yuEBcYMmhI7 = new LongitudinalRebarRule("< 150", 0.0, 149.9, 1, 0, 1, 1);
		}
		List<int> list = ((obj.KGFBcogky0b.AvailableLongRebars != null && obj.KGFBcogky0b.AvailableLongRebars.Any()) ? obj.KGFBcogky0b.AvailableLongRebars.OrderBy((int x) => x).ToList() : new List<int> { 12, 14, 16, 18, 20, 22, 25, 28, 32 });
		if (obj.AN0BckSYdiu.HasValue && !list.Contains(obj.AN0BckSYdiu.Value))
		{
			list.Add(obj.AN0BckSYdiu.Value);
		}
		list = list.OrderBy((int x) => x).ToList();
		obj.eWrBcFk5J7n = obj.yuEBcYMmhI7.KkJjSDUpADn();
		int value = ((obj.eWrBcFk5J7n.FirstOrDefault() <= 0) ? 2 : obj.eWrBcFk5J7n[0]);
		if (obj.kQABcAtQ7H7 > 0.0)
		{
			string text = obj.nLhBcEoLnPK(list);
			if (string.IsNullOrEmpty(text))
			{
				int num = list.Last();
				int value2 = ((!obj.AN0BckSYdiu.HasValue) ? num : obj.AN0BckSYdiu.Value);
				int value3 = obj.eWrBcFk5J7n.Last();
				string text2 = $"{value3}d{value2}";
				if (obj.yuEBcYMmhI7.L1_Count > 0)
				{
					text2 += $"+{obj.yuEBcYMmhI7.L1_Count}d{num}";
				}
				if (obj.yuEBcYMmhI7.L2_Count > 0)
				{
					text2 += $"+{obj.yuEBcYMmhI7.L2_Count}d{num}";
				}
				int value4;
				if (obj.yuEBcYMmhI7.L3_Count > 0)
				{
					value4 = obj.yuEBcYMmhI7.L3_Count;
				}
				else
				{
					value4 = ((obj.yuEBcYMmhI7.L2_Count <= 0) ? 2 : obj.yuEBcYMmhI7.L2_Count);
				}
				if (!(obj.xTBBcdvNk8p >= 150.0))
				{
					value4 = 1;
				}
				return text2 + $"+{value4}d{num}";
			}
			return text;
		}
		int num2 = ((!obj.AN0BckSYdiu.HasValue) ? list.FirstOrDefault() : obj.AN0BckSYdiu.Value);
		if (num2 == 0)
		{
			num2 = 16;
		}
		return $"{value}d{num2}";
	}

	private static double egljwSgV3Le(int int_0)
	{
		return Math.PI * (double)int_0 * (double)int_0 / 4.0 / 100.0;
	}

	public static ihEFFOBcapKuAA1X8AH8 u5bjwWiO0qa(double double_0, double double_1, double double_2, BeamRebarConfig beamRebarConfig_0, string string_0 = "Mid")
	{
		double_2 = Math.Abs(double_2);
		StirrupRebarRule stirrupRebarRule = beamRebarConfig_0.aNQjSam2LHB(double_0);
		List<int> list = stirrupRebarRule.QCsjS0illHf();
		if (list.Count == 0)
		{
			list = new List<int> { 2 };
		}
		List<int> list2 = stirrupRebarRule.yZ8jS2ve78D();
		if (list2 == null || list2.Count == 0)
		{
			list2 = ((beamRebarConfig_0.AvailableStirrupRebars != null && beamRebarConfig_0.AvailableStirrupRebars.Any()) ? beamRebarConfig_0.AvailableStirrupRebars.OrderBy((int x) => x).ToList() : new List<int> { 8, 10 });
		}
		bool flag;
		List<int> list3 = ((flag = string_0 == "Start" || string_0 == "End") ? stirrupRebarRule.Xq9jSfwXiGF() : stirrupRebarRule.PxnjSIy92iC());
		if (list3 == null || list3.Count == 0)
		{
			list3 = ((!flag) ? new List<int> { 200, 150 } : new List<int> { 150, 120, 100 });
		}
		list3 = list3.OrderByDescending((int s) => s).ToList();
		double num = ((beamRebarConfig_0.StirrupRsw <= 0.0) ? 170.0 : beamRebarConfig_0.StirrupRsw);
		double num2 = Math.Max(10.0, double_1 - 45.0);
		double num3 = double_2 * 0.5 * 1000.0;
		int wIcBcKCwBUx = list[0];
		int num4 = list2.FirstOrDefault();
		if (num4 == 0)
		{
			num4 = 8;
		}
		int num5 = list3.LastOrDefault();
		if (num5 == 0)
		{
			num5 = 100;
		}
		bool flag2 = false;
		foreach (int item in list)
		{
			foreach (int item2 in list2)
			{
				foreach (int item3 in list3)
				{
					if (item3 > 0)
					{
						double num6 = (double)item * Math.PI * (double)item2 * (double)item2 / 4.0;
						double num7 = num * num6 / (double)item3;
						if (!(0.75 * num7 * num2 < num3))
						{
							wIcBcKCwBUx = item;
							num4 = item2;
							num5 = item3;
							flag2 = true;
							break;
						}
					}
				}
				if (flag2)
				{
					break;
				}
			}
			if (flag2)
			{
				break;
			}
		}
		if (!flag2)
		{
			wIcBcKCwBUx = list.Last();
			num4 = list2.Last();
			num5 = list3.Last();
		}
		return new ihEFFOBcapKuAA1X8AH8
		{
			wIcBcKCwBUx = wIcBcKCwBUx,
			Diameter = num4,
			Spacing = num5
		};
	}

	public static (bool, string) SL7jw80Zxk6(int int_0, int int_1, double double_0, double double_1)
	{
		if (int_0 > 1)
		{
			double num = (double_0 - 2.0 * double_1 - (double)int_0 * (double)int_1) / (double)(int_0 - 1);
			double num2 = Math.Max(25.0, int_1);
			if (num >= num2)
			{
				return (true, $"Khoang ho = {num:F0} mm >= {num2:F0} mm. OK.");
			}
			return (false, $"Khoang ho = {num:F0} mm < min {num2:F0} mm. Can mo rong tiet dien hoac giam duong kinh/so thanh.");
		}
		return (true, "1 thanh thep, khong can kiem tra khoang ho.");
	}

	internal static bool zXf6iA6SDe4G7L2XYHxH()
	{
		return IUjq7x6SJK2nr9gwg8cx == null;
	}
}
