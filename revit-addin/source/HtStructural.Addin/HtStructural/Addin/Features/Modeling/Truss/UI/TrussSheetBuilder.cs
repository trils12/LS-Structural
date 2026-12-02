using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

internal sealed class TrussSheetBuilder
{
	private readonly Document jeKlTFDCChJ;

	private readonly Action<string> UtmlTYwk6lj;

	private double eaulTdu5Qaa = 841.0;

	private double rr0lTpkQa4l = 594.0;

	[CompilerGenerated]
	private int PMvlTtCY5R7;

	[CompilerGenerated]
	private readonly List<string> ajqlTzGkk8H = new List<string>();

	internal static object x0OLQ3QBaoDoGOJAHck1;

	public int ViewportCount
	{
		[CompilerGenerated]
		get
		{
			return PMvlTtCY5R7;
		}
		[CompilerGenerated]
		private set
		{
			PMvlTtCY5R7 = value;
		}
	}

	public List<string> SheetNumbers
	{
		[CompilerGenerated]
		get
		{
			return ajqlTzGkk8H;
		}
	}

	public TrussSheetBuilder(Document document_1, Action<string> action_1)
	{
		jeKlTFDCChJ = document_1;
		UtmlTYwk6lj = action_1 ?? ((Action<string>)((string _) =>
		{
		}));
	}

	private static double HbKlTOHumug(double double_2)
	{
		return double_2 / 304.8;
	}

	public List<ViewSheet> b9jlTqKt9V7(string string_0, string string_1, ViewDrafting viewDrafting_0, IList<ViewDrafting> ilist_0, ViewDrafting viewDrafting_1)
	{
		List<ViewSheet> list = new List<ViewSheet>();
		ElementId elementId_ = sJqlTaB4li1();
		ViewSheet viewSheet = eydlTgycLtF(string_0, string_1, 1, elementId_);
		if (viewSheet != null)
		{
			list.Add(viewSheet);
			dfqlTKo9dfc(viewSheet);
			double num = rr0lTpkQa4l - 22.0;
			if (viewDrafting_0 != null)
			{
				num -= (DcQlT4sFeoX(viewSheet, viewDrafting_0, 22.0, num)?.Item2 ?? 0.0) + 8.0;
			}
			double val = 0.0;
			if (viewDrafting_1 != null)
			{
				val = 22.0 + (DcQlT4sFeoX(viewSheet, viewDrafting_1, 22.0, 22.0 + D8LlToZU1wE(viewDrafting_1))?.Item2 ?? 0.0) + 8.0;
			}
			double num2 = num;
			double num3 = Math.Max(22.0, val);
			double num4 = eaulTdu5Qaa - 44.0;
			int num5 = Math.Max(1, (int)Math.Floor(num4 / 104.0));
			int num6 = Math.Max(1, (int)Math.Floor((num2 - num3) / 108.0));
			int num7 = num5 * num6;
			UtmlTYwk6lj($"[Sheet] Luoi nut: {num5} cot x {num6} hang = {num7}/to, tong {ilist_0?.Count ?? 0} nut");
			int num8 = 0;
			int num9 = 1;
			ViewSheet viewSheet2 = viewSheet;
			double num10 = num2;
			foreach (ViewDrafting item in ilist_0 ?? new List<ViewDrafting>())
			{
				if (num8 > 0 && num8 % num7 == 0)
				{
					num9++;
					viewSheet2 = eydlTgycLtF(string_0, string_1, num9, elementId_);
					if (viewSheet2 == null)
					{
						break;
					}
					list.Add(viewSheet2);
					num10 = rr0lTpkQa4l - 22.0;
					num6 = Math.Max(1, (int)Math.Floor((num10 - 22.0) / 108.0));
					num7 = num5 * num6;
					num8 = 0;
					pb4lTEL2dVD(viewSheet2, num9);
				}
				int num11 = num8 / num5;
				int num12 = num8 % num5;
				double double_ = 22.0 + (double)num12 * 104.0;
				double double_2 = num10 - (double)num11 * 108.0;
				DcQlT4sFeoX(viewSheet2, item, double_, double_2);
				num8++;
			}
			{
				foreach (ViewSheet item2 in list)
				{
					SheetNumbers.Add(item2.SheetNumber);
				}
				return list;
			}
		}
		return list;
	}

	private ViewSheet eydlTgycLtF(string string_0, string string_1, int int_1, ElementId elementId_0)
	{
		try
		{
			ViewSheet viewSheet = ViewSheet.Create(jeKlTFDCChJ, elementId_0);
			if (viewSheet != null)
			{
				string value = QnjlTAr9wQu(string_0);
				string text = $"{string_1}-{value}-{int_1:00}";
				HashSet<string> hashSet = new HashSet<string>(from ViewSheet s in new FilteredElementCollector(jeKlTFDCChJ).OfClass(typeof(ViewSheet))
					select s.SheetNumber, StringComparer.OrdinalIgnoreCase);
				string text2 = text;
				char c = 'A';
				while (hashSet.Contains(text2) && c <= 'Z')
				{
					text2 = text + "-" + c;
					c = (char)(c + 1);
				}
				try
				{
					viewSheet.SheetNumber = text2;
				}
				catch (Exception ex)
				{
					UtmlTYwk6lj("[Sheet] Dat so hieu '" + text2 + "' that bai: " + ex.Message);
				}
				try
				{
					viewSheet.Name = $"BẢN VẼ CHẾ TẠO DÀN {string_0} — TỜ {int_1:00}";
				}
				catch
				{
				}
				UtmlTYwk6lj("[Sheet] Tao sheet '" + viewSheet.SheetNumber + "'");
				return viewSheet;
			}
			return null;
		}
		catch (Exception ex2)
		{
			UtmlTYwk6lj("[Sheet] CreateSheet that bai: " + ex2.Message);
			return null;
		}
	}

	private ElementId sJqlTaB4li1()
	{
		try
		{
			Element element = new FilteredElementCollector(jeKlTFDCChJ).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().FirstOrDefault();
			if (element != null)
			{
				return element.Id;
			}
			UtmlTYwk6lj("[Sheet] Project khong co khung ten -> tao sheet khong khung.");
		}
		catch (Exception ex)
		{
			UtmlTYwk6lj("[Sheet] FindTitleBlockTypeId that bai: " + ex.Message);
		}
		return ElementId.InvalidElementId;
	}

	private void dfqlTKo9dfc(ViewSheet viewSheet_0)
	{
		try
		{
			Element element = new FilteredElementCollector(jeKlTFDCChJ, viewSheet_0.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().FirstOrDefault();
			if (element == null)
			{
				return;
			}
			BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)viewSheet_0);
			if (boundingBoxXYZ != null)
			{
				double num = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X) * 304.8;
				double num2 = (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) * 304.8;
				if (num > 100.0 && !(num2 <= 100.0))
				{
					eaulTdu5Qaa = num;
					rr0lTpkQa4l = num2;
					UtmlTYwk6lj($"[Sheet] Kho khung ten: {num:F0} x {num2:F0} mm");
				}
			}
		}
		catch (Exception ex)
		{
			UtmlTYwk6lj("[Sheet] ReadSheetSize that bai: " + ex.Message);
		}
	}

	private void pb4lTEL2dVD(ViewSheet viewSheet_0, int int_1)
	{
		try
		{
			TextNoteType textNoteType = new FilteredElementCollector(jeKlTFDCChJ).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().FirstOrDefault();
			if (textNoteType != null)
			{
				TextNote.Create(jeKlTFDCChJ, viewSheet_0.Id, new XYZ(HbKlTOHumug(22.0), HbKlTOHumug(rr0lTpkQa4l - 22.0 + 6.0), 0.0), $"(tiếp theo tờ 01) — TỜ {int_1:00}", new TextNoteOptions(textNoteType.Id));
			}
		}
		catch
		{
		}
	}

	private Tuple<double, double> DcQlT4sFeoX(ViewSheet viewSheet_0, View view_0, double double_2, double double_3)
	{
		try
		{
			if (view_0 == null || viewSheet_0 == null)
			{
				return null;
			}
			uZ1lTkC0buS(view_0.Id);
			if (Viewport.CanAddViewToSheet(jeKlTFDCChJ, viewSheet_0.Id, view_0.Id))
			{
				Viewport viewport = Viewport.Create(jeKlTFDCChJ, viewSheet_0.Id, view_0.Id, new XYZ(HbKlTOHumug(double_2), HbKlTOHumug(double_3), 0.0));
				if (viewport != null)
				{
					ViewportCount++;
					Outline boxOutline = viewport.GetBoxOutline();
					double num = boxOutline.MaximumPoint.X - boxOutline.MinimumPoint.X;
					double num2 = boxOutline.MaximumPoint.Y - boxOutline.MinimumPoint.Y;
					viewport.SetBoxCenter(new XYZ(HbKlTOHumug(double_2) + num / 2.0, HbKlTOHumug(double_3) - num2 / 2.0, 0.0));
					return Tuple.Create(num * 304.8, num2 * 304.8);
				}
				return null;
			}
			UtmlTYwk6lj($"[Sheet] Khong the dat '{view_0.Name}' len '{viewSheet_0.SheetNumber}'.");
			return null;
		}
		catch (Exception ex)
		{
			UtmlTYwk6lj("[Sheet] PlaceTopLeft('" + view_0?.Name + "') that bai: " + ex.Message);
			return null;
		}
	}

	private double D8LlToZU1wE(View view_0)
	{
		try
		{
			BoundingBoxUV outline = view_0.Outline;
			if (outline != null)
			{
				double num = (outline.Max.V - outline.Min.V) * 304.8;
				if (num > 1.0)
				{
					return num;
				}
			}
		}
		catch
		{
		}
		return 120.0;
	}

	private void uZ1lTkC0buS(ElementId elementId_0)
	{
		try
		{
			List<ElementId> list = (from Viewport vp in new FilteredElementCollector(jeKlTFDCChJ).OfClass(typeof(Viewport))
				where vp.ViewId == elementId_0
				select vp.Id).ToList();
			if (list.Count > 0)
			{
				jeKlTFDCChJ.Delete(list);
			}
		}
		catch (Exception ex)
		{
			UtmlTYwk6lj("[Sheet] RemoveExistingViewports that bai: " + ex.Message);
		}
	}

	private static string QnjlTAr9wQu(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "DAN";
		}
		char[] array = string_0.Where((char ch) => char.IsLetterOrDigit(ch) || ch == '_' || ch == '-').ToArray();
		if (array.Length == 0)
		{
			return "DAN";
		}
		return new string(array);
	}

	internal static bool g0QqLjQBKYnBP4WjvEpj()
	{
		return x0OLQ3QBaoDoGOJAHck1 == null;
	}
}
