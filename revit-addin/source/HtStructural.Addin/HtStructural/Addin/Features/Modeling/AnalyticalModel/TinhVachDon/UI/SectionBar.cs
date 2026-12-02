using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class SectionBar
{
	[CompilerGenerated]
	private double u4aNUwRHPsY;

	[CompilerGenerated]
	private double WFrNUQ5VxaD;

	[CompilerGenerated]
	private double uoHNU6p04bN;

	[CompilerGenerated]
	private double? dglNUrp1dVC;

	private static object QrsOGj6OqQdE7IMcghrj;

	public double X
	{
		[CompilerGenerated]
		get
		{
			return u4aNUwRHPsY;
		}
		[CompilerGenerated]
		set
		{
			u4aNUwRHPsY = value;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return WFrNUQ5VxaD;
		}
		[CompilerGenerated]
		set
		{
			WFrNUQ5VxaD = value;
		}
	}

	public double Dia
	{
		[CompilerGenerated]
		get
		{
			return uoHNU6p04bN;
		}
		[CompilerGenerated]
		set
		{
			uoHNU6p04bN = value;
		}
	}

	public double? AreaOverride
	{
		[CompilerGenerated]
		get
		{
			return dglNUrp1dVC;
		}
		[CompilerGenerated]
		set
		{
			dglNUrp1dVC = value;
		}
	}

	public double Area => AreaOverride ?? (Math.PI * Math.Pow(Dia, 2.0) / 4.0);

	public SectionBar(double double_3, double double_4, double double_5, double? nullable_1 = null)
	{
		X = double_3;
		Y = double_4;
		Dia = double_5;
		AreaOverride = nullable_1;
	}

	internal static bool LOsOVJ6OglmpYwnp47cE()
	{
		return QrsOGj6OqQdE7IMcghrj == null;
	}
}
