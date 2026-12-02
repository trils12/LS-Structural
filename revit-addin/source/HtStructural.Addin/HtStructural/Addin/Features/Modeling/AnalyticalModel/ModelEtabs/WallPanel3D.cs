using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public class WallPanel3D
{
	private static object SqlaKj6wCTfhiqj1A55V;

	public string Id { get; set; } = Guid.NewGuid().ToString();

	public string Name { get; set; }

	public List<Point3DData> CornerPoints { get; set; } = new List<Point3DData>();

	public double Thickness { get; set; }

	public string Material { get; set; } = "B25";

	public string StoryName { get; set; }

	public bool IsSelected { get; set; }

	internal static bool FBn4mS6wiQKKpPLNw3H4()
	{
		return SqlaKj6wCTfhiqj1A55V == null;
	}
}
