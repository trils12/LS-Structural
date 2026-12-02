using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public class PartSolid
{
	private class FIvad5hPkegFbuyxfMZf
	{
		public V3 A;

		public V3 B;

		public List<int> jUfhPAF6HMS = new List<int>(2);

		internal static object lIrrtRyI050RVLmOrDKS;

		internal static bool OELnmgyI2fHHAvKetLd1()
		{
			return lIrrtRyI050RVLmOrDKS == null;
		}
	}

	[CompilerGenerated]
	private string mypTJWVkIjJ = string.Empty;

	[CompilerGenerated]
	private PartKind YW7TJ8yaB4F;

	[CompilerGenerated]
	private string L9QTJ5XqH7R = string.Empty;

	[CompilerGenerated]
	private readonly List<SolidFace> IryTJu3IbFi = new List<SolidFace>();

	[CompilerGenerated]
	private readonly List<int> DHPTJ15tYGS = new List<int>();

	private List<SolidEdge>? vYETJ7wXx5I;

	private List<SharedFaceEdge>? YNLTJOT6Orj;

	private static object LV5nDtrxfS1YK3vigMFO;

	public string PartId
	{
		[CompilerGenerated]
		get
		{
			return mypTJWVkIjJ;
		}
		[CompilerGenerated]
		set
		{
			mypTJWVkIjJ = value;
		}
	}

	public PartKind Kind
	{
		[CompilerGenerated]
		get
		{
			return YW7TJ8yaB4F;
		}
		[CompilerGenerated]
		set
		{
			YW7TJ8yaB4F = value;
		}
	}

	public string Tag
	{
		[CompilerGenerated]
		get
		{
			return L9QTJ5XqH7R;
		}
		[CompilerGenerated]
		set
		{
			L9QTJ5XqH7R = value;
		}
	}

	public List<SolidFace> Faces
	{
		[CompilerGenerated]
		get
		{
			return IryTJu3IbFi;
		}
	}

	public List<int> SmoothGroups
	{
		[CompilerGenerated]
		get
		{
			return DHPTJ15tYGS;
		}
	}

	public void vMZTJ2S4Chp(List<V3> list_4, int int_0 = 0)
	{
		if (list_4.Count >= 3)
		{
			Faces.Add(new SolidFace(list_4));
			SmoothGroups.Add(int_0);
			vYETJ7wXx5I = null;
			YNLTJOT6Orj = null;
		}
	}

	public void X6KTJfkpw3y(PartSolid partSolid_0, int int_0)
	{
		for (int i = 0; i < partSolid_0.Faces.Count; i++)
		{
			int num = partSolid_0.SmoothGroups[i];
			vMZTJ2S4Chp(new List<V3>(partSolid_0.Faces[i].Vertices), (num > 0) ? (num + int_0) : 0);
		}
	}

	public void viQTJIvH7Jj(out V3 v3_0, out V3 v3_1)
	{
		v3_0 = new V3(double.MaxValue, double.MaxValue, double.MaxValue);
		v3_1 = new V3(double.MinValue, double.MinValue, double.MinValue);
		foreach (SolidFace face in Faces)
		{
			foreach (V3 vertex in face.Vertices)
			{
				if (!(vertex.X >= v3_0.X))
				{
					v3_0.X = vertex.X;
				}
				if (!(vertex.Y >= v3_0.Y))
				{
					v3_0.Y = vertex.Y;
				}
				if (!(vertex.Z >= v3_0.Z))
				{
					v3_0.Z = vertex.Z;
				}
				if (!(vertex.X <= v3_1.X))
				{
					v3_1.X = vertex.X;
				}
				if (!(vertex.Y <= v3_1.Y))
				{
					v3_1.Y = vertex.Y;
				}
				if (vertex.Z > v3_1.Z)
				{
					v3_1.Z = vertex.Z;
				}
			}
		}
	}

	public List<SolidEdge> byVTJyQILRL()
	{
		if (vYETJ7wXx5I == null)
		{
			List<SolidEdge> list = new List<SolidEdge>();
			foreach (SharedFaceEdge item in MycTJSUZ9kr())
			{
				list.Add(new SolidEdge(item.A, item.B, !item.jTbTJ6yx2FT));
			}
			vYETJ7wXx5I = list;
			return list;
		}
		return vYETJ7wXx5I;
	}

	public List<SharedFaceEdge> MycTJSUZ9kr()
	{
		if (YNLTJOT6Orj == null)
		{
			Dictionary<string, FIvad5hPkegFbuyxfMZf> dictionary = new Dictionary<string, FIvad5hPkegFbuyxfMZf>();
			List<string> list = new List<string>();
			for (int i = 0; i < Faces.Count; i++)
			{
				List<V3> vertices = Faces[i].Vertices;
				for (int j = 0; j < vertices.Count; j++)
				{
					V3 v = vertices[j];
					V3 v2 = vertices[(j + 1) % vertices.Count];
					if (V3.Distance(v, v2) >= 1E-06)
					{
						string text = Key(v);
						string text2 = Key(v2);
						string text3 = ((string.CompareOrdinal(text, text2) >= 0) ? (text2 + "|" + text) : (text + "|" + text2));
						if (!dictionary.TryGetValue(text3, out var value))
						{
							value = (dictionary[text3] = new FIvad5hPkegFbuyxfMZf
							{
								A = v,
								B = v2
							});
							list.Add(text3);
						}
						value.jUfhPAF6HMS.Add(i);
					}
				}
			}
			List<SharedFaceEdge> list2 = new List<SharedFaceEdge>(list.Count);
			foreach (string item2 in list)
			{
				FIvad5hPkegFbuyxfMZf fIvad5hPkegFbuyxfMZf2 = dictionary[item2];
				SharedFaceEdge item = new SharedFaceEdge
				{
					A = fIvad5hPkegFbuyxfMZf2.A,
					B = fIvad5hPkegFbuyxfMZf2.B,
					F0 = fIvad5hPkegFbuyxfMZf2.jUfhPAF6HMS[0],
					F1 = ((fIvad5hPkegFbuyxfMZf2.jUfhPAF6HMS.Count <= 1) ? (-1) : fIvad5hPkegFbuyxfMZf2.jUfhPAF6HMS[1])
				};
				if (item.F1 >= 0)
				{
					int num = SmoothGroups[item.F0];
					int num2 = SmoothGroups[item.F1];
					if (num <= 0 || num != num2)
					{
						double num3 = V3.Dot(Faces[item.F0].Normal, Faces[item.F1].Normal);
						item.XJ7TJrZ3GWW = num3 >= 0.99985;
						item.jTbTJ6yx2FT = item.XJ7TJrZ3GWW;
					}
					else
					{
						item.jTbTJ6yx2FT = true;
						item.XJ7TJrZ3GWW = false;
					}
				}
				else
				{
					item.jTbTJ6yx2FT = false;
				}
				list2.Add(item);
			}
			YNLTJOT6Orj = list2;
			return list2;
		}
		return YNLTJOT6Orj;
	}

	private static string Key(V3 p)
	{
		long num = (long)Math.Round(p.X * 1000.0);
		long num2 = (long)Math.Round(p.Y * 1000.0);
		long num3 = (long)Math.Round(p.Z * 1000.0);
		return num + "," + num2 + "," + num3;
	}

	internal static bool QVOBD1rxIRnMWk6Hld5e()
	{
		return LV5nDtrxfS1YK3vigMFO == null;
	}
}
