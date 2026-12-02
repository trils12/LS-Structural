using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDam;

using Dimension = Autodesk.Revit.DB.Dimension;
using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class AutoDimRebarService
{
	public class r4PQfXPj8NAZxBbgfBrj
	{
		[CompilerGenerated]
		private double X92Pj5USXya;

		[CompilerGenerated]
		private double JCwPjue1sDX;

		[CompilerGenerated]
		private bool sBqPj1hTDIt;

		[CompilerGenerated]
		private bool FG4Pj7B9uwc;

		private static object yQiqGt0iFCTrN1q2ZWTH;

		public double TopZ
		{
			[CompilerGenerated]
			get
			{
				return X92Pj5USXya;
			}
			[CompilerGenerated]
			set
			{
				X92Pj5USXya = value;
			}
		}

		public double Thickness
		{
			[CompilerGenerated]
			get
			{
				return JCwPjue1sDX;
			}
			[CompilerGenerated]
			set
			{
				JCwPjue1sDX = value;
			}
		}

		public bool HasLeft
		{
			[CompilerGenerated]
			get
			{
				return sBqPj1hTDIt;
			}
			[CompilerGenerated]
			set
			{
				sBqPj1hTDIt = value;
			}
		}

		public bool HasRight
		{
			[CompilerGenerated]
			get
			{
				return FG4Pj7B9uwc;
			}
			[CompilerGenerated]
			set
			{
				FG4Pj7B9uwc = value;
			}
		}

		internal static bool enbB1S0iYllb3MIcbLNb()
		{
			return yQiqGt0iFCTrN1q2ZWTH == null;
		}
	}

	private static object bPqQTPwQQdRkcNIkXy3V;

	public ViewSection HdeU4AlQQRk(Document document_0, FamilyInstance familyInstance_0)
	{
		Log($"CreateBeamSectionView: Processing Beam {familyInstance_0.Id}");
		if (!(familyInstance_0.Location is LocationCurve { Curve: Line curve }))
		{
			Log("- Beam location is not a Line.");
			return null;
		}
		XYZ xYZ = -curve.Direction.Normalize();
		XYZ xYZ2 = XYZ.BasisZ.CrossProduct(xYZ);
		xYZ2 = ((!xYZ2.IsZeroLength()) ? xYZ2.Normalize() : XYZ.BasisX);
		XYZ basisY = xYZ.CrossProduct(xYZ2).Normalize();
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		Parameter parameter = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END0_ELEVATION);
		if (parameter != null && parameter.HasValue)
		{
			num = parameter.AsDouble();
		}
		Parameter parameter2 = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END1_ELEVATION);
		if (parameter2 != null && parameter2.HasValue)
		{
			num2 = parameter2.AsDouble();
		}
		Parameter parameter3 = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.Z_OFFSET_VALUE);
		if (parameter3 != null && parameter3.HasValue)
		{
			num3 = parameter3.AsDouble();
		}
		double num4 = (num + num2) / 2.0 + num3;
		XYZ xYZ3 = (curve.GetEndPoint(0) + curve.GetEndPoint(1)) / 2.0;
		if (Math.Abs(num4) > 1E-06)
		{
			xYZ3 = new XYZ(xYZ3.X, xYZ3.Y, xYZ3.Z + num4);
			Log($"- Adjusted midpoint Z by offset: {num4 * 304.8:F1} mm. New midpoint: {xYZ3}");
		}
		Transform identity = Transform.Identity;
		identity.Origin = xYZ3;
		identity.BasisX = xYZ2;
		identity.BasisY = basisY;
		identity.BasisZ = xYZ;
		BoundingBoxXYZ boundingBoxXYZ = new BoundingBoxXYZ();
		boundingBoxXYZ.Transform = identity;
		boundingBoxXYZ.Min = new XYZ(-2.5, -2.5, 0.0);
		boundingBoxXYZ.Max = new XYZ(2.5, 2.5, 1.0);
		ViewFamilyType viewFamilyType = new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Section);
		if (viewFamilyType == null)
		{
			Log("- No Section ViewFamilyType found.");
			return null;
		}
		ViewSection viewSection = ViewSection.CreateSection(document_0, viewFamilyType.Id, boundingBoxXYZ);
		viewSection.DetailLevel = ViewDetailLevel.Fine;
		Log($"- Created Section View: {viewSection.Id}");
		return viewSection;
	}

	public void r74U4FEO8hd(Document document_0, ViewSection viewSection_0, FamilyInstance familyInstance_0, Element element_0, double double_0, double double_1)
	{
		try
		{
			Options options = new Options
			{
				ComputeReferences = true,
				DetailLevel = ViewDetailLevel.Fine
			};
			GeometryElement geometryElement = ((Element)familyInstance_0).get_Geometry(options);
			if (!(geometryElement == null))
			{
				List<Tuple<Solid, Transform>> list = new List<Tuple<Solid, Transform>>();
				foreach (GeometryObject item5 in geometryElement)
				{
					if (!(item5 is Solid { Volume: >1E-06 } solid))
					{
						if (!(item5 is GeometryInstance geometryInstance))
						{
							continue;
						}
						GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
						Transform transform = geometryInstance.Transform;
						if (!(symbolGeometry != null))
						{
							continue;
						}
						foreach (GeometryObject item6 in symbolGeometry)
						{
							if (item6 is Solid { Volume: >1E-06 } solid2)
							{
								list.Add(new Tuple<Solid, Transform>(solid2, transform));
							}
						}
					}
					else
					{
						list.Add(new Tuple<Solid, Transform>(solid, Transform.Identity));
					}
				}
				Tuple<Solid, Transform> tuple = list.OrderByDescending((Tuple<Solid, Transform> s) => s.Item1.Volume).FirstOrDefault();
				if (tuple != null)
				{
					Solid item = tuple.Item1;
					Transform item2 = tuple.Item2;
					XYZ rightDirection = viewSection_0.RightDirection;
					XYZ upDirection = viewSection_0.UpDirection;
					XYZ viewDirection = viewSection_0.ViewDirection;
					XYZ origin = viewSection_0.Origin;
					double num = double.MaxValue;
					double num2 = double.MinValue;
					double num3 = double.MaxValue;
					double num4 = double.MinValue;
					foreach (Edge edge2 in item.Edges)
					{
						XYZ[] array = NgFU4dD9UVh(edge2);
						foreach (XYZ point in array)
						{
							XYZ xYZ = item2.OfPoint(point) - origin;
							double num6 = xYZ.DotProduct(rightDirection);
							double num7 = xYZ.DotProduct(upDirection);
							if (!(num6 >= num))
							{
								num = num6;
							}
							if (!(num6 <= num2))
							{
								num2 = num6;
							}
							if (!(num7 >= num3))
							{
								num3 = num7;
							}
							if (!(num7 <= num4))
							{
								num4 = num7;
							}
						}
					}
					if (!(num <= num2) || !(num3 <= num4))
					{
						return;
					}
					List<Tuple<Reference, double>> list2 = new List<Tuple<Reference, double>>();
					List<Tuple<Reference, double>> list3 = new List<Tuple<Reference, double>>();
					foreach (Face face in item.Faces)
					{
						if (!(face is PlanarFace planarFace))
						{
							continue;
						}
						XYZ xYZ2 = item2.OfVector(planarFace.FaceNormal);
						XYZ xYZ3 = item2.OfPoint(planarFace.Origin);
						double value = xYZ2.DotProduct(upDirection);
						double value2 = xYZ2.DotProduct(rightDirection);
						if (Math.Abs(value) > 0.9)
						{
							double item3 = (xYZ3 - origin).DotProduct(upDirection);
							if (planarFace.Reference != null)
							{
								list3.Add(new Tuple<Reference, double>(planarFace.Reference, item3));
							}
						}
						if (Math.Abs(value2) > 0.9)
						{
							double item4 = (xYZ3 - origin).DotProduct(rightDirection);
							if (planarFace.Reference != null)
							{
								list2.Add(new Tuple<Reference, double>(planarFace.Reference, item4));
							}
						}
					}
					ReferenceArray referenceArray = dhUU4YFNFhu(list2);
					ReferenceArray referenceArray2 = dhUU4YFNFhu(list3);
					if (referenceArray.Size < 2 || referenceArray2.Size < 2)
					{
						Log($"Face Scan insufficient (W={referenceArray.Size}, H={referenceArray2.Size}). Attempting Edge Fallback...");
						double num8 = 0.016404199475065617;
						foreach (Edge edge3 in item.Edges)
						{
							if (edge3.Reference == null)
							{
								continue;
							}
							XYZ[] array2 = NgFU4dD9UVh(edge3);
							if (array2.Length < 2)
							{
								continue;
							}
							XYZ xYZ4 = item2.OfPoint(array2[0]);
							if (Math.Abs((item2.OfPoint(array2[^1]) - xYZ4).Normalize().DotProduct(viewDirection)) > 0.9)
							{
								XYZ xYZ5 = xYZ4 - origin;
								double num9 = xYZ5.DotProduct(rightDirection);
								double num10 = xYZ5.DotProduct(upDirection);
								if (referenceArray.Size < 2 && (Math.Abs(num9 - num) < num8 || Math.Abs(num9 - num2) < num8))
								{
									list2.Add(new Tuple<Reference, double>(edge3.Reference, num9));
								}
								if (referenceArray2.Size < 2 && (!(Math.Abs(num10 - num3) >= num8) || Math.Abs(num10 - num4) < num8))
								{
									list3.Add(new Tuple<Reference, double>(edge3.Reference, num10));
								}
							}
						}
						referenceArray = dhUU4YFNFhu(list2);
						referenceArray2 = dhUU4YFNFhu(list3);
						Log($"After Edge Fallback: W={referenceArray.Size}, H={referenceArray2.Size}");
					}
					if (referenceArray.Size >= 2)
					{
						XYZ xYZ6 = new XYZ(num, num3, 0.0);
						XYZ xYZ7 = new XYZ(num2, num3, 0.0);
						XYZ endpoint = origin + xYZ6.X * rightDirection + xYZ6.Y * upDirection - upDirection * double_1;
						XYZ endpoint2 = origin + xYZ7.X * rightDirection + xYZ7.Y * upDirection - upDirection * double_1;
						Line line = Line.CreateBound(endpoint, endpoint2);
						DimensionType dimensionType = element_0 as DimensionType;
						Dimension dimension = document_0.Create.NewDimension(viewSection_0, line, referenceArray);
						if (dimension != null && dimensionType != null)
						{
							dimension.DimensionType = dimensionType;
						}
					}
					if (referenceArray2.Size >= 2)
					{
						XYZ xYZ8 = new XYZ(num, num3, 0.0);
						XYZ xYZ9 = new XYZ(num, num4, 0.0);
						XYZ endpoint3 = origin + xYZ8.X * rightDirection + xYZ8.Y * upDirection - rightDirection * double_0;
						XYZ endpoint4 = origin + xYZ9.X * rightDirection + xYZ9.Y * upDirection - rightDirection * double_0;
						Line line2 = Line.CreateBound(endpoint3, endpoint4);
						DimensionType dimensionType2 = element_0 as DimensionType;
						Dimension dimension2 = document_0.Create.NewDimension(viewSection_0, line2, referenceArray2);
						if (dimension2 != null && dimensionType2 != null)
						{
							dimension2.DimensionType = dimensionType2;
						}
					}
				}
				else
				{
					Log("- CreateBeamSectionDim: Main solid is null.");
				}
			}
			else
			{
				Log("- CreateBeamSectionDim: Geometry is null.");
			}
		}
		catch (Exception ex)
		{
			Log("Error creating dims: " + ex.Message);
		}
	}

	private ReferenceArray dhUU4YFNFhu(List<Tuple<Reference, double>> list_0)
	{
		ReferenceArray referenceArray = new ReferenceArray();
		if (list_0.Any())
		{
			List<Tuple<Reference, double>> list = list_0.OrderBy((Tuple<Reference, double> x) => x.Item2).ToList();
			double num = 5.0 / 762.0;
			referenceArray.Append(list[0].Item1);
			double num2 = list[0].Item2;
			for (int num3 = 1; num3 < list.Count; num3++)
			{
				double item = list[num3].Item2;
				if (!(Math.Abs(item - num2) <= num))
				{
					referenceArray.Append(list[num3].Item1);
					num2 = item;
				}
			}
			return referenceArray;
		}
		return referenceArray;
	}

	private XYZ[] NgFU4dD9UVh(Edge edge_0)
	{
		try
		{
			return edge_0.Tessellate().ToArray();
		}
		catch
		{
			return new XYZ[2]
			{
				edge_0.AsCurve().GetEndPoint(0),
				edge_0.AsCurve().GetEndPoint(1)
			};
		}
	}

	private XYZ LZ7U4pU0Ygq(XYZ xyz_0, View view_0)
	{
		return view_0.Origin + xyz_0.X * view_0.RightDirection + xyz_0.Y * view_0.UpDirection + xyz_0.Z * view_0.ViewDirection;
	}

	public void IhiU4tLOAvQ(Document document_0, Element element_0, View view_0, XYZ xyz_0)
	{
		if (element_0 == null || view_0 == null || !Viewport.CanAddViewToSheet(document_0, element_0.Id, view_0.Id))
		{
			return;
		}
		try
		{
			Viewport.Create(document_0, element_0.Id, view_0.Id, xyz_0);
		}
		catch (Exception ex)
		{
			Log("Error placing on sheet: " + ex.Message);
		}
	}

	public List<Rebar> M7sU4zlyMPV(Element element_0)
	{
		if (element_0 != null)
		{
			return RebarHostData.GetRebarHostData(element_0).GetRebarsInHost().ToList();
		}
		return new List<Rebar>();
	}

	private XYZ KtwUoV8ojdK(Rebar rebar_0, View view_0)
	{
		try
		{
			XYZ origin = view_0.Origin;
			XYZ viewDirection = view_0.ViewDirection;
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			XYZ xYZ = null;
			foreach (Curve item in centerlineCurves)
			{
				if (item is Line line)
				{
					XYZ endPoint = line.GetEndPoint(0);
					XYZ xYZ2 = line.GetEndPoint(1) - endPoint;
					double length = xYZ2.GetLength();
					if (length < 1E-09)
					{
						continue;
					}
					XYZ xYZ3 = xYZ2.Normalize();
					double num = xYZ3.DotProduct(viewDirection);
					if (Math.Abs(num) < 0.1)
					{
						continue;
					}
					double num2 = (origin - endPoint).DotProduct(viewDirection) / num;
					double num3 = 1.0;
					if (!(num2 < -1.0) && num2 <= length + num3)
					{
						return endPoint + num2 * xYZ3;
					}
				}
				IList<XYZ> list = item.Tessellate();
				if (list.Count < 2)
				{
					continue;
				}
				double num4 = (list[0] - origin).DotProduct(viewDirection);
				for (int i = 1; i < list.Count; i++)
				{
					XYZ xYZ4 = list[i];
					double num5 = (xYZ4 - origin).DotProduct(viewDirection);
					if (num4 * num5 > 0.0)
					{
						num4 = num5;
						continue;
					}
					XYZ xYZ5 = list[i - 1];
					XYZ xYZ6 = xYZ4 - xYZ5;
					if (!(xYZ6.GetLength() < 1E-09))
					{
						double num6 = xYZ6.DotProduct(viewDirection);
						if (!(Math.Abs(num6) < 1E-09))
						{
							double num7 = (0.0 - num4) / num6;
							return xYZ5 + num7 * xYZ6;
						}
					}
				}
			}
			try
			{
				XYZ zero = XYZ.Zero;
				double num8 = 0.0;
				foreach (Curve item2 in centerlineCurves)
				{
					XYZ endPoint2 = item2.GetEndPoint(0);
					XYZ endPoint3 = item2.GetEndPoint(1);
					XYZ xYZ7 = (endPoint2 + endPoint3) / 2.0;
					double length2 = item2.Length;
					zero += xYZ7 * length2;
					num8 += length2;
				}
				if (!(num8 <= 1E-06))
				{
					XYZ xYZ8 = zero / num8;
					double num9 = (xYZ8 - origin).DotProduct(viewDirection);
					return xYZ8 - num9 * viewDirection;
				}
			}
			catch
			{
			}
			if (xYZ != null)
			{
				return xYZ;
			}
		}
		catch (Exception ex)
		{
			Log($"Error intersecting bar {rebar_0.Id}: {ex.Message}");
		}
		return null;
	}

	private XYZ rgtUonK14L0(Rebar rebar_0, View view_0)
	{
		try
		{
			IList<Curve> list = rebar_0.GetShapeDrivenAccessor().ComputeDrivingCurves();
			if (list == null || !list.Any())
			{
				return null;
			}
			XYZ viewDirection = view_0.ViewDirection;
			XYZ origin = view_0.Origin;
			XYZ xYZ = null;
			double num = 0.0;
			foreach (Curve item in list)
			{
				XYZ endPoint = item.GetEndPoint(0);
				XYZ endPoint2 = item.GetEndPoint(1);
				double num2 = Math.Abs((endPoint2 - endPoint).Normalize().DotProduct(viewDirection));
				if (num2 > 0.5)
				{
					XYZ xYZ2 = (endPoint + endPoint2) / 2.0;
					double num3 = (xYZ2 - origin).DotProduct(viewDirection);
					XYZ xYZ3 = xYZ2 - num3 * viewDirection;
					if (num2 > num)
					{
						num = num2;
						xYZ = xYZ3;
					}
				}
			}
			if (xYZ == null)
			{
				XYZ zero = XYZ.Zero;
				foreach (Curve item2 in list)
				{
					zero += (item2.GetEndPoint(0) + item2.GetEndPoint(1)) / 2.0;
				}
				XYZ xYZ4 = zero / list.Count;
				double num4 = (xYZ4 - origin).DotProduct(viewDirection);
				return xYZ4 - num4 * viewDirection;
			}
			return xYZ;
		}
		catch (Exception ex)
		{
			Log($"GetRebarDotPosition Error {rebar_0.Id}: {ex.Message}");
			return null;
		}
	}

	private void ABUUosjGlhs(Document document_0, View view_0, List<Rebar> list_0, ElementId elementId_0, double double_0, double double_1, double double_2 = 0.05)
	{
		Log($"FallbackSingleTags: Processing {list_0.Count} bars.");
		foreach (Rebar item in list_0)
		{
			try
			{
				XYZ xYZ = rgtUonK14L0(item, view_0);
				double num = 0.0;
				num = ((xYZ != null) ? (xYZ - view_0.Origin).DotProduct(view_0.ViewDirection) : 0.0);
				XYZ xYZ2 = LZ7U4pU0Ygq(new XYZ(double_0, double_1, 0.0), view_0);
				Log($"Creating Single Tag for {item.Id} at Head {xYZ2} (w=0, barW={num:F4})");
				XYZ explicitElbow = null;
				XYZ leaderEndTarget = null;
				bool useFreeEnd = false;
				if (xYZ != null)
				{
					XYZ xyz_ = new XYZ((xYZ - view_0.Origin).DotProduct(view_0.RightDirection), double_1, 0.0);
					explicitElbow = LZ7U4pU0Ygq(xyz_, view_0);
					leaderEndTarget = xYZ;
					useFreeEnd = true;
				}
				Reference specificRef = null;
				try
				{
					IList<Subelement> subelements = item.GetSubelements();
					if (subelements != null && subelements.Count > 0)
					{
						specificRef = subelements[0].GetReference();
					}
				}
				catch
				{
				}
				CreateTag(document_0, view_0, item, specificRef, elementId_0, xYZ2, horizontal: true, isLeft: false, double_2, leaderEndTarget, useFreeEnd, explicitElbow);
			}
			catch (Exception ex)
			{
				Log($"Error creating single tag for {item.Id}: {ex.Message}\n{ex.StackTrace}");
			}
		}
	}

	public void AKLUoHbEI9i(Document document_0, View view_0, List<Rebar> list_0, ElementId elementId_0, ElementId elementId_1, BoundingBoxXYZ boundingBoxXYZ_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, ElementId elementId_2, double double_6, double double_7, ElementId elementId_3 = null, bool bool_0 = true)
	{
		Log($"--- TagMultiRebars Start: {list_0.Count} bars, BeamBB: {boundingBoxXYZ_0?.Min} to {boundingBoxXYZ_0?.Max} ---");
		if (boundingBoxXYZ_0 == null || !list_0.Any())
		{
			return;
		}
		var source = (from x in list_0.Select((Rebar b) =>
			{
				bool flag15 = false;
				try
				{
					if (document_0.GetElement(b.GetShapeId()) is RebarShape { RebarStyle: RebarStyle.StirrupTie })
					{
						flag15 = true;
					}
				}
				catch
				{
				}
				if (!flag15)
				{
					XYZ intersect = null;
					double num19 = 0.0;
					bool valid = false;
					try
					{
						IList<Curve> list15 = b.GetShapeDrivenAccessor().ComputeDrivingCurves();
						if (list15 != null && list15.Any())
						{
							XYZ viewDirection = view_0.ViewDirection;
							XYZ origin = view_0.Origin;
							XYZ xYZ4 = null;
							double num20 = -1.0;
							foreach (Curve item in list15)
							{
								XYZ endPoint = item.GetEndPoint(0);
								XYZ endPoint2 = item.GetEndPoint(1);
								double num21 = Math.Abs((endPoint2 - endPoint).Normalize().DotProduct(viewDirection));
								if (num21 > num20 && num21 > 0.1)
								{
									num20 = num21;
									xYZ4 = (endPoint + endPoint2) / 2.0;
								}
							}
							if (xYZ4 == null)
							{
								XYZ zero = XYZ.Zero;
								foreach (Curve item2 in list15)
								{
									zero += (item2.GetEndPoint(0) + item2.GetEndPoint(1)) / 2.0;
								}
								xYZ4 = zero / list15.Count;
								Log($"Bar {b.Id} has no perpendicular part. Using Force Fallback.");
							}
							num19 = (xYZ4 - origin).DotProduct(view_0.UpDirection);
							if (boundingBoxXYZ_0 != null)
							{
								double num22 = 0.21325459317585302;
								double num23 = boundingBoxXYZ_0.Min.Y + 50.0 / 381.0;
								double num24 = boundingBoxXYZ_0.Max.Y - 50.0 / 381.0;
								if (Math.Abs(num19 - boundingBoxXYZ_0.Min.Y) >= num22)
								{
									if (Math.Abs(boundingBoxXYZ_0.Max.Y - num19) < num22)
									{
										num19 = num24;
										Log($"Bar {b.Id} snapped to BEAM TOP BOUNDARY (V={num19:F3})");
									}
								}
								else
								{
									num19 = num23;
									Log($"Bar {b.Id} snapped to BEAM BOTTOM BOUNDARY (V={num19:F3})");
								}
							}
							intersect = xYZ4;
							valid = true;
						}
					}
					catch (Exception ex)
					{
						Log($"Dot Logic Error {b.Id}: {ex.Message}");
					}
					return new
					{
						Bar = b,
						V = num19,
						IsStirrup = false,
						Valid = valid,
						Intersect = intersect
					};
				}
				return new
				{
					Bar = b,
					V = 0.0,
					IsStirrup = true,
					Valid = false,
					Intersect = (XYZ)null
				};
			})
			where !x.IsStirrup && x.Valid
			select x).ToList();
		if (source.Any())
		{
			double TXjPjARkk0S = (boundingBoxXYZ_0.Min.Y + boundingBoxXYZ_0.Max.Y) / 2.0;
			if (source.Any())
			{
				double num = source.Min(b => b.V);
				double num2 = source.Max(b => b.V);
				if (num2 - num <= 0.5)
				{
					Log($"[DIAGNOSTIC] Rebar spread too small ({num2 - num:F3}). Using Beam Center {TXjPjARkk0S:F3}");
				}
				else
				{
					TXjPjARkk0S = (num + num2) / 2.0;
					Log($"[DIAGNOSTIC] Using Rebar Cluster Split V={TXjPjARkk0S:F3} (Min={num:F3}, Max={num2:F3})");
				}
			}
			var list = (from x in source.Select(x =>
				{
					bool flag15 = x.V > TXjPjARkk0S;
					Log($"[DIAGNOSTIC] Bar {x.Bar.Id.Value} V={x.V:F3} > Split={TXjPjARkk0S:F3}? -> {((!flag15) ? "BOTTOM" : "TOP")}");
					double num19 = 0.0;
					BoundingBoxXYZ boundingBoxXYZ = ((Element)x.Bar).get_BoundingBox(view_0);
					if (boundingBoxXYZ == null)
					{
						if (x.Intersect != null)
						{
							num19 = (x.Intersect - view_0.Origin).DotProduct(view_0.ViewDirection);
						}
					}
					else
					{
						num19 = (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0;
					}
					Log($"Bar {x.Bar.Id.Value}: V={x.V:F3}, W={num19:F3}");
					return new
					{
						Bar = x.Bar,
						V = x.V,
						W = num19,
						IsTop = flag15
					};
				}).ToList()
				orderby x.V
				select x).ToList();
			double num3 = 25.0 / 762.0;
			double num4 = 16.404199475065617;
			List<List<Rebar>> list2 = new List<List<Rebar>>();
			if (list.Any())
			{
				List<Rebar> list3 = new List<Rebar> { list[0].Bar };
				double v = list[0].V;
				double w = list[0].W;
				list2.Add(list3);
				int num5 = 1;
				while (num5 < list.Count)
				{
					bool flag = Math.Abs(list[num5].V - v) < num3;
					bool flag2 = Math.Abs(list[num5].W - w) < num4;
					Parameter parameter = list[num5].Bar.LookupParameter("@HT_RebarTag");
					object obj;
					if (parameter != null)
					{
						obj = parameter.AsString();
						if (obj != null)
						{
							goto IL_0550;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
					goto IL_0550;
					IL_0576:
					object obj2;
					string text = (string)obj2;
					string text2;
					int num6 = YR5Uo9IfcmY(text2);
					int num7 = YR5Uo9IfcmY(text);
					bool flag3;
					if ((flag3 = !string.IsNullOrWhiteSpace(text2) && text2.Equals(text, StringComparison.OrdinalIgnoreCase)) && Math.Abs(list[num5].V - v) <= 125.0 / 762.0)
					{
						flag = true;
					}
					bool flag4 = (string.IsNullOrWhiteSpace(text2) || string.IsNullOrWhiteSpace(text) || flag3) && (flag3 || num6 == num7);
					if (!(flag & flag2 & flag4))
					{
						list3 = new List<Rebar> { list[num5].Bar };
						v = list[num5].V;
						w = list[num5].W;
						list2.Add(list3);
					}
					else
					{
						list3.Add(list[num5].Bar);
					}
					num5++;
					continue;
					IL_0550:
					text2 = (string)obj;
					Parameter parameter2 = list3[0].LookupParameter("@HT_RebarTag");
					if (parameter2 != null)
					{
						obj2 = parameter2.AsString();
						if (obj2 != null)
						{
							goto IL_0576;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "";
					goto IL_0576;
				}
			}
			double double_8 = (boundingBoxXYZ_0.Min.X + boundingBoxXYZ_0.Max.X) / 2.0;
			var source2 = (from x in list2.Select((List<Rebar> layer) =>
				{
					if (layer.Any())
					{
						int layerIdx = layer.Min((Rebar b) =>
						{
							Parameter parameter7 = b.LookupParameter("@HT_RebarTag");
							object obj7;
							if (parameter7 == null)
							{
								obj7 = null;
							}
							else
							{
								obj7 = parameter7.AsString();
								if (obj7 != null)
								{
									goto IL_0021;
								}
							}
							obj7 = "";
							goto IL_0021;
							IL_0021:
							string string_ = (string)obj7;
							return YR5Uo9IfcmY(string_);
						});
						double num19 = layer.Average((Rebar b) =>
						{
							XYZ xYZ4 = rgtUonK14L0(b, view_0);
							return (xYZ4 != null) ? (xYZ4 - view_0.Origin).DotProduct(view_0.UpDirection) : ((boundingBoxXYZ_0.Min.Y + boundingBoxXYZ_0.Max.Y) / 2.0);
						});
						bool isTop = num19 > TXjPjARkk0S;
						return new
						{
							Layer = layer,
							AvgV = num19,
							IsTop = isTop,
							LayerIdx = layerIdx
						};
					}
					return null;
				})
				where x != null
				select x).ToList();
			var list4 = (from x in source2
				where x.IsTop
				orderby x.LayerIdx, x.AvgV descending
				select x).ToList();
			var list5 = (from x in source2
				where !x.IsTop
				orderby x.LayerIdx, x.AvgV
				select x).ToList();
			List<object> list6 = new List<object>();
			double num9;
			bool flag5;
			bool flag6;
			double vTarget;
			dynamic anon;
			for (int num8 = 0; num8 < list4.Count; num9 = (flag5 ? double_2 : (flag6 ? double_3 : double_5)), vTarget = anon.AvgV + num9, list6.Add(new
			{
				Layer = anon.Layer,
				VTarget = vTarget,
				IsMainLayer = flag5,
				LayerAvgV = anon.AvgV
			}), num8++)
			{
				anon = list4[num8];
				flag5 = (anon.LayerIdx == 1 || anon.LayerIdx == 0) && Math.Abs(anon.AvgV - list4[0].AvgV) < 25.0 / 381.0;
				flag6 = false;
				if (!anon.Layer.Any())
				{
					continue;
				}
				Parameter parameter3 = anon.Layer.First().LookupParameter("@HT_RebarTag");
				object obj3;
				if (parameter3 != null)
				{
					obj3 = parameter3.AsString();
					if (obj3 != null)
					{
						goto IL_079f;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = "";
				goto IL_079f;
				IL_079f:
				string text3 = (string)obj3;
				if (text3.IndexOf("ThepChu", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("Chính", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					flag6 = true;
				}
				else if (string.IsNullOrWhiteSpace(text3) && Math.Abs(boundingBoxXYZ_0.Max.Y - anon.AvgV) <= 250.0 / 381.0)
				{
					flag6 = true;
				}
			}
			double num11;
			bool flag7;
			bool flag8;
			double vTarget2;
			dynamic anon2;
			for (int num10 = 0; num10 < list5.Count; num11 = (flag7 ? double_2 : (flag8 ? double_3 : double_5)), vTarget2 = anon2.AvgV - num11, list6.Add(new
			{
				Layer = anon2.Layer,
				VTarget = vTarget2,
				IsMainLayer = flag7,
				LayerAvgV = anon2.AvgV
			}), num10++)
			{
				anon2 = list5[num10];
				flag7 = (anon2.LayerIdx == 1 || anon2.LayerIdx == 0) && Math.Abs(anon2.AvgV - list5[0].AvgV) < 25.0 / 381.0;
				flag8 = false;
				if (!anon2.Layer.Any())
				{
					continue;
				}
				Parameter parameter4 = anon2.Layer.First().LookupParameter("@HT_RebarTag");
				object obj4;
				if (parameter4 != null)
				{
					obj4 = parameter4.AsString();
					if (obj4 != null)
					{
						goto IL_0905;
					}
				}
				else
				{
					obj4 = null;
				}
				obj4 = "";
				goto IL_0905;
				IL_0905:
				string text4 = (string)obj4;
				if (text4.IndexOf("ThepChu", StringComparison.OrdinalIgnoreCase) >= 0 || text4.IndexOf("Chính", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					flag8 = true;
				}
				else if (string.IsNullOrWhiteSpace(text4) && Math.Abs(anon2.AvgV - boundingBoxXYZ_0.Min.Y) <= 250.0 / 381.0)
				{
					flag8 = true;
				}
			}
			{
				foreach (dynamic item3 in list6)
				{
					List<Rebar> list7 = item3.Layer;
					double num12 = item3.VTarget;
					List<Rebar> list8 = new List<Rebar>();
					List<Rebar> list9 = new List<Rebar>();
					bool flag9 = item3.IsMainLayer;
					Log($"[DIAGNOSTIC] Processing Layer (IsMainLayer={flag9}). Checking for Extra Bars... (BeamLen={double_6:F2})");
					if (!flag9)
					{
						list8.AddRange(list7);
					}
					else
					{
						foreach (Rebar item4 in list7)
						{
							double num13 = 0.0;
							Parameter parameter5 = ((Element)item4).get_Parameter(BuiltInParameter.REBAR_ELEM_LENGTH);
							if (parameter5 == null || !parameter5.HasValue)
							{
								try
								{
									foreach (Curve item5 in item4.GetShapeDrivenAccessor().ComputeDrivingCurves())
									{
										num13 += item5.Length;
									}
								}
								catch
								{
								}
							}
							else
							{
								num13 = parameter5.AsDouble();
							}
							Parameter parameter6 = item4.LookupParameter("@HT_RebarTag");
							object obj6;
							if (parameter6 != null)
							{
								obj6 = parameter6.AsString();
								if (obj6 != null)
								{
									goto IL_0fa8;
								}
							}
							else
							{
								obj6 = null;
							}
							obj6 = "";
							goto IL_0fa8;
							IL_0fa8:
							string text5 = (string)obj6;
							bool flag10 = text5.IndexOf("GiaCuong", StringComparison.OrdinalIgnoreCase) >= 0 || text5.IndexOf("GC", StringComparison.OrdinalIgnoreCase) >= 0;
							bool flag11 = text5.Equals("ThepChuTrenL1", StringComparison.OrdinalIgnoreCase) || text5.Equals("ThepChuDuoiL1", StringComparison.OrdinalIgnoreCase);
							if (flag10 || (!flag11 && double_6 > 0.0 && num13 > 0.0 && num13 < double_6 * 0.85))
							{
								list9.Add(item4);
								Log($"[DIAGNOSTIC] Bar {item4.Id} classified as SameLayerExtra (IsExplicitExtra={flag10}, BarLen={num13:F2} < 0.85*{double_6:F2})");
							}
							else
							{
								list8.Add(item4);
								Log($"[DIAGNOSTIC] Bar {item4.Id} classified as MAIN (BarLen={num13:F2} >= 0.85*{double_6:F2})");
							}
						}
					}
					if (list9.Any())
					{
						if (!bool_0)
						{
							Log($"Skipping {list9.Count} SameLayerExtra bars (User disabled Side Tags).");
						}
						else
						{
							double num14 = item3.LayerAvgV;
							double num15 = (boundingBoxXYZ_0.Min.Y + boundingBoxXYZ_0.Max.Y) / 2.0;
							bool flag12 = num14 > num15;
							double num16 = num14 + ((!flag12) ? (0.0 - double_4) : double_4);
							Log($"Tagging {list9.Count} SameLayerExtra bars at BaseV={num14:F3}, TargetV={num16:F3}");
							if (elementId_3 != null || elementId_2 != null)
							{
								ElementId elementId = elementId_3 ?? elementId_2;
								bool flag13;
								if (!(flag13 = list9.Count > 1) && list9.Count == 1 && list9[0].NumberOfBarPositions > 1)
								{
									flag13 = true;
								}
								if (!flag13 || !(elementId_0 != null))
								{
									ABUUosjGlhs(document_0, view_0, list9, elementId, double_0 + double_1, num16, double_7);
								}
								else
								{
									List<Rebar> list10 = new List<Rebar>();
									List<XYZ> list11 = new List<XYZ>();
									double lmSPjpqs0qQ = 25.0 / 762.0;
									foreach (Rebar item6 in list9)
									{
										XYZ xYZ = (rgtUonK14L0(item6, view_0) ?? XYZ.Zero) - view_0.Origin;
										XYZ KhDPjzZq74d = new XYZ(xYZ.DotProduct(view_0.RightDirection), xYZ.DotProduct(view_0.UpDirection), 0.0);
										if (!list11.Any((XYZ p) => p.DistanceTo(KhDPjzZq74d) < lmSPjpqs0qQ))
										{
											list10.Add(item6);
											list11.Add(KhDPjzZq74d);
										}
									}
									if (!dsTUoU0I2Lg(document_0, view_0, list10, elementId_0, elementId, double_8, double_0 + double_1, num16))
									{
										ABUUosjGlhs(document_0, view_0, list9, elementId, double_0 + double_1, num16, double_7);
									}
								}
							}
						}
					}
					if (list8.Any())
					{
						list7 = list8;
						Log($"Processing Layer (Main) Tag at VTarget={num12:F3}");
						List<Rebar> list12 = list7.ToList();
						double KUKPjdZRTnE = 25.0 / 762.0;
						List<Rebar> list13 = new List<Rebar>();
						List<XYZ> list14 = new List<XYZ>();
						foreach (Rebar item7 in list12)
						{
							XYZ xYZ2 = rgtUonK14L0(item7, view_0);
							if (xYZ2 == null)
							{
								xYZ2 = XYZ.Zero;
							}
							XYZ xYZ3 = xYZ2 - view_0.Origin;
							double num17 = xYZ3.DotProduct(view_0.RightDirection);
							double num18 = xYZ3.DotProduct(view_0.UpDirection);
							XYZ O7APNsEUuh5 = new XYZ(num17, num18, 0.0);
							if (list14.Any((XYZ p) => p.DistanceTo(O7APNsEUuh5) < KUKPjdZRTnE))
							{
								Log($"Bar {item7.Id.Value}: Coincident in View Plane - Skipping.");
								continue;
							}
							list13.Add(item7);
							list14.Add(O7APNsEUuh5);
							Log($"Bar {item7.Id.Value}: Unique View Pos ({num17:F3}, {num18:F3})");
						}
						Log($"After processing: {list13.Count} bars for MRA from {list7.Count} total");
						bool flag14;
						if (!(flag14 = list13.Count > 1) && list13.Count == 1 && list13[0].NumberOfBarPositions > 1)
						{
							flag14 = true;
						}
						if (!flag14)
						{
							Log($"Only {list13.Count} bar(s). Using single tags.");
							ABUUosjGlhs(document_0, view_0, list7, elementId_1, double_0 + double_1, num12);
						}
						else if (!(elementId_0 != null))
						{
							Log("Warning: No MultiTagTypeId. using Single Tags.");
							ABUUosjGlhs(document_0, view_0, list13, elementId_1, double_0 + double_1, num12);
						}
						else if (dsTUoU0I2Lg(document_0, view_0, list13, elementId_0, elementId_1, double_8, double_0 + double_1, num12))
						{
						}
					}
					else
					{
						Log("No Main Bars left in this layer after Extra separation.");
					}
				}
				return;
			}
		}
		Log("No valid main bars found after filtering stirrups.");
	}

	private bool dsTUoU0I2Lg(Document document_0, View view_0, List<Rebar> list_0, ElementId elementId_0, ElementId elementId_1, double double_0, double double_1, double double_2)
	{
		try
		{
			List<ElementId> list = list_0.Select((Rebar b) => b.Id).ToList();
			if (list.Any())
			{
				if (!erWUoLun6yu(document_0, view_0, list, elementId_0, double_0, double_1, double_2, list_0))
				{
					if (list_0.Count > 2)
					{
						Log($"Attempting MRA Subset Recovery for {list_0.Count} bars...");
						List<Rebar> list2 = list_0.Take(list_0.Count - 1).ToList();
						Rebar item = list_0.Last();
						List<ElementId> list_1 = list2.Select((Rebar b) => b.Id).ToList();
						if (erWUoLun6yu(document_0, view_0, list_1, elementId_0, double_0, double_1, double_2, list2))
						{
							Log("Recovered MRA for subset (0..N-1). Tagging remainder single.");
							ABUUosjGlhs(document_0, view_0, new List<Rebar> { item }, elementId_1, double_1, double_2);
							return true;
						}
						List<Rebar> list3 = list_0.Skip(1).ToList();
						Rebar item2 = list_0.First();
						List<ElementId> list_2 = list3.Select((Rebar b) => b.Id).ToList();
						if (erWUoLun6yu(document_0, view_0, list_2, elementId_0, double_0, double_1, double_2, list3))
						{
							Log("Recovered MRA for subset (1..N). Tagging remainder single.");
							ABUUosjGlhs(document_0, view_0, new List<Rebar> { item2 }, elementId_1, double_1, double_2);
							return true;
						}
					}
					Log("MRA Creation failed for group/subsets. Fallback to Single Tags.");
					ABUUosjGlhs(document_0, view_0, list_0, elementId_1, double_1, double_2);
					return true;
				}
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			Log("Error CreateMultiTag wrapper: " + ex.Message);
			return false;
		}
	}

	private bool erWUoLun6yu(Document document_0, View view_0, List<ElementId> list_0, ElementId elementId_0, double double_0, double double_1, double double_2, List<Rebar> list_1)
	{
		try
		{
			if (document_0.GetElement(elementId_0) is MultiReferenceAnnotationType multiReferenceAnnotationType)
			{
				Log($"MRA Type: Name='{multiReferenceAnnotationType.Name}', Id={multiReferenceAnnotationType.Id.Value}");
				try
				{
					ElementId dimensionStyleId = multiReferenceAnnotationType.DimensionStyleId;
					if (document_0.GetElement(dimensionStyleId) is DimensionType dimensionType)
					{
						Log($"Dimension Style: Name='{dimensionType.Name}', StyleType={dimensionType.StyleType}");
					}
				}
				catch
				{
				}
				MultiReferenceAnnotationOptions multiReferenceAnnotationOptions = new MultiReferenceAnnotationOptions(multiReferenceAnnotationType);
				foreach (ElementId item in list_0)
				{
					if (document_0.GetElement(item) is Rebar { NumberOfBarPositions: var numberOfBarPositions })
					{
						Log($"Rebar {item.Value}: NumberOfBarPositions = {numberOfBarPositions}");
					}
				}
				multiReferenceAnnotationOptions.SetElementsToDimension(list_0);
				multiReferenceAnnotationOptions.DimensionPlaneNormal = view_0.ViewDirection;
				XYZ xYZ = view_0.RightDirection;
				Log($"VIEW DEBUG: ViewDir={view_0.ViewDirection}, RightDir={view_0.RightDirection}, UpDir={view_0.UpDirection}");
				XYZ zero = XYZ.Zero;
				int num = 0;
				foreach (Rebar item2 in list_1)
				{
					try
					{
						Curve curve = item2.GetShapeDrivenAccessor().ComputeDrivingCurves().FirstOrDefault();
						if (curve != null)
						{
							XYZ xYZ2 = (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize();
							zero += xYZ2;
							num++;
							Log($"Bar {item2.Id.Value}: Tangent={xYZ2}");
						}
					}
					catch (Exception ex)
					{
						Log($"Bar {item2.Id.Value} Tangent Error: {ex.Message}");
					}
				}
				Log($"Average Tangent: {zero}, ValidCount={num}");
				if (num <= 0)
				{
					Log("WARNING: No valid tangents found. Using default RightDirection.");
				}
				else
				{
					zero = (zero / num).Normalize();
					Log($"Normalized AvgTangent: {zero}");
					XYZ xYZ3 = zero.CrossProduct(view_0.ViewDirection);
					double num2 = Math.Abs(zero.DotProduct(view_0.ViewDirection));
					Log($"Tangent dot ViewDir: {num2:F3}, Cross Length={xYZ3.GetLength():F3}");
					if (num2 >= 0.5 || !(xYZ3.GetLength() > 0.001))
					{
						Log("Bar is POINT (perpendicular to view). Using Spacing Direction.");
						List<XYZ> list = new List<XYZ>();
						foreach (Rebar item3 in list_1)
						{
							int numberOfBarPositions2 = item3.NumberOfBarPositions;
							IList<Curve> centerlineCurves = item3.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
							if (centerlineCurves == null || centerlineCurves.Count <= 0)
							{
								continue;
							}
							Curve curve2 = centerlineCurves[0];
							XYZ point = (curve2.GetEndPoint(0) + curve2.GetEndPoint(1)) / 2.0;
							for (int i = 0; i < numberOfBarPositions2; i++)
							{
								try
								{
									XYZ xYZ4 = item3.GetShapeDrivenAccessor().GetBarPositionTransform(i).OfPoint(point);
									list.Add(xYZ4);
									Log($"Bar {item3.Id.Value} pos {i}: actualPt = ({xYZ4.X:F3}, {xYZ4.Y:F3}, {xYZ4.Z:F3})");
								}
								catch (Exception ex2)
								{
									Log($"Bar {item3.Id.Value} pos {i}: Error - {ex2.Message}");
								}
							}
						}
						if (list.Count > 1)
						{
							double num3 = list.Min((XYZ p) => p.DotProduct(view_0.RightDirection));
							double num4 = list.Max((XYZ p) => p.DotProduct(view_0.RightDirection));
							double num5 = list.Min((XYZ p) => p.DotProduct(view_0.UpDirection));
							double num6 = list.Max((XYZ p) => p.DotProduct(view_0.UpDirection));
							double num7 = num4 - num3;
							double num8 = num6 - num5;
							Log($"Bar spread (from {list.Count} positions): U-range={num7:F3}, V-range={num8:F3}");
							if (num7 <= num8 || !(num7 > 0.0001))
							{
								if (num8 > 0.0001)
								{
									xYZ = view_0.UpDirection;
									Log("Using VERTICAL DimDir (bars spread in Z)");
								}
							}
							else
							{
								xYZ = view_0.RightDirection;
								Log("Using HORIZONTAL DimDir (bars spread in X)");
							}
						}
					}
					else
					{
						xYZ = xYZ3.Normalize();
						Log($"Using CROSS as DimDir: {xYZ}");
					}
				}
				Log($"FINAL DimDir: {xYZ}");
				multiReferenceAnnotationOptions.DimensionLineDirection = xYZ;
				list_1.Average((Rebar b) =>
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)b).get_BoundingBox(view_0);
					return (boundingBoxXYZ != null) ? ((boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0) : 0.0;
				});
				XYZ xyz_ = new XYZ(double_0, double_2, 0.0);
				multiReferenceAnnotationOptions.DimensionLineOrigin = LZ7U4pU0Ygq(xyz_, view_0);
				XYZ xyz_2 = new XYZ(double_1, double_2, 0.0);
				multiReferenceAnnotationOptions.TagHeadPosition = LZ7U4pU0Ygq(xyz_2, view_0);
				MultiReferenceAnnotation.Create(document_0, view_0.Id, multiReferenceAnnotationOptions);
				Log($"MRA created successfully for {list_0.Count} bars with Dir {xYZ}");
				return true;
			}
			Log("MRA Type is NULL");
			return false;
		}
		catch (Exception ex3)
		{
			Log("MRA Internal Error: " + ex3.Message);
			return false;
		}
	}

	private Reference RwLUoC5gDtv(Rebar rebar_0, View view_0)
	{
		try
		{
			using (IEnumerator<Subelement> enumerator = rebar_0.GetSubelements().GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					return enumerator.Current.GetReference();
				}
			}
			return dEaUoxiLidu(rebar_0, view_0);
		}
		catch
		{
			return null;
		}
	}

	public void Log(string message)
	{
		try
		{
			string text = "C:\\Temp";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.AppendAllText(Path.Combine(text, "HtRebarLog.txt"), $"{DateTime.Now}: {message}\n");
		}
		catch
		{
		}
	}

	private List<Rebar> VyrUoittGjv(List<Rebar> list_0, View view_0)
	{
		return (from r in list_0
			group r by r.Id into g
			select g.First()).ToList();
	}

	public void sGvUoeiy3Iw(Document document_0, ViewSection viewSection_0, FamilyInstance familyInstance_0, List<Rebar> list_0, ElementId elementId_0, ElementId elementId_1, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, bool bool_0, double double_10, ElementId elementId_2 = null, ElementId elementId_3 = null, ElementId elementId_4 = null, bool bool_1 = true)
	{
		List<Rebar> list = new FilteredElementCollector(document_0, viewSection_0.Id).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().Cast<Rebar>()
			.ToList();
		Log($"TagBeamRebarsStacked: Collected {list.Count} bars from View {viewSection_0.Name} (Input had {list_0?.Count ?? 0})");
		if (!list.Any())
		{
			return;
		}
		list = VyrUoittGjv(list, viewSection_0);
		document_0.Regenerate();
		XYZ rightDirection = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		XYZ viewDirection = viewSection_0.ViewDirection;
		XYZ origin = viewSection_0.Origin;
		double num = double.MinValue;
		double num2 = double.MaxValue;
		double num3 = 0.0;
		double num4 = -1.0;
		double num5 = 1.0;
		try
		{
			Options options = new Options
			{
				ComputeReferences = true,
				DetailLevel = ViewDetailLevel.Fine
			};
			GeometryElement geometryElement_ = ((Element)familyInstance_0).get_Geometry(options);
			Solid solid = (from s in tsxUocug4q3(geometryElement_)
				orderby s.Volume descending
				select s).FirstOrDefault();
			if (!(solid != null))
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)viewSection_0);
				if (boundingBoxXYZ != null)
				{
					num2 = boundingBoxXYZ.Min.X;
					num = boundingBoxXYZ.Max.X;
					num4 = boundingBoxXYZ.Min.Y;
					num5 = boundingBoxXYZ.Max.Y;
					num3 = (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0;
				}
			}
			else
			{
				Log("Using Model Geometry (Standard) - Manual Projection.");
				num4 = double.MaxValue;
				num5 = double.MinValue;
				foreach (Edge edge in solid.Edges)
				{
					XYZ[] array = NgFU4dD9UVh(edge);
					for (int num6 = 0; num6 < array.Length; num6++)
					{
						XYZ xYZ = array[num6] - origin;
						double num7 = xYZ.DotProduct(rightDirection);
						double num8 = xYZ.DotProduct(upDirection);
						if (!(num7 <= num))
						{
							num = num7;
						}
						if (!(num7 >= num2))
						{
							num2 = num7;
						}
						if (!(num8 <= num5))
						{
							num5 = num8;
						}
						if (!(num8 >= num4))
						{
							num4 = num8;
						}
					}
				}
				if (!(num4 <= num5))
				{
					num4 = -1.0;
					num5 = 1.0;
				}
				num3 = (num4 + num5) / 2.0;
				Log($"Tight Box Calculated: X[{num2:F3}, {num:F3}], YMid={num3:F3}");
			}
		}
		catch (Exception ex)
		{
			Log("TightBox Error: " + ex.Message);
		}
		if (!(num2 >= num))
		{
			double num9 = 125.0 / 381.0;
			int count = list.Count;
			List<Rebar> list2 = new List<Rebar>();
			foreach (Rebar item in list)
			{
				ElementId elementId = null;
				try
				{
					elementId = item.GetHostId();
				}
				catch
				{
				}
				if (!(elementId == familyInstance_0.Id))
				{
					bool flag = false;
					try
					{
						IList<Curve> centerlineCurves = item.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
						if (centerlineCurves != null && centerlineCurves.Count > 0)
						{
							Plane.CreateByNormalAndOrigin(viewSection_0.ViewDirection, viewSection_0.Origin);
							double num10 = double.MaxValue;
							double num11 = double.MinValue;
							foreach (Curve item2 in centerlineCurves)
							{
								XYZ[] array = new XYZ[3]
								{
									item2.GetEndPoint(0),
									item2.Evaluate(0.5, normalized: true),
									item2.GetEndPoint(1)
								};
								for (int num6 = 0; num6 < array.Length; num6++)
								{
									double num12 = (array[num6] - viewSection_0.Origin).DotProduct(viewSection_0.RightDirection);
									if (!(num12 >= num10))
									{
										num10 = num12;
									}
									if (!(num12 <= num11))
									{
										num11 = num12;
									}
								}
							}
							if (num11 >= num2 - num9 && num10 <= num + num9)
							{
								flag = true;
							}
						}
					}
					catch
					{
					}
					if (!flag)
					{
						BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox((View)viewSection_0);
						if (boundingBoxXYZ2 != null)
						{
							flag = !(boundingBoxXYZ2.Max.X < num2 - num9) && boundingBoxXYZ2.Min.X <= num + num9;
						}
					}
					if (flag)
					{
						list2.Add(item);
					}
				}
				else
				{
					list2.Add(item);
				}
			}
			if (list2.Count != 0 || count <= 0)
			{
				if (list.Count != list2.Count)
				{
					Log($"[FILTER] Removed {count - list2.Count} bars outside beam width. Remaining: {list2.Count}");
				}
				list = list2;
			}
			else
			{
				Log($"[FILTER WARNING] Filter removed ALL {count} bars! Tolerance={num9 * 304.8:F0}mm. Rolling back (Keeping all bars).");
				list = list;
			}
		}
		List<Rebar> list3 = new List<Rebar>();
		List<Rebar> list4 = new List<Rebar>();
		foreach (Rebar item3 in list)
		{
			if (item3 != null && item3.IsValidObject)
			{
				try
				{
					item3.SetUnobscuredInView(viewSection_0, unobscured: true);
				}
				catch
				{
				}
			}
		}
		document_0.Regenerate();
		foreach (Rebar item4 in list)
		{
			if (item4 == null || !item4.IsValidObject)
			{
				continue;
			}
			bool flag2 = false;
			try
			{
				Parameter parameter = item4.LookupParameter("@HT_RebarTag");
				if (parameter != null && parameter.HasValue)
				{
					string text = parameter.AsString();
					if (!string.IsNullOrEmpty(text) && text.IndexOf("Dai", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						flag2 = true;
					}
				}
				if (!flag2)
				{
					if (!(document_0.GetElement(item4.GetShapeId()) is RebarShape { RebarStyle: RebarStyle.StirrupTie }))
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor = item4.GetShapeDrivenAccessor();
						if (shapeDrivenAccessor == null)
						{
							BoundingBoxXYZ boundingBoxXYZ3 = ((Element)item4).get_BoundingBox((View)viewSection_0);
							if (boundingBoxXYZ3 == null || (Math.Abs(boundingBoxXYZ3.Max.X - boundingBoxXYZ3.Min.X) <= 0.2 && !(Math.Abs(boundingBoxXYZ3.Max.Y - boundingBoxXYZ3.Min.Y) > 0.2)))
							{
								Log("-> Classified as Main Bar (Fallback)");
							}
							else
							{
								flag2 = true;
								Log("-> Classified as Stirrup (BBox Fallback)");
							}
						}
						else
						{
							XYZ normal = shapeDrivenAccessor.Normal;
							double num13 = normal.AngleTo(viewDirection);
							double value = num13 * 180.0 / Math.PI;
							Log($"Rebar {item4.Id} Normal Check: Angle={value:F2} deg (Rad={num13:F3}). ViewDir={viewDirection}, Normal={normal}");
							if (!(num13 >= 0.78) || !(Math.Abs(num13 - Math.PI) >= 0.78))
							{
								flag2 = true;
								Log("-> Classified as Stirrup (Geometric)");
							}
							else
							{
								Log("-> Classified as Main Bar (Angle too large > 45 deg)");
							}
						}
					}
					else
					{
						flag2 = true;
					}
				}
			}
			catch
			{
			}
			if (!flag2)
			{
				list3.Add(item4);
			}
			else
			{
				list4.Add(item4);
			}
		}
		Log($"Classification result: {list3.Count} Main Bars, {list4.Count} Stirrups");
		if (list3.Any())
		{
			BoundingBoxXYZ boundingBoxXYZ4 = new BoundingBoxXYZ();
			boundingBoxXYZ4.Min = new XYZ(num2, num4, 0.0);
			boundingBoxXYZ4.Max = new XYZ(num, num5, 0.0);
			double num14 = 0.0;
			Parameter parameter2 = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.STRUCTURAL_FRAME_CUT_LENGTH);
			if (parameter2 == null || !parameter2.HasValue)
			{
				parameter2 = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.INSTANCE_LENGTH_PARAM);
				if (parameter2 != null && parameter2.HasValue)
				{
					num14 = parameter2.AsDouble();
				}
			}
			else
			{
				num14 = parameter2.AsDouble();
			}
			if (!(num14 >= 0.01) && familyInstance_0.Location is LocationCurve locationCurve)
			{
				num14 = locationCurve.Curve.Length;
			}
			AKLUoHbEI9i(document_0, viewSection_0, list3, elementId_1, elementId_0, boundingBoxXYZ4, num, double_0, double_6, double_7, double_9, double_8, elementId_2, num14, double_10, elementId_4, bool_1);
		}
		if (!list4.Any())
		{
			Log("No Stirrups found to tag.");
		}
		else if (!(elementId_2 == null) || !(elementId_0 == null))
		{
			Options options2 = new Options
			{
				View = viewSection_0,
				ComputeReferences = true
			};
			int num15 = 0;
			double num16 = 0.0;
			Dictionary<ElementId, (double, double)> dictionary = new Dictionary<ElementId, (double, double)>();
			foreach (Rebar item5 in list4)
			{
				GeometryElement geometryElement = ((Element)item5).get_Geometry(options2);
				if (geometryElement == null)
				{
					continue;
				}
				double num17 = double.MaxValue;
				double num18 = double.MinValue;
				double num19 = double.MaxValue;
				double num20 = double.MinValue;
				bool flag3 = false;
				foreach (GeometryObject item6 in geometryElement)
				{
					if (!(item6 is Curve curve))
					{
						continue;
					}
					XYZ[] array = new XYZ[2]
					{
						curve.GetEndPoint(0),
						curve.GetEndPoint(1)
					};
					foreach (XYZ point in array)
					{
						XYZ xYZ2 = viewSection_0.CropBox.Transform.Inverse.OfPoint(point);
						if (!(xYZ2.X >= num17))
						{
							num17 = xYZ2.X;
						}
						if (!(xYZ2.X <= num18))
						{
							num18 = xYZ2.X;
						}
						if (!(xYZ2.Y >= num19))
						{
							num19 = xYZ2.Y;
						}
						if (!(xYZ2.Y <= num20))
						{
							num20 = xYZ2.Y;
						}
						flag3 = true;
					}
				}
				if (flag3)
				{
					double num21 = Math.Abs(num18 - num17);
					double num22 = Math.Abs(num20 - num19);
					dictionary[item5.Id] = (num21, num22);
					if (!(num21 <= num16))
					{
						num16 = num21;
					}
					ky3UolgJUfP($"Stirrup {item5.Id} (Pre-Calc): W={num21:F3}, H={num22:F3}");
				}
			}
			Log($"Stirrup Classification: Max Width = {num16:F3}");
			foreach (Rebar item7 in list4)
			{
				Reference reference = null;
				XYZ xYZ3 = null;
				GeometryElement geometryElement2 = ((Element)item7).get_Geometry(options2);
				if (geometryElement2 == null || !geometryElement2.Any())
				{
					Log($"Stirrup {item7.Id}: View Geometry Empty. Trying Model Geometry (Medium Detail)...");
					Options options3 = new Options
					{
						ComputeReferences = true,
						DetailLevel = ViewDetailLevel.Medium,
						IncludeNonVisibleObjects = true
					};
					geometryElement2 = ((Element)item7).get_Geometry(options3);
				}
				if (geometryElement2 == null)
				{
					continue;
				}
				Curve curve2 = null;
				double num23 = -1.0;
				foreach (GeometryObject item8 in geometryElement2)
				{
					if (item8 is Curve { Length: var length } curve3 && length > num23)
					{
						num23 = length;
						curve2 = curve3;
					}
				}
				if (!(curve2 != null))
				{
					Log($"Stirrup {item7.Id} No Curve Found! Geometry Count: {geometryElement2.Count()}");
					foreach (GeometryObject item9 in geometryElement2)
					{
						Log(" - Type: " + item9.GetType().Name);
					}
				}
				else
				{
					Log($"Stirrup {item7.Id} Selected Curve ({curve2.GetType().Name}): L={num23:F3}");
					xYZ3 = (curve2.GetEndPoint(0) + curve2.GetEndPoint(1)) / 2.0;
					reference = curve2.Reference;
				}
				if (xYZ3 == null)
				{
					foreach (GeometryObject item10 in geometryElement2)
					{
						if (item10 is Solid { Volume: not (<=0.0) } solid2)
						{
							xYZ3 = solid2.ComputeCentroid();
							break;
						}
					}
				}
				if (xYZ3 == null)
				{
					continue;
				}
				if (reference == null)
				{
					reference = RwLUoC5gDtv(item7, viewSection_0);
				}
				XYZ xYZ4 = viewSection_0.CropBox.Transform.Inverse.OfPoint(xYZ3);
				double y = xYZ4.Y;
				double z = xYZ4.Z;
				double num24 = 0.0;
				double num25 = 0.0;
				if (dictionary.ContainsKey(item7.Id))
				{
					num24 = dictionary[item7.Id].Item1;
					num25 = dictionary[item7.Id].Item2;
				}
				bool flag4 = num24 > num25 * 1.5;
				bool flag5 = !(num24 >= num16 * 0.8) && !flag4;
				double num26 = double_3;
				bool flag6 = false;
				if (!flag4)
				{
					if (!flag5)
					{
						num26 = double_3;
						flag6 = false;
						ky3UolgJUfP($"Stirrup {item7.Id}: Classified as MAIN (Offsets: {double_3:F3})");
					}
					else
					{
						num26 = double_5;
						flag6 = false;
						ky3UolgJUfP($"Stirrup {item7.Id}: Classified as VERTICAL (Offsets: {double_5:F3})");
					}
				}
				else
				{
					num26 = double_4;
					flag6 = true;
					ky3UolgJUfP($"Stirrup {item7.Id}: Classified as HORIZONTAL (Offsets: {double_4:F3})");
				}
				double num27 = ((!bool_0) ? (num + double_2) : (num2 - double_2));
				XYZ xyz_ = new XYZ(num27, y + num26, z);
				XYZ headPos = LZ7U4pU0Ygq(xyz_, viewSection_0);
				ElementId tagTypeId = ((bool_0 && elementId_3 != null) ? elementId_3 : (elementId_2 ?? elementId_0));
				if (!flag6)
				{
					CreateTag(document_0, viewSection_0, item7, reference, tagTypeId, headPos, horizontal: true, bool_0, double_10);
				}
				else
				{
					double num28 = ((!bool_0) ? (-1.0) : 1.0) * double_10;
					XYZ xyz_2 = new XYZ(num27 + num28, y, z);
					XYZ leaderEndTarget = LZ7U4pU0Ygq(xyz_2, viewSection_0);
					CreateTag(document_0, viewSection_0, item7, reference, tagTypeId, headPos, horizontal: true, bool_0, double_10, leaderEndTarget, useFreeEnd: true);
				}
				num15++;
			}
			if (num15 == 0)
			{
				Log("No visible stirrups found to tag.");
			}
		}
		else
		{
			Log("Stirrup Tag Type ID is null!");
		}
	}

	private void CreateTag(Document doc, View view, Rebar bar, Reference specificRef, ElementId tagTypeId, XYZ headPos, bool horizontal, bool isLeft = false, double shoulderLength = 0.05, XYZ leaderEndTarget = null, bool useFreeEnd = false, XYZ explicitElbow = null)
	{
		try
		{
			Reference reference = specificRef;
			IndependentTag independentTag = null;
			if (reference != null)
			{
				try
				{
					independentTag = IndependentTag.Create(doc, tagTypeId, view.Id, reference, addLeader: true, TagOrientation.Horizontal, headPos);
				}
				catch (Autodesk.Revit.Exceptions.ArgumentException)
				{
					reference = null;
				}
			}
			if (independentTag == null)
			{
				reference = RwLUoC5gDtv(bar, view);
				if (reference != null)
				{
					try
					{
						independentTag = IndependentTag.Create(doc, tagTypeId, view.Id, reference, addLeader: true, TagOrientation.Horizontal, headPos);
					}
					catch (Exception ex2)
					{
						Log("Strategy 2 Failed: " + ex2.Message);
					}
				}
			}
			if (independentTag == null)
			{
				try
				{
					Log($"Strategy 3: Using Element Reference for Stirrup {bar.Id}");
					reference = new Reference(bar);
					independentTag = IndependentTag.Create(doc, tagTypeId, view.Id, reference, addLeader: true, TagOrientation.Horizontal, headPos);
				}
				catch (Exception ex3)
				{
					Log("Strategy 3 Failed: " + ex3.Message);
				}
			}
			if (independentTag == null)
			{
				Log($"Failed to create tag for stirrup {bar.Id}");
				return;
			}
			independentTag.TagHeadPosition = headPos;
			if (!independentTag.HasLeader)
			{
				independentTag.HasLeader = true;
				doc.Regenerate();
			}
			if (useFreeEnd)
			{
				try
				{
					independentTag.LeaderEndCondition = LeaderEndCondition.Free;
				}
				catch
				{
				}
				doc.Regenerate();
				try
				{
					if (reference != null)
					{
						XYZ rightDirection = view.RightDirection;
						XYZ xYZ = new XYZ(rightDirection.X, rightDirection.Y, 0.0);
						xYZ = ((!xYZ.IsZeroLength()) ? xYZ.Normalize() : view.RightDirection);
						ky3UolgJUfP($"View Vectors: Right={view.RightDirection}, Up={view.UpDirection}, FlatRight={xYZ}");
						XYZ xYZ2 = (isLeft ? xYZ : (-xYZ));
						XYZ xYZ3 = headPos + xYZ2 * shoulderLength;
						if (explicitElbow != null)
						{
							xYZ3 = explicitElbow;
						}
						ky3UolgJUfP($"Tag {independentTag.Id}: Condition={independentTag.LeaderEndCondition}, Head={headPos}, Shoulder={shoulderLength}, ElbowVec={xYZ2}");
						if (leaderEndTarget != null)
						{
							independentTag.SetLeaderEnd(reference, leaderEndTarget);
							ky3UolgJUfP($"Tag {independentTag.Id}: SetLeaderEnd Success to {leaderEndTarget}");
						}
						independentTag.SetLeaderElbow(reference, xYZ3);
						ky3UolgJUfP($"Tag {independentTag.Id}: SetLeaderElbow Success to {xYZ3}");
					}
					return;
				}
				catch (Exception ex4)
				{
					Log("SetLeaderElbow Failed: " + ex4.Message);
					ky3UolgJUfP($"Tag {independentTag.Id}: SetLeaderElbow Failed: {ex4.Message}");
					return;
				}
			}
			try
			{
				independentTag.LeaderEndCondition = LeaderEndCondition.Attached;
				Log($"Tag {independentTag.Id} Created Successfully (Attached). Head: {headPos}");
			}
			catch (Exception ex5)
			{
				Log($"Tag {independentTag.Id} Failed to Attach: {ex5.Message}");
			}
		}
		catch (Exception ex6)
		{
			Log("Error single tag: " + ex6.Message);
		}
	}

	private void ky3UolgJUfP(string string_0)
	{
		try
		{
			File.AppendAllText("C:\\Temp\\HtDebug.txt", $"{DateTime.Now}: {string_0}\n");
		}
		catch
		{
		}
	}

	private List<XYZ> UD3UoM9kWhA(Rebar rebar_0, View view_0)
	{
		List<XYZ> list = new List<XYZ>();
		try
		{
			Options options = new Options
			{
				View = view_0,
				ComputeReferences = false
			};
			GeometryElement geometryElement = ((Element)rebar_0).get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					if (item is Solid { Volume: >0.0 } solid)
					{
						list.Add(solid.ComputeCentroid());
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private int YR5Uo9IfcmY(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return 1;
		}
		if (string_0.IndexOf("ThepChu", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("Chính", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("Main", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return 1;
		}
		Match match = Regex.Match(string_0, "L([1-5])(?!\\d)");
		if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result))
		{
			if (string_0.IndexOf("Lớp 2", StringComparison.OrdinalIgnoreCase) < 0 && string_0.IndexOf("Lop 2", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (string_0.IndexOf("Lớp 3", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("Lop 3", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return 3;
				}
				return 1;
			}
			return 2;
		}
		return result;
	}

	private Reference dEaUoxiLidu(Rebar rebar_0, View view_0)
	{
		try
		{
			Options options = new Options
			{
				View = view_0,
				ComputeReferences = true
			};
			GeometryElement geometryElement_ = ((Element)rebar_0).get_Geometry(options);
			return fU8UomZWIPp(geometryElement_) ?? hQlUojBhv2G(geometryElement_);
		}
		catch
		{
			return null;
		}
	}

	private Reference fU8UomZWIPp(GeometryElement geometryElement_0)
	{
		if (geometryElement_0 == null)
		{
			return null;
		}
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Curve { Reference: not null, Reference: var reference }))
			{
				if (item is GeometryInstance geometryInstance)
				{
					Reference reference2 = fU8UomZWIPp(geometryInstance.GetInstanceGeometry());
					if (reference2 != null)
					{
						return reference2;
					}
				}
				continue;
			}
			return reference;
		}
		return null;
	}

	private Reference hQlUojBhv2G(GeometryElement geometryElement_0)
	{
		if (geometryElement_0 == null)
		{
			return null;
		}
		foreach (GeometryObject item in geometryElement_0)
		{
			if (item is Solid solid && solid.Faces.Size > 0)
			{
				foreach (Face face in solid.Faces)
				{
					if (face.Reference != null)
					{
						return face.Reference;
					}
				}
			}
			if (item is GeometryInstance geometryInstance)
			{
				Reference reference = hQlUojBhv2G(geometryInstance.GetInstanceGeometry());
				if (reference != null)
				{
					return reference;
				}
			}
		}
		return null;
	}

	public void eXbUoNd9Awa(Document document_0, View view_0, FamilyInstance familyInstance_0, Element element_0, double double_0)
	{
		Log($"PlaceBreakLine: Called for Beam {familyInstance_0.Id}");
		if (!(element_0 is FamilySymbol familySymbol))
		{
			Log("PlaceBreakLine: breakLineElem is null or not a FamilySymbol.");
			return;
		}
		if (!familySymbol.IsActive)
		{
			familySymbol.Activate();
		}
		Solid solid = cSqUoT62jYG(familyInstance_0);
		if (!(solid == null))
		{
			vNnUo3RgiGo(solid, view_0, out var double_1, out var double_2, out var double_3);
			List<r4PQfXPj8NAZxBbgfBrj> list = oeaUoRqaAO5(document_0, familyInstance_0, view_0, double_1, double_2, double_3);
			if (!list.Any())
			{
				Log("PlaceBreakLine: No intersecting floors found.");
			}
			{
				foreach (r4PQfXPj8NAZxBbgfBrj item in list)
				{
					double num = item.TopZ - item.Thickness / 2.0;
					double thickness = item.Thickness;
					double num2 = num - view_0.Origin.DotProduct(view_0.UpDirection);
					XYZ xyz_ = view_0.Origin + view_0.RightDirection * (double_1 - double_0) + view_0.UpDirection * num2;
					if (item.HasLeft)
					{
						try
						{
							AUqUoJRGoSs(document_0, view_0, familySymbol, xyz_, thickness, bool_0: true);
						}
						catch (Exception ex)
						{
							Log("Failed to place Left BreakLine: " + ex.Message);
						}
					}
					XYZ xyz_2 = view_0.Origin + view_0.RightDirection * (double_2 + double_0) + view_0.UpDirection * num2;
					if (item.HasRight)
					{
						try
						{
							AUqUoJRGoSs(document_0, view_0, familySymbol, xyz_2, thickness, bool_0: false);
						}
						catch (Exception ex2)
						{
							Log("Failed to place Right BreakLine: " + ex2.Message);
						}
					}
				}
				return;
			}
		}
		Log("PlaceBreakLine: Beam Solid is null. Cannot place break line.");
	}

	private List<Solid> tsxUocug4q3(GeometryElement geometryElement_0)
	{
		List<Solid> list = new List<Solid>();
		if (!(geometryElement_0 == null))
		{
			foreach (GeometryObject item in geometryElement_0)
			{
				if (!(item is Solid { Volume: >1E-06 } solid))
				{
					if (item is GeometryInstance geometryInstance)
					{
						list.AddRange(tsxUocug4q3(geometryInstance.GetInstanceGeometry()));
					}
				}
				else
				{
					list.Add(solid);
				}
			}
			return list;
		}
		return list;
	}

	private Solid cSqUoT62jYG(FamilyInstance familyInstance_0)
	{
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement = ((Element)familyInstance_0).get_Geometry(options);
		if (!(geometryElement == null))
		{
			return (from s in tsxUocug4q3(geometryElement)
				where s.Volume > 0.0
				orderby s.Volume descending
				select s).FirstOrDefault();
		}
		return null;
	}

	private void vNnUo3RgiGo(Solid solid_0, View view_0, out double double_0, out double double_1, out double double_2)
	{
		double_0 = double.MaxValue;
		double_1 = double.MinValue;
		double_2 = double.MinValue;
		XYZ origin = view_0.Origin;
		XYZ rightDirection = view_0.RightDirection;
		foreach (Edge edge in solid_0.Edges)
		{
			foreach (XYZ item in edge.Tessellate())
			{
				double num = (item - origin).DotProduct(rightDirection);
				if (!(num >= double_0))
				{
					double_0 = num;
				}
				if (!(num <= double_1))
				{
					double_1 = num;
				}
				if (item.Z > double_2)
				{
					double_2 = item.Z;
				}
			}
		}
	}

	private XYZ k3SUoZDaLPf(XYZ xyz_0, View view_0)
	{
		return xyz_0.X * view_0.RightDirection + xyz_0.Y * view_0.UpDirection + xyz_0.Z * view_0.ViewDirection;
	}

	private XYZ vSgUoPCSceo(XYZ xyz_0, View view_0)
	{
		XYZ viewDirection = view_0.ViewDirection;
		XYZ origin = view_0.Origin;
		double num = (xyz_0 - origin).DotProduct(viewDirection);
		return xyz_0 - num * viewDirection;
	}

	private List<r4PQfXPj8NAZxBbgfBrj> oeaUoRqaAO5(Document document_0, FamilyInstance familyInstance_0, View view_0, double double_0, double double_1, double double_2)
	{
		List<r4PQfXPj8NAZxBbgfBrj> list = new List<r4PQfXPj8NAZxBbgfBrj>();
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return list;
			}
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ.Min - new XYZ(0.0, 0.0, 1.0), boundingBoxXYZ.Max + new XYZ(0.0, 0.0, 1.0)));
			List<Floor> list2 = new FilteredElementCollector(document_0).OfClass(typeof(Floor)).WherePasses(filter).Cast<Floor>()
				.ToList();
			if (!list2.Any())
			{
				return list;
			}
			foreach (Floor item in list2)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox((View)null);
				if (boundingBoxXYZ2 == null || boundingBoxXYZ2.Max.Z < boundingBoxXYZ.Min.Z || boundingBoxXYZ2.Min.Z > boundingBoxXYZ.Max.Z)
				{
					continue;
				}
				double num = 0.49212598425196846;
				Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.FLOOR_ATTR_THICKNESS_PARAM);
				if (parameter == null || !parameter.HasValue)
				{
					Parameter parameter2 = ((Element)item.FloorType).get_Parameter(BuiltInParameter.FLOOR_ATTR_THICKNESS_PARAM);
					if (parameter2 != null && parameter2.HasValue)
					{
						num = parameter2.AsDouble();
					}
				}
				else
				{
					num = parameter.AsDouble();
				}
				double jQ1PN9MvMuR = boundingBoxXYZ2.Max.Z;
				bool flag = false;
				bool flag2 = false;
				double num2 = jQ1PN9MvMuR - num / 2.0 - view_0.Origin.DotProduct(view_0.UpDirection);
				XYZ origin = view_0.Origin;
				XYZ rightDirection = view_0.RightDirection;
				XYZ upDirection = view_0.UpDirection;
				XYZ xYZ = origin + rightDirection * double_0 + upDirection * num2;
				XYZ xYZ2 = origin + rightDirection * double_1 + upDirection * num2;
				double num3 = 1.0;
				XYZ endpoint = xYZ + rightDirection * 0.1;
				XYZ endpoint2 = xYZ - rightDirection * num3;
				Line curve = Line.CreateBound(endpoint, endpoint2);
				XYZ endpoint3 = xYZ2 - rightDirection * 0.1;
				XYZ endpoint4 = xYZ2 + rightDirection * num3;
				Line curve2 = Line.CreateBound(endpoint3, endpoint4);
				SolidCurveIntersectionOptions options = new SolidCurveIntersectionOptions();
				GeometryElement geometryElement = ((Element)item).get_Geometry(new Options
				{
					DetailLevel = ViewDetailLevel.Fine
				});
				if (geometryElement != null)
				{
					foreach (GeometryObject item2 in geometryElement)
					{
						if (item2 is Solid { Volume: >0.0 } solid)
						{
							if (!flag && solid.IntersectWithCurve(curve, options).SegmentCount > 0)
							{
								flag = true;
							}
							if (!flag2 && solid.IntersectWithCurve(curve2, options).SegmentCount > 0)
							{
								flag2 = true;
							}
						}
					}
				}
				if (!(flag | flag2))
				{
					continue;
				}
				r4PQfXPj8NAZxBbgfBrj r4PQfXPj8NAZxBbgfBrj2 = list.FirstOrDefault((r4PQfXPj8NAZxBbgfBrj r) => Math.Abs(r.TopZ - jQ1PN9MvMuR) < 0.015);
				if (r4PQfXPj8NAZxBbgfBrj2 == null)
				{
					list.Add(new r4PQfXPj8NAZxBbgfBrj
					{
						TopZ = jQ1PN9MvMuR,
						Thickness = num,
						HasLeft = flag,
						HasRight = flag2
					});
					continue;
				}
				if (flag)
				{
					r4PQfXPj8NAZxBbgfBrj2.HasLeft = true;
				}
				if (flag2)
				{
					r4PQfXPj8NAZxBbgfBrj2.HasRight = true;
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private void AUqUoJRGoSs(Document document_0, View view_0, FamilySymbol familySymbol_0, XYZ xyz_0, double double_0, bool bool_0)
	{
		FamilyPlacementType familyPlacementType = familySymbol_0.Family.FamilyPlacementType;
		FamilyInstance familyInstance = null;
		if (familyPlacementType != FamilyPlacementType.CurveBasedDetail)
		{
			familyInstance = document_0.Create.NewFamilyInstance(xyz_0, familySymbol_0, view_0);
			if (familyInstance != null)
			{
				Log($"PlaceDetailInstance: Created instance {familyInstance.Id} at {xyz_0}");
			}
		}
		else
		{
			XYZ upDirection = view_0.UpDirection;
			XYZ endpoint = xyz_0 - upDirection * (double_0 / 2.0);
			XYZ endpoint2 = xyz_0 + upDirection * (double_0 / 2.0);
			Line line = Line.CreateBound(endpoint, endpoint2);
			familyInstance = document_0.Create.NewFamilyInstance(line, familySymbol_0, view_0);
			if (familyInstance != null)
			{
				Log($"PlaceDetailInstance: Created CurveBased instance {familyInstance.Id} at {xyz_0}");
			}
		}
		if (bool_0 && familyInstance != null)
		{
			try
			{
				Line axis = Line.CreateBound(xyz_0, xyz_0 + view_0.ViewDirection);
				ElementTransformUtils.RotateElement(document_0, familyInstance.Id, axis, Math.PI);
			}
			catch
			{
			}
		}
	}

	public void qC5UoDiEPdM(Document document_0, View view_0, FamilyInstance familyInstance_0, SpotDimensionType spotDimensionType_0, double double_0)
	{
		Log($"PlaceSpotElevation: Called for Beam {familyInstance_0.Id}");
		if (spotDimensionType_0 != null)
		{
			document_0.Regenerate();
			Solid solid = cSqUoT62jYG(familyInstance_0);
			if (!(solid == null))
			{
				List<PlanarFace> list = new List<PlanarFace>();
				foreach (Face face in solid.Faces)
				{
					if (face is PlanarFace planarFace && planarFace.FaceNormal.DotProduct(XYZ.BasisZ) > 0.5)
					{
						list.Add(planarFace);
					}
				}
				if (!list.Any())
				{
					Log("PlaceSpotElevation: Could not find Top Face.");
					return;
				}
				XYZ origin = view_0.Origin;
				XYZ rightDirection = view_0.RightDirection;
				XYZ upDirection = view_0.UpDirection;
				double num = double.MaxValue;
				double num2 = double.MinValue;
				foreach (PlanarFace item in list)
				{
					foreach (EdgeArray edgeLoop in item.EdgeLoops)
					{
						foreach (Edge item2 in edgeLoop)
						{
							foreach (XYZ item3 in item2.Tessellate())
							{
								double num3 = (item3 - origin).DotProduct(rightDirection);
								if (!(num3 >= num))
								{
									num = num3;
								}
								if (num3 > num2)
								{
									num2 = num3;
								}
							}
						}
					}
				}
				if (num > num2)
				{
					return;
				}
				double num4 = num + double_0;
				XYZ xYZ = origin + rightDirection * num4;
				double num5 = double.MinValue;
				bool flag = false;
				foreach (PlanarFace item4 in list)
				{
					double num6 = double.MaxValue;
					double num7 = double.MinValue;
					foreach (EdgeArray edgeLoop2 in item4.EdgeLoops)
					{
						foreach (Edge item5 in edgeLoop2)
						{
							foreach (XYZ item6 in item5.Tessellate())
							{
								double num8 = (item6 - origin).DotProduct(rightDirection);
								if (!(num8 >= num6))
								{
									num6 = num8;
								}
								if (num8 > num7)
								{
									num7 = num8;
								}
							}
						}
					}
					if (!(num4 >= num6 - 0.1) || !(num4 <= num7 + 0.1))
					{
						continue;
					}
					double num9 = upDirection.DotProduct(item4.FaceNormal);
					if (Math.Abs(num9) > 1E-06)
					{
						double num10 = (item4.Origin - xYZ).DotProduct(item4.FaceNormal) / num9;
						if (num10 > num5)
						{
							num5 = num10;
							flag = true;
						}
					}
				}
				if (!flag)
				{
					double num11 = double.MinValue;
					bool flag2 = false;
					foreach (PlanarFace item7 in list)
					{
						if (item7.Origin.Z > num11)
						{
							num11 = item7.Origin.Z;
							flag2 = true;
						}
					}
					if (!flag2 || !(Math.Abs(upDirection.Z) > 1E-06))
					{
						Log("PlaceSpotElevation: Intersection failed and fallback failed.");
						return;
					}
					num5 = (num11 - xYZ.Z) / upDirection.Z;
					Log("PlaceSpotElevation: Used global Max Z fallback.");
				}
				XYZ xYZ2 = xYZ + upDirection * num5;
				XYZ xYZ3 = xYZ2 - rightDirection * 0.08202099737532809;
				XYZ xYZ4 = xYZ2 + rightDirection * 0.08202099737532809;
				DetailCurve detailCurve = null;
				try
				{
					Line geometryCurve = Line.CreateBound(xYZ3, xYZ4);
					detailCurve = document_0.Create.NewDetailCurve(view_0, geometryCurve);
					GraphicsStyle graphicsStyle = new FilteredElementCollector(document_0).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name == "<Invisible lines>");
					if (graphicsStyle != null)
					{
						detailCurve.LineStyle = graphicsStyle;
					}
					document_0.Regenerate();
				}
				catch (Exception ex)
				{
					Log("Failed to create detail line: " + ex.Message);
					return;
				}
				try
				{
					double num12 = 250.0 / 381.0;
					XYZ xYZ5 = (xYZ3 + xYZ4) / 2.0;
					XYZ origin2 = xYZ5 + upDirection * num12;
					XYZ bend = xYZ5 + upDirection * (125.0 / 381.0);
					document_0.Create.NewSpotElevation(view_0, detailCurve.GeometryCurve.Reference, origin2, bend, xYZ5, xYZ5, hasLeader: false).DimensionType = spotDimensionType_0;
					Log($"Placed Spot Elevation on Hidden Line at {xYZ5}");
					return;
				}
				catch (Exception ex2)
				{
					Log("Failed to place Spot Elevation: " + ex2.Message);
					return;
				}
			}
			Log("PlaceSpotElevation: Beam Solid is null.");
		}
		else
		{
			Log("PlaceSpotElevation: spotType is null.");
		}
	}

	internal static bool PlI4NLwQ6RYX3xuosWyH()
	{
		return bPqQTPwQQdRkcNIkXy3V == null;
	}
}
