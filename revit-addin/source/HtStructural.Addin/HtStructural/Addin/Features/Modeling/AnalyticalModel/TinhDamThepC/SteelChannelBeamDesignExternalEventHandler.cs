using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;

public sealed class SteelChannelBeamDesignExternalEventHandler : IExternalEventHandler
{
	private readonly SteelChannelBeamDesignViewModel x1Xx1poSvfr;

	internal static object LUEajp6cDG0IK4S1cLYq;

	public SteelChannelBeamDesignExternalEventHandler(SteelChannelBeamDesignViewModel steelChannelBeamDesignViewModel_1)
	{
		x1Xx1poSvfr = steelChannelBeamDesignViewModel_1 ?? throw new ArgumentNullException("viewModel");
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			x1Xx1poSvfr.XnixqcAnJhn(uiapplication_0.ActiveUIDocument);
		}
		catch (Exception ex)
		{
			x1Xx1poSvfr.X0axqNkr7ur("Không thể đọc lựa chọn Revit: " + ex.Message, bool_1: true);
		}
	}

	public string GetName()
	{
		return "SteelChannelBeamDesignExternalEventHandler";
	}

	internal static bool rK5rbb6cb8fTeR7fXXqV()
	{
		return LUEajp6cDG0IK4S1cLYq == null;
	}
}
