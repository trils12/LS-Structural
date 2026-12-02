using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

internal struct BeamPointCacheKey : IEquatable<BeamPointCacheKey>
{
	[CompilerGenerated]
	private readonly int D6MntTsNrmj;

	[CompilerGenerated]
	private readonly double nC9nt3pxRvp;

	[CompilerGenerated]
	private readonly double nSGntZCHC3c;

	[CompilerGenerated]
	private readonly double XP1ntPdMQOr;

	[CompilerGenerated]
	private readonly bool w8LntRUVjCy;

	internal static object AddXMZws9Wp6VkpT1jHC;

	public readonly int BeamId
	{
		[CompilerGenerated]
		get
		{
			return D6MntTsNrmj;
		}
	}

	public readonly double X
	{
		[CompilerGenerated]
		get
		{
			return nC9nt3pxRvp;
		}
	}

	public readonly double Y
	{
		[CompilerGenerated]
		get
		{
			return nSGntZCHC3c;
		}
	}

	public readonly double Z
	{
		[CompilerGenerated]
		get
		{
			return XP1ntPdMQOr;
		}
	}

	public readonly bool IsTop
	{
		[CompilerGenerated]
		get
		{
			return w8LntRUVjCy;
		}
	}

	public BeamPointCacheKey(ElementId elementId_0, XYZ xyz_0, bool bool_1)
	{
		D6MntTsNrmj = elementId_0.bqynAg4Pog4();
		nC9nt3pxRvp = Math.Round(xyz_0.X, 3);
		nSGntZCHC3c = Math.Round(xyz_0.Y, 3);
		XP1ntPdMQOr = Math.Round(xyz_0.Z, 3);
		w8LntRUVjCy = bool_1;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is BeamPointCacheKey other))
		{
			return false;
		}
		return Equals(other);
	}

	public bool Equals(BeamPointCacheKey other)
	{
		if (BeamId != other.BeamId || !(Math.Abs(X - other.X) < 0.001) || !(Math.Abs(Y - other.Y) < 0.001) || !(Math.Abs(Z - other.Z) < 0.001))
		{
			return false;
		}
		return IsTop == other.IsTop;
	}

	public override int GetHashCode()
	{
		return ((((1443685777 + BeamId.GetHashCode()) * -1521134295 + X.GetHashCode()) * -1521134295 + Y.GetHashCode()) * -1521134295 + Z.GetHashCode()) * -1521134295 + IsTop.GetHashCode();
	}

	internal static bool W0VXmWwsxnI3DKZTLYSh()
	{
		return AddXMZws9Wp6VkpT1jHC == null;
	}
}
