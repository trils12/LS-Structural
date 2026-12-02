using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;

using View = Autodesk.Revit.DB.View;

internal static class FoundationViewMarkHelper
{
	internal static object OU9ZWpwQtZfCoJScgrjp;

	public static FoundationMarkMatcher FTDUAyU7r4H(Document document_0)
	{
		Dictionary<ElementId, string> dictionary = new Dictionary<ElementId, string>();
		if (document_0 != null)
		{
			try
			{
				foreach (Element item in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements())
				{
					string value = item.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString()?.Trim();
					if (!string.IsNullOrWhiteSpace(value))
					{
						dictionary[item.Id] = value;
					}
				}
			}
			catch
			{
			}
			return new FoundationMarkMatcher(dictionary);
		}
		return new FoundationMarkMatcher(dictionary);
	}

	public static FoundationViewMarkMatch x9VUAS3kWDw(Document document_0, object object_1, FoundationMarkMatcher foundationMarkMatcher_0, HashSet<string> hashSet_0)
	{
		FoundationViewMarkMatch foundationViewMarkMatch2 = new FoundationViewMarkMatch();
		object obj;
		if (object_1 != null)
		{
			obj = ((Element)object_1).Id;
			if (obj != null)
			{
				goto IL_0012;
			}
		}
		else
		{
			obj = null;
		}
		obj = ElementId.InvalidElementId;
		goto IL_0012;
		IL_0012:
		foundationViewMarkMatch2.ViewId = (ElementId)obj;
		foundationViewMarkMatch2.IsSectionLike = eJvUAWEDmGX((View)object_1);
		FoundationViewMarkMatch foundationViewMarkMatch3 = foundationViewMarkMatch2;
		if (document_0 == null || object_1 == null || foundationMarkMatcher_0 == null || hashSet_0 == null || hashSet_0.Count == 0)
		{
			return foundationViewMarkMatch3;
		}
		if (((View)object_1).IsTemplate || ((View)object_1).ViewType == ViewType.DraftingView)
		{
			return foundationViewMarkMatch3;
		}
		ICollection<ElementId> collection;
		try
		{
			collection = new FilteredElementCollector(document_0, ((Element)object_1).Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElementIds();
		}
		catch
		{
			return foundationViewMarkMatch3;
		}
		foreach (ElementId item in collection)
		{
			if (!foundationMarkMatcher_0.GFxUArW2DCD(item, out var string_) || !hashSet_0.Contains(string_))
			{
				continue;
			}
			if (foundationViewMarkMatch3.IsSectionLike)
			{
				Element element = document_0.GetElement(item);
				if (element == null || !iE7UA5t3CrZ((View)object_1, element))
				{
					continue;
				}
			}
			foundationViewMarkMatch3.MatchingMarks.Add(string_);
		}
		return foundationViewMarkMatch3;
	}

	private static bool eJvUAWEDmGX(View view_0)
	{
		if (view_0 != null)
		{
			if (view_0.ViewType != ViewType.Section)
			{
				if (view_0.ViewType == ViewType.Detail)
				{
					try
					{
						return Math.Abs(view_0.ViewDirection.Normalize().DotProduct(XYZ.BasisZ)) < 0.75;
					}
					catch
					{
						return false;
					}
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static bool wLmUA8UIFQo(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = iW3UA1WxbZ3(string_0).ToUpperInvariant();
			if (!Regex.IsMatch(text, "(?<![A-Z0-9])C[\\s_.-]*\\d+[A-Z0-9]*(?![A-Z0-9])"))
			{
				return false;
			}
			if (text.IndexOf("MCN", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("CHI TIET COT", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			return Regex.IsMatch(text, "(?<![A-Z0-9])COT(?![A-Z0-9])");
		}
		return false;
	}

	private static bool iE7UA5t3CrZ(View view_0, Element element_0)
	{
		XYZ xyz_;
		XYZ origin;
		try
		{
			xyz_ = view_0.ViewDirection.Normalize();
			origin = view_0.Origin;
		}
		catch
		{
			return false;
		}
		BoundingBoxXYZ boundingBoxXYZ = null;
		try
		{
			boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		}
		catch
		{
		}
		if (boundingBoxXYZ == null)
		{
			return false;
		}
		double double_ = UnitUtils.ConvertToInternalUnits(2.0, UnitTypeId.Millimeters);
		return SlXUAueCE5Q(boundingBoxXYZ, xyz_, origin, double_);
	}

	private static bool SlXUAueCE5Q(BoundingBoxXYZ boundingBoxXYZ_0, XYZ xyz_0, XYZ xyz_1, double double_0)
	{
		double num = double.MaxValue;
		double num2 = double.MinValue;
		for (int i = 0; i <= 1; i++)
		{
			for (int j = 0; j <= 1; j++)
			{
				for (int k = 0; k <= 1; k++)
				{
					XYZ point = new XYZ((i == 0) ? boundingBoxXYZ_0.Min.X : boundingBoxXYZ_0.Max.X, (j != 0) ? boundingBoxXYZ_0.Max.Y : boundingBoxXYZ_0.Min.Y, (k != 0) ? boundingBoxXYZ_0.Max.Z : boundingBoxXYZ_0.Min.Z);
					double val = (boundingBoxXYZ_0.Transform.OfPoint(point) - xyz_1).DotProduct(xyz_0);
					num = Math.Min(num, val);
					num2 = Math.Max(num2, val);
				}
			}
		}
		if (num > double_0)
		{
			return false;
		}
		return num2 >= 0.0 - double_0;
	}

	private static string iW3UA1WxbZ3(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return string.Empty;
		}
		return new string((from c in string_0.Normalize(NormalizationForm.FormD)
			where CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark
			select c).ToArray()).Replace('đ', 'd').Replace('Đ', 'D');
	}

	internal static bool ElOEhLwQzWGh5vyVXeC3()
	{
		return OU9ZWpwQtZfCoJScgrjp == null;
	}
}
