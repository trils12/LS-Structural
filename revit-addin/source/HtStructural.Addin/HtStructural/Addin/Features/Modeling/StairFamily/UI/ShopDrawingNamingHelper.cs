using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using HtStructural.Addin.Services.DraftingExport;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public static class ShopDrawingNamingHelper
{
	private static readonly char[] gXUsNbB1mQM;

	internal static object MSwkBCwCEaFyphfpBMhf;

	public static string a6GsNlmPqYs(string string_0)
	{
		string text = (string_0 ?? "").Trim().ToUpperInvariant();
		switch (text)
		{
		default:
			if (string.IsNullOrEmpty(text))
			{
				return "KC";
			}
			return text;
		case "FOUNDATION":
			return "MONG";
		case "STAIR":
			return "THANG";
		case "MONG_DON":
			return "MONG DON";
		case "COLUMN":
			return "COT";
		case "COLUMN_CIRCULAR":
			return "COT TRON";
		case "MONG_BANG":
			return "MONG BANG";
		case "BEAM":
			return "DAM";
		case "BEAM_POLYLINE":
			return "DAM 2D";
		}
	}

	public static string tBJsNMSjE9P(object object_1, bool bool_0)
	{
		string text = ((string)(object_1 ?? "")).Trim().ToUpperInvariant() switch
		{
			"MONG_BANG" => "MB", 
			"MONG_DON" => "MD", 
			"COLUMN" => "COT", 
			"BEAM" => "DAM", 
			"FOUNDATION" => "M", 
			"COLUMN_CIRCULAR" => "CT", 
			"STAIR" => "TH", 
			"BEAM_POLYLINE" => "DM", 
			_ => "KC", 
		};
		if (bool_0)
		{
			return "KC-" + text + "-TK";
		}
		return "KC-" + text;
	}

	public static string WOFsN9rLANE(string string_0, string string_1 = "CK1")
	{
		string text = (string.IsNullOrWhiteSpace(string_0) ? string_1 : string_0.Trim());
		char[] array = gXUsNbB1mQM;
		foreach (char oldChar in array)
		{
			text = text.Replace(oldChar, '-');
		}
		text = Regex.Replace(text, "\\s+", " ").Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			text = string_1;
		}
		if (text.Length > 100)
		{
			text = text.Substring(0, 100).Trim();
		}
		return text;
	}

	public static string iV3sNxxpYwV(string string_0, string string_1, int int_0 = 1, int int_1 = 1)
	{
		string value = a6GsNlmPqYs(string_0);
		string value2 = WOFsN9rLANE(string_1);
		string text = $"HT_{value} - {value2} - BV";
		if (int_1 <= 1)
		{
			return text;
		}
		return $"{text} (TO {int_0})";
	}

	public static string u47sNm5Aha8(string string_0, int int_0 = 1, int int_1 = 1)
	{
		string text = a6GsNlmPqYs(string_0);
		string text2 = "HT_" + text + " - MA TRAN - BV";
		if (int_1 <= 1)
		{
			return text2;
		}
		return $"{text2} (TO {int_0})";
	}

	public static string ubQsNj4rIHM(string string_0, string string_1, int int_0 = 1, int int_1 = 1)
	{
		string value = a6GsNlmPqYs(string_0);
		string value2 = WOFsN9rLANE(string_1);
		string text = $"HT_{value} - {value2} - TKT";
		if (int_1 > 1)
		{
			return $"{text} (TO {int_0})";
		}
		return text;
	}

	public static string ih7sNNXtZwU(string string_0, int int_0 = 1, int int_1 = 1)
	{
		string text = a6GsNlmPqYs(string_0);
		string text2 = "HT_" + text + " - TONG HOP - TKT";
		if (int_1 <= 1)
		{
			return text2;
		}
		return $"{text2} (TO {int_0})";
	}

	public static List<string> NAfsNcgt2Ur(string string_0, string string_1, int int_0 = 0)
	{
		List<string> list = new List<string>();
		string text = (string_0 ?? "").Trim().ToUpperInvariant();
		string text2 = WOFsN9rLANE(string_1);
		int num = int_0 + 1;
		switch (text)
		{
		case "COLUMN":
			list.Add((num <= 1) ? ("HT_TK COT " + text2) : $"HT_TK COT {text2} - TO {num}");
			list.Add((num <= 1) ? "HT_TK COT MA TRAN" : $"HT_TK COT MA TRAN - TO {num}");
			break;
		case "COLUMN_CIRCULAR":
			list.Add("HT_TK COT TRON " + text2);
			break;
		case "BEAM":
			list.Add((num <= 1) ? ("HT_TK DAM " + text2) : $"HT_TK DAM {text2} - TO {num}");
			break;
		case "BEAM_POLYLINE":
			list.Add("HT_TK DAM 2D - " + text2);
			break;
		case "FOUNDATION":
			list.Add("HT_TK MONG " + text2);
			break;
		case "MONG_DON":
			list.Add("CT Móng Đơn - " + text2);
			list.Add("HT_CT MONG DON " + text2);
			list.Add("MÓNG " + text2 + " - CT");
			break;
		case "MONG_BANG":
			list.Add("HT_TK MONG BANG " + text2);
			break;
		case "STAIR":
			list.Add("HT_THANG_" + text2);
			break;
		}
		return list.Where((string x) => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
	}

	public static List<string> yOlsNTW8FPw(string string_0, string string_1, int int_0 = 0, bool bool_0 = true)
	{
		List<string> list = new List<string>();
		string text = (string_0 ?? "").Trim().ToUpperInvariant();
		string text2 = WOFsN9rLANE(string_1);
		int num = int_0 + 1;
		if (!bool_0)
		{
			if (text == "MONG_DON")
			{
				list.Add("TK THÉP - " + text2);
				list.Add("HT_CT MONG DON " + text2 + " - TK THEP");
			}
		}
		else
		{
			switch (text)
			{
			case "FOUNDATION":
				list.Add((num <= 1) ? "HT_TK MONG - THONG KE THEP" : $"HT_TK MONG - THONG KE THEP - TO {num}");
				break;
			case "COLUMN":
				list.Add((num <= 1) ? "HT_TK COT - THONG KE THEP" : $"HT_TK COT - THONG KE THEP - TO {num}");
				break;
			case "BEAM":
				list.Add((num <= 1) ? "HT_TK DAM - THONG KE THEP" : $"HT_TK DAM - THONG KE THEP - TO {num}");
				break;
			}
		}
		return list.Where((string x) => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
	}

	public static bool gaMsN3m1uN6(string string_0, string string_1)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return true;
		}
		string text = string_0.Trim();
		if (string.IsNullOrWhiteSpace(string_1) || !string.Equals(text, string_1.Trim(), StringComparison.OrdinalIgnoreCase))
		{
			if (text.StartsWith("HT_", StringComparison.OrdinalIgnoreCase) || text.StartsWith("__HT_SYNC_", StringComparison.OrdinalIgnoreCase) || text.StartsWith("CT Móng Đơn - ", StringComparison.OrdinalIgnoreCase) || text.StartsWith("TK THÉP - ", StringComparison.OrdinalIgnoreCase) || text.EndsWith(" - CT", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public static string SuEsNZI0W6k(string string_0, string string_1, string string_2)
	{
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			if (!string.IsNullOrWhiteSpace(string_0))
			{
				if (gaMsN3m1uN6(string_0, string_2))
				{
					return string_1;
				}
				return string_0;
			}
			return string_1;
		}
		return string_0 ?? "";
	}

	public static string WBOsNPHCJUF(Document document_0, View view_0, string string_0)
	{
		object obj;
		if (document_0 == null || view_0 == null || !view_0.IsValidObject || string.IsNullOrWhiteSpace(string_0))
		{
			View view = view_0;
			if (view == null)
			{
				obj = null;
			}
			else
			{
				obj = view.Name;
				if (obj != null)
				{
					goto IL_0027;
				}
			}
			obj = "";
			goto IL_0027;
		}
		string text = WOFsN9rLANE(string_0, "HT_View");
		if (!string.Equals(view_0.Name, text, StringComparison.Ordinal))
		{
			HashSet<string> hashSet = new HashSet<string>(from View v in new FilteredElementCollector(document_0).OfClass(typeof(View))
				where v != null && v.IsValidObject && !v.IsTemplate && v.Id != view_0.Id && v.ViewType == view_0.ViewType
				select v.Name ?? "", StringComparer.OrdinalIgnoreCase);
			string text2 = text;
			int num = 2;
			while (hashSet.Contains(text2))
			{
				text2 = $"{text} - {num:00}";
				num++;
			}
			try
			{
				view_0.Name = text2;
			}
			catch
			{
				for (int num2 = num; num2 < num + 20; num2++)
				{
					try
					{
						string name = $"{text} ({num2})";
						view_0.Name = name;
						break;
					}
					catch
					{
					}
				}
			}
			return view_0.Name ?? text;
		}
		return view_0.Name;
		IL_0027:
		return (string)obj;
	}

	public static void NKesNRu2qtE(Document document_0, IList<DraftingViewRenamePlan> ilist_0)
	{
		if (document_0 == null || !document_0.IsValidObject || ilist_0 == null || ilist_0.Count == 0)
		{
			return;
		}
		List<DraftingViewRenamePlan> Otc33nYPm48 = new List<DraftingViewRenamePlan>();
		foreach (DraftingViewRenamePlan item in ilist_0)
		{
			if (item == null || item.View == null || !item.View.IsValidObject || string.IsNullOrWhiteSpace(item.TargetName))
			{
				continue;
			}
			string text = SuEsNZI0W6k(item.View.Name, WOFsN9rLANE(item.TargetName, "HT_View"), item.PreviousAutoName);
			if (string.Equals(item.View.Name, text, StringComparison.Ordinal))
			{
				if (item.Record != null)
				{
					item.Record.ViewName = item.View.Name;
					item.Record.LastAutoViewName = item.View.Name;
				}
			}
			else
			{
				Otc33nYPm48.Add(new DraftingViewRenamePlan
				{
					View = item.View,
					TargetName = text,
					PreviousAutoName = item.PreviousAutoName,
					Record = item.Record
				});
			}
		}
		if (Otc33nYPm48.Count == 0)
		{
			return;
		}
		Action action = () =>
		{
			HashSet<string> hashSet = new HashSet<string>(Otc33nYPm48.Select((DraftingViewRenamePlan w) => w.TargetName), StringComparer.OrdinalIgnoreCase);
			foreach (DraftingViewRenamePlan wCN33UxrWBe in Otc33nYPm48)
			{
				string uYl33LvwwBk = wCN33UxrWBe.View.Name ?? "";
				if (hashSet.Contains(uYl33LvwwBk) || Otc33nYPm48.Any((DraftingViewRenamePlan other) => other != wCN33UxrWBe && string.Equals(other.TargetName, uYl33LvwwBk, StringComparison.OrdinalIgnoreCase)) || !string.Equals(uYl33LvwwBk, wCN33UxrWBe.TargetName, StringComparison.Ordinal))
				{
					string name = "__HT_SYNC_" + Guid.NewGuid().ToString("N").Substring(0, 8);
					try
					{
						wCN33UxrWBe.View.Name = name;
					}
					catch
					{
					}
				}
			}
			foreach (DraftingViewRenamePlan item2 in Otc33nYPm48)
			{
				string text2 = WBOsNPHCJUF(document_0, item2.View, item2.TargetName);
				if (item2.Record != null)
				{
					item2.Record.ViewName = text2;
					item2.Record.LastAutoViewName = text2;
				}
			}
		};
		if (!document_0.IsModifiable)
		{
			using (Transaction transaction = new Transaction(document_0, "HT: Dong bo ten View 2D"))
			{
				transaction.Start();
				action();
				transaction.Commit();
				return;
			}
		}
		using SubTransaction subTransaction = new SubTransaction(document_0);
		subTransaction.Start();
		action();
		subTransaction.Commit();
	}

	public static void OM3sNJCH1DH(Document document_0, ShopDomainSyncState shopDomainSyncState_0, string string_0, IDictionary<string, string> idictionary_0)
	{
		if (document_0 == null || shopDomainSyncState_0?.RevitSheets == null || idictionary_0 == null || idictionary_0.Count == 0)
		{
			return;
		}
		List<DraftingViewRenamePlan> list = new List<DraftingViewRenamePlan>();
		foreach (IGrouping<string, ShopSheetBindingRecord> item in shopDomainSyncState_0.RevitSheets.Where((ShopSheetBindingRecord b) => b != null && b.IsScheduleSheet && string.Equals(b.ScheduleScope, "PER_COMPONENT", StringComparison.OrdinalIgnoreCase)).GroupBy((ShopSheetBindingRecord b) => (b.ScheduleComponentKey ?? "").Trim(), StringComparer.OrdinalIgnoreCase).ToList())
		{
			string key = item.Key;
			if (string.IsNullOrWhiteSpace(key))
			{
				continue;
			}
			string text = null;
			foreach (KeyValuePair<string, string> item2 in idictionary_0)
			{
				if (string.Equals((item2.Key ?? "").Trim(), key, StringComparison.OrdinalIgnoreCase))
				{
					text = item2.Value;
					break;
				}
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				continue;
			}
			string text2 = WOFsN9rLANE(text);
			List<ShopSheetBindingRecord> list2 = item.OrderBy((ShopSheetBindingRecord b) => b.PageOrder).ToList();
			int count = list2.Count;
			for (int num = 0; num < list2.Count; num++)
			{
				ShopSheetBindingRecord shopSheetBindingRecord = list2[num];
				shopSheetBindingRecord.ScheduleComponentName = text2;
				if (!string.IsNullOrWhiteSpace(shopSheetBindingRecord.ViewUniqueId))
				{
					ViewDrafting viewDrafting = null;
					try
					{
						viewDrafting = document_0.GetElement(shopSheetBindingRecord.ViewUniqueId) as ViewDrafting;
					}
					catch
					{
						viewDrafting = null;
					}
					if (viewDrafting != null && viewDrafting.IsValidObject && !viewDrafting.IsTemplate)
					{
						string targetName = ubQsNj4rIHM(string_0, text2, num + 1, count);
						list.Add(new DraftingViewRenamePlan
						{
							View = viewDrafting,
							TargetName = targetName,
							PreviousAutoName = ((!string.IsNullOrWhiteSpace(shopSheetBindingRecord.LastAutoViewName)) ? shopSheetBindingRecord.LastAutoViewName : shopSheetBindingRecord.ViewName),
							Record = shopSheetBindingRecord
						});
					}
				}
			}
		}
		if (list.Count > 0)
		{
			NKesNRu2qtE(document_0, list);
		}
	}

	public static void ziysNDoJU8s(Document document_0, ViewSheet viewSheet_0, string string_0, string string_1, HashSet<string> hashSet_0 = null)
	{
		if (document_0 == null || viewSheet_0 == null || !viewSheet_0.IsValidObject)
		{
			return;
		}
		HashSet<string> hashSet = hashSet_0;
		if (hashSet == null)
		{
			hashSet = new HashSet<string>(from ViewSheet s in new FilteredElementCollector(document_0).OfClass(typeof(ViewSheet))
				where s != null && s.Id != viewSheet_0.Id && !string.IsNullOrEmpty(s.SheetNumber)
				select s.SheetNumber, StringComparer.OrdinalIgnoreCase);
		}
		string text = WOFsN9rLANE((!string.IsNullOrWhiteSpace(string_0)) ? string_0 : "KC-TK", "KC-TK");
		string text2 = null;
		for (int num = 1; num < 1000; num++)
		{
			string text3 = $"{text}-{num:00}";
			if (!hashSet.Contains(text3))
			{
				text2 = text3;
				hashSet.Add(text3);
				break;
			}
		}
		if (string.IsNullOrEmpty(text2))
		{
			text2 = text + "-" + Guid.NewGuid().ToString("N").Substring(0, 4);
		}
		try
		{
			viewSheet_0.SheetNumber = text2;
		}
		catch
		{
		}
		if (string.IsNullOrWhiteSpace(string_1))
		{
			return;
		}
		try
		{
			viewSheet_0.Name = WOFsN9rLANE(string_1, "BẢNG THỐNG KÊ THÉP");
		}
		catch
		{
		}
	}

	static ShopDrawingNamingHelper()
	{
		gXUsNbB1mQM = new char[13]
		{
			'\\', ':', '{', '}', '[', ']', '|', ';', '<', '>',
			'?', '`', '~'
		};
	}

	internal static bool BAWrokwC47POa1r4UMgU()
	{
		return MSwkBCwCEaFyphfpBMhf == null;
	}
}
