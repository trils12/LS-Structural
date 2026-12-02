using System;
using System.Windows.Forms;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class CreateGuideExcelTemplateCommand : IExternalCommand
{
	internal static object w0mQZxwREsTdS7BRC0l3;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "Excel Files (*.xlsx)|*.xlsx",
					FileName = "HuongDan.xlsx",
					Title = "Lưu file Excel Template"
				};
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					GuideExcelService.vQRseGQjykH(saveFileDialog.FileName);
					Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Completed, "Đã tạo file Excel template:\n" + saveFileDialog.FileName + "\n\nBạn có thể mở file này và điền thông tin video vào các cột:\n- Video Title: Tên video\n- Video URL: Link YouTube\n- Video Description: Mô tả chi tiết\n\nSau đó copy file này vào thư mục Data trong bộ cài.");
				}
				return Result.Succeeded;
			}
			catch (Exception ex)
			{
				string_0 = ex.Message;
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool LbSvn6wR4qAaJmAgvIS7()
	{
		return w0mQZxwREsTdS7BRC0l3 == null;
	}
}
