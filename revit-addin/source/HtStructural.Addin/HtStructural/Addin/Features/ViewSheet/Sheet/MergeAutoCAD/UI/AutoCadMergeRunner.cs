using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using HtStructural.Addin.Features.ViewSheet.Sheet.MergeAutoCAD.Core;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.MergeAutoCAD.UI;

public class AutoCadMergeRunner
{
	private sealed class QN43TEPPLu7Dk1s66qav : IDisposable
	{
		private static readonly string HGTPPlEwykJ;

		private static readonly string aPOPPMykU7h;

		private readonly List<(string, string)> kDbPP9UvP4L = new List<(string, string)>();

		private readonly List<(string, string, object, RegistryValueKind)> XJZPPxvb4gR = new List<(string, string, object, RegistryValueKind)>();

		private bool ppAPPmvXkgD;

		private static object n4WCDd0m11hYXg0jAuEY;

		public QN43TEPPLu7Dk1s66qav(string string_2)
		{
			try
			{
				if (!string.IsNullOrEmpty(string_2) && Directory.Exists(string_2))
				{
					File.WriteAllText(Path.Combine(string_2, "acaddoc.lsp"), HGTPPlEwykJ, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					File.WriteAllText(Path.Combine(string_2, "acad.lsp"), aPOPPMykU7h, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					for (int i = 2019; i <= 2027; i++)
					{
						File.WriteAllText(Path.Combine(string_2, $"acad{i}.lsp"), aPOPPMykU7h, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
						File.WriteAllText(Path.Combine(string_2, $"acad{i}doc.lsp"), HGTPPlEwykJ, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					}
				}
				HashSet<string> hashSet = kIjPPCS4UyX(string_2);
				KB5PPiGlt39(hashSet);
				foreach (string item in hashSet)
				{
					if (Directory.Exists(item) && (string.IsNullOrEmpty(string_2) || !string.Equals(Path.GetFullPath(item).TrimEnd('\\'), Path.GetFullPath(string_2).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)))
					{
						tcgPPe49MfW(Path.Combine(item, "acaddoc.lsp"), HGTPPlEwykJ);
						tcgPPe49MfW(Path.Combine(item, "acad.lsp"), aPOPPMykU7h);
					}
				}
			}
			catch
			{
			}
		}

		private HashSet<string> kIjPPCS4UyX(string string_2)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			try
			{
				string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Autodesk");
				if (Directory.Exists(path))
				{
					string[] files = Directory.GetFiles(path, "acaddoc.lsp", SearchOption.AllDirectories);
					for (int i = 0; i < files.Length; i++)
					{
						string directoryName = Path.GetDirectoryName(files[i]);
						if (!string.IsNullOrEmpty(directoryName))
						{
							hashSet.Add(directoryName);
						}
					}
					files = Directory.GetFiles(path, "acad.lsp", SearchOption.AllDirectories);
					for (int i = 0; i < files.Length; i++)
					{
						string directoryName2 = Path.GetDirectoryName(files[i]);
						if (!string.IsNullOrEmpty(directoryName2))
						{
							hashSet.Add(directoryName2);
						}
					}
				}
			}
			catch
			{
			}
			try
			{
				string path2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Autodesk");
				if (Directory.Exists(path2))
				{
					string[] files = Directory.GetFiles(path2, "acaddoc.lsp", SearchOption.AllDirectories);
					for (int i = 0; i < files.Length; i++)
					{
						string directoryName3 = Path.GetDirectoryName(files[i]);
						if (!string.IsNullOrEmpty(directoryName3))
						{
							hashSet.Add(directoryName3);
						}
					}
				}
			}
			catch
			{
			}
			if (Directory.Exists("C:\\Dce Pro"))
			{
				hashSet.Add("C:\\Dce Pro");
			}
			try
			{
				using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Autodesk\\AutoCAD", writable: false);
				if (registryKey != null)
				{
					string[] files = registryKey.GetSubKeyNames();
					foreach (string text in files)
					{
						using RegistryKey registryKey2 = registryKey.OpenSubKey(text, writable: false);
						if (registryKey2 == null)
						{
							continue;
						}
						string[] subKeyNames = registryKey2.GetSubKeyNames();
						foreach (string value in subKeyNames)
						{
							string text2 = $"Software\\Autodesk\\AutoCAD\\{text}\\{value}\\Profiles";
							using RegistryKey registryKey3 = Registry.CurrentUser.OpenSubKey(text2, writable: false);
							if (registryKey3 == null)
							{
								continue;
							}
							string[] subKeyNames2 = registryKey3.GetSubKeyNames();
							foreach (string text3 in subKeyNames2)
							{
								string text4 = text2 + "\\" + text3 + "\\General";
								try
								{
									using RegistryKey registryKey4 = Registry.CurrentUser.OpenSubKey(text4, writable: true);
									if (registryKey4 != null)
									{
										string text5 = registryKey4.GetValue("ACAD", null, RegistryValueOptions.DoNotExpandEnvironmentNames) as string;
										if (!string.IsNullOrEmpty(text5))
										{
											string[] array = Environment.ExpandEnvironmentVariables(text5).Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
											for (int l = 0; l < array.Length; l++)
											{
												string text6 = array[l].Trim();
												if (Directory.Exists(text6))
												{
													hashSet.Add(text6);
												}
											}
											if (!string.IsNullOrEmpty(string_2) && !text5.StartsWith(string_2, StringComparison.OrdinalIgnoreCase))
											{
												RegistryValueKind valueKind = registryKey4.GetValueKind("ACAD");
												XJZPPxvb4gR.Add((text4, "ACAD", text5, valueKind));
												registryKey4.SetValue("ACAD", string_2 + ";" + text5, valueKind);
											}
										}
									}
								}
								catch
								{
								}
								string text7 = text2 + "\\" + text3 + "\\Dialogs\\Appload\\Startup";
								try
								{
									using RegistryKey registryKey5 = Registry.CurrentUser.OpenSubKey(text7, writable: true);
									if (registryKey5 != null)
									{
										object value2 = registryKey5.GetValue("NumStartup");
										if (value2 != null && value2.ToString() != "0")
										{
											RegistryValueKind valueKind2 = registryKey5.GetValueKind("NumStartup");
											XJZPPxvb4gR.Add((text7, "NumStartup", value2, valueKind2));
											registryKey5.SetValue("NumStartup", (valueKind2 != RegistryValueKind.String) ? ((object)0) : "0", valueKind2);
										}
									}
								}
								catch
								{
								}
							}
						}
					}
				}
			}
			catch
			{
			}
			return hashSet;
		}

		private static void KB5PPiGlt39(IEnumerable<string> ienumerable_0)
		{
			foreach (string item in ienumerable_0)
			{
				if (!Directory.Exists(item))
				{
					continue;
				}
				string[] array = new string[2] { "acaddoc.lsp", "acad.lsp" };
				foreach (string path in array)
				{
					string text = Path.Combine(item, path);
					string text2 = text + ".ht_bak";
					try
					{
						if (File.Exists(text2))
						{
							bool flag;
							if (!(flag = !File.Exists(text)) && File.ReadAllText(text, Encoding.UTF8).StartsWith(";; HT_ACCORE_TEMP_LISP", StringComparison.Ordinal))
							{
								flag = true;
							}
							if (flag)
							{
								File.Copy(text2, text, overwrite: true);
							}
							File.Delete(text2);
						}
					}
					catch
					{
					}
				}
			}
		}

		private void tcgPPe49MfW(string string_2, string string_3)
		{
			try
			{
				if (File.Exists(string_2) && !File.ReadAllText(string_2, Encoding.UTF8).StartsWith(";; HT_ACCORE_TEMP_LISP", StringComparison.Ordinal))
				{
					string text = string_2 + ".ht_bak";
					File.Copy(string_2, text, overwrite: true);
					File.WriteAllText(string_2, string_3, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					kDbPP9UvP4L.Add((string_2, text));
				}
			}
			catch
			{
			}
		}

		public void Dispose()
		{
			if (ppAPPmvXkgD)
			{
				return;
			}
			ppAPPmvXkgD = true;
			foreach (var (destFileName, text) in kDbPP9UvP4L)
			{
				try
				{
					if (File.Exists(text))
					{
						File.Copy(text, destFileName, overwrite: true);
						File.Delete(text);
					}
				}
				catch
				{
				}
			}
			foreach (var (name, name2, value, valueKind) in XJZPPxvb4gR)
			{
				try
				{
					using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(name, writable: true);
					registryKey?.SetValue(name2, value, valueKind);
				}
				catch
				{
				}
			}
		}

		static QN43TEPPLu7Dk1s66qav()
		{
			HGTPPlEwykJ = ";; HT_ACCORE_TEMP_LISP" + Environment.NewLine + "(setvar \"FILEDIA\" 0)" + Environment.NewLine + "(setvar \"CMDDIA\" 0)" + Environment.NewLine + "(setvar \"SECURELOAD\" 0)" + Environment.NewLine + "(if (and (getenv \"HT_ACCORE_DLL\") (getenv \"HT_ACCORE_CMD\"))" + Environment.NewLine + "  (progn" + Environment.NewLine + "    (command \"_.NETLOAD\" (getenv \"HT_ACCORE_DLL\"))" + Environment.NewLine + "    (command (getenv \"HT_ACCORE_CMD\"))" + Environment.NewLine + "  )" + Environment.NewLine + ")" + Environment.NewLine + "(princ)" + Environment.NewLine;
			aPOPPMykU7h = ";; HT_ACCORE_TEMP_LISP" + Environment.NewLine + "(setvar \"SECURELOAD\" 0)" + Environment.NewLine + "(princ)" + Environment.NewLine;
		}

		internal static bool XrgVfq0m794M4GJgerOH()
		{
			return n4WCDd0m11hYXg0jAuEY == null;
		}
	}

	[CompilerGenerated]
	private Action<string> TQ0LiAuQwrY;

	[CompilerGenerated]
	private Action<int, int, string> b2RLiFOnNFN;

	[CompilerGenerated]
	private Action<bool, string> qaULiYY0hnN;

	private Process RlaLideMp8c;

	private string HQgLipfxVUx;

	private static readonly object dQ5Litvrvrb;

	private static object A2HKPww0OQ8BHqHTBnDF;

	public Action<string> OnLogLine
	{
		[CompilerGenerated]
		get
		{
			return TQ0LiAuQwrY;
		}
		[CompilerGenerated]
		set
		{
			TQ0LiAuQwrY = value;
		}
	}

	public Action<int, int, string> OnProgress
	{
		[CompilerGenerated]
		get
		{
			return b2RLiFOnNFN;
		}
		[CompilerGenerated]
		set
		{
			b2RLiFOnNFN = value;
		}
	}

	public Action<bool, string> OnCompleted
	{
		[CompilerGenerated]
		get
		{
			return qaULiYY0hnN;
		}
		[CompilerGenerated]
		set
		{
			qaULiYY0hnN = value;
		}
	}

	public AutoCadMergeRunner(string string_1)
	{
		HQgLipfxVUx = string_1;
	}

	public async Task<(bool, string)> y6jLi800Rkv(MergeConfig mergeConfig_0, CancellationToken cancellationToken_0)
	{
		string emkPP3uV3XC;
		try
		{
			emkPP3uV3XC = wKSLiKhPToS();
		}
		catch (Exception ex)
		{
			return (false, ex.Message);
		}
		string text = J3eLiaq6Jrg(emkPP3uV3XC, HQgLipfxVUx);
		if (File.Exists(text))
		{
			HQgLipfxVUx = text;
			if (File.Exists(MergeConfig.LogPath))
			{
				try
				{
					File.Delete(MergeConfig.LogPath);
				}
				catch
				{
				}
			}
			OnLogLine?.Invoke("[INFO] AutoCAD Core Console: " + emkPP3uV3XC);
			OnLogLine?.Invoke("[INFO] Plugin DLL: " + HQgLipfxVUx);
			string lGQPPNlEsMy = MergeConfig.FlatFolder;
			if (Directory.Exists(lGQPPNlEsMy))
			{
				try
				{
					Directory.Delete(lGQPPNlEsMy, recursive: true);
				}
				catch
				{
				}
			}
			Directory.CreateDirectory(lGQPPNlEsMy);
			using (new QN43TEPPLu7Dk1s66qav(lGQPPNlEsMy))
			{
				List<string> CbvPPZRITM9 = new List<string>();
				List<string> K5OPPTdbPJs = new List<string>();
				for (int i = 0; i < mergeConfig_0.SourceFiles.Count; i++)
				{
					string text2 = mergeConfig_0.SourceFiles[i];
					if (File.Exists(text2))
					{
						K5OPPTdbPJs.Add(text2);
						string path = $"flat_{i}.dwg";
						CbvPPZRITM9.Add(Path.Combine(lGQPPNlEsMy, path));
					}
				}
				if (K5OPPTdbPJs.Count != 0)
				{
					List<string> validFlats = new List<string>();
					List<string> layoutNames = new List<string>();
					if (mergeConfig_0.MergeMode != 2)
					{
						OnLogLine?.Invoke("[PHASE1] Bắt đầu EXPORTLAYOUT (tuần tự từng process để tránh xung đột)...");
						int ko6PPJlsjM9 = 0;
						SemaphoreSlim Qe5PPPsVwbi = new SemaphoreSlim(1);
						Task[] array = new Task[K5OPPTdbPJs.Count];
						bool[] J0HPPRquFW4 = new bool[K5OPPTdbPJs.Count];
						for (int j = 0; j < K5OPPTdbPJs.Count; j++)
						{
							int oqkPPbjRQD3 = j;
							array[oqkPPbjRQD3] = Task.Run(async () =>
							{
								await Qe5PPPsVwbi.WaitAsync(cancellationToken_0);
								try
								{
									string text7 = Path.Combine(lGQPPNlEsMy, $"_export_{oqkPPbjRQD3}.scr");
									qdlLioI6GCw(text7, HQgLipfxVUx);
									string text8 = Path.Combine(lGQPPNlEsMy, $"src_{oqkPPbjRQD3}.dwg");
									File.Copy(K5OPPTdbPJs[oqkPPbjRQD3], text8, overwrite: true);
									bool[] array3 = J0HPPRquFW4;
									int num6 = oqkPPbjRQD3;
									array3[num6] = await M7cLi5chyZC(emkPP3uV3XC, text8, CbvPPZRITM9[oqkPPbjRQD3], text7, cancellationToken_0);
									try
									{
										File.Delete(text8);
									}
									catch
									{
									}
									int arg = Interlocked.Increment(ref ko6PPJlsjM9);
									OnProgress?.Invoke(arg, K5OPPTdbPJs.Count, "[Flat] " + Path.GetFileName(K5OPPTdbPJs[oqkPPbjRQD3]));
								}
								catch (Exception ex3)
								{
									ud3Li7sQpir("[EXPORT-EX] " + K5OPPTdbPJs[oqkPPbjRQD3] + ": " + ex3.Message);
									OnLogLine?.Invoke("[ERROR] " + Path.GetFileName(K5OPPTdbPJs[oqkPPbjRQD3]) + ": " + ex3.Message);
								}
								finally
								{
									Qe5PPPsVwbi.Release();
								}
							});
						}
						await Task.WhenAll(array);
						if (Directory.Exists(lGQPPNlEsMy))
						{
							List<string> collection = Directory.GetFiles(lGQPPNlEsMy, "flat_*.dwg").OrderBy((string f) =>
							{
								string[] array3 = Path.GetFileNameWithoutExtension(f).Split('_');
								int item = ((array3.Length > 1 && int.TryParse(array3[1], out var result3)) ? result3 : 0);
								int item2 = ((array3.Length > 2 && int.TryParse(array3[2], out var result4)) ? result4 : 0);
								return (fileIdx: item, layIdx: item2);
							}).ToList();
							validFlats.AddRange(collection);
						}
						if (validFlats.Count == 0)
						{
							return (false, "Không có file nào EXPORTLAYOUT thành công.\nXem chi tiết tại: " + MergeConfig.LogPath);
						}
						OnLogLine?.Invoke($"[PHASE1] Hoàn tất: {validFlats.Count} layout flat từ {K5OPPTdbPJs.Count} file nguồn.");
						foreach (string item3 in validFlats)
						{
							string[] array2 = Path.GetFileNameWithoutExtension(item3).Split('_');
							int num = ((array2.Length > 1 && int.TryParse(array2[1], out var result)) ? result : 0);
							int num2 = ((array2.Length > 2 && int.TryParse(array2[2], out var result2)) ? result2 : 0);
							string text3 = ((num < K5OPPTdbPJs.Count) ? Path.GetFileNameWithoutExtension(K5OPPTdbPJs[num]) : $"Sheet_{num + 1}");
							int num3 = text3.IndexOf(" - Sheet - ", StringComparison.OrdinalIgnoreCase);
							if (num3 < 0)
							{
								if (text3.StartsWith("S-Sheet - ", StringComparison.OrdinalIgnoreCase))
								{
									text3 = text3.Substring(10).Trim();
								}
								else if (text3.StartsWith("Sheet - ", StringComparison.OrdinalIgnoreCase))
								{
									text3 = text3.Substring(8).Trim();
								}
							}
							else
							{
								text3 = text3.Substring(num3 + 11).Trim();
							}
							if (num2 > 0)
							{
								text3 += $"_Lay{num2 + 1}";
							}
							layoutNames.Add(text3);
						}
					}
					else
					{
						OnLogLine?.Invoke("[PHASE1] Chế độ giữ Layout gốc: Giữ nguyên Model Space & Viewport từ file gốc...");
						for (int num4 = 0; num4 < K5OPPTdbPJs.Count; num4++)
						{
							string text4 = Path.Combine(lGQPPNlEsMy, $"src_{num4}.dwg");
							File.Copy(K5OPPTdbPJs[num4], text4, overwrite: true);
							validFlats.Add(text4);
							string text5 = Path.GetFileNameWithoutExtension(K5OPPTdbPJs[num4]);
							int num5 = text5.IndexOf(" - Sheet - ", StringComparison.OrdinalIgnoreCase);
							if (num5 >= 0)
							{
								text5 = text5.Substring(num5 + 11).Trim();
							}
							else if (text5.StartsWith("S-Sheet - ", StringComparison.OrdinalIgnoreCase))
							{
								text5 = text5.Substring(10).Trim();
							}
							else if (text5.StartsWith("Sheet - ", StringComparison.OrdinalIgnoreCase))
							{
								text5 = text5.Substring(8).Trim();
							}
							layoutNames.Add(text5);
						}
					}
					OnLogLine?.Invoke($"[PHASE2] Bắt đầu gộp {validFlats.Count} bản vẽ...");
					mergeConfig_0.SourceFiles = validFlats;
					mergeConfig_0.LayoutNames = layoutNames;
					mergeConfig_0.Save();
					DuRLiEQvBbF(MergeConfig.ScriptPath, HQgLipfxVUx);
					if (await kB6LiuKeRoH(emkPP3uV3XC, null, MergeConfig.ScriptPath, cancellationToken_0) && File.Exists(mergeConfig_0.OutputPath))
					{
						if (mergeConfig_0.MergeMode == 2)
						{
							try
							{
								OnLogLine?.Invoke("[PHASE3] Dang xoa layout tam __HT_DECOY_LAYOUT__...");
								string text6 = Path.Combine(Path.GetDirectoryName(MergeConfig.ScriptPath) ?? lGQPPNlEsMy, "_cleanup.scr");
								BePLi4gaSBs(text6, "__HT_DECOY_LAYOUT__");
								string tempOut = Path.Combine(lGQPPNlEsMy, "_merged_cleanup.dwg");
								File.Copy(mergeConfig_0.OutputPath, tempOut, overwrite: true);
								DateTime beforeWrite = File.GetLastWriteTimeUtc(tempOut);
								if (!(await kB6LiuKeRoH(emkPP3uV3XC, tempOut, text6, cancellationToken_0, null) & (File.Exists(tempOut) && File.GetLastWriteTimeUtc(tempOut) > beforeWrite)))
								{
									OnLogLine?.Invoke("[WARNING] Pha 3 khong xoa duoc layout tam, file gop van duoc giu nguyen.");
								}
								else
								{
									File.Copy(tempOut, mergeConfig_0.OutputPath, overwrite: true);
									OnLogLine?.Invoke("[PHASE3] Da xoa layout tam.");
								}
							}
							catch (Exception ex2)
							{
								OnLogLine?.Invoke("[WARNING] Pha 3 loi: " + ex2.Message);
							}
						}
						return (true, "Hoàn tất! File: " + mergeConfig_0.OutputPath);
					}
					if (!File.Exists(mergeConfig_0.OutputPath))
					{
						return (false, "accoreconsole kết thúc nhưng file output không tồn tại.\nLog: " + MergeConfig.LogPath);
					}
					return (false, "accoreconsole kết thúc với lỗi.\nLog: " + MergeConfig.LogPath);
				}
				return (false, "Không có file nguồn hợp lệ.");
			}
		}
		return (false, "Plugin DLL không tìm thấy:\n" + text);
	}

	private async Task<bool> M7cLi5chyZC(string string_1, string string_2, string string_3, string string_4, CancellationToken cancellationToken_0)
	{
		string text = Path.GetDirectoryName(string_2) ?? Path.GetTempPath();
		ProcessStartInfo processStartInfo = new ProcessStartInfo
		{
			FileName = string_1,
			Arguments = $"/i \"{string_2}\" /s \"{string_4}\" /l en-US",
			WorkingDirectory = text,
			UseShellExecute = false,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			CreateNoWindow = true
		};
		processStartInfo.EnvironmentVariables["HT_FLATTEN_OUT"] = string_3;
		processStartInfo.EnvironmentVariables["HT_ACCORE_DLL"] = HQgLipfxVUx.Replace("\\", "/");
		processStartInfo.EnvironmentVariables["HT_ACCORE_CMD"] = "FLATTENFILE";
		processStartInfo.EnvironmentVariables["ACAD"] = text;
		Process HgePP6O3R5k = new Process
		{
			StartInfo = processStartInfo,
			EnableRaisingEvents = true
		};
		try
		{
			TaskCompletionSource<bool> BSTPPrvx7C5 = new TaskCompletionSource<bool>();
			HgePP6O3R5k.OutputDataReceived += (object sender, DataReceivedEventArgs e) =>
			{
				if (e.Data != null)
				{
					string text2 = tFVLi1HDv5l(e.Data);
					if (!string.IsNullOrWhiteSpace(text2))
					{
						ud3Li7sQpir("[EXPORT] " + text2);
						luWLiOTXLwj(text2);
					}
				}
			};
			HgePP6O3R5k.ErrorDataReceived += (object sender, DataReceivedEventArgs e) =>
			{
				if (e.Data != null)
				{
					string text2 = tFVLi1HDv5l(e.Data);
					if (!string.IsNullOrWhiteSpace(text2))
					{
						ud3Li7sQpir("[EXPORT-ERR] " + text2);
						OnLogLine?.Invoke("[ERROR] " + text2);
					}
				}
			};
			HgePP6O3R5k.Start();
			HgePP6O3R5k.BeginOutputReadLine();
			HgePP6O3R5k.BeginErrorReadLine();
			Task.Run(async () =>
			{
				bool flag = false;
				while (!flag)
				{
					try
					{
						flag = HgePP6O3R5k.HasExited;
					}
					catch
					{
						flag = true;
					}
					if (!flag)
					{
						await Task.Delay(200);
					}
				}
				try
				{
					BSTPPrvx7C5.TrySetResult(HgePP6O3R5k.ExitCode == 0 || File.Exists(string_3));
				}
				catch
				{
					BSTPPrvx7C5.TrySetResult(File.Exists(string_3));
				}
			});
			using (cancellationToken_0.Register(() =>
			{
				try
				{
					HgePP6O3R5k.Kill();
				}
				catch
				{
				}
				BSTPPrvx7C5.TrySetCanceled();
			}))
			{
				try
				{
					return await BSTPPrvx7C5.Task;
				}
				catch
				{
					return false;
				}
			}
		}
		finally
		{
			if (HgePP6O3R5k != null)
			{
				((IDisposable)HgePP6O3R5k).Dispose();
			}
		}
	}

	private async Task<bool> kB6LiuKeRoH(string string_1, string string_2, string string_3, CancellationToken cancellationToken_0, string string_4 = "MERGELAYOUTS")
	{
		string arguments = ((string_2 != null) ? $"/i \"{string_2}\" /s \"{string_3}\" /l en-US" : ("/s \"" + string_3 + "\" /l en-US"));
		string text = MergeConfig.FlatFolder;
		if (!Directory.Exists(text))
		{
			text = Path.GetDirectoryName(string_3) ?? Path.GetTempPath();
		}
		ProcessStartInfo processStartInfo = new ProcessStartInfo
		{
			FileName = string_1,
			Arguments = arguments,
			WorkingDirectory = text,
			UseShellExecute = false,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			CreateNoWindow = true
		};
		if (!string.IsNullOrEmpty(string_4))
		{
			processStartInfo.EnvironmentVariables["HT_ACCORE_DLL"] = HQgLipfxVUx.Replace("\\", "/");
			processStartInfo.EnvironmentVariables["HT_ACCORE_CMD"] = string_4;
		}
		else
		{
			processStartInfo.EnvironmentVariables.Remove("HT_ACCORE_DLL");
			processStartInfo.EnvironmentVariables.Remove("HT_ACCORE_CMD");
		}
		processStartInfo.EnvironmentVariables["ACAD"] = text;
		RlaLideMp8c = new Process
		{
			StartInfo = processStartInfo,
			EnableRaisingEvents = true
		};
		TaskCompletionSource<bool> cSlPPS8h5ku = new TaskCompletionSource<bool>();
		RlaLideMp8c.OutputDataReceived += (object sender, DataReceivedEventArgs e) =>
		{
			try
			{
				if (e.Data != null)
				{
					string text2 = tFVLi1HDv5l(e.Data);
					if (!string.IsNullOrWhiteSpace(text2))
					{
						ud3Li7sQpir("[STDOUT] " + text2);
						aYpLiqxIIi9(text2);
					}
				}
			}
			catch
			{
			}
		};
		RlaLideMp8c.ErrorDataReceived += (object sender, DataReceivedEventArgs e) =>
		{
			try
			{
				if (e.Data != null)
				{
					string text2 = tFVLi1HDv5l(e.Data);
					if (!string.IsNullOrWhiteSpace(text2))
					{
						ud3Li7sQpir("[STDERR] " + text2);
						OnLogLine?.Invoke("[ERROR] " + text2);
					}
				}
			}
			catch
			{
			}
		};
		RlaLideMp8c.Start();
		RlaLideMp8c.BeginOutputReadLine();
		RlaLideMp8c.BeginErrorReadLine();
		Task.Run(async () =>
		{
			bool flag = false;
			while (!flag)
			{
				try
				{
					flag = RlaLideMp8c == null || RlaLideMp8c.HasExited;
				}
				catch
				{
					flag = true;
				}
				if (!flag)
				{
					await Task.Delay(200);
				}
			}
			try
			{
				cSlPPS8h5ku.TrySetResult(RlaLideMp8c != null && RlaLideMp8c.ExitCode == 0);
			}
			catch
			{
				cSlPPS8h5ku.TrySetResult(result: false);
			}
		});
		using (cancellationToken_0.Register(() =>
		{
			try
			{
				RlaLideMp8c?.Kill();
			}
			catch
			{
			}
			cSlPPS8h5ku.TrySetCanceled();
		}))
		{
			try
			{
				return await cSlPPS8h5ku.Task;
			}
			catch (TaskCanceledException)
			{
				return false;
			}
		}
	}

	public void Cancel()
	{
		try
		{
			RlaLideMp8c?.Kill();
		}
		catch
		{
		}
	}

	private static string tFVLi1HDv5l(string string_1)
	{
		if (!string.IsNullOrEmpty(string_1))
		{
			return string_1.Replace("\0", "").Trim();
		}
		return string.Empty;
	}

	private static void ud3Li7sQpir(string string_1)
	{
		try
		{
			lock (dQ5Litvrvrb)
			{
				File.AppendAllText(MergeConfig.LogPath, string_1 + Environment.NewLine, Encoding.UTF8);
			}
		}
		catch
		{
		}
	}

	private void luWLiOTXLwj(string string_1)
	{
		if (string.IsNullOrWhiteSpace(string_1))
		{
			return;
		}
		int num = string_1.IndexOf('[');
		if (num >= 0)
		{
			string text = string_1.Substring(num);
			if (text.StartsWith("[ERROR]") || text.StartsWith("[FLATTEN]"))
			{
				OnLogLine?.Invoke(text);
				return;
			}
		}
		if (string_1.IndexOf("Cannot load assembly", StringComparison.OrdinalIgnoreCase) >= 0 || string_1.IndexOf("Unknown command", StringComparison.OrdinalIgnoreCase) >= 0 || string_1.IndexOf("System.BadImageFormatException", StringComparison.OrdinalIgnoreCase) >= 0 || string_1.IndexOf("FileNotFoundException", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			OnLogLine?.Invoke("[ERROR] " + string_1);
		}
	}

	private void aYpLiqxIIi9(string string_1)
	{
		if (string.IsNullOrWhiteSpace(string_1))
		{
			return;
		}
		int num = string_1.IndexOf('[');
		string text = ((num >= 0) ? string_1.Substring(num) : string_1);
		if (text.StartsWith("["))
		{
			OnLogLine?.Invoke(text);
		}
		if (text.StartsWith("[PROGRESS]"))
		{
			string text2 = text.Substring("[PROGRESS]".Length).Trim();
			int num2 = text2.IndexOf('/');
			int num3 = text2.IndexOf(' ', num2 + 1);
			if (num2 > 0 && num3 > num2 && int.TryParse(text2.Substring(0, num2), out var result) && int.TryParse(text2.Substring(num2 + 1, num3 - num2 - 1), out var result2))
			{
				string arg = ((num3 + 1 >= text2.Length) ? "" : text2.Substring(num3 + 1));
				OnProgress?.Invoke(result, result2, arg);
			}
		}
		else if (text.StartsWith("[COMPLETE]"))
		{
			OnCompleted?.Invoke(arg1: true, text.Substring("[COMPLETE]".Length).Trim());
		}
	}

	private static bool EeyLigURZtS(string string_1)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(string_1);
			if (string.IsNullOrEmpty(directoryName))
			{
				return false;
			}
			if (File.Exists(Path.Combine(directoryName, "acdbmgd.runtimeconfig.json")) || File.Exists(Path.Combine(directoryName, "accoreconsole.runtimeconfig.json")) || Directory.GetFiles(directoryName, "*.runtimeconfig.json").Length != 0)
			{
				return true;
			}
			string text = Path.Combine(directoryName, "accore.dll");
			string text2 = ((!File.Exists(text)) ? string_1 : text);
			if (File.Exists(text2))
			{
				FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(text2);
				if (versionInfo.FileMajorPart >= 25)
				{
					return true;
				}
				if (versionInfo.FileMajorPart > 0 && versionInfo.FileMajorPart < 25)
				{
					return false;
				}
			}
			if (directoryName.IndexOf("AutoCAD 2025", StringComparison.OrdinalIgnoreCase) >= 0 || directoryName.IndexOf("AutoCAD 2026", StringComparison.OrdinalIgnoreCase) >= 0 || directoryName.IndexOf("AutoCAD 2027", StringComparison.OrdinalIgnoreCase) >= 0 || directoryName.IndexOf("AutoCAD 2028", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static string J3eLiaq6Jrg(string string_1, string string_2)
	{
		bool flag = EeyLigURZtS(string_1);
		string text = ((!string.IsNullOrWhiteSpace(string_2)) ? Path.GetDirectoryName(string_2) : Path.GetDirectoryName(typeof(AutoCadMergeRunner).Assembly.Location));
		string text2 = (flag ? "net8.0-windows" : "net48");
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(text))
		{
			if (!flag)
			{
				list.Add(Path.Combine(text, "HtStructural.Acad.dll"));
			}
			else
			{
				list.Add(Path.Combine(text, "AcadNet8", "HtStructural.Acad.dll"));
			}
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(text);
				int num = 0;
				while (num < 6 && directoryInfo != null)
				{
					list.Add(Path.Combine(directoryInfo.FullName, "HtStructural.Acad", "bin", "Release", text2, "HtStructural.Acad.dll"));
					list.Add(Path.Combine(directoryInfo.FullName, "HtStructural.Acad", "bin", "Debug", text2, "HtStructural.Acad.dll"));
					list.Add(Path.Combine(directoryInfo.FullName, "src", "HtStructural.Acad", "bin", "Release", text2, "HtStructural.Acad.dll"));
					list.Add(Path.Combine(directoryInfo.FullName, "src", "HtStructural.Acad", "bin", "Debug", text2, "HtStructural.Acad.dll"));
					num++;
					directoryInfo = directoryInfo.Parent;
				}
			}
			catch
			{
			}
		}
		try
		{
			string text3 = "F:\\00_HtCode\\HtStructural\\src\\HtStructural.Acad\\bin";
			if (Directory.Exists(text3))
			{
				list.Add(Path.Combine(text3, "Release", text2, "HtStructural.Acad.dll"));
				list.Add(Path.Combine(text3, "Debug", text2, "HtStructural.Acad.dll"));
			}
		}
		catch
		{
		}
		string text4 = null;
		DateTime dateTime = DateTime.MinValue;
		foreach (string item in list)
		{
			if (string.IsNullOrWhiteSpace(item) || !File.Exists(item))
			{
				continue;
			}
			try
			{
				DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(item);
				if (text4 == null || lastWriteTimeUtc > dateTime)
				{
					text4 = item;
					dateTime = lastWriteTimeUtc;
				}
			}
			catch
			{
				if (text4 == null)
				{
					text4 = item;
				}
			}
		}
		if (!string.IsNullOrEmpty(text4))
		{
			return text4;
		}
		List<string> list2 = new List<string>();
		if (!string.IsNullOrEmpty(text))
		{
			if (!string.IsNullOrWhiteSpace(string_2))
			{
				list2.Add(string_2);
			}
			list2.Add(Path.Combine(text, "HtStructural.Acad.dll"));
			list2.Add(Path.Combine(text, "AcadNet8", "HtStructural.Acad.dll"));
		}
		foreach (string item2 in list2)
		{
			if (!string.IsNullOrWhiteSpace(item2) && File.Exists(item2))
			{
				return item2;
			}
		}
		if (!string.IsNullOrWhiteSpace(string_2))
		{
			return string_2;
		}
		return Path.Combine(text ?? "", "HtStructural.Acad.dll");
	}

	private string wKSLiKhPToS()
	{
		List<string> list = new List<string>();
		RegistryKey[] array = new RegistryKey[2]
		{
			Registry.LocalMachine,
			Registry.CurrentUser
		};
		string[] subKeyNames;
		foreach (RegistryKey registryKey in array)
		{
			try
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Autodesk\\AutoCAD");
				if (registryKey2 == null)
				{
					continue;
				}
				foreach (string item in registryKey2.GetSubKeyNames().OrderByDescending((string k) => k, StringComparer.OrdinalIgnoreCase).ToList())
				{
					using RegistryKey registryKey3 = registryKey2.OpenSubKey(item);
					if (registryKey3 == null)
					{
						continue;
					}
					subKeyNames = registryKey3.GetSubKeyNames();
					foreach (string name in subKeyNames)
					{
						using RegistryKey registryKey4 = registryKey3.OpenSubKey(name);
						string text = registryKey4?.GetValue("AcadLocation") as string;
						if (!string.IsNullOrWhiteSpace(text))
						{
							string text2 = Path.Combine(text, "accoreconsole.exe");
							if (File.Exists(text2) && !list.Contains(text2, StringComparer.OrdinalIgnoreCase))
							{
								list.Add(text2);
							}
						}
					}
				}
			}
			catch
			{
			}
		}
		subKeyNames = new string[9] { "C:\\Program Files\\Autodesk\\AutoCAD 2027\\accoreconsole.exe", "C:\\Program Files\\Autodesk\\AutoCAD 2026\\accoreconsole.exe", "C:\\Program Files\\Autodesk\\AutoCAD 2025\\accoreconsole.exe", "C:\\Program Files\\Autodesk\\AutoCAD 2024\\accoreconsole.exe", "C:\\Program Files\\Autodesk\\AutoCAD 2023\\accoreconsole.exe", "C:\\Program Files\\Autodesk\\AutoCAD 2022\\accoreconsole.exe", "C:\\Program Files\\Autodesk\\AutoCAD 2021\\accoreconsole.exe", "C:\\Program Files\\Autodesk\\AutoCAD 2020\\accoreconsole.exe", "C:\\Program Files\\Autodesk\\AutoCAD 2019\\accoreconsole.exe" };
		foreach (string text3 in subKeyNames)
		{
			if (File.Exists(text3) && !list.Contains(text3, StringComparer.OrdinalIgnoreCase))
			{
				list.Add(text3);
			}
		}
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Autodesk");
			if (Directory.Exists(path))
			{
				foreach (string item2 in Directory.GetDirectories(path, "AutoCAD*").OrderByDescending((string d) => d, StringComparer.OrdinalIgnoreCase))
				{
					string text4 = Path.Combine(item2, "accoreconsole.exe");
					if (File.Exists(text4) && !list.Contains(text4, StringComparer.OrdinalIgnoreCase))
					{
						list.Add(text4);
					}
				}
			}
		}
		catch
		{
		}
		if (list.Count > 0)
		{
			foreach (string item3 in list)
			{
				if (File.Exists(J3eLiaq6Jrg(item3, HQgLipfxVUx)))
				{
					return item3;
				}
			}
			return list[0];
		}
		throw new FileNotFoundException("Không tìm thấy accoreconsole.exe.\nVui lòng đảm bảo AutoCAD (2019 trở lên) đã được cài đặt.");
	}

	private static void DuRLiEQvBbF(string string_1, string string_2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("FILEDIA");
		stringBuilder.AppendLine("0");
		stringBuilder.AppendLine("CMDDIA");
		stringBuilder.AppendLine("0");
		stringBuilder.AppendLine("SECURELOAD");
		stringBuilder.AppendLine("0");
		stringBuilder.AppendLine("_.NETLOAD");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
		handler.AppendLiteral("\"");
		handler.AppendFormatted(string_2.Replace("\\", "/"));
		handler.AppendLiteral("\"");
		stringBuilder2.AppendLine(ref handler);
		stringBuilder.AppendLine("MERGELAYOUTS");
		stringBuilder.AppendLine("_.QUIT");
		stringBuilder.AppendLine("_Y");
		File.WriteAllText(string_1, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	private static void BePLi4gaSBs(string string_1, string string_2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("FILEDIA");
		stringBuilder.AppendLine("0");
		stringBuilder.AppendLine("CMDDIA");
		stringBuilder.AppendLine("0");
		stringBuilder.AppendLine("_.-LAYOUT");
		stringBuilder.AppendLine("_D");
		stringBuilder.AppendLine(string_2);
		stringBuilder.AppendLine("_.QSAVE");
		stringBuilder.AppendLine("_.QUIT");
		stringBuilder.AppendLine("_Y");
		File.WriteAllText(string_1, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	private static void qdlLioI6GCw(string string_1, string string_2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("FILEDIA");
		stringBuilder.AppendLine("0");
		stringBuilder.AppendLine("CMDDIA");
		stringBuilder.AppendLine("0");
		stringBuilder.AppendLine("SECURELOAD");
		stringBuilder.AppendLine("0");
		stringBuilder.AppendLine("_.NETLOAD");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
		handler.AppendLiteral("\"");
		handler.AppendFormatted(string_2.Replace("\\", "/"));
		handler.AppendLiteral("\"");
		stringBuilder2.AppendLine(ref handler);
		stringBuilder.AppendLine("FLATTENFILE");
		stringBuilder.AppendLine("_.QUIT");
		stringBuilder.AppendLine("_Y");
		File.WriteAllText(string_1, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	public static (bool, string, string) BEULik1Z4Yp()
	{
		try
		{
			string text = new AutoCadMergeRunner("").wKSLiKhPToS();
			string text2 = Path.Combine(Path.GetDirectoryName(text), "accore.dll");
			string text3 = ((!File.Exists(text2)) ? text : text2);
			string item = ((!File.Exists(text3)) ? "Unknown" : (FileVersionInfo.GetVersionInfo(text3).ProductVersion ?? "Unknown"));
			return (true, item, text);
		}
		catch
		{
			return (false, null, null);
		}
	}

	static AutoCadMergeRunner()
	{
		dQ5Litvrvrb = new object();
	}

	internal static bool LewAO0w0qg23taZFcspA()
	{
		return A2HKPww0OQ8BHqHTBnDF == null;
	}
}
