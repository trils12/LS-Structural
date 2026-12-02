using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D;

public class FrameElement2D
{
	[CompilerGenerated]
	private int UiLjk8uNREV;

	[CompilerGenerated]
	private int MHCjk5XrAg3;

	[CompilerGenerated]
	private int kZ0jkub3yvY;

	[CompilerGenerated]
	private double Ilpjk1pgNAT;

	[CompilerGenerated]
	private double PDUjk7LVylo;

	[CompilerGenerated]
	private double gqbjkOo3rLh;

	[CompilerGenerated]
	private double M8Yjkq6jT2r;

	[CompilerGenerated]
	private double tYxjkgC46Mo;

	[CompilerGenerated]
	private double? t84jka9DJyI;

	[CompilerGenerated]
	private double? HnFjkKkTcvx;

	[CompilerGenerated]
	private double cVTjkE6CqGR;

	[CompilerGenerated]
	private double YNUjk4a4Lh0;

	[CompilerGenerated]
	private double a9wjkoninZm;

	[CompilerGenerated]
	private double ojMjkk9tqAh;

	[CompilerGenerated]
	private int[] SCFjkA8frgt = new int[6];

	[CompilerGenerated]
	private readonly double[,] b0ojkF96CLZ = new double[6, 6];

	[CompilerGenerated]
	private readonly double[,] E7VjkYiG647 = new double[6, 6];

	[CompilerGenerated]
	private readonly double[,] VeajkdNwaWu = new double[6, 6];

	[CompilerGenerated]
	private readonly double[] kjkjkpmBlCL = new double[6];

	[CompilerGenerated]
	private readonly double[] U1WjktFIWwa = new double[6];

	private static object s1ZHmg613iHgLD6jvH58;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return UiLjk8uNREV;
		}
		[CompilerGenerated]
		set
		{
			UiLjk8uNREV = value;
		}
	}

	public int NodeIId
	{
		[CompilerGenerated]
		get
		{
			return MHCjk5XrAg3;
		}
		[CompilerGenerated]
		set
		{
			MHCjk5XrAg3 = value;
		}
	}

	public int NodeJId
	{
		[CompilerGenerated]
		get
		{
			return kZ0jkub3yvY;
		}
		[CompilerGenerated]
		set
		{
			kZ0jkub3yvY = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return Ilpjk1pgNAT;
		}
		[CompilerGenerated]
		set
		{
			Ilpjk1pgNAT = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return PDUjk7LVylo;
		}
		[CompilerGenerated]
		set
		{
			PDUjk7LVylo = value;
		}
	}

	public double E
	{
		[CompilerGenerated]
		get
		{
			return gqbjkOo3rLh;
		}
		[CompilerGenerated]
		set
		{
			gqbjkOo3rLh = value;
		}
	}

	public double Q
	{
		[CompilerGenerated]
		get
		{
			return M8Yjkq6jT2r;
		}
		[CompilerGenerated]
		set
		{
			M8Yjkq6jT2r = value;
		}
	}

	public double Q_sw
	{
		[CompilerGenerated]
		get
		{
			return tYxjkgC46Mo;
		}
		[CompilerGenerated]
		set
		{
			tYxjkgC46Mo = value;
		}
	}

	public double? PointLoadP
	{
		[CompilerGenerated]
		get
		{
			return t84jka9DJyI;
		}
		[CompilerGenerated]
		set
		{
			t84jka9DJyI = value;
		}
	}

	public double? PointLoadPos
	{
		[CompilerGenerated]
		get
		{
			return HnFjkKkTcvx;
		}
		[CompilerGenerated]
		set
		{
			HnFjkKkTcvx = value;
		}
	}

	public double Length
	{
		[CompilerGenerated]
		get
		{
			return cVTjkE6CqGR;
		}
		[CompilerGenerated]
		set
		{
			cVTjkE6CqGR = value;
		}
	}

	public double CosA
	{
		[CompilerGenerated]
		get
		{
			return YNUjk4a4Lh0;
		}
		[CompilerGenerated]
		set
		{
			YNUjk4a4Lh0 = value;
		}
	}

	public double SinA
	{
		[CompilerGenerated]
		get
		{
			return a9wjkoninZm;
		}
		[CompilerGenerated]
		set
		{
			a9wjkoninZm = value;
		}
	}

	public double AlphaRad
	{
		[CompilerGenerated]
		get
		{
			return ojMjkk9tqAh;
		}
		[CompilerGenerated]
		set
		{
			ojMjkk9tqAh = value;
		}
	}

	public double Area => Width * Height;

	public double Inertia => Width * Math.Pow(Height, 3.0) / 12.0;

	public double EA => E * Area;

	public double EI => E * Inertia;

	public int[] GlobalDofs
	{
		[CompilerGenerated]
		get
		{
			return SCFjkA8frgt;
		}
		[CompilerGenerated]
		set
		{
			SCFjkA8frgt = value;
		}
	}

	public double[,] KeLocal
	{
		[CompilerGenerated]
		get
		{
			return b0ojkF96CLZ;
		}
	}

	public double[,] KeGlobal
	{
		[CompilerGenerated]
		get
		{
			return E7VjkYiG647;
		}
	}

	public double[,] TMatrix
	{
		[CompilerGenerated]
		get
		{
			return VeajkdNwaWu;
		}
	}

	public double[] FFixLocal
	{
		[CompilerGenerated]
		get
		{
			return kjkjkpmBlCL;
		}
	}

	public double[] FFixGlobal
	{
		[CompilerGenerated]
		get
		{
			return U1WjktFIWwa;
		}
	}

	public FrameElement2D()
	{
	}

	public FrameElement2D(int int_4, int int_5, int int_6, double double_13, double double_14, double double_15)
	{
		Id = int_4;
		NodeIId = int_5;
		NodeJId = int_6;
		Width = double_13;
		Height = double_14;
		E = double_15;
	}

	public void nftjkXcRyof(FrameNode frameNode_0, FrameNode frameNode_1)
	{
		double num = frameNode_1.X - frameNode_0.X;
		double num2 = frameNode_1.Y - frameNode_0.Y;
		Length = Math.Sqrt(num * num + num2 * num2);
		if (Length < 1E-06)
		{
			Length = 1E-06;
		}
		CosA = num / Length;
		SinA = num2 / Length;
		AlphaRad = Math.Atan2(num2, num);
		ddBjk0WY4i6();
		xtIjk2vWKZI();
		znnjkfKK319();
	}

	private void ddBjk0WY4i6()
	{
		Array.Clear(KeLocal, 0, 36);
		double length = Length;
		double num = length * length;
		double num2 = num * length;
		double eA = EA;
		double eI = EI;
		double num3 = eA / length;
		KeLocal[0, 0] = num3;
		KeLocal[0, 3] = 0.0 - num3;
		KeLocal[3, 0] = 0.0 - num3;
		KeLocal[3, 3] = num3;
		double num4 = 12.0 * eI / num2;
		double num5 = 6.0 * eI / num;
		double num6 = 4.0 * eI / length;
		double num7 = 2.0 * eI / length;
		KeLocal[1, 1] = num4;
		KeLocal[1, 2] = num5;
		KeLocal[1, 4] = 0.0 - num4;
		KeLocal[1, 5] = num5;
		KeLocal[2, 1] = num5;
		KeLocal[2, 2] = num6;
		KeLocal[2, 4] = 0.0 - num5;
		KeLocal[2, 5] = num7;
		KeLocal[4, 1] = 0.0 - num4;
		KeLocal[4, 2] = 0.0 - num5;
		KeLocal[4, 4] = num4;
		KeLocal[4, 5] = 0.0 - num5;
		KeLocal[5, 1] = num5;
		KeLocal[5, 2] = num7;
		KeLocal[5, 4] = 0.0 - num5;
		KeLocal[5, 5] = num6;
	}

	private void xtIjk2vWKZI()
	{
		Array.Clear(TMatrix, 0, 36);
		double cosA = CosA;
		double sinA = SinA;
		TMatrix[0, 0] = cosA;
		TMatrix[0, 1] = sinA;
		TMatrix[1, 0] = 0.0 - sinA;
		TMatrix[1, 1] = cosA;
		TMatrix[2, 2] = 1.0;
		TMatrix[3, 3] = cosA;
		TMatrix[3, 4] = sinA;
		TMatrix[4, 3] = 0.0 - sinA;
		TMatrix[4, 4] = cosA;
		TMatrix[5, 5] = 1.0;
	}

	private void znnjkfKK319()
	{
		double[,] array = new double[6, 6];
		for (int i = 0; i < 6; i++)
		{
			for (int j = 0; j < 6; j++)
			{
				double num = 0.0;
				for (int k = 0; k < 6; k++)
				{
					num += KeLocal[i, k] * TMatrix[k, j];
				}
				array[i, j] = num;
			}
		}
		for (int l = 0; l < 6; l++)
		{
			for (int m = 0; m < 6; m++)
			{
				double num2 = 0.0;
				for (int n = 0; n < 6; n++)
				{
					num2 += TMatrix[n, l] * array[n, m];
				}
				KeGlobal[l, m] = num2;
			}
		}
	}

	public void r99jkIf869U()
	{
		Array.Clear(FFixLocal, 0, 6);
		Array.Clear(FFixGlobal, 0, 6);
	}

	public void cbPjkyaUqVV(double double_13)
	{
		if (Math.Abs(double_13) >= 1E-06)
		{
			double num = (0.0 - double_13) * SinA;
			double num2 = (0.0 - double_13) * CosA;
			double length = Length;
			double num3 = num * length / 2.0;
			FFixLocal[0] += num3;
			FFixLocal[3] += num3;
			double num4 = num2 * length / 2.0;
			double num5 = num2 * (length * length) / 12.0;
			FFixLocal[1] += num4;
			FFixLocal[2] += num5;
			FFixLocal[4] += num4;
			FFixLocal[5] += 0.0 - num5;
			nLDjkWDpxbo();
		}
	}

	public void phDjkS7QJtG(double double_13, double double_14)
	{
		if (Math.Abs(double_13) >= 1E-06)
		{
			double length = Length;
			double num = Math.Min(Math.Max(0.01, double_14), length - 0.01);
			double num2 = length - num;
			double num3 = (0.0 - double_13) * SinA;
			double num4 = (0.0 - double_13) * CosA;
			FFixLocal[0] += num3 * (num2 / length);
			FFixLocal[3] += num3 * (num / length);
			double num5 = length * length;
			double num6 = num5 * length;
			FFixLocal[1] += num4 * (num2 * num2) * (3.0 * num + num2) / num6;
			FFixLocal[2] += num4 * num * (num2 * num2) / num5;
			FFixLocal[4] += num4 * (num * num) * (num + 3.0 * num2) / num6;
			FFixLocal[5] += (0.0 - num4) * (num * num) * num2 / num5;
			nLDjkWDpxbo();
		}
	}

	private void nLDjkWDpxbo()
	{
		Array.Clear(FFixGlobal, 0, 6);
		for (int i = 0; i < 6; i++)
		{
			double num = 0.0;
			for (int j = 0; j < 6; j++)
			{
				num += TMatrix[j, i] * FFixLocal[j];
			}
			FFixGlobal[i] = num;
		}
	}

	internal static bool wBR7sW61Z5BRMax9mi9D()
	{
		return s1ZHmg613iHgLD6jvH58 == null;
	}
}
