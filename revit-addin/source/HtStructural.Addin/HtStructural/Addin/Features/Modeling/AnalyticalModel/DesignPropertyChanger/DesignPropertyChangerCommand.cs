using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.DesignPropertyChanger;

[Transaction(TransactionMode.Manual)]
public class DesignPropertyChangerCommand : IExternalCommand
{
	private static DesignPropertyChangerWindow qS5mMpIlB0J;

	internal static object j0FSy06R4hsrQk30a6At;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				Document document = activeUIDocument.Document;
				ICollection<ElementId> elementIds = activeUIDocument.Selection.GetElementIds();
				List<Element> list = new List<Element>();
				if (elementIds != null && elementIds.Count > 0)
				{
					foreach (ElementId item in elementIds)
					{
						Element element = document.GetElement(item);
						if (element != null)
						{
							list.Add(element);
						}
					}
				}
				qS5mMpIlB0J = new DesignPropertyChangerWindow(new DesignPropertyChangerViewModel(activeUIDocument, list));
				new WindowInteropHelper(qS5mMpIlB0J).Owner = Process.GetCurrentProcess().MainWindowHandle;
				qS5mMpIlB0J.ShowDialog();
				return Result.Succeeded;
			}
			string_0 = "Khong tim thay UIDocument dang hoat dong.";
			return Result.Failed;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool nvyglv6RoVSuIULPp3Df()
	{
		return j0FSy06R4hsrQk30a6At == null;
	}
}
