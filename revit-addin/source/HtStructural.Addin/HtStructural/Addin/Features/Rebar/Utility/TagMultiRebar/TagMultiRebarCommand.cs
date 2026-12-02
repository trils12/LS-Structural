using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Utility.TagMultiRebar;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "TagMultiRebar", Text = "Tag Multi Rebar", Panel = "Rebar", Tooltip = "Tag Multi-Rebar Annotation cho thép sàn")]
public class TagMultiRebarCommand : IExternalCommand
{
	private static object pxoWjvwRNnNG1VJAFRpR;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			Document document = activeUIDocument.Document;
			if (document.ActiveView.ViewType == ViewType.FloorPlan || document.ActiveView.ViewType == ViewType.EngineeringPlan || document.ActiveView.ViewType == ViewType.CeilingPlan)
			{
				TagMultiRebarWindow tagMultiRebarWindow2 = new TagMultiRebarWindow(activeUIDocument);
				new WindowInteropHelper(tagMultiRebarWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
				tagMultiRebarWindow2.ShowDialog();
				return Result.Succeeded;
			}
			TaskDialog.Show("Loi", "Vui long mo mat bang de su dung tool.");
			return Result.Failed;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool zcdLSAwRcxIEHlvePF2a()
	{
		return pxoWjvwRNnNG1VJAFRpR == null;
	}
}
