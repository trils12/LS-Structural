using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Management.TagDesigner;

using Parameter = Autodesk.Revit.DB.Parameter;

using Family = Autodesk.Revit.DB.Family;

public class TagFamilyBuilder
{
	internal static object yvFsMewyFCO3mLCLZvq9;

	public static Family LZ0LbvOrxc8(Document document_0, TagLayoutModel tagLayoutModel_0, out string string_0)
	{
		string string_1;
		string string_2;
		return x1eLbGDFTek(document_0, tagLayoutModel_0, out string_0, out string_1, out string_2);
	}

	public static Family kbyLbBdDmqN(Document document_0, TagLayoutModel tagLayoutModel_0, out string string_0, out string string_1)
	{
		string string_2;
		return x1eLbGDFTek(document_0, tagLayoutModel_0, out string_0, out string_1, out string_2);
	}

	public static Family x1eLbGDFTek(Document document_0, TagLayoutModel tagLayoutModel_0, out string string_0, out string string_1, out string string_2)
	{
		if (document_0 != null)
		{
			if (tagLayoutModel_0 != null)
			{
				string_1 = string.Empty;
				string_2 = string.Empty;
				string_0 = tagLayoutModel_0.FamilyName;
				if (string.IsNullOrWhiteSpace(string_0))
				{
					string_0 = "HT_Custom_Tag_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
				}
				BuiltInCategory builtInCategory_ = DfgLb5wcJvu(tagLayoutModel_0.TargetCategoryName);
				Document document = py1LbIhQbe3(document_0, builtInCategory_, string_0, out var string_3);
				bool flag = document != null;
				if (document == null)
				{
					string text = eDVLbu7PDVv(document_0.Application, tagLayoutModel_0.TargetCategoryName);
					if (string.IsNullOrEmpty(text) || !File.Exists(text))
					{
						throw new FileNotFoundException("Khong tim thay file mau Family Template (.rft) phu hop tren may tinh.");
					}
					document = document_0.Application.NewFamilyDocument(text);
					if (document == null)
					{
						throw new InvalidOperationException("Khong the tao moi Family Document tu Template: " + text);
					}
				}
				try
				{
					string string_4;
					using (Transaction transaction = new Transaction(document, "Build Tag Geometry"))
					{
						transaction.Start();
						if (!flag)
						{
							q50LbSjJtcV(document, builtInCategory_);
						}
						View view = nAVLbW2GtUo(document);
						if (view == null)
						{
							throw new InvalidOperationException("Khong tim thay View hop le trong Family Document de tao hinh hoc.");
						}
						nlXLbycAC4L(document);
						hS9Lb8xxF3Z(document, view, tagLayoutModel_0);
						eQiLb6cCuSK(document, view, tagLayoutModel_0, flag, string_3, out string_4);
						transaction.Commit();
					}
					string_1 = string_4;
					string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "TempTags");
					if (!Directory.Exists(text2))
					{
						Directory.CreateDirectory(text2);
					}
					string text3 = Path.Combine(text2, string_0 + ".rfa");
					SaveAsOptions options = new SaveAsOptions
					{
						OverwriteExistingFile = true
					};
					document.SaveAs(text3, options);
					document.Close(saveModified: false);
					string_2 = text3;
					Family family = null;
					using (Transaction transaction2 = new Transaction(document_0, "Load Custom Tag Family"))
					{
						transaction2.Start();
						document_0.LoadFamily(text3, new OverwriteFamilyLoadOptions(), out family);
						if (family == null)
						{
							string EN6PDhCdYM1 = string_0;
							family = new FilteredElementCollector(document_0).OfClass(typeof(Family)).Cast<Family>().FirstOrDefault((Family f) => f.Name.Equals(EN6PDhCdYM1, StringComparison.OrdinalIgnoreCase));
						}
						if (family != null)
						{
							foreach (ElementId familySymbolId in family.GetFamilySymbolIds())
							{
								if (document_0.GetElement(familySymbolId) is FamilySymbol { IsActive: false } familySymbol)
								{
									familySymbol.Activate();
								}
							}
						}
						transaction2.Commit();
					}
					return family;
				}
				catch
				{
					if (document != null)
					{
						try
						{
							document.Close(saveModified: false);
						}
						catch
						{
						}
					}
					throw;
				}
			}
			throw new ArgumentNullException("layoutModel");
		}
		throw new ArgumentNullException("doc");
	}

	private static List<TextElement> tXmLbhhbjxy(Document document_0)
	{
		return (from t in YlILbQWhoqV(document_0)
			where !(t is TextNote)
			select t).ToList();
	}

	private static List<TextNote> ua4Lbw2LAhL(Document document_0)
	{
		return YlILbQWhoqV(document_0).OfType<TextNote>().ToList();
	}

	private static List<TextElement> YlILbQWhoqV(Document document_0)
	{
		try
		{
			return new FilteredElementCollector(document_0).OfClass(typeof(TextElement)).Cast<TextElement>().ToList();
		}
		catch
		{
			return new FilteredElementCollector(document_0).WhereElementIsNotElementType().OfType<TextElement>().ToList();
		}
	}

	private static void eQiLb6cCuSK(Document document_0, Element element_0, TagLayoutModel tagLayoutModel_0, bool bool_0, string string_0, out string string_1)
	{
		string_1 = string.Empty;
		List<TagLabelItem> list = ((tagLayoutModel_0.GeometryItems != null) ? tagLayoutModel_0.GeometryItems.OfType<TagLabelItem>().ToList() : new List<TagLabelItem>());
		List<TextElement> list2 = tXmLbhhbjxy(document_0);
		foreach (TextNote item in ua4Lbw2LAhL(document_0))
		{
			try
			{
				document_0.Delete(item.Id);
			}
			catch
			{
			}
		}
		bool flag;
		int num = ((!(flag = list.Count == 1 && list2.Count > 1)) ? Math.Min(list2.Count, list.Count) : list2.Count);
		int num2 = 0;
		List<string> list3 = new List<string>();
		for (int i = 0; i < num; i++)
		{
			TagLabelItem tagLabelItem2 = (flag ? list[0] : list[i]);
			TextElement textElement = list2[i];
			try
			{
				textElement.HorizontalAlignment = HorizontalTextAlignment.Center;
				textElement.VerticalAlignment = VerticalTextAlignment.Middle;
				LuNLbX6EAGK(document_0, textElement, tagLabelItem2);
				XYZ xYZ = new XYZ(tagLabelItem2.PositionX * 0.0032808398950131233, tagLabelItem2.PositionY * 0.0032808398950131233, 0.0) - textElement.Coord;
				if (xYZ.GetLength() > 1E-09)
				{
					ElementTransformUtils.MoveElement(document_0, textElement.Id, xYZ);
				}
				num2++;
			}
			catch (Exception ex)
			{
				string value = string.Empty;
				try
				{
					Parameter parameter = ((Element)textElement).get_Parameter(BuiltInParameter.TAG_SAMPLE_TEXT);
					object obj2;
					if (parameter != null)
					{
						obj2 = parameter.AsString();
						if (obj2 != null)
						{
							goto IL_0168;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = string.Empty;
					goto IL_0168;
					IL_0168:
					value = (string)obj2;
				}
				catch
				{
				}
				list3.Add(string.IsNullOrWhiteSpace(value) ? $"Id {textElement.Id} ({ex.GetType().Name})" : $"'{value}' ({ex.GetType().Name})");
			}
		}
		int num3 = ((!flag) ? (list.Count - num) : 0);
		for (int j = num; j < list.Count; j++)
		{
			FacLbrZCpEv(document_0, element_0, list[j]);
		}
		if (list.Count == 0)
		{
			return;
		}
		string text = ((list3.Count <= 0) ? string.Empty : $" | {list3.Count} Label KHÔNG dời được: {string.Join("; ", list3)}");
		if (!flag)
		{
			if (num <= 0 || num3 != 0)
			{
				if (num <= 0)
				{
					if (bool_0)
					{
						string_1 = "Family mẫu (" + string_0 + ") không chứa Label nào nên các nhãn được vẽ bằng chữ tĩnh. Hãy mở Family Editor để thêm Label.";
					}
					else
					{
						string_1 = "Family được tạo từ template .rft nên KHÔNG có nhãn động: Revit API không tạo Label được. Hãy nạp sẵn 1 Family Tag cùng loại (đã có Label) vào dự án rồi chạy lại, hoặc thêm Label thủ công trong Family Editor.";
					}
					return;
				}
				string_1 = $"Chỉ có {num} nhãn động (lấy từ {string_0}); {num3} nhãn còn lại được vẽ bằng chữ tĩnh. " + "Revit API không tạo mới Label được - hãy thêm Label trong Family Editor.";
			}
			else
			{
				string_1 = "Nhãn động lấy từ " + string_0 + ". Lưu ý: Revit API không cho phép đổi tham số của Label, muốn đổi tham số hãy sửa Label trong Family Editor.";
			}
		}
		else
		{
			string_1 = $"Đã đưa {num2}/{list2.Count} Label của {string_0} về vị trí nhãn (giữ nguyên các Type ẩn/hiện của family). " + "Tham số hiển thị của Label là của family mẫu — muốn đổi thì bấm 'Sửa Label trong Family Editor'." + text;
		}
	}

	private static void FacLbrZCpEv(Document document_0, Element element_0, TagLabelItem tagLabelItem_0)
	{
		try
		{
			ElementId defaultElementTypeId = document_0.GetDefaultElementTypeId(ElementTypeGroup.TextNoteType);
			if (!(defaultElementTypeId == null) && !(defaultElementTypeId == ElementId.InvalidElementId))
			{
				XYZ position = new XYZ(tagLabelItem_0.PositionX * 0.0032808398950131233, tagLabelItem_0.PositionY * 0.0032808398950131233, 0.0);
				string text = (string.IsNullOrWhiteSpace(tagLabelItem_0.SampleText) ? "Text" : tagLabelItem_0.SampleText);
				TextNote textNote = TextNote.Create(document_0, element_0.Id, position, text, defaultElementTypeId);
				if (textNote != null)
				{
					textNote.HorizontalAlignment = HorizontalTextAlignment.Center;
					textNote.VerticalAlignment = VerticalTextAlignment.Middle;
					LuNLbX6EAGK(document_0, textNote, tagLabelItem_0);
				}
			}
		}
		catch
		{
		}
	}

	private static void LuNLbX6EAGK(Document document_0, Element element_0, TagLabelItem tagLabelItem_0)
	{
		try
		{
			if (!(tagLabelItem_0.FontSizeMm > 0.1) || !(document_0.GetElement(element_0.GetTypeId()) is TextElementType textElementType))
			{
				return;
			}
			string text = ((!string.IsNullOrWhiteSpace(tagLabelItem_0.FontName)) ? tagLabelItem_0.FontName.Trim() : "Arial");
			string text2 = (tagLabelItem_0.IsBold ? "B" : string.Empty) + ((!tagLabelItem_0.IsItalic) ? string.Empty : "I") + (tagLabelItem_0.IsUnderline ? "U" : string.Empty);
			string MOqPDrkmoMd = $"HT_{text}_{tagLabelItem_0.FontSizeMm:0.##}mm" + (string.IsNullOrEmpty(text2) ? string.Empty : ("_" + text2));
			TextElementType textElementType2 = (from id in textElementType.GetSimilarTypes()
				select document_0.GetElement(id) as TextElementType).FirstOrDefault((TextElementType t) => t?.Name.Equals(MOqPDrkmoMd, StringComparison.OrdinalIgnoreCase) ?? false);
			if (textElementType2 == null)
			{
				textElementType2 = textElementType.Duplicate(MOqPDrkmoMd) as TextElementType;
				if (textElementType2 == null)
				{
					return;
				}
				kcPLb0fxnN2(textElementType2, BuiltInParameter.TEXT_FONT, text);
				hLnLb2K1Gq2(textElementType2, BuiltInParameter.TEXT_SIZE, tagLabelItem_0.FontSizeMm * 0.0032808398950131233);
				kF0Lbf9TsBU(textElementType2, BuiltInParameter.TEXT_STYLE_BOLD, tagLabelItem_0.IsBold ? 1 : 0);
				kF0Lbf9TsBU(textElementType2, BuiltInParameter.TEXT_STYLE_ITALIC, tagLabelItem_0.IsItalic ? 1 : 0);
				kF0Lbf9TsBU(textElementType2, BuiltInParameter.TEXT_STYLE_UNDERLINE, tagLabelItem_0.IsUnderline ? 1 : 0);
			}
			if (textElementType2.Id != element_0.GetTypeId())
			{
				element_0.ChangeTypeId(textElementType2.Id);
			}
		}
		catch
		{
		}
	}

	private static void kcPLb0fxnN2(Element element_0, BuiltInParameter builtInParameter_0, string string_0)
	{
		try
		{
			Parameter parameter = element_0.get_Parameter(builtInParameter_0);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(string_0);
			}
		}
		catch
		{
		}
	}

	private static void hLnLb2K1Gq2(Element element_0, BuiltInParameter builtInParameter_0, double double_0)
	{
		try
		{
			Parameter parameter = element_0.get_Parameter(builtInParameter_0);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(double_0);
			}
		}
		catch
		{
		}
	}

	private static void kF0Lbf9TsBU(Element element_0, BuiltInParameter builtInParameter_0, int int_0)
	{
		try
		{
			Parameter parameter = element_0.get_Parameter(builtInParameter_0);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(int_0);
			}
		}
		catch
		{
		}
	}

	private static Document py1LbIhQbe3(Document document_0, BuiltInCategory builtInCategory_0, string string_0, out string string_1)
	{
		string_1 = string.Empty;
		Category iNdPDviY6dm;
		try
		{
			iNdPDviY6dm = Category.GetCategory(document_0, builtInCategory_0);
		}
		catch
		{
			iNdPDviY6dm = null;
		}
		if (iNdPDviY6dm != null)
		{
			List<Family> source;
			try
			{
				source = (from Family f in new FilteredElementCollector(document_0).OfClass(typeof(Family))
					where f != null && f.IsEditable && f.FamilyCategory != null && f.FamilyCategory.Id.Equals(iNdPDviY6dm.Id)
					select f).ToList();
			}
			catch
			{
				return null;
			}
			foreach (Family item in (from f in source
				orderby f.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase) descending, f.Name
				select f).ToList())
			{
				Document document = null;
				try
				{
					document = document_0.EditFamily(item);
					if (document != null)
					{
						if (tXmLbhhbjxy(document).Count > 0)
						{
							string_1 = "Family mẫu '" + item.Name + "' trong dự án";
							return document;
						}
						document.Close(saveModified: false);
						document = null;
					}
				}
				catch
				{
					if (document != null)
					{
						try
						{
							document.Close(saveModified: false);
						}
						catch
						{
						}
					}
				}
			}
			return null;
		}
		return null;
	}

	private static void nlXLbycAC4L(Document document_0)
	{
		List<ElementId> list;
		try
		{
			list = (from e in new FilteredElementCollector(document_0).OfClass(typeof(CurveElement)).WhereElementIsNotElementType()
				where e is DetailCurve || e is SymbolicCurve
				select e.Id).ToList();
		}
		catch
		{
			return;
		}
		foreach (ElementId item in list)
		{
			try
			{
				document_0.Delete(item);
			}
			catch
			{
			}
		}
	}

	private static void q50LbSjJtcV(Document document_0, BuiltInCategory builtInCategory_0)
	{
		try
		{
			if (document_0.Settings?.Categories != null && document_0.OwnerFamily != null)
			{
				Category category = document_0.Settings.Categories.get_Item(builtInCategory_0);
				if (category != null)
				{
					document_0.OwnerFamily.FamilyCategory = category;
				}
			}
		}
		catch
		{
		}
	}

	private static View nAVLbW2GtUo(Document document_0)
	{
		View activeView = document_0.ActiveView;
		if (activeView == null || activeView.IsTemplate)
		{
			List<View> source = (from View v in new FilteredElementCollector(document_0).OfClass(typeof(View))
				where v != null && !v.IsTemplate
				select v).ToList();
			return source.FirstOrDefault((View v) => v.ViewType == ViewType.FloorPlan || v.ViewType == ViewType.DraftingView || v.ViewType == ViewType.EngineeringPlan || v.ViewType == ViewType.Undefined) ?? source.FirstOrDefault();
		}
		return activeView;
	}

	private static void hS9Lb8xxF3Z(Document document_0, View view_0, TagLayoutModel tagLayoutModel_0)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (tagLayoutModel_0.GeometryItems == null)
		{
			return;
		}
		foreach (TagGeometryItem geometryItem in tagLayoutModel_0.GeometryItems)
		{
			if (geometryItem is TagLineItem { StartPoint: var val } tagLineItem2)
			{
				double x = val.X * 0.0032808398950131233;
				val = tagLineItem2.StartPoint;
				XYZ xYZ = new XYZ(x, val.Y * 0.0032808398950131233, 0.0);
				val = tagLineItem2.EndPoint;
				double x2 = val.X * 0.0032808398950131233;
				val = tagLineItem2.EndPoint;
				XYZ xYZ2 = new XYZ(x2, val.Y * 0.0032808398950131233, 0.0);
				if (xYZ.DistanceTo(xYZ2) > 0.001)
				{
					document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(xYZ, xYZ2));
				}
			}
			else if (!(geometryItem is TagRectangleItem tagRectangleItem2))
			{
				if (geometryItem is TagCircleItem tagCircleItem)
				{
					XYZ center = new XYZ(tagCircleItem.CenterX * 0.0032808398950131233, tagCircleItem.CenterY * 0.0032808398950131233, 0.0);
					double num = tagCircleItem.Radius * 0.0032808398950131233;
					if (num > 0.001)
					{
						Arc geometryCurve = Arc.Create(center, num, 0.0, Math.PI * 2.0, XYZ.BasisX, XYZ.BasisY);
						document_0.FamilyCreate.NewDetailCurve(view_0, geometryCurve);
					}
				}
				else if (geometryItem is TagArcItem tagArcItem2)
				{
					XYZ center2 = new XYZ(tagArcItem2.CenterX * 0.0032808398950131233, tagArcItem2.CenterY * 0.0032808398950131233, 0.0);
					double num2 = tagArcItem2.Radius * 0.0032808398950131233;
					double num3 = tagArcItem2.StartAngleDegree * Math.PI / 180.0;
					double num4 = tagArcItem2.EndAngleDegree * Math.PI / 180.0;
					if (num2 > 0.001 && Math.Abs(num4 - num3) > 0.001)
					{
						Arc geometryCurve2 = Arc.Create(center2, num2, num3, num4, XYZ.BasisX, XYZ.BasisY);
						document_0.FamilyCreate.NewDetailCurve(view_0, geometryCurve2);
					}
				}
			}
			else
			{
				XYZ xYZ3 = new XYZ(tagRectangleItem2.TopLeftX * 0.0032808398950131233, tagRectangleItem2.TopLeftY * 0.0032808398950131233, 0.0);
				XYZ xYZ4 = new XYZ((tagRectangleItem2.TopLeftX + tagRectangleItem2.Width) * 0.0032808398950131233, tagRectangleItem2.TopLeftY * 0.0032808398950131233, 0.0);
				XYZ xYZ5 = new XYZ((tagRectangleItem2.TopLeftX + tagRectangleItem2.Width) * 0.0032808398950131233, (tagRectangleItem2.TopLeftY - tagRectangleItem2.Height) * 0.0032808398950131233, 0.0);
				XYZ xYZ6 = new XYZ(tagRectangleItem2.TopLeftX * 0.0032808398950131233, (tagRectangleItem2.TopLeftY - tagRectangleItem2.Height) * 0.0032808398950131233, 0.0);
				document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(xYZ3, xYZ4));
				document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(xYZ4, xYZ5));
				document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(xYZ5, xYZ6));
				document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(xYZ6, xYZ3));
			}
		}
	}

	private static BuiltInCategory DfgLb5wcJvu(string string_0)
	{
		return string_0 switch
		{
			"Structural Framing" => BuiltInCategory.OST_StructuralFramingTags, 
			"Structural Columns" => BuiltInCategory.OST_StructuralColumnTags, 
			"Floors" => BuiltInCategory.OST_FloorTags, 
			"Structural Foundations" => BuiltInCategory.OST_StructuralFoundationTags, 
			"Walls" => BuiltInCategory.OST_WallTags, 
			"Structural Rebar" => BuiltInCategory.OST_RebarTags, 
			_ => BuiltInCategory.OST_GenericModelTags, 
		};
	}

	private static string eDVLbu7PDVv(Application application_0, string string_0)
	{
		string searchPattern = string_0 switch
		{
			"Floors" => "*Floor Tag*.rft", 
			"Structural Columns" => "*Column Tag*.rft", 
			"Structural Foundations" => "*Foundation Tag*.rft", 
			"Walls" => "*Wall Tag*.rft", 
			"Structural Rebar" => "*Rebar Tag*.rft", 
			"Structural Framing" => "*Framing Tag*.rft", 
			_ => "*Generic Tag*.rft", 
		};
		string familyTemplatePath = application_0.FamilyTemplatePath;
		if (!string.IsNullOrEmpty(familyTemplatePath) && Directory.Exists(familyTemplatePath))
		{
			string[] files = Directory.GetFiles(familyTemplatePath, searchPattern, SearchOption.AllDirectories);
			if (files.Length != 0)
			{
				return files[0];
			}
			string[] files2 = Directory.GetFiles(familyTemplatePath, "*Generic Tag*.rft", SearchOption.AllDirectories);
			if (files2.Length != 0)
			{
				return files2[0];
			}
		}
		string path = "C:\\ProgramData\\Autodesk";
		if (Directory.Exists(path))
		{
			string[] files3 = Directory.GetFiles(path, searchPattern, SearchOption.AllDirectories);
			if (files3.Length != 0)
			{
				return files3[0];
			}
			string[] files4 = Directory.GetFiles(path, "*Generic Tag*.rft", SearchOption.AllDirectories);
			if (files4.Length != 0)
			{
				return files4[0];
			}
		}
		return null;
	}

	internal static bool bLsvZ8wyYlWxkxsR6smp()
	{
		return yvFsMewyFCO3mLCLZvq9 == null;
	}
}
