using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.RevitToCadBridge;
using HtStructural.Addin.Features.Modeling.RevitToCadBridge.Models;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.RevitToCadBridge.UI;

public sealed class RevitToCadBridgeHandler : IExternalEventHandler
{
	private sealed class esYieTJnEovV1ufPEUxK : ISelectionFilter
	{
		internal static object nERUDA2WMT1UCQUBi6jY;

		public bool AllowElement(Element element_0)
		{
			return U6DebtB8mUP(element_0);
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool ECd6v92W96XfX977OTw9()
		{
			return nERUDA2WMT1UCQUBi6jY == null;
		}
	}

	private readonly object yBdevU64pb8 = new object();

	private BridgeExternalAction EEievL6hS69;

	private BridgeExportOptions jynevCKCQeL;

	private string GNMevioe5J5;

	private int OXJeveqMq63 = 9877;

	private RevitToCadBridgeViewModel Fcaevl5Nmpf;

	private object FGlevMb1uBq;

	internal static object wKjFpgQjcxilsMdg1kR2;

	public void ytTebosGNee(RevitToCadBridgeViewModel revitToCadBridgeViewModel_1, Window window_0)
	{
		Fcaevl5Nmpf = revitToCadBridgeViewModel_1;
		FGlevMb1uBq = window_0;
	}

	public void a1Kebk7PAAx()
	{
		lock (yBdevU64pb8)
		{
			EEievL6hS69 = BridgeExternalAction.RefreshModelInfo;
		}
	}

	public void n1gebAQClRd()
	{
		lock (yBdevU64pb8)
		{
			EEievL6hS69 = BridgeExternalAction.PickElementsOnScreen;
		}
	}

	public void XrGebFgKCVe(BridgeExportOptions bridgeExportOptions_1, int int_1)
	{
		lock (yBdevU64pb8)
		{
			EEievL6hS69 = BridgeExternalAction.PushToCad;
			jynevCKCQeL = bridgeExportOptions_1;
			OXJeveqMq63 = ((int_1 <= 0) ? 9877 : int_1);
		}
	}

	public void gkRebYTiahc(BridgeExportOptions bridgeExportOptions_1, string string_1)
	{
		lock (yBdevU64pb8)
		{
			EEievL6hS69 = BridgeExternalAction.ExportJsonFile;
			jynevCKCQeL = bridgeExportOptions_1;
			GNMevioe5J5 = string_1;
		}
	}

	public string GetName()
	{
		return "HtStructural.RevitToCadBridgeHandler";
	}

	public void Execute(UIApplication uiapplication_0)
	{
		BridgeExternalAction eEievL6hS;
		BridgeExportOptions nrJxSRerfkaUMZMPMwdQ_;
		string gNMevioe5J;
		int oXJeveqMq;
		lock (yBdevU64pb8)
		{
			eEievL6hS = EEievL6hS69;
			nrJxSRerfkaUMZMPMwdQ_ = jynevCKCQeL;
			gNMevioe5J = GNMevioe5J5;
			oXJeveqMq = OXJeveqMq63;
			EEievL6hS69 = BridgeExternalAction.None;
			jynevCKCQeL = null;
			GNMevioe5J5 = null;
		}
		if (eEievL6hS == BridgeExternalAction.None || Fcaevl5Nmpf == null)
		{
			return;
		}
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		if (document == null || document.IsFamilyDocument)
		{
			Fcaevl5Nmpf.BJIevg8r0lB("Không tìm thấy dự án Revit đang mở.");
			return;
		}
		try
		{
			switch (eEievL6hS)
			{
			case BridgeExternalAction.ExportJsonFile:
				bZxevs0QKcM(document, uIDocument, nrJxSRerfkaUMZMPMwdQ_, gNMevioe5J);
				break;
			case BridgeExternalAction.PickElementsOnScreen:
				HKVevVRYjRg(document, uIDocument);
				break;
			case BridgeExternalAction.PushToCad:
				WLTevnQvUiN(document, uIDocument, nrJxSRerfkaUMZMPMwdQ_, oXJeveqMq);
				break;
			case BridgeExternalAction.RefreshModelInfo:
				a7FebzyvVK6(document, uIDocument);
				break;
			}
		}
		catch (Exception ex)
		{
			Fcaevl5Nmpf.BJIevg8r0lB("Lỗi xử lý Revit 3D: " + ex.Message);
		}
	}

	public static List<BridgeLevelItem> Wc0ebdPjtHe(Document document_0)
	{
		List<BridgeLevelItem> list = new List<BridgeLevelItem>();
		if (document_0 != null)
		{
			List<Level> list2 = (from Level lv in new FilteredElementCollector(document_0).OfClass(typeof(Level))
				orderby lv.Elevation
				select lv).ToList();
			for (int num = 0; num < list2.Count; num++)
			{
				Level level = list2[num];
				double elevationMm = Math.Round(BridgeDocumentContext.QGVeGvTfyTK(level.Elevation), 0);
				list.Add(new BridgeLevelItem
				{
					LevelId = level.Id,
					LevelIdValue = level.Id.HRlnAakAwKx(),
					Name = (level.Name ?? ""),
					ElevationMm = elevationMm,
					IsSelected = true
				});
			}
			return list;
		}
		return list;
	}

	public static List<long> uZ1ebphAmfl(Document document_0, UIDocument uidocument_0)
	{
		List<long> list = new List<long>();
		if (document_0 == null || uidocument_0 == null || uidocument_0.Selection == null)
		{
			return list;
		}
		ICollection<ElementId> elementIds = uidocument_0.Selection.GetElementIds();
		if (elementIds == null || elementIds.Count == 0)
		{
			return list;
		}
		HashSet<long> hashSet = new HashSet<long>();
		foreach (ElementId item in elementIds)
		{
			Element element = document_0.GetElement(item);
			if (element != null && U6DebtB8mUP(element))
			{
				long num = item.HRlnAakAwKx();
				if (num > 0L && hashSet.Add(num))
				{
					list.Add(num);
				}
			}
		}
		return list;
	}

	internal static bool U6DebtB8mUP(Element element_0)
	{
		if (element_0 == null || element_0.Category == null)
		{
			return false;
		}
		long num = element_0.Category.Id.HRlnAakAwKx();
		if (num == -2001320L || num == -2001330L || num == -2001300L || num == -2000032L)
		{
			return true;
		}
		return num == -2000011L;
	}

	private void a7FebzyvVK6(Document document_0, UIDocument uidocument_0)
	{
		List<BridgeLevelItem> ilist_ = Wc0ebdPjtHe(document_0);
		List<long> ilist_2 = uZ1ebphAmfl(document_0, uidocument_0);
		string string_ = document_0.Title ?? "RevitProject";
		Fcaevl5Nmpf.lmXevw2vASZ(string_, ilist_, ilist_2, bool_10: true);
	}

	private void HKVevVRYjRg(Document document_0, UIDocument uidocument_0)
	{
		bool flag;
		if (flag = FGlevMb1uBq != null && ((UIElement)FGlevMb1uBq).IsVisible)
		{
			((Window)FGlevMb1uBq).Hide();
		}
		List<long> list = null;
		bool flag2 = false;
		try
		{
			SelectionPromptBanner.Show("Đẩy 3D sang AutoCAD", "Quét chọn các cấu kiện 3D cần triển khai rồi nhấn Finish", "ESC để hủy");
			IList<Reference> list2 = uidocument_0.Selection.PickObjects(ObjectType.Element, new esYieTJnEovV1ufPEUxK(), "Quét chọn các cấu kiện 3D (Dầm, Cột, Sàn, Vách, Móng) rồi nhấn Finish");
			list = new List<long>();
			HashSet<long> hashSet = new HashSet<long>();
			if (list2 != null)
			{
				for (int i = 0; i < list2.Count; i++)
				{
					Reference reference = list2[i];
					if (reference == null || reference.ElementId == null)
					{
						continue;
					}
					Element element = document_0.GetElement(reference.ElementId);
					if (element != null && U6DebtB8mUP(element))
					{
						long num = reference.ElementId.HRlnAakAwKx();
						if (num > 0L && hashSet.Add(num))
						{
							list.Add(num);
						}
					}
				}
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			flag2 = true;
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			if ((FGlevMb1uBq != null) & flag)
			{
				((Window)FGlevMb1uBq).Show();
				if (((Window)FGlevMb1uBq).WindowState == WindowState.Minimized)
				{
					((Window)FGlevMb1uBq).WindowState = WindowState.Normal;
				}
				((Window)FGlevMb1uBq).Activate();
			}
		}
		if (!flag2)
		{
			Fcaevl5Nmpf.gUJevQv40Vj(list ?? new List<long>());
		}
		else
		{
			Fcaevl5Nmpf.mVGev6jAtrD();
		}
	}

	private void WLTevnQvUiN(Document document_0, UIDocument uidocument_0, BridgeExportOptions bridgeExportOptions_1, int int_1)
	{
		Fcaevl5Nmpf.zVoevuL0SCv(bool_10: true, "Đang trích xuất hình học 3D & cốt thép từ Revit...");
		BridgeBundleResult jGrJnAxHwJ7 = RevitToCadBundleBuilder.HycerZgFxEW(document_0, uidocument_0, bridgeExportOptions_1);
		if (jGrJnAxHwJ7.PlanCount + jGrJnAxHwJ7.BeamCount + jGrJnAxHwJ7.ColumnCount + jGrJnAxHwJ7.FoundationCount + jGrJnAxHwJ7.Bim3DElementCount != 0)
		{
			Fcaevl5Nmpf.zVoevuL0SCv(bool_10: true, $"Đã trích xuất Khung 3D: {jGrJnAxHwJ7.Bim3DElementCount}, MB: {jGrJnAxHwJ7.PlanCount}, Dầm: {jGrJnAxHwJ7.BeamCount}, Cột: {jGrJnAxHwJ7.ColumnCount}, Móng: {jGrJnAxHwJ7.FoundationCount}. Đang gửi sang AutoCAD...");
			Task.Run(() =>
			{
				try
				{
					CadServiceStatus g6BJndLQ1JE = CadJsonRpcClient.sVFeGaSf4bv(int_1, 15, 600);
					if (g6BJndLQ1JE == null || !g6BJndLQ1JE.IsOnline)
					{
						cx9evH7JXtm(() =>
						{
							Fcaevl5Nmpf.NyyevhhUQJB(g6BJndLQ1JE);
							Fcaevl5Nmpf.EJpevqwWI3c("Chưa kết nối được AutoCAD/ZWCAD đang mở (cổng " + int_1 + "..9891). Hãy mở AutoCAD có nạp Ht.Structural.Cad hoặc nhấn 'Xuất File JSON' để dùng lệnh HTNHAPREVIT.");
						});
					}
					else
					{
						Dictionary<string, object> IB8JnpryWct = CadJsonRpcClient.jWUeG4MYvfS(g6BJndLQ1JE.Port, jGrJnAxHwJ7.Bundle, 180000);
						cx9evH7JXtm(() =>
						{
							Fcaevl5Nmpf.NyyevhhUQJB(g6BJndLQ1JE);
							Fcaevl5Nmpf.uWLev7OlF6W(jGrJnAxHwJ7, g6BJndLQ1JE, IB8JnpryWct);
						});
					}
				}
				catch (Exception ex)
				{
					Exception ex2 = ex;
					Exception ex3 = ex2;
					cx9evH7JXtm(() =>
					{
						Fcaevl5Nmpf.BJIevg8r0lB("Lỗi truyền dữ liệu sang AutoCAD: " + ex3.Message);
					});
				}
			});
		}
		else
		{
			Fcaevl5Nmpf.Y3oev1bmLwi(jGrJnAxHwJ7);
		}
	}

	private void bZxevs0QKcM(Document document_0, UIDocument uidocument_0, BridgeExportOptions bridgeExportOptions_1, string string_1)
	{
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			Fcaevl5Nmpf.zVoevuL0SCv(bool_10: true, "Đang trích xuất mô hình 3D Revit ra file .htcad.json...");
			BridgeBundleResult bridgeBundleResult = RevitToCadBundleBuilder.HycerZgFxEW(document_0, uidocument_0, bridgeExportOptions_1);
			if (bridgeBundleResult.PlanCount + bridgeBundleResult.BeamCount + bridgeBundleResult.ColumnCount + bridgeBundleResult.FoundationCount + bridgeBundleResult.Bim3DElementCount == 0)
			{
				Fcaevl5Nmpf.Y3oev1bmLwi(bridgeBundleResult);
				return;
			}
			CadJsonRpcClient.G2keGoCSBwd(string_1, bridgeBundleResult.Bundle);
			Fcaevl5Nmpf.EgCevOirheD(bridgeBundleResult, string_1);
		}
		else
		{
			Fcaevl5Nmpf.zVoevuL0SCv(bool_10: false, "Đã hủy xuất file JSON.");
		}
	}

	private void cx9evH7JXtm(Action action_0)
	{
		if (FGlevMb1uBq == null || ((DispatcherObject)FGlevMb1uBq).Dispatcher == null)
		{
			action_0();
		}
		else
		{
			((DispatcherObject)FGlevMb1uBq).Dispatcher.BeginInvoke((Delegate)action_0, Array.Empty<object>());
		}
	}

	internal static bool LDiGSXQjTqCZAYH2mn9W()
	{
		return wKjFpgQjcxilsMdg1kR2 == null;
	}
}
