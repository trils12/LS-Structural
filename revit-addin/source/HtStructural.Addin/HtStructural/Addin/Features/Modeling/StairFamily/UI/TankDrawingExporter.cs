using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.HtTank.Core;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public sealed class TankDrawingExporter
{
	private readonly UIDocument QxpeyzosUFY;

	private readonly Document F9WeSV1D1Hf;

	internal static object FYAx7DQTMQZuywymhik5;

	public TankDrawingExporter(UIDocument uidocument_1)
	{
		QxpeyzosUFY = uidocument_1 ?? throw new ArgumentNullException("uiDocument");
		F9WeSV1D1Hf = uidocument_1.Document;
	}

	public static string ViewBaseName(string code, string name)
	{
		return "HT_BE " + bcgeytIhYZ0(code) + " " + bcgeytIhYZ0(name);
	}

	public string Export(string code, string name, IList<TankDrawingPage> pages, bool viewsOnly, string sheetPrefix)
	{
		if (!F9WeSV1D1Hf.IsFamilyDocument)
		{
			if (pages == null || pages.Count == 0)
			{
				return "Chua co to ban ve de xuat.";
			}
			int frameScale = pages[0].FrameScale;
			string text = ViewBaseName(code, name);
			ElementId elementId = mJCeyYmFOAu();
			bool flag = viewsOnly || elementId == ElementId.InvalidElementId;
			HashSet<string> vtJJiBytrpM = new HashSet<string>(from ViewSheet sheet in new FilteredElementCollector(F9WeSV1D1Hf).OfClass(typeof(ViewSheet))
				select sheet.SheetNumber, StringComparer.OrdinalIgnoreCase);
			View view = null;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			using (TransactionGroup transactionGroup = new TransactionGroup(F9WeSV1D1Hf, "HT: Xuat ban ve be"))
			{
				transactionGroup.Start();
				try
				{
					RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(F9WeSV1D1Hf, frameScale);
					revitDraftingRenderer.T4ysjDrZVID();
					foreach (TankDrawingPage WnaJirFlBpY in pages)
					{
						string string_ = text + " - " + WnaJirFlBpY.Index.ToString("00", CultureInfo.InvariantCulture);
						if (!flag)
						{
							DraftingSheetResult draftingSheetResult2 = revitDraftingRenderer.vJ4sjvsTXyd(WnaJirFlBpY.Scene, string_, elementId, null, (ViewSheet sheet) =>
							{
								string text3 = SFjeyp5ZMQP(vtJJiBytrpM, sheetPrefix);
								try
								{
									sheet.SheetNumber = text3;
									vtJJiBytrpM.Add(text3);
								}
								catch
								{
								}
								try
								{
									sheet.Name = "BE " + (code ?? string.Empty).Trim() + " - " + (name ?? string.Empty).Trim() + ((pages.Count <= 1) ? string.Empty : (" (" + WnaJirFlBpY.Index + "/" + pages.Count + ")"));
								}
								catch
								{
								}
							});
							if (draftingSheetResult2 != null && draftingSheetResult2.View != null)
							{
								num2++;
							}
							if (draftingSheetResult2 != null && draftingSheetResult2.Sheet != null)
							{
								num++;
								if (view == null)
								{
									view = draftingSheetResult2.Sheet;
								}
							}
							continue;
						}
						ViewDrafting viewDrafting = revitDraftingRenderer.PPnsjbRwxnk(WnaJirFlBpY.Scene, string_);
						if (viewDrafting != null)
						{
							num2++;
							if (view == null)
							{
								view = viewDrafting;
							}
						}
					}
					num3 = Xo0eyd8sPo0(text, pages.Count);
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
					QxpeyzosUFY.ActiveView = view;
				}
				catch
				{
				}
			}
			string text2 = ((!flag) ? ("Da xuat " + num2 + " Drafting View va dat len " + num + " Sheet") : ("Da xuat " + num2 + " Drafting View"));
			if (!viewsOnly && elementId == ElementId.InvalidElementId)
			{
				text2 += " (du an chua co Khung ten nen chua tao Sheet)";
			}
			if (num3 > 0)
			{
				text2 = text2 + ", xoa " + num3 + " View thua cua lan xuat truoc";
			}
			return text2 + ". Ctrl+Z de hoan tac.";
		}
		return "Khong xuat duoc trong moi truong Family. Hay mo file du an.";
	}

	private ElementId mJCeyYmFOAu()
	{
		List<FamilySymbol> list = new FilteredElementCollector(F9WeSV1D1Hf).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>()
			.ToList();
		if (list.Count != 0)
		{
			return (list.FirstOrDefault((FamilySymbol symbol) => (symbol.FamilyName + " " + symbol.Name).IndexOf("A3", StringComparison.OrdinalIgnoreCase) >= 0) ?? list[0]).Id;
		}
		return ElementId.InvalidElementId;
	}

	private int Xo0eyd8sPo0(string string_0, int int_0)
	{
		string jHHJifPliXn = string_0 + " - ";
		List<ElementId> list = (from ViewDrafting view in new FilteredElementCollector(F9WeSV1D1Hf).OfClass(typeof(ViewDrafting))
			where !view.IsTemplate && view.Name.StartsWith(jHHJifPliXn, StringComparison.OrdinalIgnoreCase)
			where int.TryParse(view.Name.Substring(jHHJifPliXn.Length).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result > int_0
			select view.Id).ToList();
		if (list.Count == 0)
		{
			return 0;
		}
		using Transaction transaction = new Transaction(F9WeSV1D1Hf, "HT: Xoa View be thua");
		transaction.Start();
		int num = 0;
		foreach (ElementId item in list)
		{
			try
			{
				F9WeSV1D1Hf.Delete(item);
				num++;
			}
			catch
			{
			}
		}
		transaction.Commit();
		return num;
	}

	private static string SFjeyp5ZMQP(HashSet<string> hashSet_0, string string_0)
	{
		string text = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : "KC-BE-");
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

	private static string bcgeytIhYZ0(string string_0)
	{
		string text = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : "BE");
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

	internal static bool vmDrYHQT9CRhwiqsBnbx()
	{
		return FYAx7DQTMQZuywymhik5 == null;
	}
}
