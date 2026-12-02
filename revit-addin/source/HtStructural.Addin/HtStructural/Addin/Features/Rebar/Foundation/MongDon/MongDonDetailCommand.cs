using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongDon;

[Transaction(TransactionMode.Manual)]
public class MongDonDetailCommand : IExternalCommand
{
	public class nW0cNbZpyHUDekHGBPxH : ISelectionFilter
	{
		private static object gUglFQXkBQZk9KDqhIGK;

		public bool AllowElement(Element element_0)
		{
			if (element_0.Category == null)
			{
				return false;
			}
			return element_0.Category.Id.Value == -2001300L;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool aUnMUsXkGNcxVk458CA2()
		{
			return gUglFQXkBQZk9KDqhIGK == null;
		}
	}

	internal static object JbO8SawPyCxXdbUvk5mb;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		try
		{
			if (LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
			{
				activeUIDocument.RefreshActiveView();
				ICollection<ElementId> elementIds = activeUIDocument.Selection.GetElementIds();
				List<Element> list = new List<Element>();
				if (elementIds.Count > 0)
				{
					foreach (ElementId item in elementIds)
					{
						Element element = document.GetElement(item);
						if (element != null && element.Category != null && element.Category.Id.Value == -2001300L)
						{
							list.Add(element);
						}
					}
					if (list.Count == 0)
					{
						TaskDialog.Show("Lỗi chọn đối tượng", "Các đối tượng bạn chọn không chứa Móng Đơn (Structural Foundation).");
						return Result.Cancelled;
					}
				}
				else
				{
					try
					{
						foreach (Reference item2 in activeUIDocument.Selection.PickObjects(ObjectType.Element, new nW0cNbZpyHUDekHGBPxH(), "Chọn các Móng Đơn"))
						{
							Element element2 = document.GetElement(item2);
							if (element2 != null)
							{
								list.Add(element2);
							}
						}
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
						return Result.Cancelled;
					}
				}
				if (list.Count != 0)
				{
					MongDonDetailViewModel mongDonDetailViewModel = new MongDonDetailViewModel(externalCommandData_0);
					mongDonDetailViewModel.AMHCaacRw2h(list);
					MongDonDetailWindow mongDonDetailWindow2 = new MongDonDetailWindow(mongDonDetailViewModel);
					WindowOwnerHelper.SetRevitOwner(mongDonDetailWindow2, application);
					mongDonDetailWindow2.ShowDialog();
					return Result.Succeeded;
				}
				return Result.Cancelled;
			}
			TaskDialog.Show("License", string_1);
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	internal static bool QtARPqwPShbWf0T5hETh()
	{
		return JbO8SawPyCxXdbUvk5mb == null;
	}
}
