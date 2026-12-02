using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public struct ClipPlane
{
	public V3 Normal;

	public double Value;

	internal static object Ad3CBDQZVICiF9uGjRKp;

	public ClipPlane(V3 v3_0, double double_0)
	{
		double length = v3_0.Length;
		Normal = ((length <= 1E-12) ? V3.UnitZ : (v3_0 / length));
		Value = ((length <= 1E-12) ? double_0 : (double_0 / length));
	}

	public static ClipPlane f61euoDCOGF(V3 v3_0, V3 v3_1)
	{
		V3 v = v3_1.Normalize();
		return new ClipPlane(v, V3.Dot(v3_0, v));
	}

	internal static bool KZY4YYQZnvoWyBJ3mBnC()
	{
		return Ad3CBDQZVICiF9uGjRKp == null;
	}
}
