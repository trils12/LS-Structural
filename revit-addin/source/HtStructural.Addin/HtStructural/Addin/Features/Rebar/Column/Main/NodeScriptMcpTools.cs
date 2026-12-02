using System;
using System.IO;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Setup.HtMCP;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class NodeScriptMcpTools
{
	internal static object qWHHnIwqL22AqAlZ0fZ6;

	private void IGgLFrBEPp5(string string_0, string string_1, McpToolResult mcpToolResult_0)
	{
		if (!McpScriptLoader.d2vCLTj9omA(string_0))
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "Không thể khởi chạy script " + string_0 + " từ server.";
		}
		else
		{
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject { ["Message"] = string_1 };
		}
	}

	[McpToolAttribute("revit_draw_beam_chain_rebar", "Chạy script Node.js vẽ thép dầm tự động cho các dầm đang chọn.", "{\"type\":\"object\",\"properties\":{}}", RequiresTransaction = false, WebScriptName = "draw_beam_chain_rebar.js")]
	public void flkLFXGwRdo(dynamic parameters, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		IGgLFrBEPp5("draw_beam_chain_rebar.js", "Script vẽ thép dầm đang được khởi chạy ngầm từ server...", mcpToolResult_0);
	}

	[McpToolAttribute("revit_draw_slab_bottom", "Chạy script Node.js vẽ thép lớp dưới sàn.", "{\"type\":\"object\",\"properties\":{}}", RequiresTransaction = false, WebScriptName = "draw_slab_bottom.js")]
	public void au8LF0NlVpA(dynamic parameters, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		IGgLFrBEPp5("draw_slab_bottom.js", "Script vẽ thép lớp dưới sàn đang được khởi chạy ngầm...", mcpToolResult_0);
	}

	[McpToolAttribute("revit_draw_slab_top", "Chạy script Node.js vẽ thép lớp trên sàn.", "{\"type\":\"object\",\"properties\":{}}", RequiresTransaction = false, WebScriptName = "draw_slab_top.js")]
	public void dGsLF2AgEw6(dynamic parameters, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		IGgLFrBEPp5("draw_slab_top.js", "Script vẽ thép lớp trên sàn đang được khởi chạy ngầm...", mcpToolResult_0);
	}

	[McpToolAttribute("revit_draw_slab_hat", "Chạy script Node.js vẽ thép mũ sàn.", "{\"type\":\"object\",\"properties\":{}}", RequiresTransaction = false, WebScriptName = "draw_slab_hat.js")]
	public void vALLFfeRZpv(dynamic parameters, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		IGgLFrBEPp5("draw_slab_hat.js", "Script vẽ thép mũ sàn đang được khởi chạy ngầm...", mcpToolResult_0);
	}

	[McpToolAttribute("revit_draw_foundation_rebar", "Chạy script Node.js vẽ thép móng.", "{\"type\":\"object\",\"properties\":{}}", RequiresTransaction = false, WebScriptName = "draw_foundation_rebar.js")]
	public void zjHLFIRQiLc(dynamic parameters, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		IGgLFrBEPp5("draw_foundation_rebar.js", "Script vẽ thép móng đang được khởi chạy ngầm...", mcpToolResult_0);
	}

	[McpToolAttribute("revit_dim_all_columns", "Chạy script tự động Dim mặt cắt ngang toàn bộ Cột đang chọn.", "{\"type\":\"object\",\"properties\":{}}", RequiresTransaction = false, WebScriptName = "dim_all_columns.js")]
	public void wopLFyh3T4n(dynamic parameters, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		IGgLFrBEPp5("dim_all_columns.js", "Script Auto Dim Cột đang được khởi chạy...", mcpToolResult_0);
	}

	[McpToolAttribute("revit_dim_all_foundations", "Chạy script tự động Dim mặt cắt ngang toàn bộ Móng đang chọn.", "{\"type\":\"object\",\"properties\":{}}", RequiresTransaction = false, WebScriptName = "dim_all_foundations.js")]
	public void yE2LFSqF0ub(dynamic parameters, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		IGgLFrBEPp5("dim_all_foundations.js", "Script Auto Dim Móng đang được khởi chạy...", mcpToolResult_0);
	}

	[McpToolAttribute("revit_align_analytical_panel", "Chạy script Align Analytical Panel.", "{\"type\":\"object\",\"properties\":{}}", RequiresTransaction = false, WebScriptName = "align_analytical_panel_to_members.js")]
	public void Th6LFWVXMif(dynamic parameters, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		IGgLFrBEPp5("align_analytical_panel_to_members.js", "Script đang chạy...", mcpToolResult_0);
	}

	[McpToolAttribute("revit_auto_connect_analytical_nodes", "Chạy script Auto Connect Analytical Nodes.", "{\"type\":\"object\",\"properties\":{}}", RequiresTransaction = false, WebScriptName = "auto_connect_analytical_nodes.js")]
	public void EjULF8HS1pE(dynamic parameters, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		IGgLFrBEPp5("auto_connect_analytical_nodes.js", "Script đang chạy...", mcpToolResult_0);
	}

	[McpToolAttribute("revit_auto_divide_analytical_panels", "Chạy script Auto Divide Analytical Panels.", "{\"type\":\"object\",\"properties\":{}}", RequiresTransaction = false, WebScriptName = "auto_divide_analytical_panels.js")]
	public void wlELF5S9niM(dynamic parameters, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		IGgLFrBEPp5("auto_divide_analytical_panels.js", "Script đang chạy...", mcpToolResult_0);
	}

	[McpToolAttribute("revit_auto_extend_trim_analytical_members", "Chạy script Auto Extend/Trim Analytical Members.", "{\"type\":\"object\",\"properties\":{}}", RequiresTransaction = false, WebScriptName = "auto_extend_trim_analytical_members.js")]
	public void aihLFuZlfki(dynamic parameters, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		IGgLFrBEPp5("auto_extend_trim_analytical_members.js", "Script đang chạy...", mcpToolResult_0);
	}

	[McpToolAttribute("revit_run_automation_script", "Gọi Add-in tải ngầm và thực thi kịch bản JS từ server (api.revitaddin.com)", "{\"type\":\"object\",\"properties\":{\"scriptName\":{\"type\":\"string\"},\"configPath\":{\"type\":\"string\"}},\"required\":[\"scriptName\"]}", RequiresTransaction = false)]
	public void BNELF1XD0MB(dynamic parameters, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		string text = parameters["scriptName"]?.ToString();
		string U6xPw5PGoQ3 = parameters["configPath"]?.ToString();
		if (!string.IsNullOrEmpty(text))
		{
			Action<string> action_ = null;
			if (!string.IsNullOrEmpty(U6xPw5PGoQ3) && File.Exists(U6xPw5PGoQ3))
			{
				action_ = (string mcpEnvDir) =>
				{
					string text2 = Path.Combine(mcpEnvDir, Path.GetFileName(U6xPw5PGoQ3));
					if (!string.Equals(U6xPw5PGoQ3, text2, StringComparison.OrdinalIgnoreCase))
					{
						File.Copy(U6xPw5PGoQ3, text2, overwrite: true);
					}
				};
			}
			if (!McpScriptLoader.d2vCLTj9omA(text, action_))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Không thể khởi chạy " + text + " qua Add-in Server.";
			}
			else
			{
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject { ["Message"] = "Đã khởi chạy thành công " + text + " qua Add-in Server" };
			}
		}
		else
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "scriptName is required";
		}
	}

	internal static bool V8y4cswqC7JH1KqMv3Zm()
	{
		return qWHHnIwqL22AqAlZ0fZ6 == null;
	}
}
