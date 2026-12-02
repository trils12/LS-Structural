using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using HtStructural.Addin.Features.ViewSheet.Sheet.MergeAutoCAD.Core;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.MergeAutoCAD.UI;

public class MergerViewModel : INotifyPropertyChanged
{
	private string _sourceFolder = "";

	private string _outputPath = "";

	private bool _prefixWithIndex = true;

	private bool _openFolderWhenDone = true;

	private bool _deleteTempFolderWhenDone = true;

	private int _mergeMode;

	private int _columnsPerRow = 5;

	private double _gapX = 100.0;

	private double _gapY = 100.0;

	private bool? _allSelected = true;

	private string _fileCountText = "";

	private bool _isRunning;

	private double _progressValue;

	private string _progressText = "";

	private string _currentTask = "";

	private string _logText = "";

	private string _statusText = "";

	private object _statusColor = Brushes.Transparent;

	private bool _canRun;

	private DwgFileItem _selectedFile;

	private CancellationTokenSource _cts;

	private readonly Dispatcher _uiDispatcher;

	private static object MqerRew0W7aWJKPLWRpU;

	private static string PluginDllPath => Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? AppDomain.CurrentDomain.BaseDirectory, "HtStructural.Acad.dll");

	public ObservableCollection<DwgFileItem> DwgFiles { get; } = new ObservableCollection<DwgFileItem>();

	public string SourceFolder
	{
		get
		{
			return _sourceFolder;
		}
		set
		{
			_sourceFolder = value;
			OnProp("SourceFolder");
			RefreshCanRun();
		}
	}

	public string OutputPath
	{
		get
		{
			return _outputPath;
		}
		set
		{
			_outputPath = value;
			OnProp("OutputPath");
			RefreshCanRun();
		}
	}

	public bool PrefixWithIndex
	{
		get
		{
			return _prefixWithIndex;
		}
		set
		{
			_prefixWithIndex = value;
			OnProp("PrefixWithIndex");
		}
	}

	public bool OpenFolderWhenDone
	{
		get
		{
			return _openFolderWhenDone;
		}
		set
		{
			_openFolderWhenDone = value;
			OnProp("OpenFolderWhenDone");
		}
	}

	public bool DeleteTempFolderWhenDone
	{
		get
		{
			return _deleteTempFolderWhenDone;
		}
		set
		{
			_deleteTempFolderWhenDone = value;
			OnProp("DeleteTempFolderWhenDone");
		}
	}

	public int MergeMode
	{
		get
		{
			return _mergeMode;
		}
		set
		{
			if (_mergeMode != value)
			{
				_mergeMode = value;
				OnProp("MergeMode");
				OnProp("IsModelSpaceMode");
				OnProp("IsSingleLayoutMode");
				OnProp("IsMultiTabsMode");
				OnProp("IsGridParametersEnabled");
			}
		}
	}

	public bool IsModelSpaceMode
	{
		get
		{
			return _mergeMode == 0;
		}
		set
		{
			if (value)
			{
				MergeMode = 0;
			}
		}
	}

	public bool IsSingleLayoutMode
	{
		get
		{
			return _mergeMode == 1;
		}
		set
		{
			if (value)
			{
				MergeMode = 1;
			}
		}
	}

	public bool IsMultiTabsMode
	{
		get
		{
			return _mergeMode == 2;
		}
		set
		{
			if (value)
			{
				MergeMode = 2;
			}
		}
	}

	public bool IsGridParametersEnabled
	{
		get
		{
			if (!IsModelSpaceMode)
			{
				return IsSingleLayoutMode;
			}
			return true;
		}
	}

	public int ColumnsPerRow
	{
		get
		{
			return _columnsPerRow;
		}
		set
		{
			_columnsPerRow = ((value <= 0) ? 1 : value);
			OnProp("ColumnsPerRow");
		}
	}

	public double GapX
	{
		get
		{
			return _gapX;
		}
		set
		{
			_gapX = ((value < 0.0) ? 0.0 : value);
			OnProp("GapX");
		}
	}

	public double GapY
	{
		get
		{
			return _gapY;
		}
		set
		{
			_gapY = ((value < 0.0) ? 0.0 : value);
			OnProp("GapY");
		}
	}

	public bool? AllSelected
	{
		get
		{
			return _allSelected;
		}
		set
		{
			_allSelected = value;
			OnProp("AllSelected");
			if (value.HasValue)
			{
				foreach (DwgFileItem dwgFile in DwgFiles)
				{
					dwgFile.IsSelected = value.Value;
				}
			}
			RefreshFileCount();
		}
	}

	public string FileCountText
	{
		get
		{
			return _fileCountText;
		}
		private set
		{
			_fileCountText = value;
			OnProp("FileCountText");
		}
	}

	public bool IsRunning
	{
		get
		{
			return _isRunning;
		}
		private set
		{
			_isRunning = value;
			OnProp("IsRunning");
			RefreshCanRun();
		}
	}

	public double ProgressValue
	{
		get
		{
			return _progressValue;
		}
		private set
		{
			_progressValue = value;
			OnProp("ProgressValue");
		}
	}

	public string ProgressText
	{
		get
		{
			return _progressText;
		}
		private set
		{
			_progressText = value;
			OnProp("ProgressText");
		}
	}

	public string CurrentTask
	{
		get
		{
			return _currentTask;
		}
		private set
		{
			_currentTask = value;
			OnProp("CurrentTask");
		}
	}

	public string LogText
	{
		get
		{
			return _logText;
		}
		private set
		{
			_logText = value;
			OnProp("LogText");
			OnProp("HasLog");
		}
	}

	public bool HasLog => !string.IsNullOrEmpty(_logText);

	public string StatusText
	{
		get
		{
			return _statusText;
		}
		private set
		{
			_statusText = value;
			OnProp("StatusText");
		}
	}

	public Brush StatusColor
	{
		get
		{
			return (Brush)_statusColor;
		}
		private set
		{
			_statusColor = value;
			OnProp("StatusColor");
		}
	}

	public bool CanRun
	{
		get
		{
			return _canRun;
		}
		private set
		{
			_canRun = value;
			OnProp("CanRun");
		}
	}

	public DwgFileItem SelectedFile
	{
		get
		{
			return _selectedFile;
		}
		set
		{
			_selectedFile = value;
			OnProp("SelectedFile");
		}
	}

	public ICommand BrowseFolderCommand { get; }

	public ICommand BrowseOutputCommand { get; }

	public ICommand RunCommand { get; }

	public ICommand CancelCommand { get; }

	public ICommand MoveUpCommand { get; }

	public ICommand MoveDownCommand { get; }

	public ICommand SortCommand { get; }

	public event PropertyChangedEventHandler PropertyChanged;

	private void RefreshCanRun()
	{
		CanRun = !IsRunning && !string.IsNullOrWhiteSpace(SourceFolder) && !string.IsNullOrWhiteSpace(OutputPath) && DwgFiles.Any((DwgFileItem f) => f.IsSelected);
	}

	public MergerViewModel()
	{
		_uiDispatcher = Dispatcher.CurrentDispatcher;
		BrowseFolderCommand = new MergerRelayCommand((object _) =>
		{
			BrowseFolder();
		});
		BrowseOutputCommand = new MergerRelayCommand((object _) =>
		{
			BrowseOutput();
		});
		RunCommand = new MergerRelayCommand(async (object _) =>
		{
			await RunMergeAsync();
		}, (object _) => CanRun);
		CancelCommand = new MergerRelayCommand((object _) =>
		{
			Cancel();
		}, (object _) => IsRunning);
		MoveUpCommand = new MergerRelayCommand((object _) =>
		{
			MoveSelected(-1);
		}, (object _) => SelectedFile != null && !IsRunning);
		MoveDownCommand = new MergerRelayCommand((object _) =>
		{
			MoveSelected(1);
		}, (object _) => SelectedFile != null && !IsRunning);
		SortCommand = new MergerRelayCommand((object _) =>
		{
			SortByName();
		}, (object _) => !IsRunning);
		DwgFiles.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			foreach (DwgFileItem dwgFile in DwgFiles)
			{
				dwgFile.PropertyChanged -= OnItemPropChanged;
			}
			foreach (DwgFileItem dwgFile2 in DwgFiles)
			{
				dwgFile2.PropertyChanged += OnItemPropChanged;
			}
			RefreshIndices();
			RefreshFileCount();
			RefreshCanRun();
		};
		MergeUIConfig mergeUIConfig = MergeUIConfig.Load();
		_sourceFolder = mergeUIConfig.SourceFolder;
		_outputPath = mergeUIConfig.OutputPath;
		_prefixWithIndex = mergeUIConfig.PrefixWithIndex;
		_openFolderWhenDone = mergeUIConfig.OpenFolderWhenDone;
		_deleteTempFolderWhenDone = mergeUIConfig.DeleteTempFolderWhenDone;
		_mergeMode = mergeUIConfig.MergeMode;
		_columnsPerRow = ((mergeUIConfig.ColumnsPerRow <= 0) ? 5 : mergeUIConfig.ColumnsPerRow);
		_gapX = ((mergeUIConfig.GapX < 0.0) ? 100.0 : mergeUIConfig.GapX);
		_gapY = ((mergeUIConfig.GapY < 0.0) ? 100.0 : mergeUIConfig.GapY);
		if (!string.IsNullOrEmpty(_sourceFolder) && Directory.Exists(_sourceFolder))
		{
			LoadFolder(_sourceFolder);
		}
	}

	private void OnItemPropChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			RefreshFileCount();
			RefreshAllSelectedState();
			RefreshCanRun();
		}
	}

	private void BrowseFolder()
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
		{
			Description = "Chọn thư mục chứa các file DWG",
			ShowNewFolderButton = false
		};
		if (!string.IsNullOrEmpty(SourceFolder) && Directory.Exists(SourceFolder))
		{
			folderBrowserDialog.SelectedPath = SourceFolder;
		}
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			LoadFolder(folderBrowserDialog.SelectedPath);
		}
	}

	private void LoadFolder(string folderPath)
	{
		SourceFolder = folderPath;
		DwgFiles.Clear();
		if (!Directory.Exists(folderPath))
		{
			return;
		}
		List<string> list = Directory.GetFiles(folderPath, "*.dwg", SearchOption.TopDirectoryOnly).OrderBy((string f) => f, StringComparer.OrdinalIgnoreCase).ToList();
		int num = 1;
		foreach (string item in list)
		{
			DwgFiles.Add(DwgFileItem.FromPath(item, num++));
		}
		if (string.IsNullOrWhiteSpace(OutputPath) && list.Count > 0)
		{
			OutputPath = Path.Combine(folderPath, Path.GetFileName(folderPath) + "_Merged.dwg");
		}
		SetStatus($"Đã tải {list.Count} file DWG", "#8888AA");
	}

	private void BrowseOutput()
	{
		Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
		{
			Title = "Chọn file DWG kết quả",
			Filter = "AutoCAD DWG (*.dwg)|*.dwg",
			DefaultExt = ".dwg",
			OverwritePrompt = true
		};
		if (!string.IsNullOrEmpty(OutputPath))
		{
			saveFileDialog.InitialDirectory = Path.GetDirectoryName(OutputPath);
			saveFileDialog.FileName = Path.GetFileName(OutputPath);
		}
		else if (!string.IsNullOrEmpty(SourceFolder))
		{
			saveFileDialog.InitialDirectory = SourceFolder;
		}
		if (saveFileDialog.ShowDialog() == true)
		{
			OutputPath = saveFileDialog.FileName;
		}
	}

	private async Task RunMergeAsync()
	{
		if (!File.Exists(PluginDllPath))
		{
			SetStatus("Không tìm thấy plugin DLL:\n" + PluginDllPath, "#EF5350");
			return;
		}
		List<string> list = (from f in DwgFiles
			where f.IsSelected
			select f.FilePath).ToList();
		if (list.Count == 0)
		{
			SetStatus("Chưa chọn file nào!", "#EF5350");
			return;
		}
		MergeConfig mergeConfig_ = new MergeConfig
		{
			SourceFiles = list,
			OutputPath = OutputPath,
			PrefixWithIndex = PrefixWithIndex,
			MergeMode = MergeMode,
			ColumnsPerRow = ColumnsPerRow,
			GapX = GapX,
			GapY = GapY
		};
		MergeUIConfig mergeUIConfig = new MergeUIConfig();
		mergeUIConfig.SourceFolder = SourceFolder;
		mergeUIConfig.OutputPath = OutputPath;
		mergeUIConfig.PrefixWithIndex = PrefixWithIndex;
		mergeUIConfig.OpenFolderWhenDone = OpenFolderWhenDone;
		mergeUIConfig.DeleteTempFolderWhenDone = DeleteTempFolderWhenDone;
		mergeUIConfig.MergeMode = MergeMode;
		mergeUIConfig.ColumnsPerRow = ColumnsPerRow;
		mergeUIConfig.GapX = GapX;
		mergeUIConfig.GapY = GapY;
		mergeUIConfig.Save();
		IsRunning = true;
		LogText = "";
		ProgressValue = 0.0;
		ProgressText = $"0/{list.Count}";
		CurrentTask = "Đang khởi động accoreconsole…";
		SetStatus("Đang xử lý…", "#4FC3F7");
		_cts = new CancellationTokenSource();
		AutoCadMergeRunner autoCadMergeRunner2 = new AutoCadMergeRunner(PluginDllPath);
		autoCadMergeRunner2.OnLogLine = (string line) =>
		{
			_uiDispatcher.InvokeAsync((Action)(() =>
			{
				AppendLog(line);
			}));
		};
		autoCadMergeRunner2.OnProgress = (int cur, int tot, string fn) =>
		{
			_uiDispatcher.InvokeAsync((Action)(() =>
			{
				ProgressValue = ((tot <= 0) ? 0.0 : ((double)cur / (double)tot * 100.0));
				ProgressText = $"{cur}/{tot}";
				CurrentTask = fn;
			}));
		};
		autoCadMergeRunner2.OnCompleted = (bool ok, string msg) =>
		{
			_uiDispatcher.InvokeAsync((Action)(() =>
			{
				if (!ok)
				{
					SetStatus("✘  " + msg, "#EF5350");
				}
				else
				{
					SetStatus("✔  " + msg, "#66BB6A");
				}
			}));
		};
		try
		{
			var (flag, text) = await autoCadMergeRunner2.y6jLi800Rkv(mergeConfig_, _cts.Token);
			if (!flag)
			{
				SetStatus("✘  " + text, "#EF5350");
				return;
			}
			ProgressValue = 100.0;
			SetStatus("✔  Hoàn tất — " + Path.GetFileName(OutputPath), "#66BB6A");
			AppendLog("[OK] File đã lưu: " + OutputPath);
			if (OpenFolderWhenDone && File.Exists(OutputPath))
			{
				try
				{
					Process.Start("explorer.exe", "/select,\"" + OutputPath + "\"");
				}
				catch
				{
				}
			}
			if (!DeleteTempFolderWhenDone)
			{
				return;
			}
			string flatFolder = MergeConfig.FlatFolder;
			Task.Run(async () =>
			{
				for (int i = 0; i < 10; i++)
				{
					if (!Directory.Exists(flatFolder))
					{
						break;
					}
					try
					{
						Directory.Delete(flatFolder, recursive: true);
						break;
					}
					catch
					{
						await Task.Delay(1000);
					}
				}
			});
		}
		catch (OperationCanceledException)
		{
			SetStatus("Đã hủy.", "#8888AA");
			AppendLog("[CANCEL] Quá trình bị hủy bởi người dùng.");
		}
		catch (Exception ex2)
		{
			SetStatus("✘  Lỗi: " + ex2.Message, "#EF5350");
			AppendLog($"[EXCEPTION] {ex2}");
		}
		finally
		{
			IsRunning = false;
			_cts?.Dispose();
			_cts = null;
		}
	}

	private void Cancel()
	{
		_cts?.Cancel();
		CurrentTask = "Đang hủy…";
	}

	private void MoveSelected(int delta)
	{
		if (SelectedFile != null)
		{
			int num = DwgFiles.IndexOf(SelectedFile);
			int num2 = num + delta;
			if (num2 >= 0 && num2 < DwgFiles.Count)
			{
				DwgFiles.Move(num, num2);
				SelectedFile = DwgFiles[num2];
				RefreshIndices();
			}
		}
	}

	private void SortByName()
	{
		List<DwgFileItem> list = DwgFiles.OrderBy((DwgFileItem f) => f.DisplayName, StringComparer.OrdinalIgnoreCase).ToList();
		DwgFiles.Clear();
		int num = 1;
		foreach (DwgFileItem item in list)
		{
			item.Index = num++;
			DwgFiles.Add(item);
		}
	}

	private void RefreshIndices()
	{
		for (int i = 0; i < DwgFiles.Count; i++)
		{
			DwgFiles[i].Index = i + 1;
		}
	}

	private void RefreshFileCount()
	{
		int count = DwgFiles.Count;
		int value = Enumerable.Count(DwgFiles, (DwgFileItem f) => f.IsSelected);
		FileCountText = $"{value}/{count} file";
	}

	private void RefreshAllSelectedState()
	{
		int num = Enumerable.Count(DwgFiles, (DwgFileItem f) => f.IsSelected);
		if (num == 0)
		{
			_allSelected = false;
		}
		else if (num != DwgFiles.Count)
		{
			_allSelected = null;
		}
		else
		{
			_allSelected = true;
		}
		OnProp("AllSelected");
	}

	private void AppendLog(string line)
	{
		LogText = LogText + ((LogText.Length <= 0) ? "" : "\n") + line;
	}

	private void SetStatus(string text, string colorHex)
	{
		StatusText = text;
		StatusColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorHex));
	}

	private void OnProp([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	internal static bool nAqYBFw08IPlRe0f3acw()
	{
		return MqerRew0W7aWJKPLWRpU == null;
	}
}
