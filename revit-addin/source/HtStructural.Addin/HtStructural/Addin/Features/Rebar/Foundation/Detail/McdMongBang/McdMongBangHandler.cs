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
using HtStructural.Addin.UI.Controls;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McdMongBang;

internal class McdMongBangHandler : IExternalEventHandler
{
	private readonly McdMongBangViewModel GSMiy2u7Hav;

	private readonly FoundationSectionAutoDetailer D8oiyfYcaAd;

	[CompilerGenerated]
	private RequestId gDviyIXUJxP;

	private static object DpdW8vQHsVXaoxk6rXNU;

	public RequestId Request
	{
		[CompilerGenerated]
		get
		{
			return gDviyIXUJxP;
		}
		[CompilerGenerated]
		set
		{
			gDviyIXUJxP = value;
		}
	}

	internal McdMongBangHandler(McdMongBangViewModel mcdMongBangViewModel_1, FoundationSectionAutoDetailer foundationSectionAutoDetailer_1)
	{
		GSMiy2u7Hav = mcdMongBangViewModel_1;
		D8oiyfYcaAd = foundationSectionAutoDetailer_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			mJ4iy0980Cu(uiapplication_0.ActiveUIDocument);
			switch (Request)
			{
			case RequestId.FilterSupports:
				ywfiyr93jVI();
				try
				{
					GSMiy2u7Hav.WOHifJXhuch(uiapplication_0.ActiveUIDocument);
					break;
				}
				finally
				{
					U00iyXUoa4q();
				}
			case RequestId.PickSequential:
				J8liywY5nbt(uiapplication_0.ActiveUIDocument);
				break;
			case RequestId.PickFoundations:
				Xt1iyQvFUpU(uiapplication_0.ActiveUIDocument);
				break;
			case RequestId.Execute:
				GSMiy2u7Hav.v8KifVVWKF4("Đang xử lý triển khai dầm móng...");
				if (GSMiy2u7Hav.IsClear2D)
				{
					D8oiyfYcaAd.a2vi2GT92jk(uiapplication_0.ActiveUIDocument);
				}
				D8oiyfYcaAd.IJTi2bpwHTj(uiapplication_0.ActiveUIDocument, GSMiy2u7Hav);
				if (GSMiy2u7Hav.StatusType != StatusLevel.Error && GSMiy2u7Hav.StatusType != StatusLevel.Warning)
				{
					GSMiy2u7Hav.v8KifVVWKF4("Đã hoàn thành triển khai chi tiết dầm móng.", StatusLevel.Success);
				}
				break;
			case RequestId.PickSupport:
				Cg9iyhDEwl5(uiapplication_0.ActiveUIDocument, McdMongBangViewModel.ManualGeometryType.Support, "gối");
				break;
			case RequestId.PickSpan:
				Cg9iyhDEwl5(uiapplication_0.ActiveUIDocument, McdMongBangViewModel.ManualGeometryType.Span, "nhịp");
				break;
			}
		}
		catch (Exception ex)
		{
			GSMiy2u7Hav.v8KifVVWKF4("Lỗi thực thi: " + ex.Message, StatusLevel.Error);
		}
	}

	private void Cg9iyhDEwl5(UIDocument uidocument_0, McdMongBangViewModel.ManualGeometryType manualGeometryType_0, string string_0)
	{
		ywfiyr93jVI();
		try
		{
			mJ4iy0980Cu(uidocument_0);
			XYZ xyz_ = uidocument_0.Selection.PickPoint("Pick điểm BẮT ĐẦU " + string_0);
			XYZ xyz_2 = uidocument_0.Selection.PickPoint("Pick điểm KẾT THÚC " + string_0);
			Ft1iy68AVp6(uidocument_0.Document.ActiveView, manualGeometryType_0, xyz_, xyz_2);
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		finally
		{
			U00iyXUoa4q();
		}
	}

	private void J8liywY5nbt(UIDocument uidocument_0)
	{
		if (uidocument_0 == null)
		{
			return;
		}
		ywfiyr93jVI();
		try
		{
			mJ4iy0980Cu(uidocument_0);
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
					Ft1iy68AVp6(uidocument_0.Document.ActiveView, (!flag) ? McdMongBangViewModel.ManualGeometryType.Span : McdMongBangViewModel.ManualGeometryType.Support, xYZ, xYZ2);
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
			U00iyXUoa4q();
		}
	}

	private void Xt1iyQvFUpU(UIDocument uidocument_0)
	{
		if (uidocument_0 == null)
		{
			return;
		}
		ywfiyr93jVI();
		try
		{
			IList<Reference> list = uidocument_0.Selection.PickObjects(ObjectType.Element, new McdFoundationSelectionFilter(), "Chọn Móng mới để triển khai Mặt Cắt Dọc");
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
				GSMiy2u7Hav.SelectedFoundations = list2;
				GSMiy2u7Hav.v8KifVVWKF4($"Đã chọn {list2.Count} móng băng. Vui lòng bấm 'Thực hiện'.", StatusLevel.Success);
			}
			else
			{
				GSMiy2u7Hav.v8KifVVWKF4(Strings.Common_Msg_NoFamilyInstanceFound, StatusLevel.Warning);
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			GSMiy2u7Hav.v8KifVVWKF4("Lỗi chọn móng băng: " + ex2.Message, StatusLevel.Error);
		}
		finally
		{
			U00iyXUoa4q();
		}
	}

	private void Ft1iy68AVp6(View view_0, McdMongBangViewModel.ManualGeometryType manualGeometryType_0, XYZ xyz_0, XYZ xyz_1)
	{
		double num = McdMongBangSupportDetector.W9CiS6khfB7(view_0, xyz_0);
		double num2 = McdMongBangSupportDetector.W9CiS6khfB7(view_0, xyz_1);
		double double_ = Math.Abs(num - num2) * 304.8;
		double double_2 = (num + num2) / 2.0;
		McdMongBangViewModel.kubtUXRSipcY7DW2HyYo WbxRSWAjejJ = new McdMongBangViewModel.kubtUXRSipcY7DW2HyYo(manualGeometryType_0, double_, double_2, Math.Min(num, num2), Math.Max(num, num2));
		Application current = Application.Current;
		if (((current == null) ? null : ((DispatcherObject)current).Dispatcher) != null)
		{
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				GSMiy2u7Hav.ManualItems.Add(WbxRSWAjejJ);
				List<McdMongBangViewModel.kubtUXRSipcY7DW2HyYo> list2 = GSMiy2u7Hav.ManualItems.OrderBy((McdMongBangViewModel.kubtUXRSipcY7DW2HyYo x) => x.CenterU).ToList();
				GSMiy2u7Hav.ManualItems.Clear();
				foreach (McdMongBangViewModel.kubtUXRSipcY7DW2HyYo item in list2)
				{
					GSMiy2u7Hav.ManualItems.Add(item);
				}
			}));
			return;
		}
		try
		{
			GSMiy2u7Hav.ManualItems.Add(WbxRSWAjejJ);
			List<McdMongBangViewModel.kubtUXRSipcY7DW2HyYo> list = GSMiy2u7Hav.ManualItems.OrderBy((McdMongBangViewModel.kubtUXRSipcY7DW2HyYo x) => x.CenterU).ToList();
			GSMiy2u7Hav.ManualItems.Clear();
			foreach (McdMongBangViewModel.kubtUXRSipcY7DW2HyYo item2 in list)
			{
				GSMiy2u7Hav.ManualItems.Add(item2);
			}
		}
		catch
		{
		}
	}

	private void ywfiyr93jVI()
	{
		Application current = Application.Current;
		if (((current != null) ? ((DispatcherObject)current).Dispatcher : null) == null)
		{
			return;
		}
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
		{
			Application.Current.Windows.OfType<Window>().FirstOrDefault((Window w) => ((object)w).GetType().Name == "McdMongBangWindow" || (w.Title?.Contains("Mcd") ?? false))?.Hide();
		}));
	}

	private void U00iyXUoa4q()
	{
		Application current = Application.Current;
		if (((current != null) ? ((DispatcherObject)current).Dispatcher : null) == null)
		{
			return;
		}
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
		{
			Window window = Application.Current.Windows.OfType<Window>().FirstOrDefault((Window w) => ((object)w).GetType().Name == "McdMongBangWindow" || (w.Title?.Contains("Mcd") ?? false));
			if (window != null)
			{
				window.Show();
				window.Activate();
			}
		}));
	}

	private void mJ4iy0980Cu(UIDocument uidocument_0)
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
		return "McdMongBangHandler";
	}

	internal static bool WFcHC1QHHVwRZDWSG4YZ()
	{
		return DpdW8vQHsVXaoxk6rXNU == null;
	}
}
