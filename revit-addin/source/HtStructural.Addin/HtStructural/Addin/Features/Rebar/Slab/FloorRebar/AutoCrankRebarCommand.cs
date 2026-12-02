using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

[Transaction(TransactionMode.Manual)]
public class AutoCrankRebarCommand : IExternalCommand
{
	private static object BIWKKeQiGoB3CRnRYv9c;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		Document vuARo2O7gxY = activeUIDocument.Document;
		try
		{
			IList<Reference> list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new CrankRebarSelectionFilter(), "Chọn các thanh thép cần Nhấn hạ cote (nhấn ESC để thoát)");
			if (list.Count != 0)
			{
				IList<Reference> list2 = activeUIDocument.Selection.PickObjects(ObjectType.Element, new CrankHostSelectionFilter(), "Chọn Sàn và Dầm tại khu vực hạ cote (nhấn ESC để thoát)");
				if (list2.Count != 0)
				{
					List<Element> list_ = list2.Select((Reference r) => vuARo2O7gxY.GetElement(r)).ToList();
					using (Transaction transaction = new Transaction(vuARo2O7gxY, "Nhấn Thép Tự Động"))
					{
						transaction.Start();
						int num = 0;
						List<string> list3 = new List<string>();
						foreach (Reference item in list)
						{
							if (!(vuARo2O7gxY.GetElement(item) is Autodesk.Revit.DB.Structure.Rebar object_))
							{
								continue;
							}
							Tuple<bool, string> tuple = AutoCrankRebarHelper.ExlidMOqZoK(vuARo2O7gxY, activeUIDocument.ActiveView, object_, list_);
							if (!tuple.Item1)
							{
								if (!list3.Contains(tuple.Item2))
								{
									list3.Add(tuple.Item2);
								}
							}
							else
							{
								num++;
							}
						}
						if (num > 0)
						{
							transaction.Commit();
							TaskDialog.Show("Thành công", $"Đã bẻ nhấn thành công {num} thanh thép.");
						}
						else
						{
							transaction.RollBack();
							TaskDialog.Show("Thông báo", "Không có thanh thép nào thỏa mãn.\nLỗi:\n" + string.Join("\n", list3));
						}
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
			TaskDialog.Show("Lỗi", "Có lỗi xảy ra: " + ex2.Message);
			return Result.Failed;
		}
	}

	internal static bool wv6LCAQihiC19a2pGlrs()
	{
		return BIWKKeQiGoB3CRnRYv9c == null;
	}
}
