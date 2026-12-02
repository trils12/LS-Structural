using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace HtStructural.Addin.Features.Detailing.QuickRebarSchedule;

public static class QuickRebarScheduleConfigStorage
{
	public class N5aBnTRH31pC8RPqTJN2
	{
		public bool IsAutoUpdate = true;

		public int LapSpliceRatio = 30;

		public double wjLRHZPljqk = 11.7;

		public double ArQRHP2WkLo = 5.0;

		public bool UseSegmentSumLength;

		internal static object dJbZyT0oHA1xv3XSTGi5;

		internal static bool gCGZKg0oUS613iqYTMXh()
		{
			return dJbZyT0oHA1xv3XSTGi5 == null;
		}
	}

	internal static object J3kZtMwKBEyeSJL40tgq;

	private static string ConfigPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "QuickRebarScheduleConfig.xml");

	public static void Save(QuickRebarScheduleViewModel vm)
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath));
			XName? name = "QuickRebarConfig";
			object[] array = new object[18]
			{
				new XElement("ElementPrefix", vm.ElementPrefix ?? ""),
				new XElement("ScheduleNameSuffix", vm.ScheduleNameSuffix ?? ""),
				new XElement("LapSpliceRatio", vm.LapSpliceRatio),
				new XElement("RoundingLength", vm.RoundingLengthStr ?? "5.0"),
				new XElement("ImageRowHeightMm", vm.ImageRowHeightMm.ToString(CultureInfo.InvariantCulture)),
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null
			};
			XName? name2 = "BendingDisplayName";
			ScheduleFieldItem selectedBendingDetailField = vm.SelectedBendingDetailField;
			object obj;
			if (selectedBendingDetailField == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedBendingDetailField.DisplayName;
				if (obj != null)
				{
					goto IL_00ec;
				}
			}
			obj = "";
			goto IL_00ec;
			IL_0113:
			XName? name3;
			object obj2;
			array[6] = new XElement(name3, obj2);
			XName? name4 = "BendingDimStyleName";
			TextStyleItem selectedBendingDimStyle = vm.SelectedBendingDimStyle;
			object obj3;
			if (selectedBendingDimStyle != null)
			{
				obj3 = selectedBendingDimStyle.DisplayName;
				if (obj3 != null)
				{
					goto IL_0140;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "";
			goto IL_0140;
			IL_0307:
			XName? name5;
			object obj4;
			array[15] = new XElement(name5, obj4);
			XName? name6 = "BodyTextStyleName";
			ScheduleFontStyle selectedBodyTextStyle = vm.SelectedBodyTextStyle;
			object obj5;
			if (selectedBodyTextStyle != null)
			{
				obj5 = selectedBodyTextStyle.DisplayName;
				if (obj5 != null)
				{
					goto IL_0332;
				}
			}
			else
			{
				obj5 = null;
			}
			obj5 = "";
			goto IL_0332;
			IL_00ec:
			array[5] = new XElement(name2, obj);
			name3 = "BendingLineStyleName";
			TextStyleItem selectedBendingLineStyle = vm.SelectedBendingLineStyle;
			if (selectedBendingLineStyle == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = selectedBendingLineStyle.DisplayName;
				if (obj2 != null)
				{
					goto IL_0113;
				}
			}
			obj2 = "";
			goto IL_0113;
			IL_0454:
			XName? name7;
			object obj6;
			array[17] = new XElement(name7, obj6);
			XElement xElement = new XElement(name, array);
			new XDocument(new XDeclaration("1.0", "utf-8", null), xElement).Save(ConfigPath);
			return;
			IL_0332:
			array[16] = new XElement(name6, obj5);
			name7 = "Columns";
			ObservableCollection<ScheduleColumnWidth> columnsConfig = vm.ColumnsConfig;
			if (columnsConfig == null)
			{
				obj6 = null;
			}
			else
			{
				obj6 = columnsConfig.Select((ScheduleColumnWidth c) => new XElement("Column", new XAttribute("Header", c.HeaderName ?? ""), new XAttribute("Width", c.WidthMm.ToString(CultureInfo.InvariantCulture))));
				if (obj6 != null)
				{
					goto IL_0454;
				}
			}
			obj6 = Enumerable.Empty<XElement>();
			goto IL_0454;
			IL_0140:
			array[7] = new XElement(name4, obj3);
			array[8] = new XElement("IsAutoUpdate", vm.IsAutoUpdate);
			array[9] = new XElement("UseSegmentSumLength", vm.UseSegmentSumLength);
			array[10] = new XElement("CreateViewTemplate", vm.CreateViewTemplate);
			array[11] = new XElement("TemplateName", vm.TemplateName ?? "");
			array[12] = new XElement("HeaderBgColor", (vm.HeaderBgColor != null) ? $"{vm.HeaderBgColor.R},{vm.HeaderBgColor.G},{vm.HeaderBgColor.B}" : "");
			array[13] = new XElement("HeaderTextColor", (vm.HeaderTextColor == null) ? "" : $"{vm.HeaderTextColor.R},{vm.HeaderTextColor.G},{vm.HeaderTextColor.B}");
			array[14] = new XElement("BodyTextColor", (vm.BodyTextColor == null) ? "" : $"{vm.BodyTextColor.R},{vm.BodyTextColor.G},{vm.BodyTextColor.B}");
			name5 = "HeaderTextStyleName";
			ScheduleFontStyle selectedHeaderTextStyle = vm.SelectedHeaderTextStyle;
			if (selectedHeaderTextStyle == null)
			{
				obj4 = null;
			}
			else
			{
				obj4 = selectedHeaderTextStyle.DisplayName;
				if (obj4 != null)
				{
					goto IL_0307;
				}
			}
			obj4 = "";
			goto IL_0307;
		}
		catch
		{
		}
	}

	public static void Load(QuickRebarScheduleViewModel vm)
	{
		try
		{
			if (!File.Exists(ConfigPath))
			{
				return;
			}
			XElement root = XDocument.Load(ConfigPath).Root;
			if (root == null)
			{
				return;
			}
			XElement? xElement = root.Element("ElementPrefix");
			object obj;
			if (xElement != null)
			{
				obj = xElement.Value;
				if (obj != null)
				{
					goto IL_04a2;
				}
			}
			else
			{
				obj = null;
			}
			obj = vm.ElementPrefix;
			goto IL_04a2;
			IL_04a2:
			vm.ElementPrefix = (string)obj;
			XElement? xElement2 = root.Element("ScheduleNameSuffix");
			object obj2;
			if (xElement2 != null)
			{
				obj2 = xElement2.Value;
				if (obj2 != null)
				{
					goto IL_04cb;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = vm.ScheduleNameSuffix;
			goto IL_04cb;
			IL_051d:
			object obj3;
			vm.RoundingLengthStr = (string)obj3;
			if (double.TryParse(root.Element("ImageRowHeightMm")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				vm.ImageRowHeightMm = result;
			}
			XElement? xElement3 = root.Element("BendingDisplayName");
			object obj4;
			if (xElement3 != null)
			{
				obj4 = xElement3.Value;
				if (obj4 != null)
				{
					goto IL_057b;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = root.Element("BendingFieldName")?.Value;
			goto IL_057b;
			IL_04cb:
			vm.ScheduleNameSuffix = (string)obj2;
			if (int.TryParse(root.Element("LapSpliceRatio")?.Value, out var result2))
			{
				vm.LapSpliceRatio = result2;
			}
			XElement? xElement4 = root.Element("RoundingLength");
			if (xElement4 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = xElement4.Value;
				if (obj3 != null)
				{
					goto IL_051d;
				}
			}
			obj3 = vm.RoundingLengthStr;
			goto IL_051d;
			IL_00c4:
			object obj5;
			vm.TemplateName = (string)obj5;
			string text = root.Element("HeaderBgColor")?.Value;
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(',');
				if (array.Length == 3 && byte.TryParse(array[0], out var result3) && byte.TryParse(array[1], out var result4) && byte.TryParse(array[2], out var result5))
				{
					vm.HeaderBgColor = new ScheduleColorItem(result3, result4, result5);
				}
			}
			string text2 = root.Element("HeaderTextColor")?.Value;
			if (!string.IsNullOrEmpty(text2))
			{
				string[] array2 = text2.Split(',');
				if (array2.Length == 3 && byte.TryParse(array2[0], out var result6) && byte.TryParse(array2[1], out var result7) && byte.TryParse(array2[2], out var result8))
				{
					vm.HeaderTextColor = new ScheduleColorItem(result6, result7, result8);
				}
			}
			string text3 = root.Element("BodyTextColor")?.Value;
			if (!string.IsNullOrEmpty(text3))
			{
				string[] array3 = text3.Split(',');
				if (array3.Length == 3 && byte.TryParse(array3[0], out var result9) && byte.TryParse(array3[1], out var result10) && byte.TryParse(array3[2], out var result11))
				{
					vm.BodyTextColor = new ScheduleColorItem(result9, result10, result11);
				}
			}
			string PjKRHQ8pMQS = root.Element("HeaderTextStyleName")?.Value;
			if (!string.IsNullOrEmpty(PjKRHQ8pMQS) && vm.AvailableTextStyles != null)
			{
				ScheduleFontStyle scheduleFontStyle = vm.AvailableTextStyles.FirstOrDefault((ScheduleFontStyle s) => s.DisplayName == PjKRHQ8pMQS);
				if (scheduleFontStyle != null)
				{
					vm.SelectedHeaderTextStyle = scheduleFontStyle;
				}
			}
			string ABcRH6H1JCv = root.Element("BodyTextStyleName")?.Value;
			if (!string.IsNullOrEmpty(ABcRH6H1JCv) && vm.AvailableTextStyles != null)
			{
				ScheduleFontStyle scheduleFontStyle2 = vm.AvailableTextStyles.FirstOrDefault((ScheduleFontStyle s) => s.DisplayName == ABcRH6H1JCv);
				if (scheduleFontStyle2 != null)
				{
					vm.SelectedBodyTextStyle = scheduleFontStyle2;
				}
			}
			List<XElement> list = root.Element("Columns")?.Elements("Column").ToList();
			if (list == null || list.Count <= 0 || vm.ColumnsConfig == null)
			{
				return;
			}
			for (int num = 0; num < Math.Min(list.Count, vm.ColumnsConfig.Count); num++)
			{
				if (double.TryParse(list[num].Attribute("Width")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result12))
				{
					vm.ColumnsConfig[num].WidthMm = result12;
				}
			}
			return;
			IL_057b:
			string bD4RHGB2XsD = (string)obj4;
			if (!string.IsNullOrEmpty(bD4RHGB2XsD) && vm.BendingDetailFields != null)
			{
				ScheduleFieldItem scheduleFieldItem = vm.BendingDetailFields.FirstOrDefault((ScheduleFieldItem f) => f.DisplayName == bD4RHGB2XsD) ?? vm.BendingDetailFields.FirstOrDefault((ScheduleFieldItem f) => f.FieldName == bD4RHGB2XsD);
				if (scheduleFieldItem != null)
				{
					vm.SelectedBendingDetailField = scheduleFieldItem;
				}
			}
			string pflRHhfYgSn = root.Element("BendingLineStyleName")?.Value;
			if (!string.IsNullOrEmpty(pflRHhfYgSn) && vm.AvailableBendingLineStyles != null)
			{
				TextStyleItem textStyleItem2 = vm.AvailableBendingLineStyles.FirstOrDefault((TextStyleItem s) => s.DisplayName == pflRHhfYgSn);
				if (textStyleItem2 != null)
				{
					vm.SelectedBendingLineStyle = textStyleItem2;
				}
			}
			string PxPRHwvjBfE = root.Element("BendingDimStyleName")?.Value;
			if (!string.IsNullOrEmpty(PxPRHwvjBfE) && vm.AvailableBendingDimStyles != null)
			{
				TextStyleItem textStyleItem3 = vm.AvailableBendingDimStyles.FirstOrDefault((TextStyleItem s) => s.DisplayName == PxPRHwvjBfE);
				if (textStyleItem3 != null)
				{
					vm.SelectedBendingDimStyle = textStyleItem3;
				}
			}
			if (bool.TryParse(root.Element("IsAutoUpdate")?.Value, out var result13))
			{
				vm.IsAutoUpdate = result13;
			}
			if (bool.TryParse(root.Element("UseSegmentSumLength")?.Value, out var result14))
			{
				vm.UseSegmentSumLength = result14;
			}
			if (bool.TryParse(root.Element("CreateViewTemplate")?.Value, out var result15))
			{
				vm.CreateViewTemplate = result15;
			}
			XElement? xElement5 = root.Element("TemplateName");
			if (xElement5 != null)
			{
				obj5 = xElement5.Value;
				if (obj5 != null)
				{
					goto IL_00c4;
				}
			}
			else
			{
				obj5 = null;
			}
			obj5 = vm.TemplateName;
			goto IL_00c4;
		}
		catch
		{
		}
	}

	public static N5aBnTRH31pC8RPqTJN2 xHXCNQDMvJW()
	{
		N5aBnTRH31pC8RPqTJN2 n5aBnTRH31pC8RPqTJN = new N5aBnTRH31pC8RPqTJN2();
		try
		{
			if (!File.Exists(ConfigPath))
			{
				return n5aBnTRH31pC8RPqTJN;
			}
			XElement root = XDocument.Load(ConfigPath).Root;
			if (root == null)
			{
				return n5aBnTRH31pC8RPqTJN;
			}
			if (bool.TryParse(root.Element("IsAutoUpdate")?.Value, out var result))
			{
				n5aBnTRH31pC8RPqTJN.IsAutoUpdate = result;
			}
			if (int.TryParse(root.Element("LapSpliceRatio")?.Value, out var result2))
			{
				n5aBnTRH31pC8RPqTJN.LapSpliceRatio = result2;
			}
			string text = root.Element("RoundingLength")?.Value;
			if (!string.IsNullOrEmpty(text) && double.TryParse(text.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out var result3))
			{
				n5aBnTRH31pC8RPqTJN.ArQRHP2WkLo = result3;
			}
			if (bool.TryParse(root.Element("UseSegmentSumLength")?.Value, out var result4))
			{
				n5aBnTRH31pC8RPqTJN.UseSegmentSumLength = result4;
			}
		}
		catch
		{
		}
		return n5aBnTRH31pC8RPqTJN;
	}

	internal static bool yn1qQkwKGSqlggH7Kj2B()
	{
		return J3kZtMwKBEyeSJL40tgq == null;
	}
}
