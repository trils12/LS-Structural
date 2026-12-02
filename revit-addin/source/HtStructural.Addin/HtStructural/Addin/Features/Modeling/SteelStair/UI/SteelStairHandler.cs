using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.SteelStair.Handlers;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class SteelStairHandler : IExternalEventHandler
{
	private sealed class OVAlX8JMX01ByNmfR9qU : ISelectionFilter
	{
		internal static object rPs9sl2qBlwXut20E7bc;

		public bool AllowElement(Element element_0)
		{
			if (RevitStairsReader.oZAedfJr12o(element_0) != null)
			{
				return true;
			}
			return RevitStairsReader.T6yedIu2lMa(element_0);
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool VoGp8X2qG3nZpPt1dFAj()
		{
			return rPs9sl2qBlwXut20E7bc == null;
		}
	}

	private sealed class B6u9TiJM0waDq50pjaOJ : ISelectionFilter
	{
		internal static object QQUqFF2qwsaNPn4DTPEV;

		public bool AllowElement(Element element_0)
		{
			return element_0 is DetailCurve;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool psdZef2qQ8YTcoyUakbf()
		{
			return QQUqFF2qwsaNPn4DTPEV == null;
		}
	}

	[CompilerGenerated]
	private SteelStairHandlerMode WV1e7ue9qJH;

	[CompilerGenerated]
	private SteelStairDesign niBe71jcAXa;

	[CompilerGenerated]
	private SteelStairGeometry nRwe77qHvJh;

	[CompilerGenerated]
	private StairSolidModel AGse7OpmLJX;

	[CompilerGenerated]
	private double VfQe7qyLn9e;

	[CompilerGenerated]
	private double bRde7gfbLTr;

	[CompilerGenerated]
	private double wMAe7ae8ftn;

	[CompilerGenerated]
	private Action<StairPlacementResult> kIke7KXUVn5;

	[CompilerGenerated]
	private Action<bool, StairGenerationResult, string> BTAe7EaLkVW;

	[CompilerGenerated]
	private StairProfileTypeRequest nCQe74T4yKw;

	[CompilerGenerated]
	private Action<bool, StairProfileTypeResult, string> ht1e7o58O18;

	[CompilerGenerated]
	private SteelStairDetailProfileTarget CSDe7kiMDcu;

	[CompilerGenerated]
	private Action<SteelStairDetailProfileTarget, DetailLineProfileAnalysis> zK5e7ApPyvx;

	[CompilerGenerated]
	private List<StairSheetPage> uWRe7FT7EUJ;

	[CompilerGenerated]
	private Action<bool, string> Pfwe7YauXfe;

	[CompilerGenerated]
	private Action<bool, string, SteelStairDesign> VT2e7dOZjuG;

	[CompilerGenerated]
	private Action<SteelStairStairSketchData, string> m9Ze7pbMQdD;

	private static object spKp43QZ5A5xttNTljWl;

	public SteelStairHandlerMode Mode
	{
		[CompilerGenerated]
		get
		{
			return WV1e7ue9qJH;
		}
		[CompilerGenerated]
		set
		{
			WV1e7ue9qJH = value;
		}
	}

	public SteelStairDesign Design
	{
		[CompilerGenerated]
		get
		{
			return niBe71jcAXa;
		}
		[CompilerGenerated]
		set
		{
			niBe71jcAXa = value;
		}
	}

	public SteelStairGeometry Geometry
	{
		[CompilerGenerated]
		get
		{
			return nRwe77qHvJh;
		}
		[CompilerGenerated]
		set
		{
			nRwe77qHvJh = value;
		}
	}

	public StairSolidModel SolidModel
	{
		[CompilerGenerated]
		get
		{
			return AGse7OpmLJX;
		}
		[CompilerGenerated]
		set
		{
			AGse7OpmLJX = value;
		}
	}

	public double OriginXInternal
	{
		[CompilerGenerated]
		get
		{
			return VfQe7qyLn9e;
		}
		[CompilerGenerated]
		set
		{
			VfQe7qyLn9e = value;
		}
	}

	public double OriginYInternal
	{
		[CompilerGenerated]
		get
		{
			return bRde7gfbLTr;
		}
		[CompilerGenerated]
		set
		{
			bRde7gfbLTr = value;
		}
	}

	public double RotationRad
	{
		[CompilerGenerated]
		get
		{
			return wMAe7ae8ftn;
		}
		[CompilerGenerated]
		set
		{
			wMAe7ae8ftn = value;
		}
	}

	public Action<StairPlacementResult> PlacementCompleted
	{
		[CompilerGenerated]
		get
		{
			return kIke7KXUVn5;
		}
		[CompilerGenerated]
		set
		{
			kIke7KXUVn5 = value;
		}
	}

	public Action<bool, StairGenerationResult, string> GenerationCompleted
	{
		[CompilerGenerated]
		get
		{
			return BTAe7EaLkVW;
		}
		[CompilerGenerated]
		set
		{
			BTAe7EaLkVW = value;
		}
	}

	public StairProfileTypeRequest CustomProfileRequest
	{
		[CompilerGenerated]
		get
		{
			return nCQe74T4yKw;
		}
		[CompilerGenerated]
		set
		{
			nCQe74T4yKw = value;
		}
	}

	public Action<bool, StairProfileTypeResult, string> ProfileCreated
	{
		[CompilerGenerated]
		get
		{
			return ht1e7o58O18;
		}
		[CompilerGenerated]
		set
		{
			ht1e7o58O18 = value;
		}
	}

	public SteelStairDetailProfileTarget DetailProfileTarget
	{
		[CompilerGenerated]
		get
		{
			return CSDe7kiMDcu;
		}
		[CompilerGenerated]
		set
		{
			CSDe7kiMDcu = value;
		}
	}

	public Action<SteelStairDetailProfileTarget, DetailLineProfileAnalysis> DetailProfilePicked
	{
		[CompilerGenerated]
		get
		{
			return zK5e7ApPyvx;
		}
		[CompilerGenerated]
		set
		{
			zK5e7ApPyvx = value;
		}
	}

	public List<StairSheetPage> DraftingPages
	{
		[CompilerGenerated]
		get
		{
			return uWRe7FT7EUJ;
		}
		[CompilerGenerated]
		set
		{
			uWRe7FT7EUJ = value;
		}
	}

	public Action<bool, string> DraftingCompleted
	{
		[CompilerGenerated]
		get
		{
			return Pfwe7YauXfe;
		}
		[CompilerGenerated]
		set
		{
			Pfwe7YauXfe = value;
		}
	}

	public Action<bool, string, SteelStairDesign> SessionSaved
	{
		[CompilerGenerated]
		get
		{
			return VT2e7dOZjuG;
		}
		[CompilerGenerated]
		set
		{
			VT2e7dOZjuG = value;
		}
	}

	public Action<SteelStairStairSketchData, string> SketchImported
	{
		[CompilerGenerated]
		get
		{
			return m9Ze7pbMQdD;
		}
		[CompilerGenerated]
		set
		{
			m9Ze7pbMQdD = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		if (uIDocument?.Document != null)
		{
			switch (Mode)
			{
			case SteelStairHandlerMode.ImportSketch:
				LsQe7fNekBF(uIDocument);
				break;
			case SteelStairHandlerMode.PickDetailProfile:
				lnMe7I8rLf0(uIDocument);
				break;
			case SteelStairHandlerMode.SaveSession:
				O6Te70DsUEn(uIDocument.Document);
				break;
			default:
				zJNe7Wt6f0v(uIDocument.Document);
				break;
			case SteelStairHandlerMode.PickPlacement:
				dSQe7yffxKn(uIDocument);
				break;
			case SteelStairHandlerMode.CreateProfile:
				rMPe75s5mcp(uIDocument.Document);
				break;
			case SteelStairHandlerMode.ExportDrafting:
				okTe72cSSFK(uIDocument);
				break;
			}
		}
		else if (Mode != SteelStairHandlerMode.ExportDrafting)
		{
			if (Mode != SteelStairHandlerMode.SaveSession)
			{
				if (Mode != SteelStairHandlerMode.ImportSketch)
				{
					if (Mode != SteelStairHandlerMode.CreateProfile)
					{
						if (Mode != SteelStairHandlerMode.PickDetailProfile)
						{
							GenerationCompleted?.Invoke(arg1: false, null, "Không có Project Revit đang mở.");
							return;
						}
						DetailProfilePicked?.Invoke(DetailProfileTarget, new DetailLineProfileAnalysis
						{
							IsValid = false,
							ErrorMessage = "Không có Project Revit đang mở."
						});
					}
					else
					{
						ProfileCreated?.Invoke(arg1: false, null, "Không có Project Revit đang mở.");
					}
				}
				else
				{
					SketchImported?.Invoke(null, "Không có Project Revit đang mở.");
				}
			}
			else
			{
				SessionSaved?.Invoke(arg1: false, "Không có Project Revit đang mở.", Design);
			}
		}
		else
		{
			DraftingCompleted?.Invoke(arg1: false, "Không có Project Revit đang mở.");
		}
	}

	private void O6Te70DsUEn(Document document_0)
	{
		SteelStairDesign design = Design;
		try
		{
			if (design != null)
			{
				using (Transaction transaction = new Transaction(document_0, "HT - Lưu phiên cầu thang thép"))
				{
					transaction.Start();
					SteelStairDesignStorage.Save(document_0, design);
					transaction.Commit();
				}
				SessionSaved?.Invoke(arg1: true, "Đã lưu phiên \"" + design.Name + "\" vào dự án Revit.", design);
			}
			else
			{
				SessionSaved?.Invoke(arg1: false, "Chưa có thiết kế để lưu.", null);
			}
		}
		catch (Exception ex)
		{
			try
			{
				LogHelper.Log("Loi luu phien cau thang thep: " + ex);
			}
			catch
			{
			}
			SessionSaved?.Invoke(arg1: false, "Không lưu được phiên: " + ex.Message, design);
		}
	}

	private void okTe72cSSFK(UIDocument uidocument_0)
	{
		try
		{
			if (Design == null || DraftingPages == null || DraftingPages.Count == 0)
			{
				DraftingCompleted?.Invoke(arg1: false, "Chưa có tờ bản vẽ để xuất.");
				return;
			}
			string arg = new StairDraftingSheetExporter(uidocument_0).Export(Design, DraftingPages);
			DraftingCompleted?.Invoke(arg1: true, arg);
		}
		catch (Exception ex)
		{
			try
			{
				LogHelper.Log("Loi xuat ban ve cau thang thep: " + ex);
			}
			catch
			{
			}
			DraftingCompleted?.Invoke(arg1: false, "Không xuất được bản vẽ Revit: " + ex.Message);
		}
	}

	private void LsQe7fNekBF(UIDocument uidocument_0)
	{
		Document yvGJMSKb9wk = uidocument_0.Document;
		try
		{
			List<Element> source = (from id in uidocument_0.Selection.GetElementIds()
				select yvGJMSKb9wk.GetElement(id) into e
				where e != null
				select e).ToList();
			Stairs stairs = source.Select(RevitStairsReader.oZAedfJr12o).FirstOrDefault((Stairs x) => x != null);
			List<Element> list = source.Where(RevitStairsReader.T6yedIu2lMa).ToList();
			if (stairs == null && list.Count == 0)
			{
				SelectionPromptBanner.Show("LẤY THANG SƠ BỘ TỪ REVIT", "Chọn 1 cầu thang (Stairs), hoặc 1–2 nét Model/Detail Line là đường tim vế: vẽ từ chân vế lên đỉnh vế, nét vẽ trước là vế 1.", "Bấm Finish khi chọn xong · ESC để hủy");
				List<Element> source2 = (from r in uidocument_0.Selection.PickObjects(ObjectType.Element, new OVAlX8JMX01ByNmfR9qU(), "Chọn Stairs hoặc nét tim vế rồi bấm Finish")
					select yvGJMSKb9wk.GetElement(r) into e
					where e != null
					select e).ToList();
				stairs = source2.Select(RevitStairsReader.oZAedfJr12o).FirstOrDefault((Stairs x) => x != null);
				list = source2.Where(RevitStairsReader.T6yedIu2lMa).ToList();
			}
			if (stairs == null && list.Count == 0)
			{
				SketchImported?.Invoke(null, "Chưa chọn Stairs hoặc nét tim vế nào.");
				return;
			}
			SteelStairStairSketchData arg = ((stairs == null) ? RevitStairsReader.t6qedSbWtkK(yvGJMSKb9wk, list) : RevitStairsReader.M5eedyp7WZD(yvGJMSKb9wk, stairs));
			SketchImported?.Invoke(arg, null);
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			SketchImported?.Invoke(null, "Đã hủy lấy thang sơ bộ.");
		}
		catch (Exception ex2)
		{
			try
			{
				LogHelper.Log("Loi doc thang so bo: " + ex2);
			}
			catch
			{
			}
			SketchImported?.Invoke(null, "Không đọc được thang sơ bộ: " + ex2.Message);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
	}

	private void lnMe7I8rLf0(UIDocument uidocument_0)
	{
		try
		{
			SelectionPromptBanner.Show("NHẬN PROFILE CẦU THANG", "Quét các Detail Line tạo thành một hoặc nhiều vòng kín.", "Nhấn ESC để hủy");
			IList<Reference> list = uidocument_0.Selection.PickObjects(ObjectType.Element, new B6u9TiJM0waDq50pjaOJ(), "Chọn Detail Line của profile");
			List<Curve> list2 = new List<Curve>();
			foreach (Reference item in list)
			{
				DetailCurve detailCurve = uidocument_0.Document.GetElement(item) as DetailCurve;
				if (detailCurve?.GeometryCurve != null)
				{
					list2.Add(detailCurve.GeometryCurve.Clone());
				}
			}
			IList<Curve> ilist_ = DetailLineProfileAnalyzer.QW6lVgh7GGh(list2, uidocument_0.ActiveView);
			DetailLineProfileAnalysis arg = new DetailLineProfileAnalyzer().n02lVa4Zayw(ilist_);
			DetailProfilePicked?.Invoke(DetailProfileTarget, arg);
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			DetailProfilePicked?.Invoke(DetailProfileTarget, new DetailLineProfileAnalysis
			{
				IsValid = false,
				ErrorMessage = "Đã hủy chọn Detail Line."
			});
		}
		catch (Exception ex2)
		{
			DetailProfilePicked?.Invoke(DetailProfileTarget, new DetailLineProfileAnalysis
			{
				IsValid = false,
				ErrorMessage = ex2.Message
			});
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
	}

	private void dSQe7yffxKn(UIDocument uidocument_0)
	{
		View activeView = uidocument_0.ActiveView;
		bool flag = activeView is ViewPlan;
		bool flag2 = activeView is View3D;
		if (!flag && !flag2)
		{
			PlacementCompleted?.Invoke(null);
			TaskDialog.Show("Đặt cầu thang thép", "Hãy chuyển sang View mặt bằng hoặc View 3D trước khi chọn điểm đặt.");
			return;
		}
		try
		{
			XYZ xYZ = RR7e7SsupWj(uidocument_0, flag, "ĐIỂM GỐC CẦU THANG THÉP", "Chọn góc ngoài bên trái của khung cầu thang.");
			if (xYZ != null)
			{
				XYZ xYZ2 = RR7e7SsupWj(uidocument_0, flag, "HƯỚNG CẦU THANG THÉP", "Chọn điểm thứ hai để xác định hướng trục X của vế thang.");
				if (xYZ2 != null)
				{
					double num = xYZ2.X - xYZ.X;
					double num2 = xYZ2.Y - xYZ.Y;
					if (Math.Sqrt(num * num + num2 * num2) >= UnitUtils.ConvertToInternalUnits(300.0, UnitTypeId.Millimeters))
					{
						PlacementCompleted?.Invoke(new StairPlacementResult
						{
							OriginXInternal = xYZ.X,
							OriginYInternal = xYZ.Y,
							RotationRad = Math.Atan2(num2, num)
						});
					}
					else
					{
						PlacementCompleted?.Invoke(null);
						TaskDialog.Show("Đặt cầu thang thép", "Hai điểm định hướng cách nhau quá ngắn.");
					}
				}
				else
				{
					PlacementCompleted?.Invoke(null);
				}
			}
			else
			{
				PlacementCompleted?.Invoke(null);
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			PlacementCompleted?.Invoke(null);
		}
		catch (Exception ex2)
		{
			PlacementCompleted?.Invoke(null);
			TaskDialog.Show("Đặt cầu thang thép", "Không chọn được điểm đặt: " + ex2.Message);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
	}

	private static XYZ RR7e7SsupWj(UIDocument uidocument_0, bool bool_0, string string_0, string string_1)
	{
		SelectionPromptBanner.Show(string_0, string_1, "Nhấn ESC để hủy");
		if (bool_0)
		{
			return uidocument_0.Selection.PickPoint(string_1);
		}
		return uidocument_0.Selection.PickObject(ObjectType.PointOnElement, string_1)?.GlobalPoint;
	}

	private void zJNe7Wt6f0v(Document document_0)
	{
		try
		{
			if (Design != null && Geometry != null)
			{
				JBQe78J87m3(document_0);
			}
			else
			{
				GenerationCompleted?.Invoke(arg1: false, null, "Thiếu dữ liệu thiết kế hoặc hình học.");
			}
		}
		catch (Exception ex)
		{
			GenerationCompleted?.Invoke(arg1: false, null, "Không tạo được cầu thang thép: " + ex.Message);
		}
	}

	private void JBQe78J87m3(Document document_0)
	{
		string text = Design.Validate();
		if (!string.IsNullOrWhiteSpace(text))
		{
			GenerationCompleted?.Invoke(arg1: false, null, text);
			return;
		}
		StairSolidModel model = SolidModel ?? StairSolidModelBuilder.YMveoZlSj5t(Design, Geometry);
		StairMoveResult stairMoveResult2 = null;
		int num;
		StairSolidExportResult stairSolidExportResult;
		using (TransactionGroup transactionGroup = new TransactionGroup(document_0, "HT Steel Stair - DirectShape"))
		{
			transactionGroup.Start();
			using (Transaction transaction = new Transaction(document_0, "HT Steel Stair - DirectShape"))
			{
				transaction.Start();
				FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
				failureHandlingOptions.SetFailuresPreprocessor(new StairFailuresPreprocessor());
				transaction.SetFailureHandlingOptions(failureHandlingOptions);
				SteelStairSolidExporter steelStairSolidExporter = new SteelStairSolidExporter(document_0);
				stairMoveResult2 = steelStairSolidExporter.RYleYbi9128(Design.DesignId, OriginXInternal, OriginYInternal, RotationRad);
				if (stairMoveResult2 != null)
				{
					OriginXInternal = stairMoveResult2.OriginXInternal;
					OriginYInternal = stairMoveResult2.OriginYInternal;
					RotationRad = stairMoveResult2.RotationRad;
					Design.Placement = new SteelStairPlacementInfo
					{
						HasPlacement = true,
						OriginXInternal = OriginXInternal,
						OriginYInternal = OriginYInternal,
						RotationRad = RotationRad
					};
				}
				num = new SteelStairRevitGenerator(document_0).dB6eFrKflgi(Design.DesignId);
				stairSolidExportResult = steelStairSolidExporter.Export(Design, model, OriginXInternal, OriginYInternal, RotationRad);
				SteelStairDesignStorage.Save(document_0, Design);
				transaction.Commit();
			}
			transactionGroup.Assimilate();
		}
		StairGenerationResult alrknIeA4U9osTiec646 = new StairGenerationResult
		{
			PlateGroupCount = stairSolidExportResult.Created,
			DeletedCount = stairSolidExportResult.Deleted + num,
			PlacementUpdated = (stairMoveResult2 != null),
			OriginXInternal = OriginXInternal,
			OriginYInternal = OriginYInternal,
			RotationRad = RotationRad
		};
		string text2 = $"Đã dựng {stairSolidExportResult.Created} chi tiết DirectShape từ mô hình khối ({stairSolidExportResult.TypeCount} loại theo số hiệu, {stairSolidExportResult.Reused} chi tiết dùng chung hình dạng). Đã thay thế {alrknIeA4U9osTiec646.DeletedCount} đối tượng cũ.";
		if (!string.IsNullOrEmpty(stairSolidExportResult.GroupName))
		{
			text2 = text2 + "\nĐã gom cả cụm vào Group \"" + stairSolidExportResult.GroupName + "\" (mỗi chi tiết vẫn là đối tượng riêng).";
		}
		if (stairMoveResult2 != null)
		{
			text2 += $"\nGroup đã được di chuyển {stairMoveResult2.MovedMm:N0} mm / xoay {stairMoveResult2.RotatedDeg:0.#}° - dựng lại tại vị trí mới.";
		}
		if (stairSolidExportResult.MeshFallback > 0)
		{
			text2 = text2 + $"\n{stairSolidExportResult.MeshFallback} chi tiết có mảnh Revit không nhận sau khi gộp mặt - mảnh đó giữ mặt gốc (còn đường tam giác): " + string.Join(", ", stairSolidExportResult.MeshParts.Take(5));
		}
		if (stairSolidExportResult.Failed > 0)
		{
			text2 = text2 + $" Lỗi {stairSolidExportResult.Failed} chi tiết: " + string.Join("; ", stairSolidExportResult.Errors.Take(3));
		}
		GenerationCompleted?.Invoke(stairSolidExportResult.Failed == 0, alrknIeA4U9osTiec646, text2);
	}

	private void rMPe75s5mcp(Document document_0)
	{
		try
		{
			if (CustomProfileRequest == null)
			{
				ProfileCreated?.Invoke(arg1: false, null, "Thiếu dữ liệu tiết diện cần tạo.");
				return;
			}
			StairProfileTypeResult stairProfileTypeResult2 = new StairProfileTypeCreator(document_0).Create(CustomProfileRequest);
			string text = $"Đã tạo Family Type '{stairProfileTypeResult2.FamilyName} : {stairProfileTypeResult2.TypeName}'.";
			if (stairProfileTypeResult2.SavedToLibrary)
			{
				text += " Đã lưu vào thư viện SQLite.";
			}
			if (!string.IsNullOrWhiteSpace(stairProfileTypeResult2.Warning))
			{
				text = text + " " + stairProfileTypeResult2.Warning;
			}
			ProfileCreated?.Invoke(arg1: true, stairProfileTypeResult2, text);
		}
		catch (Exception ex)
		{
			ProfileCreated?.Invoke(arg1: false, null, "Không tạo được tiết diện mới: " + ex.Message);
		}
	}

	public string GetName()
	{
		return "HT Steel Stair External Event Handler";
	}

	internal static bool US0GNHQZusAZ4346FXKH()
	{
		return spKp43QZ5A5xttNTljWl == null;
	}
}
