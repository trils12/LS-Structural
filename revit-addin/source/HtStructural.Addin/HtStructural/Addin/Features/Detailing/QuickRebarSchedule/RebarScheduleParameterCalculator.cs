using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Detailing.QuickRebarSchedule;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class RebarScheduleParameterCalculator
{
	private static readonly string[] msjCTuruj5L;

	private static readonly int[] JErCT16rjI6;

	internal static object zOVXniwElUpgDpaA4RUT;

	public static bool d5jCTXCQ8fo(object object_1)
	{
		if (object_1 is Rebar)
		{
			return true;
		}
		return object_1 is RebarInSystem;
	}

	public static ElementId hCCCT0UZeqd(object object_1)
	{
		try
		{
			if (object_1 is Rebar rebar)
			{
				return rebar.GetHostId();
			}
			if (object_1 is RebarInSystem rebarInSystem)
			{
				return rebarInSystem.GetHostId();
			}
		}
		catch
		{
		}
		return ElementId.InvalidElementId;
	}

	public static List<Element> ghaCT2BjJRu(Document document_0)
	{
		ElementMulticlassFilter filter = new ElementMulticlassFilter(new List<Type>
		{
			typeof(Rebar),
			typeof(RebarInSystem)
		});
		return new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().WherePasses(filter)
			.ToElements()
			.ToList();
	}

	public static void rFLCTffVvmo(Element element_0, double double_0, double double_1, double double_2, bool bool_0 = false)
	{
		try
		{
			if (element_0 == null || !element_0.IsValidObject || !d5jCTXCQ8fo(element_0))
			{
				return;
			}
			ElementParameterWriter elementParameterWriter2 = new ElementParameterWriter(element_0);
			Rebar rebar = element_0 as Rebar;
			int num = QUwCTI5UOcc(elementParameterWriter2);
			elementParameterWriter2.Set("HT_SoCK", num);
			double num2 = element_0.get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER)?.AsDouble() ?? 0.0;
			int num3 = element_0.get_Parameter(BuiltInParameter.REBAR_ELEM_QUANTITY_OF_BARS)?.AsInteger() ?? 1;
			if (num3 < 1)
			{
				num3 = 1;
			}
			double num4 = num2 * 304.8;
			double num5 = double_1 * 1000.0;
			double num6 = (element_0.get_Parameter(BuiltInParameter.REBAR_ELEM_LENGTH)?.AsDouble() ?? 0.0) * 304.8;
			double num7 = 0.0;
			string[] array = msjCTuruj5L;
			foreach (string string_ in array)
			{
				Parameter parameter = elementParameterWriter2.XAMCThAQd4y(string_);
				if (parameter != null && parameter.StorageType == StorageType.Double && parameter.HasValue)
				{
					num7 += parameter.AsDouble() * 304.8;
				}
			}
			if (rebar == null || !CE9CTybcPsB(rebar, num6) || !sg6CTSYPHCZ(rebar, num, num4, num5, double_0, double_2, bool_0, out var double_3, out var double_4, out var double_5, out var double_6, out var double_7))
			{
				if (!(num7 > 0.1) && num6 > 0.1)
				{
					num7 = num6;
				}
				if (!(num6 > 0.1))
				{
					double num8 = (element_0.get_Parameter(BuiltInParameter.REBAR_ELEM_TOTAL_LENGTH)?.AsDouble() ?? 0.0) * 304.8;
					if (num8 > 0.1)
					{
						num6 = num8 / (double)num3;
					}
				}
				double_3 = ((double_2 <= 0.1) ? num7 : (Math.Round(num7 / double_2, MidpointRounding.AwayFromZero) * double_2));
				elementParameterWriter2.Set("HT_ChieuDai1ThanhSeg", double_3 / 304.8, isLengthFeet: true, isLengthMmWhenNumber: true);
				double num9 = ED4CTWrtjMN((!bool_0) ? num6 : double_3, num4, num5, double_0, double_2);
				double num10 = num9 / 1000.0;
				double_4 = (double)(num * num3) * num9 / 304.8;
				double_5 = Math.Round((double)num3 * num10 * Math.Pow(num4, 2.0) * 0.006165, 2);
				double_6 = Math.Round((double)num * double_5, 2);
				double_7 = double_6;
			}
			else
			{
				elementParameterWriter2.Set("HT_ChieuDai1ThanhSeg", double_3 / 304.8, isLengthFeet: true, isLengthMmWhenNumber: true);
			}
			elementParameterWriter2.Set("HT_DaiTong", double_4, isLengthFeet: true);
			elementParameterWriter2.Set("HT_KhoiLuong1CK", double_5);
			elementParameterWriter2.Set("HT_KhoiLuongTong", double_6);
			int num11 = (int)Math.Round(num4);
			int[] jErCT16rjI = JErCT16rjI6;
			foreach (int num12 in jErCT16rjI)
			{
				elementParameterWriter2.Set($"HT_MassD{num12}", (num11 != num12) ? 0.0 : double_7);
			}
		}
		catch
		{
		}
	}

	private static int QUwCTI5UOcc(ElementParameterWriter elementParameterWriter_0)
	{
		try
		{
			List<Parameter> list = elementParameterWriter_0.CbxCTGp97oo("HT_SoCK");
			if (list == null)
			{
				return 1;
			}
			foreach (Parameter item in list)
			{
				if (item != null && item.HasValue)
				{
					double num = ((item.StorageType != StorageType.Integer) ? item.AsDouble() : ((double)item.AsInteger()));
					if (!(num < 1.0))
					{
						return (int)Math.Round(num);
					}
				}
			}
		}
		catch
		{
		}
		return 1;
	}

	private static bool CE9CTybcPsB(Rebar rebar_0, double double_0)
	{
		try
		{
			if (rebar_0.HasVariableLengthBars)
			{
				return true;
			}
			if (!(double_0 > 0.1) && rebar_0.NumberOfBarPositions > 1)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool sg6CTSYPHCZ(object object_1, int int_1, double double_0, double double_1, double double_2, double double_3, bool bool_0, out double double_4, out double double_5, out double double_6, out double double_7, out double double_8)
	{
		double_4 = 0.0;
		double_5 = 0.0;
		double_6 = 0.0;
		double_7 = 0.0;
		double_8 = 0.0;
		try
		{
			int numberOfBarPositions = ((Rebar)object_1).NumberOfBarPositions;
			if (numberOfBarPositions > 0)
			{
				List<double> list = new List<double>();
				List<double> list2 = new List<double>();
				for (int i = 0; i < numberOfBarPositions; i++)
				{
					if (!((Rebar)object_1).DoesBarExistAtPosition(i))
					{
						continue;
					}
					IList<Curve> transformedCenterlineCurves = ((Rebar)object_1).GetTransformedCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, i);
					if (transformedCenterlineCurves == null || transformedCenterlineCurves.Count == 0)
					{
						continue;
					}
					double num = transformedCenterlineCurves.Sum((Curve c) => c.Length) * 304.8;
					if (!(num > 0.1))
					{
						continue;
					}
					list.Add(num);
					IList<Curve> transformedCenterlineCurves2 = ((Rebar)object_1).GetTransformedCenterlineCurves(false, false, true, MultiplanarOption.IncludeOnlyPlanarCurves, i);
					if (transformedCenterlineCurves2 != null && transformedCenterlineCurves2.Count > 0)
					{
						int num2 = Math.Max(0, transformedCenterlineCurves2.Count - 1);
						double item = transformedCenterlineCurves2.Sum((Curve c) => c.Length) * 304.8 + (double)num2 * double_0;
						list2.Add(item);
					}
					else
					{
						list2.Add(num);
					}
				}
				int count = list.Count;
				if (count != 0)
				{
					double num3 = (((Element)object_1).get_Parameter(BuiltInParameter.REBAR_ELEM_TOTAL_LENGTH)?.AsDouble() ?? 0.0) * 304.8;
					double num4 = list.Sum();
					double num5 = ((!(num3 <= 0.1) && !(num4 <= 0.1)) ? ((num3 - num4) / (double)count) : 0.0);
					double num6 = 0.0;
					double num7 = 0.0;
					HashSet<int> hashSet = new HashSet<int>();
					for (int num8 = 0; num8 < count; num8++)
					{
						double num9 = Math.Max(1.0, list[num8] + num5);
						double num10 = list2[num8];
						double num11 = ((double_3 <= 0.1) ? num10 : (Math.Round(num10 / double_3, MidpointRounding.AwayFromZero) * double_3));
						num7 += num11;
						double num12 = ED4CTWrtjMN(bool_0 ? num11 : num9, double_0, double_1, double_2, double_3);
						num6 += num12;
						int item2 = (int)Math.Round(num9);
						hashSet.Add(item2);
					}
					int num13 = Math.Max(1, hashSet.Count);
					double_4 = num7 / (double)count;
					if (double_3 > 0.1)
					{
						double_4 = Math.Round(double_4 / double_3, MidpointRounding.AwayFromZero) * double_3;
					}
					double num14 = num6 / 1000.0 * Math.Pow(double_0, 2.0) * 0.006165;
					double_8 = Math.Round((double)int_1 * num14, 2);
					double num15 = num6 / (double)num13;
					double_5 = (double)int_1 * num15 / 304.8;
					double_6 = Math.Round(num14 / (double)num13, 2);
					double_7 = Math.Round((double)int_1 * num14 / (double)num13, 2);
					return true;
				}
				return false;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private static double ED4CTWrtjMN(double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		if (double_2 > 0.0)
		{
			int num = (int)Math.Floor(double_0 / double_2);
			if (!(Math.Abs(double_0 - double_2) >= 1.0))
			{
				num = 0;
			}
			double num2 = double_0 + (double)num * double_3 * double_1;
			if (!(double_4 <= 0.1))
			{
				num2 = Math.Round(num2 / double_4, MidpointRounding.AwayFromZero) * double_4;
			}
			return num2;
		}
		return double_0;
	}

	public static void vQKCT80wtv2(Element element_0, string string_1, double double_0, bool bool_0 = false, bool bool_1 = false)
	{
		if (element_0 != null)
		{
			new ElementParameterWriter(element_0).Set(string_1, double_0, bool_0, bool_1);
		}
	}

	internal static void aB7CT5wahbg(Parameter parameter_0, double double_0, bool bool_0, bool bool_1)
	{
		try
		{
			if (parameter_0.StorageType != StorageType.Double)
			{
				if (parameter_0.StorageType == StorageType.Integer)
				{
					int num = (int)Math.Round(double_0);
					if (!parameter_0.HasValue || parameter_0.AsInteger() != num)
					{
						parameter_0.Set(num);
					}
				}
				return;
			}
			double num2 = double_0;
			if (bool_0)
			{
				ForgeTypeId forgeTypeId = null;
				try
				{
					forgeTypeId = parameter_0.Definition.GetDataType();
				}
				catch
				{
				}
				if (forgeTypeId != null && forgeTypeId != SpecTypeId.Length)
				{
					num2 = ((!bool_1) ? (double_0 * 0.3048) : (double_0 * 304.8));
				}
			}
			if (!parameter_0.HasValue || !(Math.Abs(parameter_0.AsDouble() - num2) < 1E-09))
			{
				parameter_0.Set(num2);
			}
		}
		catch
		{
		}
	}

	static RebarScheduleParameterCalculator()
	{
		msjCTuruj5L = new string[12]
		{
			"A", "B", "C", "D", "E", "F", "G", "H", "J", "K",
			"O", "R"
		};
		JErCT16rjI6 = new int[12]
		{
			6, 8, 10, 12, 14, 16, 18, 20, 22, 25,
			28, 32
		};
	}

	internal static bool zXxVi2wEMeUlXJlJOTkb()
	{
		return zOVXniwElUpgDpaA4RUT == null;
	}
}
