using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin;
using HtStructural.Addin.Features.Setup.HtAI.Commands;
using HtStructural.Addin.Features.Setup.HtMCP.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Setup.HtMCP.UI;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

public class HtAiExternalHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private IHtAiCopilotView? LaILSbvsoS9;

	[CompilerGenerated]
	private readonly ConcurrentQueue<HtAiActionRequest> skRLSvEkFTq = new ConcurrentQueue<HtAiActionRequest>();

	[CompilerGenerated]
	private HtAiActionType JOTLSBjA382;

	[CompilerGenerated]
	private string PWALSGQkye8 = string.Empty;

	[CompilerGenerated]
	private string K3FLShPTK0S = string.Empty;

	internal static object ItIOW3wu0NOXOI53orXY;

	public IHtAiCopilotView? View
	{
		[CompilerGenerated]
		get
		{
			return LaILSbvsoS9;
		}
		[CompilerGenerated]
		set
		{
			LaILSbvsoS9 = value;
		}
	}

	public HtAICopilotWindow? Window
	{
		get
		{
			return View as HtAICopilotWindow;
		}
		set
		{
			View = value;
		}
	}

	public ConcurrentQueue<HtAiActionRequest> ActionQueue
	{
		[CompilerGenerated]
		get
		{
			return skRLSvEkFTq;
		}
	}

	public HtAiActionType PendingAction
	{
		[CompilerGenerated]
		get
		{
			return JOTLSBjA382;
		}
		[CompilerGenerated]
		set
		{
			JOTLSBjA382 = value;
		}
	}

	public string ActionKey
	{
		[CompilerGenerated]
		get
		{
			return PWALSGQkye8;
		}
		[CompilerGenerated]
		set
		{
			PWALSGQkye8 = value;
		}
	}

	public string ActionPayload
	{
		[CompilerGenerated]
		get
		{
			return K3FLShPTK0S;
		}
		[CompilerGenerated]
		set
		{
			K3FLShPTK0S = value;
		}
	}

	[DllImport("user32.dll", EntryPoint = "PostMessage", SetLastError = true)]
	private static extern bool BBGLSmAvdHu(nint intptr_0, uint uint_0, nint intptr_1, nint intptr_2);

	public void KwFLSjbqwRI(HtAiActionType htAiActionType_1, string string_2 = "", string string_3 = "")
	{
		ActionQueue.Enqueue(new HtAiActionRequest
		{
			ActionType = htAiActionType_1,
			ActionKey = (string_2 ?? string.Empty),
			ActionPayload = (string_3 ?? string.Empty)
		});
	}

	public static void kBHLSN84Oyx(UIApplication? uiapplication_0 = null)
	{
		try
		{
			nint num = IntPtr.Zero;
			if (uiapplication_0 != null)
			{
				num = uiapplication_0.MainWindowHandle;
			}
			if (num == IntPtr.Zero && ExternalApp.CachedUiApp != null)
			{
				num = ExternalApp.CachedUiApp.MainWindowHandle;
			}
			if (num == IntPtr.Zero)
			{
				num = Process.GetCurrentProcess().MainWindowHandle;
			}
			if (num != IntPtr.Zero)
			{
				BBGLSmAvdHu(num, 0u, IntPtr.Zero, IntPtr.Zero);
			}
		}
		catch
		{
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (PendingAction != HtAiActionType.None)
		{
			ActionQueue.Enqueue(new HtAiActionRequest
			{
				ActionType = PendingAction,
				ActionKey = ActionKey,
				ActionPayload = ActionPayload
			});
			PendingAction = HtAiActionType.None;
			ActionKey = string.Empty;
			ActionPayload = string.Empty;
		}
		int num = 0;
		HtAiActionRequest result;
		while (ActionQueue.TryDequeue(out result) && num < 100)
		{
			num++;
			NX1LScICAEP(uiapplication_0, result.ActionType, result.ActionKey, result.ActionPayload);
			if (PendingAction != HtAiActionType.None)
			{
				ActionQueue.Enqueue(new HtAiActionRequest
				{
					ActionType = PendingAction,
					ActionKey = ActionKey,
					ActionPayload = ActionPayload
				});
				PendingAction = HtAiActionType.None;
				ActionKey = string.Empty;
				ActionPayload = string.Empty;
			}
		}
	}

	private void NX1LScICAEP(UIApplication uiapplication_0, HtAiActionType htAiActionType_1, string string_2, string string_3)
	{
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		Document document = activeUIDocument?.Document;
		try
		{
			switch (htAiActionType_1)
			{
			case HtAiActionType.RefreshScope:
				if (document?.ActiveView != null)
				{
					string name = document.ActiveView.Name;
					string text2 = document.ActiveView.ViewType.ToString();
					View?.UpdateActiveScope(text2 + ": " + name);
				}
				break;
			case HtAiActionType.PickElement:
				if (activeUIDocument == null || document == null)
				{
					break;
				}
				try
				{
					ICollection<ElementId> elementIds = activeUIDocument.Selection.GetElementIds();
					List<Element> list = new List<Element>();
					if (elementIds != null && elementIds.Count > 0)
					{
						foreach (ElementId item in elementIds)
						{
							Element element = document.GetElement(item);
							if (element != null && element.Category != null)
							{
								list.Add(element);
							}
						}
					}
					if (list.Count == 0)
					{
						SelectionPromptBanner.Show("CHON CAU KIEN", "Click hoac quet chon cau kien tren ban ve", "Nhan FINISH tren thanh Options de hoan tat");
						try
						{
							IList<Reference> list2 = activeUIDocument.Selection.PickObjects(ObjectType.Element, "Quet chon cac cau kien tren ban ve...");
							if (list2 != null && list2.Count > 0)
							{
								foreach (Reference item2 in list2)
								{
									Element element2 = document.GetElement(item2);
									if (element2 != null && element2.Category != null)
									{
										list.Add(element2);
									}
								}
							}
						}
						finally
						{
							SelectionPromptBanner.kgo9bEPQU1();
						}
					}
					if (list.Count <= 0)
					{
						View?.ShowStatusNotification("Khong co cau kien nao duoc chon.");
						break;
					}
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(31, 1, stringBuilder2);
					handler.AppendLiteral("[Da chon ");
					handler.AppendFormatted(list.Count);
					handler.AppendLiteral(" cau kien tren Revit]:");
					stringBuilder3.AppendLine(ref handler);
					foreach (IGrouping<string, Element> item3 in list.GroupBy((Element e) =>
					{
						Category category = e.Category;
						object obj3;
						if (category != null)
						{
							obj3 = category.Name;
							if (obj3 != null)
							{
								goto IL_001c;
							}
						}
						else
						{
							obj3 = null;
						}
						obj3 = "Khac";
						goto IL_001c;
						IL_001c:
						return (string)obj3;
					}))
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder4 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(15, 2, stringBuilder2);
						handler.AppendLiteral("* ");
						handler.AppendFormatted(item3.Key);
						handler.AppendLiteral(" (");
						handler.AppendFormatted(item3.Count());
						handler.AppendLiteral(" cau kien):");
						stringBuilder4.AppendLine(ref handler);
						using IEnumerator<Element> enumerator4 = item3.GetEnumerator();
						string text9;
						object obj2;
						string value;
						StringBuilder stringBuilder5;
						Element current4;
						for (; enumerator4.MoveNext(); text9 = (string)obj2, value = ((!string.IsNullOrEmpty(text9)) ? (" [Mark: " + text9 + "]") : string.Empty), stringBuilder2 = stringBuilder, stringBuilder5 = stringBuilder2, handler = new StringBuilder.AppendInterpolatedStringHandler(11, 3, stringBuilder2), handler.AppendLiteral("  - "), handler.AppendFormatted(current4.Name), handler.AppendFormatted(value), handler.AppendLiteral(" (ID: "), handler.AppendFormatted(current4.Id), handler.AppendLiteral(")"), stringBuilder5.AppendLine(ref handler))
						{
							current4 = enumerator4.Current;
							Parameter parameter = current4.get_Parameter(BuiltInParameter.DOOR_NUMBER);
							if (parameter != null)
							{
								obj2 = parameter.AsString();
								if (obj2 != null)
								{
									continue;
								}
							}
							else
							{
								obj2 = null;
							}
							obj2 = string.Empty;
						}
					}
					View?.OnElementsPicked(stringBuilder.ToString().TrimEnd());
					break;
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					View?.ShowStatusNotification("Da huy thao tac chon cau kien.");
					break;
				}
			case HtAiActionType.ExecuteSkillAction:
				if (string.IsNullOrEmpty(string_2))
				{
					break;
				}
				try
				{
					if (!string_2.StartsWith("mcp_", StringComparison.OrdinalIgnoreCase) && !string_2.StartsWith("fem_", StringComparison.OrdinalIgnoreCase) && !string_2.StartsWith("revit_", StringComparison.OrdinalIgnoreCase) && !string_2.StartsWith("etabs_", StringComparison.OrdinalIgnoreCase) && !string_2.StartsWith("safe_", StringComparison.OrdinalIgnoreCase) && !string_2.StartsWith("robot_", StringComparison.OrdinalIgnoreCase) && !string_2.StartsWith("autocad_", StringComparison.OrdinalIgnoreCase) && !McpToolDispatcher.euZLa1R6rZb(string_2))
					{
						BtTLSTurSxc(uiapplication_0, string_2, string_3);
						break;
					}
					string text3 = (string_3 ?? string.Empty).Trim();
					JObject jObject;
					if (string.IsNullOrEmpty(text3))
					{
						jObject = new JObject();
					}
					else if (!text3.StartsWith("{", StringComparison.Ordinal))
					{
						jObject = new JObject();
					}
					else
					{
						try
						{
							jObject = JObject.Parse(text3);
						}
						catch (JsonException ex)
						{
							string text4 = "Lỗi cú pháp JSON khi gọi (" + string_2 + "): " + ex.Message;
							string fullJsonForLlm = p8XLSPYN4Sp(string_2, bool_0: false, null, text4);
							View?.ShowStatusNotification(text4);
							View?.OnSkillActionExecuted(HtAiExecutionEnvelope.Pack(string_2, success: false, text4, fullJsonForLlm));
							break;
						}
					}
					McpToolResult mcpToolResult = McpToolDispatcher.MmYLaqNMBoq(new McpCommand
					{
						Action = string_2,
						Params = jObject
					}, uiapplication_0);
					string text5;
					object obj;
					if (mcpToolResult.Success || mcpToolResult.Error == null || mcpToolResult.Error.IndexOf("Khong tim thay tool", StringComparison.OrdinalIgnoreCase) < 0 || !AiSkillRegistry.Instance.b8hLu1oiGZ4().Any((IAiSkill s) => s.eMhhGcQm3b5(string_2)))
					{
						text5 = k8sLS3TJOpD(mcpToolResult.Data);
						if (!mcpToolResult.Success)
						{
							obj = "Lỗi MCP (" + string_2 + "): " + (mcpToolResult.Error ?? "Không rõ");
						}
						else
						{
							JObject data = mcpToolResult.Data;
							if (data != null)
							{
								JToken? jToken = data["message"];
								if (jToken != null)
								{
									obj = jToken.ToString();
									if (obj != null)
									{
										goto IL_0528;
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
							obj = "Thực thi thành công: " + string_2;
						}
						goto IL_0528;
					}
					BtTLSTurSxc(uiapplication_0, string_2, string_3);
					break;
					IL_0528:
					string text6 = (string)obj;
					if (!string.IsNullOrWhiteSpace(text5))
					{
						if (mcpToolResult.Success && text6.IndexOf("[OUTPUT_IMAGE]:", StringComparison.OrdinalIgnoreCase) < 0 && File.Exists(text5))
						{
							text6 = text6.TrimEnd() + "\n[OUTPUT_IMAGE]: " + text5;
						}
					}
					else
					{
						text5 = HtAiExecutionEnvelope.ExtractOutputImageTagPath(text6);
					}
					if (mcpToolResult.Success && text6.IndexOf("[OUTPUT_FILE]:", StringComparison.OrdinalIgnoreCase) < 0)
					{
						string text7 = RHfLSZ8ajHe(mcpToolResult.Data);
						if (!string.IsNullOrWhiteSpace(text7) && !string.Equals(text7, text5, StringComparison.OrdinalIgnoreCase) && File.Exists(text7))
						{
							text6 = text6.TrimEnd() + "\n[OUTPUT_FILE]: " + text7;
						}
					}
					string fullJsonForLlm2 = p8XLSPYN4Sp(string_2, mcpToolResult.Success, mcpToolResult.Data, mcpToolResult.Error);
					if (!mcpToolResult.Success)
					{
						View?.ShowStatusNotification(text6);
					}
					View?.OnSkillActionExecuted(HtAiExecutionEnvelope.Pack(string_2, mcpToolResult.Success, text6, fullJsonForLlm2, text5));
					break;
				}
				catch (Exception ex2)
				{
					string text8 = "Lỗi thực thi (" + string_2 + "): " + ex2.Message;
					string fullJsonForLlm3 = p8XLSPYN4Sp(string_2, bool_0: false, null, ex2.Message);
					View?.ShowStatusNotification(text8);
					View?.OnSkillActionExecuted(HtAiExecutionEnvelope.Pack(string_2, success: false, text8, fullJsonForLlm3));
					break;
				}
			case HtAiActionType.CaptureViewport:
			{
				if (document == null)
				{
					break;
				}
				View activeView = document.ActiveView;
				if (activeView != null && activeView.ViewType != ViewType.Schedule && activeView.ViewType != ViewType.DrawingSheet)
				{
					string text = ActiveViewImageExporter.Je7L7HbhJPE(document);
					if (string.IsNullOrEmpty(text))
					{
						View?.ShowStatusNotification("Khong the xuat anh Viewport. Vui long kiem tra lai View.");
					}
					else
					{
						View?.OnViewportCaptured(text);
					}
				}
				else
				{
					View?.ShowStatusNotification("Khong the chup View Schedule hoac Sheet. Vui long mo Mat bang, Mat cat hoac 3D.");
				}
				break;
			}
			}
		}
		catch (Exception ex4)
		{
			View?.ShowStatusNotification("Loi thuc thi Revit: " + ex4.Message);
		}
	}

	private void BtTLSTurSxc(UIApplication uiapplication_0, string string_2, string string_3)
	{
		string text = AiSkillRegistry.Instance.nRJLuOjP1f4(uiapplication_0, string_2, string_3) ?? string.Empty;
		bool flag = !HtAiExecutionEnvelope.LooksLikePlainError(text);
		string text2 = HtAiExecutionEnvelope.ExtractOutputImageTagPath(text);
		JObject jObject = new JObject { ["message"] = text };
		if (!string.IsNullOrEmpty(text2))
		{
			jObject["preview_image_path"] = text2;
		}
		string fullJsonForLlm = p8XLSPYN4Sp(string_2, flag, (!flag) ? null : jObject, flag ? null : text);
		if (!flag)
		{
			View?.ShowStatusNotification(text);
		}
		View?.OnSkillActionExecuted(HtAiExecutionEnvelope.Pack(string_2, flag, text, fullJsonForLlm, text2));
	}

	private static string? k8sLS3TJOpD(JObject? jobject_0)
	{
		if (jobject_0 != null)
		{
			string text = jobject_0["preview_image_path"]?.ToString();
			if (string.IsNullOrWhiteSpace(text))
			{
				text = jobject_0["image_path"]?.ToString();
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				text = jobject_0["preview_path"]?.ToString();
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				text = jobject_0["preview_image"]?.ToString();
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			return text.Trim();
		}
		return null;
	}

	private static string? RHfLSZ8ajHe(JObject? jobject_0)
	{
		if (jobject_0 == null)
		{
			return null;
		}
		string text = jobject_0["report_path"]?.ToString();
		if (string.IsNullOrWhiteSpace(text))
		{
			text = jobject_0["excel_path"]?.ToString();
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = jobject_0["excel_file"]?.ToString();
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = jobject_0["dwg_path"]?.ToString();
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = jobject_0["lsp_path"]?.ToString();
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = jobject_0["output_path"]?.ToString();
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = jobject_0["file_path"]?.ToString();
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		return text.Trim();
	}

	private static string p8XLSPYN4Sp(string string_2, bool bool_0, JObject? rawData, string? error, int int_0 = 180000)
	{
		JObject jObject = ((rawData == null) ? null : cvSLSRbwH9S((JObject)rawData.DeepClone()));
		JObject jObject2 = new JObject
		{
			["success"] = bool_0,
			["tool"] = string_2 ?? string.Empty,
			["data"] = jObject,
			["error"] = error
		};
		string text = JsonConvert.SerializeObject(jObject2, Formatting.None);
		if (text.Length <= int_0)
		{
			return text;
		}
		int length = text.Length;
		if (jObject != null)
		{
			JObject jObject3 = VVMLSJ8VkSC((JObject)jObject.DeepClone(), 200, 25000);
			jObject3["_truncated"] = true;
			jObject3["_original_json_chars"] = length;
			jObject2["data"] = jObject3;
			string text2 = JsonConvert.SerializeObject(jObject2, Formatting.None);
			if (text2.Length <= int_0)
			{
				return text2;
			}
			JObject jObject4 = VVMLSJ8VkSC((JObject)jObject.DeepClone(), 80, 10000);
			jObject4["_truncated"] = true;
			jObject4["_original_json_chars"] = length;
			jObject2["data"] = jObject4;
			string text3 = JsonConvert.SerializeObject(jObject2, Formatting.None);
			if (text3.Length <= int_0)
			{
				return text3;
			}
		}
		JObject jObject5 = new JObject
		{
			["_truncated"] = true,
			["_original_json_chars"] = length,
			["_truncation_note"] = "Du lieu vuot nguong 180000 ky tu nen da rut gon cac mang chi tiet; co the phan trang qua offset/limit hoac loc theo tang/mark."
		};
		if (jObject != null)
		{
			foreach (JProperty item in jObject.Properties())
			{
				if (item.Value.Type == JTokenType.Boolean || item.Value.Type == JTokenType.Integer || item.Value.Type == JTokenType.Float)
				{
					jObject5[item.Name] = item.Value.DeepClone();
				}
				else if (item.Value.Type != JTokenType.String)
				{
					if (item.Value is JArray jArray)
					{
						jObject5[item.Name + "_count"] = jArray.Count;
					}
				}
				else
				{
					string text4 = item.Value.ToString();
					int num = (string.Equals(item.Name, "message", StringComparison.OrdinalIgnoreCase) ? 40000 : 4000);
					jObject5[item.Name] = ((text4.Length > num) ? (text4.Substring(0, num) + "...[truncated]") : text4);
				}
			}
		}
		string text5 = error;
		if (!string.IsNullOrEmpty(text5) && text5.Length > 12000)
		{
			text5 = text5.Substring(0, 12000) + "...[truncated]";
		}
		string text6 = JsonConvert.SerializeObject(new JObject
		{
			["success"] = bool_0,
			["tool"] = string_2 ?? string.Empty,
			["data"] = jObject5,
			["error"] = text5
		}, Formatting.None);
		int num2;
		object obj;
		if (text6.Length > int_0)
		{
			num2 = Math.Max(200, int_0 / 2 - 2000);
			if (jObject != null)
			{
				JToken? jToken = jObject["message"];
				if (jToken != null)
				{
					obj = jToken.ToString();
					if (obj != null)
					{
						goto IL_0136;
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
			obj = text;
			goto IL_0136;
		}
		return text6;
		IL_0136:
		string text7 = (string)obj;
		if (text7.Length > num2)
		{
			text7 = text7.Substring(0, num2) + "...[truncated]";
		}
		if (!string.IsNullOrEmpty(text5) && text5.Length > 4000)
		{
			text5 = text5.Substring(0, 4000) + "...[truncated]";
		}
		return JsonConvert.SerializeObject(new JObject
		{
			["success"] = bool_0,
			["tool"] = string_2 ?? string.Empty,
			["data"] = new JObject
			{
				["_truncated"] = true,
				["_original_json_chars"] = length,
				["message"] = text7
			},
			["error"] = text5
		}, Formatting.None);
	}

	private static JObject cvSLSRbwH9S(JObject jobject_0)
	{
		foreach (JProperty item in jobject_0.Properties().ToList())
		{
			string name = item.Name;
			if (item.Value.Type != JTokenType.String)
			{
				if (!(item.Value is JObject jobject_1))
				{
					if (!(item.Value is JArray jArray))
					{
						continue;
					}
					for (int i = 0; i < jArray.Count; i++)
					{
						if (jArray[i] is JObject jobject_2)
						{
							cvSLSRbwH9S(jobject_2);
						}
					}
				}
				else
				{
					cvSLSRbwH9S(jobject_1);
				}
			}
			else
			{
				string text = item.Value.ToString();
				if ((name.IndexOf("base64", StringComparison.OrdinalIgnoreCase) >= 0 || text.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase)) && text.Length > 512)
				{
					item.Value = $"[base64_omitted_chars={text.Length}]";
				}
			}
		}
		return jobject_0;
	}

	private static JObject VVMLSJ8VkSC(JObject jobject_0, int int_0, int int_1)
	{
		foreach (JProperty item in jobject_0.Properties().ToList())
		{
			item.Value = nlMLSDoN4gk(item.Value, int_0, int_1, 0);
		}
		return jobject_0;
	}

	private static JToken nlMLSDoN4gk(JToken jtoken_0, int int_0, int int_1, int int_2)
	{
		if (jtoken_0.Type != JTokenType.String)
		{
			if (!(jtoken_0 is JArray jArray))
			{
				if (!(jtoken_0 is JObject jObject))
				{
					return jtoken_0;
				}
				if (int_2 < 10)
				{
					foreach (JProperty item in jObject.Properties().ToList())
					{
						item.Value = nlMLSDoN4gk(item.Value, int_0, int_1, int_2 + 1);
					}
					return jObject;
				}
				return new JValue("[nested_object_truncated]");
			}
			int val = ((int_2 != 0) ? Math.Max(30, int_0 / 2) : int_0);
			JArray jArray2 = new JArray();
			int num = Math.Min(jArray.Count, val);
			for (int i = 0; i < num; i++)
			{
				jArray2.Add(nlMLSDoN4gk(jArray[i], int_0, int_1, int_2 + 1));
			}
			if (jArray.Count > num)
			{
				jArray2.Add(new JObject
				{
					["_truncated_items"] = jArray.Count - num,
					["_total_items"] = jArray.Count
				});
			}
			return jArray2;
		}
		string text = jtoken_0.ToString();
		if (text.Length > int_1)
		{
			return new JValue(text.Substring(0, int_1) + $"...[truncated {text.Length - int_1} chars]");
		}
		return jtoken_0;
	}

	public string GetName()
	{
		return "HtAiCopilotHandler";
	}

	internal static bool GXhYcXwu2m1wAIq2SNae()
	{
		return ItIOW3wu0NOXOI53orXY == null;
	}
}
