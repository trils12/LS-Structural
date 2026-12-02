using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public class WallSteelMaterial
{
	[CompilerGenerated]
	private readonly string qw6NUHksyAA;

	[CompilerGenerated]
	private readonly double ifmNUUK5ikf;

	[CompilerGenerated]
	private readonly double ilhNULnUCRF;

	[CompilerGenerated]
	private readonly double E5RNUCjlIJS;

	[CompilerGenerated]
	private readonly double VwyNUid0WAN;

	[CompilerGenerated]
	private readonly bool TSWNUehlEMJ;

	[CompilerGenerated]
	private readonly double LqkNUlcunom;

	private static readonly Dictionary<string, (double, double, double, bool)> Ik8NUMSNJ9N;

	internal static object P7wHfA6OreecnqvKX0vT;

	public string Grade
	{
		[CompilerGenerated]
		get
		{
			return qw6NUHksyAA;
		}
	}

	public double Rs
	{
		[CompilerGenerated]
		get
		{
			return ifmNUUK5ikf;
		}
	}

	public double Rsc
	{
		[CompilerGenerated]
		get
		{
			return ilhNULnUCRF;
		}
	}

	public double Rsw
	{
		[CompilerGenerated]
		get
		{
			return E5RNUCjlIJS;
		}
	}

	public double Es
	{
		[CompilerGenerated]
		get
		{
			return VwyNUid0WAN;
		}
	}

	public bool ActualYield
	{
		[CompilerGenerated]
		get
		{
			return TSWNUehlEMJ;
		}
	}

	public double Eps_su
	{
		[CompilerGenerated]
		get
		{
			return LqkNUlcunom;
		}
	}

	public double Eps_s0 => Rs / Es + (ActualYield ? 0.0 : 0.002);

	public double Eps_s1 => 0.9 * Rs / Es;

	internal WallSteelMaterial(string string_1, double double_5, double double_6, double double_7, bool bool_1, double double_8 = 200000.0, double? nullable_0 = null)
	{
		qw6NUHksyAA = string_1;
		ifmNUUK5ikf = double_5;
		ilhNULnUCRF = double_6;
		E5RNUCjlIJS = double_7;
		TSWNUehlEMJ = bool_1;
		VwyNUid0WAN = double_8;
		LqkNUlcunom = nullable_0 ?? ((!ActualYield) ? 0.015 : 0.025);
	}

	public static WallSteelMaterial pVlNUnatRaP(string string_1, double? nullable_0 = null)
	{
		if (!Ik8NUMSNJ9N.TryGetValue(string_1, out var value))
		{
			throw new KeyNotFoundException("Loại thép '" + string_1 + "' không có trong bảng");
		}
		return new WallSteelMaterial(string_1.ToUpper(), value.Item1, value.Item2, value.Item3, value.Item4, 200000.0, nullable_0);
	}

	public double QclNUsF4Uxg(double double_5)
	{
		double num = Math.Abs(double_5);
		double num2 = Math.Sign(double_5);
		double num3 = ((double_5 < 0.0) ? Rsc : Rs);
		double num4 = 0.0;
		if (!ActualYield)
		{
			double eps_s = Eps_s1;
			double eps_s2 = Eps_s0;
			double num5 = Es * num;
			double val = (0.09999999999999998 * (num - eps_s) / (eps_s2 - eps_s) + 0.9) * num3;
			val = Math.Min(val, 1.1 * num3);
			num4 = ((num > eps_s + 1E-09) ? val : num5);
		}
		else
		{
			num4 = Math.Min(Es * num, num3);
		}
		return num2 * num4;
	}

	static WallSteelMaterial()
	{
		Ik8NUMSNJ9N = new Dictionary<string, (double, double, double, bool)>(StringComparer.OrdinalIgnoreCase)
		{
			{
				"CB240-T",
				(210.0, 210.0, 170.0, true)
			},
			{
				"CB300-T",
				(260.0, 260.0, 210.0, true)
			},
			{
				"CB300-V",
				(260.0, 260.0, 210.0, true)
			},
			{
				"CB400-V",
				(350.0, 350.0, 280.0, true)
			},
			{
				"CB500-V",
				(435.0, 435.0, 300.0, true)
			},
			{
				"CB600-V",
				(520.0, 470.0, 300.0, true)
			}
		};
	}

	internal static bool OumhHf6OXFQLAPaRX3dU()
	{
		return P7wHfA6OreecnqvKX0vT == null;
	}
}
