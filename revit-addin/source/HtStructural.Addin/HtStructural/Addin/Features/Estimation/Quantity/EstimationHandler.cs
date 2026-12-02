using System;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public class EstimationHandler : IExternalEventHandler
{
	private Action<UIApplication> v2OcQDlyIp;

	private static object bG784hhWrpjs8RpAYcpw;

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			v2OcQDlyIp?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, "Lỗi khi thực thi: " + ex.Message);
		}
		finally
		{
			v2OcQDlyIp = null;
		}
	}

	public string GetName()
	{
		return "EstimationHandler";
	}

	public void rOvcwcfJN5(Action<UIApplication> action_1)
	{
		v2OcQDlyIp = action_1;
	}

	internal static bool DHXOhRhWX0MMNXXHcIxJ()
	{
		return bG784hhWrpjs8RpAYcpw == null;
	}
}
