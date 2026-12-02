using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongbang;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;

internal class ContinuousFootingModeler
{
	private readonly Document HtJxncKrYrG;

	internal static object kDFI1X6L3kE1SJBjubnJ;

	public ContinuousFootingModeler(Document document_1)
	{
		HtJxncKrYrG = document_1;
	}

	public IList<Reference> QqOxnjDBPNk(UIDocument uidocument_0)
	{
		try
		{
			return uidocument_0.Selection.PickObjects(ObjectType.Element, new TinhmongbangGridSelectionFilter(), "Chọn các Lưới Trục để vẽ móng băng");
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			return new List<Reference>();
		}
	}

	public void TKUxnNK7AX8(UIDocument uidocument_0, ContinuousFootingProfile continuousFootingProfile_0, IList<Reference> ilist_0)
	{
		Document q89bVgacRXf = uidocument_0.Document;
		List<Grid> list = ilist_0.Select((Reference r) => q89bVgacRXf.GetElement(r)).OfType<Grid>().ToList();
		if (list.Count == 0)
		{
			return;
		}
		FloorType floorType = new FilteredElementCollector(q89bVgacRXf).OfClass(typeof(FloorType)).Cast<FloorType>().FirstOrDefault((FloorType ft) => ft.IsFoundationSlab);
		FamilySymbol familySymbol = new FilteredElementCollector(q89bVgacRXf).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_StructuralFraming).Cast<FamilySymbol>()
			.FirstOrDefault();
		if (floorType != null)
		{
			using (Transaction transaction = new Transaction(q89bVgacRXf, "Mô Hình Móng Băng"))
			{
				transaction.Start();
				if (familySymbol != null && !familySymbol.IsActive)
				{
					familySymbol.Activate();
				}
				new List<Curve>();
				Level level = q89bVgacRXf.ActiveView.GenLevel;
				if (level == null)
				{
					level = (from Level l in new FilteredElementCollector(q89bVgacRXf).OfClass(typeof(Level))
						orderby l.Elevation
						select l).FirstOrDefault();
				}
				if (level == null)
				{
					throw new Exception("Không tìm thấy Level nào.");
				}
				double num = UnitUtils.ConvertToInternalUnits(continuousFootingProfile_0.B, UnitTypeId.Millimeters);
				double value = UnitUtils.ConvertToInternalUnits(continuousFootingProfile_0.H, UnitTypeId.Millimeters);
				UnitUtils.ConvertToInternalUnits(continuousFootingProfile_0.Bd, UnitTypeId.Millimeters);
				UnitUtils.ConvertToInternalUnits(continuousFootingProfile_0.Hd, UnitTypeId.Millimeters);
				double num2 = UnitUtils.ConvertToInternalUnits(continuousFootingProfile_0.E, UnitTypeId.Millimeters);
				foreach (Grid item in list)
				{
					Line line = item.Curve as Line;
					if (!(line == null))
					{
						XYZ endPoint = line.GetEndPoint(0);
						XYZ endPoint2 = line.GetEndPoint(1);
						XYZ xYZ = (endPoint2 - endPoint).Normalize();
						XYZ xYZ2 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0).Normalize();
						XYZ xYZ3 = endPoint + xYZ2 * num2;
						XYZ xYZ4 = endPoint2 + xYZ2 * num2;
						Line.CreateBound(xYZ3, xYZ4);
						XYZ xYZ5 = xYZ2 * (num2 - num / 2.0);
						XYZ xYZ6 = xYZ2 * (num2 + num / 2.0);
						XYZ xYZ7 = endPoint + xYZ5;
						XYZ xYZ8 = endPoint2 + xYZ5;
						XYZ xYZ9 = endPoint2 + xYZ6;
						XYZ xYZ10 = endPoint + xYZ6;
						xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, level.Elevation);
						xYZ8 = new XYZ(xYZ8.X, xYZ8.Y, level.Elevation);
						xYZ9 = new XYZ(xYZ9.X, xYZ9.Y, level.Elevation);
						xYZ10 = new XYZ(xYZ10.X, xYZ10.Y, level.Elevation);
						CurveLoop curveLoop = new CurveLoop();
						curveLoop.Append(Line.CreateBound(xYZ7, xYZ8));
						curveLoop.Append(Line.CreateBound(xYZ8, xYZ9));
						curveLoop.Append(Line.CreateBound(xYZ9, xYZ10));
						curveLoop.Append(Line.CreateBound(xYZ10, xYZ7));
						IList<CurveLoop> profile = new List<CurveLoop> { curveLoop };
						Floor firstElement = Floor.Create(q89bVgacRXf, profile, floorType.Id, level.Id);
						Parameter parameter = ((Element)floorType).get_Parameter(BuiltInParameter.FLOOR_ATTR_THICKNESS_PARAM);
						if (parameter != null && !parameter.IsReadOnly)
						{
							parameter.Set(value);
						}
						if (familySymbol != null)
						{
							XYZ endpoint = new XYZ(xYZ3.X, xYZ3.Y, level.Elevation);
							XYZ endpoint2 = new XYZ(xYZ4.X, xYZ4.Y, level.Elevation);
							Line curve = Line.CreateBound(endpoint, endpoint2);
							FamilyInstance secondElement = q89bVgacRXf.Create.NewFamilyInstance(curve, familySymbol, level, StructuralType.Beam);
							JoinGeometryUtils.JoinGeometry(q89bVgacRXf, firstElement, secondElement);
						}
					}
				}
				transaction.Commit();
				return;
			}
		}
		throw new Exception("Không tìm thấy loại FloorType Foundation Slab nào trong dự án.");
	}

	internal static bool U9rcbH6LZPSMSlnvgeDY()
	{
		return kDFI1X6L3kE1SJBjubnJ == null;
	}
}
