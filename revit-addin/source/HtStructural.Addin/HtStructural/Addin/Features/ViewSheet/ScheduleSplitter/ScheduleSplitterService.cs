using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.ScheduleSplitter;

using Parameter = Autodesk.Revit.DB.Parameter;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class ScheduleSplitterService
{
	private readonly Document I3MLeNNcjO7;

	internal static object aBLaMhw2L8BKwIcUSuf7;

	public ScheduleSplitterService(Document document_1)
	{
		I3MLeNNcjO7 = document_1;
	}

	public void qRgLe9AGN80(SplitScheduleViewModel splitScheduleViewModel_0, XYZ xyz_0, XYZ xyz_1)
	{
		List<SplitScheduleItem> list = splitScheduleViewModel_0.OdVLeXSpRIs().ToList();
		if (list.Count == 0)
		{
			return;
		}
		double num = Math.Abs(xyz_0.Y - xyz_1.Y);
		if (num > 0.1)
		{
			XYZ xYZ = new XYZ(Math.Min(xyz_0.X, xyz_1.X), Math.Max(xyz_0.Y, xyz_1.Y), 0.0);
			double num2 = Math.Abs(xyz_0.X - xyz_1.X);
			List<SplitScheduleSheetItem> list2 = splitScheduleViewModel_0.RGVLe0ta0Kp().ToList();
			if (list2.Count == 0)
			{
				return;
			}
			foreach (SplitScheduleSheetItem item in list2)
			{
				foreach (SplitScheduleItem SlLPP8XFdZf in list)
				{
					foreach (ScheduleSheetInstance item2 in (from ScheduleSheetInstance s in new FilteredElementCollector(I3MLeNNcjO7, item.Id).OfClass(typeof(ScheduleSheetInstance))
						where s.ScheduleId == SlLPP8XFdZf.Id
						select s).ToList())
					{
						I3MLeNNcjO7.Delete(item2.Id);
					}
				}
			}
			ViewSheet viewSheet = null;
			double num3 = xYZ.X;
			double y = xYZ.Y;
			int num4 = 1;
			int num5 = 0;
			viewSheet = I3MLeNNcjO7.GetElement(list2[0].Id) as ViewSheet;
			num5 = 1;
			if (viewSheet == null)
			{
				return;
			}
			string sheetNumber = viewSheet.SheetNumber;
			string name = viewSheet.Name;
			ElementId titleBlockTypeId = lK6Lem0iUCm(viewSheet);
			{
				foreach (SplitScheduleItem item3 in list)
				{
					if (!(I3MLeNNcjO7.GetElement(item3.Id) is ViewSchedule viewSchedule))
					{
						continue;
					}
					dynamic val = viewSchedule;
					dynamic scheduleHeightsOnSheet = val.GetScheduleHeightsOnSheet();
					double num6 = scheduleHeightsOnSheet.ColumnHeaderHeight + scheduleHeightsOnSheet.TitleHeight;
					IList<double> list3 = scheduleHeightsOnSheet.GetBodyRowHeights();
					List<double> list4 = new List<double>();
					double num7 = num6;
					double num8 = 1E-05;
					foreach (double item4 in list3)
					{
						if (num7 + item4 <= num + num8)
						{
							num7 += item4;
							continue;
						}
						list4.Add(num7);
						num7 = num6 + item4;
					}
					if (!(num7 <= num6))
					{
						list4.Add(num7);
					}
					List<double> list5 = list4.Take(list4.Count - 1).ToList();
					if (list5.Count > 0)
					{
						val.Split(list5);
					}
					int count = list4.Count;
					double num9 = EwRLexMvSTP(viewSchedule);
					double num10 = splitScheduleViewModel_0.ScheduleSpacing / 304.8;
					for (int num11 = 0; num11 < count; num11++)
					{
						if (num3 > xYZ.X + 0.01 && num3 + num9 > xYZ.X + num2)
						{
							if (splitScheduleViewModel_0.IsOptionA)
							{
								ViewSheet viewSheet2 = ViewSheet.Create(I3MLeNNcjO7, titleBlockTypeId);
								viewSheet2.Name = name;
								try
								{
									viewSheet2.SheetNumber = sheetNumber + "." + num4;
								}
								catch
								{
								}
								yo0LejHp6jD(viewSheet, viewSheet2);
								viewSheet = viewSheet2;
								num4++;
							}
							else if (splitScheduleViewModel_0.IsOptionB)
							{
								if (num5 >= list2.Count)
								{
									throw new Exception("Không đủ số lượng Sheet đã chọn để bố trí hết các Bảng thống kê. Vui lòng chọn thêm Sheet hoặc nới rộng vùng chữ nhật bố trí.");
								}
								viewSheet = I3MLeNNcjO7.GetElement(list2[num5].Id) as ViewSheet;
								num5++;
							}
							num3 = xYZ.X;
						}
						XYZ xYZ2 = new XYZ(num3, y, 0.0);
						MethodInfo method = typeof(ScheduleSheetInstance).GetMethod("Create", new Type[5]
						{
							typeof(Document),
							typeof(ElementId),
							typeof(ElementId),
							typeof(XYZ),
							typeof(int)
						});
						if (!(method != null))
						{
							ScheduleSheetInstance.Create(I3MLeNNcjO7, viewSheet.Id, viewSchedule.Id, xYZ2);
						}
						else
						{
							method.Invoke(null, new object[5] { I3MLeNNcjO7, viewSheet.Id, viewSchedule.Id, xYZ2, num11 });
						}
						num3 += num9 + num10;
					}
				}
				return;
			}
		}
		throw new Exception("Vùng bố trí quá nhỏ. Vui lòng chọn lại.");
	}

	private double EwRLexMvSTP(ViewSchedule viewSchedule_0)
	{
		TableSectionData sectionData = viewSchedule_0.GetTableData().GetSectionData(SectionType.Body);
		double num = 0.0;
		if (sectionData != null)
		{
			for (int i = 0; i < sectionData.NumberOfColumns; i++)
			{
				num += sectionData.GetColumnWidth(i);
			}
		}
		return num;
	}

	private ElementId lK6Lem0iUCm(ViewSheet viewSheet_0)
	{
		Element? element = new FilteredElementCollector(I3MLeNNcjO7, viewSheet_0.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilyInstance)).FirstOrDefault();
		object obj;
		if (element != null)
		{
			obj = element.GetTypeId();
			if (obj != null)
			{
				goto IL_0048;
			}
		}
		else
		{
			obj = null;
		}
		obj = ElementId.InvalidElementId;
		goto IL_0048;
		IL_0048:
		return (ElementId)obj;
	}

	private void yo0LejHp6jD(ViewSheet viewSheet_0, ViewSheet viewSheet_1)
	{
		foreach (Parameter parameter3 in viewSheet_0.Parameters)
		{
			if (parameter3.IsReadOnly || !(parameter3.Definition.Name != "Sheet Number") || !(parameter3.Definition.Name != "Sheet Name"))
			{
				continue;
			}
			Parameter parameter2 = ((Element)viewSheet_1).get_Parameter(parameter3.Definition);
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				switch (parameter3.StorageType)
				{
				case StorageType.ElementId:
					parameter2.Set(parameter3.AsElementId());
					break;
				case StorageType.Double:
					parameter2.Set(parameter3.AsDouble());
					break;
				case StorageType.String:
					parameter2.Set(parameter3.AsString());
					break;
				case StorageType.Integer:
					parameter2.Set(parameter3.AsInteger());
					break;
				}
			}
		}
	}

	internal static bool RiLdWBw2CHuIMtZ0AEJh()
	{
		return aBLaMhw2L8BKwIcUSuf7 == null;
	}
}
