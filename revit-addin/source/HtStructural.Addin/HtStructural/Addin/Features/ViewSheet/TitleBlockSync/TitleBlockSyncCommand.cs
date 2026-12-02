using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.ViewSheet.TitleBlockSync;

[Transaction(TransactionMode.Manual)]
public class TitleBlockSyncCommand : IExternalCommand
{
	internal static object rRgfLxwXECjIhbmx87iO;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		Document document = externalCommandData_0.Application.ActiveUIDocument.Document;
		try
		{
			if (TitleBlockSyncService.LJCLLY8PV32(document).Count == 0)
			{
				TaskDialog.Show("Thông báo", "Không tìm thấy khung tên nào trong dự án.");
				return Result.Cancelled;
			}
			TitleBlockSyncWindow ofEPZSNpYw6 = new TitleBlockSyncWindow();
			TitleBlockSyncViewModel dataContext = new TitleBlockSyncViewModel(document, () =>
			{
				ofEPZSNpYw6.Close();
			});
			ofEPZSNpYw6.DataContext = dataContext;
			ofEPZSNpYw6.ShowDialog();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool SY9tBQwX4hHwOiZ9eh3y()
	{
		return rRgfLxwXECjIhbmx87iO == null;
	}
}
