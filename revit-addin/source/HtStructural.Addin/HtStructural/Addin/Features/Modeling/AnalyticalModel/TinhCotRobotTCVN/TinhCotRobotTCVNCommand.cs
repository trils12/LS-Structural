using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotRobotTCVN;

[Transaction(TransactionMode.Manual)]
public class TinhCotRobotTCVNCommand : IExternalCommand
{
	private static TinhCotRobotTCVNWindow mCEmGFdYlZG;

	internal static object QqKnVi6b4sooWeHaRvvd;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (mCEmGFdYlZG == null || !mCEmGFdYlZG.IsVisible)
			{
				mCEmGFdYlZG = new TinhCotRobotTCVNWindow(new TinhCotRobotTCVNViewModel(externalCommandData_0.Application.ActiveUIDocument.Document));
				new WindowInteropHelper(mCEmGFdYlZG).Owner = Process.GetCurrentProcess().MainWindowHandle;
				mCEmGFdYlZG.Show();
				return Result.Succeeded;
			}
			mCEmGFdYlZG.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool uYVAWA6boAJGsFviQQqP()
	{
		return QqKnVi6b4sooWeHaRvvd == null;
	}
}
