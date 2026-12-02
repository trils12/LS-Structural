namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public class WindStoryLoad
{
	private static object HphcL26wRFiCCmg43EYL;

	public string StoryName { get; set; }

	public double Elevation { get; set; }

	public double StoryHeight { get; set; }

	public double Kz { get; set; }

	public double Qk { get; set; }

	public double ForceWx { get; set; }

	public double ForceWy { get; set; }

	public double LineLoadWxDon { get; set; }

	public double LineLoadWxHut { get; set; }

	public double LineLoadWyDon { get; set; }

	public double LineLoadWyHut { get; set; }

	public double LineLoadWxEdge
	{
		get
		{
			return LineLoadWxDon;
		}
		set
		{
			LineLoadWxDon = value;
		}
	}

	public double LineLoadWyEdge
	{
		get
		{
			return LineLoadWyDon;
		}
		set
		{
			LineLoadWyDon = value;
		}
	}

	internal static bool NpXWuY6wJ1WFVg1l3pLy()
	{
		return HphcL26wRFiCCmg43EYL == null;
	}
}
