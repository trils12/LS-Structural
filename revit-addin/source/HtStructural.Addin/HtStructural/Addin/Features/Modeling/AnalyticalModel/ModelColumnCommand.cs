using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "ModelColumn", Text = "Model Column", Tooltip = "Đặt cột tại các giao điểm lưới được chọn.", Panel = "Model", Order = 10)]
[Transaction(TransactionMode.Manual)]
public class ModelColumnCommand : IExternalCommand
{
	internal static object Jr0HYQwZUbPo8YiEbL8W;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIDocument uIDocument = externalCommandData_0?.Application?.ActiveUIDocument;
				if (uIDocument != null)
				{
					ModelColumnWindow modelColumnWindow2 = new ModelColumnWindow(uIDocument);
					modelColumnWindow2.WindowStartupLocation = WindowStartupLocation.CenterScreen;
					modelColumnWindow2.ShowDialog();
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
		return Result.Cancelled;
	}

	internal static bool W0ZQmZwZLXJIIWVC5sqh()
	{
		return Jr0HYQwZUbPo8YiEbL8W == null;
	}
}
