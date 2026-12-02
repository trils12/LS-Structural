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
using HtStructural.Addin.Features.Annotation.Dimension.Beam;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoMcnDam;

[Transaction(TransactionMode.Manual)]
public class AutoMcnDamCommand : IExternalCommand
{
	public class TIM73gPx1kC4BEIGs2PM : ISelectionFilter
	{
		internal static object Euoodn0CupNBiX1x6uNP;

		public bool AllowElement(Element element_0)
		{
			if (!(element_0 is FamilyInstance { Category: not null } familyInstance) || familyInstance.Category.Id.bqynAg4Pog4() != -2001320)
			{
				if (!(element_0 is Viewport))
				{
					return false;
				}
				return true;
			}
			return true;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool DeiMCg0C10BfIx6xaSoV()
		{
			return Euoodn0CupNBiX1x6uNP == null;
		}
	}

	private static object aFJPebwQHvhbZO9Kjs5L;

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
					IList<Reference> list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new TIM73gPx1kC4BEIGs2PM(), "Select Structural Beams or Viewports to Auto Dimension and Tag Section");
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
			AutoMcnDamWindow autoMcnDamWindow = new AutoMcnDamWindow(new AutoMcnDamViewModel(activeUIDocument));
			new WindowInteropHelper(autoMcnDamWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
			autoMcnDamWindow.Show();
			return Result.Succeeded;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	internal static bool PjU4xdwQUj24Fy58StuM()
	{
		return aFJPebwQHvhbZO9Kjs5L == null;
	}
}
