using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Events;
using Autodesk.Revit.UI;
using Microsoft.Win32;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Management.AutoBackup;

public static class AutoBackupService
{
	private static readonly object QjXL9aGIe2U;

	private static readonly ConcurrentDictionary<string, DocumentBackupState> Mu8L9KsCRkX;

	private static readonly Stopwatch QBHL9Ewlt2T;

	private static readonly Regex MIWL94CtxS7;

	private static bool zo8L9oknD7m;

	private static bool P2YL9k4mT5m;

	private static AutoBackupSettings laAL9AEf6MS;

	internal static object uWp1mqwf39oAF8RUJ3OV;

	public static AutoBackupSettings Settings
	{
		get
		{
			if (laAL9AEf6MS == null)
			{
				OiXL9wLaRwX();
			}
			return laAL9AEf6MS;
		}
	}

	private static string FQ9L9hbL2sa()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "AutoBackupConfig.json");
	}

	public static void OiXL9wLaRwX()
	{
		lock (QjXL9aGIe2U)
		{
			try
			{
				string path = FQ9L9hbL2sa();
				if (File.Exists(path))
				{
					AutoBackupSettings autoBackupSettings = JsonConvert.DeserializeObject<AutoBackupSettings>(File.ReadAllText(path, Encoding.UTF8));
					if (autoBackupSettings != null)
					{
						if (autoBackupSettings.IntervalMinutes <= 0)
						{
							autoBackupSettings.IntervalMinutes = 30;
						}
						if (autoBackupSettings.MaxBackupCount <= 0)
						{
							autoBackupSettings.MaxBackupCount = 5;
						}
						laAL9AEf6MS = autoBackupSettings;
						return;
					}
				}
			}
			catch (Exception)
			{
			}
			laAL9AEf6MS = new AutoBackupSettings();
		}
	}

	public static void ExpL9Q6Ndtp()
	{
		lock (QjXL9aGIe2U)
		{
			try
			{
				string path = FQ9L9hbL2sa();
				string contents = JsonConvert.SerializeObject(Settings, Formatting.Indented);
				File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
			catch (Exception)
			{
			}
		}
	}

	public static void Initialize(UIControlledApplication application)
	{
		if (zo8L9oknD7m || application == null)
		{
			return;
		}
		OiXL9wLaRwX();
		try
		{
			ControlledApplication controlledApplication = application.ControlledApplication;
			controlledApplication.DocumentOpened += AxvL928MQcU;
			controlledApplication.DocumentCreated += eZZL9fa95Fh;
			controlledApplication.DocumentSaved += AarL9IlkbTO;
			controlledApplication.DocumentSavedAs += svsL9ym8qPh;
			controlledApplication.DocumentSynchronizedWithCentral += cxwL9S0Rqt3;
			controlledApplication.DocumentChanged += B1FL9WigBOB;
			controlledApplication.DocumentClosing += rREL98UklMY;
			application.Idling += UyuL95xU9L0;
			zo8L9oknD7m = true;
		}
		catch (Exception)
		{
		}
	}

	public static void VKSL96Ro6CI(UIControlledApplication uicontrolledApplication_0)
	{
		if (!zo8L9oknD7m || uicontrolledApplication_0 == null)
		{
			return;
		}
		try
		{
			ControlledApplication controlledApplication = uicontrolledApplication_0.ControlledApplication;
			controlledApplication.DocumentOpened -= AxvL928MQcU;
			controlledApplication.DocumentCreated -= eZZL9fa95Fh;
			controlledApplication.DocumentSaved -= AarL9IlkbTO;
			controlledApplication.DocumentSavedAs -= svsL9ym8qPh;
			controlledApplication.DocumentSynchronizedWithCentral -= cxwL9S0Rqt3;
			controlledApplication.DocumentChanged -= B1FL9WigBOB;
			controlledApplication.DocumentClosing -= rREL98UklMY;
			uicontrolledApplication_0.Idling -= UyuL95xU9L0;
		}
		catch (Exception)
		{
		}
		finally
		{
			zo8L9oknD7m = false;
		}
	}

	public static string QvNL9rrs5uc(Document document_0)
	{
		if (document_0 == null)
		{
			return string.Empty;
		}
		if (string.IsNullOrWhiteSpace(document_0.PathName))
		{
			return "UNSAVED::" + (document_0.Title ?? "Project");
		}
		return document_0.PathName.Trim();
	}

	public static DocumentBackupState xThL9XVDlrc(Document document_0)
	{
		if (document_0 != null)
		{
			string key = QvNL9rrs5uc(document_0);
			return Mu8L9KsCRkX.GetOrAdd(key, (string k) => new DocumentBackupState
			{
				DocumentKey = k,
				DocumentTitle = (document_0.Title ?? "Project"),
				LastSavedUtc = DateTime.UtcNow,
				UnsavedChangesCount = 0
			});
		}
		return new DocumentBackupState();
	}

	private static void a7rL90x3rZP(Document document_0)
	{
		if (document_0 != null && !document_0.IsFamilyDocument)
		{
			DocumentBackupState documentBackupState = xThL9XVDlrc(document_0);
			documentBackupState.DocumentTitle = document_0.Title ?? "Project";
			documentBackupState.LastSavedUtc = DateTime.UtcNow;
			documentBackupState.SnoozeUntilUtc = null;
			documentBackupState.UnsavedChangesCount = 0;
		}
	}

	private static void AxvL928MQcU(object sender, RevitAPIPostDocEventArgs e)
	{
		if (e?.Document != null && !e.Document.IsFamilyDocument)
		{
			a7rL90x3rZP(e.Document);
		}
	}

	private static void eZZL9fa95Fh(object sender, RevitAPIPostDocEventArgs e)
	{
		if (e?.Document != null && !e.Document.IsFamilyDocument)
		{
			a7rL90x3rZP(e.Document);
		}
	}

	private static void AarL9IlkbTO(object sender, RevitAPIPostDocEventArgs e)
	{
		if (e?.Document != null && !e.Document.IsFamilyDocument)
		{
			a7rL90x3rZP(e.Document);
		}
	}

	private static void svsL9ym8qPh(object sender, RevitAPIPostDocEventArgs e)
	{
		if (e?.Document != null && !e.Document.IsFamilyDocument)
		{
			a7rL90x3rZP(e.Document);
		}
	}

	private static void cxwL9S0Rqt3(object sender, RevitAPIPostDocEventArgs e)
	{
		if (e?.Document != null && !e.Document.IsFamilyDocument)
		{
			a7rL90x3rZP(e.Document);
		}
	}

	private static void B1FL9WigBOB(object sender, DocumentChangedEventArgs e)
	{
		try
		{
			Document document = e?.GetDocument();
			if (document != null && !document.IsFamilyDocument && !document.IsReadOnly)
			{
				xThL9XVDlrc(document).UnsavedChangesCount++;
			}
		}
		catch
		{
		}
	}

	private static void rREL98UklMY(object sender, RevitAPIPreDocEventArgs e)
	{
		try
		{
			if (e?.Document != null)
			{
				string key = QvNL9rrs5uc(e.Document);
				Mu8L9KsCRkX.TryRemove(key, out var _);
			}
		}
		catch
		{
		}
	}

	private static void UyuL95xU9L0(object object_2, object object_3)
	{
		if (QBHL9Ewlt2T.ElapsedMilliseconds < 10000L)
		{
			return;
		}
		QBHL9Ewlt2T.Restart();
		if (P2YL9k4mT5m || !Settings.IsEnabled)
		{
			return;
		}
		Document document = (object_2 as UIApplication)?.ActiveUIDocument?.Document;
		if (document == null || document.IsFamilyDocument || document.IsReadOnly || document.IsModifiable)
		{
			return;
		}
		DocumentBackupState documentBackupState = xThL9XVDlrc(document);
		if (documentBackupState.IsPromptShowing || documentBackupState.UnsavedChangesCount <= 0 || documentBackupState.IxsL9UJgHMI(Settings.IntervalMinutes) > TimeSpan.Zero)
		{
			return;
		}
		P2YL9k4mT5m = true;
		try
		{
			if (Settings.Mode != AutoBackupMode.SilentAutoBackup || string.IsNullOrWhiteSpace(document.PathName))
			{
				documentBackupState.IsPromptShowing = true;
				try
				{
					new BackupWarningWindow(document, documentBackupState).ShowDialog();
					return;
				}
				finally
				{
					documentBackupState.IsPromptShowing = false;
				}
			}
			ybaL97iuIsd(document, bool_2: true, out var _);
		}
		catch (Exception)
		{
		}
		finally
		{
			P2YL9k4mT5m = false;
		}
	}

	public static string NHhL9uuc4G0(Document document_0)
	{
		if (string.IsNullOrWhiteSpace(Settings.CustomBackupFolder))
		{
			if (document_0 != null && !string.IsNullOrWhiteSpace(document_0.PathName))
			{
				string directoryName = Path.GetDirectoryName(document_0.PathName);
				if (!string.IsNullOrWhiteSpace(directoryName))
				{
					return Path.Combine(directoryName, "_HT_Backup");
				}
			}
			return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "_HT_Backup");
		}
		return Settings.CustomBackupFolder.Trim();
	}

	public static string NdEL91fpNxC(object object_2)
	{
		if (!string.IsNullOrWhiteSpace(Settings.CustomBackupFolder))
		{
			string text = Settings.CustomBackupFolder.Trim();
			string fileName = Path.GetFileName(text.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
			if (!string.IsNullOrEmpty(fileName))
			{
				return "...\\" + fileName;
			}
			return text;
		}
		return "...\\_HT_Backup";
	}

	public static bool ybaL97iuIsd(Document document_0, bool bool_2, out string string_0)
	{
		string_0 = string.Empty;
		if (document_0 == null)
		{
			string_0 = "Không tìm thấy mô hình đang mở.";
			return false;
		}
		if (document_0.IsModifiable)
		{
			string_0 = "Mô hình đang trong lệnh chỉnh sửa, vui lòng kết thúc lệnh trước.";
			return false;
		}
		try
		{
			if (!string.IsNullOrWhiteSpace(document_0.PathName))
			{
				document_0.Save();
			}
			else
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Title = "Lưu mô hình Revit lần đầu",
					Filter = "Revit Project (*.rvt)|*.rvt",
					FileName = (document_0.Title ?? "Project1").Replace(".rvt", "") + ".rvt"
				};
				if (saveFileDialog.ShowDialog() != true || string.IsNullOrWhiteSpace(saveFileDialog.FileName))
				{
					string_0 = "Đã hủy thao tác lưu.";
					return false;
				}
				string fileName = saveFileDialog.FileName;
				if (File.Exists(fileName))
				{
					File.Delete(fileName);
				}
				SaveAsOptions options = new SaveAsOptions
				{
					Compact = false
				};
				document_0.SaveAs(fileName, options);
			}
			if (!bool_2 || string.IsNullOrWhiteSpace(document_0.PathName) || !File.Exists(document_0.PathName))
			{
				string_0 = "Đã lưu tệp gốc thành công.";
			}
			else
			{
				string text = NHhL9uuc4G0(document_0);
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(document_0.PathName);
				string text2 = DateTime.Now.ToString("yyyyMMdd_HHmmss");
				string text3 = fileNameWithoutExtension + "_Backup_" + text2 + ".rvt";
				string destFileName = Path.Combine(text, text3);
				File.Copy(document_0.PathName, destFileName, overwrite: true);
				uINL9ODB8jK(text, fileNameWithoutExtension, Settings.MaxBackupCount);
				string_0 = "Đã sao lưu: " + text3;
			}
			a7rL90x3rZP(document_0);
			return true;
		}
		catch (Exception ex)
		{
			string_0 = "Lỗi sao lưu: " + ex.Message;
			return false;
		}
	}

	private static void uINL9ODB8jK(string string_0, string string_1, int int_0)
	{
		try
		{
			if (!Directory.Exists(string_0))
			{
				return;
			}
			int num = Math.Max(1, int_0);
			string YbBPRbGySNO = string_1 + "_Backup_";
			List<FileInfo> list = (from f in new DirectoryInfo(string_0).GetFiles("*.rvt", SearchOption.TopDirectoryOnly)
				where f.Name.StartsWith(YbBPRbGySNO, StringComparison.OrdinalIgnoreCase)
				orderby f.LastWriteTimeUtc descending
				select f).ToList();
			if (list.Count <= num)
			{
				return;
			}
			foreach (FileInfo item in list.Skip(num))
			{
				try
				{
					item.Delete();
				}
				catch
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public static List<BackupFileItem> sVAL9qdXCne(Document document_0)
	{
		List<BackupFileItem> list = new List<BackupFileItem>();
		try
		{
			string path = NHhL9uuc4G0(document_0);
			if (!Directory.Exists(path))
			{
				return list;
			}
			List<FileInfo> list2 = (from f in new DirectoryInfo(path).GetFiles("*.rvt", SearchOption.TopDirectoryOnly)
				where !MIWL94CtxS7.IsMatch(f.Name)
				orderby f.LastWriteTime descending
				select f).ToList();
			int num = 1;
			foreach (FileInfo item in list2)
			{
				double num2 = (double)item.Length / 1048576.0;
				string timeText = ((!(item.LastWriteTime.Date == DateTime.Today)) ? item.LastWriteTime.ToString("dd/MM HH:mm") : item.LastWriteTime.ToString("HH:mm"));
				list.Add(new BackupFileItem
				{
					Index = num++,
					FileName = item.Name,
					FullPath = item.FullName,
					SizeBytes = item.Length,
					SizeMbText = num2.ToString("0.0"),
					LastModified = item.LastWriteTime,
					TimeText = timeText,
					IsRevitTempBackup = false
				});
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	public static int evLL9g0Tjox(Document document_0)
	{
		int num = 0;
		try
		{
			List<string> list = new List<string>();
			string text = NHhL9uuc4G0(document_0);
			if (!string.IsNullOrWhiteSpace(text) && Directory.Exists(text))
			{
				list.Add(text);
			}
			if (document_0 != null && !string.IsNullOrWhiteSpace(document_0.PathName))
			{
				string directoryName = Path.GetDirectoryName(document_0.PathName);
				if (!string.IsNullOrWhiteSpace(directoryName) && Directory.Exists(directoryName))
				{
					list.Add(directoryName);
				}
			}
			foreach (string item in list.Distinct(StringComparer.OrdinalIgnoreCase))
			{
				foreach (FileInfo item2 in from f in new DirectoryInfo(item).GetFiles("*.rvt", SearchOption.TopDirectoryOnly)
					where MIWL94CtxS7.IsMatch(f.Name)
					select f)
				{
					try
					{
						item2.Delete();
						num++;
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return num;
	}

	static AutoBackupService()
	{
		QjXL9aGIe2U = new object();
		Mu8L9KsCRkX = new ConcurrentDictionary<string, DocumentBackupState>(StringComparer.OrdinalIgnoreCase);
		QBHL9Ewlt2T = Stopwatch.StartNew();
		MIWL94CtxS7 = new Regex("\\.\\d{4}\\.rvt$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}

	internal static bool hTlhruwfZnsf5nlN4Vo3()
	{
		return uWp1mqwf39oAF8RUJ3OV == null;
	}
}
