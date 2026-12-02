using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public struct EtabsPoint3D
{
	[CompilerGenerated]
	private double gIqjGm44qOi;

	[CompilerGenerated]
	private double IBZjGj9G7sp;

	[CompilerGenerated]
	private double IXWjGNoxK6U;

	private static object hpTMiC6yNfkAPtTEv1f2;

	public double X
	{
		[CompilerGenerated]
		readonly get
		{
			return gIqjGm44qOi;
		}
		[CompilerGenerated]
		set
		{
			gIqjGm44qOi = value;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		readonly get
		{
			return IBZjGj9G7sp;
		}
		[CompilerGenerated]
		set
		{
			IBZjGj9G7sp = value;
		}
	}

	public double Z
	{
		[CompilerGenerated]
		readonly get
		{
			return IXWjGNoxK6U;
		}
		[CompilerGenerated]
		set
		{
			IXWjGNoxK6U = value;
		}
	}

	public EtabsPoint3D(double double_3, double double_4, double double_5)
	{
		X = double_3;
		Y = double_4;
		Z = double_5;
	}

	internal static bool ediC9c6ycmiBA4lHxQJG()
	{
		return hpTMiC6yNfkAPtTEv1f2 == null;
	}
}
