using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public struct SectionPoint2D
{
	[CompilerGenerated]
	private double tI2NxiM7INA;

	[CompilerGenerated]
	private double O2ANxeRe9Dy;

	internal static object CsGuP76a9ty3hyBt5CnP;

	public double X
	{
		[CompilerGenerated]
		readonly get
		{
			return tI2NxiM7INA;
		}
		[CompilerGenerated]
		set
		{
			tI2NxiM7INA = value;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		readonly get
		{
			return O2ANxeRe9Dy;
		}
		[CompilerGenerated]
		set
		{
			O2ANxeRe9Dy = value;
		}
	}

	public SectionPoint2D(double double_2, double double_3)
	{
		X = double_2;
		Y = double_3;
	}

	public double BxUNxCUILCr(SectionPoint2D sectionPoint2D_0)
	{
		double num = X - sectionPoint2D_0.X;
		double num2 = Y - sectionPoint2D_0.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	public override string ToString()
	{
		return $"({X:F1}, {Y:F1})";
	}

	internal static bool LEuR3m6axCQ9jWQMfCFC()
	{
		return CsGuP76a9ty3hyBt5CnP == null;
	}
}
