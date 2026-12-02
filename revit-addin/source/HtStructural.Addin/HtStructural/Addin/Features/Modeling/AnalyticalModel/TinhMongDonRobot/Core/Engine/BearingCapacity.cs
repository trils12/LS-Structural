using System;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot.Core.Engine;

public static class BearingCapacity
{
	private static readonly double[] ADw9SgQ1oSS;

	private static readonly double[] fcU9Sas9Uhr;

	private static readonly double[] lW49SKQTJwh;

	private static readonly double[] R929SEKF6YQ;

	internal static object vmLPNMQzkv7in4iEVEMa;

	public static double Calculate(RobotPadFootingConfig cfg)
	{
		return gfX9SOhPc72(cfg).R_value;
	}

	public static RobotPadRtcDetailResult gfX9SOhPc72(RobotPadFootingConfig robotPadFootingConfig_0)
	{
		RobotPadRtcDetailResult robotPadRtcDetailResult = new RobotPadRtcDetailResult();
		if (!robotPadFootingConfig_0.UseAssumedRtc)
		{
			robotPadRtcDetailResult.PhiII_deg = robotPadFootingConfig_0.PhiII_deg;
			robotPadRtcDetailResult.cII = robotPadFootingConfig_0.cII;
			robotPadRtcDetailResult.GammaII = robotPadFootingConfig_0.GammaII;
			robotPadRtcDetailResult.GammaII_top = robotPadFootingConfig_0.GammaII_top;
			robotPadRtcDetailResult.m1 = robotPadFootingConfig_0.m1;
			robotPadRtcDetailResult.m2 = robotPadFootingConfig_0.m2;
			robotPadRtcDetailResult.ktc = robotPadFootingConfig_0.ktc;
			robotPadRtcDetailResult.Zwt = robotPadFootingConfig_0.Zwt_m;
			robotPadRtcDetailResult.ho_basement = robotPadFootingConfig_0.ho_basement_m;
			robotPadRtcDetailResult.b_assumed = Math.Min(robotPadFootingConfig_0.Lx_m, robotPadFootingConfig_0.Ly_m);
			robotPadRtcDetailResult.h_Df = robotPadFootingConfig_0.Df_m;
			double num = robotPadFootingConfig_0.PhiII_deg;
			if (!(num >= 0.0))
			{
				num = 0.0;
			}
			if (!(num <= 30.0))
			{
				num = 30.0;
			}
			robotPadRtcDetailResult.A_coeff = NIH9SqPM6EO(num, ADw9SgQ1oSS, fcU9Sas9Uhr);
			robotPadRtcDetailResult.B_coeff = NIH9SqPM6EO(num, ADw9SgQ1oSS, lW49SKQTJwh);
			robotPadRtcDetailResult.D_coeff = NIH9SqPM6EO(num, ADw9SgQ1oSS, R929SEKF6YQ);
			robotPadRtcDetailResult.Part_A = robotPadRtcDetailResult.A_coeff * robotPadRtcDetailResult.b_assumed * robotPadRtcDetailResult.GammaII;
			robotPadRtcDetailResult.Part_B = robotPadRtcDetailResult.B_coeff * robotPadRtcDetailResult.h_Df * robotPadRtcDetailResult.GammaII_top;
			robotPadRtcDetailResult.Part_D = robotPadRtcDetailResult.D_coeff * robotPadRtcDetailResult.cII;
			robotPadRtcDetailResult.Part_ho = robotPadRtcDetailResult.GammaII_top * robotPadRtcDetailResult.ho_basement;
			robotPadRtcDetailResult.Factor = ((robotPadRtcDetailResult.ktc <= 0.0) ? 1.0 : (robotPadRtcDetailResult.m1 * robotPadRtcDetailResult.m2 / robotPadRtcDetailResult.ktc));
			robotPadRtcDetailResult.R_raw = robotPadRtcDetailResult.Factor * (robotPadRtcDetailResult.Part_A + robotPadRtcDetailResult.Part_B + robotPadRtcDetailResult.Part_D - robotPadRtcDetailResult.Part_ho);
			robotPadRtcDetailResult.R_value = Math.Floor(robotPadRtcDetailResult.R_raw * 10.0) / 10.0;
			return robotPadRtcDetailResult;
		}
		robotPadRtcDetailResult.R_value = robotPadFootingConfig_0.AssumedRtc_kN_m2;
		robotPadRtcDetailResult.R_raw = robotPadFootingConfig_0.AssumedRtc_kN_m2;
		return robotPadRtcDetailResult;
	}

	private static double NIH9SqPM6EO(double double_4, object object_1, object object_2)
	{
		for (int i = 0; i < ((Array)object_1).Length - 1; i++)
		{
			if (!(double_4 < ((double[])object_1)[i]) && double_4 <= ((double[])object_1)[i + 1])
			{
				if (((double[])object_1)[i + 1] == ((double[])object_1)[i])
				{
					return ((double[])object_2)[i];
				}
				return ((double[])object_2)[i] + (double_4 - ((double[])object_1)[i]) * (((double[])object_2)[i + 1] - ((double[])object_2)[i]) / (((double[])object_1)[i + 1] - ((double[])object_1)[i]);
			}
		}
		return ((double[])object_2)[^1];
	}

	static BearingCapacity()
	{
		ADw9SgQ1oSS = new double[16]
		{
			0.0, 2.0, 4.0, 6.0, 8.0, 10.0, 12.0, 14.0, 16.0, 18.0,
			20.0, 22.0, 24.0, 26.0, 28.0, 30.0
		};
		fcU9Sas9Uhr = new double[16]
		{
			0.0, 0.03, 0.06, 0.1, 0.14, 0.18, 0.23, 0.29, 0.36, 0.43,
			0.51, 0.61, 0.72, 0.84, 0.98, 1.15
		};
		lW49SKQTJwh = new double[16]
		{
			1.0, 1.12, 1.25, 1.39, 1.55, 1.73, 1.94, 2.17, 2.43, 2.72,
			3.06, 3.44, 3.87, 4.37, 4.93, 5.59
		};
		R929SEKF6YQ = new double[16]
		{
			3.14, 3.32, 3.51, 3.71, 3.93, 4.17, 4.42, 4.69, 5.0, 5.31,
			5.66, 6.04, 6.45, 6.9, 7.4, 7.95
		};
	}

	internal static bool YLxxnlQzAC0CPhBQXKUt()
	{
		return vmLPNMQzkv7in4iEVEMa == null;
	}
}
