using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "IsolateRebar", Text = "Ẩn Thép Khác", Tooltip = "Ẩn tất cả thép không thuộc cấu kiện được chọn trên view hiện tại", Panel = "Rebar", Order = 101)]
public class IsolateRebarCommand : IExternalCommand
{
	private static object R6CPOSwRHk5GrEOENpoM;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		View activeView = document.ActiveView;
		if (activeView == null)
		{
			string_0 = Strings.Common_Msg_NoViewOpen;
			return Result.Failed;
		}
		try
		{
			IList<Reference> list;
			try
			{
				ISelectionFilter selectionFilter = new DimensionSelectionFilter();
				list = activeUIDocument.Selection.PickObjects(ObjectType.Element, selectionFilter, Strings.Common_Msg_PleaseSelectAtLeastOne);
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			if (list == null || list.Count == 0)
			{
				return Result.Cancelled;
			}
			HashSet<ElementId> hashSet = new HashSet<ElementId>();
			List<string> list2 = new List<string>();
			foreach (Reference item in list)
			{
				Element element = document.GetElement(item);
				if (element != null)
				{
					hashSet.Add(element.Id);
					if (list2.Count < 3)
					{
						list2.Add(element.Name);
					}
				}
			}
			if (hashSet.Count != 0)
			{
				IList<Element> list3 = new FilteredElementCollector(document, activeView.Id).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().ToElements();
				List<ElementId> list4 = new List<ElementId>();
				int num = 0;
				foreach (Element item2 in list3)
				{
					if (item2 is Rebar rebar)
					{
						ElementId hostId = rebar.GetHostId();
						if (!hashSet.Contains(hostId))
						{
							list4.Add(rebar.Id);
							num++;
						}
					}
				}
				if (list4.Count <= 0)
				{
					TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoRebarToHide);
				}
				else
				{
					using (Transaction transaction = new Transaction(document, "Isolate Host Rebar"))
					{
						transaction.Start();
						activeView.HideElements(list4);
						transaction.Commit();
					}
					string text = string.Join(", ", list2);
					if (hashSet.Count > 3)
					{
						text += "...";
					}
					TaskDialog.Show(Strings.Common_Dialog_Result, string.Format(Strings.Common_Msg_HiddenRebar, num, hashSet.Count, text));
				}
				return Result.Succeeded;
			}
			string_0 = Strings.Common_Msg_NoMatchingElement;
			return Result.Failed;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	internal static bool ejdjrXwRUyRJbdLH72tN()
	{
		return R6CPOSwRHk5GrEOENpoM == null;
	}
}
