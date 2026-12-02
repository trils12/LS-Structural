using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Setup.HtMCP.UI;

namespace HtStructural.Addin.Features.Setup.HtMCP;

public static class McpScriptLoader
{
	internal static object Oe7fAMwamEg73lnpvDmQ;

	public static bool zWcCLcgKmuR(string string_0, out string string_1)
	{
		string_1 = string.Empty;
		try
		{
			if (LicenseGuard.tOJnY6IkaNh())
			{
				LicenseGuard.pUUB3n3nsrQkF5kBHIJR pUUB3n3nsrQkF5kBHIJR = LicenseGuard.GmYnYwyckaw();
				if (pUUB3n3nsrQkF5kBHIJR == null || string.IsNullOrEmpty(pUUB3n3nsrQkF5kBHIJR.LicensePackage))
				{
					string_1 = "Không tìm thấy phiên đăng nhập.";
					return false;
				}
				string licensePackage = pUUB3n3nsrQkF5kBHIJR.LicensePackage;
				using HttpClient httpClient = new HttpClient();
				httpClient.BaseAddress = new Uri("https://api.revitaddin.com/");
				httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", licensePackage);
				Task<HttpResponseMessage> async = httpClient.GetAsync("api/McpScripts/" + string_0);
				async.Wait();
				HttpResponseMessage result = async.Result;
				if (result.StatusCode != HttpStatusCode.Forbidden)
				{
					if (result.IsSuccessStatusCode)
					{
						return true;
					}
					string_1 = $"Không thể kết nối đến máy chủ. Mã lỗi: {result.StatusCode}";
					return false;
				}
				string_1 = "Tính năng này đang được bảo trì hoặc bạn không có quyền truy cập!";
				return false;
			}
			string_1 = "Giấy phép không hợp lệ.";
			return false;
		}
		catch (Exception ex)
		{
			string_1 = ex.Message;
			return false;
		}
	}

	public static bool d2vCLTj9omA(string string_0, Action<string> action_0 = null)
	{
		try
		{
			if (LicenseGuard.tOJnY6IkaNh())
			{
				LicenseGuard.pUUB3n3nsrQkF5kBHIJR pUUB3n3nsrQkF5kBHIJR = LicenseGuard.GmYnYwyckaw();
				if (pUUB3n3nsrQkF5kBHIJR == null || string.IsNullOrEmpty(pUUB3n3nsrQkF5kBHIJR.LicensePackage))
				{
					TaskDialog.Show("Lỗi", "Không tìm thấy phiên đăng nhập.");
					return false;
				}
				string licensePackage = pUUB3n3nsrQkF5kBHIJR.LicensePackage;
				string text = string.Empty;
				using (HttpClient httpClient = new HttpClient())
				{
					httpClient.BaseAddress = new Uri("https://api.revitaddin.com/");
					httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", licensePackage);
					Task<HttpResponseMessage> async = httpClient.GetAsync("api/McpScripts/" + string_0);
					async.Wait();
					HttpResponseMessage result = async.Result;
					if (result.StatusCode == HttpStatusCode.Forbidden)
					{
						TaskDialog.Show("Thông báo từ hệ thống", "Tính năng này đang được bảo trì hoặc bạn không có quyền truy cập!");
						return false;
					}
					if (!result.IsSuccessStatusCode)
					{
						TaskDialog.Show("Lỗi", $"Không thể kết nối đến máy chủ. Mã lỗi: {result.StatusCode}");
						return false;
					}
					Task<string> task = result.Content.ReadAsStringAsync();
					task.Wait();
					text = task.Result;
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
					string text2 = Path.Combine(folderPath, "HtStructural", "McpEnvironment");
					if (!Directory.Exists(text2))
					{
						Directory.CreateDirectory(text2);
					}
					string path = Path.Combine(text2, "node_modules", "ws");
					string path2 = Path.Combine(text2, "node_modules", "uuid");
					if (!Directory.Exists(path) || !Directory.Exists(path2))
					{
						try
						{
							Process.Start(new ProcessStartInfo
							{
								FileName = "node",
								Arguments = "-v",
								CreateNoWindow = true,
								UseShellExecute = false
							}).WaitForExit();
						}
						catch
						{
							TaskDialog.Show("Thiếu Môi Trường", "Máy tính của bạn chưa được cài đặt Node.js. Vui lòng cài đặt Node.js từ https://nodejs.org để sử dụng tính năng này.");
							return false;
						}
						if (new McpInstallWindow(text2).ShowDialog() != true)
						{
							return false;
						}
					}
					string text3 = Path.Combine(folderPath, "HtStructural", "McpConfigs");
					if (!Directory.Exists(text3))
					{
						Directory.CreateDirectory(text3);
					}
					action_0?.Invoke(text3);
					string path3 = $"{Guid.NewGuid()}_mcp.js";
					string x95Pqd8HiCy = Path.Combine(text2, path3);
					File.WriteAllText(x95Pqd8HiCy, text, Encoding.UTF8);
					string value = Path.Combine(text2, "node_modules");
					ProcessStartInfo startInfo = new ProcessStartInfo
					{
						FileName = "cmd.exe",
						Arguments = $"/k set NODE_PATH={value}&& title HtStructural MCP Automation && chcp 65001 >nul && node --no-warnings \"{x95Pqd8HiCy}\"",
						WorkingDirectory = text3,
						UseShellExecute = true
					};
					Process process = new Process();
					process.StartInfo = startInfo;
					process.EnableRaisingEvents = true;
					process.Exited += (object? sender, EventArgs e) =>
					{
						try
						{
							if (File.Exists(x95Pqd8HiCy))
							{
								File.Delete(x95Pqd8HiCy);
							}
						}
						catch
						{
						}
					};
					process.Start();
					return true;
				}
				TaskDialog.Show("Lỗi", "Mã nguồn tải về trống.");
				return false;
			}
			return false;
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi MCP", ex.Message);
			return false;
		}
	}

	internal static bool NlGb3gwajIcnPVPHeuWN()
	{
		return Oe7fAMwamEg73lnpvDmQ == null;
	}
}
