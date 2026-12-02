using System;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Windows;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongCocRobot;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
public class TinhMongCocRobotCommand : IExternalCommand
{
	private static TinhMongCocRobotWindow QdR91EPQ1jq;

	internal static object qn3IdX6sCHc20FBIXkHy;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			if (QdR91EPQ1jq == null)
			{
				QdR91EPQ1jq = new TinhMongCocRobotWindow(new TinhMongCocRobotViewModel());
				new WindowInteropHelper(QdR91EPQ1jq).Owner = ComponentManager.ApplicationWindow;
				QdR91EPQ1jq.Show();
			}
			else
			{
				if (QdR91EPQ1jq.WindowState == WindowState.Minimized)
				{
					QdR91EPQ1jq.WindowState = WindowState.Normal;
				}
				QdR91EPQ1jq.Activate();
			}
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	public static void JOW91KLuOeh()
	{
		QdR91EPQ1jq = null;
	}

	internal static bool q1qBwm6sijLSm1LdeG8Q()
	{
		return qn3IdX6sCHc20FBIXkHy == null;
	}
}
