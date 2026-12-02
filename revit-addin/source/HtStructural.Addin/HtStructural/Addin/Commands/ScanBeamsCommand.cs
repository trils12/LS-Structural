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

[RibbonCommandAttribute(Name = "ScanBeams", Text = "Quét Dầm", Tooltip = "Quét và hiển thị thông số các dầm được chọn.", Panel = "Du Toan", Order = 20)]
[Transaction(TransactionMode.Manual)]
public class ScanBeamsCommand : IExternalCommand
{
	private sealed class CB7hCyZk70YVUp4A3BE1 : ISelectionFilter
	{
		internal static object Jkk9sBXax8WT3i2ZVYhp;

		public bool AllowElement(Element element_0)
		{
			Category category = element_0.Category;
			if (category == null)
			{
				return false;
			}
			return category.Id?.bqynAg4Pog4() == -2001320;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool IZK2n6Xam0bOPCIFRQtQ()
		{
			return Jkk9sBXax8WT3i2ZVYhp == null;
		}
	}

	private static object EtmsSiw37xicvSPahABU;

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
				SelectionPromptBanner.Show("QUÉT DẦM DỰ TOÁN", "Quét chọn các đối tượng dầm cần tính toán", "Nhấn ESC hoặc Finish để hoàn tất");
				source = uIDocument.Selection.PickObjects(ObjectType.Element, new CB7hCyZk70YVUp4A3BE1(), "Vui long chon cac doi tuong dam");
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
				TaskDialog.Show("HT-Structural", "Khong co dam nao duoc chon.");
				return Result.Cancelled;
			}
			ScanBeamsWindow scanBeamsWindow = new ScanBeamsWindow(application, list);
			WindowOwnerHelper.SetRevitOwner(scanBeamsWindow, application);
			scanBeamsWindow.ShowDialog();
			return Result.Succeeded;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	internal static bool YeRBeQw3O6lfTt0sBoiC()
	{
		return EtmsSiw37xicvSPahABU == null;
	}
}
