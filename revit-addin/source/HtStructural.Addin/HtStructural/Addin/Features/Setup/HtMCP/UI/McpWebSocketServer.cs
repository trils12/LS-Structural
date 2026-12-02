using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Setup.HtMCP.Models;
using HtStructural.Addin.Features.Rebar.Column.Main;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Setup.HtMCP.UI;

public class McpWebSocketServer
{
	private static McpWebSocketServer jFYLKGbicMe;

	private HttpListener DyULKh5hhjS;

	private bool JQnLKwxJgoM;

	private CancellationTokenSource SRGLKQHIHc5;

	[CompilerGenerated]
	private ConcurrentQueue<McpCommand> RIILK6ndHpy;

	[CompilerGenerated]
	private ConcurrentDictionary<string, McpToolResult> WVGLKrbCJ3a;

	[CompilerGenerated]
	private Action<string> R1YLKXQ1H2u;

	[CompilerGenerated]
	private Action<string, string, string, string> l64LK03uxiw;

	[CompilerGenerated]
	private ExternalEvent BvBLK2XyRVw;

	[CompilerGenerated]
	private UIApplication FfaLKfy34nO;

	[CompilerGenerated]
	private bool sTQLKIjMP9V = true;

	[CompilerGenerated]
	private bool XreLKygWXmK = true;

	[CompilerGenerated]
	private bool U3KLKSU4lvw = true;

	[CompilerGenerated]
	private bool nm4LKW9c7r4 = true;

	[CompilerGenerated]
	private bool yffLK8hLcw5 = true;

	[CompilerGenerated]
	private bool v6jLK5s70TA = true;

	[CompilerGenerated]
	private int pHELKudMJ77 = 7777;

	private static object oDkdqrw7g7fp6YbcZUCO;

	public ConcurrentQueue<McpCommand> CommandQueue
	{
		[CompilerGenerated]
		get
		{
			return RIILK6ndHpy;
		}
		[CompilerGenerated]
		private set
		{
			RIILK6ndHpy = value;
		}
	}

	public ConcurrentDictionary<string, McpToolResult> Results
	{
		[CompilerGenerated]
		get
		{
			return WVGLKrbCJ3a;
		}
		[CompilerGenerated]
		private set
		{
			WVGLKrbCJ3a = value;
		}
	}

	public ExternalEvent ExternalEvent
	{
		[CompilerGenerated]
		get
		{
			return BvBLK2XyRVw;
		}
		[CompilerGenerated]
		set
		{
			BvBLK2XyRVw = value;
		}
	}

	public UIApplication LastKnownUiApp
	{
		[CompilerGenerated]
		get
		{
			return FfaLKfy34nO;
		}
		[CompilerGenerated]
		set
		{
			FfaLKfy34nO = value;
		}
	}

	public static McpWebSocketServer Instance => jFYLKGbicMe ?? (jFYLKGbicMe = new McpWebSocketServer());

	public bool IsRunning => JQnLKwxJgoM;

	public bool IsRevitMcpEnabled
	{
		[CompilerGenerated]
		get
		{
			return sTQLKIjMP9V;
		}
		[CompilerGenerated]
		set
		{
			sTQLKIjMP9V = value;
		}
	}

	public bool IsEtabsMcpEnabled
	{
		[CompilerGenerated]
		get
		{
			return XreLKygWXmK;
		}
		[CompilerGenerated]
		set
		{
			XreLKygWXmK = value;
		}
	}

	public bool IsSafeMcpEnabled
	{
		[CompilerGenerated]
		get
		{
			return U3KLKSU4lvw;
		}
		[CompilerGenerated]
		set
		{
			U3KLKSU4lvw = value;
		}
	}

	public bool IsRobotMcpEnabled
	{
		[CompilerGenerated]
		get
		{
			return nm4LKW9c7r4;
		}
		[CompilerGenerated]
		set
		{
			nm4LKW9c7r4 = value;
		}
	}

	public bool IsAutocadMcpEnabled
	{
		[CompilerGenerated]
		get
		{
			return yffLK8hLcw5;
		}
		[CompilerGenerated]
		set
		{
			yffLK8hLcw5 = value;
		}
	}

	public bool IsFemMcpEnabled
	{
		[CompilerGenerated]
		get
		{
			return v6jLK5s70TA;
		}
		[CompilerGenerated]
		set
		{
			v6jLK5s70TA = value;
		}
	}

	public int RunningPort
	{
		[CompilerGenerated]
		get
		{
			return pHELKudMJ77;
		}
		[CompilerGenerated]
		private set
		{
			pHELKudMJ77 = value;
		}
	}

	public event Action<string> OnLogMessage
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = R1YLKXQ1H2u;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref R1YLKXQ1H2u, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = R1YLKXQ1H2u;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref R1YLKXQ1H2u, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string, string, string, string> OnAgentActivity
	{
		[CompilerGenerated]
		add
		{
			Action<string, string, string, string> action = l64LK03uxiw;
			Action<string, string, string, string> action2;
			do
			{
				action2 = action;
				Action<string, string, string, string> value2 = (Action<string, string, string, string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref l64LK03uxiw, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, string, string, string> action = l64LK03uxiw;
			Action<string, string, string, string> action2;
			do
			{
				action2 = action;
				Action<string, string, string, string> value2 = (Action<string, string, string, string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref l64LK03uxiw, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void yEOLKZ3GyH9(McpCommand mcpCommand_0, string string_0)
	{
		try
		{
			object obj;
			if (string.IsNullOrWhiteSpace(mcpCommand_0?.AgentId))
			{
				if (mcpCommand_0 == null)
				{
					obj = null;
				}
				else
				{
					JObject jObject = mcpCommand_0.Params;
					if (jObject == null)
					{
						obj = null;
					}
					else
					{
						JToken? jToken = jObject["agent_id"];
						if (jToken == null)
						{
							obj = null;
						}
						else
						{
							obj = jToken.ToString();
							if (obj != null)
							{
								goto IL_0027;
							}
						}
					}
				}
				if (mcpCommand_0 == null)
				{
					obj = null;
				}
				else
				{
					JObject jObject2 = mcpCommand_0.Params;
					if (jObject2 == null)
					{
						obj = null;
					}
					else
					{
						JToken? jToken2 = jObject2["agentId"];
						if (jToken2 != null)
						{
							obj = jToken2.ToString();
							if (obj != null)
							{
								goto IL_0027;
							}
						}
						else
						{
							obj = null;
						}
					}
				}
				obj = "default";
			}
			else
			{
				obj = mcpCommand_0.AgentId;
			}
			goto IL_0027;
			IL_0027:
			string text = (string)obj;
			object obj2;
			if (!string.IsNullOrWhiteSpace(mcpCommand_0?.AgentLabel))
			{
				obj2 = mcpCommand_0.AgentLabel;
			}
			else
			{
				if (mcpCommand_0 == null)
				{
					obj2 = null;
				}
				else
				{
					JObject jObject3 = mcpCommand_0.Params;
					if (jObject3 == null)
					{
						obj2 = null;
					}
					else
					{
						JToken? jToken3 = jObject3["agent_label"];
						if (jToken3 != null)
						{
							obj2 = jToken3.ToString();
							if (obj2 != null)
							{
								goto IL_0041;
							}
						}
						else
						{
							obj2 = null;
						}
					}
				}
				if (mcpCommand_0 == null)
				{
					obj2 = null;
				}
				else
				{
					JObject jObject4 = mcpCommand_0.Params;
					if (jObject4 != null)
					{
						JToken? jToken4 = jObject4["agentLabel"];
						if (jToken4 != null)
						{
							obj2 = jToken4.ToString();
							if (obj2 != null)
							{
								goto IL_0041;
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
				}
				obj2 = text;
			}
			goto IL_0041;
			IL_0054:
			object obj3;
			string text2 = (string)obj3;
			string text3;
			l64LK03uxiw?.Invoke(text, text3, text2, string_0);
			AgentSwarmHudWindow.jbQLoTyT5RJ(text, text3, text2, string_0);
			return;
			IL_0041:
			text3 = (string)obj2;
			if (mcpCommand_0 != null)
			{
				obj3 = mcpCommand_0.Action;
				if (obj3 != null)
				{
					goto IL_0054;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "";
			goto IL_0054;
		}
		catch
		{
		}
	}

	private McpWebSocketServer()
	{
		CommandQueue = new ConcurrentQueue<McpCommand>();
		Results = new ConcurrentDictionary<string, McpToolResult>();
	}

	public void Start()
	{
		if (JQnLKwxJgoM)
		{
			return;
		}
		SRGLKQHIHc5 = new CancellationTokenSource();
		int num = 7777;
		bool flag = false;
		while (num < 7790 && !flag)
		{
			try
			{
				DyULKh5hhjS = new HttpListener();
				DyULKh5hhjS.Prefixes.Add($"http://127.0.0.1:{num}/");
				DyULKh5hhjS.Start();
				flag = true;
				RunningPort = num;
			}
			catch (HttpListenerException)
			{
				num++;
			}
		}
		if (!flag)
		{
			throw new Exception("Khong the tim thay cong mang ranh de khoi dong HttpListener (tu 7777 den 7790).");
		}
		JQnLKwxJgoM = true;
		R1YLKXQ1H2u?.Invoke($"[{DateTime.Now:HH:mm:ss}] Server started on ws://127.0.0.1:{RunningPort}");
		Task.Run(() => DbILKRschLP(SRGLKQHIHc5.Token));
	}

	public void BR6LKPK0D6m()
	{
		if (JQnLKwxJgoM)
		{
			JQnLKwxJgoM = false;
			SRGLKQHIHc5?.Cancel();
			DyULKh5hhjS?.Stop();
			DyULKh5hhjS?.Close();
			R1YLKXQ1H2u?.Invoke($"[{DateTime.Now:HH:mm:ss}] Server stopped");
		}
	}

	private async Task DbILKRschLP(CancellationToken cancellationToken_0)
	{
		while (!cancellationToken_0.IsCancellationRequested && JQnLKwxJgoM)
		{
			try
			{
				HttpListenerContext context = await DyULKh5hhjS.GetContextAsync();
				if (context.Request.IsWebSocketRequest)
				{
					R1YLKXQ1H2u?.Invoke($"[{DateTime.Now:HH:mm:ss}] Client connected");
					Hx5LKJh8BkM((await context.AcceptWebSocketAsync(null)).WebSocket, cancellationToken_0);
					continue;
				}
				string path = "f:\\00_HtCode\\Tools\\FamilyStudio\\index.html";
				if (File.Exists(path))
				{
					byte[] array = File.ReadAllBytes(path);
					context.Response.ContentType = "text/html; charset=utf-8";
					context.Response.ContentLength64 = array.Length;
					context.Response.StatusCode = 200;
					await context.Response.OutputStream.WriteAsync(array, 0, array.Length);
					context.Response.Close();
				}
				else
				{
					context.Response.StatusCode = 400;
					context.Response.Close();
				}
			}
			catch
			{
			}
		}
	}

	private async Task Hx5LKJh8BkM(WebSocket webSocket_0, CancellationToken cancellationToken_0)
	{
		byte[] buffer = new byte[16384];
		SemaphoreSlim sendLock = new SemaphoreSlim(1, 1);
		while (webSocket_0.State == WebSocketState.Open && !cancellationToken_0.IsCancellationRequested)
		{
			try
			{
				using MemoryStream ms = new MemoryStream();
				WebSocketReceiveResult webSocketReceiveResult;
				do
				{
					webSocketReceiveResult = await webSocket_0.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken_0);
					if (webSocketReceiveResult.MessageType == WebSocketMessageType.Close)
					{
						break;
					}
					ms.Write(buffer, 0, webSocketReceiveResult.Count);
				}
				while (!webSocketReceiveResult.EndOfMessage);
				McpCommand mcpCommand;
				string text;
				if (webSocketReceiveResult.MessageType != WebSocketMessageType.Close)
				{
					if (webSocketReceiveResult.MessageType != WebSocketMessageType.Text)
					{
						continue;
					}
					mcpCommand = JsonConvert.DeserializeObject<McpCommand>(Encoding.UTF8.GetString(ms.ToArray()));
					if (mcpCommand == null)
					{
						continue;
					}
					if (string.IsNullOrWhiteSpace(mcpCommand.RequestId))
					{
						mcpCommand.RequestId = Guid.NewGuid().ToString();
					}
					if (!string.IsNullOrWhiteSpace(mcpCommand.AgentId))
					{
						goto IL_0126;
					}
					JObject jObject = mcpCommand.Params;
					if (jObject != null)
					{
						JToken? jToken = jObject["agent_id"];
						if (jToken != null)
						{
							text = jToken.ToString();
							if (text != null)
							{
								goto IL_0356;
							}
						}
					}
					JObject jObject2 = mcpCommand.Params;
					if (jObject2 != null)
					{
						JToken? jToken2 = jObject2["agentId"];
						if (jToken2 != null)
						{
							text = jToken2.ToString();
							if (text != null)
							{
								goto IL_0356;
							}
						}
					}
					text = "default";
					goto IL_0356;
				}
				R1YLKXQ1H2u?.Invoke($"[{DateTime.Now:HH:mm:ss}] Client disconnected");
				await webSocket_0.CloseAsync(WebSocketCloseStatus.NormalClosure, "", cancellationToken_0);
				break;
				IL_0126:
				if (!string.IsNullOrWhiteSpace(mcpCommand.AgentLabel))
				{
					goto IL_0136;
				}
				JObject jObject3 = mcpCommand.Params;
				string text2;
				if (jObject3 != null)
				{
					JToken? jToken3 = jObject3["agent_label"];
					if (jToken3 != null)
					{
						text2 = jToken3.ToString();
						if (text2 != null)
						{
							goto IL_02db;
						}
					}
				}
				JObject jObject4 = mcpCommand.Params;
				if (jObject4 != null)
				{
					JToken? jToken4 = jObject4["agentLabel"];
					if (jToken4 != null)
					{
						text2 = jToken4.ToString();
						if (text2 != null)
						{
							goto IL_02db;
						}
					}
				}
				text2 = mcpCommand.AgentId;
				goto IL_02db;
				IL_0136:
				R1YLKXQ1H2u?.Invoke($"[{DateTime.Now:HH:mm:ss}] Received command: {mcpCommand.Action} (Agent: {mcpCommand.AgentId}, Size: {ms.Length} bytes)");
				rIWLKDSb1T3(webSocket_0, sendLock, mcpCommand, cancellationToken_0);
				goto end_IL_0000;
				IL_0356:
				mcpCommand.AgentId = text;
				goto IL_0126;
				IL_02db:
				mcpCommand.AgentLabel = text2;
				goto IL_0136;
				end_IL_0000:;
			}
			catch (Exception ex)
			{
				R1YLKXQ1H2u?.Invoke($"[{DateTime.Now:HH:mm:ss}] WebSocket error: {ex.Message}");
				break;
			}
		}
	}

	private async Task rIWLKDSb1T3(WebSocket webSocket_0, SemaphoreSlim semaphoreSlim_0, McpCommand mcpCommand_0, CancellationToken cancellationToken_0)
	{
		try
		{
			byte[] responseBytes;
			if (mcpCommand_0.Action == "list_tools")
			{
				string s = JsonConvert.SerializeObject(McpToolDispatcher.MmYLaqNMBoq(mcpCommand_0, null));
				responseBytes = Encoding.UTF8.GetBytes(s);
				await semaphoreSlim_0.WaitAsync(cancellationToken_0);
				try
				{
					if (webSocket_0.State == WebSocketState.Open)
					{
						await webSocket_0.SendAsync(new ArraySegment<byte>(responseBytes), WebSocketMessageType.Text, endOfMessage: true, cancellationToken_0);
					}
				}
				finally
				{
					semaphoreSlim_0.Release();
				}
				R1YLKXQ1H2u?.Invoke($"[{DateTime.Now:HH:mm:ss}] Executed instant: {mcpCommand_0.Action}");
				return;
			}
			if (DevWpfMcpTools.OEjLA5SFi1h(mcpCommand_0.Action))
			{
				McpToolResult wpfResult = await DevWpfMcpTools.xMhLAuaAyoO(mcpCommand_0, LastKnownUiApp);
				string s2 = JsonConvert.SerializeObject(wpfResult);
				responseBytes = Encoding.UTF8.GetBytes(s2);
				await semaphoreSlim_0.WaitAsync(cancellationToken_0);
				try
				{
					if (webSocket_0.State == WebSocketState.Open)
					{
						await webSocket_0.SendAsync(new ArraySegment<byte>(responseBytes), WebSocketMessageType.Text, endOfMessage: true, cancellationToken_0);
					}
				}
				finally
				{
					semaphoreSlim_0.Release();
				}
				R1YLKXQ1H2u?.Invoke($"[{DateTime.Now:HH:mm:ss}] Executed WPF instant: {mcpCommand_0.Action} - Success: {wpfResult.Success}");
				return;
			}
			CommandQueue.Enqueue(mcpCommand_0);
			yEOLKZ3GyH9(mcpCommand_0, "queued");
			ExternalEvent?.Raise();
			McpToolResult mcpResult = null;
			int loopCount = 0;
			while (!cancellationToken_0.IsCancellationRequested && !Results.TryRemove(mcpCommand_0.RequestId, out mcpResult))
			{
				await Task.Delay(50, cancellationToken_0);
				loopCount++;
				if (loopCount > 2400)
				{
					mcpResult = new McpToolResult
					{
						RequestId = mcpCommand_0.RequestId,
						Success = false,
						Error = "Timeout sau 120 giay khi cho ket qua lenh '" + mcpCommand_0.Action + "'."
					};
					yEOLKZ3GyH9(mcpCommand_0, "error");
					break;
				}
			}
			if (mcpResult == null || webSocket_0.State != WebSocketState.Open)
			{
				return;
			}
			string s3 = JsonConvert.SerializeObject(mcpResult);
			responseBytes = Encoding.UTF8.GetBytes(s3);
			await semaphoreSlim_0.WaitAsync(cancellationToken_0);
			try
			{
				if (webSocket_0.State == WebSocketState.Open)
				{
					await webSocket_0.SendAsync(new ArraySegment<byte>(responseBytes), WebSocketMessageType.Text, endOfMessage: true, cancellationToken_0);
				}
			}
			finally
			{
				semaphoreSlim_0.Release();
			}
			R1YLKXQ1H2u?.Invoke($"[{DateTime.Now:HH:mm:ss}] Executed: {mcpCommand_0.Action} (Agent: {mcpCommand_0.AgentId}) - Success: {mcpResult.Success}");
		}
		catch (Exception ex)
		{
			R1YLKXQ1H2u?.Invoke($"[{DateTime.Now:HH:mm:ss}] ProcessClientCommand error ({mcpCommand_0?.Action}): {ex.Message}");
		}
	}

	public static string evSLKb9OLag(int int_1 = 7777)
	{
		string value = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McpServer", "revit-mcp-proxy.exe").Replace("\\", "\\\\");
		return $"Tôi đang mở Revit có Add-in HtStructural chạy MCP Server tại cổng: ws://127.0.0.1:{int_1}\r\n\r\n============================================================\r\nHƯỚNG DẪN CÀI ĐẶT MCP KẾT NỐI REVIT BIM:\r\n============================================================\r\nCấu hình công cụ Revit MCP trong file config của IDE (Cursor / Antigravity / Claude Desktop / VS Code):\r\n{{\r\n  \"mcpServers\": {{\r\n    \"revit\": {{\r\n      \"command\": \"{value}\",\r\n      \"args\": []\r\n    }}\r\n  }}\r\n}}\r\nĐường dẫn biến môi trường Windows chung: %APPDATA%\\HtStructural\\McpServer\\revit-mcp-proxy.exe\r\n\r\n============================================================\r\nHƯỚNG DẪN ĐIỀU KHIỂN DỰNG MÔ HÌNH REVIT BIM THẬT CHO AI:\r\n============================================================\r\nLƯU Ý: Đây là tác vụ tương tác trực tiếp với mô hình BIM Revit (tạo Family, Rebar, Dim, Tag... trên Active Document).\r\n- Tiền tố lệnh chuẩn: Sử dụng các Action thuộc nhóm `revit_*` (gửi tới ws://127.0.0.1:{int_1}).\r\n- Các lệnh tạo hình học BIM:\r\n  + Dựng Cột: revit_create_column\r\n  + Dựng Dầm: revit_create_beam\r\n  + Dựng Sàn: revit_create_floor\r\n  + Dựng Tường: revit_create_wall\r\n  + Dựng Móng: revit_create_foundation\r\n  + Dựng Cao độ & Lưới: revit_create_level, revit_create_grid\r\n- Các lệnh Thép & Trình bày Bản vẽ:\r\n  + Vẽ Cốt thép: revit_create_rebar_from_curves, revit_create_rebars_batch\r\n  + Dim kích thước: revit_create_dimension, revit_dim_all_columns\r\n  + Tag ghi chú: revit_create_independent_tag, revit_create_multi_rebar_annotation\r\n  + Cắt Section: revit_create_section_view\r\n- Gọi revit_get_api_docs để tra cứu danh sách và cú pháp chi tiết của từng tool.\r\n\r\n============================================================\r\nYÊU CẦU BIM REVIT CẦN THỰC HIỆN:\r\n[Nhập mô tả tác vụ: ví dụ Dựng cột 300x300 và dầm 200x350 cho tầng 2, hoặc Vẽ thép dầm và Dim chi tiết mặt cắt...]\r\n============================================================\r\n";
	}

	public static string uRALKvRe5L7(int int_1 = 7777)
	{
		string value = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McpServer", "revit-mcp-proxy.exe").Replace("\\", "\\\\");
		return $"Tôi đang mở Revit có Add-in HtStructural chạy MCP Server tại cổng: ws://127.0.0.1:{int_1}\r\nTôi đang cần dựng và phân tích mô hình trên CỬA SỔ GIẢI TÍCH FEM 3D (HT-Analysis).\r\n\r\n============================================================\r\nHƯỚNG DẪN CÀI ĐẶT MCP KẾT NỐI FEM 3D:\r\n============================================================\r\nCấu hình công cụ Revit MCP trong IDE:\r\n{{\r\n  \"mcpServers\": {{\r\n    \"revit\": {{\r\n      \"command\": \"{value}\",\r\n      \"args\": []\r\n    }}\r\n  }}\r\n}}\r\n\r\n============================================================\r\nCHỈ DẪN SỐNG CÒN DÀNH CHO AI (ĐIỀU KHIỂN FEM 3D):\r\n============================================================\r\n1. BẢN CHẤT BÀI TOÁN:\r\n   - Đây là mô hình giải tích FEM 3D chạy trên cửa sổ HT-Analysis của Add-in, KHÔNG PHẢI dựng Family BIM vật lý truyền thống.\r\n   - Toàn bộ điều khiển đều đi qua cổng duy nhất: ws://127.0.0.1:{int_1}.\r\n   - Mọi Action đều có tiền tố `fem_*`.\r\n\r\n2. ĐƯỜNG TRUYỀN THỰC THI ƯU TIÊN:\r\n   - Nếu bạn có quyền chạy Terminal/CLI (Node.js): Hãy ưu tiên viết script Node.js (dùng require('ws')) kết nối thẳng ws://127.0.0.1:{int_1} để thực thi 1-click trong 1-2 giây, không bị nghẽn buffer 16KB và không bao giờ timeout.\r\n   - Nếu bạn gọi qua tool revit_execute_action: Tham số 'parameters' BẮT BUỘC là JSON Object thuần túy {{ ... }}, TUYỆT ĐỐI CẤM truyền dưới dạng chuỗi stringified JSON.\r\n\r\n3. QUY TRÌNH 4 BƯỚC DỰNG & PHÂN TÍCH FEM 3D CHUẨN:\r\n   + Bước 1: {{ \"Action\": \"fem_clear_model\", \"Parameters\": {{}} }}\r\n   + Bước 2: {{ \"Action\": \"fem_batch_build_geometry\", \"Parameters\": {{ \"levels\": [...], \"grid_x\": [...], \"grid_y\": [...], \"material\": \"B20\", \"columns\": [...], \"beams\": [...], \"slabs\": [...] }} }}\r\n   + Bước 3: Gán tải trọng & Sinh tổ hợp:\r\n     * fem_add_slab_area_load (SDL, LIVE)\r\n     * fem_add_beam_line_load (WALL)\r\n     * fem_add_story_wind_loads (Gió tầng TCVN 2737:2023)\r\n     * fem_generate_auto_combos (standard: \"TCVN_5574_2018\")\r\n   + Bước 4: Giải & Hiển thị:\r\n     * fem_run_analysis (target_case: \"all\")\r\n     * fem_open_window (kích hoạt mở/focus cửa sổ HT-Analysis 3D)\r\n\r\n============================================================\r\nYÊU CẦU KẾT CẤU CẦN DỰNG VÀO FEM 3D:\r\n[Nhập mô tả công trình: ví dụ Nhà phố 3 tầng 5x20m bê tông B20 vùng gió TP.HCM Q12, hoặc Khung nhà xưởng thép...]\r\n============================================================\r\n";
	}

	[CompilerGenerated]
	private Task? qq2LKBYTmAB()
	{
		return DbILKRschLP(SRGLKQHIHc5.Token);
	}

	internal static bool HYx9Qlw7atuHRUq7WhxU()
	{
		return oDkdqrw7g7fp6YbcZUCO == null;
	}
}
