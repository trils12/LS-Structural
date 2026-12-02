using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Marks;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "AssignColumnMarks", Text = "Đánh Tên Cột", Tooltip = "Tự động đánh tên (Mark) cho cột theo nhóm vị trí và tiết diện.", Panel = "Danh So", Order = 20)]
public class AssignColumnMarksCommand : IExternalCommand
{
	internal static object RuvYsFwPPqsugI3O5UuM;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIApplication application = externalCommandData_0.Application;
				if (application.ActiveUIDocument.Document == null)
				{
					return Result.Failed;
				}
				AssignColumnMarksWindow o7TrMBs6WmqjtKYW73n3 = new AssignColumnMarksWindow(new AssignColumnMarksViewModel(application));
				WindowOwnerHelper.SetRevitOwner(o7TrMBs6WmqjtKYW73n3, application);
				o7TrMBs6WmqjtKYW73n3.ShowDialog();
				return Result.Succeeded;
			}
			catch (Exception ex)
			{
				string_0 = ex.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool dGKL6ewPRHK0pbWLsxMT()
	{
		return RuvYsFwPPqsugI3O5UuM == null;
	}
}
