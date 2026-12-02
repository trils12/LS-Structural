using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

public class EtabsForceResult
{
	internal static object klwpkPQpvdtIUD8kQoCM;

	public string StripName { get; set; }

	public string Story { get; set; }

	public string Direction { get; set; }

	public double Station { get; set; }

	public double StationX { get; set; }

	public double StationY { get; set; }

	public double NegativeMoment { get; set; }

	public double PositiveMoment { get; set; }

	public double StripWidth { get; set; }

	public double StripThickness { get; set; } = 200.0;

	public string ComboName { get; set; }

	public string TopComboName { get; set; }

	public string BotComboName { get; set; }

	public double StartX { get; set; }

	public double StartY { get; set; }

	public double MidX { get; set; }

	public double MidY { get; set; }

	public double EndX { get; set; }

	public double EndY { get; set; }

	public double MidZ { get; set; }

	public List<double> XStations { get; set; } = new List<double>();

	public List<double> MomentValues { get; set; } = new List<double>();

	public double Length { get; set; }

	internal static bool d8sCDeQpBwPijUFMaaEK()
	{
		return klwpkPQpvdtIUD8kQoCM == null;
	}
}
