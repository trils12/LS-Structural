using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.Longitudinal;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.CreatMcnDam;

[Transaction(TransactionMode.Manual)]
public class CreatMcnDamCommand : IExternalCommand
{
	private static object nXSE7uwhZJnLw1uHIyPD;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				return Result.Cancelled;
			}
			Document document = activeUIDocument.Document;
			if (!(document.ActiveView is ViewSection viewSection))
			{
				TaskDialog.Show(Strings.Common_Dialog_Error, "Vui long mo view Mat cat doc dam (Section View) truoc khi chay lenh nay.");
				return Result.Failed;
			}
			IList<Reference> list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new StructuralBeamSelectionFilter(), "Chon cac dam de tao Mat Cat Ngang");
			if (list == null || list.Count == 0)
			{
				return Result.Cancelled;
			}
			List<FamilyInstance> list2 = new List<FamilyInstance>();
			foreach (Reference item2 in list)
			{
				try
				{
					if (document.GetElement(item2) is FamilyInstance { IsValidObject: not false } familyInstance)
					{
						list2.Add(familyInstance);
					}
				}
				catch
				{
				}
			}
			if (list2.Count != 0)
			{
				if (viewSection.SketchPlane == null)
				{
					try
					{
						using Transaction transaction = new Transaction(document, "Set View Work Plane");
						transaction.Start();
						Plane plane = Plane.CreateByNormalAndOrigin(viewSection.ViewDirection.Normalize(), viewSection.Origin);
						SketchPlane sketchPlane = SketchPlane.Create(document, plane);
						viewSection.SketchPlane = sketchPlane;
						transaction.Commit();
					}
					catch (Exception)
					{
					}
				}
				List<XYZ> list3 = new List<XYZ>();
				try
				{
					while (true)
					{
						XYZ item = activeUIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections | ObjectSnapTypes.Centers | ObjectSnapTypes.Perpendicular, "Pick điểm trên mặt cắt dọc để tạo MCN (ESC để kết thúc)");
						list3.Add(item);
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
				}
				if (list3.Count != 0)
				{
					try
					{
						CreatMcnDamWindow creatMcnDamWindow = new CreatMcnDamWindow(new CreatMcnDamViewModel(activeUIDocument, list2, list3, viewSection));
						new WindowInteropHelper(creatMcnDamWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
						creatMcnDamWindow.ShowDialog();
					}
					catch (Exception ex3)
					{
						TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message));
						return Result.Failed;
					}
					return Result.Succeeded;
				}
				TaskDialog.Show(Strings.Common_Dialog_Error, "Chua pick diem nao. Vui long pick it nhat 1 diem.");
				return Result.Failed;
			}
			TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_NoBeamFound);
			return Result.Failed;
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			return Result.Cancelled;
		}
		catch (Exception ex5)
		{
			string_0 = ex5.Message;
			return Result.Failed;
		}
	}

	internal static bool o8Ns37whPfEqYyUVfoW0()
	{
		return nXSE7uwhZJnLw1uHIyPD == null;
	}
}
