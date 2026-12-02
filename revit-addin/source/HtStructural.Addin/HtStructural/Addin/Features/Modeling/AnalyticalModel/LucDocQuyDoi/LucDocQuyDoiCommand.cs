using System;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;

[Transaction(TransactionMode.Manual)]
public class LucDocQuyDoiCommand : IExternalCommand
{
	private static SeismicCheckWindow ficN3gdv6fd;

	internal static object blxCd96EUBbVeOyIKeyJ;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (ficN3gdv6fd != null && ficN3gdv6fd.IsVisible)
			{
				ficN3gdv6fd.Activate();
				return Result.Succeeded;
			}
			ficN3gdv6fd = new SeismicCheckWindow(new SeismicCheckViewModel());
			new WindowInteropHelper(ficN3gdv6fd).Owner = externalCommandData_0.Application.MainWindowHandle;
			ficN3gdv6fd.Closed += (object? sender, EventArgs e) =>
			{
				ficN3gdv6fd = null;
			};
			ficN3gdv6fd.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool IFmsBD6ELRtWBIH3THID()
	{
		return blxCd96EUBbVeOyIKeyJ == null;
	}
}
