using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class ProfileOutline2D
{
	[CompilerGenerated]
	private readonly List<List<Point>> rwCedqE7QPZ = new List<List<Point>>();

	[CompilerGenerated]
	private double DMHedgAVY3G;

	[CompilerGenerated]
	private double HI1edaHP3i1;

	internal static object TwcZGBQRD6vT6JDSfnix;

	public List<List<Point>> Loops
	{
		[CompilerGenerated]
		get
		{
			return rwCedqE7QPZ;
		}
	}

	public double OuterRadius
	{
		[CompilerGenerated]
		get
		{
			return DMHedgAVY3G;
		}
		[CompilerGenerated]
		set
		{
			DMHedgAVY3G = value;
		}
	}

	public double InnerRadius
	{
		[CompilerGenerated]
		get
		{
			return HI1edaHP3i1;
		}
		[CompilerGenerated]
		set
		{
			HI1edaHP3i1 = value;
		}
	}

	public bool IsCircular => OuterRadius > 1E-06;

	internal static bool CrYMmfQRbcNryjxyPQiD()
	{
		return TwcZGBQRD6vT6JDSfnix == null;
	}
}
