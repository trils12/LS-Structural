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

namespace HtStructural.Addin.Features.Modeling.Beam.SplitBeam;

[Transaction(TransactionMode.Manual)]
public class SplitBeamCommand : IExternalCommand
{
	private class PndjHjJGXow5gLboqB4h : ISelectionFilter
	{
		private static object nus0ySfHLUkQFjxcfyjn;

		public bool AllowElement(Element element_0)
		{
			if (element_0 != null && element_0.Category != null)
			{
				return element_0.Category.BuiltInCategory == BuiltInCategory.OST_StructuralFraming;
			}
			return false;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool vZMILpfHC2JvodgDhwna()
		{
			return nus0ySfHLUkQFjxcfyjn == null;
		}
	}

	internal static object vDVlKyQ6lUJRWZ6wMewW;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIApplication application = externalCommandData_0.Application;
			UIDocument activeUIDocument = application.ActiveUIDocument;
			Document j2fJG2JHb2q = activeUIDocument.Document;
			SplitBeamViewModel splitBeamViewModel2 = new SplitBeamViewModel();
			SplitBeamWindow splitBeamWindow = new SplitBeamWindow(splitBeamViewModel2);
			WindowOwnerHelper.SetRevitOwner(splitBeamWindow, application);
			splitBeamWindow.ShowDialog();
			if (splitBeamViewModel2.IsConfirmed)
			{
				IList<Reference> list;
				try
				{
					SelectionPromptBanner.Show("CHIA DẦM", "Quét chọn các dầm cần chia theo Lưới/Cột/Vách", "Nhấn ESC hoặc Finish để hoàn tất");
					list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new PndjHjJGXow5gLboqB4h(), "Chon cac dam can chia (nhan Finish de hoan tat)");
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
					TaskDialog.Show("Thong bao", "Khong co dam nao duoc chon.");
					return Result.Cancelled;
				}
				List<FamilyInstance> list2 = (from r in list
					select j2fJG2JHb2q.GetElement(r) as FamilyInstance into b
					where b != null && b.Location is LocationCurve locationCurve && locationCurve.Curve is Line
					select b).ToList();
				if (list2.Count == 0)
				{
					TaskDialog.Show("Thong bao", "Khong co dam hop le (chi ho tro dam thang).");
					return Result.Cancelled;
				}
				SplitBeamOptions r41vihlQGkGAviUP8RFj_ = splitBeamViewModel2.Uc8lQA8xLcp();
				SplitBeamResult splitBeamResult = BeamSplitter.cQJlQfASnRb(j2fJG2JHb2q, list2, r41vihlQGkGAviUP8RFj_);
				string text = $"Hoan thanh!\n- Dam da xu ly: {splitBeamResult.TotalBeamsProcessed}\n- Doan dam moi tao: {splitBeamResult.TotalSegmentsCreated}\n- Dam goc da xoa: {splitBeamResult.TotalBeamsDeleted}\n- Doan du trong cot/vach/mong da bo: {splitBeamResult.TotalRedundantSegmentsRemoved}";
				if (splitBeamResult.Errors.Count > 0)
				{
					text += $"\n- Loi: {splitBeamResult.Errors.Count}";
				}
				TaskDialog.Show("Ket qua chia dam", text);
				return Result.Succeeded;
			}
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	internal static bool qO1N9YQ6M8I2vvt2jiKT()
	{
		return vDVlKyQ6lUJRWZ6wMewW == null;
	}
}
