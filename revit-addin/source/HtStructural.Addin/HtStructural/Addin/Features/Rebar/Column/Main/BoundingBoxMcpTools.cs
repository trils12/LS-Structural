using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class BoundingBoxMcpTools
{
	internal static object SG60NZwgH8q1ARQa7qMX;

	[McpToolAttribute("revit_find_elements_by_bounding_box", "Tim tat ca cac phan tu nam trong vung BoundingBox", "{\"type\":\"object\",\"properties\":{\"min_x\":{\"type\":\"number\"},\"min_y\":{\"type\":\"number\"},\"min_z\":{\"type\":\"number\"},\"max_x\":{\"type\":\"number\"},\"max_y\":{\"type\":\"number\"},\"max_z\":{\"type\":\"number\"}},\"required\":[\"min_x\",\"min_y\",\"min_z\",\"max_x\",\"max_y\",\"max_z\"]}")]
	public static void sDHLzw0fMw1(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			XYZ xYZ = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["min_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["min_y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["min_z"].Value<double>()));
			XYZ xYZ2 = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["max_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["max_y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["max_z"].Value<double>()));
			XYZ minimumPoint = new XYZ(Math.Min(xYZ.X, xYZ2.X), Math.Min(xYZ.Y, xYZ2.Y), Math.Min(xYZ.Z, xYZ2.Z));
			XYZ maximumPoint = new XYZ(Math.Max(xYZ.X, xYZ2.X), Math.Max(xYZ.Y, xYZ2.Y), Math.Max(xYZ.Z, xYZ2.Z));
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(minimumPoint, maximumPoint));
			List<Element> list = new FilteredElementCollector(document_0).WherePasses(filter).WhereElementIsNotElementType().ToList();
			JArray jArray = new JArray();
			foreach (Element item in list)
			{
				jArray.Add(item.Id.Value);
			}
			mcpToolResult_0.Data["elementIds"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tim Element: " + ex.Message;
		}
	}

	internal static bool fe2tmYwgUNpJUkxloOdi()
	{
		return SG60NZwgH8q1ARQa7qMX == null;
	}
}
