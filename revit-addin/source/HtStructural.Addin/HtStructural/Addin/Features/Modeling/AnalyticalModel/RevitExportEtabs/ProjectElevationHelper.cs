using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

public static class ProjectElevationHelper
{
	internal static object BlL0WcwsTpSTJuUPjufo;

	public static double Oq0nth7DVaj(Document document_0)
	{
		if (document_0 == null)
		{
			return 0.0;
		}
		try
		{
			BasePoint projectBasePoint = BasePoint.GetProjectBasePoint(document_0);
			if (projectBasePoint != null)
			{
				return projectBasePoint.Position.Z;
			}
		}
		catch
		{
		}
		try
		{
			Level level = new FilteredElementCollector(document_0).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault();
			if (level != null)
			{
				return level.ProjectElevation - level.Elevation;
			}
		}
		catch
		{
		}
		return 0.0;
	}

	public static double CU0ntw6GlkH(Level level_0)
	{
		return level_0?.ProjectElevation ?? 0.0;
	}

	public static double UHantQrCqfI(Document document_0, double double_0)
	{
		return (double_0 - Oq0nth7DVaj(document_0)) * 0.3048;
	}

	internal static bool ddVhyMws3exNchA4ltI6()
	{
		return BlL0WcwsTpSTJuUPjufo == null;
	}
}
