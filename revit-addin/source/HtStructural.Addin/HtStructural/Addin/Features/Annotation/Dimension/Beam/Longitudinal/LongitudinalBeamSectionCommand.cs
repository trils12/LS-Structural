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
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.Longitudinal;

[Transaction(TransactionMode.Manual)]
public class LongitudinalBeamSectionCommand : IExternalCommand
{
	internal static object x0xS9XwG5F0FaBruveTd;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				Document document = activeUIDocument.Document;
				List<FamilyInstance> list = new List<FamilyInstance>();
				long num = -2001320L;
				ICollection<ElementId> elementIds = activeUIDocument.Selection.GetElementIds();
				if (elementIds != null && elementIds.Count > 0)
				{
					foreach (ElementId item in elementIds)
					{
						try
						{
							if (document.GetElement(item) is FamilyInstance { IsValidObject: not false, Category: not null } familyInstance && familyInstance.Category.Id.bqynAg4Pog4() == num)
							{
								list.Add(familyInstance);
							}
						}
						catch
						{
						}
					}
				}
				if (list.Count == 0)
				{
					IList<Reference> list2 = null;
					try
					{
						SelectionPromptBanner.Show("CHỌN DẦM TẠO MẶT CẮT", "Quét chọn các dầm cần tạo Mặt Cắt Dọc (MCD) / Mặt Cắt Ngang (MCN), sau đó nhấn Finish trên thanh Options Bar.", "Nhấn Finish để hoàn tất chọn | ESC để hủy");
						list2 = activeUIDocument.Selection.PickObjects(ObjectType.Element, new StructuralBeamSelectionFilter(), "Chọn các dầm để tạo Mặt Cắt Dọc");
					}
					finally
					{
						SelectionPromptBanner.kgo9bEPQU1();
					}
					if (list2 == null || list2.Count == 0)
					{
						return Result.Cancelled;
					}
					foreach (Reference item2 in list2)
					{
						try
						{
							if (document.GetElement(item2) is FamilyInstance { IsValidObject: not false } familyInstance2)
							{
								list.Add(familyInstance2);
							}
						}
						catch
						{
						}
					}
				}
				if (list.Count == 0)
				{
					TaskDialog.Show("Error", Strings.Common_Msg_NoBeamFound);
					return Result.Failed;
				}
				try
				{
					LongitudinalBeamSectionWindow longitudinalBeamSectionWindow = new LongitudinalBeamSectionWindow(new LongitudinalBeamSectionViewModel(activeUIDocument, list));
					new WindowInteropHelper(longitudinalBeamSectionWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
					longitudinalBeamSectionWindow.Show();
				}
				catch (Exception ex)
				{
					TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
					return Result.Failed;
				}
				return Result.Succeeded;
			}
			return Result.Cancelled;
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

	internal static bool DyUrwmwGu5Rba0ArCV6L()
	{
		return x0xS9XwG5F0FaBruveTd == null;
	}
}
