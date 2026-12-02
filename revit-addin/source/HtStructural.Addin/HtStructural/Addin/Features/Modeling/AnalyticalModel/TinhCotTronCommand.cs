using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTron;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
public class TinhCotTronCommand : IExternalCommand
{
	private static TinhCotTronWindow QwZmCOqJX9g;

	private static object tEEdIa6RIDa4JVDlv01p;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			if (QwZmCOqJX9g == null || !QwZmCOqJX9g.IsVisible)
			{
				QwZmCOqJX9g = new TinhCotTronWindow(new TinhCotTronViewModel(externalCommandData_0.Application.ActiveUIDocument.Document));
				new WindowInteropHelper(QwZmCOqJX9g).Owner = Process.GetCurrentProcess().MainWindowHandle;
				QwZmCOqJX9g.Show();
				return Result.Succeeded;
			}
			QwZmCOqJX9g.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool wa0nXJ6RyNWa4QKOgH0J()
	{
		return tEEdIa6RIDa4JVDlv01p == null;
	}
}
