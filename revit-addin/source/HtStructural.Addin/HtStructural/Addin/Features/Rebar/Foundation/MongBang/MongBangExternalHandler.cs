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
using HtStructural.Addin.Services.DraftingExport;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;
using Wall = Autodesk.Revit.DB.Wall;

public class MongBangExternalHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private MongBangRevitAction cwoiVQCYqxI;

	[CompilerGenerated]
	private long VdCiV6pFUK2;

	[CompilerGenerated]
	private bool pBXiVrnEXkw;

	[CompilerGenerated]
	private bool cJJiVXQugkZ = true;

	[CompilerGenerated]
	private bool XTviV0ojQu7;

	[CompilerGenerated]
	private MongBangStripModel yALiV2uN2cl;

	[CompilerGenerated]
	private List<MongBangStripModel> QAZiVfBf5UT = new List<MongBangStripModel>();

	[CompilerGenerated]
	private List<MongBangPlanColumn> nYyiVITgaE9 = new List<MongBangPlanColumn>();

	[CompilerGenerated]
	private List<MongBangDetailSheet> DFUiVyhfZ0a = new List<MongBangDetailSheet>();

	[CompilerGenerated]
	private MongBangExportOptions xs7iVSgO1SO = new MongBangExportOptions();

	[CompilerGenerated]
	private TitleBlockOption FJyiVWSK2H0;

	[CompilerGenerated]
	private ScheduleExportRequest LeCiV8HSLaQ;

	[CompilerGenerated]
	private string P71iV5XRVSP = string.Empty;

	[CompilerGenerated]
	private Window gBpiVuqJmsS;

	[CompilerGenerated]
	private Action<List<MongBangLevelItem>, MongBangPlanData, List<TitleBlockOption>, List<MongBangViewTemplateOption>> gouiV1T0y4s;

	[CompilerGenerated]
	private Action<MongBangPlanData, string, bool> AkbiV7agXaq;

	[CompilerGenerated]
	private Action<MongBangStripModel, string> QOviVOkVfXd;

	[CompilerGenerated]
	private Action<bool, string> ef9iVqq40gS;

	[CompilerGenerated]
	private Action<bool, string> r0OiVgI8gBN;

	[CompilerGenerated]
	private Action<string> blEiVaPm2Za;

	[CompilerGenerated]
	private Action<List<MongBangStripModel>, int, string> snIiVKFN4BV;

	[CompilerGenerated]
	private Action<List<DraftingSheetResult>, string> bUriVEofSVf;

	[CompilerGenerated]
	private Action<DraftingExportResult, string> tjMiV4nraxo;

	[CompilerGenerated]
	private Action<List<TitleBlockOption>, List<MongBangViewTemplateOption>> xwRiVoIMOGw;

	private static object eP3mGRwtHYdm6TofUWUA;

	public MongBangRevitAction Action
	{
		[CompilerGenerated]
		get
		{
			return cwoiVQCYqxI;
		}
		[CompilerGenerated]
		set
		{
			cwoiVQCYqxI = value;
		}
	}

	public long TargetLevelIdValue
	{
		[CompilerGenerated]
		get
		{
			return VdCiV6pFUK2;
		}
		[CompilerGenerated]
		set
		{
			VdCiV6pFUK2 = value;
		}
	}

	public bool ActiveViewOnly
	{
		[CompilerGenerated]
		get
		{
			return pBXiVrnEXkw;
		}
		[CompilerGenerated]
		set
		{
			pBXiVrnEXkw = value;
		}
	}

	public bool AutoMergeCollinear
	{
		[CompilerGenerated]
		get
		{
			return cJJiVXQugkZ;
		}
		[CompilerGenerated]
		set
		{
			cJJiVXQugkZ = value;
		}
	}

	public bool AppendToExistingPlan
	{
		[CompilerGenerated]
		get
		{
			return XTviV0ojQu7;
		}
		[CompilerGenerated]
		set
		{
			XTviV0ojQu7 = value;
		}
	}

	public MongBangStripModel TargetStrip
	{
		[CompilerGenerated]
		get
		{
			return yALiV2uN2cl;
		}
		[CompilerGenerated]
		set
		{
			yALiV2uN2cl = value;
		}
	}

	public List<MongBangStripModel> BatchStrips
	{
		[CompilerGenerated]
		get
		{
			return QAZiVfBf5UT;
		}
		[CompilerGenerated]
		set
		{
			QAZiVfBf5UT = value;
		}
	}

	public List<MongBangPlanColumn> CachedPlanColumns
	{
		[CompilerGenerated]
		get
		{
			return nYyiVITgaE9;
		}
		[CompilerGenerated]
		set
		{
			nYyiVITgaE9 = value;
		}
	}

	public List<MongBangDetailSheet> ExportPages
	{
		[CompilerGenerated]
		get
		{
			return DFUiVyhfZ0a;
		}
		[CompilerGenerated]
		set
		{
			DFUiVyhfZ0a = value;
		}
	}

	public MongBangExportOptions ExportOptions
	{
		[CompilerGenerated]
		get
		{
			return xs7iVSgO1SO;
		}
		[CompilerGenerated]
		set
		{
			xs7iVSgO1SO = value;
		}
	}

	public TitleBlockOption SelectedScheduleTitleBlock
	{
		[CompilerGenerated]
		get
		{
			return FJyiVWSK2H0;
		}
		[CompilerGenerated]
		set
		{
			FJyiVWSK2H0 = value;
		}
	}

	public ScheduleExportRequest ScheduleExportRequest
	{
		[CompilerGenerated]
		get
		{
			return LeCiV8HSLaQ;
		}
		[CompilerGenerated]
		set
		{
			LeCiV8HSLaQ = value;
		}
	}

	public string ConfigFolderPath
	{
		[CompilerGenerated]
		get
		{
			return P71iV5XRVSP;
		}
		[CompilerGenerated]
		set
		{
			P71iV5XRVSP = value;
		}
	}

	public Window ParentWindow
	{
		[CompilerGenerated]
		get
		{
			return gBpiVuqJmsS;
		}
		[CompilerGenerated]
		set
		{
			gBpiVuqJmsS = value;
		}
	}

	public Action<List<MongBangLevelItem>, MongBangPlanData, List<TitleBlockOption>, List<MongBangViewTemplateOption>> PlanScanned
	{
		[CompilerGenerated]
		get
		{
			return gouiV1T0y4s;
		}
		[CompilerGenerated]
		set
		{
			gouiV1T0y4s = value;
		}
	}

	public Action<MongBangPlanData, string, bool> PlanElementsPicked
	{
		[CompilerGenerated]
		get
		{
			return AkbiV7agXaq;
		}
		[CompilerGenerated]
		set
		{
			AkbiV7agXaq = value;
		}
	}

	public Action<MongBangStripModel, string> FoundationPicked
	{
		[CompilerGenerated]
		get
		{
			return QOviVOkVfXd;
		}
		[CompilerGenerated]
		set
		{
			QOviVOkVfXd = value;
		}
	}

	public Action<bool, string> ColumnsPicked
	{
		[CompilerGenerated]
		get
		{
			return ef9iVqq40gS;
		}
		[CompilerGenerated]
		set
		{
			ef9iVqq40gS = value;
		}
	}

	public Action<bool, string> ManualAxisPicked
	{
		[CompilerGenerated]
		get
		{
			return r0OiVgI8gBN;
		}
		[CompilerGenerated]
		set
		{
			r0OiVgI8gBN = value;
		}
	}

	public Action<string> StatusUpdated
	{
		[CompilerGenerated]
		get
		{
			return blEiVaPm2Za;
		}
		[CompilerGenerated]
		set
		{
			blEiVaPm2Za = value;
		}
	}

	public Action<List<MongBangStripModel>, int, string> Rebar3DCompleted
	{
		[CompilerGenerated]
		get
		{
			return snIiVKFN4BV;
		}
		[CompilerGenerated]
		set
		{
			snIiVKFN4BV = value;
		}
	}

	public Action<List<DraftingSheetResult>, string> RevitDraftingCompleted
	{
		[CompilerGenerated]
		get
		{
			return bUriVEofSVf;
		}
		[CompilerGenerated]
		set
		{
			bUriVEofSVf = value;
		}
	}

	public Action<DraftingExportResult, string> RevitScheduleCompleted
	{
		[CompilerGenerated]
		get
		{
			return tjMiV4nraxo;
		}
		[CompilerGenerated]
		set
		{
			tjMiV4nraxo = value;
		}
	}

	public Action<List<TitleBlockOption>, List<MongBangViewTemplateOption>> DocAssetsRefreshed
	{
		[CompilerGenerated]
		get
		{
			return xwRiVoIMOGw;
		}
		[CompilerGenerated]
		set
		{
			xwRiVoIMOGw = value;
		}
	}

	public string GetName()
	{
		return "HT: Bo tri thep va xuat ban ve Mong Bang";
	}

	public void Execute(UIApplication uiapplication_0)
	{
		MongBangRevitAction action = Action;
		Action = MongBangRevitAction.None;
		try
		{
			switch (action)
			{
			case MongBangRevitAction.ExportRevitSchedule:
				Uy7iVbpg8XJ(uiapplication_0);
				break;
			case MongBangRevitAction.PickManualAxis:
				qAZiV3UykSQ(uiapplication_0);
				break;
			case MongBangRevitAction.RefreshDocAssets:
				SdtiVNAIyiV(uiapplication_0);
				break;
			case MongBangRevitAction.ScanPlan:
				blWiVmTtiyv(uiapplication_0);
				break;
			case MongBangRevitAction.PickColumns:
				shHiVT7judi(uiapplication_0);
				break;
			case MongBangRevitAction.PickFoundation:
				A0wiVcXC4Y8(uiapplication_0);
				break;
			case MongBangRevitAction.HighlightStripInRevit:
				SLmiVZc3vG5(uiapplication_0);
				break;
			case MongBangRevitAction.GenerateRebar3D:
				yY1iVPMJOpY(uiapplication_0);
				break;
			case MongBangRevitAction.PickPlanElements:
				zfyiVjHjhJC(uiapplication_0);
				break;
			case MongBangRevitAction.ExportRevitDrafting:
				oDyiVDPcT9U(uiapplication_0);
				break;
			}
		}
		catch (Exception ex)
		{
			try
			{
				LogHelper.Log("Loi MongBangExternalHandler: " + ex);
			}
			catch
			{
			}
			try
			{
				StatusUpdated?.Invoke("Lỗi thực thi Revit API: " + ex.Message);
			}
			catch
			{
			}
		}
	}

	public static List<MongBangViewTemplateOption> eIfiVxkiBUG(Document document_0)
	{
		List<MongBangViewTemplateOption> list = new List<MongBangViewTemplateOption>();
		MongBangViewTemplateOption item = new MongBangViewTemplateOption
		{
			TemplateId = ElementId.InvalidElementId,
			DisplayName = "<Không áp dụng>"
		};
		list.Add(item);
		if (document_0 == null || document_0.IsFamilyDocument)
		{
			return list;
		}
		try
		{
			foreach (View item2 in new FilteredElementCollector(document_0).OfClass(typeof(View)).Cast<View>().Where((View v) =>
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
					TemplateId = item2.Id,
					DisplayName = (item2.Name ?? "Template")
				});
			}
		}
		catch (Exception ex)
		{
			try
			{
				LogHelper.Log("Loi CollectDraftingViewTemplates: " + ex.Message);
			}
			catch
			{
			}
		}
		return list;
	}

	private void blWiVmTtiyv(UIApplication uiapplication_0)
	{
		Document document = uiapplication_0?.ActiveUIDocument?.Document;
		if (document != null)
		{
			List<MongBangLevelItem> arg = MongBangRevitHelper.anWiHHIuoru(document);
			MongBangPlanData arg2 = MongBangRevitHelper.S8piH9YnYSC(document, TargetLevelIdValue, ActiveViewOnly, AutoMergeCollinear);
			List<TitleBlockOption> arg3 = PolylineBeam2DExternalHandler.s8IeTrxlEmC(document);
			List<MongBangViewTemplateOption> arg4 = eIfiVxkiBUG(document);
			PlanScanned?.Invoke(arg, arg2, arg3, arg4);
		}
		else
		{
			StatusUpdated?.Invoke("Chưa mở dự án Revit.");
		}
	}

	private void zfyiVjHjhJC(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		if (uIDocument == null || document == null)
		{
			StatusUpdated?.Invoke("Chưa mở dự án Revit.");
			return;
		}
		bool appendToExistingPlan = AppendToExistingPlan;
		IList<Reference> list = null;
		string text = string.Empty;
		try
		{
			if (ParentWindow != null)
			{
				ParentWindow.Hide();
			}
			SelectionPromptBanner.Show("QUÉT MẶT BẰNG MÓNG BĂNG", "Quét cửa sổ chọn Móng Băng và Cột/Vách gối đỡ trên mặt bằng Revit rồi nhấn Finish", "Nhấn ESC để hủy");
			uIDocument.RefreshActiveView();
			list = uIDocument.Selection.PickObjects(ObjectType.Element, new MongBangElementSelectionFilter(document), "Quét chọn Móng Băng và Cột/Vách gối đỡ");
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			text = "Đã hủy quét chọn mặt bằng từ Revit.";
		}
		catch (Exception ex2)
		{
			text = "Lỗi quét chọn mặt bằng: " + ex2.Message;
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			tcKiVvDJB5L();
		}
		if (list == null || list.Count == 0)
		{
			StatusUpdated?.Invoke((!string.IsNullOrEmpty(text)) ? text : "Không có đối tượng nào được chọn.");
			return;
		}
		List<ElementId> list2 = new List<ElementId>(list.Count);
		HashSet<long> hashSet = new HashSet<long>();
		foreach (Reference item in list)
		{
			if (item != null && !(item.ElementId == null) && !(item.ElementId == ElementId.InvalidElementId) && hashSet.Add(item.ElementId.HRlnAakAwKx()))
			{
				list2.Add(item.ElementId);
			}
		}
		if (list2.Count != 0)
		{
			MongBangPlanData mongBangPlanData2 = MongBangRevitHelper.NHSiHMZlOgG(document, list2, AutoMergeCollinear);
			int valueOrDefault = (mongBangPlanData2?.Strips?.Count).GetValueOrDefault();
			int valueOrDefault2 = (mongBangPlanData2?.Columns?.Count).GetValueOrDefault();
			int valueOrDefault3 = (mongBangPlanData2?.Grids?.Count).GetValueOrDefault();
			string value = ((!appendToExistingPlan) ? "Đã quét" : "Đã quét bổ sung");
			string arg = $"{value} {list2.Count} đối tượng -> {valueOrDefault} tuyến móng | {valueOrDefault2} cột/vách | {valueOrDefault3} trục lưới.";
			PlanElementsPicked?.Invoke(mongBangPlanData2, arg, appendToExistingPlan);
		}
		else
		{
			StatusUpdated?.Invoke("Không có cấu kiện hợp lệ nào được chọn.");
		}
	}

	private void SdtiVNAIyiV(UIApplication uiapplication_0)
	{
		Document document = uiapplication_0?.ActiveUIDocument?.Document;
		if (document != null)
		{
			List<TitleBlockOption> arg = PolylineBeam2DExternalHandler.s8IeTrxlEmC(document);
			List<MongBangViewTemplateOption> arg2 = eIfiVxkiBUG(document);
			DocAssetsRefreshed?.Invoke(arg, arg2);
		}
	}

	private void A0wiVcXC4Y8(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		if (uIDocument == null || document == null)
		{
			FoundationPicked?.Invoke(null, "Chưa mở dự án Revit.");
			return;
		}
		Element element = null;
		string text = string.Empty;
		try
		{
			if (ParentWindow != null)
			{
				ParentWindow.Hide();
			}
			SelectionPromptBanner.Show("CHỌN MÓNG BĂNG TỪ REVIT", "Pick chọn dầm móng băng (Structural Foundation / Structural Framing) trong mô hình", "Nhấn ESC để hủy");
			uIDocument.RefreshActiveView();
			Reference reference = uIDocument.Selection.PickObject(ObjectType.Element, new MongBangFoundationSelectionFilter(), "Chọn cấu kiện Móng Băng trong Revit");
			if (reference != null)
			{
				element = document.GetElement(reference);
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			text = "Đã hủy chọn móng băng từ Revit.";
		}
		catch (Exception ex2)
		{
			text = "Lỗi chọn móng băng: " + ex2.Message;
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			tcKiVvDJB5L();
		}
		if (element != null)
		{
			MongBangStripModel mongBangStripModel = MongBangRevitHelper.dtMiHT9KBSV(document, element, CachedPlanColumns);
			if (mongBangStripModel != null)
			{
				FoundationPicked?.Invoke(mongBangStripModel, "Đã nạp tuyến móng '" + mongBangStripModel.StripMark + "' từ Revit.");
			}
			else
			{
				FoundationPicked?.Invoke(null, "Không đọc được hình học hợp lệ từ đối tượng '" + element.Name + "'.");
			}
		}
		else
		{
			if (string.IsNullOrEmpty(text))
			{
				text = "Không có cấu kiện nào được chọn.";
			}
			FoundationPicked?.Invoke(null, text);
		}
	}

	private void shHiVT7judi(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		MongBangStripModel targetStrip = TargetStrip;
		if (uIDocument == null || document == null || targetStrip == null)
		{
			ColumnsPicked?.Invoke(arg1: false, "Chưa chọn tuyến móng băng.");
			return;
		}
		IList<Reference> list = null;
		string arg = string.Empty;
		try
		{
			if (ParentWindow != null)
			{
				ParentWindow.Hide();
			}
			SelectionPromptBanner.Show("PICK CỘT / VÁCH GỐI ĐỠ", "Chọn các cột hoặc vách gối lên tuyến " + targetStrip.StripMark, "Nhấn Finish trên thanh Options (hoặc ESC để hủy)");
			uIDocument.RefreshActiveView();
			list = uIDocument.Selection.PickObjects(ObjectType.Element, new MongBangSupportSelectionFilter(), "Chọn các cột/vách gối đỡ cho " + targetStrip.StripMark);
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			arg = "Đã hủy chọn cột gối đỡ.";
		}
		catch (Exception ex2)
		{
			arg = "Lỗi chọn cột gối đỡ: " + ex2.Message;
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			tcKiVvDJB5L();
		}
		if (list != null)
		{
			if (!A4uiVBCiiGD(document, targetStrip, out var xyz_, out var xyz_2))
			{
				ColumnsPicked?.Invoke(arg1: false, "Không xác định được trục tuyến móng băng để chiếu cột.");
				return;
			}
			List<MongBangSupport> list2 = new List<MongBangSupport>();
			HashSet<long> hashSet = new HashSet<long>();
			foreach (Reference item in list)
			{
				if (item == null)
				{
					continue;
				}
				Element element = document.GetElement(item);
				if (element != null)
				{
					long num = element.Id.HRlnAakAwKx();
					if (hashSet.Add(num))
					{
						(double, double, double, double, double) tuple = sQGiVGoqfOH(element, xyz_, xyz_2);
						string text = ((!(element is Wall)) ? "Column" : "Wall");
						list2.Add(new MongBangSupport
						{
							ElementIdValue = num,
							ElementName = (element.Name ?? text),
							SupportKind = text,
							IsActive = true,
							ReferenceObject = element,
							Station = Math.Round(UnitUtils.ConvertFromInternalUnits(tuple.Item1, UnitTypeId.Millimeters)),
							Width = Math.Max(100.0, Math.Round(UnitUtils.ConvertFromInternalUnits(tuple.Item2, UnitTypeId.Millimeters))),
							Depth = Math.Round(UnitUtils.ConvertFromInternalUnits(tuple.Item3, UnitTypeId.Millimeters)),
							WorldX = Math.Round(UnitUtils.ConvertFromInternalUnits(tuple.Item4, UnitTypeId.Millimeters), 1),
							WorldY = Math.Round(UnitUtils.ConvertFromInternalUnits(tuple.Item5, UnitTypeId.Millimeters), 1)
						});
					}
				}
			}
			targetStrip.Supports.Clear();
			foreach (MongBangSupport item2 in list2.OrderBy((MongBangSupport s) => s.Station))
			{
				targetStrip.Supports.Add(item2);
			}
			MongBangRevitHelper.ok9iHPr4isC(targetStrip);
			ColumnsPicked?.Invoke(arg1: true, $"Đã cập nhật {targetStrip.Supports.Count} gối đỡ cho tuyến {targetStrip.StripMark}.");
		}
		else
		{
			ColumnsPicked?.Invoke(arg1: false, arg);
		}
	}

	private void qAZiV3UykSQ(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		MongBangStripModel targetStrip = TargetStrip;
		if (uIDocument == null || document == null || targetStrip == null)
		{
			ManualAxisPicked?.Invoke(arg1: false, "Chưa chọn tuyến móng băng.");
			return;
		}
		XYZ xYZ = null;
		XYZ xYZ2 = null;
		string arg = string.Empty;
		try
		{
			if (ParentWindow != null)
			{
				ParentWindow.Hide();
			}
			SelectionPromptBanner.Show("PICK TRỤC MÓNG BĂNG (2 ĐIỂM)", "Pick điểm đầu và điểm cuối dọc theo tim tuyến " + targetStrip.StripMark, "Nhấn ESC để hủy");
			uIDocument.RefreshActiveView();
			xYZ = uIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Intersections, "Chọn điểm đầu trục tuyến " + targetStrip.StripMark);
			xYZ2 = uIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Intersections, "Chọn điểm cuối trục tuyến " + targetStrip.StripMark);
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			arg = "Đã hủy chọn trục thủ công.";
		}
		catch (Exception ex2)
		{
			arg = "Không thể pick điểm trục trên View hiện tại (cần View mặt bằng hoặc có WorkPlane): " + ex2.Message;
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			tcKiVvDJB5L();
		}
		if (xYZ != null && xYZ2 != null)
		{
			XYZ xYZ3 = new XYZ(xYZ2.X - xYZ.X, xYZ2.Y - xYZ.Y, 0.0);
			double length = xYZ3.GetLength();
			if (!(length < 0.05))
			{
				XYZ xyz_ = xYZ3.Normalize();
				double num = (targetStrip.Length = Math.Round(UnitUtils.ConvertFromInternalUnits(length, UnitTypeId.Millimeters)));
				targetStrip.HasManualAxis = true;
				targetStrip.ManualAxisStart = xYZ;
				targetStrip.ManualAxisEnd = xYZ2;
				targetStrip.StartWorldXMm = UnitUtils.ConvertFromInternalUnits(xYZ.X, UnitTypeId.Millimeters);
				targetStrip.StartWorldYMm = UnitUtils.ConvertFromInternalUnits(xYZ.Y, UnitTypeId.Millimeters);
				targetStrip.EndWorldXMm = UnitUtils.ConvertFromInternalUnits(xYZ2.X, UnitTypeId.Millimeters);
				targetStrip.EndWorldYMm = UnitUtils.ConvertFromInternalUnits(xYZ2.Y, UnitTypeId.Millimeters);
				List<MongBangSupport> list = new List<MongBangSupport>();
				if (CachedPlanColumns == null || CachedPlanColumns.Count <= 0)
				{
					if (targetStrip.PrimaryHostId > 0L)
					{
						Element element = document.GetElement(ElementIdCompat.pgWnAK5KghJ(targetStrip.PrimaryHostId));
						if (element != null)
						{
							BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
							if (boundingBoxXYZ != null)
							{
								BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ.Min, boundingBoxXYZ.Max));
								foreach (Element item in new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_StructuralColumns).WherePasses(filter).WhereElementIsNotElementType()
									.ToElements())
								{
									(double, double, double, double, double) tuple = sQGiVGoqfOH(item, xYZ, xyz_);
									list.Add(new MongBangSupport
									{
										ElementIdValue = item.Id.HRlnAakAwKx(),
										ElementName = (item.Name ?? "Column"),
										SupportKind = "Column",
										IsActive = true,
										ReferenceObject = item,
										Station = Math.Round(Math.Max(0.0, Math.Min(num, UnitUtils.ConvertFromInternalUnits(tuple.Item1, UnitTypeId.Millimeters)))),
										Width = Math.Max(100.0, Math.Round(UnitUtils.ConvertFromInternalUnits(tuple.Item2, UnitTypeId.Millimeters))),
										Depth = Math.Round(UnitUtils.ConvertFromInternalUnits(tuple.Item3, UnitTypeId.Millimeters)),
										WorldX = Math.Round(UnitUtils.ConvertFromInternalUnits(tuple.Item4, UnitTypeId.Millimeters), 1),
										WorldY = Math.Round(UnitUtils.ConvertFromInternalUnits(tuple.Item5, UnitTypeId.Millimeters), 1)
									});
								}
							}
						}
					}
				}
				else
				{
					double num3 = (targetStrip.EndWorldXMm - targetStrip.StartWorldXMm) / Math.Max(1.0, num);
					double num4 = (targetStrip.EndWorldYMm - targetStrip.StartWorldYMm) / Math.Max(1.0, num);
					double num5 = Math.Max(450.0, targetStrip.Width * 0.65 + 250.0);
					foreach (MongBangPlanColumn cachedPlanColumn in CachedPlanColumns)
					{
						if (cachedPlanColumn != null)
						{
							double num6 = cachedPlanColumn.CenterXMm - targetStrip.StartWorldXMm;
							double num7 = cachedPlanColumn.CenterYMm - targetStrip.StartWorldYMm;
							double num8 = num6 * num3 + num7 * num4;
							if (Math.Abs((0.0 - num6) * num4 + num7 * num3) <= num5 && num8 >= -200.0 && num8 <= num + 200.0)
							{
								double a = Math.Abs(cachedPlanColumn.WidthXMm * (num3 * Math.Cos(cachedPlanColumn.RotationRad) + num4 * Math.Sin(cachedPlanColumn.RotationRad))) + Math.Abs(cachedPlanColumn.DepthYMm * ((0.0 - num3) * Math.Sin(cachedPlanColumn.RotationRad) + num4 * Math.Cos(cachedPlanColumn.RotationRad)));
								double a2 = Math.Abs(cachedPlanColumn.WidthXMm * ((0.0 - num4) * Math.Cos(cachedPlanColumn.RotationRad) + num3 * Math.Sin(cachedPlanColumn.RotationRad))) + Math.Abs(cachedPlanColumn.DepthYMm * (num4 * Math.Sin(cachedPlanColumn.RotationRad) + num3 * Math.Cos(cachedPlanColumn.RotationRad)));
								list.Add(new MongBangSupport
								{
									ElementIdValue = cachedPlanColumn.ElementIdValue,
									ElementName = cachedPlanColumn.Name,
									SupportKind = ((!cachedPlanColumn.IsWall) ? "Column" : "Wall"),
									IsActive = true,
									Station = Math.Round(Math.Max(0.0, Math.Min(num, num8))),
									Width = Math.Max(100.0, Math.Round(a)),
									Depth = Math.Round(a2),
									WorldX = cachedPlanColumn.CenterXMm,
									WorldY = cachedPlanColumn.CenterYMm
								});
							}
						}
					}
				}
				targetStrip.Supports.Clear();
				foreach (MongBangSupport item2 in list.OrderBy((MongBangSupport s) => s.Station))
				{
					targetStrip.Supports.Add(item2);
				}
				MongBangRevitHelper.ok9iHPr4isC(targetStrip);
				ManualAxisPicked?.Invoke(arg1: true, $"Đã gán trục thủ công L={num:0} mm ({targetStrip.Supports.Count} gối) cho tuyến {targetStrip.StripMark}.");
			}
			else
			{
				ManualAxisPicked?.Invoke(arg1: false, "Hai điểm vừa chọn quá gần nhau.");
			}
		}
		else
		{
			ManualAxisPicked?.Invoke(arg1: false, arg);
		}
	}

	private void SLmiVZc3vG5(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		if (uIDocument == null || document == null)
		{
			StatusUpdated?.Invoke("Chưa có tuyến móng để chọn trên Revit.");
			return;
		}
		List<MongBangStripModel> list;
		if (BatchStrips != null && BatchStrips.Count > 0)
		{
			list = BatchStrips.Where((MongBangStripModel s) => s != null).ToList();
		}
		else
		{
			list = ((TargetStrip == null) ? new List<MongBangStripModel>() : new List<MongBangStripModel> { TargetStrip });
		}
		if (list.Count != 0)
		{
			List<ElementId> list2 = new List<ElementId>();
			HashSet<long> hashSet = new HashSet<long>();
			foreach (MongBangStripModel item in list)
			{
				foreach (long item2 in item.tuqC4DusyI6())
				{
					if (item2 > 0L && hashSet.Add(item2))
					{
						ElementId elementId = ElementIdCompat.pgWnAK5KghJ(item2);
						if (document.GetElement(elementId) != null)
						{
							list2.Add(elementId);
						}
					}
				}
			}
			if (list2.Count != 0)
			{
				uIDocument.Selection.SetElementIds(list2);
				try
				{
					uIDocument.ShowElements(list2);
				}
				catch
				{
				}
				string value = ((list.Count != 1) ? $"{list.Count} tuyến ({string.Join(", ", from t in list.Take(4)
					select t.StripMark)}{((list.Count <= 4) ? "" : "...")})" : ("tuyến " + list[0].StripMark));
				StatusUpdated?.Invoke($"Đã chọn & phóng tới {value} ({list2.Count} cấu kiện) trên Revit.");
			}
			else
			{
				string text = ((list.Count == 1) ? list[0].StripMark : $"{list.Count} tuyến");
				StatusUpdated?.Invoke("Không tìm thấy cấu kiện Revit tương ứng cho " + text + ".");
			}
		}
		else
		{
			StatusUpdated?.Invoke("Chưa có tuyến móng để chọn trên Revit.");
		}
	}

	private void yY1iVPMJOpY(UIApplication uiapplication_0)
	{
		object obj;
		object obj2;
		if (uiapplication_0 == null)
		{
			obj = null;
		}
		else
		{
			obj = uiapplication_0.ActiveUIDocument;
			if (obj != null)
			{
				obj2 = ((UIDocument)obj).Document;
				goto IL_0009;
			}
		}
		obj2 = null;
		goto IL_0009;
		IL_0009:
		Document document = (Document)obj2;
		if (document != null)
		{
			List<MongBangStripModel> list = (BatchStrips ?? new List<MongBangStripModel>()).Where((MongBangStripModel s) => s != null).ToList();
			if (list.Count == 0 && TargetStrip != null)
			{
				list.Add(TargetStrip);
			}
			if (list.Count != 0)
			{
				List<MongBangStripModel> list2 = new List<MongBangStripModel>();
				int num = 0;
				int num2 = 0;
				using (TransactionGroup transactionGroup = new TransactionGroup(document, "HT: Vẽ Thép 3D Móng Băng"))
				{
					transactionGroup.Start();
					foreach (MongBangStripModel item in list)
					{
						List<MongBangStripInstance> list3 = item.EabC4JSU4Nf();
						int num3 = 0;
						for (int num4 = 0; num4 < list3.Count; num4++)
						{
							MongBangStripInstance mongBangStripInstance2 = list3[num4];
							Element element = hNEiVRSnntM(document, item, mongBangStripInstance2, num4 == 0);
							if (element == null)
							{
								continue;
							}
							bool flag = false;
							XYZ manualAxisStart = item.ManualAxisStart;
							XYZ manualAxisEnd = item.ManualAxisEnd;
							bool hasManualAxis = item.HasManualAxis;
							double num5 = mongBangStripInstance2?.StartWorldXMm ?? item.StartWorldXMm;
							double num6 = mongBangStripInstance2?.StartWorldYMm ?? item.StartWorldYMm;
							double num7 = mongBangStripInstance2?.EndWorldXMm ?? item.EndWorldXMm;
							double num8 = mongBangStripInstance2?.EndWorldYMm ?? item.EndWorldYMm;
							double num9 = num7 - num5;
							double num10 = num8 - num6;
							double num11 = Math.Sqrt(num9 * num9 + num10 * num10);
							double num12 = ((mongBangStripInstance2 != null && !(mongBangStripInstance2.Length <= 100.0)) ? mongBangStripInstance2.Length : item.Length);
							double num13 = ((num12 <= 100.0) ? num11 : num12);
							double z = 0.0;
							BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
							if (boundingBoxXYZ != null)
							{
								z = (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) * 0.5;
							}
							if (num11 <= 50.0 || !(num13 > 100.0))
							{
								if (!item.HasManualAxis && item.Length > 100.0 && A4uiVBCiiGD(document, item, out var xyz_, out var xyz_2))
								{
									double num14 = UnitUtils.ConvertToInternalUnits(item.Length, UnitTypeId.Millimeters);
									XYZ xYZ = ((boundingBoxXYZ == null) ? new XYZ(xyz_.X, xyz_.Y, z) : new XYZ(0.5 * (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X), 0.5 * (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y), z));
									XYZ xYZ2 = new XYZ(xyz_2.X, xyz_2.Y, 0.0);
									if (!(xYZ2.GetLength() >= 0.0001))
									{
										xYZ2 = XYZ.BasisX;
									}
									xYZ2 = xYZ2.Normalize();
									item.ManualAxisStart = xYZ - xYZ2 * (0.5 * num14);
									item.ManualAxisEnd = xYZ + xYZ2 * (0.5 * num14);
									item.HasManualAxis = true;
									flag = true;
								}
							}
							else
							{
								double num15 = num9 / num11;
								double num16 = num10 / num11;
								double value = num5 + num15 * num13;
								double value2 = num6 + num16 * num13;
								item.ManualAxisStart = new XYZ(UnitUtils.ConvertToInternalUnits(num5, UnitTypeId.Millimeters), UnitUtils.ConvertToInternalUnits(num6, UnitTypeId.Millimeters), z);
								item.ManualAxisEnd = new XYZ(UnitUtils.ConvertToInternalUnits(value, UnitTypeId.Millimeters), UnitUtils.ConvertToInternalUnits(value2, UnitTypeId.Millimeters), z);
								item.HasManualAxis = true;
								flag = true;
							}
							try
							{
								string name = ((list3.Count <= 1) ? ("HT: Vẽ Thép 3D " + item.StripMark) : $"HT: Vẽ Thép 3D {item.StripMark} (#{num4 + 1})");
								using (Transaction transaction = new Transaction(document, name))
								{
									transaction.Start();
									new MongBangRebarGenerator(document, element, item).rO8iVYjpm1V();
									transaction.Commit();
								}
								num3++;
								num2++;
							}
							finally
							{
								if (flag)
								{
									item.HasManualAxis = hasManualAxis;
									item.ManualAxisStart = manualAxisStart;
									item.ManualAxisEnd = manualAxisEnd;
								}
							}
						}
						if (num3 > 0)
						{
							item.Status = MongBangStripStatus.Rebar3DCreated;
							list2.Add(item);
							num++;
						}
					}
					transactionGroup.Assimilate();
				}
				string arg = ((num <= 0) ? "Không tìm thấy cấu kiện Host hợp lệ trong Revit để vẽ thép 3D." : $"Đã vẽ thép 3D cho {num}/{list.Count} loại tuyến ({num2} cấu kiện móng băng - Ctrl+Z để hoàn tác).");
				Rebar3DCompleted?.Invoke(list2, num, arg);
			}
			else
			{
				Rebar3DCompleted?.Invoke(new List<MongBangStripModel>(), 0, "Chưa có tuyến móng nào để vẽ thép 3D.");
			}
		}
		else
		{
			Rebar3DCompleted?.Invoke(new List<MongBangStripModel>(), 0, "Chưa mở dự án Revit.");
		}
	}

	private static Element hNEiVRSnntM(Document document_0, MongBangStripModel akwrFHC4PUYRcdoe76H6_1, MongBangStripInstance mongBangStripInstance_0, bool bool_3)
	{
		if (document_0 != null)
		{
			if (mongBangStripInstance_0 != null)
			{
				if (mongBangStripInstance_0.PrimaryHostId > 0L)
				{
					Element element = document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(mongBangStripInstance_0.PrimaryHostId));
					if (element != null && element.IsValidObject)
					{
						return element;
					}
				}
				if (mongBangStripInstance_0.HostElementIds != null)
				{
					foreach (long hostElementId in mongBangStripInstance_0.HostElementIds)
					{
						if (hostElementId > 0L)
						{
							Element element2 = document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(hostElementId));
							if (element2 != null && element2.IsValidObject)
							{
								return element2;
							}
						}
					}
				}
			}
			if (bool_3)
			{
				return T5yiVJ063q2(document_0, akwrFHC4PUYRcdoe76H6_1);
			}
			return null;
		}
		return null;
	}

	private static Element T5yiVJ063q2(Document document_0, MongBangStripModel akwrFHC4PUYRcdoe76H6_1)
	{
		if (document_0 == null || akwrFHC4PUYRcdoe76H6_1 == null)
		{
			return null;
		}
		if (akwrFHC4PUYRcdoe76H6_1.PrimaryHostId > 0L)
		{
			Element element = document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(akwrFHC4PUYRcdoe76H6_1.PrimaryHostId));
			if (element != null && element.IsValidObject)
			{
				return element;
			}
		}
		if (akwrFHC4PUYRcdoe76H6_1.HostElementIds != null)
		{
			foreach (long hostElementId in akwrFHC4PUYRcdoe76H6_1.HostElementIds)
			{
				if (hostElementId > 0L)
				{
					Element element2 = document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(hostElementId));
					if (element2 != null && element2.IsValidObject)
					{
						return element2;
					}
				}
			}
		}
		double num = akwrFHC4PUYRcdoe76H6_1.EndWorldXMm - akwrFHC4PUYRcdoe76H6_1.StartWorldXMm;
		double num2 = akwrFHC4PUYRcdoe76H6_1.EndWorldYMm - akwrFHC4PUYRcdoe76H6_1.StartWorldYMm;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 > 50.0)
		{
			double num4 = num / num3;
			double num5 = num2 / num3;
			double num6 = Math.Max(500.0, akwrFHC4PUYRcdoe76H6_1.Width);
			double num7 = UnitUtils.ConvertToInternalUnits(Math.Min(akwrFHC4PUYRcdoe76H6_1.StartWorldXMm, akwrFHC4PUYRcdoe76H6_1.EndWorldXMm) - num6, UnitTypeId.Millimeters);
			double num8 = UnitUtils.ConvertToInternalUnits(Math.Max(akwrFHC4PUYRcdoe76H6_1.StartWorldXMm, akwrFHC4PUYRcdoe76H6_1.EndWorldXMm) + num6, UnitTypeId.Millimeters);
			double num9 = UnitUtils.ConvertToInternalUnits(Math.Min(akwrFHC4PUYRcdoe76H6_1.StartWorldYMm, akwrFHC4PUYRcdoe76H6_1.EndWorldYMm) - num6, UnitTypeId.Millimeters);
			double num10 = UnitUtils.ConvertToInternalUnits(Math.Max(akwrFHC4PUYRcdoe76H6_1.StartWorldYMm, akwrFHC4PUYRcdoe76H6_1.EndWorldYMm) + num6, UnitTypeId.Millimeters);
			ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralFoundation,
				BuiltInCategory.OST_StructuralFraming
			});
			IList<Element> list = new FilteredElementCollector(document_0).WherePasses(filter).WhereElementIsNotElementType().ToElements();
			Element element3 = null;
			double num11 = double.MaxValue;
			foreach (Element item in list)
			{
				if (item == null || !item.IsValidObject)
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
				if (boundingBoxXYZ == null || boundingBoxXYZ.Max.X < num7 || boundingBoxXYZ.Min.X > num8 || boundingBoxXYZ.Max.Y < num9 || boundingBoxXYZ.Min.Y > num10)
				{
					continue;
				}
				double num12 = UnitUtils.ConvertFromInternalUnits(0.5 * (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X), UnitTypeId.Millimeters);
				double num13 = UnitUtils.ConvertFromInternalUnits(0.5 * (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y), UnitTypeId.Millimeters);
				double num14 = num12 - akwrFHC4PUYRcdoe76H6_1.StartWorldXMm;
				double num15 = num13 - akwrFHC4PUYRcdoe76H6_1.StartWorldYMm;
				double num16 = num14 * num4 + num15 * num5;
				double num17 = Math.Abs((0.0 - num14) * num5 + num15 * num4);
				if (num16 < 0.0 - num6 || num16 > num3 + num6 || num17 > num6)
				{
					continue;
				}
				double num18 = 0.0;
				if (item.Location is LocationCurve locationCurve && locationCurve.Curve != null)
				{
					XYZ xYZ = locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0);
					XYZ xYZ2 = new XYZ(xYZ.X, xYZ.Y, 0.0);
					if (!(xYZ2.GetLength() <= 0.0001))
					{
						xYZ2 = xYZ2.Normalize();
						double num19 = Math.Abs(xYZ2.X * num4 + xYZ2.Y * num5);
						num18 = (1.0 - num19) * 2000.0;
					}
				}
				double num20 = num17 + num18;
				if (num20 < num11)
				{
					num11 = num20;
					element3 = item;
				}
			}
			if (element3 != null)
			{
				if (akwrFHC4PUYRcdoe76H6_1.HostElementIds == null)
				{
					akwrFHC4PUYRcdoe76H6_1.HostElementIds = new List<long>();
				}
				long num21 = element3.Id.HRlnAakAwKx();
				if (num21 > 0L && !akwrFHC4PUYRcdoe76H6_1.HostElementIds.Contains(num21))
				{
					akwrFHC4PUYRcdoe76H6_1.HostElementIds.Insert(0, num21);
				}
			}
			return element3;
		}
		return null;
	}

	private void oDyiVDPcT9U(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		if (uIDocument == null || document == null)
		{
			RevitDraftingCompleted?.Invoke(new List<DraftingSheetResult>(), "Chưa mở dự án Revit.");
		}
		else if (document.IsFamilyDocument)
		{
			RevitDraftingCompleted?.Invoke(new List<DraftingSheetResult>(), "Không thể tạo Drafting View / Sheet trong môi trường Family.");
		}
		else if (ExportPages != null && ExportPages.Count != 0)
		{
			MongBangExportOptions mongBangExportOptions = ExportOptions ?? new MongBangExportOptions();
			List<DraftingSheetResult> list = MongBangDrawingExporter.scAinFuPVZM(document, uIDocument, ExportPages, mongBangExportOptions);
			List<TitleBlockOption> arg = PolylineBeam2DExternalHandler.s8IeTrxlEmC(document);
			List<MongBangViewTemplateOption> arg2 = eIfiVxkiBUG(document);
			DocAssetsRefreshed?.Invoke(arg, arg2);
			int value = Enumerable.Count(list, (DraftingSheetResult r) => r?.View != null);
			int value2 = Enumerable.Count(list, (DraftingSheetResult r) => r?.Sheet != null);
			string arg3 = (mongBangExportOptions.CreateSheet ? $"Đã tạo/cập nhật {value} Drafting View và dàn vào {value2} Sheet Revit." : $"Đã tạo/cập nhật {value} Drafting View 2D thuần trong Revit.");
			RevitDraftingCompleted?.Invoke(list, arg3);
		}
		else
		{
			RevitDraftingCompleted?.Invoke(new List<DraftingSheetResult>(), "Chưa có trang bản vẽ 2D nào để xuất.");
		}
	}

	private void Uy7iVbpg8XJ(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		if (uIDocument == null || document == null)
		{
			RevitScheduleCompleted?.Invoke(null, "Chưa mở dự án Revit.");
			return;
		}
		if (document.IsFamilyDocument)
		{
			RevitScheduleCompleted?.Invoke(null, "Không thể xuất bảng thống kê Drafting View trong môi trường Family.");
			return;
		}
		ScheduleExportRequest scheduleExportRequest = ScheduleExportRequest;
		if (scheduleExportRequest != null)
		{
			MongBangExportOptions mongBangExportOptions = ExportOptions ?? new MongBangExportOptions();
			TitleBlockOption selectedScheduleTitleBlock = SelectedScheduleTitleBlock;
			ElementId elementId = ((selectedScheduleTitleBlock != null && selectedScheduleTitleBlock.TitleBlockSymbolId != null && selectedScheduleTitleBlock.TitleBlockSymbolId != ElementId.InvalidElementId) ? selectedScheduleTitleBlock.TitleBlockSymbolId : (mongBangExportOptions.TitleBlockSymbolId ?? ElementId.InvalidElementId));
			if (scheduleExportRequest.PlaceOnSheet && (elementId == null || elementId == ElementId.InvalidElementId))
			{
				elementId = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilySymbol)).FirstElementId();
			}
			if (!scheduleExportRequest.PlaceOnSheet || (!(elementId == null) && !(elementId == ElementId.InvalidElementId)))
			{
				ViewSheet preferSheetForCombined = ((mongBangExportOptions.PreferSheetId != null && mongBangExportOptions.PreferSheetId != ElementId.InvalidElementId) ? (document.GetElement(mongBangExportOptions.PreferSheetId) as ViewSheet) : null);
				string text = ((!string.IsNullOrWhiteSpace(ConfigFolderPath)) ? ConfigFolderPath : (mongBangExportOptions.ConfigFolderPath ?? string.Empty));
				ShopDomainSyncState syncState = ShopDomainSyncService.yZXsNGAEnrb(text, document, "MONG_BANG");
				double frameScale = Math.Max(15.0, (TargetStrip != null && !(TargetStrip.McdScale <= 1.0)) ? TargetStrip.McdScale : 25.0);
				DraftingExportResult draftingExportResult = RebarSchedule2DExporter.YuXscb2eEVu(new ShopDrawingContext
				{
					Doc = document,
					UiDoc = uIDocument,
					Domain = "MONG_BANG",
					ConfigFolderPath = text,
					SyncState = syncState,
					FrameScale = frameScale,
					PaperInnerWidthMm = ((selectedScheduleTitleBlock == null) ? 390.0 : Math.Max(200.0, selectedScheduleTitleBlock.OuterWidthMm - selectedScheduleTitleBlock.PadLeftMm - selectedScheduleTitleBlock.PadRightMm)),
					PaperInnerHeightMm = ((selectedScheduleTitleBlock != null) ? Math.Max(150.0, selectedScheduleTitleBlock.OuterHeightMm - selectedScheduleTitleBlock.PadBottomMm - selectedScheduleTitleBlock.PadTopMm) : 277.0),
					PaperPadLeftMm = (selectedScheduleTitleBlock?.PadLeftMm ?? 20.0),
					PaperPadBottomMm = (selectedScheduleTitleBlock?.PadBottomMm ?? 10.0),
					TitleBlockSymbolId = (scheduleExportRequest.PlaceOnSheet ? elementId : ElementId.InvalidElementId),
					PreferSheetForCombined = preferSheetForCombined,
					ViewTemplateId = (mongBangExportOptions.ViewTemplateId ?? ElementId.InvalidElementId),
					ResolveComponentMark = (string cn) => ShopDrawingNamingHelper.WOFsN9rLANE(cn, "MB1"),
					ResolveComponentKey = (string string_1) =>
					{
						string JU9RclZbVQw = ShopDrawingNamingHelper.WOFsN9rLANE(string_1, "MB1");
						MongBangStripModel mongBangStripModel = (BatchStrips ?? new List<MongBangStripModel>()).FirstOrDefault((MongBangStripModel s) => s != null && string.Equals(ShopDrawingNamingHelper.WOFsN9rLANE(string.IsNullOrWhiteSpace(s.StripMark) ? s.ElementName : s.StripMark, "MB1"), JU9RclZbVQw, StringComparison.OrdinalIgnoreCase)) ?? ((TargetStrip != null && string.Equals(ShopDrawingNamingHelper.WOFsN9rLANE(string.IsNullOrWhiteSpace(TargetStrip.StripMark) ? TargetStrip.ElementName : TargetStrip.StripMark, "MB1"), JU9RclZbVQw, StringComparison.OrdinalIgnoreCase)) ? TargetStrip : null);
						return (mongBangStripModel != null && mongBangStripModel.PrimaryHostId > 0L) ? $"HOST:{mongBangStripModel.PrimaryHostId}" : ("MARK:" + JU9RclZbVQw);
					},
					OpenResultView = true
				}, scheduleExportRequest);
				List<TitleBlockOption> arg = PolylineBeam2DExternalHandler.s8IeTrxlEmC(document);
				List<MongBangViewTemplateOption> arg2 = eIfiVxkiBUG(document);
				DocAssetsRefreshed?.Invoke(arg, arg2);
				string arg3 = ((draftingExportResult.ReportLines.Count <= 0) ? (draftingExportResult.Warnings.FirstOrDefault() ?? "Không xuất được bảng thống kê 2D nào.") : $"Đã xuất/cập nhật {draftingExportResult.ReportLines.Count} bảng thống kê 2D Móng Băng ({draftingExportResult.TotalElements} đối tượng).");
				RevitScheduleCompleted?.Invoke(draftingExportResult, arg3);
			}
			else
			{
				RevitScheduleCompleted?.Invoke(null, "Vui lòng chọn 1 Khung tên Revit hợp lệ trước khi xuất bảng thống kê lên Sheet.");
			}
		}
		else
		{
			RevitScheduleCompleted?.Invoke(null, "Chưa có yêu cầu xuất thống kê thép Móng Băng.");
		}
	}

	private void tcKiVvDJB5L()
	{
		if (ParentWindow == null)
		{
			return;
		}
		try
		{
			ParentWindow.Show();
			ParentWindow.Activate();
		}
		catch
		{
		}
	}

	private static bool A4uiVBCiiGD(Document document_0, MongBangStripModel akwrFHC4PUYRcdoe76H6_1, out XYZ xyz_0, out XYZ xyz_1)
	{
		xyz_0 = XYZ.Zero;
		xyz_1 = XYZ.BasisX;
		if (akwrFHC4PUYRcdoe76H6_1 == null)
		{
			return false;
		}
		if (akwrFHC4PUYRcdoe76H6_1.HasManualAxis && akwrFHC4PUYRcdoe76H6_1.ManualAxisStart != null && akwrFHC4PUYRcdoe76H6_1.ManualAxisEnd != null)
		{
			XYZ xYZ = new XYZ(akwrFHC4PUYRcdoe76H6_1.ManualAxisEnd.X - akwrFHC4PUYRcdoe76H6_1.ManualAxisStart.X, akwrFHC4PUYRcdoe76H6_1.ManualAxisEnd.Y - akwrFHC4PUYRcdoe76H6_1.ManualAxisStart.Y, 0.0);
			if (xYZ.GetLength() > 0.0001)
			{
				xyz_0 = akwrFHC4PUYRcdoe76H6_1.ManualAxisStart;
				xyz_1 = xYZ.Normalize();
				return true;
			}
		}
		double num = akwrFHC4PUYRcdoe76H6_1.EndWorldXMm - akwrFHC4PUYRcdoe76H6_1.StartWorldXMm;
		double num2 = akwrFHC4PUYRcdoe76H6_1.EndWorldYMm - akwrFHC4PUYRcdoe76H6_1.StartWorldYMm;
		if (Math.Sqrt(num * num + num2 * num2) <= 10.0)
		{
			if (document_0 != null && akwrFHC4PUYRcdoe76H6_1.PrimaryHostId > 0L)
			{
				Element element = document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(akwrFHC4PUYRcdoe76H6_1.PrimaryHostId));
				if (element != null)
				{
					if (element.Location is LocationCurve locationCurve && locationCurve.Curve != null)
					{
						XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
						XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
						XYZ xYZ2 = new XYZ(endPoint2.X - endPoint.X, endPoint2.Y - endPoint.Y, 0.0);
						if (!(xYZ2.GetLength() <= 0.0001))
						{
							xyz_0 = endPoint;
							xyz_1 = xYZ2.Normalize();
							return true;
						}
					}
					BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						double num3 = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
						double num4 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
						XYZ xYZ3 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
						if (num3 < num4)
						{
							xyz_0 = new XYZ(xYZ3.X, boundingBoxXYZ.Min.Y, xYZ3.Z);
							xyz_1 = XYZ.BasisY;
						}
						else
						{
							xyz_0 = new XYZ(boundingBoxXYZ.Min.X, xYZ3.Y, xYZ3.Z);
							xyz_1 = XYZ.BasisX;
						}
						return true;
					}
				}
			}
			return false;
		}
		xyz_0 = new XYZ(UnitUtils.ConvertToInternalUnits(akwrFHC4PUYRcdoe76H6_1.StartWorldXMm, UnitTypeId.Millimeters), UnitUtils.ConvertToInternalUnits(akwrFHC4PUYRcdoe76H6_1.StartWorldYMm, UnitTypeId.Millimeters), 0.0);
		XYZ xYZ4 = new XYZ(UnitUtils.ConvertToInternalUnits(akwrFHC4PUYRcdoe76H6_1.EndWorldXMm, UnitTypeId.Millimeters), UnitUtils.ConvertToInternalUnits(akwrFHC4PUYRcdoe76H6_1.EndWorldYMm, UnitTypeId.Millimeters), 0.0);
		xyz_1 = (xYZ4 - xyz_0).Normalize();
		return true;
	}

	private static (double, double, double, double, double) sQGiVGoqfOH(Element element_0, XYZ xyz_0, XYZ xyz_1)
	{
		XYZ source = new XYZ(0.0 - xyz_1.Y, xyz_1.X, 0.0).Normalize();
		double item = 0.9842519685039369;
		double item2 = 0.9842519685039369;
		double item3 = 0.0;
		double item4 = 0.0;
		double item5 = 0.0;
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
			item3 = xYZ.X;
			item4 = xYZ.Y;
			item5 = (xYZ - xyz_0).DotProduct(xyz_1);
		}
		using (Options options = new Options
		{
			DetailLevel = ViewDetailLevel.Fine,
			ComputeReferences = false
		})
		{
			Solid solid = xKaiVhZQANM(element_0.get_Geometry(options));
			if (solid != null)
			{
				double num = double.MaxValue;
				double num2 = double.MinValue;
				double num3 = double.MaxValue;
				double num4 = double.MinValue;
				bool flag = false;
				foreach (Edge edge in solid.Edges)
				{
					foreach (XYZ item6 in edge.Tessellate())
					{
						double num5 = (item6 - xyz_0).DotProduct(xyz_1);
						double num6 = (item6 - xyz_0).DotProduct(source);
						if (!(num5 >= num))
						{
							num = num5;
						}
						if (!(num5 <= num2))
						{
							num2 = num5;
						}
						if (!(num6 >= num3))
						{
							num3 = num6;
						}
						if (!(num6 <= num4))
						{
							num4 = num6;
						}
						flag = true;
					}
				}
				if (flag)
				{
					return ((num + num2) * 0.5, num2 - num, num4 - num3, item3, item4);
				}
			}
		}
		if (boundingBoxXYZ == null)
		{
			return (item5, item, item2, item3, item4);
		}
		XYZ[] array = new XYZ[8]
		{
			boundingBoxXYZ.Min,
			boundingBoxXYZ.Max,
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z)
		};
		double num7 = double.MaxValue;
		double num8 = double.MinValue;
		double num9 = double.MaxValue;
		double num10 = double.MinValue;
		XYZ[] array2 = array;
		foreach (XYZ obj in array2)
		{
			double num11 = (obj - xyz_0).DotProduct(xyz_1);
			double num12 = (obj - xyz_0).DotProduct(source);
			if (!(num11 >= num7))
			{
				num7 = num11;
			}
			if (!(num11 <= num8))
			{
				num8 = num11;
			}
			if (!(num12 >= num9))
			{
				num9 = num12;
			}
			if (!(num12 <= num10))
			{
				num10 = num12;
			}
		}
		return ((num7 + num8) * 0.5, num8 - num7, num10 - num9, item3, item4);
	}

	private static Solid xKaiVhZQANM(object object_1)
	{
		if (!((GeometryObject)object_1 == null))
		{
			Solid result = null;
			double num = 0.0;
			{
				foreach (GeometryObject item in (GeometryElement)object_1)
				{
					if (!(item is Solid solid) || solid.Volume <= num)
					{
						if (!(item is GeometryInstance geometryInstance))
						{
							continue;
						}
						GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
						if (instanceGeometry == null)
						{
							continue;
						}
						foreach (GeometryObject item2 in instanceGeometry)
						{
							if (item2 is Solid solid2 && solid2.Volume > num)
							{
								result = solid2;
								num = solid2.Volume;
							}
						}
					}
					else
					{
						result = solid;
						num = solid.Volume;
					}
				}
				return result;
			}
		}
		return null;
	}

	[CompilerGenerated]
	private string qdoiVwHrfpm(string string_1)
	{
		string JU9RclZbVQw = ShopDrawingNamingHelper.WOFsN9rLANE(string_1, "MB1");
		MongBangStripModel mongBangStripModel = (BatchStrips ?? new List<MongBangStripModel>()).FirstOrDefault((MongBangStripModel s) => s != null && string.Equals(ShopDrawingNamingHelper.WOFsN9rLANE(string.IsNullOrWhiteSpace(s.StripMark) ? s.ElementName : s.StripMark, "MB1"), JU9RclZbVQw, StringComparison.OrdinalIgnoreCase)) ?? ((TargetStrip != null && string.Equals(ShopDrawingNamingHelper.WOFsN9rLANE(string.IsNullOrWhiteSpace(TargetStrip.StripMark) ? TargetStrip.ElementName : TargetStrip.StripMark, "MB1"), JU9RclZbVQw, StringComparison.OrdinalIgnoreCase)) ? TargetStrip : null);
		if (mongBangStripModel == null || mongBangStripModel.PrimaryHostId <= 0L)
		{
			return "MARK:" + JU9RclZbVQw;
		}
		return $"HOST:{mongBangStripModel.PrimaryHostId}";
	}

	internal static bool WuhtvlwtUhiLCsSlso3G()
	{
		return eP3mGRwtHYdm6TofUWUA == null;
	}
}
