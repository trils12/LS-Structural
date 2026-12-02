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

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDam;

[Transaction(TransactionMode.Manual)]
public class AutoDimRebarCommand : IExternalCommand
{
	public class vVHFOjPjWEaRxMZgojJK : ISelectionFilter
	{
		internal static object KwKeYF0iKWBI92KPmUCC;

		public bool AllowElement(Element element_0)
		{
			if (!(element_0 is FamilyInstance { Category: not null } familyInstance) || familyInstance.Category.Id.bqynAg4Pog4() != -2001320)
			{
				if (element_0 is Viewport)
				{
					return true;
				}
				return false;
			}
			return true;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool eRBD390iEJkndxpFDr3d()
		{
			return KwKeYF0iKWBI92KPmUCC == null;
		}
	}

	private static object cWLsclwQRMqtCZfattUH;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			_ = activeUIDocument.Document;
			ICollection<ElementId> elementIds = activeUIDocument.Selection.GetElementIds();
			if (elementIds.Count == 0)
			{
				try
				{
					IList<Reference> list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new vVHFOjPjWEaRxMZgojJK(), "Select Structural Beams or Viewports to Auto Dimension");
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
			AutoDimRebarWindow autoDimRebarWindow = new AutoDimRebarWindow(new AutoDimRebarViewModel(activeUIDocument));
			new WindowInteropHelper(autoDimRebarWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
			autoDimRebarWindow.Show();
			return Result.Succeeded;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	internal static bool T7ZRT6wQJFQh3W4TU11p()
	{
		return cWLsclwQRMqtCZfattUH == null;
	}
}
