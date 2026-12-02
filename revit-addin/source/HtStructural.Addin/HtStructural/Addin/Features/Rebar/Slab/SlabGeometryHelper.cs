using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class SlabGeometryHelper
{
	internal static object uh4rpEwVGjOsE9my524w;

	public static List<CurveLoop> WQcnFeh6vSK(object object_1, Level level_0, List<Element> list_0, bool bool_0 = true)
	{
		List<Curve> list_1;
		return Ty4nFlxFTFn(object_1, level_0, list_0, 0.0, bool_0, out list_1);
	}

	public static List<CurveLoop> Ty4nFlxFTFn(object object_1, Level level_0, List<Element> list_0, double double_0, bool bool_0, out List<Curve> list_1)
	{
		List<CurveLoop> list = new List<CurveLoop>();
		list_1 = new List<Curve>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		BoundingBoxXYZ boundingBoxXYZ = null;
		foreach (Element item2 in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = item2.get_BoundingBox((View)null);
			if (boundingBoxXYZ2 != null)
			{
				if (boundingBoxXYZ != null)
				{
					boundingBoxXYZ.Min = new XYZ(Math.Min(boundingBoxXYZ.Min.X, boundingBoxXYZ2.Min.X), Math.Min(boundingBoxXYZ.Min.Y, boundingBoxXYZ2.Min.Y), Math.Min(boundingBoxXYZ.Min.Z, boundingBoxXYZ2.Min.Z));
					boundingBoxXYZ.Max = new XYZ(Math.Max(boundingBoxXYZ.Max.X, boundingBoxXYZ2.Max.X), Math.Max(boundingBoxXYZ.Max.Y, boundingBoxXYZ2.Max.Y), Math.Max(boundingBoxXYZ.Max.Z, boundingBoxXYZ2.Max.Z));
				}
				else
				{
					boundingBoxXYZ = new BoundingBoxXYZ();
					boundingBoxXYZ.Min = boundingBoxXYZ2.Min;
					boundingBoxXYZ.Max = boundingBoxXYZ2.Max;
				}
			}
		}
		if (boundingBoxXYZ != null)
		{
			double elevation = level_0.Elevation;
			double extrusionDist = 1.0;
			XYZ xYZ = new XYZ(boundingBoxXYZ.Min.X - 1.0, boundingBoxXYZ.Min.Y - 1.0, elevation);
			XYZ xYZ2 = new XYZ(boundingBoxXYZ.Max.X + 1.0, boundingBoxXYZ.Min.Y - 1.0, elevation);
			XYZ xYZ3 = new XYZ(boundingBoxXYZ.Max.X + 1.0, boundingBoxXYZ.Max.Y + 1.0, elevation);
			XYZ xYZ4 = new XYZ(boundingBoxXYZ.Min.X - 1.0, boundingBoxXYZ.Max.Y + 1.0, elevation);
			CurveLoop item = CurveLoop.Create(new List<Curve>
			{
				Line.CreateBound(xYZ, xYZ2),
				Line.CreateBound(xYZ2, xYZ3),
				Line.CreateBound(xYZ3, xYZ4),
				Line.CreateBound(xYZ4, xYZ)
			});
			Solid solid = GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { item }, XYZ.BasisZ.Negate(), extrusionDist);
			foreach (Element item3 in list_0)
			{
				if (item3.Category == null || item3.Category.Id.bqynAg4Pog4() != -2001320)
				{
					continue;
				}
				try
				{
					Curve curve = lGinFoDynPC(item3);
					if (!(curve != null))
					{
						continue;
					}
					double beamWidth = GetBeamWidth(item3);
					double beamHeight = GetBeamHeight(item3);
					foreach (Solid item4 in a71nFOaShGE(item3, curve, beamWidth, beamHeight, elevation, list_0))
					{
						if (item4 != null)
						{
							try
							{
								solid = BooleanOperationsUtils.ExecuteBooleanOperation(solid, item4, BooleanOperationsType.Difference);
							}
							catch
							{
							}
						}
					}
				}
				catch
				{
				}
			}
			try
			{
				foreach (Solid item5 in DHTnF8NrY0h(object_1, list_0, double_0, elevation, out list_1))
				{
					if (!(item5 != null))
					{
						continue;
					}
					bool flag = false;
					try
					{
						solid = pCKnFZhnIkM(solid, item5, elevation, bool_0: false);
						flag = true;
					}
					catch
					{
					}
					if (!flag)
					{
						try
						{
							solid = pCKnFZhnIkM(solid, item5, elevation, bool_0: true);
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
			}
			list.Clear();
			if (solid != null && solid.Volume > 0.0)
			{
				foreach (Face face in solid.Faces)
				{
					if (!(face is PlanarFace planarFace) || !(planarFace.FaceNormal.Z > 0.9) || !(Math.Abs(planarFace.Origin.Z - elevation) < 0.1))
					{
						continue;
					}
					bool flag2 = false;
					List<CurveLoop> list2 = new List<CurveLoop>();
					foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
					{
						List<Curve> list3 = new List<Curve>();
						foreach (Edge item6 in edgeLoop)
						{
							list3.Add(item6.AsCurve());
						}
						if (list3.Count <= 0)
						{
							continue;
						}
						try
						{
							CurveLoop curveLoop = CurveLoop.Create(list3);
							if (curveLoop.GetExactLength() > 0.1)
							{
								list2.Add(curveLoop);
							}
						}
						catch
						{
							CurveLoop curveLoop2 = n5hnFmhCpqs(list3);
							if (curveLoop2 != null && curveLoop2.GetExactLength() > 0.1)
							{
								list2.Add(curveLoop2);
							}
						}
					}
					foreach (CurveLoop item7 in list2)
					{
						foreach (Curve item8 in item7)
						{
							if (fNDnFMqO1qd(item8.GetEndPoint(0), boundingBoxXYZ) || fNDnFMqO1qd(item8.GetEndPoint(1), boundingBoxXYZ))
							{
								flag2 = true;
								break;
							}
						}
						if (flag2)
						{
							break;
						}
					}
					foreach (CurveLoop item9 in list2)
					{
						bool flag3 = false;
						foreach (Curve item10 in item9)
						{
							if (fNDnFMqO1qd(item10.GetEndPoint(0), boundingBoxXYZ) || fNDnFMqO1qd(item10.GetEndPoint(1), boundingBoxXYZ))
							{
								flag3 = true;
								break;
							}
						}
						if (!flag3 && (!flag2 || !bool_0) && MlenFwntWKU(item9) > 5.0)
						{
							list.Add(item9);
						}
					}
				}
			}
			return list;
		}
		return list;
	}

	private static bool fNDnFMqO1qd(XYZ xyz_0, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		double num = 0.01;
		double num2 = boundingBoxXYZ_0.Min.X - 1.0;
		double num3 = boundingBoxXYZ_0.Min.Y - 1.0;
		double num4 = boundingBoxXYZ_0.Max.X + 1.0;
		double num5 = boundingBoxXYZ_0.Max.Y + 1.0;
		if (!(Math.Abs(xyz_0.X - num2) >= num) || Math.Abs(xyz_0.X - num4) < num || Math.Abs(xyz_0.Y - num3) < num)
		{
			return true;
		}
		return Math.Abs(xyz_0.Y - num5) < num;
	}

	public static List<Solid> V9KnF9ORWXd(Element element_0)
	{
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine
		};
		return gsbnFxL5LNx(element_0.get_Geometry(options));
	}

	private static List<Solid> gsbnFxL5LNx(object object_1)
	{
		List<Solid> list = new List<Solid>();
		if (!((GeometryObject)object_1 == null))
		{
			foreach (GeometryObject item in (GeometryElement)object_1)
			{
				if (!(item is Solid solid))
				{
					if (item is GeometryInstance geometryInstance)
					{
						try
						{
							GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
							if (instanceGeometry != null)
							{
								foreach (GeometryObject item2 in instanceGeometry)
								{
									if (item2 is Solid { Volume: >0.0 } solid2)
									{
										list.Add(solid2);
									}
								}
							}
						}
						catch
						{
						}
						if (list.Count == 0)
						{
							try
							{
								foreach (Solid item3 in gsbnFxL5LNx(geometryInstance.GetSymbolGeometry()))
								{
									if (item3 != null && item3.Volume > 0.0)
									{
										try
										{
											list.Add(SolidUtils.CreateTransformed(item3, geometryInstance.Transform));
										}
										catch
										{
											list.Add(item3);
										}
									}
								}
							}
							catch
							{
							}
						}
					}
				}
				else if (solid.Volume > 0.0)
				{
					list.Add(solid);
				}
			}
			return list;
		}
		return list;
	}

	private static CurveLoop n5hnFmhCpqs(List<Curve> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return null;
		}
		List<Curve> list = MManFjaP9nF(list_0);
		if (list == null || list.Count == 0)
		{
			return null;
		}
		List<Curve> list2 = new List<Curve>();
		Curve curve = list[0];
		list2.Add(curve);
		XYZ endPoint = curve.GetEndPoint(1);
		for (int i = 1; i < list.Count; i++)
		{
			Curve curve2 = list[i];
			if (!curve2.GetEndPoint(0).IsAlmostEqualTo(endPoint, 1E-09))
			{
				Curve curve3 = MWvnFcpRha4(curve2, endPoint);
				if (curve3 == null)
				{
					return null;
				}
				curve2 = curve3;
			}
			list2.Add(curve2);
			endPoint = curve2.GetEndPoint(1);
		}
		XYZ endPoint2 = list2[0].GetEndPoint(0);
		if (!list2.Last().GetEndPoint(1).IsAlmostEqualTo(endPoint2, 1E-09))
		{
			Curve curve4 = hj8nFTPOKHK(list2.Last(), endPoint2);
			if (curve4 == null)
			{
				return null;
			}
			list2[list2.Count - 1] = curve4;
		}
		return CurveLoop.Create(list2);
	}

	private static List<Curve> MManFjaP9nF(List<Curve> list_0)
	{
		if (list_0.Count != 0)
		{
			List<Curve> list = new List<Curve>();
			List<Curve> list2 = new List<Curve>(list_0);
			Curve curve = list2[0];
			list.Add(curve);
			list2.RemoveAt(0);
			while (list2.Count > 0)
			{
				XYZ endPoint = curve.GetEndPoint(1);
				Curve curve2 = null;
				for (int i = 0; i < list2.Count; i++)
				{
					Curve curve3 = list2[i];
					if (!curve3.GetEndPoint(0).IsAlmostEqualTo(endPoint, 0.0001))
					{
						if (curve3.GetEndPoint(1).IsAlmostEqualTo(endPoint, 0.0001))
						{
							curve2 = curve3.CreateReversed();
							list2.RemoveAt(i);
							break;
						}
						continue;
					}
					curve2 = curve3;
					list2.RemoveAt(i);
					break;
				}
				if (!(curve2 != null))
				{
					return null;
				}
				list.Add(curve2);
				curve = curve2;
			}
			return list;
		}
		return new List<Curve>();
	}

	public static List<List<Curve>> w3YnFNMe9xV(List<Curve> list_0)
	{
		List<List<Curve>> list = new List<List<Curve>>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		List<Curve> list2 = new List<Curve>(list_0);
		while (list2.Count > 0)
		{
			List<Curve> list3 = new List<Curve>();
			Curve item = list2[0];
			list2.RemoveAt(0);
			list3.Add(item);
			bool flag = false;
			while (!flag && list2.Count > 0)
			{
				XYZ endPoint = list3[0].GetEndPoint(0);
				XYZ endPoint2 = list3[list3.Count - 1].GetEndPoint(1);
				if (!endPoint2.IsAlmostEqualTo(endPoint, 0.0001))
				{
					Curve curve = null;
					for (int i = 0; i < list2.Count; i++)
					{
						Curve curve2 = list2[i];
						if (!curve2.GetEndPoint(0).IsAlmostEqualTo(endPoint2, 0.0001))
						{
							if (curve2.GetEndPoint(1).IsAlmostEqualTo(endPoint2, 0.0001))
							{
								curve = curve2.CreateReversed();
								list2.RemoveAt(i);
								break;
							}
							continue;
						}
						curve = curve2;
						list2.RemoveAt(i);
						break;
					}
					if (!(curve != null))
					{
						break;
					}
					list3.Add(curve);
					continue;
				}
				flag = true;
				break;
			}
			if (list3.Count > 0)
			{
				list.Add(list3);
			}
		}
		return list;
	}

	private static Curve MWvnFcpRha4(Curve curve_0, XYZ xyz_0)
	{
		XYZ endPoint = curve_0.GetEndPoint(1);
		if (xyz_0.IsAlmostEqualTo(endPoint))
		{
			return null;
		}
		if (!(curve_0 is Line))
		{
			if (!(curve_0 is Arc arc))
			{
				return Line.CreateBound(xyz_0, endPoint);
			}
			XYZ pointOnArc = arc.Evaluate(0.5, normalized: true);
			try
			{
				return Arc.Create(xyz_0, endPoint, pointOnArc);
			}
			catch
			{
				return Line.CreateBound(xyz_0, endPoint);
			}
		}
		return Line.CreateBound(xyz_0, endPoint);
	}

	private static Curve hj8nFTPOKHK(Curve curve_0, XYZ xyz_0)
	{
		XYZ endPoint = curve_0.GetEndPoint(0);
		if (endPoint.IsAlmostEqualTo(xyz_0))
		{
			return null;
		}
		if (!(curve_0 is Line))
		{
			if (curve_0 is Arc arc)
			{
				XYZ pointOnArc = arc.Evaluate(0.5, normalized: true);
				try
				{
					return Arc.Create(endPoint, xyz_0, pointOnArc);
				}
				catch
				{
					return Line.CreateBound(endPoint, xyz_0);
				}
			}
			return Line.CreateBound(endPoint, xyz_0);
		}
		return Line.CreateBound(endPoint, xyz_0);
	}

	private static XYZ BlQnF3aXwgL(Face face_0)
	{
		BoundingBoxUV boundingBox = face_0.GetBoundingBox();
		UV point = (boundingBox.Min + boundingBox.Max) / 2.0;
		return face_0.ComputeNormal(point);
	}

	private static Solid pCKnFZhnIkM(Solid solid_0, Solid solid_1, double double_0, bool bool_0)
	{
		Solid solid = solid_0;
		List<CurveLoop> list = new List<CurveLoop>();
		foreach (Face face in solid_1.Faces)
		{
			if (!(Math.Abs(BlQnF3aXwgL(face).Z) > 0.1))
			{
				continue;
			}
			foreach (EdgeArray edgeLoop in face.EdgeLoops)
			{
				List<Curve> list2 = new List<Curve>();
				foreach (Edge item2 in edgeLoop)
				{
					List<Curve> collection = qPGnFPifHyB(item2.AsCurve(), double_0, bool_0);
					list2.AddRange(collection);
				}
				if (list2.Count <= 0)
				{
					continue;
				}
				try
				{
					CurveLoop curveLoop = CurveLoop.Create(list2);
					if (curveLoop.GetExactLength() > 0.1)
					{
						list.Add(curveLoop);
					}
				}
				catch
				{
					CurveLoop curveLoop2 = n5hnFmhCpqs(list2);
					if (curveLoop2 != null)
					{
						list.Add(curveLoop2);
					}
				}
			}
		}
		foreach (CurveLoop item3 in list)
		{
			CurveLoop item = CurveLoop.Create(item3.Select((Curve c) => c.CreateTransformed(Transform.CreateTranslation(new XYZ(0.0, 0.0, 10.0)))).ToList());
			Solid solid2 = GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { item }, XYZ.BasisZ.Negate(), 20.0);
			solid = BooleanOperationsUtils.ExecuteBooleanOperation(solid, solid2, BooleanOperationsType.Difference);
		}
		return solid;
	}

	private static List<Curve> qPGnFPifHyB(object object_1, double double_0, bool bool_0 = false)
	{
		List<Curve> list = new List<Curve>();
		if (!((GeometryObject)object_1 == null))
		{
			if (!(object_1 is Line))
			{
				if (!(object_1 is Arc arc) || bool_0)
				{
					IList<XYZ> list2 = ((Curve)object_1).Tessellate();
					if (list2.Count >= 2)
					{
						for (int i = 0; i < list2.Count - 1; i++)
						{
							XYZ xYZ = list2[i];
							XYZ xYZ2 = list2[i + 1];
							XYZ xYZ3 = new XYZ(xYZ.X, xYZ.Y, double_0);
							XYZ xYZ4 = new XYZ(xYZ2.X, xYZ2.Y, double_0);
							if (!xYZ3.IsAlmostEqualTo(xYZ4))
							{
								list.Add(Line.CreateBound(xYZ3, xYZ4));
							}
						}
						return list;
					}
					return list;
				}
				XYZ endPoint = arc.GetEndPoint(0);
				XYZ endPoint2 = arc.GetEndPoint(1);
				XYZ xYZ5 = arc.Evaluate(0.5, normalized: true);
				XYZ xYZ6 = new XYZ(endPoint.X, endPoint.Y, double_0);
				XYZ xYZ7 = new XYZ(endPoint2.X, endPoint2.Y, double_0);
				XYZ pointOnArc = new XYZ(xYZ5.X, xYZ5.Y, double_0);
				if (!xYZ6.IsAlmostEqualTo(xYZ7))
				{
					try
					{
						list.Add(Arc.Create(xYZ6, xYZ7, pointOnArc));
					}
					catch
					{
						list.Add(Line.CreateBound(xYZ6, xYZ7));
					}
				}
				return list;
			}
			XYZ endPoint3 = ((Curve)object_1).GetEndPoint(0);
			XYZ endPoint4 = ((Curve)object_1).GetEndPoint(1);
			XYZ xYZ8 = new XYZ(endPoint3.X, endPoint3.Y, double_0);
			XYZ xYZ9 = new XYZ(endPoint4.X, endPoint4.Y, double_0);
			if (!xYZ8.IsAlmostEqualTo(xYZ9))
			{
				list.Add(Line.CreateBound(xYZ8, xYZ9));
			}
			return list;
		}
		return list;
	}

	public static DimDirection shZnFRm6tHB(XYZ xyz_0)
	{
		List<double> list = new List<double>
		{
			Math.Abs(xyz_0.X),
			Math.Abs(xyz_0.Y),
			Math.Abs(xyz_0.Z)
		};
		return (DimDirection)list.IndexOf(list.Max());
	}

	public static bool r17nFJqEbwi(XYZ xyz_0)
	{
		if (!(Math.Round(xyz_0.X, 1) >= 0.0) || Math.Round(xyz_0.Y, 1) < 0.0)
		{
			return true;
		}
		return Math.Round(xyz_0.Z, 1) < 0.0;
	}

	public static XYZ K8AnFDobPfu(XYZ xyz_0, DimDirectionInfo dimDirectionInfo_0, double double_0, int int_0)
	{
		if (dimDirectionInfo_0.ViewDirDigit != dimDirectionInfo_0.DirectionDigit || dimDirectionInfo_0.DirectionDigit >= 0)
		{
			double_0 *= (double)(int_0 * -1);
		}
		else
		{
			double_0 *= (double)int_0;
			if (dimDirectionInfo_0.ViewDirDir != DimDirection.Z && (dimDirectionInfo_0.ViewRightDigit < 0 || dimDirectionInfo_0.ViewUpDigit < 0))
			{
				double_0 *= (double)((dimDirectionInfo_0.ViewRightDigit == dimDirectionInfo_0.ViewUpDigit) ? 1 : (-1));
			}
		}
		return ODAnFv5HY4s(xyz_0, double_0, dimDirectionInfo_0.Direction);
	}

	public static XYZ dJxnFb1b43v(XYZ xyz_0, DimDirectionInfo dimDirectionInfo_0, double double_0, double double_1, int int_0)
	{
		if (dimDirectionInfo_0.ViewDirDigit != dimDirectionInfo_0.DirectionDigit || dimDirectionInfo_0.DirectionDigit >= 0)
		{
			double_0 *= (double)(int_0 * -1);
		}
		else
		{
			double_0 *= (double)int_0;
			if (dimDirectionInfo_0.ViewDirDir != DimDirection.Z && (dimDirectionInfo_0.ViewRightDigit < 0 || dimDirectionInfo_0.ViewUpDigit < 0))
			{
				double_0 *= (double)((dimDirectionInfo_0.ViewRightDigit == dimDirectionInfo_0.ViewUpDigit) ? 1 : (-1));
			}
		}
		if (dimDirectionInfo_0.Direction.Z < 0.0)
		{
			double_0 *= -1.0;
		}
		XYZ xyz_1 = eAinFGrMHOV(dimDirectionInfo_0.Direction, dimDirectionInfo_0.ViewDir);
		return KWRnFB9GNeZ(xyz_0, double_0, double_1, dimDirectionInfo_0.Direction, xyz_1);
	}

	private static XYZ ODAnFv5HY4s(XYZ xyz_0, double double_0, XYZ xyz_1)
	{
		return new XYZ(xyz_0.X + double_0 * xyz_1.X, xyz_0.Y + double_0 * xyz_1.Y, xyz_0.Z + double_0 * xyz_1.Z);
	}

	private static XYZ KWRnFB9GNeZ(XYZ xyz_0, double double_0, double double_1, XYZ xyz_1, XYZ xyz_2)
	{
		xyz_0 = ODAnFv5HY4s(xyz_0, double_0, xyz_1);
		xyz_0 = ODAnFv5HY4s(xyz_0, double_1, xyz_2);
		return xyz_0;
	}

	private static XYZ eAinFGrMHOV(XYZ xyz_0, XYZ xyz_1)
	{
		double x = xyz_0.Y * xyz_1.Z + xyz_1.Y * xyz_0.Z;
		double y = 0.0 - (xyz_0.X * xyz_1.Z + xyz_0.Z * xyz_1.X);
		double z = Math.Abs(xyz_0.X * xyz_1.Y) + Math.Abs(xyz_0.Y * xyz_1.X);
		return new XYZ(x, y, z);
	}

	public static List<CurveLoop> WPxnFh1xK0x(object object_1, List<Element> list_0)
	{
		List<CurveLoop> list = new List<CurveLoop>();
		foreach (Element item in list_0)
		{
			if (!(item is Floor))
			{
				continue;
			}
			foreach (Solid item2 in V9KnF9ORWXd(item))
			{
				if (item2 == null)
				{
					continue;
				}
				foreach (Face face in item2.Faces)
				{
					if (!(face is PlanarFace planarFace) || !(planarFace.FaceNormal.Z > 0.9))
					{
						continue;
					}
					List<Tuple<CurveLoop, double>> list2 = new List<Tuple<CurveLoop, double>>();
					foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
					{
						List<Curve> list3 = new List<Curve>();
						foreach (Edge item3 in edgeLoop)
						{
							list3.Add(item3.AsCurve());
						}
						try
						{
							CurveLoop curveLoop = CurveLoop.Create(list3);
							if (curveLoop.IsOpen())
							{
								curveLoop = n5hnFmhCpqs(list3);
							}
							if (curveLoop != null && !curveLoop.IsOpen())
							{
								list2.Add(new Tuple<CurveLoop, double>(curveLoop, MlenFwntWKU(curveLoop)));
							}
						}
						catch
						{
						}
					}
					if (list2.Count > 1)
					{
						list2.Sort((Tuple<CurveLoop, double> a, Tuple<CurveLoop, double> b) => b.Item2.CompareTo(a.Item2));
						for (int num = 1; num < list2.Count; num++)
						{
							list.Add(list2[num].Item1);
						}
					}
				}
			}
		}
		return list;
	}

	private static double MlenFwntWKU(CurveLoop curveLoop_0)
	{
		double num = 0.0;
		List<XYZ> list = new List<XYZ>();
		foreach (Curve item in curveLoop_0)
		{
			list.Add(item.GetEndPoint(0));
		}
		int index = list.Count - 1;
		for (int i = 0; i < list.Count; i++)
		{
			num += (list[index].X + list[i].X) * (list[index].Y - list[i].Y);
			index = i;
		}
		return Math.Abs(num / 2.0);
	}

	public static Face xysnFQ7P9uY(Solid solid_0, XYZ xyz_0)
	{
		Face result = null;
		double num = -1.0;
		foreach (Face face in solid_0.Faces)
		{
			if (face is PlanarFace planarFace)
			{
				double num2 = planarFace.FaceNormal.DotProduct(xyz_0);
				if (num2 > num)
				{
					num = num2;
					result = face;
				}
			}
		}
		if (num <= 0.5)
		{
			return null;
		}
		return result;
	}

	public static bool mLLnF6i8R1h(double double_0, double double_1, List<(double, double)> list_0)
	{
		if (list_0 == null || list_0.Count < 3)
		{
			return false;
		}
		bool flag = false;
		int num = 0;
		int index = list_0.Count - 1;
		while (num < list_0.Count)
		{
			if (list_0[num].Item2 > double_1 != list_0[index].Item2 > double_1 && double_0 < (list_0[index].Item1 - list_0[num].Item1) * (double_1 - list_0[num].Item2) / (list_0[index].Item2 - list_0[num].Item2) + list_0[num].Item1)
			{
				flag = !flag;
			}
			index = num++;
		}
		return flag;
	}

	public static double duMnFrMNSX2(List<(double, double)> list_0)
	{
		if (list_0 == null || list_0.Count < 3)
		{
			return double.MaxValue;
		}
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		foreach (var item in list_0)
		{
			if (!(item.Item1 >= num))
			{
				(num, _) = item;
			}
			if (!(item.Item1 <= num2))
			{
				(num2, _) = item;
			}
			if (!(item.Item2 >= num3))
			{
				num3 = item.Item2;
			}
			if (item.Item2 > num4)
			{
				num4 = item.Item2;
			}
		}
		return Math.Max(num2 - num, num4 - num3);
	}

	public static bool niunFX1X3Lb(List<(double, double)> list_0, List<(double, double)> list_1, double double_0 = 30.0)
	{
		if (list_0 == null || list_1 == null || list_0.Count < 3 || list_1.Count < 3)
		{
			return false;
		}
		double num = list_0.Min(((double X, double Y) p) => p.X);
		double num2 = list_0.Max(((double X, double Y) p) => p.X);
		double num3 = list_0.Min(((double X, double Y) p) => p.Y);
		double num4 = list_0.Max(((double X, double Y) p) => p.Y);
		double num5 = list_1.Min(((double X, double Y) p) => p.X);
		double num6 = list_1.Max(((double X, double Y) p) => p.X);
		double num7 = list_1.Min(((double X, double Y) p) => p.Y);
		double num8 = list_1.Max(((double X, double Y) p) => p.Y);
		if (Math.Abs(num - num5) > double_0 || !(Math.Abs(num2 - num6) <= double_0) || !(Math.Abs(num3 - num7) <= double_0))
		{
			return false;
		}
		return Math.Abs(num4 - num8) <= double_0;
	}

	public static List<List<(double, double)>> RcWnF0txMoQ(object object_1, double double_0, double double_1)
	{
		List<List<(double, double)>> list = new List<List<(double, double)>>();
		try
		{
			if (((Opening)object_1).BoundaryCurves != null && ((Opening)object_1).BoundaryCurves.Size > 0)
			{
				List<Curve> list2 = new List<Curve>();
				foreach (Curve boundaryCurf in ((Opening)object_1).BoundaryCurves)
				{
					list2.Add(boundaryCurf);
				}
				foreach (List<Curve> item in w3YnFNMe9xV(list2))
				{
					if (YWSnF2uuGTM(item))
					{
						List<(double, double)> list3 = new List<(double, double)>();
						foreach (Curve item2 in item)
						{
							list3.AddRange(sVInFIRuNdZ(item2, double_0, double_1));
						}
						vn6nFfwikPd(list, list3);
					}
					else
					{
						LogHelper.Log($"  [OPENING] Id={((Element)object_1).Id}: bo qua 1 loop HO tu BoundaryCurves ({item.Count} curves).");
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log($"  [OPENING] Id={((Element)object_1).Id}: loi doc BoundaryCurves: {ex.Message}");
		}
		if (list.Count == 0)
		{
			try
			{
				foreach (Solid item3 in V9KnF9ORWXd((Element)object_1))
				{
					if (item3 == null || item3.Volume < 0.0001)
					{
						continue;
					}
					foreach (Face face in item3.Faces)
					{
						if (!(face is PlanarFace planarFace) || !(planarFace.FaceNormal.Z > 0.7))
						{
							continue;
						}
						foreach (CurveLoop edgesAsCurveLoop in planarFace.GetEdgesAsCurveLoops())
						{
							List<(double, double)> list4 = new List<(double, double)>();
							foreach (Curve item4 in edgesAsCurveLoop)
							{
								list4.AddRange(sVInFIRuNdZ(item4, double_0, double_1));
							}
							vn6nFfwikPd(list, list4);
						}
					}
					item3.Dispose();
				}
			}
			catch (Exception ex2)
			{
				LogHelper.Log($"  [OPENING] Id={((Element)object_1).Id}: loi doc Solid: {ex2.Message}");
			}
		}
		if (list.Count == 0)
		{
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					LogHelper.Log($"  [OPENING] Id={((Element)object_1).Id}: KHONG trich xuat duoc hinh hoc (khong co BoundaryCurves, Solid, BBox).");
				}
				else
				{
					double num = boundingBoxXYZ.Min.X.swCnd3aqcXu() - double_0;
					double num2 = boundingBoxXYZ.Max.X.swCnd3aqcXu() - double_0;
					double num3 = boundingBoxXYZ.Min.Y.swCnd3aqcXu() - double_1;
					double num4 = boundingBoxXYZ.Max.Y.swCnd3aqcXu() - double_1;
					list.Add(new List<(double, double)>
					{
						(num, num3),
						(num2, num3),
						(num2, num4),
						(num, num4)
					});
					LogHelper.Log($"  [OPENING] Id={((Element)object_1).Id}: dung FALLBACK bounding box ({num2 - num:F0}x{num4 - num3:F0}mm).");
				}
			}
			catch (Exception ex3)
			{
				LogHelper.Log($"  [OPENING] Id={((Element)object_1).Id}: loi doc BoundingBox: {ex3.Message}");
			}
		}
		return list;
	}

	private static bool YWSnF2uuGTM(List<Curve> list_0)
	{
		if (list_0 == null || list_0.Count < 3)
		{
			return false;
		}
		XYZ endPoint = list_0[0].GetEndPoint(0);
		XYZ endPoint2 = list_0[list_0.Count - 1].GetEndPoint(1);
		return endPoint.DistanceTo(endPoint2) < 1.0.UkxndTOb2wG();
	}

	private static void vn6nFfwikPd(List<List<(double, double)>> list_0, List<(double, double)> list_1)
	{
		if (list_1 == null || list_1.Count < 3 || !(YCRnFWy9uFo(list_1) >= 1000.0))
		{
			return;
		}
		foreach (List<(double, double)> item in list_0)
		{
			if (niunFX1X3Lb(item, list_1))
			{
				return;
			}
		}
		list_0.Add(list_1);
	}

	private static List<(double, double)> sVInFIRuNdZ(Curve curve_0, double double_0, double double_1, double double_2 = 50.0)
	{
		List<(double, double)> list = new List<(double, double)>();
		if (!(curve_0 is Arc) && !(curve_0 is Ellipse) && !(curve_0 is NurbSpline) && !(curve_0 is HermiteSpline))
		{
			XYZ endPoint = curve_0.GetEndPoint(0);
			list.Add((endPoint.X.swCnd3aqcXu() - double_0, endPoint.Y.swCnd3aqcXu() - double_1));
		}
		else
		{
			double num = curve_0.ApproximateLength.swCnd3aqcXu();
			int num2 = Math.Max(2, (int)(num / double_2));
			double endParameter = curve_0.GetEndParameter(0);
			double endParameter2 = curve_0.GetEndParameter(1);
			for (int i = 0; i < num2; i++)
			{
				double parameter = endParameter + (endParameter2 - endParameter) * (double)i / (double)num2;
				XYZ xYZ = curve_0.Evaluate(parameter, normalized: false);
				list.Add((xYZ.X.swCnd3aqcXu() - double_0, xYZ.Y.swCnd3aqcXu() - double_1));
			}
		}
		return list;
	}

	public static List<(double, double)> dq0nFydUwqV(List<(double, double)> list_0, double double_0, double double_1, double double_2, double double_3)
	{
		List<(double, double)> list = new List<(double, double)>(list_0);
		if (list_0.Count >= 3)
		{
			list = b9TnFS6sV6Q(list, ((double X, double Y) p) => p.X >= double_0, ((double X, double Y) p1, (double X, double Y) p2) =>
			{
				double num = p2.X - p1.X;
				if (Math.Abs(num) >= 1E-09)
				{
					double num2 = (double_0 - p1.X) / num;
					return (double_0, p1.Y + num2 * (p2.Y - p1.Y));
				}
				return (double_0, p1.Y);
			});
			list = b9TnFS6sV6Q(list, ((double X, double Y) p) => p.X <= double_2, ((double X, double Y) p1, (double X, double Y) p2) =>
			{
				double num = p2.X - p1.X;
				if (Math.Abs(num) >= 1E-09)
				{
					double num2 = (double_2 - p1.X) / num;
					return (double_2, p1.Y + num2 * (p2.Y - p1.Y));
				}
				return (double_2, p1.Y);
			});
			list = b9TnFS6sV6Q(list, ((double X, double Y) p) => p.Y >= double_1, ((double X, double Y) p1, (double X, double Y) p2) =>
			{
				double num = p2.Y - p1.Y;
				if (Math.Abs(num) >= 1E-09)
				{
					double num2 = (double_1 - p1.Y) / num;
					return (p1.X + num2 * (p2.X - p1.X), double_1);
				}
				return (p1.X, double_1);
			});
			return b9TnFS6sV6Q(list, ((double X, double Y) p) => p.Y <= double_3, ((double X, double Y) p1, (double X, double Y) p2) =>
			{
				double num = p2.Y - p1.Y;
				if (Math.Abs(num) >= 1E-09)
				{
					double num2 = (double_3 - p1.Y) / num;
					return (p1.X + num2 * (p2.X - p1.X), double_3);
				}
				return (p1.X, double_3);
			});
		}
		return list;
	}

	private static List<(double, double)> b9TnFS6sV6Q(List<(double, double)> list_0, Func<(double, double), bool> func_0, Func<(double, double), (double, double), (double, double)> func_1)
	{
		List<(double, double)> list = new List<(double, double)>();
		if (list_0.Count != 0)
		{
			(double, double) tuple = list_0.Last();
			{
				foreach (var item in list_0)
				{
					if (!func_0(item))
					{
						if (func_0(tuple))
						{
							list.Add(func_1(tuple, item));
						}
					}
					else
					{
						if (!func_0(tuple))
						{
							list.Add(func_1(tuple, item));
						}
						list.Add(item);
					}
					tuple = item;
				}
				return list;
			}
		}
		return list;
	}

	public static double YCRnFWy9uFo(List<(double, double)> list_0)
	{
		double num = 0.0;
		if (list_0 == null || list_0.Count < 3)
		{
			return 0.0;
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			(double, double) tuple = list_0[i];
			(double, double) tuple2 = list_0[(i + 1) % list_0.Count];
			num += tuple.Item1 * tuple2.Item2 - tuple2.Item1 * tuple.Item2;
		}
		return Math.Abs(num) / 2.0;
	}

	public static List<Solid> DHTnF8NrY0h(object object_1, List<Element> list_0, double double_0, double double_1, out List<Curve> list_1)
	{
		List<Solid> list = new List<Solid>();
		list_1 = new List<Curve>();
		double num = double_0 / 304.8;
		double num2 = 0.016404199475065617;
		List<Element> list2 = list_0.Where((Element e) => e.Category != null && e.Category.Id.bqynAg4Pog4() == -2001320).ToList();
		HashSet<string> hashSet = new HashSet<string>();
		for (int num3 = 0; num3 < list2.Count; num3++)
		{
			try
			{
				Element element = list2[num3];
				Curve curve = lGinFoDynPC(element);
				if (curve == null)
				{
					continue;
				}
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ endPoint2 = curve.GetEndPoint(1);
				double length = (endPoint2 - endPoint).GetLength();
				if (!(length >= 0.005))
				{
					continue;
				}
				XYZ xyz_ = (endPoint2 - endPoint) / length;
				double double_2 = 1.0;
				double double_3 = 2.0;
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						double_2 = Math.Min(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y);
						double_3 = boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z + 0.1;
					}
				}
				catch
				{
				}
				for (int num4 = num3 + 1; num4 < list2.Count; num4++)
				{
					try
					{
						Element element2 = list2[num4];
						Curve curve2 = lGinFoDynPC(element2);
						if (curve2 == null)
						{
							continue;
						}
						XYZ endPoint3 = curve2.GetEndPoint(0);
						XYZ endPoint4 = curve2.GetEndPoint(1);
						double length2 = (endPoint4 - endPoint3).GetLength();
						if (!(length2 >= 0.005))
						{
							continue;
						}
						XYZ xyz_2 = (endPoint4 - endPoint3) / length2;
						XYZ xYZ = xgEnF1cyWtl(endPoint, xyz_, endPoint3, xyz_2);
						if (xYZ == null)
						{
							continue;
						}
						double num5 = Math.Sqrt(Math.Pow(endPoint.X - xYZ.X, 2.0) + Math.Pow(endPoint.Y - xYZ.Y, 2.0));
						double num6 = Math.Sqrt(Math.Pow(endPoint2.X - xYZ.X, 2.0) + Math.Pow(endPoint2.Y - xYZ.Y, 2.0));
						int num7 = ((!(num5 < num6)) ? 1 : 0);
						double num8 = ((num7 != 0) ? num6 : num5);
						XYZ xYZ2 = ((num7 != 0) ? endPoint2 : endPoint);
						double num9 = Math.Sqrt(Math.Pow(endPoint3.X - xYZ.X, 2.0) + Math.Pow(endPoint3.Y - xYZ.Y, 2.0));
						double num10 = Math.Sqrt(Math.Pow(endPoint4.X - xYZ.X, 2.0) + Math.Pow(endPoint4.Y - xYZ.Y, 2.0));
						int num11 = ((!(num9 < num10)) ? 1 : 0);
						double num12 = ((num11 != 0) ? num10 : num9);
						XYZ xYZ3 = ((num11 != 0) ? endPoint4 : endPoint3);
						string item = element.Id.ToString() + "_" + num7;
						string item2 = element2.Id.ToString() + "_" + num11;
						if (hashSet.Contains(item) || hashSet.Contains(item2) || ghSnF4wvUOw(xYZ2, element, list2) || ghSnF4wvUOw(xYZ3, element2, list2))
						{
							continue;
						}
						XYZ xyz_3 = NWZnFEi8SpA(curve, num7);
						XYZ xyz_4 = NWZnFEi8SpA(curve2, num11);
						XYZ xYZ4 = xgEnF1cyWtl(xYZ2, xyz_3, xYZ3, xyz_4);
						if (xYZ4 == null)
						{
							xYZ4 = xYZ;
						}
						xYZ4 = new XYZ(xYZ4.X, xYZ4.Y, double_1);
						num8 = Math.Sqrt(Math.Pow(xYZ2.X - xYZ4.X, 2.0) + Math.Pow(xYZ2.Y - xYZ4.Y, 2.0));
						num12 = Math.Sqrt(Math.Pow(xYZ3.X - xYZ4.X, 2.0) + Math.Pow(xYZ3.Y - xYZ4.Y, 2.0));
						if (!(num8 > num2) || !(num8 < num) || !(num12 > num2) || !(num12 < num))
						{
							continue;
						}
						double double_4 = 1.0;
						double double_5 = 2.0;
						try
						{
							BoundingBoxXYZ boundingBoxXYZ2 = element2.get_BoundingBox((View)null);
							if (boundingBoxXYZ2 != null)
							{
								double_4 = Math.Min(boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y - boundingBoxXYZ2.Min.Y);
								double_5 = boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z + 0.1;
							}
						}
						catch
						{
						}
						XYZ xYZ5 = G9nnFqJV9FH(element, curve);
						XYZ xYZ6 = G9nnFqJV9FH(element2, curve2);
						XYZ xYZ7 = new XYZ(xYZ2.X, xYZ2.Y, double_1);
						XYZ xYZ8 = new XYZ(xYZ3.X, xYZ3.Y, double_1);
						XYZ xYZ9 = new XYZ(xYZ4.X, xYZ4.Y, double_1);
						Solid solid = cqYnF5QiQXo(xYZ7, xYZ9, double_2, double_3, 0.02, 0.02);
						Solid solid2 = cqYnF5QiQXo(xYZ8, xYZ9, double_4, double_5, 0.02, 0.02);
						if (solid != null && solid2 != null)
						{
							solid = wrlnFgWjFeB(solid, xYZ5);
							solid2 = wrlnFgWjFeB(solid2, xYZ6);
							list.Add(solid);
							list.Add(solid2);
							try
							{
								list_1.Add(Line.CreateBound(xYZ7 + xYZ5, xYZ9 + xYZ5));
								list_1.Add(Line.CreateBound(xYZ8 + xYZ6, xYZ9 + xYZ6));
							}
							catch
							{
							}
							hashSet.Add(item);
							hashSet.Add(item2);
						}
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
		}
		foreach (Element item4 in list2)
		{
			try
			{
				Curve curve3 = lGinFoDynPC(item4);
				if (curve3 == null)
				{
					continue;
				}
				XYZ endPoint5 = curve3.GetEndPoint(0);
				XYZ endPoint6 = curve3.GetEndPoint(1);
				double length3 = (endPoint6 - endPoint5).GetLength();
				if (!(length3 >= 0.005))
				{
					continue;
				}
				_ = (endPoint6 - endPoint5) / length3;
				double double_6 = 1.0;
				double double_7 = 2.0;
				try
				{
					BoundingBoxXYZ boundingBoxXYZ3 = item4.get_BoundingBox((View)null);
					if (boundingBoxXYZ3 != null)
					{
						double val = boundingBoxXYZ3.Max.X - boundingBoxXYZ3.Min.X;
						double val2 = boundingBoxXYZ3.Max.Y - boundingBoxXYZ3.Min.Y;
						double num13 = Math.Min(val, val2);
						if (!(num13 <= 0.1))
						{
							double_6 = num13;
						}
						double_7 = boundingBoxXYZ3.Max.Z - boundingBoxXYZ3.Min.Z + 0.1;
					}
				}
				catch
				{
				}
				for (int num14 = 0; num14 < 2; num14++)
				{
					try
					{
						string item3 = item4.Id.ToString() + "_" + num14;
						if (hashSet.Contains(item3))
						{
							continue;
						}
						XYZ xYZ10 = ((num14 != 0) ? endPoint6 : endPoint5);
						if (!ghSnF4wvUOw(xYZ10, item4, list2))
						{
							Curve curve4 = null;
							double num15 = double.MaxValue;
							XYZ xYZ11 = null;
							Element element3 = null;
							foreach (Element item5 in list2)
							{
								if (item5.Id == item4.Id)
								{
									continue;
								}
								Curve curve5 = lGinFoDynPC(item5);
								if (!(curve5 == null))
								{
									double num16 = dPFnFKrgBfi(xYZ10, curve5, out var xyz_5);
									if (num16 < num15)
									{
										num15 = num16;
										curve4 = curve5;
										xYZ11 = xyz_5;
										element3 = item5;
									}
								}
							}
							if (element3 == null || !(num15 > num2) || !(num15 < num))
							{
								continue;
							}
							XYZ xYZ12 = xYZ11;
							try
							{
								XYZ xyz_6 = XYZ.BasisX;
								if (!(curve4 is Line line))
								{
									IntersectionResult intersectionResult = curve4.Project(xYZ11);
									if (intersectionResult != null)
									{
										xyz_6 = curve4.ComputeDerivatives(intersectionResult.Parameter, normalized: false).BasisX.Normalize();
									}
								}
								else
								{
									xyz_6 = (line.GetEndPoint(1) - line.GetEndPoint(0)).Normalize();
								}
								XYZ xyz_7 = NWZnFEi8SpA(curve3, num14);
								XYZ xYZ13 = xgEnF1cyWtl(xYZ10, xyz_7, xYZ11, xyz_6);
								if (xYZ13 != null && Math.Sqrt(Math.Pow(xYZ11.X - xYZ13.X, 2.0) + Math.Pow(xYZ11.Y - xYZ13.Y, 2.0)) < num * 0.5)
								{
									xYZ12 = xYZ13;
								}
							}
							catch
							{
							}
							XYZ xYZ14 = new XYZ(xYZ10.X, xYZ10.Y, double_1);
							XYZ xYZ15 = new XYZ(xYZ12.X, xYZ12.Y, double_1);
							XYZ xYZ16 = G9nnFqJV9FH(item4, curve3);
							Solid solid3 = cqYnF5QiQXo(xYZ14, xYZ15, double_6, double_7, 0.02, 0.02);
							if (solid3 != null)
							{
								solid3 = wrlnFgWjFeB(solid3, xYZ16);
								list.Add(solid3);
								try
								{
									list_1.Add(Line.CreateBound(xYZ14 + xYZ16, xYZ15 + xYZ16));
								}
								catch
								{
								}
								hashSet.Add(item3);
							}
							continue;
						}
						hashSet.Add(item3);
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private static Solid cqYnF5QiQXo(XYZ xyz_0, XYZ xyz_1, double double_0, double double_1, double double_2, double double_3)
	{
		if (xyz_0.DistanceTo(xyz_1) >= 0.005)
		{
			XYZ xYZ = (xyz_1 - xyz_0).Normalize();
			XYZ xYZ2 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0);
			xYZ2 = ((!(xYZ2.GetLength() >= 1E-06)) ? XYZ.BasisX : xYZ2.Normalize());
			double num = double_0 / 2.0;
			XYZ xYZ3 = xyz_0 - xYZ * double_2;
			XYZ xYZ4 = xyz_1 + xYZ * double_3;
			XYZ xYZ5 = xYZ3 - xYZ2 * num;
			XYZ xYZ6 = xYZ3 + xYZ2 * num;
			XYZ xYZ7 = xYZ4 + xYZ2 * num;
			XYZ xYZ8 = xYZ4 - xYZ2 * num;
			List<Curve> curves = new List<Curve>
			{
				Line.CreateBound(xYZ5, xYZ6),
				Line.CreateBound(xYZ6, xYZ7),
				Line.CreateBound(xYZ7, xYZ8),
				Line.CreateBound(xYZ8, xYZ5)
			};
			try
			{
				CurveLoop item = CurveLoop.Create((from c in CurveLoop.Create(curves)
					select c.CreateTransformed(Transform.CreateTranslation(new XYZ(0.0, 0.0, 10.0)))).ToList());
				return GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { item }, XYZ.BasisZ.Negate(), 20.0);
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	private static double JQunFubvpGm(XYZ xyz_0, XYZ xyz_1, Element element_0, List<Element> list_0)
	{
		double num = 0.0;
		if (list_0 != null)
		{
			foreach (Element item in list_0)
			{
				if (element_0 == null || !(item.Id == element_0.Id))
				{
					Curve curve = lGinFoDynPC(item);
					if (!(curve == null) && dPFnFKrgBfi(xyz_0, curve, out var _) < 0.1)
					{
						double num2 = GetBeamWidth(item) / 2.0;
						double num3 = G9nnFqJV9FH(item, curve).DotProduct(xyz_1) - num2;
						if (num3 > num)
						{
							num = num3;
						}
					}
				}
			}
			return num;
		}
		return num;
	}

	private static XYZ xgEnF1cyWtl(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double num = xyz_1.X * xyz_3.Y - xyz_1.Y * xyz_3.X;
		if (Math.Abs(num) >= 1E-06)
		{
			double num2 = ((xyz_2.X - xyz_0.X) * xyz_3.Y - (xyz_2.Y - xyz_0.Y) * xyz_3.X) / num;
			return new XYZ(xyz_0.X + xyz_1.X * num2, xyz_0.Y + xyz_1.Y * num2, xyz_0.Z);
		}
		return null;
	}

	private static double U6vnF71FjtL(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, out XYZ xyz_3)
	{
		double x = xyz_1.X;
		double y = xyz_1.Y;
		double x2 = xyz_2.X;
		double y2 = xyz_2.Y;
		double x3 = xyz_0.X;
		double y3 = xyz_0.Y;
		double num = x2 - x;
		double num2 = y2 - y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-09)
		{
			double num4 = ((x3 - x) * num + (y3 - y) * num2) / num3;
			if (!(num4 >= 0.0))
			{
				num4 = 0.0;
			}
			if (!(num4 <= 1.0))
			{
				num4 = 1.0;
			}
			xyz_3 = new XYZ(x + num4 * num, y + num4 * num2, xyz_0.Z);
			double num5 = x3 - xyz_3.X;
			double num6 = y3 - xyz_3.Y;
			return Math.Sqrt(num5 * num5 + num6 * num6);
		}
		xyz_3 = new XYZ(x, y, xyz_0.Z);
		double num7 = x3 - x;
		double num8 = y3 - y;
		return Math.Sqrt(num7 * num7 + num8 * num8);
	}

	private static List<Solid> a71nFOaShGE(Element element_0, object object_1, double double_0, double double_1, double double_2, List<Element> list_0)
	{
		List<Solid> list = new List<Solid>();
		if (!((GeometryObject)object_1 == null))
		{
			XYZ xyz_ = G9nnFqJV9FH(element_0, (GeometryObject)object_1);
			IList<XYZ> list2 = ((Curve)object_1).Tessellate();
			if (list2.Count >= 2)
			{
				XYZ xyz_2 = NWZnFEi8SpA(object_1, 0);
				XYZ xyz_3 = NWZnFEi8SpA(object_1, 1);
				double num = JQunFubvpGm(list2.First(), xyz_2, element_0, list_0);
				double num2 = JQunFubvpGm(list2.Last(), xyz_3, element_0, list_0);
				double num3 = num + 0.02;
				double num4 = num2 + 0.02;
				for (int i = 0; i < list2.Count - 1; i++)
				{
					XYZ xYZ = list2[i];
					XYZ xYZ2 = list2[i + 1];
					XYZ xyz_4 = new XYZ(xYZ.X, xYZ.Y, double_2);
					XYZ xyz_5 = new XYZ(xYZ2.X, xYZ2.Y, double_2);
					double double_3 = ((i != 0) ? 0.02 : num3);
					double double_4 = ((i != list2.Count - 2) ? 0.02 : num4);
					Solid solid = cqYnF5QiQXo(xyz_4, xyz_5, double_0, double_1, double_3, double_4);
					if (solid != null)
					{
						Solid solid2 = wrlnFgWjFeB(solid, xyz_);
						if (solid2 != null)
						{
							list.Add(solid2);
						}
					}
				}
				return list;
			}
			return list;
		}
		return list;
	}

	public static XYZ G9nnFqJV9FH(Element element_0, GeometryObject geometryObject_0)
	{
		if (element_0 == null || geometryObject_0 == null)
		{
			return XYZ.Zero;
		}
		if (geometryObject_0 is Line)
		{
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					return XYZ.Zero;
				}
				XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
				dPFnFKrgBfi(xYZ, geometryObject_0, out var xyz_);
				return new XYZ(xYZ.X - xyz_.X, xYZ.Y - xyz_.Y, 0.0);
			}
			catch
			{
				return XYZ.Zero;
			}
		}
		return XYZ.Zero;
	}

	private static Solid wrlnFgWjFeB(object object_1, XYZ xyz_0)
	{
		if ((GeometryObject)object_1 == null)
		{
			return null;
		}
		if (xyz_0.IsAlmostEqualTo(XYZ.Zero))
		{
			return (Solid)object_1;
		}
		try
		{
			return SolidUtils.CreateTransformed((Solid)object_1, Transform.CreateTranslation(xyz_0));
		}
		catch
		{
			return (Solid)object_1;
		}
	}

	private static bool F9UnFaoFCbx(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		double x = xyz_1.X;
		double y = xyz_1.Y;
		double x2 = xyz_2.X;
		double y2 = xyz_2.Y;
		double x3 = xyz_0.X;
		double y3 = xyz_0.Y;
		double num = x2 - x;
		double num2 = y2 - y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-09)
		{
			double num4 = ((x3 - x) * num + (y3 - y) * num2) / num3;
			if (num4 < -0.01)
			{
				return false;
			}
			return num4 <= 1.01;
		}
		double num5 = x3 - x;
		double num6 = y3 - y;
		return Math.Sqrt(num5 * num5 + num6 * num6) < 0.01;
	}

	public static double GetBeamWidth(Element e)
	{
		if (e != null)
		{
			Parameter parameter = e.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
			if (parameter != null && parameter.HasValue)
			{
				double num = parameter.AsDouble();
				if (num > 0.05)
				{
					return num;
				}
			}
			string[] array = new string[6] { "b", "Width", "width", "B", "bề rộng", "rộng" };
			foreach (string name in array)
			{
				Parameter parameter2 = e.LookupParameter(name);
				if (parameter2 != null && parameter2.HasValue)
				{
					double num2 = parameter2.AsDouble();
					if (num2 > 0.05)
					{
						return num2;
					}
				}
			}
			ElementId typeId = e.GetTypeId();
			if (typeId != ElementId.InvalidElementId)
			{
				Element element = e.Document.GetElement(typeId);
				if (element != null)
				{
					Parameter parameter3 = element.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
					if (parameter3 != null && parameter3.HasValue)
					{
						double num3 = parameter3.AsDouble();
						if (!(num3 <= 0.05))
						{
							return num3;
						}
					}
					array = new string[6] { "b", "Width", "width", "B", "bề rộng", "rộng" };
					foreach (string name2 in array)
					{
						Parameter parameter4 = element.LookupParameter(name2);
						if (parameter4 != null && parameter4.HasValue)
						{
							double num4 = parameter4.AsDouble();
							if (!(num4 <= 0.05))
							{
								return num4;
							}
						}
					}
				}
			}
			foreach (Parameter parameter5 in e.Parameters)
			{
				if (parameter5.Definition == null)
				{
					continue;
				}
				switch (parameter5.Definition.Name.ToLower())
				{
				case "b":
				case "width":
				case "bề rộng":
				case "rộng":
					if (parameter5.HasValue)
					{
						double num5 = parameter5.AsDouble();
						if (!(num5 <= 0.05))
						{
							return num5;
						}
					}
					break;
				}
			}
			try
			{
				if (e.Location is LocationCurve locationCurve && locationCurve.Curve is Line)
				{
					BoundingBoxXYZ boundingBoxXYZ = e.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						double val = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
						double val2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
						double num6 = Math.Min(val, val2);
						if (num6 > 0.1)
						{
							return num6;
						}
					}
				}
			}
			catch
			{
			}
			return 1.0;
		}
		return 1.0;
	}

	public static double GetBeamHeight(Element e)
	{
		if (e != null)
		{
			Parameter parameter = e.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
			if (parameter != null && parameter.HasValue)
			{
				double num = parameter.AsDouble();
				if (num > 0.05)
				{
					return num;
				}
			}
			string[] array = new string[6] { "h", "Height", "height", "H", "chiều cao", "cao" };
			foreach (string name in array)
			{
				Parameter parameter2 = e.LookupParameter(name);
				if (parameter2 != null && parameter2.HasValue)
				{
					double num2 = parameter2.AsDouble();
					if (num2 > 0.05)
					{
						return num2;
					}
				}
			}
			ElementId typeId = e.GetTypeId();
			if (typeId != ElementId.InvalidElementId)
			{
				Element element = e.Document.GetElement(typeId);
				if (element != null)
				{
					Parameter parameter3 = element.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
					if (parameter3 != null && parameter3.HasValue)
					{
						double num3 = parameter3.AsDouble();
						if (num3 > 0.05)
						{
							return num3;
						}
					}
					array = new string[6] { "h", "Height", "height", "H", "chiều cao", "cao" };
					foreach (string name2 in array)
					{
						Parameter parameter4 = element.LookupParameter(name2);
						if (parameter4 != null && parameter4.HasValue)
						{
							double num4 = parameter4.AsDouble();
							if (num4 > 0.05)
							{
								return num4;
							}
						}
					}
				}
			}
			foreach (Parameter parameter5 in e.Parameters)
			{
				if (parameter5.Definition == null)
				{
					continue;
				}
				switch (parameter5.Definition.Name.ToLower())
				{
				case "h":
				case "height":
				case "chiều cao":
				case "cao":
					if (parameter5.HasValue)
					{
						double num5 = parameter5.AsDouble();
						if (num5 > 0.05)
						{
							return num5;
						}
					}
					break;
				}
			}
			return 2.0;
		}
		return 2.0;
	}

	public static double dPFnFKrgBfi(XYZ xyz_0, object object_1, out XYZ xyz_1)
	{
		if ((GeometryObject)object_1 == null)
		{
			xyz_1 = xyz_0;
			return double.MaxValue;
		}
		try
		{
			XYZ endPoint = ((Curve)object_1).GetEndPoint(0);
			XYZ point = new XYZ(xyz_0.X, xyz_0.Y, endPoint.Z);
			IntersectionResult intersectionResult = ((Curve)object_1).Project(point);
			if (intersectionResult != null)
			{
				xyz_1 = intersectionResult.XYZPoint;
				double num = xyz_0.X - xyz_1.X;
				double num2 = xyz_0.Y - xyz_1.Y;
				return Math.Sqrt(num * num + num2 * num2);
			}
		}
		catch
		{
		}
		return U6vnF71FjtL(xyz_0, ((Curve)object_1).GetEndPoint(0), ((Curve)object_1).GetEndPoint(1), out xyz_1);
	}

	private static XYZ NWZnFEi8SpA(object object_1, int int_0)
	{
		if (!((GeometryObject)object_1 == null))
		{
			if (object_1 is Line line)
			{
				XYZ endPoint = line.GetEndPoint(0);
				XYZ xYZ = (line.GetEndPoint(1) - endPoint).Normalize();
				if (int_0 != 0)
				{
					return xYZ;
				}
				return xYZ.Negate();
			}
			try
			{
				XYZ xYZ2 = ((Curve)object_1).ComputeDerivatives((int_0 != 0) ? 1.0 : 0.0, true).BasisX.Normalize();
				return (int_0 != 0) ? xYZ2 : xYZ2.Negate();
			}
			catch
			{
				XYZ endPoint2 = ((Curve)object_1).GetEndPoint(0);
				XYZ xYZ3 = (((Curve)object_1).GetEndPoint(1) - endPoint2).Normalize();
				return (int_0 == 0) ? xYZ3.Negate() : xYZ3;
			}
		}
		return XYZ.BasisX;
	}

	private static bool ghSnF4wvUOw(XYZ xyz_0, Element element_0, List<Element> list_0)
	{
		foreach (Element item in list_0)
		{
			if (!(item.Id == element_0.Id))
			{
				Curve curve = lGinFoDynPC(item);
				if (!(curve == null) && !(dPFnFKrgBfi(xyz_0, curve, out var _) >= 0.05))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static Curve lGinFoDynPC(Element element_0)
	{
		if (element_0 != null)
		{
			if (element_0.Location is LocationCurve { Curve: var curve })
			{
				if (!(curve == null))
				{
					if (element_0 is FamilyInstance familyInstance)
					{
						BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
						if (boundingBoxXYZ != null)
						{
							XYZ endPoint = curve.GetEndPoint(0);
							XYZ endPoint2 = curve.GetEndPoint(1);
							double num = nU7nFk5T43y(endPoint, boundingBoxXYZ);
							double num2 = nU7nFk5T43y(endPoint2, boundingBoxXYZ);
							double num3 = boundingBoxXYZ.Min.DistanceTo(boundingBoxXYZ.Max);
							if (!(num <= num3 * 2.0) || num2 > num3 * 2.0)
							{
								try
								{
									Transform transform = familyInstance.GetTransform();
									return curve.CreateTransformed(transform);
								}
								catch
								{
								}
							}
						}
					}
					return curve;
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private static double nU7nFk5T43y(XYZ xyz_0, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		double num = 0.0;
		if (xyz_0.X >= boundingBoxXYZ_0.Min.X)
		{
			if (!(xyz_0.X <= boundingBoxXYZ_0.Max.X))
			{
				num = xyz_0.X - boundingBoxXYZ_0.Max.X;
			}
		}
		else
		{
			num = boundingBoxXYZ_0.Min.X - xyz_0.X;
		}
		double num2 = 0.0;
		if (xyz_0.Y >= boundingBoxXYZ_0.Min.Y)
		{
			if (!(xyz_0.Y <= boundingBoxXYZ_0.Max.Y))
			{
				num2 = xyz_0.Y - boundingBoxXYZ_0.Max.Y;
			}
		}
		else
		{
			num2 = boundingBoxXYZ_0.Min.Y - xyz_0.Y;
		}
		double num3 = 0.0;
		if (xyz_0.Z >= boundingBoxXYZ_0.Min.Z)
		{
			if (xyz_0.Z > boundingBoxXYZ_0.Max.Z)
			{
				num3 = xyz_0.Z - boundingBoxXYZ_0.Max.Z;
			}
		}
		else
		{
			num3 = boundingBoxXYZ_0.Min.Z - xyz_0.Z;
		}
		return Math.Sqrt(num * num + num2 * num2 + num3 * num3);
	}

	internal static bool cjU9aNwVhsJQEfLiIJyo()
	{
		return uh4rpEwVGjOsE9my524w == null;
	}
}
