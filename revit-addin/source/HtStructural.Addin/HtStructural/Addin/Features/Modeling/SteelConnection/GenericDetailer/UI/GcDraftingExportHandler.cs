using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.UI;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class GcDraftingExportHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private List<DrawingSheetPage> mVlTN9x3rWT = new List<DrawingSheetPage>();

	[CompilerGenerated]
	private int QWvTNxTjcMZ = 10;

	[CompilerGenerated]
	private string pCqTNmEcDY6 = "LK";

	[CompilerGenerated]
	private string QPcTNjw7ftq = "LK";

	[CompilerGenerated]
	private string NfBTNNntq6F = "__AUTO__";

	[CompilerGenerated]
	private Action<List<KeyValuePair<string, string>>>? hcQTNcNtWWO;

	[CompilerGenerated]
	private Action<string>? w0CTNT7YLpB;

	internal static object XEbtuqrlkITxOE0p0neo;

	public List<DrawingSheetPage> Pages
	{
		[CompilerGenerated]
		get
		{
			return mVlTN9x3rWT;
		}
		[CompilerGenerated]
		set
		{
			mVlTN9x3rWT = value;
		}
	}

	public int FrameScale
	{
		[CompilerGenerated]
		get
		{
			return QWvTNxTjcMZ;
		}
		[CompilerGenerated]
		set
		{
			QWvTNxTjcMZ = value;
		}
	}

	public string ConnectionName
	{
		[CompilerGenerated]
		get
		{
			return pCqTNmEcDY6;
		}
		[CompilerGenerated]
		set
		{
			pCqTNmEcDY6 = value;
		}
	}

	public string SheetPrefix
	{
		[CompilerGenerated]
		get
		{
			return QPcTNjw7ftq;
		}
		[CompilerGenerated]
		set
		{
			QPcTNjw7ftq = value;
		}
	}

	public string TargetSheetNumber
	{
		[CompilerGenerated]
		get
		{
			return NfBTNNntq6F;
		}
		[CompilerGenerated]
		set
		{
			NfBTNNntq6F = value;
		}
	}

	public Action<List<KeyValuePair<string, string>>>? SheetsUpdated
	{
		[CompilerGenerated]
		get
		{
			return hcQTNcNtWWO;
		}
		[CompilerGenerated]
		set
		{
			hcQTNcNtWWO = value;
		}
	}

	public Action<string>? Completed
	{
		[CompilerGenerated]
		get
		{
			return w0CTNT7YLpB;
		}
		[CompilerGenerated]
		set
		{
			w0CTNT7YLpB = value;
		}
	}

	public string GetName()
	{
		return "HT: Xuat ban ve lien ket thep";
	}

	public void Execute(UIApplication uiapplication_0)
	{
		string obj;
		try
		{
			obj = TIDTNeM5wQP(uiapplication_0);
		}
		catch (Exception ex)
		{
			obj = "Lỗi xuất bản vẽ Revit: " + ex.Message;
			try
			{
				LogHelper.Log("Loi GcDraftingExportHandler: " + ex);
			}
			catch
			{
			}
		}
		try
		{
			Completed?.Invoke(obj);
		}
		catch
		{
		}
	}

	private string TIDTNeM5wQP(UIApplication uiapplication_0)
	{
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		if (activeUIDocument == null)
		{
			return "Chưa mở dự án Revit.";
		}
		Document document = activeUIDocument.Document;
		if (!document.IsFamilyDocument)
		{
			if (Pages != null && Pages.Count != 0)
			{
				ElementId elementId = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilySymbol)).FirstElementId();
				string Ms3hNXLKJGI = qFeTNM1veAC(ConnectionName);
				List<ViewSheet> source = (from ViewSheet s in new FilteredElementCollector(document).OfClass(typeof(ViewSheet))
					where !s.IsTemplate && !s.IsPlaceholder
					select s).ToList();
				HashSet<string> IoIhNr5xVmy = new HashSet<string>(source.Select((ViewSheet s) => s.SheetNumber), StringComparer.OrdinalIgnoreCase);
				bool flag = string.Equals(TargetSheetNumber, "__VIEW_ONLY__", StringComparison.OrdinalIgnoreCase);
				ViewSheet viewSheet = null;
				if (!flag && !string.IsNullOrWhiteSpace(TargetSheetNumber) && !string.Equals(TargetSheetNumber, "__AUTO__", StringComparison.OrdinalIgnoreCase))
				{
					viewSheet = source.FirstOrDefault((ViewSheet s) => string.Equals(s.SheetNumber, TargetSheetNumber.Trim(), StringComparison.OrdinalIgnoreCase));
				}
				View view = null;
				int num = 0;
				int num2 = 0;
				using (TransactionGroup transactionGroup = new TransactionGroup(document, "HT: Xuất bản vẽ liên kết thép"))
				{
					transactionGroup.Start();
					RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(document, FrameScale);
					revitDraftingRenderer.T4ysjDrZVID();
					for (int num3 = 0; num3 < Pages.Count; num3++)
					{
						DrawingSheetPage W6shN2CwZea = Pages[num3];
						string string_ = $"HT_LK {Ms3hNXLKJGI} - {W6shN2CwZea.Index:00}";
						if (!flag)
						{
							ViewSheet viewSheet2 = ((num3 != 0) ? null : viewSheet);
							if (viewSheet2 != null || (elementId != null && elementId != ElementId.InvalidElementId))
							{
								DraftingSheetResult draftingSheetResult2 = revitDraftingRenderer.vJ4sjvsTXyd(W6shN2CwZea.Scene, string_, elementId, viewSheet2, (ViewSheet sheet) =>
								{
									string text = KuLTNlpLDSJ(IoIhNr5xVmy, SheetPrefix);
									try
									{
										sheet.SheetNumber = text;
										IoIhNr5xVmy.Add(text);
									}
									catch
									{
									}
									try
									{
										sheet.Name = "CHI TIẾT LIÊN KẾT " + Ms3hNXLKJGI + ((Pages.Count > 1) ? $" ({W6shN2CwZea.Index}/{Pages.Count})" : "");
									}
									catch
									{
									}
								});
								if (draftingSheetResult2?.Sheet != null)
								{
									num++;
									if (view == null)
									{
										view = draftingSheetResult2.Sheet;
									}
								}
								if (draftingSheetResult2?.View != null)
								{
									num2++;
								}
								continue;
							}
							ViewDrafting viewDrafting = revitDraftingRenderer.PPnsjbRwxnk(W6shN2CwZea.Scene, string_);
							if (viewDrafting != null)
							{
								num2++;
								if (view == null)
								{
									view = viewDrafting;
								}
							}
							continue;
						}
						ViewDrafting viewDrafting2 = revitDraftingRenderer.PPnsjbRwxnk(W6shN2CwZea.Scene, string_);
						if (viewDrafting2 != null)
						{
							num2++;
							if (view == null)
							{
								view = viewDrafting2;
							}
						}
					}
					transactionGroup.Assimilate();
				}
				try
				{
					SheetsUpdated?.Invoke(GcRevitIntegrationHandler.y8HTNGEHLBI(document));
				}
				catch
				{
				}
				if (view != null)
				{
					try
					{
						activeUIDocument.ActiveView = view;
					}
					catch
					{
					}
				}
				if (!flag)
				{
					if (viewSheet == null || num <= 0)
					{
						if (!(elementId == null) && !(elementId == ElementId.InvalidElementId))
						{
							return $"Đã xuất {num2} Drafting View và đặt lên {num} Sheet (Ctrl+Z để hoàn tác).";
						}
						return $"Đã xuất {num2} Drafting View. Dự án chưa có Title Block nên chưa tạo Sheet.";
					}
					return $"Đã xuất {num2} Drafting View và đặt vào Sheet [{viewSheet.SheetNumber} - {viewSheet.Name}] (Ctrl+Z để hoàn tác).";
				}
				return $"Đã xuất {num2} Drafting View (chế độ chỉ tạo View, Ctrl+Z để hoàn tác).";
			}
			return "Chưa có trang bản vẽ để xuất.";
		}
		return "Không xuất được trong môi trường Family. Hãy mở file dự án.";
	}

	private static string KuLTNlpLDSJ(HashSet<string> hashSet_0, string string_3)
	{
		string text = ((!string.IsNullOrWhiteSpace(string_3)) ? string_3.Trim() : "LK");
		for (int i = 1; i < 1000; i++)
		{
			string text2 = $"{text}-{i:00}";
			if (!hashSet_0.Contains(text2))
			{
				return text2;
			}
		}
		return text + "-" + Guid.NewGuid().ToString("N").Substring(0, 4);
	}

	private static string qFeTNM1veAC(string string_3)
	{
		string text = ((!string.IsNullOrWhiteSpace(string_3)) ? string_3.Trim() : "LK");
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

	internal static bool RPorShrlAINsYNmwfiTe()
	{
		return XEbtuqrlkITxOE0p0neo == null;
	}
}
