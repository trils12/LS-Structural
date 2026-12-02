using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Unsorted;

namespace HtStructural.Addin.Features.Modeling.RevitToCadBridge.Models;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public static class ColumnDetailExtractor
{
	private sealed class VAjy8vJUJUyw5Ey5IVK4
	{
		public Element Instance;

		public long AsaJUDXOovZ;

		public string aA0JUbxB0SY;

		public long cPdJUvhC5eX;

		public long xuXJUB0WaNs;

		public string StoryName;

		public string lKUJUGyNmuq;

		public XYZ tIkJUhDjFHy;

		public double dn0JUwI23dt;

		public double CZtJUQbBMAY;

		public double hj4JU6uxJER;

		public double JxEJUr9Ck26;

		public double ieXJUXbwAsj;

		public double JZkJU0AlANx;

		public bool L02JU2HikDy;

		public int s2tJUfh03j0 = -1;

		internal static object uXcMIC281enFtFx06jqg;

		internal static bool Y7mI4G287fHJ15m8tCQE()
		{
			return uXcMIC281enFtFx06jqg == null;
		}
	}

	private sealed class VAT44wJUIAeiRYfUIko0
	{
		public double mrwJUyvPeeS;

		public double epMJUS4ItfS;

		public double wH2JUWiRwXs;

		public double UMKJU89n3XA;

		public double KJHJU5Swpj8;

		public double aFnJUuZLhs7;

		public double xGBJU1wIgyr;

		private static object mulK2M28qIb1eGbkOErB;

		internal static bool u7lI5s28g7J0Bm2j5lDT()
		{
			return mulK2M28qIb1eGbkOErB == null;
		}
	}

	private sealed class mrWdNJJU7OmNMpTLJiOE
	{
		public int Id;

		public List<VAjy8vJUJUyw5Ey5IVK4> Segments = new List<VAjy8vJUJUyw5Ey5IVK4>();

		private static object yeYwqm28KmOmwaTrERg7;

		internal static bool ITtH9228EERFla4lgA0t()
		{
			return yeYwqm28KmOmwaTrERg7 == null;
		}
	}

	private sealed class bkSOH0JUO8G3XNfcQLMo
	{
		public double qufJUqQsYMt;

		public double x9rJUgeMkWD;

		public double DiaMm;

		internal static object JPEs3K28okFE0bNaIGqM;

		internal static bool yULkJ828kjhGr2yrEMJx()
		{
			return JPEs3K28okFE0bNaIGqM == null;
		}
	}

	private static readonly object I2TeQTV1nFT;

	private static readonly double[] TJfeQ3SAeGn;

	private static readonly double[] RybeQZVBiFe;

	private static readonly string[] eIteQPG0KdY;

	private static readonly string[] YHDeQRB9nid;

	private static readonly string[] ndoeQJdhE0U;

	private static readonly string[] KDneQDDIbtC;

	private static readonly string[] eMgeQbhWkXm;

	private static readonly Regex j8neQvMaHlU;

	private static readonly Regex KWTeQBwIjxL;

	private static readonly Regex XYCeQGMukI9;

	internal static object GYuO5pQjOT9wl4jxsBeZ;

	public static List<Dictionary<string, object>> UWwewgKugrC(BridgeDocumentContext bridgeDocumentContext_0, BridgeExportOptions bridgeExportOptions_0, ISet<long> iset_0, List<string> list_0)
	{
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		if (bridgeDocumentContext_0 == null || bridgeDocumentContext_0.Doc == null)
		{
			return list;
		}
		list_0 = list_0 ?? new List<string>();
		bridgeExportOptions_0 = bridgeExportOptions_0 ?? new BridgeExportOptions();
		if (bridgeExportOptions_0.Scope != BridgeScopeMode.Selection || (iset_0 != null && iset_0.Count != 0))
		{
			Document doc = bridgeDocumentContext_0.Doc;
			string object_ = Kh8eQx7aP91(bridgeExportOptions_0.ConcreteGrade);
			string object_2 = CXieQmaTbxX(bridgeExportOptions_0.MainSteelGrade, "CB400-V");
			string object_3 = CXieQmaTbxX(bridgeExportOptions_0.StirrupSteelGrade, "CB240-T");
			HashSet<long> hashSet_ = null;
			if (bridgeExportOptions_0.Scope == BridgeScopeMode.SelectedLevels && bridgeExportOptions_0.SelectedLevelIds != null && bridgeExportOptions_0.SelectedLevelIds.Count > 0)
			{
				hashSet_ = new HashSet<long>(bridgeExportOptions_0.SelectedLevelIds);
			}
			IList<Element> list2 = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_StructuralColumns).OfClass(typeof(FamilyInstance)).WhereElementIsNotElementType()
				.ToElements();
			List<VAjy8vJUJUyw5Ey5IVK4> list3 = new List<VAjy8vJUJUyw5Ey5IVK4>();
			double num = double.MaxValue;
			double num2 = double.MinValue;
			using (Options options_ = new Options
			{
				ComputeReferences = false,
				DetailLevel = ViewDetailLevel.Medium,
				IncludeNonVisibleObjects = false
			})
			{
				for (int i = 0; i < list2.Count; i++)
				{
					if (!(list2[i] is FamilyInstance { IsValidObject: not false } familyInstance))
					{
						continue;
					}
					try
					{
						if (bvoewa0ghZe(doc, familyInstance, out var bool_))
						{
							VAjy8vJUJUyw5Ey5IVK4 vAjy8vJUJUyw5Ey5IVK = WPoewEqE3pk(bridgeDocumentContext_0, doc, familyInstance, iset_0, hashSet_, options_);
							if (vAjy8vJUJUyw5Ey5IVK == null)
							{
								continue;
							}
							list3.Add(vAjy8vJUJUyw5Ey5IVK);
							if (vAjy8vJUJUyw5Ey5IVK.L02JU2HikDy)
							{
								if (!(vAjy8vJUJUyw5Ey5IVK.hj4JU6uxJER >= num))
								{
									num = vAjy8vJUJUyw5Ey5IVK.hj4JU6uxJER;
								}
								if (vAjy8vJUJUyw5Ey5IVK.JxEJUr9Ck26 > num2)
								{
									num2 = vAjy8vJUJUyw5Ey5IVK.JxEJUr9Ck26;
								}
							}
							continue;
						}
						if (bool_ && (iset_0 == null || iset_0.Contains(familyInstance.Id.HRlnAakAwKx())))
						{
							list_0.Add("Bo qua cot tron ID " + familyInstance.Id.HRlnAakAwKx().ToString((IFormatProvider?)I2TeQTV1nFT) + " (chi tiet cot hien ho tro tiet dien chu nhat).");
						}
					}
					catch (Exception ex)
					{
						list_0.Add("Bo qua cot ID " + familyInstance.Id.HRlnAakAwKx().ToString((IFormatProvider?)I2TeQTV1nFT) + ": " + ex.Message);
					}
				}
			}
			List<VAjy8vJUJUyw5Ey5IVK4> list4 = new List<VAjy8vJUJUyw5Ey5IVK4>();
			for (int j = 0; j < list3.Count; j++)
			{
				if (list3[j].L02JU2HikDy)
				{
					list4.Add(list3[j]);
				}
			}
			if (list4.Count != 0)
			{
				List<VAT44wJUIAeiRYfUIko0> list_1 = TR8ewolTjvW(bridgeDocumentContext_0, doc, num - 1500.0, num2 + 1000.0);
				List<VAT44wJUIAeiRYfUIko0> list_2 = yhiewktFjP1(bridgeDocumentContext_0, doc, num - 1200.0, num2 + 1000.0);
				List<VAT44wJUIAeiRYfUIko0> list_3 = KFMewAncE1j(bridgeDocumentContext_0, doc, num - 3500.0, num + 1500.0);
				List<mrWdNJJU7OmNMpTLJiOE> list5 = kUwewFpyW6X(list4);
				int int_ = 1;
				HashSet<string> hashSet_2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				for (int k = 0; k < list5.Count; k++)
				{
					mrWdNJJU7OmNMpTLJiOE mrWdNJJU7OmNMpTLJiOE2 = list5[k];
					if (mrWdNJJU7OmNMpTLJiOE2.Segments.Count == 0)
					{
						continue;
					}
					try
					{
						Dictionary<string, object> dictionary = vxDewYkxUL8(bridgeDocumentContext_0, bridgeExportOptions_0, (List<VAjy8vJUJUyw5Ey5IVK4>)(object)mrWdNJJU7OmNMpTLJiOE2, list3, list_1, list_2, list_3, object_, object_2, object_3, hashSet_2, ref int_, list_0);
						if (dictionary != null)
						{
							list.Add(dictionary);
						}
					}
					catch (Exception ex2)
					{
						list_0.Add("Khong the trich xuat cot #" + (k + 1).ToString((IFormatProvider?)I2TeQTV1nFT) + ": " + ex2.Message);
					}
				}
				return list;
			}
			return list;
		}
		return list;
	}

	private static bool bvoewa0ghZe(Document document_0, object object_2, out bool bool_0)
	{
		bool_0 = false;
		if (((Element)object_2).Category == null || ((Element)object_2).Category.Id.HRlnAakAwKx() != -2001330L)
		{
			return false;
		}
		StructuralMaterialType structuralMaterialType = ((FamilyInstance)object_2).StructuralMaterialType;
		object obj;
		if (structuralMaterialType != StructuralMaterialType.Steel && structuralMaterialType != StructuralMaterialType.Wood)
		{
			FamilySymbol symbol = ((FamilyInstance)object_2).Symbol;
			if (symbol != null)
			{
				obj = symbol.FamilyName;
				if (obj != null)
				{
					goto IL_015b;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_015b;
		}
		return false;
		IL_015b:
		string text = ((string?)obj + " " + (((Element)object_2).Name ?? string.Empty)).ToUpperInvariant();
		if (structuralMaterialType == StructuralMaterialType.Concrete || structuralMaterialType == StructuralMaterialType.PrecastConcrete || (text.IndexOf("UC-UNIVERSAL", StringComparison.Ordinal) < 0 && text.IndexOf("WIDE FLANGE", StringComparison.Ordinal) < 0 && text.IndexOf("HOLLOW", StringComparison.Ordinal) < 0 && text.IndexOf("HSS", StringComparison.Ordinal) < 0 && text.IndexOf("PIPE", StringComparison.Ordinal) < 0 && !tvqewKR8uYF(document_0, (Element)object_2)))
		{
			FamilySymbol symbol2 = ((FamilyInstance)object_2).Symbol;
			double num = OkLeQl0Hvis(symbol2, ndoeQJdhE0U, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, BuiltInParameter.FAMILY_WIDTH_PARAM);
			if (!(num > 0.0))
			{
				num = OkLeQl0Hvis((Element)object_2, ndoeQJdhE0U, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, BuiltInParameter.FAMILY_WIDTH_PARAM);
			}
			double num2 = OkLeQl0Hvis(symbol2, KDneQDDIbtC, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, BuiltInParameter.FAMILY_HEIGHT_PARAM);
			if (!(num2 > 0.0))
			{
				num2 = OkLeQl0Hvis((Element)object_2, KDneQDDIbtC, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, BuiltInParameter.FAMILY_HEIGHT_PARAM);
			}
			if (!(num > 0.0) || num2 <= 0.0)
			{
				double num3 = OkLeQl0Hvis(symbol2, eMgeQbhWkXm);
				if (!(num3 > 0.0))
				{
					num3 = OkLeQl0Hvis((Element)object_2, eMgeQbhWkXm);
				}
				if (!(num3 <= 0.0) || text.IndexOf("ROUND", StringComparison.Ordinal) >= 0 || text.IndexOf("CIRCULAR", StringComparison.Ordinal) >= 0 || text.IndexOf("COT TRON", StringComparison.Ordinal) >= 0 || text.IndexOf("CỘT TRÒN", StringComparison.Ordinal) >= 0)
				{
					bool_0 = true;
					return false;
				}
			}
			if (((Element)object_2).Location is LocationCurve locationCurve && locationCurve.Curve != null)
			{
				XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
				XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
				double num4 = Math.Abs(endPoint2.Z - endPoint.Z);
				double num5 = Math.Sqrt((endPoint2.X - endPoint.X) * (endPoint2.X - endPoint.X) + (endPoint2.Y - endPoint.Y) * (endPoint2.Y - endPoint.Y));
				if (num4 < 0.0001 || num5 / num4 > 0.45)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private static bool tvqewKR8uYF(Document document_0, Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
		if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.ElementId && document_0.GetElement(parameter.AsElementId()) is Material material)
		{
			string text = (material.Name ?? string.Empty).ToUpperInvariant();
			string text2 = (material.MaterialClass ?? string.Empty).ToUpperInvariant();
			if (text2.IndexOf("METAL", StringComparison.Ordinal) >= 0 || text2.IndexOf("STEEL", StringComparison.Ordinal) >= 0 || text.IndexOf("STEEL", StringComparison.Ordinal) >= 0 || text.IndexOf("SS400", StringComparison.Ordinal) >= 0 || text.IndexOf("Q345", StringComparison.Ordinal) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private static VAjy8vJUJUyw5Ey5IVK4 WPoewEqE3pk(BridgeDocumentContext bridgeDocumentContext_0, Document document_0, object object_2, ISet<long> iset_0, HashSet<long> hashSet_0, Options options_0)
	{
		long num = ((Element)object_2).Id.HRlnAakAwKx();
		Level level = null;
		Level level2 = null;
		double num2 = double.NaN;
		double num3 = double.NaN;
		Parameter parameter = ((Element)object_2).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM) ?? ((Element)object_2).get_Parameter(BuiltInParameter.SCHEDULE_LEVEL_PARAM);
		if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.ElementId)
		{
			level = document_0.GetElement(parameter.AsElementId()) as Level;
			if (level != null)
			{
				double num4 = ((Element)object_2).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM)?.AsDouble() ?? 0.0;
				num2 = level.Elevation + num4;
			}
		}
		Parameter parameter2 = ((Element)object_2).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM);
		if (parameter2 != null && parameter2.HasValue && parameter2.StorageType == StorageType.ElementId)
		{
			level2 = document_0.GetElement(parameter2.AsElementId()) as Level;
			if (level2 != null)
			{
				double num5 = ((Element)object_2).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM)?.AsDouble() ?? 0.0;
				num3 = level2.Elevation + num5;
			}
		}
		BoundingBoxXYZ boundingBoxXYZ = ((Element)object_2).get_BoundingBox((View)null);
		if (((Element)object_2).Location is LocationCurve locationCurve && locationCurve.Curve != null)
		{
			XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
			XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
			if (double.IsNaN(num2))
			{
				num2 = Math.Min(endPoint.Z, endPoint2.Z);
			}
			if (double.IsNaN(num3))
			{
				num3 = Math.Max(endPoint.Z, endPoint2.Z);
			}
		}
		if (boundingBoxXYZ != null)
		{
			if (double.IsNaN(num2))
			{
				num2 = boundingBoxXYZ.Min.Z;
			}
			if (double.IsNaN(num3) || num3 <= num2 + 0.3)
			{
				num3 = ((!double.IsNaN(num3)) ? Math.Max(num3, boundingBoxXYZ.Max.Z) : boundingBoxXYZ.Max.Z);
			}
		}
		if (double.IsNaN(num2) || double.IsNaN(num3))
		{
			return null;
		}
		if (!(num3 >= num2))
		{
			double num6 = num2;
			num2 = num3;
			num3 = num6;
		}
		double num7 = Math.Round(bridgeDocumentContext_0.Bh7eGwltOY6(num2), 1);
		double num8 = Math.Round(bridgeDocumentContext_0.Bh7eGwltOY6(num3), 1);
		if (num8 - num7 >= 450.0)
		{
			if (level == null)
			{
				level = bridgeDocumentContext_0.TsSeGrC5QYt((Element)object_2);
			}
			long num9 = level?.Id.HRlnAakAwKx() ?? (-1L);
			long num10 = level2?.Id.HRlnAakAwKx() ?? (-1L);
			bool l02JU2HikDy = true;
			if (iset_0 != null && !iset_0.Contains(num))
			{
				l02JU2HikDy = false;
			}
			if (hashSet_0 != null && !hashSet_0.Contains(num9) && !hashSet_0.Contains(num10))
			{
				l02JU2HikDy = false;
			}
			FamilySymbol symbol = ((FamilyInstance)object_2).Symbol;
			double num11 = OkLeQl0Hvis(symbol, ndoeQJdhE0U, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, BuiltInParameter.FAMILY_WIDTH_PARAM);
			if (!(num11 > 0.0))
			{
				num11 = OkLeQl0Hvis((Element)object_2, ndoeQJdhE0U, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, BuiltInParameter.FAMILY_WIDTH_PARAM);
			}
			double num12 = OkLeQl0Hvis(symbol, KDneQDDIbtC, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, BuiltInParameter.FAMILY_HEIGHT_PARAM);
			if (!(num12 > 0.0))
			{
				num12 = OkLeQl0Hvis((Element)object_2, KDneQDDIbtC, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, BuiltInParameter.FAMILY_HEIGHT_PARAM);
			}
			if ((!(num11 > 0.0) || num12 <= 0.0) && symbol != null)
			{
				Match match = j8neQvMaHlU.Match(symbol.Name ?? string.Empty);
				if (match.Success && double.TryParse(match.Groups[1].Value, NumberStyles.Float, (IFormatProvider?)I2TeQTV1nFT, out var result) && double.TryParse(match.Groups[2].Value, NumberStyles.Float, (IFormatProvider?)I2TeQTV1nFT, out var result2))
				{
					if (!(num11 > 0.0))
					{
						num11 = result;
					}
					if (num12 <= 0.0)
					{
						num12 = result2;
					}
				}
			}
			vLSew4fN9Tt((Element)object_2, options_0, out var xyz_, out var bool_, out var double_, out var double_2, out var bool_2);
			if (!bool_2 || (!(num11 <= 0.0) && !(num12 <= 0.0)))
			{
				Transform transform = ((Instance)object_2).GetTransform();
				bool flag = Math.Abs(transform.BasisX.Y) > Math.Abs(transform.BasisX.X);
				double value;
				double value2;
				if (num11 <= 0.0 || !(num12 > 0.0))
				{
					if (double_ <= 80.0 || !(double_2 > 80.0))
					{
						value = 300.0;
						value2 = 300.0;
					}
					else
					{
						value = Math.Round(double_ / 5.0) * 5.0;
						value2 = Math.Round(double_2 / 5.0) * 5.0;
					}
				}
				else
				{
					value = ((!flag) ? num11 : num12);
					value2 = ((!flag) ? num12 : num11);
				}
				value = EyWeQcGZnby(Math.Round(value, 1), 150.0, 3000.0);
				value2 = EyWeQcGZnby(Math.Round(value2, 1), 150.0, 3000.0);
				XYZ xYZ;
				if (bool_)
				{
					xYZ = xyz_;
				}
				else if (((Element)object_2).Location is LocationPoint { Point: not null } locationPoint)
				{
					xYZ = locationPoint.Point;
				}
				else if (((Element)object_2).Location is LocationCurve locationCurve2 && locationCurve2.Curve != null)
				{
					xYZ = 0.5 * (locationCurve2.Curve.GetEndPoint(0) + locationCurve2.Curve.GetEndPoint(1));
				}
				else
				{
					xYZ = ((boundingBoxXYZ != null) ? (0.5 * (boundingBoxXYZ.Min + boundingBoxXYZ.Max)) : transform.Origin);
				}
				bridgeDocumentContext_0.qmmeGQHG1aI(xYZ, out var double_3, out var double_4);
				string storyName;
				if (level != null && !string.IsNullOrWhiteSpace(level.Name))
				{
					storyName = level.Name.Trim();
				}
				else
				{
					storyName = ((level2 != null && !string.IsNullOrWhiteSpace(level2.Name)) ? level2.Name.Trim() : "T1");
				}
				string lKUJUGyNmuq = rD2eQMWwBdt(((Element)object_2).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString());
				return new VAjy8vJUJUyw5Ey5IVK4
				{
					Instance = (Element)object_2,
					AsaJUDXOovZ = num,
					aA0JUbxB0SY = (((Element)object_2).UniqueId ?? num.ToString((IFormatProvider?)I2TeQTV1nFT)),
					cPdJUvhC5eX = num9,
					xuXJUB0WaNs = num10,
					StoryName = storyName,
					lKUJUGyNmuq = lKUJUGyNmuq,
					tIkJUhDjFHy = new XYZ(xYZ.X, xYZ.Y, num2),
					dn0JUwI23dt = Math.Round(double_3, 1),
					CZtJUQbBMAY = Math.Round(double_4, 1),
					hj4JU6uxJER = num7,
					JxEJUr9Ck26 = num8,
					ieXJUXbwAsj = value,
					JZkJU0AlANx = value2,
					L02JU2HikDy = l02JU2HikDy
				};
			}
			return null;
		}
		return null;
	}

	private static void vLSew4fN9Tt(Element element_0, Options options_0, out XYZ xyz_0, out bool bool_0, out double double_2, out double double_3, out bool bool_1)
	{
		xyz_0 = XYZ.Zero;
		bool_0 = false;
		double_2 = 0.0;
		double_3 = 0.0;
		bool_1 = false;
		List<IDisposable> list = new List<IDisposable>();
		try
		{
			GeometryElement geometryElement = element_0.get_Geometry(options_0);
			if (geometryElement == null)
			{
				return;
			}
			list.Add(geometryElement);
			double otZJUKBwhgc = double.MaxValue;
			double oE2JUE6XmSY = double.MinValue;
			double Mm6JU4ICBX8 = double.MaxValue;
			double t6NJUoNjANW = double.MinValue;
			double byxJUkY4AM7 = double.MaxValue;
			double BMnJUAo1e9F = double.MinValue;
			int XlBJUFIbApH = 0;
			bool bool_2 = false;
			E0keQi3aqTl(geometryElement, list, (XYZ pt) =>
			{
				if (!(pt.X >= otZJUKBwhgc))
				{
					otZJUKBwhgc = pt.X;
				}
				if (!(pt.X <= oE2JUE6XmSY))
				{
					oE2JUE6XmSY = pt.X;
				}
				if (!(pt.Y >= Mm6JU4ICBX8))
				{
					Mm6JU4ICBX8 = pt.Y;
				}
				if (!(pt.Y <= t6NJUoNjANW))
				{
					t6NJUoNjANW = pt.Y;
				}
				if (!(pt.Z >= byxJUkY4AM7))
				{
					byxJUkY4AM7 = pt.Z;
				}
				if (pt.Z > BMnJUAo1e9F)
				{
					BMnJUAo1e9F = pt.Z;
				}
				XlBJUFIbApH++;
			}, ref bool_2);
			bool_1 = bool_2;
			if (XlBJUFIbApH >= 4)
			{
				xyz_0 = new XYZ(0.5 * (otZJUKBwhgc + oE2JUE6XmSY), 0.5 * (Mm6JU4ICBX8 + t6NJUoNjANW), 0.5 * (byxJUkY4AM7 + BMnJUAo1e9F));
				bool_0 = true;
				double_2 = BridgeDocumentContext.QGVeGvTfyTK(oE2JUE6XmSY - otZJUKBwhgc);
				double_3 = BridgeDocumentContext.QGVeGvTfyTK(t6NJUoNjANW - Mm6JU4ICBX8);
			}
		}
		catch
		{
		}
		finally
		{
			BbHeQeAyShv(list);
		}
	}

	private static List<VAT44wJUIAeiRYfUIko0> TR8ewolTjvW(BridgeDocumentContext bridgeDocumentContext_0, Document document_0, double double_2, double double_3)
	{
		List<VAT44wJUIAeiRYfUIko0> list = new List<VAT44wJUIAeiRYfUIko0>();
		IList<Element> list2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilyInstance)).WhereElementIsNotElementType()
			.ToElements();
		for (int i = 0; i < list2.Count; i++)
		{
			if (!(list2[i] is FamilyInstance { IsValidObject: not false } familyInstance) || !(familyInstance.Location is LocationCurve))
			{
				continue;
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				continue;
			}
			double num = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Max.Z);
			double num2 = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Min.Z);
			if (!(num < double_2) && !(num2 > double_3))
			{
				double num3 = OkLeQl0Hvis(familyInstance.Symbol, new string[7] { "h", "H", "Height", "Depth", "d", "h dầm", "Chiều cao" }, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, BuiltInParameter.FAMILY_HEIGHT_PARAM);
				if (!(num3 > 0.0))
				{
					num3 = OkLeQl0Hvis(familyInstance, new string[5] { "h", "H", "Height", "Depth", "h dầm" }, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, BuiltInParameter.FAMILY_HEIGHT_PARAM);
				}
				if (!(num3 > 0.0))
				{
					num3 = Math.Max(150.0, num - num2);
				}
				list.Add(new VAT44wJUIAeiRYfUIko0
				{
					mrwJUyvPeeS = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Min.X),
					epMJUS4ItfS = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Max.X),
					wH2JUWiRwXs = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Min.Y),
					UMKJU89n3XA = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Max.Y),
					KJHJU5Swpj8 = num2,
					aFnJUuZLhs7 = num,
					xGBJU1wIgyr = EyWeQcGZnby(Math.Round(num3, 0), 100.0, 3500.0)
				});
			}
		}
		return list;
	}

	private static List<VAT44wJUIAeiRYfUIko0> yhiewktFjP1(BridgeDocumentContext bridgeDocumentContext_0, Document document_0, double double_2, double double_3)
	{
		List<VAT44wJUIAeiRYfUIko0> list = new List<VAT44wJUIAeiRYfUIko0>();
		IList<Element> list2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Floors).OfClass(typeof(Floor)).WhereElementIsNotElementType()
			.ToElements();
		for (int i = 0; i < list2.Count; i++)
		{
			if (!(list2[i] is Floor { IsValidObject: not false } floor))
			{
				continue;
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)floor).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				continue;
			}
			double num = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Max.Z);
			double num2 = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Min.Z);
			if (!(num < double_2) && !(num2 > double_3))
			{
				double num3 = 0.0;
				Parameter parameter = ((Element)floor).get_Parameter(BuiltInParameter.FLOOR_ATTR_THICKNESS_PARAM);
				if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
				{
					num3 = BridgeDocumentContext.QGVeGvTfyTK(parameter.AsDouble());
				}
				if (!(num3 > 0.0))
				{
					num3 = Math.Max(100.0, num - num2);
				}
				list.Add(new VAT44wJUIAeiRYfUIko0
				{
					mrwJUyvPeeS = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Min.X),
					epMJUS4ItfS = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Max.X),
					wH2JUWiRwXs = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Min.Y),
					UMKJU89n3XA = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Max.Y),
					KJHJU5Swpj8 = num2,
					aFnJUuZLhs7 = num,
					xGBJU1wIgyr = EyWeQcGZnby(Math.Round(num3, 0), 80.0, 2000.0)
				});
			}
		}
		return list;
	}

	private static List<VAT44wJUIAeiRYfUIko0> KFMewAncE1j(BridgeDocumentContext bridgeDocumentContext_0, Document document_0, double double_2, double double_3)
	{
		List<VAT44wJUIAeiRYfUIko0> list = new List<VAT44wJUIAeiRYfUIko0>();
		IList<Element> list2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements();
		for (int i = 0; i < list2.Count; i++)
		{
			Element element = list2[i];
			if (element == null || !element.IsValidObject)
			{
				continue;
			}
			BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				continue;
			}
			double num = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Max.Z);
			double num2 = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Min.Z);
			if (num < double_2 || num2 > double_3)
			{
				continue;
			}
			double val = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Max.X) - bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Min.X);
			double val2 = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Max.Y) - bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Min.Y);
			double num3 = num - num2;
			if (!(num3 < 200.0))
			{
				double num4 = Math.Max(val, val2);
				if (num4 <= 50.0 || !(num3 / num4 >= 2.5))
				{
					list.Add(new VAT44wJUIAeiRYfUIko0
					{
						mrwJUyvPeeS = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Min.X),
						epMJUS4ItfS = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Max.X),
						wH2JUWiRwXs = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Min.Y),
						UMKJU89n3XA = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Max.Y),
						KJHJU5Swpj8 = num2,
						aFnJUuZLhs7 = num,
						xGBJU1wIgyr = EyWeQcGZnby(Math.Round(num3, 0), 300.0, 5000.0)
					});
				}
			}
		}
		return list;
	}

	private static List<mrWdNJJU7OmNMpTLJiOE> kUwewFpyW6X(List<VAjy8vJUJUyw5Ey5IVK4> list_0)
	{
		List<VAjy8vJUJUyw5Ey5IVK4> list = (from s in list_0
			orderby s.hj4JU6uxJER, Math.Round(s.CZtJUQbBMAY / 100.0), Math.Round(s.dn0JUwI23dt / 100.0)
			select s).ToList();
		List<mrWdNJJU7OmNMpTLJiOE> list2 = new List<mrWdNJJU7OmNMpTLJiOE>();
		for (int num = 0; num < list.Count; num++)
		{
			VAjy8vJUJUyw5Ey5IVK4 vAjy8vJUJUyw5Ey5IVK = list[num];
			mrWdNJJU7OmNMpTLJiOE mrWdNJJU7OmNMpTLJiOE2 = null;
			double num2 = double.MaxValue;
			for (int num3 = 0; num3 < list2.Count; num3++)
			{
				mrWdNJJU7OmNMpTLJiOE mrWdNJJU7OmNMpTLJiOE3 = list2[num3];
				VAjy8vJUJUyw5Ey5IVK4 vAjy8vJUJUyw5Ey5IVK2 = mrWdNJJU7OmNMpTLJiOE3.Segments[mrWdNJJU7OmNMpTLJiOE3.Segments.Count - 1];
				double num4 = vAjy8vJUJUyw5Ey5IVK.hj4JU6uxJER - vAjy8vJUJUyw5Ey5IVK2.JxEJUr9Ck26;
				if (!(num4 >= -350.0) || num4 > 1200.0)
				{
					continue;
				}
				double num5 = Math.Abs(vAjy8vJUJUyw5Ey5IVK.dn0JUwI23dt - vAjy8vJUJUyw5Ey5IVK2.dn0JUwI23dt);
				double num6 = Math.Abs(vAjy8vJUJUyw5Ey5IVK.CZtJUQbBMAY - vAjy8vJUJUyw5Ey5IVK2.CZtJUQbBMAY);
				double val = Math.Max(vAjy8vJUJUyw5Ey5IVK2.ieXJUXbwAsj, vAjy8vJUJUyw5Ey5IVK.ieXJUXbwAsj);
				double val2 = Math.Max(vAjy8vJUJUyw5Ey5IVK2.JZkJU0AlANx, vAjy8vJUJUyw5Ey5IVK.JZkJU0AlANx);
				double num7 = Math.Max(val, val2);
				if (!(num5 > num7) && !(num6 > num7))
				{
					double num8 = num5 + num6 + Math.Abs(num4) * 0.5;
					if (num8 < num2)
					{
						num2 = num8;
						mrWdNJJU7OmNMpTLJiOE2 = mrWdNJJU7OmNMpTLJiOE3;
					}
				}
			}
			if (mrWdNJJU7OmNMpTLJiOE2 == null)
			{
				mrWdNJJU7OmNMpTLJiOE mrWdNJJU7OmNMpTLJiOE4 = new mrWdNJJU7OmNMpTLJiOE
				{
					Id = list2.Count
				};
				vAjy8vJUJUyw5Ey5IVK.s2tJUfh03j0 = mrWdNJJU7OmNMpTLJiOE4.Id;
				mrWdNJJU7OmNMpTLJiOE4.Segments.Add(vAjy8vJUJUyw5Ey5IVK);
				list2.Add(mrWdNJJU7OmNMpTLJiOE4);
			}
			else
			{
				vAjy8vJUJUyw5Ey5IVK.s2tJUfh03j0 = mrWdNJJU7OmNMpTLJiOE2.Id;
				mrWdNJJU7OmNMpTLJiOE2.Segments.Add(vAjy8vJUJUyw5Ey5IVK);
			}
		}
		return (from st in list2
			orderby Math.Round(st.Segments[0].CZtJUQbBMAY / 200.0), Math.Round(st.Segments[0].dn0JUwI23dt / 200.0)
			select st).ToList();
	}

	private static Dictionary<string, object> vxDewYkxUL8(BridgeDocumentContext bridgeDocumentContext_0, BridgeExportOptions bridgeExportOptions_0, List<VAjy8vJUJUyw5Ey5IVK4> list_0, List<VAjy8vJUJUyw5Ey5IVK4> list_1, List<VAT44wJUIAeiRYfUIko0> list_2, List<VAT44wJUIAeiRYfUIko0> list_3, List<VAT44wJUIAeiRYfUIko0> list_4, object object_2, object object_3, object object_4, HashSet<string> hashSet_0, ref int int_0, List<string> list_5)
	{
		((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Segments.Sort((VAjy8vJUJUyw5Ey5IVK4 a, VAjy8vJUJUyw5Ey5IVK4 b) => a.hj4JU6uxJER.CompareTo(b.hj4JU6uxJER));
		VAjy8vJUJUyw5Ey5IVK4 vAjy8vJUJUyw5Ey5IVK = ((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Segments[0];
		VAjy8vJUJUyw5Ey5IVK4 object_5 = ((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Segments[((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Segments.Count - 1];
		string text = E5PeQCXbpFG(((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Segments);
		string value = CtoeQ9AJj2D(string.IsNullOrWhiteSpace(text) ? ("C" + int_0++.ToString((IFormatProvider?)I2TeQTV1nFT)) : text, hashSet_0);
		List<string> list = new List<string>(((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Segments.Count);
		for (int num = 0; num < ((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Segments.Count; num++)
		{
			list.Add(((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Segments[num].aA0JUbxB0SY);
		}
		list.Sort(StringComparer.Ordinal);
		Guid guid = BridgeDocumentContext.j6QeG6XvvT7("COL:" + bridgeDocumentContext_0.DocumentKey + ":" + string.Join("|", list));
		bridgeDocumentContext_0.T4heGXEjl4o(vAjy8vJUJUyw5Ey5IVK.tIkJUhDjFHy, out var string_, out var double_, out var string_2, out var double_2);
		double num2 = Math.Round(vAjy8vJUJUyw5Ey5IVK.dn0JUwI23dt - double_, 1);
		double num3 = Math.Round(vAjy8vJUJUyw5Ey5IVK.CZtJUQbBMAY - double_2, 1);
		sSZewp5W4S7(vAjy8vJUJUyw5Ey5IVK, list_4, list_2, list_3, out var string_3, out var double_3);
		string value2 = ((!yv1ewt8p3IN(object_5, ((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Id, list_1)) ? "Roof" : "Continue");
		List<object> list2 = new List<object>(((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Segments.Count);
		double num4 = 0.0;
		for (int num5 = 0; num5 < ((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Segments.Count; num5++)
		{
			VAjy8vJUJUyw5Ey5IVK4 vAjy8vJUJUyw5Ey5IVK2 = ((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Segments[num5];
			double num6 = ((num5 != 0) ? num4 : Math.Round(vAjy8vJUJUyw5Ey5IVK2.hj4JU6uxJER, 1));
			double val = Math.Round(vAjy8vJUJUyw5Ey5IVK2.JxEJUr9Ck26, 1);
			double num7 = Math.Round(Math.Max(num6 + 600.0, val) - num6, 1);
			num4 = num6 + num7;
			double num8 = ((num5 != 0) ? Math.Round(vAjy8vJUJUyw5Ey5IVK2.dn0JUwI23dt - ((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Segments[num5 - 1].dn0JUwI23dt, 1) : 0.0);
			double num9 = ((num5 != 0) ? Math.Round(vAjy8vJUJUyw5Ey5IVK2.CZtJUQbBMAY - ((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Segments[num5 - 1].CZtJUQbBMAY, 1) : 0.0);
			double value3 = fHuewdQARsg(vAjy8vJUJUyw5Ey5IVK2, num4, list_2, list_3);
			double num10 = Math.Max(0.0, Math.Min(Math.Round(value3, 0), num7 - 400.0));
			double num11 = EyWeQcGZnby(Math.Round(vAjy8vJUJUyw5Ey5IVK2.ieXJUXbwAsj, 1), 150.0, 3000.0);
			double num12 = EyWeQcGZnby(Math.Round(vAjy8vJUJUyw5Ey5IVK2.JZkJU0AlANx, 1), 150.0, 3000.0);
			ePJewz8fdwX(num11, num12, out var int_1, out var int_2, out var double_4, out var double_5, out var string_4, out var double_6, out var double_7, out var double_8);
			if (bridgeExportOptions_0.RebarMode == BridgeRebarSourceMode.PreferRevit3DRebar && !kd4eQVnTrwe(bridgeDocumentContext_0, (Element)(object)vAjy8vJUJUyw5Ey5IVK2, num11, num12, ref int_1, ref int_2, ref double_4, ref double_5, ref string_4, ref double_6, ref double_7, ref double_8))
			{
				W0JeQHxoXkg(vAjy8vJUJUyw5Ey5IVK2.Instance, ref int_1, ref int_2, ref double_4, ref double_5, ref double_6, ref double_7, ref double_8);
			}
			int_1 = Math.Max(2, Math.Min(20, int_1));
			int_2 = Math.Max(2, Math.Min(20, int_2));
			double_4 = UGieQjuyitr(double_4, TJfeQ3SAeGn);
			double_5 = UGieQjuyitr(double_5, TJfeQ3SAeGn);
			double_6 = UGieQjuyitr(double_6, RybeQZVBiFe);
			double_7 = EyWeQcGZnby(MIOeQN1th8Q(double_7), 50.0, 300.0);
			double_8 = EyWeQcGZnby(MIOeQN1th8Q(double_8), double_7, 400.0);
			string_4 = YVgeQLCBGmI(string_4, int_1, int_2);
			string value4 = (string.IsNullOrWhiteSpace(vAjy8vJUJUyw5Ey5IVK2.StoryName) ? ("T" + (num5 + 1).ToString((IFormatProvider?)I2TeQTV1nFT)) : vAjy8vJUJUyw5Ey5IVK2.StoryName);
			list2.Add(new Dictionary<string, object>
			{
				["name"] = value4,
				["bottomLevel"] = num6,
				["height"] = num7,
				["b"] = num11,
				["h"] = num12,
				["offsetX"] = num8,
				["offsetY"] = num9,
				["beamDepthTop"] = num10,
				["nx"] = (double)int_1,
				["ny"] = (double)int_2,
				["diaCorner"] = double_4,
				["diaMid"] = double_5,
				["tiePattern"] = string_4,
				["tieDia"] = double_6,
				["tieDense"] = double_7,
				["tieNormal"] = double_8,
				["tieLayout"] = null
			});
		}
		List<object> list3 = new List<object>(((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Segments.Count);
		HashSet<long> hashSet = new HashSet<long>();
		for (int num13 = 0; num13 < ((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Segments.Count; num13++)
		{
			long asaJUDXOovZ = ((mrWdNJJU7OmNMpTLJiOE)(object)list_0).Segments[num13].AsaJUDXOovZ;
			if (asaJUDXOovZ > 0L && hashSet.Add(asaJUDXOovZ))
			{
				list3.Add(asaJUDXOovZ);
			}
		}
		return new Dictionary<string, object>
		{
			["kind"] = "Column",
			["id"] = guid.ToString(),
			["mark"] = value,
			["count"] = 1.0,
			["gx"] = num2,
			["gy"] = num3,
			["gridXName"] = (string.IsNullOrWhiteSpace(string_) ? "1" : string_),
			["gridYName"] = (string.IsNullOrWhiteSpace(string_2) ? "A" : string_2),
			["gridOffsetX"] = Math.Round(double_, 1),
			["gridOffsetY"] = Math.Round(double_2, 1),
			["concrete"] = object_2,
			["mainSteel"] = object_3,
			["tieSteel"] = object_4,
			["cover"] = null,
			["baseKind"] = string_3,
			["baseDepth"] = double_3,
			["topKind"] = value2,
			["spliceMode"] = null,
			["footingDowelOutward"] = null,
			["tiesInBeamJoint"] = null,
			["stories"] = list2,
			["centerXMm"] = vAjy8vJUJUyw5Ey5IVK.dn0JUwI23dt,
			["centerYMm"] = vAjy8vJUJUyw5Ey5IVK.CZtJUQbBMAY,
			["bottomZMm"] = vAjy8vJUJUyw5Ey5IVK.hj4JU6uxJER,
			["revitBottomElementIds"] = new List<object> { vAjy8vJUJUyw5Ey5IVK.AsaJUDXOovZ },
			["sourceRevitIds"] = list3
		};
	}

	private static double fHuewdQARsg(object object_2, double double_2, List<VAT44wJUIAeiRYfUIko0> list_0, List<VAT44wJUIAeiRYfUIko0> list_1)
	{
		double num = ((VAjy8vJUJUyw5Ey5IVK4)object_2).dn0JUwI23dt - 0.5 * ((VAjy8vJUJUyw5Ey5IVK4)object_2).ieXJUXbwAsj - 180.0;
		double num2 = ((VAjy8vJUJUyw5Ey5IVK4)object_2).dn0JUwI23dt + 0.5 * ((VAjy8vJUJUyw5Ey5IVK4)object_2).ieXJUXbwAsj + 180.0;
		double num3 = ((VAjy8vJUJUyw5Ey5IVK4)object_2).CZtJUQbBMAY - 0.5 * ((VAjy8vJUJUyw5Ey5IVK4)object_2).JZkJU0AlANx - 180.0;
		double num4 = ((VAjy8vJUJUyw5Ey5IVK4)object_2).CZtJUQbBMAY + 0.5 * ((VAjy8vJUJUyw5Ey5IVK4)object_2).JZkJU0AlANx + 180.0;
		double num5 = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			VAT44wJUIAeiRYfUIko0 vAT44wJUIAeiRYfUIko = list_0[i];
			if (vAT44wJUIAeiRYfUIko.epMJUS4ItfS >= num && !(vAT44wJUIAeiRYfUIko.mrwJUyvPeeS > num2) && !(vAT44wJUIAeiRYfUIko.UMKJU89n3XA < num3) && !(vAT44wJUIAeiRYfUIko.wH2JUWiRwXs > num4) && vAT44wJUIAeiRYfUIko.aFnJUuZLhs7 >= double_2 - 450.0 && vAT44wJUIAeiRYfUIko.aFnJUuZLhs7 <= double_2 + 350.0 && vAT44wJUIAeiRYfUIko.xGBJU1wIgyr > num5)
			{
				num5 = vAT44wJUIAeiRYfUIko.xGBJU1wIgyr;
			}
		}
		if (num5 <= 0.0)
		{
			for (int j = 0; j < list_1.Count; j++)
			{
				VAT44wJUIAeiRYfUIko0 vAT44wJUIAeiRYfUIko2 = list_1[j];
				if (vAT44wJUIAeiRYfUIko2.epMJUS4ItfS >= num && !(vAT44wJUIAeiRYfUIko2.mrwJUyvPeeS > num2) && !(vAT44wJUIAeiRYfUIko2.UMKJU89n3XA < num3) && !(vAT44wJUIAeiRYfUIko2.wH2JUWiRwXs > num4) && vAT44wJUIAeiRYfUIko2.aFnJUuZLhs7 >= double_2 - 350.0 && vAT44wJUIAeiRYfUIko2.aFnJUuZLhs7 <= double_2 + 350.0 && vAT44wJUIAeiRYfUIko2.xGBJU1wIgyr > num5)
				{
					num5 = vAT44wJUIAeiRYfUIko2.xGBJU1wIgyr;
				}
			}
			return num5;
		}
		return num5;
	}

	private static void sSZewp5W4S7(object object_2, List<VAT44wJUIAeiRYfUIko0> list_0, List<VAT44wJUIAeiRYfUIko0> list_1, List<VAT44wJUIAeiRYfUIko0> list_2, out string string_5, out double double_2)
	{
		double num = ((VAjy8vJUJUyw5Ey5IVK4)object_2).dn0JUwI23dt - 0.5 * ((VAjy8vJUJUyw5Ey5IVK4)object_2).ieXJUXbwAsj - 220.0;
		double num2 = ((VAjy8vJUJUyw5Ey5IVK4)object_2).dn0JUwI23dt + 0.5 * ((VAjy8vJUJUyw5Ey5IVK4)object_2).ieXJUXbwAsj + 220.0;
		double num3 = ((VAjy8vJUJUyw5Ey5IVK4)object_2).CZtJUQbBMAY - 0.5 * ((VAjy8vJUJUyw5Ey5IVK4)object_2).JZkJU0AlANx - 220.0;
		double num4 = ((VAjy8vJUJUyw5Ey5IVK4)object_2).CZtJUQbBMAY + 0.5 * ((VAjy8vJUJUyw5Ey5IVK4)object_2).JZkJU0AlANx + 220.0;
		double hj4JU6uxJER = ((VAjy8vJUJUyw5Ey5IVK4)object_2).hj4JU6uxJER;
		double num5 = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			VAT44wJUIAeiRYfUIko0 vAT44wJUIAeiRYfUIko = list_0[i];
			if (vAT44wJUIAeiRYfUIko.epMJUS4ItfS >= num && !(vAT44wJUIAeiRYfUIko.mrwJUyvPeeS > num2) && !(vAT44wJUIAeiRYfUIko.UMKJU89n3XA < num3) && !(vAT44wJUIAeiRYfUIko.wH2JUWiRwXs > num4) && vAT44wJUIAeiRYfUIko.aFnJUuZLhs7 >= hj4JU6uxJER - 350.0 && vAT44wJUIAeiRYfUIko.KJHJU5Swpj8 <= hj4JU6uxJER + 350.0 && vAT44wJUIAeiRYfUIko.xGBJU1wIgyr > num5)
			{
				num5 = vAT44wJUIAeiRYfUIko.xGBJU1wIgyr;
			}
		}
		if (num5 <= 0.0)
		{
			double num6 = 0.0;
			for (int j = 0; j < list_1.Count; j++)
			{
				VAT44wJUIAeiRYfUIko0 vAT44wJUIAeiRYfUIko2 = list_1[j];
				if (vAT44wJUIAeiRYfUIko2.epMJUS4ItfS >= num && !(vAT44wJUIAeiRYfUIko2.mrwJUyvPeeS > num2) && !(vAT44wJUIAeiRYfUIko2.UMKJU89n3XA < num3) && !(vAT44wJUIAeiRYfUIko2.wH2JUWiRwXs > num4) && vAT44wJUIAeiRYfUIko2.aFnJUuZLhs7 >= hj4JU6uxJER - 250.0 && vAT44wJUIAeiRYfUIko2.aFnJUuZLhs7 <= hj4JU6uxJER + 350.0 && vAT44wJUIAeiRYfUIko2.KJHJU5Swpj8 < hj4JU6uxJER - 200.0 && vAT44wJUIAeiRYfUIko2.xGBJU1wIgyr > num6)
				{
					num6 = vAT44wJUIAeiRYfUIko2.xGBJU1wIgyr;
				}
			}
			if (num6 <= 0.0)
			{
				double num7 = 0.0;
				for (int k = 0; k < list_2.Count; k++)
				{
					VAT44wJUIAeiRYfUIko0 vAT44wJUIAeiRYfUIko3 = list_2[k];
					if (vAT44wJUIAeiRYfUIko3.epMJUS4ItfS >= num && !(vAT44wJUIAeiRYfUIko3.mrwJUyvPeeS > num2) && !(vAT44wJUIAeiRYfUIko3.UMKJU89n3XA < num3) && !(vAT44wJUIAeiRYfUIko3.wH2JUWiRwXs > num4) && vAT44wJUIAeiRYfUIko3.aFnJUuZLhs7 >= hj4JU6uxJER - 250.0 && vAT44wJUIAeiRYfUIko3.KJHJU5Swpj8 <= hj4JU6uxJER + 250.0 && vAT44wJUIAeiRYfUIko3.xGBJU1wIgyr > num7)
					{
						num7 = vAT44wJUIAeiRYfUIko3.xGBJU1wIgyr;
					}
				}
				if (num7 <= 0.0)
				{
					string_5 = "FromFooting";
					double_2 = 800.0;
				}
				else
				{
					string_5 = ((num7 < 450.0) ? "FromSlab" : "FromFooting");
					double_2 = EyWeQcGZnby(num7, 300.0, 5000.0);
				}
			}
			else
			{
				string_5 = "FromTransferBeam";
				double_2 = EyWeQcGZnby(num6, 300.0, 5000.0);
			}
		}
		else
		{
			string_5 = "FromFooting";
			double_2 = EyWeQcGZnby(num5, 300.0, 5000.0);
		}
	}

	private static bool yv1ewt8p3IN(object object_2, int int_0, List<VAjy8vJUJUyw5Ey5IVK4> list_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			VAjy8vJUJUyw5Ey5IVK4 vAjy8vJUJUyw5Ey5IVK = list_0[i];
			if (vAjy8vJUJUyw5Ey5IVK.s2tJUfh03j0 == int_0 || vAjy8vJUJUyw5Ey5IVK.AsaJUDXOovZ == ((VAjy8vJUJUyw5Ey5IVK4)object_2).AsaJUDXOovZ)
			{
				continue;
			}
			double num = vAjy8vJUJUyw5Ey5IVK.hj4JU6uxJER - ((VAjy8vJUJUyw5Ey5IVK4)object_2).JxEJUr9Ck26;
			if (!(num < -300.0) && !(num > 800.0))
			{
				double num2 = Math.Abs(vAjy8vJUJUyw5Ey5IVK.dn0JUwI23dt - ((VAjy8vJUJUyw5Ey5IVK4)object_2).dn0JUwI23dt);
				double num3 = Math.Abs(vAjy8vJUJUyw5Ey5IVK.CZtJUQbBMAY - ((VAjy8vJUJUyw5Ey5IVK4)object_2).CZtJUQbBMAY);
				double num4 = Math.Max(Math.Max(((VAjy8vJUJUyw5Ey5IVK4)object_2).ieXJUXbwAsj, ((VAjy8vJUJUyw5Ey5IVK4)object_2).JZkJU0AlANx), Math.Max(vAjy8vJUJUyw5Ey5IVK.ieXJUXbwAsj, vAjy8vJUJUyw5Ey5IVK.JZkJU0AlANx));
				if (num2 <= num4 && num3 <= num4)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static void ePJewz8fdwX(double double_2, double double_3, out int int_0, out int int_1, out double double_4, out double double_5, out string string_5, out double double_6, out double double_7, out double double_8)
	{
		int_0 = default;
		int_0 = default;
		ref int reference = ref int_0;
		int num;
		if (double_2 > 300.0)
		{
			if (double_2 > 500.0)
			{
				num = ((double_2 > 750.0) ? 5 : 4);
			}
			else
			{
				num = 3;
			}
		}
		else
		{
			num = 2;
		}
		reference = num;
		int_1 = default;
		int_1 = default;
		ref int reference2 = ref int_1;
		int num2;
		if (double_3 > 300.0)
		{
			if (double_3 > 500.0)
			{
				num2 = ((double_3 > 750.0) ? 5 : 4);
			}
			else
			{
				num2 = 3;
			}
		}
		else
		{
			num2 = 2;
		}
		reference2 = num2;
		double num3 = Math.Max(double_2, double_3);
		double_4 = default;
		double_4 = default;
		ref double reference3 = ref double_4;
		double num4;
		if (num3 > 300.0)
		{
			num4 = ((num3 > 550.0) ? 22.0 : 20.0);
		}
		else
		{
			num4 = 18.0;
		}
		reference3 = num4;
		double_5 = default;
		double_5 = default;
		ref double reference4 = ref double_5;
		double num5;
		if (double_4 < 20.0)
		{
			num5 = double_4;
		}
		else
		{
			num5 = ((Math.Abs(double_4 - 20.0) >= 1E-06) ? 20.0 : 18.0);
		}
		reference4 = num5;
		double_6 = ((double_4 < 25.0) ? 8.0 : 10.0);
		double_7 = 100.0;
		double_8 = 200.0;
		if (int_0 < 4 || int_1 < 4)
		{
			if (int_0 < 3 || int_1 < 3 || int_0 % 2 != 1 || int_1 % 2 != 1 || !(double_2 >= 400.0) || !(double_3 >= 400.0))
			{
				if ((int_0 < 3 || !(double_2 > 350.0)) && (int_1 < 3 || !(double_3 > 350.0)))
				{
					string_5 = "D1";
				}
				else
				{
					string_5 = "D2";
				}
			}
			else
			{
				string_5 = "D3";
			}
		}
		else
		{
			string_5 = "D5";
		}
		string_5 = YVgeQLCBGmI(string_5, int_0, int_1);
	}

	private static bool kd4eQVnTrwe(BridgeDocumentContext bridgeDocumentContext_0, Element element_0, double double_2, double double_3, ref int int_0, ref int int_1, ref double double_4, ref double double_5, ref string string_5, ref double double_6, ref double double_7, ref double double_8)
	{
		Document doc = bridgeDocumentContext_0.Doc;
		RebarHostData rebarHostData = null;
		try
		{
			rebarHostData = RebarHostData.GetRebarHostData(((VAjy8vJUJUyw5Ey5IVK4)(object)element_0).Instance);
		}
		catch
		{
		}
		if (rebarHostData != null)
		{
			IList<Rebar> list = null;
			try
			{
				list = rebarHostData.GetRebarsInHost();
			}
			catch
			{
			}
			if (list == null || list.Count == 0)
			{
				return false;
			}
			List<bkSOH0JUO8G3XNfcQLMo> list2 = new List<bkSOH0JUO8G3XNfcQLMo>();
			List<double> list3 = new List<double>();
			List<double> list4 = new List<double>();
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				Rebar rebar = list[i];
				if (rebar == null || !rebar.IsValidObject)
				{
					continue;
				}
				try
				{
					double num2 = ((!(doc.GetElement(rebar.GetTypeId()) is RebarBarType rebarBarType_)) ? 0.0 : BridgeDocumentContext.QGVeGvTfyTK(rebarBarType_.XyyndMBU1Rg()));
					if (!(num2 > 0.0))
					{
						continue;
					}
					bool flag = false;
					try
					{
						if (doc.GetElement(rebar.GetShapeId()) is RebarShape { RebarStyle: RebarStyle.StirrupTie })
						{
							flag = true;
						}
					}
					catch
					{
					}
					IList<Curve> centerlineCurves = rebar.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
					if (centerlineCurves == null || centerlineCurves.Count == 0)
					{
						continue;
					}
					double num3 = 0.0;
					double num4 = 0.0;
					XYZ xyz_ = XYZ.Zero;
					double num5 = -1.0;
					for (int j = 0; j < centerlineCurves.Count; j++)
					{
						Curve curve = centerlineCurves[j];
						if (!(curve == null))
						{
							XYZ endPoint = curve.GetEndPoint(0);
							XYZ endPoint2 = curve.GetEndPoint(1);
							double num6 = Math.Abs(endPoint2.Z - endPoint.Z);
							double num7 = Math.Sqrt((endPoint2.X - endPoint.X) * (endPoint2.X - endPoint.X) + (endPoint2.Y - endPoint.Y) * (endPoint2.Y - endPoint.Y));
							num3 += num6;
							num4 += num7;
							if (num6 > num5)
							{
								num5 = num6;
								xyz_ = 0.5 * (endPoint + endPoint2);
							}
						}
					}
					if (flag || !(num3 > 2.0 * num4) || BridgeDocumentContext.QGVeGvTfyTK(num5) < 400.0)
					{
						list4.Add(num2);
						double num8 = 0.0;
						if (rebar.LayoutRule == RebarLayoutRule.Single || !(rebar.MaxSpacing > 0.0))
						{
							if (rebar.Quantity > 1)
							{
								BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar).get_BoundingBox((View)null);
								if (boundingBoxXYZ != null)
								{
									double num9 = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Max.Z) - bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Min.Z);
									if (num9 > 50.0)
									{
										num8 = num9 / (double)(rebar.Quantity - 1);
									}
								}
							}
						}
						else
						{
							num8 = BridgeDocumentContext.QGVeGvTfyTK(rebar.MaxSpacing);
						}
						if (!(num8 < 40.0) && num8 <= 450.0)
						{
							list3.Add(num8);
							num++;
						}
					}
					else
					{
						g4XeQnQbhOa(bridgeDocumentContext_0, rebar, xyz_, element_0, num2, list2);
					}
				}
				catch
				{
				}
			}
			bool flag2 = false;
			if (list2.Count >= 4)
			{
				double num10 = 0.5 * double_2;
				double num11 = 0.5 * double_3;
				double num12 = Math.Min(115.0, 0.36 * double_2);
				double num13 = Math.Min(115.0, 0.36 * double_3);
				int num14 = 0;
				int num15 = 0;
				int num16 = 0;
				int num17 = 0;
				List<double> list5 = new List<double>();
				List<double> list6 = new List<double>();
				for (int k = 0; k < list2.Count; k++)
				{
					bkSOH0JUO8G3XNfcQLMo bkSOH0JUO8G3XNfcQLMo2 = list2[k];
					if (Math.Abs(bkSOH0JUO8G3XNfcQLMo2.qufJUqQsYMt) > num10 + 35.0 || Math.Abs(bkSOH0JUO8G3XNfcQLMo2.x9rJUgeMkWD) > num11 + 35.0)
					{
						continue;
					}
					bool flag3 = Math.Abs(bkSOH0JUO8G3XNfcQLMo2.x9rJUgeMkWD - (0.0 - num11)) <= num13;
					bool flag4 = Math.Abs(bkSOH0JUO8G3XNfcQLMo2.x9rJUgeMkWD - num11) <= num13;
					bool flag5 = Math.Abs(bkSOH0JUO8G3XNfcQLMo2.qufJUqQsYMt - (0.0 - num10)) <= num12;
					bool flag6 = Math.Abs(bkSOH0JUO8G3XNfcQLMo2.qufJUqQsYMt - num10) <= num12;
					if (flag3)
					{
						num14++;
					}
					if (flag4)
					{
						num15++;
					}
					if (flag5)
					{
						num16++;
					}
					if (flag6)
					{
						num17++;
					}
					if (!(flag3 | flag4) || !(flag5 | flag6))
					{
						if (flag3 | flag4 | flag5 | flag6)
						{
							list6.Add(bkSOH0JUO8G3XNfcQLMo2.DiaMm);
						}
					}
					else
					{
						list5.Add(bkSOH0JUO8G3XNfcQLMo2.DiaMm);
					}
				}
				int num18 = Math.Max(num14, num15);
				int num19 = Math.Max(num16, num17);
				if (num18 >= 2 && num19 >= 2)
				{
					int_0 = num18;
					int_1 = num19;
					if (list5.Count > 0)
					{
						double_4 = UGieQjuyitr(list5.Max(), TJfeQ3SAeGn);
					}
					double_5 = ((list6.Count <= 0) ? double_4 : UGieQjuyitr(list6.Max(), TJfeQ3SAeGn));
					flag2 = true;
				}
			}
			if (list4.Count > 0)
			{
				double_6 = UGieQjuyitr(list4.Max(), RybeQZVBiFe);
				flag2 = true;
			}
			if (list3.Count > 0)
			{
				double_7 = EyWeQcGZnby(MIOeQN1th8Q(list3.Min()), 50.0, 300.0);
				double_8 = EyWeQcGZnby(MIOeQN1th8Q(list3.Max()), double_7, 400.0);
				flag2 = true;
			}
			if (flag2)
			{
				if (num < 4 || (int_0 < 3 && int_1 < 3))
				{
					Fk6eQUk1qe2(int_0, int_1, double_2, double_3, out string_5);
				}
				else
				{
					string_5 = ((int_0 >= 3 && int_1 >= 3) ? "D5" : "D2");
				}
				string_5 = YVgeQLCBGmI(string_5, int_0, int_1);
			}
			return flag2;
		}
		return false;
	}

	private static void g4XeQnQbhOa(BridgeDocumentContext bridgeDocumentContext_0, object object_2, XYZ xyz_0, object object_3, double double_2, List<bkSOH0JUO8G3XNfcQLMo> list_0)
	{
		int num = Math.Max(1, ((Rebar)object_2).Quantity);
		bridgeDocumentContext_0.qmmeGQHG1aI(xyz_0, out var double_3, out var double_4);
		if (num != 1)
		{
			bool flag = false;
			try
			{
				RebarShapeDrivenAccessor shapeDrivenAccessor = ((Rebar)object_2).GetShapeDrivenAccessor();
				if (shapeDrivenAccessor != null)
				{
					for (int i = 0; i < num; i++)
					{
						Transform barPositionTransform = shapeDrivenAccessor.GetBarPositionTransform(i);
						XYZ xyz_1 = ((barPositionTransform == null) ? xyz_0 : barPositionTransform.OfPoint(xyz_0));
						bridgeDocumentContext_0.qmmeGQHG1aI(xyz_1, out var double_5, out var double_6);
						qHfeQspeE1c(list_0, double_5 - ((VAjy8vJUJUyw5Ey5IVK4)object_3).dn0JUwI23dt, double_6 - ((VAjy8vJUJUyw5Ey5IVK4)object_3).CZtJUQbBMAY, double_2);
					}
					flag = true;
				}
			}
			catch
			{
			}
			if (flag)
			{
				return;
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)object_2).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				qHfeQspeE1c(list_0, double_3 - ((VAjy8vJUJUyw5Ey5IVK4)object_3).dn0JUwI23dt, double_4 - ((VAjy8vJUJUyw5Ey5IVK4)object_3).CZtJUQbBMAY, double_2);
				return;
			}
			double num2 = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Min.X) + 0.5 * double_2;
			double num3 = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Max.X) - 0.5 * double_2;
			double num4 = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Min.Y) + 0.5 * double_2;
			double num5 = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Max.Y) - 0.5 * double_2;
			for (int j = 0; j < num; j++)
			{
				double num6 = ((num <= 1) ? 0.0 : ((double)j / (double)(num - 1)));
				double num7 = num2 + (num3 - num2) * num6;
				double num8 = num4 + (num5 - num4) * num6;
				qHfeQspeE1c(list_0, num7 - ((VAjy8vJUJUyw5Ey5IVK4)object_3).dn0JUwI23dt, num8 - ((VAjy8vJUJUyw5Ey5IVK4)object_3).CZtJUQbBMAY, double_2);
			}
		}
		else
		{
			qHfeQspeE1c(list_0, double_3 - ((VAjy8vJUJUyw5Ey5IVK4)object_3).dn0JUwI23dt, double_4 - ((VAjy8vJUJUyw5Ey5IVK4)object_3).CZtJUQbBMAY, double_2);
		}
	}

	private static void qHfeQspeE1c(List<bkSOH0JUO8G3XNfcQLMo> list_0, double double_2, double double_3, double double_4)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			double num = list_0[i].qufJUqQsYMt - double_2;
			double num2 = list_0[i].x9rJUgeMkWD - double_3;
			if (!(num * num + num2 * num2 > 2704.0))
			{
				if (!(double_4 <= list_0[i].DiaMm))
				{
					list_0[i].DiaMm = double_4;
				}
				return;
			}
		}
		list_0.Add(new bkSOH0JUO8G3XNfcQLMo
		{
			qufJUqQsYMt = double_2,
			x9rJUgeMkWD = double_3,
			DiaMm = double_4
		});
	}

	private static void W0JeQHxoXkg(object object_2, ref int int_0, ref int int_1, ref double double_2, ref double double_3, ref double double_4, ref double double_5, ref double double_6)
	{
		if (object_2 == null)
		{
			return;
		}
		string text = ((Element)object_2).LookupParameter("HT_Cot_ThepChu_B")?.AsString();
		string text2 = ((Element)object_2).LookupParameter("HT_Cot_ThepChu_H")?.AsString();
		if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2))
		{
			Match match = KWTeQBwIjxL.Match(text);
			Match match2 = KWTeQBwIjxL.Match(text2);
			if (match.Success && match2.Success && int.TryParse(match.Groups[1].Value, NumberStyles.Integer, (IFormatProvider?)I2TeQTV1nFT, out var result) && int.TryParse(match2.Groups[1].Value, NumberStyles.Integer, (IFormatProvider?)I2TeQTV1nFT, out var result2) && double.TryParse(match.Groups[2].Value.Replace(',', '.'), NumberStyles.Float, (IFormatProvider?)I2TeQTV1nFT, out var result3) && double.TryParse(match2.Groups[2].Value.Replace(',', '.'), NumberStyles.Float, (IFormatProvider?)I2TeQTV1nFT, out var result4))
			{
				Transform transform = ((Instance)object_2).GetTransform();
				bool flag = Math.Abs(transform.BasisX.Y) > Math.Abs(transform.BasisX.X);
				int_0 = Math.Max(2, flag ? result2 : result);
				int_1 = Math.Max(2, flag ? result : result2);
				double_2 = UGieQjuyitr(Math.Max(result3, result4), TJfeQ3SAeGn);
				double_3 = UGieQjuyitr(Math.Min(result3, result4), TJfeQ3SAeGn);
			}
		}
		string text3 = ((Element)object_2).LookupParameter("HT_Cot_ThepDai_Chinh")?.AsString();
		if (string.IsNullOrWhiteSpace(text3))
		{
			return;
		}
		Match match3 = XYCeQGMukI9.Match(text3);
		if (match3.Success && double.TryParse(match3.Groups[1].Value.Replace(',', '.'), NumberStyles.Float, (IFormatProvider?)I2TeQTV1nFT, out var result5) && double.TryParse(match3.Groups[2].Value.Replace(',', '.'), NumberStyles.Float, (IFormatProvider?)I2TeQTV1nFT, out var result6))
		{
			double result7 = result6;
			if (match3.Groups[3].Success)
			{
				double.TryParse(match3.Groups[3].Value.Replace(',', '.'), NumberStyles.Float, (IFormatProvider?)I2TeQTV1nFT, out result7);
			}
			double_4 = UGieQjuyitr(result5, RybeQZVBiFe);
			double_5 = Math.Min(result6, result7);
			double_6 = Math.Max(result6, result7);
		}
	}

	private static void Fk6eQUk1qe2(int int_0, int int_1, double double_2, double double_3, out string string_5)
	{
		if (int_0 < 4 || int_1 < 4)
		{
			if (int_0 < 3 || int_1 < 3 || int_0 % 2 != 1 || int_1 % 2 != 1 || !(double_2 >= 400.0) || !(double_3 >= 400.0))
			{
				if ((int_0 < 3 || !(double_2 > 350.0)) && (int_1 < 3 || !(double_3 > 350.0)))
				{
					string_5 = "D1";
				}
				else
				{
					string_5 = "D2";
				}
			}
			else
			{
				string_5 = "D3";
			}
		}
		else
		{
			string_5 = "D5";
		}
	}

	private static string YVgeQLCBGmI(object object_2, int int_0, int int_1)
	{
		string text = ((string)(object_2 ?? "D1")).Trim().ToUpperInvariant();
		if (int_0 >= 2 && int_1 >= 2)
		{
			switch (text)
			{
			case "D1":
				return "D1";
			default:
				if (int_0 >= 3 || int_1 >= 3)
				{
					return "D2";
				}
				return "D1";
			case "D4":
				if (int_0 >= 4 || int_1 >= 4)
				{
					return "D4";
				}
				if (int_0 < 3 && int_1 < 3)
				{
					return "D1";
				}
				return "D2";
			case "D3":
				if (int_0 >= 3 && int_1 >= 3 && int_0 % 2 == 1 && int_1 % 2 == 1)
				{
					return "D3";
				}
				if (int_0 >= 3 || int_1 >= 3)
				{
					return "D2";
				}
				return "D1";
			case "D2":
				if (int_0 >= 3 || int_1 >= 3)
				{
					return "D2";
				}
				return "D1";
			case "D5":
				if (int_0 >= 3 && int_1 >= 3)
				{
					return "D5";
				}
				if (int_0 >= 3 || int_1 >= 3)
				{
					return "D2";
				}
				return "D1";
			}
		}
		return "D1";
	}

	private static string E5PeQCXbpFG(List<VAjy8vJUJUyw5Ey5IVK4> list_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			if (!string.IsNullOrWhiteSpace(list_0[i].lKUJUGyNmuq))
			{
				return list_0[i].lKUJUGyNmuq;
			}
		}
		return string.Empty;
	}

	private static void E0keQi3aqTl(object object_2, List<IDisposable> list_0, Action<XYZ> action_0, ref bool bool_0)
	{
		if ((GeometryObject)object_2 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_2)
		{
			if (!(item is Solid solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						list_0.Add(instanceGeometry);
						E0keQi3aqTl(instanceGeometry, list_0, action_0, ref bool_0);
					}
				}
			}
			else
			{
				if (!(solid.Volume > 1E-06))
				{
					continue;
				}
				if (solid.Faces != null)
				{
					foreach (Face face in solid.Faces)
					{
						if (face is CylindricalFace)
						{
							bool_0 = true;
							break;
						}
					}
				}
				if (solid.Edges == null || solid.Edges.Size <= 0)
				{
					continue;
				}
				foreach (Edge edge in solid.Edges)
				{
					using Curve curve = edge.AsCurve();
					if (curve != null)
					{
						action_0(curve.GetEndPoint(0));
						action_0(curve.GetEndPoint(1));
					}
				}
			}
		}
	}

	private static void BbHeQeAyShv(List<IDisposable> list_0)
	{
		if (list_0 == null)
		{
			return;
		}
		for (int num = list_0.Count - 1; num >= 0; num--)
		{
			try
			{
				list_0[num]?.Dispose();
			}
			catch
			{
			}
		}
	}

	private static double OkLeQl0Hvis(Element element_0, object object_2, params BuiltInParameter[] bips)
	{
		if (element_0 != null)
		{
			for (int i = 0; i < bips.Length; i++)
			{
				Parameter parameter = element_0.get_Parameter(bips[i]);
				if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
				{
					double num = BridgeDocumentContext.QGVeGvTfyTK(parameter.AsDouble());
					if (num > 10.0)
					{
						return num;
					}
				}
			}
			for (int j = 0; j < ((Array)object_2).Length; j++)
			{
				Parameter parameter2 = element_0.LookupParameter((string)((object[])object_2)[j]);
				if (parameter2 != null && parameter2.HasValue && parameter2.StorageType == StorageType.Double)
				{
					double num2 = BridgeDocumentContext.QGVeGvTfyTK(parameter2.AsDouble());
					if (num2 > 10.0)
					{
						return num2;
					}
				}
			}
			return 0.0;
		}
		return 0.0;
	}

	private static string rD2eQMWwBdt(string string_5)
	{
		if (!string.IsNullOrWhiteSpace(string_5))
		{
			string text = string_5.Trim();
			switch (text)
			{
			case "-":
			case "--":
			case "---":
			case "?":
				return string.Empty;
			default:
				if (!string.Equals(text, "None", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "Null", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "N/A", StringComparison.OrdinalIgnoreCase))
				{
					return text;
				}
				goto case "-";
			}
		}
		return string.Empty;
	}

	private static string CtoeQ9AJj2D(string string_5, HashSet<string> hashSet_0)
	{
		string text = ((!string.IsNullOrWhiteSpace(string_5)) ? string_5.Trim() : "C1");
		if (!hashSet_0.Add(text))
		{
			int num = 2;
			string text2;
			while (true)
			{
				text2 = text + "." + num.ToString((IFormatProvider?)I2TeQTV1nFT);
				if (hashSet_0.Add(text2))
				{
					break;
				}
				num++;
			}
			return text2;
		}
		return text;
	}

	private static string Kh8eQx7aP91(string string_5)
	{
		if (!string.IsNullOrWhiteSpace(string_5))
		{
			string text = string_5.Trim().ToUpperInvariant().Replace(',', '.');
			int num = text.IndexOfAny(new char[2] { ' ', '(' });
			if (num > 0)
			{
				text = text.Substring(0, num);
			}
			for (int i = 0; i < eIteQPG0KdY.Length; i++)
			{
				if (string.Equals(eIteQPG0KdY[i], text, StringComparison.OrdinalIgnoreCase))
				{
					return eIteQPG0KdY[i];
				}
			}
		}
		return "B25";
	}

	private static string CXieQmaTbxX(string string_5, object object_2)
	{
		if (!string.IsNullOrWhiteSpace(string_5))
		{
			string b = string_5.Trim().ToUpperInvariant().Replace(" ", string.Empty);
			for (int i = 0; i < YHDeQRB9nid.Length; i++)
			{
				if (string.Equals(YHDeQRB9nid[i], b, StringComparison.OrdinalIgnoreCase))
				{
					return YHDeQRB9nid[i];
				}
			}
		}
		return (string)object_2;
	}

	private static double UGieQjuyitr(double double_2, object object_2)
	{
		double result = ((double[])object_2)[0];
		double num = double.MaxValue;
		for (int i = 0; i < ((Array)object_2).Length; i++)
		{
			double num2 = Math.Abs(((double[])object_2)[i] - double_2);
			if (!(num2 >= num))
			{
				num = num2;
				result = ((double[])object_2)[i];
			}
		}
		return result;
	}

	private static double MIOeQN1th8Q(double double_2)
	{
		return Math.Max(10.0, Math.Round(double_2 / 10.0) * 10.0);
	}

	private static double EyWeQcGZnby(double double_2, double double_3, double double_4)
	{
		if (!(double_2 >= double_3))
		{
			return double_3;
		}
		if (double_2 <= double_4)
		{
			return double_2;
		}
		return double_4;
	}

	static ColumnDetailExtractor()
	{
		I2TeQTV1nFT = CultureInfo.InvariantCulture;
		TJfeQ3SAeGn = new double[12]
		{
			10.0, 12.0, 14.0, 16.0, 18.0, 20.0, 22.0, 25.0, 28.0, 32.0,
			36.0, 40.0
		};
		RybeQZVBiFe = new double[6] { 6.0, 8.0, 10.0, 12.0, 14.0, 16.0 };
		eIteQPG0KdY = new string[11]
		{
			"B12.5", "B15", "B20", "B25", "B30", "B35", "B40", "B45", "B50", "B55",
			"B60"
		};
		YHDeQRB9nid = new string[5] { "CB240-T", "CB300-T", "CB300-V", "CB400-V", "CB500-V" };
		ndoeQJdhE0U = new string[9] { "b", "B", "Width", "bf", "w", "b cột", "Bề rộng", "Rộng", "Chiều rộng" };
		KDneQDDIbtC = new string[9] { "h", "H", "Depth", "Height", "d", "h cột", "Chiều cao", "Cao", "Chiều sâu" };
		eMgeQbhWkXm = new string[6] { "Diameter", "D", "d", "Radius", "Đường kính", "Duong kinh" };
		j8neQvMaHlU = new Regex("(?<!\\d)(\\d{2,4})\\s*[xX\\*\\u00D7]\\s*(\\d{2,4})(?!\\d)", RegexOptions.Compiled | RegexOptions.CultureInvariant);
		KWTeQBwIjxL = new Regex("^\\s*(\\d+)\\s*(?:[dDfFØø\\s\\-]\\s*)?(\\d+(?:[.,]\\d+)?)\\s*$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
		XYCeQGMukI9 = new Regex("^\\s*(?:%%[cC]|[dDfFØø])?\\s*(\\d+(?:[.,]\\d+)?)\\s*[aA@sS]\\s*(\\d+(?:[.,]\\d+)?)(?:\\s*/\\s*(\\d+(?:[.,]\\d+)?))?\\s*$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
	}

	internal static bool xgpS2rQjqIbg59EsYLsK()
	{
		return GYuO5pQjOT9wl4jxsBeZ == null;
	}
}
