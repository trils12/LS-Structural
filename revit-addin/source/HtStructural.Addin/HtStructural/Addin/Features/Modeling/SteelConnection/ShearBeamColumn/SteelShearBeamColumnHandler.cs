using System;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.ShearBeamColumn;

public class SteelShearBeamColumnHandler : IExternalEventHandler
{
	private Action<UIApplication>? bX4TMOXSNI;

	private static object CCS2nrh8Vbomf4sLd5qE;

	public void T5GTlR1tug(Action<UIApplication> action_1)
	{
		bX4TMOXSNI = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (bX4TMOXSNI != null)
			{
				bX4TMOXSNI(uiapplication_0);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi trong SteelShearBeamColumnHandler: ", ex);
		}
		finally
		{
			bX4TMOXSNI = null;
		}
	}

	public string GetName()
	{
		return "SteelShearBeamColumnHandler";
	}

	internal static bool mjGw1dh8nGsT6vtrfapp()
	{
		return CCS2nrh8Vbomf4sLd5qE == null;
	}
}
