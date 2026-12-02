using System;
using System.Collections.Generic;
using System.Globalization;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public class SteelBeamOverColumnConfig
{
	internal static object lpIJvcrerR36gePfHp4P;

	public string ColumnId { get; set; } = "";

	public string BeamId { get; set; } = "";

	public string Beam2Id { get; set; } = "";

	public List<string> CreatedHandles { get; set; } = new List<string>();

	public BeamOverColumnJointMode JointMode { get; set; } = BeamOverColumnJointMode.Keo02RidgeFlangeBolted;

	public double CapPlateThickness { get; set; } = 20.0;

	public double CapPlateWidth { get; set; } = 260.0;

	public double CapPlateLength { get; set; } = 450.0;

	public bool IsSlopedCap { get; set; }

	public double SlopeAngleDeg { get; set; }

	public double FinPlateThickness { get; set; } = 12.0;

	public double FinPlateWidth { get; set; } = 140.0;

	public double FinPlateHeight { get; set; } = 240.0;

	public double FinPlateChamfer { get; set; } = 15.0;

	public double ClearanceGap { get; set; } = 15.0;

	public string BoltStandard { get; set; } = "ASTM A325";

	public string BoltGrade { get; set; } = "8.8";

	public string BoltDiameter { get; set; } = "M20";

	public double BoltGauge { get; set; } = 120.0;

	public double BoltPitch { get; set; } = 120.0;

	public int NumBoltRows { get; set; } = 3;

	public bool IsSlottedHole { get; set; }

	public string FlangeBoltSpacingsX { get; set; } = "100 150 100";

	public string WebBoltSpacingsY { get; set; } = "60 70 70";

	public bool IsConcreteColumn { get; set; }

	public double GroutThickness { get; set; } = 30.0;

	public string AnchorDiameter { get; set; } = "M24";

	public double AnchorLength { get; set; } = 500.0;

	public bool HasColumnWebStiffeners { get; set; } = true;

	public double ColumnWebStiffenerThickness { get; set; } = 12.0;

	public bool AutoColumnWebStiffenerSize { get; set; } = true;

	public double ColumnWebStiffenerWidth { get; set; } = 100.0;

	public double ColumnWebStiffenerHeight { get; set; } = 220.0;

	public double ColumnWebStiffenerInnerChamferX { get; set; } = 15.0;

	public double ColumnWebStiffenerInnerChamferY { get; set; } = 15.0;

	public double ColumnWebStiffenerOuterChamferX { get; set; } = 15.0;

	public double ColumnWebStiffenerOuterChamferY { get; set; } = 15.0;

	public bool HasColumnStiffener
	{
		get
		{
			return HasColumnWebStiffeners;
		}
		set
		{
			HasColumnWebStiffeners = value;
		}
	}

	public double ColumnStiffenerThickness
	{
		get
		{
			return ColumnWebStiffenerThickness;
		}
		set
		{
			ColumnWebStiffenerThickness = value;
		}
	}

	public bool HasBeamWebStiffeners { get; set; } = true;

	public double BeamWebStiffenerThickness { get; set; } = 10.0;

	public bool AutoBeamWebStiffenerSize { get; set; } = true;

	public bool KeepBeamWebStiffenersVertical { get; set; } = true;

	public double BeamWebStiffenerWidth { get; set; } = 100.0;

	public double BeamWebStiffenerHeight { get; set; } = 200.0;

	public double BeamWebStiffenerInnerChamferX { get; set; } = 15.0;

	public double BeamWebStiffenerInnerChamferY { get; set; } = 15.0;

	public double BeamWebStiffenerOuterChamferX { get; set; } = 15.0;

	public double BeamWebStiffenerOuterChamferY { get; set; } = 15.0;

	public bool HasBeamStiffener
	{
		get
		{
			return HasBeamWebStiffeners;
		}
		set
		{
			HasBeamWebStiffeners = value;
		}
	}

	public double BeamStiffenerThickness
	{
		get
		{
			return BeamWebStiffenerThickness;
		}
		set
		{
			BeamWebStiffenerThickness = value;
		}
	}

	public double WeldThicknessCap { get; set; } = 8.0;

	public double WeldThicknessFin { get; set; } = 6.0;

	public double DesignAxialForceN { get; set; } = 150.0;

	public double DesignShearForceV { get; set; } = 30.0;

	public double DesignMomentM { get; set; } = 10.0;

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

	internal static bool F9NJigreXENikHmFQRYI()
	{
		return lpIJvcrerR36gePfHp4P == null;
	}
}
