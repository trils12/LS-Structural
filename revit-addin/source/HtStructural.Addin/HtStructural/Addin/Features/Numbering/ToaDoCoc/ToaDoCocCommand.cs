using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Numbering.ToaDoCoc;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "Tọa Độ\nCọc", Text = "Tọa Độ Cọc", Tooltip = "Gán tọa độ X, Y, Z, đỉnh và mũi cọc vào các tham số của cọc. Hỗ trợ tự động cập nhật khi di chuyển cọc.")]
public class ToaDoCocCommand : IExternalCommand
{
	internal static object JHB4SbwviXQBDV4jNfgy;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		try
		{
			IList<Reference> list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new PileCoordinateSelectionFilter(), "Quet chon cac cọc de gan toa do (Nhan ESC de huy)");
			if (list.Count != 0)
			{
				List<Element> list2 = new List<Element>();
				foreach (Reference item in list)
				{
					Element element = document.GetElement(item);
					if (element != null)
					{
						list2.Add(element);
					}
				}
				if (list2.Count != 0)
				{
					using (Transaction transaction = new Transaction(document, "HT Create Pile Shared Parameters"))
					{
						transaction.Start();
						List<BuiltInCategory> ienumerable_ = new List<BuiltInCategory>
						{
							BuiltInCategory.OST_StructuralFoundation,
							BuiltInCategory.OST_StructuralColumns
						};
						SharedParameterHelper.stMntVMF4T7(document, "HT_Pile_X", ienumerable_, SpecTypeId.String.Text);
						SharedParameterHelper.stMntVMF4T7(document, "HT_Pile_Y", ienumerable_, SpecTypeId.String.Text);
						SharedParameterHelper.stMntVMF4T7(document, "HT_Pile_Z", ienumerable_, SpecTypeId.String.Text);
						SharedParameterHelper.stMntVMF4T7(document, "HT_Pile_Z_Top", ienumerable_, SpecTypeId.String.Text);
						SharedParameterHelper.stMntVMF4T7(document, "HT_Pile_Z_Bottom", ienumerable_, SpecTypeId.String.Text);
						transaction.Commit();
					}
					PileCoordinateViewModel pileCoordinateViewModel = new PileCoordinateViewModel(document, list2);
					if (new PileCoordinateWindow(pileCoordinateViewModel).ShowDialog() == true)
					{
						using (Transaction transaction2 = new Transaction(document, "Gan Toa Do Coc"))
						{
							transaction2.Start();
							PileCoordinateSettings pileCoordinateSettings_ = PileCoordinateSettings.Load();
							foreach (PileCoordinatePreviewItem preview in pileCoordinateViewModel.Previews)
							{
								Element element2 = document.GetElement(preview.PileId);
								if (element2 != null)
								{
									XYZ xyz_ = new XYZ(preview.RelativeX, preview.RelativeY, preview.RelativeZ);
									PileCoordinateUpdater.ANiUhUoJjQZ(element2, xyz_, preview.RelativeTopZ, preview.RelativeBottomZ, pileCoordinateSettings_);
								}
							}
							transaction2.Commit();
						}
						if (PileCoordinateSettings.Load().AutoUpdate)
						{
							PileCoordinateUpdater.PUgUhs4h9He(document);
						}
						else
						{
							PileCoordinateUpdater.lmqUhHO7E45(document);
						}
						TaskDialog.Show("Hoan tat", $"Da gan toa do thanh cong cho {pileCoordinateViewModel.Previews.Count} coc.");
					}
					return Result.Succeeded;
				}
				return Result.Cancelled;
			}
			return Result.Cancelled;
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Loi", "Co loi xay ra: " + ex2.Message);
			return Result.Failed;
		}
	}

	internal static bool x9uYpywve1gFt9gXbHoA()
	{
		return JHB4SbwviXQBDV4jNfgy == null;
	}
}
