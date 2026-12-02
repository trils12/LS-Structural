using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Rebar.Slab;

namespace HtStructural.Addin.Features.Modeling.Beam.FromCad;

public static class ElementAlignmentCalculator
{
	private const double Tolerance = 0.001;

	internal static object r66ArdwUhWnuG3mwRReR;

	public static AlignmentTransformResult VDIsCN0GlB3(Element element_0, object object_1, AlignmentOption alignmentOption_0)
	{
		if (element_0 == null || object_1 == null)
		{
			return null;
		}
		List<Solid> list = SlabGeometryHelper.V9KnF9ORWXd(element_0);
		if (list != null && list.Count != 0)
		{
			Solid solid = list.OrderByDescending((Solid s) => s.Volume).FirstOrDefault();
			if (solid == null)
			{
				return null;
			}
			XYZ xYZ = solid.ComputeCentroid();
			Line line = null;
			if (element_0.Location is LocationCurve { Curve: Line curve })
			{
				line = curve;
			}
			Curve curve2 = null;
			Plane plane = null;
			XYZ xYZ2 = null;
			if (object_1 is Grid grid)
			{
				curve2 = grid.Curve;
				if (curve2 is Line line2)
				{
					xYZ2 = (line2.GetEndPoint(1) - line2.GetEndPoint(0)).Normalize().CrossProduct(XYZ.BasisZ).Normalize();
				}
			}
			else if (object_1 is ReferencePlane referencePlane)
			{
				plane = referencePlane.GetPlane();
				xYZ2 = plane.Normal;
			}
			if (xYZ2 != null || !(curve2 == null))
			{
				AlignmentTransformResult alignmentTransformResult2 = new AlignmentTransformResult
				{
					RotationAxis = XYZ.BasisZ,
					RotationCenter = xYZ
				};
				if (line != null)
				{
					XYZ xYZ3 = line.GetEndPoint(1) - line.GetEndPoint(0);
					if (xYZ3.IsZeroLength())
					{
						return null;
					}
					xYZ3 = xYZ3.Normalize();
					XYZ xYZ4 = null;
					if (curve2 is Line line3)
					{
						xYZ4 = line3.GetEndPoint(1) - line3.GetEndPoint(0);
						if (!xYZ4.IsZeroLength())
						{
							xYZ4 = xYZ4.Normalize();
						}
					}
					if (xYZ4 != null)
					{
						XYZ xYZ5 = new XYZ(xYZ3.X, xYZ3.Y, 0.0);
						XYZ xYZ6 = new XYZ(xYZ4.X, xYZ4.Y, 0.0);
						if (!xYZ5.IsZeroLength() && !xYZ6.IsZeroLength())
						{
							XYZ xYZ7 = xYZ5.Normalize();
							XYZ xYZ8 = xYZ6.Normalize();
							double num = xYZ7.AngleTo(xYZ8);
							if (!(num <= 0.001) && Math.Abs(num - Math.PI) > 0.001)
							{
								XYZ xYZ9 = xYZ7.CrossProduct(xYZ8);
								double num2 = num;
								if (!(num <= Math.PI / 2.0))
								{
									num2 = xYZ7.AngleTo(xYZ8.Negate());
									xYZ9 = xYZ7.CrossProduct(xYZ8.Negate());
								}
								if (!(xYZ9.Z >= 0.0))
								{
									num2 = 0.0 - num2;
								}
								alignmentTransformResult2.RotationAngle = num2;
							}
						}
					}
				}
				XYZ xYZ10 = xYZ2;
				if (xYZ2 != null)
				{
					XYZ source = xYZ10;
					if (!(Math.Abs(alignmentTransformResult2.RotationAngle) <= 0.001))
					{
						source = Transform.CreateRotationAtPoint(alignmentTransformResult2.RotationAxis, 0.0 - alignmentTransformResult2.RotationAngle, XYZ.Zero).OfVector(xYZ10);
					}
					List<double> list2 = new List<double>();
					XYZ xYZ11 = null;
					if (curve2 is Line line4)
					{
						xYZ11 = line4.GetEndPoint(0);
					}
					else if (plane != null)
					{
						xYZ11 = plane.Origin;
					}
					double num3 = 0.0;
					if (xYZ11 != null)
					{
						num3 = (xYZ11 - xYZ).DotProduct(xYZ10);
					}
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.DotProduct(source)) > 0.9)
						{
							double item = (planarFace.Origin - xYZ).DotProduct(source);
							list2.Add(item);
						}
					}
					if (list2.Count < 2)
					{
						XYZ xYZ12 = null;
						if (!(curve2 is Line line5))
						{
							if (plane != null)
							{
								double num4 = (xYZ - plane.Origin).DotProduct(plane.Normal);
								xYZ12 = xYZ - plane.Normal * num4;
							}
						}
						else
						{
							XYZ endPoint = line5.GetEndPoint(0);
							XYZ xYZ13 = line5.GetEndPoint(1) - endPoint;
							if (!xYZ13.IsZeroLength())
							{
								xYZ13 = xYZ13.Normalize();
								double num5 = (xYZ - endPoint).DotProduct(xYZ13);
								xYZ12 = endPoint + xYZ13 * num5;
							}
						}
						if (xYZ12 != null)
						{
							XYZ translation = xYZ12 - xYZ;
							if (alignmentOption_0 == AlignmentOption.Edge && xYZ2 != null)
							{
								alignmentTransformResult2.Translation = translation;
							}
							else
							{
								alignmentTransformResult2.Translation = translation;
							}
						}
					}
					else
					{
						list2.Sort();
						double num6 = list2.First();
						double num7 = list2.Last();
						double num8 = 0.0;
						if (alignmentOption_0 != AlignmentOption.Center)
						{
							double num9 = num3 - num6;
							double num10 = num3 - num7;
							num8 = ((!(Math.Abs(num9) >= Math.Abs(num10))) ? num9 : num10);
						}
						else
						{
							double num11 = (num6 + num7) / 2.0;
							num8 = num3 - num11;
						}
						alignmentTransformResult2.Translation = xYZ10 * num8;
					}
					if (!(alignmentTransformResult2.Translation.GetLength() >= 0.001) && Math.Abs(alignmentTransformResult2.RotationAngle) < 0.001)
					{
						alignmentTransformResult2.IsAligned = true;
						alignmentTransformResult2.Translation = XYZ.Zero;
					}
					return alignmentTransformResult2;
				}
				return null;
			}
			return null;
		}
		return null;
	}

	internal static bool IkyI6MwUwaY8MjS5cXHU()
	{
		return r66ArdwUhWnuG3mwRReR == null;
	}
}
