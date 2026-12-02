using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepCap2;

public sealed class SteelBeamClass2DesignExternalEventHandler : IExternalEventHandler
{
	private readonly SteelBeamClass2DesignViewModel TP2xEKInFti;

	internal static object ayXQrc63cvyOCISS40Ri;

	public SteelBeamClass2DesignExternalEventHandler(SteelBeamClass2DesignViewModel steelBeamClass2DesignViewModel_1)
	{
		TP2xEKInFti = steelBeamClass2DesignViewModel_1 ?? throw new ArgumentNullException("viewModel");
	}

	public void Execute(UIApplication uiapplication_0)
	{
	}

	public string GetName()
	{
		return "SteelBeamClass2DesignExternalEventHandler";
	}

	internal static bool dhKI4q63TaeMEZ9g5E0h()
	{
		return ayXQrc63cvyOCISS40Ri == null;
	}
}
