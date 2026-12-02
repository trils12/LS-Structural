using System;
using System.Collections.Generic;
using System.IO;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.PdfManager;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

internal static class PdfExportHelper
{
	internal static object yqvYaOw0MtB4yRxM5yXY;

	public static Dictionary<ElementId, string> EecLCh5qV74(Document document_0, List<ViewSheet> list_0, string string_0, PDFExportQualityType pdfexportQualityType_0, ExportPaperFormat exportPaperFormat_0, PageOrientationType pageOrientationType_0, ColorDepthType colorDepthType_0, out string string_1)
	{
		string_1 = string.Empty;
		Dictionary<ElementId, string> dictionary = new Dictionary<ElementId, string>();
		try
		{
			if (!Directory.Exists(string_0))
			{
				Directory.CreateDirectory(string_0);
			}
			using (Transaction transaction = new Transaction(document_0, "Xuat PDF"))
			{
				transaction.Start();
				foreach (ViewSheet item in list_0)
				{
					string text = G7QLCwqTKpJ(item.SheetNumber);
					string text2 = G7QLCwqTKpJ(item.Name);
					string text3 = text + " - " + text2;
					PDFExportOptions pDFExportOptions = new PDFExportOptions();
					pDFExportOptions.Combine = true;
					pDFExportOptions.FileName = text3;
					pDFExportOptions.ExportQuality = pdfexportQualityType_0;
					pDFExportOptions.ColorDepth = colorDepthType_0;
					pDFExportOptions.ZoomType = ZoomType.Zoom;
					pDFExportOptions.ZoomPercentage = 100;
					pDFExportOptions.PaperPlacement = PaperPlacementType.Center;
					pDFExportOptions.HideScopeBoxes = true;
					pDFExportOptions.HideUnreferencedViewTags = true;
					pDFExportOptions.HideCropBoundaries = true;
					pDFExportOptions.AlwaysUseRaster = false;
					pDFExportOptions.PaperFormat = exportPaperFormat_0;
					if (exportPaperFormat_0 != ExportPaperFormat.Default)
					{
						pDFExportOptions.PaperOrientation = pageOrientationType_0;
					}
					if (document_0.Export(string_0, new List<ElementId> { item.Id }, pDFExportOptions))
					{
						string value = Path.Combine(string_0, text3 + ".pdf");
						dictionary[item.Id] = value;
					}
				}
				transaction.Commit();
			}
			if (dictionary.Count != 0)
			{
				if (dictionary.Count < list_0.Count)
				{
					string_1 = $"Chi xuat thanh cong {dictionary.Count}/{list_0.Count} ban ve.";
				}
			}
			else
			{
				string_1 = "Khong xuat duoc bat ky ban ve nao.";
			}
			return dictionary;
		}
		catch (Exception ex)
		{
			string_1 = ex.Message;
			return dictionary;
		}
	}

	private static string G7QLCwqTKpJ(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return "Unnamed";
		}
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			string_0 = string_0.Replace(oldChar, '_');
		}
		return string_0;
	}

	internal static bool TPmNspw090ceV9m6dCsY()
	{
		return yqvYaOw0MtB4yRxM5yXY == null;
	}
}
