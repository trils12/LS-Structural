using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongBang;

[Transaction(TransactionMode.Manual)]
public class AutoDimMongBangCommand : IExternalCommand
{
	public class l0tL4JR0dRPkse64mvBi : ISelectionFilter
	{
		internal static object FHvdH52czSD0Z38bCv3y;

		public bool AllowElement(Element element_0)
		{
			if (element_0 is FamilyInstance { Category: not null } familyInstance)
			{
				int num = familyInstance.Category.Id.bqynAg4Pog4();
				if (num == -2001300 || num == -2001320)
				{
					return true;
				}
			}
			if (element_0 is Floor)
			{
				return true;
			}
			if (!(element_0 is Viewport))
			{
				return false;
			}
			return true;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool j9W8Kv2TVXGJnANdnwOY()
		{
			return FHvdH52czSD0Z38bCv3y == null;
		}
	}

	private static object OvieMCQnt8xDQmqZJfqA;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			Document document = activeUIDocument.Document;
			ICollection<ElementId> elementIds = activeUIDocument.Selection.GetElementIds();
			View activeView = document.ActiveView;
			bool flag = activeView is ViewSection && (activeView.ViewType == ViewType.Section || activeView.ViewType == ViewType.Detail || activeView.ViewType == ViewType.Elevation);
			if (elementIds.Count == 0 && !flag)
			{
				try
				{
					IList<Reference> list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new l0tL4JR0dRPkse64mvBi(), "Chọn Section Views (thể hiện Móng Băng) hoặc cấu kiện Móng Băng để Auto Dimension");
					if (list.Count > 0)
					{
						elementIds = list.Select((Reference r) => r.ElementId).ToList();
						activeUIDocument.Selection.SetElementIds(elementIds);
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
				}
			}
			AutoDimMongBangWindow autoDimMongBangWindow2 = new AutoDimMongBangWindow(new AutoDimMongBangViewModel(activeUIDocument));
			new WindowInteropHelper(autoDimMongBangWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
			autoDimMongBangWindow2.Show();
			return Result.Succeeded;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	internal static bool ckjWCJQnzVHo1A473LwA()
	{
		return OvieMCQnt8xDQmqZJfqA == null;
	}
}
