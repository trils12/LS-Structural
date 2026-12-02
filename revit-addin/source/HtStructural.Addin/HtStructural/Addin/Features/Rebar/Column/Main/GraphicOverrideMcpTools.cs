using System;
using System.Linq;
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class GraphicOverrideMcpTools
{
	private static object FIc04cwqDRqbWwMeq6fK;

	[McpToolAttribute("revit_override_graphic_in_view", "Doi mau (Override) cua phan tu tren View (mac dinh Active View) de lam noi bat (RGB 0-255)", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"},\"r\":{\"type\":\"integer\"},\"g\":{\"type\":\"integer\"},\"b\":{\"type\":\"integer\"},\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"},\"viewId\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"}},\"required\":[\"elementId\",\"r\",\"g\",\"b\"]}", RequiresTransaction = true)]
	public static void PkOLYWifTEd(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId elementId = ElementIdCompat.KSInAEUoaV8((jobject_0["elementId"] ?? jobject_0["element_id"]).Value<int>());
			if (document_0.GetElement(elementId) == null)
			{
				mcpToolResult_0.Error = "Khong tim thay Element.";
				return;
			}
			View view = McpUnitHelper.kqXLKeHpk57(jobject_0, document_0);
			if (view == null)
			{
				mcpToolResult_0.Error = "Khong tim thay View muc tieu.";
				return;
			}
			byte red = jobject_0["r"].Value<byte>();
			byte green = jobject_0["g"].Value<byte>();
			byte blue = jobject_0["b"].Value<byte>();
			Color color = new Color(red, green, blue);
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			overrideGraphicSettings.SetProjectionLineColor(color);
			overrideGraphicSettings.SetCutLineColor(color);
			FillPatternElement fillPatternElement = new FilteredElementCollector(document_0).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement x) => x.GetFillPattern().IsSolidFill);
			if (fillPatternElement != null)
			{
				overrideGraphicSettings.SetSurfaceForegroundPatternId(fillPatternElement.Id);
				overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
				overrideGraphicSettings.SetCutForegroundPatternId(fillPatternElement.Id);
				overrideGraphicSettings.SetCutForegroundPatternColor(color);
			}
			view.SetElementOverrides(elementId, overrideGraphicSettings);
			mcpToolResult_0.Data["message"] = "Doi mau thanh cong.";
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi doi mau: " + ex.Message;
		}
	}

	internal static bool jmiAYPwqbTYtD6vvD2Hn()
	{
		return FIc04cwqDRqbWwMeq6fK == null;
	}
}
