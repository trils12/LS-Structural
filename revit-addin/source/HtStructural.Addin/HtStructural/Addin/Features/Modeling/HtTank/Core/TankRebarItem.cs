using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public sealed class TankRebarItem
{
	[CompilerGenerated]
	private string y3AeWJFIY0Q;

	[CompilerGenerated]
	private string XE4eWDPkGq6;

	[CompilerGenerated]
	private string eXveWbGEGZk;

	[CompilerGenerated]
	private string V4seWvYSrVI;

	[CompilerGenerated]
	private TankShapeKind oXVeWBLg9aP;

	[CompilerGenerated]
	private double[] iaZeWGA0SVf = new double[0];

	[CompilerGenerated]
	private int MMmeWh43WBU;

	[CompilerGenerated]
	private double Ne9eWwNbDoA;

	[CompilerGenerated]
	private int RR8eWQJSgxg;

	[CompilerGenerated]
	private int W8GeW68Egm8 = 1;

	[CompilerGenerated]
	private double YRLeWrBjcXt;

	private static object aYnRcJQT4ruDUPCvLHwU;

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return y3AeWJFIY0Q;
		}
		[CompilerGenerated]
		set
		{
			y3AeWJFIY0Q = value;
		}
	}

	public string Element
	{
		[CompilerGenerated]
		get
		{
			return XE4eWDPkGq6;
		}
		[CompilerGenerated]
		set
		{
			XE4eWDPkGq6 = value;
		}
	}

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return eXveWbGEGZk;
		}
		[CompilerGenerated]
		set
		{
			eXveWbGEGZk = value;
		}
	}

	public string Shape
	{
		[CompilerGenerated]
		get
		{
			return V4seWvYSrVI;
		}
		[CompilerGenerated]
		set
		{
			V4seWvYSrVI = value;
		}
	}

	public TankShapeKind ShapeKind
	{
		[CompilerGenerated]
		get
		{
			return oXVeWBLg9aP;
		}
		[CompilerGenerated]
		set
		{
			oXVeWBLg9aP = value;
		}
	}

	public double[] Segs
	{
		[CompilerGenerated]
		get
		{
			return iaZeWGA0SVf;
		}
		[CompilerGenerated]
		set
		{
			iaZeWGA0SVf = value;
		}
	}

	public int Dia
	{
		[CompilerGenerated]
		get
		{
			return MMmeWh43WBU;
		}
		[CompilerGenerated]
		set
		{
			MMmeWh43WBU = value;
		}
	}

	public double Spacing
	{
		[CompilerGenerated]
		get
		{
			return Ne9eWwNbDoA;
		}
		[CompilerGenerated]
		set
		{
			Ne9eWwNbDoA = value;
		}
	}

	public int Count
	{
		[CompilerGenerated]
		get
		{
			return RR8eWQJSgxg;
		}
		[CompilerGenerated]
		set
		{
			RR8eWQJSgxg = value;
		}
	}

	public int Units
	{
		[CompilerGenerated]
		get
		{
			return W8GeW68Egm8;
		}
		[CompilerGenerated]
		set
		{
			W8GeW68Egm8 = value;
		}
	}

	public int CountPerUnit
	{
		get
		{
			if (Units > 0)
			{
				return Count / Units;
			}
			return Count;
		}
	}

	public double LengthEach
	{
		[CompilerGenerated]
		get
		{
			return YRLeWrBjcXt;
		}
		[CompilerGenerated]
		set
		{
			YRLeWrBjcXt = value;
		}
	}

	public double TotalLength => (double)Count * LengthEach / 1000.0;

	public double Weight => TotalLength * 0.00617 * (double)Dia * (double)Dia;

	public string Label
	{
		get
		{
			if (Spacing <= 0.0)
			{
				return CountPerUnit + "Ø" + Dia;
			}
			return "Ø" + Dia + "a" + Spacing.ToString("0");
		}
	}

	internal static bool QV95JDQTogafZEuSexhc()
	{
		return aYnRcJQT4ruDUPCvLHwU == null;
	}
}
