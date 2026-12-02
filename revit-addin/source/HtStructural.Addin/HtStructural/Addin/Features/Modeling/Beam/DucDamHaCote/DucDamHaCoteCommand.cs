using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.Beam.DucDamHaCote;

using Parameter = Autodesk.Revit.DB.Parameter;

[Transaction(TransactionMode.Manual)]
public class DucDamHaCoteCommand : IExternalCommand
{
	private static object eplx8MQQFDWfVWRM1eDd;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document Qj9JGrqxEC5 = activeUIDocument.Document;
		if (!(Qj9JGrqxEC5.ActiveView is ViewPlan))
		{
			TaskDialog.Show("Thong bao", "Vui long mo Mat bang (Floor Plan / Structural Plan) de thuc hien lenh duc dam ha cote WC.");
			return Result.Cancelled;
		}
		try
		{
			List<FamilyInstance> list = new List<FamilyInstance>();
			ICollection<ElementId> elementIds = activeUIDocument.Selection.GetElementIds();
			if (elementIds != null && elementIds.Count > 0)
			{
				list = (from id in elementIds
					select Qj9JGrqxEC5.GetElement(id) as FamilyInstance into b
					where b != null && b.Category != null && b.Category.Id.bqynAg4Pog4() == -2001320L
					select b).ToList();
			}
			if (list.Count == 0)
			{
				try
				{
					SelectionPromptBanner.Show("CHỌN DẦM WC", "Quét chọn các cây dầm cần đục hạ cốt khu WC (nhấn Finish trên Options Bar sau khi chọn)...");
					IList<Reference> list2 = activeUIDocument.Selection.PickObjects(ObjectType.Element, new WcBeamSelectionFilter(), "Quét chọn các cây dầm cần đục hạ cốt khu WC...");
					if (list2 != null && list2.Count > 0)
					{
						list = (from r in list2
							select Qj9JGrqxEC5.GetElement(r) as FamilyInstance into b
							where b != null
							select b).ToList();
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					return Result.Cancelled;
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
			}
			if (list.Count != 0)
			{
				string string_1 = "Tự động";
				FamilyInstance familyInstance = list[0];
				Level level = null;
				if (familyInstance.LevelId != null && familyInstance.LevelId != ElementId.InvalidElementId)
				{
					level = Qj9JGrqxEC5.GetElement(familyInstance.LevelId) as Level;
				}
				if (level == null)
				{
					Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM) ?? ((Element)familyInstance).get_Parameter(BuiltInParameter.LEVEL_PARAM);
					if (parameter != null && parameter.HasValue)
					{
						level = Qj9JGrqxEC5.GetElement(parameter.AsElementId()) as Level;
					}
				}
				if (level != null)
				{
					string_1 = level.Name;
				}
				DucDamHaCoteViewModel ducDamHaCoteViewModel2 = new DucDamHaCoteViewModel(list.Count, string_1);
				DucDamHaCoteWindow ducDamHaCoteWindow2 = new DucDamHaCoteWindow(ducDamHaCoteViewModel2);
				WindowOwnerHelper.SetRevitOwner(ducDamHaCoteWindow2, application);
				if (ducDamHaCoteWindow2.ShowDialog() != true || ducDamHaCoteViewModel2.SelectedAction == DucDamAction.None)
				{
					return Result.Cancelled;
				}
				if (ducDamHaCoteViewModel2.SelectedAction == DucDamAction.ExecuteCut)
				{
					int num = 0;
					int num2 = 0;
					List<string> list3 = new List<string>();
					DucDamHaCoteSettings f6yCoXlhYad1M5B8Pi9u_ = ducDamHaCoteViewModel2.LDhlw8r45F1();
					while (true)
					{
						XYZ xyz_;
						XYZ xyz_2;
						try
						{
							SelectionPromptBanner.Show("ĐỤC DẦM WC", "Pick điểm góc thứ 1 của vùng WC trên mặt bằng (nhấn ESC để dừng)...");
							xyz_ = activeUIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections, "Chọn điểm góc thứ 1 của vùng WC...");
							SelectionPromptBanner.Show("ĐỤC DẦM WC", "Pick điểm góc đối diện (đường chéo) của vùng WC...");
							xyz_2 = activeUIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections, "Chọn điểm góc đối diện của vùng WC...");
						}
						catch (Autodesk.Revit.Exceptions.OperationCanceledException)
						{
							break;
						}
						finally
						{
							SelectionPromptBanner.kgo9bEPQU1();
						}
						List<BeamCutCandidate> list4 = BeamDropCutService.POHlwJU5abm(Qj9JGrqxEC5, list, xyz_, xyz_2);
						if (list4.Count != 0)
						{
							BeamCutResult beamCutResult = BeamDropCutService.iH7lwbc1SEq(Qj9JGrqxEC5, list4, f6yCoXlhYad1M5B8Pi9u_);
							num2 += beamCutResult.TotalBeamsProcessed;
							num += beamCutResult.SuccessCount;
							if (beamCutResult.Errors.Count > 0)
							{
								list3.AddRange(beamCutResult.Errors);
							}
							TaskDialog taskDialog = new TaskDialog("Ket qua duc dam WC");
							taskDialog.MainInstruction = $"Da duc ha cote thanh cong {beamCutResult.SuccessCount}/{beamCutResult.TotalBeamsProcessed} doan dam!";
							if (beamCutResult.Errors.Count > 0)
							{
								taskDialog.MainContent = "Co mot so canh bao/loi:\n" + string.Join("\n", beamCutResult.Errors.Take(5));
							}
							taskDialog.CommonButtons = TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No;
							taskDialog.DefaultButton = TaskDialogResult.Yes;
							taskDialog.FooterText = "Nhan Yes de tiep tuc pick vung WC khac cho cac dam da chon, No de ket thuc lenh.";
							if (taskDialog.Show() != TaskDialogResult.Yes)
							{
								break;
							}
						}
						else
						{
							TaskDialog.Show("Thong bao", "Khong tim thay dam nao trong cac dam da chon giao cat voi vung WC vua pick. Vui long pick lai.");
						}
					}
					if (num2 > 0)
					{
						TaskDialog.Show("Hoan tat", $"Tong ket:\n- So doan dam da duc ha cote: {num}/{num2}");
					}
					return Result.Succeeded;
				}
				if (ducDamHaCoteViewModel2.SelectedAction != DucDamAction.RestoreBeams)
				{
					return Result.Succeeded;
				}
				int value = BeamDropCutService.SE5lwrHt70U(Qj9JGrqxEC5, list);
				TaskDialog.Show("Khoi phuc hoan tat", $"Da khoi phuc thanh cong! Da xoa {value} khoi void/opening duc tren {list.Count} dam da chon.");
				return Result.Succeeded;
			}
			TaskDialog.Show("Thong bao", "Chua co dam ket cau nao duoc chon de duc ha cote.");
			return Result.Cancelled;
		}
		catch (Exception ex3)
		{
			string_0 = ex3.Message;
			LogHelper.dJPnYzDI6v1("Loi trong DucDamHaCoteCommand: ", ex3);
			TaskDialog.Show("Loi", "Co loi xay ra: " + ex3.Message);
			return Result.Failed;
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
	}

	internal static bool XEARggQQYRu0y7mAC69A()
	{
		return eplx8MQQFDWfVWRM1eDd == null;
	}
}
