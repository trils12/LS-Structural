using System;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public struct MemberAxisFrame
{
	public V3 gpue4YhomAV;

	public V3 Axis;

	public V3 U;

	public V3 V;

	public double Length;

	private static object rSNPtZQPv4FprZHM5skm;

	public V3 K8ce4AmbjpC(double double_0, double double_1, double double_2)
	{
		return gpue4YhomAV + U * double_0 + V * double_1 + Axis * double_2;
	}

	public PlaneFrame BGOe4FIcZe2()
	{
		return new PlaneFrame(gpue4YhomAV, U, V);
	}

	public static MemberAxisFrame Create(V3 start, V3 end, V3 upHint)
	{
		V3 v = (end - start).Normalize();
		V3 v2 = ((upHint.Length >= 1E-09) ? upHint.Normalize() : V3.UnitZ);
		V3 v3 = v2 - v * V3.Dot(v2, v);
		if (v3.Length < 1E-06)
		{
			v2 = ((!(Math.Abs(v.Z) <= 0.9)) ? V3.UnitX : V3.UnitZ);
			v3 = v2 - v * V3.Dot(v2, v);
		}
		v3 = v3.Normalize();
		V3 u = V3.Cross(v3, v).Normalize();
		return new MemberAxisFrame
		{
			gpue4YhomAV = start,
			Axis = v,
			U = u,
			V = v3,
			Length = (end - start).Length
		};
	}

	internal static bool RvLiReQPBWqfVjI1MhgY()
	{
		return rSNPtZQPv4FprZHM5skm == null;
	}
}
