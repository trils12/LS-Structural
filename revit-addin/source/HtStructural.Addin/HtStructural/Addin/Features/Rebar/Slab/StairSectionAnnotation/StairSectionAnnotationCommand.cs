using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Slab.StairSectionAnnotation;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "StairSectionAnnotationCommand", Text = "Dim/Tag MC Thang", Tooltip = "Ghi kích thước, cao độ và tag thép cho mặt cắt cầu thang đã có cốt thép", Panel = "Rebar", Order = 66)]
public sealed class StairSectionAnnotationCommand : IExternalCommand
{
	private class cL7qUwROrAfEULDA8G3p : ISelectionFilter
	{
		private readonly HashSet<long> mnCROXG2lwQ;

		internal static object VJp2wG2Be7pG3RMIwyMd;

		public cL7qUwROrAfEULDA8G3p(HashSet<long> hashSet_1)
		{
			mnCROXG2lwQ = hashSet_1;
		}

		public bool AllowElement(Element element_0)
		{
			if (element_0 == null)
			{
				return false;
			}
			if (mnCROXG2lwQ != null && mnCROXG2lwQ.Count > 0 && mnCROXG2lwQ.Contains(element_0.Id.bqynAg4Pog4()))
			{
				return true;
			}
			return FP6iERkshSV(element_0);
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return true;
		}

		internal static bool anFyBa2BlqQbJuYeYBw8()
		{
			return VJp2wG2Be7pG3RMIwyMd == null;
		}
	}

	internal static object mRDbmVQLdGhSFBTHJYSc;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication uIApplication = externalCommandData_0?.Application;
		UIDocument uIDocument = uIApplication?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		ViewSection viewSection = uIDocument?.ActiveView as ViewSection;
		if (document == null || viewSection == null || viewSection.IsTemplate)
		{
			TaskDialog.Show("HT Structural", "Hãy mở View mặt cắt cầu thang đã có thép rồi chạy lại lệnh.");
			return Result.Cancelled;
		}
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				Element element = OviiEPb1RGo(uIDocument, viewSection);
				if (element == null)
				{
					return Result.Cancelled;
				}
				StairSectionAnnotationWindow stairSectionAnnotationWindow2 = new StairSectionAnnotationWindow(document, element);
				WindowOwnerHelper.SetRevitOwner(stairSectionAnnotationWindow2, uIApplication);
				if (stairSectionAnnotationWindow2.ShowDialog() == true && stairSectionAnnotationWindow2.Settings != null)
				{
					StairSectionAnnotator stairSectionAnnotator2 = new StairSectionAnnotator(document);
					StairAnnotationResult stairAnnotationResult2;
					using (Transaction transaction = new Transaction(document, "HT - Dim Tag mặt cắt cầu thang"))
					{
						transaction.Start();
						stairAnnotationResult2 = stairSectionAnnotator2.gjDi4rZlsk5(viewSection, element, stairSectionAnnotationWindow2.Settings);
						if (transaction.Commit() != TransactionStatus.Committed)
						{
							throw new System.InvalidOperationException("Revit không commit được ghi chú cầu thang.");
						}
					}
					stairSectionAnnotator2.f6xi46eDKb0(viewSection, stairAnnotationResult2);
					string text = ((stairAnnotationResult2.Warnings.Count == 0) ? string.Empty : ("\n\nCảnh báo:\n- " + string.Join("\n- ", stairAnnotationResult2.Warnings.Take(6))));
					TaskDialog.Show("HT Structural", string.Format(CultureInfo.CurrentCulture, "Đã xử lý bản thang '{0}' với {1} thanh thép trong '{2}'.\nDim: {3} | Cao độ: {4} | Tag thép: {5} | Ghi chú: {6}{7}", element.Name, stairAnnotationResult2.RebarCount, viewSection.Name, stairAnnotationResult2.DimensionCount, stairAnnotationResult2.SpotElevationCount, stairAnnotationResult2.RebarTagCount, stairAnnotationResult2.TextNoteCount, text));
					return Result.Succeeded;
				}
				return Result.Cancelled;
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			catch (Exception ex2)
			{
				string_0 = ex2.Message;
				TaskDialog.Show("HT Structural - Lỗi", ex2.Message);
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	private static Element OviiEPb1RGo(UIDocument uidocument_0, Element element_0)
	{
		Document document = uidocument_0.Document;
		HashSet<long> IiFROfcfm7G = new HashSet<long>(from num in new FilteredElementCollector(document, element_0.Id).OfClass(typeof(Rebar)).Cast<Rebar>().Where(StairSectionAnnotator.XwYioTghGdd)
				.Select((Func<Rebar, long>)((Rebar rebar) => rebar.GetHostId().bqynAg4Pog4()))
			where num > 0L
			select num);
		ICollection<ElementId> elementIds = uidocument_0.Selection.GetElementIds();
		if (elementIds != null && elementIds.Count > 0)
		{
			Element element = elementIds.Where((ElementId elementId_) => IiFROfcfm7G.Contains(elementId_.bqynAg4Pog4())).Select(document.GetElement).FirstOrDefault((Element element4) => element4 != null);
			if (element != null)
			{
				return element;
			}
			foreach (ElementId item in elementIds)
			{
				Element element2 = document.GetElement(item);
				if (element2 != null && FP6iERkshSV(element2))
				{
					return element2;
				}
			}
		}
		if (IiFROfcfm7G.Count == 1)
		{
			long id = IiFROfcfm7G.First();
			Element element3 = document.GetElement(new ElementId(id));
			if (element3 != null)
			{
				return element3;
			}
		}
		try
		{
			SelectionPromptBanner.Show("CHỌN BẢN THANG", "Click chọn bản thang hoặc bản sàn cần ghi chú mặt cắt", "Nhấn ESC để hủy");
			Reference reference = uidocument_0.Selection.PickObject(ObjectType.Element, new cL7qUwROrAfEULDA8G3p(IiFROfcfm7G), "Vui lòng click chọn bản thang cần ghi chú mặt cắt...");
			if (reference != null && reference.ElementId != ElementId.InvalidElementId)
			{
				return document.GetElement(reference.ElementId);
			}
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
		return null;
	}

	private static bool FP6iERkshSV(Element element_0)
	{
		if (element_0 == null)
		{
			return false;
		}
		if (!(element_0 is FamilyInstance { Symbol: { Family: var family } }) || family?.Name?.StartsWith("HT_Stair", StringComparison.OrdinalIgnoreCase) != true)
		{
			long num = (element_0.Category?.Id?.bqynAg4Pog4()).GetValueOrDefault();
			if (num == -2000120L || num == -2000032L)
			{
				return true;
			}
			return num == -2000151L;
		}
		return true;
	}

	internal static bool iV48loQLpIef9qmc0IyP()
	{
		return mRDbmVQLdGhSFBTHJYSc == null;
	}
}
