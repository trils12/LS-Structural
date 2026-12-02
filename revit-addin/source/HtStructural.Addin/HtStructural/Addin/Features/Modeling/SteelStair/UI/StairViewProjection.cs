using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairViewProjection
{
	[CompilerGenerated]
	private ViewProjectionFrame J1DeuF1X5YF;

	[CompilerGenerated]
	private ClipPlane? ryweuY2tD3j;

	[CompilerGenerated]
	private readonly List<ClipPlane> pcqeudML5TA = new List<ClipPlane>();

	[CompilerGenerated]
	private Func<StairPart, bool> LBYeupnfE8U;

	[CompilerGenerated]
	private Func<PartKind, bool> A6teutGRSmJ;

	internal static object mCuF2MQZHtowjDdUJpeS;

	public ViewProjectionFrame Frame
	{
		[CompilerGenerated]
		get
		{
			return J1DeuF1X5YF;
		}
		[CompilerGenerated]
		set
		{
			J1DeuF1X5YF = value;
		}
	}

	public ClipPlane? Cut
	{
		[CompilerGenerated]
		get
		{
			return ryweuY2tD3j;
		}
		[CompilerGenerated]
		set
		{
			ryweuY2tD3j = value;
		}
	}

	public List<ClipPlane> Limits
	{
		[CompilerGenerated]
		get
		{
			return pcqeudML5TA;
		}
	}

	public Func<StairPart, bool> Filter
	{
		[CompilerGenerated]
		get
		{
			return LBYeupnfE8U;
		}
		[CompilerGenerated]
		set
		{
			LBYeupnfE8U = value;
		}
	}

	public Func<PartKind, bool> HiddenFor
	{
		[CompilerGenerated]
		get
		{
			return A6teutGRSmJ;
		}
		[CompilerGenerated]
		set
		{
			A6teutGRSmJ = value;
		}
	}

	internal static bool if1ceQQZU1ToQiPfOqBw()
	{
		return mCuF2MQZHtowjDdUJpeS == null;
	}
}
