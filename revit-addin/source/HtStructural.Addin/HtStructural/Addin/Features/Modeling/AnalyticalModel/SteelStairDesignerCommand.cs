using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelStair.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SteelStairDesignerCommand", Text = "Cầu thang thép", Tooltip = "Thiết kế và dựng mô hình cầu thang thép thoát hiểm nhiều tầng", Tab = "LSTool-3D", Panel = "Steel", Order = 32)]
[Regeneration(RegenerationOption.Manual)]
public sealed class SteelStairDesignerCommand : IExternalCommand
{
	private static object Gkq0TbQDWi2XDdWStZVf;

	static SteelStairDesignerCommand()
	{
		CsiAssemblyLoader.Initialize();
	}

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIApplication application = externalCommandData_0.Application;
			if (application?.ActiveUIDocument?.Document != null)
			{
				new SteelStairDesignerWindow(application, JVoetdThV4q(application.ActiveUIDocument)).Show();
				return Result.Succeeded;
			}
			string_0 = "Vui lòng mở một Project Revit trước khi chạy công cụ.";
			return Result.Failed;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	private static string JVoetdThV4q(UIDocument uidocument_0)
	{
		try
		{
			foreach (ElementId elementId in uidocument_0.Selection.GetElementIds())
			{
				string text = uidocument_0.Document.GetElement(elementId)?.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.AsString();
				if (string.IsNullOrEmpty(text) || !text.StartsWith("HT_STEEL_STAIR|", StringComparison.Ordinal))
				{
					continue;
				}
				string text2 = text.Substring("HT_STEEL_STAIR|".Length);
				int num = text2.IndexOf('|');
				return (num > 0) ? text2.Substring(0, num) : text2;
			}
		}
		catch
		{
		}
		return null;
	}

	internal static bool sUMukvQD8N3f8Kj9rbpy()
	{
		return Gkq0TbQDWi2XDdWStZVf == null;
	}
}
