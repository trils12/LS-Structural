using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.ViewSectionMong;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "FoundationDetail", Text = "Chi Tiết Móng", Tooltip = "Tạo callout và section cho móng.", Panel = "Detail", Order = 40)]
[Transaction(TransactionMode.Manual)]
public class FoundationDetailCommand : IExternalCommand
{
	private class ee9x8tZdyV5Pg8OrBp5o : ISelectionFilter
	{
		internal static object CBA2AhXo6NlhPXq5D9Jc;

		public bool AllowElement(Element element_0)
		{
			if (element_0 == null)
			{
				return false;
			}
			return element_0.Category?.Id.bqynAg4Pog4() == -2001300;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool V44AECXorrFpIgyG6HOK()
		{
			return CBA2AhXo6NlhPXq5D9Jc == null;
		}
	}

	private static object fJxpnswPBsDo8YyMt9kn;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIDocument uIDocument = externalCommandData_0?.Application?.ActiveUIDocument;
				Document HO6Zd8kGvw9 = uIDocument?.Document;
				if (uIDocument != null && HO6Zd8kGvw9 != null)
				{
					List<Element> list = (from id in uIDocument.Selection.GetElementIds()
						select HO6Zd8kGvw9.GetElement(id)).Where((Element e) =>
					{
						if (e == null)
						{
							return false;
						}
						Category category = e.Category;
						return category != null && category.Id.bqynAg4Pog4() == -2001300;
					}).ToList();
					if (list.Count == 0)
					{
						try
						{
							list = (from r in uIDocument.Selection.PickObjects(ObjectType.Element, new ee9x8tZdyV5Pg8OrBp5o(), "Chọn các móng cần tạo chi tiết")
								select HO6Zd8kGvw9.GetElement(r.ElementId) into e
								where e != null
								select e).ToList();
						}
						catch (Autodesk.Revit.Exceptions.OperationCanceledException)
						{
							return Result.Cancelled;
						}
					}
					if (list.Count != 0)
					{
						FoundationDetailWindow foundationDetailWindow = new FoundationDetailWindow(uIDocument, list);
						foundationDetailWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
						foundationDetailWindow.Show();
						return Result.Succeeded;
					}
					return Result.Cancelled;
				}
				string_0 = Strings.Common_Msg_NoDocOpen;
				return Result.Cancelled;
			}
			catch (Exception ex2)
			{
				string_0 = ex2.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool MCfwQNwPGNbUkuQklioW()
	{
		return fJxpnswPBsDo8YyMt9kn == null;
	}
}
