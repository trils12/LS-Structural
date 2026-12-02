using System;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarTypeManager;

public class RebarTypeManagerHandler : IExternalEventHandler
{
	private Action<UIApplication>? K0YeehYeJQB;

	private static object eEZ49nQ9iqyZvLk2F7dK;

	public void nMJeeGCcvtr(Action<UIApplication> action_1)
	{
		K0YeehYeJQB = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			K0YeehYeJQB?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[RebarTypeManagerHandler] Execute error: " + ex.Message);
		}
		finally
		{
			K0YeehYeJQB = null;
		}
	}

	public string GetName()
	{
		return "RebarTypeManagerHandler";
	}

	internal static bool bYAciaQ9epPtCGSntkrS()
	{
		return eEZ49nQ9iqyZvLk2F7dK == null;
	}
}
