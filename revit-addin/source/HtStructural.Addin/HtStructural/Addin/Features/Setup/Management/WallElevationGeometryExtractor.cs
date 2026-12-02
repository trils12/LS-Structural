using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;
using HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;

namespace HtStructural.Addin.Features.Setup.Management;

public sealed class WallElevationGeometryExtractor
{
	private const double Tolerance = 1E-05;

	internal static object SMK16bwFLlJ2aTWGbnac;

	public WallElevationGeometry z3ZCSGHMUKU(Wall wall_0)
	{
		if (wall_0 != null)
		{
			Curve curve = ((wall_0.Location as LocationCurve) ?? throw new InvalidOperationException("Wall khong co LocationCurve hop le.")).Curve;
			XYZ BbjR9me7Gfj = curve.GetEndPoint(0);
			XYZ endPoint = curve.GetEndPoint(1);
			XYZ zIvR9jByq4V = (endPoint - BbjR9me7Gfj).Normalize();
			XYZ xYZ = XYZ.BasisZ.CrossProduct(zIvR9jByq4V).Normalize();
			if (wall_0.Orientation != null && wall_0.Orientation.DotProduct(xYZ) < 0.0)
			{
				xYZ = -xYZ;
			}
			double length = curve.Length;
			double width = wall_0.Width;
			Options options = new Options
			{
				ComputeReferences = true,
				DetailLevel = ViewDetailLevel.Fine,
				IncludeNonVisibleObjects = false
			};
			GeometryElement geometryElement = ((Element)wall_0).get_Geometry(options);
			if (!(geometryElement == null))
			{
				List<Solid> list = DRkCShgSuYL(geometryElement);
				if (list.Count == 0)
				{
					throw new InvalidOperationException("Khong tim thay Solid trong Wall.");
				}
				Solid solid = list.OrderByDescending((Solid s) => s.Volume).First();
				PlanarFace planarFace = null;
				double num = 0.0;
				foreach (Face face2 in solid.Faces)
				{
					if (face2 is PlanarFace planarFace2 && Math.Abs(planarFace2.FaceNormal.DotProduct(xYZ)) > 0.85 && planarFace2.Area > num)
					{
						num = planarFace2.Area;
						planarFace = planarFace2;
					}
				}
				WallElevationGeometry wallElevationGeometry = new WallElevationGeometry
				{
					WallElement = wall_0,
					WallOrigin = new XYZ(BbjR9me7Gfj.X, BbjR9me7Gfj.Y, 0.0),
					WallDir = zIvR9jByq4V,
					WallNormal = xYZ,
					Length = length,
					Thickness = width
				};
				foreach (Face face3 in solid.Faces)
				{
					if (face3.Reference == null)
					{
						continue;
					}
					if (!(face3 is PlanarFace planarFace3))
					{
						if (face3 is CylindricalFace || face3 is RuledFace)
						{
							wallElevationGeometry.TopConstraintFaces.Add(new ConstraintFaceInfo
							{
								Face = face3,
								Transform = Transform.Identity,
								HostElementId = wall_0.Id,
								HostBoundingBox = ((Element)wall_0).get_BoundingBox((View)null),
								IsFloorFace = false,
								Source = "WallTopCurved"
							});
						}
					}
					else if (!(planarFace3.FaceNormal.Z > 0.1) || Math.Abs(planarFace3.FaceNormal.DotProduct(xYZ)) >= 0.5)
					{
						if (planarFace3.FaceNormal.Z < -0.1 && Math.Abs(planarFace3.FaceNormal.DotProduct(xYZ)) < 0.5)
						{
							wallElevationGeometry.BottomConstraintFaces.Add(new ConstraintFaceInfo
							{
								Face = face3,
								Transform = Transform.Identity,
								HostElementId = wall_0.Id,
								HostBoundingBox = ((Element)wall_0).get_BoundingBox((View)null),
								IsFloorFace = false,
								Source = "WallBottom"
							});
						}
					}
					else
					{
						wallElevationGeometry.TopConstraintFaces.Add(new ConstraintFaceInfo
						{
							Face = face3,
							Transform = Transform.Identity,
							HostElementId = wall_0.Id,
							HostBoundingBox = ((Element)wall_0).get_BoundingBox((View)null),
							IsFloorFace = false,
							Source = "WallTop"
						});
					}
				}
				if (planarFace != null)
				{
					IList<CurveLoop> edgesAsCurveLoops = planarFace.GetEdgesAsCurveLoops();
					if (edgesAsCurveLoops != null && edgesAsCurveLoops.Count > 0)
					{
						CurveLoop curveLoop = edgesAsCurveLoops.OrderByDescending((CurveLoop l) => sRICSwc6Juu(l, BbjR9me7Gfj, zIvR9jByq4V)).FirstOrDefault();
						if (curveLoop != null)
						{
							foreach (Curve item in curveLoop)
							{
								wallElevationGeometry.ElevationBoundaryCurves.Add(item.CreateTransformed(Transform.Identity));
							}
							List<XYZ> list2 = new List<XYZ>();
							foreach (Curve item2 in curveLoop)
							{
								foreach (XYZ item3 in item2.Tessellate())
								{
									double x = (item3 - BbjR9me7Gfj).DotProduct(zIvR9jByq4V);
									double z = item3.Z;
									XYZ xYZ2 = new XYZ(x, z, 0.0);
									if (list2.Count == 0 || list2.Last().DistanceTo(xYZ2) > 1E-05)
									{
										list2.Add(xYZ2);
									}
								}
							}
							if (list2.Count > 1 && list2.First().DistanceTo(list2.Last()) <= 1E-05)
							{
								list2.RemoveAt(list2.Count - 1);
							}
							wallElevationGeometry.ElevationVertices2D = list2;
						}
					}
				}
				if (wallElevationGeometry.ElevationVertices2D.Count <= 0)
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)wall_0).get_BoundingBox((View)null);
					wallElevationGeometry.BaseZ = boundingBoxXYZ?.Min.Z ?? 0.0;
					wallElevationGeometry.TopZMax = boundingBoxXYZ?.Max.Z ?? (wallElevationGeometry.BaseZ + 3.0);
					wallElevationGeometry.IsProfileEdited = false;
				}
				else
				{
					wallElevationGeometry.BaseZ = wallElevationGeometry.ElevationVertices2D.Min((XYZ p) => p.Y);
					wallElevationGeometry.TopZMax = wallElevationGeometry.ElevationVertices2D.Max((XYZ p) => p.Y);
					if (wallElevationGeometry.ElevationBoundaryCurves.Count != 4)
					{
						wallElevationGeometry.IsProfileEdited = true;
					}
					else
					{
						bool flag = true;
						foreach (Curve elevationBoundaryCurf in wallElevationGeometry.ElevationBoundaryCurves)
						{
							if (elevationBoundaryCurf is Line line)
							{
								XYZ xYZ3 = (line.GetEndPoint(1) - line.GetEndPoint(0)).Normalize();
								double num2 = Math.Abs(xYZ3.DotProduct(zIvR9jByq4V));
								double num3 = Math.Abs(xYZ3.DotProduct(XYZ.BasisZ));
								if (num2 < 0.99 && !(num3 >= 0.99))
								{
									flag = false;
									break;
								}
								continue;
							}
							flag = false;
							break;
						}
						wallElevationGeometry.IsProfileEdited = !flag;
					}
				}
				return wallElevationGeometry;
			}
			throw new InvalidOperationException("Khong trich xuat duoc Geometry cua Wall.");
		}
		throw new ArgumentNullException("wall");
	}

	private static List<Solid> DRkCShgSuYL(GeometryElement geometryElement_0)
	{
		List<Solid> list = new List<Solid>();
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >0.0001 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						list.AddRange(DRkCShgSuYL(instanceGeometry));
					}
				}
			}
			else
			{
				list.Add(solid);
			}
		}
		return list;
	}

	private static double sRICSwc6Juu(CurveLoop curveLoop_0, XYZ xyz_0, XYZ xyz_1)
	{
		List<XYZ> list = new List<XYZ>();
		foreach (Curve item in curveLoop_0)
		{
			list.Add(item.GetEndPoint(0));
		}
		if (list.Count >= 3)
		{
			double num = 0.0;
			for (int i = 0; i < list.Count; i++)
			{
				XYZ xYZ = list[i];
				XYZ xYZ2 = list[(i + 1) % list.Count];
				double num2 = (xYZ - xyz_0).DotProduct(xyz_1);
				double z = xYZ.Z;
				double num3 = (xYZ2 - xyz_0).DotProduct(xyz_1);
				double z2 = xYZ2.Z;
				num += num2 * z2 - num3 * z;
			}
			return Math.Abs(num) * 0.5;
		}
		return 0.0;
	}

	internal static bool kLoFiDwFCYFQwQRAtS2v()
	{
		return SMK16bwFLlJ2aTWGbnac == null;
	}
}
