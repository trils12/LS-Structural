using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

public class SlabRebarLayer
{
	private static object bK6doKQpudNDU8q4fTKP;

	public List<RebarDiameterInfo> Diamonds { get; set; } = new List<RebarDiameterInfo>
	{
		new RebarDiameterInfo
		{
			Diameter = 8,
			Spacing = 100
		},
		new RebarDiameterInfo
		{
			Diameter = 10,
			IsSelected = true,
			Spacing = 120
		},
		new RebarDiameterInfo
		{
			Diameter = 12,
			Spacing = 150
		},
		new RebarDiameterInfo
		{
			Diameter = 14,
			Spacing = 170
		},
		new RebarDiameterInfo
		{
			Diameter = 16,
			Spacing = 200
		},
		new RebarDiameterInfo
		{
			Diameter = 18,
			Spacing = 200
		},
		new RebarDiameterInfo
		{
			Diameter = 20,
			Spacing = 200
		},
		new RebarDiameterInfo
		{
			Diameter = 22,
			Spacing = 250
		},
		new RebarDiameterInfo
		{
			Diameter = 25,
			Spacing = 250
		},
		new RebarDiameterInfo
		{
			Diameter = 28,
			Spacing = 300
		},
		new RebarDiameterInfo
		{
			Diameter = 32,
			Spacing = 300
		}
	};

	public bool UseContinuousRebar { get; set; }

	public int ContinuousDiameter { get; set; } = 10;

	public int ContinuousSpacing { get; set; } = 200;

	internal static bool dxN9EjQp1JOWiL8Ylp47()
	{
		return bK6doKQpudNDU8q4fTKP == null;
	}
}
