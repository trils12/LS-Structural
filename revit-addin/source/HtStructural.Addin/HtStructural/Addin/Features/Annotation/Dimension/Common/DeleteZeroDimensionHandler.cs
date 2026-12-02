using System;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Annotation.Dimension.Common;

public class DeleteZeroDimensionHandler : IExternalEventHandler
{
	private Action<UIApplication> nScNgqU5Jb;

	internal static object SAQIKyhWLjAbIgShXW4C;

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			nScNgqU5Jb?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
		finally
		{
			nScNgqU5Jb = null;
		}
	}

	public string GetName()
	{
		return "DeleteZeroDimensionHandler";
	}

	public void aTVNqlnHqT(Action<UIApplication> action_1)
	{
		nScNgqU5Jb = action_1;
	}

	internal static bool CS5pVRhWCvaRhmOgSnYL()
	{
		return SAQIKyhWLjAbIgShXW4C == null;
	}
}
