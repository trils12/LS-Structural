using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class ContinuousFootingHandler : IExternalEventHandler
{
	private Action<UIApplication> aObxn9n5uNQ;

	internal static object oQli4W6LNpl1wZF29pJv;

	public void ferxnM2TgxT(Action<UIApplication> action_1)
	{
		aObxn9n5uNQ = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			aObxn9n5uNQ?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Error", ex.Message);
		}
		finally
		{
			aObxn9n5uNQ = null;
		}
	}

	public string GetName()
	{
		return "ContinuousFootingHandler";
	}

	internal static bool KwguIW6LctJ3i45IcPlC()
	{
		return oQli4W6LNpl1wZF29pJv == null;
	}
}
