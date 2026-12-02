using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

using Parameter = Autodesk.Revit.DB.Parameter;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;
using Wall = Autodesk.Revit.DB.Wall;

public static class MongBangRevitHelper
{
	private sealed class XsUbuHR3PIGdihtoyQuh
	{
		public MongBangPlanColumn Item;

		public double E3BR3R6CxZA;

		public double tHxR3JqBOCK;

		public long Ax7R3DTKTcu;

		private static object w9q8Lu2L27QiZulVQi3S;

		internal static bool FvGud92LfOJLfKSCpfpp()
		{
			return w9q8Lu2L27QiZulVQi3S == null;
		}
	}

	private sealed class lJ8m5CR3bNEX95yQkmHk
	{
		public MongBangStripModel Sd0R3vnbI8c;

		public bool ndiR3BHf6iX;

		public double sBxR3G4rVW4;

		public double YT8R3hgdPHl;

		public double N6IR3weBVBj;

		internal static object b7tc2w2LyUBinFvYJDRm;

		internal static bool neErqF2LSb7jMfLoV588()
		{
			return b7tc2w2LyUBinFvYJDRm == null;
		}
	}

	private static readonly string[] HGKiHzyOeE5;

	private static readonly string[] pCIiUVHCACb;

	internal static object pfdWbiwtQ8wXqmMAFxnZ;

	private static double JSZistNK5x3(double double_0)
	{
		return UnitUtils.ConvertFromInternalUnits(double_0, UnitTypeId.Millimeters);
	}

	private static double h8GiszDjR53(double double_0)
	{
		return Math.Round(double_0 / 5.0) * 5.0;
	}

	private static double xlxiHVsMfDt(double double_0, double double_1, double double_2)
	{
		return Math.Max(double_1, Math.Min(double_2, double_0));
	}

	private static bool H9IiHnvr18B(string string_2, string string_3)
	{
		if (string.IsNullOrEmpty(string_2) || string.IsNullOrEmpty(string_3))
		{
			return false;
		}
		return string_2.IndexOf(string_3, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private static FilteredElementCollector zCmiHsMlCg4(Document document_0, bool bool_0)
	{
		if (!bool_0 || document_0.ActiveView == null || document_0.ActiveView is ViewDrafting || document_0.ActiveView is ViewSheet)
		{
			return new FilteredElementCollector(document_0);
		}
		return new FilteredElementCollector(document_0, document_0.ActiveView.Id);
	}

	public static List<MongBangLevelItem> anWiHHIuoru(Document document_0)
	{
		List<MongBangLevelItem> list = new List<MongBangLevelItem>();
		if (document_0 != null)
		{
			try
			{
				foreach (Level item in new FilteredElementCollector(document_0).OfClass(typeof(Level)).WhereElementIsNotElementType().Cast<Level>()
					.ToList())
				{
					if (item != null && item.IsValidObject)
					{
						list.Add(new MongBangLevelItem
						{
							LevelIdValue = item.Id.HRlnAakAwKx(),
							Name = (item.Name ?? string.Empty),
							ElevationMm = Math.Round(JSZistNK5x3(item.Elevation), 1)
						});
					}
				}
				list = list.OrderBy((MongBangLevelItem l) => l.ElevationMm).ToList();
			}
			catch (Exception)
			{
			}
			return list;
		}
		return list;
	}

	private static string gEuiHU1MnLe(Document document_0, Element element_0)
	{
		if (element_0 == null)
		{
			return string.Empty;
		}
		Element obj = ((document_0 != null && element_0.GetTypeId() != ElementId.InvalidElementId) ? document_0.GetElement(element_0.GetTypeId()) : null);
		ElementType obj2 = obj as ElementType;
		object obj3;
		if (obj2 != null)
		{
			obj3 = obj2.FamilyName;
			if (obj3 != null)
			{
				goto IL_0024;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = string.Empty;
		goto IL_0024;
		IL_0033:
		object obj4;
		string text = (string)obj4;
		string text2 = element_0.Name ?? string.Empty;
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj5;
		if (parameter != null)
		{
			obj5 = parameter.AsString();
			if (obj5 != null)
			{
				goto IL_0058;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = string.Empty;
		goto IL_0058;
		IL_0024:
		string text3 = (string)obj3;
		if (obj == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = obj.Name;
			if (obj4 != null)
			{
				goto IL_0033;
			}
		}
		obj4 = string.Empty;
		goto IL_0033;
		IL_0058:
		string text4 = (string)obj5;
		return (text2 + " " + text + " " + text3 + " " + text4).Trim();
	}

	private static bool POViHLfEAJL(string string_2)
	{
		if (string.IsNullOrWhiteSpace(string_2))
		{
			return false;
		}
		string[] array = pCIiUVHCACb;
		int num = 0;
		while (true)
		{
			if (num >= array.Length)
			{
				return Regex.IsMatch(string_2, "(?<![a-zA-Z])MB(?![a-zA-Z])", RegexOptions.IgnoreCase);
			}
			string string_3 = array[num];
			if (H9IiHnvr18B(string_2, string_3))
			{
				break;
			}
			num++;
		}
		return true;
	}

	private static bool zRHiHCpiAnb(object object_1)
	{
		if (!(object_1 is FamilyInstance { StructuralUsage: var structuralUsage }))
		{
			return false;
		}
		if (structuralUsage == StructuralInstanceUsage.Girder || structuralUsage == StructuralInstanceUsage.Joist || structuralUsage == StructuralInstanceUsage.Other)
		{
			return false;
		}
		return structuralUsage != StructuralInstanceUsage.Undefined;
	}

	public static bool JH9iHiVMw4r(Document document_0, Element element_0)
	{
		if (element_0 != null && element_0.IsValidObject && element_0.Category != null)
		{
			if (element_0.Category.Id.HRlnAakAwKx() == -2000011L)
			{
				if (element_0 is Wall)
				{
					Parameter parameter = element_0.get_Parameter(BuiltInParameter.WALL_STRUCTURAL_SIGNIFICANT);
					if (parameter == null || parameter.AsInteger() != 1)
					{
						return false;
					}
					string string_ = gEuiHU1MnLe(document_0, element_0);
					string[] hGKiHzyOeE = HGKiHzyOeE5;
					foreach (string string_2 in hGKiHzyOeE)
					{
						if (H9IiHnvr18B(string_, string_2))
						{
							return false;
						}
					}
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	public static bool fpAiHeu2pfN(Document document_0, Element element_0)
	{
		if (document_0 == null || element_0 == null || !element_0.IsValidObject || element_0.Category == null)
		{
			return false;
		}
		if (element_0 is Floor)
		{
			return false;
		}
		switch (element_0.Category.Id.HRlnAakAwKx())
		{
		case -2001300L:
			return true;
		default:
			return false;
		case -2000011L:
			return JH9iHiVMw4r(document_0, element_0);
		case -2001330L:
			return true;
		case -2001320L:
			if (!zRHiHCpiAnb(element_0))
			{
				return POViHLfEAJL(gEuiHU1MnLe(document_0, element_0));
			}
			return false;
		}
	}

	public static bool pFriHlEbXYT(Document document_0, Element element_0)
	{
		if (document_0 == null || element_0 == null || !element_0.IsValidObject || element_0.Category == null)
		{
			return false;
		}
		if (element_0 is Floor)
		{
			return false;
		}
		return element_0.Category.Id.HRlnAakAwKx() switch
		{
			-2001320L => !zRHiHCpiAnb(element_0), 
			-2000011L => JH9iHiVMw4r(document_0, element_0), 
			-2001330L => true, 
			-2001300L => true, 
			_ => false, 
		};
	}

	public static MongBangPlanData NHSiHMZlOgG(Document document_0, ICollection<ElementId> icollection_0, bool bool_0 = true)
	{
		MongBangPlanData mongBangPlanData2 = new MongBangPlanData();
		if (document_0 == null || icollection_0 == null || icollection_0.Count == 0)
		{
			return mongBangPlanData2;
		}
		HashSet<long> hashSet = new HashSet<long>();
		List<Element> list = new List<Element>();
		List<Element> list2 = new List<Element>();
		List<XsUbuHR3PIGdihtoyQuh> list3 = new List<XsUbuHR3PIGdihtoyQuh>();
		foreach (ElementId item2 in icollection_0)
		{
			if (item2 == null || item2 == ElementId.InvalidElementId)
			{
				continue;
			}
			long item = item2.HRlnAakAwKx();
			if (!hashSet.Add(item))
			{
				continue;
			}
			Element element = document_0.GetElement(item2);
			if (element == null || !element.IsValidObject || element.Category == null || element is Floor)
			{
				continue;
			}
			long num = element.Category.Id.HRlnAakAwKx();
			switch (num)
			{
			case -2001330L:
			case -2000011L:
			{
				bool bool_1;
				if (!(bool_1 = num == -2000011L) || JH9iHiVMw4r(document_0, element))
				{
					BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
					double e3BR3R6CxZA = ((boundingBoxXYZ == null) ? 0.0 : JSZistNK5x3(boundingBoxXYZ.Min.Z));
					double tHxR3JqBOCK = ((boundingBoxXYZ == null) ? 3000.0 : JSZistNK5x3(boundingBoxXYZ.Max.Z));
					MongBangPlanColumn mongBangPlanColumn = cikiH2b7O3U(document_0, element, bool_1, boundingBoxXYZ);
					if (mongBangPlanColumn != null)
					{
						list3.Add(new XsUbuHR3PIGdihtoyQuh
						{
							Item = mongBangPlanColumn,
							E3BR3R6CxZA = e3BR3R6CxZA,
							tHxR3JqBOCK = tHxR3JqBOCK,
							Ax7R3DTKTcu = gbliHa3vFNO(element)
						});
					}
				}
				break;
			}
			case -2001300L:
				list.Add(element);
				break;
			case -2001320L:
				if (!zRHiHCpiAnb(element))
				{
					list2.Add(element);
				}
				break;
			}
		}
		List<lJ8m5CR3bNEX95yQkmHk> list4 = new List<lJ8m5CR3bNEX95yQkmHk>();
		foreach (Element item3 in list)
		{
			if (x52iHIuQosh(document_0, item3))
			{
				w4xiHjgg9Cc(document_0, item3, list4);
			}
		}
		double num2 = ((list4.Count <= 0) ? double.MinValue : list4.Min((lJ8m5CR3bNEX95yQkmHk r) => r.YT8R3hgdPHl));
		double num3 = ((list4.Count <= 0) ? double.MaxValue : list4.Max((lJ8m5CR3bNEX95yQkmHk r) => r.N6IR3weBVBj));
		foreach (Element item4 in list2)
		{
			string string_ = gEuiHU1MnLe(document_0, item4);
			if (H1PiHfx36Mj(string_) && !POViHLfEAJL(string_))
			{
				continue;
			}
			if (list4.Count > 0 && !POViHLfEAJL(string_))
			{
				BoundingBoxXYZ boundingBoxXYZ2 = item4.get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					double num4 = JSZistNK5x3(0.5 * (boundingBoxXYZ2.Min.Z + boundingBoxXYZ2.Max.Z));
					if (num4 < num2 - 800.0 || num4 > num3 + 1200.0)
					{
						continue;
					}
				}
			}
			w4xiHjgg9Cc(document_0, item4, list4);
		}
		le6iHNduofC(document_0, mongBangPlanData2, list4, list3, bool_0, bool_1: false, bool_2: false);
		return mongBangPlanData2;
	}

	public static MongBangPlanData S8piH9YnYSC(Document document_0, long long_0 = 0L, bool bool_0 = false, bool bool_1 = true)
	{
		MongBangPlanData mongBangPlanData2 = new MongBangPlanData();
		if (document_0 == null)
		{
			return mongBangPlanData2;
		}
		Level level = null;
		double double_ = 0.0;
		string text = string.Empty;
		if (long_0 > 0L && document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(long_0)) is Level level2)
		{
			double_ = Math.Round(JSZistNK5x3(level2.Elevation), 1);
			text = level2.Name ?? string.Empty;
		}
		List<MongBangLevelItem> list = anWiHHIuoru(document_0);
		double double_2 = ((list.Count <= 0) ? 0.0 : list[0].ElevationMm);
		List<XsUbuHR3PIGdihtoyQuh> list_ = jkGiHXAGIK0(document_0, long_0, double_, bool_0);
		LogicalOrFilter filter = new LogicalOrFilter(new ElementCategoryFilter(BuiltInCategory.OST_StructuralFoundation), new ElementCategoryFilter(BuiltInCategory.OST_StructuralFraming));
		IList<Element> list2 = zCmiHsMlCg4(document_0, bool_0).WherePasses(filter).WhereElementIsNotElementType().ToElements();
		List<lJ8m5CR3bNEX95yQkmHk> list3 = new List<lJ8m5CR3bNEX95yQkmHk>();
		foreach (Element item in list2)
		{
			if (item != null && item.IsValidObject && oHkiHyhaOrC(document_0, item, long_0, double_, double_2, bool_0) && w4xiHjgg9Cc(document_0, item, list3))
			{
				MongBangStripModel sd0R3vnbI8c = list3[list3.Count - 1].Sd0R3vnbI8c;
				if (string.IsNullOrWhiteSpace(sd0R3vnbI8c.LevelName) && !string.IsNullOrWhiteSpace(text))
				{
					sd0R3vnbI8c.LevelName = text;
				}
			}
		}
		le6iHNduofC(document_0, mongBangPlanData2, list3, list_, bool_1, bool_0, bool_2: true);
		return mongBangPlanData2;
	}

	public static string ofXiHxcmMlP(string string_2)
	{
		if (string.IsNullOrWhiteSpace(string_2))
		{
			return string.Empty;
		}
		string[] value = string_2.Trim().Split(new char[4] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		return string.Join(" ", value).ToUpperInvariant();
	}

	private static string iUkiHmTv1e5(Document document_0, Element element_0)
	{
		if (element_0 == null)
		{
			return string.Empty;
		}
		string text = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
		if (string.IsNullOrWhiteSpace(text))
		{
			if (document_0 != null)
			{
				ElementId typeId = element_0.GetTypeId();
				if (typeId != null && typeId != ElementId.InvalidElementId)
				{
					string text2 = document_0.GetElement(typeId)?.get_Parameter(BuiltInParameter.WINDOW_TYPE_ID)?.AsString();
					if (!string.IsNullOrWhiteSpace(text2))
					{
						return text2.Trim();
					}
				}
			}
			return string.Empty;
		}
		return text.Trim();
	}

	private static bool w4xiHjgg9Cc(Document document_0, Element element_0, List<lJ8m5CR3bNEX95yQkmHk> list_0)
	{
		string text = iUkiHmTv1e5(document_0, element_0);
		bool flag = !string.IsNullOrWhiteSpace(text);
		MongBangStripModel mongBangStripModel = wsUiH3WFEkX(document_0, element_0, null);
		if (mongBangStripModel == null || !(mongBangStripModel.Length >= 150.0))
		{
			return false;
		}
		if (flag)
		{
			mongBangStripModel.StripMark = text;
		}
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		double num = ((boundingBoxXYZ == null) ? 0.0 : JSZistNK5x3(boundingBoxXYZ.Min.Z));
		double num2 = ((boundingBoxXYZ == null) ? 0.0 : JSZistNK5x3(boundingBoxXYZ.Max.Z));
		double sBxR3G4rVW = 0.5 * (num + num2);
		list_0.Add(new lJ8m5CR3bNEX95yQkmHk
		{
			Sd0R3vnbI8c = mongBangStripModel,
			ndiR3BHf6iX = flag,
			sBxR3G4rVW4 = sBxR3G4rVW,
			YT8R3hgdPHl = num,
			N6IR3weBVBj = num2
		});
		return true;
	}

	private static void le6iHNduofC(Document document_0, MongBangPlanData mongBangPlanData_0, List<lJ8m5CR3bNEX95yQkmHk> list_0, List<XsUbuHR3PIGdihtoyQuh> list_1, bool bool_0, bool bool_1, bool bool_2)
	{
		List<XsUbuHR3PIGdihtoyQuh> source = new List<XsUbuHR3PIGdihtoyQuh>();
		if (list_0.Count <= 0 || list_1.Count <= 0)
		{
			if (list_1.Count > 0)
			{
				double qTmR3y9sMdk = list_1.Min((XsUbuHR3PIGdihtoyQuh c) => c.E3BR3R6CxZA);
				source = list_1.Where((XsUbuHR3PIGdihtoyQuh c) => c.E3BR3R6CxZA <= qTmR3y9sMdk + 900.0).ToList();
				source = PNtiH0cUjJd(source, qTmR3y9sMdk);
			}
		}
		else
		{
			double num = list_0.Min((lJ8m5CR3bNEX95yQkmHk r) => r.YT8R3hgdPHl);
			double num2 = list_0.Max((lJ8m5CR3bNEX95yQkmHk r) => r.N6IR3weBVBj);
			double Iv8R32LKunl = num - 800.0;
			double mCBR3foOu3Y = num2 + 900.0;
			source = list_1.Where((XsUbuHR3PIGdihtoyQuh c) => !(c.E3BR3R6CxZA < Iv8R32LKunl) && c.E3BR3R6CxZA <= mCBR3foOu3Y).ToList();
			if (source.Count == 0)
			{
				source = list_1.Where((XsUbuHR3PIGdihtoyQuh c) => !(c.E3BR3R6CxZA > mCBR3foOu3Y) && c.tHxR3JqBOCK >= Iv8R32LKunl).ToList();
			}
			source = PNtiH0cUjJd(source, 0.5 * (num + num2));
		}
		mongBangPlanData_0.Columns = source.Select((XsUbuHR3PIGdihtoyQuh c) => c.Item).ToList();
		List<MongBangStripModel> list = new List<MongBangStripModel>();
		if (!bool_0 || list_0.Count <= 1)
		{
			foreach (lJ8m5CR3bNEX95yQkmHk item in list_0)
			{
				list.Add(item.Sd0R3vnbI8c);
			}
		}
		else
		{
			foreach (List<lJ8m5CR3bNEX95yQkmHk> item2 in WIZiHS7xk0L(list_0))
			{
				if (item2.Count != 1)
				{
					MongBangStripModel mongBangStripModel = fCgiHRIM434(item2.Select((lJ8m5CR3bNEX95yQkmHk g) => g.Sd0R3vnbI8c).ToList(), null);
					if (mongBangStripModel != null)
					{
						list.Add(mongBangStripModel);
					}
				}
				else
				{
					list.Add(item2[0].Sd0R3vnbI8c);
				}
			}
		}
		if (!AE3iH62Rmkj(list, mongBangPlanData_0.Columns, out var double_, out var double_2, out var double_3, out var double_4))
		{
			mongBangPlanData_0.Grids = ((!bool_2) ? new List<MongBangPlanGrid>() : HnXiHhU2glv(document_0, bool_1));
		}
		else
		{
			mongBangPlanData_0.Grids = pAmiHwhZgQw(document_0, double_, double_2, double_3, double_4, 1200.0, bool_1);
		}
		foreach (MongBangStripModel item3 in list)
		{
			oKViHcYERr0(item3, mongBangPlanData_0.Columns, mongBangPlanData_0.Grids);
			item3.AxisLabel = N2liHuw8wyK(item3, mongBangPlanData_0.Grids);
		}
		list = (from s in list
			orderby (!BCYiHg88BgW(s)) ? 1 : 0, (!BCYiHg88BgW(s)) ? (0.5 * (s.StartWorldXMm + s.EndWorldXMm)) : (0.5 * (s.StartWorldYMm + s.EndWorldYMm)), (!BCYiHg88BgW(s)) ? (0.5 * (s.StartWorldYMm + s.EndWorldYMm)) : (0.5 * (s.StartWorldXMm + s.EndWorldXMm))
			select s).ToList();
		Dictionary<long, bool> JQYR36guTaY = new Dictionary<long, bool>();
		foreach (lJ8m5CR3bNEX95yQkmHk item4 in list_0)
		{
			if (item4?.Sd0R3vnbI8c == null)
			{
				continue;
			}
			if (item4.Sd0R3vnbI8c.PrimaryHostId > 0L)
			{
				JQYR36guTaY[item4.Sd0R3vnbI8c.PrimaryHostId] = item4.ndiR3BHf6iX;
			}
			if (item4.Sd0R3vnbI8c.HostElementIds == null)
			{
				continue;
			}
			foreach (long hostElementId in item4.Sd0R3vnbI8c.HostElementIds)
			{
				if (hostElementId > 0L && item4.ndiR3BHf6iX)
				{
					JQYR36guTaY[hostElementId] = true;
				}
			}
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, MongBangStripModel> dictionary = new Dictionary<string, MongBangStripModel>(StringComparer.OrdinalIgnoreCase);
		List<MongBangStripModel> list2 = new List<MongBangStripModel>();
		int num3 = 1;
		bool value = default;
		foreach (MongBangStripModel item5 in list)
		{
			if (item5 == null)
			{
				continue;
			}
			bool num4 = ((item5.PrimaryHostId > 0L && JQYR36guTaY.TryGetValue(item5.PrimaryHostId, out value)) & value) || (item5.HostElementIds != null && item5.HostElementIds.Any((long id) => JQYR36guTaY.TryGetValue(id, out var value3) & value3));
			string text = (item5.StripMark ?? string.Empty).Trim();
			string text2 = ofXiHxcmMlP(text);
			MongBangStripModel value2;
			if (!num4 || string.IsNullOrWhiteSpace(text2))
			{
				string text3;
				do
				{
					text3 = "MB" + num3.ToString(CultureInfo.InvariantCulture);
					num3++;
				}
				while (hashSet.Contains(text3) || dictionary.ContainsKey(ofXiHxcmMlP(text3)));
				hashSet.Add(text3);
				item5.StripMark = text3;
				item5.GroupedInstances = new List<MongBangStripInstance> { MongBangStripInstance.OJgC4iQDVay(item5) };
				item5.StripCount = Math.Max(1, item5.StripCount);
				list2.Add(item5);
			}
			else if (!dictionary.TryGetValue(text2, out value2))
			{
				item5.StripMark = text;
				item5.GroupedInstances = new List<MongBangStripInstance> { MongBangStripInstance.OJgC4iQDVay(item5) };
				item5.StripCount = Math.Max(1, item5.StripCount);
				dictionary[text2] = item5;
				hashSet.Add(text);
				list2.Add(item5);
			}
			else
			{
				value2.W6LC4bJXIyg(item5);
			}
		}
		mongBangPlanData_0.Strips = list2;
		UaFiH18oe2n(mongBangPlanData_0);
	}

	public static void oKViHcYERr0(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, IList<MongBangPlanColumn> ilist_0, IList<MongBangPlanGrid> ilist_1 = null)
	{
		if (akwrFHC4PUYRcdoe76H6_0 == null)
		{
			return;
		}
		if (akwrFHC4PUYRcdoe76H6_0.Supports == null)
		{
			akwrFHC4PUYRcdoe76H6_0.Supports = new ObservableCollection<MongBangSupport>();
		}
		Dictionary<long, bool> dictionary = new Dictionary<long, bool>();
		foreach (MongBangSupport support in akwrFHC4PUYRcdoe76H6_0.Supports)
		{
			if (support != null && support.ElementIdValue > 0L)
			{
				dictionary[support.ElementIdValue] = support.IsActive;
			}
		}
		akwrFHC4PUYRcdoe76H6_0.Supports.Clear();
		ir7iH7vrIao(akwrFHC4PUYRcdoe76H6_0, out var double_, out var double_2, out var double_3, out var double_4, out var double_5, out var double_6, out var double_7);
		double num = ((akwrFHC4PUYRcdoe76H6_0.Length <= 1.0) ? double_7 : akwrFHC4PUYRcdoe76H6_0.Length);
		if (ilist_0 != null && ilist_0.Count > 0 && double_7 >= 1.0)
		{
			double num2 = Math.Max(Math.Max(akwrFHC4PUYRcdoe76H6_0.B1, akwrFHC4PUYRcdoe76H6_0.B2), akwrFHC4PUYRcdoe76H6_0.Width * 0.5) + 250.0;
			double num3 = ((akwrFHC4PUYRcdoe76H6_0.BeamWidth <= 0.0) ? 400.0 : akwrFHC4PUYRcdoe76H6_0.BeamWidth);
			List<MongBangSupport> list = new List<MongBangSupport>();
			foreach (MongBangPlanColumn item in ilist_0)
			{
				if (item == null || (item.ElementIdValue > 0L && akwrFHC4PUYRcdoe76H6_0.ExcludedSupportIds != null && akwrFHC4PUYRcdoe76H6_0.ExcludedSupportIds.Contains(item.ElementIdValue)))
				{
					continue;
				}
				double num4 = item.CenterXMm - double_;
				double num5 = item.CenterYMm - double_2;
				double num6 = num4 * double_3 + num5 * double_4;
				double num7 = Math.Abs(num4 * double_5 + num5 * double_6);
				if (num6 < -300.0 || num6 > num + 300.0)
				{
					continue;
				}
				r3FiHO3rGyF(item, double_3, double_4, double_5, double_6, out var double_8, out var double_9);
				bool flag;
				if (!(flag = num7 <= num2) && item.IsWall)
				{
					flag = !(num7 > 0.5 * double_9 + 0.5 * num3 + 100.0) && num7 <= num2 + 1500.0;
				}
				if (!flag)
				{
					continue;
				}
				double num8 = Math.Round(Math.Max(0.0, Math.Min(num, num6)), 1);
				bool flag2 = false;
				for (int i = 0; i < list.Count; i++)
				{
					MongBangSupport mongBangSupport = list[i];
					if ((item.ElementIdValue > 0L && mongBangSupport.ElementIdValue == item.ElementIdValue) || !(Math.Abs(mongBangSupport.Station - num8) >= 120.0))
					{
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					continue;
				}
				bool isActive = true;
				if (item.ElementIdValue > 0L && dictionary.TryGetValue(item.ElementIdValue, out var value))
				{
					isActive = value;
				}
				string text;
				if (string.IsNullOrWhiteSpace(item.Name))
				{
					text = ((!item.IsWall) ? "Cột" : "Vách");
				}
				else
				{
					text = item.Name.Trim();
				}
				string text2 = vlIiHr487hd(item.CenterXMm, item.CenterYMm, double_3, double_4, ilist_1, 350.0);
				string elementName = text;
				if (!string.IsNullOrWhiteSpace(text2))
				{
					if (text == "Cột" || text == "Vách" || Regex.IsMatch(text, "^\\d+\\s*[xX]\\s*\\d+$"))
					{
						elementName = "Trục " + text2;
					}
					else if (!H9IiHnvr18B(text, text2))
					{
						elementName = text + " (Trục " + text2 + ")";
					}
				}
				list.Add(new MongBangSupport
				{
					ElementIdValue = item.ElementIdValue,
					SupportKind = ((!item.IsWall) ? "Column" : "Wall"),
					ElementName = elementName,
					Station = num8,
					Width = Math.Round(Math.Max(100.0, double_8), 1),
					Depth = Math.Round(Math.Max(100.0, double_9), 1),
					WorldX = item.CenterXMm,
					WorldY = item.CenterYMm,
					IsActive = isActive
				});
			}
			foreach (MongBangSupport item2 in list.OrderBy((MongBangSupport s) => s.Station))
			{
				akwrFHC4PUYRcdoe76H6_0.Supports.Add(item2);
			}
		}
		ok9iHPr4isC(akwrFHC4PUYRcdoe76H6_0);
	}

	public static MongBangStripModel dtMiHT9KBSV(Document document_0, Element element_0, IList<MongBangPlanColumn> ilist_0)
	{
		MongBangStripModel mongBangStripModel = wsUiH3WFEkX(document_0, element_0, null);
		if (mongBangStripModel != null)
		{
			oKViHcYERr0(mongBangStripModel, ilist_0);
		}
		return mongBangStripModel;
	}

	private static MongBangStripModel wsUiH3WFEkX(Document document_0, Element element_0, IList<MongBangPlanColumn> ilist_0)
	{
		if (document_0 == null || element_0 == null || !element_0.IsValidObject)
		{
			return null;
		}
		MongBangStripModel model = new MongBangStripModel();
		long item = element_0.Id.HRlnAakAwKx();
		model.HostElementIds = new List<long> { item };
		model.Status = MongBangStripStatus.Unconfigured;
		string text = iUkiHmTv1e5(document_0, element_0);
		string text2 = (string.IsNullOrWhiteSpace(element_0.Name) ? "MB1" : element_0.Name.Trim());
		model.StripMark = (string.IsNullOrWhiteSpace(text) ? text2 : text.Trim());
		model.LevelName = DYliHKgIv3c(document_0, element_0);
		ShyiH4DXA11(document_0, element_0, new string[8] { "Width", "b", "B", "Rộng", "Bề rộng", "B_ChieuRongMong", "b_mong", "Structural Foundation Width" }, (double val) =>
		{
			model.Width = val;
		});
		ShyiH4DXA11(document_0, element_0, new string[8] { "Thickness", "h", "H", "Cao", "Chiều cao", "Foundation Thickness", "H_ChieuCaoMong", "h_mong" }, (double val) =>
		{
			model.Height = val;
		});
		ShyiH4DXA11(document_0, element_0, new string[3] { "h1", "H1", "H1_ChieuCaoMong" }, (double val) =>
		{
			model.H1 = val;
		});
		ShyiH4DXA11(document_0, element_0, new string[3] { "h2", "H2", "H2_ChieuCaoMong" }, (double val) =>
		{
			model.H2 = val;
		});
		ShyiH4DXA11(document_0, element_0, new string[3] { "h3", "H3", "H3_ChieuCaoCoMong" }, (double val) =>
		{
			model.H3 = val;
		});
		ShyiH4DXA11(document_0, element_0, new string[8] { "b_dam", "b dầm", "b dầm móng", "Beam Width", "Hd", "Hd_ChieuCaoDam", "B_Dam", "Bd_RongDam" }, (double val) =>
		{
			model.BeamWidth = val;
		});
		bool bool_ = false;
		if (ShyiH4DXA11(document_0, element_0, new string[5] { "B1", "b1", "B1_CanhMong", "b_trai", "cánh trái" }, (double val) =>
		{
			model.B1 = val;
		}))
		{
			bool_ = true;
		}
		if (ShyiH4DXA11(document_0, element_0, new string[5] { "B2", "b2", "B2_CanhMong", "b_phai", "cánh phải" }, (double val) =>
		{
			model.B2 = val;
		}))
		{
			bool_ = true;
		}
		double num = -1.0;
		double num2 = -1.0;
		Element element = ((!(element_0.GetTypeId() != ElementId.InvalidElementId)) ? null : document_0.GetElement(element_0.GetTypeId()));
		object obj = element_0.get_Parameter(BuiltInParameter.CONTINUOUS_FOOTING_TOP_TOE);
		if (obj == null)
		{
			if (element != null)
			{
				obj = element.get_Parameter(BuiltInParameter.CONTINUOUS_FOOTING_TOP_TOE);
				if (obj != null)
				{
					goto IL_034e;
				}
			}
			else
			{
				obj = null;
			}
			obj = element_0.get_Parameter(BuiltInParameter.CONTINUOUS_FOOTING_BOTTOM_TOE) ?? element?.get_Parameter(BuiltInParameter.CONTINUOUS_FOOTING_BOTTOM_TOE);
		}
		goto IL_034e;
		IL_036c:
		object obj2;
		Parameter parameter = (Parameter)obj2;
		if (parameter != null && parameter.StorageType == StorageType.Double && parameter.HasValue)
		{
			num2 = JSZistNK5x3(parameter.AsDouble());
		}
		double hTQR3aZ8Nlr = -1.0;
		double Y2FR3KT47Eu = -1.0;
		ShyiH4DXA11(document_0, element_0, new string[1] { "B_CanhTrai" }, (double val) =>
		{
			hTQR3aZ8Nlr = val;
		});
		ShyiH4DXA11(document_0, element_0, new string[1] { "B_CanhPhai" }, (double val) =>
		{
			Y2FR3KT47Eu = val;
		});
		if (!(hTQR3aZ8Nlr < 0.0) || !(Y2FR3KT47Eu < 0.0))
		{
			double num3 = ((hTQR3aZ8Nlr < 0.0) ? 0.0 : hTQR3aZ8Nlr);
			double num4 = ((Y2FR3KT47Eu < 0.0) ? 0.0 : Y2FR3KT47Eu);
			double num5 = ((model.BeamWidth <= 0.0) ? 300.0 : model.BeamWidth) * 0.5;
			model.B1 = num3 + num5;
			model.B2 = num4 + num5;
			model.Width = model.B1 + model.B2;
			bool_ = true;
		}
		else if (!(num < 0.0) || num2 >= 0.0)
		{
			double num6 = ((num < 0.0) ? 0.0 : num);
			double num7 = ((num2 < 0.0) ? 0.0 : num2);
			double num8 = ((model.BeamWidth <= 0.0) ? 220.0 : model.BeamWidth) * 0.5;
			if (num6 + num7 > 10.0)
			{
				model.B1 = num6 + num8;
				model.B2 = num7 + num8;
				if (!(model.Width > 0.0))
				{
					model.Width = model.B1 + model.B2;
				}
				bool_ = true;
			}
		}
		List<XYZ> list = Qc0iHkWEDqD(element_0, out var list_);
		XYZ xYZ = null;
		XYZ xYZ2 = null;
		bool flag = false;
		if (element_0.Location is LocationCurve locationCurve && locationCurve.Curve != null)
		{
			XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
			XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
			if (new XYZ(endPoint2.X - endPoint.X, endPoint2.Y - endPoint.Y, 0.0).GetLength() > 0.0001)
			{
				xYZ = new XYZ(endPoint.X, endPoint.Y, 0.0);
				xYZ2 = new XYZ(endPoint2.X, endPoint2.Y, 0.0);
				flag = true;
			}
		}
		if (flag || list.Count <= 0)
		{
			if (!flag)
			{
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					return null;
				}
				double num9 = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
				double num10 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
				double x = 0.5 * (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X);
				double y = 0.5 * (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y);
				if (num9 < num10)
				{
					xYZ = new XYZ(x, boundingBoxXYZ.Min.Y, 0.0);
					xYZ2 = new XYZ(x, boundingBoxXYZ.Max.Y, 0.0);
				}
				else
				{
					xYZ = new XYZ(boundingBoxXYZ.Min.X, y, 0.0);
					xYZ2 = new XYZ(boundingBoxXYZ.Max.X, y, 0.0);
				}
			}
		}
		else
		{
			oxKiHA2LtMG(element_0, list, list_, out var xyz_, out var xyz_2, out var double_);
			xYZ = new XYZ(xyz_.X, xyz_.Y, 0.0);
			xYZ2 = new XYZ(xyz_.X + xyz_2.X * double_, xyz_.Y + xyz_2.Y * double_, 0.0);
		}
		XYZ xYZ3 = new XYZ(xYZ2.X - xYZ.X, xYZ2.Y - xYZ.Y, 0.0);
		double length = xYZ3.GetLength();
		if (length >= 0.0001)
		{
			XYZ xYZ4 = xYZ3 / length;
			if (djniHqbFiPG(xYZ4.X, xYZ4.Y))
			{
				XYZ xYZ5 = xYZ;
				xYZ = xYZ2;
				xYZ2 = xYZ5;
				xYZ4 = -xYZ4;
			}
			double startWorldXMm = Math.Round(JSZistNK5x3(xYZ.X), 1);
			double startWorldYMm = Math.Round(JSZistNK5x3(xYZ.Y), 1);
			double endWorldXMm = Math.Round(JSZistNK5x3(xYZ2.X), 1);
			double endWorldYMm = Math.Round(JSZistNK5x3(xYZ2.Y), 1);
			double length2 = Math.Round(JSZistNK5x3(length), 1);
			model.StartWorldXMm = startWorldXMm;
			model.StartWorldYMm = startWorldYMm;
			model.EndWorldXMm = endWorldXMm;
			model.EndWorldYMm = endWorldYMm;
			model.Length = length2;
			if (list.Count > 0)
			{
				uQniHZMf55R(list, xYZ, xYZ4, length, flag, bool_, model);
			}
			double num11 = 0.0;
			bool flag2 = false;
			if (list.Count <= 0)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = element_0.get_BoundingBox((View)null);
				if (boundingBoxXYZ2 == null)
				{
					long num12 = gbliHa3vFNO(element_0);
					if (num12 > 0L && document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(num12)) is Level level)
					{
						num11 = level.ProjectElevation;
						flag2 = true;
					}
				}
				else
				{
					num11 = boundingBoxXYZ2.Max.Z;
					flag2 = true;
				}
			}
			else
			{
				num11 = list.Max((XYZ v) => v.Z);
				flag2 = true;
			}
			if (flag2)
			{
				double num13 = gEmiHEAXhCc(document_0, element_0);
				model.TopElevationMm = Math.Round(JSZistNK5x3(num11 - num13), 0);
				model.HasTopElevation = true;
			}
			if (!(model.H1 > 0.0) && model.H2 <= 0.0 && model.H3 <= 0.0)
			{
				double h = ((model.Height <= 0.0) ? 500.0 : model.Height);
				model.H1 = h;
				model.H2 = 0.0;
				model.H3 = 0.0;
			}
			model.Height = model.H1 + model.H2 + model.H3;
			if (!(model.Width > 0.0))
			{
				model.Width = ((model.BeamWidth <= 0.0) ? 1200.0 : model.BeamWidth);
			}
			if (!(model.BeamWidth > 0.0))
			{
				model.BeamWidth = Math.Min(model.Width, 400.0);
			}
			if (model.B1 > 0.0 || !(model.B2 <= 0.0))
			{
				if (model.B1 > 0.0)
				{
					if (!(model.B2 > 0.0))
					{
						model.B2 = Math.Max(model.BeamWidth * 0.5, model.Width - model.B1);
					}
				}
				else
				{
					model.B1 = Math.Max(model.BeamWidth * 0.5, model.Width - model.B2);
				}
			}
			else
			{
				model.B1 = model.Width * 0.5;
				model.B2 = model.Width * 0.5;
			}
			model.Width = Math.Round(model.B1 + model.B2, 1);
			model.IsEccentric = Math.Abs(model.B1 - model.B2) > 5.0;
			if (ilist_0 != null && ilist_0.Count > 0)
			{
				OZmiHWdx5n3(model, ilist_0);
			}
			return model;
		}
		return null;
		IL_034e:
		Parameter parameter2 = (Parameter)obj;
		if (parameter2 != null && parameter2.StorageType == StorageType.Double && parameter2.HasValue)
		{
			num = JSZistNK5x3(parameter2.AsDouble());
		}
		obj2 = element_0.get_Parameter(BuiltInParameter.CONTINUOUS_FOOTING_TOP_HEEL);
		if (obj2 == null)
		{
			if (element != null)
			{
				obj2 = element.get_Parameter(BuiltInParameter.CONTINUOUS_FOOTING_TOP_HEEL);
				if (obj2 != null)
				{
					goto IL_036c;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = element_0.get_Parameter(BuiltInParameter.CONTINUOUS_FOOTING_BOTTOM_HEEL) ?? element?.get_Parameter(BuiltInParameter.CONTINUOUS_FOOTING_BOTTOM_HEEL);
		}
		goto IL_036c;
	}

	private static void uQniHZMf55R(List<XYZ> list_0, XYZ xyz_0, XYZ xyz_1, double double_0, bool bool_0, bool bool_1, MongBangStripModel akwrFHC4PUYRcdoe76H6_0)
	{
		XYZ xYZ = new XYZ(0.0 - xyz_1.Y, xyz_1.X, 0.0);
		List<double> list = (from z in list_0.Select((XYZ v) => Math.Round(v.Z, 4)).Distinct()
			orderby z
			select z).ToList();
		double num = ((list.Count <= 0) ? 0.0 : list[0]);
		double num2 = JSZistNK5x3(((list.Count <= 0) ? 0.0 : list[list.Count - 1]) - num);
		if (!(akwrFHC4PUYRcdoe76H6_0.Height > 0.0) && num2 > 10.0)
		{
			akwrFHC4PUYRcdoe76H6_0.Height = h8GiszDjR53(num2);
		}
		if (!(akwrFHC4PUYRcdoe76H6_0.H1 > 0.0) && akwrFHC4PUYRcdoe76H6_0.H2 <= 0.0 && list.Count >= 2)
		{
			if (list.Count < 4)
			{
				if (list.Count != 3)
				{
					akwrFHC4PUYRcdoe76H6_0.H1 = h8GiszDjR53((num2 <= 0.0) ? akwrFHC4PUYRcdoe76H6_0.Height : num2);
					akwrFHC4PUYRcdoe76H6_0.H2 = 0.0;
					akwrFHC4PUYRcdoe76H6_0.H3 = 0.0;
				}
				else
				{
					akwrFHC4PUYRcdoe76H6_0.H1 = h8GiszDjR53(JSZistNK5x3(list[1] - list[0]));
					akwrFHC4PUYRcdoe76H6_0.H2 = h8GiszDjR53(JSZistNK5x3(list[2] - list[1]));
					akwrFHC4PUYRcdoe76H6_0.H3 = 0.0;
				}
			}
			else
			{
				akwrFHC4PUYRcdoe76H6_0.H1 = h8GiszDjR53(JSZistNK5x3(list[1] - list[0]));
				akwrFHC4PUYRcdoe76H6_0.H2 = h8GiszDjR53(JSZistNK5x3(list[2] - list[1]));
				akwrFHC4PUYRcdoe76H6_0.H3 = h8GiszDjR53(JSZistNK5x3(list[3] - list[2]));
			}
		}
		List<XYZ> list2 = new List<XYZ>();
		if (!(double_0 <= 2.0))
		{
			double num3 = 0.15 * double_0;
			double num4 = 0.85 * double_0;
			foreach (XYZ item in list_0)
			{
				double num5 = (item.X - xyz_0.X) * xyz_1.X + (item.Y - xyz_0.Y) * xyz_1.Y;
				if (num5 >= num3 && num5 <= num4)
				{
					list2.Add(item);
				}
			}
		}
		if (list2.Count < 4)
		{
			list2 = list_0;
		}
		double num6 = double.MaxValue;
		double num7 = double.MinValue;
		foreach (XYZ item2 in list2)
		{
			double num8 = (item2.X - xyz_0.X) * xYZ.X + (item2.Y - xyz_0.Y) * xYZ.Y;
			if (!(num8 >= num6))
			{
				num6 = num8;
			}
			if (num8 > num7)
			{
				num7 = num8;
			}
		}
		if (!(num7 > num6))
		{
			return;
		}
		double num9 = h8GiszDjR53(JSZistNK5x3(num7 - num6));
		if (!(akwrFHC4PUYRcdoe76H6_0.Width > 0.0) && num9 > 20.0)
		{
			akwrFHC4PUYRcdoe76H6_0.Width = num9;
		}
		double num10 = akwrFHC4PUYRcdoe76H6_0.H1 + akwrFHC4PUYRcdoe76H6_0.H2;
		if (!(num10 > 0.0))
		{
			num10 = num2 * 0.5;
		}
		double num11 = num + UnitUtils.ConvertToInternalUnits(num10, UnitTypeId.Millimeters);
		double num12 = double.MaxValue;
		double num13 = double.MinValue;
		bool flag = false;
		foreach (XYZ item3 in list2)
		{
			if (item3.Z >= num11 - 0.05)
			{
				double num14 = (item3.X - xyz_0.X) * xYZ.X + (item3.Y - xyz_0.Y) * xYZ.Y;
				if (!(num14 >= num12))
				{
					num12 = num14;
				}
				if (!(num14 <= num13))
				{
					num13 = num14;
				}
				flag = true;
			}
		}
		if (!flag || !(num13 > num12))
		{
			return;
		}
		double num15 = h8GiszDjR53(JSZistNK5x3(num13 - num12));
		double beamWidth = akwrFHC4PUYRcdoe76H6_0.BeamWidth;
		if (!(beamWidth <= 0.0) && num15 > beamWidth + 50.0)
		{
			double num16 = 0.5 * (num6 + num7);
			double num17 = UnitUtils.ConvertToInternalUnits(beamWidth * 0.5, UnitTypeId.Millimeters);
			num12 = num16 - num17;
			num13 = num16 + num17;
			num15 = beamWidth;
		}
		if (!(akwrFHC4PUYRcdoe76H6_0.BeamWidth > 0.0) && num15 > 20.0)
		{
			akwrFHC4PUYRcdoe76H6_0.BeamWidth = num15;
		}
		if (!(num15 < num9 - 20.0))
		{
			if (!bool_1)
			{
				double num18 = ((akwrFHC4PUYRcdoe76H6_0.Width <= 0.0) ? num9 : akwrFHC4PUYRcdoe76H6_0.Width);
				akwrFHC4PUYRcdoe76H6_0.B1 = num18 * 0.5;
				akwrFHC4PUYRcdoe76H6_0.B2 = num18 * 0.5;
			}
			return;
		}
		double num19 = 0.5 * (num12 + num13);
		double num20 = h8GiszDjR53(JSZistNK5x3(num7 - num19));
		double num21 = h8GiszDjR53(JSZistNK5x3(num19 - num6));
		if (!bool_0 || Math.Abs(JSZistNK5x3(num19)) > 5.0)
		{
			double num22 = JSZistNK5x3(num19);
			akwrFHC4PUYRcdoe76H6_0.StartWorldXMm = Math.Round(akwrFHC4PUYRcdoe76H6_0.StartWorldXMm + xYZ.X * num22, 1);
			akwrFHC4PUYRcdoe76H6_0.StartWorldYMm = Math.Round(akwrFHC4PUYRcdoe76H6_0.StartWorldYMm + xYZ.Y * num22, 1);
			akwrFHC4PUYRcdoe76H6_0.EndWorldXMm = Math.Round(akwrFHC4PUYRcdoe76H6_0.EndWorldXMm + xYZ.X * num22, 1);
			akwrFHC4PUYRcdoe76H6_0.EndWorldYMm = Math.Round(akwrFHC4PUYRcdoe76H6_0.EndWorldYMm + xYZ.Y * num22, 1);
		}
		if (!bool_1 || Math.Abs(num20 + num21 - (akwrFHC4PUYRcdoe76H6_0.B1 + akwrFHC4PUYRcdoe76H6_0.B2)) < 80.0)
		{
			akwrFHC4PUYRcdoe76H6_0.B1 = Math.Max(akwrFHC4PUYRcdoe76H6_0.BeamWidth * 0.5, num20);
			akwrFHC4PUYRcdoe76H6_0.B2 = Math.Max(akwrFHC4PUYRcdoe76H6_0.BeamWidth * 0.5, num21);
			akwrFHC4PUYRcdoe76H6_0.IsEccentric = Math.Abs(akwrFHC4PUYRcdoe76H6_0.B1 - akwrFHC4PUYRcdoe76H6_0.B2) > 5.0;
		}
	}

	public static void ok9iHPr4isC(MongBangStripModel akwrFHC4PUYRcdoe76H6_0)
	{
		if (akwrFHC4PUYRcdoe76H6_0 == null)
		{
			return;
		}
		if (akwrFHC4PUYRcdoe76H6_0.Supports == null)
		{
			akwrFHC4PUYRcdoe76H6_0.Supports = new ObservableCollection<MongBangSupport>();
		}
		if (akwrFHC4PUYRcdoe76H6_0.Spans == null)
		{
			akwrFHC4PUYRcdoe76H6_0.Spans = new ObservableCollection<MongBangStirrupSpan>();
		}
		if (akwrFHC4PUYRcdoe76H6_0.MainTopExtraList == null)
		{
			akwrFHC4PUYRcdoe76H6_0.MainTopExtraList = new ObservableCollection<MongBangExtraRebar>();
		}
		if (akwrFHC4PUYRcdoe76H6_0.MainBottomExtraList == null)
		{
			akwrFHC4PUYRcdoe76H6_0.MainBottomExtraList = new ObservableCollection<MongBangExtraRebar>();
		}
		List<MongBangSupport> list = (from s in akwrFHC4PUYRcdoe76H6_0.Supports
			where s != null
			orderby s.Station
			select s).ToList();
		akwrFHC4PUYRcdoe76H6_0.Supports.Clear();
		foreach (MongBangSupport item2 in list)
		{
			akwrFHC4PUYRcdoe76H6_0.Supports.Add(item2);
		}
		List<MongBangSupport> list2 = list.Where((MongBangSupport s) => s.IsActive).ToList();
		List<double> list3 = new List<double> { 0.0 };
		foreach (MongBangSupport item3 in list2)
		{
			double item = xlxiHVsMfDt(item3.Station, 0.0, Math.Max(0.0, akwrFHC4PUYRcdoe76H6_0.Length));
			list3.Add(item);
		}
		if (!(akwrFHC4PUYRcdoe76H6_0.Length <= 0.0))
		{
			list3.Add(akwrFHC4PUYRcdoe76H6_0.Length);
		}
		list3.Sort();
		List<double> list4 = new List<double>();
		foreach (double item4 in list3)
		{
			if (list4.Count == 0 || Math.Abs(item4 - list4[list4.Count - 1]) > 1.0)
			{
				list4.Add(item4);
			}
		}
		akwrFHC4PUYRcdoe76H6_0.Spans.Clear();
		string diameter = (string.IsNullOrEmpty(akwrFHC4PUYRcdoe76H6_0.MainStirrup?.Diameter) ? "D8" : akwrFHC4PUYRcdoe76H6_0.MainStirrup.Diameter);
		double spacing = ((akwrFHC4PUYRcdoe76H6_0.MainStirrup == null || akwrFHC4PUYRcdoe76H6_0.MainStirrup.Spacing <= 0.0) ? 200.0 : akwrFHC4PUYRcdoe76H6_0.MainStirrup.Spacing);
		int num = 1;
		for (int num2 = 0; num2 < list4.Count - 1; num2++)
		{
			double num3 = list4[num2];
			double num4 = list4[num2 + 1];
			double num5 = num4 - num3;
			if (!(num5 >= 50.0))
			{
				continue;
			}
			bool flag = false;
			foreach (MongBangSupport item5 in list2)
			{
				double num6 = item5.Station - item5.Width * 0.5;
				double num7 = item5.Station + item5.Width * 0.5;
				if (num3 >= num6 - 10.0 && !(num4 > num7 + 10.0))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				akwrFHC4PUYRcdoe76H6_0.Spans.Add(new MongBangStirrupSpan
				{
					Index = num++,
					StartStation = num3,
					EndStation = num4,
					Diameter = diameter,
					Spacing = spacing,
					SpacingDense = 100.0,
					LayoutType = ((num5 >= 1000.0) ? "Theo Zone" : "Rải đều")
				});
			}
		}
		akwrFHC4PUYRcdoe76H6_0.EffectiveStart = 0.0;
		akwrFHC4PUYRcdoe76H6_0.EffectiveEnd = akwrFHC4PUYRcdoe76H6_0.Length;
		akwrFHC4PUYRcdoe76H6_0.MainTopExtraList.Clear();
		string string_ = ((!string.IsNullOrEmpty(akwrFHC4PUYRcdoe76H6_0.MainTop?.Diameter)) ? akwrFHC4PUYRcdoe76H6_0.MainTop.Diameter : "D16");
		foreach (MongBangStirrupSpan span in akwrFHC4PUYRcdoe76H6_0.Spans)
		{
			if (span.Length >= 2000.0)
			{
				MongBangExtraRebar tdvGTmCE4s93oJLUNXU6 = new MongBangExtraRebar(span.Name, string_, 2);
				zofiH8ADlku(akwrFHC4PUYRcdoe76H6_0, span, tdvGTmCE4s93oJLUNXU6);
				akwrFHC4PUYRcdoe76H6_0.MainTopExtraList.Add(tdvGTmCE4s93oJLUNXU6);
			}
		}
		akwrFHC4PUYRcdoe76H6_0.IsMainTopExtraEnabled = true;
		akwrFHC4PUYRcdoe76H6_0.MainBottomExtraList.Clear();
		string string_2 = (string.IsNullOrEmpty(akwrFHC4PUYRcdoe76H6_0.MainBottom?.Diameter) ? "D20" : akwrFHC4PUYRcdoe76H6_0.MainBottom.Diameter);
		for (int num8 = 0; num8 < akwrFHC4PUYRcdoe76H6_0.Supports.Count; num8++)
		{
			MongBangSupport mongBangSupport = akwrFHC4PUYRcdoe76H6_0.Supports[num8];
			if (mongBangSupport.IsActive)
			{
				MongBangExtraRebar tdvGTmCE4s93oJLUNXU7 = new MongBangExtraRebar($"Trục {num8 + 1}", string_2, 2);
				tIRiH5yu2BV(akwrFHC4PUYRcdoe76H6_0, mongBangSupport, tdvGTmCE4s93oJLUNXU7);
				akwrFHC4PUYRcdoe76H6_0.MainBottomExtraList.Add(tdvGTmCE4s93oJLUNXU7);
			}
		}
		akwrFHC4PUYRcdoe76H6_0.IsMainBottomExtraEnabled = true;
		akwrFHC4PUYRcdoe76H6_0.SelectedPreset = null;
		akwrFHC4PUYRcdoe76H6_0.MbOC4vQ27cZ();
	}

	public static MongBangStripModel fCgiHRIM434(IList<MongBangStripModel> ilist_0, IList<MongBangPlanColumn> ilist_1)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return null;
		}
		if (ilist_0.Count != 1)
		{
			MongBangStripModel mongBangStripModel = ilist_0[0];
			for (int i = 1; i < ilist_0.Count; i++)
			{
				if (ilist_0[i] != null && ilist_0[i].Length > mongBangStripModel.Length)
				{
					mongBangStripModel = ilist_0[i];
				}
			}
			double num = mongBangStripModel.EndWorldXMm - mongBangStripModel.StartWorldXMm;
			double num2 = mongBangStripModel.EndWorldYMm - mongBangStripModel.StartWorldYMm;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			double num4 = ((num3 <= 0.001) ? 1.0 : (num / num3));
			double num5 = ((num3 <= 0.001) ? 0.0 : (num2 / num3));
			if (djniHqbFiPG(num4, num5))
			{
				num4 = 0.0 - num4;
				num5 = 0.0 - num5;
			}
			double num6 = 0.0 - num5;
			double num7 = num4;
			double startWorldXMm = mongBangStripModel.StartWorldXMm;
			double startWorldYMm = mongBangStripModel.StartWorldYMm;
			double num8 = double.MaxValue;
			double num9 = double.MinValue;
			double num10 = 0.0;
			double num11 = 0.0;
			List<long> list = new List<long>();
			HashSet<long> hashSet = new HashSet<long>();
			foreach (MongBangStripModel item in ilist_0)
			{
				if (item == null)
				{
					continue;
				}
				double num12 = (item.StartWorldXMm - startWorldXMm) * num4 + (item.StartWorldYMm - startWorldYMm) * num5;
				double num13 = (item.EndWorldXMm - startWorldXMm) * num4 + (item.EndWorldYMm - startWorldYMm) * num5;
				if (!(num12 >= num8))
				{
					num8 = num12;
				}
				if (!(num12 <= num9))
				{
					num9 = num12;
				}
				if (!(num13 >= num8))
				{
					num8 = num13;
				}
				if (!(num13 <= num9))
				{
					num9 = num13;
				}
				double num14 = 0.5 * (item.StartWorldXMm + item.EndWorldXMm);
				double num15 = 0.5 * (item.StartWorldYMm + item.EndWorldYMm);
				double num16 = (num14 - startWorldXMm) * num6 + (num15 - startWorldYMm) * num7;
				double num17 = Math.Max(1.0, item.Length);
				num10 += num16 * num17;
				num11 += num17;
				if (item.HostElementIds == null)
				{
					continue;
				}
				foreach (long hostElementId in item.HostElementIds)
				{
					if (hostElementId > 0L && hashSet.Add(hostElementId))
					{
						list.Add(hostElementId);
					}
				}
			}
			double num18 = ((num11 <= 0.0) ? 0.0 : (num10 / num11));
			double startWorldXMm2 = Math.Round(startWorldXMm + num8 * num4 + num18 * num6, 1);
			double startWorldYMm2 = Math.Round(startWorldYMm + num8 * num5 + num18 * num7, 1);
			double endWorldXMm = Math.Round(startWorldXMm + num9 * num4 + num18 * num6, 1);
			double endWorldYMm = Math.Round(startWorldYMm + num9 * num5 + num18 * num7, 1);
			double length = Math.Round(Math.Max(100.0, num9 - num8), 1);
			MongBangStripModel mongBangStripModel2 = new MongBangStripModel
			{
				HostElementIds = list,
				StripMark = (string.IsNullOrWhiteSpace(mongBangStripModel.StripMark) ? "MB1" : mongBangStripModel.StripMark),
				AxisLabel = mongBangStripModel.AxisLabel,
				LevelName = mongBangStripModel.LevelName,
				TopElevationMm = mongBangStripModel.TopElevationMm,
				HasTopElevation = mongBangStripModel.HasTopElevation,
				StripCount = ((mongBangStripModel.StripCount <= 0) ? 1 : mongBangStripModel.StripCount),
				Width = mongBangStripModel.Width,
				BeamWidth = mongBangStripModel.BeamWidth,
				Height = mongBangStripModel.Height,
				SlabThickness = mongBangStripModel.SlabThickness,
				H1 = mongBangStripModel.H1,
				H2 = mongBangStripModel.H2,
				H3 = mongBangStripModel.H3,
				StartWorldXMm = startWorldXMm2,
				StartWorldYMm = startWorldYMm2,
				EndWorldXMm = endWorldXMm,
				EndWorldYMm = endWorldYMm,
				Length = length
			};
			bool flag = num * num4 + num2 * num5 < 0.0;
			mongBangStripModel2.B1 = ((!flag) ? mongBangStripModel.B1 : mongBangStripModel.B2);
			mongBangStripModel2.B2 = ((!flag) ? mongBangStripModel.B2 : mongBangStripModel.B1);
			mongBangStripModel2.IsEccentric = Math.Abs(mongBangStripModel2.B1 - mongBangStripModel2.B2) > 5.0;
			oKViHcYERr0(mongBangStripModel2, ilist_1);
			mongBangStripModel.NgCC4GWmq2R(mongBangStripModel2);
			if (!ilist_0.All((MongBangStripModel s) => s.Status == MongBangStripStatus.Rebar3DCreated))
			{
				if (!ilist_0.Any((MongBangStripModel s) => s.Status != MongBangStripStatus.Unconfigured))
				{
					mongBangStripModel2.Status = MongBangStripStatus.Unconfigured;
				}
				else
				{
					mongBangStripModel2.Status = MongBangStripStatus.Configured2D;
				}
			}
			else
			{
				mongBangStripModel2.Status = MongBangStripStatus.Rebar3DCreated;
			}
			return mongBangStripModel2;
		}
		MongBangStripModel mongBangStripModel3 = ilist_0[0];
		oKViHcYERr0(mongBangStripModel3, ilist_1);
		return mongBangStripModel3;
	}

	public static List<MongBangStripModel> bePiHJHpM76(Document document_0, MongBangStripModel akwrFHC4PUYRcdoe76H6_0, IList<MongBangPlanColumn> ilist_0)
	{
		List<MongBangStripModel> list = new List<MongBangStripModel>();
		if (akwrFHC4PUYRcdoe76H6_0 != null)
		{
			if (document_0 == null || akwrFHC4PUYRcdoe76H6_0.HostElementIds == null || akwrFHC4PUYRcdoe76H6_0.HostElementIds.Count <= 1)
			{
				list.Add(akwrFHC4PUYRcdoe76H6_0);
				return list;
			}
			string value = (string.IsNullOrWhiteSpace(akwrFHC4PUYRcdoe76H6_0.StripMark) ? "MB" : akwrFHC4PUYRcdoe76H6_0.StripMark);
			int num = 1;
			foreach (long hostElementId in akwrFHC4PUYRcdoe76H6_0.HostElementIds)
			{
				if (hostElementId <= 0L)
				{
					continue;
				}
				Element element = document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(hostElementId));
				if (element == null || !element.IsValidObject)
				{
					continue;
				}
				MongBangStripModel mongBangStripModel = dtMiHT9KBSV(document_0, element, ilist_0);
				if (mongBangStripModel != null)
				{
					string text = element.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
					mongBangStripModel.StripMark = (string.IsNullOrWhiteSpace(text) ? $"{value}-{num}" : text.Trim());
					mongBangStripModel.AxisLabel = akwrFHC4PUYRcdoe76H6_0.AxisLabel;
					if (string.IsNullOrWhiteSpace(mongBangStripModel.LevelName))
					{
						mongBangStripModel.LevelName = akwrFHC4PUYRcdoe76H6_0.LevelName;
					}
					if (!mongBangStripModel.HasTopElevation && akwrFHC4PUYRcdoe76H6_0.HasTopElevation)
					{
						mongBangStripModel.TopElevationMm = akwrFHC4PUYRcdoe76H6_0.TopElevationMm;
					}
					akwrFHC4PUYRcdoe76H6_0.NgCC4GWmq2R(mongBangStripModel);
					if (akwrFHC4PUYRcdoe76H6_0.Status == MongBangStripStatus.Unconfigured)
					{
						mongBangStripModel.Status = MongBangStripStatus.Unconfigured;
					}
					num++;
					list.Add(mongBangStripModel);
				}
			}
			if (list.Count == 0)
			{
				list.Add(akwrFHC4PUYRcdoe76H6_0);
			}
			return list;
		}
		return list;
	}

	public static void KdtiHD4AISS(MongBangStripModel akwrFHC4PUYRcdoe76H6_0)
	{
		if (akwrFHC4PUYRcdoe76H6_0 == null)
		{
			return;
		}
		double startWorldXMm = akwrFHC4PUYRcdoe76H6_0.StartWorldXMm;
		double startWorldYMm = akwrFHC4PUYRcdoe76H6_0.StartWorldYMm;
		akwrFHC4PUYRcdoe76H6_0.StartWorldXMm = akwrFHC4PUYRcdoe76H6_0.EndWorldXMm;
		akwrFHC4PUYRcdoe76H6_0.StartWorldYMm = akwrFHC4PUYRcdoe76H6_0.EndWorldYMm;
		akwrFHC4PUYRcdoe76H6_0.EndWorldXMm = startWorldXMm;
		akwrFHC4PUYRcdoe76H6_0.EndWorldYMm = startWorldYMm;
		double b = akwrFHC4PUYRcdoe76H6_0.B1;
		akwrFHC4PUYRcdoe76H6_0.B1 = akwrFHC4PUYRcdoe76H6_0.B2;
		akwrFHC4PUYRcdoe76H6_0.B2 = b;
		akwrFHC4PUYRcdoe76H6_0.IsEccentric = Math.Abs(akwrFHC4PUYRcdoe76H6_0.B1 - akwrFHC4PUYRcdoe76H6_0.B2) > 5.0;
		if (akwrFHC4PUYRcdoe76H6_0.HasManualAxis && akwrFHC4PUYRcdoe76H6_0.ManualAxisStart != null && akwrFHC4PUYRcdoe76H6_0.ManualAxisEnd != null)
		{
			XYZ manualAxisStart = akwrFHC4PUYRcdoe76H6_0.ManualAxisStart;
			akwrFHC4PUYRcdoe76H6_0.ManualAxisStart = akwrFHC4PUYRcdoe76H6_0.ManualAxisEnd;
			akwrFHC4PUYRcdoe76H6_0.ManualAxisEnd = manualAxisStart;
		}
		if (akwrFHC4PUYRcdoe76H6_0.Supports != null && akwrFHC4PUYRcdoe76H6_0.Supports.Count > 0)
		{
			List<MongBangSupport> list = new List<MongBangSupport>(akwrFHC4PUYRcdoe76H6_0.Supports.Count);
			foreach (MongBangSupport support in akwrFHC4PUYRcdoe76H6_0.Supports)
			{
				if (support != null)
				{
					support.Station = Math.Round(xlxiHVsMfDt(akwrFHC4PUYRcdoe76H6_0.Length - support.Station, 0.0, akwrFHC4PUYRcdoe76H6_0.Length), 1);
					list.Add(support);
				}
			}
			list.Reverse();
			akwrFHC4PUYRcdoe76H6_0.Supports.Clear();
			foreach (MongBangSupport item in list)
			{
				akwrFHC4PUYRcdoe76H6_0.Supports.Add(item);
			}
		}
		if (akwrFHC4PUYRcdoe76H6_0.GroupedInstances != null && akwrFHC4PUYRcdoe76H6_0.GroupedInstances.Count > 0)
		{
			foreach (MongBangStripInstance groupedInstance in akwrFHC4PUYRcdoe76H6_0.GroupedInstances)
			{
				if (groupedInstance != null)
				{
					double startWorldXMm2 = groupedInstance.StartWorldXMm;
					double startWorldYMm2 = groupedInstance.StartWorldYMm;
					groupedInstance.StartWorldXMm = groupedInstance.EndWorldXMm;
					groupedInstance.StartWorldYMm = groupedInstance.EndWorldYMm;
					groupedInstance.EndWorldXMm = startWorldXMm2;
					groupedInstance.EndWorldYMm = startWorldYMm2;
					double b2 = groupedInstance.B1;
					groupedInstance.B1 = groupedInstance.B2;
					groupedInstance.B2 = b2;
				}
			}
		}
		if (akwrFHC4PUYRcdoe76H6_0.CustomSectionCutStations != null && akwrFHC4PUYRcdoe76H6_0.CustomSectionCutStations.Count > 0)
		{
			List<double> customSectionCutStations = akwrFHC4PUYRcdoe76H6_0.CustomSectionCutStations.Select((double st) => Math.Round(xlxiHVsMfDt(akwrFHC4PUYRcdoe76H6_0.Length - st, 0.0, akwrFHC4PUYRcdoe76H6_0.Length), 1)).Reverse().ToList();
			akwrFHC4PUYRcdoe76H6_0.CustomSectionCutStations = customSectionCutStations;
		}
		ok9iHPr4isC(akwrFHC4PUYRcdoe76H6_0);
	}

	public static bool JR5iHbw07rB(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, MongBangPlanColumn mongBangPlanColumn_0)
	{
		if (akwrFHC4PUYRcdoe76H6_0 == null || mongBangPlanColumn_0 == null)
		{
			return false;
		}
		if (akwrFHC4PUYRcdoe76H6_0.Supports == null)
		{
			akwrFHC4PUYRcdoe76H6_0.Supports = new ObservableCollection<MongBangSupport>();
		}
		ir7iH7vrIao(akwrFHC4PUYRcdoe76H6_0, out var double_, out var double_2, out var double_3, out var double_4, out var double_5, out var double_6, out var double_7);
		double num = mongBangPlanColumn_0.CenterXMm - double_;
		double num2 = mongBangPlanColumn_0.CenterYMm - double_2;
		double num3 = xlxiHVsMfDt(num * double_3 + num2 * double_4, 0.0, Math.Max(0.0, double_7));
		MongBangSupport mongBangSupport = null;
		foreach (MongBangSupport support in akwrFHC4PUYRcdoe76H6_0.Supports)
		{
			if (support != null)
			{
				if (mongBangPlanColumn_0.ElementIdValue > 0L && support.ElementIdValue == mongBangPlanColumn_0.ElementIdValue)
				{
					mongBangSupport = support;
					break;
				}
				if (!(Math.Abs(support.Station - num3) > 250.0))
				{
					mongBangSupport = support;
					break;
				}
			}
		}
		if (mongBangSupport != null)
		{
			akwrFHC4PUYRcdoe76H6_0.Supports.Remove(mongBangSupport);
			if (akwrFHC4PUYRcdoe76H6_0.ExcludedSupportIds == null)
			{
				akwrFHC4PUYRcdoe76H6_0.ExcludedSupportIds = new HashSet<long>();
			}
			if (mongBangPlanColumn_0.ElementIdValue <= 0L)
			{
				if (mongBangSupport.ElementIdValue > 0L)
				{
					akwrFHC4PUYRcdoe76H6_0.ExcludedSupportIds.Add(mongBangSupport.ElementIdValue);
				}
			}
			else
			{
				akwrFHC4PUYRcdoe76H6_0.ExcludedSupportIds.Add(mongBangPlanColumn_0.ElementIdValue);
			}
			ok9iHPr4isC(akwrFHC4PUYRcdoe76H6_0);
			return false;
		}
		if (mongBangPlanColumn_0.ElementIdValue > 0L && akwrFHC4PUYRcdoe76H6_0.ExcludedSupportIds != null)
		{
			akwrFHC4PUYRcdoe76H6_0.ExcludedSupportIds.Remove(mongBangPlanColumn_0.ElementIdValue);
		}
		r3FiHO3rGyF(mongBangPlanColumn_0, double_3, double_4, double_5, double_6, out var double_8, out var double_9);
		akwrFHC4PUYRcdoe76H6_0.Supports.Add(new MongBangSupport
		{
			ElementIdValue = mongBangPlanColumn_0.ElementIdValue,
			SupportKind = (mongBangPlanColumn_0.IsWall ? "Wall" : "Column"),
			ElementName = ((!string.IsNullOrWhiteSpace(mongBangPlanColumn_0.Name)) ? mongBangPlanColumn_0.Name : ((!mongBangPlanColumn_0.IsWall) ? "Cột" : "Vách")),
			Station = Math.Round(num3, 1),
			Width = Math.Round(Math.Max(100.0, double_8), 1),
			Depth = Math.Round(Math.Max(100.0, double_9), 1),
			WorldX = mongBangPlanColumn_0.CenterXMm,
			WorldY = mongBangPlanColumn_0.CenterYMm,
			IsActive = true
		});
		ok9iHPr4isC(akwrFHC4PUYRcdoe76H6_0);
		return true;
	}

	public static int sbyiHv9r750(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, IList<MongBangPlanColumn> ilist_0 = null)
	{
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		if (akwrFHC4PUYRcdoe76H6_0 == null || akwrFHC4PUYRcdoe76H6_0.Supports == null || akwrFHC4PUYRcdoe76H6_0.Supports.Count == 0)
		{
			return 0;
		}
		Dictionary<long, MongBangPlanColumn> dictionary = new Dictionary<long, MongBangPlanColumn>();
		if (ilist_0 != null)
		{
			foreach (MongBangPlanColumn item in ilist_0)
			{
				if (item != null && item.ElementIdValue > 0L && !dictionary.ContainsKey(item.ElementIdValue))
				{
					dictionary[item.ElementIdValue] = item;
				}
			}
		}
		double num = akwrFHC4PUYRcdoe76H6_0.StartWorldXMm;
		double num2 = akwrFHC4PUYRcdoe76H6_0.StartWorldYMm;
		double num3 = akwrFHC4PUYRcdoe76H6_0.EndWorldXMm - num;
		double num4 = akwrFHC4PUYRcdoe76H6_0.EndWorldYMm - num2;
		double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
		if (!(num5 >= 10.0))
		{
			List<MongBangSupport> list = (from s in akwrFHC4PUYRcdoe76H6_0.Supports
				where s != null
				orderby s.Station
				select s).ToList();
			List<Point> list2 = new List<Point>();
			foreach (MongBangSupport item2 in list)
			{
				if (NvNiHGDO1MK(item2, dictionary, out var double_, out var double_2))
				{
					list2.Add(new Point(double_, double_2));
				}
			}
			if (list2.Count >= 2)
			{
				Point val = list2[0];
				Point val2 = list2[list2.Count - 1];
				double num6 = val2.X - val.X;
				double num7 = val2.Y - val.Y;
				double num8 = Math.Sqrt(num6 * num6 + num7 * num7);
				if (num8 >= 10.0)
				{
					num = val.X;
					num2 = val.Y;
					num3 = num6;
					num4 = num7;
					num5 = num8;
				}
			}
			if (!(num5 >= 10.0) && ilist_0 != null && ilist_0.Count > 0)
			{
				double num9 = 0.0;
				double num10 = 0.0;
				int num11 = 0;
				foreach (MongBangPlanColumn item3 in ilist_0)
				{
					if (item3 != null)
					{
						num9 += item3.CenterXMm;
						num10 += item3.CenterYMm;
						num11++;
					}
				}
				if (num11 > 0)
				{
					num = num9 / (double)num11;
					num2 = num10 / (double)num11;
				}
			}
			if (num5 < 10.0)
			{
				return 0;
			}
		}
		double num12 = num3 / num5;
		double num13 = 0.0 - num4 / num5;
		double num14 = num12;
		double num15 = Math.Max(200.0, akwrFHC4PUYRcdoe76H6_0.BeamWidth);
		List<MongBangSupport> list3 = new List<MongBangSupport>();
		foreach (MongBangSupport support in akwrFHC4PUYRcdoe76H6_0.Supports)
		{
			if (support != null && NvNiHGDO1MK(support, dictionary, out var double_3, out var double_4))
			{
				double num16 = Math.Abs((double_3 - num) * num13 + (double_4 - num2) * num14);
				double num17 = Math.Max(150.0, (support.Depth <= 0.0) ? support.Width : support.Depth);
				double num18 = 0.5 * num15 + 0.5 * num17 + 80.0;
				if (num16 > num18)
				{
					list3.Add(support);
				}
			}
		}
		if (list3.Count != 0)
		{
			if (akwrFHC4PUYRcdoe76H6_0.ExcludedSupportIds == null)
			{
				akwrFHC4PUYRcdoe76H6_0.ExcludedSupportIds = new HashSet<long>();
			}
			foreach (MongBangSupport item4 in list3)
			{
				akwrFHC4PUYRcdoe76H6_0.Supports.Remove(item4);
				if (item4.ElementIdValue > 0L)
				{
					akwrFHC4PUYRcdoe76H6_0.ExcludedSupportIds.Add(item4.ElementIdValue);
				}
			}
			ok9iHPr4isC(akwrFHC4PUYRcdoe76H6_0);
			return list3.Count;
		}
		return 0;
	}

	public static void vRviHBWNMkx(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, IList<MongBangPlanColumn> ilist_0, IList<MongBangPlanGrid> ilist_1 = null)
	{
		if (akwrFHC4PUYRcdoe76H6_0 != null)
		{
			if (akwrFHC4PUYRcdoe76H6_0.ExcludedSupportIds != null)
			{
				akwrFHC4PUYRcdoe76H6_0.ExcludedSupportIds.Clear();
			}
			else
			{
				akwrFHC4PUYRcdoe76H6_0.ExcludedSupportIds = new HashSet<long>();
			}
			oKViHcYERr0(akwrFHC4PUYRcdoe76H6_0, ilist_0, ilist_1);
		}
	}

	private static bool NvNiHGDO1MK(MongBangSupport mongBangSupport_0, Dictionary<long, MongBangPlanColumn> dictionary_0, out double double_0, out double double_1)
	{
		double_0 = mongBangSupport_0.WorldX;
		double_1 = mongBangSupport_0.WorldY;
		if (Math.Abs(double_0) >= 1E-06 || !(Math.Abs(double_1) < 1E-06) || mongBangSupport_0.ElementIdValue <= 0L || dictionary_0 == null || !dictionary_0.TryGetValue(mongBangSupport_0.ElementIdValue, out var value))
		{
			return true;
		}
		double_0 = value.CenterXMm;
		double_1 = value.CenterYMm;
		return true;
	}

	private static List<MongBangPlanGrid> HnXiHhU2glv(Document document_0, bool bool_0)
	{
		List<MongBangPlanGrid> list = new List<MongBangPlanGrid>();
		try
		{
			bool flag;
			foreach (Grid item in ((!(flag = bool_0 && document_0.ActiveView is ViewPlan)) ? new FilteredElementCollector(document_0) : zCmiHsMlCg4(document_0, bool_0: true)).OfClass(typeof(Grid)).WhereElementIsNotElementType().Cast<Grid>()
				.ToList())
			{
				if (item == null || !item.IsValidObject)
				{
					continue;
				}
				Curve curve = null;
				if (flag && document_0.ActiveView is ViewPlan view)
				{
					try
					{
						IList<Curve> curvesInView = item.GetCurvesInView(DatumExtentType.ViewSpecific, view);
						if (curvesInView != null && curvesInView.Count > 0)
						{
							curve = curvesInView[0];
						}
					}
					catch
					{
					}
				}
				if (curve == null)
				{
					curve = item.Curve;
				}
				if (!(curve == null))
				{
					XYZ endPoint = curve.GetEndPoint(0);
					XYZ endPoint2 = curve.GetEndPoint(1);
					double num = Math.Round(JSZistNK5x3(endPoint.X), 1);
					double num2 = Math.Round(JSZistNK5x3(endPoint.Y), 1);
					double num3 = Math.Round(JSZistNK5x3(endPoint2.X), 1);
					double num4 = Math.Round(JSZistNK5x3(endPoint2.Y), 1);
					if (!(Math.Sqrt((num3 - num) * (num3 - num) + (num4 - num2) * (num4 - num2)) < 10.0))
					{
						list.Add(new MongBangPlanGrid
						{
							Name = (item.Name ?? string.Empty),
							X1Mm = num,
							Y1Mm = num2,
							X2Mm = num3,
							Y2Mm = num4,
							IsVertical = (Math.Abs(num3 - num) < Math.Abs(num4 - num2))
						});
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	private static List<MongBangPlanGrid> pAmiHwhZgQw(Document document_0, double double_0, double double_1, double double_2, double double_3, double double_4 = 1200.0, bool bool_0 = false)
	{
		List<MongBangPlanGrid> list = HnXiHhU2glv(document_0, bool_0);
		List<MongBangPlanGrid> list2 = new List<MongBangPlanGrid>();
		if (list.Count != 0)
		{
			double num = Math.Max(200.0, double_4);
			double double_5 = double_0 - num;
			double double_6 = double_2 + num;
			double double_7 = double_1 - num;
			double double_8 = double_3 + num;
			{
				foreach (MongBangPlanGrid item in list)
				{
					if (item != null && W0NiHQgHx9C(item.X1Mm, item.Y1Mm, item.X2Mm, item.Y2Mm, double_5, double_7, double_6, double_8, out var double_9, out var double_10, out var double_11, out var double_12))
					{
						double num2 = double_11 - double_9;
						double num3 = double_12 - double_10;
						if (!(Math.Sqrt(num2 * num2 + num3 * num3) < 50.0))
						{
							list2.Add(new MongBangPlanGrid
							{
								Name = item.Name,
								X1Mm = Math.Round(double_9, 1),
								Y1Mm = Math.Round(double_10, 1),
								X2Mm = Math.Round(double_11, 1),
								Y2Mm = Math.Round(double_12, 1),
								IsVertical = (Math.Abs(num2) < Math.Abs(num3))
							});
						}
					}
				}
				return list2;
			}
		}
		return list2;
	}

	private static bool W0NiHQgHx9C(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, out double double_8, out double double_9, out double double_10, out double double_11)
	{
		double_8 = double_0;
		double_9 = double_1;
		double_10 = double_2;
		double_11 = double_3;
		double num = double_2 - double_0;
		double num2 = double_3 - double_1;
		double nm6R3kfhGW0 = 0.0;
		double pq2R3o4iMsb = 1.0;
		if (!Fp0iHFk89K4(0.0 - num, double_0 - double_4))
		{
			return false;
		}
		if (!Fp0iHFk89K4(num, double_6 - double_0))
		{
			return false;
		}
		if (Fp0iHFk89K4(0.0 - num2, double_1 - double_5))
		{
			if (!Fp0iHFk89K4(num2, double_7 - double_1))
			{
				return false;
			}
			if (!(nm6R3kfhGW0 > pq2R3o4iMsb))
			{
				double_8 = double_0 + nm6R3kfhGW0 * num;
				double_9 = double_1 + nm6R3kfhGW0 * num2;
				double_10 = double_0 + pq2R3o4iMsb * num;
				double_11 = double_1 + pq2R3o4iMsb * num2;
				return true;
			}
			return false;
		}
		return false;
		bool Fp0iHFk89K4(double num3, double num5)
		{
			if (Math.Abs(num3) >= 1E-09)
			{
				double num4 = num5 / num3;
				if (num3 >= 0.0)
				{
					if (!(num4 >= nm6R3kfhGW0))
					{
						return false;
					}
					if (!(num4 >= pq2R3o4iMsb))
					{
						pq2R3o4iMsb = num4;
					}
				}
				else
				{
					if (num4 > pq2R3o4iMsb)
					{
						return false;
					}
					if (num4 > nm6R3kfhGW0)
					{
						nm6R3kfhGW0 = num4;
					}
				}
				return true;
			}
			return num5 >= 0.0;
		}
	}

	private static bool AE3iH62Rmkj(IList<MongBangStripModel> ilist_0, IList<MongBangPlanColumn> ilist_1, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double J9iR3AP1Fvs = double.MaxValue;
		double AhER3Y763uK = double.MaxValue;
		double FAmR3FYSIFH = double.MinValue;
		double bFvR3dR0ia1 = double.MinValue;
		bool l6CR3ptZ245 = false;
		if (ilist_1 != null)
		{
			foreach (MongBangPlanColumn item in ilist_1)
			{
				if (item != null)
				{
					double num = 0.5 * Math.Sqrt(item.WidthXMm * item.WidthXMm + item.DepthYMm * item.DepthYMm);
					hj8iHYiJ63H(item.CenterXMm - num, item.CenterYMm - num);
					hj8iHYiJ63H(item.CenterXMm + num, item.CenterYMm + num);
				}
			}
		}
		if (ilist_0 != null)
		{
			foreach (MongBangStripModel item2 in ilist_0)
			{
				if (item2 != null)
				{
					ir7iH7vrIao(item2, out var double_4, out var double_5, out var _, out var _, out var double_8, out var double_9, out var _);
					double num2;
					if (item2.B1 <= 0.0)
					{
						num2 = ((item2.Width <= 0.0) ? 600.0 : (item2.Width * 0.5));
					}
					else
					{
						num2 = item2.B1;
					}
					double num3;
					if (item2.B2 > 0.0)
					{
						num3 = item2.B2;
					}
					else
					{
						num3 = ((item2.Width <= 0.0) ? 600.0 : (item2.Width * 0.5));
					}
					hj8iHYiJ63H(double_4 + double_8 * num2, double_5 + double_9 * num2);
					hj8iHYiJ63H(double_4 - double_8 * num3, double_5 - double_9 * num3);
					hj8iHYiJ63H(item2.EndWorldXMm + double_8 * num2, item2.EndWorldYMm + double_9 * num2);
					hj8iHYiJ63H(item2.EndWorldXMm - double_8 * num3, item2.EndWorldYMm - double_9 * num3);
				}
			}
		}
		double_0 = J9iR3AP1Fvs;
		double_1 = AhER3Y763uK;
		double_2 = FAmR3FYSIFH;
		double_3 = bFvR3dR0ia1;
		return l6CR3ptZ245;
		void hj8iHYiJ63H(double num4, double num5)
		{
			if (!(num4 >= J9iR3AP1Fvs))
			{
				J9iR3AP1Fvs = num4;
			}
			if (!(num4 <= FAmR3FYSIFH))
			{
				FAmR3FYSIFH = num4;
			}
			if (!(num5 >= AhER3Y763uK))
			{
				AhER3Y763uK = num5;
			}
			if (num5 > bFvR3dR0ia1)
			{
				bFvR3dR0ia1 = num5;
			}
			l6CR3ptZ245 = true;
		}
	}

	private static string vlIiHr487hd(double double_0, double double_1, double double_2, double double_3, IList<MongBangPlanGrid> ilist_0, double double_4)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return string.Empty;
		}
		double num = double_4;
		string result = string.Empty;
		foreach (MongBangPlanGrid item in ilist_0)
		{
			if (item == null || string.IsNullOrWhiteSpace(item.Name))
			{
				continue;
			}
			double num2 = item.X2Mm - item.X1Mm;
			double num3 = item.Y2Mm - item.Y1Mm;
			double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
			if (num4 < 1.0)
			{
				continue;
			}
			double num5 = num2 / num4;
			double num6 = num3 / num4;
			if (!(Math.Abs(double_2 * num5 + double_3 * num6) > 0.707))
			{
				double val = ((double_0 - item.X1Mm) * num5 + (double_1 - item.Y1Mm) * num6) / num4;
				double num7 = Math.Max(0.0, Math.Min(1.0, val));
				double num8 = item.X1Mm + num7 * num2;
				double num9 = item.Y1Mm + num7 * num3;
				double num10 = Math.Sqrt((double_0 - num8) * (double_0 - num8) + (double_1 - num9) * (double_1 - num9));
				if (num10 <= num)
				{
					num = num10;
					result = item.Name.Trim();
				}
			}
		}
		return result;
	}

	private static List<XsUbuHR3PIGdihtoyQuh> jkGiHXAGIK0(Document document_0, long long_0, double double_0, bool bool_0)
	{
		List<XsUbuHR3PIGdihtoyQuh> list = new List<XsUbuHR3PIGdihtoyQuh>();
		try
		{
			LogicalOrFilter filter = new LogicalOrFilter(new ElementCategoryFilter(BuiltInCategory.OST_StructuralColumns), new ElementCategoryFilter(BuiltInCategory.OST_Walls));
			foreach (Element item in zCmiHsMlCg4(document_0, bool_0).WherePasses(filter).WhereElementIsNotElementType().ToElements())
			{
				bool bool_1;
				if (item == null || !item.IsValidObject || item.Category == null || ((bool_1 = item.Category.Id.HRlnAakAwKx() == -2000011L) && !JH9iHiVMw4r(document_0, item)))
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
				double num = ((boundingBoxXYZ == null) ? double_0 : JSZistNK5x3(boundingBoxXYZ.Min.Z));
				double num2 = ((boundingBoxXYZ == null) ? (double_0 + 3000.0) : JSZistNK5x3(boundingBoxXYZ.Max.Z));
				long num3 = gbliHa3vFNO(item);
				if (long_0 > 0L)
				{
					bool flag = num3 == long_0;
					bool flag2 = boundingBoxXYZ != null && !(num > double_0 + 900.0) && num2 >= double_0 - 800.0;
					if (!flag && !flag2)
					{
						continue;
					}
				}
				MongBangPlanColumn mongBangPlanColumn = cikiH2b7O3U(document_0, item, bool_1, boundingBoxXYZ);
				if (mongBangPlanColumn != null)
				{
					list.Add(new XsUbuHR3PIGdihtoyQuh
					{
						Item = mongBangPlanColumn,
						E3BR3R6CxZA = num,
						tHxR3JqBOCK = num2,
						Ax7R3DTKTcu = num3
					});
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	private static List<XsUbuHR3PIGdihtoyQuh> PNtiH0cUjJd(List<XsUbuHR3PIGdihtoyQuh> list_0, double double_0)
	{
		if (list_0 == null || list_0.Count <= 1)
		{
			return list_0 ?? new List<XsUbuHR3PIGdihtoyQuh>();
		}
		List<XsUbuHR3PIGdihtoyQuh> list = new List<XsUbuHR3PIGdihtoyQuh>();
		foreach (XsUbuHR3PIGdihtoyQuh item in list_0)
		{
			int num = -1;
			for (int i = 0; i < list.Count; i++)
			{
				XsUbuHR3PIGdihtoyQuh xsUbuHR3PIGdihtoyQuh = list[i];
				if (xsUbuHR3PIGdihtoyQuh.Item.IsWall == item.Item.IsWall)
				{
					double num2 = xsUbuHR3PIGdihtoyQuh.Item.CenterXMm - item.Item.CenterXMm;
					double num3 = xsUbuHR3PIGdihtoyQuh.Item.CenterYMm - item.Item.CenterYMm;
					if (num2 * num2 + num3 * num3 <= 2500.0)
					{
						num = i;
						break;
					}
				}
			}
			if (num >= 0)
			{
				XsUbuHR3PIGdihtoyQuh xsUbuHR3PIGdihtoyQuh2 = list[num];
				if (Math.Abs(item.E3BR3R6CxZA - double_0) < Math.Abs(xsUbuHR3PIGdihtoyQuh2.E3BR3R6CxZA - double_0))
				{
					list[num] = item;
				}
			}
			else
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static MongBangPlanColumn cikiH2b7O3U(object object_1, Element element_0, bool bool_0, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		string text = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
		string name;
		if (string.IsNullOrWhiteSpace(text))
		{
			if (string.IsNullOrWhiteSpace(element_0.Name))
			{
				name = ((!bool_0) ? "Cột" : "Vách");
			}
			else
			{
				name = element_0.Name.Trim();
			}
		}
		else
		{
			name = text.Trim();
		}
		double value = 0.0;
		double value2 = 0.0;
		double val = 300.0;
		double val2 = 300.0;
		double num = 0.0;
		if (!bool_0 || !(element_0 is Wall { Location: LocationCurve location } wall) || !(location.Curve != null))
		{
			if (element_0 is FamilyInstance familyInstance)
			{
				Transform transform = familyInstance.GetTransform();
				XYZ xYZ = new XYZ(transform.BasisX.X, transform.BasisX.Y, 0.0);
				num = ((xYZ.GetLength() <= 0.0001) ? 0.0 : Math.Atan2(xYZ.Y, xYZ.X));
				if (boundingBoxXYZ_0 == null)
				{
					if (familyInstance.Location is LocationPoint { Point: not null } locationPoint)
					{
						value = JSZistNK5x3(locationPoint.Point.X);
						value2 = JSZistNK5x3(locationPoint.Point.Y);
					}
				}
				else
				{
					value = JSZistNK5x3(0.5 * (boundingBoxXYZ_0.Min.X + boundingBoxXYZ_0.Max.X));
					value2 = JSZistNK5x3(0.5 * (boundingBoxXYZ_0.Min.Y + boundingBoxXYZ_0.Max.Y));
				}
				List<XYZ> list = Qc0iHkWEDqD(element_0, out var _);
				if (list.Count < 4)
				{
					if (boundingBoxXYZ_0 != null)
					{
						double value3 = JSZistNK5x3(boundingBoxXYZ_0.Max.X - boundingBoxXYZ_0.Min.X);
						double value4 = JSZistNK5x3(boundingBoxXYZ_0.Max.Y - boundingBoxXYZ_0.Min.Y);
						if (Math.Abs(Math.Sin(num)) <= 0.707)
						{
							val = Math.Round(value3, 1);
							val2 = Math.Round(value4, 1);
						}
						else
						{
							val = Math.Round(value4, 1);
							val2 = Math.Round(value3, 1);
						}
					}
				}
				else
				{
					double num2 = Math.Cos(num);
					double num3 = Math.Sin(num);
					double num4 = double.MaxValue;
					double num5 = double.MinValue;
					double num6 = double.MaxValue;
					double num7 = double.MinValue;
					foreach (XYZ item in list)
					{
						double num8 = JSZistNK5x3(item.X);
						double num9 = JSZistNK5x3(item.Y);
						double num10 = num8 * num2 + num9 * num3;
						double num11 = (0.0 - num8) * num3 + num9 * num2;
						if (!(num10 >= num4))
						{
							num4 = num10;
						}
						if (!(num10 <= num5))
						{
							num5 = num10;
						}
						if (!(num11 >= num6))
						{
							num6 = num11;
						}
						if (num11 > num7)
						{
							num7 = num11;
						}
					}
					if (num5 > num4 && num7 > num6)
					{
						val = Math.Round(num5 - num4, 1);
						val2 = Math.Round(num7 - num6, 1);
						double num12 = 0.5 * (num4 + num5);
						double num13 = 0.5 * (num6 + num7);
						value = num12 * num2 - num13 * num3;
						value2 = num12 * num3 + num13 * num2;
					}
				}
			}
			else
			{
				if (boundingBoxXYZ_0 == null)
				{
					return null;
				}
				value = JSZistNK5x3(0.5 * (boundingBoxXYZ_0.Min.X + boundingBoxXYZ_0.Max.X));
				value2 = JSZistNK5x3(0.5 * (boundingBoxXYZ_0.Min.Y + boundingBoxXYZ_0.Max.Y));
				val = Math.Max(100.0, Math.Round(JSZistNK5x3(boundingBoxXYZ_0.Max.X - boundingBoxXYZ_0.Min.X), 1));
				val2 = Math.Max(100.0, Math.Round(JSZistNK5x3(boundingBoxXYZ_0.Max.Y - boundingBoxXYZ_0.Min.Y), 1));
			}
		}
		else
		{
			XYZ endPoint = location.Curve.GetEndPoint(0);
			XYZ endPoint2 = location.Curve.GetEndPoint(1);
			XYZ xYZ2 = 0.5 * (endPoint + endPoint2);
			value = JSZistNK5x3(xYZ2.X);
			value2 = JSZistNK5x3(xYZ2.Y);
			double x = endPoint2.X - endPoint.X;
			num = Math.Atan2(endPoint2.Y - endPoint.Y, x);
			val = Math.Max(100.0, Math.Round(JSZistNK5x3(location.Curve.Length), 1));
			val2 = Math.Max(100.0, Math.Round(JSZistNK5x3(wall.Width), 1));
		}
		return new MongBangPlanColumn
		{
			ElementIdValue = element_0.Id.HRlnAakAwKx(),
			Name = name,
			CenterXMm = Math.Round(value, 1),
			CenterYMm = Math.Round(value2, 1),
			WidthXMm = Math.Max(80.0, val),
			DepthYMm = Math.Max(80.0, val2),
			RotationRad = num,
			IsWall = bool_0
		};
	}

	private static bool H1PiHfx36Mj(string string_2)
	{
		if (!string.IsNullOrWhiteSpace(string_2))
		{
			if (H9IiHnvr18B(string_2, "mong don") || H9IiHnvr18B(string_2, "móng đơn") || H9IiHnvr18B(string_2, "mong coc") || H9IiHnvr18B(string_2, "móng cọc") || H9IiHnvr18B(string_2, "dai coc") || H9IiHnvr18B(string_2, "đài cọc") || H9IiHnvr18B(string_2, "pilecap") || H9IiHnvr18B(string_2, "pile cap") || H9IiHnvr18B(string_2, "isolated") || H9IiHnvr18B(string_2, "pad footing") || H9IiHnvr18B(string_2, "betonglot") || H9IiHnvr18B(string_2, "be tong lot"))
			{
				return true;
			}
			return H9IiHnvr18B(string_2, "bê tông lót");
		}
		return false;
	}

	private static bool x52iHIuQosh(Document document_0, Element element_0)
	{
		if (element_0 == null || element_0.Category == null)
		{
			return false;
		}
		if (!(element_0 is Floor))
		{
			string string_ = gEuiHU1MnLe(document_0, element_0);
			bool flag = POViHLfEAJL(string_);
			if (!H1PiHfx36Mj(string_) || flag)
			{
				if (!(element_0 is WallFoundation))
				{
					if (flag)
					{
						return true;
					}
					if (element_0.Location is LocationCurve locationCurve && locationCurve.Curve != null)
					{
						return JSZistNK5x3(locationCurve.Curve.Length) >= 150.0;
					}
					BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
					if (boundingBoxXYZ == null)
					{
						return false;
					}
					double val = JSZistNK5x3(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X);
					double val2 = JSZistNK5x3(boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y);
					return Math.Max(val, val2) >= 150.0;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private static bool oHkiHyhaOrC(Document document_0, Element element_0, long long_0, double double_0, double double_1, bool bool_0)
	{
		if (element_0 == null || element_0.Category == null)
		{
			return false;
		}
		if (!(element_0 is Floor))
		{
			long num = element_0.Category.Id.HRlnAakAwKx();
			string string_ = gEuiHU1MnLe(document_0, element_0);
			bool flag = POViHLfEAJL(string_);
			if (!H1PiHfx36Mj(string_) || flag)
			{
				if (num == -2001320L)
				{
					if (zRHiHCpiAnb(element_0))
					{
						return false;
					}
					if (long_0 == 0L && !flag)
					{
						return false;
					}
				}
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
				double num2 = ((boundingBoxXYZ == null) ? double_0 : JSZistNK5x3(0.5 * (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z)));
				long num3 = gbliHa3vFNO(element_0);
				if (long_0 <= 0L)
				{
					if (num == -2001320L && !bool_0 && !flag && !(Math.Abs(num2 - double_1) <= 2200.0))
					{
						return false;
					}
				}
				else
				{
					bool flag2 = num3 == long_0;
					if (num != -2001320L)
					{
						if (!flag2 && Math.Abs(num2 - double_0) > 4500.0)
						{
							return false;
						}
					}
					else if (!flag2 && (!flag || !(Math.Abs(num2 - double_0) <= 2500.0)))
					{
						return false;
					}
				}
				if (!(element_0 is WallFoundation))
				{
					if (!flag)
					{
						if (!(element_0.Location is LocationCurve locationCurve) || !(locationCurve.Curve != null))
						{
							if (boundingBoxXYZ == null)
							{
								return false;
							}
							double val = JSZistNK5x3(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X);
							double val2 = JSZistNK5x3(boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y);
							double num4 = Math.Max(val, val2);
							double num5 = Math.Max(1.0, Math.Min(val, val2));
							if (num4 / num5 < 1.4)
							{
								List<XYZ> list = Qc0iHkWEDqD(element_0, out var list_);
								if (list.Count >= 4)
								{
									oxKiHA2LtMG(element_0, list, list_, out var _, out var xyz_2, out var double_2);
									XYZ xYZ = new XYZ(0.0 - xyz_2.Y, xyz_2.X, 0.0);
									double num6 = double.MaxValue;
									double num7 = double.MinValue;
									foreach (XYZ item in list)
									{
										double num8 = item.X * xYZ.X + item.Y * xYZ.Y;
										if (!(num8 >= num6))
										{
											num6 = num8;
										}
										if (num8 > num7)
										{
											num7 = num8;
										}
									}
									double num9 = JSZistNK5x3(double_2);
									double num10 = Math.Max(1.0, JSZistNK5x3(num7 - num6));
									if (!(num9 >= 600.0))
									{
										return false;
									}
									return num9 / num10 >= 1.4;
								}
							}
							if (num4 < 600.0)
							{
								return false;
							}
							return num4 / num5 >= 1.4;
						}
						return JSZistNK5x3(locationCurve.Curve.Length) >= 400.0;
					}
					return true;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private static List<List<lJ8m5CR3bNEX95yQkmHk>> WIZiHS7xk0L(List<lJ8m5CR3bNEX95yQkmHk> list_0)
	{
		int count = list_0.Count;
		int[] RY5R3tBaDH8 = new int[count];
		for (int i = 0; i < count; i++)
		{
			RY5R3tBaDH8[i] = i;
		}
		double num = Math.Cos(Math.PI / 36.0);
		for (int j = 0; j < count; j++)
		{
			MongBangStripModel sd0R3vnbI8c = list_0[j].Sd0R3vnbI8c;
			ir7iH7vrIao(sd0R3vnbI8c, out var double_, out var double_2, out var double_3, out var double_4, out var double_5, out var double_6, out var double_7);
			for (int k = j + 1; k < count; k++)
			{
				MongBangStripModel sd0R3vnbI8c2 = list_0[k].Sd0R3vnbI8c;
				if (!(Math.Abs(sd0R3vnbI8c.Width - sd0R3vnbI8c2.Width) <= 50.0) || Math.Abs(sd0R3vnbI8c.BeamWidth - sd0R3vnbI8c2.BeamWidth) > 50.0)
				{
					continue;
				}
				ir7iH7vrIao(sd0R3vnbI8c2, out var _, out var _, out var double_10, out var double_11, out var _, out var _, out var _);
				if (Math.Abs(double_3 * double_10 + double_4 * double_11) < num)
				{
					continue;
				}
				double num2 = 0.5 * (sd0R3vnbI8c2.StartWorldXMm + sd0R3vnbI8c2.EndWorldXMm);
				double num3 = 0.5 * (sd0R3vnbI8c2.StartWorldYMm + sd0R3vnbI8c2.EndWorldYMm);
				if (!(Math.Abs((num2 - double_) * double_5 + (num3 - double_2) * double_6) >= 80.0))
				{
					double val = (sd0R3vnbI8c2.StartWorldXMm - double_) * double_3 + (sd0R3vnbI8c2.StartWorldYMm - double_2) * double_4;
					double val2 = (sd0R3vnbI8c2.EndWorldXMm - double_) * double_3 + (sd0R3vnbI8c2.EndWorldYMm - double_2) * double_4;
					double val3 = Math.Min(val, val2);
					double val4 = Math.Max(val, val2);
					if (Math.Max(0.0, val3) - Math.Min(double_7, val4) < 600.0)
					{
						kHViHpU8hHE(j, k);
					}
				}
			}
		}
		Dictionary<int, List<lJ8m5CR3bNEX95yQkmHk>> dictionary = new Dictionary<int, List<lJ8m5CR3bNEX95yQkmHk>>();
		List<int> list = new List<int>();
		for (int l = 0; l < count; l++)
		{
			int num4 = kgViHddRTxG(l);
			if (!dictionary.TryGetValue(num4, out var value))
			{
				value = (dictionary[num4] = new List<lJ8m5CR3bNEX95yQkmHk>());
				list.Add(num4);
			}
			value.Add(list_0[l]);
		}
		List<List<lJ8m5CR3bNEX95yQkmHk>> list3 = new List<List<lJ8m5CR3bNEX95yQkmHk>>(list.Count);
		foreach (int item in list)
		{
			list3.Add(dictionary[item]);
		}
		return list3;
		void kHViHpU8hHE(int int_0, int int_1)
		{
			int num5 = kgViHddRTxG(int_0);
			int num6 = kgViHddRTxG(int_1);
			if (num5 != num6)
			{
				RY5R3tBaDH8[num6] = num5;
			}
		}
		int kgViHddRTxG(int int_0)
		{
			while (RY5R3tBaDH8[int_0] != int_0)
			{
				RY5R3tBaDH8[int_0] = RY5R3tBaDH8[RY5R3tBaDH8[int_0]];
				int_0 = RY5R3tBaDH8[int_0];
			}
			return int_0;
		}
	}

	private static void OZmiHWdx5n3(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, IList<MongBangPlanColumn> ilist_0)
	{
		oKViHcYERr0(akwrFHC4PUYRcdoe76H6_0, ilist_0);
	}

	private static void zofiH8ADlku(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, MongBangStirrupSpan mongBangStirrupSpan_0, MongBangExtraRebar mongBangExtraRebar_0)
	{
		if (akwrFHC4PUYRcdoe76H6_0 == null || mongBangStirrupSpan_0 == null || mongBangExtraRebar_0 == null)
		{
			return;
		}
		double num = 300.0;
		double num2 = 300.0;
		foreach (MongBangSupport support in akwrFHC4PUYRcdoe76H6_0.Supports)
		{
			if (support.IsActive)
			{
				if (!(Math.Abs(support.Station - mongBangStirrupSpan_0.StartStation) >= 1.0))
				{
					num = ((!(support.Width <= 0.0)) ? support.Width : 300.0);
				}
				if (Math.Abs(support.Station - mongBangStirrupSpan_0.EndStation) < 1.0)
				{
					num2 = ((support.Width <= 0.0) ? 300.0 : support.Width);
				}
			}
		}
		double num3 = mongBangStirrupSpan_0.Length - num * 0.5 - num2 * 0.5;
		double num4 = num3 - 100.0;
		if (num4 < 0.0)
		{
			num4 = num3;
		}
		double num5 = ((akwrFHC4PUYRcdoe76H6_0.TopZoneRatio <= 0.0) ? 4.0 : akwrFHC4PUYRcdoe76H6_0.TopZoneRatio);
		double num6 = ((!(akwrFHC4PUYRcdoe76H6_0.RoundingStepMM <= 0.0)) ? akwrFHC4PUYRcdoe76H6_0.RoundingStepMM : 50.0);
		double num7 = Math.Round(num4 / num5 / num6) * num6;
		if (2.0 * num7 >= num4)
		{
			num7 = num4 / 3.0;
		}
		double value = num7 + 50.0;
		mongBangExtraRebar_0.LeftOffset = value;
		mongBangExtraRebar_0.RightOffset = value;
	}

	private static void tIRiH5yu2BV(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, MongBangSupport mongBangSupport_0, MongBangExtraRebar mongBangExtraRebar_0)
	{
		if (akwrFHC4PUYRcdoe76H6_0 == null || mongBangSupport_0 == null || mongBangExtraRebar_0 == null)
		{
			return;
		}
		MongBangStirrupSpan BcYRZU6A3ku = akwrFHC4PUYRcdoe76H6_0.Spans.FirstOrDefault((MongBangStirrupSpan s) => Math.Abs(s.EndStation - mongBangSupport_0.Station) < 1.0);
		MongBangStirrupSpan a8PRZLWfDeI = akwrFHC4PUYRcdoe76H6_0.Spans.FirstOrDefault((MongBangStirrupSpan s) => Math.Abs(s.StartStation - mongBangSupport_0.Station) < 1.0);
		double num = ((akwrFHC4PUYRcdoe76H6_0.BottomZoneRatio <= 0.0) ? 4.0 : akwrFHC4PUYRcdoe76H6_0.BottomZoneRatio);
		double num2 = ((!(akwrFHC4PUYRcdoe76H6_0.RoundingStepMM <= 0.0)) ? akwrFHC4PUYRcdoe76H6_0.RoundingStepMM : 50.0);
		if (BcYRZU6A3ku != null)
		{
			double num3 = akwrFHC4PUYRcdoe76H6_0.Supports.FirstOrDefault((MongBangSupport s) => s.IsActive && Math.Abs(s.Station - BcYRZU6A3ku.StartStation) < 1.0)?.Width ?? 300.0;
			double num4 = BcYRZU6A3ku.Length - mongBangSupport_0.Width * 0.5 - num3 * 0.5;
			double num5 = num4 - 100.0;
			if (!(num5 >= 0.0))
			{
				num5 = num4;
			}
			double num6 = Math.Round(num5 / num / num2) * num2;
			if (!(2.0 * num6 < num5))
			{
				num6 = num5 / 3.0;
			}
			mongBangExtraRebar_0.LeftOffset = num6 + 50.0;
		}
		else
		{
			mongBangExtraRebar_0.LeftOffset = 0.0;
		}
		if (a8PRZLWfDeI != null)
		{
			double num7 = akwrFHC4PUYRcdoe76H6_0.Supports.FirstOrDefault((MongBangSupport s) => s.IsActive && Math.Abs(s.Station - a8PRZLWfDeI.EndStation) < 1.0)?.Width ?? 300.0;
			double num8 = a8PRZLWfDeI.Length - mongBangSupport_0.Width * 0.5 - num7 * 0.5;
			double num9 = num8 - 100.0;
			if (num9 < 0.0)
			{
				num9 = num8;
			}
			double num10 = Math.Round(num9 / num / num2) * num2;
			if (!(2.0 * num10 < num9))
			{
				num10 = num9 / 3.0;
			}
			mongBangExtraRebar_0.RightOffset = num10 + 50.0;
		}
		else
		{
			mongBangExtraRebar_0.RightOffset = 0.0;
		}
	}

	private static string N2liHuw8wyK(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, List<MongBangPlanGrid> list_0)
	{
		if (akwrFHC4PUYRcdoe76H6_0 == null || list_0 == null || list_0.Count == 0)
		{
			return string.Empty;
		}
		ir7iH7vrIao(akwrFHC4PUYRcdoe76H6_0, out var _, out var _, out var double_3, out var double_4, out var _, out var _, out var _);
		double num = 0.5 * (akwrFHC4PUYRcdoe76H6_0.StartWorldXMm + akwrFHC4PUYRcdoe76H6_0.EndWorldXMm);
		double num2 = 0.5 * (akwrFHC4PUYRcdoe76H6_0.StartWorldYMm + akwrFHC4PUYRcdoe76H6_0.EndWorldYMm);
		double num3 = Math.Cos(Math.PI / 18.0);
		double num4 = Math.Max(900.0, akwrFHC4PUYRcdoe76H6_0.Width * 0.75);
		MongBangPlanGrid mongBangPlanGrid2 = null;
		double num5 = double.MaxValue;
		foreach (MongBangPlanGrid item in list_0)
		{
			if (item == null)
			{
				continue;
			}
			double num6 = item.X2Mm - item.X1Mm;
			double num7 = item.Y2Mm - item.Y1Mm;
			double num8 = Math.Sqrt(num6 * num6 + num7 * num7);
			if (num8 < 1.0)
			{
				continue;
			}
			double num9 = num6 / num8;
			double num10 = num7 / num8;
			if (!(Math.Abs(double_3 * num9 + double_4 * num10) < num3))
			{
				double num11 = 0.0 - num10;
				double num12 = num9;
				double num13 = Math.Abs((num - item.X1Mm) * num11 + (num2 - item.Y1Mm) * num12);
				if (num13 <= num4 && num13 < num5)
				{
					num5 = num13;
					mongBangPlanGrid2 = item;
				}
			}
		}
		if (mongBangPlanGrid2 == null || string.IsNullOrWhiteSpace(mongBangPlanGrid2.Name))
		{
			return string.Empty;
		}
		string text = mongBangPlanGrid2.Name.Trim();
		if (H9IiHnvr18B(text, "trục") || H9IiHnvr18B(text, "truc"))
		{
			return text;
		}
		return "Trục " + text;
	}

	private static void UaFiH18oe2n(MongBangPlanData mongBangPlanData_0)
	{
		double SikRZC1CdU1 = double.MaxValue;
		double AFQRZeRJfEJ = double.MaxValue;
		double fgTRZiZEVJb = double.MinValue;
		double AuyRZlE3m1H = double.MinValue;
		bool CyPRZMFYXlB = false;
		foreach (MongBangPlanGrid grid in mongBangPlanData_0.Grids)
		{
			EAViHtMGRMf(grid.X1Mm, grid.Y1Mm);
			EAViHtMGRMf(grid.X2Mm, grid.Y2Mm);
		}
		foreach (MongBangPlanColumn column in mongBangPlanData_0.Columns)
		{
			double num = 0.5 * Math.Sqrt(column.WidthXMm * column.WidthXMm + column.DepthYMm * column.DepthYMm);
			EAViHtMGRMf(column.CenterXMm - num, column.CenterYMm - num);
			EAViHtMGRMf(column.CenterXMm + num, column.CenterYMm + num);
		}
		foreach (MongBangStripModel strip in mongBangPlanData_0.Strips)
		{
			ir7iH7vrIao(strip, out var double_, out var double_2, out var _, out var _, out var double_5, out var double_6, out var _);
			double num2;
			if (strip.B1 <= 0.0)
			{
				num2 = ((!(strip.Width > 0.0)) ? 600.0 : (strip.Width * 0.5));
			}
			else
			{
				num2 = strip.B1;
			}
			double num3;
			if (strip.B2 > 0.0)
			{
				num3 = strip.B2;
			}
			else
			{
				num3 = ((!(strip.Width > 0.0)) ? 600.0 : (strip.Width * 0.5));
			}
			EAViHtMGRMf(double_ + double_5 * num2, double_2 + double_6 * num2);
			EAViHtMGRMf(double_ - double_5 * num3, double_2 - double_6 * num3);
			EAViHtMGRMf(strip.EndWorldXMm + double_5 * num2, strip.EndWorldYMm + double_6 * num2);
			EAViHtMGRMf(strip.EndWorldXMm - double_5 * num3, strip.EndWorldYMm - double_6 * num3);
		}
		if (!CyPRZMFYXlB)
		{
			mongBangPlanData_0.MinXMm = 0.0;
			mongBangPlanData_0.MinYMm = 0.0;
			mongBangPlanData_0.MaxXMm = 10000.0;
			mongBangPlanData_0.MaxYMm = 10000.0;
		}
		else
		{
			mongBangPlanData_0.MinXMm = SikRZC1CdU1;
			mongBangPlanData_0.MinYMm = AFQRZeRJfEJ;
			mongBangPlanData_0.MaxXMm = fgTRZiZEVJb;
			mongBangPlanData_0.MaxYMm = AuyRZlE3m1H;
		}
		void EAViHtMGRMf(double num4, double num5)
		{
			if (!(num4 >= SikRZC1CdU1))
			{
				SikRZC1CdU1 = num4;
			}
			if (!(num4 <= fgTRZiZEVJb))
			{
				fgTRZiZEVJb = num4;
			}
			if (!(num5 >= AFQRZeRJfEJ))
			{
				AFQRZeRJfEJ = num5;
			}
			if (num5 > AuyRZlE3m1H)
			{
				AuyRZlE3m1H = num5;
			}
			CyPRZMFYXlB = true;
		}
	}

	private static void ir7iH7vrIao(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, out double double_0, out double double_1, out double double_2, out double double_3, out double double_4, out double double_5, out double double_6)
	{
		double_0 = akwrFHC4PUYRcdoe76H6_0.StartWorldXMm;
		double_1 = akwrFHC4PUYRcdoe76H6_0.StartWorldYMm;
		double num = akwrFHC4PUYRcdoe76H6_0.EndWorldXMm - double_0;
		double num2 = akwrFHC4PUYRcdoe76H6_0.EndWorldYMm - double_1;
		double_6 = Math.Sqrt(num * num + num2 * num2);
		if (double_6 >= 1.0)
		{
			double_2 = num / double_6;
			double_3 = num2 / double_6;
		}
		else
		{
			double_6 = ((akwrFHC4PUYRcdoe76H6_0.Length <= 0.0) ? 1000.0 : akwrFHC4PUYRcdoe76H6_0.Length);
			double_2 = 1.0;
			double_3 = 0.0;
		}
		double_4 = 0.0 - double_3;
		double_5 = double_2;
	}

	private static void r3FiHO3rGyF(MongBangPlanColumn mongBangPlanColumn_0, double double_0, double double_1, double double_2, double double_3, out double double_4, out double double_5)
	{
		double num = Math.Cos(mongBangPlanColumn_0.RotationRad);
		double num2 = Math.Sin(mongBangPlanColumn_0.RotationRad);
		double num3 = num;
		double num4 = num2;
		double num5 = 0.0 - num2;
		double num6 = num;
		double_4 = Math.Abs(mongBangPlanColumn_0.WidthXMm * (num3 * double_0 + num4 * double_1)) + Math.Abs(mongBangPlanColumn_0.DepthYMm * (num5 * double_0 + num6 * double_1));
		double_5 = Math.Abs(mongBangPlanColumn_0.WidthXMm * (num3 * double_2 + num4 * double_3)) + Math.Abs(mongBangPlanColumn_0.DepthYMm * (num5 * double_2 + num6 * double_3));
	}

	private static bool djniHqbFiPG(double double_0, double double_1)
	{
		if (Math.Abs(double_0) >= 0.15)
		{
			return double_0 < 0.0;
		}
		return double_1 < 0.0;
	}

	private static bool BCYiHg88BgW(MongBangStripModel akwrFHC4PUYRcdoe76H6_0)
	{
		double num = Math.Abs(akwrFHC4PUYRcdoe76H6_0.EndWorldXMm - akwrFHC4PUYRcdoe76H6_0.StartWorldXMm);
		double num2 = Math.Abs(akwrFHC4PUYRcdoe76H6_0.EndWorldYMm - akwrFHC4PUYRcdoe76H6_0.StartWorldYMm);
		return num >= num2;
	}

	private static long gbliHa3vFNO(Element element_0)
	{
		if (element_0 == null)
		{
			return -1L;
		}
		ElementId elementId = element_0.LevelId;
		if (elementId == null || elementId == ElementId.InvalidElementId)
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM) ?? element_0.get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT) ?? element_0.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM) ?? element_0.get_Parameter(BuiltInParameter.FAMILY_LEVEL_PARAM) ?? element_0.get_Parameter(BuiltInParameter.SCHEDULE_LEVEL_PARAM);
			if (parameter != null && parameter.StorageType == StorageType.ElementId)
			{
				elementId = parameter.AsElementId();
			}
		}
		if (!(elementId != null) || !(elementId != ElementId.InvalidElementId))
		{
			return -1L;
		}
		return elementId.HRlnAakAwKx();
	}

	private static string DYliHKgIv3c(Document document_0, Element element_0)
	{
		long num = gbliHa3vFNO(element_0);
		if (num <= 0L || !(document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(num)) is Level level) || string.IsNullOrWhiteSpace(level.Name))
		{
			return string.Empty;
		}
		return level.Name;
	}

	private static double gEmiHEAXhCc(Document document_0, Element element_0)
	{
		if (document_0 == null)
		{
			return 0.0;
		}
		try
		{
			BasePoint projectBasePoint = BasePoint.GetProjectBasePoint(document_0);
			if (projectBasePoint != null)
			{
				return projectBasePoint.Position.Z;
			}
		}
		catch
		{
		}
		long num = gbliHa3vFNO(element_0);
		if (num <= 0L || !(document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(num)) is Level level))
		{
			Level level2 = new FilteredElementCollector(document_0).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault();
			if (level2 != null)
			{
				return level2.ProjectElevation - level2.Elevation;
			}
			return 0.0;
		}
		return level.ProjectElevation - level.Elevation;
	}

	private static bool ShyiH4DXA11(Document document_0, Element element_0, string[] string_2, Action<double> action_0)
	{
		string[] array = string_2;
		foreach (string string_3 in array)
		{
			if (gYQiHoHZMry(element_0, string_3, action_0))
			{
				return true;
			}
		}
		Element element = document_0.GetElement(element_0.GetTypeId());
		if (element != null)
		{
			array = string_2;
			foreach (string string_4 in array)
			{
				if (gYQiHoHZMry(element, string_4, action_0))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool gYQiHoHZMry(Element element_0, string string_2, Action<double> action_0)
	{
		Parameter parameter = element_0.LookupParameter(string_2);
		if (parameter != null && parameter.StorageType == StorageType.Double && parameter.HasValue)
		{
			double num = JSZistNK5x3(parameter.AsDouble());
			if (num > 0.0)
			{
				action_0(Math.Round(num, 1));
				return true;
			}
		}
		return false;
	}

	private static List<XYZ> Qc0iHkWEDqD(Element element_0, out List<XYZ> list_0)
	{
		List<XYZ> list = new List<XYZ>();
		list_0 = new List<XYZ>();
		if (element_0 != null)
		{
			List<Solid> list2 = new List<Solid>();
			try
			{
				using Options options = new Options
				{
					DetailLevel = ViewDetailLevel.Fine,
					ComputeReferences = false
				};
				using GeometryElement geometryElement = element_0.get_Geometry(options);
				if (geometryElement == null)
				{
					return list;
				}
				Solid solid = null;
				double num = 0.0;
				foreach (GeometryObject item in geometryElement)
				{
					if (!(item is Solid solid2))
					{
						if (!(item is GeometryInstance geometryInstance))
						{
							continue;
						}
						using GeometryElement geometryElement2 = geometryInstance.GetInstanceGeometry();
						if (geometryElement2 == null)
						{
							continue;
						}
						foreach (GeometryObject item2 in geometryElement2)
						{
							if (item2 is Solid solid3)
							{
								list2.Add(solid3);
								if (solid3.Volume > num)
								{
									num = solid3.Volume;
									solid = solid3;
								}
							}
						}
					}
					else
					{
						list2.Add(solid2);
						if (solid2.Volume > num)
						{
							num = solid2.Volume;
							solid = solid2;
						}
					}
				}
				if (solid != null)
				{
					foreach (Edge edge in solid.Edges)
					{
						if (edge.AsCurve() is Line { Direction: var direction } && Math.Abs(direction.Z) < 0.01)
						{
							XYZ xYZ = new XYZ(direction.X, direction.Y, 0.0);
							if (xYZ.GetLength() > 0.0001)
							{
								list_0.Add(xYZ.Normalize());
							}
						}
						foreach (XYZ item3 in edge.Tessellate())
						{
							list.Add(item3);
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				foreach (Solid item4 in list2)
				{
					try
					{
						item4?.Dispose();
					}
					catch
					{
					}
				}
			}
			return list;
		}
		return list;
	}

	private static void oxKiHA2LtMG(object object_1, List<XYZ> list_0, List<XYZ> list_1, out XYZ xyz_0, out XYZ xyz_1, out double double_0)
	{
		List<XYZ> list = new List<XYZ>
		{
			XYZ.BasisX,
			XYZ.BasisY
		};
		if (object_1 is FamilyInstance familyInstance)
		{
			Transform transform = familyInstance.GetTransform();
			XYZ xYZ = new XYZ(transform.BasisX.X, transform.BasisX.Y, 0.0);
			XYZ xYZ2 = new XYZ(transform.BasisY.X, transform.BasisY.Y, 0.0);
			if (!(xYZ.GetLength() <= 0.001))
			{
				list.Add(xYZ.Normalize());
			}
			if (xYZ2.GetLength() > 0.001)
			{
				list.Add(xYZ2.Normalize());
			}
		}
		if (list_1 != null)
		{
			foreach (XYZ item in list_1)
			{
				bool flag = false;
				foreach (XYZ item2 in list)
				{
					if (!(Math.Abs(item2.X * item.X + item2.Y * item.Y) <= 0.999))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(item);
				}
			}
		}
		XYZ xYZ3 = XYZ.BasisX;
		double num = double.MaxValue;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		foreach (XYZ item3 in list)
		{
			XYZ xYZ4 = new XYZ(0.0 - item3.Y, item3.X, 0.0).Normalize();
			double num7 = double.MaxValue;
			double num8 = double.MinValue;
			double num9 = double.MaxValue;
			double num10 = double.MinValue;
			foreach (XYZ item4 in list_0)
			{
				double num11 = item4.X * item3.X + item4.Y * item3.Y;
				double num12 = item4.X * xYZ4.X + item4.Y * xYZ4.Y;
				if (!(num11 >= num7))
				{
					num7 = num11;
				}
				if (!(num11 <= num8))
				{
					num8 = num11;
				}
				if (!(num12 >= num9))
				{
					num9 = num12;
				}
				if (num12 > num10)
				{
					num10 = num12;
				}
			}
			double num13 = num8 - num7;
			double num14 = num10 - num9;
			double num15 = num13 * num14;
			if (num15 < num && num15 > 0.001)
			{
				num = num15;
				xYZ3 = item3;
				num2 = num13;
				num3 = num14;
				num4 = num7;
				num5 = num9;
				num6 = num10;
			}
		}
		if (num3 > num2)
		{
			xYZ3 = new XYZ(0.0 - xYZ3.Y, xYZ3.X, 0.0).Normalize();
			XYZ xYZ5 = new XYZ(0.0 - xYZ3.Y, xYZ3.X, 0.0).Normalize();
			double num16 = double.MaxValue;
			double num17 = double.MinValue;
			double num18 = double.MaxValue;
			double num19 = double.MinValue;
			foreach (XYZ item5 in list_0)
			{
				double num20 = item5.X * xYZ3.X + item5.Y * xYZ3.Y;
				double num21 = item5.X * xYZ5.X + item5.Y * xYZ5.Y;
				if (!(num20 >= num16))
				{
					num16 = num20;
				}
				if (!(num20 <= num17))
				{
					num17 = num20;
				}
				if (!(num21 >= num18))
				{
					num18 = num21;
				}
				if (num21 > num19)
				{
					num19 = num21;
				}
			}
			num2 = num17 - num16;
			num4 = num16;
			num5 = num18;
			num6 = num19;
		}
		XYZ xYZ6 = new XYZ(0.0 - xYZ3.Y, xYZ3.X, 0.0).Normalize();
		double num22 = 0.5 * (num5 + num6);
		xyz_0 = xYZ3 * num4 + xYZ6 * num22;
		xyz_1 = xYZ3;
		double_0 = num2;
	}

	static MongBangRevitHelper()
	{
		HGKiHzyOeE5 = new string[11]
		{
			"tường xây", "tuong xay", "gạch", "gach", "brick", "kiến trúc", "kien truc", "vách kính", "vach kinh", "partition",
			"blockwork"
		};
		pCIiUVHCACb = new string[9] { "dầm móng", "dam mong", "giằng móng", "giang mong", "móng băng", "mong bang", "mongbang", "wall foundation", "strip" };
	}

	internal static bool zdyZa9wt6pLJi9p4D96k()
	{
		return pfdWbiwtQ8wXqmMAFxnZ == null;
	}
}
