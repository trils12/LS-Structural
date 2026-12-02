using System;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Annotation.Dimension.Offset;

public class DimOffsetHandler : IExternalEventHandler
{
	private Action<UIApplication> gNZN4HRB2w;

	internal static object fQVbnrhWeXomOMY6LSSl;

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			gNZN4HRB2w?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
		finally
		{
			gNZN4HRB2w = null;
		}
	}

	public string GetName()
	{
		return "DimOffsetHandler";
	}

	public void L0jNE9WfLY(Action<UIApplication> action_1)
	{
		gNZN4HRB2w = action_1;
	}

	internal static bool nrYyoChWlY5w0hEZQ4jN()
	{
		return fQVbnrhWeXomOMY6LSSl == null;
	}
}
