using System;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.ShearBeamBeam;

public class SteelShearBeamBeamHandler : IExternalEventHandler
{
	private Action<UIApplication>? I8XTCFaEfN;

	internal static object L6J0TuhWprEIum8BauGs;

	public void smlTLyVhUk(Action<UIApplication> action_1)
	{
		I8XTCFaEfN = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (I8XTCFaEfN != null)
			{
				I8XTCFaEfN(uiapplication_0);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi trong SteelShearBeamBeamHandler: ", ex);
		}
		finally
		{
			I8XTCFaEfN = null;
		}
	}

	public string GetName()
	{
		return "SteelShearBeamBeamHandler";
	}

	internal static bool OTjxlwhWt636V18YXsT7()
	{
		return L6J0TuhWprEIum8BauGs == null;
	}
}
