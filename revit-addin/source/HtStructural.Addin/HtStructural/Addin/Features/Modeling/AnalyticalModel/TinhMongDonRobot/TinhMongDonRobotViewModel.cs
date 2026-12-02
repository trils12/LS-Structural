using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Xml.Serialization;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot.Core.Models;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

public class TinhMongDonRobotViewModel : INotifyPropertyChanged
{
	private Document qXp905PdVQZ;

	private TinhMongDonRobotRevitMongDonHandler NlK90uJ5hax;

	private ExternalEvent URn901AkaCF;

	private RobotMongDonConnector sJ6907BYog5;

	[CompilerGenerated]
	private ObservableCollection<RobotInstanceInfo> Yle90OUHrRv = new ObservableCollection<RobotInstanceInfo>();

	private RobotInstanceInfo z1G90qECPZb;

	private bool Wqb90gtLV6x;

	private string nM390advkOR = "Chưa kết nối Robot";

	private RobotPadFootingConfig gCw90KSyR8X = new RobotPadFootingConfig
	{
		Lx_mm = 1800.0,
		Ly_mm = 1800.0,
		Hr_mm = 1200.0,
		Df_mm = 1200.0,
		bc_mm = 400.0,
		hc_mm = 400.0,
		Cover_mm = 50.0,
		Rb_MPa = 11.5,
		Rbt_MPa = 0.9,
		Rs_MPa = 260.0,
		GammaII = 19.1,
		GammaII_top = 18.0,
		GammaTB = 20.0,
		cII = 10.0,
		PhiII_deg = 18.0,
		m1 = 1.2,
		m2 = 1.0,
		ktc = 1.0
	};

	[CompilerGenerated]
	private readonly ObservableCollection<string> MLW90EPxWXb = new ObservableCollection<string>
	{
		"B15", "B20", "B22.5", "B25", "B30", "B35", "B40", "B45", "B50", "B55",
		"B60"
	};

	[CompilerGenerated]
	private readonly ObservableCollection<string> RnH904SyXuK = new ObservableCollection<string> { "CB240-T", "CB300-T", "CB300-V", "CB400-V", "CB500-V" };

	private string zJC90oamgIO = "B20";

	private string PIR90kRcTHc = "CB300-V";

	[CompilerGenerated]
	private ObservableCollection<LoadComboSelectionItem> iLF90AdRRjP = new ObservableCollection<LoadComboSelectionItem>();

	[CompilerGenerated]
	private ObservableCollection<RobotPadForceSet> NLK90FjIevD = new ObservableCollection<RobotPadForceSet>();

	[CompilerGenerated]
	private ObservableCollection<string> ycZ90Y5v2f4 = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<FootingPlanCoordinateRow> GP490djAVGi = new ObservableCollection<FootingPlanCoordinateRow>();

	private List<RobotPadBatchFootingRow> dVL90ph2PjW = new List<RobotPadBatchFootingRow>();

	[CompilerGenerated]
	private readonly ObservableCollection<RobotPadBatchFootingRow> qUU90tF0Mj3 = new ObservableCollection<RobotPadBatchFootingRow>();

	[CompilerGenerated]
	private readonly ObservableCollection<SelectableNameItem> J3590zId2ro = new ObservableCollection<SelectableNameItem>();

	private bool rFQ92V2YklW;

	private bool Ndq92nTyfX7;

	private FootingSketchLayout OB892spDA3I = new FootingSketchLayout();

	private RobotPadFootingResult eBH92HDmHyU;

	private List<double> VIm92U1bQTy = new List<double>();

	private List<string> DKP92LMS92r = new List<string>();

	private List<double> RjS92COMXNv = new List<double>();

	private List<string> CYt92iiQPug = new List<string>();

	private string Uo392e2eBwY = "Chưa kết nối";

	[CompilerGenerated]
	private double HC892lErK6H;

	[CompilerGenerated]
	private double QTV92MillTp;

	[CompilerGenerated]
	private double jb7929v732w;

	[CompilerGenerated]
	private Dictionary<string, Tuple<double, double>> yGf92x3GqJm = new Dictionary<string, Tuple<double, double>>();

	private int drh92mXaN1k;

	private bool x3c92jKGXXq = true;

	private bool rTB92NQX34c = true;

	private bool mMD92c63SXe = true;

	private bool bfs92TyHCjo = true;

	private bool sD8923f7Y3m;

	private bool kIQ92Zu7wZT;

	[CompilerGenerated]
	private Action m3A92P0eTIa;

	private RobotPadBatchFootingRow WVJ92RES1Qm;

	[CompilerGenerated]
	private Action ppM92JhexuU;

	[CompilerGenerated]
	private Action<string> GAn92D7qTXr;

	[CompilerGenerated]
	private readonly ICommand QJL92bdKgXO;

	[CompilerGenerated]
	private readonly ICommand giK92vl3M7w;

	[CompilerGenerated]
	private readonly ICommand HHY92BgHXMG;

	[CompilerGenerated]
	private readonly ICommand xtX92GWVjN3;

	[CompilerGenerated]
	private readonly ICommand Gc492hZQmOv;

	[CompilerGenerated]
	private readonly ICommand xBj92w5lfNq;

	[CompilerGenerated]
	private readonly ICommand PVQ92QyNFoO;

	[CompilerGenerated]
	private readonly ICommand zsh926J8XGm;

	[CompilerGenerated]
	private readonly ICommand xAw92r01Srl;

	[CompilerGenerated]
	private readonly ICommand YZn92XO10AY;

	[CompilerGenerated]
	private readonly ICommand MiZ920O2Vgn;

	[CompilerGenerated]
	private readonly ICommand aSh922vxlpr;

	private bool sKH92ferfgI;

	internal static object WB2iEHQzVgyJ7uRepyqC;

	public ObservableCollection<RobotInstanceInfo> RunningInstances
	{
		[CompilerGenerated]
		get
		{
			return Yle90OUHrRv;
		}
		[CompilerGenerated]
		set
		{
			Yle90OUHrRv = value;
		}
	}

	public RobotInstanceInfo SelectedInstance
	{
		get
		{
			return z1G90qECPZb;
		}
		set
		{
			z1G90qECPZb = value;
			gSj903oRp3p("SelectedInstance");
		}
	}

	public bool IsConnected
	{
		get
		{
			return Wqb90gtLV6x;
		}
		set
		{
			Wqb90gtLV6x = value;
			gSj903oRp3p("IsConnected");
		}
	}

	public string ConnectionStatus
	{
		get
		{
			return nM390advkOR;
		}
		set
		{
			nM390advkOR = value;
			gSj903oRp3p("ConnectionStatus");
		}
	}

	public RobotPadFootingConfig Config
	{
		get
		{
			return gCw90KSyR8X;
		}
		set
		{
			gCw90KSyR8X = value;
			gSj903oRp3p("Config");
		}
	}

	public ObservableCollection<string> ConcreteGrades
	{
		[CompilerGenerated]
		get
		{
			return MLW90EPxWXb;
		}
	}

	public ObservableCollection<string> RebarGrades
	{
		[CompilerGenerated]
		get
		{
			return RnH904SyXuK;
		}
	}

	public string SelectedConcreteGrade
	{
		get
		{
			return zJC90oamgIO;
		}
		set
		{
			zJC90oamgIO = value;
			gSj903oRp3p("SelectedConcreteGrade");
			zqR90Z2Mt9V();
		}
	}

	public string SelectedRebarGrade
	{
		get
		{
			return PIR90kRcTHc;
		}
		set
		{
			PIR90kRcTHc = value;
			gSj903oRp3p("SelectedRebarGrade");
			B2S90PcQZmv();
		}
	}

	public ObservableCollection<LoadComboSelectionItem> LoadCombos
	{
		[CompilerGenerated]
		get
		{
			return iLF90AdRRjP;
		}
		[CompilerGenerated]
		set
		{
			iLF90AdRRjP = value;
		}
	}

	public ObservableCollection<RobotPadForceSet> ForcePreviewItems
	{
		[CompilerGenerated]
		get
		{
			return NLK90FjIevD;
		}
		[CompilerGenerated]
		set
		{
			NLK90FjIevD = value;
		}
	}

	public ObservableCollection<string> RestrainedPoints
	{
		[CompilerGenerated]
		get
		{
			return ycZ90Y5v2f4;
		}
		[CompilerGenerated]
		set
		{
			ycZ90Y5v2f4 = value;
		}
	}

	public ObservableCollection<FootingPlanCoordinateRow> CoordinateTable
	{
		[CompilerGenerated]
		get
		{
			return GP490djAVGi;
		}
		[CompilerGenerated]
		set
		{
			GP490djAVGi = value;
		}
	}

	public ObservableCollection<RobotPadBatchFootingRow> BatchResults
	{
		[CompilerGenerated]
		get
		{
			return qUU90tF0Mj3;
		}
	}

	public ObservableCollection<SelectableNameItem> ResultLabels
	{
		[CompilerGenerated]
		get
		{
			return J3590zId2ro;
		}
	}

	public bool ShowWorstComboOnly
	{
		get
		{
			return rFQ92V2YklW;
		}
		set
		{
			rFQ92V2YklW = value;
			gSj903oRp3p("ShowWorstComboOnly");
			j5i900L7YXL();
		}
	}

	public bool ShowFailedOnly
	{
		get
		{
			return Ndq92nTyfX7;
		}
		set
		{
			Ndq92nTyfX7 = value;
			gSj903oRp3p("ShowFailedOnly");
			j5i900L7YXL();
		}
	}

	public FootingSketchLayout RenderData
	{
		get
		{
			return OB892spDA3I;
		}
		set
		{
			OB892spDA3I = value;
			gSj903oRp3p("RenderData");
		}
	}

	public RobotPadFootingResult CalculationResult
	{
		get
		{
			return eBH92HDmHyU;
		}
		set
		{
			eBH92HDmHyU = value;
			gSj903oRp3p("CalculationResult");
		}
	}

	public List<double> GridXs
	{
		get
		{
			return VIm92U1bQTy;
		}
		set
		{
			VIm92U1bQTy = value;
			gSj903oRp3p("GridXs");
		}
	}

	public List<string> GridXNames
	{
		get
		{
			return DKP92LMS92r;
		}
		set
		{
			DKP92LMS92r = value;
			gSj903oRp3p("GridXNames");
		}
	}

	public List<double> GridYs
	{
		get
		{
			return RjS92COMXNv;
		}
		set
		{
			RjS92COMXNv = value;
			gSj903oRp3p("GridYs");
		}
	}

	public List<string> GridYNames
	{
		get
		{
			return CYt92iiQPug;
		}
		set
		{
			CYt92iiQPug = value;
			gSj903oRp3p("GridYNames");
		}
	}

	public string SelectedJointName
	{
		get
		{
			return Uo392e2eBwY;
		}
		set
		{
			Uo392e2eBwY = value;
			gSj903oRp3p("SelectedJointName");
		}
	}

	public double SelectedJointX
	{
		[CompilerGenerated]
		get
		{
			return HC892lErK6H;
		}
		[CompilerGenerated]
		set
		{
			HC892lErK6H = value;
		}
	}

	public double SelectedJointY
	{
		[CompilerGenerated]
		get
		{
			return QTV92MillTp;
		}
		[CompilerGenerated]
		set
		{
			QTV92MillTp = value;
		}
	}

	public double SelectedJointZ
	{
		[CompilerGenerated]
		get
		{
			return jb7929v732w;
		}
		[CompilerGenerated]
		set
		{
			jb7929v732w = value;
		}
	}

	public Dictionary<string, Tuple<double, double>> NodeCoordinates
	{
		[CompilerGenerated]
		get
		{
			return yGf92x3GqJm;
		}
		[CompilerGenerated]
		set
		{
			yGf92x3GqJm = value;
		}
	}

	public int SelectedTabIndex
	{
		get
		{
			return drh92mXaN1k;
		}
		set
		{
			drh92mXaN1k = value;
			gSj903oRp3p("SelectedTabIndex");
		}
	}

	public bool ShowAllFootingsOnPlan
	{
		get
		{
			return x3c92jKGXXq;
		}
		set
		{
			x3c92jKGXXq = value;
			gSj903oRp3p("ShowAllFootingsOnPlan");
			OnCanvasSettingsChanged?.Invoke();
		}
	}

	public bool ShowFootingNameOnPlan
	{
		get
		{
			return rTB92NQX34c;
		}
		set
		{
			rTB92NQX34c = value;
			gSj903oRp3p("ShowFootingNameOnPlan");
			OnCanvasSettingsChanged?.Invoke();
		}
	}

	public bool ShowFootingDimOnPlan
	{
		get
		{
			return mMD92c63SXe;
		}
		set
		{
			mMD92c63SXe = value;
			gSj903oRp3p("ShowFootingDimOnPlan");
			OnCanvasSettingsChanged?.Invoke();
		}
	}

	public bool ShowFootingStatusOnPlan
	{
		get
		{
			return bfs92TyHCjo;
		}
		set
		{
			bfs92TyHCjo = value;
			gSj903oRp3p("ShowFootingStatusOnPlan");
			OnCanvasSettingsChanged?.Invoke();
		}
	}

	public bool ShowFootingPressureOnPlan
	{
		get
		{
			return sD8923f7Y3m;
		}
		set
		{
			sD8923f7Y3m = value;
			gSj903oRp3p("ShowFootingPressureOnPlan");
			OnCanvasSettingsChanged?.Invoke();
		}
	}

	public bool ShowFootingRebarOnPlan
	{
		get
		{
			return kIQ92Zu7wZT;
		}
		set
		{
			kIQ92Zu7wZT = value;
			gSj903oRp3p("ShowFootingRebarOnPlan");
			OnCanvasSettingsChanged?.Invoke();
		}
	}

	public Action OnCanvasSettingsChanged
	{
		[CompilerGenerated]
		get
		{
			return m3A92P0eTIa;
		}
		[CompilerGenerated]
		set
		{
			m3A92P0eTIa = value;
		}
	}

	public RobotPadBatchFootingRow SelectedBatchRow
	{
		get
		{
			return WVJ92RES1Qm;
		}
		set
		{
			WVJ92RES1Qm = value;
			gSj903oRp3p("SelectedBatchRow");
		}
	}

	public Action OnDataLoaded
	{
		[CompilerGenerated]
		get
		{
			return ppM92JhexuU;
		}
		[CompilerGenerated]
		set
		{
			ppM92JhexuU = value;
		}
	}

	public Action<string> OnCalculationDone
	{
		[CompilerGenerated]
		get
		{
			return GAn92D7qTXr;
		}
		[CompilerGenerated]
		set
		{
			GAn92D7qTXr = value;
		}
	}

	public ICommand ScanCommand
	{
		[CompilerGenerated]
		get
		{
			return QJL92bdKgXO;
		}
	}

	public ICommand ConnectCommand
	{
		[CompilerGenerated]
		get
		{
			return giK92vl3M7w;
		}
	}

	public ICommand RefreshDataCommand
	{
		[CompilerGenerated]
		get
		{
			return HHY92BgHXMG;
		}
	}

	public ICommand CalculateCommand
	{
		[CompilerGenerated]
		get
		{
			return xtX92GWVjN3;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return Gc492hZQmOv;
		}
	}

	public ICommand RefreshForcePreviewCommand
	{
		[CompilerGenerated]
		get
		{
			return xBj92w5lfNq;
		}
	}

	public ICommand SelectAllPointsCommand
	{
		[CompilerGenerated]
		get
		{
			return PVQ92QyNFoO;
		}
	}

	public ICommand DeselectAllPointsCommand
	{
		[CompilerGenerated]
		get
		{
			return zsh926J8XGm;
		}
	}

	public ICommand ViewDetailCommand
	{
		[CompilerGenerated]
		get
		{
			return xAw92r01Srl;
		}
	}

	public ICommand AutoConnectCommand
	{
		[CompilerGenerated]
		get
		{
			return YZn92XO10AY;
		}
	}

	public ICommand SaveSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return MiZ920O2Vgn;
		}
	}

	public ICommand LoadSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return aSh922vxlpr;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void gSj903oRp3p([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private void zqR90Z2Mt9V()
	{
		if (Config != null)
		{
			switch (zJC90oamgIO)
			{
			case "B15":
				Config.Rb_MPa = 8.5;
				Config.Rbt_MPa = 0.75;
				break;
			case "B60":
				Config.Rb_MPa = 33.0;
				Config.Rbt_MPa = 1.8;
				break;
			case "B50":
				Config.Rb_MPa = 27.5;
				Config.Rbt_MPa = 1.6;
				break;
			case "B55":
				Config.Rb_MPa = 30.0;
				Config.Rbt_MPa = 1.7;
				break;
			case "B40":
				Config.Rb_MPa = 22.0;
				Config.Rbt_MPa = 1.4;
				break;
			case "B45":
				Config.Rb_MPa = 25.0;
				Config.Rbt_MPa = 1.5;
				break;
			case "B22.5":
				Config.Rb_MPa = 13.0;
				Config.Rbt_MPa = 1.0;
				break;
			case "B20":
				Config.Rb_MPa = 11.5;
				Config.Rbt_MPa = 0.9;
				break;
			case "B25":
				Config.Rb_MPa = 14.5;
				Config.Rbt_MPa = 1.05;
				break;
			case "B30":
				Config.Rb_MPa = 17.0;
				Config.Rbt_MPa = 1.15;
				break;
			case "B35":
				Config.Rb_MPa = 19.5;
				Config.Rbt_MPa = 1.3;
				break;
			}
			gSj903oRp3p("Config");
		}
	}

	private void B2S90PcQZmv()
	{
		if (Config != null)
		{
			switch (PIR90kRcTHc)
			{
			case "CB240-T":
				Config.Rs_MPa = 210.0;
				break;
			case "CB400-V":
				Config.Rs_MPa = 350.0;
				break;
			case "CB300-V":
				Config.Rs_MPa = 280.0;
				break;
			case "CB500-V":
				Config.Rs_MPa = 435.0;
				break;
			case "CB300-T":
				Config.Rs_MPa = 260.0;
				break;
			}
			gSj903oRp3p("Config");
		}
	}

	public TinhMongDonRobotViewModel(Document document_1, TinhMongDonRobotRevitMongDonHandler tinhMongDonRobotRevitMongDonHandler_1, ExternalEvent externalEvent_1)
	{
		qXp905PdVQZ = document_1;
		NlK90uJ5hax = tinhMongDonRobotRevitMongDonHandler_1;
		URn901AkaCF = externalEvent_1;
		sJ6907BYog5 = new RobotMongDonConnector();
		QJL92bdKgXO = new TinhMongDonRelayCommand(GMq90JfxvDq);
		giK92vl3M7w = new TinhMongDonRelayCommand(Wpa90DO6ERh, () => SelectedInstance != null);
		YZn92XO10AY = new TinhMongDonRelayCommand(rHd90RgIfwZ);
		HHY92BgHXMG = new TinhMongDonRelayCommand(E5E90GNssXs, () => IsConnected);
		xtX92GWVjN3 = new TinhMongDonRelayCommand(Calculate);
		Gc492hZQmOv = new TinhMongDonRelayCommand(sZB90Iq3qDP);
		xBj92w5lfNq = new TinhMongDonRelayCommand(OWN90hOTd3A);
		PVQ92QyNFoO = new TinhMongDonRelayCommand(v4a90QO79s1);
		zsh926J8XGm = new TinhMongDonRelayCommand(OGX906iKLfo);
		xAw92r01Srl = new TinhMongDonRelayCommand(pRA90bMx3Mi, () => SelectedBatchRow?.FullResult != null);
		MiZ920O2Vgn = new TinhMongDonRelayCommand(jw690vRAXpA);
		aSh922vxlpr = new TinhMongDonRelayCommand(mC790BbUaLd);
		Config.PreferredBars.Add(new RobotPadSteelBar
		{
			Diameter_mm = 12,
			Spacing_mm = 150
		});
		Config.PreferredBars.Add(new RobotPadSteelBar
		{
			Diameter_mm = 14,
			Spacing_mm = 150
		});
		Config.PreferredBars.Add(new RobotPadSteelBar
		{
			Diameter_mm = 16,
			Spacing_mm = 150
		});
		Config.SoilProfile.Add(new RobotPadSoilLayer
		{
			Id = 1,
			Name = "Lớp 1",
			BottomDepth_m = 2.0,
			Gamma_T_m3 = 1.8,
			GammaSat_T_m3 = 1.806,
			Phi_deg = 10.0,
			c_kG_cm2 = 0.18,
			E_kG_cm2 = 86.5
		});
		Config.SoilProfile.Add(new RobotPadSoilLayer
		{
			Id = 2,
			Name = "Lớp 2",
			BottomDepth_m = 4.0,
			Gamma_T_m3 = 1.8,
			GammaSat_T_m3 = 1.806,
			Phi_deg = 10.0,
			c_kG_cm2 = 0.18,
			E_kG_cm2 = 86.5
		});
		Config.SoilProfile.Add(new RobotPadSoilLayer
		{
			Id = 3,
			Name = "Lớp 3",
			BottomDepth_m = 6.0,
			Gamma_T_m3 = 1.8,
			GammaSat_T_m3 = 1.806,
			Phi_deg = 10.0,
			c_kG_cm2 = 0.18,
			E_kG_cm2 = 86.5
		});
	}

	private void rHd90RgIfwZ()
	{
		GMq90JfxvDq();
		if (RunningInstances.Count <= 0)
		{
			ConnectionStatus = "Không tìm thấy tiến trình Robot nào đang chạy!";
		}
		else
		{
			Wpa90DO6ERh();
		}
	}

	private void GMq90JfxvDq()
	{
		RunningInstances.Clear();
		foreach (RobotInstanceInfo item in sJ6907BYog5.MLI9rAkOZJt())
		{
			RunningInstances.Add(item);
		}
		if (RunningInstances.Count > 0)
		{
			SelectedInstance = RunningInstances[0];
		}
	}

	private void Wpa90DO6ERh()
	{
		if (SelectedInstance == null)
		{
			return;
		}
		IsConnected = sJ6907BYog5.Xlr9rF2Z4ID(SelectedInstance.Id);
		if (IsConnected)
		{
			string text = sJ6907BYog5.e5l9rkM3NbH();
			if (string.IsNullOrEmpty(text) || text == "Robot Analysis")
			{
				MessageBox.Show("Cảnh báo bẫy Zombie Process!\n\nHệ thống phát hiện phiên làm việc Robot đang mở là một tiến trình rỗng (không có Project Name). Đây thường là do hiện tượng 'Zombie Process' của Robot Structural tự động mở ngầm dưới background mà không có giao diện, khiến kết nối COM API trỏ nhầm vào tiến trình vô hình này.\n\nHệ thống đã tự động tiêu diệt tiến trình ngầm thừa và nắn dòng (Spoofing) LocalServer32. Vui lòng bấm Kết nối lại một lần nữa!", "Cảnh Báo Zombie Process", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				ConnectionStatus = "Kết nối bị chặn (Zombie Process). Hãy bấm Kết nối lại.";
				IsConnected = false;
			}
			else
			{
				ConnectionStatus = "Đã kết nối: " + text;
				(GridXs, GridXNames, GridYs, GridYNames) = sJ6907BYog5.DWi9rdTJxDf();
			}
		}
		else
		{
			ConnectionStatus = "Kết nối thất bại";
		}
	}

	private void pRA90bMx3Mi()
	{
		if (SelectedBatchRow?.FullResult != null)
		{
			CalculationResult = SelectedBatchRow.FullResult;
			SelectedTabIndex = 2;
		}
		else if (SelectedBatchRow != null)
		{
			MessageBox.Show("Chi tiết thuyết minh chưa được tạo hoặc không được lưu kèm file.\nVui lòng bôi đen danh sách móng và bấm 'Chạy Tính Toán' trên thanh công cụ để tính toán lại.", "Xem chi tiết", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void jw690vRAXpA()
	{
		try
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Robot Pad Session (*.robotpad)|*.robotpad",
				FileName = $"Session_{DateTime.Now:yyyyMMdd_HHmm}.robotpad"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				TinhMongDonRobotSessionData o = new TinhMongDonRobotSessionData
				{
					SelectedConcreteGrade = SelectedConcreteGrade,
					SelectedRebarGrade = SelectedRebarGrade,
					SelectedJointName = SelectedJointName,
					ShowWorstComboOnly = ShowWorstComboOnly,
					ShowFailedOnly = ShowFailedOnly,
					ShowAllFootingsOnPlan = ShowAllFootingsOnPlan,
					Config = ((Config != null) ? Config.Ugt9IWFaVIx() : null),
					Combos = LoadCombos.Select((LoadComboSelectionItem c) => new LoadComboSelectionData
					{
						Name = c.Name,
						IsULS = c.IsULS,
						IsSLS = c.IsSLS
					}).ToList(),
					RestrainedPoints = RestrainedPoints.ToList(),
					CoordinateTable = CoordinateTable.ToList(),
					ForcePreviewItems = ForcePreviewItems.ToList(),
					BatchResults = BatchResults.ToList(),
					CalculationResult = CalculationResult,
					GridXs = ((GridXs == null) ? new List<double>() : GridXs.ToList()),
					GridXNames = ((GridXNames == null) ? new List<string>() : GridXNames.ToList()),
					GridYs = ((GridYs != null) ? GridYs.ToList() : new List<double>()),
					GridYNames = ((GridYNames == null) ? new List<string>() : GridYNames.ToList()),
					SavedNodeCoordinates = ((NodeCoordinates != null) ? NodeCoordinates.Select((KeyValuePair<string, Tuple<double, double>> kvp) => new FootingNodeLocation
					{
						NodeId = kvp.Key,
						X = kvp.Value.Item1,
						Y = kvp.Value.Item2
					}).ToList() : new List<FootingNodeLocation>())
				};
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(TinhMongDonRobotSessionData));
				using (StreamWriter textWriter = new StreamWriter(saveFileDialog.FileName))
				{
					xmlSerializer.Serialize(textWriter, o);
				}
				MessageBox.Show("Đã lưu phiên làm việc Móng Đơn thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			string text = ex.Message;
			if (ex.InnerException != null)
			{
				text = text + "\nINNER: " + ex.InnerException.Message;
			}
			if (ex.InnerException?.InnerException != null)
			{
				text = text + "\nINNER 2: " + ex.InnerException.InnerException.Message;
			}
			MessageBox.Show("Lỗi khi lưu phiên: " + text, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void mC790BbUaLd()
	{
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "Robot Pad Session (*.robotpad)|*.robotpad"
			};
			if (openFileDialog.ShowDialog() != true)
			{
				return;
			}
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(TinhMongDonRobotSessionData));
			using StreamReader textReader = new StreamReader(openFileDialog.FileName);
			TinhMongDonRobotSessionData tinhMongDonRobotSessionData = (TinhMongDonRobotSessionData)xmlSerializer.Deserialize(textReader);
			if (tinhMongDonRobotSessionData == null)
			{
				return;
			}
			SelectedConcreteGrade = tinhMongDonRobotSessionData.SelectedConcreteGrade;
			SelectedRebarGrade = tinhMongDonRobotSessionData.SelectedRebarGrade;
			SelectedJointName = tinhMongDonRobotSessionData.SelectedJointName;
			ShowWorstComboOnly = tinhMongDonRobotSessionData.ShowWorstComboOnly;
			ShowFailedOnly = tinhMongDonRobotSessionData.ShowFailedOnly;
			ShowAllFootingsOnPlan = tinhMongDonRobotSessionData.ShowAllFootingsOnPlan;
			if (tinhMongDonRobotSessionData.Config != null)
			{
				Config = tinhMongDonRobotSessionData.Config;
			}
			if (tinhMongDonRobotSessionData.Combos != null && tinhMongDonRobotSessionData.Combos.Count > 0)
			{
				LoadCombos.Clear();
				foreach (LoadComboSelectionData combo in tinhMongDonRobotSessionData.Combos)
				{
					LoadCombos.Add(new LoadComboSelectionItem
					{
						Name = combo.Name,
						IsULS = combo.IsULS,
						IsSLS = combo.IsSLS
					});
				}
			}
			if (tinhMongDonRobotSessionData.RestrainedPoints != null)
			{
				RestrainedPoints.Clear();
				foreach (string restrainedPoint in tinhMongDonRobotSessionData.RestrainedPoints)
				{
					RestrainedPoints.Add(restrainedPoint);
				}
			}
			if (tinhMongDonRobotSessionData.CoordinateTable != null)
			{
				CoordinateTable.Clear();
				foreach (FootingPlanCoordinateRow item in tinhMongDonRobotSessionData.CoordinateTable)
				{
					CoordinateTable.Add(item);
				}
			}
			if (tinhMongDonRobotSessionData.ForcePreviewItems != null)
			{
				ForcePreviewItems.Clear();
				foreach (RobotPadForceSet forcePreviewItem in tinhMongDonRobotSessionData.ForcePreviewItems)
				{
					ForcePreviewItems.Add(forcePreviewItem);
				}
			}
			if (tinhMongDonRobotSessionData.BatchResults != null)
			{
				BatchResults.Clear();
				foreach (RobotPadBatchFootingRow batchResult in tinhMongDonRobotSessionData.BatchResults)
				{
					BatchResults.Add(batchResult);
				}
			}
			if (tinhMongDonRobotSessionData.CalculationResult != null)
			{
				CalculationResult = tinhMongDonRobotSessionData.CalculationResult;
			}
			if (tinhMongDonRobotSessionData.GridXs != null)
			{
				GridXs = tinhMongDonRobotSessionData.GridXs.ToList();
			}
			if (tinhMongDonRobotSessionData.GridXNames != null)
			{
				GridXNames = tinhMongDonRobotSessionData.GridXNames.ToList();
			}
			if (tinhMongDonRobotSessionData.GridYs != null)
			{
				GridYs = tinhMongDonRobotSessionData.GridYs.ToList();
			}
			if (tinhMongDonRobotSessionData.GridYNames != null)
			{
				GridYNames = tinhMongDonRobotSessionData.GridYNames.ToList();
			}
			if (tinhMongDonRobotSessionData.SavedNodeCoordinates != null)
			{
				NodeCoordinates.Clear();
				foreach (FootingNodeLocation savedNodeCoordinate in tinhMongDonRobotSessionData.SavedNodeCoordinates)
				{
					NodeCoordinates[savedNodeCoordinate.NodeId] = Tuple.Create(savedNodeCoordinate.X, savedNodeCoordinate.Y);
				}
			}
			OnCanvasSettingsChanged?.Invoke();
			MessageBox.Show("Đã nạp phiên làm việc Móng Đơn thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi nạp phiên: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void E5E90GNssXs()
	{
		if (!IsConnected)
		{
			return;
		}
		RestrainedPoints.Clear();
		NodeCoordinates.Clear();
		foreach (string allRestrainedPoint in sJ6907BYog5.GetAllRestrainedPoints())
		{
			RestrainedPoints.Add(allRestrainedPoint);
			if (sJ6907BYog5.RDq9rtRlaY9(allRestrainedPoint, out var double_, out var double_2, out var _))
			{
				NodeCoordinates[allRestrainedPoint] = Tuple.Create(double_, double_2);
			}
		}
		(GridXs, GridXNames, GridYs, GridYNames) = sJ6907BYog5.DWi9rdTJxDf();
		if (RestrainedPoints.Count > 0 && (string.IsNullOrEmpty(SelectedJointName) || SelectedJointName == "Chưa kết nối" || SelectedJointName == "Chưa chọn Point"))
		{
			SelectedJointName = RestrainedPoints[0];
		}
		string text = sJ6907BYog5.gt39rpf1H47();
		if (!string.IsNullOrEmpty(text))
		{
			SelectedJointName = text;
		}
		if (!string.IsNullOrEmpty(SelectedJointName) && SelectedJointName != "Chưa kết nối" && SelectedJointName != "Chưa chọn Point")
		{
			if (sJ6907BYog5.RDq9rtRlaY9(SelectedJointName, out var double_4, out var double_5, out var double_6))
			{
				SelectedJointX = double_4;
				SelectedJointY = double_5;
				SelectedJointZ = double_6;
			}
			if (sJ6907BYog5.mhM9rzHKrE8(SelectedJointName, out var double_7, out var double_8))
			{
				Config.bc_mm = double_7;
				Config.hc_mm = double_8;
				gSj903oRp3p("Config");
			}
		}
		List<string> list = sJ6907BYog5.kq59rYQTpCN();
		LoadCombos.Clear();
		foreach (string item in list)
		{
			bool isULS = item.ToUpper().Contains("COMB");
			bool isSLS = item.ToUpper().Contains("COMB");
			LoadCombos.Add(new LoadComboSelectionItem
			{
				Name = item,
				IsULS = isULS,
				IsSLS = isSLS
			});
		}
		OWN90hOTd3A();
		OnDataLoaded?.Invoke();
	}

	private void OWN90hOTd3A()
	{
		ForcePreviewItems.Clear();
		if (!IsConnected || RestrainedPoints.Count == 0)
		{
			return;
		}
		List<LoadComboSelectionItem> list = LoadCombos.Where((LoadComboSelectionItem c) => c.IsULS || c.IsSLS).ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (string restrainedPoint in RestrainedPoints)
		{
			foreach (LoadComboSelectionItem item in list)
			{
				LoadCaseType loadCaseType_ = ((!item.IsULS) ? LoadCaseType.SLS : LoadCaseType.ULS);
				try
				{
					RobotPadForceSet slYlhm9y4Red38uGsvQ7 = sJ6907BYog5.vf29XnTNo29(restrainedPoint, item.Name, loadCaseType_);
					if (slYlhm9y4Red38uGsvQ7 != null)
					{
						ForcePreviewItems.Add(slYlhm9y4Red38uGsvQ7);
					}
				}
				catch
				{
				}
			}
		}
	}

	public void RWj90w23B8q()
	{
		if (Config != null)
		{
			string string_ = ((!string.IsNullOrEmpty(SelectedJointName) && SelectedJointName != "Chưa chọn Point") ? SelectedJointName : "Mock-Node");
			PadFootingDesigner dtwbd59S4O9456337pro_ = new PadFootingDesigner();
			RobotPadFootingConfig config = Config;
			RobotPadFootingResult robotPadFootingResult2 = K1Z90fECHBJ(string_, dtwbd59S4O9456337pro_, config);
			if (robotPadFootingResult2 != null)
			{
				CalculationResult = robotPadFootingResult2;
				Uyf902tletY();
			}
		}
	}

	private void Calculate()
	{
		if (Config == null)
		{
			return;
		}
		string string_ = ((!string.IsNullOrEmpty(SelectedJointName) && SelectedJointName != "Chưa chọn Point") ? SelectedJointName : "Mock-Node");
		PadFootingDesigner dtwbd59S4O9456337pro_ = new PadFootingDesigner();
		RobotPadFootingConfig config = Config;
		RobotPadFootingResult robotPadFootingResult2 = K1Z90fECHBJ(string_, dtwbd59S4O9456337pro_, config);
		if (robotPadFootingResult2 == null)
		{
			return;
		}
		for (int i = 0; i < 50; i++)
		{
			bool flag = !(robotPadFootingResult2.ptb > robotPadFootingResult2.R_kN_m2) && robotPadFootingResult2.pmax <= robotPadFootingResult2.R_kN_m2 * 1.2 && robotPadFootingResult2.pmin >= 0.0;
			bool flag2 = robotPadFootingResult2.AllChecks.Where((RobotPadCheckResult c) => c.Label.Contains("Choc thung") || c.Label.Contains("thủng")).All((RobotPadCheckResult c) => c.Pass);
			bool flag3 = robotPadFootingResult2.AllChecks.Where((RobotPadCheckResult c) => c.Label.Contains("Truot") || c.Label.Contains("Trượt")).All((RobotPadCheckResult c) => c.Pass);
			bool flag4 = robotPadFootingResult2.AllChecks.Where((RobotPadCheckResult c) => c.Label.Contains("Lat") || c.Label.Contains("Lật")).All((RobotPadCheckResult c) => c.Pass);
			if (flag & flag2 & flag3 & flag4)
			{
				break;
			}
			if (!flag || !flag3 || !flag4)
			{
				config.Lx_mm += 100.0;
				config.Ly_mm += 100.0;
			}
			else if (!flag2)
			{
				config.Hr_mm += 50.0;
			}
			if (!(config.Lx_mm <= 6000.0))
			{
				break;
			}
			robotPadFootingResult2 = K1Z90fECHBJ(string_, dtwbd59S4O9456337pro_, config);
		}
		CalculationResult = robotPadFootingResult2;
		Uyf902tletY();
		E0l90rCuaSn(dtwbd59S4O9456337pro_);
		OnCalculationDone?.Invoke("");
	}

	private void v4a90QO79s1()
	{
		sKH92ferfgI = true;
		foreach (SelectableNameItem resultLabel in ResultLabels)
		{
			resultLabel.IsSelected = true;
		}
		sKH92ferfgI = false;
		j5i900L7YXL();
	}

	private void OGX906iKLfo()
	{
		sKH92ferfgI = true;
		foreach (SelectableNameItem resultLabel in ResultLabels)
		{
			resultLabel.IsSelected = false;
		}
		sKH92ferfgI = false;
		j5i900L7YXL();
	}

	private void E0l90rCuaSn(PadFootingDesigner padFootingDesigner_0)
	{
		dVL90ph2PjW.Clear();
		ResultLabels.Clear();
		if (Config == null || RestrainedPoints.Count == 0)
		{
			return;
		}
		int num = 1;
		foreach (string restrainedPoint in RestrainedPoints)
		{
			RobotPadFootingConfig robotPadFootingConfig = Config.Ugt9IWFaVIx();
			if (sJ6907BYog5.mhM9rzHKrE8(restrainedPoint, out var double_, out var double_2))
			{
				robotPadFootingConfig.bc_mm = double_;
				robotPadFootingConfig.hc_mm = double_2;
			}
			RobotPadFootingResult robotPadFootingResult2 = K1Z90fECHBJ(restrainedPoint, padFootingDesigner_0, robotPadFootingConfig);
			if (robotPadFootingResult2 != null)
			{
				for (int i = 0; i < 50; i++)
				{
					bool flag = !(robotPadFootingResult2.ptb > robotPadFootingResult2.R_kN_m2) && robotPadFootingResult2.pmax <= robotPadFootingResult2.R_kN_m2 * 1.2 && robotPadFootingResult2.pmin >= 0.0;
					bool flag2 = robotPadFootingResult2.AllChecks.Where((RobotPadCheckResult c) => c.Label.Contains("Choc thung") || c.Label.Contains("thủng")).All((RobotPadCheckResult c) => c.Pass);
					bool flag3 = robotPadFootingResult2.AllChecks.Where((RobotPadCheckResult c) => c.Label.Contains("Truot") || c.Label.Contains("Trượt")).All((RobotPadCheckResult c) => c.Pass);
					bool flag4 = robotPadFootingResult2.AllChecks.Where((RobotPadCheckResult c) => c.Label.Contains("Lat") || c.Label.Contains("Lật")).All((RobotPadCheckResult c) => c.Pass);
					if (flag & flag2 & flag3 & flag4)
					{
						break;
					}
					if (!flag || !flag3 || !flag4)
					{
						robotPadFootingConfig.Lx_mm += 100.0;
						robotPadFootingConfig.Ly_mm += 100.0;
					}
					else if (!flag2)
					{
						robotPadFootingConfig.Hr_mm += 50.0;
					}
					if (robotPadFootingConfig.Lx_mm > 6000.0)
					{
						break;
					}
					robotPadFootingResult2 = K1Z90fECHBJ(restrainedPoint, padFootingDesigner_0, robotPadFootingConfig);
				}
				SelectableNameItem selectableNameItem2 = new SelectableNameItem
				{
					Name = restrainedPoint,
					IsSelected = true
				};
				selectableNameItem2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
				{
					if (e.PropertyName == "IsSelected")
					{
						j5i900L7YXL();
					}
				};
				ResultLabels.Add(selectableNameItem2);
			}
			if (robotPadFootingResult2 == null)
			{
				continue;
			}
			using (List<RobotPadFootingResult>.Enumerator enumerator2 = EgD90XbuydW(restrainedPoint, padFootingDesigner_0, robotPadFootingConfig).GetEnumerator())
			{
				RobotPadBatchFootingRow robotPadBatchFootingRow2;
				object obj2;
				RobotPadFootingResult current2;
				double num2;
				List<RobotPadBatchFootingRow> list;
				for (; enumerator2.MoveNext(); robotPadBatchFootingRow2.ComboULS = (string)obj2, robotPadBatchFootingRow2.Nz_ULS = current2.UlsForce?.Nz ?? 0.0, robotPadBatchFootingRow2.Mx_ULS = current2.UlsForce?.Mx ?? 0.0, robotPadBatchFootingRow2.My_ULS = current2.UlsForce?.My ?? 0.0, robotPadBatchFootingRow2.Qx_ULS = current2.UlsForce?.Qx ?? 0.0, robotPadBatchFootingRow2.Qy_ULS = current2.UlsForce?.Qy ?? 0.0, robotPadBatchFootingRow2.Mx = current2.Mx_design, robotPadBatchFootingRow2.As_req_x = current2.As_req_x, robotPadBatchFootingRow2.Dia_x = current2.Chosen_x?.Diameter_mm ?? 16, robotPadBatchFootingRow2.Spacing_x = current2.Chosen_x?.Spacing_mm ?? 150, robotPadBatchFootingRow2.As_chon_x = ((current2.Chosen_x != null) ? (current2.Chosen_x.As_per_m / 100.0) : 0.0), robotPadBatchFootingRow2.FS_x = ((current2.Chosen_x == null || current2.As_req_x <= 0.0) ? 0.0 : (current2.Chosen_x.As_per_m / 100.0 / (current2.As_req_x / 100.0))), robotPadBatchFootingRow2.My = current2.My_design, robotPadBatchFootingRow2.As_req_y = current2.As_req_y, robotPadBatchFootingRow2.Dia_y = current2.Chosen_y?.Diameter_mm ?? 16, robotPadBatchFootingRow2.Spacing_y = current2.Chosen_y?.Spacing_mm ?? 150, robotPadBatchFootingRow2.As_chon_y = ((current2.Chosen_y != null) ? (current2.Chosen_y.As_per_m / 100.0) : 0.0), robotPadBatchFootingRow2.FS_y = ((current2.Chosen_y != null && !(current2.As_req_y <= 0.0)) ? (current2.Chosen_y.As_per_m / 100.0 / (current2.As_req_y / 100.0)) : 0.0), robotPadBatchFootingRow2.IsPass = current2.AllChecks.All((RobotPadCheckResult c) => c.Pass), robotPadBatchFootingRow2.FailedNotes = string.Join("; ", from c in current2.AllChecks
					where !c.Pass
					select c.Label), robotPadBatchFootingRow2.CriticalScore = num2, robotPadBatchFootingRow2.FullResult = current2, list.Add(robotPadBatchFootingRow2))
				{
					current2 = enumerator2.Current;
					bool flag5 = current2.AllChecks.All((RobotPadCheckResult c) => c.Pass);
					num2 = (current2.As_req_x + current2.As_req_y) * 100.0 + current2.pmax;
					if (!flag5)
					{
						num2 += 1000000.0;
					}
					list = dVL90ph2PjW;
					robotPadBatchFootingRow2 = new RobotPadBatchFootingRow
					{
						TenMong = $"M{num}",
						Point = restrainedPoint,
						Bx_m = current2.Config.Lx_m,
						By_m = current2.Config.Ly_m,
						Cx_m = current2.Config.bc_m,
						Cy_m = current2.Config.hc_m,
						ex_m = 0.0,
						ey_m = 0.0,
						Hr_m = current2.Config.Hr_m,
						a_m = current2.Config.Cover_mm / 1000.0,
						Df_m = current2.Config.Df_m,
						GammaTb = current2.Config.GammaTB,
						Htn = current2.Config.Df_m,
						pq = current2.Config.GammaTB * current2.Config.Df_m,
						Rtc = current2.R_kN_m2,
						Phi = current2.Config.PhiII_deg,
						cII = current2.Config.cII,
						MacBT = $"B{current2.Config.Rb_MPa}",
						Rb = current2.Config.Rb_MPa,
						Rbt = current2.Config.Rbt_MPa,
						MacThep = $"CB{current2.Config.Rs_MPa}",
						Rs = current2.Config.Rs_MPa,
						KTraDatNen = (!(current2.ptb > current2.R_kN_m2) && current2.pmax <= current2.R_kN_m2 * 1.2 && current2.pmin >= 0.0),
						KTraXThung = current2.AllChecks.Where((RobotPadCheckResult c) => c.Label.Contains("Choc thung") || c.Label.Contains("thủng")).All((RobotPadCheckResult c) => c.Pass),
						KTraTruot = current2.AllChecks.Where((RobotPadCheckResult c) => c.Label.Contains("Truot") || c.Label.Contains("Trượt")).All((RobotPadCheckResult c) => c.Pass),
						KTraLat = current2.AllChecks.Where((RobotPadCheckResult c) => c.Label.Contains("Lat") || c.Label.Contains("Lật")).All((RobotPadCheckResult c) => c.Pass)
					};
					RobotPadForceSet slsForce = current2.SlsForce;
					object obj;
					if (slsForce == null)
					{
						obj = null;
					}
					else
					{
						obj = slsForce.LoadCase;
						if (obj != null)
						{
							goto IL_04e3;
						}
					}
					obj = "";
					goto IL_04e3;
					IL_04e3:
					robotPadBatchFootingRow2.ComboSLS = (string)obj;
					RobotPadForceSet ulsForce = current2.UlsForce;
					if (ulsForce != null)
					{
						obj2 = ulsForce.LoadCase;
						if (obj2 != null)
						{
							continue;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "";
				}
			}
			num++;
		}
		j5i900L7YXL();
	}

	private List<RobotPadFootingResult> EgD90XbuydW(string string_4, PadFootingDesigner padFootingDesigner_0, RobotPadFootingConfig robotPadFootingConfig_1 = null)
	{
		List<string> list = (from c in LoadCombos
			where c.IsULS
			select c.Name).ToList();
		List<string> list2 = (from c in LoadCombos
			where c.IsSLS
			select c.Name).ToList();
		List<RobotPadForceSet> list3 = new List<RobotPadForceSet>();
		List<RobotPadForceSet> list4 = new List<RobotPadForceSet>();
		foreach (string item2 in list)
		{
			RobotPadForceSet slYlhm9y4Red38uGsvQ7 = sJ6907BYog5.vf29XnTNo29(string_4, item2, LoadCaseType.ULS);
			if (slYlhm9y4Red38uGsvQ7 != null)
			{
				list3.Add(slYlhm9y4Red38uGsvQ7);
			}
		}
		foreach (string item3 in list2)
		{
			RobotPadForceSet slYlhm9y4Red38uGsvQ8 = sJ6907BYog5.vf29XnTNo29(string_4, item3, LoadCaseType.SLS);
			if (slYlhm9y4Red38uGsvQ8 != null)
			{
				list4.Add(slYlhm9y4Red38uGsvQ8);
			}
		}
		if (list3.Count == 0)
		{
			list3.Add(new RobotPadForceSet
			{
				NodeId = string_4,
				Nz = 400.0,
				Mx = 15.0,
				My = 20.0,
				Qx = 5.0,
				Qy = 5.0,
				Type = LoadCaseType.ULS
			});
		}
		if (list4.Count == 0)
		{
			list4.Add(new RobotPadForceSet
			{
				NodeId = string_4,
				Nz = 350.0,
				Mx = 12.0,
				My = 18.0,
				Qx = 4.0,
				Qy = 4.0,
				Type = LoadCaseType.SLS
			});
		}
		List<RobotPadFootingResult> list5 = new List<RobotPadFootingResult>();
		RobotPadFootingConfig cfg = robotPadFootingConfig_1 ?? Config;
		foreach (RobotPadForceSet item4 in list3)
		{
			foreach (RobotPadForceSet item5 in list4)
			{
				RobotPadFootingResult item = padFootingDesigner_0.Design(item4, item5, cfg);
				list5.Add(item);
			}
		}
		return list5;
	}

	private void j5i900L7YXL()
	{
		if (sKH92ferfgI)
		{
			return;
		}
		BatchResults.Clear();
		HashSet<string> QrNDGy2qPf8 = (from r in ResultLabels
			where r.IsSelected
			select r.Name).ToHashSet();
		IEnumerable<RobotPadBatchFootingRow> enumerable = dVL90ph2PjW.Where((RobotPadBatchFootingRow r) => QrNDGy2qPf8.Contains(r.Point));
		if (!ShowWorstComboOnly)
		{
			{
				foreach (RobotPadBatchFootingRow item in enumerable)
				{
					if (!ShowFailedOnly || !item.IsPass)
					{
						BatchResults.Add(item);
					}
				}
				return;
			}
		}
		foreach (IGrouping<string, RobotPadBatchFootingRow> item2 in from r in enumerable
			group r by r.Point)
		{
			RobotPadBatchFootingRow robotPadBatchFootingRow2 = item2.OrderByDescending((RobotPadBatchFootingRow r) => r.CriticalScore).First();
			if (!ShowFailedOnly || !robotPadBatchFootingRow2.IsPass)
			{
				BatchResults.Add(robotPadBatchFootingRow2);
			}
		}
	}

	private void Uyf902tletY()
	{
		CoordinateTable.Clear();
		double num = Config.bc_m / 2.0;
		double num2 = Config.hc_m / 2.0;
		double num3 = Config.Lx_m / 2.0;
		double num4 = Config.Ly_m / 2.0;
		double selectedJointX = SelectedJointX;
		double selectedJointY = SelectedJointY;
		CoordinateTable.Add(new FootingPlanCoordinateRow
		{
			PointName = "A",
			ColX = (0.0 - num).ToString("F2"),
			ColY = num2.ToString("F2"),
			FndX = (0.0 - num3).ToString("F2"),
			FndY = num4.ToString("F2"),
			TrYX = (0.0 - num3).ToString("F2"),
			TrYY = num4.ToString("F2"),
			CalcX = (selectedJointX - num3).ToString("F3"),
			CalcY = (selectedJointY + num4).ToString("F3")
		});
		CoordinateTable.Add(new FootingPlanCoordinateRow
		{
			PointName = "B",
			ColX = num.ToString("F2"),
			ColY = num2.ToString("F2"),
			FndX = num3.ToString("F2"),
			FndY = num4.ToString("F2"),
			TrYX = num3.ToString("F2"),
			TrYY = num4.ToString("F2"),
			CalcX = (selectedJointX + num3).ToString("F3"),
			CalcY = (selectedJointY + num4).ToString("F3")
		});
		CoordinateTable.Add(new FootingPlanCoordinateRow
		{
			PointName = "C",
			ColX = num.ToString("F2"),
			ColY = (0.0 - num2).ToString("F2"),
			FndX = num3.ToString("F2"),
			FndY = (0.0 - num4).ToString("F2"),
			TrYX = num3.ToString("F2"),
			TrYY = (0.0 - num4).ToString("F2"),
			CalcX = (selectedJointX + num3).ToString("F3"),
			CalcY = (selectedJointY - num4).ToString("F3")
		});
		CoordinateTable.Add(new FootingPlanCoordinateRow
		{
			PointName = "D",
			ColX = (0.0 - num).ToString("F2"),
			ColY = (0.0 - num2).ToString("F2"),
			FndX = (0.0 - num3).ToString("F2"),
			FndY = (0.0 - num4).ToString("F2"),
			TrYX = (0.0 - num3).ToString("F2"),
			TrYY = (0.0 - num4).ToString("F2"),
			CalcX = (selectedJointX - num3).ToString("F3"),
			CalcY = (selectedJointY - num4).ToString("F3")
		});
		CoordinateTable.Add(new FootingPlanCoordinateRow
		{
			PointName = "",
			ColX = "",
			ColY = "",
			FndX = "",
			FndY = "",
			TrYX = "",
			TrYY = "",
			CalcX = "",
			CalcY = ""
		});
		double num5 = Math.Max(Config.Lx_mm, Config.Ly_mm);
		if (num5 <= 0.0)
		{
			num5 = 1000.0;
		}
		double num6 = 140.0 / num5;
		FootingSketchLayout footingSketchLayout = new FootingSketchLayout();
		footingSketchLayout.FndWidth = Config.Lx_mm * num6;
		footingSketchLayout.FndHeight = Config.Ly_mm * num6;
		footingSketchLayout.FndLeft = 100.0 - footingSketchLayout.FndWidth / 2.0;
		footingSketchLayout.FndTop = 100.0 - footingSketchLayout.FndHeight / 2.0;
		footingSketchLayout.ColWidth = Config.bc_mm * num6;
		footingSketchLayout.ColHeight = Config.hc_mm * num6;
		footingSketchLayout.ColLeft = 100.0 - footingSketchLayout.ColWidth / 2.0;
		footingSketchLayout.ColTop = 100.0 - footingSketchLayout.ColHeight / 2.0;
		footingSketchLayout.TextA_L = footingSketchLayout.FndLeft - 15.0;
		footingSketchLayout.TextA_T = footingSketchLayout.FndTop - 15.0;
		footingSketchLayout.TextB_L = footingSketchLayout.FndLeft + footingSketchLayout.FndWidth + 5.0;
		footingSketchLayout.TextB_T = footingSketchLayout.FndTop - 15.0;
		footingSketchLayout.TextC_L = footingSketchLayout.FndLeft + footingSketchLayout.FndWidth + 5.0;
		footingSketchLayout.TextC_T = footingSketchLayout.FndTop + footingSketchLayout.FndHeight + 5.0;
		footingSketchLayout.TextD_L = footingSketchLayout.FndLeft - 15.0;
		footingSketchLayout.TextD_T = footingSketchLayout.FndTop + footingSketchLayout.FndHeight + 5.0;
		RenderData = footingSketchLayout;
	}

	private RobotPadFootingResult K1Z90fECHBJ(string string_4, PadFootingDesigner padFootingDesigner_0, RobotPadFootingConfig robotPadFootingConfig_1 = null)
	{
		List<string> list = (from c in LoadCombos
			where c.IsULS
			select c.Name).ToList();
		List<string> list2 = (from c in LoadCombos
			where c.IsSLS
			select c.Name).ToList();
		List<RobotPadForceSet> list3 = new List<RobotPadForceSet>();
		List<RobotPadForceSet> list4 = new List<RobotPadForceSet>();
		foreach (string item in list)
		{
			RobotPadForceSet slYlhm9y4Red38uGsvQ7 = sJ6907BYog5.vf29XnTNo29(string_4, item, LoadCaseType.ULS);
			if (slYlhm9y4Red38uGsvQ7 != null)
			{
				list3.Add(slYlhm9y4Red38uGsvQ7);
			}
		}
		foreach (string item2 in list2)
		{
			RobotPadForceSet slYlhm9y4Red38uGsvQ8 = sJ6907BYog5.vf29XnTNo29(string_4, item2, LoadCaseType.SLS);
			if (slYlhm9y4Red38uGsvQ8 != null)
			{
				list4.Add(slYlhm9y4Red38uGsvQ8);
			}
		}
		if (list3.Count == 0)
		{
			list3.Add(new RobotPadForceSet
			{
				NodeId = string_4,
				Nz = 400.0,
				Mx = 15.0,
				My = 20.0,
				Qx = 5.0,
				Qy = 5.0,
				Type = LoadCaseType.ULS
			});
		}
		if (list4.Count == 0)
		{
			list4.Add(new RobotPadForceSet
			{
				NodeId = string_4,
				Nz = 350.0,
				Mx = 12.0,
				My = 18.0,
				Qx = 4.0,
				Qy = 4.0,
				Type = LoadCaseType.SLS
			});
		}
		RobotPadFootingResult result = null;
		double num = -1.0;
		RobotPadFootingConfig cfg = robotPadFootingConfig_1 ?? Config;
		foreach (RobotPadForceSet item3 in list3)
		{
			foreach (RobotPadForceSet item4 in list4)
			{
				RobotPadFootingResult robotPadFootingResult2 = padFootingDesigner_0.Design(item3, item4, cfg);
				double num2 = (robotPadFootingResult2.As_req_x + robotPadFootingResult2.As_req_y) * 100.0 + robotPadFootingResult2.pmax;
				if (num2 > num)
				{
					num = num2;
					result = robotPadFootingResult2;
				}
			}
		}
		return result;
	}

	private void sZB90Iq3qDP()
	{
		try
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Excel Files|*.xlsx",
				DefaultExt = "xlsx",
				FileName = "TinhToanMongDon.xlsx"
			};
			if (saveFileDialog.ShowDialog() != true)
			{
				return;
			}
			if (BatchResults == null || !BatchResults.Any())
			{
				string text = ((string.IsNullOrEmpty(SelectedJointName) || !(SelectedJointName != "Chưa chọn Point")) ? "Mock-Node" : SelectedJointName);
				PadFootingDesigner dtwbd59S4O9456337pro_ = new PadFootingDesigner();
				RobotPadFootingResult robotPadFootingResult2 = K1Z90fECHBJ(text, dtwbd59S4O9456337pro_);
				if (robotPadFootingResult2 != null)
				{
					RobotPadBatchFootingRow item = new RobotPadBatchFootingRow
					{
						TenMong = "M1",
						Point = text,
						FullResult = robotPadFootingResult2
					};
					PadFootingExcelExporter.kg39ffrdALk(saveFileDialog.FileName, new List<RobotPadBatchFootingRow> { item });
				}
			}
			else
			{
				PadFootingExcelExporter.kg39ffrdALk(saveFileDialog.FileName, BatchResults.ToList());
			}
			if (MessageBox.Show("Xuất file Excel thành công!\nBạn có muốn mở file ngay bây giờ không?", "Hoàn tất", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) == MessageBoxResult.Yes)
			{
				Process.Start(new ProcessStartInfo
				{
					FileName = saveFileDialog.FileName,
					UseShellExecute = true
				});
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi trong quá trình xuất Excel: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	[CompilerGenerated]
	private bool END90yCWiLn()
	{
		return SelectedInstance != null;
	}

	[CompilerGenerated]
	private bool qAi90ShHtJS()
	{
		return IsConnected;
	}

	[CompilerGenerated]
	private bool fWW90W7cCmC()
	{
		return SelectedBatchRow?.FullResult != null;
	}

	[CompilerGenerated]
	private void EFJ908WEFPZ(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			j5i900L7YXL();
		}
	}

	internal static bool aENEoiQznYrxn4W7WYED()
	{
		return WB2iEHQzVgyJ7uRepyqC == null;
	}
}
