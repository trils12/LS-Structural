using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public class WallDetailingRules
{
	[CompilerGenerated]
	private double? nUPNeXj3cu3;

	[CompilerGenerated]
	private double B3CNe0olKJF = 5.0;

	[CompilerGenerated]
	private double sRXNe2rAXi8 = 10.0;

	[CompilerGenerated]
	private double fiONefMWR2n = 400.0;

	[CompilerGenerated]
	private double yA3NeIDiNet = 2.0;

	[CompilerGenerated]
	private double IFXNeyQDLVa = 25.0;

	[CompilerGenerated]
	private double rD6NeSOVGfm = 0.25;

	private static readonly object PVVNeWqijbK;

	internal static object j3W68h6gikLBeCKNn0if;

	public double? RhoMinPercent
	{
		[CompilerGenerated]
		get
		{
			return nUPNeXj3cu3;
		}
		[CompilerGenerated]
		set
		{
			nUPNeXj3cu3 = value;
		}
	}

	public double RhoMaxPercent
	{
		[CompilerGenerated]
		get
		{
			return B3CNe0olKJF;
		}
		[CompilerGenerated]
		set
		{
			B3CNe0olKJF = value;
		}
	}

	public double DiaMin
	{
		[CompilerGenerated]
		get
		{
			return sRXNe2rAXi8;
		}
		[CompilerGenerated]
		set
		{
			sRXNe2rAXi8 = value;
		}
	}

	public double SpacingMax
	{
		[CompilerGenerated]
		get
		{
			return fiONefMWR2n;
		}
		[CompilerGenerated]
		set
		{
			fiONefMWR2n = value;
		}
	}

	public double SpacingMaxFactorT
	{
		[CompilerGenerated]
		get
		{
			return yA3NeIDiNet;
		}
		[CompilerGenerated]
		set
		{
			yA3NeIDiNet = value;
		}
	}

	public double ClearMin
	{
		[CompilerGenerated]
		get
		{
			return IFXNeyQDLVa;
		}
		[CompilerGenerated]
		set
		{
			IFXNeyQDLVa = value;
		}
	}

	public double RhoMinWallPercent
	{
		[CompilerGenerated]
		get
		{
			return rD6NeSOVGfm;
		}
		[CompilerGenerated]
		set
		{
			rD6NeSOVGfm = value;
		}
	}

	public double toKNeQhcBeH(double? nullable_1)
	{
		if (!RhoMinPercent.HasValue)
		{
			return Math.Max(RhoMinWallPercent, Pn9Ne6JvfnC(nullable_1));
		}
		return RhoMinPercent.Value;
	}

	private double Pn9Ne6JvfnC(double? nullable_1)
	{
		if (!nullable_1.HasValue || double.IsNaN(nullable_1.Value) || double.IsInfinity(nullable_1.Value))
		{
			return ((IEnumerable<(double, double)>)PVVNeWqijbK).Last().Item2;
		}
		(double, double)[] pVVNeWqijbK = ((double, double)[])PVVNeWqijbK;
		for (int i = 0; i < pVVNeWqijbK.Length; i++)
		{
			(double, double) tuple = pVVNeWqijbK[i];
			if (!(nullable_1.Value >= tuple.Item1))
			{
				return tuple.Item2;
			}
		}
		return ((IEnumerable<(double, double)>)PVVNeWqijbK).Last().Item2;
	}

	public string VdqNerpSwtX(double? nullable_1)
	{
		if (!RhoMinPercent.HasValue)
		{
			double num = Pn9Ne6JvfnC(nullable_1);
			if (RhoMinWallPercent < num)
			{
				if (nullable_1.HasValue)
				{
					if (!double.IsNaN(nullable_1.Value) && !double.IsInfinity(nullable_1.Value))
					{
						return $"chọn theo độ mảnh l0/i = {nullable_1.Value:F1}";
					}
					return "l0/i không xác định → lấy giá trị chặt nhất";
				}
				return "chưa xác định được l0/i → lấy giá trị chặt nhất";
			}
			return $"{RhoMinWallPercent:0.##}% thép đứng của vách (TCVN 198:1997), lớn hơn mức {num:0.##}% tra theo độ mảnh";
		}
		return "do người dùng đặt";
	}

	static WallDetailingRules()
	{
		PVVNeWqijbK = new (double, double)[4]
		{
			(17.0, 0.1),
			(35.0, 0.15),
			(83.0, 0.2),
			(double.PositiveInfinity, 0.25)
		};
	}

	internal static bool QtcSOv6geM3krGODBnSh()
	{
		return j3W68h6gikLBeCKNn0if == null;
	}
}
