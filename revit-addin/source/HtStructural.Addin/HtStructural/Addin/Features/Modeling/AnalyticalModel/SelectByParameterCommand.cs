using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Selection.SelectElementByParameter;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Panel = "Select", Name = "Chọn Element theo Parameter", Text = "Chọn Element theo Parameter", Tooltip = "Chọn đối tượng theo giá trị Parameter")]
public class SelectByParameterCommand : IExternalCommand
{
	private static SelectElementByParameterWindow lgCUJJY8BI0;

	private static object ROiBTBwR5ZWFTwKH4Z24;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIApplication application = externalCommandData_0.Application;
				if (lgCUJJY8BI0 == null || !lgCUJJY8BI0.IsLoaded)
				{
					SelectElementByParameterHandler selectElementByParameterHandler = new SelectElementByParameterHandler();
					ExternalEvent FZVZzjU5yPS = ExternalEvent.Create(selectElementByParameterHandler);
					lgCUJJY8BI0 = new SelectElementByParameterWindow(application, selectElementByParameterHandler, FZVZzjU5yPS)
					{
						WindowStartupLocation = WindowStartupLocation.CenterScreen
					};
					WindowOwnerHelper.SetRevitOwner(lgCUJJY8BI0, application);
					lgCUJJY8BI0.Closed += (object? sender, EventArgs e) =>
					{
						lgCUJJY8BI0 = null;
						FZVZzjU5yPS?.Dispose();
					};
					lgCUJJY8BI0.Show();
					return Result.Succeeded;
				}
				lgCUJJY8BI0.Activate();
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

	internal static bool TJgGoowRudgDEyOvix76()
	{
		return ROiBTBwR5ZWFTwKH4Z24 == null;
	}
}
