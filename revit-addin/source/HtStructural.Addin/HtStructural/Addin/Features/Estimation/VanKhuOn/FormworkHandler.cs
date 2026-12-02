#define TRACE
using System;
using System.Diagnostics;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Estimation.VanKhuOn;

public class FormworkHandler : IExternalEventHandler
{
	private Action<UIApplication> uXKsHAVhvEl;

	private static object CkEx0twHNC7BfIMc9ZbH;

	public void P9SsHkLMfOT(Action<UIApplication> action_1)
	{
		uXKsHAVhvEl = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (uXKsHAVhvEl == null)
		{
			return;
		}
		try
		{
			uXKsHAVhvEl(uiapplication_0);
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[FormworkHandler] Error executing action: " + ex.Message + "\n" + ex.StackTrace);
		}
		finally
		{
			uXKsHAVhvEl = null;
		}
	}

	public string GetName()
	{
		return "HT Formwork External Event Handler";
	}

	internal static bool kEqrMSwHchoS2AmftOnI()
	{
		return CkEx0twHNC7BfIMc9ZbH == null;
	}
}
