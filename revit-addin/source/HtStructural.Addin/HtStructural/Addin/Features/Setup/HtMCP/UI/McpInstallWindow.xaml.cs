using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Threading;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Setup.HtMCP.UI;

public partial class McpInstallWindow : BaseWindow, IComponentConnector
{
	private string WuMLAHoa0Nb;

	private bool piOLAURq9X4;

	internal static object KSX33qwOaaCOyBmZUKVL;

	public McpInstallWindow(string string_1)
	{
		InitializeComponent();
		WuMLAHoa0Nb = string_1;
	}

	private async void Window_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!Directory.Exists(WuMLAHoa0Nb))
			{
				Directory.CreateDirectory(WuMLAHoa0Nb);
			}
			string path = Path.Combine(WuMLAHoa0Nb, "package.json");
			if (!File.Exists(path))
			{
				File.WriteAllText(path, "{\"name\":\"ht-mcp-env\",\"version\":\"1.0.0\",\"description\":\"Auto-generated environment for HtStructural MCP\"}");
			}
			((TextBoxBase)LogTextBox).AppendText("Checking Node.js...\n");
			await Task.Run(() =>
			{
				using (Process process = Process.Start(new ProcessStartInfo
				{
					FileName = "node",
					Arguments = "-v",
					CreateNoWindow = true,
					UseShellExecute = false,
					RedirectStandardOutput = true
				}))
				{
					string zhyPhXCK7B3 = process.StandardOutput.ReadToEnd();
					process.WaitForExit();
					((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
					{
						((TextBoxBase)LogTextBox).AppendText("Node version: " + zhyPhXCK7B3 + "\n");
					}));
				}
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					((TextBoxBase)LogTextBox).AppendText("Installing 'ws' package...\n");
				}));
				using Process process2 = Process.Start(new ProcessStartInfo
				{
					FileName = "cmd.exe",
					Arguments = "/c npm install ws uuid",
					WorkingDirectory = WuMLAHoa0Nb,
					CreateNoWindow = true,
					UseShellExecute = false,
					RedirectStandardOutput = true,
					RedirectStandardError = true
				});
				process2.OutputDataReceived += (object obj, DataReceivedEventArgs e2) =>
				{
					if (!string.IsNullOrEmpty(e2.Data))
					{
						((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
						{
							((TextBoxBase)LogTextBox).AppendText(e2.Data + "\n");
							((TextBoxBase)LogTextBox).ScrollToEnd();
						}));
					}
				};
				process2.ErrorDataReceived += (object obj, DataReceivedEventArgs e2) =>
				{
					if (!string.IsNullOrEmpty(e2.Data))
					{
						((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
						{
							((TextBoxBase)LogTextBox).AppendText("ERR: " + e2.Data + "\n");
							((TextBoxBase)LogTextBox).ScrollToEnd();
						}));
					}
				};
				process2.BeginOutputReadLine();
				process2.BeginErrorReadLine();
				process2.WaitForExit();
			});
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				((TextBoxBase)LogTextBox).AppendText("\nKhởi tạo thành công! Đang tiến hành thực thi công cụ...");
			}));
			await Task.Delay(1000);
			DialogResult = true;
			Close();
		}
		catch (Exception ex)
		{
			((TextBoxBase)LogTextBox).AppendText("\nLỖI NGHIÊM TRỌNG: " + ex.Message);
			((ProgressBar)ProgressIndicator).IsIndeterminate = false;
			((RangeBase)ProgressIndicator).Value = 100.0;
			await Task.Delay(5000);
			DialogResult = false;
			Close();
		}
	}


	[CompilerGenerated]
	private void qJiLkt0Ibgq()
	{
		using (Process process = Process.Start(new ProcessStartInfo
		{
			FileName = "node",
			Arguments = "-v",
			CreateNoWindow = true,
			UseShellExecute = false,
			RedirectStandardOutput = true
		}))
		{
			string zhyPhXCK7B3 = process.StandardOutput.ReadToEnd();
			process.WaitForExit();
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				((TextBoxBase)LogTextBox).AppendText("Node version: " + zhyPhXCK7B3 + "\n");
			}));
		}
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			((TextBoxBase)LogTextBox).AppendText("Installing 'ws' package...\n");
		}));
		using Process process2 = Process.Start(new ProcessStartInfo
		{
			FileName = "cmd.exe",
			Arguments = "/c npm install ws uuid",
			WorkingDirectory = WuMLAHoa0Nb,
			CreateNoWindow = true,
			UseShellExecute = false,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		});
		process2.OutputDataReceived += (object sender, DataReceivedEventArgs e) =>
		{
			if (!string.IsNullOrEmpty(e.Data))
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					((TextBoxBase)LogTextBox).AppendText(e.Data + "\n");
					((TextBoxBase)LogTextBox).ScrollToEnd();
				}));
			}
		};
		process2.ErrorDataReceived += (object sender, DataReceivedEventArgs e) =>
		{
			if (!string.IsNullOrEmpty(e.Data))
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					((TextBoxBase)LogTextBox).AppendText("ERR: " + e.Data + "\n");
					((TextBoxBase)LogTextBox).ScrollToEnd();
				}));
			}
		};
		process2.BeginOutputReadLine();
		process2.BeginErrorReadLine();
		process2.WaitForExit();
	}

	[CompilerGenerated]
	private void NV9LkztQN9j()
	{
		((TextBoxBase)LogTextBox).AppendText("Installing 'ws' package...\n");
	}

	[CompilerGenerated]
	private void yqGLAVIFKSd(object sender, DataReceivedEventArgs e)
	{
		if (!string.IsNullOrEmpty(e.Data))
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				((TextBoxBase)LogTextBox).AppendText(e.Data + "\n");
				((TextBoxBase)LogTextBox).ScrollToEnd();
			}));
		}
	}

	[CompilerGenerated]
	private void ClPLAnqQWfm(object sender, DataReceivedEventArgs e)
	{
		if (!string.IsNullOrEmpty(e.Data))
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				((TextBoxBase)LogTextBox).AppendText("ERR: " + e.Data + "\n");
				((TextBoxBase)LogTextBox).ScrollToEnd();
			}));
		}
	}

	[CompilerGenerated]
	private void Fm3LAsiCVKw()
	{
		((TextBoxBase)LogTextBox).AppendText("\nKhởi tạo thành công! Đang tiến hành thực thi công cụ...");
	}

	internal static bool rDkyNtwOKckGZ6pXOZUQ()
	{
		return KSX33qwOaaCOyBmZUKVL == null;
	}
}
