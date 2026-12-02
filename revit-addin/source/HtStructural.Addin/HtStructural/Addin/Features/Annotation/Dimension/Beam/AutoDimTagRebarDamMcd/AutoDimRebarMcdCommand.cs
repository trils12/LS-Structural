using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

[Transaction(TransactionMode.Manual)]
public class AutoDimRebarMcdCommand : IExternalCommand
{
	internal static object RkJpT5whIKHyrw4ygu5G;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			try
			{
				List<FamilyInstance> list_ = new List<FamilyInstance>();
				AutoDimRebarMcdWindow autoDimRebarMcdWindow = new AutoDimRebarMcdWindow(new AutoDimRebarMcdViewModel(activeUIDocument, list_)
				{
					IsAutoDetectMode = true
				});
				new WindowInteropHelper(autoDimRebarMcdWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
				autoDimRebarMcdWindow.Show();
				return Result.Succeeded;
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	internal static bool lXAVNlwhy8keuYKac8lg()
	{
		return RkJpT5whIKHyrw4ygu5G == null;
	}
}
