using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Selection.CategoryAppearance;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "CategoryAppearance", Text = "Category Appearance", Tooltip = "Gán độ trong suốt và gán màu cho đối tượng theo Category trong View hiện tại.", Panel = "Select", Order = 80)]
public class CategoryAppearanceCommand : IExternalCommand
{
	private static object TMRUCdwRXqHOv9qUfoo1;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
				if (activeUIDocument == null || activeUIDocument.Document == null)
				{
					string_0 = "No active document.";
					return Result.Cancelled;
				}
				CategoryAppearanceWindow categoryAppearanceWindow = new CategoryAppearanceWindow(externalCommandData_0.Application)
				{
					WindowStartupLocation = WindowStartupLocation.CenterScreen
				};
				nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
				if (mainWindowHandle != IntPtr.Zero)
				{
					new WindowInteropHelper(categoryAppearanceWindow).Owner = mainWindowHandle;
				}
				categoryAppearanceWindow.ShowDialog();
				return Result.Succeeded;
			}
			catch (Exception ex)
			{
				string_0 = ex.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool fAbNyOwR0ePePSNmqeVD()
	{
		return TMRUCdwRXqHOv9qUfoo1 == null;
	}
}
