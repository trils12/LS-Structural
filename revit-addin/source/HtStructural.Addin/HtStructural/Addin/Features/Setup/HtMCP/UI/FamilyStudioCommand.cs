using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Setup.HtMCP.UI;

[RibbonCommandAttribute(Name = "HT_FamilyStudio", Text = "Family\nStudio", Tooltip = "Mo cong cu thiet ke Family 3D truc quan (Ban ghe, Tu bep, Tu ao) va tu dong dung vao Revit qua ket noi MCP WebSocket.")]
[Transaction(TransactionMode.Manual)]
public class FamilyStudioCommand : IExternalCommand
{
	internal static object wP7ymewOJMtO8qJw6m6S;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (McpWebSocketServer.Instance.ExternalEvent == null)
			{
				McpExternalEventHandler handler = new McpExternalEventHandler();
				McpWebSocketServer.Instance.ExternalEvent = ExternalEvent.Create(handler);
			}
			if (!McpWebSocketServer.Instance.IsRunning)
			{
				McpWebSocketServer.Instance.Start();
			}
			string text = mrVLosl6rXN();
			if (string.IsNullOrEmpty(text) || !File.Exists(text))
			{
				TaskDialog.Show("Family Studio", "Khong tim thay file giao dien Web Family Studio (index.html).\nVui long kiem tra thu muc Tools/FamilyStudio!");
				return Result.Failed;
			}
			Process.Start(new ProcessStartInfo
			{
				FileName = text,
				UseShellExecute = true
			});
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = "Loi khi mo Family Studio: " + ex.Message;
			return Result.Failed;
		}
	}

	private static string mrVLosl6rXN()
	{
		string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
		string text2 = Path.Combine(text, "Tools", "FamilyStudio", "index.html");
		if (File.Exists(text2))
		{
			return text2;
		}
		string text3 = Path.Combine(text, "Resources", "Web", "FamilyStudio", "index.html");
		if (!File.Exists(text3))
		{
			string text4 = "f:\\00_HtCode\\Tools\\FamilyStudio\\index.html";
			if (File.Exists(text4))
			{
				return text4;
			}
			try
			{
				DirectoryInfo parent = Directory.GetParent(text);
				if (parent != null)
				{
					string text5 = Path.Combine(parent.FullName, "Tools", "FamilyStudio", "index.html");
					if (File.Exists(text5))
					{
						return text5;
					}
					DirectoryInfo parent2 = parent.Parent;
					if (parent2 != null)
					{
						string text6 = Path.Combine(parent2.FullName, "Tools", "FamilyStudio", "index.html");
						if (File.Exists(text6))
						{
							return text6;
						}
					}
				}
			}
			catch
			{
			}
			return string.Empty;
		}
		return text3;
	}

	internal static bool XSCpB6wOD5K23wqdHOxA()
	{
		return wP7ymewOJMtO8qJw6m6S == null;
	}
}
