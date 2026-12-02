using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Numbering.ToaDoCoc;

using Parameter = Autodesk.Revit.DB.Parameter;

public class PileCoordinateUpdater : IUpdater
{
	private static UpdaterId IVjUhMaENIK;

	private static object kRbxshwvcJcGQaPujiYh;

	public static UpdaterId QAYUhnRe32f()
	{
		if (IVjUhMaENIK == null)
		{
			IVjUhMaENIK = new UpdaterId(new AddInId(new Guid("9c4202a4-86fd-4b95-9f8a-9d5aeb16f7a9")), new Guid("7c3f5c2d-1b4e-4f7a-9c8d-2e5f6a7b9c2d"));
		}
		return IVjUhMaENIK;
	}

	public static void PUgUhs4h9He(Document document_0)
	{
		try
		{
			UpdaterId id = QAYUhnRe32f();
			LogHelper.Log("[PileCoordinateUpdater] Dang ky updater cho doc: " + document_0.Title);
			if (!UpdaterRegistry.IsUpdaterRegistered(id, document_0))
			{
				UpdaterRegistry.RegisterUpdater(new PileCoordinateUpdater(), document_0, isOptional: true);
				LogHelper.Log("[PileCoordinateUpdater] Da goi RegisterUpdater.");
				ElementCategoryFilter filter = new ElementCategoryFilter(BuiltInCategory.OST_StructuralFoundation);
				ElementCategoryFilter filter2 = new ElementCategoryFilter(BuiltInCategory.OST_StructuralColumns);
				LogicalOrFilter filter3 = new LogicalOrFilter(filter, filter2);
				UpdaterRegistry.AddTrigger(id, filter3, Element.GetChangeTypeAny());
				UpdaterRegistry.AddTrigger(id, filter3, Element.GetChangeTypeElementAddition());
				LogHelper.Log("[PileCoordinateUpdater] Da them triggers cho Any va Addition.");
			}
			else
			{
				LogHelper.Log("[PileCoordinateUpdater] Updater da duoc dang ky trong document tu truoc.");
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[PileCoordinateUpdater] Loi dang ky updater", ex);
		}
	}

	public static void lmqUhHO7E45(Document document_0)
	{
		try
		{
			UpdaterId id = QAYUhnRe32f();
			LogHelper.Log("[PileCoordinateUpdater] Huy dang ky updater cho doc: " + document_0.Title);
			if (UpdaterRegistry.IsUpdaterRegistered(id, document_0))
			{
				UpdaterRegistry.UnregisterUpdater(id, document_0);
				LogHelper.Log("[PileCoordinateUpdater] Huy dang ky thanh cong.");
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[PileCoordinateUpdater] Loi huy dang ky updater", ex);
		}
	}

	public void Execute(UpdaterData updaterData_0)
	{
		Document document = updaterData_0.GetDocument();
		if (document == null)
		{
			return;
		}
		LogHelper.Log("[PileCoordinateUpdater] Execute duoc goi cho doc: " + document.Title);
		PileCoordinateSettings pileCoordinateSettings = PileCoordinateSettings.Load();
		if (pileCoordinateSettings != null)
		{
			if (pileCoordinateSettings.AutoUpdate)
			{
				ICollection<ElementId> modifiedElementIds = updaterData_0.GetModifiedElementIds();
				ICollection<ElementId> addedElementIds = updaterData_0.GetAddedElementIds();
				HashSet<ElementId> hashSet = new HashSet<ElementId>();
				if (modifiedElementIds != null)
				{
					hashSet.UnionWith(modifiedElementIds);
				}
				if (addedElementIds != null)
				{
					hashSet.UnionWith(addedElementIds);
				}
				LogHelper.Log($"[PileCoordinateUpdater] So luong element can xu ly: {hashSet.Count}");
				if (hashSet.Count == 0)
				{
					return;
				}
				XYZ xYZ = XYZ.Zero;
				ProjectLocation projectLocation = null;
				if (pileCoordinateSettings.CoordinateOrigin == "ProjectBasePoint")
				{
					xYZ = zMuUheVTjaX(document);
				}
				else if (pileCoordinateSettings.CoordinateOrigin == "SurveyPoint")
				{
					projectLocation = document.ActiveProjectLocation;
				}
				{
					foreach (ElementId item in hashSet)
					{
						try
						{
							Element element = document.GetElement(item);
							if (element == null || element.Category == null)
							{
								continue;
							}
							int num = element.Category.Id.bqynAg4Pog4();
							if ((num == -2001300 || num == -2001330) && element.Location is LocationPoint { Point: var point })
							{
								mtjUhCp3BLJ(element, out var double_, out var double_2);
								XYZ xyz_;
								double double_3;
								double double_4;
								if (pileCoordinateSettings.CoordinateOrigin == "SurveyPoint" && projectLocation != null)
								{
									ProjectPosition projectPosition = projectLocation.GetProjectPosition(point);
									xyz_ = new XYZ(projectPosition.EastWest, projectPosition.NorthSouth, projectPosition.Elevation);
									double_3 = projectLocation.GetProjectPosition(new XYZ(point.X, point.Y, double_)).Elevation;
									double_4 = projectLocation.GetProjectPosition(new XYZ(point.X, point.Y, double_2)).Elevation;
								}
								else
								{
									xyz_ = point - xYZ;
									double_3 = double_ - xYZ.Z;
									double_4 = double_2 - xYZ.Z;
								}
								ANiUhUoJjQZ(element, xyz_, double_3, double_4, pileCoordinateSettings);
							}
						}
						catch
						{
						}
					}
					return;
				}
			}
			LogHelper.Log("[PileCoordinateUpdater] Che do tu dong cap nhat (AutoUpdate) dang tat.");
		}
		else
		{
			LogHelper.Log("[PileCoordinateUpdater] Settings load ra null.");
		}
	}

	public static void ANiUhUoJjQZ(Element element_0, XYZ xyz_0, double double_0, double double_1, PileCoordinateSettings pileCoordinateSettings_0)
	{
		TwlUhLXi7EW(element_0, "HT_Pile_X", xyz_0.X, pileCoordinateSettings_0);
		TwlUhLXi7EW(element_0, "HT_Pile_Y", xyz_0.Y, pileCoordinateSettings_0);
		TwlUhLXi7EW(element_0, "HT_Pile_Z", xyz_0.Z, pileCoordinateSettings_0);
		TwlUhLXi7EW(element_0, "HT_Pile_Z_Top", double_0, pileCoordinateSettings_0);
		TwlUhLXi7EW(element_0, "HT_Pile_Z_Bottom", double_1, pileCoordinateSettings_0);
	}

	private static void TwlUhLXi7EW(Element element_0, string string_0, double double_0, PileCoordinateSettings pileCoordinateSettings_0)
	{
		Parameter parameter = element_0.LookupParameter(string_0);
		if (parameter == null || parameter.IsReadOnly)
		{
			return;
		}
		if (parameter.StorageType != StorageType.Double)
		{
			if (parameter.StorageType == StorageType.String)
			{
				double num = ((!(pileCoordinateSettings_0.DisplayUnit == "m")) ? (double_0 * 304.8) : (double_0 * 0.3048));
				string text = "F" + pileCoordinateSettings_0.DecimalPlaces;
				string text2 = num.ToString(text);
				if (!parameter.HasValue || !(parameter.AsString() == text2))
				{
					parameter.Set(text2);
				}
			}
		}
		else if (!parameter.HasValue || !(Math.Abs(parameter.AsDouble() - double_0) < 0.000328))
		{
			parameter.Set(double_0);
		}
	}

	public static void mtjUhCp3BLJ(Element element_0, out double double_0, out double double_1)
	{
		double num = 0.0;
		if (element_0.Location is LocationPoint locationPoint)
		{
			num = locationPoint.Point.Z;
		}
		double_0 = num;
		double_1 = num;
		Options options = new Options();
		options.DetailLevel = ViewDetailLevel.Fine;
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (!(geometryElement == null))
		{
			double double_2 = double.MaxValue;
			double double_3 = double.MinValue;
			bool bool_ = false;
			Va7UhiUxp5u(geometryElement, ref double_2, ref double_3, ref bool_);
			if (bool_)
			{
				double_0 = double_3;
				double_1 = double_2;
			}
		}
	}

	private static void Va7UhiUxp5u(GeometryElement geometryElement_0, ref double double_0, ref double double_1, ref bool bool_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (item is Solid { Volume: not (<=0.001) } solid)
			{
				foreach (Face face in solid.Faces)
				{
					Mesh mesh = face.Triangulate();
					if (mesh == null)
					{
						continue;
					}
					foreach (XYZ vertex in mesh.Vertices)
					{
						bool_0 = true;
						if (!(vertex.Z >= double_0))
						{
							double_0 = vertex.Z;
						}
						if (vertex.Z > double_1)
						{
							double_1 = vertex.Z;
						}
					}
				}
			}
			else if (item is GeometryInstance geometryInstance)
			{
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (instanceGeometry != null)
				{
					Va7UhiUxp5u(instanceGeometry, ref double_0, ref double_1, ref bool_0);
				}
			}
		}
	}

	public static XYZ zMuUheVTjaX(Document document_0)
	{
		Element element = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_ProjectBasePoint).FirstOrDefault();
		if (element == null || !(element.Location is LocationPoint locationPoint))
		{
			return XYZ.Zero;
		}
		return locationPoint.Point;
	}

	public static XYZ mIfUhlcRbjx(Document document_0)
	{
		Element element = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_SharedBasePoint).FirstOrDefault();
		if (element == null || !(element.Location is LocationPoint locationPoint))
		{
			return XYZ.Zero;
		}
		return locationPoint.Point;
	}

	public string GetAdditionalInformation()
	{
		return "Tu dong cap nhat toa do X, Y, Z, Dinh, Mui cua coc khi di chuyen.";
	}

	public ChangePriority GetChangePriority()
	{
		return ChangePriority.Structure;
	}

	UpdaterId IUpdater.GetUpdaterId()
	{
		return QAYUhnRe32f();
	}

	public string GetUpdaterName()
	{
		return "HT Pile Coordinate Updater";
	}

	internal static bool XA4sBOwvTJOCn95U1mv3()
	{
		return kRbxshwvcJcGQaPujiYh == null;
	}
}
