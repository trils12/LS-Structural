using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Foundation.CocVuong;

public sealed class SquarePileHitRegion
{
	[CompilerGenerated]
	private string uiwiq4PSUP6 = "";

	[CompilerGenerated]
	private double DTtiqoID6ws;

	[CompilerGenerated]
	private double gAOiqkJFsvL;

	[CompilerGenerated]
	private double jsViqA2MIws;

	[CompilerGenerated]
	private double NseiqFlhHHb;

	internal static object UTmynsQLUHTmQgK2hstA;

	public string GroupKey
	{
		[CompilerGenerated]
		get
		{
			return uiwiq4PSUP6;
		}
		[CompilerGenerated]
		set
		{
			uiwiq4PSUP6 = value;
		}
	}

	public double Left
	{
		[CompilerGenerated]
		get
		{
			return DTtiqoID6ws;
		}
		[CompilerGenerated]
		set
		{
			DTtiqoID6ws = value;
		}
	}

	public double Top
	{
		[CompilerGenerated]
		get
		{
			return gAOiqkJFsvL;
		}
		[CompilerGenerated]
		set
		{
			gAOiqkJFsvL = value;
		}
	}

	public double Right
	{
		[CompilerGenerated]
		get
		{
			return jsViqA2MIws;
		}
		[CompilerGenerated]
		set
		{
			jsViqA2MIws = value;
		}
	}

	public double Bottom
	{
		[CompilerGenerated]
		get
		{
			return NseiqFlhHHb;
		}
		[CompilerGenerated]
		set
		{
			NseiqFlhHHb = value;
		}
	}

	public bool Contains(double x, double y)
	{
		if (x < Math.Min(Left, Right) || !(x <= Math.Max(Left, Right)) || !(y >= Math.Min(Top, Bottom)))
		{
			return false;
		}
		return y <= Math.Max(Top, Bottom);
	}

	internal static bool zVRfelQLL2reSpnSFpGb()
	{
		return UTmynsQLUHTmQgK2hstA == null;
	}
}
