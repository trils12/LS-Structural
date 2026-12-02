using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public sealed class SteelBeamDesignExternalEventHandler : IExternalEventHandler
{
	private readonly SteelBeamDesignViewModel OX3xAuj3WuS;

	internal static object FLTnRI6ZjFtTbdcuRNpi;

	public SteelBeamDesignExternalEventHandler(SteelBeamDesignViewModel steelBeamDesignViewModel_1)
	{
		OX3xAuj3WuS = steelBeamDesignViewModel_1 ?? throw new ArgumentNullException("viewModel");
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			OX3xAuj3WuS.zH4xYAC2njT(uiapplication_0.ActiveUIDocument);
		}
		catch (Exception ex)
		{
			OX3xAuj3WuS.aHoxYYiJ13D("Không thể đọc lựa chọn Revit: " + ex.Message, bool_1: true);
		}
	}

	public string GetName()
	{
		return "SteelBeamDesignExternalEventHandler";
	}

	internal static bool Gdt1cX6ZNQBgGmq1WQNC()
	{
		return FLTnRI6ZjFtTbdcuRNpi == null;
	}
}
