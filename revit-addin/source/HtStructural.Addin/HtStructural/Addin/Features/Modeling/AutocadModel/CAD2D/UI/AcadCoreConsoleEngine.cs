using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.Models;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

public sealed class AcadCoreConsoleEngine : ICad2dEngine
{
	private static object GqguZ9rsrNUvf0aHnoF5;

	public async Task<Cad2dEngineRunResult> oUYhwqiAUqs(CadSource cadSource_0, CadSettings cadSettings_0, string[] string_0, CancellationToken cancellationToken_0)
	{
		string backend = (string.IsNullOrWhiteSpace(cadSettings_0.BackendPath) ? Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "HtStructural.Acad.dll") : cadSettings_0.BackendPath);
		if (File.Exists(cadSettings_0.CoreConsolePath))
		{
			if (!File.Exists(backend))
			{
				throw new FileNotFoundException("Thieu backend HtStructural.Acad.dll da build voi command HTCAD2D.", backend);
			}
			if (!File.Exists(cadSource_0.FilePath))
			{
				throw new FileNotFoundException("Khong tim thay DWG.", cadSource_0.FilePath);
			}
			Cad2dEngineRunResult LdMhVC2xdhc = new Cad2dEngineRunResult
			{
				JobFolder = Path.Combine(Path.GetTempPath(), "HT_CAD2D", Guid.NewGuid().ToString("N"))
			};
			Directory.CreateDirectory(LdMhVC2xdhc.JobFolder);
			string xaPhVL4IUxs = Path.Combine(LdMhVC2xdhc.JobFolder, "source.dwg");
			await Task.Run(() =>
			{
				cancellationToken_0.ThrowIfCancellationRequested();
				using (FileStream fileStream = new FileStream(cadSource_0.FilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					using FileStream destination = File.Create(xaPhVL4IUxs);
					fileStream.CopyTo(destination);
				}
				LdMhVC2xdhc.SourceHash = Cad2dNamingHelper.NExcfG1jN9S(xaPhVL4IUxs);
			}, cancellationToken_0);
			Cad2dEngineRequest cad2dEngineRequest2 = new Cad2dEngineRequest
			{
				SourceFile = xaPhVL4IUxs,
				OutputFolder = Path.Combine(LdMhVC2xdhc.JobFolder, "output"),
				Settings = cadSettings_0
			};
			cad2dEngineRequest2.ExportHandles.AddRange(string_0);
			string text = Path.Combine(LdMhVC2xdhc.JobFolder, "request.json");
			File.WriteAllText(text, JsonConvert.SerializeObject(cad2dEngineRequest2), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			string text2 = Path.Combine(LdMhVC2xdhc.JobFolder, "run.scr");
			File.WriteAllText(text2, "FILEDIA\n0\n_.NETLOAD\n" + RbkcfKV9Tm3(backend) + "\nHTCAD2D\n" + text + "\n_.QUIT\n_Y\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			string logPath = Path.Combine(LdMhVC2xdhc.JobFolder, "engine.log");
			using (CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken_0))
			{
				StreamWriter qelhVl0g6d2 = new StreamWriter(logPath, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				try
				{
					Process pDrhVMEKi0s = new Process();
					try
					{
						timeout.CancelAfter(TimeSpan.FromSeconds(Math.Max(30, cadSettings_0.TimeoutSeconds)));
						object UxohVm4I5an = new object();
						pDrhVMEKi0s.StartInfo = new ProcessStartInfo(cadSettings_0.CoreConsolePath, "/i " + RbkcfKV9Tm3(xaPhVL4IUxs) + " /s " + RbkcfKV9Tm3(text2) + " /l en-US")
						{
							UseShellExecute = false,
							CreateNoWindow = true,
							RedirectStandardOutput = true,
							RedirectStandardError = true,
							WorkingDirectory = LdMhVC2xdhc.JobFolder
						};
						pDrhVMEKi0s.OutputDataReceived += (object sender, DataReceivedEventArgs e) =>
						{
							if (e.Data != null)
							{
								lock (UxohVm4I5an)
								{
									qelhVl0g6d2.WriteLine(e.Data);
									qelhVl0g6d2.Flush();
								}
							}
						};
						pDrhVMEKi0s.ErrorDataReceived += (object sender, DataReceivedEventArgs e) =>
						{
							if (e.Data != null)
							{
								lock (UxohVm4I5an)
								{
									qelhVl0g6d2.WriteLine(e.Data);
									qelhVl0g6d2.Flush();
								}
							}
						};
						pDrhVMEKi0s.Start();
						pDrhVMEKi0s.BeginOutputReadLine();
						pDrhVMEKi0s.BeginErrorReadLine();
						using (timeout.Token.Register(() =>
						{
							try
							{
								if (!pDrhVMEKi0s.HasExited)
								{
									pDrhVMEKi0s.Kill();
								}
							}
							catch (InvalidOperationException)
							{
							}
						}))
						{
							await Task.Run(() =>
							{
								pDrhVMEKi0s.WaitForExit();
							});
							if (timeout.IsCancellationRequested)
							{
								throw new OperationCanceledException("CAD2D da huy / qua thoi gian. Log: " + logPath);
							}
							if (pDrhVMEKi0s.ExitCode != 0)
							{
								throw new InvalidOperationException("AutoCAD ket thuc loi. Log: " + logPath);
							}
						}
					}
					finally
					{
						if (pDrhVMEKi0s != null)
						{
							((IDisposable)pDrhVMEKi0s).Dispose();
						}
					}
				}
				finally
				{
					if (qelhVl0g6d2 != null)
					{
						((IDisposable)qelhVl0g6d2).Dispose();
					}
				}
			}
			string path = Path.Combine(LdMhVC2xdhc.JobFolder, "response.json");
			if (!File.Exists(path))
			{
				throw new InvalidOperationException("Backend khong tra response. Kiem tra command HTCAD2D, trusted DLL va log: " + logPath);
			}
			LdMhVC2xdhc.Response = JsonConvert.DeserializeObject<CadEngineResponse>(File.ReadAllText(path, Encoding.UTF8));
			if (LdMhVC2xdhc.Response == null || LdMhVC2xdhc.Response.Version != 1 || LdMhVC2xdhc.Response.Frames == null)
			{
				throw new InvalidDataException("Response CAD2D khong hop le.");
			}
			if (!string.IsNullOrEmpty(LdMhVC2xdhc.Response.Error))
			{
				throw new InvalidDataException(LdMhVC2xdhc.Response.Error + "\nLog: " + logPath);
			}
			return LdMhVC2xdhc;
		}
		throw new FileNotFoundException("Khong tim thay AutoCAD Core Console. Kiem tra Settings.", cadSettings_0.CoreConsolePath);
	}

	private static string RbkcfKV9Tm3(string string_0)
	{
		if (string_0.IndexOfAny(new char[3] { '"', '\r', '\n' }) >= 0)
		{
			throw new InvalidDataException("Duong dan co ky tu khong hop le.");
		}
		return "\"" + string_0 + "\"";
	}

	internal static bool VVtQArrsXv8RvnUbABrP()
	{
		return GqguZ9rsrNUvf0aHnoF5 == null;
	}
}
