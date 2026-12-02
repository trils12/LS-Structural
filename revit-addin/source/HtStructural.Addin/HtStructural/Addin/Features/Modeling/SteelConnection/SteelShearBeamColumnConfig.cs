using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public class SteelShearBeamColumnConfig
{
	private static object KR9KRRrejJ5Hxm0a9pZE;

	public string PrimaryId { get; set; } = "";

	public string SecondaryId { get; set; } = "";

	public List<string> CreatedHandles { get; set; } = new List<string>();

	public BeamColumnShearConnectionType ConnectionType { get; set; }

	public double PlateThickness { get; set; } = 10.0;

	public double PlateWidth { get; set; } = 100.0;

	public double PlateLength { get; set; } = 200.0;

	public double ExtTop { get; set; } = 10.0;

	public double ExtBottom { get; set; } = 10.0;

	public double PlateChamfer { get; set; } = 15.0;

	public string BoltStandard { get; set; } = "ASTM A325";

	public string BoltGrade { get; set; } = "8.8";

	public string BoltDiameter { get; set; } = "M20";

	public double BoltGauge { get; set; } = 50.0;

	public int BoltRows { get; set; } = 3;

	public string BoltRowSpacingsText { get; set; } = "60";

	public double BoltEdgeTop { get; set; } = 40.0;

	public bool IsInverted { get; set; }

	public double WeldThicknessWeb { get; set; } = 6.0;

	public double WeldThicknessFlange { get; set; } = 8.0;

	public bool IsBuiltUpSection { get; set; } = true;

	internal static bool QqtKQvreNou8x0sLu64O()
	{
		return KR9KRRrejJ5Hxm0a9pZE == null;
	}
}
