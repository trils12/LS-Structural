using System;
using System.Runtime.CompilerServices;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;

public class ArrangeColumnViewsHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private ArrangeColumnViewsViewModel qemUddcMi21;

	[CompilerGenerated]
	private ArrangeColumnViewsWindow S48UdpcXveW;

	[CompilerGenerated]
	private ArrangeColumnViewsAction qOwUdtIZrYh = ArrangeColumnViewsAction.Execute;

	private static object zeih1Kw6ATyv2XFTTh8X;

	public ArrangeColumnViewsViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return qemUddcMi21;
		}
		[CompilerGenerated]
		set
		{
			qemUddcMi21 = value;
		}
	}

	public ArrangeColumnViewsWindow Window
	{
		[CompilerGenerated]
		get
		{
			return S48UdpcXveW;
		}
		[CompilerGenerated]
		set
		{
			S48UdpcXveW = value;
		}
	}

	public ArrangeColumnViewsAction Action
	{
		[CompilerGenerated]
		get
		{
			return qOwUdtIZrYh;
		}
		[CompilerGenerated]
		set
		{
			qOwUdtIZrYh = value;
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
			if (Action != ArrangeColumnViewsAction.PickRegion)
			{
				if (Action != ArrangeColumnViewsAction.RefreshPatterns)
				{
					if (Action != ArrangeColumnViewsAction.Execute)
					{
						return;
					}
					if (ViewModel.HasLayoutRegion)
					{
						using (TransactionGroup transactionGroup = new TransactionGroup(activeUIDocument.Document, "Arrange Column Views to Sheets"))
						{
							transactionGroup.Start();
							new ColumnViewArrangerService(activeUIDocument.Document).ao8UpnCyACT(ViewModel, ViewModel.Pick1, ViewModel.Pick2);
							transactionGroup.Assimilate();
						}
						ViewModel.PickStatus = "Đã dàn trang các Mặt cắt Cột thành công.";
					}
					else
					{
						TaskDialog.Show("Thông báo", "Vui lòng chọn Khung tên (TitleBlock), chọn Sheet có khung tên hoặc Pick vùng bố trí.");
					}
				}
				else
				{
					ViewModel.N6hUttvXSJA();
					ViewModel.PickStatus = "Đã áp dụng mẫu nhận diện tên View.";
				}
				return;
			}
			Window.Hide();
			SelectionPromptBanner.Show("CHỌN VÙNG BỐ TRÍ CỘT", "Chọn góc trên bên trái, sau đó chọn góc dưới bên phải", "Nhấn ESC để hủy");
			try
			{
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
			TaskDialog.Show("Error", "Lỗi khi chạy Arrange Column Views:\n" + ex2.Message);
		}
		finally
		{
			Window.Show();
			Window.Activate();
			if (Action == ArrangeColumnViewsAction.PickRegion)
			{
				((DispatcherObject)Window).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
				{
					Window.BMZLVROKUER();
				}), (DispatcherPriority)6, Array.Empty<object>());
			}
		}
	}

	public string GetName()
	{
		return "ArrangeColumnViewsHandler";
	}

	[CompilerGenerated]
	private void UPxUdYeWRI8()
	{
		Window.BMZLVROKUER();
	}

	internal static bool MvSk60w6FmyNECmUyZTT()
	{
		return zeih1Kw6ATyv2XFTTh8X == null;
	}
}
