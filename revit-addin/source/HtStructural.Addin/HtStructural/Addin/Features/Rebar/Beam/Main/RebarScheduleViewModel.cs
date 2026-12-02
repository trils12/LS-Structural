using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

using DataGrid = System.Windows.Controls.DataGrid;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class RebarScheduleViewModel : INotifyPropertyChanged
{
	private readonly List<RebarScheduleRowItem> WHOs381TCBC = new List<RebarScheduleRowItem>();

	private bool tVxs35vLhrx;

	[CompilerGenerated]
	private readonly ObservableCollection<RebarScheduleRowItem> DVSs3uSCtEV = new ObservableCollection<RebarScheduleRowItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<RebarDiameterSummaryItem> fd0s31youbA = new ObservableCollection<RebarDiameterSummaryItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<RebarComponentExportItem> G1Zs37Irdf0 = new ObservableCollection<RebarComponentExportItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> gsds3ObTTej = new ObservableCollection<string> { "Tất cả" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> tbxs3q7CAOl = new ObservableCollection<string> { "Tất cả" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> uUfs3gYvYbb = new ObservableCollection<string> { "Tất cả" };

	[CompilerGenerated]
	private readonly ObservableCollection<int> wNYs3a8RsDN = new ObservableCollection<int> { 1, 5, 10, 20, 30, 50 };

	[CompilerGenerated]
	private readonly ObservableCollection<string> ADos3KO5eAS = new ObservableCollection<string>
	{
		"01", "02", "03", "04", "05", "06", "07", "09", "10", "11",
		"12", "16", "22", "CS", "CL", "T3", "SP", "KXD"
	};

	[CompilerGenerated]
	private Action nRIs3EvSXwr;

	[CompilerGenerated]
	private Action<IReadOnlyList<RebarScheduleRowItem>> W8hs344UbwK;

	[CompilerGenerated]
	private Action P3ws3oEF6GI;

	[CompilerGenerated]
	private Action<Window> vP5s3kUO7o4;

	[CompilerGenerated]
	private Action<Window, ScheduleExportRequest> Icjs3AwIcET;

	[CompilerGenerated]
	private Action xjNs3F83O0G;

	private bool Kwws3Y5NPlY = true;

	private bool n9bs3do2UrQ = true;

	private string CMus3prgBVw = "Đã chọn: 0/0 cấu kiện";

	private RebarScheduleRowItem v3Qs3tmNYEg;

	private string qNYs3zl2JSN = "Tất cả";

	private string qCtsZVosy5K = "Tất cả";

	private string J0isZnpy7aj = "Tất cả";

	private string JacsZsMrc2k = "";

	private double KN5sZHDiZ7T = 3.0;

	private double Yo9sZUkV4Kj = 22.0;

	private double itasZLH8VKe = 300.0;

	private double wbNsZCset5V = 180.0;

	private string UPqsZi1jrwx = "#0000FF";

	private string BE0sZeXbNR3 = "#000000";

	private int bKmsZlZ755C = 5;

	private bool D3psZMsRlVO = true;

	private double fsUsZ9kcUkh = 100.0;

	private bool Lv5sZxWPDZ5 = true;

	private bool wu5sZmitXGj = true;

	private bool el5sZj6APq0 = true;

	private bool NCBsZNL4dtO;

	private bool CarsZciwAh4;

	private string X9ksZTVRvyg = "BẢNG THỐNG KÊ CỐT THÉP";

	private string erfsZ3u823X = "TỔNG CỘNG KHỐI LƯỢNG THÉP";

	private string F0vsZZ1rS52 = "Bang_Thong_Ke_Thep_2D.xlsx";

	private string dntsZPubwL6 = "";

	private string I8dsZRwBwTB = "Sẵn sàng xem trước và xuất Excel.";

	private double k4gsZJvUfj7;

	private double JDfsZDiYSxs;

	[CompilerGenerated]
	private readonly ICommand RocsZbHd1Ix;

	[CompilerGenerated]
	private readonly ICommand cqFsZvAXjuT;

	[CompilerGenerated]
	private readonly ICommand eAvsZBqK5cr;

	[CompilerGenerated]
	private readonly ICommand xSjsZGcmLvQ;

	[CompilerGenerated]
	private readonly ICommand V7asZh4duWf;

	[CompilerGenerated]
	private readonly ICommand huKsZwhQXbH;

	[CompilerGenerated]
	private readonly ICommand dQVsZQGaQQr;

	[CompilerGenerated]
	private readonly ICommand KvDsZ6rjQMs;

	[CompilerGenerated]
	private readonly ICommand teQsZrMyNHT;

	[CompilerGenerated]
	private readonly ICommand nDMsZXkC4AW;

	[CompilerGenerated]
	private readonly ICommand rJDsZ0ZE48d;

	[CompilerGenerated]
	private readonly ICommand HJfsZ2MeIEO;

	[CompilerGenerated]
	private readonly ICommand zGFsZfCupWG;

	[CompilerGenerated]
	private readonly ICommand X0vsZItq0rX;

	[CompilerGenerated]
	private readonly ICommand J7ssZynDVVW;

	[CompilerGenerated]
	private readonly ICommand xqfsZSy3ABe;

	[CompilerGenerated]
	private readonly ICommand E5SsZWlFYsS;

	private static object qpMp52wiubGtHVglfO6c;

	public IReadOnlyList<RebarScheduleRowItem> AllRows => WHOs381TCBC;

	public ObservableCollection<RebarScheduleRowItem> FilteredRows
	{
		[CompilerGenerated]
		get
		{
			return DVSs3uSCtEV;
		}
	}

	public ObservableCollection<RebarDiameterSummaryItem> DiameterSummaryItems
	{
		[CompilerGenerated]
		get
		{
			return fd0s31youbA;
		}
	}

	public ObservableCollection<RebarComponentExportItem> ComponentExportItems
	{
		[CompilerGenerated]
		get
		{
			return G1Zs37Irdf0;
		}
	}

	public ObservableCollection<string> CompFilterOptions
	{
		[CompilerGenerated]
		get
		{
			return gsds3ObTTej;
		}
	}

	public ObservableCollection<string> StoryFilterOptions
	{
		[CompilerGenerated]
		get
		{
			return tbxs3q7CAOl;
		}
	}

	public ObservableCollection<string> DiaFilterOptions
	{
		[CompilerGenerated]
		get
		{
			return uUfs3gYvYbb;
		}
	}

	public ObservableCollection<int> RoundFactors
	{
		[CompilerGenerated]
		get
		{
			return wNYs3a8RsDN;
		}
	}

	public ObservableCollection<string> ShapeCodeOptions
	{
		[CompilerGenerated]
		get
		{
			return ADos3KO5eAS;
		}
	}

	public Action RefreshFromDrawingRequested
	{
		[CompilerGenerated]
		get
		{
			return nRIs3EvSXwr;
		}
		[CompilerGenerated]
		set
		{
			nRIs3EvSXwr = value;
		}
	}

	public Action<IReadOnlyList<RebarScheduleRowItem>> OverridesChanged
	{
		[CompilerGenerated]
		get
		{
			return W8hs344UbwK;
		}
		[CompilerGenerated]
		set
		{
			W8hs344UbwK = value;
		}
	}

	public Action ResetOverridesRequested
	{
		[CompilerGenerated]
		get
		{
			return P3ws3oEF6GI;
		}
		[CompilerGenerated]
		set
		{
			P3ws3oEF6GI = value;
		}
	}

	public Action<Window> UpdateRevitScheduleSheetsRequested
	{
		[CompilerGenerated]
		get
		{
			return vP5s3kUO7o4;
		}
		[CompilerGenerated]
		set
		{
			vP5s3kUO7o4 = value;
		}
	}

	public Action<Window, ScheduleExportRequest> ExportRevitScheduleRequested
	{
		[CompilerGenerated]
		get
		{
			return Icjs3AwIcET;
		}
		[CompilerGenerated]
		set
		{
			Icjs3AwIcET = value;
		}
	}

	public Action UpdateCadScheduleRequested
	{
		[CompilerGenerated]
		get
		{
			return xjNs3F83O0G;
		}
		[CompilerGenerated]
		set
		{
			xjNs3F83O0G = value;
		}
	}

	public bool IsPerComponentScheduleMode
	{
		get
		{
			return Kwws3Y5NPlY;
		}
		set
		{
			if (Kwws3Y5NPlY != value)
			{
				Kwws3Y5NPlY = value;
				uJ0sTYbgMm9("IsPerComponentScheduleMode");
				uJ0sTYbgMm9("IsCombinedScheduleMode");
				zaes3iJK8CK();
			}
		}
	}

	public bool IsCombinedScheduleMode
	{
		get
		{
			return !Kwws3Y5NPlY;
		}
		set
		{
			IsPerComponentScheduleMode = !value;
		}
	}

	public bool IsScheduleViewOnly
	{
		get
		{
			return n9bs3do2UrQ;
		}
		set
		{
			if (n9bs3do2UrQ != value)
			{
				n9bs3do2UrQ = value;
				uJ0sTYbgMm9("IsScheduleViewOnly");
				uJ0sTYbgMm9("IsSchedulePlaceOnSheet");
				zaes3iJK8CK();
			}
		}
	}

	public bool IsSchedulePlaceOnSheet
	{
		get
		{
			return !n9bs3do2UrQ;
		}
		set
		{
			IsScheduleViewOnly = !value;
		}
	}

	public string ComponentSelectionSummary
	{
		get
		{
			return CMus3prgBVw;
		}
		set
		{
			CMus3prgBVw = value ?? "";
			uJ0sTYbgMm9("ComponentSelectionSummary");
		}
	}

	public RebarScheduleRowItem SelectedRow
	{
		get
		{
			return v3Qs3tmNYEg;
		}
		set
		{
			if (v3Qs3tmNYEg != value)
			{
				v3Qs3tmNYEg = value;
				uJ0sTYbgMm9("SelectedRow");
			}
		}
	}

	public string SelectedCompFilter
	{
		get
		{
			return qNYs3zl2JSN;
		}
		set
		{
			if (qNYs3zl2JSN != value)
			{
				qNYs3zl2JSN = value ?? "Tất cả";
				uJ0sTYbgMm9("SelectedCompFilter");
				HIks3xuD9fG();
			}
		}
	}

	public string SelectedStoryFilter
	{
		get
		{
			return qCtsZVosy5K;
		}
		set
		{
			if (qCtsZVosy5K != value)
			{
				qCtsZVosy5K = value ?? "Tất cả";
				uJ0sTYbgMm9("SelectedStoryFilter");
				HIks3xuD9fG();
			}
		}
	}

	public string SelectedDiaFilter
	{
		get
		{
			return J0isZnpy7aj;
		}
		set
		{
			if (J0isZnpy7aj != value)
			{
				J0isZnpy7aj = value ?? "Tất cả";
				uJ0sTYbgMm9("SelectedDiaFilter");
				HIks3xuD9fG();
			}
		}
	}

	public string BarMarkFilterText
	{
		get
		{
			return JacsZsMrc2k;
		}
		set
		{
			if (JacsZsMrc2k != value)
			{
				JacsZsMrc2k = value ?? "";
				uJ0sTYbgMm9("BarMarkFilterText");
				HIks3xuD9fG();
			}
		}
	}

	public double StrokeWidth
	{
		get
		{
			return KN5sZHDiZ7T;
		}
		set
		{
			double num = Math.Max(1.0, Math.Min(16.0, value));
			if (Math.Abs(KN5sZHDiZ7T - num) > 0.01)
			{
				KN5sZHDiZ7T = num;
				uJ0sTYbgMm9("StrokeWidth");
				YdSs39BatEB();
			}
		}
	}

	public double FontSize
	{
		get
		{
			return Yo9sZUkV4Kj;
		}
		set
		{
			double num = Math.Max(8.0, Math.Min(80.0, value));
			if (Math.Abs(Yo9sZUkV4Kj - num) > 0.01)
			{
				Yo9sZUkV4Kj = num;
				uJ0sTYbgMm9("FontSize");
				YdSs39BatEB();
			}
		}
	}

	public double ImageWidth
	{
		get
		{
			return itasZLH8VKe;
		}
		set
		{
			double num = Math.Max(120.0, Math.Min(800.0, value));
			if (Math.Abs(itasZLH8VKe - num) > 0.1)
			{
				itasZLH8VKe = num;
				uJ0sTYbgMm9("ImageWidth");
				YdSs39BatEB();
			}
		}
	}

	public double ImageHeight
	{
		get
		{
			return wbNsZCset5V;
		}
		set
		{
			double num = Math.Max(70.0, Math.Min(500.0, value));
			if (Math.Abs(wbNsZCset5V - num) > 0.1)
			{
				wbNsZCset5V = num;
				uJ0sTYbgMm9("ImageHeight");
				YdSs39BatEB();
			}
		}
	}

	public string SelectedLineColor
	{
		get
		{
			return UPqsZi1jrwx;
		}
		set
		{
			if (UPqsZi1jrwx != value)
			{
				UPqsZi1jrwx = (string.IsNullOrWhiteSpace(value) ? "#0000FF" : value.Trim());
				uJ0sTYbgMm9("SelectedLineColor");
				uJ0sTYbgMm9("LineColorBrush");
				YdSs39BatEB();
			}
		}
	}

	public System.Windows.Media.Brush LineColorBrush
	{
		get
		{
			try
			{
				SolidColorBrush solidColorBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(UPqsZi1jrwx));
				((Freezable)solidColorBrush).Freeze();
				return solidColorBrush;
			}
			catch
			{
				return System.Windows.Media.Brushes.Blue;
			}
		}
	}

	public string SelectedTextColor
	{
		get
		{
			return BE0sZeXbNR3;
		}
		set
		{
			if (BE0sZeXbNR3 != value)
			{
				BE0sZeXbNR3 = (string.IsNullOrWhiteSpace(value) ? "#000000" : value.Trim());
				uJ0sTYbgMm9("SelectedTextColor");
				uJ0sTYbgMm9("TextColorBrush");
				YdSs39BatEB();
			}
		}
	}

	public System.Windows.Media.Brush TextColorBrush
	{
		get
		{
			try
			{
				SolidColorBrush solidColorBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(BE0sZeXbNR3));
				((Freezable)solidColorBrush).Freeze();
				return solidColorBrush;
			}
			catch
			{
				return System.Windows.Media.Brushes.Black;
			}
		}
	}

	public int SelectedRoundFactor
	{
		get
		{
			return bKmsZlZ755C;
		}
		set
		{
			int num = Math.Max(1, value);
			if (bKmsZlZ755C != num)
			{
				bKmsZlZ755C = num;
				uJ0sTYbgMm9("SelectedRoundFactor");
				YdSs39BatEB();
			}
		}
	}

	public bool IncludeHooks
	{
		get
		{
			return D3psZMsRlVO;
		}
		set
		{
			if (D3psZMsRlVO != value)
			{
				D3psZMsRlVO = value;
				uJ0sTYbgMm9("IncludeHooks");
				YdSs39BatEB();
			}
		}
	}

	public double RowHeight
	{
		get
		{
			return fsUsZ9kcUkh;
		}
		set
		{
			double num = Math.Max(45.0, Math.Min(300.0, value));
			if (Math.Abs(fsUsZ9kcUkh - num) > 0.5)
			{
				fsUsZ9kcUkh = num;
				uJ0sTYbgMm9("RowHeight");
			}
		}
	}

	public bool MergeComponentCells
	{
		get
		{
			return Lv5sZxWPDZ5;
		}
		set
		{
			Lv5sZxWPDZ5 = value;
			uJ0sTYbgMm9("MergeComponentCells");
		}
	}

	public bool IncludeDiameterSummary
	{
		get
		{
			return wu5sZmitXGj;
		}
		set
		{
			wu5sZmitXGj = value;
			uJ0sTYbgMm9("IncludeDiameterSummary");
		}
	}

	public bool IncludeBoqSummary
	{
		get
		{
			return el5sZj6APq0;
		}
		set
		{
			el5sZj6APq0 = value;
			uJ0sTYbgMm9("IncludeBoqSummary");
		}
	}

	public bool PerCompIncludeDiameterSummary
	{
		get
		{
			return NCBsZNL4dtO;
		}
		set
		{
			if (NCBsZNL4dtO != value)
			{
				NCBsZNL4dtO = value;
				uJ0sTYbgMm9("PerCompIncludeDiameterSummary");
			}
		}
	}

	public bool PerCompIncludeBoqSummary
	{
		get
		{
			return CarsZciwAh4;
		}
		set
		{
			if (CarsZciwAh4 != value)
			{
				CarsZciwAh4 = value;
				uJ0sTYbgMm9("PerCompIncludeBoqSummary");
			}
		}
	}

	public string SheetTitle
	{
		get
		{
			return X9ksZTVRvyg;
		}
		set
		{
			X9ksZTVRvyg = value ?? "";
			uJ0sTYbgMm9("SheetTitle");
		}
	}

	public string GrandTotalLabel
	{
		get
		{
			return erfsZ3u823X;
		}
		set
		{
			erfsZ3u823X = value ?? "";
			uJ0sTYbgMm9("GrandTotalLabel");
		}
	}

	public string DefaultFileName
	{
		get
		{
			return F0vsZZ1rS52;
		}
		set
		{
			F0vsZZ1rS52 = value ?? "Bang_Thong_Ke_Thep_2D.xlsx";
			uJ0sTYbgMm9("DefaultFileName");
		}
	}

	public string SaveSvgDirectory
	{
		get
		{
			return dntsZPubwL6;
		}
		set
		{
			dntsZPubwL6 = value ?? "";
			uJ0sTYbgMm9("SaveSvgDirectory");
		}
	}

	public string StatusMessage
	{
		get
		{
			return I8dsZRwBwTB;
		}
		set
		{
			I8dsZRwBwTB = value ?? "";
			uJ0sTYbgMm9("StatusMessage");
		}
	}

	public double GrandTotalLengthM
	{
		get
		{
			return k4gsZJvUfj7;
		}
		set
		{
			k4gsZJvUfj7 = value;
			uJ0sTYbgMm9("GrandTotalLengthM");
		}
	}

	public double GrandTotalWeightKg
	{
		get
		{
			return JDfsZDiYSxs;
		}
		set
		{
			JDfsZDiYSxs = value;
			uJ0sTYbgMm9("GrandTotalWeightKg");
		}
	}

	public ICommand RefreshFromDrawingCommand
	{
		[CompilerGenerated]
		get
		{
			return RocsZbHd1Ix;
		}
	}

	public ICommand SelectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return cqFsZvAXjuT;
		}
	}

	public ICommand DeselectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return eAvsZBqK5cr;
		}
	}

	public ICommand CheckAllComponentsCommand
	{
		[CompilerGenerated]
		get
		{
			return xSjsZGcmLvQ;
		}
	}

	public ICommand UncheckAllComponentsCommand
	{
		[CompilerGenerated]
		get
		{
			return V7asZh4duWf;
		}
	}

	public ICommand ExportRevitScheduleDraftingCommand
	{
		[CompilerGenerated]
		get
		{
			return huKsZwhQXbH;
		}
	}

	public ICommand AddCustomRowCommand
	{
		[CompilerGenerated]
		get
		{
			return dQVsZQGaQQr;
		}
	}

	public ICommand RemoveSelectedRowCommand
	{
		[CompilerGenerated]
		get
		{
			return KvDsZ6rjQMs;
		}
	}

	public ICommand ToggleLockSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return teQsZrMyNHT;
		}
	}

	public ICommand ResetOverridesCommand
	{
		[CompilerGenerated]
		get
		{
			return nDMsZXkC4AW;
		}
	}

	public ICommand UpdateRevitScheduleSheetsCommand
	{
		[CompilerGenerated]
		get
		{
			return rJDsZ0ZE48d;
		}
	}

	public ICommand UpdateCadScheduleCommand
	{
		[CompilerGenerated]
		get
		{
			return HJfsZ2MeIEO;
		}
	}

	public ICommand SelectLineColorCommand
	{
		[CompilerGenerated]
		get
		{
			return zGFsZfCupWG;
		}
	}

	public ICommand SelectTextColorCommand
	{
		[CompilerGenerated]
		get
		{
			return X0vsZItq0rX;
		}
	}

	public ICommand SelectFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return J7ssZynDVVW;
		}
	}

	public ICommand ExportSvgPngFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return xqfsZSy3ABe;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return E5SsZWlFYsS;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void uJ0sTYbgMm9([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	public RebarScheduleViewModel(string string_12 = "BẢNG THỐNG KÊ CỐT THÉP", string string_13 = "TỔNG CỘNG KHỐI LƯỢNG THÉP", string string_14 = "Bang_Thong_Ke_Thep_2D.xlsx")
	{
		X9ksZTVRvyg = string_12;
		erfsZ3u823X = string_13;
		F0vsZZ1rS52 = string_14;
		dntsZPubwL6 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "AnhThep2D");
		RocsZbHd1Ix = new BeamRelayCommand((object object_1) =>
		{
			RefreshFromDrawingRequested?.Invoke();
		});
		cqFsZvAXjuT = new BeamRelayCommand((object object_1) =>
		{
			Yn2s3nOVTQh(bool_8: true);
		});
		eAvsZBqK5cr = new BeamRelayCommand((object object_1) =>
		{
			Yn2s3nOVTQh(bool_8: false);
		});
		xSjsZGcmLvQ = new BeamRelayCommand((object object_1) =>
		{
			EqDs3CgT8TS(bool_8: true);
		});
		V7asZh4duWf = new BeamRelayCommand((object object_1) =>
		{
			EqDs3CgT8TS(bool_8: false);
		});
		huKsZwhQXbH = new BeamRelayCommand((object object_1) =>
		{
			JR4s3e6Y6V4(object_1 as Window);
		});
		dQVsZQGaQQr = new BeamRelayCommand((object object_1) =>
		{
			laZs3somItZ();
		});
		KvDsZ6rjQMs = new BeamRelayCommand((object object_1) =>
		{
			sMrs3HOxmNj();
		});
		teQsZrMyNHT = new BeamRelayCommand((object object_1) =>
		{
			sKxs3Uq3k2j();
		});
		nDMsZXkC4AW = new BeamRelayCommand((object object_1) =>
		{
			hdas3LbQvP4();
		});
		rJDsZ0ZE48d = new BeamRelayCommand((object object_1) =>
		{
			JR4s3e6Y6V4(object_1 as Window);
		});
		HJfsZ2MeIEO = new BeamRelayCommand((object object_1) =>
		{
			pNfs3lBxkAl();
		});
		zGFsZfCupWG = new BeamRelayCommand((object object_1) =>
		{
			veTs3NeTYsf(SelectedLineColor, (string selectedLineColor) =>
			{
				SelectedLineColor = selectedLineColor;
			});
		});
		X0vsZItq0rX = new BeamRelayCommand((object object_1) =>
		{
			veTs3NeTYsf(SelectedTextColor, (string selectedTextColor) =>
			{
				SelectedTextColor = selectedTextColor;
			});
		});
		J7ssZynDVVW = new BeamRelayCommand((object object_1) =>
		{
			tups3c45XZD();
		});
		xqfsZSy3ABe = new BeamRelayCommand((object object_1) =>
		{
			KPxs33CtjJo();
		});
		E5SsZWlFYsS = new BeamRelayCommand((object object_1) =>
		{
			tA9s3Pxm9Ac(object_1 as Window);
		});
	}

	public RebarScheduleRenderOptions pDWsTdPtrwr()
	{
		return new RebarScheduleRenderOptions
		{
			StrokeWidth = StrokeWidth,
			FontSize = FontSize,
			ImageWidth = ImageWidth,
			ImageHeight = ImageHeight,
			LineColorHex = SelectedLineColor,
			TextColorHex = SelectedTextColor,
			RoundFactor = SelectedRoundFactor,
			IncludeHooks = IncludeHooks,
			RowHeight = RowHeight,
			MergeComponentCells = MergeComponentCells,
			IncludeDiameterSummary = IncludeDiameterSummary,
			IncludeBoqSummary = IncludeBoqSummary,
			SheetTitle = SheetTitle,
			GrandTotalLabel = GrandTotalLabel,
			DefaultFileName = DefaultFileName,
			SaveSvgDirectory = SaveSvgDirectory
		};
	}

	public RebarScheduleRenderOptions RnusTpM20JA()
	{
		RebarScheduleRenderOptions yUQQUjscqjPVaXfUyni9 = pDWsTdPtrwr();
		if (IsPerComponentScheduleMode)
		{
			yUQQUjscqjPVaXfUyni9.IncludeDiameterSummary = PerCompIncludeDiameterSummary;
			yUQQUjscqjPVaXfUyni9.IncludeBoqSummary = PerCompIncludeBoqSummary;
		}
		return yUQQUjscqjPVaXfUyni9;
	}

	public void Y4gsTtxB1Hs(IList<RebarScheduleRowItem> ilist_0, string string_12 = null, string string_13 = null, string string_14 = null)
	{
		tVxs35vLhrx = true;
		try
		{
			if (!string.IsNullOrWhiteSpace(string_12))
			{
				SheetTitle = string_12;
			}
			if (!string.IsNullOrWhiteSpace(string_13))
			{
				GrandTotalLabel = string_13;
			}
			if (!string.IsNullOrWhiteSpace(string_14))
			{
				DefaultFileName = string_14;
			}
			foreach (RebarScheduleRowItem item in WHOs381TCBC)
			{
				if (item != null)
				{
					item.RowDataChanged -= UZMs3VTYpJR;
					item.ShapeEditChanged -= cBJsTz13ZJw;
				}
			}
			WHOs381TCBC.Clear();
			SelectedRow = null;
			if (ilist_0 != null)
			{
				foreach (RebarScheduleRowItem item2 in ilist_0)
				{
					if (item2 != null)
					{
						item2.RowDataChanged += UZMs3VTYpJR;
						item2.ShapeEditChanged += cBJsTz13ZJw;
						WHOs381TCBC.Add(item2);
					}
				}
			}
			w9ts3Mo5yQX();
			YdSs39BatEB();
			HIks3xuD9fG();
		}
		finally
		{
			tVxs35vLhrx = false;
		}
	}

	private void cBJsTz13ZJw(RebarScheduleRowItem rebarScheduleRowItem_1)
	{
		if (!tVxs35vLhrx && rebarScheduleRowItem_1 != null)
		{
			rebarScheduleRowItem_1.ShapeImage = RebarShapeFormatter.wqysZt4tLrX(rebarScheduleRowItem_1, bool_0: false, pDWsTdPtrwr());
		}
	}

	private void UZMs3VTYpJR()
	{
		if (!tVxs35vLhrx)
		{
			m74s3jHs83w();
			OverridesChanged?.Invoke(WHOs381TCBC);
		}
	}

	private void Yn2s3nOVTQh(bool bool_8)
	{
		TCls3T5Op6E();
		if (FilteredRows.Count == 0)
		{
			return;
		}
		tVxs35vLhrx = true;
		try
		{
			foreach (RebarScheduleRowItem filteredRow in FilteredRows)
			{
				if (filteredRow != null)
				{
					filteredRow.IsSelected = bool_8;
				}
			}
		}
		finally
		{
			tVxs35vLhrx = false;
		}
		m74s3jHs83w();
		OverridesChanged?.Invoke(WHOs381TCBC);
	}

	private void laZs3somItZ()
	{
		TCls3T5Op6E();
		string text;
		if (!string.IsNullOrWhiteSpace(SelectedCompFilter) && SelectedCompFilter != "Tất cả")
		{
			text = SelectedCompFilter.Trim();
		}
		else
		{
			text = ((SelectedRow != null && !string.IsNullOrWhiteSpace(SelectedRow.CompName)) ? SelectedRow.CompName.Trim() : ((from r in WHOs381TCBC
				where r != null && !r.IsGroupHeaderRow && !r.IsSubtotalRow && !string.IsNullOrWhiteSpace(r.CompName)
				select r.CompName.Trim()).FirstOrDefault() ?? "CT-BS"));
		}
		string text2;
		if (!string.IsNullOrWhiteSpace(SelectedStoryFilter) && SelectedStoryFilter != "Tất cả")
		{
			text2 = SelectedStoryFilter.Trim();
		}
		else
		{
			text2 = ((SelectedRow != null && !string.IsNullOrWhiteSpace(SelectedRow.StoryName)) ? SelectedRow.StoryName.Trim() : "");
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (RebarScheduleRowItem item in WHOs381TCBC)
		{
			if (item != null && !item.IsGroupHeaderRow && !item.IsSubtotalRow && string.Equals((item.CompName ?? "").Trim(), text, StringComparison.OrdinalIgnoreCase) && string.Equals((item.StoryName ?? "").Trim(), text2, StringComparison.OrdinalIgnoreCase))
			{
				if (!string.IsNullOrWhiteSpace(item.BarMark))
				{
					hashSet.Add(item.BarMark.Trim());
				}
				if (!string.IsNullOrWhiteSpace(item.OriginBarMark))
				{
					hashSet.Add(item.OriginBarMark.Trim());
				}
			}
		}
		string text3 = "BS1";
		int num = 1;
		while (hashSet.Contains(text3))
		{
			num++;
			text3 = "BS" + num.ToString(CultureInfo.InvariantCulture);
		}
		RebarScheduleRowItem rebarScheduleRowItem = new RebarScheduleRowItem
		{
			IsLoading = true,
			CompName = text,
			StoryName = text2,
			OriginBarMark = text3,
			BarMark = text3,
			ShapeCode = "01",
			DiaMm = 16,
			L1Text = "3000",
			LengthMm = 3000.0,
			NumComps = 1,
			CountPerComp = 2,
			IsSelected = true,
			IsCustomRow = true,
			IsLocked = true,
			HasManualEdit = true
		};
		rebarScheduleRowItem.IsLoading = false;
		rebarScheduleRowItem.RowDataChanged += UZMs3VTYpJR;
		rebarScheduleRowItem.ShapeEditChanged += cBJsTz13ZJw;
		rebarScheduleRowItem.ShapeImage = RebarShapeFormatter.wqysZt4tLrX(rebarScheduleRowItem, bool_0: false, pDWsTdPtrwr());
		int num2 = -1;
		if (SelectedRow != null)
		{
			int num3 = WHOs381TCBC.IndexOf(SelectedRow);
			if (num3 >= 0)
			{
				num2 = num3 + 1;
			}
		}
		if (num2 < 0)
		{
			int num4 = WHOs381TCBC.Count - 1;
			while (num4 >= 0)
			{
				RebarScheduleRowItem rebarScheduleRowItem2 = WHOs381TCBC[num4];
				if (rebarScheduleRowItem2 == null || rebarScheduleRowItem2.IsGroupHeaderRow || rebarScheduleRowItem2.IsSubtotalRow || !string.Equals((rebarScheduleRowItem2.CompName ?? "").Trim(), text, StringComparison.OrdinalIgnoreCase) || !string.Equals((rebarScheduleRowItem2.StoryName ?? "").Trim(), text2, StringComparison.OrdinalIgnoreCase))
				{
					num4--;
					continue;
				}
				num2 = num4 + 1;
				break;
			}
		}
		if (num2 >= 0 && num2 <= WHOs381TCBC.Count)
		{
			WHOs381TCBC.Insert(num2, rebarScheduleRowItem);
		}
		else
		{
			WHOs381TCBC.Add(rebarScheduleRowItem);
		}
		tVxs35vLhrx = true;
		try
		{
			w9ts3Mo5yQX();
			HIks3xuD9fG();
			SelectedRow = rebarScheduleRowItem;
		}
		finally
		{
			tVxs35vLhrx = false;
		}
		StatusMessage = $"Đã thêm dòng thép bổ sung {text3} ({text}).";
		OverridesChanged?.Invoke(WHOs381TCBC);
	}

	private void sMrs3HOxmNj()
	{
		TCls3T5Op6E();
		if (SelectedRow == null)
		{
			System.Windows.MessageBox.Show("Vui lòng chọn 1 dòng thép trong bảng để xóa hoặc ẩn.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		RebarScheduleRowItem selectedRow = SelectedRow;
		if (selectedRow.IsCustomRow)
		{
			selectedRow.RowDataChanged -= UZMs3VTYpJR;
			selectedRow.ShapeEditChanged -= cBJsTz13ZJw;
			WHOs381TCBC.Remove(selectedRow);
			SelectedRow = null;
			tVxs35vLhrx = true;
			try
			{
				w9ts3Mo5yQX();
				HIks3xuD9fG();
			}
			finally
			{
				tVxs35vLhrx = false;
			}
			StatusMessage = "Đã xóa dòng thép bổ sung " + selectedRow.BarMark + ".";
			OverridesChanged?.Invoke(WHOs381TCBC);
		}
		else if (!selectedRow.IsSelected)
		{
			StatusMessage = "Dòng thép " + selectedRow.BarMark + " đang ở trạng thái bỏ chọn.";
		}
		else
		{
			selectedRow.IsSelected = false;
			StatusMessage = "Đã bỏ chọn (ẩn khỏi bảng xuất) dòng thép " + selectedRow.BarMark + ".";
		}
	}

	private void sKxs3Uq3k2j()
	{
		TCls3T5Op6E();
		if (SelectedRow != null)
		{
			SelectedRow.IsLocked = !SelectedRow.IsLocked;
			StatusMessage = ((!SelectedRow.IsLocked) ? ("Đã mở khóa (cho phép cập nhật lại từ bản vẽ) thanh " + SelectedRow.BarMark + ".") : ("Đã khóa chỉnh sửa thủ công cho thanh " + SelectedRow.BarMark + "."));
		}
		else
		{
			if (FilteredRows.Count == 0)
			{
				return;
			}
			bool flag = FilteredRows.Any((RebarScheduleRowItem r) => r != null && !r.IsLocked);
			tVxs35vLhrx = true;
			try
			{
				foreach (RebarScheduleRowItem filteredRow in FilteredRows)
				{
					if (filteredRow != null)
					{
						filteredRow.IsLocked = flag;
					}
				}
			}
			finally
			{
				tVxs35vLhrx = false;
			}
			m74s3jHs83w();
			OverridesChanged?.Invoke(WHOs381TCBC);
			StatusMessage = ((!flag) ? $"Đã mở khóa {FilteredRows.Count} dòng đang hiển thị." : $"Đã khóa {FilteredRows.Count} dòng đang hiển thị.");
		}
	}

	private void hdas3LbQvP4()
	{
		TCls3T5Op6E();
		if (System.Windows.MessageBox.Show("Bạn có chắc chắn muốn khôi phục toàn bộ bảng thống kê về dữ liệu gốc từ bản vẽ và xóa các chỉnh sửa thủ công đã khóa?", "Xác nhận khôi phục gốc", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			if (ResetOverridesRequested == null)
			{
				RefreshFromDrawingRequested?.Invoke();
			}
			else
			{
				ResetOverridesRequested();
			}
		}
	}

	private void EqDs3CgT8TS(bool bool_8)
	{
		foreach (RebarComponentExportItem componentExportItem in ComponentExportItems)
		{
			if (componentExportItem != null)
			{
				componentExportItem.IsChecked = bool_8;
			}
		}
		zaes3iJK8CK();
	}

	private void zaes3iJK8CK()
	{
		int count = ComponentExportItems.Count;
		int value = Enumerable.Count(ComponentExportItems, (RebarComponentExportItem c) => c?.IsChecked ?? false);
		string value2 = (IsPerComponentScheduleMode ? "Riêng từng CK (- TKT)" : "Tổng hợp (TONG HOP - TKT)");
		string value3 = ((!IsSchedulePlaceOnSheet) ? "Drafting View" : "Dàn Sheet");
		ComponentSelectionSummary = ((count != 0) ? $"Chọn {value}/{count} CK  |  {value2}  |  {value3}" : "Chưa có cấu kiện nào");
	}

	private void JR4s3e6Y6V4(Window window_0)
	{
		TCls3T5Op6E();
		List<string> list = (from c in ComponentExportItems
			where c != null && c.IsChecked && !string.IsNullOrWhiteSpace(c.CompName)
			select c.CompName.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		if (ComponentExportItems.Count <= 0 || list.Count != 0 || ExportRevitScheduleRequested == null)
		{
			if (ExportRevitScheduleRequested != null)
			{
				ScheduleExportRequest arg = new ScheduleExportRequest
				{
					IsPerComponentMode = IsPerComponentScheduleMode,
					PlaceOnSheet = IsSchedulePlaceOnSheet,
					CheckedComponentNames = list,
					Rows = WHOs381TCBC.ToList(),
					Options = RnusTpM20JA()
				};
				ExportRevitScheduleRequested(window_0, arg);
			}
			else if (UpdateRevitScheduleSheetsRequested != null)
			{
				UpdateRevitScheduleSheetsRequested(window_0);
			}
			else
			{
				StatusMessage = "Chức năng cập nhật Thống kê 2D Revit chưa được kết nối cho mô-đun này.";
			}
		}
		else
		{
			System.Windows.MessageBox.Show("Vui lòng tích chọn ít nhất 1 cấu kiện trong danh sách xuất Thống kê 2D.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void pNfs3lBxkAl()
	{
		TCls3T5Op6E();
		if (UpdateCadScheduleRequested != null)
		{
			UpdateCadScheduleRequested();
		}
		else
		{
			StatusMessage = "Chức năng cập nhật bảng thống kê AutoCAD chưa được kết nối cho mô-đun này.";
		}
	}

	private void w9ts3Mo5yQX()
	{
		string text = qNYs3zl2JSN;
		string text2 = qCtsZVosy5K;
		string j0isZnpy7aj = J0isZnpy7aj;
		List<RebarScheduleRowItem> list = WHOs381TCBC.Where((RebarScheduleRowItem r) => r != null && !r.IsGroupHeaderRow && !r.IsSubtotalRow).ToList();
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
		foreach (RebarComponentExportItem componentExportItem in ComponentExportItems)
		{
			if (componentExportItem != null && !string.IsNullOrWhiteSpace(componentExportItem.CompName))
			{
				dictionary[componentExportItem.CompName.Trim()] = componentExportItem.IsChecked;
			}
		}
		ComponentExportItems.Clear();
		List<string> list2 = new List<string>();
		Dictionary<string, List<RebarScheduleRowItem>> dictionary2 = new Dictionary<string, List<RebarScheduleRowItem>>(StringComparer.OrdinalIgnoreCase);
		foreach (RebarScheduleRowItem item in list)
		{
			string text3 = (item.CompName ?? "").Trim();
			if (string.IsNullOrEmpty(text3))
			{
				text3 = "CK1";
			}
			if (!dictionary2.TryGetValue(text3, out var value))
			{
				value = (dictionary2[text3] = new List<RebarScheduleRowItem>());
				list2.Add(text3);
			}
			value.Add(item);
		}
		foreach (string item2 in list2)
		{
			List<RebarScheduleRowItem> list4 = dictionary2[item2];
			bool isChecked = !dictionary.TryGetValue(item2, out var value2) || value2;
			RebarComponentExportItem rebarComponentExportItem2 = new RebarComponentExportItem
			{
				CompName = item2,
				NumComps = Math.Max(1, list4.Max((RebarScheduleRowItem x) => x.NumComps)),
				RowCount = list4.Count,
				TotalWeightKg = Math.Round(list4.Where((RebarScheduleRowItem x) => x.IsSelected).Sum((RebarScheduleRowItem x) => x.TotalWeightKg), 2),
				IsChecked = isChecked
			};
			rebarComponentExportItem2.CheckChanged += zaes3iJK8CK;
			ComponentExportItems.Add(rebarComponentExportItem2);
		}
		zaes3iJK8CK();
		CompFilterOptions.Clear();
		CompFilterOptions.Add("Tất cả");
		foreach (string item3 in from s in (from r in list
				select (r.CompName ?? "").Trim() into s
				where !string.IsNullOrEmpty(s)
				select s).Distinct()
			orderby s
			select s)
		{
			CompFilterOptions.Add(item3);
		}
		StoryFilterOptions.Clear();
		StoryFilterOptions.Add("Tất cả");
		foreach (string item4 in from s in (from r in list
				select (r.StoryName ?? "").Trim() into s
				where !string.IsNullOrEmpty(s)
				select s).Distinct()
			orderby s
			select s)
		{
			StoryFilterOptions.Add(item4);
		}
		DiaFilterOptions.Clear();
		DiaFilterOptions.Add("Tất cả");
		foreach (int item5 in from d in (from r in list
				select r.DiaMm into d
				where d > 0
				select d).Distinct()
			orderby d
			select d)
		{
			DiaFilterOptions.Add($"{item5} mm");
		}
		qNYs3zl2JSN = ((!CompFilterOptions.Contains(text)) ? "Tất cả" : text);
		qCtsZVosy5K = ((!StoryFilterOptions.Contains(text2)) ? "Tất cả" : text2);
		J0isZnpy7aj = ((!DiaFilterOptions.Contains(j0isZnpy7aj)) ? "Tất cả" : j0isZnpy7aj);
		uJ0sTYbgMm9("SelectedCompFilter");
		uJ0sTYbgMm9("SelectedStoryFilter");
		uJ0sTYbgMm9("SelectedDiaFilter");
	}

	public void YdSs39BatEB()
	{
		RebarScheduleRenderOptions yUQQUjscqjPVaXfUyni8_ = pDWsTdPtrwr();
		foreach (RebarScheduleRowItem item in WHOs381TCBC)
		{
			if (item != null && !item.IsGroupHeaderRow && !item.IsSubtotalRow)
			{
				item.ShapeImage = RebarShapeFormatter.wqysZt4tLrX(item, bool_0: false, yUQQUjscqjPVaXfUyni8_);
			}
		}
	}

	public void HIks3xuD9fG()
	{
		FilteredRows.Clear();
		foreach (RebarScheduleRowItem item in WHOs381TCBC)
		{
			if (item != null && !item.IsGroupHeaderRow && !item.IsSubtotalRow && P5Us3mpIL92(item))
			{
				FilteredRows.Add(item);
			}
		}
		m74s3jHs83w();
	}

	private bool P5Us3mpIL92(RebarScheduleRowItem rebarScheduleRowItem_1)
	{
		if (rebarScheduleRowItem_1 != null)
		{
			if (string.IsNullOrEmpty(qNYs3zl2JSN) || !(qNYs3zl2JSN != "Tất cả") || string.Equals((rebarScheduleRowItem_1.CompName ?? "").Trim(), qNYs3zl2JSN, StringComparison.OrdinalIgnoreCase))
			{
				if (string.IsNullOrEmpty(qCtsZVosy5K) || !(qCtsZVosy5K != "Tất cả") || string.Equals((rebarScheduleRowItem_1.StoryName ?? "").Trim(), qCtsZVosy5K, StringComparison.OrdinalIgnoreCase))
				{
					if (string.IsNullOrEmpty(J0isZnpy7aj) || !(J0isZnpy7aj != "Tất cả") || string.Equals(rebarScheduleRowItem_1.DiaDisplay, J0isZnpy7aj, StringComparison.OrdinalIgnoreCase))
					{
						if (!string.IsNullOrWhiteSpace(JacsZsMrc2k))
						{
							string value = JacsZsMrc2k.Trim();
							if ((rebarScheduleRowItem_1.BarMark ?? "").IndexOf(value, StringComparison.OrdinalIgnoreCase) < 0 && (rebarScheduleRowItem_1.CompName ?? "").IndexOf(value, StringComparison.OrdinalIgnoreCase) < 0)
							{
								return false;
							}
						}
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private void m74s3jHs83w()
	{
		DiameterSummaryItems.Clear();
		List<RebarScheduleRowItem> list = FilteredRows.Where((RebarScheduleRowItem r) => r != null && r.IsSelected && r.DiaMm > 0).ToList();
		double num = 0.0;
		double num2 = 0.0;
		int num3 = 0;
		foreach (IGrouping<int, RebarScheduleRowItem> item in from r in list
			group r by r.DiaMm into g
			orderby g.Key
			select g)
		{
			int key = item.Key;
			double num4 = Math.Round(item.Sum((RebarScheduleRowItem x) => x.TotalLengthM), 2);
			int num5 = ((!(num4 <= 0.0)) ? Math.Max(1, (int)Math.Round(num4 / 11.7, MidpointRounding.AwayFromZero)) : 0);
			double num6 = Math.Round(RebarShapeFormatter.S8UsZuwgRj6(key), 3);
			double num7 = Math.Round(num4 * num6, 2);
			DiameterSummaryItems.Add(new RebarDiameterSummaryItem
			{
				SteelGrade = ((key > 10) ? "Thép Ø > 10mm" : "Thép Ø <= 10mm"),
				DiaMm = key,
				TotalBars = num5,
				UnitWeightKgPerM = num6,
				TotalLengthM = num4,
				TotalWeightKg = num7
			});
			num3 += num5;
			num += num4;
			num2 += num7;
		}
		GrandTotalLengthM = Math.Round(num, 2);
		GrandTotalWeightKg = Math.Round(num2, 2);
		StatusMessage = $"Đang hiển thị {FilteredRows.Count} dòng thống kê ({list.Count} dòng chọn | Tổng số thanh (11.7m): {num3:N0} | Tổng KL: {GrandTotalWeightKg:N2} kg).";
	}

	private static void veTs3NeTYsf(string string_12, Action<string> action_6)
	{
		try
		{
			using ColorDialog colorDialog = new ColorDialog();
			colorDialog.FullOpen = true;
			try
			{
				System.Windows.Media.Color color = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(string_12);
				colorDialog.Color = System.Drawing.Color.FromArgb(color.A, color.R, color.G, color.B);
			}
			catch
			{
			}
			if (colorDialog.ShowDialog() == DialogResult.OK)
			{
				System.Drawing.Color color2 = colorDialog.Color;
				action_6?.Invoke($"#{color2.R:X2}{color2.G:X2}{color2.B:X2}");
			}
		}
		catch
		{
		}
	}

	private void tups3c45XZD()
	{
		try
		{
			using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			folderBrowserDialog.Description = "Chọn thư mục lưu tệp SVG và PNG";
			if (!string.IsNullOrWhiteSpace(SaveSvgDirectory) && Directory.Exists(SaveSvgDirectory))
			{
				folderBrowserDialog.SelectedPath = SaveSvgDirectory;
			}
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				SaveSvgDirectory = folderBrowserDialog.SelectedPath;
			}
		}
		catch
		{
		}
	}

	private static void TCls3T5Op6E()
	{
		try
		{
			if (!(Keyboard.FocusedElement is System.Windows.Controls.TextBox textBox))
			{
				return;
			}
			textBox.GetBindingExpression(System.Windows.Controls.TextBox.TextProperty)?.UpdateSource();
			DependencyObject val = (DependencyObject)(object)textBox;
			DataGrid dataGrid;
			while (true)
			{
				if (val != null)
				{
					dataGrid = val as DataGrid;
					if (dataGrid != null)
					{
						break;
					}
					val = VisualTreeHelper.GetParent(val);
					continue;
				}
				return;
			}
			dataGrid.CommitEdit(DataGridEditingUnit.Cell, exitEditingMode: true);
			dataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
		catch
		{
		}
	}

	private void KPxs33CtjJo()
	{
		TCls3T5Op6E();
		List<RebarScheduleRowItem> list = FilteredRows.Where((RebarScheduleRowItem r) => r?.IsSelected ?? false).ToList();
		if (list.Count != 0)
		{
			string text = (string.IsNullOrWhiteSpace(SaveSvgDirectory) ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "AnhThep2D") : SaveSvgDirectory.Trim());
			try
			{
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				RebarScheduleRenderOptions yUQQUjscqjPVaXfUyni9 = pDWsTdPtrwr();
				int num = 0;
				int int_ = Math.Max(240, (int)Math.Round(yUQQUjscqjPVaXfUyni9.ImageWidth * 2.0));
				int int_2 = Math.Max(140, (int)Math.Round(yUQQUjscqjPVaXfUyni9.ImageHeight * 2.0));
				foreach (RebarScheduleRowItem item in list)
				{
					string value = Jphs3ZJwiBp(item.CompName);
					string value2 = Jphs3ZJwiBp(item.BarMark);
					string text2 = $"{value}_SH{value2}_D{item.DiaMm}";
					string path = Path.Combine(text, text2 + ".svg");
					string string_ = Path.Combine(text, text2 + ".png");
					string contents = RebarShapeFormatter.uRCsZA1TllM(item, yUQQUjscqjPVaXfUyni9);
					File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					DrawingImage drawingImage = RebarShapeFormatter.wqysZt4tLrX(item, bool_0: true, yUQQUjscqjPVaXfUyni9);
					if (drawingImage != null)
					{
						RebarShapeFormatter.oPFsZz0Dyrl(drawingImage, string_, int_, int_2);
					}
					num++;
				}
				StatusMessage = $"Đã lưu {num} bộ ảnh SVG & PNG tại: {text}";
				if (System.Windows.MessageBox.Show($"Đã xuất thành công {num} bộ file SVG Vector & PNG vào thư mục:\n{text}\n\nBạn có muốn mở thư mục này không?", "Xuất SVG & PNG thành công", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) == MessageBoxResult.Yes)
				{
					try
					{
						Process.Start(new ProcessStartInfo(text)
						{
							UseShellExecute = true
						});
						return;
					}
					catch
					{
						return;
					}
				}
				return;
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show("Lỗi khi lưu ảnh SVG & PNG:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		System.Windows.MessageBox.Show("Vui lòng chọn ít nhất 1 dòng thép để xuất ảnh SVG & PNG.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private static string Jphs3ZJwiBp(string string_12)
	{
		string text = ((!string.IsNullOrWhiteSpace(string_12)) ? string_12.Trim() : "Thep");
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			text = text.Replace(oldChar, '_');
		}
		return text.Replace(' ', '_');
	}

	private void tA9s3Pxm9Ac(Window window_0)
	{
		TCls3T5Op6E();
		List<RebarScheduleRowItem> list = iS0s3R2ZpI9();
		if (list.Any((RebarScheduleRowItem r) => r != null && !r.IsGroupHeaderRow && !r.IsSubtotalRow))
		{
			RebarScheduleRenderOptions yUQQUjscqjPVaXfUyni9 = pDWsTdPtrwr();
			RebarShapeFormatter.lessPnfGJ7l(window_0, yUQQUjscqjPVaXfUyni9.DefaultFileName, yUQQUjscqjPVaXfUyni9.SheetTitle, yUQQUjscqjPVaXfUyni9.GrandTotalLabel, list, yUQQUjscqjPVaXfUyni9);
		}
		else
		{
			System.Windows.MessageBox.Show("Vui lòng tích chọn ít nhất 1 dòng thép trong danh sách để xuất Excel.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private List<RebarScheduleRowItem> iS0s3R2ZpI9()
	{
		HashSet<RebarScheduleRowItem> hashSet = new HashSet<RebarScheduleRowItem>(FilteredRows.Where((RebarScheduleRowItem r) => r?.IsSelected ?? false));
		List<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
		RebarScheduleRowItem rebarScheduleRowItem = null;
		int num = 0;
		foreach (RebarScheduleRowItem item in WHOs381TCBC)
		{
			if (item == null)
			{
				continue;
			}
			if (!item.IsGroupHeaderRow)
			{
				if (!item.IsSubtotalRow)
				{
					if (hashSet.Contains(item))
					{
						if (rebarScheduleRowItem != null)
						{
							list.Add(rebarScheduleRowItem);
							rebarScheduleRowItem = null;
						}
						list.Add(item);
						num++;
					}
				}
				else
				{
					if (num > 0)
					{
						list.Add(item);
					}
					rebarScheduleRowItem = null;
					num = 0;
				}
			}
			else
			{
				rebarScheduleRowItem = item;
				num = 0;
			}
		}
		return list;
	}

	[CompilerGenerated]
	private void lUys3Jwp4UY(object object_1)
	{
		RefreshFromDrawingRequested?.Invoke();
	}

	[CompilerGenerated]
	private void xsis3DjrD7u(object object_1)
	{
		Yn2s3nOVTQh(bool_8: true);
	}

	[CompilerGenerated]
	private void sDss3bvQHDZ(object object_1)
	{
		Yn2s3nOVTQh(bool_8: false);
	}

	[CompilerGenerated]
	private void Bh5s3vqegM3(object object_1)
	{
		EqDs3CgT8TS(bool_8: true);
	}

	[CompilerGenerated]
	private void whFs3B8d4CQ(object object_1)
	{
		EqDs3CgT8TS(bool_8: false);
	}

	[CompilerGenerated]
	private void cias3G10tUC(object object_1)
	{
		JR4s3e6Y6V4(object_1 as Window);
	}

	[CompilerGenerated]
	private void MKCs3heS6f9(object object_1)
	{
		laZs3somItZ();
	}

	[CompilerGenerated]
	private void AJts3wiZgMx(object object_1)
	{
		sMrs3HOxmNj();
	}

	[CompilerGenerated]
	private void tAAs3Q3okRF(object object_1)
	{
		sKxs3Uq3k2j();
	}

	[CompilerGenerated]
	private void CF5s369T4Ht(object object_1)
	{
		hdas3LbQvP4();
	}

	[CompilerGenerated]
	private void BqYs3rfysHi(object object_1)
	{
		JR4s3e6Y6V4(object_1 as Window);
	}

	[CompilerGenerated]
	private void YoRs3X57vne(object object_1)
	{
		pNfs3lBxkAl();
	}

	[CompilerGenerated]
	private void tQPs30alE7P(object object_1)
	{
		veTs3NeTYsf(SelectedLineColor, (string string_12) =>
		{
			SelectedLineColor = string_12;
		});
	}

	[CompilerGenerated]
	private void Ftes32y9Tfk(string string_12)
	{
		SelectedLineColor = string_12;
	}

	[CompilerGenerated]
	private void ndvs3fZkg4X(object object_1)
	{
		veTs3NeTYsf(SelectedTextColor, (string string_12) =>
		{
			SelectedTextColor = string_12;
		});
	}

	[CompilerGenerated]
	private void Cbcs3IUM4IP(string string_12)
	{
		SelectedTextColor = string_12;
	}

	[CompilerGenerated]
	private void qwZs3yCI19A(object object_1)
	{
		tups3c45XZD();
	}

	[CompilerGenerated]
	private void ey9s3SJSJ3C(object object_1)
	{
		KPxs33CtjJo();
	}

	[CompilerGenerated]
	private void hB8s3WS5EaY(object object_1)
	{
		tA9s3Pxm9Ac(object_1 as Window);
	}

	internal static bool gJOCPgwi1AxgpgcURAI8()
	{
		return qpMp52wiubGtHVglfO6c == null;
	}
}
