using System;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public struct ViewProjectionFrame(V3 v3_1, V3 v3_2, V3 v3_3)
{
	public V3 Right = v3_1.Normalize();

	public V3 Up = v3_2.Normalize();

	public V3 HbqTD2L5dl6 = v3_3.Normalize();

	internal static object Eq00Lkrxgh1c14HfXT7b;

	public V2 Project(V3 p)
	{
		return new V2(V3.Dot(p, Right), V3.Dot(p, Up));
	}

	public double Depth(V3 p)
	{
		return V3.Dot(p, HbqTD2L5dl6);
	}

	public static ViewProjectionFrame RI3TD0Xx5id(double double_0, double double_1)
	{
		double num = double_0 * Math.PI / 180.0;
		double num2 = double_1 * Math.PI / 180.0;
		V3 v = -new V3(Math.Cos(num2) * Math.Cos(num), Math.Cos(num2) * Math.Sin(num), Math.Sin(num2));
		V3 v2 = V3.Cross(v, V3.UnitZ).Normalize();
		if (v2.Length < 0.5)
		{
			v2 = V3.UnitX;
		}
		V3 v3_ = V3.Cross(v2, v).Normalize();
		return new ViewProjectionFrame(v2, v3_, v);
	}

	internal static bool nAjAgJrxaxQgu655fOcE()
	{
		return Eq00Lkrxgh1c14HfXT7b == null;
	}
}
