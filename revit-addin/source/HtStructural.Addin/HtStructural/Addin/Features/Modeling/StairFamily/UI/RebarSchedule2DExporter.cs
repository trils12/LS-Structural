using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using Autodesk.Revit.DB;
using HtStructural.Addin.Services.DraftingExport;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Rebar.Foundation.MongBang;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public static class RebarSchedule2DExporter
{
	private static readonly double[] WWrscO1Wpok;

	private static object ndviLBwihGSNUYy2nvoS;

	public static DraftingExportResult YuXscb2eEVu(ShopDrawingContext shopDrawingContext_0, ScheduleExportRequest scheduleExportRequest_0)
	{
		DraftingExportResult draftingExportResult = new DraftingExportResult();
		if (shopDrawingContext_0 == null || shopDrawingContext_0.Doc == null || !shopDrawingContext_0.Doc.IsValidObject || scheduleExportRequest_0 == null)
		{
			draftingExportResult.Warnings.Add("Thieu thong tin Revit Document hoac yeu cau xuat thong ke.");
			return draftingExportResult;
		}
		Document doc = shopDrawingContext_0.Doc;
		if (!doc.IsFamilyDocument)
		{
			ShopDomainSyncState shopDomainSyncState = shopDrawingContext_0.SyncState ?? ShopDomainSyncService.yZXsNGAEnrb(shopDrawingContext_0.ConfigFolderPath, doc, shopDrawingContext_0.Domain);
			if (shopDomainSyncState.RevitSheets == null)
			{
				shopDomainSyncState.RevitSheets = new List<ShopSheetBindingRecord>();
			}
			List<RebarScheduleRowItem> ilist_ = scheduleExportRequest_0.Rows ?? new List<RebarScheduleRowItem>();
			HashSet<string> hashSet_ = new HashSet<string>(from s in scheduleExportRequest_0.CheckedComponentNames ?? new List<string>()
				where !string.IsNullOrWhiteSpace(s)
				select s.Trim(), StringComparer.OrdinalIgnoreCase);
			List<RebarScheduleRowItem> list = KoqscGkYrFH(ilist_, hashSet_);
			if (list.Any((RebarScheduleRowItem r) => r != null && !r.IsGroupHeaderRow && !r.IsSubtotalRow && r.IsSelected))
			{
				double double_ = Math.Max(10.0, shopDrawingContext_0.FrameScale);
				ElementId elementId = ymmscWF5oCS(doc, shopDrawingContext_0.TitleBlockSymbolId);
				bool flag = scheduleExportRequest_0.PlaceOnSheet && elementId != null && elementId != ElementId.InvalidElementId;
				if (scheduleExportRequest_0.PlaceOnSheet && !flag)
				{
					draftingExportResult.Warnings.Add("Khong tim thay Khung ten (TitleBlock) hop le nen se xuat dang Drafting View roi.");
				}
				HashSet<string> hashSet_2 = new HashSet<string>(from ViewSheet s in new FilteredElementCollector(doc).OfClass(typeof(ViewSheet))
					where s != null && !s.IsTemplate && !string.IsNullOrEmpty(s.SheetNumber)
					select s.SheetNumber, StringComparer.OrdinalIgnoreCase);
				RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(doc, double_);
				string transGroupName = ((!scheduleExportRequest_0.IsPerComponentMode) ? ("HT: Xuat Thong ke thep 2D (Tong hop - " + ShopDrawingNamingHelper.a6GsNlmPqYs(shopDrawingContext_0.Domain) + ")") : ("HT: Xuat Thong ke thep 2D (Rieng tung CK - " + ShopDrawingNamingHelper.a6GsNlmPqYs(shopDrawingContext_0.Domain) + ")"));
				using (TransactionGroup transactionGroup = new TransactionGroup(doc, transGroupName))
				{
					transactionGroup.Start();
					try
					{
						revitDraftingRenderer.T4ysjDrZVID();
						List<DraftingViewRenamePlan> list2 = new List<DraftingViewRenamePlan>();
						if (!scheduleExportRequest_0.IsPerComponentMode)
						{
							InPscB0XvZe(shopDrawingContext_0, scheduleExportRequest_0, shopDomainSyncState, revitDraftingRenderer, list, flag, elementId, hashSet_2, list2, draftingExportResult);
						}
						else
						{
							TpPscvVJ1R0(shopDrawingContext_0, scheduleExportRequest_0, shopDomainSyncState, revitDraftingRenderer, list, flag, elementId, hashSet_2, list2, draftingExportResult);
						}
						if (list2.Count > 0)
						{
							ShopDrawingNamingHelper.NKesNRu2qtE(doc, list2);
						}
						ShopDomainSyncService.txQsNhpcOuh(shopDrawingContext_0.ConfigFolderPath, doc, shopDomainSyncState);
						transactionGroup.Assimilate();
					}
					catch (Exception ex)
					{
						if (transactionGroup.GetStatus() == TransactionStatus.Started)
						{
							transactionGroup.RollBack();
						}
						draftingExportResult.Warnings.Add("Loi xuat bang thong ke 2D: " + ex.Message);
						return draftingExportResult;
					}
				}
				if (shopDrawingContext_0.OpenResultView && shopDrawingContext_0.UiDoc != null && draftingExportResult.FirstActiveView != null && draftingExportResult.FirstActiveView.IsValidObject)
				{
					try
					{
						shopDrawingContext_0.UiDoc.ActiveView = draftingExportResult.FirstActiveView;
					}
					catch
					{
					}
				}
				return draftingExportResult;
			}
			draftingExportResult.Warnings.Add("Chua co dong thep nao duoc chon thuoc danh sach cau kien da tich.");
			return draftingExportResult;
		}
		draftingExportResult.Warnings.Add("Khong the tao Drafting View / Sheet trong moi truong Family.");
		return draftingExportResult;
	}

	private static void TpPscvVJ1R0(ShopDrawingContext shopDrawingContext_0, ScheduleExportRequest scheduleExportRequest_0, ShopDomainSyncState shopDomainSyncState_0, RevitDraftingRenderer revitDraftingRenderer_0, List<RebarScheduleRowItem> list_0, bool bool_0, ElementId elementId_0, HashSet<string> hashSet_0, List<DraftingViewRenamePlan> list_1, DraftingExportResult draftingExportResult_0)
	{
		Document lgA33B0OWrJ = shopDrawingContext_0.Doc;
		double num = Math.Max(10.0, shopDrawingContext_0.FrameScale);
		string titleBlockSymbolUniqueId = WKEsc5961CX(lgA33B0OWrJ, elementId_0);
		List<string> list = new List<string>();
		Dictionary<string, List<RebarScheduleRowItem>> dictionary = new Dictionary<string, List<RebarScheduleRowItem>>(StringComparer.OrdinalIgnoreCase);
		foreach (RebarScheduleRowItem item in list_0)
		{
			if (item != null && !item.IsGroupHeaderRow && !item.IsSubtotalRow)
			{
				string text = ((!string.IsNullOrWhiteSpace(item.CompName)) ? item.CompName.Trim() : "CK1");
				if (!dictionary.TryGetValue(text, out var value))
				{
					value = (dictionary[text] = new List<RebarScheduleRowItem>());
					list.Add(text);
				}
				value.Add(item);
			}
		}
		string text2 = ((!string.IsNullOrWhiteSpace(scheduleExportRequest_0.Options?.SheetTitle)) ? scheduleExportRequest_0.Options.SheetTitle.Trim().ToUpperInvariant() : "BẢNG THỐNG KÊ CỐT THÉP");
		string Sax33GA4lyN = ShopDrawingNamingHelper.tBJsNMSjE9P(shopDrawingContext_0.Domain, bool_0: true);
		double num2 = shopDrawingContext_0.PaperPadLeftMm * num + 5.0 * num;
		double num3 = (shopDrawingContext_0.PaperPadBottomMm + shopDrawingContext_0.PaperInnerHeightMm) * num - 4.5 * num;
		foreach (string S2j33Q9YGbt in list)
		{
			List<RebarScheduleRowItem> list3 = dictionary[S2j33Q9YGbt];
			if (list3 == null || list3.Count == 0)
			{
				continue;
			}
			string string_ = ((shopDrawingContext_0.ResolveComponentMark == null) ? S2j33Q9YGbt : shopDrawingContext_0.ResolveComponentMark(S2j33Q9YGbt));
			string fN933rBMXkP = ShopDrawingNamingHelper.WOFsN9rLANE(string_);
			string SX4336LnDHO = ((shopDrawingContext_0.ResolveComponentKey == null) ? S2j33Q9YGbt : shopDrawingContext_0.ResolveComponentKey(S2j33Q9YGbt));
			if (string.IsNullOrWhiteSpace(SX4336LnDHO))
			{
				SX4336LnDHO = fN933rBMXkP;
			}
			List<DrawingScene> list4 = Y1hscwsaHPd(mLCschXojKC(list3), string_0: text2 + " - " + fN933rBMXkP, string_1: (!string.IsNullOrWhiteSpace(scheduleExportRequest_0.Options?.GrandTotalLabel)) ? (scheduleExportRequest_0.Options.GrandTotalLabel + " (" + fN933rBMXkP + ")") : ("TỔNG CỘNG THÉP " + fN933rBMXkP), rebarScheduleRenderOptions_0: scheduleExportRequest_0.Options, double_1: num, double_2: shopDrawingContext_0.PaperInnerWidthMm * num, double_3: shopDrawingContext_0.PaperInnerHeightMm * num, int_0: (!bool_0) ? 1 : 0);
			if (list4.Count == 0)
			{
				continue;
			}
			List<ShopSheetBindingRecord> list5 = (from b in shopDomainSyncState_0.RevitSheets.Where((ShopSheetBindingRecord b) =>
				{
					if (b == null || !b.IsScheduleSheet || !string.Equals(b.ScheduleScope, "PER_COMPONENT", StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
					return string.Equals(b.ScheduleComponentKey, SX4336LnDHO, StringComparison.OrdinalIgnoreCase) || string.Equals(b.ScheduleComponentName, fN933rBMXkP, StringComparison.OrdinalIgnoreCase) || string.Equals(b.ScheduleComponentName, S2j33Q9YGbt, StringComparison.OrdinalIgnoreCase);
				})
				orderby b.PageOrder
				select b).ToList();
			List<ShopSheetBindingRecord> list6 = new List<ShopSheetBindingRecord>();
			int num4 = 0;
			while (num4 < list4.Count)
			{
				ShopSheetBindingRecord shopSheetBindingRecord = ((num4 >= list5.Count) ? null : list5[num4]);
				string text3 = ShopDrawingNamingHelper.ubQsNj4rIHM(shopDrawingContext_0.Domain, fN933rBMXkP, num4 + 1, list4.Count);
				List<string> ienumerable_ = ShopDrawingNamingHelper.yOlsNTW8FPw(shopDrawingContext_0.Domain, fN933rBMXkP, num4, bool_0: false);
				object obj;
				if (!string.IsNullOrWhiteSpace(shopSheetBindingRecord?.LastAutoViewName))
				{
					obj = shopSheetBindingRecord.LastAutoViewName;
				}
				else
				{
					if (shopSheetBindingRecord != null)
					{
						obj = shopSheetBindingRecord.ViewName;
						if (obj != null)
						{
							goto IL_0365;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
				}
				goto IL_0365;
				IL_04a9:
				object obj2;
				string viewportUniqueId = (string)obj2;
				DraftingSheetResult draftingSheetResult2;
				ViewSheet hvj332NhSf1;
				string text4;
				double double_;
				double double_2;
				ShopSheetBindingRecord shopSheetBindingRecord2 = new ShopSheetBindingRecord
				{
					Domain = shopDrawingContext_0.Domain,
					IsPerComponentView = true,
					IsScheduleSheet = true,
					ScheduleScope = "PER_COMPONENT",
					ScheduleComponentKey = SX4336LnDHO,
					ScheduleComponentName = fN933rBMXkP,
					LastAutoViewName = text3,
					PageOrder = num4,
					ViewName = ((draftingSheetResult2.View != null && draftingSheetResult2.View.IsValidObject) ? draftingSheetResult2.View.Name : text3),
					ViewUniqueId = (draftingSheetResult2.ViewUniqueId ?? ""),
					SheetUniqueId = ((hvj332NhSf1 != null && hvj332NhSf1.IsValidObject) ? hvj332NhSf1.UniqueId : ""),
					ViewportUniqueId = viewportUniqueId,
					SheetNumber = ((hvj332NhSf1 != null && hvj332NhSf1.IsValidObject) ? (hvj332NhSf1.SheetNumber ?? "") : ""),
					SheetName = ((hvj332NhSf1 != null && hvj332NhSf1.IsValidObject) ? (hvj332NhSf1.Name ?? "") : ""),
					TitleBlockSymbolUniqueId = titleBlockSymbolUniqueId,
					FrameScale = num,
					InnerWidthMm = shopDrawingContext_0.PaperInnerWidthMm * num,
					InnerHeightMm = shopDrawingContext_0.PaperInnerHeightMm * num,
					PadLeftMm = shopDrawingContext_0.PaperPadLeftMm * num,
					PadBottomMm = shopDrawingContext_0.PaperPadBottomMm * num,
					Slots = new List<ShopSlotBindingRecord>
					{
						new ShopSlotBindingRecord
						{
							ComponentKey = SX4336LnDHO,
							BaseComponentName = fN933rBMXkP,
							PageIndex = num4,
							OwnerKey = text4,
							SlotLeftMm = num2,
							SlotBottomMm = num3 - double_,
							SlotWidthMm = double_2,
							SlotHeightMm = double_,
							FrameScale = num
						}
					}
				};
				list6.Add(shopSheetBindingRecord2);
				string text5;
				if (draftingSheetResult2.View != null && draftingSheetResult2.View.IsValidObject)
				{
					list_1.Add(new DraftingViewRenamePlan
					{
						View = draftingSheetResult2.View,
						TargetName = text3,
						PreviousAutoName = text5,
						Record = shopSheetBindingRecord2
					});
				}
				num4++;
				continue;
				IL_0365:
				text5 = (string)obj;
				text4 = $"SCHED_COMP:{shopDrawingContext_0.Domain}:{SX4336LnDHO}:{num4}";
				DrawingScene tmcTvYsmzVDt6gxiuBxi_ = PnoscSex9Hk(list4[num4], text4, out var _, out var _, out double_2, out double_);
				draftingSheetResult2 = revitDraftingRenderer_0.awlsjwRqBZK(tmcTvYsmzVDt6gxiuBxi_, text3, shopDrawingContext_0.ViewTemplateId, shopSheetBindingRecord?.ViewUniqueId, bool_0: true, text5, bool_1: false, ienumerable_);
				draftingExportResult_0.TotalElements += draftingSheetResult2.ElementCount;
				if (draftingSheetResult2.View != null && draftingSheetResult2.View.IsValidObject)
				{
					draftingExportResult_0.Views.Add(draftingSheetResult2.View);
					if (!bool_0 && draftingExportResult_0.FirstActiveView == null)
					{
						draftingExportResult_0.FirstActiveView = draftingSheetResult2.View;
					}
				}
				hvj332NhSf1 = ((draftingSheetResult2.Sheet != null && draftingSheetResult2.Sheet.IsValidObject) ? draftingSheetResult2.Sheet : PCBsc82146C(lgA33B0OWrJ, shopSheetBindingRecord?.SheetUniqueId));
				Viewport viewport = null;
				if (bool_0 && draftingSheetResult2.View != null && draftingSheetResult2.View.IsValidObject)
				{
					if (hvj332NhSf1 == null || !hvj332NhSf1.IsValidObject)
					{
						int value2 = num4 + 1;
						int count = list4.Count;
						string jco33yGfPDg = ((count <= 1) ? ("BẢNG THỐNG KÊ THÉP " + fN933rBMXkP) : $"BẢNG THỐNG KÊ THÉP {fN933rBMXkP} - TỜ {value2}/{count}");
						hvj332NhSf1 = revitDraftingRenderer_0.NyBsjQAXlva(elementId_0, (ViewSheet sh) =>
						{
							ShopDrawingNamingHelper.ziysNDoJU8s(lgA33B0OWrJ, sh, Sax33GA4lyN, jco33yGfPDg, hashSet_0);
						});
					}
					if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
					{
						viewport = revitDraftingRenderer_0.TtMsj6TfyAd(draftingSheetResult2.View, hvj332NhSf1, num2, num3);
					}
				}
				if (hvj332NhSf1 == null || !hvj332NhSf1.IsValidObject)
				{
					draftingExportResult_0.ReportLines.Add(text3 + "  →  Drafting View (Project Browser)");
				}
				else
				{
					if (!draftingExportResult_0.Sheets.Any((ViewSheet s) => s.Id == hvj332NhSf1.Id))
					{
						draftingExportResult_0.Sheets.Add(hvj332NhSf1);
					}
					if (draftingExportResult_0.FirstActiveView == null)
					{
						draftingExportResult_0.FirstActiveView = hvj332NhSf1;
					}
					draftingExportResult_0.ReportLines.Add(text3 + "  →  Sheet " + hvj332NhSf1.SheetNumber);
				}
				if (!string.IsNullOrWhiteSpace(draftingSheetResult2.ViewportUniqueId))
				{
					obj2 = draftingSheetResult2.ViewportUniqueId;
				}
				else if (viewport == null || !viewport.IsValidObject)
				{
					if (shopSheetBindingRecord != null)
					{
						obj2 = shopSheetBindingRecord.ViewportUniqueId;
						if (obj2 != null)
						{
							goto IL_04a9;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "";
				}
				else
				{
					obj2 = viewport.UniqueId;
				}
				goto IL_04a9;
			}
			if (list5.Count > list4.Count)
			{
				List<ShopSheetBindingRecord> ilist_ = list5.Skip(list4.Count).ToList();
				RevitDraftingRenderer.XHQsjXmTl8b(lgA33B0OWrJ, ilist_);
			}
			foreach (ShopSheetBindingRecord item2 in list5)
			{
				shopDomainSyncState_0.RevitSheets.Remove(item2);
			}
			shopDomainSyncState_0.RevitSheets.AddRange(list6);
		}
	}

	private static void InPscB0XvZe(ShopDrawingContext shopDrawingContext_0, ScheduleExportRequest scheduleExportRequest_0, ShopDomainSyncState shopDomainSyncState_0, RevitDraftingRenderer revitDraftingRenderer_0, List<RebarScheduleRowItem> list_0, bool bool_0, ElementId elementId_0, HashSet<string> hashSet_0, List<DraftingViewRenamePlan> list_1, DraftingExportResult draftingExportResult_0)
	{
		Document kpd33WbXdWQ = shopDrawingContext_0.Doc;
		double num = Math.Max(10.0, shopDrawingContext_0.FrameScale);
		string titleBlockSymbolUniqueId = WKEsc5961CX(kpd33WbXdWQ, elementId_0);
		string text = ((!string.IsNullOrWhiteSpace(scheduleExportRequest_0.Options?.SheetTitle)) ? scheduleExportRequest_0.Options.SheetTitle.Trim().ToUpperInvariant() : "BẢNG THỐNG KÊ CỐT THÉP TỔNG HỢP");
		string string_ = ((!string.IsNullOrWhiteSpace(scheduleExportRequest_0.Options?.GrandTotalLabel)) ? scheduleExportRequest_0.Options.GrandTotalLabel.Trim().ToUpperInvariant() : "TỔNG CỘNG KHỐI LƯỢNG THÉP");
		List<DrawingScene> list = Y1hscwsaHPd(list_0, scheduleExportRequest_0.Options, num, shopDrawingContext_0.PaperInnerWidthMm * num, shopDrawingContext_0.PaperInnerHeightMm * num, text, string_);
		if (list.Count != 0)
		{
			List<ShopSheetBindingRecord> list2 = (from b in shopDomainSyncState_0.RevitSheets
				where b != null && b.IsScheduleSheet && !string.Equals(b.ScheduleScope, "PER_COMPONENT", StringComparison.OrdinalIgnoreCase)
				orderby b.PageOrder
				select b).ToList();
			string cHy338BkR6E = ShopDrawingNamingHelper.tBJsNMSjE9P(shopDrawingContext_0.Domain, bool_0: true);
			double num2 = shopDrawingContext_0.PaperPadLeftMm * num + 5.0 * num;
			double num3 = (shopDrawingContext_0.PaperPadBottomMm + shopDrawingContext_0.PaperInnerHeightMm) * num - 4.5 * num;
			List<ShopSheetBindingRecord> list3 = new List<ShopSheetBindingRecord>();
			int num4 = 0;
			while (num4 < list.Count)
			{
				ShopSheetBindingRecord shopSheetBindingRecord = ((num4 >= list2.Count) ? null : list2[num4]);
				string text2 = ShopDrawingNamingHelper.ih7sNNXtZwU(shopDrawingContext_0.Domain, num4 + 1, list.Count);
				List<string> ienumerable_ = ShopDrawingNamingHelper.yOlsNTW8FPw(shopDrawingContext_0.Domain, "", num4);
				object obj;
				if (!string.IsNullOrWhiteSpace(shopSheetBindingRecord?.LastAutoViewName))
				{
					obj = shopSheetBindingRecord.LastAutoViewName;
				}
				else
				{
					if (shopSheetBindingRecord != null)
					{
						obj = shopSheetBindingRecord.ViewName;
						if (obj != null)
						{
							goto IL_01b0;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
				}
				goto IL_01b0;
				IL_02cf:
				object obj2;
				string viewportUniqueId = (string)obj2;
				DraftingSheetResult draftingSheetResult2;
				ViewSheet YMn331BgOi7;
				string text3;
				double double_;
				double double_2;
				ShopSheetBindingRecord shopSheetBindingRecord2 = new ShopSheetBindingRecord
				{
					Domain = shopDrawingContext_0.Domain,
					IsPerComponentView = false,
					IsScheduleSheet = true,
					ScheduleScope = "COMBINED",
					ScheduleComponentKey = "TONG_HOP",
					ScheduleComponentName = "TONG_HOP",
					LastAutoViewName = text2,
					PageOrder = num4,
					ViewName = ((draftingSheetResult2.View != null && draftingSheetResult2.View.IsValidObject) ? draftingSheetResult2.View.Name : text2),
					ViewUniqueId = (draftingSheetResult2.ViewUniqueId ?? ""),
					SheetUniqueId = ((YMn331BgOi7 != null && YMn331BgOi7.IsValidObject) ? YMn331BgOi7.UniqueId : ""),
					ViewportUniqueId = viewportUniqueId,
					SheetNumber = ((YMn331BgOi7 != null && YMn331BgOi7.IsValidObject) ? (YMn331BgOi7.SheetNumber ?? "") : ""),
					SheetName = ((YMn331BgOi7 != null && YMn331BgOi7.IsValidObject) ? (YMn331BgOi7.Name ?? "") : ""),
					TitleBlockSymbolUniqueId = titleBlockSymbolUniqueId,
					FrameScale = num,
					InnerWidthMm = shopDrawingContext_0.PaperInnerWidthMm * num,
					InnerHeightMm = shopDrawingContext_0.PaperInnerHeightMm * num,
					PadLeftMm = shopDrawingContext_0.PaperPadLeftMm * num,
					PadBottomMm = shopDrawingContext_0.PaperPadBottomMm * num,
					Slots = new List<ShopSlotBindingRecord>
					{
						new ShopSlotBindingRecord
						{
							ComponentKey = text3,
							BaseComponentName = "SCHEDULE_COMBINED",
							PageIndex = num4,
							OwnerKey = text3,
							SlotLeftMm = num2,
							SlotBottomMm = num3 - double_,
							SlotWidthMm = double_2,
							SlotHeightMm = double_,
							FrameScale = num
						}
					}
				};
				list3.Add(shopSheetBindingRecord2);
				string text4;
				if (draftingSheetResult2.View != null && draftingSheetResult2.View.IsValidObject)
				{
					list_1.Add(new DraftingViewRenamePlan
					{
						View = draftingSheetResult2.View,
						TargetName = text2,
						PreviousAutoName = text4,
						Record = shopSheetBindingRecord2
					});
				}
				num4++;
				continue;
				IL_01b0:
				text4 = (string)obj;
				text3 = $"SCHED_TOTAL:{shopDrawingContext_0.Domain}:{num4}";
				DrawingScene tmcTvYsmzVDt6gxiuBxi_ = PnoscSex9Hk(list[num4], text3, out var _, out var _, out double_2, out double_);
				draftingSheetResult2 = revitDraftingRenderer_0.awlsjwRqBZK(tmcTvYsmzVDt6gxiuBxi_, text2, shopDrawingContext_0.ViewTemplateId, shopSheetBindingRecord?.ViewUniqueId, bool_0: true, text4, bool_1: false, ienumerable_);
				draftingExportResult_0.TotalElements += draftingSheetResult2.ElementCount;
				if (draftingSheetResult2.View != null && draftingSheetResult2.View.IsValidObject)
				{
					draftingExportResult_0.Views.Add(draftingSheetResult2.View);
					if (!bool_0 && draftingExportResult_0.FirstActiveView == null)
					{
						draftingExportResult_0.FirstActiveView = draftingSheetResult2.View;
					}
				}
				YMn331BgOi7 = ((draftingSheetResult2.Sheet != null && draftingSheetResult2.Sheet.IsValidObject) ? draftingSheetResult2.Sheet : PCBsc82146C(kpd33WbXdWQ, shopSheetBindingRecord?.SheetUniqueId));
				Viewport viewport = null;
				if (bool_0 && draftingSheetResult2.View != null && draftingSheetResult2.View.IsValidObject)
				{
					if (YMn331BgOi7 == null || !YMn331BgOi7.IsValidObject)
					{
						ViewSheet viewSheet = ((num4 == 0 && shopDrawingContext_0.PreferSheetForCombined != null && shopDrawingContext_0.PreferSheetForCombined.IsValidObject) ? shopDrawingContext_0.PreferSheetForCombined : null);
						if (viewSheet == null || !Viewport.CanAddViewToSheet(kpd33WbXdWQ, viewSheet.Id, draftingSheetResult2.View.Id))
						{
							int value = num4 + 1;
							int count = list.Count;
							string HSK33qeLpMx = ((count <= 1) ? text : $"{text} - TỜ {value}/{count}");
							YMn331BgOi7 = revitDraftingRenderer_0.NyBsjQAXlva(elementId_0, (ViewSheet sh) =>
							{
								ShopDrawingNamingHelper.ziysNDoJU8s(kpd33WbXdWQ, sh, cHy338BkR6E, HSK33qeLpMx, hashSet_0);
							});
						}
						else
						{
							YMn331BgOi7 = viewSheet;
						}
					}
					if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
					{
						viewport = revitDraftingRenderer_0.TtMsj6TfyAd(draftingSheetResult2.View, YMn331BgOi7, num2, num3);
					}
				}
				if (YMn331BgOi7 == null || !YMn331BgOi7.IsValidObject)
				{
					draftingExportResult_0.ReportLines.Add(text2 + "  →  Drafting View (Project Browser)");
				}
				else
				{
					if (!draftingExportResult_0.Sheets.Any((ViewSheet s) => s.Id == YMn331BgOi7.Id))
					{
						draftingExportResult_0.Sheets.Add(YMn331BgOi7);
					}
					if (draftingExportResult_0.FirstActiveView == null)
					{
						draftingExportResult_0.FirstActiveView = YMn331BgOi7;
					}
					draftingExportResult_0.ReportLines.Add(text2 + "  →  Sheet " + YMn331BgOi7.SheetNumber);
				}
				if (!string.IsNullOrWhiteSpace(draftingSheetResult2.ViewportUniqueId))
				{
					obj2 = draftingSheetResult2.ViewportUniqueId;
				}
				else if (viewport == null || !viewport.IsValidObject)
				{
					if (shopSheetBindingRecord != null)
					{
						obj2 = shopSheetBindingRecord.ViewportUniqueId;
						if (obj2 != null)
						{
							goto IL_02cf;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "";
				}
				else
				{
					obj2 = viewport.UniqueId;
				}
				goto IL_02cf;
			}
			if (list2.Count > list.Count)
			{
				List<ShopSheetBindingRecord> ilist_ = list2.Skip(list.Count).ToList();
				RevitDraftingRenderer.XHQsjXmTl8b(kpd33WbXdWQ, ilist_);
			}
			foreach (ShopSheetBindingRecord item in list2)
			{
				shopDomainSyncState_0.RevitSheets.Remove(item);
			}
			shopDomainSyncState_0.RevitSheets.AddRange(list3);
		}
		else
		{
			draftingExportResult_0.Warnings.Add("Khong dung duoc trang bang thong ke tong hop nao.");
		}
	}

	private static List<RebarScheduleRowItem> KoqscGkYrFH(IList<RebarScheduleRowItem> ilist_0, HashSet<string> hashSet_0)
	{
		List<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return list;
		}
		bool flag = hashSet_0 != null && hashSet_0.Count > 0;
		RebarScheduleRowItem rebarScheduleRowItem = null;
		int num = 0;
		foreach (RebarScheduleRowItem item2 in ilist_0)
		{
			if (item2 == null)
			{
				continue;
			}
			if (!item2.IsGroupHeaderRow)
			{
				if (!item2.IsSubtotalRow)
				{
					if (!item2.IsSelected)
					{
						continue;
					}
					string item = ((!string.IsNullOrWhiteSpace(item2.CompName)) ? item2.CompName.Trim() : "CK1");
					if (!flag || hashSet_0.Contains(item))
					{
						if (rebarScheduleRowItem != null)
						{
							list.Add(rebarScheduleRowItem);
							rebarScheduleRowItem = null;
						}
						list.Add(item2);
						num++;
					}
				}
				else
				{
					if (num > 0)
					{
						list.Add(item2);
					}
					rebarScheduleRowItem = null;
					num = 0;
				}
			}
			else
			{
				rebarScheduleRowItem = item2;
				num = 0;
			}
		}
		return list;
	}

	private static List<RebarScheduleRowItem> mLCschXojKC(List<RebarScheduleRowItem> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return new List<RebarScheduleRowItem>();
		}
		List<string> list = (from r in list_0
			where r != null && !string.IsNullOrWhiteSpace(r.StoryName)
			select r.StoryName.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		if (list.Count > 1)
		{
			List<RebarScheduleRowItem> list2 = new List<RebarScheduleRowItem>();
			foreach (string kH633mnn9uK in list)
			{
				List<RebarScheduleRowItem> list3 = list_0.Where((RebarScheduleRowItem r) => r != null && string.Equals((r.StoryName ?? "").Trim(), kH633mnn9uK, StringComparison.OrdinalIgnoreCase)).ToList();
				if (list3.Count != 0)
				{
					list2.Add(new RebarScheduleRowItem
					{
						IsGroupHeaderRow = true,
						CompName = list3[0].CompName,
						StoryName = kH633mnn9uK,
						GroupTitle = kH633mnn9uK.ToUpperInvariant()
					});
					list2.AddRange(list3);
				}
			}
			List<RebarScheduleRowItem> collection = list_0.Where((RebarScheduleRowItem r) => r != null && string.IsNullOrWhiteSpace(r.StoryName)).ToList();
			list2.AddRange(collection);
			return list2;
		}
		return list_0.ToList();
	}

	public static List<DrawingScene> Y1hscwsaHPd(IList<RebarScheduleRowItem> ilist_0, RebarScheduleRenderOptions rebarScheduleRenderOptions_0, double double_1, double double_2, double double_3, string string_0, string string_1, int int_0 = 0)
	{
		List<DrawingScene> list = new List<DrawingScene>();
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return list;
		}
		RebarScheduleRenderOptions yUQQUjscqjPVaXfUyni9 = rebarScheduleRenderOptions_0 ?? new RebarScheduleRenderOptions();
		double num = 5.0 * double_1;
		double num2 = 4.5 * double_1;
		double num3 = Math.Max(1.6, Math.Min(2.4, DrawingStyleStorage.Current.NoteTextHeightMm));
		double num4 = num3 / 220.0 * double_1;
		double num5 = WWrscO1Wpok[10] * num4;
		double num6 = 2000.0 * num4;
		double num7 = 900.0 * num4;
		double num8 = Math.Max(num6 + 10.0 * num7, double_3);
		double num9 = Math.Max(num6 + 8.0 * num7, num8 - 2.0 * num2);
		int int_1 = Math.Max(8, (int)Math.Floor((num9 - num6) / num7) - 2);
		List<RebarScheduleRowItem> list2 = ilist_0.Where((RebarScheduleRowItem r) => r != null && !r.IsGroupHeaderRow && !r.IsSubtotalRow && r.IsSelected).ToList();
		if (list2.Count != 0)
		{
			List<int> list3 = (from d in (from r in list2
					where r.DiaMm > 0
					select r.DiaMm).Distinct()
				orderby d
				select d).ToList();
			int num10 = 0;
			num10 = ((yUQQUjscqjPVaXfUyni9.IncludeDiameterSummary && list3.Count > 0) ? (num10 + (3 + list3.Count)) : (num10 + 1));
			if (yUQQUjscqjPVaXfUyni9.IncludeBoqSummary && list3.Count > 0)
			{
				num10 += 6;
			}
			List<List<RebarScheduleRowItem>> list4 = hDUscQk5nNF(ilist_0, int_1, num10);
			if (list4.Count != 0)
			{
				double num11 = 10.0 * double_1;
				int num12 = ((int_0 > 0) ? int_0 : ((2.0 * num5 + num11 > Math.Max(num5, double_2) - 2.0 * num) ? 1 : 2));
				double double_4 = Math.Round(list2.Sum((RebarScheduleRowItem r) => r.TotalLengthM), 2);
				double double_5 = Math.Round(list2.Sum((RebarScheduleRowItem r) => r.TotalWeightKg), 2);
				for (int num13 = 0; num13 < list4.Count; num13 += num12)
				{
					int num14 = Math.Min(num12, list4.Count - num13);
					DrawingScene drawingScene = new DrawingScene();
					for (int num15 = 0; num15 < num14; num15++)
					{
						int num16 = num13 + num15;
						bool bool_ = num16 == list4.Count - 1;
						double double_6 = (double)num15 * (num5 + num11);
						double double_7 = 0.0 - num6 - 650.0 * num4;
						oPpsc6LHcC6(drawingScene, list4[num16], double_6, double_7, num4, num3, double_1, yUQQUjscqjPVaXfUyni9, (num15 != 0) ? "" : string_0, bool_, string_1, list2, double_4, double_5);
					}
					list.Add(drawingScene);
				}
				return list;
			}
			return list;
		}
		return list;
	}

	private static List<List<RebarScheduleRowItem>> hDUscQk5nNF(IList<RebarScheduleRowItem> ilist_0, int int_0, int int_1)
	{
		List<List<RebarScheduleRowItem>> list = new List<List<RebarScheduleRowItem>>();
		List<List<RebarScheduleRowItem>> list2 = new List<List<RebarScheduleRowItem>>();
		int i = 0;
		while (i < ilist_0.Count)
		{
			RebarScheduleRowItem rebarScheduleRowItem = ilist_0[i];
			if (rebarScheduleRowItem != null)
			{
				if (rebarScheduleRowItem.IsGroupHeaderRow || rebarScheduleRowItem.IsSubtotalRow)
				{
					list2.Add(new List<RebarScheduleRowItem> { rebarScheduleRowItem });
					i++;
					continue;
				}
				string b = (rebarScheduleRowItem.CompName ?? "").Trim();
				string b2 = (rebarScheduleRowItem.StoryName ?? "").Trim();
				List<RebarScheduleRowItem> list3 = new List<RebarScheduleRowItem>();
				for (; i < ilist_0.Count; i++)
				{
					RebarScheduleRowItem rebarScheduleRowItem2 = ilist_0[i];
					if (rebarScheduleRowItem2 == null || rebarScheduleRowItem2.IsGroupHeaderRow || rebarScheduleRowItem2.IsSubtotalRow || !string.Equals((rebarScheduleRowItem2.CompName ?? "").Trim(), b, StringComparison.OrdinalIgnoreCase) || !string.Equals((rebarScheduleRowItem2.StoryName ?? "").Trim(), b2, StringComparison.OrdinalIgnoreCase))
					{
						break;
					}
					list3.Add(rebarScheduleRowItem2);
				}
				if (list3.Count > int_0)
				{
					for (int j = 0; j < list3.Count; j += int_0)
					{
						list2.Add(list3.Skip(j).Take(int_0).ToList());
					}
				}
				else
				{
					list2.Add(list3);
				}
			}
			else
			{
				i++;
			}
		}
		List<RebarScheduleRowItem> list4 = new List<RebarScheduleRowItem>();
		int num = 0;
		for (int k = 0; k < list2.Count; k++)
		{
			List<RebarScheduleRowItem> list5 = list2[k];
			bool flag;
			int num2 = ((flag = k == list2.Count - 1) ? int_1 : 0);
			int num3 = ((list5.Count == 1 && list5[0].IsGroupHeaderRow && k + 1 < list2.Count) ? list2[k + 1].Count : 0);
			int num4 = list5.Count + num3 + (flag ? num2 : 0);
			if (list4.Count > 0 && num + num4 > int_0)
			{
				list.Add(list4);
				list4 = new List<RebarScheduleRowItem>();
				num = 0;
			}
			list4.AddRange(list5);
			num += list5.Count;
		}
		if (list4.Count > 0)
		{
			if (num + int_1 <= int_0 + 2 || list4.Count <= 3)
			{
				list.Add(list4);
			}
			else
			{
				list.Add(list4);
			}
		}
		return list;
	}

	private static void oPpsc6LHcC6(DrawingScene drawingScene_0, List<RebarScheduleRowItem> list_0, double double_1, double double_2, double double_3, double double_4, double double_5, RebarScheduleRenderOptions rebarScheduleRenderOptions_0, string string_0, bool bool_0, string string_1, List<RebarScheduleRowItem> list_1, double double_6, double double_7)
	{
		double num = WWrscO1Wpok[10] * double_3;
		double num2 = 900.0 * double_3;
		qD5scrpfkfQ(drawingScene_0, double_1, double_2, double_3, string_0);
		int num3 = 0;
		int i = 0;
		while (i < list_0.Count)
		{
			RebarScheduleRowItem rebarScheduleRowItem = list_0[i];
			if (rebarScheduleRowItem != null)
			{
				if (!rebarScheduleRowItem.IsGroupHeaderRow)
				{
					if (!rebarScheduleRowItem.IsSubtotalRow)
					{
						string text = (rebarScheduleRowItem.CompName ?? "").Trim();
						string b = (rebarScheduleRowItem.StoryName ?? "").Trim();
						int num4 = num3;
						int value = Math.Max(1, rebarScheduleRowItem.NumComps);
						for (; i < list_0.Count; i++)
						{
							RebarScheduleRowItem rebarScheduleRowItem2 = list_0[i];
							if (rebarScheduleRowItem2 == null || rebarScheduleRowItem2.IsGroupHeaderRow || rebarScheduleRowItem2.IsSubtotalRow || !string.Equals((rebarScheduleRowItem2.CompName ?? "").Trim(), text, StringComparison.OrdinalIgnoreCase) || !string.Equals((rebarScheduleRowItem2.StoryName ?? "").Trim(), b, StringComparison.OrdinalIgnoreCase))
							{
								break;
							}
							double num5 = double_2 - (double)num3 * num2;
							aRjscX1JNcX(drawingScene_0, rebarScheduleRowItem2, double_1, num5, double_3, rebarScheduleRenderOptions_0);
							if (!rebarScheduleRenderOptions_0.MergeComponentCells)
							{
								string text2 = ((!string.IsNullOrWhiteSpace(text)) ? $"{text} (SL:{rebarScheduleRowItem2.NumComps})" : $"(SL:{rebarScheduleRowItem2.NumComps})");
								drawingScene_0.Texts.Add(new SceneText
								{
									X = double_1 + 0.5 * WWrscO1Wpok[1] * double_3,
									Y = num5 - 450.0 * double_3,
									Text = text2,
									Height = 160.0 * double_3,
									Align = "CENTER",
									Layer = "HT_text"
								});
								drawingScene_0.Lines.Add(new SceneLine
								{
									X1 = double_1,
									Y1 = num5 - num2,
									X2 = double_1 + WWrscO1Wpok[1] * double_3,
									Y2 = num5 - num2,
									Layer = "HT_net khung",
									Symbol = true
								});
							}
							num3++;
						}
						double num6 = double_2 - (double)num4 * num2;
						double num7 = double_2 - (double)num3 * num2;
						drawingScene_0.Lines.Add(new SceneLine
						{
							X1 = double_1,
							Y1 = num7,
							X2 = double_1 + WWrscO1Wpok[1] * double_3,
							Y2 = num7,
							Layer = "HT_net khung",
							Symbol = true
						});
						if (rebarScheduleRenderOptions_0.MergeComponentCells)
						{
							string text3 = ((!string.IsNullOrWhiteSpace(text)) ? text : "CK1");
							string text4 = $"(SL: {value})";
							double num8 = Math.Abs(num6 - num7);
							double num9 = double_4 * double_5;
							double val = (num8 - 1.4 * num9) / Math.Max(1.0, 0.72 * (double)text3.Length);
							double num10 = Math.Min(num9 * 1.12, Math.Max(num9 * 0.72, val));
							double val2 = (num8 - 1.4 * num9) / Math.Max(1.0, 0.72 * (double)text4.Length);
							double height = Math.Min(num10 * 0.9, Math.Max(num9 * 0.65, val2));
							drawingScene_0.Texts.Add(new SceneText
							{
								X = double_1 + 0.36 * WWrscO1Wpok[1] * double_3,
								Y = 0.5 * (num6 + num7),
								Text = text3,
								Height = num10,
								omusmaMeFcL = 90.0,
								Align = "CENTER",
								Layer = "HT_text"
							});
							drawingScene_0.Texts.Add(new SceneText
							{
								X = double_1 + 0.68 * WWrscO1Wpok[1] * double_3,
								Y = 0.5 * (num6 + num7),
								Text = text4,
								Height = height,
								omusmaMeFcL = 90.0,
								Align = "CENTER",
								Layer = "HT_text"
							});
						}
					}
					else
					{
						double num11 = double_2 - (double)num3 * num2;
						double num12 = num11 - num2;
						vLYscIATAor(drawingScene_0, double_1, num12, num, num2, "HT_net khung");
						drawingScene_0.Lines.Add(new SceneLine
						{
							X1 = double_1 + WWrscO1Wpok[8] * double_3,
							Y1 = num11,
							X2 = double_1 + WWrscO1Wpok[8] * double_3,
							Y2 = num12,
							Layer = "HT_net khung",
							Symbol = true
						});
						drawingScene_0.Lines.Add(new SceneLine
						{
							X1 = double_1 + WWrscO1Wpok[9] * double_3,
							Y1 = num11,
							X2 = double_1 + WWrscO1Wpok[9] * double_3,
							Y2 = num12,
							Layer = "HT_net khung",
							Symbol = true
						});
						drawingScene_0.Texts.Add(new SceneText
						{
							X = double_1 + 0.5 * WWrscO1Wpok[8] * double_3,
							Y = 0.5 * (num11 + num12),
							Text = ((!string.IsNullOrWhiteSpace(rebarScheduleRowItem.SubtotalLabel)) ? rebarScheduleRowItem.SubtotalLabel.Trim() : "TỔNG NHÓM"),
							Height = 200.0 * double_3,
							Align = "CENTER",
							Layer = "HT_text"
						});
						num3++;
						i++;
					}
				}
				else
				{
					double num13 = double_2 - (double)num3 * num2;
					double num14 = num13 - num2;
					vLYscIATAor(drawingScene_0, double_1, num14, num, num2, "HT_net khung");
					drawingScene_0.Texts.Add(new SceneText
					{
						X = double_1 + 0.5 * num,
						Y = 0.5 * (num13 + num14),
						Text = (rebarScheduleRowItem.GroupTitle ?? rebarScheduleRowItem.CompName ?? "").Trim(),
						Height = 200.0 * double_3,
						Align = "CENTER",
						Layer = "HT_Name"
					});
					num3++;
					i++;
				}
			}
			else
			{
				i++;
			}
		}
		double num15 = double_2 - (double)num3 * num2;
		if (bool_0)
		{
			List<IGrouping<int, RebarScheduleRowItem>> list = (from r in list_1 ?? list_0.Where((RebarScheduleRowItem r) => r != null && !r.IsGroupHeaderRow && !r.IsSubtotalRow).ToList()
				where r != null && r.DiaMm > 0
				group r by r.DiaMm into g
				orderby g.Key
				select g).ToList();
			double double_8 = double_4 * double_5;
			num15 = ((rebarScheduleRenderOptions_0.IncludeDiameterSummary && list.Count > 0) ? UnRsc0AVNY0(drawingScene_0, list, double_1, num15, num, num2, double_3, double_8, string_1, double_6, double_7) : mZBsc2TbTfF(drawingScene_0, double_1, num15, num, num2, double_3, double_8, string_1, double_6, double_7));
			if (rebarScheduleRenderOptions_0.IncludeBoqSummary && list.Count > 0)
			{
				lfwscfjPYk6(drawingScene_0, list_1, double_1, num15 - 0.5 * num2, num, num2, double_3, double_8);
			}
		}
		else
		{
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = double_1,
				Y1 = num15,
				X2 = double_1 + num,
				Y2 = num15,
				Layer = "HT_net khung",
				Symbol = true
			});
		}
	}

	private static void qD5scrpfkfQ(DrawingScene drawingScene_0, double double_1, double double_2, double double_3, string string_0)
	{
		double[] wWrscO1Wpok = WWrscO1Wpok;
		GiZscuZBTH8(0.0, 0.0, wWrscO1Wpok[10], 0.0);
		GiZscuZBTH8(0.0, 2000.0, wWrscO1Wpok[10], 2000.0);
		GiZscuZBTH8(wWrscO1Wpok[6], 1000.0, wWrscO1Wpok[8], 1000.0);
		int[] array = new int[10] { 0, 1, 2, 3, 4, 5, 6, 8, 9, 10 };
		foreach (int num in array)
		{
			GiZscuZBTH8(wWrscO1Wpok[num], 0.0, wWrscO1Wpok[num], 2000.0);
		}
		GiZscuZBTH8(wWrscO1Wpok[7], 0.0, wWrscO1Wpok[7], 1000.0);
		string string_1 = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0 : "BẢNG THỐNG KÊ CỐT THÉP");
		if (!string.IsNullOrEmpty(string_0))
		{
			Vy9sc1pmVXf(string_1, 8702.646, 2550.0, 380.0, "HT_Name", bool_0: true);
		}
		Vy9sc1pmVXf("TÊN", 702.646, 1320.0, 200.0);
		Vy9sc1pmVXf("CẤU KIỆN", 702.646, 680.0, 200.0);
		Vy9sc1pmVXf("SỐ", 1905.292, 1320.0, 200.0);
		Vy9sc1pmVXf("HIỆU", 1905.292, 680.0, 200.0);
		Vy9sc1pmVXf("HÌNH DẠNG &", 4905.292, 1320.0, 200.0);
		Vy9sc1pmVXf("KÍCH THƯỚC (mm)", 4905.292, 680.0, 200.0);
		Vy9sc1pmVXf("Ø", 7905.292, 1320.0, 200.0);
		Vy9sc1pmVXf("(mm)", 7905.292, 680.0, 200.0);
		Vy9sc1pmVXf("CHIỀU DÀI", 9405.292, 1480.0, 200.0);
		Vy9sc1pmVXf("1 THANH", 9405.292, 1000.0, 200.0);
		Vy9sc1pmVXf("(mm)", 9405.292, 520.0, 200.0);
		Vy9sc1pmVXf("SỐ", 10905.292, 1320.0, 200.0);
		Vy9sc1pmVXf("C.KIỆN", 10905.292, 680.0, 200.0);
		Vy9sc1pmVXf("SỐ THANH", 12405.292, 1500.0, 200.0);
		Vy9sc1pmVXf("MỘT", 11905.292, 680.0, 190.0);
		Vy9sc1pmVXf("CK", 11905.292, 280.0, 190.0);
		Vy9sc1pmVXf("TOÀN", 12905.292, 680.0, 190.0);
		Vy9sc1pmVXf("BỘ", 12905.292, 280.0, 190.0);
		Vy9sc1pmVXf("TỔNG", 14405.292, 1480.0, 200.0);
		Vy9sc1pmVXf("CHIỀU DÀI", 14405.292, 1000.0, 200.0);
		Vy9sc1pmVXf("(m)", 14405.292, 520.0, 200.0);
		Vy9sc1pmVXf("TỔNG", 16405.292, 1480.0, 200.0);
		Vy9sc1pmVXf("TRỌNG LƯỢNG", 16405.292, 1000.0, 190.0);
		Vy9sc1pmVXf("(kg)", 16405.292, 520.0, 200.0);
		void GiZscuZBTH8(double num2, double num3, double num4, double num5)
		{
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = double_1 + num2 * double_3,
				Y1 = double_2 + num3 * double_3,
				X2 = double_1 + num4 * double_3,
				Y2 = double_2 + num5 * double_3,
				Layer = "HT_net khung",
				Symbol = true
			});
		}
		void Vy9sc1pmVXf(string text, double num2, double num3, double num4, string layer = "HT_text", bool bool_0 = false)
		{
			drawingScene_0.Texts.Add(new SceneText
			{
				X = double_1 + num2 * double_3,
				Y = double_2 + num3 * double_3,
				Text = text,
				Height = num4 * double_3,
				Layer = layer,
				Align = "CENTER",
				Underline = bool_0
			});
		}
	}

	private static void aRjscX1JNcX(DrawingScene drawingScene_0, RebarScheduleRowItem rebarScheduleRowItem_0, double double_1, double double_2, double double_3, RebarScheduleRenderOptions rebarScheduleRenderOptions_0)
	{
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da2: Unknown result type (might be due to invalid IL or missing references)
		string text = RebarShapeFormatter.voDsZ1Ajtcs(rebarScheduleRowItem_0.ShapeCode);
		string text2 = KGlscyCis8E(rebarScheduleRowItem_0.L1Text, rebarScheduleRowItem_0.L1Mm, rebarScheduleRenderOptions_0.RoundFactor);
		string value = KGlscyCis8E(rebarScheduleRowItem_0.L2Text, rebarScheduleRowItem_0.L2Mm, rebarScheduleRenderOptions_0.RoundFactor);
		string value2 = KGlscyCis8E(rebarScheduleRowItem_0.L3Text, rebarScheduleRowItem_0.L3Mm, rebarScheduleRenderOptions_0.RoundFactor);
		string value3 = KGlscyCis8E(rebarScheduleRowItem_0.L4Text, rebarScheduleRowItem_0.L4Mm, rebarScheduleRenderOptions_0.RoundFactor);
		string value4 = KGlscyCis8E(rebarScheduleRowItem_0.L5Text, rebarScheduleRowItem_0.L5Mm, rebarScheduleRenderOptions_0.RoundFactor);
		string text3 = ((!string.IsNullOrWhiteSpace(rebarScheduleRowItem_0.GocText)) ? rebarScheduleRowItem_0.GocText.Trim() : "");
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			{
				"SHT",
				rebarScheduleRowItem_0.BarMark ?? ""
			},
			{
				"DK",
				(rebarScheduleRowItem_0.DiaMm <= 0) ? "" : rebarScheduleRowItem_0.DiaMm.ToString(CultureInfo.InvariantCulture)
			},
			{
				"CDT",
				Math.Round(rebarScheduleRowItem_0.LengthMm).ToString("0", CultureInfo.InvariantCulture)
			},
			{
				"SCK",
				Math.Max(1, rebarScheduleRowItem_0.NumComps).ToString(CultureInfo.InvariantCulture)
			},
			{
				"MCK",
				Math.Max(0, rebarScheduleRowItem_0.CountPerComp).ToString(CultureInfo.InvariantCulture)
			},
			{
				"ALL_CK",
				Math.Max(0, rebarScheduleRowItem_0.TotalCount).ToString(CultureInfo.InvariantCulture)
			},
			{
				"Lenght",
				rebarScheduleRowItem_0.TotalLengthM.ToString("F2", CultureInfo.InvariantCulture)
			},
			{
				"Length",
				rebarScheduleRowItem_0.TotalLengthM.ToString("F2", CultureInfo.InvariantCulture)
			},
			{
				"KL",
				rebarScheduleRowItem_0.TotalWeightKg.ToString("F2", CultureInfo.InvariantCulture)
			},
			{
				"L1",
				(!string.IsNullOrEmpty(text2)) ? text2 : ((!(text == "01")) ? "" : $"{Math.Round(rebarScheduleRowItem_0.LengthMm):0}")
			},
			{ "L2", value },
			{ "L3", value2 },
			{ "L4", value3 },
			{ "L5", value4 },
			{ "Goc", text3 }
		};
		string text4 = null;
		switch (text)
		{
		case "07":
		case "01":
		case "11":
		case "04":
		case "02":
		case "12":
		case "22":
		case "06":
		case "16":
		case "09":
		case "03":
		case "10":
			text4 = "HT_" + text;
			break;
		case "05":
			text4 = ((!string.IsNullOrEmpty(value2)) ? "HT_04" : "HT_02");
			break;
		}
		if (text4 != null && RevitDraftingRenderer.WvqsjotdTy3(drawingScene_0, text4, double_1, double_2, double_3, dictionary))
		{
			return;
		}
		double[] wWrscO1Wpok = WWrscO1Wpok;
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = double_1 + wWrscO1Wpok[1] * double_3,
			Y1 = double_2 - 900.0 * double_3,
			X2 = double_1 + wWrscO1Wpok[10] * double_3,
			Y2 = double_2 - 900.0 * double_3,
			Layer = "HT_net khung",
			Symbol = true
		});
		for (int i = 0; i < wWrscO1Wpok.Length; i++)
		{
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = double_1 + wWrscO1Wpok[i] * double_3,
				Y1 = double_2,
				X2 = double_1 + wWrscO1Wpok[i] * double_3,
				Y2 = double_2 - 900.0 * double_3,
				Layer = "HT_net khung",
				Symbol = true
			});
		}
		bJVsc7rqeo4(dictionary["SHT"], 1905.292, -450.0, 220.0);
		bJVsc7rqeo4(dictionary["DK"], 7905.292, -450.0, 220.0);
		bJVsc7rqeo4(dictionary["CDT"], 9405.292, -450.0, 220.0);
		bJVsc7rqeo4(dictionary["SCK"], 10905.292, -450.0, 220.0);
		bJVsc7rqeo4(dictionary["MCK"], 11905.292, -450.0, 220.0);
		bJVsc7rqeo4(dictionary["ALL_CK"], 12905.292, -450.0, 220.0);
		bJVsc7rqeo4(dictionary["Length"], 14405.292, -450.0, 220.0);
		bJVsc7rqeo4(dictionary["KL"], 16405.292, -450.0, 220.0);
		if (!(text == "T3"))
		{
			if (text == "SP")
			{
				List<Point> list = new List<Point>();
				int num = 4;
				double num2 = 3500.0;
				double num3 = 350.0;
				for (int j = 0; j <= num * 2; j++)
				{
					double num4 = num2 + (double)j * num3;
					double num5 = ((j % 2 == 0) ? (-630.0) : (-230.0));
					list.Add(new Point(double_1 + num4 * double_3, double_2 + num5 * double_3));
				}
				drawingScene_0.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = false,
					Layer = "HT_thep chu",
					Symbol = true,
					gl8sm2foyLO = list
				});
				bJVsc7rqeo4($"D={text2} a={value} H={value2}".Trim(), 4905.292, -730.0, 145.0);
				return;
			}
			if (rebarScheduleRowItem_0.CustomPreviewPoints == null || rebarScheduleRowItem_0.CustomPreviewPoints.Count < 2)
			{
				List<Point> list2 = new List<Point>
				{
					new Point(double_1 + 3450.0 * double_3, double_2 - 580.0 * double_3),
					new Point(double_1 + 6350.0 * double_3, double_2 - 580.0 * double_3)
				};
				if (!string.IsNullOrEmpty(value))
				{
					list2 = new List<Point>
					{
						new Point(double_1 + 3500.0 * double_3, double_2 - 220.0 * double_3),
						new Point(double_1 + 3500.0 * double_3, double_2 - 620.0 * double_3),
						new Point(double_1 + 6300.0 * double_3, double_2 - 620.0 * double_3)
					};
					if (!string.IsNullOrEmpty(value2))
					{
						list2.Add(new Point(double_1 + 6300.0 * double_3, double_2 - 220.0 * double_3));
					}
				}
				drawingScene_0.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = false,
					Layer = "HT_thep chu",
					Symbol = true,
					gl8sm2foyLO = list2
				});
				string text5 = RebarShapeFormatter.elnsZq2Geps(rebarScheduleRowItem_0, rebarScheduleRenderOptions_0.RoundFactor, rebarScheduleRenderOptions_0.IncludeHooks);
				if (text5.Length > 34)
				{
					text5 = text5.Substring(0, 34);
				}
				bJVsc7rqeo4(text5, 4905.292, -410.0, 145.0);
				return;
			}
			double num6 = rebarScheduleRowItem_0.CustomPreviewPoints.Min((Point p) => p.X);
			double num7 = rebarScheduleRowItem_0.CustomPreviewPoints.Max((Point p) => p.X);
			double num8 = rebarScheduleRowItem_0.CustomPreviewPoints.Min((Point p) => p.Y);
			double num9 = rebarScheduleRowItem_0.CustomPreviewPoints.Max((Point p) => p.Y);
			double num10 = Math.Max(1.0, num7 - num6);
			double num11 = Math.Max(1.0, num9 - num8);
			double num12 = 440.0;
			double num13 = Math.Min(2800.0 / num10, num12 / num11);
			double num14 = 0.5 * (num6 + num7);
			double num15 = 0.5 * (num8 + num9);
			List<Point> list3 = new List<Point>(rebarScheduleRowItem_0.CustomPreviewPoints.Count);
			foreach (Point customPreviewPoint in rebarScheduleRowItem_0.CustomPreviewPoints)
			{
				Point current = customPreviewPoint;
				double num16 = 4905.292 + (current.X - num14) * num13;
				double num17 = -450.0 + (current.Y - num15) * num13;
				list3.Add(new Point(double_1 + num16 * double_3, double_2 + num17 * double_3));
			}
			drawingScene_0.Polys.Add(new ScenePolyline
			{
				kjdsmf7ri0R = false,
				Layer = "HT_thep chu",
				Symbol = true,
				gl8sm2foyLO = list3
			});
			string text6 = RebarShapeFormatter.elnsZq2Geps(rebarScheduleRowItem_0, rebarScheduleRenderOptions_0.RoundFactor, rebarScheduleRenderOptions_0.IncludeHooks);
			if (text6.Length > 34)
			{
				text6 = text6.Substring(0, 34);
			}
			bJVsc7rqeo4(text6, 4905.292, -760.0, 138.0);
		}
		else
		{
			drawingScene_0.Circles.Add(new SceneCircle
			{
				CX = double_1 + 4905.292 * double_3,
				CY = double_2 - 450.0 * double_3,
				R = 230.0 * double_3,
				Layer = "HT_thep chu",
				Symbol = true
			});
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = double_1 + 5065.0 * double_3,
				Y1 = double_2 - 285.0 * double_3,
				X2 = double_1 + 4930.0 * double_3,
				Y2 = double_2 - 420.0 * double_3,
				Layer = "HT_thep chu",
				Symbol = true
			});
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = double_1 + 5110.0 * double_3,
				Y1 = double_2 - 335.0 * double_3,
				X2 = double_1 + 4975.0 * double_3,
				Y2 = double_2 - 470.0 * double_3,
				Layer = "HT_thep chu",
				Symbol = true
			});
			bJVsc7rqeo4(string.IsNullOrEmpty(text2) ? $"L={Math.Round(rebarScheduleRowItem_0.LengthMm):0}" : ("D=" + text2), 4905.292, -450.0, 155.0);
			if (!string.IsNullOrEmpty(text3))
			{
				bJVsc7rqeo4(text3, 6050.0, -250.0, 145.0);
			}
		}
		void bJVsc7rqeo4(string string_0, double num18, double num19, double num20, double omusmaMeFcL = 0.0)
		{
			if (!string.IsNullOrWhiteSpace(string_0))
			{
				drawingScene_0.Texts.Add(new SceneText
				{
					X = double_1 + num18 * double_3,
					Y = double_2 + num19 * double_3,
					Text = string_0,
					Height = num20 * double_3,
					Layer = "HT_text",
					Align = "CENTER",
					omusmaMeFcL = omusmaMeFcL
				});
			}
		}
	}

	private static double UnRsc0AVNY0(DrawingScene drawingScene_0, List<IGrouping<int, RebarScheduleRowItem>> list_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, string string_0, double double_7, double double_8)
	{
		double num = double_2 - double_4;
		vLYscIATAor(drawingScene_0, double_1, num, double_3, double_4, "HT_net khung");
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_1 + 0.5 * double_3,
			Y = 0.5 * (double_2 + num),
			Text = "BẢNG TỔNG HỢP KHỐI LƯỢNG THÉP THEO ĐƯỜNG KÍNH",
			Height = double_6 * 1.05,
			Align = "CENTER",
			Layer = "HT_text"
		});
		double num2 = num;
		double num3 = num2 - double_4;
		double y = 0.5 * (num2 + num3);
		vLYscIATAor(drawingScene_0, double_1, num3, double_3, double_4, "HT_net khung");
		int[] array = new int[5] { 3, 5, 7, 8, 9 };
		int[] array2 = array;
		foreach (int num4 in array2)
		{
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = double_1 + WWrscO1Wpok[num4] * double_5,
				Y1 = num2,
				X2 = double_1 + WWrscO1Wpok[num4] * double_5,
				Y2 = num3,
				Layer = "HT_net khung",
				Symbol = true
			});
		}
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_1 + 0.5 * (WWrscO1Wpok[0] + WWrscO1Wpok[3]) * double_5,
			Y = y,
			Text = "PHÂN LOẠI THÉP",
			Height = double_6 * 0.9,
			Align = "CENTER",
			Layer = "HT_text"
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_1 + 0.5 * (WWrscO1Wpok[3] + WWrscO1Wpok[5]) * double_5,
			Y = y,
			Text = "ĐƯỜNG KÍNH (mm)",
			Height = double_6 * 0.9,
			Align = "CENTER",
			Layer = "HT_text"
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_1 + 0.5 * (WWrscO1Wpok[5] + WWrscO1Wpok[7]) * double_5,
			Y = y,
			Text = "SỐ CÂY (11.7m)",
			Height = double_6 * 0.9,
			Align = "CENTER",
			Layer = "HT_text"
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_1 + 0.5 * (WWrscO1Wpok[7] + WWrscO1Wpok[8]) * double_5,
			Y = y,
			Text = "KG/M",
			Height = double_6 * 0.9,
			Align = "CENTER",
			Layer = "HT_text"
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_1 + 0.5 * (WWrscO1Wpok[8] + WWrscO1Wpok[9]) * double_5,
			Y = y,
			Text = "TỔNG DÀI (m)",
			Height = double_6 * 0.9,
			Align = "CENTER",
			Layer = "HT_text"
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_1 + 0.5 * (WWrscO1Wpok[9] + WWrscO1Wpok[10]) * double_5,
			Y = y,
			Text = "KHỐI LƯỢNG (kg)",
			Height = double_6 * 0.9,
			Align = "CENTER",
			Layer = "HT_text"
		});
		double num5 = num3;
		foreach (IGrouping<int, RebarScheduleRowItem> item in list_0)
		{
			int key = item.Key;
			double num6 = Math.Round(item.Sum((RebarScheduleRowItem x) => x.TotalLengthM), 2);
			int value = ((!(num6 <= 0.0)) ? Math.Max(1, (int)Math.Round(num6 / 11.7, MidpointRounding.AwayFromZero)) : 0);
			double num7 = Math.Round(RebarShapeFormatter.S8UsZuwgRj6(key), 3);
			double num8 = Math.Round(item.Sum((RebarScheduleRowItem x) => x.TotalWeightKg), 2);
			double num9 = num5 - double_4;
			double y2 = 0.5 * (num5 + num9);
			vLYscIATAor(drawingScene_0, double_1, num9, double_3, double_4, "HT_net khung");
			array2 = array;
			foreach (int num10 in array2)
			{
				drawingScene_0.Lines.Add(new SceneLine
				{
					X1 = double_1 + WWrscO1Wpok[num10] * double_5,
					Y1 = num5,
					X2 = double_1 + WWrscO1Wpok[num10] * double_5,
					Y2 = num9,
					Layer = "HT_net khung",
					Symbol = true
				});
			}
			string text = ((key > 10) ? "Thép Ø > 10mm (CB400-V)" : "Thép Ø <= 10mm (CB240-T)");
			drawingScene_0.Texts.Add(new SceneText
			{
				X = double_1 + 0.5 * (WWrscO1Wpok[0] + WWrscO1Wpok[3]) * double_5,
				Y = y2,
				Text = text,
				Height = double_6 * 0.9,
				Align = "CENTER",
				Layer = "HT_text"
			});
			drawingScene_0.Texts.Add(new SceneText
			{
				X = double_1 + 0.5 * (WWrscO1Wpok[3] + WWrscO1Wpok[5]) * double_5,
				Y = y2,
				Text = $"Ø{key}",
				Height = double_6,
				Align = "CENTER",
				Layer = "HT_text"
			});
			drawingScene_0.Texts.Add(new SceneText
			{
				X = double_1 + 0.5 * (WWrscO1Wpok[5] + WWrscO1Wpok[7]) * double_5,
				Y = y2,
				Text = $"{value}",
				Height = double_6,
				Align = "CENTER",
				Layer = "HT_text"
			});
			drawingScene_0.Texts.Add(new SceneText
			{
				X = double_1 + 0.5 * (WWrscO1Wpok[7] + WWrscO1Wpok[8]) * double_5,
				Y = y2,
				Text = num7.ToString("F3", CultureInfo.InvariantCulture),
				Height = double_6 * 0.9,
				Align = "CENTER",
				Layer = "HT_text"
			});
			drawingScene_0.Texts.Add(new SceneText
			{
				X = double_1 + 0.5 * (WWrscO1Wpok[8] + WWrscO1Wpok[9]) * double_5,
				Y = y2,
				Text = num6.ToString("F2", CultureInfo.InvariantCulture),
				Height = double_6,
				Align = "CENTER",
				Layer = "HT_text"
			});
			drawingScene_0.Texts.Add(new SceneText
			{
				X = double_1 + 0.5 * (WWrscO1Wpok[9] + WWrscO1Wpok[10]) * double_5,
				Y = y2,
				Text = num8.ToString("F2", CultureInfo.InvariantCulture),
				Height = double_6,
				Align = "CENTER",
				Layer = "HT_text"
			});
			num5 = num9;
		}
		return mZBsc2TbTfF(drawingScene_0, double_1, num5, double_3, double_4, double_5, double_6, string_0, double_7, double_8);
	}

	private static double mZBsc2TbTfF(DrawingScene drawingScene_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, string string_0, double double_7, double double_8)
	{
		double num = double_2 - double_4;
		vLYscIATAor(drawingScene_0, double_1, num, double_3, double_4, "HT_net khung");
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = double_1 + WWrscO1Wpok[8] * double_5,
			Y1 = double_2,
			X2 = double_1 + WWrscO1Wpok[8] * double_5,
			Y2 = num,
			Layer = "HT_net khung",
			Symbol = true
		});
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = double_1 + WWrscO1Wpok[9] * double_5,
			Y1 = double_2,
			X2 = double_1 + WWrscO1Wpok[9] * double_5,
			Y2 = num,
			Layer = "HT_net khung",
			Symbol = true
		});
		double y = 0.5 * (double_2 + num);
		string text = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0 : "TỔNG CỘNG KHỐI LƯỢNG THÉP");
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_1 + 0.5 * WWrscO1Wpok[8] * double_5,
			Y = y,
			Text = text,
			Height = double_6,
			Align = "CENTER",
			Layer = "HT_text"
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_1 + 0.5 * (WWrscO1Wpok[8] + WWrscO1Wpok[9]) * double_5,
			Y = y,
			Text = double_7.ToString("F2", CultureInfo.InvariantCulture),
			Height = double_6,
			Align = "CENTER",
			Layer = "HT_text"
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_1 + 0.5 * (WWrscO1Wpok[9] + WWrscO1Wpok[10]) * double_5,
			Y = y,
			Text = double_8.ToString("F2", CultureInfo.InvariantCulture),
			Height = double_6,
			Align = "CENTER",
			Layer = "HT_text"
		});
		return num;
	}

	private static void lfwscfjPYk6(DrawingScene drawingScene_0, List<RebarScheduleRowItem> list_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		double num = double_2 - double_4;
		vLYscIATAor(drawingScene_0, double_1, num, double_3, double_4, "HT_net khung");
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_1 + 0.5 * double_3,
			Y = 0.5 * (double_2 + num),
			Text = "BẢNG TỔNG HỢP THEO NHÓM ĐƯỜNG KÍNH (DỰ TOÁN)",
			Height = double_6 * 1.02,
			Align = "CENTER",
			Layer = "HT_text"
		});
		Tuple<string, List<RebarScheduleRowItem>>[] array = new Tuple<string, List<RebarScheduleRowItem>>[3]
		{
			Tuple.Create("Thép Ø <= 10 mm", list_0.Where((RebarScheduleRowItem r) => r.DiaMm > 0 && r.DiaMm <= 10).ToList()),
			Tuple.Create("Thép 10 < Ø <= 18 mm", list_0.Where((RebarScheduleRowItem r) => r.DiaMm > 10 && r.DiaMm <= 18).ToList()),
			Tuple.Create("Thép Ø > 18 mm", list_0.Where((RebarScheduleRowItem r) => r.DiaMm > 18).ToList())
		};
		double num2 = num;
		Tuple<string, List<RebarScheduleRowItem>>[] array2 = array;
		foreach (Tuple<string, List<RebarScheduleRowItem>> tuple in array2)
		{
			double num4 = Math.Round(tuple.Item2.Sum((RebarScheduleRowItem x) => x.TotalLengthM), 2);
			double num5 = Math.Round(tuple.Item2.Sum((RebarScheduleRowItem x) => x.TotalWeightKg), 2);
			double num6 = num2 - double_4;
			double y = 0.5 * (num2 + num6);
			vLYscIATAor(drawingScene_0, double_1, num6, double_3, double_4, "HT_net khung");
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = double_1 + WWrscO1Wpok[8] * double_5,
				Y1 = num2,
				X2 = double_1 + WWrscO1Wpok[8] * double_5,
				Y2 = num6,
				Layer = "HT_net khung",
				Symbol = true
			});
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = double_1 + WWrscO1Wpok[9] * double_5,
				Y1 = num2,
				X2 = double_1 + WWrscO1Wpok[9] * double_5,
				Y2 = num6,
				Layer = "HT_net khung",
				Symbol = true
			});
			drawingScene_0.Texts.Add(new SceneText
			{
				X = double_1 + 0.5 * WWrscO1Wpok[8] * double_5,
				Y = y,
				Text = tuple.Item1,
				Height = double_6 * 0.92,
				Align = "CENTER",
				Layer = "HT_text"
			});
			drawingScene_0.Texts.Add(new SceneText
			{
				X = double_1 + 0.5 * (WWrscO1Wpok[8] + WWrscO1Wpok[9]) * double_5,
				Y = y,
				Text = num4.ToString("F2", CultureInfo.InvariantCulture),
				Height = double_6 * 0.95,
				Align = "CENTER",
				Layer = "HT_text"
			});
			drawingScene_0.Texts.Add(new SceneText
			{
				X = double_1 + 0.5 * (WWrscO1Wpok[9] + WWrscO1Wpok[10]) * double_5,
				Y = y,
				Text = num5.ToString("F2", CultureInfo.InvariantCulture),
				Height = double_6 * 0.95,
				Align = "CENTER",
				Layer = "HT_text"
			});
			num2 = num6;
		}
	}

	private static void vLYscIATAor(DrawingScene drawingScene_0, double double_1, double double_2, double double_3, double double_4, string string_0)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		drawingScene_0.Polys.Add(new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = string_0,
			Symbol = true,
			gl8sm2foyLO = new List<Point>
			{
				new Point(double_1, double_2),
				new Point(double_1 + double_3, double_2),
				new Point(double_1 + double_3, double_2 + double_4),
				new Point(double_1, double_2 + double_4)
			}
		});
	}

	private static string KGlscyCis8E(string string_0, double double_1, int int_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			if (double_1 > 0.0)
			{
				double value = ((int_0 > 1) ? (Math.Round(double_1 / (double)int_0) * (double)int_0) : Math.Round(double_1));
				return $"{value:0}";
			}
			return "";
		}
		if (string_0.IndexOf('(') >= 0 || string_0.IndexOf('R') >= 0)
		{
			return string_0.Trim();
		}
		if (!double.TryParse(string_0.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result) || !(result > 0.0))
		{
			return string_0.Trim();
		}
		double value2 = ((int_0 > 1) ? (Math.Round(result / (double)int_0) * (double)int_0) : Math.Round(result));
		return $"{value2:0}";
	}

	private static DrawingScene PnoscSex9Hk(DrawingScene drawingScene_0, string string_0, out double double_1, out double double_2, out double double_3, out double double_4)
	{
		DrawingScene drawingScene = new DrawingScene();
		if (drawingScene_0 == null || !drawingScene_0.MYQsjHH8y7v(out double_1, out double_2, out var double_5, out var double_6))
		{
			double_1 = 0.0;
			double_2 = 0.0;
			double_3 = 100.0;
			double_4 = 100.0;
			drawingScene.w3ZsjnnNtga(string_0);
			return drawingScene;
		}
		double_3 = Math.Max(100.0, double_5 - double_1);
		double_4 = Math.Max(100.0, double_6 - double_2);
		double dx = 0.0 - double_1;
		double dy = 0.0 - double_6;
		foreach (SceneLine line in drawingScene_0.Lines)
		{
			if (line != null)
			{
				drawingScene.Lines.Add(new SceneLine
				{
					X1 = line.X1 + dx,
					Y1 = line.Y1 + dy,
					X2 = line.X2 + dx,
					Y2 = line.Y2 + dy,
					Layer = line.Layer,
					fswsmQdDQEI = line.fswsmQdDQEI,
					Symbol = line.Symbol,
					PLesm6YV1ye = line.PLesm6YV1ye,
					rQasmrv4r5n = string_0
				});
			}
		}
		foreach (ScenePolyline poly in drawingScene_0.Polys)
		{
			if (poly != null)
			{
				drawingScene.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = poly.kjdsmf7ri0R,
					Fill = poly.Fill,
					Layer = poly.Layer,
					JSxsmINC5fp = poly.JSxsmINC5fp,
					Symbol = poly.Symbol,
					uVismWraRWF = poly.uVismWraRWF,
					PeIsmy7IOYS = ((poly.PeIsmy7IOYS != null) ? poly.PeIsmy7IOYS.ToList() : new List<KeyValuePair<int, double>>()),
					gl8sm2foyLO = ((poly.gl8sm2foyLO != null) ? ((IEnumerable<Point>)poly.gl8sm2foyLO).Select((Func<Point, Point>)((Point pt) =>
					{
						//IL_001c: Unknown result type (might be due to invalid IL or missing references)
						return new Point(pt.X + dx, pt.Y + dy);
					})).ToList() : new List<Point>()),
					pFcsmSeRDuS = string_0
				});
			}
		}
		foreach (SceneCircle circle in drawingScene_0.Circles)
		{
			if (circle != null)
			{
				drawingScene.Circles.Add(new SceneCircle
				{
					CX = circle.CX + dx,
					CY = circle.CY + dy,
					R = circle.R,
					Fill = circle.Fill,
					Layer = circle.Layer,
					FYQsm1I9AK3 = circle.FYQsm1I9AK3,
					Symbol = circle.Symbol,
					DcPsm7lB4LY = circle.DcPsm7lB4LY,
					I07smuxNq4k = string_0
				});
			}
		}
		foreach (SceneText text in drawingScene_0.Texts)
		{
			if (text != null)
			{
				drawingScene.Texts.Add(new SceneText
				{
					X = text.X + dx,
					Y = text.Y + dy,
					Text = text.Text,
					Height = text.Height,
					Layer = text.Layer,
					Align = text.Align,
					omusmaMeFcL = text.omusmaMeFcL,
					Underline = text.Underline,
					IbssmKhcXGS = text.IbssmKhcXGS,
					qyMsmgQTnjY = string_0
				});
			}
		}
		foreach (SceneDimension dim in drawingScene_0.Dims)
		{
			if (dim != null)
			{
				double n0AsmoeEyRh = ((!string.Equals(dim.Orientation, "V", StringComparison.OrdinalIgnoreCase)) ? (dim.N0AsmoeEyRh + dy) : (dim.N0AsmoeEyRh + dx));
				drawingScene.Dims.Add(new SceneDimension
				{
					X1 = dim.X1 + dx,
					Y1 = dim.Y1 + dy,
					X2 = dim.X2 + dx,
					Y2 = dim.Y2 + dy,
					N0AsmoeEyRh = n0AsmoeEyRh,
					Text = dim.Text,
					Orientation = dim.Orientation,
					Layer = dim.Layer,
					XYSsmklBOOc = dim.XYSsmklBOOc,
					r9osmANMYby = string_0
				});
			}
		}
		foreach (SceneLeader leader in drawingScene_0.Leaders)
		{
			if (leader != null)
			{
				drawingScene.Leaders.Add(new SceneLeader
				{
					Layer = leader.Layer,
					zvmsmpKLeg6 = leader.zvmsmpKLeg6,
					gY6smd5Z7uL = ((leader.gY6smd5Z7uL == null) ? new List<Point>() : ((IEnumerable<Point>)leader.gY6smd5Z7uL).Select((Func<Point, Point>)((Point pt) =>
					{
						//IL_001c: Unknown result type (might be due to invalid IL or missing references)
						return new Point(pt.X + dx, pt.Y + dy);
					})).ToList()),
					fIHsmtbRwfQ = string_0
				});
			}
		}
		return drawingScene;
	}

	private static ElementId ymmscWF5oCS(Document document_0, ElementId elementId_0)
	{
		if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId)
		{
			Element element = document_0.GetElement(elementId_0);
			if (element != null && element.IsValidObject)
			{
				return element.Id;
			}
		}
		Element element2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().FirstOrDefault();
		if (element2 == null)
		{
			return ElementId.InvalidElementId;
		}
		return element2.Id;
	}

	private static ViewSheet PCBsc82146C(Document document_0, string string_0)
	{
		if (document_0 == null || string.IsNullOrWhiteSpace(string_0))
		{
			return null;
		}
		try
		{
			return (document_0.GetElement(string_0) is ViewSheet { IsValidObject: not false, IsTemplate: false } viewSheet) ? viewSheet : null;
		}
		catch
		{
			return null;
		}
	}

	private static string WKEsc5961CX(Document document_0, ElementId elementId_0)
	{
		if (document_0 == null || elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return "";
		}
		try
		{
			Element element = document_0.GetElement(elementId_0);
			object obj;
			if (element == null)
			{
				obj = null;
			}
			else
			{
				obj = element.UniqueId;
				if (obj != null)
				{
					goto IL_0033;
				}
			}
			obj = "";
			goto IL_0033;
			IL_0033:
			return (string)obj;
		}
		catch
		{
			return "";
		}
	}

	static RebarSchedule2DExporter()
	{
		WWrscO1Wpok = new double[11]
		{
			0.0, 1405.292, 2405.292, 7405.292, 8405.292, 10405.292, 11405.292, 12405.292, 13405.292, 15405.292,
			17405.292
		};
	}

	internal static bool NiE4j0wiwUoaAsrLGbMC()
	{
		return ndviLBwihGSNUYy2nvoS == null;
	}
}
