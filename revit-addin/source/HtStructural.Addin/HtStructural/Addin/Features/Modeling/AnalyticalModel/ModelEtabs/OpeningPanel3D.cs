using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public class OpeningPanel3D
{
	private static object C4xrYL6wx0aVipRGLiMP;

	public string Id { get; set; } = Guid.NewGuid().ToString();

	public string Name { get; set; }

	public List<Point3DData> BoundaryPoints { get; set; } = new List<Point3DData>();

	public string StoryName { get; set; }

	public string HostSlabId { get; set; }

	public bool IsSelected { get; set; }

	internal static bool HS4Jtm6wmBQadeEFIbO5()
	{
		return C4xrYL6wx0aVipRGLiMP == null;
	}
}
