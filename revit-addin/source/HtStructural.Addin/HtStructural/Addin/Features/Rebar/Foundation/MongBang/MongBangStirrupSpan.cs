using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

public class MongBangStirrupSpan : MongBangObservableObject
{
	[CompilerGenerated]
	private int uMvCESVJaxh;

	[CompilerGenerated]
	private double aLiCEWtmTyJ;

	[CompilerGenerated]
	private double JcvCE8X4UnH;

	private string HgPCE5QqgFh = "D8";

	private string TePCEuX9o2W = "Rải đều";

	private double TtgCE1kReT5 = 200.0;

	private double dvnCE7E2foI = 100.0;

	internal static object yWxuuEwpPKkx2QMiOYae;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return uMvCESVJaxh;
		}
		[CompilerGenerated]
		set
		{
			uMvCESVJaxh = value;
		}
	}

	public string Name => $"Nhịp {Index}";

	public double StartStation
	{
		[CompilerGenerated]
		get
		{
			return aLiCEWtmTyJ;
		}
		[CompilerGenerated]
		set
		{
			aLiCEWtmTyJ = value;
		}
	}

	public double EndStation
	{
		[CompilerGenerated]
		get
		{
			return JcvCE8X4UnH;
		}
		[CompilerGenerated]
		set
		{
			JcvCE8X4UnH = value;
		}
	}

	public double Length => Math.Max(0.0, EndStation - StartStation);

	public string Diameter
	{
		get
		{
			return HgPCE5QqgFh;
		}
		set
		{
			HgPCE5QqgFh = value;
			xrHCEcTLJ7U("Diameter");
		}
	}

	public string LayoutType
	{
		get
		{
			return TePCEuX9o2W;
		}
		set
		{
			TePCEuX9o2W = value;
			xrHCEcTLJ7U("LayoutType");
			xrHCEcTLJ7U("SpacingDisplay");
		}
	}

	public double Spacing
	{
		get
		{
			return TtgCE1kReT5;
		}
		set
		{
			TtgCE1kReT5 = value;
			xrHCEcTLJ7U("Spacing");
			xrHCEcTLJ7U("SpacingDisplay");
		}
	}

	public double SpacingDense
	{
		get
		{
			return dvnCE7E2foI;
		}
		set
		{
			dvnCE7E2foI = value;
			xrHCEcTLJ7U("SpacingDense");
			xrHCEcTLJ7U("SpacingDisplay");
		}
	}

	public string SpacingDisplay
	{
		get
		{
			if (LayoutType == "Rải đều")
			{
				return $"@{Spacing}";
			}
			return $"@{SpacingDense}/{Spacing}/{SpacingDense}";
		}
	}

	internal static bool do3QT5wpRRVs2MLZtcqM()
	{
		return yWxuuEwpPKkx2QMiOYae == null;
	}
}
