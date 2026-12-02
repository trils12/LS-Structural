using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Modeling.Beam.LanhTo;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

public class LanhToBeamCreator
{
	private readonly Document rCrlrUyJ1T2;

	internal static object OqM2F7Q6gIhp1TVpug23;

	public LanhToBeamCreator(Document document_1)
	{
		rCrlrUyJ1T2 = document_1;
	}

	public OpeningInfo Qc0l6ou4x22(Element element_0, Transform transform_0)
	{
		FamilyInstance familyInstance2 = null;
		double num;
		string text;
		XYZ xYZ;
		Curve curve;
		double num3;
		Wall wall2;
		double num2;
		Level level;
		object obj2;
		if (element_0 != null)
		{
			num = 0.0;
			num2 = 0.0;
			text = "Unknown";
			xYZ = null;
			curve = null;
			num3 = 0.0;
			if (element_0 is Wall wall)
			{
				_ = wall.WallType.Kind == WallKind.Curtain;
			}
			else
				_ = 0;
			double? num4 = AdXl6pW5Nuj(element_0, new string[4] { "Width", "Rộng", "Rough Width", "Chiều rộng" });
			if (num4.HasValue)
			{
				num = num4.Value;
			}
			else
			{
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					num = Math.Abs(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X);
				}
			}
			double? num5 = AdXl6pW5Nuj(element_0, new string[4] { "Height", "Chiều cao", "Height_", "Unconnected Height" });
			if (!num5.HasValue)
			{
				if (element_0 is Wall)
				{
					BoundingBoxXYZ boundingBoxXYZ2 = element_0.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 != null)
					{
						num3 = boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z;
					}
				}
			}
			else
			{
				num3 = num5.Value;
			}
			Log("====================== PREPARE LANH TO ITEM ======================");
			Log($"Element Id: {element_0.Id}, Category: {element_0.Category?.Name}, Name: {element_0.Name}");
			Log($"Input Default Width (param): {num * 304.8:F0}mm, Height (param): {num3 * 304.8:F0}mm");
			Element element = null;
			if (element_0 is FamilyInstance { Host: not null } familyInstance)
			{
				element = familyInstance.Host;
			}
			wall2 = element as Wall;
			if (wall2 != null && wall2.WallType.Kind != WallKind.Basic)
			{
				Log($"Host Wall exists but is not Basic Wall (Type: {wall2.WallType.Kind}). Searching for nearby Basic Wall...");
				wall2 = null;
			}
			if (wall2 == null && element_0 is FamilyInstance familyInstance_)
			{
				wall2 = iYIlrsllThk(familyInstance_, element_0.Document);
			}
			if (wall2 != null)
			{
				num2 = v6tlrndIrWe(wall2);
				Log($"Host Wall: Id={wall2.Id}, Name={wall2.Name}, TotalWidth={wall2.Width * 304.8:F0}mm, CoreThickness={num2 * 304.8:F0}mm");
			}
			else if (element_0 is Wall wall3)
			{
				num2 = wall3.Width;
				if (!(num2 >= 0.01))
				{
					num2 = UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters);
				}
				Log($"Element is Curtain Wall: Width={num2 * 304.8:F0}mm");
			}
			else
			{
				num2 = UnitUtils.ConvertToInternalUnits(220.0, UnitTypeId.Millimeters);
				Log($"Host Wall NOT FOUND. Using default wall thickness: {num2 * 304.8:F0}mm");
			}
			level = element_0.Document.GetElement(element_0.LevelId) as Level;
			if (level != null)
			{
				text = level.Name;
			}
			Log($"Level: {text} (Elevation: {((level != null) ? (level.Elevation * 304.8) : 0.0):F0}mm)");
			if ((familyInstance2 = element_0 as FamilyInstance) == null)
			{
				if (element_0.Location is LocationCurve { Curve: var curve2 })
				{
					Wall wall4 = element_0 as Wall;
					double num6 = 0.0;
					if (wall4 == null || wall4.WallType.Kind != WallKind.Curtain)
					{
						if (wall4 != null)
						{
							num6 = XaKl6zn0SuZ(wall4);
						}
					}
					else
					{
						Log("Detected Curtain Wall - searching for nearby Basic Wall...");
						Wall wall5 = eJ1lrV3iHln(wall4, element_0.Document);
						if (wall5 == null)
						{
							Log("No nearby Basic Wall found, using Curtain Wall location");
						}
						else
						{
							Log($"Found nearby Basic Wall: Id={wall5.Id}");
							if (wall5.Location is LocationCurve { Curve: var curve3 })
							{
								XYZ xYZ2 = (curve2.GetEndPoint(0) + curve2.GetEndPoint(1)) / 2.0;
								XYZ xYZ3 = (curve3.GetEndPoint(0) + curve3.GetEndPoint(1)) / 2.0;
								XYZ xYZ4 = (curve2.GetEndPoint(1) - curve2.GetEndPoint(0)).Normalize();
								XYZ xYZ5 = xYZ3 - xYZ2;
								num6 = xYZ5.X * (0.0 - xYZ4.Y) + xYZ5.Y * xYZ4.X;
								Log($"Perp offset CW->BW: {num6 * 304.8:F1}mm");
							}
							num2 = v6tlrndIrWe(wall5);
							double num7 = XaKl6zn0SuZ(wall5);
							num6 += num7;
							Log($"Total offset (CW->BW Core CL): {num6 * 304.8:F1}mm");
						}
					}
					num = curve2.Length;
					BoundingBoxXYZ boundingBoxXYZ3 = element_0.get_BoundingBox((View)null);
					double num8 = boundingBoxXYZ3?.Min.Z ?? 0.0;
					double z = boundingBoxXYZ3?.Max.Z ?? (num8 + num3);
					XYZ endPoint = curve2.GetEndPoint(0);
					XYZ endPoint2 = curve2.GetEndPoint(1);
					XYZ xYZ6 = (endPoint2 - endPoint).Normalize();
					XYZ xYZ7 = new XYZ(0.0 - xYZ6.Y, xYZ6.X, 0.0);
					XYZ xYZ8 = endPoint + xYZ7 * num6;
					XYZ xYZ9 = endPoint2 + xYZ7 * num6;
					XYZ xYZ10 = transform_0.OfPoint(new XYZ(xYZ8.X, xYZ8.Y, z));
					XYZ xYZ11 = transform_0.OfPoint(new XYZ(xYZ9.X, xYZ9.Y, z));
					curve = Line.CreateBound(xYZ10, xYZ11);
					xYZ = (xYZ10 + xYZ11) / 2.0;
					Log($"Final perpOffset: {UnitUtils.ConvertFromInternalUnits(num6, UnitTypeId.Millimeters):F1}mm, Length: {num * 304.8:F0}mm");
					Log($"Local P1: ({endPoint.X * 304.8:F0}, {endPoint.Y * 304.8:F0}), P2: ({endPoint2.X * 304.8:F0}, {endPoint2.Y * 304.8:F0})");
					Log($"Offset P1: ({xYZ8.X * 304.8:F0}, {xYZ8.Y * 304.8:F0}), P2: ({xYZ9.X * 304.8:F0}, {xYZ9.Y * 304.8:F0})");
					Log($"World P1: ({xYZ10.X * 304.8:F0}, {xYZ10.Y * 304.8:F0}, {xYZ10.Z * 304.8:F0})");
					Log($"World P2: ({xYZ11.X * 304.8:F0}, {xYZ11.Y * 304.8:F0}, {xYZ11.Z * 304.8:F0})");
				}
				goto IL_03c2;
			}
			LocationPoint obj = familyInstance2.Location as LocationPoint;
			if (obj == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = obj.Point;
				if (obj2 != null)
				{
					goto IL_0b27;
				}
			}
			obj2 = XYZ.Zero;
			goto IL_0b27;
		}
		return null;
		IL_0b27:
		XYZ xYZ12 = (XYZ)obj2;
		XYZ vec = familyInstance2.HandOrientation.Normalize();
		XYZ xYZ13 = transform_0.OfVector(vec);
		Log($"FamilyInstance LocationPoint Local: ({xYZ12.X * 304.8:F1}, {xYZ12.Y * 304.8:F1}, {xYZ12.Z * 304.8:F1})mm");
		OpeningBoundsResult openingBoundsResult2 = null;
		if (wall2 != null && wall2.WallType.Kind == WallKind.Basic)
		{
			openingBoundsResult2 = wZFlrHs9Bsh(familyInstance2, wall2);
		}
		if (openingBoundsResult2 == null || !openingBoundsResult2.Success)
		{
			Log("Using Fallback Parameter-based Path...");
			double num9 = 0.0;
			BoundingBoxXYZ boundingBoxXYZ4 = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ4 != null)
			{
				num9 = boundingBoxXYZ4.Max.Z;
				Log($"Fallback Resolved HeadZ from BoundingBox Max Z: {num9 * 304.8:F1}mm");
			}
			else
			{
				Parameter parameter = element_0.get_Parameter(BuiltInParameter.INSTANCE_HEAD_HEIGHT_PARAM);
				if (parameter != null && parameter.HasValue)
				{
					num9 = (level?.Elevation ?? 0.0) + parameter.AsDouble();
					Log($"Fallback Resolved HeadZ from HeadHeight param: {num9 * 304.8:F1}mm");
				}
				else
				{
					num9 = xYZ12.Z + num3;
					Log($"Fallback Resolved HeadZ from LocationPoint.Z + Height: {num9 * 304.8:F1}mm");
				}
			}
			XYZ xYZ14 = null;
			XYZ xYZ15 = null;
			if (wall2 == null || !(wall2.Location is LocationCurve { Curve: var curve4 }))
			{
				XYZ point = new XYZ(xYZ12.X, xYZ12.Y, num9);
				xYZ = transform_0.OfPoint(point);
				Log($"Fallback World CenterPoint (No Host Wall): ({xYZ.X * 304.8:F1}, {xYZ.Y * 304.8:F1}, {xYZ.Z * 304.8:F1})mm");
				double num10 = num / 2.0;
				xYZ14 = xYZ - xYZ13 * num10;
				xYZ15 = xYZ + xYZ13 * num10;
			}
			else
			{
				XYZ xYZ16 = (curve4.GetEndPoint(1) - curve4.GetEndPoint(0)).Normalize();
				IntersectionResult intersectionResult = curve4.Project(xYZ12);
				XYZ xYZ17 = ((intersectionResult == null) ? xYZ12 : intersectionResult.XYZPoint);
				double num11 = XaKl6zn0SuZ(wall2);
				XYZ xYZ18 = new XYZ(0.0 - xYZ16.Y, xYZ16.X, 0.0).Normalize();
				XYZ xYZ19 = xYZ17 + xYZ18 * num11;
				xYZ19 = new XYZ(xYZ19.X, xYZ19.Y, num9);
				xYZ = transform_0.OfPoint(xYZ19);
				Log($"Fallback World CenterPoint: ({xYZ.X * 304.8:F1}, {xYZ.Y * 304.8:F1}, {xYZ.Z * 304.8:F1})mm");
				XYZ xYZ20 = transform_0.OfVector(xYZ16).Normalize();
				double num12 = num / 2.0;
				xYZ14 = xYZ - xYZ20 * num12;
				xYZ15 = xYZ + xYZ20 * num12;
				Log($"Fallback: Project to Wall Centerline Success. Core Offset={num11 * 304.8:F1}mm");
			}
			curve = Line.CreateBound(xYZ14, xYZ15);
			Log($"Created Lintel Curve (Fallback): P1=({xYZ14.X * 304.8:F0}, {xYZ14.Y * 304.8:F0}, {xYZ14.Z * 304.8:F0})mm, P2=({xYZ15.X * 304.8:F0}, {xYZ15.Y * 304.8:F0}, {xYZ15.Z * 304.8:F0})mm");
		}
		else
		{
			Log("Using Geometry-based Opening Cut Path!");
			double num13 = 0.0;
			BoundingBoxXYZ boundingBoxXYZ5 = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ5 == null)
			{
				Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.INSTANCE_HEAD_HEIGHT_PARAM);
				if (parameter2 == null || !parameter2.HasValue)
				{
					num13 = xYZ12.Z + num3;
					Log($"Geometry path: Resolved HeadZ from LocationPoint.Z + Height: {num13 * 304.8:F1}mm (Opening z_max={openingBoundsResult2.HeadZ * 304.8:F1}mm)");
				}
				else
				{
					num13 = (level?.Elevation ?? 0.0) + parameter2.AsDouble();
					Log($"Geometry path: Resolved HeadZ from HeadHeight param: {num13 * 304.8:F1}mm (Opening z_max={openingBoundsResult2.HeadZ * 304.8:F1}mm)");
				}
			}
			else
			{
				num13 = boundingBoxXYZ5.Max.Z;
				Log($"Geometry path: Resolved HeadZ from BoundingBox Max Z: {num13 * 304.8:F1}mm (Opening z_max={openingBoundsResult2.HeadZ * 304.8:F1}mm)");
			}
			double num14 = UnitUtils.ConvertToInternalUnits(300.0, UnitTypeId.Millimeters);
			bool flag = openingBoundsResult2.Width - num <= num14;
			XYZ zero = XYZ.Zero;
			if (!flag)
			{
				Log($"Geometry path (Excessive): Opening Width ({openingBoundsResult2.Width * 304.8:F0}mm) is much larger than door width ({num * 304.8:F0}mm). Fallback to door width!");
				if (wall2.Location is LocationCurve { Curve: var curve5 })
				{
					XYZ xYZ21 = (curve5.GetEndPoint(1) - curve5.GetEndPoint(0)).Normalize();
					IntersectionResult intersectionResult2 = curve5.Project(xYZ12);
					XYZ xYZ22 = ((intersectionResult2 == null) ? xYZ12 : intersectionResult2.XYZPoint);
					double num15 = XaKl6zn0SuZ(wall2);
					XYZ xYZ23 = new XYZ(0.0 - xYZ21.Y, xYZ21.X, 0.0).Normalize();
					zero = xYZ22 + xYZ23 * num15;
					zero = new XYZ(zero.X, zero.Y, num13);
					xYZ = transform_0.OfPoint(zero);
					Log($"Geometry path (Excessive): Adjusted center to projected Door Centerline. World CenterPoint: ({xYZ.X * 304.8:F1}, {xYZ.Y * 304.8:F1}, {xYZ.Z * 304.8:F1})mm");
				}
				else
				{
					zero = new XYZ(xYZ12.X, xYZ12.Y, num13);
					xYZ = transform_0.OfPoint(zero);
				}
			}
			else
			{
				num = openingBoundsResult2.Width;
				num3 = openingBoundsResult2.Height;
				zero = new XYZ(openingBoundsResult2.CenterPoint.X, openingBoundsResult2.CenterPoint.Y, num13);
				double num16 = XaKl6zn0SuZ(wall2);
				if (Math.Abs(num16) > 0.0001 && wall2.Location is LocationCurve { Curve: var curve6 })
				{
					XYZ xYZ24 = (curve6.GetEndPoint(1) - curve6.GetEndPoint(0)).Normalize();
					XYZ xYZ25 = new XYZ(0.0 - xYZ24.Y, xYZ24.X, 0.0).Normalize();
					zero += xYZ25 * num16;
					Log($"Adjusted local center by Core Offset: {num16 * 304.8:F1}mm. New localCenter=({zero.X * 304.8:F1}, {zero.Y * 304.8:F1}, {zero.Z * 304.8:F1})mm");
				}
				xYZ = transform_0.OfPoint(zero);
				Log($"Geometry path (Normal): Using Opening Width={num * 304.8:F0}mm, Center=({xYZ.X * 304.8:F0}, {xYZ.Y * 304.8:F0}, {xYZ.Z * 304.8:F0})mm");
			}
			if (wall2.Location is LocationCurve { Curve: var curve7 })
			{
				XYZ vec2 = (curve7.GetEndPoint(1) - curve7.GetEndPoint(0)).Normalize();
				XYZ xYZ26 = transform_0.OfVector(vec2).Normalize();
				double num17 = num / 2.0;
				XYZ xYZ27 = xYZ - xYZ26 * num17;
				XYZ xYZ28 = xYZ + xYZ26 * num17;
				curve = Line.CreateBound(xYZ27, xYZ28);
				Log($"Created Lintel Curve: P1=({xYZ27.X * 304.8:F0}, {xYZ27.Y * 304.8:F0}, {xYZ27.Z * 304.8:F0})mm, P2=({xYZ28.X * 304.8:F0}, {xYZ28.Y * 304.8:F0}, {xYZ28.Z * 304.8:F0})mm");
			}
		}
		goto IL_03c2;
		IL_03c2:
		if (!(curve == null) || xYZ != null)
		{
			return new OpeningInfo(element_0, num, num3, num2, text, xYZ, curve);
		}
		return null;
	}

	public void gx2l6kQOtRr(OpeningGroup openingGroup_0, FamilySymbol familySymbol_0, double double_0, double double_1)
	{
		if (openingGroup_0 == null || !openingGroup_0.IsChecked || familySymbol_0 == null)
		{
			return;
		}
		FamilySymbol familySymbol = R7Ll6d94wqm(familySymbol_0, openingGroup_0.BeamWidth, openingGroup_0.BeamHeight);
		if (!familySymbol.IsActive)
		{
			familySymbol.Activate();
		}
		foreach (OpeningInfo item in openingGroup_0.Items)
		{
			try
			{
				XMIl6AUuWkK(item, familySymbol, double_0, openingGroup_0.BeamHeight, double_1);
			}
			catch
			{
			}
		}
	}

	private void XMIl6AUuWkK(OpeningInfo openingInfo_0, FamilySymbol familySymbol_0, double double_0, double double_1, double double_2)
	{
		if (openingInfo_0.LocationCurve == null)
		{
			return;
		}
		Curve locationCurve = openingInfo_0.LocationCurve;
		XYZ endPoint = locationCurve.GetEndPoint(0);
		XYZ endPoint2 = locationCurve.GetEndPoint(1);
		XYZ xYZ = (endPoint2 - endPoint).Normalize();
		if (!(double_0 <= 0.0))
		{
			endPoint -= xYZ * double_0;
			endPoint2 += xYZ * double_0;
		}
		XYZ xYZ2 = new XYZ(0.0, 0.0, double_2);
		XYZ xYZ3 = endPoint + xYZ2;
		XYZ xYZ4 = endPoint2 + xYZ2;
		locationCurve = Line.CreateBound(xYZ3, xYZ4);
		Log($"CreateSingleBeam: Shifted Z by {double_2 * 304.8:F1}mm (offset={double_2 * 304.8:F1}mm, zJust=Bottom)");
		Log($"CreateSingleBeam: Final Line: P1=({xYZ3.X * 304.8:F0}, {xYZ3.Y * 304.8:F0}, {xYZ3.Z * 304.8:F0})mm, P2=({xYZ4.X * 304.8:F0}, {xYZ4.Y * 304.8:F0}, {xYZ4.Z * 304.8:F0})mm");
		Level level = yWql6FjG6SW(openingInfo_0.LevelName);
		Log($"CreateSingleBeam: Target Level Name='{openingInfo_0.LevelName}', Resolved HostLevel='{level?.Name}' (Id={level?.Id})");
		FamilyInstance familyInstance = rCrlrUyJ1T2.Create.NewFamilyInstance(locationCurve, familySymbol_0, level, StructuralType.Beam);
		rCrlrUyJ1T2.Regenerate();
		Log($"Created Beam Id: {familyInstance.Id}");
		try
		{
			Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.YZ_JUSTIFICATION);
			if (parameter != null && !parameter.IsReadOnly)
			{
				bool value = parameter.Set(0);
				Log($"Set YZ=0 Result: {value}");
				rCrlrUyJ1T2.Regenerate();
			}
			Parameter parameter2 = ((Element)familyInstance).get_Parameter(BuiltInParameter.Z_JUSTIFICATION);
			if (parameter2 == null)
			{
				parameter2 = familyInstance.LookupParameter("z Justification");
			}
			if (parameter2 == null)
			{
				parameter2 = familyInstance.LookupParameter("Canh le z");
			}
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				bool value2 = parameter2.Set(3);
				Log($"Set Z=3 (Bottom) Result: {value2}");
				rCrlrUyJ1T2.Regenerate();
				pt1l6YmhmJY(familyInstance, "Z_JUSTIFICATION (BuiltIn) AFTER", parameter2);
			}
			Parameter parameter3 = ((Element)familyInstance).get_Parameter(BuiltInParameter.Y_JUSTIFICATION);
			if (parameter3 == null)
			{
				parameter3 = familyInstance.LookupParameter("y Justification");
			}
			if (parameter3 == null)
			{
				parameter3 = familyInstance.LookupParameter("Canh le y");
			}
			if (parameter3 != null && !parameter3.IsReadOnly)
			{
				bool value3 = parameter3.Set(2);
				Log($"Set Y=2 (Origin) Result: {value3}");
				rCrlrUyJ1T2.Regenerate();
			}
		}
		catch (Exception ex)
		{
			Log("Error setting Justification: " + ex.Message + "\n" + ex.StackTrace);
		}
		try
		{
			Parameter parameter4 = familyInstance.LookupParameter("z Offset Value");
			if (parameter4 == null)
			{
				parameter4 = familyInstance.LookupParameter("Gia tri doi z");
			}
			if (parameter4 == null)
			{
				parameter4 = ((Element)familyInstance).get_Parameter(BuiltInParameter.Z_OFFSET_VALUE);
			}
			if (parameter4 != null && !parameter4.IsReadOnly)
			{
				parameter4.Set(0.0);
				Log("Set Z Offset Value = 0.0");
			}
			Parameter parameter5 = familyInstance.LookupParameter("y Offset Value");
			if (parameter5 == null)
			{
				parameter5 = familyInstance.LookupParameter("Gia tri doi y");
			}
			if (parameter5 == null)
			{
				parameter5 = ((Element)familyInstance).get_Parameter(BuiltInParameter.Y_OFFSET_VALUE);
			}
			if (parameter5 != null && !parameter5.IsReadOnly)
			{
				parameter5.Set(0.0);
				Log("Set Y Offset Value = 0.0");
			}
		}
		catch
		{
		}
		try
		{
			Parameter parameter6 = ((Element)familyInstance).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (parameter6 == null)
			{
				parameter6 = familyInstance.LookupParameter("Comments");
			}
			if (parameter6 != null && !parameter6.IsReadOnly)
			{
				parameter6.Set("Lanh Tô");
			}
		}
		catch
		{
		}
	}

	private Level yWql6FjG6SW(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			try
			{
				List<Level> source = new FilteredElementCollector(rCrlrUyJ1T2).OfClass(typeof(Level)).Cast<Level>().ToList();
				Level level = source.FirstOrDefault((Level l) => l.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
				if (level != null)
				{
					return level;
				}
				level = source.FirstOrDefault((Level l) => l.Name.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf(l.Name, StringComparison.OrdinalIgnoreCase) >= 0);
				if (level != null)
				{
					return level;
				}
				return source.FirstOrDefault();
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	private void Log(string msg)
	{
		try
		{
			File.AppendAllText("C:\\Temp\\LanhTo_Debug.txt", $"{DateTime.Now}: {msg}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private void pt1l6YmhmJY(Element element_0, string string_0, Parameter parameter_0)
	{
		if (parameter_0 != null)
		{
			Log($"{string_0}: Name={parameter_0.Definition.Name}, ReadOnly={parameter_0.IsReadOnly}, Storage={parameter_0.StorageType}, Current={parameter_0.AsValueString() ?? parameter_0.AsInteger().ToString()}");
		}
		else
		{
			Log(string_0 + ": NULL");
		}
	}

	private FamilySymbol R7Ll6d94wqm(FamilySymbol familySymbol_0, double double_0, double double_1)
	{
		int value = (int)Math.Round(UnitUtils.ConvertFromInternalUnits(double_0, UnitTypeId.Millimeters));
		int value2 = (int)Math.Round(UnitUtils.ConvertFromInternalUnits(double_1, UnitTypeId.Millimeters));
		string text = $"{value}x{value2}";
		foreach (ElementId familySymbolId in familySymbol_0.Family.GetFamilySymbolIds())
		{
			if (rCrlrUyJ1T2.GetElement(familySymbolId) is FamilySymbol familySymbol && familySymbol.Name.Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				return familySymbol;
			}
		}
		FamilySymbol familySymbol2 = familySymbol_0.Duplicate(text) as FamilySymbol;
		I1sl6ti9EQ6(familySymbol2, "b", double_0);
		I1sl6ti9EQ6(familySymbol2, "h", double_1);
		return familySymbol2;
	}

	private double? AdXl6pW5Nuj(Element element_0, string[] string_0)
	{
		foreach (string name in string_0)
		{
			Parameter parameter = element_0.LookupParameter(name);
			if (parameter == null)
			{
				Element element = element_0.Document.GetElement(element_0.GetTypeId());
				if (element != null)
				{
					parameter = element.LookupParameter(name);
				}
			}
			if (parameter != null && parameter.StorageType == StorageType.Double)
			{
				return parameter.AsDouble();
			}
		}
		return null;
	}

	private void I1sl6ti9EQ6(Element element_0, string string_0, double double_0)
	{
		Parameter parameter = element_0.LookupParameter(string_0);
		if (parameter != null && !parameter.IsReadOnly)
		{
			parameter.Set(double_0);
		}
	}

	private double XaKl6zn0SuZ(Wall wall_0)
	{
		try
		{
			CompoundStructure compoundStructure = wall_0.WallType.GetCompoundStructure();
			if (compoundStructure == null)
			{
				return 0.0;
			}
			double width = wall_0.Width;
			double num = width / 2.0;
			int firstCoreLayerIndex = compoundStructure.GetFirstCoreLayerIndex();
			int lastCoreLayerIndex = compoundStructure.GetLastCoreLayerIndex();
			if (firstCoreLayerIndex >= 0 && lastCoreLayerIndex >= 0)
			{
				IList<CompoundStructureLayer> layers = compoundStructure.GetLayers();
				double num2 = 0.0;
				double num3 = 0.0;
				for (int i = 0; i < layers.Count; i++)
				{
					if (i >= firstCoreLayerIndex)
					{
						if (i >= firstCoreLayerIndex && i <= lastCoreLayerIndex)
						{
							num3 += layers[i].Width;
						}
					}
					else
					{
						num2 += layers[i].Width;
					}
				}
				double num4 = num2 + num3 / 2.0;
				double num5 = num4 - num;
				Log($"Wall Total={width * 304.8:F0}mm, CoreThick={num3 * 304.8:F0}mm, CoreCL={num4 * 304.8:F0}mm, WallCL={num * 304.8:F0}mm, Offset={num5 * 304.8:F1}mm");
				return num5;
			}
			return 0.0;
		}
		catch (Exception ex)
		{
			Log("Error calculating Core Offset: " + ex.Message);
			return 0.0;
		}
	}

	private Wall eJ1lrV3iHln(Wall wall_0, Document document_1)
	{
		try
		{
			if (!(wall_0.Location is LocationCurve { Curve: var curve }))
			{
				return null;
			}
			XYZ xYZ = (curve.GetEndPoint(0) + curve.GetEndPoint(1)) / 2.0;
			XYZ xYZ2 = (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize();
			double num = UnitUtils.ConvertToInternalUnits(1000.0, UnitTypeId.Millimeters);
			List<Wall> list = (from Wall w in new FilteredElementCollector(document_1).OfClass(typeof(Wall))
				where w.Id != wall_0.Id
				where w.WallType.Kind == WallKind.Basic
				where w.LevelId == wall_0.LevelId
				select w).ToList();
			Wall wall = null;
			double num2 = double.MaxValue;
			foreach (Wall item in list)
			{
				if (!(item.Location is LocationCurve { Curve: var curve2 }))
				{
					continue;
				}
				XYZ xYZ3 = (curve2.GetEndPoint(0) + curve2.GetEndPoint(1)) / 2.0;
				XYZ source = (curve2.GetEndPoint(1) - curve2.GetEndPoint(0)).Normalize();
				if (Math.Abs(xYZ2.DotProduct(source)) < 0.95)
				{
					continue;
				}
				XYZ xYZ4 = xYZ3 - xYZ;
				double num3 = Math.Abs(xYZ4.X * (0.0 - xYZ2.Y) + xYZ4.Y * xYZ2.X);
				if (num3 < num && num3 < num2)
				{
					double num4 = Math.Abs(xYZ4.DotProduct(xYZ2));
					double num5 = curve.Length / 2.0;
					double num6 = curve2.Length / 2.0;
					if (num4 < num5 + num6 + num)
					{
						wall = item;
						num2 = num3;
					}
				}
			}
			if (wall != null)
			{
				Log($"Found Basic Wall at distance {num2 * 304.8:F0}mm");
			}
			return wall;
		}
		catch (Exception ex)
		{
			Log("Error finding nearby Basic Wall: " + ex.Message);
			return null;
		}
	}

	private double v6tlrndIrWe(Wall wall_0)
	{
		try
		{
			CompoundStructure compoundStructure = wall_0.WallType.GetCompoundStructure();
			if (compoundStructure != null)
			{
				double num = 0.0;
				foreach (CompoundStructureLayer layer in compoundStructure.GetLayers())
				{
					if (layer.Function == MaterialFunctionAssignment.Structure)
					{
						num += layer.Width;
					}
				}
				return (num <= 0.0) ? wall_0.Width : num;
			}
			return wall_0.Width;
		}
		catch
		{
			return wall_0.Width;
		}
	}

	private Wall iYIlrsllThk(FamilyInstance familyInstance_0, Document document_1)
	{
		try
		{
			if (!(familyInstance_0.Location is LocationPoint { Point: var point }))
			{
				return null;
			}
			double num = UnitUtils.ConvertToInternalUnits(500.0, UnitTypeId.Millimeters);
			List<Wall> list = (from Wall w in new FilteredElementCollector(document_1).OfClass(typeof(Wall))
				where w.WallType.Kind == WallKind.Basic
				where w.LevelId == familyInstance_0.LevelId || familyInstance_0.LevelId == ElementId.InvalidElementId
				select w).ToList();
			Wall wall = null;
			double num2 = double.MaxValue;
			foreach (Wall item in list)
			{
				if (!(item.Location is LocationCurve { Curve: var curve }))
				{
					continue;
				}
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ xYZ = (curve.GetEndPoint(1) - endPoint).Normalize();
				XYZ xYZ2 = point - endPoint;
				double num3 = xYZ2.DotProduct(xYZ);
				if (!(num3 < 0.0 - num) && !(num3 > curve.Length + num))
				{
					double num4 = Math.Abs(xYZ2.X * (0.0 - xYZ.Y) + xYZ2.Y * xYZ.X);
					if (num4 < num && num4 < num2)
					{
						wall = item;
						num2 = num4;
					}
				}
			}
			if (wall != null)
			{
				Log($"FindNearbyWall: Found Basic Wall Id={wall.Id} at distance {num2 * 304.8:F0}mm");
			}
			else
			{
				Log("FindNearbyWall: No nearby Basic Wall found!");
			}
			return wall;
		}
		catch (Exception ex)
		{
			Log("FindNearbyWall ERROR: " + ex.Message);
			return null;
		}
	}

	private OpeningBoundsResult wZFlrHs9Bsh(FamilyInstance familyInstance_0, Wall wall_0)
	{
		OpeningBoundsResult openingBoundsResult2 = new OpeningBoundsResult
		{
			Success = false
		};
		try
		{
			if (!(familyInstance_0.Location is LocationPoint { Point: var point }))
			{
				Log("GetOpeningProfile: Door location is not a LocationPoint!");
				return openingBoundsResult2;
			}
			Log($"GetOpeningProfile START: Door Id={familyInstance_0.Id}, Name={familyInstance_0.Name}, LocPoint=({point.X * 304.8:F1}, {point.Y * 304.8:F1}, {point.Z * 304.8:F1})mm");
			if (!(wall_0.Location is LocationCurve { Curve: var curve }))
			{
				Log("GetOpeningProfile: HostWall location is not LocationCurve!");
				return openingBoundsResult2;
			}
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ endPoint2 = curve.GetEndPoint(1);
			XYZ xYZ = (endPoint2 - endPoint).Normalize();
			XYZ source = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0);
			Log($"GetOpeningProfile: HostWall Id={wall_0.Id}, Name={wall_0.Name}, Length={curve.Length * 304.8:F0}mm");
			Log($"GetOpeningProfile: Wall Start=({endPoint.X * 304.8:F0}, {endPoint.Y * 304.8:F0}, {endPoint.Z * 304.8:F0})mm, End=({endPoint2.X * 304.8:F0}, {endPoint2.Y * 304.8:F0}, {endPoint2.Z * 304.8:F0})mm");
			Options options = new Options();
			options.DetailLevel = ViewDetailLevel.Medium;
			options.ComputeReferences = false;
			options.IncludeNonVisibleObjects = false;
			GeometryElement geometryElement = ((Element)wall_0).get_Geometry(options);
			if (geometryElement == null)
			{
				Log("GetOpeningProfile: GeometryElement is null!");
				return openingBoundsResult2;
			}
			List<List<XYZ>> list = new List<List<XYZ>>();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (GeometryObject item5 in geometryElement)
			{
				if (!(item5 is Solid solid))
				{
					continue;
				}
				num++;
				if (solid.Volume <= 0.0)
				{
					continue;
				}
				foreach (Face face in solid.Faces)
				{
					num2++;
					if (!(face is PlanarFace planarFace) || !(Math.Abs(planarFace.FaceNormal.Z) < 0.001))
					{
						continue;
					}
					num3++;
					if (!(Math.Abs(planarFace.FaceNormal.DotProduct(source)) > 0.9))
					{
						continue;
					}
					foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
					{
						List<XYZ> list2 = new List<XYZ>();
						foreach (Edge item6 in edgeLoop)
						{
							Curve curve2 = item6.AsCurve();
							if (curve2 != null)
							{
								list2.Add(curve2.GetEndPoint(0));
								list2.Add(curve2.GetEndPoint(1));
							}
						}
						if (list2.Count > 0)
						{
							list.Add(list2);
						}
					}
				}
			}
			Log($"GetOpeningProfile: SolidCount={num}, FaceCount={num2}, VerticalFaceCount={num3}, LoopCount={list.Count}");
			double num4 = point.DotProduct(xYZ);
			double num5 = UnitUtils.ConvertToInternalUnits(150.0, UnitTypeId.Millimeters);
			double length = curve.Length;
			Log($"GetOpeningProfile: u_door={num4 * 304.8:F1}mm, tolerance={num5 * 304.8:F0}mm");
			List<Tuple<List<XYZ>, double, double, double, double, double>> list3 = new List<Tuple<List<XYZ>, double, double, double, double, double>>();
			int num6 = 0;
			foreach (List<XYZ> item7 in list)
			{
				num6++;
				double num7 = double.MaxValue;
				double num8 = double.MinValue;
				double num9 = double.MaxValue;
				double num10 = double.MinValue;
				foreach (XYZ item8 in item7)
				{
					double num11 = item8.DotProduct(xYZ);
					if (!(num11 >= num7))
					{
						num7 = num11;
					}
					if (!(num11 <= num8))
					{
						num8 = num11;
					}
					if (!(item8.Z >= num9))
					{
						num9 = item8.Z;
					}
					if (item8.Z > num10)
					{
						num10 = item8.Z;
					}
				}
				double num12 = num8 - num7;
				double num13 = num10 - num9;
				Log($"GetOpeningProfile: Loop {num6}: Width={num12 * 304.8:F0}mm, Height={num13 * 304.8:F0}mm, u_range=[{num7 * 304.8:F0}, {num8 * 304.8:F0}]mm, z_range=[{num9 * 304.8:F0}, {num10 * 304.8:F0}]mm");
				if (num12 <= length - UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters))
				{
					bool flag = !(num4 < num7 - num5) && num4 <= num8 + num5;
					bool flag2 = !(point.Z < num9 - 3.0) && point.Z <= num10 + 2.0;
					Log($"GetOpeningProfile: Loop {num6} check: uMatch={flag} (door in [{(num7 - num5) * 304.8:F0}, {(num8 + num5) * 304.8:F0}]), zMatch={flag2} (doorZ={point.Z * 304.8:F0} in [{(num9 - 3.0) * 304.8:F0}, {(num10 + 2.0) * 304.8:F0}])");
					if (flag & flag2)
					{
						double num14 = (num7 + num8) / 2.0;
						double num15 = Math.Abs(num4 - num14);
						list3.Add(Tuple.Create(item7, num7, num8, num9, num10, num15));
						Log($"GetOpeningProfile: Loop {num6} is CANDIDATE. distToMid={num15 * 304.8:F1}mm");
					}
				}
				else
				{
					Log($"GetOpeningProfile: Loop {num6} skipped: Spans entire wall width (Outer Loop)");
				}
			}
			if (list3.Count <= 0)
			{
				Log("GetOpeningProfile FAILED: No matching candidate loop found!");
			}
			else
			{
				Tuple<List<XYZ>, double, double, double, double, double> tuple = list3.OrderBy((Tuple<List<XYZ>, double, double, double, double, double> x) => x.Item6).First();
				double item = tuple.Item2;
				double item2 = tuple.Item3;
				double item3 = tuple.Item4;
				double item4 = tuple.Item5;
				openingBoundsResult2.Width = item2 - item;
				openingBoundsResult2.Height = item4 - item3;
				openingBoundsResult2.HeadZ = item4;
				openingBoundsResult2.SillZ = item3;
				double num16 = (item + item2) / 2.0;
				XYZ endPoint3 = curve.GetEndPoint(0);
				double num17 = endPoint3.DotProduct(xYZ);
				double num18 = num16 - num17;
				XYZ xYZ2 = endPoint3 + xYZ * num18;
				openingBoundsResult2.CenterPoint = new XYZ(xYZ2.X, xYZ2.Y, item4);
				openingBoundsResult2.Success = true;
				Log($"GetOpeningProfile SUCCESS: Width={openingBoundsResult2.Width * 304.8:F0}mm, Height={openingBoundsResult2.Height * 304.8:F0}mm, HeadZ={openingBoundsResult2.HeadZ * 304.8:F0}mm, Center=({openingBoundsResult2.CenterPoint.X * 304.8:F0}, {openingBoundsResult2.CenterPoint.Y * 304.8:F0}, {openingBoundsResult2.CenterPoint.Z * 304.8:F0})mm");
			}
		}
		catch (Exception ex)
		{
			Log("GetOpeningProfile ERROR: " + ex.Message + "\n" + ex.StackTrace);
		}
		return openingBoundsResult2;
	}

	internal static bool mF9UB5Q6afge069ajxtq()
	{
		return OqM2F7Q6gIhp1TVpug23 == null;
	}
}
