using System;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.BeamOverColumn;

public class SteelBeamOverColumnHandler : IExternalEventHandler
{
	private Action<UIApplication>? SjXTJgkNeE;

	internal static object AsUVijh8lo53L92KFarp;

	public void jkOTRYfgDc(Action<UIApplication> action_1)
	{
		SjXTJgkNeE = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (SjXTJgkNeE != null)
			{
				SjXTJgkNeE(uiapplication_0);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi trong SteelBeamOverColumnHandler: ", ex);
		}
		finally
		{
			SjXTJgkNeE = null;
		}
	}

	public string GetName()
	{
		return "SteelBeamOverColumnHandler";
	}

	internal static bool PAG1Grh8MhFX2FuEsohm()
	{
		return AsUVijh8lo53L92KFarp == null;
	}
}
