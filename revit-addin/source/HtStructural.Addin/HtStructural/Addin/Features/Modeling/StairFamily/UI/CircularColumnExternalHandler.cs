using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Circular;
using HtStructural.Addin.Services.DraftingExport;
using HtStructural.Addin.Features.Rebar.Column.Circular.Services;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Foundation.MongBang;
using HtStructural.Addin.Features.Setup.Management;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public class CircularColumnExternalHandler : IExternalEventHandler
{
	private CircularColumnExternalAction MoeCXsZ7Zmx;

	private ExternalEvent qQFCXHK8w6v;

	[CompilerGenerated]
	private CircularColumnDetailingViewModel NjPCXUDySWw;

	[CompilerGenerated]
	private Window d1RCXLNQm5X;

	internal static object fnCRdMwktLsyUNi9MYn7;

	public CircularColumnDetailingViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return NjPCXUDySWw;
		}
		[CompilerGenerated]
		set
		{
			NjPCXUDySWw = value;
		}
	}

	public Window OwnerWindow
	{
		[CompilerGenerated]
		get
		{
			return d1RCXLNQm5X;
		}
		[CompilerGenerated]
		set
		{
			d1RCXLNQm5X = value;
		}
	}

	public void WOKCrKincL0(ExternalEvent externalEvent_1)
	{
		qQFCXHK8w6v = externalEvent_1;
	}

	public void Vm9CrEIT1og(CircularColumnExternalAction circularColumnExternalAction_1)
	{
		MoeCXsZ7Zmx = circularColumnExternalAction_1;
		if (qQFCXHK8w6v != null)
		{
			qQFCXHK8w6v.Raise();
		}
	}

	public string GetName()
	{
		return "HT: Bo tri thep va xuat ban ve Cot Tron";
	}

	public void Execute(UIApplication uiapplication_0)
	{
		CircularColumnExternalAction moeCXsZ7Zmx = MoeCXsZ7Zmx;
		MoeCXsZ7Zmx = CircularColumnExternalAction.None;
		if (moeCXsZ7Zmx == CircularColumnExternalAction.None || ViewModel == null)
		{
			return;
		}
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		if (uIDocument == null || document == null)
		{
			ViewModel.StatusText = "Chưa mở dự án Revit.";
			return;
		}
		try
		{
			switch (moeCXsZ7Zmx)
			{
			case CircularColumnExternalAction.ExportScheduleRevit:
				GOaCrdWOyrV(document, uIDocument);
				break;
			case CircularColumnExternalAction.PickColumns:
				sj8Cr42ZRU7(uIDocument, document);
				break;
			case CircularColumnExternalAction.CreateRebar3D:
				ViewModel.uXEHQ1m6cxo(document, uIDocument);
				break;
			case CircularColumnExternalAction.ExportRevitSheet:
				y8LCrYTd2A2(document, uIDocument, bool_0: true);
				break;
			case CircularColumnExternalAction.ScanViewColumns:
				E7ECrojcBeT(uIDocument, document);
				break;
			case CircularColumnExternalAction.RefreshDocAssets:
				LT3CrtnoDRk(document);
				break;
			case CircularColumnExternalAction.PickIntersectingBeams:
				cTLCrAoFcZf(uIDocument, document);
				break;
			case CircularColumnExternalAction.SelectGroupInRevit:
				NugCrFox1eW(uIDocument);
				break;
			case CircularColumnExternalAction.Scan3DRebarSchedule:
				rqfCrpRYo3m(document);
				break;
			case CircularColumnExternalAction.ExportRevitDrafting:
				y8LCrYTd2A2(document, uIDocument, bool_0: false);
				break;
			}
		}
		catch (Exception ex)
		{
			try
			{
				LogHelper.Log("[CircularColumnExternalHandler] Loi: " + ex);
			}
			catch
			{
			}
			ViewModel.StatusText = "Lỗi Revit API: " + ex.Message;
			Y4kCXVR8siZ();
		}
	}

	private void sj8Cr42ZRU7(UIDocument uidocument_0, Document document_0)
	{
		IList<Reference> list = null;
		string text = "";
		try
		{
			if (OwnerWindow != null)
			{
				OwnerWindow.Hide();
			}
			SelectionPromptBanner.Show("QUÉT CHỌN CỘT TRÒN", "Quét chọn các Cột Tròn cần bố trí thép trên mô hình Revit rồi nhấn Finish", "Nhấn ESC để hủy");
			uidocument_0.RefreshActiveView();
			list = uidocument_0.Selection.PickObjects(ObjectType.Element, new ManagementStructuralColumnSelectionFilter(), "Quét chọn Cột Tròn kết cấu");
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			text = "Đã hủy chọn cột từ Revit.";
		}
		catch (Exception ex2)
		{
			text = "Lỗi chọn cột: " + ex2.Message;
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			Y4kCXVR8siZ();
		}
		if (list != null && list.Count > 0)
		{
			List<Element> list2 = (from r in list
				select document_0.GetElement(r) into e
				where e?.IsValidObject ?? false
				select e).ToList();
			if (list2.Count > 0)
			{
				ViewModel.LIVHQwLgtcy(list2);
				return;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			ViewModel.StatusText = text;
		}
	}

	private void E7ECrojcBeT(UIDocument uidocument_0, Document document_0)
	{
		if (document_0.ActiveView != null)
		{
			List<Element> list = (from e in new FilteredElementCollector(document_0, document_0.ActiveView.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements()
				where e?.IsValidObject ?? false
				select e).ToList();
			List<Element> list2 = list.Where((Element c) => dYICrkuZZkB(document_0, c)).ToList();
			List<Element> list3 = ((list2.Count > 0) ? list2 : list);
			if (list3.Count != 0)
			{
				ViewModel.LIVHQwLgtcy(list3);
			}
			else
			{
				ViewModel.StatusText = "Không tìm thấy cột nào trong View hiện hành.";
			}
		}
		else
		{
			ViewModel.StatusText = "Không có View hiện hành để quét cột.";
		}
	}

	private static bool dYICrkuZZkB(Document document_0, Element element_0)
	{
		try
		{
			if (!(document_0.GetElement(element_0.GetTypeId()) is FamilySymbol familySymbol))
			{
				return false;
			}
			string text = (familySymbol.FamilyName + " " + familySymbol.Name).ToLowerInvariant();
			if (!text.Contains("tron") && !text.Contains("tròn") && !text.Contains("round") && !text.Contains("circ"))
			{
				bool num = familySymbol.LookupParameter("Diameter") != null || familySymbol.LookupParameter("Đường kính") != null || familySymbol.LookupParameter("D") != null;
				bool flag = familySymbol.LookupParameter("b") != null && familySymbol.LookupParameter("h") != null;
				return num && !flag;
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	private void cTLCrAoFcZf(UIDocument uidocument_0, Document document_0)
	{
		IList<Reference> list = null;
		string text = "";
		try
		{
			if (OwnerWindow != null)
			{
				OwnerWindow.Hide();
			}
			SelectionPromptBanner.Show("CHỌN DẦM GIAO CỘT", "Quét chọn các Dầm giao với đỉnh từng tầng cột rồi nhấn Finish", "Nhấn ESC để hủy");
			uidocument_0.RefreshActiveView();
			list = uidocument_0.Selection.PickObjects(ObjectType.Element, new CircularColumnDetailingViewModel.niXAQoZm3EaHMq71necW(BuiltInCategory.OST_StructuralFraming), "Quét chọn các dầm giao với cột");
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			text = "Đã hủy chọn dầm giao.";
		}
		catch (Exception ex2)
		{
			text = "Lỗi chọn dầm: " + ex2.Message;
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			Y4kCXVR8siZ();
		}
		if (list == null || list.Count <= 0)
		{
			if (!string.IsNullOrEmpty(text))
			{
				ViewModel.StatusText = text;
			}
			return;
		}
		List<Element> ilist_ = (from r in list
			select document_0.GetElement(r) into e
			where e?.IsValidObject ?? false
			select e).ToList();
		ViewModel.XhDHQ7KdrU2(ilist_);
	}

	private void NugCrFox1eW(UIDocument uidocument_0)
	{
		List<ElementId> list = ViewModel.xfWH6J9FKWO();
		if (list.Count == 0)
		{
			ViewModel.StatusText = "Nhóm cột chưa có ElementId hợp lệ trong Revit.";
			return;
		}
		uidocument_0.Selection.SetElementIds(list);
		try
		{
			uidocument_0.ShowElements(list.First());
		}
		catch
		{
		}
		ViewModel.StatusText = $"Đã chọn {list.Count} cấu kiện cột của nhóm {ViewModel.Model?.HostMark} trên mô hình Revit.";
	}

	private void y8LCrYTd2A2(Document document_0, UIDocument uidocument_0, bool bool_0)
	{
		List<CircularColumnDrawingPage> list = ViewModel.xdoH6RV7gjF();
		TitleBlockOption selectedTitleBlock;
		CircularColumnSheetOptions circularColumnSheetOptions2;
		object obj;
		if (list.Count != 0)
		{
			selectedTitleBlock = ViewModel.SelectedTitleBlock;
			circularColumnSheetOptions2 = new CircularColumnSheetOptions
			{
				CreateSheet = bool_0
			};
			if (selectedTitleBlock != null)
			{
				obj = selectedTitleBlock.TitleBlockSymbolId;
				if (obj != null)
				{
					goto IL_0045;
				}
			}
			else
			{
				obj = null;
			}
			obj = ElementId.InvalidElementId;
			goto IL_0045;
		}
		ViewModel.StatusText = "Không có dữ liệu bản vẽ 2D để xuất sang Revit.";
		return;
		IL_0045:
		circularColumnSheetOptions2.TitleBlockSymbolId = (ElementId)obj;
		circularColumnSheetOptions2.PreferSheetId = ((selectedTitleBlock != null && selectedTitleBlock.IsExistingSheet) ? selectedTitleBlock.TargetSheetId : ElementId.InvalidElementId);
		MongBangViewTemplateOption selectedDraftingViewTemplate = ViewModel.SelectedDraftingViewTemplate;
		object obj2;
		if (selectedDraftingViewTemplate != null)
		{
			obj2 = selectedDraftingViewTemplate.TemplateId;
			if (obj2 != null)
			{
				goto IL_0080;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = ElementId.InvalidElementId;
		goto IL_0080;
		IL_0080:
		circularColumnSheetOptions2.ViewTemplateId = (ElementId)obj2;
		circularColumnSheetOptions2.SheetNumberPrefix = ((!string.IsNullOrWhiteSpace(ViewModel.SheetNumberPrefix)) ? ViewModel.SheetNumberPrefix : "KC-CT-");
		circularColumnSheetOptions2.OpenCreatedView = true;
		circularColumnSheetOptions2.ConfigFolderPath = ViewModel.ConfigFolderPath ?? "";
		CircularColumnSheetOptions gcMpqGC0IFLanXKyH3pJ_ = circularColumnSheetOptions2;
		List<DraftingSheetResult> list2 = CircularColumnDrawingService.KXuC0aPuXwl(document_0, uidocument_0, list, gcMpqGC0IFLanXKyH3pJ_);
		ViewModel.g2pH6DgSOvF();
		ViewModel.K2jH6XTJLyi();
		ViewModel.StatusText = ((!bool_0) ? $"Đã xuất {list2.Count} Drafting View cột tròn sang Revit." : $"Đã xuất {list2.Count} bản vẽ & dàn Sheet thành công.");
	}

	private void GOaCrdWOyrV(Document document_0, UIDocument uidocument_0)
	{
		ScheduleExportRequest pendingScheduleExportRequest = ViewModel.PendingScheduleExportRequest;
		ShopDrawingContext shopDrawingContext;
		object obj;
		if (pendingScheduleExportRequest != null)
		{
			ShopDomainSyncState syncState = ShopDomainSyncService.yZXsNGAEnrb(ViewModel.ConfigFolderPath ?? "", document_0, "COLUMN_CIRCULAR");
			TitleBlockOption selectedTitleBlock = ViewModel.SelectedTitleBlock;
			ElementId elementId = ((selectedTitleBlock != null && selectedTitleBlock.TitleBlockSymbolId != null && selectedTitleBlock.TitleBlockSymbolId != ElementId.InvalidElementId) ? selectedTitleBlock.TitleBlockSymbolId : ElementId.InvalidElementId);
			if (!pendingScheduleExportRequest.PlaceOnSheet || !(elementId == ElementId.InvalidElementId))
			{
				CircularColumnGroupModel model = ViewModel.Model;
				double frameScale = Math.Max(15.0, (model != null && model.McdScale > 1.0) ? ViewModel.Model.McdScale : 25.0);
				shopDrawingContext = new ShopDrawingContext
				{
					Doc = document_0,
					UiDoc = uidocument_0,
					Domain = "COLUMN_CIRCULAR",
					ConfigFolderPath = (ViewModel.ConfigFolderPath ?? ""),
					SyncState = syncState,
					FrameScale = frameScale,
					PaperInnerWidthMm = ((selectedTitleBlock == null) ? 390.0 : Math.Max(200.0, selectedTitleBlock.OuterWidthMm - selectedTitleBlock.PadLeftMm - selectedTitleBlock.PadRightMm)),
					PaperInnerHeightMm = ((selectedTitleBlock == null) ? 277.0 : Math.Max(150.0, selectedTitleBlock.OuterHeightMm - selectedTitleBlock.PadBottomMm - selectedTitleBlock.PadTopMm)),
					PaperPadLeftMm = (selectedTitleBlock?.PadLeftMm ?? 20.0),
					PaperPadBottomMm = (selectedTitleBlock?.PadBottomMm ?? 10.0),
					TitleBlockSymbolId = (pendingScheduleExportRequest.PlaceOnSheet ? elementId : ElementId.InvalidElementId)
				};
				MongBangViewTemplateOption selectedDraftingViewTemplate = ViewModel.SelectedDraftingViewTemplate;
				if (selectedDraftingViewTemplate != null)
				{
					obj = selectedDraftingViewTemplate.TemplateId;
					if (obj != null)
					{
						goto IL_0182;
					}
				}
				else
				{
					obj = null;
				}
				obj = ElementId.InvalidElementId;
				goto IL_0182;
			}
			ViewModel.StatusText = "Vui lòng chọn 1 Khung tên Revit hợp lệ trước khi xuất bảng thống kê lên Sheet.";
			return;
		}
		ViewModel.StatusText = "Chưa có yêu cầu xuất thống kê thép cột tròn.";
		return;
		IL_0182:
		shopDrawingContext.ViewTemplateId = (ElementId)obj;
		shopDrawingContext.ResolveComponentMark = (string cn) => ShopDrawingNamingHelper.WOFsN9rLANE(cn, "C1");
		shopDrawingContext.ResolveComponentKey = (string string_0) =>
		{
			CircularColumnGroupModel circularColumnGroupModel = ViewModel.ColumnModels?.FirstOrDefault((CircularColumnGroupModel x) => x != null && string.Equals(ShopDrawingNamingHelper.WOFsN9rLANE(x.HostMark, "C1"), ShopDrawingNamingHelper.WOFsN9rLANE(string_0, "C1"), StringComparison.OrdinalIgnoreCase));
			return (circularColumnGroupModel == null || string.IsNullOrWhiteSpace(circularColumnGroupModel.MasterGroupKey)) ? ShopDrawingNamingHelper.WOFsN9rLANE(string_0, "C1") : circularColumnGroupModel.MasterGroupKey.Trim();
		};
		shopDrawingContext.OpenResultView = true;
		DraftingExportResult draftingExportResult = RebarSchedule2DExporter.YuXscb2eEVu(shopDrawingContext, pendingScheduleExportRequest);
		ViewModel.StatusText = ((draftingExportResult.ReportLines.Count <= 0) ? (draftingExportResult.Warnings.FirstOrDefault() ?? "Không xuất được bảng thống kê 2D nào.") : $"Đã xuất/cập nhật {draftingExportResult.ReportLines.Count} bảng thống kê 2D cột tròn ({draftingExportResult.TotalElements} đối tượng).");
	}

	private void rqfCrpRYo3m(Document document_0)
	{
		if (ViewModel.Model != null)
		{
			List<CircularColumnBbsItem> list_ = CircularColumnDrawingService.AEsC0kI6a8T(document_0, ViewModel.Model);
			ViewModel.rP2H66wbvQf(list_);
		}
		else
		{
			ViewModel.StatusText = "Chưa chọn nhóm cột để quét thép 3D.";
		}
	}

	private void LT3CrtnoDRk(Document document_0)
	{
		List<TitleBlockOption> list_ = PolylineBeam2DExternalHandler.s8IeTrxlEmC(document_0);
		List<MongBangViewTemplateOption> list_2 = pb5Crzc23FA(document_0);
		ViewModel.gvkH6jN0pZr(list_, list_2);
	}

	public static List<MongBangViewTemplateOption> pb5Crzc23FA(Document document_0)
	{
		List<MongBangViewTemplateOption> list = new List<MongBangViewTemplateOption>
		{
			new MongBangViewTemplateOption
			{
				TemplateId = ElementId.InvalidElementId,
				DisplayName = "<Không áp dụng>"
			}
		};
		if (document_0 == null || document_0.IsFamilyDocument)
		{
			return list;
		}
		try
		{
			foreach (View item in new FilteredElementCollector(document_0).OfClass(typeof(View)).Cast<View>().Where((View v) =>
			{
				if (v == null || !v.IsTemplate)
				{
					return false;
				}
				return v.ViewType == ViewType.DraftingView || v.ViewType == ViewType.Rendering;
			})
				.OrderBy((View v) => v.Name, StringComparer.OrdinalIgnoreCase)
				.ToList())
			{
				list.Add(new MongBangViewTemplateOption
				{
					TemplateId = item.Id,
					DisplayName = (item.Name ?? "Template")
				});
			}
		}
		catch
		{
		}
		return list;
	}

	private void Y4kCXVR8siZ()
	{
		try
		{
			if (OwnerWindow != null)
			{
				OwnerWindow.Show();
				OwnerWindow.Activate();
			}
		}
		catch
		{
		}
	}

	[CompilerGenerated]
	private string oJ5CXndMsTD(string string_0)
	{
		CircularColumnGroupModel circularColumnGroupModel = ViewModel.ColumnModels?.FirstOrDefault((CircularColumnGroupModel x) => x != null && string.Equals(ShopDrawingNamingHelper.WOFsN9rLANE(x.HostMark, "C1"), ShopDrawingNamingHelper.WOFsN9rLANE(string_0, "C1"), StringComparison.OrdinalIgnoreCase));
		if (circularColumnGroupModel == null || string.IsNullOrWhiteSpace(circularColumnGroupModel.MasterGroupKey))
		{
			return ShopDrawingNamingHelper.WOFsN9rLANE(string_0, "C1");
		}
		return circularColumnGroupModel.MasterGroupKey.Trim();
	}

	internal static bool LeY2Erwkzn9SEgryog7i()
	{
		return fnCRdMwktLsyUNi9MYn7 == null;
	}
}
