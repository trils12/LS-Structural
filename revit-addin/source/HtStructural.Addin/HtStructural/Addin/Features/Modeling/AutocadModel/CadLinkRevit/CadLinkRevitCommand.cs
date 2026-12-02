using System;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadLinkRevit;

[Transaction(TransactionMode.Manual)]
public class CadLinkRevitCommand : IExternalCommand
{
	private static CadLinkRevitWindow qqxcXyHR9fk;

	internal static object UhpSo5rnhjwAe1pnGwOs;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			CadLinkExportFileHelper.Pboc0WXZcMG();
			Document document = externalCommandData_0.Application.ActiveUIDocument?.Document;
			if (document != null)
			{
				if (qqxcXyHR9fk == null || !qqxcXyHR9fk.IsLoaded)
				{
					CadLinkRevitViewModel cadLinkRevitViewModel = new CadLinkRevitViewModel();
					cadLinkRevitViewModel.Initialize(document);
					qqxcXyHR9fk = new CadLinkRevitWindow(cadLinkRevitViewModel);
					nint mainWindowHandle = externalCommandData_0.Application.MainWindowHandle;
					new WindowInteropHelper(qqxcXyHR9fk).Owner = mainWindowHandle;
					qqxcXyHR9fk.Show();
				}
				else
				{
					qqxcXyHR9fk.Focus();
					qqxcXyHR9fk.iKRc094fM5L(document);
				}
				return Result.Succeeded;
			}
			string_0 = "Khong co du an Revit nao dang mo.";
			return Result.Failed;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool FeO81Grnw8UKVfH8tkAn()
	{
		return UhpSo5rnhjwAe1pnGwOs == null;
	}
}
