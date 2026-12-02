using System;
using System.IO;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public static class ActiveViewImageExporter
{
	internal static object MvYeiHw1BklTTIWRM0et;

	public static string? Je7L7HbhJPE(Document document_0)
	{
		if (document_0 == null || document_0.ActiveView == null)
		{
			return null;
		}
		string tempPath = Path.GetTempPath();
		string text = Path.Combine(tempPath, "HtAi_Viewport_" + Guid.NewGuid().ToString("N"));
		try
		{
			ImageExportOptions options = new ImageExportOptions
			{
				ZoomType = ZoomFitType.FitToPage,
				PixelSize = 1024,
				ImageResolution = ImageResolution.DPI_150,
				ExportRange = ExportRange.CurrentView,
				FilePath = text,
				HLRandWFViewsFileType = ImageFileType.PNG,
				ShadowViewsFileType = ImageFileType.PNG
			};
			document_0.ExportImage(options);
			string[] files = Directory.GetFiles(tempPath, Path.GetFileName(text) + "*");
			if (files.Length == 0)
			{
				return null;
			}
			string result = Convert.ToBase64String(File.ReadAllBytes(files[0]));
			string[] array = files;
			foreach (string path in array)
			{
				try
				{
					File.Delete(path);
				}
				catch
				{
				}
			}
			return result;
		}
		catch
		{
			return null;
		}
	}

	internal static bool KCxaZ5w1Gs5ve7xXVyUB()
	{
		return MvYeiHw1BklTTIWRM0et == null;
	}
}
