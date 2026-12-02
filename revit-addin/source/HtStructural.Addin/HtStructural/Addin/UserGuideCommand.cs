using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
[RibbonCommandAttribute(Name = "RevitCourse", Text = "Hướng Dẫn SD", Tooltip = "Mở cửa sổ hướng dẫn sử dụng công cụ")]
public class UserGuideCommand : IExternalCommand
{
	internal static object LJ3lhawRknoo9r3gnv39;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
			string text = Path.Combine(directoryName, "VideoPlayer", "HtStructural.VideoPlayer.exe");
			if (!File.Exists(text))
			{
				string fullPath = Path.GetFullPath(Path.Combine(directoryName, "..", "VideoPlayer", "HtStructural.VideoPlayer.exe"));
				if (File.Exists(fullPath))
				{
					text = fullPath;
				}
			}
			string text2 = "";
			if (!File.Exists(text))
			{
				text2 = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(HSCUJ6iahhm("F:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\Features\\Setup\\Help\\RevitCourseCommand.cs")), "..\\..\\HtStructural.VideoPlayer\\bin\\Debug\\net8.0-windows\\HtStructural.VideoPlayer.exe"));
				if (File.Exists(text2))
				{
					text = text2;
				}
			}
			if (File.Exists(text))
			{
				Process.Start(new ProcessStartInfo
				{
					FileName = text,
					UseShellExecute = true
				});
				return Result.Succeeded;
			}
			TaskDialog.Show(Strings.Common_Dialog_Error, "Không tìm thấy ứng dụng Video Player.\n\nĐã thử tìm tại:\n1. " + Path.Combine(directoryName, "VideoPlayer", "HtStructural.VideoPlayer.exe") + "\n2. (Dev) " + text2);
			return Result.Failed;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
			return Result.Failed;
		}
	}

	private static string HSCUJ6iahhm([CallerFilePath] string sourceFilePath = "")
	{
		return sourceFilePath;
	}

	internal static bool GYxKd4wRAyoArobwgODc()
	{
		return LJ3lhawRknoo9r3gnv39 == null;
	}
}
