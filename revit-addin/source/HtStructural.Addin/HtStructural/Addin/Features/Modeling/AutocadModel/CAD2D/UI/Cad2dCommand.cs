using System;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

[Transaction(TransactionMode.Manual)]
public sealed class Cad2dCommand : IExternalCommand
{
	private static Cad2dManager TyFcfZGgQss;

	private static CadRevitBridge u7acfPZej8R;

	private static object tO4sX4rseymYHJwDL1aG;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		Document document = externalCommandData_0.Application.ActiveUIDocument?.Document;
		if (document == null || document.IsFamilyDocument)
		{
			string_0 = "Mo Revit project truoc khi dung CAD2D.";
			return Result.Cancelled;
		}
		try
		{
			if (TyFcfZGgQss != null && TyFcfZGgQss.IsLoaded)
			{
				if (u7acfPZej8R.EwocIuxvbU4(document))
				{
					TyFcfZGgQss.Show();
					TyFcfZGgQss.Activate();
					return Result.Succeeded;
				}
				if (TyFcfZGgQss.IsBusy)
				{
					string_0 = "CAD2D dang xu ly document khac.";
					return Result.Cancelled;
				}
				TyFcfZGgQss.Close();
			}
			u7acfPZej8R = new CadRevitBridge(document);
			Cad2dProjectSnapshot dzuiGjcIrghWOlL1KEBb_ = u7acfPZej8R.o6acIqlP3XM();
			TyFcfZGgQss = new Cad2dManager(new Cad2dViewModel(u7acfPZej8R, dzuiGjcIrghWOlL1KEBb_, new AcadCoreConsoleEngine()), u7acfPZej8R);
			new WindowInteropHelper(TyFcfZGgQss).Owner = externalCommandData_0.Application.MainWindowHandle;
			TyFcfZGgQss.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			u7acfPZej8R?.Dispose();
			string_0 = ex.Message;
			Cad2dLogger.wD7cIVSCmgl(ex.ToString());
			return Result.Failed;
		}
	}

	internal static bool GuDS7rrslEufL7lvO10c()
	{
		return tO4sX4rseymYHJwDL1aG == null;
	}
}
