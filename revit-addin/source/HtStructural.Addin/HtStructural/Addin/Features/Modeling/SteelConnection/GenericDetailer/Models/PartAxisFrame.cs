using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal sealed class PartAxisFrame
{
	[CompilerGenerated]
	private readonly V3 ReDMhzg0RAV;

	[CompilerGenerated]
	private readonly V3 AkHMwVukuI2;

	[CompilerGenerated]
	private readonly V3 TbfMwn2BaiZ;

	[CompilerGenerated]
	private readonly V3 PsSMwsjQUlf;

	[CompilerGenerated]
	private readonly V3 M8CMwHegmuO;

	internal static object rUghEDQ5qixcuLh5Itvw;

	public V3 Start
	{
		[CompilerGenerated]
		get
		{
			return ReDMhzg0RAV;
		}
	}

	public V3 End
	{
		[CompilerGenerated]
		get
		{
			return AkHMwVukuI2;
		}
	}

	public V3 Axis
	{
		[CompilerGenerated]
		get
		{
			return TbfMwn2BaiZ;
		}
	}

	public V3 Width
	{
		[CompilerGenerated]
		get
		{
			return PsSMwsjQUlf;
		}
	}

	public V3 Depth
	{
		[CompilerGenerated]
		get
		{
			return M8CMwHegmuO;
		}
	}

	public PartAxisFrame(V3 v3_5, V3 v3_6, V3 v3_7, V3 v3_8, V3 v3_9)
	{
		ReDMhzg0RAV = v3_5;
		AkHMwVukuI2 = v3_6;
		TbfMwn2BaiZ = v3_7;
		PsSMwsjQUlf = v3_8;
		M8CMwHegmuO = v3_9;
	}

	public static PartAxisFrame Create(HtPart part)
	{
		V3 v = mIcMhtjNccD(part.Start);
		V3 v2 = mIcMhtjNccD(part.End);
		V3 v3 = v2 - v;
		if (v3.Length >= 0.5)
		{
			V3 v4 = v3.Normalize();
			V3 v5 = V3.Cross((Math.Abs(V3.Dot(v4, V3.UnitZ)) >= 0.98) ? new V3(0.0, 1.0, 0.0) : V3.UnitZ, v4).Normalize();
			V3 v6 = V3.Cross(v4, v5).Normalize();
			double num = part.RotationDegrees * Math.PI / 180.0;
			V3 v7 = v5 * Math.Cos(num) + v6 * Math.Sin(num);
			V3 v3_ = v6 * Math.Cos(num) - v5 * Math.Sin(num);
			if (part.MirrorSection)
			{
				v7 = -v7;
			}
			return new PartAxisFrame(v, v2, v4, v7, v3_);
		}
		throw new ArgumentException("Part qua ngan: " + part.Id);
	}

	private static V3 mIcMhtjNccD(HtPoint3 htPoint3_0)
	{
		return new V3(htPoint3_0.X, htPoint3_0.Y, htPoint3_0.Z);
	}

	internal static bool l0qXoKQ5gMelJdLcuaZh()
	{
		return rUghEDQ5qixcuLh5Itvw == null;
	}
}
