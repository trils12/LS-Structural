using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Parameter.CopyParameter;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Panel = "Parameter", Name = "Copy Parameter", Text = "Copy Parameter", Tooltip = "Copy values between parameters for a selected category")]
[Transaction(TransactionMode.Manual)]
public class CopyParameterCommand : IExternalCommand
{
	private static object mRNRKIwZIOVrKi3G32Sn;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIApplication application = externalCommandData_0.Application;
			CopyParameterWindow copyParameterWindow2 = new CopyParameterWindow(application)
			{
				WindowStartupLocation = WindowStartupLocation.CenterScreen
			};
			WindowOwnerHelper.SetRevitOwner(copyParameterWindow2, application);
			copyParameterWindow2.ShowDialog();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool PSjE7cwZyfPr4mTFqKDn()
	{
		return mRNRKIwZIOVrKi3G32Sn == null;
	}
}
