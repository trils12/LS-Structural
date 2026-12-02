using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.ViewSheet.RenameBeamViews;

using Parameter = Autodesk.Revit.DB.Parameter;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

using View = Autodesk.Revit.DB.View;

public class RenameBeamViewsService
{
	private sealed class gHKnlYPP4f9C7GONEYHo : IFailuresPreprocessor
	{
		internal static object ELPasL0jRRndgvVYc23W;

		public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
		{
			if (!failuresAccessor_0.GetFailureMessages().Any((FailureMessageAccessor f) => f.GetSeverity() == FailureSeverity.Error))
			{
				return FailureProcessingResult.Continue;
			}
			return FailureProcessingResult.ProceedWithRollBack;
		}

		internal static bool KmhXDy0jJ9OUPHd277kZ()
		{
			return ELPasL0jRRndgvVYc23W == null;
		}
	}

	private readonly Document StbLlT9HVKS;

	private static object KKt10Dw2wW0yFVS90jaU;

	public RenameBeamViewsService(Document document_1)
	{
		StbLlT9HVKS = document_1;
	}

	public void gOuLllLTdiV(RenameBeamViewsViewModel renameBeamViewsViewModel_0, UIDocument uidocument_0)
	{
		renameBeamViewsViewModel_0.ViewItems.Clear();
		List<View> list = new List<View>();
		Dictionary<ElementId, string> dictionary = new Dictionary<ElementId, string>();
		ViewSheet viewSheet = uidocument_0.ActiveView as ViewSheet;
		if (viewSheet == null)
		{
			renameBeamViewsViewModel_0.ActiveSheetInfo = "(Dang o View khong phai Sheet)";
		}
		else
		{
			renameBeamViewsViewModel_0.ActiveSheetInfo = viewSheet.SheetNumber + " - " + viewSheet.Name;
		}
		List<ViewSheet> list2 = (from ViewSheet s in new FilteredElementCollector(StbLlT9HVKS).OfClass(typeof(ViewSheet))
			where !s.IsTemplate
			orderby s.SheetNumber
			select s).ToList();
		foreach (ViewSheet item in list2)
		{
			string value = item.SheetNumber + " - " + item.Name;
			foreach (ElementId allViewport in item.GetAllViewports())
			{
				if (StbLlT9HVKS.GetElement(allViewport) is Viewport viewport && viewport.ViewId != ElementId.InvalidElementId)
				{
					dictionary[viewport.ViewId] = value;
				}
			}
		}
		if (renameBeamViewsViewModel_0.AvailableSheets.Count == 0)
		{
			foreach (ViewSheet item2 in list2)
			{
				renameBeamViewsViewModel_0.AvailableSheets.Add(new RenameSheetItem(item2));
			}
		}
		ICollection<ElementId> elementIds = uidocument_0.Selection.GetElementIds();
		List<ViewSheet> list3 = (from s in elementIds.Select((ElementId elementId_0) => StbLlT9HVKS.GetElement(elementId_0)).OfType<ViewSheet>()
			where !s.IsTemplate
			select s).ToList();
		if (list3.Count <= 0)
		{
			renameBeamViewsViewModel_0.HasBrowserSelectedSheets = false;
			renameBeamViewsViewModel_0.BrowserSelectedSheetsInfo = "(Chua chon Sheet nao ben Cay thu muc)";
		}
		else
		{
			renameBeamViewsViewModel_0.HasBrowserSelectedSheets = true;
			renameBeamViewsViewModel_0.BrowserSelectedSheetsInfo = $"Da chon {list3.Count} Sheet: {string.Join(", ", from s in list3.Take(4)
				select s.SheetNumber)}{((list3.Count > 4) ? "..." : "")}";
		}
		if (renameBeamViewsViewModel_0.IsFirstScan)
		{
			if (list3.Count > 0)
			{
				renameBeamViewsViewModel_0.SelectedScope = RenameBeamViewsScope.SelectedSheets;
			}
			else if (viewSheet != null)
			{
				renameBeamViewsViewModel_0.SelectedScope = RenameBeamViewsScope.ActiveSheet;
			}
			else
			{
				renameBeamViewsViewModel_0.SelectedScope = RenameBeamViewsScope.AllProject;
			}
			renameBeamViewsViewModel_0.IsFirstScan = false;
		}
		if (renameBeamViewsViewModel_0.SelectedScope != RenameBeamViewsScope.ActiveSheet)
		{
			if (renameBeamViewsViewModel_0.SelectedScope != RenameBeamViewsScope.SelectedViews)
			{
				if (renameBeamViewsViewModel_0.SelectedScope != RenameBeamViewsScope.SelectedSheets)
				{
					if (renameBeamViewsViewModel_0.SelectedScope == RenameBeamViewsScope.AllProject)
					{
						List<View> collection = new FilteredElementCollector(StbLlT9HVKS).OfClass(typeof(View)).Cast<View>().Where(BeamViewRecognizer.Supports)
							.ToList();
						list.AddRange(collection);
					}
				}
				else
				{
					List<ViewSheet> list4 = list3;
					if (list4.Count == 0 && renameBeamViewsViewModel_0.AvailableSheets.Any((RenameSheetItem s) => s.IsSelected))
					{
						HashSet<ElementId> EqOPPYbqDTv = (from s in renameBeamViewsViewModel_0.AvailableSheets
							where s.IsSelected
							select s.Id).ToHashSet();
						list4 = list2.Where((ViewSheet s) => EqOPPYbqDTv.Contains(s.Id)).ToList();
					}
					if (list4.Count > 0)
					{
						foreach (ViewSheet item3 in list4)
						{
							foreach (ElementId allViewport2 in item3.GetAllViewports())
							{
								if (StbLlT9HVKS.GetElement(allViewport2) is Viewport viewport2)
								{
									View d2oPPpSMy7q = StbLlT9HVKS.GetElement(viewport2.ViewId) as View;
									if (d2oPPpSMy7q != null && !d2oPPpSMy7q.IsTemplate && !list.Any((View cv) => cv.Id == d2oPPpSMy7q.Id))
									{
										list.Add(d2oPPpSMy7q);
									}
								}
							}
						}
					}
					else
					{
						renameBeamViewsViewModel_0.StatusMessage = "Chua chon Sheet nao ben Cay thu muc. Hay giu Shift/Ctrl chon Sheet ben Project Browser roi bam 'Quet lai'.";
					}
				}
			}
			else
			{
				foreach (ElementId item4 in elementIds)
				{
					Element element = StbLlT9HVKS.GetElement(item4);
					if (element is Viewport viewport3)
					{
						if (StbLlT9HVKS.GetElement(viewport3.ViewId) is View { IsTemplate: false } view)
						{
							list.Add(view);
						}
						continue;
					}
					if (!(element is ViewSheet { IsTemplate: false } viewSheet2))
					{
						if (element is View { IsTemplate: false } view2)
						{
							list.Add(view2);
						}
						continue;
					}
					foreach (ElementId allViewport3 in viewSheet2.GetAllViewports())
					{
						if (StbLlT9HVKS.GetElement(allViewport3) is Viewport viewport4)
						{
							View KJEPPAj4In5 = StbLlT9HVKS.GetElement(viewport4.ViewId) as View;
							if (KJEPPAj4In5 != null && !KJEPPAj4In5.IsTemplate && !list.Any((View cv) => cv.Id == KJEPPAj4In5.Id))
							{
								list.Add(KJEPPAj4In5);
							}
						}
					}
				}
				if (list.Count == 0 && uidocument_0.ActiveView != null && !uidocument_0.ActiveView.IsTemplate)
				{
					list.Add(uidocument_0.ActiveView);
				}
			}
		}
		else if (viewSheet != null)
		{
			foreach (ElementId allViewport4 in viewSheet.GetAllViewports())
			{
				if (StbLlT9HVKS.GetElement(allViewport4) is Viewport viewport5 && StbLlT9HVKS.GetElement(viewport5.ViewId) is View { IsTemplate: false } view3)
				{
					list.Add(view3);
				}
			}
		}
		list = (from v in list
			group v by v.Id into g
			select g.First()).ToList();
		foreach (View item5 in list)
		{
			string text = (dictionary.TryGetValue(item5.Id, out var value2) ? value2 : "(Chua vao Sheet)");
			BeamViewRenameItem beamViewRenameItem2;
			try
			{
				beamViewRenameItem2 = F66Ll9hDjPE(item5, text);
			}
			catch (Exception ex)
			{
				beamViewRenameItem2 = G4TLlmnMcMB(item5, ElementCategoryType.Other);
				beamViewRenameItem2.RecognitionReason = "Cần kiểm tra: " + ex.Message;
			}
			if (beamViewRenameItem2 != null)
			{
				beamViewRenameItem2.SheetInfo = text;
				renameBeamViewsViewModel_0.ViewItems.Add(beamViewRenameItem2);
			}
		}
		renameBeamViewsViewModel_0.VWkLMPAnqu5();
		J0qLlMCOMSg(renameBeamViewsViewModel_0);
		renameBeamViewsViewModel_0.c1PLMcUHPN9();
		int value3 = Enumerable.Count(renameBeamViewsViewModel_0.ViewItems, (BeamViewRenameItem x) => x.RequiresReview);
		renameBeamViewsViewModel_0.StatusMessage = $"Đã quét {renameBeamViewsViewModel_0.TotalCount} view; {value3} view cần kiểm tra (chọn Tất cả cấu kiện để xem).";
	}

	private void J0qLlMCOMSg(RenameBeamViewsViewModel renameBeamViewsViewModel_0)
	{
		Dictionary<string, View> dictionary = new FilteredElementCollector(StbLlT9HVKS).OfClass(typeof(View)).Cast<View>().ToList()
			.GroupBy((View v) => v.Name, StringComparer.OrdinalIgnoreCase)
			.ToDictionary((IGrouping<string, View> g) => g.Key, (IGrouping<string, View> g) => g.First(), StringComparer.OrdinalIgnoreCase);
		foreach (BeamViewRenameItem item in renameBeamViewsViewModel_0.ViewItems.Where((BeamViewRenameItem x) => x.CanRename && x.IsChanged))
		{
			if (dictionary.TryGetValue(item.NewName ?? "", out var value) && value.Id != item.ViewId)
			{
				item.Status = ViewRenameStatus.Conflict;
				item.ConflictReason = "Trùng tên: cần chọn cả view đổi chéo hoặc sửa tên";
			}
		}
	}

	private BeamViewRenameItem F66Ll9hDjPE(View view_0, string string_0)
	{
		return BeamViewRecognizer.NnJLluIofuo(StbLlT9HVKS, view_0, string_0);
	}

	public static void DvwLlxCvQip(string string_0, out string string_1, out string string_2, out string string_3, out bool bool_0)
	{
		BeamViewNameParser.PNaLlhu44Nw(string_0, out string_1, out string_2, out string_3, out bool_0);
	}

	private BeamViewRenameItem G4TLlmnMcMB(View view_0, ElementCategoryType elementCategoryType_0)
	{
		BeamViewNameParser.PNaLlhu44Nw(view_0.Name, out var _, out var string_2, out var string_3, out var bool_);
		return new BeamViewRenameItem
		{
			ViewId = view_0.Id,
			CurrentName = view_0.Name,
			ViewRole = BeamViewNameParser.IpeLl6ckTEj(view_0.Name),
			Category = elementCategoryType_0,
			OldMark = string_2,
			ModelMark = string.Empty,
			NewName = view_0.Name,
			RequiresReview = true,
			RecognitionReason = "Cần kiểm tra: chưa xác định được cấu kiện trong model.",
			IsSplitSegment = bool_,
			SegmentSuffix = string_3,
			IsSelected = false
		};
	}

	public int mD7Llj0sXE7(RenameBeamViewsViewModel renameBeamViewsViewModel_0)
	{
		List<BeamViewRenameItem> list = (from BeamViewRenameItem x in (IEnumerable)renameBeamViewsViewModel_0.FilteredViewItems
			where x.IsSelected && x.CanRename && !string.Equals(x.CurrentName, x.NewName, StringComparison.OrdinalIgnoreCase)
			select x).ToList();
		if (list.Count != 0)
		{
			Dictionary<ElementId, string> dictionary = new Dictionary<ElementId, string>();
			Dictionary<ElementId, View> dictionary2 = new Dictionary<ElementId, View>();
			foreach (BeamViewRenameItem item in list)
			{
				View view = StbLlT9HVKS.GetElement(item.ViewId) as View;
				object obj;
				object obj2;
				if (!(item.PrimaryBeamId == null))
				{
					obj = StbLlT9HVKS.GetElement(item.PrimaryBeamId);
					if (obj != null)
					{
						obj2 = ((Element)obj).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString()?.Trim();
						goto IL_00c6;
					}
				}
				else
				{
					obj = null;
				}
				obj2 = null;
				goto IL_00c6;
				IL_00c6:
				string text = (string)obj2;
				if (view == null || view.IsTemplate || view.Name != item.CurrentName || text != item.ModelMark)
				{
					TaskDialog.Show("Đổi Tên View", "View hoặc Mark đã thay đổi sau lần quét. Hãy quét lại.");
					return 0;
				}
				if (!string.IsNullOrWhiteSpace(item.NewName))
				{
					string text2 = hoLLlNfOF1F(item.NewName.Trim());
					if (dictionary.Values.Contains(text2, StringComparer.OrdinalIgnoreCase))
					{
						TaskDialog.Show("Đổi Tên View", "Nhiều view có cùng tên dự kiến: " + text2 + ". Hãy sửa tên trước khi thực hiện.");
						return 0;
					}
					dictionary.Add(item.ViewId, text2);
					dictionary2.Add(item.ViewId, view);
					continue;
				}
				TaskDialog.Show("Đổi Tên View", "Tên mới không được để trống.");
				return 0;
			}
			List<View> source = new FilteredElementCollector(StbLlT9HVKS).OfClass(typeof(View)).Cast<View>().ToList();
			foreach (BeamViewRenameItem iaaPPz166Hm in list)
			{
				string T52PRV7QCIO = dictionary[iaaPPz166Hm.ViewId];
				View view2 = source.FirstOrDefault((View v) => v.Id != iaaPPz166Hm.ViewId && string.Equals(v.Name, T52PRV7QCIO, StringComparison.OrdinalIgnoreCase));
				if (view2 != null && (!renameBeamViewsViewModel_0.AutoResolveConflict || !dictionary.ContainsKey(view2.Id)))
				{
					iaaPPz166Hm.Status = ViewRenameStatus.Conflict;
					iaaPPz166Hm.ConflictReason = "Tên đang được view khác sử dụng";
					TaskDialog.Show("Đổi Tên View", "Tên '" + T52PRV7QCIO + "' đang được sử dụng. Chọn cả hai view đổi chéo và bật chống trùng tên, hoặc sửa tên dự kiến.");
					return 0;
				}
			}
			using (Transaction transaction = new Transaction(StbLlT9HVKS, "Đổi Tên View"))
			{
				try
				{
					transaction.Start();
					FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
					failureHandlingOptions.SetClearAfterRollback(bFlag: true);
					failureHandlingOptions.SetForcedModalHandling(bFlag: true);
					failureHandlingOptions.SetFailuresPreprocessor(new gHKnlYPP4f9C7GONEYHo());
					transaction.SetFailureHandlingOptions(failureHandlingOptions);
					if (renameBeamViewsViewModel_0.AutoResolveConflict)
					{
						foreach (BeamViewRenameItem item2 in list)
						{
							dictionary2[item2.ViewId].Name = "__HT_TEMP_" + Guid.NewGuid().ToString("N");
						}
					}
					foreach (BeamViewRenameItem item3 in list)
					{
						View view3 = dictionary2[item3.ViewId];
						view3.Name = dictionary[item3.ViewId];
						if (renameBeamViewsViewModel_0.SyncTitleOnSheet)
						{
							Parameter parameter = ((Element)view3).get_Parameter(BuiltInParameter.VIEW_DESCRIPTION);
							if (parameter != null && !parameter.IsReadOnly)
							{
								parameter.Set(dictionary[item3.ViewId]);
							}
						}
					}
					if (transaction.Commit() != TransactionStatus.Committed)
					{
						renameBeamViewsViewModel_0.StatusMessage = "Chưa xác nhận được giao dịch đổi tên. Hãy quét lại.";
						return 0;
					}
				}
				catch (Exception ex)
				{
					if (transaction.GetStatus() == TransactionStatus.Started)
					{
						transaction.RollBack();
					}
					renameBeamViewsViewModel_0.StatusMessage = "Đổi tên không thành công; đã hoàn tác giao dịch.";
					TaskDialog.Show("Đổi Tên View", renameBeamViewsViewModel_0.StatusMessage + "\n" + ex.Message);
					return 0;
				}
			}
			foreach (BeamViewRenameItem item4 in list)
			{
				item4.CurrentName = dictionary[item4.ViewId];
				item4.NewName = dictionary[item4.ViewId];
				item4.OldMark = item4.ModelMark;
				item4.ConflictReason = string.Empty;
				item4.Status = ViewRenameStatus.Renamed;
				item4.IsSelected = false;
			}
			renameBeamViewsViewModel_0.FilteredViewItems.Refresh();
			renameBeamViewsViewModel_0.c1PLMcUHPN9();
			renameBeamViewsViewModel_0.StatusMessage = $"Đã đổi tên thành công {list.Count} view.";
			return list.Count;
		}
		return 0;
	}

	private static string hoLLlNfOF1F(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return "View";
		}
		return string_0.Replace("/", "-").Replace("\\", "-").Replace(":", "-")
			.Replace("{", "")
			.Replace("}", "")
			.Replace("[", "")
			.Replace("]", "")
			.Replace("|", "-")
			.Replace(";", "-")
			.Replace("<", "")
			.Replace(">", "")
			.Replace("?", "")
			.Replace("`", "")
			.Replace("~", "")
			.Replace("\"", "")
			.Replace("'", "");
	}

	[CompilerGenerated]
	private Element phZLlc76ro8(ElementId elementId_0)
	{
		return StbLlT9HVKS.GetElement(elementId_0);
	}

	internal static bool o0gsnjw2QtJjmvCFuFYP()
	{
		return KKt10Dw2wW0yFVS90jaU == null;
	}
}
