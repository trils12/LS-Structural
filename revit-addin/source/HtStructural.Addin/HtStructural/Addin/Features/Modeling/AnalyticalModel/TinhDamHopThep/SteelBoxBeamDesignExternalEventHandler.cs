using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamHopThep;

public class SteelBoxBeamDesignExternalEventHandler : IExternalEventHandler
{
	private readonly SteelBoxBeamDesignViewModel bVAxg6CwEr8;

	private static object oM4UHB6TGWVqY3j6kY1t;

	public SteelBoxBeamDesignExternalEventHandler(SteelBoxBeamDesignViewModel scbpNJxKMaRshK1weG16_1)
	{
		bVAxg6CwEr8 = scbpNJxKMaRshK1weG16_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
	}

	public string GetName()
	{
		return "SteelBoxBeamDesignExternalEventHandler";
	}

	internal static bool srb8By6Th8OMtk5MRi96()
	{
		return oM4UHB6TGWVqY3j6kY1t == null;
	}
}
