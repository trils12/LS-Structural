using System;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Management.IFCExport.UI;

public static class IfcCoordinateConverter
{
	private static object hpfl7sw8wZZecoNnQrVW;

	private static double VbvLXErMXvQ(double double_0)
	{
		return UnitUtils.ConvertFromInternalUnits(double_0, UnitTypeId.Meters);
	}

	public static IfcVector3 Point(XYZ p)
	{
		return new IfcVector3
		{
			X = VbvLXErMXvQ(p.X),
			Y = VbvLXErMXvQ(p.Y),
			Z = VbvLXErMXvQ(p.Z)
		};
	}

	private static IfcVector3 Direction(XYZ p)
	{
		return new IfcVector3
		{
			X = p.X,
			Y = p.Y,
			Z = p.Z
		};
	}

	public static IfcTransformData IIqLX4IYKjk(Transform transform_0)
	{
		return new IfcTransformData
		{
			Origin = Point(transform_0.Origin),
			BasisX = Direction(transform_0.BasisX),
			BasisY = Direction(transform_0.BasisY),
			BasisZ = Direction(transform_0.BasisZ)
		};
	}

	private static XYZ Shared(ProjectLocation location, XYZ p)
	{
		using ProjectPosition projectPosition = location.GetProjectPosition(p);
		return new XYZ(projectPosition.EastWest, projectPosition.NorthSouth, projectPosition.Elevation);
	}

	public static IfcCoordinateInfo uVGLXoNDcD0(Document document_0)
	{
		ProjectLocation activeProjectLocation = document_0.ActiveProjectLocation;
		if (activeProjectLocation == null)
		{
			throw new InvalidOperationException("Không có Project Location đang hoạt động.");
		}
		XYZ xYZ = Shared(activeProjectLocation, XYZ.Zero);
		IfcCoordinateInfo ifcCoordinateInfo = new IfcCoordinateInfo
		{
			Location = activeProjectLocation.Name
		};
		SiteLocation siteLocation = document_0.SiteLocation;
		object obj;
		if (siteLocation == null)
		{
			obj = null;
		}
		else
		{
			obj = siteLocation.Name;
			if (obj != null)
			{
				goto IL_0148;
			}
		}
		obj = "";
		goto IL_0148;
		IL_0148:
		ifcCoordinateInfo.Site = (string)obj;
		ifcCoordinateInfo.InternalToShared = new IfcTransformData
		{
			Origin = Point(xYZ),
			BasisX = Direction(Shared(activeProjectLocation, XYZ.BasisX) - xYZ),
			BasisY = Direction(Shared(activeProjectLocation, XYZ.BasisY) - xYZ),
			BasisZ = Direction(Shared(activeProjectLocation, XYZ.BasisZ) - xYZ)
		};
		IfcCoordinateInfo ifcCoordinateInfo2 = ifcCoordinateInfo;
		using (Transform transform_ = activeProjectLocation.GetTotalTransform())
		{
			ifcCoordinateInfo2.ProjectLocationTotalTransform = IIqLX4IYKjk(transform_);
		}
		using (ProjectPosition projectPosition = activeProjectLocation.GetProjectPosition(XYZ.Zero))
		{
			ifcCoordinateInfo2.TrueNorthDegrees = projectPosition.Angle * 180.0 / Math.PI;
		}
		using FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0).OfClass(typeof(BasePoint));
		foreach (BasePoint item in filteredElementCollector)
		{
			if (item.IsShared)
			{
				ifcCoordinateInfo2.SurveyPointInternal = Point(item.Position);
				ifcCoordinateInfo2.SurveyPointShared = Point(item.SharedPosition);
			}
			else
			{
				ifcCoordinateInfo2.ProjectBasePointInternal = Point(item.Position);
				ifcCoordinateInfo2.ProjectBasePointShared = Point(item.SharedPosition);
			}
		}
		return ifcCoordinateInfo2;
	}

	internal static bool NuemCnw8QFan74umHwa9()
	{
		return hpfl7sw8wZZecoNnQrVW == null;
	}
}
