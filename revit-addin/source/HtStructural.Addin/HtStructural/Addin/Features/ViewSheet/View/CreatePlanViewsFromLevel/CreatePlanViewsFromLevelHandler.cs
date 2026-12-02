using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.ViewSheet.View.CreatePlanViewsFromLevel;

public class CreatePlanViewsFromLevelHandler : IExternalEventHandler
{
	private Action<UIApplication> GNGKKC4QNT;

	private static object C6qj2chql51HyF6conrZ;

	public void HVuKa7tce3(Action<UIApplication> action_1)
	{
		GNGKKC4QNT = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			GNGKKC4QNT?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi", "Loi thuc thi Modeless Event: " + ex.Message);
		}
		finally
		{
			GNGKKC4QNT = null;
		}
	}

	public string GetName()
	{
		return "CreatePlanViewsFromLevelHandler";
	}

	internal static bool W6YBmFhqMmTdvg9W56Hx()
	{
		return C6qj2chql51HyF6conrZ == null;
	}
}
