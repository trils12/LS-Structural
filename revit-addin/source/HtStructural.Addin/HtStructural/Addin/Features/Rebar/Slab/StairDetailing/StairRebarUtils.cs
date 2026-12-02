using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public static class StairRebarUtils
{
	private static readonly Dictionary<string, Color> dqBntjgtO8B;

	internal static object D9mKh8wsemSx74pcmJj0;

	public static void MDAntLNpI1g(Document document_0, object object_1)
	{
		View activeView = document_0.ActiveView;
		if (activeView is View3D view)
		{
			try
			{
				((Rebar)object_1).SetUnobscuredInView((View)view, true);
			}
			catch
			{
			}
			Color color = clwntCG1DVl(((Element)object_1).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER).AsValueString());
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			overrideGraphicSettings.SetProjectionLineColor(color);
			FillPatternElement fillPatternElement = new FilteredElementCollector(document_0).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement fp) => fp.GetFillPattern().IsSolidFill);
			if (fillPatternElement != null)
			{
				overrideGraphicSettings.SetSurfaceForegroundPatternId(fillPatternElement.Id);
				overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
			}
			activeView.SetElementOverrides(((Element)object_1).Id, overrideGraphicSettings);
		}
	}

	public static Color clwntCG1DVl(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return new Color(128, 128, 128);
		}
		if (!dqBntjgtO8B.ContainsKey(string_0))
		{
			Random random = new Random(string_0.GetHashCode());
			dqBntjgtO8B[string_0] = new Color((byte)random.Next(50, 230), (byte)random.Next(50, 230), (byte)random.Next(50, 230));
		}
		return dqBntjgtO8B[string_0];
	}

	public static double uegntidW0Fn(object object_1)
	{
		if (object_1 != null)
		{
			Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
			if (parameter == null || !parameter.HasValue)
			{
				try
				{
					return ((RebarBarType)object_1).BarNominalDiameter * 304.8;
				}
				catch
				{
				}
				return 0.0;
			}
			return parameter.AsDouble() * 304.8;
		}
		return 0.0;
	}

	public static double oZAnteLNVcf(object object_1, double double_0 = 0.033)
	{
		if (object_1 == null)
		{
			return double_0;
		}
		Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
		if (parameter == null || !parameter.HasValue || !(parameter.AsDouble() > 0.0001))
		{
			try
			{
				if (!(((RebarBarType)object_1).BarNominalDiameter <= 0.0001))
				{
					return ((RebarBarType)object_1).BarNominalDiameter;
				}
			}
			catch
			{
			}
			return double_0;
		}
		return parameter.AsDouble();
	}

	public static double? gE0ntlK7NHK(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			Match match = Regex.Match(string_0, "(?:[dDØø]|phi|Phi)\\s*(\\d+(?:\\.\\d+)?)", RegexOptions.IgnoreCase);
			if (!match.Success || !double.TryParse(match.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				Match match2 = Regex.Match(string_0.Trim(), "^(\\d+(?:\\.\\d+)?)\\s*(?:mm)?$", RegexOptions.IgnoreCase);
				if (!match2.Success || !double.TryParse(match2.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
				{
					MatchCollection matchCollection = Regex.Matches(string_0, "\\b(\\d+(?:\\.\\d+)?)\\b");
					if (matchCollection.Count <= 0 || !double.TryParse(matchCollection[matchCollection.Count - 1].Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result3))
					{
						return null;
					}
					return result3;
				}
				return result2;
			}
			return result;
		}
		return null;
	}

	public static RebarBarType qolntMdKUT6(Document document_0, string string_0)
	{
		if (document_0 == null || string.IsNullOrWhiteSpace(string_0))
		{
			return null;
		}
		List<RebarBarType> source = new FilteredElementCollector(document_0).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		if (source.Any())
		{
			RebarBarType rebarBarType = source.FirstOrDefault((RebarBarType r) => string.Equals(r.Name, string_0, StringComparison.OrdinalIgnoreCase));
			if (rebarBarType == null)
			{
				double? num = gE0ntlK7NHK(string_0);
				if (num.HasValue && !(num.Value <= 0.0))
				{
					double HcE3sT7I5Vo = num.Value;
					List<RebarBarType> source2 = source.Where((RebarBarType r) => Math.Abs(uegntidW0Fn(r) - HcE3sT7I5Vo) < 0.35).ToList();
					if (source2.Any())
					{
						RebarBarType rebarBarType2 = source2.FirstOrDefault((RebarBarType r) => r.Name.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf(r.Name, StringComparison.OrdinalIgnoreCase) >= 0);
						if (rebarBarType2 == null)
						{
							string F693sZNsqeJ = $"{(int)Math.Round(HcE3sT7I5Vo)}";
							RebarBarType rebarBarType3 = source2.FirstOrDefault((RebarBarType r) => new string(r.Name.Where(char.IsDigit).ToArray()) == F693sZNsqeJ);
							if (rebarBarType3 != null)
							{
								return rebarBarType3;
							}
							return source2.First();
						}
						return rebarBarType2;
					}
					RebarBarType rebarBarType4 = source.OrderBy((RebarBarType r) => Math.Abs(uegntidW0Fn(r) - HcE3sT7I5Vo)).FirstOrDefault();
					if (rebarBarType4 != null && Math.Abs(uegntidW0Fn(rebarBarType4) - HcE3sT7I5Vo) < 1.0)
					{
						return rebarBarType4;
					}
				}
				if (num.HasValue && !(num.Value <= 0.0))
				{
					int value = (int)Math.Round(num.Value);
					string tEt3sRPgbVd = $"\\b[dDØø]?{value}\\b";
					RebarBarType rebarBarType5 = source.FirstOrDefault((RebarBarType r) => Regex.IsMatch(r.Name, tEt3sRPgbVd));
					if (rebarBarType5 != null)
					{
						return rebarBarType5;
					}
				}
				RebarBarType rebarBarType6 = source.FirstOrDefault((RebarBarType r) => r.Name.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0);
				if (rebarBarType6 == null)
				{
					return source.FirstOrDefault();
				}
				return rebarBarType6;
			}
			return rebarBarType;
		}
		return null;
	}

	public static Line Hcjnt9wL6el(Curve curve_0, double double_0, double double_1, XYZ xyz_0, XYZ xyz_1)
	{
		try
		{
			XYZ endPoint = curve_0.GetEndPoint(0);
			XYZ endPoint2 = curve_0.GetEndPoint(1);
			XYZ xYZ = (endPoint2 - endPoint).Normalize().CrossProduct(xyz_1);
			if (xYZ.IsZeroLength())
			{
				xYZ = XYZ.BasisZ;
			}
			xYZ = xYZ.Normalize();
			double num = curve_0.Evaluate(0.5, normalized: true).DotProduct(xyz_0);
			double num2 = xYZ.DotProduct(xyz_0);
			double num3;
			if (num <= double_1)
			{
				num3 = ((num2 <= 0.0) ? (0.0 - double_0) : double_0);
			}
			else
			{
				num3 = ((!(num2 <= 0.0)) ? (0.0 - double_0) : double_0);
			}
			XYZ xYZ2 = xYZ * num3;
			return Line.CreateBound(endPoint + xYZ2, endPoint2 + xYZ2);
		}
		catch
		{
			return null;
		}
	}

	public static List<Curve> TatntxQEIZ5(List<Curve> list_0)
	{
		if (list_0 == null || !list_0.Any())
		{
			return new List<Curve>();
		}
		List<Curve> list = new List<Curve>();
		List<Curve> list2 = new List<Curve>(list_0);
		Curve curve = list2.OrderBy((Curve c) => Math.Min(c.GetEndPoint(0).X, c.GetEndPoint(1).X)).First();
		list2.Remove(curve);
		XYZ endPoint = curve.GetEndPoint(0);
		XYZ endPoint2 = curve.GetEndPoint(1);
		if (!(endPoint.X <= endPoint2.X))
		{
			curve = Line.CreateBound(endPoint2, endPoint);
		}
		list.Add(curve);
		while (list2.Any())
		{
			XYZ b3n3sDX0bCh = list.Last().GetEndPoint(1);
			Curve curve2 = list2.OrderBy((Curve c) => Math.Min(c.GetEndPoint(0).DistanceTo(b3n3sDX0bCh), c.GetEndPoint(1).DistanceTo(b3n3sDX0bCh))).FirstOrDefault();
			if (curve2 == null)
			{
				break;
			}
			if (!(curve2.GetEndPoint(0).DistanceTo(b3n3sDX0bCh) <= curve2.GetEndPoint(1).DistanceTo(b3n3sDX0bCh)))
			{
				curve2 = Line.CreateBound(curve2.GetEndPoint(1), curve2.GetEndPoint(0));
			}
			if (curve2.GetEndPoint(0).DistanceTo(b3n3sDX0bCh) > 1.0)
			{
				break;
			}
			list.Add(curve2);
			list2.Remove(curve2);
		}
		return list;
	}

	public static void cxBntmJcGYd(Document document_0, Element element_0, string string_0, string string_1, bool bool_0 = true)
	{
		if (element_0 != null)
		{
			element_0.LookupParameter("Partition")?.Set(string_0);
			element_0.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(string_1);
			if (bool_0)
			{
				MDAntLNpI1g(document_0, element_0);
			}
		}
	}

	static StairRebarUtils()
	{
		dqBntjgtO8B = new Dictionary<string, Color>();
	}

	internal static bool jXYpSswslfsJU7YrebKT()
	{
		return D9mKh8wsemSx74pcmJj0 == null;
	}
}
