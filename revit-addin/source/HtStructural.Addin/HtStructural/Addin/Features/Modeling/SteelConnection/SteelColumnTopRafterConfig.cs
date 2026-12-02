using System;
using System.Collections.Generic;
using System.Globalization;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public class SteelColumnTopRafterConfig
{
	internal static object trk4foreD6uFpGF08SlC;

	public string ColumnId { get; set; } = "";

	public string Rafter1Id { get; set; } = "";

	public string Rafter2Id { get; set; } = "";

	public List<string> CreatedHandles { get; set; } = new List<string>();

	public ColumnTopRafterJointType JointType { get; set; } = ColumnTopRafterJointType.EaveSlopedEndPlate;

	public double PlateThickness { get; set; } = 20.0;

	public double PlateWidth { get; set; } = 250.0;

	public double PlateHeight { get; set; } = 650.0;

	public double ProjectionTop { get; set; } = 50.0;

	public double ProjectionBottom { get; set; } = 50.0;

	public double ProjectionLeft { get; set; } = 20.0;

	public double ProjectionRight { get; set; } = 20.0;

	public double Clearance { get; set; }

	public string PlateOrientation { get; set; } = "PerpendicularToRafter";

	public double CapPlateThickness { get; set; } = 20.0;

	public double CapPlateWidth { get; set; } = 300.0;

	public double CapPlateLength { get; set; } = 500.0;

	public bool HasFlangeStopPlates { get; set; } = true;

	public double StopPlateThickness { get; set; } = 12.0;

	public double StopPlateHeight { get; set; } = 200.0;

	public double StopPlateProjectionBelow { get; set; } = 80.0;

	public double StopPlateClearance { get; set; } = 5.0;

	public string BoltStandard { get; set; } = "ASTM A325";

	public string BoltGrade { get; set; } = "8.8";

	public string BoltDiameter { get; set; } = "M20";

	public double BoltGauge { get; set; } = 120.0;

	public bool IsInverted { get; set; }

	public string SpacingsYTopOut { get; set; } = "60";

	public string SpacingsYTopIn { get; set; } = "100";

	public string SpacingsYBotIn { get; set; } = "100";

	public string SpacingsYBotOut { get; set; } = "60";

	public string SpacingsX { get; set; } = "120";

	public bool IsConcreteColumn { get; set; }

	public double GroutThickness { get; set; } = 30.0;

	public string AnchorDiameter { get; set; } = "M24";

	public double AnchorLength { get; set; } = 500.0;

	public string AnchorHookType { get; set; } = "L-Hook";

	public bool HasTriangularStiffeners { get; set; } = true;

	public double TriangularStiffenerThickness { get; set; } = 12.0;

	public double TriangularStiffenerLength { get; set; } = 150.0;

	public double TriangularStiffenerHeight { get; set; } = 150.0;

	public bool HasColumnTransverseStiffener { get; set; } = true;

	public double ColumnTransverseStiffenerThickness { get; set; } = 12.0;

	public double ColumnTransverseStiffenerChamfer { get; set; } = 15.0;

	public bool HasColumnDiagonalStiffener { get; set; }

	public double ColumnDiagonalStiffenerThickness { get; set; } = 12.0;

	public bool HasHaunch { get; set; }

	public double HaunchLength { get; set; } = 600.0;

	public double HaunchHeight { get; set; } = 300.0;

	public double HaunchFlangeThickness { get; set; } = 12.0;

	public double HaunchWebThickness { get; set; } = 8.0;

	public bool HasRafterWebStiffener { get; set; }

	public double RafterWebStiffenerThickness { get; set; } = 10.0;

	public double WeldThicknessFlange { get; set; } = 8.0;

	public double WeldThicknessWeb { get; set; } = 6.0;

	public double WeldThicknessStiffener { get; set; } = 6.0;

	public double DesignAxialForceN { get; set; }

	public double DesignShearForceV { get; set; } = 50.0;

	public double DesignMomentM { get; set; } = 80.0;

	public List<double> ParseSpacings(string input)
	{
		List<double> list = new List<double>();
		if (!string.IsNullOrWhiteSpace(input))
		{
			string[] array = input.Split(new char[3] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				if (double.TryParse(array[i].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && result > 0.0)
				{
					list.Add(result);
				}
			}
			return list;
		}
		return list;
	}

	internal static bool hmAx70rebuVT7O9YqeYb()
	{
		return trk4foreD6uFpGF08SlC == null;
	}
}
