using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using Microsoft.Win32;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class ThuyetMinhKetCauViewModel : INotifyPropertyChanged
{
	private readonly EtabsReportConnector VapmfAL6W8D;

	private string xpEmfFfyTyR = "Sẵn sàng";

	private string O3kmfYb6Pct = "Chưa kết nối";

	private string eb4mfdevXiJ = "";

	private bool c2vmfpb4Ivu;

	private int WXkmftG6ri7;

	private string igomfzcmLts = "";

	[CompilerGenerated]
	private readonly ReportProjectInfo qXEmIV4jP9w;

	[CompilerGenerated]
	private readonly DesignBasisData sbvmInNw9Br = new DesignBasisData();

	[CompilerGenerated]
	private readonly CalculationTheoryOptions VrPmIsEpOsT = new CalculationTheoryOptions();

	[CompilerGenerated]
	private readonly EtabsCaptureViewModel IAsmIHgeAED = new EtabsCaptureViewModel();

	[CompilerGenerated]
	private readonly SampleMemberCalcData jAamIUDGwG4 = new SampleMemberCalcData();

	[CompilerGenerated]
	private readonly LoadsSectionData q9VmILtCia0 = new LoadsSectionData();

	[CompilerGenerated]
	private readonly ObservableCollection<ReportModuleItem> uQBmIC1BUON;

	private string HfVmIii0n7y = "Chưa có dữ liệu.";

	[CompilerGenerated]
	private readonly ICommand w1dmIejjdC8;

	private CapturedImageItem xLBmIlEPffo;

	[CompilerGenerated]
	private readonly ICommand IHOmIMAlUNB;

	[CompilerGenerated]
	private readonly ICommand tcpmI9Z5HcT;

	private string c5GmIx3Vets;

	[CompilerGenerated]
	private readonly ICommand LOAmImK9SUN;

	[CompilerGenerated]
	private readonly ICommand aPZmIjI8t9w;

	[CompilerGenerated]
	private readonly ICommand kADmIN6uWO8;

	[CompilerGenerated]
	private readonly ICommand Ae1mIcerLrp;

	[CompilerGenerated]
	private readonly ICommand PAFmITHaXFV;

	[CompilerGenerated]
	private readonly ICommand rsTmI35c7wA;

	[CompilerGenerated]
	private readonly ICommand J9JmIZv25b9;

	[CompilerGenerated]
	private readonly ICommand oVpmIPSLkka;

	[CompilerGenerated]
	private readonly ICommand TvDmIRG4gO6;

	private TableOfContentsEntry UWSmIJ05sVJ;

	[CompilerGenerated]
	private readonly ICommand XiXmID4UgAY;

	[CompilerGenerated]
	private readonly ICommand ADbmIbyFCYI;

	[CompilerGenerated]
	private readonly ICommand mPqmIvWRpTk;

	[CompilerGenerated]
	private readonly ICommand hwemIBtqtVb;

	[CompilerGenerated]
	private readonly ICommand TpRmIGhr3Yb;

	[CompilerGenerated]
	private readonly ICommand lPrmIhYM0Vv;

	[CompilerGenerated]
	private readonly ICommand xrpmIwloh1P;

	[CompilerGenerated]
	private readonly ICommand fbemIQjVrDV;

	[CompilerGenerated]
	private readonly ICommand fcemI6bgXLy;

	[CompilerGenerated]
	private Action jRSmIr0w6s8;

	[CompilerGenerated]
	private Action YbimIXFYBAV;

	[CompilerGenerated]
	private Action wAcmI0yEFEk;

	private static object VNZDwh6BSvhomQfBxAN8;

	public ReportProjectInfo ProjectInfo
	{
		[CompilerGenerated]
		get
		{
			return qXEmIV4jP9w;
		}
	}

	public DesignBasisData P2Data
	{
		[CompilerGenerated]
		get
		{
			return sbvmInNw9Br;
		}
	}

	public CalculationTheoryOptions P3Data
	{
		[CompilerGenerated]
		get
		{
			return VrPmIsEpOsT;
		}
	}

	public EtabsCaptureViewModel P4Data
	{
		[CompilerGenerated]
		get
		{
			return IAsmIHgeAED;
		}
	}

	public SampleMemberCalcData P5Data
	{
		[CompilerGenerated]
		get
		{
			return jAamIUDGwG4;
		}
	}

	public LoadsSectionData P6Data
	{
		[CompilerGenerated]
		get
		{
			return q9VmILtCia0;
		}
	}

	public ObservableCollection<ReportModuleItem> Modules
	{
		[CompilerGenerated]
		get
		{
			return uQBmIC1BUON;
		}
	}

	public string StatusText
	{
		get
		{
			return xpEmfFfyTyR;
		}
		set
		{
			xpEmfFfyTyR = value;
			waXmfBBRDu9("StatusText");
		}
	}

	public string EtabsStatusText
	{
		get
		{
			return O3kmfYb6Pct;
		}
		set
		{
			O3kmfYb6Pct = value;
			waXmfBBRDu9("EtabsStatusText");
		}
	}

	public string EtabsModelInfo
	{
		get
		{
			return eb4mfdevXiJ;
		}
		set
		{
			eb4mfdevXiJ = value;
			waXmfBBRDu9("EtabsModelInfo");
		}
	}

	public bool IsEtabsConnected
	{
		get
		{
			return c2vmfpb4Ivu;
		}
		set
		{
			c2vmfpb4Ivu = value;
			waXmfBBRDu9("IsEtabsConnected");
		}
	}

	public int ExportProgress
	{
		get
		{
			return WXkmftG6ri7;
		}
		set
		{
			WXkmftG6ri7 = value;
			waXmfBBRDu9("ExportProgress");
		}
	}

	public string ExportLog
	{
		get
		{
			return igomfzcmLts;
		}
		set
		{
			igomfzcmLts = value;
			waXmfBBRDu9("ExportLog");
		}
	}

	public string ComboDataStatus
	{
		get
		{
			return HfVmIii0n7y;
		}
		set
		{
			HfVmIii0n7y = value;
			waXmfBBRDu9("ComboDataStatus");
		}
	}

	public ICommand LoadComboTemplateCommand
	{
		[CompilerGenerated]
		get
		{
			return w1dmIejjdC8;
		}
	}

	public CapturedImageItem SelectedCapturedImage
	{
		get
		{
			return xLBmIlEPffo;
		}
		set
		{
			xLBmIlEPffo = value;
			waXmfBBRDu9("SelectedCapturedImage");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public ICommand MoveImageUpCommand
	{
		[CompilerGenerated]
		get
		{
			return IHOmIMAlUNB;
		}
	}

	public ICommand MoveImageDownCommand
	{
		[CompilerGenerated]
		get
		{
			return tcpmI9Z5HcT;
		}
	}

	public string CustomHtmlSourceFolder
	{
		get
		{
			return c5GmIx3Vets;
		}
		set
		{
			if (c5GmIx3Vets != value)
			{
				c5GmIx3Vets = value;
				waXmfBBRDu9("CustomHtmlSourceFolder");
			}
		}
	}

	public ICommand BrowseHtmlMappingCommand
	{
		[CompilerGenerated]
		get
		{
			return LOAmImK9SUN;
		}
	}

	public ICommand BrowseImageFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return aPZmIjI8t9w;
		}
	}

	public ICommand ImportExternalImageCommand
	{
		[CompilerGenerated]
		get
		{
			return kADmIN6uWO8;
		}
	}

	public ICommand AddTocRowCommand
	{
		[CompilerGenerated]
		get
		{
			return Ae1mIcerLrp;
		}
	}

	public ICommand RemoveTocRowCommand
	{
		[CompilerGenerated]
		get
		{
			return PAFmITHaXFV;
		}
	}

	public ICommand ClearTocCommand
	{
		[CompilerGenerated]
		get
		{
			return rsTmI35c7wA;
		}
	}

	public ICommand InitAutoTocCommand
	{
		[CompilerGenerated]
		get
		{
			return J9JmIZv25b9;
		}
	}

	public ICommand MoveTocRowUpCommand
	{
		[CompilerGenerated]
		get
		{
			return oVpmIPSLkka;
		}
	}

	public ICommand MoveTocRowDownCommand
	{
		[CompilerGenerated]
		get
		{
			return TvDmIRG4gO6;
		}
	}

	public TableOfContentsEntry SelectedTocItem
	{
		get
		{
			return UWSmIJ05sVJ;
		}
		set
		{
			UWSmIJ05sVJ = value;
			waXmfBBRDu9("SelectedTocItem");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public ICommand ConnectEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return XiXmID4UgAY;
		}
	}

	public ICommand DisconnectEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return ADbmIbyFCYI;
		}
	}

	public ICommand BrowseLogoCommand
	{
		[CompilerGenerated]
		get
		{
			return mPqmIvWRpTk;
		}
	}

	public ICommand BrowseOutputFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return hwemIBtqtVb;
		}
	}

	public ICommand BrowseCustomHtmlFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return TpRmIGhr3Yb;
		}
	}

	public ICommand ExportCommand
	{
		[CompilerGenerated]
		get
		{
			return lPrmIhYM0Vv;
		}
	}

	public ICommand SaveConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return xrpmIwloh1P;
		}
	}

	public ICommand LoadConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return fbemIQjVrDV;
		}
	}

	public ICommand OpenCaptureWindowCommand
	{
		[CompilerGenerated]
		get
		{
			return fcemI6bgXLy;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return jRSmIr0w6s8;
		}
		[CompilerGenerated]
		set
		{
			jRSmIr0w6s8 = value;
		}
	}

	public Action HideAction
	{
		[CompilerGenerated]
		get
		{
			return YbimIXFYBAV;
		}
		[CompilerGenerated]
		set
		{
			YbimIXFYBAV = value;
		}
	}

	public Action ShowAction
	{
		[CompilerGenerated]
		get
		{
			return wAcmI0yEFEk;
		}
		[CompilerGenerated]
		set
		{
			wAcmI0yEFEk = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ThuyetMinhKetCauViewModel()
	{
		VapmfAL6W8D = new EtabsReportConnector();
		qXEmIV4jP9w = new ReportProjectInfo
		{
			NgayThang = DateTime.Today
		};
		uQBmIC1BUON = new ObservableCollection<ReportModuleItem>
		{
			new ReportModuleItem
			{
				Id = "P1",
				TenHienThi = "Trang bìa & Mục lục",
				MoTa = "Trang bìa, mục lục tự động",
				IsEnabled = true,
				Status = ModuleStatus.Ready
			},
			new ReportModuleItem
			{
				Id = "P2",
				TenHienThi = "Thuyết minh kết cấu",
				MoTa = "Tiêu chuẩn, địa chất, giải pháp KC",
				IsEnabled = true,
				Status = ModuleStatus.Ready
			},
			new ReportModuleItem
			{
				Id = "P3",
				TenHienThi = "Lý thuyết tính toán",
				MoTa = "Lý thuyết cột, dầm, sàn, móng",
				IsEnabled = true,
				Status = ModuleStatus.Ready
			},
			new ReportModuleItem
			{
				Id = "P4",
				TenHienThi = "Bản vẽ xuất từ ETABS",
				MoTa = "Mặt bằng, mặt đứng, biểu đồ nội lực",
				IsEnabled = true,
				Status = ModuleStatus.NotReady
			},
			new ReportModuleItem
			{
				Id = "P5",
				TenHienThi = "Phụ lục tính toán",
				MoTa = "Tính cột, dầm, sàn, móng đại diện",
				IsEnabled = true,
				Status = ModuleStatus.NotReady
			},
			new ReportModuleItem
			{
				Id = "P6",
				TenHienThi = "Thuyết minh tải trọng",
				MoTa = "Tải tường, sàn, gió, động đất",
				IsEnabled = true,
				Status = ModuleStatus.NotReady
			}
		};
		XiXmID4UgAY = new RelayCommand((object object_1) =>
		{
			wCvm2zbxFcJ();
		});
		ADbmIbyFCYI = new RelayCommand((object object_1) =>
		{
			aQ5mfVa5BQC();
		});
		mPqmIvWRpTk = new RelayCommand((object object_1) =>
		{
			yOWmfnn8idC();
		});
		hwemIBtqtVb = new RelayCommand((object object_1) =>
		{
			yUlmfsGwL04();
		});
		TpRmIGhr3Yb = new RelayCommand((object object_1) =>
		{
			P0smfHZ8LSX();
		});
		LOAmImK9SUN = new RelayCommand(ncFmfjaaUXc);
		aPZmIjI8t9w = new RelayCommand((object object_1) =>
		{
			x4kmfUU15uB();
		});
		kADmIN6uWO8 = new RelayCommand((object object_1) =>
		{
			xt2mfLDFTZG();
		});
		lPrmIhYM0Vv = new RelayCommand((object object_1) =>
		{
			huImfRTjFJR();
		}, (object object_1) => SaZmfNmAXvO());
		xrpmIwloh1P = new RelayCommand((object object_1) =>
		{
			KcVmfbf18ZQ();
		});
		fbemIQjVrDV = new RelayCommand((object object_1) =>
		{
			YJkmfv5NmP2();
		});
		fcemI6bgXLy = new RelayCommand((object object_1) =>
		{
			ccCmfc7YvCh();
		});
		IHOmIMAlUNB = new RelayCommand((object object_1) =>
		{
			NFRmf3vtLgJ();
		}, (object object_1) => QhcmfTqju65());
		tcpmI9Z5HcT = new RelayCommand((object object_1) =>
		{
			O2gmfPLfLpG();
		}, (object object_1) => dWRmfZplqFZ());
		w1dmIejjdC8 = new RelayCommand((object object_1) =>
		{
			qQZm2t69UjT();
		});
		Ae1mIcerLrp = new RelayCommand((object object_1) =>
		{
			IUqmfCVGAPT();
		});
		PAFmITHaXFV = new RelayCommand((object object_1) =>
		{
			w7TmfiSQ9lM();
		}, (object object_1) => SelectedTocItem != null);
		rsTmI35c7wA = new RelayCommand((object object_1) =>
		{
			tqBmfes09DS();
		});
		J9JmIZv25b9 = new RelayCommand((object object_1) =>
		{
			KTOmfmu1TRb();
		});
		oVpmIPSLkka = new RelayCommand((object object_1) =>
		{
			JcsmfM0N0S2();
		}, (object object_1) => O6Amfl4RVfP());
		TvDmIRG4gO6 = new RelayCommand((object object_1) =>
		{
			wZEmfxvs7iQ();
		}, (object object_1) => vMOmf9jwQcZ());
		YJkmfv5NmP2();
		if (P6Data.ComboData == null)
		{
			P6Data.ComboData = new LoadComboData();
			ComboDataStatus = "Chưa có dữ liệu. Hãy tải bảng mẫu.";
		}
		else if (P6Data.ComboData.UlsTable != null && P6Data.ComboData.UlsTable.Rows.Count > 0)
		{
			ComboDataStatus = $"Đã nạp {P6Data.ComboData.UlsTable.Rows.Count} tổ hợp.";
		}
		if (ProjectInfo.HtmlMappings.Count == 0)
		{
			ProjectInfo.HtmlMappings.Add(new ReportSectionFile
			{
				SectionId = "PL01_Tuong",
				SectionName = "Phụ lục 1.1 Tải Tường",
				FilePath = ""
			});
			ProjectInfo.HtmlMappings.Add(new ReportSectionFile
			{
				SectionId = "PL01_San",
				SectionName = "Phụ lục 1.1 Tải Sàn",
				FilePath = ""
			});
			ProjectInfo.HtmlMappings.Add(new ReportSectionFile
			{
				SectionId = "PL01_Gio",
				SectionName = "Phụ lục 1.2 Tải Gió",
				FilePath = ""
			});
			ProjectInfo.HtmlMappings.Add(new ReportSectionFile
			{
				SectionId = "PL04_Cot",
				SectionName = "Phụ lục 4.1 Thép Cột",
				FilePath = ""
			});
			ProjectInfo.HtmlMappings.Add(new ReportSectionFile
			{
				SectionId = "PL04_Dam",
				SectionName = "Phụ lục 4.2 Thép Dầm",
				FilePath = ""
			});
			ProjectInfo.HtmlMappings.Add(new ReportSectionFile
			{
				SectionId = "PL04_NutVong",
				SectionName = "Phụ lục 4.3 Nứt Võng",
				FilePath = ""
			});
			ProjectInfo.HtmlMappings.Add(new ReportSectionFile
			{
				SectionId = "PL05_Mong",
				SectionName = "Phụ lục 05 Thiết kế Móng",
				FilePath = ""
			});
			ProjectInfo.HtmlMappings.Add(new ReportSectionFile
			{
				SectionId = "PL06_San",
				SectionName = "Phụ lục 06 Thiết kế Sàn",
				FilePath = ""
			});
		}
	}

	private void qQZm2t69UjT()
	{
		P6Data.ComboData = LoadComboGenerator.WPNmrBNUgCX();
		ComboDataStatus = $"Đã tải bảng mẫu TCVN ({P6Data.ComboData.UlsTable.Rows.Count} tổ hợp).";
		waXmfBBRDu9("P6Data");
	}

	private void wCvm2zbxFcJ()
	{
		StatusText = "Đang kết nối ETABS...";
		EtabsStatusText = "Đang kết nối...";
		if (VapmfAL6W8D.Connect(out var errorMsg))
		{
			IsEtabsConnected = true;
			EtabsStatusText = "Đã kết nối";
			EtabsModelInfo = $"File: {VapmfAL6W8D.ModelFileName}  |  Số tầng: {VapmfAL6W8D.NumStories}";
			StatusText = "Kết nối ETABS thành công";
			foreach (ReportModuleItem module in Modules)
			{
				if (module.Id == "P4" || module.Id == "P5" || module.Id == "P6")
				{
					module.Status = ModuleStatus.Ready;
				}
			}
			P2Data.ySjmrOr1GtN(VapmfAL6W8D);
			P4Data.W6kmX0DMyh1(VapmfAL6W8D);
		}
		else
		{
			IsEtabsConnected = false;
			EtabsStatusText = "Kết nối thất bại";
			EtabsModelInfo = "";
			StatusText = "Lỗi: " + errorMsg;
		}
	}

	private void aQ5mfVa5BQC()
	{
		VapmfAL6W8D.QcNm6a3Gx4Q();
		IsEtabsConnected = false;
		EtabsStatusText = "Chưa kết nối";
		EtabsModelInfo = "";
		StatusText = "Đã ngắt kết nối ETABS";
		foreach (ReportModuleItem module in Modules)
		{
			if (module.Id == "P4" || module.Id == "P5" || module.Id == "P6")
			{
				module.Status = ModuleStatus.NotReady;
			}
		}
	}

	private void yOWmfnn8idC()
	{
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
		{
			Title = "Chọn logo công ty",
			Filter = "Hình ảnh (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
			CheckFileExists = true
		};
		if (openFileDialog.ShowDialog() == true)
		{
			ProjectInfo.LogoPath = openFileDialog.FileName;
			StatusText = "Đã chọn logo: " + Path.GetFileName(openFileDialog.FileName);
		}
	}

	private void yUlmfsGwL04()
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Chọn thư mục xuất thuyết minh";
		folderBrowserDialog.ShowNewFolderButton = true;
		if (!string.IsNullOrEmpty(ProjectInfo.OutputFolder) && Directory.Exists(ProjectInfo.OutputFolder))
		{
			folderBrowserDialog.SelectedPath = ProjectInfo.OutputFolder;
		}
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ProjectInfo.OutputFolder = folderBrowserDialog.SelectedPath;
			StatusText = "Thư mục xuất: " + folderBrowserDialog.SelectedPath;
		}
	}

	private void P0smfHZ8LSX()
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Chọn thư mục nguồn chứa các file HTML gốc từ công cụ tải Sàn, Tường, Gió (Nút Xuất HTML)";
		folderBrowserDialog.ShowNewFolderButton = true;
		if (!string.IsNullOrEmpty(CustomHtmlSourceFolder) && Directory.Exists(CustomHtmlSourceFolder))
		{
			folderBrowserDialog.SelectedPath = CustomHtmlSourceFolder;
		}
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			CustomHtmlSourceFolder = folderBrowserDialog.SelectedPath;
		}
	}

	private void x4kmfUU15uB()
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Chọn thư mục lưu ảnh chụp P4";
		folderBrowserDialog.ShowNewFolderButton = true;
		if (!string.IsNullOrEmpty(ProjectInfo.ImageFolder) && Directory.Exists(ProjectInfo.ImageFolder))
		{
			folderBrowserDialog.SelectedPath = ProjectInfo.ImageFolder;
		}
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ProjectInfo.ImageFolder = folderBrowserDialog.SelectedPath;
			StatusText = "Thư mục ảnh P4: " + folderBrowserDialog.SelectedPath;
		}
	}

	private void xt2mfLDFTZG()
	{
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
		{
			Title = "Chọn ảnh ngoài thêm vào danh sách P4",
			Filter = "Hình ảnh (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
			Multiselect = true,
			CheckFileExists = true
		};
		if (openFileDialog.ShowDialog() == true)
		{
			string[] fileNames = openFileDialog.FileNames;
			foreach (string text in fileNames)
			{
				P4Data.RTkmXX3AhTd(Path.GetFileNameWithoutExtension(text), text);
			}
			StatusText = $"Đã thêm {openFileDialog.FileNames.Length} ảnh vào danh sách P4";
		}
	}

	private void IUqmfCVGAPT()
	{
		TableOfContentsEntry tableOfContentsEntry2 = new TableOfContentsEntry
		{
			Level = "H2",
			Title = "Chương mới"
		};
		if (SelectedTocItem != null)
		{
			int num = ProjectInfo.CustomTOC.IndexOf(SelectedTocItem);
			if (num >= 0)
			{
				tableOfContentsEntry2.Level = SelectedTocItem.Level;
				ProjectInfo.CustomTOC.Insert(num + 1, tableOfContentsEntry2);
				SelectedTocItem = tableOfContentsEntry2;
				return;
			}
		}
		ProjectInfo.CustomTOC.Add(tableOfContentsEntry2);
		SelectedTocItem = tableOfContentsEntry2;
	}

	private void w7TmfiSQ9lM()
	{
		if (SelectedTocItem != null)
		{
			ProjectInfo.CustomTOC.Remove(SelectedTocItem);
		}
	}

	private void tqBmfes09DS()
	{
		ProjectInfo.CustomTOC.Clear();
	}

	private bool O6Amfl4RVfP()
	{
		if (SelectedTocItem != null)
		{
			return ProjectInfo.CustomTOC.IndexOf(SelectedTocItem) > 0;
		}
		return false;
	}

	private void JcsmfM0N0S2()
	{
		int num = ProjectInfo.CustomTOC.IndexOf(SelectedTocItem);
		if (num > 0)
		{
			ProjectInfo.CustomTOC.Move(num, num - 1);
		}
	}

	private bool vMOmf9jwQcZ()
	{
		if (SelectedTocItem != null)
		{
			int num = ProjectInfo.CustomTOC.IndexOf(SelectedTocItem);
			if (num < 0)
			{
				return false;
			}
			return num < ProjectInfo.CustomTOC.Count - 1;
		}
		return false;
	}

	private void wZEmfxvs7iQ()
	{
		int num = ProjectInfo.CustomTOC.IndexOf(SelectedTocItem);
		if (num >= 0 && num < ProjectInfo.CustomTOC.Count - 1)
		{
			ProjectInfo.CustomTOC.Move(num, num + 1);
		}
	}

	private async void KTOmfmu1TRb()
	{
		if (System.Windows.MessageBox.Show("Thao tác này sẽ quét nội dung từ các mục tùy chọn (yêu cầu cấu hình ETABS nếu xuất phụ lục). Quá trình có thể mất vài giây. Bạn có chắc chắn?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			StatusText = "Đang quét dữ liệu tạo Mục lục...";
			ExportProgress = 0;
			Progress<(int, string)> iprogress_ = new Progress<(int, string)>(((int, string) valueTuple_0) =>
			{
				StatusText = valueTuple_0.Item2;
				(ExportProgress, _) = valueTuple_0;
			});
			List<TableOfContentsEntry> list = await ThuyetMinhExporter.EZ1m2omE4ny(ProjectInfo, P2Data, P3Data, P4Data, P5Data, P6Data, Modules, VapmfAL6W8D, iprogress_, CustomHtmlSourceFolder);
			ProjectInfo.CustomTOC.Clear();
			int value = 0;
			if (list != null)
			{
				value = list.Count;
				foreach (TableOfContentsEntry item in list)
				{
					ProjectInfo.CustomTOC.Add(item);
				}
			}
			StatusText = $"Đã phát sinh {value} đầu mục thành công!";
			ExportProgress = 100;
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Lỗi lập chỉ mục: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			StatusText = "Lỗi khi quét mục lục";
		}
	}

	private void ncFmfjaaUXc(object object_1)
	{
		if (object_1 is ReportSectionFile reportSectionFile2)
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
			{
				Filter = "HTML Files|*.html",
				Title = "Chọn File HTML cho Phụ Lục: " + reportSectionFile2.SectionName
			};
			if (openFileDialog.ShowDialog() == true)
			{
				reportSectionFile2.FilePath = openFileDialog.FileName;
			}
		}
	}

	private bool SaZmfNmAXvO()
	{
		if (string.IsNullOrWhiteSpace(ProjectInfo.TenCongTrinh))
		{
			return false;
		}
		return !string.IsNullOrWhiteSpace(ProjectInfo.OutputFolder);
	}

	private void ccCmfc7YvCh()
	{
		string text = ((!string.IsNullOrWhiteSpace(ProjectInfo.ImageFolder)) ? ProjectInfo.ImageFolder : ProjectInfo.OutputFolder);
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (!Directory.Exists(text))
			{
				try
				{
					Directory.CreateDirectory(text);
				}
				catch
				{
				}
			}
			new EtabsCaptureWindow(P4Data, text).Show();
		}
		else
		{
			System.Windows.MessageBox.Show("Vui lòng thiết lập [Thư mục lưu ảnh P4] hoặc [Thư mục xuất thuyết minh] trước.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private bool QhcmfTqju65()
	{
		if (SelectedCapturedImage == null)
		{
			return false;
		}
		return P4Data.DanhSachAnhDaChup.IndexOf(SelectedCapturedImage) > 0;
	}

	private void NFRmf3vtLgJ()
	{
		int num = P4Data.DanhSachAnhDaChup.IndexOf(SelectedCapturedImage);
		if (num > 0)
		{
			P4Data.DanhSachAnhDaChup.Move(num, num - 1);
		}
	}

	private bool dWRmfZplqFZ()
	{
		if (SelectedCapturedImage != null)
		{
			int num = P4Data.DanhSachAnhDaChup.IndexOf(SelectedCapturedImage);
			if (num < 0)
			{
				return false;
			}
			return num < P4Data.DanhSachAnhDaChup.Count - 1;
		}
		return false;
	}

	private void O2gmfPLfLpG()
	{
		int num = P4Data.DanhSachAnhDaChup.IndexOf(SelectedCapturedImage);
		if (num >= 0 && num < P4Data.DanhSachAnhDaChup.Count - 1)
		{
			P4Data.DanhSachAnhDaChup.Move(num, num + 1);
		}
	}

	private async void huImfRTjFJR()
	{
		try
		{
			ExportProgress = 0;
			ExportLog = "";
			StatusText = "Đang xuất thuyết minh...";
			Progress<(int, string)> iprogress_ = new Progress<(int, string)>(((int, string) valueTuple_0) =>
			{
				(ExportProgress, _) = valueTuple_0;
				JHjmfJlGfHJ(valueTuple_0.Item2);
				StatusText = valueTuple_0.Item2;
			});
			foreach (ReportModuleItem module in Modules)
			{
				if (module.IsEnabled && module.Status == ModuleStatus.Ready)
				{
					module.Status = ModuleStatus.Exporting;
				}
			}
			string text = await ThuyetMinhExporter.cwDm24wkMLQ(ProjectInfo, P2Data, P3Data, P4Data, P5Data, P6Data, Modules, VapmfAL6W8D, iprogress_, CustomHtmlSourceFolder);
			ExportProgress = 100;
			StatusText = "Hoàn tất xuất thuyết minh";
			JHjmfJlGfHJ("[Thành công] Đã lưu file tại: " + text);
			foreach (ReportModuleItem module2 in Modules)
			{
				if (module2.Status == ModuleStatus.Exporting)
				{
					module2.Status = ModuleStatus.Done;
				}
			}
		}
		catch (Exception ex)
		{
			ExportProgress = 0;
			StatusText = "Lỗi xuất thuyết minh";
			JHjmfJlGfHJ("[Lỗi] " + ex.Message);
			foreach (ReportModuleItem module3 in Modules)
			{
				if (module3.Status == ModuleStatus.Exporting)
				{
					module3.Status = ModuleStatus.Error;
				}
			}
		}
	}

	private void JHjmfJlGfHJ(string string_4)
	{
		ExportLog = ExportLog + string_4 + Environment.NewLine;
	}

	private string xyTmfDLboyl()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT_Structural", "Configs");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "ThuyetMinhKetCauSettings.json");
	}

	private void KcVmfbf18ZQ()
	{
		try
		{
			string contents = JsonConvert.SerializeObject(new
			{
				TenCongTrinh = ProjectInfo.TenCongTrinh,
				DiaDiem = ProjectInfo.DiaDiem,
				ChuDauTu = ProjectInfo.ChuDauTu,
				DonViThietKe = ProjectInfo.DonViThietKe,
				NguoiLap = ProjectInfo.NguoiLap,
				NguoiKiemTra = ProjectInfo.NguoiKiemTra,
				NgayThang = ProjectInfo.NgayThang.ToString("yyyy-MM-dd"),
				LogoPath = ProjectInfo.LogoPath,
				OutputFolder = ProjectInfo.OutputFolder,
				ImageFolder = ProjectInfo.ImageFolder,
				CustomHtmlSourceFolder = CustomHtmlSourceFolder,
				MarginTop = ProjectInfo.MarginTop,
				MarginBottom = ProjectInfo.MarginBottom,
				MarginLeft = ProjectInfo.MarginLeft,
				MarginRight = ProjectInfo.MarginRight,
				P1 = Modules[0].IsEnabled,
				P2 = Modules[1].IsEnabled,
				P3 = Modules[2].IsEnabled,
				P4 = Modules[3].IsEnabled,
				P5 = Modules[4].IsEnabled,
				P6 = Modules[5].IsEnabled,
				Mappings = ProjectInfo.HtmlMappings,
				UseCustomTOC = ProjectInfo.UseCustomTOC,
				gparam_24 = ProjectInfo.CustomTOC
			}, Formatting.Indented);
			File.WriteAllText(xyTmfDLboyl(), contents, Encoding.UTF8);
			StatusText = "Đã lưu cấu hình";
		}
		catch
		{
		}
	}

	private void YJkmfv5NmP2()
	{
		try
		{
			string path = xyTmfDLboyl();
			if (!File.Exists(path))
			{
				return;
			}
			string value = File.ReadAllText(path, Encoding.UTF8);
			var anonymousTypeObject = new
			{
				TenCongTrinh = "",
				DiaDiem = "",
				ChuDauTu = "",
				DonViThietKe = "",
				NguoiLap = "",
				NguoiKiemTra = "",
				NgayThang = DateTime.Today.ToString("yyyy-MM-dd"),
				LogoPath = "",
				OutputFolder = "",
				ImageFolder = "",
				CustomHtmlSourceFolder = "",
				MarginTop = 20.0,
				MarginBottom = 20.0,
				MarginLeft = 20.0,
				MarginRight = 0.0,
				P1 = true,
				P2 = true,
				P3 = true,
				P4 = true,
				P5 = true,
				P6 = true,
				Mappings = new List<ReportSectionFile>(),
				UseCustomTOC = false,
				gparam_24 = new List<TableOfContentsEntry>()
			};
			dynamic anon = JsonConvert.DeserializeAnonymousType(value, anonymousTypeObject);
			if (anon == null)
			{
				return;
			}
			ProjectInfo.TenCongTrinh = anon.TenCongTrinh;
			ProjectInfo.DiaDiem = anon.DiaDiem;
			ProjectInfo.ChuDauTu = anon.ChuDauTu;
			ProjectInfo.DonViThietKe = anon.DonViThietKe;
			ProjectInfo.NguoiLap = anon.NguoiLap;
			ProjectInfo.NguoiKiemTra = anon.NguoiKiemTra;
			ProjectInfo.LogoPath = anon.LogoPath;
			ProjectInfo.OutputFolder = anon.OutputFolder;
			ProjectInfo.ImageFolder = anon.ImageFolder;
			CustomHtmlSourceFolder = anon.CustomHtmlSourceFolder;
			ProjectInfo.MarginTop = anon.MarginTop;
			ProjectInfo.MarginBottom = anon.MarginBottom;
			ProjectInfo.MarginLeft = anon.MarginLeft;
			ProjectInfo.MarginRight = anon.MarginRight;
			if (DateTime.TryParse((string)anon.NgayThang, out var result))
			{
				ProjectInfo.NgayThang = result;
			}
			Modules[0].IsEnabled = anon.P1;
			Modules[1].IsEnabled = anon.P2;
			Modules[2].IsEnabled = anon.P3;
			Modules[3].IsEnabled = anon.P4;
			Modules[4].IsEnabled = anon.P5;
			Modules[5].IsEnabled = anon.P6;
			ProjectInfo.UseCustomTOC = anon.UseCustomTOC;
			if (anon.CustomTOC != null)
			{
				ProjectInfo.CustomTOC.Clear();
				foreach (TableOfContentsEntry item in anon.CustomTOC)
				{
					ProjectInfo.CustomTOC.Add(item);
				}
			}
			try
			{
				List<ReportSectionFile> list = new List<ReportSectionFile>
				{
					new ReportSectionFile
					{
						SectionId = "PL01_Tuong",
						SectionName = "Phụ lục 1.1 Tải Tường",
						FilePath = ""
					},
					new ReportSectionFile
					{
						SectionId = "PL01_San",
						SectionName = "Phụ lục 1.1 Tải Sàn",
						FilePath = ""
					},
					new ReportSectionFile
					{
						SectionId = "PL01_Gio",
						SectionName = "Phụ lục 1.2 Tải Gió",
						FilePath = ""
					},
					new ReportSectionFile
					{
						SectionId = "PL04_Cot",
						SectionName = "Phụ lục 4.1 Thép Cột",
						FilePath = ""
					},
					new ReportSectionFile
					{
						SectionId = "PL04_Dam",
						SectionName = "Phụ lục 4.2 Thép Dầm",
						FilePath = ""
					},
					new ReportSectionFile
					{
						SectionId = "PL04_NutVong",
						SectionName = "Phụ lục 4.3 Nứt Võng",
						FilePath = ""
					},
					new ReportSectionFile
					{
						SectionId = "PL05_Mong",
						SectionName = "Phụ lục 05 Thiết kế Móng",
						FilePath = ""
					},
					new ReportSectionFile
					{
						SectionId = "PL06_San",
						SectionName = "Phụ lục 06 Thiết kế Sàn",
						FilePath = ""
					}
				};
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{ "P6_WallLoad", "PL01_Tuong" },
					{ "P6_TaiSan", "PL01_San" },
					{ "P6_WindLoad", "PL01_Gio" },
					{ "P6_TinhCot", "PL04_Cot" },
					{ "P6_TinhDam", "PL04_Dam" },
					{ "P6_KiemTraNut", "PL04_NutVong" },
					{ "P6_TinhMong", "PL05_Mong" },
					{ "P6_TinhSan", "PL06_San" }
				};
				if (anon.Mappings != null && anon.Mappings.Count > 0)
				{
					foreach (ReportSectionFile mapping in anon.Mappings)
					{
						string Gg8vKh9aFGt = mapping.SectionId;
						if (Gg8vKh9aFGt != null && dictionary.ContainsKey(Gg8vKh9aFGt))
						{
							Gg8vKh9aFGt = dictionary[Gg8vKh9aFGt];
						}
						ReportSectionFile reportSectionFile2 = list.Find((ReportSectionFile x) => x.SectionId == Gg8vKh9aFGt);
						if (reportSectionFile2 != null)
						{
							reportSectionFile2.FilePath = mapping.FilePath;
							reportSectionFile2.IsLandscape = mapping.IsLandscape;
						}
					}
				}
				ProjectInfo.HtmlMappings.Clear();
				foreach (ReportSectionFile item2 in list)
				{
					ProjectInfo.HtmlMappings.Add(item2);
				}
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	protected void waXmfBBRDu9([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private void YrXmfGsYcN7(object object_1)
	{
		wCvm2zbxFcJ();
	}

	[CompilerGenerated]
	private void MEPmfhnaNPH(object object_1)
	{
		aQ5mfVa5BQC();
	}

	[CompilerGenerated]
	private void GMumfw3gHLC(object object_1)
	{
		yOWmfnn8idC();
	}

	[CompilerGenerated]
	private void vv4mfQKMNf4(object object_1)
	{
		yUlmfsGwL04();
	}

	[CompilerGenerated]
	private void P8pmf6SNo0R(object object_1)
	{
		P0smfHZ8LSX();
	}

	[CompilerGenerated]
	private void SgrmfrvoDHB(object object_1)
	{
		x4kmfUU15uB();
	}

	[CompilerGenerated]
	private void pbmmfX7nyC5(object object_1)
	{
		xt2mfLDFTZG();
	}

	[CompilerGenerated]
	private void FHImf0BE4pf(object object_1)
	{
		huImfRTjFJR();
	}

	[CompilerGenerated]
	private bool Kncmf2cHkp4(object object_1)
	{
		return SaZmfNmAXvO();
	}

	[CompilerGenerated]
	private void oOCmffTAgq1(object object_1)
	{
		KcVmfbf18ZQ();
	}

	[CompilerGenerated]
	private void Wd5mfIbA8bv(object object_1)
	{
		YJkmfv5NmP2();
	}

	[CompilerGenerated]
	private void hlrmfy3JYUd(object object_1)
	{
		ccCmfc7YvCh();
	}

	[CompilerGenerated]
	private void EZ6mfSmtUSL(object object_1)
	{
		NFRmf3vtLgJ();
	}

	[CompilerGenerated]
	private bool JVRmfWe9kyi(object object_1)
	{
		return QhcmfTqju65();
	}

	[CompilerGenerated]
	private void djymf8EibZI(object object_1)
	{
		O2gmfPLfLpG();
	}

	[CompilerGenerated]
	private bool aM2mf5HGbGa(object object_1)
	{
		return dWRmfZplqFZ();
	}

	[CompilerGenerated]
	private void reOmfuu0wMu(object object_1)
	{
		qQZm2t69UjT();
	}

	[CompilerGenerated]
	private void Ldcmf1b1edh(object object_1)
	{
		IUqmfCVGAPT();
	}

	[CompilerGenerated]
	private void qcCmf7xnvF5(object object_1)
	{
		w7TmfiSQ9lM();
	}

	[CompilerGenerated]
	private bool zCCmfOb3X9L(object object_1)
	{
		return SelectedTocItem != null;
	}

	[CompilerGenerated]
	private void EmImfqq9t0v(object object_1)
	{
		tqBmfes09DS();
	}

	[CompilerGenerated]
	private void kC4mfg3yWcs(object object_1)
	{
		KTOmfmu1TRb();
	}

	[CompilerGenerated]
	private void tt6mfaRUW2x(object object_1)
	{
		JcsmfM0N0S2();
	}

	[CompilerGenerated]
	private bool BQjmfKFKIet(object object_1)
	{
		return O6Amfl4RVfP();
	}

	[CompilerGenerated]
	private void f8umfEwQAEi(object object_1)
	{
		wZEmfxvs7iQ();
	}

	[CompilerGenerated]
	private bool aETmf48HYip(object object_1)
	{
		return vMOmf9jwQcZ();
	}

	[CompilerGenerated]
	private void PsamfoqLkTm((int, string) valueTuple_0)
	{
		StatusText = valueTuple_0.Item2;
		(ExportProgress, _) = valueTuple_0;
	}

	[CompilerGenerated]
	private void rZwmfkycO0Q((int, string) valueTuple_0)
	{
		(ExportProgress, _) = valueTuple_0;
		JHjmfJlGfHJ(valueTuple_0.Item2);
		StatusText = valueTuple_0.Item2;
	}

	internal static bool ODe4aE6BWKJN67LgE5B1()
	{
		return VNZDwh6BSvhomQfBxAN8 == null;
	}
}
