using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarTypeManager;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "RebarTypeManagerCommand", Text = "Quản Lý Type Thép", Panel = "Rebar", Tooltip = "Tạo nhanh và quản lý danh sách đường kính (RebarBarType) và móc uốn (RebarHookType) chuẩn BIM.")]
public class RebarTypeManagerCommand : IExternalCommand
{
	private static RebarTypeManagerWindow? r3felI8et3O;

	private static ExternalEvent? MYPely56CN0;

	private static RebarTypeManagerHandler? dBtelShyRn9;

	internal static object trtYghQ9cHAWfuNOf22V;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIApplication application = externalCommandData_0.Application;
			if (r3felI8et3O == null || !r3felI8et3O.IsLoaded)
			{
				dBtelShyRn9 = new RebarTypeManagerHandler();
				MYPely56CN0 = ExternalEvent.Create(dBtelShyRn9);
				r3felI8et3O = new RebarTypeManagerWindow(application, dBtelShyRn9, MYPely56CN0);
				WindowOwnerHelper.SetRevitOwner(r3felI8et3O, application);
				r3felI8et3O.Closed += (object? sender, EventArgs e) =>
				{
					r3felI8et3O = null;
					MYPely56CN0?.Dispose();
					MYPely56CN0 = null;
					dBtelShyRn9 = null;
				};
				r3felI8et3O.Show();
				return Result.Succeeded;
			}
			r3felI8et3O.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool y828eIQ9TYgOhJvThmUH()
	{
		return trtYghQ9cHAWfuNOf22V == null;
	}
}
