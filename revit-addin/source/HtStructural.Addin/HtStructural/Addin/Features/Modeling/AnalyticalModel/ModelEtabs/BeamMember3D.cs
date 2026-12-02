using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public class BeamMember3D
{
	internal static object IukWxH6wHU4o2wHBR6MN;

	public string Id { get; set; } = Guid.NewGuid().ToString();

	public string Name { get; set; }

	public Point3DData StartPoint { get; set; }

	public Point3DData EndPoint { get; set; }

	public double B { get; set; }

	public double H { get; set; }

	public string Material { get; set; } = "B25";

	public bool IsSubBeam { get; set; }

	public bool IsEdgeBeam { get; set; }

	public string StoryName { get; set; }

	public double CustomWallLoad { get; set; }

	public double WallLoad
	{
		get
		{
			return CustomWallLoad;
		}
		set
		{
			CustomWallLoad = value;
		}
	}

	public bool IsSelected { get; set; }

	internal static bool PpG3Wc6wUTXUtSeqx1vM()
	{
		return IukWxH6wHU4o2wHBR6MN == null;
	}
}
