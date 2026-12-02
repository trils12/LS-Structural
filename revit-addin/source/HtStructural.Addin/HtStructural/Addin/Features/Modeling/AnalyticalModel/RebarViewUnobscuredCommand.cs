using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Utility.ViewUnobscured;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "RebarViewUnobscured", Text = "Hiển Thị Thép 3D", Tooltip = "Bật tắt hiện thị thép nổi 3D (View Unobscured) theo category host", Panel = "Rebar", Order = 100)]
[Transaction(TransactionMode.Manual)]
public class RebarViewUnobscuredCommand : IExternalCommand
{
	internal static object pEDCiOwR3abgd8pNThGD;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				string_0 = Strings.Common_Msg_NoDocOpen;
				return Result.Cancelled;
			}
			RebarViewUnobscuredWindow rebarViewUnobscuredWindow = new RebarViewUnobscuredWindow(activeUIDocument)
			{
				WindowStartupLocation = WindowStartupLocation.CenterScreen
			};
			nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
			if (mainWindowHandle != IntPtr.Zero)
			{
				new WindowInteropHelper(rebarViewUnobscuredWindow).Owner = mainWindowHandle;
			}
			rebarViewUnobscuredWindow.ShowDialog();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool GpLixrwRZNm6sSlg6KeS()
	{
		return pEDCiOwR3abgd8pNThGD == null;
	}
}
