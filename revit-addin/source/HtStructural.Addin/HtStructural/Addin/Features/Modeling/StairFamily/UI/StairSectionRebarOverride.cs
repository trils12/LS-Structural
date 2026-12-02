using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public sealed class StairSectionRebarOverride
{
	[CompilerGenerated]
	private string FgMctUZ4AAU = string.Empty;

	[CompilerGenerated]
	private int wZ1ctLrSOMD;

	[CompilerGenerated]
	private int L20ctCeP3BO = 8;

	[CompilerGenerated]
	private double KUrctiynenQ = 200.0;

	[CompilerGenerated]
	private double UHactekCfq9 = 1160.0;

	[CompilerGenerated]
	private string MrWctlvsBqi = "BOT";

	[CompilerGenerated]
	private string MaBctMH95Z8 = "FLIGHT";

	[CompilerGenerated]
	private string xTact9Ur4Be = string.Empty;

	[CompilerGenerated]
	private bool keactxpS0FY = true;

	[CompilerGenerated]
	private List<StairPlanPoint> sbSctmq8uZx = new List<StairPlanPoint>();

	[CompilerGenerated]
	private List<StairPlanPoint> OkactjZy3G6 = new List<StairPlanPoint>();

	[CompilerGenerated]
	private StairPlanPoint ItfctN371nV;

	[CompilerGenerated]
	private bool siLctcoJ0OE;

	internal static object VbbfThrLyVDXQLUJ0lxq;

	public string OverrideKey
	{
		[CompilerGenerated]
		get
		{
			return FgMctUZ4AAU;
		}
		[CompilerGenerated]
		set
		{
			FgMctUZ4AAU = value;
		}
	}

	public int Mark
	{
		[CompilerGenerated]
		get
		{
			return wZ1ctLrSOMD;
		}
		[CompilerGenerated]
		set
		{
			wZ1ctLrSOMD = value;
		}
	}

	public int DiameterMm
	{
		[CompilerGenerated]
		get
		{
			return L20ctCeP3BO;
		}
		[CompilerGenerated]
		set
		{
			L20ctCeP3BO = value;
		}
	}

	public double SpacingMm
	{
		[CompilerGenerated]
		get
		{
			return KUrctiynenQ;
		}
		[CompilerGenerated]
		set
		{
			KUrctiynenQ = value;
		}
	}

	public double BarLengthMm
	{
		[CompilerGenerated]
		get
		{
			return UHactekCfq9;
		}
		[CompilerGenerated]
		set
		{
			UHactekCfq9 = value;
		}
	}

	public string LayerSide
	{
		[CompilerGenerated]
		get
		{
			return MrWctlvsBqi;
		}
		[CompilerGenerated]
		set
		{
			MrWctlvsBqi = value;
		}
	}

	public string ZoneRole
	{
		[CompilerGenerated]
		get
		{
			return MaBctMH95Z8;
		}
		[CompilerGenerated]
		set
		{
			MaBctMH95Z8 = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return xTact9Ur4Be;
		}
		[CompilerGenerated]
		set
		{
			xTact9Ur4Be = value;
		}
	}

	public bool ShowAutoTag
	{
		[CompilerGenerated]
		get
		{
			return keactxpS0FY;
		}
		[CompilerGenerated]
		set
		{
			keactxpS0FY = value;
		}
	}

	public List<StairPlanPoint> DotCenters
	{
		[CompilerGenerated]
		get
		{
			return sbSctmq8uZx;
		}
		[CompilerGenerated]
		set
		{
			sbSctmq8uZx = value;
		}
	}

	public List<StairPlanPoint> PickPoints
	{
		[CompilerGenerated]
		get
		{
			return OkactjZy3G6;
		}
		[CompilerGenerated]
		set
		{
			OkactjZy3G6 = value;
		}
	}

	public StairPlanPoint ShelfPoint
	{
		[CompilerGenerated]
		get
		{
			return ItfctN371nV;
		}
		[CompilerGenerated]
		set
		{
			ItfctN371nV = value;
		}
	}

	public bool CircleOnRight
	{
		[CompilerGenerated]
		get
		{
			return siLctcoJ0OE;
		}
		[CompilerGenerated]
		set
		{
			siLctcoJ0OE = value;
		}
	}

	public string SpecLabel => $"Ø{DiameterMm}a{(int)Math.Round(SpacingMm)}";

	internal static bool lhPVaCrLSVI6fpebPc6u()
	{
		return VbbfThrLyVDXQLUJ0lxq == null;
	}
}
