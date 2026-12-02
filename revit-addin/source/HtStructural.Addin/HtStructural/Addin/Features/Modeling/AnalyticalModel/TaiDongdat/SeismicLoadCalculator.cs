using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

internal class SeismicLoadCalculator
{
	private class utumoYbUKVx2N8y1xDRr
	{
		[CompilerGenerated]
		private int AWIbUEaACn2;

		[CompilerGenerated]
		private double z5XbU4Ojky1;

		[CompilerGenerated]
		private double RkdbUoNECYM;

		[CompilerGenerated]
		private double N9WbUkkrUus;

		internal static object bnsYfXfafpGBjWBO43PE;

		public int ModeId
		{
			[CompilerGenerated]
			get
			{
				return AWIbUEaACn2;
			}
			[CompilerGenerated]
			set
			{
				AWIbUEaACn2 = value;
			}
		}

		public double Period
		{
			[CompilerGenerated]
			get
			{
				return z5XbU4Ojky1;
			}
			[CompilerGenerated]
			set
			{
				z5XbU4Ojky1 = value;
			}
		}

		public double MassRatio
		{
			[CompilerGenerated]
			get
			{
				return RkdbUoNECYM;
			}
			[CompilerGenerated]
			set
			{
				RkdbUoNECYM = value;
			}
		}

		public double CumulativeMassRatio
		{
			[CompilerGenerated]
			get
			{
				return N9WbUkkrUus;
			}
			[CompilerGenerated]
			set
			{
				N9WbUkkrUus = value;
			}
		}

		internal static bool v7lEwMfaIT5E6fJ7puki()
		{
			return bnsYfXfafpGBjWBO43PE == null;
		}
	}

	public const double G = 9.81;

	internal static object gtvuGE6isBWdupiGN2LD;

	public static double Eta(double dampingPercent)
	{
		double val = Math.Sqrt(10.0 / (5.0 + dampingPercent));
		return Math.Max(0.55, val);
	}

	public static double Se(double T, double ag_ms2, SeismicGroundType g, double eta)
	{
		double s = g.S;
		double tB = g.TB;
		double tC = g.TC;
		double tD = g.TD;
		if (!(T >= 0.0))
		{
			T = 0.0;
		}
		if (T > tB)
		{
			if (T > tC)
			{
				if (T > tD)
				{
					return ag_ms2 * s * eta * 2.5 * (tC * tD / (T * T));
				}
				return ag_ms2 * s * eta * 2.5 * (tC / T);
			}
			return ag_ms2 * s * eta * 2.5;
		}
		return ag_ms2 * s * (1.0 + T / tB * (eta * 2.5 - 1.0));
	}

	public static double Sd(double T, double ag_ms2, SeismicGroundType g, double q, double beta)
	{
		double s = g.S;
		double tB = g.TB;
		double tC = g.TC;
		double tD = g.TD;
		if (!(T >= 0.0))
		{
			T = 0.0;
		}
		double val = beta * ag_ms2;
		if (T > tB)
		{
			if (T > tC)
			{
				if (T > tD)
				{
					return Math.Max(ag_ms2 * s * 2.5 / q * (tC * tD / (T * T)), val);
				}
				return Math.Max(ag_ms2 * s * 2.5 / q * (tC / T), val);
			}
			return ag_ms2 * s * 2.5 / q;
		}
		return ag_ms2 * s * (2.0 / 3.0 + T / tB * (2.5 / q - 2.0 / 3.0));
	}

	public List<SpectrumPoint> zNtxMeIusWa(SeismicDesignParameters seismicDesignParameters_0, double double_0 = 4.0, double double_1 = 0.02)
	{
		List<SpectrumPoint> list = new List<SpectrumPoint>();
		if (seismicDesignParameters_0?.Ground != null)
		{
			double ag_ms = seismicDesignParameters_0.Ag * 9.81;
			double eta = Eta(seismicDesignParameters_0.DampingPercent);
			SortedSet<double> sortedSet = new SortedSet<double>();
			for (double num = 0.0; num <= double_0 + 1E-09; num += double_1)
			{
				sortedSet.Add(Math.Round(num, 4));
			}
			sortedSet.Add(seismicDesignParameters_0.Ground.TB);
			sortedSet.Add(seismicDesignParameters_0.Ground.TC);
			sortedSet.Add(seismicDesignParameters_0.Ground.TD);
			if (!(seismicDesignParameters_0.T1X <= 0.0) && seismicDesignParameters_0.T1X <= double_0)
			{
				sortedSet.Add(Math.Round(seismicDesignParameters_0.T1X, 4));
			}
			if (!(seismicDesignParameters_0.T1Y <= 0.0) && seismicDesignParameters_0.T1Y <= double_0)
			{
				sortedSet.Add(Math.Round(seismicDesignParameters_0.T1Y, 4));
			}
			{
				foreach (double item in sortedSet)
				{
					list.Add(new SpectrumPoint
					{
						T = item,
						Se = Se(item, ag_ms, seismicDesignParameters_0.Ground, eta),
						Sd = Sd(item, ag_ms, seismicDesignParameters_0.Ground, seismicDesignParameters_0.Q, seismicDesignParameters_0.Beta)
					});
				}
				return list;
			}
		}
		return list;
	}

	public static double rNHxMloRhBQ(double double_0, double double_1)
	{
		return double_0 * Math.Pow(Math.Max(double_1, 0.0), 0.75);
	}

	public static double zobxMMfjmd6(double double_0, double double_1, int int_0)
	{
		if (double_0 > 2.0 * double_1 || int_0 <= 2)
		{
			return 1.0;
		}
		return 0.85;
	}

	public static string ifCxM9tRHPv(double double_0)
	{
		if (double_0 >= 0.04)
		{
			if (double_0 >= 0.08)
			{
				return "Động đất mạnh (a_g ≥ 0,08g) — thiết kế kháng chấn đầy đủ";
			}
			return "Động đất yếu (0,04g ≤ a_g < 0,08g) — được phép áp dụng quy định đơn giản hóa";
		}
		return "Động đất rất yếu (a_g < 0,04g) — không cần thiết kế kháng chấn";
	}

	public EquivalentLateralForceResult ms4xMx0RTqh(SeismicDesignParameters seismicDesignParameters_0, List<SeismicStoryItem> list_0, string string_0, double double_0)
	{
		EquivalentLateralForceResult equivalentLateralForceResult2 = new EquivalentLateralForceResult
		{
			Direction = string_0,
			T1 = double_0
		};
		if (seismicDesignParameters_0?.Ground == null || list_0 == null || list_0.Count == 0)
		{
			return equivalentLateralForceResult2;
		}
		double ag_ms = seismicDesignParameters_0.Ag * 9.81;
		double num = Sd(double_0, ag_ms, seismicDesignParameters_0.Ground, seismicDesignParameters_0.Q, seismicDesignParameters_0.Beta);
		double num2 = list_0.Sum((SeismicStoryItem s) => s.Mass);
		double num3 = zobxMMfjmd6(double_0, seismicDesignParameters_0.Ground.TC, list_0.Count);
		double num4 = num * num2 * num3;
		equivalentLateralForceResult2.SdT1 = num;
		equivalentLateralForceResult2.SdT1_g = num / 9.81;
		equivalentLateralForceResult2.TotalMass = num2;
		equivalentLateralForceResult2.Lambda = num3;
		equivalentLateralForceResult2.Fb = num4;
		double num5 = (equivalentLateralForceResult2.SumZM = list_0.Sum((SeismicStoryItem s) => s.Elevation * s.Mass));
		foreach (SeismicStoryItem item in list_0.OrderBy((SeismicStoryItem s) => s.Elevation).ToList())
		{
			double num7 = item.Elevation * item.Mass;
			double num8 = ((num5 <= 0.0) ? 0.0 : (num4 * num7 / num5));
			double num9 = ((!(string_0 == "X")) ? item.Lx : item.Ly);
			double num10 = seismicDesignParameters_0.TorsionEccRatio * num9;
			equivalentLateralForceResult2.Stories.Add(new SrssStoryResult
			{
				StoryName = item.StoryName,
				Z = item.Elevation,
				H = item.StoryHeight,
				Mass = item.Mass,
				ZM = num7,
				Fi = num8,
				Li = num9,
				Eai = num10,
				Mai = num8 * num10
			});
		}
		double num11 = 0.0;
		for (int num12 = equivalentLateralForceResult2.Stories.Count - 1; num12 >= 0; num12--)
		{
			num11 += equivalentLateralForceResult2.Stories[num12].Fi;
			equivalentLateralForceResult2.Stories[num12].Vi = num11;
		}
		return equivalentLateralForceResult2;
	}

	public ModalResponseSpectrumResult hllxMmQmBvx(SeismicDesignParameters seismicDesignParameters_0, List<SeismicStoryItem> list_0, List<ModalModeItem>? modalModes, Dictionary<(string, int), (double, double)>? modalDisplacements = null)
	{
		ModalResponseSpectrumResult modalResponseSpectrumResult = new ModalResponseSpectrumResult();
		if (seismicDesignParameters_0?.Ground == null || list_0 == null || list_0.Count == 0)
		{
			return modalResponseSpectrumResult;
		}
		double double_ = seismicDesignParameters_0.Ag * 9.81;
		List<SeismicStoryItem> list = list_0.OrderByDescending((SeismicStoryItem s) => s.Elevation).ToList();
		double num = list.First().Elevation;
		if (!(num > 0.0))
		{
			num = 1.0;
		}
		List<utumoYbUKVx2N8y1xDRr> list2 = F9CxMNP7Enc(modalModes, "X", seismicDesignParameters_0.T1X, seismicDesignParameters_0.Ct, num);
		List<utumoYbUKVx2N8y1xDRr> list3 = F9CxMNP7Enc(modalModes, "Y", seismicDesignParameters_0.T1Y, seismicDesignParameters_0.Ct, num);
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			utumoYbUKVx2N8y1xDRr utumoYbUKVx2N8y1xDRr_ = list2[num2];
			ModalModeResult item = uTpxMc5q8L0(seismicDesignParameters_0, list, utumoYbUKVx2N8y1xDRr_, num2 + 1, "X", num, double_, modalDisplacements);
			modalResponseSpectrumResult.ModesX.Add(item);
		}
		for (int num3 = 0; num3 < list3.Count; num3++)
		{
			utumoYbUKVx2N8y1xDRr utumoYbUKVx2N8y1xDRr_2 = list3[num3];
			ModalModeResult item2 = uTpxMc5q8L0(seismicDesignParameters_0, list, utumoYbUKVx2N8y1xDRr_2, num3 + 1, "Y", num, double_, modalDisplacements);
			modalResponseSpectrumResult.ModesY.Add(item2);
		}
		modalResponseSpectrumResult.SrssStoriesX = qsNxMjVsV54(modalResponseSpectrumResult.ModesX, list, "X", seismicDesignParameters_0.TorsionEccRatio);
		modalResponseSpectrumResult.SrssStoriesY = qsNxMjVsV54(modalResponseSpectrumResult.ModesY, list, "Y", seismicDesignParameters_0.TorsionEccRatio);
		return modalResponseSpectrumResult;
	}

	public List<SrssStoryResult> qsNxMjVsV54(List<ModalModeResult> list_0, List<SeismicStoryItem> list_1, string string_0, double double_0)
	{
		List<SrssStoryResult> list = new List<SrssStoryResult>();
		if (list_1 == null || list_1.Count == 0)
		{
			return list;
		}
		int num = list_0?.Count ?? 0;
		string combinationFormula = ((num <= 0) ? "√(F1²+F2²+F3²)" : ("√(" + string.Join("²+", from i in Enumerable.Range(1, num)
			select $"F{i}") + "²)"));
		foreach (SeismicStoryItem s in list_1)
		{
			double num2 = 0.0;
			double mode1Force = 0.0;
			double mode2Force = 0.0;
			double mode3Force = 0.0;
			if (list_0 != null)
			{
				for (int num3 = 0; num3 < list_0.Count; num3++)
				{
					ModalStoryForce modalStoryForce = list_0[num3].Stories.FirstOrDefault((ModalStoryForce x) => string.Equals(x.StoryName, s.StoryName, StringComparison.OrdinalIgnoreCase));
					if (modalStoryForce != null)
					{
						num2 += modalStoryForce.Force * modalStoryForce.Force;
						switch (num3)
						{
						case 2:
							mode3Force = modalStoryForce.Force;
							break;
						case 0:
							mode1Force = modalStoryForce.Force;
							break;
						case 1:
							mode2Force = modalStoryForce.Force;
							break;
						}
					}
				}
			}
			double num4 = Math.Round(Math.Sqrt(num2), 2);
			double num5 = ((!(string_0 == "X")) ? s.Lx : s.Ly);
			double num6 = Math.Round(double_0 * num5, 3);
			double mai = Math.Round(num4 * num6, 2);
			list.Add(new SrssStoryResult
			{
				StoryName = s.StoryName,
				Z = s.Elevation,
				H = s.StoryHeight,
				Mass = s.Mass,
				ZM = Math.Round(s.Elevation * s.Mass, 1),
				Fi = num4,
				Li = num5,
				Eai = num6,
				Mai = mai,
				CombinationFormula = combinationFormula,
				Mode1Force = mode1Force,
				Mode2Force = mode2Force,
				Mode3Force = mode3Force
			});
		}
		double num7 = 0.0;
		foreach (SrssStoryResult item in list)
		{
			num7 += item.Fi;
			item.Vi = Math.Round(num7, 2);
		}
		return list;
	}

	private List<utumoYbUKVx2N8y1xDRr> F9CxMNP7Enc(List<ModalModeItem>? modes, string string_0, double double_0, double double_1, double double_2)
	{
		List<utumoYbUKVx2N8y1xDRr> list = new List<utumoYbUKVx2N8y1xDRr>();
		if (modes != null && modes.Count > 0)
		{
			List<ModalModeItem> list2 = modes.Where((ModalModeItem modalModeItem2) => (!(string_0 == "X")) ? modalModeItem2.IsSelectedY : modalModeItem2.IsSelectedX).ToList();
			if (list2.Count > 0)
			{
				double num = 0.0;
				{
					foreach (ModalModeItem m in modes.OrderBy((ModalModeItem modalModeItem2) => modalModeItem2.ModeId))
					{
						double num2 = ((!(string_0 == "X")) ? m.MassRatioY : m.MassRatioX);
						num += num2;
						if (list2.Any((ModalModeItem s) => s.ModeId == m.ModeId))
						{
							list.Add(new utumoYbUKVx2N8y1xDRr
							{
								ModeId = m.ModeId,
								Period = m.Period,
								MassRatio = num2,
								CumulativeMassRatio = Math.Round(num, 2)
							});
						}
					}
					return list;
				}
			}
			List<ModalModeItem> list3 = modes.Where((ModalModeItem modalModeItem2) => (!(string_0 == "X")) ? modalModeItem2.IsSelectedX : modalModeItem2.IsSelectedY).ToList();
			int num3 = ((list3.Count <= 0) ? 3 : list3.Count);
			double num4 = 0.0;
			List<utumoYbUKVx2N8y1xDRr> list4 = new List<utumoYbUKVx2N8y1xDRr>();
			foreach (ModalModeItem item in modes.OrderBy((ModalModeItem modalModeItem2) => modalModeItem2.ModeId))
			{
				double num5 = ((!(string_0 == "X")) ? item.MassRatioY : item.MassRatioX);
				num4 += num5;
				list4.Add(new utumoYbUKVx2N8y1xDRr
				{
					ModeId = item.ModeId,
					Period = item.Period,
					MassRatio = num5,
					CumulativeMassRatio = Math.Round(num4, 2)
				});
			}
			List<utumoYbUKVx2N8y1xDRr> list5 = list4.Where((utumoYbUKVx2N8y1xDRr c) => c.MassRatio >= 5.0).ToList();
			if (list5.Count < num3)
			{
				list5 = list4.OrderByDescending((utumoYbUKVx2N8y1xDRr c) => c.MassRatio).Take(num3).ToList();
			}
			list = list5.OrderBy((utumoYbUKVx2N8y1xDRr c) => c.ModeId).ToList();
		}
		if (list.Count == 0)
		{
			double num6 = ((double_0 <= 0.0) ? rNHxMloRhBQ(double_1, double_2) : double_0);
			if (!(num6 > 0.0))
			{
				num6 = 0.5;
			}
			double value = Math.Round(num6 / ((!(string_0 == "X")) ? 2.6 : 3.0), 3);
			double value2 = Math.Round(num6 / ((!(string_0 == "X")) ? 4.8 : 5.2), 3);
			list.Add(new utumoYbUKVx2N8y1xDRr
			{
				ModeId = 1,
				Period = Math.Round(num6, 4),
				MassRatio = ((!(string_0 == "X")) ? 81.2 : 78.5),
				CumulativeMassRatio = ((!(string_0 == "X")) ? 81.2 : 78.5)
			});
			list.Add(new utumoYbUKVx2N8y1xDRr
			{
				ModeId = 2,
				Period = Math.Round(value, 4),
				MassRatio = ((!(string_0 == "X")) ? 11.8 : 12.8),
				CumulativeMassRatio = ((!(string_0 == "X")) ? 93.0 : 91.3)
			});
			list.Add(new utumoYbUKVx2N8y1xDRr
			{
				ModeId = 3,
				Period = Math.Round(value2, 4),
				MassRatio = ((!(string_0 == "X")) ? 3.8 : 4.5),
				CumulativeMassRatio = ((!(string_0 == "X")) ? 96.8 : 95.8)
			});
		}
		return list;
	}

	private ModalModeResult uTpxMc5q8L0(SeismicDesignParameters seismicDesignParameters_0, List<SeismicStoryItem> list_0, utumoYbUKVx2N8y1xDRr utumoYbUKVx2N8y1xDRr_0, int int_0, string string_0, double double_0, double double_1, Dictionary<(string, int), (double, double)>? modalDisplacements)
	{
		double num = Sd(utumoYbUKVx2N8y1xDRr_0.Period, double_1, seismicDesignParameters_0.Ground, seismicDesignParameters_0.Q, seismicDesignParameters_0.Beta);
		ModalModeResult modalModeResult2 = new ModalModeResult
		{
			ModeIndex = int_0,
			ModeId = utumoYbUKVx2N8y1xDRr_0.ModeId,
			Direction = string_0,
			Period = utumoYbUKVx2N8y1xDRr_0.Period,
			Sd = Math.Round(num, 4),
			MassRatio = utumoYbUKVx2N8y1xDRr_0.MassRatio,
			CumulativeMassRatio = utumoYbUKVx2N8y1xDRr_0.CumulativeMassRatio
		};
		string storyName = list_0.First().StoryName;
		double num2 = 0.0;
		bool flag = false;
		if (modalDisplacements != null && modalDisplacements.TryGetValue((storyName, utumoYbUKVx2N8y1xDRr_0.ModeId), out var value))
		{
			double num3;
			if (string_0 == "X")
			{
				(num3, _) = value;
			}
			else
			{
				num3 = value.Item2;
			}
			num2 = num3;
			if (Math.Abs(num2) > 1E-07)
			{
				flag = true;
			}
		}
		int num4 = 1;
		foreach (SeismicStoryItem item in list_0)
		{
			double num5 = 1.0;
			if (!flag || modalDisplacements == null || !modalDisplacements.TryGetValue((item.StoryName, utumoYbUKVx2N8y1xDRr_0.ModeId), out var value2))
			{
				double elevation = item.Elevation;
				if (int_0 != 1)
				{
					if (int_0 != 2)
					{
						double num6 = int_0;
						num5 = Math.Round(((num6 % 2.0 != 1.0) ? (-1.0) : 1.0) * Math.Sin((2.0 * num6 - 1.0) * Math.PI * elevation / (2.0 * double_0)), 4);
					}
					else
					{
						num5 = Math.Round(0.0 - Math.Sin(Math.PI * 3.0 * elevation / (2.0 * double_0)), 4);
					}
				}
				else
				{
					num5 = Math.Round(Math.Sin(Math.PI * elevation / (2.0 * double_0)), 4);
				}
			}
			else
			{
				double num7;
				if (string_0 == "X")
				{
					(num7, _) = value2;
				}
				else
				{
					num7 = value2.Item2;
				}
				num5 = Math.Round(num7 / num2, 4);
			}
			if (num4 == 1)
			{
				num5 = 1.0;
			}
			modalModeResult2.Stories.Add(new ModalStoryForce
			{
				Stt = num4++,
				StoryName = item.StoryName,
				Elevation = item.Elevation,
				Mass = item.Mass,
				Phi = num5
			});
		}
		double sumMPhi = modalModeResult2.SumMPhi;
		double sumMPhi2 = modalModeResult2.SumMPhi2;
		double num8 = ((sumMPhi2 <= 0.0) ? 0.0 : (sumMPhi / sumMPhi2));
		modalModeResult2.Gamma = Math.Round(num8, 5);
		foreach (ModalStoryForce story in modalModeResult2.Stories)
		{
			story.Force = Math.Round(story.Mass * story.Phi * num8 * num, 2);
		}
		return modalModeResult2;
	}

	internal static bool iSfej36iHShcUfktpXEG()
	{
		return gtvuGE6isBWdupiGN2LD == null;
	}
}
