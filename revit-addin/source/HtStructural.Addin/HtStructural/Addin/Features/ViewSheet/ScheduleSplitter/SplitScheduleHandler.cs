using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.ViewSheet.ScheduleSplitter;

public class SplitScheduleHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private SplitScheduleViewModel D5ALeCP3hxJ;

	[CompilerGenerated]
	private SplitScheduleWindow fNDLeiKyAPg;

	[CompilerGenerated]
	private SplitScheduleAction AMWLeeBW2Dv = SplitScheduleAction.Execute;

	internal static object CxpPbxw2sCLX2cShFUHL;

	public SplitScheduleViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return D5ALeCP3hxJ;
		}
		[CompilerGenerated]
		set
		{
			D5ALeCP3hxJ = value;
		}
	}

	public SplitScheduleWindow Window
	{
		[CompilerGenerated]
		get
		{
			return fNDLeiKyAPg;
		}
		[CompilerGenerated]
		set
		{
			fNDLeiKyAPg = value;
		}
	}

	public SplitScheduleAction Action
	{
		[CompilerGenerated]
		get
		{
			return AMWLeeBW2Dv;
		}
		[CompilerGenerated]
		set
		{
			AMWLeeBW2Dv = value;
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
			if (Action != SplitScheduleAction.PickRegion)
			{
				if (Action != SplitScheduleAction.Execute)
				{
					return;
				}
				if (ViewModel.HasPickedRegion)
				{
					using (Transaction transaction = new Transaction(activeUIDocument.Document, "Split Schedule to Sheets"))
					{
						transaction.Start();
						new ScheduleSplitterService(activeUIDocument.Document).qRgLe9AGN80(ViewModel, ViewModel.Pick1, ViewModel.Pick2);
						transaction.Commit();
					}
					TaskDialog.Show("Thông báo", "Đã chia Bảng thống kê thành công!");
				}
				else
				{
					TaskDialog.Show("Thông báo", "Vui lòng Pick vùng bố trí trước.");
				}
			}
			else
			{
				Window.Hide();
				ViewModel.Pick1 = activeUIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Intersections, "Chọn góc trên cùng bên trái của vùng bố trí");
				ViewModel.Pick2 = activeUIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Intersections, "Chọn góc dưới cùng bên phải của vùng bố trí");
				ViewModel.HasPickedRegion = true;
				double num = Math.Abs(ViewModel.Pick1.X - ViewModel.Pick2.X);
				double num2 = Math.Abs(ViewModel.Pick1.Y - ViewModel.Pick2.Y);
				int value = (int)(num * 304.8);
				int value2 = (int)(num2 * 304.8);
				ViewModel.PickStatus = $"Đã chọn vùng: {value}x{value2} mm";
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Error", "Lỗi khi chạy Split Schedule:\n" + ex2.Message);
		}
		finally
		{
			Window.Show();
		}
	}

	public string GetName()
	{
		return "SplitScheduleHandler";
	}

	internal static bool dT11Trw2H4h9ZoquNdXL()
	{
		return CxpPbxw2sCLX2cShFUHL == null;
	}
}
