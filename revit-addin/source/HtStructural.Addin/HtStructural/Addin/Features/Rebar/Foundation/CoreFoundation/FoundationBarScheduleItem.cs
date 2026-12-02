using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationBarScheduleItem : ObservableObject
{
	[CompilerGenerated]
	private int IIVs8eTcaEQ;

	[CompilerGenerated]
	private string GbIs8lUrjky;

	[CompilerGenerated]
	private string EBBs8Mw4Ur3;

	[CompilerGenerated]
	private string AOIs89s0vR6 = "HT_04";

	[CompilerGenerated]
	private string dfks8xSSvml;

	[CompilerGenerated]
	private double mw5s8m3rubG;

	[CompilerGenerated]
	private double MU9s8jX7G0O;

	[CompilerGenerated]
	private double mODs8N9glIl;

	[CompilerGenerated]
	private double nSis8coJUcW;

	[CompilerGenerated]
	private double Hsrs8T5bHOI;

	[CompilerGenerated]
	private double aTLs834rGkC;

	[CompilerGenerated]
	private int HS5s8ZPu0BP;

	[CompilerGenerated]
	private int h2cs8PuONE8;

	private static object LaMGc5w9rmwrqdITV639;

	public int BarNumber
	{
		[CompilerGenerated]
		get
		{
			return IIVs8eTcaEQ;
		}
		[CompilerGenerated]
		set
		{
			IIVs8eTcaEQ = value;
		}
	}

	public string LayerGroup
	{
		[CompilerGenerated]
		get
		{
			return GbIs8lUrjky;
		}
		[CompilerGenerated]
		set
		{
			GbIs8lUrjky = value;
		}
	}

	public string ShapeCode
	{
		[CompilerGenerated]
		get
		{
			return EBBs8Mw4Ur3;
		}
		[CompilerGenerated]
		set
		{
			EBBs8Mw4Ur3 = value;
		}
	}

	public string ShapeBlockName
	{
		[CompilerGenerated]
		get
		{
			return AOIs89s0vR6;
		}
		[CompilerGenerated]
		set
		{
			AOIs89s0vR6 = value;
		}
	}

	public string Diameter
	{
		[CompilerGenerated]
		get
		{
			return dfks8xSSvml;
		}
		[CompilerGenerated]
		set
		{
			dfks8xSSvml = value;
		}
	}

	public double DiameterMm
	{
		[CompilerGenerated]
		get
		{
			return mw5s8m3rubG;
		}
		[CompilerGenerated]
		set
		{
			mw5s8m3rubG = value;
		}
	}

	public double SpacingMm
	{
		[CompilerGenerated]
		get
		{
			return MU9s8jX7G0O;
		}
		[CompilerGenerated]
		set
		{
			MU9s8jX7G0O = value;
		}
	}

	public double LegAMm
	{
		[CompilerGenerated]
		get
		{
			return mODs8N9glIl;
		}
		[CompilerGenerated]
		set
		{
			mODs8N9glIl = value;
		}
	}

	public double BodyBMm
	{
		[CompilerGenerated]
		get
		{
			return nSis8coJUcW;
		}
		[CompilerGenerated]
		set
		{
			nSis8coJUcW = value;
		}
	}

	public double LegCMm
	{
		[CompilerGenerated]
		get
		{
			return Hsrs8T5bHOI;
		}
		[CompilerGenerated]
		set
		{
			Hsrs8T5bHOI = value;
		}
	}

	public double CutLengthMm
	{
		[CompilerGenerated]
		get
		{
			return aTLs834rGkC;
		}
		[CompilerGenerated]
		set
		{
			aTLs834rGkC = value;
		}
	}

	public int CountPerFoundation
	{
		[CompilerGenerated]
		get
		{
			return HS5s8ZPu0BP;
		}
		[CompilerGenerated]
		set
		{
			HS5s8ZPu0BP = value;
		}
	}

	public int FoundationCount
	{
		[CompilerGenerated]
		get
		{
			return h2cs8PuONE8;
		}
		[CompilerGenerated]
		set
		{
			h2cs8PuONE8 = value;
		}
	}

	public int TotalCount => CountPerFoundation * FoundationCount;

	public double TotalLengthM => Math.Round((double)TotalCount * CutLengthMm / 1000.0, 2);

	public double UnitWeightKgPerM => Math.Round(DiameterMm * DiameterMm * 0.006165, 3);

	public double TotalWeightKg => Math.Round(TotalLengthM * UnitWeightKgPerM, 2);

	public string DimensionsSummary
	{
		get
		{
			if (LegAMm <= 0.0 && !(LegCMm > 0.0))
			{
				return $"{BodyBMm:F0}";
			}
			return $"{LegAMm:F0} + {BodyBMm:F0} + {LegCMm:F0}";
		}
	}

	internal static bool NdW0Sdw9Xp9LDyyVnuga()
	{
		return LaMGc5w9rmwrqdITV639 == null;
	}
}
