using System;
using System.Runtime.CompilerServices;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.ViewSheet.ViewArranger;

public class ArrangeBeamViewsHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private ArrangeBeamViewsViewModel UNRLnUYoEtE;

	[CompilerGenerated]
	private ArrangeBeamViewsWindow Ae3LnLgmaTB;

	[CompilerGenerated]
	private ArrangeBeamViewsAction lXyLnCZtkPB = ArrangeBeamViewsAction.Execute;

	internal static object kZ9UctwrKCSjYdrD9md7;

	public ArrangeBeamViewsViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return UNRLnUYoEtE;
		}
		[CompilerGenerated]
		set
		{
			UNRLnUYoEtE = value;
		}
	}

	public ArrangeBeamViewsWindow Window
	{
		[CompilerGenerated]
		get
		{
			return Ae3LnLgmaTB;
		}
		[CompilerGenerated]
		set
		{
			Ae3LnLgmaTB = value;
		}
	}

	public ArrangeBeamViewsAction Action
	{
		[CompilerGenerated]
		get
		{
			return lXyLnCZtkPB;
		}
		[CompilerGenerated]
		set
		{
			lXyLnCZtkPB = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (ViewModel == null || Window == null)
		{
			return;
		}
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		if (activeUIDocument == null)
		{
			return;
		}
		try
		{
			if (Action != ArrangeBeamViewsAction.PickRegion)
			{
				if (Action != ArrangeBeamViewsAction.Execute)
				{
					return;
				}
				if (ViewModel.HasLayoutRegion)
				{
					using (TransactionGroup transactionGroup = new TransactionGroup(activeUIDocument.Document, "Arrange Beam Views to Sheets"))
					{
						transactionGroup.Start();
						new BeamViewSheetPlacer(activeUIDocument.Document).TJfLnjuN2js(ViewModel, ViewModel.Pick1, ViewModel.Pick2);
						transactionGroup.Assimilate();
					}
					ViewModel.PickStatus = "Đã dàn trang các Mặt cắt Dầm thành công.";
				}
				else
				{
					TaskDialog.Show("Thông báo", "Vui lòng chọn Khung tên (TitleBlock), chọn Sheet có khung tên hoặc Pick vùng bố trí.");
				}
				return;
			}
			Window.Hide();
			try
			{
				SelectionPromptBanner.Show("PICK VÙNG BỐ TRÍ TRÊN KHUNG TÊN", "Bước 1: Click chọn góc TRÊN-TRÁI của vùng bố trí  |  Bước 2: Click chọn góc DƯỚI-PHẢI của vùng bố trí (Nhấn ESC để hủy)");
				XYZ xYZ = activeUIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Intersections, "Chọn góc trên cùng bên trái của vùng bố trí");
				XYZ xYZ2 = activeUIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Intersections, "Chọn góc dưới cùng bên phải của vùng bố trí");
				ViewModel.Pick1 = xYZ;
				ViewModel.Pick2 = xYZ2;
				double num = Math.Abs(xYZ.X - xYZ2.X);
				double num2 = Math.Abs(xYZ.Y - xYZ2.Y);
				int value = (int)Math.Round(num * 304.8);
				int value2 = (int)Math.Round(num2 * 304.8);
				ViewModel.PickStatus = $"Đã chọn vùng: {value}x{value2} mm";
				ViewModel.HasPickedRegion = true;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			ViewModel.PickStatus = "Đã hủy thao tác chọn vùng bố trí.";
		}
		catch (Exception ex2)
		{
			ViewModel.PickStatus = "Lỗi bố trí: " + ex2.Message;
		}
		finally
		{
			Window.Show();
			Window.Activate();
			if (Action == ArrangeBeamViewsAction.PickRegion)
			{
				((DispatcherObject)Window).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
				{
					Window.SIYLUBTUDPT();
				}), (DispatcherPriority)6, Array.Empty<object>());
			}
		}
	}

	public string GetName()
	{
		return "ArrangeBeamViewsHandler";
	}

	[CompilerGenerated]
	private void XY0LnHJgdpj()
	{
		Window.SIYLUBTUDPT();
	}

	internal static bool RTa7ImwrEyN2Pj0FuZNo()
	{
		return kZ9UctwrKCSjYdrD9md7 == null;
	}
}
