using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal static class DirectShapeGeometryBuilder
{
	internal static object itsEODQWVtv8XUoWFGlb;

	public static DirectShapeGeometryResult NHWMHJIfjL1(PartSolid partSolid_0, object object_1)
	{
		if (partSolid_0 != null)
		{
			ElementId elementId_ = (ElementId)(object_1 ?? ElementId.InvalidElementId);
			DirectShapeGeometryResult directShapeGeometryResult2 = dXGMHD0dIrL(partSolid_0, elementId_, TessellatedShapeBuilderTarget.Solid, TessellatedShapeBuilderFallback.Abort);
			if (directShapeGeometryResult2 == null)
			{
				directShapeGeometryResult2 = dXGMHD0dIrL(partSolid_0, elementId_, TessellatedShapeBuilderTarget.AnyGeometry, TessellatedShapeBuilderFallback.Mesh);
				if (directShapeGeometryResult2 != null)
				{
					return directShapeGeometryResult2;
				}
				throw new System.InvalidOperationException("Khong tao duoc hinh hoc DirectShape cho part " + partSolid_0.PartId);
			}
			return directShapeGeometryResult2;
		}
		throw new System.ArgumentNullException("solid");
	}

	private static DirectShapeGeometryResult? dXGMHD0dIrL(PartSolid partSolid_0, ElementId elementId_0, TessellatedShapeBuilderTarget tessellatedShapeBuilderTarget_0, TessellatedShapeBuilderFallback tessellatedShapeBuilderFallback_0)
	{
		try
		{
			TessellatedShapeBuilder tessellatedShapeBuilder = new TessellatedShapeBuilder();
			int num = 0;
			foreach (var item in from x in partSolid_0.Faces.Select((SolidFace f, int idx) => new
				{
					Face = f,
					Group = ((idx < partSolid_0.SmoothGroups.Count) ? partSolid_0.SmoothGroups[idx] : 0)
				})
				group x by x.Group)
			{
				tessellatedShapeBuilder.OpenConnectedFaceSet(isSolid: true);
				foreach (var item2 in item)
				{
					SolidFace face = item2.Face;
					if (!XVFMHbkIhAD(face))
					{
						V3 normal = face.Normal;
						List<int> list = PolygonTriangulator.t5TTJK2G8mA(face);
						for (int num2 = 0; num2 + 2 < list.Count; num2 += 3)
						{
							V3 v = face.Vertices[list[num2]];
							V3 v2 = face.Vertices[list[num2 + 1]];
							V3 v3 = face.Vertices[list[num2 + 2]];
							if ((v2 - v).Length >= 0.001 && !((v3 - v2).Length < 0.001) && !((v - v3).Length < 0.001))
							{
								if (V3.Dot(V3.Cross(v2 - v, v3 - v), normal) < 0.0)
								{
									V3 v4 = v2;
									v2 = v3;
									v3 = v4;
								}
								tessellatedShapeBuilder.AddFace(new TessellatedFace(new List<XYZ>
								{
									TH5MHBtjKFt(v),
									TH5MHBtjKFt(v2),
									TH5MHBtjKFt(v3)
								}, elementId_0));
								num++;
							}
						}
					}
					else
					{
						tessellatedShapeBuilder.AddFace(new TessellatedFace(ABOMHvvox5p(face.Vertices), elementId_0));
						num++;
					}
				}
				tessellatedShapeBuilder.CloseConnectedFaceSet();
			}
			if (num != 0)
			{
				tessellatedShapeBuilder.Target = tessellatedShapeBuilderTarget_0;
				tessellatedShapeBuilder.Fallback = tessellatedShapeBuilderFallback_0;
				tessellatedShapeBuilder.Build();
				TessellatedShapeBuilderResult buildResult = tessellatedShapeBuilder.GetBuildResult();
				if (buildResult.Outcome != TessellatedShapeBuilderOutcome.Nothing)
				{
					IList<GeometryObject> geometricalObjects = buildResult.GetGeometricalObjects();
					if (geometricalObjects != null && geometricalObjects.Count != 0)
					{
						bool bool_ = true;
						foreach (GeometryObject item3 in geometricalObjects)
						{
							if (!(item3 is Solid { Volume: not (<=0.0) }))
							{
								bool_ = false;
							}
						}
						return new DirectShapeGeometryResult(geometricalObjects, bool_);
					}
					return null;
				}
				return null;
			}
			return null;
		}
		catch (Autodesk.Revit.Exceptions.ApplicationException)
		{
			return null;
		}
		catch (System.ArgumentException)
		{
			return null;
		}
	}

	private static bool XVFMHbkIhAD(SolidFace solidFace_0)
	{
		IList<V3> vertices = solidFace_0.Vertices;
		if (vertices.Count >= 3)
		{
			if (vertices.Count != 3)
			{
				V3 normal = solidFace_0.Normal;
				if (normal.Length >= 0.5)
				{
					V3 v = vertices[0];
					int num = 0;
					while (true)
					{
						if (num < vertices.Count)
						{
							if (!(Math.Abs(V3.Dot(vertices[num] - v, normal)) <= 0.05))
							{
								break;
							}
							V3 v2 = vertices[num];
							V3 v3 = vertices[(num + 1) % vertices.Count];
							V3 v4 = vertices[(num + 2) % vertices.Count];
							if (V3.Dot(V3.Cross(v3 - v2, v4 - v3), normal) >= -1E-06)
							{
								num++;
								continue;
							}
							return false;
						}
						return true;
					}
					return false;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static List<XYZ> ABOMHvvox5p(IList<V3> ilist_0)
	{
		List<XYZ> list = new List<XYZ>(ilist_0.Count);
		foreach (V3 item in ilist_0)
		{
			list.Add(TH5MHBtjKFt(item));
		}
		return list;
	}

	private static XYZ TH5MHBtjKFt(V3 v3_0)
	{
		return new XYZ(v3_0.X / 304.8, v3_0.Y / 304.8, v3_0.Z / 304.8);
	}

	internal static bool XUQjTrQWnvLGlZB1VgJK()
	{
		return itsEODQWVtv8XUoWFGlb == null;
	}
}
