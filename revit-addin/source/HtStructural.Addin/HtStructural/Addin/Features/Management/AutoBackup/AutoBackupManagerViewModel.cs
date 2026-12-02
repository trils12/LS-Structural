using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Threading;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Management.AutoBackup;

public class AutoBackupManagerViewModel : INotifyPropertyChanged, IDisposable
{
	private readonly Document DfmLxl1h2rg;

	private readonly DocumentBackupState cCGLxMXFnNR;

	private readonly DispatcherTimer y33Lx9UqqZ7;

	private string rD9Lxx6av44 = "0p";

	private string FeXLxmr61qa = "0";

	private string bwcLxjkxMLH = "30:00";

	private bool r8QLxNA188R;

	private AutoBackupMode m1QLxceGJi0;

	private int yLbLxTJC53K = 30;

	private string RqqLx3HKae1 = "30";

	private MaxBackupCountOption atWLxZmAJTJ;

	private string VLULxPcLMj1 = string.Empty;

	private string eJxLxRYmqFJ = "...\\_HT_Backup";

	private BackupFileItem cQWLxJeXbva;

	private string wJ0LxDUXNvj = "LỊCH SỬ BẢN LƯU (0/5)";

	private string nPiLxbWi3Y1 = "0 MB";

	private string ulHLxvhOknk = string.Empty;

	[CompilerGenerated]
	private readonly ObservableCollection<MaxBackupCountOption> plsLxBe1xZM = new ObservableCollection<MaxBackupCountOption>
	{
		new MaxBackupCountOption
		{
			Value = 3,
			Label = "3 bản"
		},
		new MaxBackupCountOption
		{
			Value = 5,
			Label = "5 bản"
		},
		new MaxBackupCountOption
		{
			Value = 10,
			Label = "10 bản"
		}
	};

	[CompilerGenerated]
	private readonly ObservableCollection<BackupFileItem> gsBLxGiHTUG = new ObservableCollection<BackupFileItem>();

	internal static object rgnbU5wfR0gqNbwX51os;

	public ObservableCollection<MaxBackupCountOption> MaxCountOptions
	{
		[CompilerGenerated]
		get
		{
			return plsLxBe1xZM;
		}
	}

	public ObservableCollection<BackupFileItem> BackupItems
	{
		[CompilerGenerated]
		get
		{
			return gsBLxGiHTUG;
		}
	}

	public string ElapsedText
	{
		get
		{
			return rD9Lxx6av44;
		}
		set
		{
			rD9Lxx6av44 = value;
			Oe2Lxi97qiA("ElapsedText");
		}
	}

	public string ChangesCountText
	{
		get
		{
			return FeXLxmr61qa;
		}
		set
		{
			FeXLxmr61qa = value;
			Oe2Lxi97qiA("ChangesCountText");
		}
	}

	public string CountdownText
	{
		get
		{
			return bwcLxjkxMLH;
		}
		set
		{
			bwcLxjkxMLH = value;
			Oe2Lxi97qiA("CountdownText");
		}
	}

	public bool IsAutoBackupEnabled
	{
		get
		{
			return r8QLxNA188R;
		}
		set
		{
			if (r8QLxNA188R != value)
			{
				r8QLxNA188R = value;
				Oe2Lxi97qiA("IsAutoBackupEnabled");
				k2PL9tsAOSE();
			}
		}
	}

	public bool IsPromptMode
	{
		get
		{
			return m1QLxceGJi0 == AutoBackupMode.PromptBeforeBackup;
		}
		set
		{
			if (value && m1QLxceGJi0 != AutoBackupMode.PromptBeforeBackup)
			{
				m1QLxceGJi0 = AutoBackupMode.PromptBeforeBackup;
				nXJL9dWcYtV();
			}
		}
	}

	public bool IsSilentMode
	{
		get
		{
			return m1QLxceGJi0 == AutoBackupMode.SilentAutoBackup;
		}
		set
		{
			if (value && m1QLxceGJi0 != AutoBackupMode.SilentAutoBackup)
			{
				m1QLxceGJi0 = AutoBackupMode.SilentAutoBackup;
				nXJL9dWcYtV();
			}
		}
	}

	public bool IsRemindMode
	{
		get
		{
			return m1QLxceGJi0 == AutoBackupMode.ReminderOnly;
		}
		set
		{
			if (value && m1QLxceGJi0 != AutoBackupMode.ReminderOnly)
			{
				m1QLxceGJi0 = AutoBackupMode.ReminderOnly;
				nXJL9dWcYtV();
			}
		}
	}

	public string IntervalMinutesText
	{
		get
		{
			return RqqLx3HKae1;
		}
		set
		{
			RqqLx3HKae1 = value ?? string.Empty;
			if (int.TryParse(RqqLx3HKae1.Trim(), out var result) && result >= 1)
			{
				yLbLxTJC53K = Math.Min(1440, result);
			}
			Oe2Lxi97qiA("IntervalMinutesText");
			k2PL9tsAOSE();
		}
	}

	public MaxBackupCountOption SelectedMaxCountOption
	{
		get
		{
			return atWLxZmAJTJ;
		}
		set
		{
			atWLxZmAJTJ = value;
			Oe2Lxi97qiA("SelectedMaxCountOption");
			D6wLxVfeiZr();
		}
	}

	public string ShortFolderDisplay
	{
		get
		{
			return eJxLxRYmqFJ;
		}
		set
		{
			eJxLxRYmqFJ = value;
			Oe2Lxi97qiA("ShortFolderDisplay");
		}
	}

	public BackupFileItem SelectedBackupItem
	{
		get
		{
			return cQWLxJeXbva;
		}
		set
		{
			cQWLxJeXbva = value;
			Oe2Lxi97qiA("SelectedBackupItem");
		}
	}

	public string HistoryHeaderText
	{
		get
		{
			return wJ0LxDUXNvj;
		}
		set
		{
			wJ0LxDUXNvj = value;
			Oe2Lxi97qiA("HistoryHeaderText");
		}
	}

	public string TotalSizeText
	{
		get
		{
			return nPiLxbWi3Y1;
		}
		set
		{
			nPiLxbWi3Y1 = value;
			Oe2Lxi97qiA("TotalSizeText");
		}
	}

	public string StatusText
	{
		get
		{
			return ulHLxvhOknk;
		}
		set
		{
			ulHLxvhOknk = value;
			Oe2Lxi97qiA("StatusText");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public AutoBackupManagerViewModel(Document document_1)
	{
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected Obj, but got Unknown
		DfmLxl1h2rg = document_1;
		cCGLxMXFnNR = AutoBackupService.xThL9XVDlrc(document_1);
		AutoBackupSettings a45PRBPNwKv = AutoBackupService.Settings;
		r8QLxNA188R = a45PRBPNwKv.IsEnabled;
		m1QLxceGJi0 = a45PRBPNwKv.Mode;
		VLULxPcLMj1 = a45PRBPNwKv.CustomBackupFolder ?? string.Empty;
		yLbLxTJC53K = ((a45PRBPNwKv.IntervalMinutes <= 0) ? 30 : a45PRBPNwKv.IntervalMinutes);
		RqqLx3HKae1 = yLbLxTJC53K.ToString();
		atWLxZmAJTJ = MaxCountOptions.FirstOrDefault((MaxBackupCountOption x) => x.Value == a45PRBPNwKv.MaxBackupCount) ?? MaxCountOptions[1];
		R40L9pdF2Gg();
		btOL9zbcXIe();
		k2PL9tsAOSE();
		object obj;
		if (DfmLxl1h2rg != null && !string.IsNullOrWhiteSpace(DfmLxl1h2rg.PathName))
		{
			obj = Path.GetFileName(DfmLxl1h2rg.PathName);
		}
		else
		{
			Document dfmLxl1h2rg = DfmLxl1h2rg;
			if (dfmLxl1h2rg != null)
			{
				obj = dfmLxl1h2rg.Title;
				if (obj != null)
				{
					goto IL_020c;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Chưa mở mô hình";
		}
		goto IL_020c;
		IL_020c:
		string statusText = (string)obj;
		StatusText = statusText;
		y33Lx9UqqZ7 = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(1.0)
		};
		y33Lx9UqqZ7.Tick += (object? sender, EventArgs e) =>
		{
			k2PL9tsAOSE();
		};
		y33Lx9UqqZ7.Start();
	}

	private void nXJL9dWcYtV()
	{
		Oe2Lxi97qiA("IsPromptMode");
		Oe2Lxi97qiA("IsSilentMode");
		Oe2Lxi97qiA("IsRemindMode");
	}

	private void R40L9pdF2Gg()
	{
		if (string.IsNullOrWhiteSpace(VLULxPcLMj1))
		{
			ShortFolderDisplay = "...\\_HT_Backup";
			return;
		}
		string fileName = Path.GetFileName(VLULxPcLMj1.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
		ShortFolderDisplay = ((!string.IsNullOrEmpty(fileName)) ? ("...\\" + fileName) : VLULxPcLMj1);
	}

	public void k2PL9tsAOSE()
	{
		if (cCGLxMXFnNR != null)
		{
			int value = (int)Math.Floor(cCGLxMXFnNR.xpUL9H43p1m().TotalMinutes);
			ElapsedText = $"{value}p";
			ChangesCountText = cCGLxMXFnNR.UnsavedChangesCount.ToString();
			if (!r8QLxNA188R)
			{
				CountdownText = "Tắt";
				return;
			}
			int int_ = Math.Max(1, yLbLxTJC53K);
			TimeSpan timeSpan = cCGLxMXFnNR.IxsL9UJgHMI(int_);
			CountdownText = $"{(int)timeSpan.TotalMinutes:00}:{timeSpan.Seconds:00}";
		}
	}

	public void btOL9zbcXIe()
	{
		BackupItems.Clear();
		foreach (BackupFileItem item in AutoBackupService.sVAL9qdXCne(DfmLxl1h2rg))
		{
			BackupItems.Add(item);
		}
		SelectedBackupItem = BackupItems.FirstOrDefault();
		D6wLxVfeiZr();
	}

	private void D6wLxVfeiZr()
	{
		int value = atWLxZmAJTJ?.Value ?? 5;
		int count = BackupItems.Count;
		HistoryHeaderText = $"LỊCH SỬ BẢN LƯU ({count}/{value})";
		double value2 = (double)BackupItems.Sum((BackupFileItem x) => x.SizeBytes) / 1048576.0;
		TotalSizeText = $"{value2:0.#} MB";
	}

	public void NBwLxnwjaW1()
	{
		AutoBackupSettings settings = AutoBackupService.Settings;
		settings.IsEnabled = r8QLxNA188R;
		settings.Mode = m1QLxceGJi0;
		settings.IntervalMinutes = Math.Max(1, yLbLxTJC53K);
		RqqLx3HKae1 = settings.IntervalMinutes.ToString();
		Oe2Lxi97qiA("IntervalMinutesText");
		settings.MaxBackupCount = atWLxZmAJTJ?.Value ?? 5;
		settings.CustomBackupFolder = VLULxPcLMj1 ?? string.Empty;
		AutoBackupService.ExpL9Q6Ndtp();
		StatusText = "Đã lưu cấu hình sao lưu.";
	}

	public void X10LxsRED3i()
	{
		NBwLxnwjaW1();
		if (AutoBackupService.ybaL97iuIsd(DfmLxl1h2rg, bool_2: true, out var string_))
		{
			StatusText = string_;
			btOL9zbcXIe();
			k2PL9tsAOSE();
		}
		else
		{
			StatusText = string_;
		}
	}

	public void Dv7LxHlH7I8()
	{
		try
		{
			string text = AutoBackupService.NHhL9uuc4G0(DfmLxl1h2rg);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			StatusText = "Không thể mở thư mục: " + ex.Message;
		}
	}

	public void DfhLxUbTVcl()
	{
		int num = AutoBackupService.evLL9g0Tjox(DfmLxl1h2rg);
		btOL9zbcXIe();
		StatusText = ((num > 0) ? $"Đã dọn {num} file .0001.rvt." : "Không có file rác .0001.rvt.");
	}

	public void zKxLxLUeCvB()
	{
		if (SelectedBackupItem == null)
		{
			return;
		}
		try
		{
			string fullPath = SelectedBackupItem.FullPath;
			string fileName = SelectedBackupItem.FileName;
			if (File.Exists(fullPath))
			{
				File.Delete(fullPath);
			}
			btOL9zbcXIe();
			StatusText = "Đã xóa: " + fileName;
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi khi xóa: " + ex.Message;
		}
	}

	public void n8uLxCv5jVP(string string_9)
	{
		VLULxPcLMj1 = string_9 ?? string.Empty;
		AutoBackupService.Settings.CustomBackupFolder = VLULxPcLMj1;
		R40L9pdF2Gg();
		btOL9zbcXIe();
	}

	public void Dispose()
	{
		DispatcherTimer val = y33Lx9UqqZ7;
		if (val != null)
		{
			val.Stop();
		}
	}

	protected void Oe2Lxi97qiA([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private void J1uLxewZAsA(object? sender, EventArgs e)
	{
		k2PL9tsAOSE();
	}

	internal static bool hXerN3wfJmxRPVQcWebL()
	{
		return rgnbU5wfR0gqNbwX51os == null;
	}
}
