using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Estimation.Quantity;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Commands;

[RibbonCommandAttribute(Name = "ScanColumns", Text = "Quét Cột", Tooltip = "Quét và hiển thị thông số các cột được chọn (có gộp nhóm).", Panel = "Du Toan", Order = 30)]
[Transaction(TransactionMode.Manual)]
public class ScanColumnsCommand : IExternalCommand
{
	private sealed class sKgouoZkOOUCGlYlTuiG : ISelectionFilter
	{
		internal static object iVW4PuXa3nq45Sx5aT8j;

		public bool AllowElement(Element element_0)
		{
			Category category = element_0.Category;
			if (category != null)
			{
				return category.Id?.bqynAg4Pog4() == -2001330;
			}
			return false;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool gwDLBRXaZ1DQWdI6C8UQ()
		{
			return iVW4PuXa3nq45Sx5aT8j == null;
		}
	}

	private static object PP16Zmw3gBkmASfXpmEd;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		UIApplication application = externalCommandData_0.Application;
		try
		{
			UIDocument uIDocument = application.ActiveUIDocument ?? throw new System.InvalidOperationException("No active document.");
			IList<Reference> source;
			try
			{
				SelectionPromptBanner.Show("QUÉT CỘT DỰ TOÁN", "Quét chọn các đối tượng cột cần tính toán", "Nhấn ESC hoặc Finish để hoàn tất");
				source = uIDocument.Selection.PickObjects(ObjectType.Element, new sKgouoZkOOUCGlYlTuiG(), "Vui long chon cac doi tuong cot");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			List<ElementId> list = source.Select((Reference r) => r.ElementId).Distinct().ToList();
			if (list.Count == 0)
			{
				TaskDialog.Show("HT-Structural", "Khong co cot nao duoc chon.");
				return Result.Cancelled;
			}
			ScanColumnsWindow scanColumnsWindow2 = new ScanColumnsWindow(application, list);
			WindowOwnerHelper.SetRevitOwner(scanColumnsWindow2, application);
			scanColumnsWindow2.ShowDialog();
			return Result.Succeeded;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	internal static bool A7J16ww3aiAByowX2x5b()
	{
		return PP16Zmw3gBkmASfXpmEd == null;
	}
}
