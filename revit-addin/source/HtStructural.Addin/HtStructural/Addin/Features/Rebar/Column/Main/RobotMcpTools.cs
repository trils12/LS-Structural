using System;
using System.IO;
using System.Reflection;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class RobotMcpTools
{
	private static object D9bL2twgND6ImQ9Wwoby;

	private object DenCVuUKLsA(object object_1, string string_0, params object[] args)
	{
		object obj = object_1;
		string[] array = string_0.Split('.');
		for (int i = 0; i < array.Length; i++)
		{
			if (obj == null)
			{
				return null;
			}
			bool flag = i == array.Length - 1;
			obj = obj.GetType().InvokeMember(array[i], (flag && args.Length != 0) ? BindingFlags.InvokeMethod : (BindingFlags.InvokeMethod | BindingFlags.GetProperty), null, obj, (flag && args.Length != 0) ? args : null);
		}
		return obj;
	}

	[McpToolAttribute("robot_connect", "Ket noi voi phan mem Robot Structural Analysis dang hoat dong qua COM.", "{\"type\":\"object\",\"properties\":{}}")]
	private void rIxCV1qpO08(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			using RobotApplicationConnector robotApplicationConnector2 = new RobotApplicationConnector();
			if (robotApplicationConnector2.Connect())
			{
				object robotApplication = robotApplicationConnector2.RobotApplication;
				string path = (string)DenCVuUKLsA(robotApplication, "Project.Name");
				mcpToolResult_0.Data["connected"] = true;
				mcpToolResult_0.Data["modelName"] = Path.GetFileName(path);
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = robotApplicationConnector2.LastError ?? "Khong the ket noi.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("robot_get_model_info", "Lay thong tin chung cua model Robot (So luong Node, Bar, Panel, Case)", "{\"type\":\"object\",\"properties\":{}}")]
	private void GFUCV7BX1oY(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			using RobotApplicationConnector robotApplicationConnector2 = new RobotApplicationConnector();
			if (robotApplicationConnector2.Connect())
			{
				object robotApplication = robotApplicationConnector2.RobotApplication;
				string path = (string)DenCVuUKLsA(robotApplication, "Project.Name");
				int num = 0;
				try
				{
					object object_ = DenCVuUKLsA(robotApplication, "Project.Structure.Nodes.GetAll");
					num = Convert.ToInt32(DenCVuUKLsA(object_, "Count"));
				}
				catch
				{
				}
				int num2 = 0;
				try
				{
					object object_2 = DenCVuUKLsA(robotApplication, "Project.Structure.Bars.GetAll");
					num2 = Convert.ToInt32(DenCVuUKLsA(object_2, "Count"));
				}
				catch
				{
				}
				int num3 = 0;
				try
				{
					object object_3 = DenCVuUKLsA(robotApplication, "Project.Structure.Objects.GetAll");
					num3 = Convert.ToInt32(DenCVuUKLsA(object_3, "Count"));
				}
				catch
				{
				}
				object object_4 = DenCVuUKLsA(robotApplication, "Project.Structure.Cases.GetAll");
				int num4 = Convert.ToInt32(DenCVuUKLsA(object_4, "Count"));
				mcpToolResult_0.Data["modelName"] = Path.GetFileName(path);
				mcpToolResult_0.Data["nodeCount"] = num;
				mcpToolResult_0.Data["barCount"] = num2;
				mcpToolResult_0.Data["panelCount"] = num3;
				mcpToolResult_0.Data["caseCount"] = num4;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = robotApplicationConnector2.LastError;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("robot_get_story_data", "Lay thong tin Story tu model Robot", "{\"type\":\"object\",\"properties\":{}}")]
	private void z3wCVOby3p8(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			using RobotApplicationConnector robotApplicationConnector2 = new RobotApplicationConnector();
			if (robotApplicationConnector2.Connect())
			{
				object robotApplication = robotApplicationConnector2.RobotApplication;
				object obj = DenCVuUKLsA(robotApplication, "Project.Structure.Storeys");
				if (obj == null)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong tim thay Story.";
					return;
				}
				int num = Convert.ToInt32(DenCVuUKLsA(obj, "Count"));
				JArray jArray = new JArray();
				for (int i = 1; i <= num; i++)
				{
					object obj2 = DenCVuUKLsA(obj, "Get", i);
					if (obj2 != null)
					{
						string text = (string)DenCVuUKLsA(obj2, "Name");
						double num2 = Convert.ToDouble(DenCVuUKLsA(obj2, "Level"));
						double num3 = Convert.ToDouble(DenCVuUKLsA(obj2, "Height"));
						JObject item = new JObject
						{
							["name"] = text,
							["elevation"] = num2 + num3,
							["height"] = num3,
							["baseElevation"] = num2
						};
						jArray.Add(item);
					}
				}
				mcpToolResult_0.Data["numStories"] = num;
				mcpToolResult_0.Data["stories"] = jArray;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = robotApplicationConnector2.LastError;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("robot_get_bars", "Lay danh sach cac thanh (Bars) cua Robot kem tiet dien", "{\"type\":\"object\",\"properties\":{}}")]
	private void vE6CVqYp0OB(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			using RobotApplicationConnector robotApplicationConnector2 = new RobotApplicationConnector();
			if (!robotApplicationConnector2.Connect())
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = robotApplicationConnector2.LastError;
				return;
			}
			object robotApplication = robotApplicationConnector2.RobotApplication;
			object object_ = DenCVuUKLsA(robotApplication, "Project.Structure.Bars.GetAll");
			int val = Convert.ToInt32(DenCVuUKLsA(object_, "Count"));
			JArray jArray = new JArray();
			int num = Math.Min(val, 100);
			for (int i = 1; i <= num; i++)
			{
				object object_2 = DenCVuUKLsA(object_, "Get", i);
				int num2 = Convert.ToInt32(DenCVuUKLsA(object_2, "Number"));
				int num3 = Convert.ToInt32(DenCVuUKLsA(object_2, "StartNode"));
				int num4 = Convert.ToInt32(DenCVuUKLsA(object_2, "EndNode"));
				string text = (string)DenCVuUKLsA(object_2, "GetLabel", 1);
				JObject item = new JObject
				{
					["number"] = num2,
					["startNode"] = num3,
					["endNode"] = num4,
					["section"] = text
				};
				jArray.Add(item);
			}
			mcpToolResult_0.Data["bars"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("robot_create_node", "Tao mot nut toa do moi trong Robot", "{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\",\"description\":\"X (mm)\"},\"y\":{\"type\":\"number\",\"description\":\"Y (mm)\"},\"z\":{\"type\":\"number\",\"description\":\"Z (mm)\"}},\"required\":[\"x\",\"y\",\"z\"]}")]
	private void xirCVg8bkbY(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			using RobotApplicationConnector robotApplicationConnector2 = new RobotApplicationConnector();
			if (!robotApplicationConnector2.Connect())
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = robotApplicationConnector2.LastError;
				return;
			}
			double num = jobject_0["x"].Value<double>() / 1000.0;
			double num2 = jobject_0["y"].Value<double>() / 1000.0;
			double num3 = jobject_0["z"].Value<double>() / 1000.0;
			object robotApplication = robotApplicationConnector2.RobotApplication;
			object object_ = DenCVuUKLsA(robotApplication, "Project.Structure.Nodes");
			int num4 = Convert.ToInt32(DenCVuUKLsA(object_, "FreeNumber"));
			DenCVuUKLsA(object_, "Create", num4, num, num2, num3);
			mcpToolResult_0.Data["nodeId"] = num4;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("robot_create_bar", "Tao mot thanh moi (Dam, Cot) di qua 2 ID nut trong Robot", "{\"type\":\"object\",\"properties\":{\"node1Id\":{\"type\":\"integer\",\"description\":\"ID nut bat dau\"},\"node2Id\":{\"type\":\"integer\",\"description\":\"ID nut ket thuc\"},\"sectionName\":{\"type\":\"string\",\"description\":\"Ten tiet dien\"}},\"required\":[\"node1Id\",\"node2Id\",\"sectionName\"]}")]
	private void OxICVafr7nf(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			using RobotApplicationConnector robotApplicationConnector2 = new RobotApplicationConnector();
			if (!robotApplicationConnector2.Connect())
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = robotApplicationConnector2.LastError;
				return;
			}
			int num = jobject_0["node1Id"].Value<int>();
			int num2 = jobject_0["node2Id"].Value<int>();
			string text = jobject_0["sectionName"].ToString();
			object robotApplication = robotApplicationConnector2.RobotApplication;
			object object_ = DenCVuUKLsA(robotApplication, "Project.Structure.Bars");
			int num3 = Convert.ToInt32(DenCVuUKLsA(object_, "FreeNumber"));
			DenCVuUKLsA(object_, "Create", num3, num, num2);
			object object_2 = DenCVuUKLsA(object_, "Get", num3);
			DenCVuUKLsA(object_2, "SetLabel", 1, text);
			mcpToolResult_0.Data["barId"] = num3;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("robot_set_bar_section", "Gan lai tiet dien cho thanh trong Robot", "{\"type\":\"object\",\"properties\":{\"barId\":{\"type\":\"integer\",\"description\":\"ID thanh\"},\"sectionName\":{\"type\":\"string\",\"description\":\"Ten tiet dien moi\"}},\"required\":[\"barId\",\"sectionName\"]}")]
	private void A0oCVK3unkA(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			using RobotApplicationConnector robotApplicationConnector2 = new RobotApplicationConnector();
			if (!robotApplicationConnector2.Connect())
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = robotApplicationConnector2.LastError;
				return;
			}
			int num = jobject_0["barId"].Value<int>();
			string text = jobject_0["sectionName"].ToString();
			object robotApplication = robotApplicationConnector2.RobotApplication;
			object obj = DenCVuUKLsA(robotApplication, "Project.Structure.Bars.Get", num);
			if (obj != null)
			{
				DenCVuUKLsA(obj, "SetLabel", 1, text);
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong tim thay Bar.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("robot_assign_supports", "Gan lien ket ngoai (Goi tua) Ngam hoac Khop cho nut", "{\"type\":\"object\",\"properties\":{\"nodeId\":{\"type\":\"integer\",\"description\":\"ID nut\"},\"supportType\":{\"type\":\"string\",\"description\":\"Loai goi tua ('Fixed' hoac 'Hinged')\"}},\"required\":[\"nodeId\",\"supportType\"]}")]
	private void pJHCVEGIwM4(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			using RobotApplicationConnector robotApplicationConnector2 = new RobotApplicationConnector();
			if (!robotApplicationConnector2.Connect())
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = robotApplicationConnector2.LastError;
				return;
			}
			int num = jobject_0["nodeId"].Value<int>();
			string text = jobject_0["supportType"].ToString();
			object robotApplication = robotApplicationConnector2.RobotApplication;
			string text2 = ((text == "Fixed") ? "Fixed Support" : "Hinged Support");
			object object_ = DenCVuUKLsA(robotApplication, "Project.Structure.Labels");
			object obj = DenCVuUKLsA(object_, "Create", 4, text2);
			object object_2 = DenCVuUKLsA(obj, "Data");
			if (text == "Fixed")
			{
				DenCVuUKLsA(object_2, "UX", 1);
				DenCVuUKLsA(object_2, "UY", 1);
				DenCVuUKLsA(object_2, "UZ", 1);
				DenCVuUKLsA(object_2, "RX", 1);
				DenCVuUKLsA(object_2, "RY", 1);
				DenCVuUKLsA(object_2, "RZ", 1);
			}
			else
			{
				DenCVuUKLsA(object_2, "UX", 1);
				DenCVuUKLsA(object_2, "UY", 1);
				DenCVuUKLsA(object_2, "UZ", 1);
				DenCVuUKLsA(object_2, "RX", 0);
				DenCVuUKLsA(object_2, "RY", 0);
				DenCVuUKLsA(object_2, "RZ", 0);
			}
			DenCVuUKLsA(object_, "Store", obj);
			object obj2 = DenCVuUKLsA(robotApplication, "Project.Structure.Nodes.Get", num);
			if (obj2 != null)
			{
				DenCVuUKLsA(obj2, "SetLabel", 4, text2);
				mcpToolResult_0.Data["message"] = $"Da gan thanh cong goi tua '{text2}' vao nut {num}";
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong tim thay nut.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("robot_get_reactions", "Doc phan luc (Reactions) cua tat ca cac goi tua trong Robot", "{\"type\":\"object\",\"properties\":{}}")]
	private void YfwCV4x97Qg(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			using RobotApplicationConnector robotApplicationConnector2 = new RobotApplicationConnector();
			if (robotApplicationConnector2.Connect())
			{
				object robotApplication = robotApplicationConnector2.RobotApplication;
				object object_ = DenCVuUKLsA(robotApplication, "Project.Structure.Cases.GetAll");
				int num = Convert.ToInt32(DenCVuUKLsA(object_, "Count"));
				int num2 = 0;
				for (int i = 1; i <= num; i++)
				{
					object object_2 = DenCVuUKLsA(object_, "Get", i);
					string text = (string)DenCVuUKLsA(object_2, "Name");
					if (text.Contains("Combo") || text.Contains("COMB"))
					{
						num2 = Convert.ToInt32(DenCVuUKLsA(object_2, "Number"));
						break;
					}
				}
				if (num2 == 0 && num > 0)
				{
					num2 = Convert.ToInt32(DenCVuUKLsA(DenCVuUKLsA(object_, "Get", 1), "Number"));
				}
				object object_3 = DenCVuUKLsA(robotApplication, "Project.Structure.Nodes.GetAll");
				int num3 = Convert.ToInt32(DenCVuUKLsA(object_3, "Count"));
				JArray jArray = new JArray();
				int num4 = 0;
				for (int j = 1; j <= num3; j++)
				{
					object object_4 = DenCVuUKLsA(object_3, "Get", j);
					int num5 = Convert.ToInt32(DenCVuUKLsA(object_4, "Number"));
					if (string.IsNullOrEmpty((string)DenCVuUKLsA(object_4, "GetLabel", 4)))
					{
						continue;
					}
					try
					{
						object obj = DenCVuUKLsA(robotApplication, "Project.Structure.Results.Nodes.Reactions", num5, num2);
						if (obj != null)
						{
							double num6 = Convert.ToDouble(DenCVuUKLsA(obj, "FZ"));
							double num7 = Convert.ToDouble(DenCVuUKLsA(obj, "MX"));
							double num8 = Convert.ToDouble(DenCVuUKLsA(obj, "MY"));
							JObject item = new JObject
							{
								["node"] = num5,
								["case"] = num2,
								["Fz"] = Math.Round(num6 / 1000.0, 2),
								["Mx"] = Math.Round(num7 / 1000.0, 2),
								["My"] = Math.Round(num8 / 1000.0, 2)
							};
							jArray.Add(item);
							num4++;
							if (num4 >= 50)
							{
								break;
							}
						}
					}
					catch
					{
					}
				}
				mcpToolResult_0.Data["reactions"] = jArray;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = robotApplicationConnector2.LastError;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	internal static bool IGoD7LwgciFOfOqM1sGM()
	{
		return D9bL2twgND6ImQ9Wwoby == null;
	}
}
