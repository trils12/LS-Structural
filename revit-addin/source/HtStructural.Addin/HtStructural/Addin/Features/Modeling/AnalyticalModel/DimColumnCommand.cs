using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Annotation.Dimension.Offset;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "DimColumn", Text = "Dim Cột & Vách", Tooltip = "Tạo kích thước định vị Cột và Vách với hệ lưới gần nhất", Panel = "Dimension", Order = 13)]
public class DimColumnCommand : IExternalCommand
{
	internal static object ouWaFYw3HTdLxOt9KpLS;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				string text = new DimColumnService(activeUIDocument).R2r3LYcC2t();
				if (!string.IsNullOrEmpty(text))
				{
					string_0 = text;
					return Result.Failed;
				}
				return Result.Succeeded;
			}
			string_0 = Strings.Common_Msg_NoDocOpen;
			return Result.Cancelled;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool lIIbfCw3UwPeTwbpqfGd()
	{
		return ouWaFYw3HTdLxOt9KpLS == null;
	}
}
