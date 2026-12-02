using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public class FootingMember3D
{
	internal static object LrghLx6wNcEkyvBf0tf5;

	public string Id { get; set; } = Guid.NewGuid().ToString();

	public string Name { get; set; }

	public Point3DData CenterPoint { get; set; }

	public double B { get; set; }

	public double L { get; set; }

	public double H { get; set; }

	public bool IsFixedSupport { get; set; } = true;

	public bool IsSelected { get; set; }

	internal static bool IB3Efx6wcTlpUDQKGeJt()
	{
		return LrghLx6wNcEkyvBf0tf5 == null;
	}
}
