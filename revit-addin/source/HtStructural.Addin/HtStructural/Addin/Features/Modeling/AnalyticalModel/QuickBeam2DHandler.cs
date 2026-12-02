using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class QuickBeam2DHandler : IExternalEventHandler
{
	private Action<UIApplication> rqyj4ta8M1f;

	private static object MWRI536u8HlJoCbXTSVV;

	public void Kmaj4pC5CUP(Action<UIApplication> action_1)
	{
		rqyj4ta8M1f = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			rqyj4ta8M1f?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Error", ex.Message);
		}
		finally
		{
			rqyj4ta8M1f = null;
		}
	}

	public string GetName()
	{
		return "QuickBeam2DHandler";
	}

	internal static bool MHIbq36u5XugGkcTmvXS()
	{
		return MWRI536u8HlJoCbXTSVV == null;
	}
}
