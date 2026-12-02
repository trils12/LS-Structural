using System;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class ElementTypeMcpTools
{
	internal static object KZX0LHwqTlqZMRc9wewl;

	[McpToolAttribute("revit_change_element_type", "Doi Type (FamilySymbol) cua mot Element (VD: Doi cot 200x200 thanh 300x300)", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"},\"newTypeId\":{\"type\":\"integer\"}},\"required\":[\"elementId\",\"newTypeId\"]}", RequiresTransaction = true)]
	public static void Gc2LYhCYWno(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		int num = jobject_0["elementId"].Value<int>();
		int num2 = jobject_0["newTypeId"].Value<int>();
		Element element = document_0.GetElement(new ElementId(num));
		if (element != null)
		{
			if (document_0.GetElement(new ElementId(num2)) is ElementType)
			{
				try
				{
					element.ChangeTypeId(new ElementId(num2));
					mcpToolResult_0.Data["message"] = "Doi Type thanh cong.";
					mcpToolResult_0.Success = true;
					return;
				}
				catch (Exception ex)
				{
					mcpToolResult_0.Error = "Loi khi doi Type: " + ex.Message;
					return;
				}
			}
			mcpToolResult_0.Error = "newTypeId khong phai la ElementType hop le.";
		}
		else
		{
			mcpToolResult_0.Error = "Khong tim thay Element.";
		}
	}

	[McpToolAttribute("revit_create_family_instance", "Dat mot FamilyInstance moi tai mot diem (VD: Cot, Mong, Dam)", "{\"type\":\"object\",\"properties\":{\"typeId\":{\"type\":\"integer\"},\"levelId\":{\"type\":\"integer\"},\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"}},\"required\":[\"typeId\",\"levelId\",\"x\",\"y\",\"z\"]}", RequiresTransaction = true)]
	public static void HV3LYwdONhQ(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		int num = jobject_0["typeId"].Value<int>();
		int num2 = jobject_0["levelId"].Value<int>();
		double x = McpUnitHelper.oMPLKCxaIFv(jobject_0["x"].Value<double>());
		double y = McpUnitHelper.oMPLKCxaIFv(jobject_0["y"].Value<double>());
		double z = McpUnitHelper.oMPLKCxaIFv(jobject_0["z"].Value<double>());
		if (document_0.GetElement(new ElementId(num)) is FamilySymbol familySymbol)
		{
			if (document_0.GetElement(new ElementId(num2)) is Level level)
			{
				if (!familySymbol.IsActive)
				{
					familySymbol.Activate();
					document_0.Regenerate();
				}
				try
				{
					XYZ location = new XYZ(x, y, z);
					FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(location, familySymbol, level, StructuralType.NonStructural);
					mcpToolResult_0.Data["id"] = familyInstance.Id.Value;
					mcpToolResult_0.Success = true;
					return;
				}
				catch (Exception ex)
				{
					mcpToolResult_0.Error = "Loi khi tao FamilyInstance: " + ex.Message;
					return;
				}
			}
			mcpToolResult_0.Error = "Khong tim thay Level voi levelId.";
		}
		else
		{
			mcpToolResult_0.Error = "Khong tim thay FamilySymbol voi typeId.";
		}
	}

	internal static bool SgbmV1wq3m3OV1RB57Gf()
	{
		return KZX0LHwqTlqZMRc9wewl == null;
	}
}
