using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Regeneration(RegenerationOption.Manual)]
[RibbonCommandAttribute(Name = "SteelProfileLibraryCommand", Text = "Thư viện\nProfile", Tooltip = "Tạo tiết diện, nạp Type Dầm/Cột thép và xuất Profile RFA", Panel = "Steel", Order = 31)]
[Transaction(TransactionMode.Manual)]
public class SteelProfileLibraryCommand : IExternalCommand
{
	internal static object xMOR2yQDArt0onArfMD8;

	static SteelProfileLibraryCommand()
	{
		CsiAssemblyLoader.Initialize();
	}

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		CsiAssemblyLoader.Initialize();
		try
		{
			if (externalCommandData_0.Application.ActiveUIDocument == null)
			{
				string_0 = "Vui lòng mở một dự án Revit trước khi chạy công cụ.";
				return Result.Failed;
			}
			new SteelProfileLibraryWindow(externalCommandData_0.Application).Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = "Lỗi khởi chạy Thư viện Profile: " + ex.Message;
			return Result.Failed;
		}
	}

	internal static bool h92OTIQDFvccqwGnBMCu()
	{
		return xMOR2yQDArt0onArfMD8 == null;
	}
}
