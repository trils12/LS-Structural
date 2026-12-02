using System;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class FinPlateRevitPicker
{
	private sealed class wJJ2MxbJTJh1Yvx4YGaJ : ISelectionFilter
	{
		internal static object lejG4df4tbwagBbSCuY8;

		public bool AllowElement(Element element_0)
		{
			if (!(element_0 is FamilyInstance { Category: not null } familyInstance))
			{
				return false;
			}
			return familyInstance.Category.Id.bqynAg4Pog4() == -2001320L;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool qn1tg2f4zbg7c6rwrhrf()
		{
			return lejG4df4tbwagBbSCuY8 == null;
		}
	}

	private sealed class Vp0sKBbJ342GCiNduIfR : ISelectionFilter
	{
		internal static object NIyL3ZfonvGWvdFQAHGR;

		public bool AllowElement(Element element_0)
		{
			if (!(element_0 is FamilyInstance) || element_0.Category == null)
			{
				return false;
			}
			return element_0.Category.Id.bqynAg4Pog4() == -2001320L;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool eAn53Tfos5OX7Jhc8Hk7()
		{
			return NIyL3ZfonvGWvdFQAHGR == null;
		}
	}

	private static object bRT9Pw69G7OodxIn3fmr;

	public static FinPlateInput d7XxGHbxuXA(UIDocument uidocument_0, FinPlateInput finPlateInput_0)
	{
		if (uidocument_0 != null)
		{
			try
			{
				SelectionPromptBanner.Show("Fin Plate", "Chọn Dầm chính mang bản mã, sau đó chọn Dầm phụ; ESC để hủy.");
				FamilyInstance familyInstance = (FamilyInstance)uidocument_0.Document.GetElement(uidocument_0.Selection.PickObject(ObjectType.Element, new wJJ2MxbJTJh1Yvx4YGaJ(), "Chọn dầm chính mang bản mã"));
				FamilyInstance familyInstance2 = (FamilyInstance)uidocument_0.Document.GetElement(uidocument_0.Selection.PickObject(ObjectType.Element, new Vp0sKBbJ342GCiNduIfR(), "Chọn dầm phụ liên kết"));
				if (familyInstance.Id == familyInstance2.Id)
				{
					throw new InvalidOperationException("Hai cấu kiện phải khác nhau.");
				}
				Line line = (familyInstance.Location as LocationCurve)?.Curve as Line;
				Line line2 = (familyInstance2.Location as LocationCurve)?.Curve as Line;
				if (line == null || line2 == null || !(Math.Abs(line.Direction.Z) <= 0.0001) || Math.Abs(line2.Direction.Z) > 0.0001)
				{
					throw new InvalidOperationException("Cả dầm chính và dầm phụ phải là dầm thẳng nằm ngang.");
				}
				if (Math.Abs(line.Direction.DotProduct(line2.Direction)) > 0.001)
				{
					throw new InvalidOperationException("Dầm chính và dầm phụ phải giao vuông góc.");
				}
				FinPlateInput finPlateInput = finPlateInput_0.Copy();
				finPlateInput.HostType = FinPlateHostType.BeamWeb;
				finPlateInput.PrimaryH = Dim(familyInstance, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
				finPlateInput.PrimaryB = Dim(familyInstance, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
				finPlateInput.PrimaryTw = Dim(familyInstance, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_WEBTHICKNESS);
				finPlateInput.PrimaryTf = Dim(familyInstance, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_FLANGETHICKNESS);
				finPlateInput.SecondaryH = Dim(familyInstance2, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
				finPlateInput.SecondaryB = Dim(familyInstance2, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
				finPlateInput.SecondaryTw = Dim(familyInstance2, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_WEBTHICKNESS);
				finPlateInput.SecondaryTf = Dim(familyInstance2, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_FLANGETHICKNESS);
				finPlateInput.PrimaryName = familyInstance.Name;
				finPlateInput.SecondaryName = familyInstance2.Name;
				finPlateInput.PrimaryUniqueId = familyInstance.UniqueId;
				finPlateInput.SecondaryUniqueId = familyInstance2.UniqueId;
				finPlateInput.Source = "Revit: " + uidocument_0.Document.Title + "; đã đọc tiết diện I/H (Dầm chính - Dầm phụ). Xác nhận chi tiết theo thực tế.";
				BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance).get_BoundingBox((View)null);
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)familyInstance2).get_BoundingBox((View)null);
				if (boundingBoxXYZ != null && boundingBoxXYZ2 != null)
				{
					finPlateInput.SecondaryZ = UnitUtils.ConvertFromInternalUnits((boundingBoxXYZ2.Max.Z + boundingBoxXYZ2.Min.Z - boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) / 2.0, UnitTypeId.Millimeters);
				}
				else
				{
					finPlateInput.SecondaryZ = 0.0;
				}
				finPlateInput.BeamStart = (finPlateInput.PrimaryB - finPlateInput.PrimaryTw) / 2.0 + 10.0;
				finPlateInput.UnsupportedReason = "";
				return finPlateInput;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
		}
		throw new InvalidOperationException("Mở tài liệu Revit trước khi chọn đối tượng.");
	}

	private static double Dim(object beam, BuiltInParameter id)
	{
		FamilySymbol symbol = ((FamilyInstance)beam).Symbol;
		object obj;
		if (symbol == null)
		{
			obj = null;
		}
		else
		{
			obj = ((Element)symbol).get_Parameter(id);
			if (obj != null)
			{
				goto IL_0016;
			}
		}
		obj = ((Element)beam).get_Parameter(id);
		goto IL_0016;
		IL_0075:
		object obj2;
		Parameter parameter = (Parameter)obj2;
		if (parameter == null || !parameter.HasValue || parameter.StorageType != StorageType.Double || !(parameter.AsDouble() > 0.0))
		{
			throw new InvalidOperationException("Không đọc được kích thước I/H của " + ((Element)beam).Name + ". Nhập tiết diện thủ công; không dùng kích thước mặc định.");
		}
		return UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
		IL_0016:
		Parameter parameter2 = (Parameter)obj;
		if (parameter2 == null || !parameter2.HasValue || parameter2.StorageType != StorageType.Double || parameter2.AsDouble() <= 0.0)
		{
			string text;
			if (id == BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT)
			{
				text = "h";
			}
			else if (id == BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH)
			{
				text = "b";
			}
			else
			{
				text = ((id != BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_WEBTHICKNESS) ? "tf" : "tw");
			}
			FamilySymbol symbol2 = ((FamilyInstance)beam).Symbol;
			if (symbol2 != null)
			{
				obj2 = symbol2.LookupParameter(text);
				if (obj2 != null)
				{
					goto IL_0075;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = ((Element)beam).LookupParameter(text);
			if (obj2 == null)
			{
				FamilySymbol symbol3 = ((FamilyInstance)beam).Symbol;
				if (symbol3 != null)
				{
					obj2 = symbol3.LookupParameter(text.ToUpperInvariant());
					if (obj2 != null)
					{
						goto IL_0075;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = ((Element)beam).LookupParameter(text.ToUpperInvariant());
			}
			goto IL_0075;
		}
		return UnitUtils.ConvertFromInternalUnits(parameter2.AsDouble(), UnitTypeId.Millimeters);
	}

	internal static bool UJKqdM69hnCjGRfGelve()
	{
		return bRT9Pw69G7OodxIn3fmr == null;
	}
}
