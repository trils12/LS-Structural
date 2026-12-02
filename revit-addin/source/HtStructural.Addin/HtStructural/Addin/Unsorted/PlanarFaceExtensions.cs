using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Unsorted;

public static class PlanarFaceExtensions
{
	internal static object O6aOuewVx6Jktu2TQLfs;

	public static PlanarFace qLenA2dc0Pu(this XYZ xyz_0, List<PlanarFace> list_0, bool bool_0 = true)
	{
		PlanarFace result = null;
		List<PlanarFace> list = list_0.Where((PlanarFace f) => IsPerpendicular(f, xyz_0)).ToList();
		double num = 0.0;
		foreach (PlanarFace item in list)
		{
			if ((item.Reference == null) & bool_0)
			{
				continue;
			}
			XYZ source = cE2nAfgZl2p(item);
			if (Math.Abs(num) >= 1E-09)
			{
				double num2 = xyz_0.DotProduct(source);
				if (num2 < num)
				{
					result = item;
					num = num2;
				}
			}
			else
			{
				num = xyz_0.DotProduct(source);
				result = item;
			}
		}
		return result;
	}

	private static bool IsPerpendicular(PlanarFace face, XYZ vector)
	{
		XYZ faceNormal = face.FaceNormal;
		double length = vector.CrossProduct(faceNormal).GetLength();
		double length2 = vector.GetLength();
		double length3 = faceNormal.GetLength();
		if (!(length2 >= 1E-09) || !(length3 >= 1E-09))
		{
			return false;
		}
		return length / (length2 * length3) < 1E-09;
	}

	private static XYZ cE2nAfgZl2p(Face face_0)
	{
		Mesh mesh = face_0.Triangulate();
		IList<XYZ> list = new List<XYZ>();
		XYZ zero = XYZ.Zero;
		foreach (XYZ vertex in mesh.Vertices)
		{
			zero += vertex;
			list.Add(vertex);
		}
		return zero / list.Count;
	}

	internal static bool iu56LSwVmKHaMTCQJk3P()
	{
		return O6aOuewVx6Jktu2TQLfs == null;
	}
}
