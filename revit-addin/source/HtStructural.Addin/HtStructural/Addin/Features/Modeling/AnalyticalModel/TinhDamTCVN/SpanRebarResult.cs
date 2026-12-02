namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class SpanRebarResult
{
	private static object HAmKbf65imCqj2LkGeD7;

	public int SpanIndex { get; set; }

	public double SpanLength { get; set; } = 4000.0;

	public double Width { get; set; } = 220.0;

	public bool IsConsole { get; set; }

	public SectionAsResult Section_Span { get; set; }

	public SectionAsResult Section_SupLeft { get; set; }

	public SectionAsResult Section_SupRight { get; set; }

	public string Bottom_CS { get; set; }

	public string Bottom_AddSpan { get; set; }

	public string Top_Left { get; set; }

	public string Top_Right { get; set; }

	public double AsBottom_Provided { get; set; }

	public double AsTop_Left_Provided { get; set; }

	public double AsTop_Right_Provided { get; set; }

	public string Stirrup_Support { get; set; }

	public string Stirrup_Mid { get; set; }

	public bool FlexPass_Span { get; set; }

	public bool FlexPass_SupLeft { get; set; }

	public bool FlexPass_SupRight { get; set; }

	public bool ShearPass_Left { get; set; }

	public bool ShearPass_Mid { get; set; }

	public bool ShearPass_Right { get; set; }

	public bool CrackPass_Span { get; set; }

	public bool CrackPass_SupLeft { get; set; }

	public bool IsConstructable { get; set; } = true;

	public string ConstructabilityNote { get; set; } = "OK";

	public bool IsAllPass
	{
		get
		{
			if (!FlexPass_Span || !FlexPass_SupLeft || !FlexPass_SupRight || !ShearPass_Left || !ShearPass_Mid || !ShearPass_Right || !CrackPass_Span || !CrackPass_SupLeft)
			{
				return false;
			}
			return IsConstructable;
		}
	}

	internal static bool tHyUu065eK43I0HEootM()
	{
		return HAmKbf65imCqj2LkGeD7 == null;
	}
}
