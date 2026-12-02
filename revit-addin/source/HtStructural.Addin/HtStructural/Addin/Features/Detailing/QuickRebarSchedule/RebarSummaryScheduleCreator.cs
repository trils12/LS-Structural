using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Detailing.QuickRebarSchedule;

using Parameter = Autodesk.Revit.DB.Parameter;

public class RebarSummaryScheduleCreator
{
	private Document kCICTR42tpd;

	private QuickRebarScheduleViewModel TWMCTJynVEY;

	private static readonly int[] m47CTDuhEFC;

	private HashSet<int> YjsCTbmmuif = new HashSet<int>();

	internal static object qfjm4JwEH4E7dKubAUvG;

	public RebarSummaryScheduleCreator(Document document_1, QuickRebarScheduleViewModel quickRebarScheduleViewModel_1)
	{
		kCICTR42tpd = document_1;
		TWMCTJynVEY = quickRebarScheduleViewModel_1;
	}

	public void xwUCTjbEn4y()
	{
		int[] array = m47CTDuhEFC;
		foreach (int value in array)
		{
			string string_ = $"HT_MassD{value}";
			SharedParameterHelper.yxWnptTeJ3m(kCICTR42tpd, string_, BuiltInCategory.OST_Rebar, SpecTypeId.Number);
		}
	}

	public void SAACTNnKr0O(IEnumerable<Element> ienumerable_0)
	{
		YjsCTbmmuif.Clear();
		string value = TWMCTJynVEY.ElementPrefix ?? "";
		foreach (Element item in ienumerable_0)
		{
			try
			{
				ElementParameterWriter elementParameterWriter2 = new ElementParameterWriter(item);
				int num = (int)Math.Round((item.get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER)?.AsDouble() ?? 0.0) * 304.8);
				double num2 = Math.Round(elementParameterWriter2.XAMCThAQd4y($"HT_MassD{num}")?.AsDouble() ?? 0.0, 2);
				if (!(num2 > 0.0))
				{
					num2 = Math.Round(elementParameterWriter2.XAMCThAQd4y("HT_KhoiLuongTong")?.AsDouble() ?? 0.0, 2);
				}
				if (num2 <= 0.0 || Array.IndexOf(m47CTDuhEFC, num) < 0)
				{
					goto IL_00c3;
				}
				bool flag;
				if (flag = string.IsNullOrEmpty(value))
				{
					goto IL_0190;
				}
				Parameter parameter = item.get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM);
				object obj;
				if (parameter != null)
				{
					obj = parameter.AsString();
					if (obj != null)
					{
						goto IL_01c4;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_01c4;
				IL_00c3:
				int[] array = m47CTDuhEFC;
				foreach (int num3 in array)
				{
					string name = $"HT_MassD{num3}";
					elementParameterWriter2.Set(name, (num != num3) ? 0.0 : num2);
				}
				continue;
				IL_01c4:
				flag = ((string)obj).StartsWith(value, StringComparison.OrdinalIgnoreCase);
				goto IL_0190;
				IL_0190:
				if (flag)
				{
					YjsCTbmmuif.Add(num);
				}
				goto IL_00c3;
			}
			catch
			{
			}
		}
	}

	public ViewSchedule XbtCTcvs5Be()
	{
		ElementId categoryId = new ElementId(BuiltInCategory.OST_Rebar);
		ViewSchedule viewSchedule = ViewSchedule.CreateSchedule(kCICTR42tpd, categoryId);
		string text = (string.IsNullOrWhiteSpace(TWMCTJynVEY.SummaryScheduleName) ? "RB.TONG HOP THEP" : TWMCTJynVEY.SummaryScheduleName);
		HashSet<string> hashSet = new HashSet<string>(from ViewSchedule vs in new FilteredElementCollector(kCICTR42tpd).OfClass(typeof(ViewSchedule))
			select vs.Name, StringComparer.OrdinalIgnoreCase);
		string text2 = text;
		int num = 2;
		while (hashSet.Contains(text2))
		{
			text2 = $"{text} ({num++})";
		}
		viewSchedule.Name = text2;
		ScheduleDefinition definition = viewSchedule.Definition;
		ScheduleField scheduleField = ieUCTTifHwM(definition, BuiltInParameter.NUMBER_PARTITION_PARAM, "Partition");
		if (scheduleField != null)
		{
			scheduleField.IsHidden = true;
		}
		ScheduleField scheduleField2 = ieUCTTifHwM(definition, BuiltInParameter.REBAR_BAR_DIAMETER, "Ø\n(mm)");
		if (scheduleField2 != null)
		{
			try
			{
				FormatOptions formatOptions = scheduleField2.GetFormatOptions();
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
				scheduleField2.SetFormatOptions(formatOptions);
			}
			catch
			{
			}
		}
		List<ScheduleField> list = new List<ScheduleField>();
		int[] array = m47CTDuhEFC;
		foreach (int num3 in array)
		{
			string string_ = $"HT_MassD{num3}";
			ScheduleField scheduleField3 = RQgCT3MIjIQ(definition, string_, $"Ø{num3}");
			if (scheduleField3 != null)
			{
				scheduleField3.HorizontalAlignment = ScheduleHorizontalAlignment.Center;
				scheduleField3.DisplayType = ScheduleFieldDisplayType.Totals;
				II0CTZQjoJf(scheduleField3);
				if (TWMCTJynVEY.IsHideEmptyDiameterColumns && !YjsCTbmmuif.Contains(num3))
				{
					scheduleField3.IsHidden = true;
				}
				list.Add(scheduleField3);
			}
		}
		ScheduleField scheduleField4 = RQgCT3MIjIQ(definition, "HT_DaiTong", "CHIỀU DÀI\n(M)");
		if (scheduleField4 != null)
		{
			scheduleField4.HorizontalAlignment = ScheduleHorizontalAlignment.Center;
			scheduleField4.DisplayType = ScheduleFieldDisplayType.Totals;
			fYaCTPSZ31h(scheduleField4);
		}
		ScheduleField scheduleField5 = RQgCT3MIjIQ(definition, "HT_KhoiLuongTong", "KHỐI LƯỢNG\n(Kg)");
		if (scheduleField5 != null)
		{
			scheduleField5.HorizontalAlignment = ScheduleHorizontalAlignment.Center;
			scheduleField5.DisplayType = ScheduleFieldDisplayType.Totals;
			II0CTZQjoJf(scheduleField5);
		}
		definition.IsItemized = false;
		if (scheduleField2 != null)
		{
			ScheduleSortGroupField sortGroupField = new ScheduleSortGroupField(scheduleField2.FieldId);
			definition.AddSortGroupField(sortGroupField);
		}
		definition.ShowGrandTotal = true;
		definition.ShowGrandTotalTitle = true;
		if (!string.IsNullOrEmpty(TWMCTJynVEY.ElementPrefix) && scheduleField != null)
		{
			ScheduleFilter filter = new ScheduleFilter(scheduleField.FieldId, ScheduleFilterType.BeginsWith, TWMCTJynVEY.ElementPrefix);
			definition.AddFilter(filter);
		}
		try
		{
			TableData tableData = viewSchedule.GetTableData();
			GraphicsStyle graphicsStyle = null;
			foreach (GraphicsStyle item in new FilteredElementCollector(kCICTR42tpd).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>())
			{
				string name = item.Name;
				if (string.Equals(name, "<Thin Lines>", StringComparison.OrdinalIgnoreCase) || string.Equals(name, "Thin Lines", StringComparison.OrdinalIgnoreCase))
				{
					graphicsStyle = item;
					break;
				}
			}
			if (graphicsStyle != null)
			{
				Type type = tableData.GetType();
				PropertyInfo property = type.GetProperty("OutlineGridLineId");
				if (!(property != null) || !property.CanWrite)
				{
					string[] array2 = new string[3] { "SetOutlineGridLineId", "SetOutlineStyle", "SetOutlineLineStyle" };
					foreach (string name2 in array2)
					{
						MethodInfo method = type.GetMethod(name2);
						if (method != null)
						{
							method.Invoke(tableData, new object[1] { graphicsStyle.Id });
							break;
						}
					}
				}
				else
				{
					property.SetValue(tableData, graphicsStyle.Id);
				}
			}
		}
		catch
		{
		}
		try
		{
			if (scheduleField2 != null)
			{
				scheduleField2.SheetColumnWidth = 15.0 / 254.0;
				scheduleField2.GridColumnWidth = 15.0 / 254.0;
				scheduleField2.HorizontalAlignment = ScheduleHorizontalAlignment.Center;
			}
			foreach (ScheduleField item2 in list)
			{
				item2.SheetColumnWidth = 15.0 / 254.0;
				item2.GridColumnWidth = 15.0 / 254.0;
			}
			if (scheduleField4 != null)
			{
				scheduleField4.SheetColumnWidth = 0.08202099737532809;
				scheduleField4.GridColumnWidth = 0.08202099737532809;
			}
			if (scheduleField5 != null)
			{
				scheduleField5.SheetColumnWidth = 0.08202099737532809;
				scheduleField5.GridColumnWidth = 0.08202099737532809;
			}
		}
		catch
		{
		}
		return viewSchedule;
	}

	private ScheduleField ieUCTTifHwM(ScheduleDefinition scheduleDefinition_0, BuiltInParameter builtInParameter_0, string string_0)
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

	private ScheduleField RQgCT3MIjIQ(ScheduleDefinition scheduleDefinition_0, string string_0, string string_1)
	{
		List<SchedulableField> list = new List<SchedulableField>();
		foreach (SchedulableField schedulableField3 in scheduleDefinition_0.GetSchedulableFields())
		{
			if (schedulableField3.GetName(kCICTR42tpd).Equals(string_0, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(schedulableField3);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		SchedulableField schedulableField = list[0];
		if (list.Count > 1)
		{
			Element element = new FilteredElementCollector(kCICTR42tpd).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().FirstElement();
			if (element != null)
			{
				HashSet<ElementId> sE7RHu1uvOT = new HashSet<ElementId>();
				foreach (Parameter parameter in element.Parameters)
				{
					if (parameter?.Definition != null && string.Equals(parameter.Definition.Name, string_0, StringComparison.OrdinalIgnoreCase))
					{
						sE7RHu1uvOT.Add(parameter.Id);
					}
				}
				SchedulableField schedulableField2 = list.FirstOrDefault((SchedulableField c) => sE7RHu1uvOT.Contains(c.ParameterId));
				if (schedulableField2 != null)
				{
					schedulableField = schedulableField2;
				}
			}
		}
		ScheduleField scheduleField = scheduleDefinition_0.AddField(schedulableField);
		scheduleField.ColumnHeading = string_1;
		return scheduleField;
	}

	private void II0CTZQjoJf(ScheduleField scheduleField_0)
	{
		if (scheduleField_0 == null)
		{
			return;
		}
		try
		{
			FormatOptions formatOptions = new FormatOptions();
			formatOptions.UseDefault = false;
			formatOptions.Accuracy = 0.01;
			try
			{
				formatOptions.RoundingMethod = RoundingMethod.Nearest;
			}
			catch
			{
			}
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

	private void fYaCTPSZ31h(ScheduleField scheduleField_0)
	{
		if (scheduleField_0 == null)
		{
			return;
		}
		try
		{
			FormatOptions formatOptions = scheduleField_0.GetFormatOptions();
			formatOptions.UseDefault = false;
			try
			{
				formatOptions.SetUnitTypeId(UnitTypeId.Meters);
			}
			catch
			{
			}
			formatOptions.Accuracy = 0.01;
			scheduleField_0.SetFormatOptions(formatOptions);
		}
		catch
		{
		}
	}

	static RebarSummaryScheduleCreator()
	{
		m47CTDuhEFC = new int[12]
		{
			6, 8, 10, 12, 14, 16, 18, 20, 22, 25,
			28, 32
		};
	}

	internal static bool Ui9ipPwEUpV4JEZFWQh0()
	{
		return qfjm4JwEH4E7dKubAUvG == null;
	}
}
