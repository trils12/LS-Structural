using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.PdfManager;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public static class PdfExportSupport
{
	public static bool IsSupported(object doc)
	{
		return true;
	}

	public static Dictionary<ElementId, string> yg7LCvDhLsG(Document document_0, List<ViewSheet> list_0, string string_0, PDFExportQualityType pdfexportQualityType_0, ExportPaperFormat exportPaperFormat_0, PageOrientationType pageOrientationType_0, ColorDepthType colorDepthType_0, out string string_1)
	{
		string_1 = string.Empty;
		Dictionary<ElementId, string> result = new Dictionary<ElementId, string>();
		try
		{
			result = PdfExportHelper.EecLCh5qV74(document_0, list_0, string_0, pdfexportQualityType_0, exportPaperFormat_0, pageOrientationType_0, colorDepthType_0, out string_1);
			return result;
		}
		catch (Exception ex)
		{
			string_1 = ex.Message;
			return result;
		}
	}
}
