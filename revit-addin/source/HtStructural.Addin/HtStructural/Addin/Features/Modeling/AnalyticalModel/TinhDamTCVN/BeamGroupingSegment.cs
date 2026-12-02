using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

internal class BeamGroupingSegment
{
	[CompilerGenerated]
	private BeamBatchItem G37jwYxlhwl;

	[CompilerGenerated]
	private double[] qrKjwdft4Rq;

	[CompilerGenerated]
	private double[] Lpijwp021bI;

	[CompilerGenerated]
	private double I4njwtkfcBl;

	[CompilerGenerated]
	private double vbBjwzQ6GoF;

	private static object u80qGW6S48UpBFQVKyhP;

	public BeamBatchItem Item
	{
		[CompilerGenerated]
		get
		{
			return G37jwYxlhwl;
		}
		[CompilerGenerated]
		set
		{
			G37jwYxlhwl = value;
		}
	}

	public double[] PointI
	{
		[CompilerGenerated]
		get
		{
			return qrKjwdft4Rq;
		}
		[CompilerGenerated]
		set
		{
			qrKjwdft4Rq = value;
		}
	}

	public double[] PointJ
	{
		[CompilerGenerated]
		get
		{
			return Lpijwp021bI;
		}
		[CompilerGenerated]
		set
		{
			Lpijwp021bI = value;
		}
	}

	public double AngleOrig
	{
		[CompilerGenerated]
		get
		{
			return I4njwtkfcBl;
		}
		[CompilerGenerated]
		private set
		{
			I4njwtkfcBl = value;
		}
	}

	public double AngleNormalized
	{
		[CompilerGenerated]
		get
		{
			return vbBjwzQ6GoF;
		}
		[CompilerGenerated]
		private set
		{
			vbBjwzQ6GoF = value;
		}
	}

	public double[] StartPoint
	{
		get
		{
			if (PointI[0] > PointJ[0] || PointI[1] > PointJ[1])
			{
				return PointJ;
			}
			return PointI;
		}
	}

	public double[] EndPoint
	{
		get
		{
			if (PointI[0] > PointJ[0] || PointI[1] > PointJ[1])
			{
				return PointI;
			}
			return PointJ;
		}
	}

	public BeamGroupingSegment(BeamBatchItem beamBatchItem_1, double[] double_4, double[] double_5)
	{
		Item = beamBatchItem_1;
		PointI = double_4;
		PointJ = double_5;
		AngleOrig = Math.Atan2(EndPoint[1] - StartPoint[1], EndPoint[0] - StartPoint[0]) * 180.0 / Math.PI;
		double num = AngleOrig;
		if (!(num >= 0.0))
		{
			num += 180.0;
		}
		if (num >= 180.0)
		{
			num -= 180.0;
		}
		AngleNormalized = num;
	}

	public bool dFwjwFy755W(double double_4)
	{
		if (!(AngleNormalized > double_4))
		{
			return true;
		}
		return AngleNormalized >= 180.0 - double_4;
	}

	internal static bool b7oig86Soh67AW1eUJfc()
	{
		return u80qGW6S48UpBFQVKyhP == null;
	}
}
