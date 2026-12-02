using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;

public class ArrangeFoundationViewsHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private ArrangeFoundationViewsViewModel XOaUk4QBOd9;

	[CompilerGenerated]
	private ArrangeFoundationViewsWindow estUkoTNjlV;

	[CompilerGenerated]
	private ArrangeFoundationViewsAction f2LUkk8SCHC = ArrangeFoundationViewsAction.Execute;

	private static object odf1hZwQ7stW525vEcG5;

	public ArrangeFoundationViewsViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return XOaUk4QBOd9;
		}
		[CompilerGenerated]
		set
		{
			XOaUk4QBOd9 = value;
		}
	}

	public ArrangeFoundationViewsWindow Window
	{
		[CompilerGenerated]
		get
		{
			return estUkoTNjlV;
		}
		[CompilerGenerated]
		set
		{
			estUkoTNjlV = value;
		}
	}

	public ArrangeFoundationViewsAction Action
	{
		[CompilerGenerated]
		get
		{
			return f2LUkk8SCHC;
		}
		[CompilerGenerated]
		set
		{
			f2LUkk8SCHC = value;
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
			if (Action != ArrangeFoundationViewsAction.PickRegion)
			{
				if (Action != ArrangeFoundationViewsAction.Execute)
				{
					return;
				}
				if (ViewModel.HasPickedRegion)
				{
					using (TransactionGroup transactionGroup = new TransactionGroup(activeUIDocument.Document, "Arrange Foundation Views to Sheets"))
					{
						transactionGroup.Start();
						new FoundationViewArrangerService(activeUIDocument.Document).LgBUkpM4Gub(ViewModel, ViewModel.Pick1, ViewModel.Pick2);
						transactionGroup.Assimilate();
					}
					ViewModel.PickStatus = "✅ Đã dàn trang các view Móng thành công!";
				}
				else
				{
					ViewModel.PickStatus = "⚠\ufe0f Vui lòng Click '1. Pick Vùng Bố Trí' trước!";
				}
				return;
			}
			Window.Hide();
			SelectionPromptBanner.Show("CHỌN VÙNG BỐ TRÍ MÓNG", "Chọn góc trên bên trái, sau đó chọn góc dưới bên phải", "Nhấn ESC để hủy");
			try
			{
				ViewModel.Pick1 = activeUIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Intersections, "Chọn góc trên cùng bên trái của vùng bố trí");
				ViewModel.Pick2 = activeUIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Intersections, "Chọn góc dưới cùng bên phải của vùng bố trí");
				ViewModel.HasPickedRegion = true;
				double num = Math.Abs(ViewModel.Pick1.X - ViewModel.Pick2.X);
				double num2 = Math.Abs(ViewModel.Pick1.Y - ViewModel.Pick2.Y);
				int value = (int)(num * 304.8);
				int value2 = (int)(num2 * 304.8);
				ViewModel.PickStatus = $"Đã chọn vùng: {value}x{value2} mm";
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Error", "Lỗi khi chạy Arrange Foundation Views:\n" + ex2.Message);
		}
		finally
		{
			Window.Show();
		}
	}

	public string GetName()
	{
		return "ArrangeFoundationViewsHandler";
	}

	internal static bool DgFTv6wQOc6mtdjOwcZA()
	{
		return odf1hZwQ7stW525vEcG5 == null;
	}
}
