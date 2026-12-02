using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Numbering.RanhDat;

public class RanhDatExternalEventHandler : IExternalEventHandler
{
	private Action<UIApplication> oJbUG4EEbbs;

	private static object fBM3fhwvnakeHyBboO6Q;

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			oJbUG4EEbbs?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi", "Co loi khi thuc thi qua ExternalEvent: " + ex.Message);
		}
		finally
		{
			oJbUG4EEbbs = null;
		}
	}

	public string GetName()
	{
		return "RanhDatExternalEventHandler";
	}

	public void NBYUGE8Qy2H(Action<UIApplication> action_1)
	{
		oJbUG4EEbbs = action_1;
	}

	internal static bool Vc0vpFwvsnCYYFU5K3rV()
	{
		return fBM3fhwvnakeHyBboO6Q == null;
	}
}
