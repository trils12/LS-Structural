using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Estimation.Cost;

public class RoughStructureEstimationHandler : IExternalEventHandler
{
	private Action<UIApplication>? N9kcglOyrq;

	private static object x0GNchhW1PH4bIxdj7dr;

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			N9kcglOyrq?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi", "Lỗi khi thực thi tác vụ Revit: " + ex.Message);
		}
		finally
		{
			N9kcglOyrq = null;
		}
	}

	public string GetName()
	{
		return "RoughStructureEstimationHandler";
	}

	public void H4Ecq0B10m(Action<UIApplication> action_1)
	{
		N9kcglOyrq = action_1;
	}

	internal static bool epGB05hW7W46UuFqcbXX()
	{
		return x0GNchhW1PH4bIxdj7dr == null;
	}
}
