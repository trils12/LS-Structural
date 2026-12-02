using System;
using System.IO;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Management.FamilyBrowser;

public class LoadFamilyHandler : IExternalEventHandler
{
	private string wDZLBfgpY2B;

	private static object Dl81bEwS563Wn8pq7FH7;

	public void EC1LB2IHj0f(string string_1)
	{
		wDZLBfgpY2B = string_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (string.IsNullOrEmpty(wDZLBfgpY2B))
		{
			return;
		}
		Document document = uiapplication_0.ActiveUIDocument.Document;
		try
		{
			using (Transaction transaction = new Transaction(document, "Load Family"))
			{
				transaction.Start();
				document.LoadFamily(wDZLBfgpY2B, out var _);
				transaction.Commit();
			}
			TaskDialog.Show(Strings.Common_Dialog_Completed, string.Format(Strings.Common_Msg_LoadedFamily, Path.GetFileNameWithoutExtension(wDZLBfgpY2B)));
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	public string GetName()
	{
		return "Load Family Event Handler";
	}

	internal static bool v7KJQnwSuc7WKacekfM7()
	{
		return Dl81bEwS563Wn8pq7FH7 == null;
	}
}
