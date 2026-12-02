using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd.MultiMcd;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Text = "Dim Multi MCD", Tooltip = "Tự động tạo và dim nhiều mặt cắt dọc", Panel = "Dimension", Order = 13)]
public class MultiMcdDetailingCommand : IExternalCommand
{
	private static object SveFjDwwq97PlQwby8Df;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			List<ElementId> list = null;
			if (externalCommandData_0.Application.ActiveUIDocument.ActiveView is ViewSheet)
			{
				try
				{
					IList<Reference> list2 = externalCommandData_0.Application.ActiveUIDocument.Selection.PickObjects(ObjectType.Element, new MultiMcdSelectionFilter(), "QuÃƒÂ©t chÃ¡Â»Â\u008dn cÃƒÂ¡c Viewports MCD trÃƒÂªn bÃ¡ÂºÂ£n vÃ¡ÂºÂ½...");
					list = new List<ElementId>();
					Document document = externalCommandData_0.Application.ActiveUIDocument.Document;
					foreach (Reference item in list2)
					{
						if (document.GetElement(item.ElementId) is Viewport viewport)
						{
							list.Add(viewport.ViewId);
						}
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					return Result.Cancelled;
				}
			}
			MultiMcdDetailingHandler multiMcdDetailingHandler = new MultiMcdDetailingHandler();
			ExternalEvent externalEvent_ = ExternalEvent.Create(multiMcdDetailingHandler);
			new MultiMcdDetailingWindow(externalCommandData_0.Application, externalEvent_, multiMcdDetailingHandler, list).Show();
			return Result.Succeeded;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	internal static bool zLkKBdwwgwVf8XP2ifHZ()
	{
		return SveFjDwwq97PlQwby8Df == null;
	}
}
