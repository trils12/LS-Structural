namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

public class EtabsLoadAssignment
{
	internal static object su5xMs6ILFXG9nUrg6EV;

	public string ElementName { get; set; }

	public string ElementType { get; set; }

	public string LoadPattern { get; set; }

	public string LoadType { get; set; }

	public int Direction { get; set; }

	public double PointDist { get; set; }

	public double PointValue { get; set; }

	public double Dist1 { get; set; }

	public double Dist2 { get; set; } = 1.0;

	public double Val1 { get; set; }

	public double Val2 { get; set; }

	public double UniformValue { get; set; }

	public int RevitLoadId { get; set; }

	public int HostRevitId { get; set; }

	public string DisplayValue1 => LoadType switch
	{
		"Distributed" => $"{Val1:F2} kN/m", 
		"Uniform" => $"{UniformValue:F2} kN/m²", 
		"Point" => $"{PointValue:F2} kN", 
		_ => "", 
	};

	public string DisplayValue2
	{
		get
		{
			string loadType = LoadType;
			if (loadType == "Point")
			{
				return $"d={PointDist:F2}";
			}
			if (loadType == "Distributed")
			{
				return $"{Val2:F2} kN/m";
			}
			return "";
		}
	}

	internal static bool MnQBxt6ICBdUX8XvLfiE()
	{
		return su5xMs6ILFXG9nUrg6EV == null;
	}
}
