using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class Section2DDraftingViewCreator
{
	internal static object E6PdvZw4UiAQT31cuYZ2;

	public static ViewSection UYaCDkbFOt4(Document document_0, Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0, Section2DSubViewMode section2DSubViewMode_0, ElementId elementId_0, ElementId elementId_1, out XYZ xyz_0)
	{
		xyz_0 = XYZ.Zero;
		if (document_0 == null || section2DElementItem_0 == null)
		{
			return null;
		}
		Element element = section2DElementItem_0.ElementIds?.Select((ElementId id) => document_0.GetElement(id)).FirstOrDefault((Element e) => e?.IsValidObject ?? false);
		if (element == null)
		{
			return null;
		}
		BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			ViewFamilyType viewFamilyType = null;
			if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId)
			{
				viewFamilyType = document_0.GetElement(elementId_0) as ViewFamilyType;
			}
			if (viewFamilyType == null)
			{
				viewFamilyType = new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Detail) ?? new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Section);
			}
			if (viewFamilyType == null)
			{
				return null;
			}
			string txbRL15QDHB = nwLCbVromo7(section2DElementItem_0, section2DPresentationSpec_0, section2DSubViewMode_0);
			ViewSection viewSection = new FilteredElementCollector(document_0).OfClass(typeof(ViewSection)).Cast<ViewSection>().FirstOrDefault((ViewSection v) => !v.IsTemplate && string.Equals(v.Name, txbRL15QDHB, StringComparison.OrdinalIgnoreCase));
			BoundingBoxXYZ boundingBoxXYZ2 = vOhCDYGnrwf(element, boundingBoxXYZ, section2DElementItem_0, section2DSubViewMode_0, out xyz_0);
			if (boundingBoxXYZ2 == null)
			{
				return null;
			}
			if (viewSection != null)
			{
				if (lIbCDzIAUh6(document_0, viewSection, boundingBoxXYZ2))
				{
					MHnCDtNGNhP(document_0, viewSection, section2DPresentationSpec_0.ViewScale, elementId_1, section2DPresentationSpec_0.ConcreteMode);
					return viewSection;
				}
				try
				{
					document_0.Delete(viewSection.Id);
					document_0.Regenerate();
				}
				catch
				{
				}
			}
			if ((section2DElementItem_0.Category == Section2DCategory.Column || section2DElementItem_0.Category == Section2DCategory.Wall || (section2DElementItem_0.Category == Section2DCategory.Foundation && section2DSubViewMode_0 == Section2DSubViewMode.Section33)) && viewFamilyType.ViewFamily != ViewFamily.Detail)
			{
				ViewFamilyType viewFamilyType2 = new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Detail);
				if (viewFamilyType2 != null)
				{
					viewFamilyType = viewFamilyType2;
				}
			}
			ViewSection viewSection2 = ((viewFamilyType.ViewFamily != ViewFamily.Detail) ? ViewSection.CreateSection(document_0, viewFamilyType.Id, boundingBoxXYZ2) : ViewSection.CreateDetail(document_0, viewFamilyType.Id, boundingBoxXYZ2));
			if (viewSection2 != null)
			{
				MHnCDtNGNhP(document_0, viewSection2, section2DPresentationSpec_0.ViewScale, elementId_1, section2DPresentationSpec_0.ConcreteMode);
				SetUniqueViewName(document_0, viewSection2, txbRL15QDHB);
				return viewSection2;
			}
			return null;
		}
		return null;
	}

	public static ViewDrafting bNyCDATvECJ(Document document_0, Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0, Section2DSubViewMode section2DSubViewMode_0, ElementId elementId_0)
	{
		if (document_0 == null || section2DElementItem_0 == null)
		{
			return null;
		}
		section2DPresentationSpec_0 = section2DPresentationSpec_0 ?? new Section2DPresentationSpec();
		string string_ = nwLCbVromo7(section2DElementItem_0, section2DPresentationSpec_0, section2DSubViewMode_0);
		return MggCDFkW92s(document_0, string_, section2DPresentationSpec_0, elementId_0);
	}

	public static ViewDrafting MggCDFkW92s(Document document_0, string string_0, Section2DPresentationSpec section2DPresentationSpec_0, ElementId elementId_0)
	{
		if (document_0 == null)
		{
			return null;
		}
		section2DPresentationSpec_0 = section2DPresentationSpec_0 ?? new Section2DPresentationSpec();
		string_0 = MggCbnv7U9d(string_0);
		ViewDrafting viewDrafting = new FilteredElementCollector(document_0).OfClass(typeof(ViewDrafting)).Cast<ViewDrafting>().FirstOrDefault((ViewDrafting v) => !v.IsTemplate && string.Equals(v.Name, string_0, StringComparison.OrdinalIgnoreCase));
		if (viewDrafting == null)
		{
			ViewFamilyType viewFamilyType = new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Drafting);
			if (viewFamilyType == null)
			{
				return null;
			}
			viewDrafting = ViewDrafting.Create(document_0, viewFamilyType.Id);
			if (viewDrafting == null)
			{
				return null;
			}
			SetUniqueViewName(document_0, viewDrafting, string_0);
		}
		try
		{
			viewDrafting.ViewTemplateId = ElementId.InvalidElementId;
		}
		catch
		{
		}
		if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId && document_0.GetElement(elementId_0) is View { IsTemplate: not false } view)
		{
			try
			{
				viewDrafting.ApplyViewTemplateParameters(view);
			}
			catch
			{
			}
			try
			{
				viewDrafting.ViewTemplateId = ElementId.InvalidElementId;
			}
			catch
			{
			}
		}
		try
		{
			viewDrafting.Scale = Math.Max(5, Math.Min(100, section2DPresentationSpec_0.ViewScale));
		}
		catch
		{
		}
		try
		{
			viewDrafting.DetailLevel = ViewDetailLevel.Fine;
		}
		catch
		{
		}
		return viewDrafting;
	}

	private static BoundingBoxXYZ vOhCDYGnrwf(Element element_0, BoundingBoxXYZ boundingBoxXYZ_0, Section2DElementItem section2DElementItem_0, Section2DSubViewMode section2DSubViewMode_0, out XYZ xyz_0)
	{
		XYZ xYZ = (xyz_0 = (boundingBoxXYZ_0.Min + boundingBoxXYZ_0.Max) * 0.5);
		Transform identity = Transform.Identity;
		double num = Math.Max(3.0, (section2DElementItem_0.WidthMm * 0.5 + 750.0) / 304.8);
		double num2 = Math.Max(3.0, (section2DElementItem_0.HeightMm * 0.5 + 750.0) / 304.8);
		double num3 = 1.2;
		switch (section2DElementItem_0.Category)
		{
		case Section2DCategory.Foundation:
		{
			if (section2DSubViewMode_0 != Section2DSubViewMode.Section33)
			{
				xyz_0 = new XYZ(xYZ.X, xYZ.Y, boundingBoxXYZ_0.Min.Z);
				XYZ xYZ19 = ((section2DSubViewMode_0 != Section2DSubViewMode.Section22) ? XYZ.BasisX : XYZ.BasisY);
				XYZ basisZ2 = XYZ.BasisZ;
				XYZ xYZ20 = xYZ19.CrossProduct(basisZ2).Normalize();
				xyz_0 = bowCDdLZFpj(element_0, xyz_0, xYZ19, basisZ2, xYZ20, bool_0: true);
				identity.Origin = xyz_0;
				identity.BasisX = xYZ19;
				identity.BasisY = basisZ2;
				identity.BasisZ = xYZ20;
				double num5 = ((section2DSubViewMode_0 != Section2DSubViewMode.Section22) ? section2DElementItem_0.WidthMm : section2DElementItem_0.LengthMm);
				num = Math.Max(4.5, (num5 * 0.5 + 950.0) / 304.8);
				double y = (section2DElementItem_0.HeightMm + 900.0) / 304.8;
				double y2 = -2.4606299212598426;
				return new BoundingBoxXYZ
				{
					Transform = identity,
					Min = new XYZ(0.0 - num, y2, (0.0 - num3) * 0.4),
					Max = new XYZ(num, y, num3 * 0.6)
				};
			}
			XYZ basisX = XYZ.BasisX;
			XYZ xYZ21 = XYZ.BasisZ.Negate();
			XYZ xYZ22 = xYZ21.CrossProduct(basisX).Normalize();
			xyz_0 = new XYZ(xYZ.X, xYZ.Y, boundingBoxXYZ_0.Max.Z);
			xyz_0 = bowCDdLZFpj(element_0, xyz_0, basisX, xYZ22, xYZ21, bool_0: false);
			identity.Origin = xyz_0;
			identity.BasisX = basisX;
			identity.BasisY = xYZ22;
			identity.BasisZ = xYZ21;
			num = Math.Max(4.5, (section2DElementItem_0.WidthMm * 0.5 + 950.0) / 304.8);
			num2 = Math.Max(4.5, (section2DElementItem_0.LengthMm * 0.5 + 950.0) / 304.8);
			break;
		}
		case Section2DCategory.Wall:
		{
			XYZ xYZ10 = XYZ.BasisX;
			if (element_0.Location is LocationCurve locationCurve2 && locationCurve2.Curve != null)
			{
				XYZ xYZ11 = locationCurve2.Curve.GetEndPoint(1) - locationCurve2.Curve.GetEndPoint(0);
				XYZ xYZ12 = new XYZ(xYZ11.X, xYZ11.Y, 0.0);
				if (xYZ12.GetLength() > 0.0001)
				{
					xYZ10 = xYZ12.Normalize();
				}
			}
			XYZ xYZ13 = XYZ.BasisZ.Negate();
			XYZ xYZ14 = xYZ13.CrossProduct(xYZ10).Normalize();
			xyz_0 = bowCDdLZFpj(element_0, xYZ, xYZ10, xYZ14, xYZ13, bool_0: false);
			identity.Origin = xyz_0;
			identity.BasisX = xYZ10;
			identity.BasisY = xYZ14;
			identity.BasisZ = xYZ13;
			num = Math.Max(4.5, (section2DElementItem_0.LengthMm * 0.5 + 950.0) / 304.8);
			num2 = Math.Max(2.8, (section2DElementItem_0.WidthMm * 0.5 + 750.0) / 304.8);
			break;
		}
		case Section2DCategory.Column:
		{
			XYZ xYZ15 = XYZ.BasisX;
			if (element_0 is FamilyInstance { HandOrientation: not null } familyInstance)
			{
				XYZ xYZ16 = new XYZ(familyInstance.HandOrientation.X, familyInstance.HandOrientation.Y, 0.0);
				if (!(xYZ16.GetLength() <= 0.0001))
				{
					xYZ15 = xYZ16.Normalize();
				}
			}
			XYZ xYZ17 = XYZ.BasisZ.Negate();
			XYZ xYZ18 = xYZ17.CrossProduct(xYZ15).Normalize();
			xyz_0 = bowCDdLZFpj(element_0, xYZ, xYZ15, xYZ18, xYZ17, bool_0: false);
			identity.Origin = xyz_0;
			identity.BasisX = xYZ15;
			identity.BasisY = xYZ18;
			identity.BasisZ = xYZ17;
			num = Math.Max(3.0, (section2DElementItem_0.WidthMm * 0.5 + 850.0) / 304.8);
			num2 = Math.Max(3.0, (section2DElementItem_0.HeightMm * 0.5 + 850.0) / 304.8);
			break;
		}
		case Section2DCategory.Beam:
		{
			XYZ xYZ2 = XYZ.BasisX;
			XYZ xYZ3 = new XYZ(boundingBoxXYZ_0.Min.X, xYZ.Y, xYZ.Z);
			XYZ xYZ4 = new XYZ(boundingBoxXYZ_0.Max.X, xYZ.Y, xYZ.Z);
			if (element_0.Location is LocationCurve locationCurve && locationCurve.Curve != null)
			{
				xYZ3 = locationCurve.Curve.GetEndPoint(0);
				xYZ4 = locationCurve.Curve.GetEndPoint(1);
				XYZ xYZ5 = xYZ4 - xYZ3;
				XYZ xYZ6 = new XYZ(xYZ5.X, xYZ5.Y, 0.0);
				if (!(xYZ6.GetLength() <= 0.0001))
				{
					xYZ2 = xYZ6.Normalize();
				}
			}
			double num4;
			if (section2DSubViewMode_0 != Section2DSubViewMode.Section11)
			{
				num4 = ((section2DSubViewMode_0 != Section2DSubViewMode.Section22) ? 0.85 : 0.5);
			}
			else
			{
				num4 = 0.15;
			}
			XYZ xYZ7 = xYZ3 + (xYZ4 - xYZ3) * num4;
			xyz_0 = new XYZ(xYZ7.X, xYZ7.Y, xYZ.Z);
			XYZ xYZ8 = new XYZ(0.0 - xYZ2.Y, xYZ2.X, 0.0).Normalize();
			XYZ basisZ = XYZ.BasisZ;
			XYZ xYZ9 = xYZ8.CrossProduct(basisZ).Normalize();
			xyz_0 = bowCDdLZFpj(element_0, xyz_0, xYZ8, basisZ, xYZ9, bool_0: false);
			identity.Origin = xyz_0;
			identity.BasisX = xYZ8;
			identity.BasisY = basisZ;
			identity.BasisZ = xYZ9;
			num = Math.Max(3.2, (section2DElementItem_0.WidthMm * 0.5 + 950.0) / 304.8);
			num2 = Math.Max(3.0, (section2DElementItem_0.HeightMm * 0.5 + 750.0) / 304.8);
			break;
		}
		}
		return new BoundingBoxXYZ
		{
			Transform = identity,
			Min = new XYZ(0.0 - num, 0.0 - num2, (0.0 - num3) * 0.4),
			Max = new XYZ(num, num2, num3 * 0.6)
		};
	}

	private static XYZ bowCDdLZFpj(Element element_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, object object_1, bool bool_0)
	{
		if (element_0 != null)
		{
			try
			{
				List<XYZ> list = new List<XYZ>();
				using (Options options = new Options
				{
					DetailLevel = ViewDetailLevel.Fine,
					ComputeReferences = false,
					IncludeNonVisibleObjects = false
				})
				{
					if (element_0 is FamilyInstance familyInstance)
					{
						Transform totalTransform = familyInstance.GetTotalTransform();
						UlfCDpsU5G2(familyInstance.GetOriginalGeometry(options), totalTransform, list);
					}
					if (list.Count == 0)
					{
						UlfCDpsU5G2(element_0.get_Geometry(options), Transform.Identity, list);
					}
				}
				if (list.Count >= 4)
				{
					double num = double.MaxValue;
					double num2 = double.MinValue;
					double num3 = double.MaxValue;
					double num4 = double.MinValue;
					foreach (XYZ item in list)
					{
						XYZ xYZ = item - xyz_0;
						double num5 = xYZ.DotProduct(xyz_1);
						double num6 = xYZ.DotProduct(xyz_2);
						if (!(num5 >= num))
						{
							num = num5;
						}
						if (!(num5 <= num2))
						{
							num2 = num5;
						}
						if (!(num6 >= num3))
						{
							num3 = num6;
						}
						if (num6 > num4)
						{
							num4 = num6;
						}
					}
					if (!(num <= num2) || num3 > num4)
					{
						return xyz_0;
					}
					double num7 = 0.5 * (num + num2);
					double num8 = ((!bool_0) ? (0.5 * (num3 + num4)) : num3);
					return xyz_0 + xyz_1 * num7 + xyz_2 * num8;
				}
				return xyz_0;
			}
			catch
			{
				return xyz_0;
			}
		}
		return xyz_0;
	}

	private static void UlfCDpsU5G2(object object_1, Transform transform_0, List<XYZ> list_0)
	{
		if ((GeometryObject)object_1 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (!(item is Solid { Volume: >1E-06, Faces: not null } solid) || solid.Faces.Size <= 0)
			{
				if (item is GeometryInstance geometryInstance)
				{
					Transform transform_1 = transform_0.Multiply(geometryInstance.Transform);
					UlfCDpsU5G2(geometryInstance.SymbolGeometry, transform_1, list_0);
				}
				continue;
			}
			foreach (Edge edge in solid.Edges)
			{
				IList<XYZ> list = edge.Tessellate();
				if (list == null)
				{
					continue;
				}
				foreach (XYZ item2 in list)
				{
					list_0.Add(transform_0.OfPoint(item2));
				}
			}
		}
	}

	private static void MHnCDtNGNhP(Document document_0, object object_1, int int_0, ElementId elementId_0, ConcreteEdgeMode concreteEdgeMode_0)
	{
		try
		{
			((View)object_1).ViewTemplateId = ElementId.InvalidElementId;
		}
		catch
		{
		}
		if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId && document_0.GetElement(elementId_0) is View { IsTemplate: not false } view)
		{
			try
			{
				((View)object_1).ApplyViewTemplateParameters(view);
			}
			catch
			{
			}
			try
			{
				((View)object_1).ViewTemplateId = ElementId.InvalidElementId;
			}
			catch
			{
			}
		}
		try
		{
			((View)object_1).Scale = Math.Max(5, Math.Min(100, int_0));
		}
		catch
		{
		}
		try
		{
			((View)object_1).DetailLevel = ViewDetailLevel.Fine;
		}
		catch
		{
		}
		try
		{
			((View)object_1).DisplayStyle = DisplayStyle.HLR;
		}
		catch
		{
		}
		try
		{
			((View)object_1).CropBoxActive = true;
		}
		catch
		{
		}
		try
		{
			((View)object_1).CropBoxVisible = false;
		}
		catch
		{
		}
		try
		{
			Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(0);
			}
		}
		catch
		{
		}
		BuiltInCategory[] array = new BuiltInCategory[8]
		{
			BuiltInCategory.OST_Lines,
			BuiltInCategory.OST_DetailComponents,
			BuiltInCategory.OST_TextNotes,
			BuiltInCategory.OST_Dimensions,
			BuiltInCategory.OST_StructuralFraming,
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_Walls,
			BuiltInCategory.OST_StructuralFoundation
		};
		foreach (BuiltInCategory categoryId in array)
		{
			try
			{
				Category category = Category.GetCategory(document_0, categoryId);
				if (category != null && ((View)object_1).CanCategoryBeHidden(category.Id))
				{
					((View)object_1).SetCategoryHidden(category.Id, false);
				}
			}
			catch
			{
			}
		}
	}

	private static bool lIbCDzIAUh6(Document document_0, View view_0, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		if (document_0 == null || view_0 == null || boundingBoxXYZ_0 == null || boundingBoxXYZ_0.Transform == null)
		{
			return false;
		}
		try
		{
			XYZ xYZ = boundingBoxXYZ_0.Transform.BasisX.Normalize();
			XYZ xYZ2 = boundingBoxXYZ_0.Transform.BasisY.Normalize();
			XYZ source = view_0.RightDirection.Normalize();
			XYZ source2 = view_0.UpDirection.Normalize();
			if (!(xYZ.DotProduct(source) >= 0.999) || !(xYZ2.DotProduct(source2) >= 0.999))
			{
				return false;
			}
			view_0.CropBoxActive = true;
			view_0.CropBox = boundingBoxXYZ_0;
			document_0.Regenerate();
			BoundingBoxXYZ cropBox = view_0.CropBox;
			if (cropBox != null && cropBox.Transform != null)
			{
				return Math.Abs((cropBox.Transform.Origin - boundingBoxXYZ_0.Transform.Origin).DotProduct(boundingBoxXYZ_0.Transform.BasisZ.Normalize())) < 0.0032808398950131233;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public static string nwLCbVromo7(Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0, Section2DSubViewMode section2DSubViewMode_0)
	{
		string text = ((!string.IsNullOrWhiteSpace(section2DPresentationSpec_0?.ViewNamePattern)) ? section2DPresentationSpec_0.ViewNamePattern : "CHI TIẾT {CATEGORY} {Mark} - {Level}");
		string newValue = "1-1";
		if (section2DElementItem_0.Category != Section2DCategory.Beam)
		{
			if (section2DElementItem_0.Category == Section2DCategory.Foundation)
			{
				if (section2DSubViewMode_0 != Section2DSubViewMode.Section11)
				{
					newValue = ((section2DSubViewMode_0 == Section2DSubViewMode.Section22) ? "2-2" : "MB");
				}
				else
				{
					newValue = "1-1";
				}
			}
		}
		else if (section2DSubViewMode_0 != Section2DSubViewMode.Section11)
		{
			newValue = ((section2DSubViewMode_0 != Section2DSubViewMode.Section22) ? "3-3" : "2-2");
		}
		else
		{
			newValue = "1-1";
		}
		int num = section2DPresentationSpec_0?.ViewScale ?? 20;
		string newValue2 = (section2DElementItem_0.CategoryDisplay ?? "").ToUpperInvariant();
		if (section2DElementItem_0.Category == Section2DCategory.Foundation && !text.Contains("{SubView}"))
		{
			text += " ({SubView})";
		}
		return MggCbnv7U9d(text.Replace("{CATEGORY}", newValue2).Replace("{Category}", section2DElementItem_0.CategoryDisplay).Replace("{Mark}", section2DElementItem_0.Mark ?? "CK1")
			.Replace("{Level}", section2DElementItem_0.LevelName ?? "T1")
			.Replace("{Size}", section2DElementItem_0.SectionSizeText ?? "")
			.Replace("{L}", section2DElementItem_0.LengthMm.ToString("F0", CultureInfo.InvariantCulture))
			.Replace("{Count}", section2DElementItem_0.Count.ToString(CultureInfo.InvariantCulture))
			.Replace("{Scale}", num.ToString(CultureInfo.InvariantCulture))
			.Replace("{SubView}", newValue));
	}

	public static string MggCbnv7U9d(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "MCN_2D";
		}
		char[] array = new char[13]
		{
			'\\', ':', '{', '}', '[', ']', '|', ';', '<', '>',
			'?', '`', '~'
		};
		string text = string_0.Trim();
		char[] array2 = array;
		foreach (char oldChar in array2)
		{
			text = text.Replace(oldChar, '-');
		}
		return text;
	}

	private static void SetUniqueViewName(object doc, Element view, string baseName)
	{
		string text = MggCbnv7U9d(baseName);
		for (int i = 0; i < 50; i++)
		{
			string name = ((i == 0) ? text : $"{text} ({i})");
			try
			{
				view.Name = name;
				break;
			}
			catch
			{
			}
		}
	}

	internal static bool oFEaZiw4LjL1cYQe8F6y()
	{
		return E6PdvZw4UiAQT31cuYZ2 == null;
	}
}
