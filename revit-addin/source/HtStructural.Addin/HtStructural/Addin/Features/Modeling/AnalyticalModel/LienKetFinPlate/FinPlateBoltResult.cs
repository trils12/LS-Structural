using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

public sealed class FinPlateBoltResult
{
	[CompilerGenerated]
	private int yNRxbFsfiJ1;

	[CompilerGenerated]
	private double KApxbYOyC4c;

	[CompilerGenerated]
	private double NWOxbdgqXiW;

	[CompilerGenerated]
	private double yKqxbpYwUYQ;

	[CompilerGenerated]
	private double Lx2xbt7Ha6X;

	[CompilerGenerated]
	private double YiqxbzqaD5k;

	[CompilerGenerated]
	private double DC4xvV7KhX3;

	[CompilerGenerated]
	private double P26xvnQgLSj;

	private static object ed7kML6MqmsvNW5WtbJl;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return yNRxbFsfiJ1;
		}
		[CompilerGenerated]
		set
		{
			yNRxbFsfiJ1 = value;
		}
	}

	public double X
	{
		[CompilerGenerated]
		get
		{
			return KApxbYOyC4c;
		}
		[CompilerGenerated]
		set
		{
			KApxbYOyC4c = value;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return NWOxbdgqXiW;
		}
		[CompilerGenerated]
		set
		{
			NWOxbdgqXiW = value;
		}
	}

	public double Dx
	{
		[CompilerGenerated]
		get
		{
			return yKqxbpYwUYQ;
		}
		[CompilerGenerated]
		set
		{
			yKqxbpYwUYQ = value;
		}
	}

	public double Dy
	{
		[CompilerGenerated]
		get
		{
			return Lx2xbt7Ha6X;
		}
		[CompilerGenerated]
		set
		{
			Lx2xbt7Ha6X = value;
		}
	}

	public double Fx
	{
		[CompilerGenerated]
		get
		{
			return YiqxbzqaD5k;
		}
		[CompilerGenerated]
		set
		{
			YiqxbzqaD5k = value;
		}
	}

	public double Fy
	{
		[CompilerGenerated]
		get
		{
			return DC4xvV7KhX3;
		}
		[CompilerGenerated]
		set
		{
			DC4xvV7KhX3 = value;
		}
	}

	public double Force => Math.Sqrt(Fx * Fx + Fy * Fy);

	public double Ratio
	{
		[CompilerGenerated]
		get
		{
			return P26xvnQgLSj;
		}
		[CompilerGenerated]
		set
		{
			P26xvnQgLSj = value;
		}
	}

	internal static bool yH2X7n6MgmyHysgw0N3R()
	{
		return ed7kML6MqmsvNW5WtbJl == null;
	}
}
