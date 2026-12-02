using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.Beam.FromCad;

using Floor = Autodesk.Revit.DB.Floor;

[Transaction(TransactionMode.Manual)]
public class AlignFloorsToBeamsCommand : IExternalCommand
{
	private class zLX4S6ZzbKXp8VITB4KK : ISelectionFilter
	{
		private static object vKc9OYXFdJ3dR2l1nOhY;

		public bool AllowElement(Element element_0)
		{
			return element_0 is Floor;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool yKvy00XFpxLkVRj98dHQ()
		{
			return vKc9OYXFdJ3dR2l1nOhY == null;
		}
	}

	private class CnMbqpZzvq5o7QycG6O5 : ISelectionFilter
	{
		private static object ndQdkWXFzfCmJ4e25DTr;

		public bool AllowElement(Element element_0)
		{
			return element_0 is Floor;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return true;
		}

		internal static bool iupvOnXYVhhOgu3ukSnK()
		{
			return ndQdkWXFzfCmJ4e25DTr == null;
		}
	}

	private static object t0IxbOwD9ydHlHiiGkuI;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		Document thEZzGpKdsU = activeUIDocument.Document;
		try
		{
			AlignFloorToBeamWindow alignFloorToBeamWindow = new AlignFloorToBeamWindow();
			if (alignFloorToBeamWindow.ShowDialog() != true)
			{
				return Result.Cancelled;
			}
			double double_ = alignFloorToBeamWindow.Tolerance / 304.8;
			if (alignFloorToBeamWindow.IsAutoMode)
			{
				IList<Reference> source;
				try
				{
					SelectionPromptBanner.Show("CHỌN SÀN", "Chọn các sàn cần căn chỉnh", "Nhấn ESC hoặc Finish để hoàn tất");
					source = activeUIDocument.Selection.PickObjects(ObjectType.Element, new zLX4S6ZzbKXp8VITB4KK(), "Select Floors to align");
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
				List<Floor> list = (from r in source
					select thEZzGpKdsU.GetElement(r) as Floor into f
					where f != null
					select f).ToList();
				if (!list.Any())
				{
					return Result.Cancelled;
				}
				List<FamilyInstance> list2 = new FilteredElementCollector(thEZzGpKdsU, thEZzGpKdsU.ActiveView.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>()
					.ToList();
				if (list2.Any())
				{
					int num = 0;
					using Transaction transaction = new Transaction(thEZzGpKdsU, "Align Floors to Beams");
					transaction.Start();
					foreach (Floor item in list)
					{
						if (FloorBeamAlignHelper.Fb7nAFykS91(thEZzGpKdsU, item, list2, double_))
						{
							num++;
						}
					}
					if (num <= 0)
					{
						transaction.RollBack();
						TaskDialog.Show(Strings.Common_Dialog_Notice, "No edges needed alignment or alignment failed for selected floors.");
						return Result.Cancelled;
					}
					transaction.Commit();
					TaskDialog.Show("Success", $"Aligned {num} floor(s) to beams successfully.");
					return Result.Succeeded;
				}
				TaskDialog.Show(Strings.Common_Dialog_Notice, "No beams found in the active view.");
				return Result.Cancelled;
			}
			while (true)
			{
				try
				{
					Reference reference;
					try
					{
						SelectionPromptBanner.Show("CHỌN CẠNH SÀN", "Chọn cạnh sàn cần chỉnh (Ấn ESC để dừng)", "Nhấn ESC để dừng");
						reference = activeUIDocument.Selection.PickObject(ObjectType.Edge, new CnMbqpZzvq5o7QycG6O5(), "Select a Floor Edge to align (Esc to finish)");
					}
					finally
					{
						SelectionPromptBanner.kgo9bEPQU1();
					}
					if (!(thEZzGpKdsU.GetElement(reference) is Floor element_))
					{
						continue;
					}
					Reference reference2;
					try
					{
						SelectionPromptBanner.Show("CHỌN MẶT BÊN DẦM", "Chọn mặt bên dầm để căn chỉnh đến", "Nhấn ESC để hủy");
						reference2 = activeUIDocument.Selection.PickObject(ObjectType.Face, "Select a Beam Face to align to");
					}
					finally
					{
						SelectionPromptBanner.kgo9bEPQU1();
					}
					if (thEZzGpKdsU.GetElement(reference2).GetGeometryObjectFromReference(reference2) is PlanarFace planarFace_)
					{
						using Transaction transaction2 = new Transaction(thEZzGpKdsU, "Align Floor Edge");
						transaction2.Start();
						if (!FloorBeamAlignHelper.fVonAYgcoJ5(thEZzGpKdsU, element_, reference, planarFace_, double_))
						{
							transaction2.RollBack();
							TaskDialog.Show("Warning", "Could not align this edge. Check if it is parallel or close enough.");
						}
						else
						{
							transaction2.Commit();
						}
					}
					else
					{
						TaskDialog.Show("Error", "Selected object is not a planar face.");
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					break;
				}
			}
			return Result.Succeeded;
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			return Result.Cancelled;
		}
		catch (Exception ex3)
		{
			string_0 = ex3.Message;
			return Result.Failed;
		}
	}

	internal static bool euE31kwDxyuQTLfCpZxR()
	{
		return t0IxbOwD9ydHlHiiGkuI == null;
	}
}
