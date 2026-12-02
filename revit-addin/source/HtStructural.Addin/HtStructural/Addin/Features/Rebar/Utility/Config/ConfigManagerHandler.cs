using System;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Utility.Config;

public class ConfigManagerHandler : IExternalEventHandler
{
	private Action<UIApplication> WIUeCkriOSV;

	internal static object JDaW3iQM5tf0ggWjquhu;

	public void FuPeCo6tCu2(Action<UIApplication> action_1)
	{
		WIUeCkriOSV = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			WIUeCkriOSV?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[ConfigManagerHandler] Execute error: " + ex.Message);
		}
		finally
		{
			WIUeCkriOSV = null;
		}
	}

	public string GetName()
	{
		return "ConfigManagerHandler";
	}

	internal static bool RVXQJtQMumnNnGLI3bsL()
	{
		return JDaW3iQM5tf0ggWjquhu == null;
	}
}
