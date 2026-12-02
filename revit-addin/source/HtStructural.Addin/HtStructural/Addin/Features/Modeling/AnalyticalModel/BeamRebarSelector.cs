using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public static class BeamRebarSelector
{
	public static List<RebarLayoutOption> tiVNK6bVXrI(double double_0, double double_1, double double_2, BeamRebarConfig beamRebarConfig_0, bool bool_0 = false, double double_3 = 0.0, string string_0 = "", int? nullable_0 = null)
	{
		List<RebarLayoutOption> list = new List<RebarLayoutOption>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		double_0 = Math.Max(150.0, double_0);
		double_1 = Math.Max(150.0, double_1);
		double num = 25.0;
		double num2 = 8.0;
		if (beamRebarConfig_0 != null && beamRebarConfig_0.AvailableStirrupRebars != null && beamRebarConfig_0.AvailableStirrupRebars.Count > 0)
		{
			num2 = beamRebarConfig_0.AvailableStirrupRebars[0];
		}
		double num3 = double_0 - 2.0 * (num + num2);
		if (!(num3 > 40.0))
		{
			num3 = double_0 * 0.65;
		}
		LongitudinalRebarRule longitudinalRebarRule2;
		if (beamRebarConfig_0 != null)
		{
			longitudinalRebarRule2 = beamRebarConfig_0.cuJjSgQwqRd(double_0);
		}
		else if (double_0 >= 200.0)
		{
			longitudinalRebarRule2 = ((double_0 >= 300.0) ? new LongitudinalRebarRule("300~390", 300.0, 390.0, 3, 0, 3) : new LongitudinalRebarRule("200~290", 200.0, 290.0, 2, 1, 2));
		}
		else
		{
			longitudinalRebarRule2 = new LongitudinalRebarRule("150~190", 150.0, 190.0, 2, 0, 0);
		}
		int num4 = Math.Max(2, longitudinalRebarRule2.CS_Count);
		int num5 = Math.Max(0, longitudinalRebarRule2.L1_Count);
		int num6 = Math.Max(0, longitudinalRebarRule2.L2_Count);
		int num7 = num4 + num5;
		int num8 = num6;
		List<int> list2 = new List<int>();
		if (beamRebarConfig_0 == null || beamRebarConfig_0.AvailableLongRebars == null || beamRebarConfig_0.AvailableLongRebars.Count <= 0)
		{
			list2.AddRange(new int[5] { 16, 18, 20, 22, 25 });
		}
		else
		{
			list2.AddRange(beamRebarConfig_0.AvailableLongRebars);
		}
		if (nullable_0.HasValue && !list2.Contains(nullable_0.Value))
		{
			list2.Add(nullable_0.Value);
		}
		int[] array = (from x in list2.Distinct()
			orderby x
			select x).ToArray();
		double num9 = Math.Max(double_2 * 0.92, (double_2 <= 0.0) ? 3.5 : (double_2 * 0.95));
		double num10 = Math.Max(double_2 * 1.7, 35.0);
		int[] array2 = array;
		foreach (int num12 in array2)
		{
			double num13 = Math.Max(25.0, num12);
			double num14 = Math.PI * (double)num12 * (double)num12 / 400.0;
			int num15 = num4;
			double num16 = (double)num15 * num14;
			if (!(num16 < num9) && num16 <= num10)
			{
				double num17 = ((num15 <= 1) ? 100.0 : ((num3 - (double)(num15 * num12)) / (double)(num15 - 1)));
				if (num17 >= 18.0)
				{
					string text = $"{num15}d{num12}";
					if (!hashSet.Contains(text))
					{
						hashSet.Add(text);
						double num18 = ((double_2 <= 0.0) ? 0.85 : Math.Round(double_2 / num16, 2));
						string value = ((num18 > 1.0) ? "THIẾU" : "ĐẠT");
						bool flag;
						string displayText = ((!(flag = num17 < num13)) ? $"{num15}d{num12} ({num16:F2} cm²) - 1 lớp [CS: {num15}d{num12} | t={num17:F0}mm] - D/C={num18:F2} ({value})" : $"[!] {num15}d{num12} ({num16:F2} cm²) - 1 lớp [CS: {num15}d{num12} | Hẹp t={num17:F0}mm] - D/C={num18:F2}");
						list.Add(new RebarLayoutOption
						{
							DisplayText = displayText,
							RebarPattern = text,
							Area = Math.Round(num16, 2),
							IsLayer2 = false,
							IsSpacingWarning = flag,
							WarningMessage = ((!flag) ? string.Empty : $"Khoang ho {num17:F0}mm < {num13:F0}mm"),
							DcRatio = num18,
							CsCount = num15,
							CsDiam = num12,
							L1Count = 0,
							L1Diam = 0,
							L2Count = 0,
							L2Diam = 0
						});
					}
				}
			}
			for (int num19 = 1; num19 <= num5; num19++)
			{
				int num20 = num15 + num19;
				if (num20 > num7)
				{
					continue;
				}
				int[] array3 = array;
				foreach (int num22 in array3)
				{
					if (Math.Abs(num12 - num22) > 6)
					{
						continue;
					}
					double num23 = Math.PI * (double)num22 * (double)num22 / 400.0;
					double num24 = (double)num15 * num14 + (double)num19 * num23;
					if (num24 < num9 || num24 > num10)
					{
						continue;
					}
					double num25 = num15 * num12 + num19 * num22;
					double num26 = (num3 - num25) / (double)(num20 - 1);
					if (!(num26 < 18.0))
					{
						string text2 = ((num12 != num22) ? $"{num15}d{num12}+{num19}d{num22}" : $"{num20}d{num12}");
						if (!hashSet.Contains(text2))
						{
							hashSet.Add(text2);
							double num27 = ((double_2 <= 0.0) ? 0.85 : Math.Round(double_2 / num24, 2));
							string value2 = ((num27 > 1.0) ? "THIẾU" : "ĐẠT");
							bool flag2;
							string displayText2 = ((!(flag2 = num26 < num13)) ? $"{text2} ({num24:F2} cm²) - 1 lớp [CS: {num15}d{num12} + L1: {num19}d{num22}] - D/C={num27:F2} ({value2})" : $"[!] {text2} ({num24:F2} cm²) - 1 lớp [CS: {num15}d{num12} + L1: {num19}d{num22} | Hẹp t={num26:F0}mm] - D/C={num27:F2}");
							list.Add(new RebarLayoutOption
							{
								DisplayText = displayText2,
								RebarPattern = text2,
								Area = Math.Round(num24, 2),
								IsLayer2 = false,
								IsSpacingWarning = flag2,
								WarningMessage = ((!flag2) ? string.Empty : $"Khoang ho {num26:F0}mm < {num13:F0}mm"),
								DcRatio = num27,
								CsCount = num15,
								CsDiam = num12,
								L1Count = num19,
								L1Diam = num22,
								L2Count = 0,
								L2Diam = 0
							});
						}
					}
				}
			}
		}
		if (num8 > 0)
		{
			array2 = array;
			foreach (int NCjG0k3l7xJ in array2)
			{
				double num28 = Math.PI * (double)NCjG0k3l7xJ * (double)NCjG0k3l7xJ / 400.0;
				int num29 = num4;
				for (int num30 = 0; num30 <= num5; num30++)
				{
					int num31 = num29 + num30;
					if (num31 > num7)
					{
						continue;
					}
					foreach (int item in (num30 <= 0) ? new List<int> { 0 } : (from x in array
						where Math.Abs(NCjG0k3l7xJ - x) <= 6
						orderby Math.Abs(x - NCjG0k3l7xJ)
						select x).ToList())
					{
						double num32 = (double)num29 * num28 + ((num30 <= 0) ? 0.0 : ((double)num30 * Math.PI * (double)item * (double)item / 400.0));
						if (!(((num31 <= 1) ? 100.0 : ((num3 - (double)(num29 * NCjG0k3l7xJ + num30 * item)) / (double)(num31 - 1))) >= 18.0))
						{
							continue;
						}
						int num33 = Math.Min(num8, num31);
						for (int num34 = 1; num34 <= num33; num34++)
						{
							int[] array3 = array;
							foreach (int num35 in array3)
							{
								if (Math.Abs(NCjG0k3l7xJ - num35) > 6)
								{
									continue;
								}
								double num36 = Math.PI * (double)num35 * (double)num35 / 400.0;
								double num37 = num32 + (double)num34 * num36;
								if (!(num37 < num9) && !(num37 > num10))
								{
									string text3;
									if (num30 != 0)
									{
										text3 = ((NCjG0k3l7xJ != item) ? $"{num29}d{NCjG0k3l7xJ}+{num30}d{item}+{num34}d{num35}" : $"{num31}d{NCjG0k3l7xJ}+{num34}d{num35}");
									}
									else
									{
										text3 = $"{num29}d{NCjG0k3l7xJ}+{num34}d{num35}";
									}
									if (!hashSet.Contains(text3))
									{
										hashSet.Add(text3);
										double num38 = ((double_2 <= 0.0) ? 0.85 : Math.Round(double_2 / num37, 2));
										string value3 = ((num38 > 1.0) ? "THIẾU" : "ĐẠT");
										string value4 = ((num30 == 0) ? $"CS: {num29}d{NCjG0k3l7xJ} / L2: {num34}d{num35}" : $"CS: {num29}d{NCjG0k3l7xJ} / L1: {num30}d{item} / L2: {num34}d{num35}");
										string displayText3 = $"{text3} ({num37:F2} cm²) | {value4} - D/C={num38:F2} ({value3})";
										list.Add(new RebarLayoutOption
										{
											DisplayText = displayText3,
											RebarPattern = text3,
											Area = Math.Round(num37, 2),
											IsLayer2 = true,
											IsLayer3 = false,
											IsSpacingWarning = false,
											WarningMessage = string.Empty,
											DcRatio = num38,
											CsCount = num29,
											CsDiam = NCjG0k3l7xJ,
											L1Count = num30,
											L1Diam = ((num30 > 0) ? item : 0),
											L2Count = num34,
											L2Diam = num35,
											L3Count = 0,
											L3Diam = 0
										});
									}
								}
							}
						}
					}
				}
			}
		}
		int num39;
		if (longitudinalRebarRule2.L3_Count > 0)
		{
			num39 = longitudinalRebarRule2.L3_Count;
		}
		else
		{
			num39 = ((num8 <= 0) ? 2 : num8);
		}
		if (!(double_0 >= 150.0))
		{
			num39 = 1;
		}
		if (num39 > 0 && num8 > 0)
		{
			array2 = array;
			foreach (int JWkG0p0mpnw in array2)
			{
				double num40 = Math.PI * (double)JWkG0p0mpnw * (double)JWkG0p0mpnw / 400.0;
				int num41 = num4;
				for (int num42 = 0; num42 <= num5; num42++)
				{
					int num43 = num41 + num42;
					if (num43 > num7)
					{
						continue;
					}
					foreach (int item2 in (num42 <= 0) ? new List<int> { 0 } : (from x in array
						where Math.Abs(JWkG0p0mpnw - x) <= 6
						orderby Math.Abs(x - JWkG0p0mpnw)
						select x).ToList())
					{
						double num44 = (double)num41 * num40 + ((num42 <= 0) ? 0.0 : ((double)num42 * Math.PI * (double)item2 * (double)item2 / 400.0));
						if (!(((num43 <= 1) ? 100.0 : ((num3 - (double)(num41 * JWkG0p0mpnw + num42 * item2)) / (double)(num43 - 1))) >= 18.0))
						{
							continue;
						}
						int num45 = Math.Min(num8, num43);
						for (int num46 = 1; num46 <= num45; num46++)
						{
							int[] array3 = array;
							foreach (int num47 in array3)
							{
								if (Math.Abs(JWkG0p0mpnw - num47) > 6)
								{
									continue;
								}
								double num48 = num44 + (double)num46 * Math.PI * (double)num47 * (double)num47 / 400.0;
								int num49 = Math.Min(num39, num46);
								for (int num50 = 1; num50 <= num49; num50++)
								{
									int[] array4 = array;
									foreach (int num52 in array4)
									{
										if (Math.Abs(num47 - num52) > 6)
										{
											continue;
										}
										double num53 = num48 + (double)num50 * Math.PI * (double)num52 * (double)num52 / 400.0;
										if (!(num53 < num9) && !(num53 > num10))
										{
											string text4;
											if (num42 != 0)
											{
												text4 = ((JWkG0p0mpnw != item2) ? $"{num41}d{JWkG0p0mpnw}+{num42}d{item2}+{num46}d{num47}+{num50}d{num52}" : $"{num43}d{JWkG0p0mpnw}+{num46}d{num47}+{num50}d{num52}");
											}
											else
											{
												text4 = $"{num41}d{JWkG0p0mpnw}+{num46}d{num47}+{num50}d{num52}";
											}
											if (!hashSet.Contains(text4))
											{
												hashSet.Add(text4);
												double num54 = ((double_2 <= 0.0) ? 0.85 : Math.Round(double_2 / num53, 2));
												string value5 = ((num54 > 1.0) ? "THIẾU" : "ĐẠT");
												string displayText4 = $"{text4} ({num53:F2} cm²) - 3 lớp | L3: {num50}d{num52} - D/C={num54:F2} ({value5})";
												list.Add(new RebarLayoutOption
												{
													DisplayText = displayText4,
													RebarPattern = text4,
													Area = Math.Round(num53, 2),
													IsLayer2 = true,
													IsLayer3 = true,
													IsSpacingWarning = false,
													WarningMessage = string.Empty,
													DcRatio = num54,
													CsCount = num41,
													CsDiam = JWkG0p0mpnw,
													L1Count = num42,
													L1Diam = ((num42 > 0) ? item2 : 0),
													L2Count = num46,
													L2Diam = num47,
													L3Count = num50,
													L3Diam = num52
												});
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		List<RebarLayoutOption> list3 = (from x in list
			orderby (nullable_0.HasValue && x.CsDiam != nullable_0.Value) ? 1 : 0, x.IsSpacingWarning ? 1 : 0, (!(x.DcRatio <= 1.0)) ? 1 : 0, Math.Abs(x.DcRatio - 0.9), x.CsCount + x.L1Count + x.L2Count + x.L3Count
			select x).Take(20).ToList();
		if (!string.IsNullOrWhiteSpace(string_0) && !list3.Any((RebarLayoutOption x) => x.RebarPattern.Equals(string_0, StringComparison.OrdinalIgnoreCase)))
		{
			list3.Insert(0, new RebarLayoutOption
			{
				DisplayText = "[Hiện tại] " + string_0,
				RebarPattern = string_0,
				Area = 0.0,
				IsLayer2 = string_0.Contains("+"),
				IsSpacingWarning = false,
				DcRatio = 0.9
			});
		}
		return list3;
	}

	public static List<RebarLayoutOption> wm5NKrGMKHB(double double_0, double double_1, double double_2, double double_3 = 25.0, double double_4 = 8.0, string string_0 = "", List<int> list_0 = null)
	{
		BeamRebarConfig ejAkJLjSO6ud8Afp6Q9s_ = new BeamRebarConfig
		{
			AvailableLongRebars = (list_0 ?? new List<int> { 16, 18, 20, 22, 25 }),
			AvailableStirrupRebars = new List<int> { (int)double_4 }
		};
		return tiVNK6bVXrI(double_0, double_1, double_2, ejAkJLjSO6ud8Afp6Q9s_, bool_0: false, 0.0, string_0);
	}
}
