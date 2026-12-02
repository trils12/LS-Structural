using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Estimation.Quantity;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "ScanFoundations", Text = "Quét Móng", Tooltip = "Quét và hiển thị thông số các móng được chọn (có gộp nhóm).", Panel = "Du Toan", Order = 40)]
public class ScanFoundationsCommand : IExternalCommand
{
	private sealed class ln4DBFZkqB9WJbjr8JLp : ISelectionFilter
	{
		internal static object Jtcte3Xab6ClQG9361sC;

		public bool AllowElement(Element element_0)
		{
			Category category = element_0.Category;
			if (category == null)
			{
				return false;
			}
			return category.Id?.bqynAg4Pog4() == -2001300;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool t2F4EuXavY3gvaObFEfB()
		{
			return Jtcte3Xab6ClQG9361sC == null;
		}
	}

	internal static object TV7pG7w3EZsLHEtFMk5P;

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
				SelectionPromptBanner.Show("QUÉT MÓNG DỰ TOÁN", "Quét chọn các đối tượng móng cần tính toán", "Nhấn ESC hoặc Finish để hoàn tất");
				source = uIDocument.Selection.PickObjects(ObjectType.Element, new ln4DBFZkqB9WJbjr8JLp(), "Vui long chon cac doi tuong mong");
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
			if (list.Count != 0)
			{
				ScanFoundationsWindow scanFoundationsWindow2 = new ScanFoundationsWindow(application, list);
				WindowOwnerHelper.SetRevitOwner(scanFoundationsWindow2, application);
				scanFoundationsWindow2.ShowDialog();
				return Result.Succeeded;
			}
			TaskDialog.Show("HT-Structural", "Khong co mong nao duoc chon.");
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	internal static bool xPvQniw34kPBk5fQAr0u()
	{
		return TV7pG7w3EZsLHEtFMk5P == null;
	}
}
