using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal sealed class StairFlightProfile
{
	[CompilerGenerated]
	private readonly StairFamilyBuilder.hRrNpwheo5JIujDZ56OR zrxcFan220b;

	[CompilerGenerated]
	private readonly List<double[]> tWscFK1vn3v;

	[CompilerGenerated]
	private readonly List<double[]> EnIcFEewlx5;

	[CompilerGenerated]
	private readonly List<double[]> dNGcF4DUonM;

	[CompilerGenerated]
	private readonly List<double[]> LKncFobrIOe;

	internal static object HlumUErUuieQ4Yjc2CqI;

	public StairFamilyBuilder.hRrNpwheo5JIujDZ56OR Frame
	{
		[CompilerGenerated]
		get
		{
			return zrxcFan220b;
		}
	}

	public List<double[]> TopLine
	{
		[CompilerGenerated]
		get
		{
			return tWscFK1vn3v;
		}
	}

	public List<double[]> BottomLine
	{
		[CompilerGenerated]
		get
		{
			return EnIcFEewlx5;
		}
	}

	public List<double[]> WalkLine
	{
		[CompilerGenerated]
		get
		{
			return dNGcF4DUonM;
		}
	}

	public List<double[]> TopTail
	{
		[CompilerGenerated]
		get
		{
			return LKncFobrIOe;
		}
	}

	public bool IsValid
	{
		get
		{
			if (TopLine.Count < 2)
			{
				return false;
			}
			return BottomLine.Count >= 2;
		}
	}

	public StairFlightProfile(StairFamilyBuilder.hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR_1, List<double[]> list_4, List<double[]> list_5, List<double[]> list_6, List<double[]> list_7)
	{
		zrxcFan220b = hRrNpwheo5JIujDZ56OR_1;
		tWscFK1vn3v = list_4 ?? new List<double[]>();
		EnIcFEewlx5 = list_5 ?? new List<double[]>();
		dNGcF4DUonM = list_6 ?? new List<double[]>();
		LKncFobrIOe = list_7 ?? new List<double[]>();
	}

	public XYZ QrRcF14SC3c(double double_0, double double_1)
	{
		return Frame.Origin + Frame.Direction * double_0 + XYZ.BasisZ * double_1;
	}

	public double QaHcF7YsAB8(double double_0)
	{
		return FfLcFgNHLLS(TopLine, double_0);
	}

	public double lFGcFOAoxah(double double_0)
	{
		return FfLcFgNHLLS(BottomLine, double_0);
	}

	public double SimcFqt6kbQ(double double_0)
	{
		return FfLcFgNHLLS(WalkLine, double_0);
	}

	private static double FfLcFgNHLLS(List<double[]> list_4, double double_0)
	{
		if (list_4 == null || list_4.Count == 0)
		{
			return 0.0;
		}
		if (double_0 > list_4[0][0])
		{
			for (int i = 0; i + 1 < list_4.Count; i++)
			{
				double num = list_4[i][0];
				double num2 = list_4[i + 1][0];
				if (num2 - num >= 1E-09 && !(double_0 > num2))
				{
					return list_4[i][1] + (list_4[i + 1][1] - list_4[i][1]) * (double_0 - num) / (num2 - num);
				}
			}
			return list_4[list_4.Count - 1][1];
		}
		return list_4[0][1];
	}

	internal static bool EfOkXOrU1GYENvVkxFbj()
	{
		return HlumUErUuieQ4Yjc2CqI == null;
	}
}
