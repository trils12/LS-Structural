using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public class SolidFace
{
	[CompilerGenerated]
	private readonly List<V3> uoeTJbnSuJ2;

	[CompilerGenerated]
	private readonly V3 Nq6TJvxMLqo;

	public List<V3> Vertices
	{
		[CompilerGenerated]
		get
		{
			return uoeTJbnSuJ2;
		}
	}

	public V3 Normal
	{
		[CompilerGenerated]
		get
		{
			return Nq6TJvxMLqo;
		}
	}

	public SolidFace(List<V3> list_1)
	{
		uoeTJbnSuJ2 = list_1;
		Nq6TJvxMLqo = pWLTJDr1fdQ(list_1);
	}

	public static V3 pWLTJDr1fdQ(IList<V3> ilist_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		int count = ilist_0.Count;
		for (int i = 0; i < count; i++)
		{
			V3 v = ilist_0[i];
			V3 v2 = ilist_0[(i + 1) % count];
			num += (v.Y - v2.Y) * (v.Z + v2.Z);
			num2 += (v.Z - v2.Z) * (v.X + v2.X);
			num3 += (v.X - v2.X) * (v.Y + v2.Y);
		}
		return new V3(num, num2, num3).Normalize();
	}
}
