using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Management.FolderManager;

public class FolderManagerHandler : IExternalEventHandler
{
	private Action<UIApplication> V2SLxdnG2SF;

	internal static object k69OAXwffcTMhhIGAQHq;

	public void s5uLxYIsEp5(Action<UIApplication> action_1)
	{
		V2SLxdnG2SF = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			V2SLxdnG2SF?.Invoke(uiapplication_0);
		}
		catch (Exception)
		{
		}
		finally
		{
			V2SLxdnG2SF = null;
		}
	}

	public string GetName()
	{
		return "FolderManagerHandler";
	}

	internal static bool A32tF7wfI6yf8PxZ7tVs()
	{
		return k69OAXwffcTMhhIGAQHq == null;
	}
}
