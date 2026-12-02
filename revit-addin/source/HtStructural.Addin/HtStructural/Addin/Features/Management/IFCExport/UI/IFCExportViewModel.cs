using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using Microsoft.Win32;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Management.IFCExport.UI;

public sealed class IFCExportViewModel : ObservableObject, IDisposable
{
	private readonly IFCExportHandler bxYLQr10SV1;

	private IfcInspectionSnapshot uDULQXOGZp6;

	private bool GqaLQ0FLREJ;

	private bool QFfLQ2ecWXb;

	[CompilerGenerated]
	private bool LN3LQf3NjrO;

	private string dcsLQIkrNq3 = "";

	[CompilerGenerated]
	private readonly ICommand IZnLQyRdgs6;

	private string be1LQSY4kL5 = "Đang chuẩn bị quét model…";

	private IfcLinkItem VYmLQWGIBUt;

	private string bt8LQ8rR54v = "";

	private string J2JLQ583FnP = "Chưa xuất IFC.";

	private IfcExportResult suNLQu4qKvD;

	[CompilerGenerated]
	private string T5XLQ19FhIl = "IFC4RV";

	private string VeALQ7t85m8 = "Shared";

	[CompilerGenerated]
	private string jsrLQOeQqQH = "ExportSameProject";

	[CompilerGenerated]
	private string BQ9LQqPtJl0 = "";

	[CompilerGenerated]
	private string Ra9LQg4xQP2 = "";

	[CompilerGenerated]
	private bool dqELQaDdwc3 = true;

	[CompilerGenerated]
	private string csYLQKJZArV = "Low";

	[CompilerGenerated]
	private bool RZXLQEl4PHh = true;

	private double NMgLQ4b9DtZ = 10.0;

	private double sskLQo1nYgN = 0.01;

	private bool tp1LQkhBhGb;

	[CompilerGenerated]
	private readonly List<IfcOption> aBBLQAcjMGi = new List<IfcOption>
	{
		new IfcOption
		{
			Value = "IFC4RV",
			Label = "IFC4 Reference View"
		},
		new IfcOption
		{
			Value = "IFC4",
			Label = "IFC4"
		},
		new IfcOption
		{
			Value = "IFC2x3CV2",
			Label = "IFC2x3 Coordination View 2.0"
		}
	};

	[CompilerGenerated]
	private readonly List<IfcOption> Sg9LQFY6n3P = new List<IfcOption>
	{
		new IfcOption
		{
			Value = "ExtraLow",
			Label = "Rất thấp (Extra Low) — Siêu nhẹ"
		},
		new IfcOption
		{
			Value = "Low",
			Label = "Thấp (Low) — Tối ưu phối hợp (Khuyên dùng)"
		},
		new IfcOption
		{
			Value = "Medium",
			Label = "Trung bình (Medium) — Mặc định Revit"
		},
		new IfcOption
		{
			Value = "High",
			Label = "Cao (High) — Đầy đủ chi tiết"
		}
	};

	[CompilerGenerated]
	private readonly List<IfcOption> MVBLQYsMfQd = new List<IfcOption>
	{
		new IfcOption
		{
			Value = "Shared",
			Label = "Shared Coordinates"
		},
		new IfcOption
		{
			Value = "Site",
			Label = "Survey Point"
		},
		new IfcOption
		{
			Value = "Project",
			Label = "Project Base Point"
		},
		new IfcOption
		{
			Value = "Internal",
			Label = "Internal Origin"
		}
	};

	[CompilerGenerated]
	private readonly List<IfcOption> TIELQder3LW = new List<IfcOption>
	{
		new IfcOption
		{
			Value = "ExportSameProject",
			Label = "Cùng IFCProject"
		},
		new IfcOption
		{
			Value = "ExportSameSite",
			Label = "Cùng IFCSite"
		}
	};

	[CompilerGenerated]
	private readonly ObservableCollection<IfcLinkItem> jtrLQpvCuhl = new ObservableCollection<IfcLinkItem>();

	[CompilerGenerated]
	private readonly ICollectionView Y13LQtYR7pa;

	private string o9NLQzURtSe = "";

	[CompilerGenerated]
	private readonly ObservableCollection<IfcInspectionIssue> to6L6Vf6uKC = new ObservableCollection<IfcInspectionIssue>();

	[CompilerGenerated]
	private readonly ICommand NJEL6nYO5kP;

	[CompilerGenerated]
	private readonly ICommand ASUL6sjkE07;

	[CompilerGenerated]
	private readonly ICommand nqCL6HDY6TK;

	[CompilerGenerated]
	private readonly ICommand SE3L6UEQ5jV;

	[CompilerGenerated]
	private readonly ICommand BPSL6Lh40IV;

	[CompilerGenerated]
	private readonly ICommand sCEL6CyKghq;

	[CompilerGenerated]
	private readonly ICommand sGsL6iEHV1T;

	[CompilerGenerated]
	private readonly ICommand sebL6enKWfU;

	internal static object RNnkPywWOaPY6I9BPFDO;

	public bool RunQualityControl
	{
		[CompilerGenerated]
		get
		{
			return LN3LQf3NjrO;
		}
		[CompilerGenerated]
		set
		{
			LN3LQf3NjrO = value;
		}
	}

	public string QcPythonPath
	{
		get
		{
			return dcsLQIkrNq3;
		}
		set
		{
			dcsLQIkrNq3 = value;
			OnPropertyChanged("QcPythonPath");
		}
	}

	public ICommand BrowsePythonCommand
	{
		[CompilerGenerated]
		get
		{
			return IZnLQyRdgs6;
		}
	}

	public string Schema
	{
		[CompilerGenerated]
		get
		{
			return T5XLQ19FhIl;
		}
		[CompilerGenerated]
		set
		{
			T5XLQ19FhIl = value;
		}
	}

	public string CoordinateBase
	{
		get
		{
			return VeALQ7t85m8;
		}
		set
		{
			VeALQ7t85m8 = value;
			OnPropertyChanged("CoordinateBase");
		}
	}

	public string LinkMode
	{
		[CompilerGenerated]
		get
		{
			return jsrLQOeQqQH;
		}
		[CompilerGenerated]
		set
		{
			jsrLQOeQqQH = value;
		}
	}

	public string CrsName
	{
		[CompilerGenerated]
		get
		{
			return BQ9LQqPtJl0;
		}
		[CompilerGenerated]
		set
		{
			BQ9LQqPtJl0 = value;
		}
	}

	public string EpsgCode
	{
		[CompilerGenerated]
		get
		{
			return Ra9LQg4xQP2;
		}
		[CompilerGenerated]
		set
		{
			Ra9LQg4xQP2 = value;
		}
	}

	public bool ExportBaseQuantities
	{
		[CompilerGenerated]
		get
		{
			return dqELQaDdwc3;
		}
		[CompilerGenerated]
		set
		{
			dqELQaDdwc3 = value;
		}
	}

	public string LevelOfDetail
	{
		[CompilerGenerated]
		get
		{
			return csYLQKJZArV;
		}
		[CompilerGenerated]
		set
		{
			csYLQKJZArV = value;
		}
	}

	public bool ExportIFCCommonPropertySets
	{
		[CompilerGenerated]
		get
		{
			return RZXLQEl4PHh;
		}
		[CompilerGenerated]
		set
		{
			RZXLQEl4PHh = value;
		}
	}

	public double PositionToleranceMm
	{
		get
		{
			return NMgLQ4b9DtZ;
		}
		set
		{
			NMgLQ4b9DtZ = value;
			OnPropertyChanged("PositionToleranceMm");
		}
	}

	public double AngleToleranceDeg
	{
		get
		{
			return sskLQo1nYgN;
		}
		set
		{
			sskLQo1nYgN = value;
			OnPropertyChanged("AngleToleranceDeg");
		}
	}

	public bool VisibleElementsOfCurrentView
	{
		get
		{
			return tp1LQkhBhGb;
		}
		set
		{
			tp1LQkhBhGb = value;
			OnPropertyChanged("VisibleElementsOfCurrentView");
		}
	}

	public string ActiveViewLabel
	{
		get
		{
			if (uDULQXOGZp6 == null || string.IsNullOrWhiteSpace(uDULQXOGZp6.ActiveViewName))
			{
				return "Chỉ xuất đối tượng hiển thị trong View hiện hành";
			}
			return "Chỉ xuất đối tượng hiển thị trong View hiện hành (" + uDULQXOGZp6.ActiveViewName + ")";
		}
	}

	public string ConfigHeader
	{
		get
		{
			if (uDULQXOGZp6 == null || string.IsNullOrWhiteSpace(uDULQXOGZp6.RevitVersion))
			{
				return "Cấu hình xuất IFC";
			}
			return "Cấu hình xuất IFC — Revit " + uDULQXOGZp6.RevitVersion.Split('/')[0].Trim();
		}
	}

	public string OutputPath
	{
		get
		{
			return bt8LQ8rR54v;
		}
		set
		{
			bt8LQ8rR54v = value;
			OnPropertyChanged("OutputPath");
		}
	}

	public string ExportSummary
	{
		get
		{
			return J2JLQ583FnP;
		}
		private set
		{
			J2JLQ583FnP = value;
			OnPropertyChanged("ExportSummary");
		}
	}

	public bool IsIdle => !IsBusy;

	public List<IfcOption> Schemas
	{
		[CompilerGenerated]
		get
		{
			return aBBLQAcjMGi;
		}
	}

	public List<IfcOption> LevelOfDetails
	{
		[CompilerGenerated]
		get
		{
			return Sg9LQFY6n3P;
		}
	}

	public List<IfcOption> CoordinateBases
	{
		[CompilerGenerated]
		get
		{
			return MVBLQYsMfQd;
		}
	}

	public List<IfcOption> LinkModes
	{
		[CompilerGenerated]
		get
		{
			return TIELQder3LW;
		}
	}

	public ObservableCollection<IfcLinkItem> Links
	{
		[CompilerGenerated]
		get
		{
			return jtrLQpvCuhl;
		}
	}

	public ICollectionView LinksView
	{
		[CompilerGenerated]
		get
		{
			return Y13LQtYR7pa;
		}
	}

	public string SearchText
	{
		get
		{
			return o9NLQzURtSe;
		}
		set
		{
			o9NLQzURtSe = value;
			OnPropertyChanged("SearchText");
			ICollectionView linksView = LinksView;
			if (linksView != null)
			{
				linksView.Refresh();
			}
		}
	}

	public ObservableCollection<IfcInspectionIssue> Issues
	{
		[CompilerGenerated]
		get
		{
			return to6L6Vf6uKC;
		}
	}

	public ICommand ScanCommand
	{
		[CompilerGenerated]
		get
		{
			return NJEL6nYO5kP;
		}
	}

	public ICommand SaveReportCommand
	{
		[CompilerGenerated]
		get
		{
			return ASUL6sjkE07;
		}
	}

	public ICommand BrowseOutputCommand
	{
		[CompilerGenerated]
		get
		{
			return nqCL6HDY6TK;
		}
	}

	public ICommand ExportCommand
	{
		[CompilerGenerated]
		get
		{
			return SE3L6UEQ5jV;
		}
	}

	public ICommand SelectLoadedOnlyCommand
	{
		[CompilerGenerated]
		get
		{
			return BPSL6Lh40IV;
		}
	}

	public ICommand SelectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return sCEL6CyKghq;
		}
	}

	public ICommand UnselectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return sGsL6iEHV1T;
		}
	}

	public ICommand InvertSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return sebL6enKWfU;
		}
	}

	public bool IsBusy
	{
		get
		{
			return GqaLQ0FLREJ;
		}
		private set
		{
			GqaLQ0FLREJ = value;
			OnPropertyChanged("IsBusy");
			OnPropertyChanged("IsIdle");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public string Status
	{
		get
		{
			return be1LQSY4kL5;
		}
		private set
		{
			be1LQSY4kL5 = value;
			OnPropertyChanged("Status");
		}
	}

	public string Host
	{
		get
		{
			if (uDULQXOGZp6 == null)
			{
				return "Chưa đọc model";
			}
			return uDULQXOGZp6.Host + " | Revit " + uDULQXOGZp6.RevitVersion;
		}
	}

	public string HostPath
	{
		get
		{
			IfcInspectionSnapshot ifcInspectionSnapshot2 = uDULQXOGZp6;
			object obj;
			if (ifcInspectionSnapshot2 != null)
			{
				obj = ifcInspectionSnapshot2.HostPath;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public string CoordinateSummary
	{
		get
		{
			IfcCoordinateInfo ifcCoordinateInfo = uDULQXOGZp6?.Coordinates;
			if (ifcCoordinateInfo == null)
			{
				return "Chưa đọc được tọa độ host.";
			}
			return $"Project Location: {ifcCoordinateInfo.Location} | Site: {ifcCoordinateInfo.Site}\nInternal Origin → Shared (m): {ifcCoordinateInfo.InternalToShared.Origin}\nTrue North (ProjectPosition.Angle): {ifcCoordinateInfo.TrueNorthDegrees:F6}°\nProject Base Point — Internal (m): {ifcCoordinateInfo.ProjectBasePointInternal} | Shared (m): {ifcCoordinateInfo.ProjectBasePointShared}\nSurvey Point — Internal (m): {ifcCoordinateInfo.SurveyPointInternal} | Shared (m): {ifcCoordinateInfo.SurveyPointShared}";
		}
	}

	public string LogPath
	{
		get
		{
			IfcInspectionSnapshot ifcInspectionSnapshot2 = uDULQXOGZp6;
			object obj;
			if (ifcInspectionSnapshot2 == null)
			{
				obj = null;
			}
			else
			{
				obj = ifcInspectionSnapshot2.LogPath;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = "";
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public IfcLinkItem SelectedLink
	{
		get
		{
			return VYmLQWGIBUt;
		}
		set
		{
			VYmLQWGIBUt = value;
			OnPropertyChanged("SelectedLink");
			OnPropertyChanged("LinkDetails");
		}
	}

	public string LinkDetails
	{
		get
		{
			if (SelectedLink == null)
			{
				return "Chọn một dòng để xem transform, đường dẫn và thông tin tọa độ.";
			}
			return JsonConvert.SerializeObject(SelectedLink, Formatting.Indented);
		}
	}

	public IFCExportViewModel(IFCExportHandler iFCExportHandler_1)
	{
		bxYLQr10SV1 = iFCExportHandler_1;
		bxYLQr10SV1.Completed += Lm1LQ9apdT7;
		bxYLQr10SV1.ExportCompleted += fRrLQMjoOOJ;
		Y13LQtYR7pa = CollectionViewSource.GetDefaultView(Links);
		LinksView.Filter = j1gLQLXh0m4;
		NJEL6nYO5kP = new RelayCommand((object object_2) =>
		{
			Scan();
		}, (object object_2) => !IsBusy);
		ASUL6sjkE07 = new RelayCommand((object object_2) =>
		{
			Xe1LQmB9L3T();
		}, (object object_2) => !IsBusy && (uDULQXOGZp6 != null || suNLQu4qKvD != null));
		nqCL6HDY6TK = new RelayCommand((object object_2) =>
		{
			AFjLQlFTCoO();
		}, (object object_2) => !IsBusy);
		IZnLQyRdgs6 = new RelayCommand((object object_2) =>
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Title = "Chọn Python đã cài IfcOpenShell 0.8.5",
				Filter = "Python (python.exe)|python.exe"
			};
			if (openFileDialog.ShowDialog() == true)
			{
				QcPythonPath = openFileDialog.FileName;
			}
		}, (object object_2) => !IsBusy);
		SE3L6UEQ5jV = new RelayCommand((object object_2) =>
		{
			Export();
		}, (object object_2) => !IsBusy && uDULQXOGZp6 != null);
		BPSL6Lh40IV = new RelayCommand((object object_2) =>
		{
			xi2LQC2AdJs();
		}, (object object_2) => !IsBusy && Links.Count > 0);
		sCEL6CyKghq = new RelayCommand((object object_2) =>
		{
			SelectAll();
		}, (object object_2) => !IsBusy && Links.Count > 0);
		sGsL6iEHV1T = new RelayCommand((object object_2) =>
		{
			jATLQiSYCwh();
		}, (object object_2) => !IsBusy && Links.Count > 0);
		sebL6enKWfU = new RelayCommand((object object_2) =>
		{
			nmCLQenQBGS();
		}, (object object_2) => !IsBusy && Links.Count > 0);
	}

	private bool j1gLQLXh0m4(object object_2)
	{
		if (!string.IsNullOrWhiteSpace(o9NLQzURtSe))
		{
			if (!(object_2 is IfcLinkItem ifcLinkItem2))
			{
				return false;
			}
			string value = o9NLQzURtSe.Trim();
			if ((ifcLinkItem2.Name != null && ifcLinkItem2.Name.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0) || (ifcLinkItem2.TypeName != null && ifcLinkItem2.TypeName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0) || (ifcLinkItem2.LoadStatus != null && ifcLinkItem2.LoadStatus.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				return true;
			}
			return ifcLinkItem2.InstanceId.ToString().Contains(value);
		}
		return true;
	}

	private void xi2LQC2AdJs()
	{
		foreach (IfcLinkItem link in Links)
		{
			link.IsSelected = string.Equals(link.LoadStatus, "Đã tải", StringComparison.OrdinalIgnoreCase);
		}
	}

	private void SelectAll()
	{
		foreach (object item in (IEnumerable)LinksView)
		{
			if (item is IfcLinkItem ifcLinkItem2)
			{
				ifcLinkItem2.IsSelected = string.Equals(ifcLinkItem2.LoadStatus, "Đã tải", StringComparison.OrdinalIgnoreCase);
			}
		}
	}

	private void jATLQiSYCwh()
	{
		foreach (object item in (IEnumerable)LinksView)
		{
			if (item is IfcLinkItem ifcLinkItem2)
			{
				ifcLinkItem2.IsSelected = false;
			}
		}
	}

	private void nmCLQenQBGS()
	{
		foreach (object item in (IEnumerable)LinksView)
		{
			if (item is IfcLinkItem ifcLinkItem2)
			{
				ifcLinkItem2.IsSelected = !ifcLinkItem2.IsSelected;
			}
		}
	}

	private void AFjLQlFTCoO()
	{
		string initialDirectory = "";
		string fileName = "HT_Coordination_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".ifc";
		if (!string.IsNullOrWhiteSpace(uDULQXOGZp6?.HostPath))
		{
			try
			{
				string directoryName = Path.GetDirectoryName(uDULQXOGZp6.HostPath);
				if (Directory.Exists(directoryName))
				{
					initialDirectory = directoryName;
				}
				fileName = Path.GetFileNameWithoutExtension(uDULQXOGZp6.HostPath) + ".ifc";
			}
			catch
			{
			}
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = "Chọn file IFC đầu ra",
			Filter = "Industry Foundation Classes (*.ifc)|*.ifc",
			InitialDirectory = initialDirectory,
			FileName = fileName,
			OverwritePrompt = false
		};
		if (saveFileDialog.ShowDialog() == true)
		{
			OutputPath = saveFileDialog.FileName;
		}
	}

	private void Export()
	{
		try
		{
			if (string.IsNullOrWhiteSpace(OutputPath))
			{
				AFjLQlFTCoO();
			}
			IfcExportRequest ifcExportRequest;
			object obj;
			if (!string.IsNullOrWhiteSpace(OutputPath))
			{
				ifcExportRequest = new IfcExportRequest
				{
					OutputPath = OutputPath,
					Schema = Schema,
					CoordinateBase = CoordinateBase,
					LinkMode = LinkMode,
					CrsName = CrsName?.Trim(),
					EpsgCode = EpsgCode?.Trim(),
					ExportBaseQuantities = ExportBaseQuantities,
					LevelOfDetail = LevelOfDetail,
					ExportIFCCommonPropertySets = ExportIFCCommonPropertySets,
					PositionToleranceMm = PositionToleranceMm,
					AngleToleranceDeg = AngleToleranceDeg,
					RunQualityControl = RunQualityControl,
					QcPythonPath = QcPythonPath,
					VisibleElementsOfCurrentView = VisibleElementsOfCurrentView,
					ActiveViewId = (uDULQXOGZp6?.ActiveViewId ?? (-1L))
				};
				IfcInspectionSnapshot ifcInspectionSnapshot2 = uDULQXOGZp6;
				if (ifcInspectionSnapshot2 == null)
				{
					obj = null;
				}
				else
				{
					obj = ifcInspectionSnapshot2.ActiveViewName;
					if (obj != null)
					{
						goto IL_0110;
					}
				}
				obj = "";
				goto IL_0110;
			}
			Status = "Vui lòng chọn đường dẫn file IFC trước khi xuất.";
			return;
			IL_0110:
			ifcExportRequest.ActiveViewName = (string)obj;
			ifcExportRequest.SelectedInstanceIds = (from x in Links
				where x.IsSelected
				select x.InstanceId).ToList();
			IfcExportRequest ifcExportRequest2 = ifcExportRequest;
			if (File.Exists(OutputPath))
			{
				FileInfo fileInfo = new FileInfo(OutputPath);
				ifcExportRequest2.ExistingLength = fileInfo.Length;
				ifcExportRequest2.ExistingWriteTicks = fileInfo.LastWriteTimeUtc.Ticks;
				if (MessageBox.Show("Ghi đè file IFC hiện có?\n" + OutputPath, "HT IFC Export", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
				{
					return;
				}
				ifcExportRequest2.ReplaceExisting = true;
			}
			IsBusy = true;
			suNLQu4qKvD = null;
			Status = "Đang chờ Revit kiểm tra lại model và xuất IFC. Quá trình xuất có thể mất vài phút…";
			ExportSummary = "Đang xuất…";
			bxYLQr10SV1.ocuLwk3JbSP(ifcExportRequest2);
		}
		catch (Exception ex)
		{
			IsBusy = false;
			Status = ex.Message;
			ExportSummary = "Chưa xuất được IFC: " + ex.Message;
		}
	}

	private async void fRrLQMjoOOJ(IfcExportResult ifcExportResult_1)
	{
		if (QFfLQ2ecWXb)
		{
			return;
		}
		IsBusy = false;
		if (ifcExportResult_1.Inspection == null)
		{
			Lm1LQ9apdT7(null, ifcExportResult_1.Error);
		}
		else
		{
			Lm1LQ9apdT7(ifcExportResult_1.Inspection, null);
		}
		if (ifcExportResult_1.Success && ifcExportResult_1.Settings.RunQualityControl)
		{
			IsBusy = true;
			Status = "Đã xuất IFC; đang đo hình học và kiểm tra GUID bằng IfcOpenShell…";
			try
			{
				await Task.Run(() =>
				{
					IfcQualityControlRunner.hFPL03jaPUI(ifcExportResult_1);
				});
			}
			catch (Exception ex)
			{
				ifcExportResult_1.Warnings.Add("QC chưa hoàn thành: " + ex.Message);
			}
			if (QFfLQ2ecWXb)
			{
				return;
			}
			IsBusy = false;
		}
		suNLQu4qKvD = ifcExportResult_1;
		string text = ((!ifcExportResult_1.Success) ? ("Xuất IFC không thành công:\n" + ifcExportResult_1.Error) : $"Đã tạo IFC: {ifcExportResult_1.OutputPath}\nDung lượng: {ifcExportResult_1.FileBytes:N0} bytes | Thời gian: {ifcExportResult_1.DurationSeconds:F1} s\nIfcProject: {ifcExportResult_1.ProjectCount} | IfcSite: {ifcExportResult_1.SiteCount} | IfcBuilding: {ifcExportResult_1.BuildingCount} | IfcBuildingStorey: {ifcExportResult_1.BuildingStoreyCount}\nCấu kiện nhận diện: {ifcExportResult_1.ProductCount:N0} | Link được yêu cầu: {ifcExportResult_1.Settings.SelectedInstanceIds.Count}\nGeoreference: IfcMapConversion = {(ifcExportResult_1.HasMapConversion ? "Có" : "Không")}, IfcProjectedCRS = {((!ifcExportResult_1.HasProjectedCrs) ? "Không" : "Có")}");
		if (!string.IsNullOrEmpty(ifcExportResult_1.RecoveryPath))
		{
			text = text + "\nThư mục tạm để kiểm tra: " + ifcExportResult_1.RecoveryPath;
		}
		text = text + "\nBáo cáo: " + ifcExportResult_1.ReportPath;
		if (ifcExportResult_1.Settings != null && ifcExportResult_1.Settings.RunQualityControl)
		{
			text = text + "\nQC: " + ifcExportResult_1.QualityControlStatus + "\n" + ifcExportResult_1.QualityControlPath + "\n" + ifcExportResult_1.QualityControlJson;
		}
		if (ifcExportResult_1.Warnings.Count > 0)
		{
			text = text + "\n\nLưu ý:\n" + string.Join("\n", ifcExportResult_1.Warnings);
		}
		ExportSummary = text;
		Status = (ifcExportResult_1.Success ? "Đã xuất IFC. Xem tab Kết quả xuất để đọc báo cáo." : "Xuất IFC thất bại. Xem tab Kết quả xuất.");
	}

	private void Scan()
	{
		suNLQu4qKvD = null;
		ExportSummary = "Chưa xuất IFC với lần quét này.";
		IsBusy = true;
		Status = "Đang chờ Revit quét link và tọa độ…";
		try
		{
			bxYLQr10SV1.jv2LwosEa30(PositionToleranceMm, AngleToleranceDeg);
		}
		catch (Exception ex)
		{
			IsBusy = false;
			Status = ex.Message;
		}
	}

	private void Lm1LQ9apdT7(IfcInspectionSnapshot ifcInspectionSnapshot_1, string string_11)
	{
		IsBusy = false;
		if (ifcInspectionSnapshot_1 != null)
		{
			Dictionary<long, bool> dictionary = Links.ToDictionary((IfcLinkItem x) => x.InstanceId, (IfcLinkItem x) => x.IsSelected);
			uDULQXOGZp6 = ifcInspectionSnapshot_1;
			Links.Clear();
			Issues.Clear();
			foreach (IfcLinkItem link in ifcInspectionSnapshot_1.Links)
			{
				if (!dictionary.TryGetValue(link.InstanceId, out var value))
				{
					link.IsSelected = string.Equals(link.LoadStatus, "Đã tải", StringComparison.OrdinalIgnoreCase);
				}
				else
				{
					link.IsSelected = value;
				}
				Links.Add(link);
			}
			foreach (IfcInspectionIssue item in ifcInspectionSnapshot_1.Issues.Concat(ifcInspectionSnapshot_1.Links.SelectMany((IfcLinkItem x) => x.Issues)))
			{
				Issues.Add(item);
			}
			SelectedLink = Links.FirstOrDefault();
			if (string.IsNullOrWhiteSpace(OutputPath) && !string.IsNullOrWhiteSpace(ifcInspectionSnapshot_1.HostPath))
			{
				try
				{
					string directoryName = Path.GetDirectoryName(ifcInspectionSnapshot_1.HostPath);
					if (!string.IsNullOrWhiteSpace(directoryName) && Directory.Exists(directoryName))
					{
						OutputPath = Path.Combine(directoryName, Path.GetFileNameWithoutExtension(ifcInspectionSnapshot_1.HostPath) + ".ifc");
					}
					else
					{
						string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "IFC");
						Directory.CreateDirectory(text);
						OutputPath = Path.Combine(text, Path.GetFileNameWithoutExtension(ifcInspectionSnapshot_1.HostPath) + ".ifc");
					}
				}
				catch
				{
					OutputPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), Path.GetFileNameWithoutExtension(ifcInspectionSnapshot_1.HostPath) + ".ifc");
				}
			}
			Status = $"Đã quét {Links.Count} link instance trong {ifcInspectionSnapshot_1.DurationSeconds:F2} s. {Enumerable.Count(Issues, (IfcInspectionIssue x) => x.Severity == "Lỗi")} lỗi; {Enumerable.Count(Issues, (IfcInspectionIssue x) => x.Severity == "Cảnh báo")} cảnh báo. Chưa xuất IFC.";
			KSBLQx4CEVX();
		}
		else
		{
			uDULQXOGZp6 = null;
			Links.Clear();
			Issues.Clear();
			SelectedLink = null;
			Status = string_11;
			KSBLQx4CEVX();
		}
	}

	private void KSBLQx4CEVX()
	{
		OnPropertyChanged("Host");
		OnPropertyChanged("HostPath");
		OnPropertyChanged("CoordinateSummary");
		OnPropertyChanged("LogPath");
		OnPropertyChanged("ConfigHeader");
		OnPropertyChanged("ActiveViewLabel");
	}

	private void Xe1LQmB9L3T()
	{
		try
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Title = "Lưu báo cáo IFC",
				Filter = "Báo cáo JSON (*.json)|*.json",
				FileName = ((suNLQu4qKvD == null) ? "HT_IFC_Inspector_" : "HT_IFC_Export_") + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".json"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				if (suNLQu4qKvD == null)
				{
					IfcInspectionLogger.Save(uDULQXOGZp6, saveFileDialog.FileName);
				}
				else
				{
					File.WriteAllText(saveFileDialog.FileName, JsonConvert.SerializeObject(suNLQu4qKvD, Formatting.Indented), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				}
				Status = "Đã lưu báo cáo: " + saveFileDialog.FileName;
			}
		}
		catch (Exception ex)
		{
			Status = "Không lưu được báo cáo: " + ex.Message;
		}
	}

	public void Dispose()
	{
		QFfLQ2ecWXb = true;
		bxYLQr10SV1.Completed -= Lm1LQ9apdT7;
		bxYLQr10SV1.ExportCompleted -= fRrLQMjoOOJ;
		bxYLQr10SV1.Dispose();
	}

	[CompilerGenerated]
	private void wmELQjh4RBy(object object_2)
	{
		Scan();
	}

	[CompilerGenerated]
	private bool TYXLQNwH7QU(object object_2)
	{
		return !IsBusy;
	}

	[CompilerGenerated]
	private void vCfLQcw8O3J(object object_2)
	{
		Xe1LQmB9L3T();
	}

	[CompilerGenerated]
	private bool TdDLQTq9jdP(object object_2)
	{
		if (!IsBusy)
		{
			if (uDULQXOGZp6 != null)
			{
				return true;
			}
			return suNLQu4qKvD != null;
		}
		return false;
	}

	[CompilerGenerated]
	private void tFaLQ3GWkYB(object object_2)
	{
		AFjLQlFTCoO();
	}

	[CompilerGenerated]
	private bool byYLQZ7VlxA(object object_2)
	{
		return !IsBusy;
	}

	[CompilerGenerated]
	private void DKBLQPFAtsZ(object object_2)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = "Chọn Python đã cài IfcOpenShell 0.8.5",
			Filter = "Python (python.exe)|python.exe"
		};
		if (openFileDialog.ShowDialog() == true)
		{
			QcPythonPath = openFileDialog.FileName;
		}
	}

	[CompilerGenerated]
	private bool yxpLQRDQ9Ri(object object_2)
	{
		return !IsBusy;
	}

	[CompilerGenerated]
	private void EgJLQJBMJ7H(object object_2)
	{
		Export();
	}

	[CompilerGenerated]
	private bool shRLQDNM9sR(object object_2)
	{
		if (IsBusy)
		{
			return false;
		}
		return uDULQXOGZp6 != null;
	}

	[CompilerGenerated]
	private void gqTLQbxYWQi(object object_2)
	{
		xi2LQC2AdJs();
	}

	[CompilerGenerated]
	private bool ygNLQvlKjLB(object object_2)
	{
		if (!IsBusy)
		{
			return Links.Count > 0;
		}
		return false;
	}

	[CompilerGenerated]
	private void s5jLQBbehc9(object object_2)
	{
		SelectAll();
	}

	[CompilerGenerated]
	private bool cBGLQGsBHSj(object object_2)
	{
		if (IsBusy)
		{
			return false;
		}
		return Links.Count > 0;
	}

	[CompilerGenerated]
	private void Qc0LQh7KK2c(object object_2)
	{
		jATLQiSYCwh();
	}

	[CompilerGenerated]
	private bool vToLQwPx5Zd(object object_2)
	{
		if (!IsBusy)
		{
			return Links.Count > 0;
		}
		return false;
	}

	[CompilerGenerated]
	private void af2LQQLd2U5(object object_2)
	{
		nmCLQenQBGS();
	}

	[CompilerGenerated]
	private bool F22LQ6Gq214(object object_2)
	{
		if (!IsBusy)
		{
			return Links.Count > 0;
		}
		return false;
	}

	internal static bool w2OvIbwWqDCnwXWowqlJ()
	{
		return RNnkPywWOaPY6I9BPFDO == null;
	}
}
