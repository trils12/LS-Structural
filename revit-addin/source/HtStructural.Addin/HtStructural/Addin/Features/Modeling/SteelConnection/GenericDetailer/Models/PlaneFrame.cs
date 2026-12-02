using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public struct PlaneFrame
{
	public V3 YEOTJeFBa5C;

	public V3 U;

	public V3 V;

	public V3 N;

	internal static object weIp1QrxR8Q6xbgfQ4uw;

	public PlaneFrame(V3 v3_1, V3 v3_2, V3 v3_3)
	{
		YEOTJeFBa5C = v3_1;
		U = v3_2.Normalize();
		V = (v3_3 - U * V3.Dot(v3_3, U)).Normalize();
		N = V3.Cross(U, V).Normalize();
	}

	public V3 cqHTJULi9s2(double double_0, double double_1, double double_2)
	{
		return YEOTJeFBa5C + U * double_0 + V * double_1 + N * double_2;
	}

	public V3 MI8TJL3O5W3(V2 v2_0, double double_0)
	{
		return cqHTJULi9s2(v2_0.X, v2_0.Y, double_0);
	}

	public V2 I60TJCK3bHL(V3 v3_1)
	{
		V3 a = v3_1 - YEOTJeFBa5C;
		return new V2(V3.Dot(a, U), V3.Dot(a, V));
	}

	public double WxuTJitwYNM(V3 v3_1)
	{
		return V3.Dot(v3_1 - YEOTJeFBa5C, N);
	}

	internal static bool PROIEQrxJ1CNXdGs5ERy()
	{
		return weIp1QrxR8Q6xbgfQ4uw == null;
	}
}
