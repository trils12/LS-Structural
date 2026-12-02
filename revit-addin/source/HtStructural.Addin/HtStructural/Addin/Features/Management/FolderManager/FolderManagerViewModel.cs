using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Management.FolderManager;

public class FolderManagerViewModel : ObservableObject
{
	private readonly UIApplication gU1LjVS1REc;

	private readonly ExternalEvent OxILjnVItUX;

	private readonly FolderManagerHandler JmuLjsVjwYH;

	private string dtvLjHxkltY = "C:\\Users\\trait\\Downloads\\Project A";

	private ObservableCollection<FolderTemplate> uXnLjUeP93I;

	private FolderTemplate DNeLjLeMPtV;

	private ObservableCollection<FolderTreeNode> j7wLjCZ9G1s;

	private ObservableCollection<RealFolderNode> c4lLji0Mb9A;

	private FolderTreeNode u8nLjen4bFy;

	private RealFolderNode RXALjllOyNA;

	private FolderFileItem OrwLjM6qGsD;

	private string V6rLj9jVj5x = string.Empty;

	private FileTypeFilter z1ZLjxsviH1;

	private List<FileTypeFilter> q82LjmqoHgs;

	private ObservableCollection<FolderFileItem> GhyLjjBGJ7d;

	private FolderStatistics VUlLjNW51Lq;

	private bool cn1LjcuSrxB = true;

	private bool MeGLjTP6Q5S;

	[CompilerGenerated]
	private ICommand SIXLj361sE8;

	[CompilerGenerated]
	private ICommand ImVLjZ1ZBEl;

	[CompilerGenerated]
	private ICommand ikVLjPT6xf3;

	[CompilerGenerated]
	private ICommand j8JLjRbVOYM;

	[CompilerGenerated]
	private ICommand xfeLjJkA6MR;

	[CompilerGenerated]
	private ICommand zLgLjDYKI7G;

	[CompilerGenerated]
	private ICommand kAMLjbgF4t1;

	[CompilerGenerated]
	private ICommand bBCLjvV9tsR;

	[CompilerGenerated]
	private ICommand lboLjBvS4Md;

	[CompilerGenerated]
	private ICommand F6ZLjGmBo8a;

	[CompilerGenerated]
	private ICommand D6lLjhxknKQ;

	[CompilerGenerated]
	private ICommand EwqLjwiQAGj;

	[CompilerGenerated]
	private ICommand gq4LjQjZod2;

	[CompilerGenerated]
	private ICommand qYpLj6g27eY;

	[CompilerGenerated]
	private ICommand FZJLjreeTO3;

	[CompilerGenerated]
	private ICommand jANLjXSVV7E;

	[CompilerGenerated]
	private ICommand DNILj0rsP6T;

	internal static object tSdgjwwfS2xdyUMXiHjT;

	public string SelectedRootPath
	{
		get
		{
			return dtvLjHxkltY;
		}
		set
		{
			if (dtvLjHxkltY != value)
			{
				dtvLjHxkltY = value;
				OnPropertyChanged("SelectedRootPath");
				z7NLmNHpo3i();
				qlTLmLjjwSs();
			}
		}
	}

	public ObservableCollection<FolderTemplate> Templates
	{
		get
		{
			return uXnLjUeP93I;
		}
		set
		{
			uXnLjUeP93I = value;
			OnPropertyChanged("Templates");
		}
	}

	public FolderTemplate SelectedTemplate
	{
		get
		{
			return DNeLjLeMPtV;
		}
		set
		{
			if (DNeLjLeMPtV != value)
			{
				DNeLjLeMPtV = value;
				OnPropertyChanged("SelectedTemplate");
				xSLLmHoxy0Y();
			}
		}
	}

	public ObservableCollection<FolderTreeNode> FolderTree
	{
		get
		{
			return j7wLjCZ9G1s;
		}
		set
		{
			j7wLjCZ9G1s = value;
			OnPropertyChanged("FolderTree");
		}
	}

	public ObservableCollection<RealFolderNode> RealFolderTree
	{
		get
		{
			return c4lLji0Mb9A;
		}
		set
		{
			c4lLji0Mb9A = value;
			OnPropertyChanged("RealFolderTree");
		}
	}

	public FolderTreeNode SelectedNode
	{
		get
		{
			return u8nLjen4bFy;
		}
		set
		{
			u8nLjen4bFy = value;
			OnPropertyChanged("SelectedNode");
			OnPropertyChanged("IsNodeSelected");
		}
	}

	public RealFolderNode SelectedRealNode
	{
		get
		{
			return RXALjllOyNA;
		}
		set
		{
			RXALjllOyNA = value;
			OnPropertyChanged("SelectedRealNode");
			OnPropertyChanged("IsRealNodeSelected");
			AsrLmTrDlbc();
		}
	}

	public FolderFileItem SelectedFile
	{
		get
		{
			return OrwLjM6qGsD;
		}
		set
		{
			OrwLjM6qGsD = value;
			OnPropertyChanged("SelectedFile");
			OnPropertyChanged("IsFileSelected");
		}
	}

	public string FileSearchText
	{
		get
		{
			return V6rLj9jVj5x;
		}
		set
		{
			V6rLj9jVj5x = value;
			OnPropertyChanged("FileSearchText");
			AsrLmTrDlbc();
		}
	}

	public List<FileTypeFilter> FileTypeFilters
	{
		get
		{
			return q82LjmqoHgs;
		}
		set
		{
			q82LjmqoHgs = value;
			OnPropertyChanged("FileTypeFilters");
		}
	}

	public FileTypeFilter SelectedFileTypeFilter
	{
		get
		{
			return z1ZLjxsviH1;
		}
		set
		{
			if (z1ZLjxsviH1 != value)
			{
				z1ZLjxsviH1 = value;
				OnPropertyChanged("SelectedFileTypeFilter");
				AsrLmTrDlbc();
			}
		}
	}

	public ObservableCollection<FolderFileItem> FilteredFilesList
	{
		get
		{
			return GhyLjjBGJ7d;
		}
		set
		{
			GhyLjjBGJ7d = value;
			OnPropertyChanged("FilteredFilesList");
		}
	}

	public FolderStatistics HealthReport
	{
		get
		{
			return VUlLjNW51Lq;
		}
		set
		{
			VUlLjNW51Lq = value;
			OnPropertyChanged("HealthReport");
		}
	}

	public bool IsCreateMode
	{
		get
		{
			return cn1LjcuSrxB;
		}
		set
		{
			if (cn1LjcuSrxB != value)
			{
				cn1LjcuSrxB = value;
				OnPropertyChanged("IsCreateMode");
				if (value)
				{
					IsManageMode = false;
				}
			}
		}
	}

	public bool IsManageMode
	{
		get
		{
			return MeGLjTP6Q5S;
		}
		set
		{
			if (MeGLjTP6Q5S != value)
			{
				MeGLjTP6Q5S = value;
				OnPropertyChanged("IsManageMode");
				if (value)
				{
					IsCreateMode = false;
				}
			}
		}
	}

	public bool IsNodeSelected => SelectedNode != null;

	public bool IsFileSelected => SelectedFile != null;

	public bool IsRealNodeSelected => SelectedRealNode != null;

	public ICommand BrowseRootPathCommand
	{
		[CompilerGenerated]
		get
		{
			return SIXLj361sE8;
		}
		[CompilerGenerated]
		private set
		{
			SIXLj361sE8 = value;
		}
	}

	public ICommand GenerateFoldersCommand
	{
		[CompilerGenerated]
		get
		{
			return ImVLjZ1ZBEl;
		}
		[CompilerGenerated]
		private set
		{
			ImVLjZ1ZBEl = value;
		}
	}

	public ICommand LoadTemplateCommand
	{
		[CompilerGenerated]
		get
		{
			return ikVLjPT6xf3;
		}
		[CompilerGenerated]
		private set
		{
			ikVLjPT6xf3 = value;
		}
	}

	public ICommand SaveTemplateCommand
	{
		[CompilerGenerated]
		get
		{
			return j8JLjRbVOYM;
		}
		[CompilerGenerated]
		private set
		{
			j8JLjRbVOYM = value;
		}
	}

	public ICommand OpenExplorerCommand
	{
		[CompilerGenerated]
		get
		{
			return xfeLjJkA6MR;
		}
		[CompilerGenerated]
		private set
		{
			xfeLjJkA6MR = value;
		}
	}

	public ICommand AddChildFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return zLgLjDYKI7G;
		}
		[CompilerGenerated]
		private set
		{
			zLgLjDYKI7G = value;
		}
	}

	public ICommand DeleteFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return kAMLjbgF4t1;
		}
		[CompilerGenerated]
		private set
		{
			kAMLjbgF4t1 = value;
		}
	}

	public ICommand SaveActiveRevitFileCommand
	{
		[CompilerGenerated]
		get
		{
			return bBCLjvV9tsR;
		}
		[CompilerGenerated]
		private set
		{
			bBCLjvV9tsR = value;
		}
	}

	public ICommand OpenFileCommand
	{
		[CompilerGenerated]
		get
		{
			return lboLjBvS4Md;
		}
		[CompilerGenerated]
		private set
		{
			lboLjBvS4Md = value;
		}
	}

	public ICommand OpenContainingFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return F6ZLjGmBo8a;
		}
		[CompilerGenerated]
		private set
		{
			F6ZLjGmBo8a = value;
		}
	}

	public ICommand RenameFileCommand
	{
		[CompilerGenerated]
		get
		{
			return D6lLjhxknKQ;
		}
		[CompilerGenerated]
		private set
		{
			D6lLjhxknKQ = value;
		}
	}

	public ICommand DeleteFileCommand
	{
		[CompilerGenerated]
		get
		{
			return EwqLjwiQAGj;
		}
		[CompilerGenerated]
		private set
		{
			EwqLjwiQAGj = value;
		}
	}

	public ICommand SmartClassifyCommand
	{
		[CompilerGenerated]
		get
		{
			return gq4LjQjZod2;
		}
		[CompilerGenerated]
		private set
		{
			gq4LjQjZod2 = value;
		}
	}

	public ICommand CreateTemplateFileCommand
	{
		[CompilerGenerated]
		get
		{
			return qYpLj6g27eY;
		}
		[CompilerGenerated]
		private set
		{
			qYpLj6g27eY = value;
		}
	}

	public ICommand CopySelectedFolderNodePathCommand
	{
		[CompilerGenerated]
		get
		{
			return FZJLjreeTO3;
		}
		[CompilerGenerated]
		private set
		{
			FZJLjreeTO3 = value;
		}
	}

	public ICommand CopySelectedFilePathCommand
	{
		[CompilerGenerated]
		get
		{
			return jANLjXSVV7E;
		}
		[CompilerGenerated]
		private set
		{
			jANLjXSVV7E = value;
		}
	}

	public ICommand CopySelectedRealFolderPathCommand
	{
		[CompilerGenerated]
		get
		{
			return DNILj0rsP6T;
		}
		[CompilerGenerated]
		private set
		{
			DNILj0rsP6T = value;
		}
	}

	public FolderManagerViewModel(UIApplication uiapplication_1)
	{
		gU1LjVS1REc = uiapplication_1;
		if (uiapplication_1.ActiveUIDocument != null && uiapplication_1.ActiveUIDocument.Document != null)
		{
			Document document = uiapplication_1.ActiveUIDocument.Document;
			if (!string.IsNullOrEmpty(document.PathName))
			{
				string directoryName = Path.GetDirectoryName(document.PathName);
				if (Directory.Exists(directoryName))
				{
					dtvLjHxkltY = directoryName;
				}
			}
		}
		JmuLjsVjwYH = new FolderManagerHandler();
		OxILjnVItUX = ExternalEvent.Create(JmuLjsVjwYH);
		j7wLjCZ9G1s = new ObservableCollection<FolderTreeNode>();
		c4lLji0Mb9A = new ObservableCollection<RealFolderNode>();
		GhyLjjBGJ7d = new ObservableCollection<FolderFileItem>();
		VUlLjNW51Lq = new FolderStatistics();
		KfmLxz8NCSl();
		Kk7LmVsa47o();
		x9xLmnIqjqN();
		SelectedTemplate = Templates.FirstOrDefault((FolderTemplate t) => t.Name.Contains("rút gọn")) ?? Templates.FirstOrDefault();
		z7NLmNHpo3i();
	}

	private void KfmLxz8NCSl()
	{
		FileTypeFilters = new List<FileTypeFilter>
		{
			new FileTypeFilter("Tất cả tệp tin (*.*)", new List<string>()),
			new FileTypeFilter("Hồ sơ xuất bản (*.pdf, *.dwg)", new List<string> { ".pdf", ".dwg" }),
			new FileTypeFilter("Bản vẽ CAD (*.dwg, *.dxf)", new List<string> { ".dwg", ".dxf" }),
			new FileTypeFilter("Mô hình tính toán (*.edb, *.fdb, *.rtd)", new List<string> { ".edb", ".fdb", ".rtd" }),
			new FileTypeFilter("Bảng tính & Thuyết minh (*.xlsx, *.docx)", new List<string> { ".xlsx", ".xls", ".docx", ".doc" }),
			new FileTypeFilter("Mô hình Revit (*.rvt, *.rfa)", new List<string> { ".rvt", ".rfa" })
		};
		SelectedFileTypeFilter = FileTypeFilters[0];
	}

	private void Kk7LmVsa47o()
	{
		Templates = new ObservableCollection<FolderTemplate>
		{
			new FolderTemplate
			{
				Name = "Kết cấu rút gọn (Villa/Phố)",
				Description = "Mẫu cấu trúc thư mục tối giản dành cho các dự án kết cấu nhà phố, biệt thự quy mô vừa và nhỏ.",
				Structure = new List<FolderTemplateNode>
				{
					new FolderTemplateNode("01_Khao_Sat_Dau_Vao", "Tài liệu đầu vào phục vụ thiết kế", new List<FolderTemplateNode>
					{
						new FolderTemplateNode("Kien_Truc", "Bản vẽ kiến trúc CAD, phối cảnh 3D nhận từ kiến trúc sư"),
						new FolderTemplateNode("Dia_Chat", "Báo cáo địa chất công trình, ranh ranh đất trắc địa")
					}),
					new FolderTemplateNode("02_Tinh_Toan", "Tệp tính toán và phân tích kết cấu", new List<FolderTemplateNode>
					{
						new FolderTemplateNode("01_ETABS", "Mô hình khung chính ETABS"),
						new FolderTemplateNode("02_SAFE", "Mô hình tính toán móng/sàn SAFE"),
						new FolderTemplateNode("03_Robot", "Mô hình tính toán Robot Structural Analysis nếu có"),
						new FolderTemplateNode("04_Excel_Mathcad", "Các file tính toán cấu kiện dầm, cột, móng, thang bằng Excel/Mathcad"),
						new FolderTemplateNode("05_Thuyet_Minh", "Thuyết minh tính toán kết cấu bản cuối")
					}),
					new FolderTemplateNode("03_Model_Revit", "Mô hình Revit làm việc chính", new List<FolderTemplateNode>
					{
						new FolderTemplateNode("Model_KC", "File mô hình Revit kết cấu chính đang triển khai"),
						new FolderTemplateNode("Links", "File Revit link kiến trúc, cơ điện phối hợp")
					}),
					new FolderTemplateNode("04_Ban_Ve", "Hồ sơ bản vẽ thiết kế kết cấu", new List<FolderTemplateNode>
					{
						new FolderTemplateNode("Ban_Ve_CAD", "File bản vẽ thiết kế bằng AutoCAD"),
						new FolderTemplateNode("Ban_Ve_PDF", "File bản vẽ thiết kế xuất ra PDF phục vụ in ấn")
					}),
					new FolderTemplateNode("05_Ban_Giao", "Hồ sơ bàn giao và tiên lượng", new List<FolderTemplateNode>
					{
						new FolderTemplateNode("In_An", "Hồ sơ in ấn chính thức ký số"),
						new FolderTemplateNode("Khoi_Luong_BOQ", "Bảng thống kê khối lượng tiên lượng bê tông, thép, ván khuôn")
					}),
					new FolderTemplateNode("06_Quan_Ly", "Văn bản quản lý dự án", new List<FolderTemplateNode>
					{
						new FolderTemplateNode("Hop_Dong", "Hợp đồng thiết kế"),
						new FolderTemplateNode("Tien_Do", "Tiến độ thực hiện thiết kế")
					})
				}
			},
			new FolderTemplate
			{
				Name = "Tiêu chuẩn Việt Nam (TCVN Design)",
				Description = "Mẫu cấu trúc thư mục đầy đủ chuẩn thiết kế Việt Nam cho các công trình lớn (Cao tầng, Nhà xưởng).",
				Structure = new List<FolderTemplateNode>
				{
					new FolderTemplateNode("01_Thong_Tin_Dau_Vao", "Thông tin đầu vào của dự án", new List<FolderTemplateNode>
					{
						new FolderTemplateNode("01_Kien_Truc", "Bản vẽ Kiến trúc, phối cảnh, thuyết minh KT"),
						new FolderTemplateNode("02_Khao_Sat_Dia_Chat", "Báo cáo khảo sát địa chất, trắc địa, cao độ tự nhiên"),
						new FolderTemplateNode("03_Phap_Ly_Ho_So", "Văn bản pháp lý, phê duyệt quy hoạch, chủ trương đầu tư"),
						new FolderTemplateNode("04_Khac", "Dữ liệu liên quan khác từ chủ đầu tư")
					}),
					new FolderTemplateNode("02_File_Tinh_Toan", "Tệp phân tích & tính toán kết cấu", new List<FolderTemplateNode>
					{
						new FolderTemplateNode("01_ETABS", "Mô hình phân tích khung kết cấu tổng thể"),
						new FolderTemplateNode("02_SAFE", "Mô hình tính toán móng và bản sàn"),
						new FolderTemplateNode("03_Excel_Mathcad", "Các bảng tính Excel kiểm toán, bảng tính Mathcad"),
						new FolderTemplateNode("04_Thuyet_Minh", "Thuyết minh tính toán kết cấu chính thức")
					}),
					new FolderTemplateNode("03_Model_Revit", "Mô hình làm việc Revit", new List<FolderTemplateNode>
					{
						new FolderTemplateNode("01_Revit_Central", "Mô hình trung tâm - Central Model"),
						new FolderTemplateNode("02_Revit_Links", "Các mô hình tham chiếu liên kết: Kiến trúc, MEP, Quy hoạch"),
						new FolderTemplateNode("03_Revit_Families", "Thư viện các cấu kiện đặc thù của dự án")
					}),
					new FolderTemplateNode("04_Ban_Ve_Xuat_Ban", "Hồ sơ bản vẽ và khối lượng xuất bản", new List<FolderTemplateNode>
					{
						new FolderTemplateNode("01_Ban_Ve_PDF", "Bản vẽ chính thức xuất ra định dạng PDF để in ấn/ký số"),
						new FolderTemplateNode("02_Ban_Ve_DWG", "Bản vẽ AutoCAD xuất ra từ Revit phục vụ bàn giao"),
						new FolderTemplateNode("03_Khoi_Luong_BOQ", "Bảng thống kê khối lượng bê tông, cốt thép, cốt pha")
					}),
					new FolderTemplateNode("05_Quan_Ly_Du_An", "Hồ sơ quản lý dự án", new List<FolderTemplateNode>
					{
						new FolderTemplateNode("01_Hop_Dong_Tien_Do", "Hợp đồng, bảng theo dõi tiến độ công việc"),
						new FolderTemplateNode("02_Cong_Van_Van_Ban", "Công văn đi/đến, biên bản họp, tờ trình, Q&A trao đổi"),
						new FolderTemplateNode("03_BEP_Standards", "Kế hoạch thực hiện BIM - BEP và các tiêu chuẩn dự án")
					})
				}
			},
			new FolderTemplate
			{
				Name = "BIM ISO 19650 (CDE Workflow)",
				Description = "Mẫu cấu trúc thư mục theo tiêu chuẩn quốc tế ISO 19650 phục vụ quy trình làm việc BIM CDE.",
				Structure = new List<FolderTemplateNode>
				{
					new FolderTemplateNode("01_WIP", "Work In Progress - Dữ liệu đang triển khai nội bộ bộ môn", new List<FolderTemplateNode>
					{
						new FolderTemplateNode("01_Architecture", "Kiến trúc đang phát triển"),
						new FolderTemplateNode("02_Structure", "Kết cấu đang phát triển"),
						new FolderTemplateNode("03_MEP", "Cơ điện đang phát triển"),
						new FolderTemplateNode("04_Shared_Resources", "Templates, Families dùng chung của nhóm thiết kế")
					}),
					new FolderTemplateNode("02_Shared", "Shared Data - Dữ liệu đã kiểm tra dùng để phối hợp liên bộ môn", new List<FolderTemplateNode>
					{
						new FolderTemplateNode("01_Architecture_Shared", "Kiến trúc đã phê duyệt để bộ môn khác làm link nền"),
						new FolderTemplateNode("02_Structure_Shared", "Kết cấu đã phê duyệt chia sẻ"),
						new FolderTemplateNode("03_MEP_Shared", "Cơ điện đã phê duyệt chia sẻ")
					}),
					new FolderTemplateNode("03_Published", "Published Data - Hồ sơ phát hành chính thức cho Chủ đầu tư/Nhà thầu", new List<FolderTemplateNode>
					{
						new FolderTemplateNode("01_Official_Drawings", "Bản vẽ PDF/DWG ký duyệt chính thức"),
						new FolderTemplateNode("02_Official_Models", "Mô hình IFC, NWD bàn giao"),
						new FolderTemplateNode("03_Official_Reports", "Thuyết minh tính toán, khối lượng nghiệm thu")
					}),
					new FolderTemplateNode("04_Archived", "Archived Data - Dữ liệu lưu trữ lịch sử các mốc bàn giao", new List<FolderTemplateNode>
					{
						new FolderTemplateNode("01_Milestones", "Mốc 30%, 60%, 90% hoặc các đợt đệ trình"),
						new FolderTemplateNode("02_Superseded", "Dữ liệu cũ bị thay thế để tra cứu lại khi cần")
					})
				}
			}
		};
	}

	private void x9xLmnIqjqN()
	{
		BrowseRootPathCommand = new RelayCommand((object object_2) =>
		{
			f1CLms6IJAk();
		});
		GenerateFoldersCommand = new RelayCommand((object object_2) =>
		{
			AFILmCaT88F();
		});
		LoadTemplateCommand = new RelayCommand((object object_2) =>
		{
			ErPLmikXd87();
		});
		SaveTemplateCommand = new RelayCommand((object object_2) =>
		{
			M1HLmekRYjn();
		});
		OpenExplorerCommand = new RelayCommand((object object_2) =>
		{
			p8yLmlN09lW();
		}, (object object_2) => SelectedNode != null);
		AddChildFolderCommand = new RelayCommand((object object_2) =>
		{
			hODLm9vZ0Hj();
		}, (object object_2) => SelectedNode != null);
		DeleteFolderCommand = new RelayCommand((object object_2) =>
		{
			PmSLmxNeVHE();
		}, (object object_2) => SelectedNode != null);
		SaveActiveRevitFileCommand = new RelayCommand((object object_2) =>
		{
			N1fLmj4cuH6();
		}, (object object_2) => SelectedNode != null);
		OpenFileCommand = new RelayCommand((object object_2) =>
		{
			VNPLm37tLWR();
		}, (object object_2) => SelectedFile != null);
		OpenContainingFolderCommand = new RelayCommand((object object_2) =>
		{
			OvHLmZWL7Te();
		}, (object object_2) => SelectedFile != null);
		RenameFileCommand = new RelayCommand((object object_2) =>
		{
			vZmLmPgZsk6();
		}, (object object_2) => SelectedFile != null);
		DeleteFileCommand = new RelayCommand((object object_2) =>
		{
			uZBLmRajQna();
		}, (object object_2) => SelectedFile != null);
		SmartClassifyCommand = new RelayCommand((object object_2) =>
		{
			X52LmD5O4dd();
		});
		CreateTemplateFileCommand = new RelayCommand((object object_2) =>
		{
			iQ7LmJbDY8n();
		});
		CopySelectedFolderNodePathCommand = new RelayCommand((object object_2) =>
		{
			OynLmG459GV();
		}, (object object_2) => SelectedNode != null);
		CopySelectedFilePathCommand = new RelayCommand((object object_2) =>
		{
			FVBLmhOkoE3();
		}, (object object_2) => SelectedFile != null);
		CopySelectedRealFolderPathCommand = new RelayCommand((object object_2) =>
		{
			qTKLmwREIN9();
		}, (object object_2) => SelectedRealNode != null);
	}

	private void f1CLms6IJAk()
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Chọn thư mục gốc của dự án";
		folderBrowserDialog.SelectedPath = SelectedRootPath;
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			SelectedRootPath = folderBrowserDialog.SelectedPath;
		}
	}

	private void xSLLmHoxy0Y()
	{
		if (SelectedTemplate == null)
		{
			return;
		}
		FolderTree.Clear();
		foreach (FolderTemplateNode item in SelectedTemplate.Structure)
		{
			FolderTree.Add(jQbLmUnhlA9(item));
		}
		qlTLmLjjwSs();
	}

	private FolderTreeNode jQbLmUnhlA9(FolderTemplateNode folderTemplateNode_0, int int_0 = 0)
	{
		FolderTreeNode folderTreeNode2 = new FolderTreeNode
		{
			Name = folderTemplateNode_0.Name,
			Description = folderTemplateNode_0.Description,
			IsSelected = true,
			Depth = int_0
		};
		foreach (FolderTemplateNode child in folderTemplateNode_0.Children)
		{
			folderTreeNode2.Children.Add(jQbLmUnhlA9(child, int_0 + 1));
		}
		return folderTreeNode2;
	}

	private void qlTLmLjjwSs()
	{
		int gD6PRGHrXhO = 0;
		int vW7PRh8cjAb = 0;
		int RAePRQPpZDO = 0;
		int PVrPRwwmiNr = 0;
		foreach (FolderTreeNode item in FolderTree)
		{
			gvdLmdNK3bB(item, SelectedRootPath);
		}
		HealthReport.TotalStandardFolders = gD6PRGHrXhO;
		HealthReport.CreatedFoldersCount = vW7PRh8cjAb;
		HealthReport.MissingFoldersCount = RAePRQPpZDO;
		HealthReport.EmptyFoldersCount = PVrPRwwmiNr;
		void gvdLmdNK3bB(FolderTreeNode folderTreeNode_1, string string_2)
		{
			gD6PRGHrXhO++;
			string text = Path.Combine(string_2, folderTreeNode_1.Name);
			if (Directory.Exists(text))
			{
				folderTreeNode_1.Exists = true;
				vW7PRh8cjAb++;
				if (Directory.GetFileSystemEntries(text).Length == 0)
				{
					folderTreeNode_1.IsEmpty = true;
					PVrPRwwmiNr++;
				}
				else
				{
					folderTreeNode_1.IsEmpty = false;
				}
			}
			else
			{
				folderTreeNode_1.Exists = false;
				folderTreeNode_1.IsEmpty = true;
				RAePRQPpZDO++;
			}
			foreach (FolderTreeNode child in folderTreeNode_1.Children)
			{
				gvdLmdNK3bB(child, text);
			}
		}
	}

	private void AFILmCaT88F()
	{
		if (!string.IsNullOrWhiteSpace(SelectedRootPath))
		{
			try
			{
				if (!Directory.Exists(SelectedRootPath))
				{
					Directory.CreateDirectory(SelectedRootPath);
				}
				foreach (FolderTreeNode item in FolderTree)
				{
					BR0LmplZcEY(item, SelectedRootPath);
				}
				System.Windows.MessageBox.Show("Tạo cấu trúc thư mục chuẩn thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				z7NLmNHpo3i();
				qlTLmLjjwSs();
				return;
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show("Lỗi tạo thư mục: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		System.Windows.MessageBox.Show("Vui lòng chọn đường dẫn dự án!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private void ErPLmikXd87()
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*";
		openFileDialog.Title = "Nạp cấu hình Template thư mục";
		if (openFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		try
		{
			List<FolderTemplateNode> list = JsonConvert.DeserializeObject<List<FolderTemplateNode>>(File.ReadAllText(openFileDialog.FileName, Encoding.UTF8));
			if (list != null && list.Count > 0)
			{
				FolderTemplate folderTemplate = new FolderTemplate
				{
					Name = Path.GetFileNameWithoutExtension(openFileDialog.FileName),
					Description = "Được nạp từ tệp tin tùy chỉnh: " + openFileDialog.FileName,
					Structure = list
				};
				Templates.Add(folderTemplate);
				SelectedTemplate = folderTemplate;
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Lỗi đọc file cấu hình: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void M1HLmekRYjn()
	{
		if (FolderTree == null || FolderTree.Count == 0)
		{
			return;
		}
		using SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "JSON Files (*.json)|*.json";
		saveFileDialog.Title = "Lưu cấu hình Template thư mục";
		saveFileDialog.FileName = "CustomFolderTemplate.json";
		if (saveFileDialog.ShowDialog() == DialogResult.OK)
		{
			try
			{
				string contents = JsonConvert.SerializeObject(wqmLmtoZR22(FolderTree), Formatting.Indented);
				File.WriteAllText(saveFileDialog.FileName, contents, Encoding.UTF8);
				System.Windows.MessageBox.Show("Lưu Template cấu hình thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show("Lỗi lưu cấu hình: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
	}

	private void p8yLmlN09lW()
	{
		if (SelectedNode != null)
		{
			string text = vTpLmM0cgIH(SelectedNode, SelectedRootPath);
			if (Directory.Exists(text))
			{
				Process.Start("explorer.exe", text);
			}
			else
			{
				System.Windows.MessageBox.Show("Thư mục này chưa được tạo trên đĩa cứng!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
	}

	private string vTpLmM0cgIH(FolderTreeNode folderTreeNode_1, string string_2)
	{
		new List<string>().Add(folderTreeNode_1.Name);
		List<string> list = new List<string>();
		if (iDFLmzW2HBt(FolderTree, folderTreeNode_1, list))
		{
			return Path.Combine(SelectedRootPath, Path.Combine(list.ToArray()));
		}
		return Path.Combine(string_2, folderTreeNode_1.Name);
	}

	private void hODLm9vZ0Hj()
	{
		if (SelectedNode != null)
		{
			string text = GtOLmvLURe9("Nhập tên thư mục con mới:", "Thêm thư mục con", "NewFolder");
			if (!string.IsNullOrWhiteSpace(text))
			{
				FolderTreeNode item = new FolderTreeNode
				{
					Name = text,
					Description = "Thư mục con tự định nghĩa",
					IsSelected = true,
					Depth = SelectedNode.Depth + 1
				};
				SelectedNode.Children.Add(item);
				qlTLmLjjwSs();
			}
		}
	}

	private void PmSLmxNeVHE()
	{
		if (SelectedNode == null)
		{
			return;
		}
		string path = vTpLmM0cgIH(SelectedNode, SelectedRootPath);
		bool flag;
		if (System.Windows.MessageBox.Show((!(flag = Directory.Exists(path))) ? ("Bạn có chắc chắn muốn xóa thư mục '" + SelectedNode.Name + "' khỏi cây thiết kế không?") : "Thư mục này đã tồn tại thực tế trên đĩa cứng.\nBạn có muốn XÓA nó khỏi cây thiết kế và cả trên đĩa cứng không?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		if (flag)
		{
			try
			{
				if (Directory.GetFileSystemEntries(path).Length != 0 && System.Windows.MessageBox.Show("Thư mục này KHÔNG trống (chứa file hoặc folder con).\nBạn có thực sự muốn xóa VĨNH VIỄN toàn bộ nội dung bên trong không?", "Cảnh báo an toàn dữ liệu", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
				{
					return;
				}
				Directory.Delete(path, recursive: true);
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show("Lỗi khi xóa folder trên ổ đĩa: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		SbwLmmhT8tL(FolderTree, SelectedNode);
		SelectedNode = null;
		qlTLmLjjwSs();
		z7NLmNHpo3i();
	}

	private bool SbwLmmhT8tL(ObservableCollection<FolderTreeNode> observableCollection_4, FolderTreeNode folderTreeNode_1)
	{
		if (!observableCollection_4.Contains(folderTreeNode_1))
		{
			foreach (FolderTreeNode item in observableCollection_4)
			{
				if (SbwLmmhT8tL(item.Children, folderTreeNode_1))
				{
					return true;
				}
			}
			return false;
		}
		observableCollection_4.Remove(folderTreeNode_1);
		return true;
	}

	private void N1fLmj4cuH6()
	{
		if (SelectedNode == null)
		{
			return;
		}
		string usDPRrGWVJi = vTpLmM0cgIH(SelectedNode, SelectedRootPath);
		if (!Directory.Exists(usDPRrGWVJi))
		{
			System.Windows.MessageBox.Show("Vui lòng tạo cấu trúc thư mục trước khi lưu file Revit!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		JmuLjsVjwYH.s5uLxYIsEp5((UIApplication app) =>
		{
			UIDocument activeUIDocument = app.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				Document document = activeUIDocument.Document;
				string text = (document.IsFamilyDocument ? ".rfa" : ".rvt");
				string text2 = document.Title;
				if (!text2.EndsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					text2 += text;
				}
				string text3 = Path.Combine(usDPRrGWVJi, text2);
				try
				{
					if (File.Exists(text3))
					{
						File.Delete(text3);
					}
					SaveAsOptions options = new SaveAsOptions();
					document.SaveAs(text3, options);
					System.Windows.MessageBox.Show("Đã lưu tệp Revit thành công vào:\n" + text3, "Hoàn tất", MessageBoxButton.OK, MessageBoxImage.Asterisk);
					return;
				}
				catch (Exception ex)
				{
					System.Windows.MessageBox.Show("Lỗi khi lưu tệp Revit: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
					return;
				}
			}
			System.Windows.MessageBox.Show("Không tìm thấy tệp Revit đang mở!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		});
		OxILjnVItUX.Raise();
	}

	public void z7NLmNHpo3i()
	{
		RealFolderTree.Clear();
		if (string.IsNullOrWhiteSpace(SelectedRootPath) || !Directory.Exists(SelectedRootPath))
		{
			return;
		}
		try
		{
			RealFolderNode realFolderNode = new RealFolderNode
			{
				Name = Path.GetFileName(SelectedRootPath.TrimEnd('\\')),
				FullPath = SelectedRootPath,
				Depth = 0
			};
			YNsLmckkcSb(realFolderNode);
			RealFolderTree.Add(realFolderNode);
		}
		catch (Exception)
		{
		}
	}

	private void YNsLmckkcSb(RealFolderNode realFolderNode_1)
	{
		try
		{
			foreach (string item in from d in Directory.GetDirectories(realFolderNode_1.FullPath)
				orderby d
				select d)
			{
				RealFolderNode realFolderNode = new RealFolderNode
				{
					Name = Path.GetFileName(item),
					FullPath = item,
					Depth = realFolderNode_1.Depth + 1
				};
				YNsLmckkcSb(realFolderNode);
				realFolderNode_1.Children.Add(realFolderNode);
			}
		}
		catch (Exception)
		{
		}
	}

	private void AsrLmTrDlbc()
	{
		FilteredFilesList.Clear();
		if (SelectedRealNode == null)
		{
			return;
		}
		try
		{
			string[] files = Directory.GetFiles(SelectedRealNode.FullPath);
			int num = 1;
			string[] array = files;
			foreach (string text in array)
			{
				string text2 = Path.GetExtension(text).ToLower();
				string fileName = Path.GetFileName(text);
				if ((string.IsNullOrWhiteSpace(FileSearchText) || fileName.IndexOf(FileSearchText, StringComparison.OrdinalIgnoreCase) >= 0) && (SelectedFileTypeFilter == null || SelectedFileTypeFilter.Extensions.Count <= 0 || SelectedFileTypeFilter.Extensions.Contains(text2)))
				{
					FileInfo fileInfo = new FileInfo(text);
					double num2 = (double)fileInfo.Length / 1048576.0;
					string sizeString = ((!(num2 >= 1.0)) ? $"{(double)fileInfo.Length / 1024.0:F1} KB" : $"{num2:F2} MB");
					FilteredFilesList.Add(new FolderFileItem
					{
						STT = num++,
						Name = fileName,
						FullPath = text,
						Extension = text2.ToUpper(),
						SizeString = sizeString,
						LastModifiedString = fileInfo.LastWriteTime.ToString("dd/MM/yyyy HH:mm")
					});
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void VNPLm37tLWR()
	{
		if (SelectedFile == null)
		{
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = SelectedFile.FullPath,
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Không thể mở tệp: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void OvHLmZWL7Te()
	{
		if (SelectedFile == null)
		{
			return;
		}
		try
		{
			if (Directory.Exists(Path.GetDirectoryName(SelectedFile.FullPath)))
			{
				Process.Start(new ProcessStartInfo
				{
					FileName = "explorer.exe",
					Arguments = "/select,\"" + SelectedFile.FullPath + "\"",
					UseShellExecute = true
				});
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Không thể mở thư mục chứa: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void vZmLmPgZsk6()
	{
		if (SelectedFile == null)
		{
			return;
		}
		string name = SelectedFile.Name;
		string text = GtOLmvLURe9("Nhập tên mới cho tệp tin (bao gồm cả đuôi tệp):", "Đổi tên tệp", name);
		if (string.IsNullOrWhiteSpace(text) || text == name)
		{
			return;
		}
		try
		{
			string fullPath = SelectedFile.FullPath;
			string text2 = Path.Combine(Path.GetDirectoryName(fullPath), text);
			if (File.Exists(text2))
			{
				System.Windows.MessageBox.Show("Tên tệp này đã tồn tại trong thư mục!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			File.Move(fullPath, text2);
			AsrLmTrDlbc();
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Lỗi đổi tên: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void uZBLmRajQna()
	{
		if (SelectedFile == null || System.Windows.MessageBox.Show("Bạn có chắc chắn muốn xóa VĨNH VIỄN tệp tin này không?\n" + SelectedFile.Name, "Xác nhận xóa file", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			File.Delete(SelectedFile.FullPath);
			AsrLmTrDlbc();
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Lỗi xóa tệp: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void iQ7LmJbDY8n()
	{
		if (SelectedRealNode == null)
		{
			System.Windows.MessageBox.Show("Vui lòng chọn một thư mục trên cây thư mục thực tế!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		string text = GtOLmvLURe9("Nhập loại file cần tạo (excel, word, txt):", "Tạo tệp tin mẫu trống", "excel");
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		try
		{
			string text2 = "TaiLieuMau";
			string text3 = ".txt";
			if (text.ToLower().Contains("excel") || text.ToLower() == "xlsx")
			{
				text2 = "BangTinhMau";
				text3 = ".xlsx";
			}
			else if (text.ToLower().Contains("word") || text.ToLower() == "docx")
			{
				text2 = "BaoCaoMau";
				text3 = ".docx";
			}
			string path = Path.Combine(SelectedRealNode.FullPath, text2 + text3);
			int num = 1;
			while (File.Exists(path))
			{
				path = Path.Combine(SelectedRealNode.FullPath, $"{text2}_{num++}{text3}");
			}
			if (!(text3 == ".xlsx"))
			{
				if (text3 == ".docx")
				{
					File.WriteAllBytes(path, new byte[0]);
				}
				else
				{
					File.WriteAllText(path, string.Empty);
				}
			}
			else
			{
				File.WriteAllBytes(path, new byte[0]);
			}
			AsrLmTrDlbc();
			System.Windows.MessageBox.Show("Đã tạo tệp tin mẫu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Lỗi tạo file mẫu: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void X52LmD5O4dd()
	{
		if (string.IsNullOrWhiteSpace(SelectedRootPath) || !Directory.Exists(SelectedRootPath))
		{
			return;
		}
		try
		{
			string[] files = Directory.GetFiles(SelectedRootPath);
			if (files.Length == 0)
			{
				System.Windows.MessageBox.Show("Không phát hiện tệp tin nào ở thư mục gốc cần phân loại!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			int num = 0;
			List<string> list = new List<string>();
			string[] array = files;
			foreach (string text in array)
			{
				string text2 = Path.GetExtension(text).ToLower();
				string fileName = Path.GetFileName(text);
				string text3 = string.Empty;
				switch (text2)
				{
				case ".edb":
				case ".fdb":
				case ".rtd":
					text3 = r7gLmbsobTn("01_ETABS") ?? r7gLmbsobTn("02_SAFE") ?? r7gLmbsobTn("03_Robot") ?? r7gLmbsobTn("02_Tinh_Toan") ?? r7gLmbsobTn("02_File_Tinh_Toan");
					break;
				case ".dwg":
					text3 = r7gLmbsobTn("Ban_Ve_CAD") ?? r7gLmbsobTn("02_Ban_Ve_DWG") ?? r7gLmbsobTn("DWG_Ban_Giao");
					break;
				case ".pdf":
					text3 = r7gLmbsobTn("Ban_Ve_PDF") ?? r7gLmbsobTn("01_Ban_Ve_PDF") ?? r7gLmbsobTn("PDF_In_An") ?? r7gLmbsobTn("05_Ban_Giao");
					break;
				case ".rvt":
				case ".rfa":
					text3 = r7gLmbsobTn("Model_KC") ?? r7gLmbsobTn("03_Model_Revit") ?? r7gLmbsobTn("01_Revit_Central");
					break;
				case ".xlsx":
				case ".xls":
				case ".docx":
				case ".doc":
					text3 = r7gLmbsobTn("04_Excel_Mathcad") ?? r7gLmbsobTn("05_Thuyet_Minh") ?? r7gLmbsobTn("Excel_Thuyet_Minh") ?? r7gLmbsobTn("02_Tinh_Toan") ?? r7gLmbsobTn("03_Excel_Mathcad");
					break;
				}
				if (!string.IsNullOrEmpty(text3) && Directory.Exists(text3))
				{
					string text4 = Path.Combine(text3, fileName);
					if (File.Exists(text4))
					{
						string path = $"{Path.GetFileNameWithoutExtension(fileName)}_Classified_{DateTime.Now:yyyyMMddHHmmss}{text2}";
						text4 = Path.Combine(text3, path);
					}
					File.Move(text, text4);
					num++;
					list.Add("- " + fileName + " -> " + Path.GetFileName(text3));
				}
			}
			if (num <= 0)
			{
				System.Windows.MessageBox.Show("Đã quét nhưng không tìm thấy vị trí chuẩn tương ứng cho các tệp gốc!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			string value = string.Join("\n", list);
			System.Windows.MessageBox.Show($"Đã phân loại tự động thành công {num} tệp tin:\n\n{value}", "Kết quả", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			z7NLmNHpo3i();
			AsrLmTrDlbc();
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Lỗi phân loại thông minh: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private string r7gLmbsobTn(string string_2)
	{
		if (string.IsNullOrWhiteSpace(SelectedRootPath) || !Directory.Exists(SelectedRootPath))
		{
			return null;
		}
		string[] directories = Directory.GetDirectories(SelectedRootPath, string_2, SearchOption.AllDirectories);
		if (directories.Length != 0)
		{
			return directories[0];
		}
		return null;
	}

	private string GtOLmvLURe9(string string_2, string string_3, string string_4)
	{
		BaseWindow jTtPR2e04MC = new BaseWindow
		{
			Title = string_3,
			Width = 400.0,
			Height = 200.0,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			ResizeMode = ResizeMode.NoResize,
			ShowInTaskbar = false
		};
		System.Windows.Controls.Grid grid = new System.Windows.Controls.Grid
		{
			Margin = new Thickness(10.0)
		};
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(6.0)
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(10.0)
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		TextBlock element = new TextBlock
		{
			Text = string_2,
			TextWrapping = TextWrapping.Wrap
		};
		System.Windows.Controls.Grid.SetRow(element, 0);
		System.Windows.Controls.TextBox textBox = new System.Windows.Controls.TextBox
		{
			Text = string_4
		};
		System.Windows.Controls.Grid.SetRow(textBox, 2);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Right
		};
		System.Windows.Controls.Grid.SetRow(stackPanel, 4);
		System.Windows.Controls.Button button = new System.Windows.Controls.Button
		{
			Content = "Đồng ý",
			Width = 80.0,
			Height = 28.0,
			Margin = new Thickness(0.0, 0.0, 5.0, 0.0),
			IsDefault = true
		};
		System.Windows.Controls.Button button2 = new System.Windows.Controls.Button
		{
			Content = "Hủy bỏ",
			Width = 80.0,
			Height = 28.0,
			IsCancel = true
		};
		button.Click += (object sender, RoutedEventArgs e) =>
		{
			jTtPR2e04MC.DialogResult = true;
			jTtPR2e04MC.Close();
		};
		button2.Click += (object sender, RoutedEventArgs e) =>
		{
			jTtPR2e04MC.DialogResult = false;
			jTtPR2e04MC.Close();
		};
		stackPanel.Children.Add(button);
		stackPanel.Children.Add(button2);
		grid.Children.Add(element);
		grid.Children.Add(textBox);
		grid.Children.Add(stackPanel);
		jTtPR2e04MC.Content = grid;
		if (jTtPR2e04MC.ShowDialog() != true)
		{
			return string.Empty;
		}
		return textBox.Text;
	}

	public void LMWLmBQRiDs()
	{
		qlTLmLjjwSs();
		bool flag = false;
		try
		{
			if (Directory.Exists(SelectedRootPath) && Directory.GetDirectories(SelectedRootPath).Length != 0)
			{
				flag = true;
			}
		}
		catch
		{
		}
		if (!flag)
		{
			IsCreateMode = true;
		}
		else
		{
			IsManageMode = true;
		}
	}

	private void OynLmG459GV()
	{
		if (SelectedNode == null)
		{
			return;
		}
		string text = vTpLmM0cgIH(SelectedNode, SelectedRootPath);
		try
		{
			System.Windows.Clipboard.SetText(text);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Lỗi sao chép: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void FVBLmhOkoE3()
	{
		if (SelectedFile != null)
		{
			try
			{
				System.Windows.Clipboard.SetText(SelectedFile.FullPath);
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show("Lỗi sao chép: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private void qTKLmwREIN9()
	{
		if (SelectedRealNode != null)
		{
			try
			{
				System.Windows.Clipboard.SetText(SelectedRealNode.FullPath);
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show("Lỗi sao chép: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	[CompilerGenerated]
	private void AasLmQRUnWw(object object_2)
	{
		f1CLms6IJAk();
	}

	[CompilerGenerated]
	private void iR6Lm6CtDE6(object object_2)
	{
		AFILmCaT88F();
	}

	[CompilerGenerated]
	private void vXhLmr82M65(object object_2)
	{
		ErPLmikXd87();
	}

	[CompilerGenerated]
	private void MGxLmXLlBZU(object object_2)
	{
		M1HLmekRYjn();
	}

	[CompilerGenerated]
	private void yQfLm0UyC3H(object object_2)
	{
		p8yLmlN09lW();
	}

	[CompilerGenerated]
	private bool fe1Lm2iHSHc(object object_2)
	{
		return SelectedNode != null;
	}

	[CompilerGenerated]
	private void odtLmfO66qM(object object_2)
	{
		hODLm9vZ0Hj();
	}

	[CompilerGenerated]
	private bool m7TLmIKNBjS(object object_2)
	{
		return SelectedNode != null;
	}

	[CompilerGenerated]
	private void I0cLmylhdAc(object object_2)
	{
		PmSLmxNeVHE();
	}

	[CompilerGenerated]
	private bool zBxLmS2MdxJ(object object_2)
	{
		return SelectedNode != null;
	}

	[CompilerGenerated]
	private void n6KLmWLhWXS(object object_2)
	{
		N1fLmj4cuH6();
	}

	[CompilerGenerated]
	private bool GIoLm8TgDV3(object object_2)
	{
		return SelectedNode != null;
	}

	[CompilerGenerated]
	private void CY5Lm5L613q(object object_2)
	{
		VNPLm37tLWR();
	}

	[CompilerGenerated]
	private bool IsZLmuXBkP8(object object_2)
	{
		return SelectedFile != null;
	}

	[CompilerGenerated]
	private void xX3Lm1njfp7(object object_2)
	{
		OvHLmZWL7Te();
	}

	[CompilerGenerated]
	private bool aEaLm79OhoA(object object_2)
	{
		return SelectedFile != null;
	}

	[CompilerGenerated]
	private void LtMLmOEwIZA(object object_2)
	{
		vZmLmPgZsk6();
	}

	[CompilerGenerated]
	private bool Y87LmqGe8yb(object object_2)
	{
		return SelectedFile != null;
	}

	[CompilerGenerated]
	private void KZ9LmgoDBJp(object object_2)
	{
		uZBLmRajQna();
	}

	[CompilerGenerated]
	private bool QdgLmaGtvc8(object object_2)
	{
		return SelectedFile != null;
	}

	[CompilerGenerated]
	private void F1TLmK143Op(object object_2)
	{
		X52LmD5O4dd();
	}

	[CompilerGenerated]
	private void GwSLmE8oInf(object object_2)
	{
		iQ7LmJbDY8n();
	}

	[CompilerGenerated]
	private void rRTLm4Y8kiZ(object object_2)
	{
		OynLmG459GV();
	}

	[CompilerGenerated]
	private bool zCwLmoxsejp(object object_2)
	{
		return SelectedNode != null;
	}

	[CompilerGenerated]
	private void ULCLmkgQEUR(object object_2)
	{
		FVBLmhOkoE3();
	}

	[CompilerGenerated]
	private bool oaKLmAb06S2(object object_2)
	{
		return SelectedFile != null;
	}

	[CompilerGenerated]
	private void AGOLmFMa7pi(object object_2)
	{
		qTKLmwREIN9();
	}

	[CompilerGenerated]
	private bool ItELmYkRwRT(object object_2)
	{
		return SelectedRealNode != null;
	}

	[CompilerGenerated]
	internal static void BR0LmplZcEY(FolderTreeNode folderTreeNode_1, string string_2)
	{
		if (!folderTreeNode_1.IsSelected)
		{
			return;
		}
		string text = Path.Combine(string_2, folderTreeNode_1.Name);
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
			string path = Path.Combine(text, "README.md");
			string contents = $"# {folderTreeNode_1.Name}\n\nMô tả: {folderTreeNode_1.Description}\n\nThư mục này được tạo tự động bởi HT Structural.";
			File.WriteAllText(path, contents, Encoding.UTF8);
		}
		foreach (FolderTreeNode child in folderTreeNode_1.Children)
		{
			BR0LmplZcEY(child, text);
		}
	}

	[CompilerGenerated]
	internal static List<FolderTemplateNode> wqmLmtoZR22(IEnumerable<FolderTreeNode> ienumerable_0)
	{
		List<FolderTemplateNode> list = new List<FolderTemplateNode>();
		foreach (FolderTreeNode item2 in ienumerable_0)
		{
			FolderTemplateNode item = new FolderTemplateNode(item2.Name, item2.Description)
			{
				Children = wqmLmtoZR22(item2.Children)
			};
			list.Add(item);
		}
		return list;
	}

	[CompilerGenerated]
	internal static bool iDFLmzW2HBt(IEnumerable<FolderTreeNode> ienumerable_0, object object_2, List<string> list_1)
	{
		foreach (FolderTreeNode item in ienumerable_0)
		{
			list_1.Add(item.Name);
			if (item != object_2)
			{
				if (!iDFLmzW2HBt(item.Children, object_2, list_1))
				{
					list_1.RemoveAt(list_1.Count - 1);
					continue;
				}
				return true;
			}
			return true;
		}
		return false;
	}

	internal static bool FV3KspwfWUfVEAqhAhMH()
	{
		return tSdgjwwfS2xdyUMXiHjT == null;
	}
}
