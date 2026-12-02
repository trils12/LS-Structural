using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

public class PolylineBeamStirrupZone
{
	[CompilerGenerated]
	private int gd7eDvdVyVG;

	[CompilerGenerated]
	private double XareDBJZtcd;

	[CompilerGenerated]
	private double la8eDGljMVq;

	[CompilerGenerated]
	private double IlyeDhk4tKw;

	[CompilerGenerated]
	private double nqleDwKfXd1;

	[CompilerGenerated]
	private List<Tuple<DamGayKhuc2DVec2, DamGayKhuc2DVec2>> FUoeDQ22OOp = new List<Tuple<DamGayKhuc2DVec2, DamGayKhuc2DVec2>>();

	[CompilerGenerated]
	private List<PolylineBeamStirrupSubZone> zjWeD65UMuo = new List<PolylineBeamStirrupSubZone>();

	[CompilerGenerated]
	private int wCMeDr8mqj3;

	internal static object AaHa32Qjn9plONeyOUt1;

	public int SegmentIndex
	{
		[CompilerGenerated]
		get
		{
			return gd7eDvdVyVG;
		}
		[CompilerGenerated]
		set
		{
			gd7eDvdVyVG = value;
		}
	}

	public double LeftClearStartMm
	{
		[CompilerGenerated]
		get
		{
			return XareDBJZtcd;
		}
		[CompilerGenerated]
		set
		{
			XareDBJZtcd = value;
		}
	}

	public double RightClearEndMm
	{
		[CompilerGenerated]
		get
		{
			return la8eDGljMVq;
		}
		[CompilerGenerated]
		set
		{
			la8eDGljMVq = value;
		}
	}

	public double ClearSpanLengthMm => Math.Max(0.0, RightClearEndMm - LeftClearStartMm);

	public double LeftSupportZoneLenMm
	{
		[CompilerGenerated]
		get
		{
			return IlyeDhk4tKw;
		}
		[CompilerGenerated]
		set
		{
			IlyeDhk4tKw = value;
		}
	}

	public double RightSupportZoneLenMm
	{
		[CompilerGenerated]
		get
		{
			return nqleDwKfXd1;
		}
		[CompilerGenerated]
		set
		{
			nqleDwKfXd1 = value;
		}
	}

	public List<Tuple<DamGayKhuc2DVec2, DamGayKhuc2DVec2>> StirrupLines
	{
		[CompilerGenerated]
		get
		{
			return FUoeDQ22OOp;
		}
		[CompilerGenerated]
		set
		{
			FUoeDQ22OOp = value;
		}
	}

	public List<PolylineBeamStirrupSubZone> SubZones
	{
		[CompilerGenerated]
		get
		{
			return zjWeD65UMuo;
		}
		[CompilerGenerated]
		set
		{
			zjWeD65UMuo = value;
		}
	}

	public int TotalStirrupCount
	{
		[CompilerGenerated]
		get
		{
			return wCMeDr8mqj3;
		}
		[CompilerGenerated]
		set
		{
			wCMeDr8mqj3 = value;
		}
	}

	internal static bool JWInfpQjsKvk0ncJEaRw()
	{
		return AaHa32Qjn9plONeyOUt1 == null;
	}
}
