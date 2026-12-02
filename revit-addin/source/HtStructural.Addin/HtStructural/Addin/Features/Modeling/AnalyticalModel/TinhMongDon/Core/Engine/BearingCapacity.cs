using System;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Engine;

internal static class BearingCapacity
{
	private static readonly double[] WWg9u87bs7q;

	private static readonly double[] F209u5u3e0f;

	private static readonly double[] WaN9uu755SC;

	private static readonly double[] EN19u1ccUL7;

	private static object ETA2ks6nrZPZK3w1sjcL;

	public static double Calculate(FootingConfig cfg)
	{
		return NEZ9uSYZne5(cfg).R_value;
	}

	public static RtcDetailResult NEZ9uSYZne5(FootingConfig footingConfig_0)
	{
		RtcDetailResult rtcDetailResult = new RtcDetailResult();
		if (footingConfig_0.UseAssumedRtc)
		{
			rtcDetailResult.R_value = footingConfig_0.AssumedRtc_kN_m2;
			rtcDetailResult.R_raw = footingConfig_0.AssumedRtc_kN_m2;
			return rtcDetailResult;
		}
		rtcDetailResult.PhiII_deg = footingConfig_0.PhiII_deg;
		rtcDetailResult.cII = footingConfig_0.cII;
		rtcDetailResult.GammaII = footingConfig_0.GammaII;
		rtcDetailResult.GammaII_top = footingConfig_0.GammaII_top;
		rtcDetailResult.m1 = footingConfig_0.m1;
		rtcDetailResult.m2 = footingConfig_0.m2;
		rtcDetailResult.ktc = footingConfig_0.ktc;
		rtcDetailResult.Zwt = footingConfig_0.Zwt_m;
		rtcDetailResult.ho_basement = footingConfig_0.ho_basement_m;
		rtcDetailResult.b_assumed = Math.Min(footingConfig_0.Lx_m, footingConfig_0.Ly_m);
		rtcDetailResult.h_Df = footingConfig_0.Df_m;
		double num = footingConfig_0.PhiII_deg;
		if (num < 0.0)
		{
			num = 0.0;
		}
		if (!(num <= 30.0))
		{
			num = 30.0;
		}
		rtcDetailResult.A_coeff = GFv9uW4F91G(num, WWg9u87bs7q, F209u5u3e0f);
		rtcDetailResult.B_coeff = GFv9uW4F91G(num, WWg9u87bs7q, WaN9uu755SC);
		rtcDetailResult.D_coeff = GFv9uW4F91G(num, WWg9u87bs7q, EN19u1ccUL7);
		rtcDetailResult.Part_A = rtcDetailResult.A_coeff * rtcDetailResult.b_assumed * rtcDetailResult.GammaII;
		rtcDetailResult.Part_B = rtcDetailResult.B_coeff * rtcDetailResult.h_Df * rtcDetailResult.GammaII_top;
		rtcDetailResult.Part_D = rtcDetailResult.D_coeff * rtcDetailResult.cII;
		rtcDetailResult.Part_ho = rtcDetailResult.GammaII_top * rtcDetailResult.ho_basement;
		rtcDetailResult.Factor = ((rtcDetailResult.ktc <= 0.0) ? 1.0 : (rtcDetailResult.m1 * rtcDetailResult.m2 / rtcDetailResult.ktc));
		rtcDetailResult.R_raw = rtcDetailResult.Factor * (rtcDetailResult.Part_A + rtcDetailResult.Part_B + rtcDetailResult.Part_D - rtcDetailResult.Part_ho);
		rtcDetailResult.R_value = Math.Floor(rtcDetailResult.R_raw * 10.0) / 10.0;
		return rtcDetailResult;
	}

	private static double GFv9uW4F91G(double double_4, object object_1, object object_2)
	{
		for (int i = 0; i < ((Array)object_1).Length - 1; i++)
		{
			if (!(double_4 < ((double[])object_1)[i]) && double_4 <= ((double[])object_1)[i + 1])
			{
				if (((double[])object_1)[i + 1] != ((double[])object_1)[i])
				{
					return ((double[])object_2)[i] + (double_4 - ((double[])object_1)[i]) * (((double[])object_2)[i + 1] - ((double[])object_2)[i]) / (((double[])object_1)[i + 1] - ((double[])object_1)[i]);
				}
				return ((double[])object_2)[i];
			}
		}
		return ((double[])object_2)[^1];
	}

	static BearingCapacity()
	{
		WWg9u87bs7q = new double[16]
		{
			0.0, 2.0, 4.0, 6.0, 8.0, 10.0, 12.0, 14.0, 16.0, 18.0,
			20.0, 22.0, 24.0, 26.0, 28.0, 30.0
		};
		F209u5u3e0f = new double[16]
		{
			0.0, 0.03, 0.06, 0.1, 0.14, 0.18, 0.23, 0.29, 0.36, 0.43,
			0.51, 0.61, 0.72, 0.84, 0.98, 1.15
		};
		WaN9uu755SC = new double[16]
		{
			1.0, 1.12, 1.25, 1.39, 1.55, 1.73, 1.94, 2.17, 2.43, 2.72,
			3.06, 3.44, 3.87, 4.37, 4.93, 5.59
		};
		EN19u1ccUL7 = new double[16]
		{
			3.14, 3.32, 3.51, 3.71, 3.93, 4.17, 4.42, 4.69, 5.0, 5.31,
			5.66, 6.04, 6.45, 6.9, 7.4, 7.95
		};
	}

	internal static bool I2Ln8V6nXcMt1eWuDbsN()
	{
		return ETA2ks6nrZPZK3w1sjcL == null;
	}
}
