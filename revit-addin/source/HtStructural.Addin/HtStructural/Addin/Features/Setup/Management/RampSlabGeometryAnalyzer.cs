using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Slab;

namespace HtStructural.Addin.Features.Setup.Management;

public class RampSlabGeometryAnalyzer
{
	private readonly Document eyBiYJHm85H;

	private static object OkqIt3QiCAy0CSduRWIJ;

	public RampSlabGeometryAnalyzer(Document document_1)
	{
		eyBiYJHm85H = document_1;
	}

	public RampSlabGeometryInfo CVhiY3Mv1KR(Element element_0)
	{
		RampSlabGeometryInfo KMRRoPqSkXX = new RampSlabGeometryInfo();
		if (element_0 == null)
		{
			return KMRRoPqSkXX;
		}
		List<Solid> list = SlabGeometryHelper.V9KnF9ORWXd(element_0);
		List<Face> list2 = new List<Face>();
		foreach (Solid item in list)
		{
			if (item == null || item.Volume < 1E-06)
			{
				continue;
			}
			foreach (Face face in item.Faces)
			{
				try
				{
					if (face.ComputeNormal(new UV(0.5, 0.5)).Z > 0.05 && face.Area > 0.05)
					{
						list2.Add(face);
					}
				}
				catch
				{
				}
			}
		}
		if (list2.Count == 0)
		{
			return KMRRoPqSkXX;
		}
		List<XYZ> list3 = new List<XYZ>();
		foreach (Face item2 in list2)
		{
			foreach (EdgeArray edgeLoop in item2.EdgeLoops)
			{
				foreach (Edge item3 in edgeLoop)
				{
					Curve curve = item3.AsCurve();
					if (curve != null)
					{
						list3.Add(curve.GetEndPoint(0));
						list3.Add(curve.GetEndPoint(1));
					}
				}
			}
		}
		if (list3.Count >= 2)
		{
			XYZ xYZ = list3.OrderByDescending((XYZ p) => p.Z).First();
			XYZ xYZ2 = list3.OrderBy((XYZ p) => p.Z).First();
			XYZ e7tRo37u07A = XYZ.BasisX;
			if (xYZ.Z - xYZ2.Z > 0.03)
			{
				XYZ xYZ3 = new XYZ(xYZ2.X - xYZ.X, xYZ2.Y - xYZ.Y, 0.0);
				if (xYZ3.GetLength() > 0.05)
				{
					e7tRo37u07A = xYZ3.Normalize();
				}
			}
			else
			{
				double num = 0.0;
				foreach (Face item4 in list2)
				{
					foreach (EdgeArray edgeLoop2 in item4.EdgeLoops)
					{
						foreach (Edge item5 in edgeLoop2)
						{
							Curve curve2 = item5.AsCurve();
							if (curve2 != null && curve2.Length > num)
							{
								num = curve2.Length;
								XYZ xYZ4 = curve2.GetEndPoint(1) - curve2.GetEndPoint(0);
								XYZ xYZ5 = new XYZ(xYZ4.X, xYZ4.Y, 0.0);
								if (xYZ5.GetLength() > 0.05)
								{
									e7tRo37u07A = xYZ5.Normalize();
								}
							}
						}
					}
				}
			}
			KMRRoPqSkXX.TopFace = list2.OrderByDescending((Face f) => f.Area).First();
			KMRRoPqSkXX.Normal = KMRRoPqSkXX.TopFace.ComputeNormal(new UV(0.5, 0.5));
			KMRRoPqSkXX.LongDir = e7tRo37u07A;
			KMRRoPqSkXX.TransDir = XYZ.BasisZ.CrossProduct(e7tRo37u07A).Normalize();
			XYZ G9BRoZN5d89 = list3.OrderBy((XYZ p) => p.DotProduct(e7tRo37u07A)).FirstOrDefault() ?? XYZ.Zero;
			var list4 = list3.Select((XYZ p) => new
			{
				Pt = p,
				S = (p - G9BRoZN5d89).DotProduct(e7tRo37u07A),
				T = (p - G9BRoZN5d89).DotProduct(KMRRoPqSkXX.TransDir),
				Z = p.Z
			}).ToList();
			if (list4.Count >= 2)
			{
				list4.Min(p => p.S);
				list4.Max(p => p.S);
				double num2 = list4.Min(p => p.T);
				double num3 = list4.Max(p => p.T);
				double width = Math.Max(1.0, num3 - num2);
				KMRRoPqSkXX.Width = width;
				List<double> list5 = (from p in list4
					select p.S into result
					orderby result
					select result).ToList();
				List<double> list6 = new List<double>();
				double zOkRoRq09HL = 0.5;
				foreach (double item6 in list5)
				{
					if (list6.Count == 0 || Math.Abs(item6 - list6.Last()) > zOkRoRq09HL)
					{
						list6.Add(item6);
					}
				}
				double num4 = (num2 + num3) * 0.5;
				List<XYZ> list7 = new List<XYZ>();
				foreach (double s in list6)
				{
					double z = list4.Where(p => Math.Abs(p.S - s) <= zOkRoRq09HL).ToList().Average(p => p.Z);
					XYZ xYZ6 = G9BRoZN5d89 + e7tRo37u07A * s + KMRRoPqSkXX.TransDir * num4;
					list7.Add(new XYZ(xYZ6.X, xYZ6.Y, z));
				}
				if (list7.Count >= 2 && list7.First().Z < list7.Last().Z)
				{
					list7.Reverse();
					KMRRoPqSkXX.LongDir = -KMRRoPqSkXX.LongDir;
					KMRRoPqSkXX.TransDir = XYZ.BasisZ.CrossProduct(KMRRoPqSkXX.LongDir).Normalize();
				}
				KMRRoPqSkXX.Profile3DPoints = list7;
			}
			KMRRoPqSkXX.Supports = FWbiYZutNEQ(element_0);
			return KMRRoPqSkXX;
		}
		return KMRRoPqSkXX;
	}

	public List<Element> FWbiYZutNEQ(Element element_0)
	{
		List<Element> list = new List<Element>();
		if (element_0 != null)
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				Outline outline = new Outline(boundingBoxXYZ.Min - new XYZ(1.0, 1.0, 1.0), boundingBoxXYZ.Max + new XYZ(1.0, 1.0, 1.0));
				ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new List<BuiltInCategory>
				{
					BuiltInCategory.OST_StructuralFraming,
					BuiltInCategory.OST_Walls,
					BuiltInCategory.OST_Floors,
					BuiltInCategory.OST_StructuralFoundation
				});
				{
					foreach (Element item in new FilteredElementCollector(eyBiYJHm85H).WherePasses(filter).WherePasses(new BoundingBoxIntersectsFilter(outline)).WhereElementIsNotElementType()
						.ToElements())
					{
						if (item.Id != element_0.Id)
						{
							list.Add(item);
						}
					}
					return list;
				}
			}
			return list;
		}
		return list;
	}

	public static RampSlabProfile sEtiYPQidE1(List<XYZ> list_0, double double_0, double double_1, double double_2)
	{
		RampSlabProfile rampSlabProfile = new RampSlabProfile();
		int num = list_0.Count - 1;
		if (num >= 1)
		{
			rampSlabProfile.TopPolyline = new List<XYZ>(list_0);
			rampSlabProfile.Directions = new List<XYZ>();
			rampSlabProfile.Normals = new List<XYZ>();
			for (int i = 0; i < num; i++)
			{
				XYZ xYZ = (list_0[i + 1] - list_0[i]).Normalize();
				rampSlabProfile.Directions.Add(xYZ);
				XYZ item = new XYZ(xYZ.Z, 0.0, 0.0 - xYZ.X).Normalize();
				rampSlabProfile.Normals.Add(item);
			}
			rampSlabProfile.BottomPolyline = new List<XYZ>();
			rampSlabProfile.BottomPolyline.Add(list_0[0] + rampSlabProfile.Normals[0] * double_0);
			for (int j = 0; j < num - 1; j++)
			{
				XYZ xyz_ = list_0[j] + rampSlabProfile.Normals[j] * double_0;
				XYZ xYZ2 = list_0[j + 1] + rampSlabProfile.Normals[j + 1] * double_0;
				XYZ xYZ3 = Xg8iYREe5uZ(xyz_, rampSlabProfile.Directions[j], xYZ2, rampSlabProfile.Directions[j + 1]);
				rampSlabProfile.BottomPolyline.Add(xYZ3 ?? xYZ2);
			}
			rampSlabProfile.BottomPolyline.Add(list_0[num] + rampSlabProfile.Normals[num - 1] * double_0);
			rampSlabProfile.TopRebarPolyline = new List<XYZ>();
			rampSlabProfile.TopRebarPolyline.Add(list_0[0] + rampSlabProfile.Normals[0] * double_1);
			for (int k = 0; k < num - 1; k++)
			{
				XYZ xyz_2 = list_0[k] + rampSlabProfile.Normals[k] * double_1;
				XYZ xYZ4 = list_0[k + 1] + rampSlabProfile.Normals[k + 1] * double_1;
				XYZ xYZ5 = Xg8iYREe5uZ(xyz_2, rampSlabProfile.Directions[k], xYZ4, rampSlabProfile.Directions[k + 1]);
				rampSlabProfile.TopRebarPolyline.Add(xYZ5 ?? xYZ4);
			}
			rampSlabProfile.TopRebarPolyline.Add(list_0[num] + rampSlabProfile.Normals[num - 1] * double_1);
			double num2 = double_0 - double_2;
			rampSlabProfile.BottomRebarPolyline = new List<XYZ>();
			rampSlabProfile.BottomRebarPolyline.Add(list_0[0] + rampSlabProfile.Normals[0] * num2);
			for (int l = 0; l < num - 1; l++)
			{
				XYZ xyz_3 = list_0[l] + rampSlabProfile.Normals[l] * num2;
				XYZ xYZ6 = list_0[l + 1] + rampSlabProfile.Normals[l + 1] * num2;
				XYZ xYZ7 = Xg8iYREe5uZ(xyz_3, rampSlabProfile.Directions[l], xYZ6, rampSlabProfile.Directions[l + 1]);
				rampSlabProfile.BottomRebarPolyline.Add(xYZ7 ?? xYZ6);
			}
			rampSlabProfile.BottomRebarPolyline.Add(list_0[num] + rampSlabProfile.Normals[num - 1] * num2);
			return rampSlabProfile;
		}
		return rampSlabProfile;
	}

	public static XYZ Xg8iYREe5uZ(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double num = xyz_1.X * (0.0 - xyz_3.Z) - xyz_1.Z * (0.0 - xyz_3.X);
		if (Math.Abs(num) >= 1E-06)
		{
			double num2 = xyz_2.X - xyz_0.X;
			double num3 = xyz_2.Z - xyz_0.Z;
			double num4 = (num2 * (0.0 - xyz_3.Z) - num3 * (0.0 - xyz_3.X)) / num;
			return new XYZ(xyz_0.X + num4 * xyz_1.X, xyz_0.Y, xyz_0.Z + num4 * xyz_1.Z);
		}
		return xyz_2;
	}

	internal static bool x6dCQXQiitltXNe4kByx()
	{
		return OkqIt3QiCAy0CSduRWIJ == null;
	}
}
