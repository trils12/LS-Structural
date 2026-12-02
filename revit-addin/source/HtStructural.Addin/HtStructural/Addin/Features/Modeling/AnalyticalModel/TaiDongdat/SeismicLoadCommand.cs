using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

[Transaction(TransactionMode.Manual)]
public class SeismicLoadCommand : IExternalCommand
{
	private static SeismicLoadWindow? whBxxQvLXJF;

	internal static object nqRhUO6iDYyx8n9cEQOd;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			if (whBxxQvLXJF == null || !whBxxQvLXJF.IsLoaded)
			{
				whBxxQvLXJF = new SeismicLoadWindow
				{
					DataContext = new SeismicLoadViewModel()
				};
				new WindowInteropHelper(whBxxQvLXJF).Owner = Process.GetCurrentProcess().MainWindowHandle;
				whBxxQvLXJF.Show();
				return Result.Succeeded;
			}
			whBxxQvLXJF.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool DH5x8C6ibv2D7hLwiUtc()
	{
		return nqRhUO6iDYyx8n9cEQOd == null;
	}
}
