using System;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public class AssignConstructionCodeHandler : IExternalEventHandler
{
	private Action<UIApplication> MTxNF98WGk;

	internal static object Ri5bK1hW93ibT16bPMlG;

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			MTxNF98WGk?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
		finally
		{
			MTxNF98WGk = null;
		}
	}

	public string GetName()
	{
		return "AssignConstructionCodeHandler";
	}

	public void zJPNAYebYB(Action<UIApplication> action_1)
	{
		MTxNF98WGk = action_1;
	}

	internal static bool RFDRJRhWxhPSU79B3J3W()
	{
		return Ri5bK1hW93ibT16bPMlG == null;
	}
}
