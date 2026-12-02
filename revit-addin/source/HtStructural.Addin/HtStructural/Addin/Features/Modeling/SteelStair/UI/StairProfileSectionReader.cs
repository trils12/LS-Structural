using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class StairProfileSectionReader
{
	internal static object Dq4vGGQRBCbpNBC3slGP;

	public static SteelStairProfileReference FABed4JkMp0(object object_1)
	{
		SteelStairProfileReference steelStairProfileReference = new SteelStairProfileReference();
		if (object_1 == null)
		{
			return steelStairProfileReference;
		}
		steelStairProfileReference.UniqueId = ((Element)object_1).UniqueId;
		steelStairProfileReference.FamilyName = ((ElementType)object_1).FamilyName ?? string.Empty;
		steelStairProfileReference.TypeName = ((Element)object_1).Name ?? string.Empty;
		double double_ = jaDedAG9rN4((Element)object_1, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, 0.0);
		double double_2 = jaDedAG9rN4((Element)object_1, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, 0.0);
		double num = jaDedAG9rN4((Element)object_1, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_WEBTHICKNESS, 0.0);
		double num2 = jaDedAG9rN4((Element)object_1, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_FLANGETHICKNESS, 0.0);
		double num3 = jaDedAG9rN4((Element)object_1, BuiltInParameter.STRUCTURAL_SECTION_PIPESTANDARD_WALLNOMINALTHICKNESS, 0.0);
		SteelStairSectionKind? steelStairSectionKind = null;
		try
		{
			object obj = object_1.GetType().GetMethod("GetStructuralSection", Type.EmptyTypes)?.Invoke(object_1, null);
			if (obj != null)
			{
				steelStairSectionKind = gfyedFRZUY5(obj.GetType().Name);
				double_ = m5FedotIWl8(doQedk6UlhI(obj, "Width"), double_);
				double_2 = m5FedotIWl8(doQedk6UlhI(obj, "Height"), double_2);
				num = m5FedotIWl8(doQedk6UlhI(obj, "WebThickness"), num);
				num2 = m5FedotIWl8(doQedk6UlhI(obj, "FlangeThickness"), num2);
				num3 = m5FedotIWl8(doQedk6UlhI(obj, "WallNominalThickness"), num3);
				double num4 = doQedk6UlhI(obj, "Diameter");
				if (!(num4 <= 0.0))
				{
					double_ = num4;
					double_2 = num4;
				}
			}
		}
		catch
		{
			steelStairSectionKind = null;
		}
		if (!steelStairSectionKind.HasValue)
		{
			steelStairSectionKind = gePedYOMTTc(steelStairProfileReference.FamilyName + " " + steelStairProfileReference.TypeName);
		}
		if (!(double_ > 0.0) || double_2 <= 0.0)
		{
			r1beddwLDKF(steelStairProfileReference.TypeName, ref double_, ref double_2);
		}
		if (!(double_ > 0.0))
		{
			double_ = 100.0;
		}
		if (!(double_2 > 0.0))
		{
			double_2 = double_;
		}
		SteelStairSectionKind value = steelStairSectionKind.Value;
		if (value == SteelStairSectionKind.Hollow || value == SteelStairSectionKind.Pipe)
		{
			if (!(num3 > 0.0))
			{
				num3 = Math.Max(2.0, Math.Min(double_, double_2) * 0.06);
			}
			num = num3;
			num2 = num3;
		}
		if (!(num > 0.0))
		{
			num = Math.Max(4.0, Math.Min(double_, double_2) * 0.06);
		}
		if (num2 <= 0.0)
		{
			num2 = Math.Max(5.0, Math.Min(double_, double_2) * 0.08);
		}
		steelStairProfileReference.SectionKind = value;
		steelStairProfileReference.SectionWidthMm = double_;
		steelStairProfileReference.SectionHeightMm = double_2;
		steelStairProfileReference.WebThicknessMm = Math.Min(num, double_ * 0.45);
		steelStairProfileReference.FlangeThicknessMm = Math.Min(num2, double_2 * 0.45);
		return steelStairProfileReference;
	}

	private static double m5FedotIWl8(double double_0, double double_1)
	{
		if (!(double_0 <= 1E-06))
		{
			return double_0;
		}
		return double_1;
	}

	private static double doQedk6UlhI(object object_1, string string_0)
	{
		try
		{
			PropertyInfo property = object_1.GetType().GetProperty(string_0, BindingFlags.Instance | BindingFlags.Public);
			if (property == null || property.PropertyType != typeof(double))
			{
				return 0.0;
			}
			double num = (double)property.GetValue(object_1, null);
			return (num <= 1E-09) ? 0.0 : UnitUtils.ConvertFromInternalUnits(num, UnitTypeId.Millimeters);
		}
		catch
		{
			return 0.0;
		}
	}

	private static double jaDedAG9rN4(Element element_0, BuiltInParameter builtInParameter_0, double double_0)
	{
		try
		{
			Parameter parameter = element_0?.get_Parameter(builtInParameter_0);
			return (parameter != null && parameter.StorageType == StorageType.Double && !(parameter.AsDouble() <= 1E-09)) ? UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters) : double_0;
		}
		catch
		{
			return double_0;
		}
	}

	private static SteelStairSectionKind? gfyedFRZUY5(string string_0)
	{
		string text = (string_0 ?? string.Empty).ToUpperInvariant();
		if (text.Contains("PIPE") || text.Contains("ROUNDHSS") || text.EndsWith("GENERALR"))
		{
			return SteelStairSectionKind.Pipe;
		}
		if (text.Contains("RECTANGLEHSS") || text.EndsWith("GENERALH"))
		{
			return SteelStairSectionKind.Hollow;
		}
		if (text.Contains("ANGLE") || text.EndsWith("GENERALLA") || text.EndsWith("GENERALL"))
		{
			return SteelStairSectionKind.Angle;
		}
		if (text.Contains("CHANNEL") || text.EndsWith("GENERALU") || text.EndsWith("GENERALC") || text.Contains("LIPPED"))
		{
			return SteelStairSectionKind.Channel;
		}
		if (text.Contains("GENERALI") || text.Contains("IWELDED") || text.Contains("WIDEFLANGE") || text.Contains("IPARALLEL") || text.Contains("ISLOPED"))
		{
			return SteelStairSectionKind.IShape;
		}
		if (text.Contains("RECTANGULARBAR") || text.Contains("CONCRETE") || text.EndsWith("GENERALW") || text.EndsWith("GENERALF"))
		{
			return SteelStairSectionKind.Rectangle;
		}
		return null;
	}

	public static SteelStairSectionKind gePedYOMTTc(object object_1)
	{
		string text = ((string)(object_1 ?? string.Empty)).ToUpperInvariant();
		if (text.Contains("CHS") || text.Contains("PIPE") || text.Contains("ỐNG") || text.Contains("ONG TRON") || text.Contains("ROUND"))
		{
			return SteelStairSectionKind.Pipe;
		}
		if (text.Contains("SHS") || text.Contains("RHS") || text.Contains("HSS") || text.Contains("HOLLOW") || text.Contains("BOX") || text.Contains("HỘP") || text.Contains("HOP"))
		{
			return SteelStairSectionKind.Hollow;
		}
		if (Regex.IsMatch(text, "(^|[\\s:_\\-])(UPN|UPE|PFC|C|U)\\s*\\d") || text.Contains("CHANNEL") || text.Contains("C SHAPE") || text.Contains("CHỮ C") || text.Contains("CHU C"))
		{
			return SteelStairSectionKind.Channel;
		}
		if (Regex.IsMatch(text, "(^|[\\s:_\\-])L\\s*\\d") || text.Contains("ANGLE") || text.Contains("GÓC"))
		{
			return SteelStairSectionKind.Angle;
		}
		if (Regex.IsMatch(text, "(^|[\\s:_\\-])(HP|HEA|HEB|HEM|IPE|UB|UC|W|H|I)\\s*\\d") || text.Contains("I SHAPE") || text.Contains("WIDE FLANGE") || text.Contains("H-BEAM") || text.Contains("I-BEAM"))
		{
			return SteelStairSectionKind.IShape;
		}
		return SteelStairSectionKind.Rectangle;
	}

	private static void r1beddwLDKF(object object_1, ref double double_0, ref double double_1)
	{
		Match match = Regex.Match((string)(object_1 ?? string.Empty), "(\\d+(?:[.,]\\d+)?)\\s*[xX×]\\s*(\\d+(?:[.,]\\d+)?)");
		if (match.Success && double.TryParse(match.Groups[1].Value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && double.TryParse(match.Groups[2].Value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
		{
			if (double_1 <= 0.0)
			{
				double_1 = result;
			}
			if (!(double_0 > 0.0))
			{
				double_0 = result2;
			}
		}
	}

	public static ProfileOutline2D Outline(SteelStairProfileReference profile, double openSign = 1.0, double heightOverride = 0.0)
	{
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		ProfileOutline2D profileOutline2D2 = new ProfileOutline2D();
		double num = Math.Max(1.0, profile?.SectionWidthMm ?? 100.0);
		double num2 = ((heightOverride <= 0.0) ? Math.Max(1.0, profile?.SectionHeightMm ?? num) : heightOverride);
		double num3 = kjeedpXSnGi(profile?.WebThicknessMm ?? 0.0, 1.0, num * 0.45, Math.Max(3.0, num * 0.06));
		double num4 = kjeedpXSnGi(profile?.FlangeThicknessMm ?? 0.0, 1.0, num2 * 0.45, Math.Max(4.0, num2 * 0.08));
		double num5 = num / 2.0;
		double num6 = num2 / 2.0;
		double num7 = ((openSign < 0.0) ? (-1.0) : 1.0);
		switch (profile?.SectionKind ?? SteelStairSectionKind.Rectangle)
		{
		case SteelStairSectionKind.Angle:
		{
			double num11 = (0.0 - num5) * num7;
			double num12 = num11 + num3 * num7;
			double num13 = num5 * num7;
			profileOutline2D2.Loops.Add(new List<Point>
			{
				new Point(num11, 0.0 - num6),
				new Point(num13, 0.0 - num6),
				new Point(num13, 0.0 - num6 + num4),
				new Point(num12, 0.0 - num6 + num4),
				new Point(num12, num6),
				new Point(num11, num6)
			});
			break;
		}
		case SteelStairSectionKind.IShape:
			profileOutline2D2.Loops.Add(new List<Point>
			{
				new Point(0.0 - num5, 0.0 - num6),
				new Point(num5, 0.0 - num6),
				new Point(num5, 0.0 - num6 + num4),
				new Point(num3 / 2.0, 0.0 - num6 + num4),
				new Point(num3 / 2.0, num6 - num4),
				new Point(num5, num6 - num4),
				new Point(num5, num6),
				new Point(0.0 - num5, num6),
				new Point(0.0 - num5, num6 - num4),
				new Point((0.0 - num3) / 2.0, num6 - num4),
				new Point((0.0 - num3) / 2.0, 0.0 - num6 + num4),
				new Point(0.0 - num5, 0.0 - num6 + num4)
			});
			break;
		case SteelStairSectionKind.Hollow:
			profileOutline2D2.Loops.Add(Rect(0.0 - num5, 0.0 - num6, num5, num6));
			if (num > 2.0 * num3 && num2 > 2.0 * num3)
			{
				profileOutline2D2.Loops.Add(Rect(0.0 - num5 + num3, 0.0 - num6 + num3, num5 - num3, num6 - num3));
			}
			break;
		case SteelStairSectionKind.Channel:
		{
			double num8 = (0.0 - num5) * num7;
			double num9 = num8 + num3 * num7;
			double num10 = num5 * num7;
			profileOutline2D2.Loops.Add(new List<Point>
			{
				new Point(num8, 0.0 - num6),
				new Point(num10, 0.0 - num6),
				new Point(num10, 0.0 - num6 + num4),
				new Point(num9, 0.0 - num6 + num4),
				new Point(num9, num6 - num4),
				new Point(num10, num6 - num4),
				new Point(num10, num6),
				new Point(num8, num6)
			});
			break;
		}
		default:
			profileOutline2D2.Loops.Add(Rect(0.0 - num5, 0.0 - num6, num5, num6));
			break;
		case SteelStairSectionKind.Pipe:
			profileOutline2D2.OuterRadius = num5;
			profileOutline2D2.InnerRadius = Math.Max(0.0, num5 - num3);
			break;
		}
		return profileOutline2D2;
	}

	private static List<Point> Rect(double minX, double minY, double maxX, double maxY)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		return new List<Point>
		{
			new Point(minX, minY),
			new Point(maxX, minY),
			new Point(maxX, maxY),
			new Point(minX, maxY)
		};
	}

	private static double kjeedpXSnGi(double double_0, double double_1, double double_2, double double_3)
	{
		if (!(double_0 > 1E-06))
		{
			double_0 = double_3;
		}
		if (double_2 < double_1)
		{
			double_2 = double_1;
		}
		return Math.Max(double_1, Math.Min(double_2, double_0));
	}

	public static double xb2edtShMx0(SteelStairProfileReference steelStairProfileReference_0)
	{
		if (steelStairProfileReference_0 != null)
		{
			double num = Math.Max(0.0, steelStairProfileReference_0.SectionWidthMm);
			double num2 = Math.Max(0.0, steelStairProfileReference_0.SectionHeightMm);
			double num3 = Math.Max(0.0, steelStairProfileReference_0.WebThicknessMm);
			double num4 = Math.Max(0.0, steelStairProfileReference_0.FlangeThicknessMm);
			switch (steelStairProfileReference_0.SectionKind)
			{
			case SteelStairSectionKind.Angle:
				return (num + num2 - num3) * num3;
			default:
				return num * num2;
			case SteelStairSectionKind.IShape:
			case SteelStairSectionKind.Channel:
				return 2.0 * num * num4 + Math.Max(0.0, num2 - 2.0 * num4) * num3;
			case SteelStairSectionKind.Hollow:
				return Math.Max(0.0, num * num2 - Math.Max(0.0, num - 2.0 * num3) * Math.Max(0.0, num2 - 2.0 * num3));
			case SteelStairSectionKind.Pipe:
			{
				double num5 = num / 2.0;
				double num6 = Math.Max(0.0, num5 - num3);
				return Math.PI * (num5 * num5 - num6 * num6);
			}
			}
		}
		return 0.0;
	}

	public static double NYmedznK9HE(SteelStairProfileReference steelStairProfileReference_0)
	{
		return xb2edtShMx0(steelStairProfileReference_0) * 1E-06 * 7850.0;
	}

	public static double yOlepVSxMkA(double double_0, double double_1, double double_2)
	{
		return Math.Max(0.0, double_0) * Math.Max(0.0, double_1) * Math.Max(0.0, double_2) * 1E-09 * 7850.0;
	}

	public static string ShortName(SteelStairProfileReference profile)
	{
		if (profile == null)
		{
			return string.Empty;
		}
		if (!string.IsNullOrWhiteSpace(profile.TypeName))
		{
			return profile.TypeName.Trim();
		}
		return profile.ToString();
	}

	internal static bool Iqa4T6QRGePmjkf9xZHK()
	{
		return Dq4vGGQRBCbpNBC3slGP == null;
	}
}
