using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D.Core;

public class BeamSpanElement
{
	[CompilerGenerated]
	private int BFojovOLno1;

	[CompilerGenerated]
	private double ecajoBuqi1p;

	[CompilerGenerated]
	private double AOijoGU5clb;

	[CompilerGenerated]
	private double rX9johMwCKE;

	[CompilerGenerated]
	private double iLBjowuYHeK;

	[CompilerGenerated]
	private int[] WYyjoQNqyQJ = new int[4];

	[CompilerGenerated]
	private double[,] rpsjo6DhK8Y = new double[4, 4];

	[CompilerGenerated]
	private double[] r3Qjors5y3q = new double[4];

	[CompilerGenerated]
	private double EWQjoXuon2E;

	internal static object eEip7o6uoOv0m6nQCvZI;

	public int SpanId
	{
		[CompilerGenerated]
		get
		{
			return BFojovOLno1;
		}
		[CompilerGenerated]
		set
		{
			BFojovOLno1 = value;
		}
	}

	public double Length
	{
		[CompilerGenerated]
		get
		{
			return ecajoBuqi1p;
		}
		[CompilerGenerated]
		set
		{
			ecajoBuqi1p = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return AOijoGU5clb;
		}
		[CompilerGenerated]
		set
		{
			AOijoGU5clb = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return rX9johMwCKE;
		}
		[CompilerGenerated]
		set
		{
			rX9johMwCKE = value;
		}
	}

	public double E
	{
		[CompilerGenerated]
		get
		{
			return iLBjowuYHeK;
		}
		[CompilerGenerated]
		set
		{
			iLBjowuYHeK = value;
		}
	}

	public double I => Width * Math.Pow(Height, 3.0) / 12.0;

	public double EI => E * I;

	public int[] Dofs
	{
		[CompilerGenerated]
		get
		{
			return WYyjoQNqyQJ;
		}
		[CompilerGenerated]
		set
		{
			WYyjoQNqyQJ = value;
		}
	}

	public double[,] Ke
	{
		[CompilerGenerated]
		get
		{
			return rpsjo6DhK8Y;
		}
		[CompilerGenerated]
		private set
		{
			rpsjo6DhK8Y = value;
		}
	}

	public double[] FFix
	{
		[CompilerGenerated]
		get
		{
			return r3Qjors5y3q;
		}
		[CompilerGenerated]
		private set
		{
			r3Qjors5y3q = value;
		}
	}

	public double Q_sw
	{
		[CompilerGenerated]
		get
		{
			return EWQjoXuon2E;
		}
		[CompilerGenerated]
		set
		{
			EWQjoXuon2E = value;
		}
	}

	public BeamSpanElement(int int_2, double double_7, double double_8, double double_9, double double_10)
	{
		SpanId = int_2;
		Length = double_7;
		Width = double_8;
		Height = double_9;
		E = double_10;
		DaIjoPvVc9J();
	}

	public void DaIjoPvVc9J()
	{
		double length = Length;
		double num = length * length;
		double num2 = num * length;
		double eI = EI;
		Ke[0, 0] = 12.0 * eI / num2;
		Ke[0, 1] = 6.0 * eI / num;
		Ke[0, 2] = -12.0 * eI / num2;
		Ke[0, 3] = 6.0 * eI / num;
		Ke[1, 0] = 6.0 * eI / num;
		Ke[1, 1] = 4.0 * eI / length;
		Ke[1, 2] = -6.0 * eI / num;
		Ke[1, 3] = 2.0 * eI / length;
		Ke[2, 0] = -12.0 * eI / num2;
		Ke[2, 1] = -6.0 * eI / num;
		Ke[2, 2] = 12.0 * eI / num2;
		Ke[2, 3] = -6.0 * eI / num;
		Ke[3, 0] = 6.0 * eI / num;
		Ke[3, 1] = 2.0 * eI / length;
		Ke[3, 2] = -6.0 * eI / num;
		Ke[3, 3] = 4.0 * eI / length;
	}

	public void IGgjoRvRRax()
	{
		Array.Clear(FFix, 0, 4);
	}

	public void hPJjoJeEmms(double double_7)
	{
		double length = Length;
		double num = (0.0 - double_7) * length / 2.0;
		double num2 = (0.0 - double_7) * (length * length) / 12.0;
		FFix[0] += num;
		FFix[1] += num2;
		FFix[2] += num;
		FFix[3] += 0.0 - num2;
	}

	public void miEjoDieCSL(double double_7, double double_8)
	{
		double length = Length;
		double_8 = Math.Min(Math.Max(0.01, double_8), length - 0.01);
		double num = length - double_8;
		double num2 = length * length;
		double num3 = num2 * length;
		FFix[0] += (0.0 - double_7) * (num * num) * (3.0 * double_8 + num) / num3;
		FFix[1] += (0.0 - double_7) * double_8 * (num * num) / num2;
		FFix[2] += (0.0 - double_7) * (double_8 * double_8) * (double_8 + 3.0 * num) / num3;
		FFix[3] += double_7 * (double_8 * double_8) * num / num2;
	}

	public double sYejob8auNt(double double_7, double[] double_8, double double_9, double? nullable_0, double? nullable_1)
	{
		double length = Length;
		double num = double_7 / length;
		double num2 = num * num;
		double num3 = num2 * num;
		double num4 = 1.0 - 3.0 * num2 + 2.0 * num3;
		double num5 = length * (num - 2.0 * num2 + num3);
		double num6 = 3.0 * num2 - 2.0 * num3;
		double num7 = length * (0.0 - num2 + num3);
		double num8 = num4 * double_8[0] + num5 * double_8[1] + num6 * double_8[2] + num7 * double_8[3];
		if (!(double_9 <= 0.0) && EI > 0.0)
		{
			num8 -= double_9 * (double_7 * double_7) * Math.Pow(length - double_7, 2.0) / (24.0 * EI);
		}
		if (nullable_0.HasValue && nullable_1.HasValue && EI > 0.0)
		{
			double value = nullable_0.Value;
			double num9 = Math.Min(Math.Max(0.01, nullable_1.Value), length - 0.01);
			double num10 = length - num9;
			double num11 = length * length * length;
			if (double_7 > num9)
			{
				double num12 = length - double_7;
				num8 -= value * (num9 * num9) * (num12 * num12) * (3.0 * num10 * length - (3.0 * num10 + num9) * num12) / (6.0 * EI * num11);
			}
			else
			{
				num8 -= value * (num10 * num10) * (double_7 * double_7) * (3.0 * num9 * length - (3.0 * num9 + num10) * double_7) / (6.0 * EI * num11);
			}
		}
		return num8;
	}

	internal static bool I6lQEx6uklLW74CnCvWJ()
	{
		return eEip7o6uoOv0m6nQCvZI == null;
	}
}
