using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

public class SeismicLoadViewModel : INotifyPropertyChanged
{
	private readonly SeismicLoadCalculator jq3x9mguEbT = new SeismicLoadCalculator();

	private string yQFx9jshb9q = "ETABS";

	private string tQpx9N9csHl = "Chưa kết nối";

	private bool t29x9cv7fqk = true;

	private bool D4Yx9TRAhgc = true;

	private bool Uyix93sjbWr;

	private bool kwOx9Z9k7o7;

	private int k6kx9P1vlKe = 1;

	private string b0qx9R4kZra = "";

	private SeismicProvince? vfvx9JRs9af;

	private SeismicLocation? EDSx9DHKFKM;

	private double NSPx9bjKqXx = 0.0976;

	private int TDlx9vtKaO2 = 1;

	private double F6xx9BBKW78 = 1.0;

	private int Helx9Gs87YQ = 1;

	private int mDix9hiLUVb = 2;

	private int v8Cx9w4flkE = 1;

	private double Lm4x9QYXLCe = 3.9;

	private double FEix96UNpu9 = 0.2;

	private double WRZx9rnRxy8 = 5.0;

	private bool rd9x9X2Cim8 = true;

	private double sABx90hLU5X = 0.075;

	private double eKNx92hE9Zh = 0.5;

	private double iRQx9fImicn = 0.5;

	private double LuGx9IqN9Ou;

	private double Uxhx9yx71Fd = 5.0;

	[CompilerGenerated]
	private readonly ObservableCollection<SeismicStoryItem> hFnx9SfDMNH = new ObservableCollection<SeismicStoryItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<ModalModeItem> mAwx9W06X1L = new ObservableCollection<ModalModeItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> cRNx98Djhuv = new ObservableCollection<string>();

	private List<(string, string, double, double)> KdMx95guLZe = new List<(string, string, double, double)>();

	[CompilerGenerated]
	private readonly ObservableCollection<SrssStoryResult> m17x9uZsq20 = new ObservableCollection<SrssStoryResult>();

	[CompilerGenerated]
	private readonly ObservableCollection<SrssStoryResult> TOPx91dt9cO = new ObservableCollection<SrssStoryResult>();

	private List<SpectrumPoint> Jtlx97oWmlo = new List<SpectrumPoint>();

	[CompilerGenerated]
	private EquivalentLateralForceResult? vrQx9OMqEHL;

	[CompilerGenerated]
	private EquivalentLateralForceResult? lAyx9q4UWiE;

	[CompilerGenerated]
	private SeismicDesignParameters? RXPx9gmJ6wI;

	[CompilerGenerated]
	private ModalResponseSpectrumResult? BpPx9aBcoJ2;

	private Dictionary<(string, int), (double, double)> VeFx9KoUyO4 = new Dictionary<(string, int), (double, double)>();

	private double JC7x9EKnQcf;

	private double sYlx94VEkeN;

	private double l6Ax9o07bQp;

	private double h0cx9kR6aDL;

	private double KpGx9A2U9f3;

	private double MH8x9FUrQMc;

	private double UKJx9YTOPup;

	private double oJIx9doUOMD;

	private double SGZx9ptBjq4;

	private double nSBx9tHOSXi;

	private double iZEx9zYvWYe;

	private double gf9xxVVnJ5A;

	private string WKdxxnwCYoB = "";

	private string UGPxxsIh2nt = "";

	private string nKDxxH589iB = "EX";

	private string vpixxUnNGRg = "EY";

	private bool KQmxxLVnfof = true;

	private string vNnxxCsc4gd = "1";

	private bool KLkxxivbjc2;

	private string ACjxxeAwDxP = "X";

	private bool I8SxxlfP7RD;

	private string vlIxxMswM09 = "RSX";

	private string j0xxx9C2wDh = "RSY";

	private string t5Wxxx7dYMk = "TCVN9386_Sd";

	[CompilerGenerated]
	private readonly ObservableCollection<string> PCXxxmwccFp = new ObservableCollection<string>();

	private bool qXWxxjpy7vh = true;

	private bool qkoxxNgX4UP = true;

	private string hZtxxc7foQS = "";

	[CompilerGenerated]
	private readonly List<SeismicParameterInfo> eMvxxTlhnWS = new List<SeismicParameterInfo>
	{
		new SeismicParameterInfo
		{
			Symbol = "a_gR (g)",
			Name = "Gia tốc nền tham chiếu",
			Description = "Gia tốc đỉnh nền trên nền loại A ứng với chu kỳ lặp 475 năm. Tự động tra theo Phụ lục E theo Địa danh hành chính (Tỉnh, Quận/Huyện).",
			Reference = "Bảng E.1 / TCVN 9386"
		},
		new SeismicParameterInfo
		{
			Symbol = "γI",
			Name = "Hệ số tầm quan trọng",
			Description = "Phụ thuộc cấp hậu quả công trình: Cấp I (0.8), Cấp II (1.0 - dân dụng thông thường), Cấp III (1.25 - bệnh viện, cứu hỏa), Cấp IV (1.4).",
			Reference = "Bảng 4.3 / Mục 4.2.5"
		},
		new SeismicParameterInfo
		{
			Symbol = "a_g (m/s²)",
			Name = "Gia tốc nền thiết kế",
			Description = "Tính bằng công thức: a_g = γI · a_gR · g. Là gia tốc dùng trực tiếp để tính các đường phổ thiết kế.",
			Reference = "Công thức (3.1)"
		},
		new SeismicParameterInfo
		{
			Symbol = "q",
			Name = "Hệ số ứng xử",
			Description = "Đặc trưng cho khả năng tiêu tán năng lượng phi tuyến của kết cấu. Phụ thuộc hệ kết cấu (Khung, Vách, Hỗn hợp) và cấp dẻo (DCL, DCM, DCH).",
			Reference = "Mục 5.2.2.2"
		},
		new SeismicParameterInfo
		{
			Symbol = "S, TB, TC, TD",
			Name = "Tham số phổ phản ứng",
			Description = "Hệ số nền S và các chu kỳ giới hạn phân chia các đoạn của nhánh phổ (tăng tuyến tính, không đổi, giảm 1/T, giảm 1/T²). Phụ thuộc loại nền A–E và Loại phổ 1 hoặc 2.",
			Reference = "Bảng 3.2, 3.3"
		},
		new SeismicParameterInfo
		{
			Symbol = "T₁ (s)",
			Name = "Chu kỳ dao động cơ bản",
			Description = "Chu kỳ của dạng dao động có chu kỳ dài nhất theo phương đang xét (lấy từ Modal Analysis ETABS hoặc công thức kinh nghiệm Ct·H^0.75).",
			Reference = "Mục 4.3.3.2.2"
		},
		new SeismicParameterInfo
		{
			Symbol = "F_i (kN)",
			Name = "Lực động đất tầng",
			Description = "Tĩnh lực ngang: phân bố tam giác từ Fb theo zi·mi. Phổ SRSS: căn tổng bình phương các mode đã xét Fi = √(F_i1² + F_i2² + ...).",
			Reference = "Mục 4.3.3.2 & 4.3.3.3"
		},
		new SeismicParameterInfo
		{
			Symbol = "e_ai, M_ai",
			Name = "Độ lệch tâm & Moment xoắn",
			Description = "Xét ảnh hưởng xoắn do bất đối xứng ngẫu nhiên của khối lượng và độ cứng: e_ai = 0.05·Li (Li là bề rộng vuông góc phương lực). Moment xoắn: M_ai = F_i · e_ai.",
			Reference = "Mục 4.3.3.2.4"
		}
	};

	[CompilerGenerated]
	private readonly ICommand MFCxx3f2Ifd;

	[CompilerGenerated]
	private readonly ICommand IpLxxZ8Nqnv;

	[CompilerGenerated]
	private readonly ICommand OGVxxPIcIXQ;

	[CompilerGenerated]
	private readonly ICommand SJCxxRS85qP;

	[CompilerGenerated]
	private readonly ICommand HLvxxJoSw6e;

	[CompilerGenerated]
	private readonly ICommand BwnxxDr1vHX;

	[CompilerGenerated]
	private readonly ICommand rOSxxbye7va;

	[CompilerGenerated]
	private readonly ICommand nmBxxvVETXr;

	[CompilerGenerated]
	private readonly ICommand KkpxxBuCL1t;

	[CompilerGenerated]
	private readonly ICommand EHixxG5ojVG;

	private static object UgJV7j6iPy6aiTmjKCeN;

	public string[] SoftwareOptions => new string[2] { "ETABS", "Robot Structural Analysis" };

	public string SelectedSoftware
	{
		get
		{
			return yQFx9jshb9q;
		}
		set
		{
			yQFx9jshb9q = value;
			NWPx9eMTWLO("SelectedSoftware");
			NWPx9eMTWLO("IsRobot");
			NWPx9eMTWLO("RsButtonText");
		}
	}

	public bool IsRobot
	{
		get
		{
			if (yQFx9jshb9q != null)
			{
				return yQFx9jshb9q.Contains("Robot");
			}
			return false;
		}
	}

	public string RsButtonText
	{
		get
		{
			if (IsRobot)
			{
				return "Xuất file phổ cho Robot";
			}
			return "Tự động gán phổ vào ETABS";
		}
	}

	public string ConnectionStatus
	{
		get
		{
			return tQpx9N9csHl;
		}
		set
		{
			tQpx9N9csHl = value;
			NWPx9eMTWLO("ConnectionStatus");
		}
	}

	public bool ExportTemplate1
	{
		get
		{
			return t29x9cv7fqk;
		}
		set
		{
			t29x9cv7fqk = value;
			NWPx9eMTWLO("ExportTemplate1");
		}
	}

	public bool ExportTemplate2
	{
		get
		{
			return D4Yx9TRAhgc;
		}
		set
		{
			D4Yx9TRAhgc = value;
			NWPx9eMTWLO("ExportTemplate2");
		}
	}

	public bool ExportTemplate3
	{
		get
		{
			return Uyix93sjbWr;
		}
		set
		{
			Uyix93sjbWr = value;
			NWPx9eMTWLO("ExportTemplate3");
		}
	}

	public bool IncludeSrssInReport
	{
		get
		{
			return kwOx9Z9k7o7;
		}
		set
		{
			if (kwOx9Z9k7o7 != value)
			{
				kwOx9Z9k7o7 = value;
				NWPx9eMTWLO("IncludeSrssInReport");
				MfMxM4tIwfP();
			}
		}
	}

	public string[] PreviewTemplateOptions => new string[4] { "1. Phổ phản ứng thiết kế Sd(T)", "2. Phổ dao động RSA (Tải theo mode)", "3. Lực ngang tương đương (Fb, Fi)", "4. Toàn bộ các mẫu" };

	public int SelectedPreviewTemplateIndex
	{
		get
		{
			return k6kx9P1vlKe;
		}
		set
		{
			if (k6kx9P1vlKe != value)
			{
				k6kx9P1vlKe = value;
				NWPx9eMTWLO("SelectedPreviewTemplateIndex");
				MfMxM4tIwfP();
			}
		}
	}

	public string[] ReportTemplateOptions => PreviewTemplateOptions;

	public int SelectedReportTemplateIndex
	{
		get
		{
			return SelectedPreviewTemplateIndex;
		}
		set
		{
			SelectedPreviewTemplateIndex = value;
		}
	}

	public string ThuyetMinhHtml
	{
		get
		{
			return b0qx9R4kZra;
		}
		private set
		{
			b0qx9R4kZra = value;
			NWPx9eMTWLO("ThuyetMinhHtml");
		}
	}

	public List<SeismicProvince> Provinces => SeismicReferenceData.Provinces;

	public SeismicProvince? SelectedProvince
	{
		get
		{
			return vfvx9JRs9af;
		}
		set
		{
			vfvx9JRs9af = value;
			NWPx9eMTWLO("SelectedProvince");
			NWPx9eMTWLO("Locations");
			NWPx9eMTWLO("NewProvinceName");
			if (value != null)
			{
				SpectrumType = SeismicReferenceData.rQaxlplQ79f(value.Name);
			}
			SelectedLocation = value?.Locations.FirstOrDefault();
		}
	}

	public string NewProvinceName
	{
		get
		{
			string text = SeismicReferenceData.fEuxltwoLHr(vfvx9JRs9af?.Name);
			if (text != null)
			{
				return $"Địa danh hiện hành (Phụ lục E): {text} → phổ Loại {SeismicReferenceData.rQaxlplQ79f(text)}";
			}
			return "";
		}
	}

	public List<SeismicLocation> Locations
	{
		get
		{
			SeismicProvince? seismicProvince2 = vfvx9JRs9af;
			object obj;
			if (seismicProvince2 != null)
			{
				obj = seismicProvince2.Locations;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<SeismicLocation>();
			goto IL_001b;
			IL_001b:
			return (List<SeismicLocation>)obj;
		}
	}

	public SeismicLocation? SelectedLocation
	{
		get
		{
			return EDSx9DHKFKM;
		}
		set
		{
			EDSx9DHKFKM = value;
			NWPx9eMTWLO("SelectedLocation");
			if (value != null && value.AgR > 0.0)
			{
				AgR = value.AgR;
			}
		}
	}

	public bool HasZoneData => SeismicReferenceData.Provinces.Count > 0;

	public double AgR
	{
		get
		{
			return NSPx9bjKqXx;
		}
		set
		{
			NSPx9bjKqXx = value;
			NWPx9eMTWLO("AgR");
			NWPx9eMTWLO("AgPreview");
		}
	}

	public ImportanceClassOption[] ImportanceClasses => SeismicReferenceData.ImportanceClasses;

	public int SelectedImportanceIndex
	{
		get
		{
			return TDlx9vtKaO2;
		}
		set
		{
			TDlx9vtKaO2 = value;
			NWPx9eMTWLO("SelectedImportanceIndex");
			GammaI = ImportanceClasses[Math.Max(0, value)].GammaI;
		}
	}

	public double GammaI
	{
		get
		{
			return F6xx9BBKW78;
		}
		set
		{
			F6xx9BBKW78 = value;
			NWPx9eMTWLO("GammaI");
			NWPx9eMTWLO("AgPreview");
		}
	}

	public string AgPreview => $"a_g = γI·a_gR = {GammaI:0.00} × {AgR:0.0000}g = {GammaI * AgR:0.0000}g ({GammaI * AgR * 9.81:0.000} m/s²)";

	public int SpectrumType
	{
		get
		{
			return Helx9Gs87YQ;
		}
		set
		{
			int num = ((value != 2) ? 1 : 2);
			if (Helx9Gs87YQ != num)
			{
				Helx9Gs87YQ = num;
				NWPx9eMTWLO("SpectrumType");
				NWPx9eMTWLO("IsSpectrumType1");
				NWPx9eMTWLO("IsSpectrumType2");
				NWPx9eMTWLO("GroundTypes");
				NWPx9eMTWLO("GroundPreview");
			}
		}
	}

	public bool IsSpectrumType1
	{
		get
		{
			return Helx9Gs87YQ == 1;
		}
		set
		{
			if (value)
			{
				SpectrumType = 1;
			}
		}
	}

	public bool IsSpectrumType2
	{
		get
		{
			return Helx9Gs87YQ == 2;
		}
		set
		{
			if (value)
			{
				SpectrumType = 2;
			}
		}
	}

	public SeismicGroundType[] GroundTypes => SeismicReferenceData.b0Ixlde6Opi(Helx9Gs87YQ);

	public SeismicGroundType[] GroundTypesType1 => SeismicReferenceData.GroundTypesType1;

	public SeismicGroundType[] GroundTypesType2 => SeismicReferenceData.GroundTypesType2;

	public int SelectedGroundIndex
	{
		get
		{
			return mDix9hiLUVb;
		}
		set
		{
			mDix9hiLUVb = value;
			NWPx9eMTWLO("SelectedGroundIndex");
			NWPx9eMTWLO("GroundPreview");
		}
	}

	public string GroundPreview
	{
		get
		{
			SeismicGroundType seismicGroundType = GroundTypes[Math.Max(0, Math.Min(mDix9hiLUVb, GroundTypes.Length - 1))];
			return $"Phổ Loại {Helx9Gs87YQ}: S = {seismicGroundType.S:0.00}, TB = {seismicGroundType.TB:0.00}s, TC = {seismicGroundType.TC:0.00}s, TD = {seismicGroundType.TD:0.00}s";
		}
	}

	public BehaviorFactorOption[] BehaviorPresets => SeismicReferenceData.BehaviorPresets;

	public int SelectedPresetIndex
	{
		get
		{
			return v8Cx9w4flkE;
		}
		set
		{
			v8Cx9w4flkE = value;
			NWPx9eMTWLO("SelectedPresetIndex");
			if (value >= 0 && value < BehaviorPresets.Length)
			{
				Q = Math.Round(BehaviorPresets[value].Q, 2);
				Ct = BehaviorPresets[value].Ct;
			}
		}
	}

	public double Q
	{
		get
		{
			return Lm4x9QYXLCe;
		}
		set
		{
			Lm4x9QYXLCe = value;
			NWPx9eMTWLO("Q");
		}
	}

	public double Beta
	{
		get
		{
			return FEix96UNpu9;
		}
		set
		{
			FEix96UNpu9 = value;
			NWPx9eMTWLO("Beta");
		}
	}

	public double DampingPercent
	{
		get
		{
			return WRZx9rnRxy8;
		}
		set
		{
			WRZx9rnRxy8 = value;
			NWPx9eMTWLO("DampingPercent");
		}
	}

	public bool UseModalPeriod
	{
		get
		{
			return rd9x9X2Cim8;
		}
		set
		{
			rd9x9X2Cim8 = value;
			NWPx9eMTWLO("UseModalPeriod");
			NWPx9eMTWLO("UseFormulaPeriod");
		}
	}

	public bool UseFormulaPeriod
	{
		get
		{
			return !rd9x9X2Cim8;
		}
		set
		{
			UseModalPeriod = !value;
		}
	}

	public double Ct
	{
		get
		{
			return sABx90hLU5X;
		}
		set
		{
			sABx90hLU5X = value;
			NWPx9eMTWLO("Ct");
		}
	}

	public double T1XManual
	{
		get
		{
			return eKNx92hE9Zh;
		}
		set
		{
			eKNx92hE9Zh = value;
			NWPx9eMTWLO("T1XManual");
		}
	}

	public double T1YManual
	{
		get
		{
			return iRQx9fImicn;
		}
		set
		{
			iRQx9fImicn = value;
			NWPx9eMTWLO("T1YManual");
		}
	}

	public double GroundToZ0
	{
		get
		{
			return LuGx9IqN9Ou;
		}
		set
		{
			LuGx9IqN9Ou = value;
			NWPx9eMTWLO("GroundToZ0");
		}
	}

	public double TorsionEccPercent
	{
		get
		{
			return Uxhx9yx71Fd;
		}
		set
		{
			Uxhx9yx71Fd = value;
			NWPx9eMTWLO("TorsionEccPercent");
		}
	}

	public ObservableCollection<SeismicStoryItem> Stories
	{
		[CompilerGenerated]
		get
		{
			return hFnx9SfDMNH;
		}
	}

	public ObservableCollection<ModalModeItem> ModalModes
	{
		[CompilerGenerated]
		get
		{
			return mAwx9W06X1L;
		}
	}

	public ObservableCollection<string> LoadPatterns
	{
		[CompilerGenerated]
		get
		{
			return cRNx98Djhuv;
		}
	}

	public ObservableCollection<SrssStoryResult> ResultsX
	{
		[CompilerGenerated]
		get
		{
			return m17x9uZsq20;
		}
	}

	public ObservableCollection<SrssStoryResult> ResultsY
	{
		[CompilerGenerated]
		get
		{
			return TOPx91dt9cO;
		}
	}

	public List<SpectrumPoint> SpectrumPoints
	{
		get
		{
			return Jtlx97oWmlo;
		}
		set
		{
			Jtlx97oWmlo = value;
			NWPx9eMTWLO("SpectrumPoints");
		}
	}

	public EquivalentLateralForceResult? ResultX
	{
		[CompilerGenerated]
		get
		{
			return vrQx9OMqEHL;
		}
		[CompilerGenerated]
		private set
		{
			vrQx9OMqEHL = value;
		}
	}

	public EquivalentLateralForceResult? ResultY
	{
		[CompilerGenerated]
		get
		{
			return lAyx9q4UWiE;
		}
		[CompilerGenerated]
		private set
		{
			lAyx9q4UWiE = value;
		}
	}

	public SeismicDesignParameters? LastParams
	{
		[CompilerGenerated]
		get
		{
			return RXPx9gmJ6wI;
		}
		[CompilerGenerated]
		private set
		{
			RXPx9gmJ6wI = value;
		}
	}

	public ModalResponseSpectrumResult? RsaResult
	{
		[CompilerGenerated]
		get
		{
			return BpPx9aBcoJ2;
		}
		[CompilerGenerated]
		private set
		{
			BpPx9aBcoJ2 = value;
		}
	}

	public double Ag
	{
		get
		{
			return JC7x9EKnQcf;
		}
		set
		{
			JC7x9EKnQcf = value;
			NWPx9eMTWLO("Ag");
		}
	}

	public string AgClass
	{
		get
		{
			return WKdxxnwCYoB;
		}
		set
		{
			WKdxxnwCYoB = value;
			NWPx9eMTWLO("AgClass");
		}
	}

	public string MethodCheck
	{
		get
		{
			return UGPxxsIh2nt;
		}
		set
		{
			UGPxxsIh2nt = value;
			NWPx9eMTWLO("MethodCheck");
		}
	}

	public double BuildingH
	{
		get
		{
			return sYlx94VEkeN;
		}
		set
		{
			sYlx94VEkeN = value;
			NWPx9eMTWLO("BuildingH");
		}
	}

	public double TotalMass
	{
		get
		{
			return l6Ax9o07bQp;
		}
		set
		{
			l6Ax9o07bQp = value;
			NWPx9eMTWLO("TotalMass");
		}
	}

	public double T1X
	{
		get
		{
			return h0cx9kR6aDL;
		}
		set
		{
			h0cx9kR6aDL = value;
			NWPx9eMTWLO("T1X");
		}
	}

	public double T1Y
	{
		get
		{
			return KpGx9A2U9f3;
		}
		set
		{
			KpGx9A2U9f3 = value;
			NWPx9eMTWLO("T1Y");
		}
	}

	public double SdT1X
	{
		get
		{
			return MH8x9FUrQMc;
		}
		set
		{
			MH8x9FUrQMc = value;
			NWPx9eMTWLO("SdT1X");
		}
	}

	public double SdT1Y
	{
		get
		{
			return UKJx9YTOPup;
		}
		set
		{
			UKJx9YTOPup = value;
			NWPx9eMTWLO("SdT1Y");
		}
	}

	public double FbX
	{
		get
		{
			return oJIx9doUOMD;
		}
		set
		{
			oJIx9doUOMD = value;
			NWPx9eMTWLO("FbX");
		}
	}

	public double FbY
	{
		get
		{
			return SGZx9ptBjq4;
		}
		set
		{
			SGZx9ptBjq4 = value;
			NWPx9eMTWLO("FbY");
		}
	}

	public double LambdaX
	{
		get
		{
			return nSBx9tHOSXi;
		}
		set
		{
			nSBx9tHOSXi = value;
			NWPx9eMTWLO("LambdaX");
		}
	}

	public double LambdaY
	{
		get
		{
			return iZEx9zYvWYe;
		}
		set
		{
			iZEx9zYvWYe = value;
			NWPx9eMTWLO("LambdaY");
		}
	}

	public double EtaValue
	{
		get
		{
			return gf9xxVVnJ5A;
		}
		set
		{
			gf9xxVVnJ5A = value;
			NWPx9eMTWLO("EtaValue");
		}
	}

	public string PatternEX
	{
		get
		{
			return nKDxxH589iB;
		}
		set
		{
			nKDxxH589iB = value;
			NWPx9eMTWLO("PatternEX");
			NWPx9eMTWLO("AssignButtonText");
		}
	}

	public string PatternEY
	{
		get
		{
			return vpixxUnNGRg;
		}
		set
		{
			vpixxUnNGRg = value;
			NWPx9eMTWLO("PatternEY");
			NWPx9eMTWLO("AssignButtonText");
		}
	}

	public bool IncludeTorsion
	{
		get
		{
			return KQmxxLVnfof;
		}
		set
		{
			KQmxxLVnfof = value;
			NWPx9eMTWLO("IncludeTorsion");
		}
	}

	public string ScaleFactor
	{
		get
		{
			return vNnxxCsc4gd;
		}
		set
		{
			vNnxxCsc4gd = value;
			NWPx9eMTWLO("ScaleFactor");
		}
	}

	private double ScaleFactorValue
	{
		get
		{
			if (!double.TryParse((vNnxxCsc4gd ?? "1").Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out var result) || !(result > 0.0))
			{
				return 1.0;
			}
			return result;
		}
	}

	public bool UseSrssForceMode
	{
		get
		{
			return KLkxxivbjc2;
		}
		set
		{
			if (KLkxxivbjc2 != value)
			{
				KLkxxivbjc2 = value;
				NWPx9eMTWLO("UseSrssForceMode");
				NWPx9eMTWLO("IsLateralForceMode");
				NWPx9eMTWLO("AssignButtonText");
				NWPx9eMTWLO("CurrentModeNote");
				NWPx9eMTWLO("CurrentTableTitleX");
				NWPx9eMTWLO("CurrentTableTitleY");
				NWPx9eMTWLO("FormulaExplanation");
				SaExMo63i6U();
				W2gxMkP43LQ();
			}
		}
	}

	public bool IsLateralForceMode
	{
		get
		{
			return !KLkxxivbjc2;
		}
		set
		{
			UseSrssForceMode = !value;
		}
	}

	public string AssignButtonText
	{
		get
		{
			if (!KLkxxivbjc2)
			{
				return $"Gán Fi vào tâm tầng ({PatternEX} / {PatternEY})";
			}
			return $"Gán Fi (SRSS) vào tâm tầng ({PatternEX} / {PatternEY})";
		}
	}

	public string CurrentModeNote
	{
		get
		{
			if (KLkxxivbjc2)
			{
				return $"Lực từng tầng tổ hợp từ {RsaResult?.ConsideredModesCountX ?? 3} mode: F_i = √(F_1² + F_2² + ...). Đẩy lực tĩnh tương đương trực tiếp vào ETABS.";
			}
			return $"Lực F_i phân bố tam giác từ cắt đáy F_b = {FbX:0.0} kN (dựa trên chu kỳ cơ bản T₁).";
		}
	}

	public string CurrentTableTitleX
	{
		get
		{
			if (KLkxxivbjc2)
			{
				return $"Bảng lực tầng phương X — Phổ phản ứng tổ hợp SRSS ({RsaResult?.ConsideredModesCountX ?? 3} Mode)";
			}
			return "Bảng lực tầng phương X — Tĩnh lực ngang tương đương (Mục 4.3.3.2)";
		}
	}

	public string CurrentTableTitleY
	{
		get
		{
			if (KLkxxivbjc2)
			{
				return $"Bảng lực tầng phương Y — Phổ phản ứng tổ hợp SRSS ({RsaResult?.ConsideredModesCountY ?? 3} Mode)";
			}
			return "Bảng lực tầng phương Y — Tĩnh lực ngang tương đương (Mục 4.3.3.2)";
		}
	}

	public string FormulaExplanation
	{
		get
		{
			if (KLkxxivbjc2)
			{
				return "Công thức: F_i = √(∑ F_ij²) | M_ai = F_i · 0.05L";
			}
			return "Công thức: F_i = F_b · (z_i · m_i) / ∑(z_j · m_j) | M_ai = F_i · 0.05L";
		}
	}

	public string SelectedRightView
	{
		get
		{
			return ACjxxeAwDxP;
		}
		set
		{
			if (ACjxxeAwDxP != value)
			{
				ACjxxeAwDxP = value;
				NWPx9eMTWLO("SelectedRightView");
				NWPx9eMTWLO("IsViewX");
				NWPx9eMTWLO("IsViewY");
				NWPx9eMTWLO("IsViewSpectrum");
				NWPx9eMTWLO("IsTableView");
				NWPx9eMTWLO("ActiveStoryResults");
				rWExMA2lNh6();
			}
		}
	}

	public bool IsViewX
	{
		get
		{
			return ACjxxeAwDxP == "X";
		}
		set
		{
			if (value)
			{
				SelectedRightView = "X";
			}
		}
	}

	public bool IsViewY
	{
		get
		{
			return ACjxxeAwDxP == "Y";
		}
		set
		{
			if (value)
			{
				SelectedRightView = "Y";
			}
		}
	}

	public bool IsViewSpectrum
	{
		get
		{
			return ACjxxeAwDxP == "Spectrum";
		}
		set
		{
			if (value)
			{
				SelectedRightView = "Spectrum";
			}
		}
	}

	public bool IsTableView => ACjxxeAwDxP != "Spectrum";

	public bool ShowModeDetail
	{
		get
		{
			return I8SxxlfP7RD;
		}
		set
		{
			I8SxxlfP7RD = value;
			NWPx9eMTWLO("ShowModeDetail");
			rWExMA2lNh6();
		}
	}

	public bool IsSrssSummaryVisible
	{
		get
		{
			if (!KLkxxivbjc2)
			{
				return false;
			}
			return !I8SxxlfP7RD;
		}
	}

	public bool IsModeDetailVisible
	{
		get
		{
			if (!KLkxxivbjc2)
			{
				return false;
			}
			return I8SxxlfP7RD;
		}
	}

	public bool IsLateralModeVisible => !KLkxxivbjc2;

	public ObservableCollection<SrssStoryResult> ActiveStoryResults
	{
		get
		{
			if (ACjxxeAwDxP == "Y")
			{
				return ResultsY;
			}
			return ResultsX;
		}
	}

	public string TableTitleText
	{
		get
		{
			string text = ((ACjxxeAwDxP == "Y") ? "Y" : "X");
			if (!KLkxxivbjc2)
			{
				return "Bảng lực tầng phương " + text + " — Phương pháp Tĩnh lực ngang (Fb)";
			}
			int value = ((text == "X") ? RsaResult?.ConsideredModesCountX : RsaResult?.ConsideredModesCountY) ?? 3;
			return $"Bảng lực tầng phương {text} — Phổ phản ứng tổ hợp SRSS ({value} Mode)";
		}
	}

	public string FormulaText
	{
		get
		{
			if (KLkxxivbjc2)
			{
				return "Công thức: F_i = √(F_i1² + F_i2² + F_i3²) | M_ai = F_i · 0.05L";
			}
			return "Công thức: F_i = F_b · (z_i · m_i) / ∑(z_j · m_j) | M_ai = F_i · 0.05L";
		}
	}

	public string StandardReferenceText
	{
		get
		{
			if (!KLkxxivbjc2)
			{
				return "TCVN 9386-1:2025 Mục 4.3.3.2";
			}
			return "TCVN 9386-1:2025 Mục 4.3.3.3";
		}
	}

	public double TotalActiveMass => ActiveStoryResults?.Sum((SrssStoryResult s) => s.Mass) ?? 0.0;

	public double TotalActiveFi => ActiveStoryResults?.Sum((SrssStoryResult s) => s.Fi) ?? 0.0;

	public double TotalActiveMai => ActiveStoryResults?.Sum((SrssStoryResult s) => s.Mai) ?? 0.0;

	public double TotalActiveZM => ActiveStoryResults?.Sum((SrssStoryResult s) => s.ZM) ?? 0.0;

	public string RsCaseX
	{
		get
		{
			return vlIxxMswM09;
		}
		set
		{
			vlIxxMswM09 = value;
			NWPx9eMTWLO("RsCaseX");
		}
	}

	public string RsCaseY
	{
		get
		{
			return j0xxx9C2wDh;
		}
		set
		{
			j0xxx9C2wDh = value;
			NWPx9eMTWLO("RsCaseY");
		}
	}

	public string RsFunctionName
	{
		get
		{
			return t5Wxxx7dYMk;
		}
		set
		{
			t5Wxxx7dYMk = value;
			NWPx9eMTWLO("RsFunctionName");
		}
	}

	public ObservableCollection<string> ResponseSpectrumCaseNames
	{
		[CompilerGenerated]
		get
		{
			return PCXxxmwccFp;
		}
	}

	public bool UseExistingRsCase
	{
		get
		{
			return qXWxxjpy7vh;
		}
		set
		{
			qXWxxjpy7vh = value;
			NWPx9eMTWLO("UseExistingRsCase");
			NWPx9eMTWLO("RsButtonText");
		}
	}

	public bool UseDesignSpectrum
	{
		get
		{
			return qkoxxNgX4UP;
		}
		set
		{
			qkoxxNgX4UP = value;
			NWPx9eMTWLO("UseDesignSpectrum");
		}
	}

	public IEnumerable<object> MassCombinationRows => SeismicReferenceData.dyKxMsLDSkW.Select(((string Category, double Phi, double Psi2, double PsiE) m) => new { m.Category, m.Phi, m.Psi2, m.PsiE });

	public IEnumerable<object> CtRows => SeismicReferenceData.ClexMnoPaU5.Select(((string Label, double Ct) c) => new { c.Label, c.Ct });

	public string ZoneSearchText
	{
		get
		{
			return hZtxxc7foQS;
		}
		set
		{
			hZtxxc7foQS = value;
			NWPx9eMTWLO("ZoneSearchText");
			NWPx9eMTWLO("FilteredZoneRows");
		}
	}

	public IEnumerable<object> FilteredZoneRows
	{
		get
		{
			var source = SeismicReferenceData.Provinces.SelectMany((SeismicProvince p) => p.Locations.Select((SeismicLocation l) => new
			{
				Province = p.Name,
				Location = l.Name,
				AgR = l.AgR
			}));
			if (!string.IsNullOrWhiteSpace(hZtxxc7foQS))
			{
				string k = hZtxxc7foQS.Trim();
				return source.Where(r => r.Province.IndexOf(k, StringComparison.CurrentCultureIgnoreCase) >= 0 || r.Location.IndexOf(k, StringComparison.CurrentCultureIgnoreCase) >= 0).ToList();
			}
			return source.ToList();
		}
	}

	public List<SeismicParameterInfo> ParameterExplanations
	{
		[CompilerGenerated]
		get
		{
			return eMvxxTlhnWS;
		}
	}

	public ICommand ReadFromSoftwareCommand
	{
		[CompilerGenerated]
		get
		{
			return MFCxx3f2Ifd;
		}
	}

	public ICommand CalculateCommand
	{
		[CompilerGenerated]
		get
		{
			return IpLxxZ8Nqnv;
		}
	}

	public ICommand AssignForcesCommand
	{
		[CompilerGenerated]
		get
		{
			return OGVxxPIcIXQ;
		}
	}

	public ICommand CopyFxCommand
	{
		[CompilerGenerated]
		get
		{
			return SJCxxRS85qP;
		}
	}

	public ICommand CopyFyCommand
	{
		[CompilerGenerated]
		get
		{
			return HLvxxJoSw6e;
		}
	}

	public ICommand CreateRsCaseCommand
	{
		[CompilerGenerated]
		get
		{
			return BwnxxDr1vHX;
		}
	}

	public ICommand LoadRsCasesCommand
	{
		[CompilerGenerated]
		get
		{
			return rOSxxbye7va;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return nmBxxvVETXr;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return KkpxxBuCL1t;
		}
	}

	public ICommand ExportSpectrumTxtCommand
	{
		[CompilerGenerated]
		get
		{
			return EHixxG5ojVG;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private ISeismicSoftwareConnector jDBxMKDATEP()
	{
		if (IsRobot)
		{
			return new RobotSeismicConnector();
		}
		return new EtabsSeismicConnector();
	}

	private bool zUJxMEVaA43(ISeismicSoftwareConnector taXE0hxMB56BMjMZpmx1_0)
	{
		if (taXE0hxMB56BMjMZpmx1_0.qnghh68d05Q())
		{
			if (MessageBox.Show("Model ETABS đang bị khóa (đã có kết quả phân tích) nên không thể gán tải / tạo load case.\n\nMở khóa model sẽ xóa kết quả phân tích hiện có (cần chạy lại). Tiếp tục?", "Model đang khóa", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				if (taXE0hxMB56BMjMZpmx1_0.UhLhhrJjvI0())
				{
					return true;
				}
				MessageBox.Show("Không mở khóa được model. Hãy vào ETABS: Analyze > Unlock Model rồi thực hiện lại.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return false;
			}
			return false;
		}
		return true;
	}

	public void MfMxM4tIwfP()
	{
		try
		{
			ThuyetMinhHtml = SeismicReportHtmlBuilder.cEuxxYt6WlU(this, k6kx9P1vlKe);
		}
		catch (Exception ex)
		{
			ThuyetMinhHtml = "<html><body><p>Lỗi sinh thuyết minh: " + ex.Message + "</p></body></html>";
		}
	}

	private void SaExMo63i6U()
	{
		if (!KLkxxivbjc2)
		{
			if (PatternEX == "EX_SRSS")
			{
				PatternEX = "EX";
			}
			if (PatternEY == "EY_SRSS")
			{
				PatternEY = "EY";
			}
		}
		else
		{
			if (PatternEX == "EX")
			{
				PatternEX = "EX_SRSS";
			}
			if (PatternEY == "EY")
			{
				PatternEY = "EY_SRSS";
			}
		}
	}

	public void W2gxMkP43LQ()
	{
		ResultsX.Clear();
		ResultsY.Clear();
		if (!KLkxxivbjc2 || RsaResult == null || RsaResult.SrssStoriesX.Count <= 0)
		{
			if (ResultX != null && ResultY != null)
			{
				foreach (SrssStoryResult item in ResultX.Stories.OrderByDescending((SrssStoryResult r) => r.Z))
				{
					ResultsX.Add(item);
				}
				foreach (SrssStoryResult item2 in ResultY.Stories.OrderByDescending((SrssStoryResult r) => r.Z))
				{
					ResultsY.Add(item2);
				}
			}
		}
		else
		{
			foreach (SrssStoryResult item3 in RsaResult.SrssStoriesX.OrderByDescending((SrssStoryResult r) => r.Z))
			{
				ResultsX.Add(item3);
			}
			foreach (SrssStoryResult item4 in RsaResult.SrssStoriesY.OrderByDescending((SrssStoryResult r) => r.Z))
			{
				ResultsY.Add(item4);
			}
		}
		NWPx9eMTWLO("ActiveStoryResults");
		rWExMA2lNh6();
	}

	public void rWExMA2lNh6()
	{
		NWPx9eMTWLO("TableTitleText");
		NWPx9eMTWLO("FormulaText");
		NWPx9eMTWLO("StandardReferenceText");
		NWPx9eMTWLO("IsSrssSummaryVisible");
		NWPx9eMTWLO("IsModeDetailVisible");
		NWPx9eMTWLO("IsLateralModeVisible");
		NWPx9eMTWLO("TotalActiveMass");
		NWPx9eMTWLO("TotalActiveFi");
		NWPx9eMTWLO("TotalActiveMai");
		NWPx9eMTWLO("TotalActiveZM");
	}

	public SeismicLoadViewModel()
	{
		MFCxx3f2Ifd = new RelayCommand(rWCxMpvGOLE);
		IpLxxZ8Nqnv = new RelayCommand(rWMx9Vc65T3);
		OGVxxPIcIXQ = new RelayCommand(CZOx9s89SSJ);
		SJCxxRS85qP = new RelayCommand((object object_1) =>
		{
			zMDx9HQ8o3E("X");
		});
		HLvxxJoSw6e = new RelayCommand((object object_1) =>
		{
			zMDx9HQ8o3E("Y");
		});
		BwnxxDr1vHX = new RelayCommand(t1Ix9Ut2yIE);
		rOSxxbye7va = new RelayCommand(CH9xMdLWuhZ);
		nmBxxvVETXr = new RelayCommand(VCFx9LysRvP);
		KkpxxBuCL1t = new RelayCommand(Gkqx9CX8CZC);
		EHixxG5ojVG = new RelayCommand(bNix9idWW32);
		SelectedPresetIndex = 1;
		if (Provinces.Count > 0)
		{
			SelectedProvince = Provinces[0];
		}
		CJRxMFZsFHy();
	}

	private void CJRxMFZsFHy()
	{
		if (Stories.Count == 0)
		{
			Stories.Add(new SeismicStoryItem
			{
				StoryName = "Tầng 5",
				Elevation = 17.5,
				StoryHeight = 3.3,
				Mass = 320.0,
				Lx = 24.0,
				Ly = 16.0,
				IsIncluded = true
			});
			Stories.Add(new SeismicStoryItem
			{
				StoryName = "Tầng 4",
				Elevation = 14.2,
				StoryHeight = 3.3,
				Mass = 350.0,
				Lx = 24.0,
				Ly = 16.0,
				IsIncluded = true
			});
			Stories.Add(new SeismicStoryItem
			{
				StoryName = "Tầng 3",
				Elevation = 10.9,
				StoryHeight = 3.3,
				Mass = 360.0,
				Lx = 24.0,
				Ly = 16.0,
				IsIncluded = true
			});
			Stories.Add(new SeismicStoryItem
			{
				StoryName = "Tầng 2",
				Elevation = 7.6,
				StoryHeight = 3.6,
				Mass = 370.0,
				Lx = 24.0,
				Ly = 16.0,
				IsIncluded = true
			});
			Stories.Add(new SeismicStoryItem
			{
				StoryName = "Tầng 1",
				Elevation = 4.0,
				StoryHeight = 4.0,
				Mass = 380.0,
				Lx = 24.0,
				Ly = 16.0,
				IsIncluded = true
			});
		}
		zfCxMYiqmkJ();
	}

	private void zfCxMYiqmkJ()
	{
		if (ModalModes.Count <= 0)
		{
			ModalModes.Add(new ModalModeItem
			{
				ModeId = 1,
				Period = 1.05,
				Frequency = 0.952,
				MassRatioX = 68.5,
				MassRatioY = 0.2,
				IsSelectedX = true,
				IsSelectedY = false
			});
			ModalModes.Add(new ModalModeItem
			{
				ModeId = 2,
				Period = 0.98,
				Frequency = 1.02,
				MassRatioX = 0.3,
				MassRatioY = 66.8,
				IsSelectedX = false,
				IsSelectedY = true
			});
			ModalModes.Add(new ModalModeItem
			{
				ModeId = 3,
				Period = 0.85,
				Frequency = 1.176,
				MassRatioX = 0.1,
				MassRatioY = 0.1,
				IsSelectedX = false,
				IsSelectedY = false
			});
			ModalModes.Add(new ModalModeItem
			{
				ModeId = 4,
				Period = 0.35,
				Frequency = 2.857,
				MassRatioX = 14.2,
				MassRatioY = 0.1,
				IsSelectedX = true,
				IsSelectedY = false
			});
			ModalModes.Add(new ModalModeItem
			{
				ModeId = 5,
				Period = 0.32,
				Frequency = 3.125,
				MassRatioX = 0.1,
				MassRatioY = 15.0,
				IsSelectedX = false,
				IsSelectedY = true
			});
			ModalModes.Add(new ModalModeItem
			{
				ModeId = 6,
				Period = 0.19,
				Frequency = 5.263,
				MassRatioX = 7.1,
				MassRatioY = 0.1,
				IsSelectedX = true,
				IsSelectedY = false
			});
			ModalModes.Add(new ModalModeItem
			{
				ModeId = 7,
				Period = 0.18,
				Frequency = 5.556,
				MassRatioX = 0.1,
				MassRatioY = 6.9,
				IsSelectedX = false,
				IsSelectedY = true
			});
		}
	}

	private void CH9xMdLWuhZ(object? object_1)
	{
		if (IsRobot)
		{
			return;
		}
		EtabsSeismicConnector etabsSeismicConnector = null;
		try
		{
			etabsSeismicConnector = new EtabsSeismicConnector();
			if (!etabsSeismicConnector.IsConnected)
			{
				throw new Exception("ETABS chưa mở.");
			}
			List<string> list = etabsSeismicConnector.lZMhhwv819Y();
			ResponseSpectrumCaseNames.Clear();
			foreach (string item in list)
			{
				ResponseSpectrumCaseNames.Add(item);
			}
			if (list.Count != 0)
			{
				if (!list.Contains(RsCaseX, StringComparer.OrdinalIgnoreCase))
				{
					RsCaseX = list[0];
				}
				if (!list.Contains(RsCaseY, StringComparer.OrdinalIgnoreCase))
				{
					RsCaseY = ((list.Count > 1) ? list[1] : list[0]);
				}
				MessageBox.Show($"Đã đọc {list.Count} Response Spectrum Case.\nCase X: {RsCaseX}\nCase Y: {RsCaseY}", "Đọc Case RS", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show("Không tìm thấy Response Spectrum Case trong ETABS.", "Đọc Case RS", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Không đọc được Case RS: " + ex.Message, "Đọc Case RS", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		finally
		{
			etabsSeismicConnector?.Close();
		}
	}

	private void rWCxMpvGOLE(object? object_1)
	{
		ISeismicSoftwareConnector iSeismicSoftwareConnector = null;
		try
		{
			iSeismicSoftwareConnector = jDBxMKDATEP();
			if (!iSeismicSoftwareConnector.IsConnected)
			{
				throw new Exception("Phần mềm chưa mở hoặc chưa có model đang hoạt động.");
			}
			ConnectionStatus = "Đã kết nối — " + iSeismicSoftwareConnector.CrthhRp9b5u();
			List<SeismicStoryItem> list = iSeismicSoftwareConnector.TOyhhJZZlB8();
			Dictionary<string, double> dictionary = iSeismicSoftwareConnector.jBXhhD50ChS();
			KdMx95guLZe = iSeismicSoftwareConnector.IN5hhGSLrEm();
			Stories.Clear();
			foreach (SeismicStoryItem s in list)
			{
				if (!(s.Lx > 0.0) || s.Ly <= 0.0)
				{
					var (lx, ly) = iSeismicSoftwareConnector.L25hhBy9eu3(s.StoryName);
					s.Lx = lx;
					s.Ly = ly;
				}
				if (dictionary.TryGetValue(s.StoryName, out var value))
				{
					s.Mass = value;
				}
				(string, string, double, double) tuple2 = KdMx95guLZe.FirstOrDefault(((string Story, string Diaphragm, double CenterX, double CenterY) d) => string.Equals(d.Story, s.StoryName, StringComparison.OrdinalIgnoreCase));
				if (!string.IsNullOrEmpty(tuple2.Item1))
				{
					s.CenterX = tuple2.Item3;
					s.CenterY = tuple2.Item4;
				}
				s.IsIncluded = s.Elevation - GroundToZ0 > 0.01;
				Stories.Add(s);
			}
			ModalModes.Clear();
			foreach (ModalModeItem item in iSeismicSoftwareConnector.ELrhhbZ2d4B())
			{
				ModalModes.Add(item);
			}
			VeFx9KoUyO4 = iSeismicSoftwareConnector.M4VhhvhHJHk();
			if (ModalModes.Count > 0)
			{
				foreach (ModalModeItem item2 in (!ModalModes.Any((ModalModeItem m) => m.MassRatioX > 0.0)) ? ModalModes.Take(3).ToList() : ModalModes.OrderByDescending((ModalModeItem m) => m.MassRatioX).Take(3).ToList())
				{
					item2.IsSelectedX = true;
				}
				foreach (ModalModeItem item3 in ModalModes.Any((ModalModeItem m) => m.MassRatioY > 0.0) ? ModalModes.OrderByDescending((ModalModeItem m) => m.MassRatioY).Take(3).ToList() : ModalModes.Take(3).ToList())
				{
					item3.IsSelectedY = true;
				}
			}
			LoadPatterns.Clear();
			foreach (var item4 in iSeismicSoftwareConnector.I1Rhhho3W6F())
			{
				LoadPatterns.Add(item4.Item1);
			}
			string text = LoadPatterns.FirstOrDefault((string p) => p.Equals("EX", StringComparison.OrdinalIgnoreCase) || p.Equals("QX", StringComparison.OrdinalIgnoreCase));
			string text2 = LoadPatterns.FirstOrDefault((string p) => p.Equals("EY", StringComparison.OrdinalIgnoreCase) || p.Equals("QY", StringComparison.OrdinalIgnoreCase));
			if (text != null)
			{
				PatternEX = text;
			}
			if (text2 != null)
			{
				PatternEY = text2;
			}
			if (dictionary.Count == 0)
			{
				MessageBox.Show("Không đọc được khối lượng tầng (model chưa chạy phân tích?).\nVui lòng nhập khối lượng mi (tấn) thủ công vào bảng tầng.", "Thiếu khối lượng", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			ConnectionStatus = "Lỗi kết nối";
			MessageBox.Show("Không thể đọc dữ liệu từ phần mềm kết cấu:\n" + ex.Message, "Lỗi kết nối", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		finally
		{
			iSeismicSoftwareConnector?.Close();
		}
	}

	private SeismicDesignParameters ucWxMtouEqu()
	{
		return new SeismicDesignParameters
		{
			AgR = AgR,
			GammaI = GammaI,
			SpectrumType = SpectrumType,
			Ground = GroundTypes[Math.Max(0, Math.Min(SelectedGroundIndex, GroundTypes.Length - 1))],
			Q = ((Q <= 0.0) ? 1.5 : Q),
			Beta = Beta,
			DampingPercent = DampingPercent,
			Ct = Ct,
			UseModalPeriod = UseModalPeriod,
			GroundToZ0 = GroundToZ0,
			TorsionEccRatio = TorsionEccPercent / 100.0
		};
	}

	private double G1vxMzPJN4H(string string_13, double double_22)
	{
		if (UseModalPeriod)
		{
			ModalModeItem modalModeItem2 = ((string_13 == "X") ? (from m in ModalModes
				where m.IsSelectedX && m.Period > 0.0
				orderby m.Period descending
				select m).FirstOrDefault() : (from m in ModalModes
				where m.IsSelectedY && m.Period > 0.0
				orderby m.Period descending
				select m).FirstOrDefault());
			if (modalModeItem2 != null && !(modalModeItem2.Period <= 0.0))
			{
				return modalModeItem2.Period;
			}
			double num = ((!(string_13 == "X")) ? T1YManual : T1XManual);
			if (num > 0.0)
			{
				return num;
			}
		}
		return SeismicLoadCalculator.rNHxMloRhBQ(Ct, double_22);
	}

	private void rWMx9Vc65T3(object? object_1)
	{
		try
		{
			List<SeismicStoryItem> list = Stories.Where((SeismicStoryItem s) => s.IsIncluded).ToList();
			if (list.Count == 0)
			{
				MessageBox.Show("Chưa có tầng nào được chọn tính. Hãy đọc dữ liệu hoặc nhập thủ công.", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else if (!list.Any((SeismicStoryItem s) => s.Mass <= 0.0))
			{
				if (GammaI > 0.0)
				{
					SeismicDesignParameters seismicDesignParameters = ucWxMtouEqu();
					List<SeismicStoryItem> list2 = (from seismicStoryItem_0 in list
						select new SeismicStoryItem
						{
							StoryName = seismicStoryItem_0.StoryName,
							Elevation = Math.Round(seismicStoryItem_0.Elevation - GroundToZ0, 3),
							StoryHeight = seismicStoryItem_0.StoryHeight,
							Mass = seismicStoryItem_0.Mass,
							Lx = seismicStoryItem_0.Lx,
							Ly = seismicStoryItem_0.Ly,
							IsIncluded = true
						} into s
						orderby s.Elevation
						select s).ToList();
					double double_ = (BuildingH = list2.Last().Elevation);
					double num = G1vxMzPJN4H("X", double_);
					double num2 = G1vxMzPJN4H("Y", double_);
					seismicDesignParameters.T1X = num;
					seismicDesignParameters.T1Y = num2;
					LastParams = seismicDesignParameters;
					Ag = seismicDesignParameters.Ag;
					AgClass = SeismicLoadCalculator.ifCxM9tRHPv(seismicDesignParameters.Ag);
					EtaValue = SeismicLoadCalculator.Eta(seismicDesignParameters.DampingPercent);
					double num3 = Math.Min(4.0 * seismicDesignParameters.Ground.TC, 2.0);
					bool flag = num <= num3;
					bool flag2 = num2 <= num3;
					MethodCheck = ((flag & flag2) ? $"PP lực ngang: T₁ ≤ min(4T_C; 2,0s) = {num3:0.00}s — ĐẠT (X: {num:0.00}s, Y: {num2:0.00}s)" : $"PP lực ngang: T₁ > {num3:0.00}s ở phương {((!flag) ? "X " : "")}{(flag2 ? "" : "Y")} — phải dùng phổ phản ứng dạng dao động (4.3.3.3)");
					ResultX = jq3x9mguEbT.ms4xMx0RTqh(seismicDesignParameters, list2, "X", num);
					ResultY = jq3x9mguEbT.ms4xMx0RTqh(seismicDesignParameters, list2, "Y", num2);
					T1X = num;
					T1Y = num2;
					SdT1X = ResultX.SdT1;
					SdT1Y = ResultY.SdT1;
					FbX = ResultX.Fb;
					FbY = ResultY.Fb;
					LambdaX = ResultX.Lambda;
					LambdaY = ResultY.Lambda;
					TotalMass = ResultX.TotalMass;
					RsaResult = jq3x9mguEbT.hllxMmQmBvx(seismicDesignParameters, list2, ModalModes.ToList(), VeFx9KoUyO4);
					SpectrumPoints = jq3x9mguEbT.zNtxMeIusWa(seismicDesignParameters);
					W2gxMkP43LQ();
					NWPx9eMTWLO("CurrentModeNote");
					NWPx9eMTWLO("CurrentTableTitleX");
					NWPx9eMTWLO("CurrentTableTitleY");
					NWPx9eMTWLO("AssignButtonText");
					MfMxM4tIwfP();
					if (seismicDesignParameters.Ag < 0.04)
					{
						MessageBox.Show(AgClass, "Lưu ý", MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}
				}
				else
				{
					MessageBox.Show("γI = 0 (cấp IV) — công trình không yêu cầu tính kháng chấn.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
			}
			else
			{
				MessageBox.Show("Một số tầng chưa có khối lượng mi (tấn). Vui lòng nhập đầy đủ.", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi tính toán:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private List<StoryLateralLoad> fiax9nsn16t(IEnumerable<SrssStoryResult> ienumerable_0, string string_13)
	{
		List<StoryLateralLoad> list = new List<StoryLateralLoad>();
		double scaleFactorValue = ScaleFactorValue;
		foreach (SrssStoryResult H7ebLT08Ve6 in ienumerable_0)
		{
			(string, string, double, double) tuple = KdMx95guLZe.FirstOrDefault(((string Story, string Diaphragm, double CenterX, double CenterY) d) => string.Equals(d.Story, H7ebLT08Ve6.StoryName, StringComparison.OrdinalIgnoreCase));
			SeismicStoryItem seismicStoryItem2 = Stories.FirstOrDefault((SeismicStoryItem s) => string.Equals(s.StoryName, H7ebLT08Ve6.StoryName, StringComparison.OrdinalIgnoreCase));
			double x = (string.IsNullOrEmpty(tuple.Item1) ? (seismicStoryItem2?.CenterX ?? 0.0) : tuple.Item3);
			double y = ((!string.IsNullOrEmpty(tuple.Item1)) ? tuple.Item4 : (seismicStoryItem2?.CenterY ?? 0.0));
			list.Add(new StoryLateralLoad
			{
				Story = H7ebLT08Ve6.StoryName,
				qXYxMZm3Dqo = (string.IsNullOrEmpty(tuple.Item2) ? "D1" : tuple.Item2),
				Fx = ((!(string_13 == "X")) ? 0.0 : (H7ebLT08Ve6.Fi * scaleFactorValue)),
				Fy = ((!(string_13 == "Y")) ? 0.0 : (H7ebLT08Ve6.Fi * scaleFactorValue)),
				Mz = ((!IncludeTorsion) ? 0.0 : (H7ebLT08Ve6.Mai * scaleFactorValue)),
				X = x,
				Y = y
			});
		}
		return list;
	}

	private void CZOx9s89SSJ(object? object_1)
	{
		if (ResultsX.Count != 0 || ResultsY.Count != 0)
		{
			ISeismicSoftwareConnector iSeismicSoftwareConnector = null;
			try
			{
				iSeismicSoftwareConnector = jDBxMKDATEP();
				if (!iSeismicSoftwareConnector.IsConnected)
				{
					throw new Exception("Phần mềm chưa mở.");
				}
				if (iSeismicSoftwareConnector.VtLhhQ1sZwT())
				{
					if (!zUJxMEVaA43(iSeismicSoftwareConnector))
					{
						return;
					}
					if (KdMx95guLZe.Count == 0)
					{
						KdMx95guLZe = iSeismicSoftwareConnector.IN5hhGSLrEm();
					}
					List<string> list = new List<string>();
					int num = 0;
					(string, ObservableCollection<SrssStoryResult>, string)[] array = new (string, ObservableCollection<SrssStoryResult>, string)[2]
					{
						(PatternEX, ResultsX, "X"),
						(PatternEY, ResultsY, "Y")
					};
					for (int i = 0; i < array.Length; i++)
					{
						var (text, observableCollection, text2) = array[i];
						if (string.IsNullOrWhiteSpace(text) || observableCollection.Count == 0)
						{
							continue;
						}
						var (flag, item) = iSeismicSoftwareConnector.DirhhXGXGYc(text);
						list.Add(item);
						if (flag)
						{
							var (flag2, text3) = iSeismicSoftwareConnector.GIfhh0JRCm9(text, fiax9nsn16t(observableCollection, text2));
							list.Add("Phương " + text2 + ": " + text3);
							if (flag2)
							{
								num++;
							}
						}
					}
					MessageBox.Show(string.Join("\n", list), (num <= 0) ? "Cảnh báo" : "Hoàn thành", MessageBoxButton.OK, (num <= 0) ? MessageBoxImage.Exclamation : MessageBoxImage.Asterisk);
					return;
				}
				throw new Exception("Không chuyển được đơn vị về kN.m.");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi gán tải:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			finally
			{
				iSeismicSoftwareConnector?.Close();
			}
		}
		MessageBox.Show("Chưa có kết quả. Vui lòng nhấn 'Tính toán' trước.", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private void zMDx9HQ8o3E(string string_13)
	{
		ObservableCollection<SrssStoryResult> observableCollection = ((!(string_13 == "X")) ? ResultsY : ResultsX);
		if (observableCollection.Count == 0)
		{
			MessageBox.Show("Chưa có kết quả phương " + string_13 + ".", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		double scaleFactorValue = ScaleFactorValue;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SrssStoryResult item in observableCollection)
		{
			stringBuilder.AppendLine((item.Fi * scaleFactorValue).ToString("F2", CultureInfo.InvariantCulture));
		}
		Clipboard.SetText(stringBuilder.ToString().TrimEnd('\r', '\n'));
		MessageBox.Show($"Đã copy {observableCollection.Count} giá trị F{string_13.ToLower()} (kN, hệ số {scaleFactorValue}).\nDán vào ETABS: Define > Load Patterns > Modify Lateral Load > User Loads.", "Copy thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void t1Ix9Ut2yIE(object? object_1)
	{
		if (SpectrumPoints.Count == 0 || LastParams == null)
		{
			MessageBox.Show("Chưa có phổ. Vui lòng nhấn 'Tính toán' trước.", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		ISeismicSoftwareConnector iSeismicSoftwareConnector = null;
		try
		{
			iSeismicSoftwareConnector = jDBxMKDATEP();
			if (!iSeismicSoftwareConnector.IsConnected)
			{
				throw new Exception("Phần mềm chưa mở.");
			}
			if (!zUJxMEVaA43(iSeismicSoftwareConnector))
			{
				return;
			}
			List<string> list = new List<string>();
			(string, int)[] array = new (string, int)[2]
			{
				(RsCaseX, 1),
				(RsCaseY, 2)
			};
			for (int i = 0; i < array.Length; i++)
			{
				var (text, direction) = array[i];
				if (!string.IsNullOrWhiteSpace(text))
				{
					string item = iSeismicSoftwareConnector.ERFhh2ohPff(new ResponseSpectrumCaseDefinition
					{
						CaseName = text.Trim(),
						YrdxMJJ9nrT = RsFunctionName.Trim(),
						Points = SpectrumPoints,
						UseDesignSpectrum = UseDesignSpectrum,
						Direction = direction,
						Vq3xMDnVTwl = TorsionEccPercent / 100.0,
						x03xMbjYYrH = DampingPercent / 100.0
					}).Item2;
					list.Add(item);
					if (IsRobot)
					{
						break;
					}
				}
			}
			if (!IsRobot)
			{
				try
				{
					List<string> list2 = iSeismicSoftwareConnector.lZMhhwv819Y();
					ResponseSpectrumCaseNames.Clear();
					foreach (string item2 in list2)
					{
						ResponseSpectrumCaseNames.Add(item2);
					}
				}
				catch
				{
				}
				list.Add("\n* Chi tiết được ghi tại: " + EtabsSeismicConnector.CuLxMW2VAJx);
			}
			MessageBox.Show(string.Join("\n", list), "Kết quả gán phổ phản ứng", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi gán phổ:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			iSeismicSoftwareConnector?.Close();
		}
	}

	private void VCFx9LysRvP(object? object_1)
	{
		if (ExportTemplate1 || ExportTemplate2 || ExportTemplate3)
		{
			string value = "HT_TaiDongDat";
			if (!ExportTemplate1 || !ExportTemplate2 || ExportTemplate3)
			{
				if (!ExportTemplate2 || ExportTemplate1 || ExportTemplate3)
				{
					if (!ExportTemplate1 || ExportTemplate2 || ExportTemplate3)
					{
						if (ExportTemplate3 && !ExportTemplate1 && !ExportTemplate2)
						{
							value = "HT_TaiDongDat_LucNgangTuongDuong";
						}
					}
					else
					{
						value = "HT_TaiDongDat_PhoThietKe";
					}
				}
				else
				{
					value = "HT_TaiDongDat_PhoDaoDong_RSA";
				}
			}
			else
			{
				value = "HT_TaiDongDat_2MauPho";
			}
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Excel Workbook (*.xlsx)|*.xlsx",
				FileName = $"{value}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
				Title = "Lưu thuyết minh tải động đất TCVN 9386 (Excel)"
			};
			if (saveFileDialog.ShowDialog() != true)
			{
				return;
			}
			try
			{
				List<string> list = SeismicExcelExporter.iOpxxXsOnM5(saveFileDialog.FileName, this, ExportTemplate1, ExportTemplate2, ExportTemplate3);
				foreach (string item in list)
				{
					try
					{
						Process.Start(new ProcessStartInfo(item)
						{
							UseShellExecute = true
						});
					}
					catch
					{
					}
				}
				if (list.Count > 1)
				{
					MessageBox.Show($"Đã xuất thành công {list.Count} file Excel:\n" + string.Join("\n", list), "Xuất Excel thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi xuất Excel:\n" + ex.Message, "Lỗi xuất file", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Vui lòng tích chọn ít nhất một mẫu xuất thuyết minh.", "Chưa chọn mẫu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private void Gkqx9CX8CZC(object? object_1)
	{
		string value;
		if (SelectedPreviewTemplateIndex != 0)
		{
			if (SelectedPreviewTemplateIndex == 1)
			{
				value = "PhoDaoDong_RSA";
			}
			else
			{
				value = ((SelectedPreviewTemplateIndex != 2) ? "ToanBo" : "LucNgangTuongDuong");
			}
		}
		else
		{
			value = "PhoThietKe";
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "HTML Document (*.html)|*.html",
			FileName = $"ThuyetMinh_{value}_{DateTime.Now:yyyyMMdd_HHmmss}.html",
			Title = "Lưu thuyết minh HTML tải động đất"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			MfMxM4tIwfP();
			File.WriteAllText(saveFileDialog.FileName, ThuyetMinhHtml, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			Process.Start(new ProcessStartInfo(saveFileDialog.FileName)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi xuất HTML:\n" + ex.Message, "Lỗi xuất file", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void bNix9idWW32(object? object_1)
	{
		if (SpectrumPoints.Count == 0)
		{
			MessageBox.Show("Chưa có phổ thiết kế. Vui lòng nhấn 'Tính toán' trước.", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Text file (*.txt)|*.txt",
			FileName = $"Spectrum_{((!UseDesignSpectrum) ? "Elastic" : "Design")}_{DateTime.Now:yyyyMMdd_HHmmss}.txt",
			Title = "Lưu file txt phổ thiết kế để import vào ETABS"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			IEnumerable<string> values = SpectrumPoints.OrderBy((SpectrumPoint p) => p.T).Select((SpectrumPoint spectrumPoint_0) =>
			{
				double num = (UseDesignSpectrum ? spectrumPoint_0.Sd : spectrumPoint_0.Se);
				return spectrumPoint_0.T.ToString("0.0000", CultureInfo.InvariantCulture) + "\t" + num.ToString("0.0000", CultureInfo.InvariantCulture);
			});
			File.WriteAllText(saveFileDialog.FileName, string.Join(Environment.NewLine, values), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			Process.Start(new ProcessStartInfo(saveFileDialog.FileName)
			{
				UseShellExecute = true
			});
			MessageBox.Show($"Đã xuất {SpectrumPoints.Count} điểm phổ vào file:\n{saveFileDialog.FileName}\n\nDùng 'Import > Load Cases > Response Spectrum' hoặc định nghĩa hàm phổ trong ETABS bằng dữ liệu 2 cột T – a.", "Xuất file phổ thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi xuất file txt phổ:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	protected void NWPx9eMTWLO(string string_13)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_13));
	}

	[CompilerGenerated]
	private void o5gx9lbpHYH(object object_1)
	{
		zMDx9HQ8o3E("X");
	}

	[CompilerGenerated]
	private void DBux9MHLlwB(object object_1)
	{
		zMDx9HQ8o3E("Y");
	}

	[CompilerGenerated]
	private SeismicStoryItem LMVx999QIvP(SeismicStoryItem seismicStoryItem_0)
	{
		return new SeismicStoryItem
		{
			StoryName = seismicStoryItem_0.StoryName,
			Elevation = Math.Round(seismicStoryItem_0.Elevation - GroundToZ0, 3),
			StoryHeight = seismicStoryItem_0.StoryHeight,
			Mass = seismicStoryItem_0.Mass,
			Lx = seismicStoryItem_0.Lx,
			Ly = seismicStoryItem_0.Ly,
			IsIncluded = true
		};
	}

	[CompilerGenerated]
	private string PTcx9xDs7dJ(SpectrumPoint spectrumPoint_0)
	{
		double num = (UseDesignSpectrum ? spectrumPoint_0.Sd : spectrumPoint_0.Se);
		return spectrumPoint_0.T.ToString("0.0000", CultureInfo.InvariantCulture) + "\t" + num.ToString("0.0000", CultureInfo.InvariantCulture);
	}

	internal static bool EXlNZD6iRbV20Fsy6t6v()
	{
		return UgJV7j6iPy6aiTmjKCeN == null;
	}
}
