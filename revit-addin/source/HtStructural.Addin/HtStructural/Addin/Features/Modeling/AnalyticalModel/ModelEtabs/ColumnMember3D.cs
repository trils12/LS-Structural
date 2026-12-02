using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public class ColumnMember3D
{
	private static object EsuSm66wVeUiyXpSpihu;

	public string Id { get; set; } = Guid.NewGuid().ToString();

	public string Name { get; set; }

	public Point3DData BottomPoint { get; set; }

	public Point3DData TopPoint { get; set; }

	public double B { get; set; }

	public double H { get; set; }

	public double Rotation { get; set; }

	public string Material { get; set; } = "B25";

	public string StoryName { get; set; }

	public bool IsSelected { get; set; }

	internal static bool BrLT436wnswZyAS2t3yJ()
	{
		return EsuSm66wVeUiyXpSpihu == null;
	}
}
