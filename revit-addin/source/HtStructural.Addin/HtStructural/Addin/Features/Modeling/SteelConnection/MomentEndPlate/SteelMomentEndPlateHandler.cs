using System;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.MomentEndPlate;

public class SteelMomentEndPlateHandler : IExternalEventHandler
{
	private Action<UIApplication>? qJscFUqOYB;

	internal static object wX5jJmhWKRYqaiIIlwtt;

	public void rqicAGdije(Action<UIApplication> action_1)
	{
		qJscFUqOYB = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (qJscFUqOYB != null)
			{
				qJscFUqOYB(uiapplication_0);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi trong SteelMomentEndPlateHandler: ", ex);
		}
		finally
		{
			qJscFUqOYB = null;
		}
	}

	public string GetName()
	{
		return "SteelMomentEndPlateHandler";
	}

	internal static bool IxG3JBhWEFwyphDcNLYR()
	{
		return wX5jJmhWKRYqaiIIlwtt == null;
	}
}
