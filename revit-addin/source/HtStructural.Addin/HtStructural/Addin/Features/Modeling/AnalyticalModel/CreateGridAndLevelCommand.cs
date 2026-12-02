#define TRACE
using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using HtStructural.Addin.Features.Modeling.GridLevel;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "CreateGridAndLevel", Text = "Tạo Lưới & Level", Tooltip = "Tạo lưới và level với quy tắc đặt tên tùy chỉnh", Panel = "Create", Order = 2)]
[Transaction(TransactionMode.Manual)]
public class CreateGridAndLevelCommand : IExternalCommand
{
	private static object ojM70hwZ6L6454KEV2Qf;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				string qHGZAeLYpER = "E:\\00_HT Structural";
				string fJgZAl2Qn1Q = Path.Combine(qHGZAeLYpER, $"CreateGridAndLevelCommand_{DateTime.Now:yyyyMMdd_HHmmss}.log");
				P6EU3J8TkYh("=== CreateGridAndLevelCommand Execute() called ===");
				UIApplication uIApplication = externalCommandData_0?.Application;
				P6EU3J8TkYh("UIApplication: " + ((uIApplication != null) ? "OK" : "NULL"));
				UIDocument uIDocument = uIApplication?.ActiveUIDocument;
				P6EU3J8TkYh("UIDocument: " + ((uIDocument == null) ? "NULL" : "OK"));
				if (uIDocument == null)
				{
					string_0 = Strings.Common_Msg_NoDocOpen;
					P6EU3J8TkYh("ERROR: " + string_0);
					TaskDialog.Show(Strings.Common_Dialog_Error, string_0);
					return Result.Cancelled;
				}
				P6EU3J8TkYh("Creating window...");
				CreateGridAndLevelWindow createGridAndLevelWindow = new CreateGridAndLevelWindow(uIDocument)
				{
					WindowStartupLocation = WindowStartupLocation.CenterScreen
				};
				P6EU3J8TkYh("Window created successfully");
				P6EU3J8TkYh("Setting Revit owner...");
				WindowOwnerHelper.SetRevitOwner(createGridAndLevelWindow, uIApplication);
				P6EU3J8TkYh("Revit owner set");
				P6EU3J8TkYh("Showing dialog...");
				createGridAndLevelWindow.ShowDialog();
				P6EU3J8TkYh("Dialog closed");
				P6EU3J8TkYh("=== Execute() completed successfully ===");
				return Result.Succeeded;
				void P6EU3J8TkYh(string value)
				{
					try
					{
						string text3 = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {value}";
						Trace.WriteLine(text3);
						if (Directory.Exists(qHGZAeLYpER))
						{
							File.AppendAllText(fJgZAl2Qn1Q, text3 + Environment.NewLine, Encoding.UTF8);
						}
					}
					catch
					{
					}
				}
			}
			catch (Exception ex)
			{
				string text = "E:\\00_HT Structural";
				string path = Path.Combine(text, $"CreateGridAndLevelCommand_ERROR_{DateTime.Now:yyyyMMdd_HHmmss}.log");
				try
				{
					if (Directory.Exists(text))
					{
						string text2 = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] ERROR: {ex.Message}\n{ex.StackTrace}\n";
						if (ex.InnerException != null)
						{
							text2 += $"Inner Exception: {ex.InnerException.Message}\n{ex.InnerException.StackTrace}\n";
						}
						File.WriteAllText(path, text2, Encoding.UTF8);
					}
				}
				catch
				{
				}
				Trace.WriteLine("[CreateGridAndLevelCommand] Error: " + ex.Message + "\n" + ex.StackTrace);
				string_0 = ex.Message;
				TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool p2F3MLwZrJEJGOqqvrhQ()
	{
		return ojM70hwZ6L6454KEV2Qf == null;
	}
}
