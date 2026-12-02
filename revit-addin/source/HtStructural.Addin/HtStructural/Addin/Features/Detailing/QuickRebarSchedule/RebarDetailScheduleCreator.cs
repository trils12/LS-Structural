using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Detailing.QuickRebarSchedule;

using Parameter = Autodesk.Revit.DB.Parameter;

public class RebarDetailScheduleCreator
{
	private Document WplC3Rh6tFl;

	private QuickRebarScheduleViewModel h8LC3JxeFVd;

	internal static object wlGAAJwE3blVbmnH0pKG;

	public RebarDetailScheduleCreator(Document document_1, QuickRebarScheduleViewModel quickRebarScheduleViewModel_1)
	{
		WplC3Rh6tFl = document_1;
		h8LC3JxeFVd = quickRebarScheduleViewModel_1;
	}

	public ViewSchedule Xp7C3iA9QxB()
	{
		ElementId categoryId = new ElementId(BuiltInCategory.OST_Rebar);
		ViewSchedule viewSchedule = ViewSchedule.CreateSchedule(WplC3Rh6tFl, categoryId);
		string text = (string.IsNullOrWhiteSpace(h8LC3JxeFVd.DetailScheduleName) ? "HT.THONG KE THEP" : h8LC3JxeFVd.DetailScheduleName);
		HashSet<string> hashSet = new HashSet<string>(from ViewSchedule vs in new FilteredElementCollector(WplC3Rh6tFl).OfClass(typeof(ViewSchedule))
			select vs.Name, StringComparer.OrdinalIgnoreCase);
		string text2 = text;
		int num = 2;
		while (hashSet.Contains(text2))
		{
			text2 = $"{text} ({num++})";
		}
		viewSchedule.Name = text2;
		ScheduleDefinition definition = viewSchedule.Definition;
		ScheduleField scheduleField = QfFC39SehKZ(definition, BuiltInParameter.NUMBER_PARTITION_PARAM, "Phân Vùng (Partition)");
		scheduleField.IsHidden = true;
		ScheduleField item = EDdC3x7i2hn(definition, "HT_SoCK", "SỐ CK");
		ScheduleField scheduleField2 = QfFC39SehKZ(definition, BuiltInParameter.REBAR_NUMBER, "SỐ HIỆU");
		ScheduleField scheduleField3 = null;
		string value = h8LC3JxeFVd.SelectedBendingDetailField?.FieldName;
		if (!string.IsNullOrEmpty(value))
		{
			foreach (SchedulableField schedulableField in definition.GetSchedulableFields())
			{
				if (schedulableField.GetName(WplC3Rh6tFl).Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					scheduleField3 = definition.AddField(schedulableField);
					scheduleField3.ColumnHeading = "HÌNH DẠNG";
					break;
				}
			}
			if (scheduleField3 == null)
			{
				scheduleField3 = QfFC39SehKZ(definition, BuiltInParameter.REBAR_SHAPE_IMAGE, "HÌNH DẠNG");
			}
		}
		ScheduleField scheduleField4 = QfFC39SehKZ(definition, BuiltInParameter.REBAR_BAR_DIAMETER, "Ø\n(mm)");
		Q73C3Ne9uqr(scheduleField4);
		ScheduleField scheduleField5 = QfFC39SehKZ(definition, BuiltInParameter.REBAR_ELEM_QUANTITY_OF_BARS, "S.LƯỢNG");
		ScheduleField scheduleField6 = (h8LC3JxeFVd.UseSegmentSumLength ? EDdC3x7i2hn(definition, "HT_ChieuDai1ThanhSeg", "1 THANH\n(MM)") : QfFC39SehKZ(definition, BuiltInParameter.REBAR_ELEM_LENGTH, "1 THANH\n(MM)"));
		dOUC3jWPxBN(scheduleField6);
		ScheduleField scheduleField7 = EDdC3x7i2hn(definition, "HT_DaiTong", "DÀI TỔNG\n(M)");
		UKmC3cGMk1d(scheduleField7);
		ScheduleField scheduleField8 = EDdC3x7i2hn(definition, "HT_KhoiLuong1CK", "1 C.KIỆN\n(Kg)");
		ScheduleField scheduleField9 = EDdC3x7i2hn(definition, "HT_KhoiLuongTong", "TỔNG");
		fQxC3TGOnb2(scheduleField8);
		fQxC3TGOnb2(scheduleField9);
		foreach (ScheduleField item2 in new List<ScheduleField> { item, scheduleField2, scheduleField3, scheduleField4, scheduleField5, scheduleField6, scheduleField7, scheduleField8, scheduleField9 })
		{
			if (item2 != null)
			{
				item2.HorizontalAlignment = ScheduleHorizontalAlignment.Center;
				AehC3esPuAZ(item2);
			}
		}
		definition.IsItemized = false;
		ScheduleSortGroupField scheduleSortGroupField = new ScheduleSortGroupField(scheduleField.FieldId);
		scheduleSortGroupField.ShowHeader = true;
		scheduleSortGroupField.ShowFooter = false;
		scheduleSortGroupField.ShowBlankLine = true;
		definition.AddSortGroupField(scheduleSortGroupField);
		ScheduleSortGroupField sortGroupField = new ScheduleSortGroupField(scheduleField2.FieldId);
		definition.AddSortGroupField(sortGroupField);
		scheduleField5.DisplayType = ScheduleFieldDisplayType.Totals;
		scheduleField7.DisplayType = ScheduleFieldDisplayType.Totals;
		scheduleField8.DisplayType = ScheduleFieldDisplayType.Totals;
		scheduleField9.DisplayType = ScheduleFieldDisplayType.Totals;
		definition.ShowGrandTotal = true;
		definition.ShowGrandTotalTitle = true;
		if (!string.IsNullOrEmpty(h8LC3JxeFVd.ElementPrefix))
		{
			ScheduleFilter filter = new ScheduleFilter(scheduleField.FieldId, ScheduleFilterType.BeginsWith, h8LC3JxeFVd.ElementPrefix);
			definition.AddFilter(filter);
		}
		List<ScheduleField> list = new List<ScheduleField> { item, scheduleField2, scheduleField3, scheduleField4, scheduleField5, scheduleField6, scheduleField7, scheduleField8, scheduleField9 };
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (list[num2] != null && h8LC3JxeFVd.ColumnsConfig != null && num2 < h8LC3JxeFVd.ColumnsConfig.Count)
			{
				try
				{
					list[num2].SheetColumnWidth = h8LC3JxeFVd.ColumnsConfig[num2].WidthMm / 304.8;
					list[num2].GridColumnWidth = h8LC3JxeFVd.ColumnsConfig[num2].WidthMm / 304.8;
				}
				catch
				{
				}
			}
		}
		try
		{
			Type type = definition.GetType();
			PropertyInfo property = type.GetProperty("IsImageRowHeightConfigurable");
			if (property != null)
			{
				property.SetValue(definition, true);
				PropertyInfo property2 = type.GetProperty("ImageRowHeight");
				if (property2 != null)
				{
					property2.SetValue(definition, h8LC3JxeFVd.ImageRowHeightMm / 304.8);
				}
			}
		}
		catch
		{
		}
		try
		{
			viewSchedule.GroupHeaders(0, 0, 5, 5, "SỐ LƯỢNG");
			viewSchedule.GroupHeaders(0, 0, 6, 7, "CHIỀU DÀI");
			viewSchedule.GroupHeaders(0, 0, 8, 9, "KHỐI LƯỢNG (Kg)");
			TableData tableData = viewSchedule.GetTableData();
			o7lC3MaY5DX(tableData, WplC3Rh6tFl);
			TableSectionData sectionData = tableData.GetSectionData(SectionType.Header);
			try
			{
				TableSectionData sectionData2 = tableData.GetSectionData(SectionType.Body);
				PropertyInfo propertyInfo = sectionData2.GetType().GetProperty("InsertBlankRow") ?? sectionData2.GetType().GetProperty("ShowBlankRow");
				if (propertyInfo != null && propertyInfo.CanWrite)
				{
					propertyInfo.SetValue(sectionData2, false);
				}
			}
			catch
			{
			}
			TableCellStyle tableCellStyle = new TableCellStyle();
			if (h8LC3JxeFVd.HeaderBgColor != null)
			{
				tableCellStyle.BackgroundColor = h8LC3JxeFVd.HeaderBgColor.pBpCNtK0Nr8();
			}
			if (h8LC3JxeFVd.HeaderTextColor != null)
			{
				tableCellStyle.TextColor = h8LC3JxeFVd.HeaderTextColor.pBpCNtK0Nr8();
			}
			if (h8LC3JxeFVd.SelectedHeaderTextStyle != null && !string.IsNullOrEmpty(h8LC3JxeFVd.SelectedHeaderTextStyle.FontName))
			{
				tableCellStyle.FontName = h8LC3JxeFVd.SelectedHeaderTextStyle.FontName;
				tableCellStyle.TextSize = h8LC3JxeFVd.SelectedHeaderTextStyle.FontSizeMm / 304.8;
				tableCellStyle.IsFontBold = h8LC3JxeFVd.SelectedHeaderTextStyle.IsBold;
				tableCellStyle.IsFontItalic = h8LC3JxeFVd.SelectedHeaderTextStyle.IsItalic;
			}
			else
			{
				tableCellStyle.IsFontBold = true;
			}
			for (int num3 = 0; num3 < sectionData.NumberOfRows; num3++)
			{
				for (int num4 = 0; num4 < sectionData.NumberOfColumns; num4++)
				{
					sectionData.SetCellStyle(num3, num4, tableCellStyle);
				}
			}
			yT5C3l0DaUF(tableData);
		}
		catch
		{
		}
		if (h8LC3JxeFVd.CreateViewTemplate && !string.IsNullOrWhiteSpace(h8LC3JxeFVd.TemplateName))
		{
			try
			{
				View view = viewSchedule.CreateViewTemplate();
				if (view != null)
				{
					try
					{
						view.Name = h8LC3JxeFVd.TemplateName;
					}
					catch
					{
					}
					viewSchedule.ViewTemplateId = view.Id;
				}
			}
			catch
			{
			}
		}
		return viewSchedule;
	}

	private static void AehC3esPuAZ(object object_1)
	{
		try
		{
			PropertyInfo property = typeof(ScheduleField).GetProperty("VerticalAlignment");
			if (!(property == null))
			{
				object obj = Enum.GetValues(property.PropertyType).Cast<object>().ToList()
					.FirstOrDefault((object v) => v.ToString().Equals("Middle", StringComparison.OrdinalIgnoreCase) || v.ToString().Equals("Center", StringComparison.OrdinalIgnoreCase));
				if (obj != null)
				{
					property.SetValue(object_1, obj);
				}
			}
		}
		catch
		{
		}
	}

	private void yT5C3l0DaUF(TableData tableData_0)
	{
		try
		{
			TableSectionData sectionData = tableData_0.GetSectionData(SectionType.Body);
			if (sectionData.NumberOfRows == 0)
			{
				return;
			}
			TableCellStyle tableCellStyle = new TableCellStyle();
			if (h8LC3JxeFVd.BodyTextColor != null)
			{
				tableCellStyle.TextColor = h8LC3JxeFVd.BodyTextColor.pBpCNtK0Nr8();
			}
			if (h8LC3JxeFVd.SelectedBodyTextStyle != null && !string.IsNullOrEmpty(h8LC3JxeFVd.SelectedBodyTextStyle.FontName))
			{
				tableCellStyle.FontName = h8LC3JxeFVd.SelectedBodyTextStyle.FontName;
				tableCellStyle.TextSize = h8LC3JxeFVd.SelectedBodyTextStyle.FontSizeMm / 304.8;
				tableCellStyle.IsFontBold = h8LC3JxeFVd.SelectedBodyTextStyle.IsBold;
				tableCellStyle.IsFontItalic = h8LC3JxeFVd.SelectedBodyTextStyle.IsItalic;
			}
			PropertyInfo propertyInfo = typeof(TableCellStyle).GetProperty("VerticalAlignment") ?? typeof(TableCellStyle).GetProperty("FontVerticalAlignment");
			if (propertyInfo != null)
			{
				object obj = Enum.GetValues(propertyInfo.PropertyType).Cast<object>().FirstOrDefault((object v) => v.ToString().Equals("Middle", StringComparison.OrdinalIgnoreCase) || v.ToString().Equals("Center", StringComparison.OrdinalIgnoreCase));
				if (obj != null)
				{
					propertyInfo.SetValue(tableCellStyle, obj);
				}
			}
			for (int num = 0; num < sectionData.NumberOfRows; num++)
			{
				for (int num2 = 0; num2 < sectionData.NumberOfColumns; num2++)
				{
					sectionData.SetCellStyle(num, num2, tableCellStyle);
				}
			}
		}
		catch
		{
		}
	}

	private static void o7lC3MaY5DX(object object_1, Document document_1)
	{
		try
		{
			GraphicsStyle graphicsStyle = null;
			foreach (GraphicsStyle item in new FilteredElementCollector(document_1).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>())
			{
				string name = item.Name;
				if (string.Equals(name, "<Thin Lines>", StringComparison.OrdinalIgnoreCase) || string.Equals(name, "Thin Lines", StringComparison.OrdinalIgnoreCase))
				{
					graphicsStyle = item;
					break;
				}
			}
			if (graphicsStyle == null)
			{
				return;
			}
			Type type = object_1.GetType();
			PropertyInfo property = type.GetProperty("OutlineGridLineId");
			if (!(property != null) || !property.CanWrite)
			{
				string[] array = new string[3] { "SetOutlineGridLineId", "SetOutlineStyle", "SetOutlineLineStyle" };
				int num = 0;
				MethodInfo method;
				while (true)
				{
					if (num < array.Length)
					{
						string name2 = array[num];
						method = type.GetMethod(name2);
						if (method != null)
						{
							break;
						}
						num++;
						continue;
					}
					return;
				}
				method.Invoke(object_1, new object[1] { graphicsStyle.Id });
			}
			else
			{
				property.SetValue(object_1, graphicsStyle.Id);
			}
		}
		catch
		{
		}
	}

	private ScheduleField QfFC39SehKZ(ScheduleDefinition scheduleDefinition_0, BuiltInParameter builtInParameter_0, string string_0)
	{
		ElementId elementId = new ElementId(builtInParameter_0);
		foreach (SchedulableField schedulableField in scheduleDefinition_0.GetSchedulableFields())
		{
			if (schedulableField.ParameterId == elementId)
			{
				ScheduleField scheduleField = scheduleDefinition_0.AddField(schedulableField);
				scheduleField.ColumnHeading = string_0;
				return scheduleField;
			}
		}
		return null;
	}

	private ScheduleField EDdC3x7i2hn(ScheduleDefinition scheduleDefinition_0, string string_0, string string_1)
	{
		List<SchedulableField> list = new List<SchedulableField>();
		foreach (SchedulableField schedulableField4 in scheduleDefinition_0.GetSchedulableFields())
		{
			if (schedulableField4.GetName(WplC3Rh6tFl).Equals(string_0, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(schedulableField4);
			}
		}
		if (list.Count == 0)
		{
			throw new Exception("Không tìm thấy Parameter '" + string_0 + "' trong danh sách các trường có sẵn.");
		}
		SchedulableField schedulableField = list[0];
		if (list.Count > 1)
		{
			HashSet<ElementId> WLPRHAk1YPI = AEwC3mKuONU(WplC3Rh6tFl, string_0);
			SchedulableField schedulableField2 = list.FirstOrDefault((SchedulableField c) => WLPRHAk1YPI.Contains(c.ParameterId));
			if (schedulableField2 != null)
			{
				schedulableField = schedulableField2;
			}
			else
			{
				Element element = new FilteredElementCollector(WplC3Rh6tFl).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().FirstElement();
				if (element != null)
				{
					HashSet<ElementId> EQ2RHYFBATE = new HashSet<ElementId>();
					foreach (Parameter parameter in element.Parameters)
					{
						if (parameter?.Definition != null && string.Equals(parameter.Definition.Name, string_0, StringComparison.OrdinalIgnoreCase))
						{
							EQ2RHYFBATE.Add(parameter.Id);
						}
					}
					SchedulableField schedulableField3 = list.FirstOrDefault((SchedulableField c) => EQ2RHYFBATE.Contains(c.ParameterId));
					if (schedulableField3 != null)
					{
						schedulableField = schedulableField3;
					}
				}
			}
		}
		ScheduleField scheduleField = scheduleDefinition_0.AddField(schedulableField);
		scheduleField.ColumnHeading = string_1;
		return scheduleField;
	}

	private static HashSet<ElementId> AEwC3mKuONU(Document document_1, string string_0)
	{
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		try
		{
			foreach (ViewSchedule item in from ViewSchedule vs in new FilteredElementCollector(document_1).OfClass(typeof(ViewSchedule))
				where vs != null && !vs.IsTemplate && vs.Definition != null && vs.Definition.CategoryId == new ElementId(BuiltInCategory.OST_Rebar)
				select vs)
			{
				try
				{
					ScheduleDefinition definition = item.Definition;
					foreach (ScheduleFieldId item2 in definition.GetFieldOrder())
					{
						ScheduleField field = definition.GetField(item2);
						if (field != null && field.ParameterId != ElementId.InvalidElementId && string.Equals(field.GetName(), string_0, StringComparison.OrdinalIgnoreCase))
						{
							hashSet.Add(field.ParameterId);
						}
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return hashSet;
	}

	private void dOUC3jWPxBN(ScheduleField scheduleField_0)
	{
		if (scheduleField_0 == null)
		{
			return;
		}
		try
		{
			FormatOptions formatOptions = scheduleField_0.GetFormatOptions();
			formatOptions.UseDefault = false;
			formatOptions.SetUnitTypeId(UnitTypeId.Millimeters);
			formatOptions.Accuracy = 1.0;
			scheduleField_0.SetFormatOptions(formatOptions);
		}
		catch
		{
			try
			{
				FormatOptions formatOptions2 = scheduleField_0.GetFormatOptions();
				formatOptions2.UseDefault = false;
				formatOptions2.Accuracy = 1.0;
				scheduleField_0.SetFormatOptions(formatOptions2);
			}
			catch
			{
			}
		}
	}

	private void Q73C3Ne9uqr(ScheduleField scheduleField_0)
	{
		if (scheduleField_0 == null)
		{
			return;
		}
		try
		{
			FormatOptions formatOptions = scheduleField_0.GetFormatOptions();
			formatOptions.UseDefault = false;
			formatOptions.SetUnitTypeId(UnitTypeId.Millimeters);
			formatOptions.Accuracy = 1.0;
			try
			{
				formatOptions.SetSymbolTypeId(new ForgeTypeId(""));
			}
			catch
			{
			}
			scheduleField_0.SetFormatOptions(formatOptions);
		}
		catch
		{
		}
	}

	private void UKmC3cGMk1d(ScheduleField scheduleField_0)
	{
		if (scheduleField_0 == null)
		{
			return;
		}
		try
		{
			FormatOptions formatOptions = scheduleField_0.GetFormatOptions();
			formatOptions.UseDefault = false;
			formatOptions.SetUnitTypeId(UnitTypeId.Meters);
			formatOptions.Accuracy = 0.01;
			scheduleField_0.SetFormatOptions(formatOptions);
		}
		catch
		{
			try
			{
				FormatOptions formatOptions2 = scheduleField_0.GetFormatOptions();
				formatOptions2.UseDefault = false;
				formatOptions2.SetUnitTypeId(UnitTypeId.Fixed);
				formatOptions2.Accuracy = 0.01;
				scheduleField_0.SetFormatOptions(formatOptions2);
			}
			catch
			{
			}
		}
	}

	private void fQxC3TGOnb2(ScheduleField scheduleField_0)
	{
		if (scheduleField_0 != null)
		{
			try
			{
				FormatOptions formatOptions = scheduleField_0.GetFormatOptions();
				formatOptions.UseDefault = false;
				formatOptions.SetUnitTypeId(UnitTypeId.Fixed);
				formatOptions.Accuracy = 0.1;
				scheduleField_0.SetFormatOptions(formatOptions);
			}
			catch
			{
			}
		}
	}

	public void mPTC33TqdYk(ViewSchedule viewSchedule_0)
	{
		using Transaction transaction = new Transaction(WplC3Rh6tFl, "HT: Cập nhật Kích thước Bảng");
		transaction.Start();
		ViewSchedule viewSchedule = viewSchedule_0;
		if (viewSchedule_0.ViewTemplateId != ElementId.InvalidElementId && WplC3Rh6tFl.GetElement(viewSchedule_0.ViewTemplateId) is ViewSchedule viewSchedule2)
		{
			viewSchedule = viewSchedule2;
		}
		ScheduleDefinition definition = viewSchedule.Definition;
		IList<ScheduleFieldId> fieldOrder = definition.GetFieldOrder();
		int num = 0;
		foreach (ScheduleFieldId item in fieldOrder)
		{
			ScheduleField field = definition.GetField(item);
			if (field.IsHidden)
			{
				continue;
			}
			field.HorizontalAlignment = ScheduleHorizontalAlignment.Center;
			AehC3esPuAZ(field);
			if (h8LC3JxeFVd.ColumnsConfig != null && num < h8LC3JxeFVd.ColumnsConfig.Count)
			{
				try
				{
					field.SheetColumnWidth = h8LC3JxeFVd.ColumnsConfig[num].WidthMm / 304.8;
					field.GridColumnWidth = h8LC3JxeFVd.ColumnsConfig[num].WidthMm / 304.8;
				}
				catch
				{
				}
				num++;
			}
		}
		try
		{
			Type type = definition.GetType();
			PropertyInfo property = type.GetProperty("IsImageRowHeightConfigurable");
			if (property != null)
			{
				property.SetValue(definition, true);
				PropertyInfo property2 = type.GetProperty("ImageRowHeight");
				if (property2 != null)
				{
					property2.SetValue(definition, h8LC3JxeFVd.ImageRowHeightMm / 304.8);
				}
			}
		}
		catch
		{
		}
		yT5C3l0DaUF(viewSchedule.GetTableData());
		foreach (ScheduleFieldId item2 in definition.GetFieldOrder())
		{
			ScheduleField field2 = definition.GetField(item2);
			if (field2 != null)
			{
				string text = field2.ColumnHeading ?? "";
				if (text.IndexOf("HÌNH", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Bending", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Shape", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					w9oC3PukwOG(field2, h8LC3JxeFVd.SelectedBendingLineStyle?.StyleId, h8LC3JxeFVd.SelectedBendingDimStyle?.StyleId);
					break;
				}
			}
		}
		transaction.Commit();
	}

	public void T46C3ZLOvSR(ViewSchedule viewSchedule_0)
	{
		bool num = h8LC3JxeFVd.SelectedBendingLineStyle?.StyleId != null && h8LC3JxeFVd.SelectedBendingLineStyle.StyleId != ElementId.InvalidElementId;
		bool flag = h8LC3JxeFVd.SelectedBendingDimStyle?.StyleId != null && h8LC3JxeFVd.SelectedBendingDimStyle.StyleId != ElementId.InvalidElementId;
		if (!num && !flag)
		{
			return;
		}
		ScheduleDefinition definition = viewSchedule_0.Definition;
		foreach (ScheduleFieldId item in definition.GetFieldOrder())
		{
			ScheduleField field = definition.GetField(item);
			if (field != null)
			{
				string text = field.ColumnHeading ?? "";
				if (text.IndexOf("HÌNH", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Bending", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Shape", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					w9oC3PukwOG(field, h8LC3JxeFVd.SelectedBendingLineStyle?.StyleId, h8LC3JxeFVd.SelectedBendingDimStyle?.StyleId);
					break;
				}
			}
		}
	}

	private void w9oC3PukwOG(ScheduleField scheduleField_0, ElementId elementId_0, ElementId elementId_1)
	{
		bool flag = elementId_0 != null && elementId_0 != ElementId.InvalidElementId;
		bool flag2 = elementId_1 != null && elementId_1 != ElementId.InvalidElementId;
		if (!flag && !flag2)
		{
			return;
		}
		try
		{
			CustomFieldData customFieldData = scheduleField_0.GetCustomFieldData();
			if (customFieldData != null && customFieldData.GetCustomFieldProperties() is BendingDetailCustomFieldProperties bendingDetailCustomFieldProperties)
			{
				if (flag)
				{
					bendingDetailCustomFieldProperties.LineStyleId = elementId_0;
				}
				if (flag2)
				{
					bendingDetailCustomFieldProperties.SegmentLengthDimensionTypeId = elementId_1;
				}
				customFieldData.SetCustomFieldProperties(bendingDetailCustomFieldProperties);
			}
		}
		catch
		{
		}
	}

	internal static bool y2kEtLwEZO6WlS3Ltvjg()
	{
		return wlGAAJwE3blVbmnH0pKG == null;
	}
}
