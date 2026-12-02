#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class ElementParametersMcpTools
{
	private static object CQrlycwqBh0CGHXnqXIj;

	[McpToolAttribute("revit_get_parameters", "Doc thong so cua mot Element", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"}},\"required\":[\"elementId\"]}")]
	private void FewLYugMoxF(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (jobject_0["elementId"] != null)
			{
				ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["elementId"].Value<int>());
				Element element = document_0.GetElement(id);
				if (element == null)
				{
					mcpToolResult_0.Error = "Khong tim thay Element.";
					return;
				}
				JObject jObject = new JObject();
				foreach (Parameter parameter3 in element.Parameters)
				{
					if (!parameter3.HasValue)
					{
						continue;
					}
					string text = parameter3.AsValueString() ?? parameter3.AsString();
					if (text == null)
					{
						switch (parameter3.StorageType)
						{
						case StorageType.ElementId:
							text = parameter3.AsElementId().Value.ToString();
							break;
						case StorageType.Integer:
							text = parameter3.AsInteger().ToString();
							break;
						case StorageType.Double:
							text = parameter3.AsDouble().ToString();
							break;
						}
					}
					jObject[parameter3.Definition.Name] = text;
				}
				if (element is AnalyticalMember element_)
				{
					try
					{
						ElementId elementId = ecXLYqxDfHm(element_, document_0);
						if (elementId != null && elementId != ElementId.InvalidElementId)
						{
							Element element2 = document_0.GetElement(elementId);
							if (element2 != null)
							{
								double num = 0.0;
								if (!(element2.Location is LocationPoint locationPoint))
								{
									Parameter parameter2 = element2.get_Parameter(BuiltInParameter.STRUCTURAL_BEND_DIR_ANGLE);
									if (parameter2 != null && parameter2.HasValue)
									{
										num = parameter2.AsDouble();
									}
								}
								else
								{
									num = locationPoint.Rotation;
								}
								double value = Math.Round(num * 180.0 / Math.PI, 2);
								jObject["Cross-Section Rotation"] = $"{value:0.00}°";
							}
						}
					}
					catch
					{
					}
				}
				mcpToolResult_0.Data["parameters"] = jObject;
				mcpToolResult_0.Data["category"] = element.Category?.Name;
				mcpToolResult_0.Data["name"] = element.Name;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Thieu elementId. Noi dung: " + jobject_0.ToString();
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay thong so: " + ex.Message + "\n" + ex.StackTrace;
		}
	}

	[McpToolAttribute("revit_get_element_parameters", "Doc thong so cua mot Element", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"}},\"required\":[\"elementId\"]}")]
	public static void FSrLY1wCxQW(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		new ElementParametersMcpTools().FewLYugMoxF(jobject_0, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("revit_set_element_parameter", "Ghi thong so vao mot Element", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"},\"paramName\":{\"type\":\"string\"},\"value\":{\"type\":\"string\"}},\"required\":[\"elementId\",\"paramName\",\"value\"]}", RequiresTransaction = true)]
	public static void EjdLY7QsuYB(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		new ElementParametersMcpTools().t54LYOScr3b(jobject_0, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("revit_set_parameter", "Ghi thong so vao mot Element", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"},\"paramName\":{\"type\":\"string\"},\"value\":{\"type\":\"string\"}},\"required\":[\"elementId\",\"paramName\",\"value\"]}", RequiresTransaction = true)]
	private void t54LYOScr3b(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		int num = jobject_0["elementId"].Value<int>();
		string text = jobject_0["paramName"].Value<string>();
		string text2 = jobject_0["value"].Value<string>();
		ElementId id = new ElementId(num);
		Element element = document_0.GetElement(id);
		if (element != null)
		{
			if (element is FloorType floorType)
			{
				switch (text)
				{
				case "Thickness":
				case "Default Thickness":
				case "Default thickness":
					break;
				default:
					goto IL_01a2;
				}
				double num2 = alqLYaHfROk(text2);
				if (!(num2 <= 0.0))
				{
					CompoundStructure compoundStructure = floorType.GetCompoundStructure();
					if (compoundStructure != null)
					{
						int num3 = -1;
						IList<CompoundStructureLayer> layers = compoundStructure.GetLayers();
						for (int i = 0; i < layers.Count; i++)
						{
							if (layers[i].Function == MaterialFunctionAssignment.Structure)
							{
								num3 = i;
								break;
							}
						}
						if (num3 != -1)
						{
							compoundStructure.SetLayerWidth(num3, num2 / 304.8);
							floorType.SetCompoundStructure(compoundStructure);
							mcpToolResult_0.Success = true;
							mcpToolResult_0.Data["message"] = "Set Floor thickness thanh cong qua SetLayerWidth.";
							return;
						}
					}
				}
				goto IL_0081;
			}
			goto IL_01a2;
		}
		mcpToolResult_0.Error = "Khong tim thay Element.";
		return;
		IL_01a2:
		if (element is WallType wallType && text == "Width")
		{
			double num4 = alqLYaHfROk(text2);
			if (num4 > 0.0)
			{
				CompoundStructure compoundStructure2 = wallType.GetCompoundStructure();
				if (compoundStructure2 != null)
				{
					int num5 = -1;
					IList<CompoundStructureLayer> layers2 = compoundStructure2.GetLayers();
					for (int j = 0; j < layers2.Count; j++)
					{
						if (layers2[j].Function == MaterialFunctionAssignment.Structure)
						{
							num5 = j;
							break;
						}
					}
					if (num5 != -1)
					{
						compoundStructure2.SetLayerWidth(num5, num4 / 304.8);
						wallType.SetCompoundStructure(compoundStructure2);
						mcpToolResult_0.Success = true;
						mcpToolResult_0.Data["message"] = "Set Wall width thanh cong qua SetLayerWidth.";
						return;
					}
				}
			}
		}
		goto IL_0081;
		IL_0081:
		if (text == "Material" || text == "Structural Material")
		{
			ElementId elementId = FVOLYKV7fBs(document_0, text2);
			if (elementId != ElementId.InvalidElementId)
			{
				if (!(element is FloorType floorType2))
				{
					if (!(element is WallType wallType2))
					{
						Parameter parameter = element.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM) ?? element.LookupParameter(text);
						if (parameter != null && !parameter.IsReadOnly && parameter.Set(elementId))
						{
							mcpToolResult_0.Success = true;
							mcpToolResult_0.Data["message"] = "Set Structural Material " + text2 + " thanh cong.";
							return;
						}
					}
					else
					{
						CompoundStructure compoundStructure3 = wallType2.GetCompoundStructure();
						if (compoundStructure3 != null)
						{
							int num6 = -1;
							IList<CompoundStructureLayer> layers3 = compoundStructure3.GetLayers();
							for (int k = 0; k < layers3.Count; k++)
							{
								if (layers3[k].Function == MaterialFunctionAssignment.Structure)
								{
									num6 = k;
									break;
								}
							}
							if (num6 != -1)
							{
								compoundStructure3.SetMaterialId(num6, elementId);
								wallType2.SetCompoundStructure(compoundStructure3);
								mcpToolResult_0.Success = true;
								mcpToolResult_0.Data["message"] = "Set Wall material thanh cong.";
								return;
							}
						}
					}
				}
				else
				{
					CompoundStructure compoundStructure4 = floorType2.GetCompoundStructure();
					if (compoundStructure4 != null)
					{
						int num7 = -1;
						IList<CompoundStructureLayer> layers4 = compoundStructure4.GetLayers();
						for (int l = 0; l < layers4.Count; l++)
						{
							if (layers4[l].Function == MaterialFunctionAssignment.Structure)
							{
								num7 = l;
								break;
							}
						}
						if (num7 != -1)
						{
							compoundStructure4.SetMaterialId(num7, elementId);
							floorType2.SetCompoundStructure(compoundStructure4);
							mcpToolResult_0.Success = true;
							mcpToolResult_0.Data["message"] = "Set Floor material thanh cong.";
							return;
						}
					}
				}
			}
		}
		Parameter parameter2 = element.LookupParameter(text);
		if (parameter2 == null && text == "Thickness")
		{
			parameter2 = element.LookupParameter("Default Thickness") ?? element.LookupParameter("Default thickness");
		}
		if (parameter2 != null)
		{
			if (parameter2.IsReadOnly)
			{
				mcpToolResult_0.Error = "Parameter '" + text + "' la Read-Only.";
				return;
			}
			bool flag = false;
			if (parameter2.StorageType != StorageType.String && parameter2.StorageType != StorageType.ElementId)
			{
				try
				{
					flag = parameter2.SetValueString(text2);
				}
				catch
				{
				}
			}
			if (!flag)
			{
				switch (parameter2.StorageType)
				{
				case StorageType.ElementId:
				{
					if (long.TryParse(text2, out var result3))
					{
						flag = parameter2.Set(new ElementId(result3));
					}
					break;
				}
				case StorageType.String:
					flag = parameter2.Set(text2);
					break;
				case StorageType.Integer:
				{
					if (int.TryParse(text2, out var result2))
					{
						flag = parameter2.Set(result2);
					}
					break;
				}
				case StorageType.Double:
				{
					if (double.TryParse(text2, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
					{
						flag = parameter2.Set(result);
					}
					break;
				}
				}
			}
			if (flag)
			{
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["message"] = "Set parameter thanh cong.";
			}
			else
			{
				mcpToolResult_0.Error = "Khong the set parameter bang gia tri cung cap.";
			}
		}
		else
		{
			mcpToolResult_0.Error = "Khong tim thay Parameter '" + text + "'.";
		}
	}

	private ElementId ecXLYqxDfHm(Element element_0, Document document_0)
	{
		try
		{
			Type type = typeof(Element).Assembly.GetType("Autodesk.Revit.DB.Structure.AnalyticalToPhysicalAssociationManager") ?? typeof(Rebar).Assembly.GetType("Autodesk.Revit.DB.Structure.AnalyticalToPhysicalAssociationManager");
			if (type != null)
			{
				MethodInfo method = type.GetMethod("GetAnalyticalToPhysicalAssociationManager", new Type[1] { typeof(Document) });
				if (method != null)
				{
					object obj = method.Invoke(null, new object[1] { document_0 });
					if (obj != null)
					{
						MethodInfo method2 = type.GetMethod("GetAssociatedElementIds", new Type[1] { typeof(ElementId) });
						if (method2 != null && method2.Invoke(obj, new object[1] { element_0.Id }) is ICollection<ElementId> { Count: >0 } collection)
						{
							return collection.First();
						}
					}
				}
			}
			MethodInfo method3 = element_0.GetType().GetMethod("GetAssociatedElementId");
			if (method3 != null && method3.Invoke(element_0, null) is ElementId elementId && elementId != ElementId.InvalidElementId)
			{
				return elementId;
			}
			if (element_0 is AnalyticalMember analyticalMember)
			{
				Curve curve = analyticalMember.GetCurve();
				if (curve != null)
				{
					XYZ xyz_ = curve.Evaluate(0.5, normalized: true);
					Parameter parameter = ((Element)analyticalMember).get_Parameter(BuiltInParameter.ANALYTICAL_ELEMENT_STRUCTURAL_ROLE);
					BuiltInCategory builtInCategory_ = ((parameter != null && parameter.AsInteger() == 1) ? BuiltInCategory.OST_StructuralColumns : BuiltInCategory.OST_StructuralFraming);
					Element element = Kc6LYgoudby(document_0, xyz_, builtInCategory_);
					if (element != null)
					{
						return element.Id;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("Loi GetPhysicalIdRelation: " + ex.Message);
		}
		return ElementId.InvalidElementId;
	}

	private static Element Kc6LYgoudby(Document document_0, XYZ xyz_0, BuiltInCategory builtInCategory_0)
	{
		try
		{
			double num = 0.5;
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(new XYZ(xyz_0.X - num, xyz_0.Y - num, xyz_0.Z - num), new XYZ(xyz_0.X + num, xyz_0.Y + num, xyz_0.Z + num)));
			IList<Element> list = new FilteredElementCollector(document_0).OfCategory(builtInCategory_0).WhereElementIsNotElementType().WherePasses(filter)
				.ToElements();
			if (list.Count > 0)
			{
				return list[0];
			}
		}
		catch
		{
		}
		return null;
	}

	private static double alqLYaHfROk(string string_0)
	{
		if (!double.TryParse(string_0.Replace("mm", "").Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			return 0.0;
		}
		return result;
	}

	private static ElementId FVOLYKV7fBs(Document document_0, string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			try
			{
				IList<Element> source = new FilteredElementCollector(document_0).OfClass(typeof(Material)).ToElements();
				Element element = source.FirstOrDefault((Element m) => m.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
				if (element != null)
				{
					return element.Id;
				}
				element = source.FirstOrDefault((Element m) => m.Name.ToLower().Contains(string_0.ToLower()));
				if (element != null)
				{
					return element.Id;
				}
				element = source.FirstOrDefault((Element m) => m.Name.ToLower().Contains("concrete") || m.Name.ToLower().Contains("be tong") || m.Name.ToLower().Contains("bê tông"));
				if (element != null)
				{
					return element.Id;
				}
			}
			catch
			{
			}
			return ElementId.InvalidElementId;
		}
		return ElementId.InvalidElementId;
	}

	private static bool VByLYEBLjfE(object object_1)
	{
		try
		{
			if (((APIObject)object_1).IsReadOnly)
			{
				return false;
			}
			if (((Parameter)object_1).Id.bqynAg4Pog4() > 0)
			{
				return true;
			}
			if (((Parameter)object_1).Definition is InternalDefinition { BuiltInParameter: var builtInParameter })
			{
				switch (builtInParameter)
				{
				case BuiltInParameter.ALL_MODEL_IMAGE:
				case BuiltInParameter.ALL_MODEL_MODEL:
				case BuiltInParameter.ALL_MODEL_MANUFACTURER:
				case BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS:
				case BuiltInParameter.ALL_MODEL_TYPE_COMMENTS:
				case BuiltInParameter.ALL_MODEL_URL:
				case BuiltInParameter.ALL_MODEL_DESCRIPTION:
				case BuiltInParameter.SYMBOL_NAME_PARAM:
				case BuiltInParameter.DOOR_COST:
				case BuiltInParameter.DOOR_NUMBER:
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	[McpToolAttribute("revit_get_element_all_parameters", "Lay toan bo parameters co cau truc va kieu du lieu day du cua mot Element", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"}},\"required\":[\"elementId\"]}")]
	private void eBbLY4glB1G(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["elementId"].Value<int>());
			Element element = document_0.GetElement(id);
			if (element == null)
			{
				mcpToolResult_0.Error = "Khong tim thay Element.";
				return;
			}
			JObject jObject = new JObject();
			foreach (Parameter parameter in element.Parameters)
			{
				if (!parameter.HasValue)
				{
					continue;
				}
				string name = parameter.Definition.Name;
				if (!VByLYEBLjfE(parameter) || name == "Image")
				{
					continue;
				}
				JObject jObject2 = new JObject();
				jObject2["storageType"] = parameter.StorageType.ToString();
				jObject2["isReadOnly"] = parameter.IsReadOnly;
				if (parameter.StorageType != StorageType.Integer)
				{
					if (parameter.StorageType != StorageType.Double)
					{
						if (parameter.StorageType != StorageType.String)
						{
							if (parameter.StorageType == StorageType.ElementId)
							{
								jObject2["value"] = parameter.AsElementId().Value;
							}
						}
						else
						{
							jObject2["value"] = parameter.AsString();
						}
					}
					else
					{
						jObject2["value"] = parameter.AsDouble();
					}
				}
				else
				{
					jObject2["value"] = parameter.AsInteger();
				}
				jObject[name] = jObject2;
			}
			mcpToolResult_0.Data["parameters"] = jObject;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay parameters: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_set_element_parameters", "Gan toan bo parameters hop le tu JSON vao mot Element", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"},\"parameters\":{\"type\":\"object\"}},\"required\":[\"elementId\",\"parameters\"]}", RequiresTransaction = true)]
	private void cEYLYoOdw17(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int int_ = jobject_0["elementId"].Value<int>();
			if (jobject_0["parameters"] is JObject jObject)
			{
				ElementId id = ElementIdCompat.KSInAEUoaV8(int_);
				Element element = document_0.GetElement(id);
				if (element != null)
				{
					int num = 0;
					foreach (KeyValuePair<string, JToken> item in jObject)
					{
						string key = item.Key;
						if (!(item.Value is JObject jObject2))
						{
							continue;
						}
						JToken? jToken = jObject2["isReadOnly"];
						if (jToken != null && jToken.Value<bool>())
						{
							continue;
						}
						Parameter parameter = element.LookupParameter(key);
						if (parameter == null || parameter.IsReadOnly || !VByLYEBLjfE(parameter))
						{
							continue;
						}
						JToken? jToken2 = jObject2["storageType"];
						string text = ((jToken2 == null) ? null : jToken2.Value<string>());
						JToken jToken3 = jObject2["value"];
						if (jToken3 == null || jToken3.Type == JTokenType.Null)
						{
							continue;
						}
						bool flag = false;
						try
						{
							switch (text)
							{
							case "Double":
								flag = parameter.Set(jToken3.Value<double>());
								break;
							case "String":
								flag = parameter.Set(jToken3.Value<string>());
								break;
							case "ElementId":
							{
								ElementId value = ElementIdCompat.KSInAEUoaV8(jToken3.Value<int>());
								flag = parameter.Set(value);
								break;
							}
							case "Integer":
								flag = parameter.Set(jToken3.Value<int>());
								break;
							}
						}
						catch
						{
						}
						if (flag)
						{
							num++;
						}
					}
					mcpToolResult_0.Data["success_count"] = num;
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Error = "Khong tim thay Element.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Tham so parameters phai la JObject.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi set parameters: " + ex.Message;
		}
	}

	internal static bool Uigv4cwqGmjcGRGVMjLB()
	{
		return CQrlycwqBh0CGHXnqXIj == null;
	}
}
