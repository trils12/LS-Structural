using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Autodesk.Revit.UI;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

public sealed class RC2DLibraryViewModel : INotifyPropertyChanged, IDisposable
{
	private sealed class FO83sAPbw4bX5n2ZjlbE : ICommand
	{
		private readonly Action YmlPbQjTZF7;

		private readonly Func<bool> fqyPb6B74hF;

		internal static object eWvZ2B0PRFEirfSJs3aQ;

		public event EventHandler? CanExecuteChanged
		{
			add
			{
				CommandManager.RequerySuggested += value;
			}
			remove
			{
				CommandManager.RequerySuggested -= value;
			}
		}

		public FO83sAPbw4bX5n2ZjlbE(Action action_1, Func<bool> func_1)
		{
			YmlPbQjTZF7 = action_1;
			fqyPb6B74hF = func_1;
		}

		public bool CanExecute(object? parameter)
		{
			return fqyPb6B74hF();
		}

		public void Execute(object? parameter)
		{
			YmlPbQjTZF7();
		}

		internal static bool TxMQZd0PJj5Loqs2lyot()
		{
			return eWvZ2B0PRFEirfSJs3aQ == null;
		}
	}

	private readonly RC2DLibraryHandler cA4L0Kqn5Tp;

	private readonly ExternalEvent cGcL0E9hKB5;

	private readonly Dispatcher YEML04tUJhR = Dispatcher.CurrentDispatcher;

	private bool VwcL0oLpmls;

	private bool xuXL0kMuOKT;

	private RC2DPackage? DqhL0ABW1W4;

	private string tldL0Fs5FXD = "";

	private string LH9L0YBdMsF;

	private string m2sL0dmT4Oy = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "HtStructural", "RC2D");

	private string BTWL0pIiMP8 = "Chọn gói thư viện, sau đó chọn từng Family con để xem và xuất RFA riêng.";

	private string oRCL0tc6Cal = "Hỗ trợ Family riêng: tiết diện chữ nhật, thanh đơn, hàng thép, đai chữ nhật, đai phụ. Tổ hợp mặt cắt là bước sau.";

	private ImageSource? WxqL0zn7f3k;

	private RC2DComponentInfo? i6gL2VgFSpd;

	[CompilerGenerated]
	private bool YW3L2nA3xig;

	[CompilerGenerated]
	private readonly ObservableCollection<RC2DComponentInfo> fCpL2slwKhr = new ObservableCollection<RC2DComponentInfo>();

	[CompilerGenerated]
	private readonly ICommand CrQL2H6yDgt;

	[CompilerGenerated]
	private readonly ICommand ephL2UIwKOB;

	[CompilerGenerated]
	private readonly ICommand X6pL2LiRk2l;

	[CompilerGenerated]
	private readonly ICommand vHvL2CcE1Lt;

	[CompilerGenerated]
	private readonly ICommand LZWL2iqdh0g;

	[CompilerGenerated]
	private readonly ICommand pONL2ekulvJ;

	internal static object cegu9ww8p9FLWjFPUiRX;

	public string PackagePath
	{
		get
		{
			return tldL0Fs5FXD;
		}
		set
		{
			tldL0Fs5FXD = value;
			DqhL0ABW1W4 = null;
			Components.Clear();
			SelectedComponent = null;
			rtOL0INUSmJ("PackagePath");
		}
	}

	public RC2DComponentInfo? SelectedComponent
	{
		get
		{
			return i6gL2VgFSpd;
		}
		set
		{
			i6gL2VgFSpd = value;
			rtOL0INUSmJ("SelectedComponent");
			rtOL0INUSmJ("PreviewTitle");
			Preview = ((DqhL0ABW1W4 != null && value != null && value.Standalone) ? RC2DPreviewRenderer.IExL29Jjq5I(value.Code, RC2DParameterValidator.FvuLIqwRTiO(DqhL0ABW1W4.BeamProfile)) : null);
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public string PreviewTitle
	{
		get
		{
			if (SelectedComponent != null)
			{
				return SelectedComponent.FamilyName + ".rfa";
			}
			return "Chọn Family con";
		}
	}

	public string TemplatePath
	{
		get
		{
			return LH9L0YBdMsF;
		}
		set
		{
			LH9L0YBdMsF = value;
			rtOL0INUSmJ("TemplatePath");
		}
	}

	public string OutputPath
	{
		get
		{
			return m2sL0dmT4Oy;
		}
		set
		{
			m2sL0dmT4Oy = value;
			rtOL0INUSmJ("OutputPath");
		}
	}

	public string Summary
	{
		get
		{
			return BTWL0pIiMP8;
		}
		private set
		{
			BTWL0pIiMP8 = value;
			rtOL0INUSmJ("Summary");
		}
	}

	public string Log
	{
		get
		{
			return oRCL0tc6Cal;
		}
		private set
		{
			oRCL0tc6Cal = value;
			rtOL0INUSmJ("Log");
		}
	}

	public ImageSource? Preview
	{
		get
		{
			return WxqL0zn7f3k;
		}
		private set
		{
			WxqL0zn7f3k = value;
			rtOL0INUSmJ("Preview");
		}
	}

	public bool LoadIntoProject
	{
		[CompilerGenerated]
		get
		{
			return YW3L2nA3xig;
		}
		[CompilerGenerated]
		set
		{
			YW3L2nA3xig = value;
		}
	}

	public bool Busy
	{
		get
		{
			return xuXL0kMuOKT;
		}
		private set
		{
			xuXL0kMuOKT = value;
			rtOL0INUSmJ("Busy");
			rtOL0INUSmJ("CanEdit");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public bool CanEdit => !Busy;

	public ObservableCollection<RC2DComponentInfo> Components
	{
		[CompilerGenerated]
		get
		{
			return fCpL2slwKhr;
		}
	}

	public ICommand BrowsePackageCommand
	{
		[CompilerGenerated]
		get
		{
			return CrQL2H6yDgt;
		}
	}

	public ICommand BrowseTemplateCommand
	{
		[CompilerGenerated]
		get
		{
			return ephL2UIwKOB;
		}
	}

	public ICommand BrowseOutputCommand
	{
		[CompilerGenerated]
		get
		{
			return X6pL2LiRk2l;
		}
	}

	public ICommand InspectCommand
	{
		[CompilerGenerated]
		get
		{
			return vHvL2CcE1Lt;
		}
	}

	public ICommand GenerateCommand
	{
		[CompilerGenerated]
		get
		{
			return LZWL2iqdh0g;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return pONL2ekulvJ;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public RC2DLibraryViewModel(RC2DLibraryHandler rC2DLibraryHandler_1, ExternalEvent externalEvent_1, string string_5)
	{
		cA4L0Kqn5Tp = rC2DLibraryHandler_1;
		cGcL0E9hKB5 = externalEvent_1;
		LH9L0YBdMsF = string_5;
		CrQL2H6yDgt = new FO83sAPbw4bX5n2ZjlbE(() =>
		{
			Browse("Gói thư viện ZIP|*.zip", (string packagePath) =>
			{
				PackagePath = packagePath;
			});
		}, () => CanEdit);
		ephL2UIwKOB = new FO83sAPbw4bX5n2ZjlbE(() =>
		{
			Browse("Family Template|*.rft", (string templatePath) =>
			{
				TemplatePath = templatePath;
			});
		}, () => CanEdit);
		X6pL2LiRk2l = new FO83sAPbw4bX5n2ZjlbE(() =>
		{
			using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
			{
				Description = "Chọn thư mục xuất Family",
				SelectedPath = OutputPath
			};
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				OutputPath = folderBrowserDialog.SelectedPath;
			}
		}, () => CanEdit);
		vHvL2CcE1Lt = new FO83sAPbw4bX5n2ZjlbE(OUAL02o2xWg, () => CanEdit);
		LZWL2iqdh0g = new FO83sAPbw4bX5n2ZjlbE(Generate, () => CanEdit && DqhL0ABW1W4 != null && (SelectedComponent?.Standalone ?? false));
		pONL2ekulvJ = new FO83sAPbw4bX5n2ZjlbE(Cancel, () => Busy);
		cA4L0Kqn5Tp.Updated = (bool bool_3, string log) =>
		{
			YEML04tUJhR.BeginInvoke((Delegate)(Action)(() =>
			{
				if (!VwcL0oLpmls)
				{
					Log = log;
					if (!bool_3)
					{
						cYtL0faUvqS();
					}
					else
					{
						Busy = false;
					}
				}
			}), (DispatcherPriority)4, Array.Empty<object>());
		};
	}

	private static void Browse(string filter, Action<string> apply)
	{
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
		{
			Filter = filter,
			CheckFileExists = true
		};
		if (openFileDialog.ShowDialog() == true)
		{
			apply(openFileDialog.FileName);
		}
	}

	private void OUAL02o2xWg()
	{
		try
		{
			DqhL0ABW1W4 = RC2DPackageReader.agKL2P3pB6E(PackagePath);
			Components.Clear();
			foreach (RC2DComponentInfo component in DqhL0ABW1W4.Components)
			{
				Components.Add(component);
			}
			RC2DParameterValidator.FvuLIqwRTiO(DqhL0ABW1W4.BeamProfile);
			SelectedComponent = DqhL0ABW1W4.Components.FirstOrDefault((RC2DComponentInfo c) => c.Standalone);
			Summary = DqhL0ABW1W4.Components.Count + " component / " + DqhL0ABW1W4.Parameters.Count + " tham số. Có " + Enumerable.Count(DqhL0ABW1W4.Components, (RC2DComponentInfo c) => c.Standalone) + " Family con để tạo riêng.";
			Log = "Chọn một dòng rồi bấm Tạo Family. Mỗi loại xuất RFA riêng; BAR_ROW tạo thêm BAR_SINGLE làm thành phần lồng." + Environment.NewLine + string.Join(Environment.NewLine, DqhL0ABW1W4.Warnings) + Environment.NewLine + "Cover đo tới mặt ngoài đai; bán kính mặc định 3d, móc 10d; khoảng hở max(25 mm, d). Đây là mặc định dựng hình, cần đối chiếu hồ sơ thiết kế.";
			CommandManager.InvalidateRequerySuggested();
		}
		catch (Exception ex)
		{
			DqhL0ABW1W4 = null;
			Components.Clear();
			SelectedComponent = null;
			Summary = "Gói chưa hợp lệ.";
			Log = ex.Message;
		}
	}

	private void Generate()
	{
		cA4L0Kqn5Tp.Reset();
		cA4L0Kqn5Tp.Package = DqhL0ABW1W4;
		cA4L0Kqn5Tp.TemplatePath = TemplatePath;
		cA4L0Kqn5Tp.OutputPath = OutputPath;
		cA4L0Kqn5Tp.LoadIntoProject = LoadIntoProject;
		cA4L0Kqn5Tp.ComponentCode = SelectedComponent.Code;
		Busy = true;
		Log = "Đang gửi yêu cầu tới Revit...";
		cYtL0faUvqS();
	}

	private void cYtL0faUvqS()
	{
		try
		{
			ExternalEventRequest externalEventRequest = cGcL0E9hKB5.Raise();
			if (externalEventRequest != ExternalEventRequest.Accepted)
			{
				Busy = false;
				Log = Log + Environment.NewLine + "Revit chưa nhận yêu cầu: " + externalEventRequest;
			}
		}
		catch (Exception ex)
		{
			Busy = false;
			Log = Log + Environment.NewLine + ex.Message;
		}
	}

	public void Cancel()
	{
		cA4L0Kqn5Tp.CancelRequested = true;
		Log = Log + Environment.NewLine + "Đã yêu cầu hủy ở ranh giới Family tiếp theo.";
	}

	public void Dispose()
	{
		VwcL0oLpmls = true;
		cA4L0Kqn5Tp.Updated = null;
		cGcL0E9hKB5.Dispose();
	}

	private void rtOL0INUSmJ([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	[CompilerGenerated]
	private void dNCL0yCUd6X()
	{
		Browse("Gói thư viện ZIP|*.zip", (string string_5) =>
		{
			PackagePath = string_5;
		});
	}

	[CompilerGenerated]
	private void cdWL0S7GkxL(string string_5)
	{
		PackagePath = string_5;
	}

	[CompilerGenerated]
	private bool VgQL0WPQ2L6()
	{
		return CanEdit;
	}

	[CompilerGenerated]
	private void pRoL08HQl4Y()
	{
		Browse("Family Template|*.rft", (string string_5) =>
		{
			TemplatePath = string_5;
		});
	}

	[CompilerGenerated]
	private void uCyL05J074u(string string_5)
	{
		TemplatePath = string_5;
	}

	[CompilerGenerated]
	private bool BDPL0u9wUSZ()
	{
		return CanEdit;
	}

	[CompilerGenerated]
	private void sd8L01ncYk1()
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
		{
			Description = "Chọn thư mục xuất Family",
			SelectedPath = OutputPath
		};
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			OutputPath = folderBrowserDialog.SelectedPath;
		}
	}

	[CompilerGenerated]
	private bool zyyL07ILdNU()
	{
		return CanEdit;
	}

	[CompilerGenerated]
	private bool kCUL0O4FZkW()
	{
		return CanEdit;
	}

	[CompilerGenerated]
	private bool bQgL0qsMsVw()
	{
		if (!CanEdit || DqhL0ABW1W4 == null)
		{
			return false;
		}
		return SelectedComponent?.Standalone ?? false;
	}

	[CompilerGenerated]
	private bool t7jL0gvYMlU()
	{
		return Busy;
	}

	[CompilerGenerated]
	private void WiKL0axtcVu(bool bool_3, string string_5)
	{
		YEML04tUJhR.BeginInvoke((Delegate)(Action)(() =>
		{
			if (!VwcL0oLpmls)
			{
				Log = string_5;
				if (!bool_3)
				{
					cYtL0faUvqS();
				}
				else
				{
					Busy = false;
				}
			}
		}), (DispatcherPriority)4, Array.Empty<object>());
	}

	internal static bool XofsPgw8tq2sw8knLMYW()
	{
		return cegu9ww8p9FLWjFPUiRX == null;
	}
}
