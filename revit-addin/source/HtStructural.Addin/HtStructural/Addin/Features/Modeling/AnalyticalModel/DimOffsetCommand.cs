using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Annotation.Dimension.Offset;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "DimOffset", Text = "Offset Dim", Tooltip = "Tự động di chuyển text dim", Panel = "Dimension", Order = 15)]
public class DimOffsetCommand : IExternalCommand
{
	private static DimOffsetWindow? vQlUcpv4JuW;

	private static object AfeM55w33sVT6w0alBdV;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIApplication application = externalCommandData_0.Application;
			if (application.ActiveUIDocument != null)
			{
				if (vQlUcpv4JuW == null || !vQlUcpv4JuW.IsLoaded)
				{
					DimOffsetHandler dimOffsetHandler = new DimOffsetHandler();
					ExternalEvent nAUZkuPpw6g = ExternalEvent.Create(dimOffsetHandler);
					vQlUcpv4JuW = new DimOffsetWindow(application, dimOffsetHandler, nAUZkuPpw6g)
					{
						WindowStartupLocation = WindowStartupLocation.CenterScreen
					};
					nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
					new WindowInteropHelper(vQlUcpv4JuW).Owner = mainWindowHandle;
					vQlUcpv4JuW.Closed += (object? sender, EventArgs e) =>
					{
						vQlUcpv4JuW = null;
						nAUZkuPpw6g?.Dispose();
					};
					vQlUcpv4JuW.Show();
					return Result.Succeeded;
				}
				vQlUcpv4JuW.Activate();
				return Result.Succeeded;
			}
			string_0 = Strings.Common_Msg_NoDocOpen;
			return Result.Cancelled;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool hgcu4nw3Z2cN8dLGdi70()
	{
		return AfeM55w33sVT6w0alBdV == null;
	}
}
