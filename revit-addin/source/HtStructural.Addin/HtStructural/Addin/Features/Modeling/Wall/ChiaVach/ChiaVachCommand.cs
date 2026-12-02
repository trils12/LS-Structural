using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.Wall.ChiaVach;

using Wall = Autodesk.Revit.DB.Wall;

[Transaction(TransactionMode.Manual)]
public class ChiaVachCommand : IExternalCommand
{
	private class L2A2fqJGTm8Le7a3yVlF : ISelectionFilter
	{
		private static object plAVGCfsvYhlKs8xg2Ti;

		public bool AllowElement(Element element_0)
		{
			if (element_0 == null || element_0.Category == null)
			{
				return false;
			}
			return element_0.Category.BuiltInCategory == BuiltInCategory.OST_Walls;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool kr2m7sfsBEkdSvYLg88i()
		{
			return plAVGCfsvYhlKs8xg2Ti == null;
		}
	}

	private static object wkRGYAQQjX7BCi5qkKYB;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIApplication application = externalCommandData_0.Application;
				UIDocument activeUIDocument = application.ActiveUIDocument;
				Document T03JGZw7Yxl = activeUIDocument.Document;
				ChiaVachViewModel chiaVachViewModel = new ChiaVachViewModel();
				ChiaVachWindow chiaVachWindow = new ChiaVachWindow(chiaVachViewModel);
				WindowOwnerHelper.SetRevitOwner(chiaVachWindow, application);
				chiaVachWindow.ShowDialog();
				if (!chiaVachViewModel.IsConfirmed)
				{
					return Result.Cancelled;
				}
				IList<Reference> list;
				try
				{
					SelectionPromptBanner.Show("CHIA VÁCH - CHỌN VÁCH CẦN CHIA", "Quét chọn các Vách (Wall) muốn chia trên màn hình, sau đó nhấn FINISH trên thanh Ribbon để hoàn tất", "Nhấn ESC để hủy bỏ");
					list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new L2A2fqJGTm8Le7a3yVlF(), "Chon cac vach can chia (nhan Finish de hoan tat)");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					return Result.Cancelled;
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
				if (list == null || list.Count == 0)
				{
					TaskDialog.Show("Thong bao", "Khong co vach nao duoc chon.");
					return Result.Cancelled;
				}
				List<Wall> list2 = list.Select((Reference r) => T03JGZw7Yxl.GetElement(r) as Wall).Where((Wall w) =>
				{
					if (w == null || !(w.Location is LocationCurve locationCurve))
					{
						return false;
					}
					return locationCurve.Curve is Line || locationCurve.Curve is Arc;
				}).ToList();
				if (list2.Count == 0)
				{
					TaskDialog.Show("Thong bao", "Khong co vach nao hop le (chi ho tro vach thang hoac vach cong don gian).");
					return Result.Cancelled;
				}
				ChiaVachOptions w1kxQqlhTBkbIsrR2PNC_ = chiaVachViewModel.wCKlh8YuSJw();
				ChiaVachResult chiaVachResult2 = ChiaVachService.cjNlhG7d7Bg(T03JGZw7Yxl, list2, w1kxQqlhTBkbIsrR2PNC_);
				string text = $"Hoan thanh!\n- Vach da xu ly: {chiaVachResult2.TotalWallsProcessed}\n- Doan vach moi tao: {chiaVachResult2.TotalSegmentsCreated}\n- Vach goc da xoa: {chiaVachResult2.TotalWallsDeleted}";
				if (chiaVachResult2.Errors.Count > 0)
				{
					text += $"\n- So loi phat sinh: {chiaVachResult2.Errors.Count}\nXem log loi: {string.Join("\n", chiaVachResult2.Errors.Take(5))}";
					if (chiaVachResult2.Errors.Count > 5)
					{
						text += "\n...";
					}
				}
				TaskDialog.Show("Ket qua chia vach", text);
				return Result.Succeeded;
			}
			catch (Exception ex2)
			{
				string_0 = ex2.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool dqM26TQQNWhxvaWmoQT2()
	{
		return wkRGYAQQjX7BCi5qkKYB == null;
	}
}
