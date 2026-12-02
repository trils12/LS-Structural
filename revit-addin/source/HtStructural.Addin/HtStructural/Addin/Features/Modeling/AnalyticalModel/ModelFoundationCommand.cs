using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.Foundation.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "ModelFoundation", Text = "Model Foundation", Tooltip = "Đặt móng - cọc tự động.", Panel = "Model", Order = 20)]
[Transaction(TransactionMode.Manual)]
public class ModelFoundationCommand : IExternalCommand
{
	internal static object Ow2HhbwZh9TXQGcL33KV;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIDocument uIDocument = externalCommandData_0?.Application?.ActiveUIDocument;
				if (uIDocument == null)
				{
					string_0 = Strings.Common_Msg_NoDocOpen;
					return Result.Cancelled;
				}
				ModelFoundationWindow modelFoundationWindow = new ModelFoundationWindow(uIDocument);
				new WindowInteropHelper(modelFoundationWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
				modelFoundationWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
				modelFoundationWindow.Show();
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

	internal static bool JvhCBMwZwrTpR0Xdp3wY()
	{
		return Ow2HhbwZh9TXQGcL33KV == null;
	}
}
