using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "LevelDimension", Text = "Dim Cao Độ", Tooltip = "Tạo kích thước cao độ", Panel = "Dimension", Order = 12)]
public class LevelDimensionCommand : IExternalCommand
{
	private static object Dn53gPw3Ngum8pI32SJP;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
				if (activeUIDocument == null)
				{
					string_0 = Strings.Common_Msg_NoDocOpen;
					return Result.Cancelled;
				}
				new LevelDimensionService(activeUIDocument).Q2lTt2FA3w();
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

	internal static bool blwECWw3cOifUKXcIj4S()
	{
		return Dn53gPw3Ngum8pI32SJP == null;
	}
}
