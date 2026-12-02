using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Setup.HtMCP.Models;
using HtStructural.Addin.Features.Setup.HtMCP;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Setup.HtMCP.UI;

public class McpToolDispatcher
{
	private sealed class Grcq5wPGGJwxuCsDf4qd
	{
		[CompilerGenerated]
		private McpToolAttribute DYDPGhNeYX6;

		[CompilerGenerated]
		private JObject VlJPGwkhZux;

		[CompilerGenerated]
		private int YIJPGQ1bSmL;

		private static object KjqBHD0bi6fe3WiFTDUX;

		public McpToolAttribute Attr
		{
			[CompilerGenerated]
			get
			{
				return DYDPGhNeYX6;
			}
			[CompilerGenerated]
			set
			{
				DYDPGhNeYX6 = value;
			}
		}

		public JObject Schema
		{
			[CompilerGenerated]
			get
			{
				return VlJPGwkhZux;
			}
			[CompilerGenerated]
			set
			{
				VlJPGwkhZux = value;
			}
		}

		public int Score
		{
			[CompilerGenerated]
			get
			{
				return YIJPGQ1bSmL;
			}
			[CompilerGenerated]
			set
			{
				YIJPGQ1bSmL = value;
			}
		}

		internal static bool aCXqs80beKcvJMPGmRnt()
		{
			return KjqBHD0bi6fe3WiFTDUX == null;
		}
	}

	private static readonly object rcOLakPvhr9;

	private static MethodInfo[]? x7tLaAy4Y92;

	[ThreadStatic]
	private static McpCommand? yq9LaFGuK2S;

	private static readonly Dictionary<string, string[]> HY7LaYjJTQg;

	internal static object Bd4Cs0w7fVShkZnNFT4D;

	private static MethodInfo[] KC1LauI4hu9()
	{
		if (x7tLaAy4Y92 == null)
		{
			lock (rcOLakPvhr9)
			{
				if (x7tLaAy4Y92 == null)
				{
					x7tLaAy4Y92 = Assembly.GetExecutingAssembly().kRmnprdjHeS().SelectMany((Type t) =>
					{
						try
						{
							return t.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
						}
						catch
						{
							return Array.Empty<MethodInfo>();
						}
					})
						.Where((MethodInfo m) =>
						{
							try
							{
								return m.GetCustomAttribute<McpToolAttribute>() != null;
							}
							catch
							{
								return false;
							}
						})
						.ToArray();
				}
			}
		}
		return x7tLaAy4Y92;
	}

	public static bool euZLa1R6rZb(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return false;
		}
		string text = string_0.Trim();
		if (!string.Equals(text, "list_tools", StringComparison.OrdinalIgnoreCase))
		{
			MethodInfo[] array = KC1LauI4hu9();
			int num = 0;
			while (true)
			{
				if (num >= array.Length)
				{
					return false;
				}
				McpToolAttribute customAttribute = array[num].GetCustomAttribute<McpToolAttribute>();
				if (customAttribute != null && string.Equals(customAttribute.Name, text, StringComparison.OrdinalIgnoreCase))
				{
					break;
				}
				num++;
			}
			return true;
		}
		return true;
	}

	public static JObject YsBLa7BuVxT(JObject jobject_0, bool bool_0 = true)
	{
		if (jobject_0 != null)
		{
			if (jobject_0["type"] is JArray jArray)
			{
				string text = "string";
				bool flag = jobject_0["items"] != null;
				for (int num = 0; num < jArray.Count; num++)
				{
					JToken jToken = jArray[num];
					object obj;
					if (jToken != null)
					{
						obj = jToken.ToString();
						if (obj != null)
						{
							goto IL_0253;
						}
					}
					else
					{
						obj = null;
					}
					obj = string.Empty;
					goto IL_0253;
					IL_0253:
					string text2 = ((string)obj).Trim();
					if (!string.IsNullOrEmpty(text2) && !string.Equals(text2, "null", StringComparison.OrdinalIgnoreCase))
					{
						if (flag && string.Equals(text2, "array", StringComparison.OrdinalIgnoreCase))
						{
							text = "array";
							break;
						}
						if (text == "string")
						{
							text = text2.ToLowerInvariant();
						}
					}
				}
				jobject_0["type"] = text;
			}
			string text3 = (((string?)jobject_0["type"]) ?? string.Empty).Trim();
			if (string.IsNullOrEmpty(text3))
			{
				if (bool_0 || jobject_0["properties"] is JObject)
				{
					text3 = "object";
					jobject_0["type"] = "object";
				}
				else if (jobject_0["items"] != null)
				{
					text3 = "array";
					jobject_0["type"] = "array";
				}
				else if (jobject_0["anyOf"] == null && jobject_0["oneOf"] == null)
				{
					text3 = "string";
					jobject_0["type"] = "string";
				}
			}
			if (string.Equals(text3, "array", StringComparison.OrdinalIgnoreCase))
			{
				if (!(jobject_0["items"] is JObject { HasValues: not false } jObject))
				{
					jobject_0["items"] = new JObject { ["type"] = "string" };
				}
				else
				{
					YsBLa7BuVxT(jObject, bool_0: false);
				}
			}
			else if (string.Equals(text3, "object", StringComparison.OrdinalIgnoreCase))
			{
				JObject jObject2 = jobject_0["properties"] as JObject;
				if (jObject2 == null)
				{
					jObject2 = (JObject)(jobject_0["properties"] = new JObject());
				}
				if (jObject2.HasValues)
				{
					List<JProperty> list = jObject2.Properties().ToList();
					for (int i = 0; i < list.Count; i++)
					{
						JProperty jProperty = list[i];
						if (!(jProperty.Value is JObject jobject_1))
						{
							jObject2[jProperty.Name] = new JObject { ["type"] = "string" };
						}
						else
						{
							YsBLa7BuVxT(jobject_1, bool_0: false);
						}
					}
				}
				if (jobject_0["additionalProperties"] is JObject jObject3)
				{
					if (jObject3.HasValues)
					{
						YsBLa7BuVxT(jObject3, bool_0: false);
					}
					else
					{
						jObject3["type"] = "string";
					}
				}
				if (!bool_0 && !jObject2.HasValues)
				{
					string text4 = "string";
					if (jobject_0["additionalProperties"] is JObject jObject4)
					{
						string text5 = (((string?)jObject4["type"]) ?? string.Empty).Trim().ToLowerInvariant();
						switch (text5)
						{
						case "number":
						case "integer":
						case "boolean":
						case "string":
							text4 = text5;
							break;
						}
					}
					jObject2["_json"] = new JObject
					{
						["type"] = text4,
						["description"] = "JSON object payload or dynamic field"
					};
					if (jobject_0["additionalProperties"] == null)
					{
						jobject_0["additionalProperties"] = true;
					}
				}
				if (jobject_0["required"] is JArray jArray2)
				{
					if (jObject2 == null || !jObject2.HasValues)
					{
						jobject_0.Remove("required");
					}
					else
					{
						JArray jArray3 = new JArray();
						HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
						for (int num2 = 0; num2 < jArray2.Count; num2++)
						{
							JToken jToken3 = jArray2[num2];
							object obj2;
							if (jToken3 == null)
							{
								obj2 = null;
							}
							else
							{
								obj2 = jToken3.ToString();
								if (obj2 != null)
								{
									goto IL_0552;
								}
							}
							obj2 = string.Empty;
							goto IL_0552;
							IL_0552:
							string text6 = ((string)obj2).Trim();
							if (!string.IsNullOrEmpty(text6) && jObject2[text6] != null && hashSet.Add(text6))
							{
								jArray3.Add(text6);
							}
						}
						if (jArray3.Count > 0)
						{
							jobject_0["required"] = jArray3;
						}
						else
						{
							jobject_0.Remove("required");
						}
					}
				}
			}
			if (jobject_0["anyOf"] is JArray jArray4)
			{
				for (int j = 0; j < jArray4.Count; j++)
				{
					if (jArray4[j] is JObject jobject_2)
					{
						YsBLa7BuVxT(jobject_2, bool_0: false);
					}
				}
			}
			if (jobject_0["oneOf"] is JArray jArray5)
			{
				for (int k = 0; k < jArray5.Count; k++)
				{
					if (jArray5[k] is JObject jobject_3)
					{
						YsBLa7BuVxT(jobject_3, bool_0: false);
					}
				}
			}
			return jobject_0;
		}
		return new JObject
		{
			["type"] = "object",
			["properties"] = new JObject()
		};
	}

	public static JArray sZXLaOTBkIt(Func<string, bool>? toolNameFilter = null)
	{
		JArray jArray = new JArray();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		MethodInfo[] array = KC1LauI4hu9();
		for (int i = 0; i < array.Length; i++)
		{
			McpToolAttribute customAttribute = array[i].GetCustomAttribute<McpToolAttribute>();
			if (customAttribute != null && !string.IsNullOrWhiteSpace(customAttribute.Name) && !customAttribute.HiddenFromLlm && (toolNameFilter == null || toolNameFilter(customAttribute.Name)) && hashSet.Add(customAttribute.Name))
			{
				JObject jObject = McpToolSchemaValidator.kt5LKgZ2koZ(customAttribute.SchemaJson);
				if (jObject != null && jObject["_schemaError"] == null)
				{
					jObject = YsBLa7BuVxT((JObject)jObject.DeepClone());
					jArray.Add(new JObject
					{
						["type"] = "function",
						["function"] = new JObject
						{
							["name"] = customAttribute.Name,
							["description"] = customAttribute.Description ?? string.Empty,
							["parameters"] = jObject
						}
					});
				}
			}
		}
		return jArray;
	}

	public static McpToolResult MmYLaqNMBoq(McpCommand mcpCommand_1, UIApplication uiapplication_0)
	{
		McpToolResult mcpToolResult;
		string YLuPGr5joXx;
		object obj;
		if (mcpCommand_1 != null)
		{
			mcpToolResult = new McpToolResult
			{
				RequestId = mcpCommand_1.RequestId,
				Success = false,
				Data = new JObject()
			};
			YLuPGr5joXx = (mcpCommand_1.Action ?? string.Empty).Trim();
			if (!string.IsNullOrWhiteSpace(mcpCommand_1.AgentId))
			{
				goto IL_0058;
			}
			JObject jObject = mcpCommand_1.Params;
			if (jObject == null)
			{
				obj = null;
			}
			else
			{
				JToken? jToken = jObject["agent_id"];
				if (jToken != null)
				{
					obj = jToken.ToString();
					if (obj != null)
					{
						goto IL_0521;
					}
				}
				else
				{
					obj = null;
				}
			}
			JObject jObject2 = mcpCommand_1.Params;
			if (jObject2 != null)
			{
				JToken? jToken2 = jObject2["agentId"];
				if (jToken2 != null)
				{
					obj = jToken2.ToString();
					if (obj != null)
					{
						goto IL_0521;
					}
				}
				else
				{
					obj = null;
				}
			}
			else
			{
				obj = null;
			}
			McpCommand? mcpCommand = yq9LaFGuK2S;
			if (mcpCommand == null)
			{
				obj = null;
			}
			else
			{
				obj = mcpCommand.AgentId;
				if (obj != null)
				{
					goto IL_0521;
				}
			}
			obj = "default";
			goto IL_0521;
		}
		return new McpToolResult
		{
			Success = false,
			Data = new JObject(),
			Error = "McpCommand khong hop le (null)."
		};
		IL_00c5:
		McpCommand mcpCommand2 = yq9LaFGuK2S;
		yq9LaFGuK2S = mcpCommand_1;
		try
		{
			if (string.IsNullOrEmpty(YLuPGr5joXx))
			{
				mcpToolResult.Error = "Thieu ten lenh MCP (Action rong).";
				return mcpToolResult;
			}
			if (string.Equals(YLuPGr5joXx, "list_tools", StringComparison.OrdinalIgnoreCase))
			{
				return gOJLaoGZR9Z(mcpCommand_1.RequestId);
			}
			if (!YLuPGr5joXx.StartsWith("revit_", StringComparison.OrdinalIgnoreCase))
			{
				if (YLuPGr5joXx.StartsWith("etabs_", StringComparison.OrdinalIgnoreCase))
				{
					if (!McpWebSocketServer.Instance.IsEtabsMcpEnabled)
					{
						mcpToolResult.Error = "ETABS MCP dang bi khoa tu giao dien.";
						return mcpToolResult;
					}
				}
				else if (!YLuPGr5joXx.StartsWith("safe_", StringComparison.OrdinalIgnoreCase))
				{
					if (YLuPGr5joXx.StartsWith("robot_", StringComparison.OrdinalIgnoreCase))
					{
						if (!McpWebSocketServer.Instance.IsRobotMcpEnabled)
						{
							mcpToolResult.Error = "Robot MCP dang bi khoa tu giao dien.";
							return mcpToolResult;
						}
					}
					else if (YLuPGr5joXx.StartsWith("autocad_", StringComparison.OrdinalIgnoreCase))
					{
						if (!McpWebSocketServer.Instance.IsAutocadMcpEnabled)
						{
							mcpToolResult.Error = "AutoCAD MCP dang bi khoa tu giao dien.";
							return mcpToolResult;
						}
					}
					else if (YLuPGr5joXx.StartsWith("fem_", StringComparison.OrdinalIgnoreCase) && !McpWebSocketServer.Instance.IsFemMcpEnabled)
					{
						mcpToolResult.Error = "FEM MCP dang bi khoa tu giao dien.";
						return mcpToolResult;
					}
				}
				else if (!McpWebSocketServer.Instance.IsSafeMcpEnabled)
				{
					mcpToolResult.Error = "SAFE MCP dang bi khoa tu giao dien.";
					return mcpToolResult;
				}
			}
			else if (!McpWebSocketServer.Instance.IsRevitMcpEnabled)
			{
				mcpToolResult.Error = "Revit MCP dang bi khoa tu giao dien.";
				return mcpToolResult;
			}
			Document document = uiapplication_0?.ActiveUIDocument?.Document;
			MethodInfo methodInfo = KC1LauI4hu9().FirstOrDefault((MethodInfo m) => string.Equals(m.GetCustomAttribute<McpToolAttribute>()?.Name, YLuPGr5joXx, StringComparison.OrdinalIgnoreCase));
			if (!(methodInfo != null))
			{
				mcpToolResult.Error = "Khong tim thay tool: " + YLuPGr5joXx;
			}
			else
			{
				McpToolAttribute customAttribute = methodInfo.GetCustomAttribute<McpToolAttribute>();
				if (YLuPGr5joXx.StartsWith("revit_", StringComparison.OrdinalIgnoreCase) && document == null)
				{
					mcpToolResult.Error = "Khong co tai lieu Revit nao dang mo.";
					return mcpToolResult;
				}
				if (!string.IsNullOrEmpty(customAttribute.WebScriptName) && !McpScriptLoader.zWcCLcgKmuR(customAttribute.WebScriptName, out var string_))
				{
					mcpToolResult.Success = false;
					mcpToolResult.Error = string_;
					return mcpToolResult;
				}
				object obj2 = (methodInfo.IsStatic ? null : Activator.CreateInstance(methodInfo.DeclaringType));
				JObject jObject3 = mcpCommand_1.Params ?? new JObject();
				if (!customAttribute.RequiresTransaction)
				{
					try
					{
						methodInfo.Invoke(obj2, new object[4] { jObject3, uiapplication_0, document, mcpToolResult });
					}
					catch (TargetInvocationException ex)
					{
						throw ex.InnerException ?? ex;
					}
				}
				else
				{
					if (document == null)
					{
						mcpToolResult.Error = "Khong co tai lieu Revit nao dang mo de mo Transaction.";
						return mcpToolResult;
					}
					using Transaction transaction = new Transaction(document, "MCP: " + customAttribute.Name);
					FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
					failureHandlingOptions.SetFailuresPreprocessor(new McpFailuresPreprocessor());
					transaction.SetFailureHandlingOptions(failureHandlingOptions);
					transaction.Start();
					try
					{
						methodInfo.Invoke(obj2, new object[4] { jObject3, uiapplication_0, document, mcpToolResult });
						if (mcpToolResult.Success)
						{
							transaction.Commit();
						}
						else
						{
							transaction.RollBack();
						}
					}
					catch (Exception ex2)
					{
						transaction.RollBack();
						throw ex2.InnerException ?? ex2;
					}
				}
			}
		}
		catch (Exception ex3)
		{
			mcpToolResult.Success = false;
			mcpToolResult.Error = "Loi khi thuc thi " + YLuPGr5joXx + ": " + ex3.Message;
		}
		finally
		{
			yq9LaFGuK2S = mcpCommand2;
		}
		return mcpToolResult;
		IL_00c0:
		object obj3;
		mcpCommand_1.AgentLabel = (string)obj3;
		goto IL_00c5;
		IL_0521:
		mcpCommand_1.AgentId = (string)obj;
		goto IL_0058;
		IL_0058:
		if (string.IsNullOrWhiteSpace(mcpCommand_1.AgentLabel))
		{
			JObject jObject4 = mcpCommand_1.Params;
			if (jObject4 != null)
			{
				JToken? jToken3 = jObject4["agent_label"];
				if (jToken3 != null)
				{
					obj3 = jToken3.ToString();
					if (obj3 != null)
					{
						goto IL_00c0;
					}
				}
				else
				{
					obj3 = null;
				}
			}
			else
			{
				obj3 = null;
			}
			JObject jObject5 = mcpCommand_1.Params;
			if (jObject5 != null)
			{
				JToken? jToken4 = jObject5["agentLabel"];
				if (jToken4 == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = jToken4.ToString();
					if (obj3 != null)
					{
						goto IL_00c0;
					}
				}
			}
			else
			{
				obj3 = null;
			}
			McpCommand? mcpCommand3 = yq9LaFGuK2S;
			if (mcpCommand3 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = mcpCommand3.AgentLabel;
				if (obj3 != null)
				{
					goto IL_00c0;
				}
			}
			obj3 = mcpCommand_1.AgentId;
			goto IL_00c0;
		}
		goto IL_00c5;
	}

	[McpToolAttribute("mcp_search_tools", "Tim kiem cong cu MCP trong toan bo he thong (~380+ tools) theo tu khoa hoac linh vuc (beam, column, slab, foundation, wall, sheet, view, fem, etabs, cad...) va tra ve JSON schema day du de AI goi bat ky tool nao.", "{\"type\":\"object\",\"properties\":{\"query\":{\"type\":\"string\",\"description\":\"Tu khoa tim kiem (ho tro nhieu tu khoa co dau hoac khong dau, vi du 'beam v1', 'cot thep', 'sheet', 'etabs', hoac de trong de xem danh sach)\"},\"limit\":{\"type\":\"integer\",\"description\":\"So luong ket qua toi da (mac dinh 20, toi da 50)\"},\"include_schema\":{\"type\":\"boolean\",\"description\":\"Co tra ve inputSchema JSON day du cua tung tool hay khong (mac dinh true)\"}}}", RequiresTransaction = false)]
	public static void DWyLagPVrKm(JObject jobject_0, object object_2, object object_3, McpToolResult mcpToolResult_0)
	{
		object obj;
		if (jobject_0 == null)
		{
			obj = null;
		}
		else
		{
			JToken? jToken = jobject_0["query"];
			if (jToken == null)
			{
				obj = null;
			}
			else
			{
				string text = jToken.ToString();
				if (text == null)
				{
					obj = null;
				}
				else
				{
					obj = text.Trim();
					if (obj != null)
					{
						goto IL_000d;
					}
				}
			}
		}
		obj = string.Empty;
		goto IL_000d;
		IL_000d:
		string text2 = (string)obj;
		int val = 20;
		if (jobject_0?["limit"] != null && int.TryParse(jobject_0["limit"].ToString(), out var result))
		{
			val = Math.Max(1, Math.Min(50, result));
		}
		bool flag = true;
		if (jobject_0?["include_schema"] != null)
		{
			JToken jToken2 = jobject_0["include_schema"];
			if (jToken2.Type != JTokenType.Boolean)
			{
				if (bool.TryParse(jToken2.ToString(), out var result2))
				{
					flag = result2;
				}
			}
			else
			{
				flag = jToken2.Value<bool>();
			}
		}
		string text3 = BbXLa4UoQNj(text2);
		string[] array = ((!string.IsNullOrWhiteSpace(text3)) ? text3.Split(new char[10] { ' ', ',', ';', '|', '\t', '\r', '\n', '/', '-', '_' }, StringSplitOptions.RemoveEmptyEntries) : Array.Empty<string>());
		bool flag2 = text3.IndexOf("legacy", StringComparison.Ordinal) >= 0 || text3.IndexOf("hidden", StringComparison.Ordinal) >= 0 || text3.IndexOf("deprecated", StringComparison.Ordinal) >= 0;
		MethodInfo[] array2 = KC1LauI4hu9();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<Grcq5wPGGJwxuCsDf4qd> list = new List<Grcq5wPGGJwxuCsDf4qd>();
		int num = 0;
		for (int i = 0; i < array2.Length; i++)
		{
			McpToolAttribute customAttribute = array2[i].GetCustomAttribute<McpToolAttribute>();
			if (customAttribute == null || string.IsNullOrWhiteSpace(customAttribute.Name) || !hashSet.Add(customAttribute.Name))
			{
				continue;
			}
			string text4 = BbXLa4UoQNj(customAttribute.Name);
			if (customAttribute.HiddenFromLlm && !flag2 && !string.Equals(text4, text3, StringComparison.Ordinal))
			{
				continue;
			}
			JObject jObject = McpToolSchemaValidator.kt5LKgZ2koZ(customAttribute.SchemaJson);
			if (jObject == null || jObject["_schemaError"] != null)
			{
				continue;
			}
			jObject = YsBLa7BuVxT((JObject)jObject.DeepClone());
			num++;
			if (array.Length == 0)
			{
				list.Add(new Grcq5wPGGJwxuCsDf4qd
				{
					Attr = customAttribute,
					Schema = jObject,
					Score = 1
				});
				continue;
			}
			string string_ = BbXLa4UoQNj(customAttribute.Description ?? string.Empty);
			string string_2 = TJ1LaE23uw1(jObject);
			int num2 = fo9LaKxp518(text3, array, text4, string_, string_2);
			if (num2 > 0)
			{
				list.Add(new Grcq5wPGGJwxuCsDf4qd
				{
					Attr = customAttribute,
					Schema = jObject,
					Score = num2
				});
			}
		}
		List<Grcq5wPGGJwxuCsDf4qd> list2 = list.OrderByDescending((Grcq5wPGGJwxuCsDf4qd c) => c.Score).ThenBy((Grcq5wPGGJwxuCsDf4qd c) => c.Attr.Name, StringComparer.OrdinalIgnoreCase).ToList();
		JArray jArray = new JArray();
		int num3 = Math.Min(val, list2.Count);
		for (int num4 = 0; num4 < num3; num4++)
		{
			Grcq5wPGGJwxuCsDf4qd grcq5wPGGJwxuCsDf4qd = list2[num4];
			JObject jObject2 = new JObject
			{
				["name"] = grcq5wPGGJwxuCsDf4qd.Attr.Name,
				["description"] = grcq5wPGGJwxuCsDf4qd.Attr.Description ?? string.Empty,
				["requires_transaction"] = grcq5wPGGJwxuCsDf4qd.Attr.RequiresTransaction
			};
			if (flag)
			{
				jObject2["inputSchema"] = grcq5wPGGJwxuCsDf4qd.Schema;
			}
			jArray.Add(jObject2);
		}
		string text5 = (string.IsNullOrWhiteSpace(text2) ? $"Hệ thống hiện có {num} MCP tools khả dụng (hiển thị {jArray.Count} tools đầu tiên)." : $"Tìm thấy {list2.Count}/{num} MCP tools khớp từ khóa '{text2}' (hiển thị {jArray.Count} tools).");
		mcpToolResult_0.Success = true;
		mcpToolResult_0.Data = new JObject
		{
			["total_registered"] = num,
			["matched_count"] = list2.Count,
			["tools"] = jArray,
			["message"] = text5
		};
	}

	[McpToolAttribute("mcp_call_tool", "Goi truc tiep bat ky MCP tool nao trong he thong theo ten tool_name va tham so arguments (chap nhan ca doi tuong JSON hoac chuoi JSON arguments_json, dung khi tool vua duoc tim thay qua mcp_search_tools).", "{\"type\":\"object\",\"properties\":{\"tool_name\":{\"type\":\"string\",\"description\":\"Ten chinh xac cua MCP tool can goi\"},\"arguments\":{\"type\":\"object\",\"description\":\"Doi tuong JSON tham so truyen vao MCP tool dich (hoac truyen chuoi JSON qua arguments_json)\",\"properties\":{\"_json\":{\"type\":\"string\",\"description\":\"Chuoi JSON tham so tuy chon neu model khong truyen truc tiep cac truong con\"}},\"additionalProperties\":true},\"arguments_json\":{\"type\":\"string\",\"description\":\"Chuoi JSON tham so truyen vao MCP tool dich, vi du '{\\\"wind_region\\\":\\\"II\\\"}'\"}},\"required\":[\"tool_name\"]}", RequiresTransaction = false)]
	public static void Y84LaaUFk2r(JObject jobject_0, UIApplication uiapplication_0, object object_2, McpToolResult mcpToolResult_0)
	{
		object obj;
		if (jobject_0 != null)
		{
			JToken? jToken = jobject_0["tool_name"];
			if (jToken != null)
			{
				obj = jToken.ToString();
				if (obj != null)
				{
					goto IL_0049;
				}
			}
			else
			{
				obj = null;
			}
		}
		else
		{
			obj = null;
		}
		if (jobject_0 == null)
		{
			obj = null;
		}
		else
		{
			JToken? jToken2 = jobject_0["name"];
			if (jToken2 != null)
			{
				obj = jToken2.ToString();
				if (obj != null)
				{
					goto IL_0049;
				}
			}
			else
			{
				obj = null;
			}
		}
		if (jobject_0 != null)
		{
			JToken? jToken3 = jobject_0["action"];
			if (jToken3 == null)
			{
				obj = null;
			}
			else
			{
				obj = jToken3.ToString();
				if (obj != null)
				{
					goto IL_0049;
				}
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_0049;
		IL_0129:
		object obj2;
		string text = (string)obj2;
		object obj3;
		if (jobject_0 == null)
		{
			obj3 = null;
		}
		else
		{
			JToken? jToken4 = jobject_0["agent_label"];
			if (jToken4 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = jToken4.ToString();
				if (obj3 != null)
				{
					goto IL_019a;
				}
			}
		}
		if (jobject_0 != null)
		{
			JToken? jToken5 = jobject_0["agentLabel"];
			if (jToken5 != null)
			{
				obj3 = jToken5.ToString();
				if (obj3 != null)
				{
					goto IL_019a;
				}
			}
			else
			{
				obj3 = null;
			}
		}
		else
		{
			obj3 = null;
		}
		JObject jObject;
		JToken? jToken6 = jObject["agent_label"];
		if (jToken6 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = jToken6.ToString();
			if (obj3 != null)
			{
				goto IL_019a;
			}
		}
		JToken? jToken7 = jObject["agentLabel"];
		if (jToken7 != null)
		{
			obj3 = jToken7.ToString();
			if (obj3 != null)
			{
				goto IL_019a;
			}
		}
		else
		{
			obj3 = null;
		}
		McpCommand? mcpCommand = yq9LaFGuK2S;
		if (mcpCommand != null)
		{
			obj3 = mcpCommand.AgentLabel;
			if (obj3 != null)
			{
				goto IL_019a;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = text;
		goto IL_019a;
		IL_0049:
		string text2 = ((string)obj).Trim();
		object obj4;
		if (!string.IsNullOrEmpty(text2))
		{
			if (string.Equals(text2, "mcp_call_tool", StringComparison.OrdinalIgnoreCase))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong cho phep goi de quy 'mcp_call_tool'. Vui long truyen ten MCP tool dich.";
				return;
			}
			jObject = new JObject();
			if (jobject_0 != null)
			{
				obj4 = jobject_0["arguments"];
				if (obj4 != null)
				{
					goto IL_0375;
				}
			}
			else
			{
				obj4 = null;
			}
			if (jobject_0 == null)
			{
				obj4 = null;
			}
			else
			{
				obj4 = jobject_0["arguments_json"];
				if (obj4 != null)
				{
					goto IL_0375;
				}
			}
			if (jobject_0 == null)
			{
				obj4 = null;
			}
			else
			{
				obj4 = jobject_0["params"];
				if (obj4 != null)
				{
					goto IL_0375;
				}
			}
			obj4 = jobject_0?["parameters"];
			goto IL_0375;
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = "Thieu tham so bat buoc 'tool_name' khi goi mcp_call_tool.";
		return;
		IL_0375:
		JToken jToken8 = (JToken)obj4;
		if (jToken8 != null && jToken8.Type != JTokenType.Null)
		{
			if (jToken8 is JObject jObject2)
			{
				jObject = (JObject)jObject2.DeepClone();
				if (jObject.Count == 1 && jObject["_json"] != null && jObject["_json"].Type == JTokenType.String)
				{
					string text3 = jObject["_json"].ToString().Trim();
					if (text3.StartsWith("{", StringComparison.Ordinal))
					{
						try
						{
							jObject = JObject.Parse(text3);
						}
						catch (JsonException ex)
						{
							mcpToolResult_0.Success = false;
							mcpToolResult_0.Error = "Tham so '_json' cua '" + text2 + "' khong phai JSON object hop le: " + ex.Message;
							return;
						}
					}
					else if (string.IsNullOrEmpty(text3))
					{
						jObject.Remove("_json");
					}
				}
			}
			else if (jToken8.Type == JTokenType.String)
			{
				string text4 = jToken8.ToString().Trim();
				if (!string.IsNullOrEmpty(text4))
				{
					try
					{
						jObject = JObject.Parse(text4);
					}
					catch (JsonException ex2)
					{
						mcpToolResult_0.Success = false;
						mcpToolResult_0.Error = "Tham so 'arguments' cua '" + text2 + "' khong phai JSON object hop le: " + ex2.Message;
						return;
					}
				}
			}
		}
		if (jobject_0 == null)
		{
			obj2 = null;
		}
		else
		{
			JToken? jToken9 = jobject_0["agent_id"];
			if (jToken9 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jToken9.ToString();
				if (obj2 != null)
				{
					goto IL_0129;
				}
			}
		}
		if (jobject_0 != null)
		{
			JToken? jToken10 = jobject_0["agentId"];
			if (jToken10 != null)
			{
				obj2 = jToken10.ToString();
				if (obj2 != null)
				{
					goto IL_0129;
				}
			}
			else
			{
				obj2 = null;
			}
		}
		else
		{
			obj2 = null;
		}
		JToken? jToken11 = jObject["agent_id"];
		if (jToken11 != null)
		{
			obj2 = jToken11.ToString();
			if (obj2 != null)
			{
				goto IL_0129;
			}
		}
		else
		{
			obj2 = null;
		}
		JToken? jToken12 = jObject["agentId"];
		if (jToken12 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = jToken12.ToString();
			if (obj2 != null)
			{
				goto IL_0129;
			}
		}
		McpCommand? mcpCommand2 = yq9LaFGuK2S;
		if (mcpCommand2 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = mcpCommand2.AgentId;
			if (obj2 != null)
			{
				goto IL_0129;
			}
		}
		obj2 = "default";
		goto IL_0129;
		IL_019a:
		string agentLabel = (string)obj3;
		McpToolResult mcpToolResult = MmYLaqNMBoq(new McpCommand
		{
			RequestId = mcpToolResult_0.RequestId,
			Action = text2,
			Params = jObject,
			AgentId = text,
			AgentLabel = agentLabel
		}, uiapplication_0);
		mcpToolResult_0.Success = mcpToolResult.Success;
		mcpToolResult_0.Data = mcpToolResult.Data ?? new JObject();
		mcpToolResult_0.Error = mcpToolResult.Error;
	}

	private static int fo9LaKxp518(string string_0, object object_2, string string_1, string string_2, string string_3)
	{
		if (!string.Equals(string_1, string_0, StringComparison.Ordinal))
		{
			int num = 0;
			string value = string_0.Replace(" ", "_");
			if (!string.IsNullOrEmpty(value) && string_1.IndexOf(value, StringComparison.Ordinal) >= 0)
			{
				num += 250;
			}
			if (string_2.IndexOf(string_0, StringComparison.Ordinal) >= 0)
			{
				num += 80;
			}
			int num2 = 0;
			for (int i = 0; i < ((Array)object_2).Length; i++)
			{
				string text = (string)((object[])object_2)[i];
				if (text.Length == 0)
				{
					continue;
				}
				bool flag = false;
				if (string_1.IndexOf(text, StringComparison.Ordinal) >= 0)
				{
					num += 50;
					flag = true;
				}
				if (string_2.IndexOf(text, StringComparison.Ordinal) >= 0)
				{
					num += 20;
					flag = true;
				}
				if (!string.IsNullOrEmpty(string_3) && string_3.IndexOf(text, StringComparison.Ordinal) >= 0)
				{
					num += 10;
					flag = true;
				}
				if (HY7LaYjJTQg.TryGetValue(text, out var value2) && value2 != null)
				{
					foreach (string value3 in value2)
					{
						if (string_1.IndexOf(value3, StringComparison.Ordinal) >= 0)
						{
							num += 40;
							flag = true;
						}
						else if (string_2.IndexOf(value3, StringComparison.Ordinal) >= 0)
						{
							num += 15;
							flag = true;
						}
					}
				}
				if (flag)
				{
					num2++;
				}
			}
			if (num2 == ((Array)object_2).Length && ((Array)object_2).Length > 1)
			{
				num += 100;
			}
			return num;
		}
		return 1000;
	}

	private static string TJ1LaE23uw1(JObject jobject_0)
	{
		if (!(jobject_0["properties"] is JObject { HasValues: not false } jObject))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (JProperty item in jObject.Properties())
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append(BbXLa4UoQNj(item.Name));
		}
		return stringBuilder.ToString();
	}

	private static string BbXLa4UoQNj(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = string_0.Normalize(NormalizationForm.FormD);
			StringBuilder stringBuilder = new StringBuilder(text.Length);
			foreach (char c in text)
			{
				if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
				{
					if (c == 'đ' || c == 'Đ')
					{
						stringBuilder.Append('d');
					}
					else
					{
						stringBuilder.Append(char.ToLowerInvariant(c));
					}
				}
			}
			return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
		}
		return string.Empty;
	}

	private static McpToolResult gOJLaoGZR9Z(string string_0)
	{
		JArray jArray = new JArray();
		JArray jArray2 = new JArray();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		MethodInfo[] array = KC1LauI4hu9();
		for (int i = 0; i < array.Length; i++)
		{
			McpToolAttribute customAttribute = array[i].GetCustomAttribute<McpToolAttribute>();
			if (customAttribute != null && !string.IsNullOrWhiteSpace(customAttribute.Name) && hashSet.Add(customAttribute.Name))
			{
				JObject jObject = new JObject
				{
					["name"] = customAttribute.Name,
					["description"] = customAttribute.Description,
					["inputSchema"] = McpToolSchemaValidator.kt5LKgZ2koZ(customAttribute.SchemaJson)
				};
				if (!McpToolSchemaValidator.IsValid(jObject))
				{
					jArray2.Add(new JValue((string?)jObject["name"]));
				}
				else
				{
					jArray.Add(jObject);
				}
			}
		}
		return new McpToolResult
		{
			RequestId = string_0,
			Success = true,
			Data = new JObject
			{
				["tools"] = jArray,
				["skipped_tools"] = jArray2
			}
		};
	}

	static McpToolDispatcher()
	{
		rcOLakPvhr9 = new object();
		x7tLaAy4Y92 = null;
		HY7LaYjJTQg = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
		{
			["dam"] = new string[5] { "beam", "beams", "framing", "girder", "frame" },
			["beam"] = new string[3] { "dam", "framing", "frame" },
			["dambien"] = new string[4] { "perimeter", "wind", "beam", "frame_loads" },
			["bien"] = new string[3] { "perimeter", "boundary", "wind" },
			["perimeter"] = new string[4] { "dam bien", "bien", "chu vi", "wind" },
			["cot"] = new string[3] { "column", "columns", "pillar" },
			["column"] = new string[1] { "cot" },
			["san"] = new string[5] { "slab", "slabs", "floor", "area", "diaphragm" },
			["slab"] = new string[3] { "san", "floor", "area" },
			["floor"] = new string[2] { "san", "slab" },
			["mong"] = new string[3] { "foundation", "footing", "pile" },
			["foundation"] = new string[3] { "mong", "footing", "pile" },
			["coc"] = new string[1] { "pile" },
			["pile"] = new string[1] { "coc" },
			["vach"] = new string[5] { "wall", "walls", "shearwall", "pier", "spandrel" },
			["loi"] = new string[5] { "wall", "walls", "pier", "core", "shearwall" },
			["tuong"] = new string[2] { "wall", "walls" },
			["wall"] = new string[4] { "vach", "loi", "tuong", "pier" },
			["pier"] = new string[4] { "vach", "loi", "wall", "pier_forces" },
			["spandrel"] = new string[4] { "lanh to", "dam noi", "wall", "pier" },
			["gio"] = new string[5] { "wind", "tcvn", "2737", "perimeter", "diaphragm" },
			["wind"] = new string[4] { "gio", "2737", "perimeter", "diaphragm" },
			["tai"] = new string[6] { "load", "loads", "case", "wind", "seismic", "assign" },
			["taitrong"] = new string[4] { "load", "loads", "case", "assign" },
			["load"] = new string[3] { "tai", "tai trong", "gan tai" },
			["loads"] = new string[3] { "tai", "tai trong", "gan tai" },
			["tohop"] = new string[3] { "combo", "combos", "combination" },
			["hop"] = new string[3] { "combo", "combos", "combination" },
			["combo"] = new string[4] { "to hop", "combination", "uls", "sls" },
			["daodong"] = new string[3] { "modal", "period", "frequency" },
			["dao"] = new string[2] { "modal", "period" },
			["dong"] = new string[3] { "modal", "seismic", "dynamic" },
			["modal"] = new string[3] { "dao dong", "chu ky", "mode" },
			["seismic"] = new string[4] { "dong dat", "khang chan", "9386", "eq" },
			["tam"] = new string[4] { "diaphragm", "slab", "area", "center" },
			["cung"] = new string[2] { "diaphragm", "rigid" },
			["tamcung"] = new string[2] { "diaphragm", "story_diaphragm" },
			["tamsan"] = new string[2] { "diaphragm", "story_diaphragm" },
			["diaphragm"] = new string[3] { "tam cung", "tam san", "story_diaphragm" },
			["goi"] = new string[3] { "support", "supports", "restraint" },
			["tua"] = new string[3] { "support", "supports", "restraint" },
			["goitua"] = new string[3] { "support", "supports", "restraint" },
			["ngam"] = new string[4] { "support", "supports", "fixed", "restraint" },
			["khop"] = new string[4] { "release", "releases", "pinned", "support" },
			["support"] = new string[4] { "goi tua", "ngam", "lien ket", "restraint" },
			["supports"] = new string[4] { "goi tua", "ngam", "lien ket", "restraint" },
			["release"] = new string[3] { "khop", "giai phong", "end release" },
			["releases"] = new string[3] { "khop", "giai phong", "end release" },
			["luoi"] = new string[2] { "grid", "grids" },
			["grid"] = new string[2] { "luoi", "truc" },
			["tang"] = new string[3] { "level", "levels", "story" },
			["level"] = new string[3] { "tang", "cao trinh", "story" },
			["thep"] = new string[3] { "rebar", "reinforcement", "stirrup" },
			["rebar"] = new string[2] { "thep", "cot thep" },
			["dai"] = new string[2] { "stirrup", "tie" },
			["stirrup"] = new string[1] { "dai" },
			["banve"] = new string[4] { "sheet", "view", "drafting", "drawing" },
			["to"] = new string[3] { "sheet", "combo", "combination" },
			["sheet"] = new string[2] { "ban ve", "khung ten" },
			["view"] = new string[3] { "mat bang", "mat cat", "drafting" },
			["dim"] = new string[2] { "dimension", "kich thuoc" },
			["dimension"] = new string[2] { "dim", "kich thuoc" },
			["tag"] = new string[3] { "ghi chu", "nhan", "annotation" },
			["cad"] = new string[2] { "autocad", "dwg" },
			["autocad"] = new string[2] { "cad", "dwg" }
		};
	}

	internal static bool fDH15mw7I6qIyVuRGWdk()
	{
		return Bd4Cs0w7fVShkZnNFT4D == null;
	}
}
