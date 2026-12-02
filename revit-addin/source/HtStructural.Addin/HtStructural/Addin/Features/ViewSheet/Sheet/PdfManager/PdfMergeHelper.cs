using System;
using System.Collections.Generic;
using System.IO;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.PdfManager;

public static class PdfMergeHelper
{
	internal static object I12cBaw0UseVWLyR1HeT;

	public static bool N15LCR3t2dP(List<PdfSheetEntry> list_0, string string_0, bool bool_0, out string string_1)
	{
		string_1 = string.Empty;
		try
		{
			using (PdfDocument pdfDocument = new PdfDocument())
			{
				pdfDocument.Info.Title = "Ho So Ban Ve";
				pdfDocument.Info.Creator = "HT Structural PDF Manager";
				int num = 0;
				foreach (PdfSheetEntry item in list_0)
				{
					if (string.IsNullOrEmpty(item.FilePath) || !File.Exists(item.FilePath))
					{
						continue;
					}
					using PdfDocument pdfDocument2 = PdfReader.Open(item.FilePath, PdfDocumentOpenMode.Import);
					int pageCount = pdfDocument2.PageCount;
					if (pageCount == 0)
					{
						continue;
					}
					PdfPage pdfPage = null;
					for (int i = 0; i < pageCount; i++)
					{
						PdfPage page = pdfDocument2.Pages[i];
						PdfPage pdfPage2 = pdfDocument.AddPage(page);
						if (i == 0)
						{
							pdfPage = pdfPage2;
						}
					}
					if (bool_0 && pdfPage != null && !string.IsNullOrEmpty(item.BookmarkName))
					{
						try
						{
							pdfDocument.Outlines.Add(item.BookmarkName, pdfPage, opened: true);
						}
						catch (Exception)
						{
						}
					}
					num += pageCount;
				}
				if (pdfDocument.PageCount == 0)
				{
					string_1 = "Danh sach file gop rong hoac khong co trang nao hop le.";
					return false;
				}
				pdfDocument.Save(string_0);
			}
			return true;
		}
		catch (Exception ex2)
		{
			string_1 = ex2.Message;
			return false;
		}
	}

	public static int hylLCJs4LGV(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0) && File.Exists(string_0))
		{
			try
			{
				using PdfDocument pdfDocument = PdfReader.Open(string_0, PdfDocumentOpenMode.ReadOnly);
				return pdfDocument.PageCount;
			}
			catch
			{
				return 0;
			}
		}
		return 0;
	}

	internal static bool vTwOR7w0LlV5pTdMfiEF()
	{
		return I12cBaw0UseVWLyR1HeT == null;
	}
}
