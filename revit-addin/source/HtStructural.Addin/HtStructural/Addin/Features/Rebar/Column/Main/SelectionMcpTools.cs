using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class SelectionMcpTools
{
	internal static object NVS4SSwqyPL7NwwHiua9;

	[McpToolAttribute("revit_get_selection", "Lay ID cua cac doi tuong dang duoc chon trong Revit", "{\"type\":\"object\",\"properties\":{}}")]
	private void c0RLp6MIZSj(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		ICollection<ElementId> elementIds = uiapplication_0.ActiveUIDocument.Selection.GetElementIds();
		JArray jArray = new JArray();
		foreach (ElementId item in elementIds)
		{
			jArray.Add(item.Value);
		}
		mcpToolResult_0.Data["elementIds"] = jArray;
		mcpToolResult_0.Success = true;
	}

	[McpToolAttribute("revit_set_selection", "Thay doi Selection hien tai cua Revit thanh danh sach ID cung cap", "{\"type\":\"object\",\"properties\":{\"elementIds\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}}},\"required\":[\"elementIds\"]}")]
	private void jiyLprYWsx1(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			JArray jArray = jobject_0["elementIds"] as JArray;
			List<ElementId> list = new List<ElementId>();
			if (jArray != null)
			{
				foreach (JToken item in jArray)
				{
					ElementId elementId = new ElementId(item.Value<long>());
					if (document_0.GetElement(elementId) != null)
					{
						list.Add(elementId);
					}
				}
			}
			uiapplication_0.ActiveUIDocument.Selection.SetElementIds(list);
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["message"] = $"Da chon {list.Count} elements.";
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi Set Selection: " + ex.Message;
		}
	}

	internal static bool RUr2gHwqSTqN0pXNQS1F()
	{
		return NVS4SSwqyPL7NwwHiua9 == null;
	}
}
