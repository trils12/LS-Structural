using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.StairFamily.Models;

public sealed class StairImportedEdge
{
	[CompilerGenerated]
	private StairPlanPoint fYUTnnPYRam = new StairPlanPoint();

	[CompilerGenerated]
	private StairPlanPoint TfJTnsFTtGR = new StairPlanPoint();

	[CompilerGenerated]
	private double KurTnH2q6w5;

	[CompilerGenerated]
	private double at2TnUU9Le3;

	[CompilerGenerated]
	private double IwyTnLMlfEr;

	[CompilerGenerated]
	private double mR1TnCi78fc;

	[CompilerGenerated]
	private double N6gTni7dHP8;

	[CompilerGenerated]
	private List<StairPlanPoint> AkyTne4g4cw = new List<StairPlanPoint>();

	private static object Un6hQPrCkBMTAtT9tnJc;

	public StairPlanPoint Start
	{
		[CompilerGenerated]
		get
		{
			return fYUTnnPYRam;
		}
		[CompilerGenerated]
		set
		{
			fYUTnnPYRam = value;
		}
	}

	public StairPlanPoint End
	{
		[CompilerGenerated]
		get
		{
			return TfJTnsFTtGR;
		}
		[CompilerGenerated]
		set
		{
			TfJTnsFTtGR = value;
		}
	}

	public double StructureTopMm
	{
		[CompilerGenerated]
		get
		{
			return KurTnH2q6w5;
		}
		[CompilerGenerated]
		set
		{
			KurTnH2q6w5 = value;
		}
	}

	public double StartTopMm
	{
		[CompilerGenerated]
		get
		{
			return at2TnUU9Le3;
		}
		[CompilerGenerated]
		set
		{
			at2TnUU9Le3 = value;
		}
	}

	public double EndTopMm
	{
		[CompilerGenerated]
		get
		{
			return IwyTnLMlfEr;
		}
		[CompilerGenerated]
		set
		{
			IwyTnLMlfEr = value;
		}
	}

	public double OutwardX
	{
		[CompilerGenerated]
		get
		{
			return mR1TnCi78fc;
		}
		[CompilerGenerated]
		set
		{
			mR1TnCi78fc = value;
		}
	}

	public double OutwardY
	{
		[CompilerGenerated]
		get
		{
			return N6gTni7dHP8;
		}
		[CompilerGenerated]
		set
		{
			N6gTni7dHP8 = value;
		}
	}

	public List<StairPlanPoint> TopProfile
	{
		[CompilerGenerated]
		get
		{
			return AkyTne4g4cw;
		}
		[CompilerGenerated]
		set
		{
			AkyTne4g4cw = value;
		}
	}

	public double LengthMm => Math.Sqrt(Math.Pow(End.X - Start.X, 2.0) + Math.Pow(End.Y - Start.Y, 2.0));

	internal static bool nP6uD2rCAHhjlStWmb8i()
	{
		return Un6hQPrCkBMTAtT9tnJc == null;
	}
}
