using System;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.FrontPlateSplice;

public class SteelFrontPlateSpliceHandler : IExternalEventHandler
{
	private Action<UIApplication>? qTEct648J5;

	internal static object fk2dv8hWoSuLXX3ql7Rk;

	public void kgGcpqej0y(Action<UIApplication> action_1)
	{
		qTEct648J5 = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (qTEct648J5 != null)
			{
				qTEct648J5(uiapplication_0);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi trong SteelFrontPlateSpliceHandler: ", ex);
		}
		finally
		{
			qTEct648J5 = null;
		}
	}

	public string GetName()
	{
		return "SteelFrontPlateSpliceHandler";
	}

	internal static bool lCX8FBhWkLLP6yhQHtlB()
	{
		return fk2dv8hWoSuLXX3ql7Rk == null;
	}
}
