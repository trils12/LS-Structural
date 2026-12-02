using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.Beam.ReassignLevel;

using Floor = Autodesk.Revit.DB.Floor;

[Transaction(TransactionMode.Manual)]
public class ReassignLevelCommand : IExternalCommand
{
	private class zujLPvZkK9MQSiKeap6e : ISelectionFilter
	{
		internal static object bKR8jGXafHWgt2D1Ko70;

		public bool AllowElement(Element element_0)
		{
			if (!(element_0 is FamilyInstance familyInstance) || familyInstance.Category.Id.bqynAg4Pog4() != -2001320)
			{
				if (element_0 is Floor)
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

		internal static bool vkXtcsXaIIqkEJbTsygj()
		{
			return bKR8jGXafHWgt2D1Ko70 == null;
		}
	}

	private static object OGTtrTwZnnFawn0nuD6t;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			Document YH7Zk4eGrhB = activeUIDocument.Document;
			try
			{
				IList<Reference> list;
				try
				{
					SelectionPromptBanner.Show("GÁN LẠI LEVEL", "Chọn các dầm và sàn cần gán lại Level", "Nhấn ESC hoặc Finish để hoàn tất");
					list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new zujLPvZkK9MQSiKeap6e(), "Chon Dam/San can gan lai Level");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					return Result.Cancelled;
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
				if (list == null || list.Count == 0)
				{
					return Result.Cancelled;
				}
				List<ElementId> list2 = new List<ElementId>();
				int num = 0;
				int num2 = 0;
				foreach (Reference item in list)
				{
					Element element = YH7Zk4eGrhB.GetElement(item);
					if (element == null)
					{
						continue;
					}
					list2.Add(element.Id);
					if (!(element is FamilyInstance familyInstance) || familyInstance.Category.Id.bqynAg4Pog4() != -2001320)
					{
						if (element is Floor)
						{
							num2++;
						}
					}
					else
					{
						num++;
					}
				}
				if (list2.Count == 0)
				{
					return Result.Cancelled;
				}
				List<Level> list3 = (from Level l in new FilteredElementCollector(YH7Zk4eGrhB).OfClass(typeof(Level))
					orderby l.Elevation
					select l).ToList();
				if (list3.Count != 0)
				{
					ReassignLevelWindow umSdwal6mCe1ZBwrPVe3 = new ReassignLevelWindow(list3.Select((Level l) => new LevelOptionItem
					{
						Name = l.Name,
						ElevationDisplay = u5qUTfV8sCY(YH7Zk4eGrhB, l.Elevation),
						LevelElement = l
					}).ToList(), num, num2);
					if (umSdwal6mCe1ZBwrPVe3.ShowDialog() == true && umSdwal6mCe1ZBwrPVe3.SelectedLevel != null)
					{
						LevelReassigner.ho9TDZJGS2FSZtpBoAKl ho9TDZJGS2FSZtpBoAKl = LevelReassigner.Dxbl6MAwyKp(YH7Zk4eGrhB, list2, umSdwal6mCe1ZBwrPVe3.SelectedLevel);
						string text = "Hoàn thành gán lại Level '" + umSdwal6mCe1ZBwrPVe3.SelectedLevel.Name + "':\n";
						if (ho9TDZJGS2FSZtpBoAKl.BeamSuccessCount > 0)
						{
							text += $"  • Dầm: {ho9TDZJGS2FSZtpBoAKl.BeamSuccessCount} thành công\n";
						}
						if (ho9TDZJGS2FSZtpBoAKl.FloorSuccessCount > 0)
						{
							text += $"  • Sàn: {ho9TDZJGS2FSZtpBoAKl.FloorSuccessCount} thành công\n";
						}
						if (ho9TDZJGS2FSZtpBoAKl.FailCount > 0)
						{
							text += $"  • Thất bại: {ho9TDZJGS2FSZtpBoAKl.FailCount}\n";
						}
						if (ho9TDZJGS2FSZtpBoAKl.Errors.Count > 0)
						{
							text += "\nChi tiết lỗi:\n";
							foreach (string item2 in ho9TDZJGS2FSZtpBoAKl.Errors.Take(5))
							{
								text = text + "  - " + item2 + "\n";
							}
							if (ho9TDZJGS2FSZtpBoAKl.Errors.Count > 5)
							{
								text += $"  ... và {ho9TDZJGS2FSZtpBoAKl.Errors.Count - 5} lỗi khác";
							}
						}
						TaskDialog.Show("Gán Level", text);
						return Result.Succeeded;
					}
					return Result.Cancelled;
				}
				TaskDialog.Show(Strings.Common_Dialog_Notice, "Khong tim thay Level nao trong mo hinh.");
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
		return Result.Cancelled;
	}

	private static string u5qUTfV8sCY(object object_1, double double_0)
	{
		double value = UnitUtils.ConvertFromInternalUnits(double_0, UnitTypeId.Millimeters);
		return $"({value:F0} mm)";
	}

	internal static bool dCMVLFwZsQMb8rOJRCfS()
	{
		return OGTtrTwZnnFawn0nuD6t == null;
	}
}
