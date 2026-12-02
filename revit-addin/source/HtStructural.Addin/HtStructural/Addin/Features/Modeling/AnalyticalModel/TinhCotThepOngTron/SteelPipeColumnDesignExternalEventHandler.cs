using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThepOngTron;

public sealed class SteelPipeColumnDesignExternalEventHandler : IExternalEventHandler
{
	private Action<UIApplication> E579UzHMXZm;

	private static object Gy95bSQkpPabWGSWqi7p;

	public void wus9UtGTDxc(Action<UIApplication> action_1)
	{
		E579UzHMXZm = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			E579UzHMXZm?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi thực thi", "Lỗi: " + ex.Message);
		}
		finally
		{
			E579UzHMXZm = null;
		}
	}

	public string GetName()
	{
		return "SteelPipeColumnDesignExternalEventHandler";
	}

	internal static bool GEOQ0ZQktsjV2XUHCU1f()
	{
		return Gy95bSQkpPabWGSWqi7p == null;
	}
}
