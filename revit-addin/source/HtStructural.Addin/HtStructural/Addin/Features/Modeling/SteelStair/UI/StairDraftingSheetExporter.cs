using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public sealed class StairDraftingSheetExporter
{
	private readonly UIDocument KpheuSMgxb7;

	private readonly Document abNeuWqh1aN;

	private static object JBBN0oQ3F7iIVL9eUovU;

	public StairDraftingSheetExporter(UIDocument uidocument_1)
	{
		KpheuSMgxb7 = uidocument_1 ?? throw new ArgumentNullException("uiDocument");
		abNeuWqh1aN = uidocument_1.Document;
	}

	public static string ViewBaseName(SteelStairDesign design)
	{
		object obj;
		if (design == null)
		{
			obj = null;
		}
		else
		{
			obj = design.DesignId;
			if (obj != null)
			{
				goto IL_000a;
			}
		}
		obj = string.Empty;
		goto IL_000a;
		IL_000a:
		string text = (string)obj;
		string text2 = ((text.Length >= 4) ? text.Substring(0, 4).ToUpperInvariant() : text.ToUpperInvariant());
		return "HT_CTT " + OimeuycfZrs(design?.Name) + " (" + text2 + ")";
	}

	public string Export(SteelStairDesign design, IList<StairSheetPage> pages)
	{
		if (!abNeuWqh1aN.IsFamilyDocument)
		{
			if (pages == null || pages.Count == 0)
			{
				return "Chưa có tờ bản vẽ để xuất.";
			}
			SteelStairDrawingSettings HwLJlPJ0vtI = design.Drawing ?? new SteelStairDrawingSettings();
			int frameScale = pages[0].FrameScale;
			string text = ViewBaseName(design);
			ElementId elementId = gcieu0F4aQT(HwLJlPJ0vtI.TitleBlockName);
			bool flag = HwLJlPJ0vtI.ViewsOnly || elementId == ElementId.InvalidElementId;
			HashSet<string> rT9JlZwWYqC = new HashSet<string>(from ViewSheet sheet in new FilteredElementCollector(abNeuWqh1aN).OfClass(typeof(ViewSheet))
				select sheet.SheetNumber, StringComparer.OrdinalIgnoreCase);
			View view = null;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			using (TransactionGroup transactionGroup = new TransactionGroup(abNeuWqh1aN, "HT: Xuất bản vẽ cầu thang thép"))
			{
				transactionGroup.Start();
				try
				{
					RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(abNeuWqh1aN, frameScale);
					revitDraftingRenderer.T4ysjDrZVID();
					for (int num4 = 0; num4 < pages.Count; num4++)
					{
						StairSheetPage FXrJlbd6akb = pages[num4];
						string string_ = text + " - " + FXrJlbd6akb.Index.ToString("00", CultureInfo.InvariantCulture);
						if (!flag)
						{
							DraftingSheetResult draftingSheetResult2 = revitDraftingRenderer.vJ4sjvsTXyd(FXrJlbd6akb.Scene, string_, elementId, null, (ViewSheet sheet) =>
							{
								string text3 = XKCeuIBdRjr(rT9JlZwWYqC, HwLJlPJ0vtI.SheetPrefix);
								try
								{
									sheet.SheetNumber = text3;
									rT9JlZwWYqC.Add(text3);
								}
								catch
								{
								}
								try
								{
									sheet.Name = "CẦU THANG THÉP - " + (design.Name ?? string.Empty).Trim() + ((pages.Count <= 1) ? string.Empty : (" (" + FXrJlbd6akb.Index + "/" + pages.Count + ")"));
								}
								catch
								{
								}
							});
							if (draftingSheetResult2?.View != null)
							{
								num2++;
							}
							if (draftingSheetResult2?.Sheet != null)
							{
								num++;
								if (view == null)
								{
									view = draftingSheetResult2.Sheet;
								}
							}
							continue;
						}
						ViewDrafting viewDrafting = revitDraftingRenderer.PPnsjbRwxnk(FXrJlbd6akb.Scene, string_);
						if (viewDrafting != null)
						{
							num2++;
							if (view == null)
							{
								view = viewDrafting;
							}
						}
					}
					num3 = tsdeuffOkEO(text, pages.Count);
					transactionGroup.Assimilate();
				}
				catch
				{
					transactionGroup.RollBack();
					throw;
				}
			}
			if (view != null)
			{
				try
				{
					KpheuSMgxb7.ActiveView = view;
				}
				catch
				{
				}
			}
			string text2 = ((!flag) ? $"Đã xuất {num2} Drafting View và đặt lên {num} Sheet" : $"Đã xuất {num2} Drafting View");
			if (!HwLJlPJ0vtI.ViewsOnly && elementId == ElementId.InvalidElementId)
			{
				text2 += " (dự án chưa có Khung tên nên chưa tạo Sheet)";
			}
			if (num3 > 0)
			{
				text2 += $", xóa {num3} View thừa của lần xuất trước";
			}
			return text2 + ". Ctrl+Z để hoàn tác.";
		}
		return "Không xuất được trong môi trường Family. Hãy mở file dự án.";
	}

	private ElementId gcieu0F4aQT(string string_0)
	{
		List<FamilySymbol> list = new FilteredElementCollector(abNeuWqh1aN).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>()
			.ToList();
		if (list.Count == 0)
		{
			return ElementId.InvalidElementId;
		}
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			FamilySymbol familySymbol = list.FirstOrDefault((FamilySymbol symbol) => string.Equals(symbol.FamilyName + " : " + symbol.Name, string_0.Trim(), StringComparison.OrdinalIgnoreCase) || string.Equals(symbol.Name, string_0.Trim(), StringComparison.OrdinalIgnoreCase));
			if (familySymbol != null)
			{
				return familySymbol.Id;
			}
		}
		return (list.FirstOrDefault((FamilySymbol symbol) => (symbol.FamilyName + " " + symbol.Name).IndexOf("A3", StringComparison.OrdinalIgnoreCase) >= 0) ?? list[0]).Id;
	}

	public static List<string> zWHeu2qrS2i(Document document_1)
	{
		return (from FamilySymbol symbol in new FilteredElementCollector(document_1).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilySymbol))
			select symbol.FamilyName + " : " + symbol.Name into item
			orderby item
			select item).ToList();
	}

	private int tsdeuffOkEO(string string_0, int int_0)
	{
		string ORyJlQv3LLa = string_0 + " - ";
		List<ElementId> list = (from ViewDrafting view in new FilteredElementCollector(abNeuWqh1aN).OfClass(typeof(ViewDrafting))
			where !view.IsTemplate && view.Name.StartsWith(ORyJlQv3LLa, StringComparison.OrdinalIgnoreCase)
			where int.TryParse(view.Name.Substring(ORyJlQv3LLa.Length).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result > int_0
			select view.Id).ToList();
		if (list.Count == 0)
		{
			return 0;
		}
		using Transaction transaction = new Transaction(abNeuWqh1aN, "HT: Xóa View cầu thang thừa");
		transaction.Start();
		int num = 0;
		foreach (ElementId item in list)
		{
			try
			{
				abNeuWqh1aN.Delete(item);
				num++;
			}
			catch
			{
			}
		}
		transaction.Commit();
		return num;
	}

	private static string XKCeuIBdRjr(HashSet<string> hashSet_0, string string_0)
	{
		string text = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : "KC-CT-");
		for (int i = 1; i < 1000; i++)
		{
			string text2 = text + i.ToString("00", CultureInfo.InvariantCulture);
			if (!hashSet_0.Contains(text2))
			{
				return text2;
			}
		}
		return text + Guid.NewGuid().ToString("N").Substring(0, 4);
	}

	private static string OimeuycfZrs(string string_0)
	{
		string text = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : "CAU THANG");
		char[] array = new char[13]
		{
			'\\', ':', '{', '}', '[', ']', '|', ';', '<', '>',
			'?', '`', '~'
		};
		foreach (char oldChar in array)
		{
			text = text.Replace(oldChar, '-');
		}
		return text;
	}

	internal static bool NX4rqTQ3YMiV9ZSGuerw()
	{
		return JBBN0oQ3F7iIVL9eUovU == null;
	}
}
