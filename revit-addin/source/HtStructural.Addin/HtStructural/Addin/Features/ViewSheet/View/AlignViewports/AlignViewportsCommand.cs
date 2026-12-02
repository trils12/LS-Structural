using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.ViewSheet.View.AlignViewports;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

[RibbonCommandAttribute(Name = "AlignViewports", Text = "Căn chỉnh Viewport", Tooltip = "Căn chỉnh các viewport trên sheet và điều chỉnh vị trí tiêu đề.\nChọn viewport trong Revit rồi click nút căn chỉnh.", Panel = "View", Order = 43)]
[Transaction(TransactionMode.Manual)]
public class AlignViewportsCommand : IExternalCommand
{
	private static AlignViewportsWindow htJUDVgJOZ0;

	private static AlignViewportsEventHandler XYiUDndBIpM;

	private static ExternalEvent hR8UDsqlAJC;

	internal static object zGT5DHwJmKwtXliqc7yY;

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
				string_0 = "No active document.";
				return Result.Cancelled;
			}
			if (activeUIDocument.ActiveView is ViewSheet)
			{
				if (htJUDVgJOZ0 == null || !htJUDVgJOZ0.IsVisible)
				{
					XYiUDndBIpM = new AlignViewportsEventHandler();
					hR8UDsqlAJC = ExternalEvent.Create(XYiUDndBIpM);
					htJUDVgJOZ0 = new AlignViewportsWindow(hR8UDsqlAJC, XYiUDndBIpM)
					{
						WindowStartupLocation = WindowStartupLocation.CenterScreen,
						Topmost = true
					};
					htJUDVgJOZ0.Closed += (object? sender, EventArgs e) =>
					{
						hR8UDsqlAJC = null;
						XYiUDndBIpM = null;
						htJUDVgJOZ0 = null;
					};
					htJUDVgJOZ0.Show();
					return Result.Succeeded;
				}
				htJUDVgJOZ0.Activate();
				return Result.Succeeded;
			}
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseOpenSheet);
			return Result.Cancelled;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool aUBHYPwJjqLGlUi5Cpq5()
	{
		return zGT5DHwJmKwtXliqc7yY == null;
	}
}
