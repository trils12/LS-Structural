using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

public class PolylineBeamBarScheduleItem
{
	[CompilerGenerated]
	private int wZTeD2xogZW;

	[CompilerGenerated]
	private int GASeDfy6UyV;

	[CompilerGenerated]
	private string G5HeDI8gYED = string.Empty;

	[CompilerGenerated]
	private bool VdTeDyiNTYj;

	[CompilerGenerated]
	private List<DamGayKhuc2DVec2> rJLeDSAh67c = new List<DamGayKhuc2DVec2>();

	[CompilerGenerated]
	private List<double> wxJeDWpG6Mu = new List<double>();

	[CompilerGenerated]
	private double KiEeD8PDj1U;

	[CompilerGenerated]
	private double SWBeD5aY9h7;

	[CompilerGenerated]
	private double p42eDuElyBi;

	[CompilerGenerated]
	private int EPJeD1ND6VU;

	[CompilerGenerated]
	private int k7yeD7bITKY = 1;

	internal static object TPP4ExQjUvR5R04pI9GY;

	public int BarMark
	{
		[CompilerGenerated]
		get
		{
			return wZTeD2xogZW;
		}
		[CompilerGenerated]
		set
		{
			wZTeD2xogZW = value;
		}
	}

	public int DiameterMm
	{
		[CompilerGenerated]
		get
		{
			return GASeDfy6UyV;
		}
		[CompilerGenerated]
		set
		{
			GASeDfy6UyV = value;
		}
	}

	public string RoleLabel
	{
		[CompilerGenerated]
		get
		{
			return G5HeDI8gYED;
		}
		[CompilerGenerated]
		set
		{
			G5HeDI8gYED = value;
		}
	}

	public bool IsStirrup
	{
		[CompilerGenerated]
		get
		{
			return VdTeDyiNTYj;
		}
		[CompilerGenerated]
		set
		{
			VdTeDyiNTYj = value;
		}
	}

	public List<DamGayKhuc2DVec2> ShapePoints
	{
		[CompilerGenerated]
		get
		{
			return rJLeDSAh67c;
		}
		[CompilerGenerated]
		set
		{
			rJLeDSAh67c = value;
		}
	}

	public List<double> SegmentLengthsMm
	{
		[CompilerGenerated]
		get
		{
			return wxJeDWpG6Mu;
		}
		[CompilerGenerated]
		set
		{
			wxJeDWpG6Mu = value;
		}
	}

	public double StirrupWidthMm
	{
		[CompilerGenerated]
		get
		{
			return KiEeD8PDj1U;
		}
		[CompilerGenerated]
		set
		{
			KiEeD8PDj1U = value;
		}
	}

	public double StirrupHeightMm
	{
		[CompilerGenerated]
		get
		{
			return SWBeD5aY9h7;
		}
		[CompilerGenerated]
		set
		{
			SWBeD5aY9h7 = value;
		}
	}

	public double LengthOneBarMm
	{
		[CompilerGenerated]
		get
		{
			return p42eDuElyBi;
		}
		[CompilerGenerated]
		set
		{
			p42eDuElyBi = value;
		}
	}

	public int CountPerBeam
	{
		[CompilerGenerated]
		get
		{
			return EPJeD1ND6VU;
		}
		[CompilerGenerated]
		set
		{
			EPJeD1ND6VU = value;
		}
	}

	public int BeamQuantity
	{
		[CompilerGenerated]
		get
		{
			return k7yeD7bITKY;
		}
		[CompilerGenerated]
		set
		{
			k7yeD7bITKY = value;
		}
	}

	public int TotalCount => CountPerBeam * Math.Max(1, BeamQuantity);

	public double TotalLengthM => Math.Round((double)TotalCount * LengthOneBarMm / 1000.0, 2);

	public double UnitWeightKgPerM => Math.Round((double)(DiameterMm * DiameterMm) * 0.006165, 3);

	public double TotalWeightKg => Math.Round(TotalLengthM * UnitWeightKgPerM, 2);

	internal static bool VZyIFbQjLnm7ure28ny5()
	{
		return TPP4ExQjUvR5R04pI9GY == null;
	}
}
