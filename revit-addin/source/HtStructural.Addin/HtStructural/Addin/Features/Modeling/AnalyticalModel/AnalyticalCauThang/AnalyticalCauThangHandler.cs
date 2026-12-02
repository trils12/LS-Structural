using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalCauThang;

public class AnalyticalCauThangHandler : IExternalEventHandler
{
	private Action<UIApplication> tCWjTK63MV4;

	private static object UoVpux625YOnGDYH4gD0;

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			tCWjTK63MV4?.Invoke(uiapplication_0);
		}
		catch (Exception exception_)
		{
			AnalyticalStairsLogger.vTpjRue2sOg("Handler Execute", exception_);
		}
		finally
		{
			tCWjTK63MV4 = null;
		}
	}

	public string GetName()
	{
		return "AnalyticalCauThangHandler";
	}

	public void xcIjTaNWRCj(Action<UIApplication> action_1)
	{
		tCWjTK63MV4 = action_1;
	}

	internal static bool tUh3v162ufEU9NRkeR6b()
	{
		return UoVpux625YOnGDYH4gD0 == null;
	}
}
