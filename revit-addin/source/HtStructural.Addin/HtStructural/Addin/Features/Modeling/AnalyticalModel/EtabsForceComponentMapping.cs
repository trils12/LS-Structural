using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public sealed class EtabsForceComponentMapping
{
	[CompilerGenerated]
	private bool lUcj001n8fl;

	[CompilerGenerated]
	private double Fobj02HSgeo;

	private static object pfq3AS68V9PR43S5OVSb;

	public bool UseV2M3
	{
		[CompilerGenerated]
		get
		{
			return lUcj001n8fl;
		}
		[CompilerGenerated]
		private set
		{
			lUcj001n8fl = value;
		}
	}

	public double MomentSignFactor
	{
		[CompilerGenerated]
		get
		{
			return Fobj02HSgeo;
		}
		[CompilerGenerated]
		private set
		{
			Fobj02HSgeo = value;
		}
	}

	public string MomentComponent
	{
		get
		{
			if (!UseV2M3)
			{
				return "M2";
			}
			return "M3";
		}
	}

	public string ShearComponent
	{
		get
		{
			if (UseV2M3)
			{
				return "V2";
			}
			return "V3";
		}
	}

	public static EtabsForceComponentMapping iZkj0XDWRcb(double double_1, bool bool_1)
	{
		if (!bool_1)
		{
			double num = double_1 * Math.PI / 180.0;
			double num2 = Math.Cos(num);
			double num3 = 0.0 - Math.Sin(num);
			if (Math.Max(Math.Abs(num2), Math.Abs(num3)) >= 0.95)
			{
				bool flag;
				double num4 = ((!(flag = Math.Abs(num2) >= Math.Abs(num3))) ? num3 : num2);
				return new EtabsForceComponentMapping
				{
					UseV2M3 = flag,
					MomentSignFactor = ((!flag) ? ((num4 < 0.0) ? 1.0 : (-1.0)) : ((num4 < 0.0) ? (-1.0) : 1.0))
				};
			}
			throw new InvalidOperationException($"Local axis cua dam xoay {double_1:F1} do, khong co truc 2/3 gan thang dung. Khong the tu dong chon dung cap M/V.");
		}
		throw new InvalidOperationException("Dam dang dung Advanced Local Axes. Hay dua local axis ve truc chuan truoc khi lay noi luc.");
	}

	internal static bool t6Wxls68niEQuHq5sI7d()
	{
		return pfq3AS68V9PR43S5OVSb == null;
	}
}
