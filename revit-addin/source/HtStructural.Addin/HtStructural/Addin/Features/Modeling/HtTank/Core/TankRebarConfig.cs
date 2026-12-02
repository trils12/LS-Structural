using System;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public sealed class TankRebarConfig
{
	private static object QCPIkoQT6qH7CrQM6huN;

	public TankRebarSpec BaseMain { get; set; } = new TankRebarSpec();

	public int BaseLayers { get; set; } = 2;

	public TankRebarSpec BaseChair { get; set; } = new TankRebarSpec();

	public double BaseChairWidth { get; set; } = 200.0;

	public TankRebarSpec BaseUbar { get; set; } = new TankRebarSpec();

	public TankRebarSpec WallVertical { get; set; } = new TankRebarSpec();

	public TankRebarSpec WallHorizontal { get; set; } = new TankRebarSpec();

	public int WallLayers { get; set; } = 2;

	public TankRebarSpec WallTie { get; set; } = new TankRebarSpec();

	public TankRebarSpec Haunch { get; set; } = new TankRebarSpec();

	public TankRebarSpec DividerVertical { get; set; } = new TankRebarSpec();

	public TankRebarSpec DividerHorizontal { get; set; } = new TankRebarSpec();

	public TankRebarSpec RoofMain { get; set; } = new TankRebarSpec();

	public int RoofLayers { get; set; } = 2;

	public TankRebarSpec RoofManholeTrim { get; set; } = new TankRebarSpec();

	public double AnchorD { get; set; } = 15.0;

	public double LapD { get; set; } = 30.0;

	public double HookD { get; set; } = 10.0;

	public double HookBendD { get; set; } = 6.0;

	public double HookMinMm { get; set; } = 60.0;

	public TankRebarSpec BeamMain { get; set; } = new TankRebarSpec();

	public TankRebarSpec BeamStirrup { get; set; } = new TankRebarSpec();

	public TankRebarSpec SlabMain { get; set; } = new TankRebarSpec();

	public TankRebarSpec SlabDist { get; set; } = new TankRebarSpec();

	public TankRebarSpec SlabLift { get; set; } = new TankRebarSpec();

	public double SlabCover { get; set; } = 20.0;

	public double Hook(int dia)
	{
		return Math.Max(HookMinMm, HookBendD * (double)dia);
	}

	internal static bool TGMetbQTrLrnMhXvaRon()
	{
		return QCPIkoQT6qH7CrQM6huN == null;
	}
}
