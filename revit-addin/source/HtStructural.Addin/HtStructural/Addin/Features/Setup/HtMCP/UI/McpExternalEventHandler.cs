using System;
using System.Collections.Generic;
using System.Diagnostics;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Setup.HtMCP.Models;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Setup.HtMCP.UI;

public class McpExternalEventHandler : IExternalEventHandler
{
	private readonly Dictionary<string, Queue<McpCommand>> kVmLKjAyVAI = new Dictionary<string, Queue<McpCommand>>(StringComparer.OrdinalIgnoreCase);

	private readonly List<string> TJOLKNAxsoU = new List<string>();

	private int DxnLKchrUGV;

	private static object OKLJo0w77xYpQ7GgMX5h;

	public void Execute(UIApplication uiapplication_0)
	{
		McpWebSocketServer.Instance.LastKnownUiApp = uiapplication_0;
		TcHLK9JLYZT();
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 0; i < 4; i++)
		{
			if (stopwatch.ElapsedMilliseconds >= 100L)
			{
				break;
			}
			TcHLK9JLYZT();
			McpCommand mcpCommand = oELLKxFs7Jl();
			if (mcpCommand == null)
			{
				break;
			}
			try
			{
				McpWebSocketServer.Instance.yEOLKZ3GyH9(mcpCommand, "working");
				McpToolResult mcpToolResult = McpToolDispatcher.MmYLaqNMBoq(mcpCommand, uiapplication_0);
				if (mcpToolResult == null)
				{
					mcpToolResult = new McpToolResult
					{
						RequestId = mcpCommand.RequestId,
						Success = false,
						Error = "Ket qua thuc thi rong (null)."
					};
				}
				McpWebSocketServer.Instance.Results.TryAdd(mcpCommand.RequestId, mcpToolResult);
				McpWebSocketServer.Instance.yEOLKZ3GyH9(mcpCommand, mcpToolResult.Success ? "done" : "error");
			}
			catch (Exception ex)
			{
				McpWebSocketServer.Instance.Results.TryAdd(mcpCommand.RequestId, new McpToolResult
				{
					RequestId = mcpCommand.RequestId,
					Success = false,
					Error = ex.Message
				});
				McpWebSocketServer.Instance.yEOLKZ3GyH9(mcpCommand, "error");
			}
		}
		TcHLK9JLYZT();
		if (g4XLKmPe0ff())
		{
			McpWebSocketServer.Instance.ExternalEvent?.Raise();
		}
	}

	private void TcHLK9JLYZT()
	{
		McpCommand result;
		while (McpWebSocketServer.Instance.CommandQueue.TryDequeue(out result))
		{
			if (result == null)
			{
				continue;
			}
			object obj;
			if (string.IsNullOrWhiteSpace(result.AgentId))
			{
				JObject jObject = result.Params;
				if (jObject != null)
				{
					JToken? jToken = jObject["agent_id"];
					if (jToken != null)
					{
						obj = jToken.ToString();
						if (obj != null)
						{
							goto IL_0065;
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
				JObject jObject2 = result.Params;
				if (jObject2 == null)
				{
					obj = null;
				}
				else
				{
					JToken? jToken2 = jObject2["agentId"];
					if (jToken2 == null)
					{
						obj = null;
					}
					else
					{
						obj = jToken2.ToString();
						if (obj != null)
						{
							goto IL_0065;
						}
					}
				}
				obj = "default";
			}
			else
			{
				obj = result.AgentId.Trim();
			}
			goto IL_0065;
			IL_0065:
			string text = (string)obj;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = "default";
			}
			result.AgentId = text;
			McpCommand mcpCommand;
			object obj2;
			if (string.IsNullOrWhiteSpace(result.AgentLabel))
			{
				mcpCommand = result;
				JObject jObject3 = result.Params;
				if (jObject3 != null)
				{
					JToken? jToken3 = jObject3["agent_label"];
					if (jToken3 == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = jToken3.ToString();
						if (obj2 != null)
						{
							goto IL_00c7;
						}
					}
				}
				else
				{
					obj2 = null;
				}
				JObject jObject4 = result.Params;
				if (jObject4 != null)
				{
					JToken? jToken4 = jObject4["agentLabel"];
					if (jToken4 == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = jToken4.ToString();
						if (obj2 != null)
						{
							goto IL_00c7;
						}
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = text;
				goto IL_00c7;
			}
			goto IL_00cc;
			IL_00c7:
			mcpCommand.AgentLabel = (string)obj2;
			goto IL_00cc;
			IL_00cc:
			if (!kVmLKjAyVAI.TryGetValue(text, out var value))
			{
				value = new Queue<McpCommand>();
				kVmLKjAyVAI[text] = value;
			}
			value.Enqueue(result);
			bool flag = false;
			for (int i = 0; i < TJOLKNAxsoU.Count; i++)
			{
				if (string.Equals(TJOLKNAxsoU[i], text, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				TJOLKNAxsoU.Add(text);
			}
		}
	}

	private McpCommand oELLKxFs7Jl()
	{
		int count = TJOLKNAxsoU.Count;
		if (count != 0)
		{
			if (DxnLKchrUGV >= count || DxnLKchrUGV < 0)
			{
				DxnLKchrUGV = 0;
			}
			for (int i = 0; i < count; i++)
			{
				int num = (DxnLKchrUGV + i) % count;
				string key = TJOLKNAxsoU[num];
				if (kVmLKjAyVAI.TryGetValue(key, out var value) && value.Count > 0)
				{
					DxnLKchrUGV = (num + 1) % count;
					return value.Dequeue();
				}
			}
			return null;
		}
		return null;
	}

	private bool g4XLKmPe0ff()
	{
		if (McpWebSocketServer.Instance.CommandQueue.IsEmpty)
		{
			foreach (KeyValuePair<string, Queue<McpCommand>> item in kVmLKjAyVAI)
			{
				if (item.Value != null && item.Value.Count > 0)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public string GetName()
	{
		return "MCP External Event Handler";
	}

	internal static bool HAeOv1w7Oh9kWtgsX2Q6()
	{
		return OKLJo0w77xYpQ7GgMX5h == null;
	}
}
