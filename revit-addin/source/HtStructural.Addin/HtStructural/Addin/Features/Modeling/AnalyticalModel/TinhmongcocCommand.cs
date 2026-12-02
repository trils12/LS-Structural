using System;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Windows;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
public class TinhmongcocCommand : IExternalCommand
{
	private static TinhmongcocWindow mn99YNTY71Z;

	private static object Hnt9XD6UFk3Ln5wWlXsr;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			if (mn99YNTY71Z == null)
			{
				mn99YNTY71Z = new TinhmongcocWindow(new TinhmongcocViewModel());
				new WindowInteropHelper(mn99YNTY71Z).Owner = ComponentManager.ApplicationWindow;
				mn99YNTY71Z.Show();
			}
			else
			{
				if (mn99YNTY71Z.WindowState == WindowState.Minimized)
				{
					mn99YNTY71Z.WindowState = WindowState.Normal;
				}
				mn99YNTY71Z.Activate();
			}
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	public static void qWn9Yj5kBDC()
	{
		mn99YNTY71Z = null;
	}

	internal static bool rXd8X36UY9q8Qpoe6EK3()
	{
		return Hnt9XD6UFk3Ln5wWlXsr == null;
	}
}
