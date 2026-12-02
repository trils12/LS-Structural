using System;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Selection.ColorManager;

public class ColorManagerHandler : IExternalEventHandler
{
	private Action<UIApplication> c37ceXWdS4;

	private static object tv1vI1hWP1MsKDdjs1bX;

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			c37ceXWdS4?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
		finally
		{
			c37ceXWdS4 = null;
		}
	}

	public string GetName()
	{
		return "ColorManagerHandler";
	}

	public void KRjciKTYAx(Action<UIApplication> action_1)
	{
		c37ceXWdS4 = action_1;
	}

	internal static bool Tph26yhWRwxYE6UcTVrG()
	{
		return tv1vI1hWP1MsKDdjs1bX == null;
	}
}
