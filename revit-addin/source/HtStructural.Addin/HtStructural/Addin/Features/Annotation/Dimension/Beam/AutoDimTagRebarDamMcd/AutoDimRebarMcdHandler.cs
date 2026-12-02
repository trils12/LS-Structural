using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

public class AutoDimRebarMcdHandler : IExternalEventHandler
{
	private readonly AutoDimRebarMcdViewModel T2LUOt7RjSY;

	private readonly AutoDimRebarMcdService gukUOzi0EYx;

	[CompilerGenerated]
	private RequestId Fe9UqVynNsL;

	private static object HfLtikwhARvT1k8uJhbc;

	public RequestId Request
	{
		[CompilerGenerated]
		get
		{
			return Fe9UqVynNsL;
		}
		[CompilerGenerated]
		set
		{
			Fe9UqVynNsL = value;
		}
	}

	public AutoDimRebarMcdHandler(AutoDimRebarMcdViewModel autoDimRebarMcdViewModel_1, AutoDimRebarMcdService autoDimRebarMcdService_1)
	{
		T2LUOt7RjSY = autoDimRebarMcdViewModel_1;
		gukUOzi0EYx = autoDimRebarMcdService_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			HWpUOpeSZkY(uiapplication_0.ActiveUIDocument);
			switch (Request)
			{
			case RequestId.PickBeams:
				AoMUOAMXOLi(uiapplication_0.ActiveUIDocument);
				break;
			case RequestId.PickSequential:
				SD8UOkY4p9x(uiapplication_0.ActiveUIDocument);
				break;
			case RequestId.Execute:
				if (T2LUOt7RjSY.IsClear2D)
				{
					gukUOzi0EYx.kPQUuL605YR(uiapplication_0.ActiveUIDocument);
				}
				if (T2LUOt7RjSY.IsAutoDetectMode && !T2LUOt7RjSY.IsUseManualGeometry)
				{
					List<FamilyInstance> list = BeamSupportDetector.oeJUq1BkpOZ(uiapplication_0.ActiveUIDocument.Document, uiapplication_0.ActiveUIDocument.ActiveView);
					if (list == null || list.Count <= 0)
					{
						TaskDialog.Show("Error", "Không tìm thấy dầm nào trong View hiện tại.");
						break;
					}
					T2LUOt7RjSY.SelectedBeams = list;
				}
				gukUOzi0EYx.XCpUuUHBy3J(uiapplication_0.ActiveUIDocument, T2LUOt7RjSY);
				break;
			case RequestId.PickSpan:
				FbLUOoUoGBh(uiapplication_0.ActiveUIDocument, AutoDimRebarMcdViewModel.ManualGeometryType.Span, "nhịp");
				break;
			case RequestId.PickSupport:
				FbLUOoUoGBh(uiapplication_0.ActiveUIDocument, AutoDimRebarMcdViewModel.ManualGeometryType.Support, "gối");
				break;
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Error", "External Event Error: " + ex.Message);
		}
	}

	private void FbLUOoUoGBh(UIDocument uidocument_0, AutoDimRebarMcdViewModel.ManualGeometryType manualGeometryType_0, string string_0)
	{
		T2LUOt7RjSY.HideAction?.Invoke();
		try
		{
			HWpUOpeSZkY(uidocument_0);
			XYZ xyz_ = uidocument_0.Selection.PickPoint("Pick điểm BẮT ĐẦU " + string_0);
			XYZ xyz_2 = uidocument_0.Selection.PickPoint("Pick điểm KẾT THÚC " + string_0);
			Yo9UOFxC5hh(uidocument_0.Document.ActiveView, manualGeometryType_0, xyz_, xyz_2);
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		finally
		{
			T2LUOt7RjSY.ShowAction?.Invoke();
		}
	}

	private void SD8UOkY4p9x(UIDocument uidocument_0)
	{
		if (uidocument_0 == null)
		{
			return;
		}
		T2LUOt7RjSY.HideAction?.Invoke();
		try
		{
			HWpUOpeSZkY(uidocument_0);
			XYZ xYZ = null;
			try
			{
				xYZ = uidocument_0.Selection.PickPoint("Pick ĐIỂM ĐẦU CỦA CHUỖI GỐI/DẦM (Esc để hủy)");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return;
			}
			bool flag = true;
			while (true)
			{
				try
				{
					string text = ((!flag) ? "NHỊP" : "GỐI");
					XYZ xYZ2 = uidocument_0.Selection.PickPoint("Pick điểm KẾT THÚC " + text + " (Esc để dừng)");
					Yo9UOFxC5hh(uidocument_0.Document.ActiveView, (!flag) ? AutoDimRebarMcdViewModel.ManualGeometryType.Span : AutoDimRebarMcdViewModel.ManualGeometryType.Support, xYZ, xYZ2);
					xYZ = xYZ2;
					flag = !flag;
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					break;
				}
			}
		}
		finally
		{
			T2LUOt7RjSY.ShowAction?.Invoke();
		}
	}

	private void AoMUOAMXOLi(UIDocument uidocument_0)
	{
		if (uidocument_0 == null)
		{
			return;
		}
		T2LUOt7RjSY.HideAction?.Invoke();
		try
		{
			IList<Reference> list = uidocument_0.Selection.PickObjects(ObjectType.Element, new McdBeamSelectionFilter(), "Chọn LẠI các dầm để triển khai Mặt Cắt Dọc");
			if (list == null || list.Count == 0)
			{
				return;
			}
			List<FamilyInstance> list2 = new List<FamilyInstance>();
			foreach (Reference item2 in list)
			{
				if (uidocument_0.Document.GetElement(item2) is FamilyInstance item)
				{
					list2.Add(item);
				}
			}
			if (list2.Count != 0)
			{
				T2LUOt7RjSY.SelectedBeams = list2;
				T2LUOt7RjSY.IsAutoDetectMode = false;
				T2LUOt7RjSY.zQmU1iu4H2a();
				TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_SelectedBeamsToRerun, list2.Count));
			}
			else
			{
				TaskDialog.Show("Error", Strings.Common_Msg_NoFamilyInstanceFound);
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Error", Strings.Common_Msg_ErrorSelectBeam + ex2.Message);
		}
		finally
		{
			T2LUOt7RjSY.ShowAction?.Invoke();
		}
	}

	private void Yo9UOFxC5hh(View view_0, AutoDimRebarMcdViewModel.ManualGeometryType manualGeometryType_0, XYZ xyz_0, XYZ xyz_1)
	{
		double num = BeamSupportDetector.BKEUqX76Twd(view_0, xyz_0);
		double num2 = BeamSupportDetector.BKEUqX76Twd(view_0, xyz_1);
		double double_ = Math.Abs(num - num2) * 304.8;
		double double_2 = (num + num2) / 2.0;
		AutoDimRebarMcdViewModel.NjMnBWPebLWkkkbOAVKh v8RPleSCgoW = new AutoDimRebarMcdViewModel.NjMnBWPebLWkkkbOAVKh(manualGeometryType_0, double_, double_2, Math.Min(num, num2), Math.Max(num, num2));
		Application current = Application.Current;
		if (((current != null) ? ((DispatcherObject)current).Dispatcher : null) != null)
		{
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				T2LUOt7RjSY.ManualItems.Add(v8RPleSCgoW);
				List<AutoDimRebarMcdViewModel.NjMnBWPebLWkkkbOAVKh> list2 = T2LUOt7RjSY.ManualItems.OrderBy((AutoDimRebarMcdViewModel.NjMnBWPebLWkkkbOAVKh x) => x.CenterU).ToList();
				T2LUOt7RjSY.ManualItems.Clear();
				foreach (AutoDimRebarMcdViewModel.NjMnBWPebLWkkkbOAVKh item in list2)
				{
					T2LUOt7RjSY.ManualItems.Add(item);
				}
			}));
			return;
		}
		try
		{
			T2LUOt7RjSY.ManualItems.Add(v8RPleSCgoW);
			List<AutoDimRebarMcdViewModel.NjMnBWPebLWkkkbOAVKh> list = T2LUOt7RjSY.ManualItems.OrderBy((AutoDimRebarMcdViewModel.NjMnBWPebLWkkkbOAVKh x) => x.CenterU).ToList();
			T2LUOt7RjSY.ManualItems.Clear();
			foreach (AutoDimRebarMcdViewModel.NjMnBWPebLWkkkbOAVKh item2 in list)
			{
				T2LUOt7RjSY.ManualItems.Add(item2);
			}
		}
		catch
		{
		}
	}

	private void PiUUOY9I8re()
	{
		Application current = Application.Current;
		if (((current == null) ? null : ((DispatcherObject)current).Dispatcher) == null)
		{
			return;
		}
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
		{
			Application.Current.Windows.OfType<Window>().FirstOrDefault((Window w) => ((object)w).GetType().Name == "AutoDimRebarMcdWindow" || (w.Title?.Contains("Mcd") ?? false))?.Hide();
		}));
	}

	private void zV2UOdNSaRG()
	{
		Application current = Application.Current;
		if (((current == null) ? null : ((DispatcherObject)current).Dispatcher) == null)
		{
			return;
		}
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
		{
			Window window = Application.Current.Windows.OfType<Window>().FirstOrDefault((Window w) => ((object)w).GetType().Name == "AutoDimRebarMcdWindow" || (w.Title?.Contains("Mcd") ?? false));
			if (window != null)
			{
				window.Show();
				window.Activate();
			}
		}));
	}

	private void HWpUOpeSZkY(UIDocument uidocument_0)
	{
		try
		{
			if (uidocument_0 == null)
			{
				return;
			}
			Document document = uidocument_0.Document;
			View activeView = document.ActiveView;
			if (activeView.SketchPlane == null)
			{
				using (Transaction transaction = new Transaction(document, "Set WorkPlane"))
				{
					transaction.Start();
					Plane plane = Plane.CreateByNormalAndOrigin(activeView.ViewDirection, activeView.Origin);
					SketchPlane sketchPlane = SketchPlane.Create(document, plane);
					activeView.SketchPlane = sketchPlane;
					transaction.Commit();
					return;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public string GetName()
	{
		return "AutoDimRebarMcdHandler";
	}

	internal static bool GxmYNdwhFDZp96MRAtno()
	{
		return HfLtikwhARvT1k8uJhbc == null;
	}
}
