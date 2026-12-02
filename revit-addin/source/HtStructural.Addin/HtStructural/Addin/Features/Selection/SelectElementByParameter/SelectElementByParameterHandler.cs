using System;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Selection.SelectElementByParameter;

public class SelectElementByParameterHandler : IExternalEventHandler
{
	private Action<UIApplication> LbEcxdu76O;

	private static object PyXLNVhWDkfpt3Cee5qO;

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			LbEcxdu76O?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
		finally
		{
			LbEcxdu76O = null;
		}
	}

	public string GetName()
	{
		return "SelectElementByParameterHandler";
	}

	public void r0hc9YA4m0(Action<UIApplication> action_1)
	{
		LbEcxdu76O = action_1;
	}

	internal static bool k53sJ8hWbTWlXNuQMyoZ()
	{
		return PyXLNVhWDkfpt3Cee5qO == null;
	}
}
