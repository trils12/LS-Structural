using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Xml.Serialization;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

public class TinhSanViewModel : ObservableObject
{
	private readonly Document mM09QBx27eO;

	private readonly ExternalEvent Gk19QG13I7X;

	private readonly ApplySlabRebarNoteHandler HeB9QhuPA5e;

	[CompilerGenerated]
	private readonly SlabMaterial O3A9QwU9xY7 = new SlabMaterial();

	[CompilerGenerated]
	private readonly SlabDetailingConfig pP49QQry7FH = new SlabDetailingConfig();

	[CompilerGenerated]
	private readonly SlabComboConfig Gga9Q6cRi7X = new SlabComboConfig();

	[CompilerGenerated]
	private readonly SlabRebarConfig GvZ9QrIVbrL = new SlabRebarConfig();

	[CompilerGenerated]
	private readonly ObservableCollection<string> FMD9QX0TYuY = new ObservableCollection<string> { "B15", "B20", "B22.5", "B25", "B30", "B35", "B40", "B45", "B50" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> Dgt9Q0e8b4j = new ObservableCollection<string> { "CB240-T", "CB300-V", "CB400-V", "CB500-V" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> Ahp9Q2FecV5 = new ObservableCollection<string> { "<40", "40-75", ">75" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> tdP9Qf4Err1 = new ObservableCollection<string> { "YES", "NO" };

	[CompilerGenerated]
	private readonly StripDefinition ft19QIInbGM = new StripDefinition();

	[CompilerGenerated]
	private readonly ObservableCollection<EtabsForceResult> CJM9Qyfne8w = new ObservableCollection<EtabsForceResult>();

	private EtabsForceResult xPv9QSorEbK;

	private bool lDV9QW1IEZ0;

	private string qGq9Q8E9YCv;

	[CompilerGenerated]
	private readonly ObservableCollection<string> UbZ9Q5Ts46U = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> Jdv9Qu1mYKx = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<SlabComboSelectionItem> mg19Q1pGro4 = new ObservableCollection<SlabComboSelectionItem>();

	private bool MFS9Q7hyNAl;

	private string HMP9QOumPSk;

	private List<EtabsForceResult> jU79Qqowwcp = new List<EtabsForceResult>();

	[CompilerGenerated]
	private readonly ObservableCollection<SlabDesignResult> t2G9Qg8aIAG = new ObservableCollection<SlabDesignResult>();

	[CompilerGenerated]
	private readonly ObservableCollection<SlabOptimizationResult> j0V9QaWZ7JQ = new ObservableCollection<SlabOptimizationResult>();

	[CompilerGenerated]
	private readonly ObservableCollection<SlabCheckResult> CGK9QKx9sid = new ObservableCollection<SlabCheckResult>();

	[CompilerGenerated]
	private readonly ObservableCollection<SlabSummaryRow> tG19QETecfG = new ObservableCollection<SlabSummaryRow>();

	[CompilerGenerated]
	private readonly ObservableCollection<SlabSummaryRow> Meu9Q47uHVW = new ObservableCollection<SlabSummaryRow>();

	private bool w4d9QoEnxaH = true;

	private bool rAh9QkytITI = true;

	private bool vfb9QAt6Mj0 = true;

	private bool YAT9QFT71Ta;

	private bool T9R9QYcVVSF = true;

	private bool PAi9QdLy135 = true;

	private string Qvg9QplFqHH;

	private string eXC9Qtc0VSs = "8";

	private string JdN9QzlgYA3 = "14";

	private string Jeh96V5daKF = "14";

	private bool khy96nvQ8R3 = true;

	private bool eAY96sgXo4P = true;

	private bool IuT96HuXM7c = true;

	private bool KPQ96URYbmy = true;

	private bool ovx96L61O43;

	private bool e0X96C6Q6Ad;

	[CompilerGenerated]
	private List<EtabsBeamGeometry> s8k96iORcau = new List<EtabsBeamGeometry>();

	[CompilerGenerated]
	private List<EtabsColumnGeometry> Ya496eEpvg8 = new List<EtabsColumnGeometry>();

	[CompilerGenerated]
	private List<EtabsSlabGeometry> cCZ96lOS6u0 = new List<EtabsSlabGeometry>();

	[CompilerGenerated]
	private List<double> nLB96MimGML = new List<double>();

	[CompilerGenerated]
	private List<string> Fgo969yJSCN = new List<string>();

	[CompilerGenerated]
	private List<double> dhn96xFGYcE = new List<double>();

	[CompilerGenerated]
	private List<string> wur96mKNVLK = new List<string>();

	private double RGR96jYBvQg = 1.5;

	private ObservableCollection<string> Qui96NYsdQ8;

	private string IiA96cOUrDm;

	private string MLb96TDSydk;

	private string vHr963YBgIG;

	private string gGB96ZXLqQv;

	private string Wh596PAnBp8 = "ETABS";

	[CompilerGenerated]
	private readonly List<string> R6m96REjxoG = new List<string> { "ETABS", "SAFE" };

	private ObservableCollection<AnalysisProcessItem> UK296JaxSeH = new ObservableCollection<AnalysisProcessItem>();

	private AnalysisProcessItem nG196D8g6WB;

	private HashSet<string> qYX96b6SXup = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	[CompilerGenerated]
	private readonly ICommand KkN96vggX1x;

	[CompilerGenerated]
	private readonly ICommand yOD96BSL0oC;

	[CompilerGenerated]
	private readonly ICommand by496GsQQqR;

	[CompilerGenerated]
	private readonly ICommand r5H96hNJZao;

	[CompilerGenerated]
	private readonly ICommand qro96wU1hFa;

	[CompilerGenerated]
	private readonly ICommand T7X96QMZE0P;

	[CompilerGenerated]
	private readonly ICommand fly966aeHBm;

	[CompilerGenerated]
	private readonly ICommand JQw96rj016C;

	[CompilerGenerated]
	private readonly ICommand CIp96XZ48vP;

	[CompilerGenerated]
	private readonly ICommand P2i960bhCXS;

	[CompilerGenerated]
	private ICommand add962BqGt7;

	[CompilerGenerated]
	private readonly ICommand ni696fgBaym;

	[CompilerGenerated]
	private readonly ICommand Eja96IaqsdD;

	[CompilerGenerated]
	private readonly ICommand sdh96ybGeZ1;

	private double hqH96S4P0MA = 200.0;

	private bool SfV96WkcBaC;

	internal static object Bf3kkVQtPy0ErDOiQjxG;

	public SlabMaterial Material
	{
		[CompilerGenerated]
		get
		{
			return O3A9QwU9xY7;
		}
	}

	public SlabDetailingConfig Config
	{
		[CompilerGenerated]
		get
		{
			return pP49QQry7FH;
		}
	}

	public SlabComboConfig Combos
	{
		[CompilerGenerated]
		get
		{
			return Gga9Q6cRi7X;
		}
	}

	public SlabRebarConfig RebarConfig
	{
		[CompilerGenerated]
		get
		{
			return GvZ9QrIVbrL;
		}
	}

	public ObservableCollection<string> ConcreteGradesList
	{
		[CompilerGenerated]
		get
		{
			return FMD9QX0TYuY;
		}
	}

	public ObservableCollection<string> SteelGradesList
	{
		[CompilerGenerated]
		get
		{
			return Dgt9Q0e8b4j;
		}
	}

	public ObservableCollection<string> HumidityList
	{
		[CompilerGenerated]
		get
		{
			return Ahp9Q2FecV5;
		}
	}

	public ObservableCollection<string> YesNoList
	{
		[CompilerGenerated]
		get
		{
			return tdP9Qf4Err1;
		}
	}

	public StripDefinition StripDef
	{
		[CompilerGenerated]
		get
		{
			return ft19QIInbGM;
		}
	}

	public ObservableCollection<EtabsForceResult> ForceResults
	{
		[CompilerGenerated]
		get
		{
			return CJM9Qyfne8w;
		}
	}

	public EtabsForceResult SelectedForceResult
	{
		get
		{
			return xPv9QSorEbK;
		}
		set
		{
			xPv9QSorEbK = value;
			OnPropertyChanged("SelectedForceResult");
		}
	}

	public bool IsEtabsConnected
	{
		get
		{
			return lDV9QW1IEZ0;
		}
		private set
		{
			lDV9QW1IEZ0 = value;
			OnPropertyChanged("IsEtabsConnected");
		}
	}

	public string ConnectedEtabsFile
	{
		get
		{
			return qGq9Q8E9YCv;
		}
		set
		{
			qGq9Q8E9YCv = value;
			OnPropertyChanged("ConnectedEtabsFile");
		}
	}

	public ObservableCollection<string> LoadCombos
	{
		[CompilerGenerated]
		get
		{
			return UbZ9Q5Ts46U;
		}
	}

	public ObservableCollection<string> Stories
	{
		[CompilerGenerated]
		get
		{
			return Jdv9Qu1mYKx;
		}
	}

	public bool IsCalculateCrack
	{
		get
		{
			return Combos.CalculateCrack;
		}
		set
		{
			Combos.CalculateCrack = value;
			OnPropertyChanged("IsCalculateCrack");
		}
	}

	public string CalculateCrackString
	{
		get
		{
			if (!Combos.CalculateCrack)
			{
				return "NO";
			}
			return "YES";
		}
		set
		{
			Combos.CalculateCrack = value == "YES";
			OnPropertyChanged("CalculateCrackString");
		}
	}

	public ObservableCollection<SlabComboSelectionItem> AvailableUlsCombos
	{
		[CompilerGenerated]
		get
		{
			return mg19Q1pGro4;
		}
	}

	public bool IsAllUlsSelected
	{
		get
		{
			return MFS9Q7hyNAl;
		}
		set
		{
			MFS9Q7hyNAl = value;
			OnPropertyChanged("IsAllUlsSelected");
			foreach (SlabComboSelectionItem availableUlsCombo in AvailableUlsCombos)
			{
				availableUlsCombo.IsSelected = value;
			}
		}
	}

	public string SelectedStory
	{
		get
		{
			return HMP9QOumPSk;
		}
		set
		{
			HMP9QOumPSk = value;
			OnPropertyChanged("SelectedStory");
		}
	}

	public ObservableCollection<SlabDesignResult> DesignResults
	{
		[CompilerGenerated]
		get
		{
			return t2G9Qg8aIAG;
		}
	}

	public ObservableCollection<SlabOptimizationResult> OptResults
	{
		[CompilerGenerated]
		get
		{
			return j0V9QaWZ7JQ;
		}
	}

	public ObservableCollection<SlabCheckResult> CheckResults
	{
		[CompilerGenerated]
		get
		{
			return CGK9QKx9sid;
		}
	}

	public ObservableCollection<SlabSummaryRow> SummaryResults
	{
		[CompilerGenerated]
		get
		{
			return tG19QETecfG;
		}
	}

	public ObservableCollection<SlabSummaryRow> ReportResults
	{
		[CompilerGenerated]
		get
		{
			return Meu9Q47uHVW;
		}
	}

	public bool ShowStripName
	{
		get
		{
			return w4d9QoEnxaH;
		}
		set
		{
			w4d9QoEnxaH = value;
			OnPropertyChanged("ShowStripName");
		}
	}

	public bool ShowTopRebar
	{
		get
		{
			return rAh9QkytITI;
		}
		set
		{
			rAh9QkytITI = value;
			OnPropertyChanged("ShowTopRebar");
		}
	}

	public bool ShowBotRebar
	{
		get
		{
			return vfb9QAt6Mj0;
		}
		set
		{
			vfb9QAt6Mj0 = value;
			OnPropertyChanged("ShowBotRebar");
		}
	}

	public bool ShowAddRebar
	{
		get
		{
			return YAT9QFT71Ta;
		}
		set
		{
			YAT9QFT71Ta = value;
			OnPropertyChanged("ShowAddRebar");
		}
	}

	public bool ShowPX
	{
		get
		{
			return T9R9QYcVVSF;
		}
		set
		{
			T9R9QYcVVSF = value;
			OnPropertyChanged("ShowPX");
		}
	}

	public bool ShowPY
	{
		get
		{
			return PAi9QdLy135;
		}
		set
		{
			PAi9QdLy135 = value;
			OnPropertyChanged("ShowPY");
		}
	}

	public string SelectedPlanStory
	{
		get
		{
			return Qvg9QplFqHH;
		}
		set
		{
			Qvg9QplFqHH = value;
			OnPropertyChanged("SelectedPlanStory");
		}
	}

	public string PlanFontSize
	{
		get
		{
			return eXC9Qtc0VSs;
		}
		set
		{
			eXC9Qtc0VSs = value;
			OnPropertyChanged("PlanFontSize");
		}
	}

	public string TextOffsetTop
	{
		get
		{
			return JdN9QzlgYA3;
		}
		set
		{
			JdN9QzlgYA3 = value;
			OnPropertyChanged("TextOffsetTop");
		}
	}

	public string TextOffsetBot
	{
		get
		{
			return Jeh96V5daKF;
		}
		set
		{
			Jeh96V5daKF = value;
			OnPropertyChanged("TextOffsetBot");
		}
	}

	public bool ShowFsRatio
	{
		get
		{
			return khy96nvQ8R3;
		}
		set
		{
			khy96nvQ8R3 = value;
			OnPropertyChanged("ShowFsRatio");
		}
	}

	public bool ShowBeams
	{
		get
		{
			return eAY96sgXo4P;
		}
		set
		{
			eAY96sgXo4P = value;
			OnPropertyChanged("ShowBeams");
		}
	}

	public bool ShowColumns
	{
		get
		{
			return IuT96HuXM7c;
		}
		set
		{
			IuT96HuXM7c = value;
			OnPropertyChanged("ShowColumns");
		}
	}

	public bool ShowSlabs
	{
		get
		{
			return KPQ96URYbmy;
		}
		set
		{
			KPQ96URYbmy = value;
			OnPropertyChanged("ShowSlabs");
		}
	}

	public bool ShowAllStations
	{
		get
		{
			return ovx96L61O43;
		}
		set
		{
			ovx96L61O43 = value;
			OnPropertyChanged("ShowAllStations");
		}
	}

	public bool ShowCrackInfo
	{
		get
		{
			return e0X96C6Q6Ad;
		}
		set
		{
			e0X96C6Q6Ad = value;
			OnPropertyChanged("ShowCrackInfo");
		}
	}

	public List<EtabsBeamGeometry> BeamGeometries
	{
		[CompilerGenerated]
		get
		{
			return s8k96iORcau;
		}
		[CompilerGenerated]
		set
		{
			s8k96iORcau = value;
		}
	}

	public List<EtabsColumnGeometry> ColumnGeometries
	{
		[CompilerGenerated]
		get
		{
			return Ya496eEpvg8;
		}
		[CompilerGenerated]
		set
		{
			Ya496eEpvg8 = value;
		}
	}

	public List<EtabsSlabGeometry> SlabGeometries
	{
		[CompilerGenerated]
		get
		{
			return cCZ96lOS6u0;
		}
		[CompilerGenerated]
		set
		{
			cCZ96lOS6u0 = value;
		}
	}

	public List<double> GridXs
	{
		[CompilerGenerated]
		get
		{
			return nLB96MimGML;
		}
		[CompilerGenerated]
		set
		{
			nLB96MimGML = value;
		}
	}

	public List<string> GridXNames
	{
		[CompilerGenerated]
		get
		{
			return Fgo969yJSCN;
		}
		[CompilerGenerated]
		set
		{
			Fgo969yJSCN = value;
		}
	}

	public List<double> GridYs
	{
		[CompilerGenerated]
		get
		{
			return dhn96xFGYcE;
		}
		[CompilerGenerated]
		set
		{
			dhn96xFGYcE = value;
		}
	}

	public List<string> GridYNames
	{
		[CompilerGenerated]
		get
		{
			return wur96mKNVLK;
		}
		[CompilerGenerated]
		set
		{
			wur96mKNVLK = value;
		}
	}

	public double TextHeightMm
	{
		get
		{
			return RGR96jYBvQg;
		}
		set
		{
			RGR96jYBvQg = value;
			OnPropertyChanged("TextHeightMm");
		}
	}

	public ObservableCollection<string> TextColors
	{
		get
		{
			return Qui96NYsdQ8;
		}
		set
		{
			Qui96NYsdQ8 = value;
			OnPropertyChanged("TextColors");
		}
	}

	public string SelectedTextColor
	{
		get
		{
			return IiA96cOUrDm;
		}
		set
		{
			IiA96cOUrDm = value;
			OnPropertyChanged("SelectedTextColor");
		}
	}

	public string SelectedTopTextColor
	{
		get
		{
			return MLb96TDSydk;
		}
		set
		{
			MLb96TDSydk = value;
			OnPropertyChanged("SelectedTopTextColor");
		}
	}

	public string SelectedBotTextColor
	{
		get
		{
			return vHr963YBgIG;
		}
		set
		{
			vHr963YBgIG = value;
			OnPropertyChanged("SelectedBotTextColor");
		}
	}

	public string SelectedAddTextColor
	{
		get
		{
			return gGB96ZXLqQv;
		}
		set
		{
			gGB96ZXLqQv = value;
			OnPropertyChanged("SelectedAddTextColor");
		}
	}

	public string TargetSoftware
	{
		get
		{
			return Wh596PAnBp8;
		}
		set
		{
			Wh596PAnBp8 = value;
			OnPropertyChanged("TargetSoftware");
			GOQ9Qeeq7IH(null);
		}
	}

	public List<string> AvailableSoftwares
	{
		[CompilerGenerated]
		get
		{
			return R6m96REjxoG;
		}
	}

	public ObservableCollection<AnalysisProcessItem> RunningInstances
	{
		get
		{
			return UK296JaxSeH;
		}
		set
		{
			UK296JaxSeH = value;
			OnPropertyChanged("RunningInstances");
		}
	}

	public AnalysisProcessItem SelectedInstance
	{
		get
		{
			return nG196D8g6WB;
		}
		set
		{
			nG196D8g6WB = value;
			OnPropertyChanged("SelectedInstance");
		}
	}

	public HashSet<string> SelectedStripNames => qYX96b6SXup;

	public List<EtabsForceResult> AllExtractedResults => jU79Qqowwcp;

	public ICommand ScanProcessesCommand
	{
		[CompilerGenerated]
		get
		{
			return KkN96vggX1x;
		}
	}

	public ICommand ConnectEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return yOD96BSL0oC;
		}
	}

	public ICommand SyncEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return by496GsQQqR;
		}
	}

	public ICommand FilterSelectedStripsCommand
	{
		[CompilerGenerated]
		get
		{
			return r5H96hNJZao;
		}
	}

	public ICommand ClearStripFilterCommand
	{
		[CompilerGenerated]
		get
		{
			return qro96wU1hFa;
		}
	}

	public ICommand CalculateDesignCommand
	{
		[CompilerGenerated]
		get
		{
			return T7X96QMZE0P;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return fly966aeHBm;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return JQw96rj016C;
		}
	}

	public ICommand ApplyManualThicknessCommand
	{
		[CompilerGenerated]
		get
		{
			return CIp96XZ48vP;
		}
	}

	public ICommand ApplyToRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return P2i960bhCXS;
		}
	}

	public ICommand RequestCloseCommand
	{
		[CompilerGenerated]
		get
		{
			return add962BqGt7;
		}
		[CompilerGenerated]
		set
		{
			add962BqGt7 = value;
		}
	}

	public ICommand SaveSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return ni696fgBaym;
		}
	}

	public ICommand LoadSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return Eja96IaqsdD;
		}
	}

	public ICommand ResetSpacingCommand
	{
		[CompilerGenerated]
		get
		{
			return sdh96ybGeZ1;
		}
	}

	public double ManualThickness
	{
		get
		{
			return hqH96S4P0MA;
		}
		set
		{
			hqH96S4P0MA = value;
			OnPropertyChanged("ManualThickness");
		}
	}

	public bool UseManualPick
	{
		get
		{
			return SfV96WkcBaC;
		}
		set
		{
			SfV96WkcBaC = value;
			OnPropertyChanged("UseManualPick");
		}
	}

	public TinhSanViewModel(Document document_1)
	{
		mM09QBx27eO = document_1;
		HeB9QhuPA5e = new ApplySlabRebarNoteHandler(this);
		Gk19QG13I7X = ExternalEvent.Create(HeB9QhuPA5e);
		KkN96vggX1x = new RelayCommand(GOQ9Qeeq7IH);
		yOD96BSL0oC = new RelayCommand(eeS9QlgWMl4);
		by496GsQQqR = new RelayCommand(kdT9QMt7H1P);
		r5H96hNJZao = new RelayCommand(w7D9Q96FMeJ);
		qro96wU1hFa = new RelayCommand(VBf9QjyJm3H);
		T7X96QMZE0P = new RelayCommand(r4G9QNA8CvY);
		fly966aeHBm = new RelayCommand(p9p9Qi7KLf5);
		JQw96rj016C = new RelayCommand(N1d9Qcaq3oT);
		P2i960bhCXS = new RelayCommand(Pvs9QCwFLUG);
		ni696fgBaym = new RelayCommand(vLw9QRJVRO6);
		Eja96IaqsdD = new RelayCommand(ziZ9QJPoOY4);
		sdh96ybGeZ1 = new RelayCommand(a529QPnALTY);
		TextColors = new ObservableCollection<string> { "Đen (Black)", "Đỏ (Red)", "Xanh lam (Blue)", "Tím (Magenta)" };
		SelectedTextColor = TextColors[0];
		SelectedTopTextColor = TextColors[2];
		SelectedBotTextColor = TextColors[1];
		SelectedAddTextColor = TextColors[3];
	}

	private void Pvs9QCwFLUG(object object_2)
	{
		if (SummaryResults.Count == 0)
		{
			MessageBox.Show("Chưa có kết quả tính toán để áp dụng.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else
		{
			Gk19QG13I7X.Raise();
		}
	}

	private void p9p9Qi7KLf5(object object_2)
	{
		SlabDesignExcelExporter.YjG9h5dlEUH(ConnectedEtabsFile, Material, Config, ReportResults);
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT_Structural", "Configs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			CalcReportHtmlStyles.xaj9wzWpvZG(text, Material, Config, ReportResults);
		}
		catch
		{
		}
	}

	private void GOQ9Qeeq7IH(object object_2)
	{
		try
		{
			List<AnalysisProcessItem> list = new List<AnalysisProcessItem>();
			Process[] processesByName = Process.GetProcessesByName(TargetSoftware);
			foreach (Process process in processesByName)
			{
				try
				{
					string text = process.MainWindowTitle;
					if (string.IsNullOrWhiteSpace(text))
					{
						text = TargetSoftware;
					}
					list.Add(new AnalysisProcessItem
					{
						Pid = process.Id,
						Title = text
					});
				}
				catch
				{
				}
			}
			RunningInstances = new ObservableCollection<AnalysisProcessItem>(list);
			if (RunningInstances.Count > 0)
			{
				SelectedInstance = RunningInstances[0];
			}
			else
			{
				SelectedInstance = null;
			}
		}
		catch
		{
		}
	}

	private void eeS9QlgWMl4(object object_2)
	{
		try
		{
			IsEtabsConnected = false;
			qYX96b6SXup.Clear();
			EtabsDataReader etabsDataReader2 = new EtabsDataReader();
			int? targetPid = SelectedInstance?.Pid;
			if (!etabsDataReader2.Connect(TargetSoftware, targetPid))
			{
				return;
			}
			ConnectedEtabsFile = etabsDataReader2.Oif9hNuYd52();
			jU79Qqowwcp = etabsDataReader2.DWw9hZptrDl();
			LoadCombos.Clear();
			AvailableUlsCombos.Clear();
			List<string> list = (from x in jU79Qqowwcp
				select x.ComboName into c
				where !string.IsNullOrWhiteSpace(c)
				select c).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy((string c) => c, new TinhSanNaturalStringComparer()).ToList();
			foreach (string item5 in list)
			{
				LoadCombos.Add(item5);
				AvailableUlsCombos.Add(new SlabComboSelectionItem
				{
					Name = item5,
					IsSelected = item5.ToUpper().Contains("BAO")
				});
			}
			Combos.UlsCombo = LoadCombos.FirstOrDefault((string c) => c.ToUpper().Contains("BAO")) ?? LoadCombos.FirstOrDefault();
			Combos.SlsShortCombo = LoadCombos.FirstOrDefault((string c) => c.ToUpper().Contains("HT") || c.ToUpper().Contains("TC")) ?? LoadCombos.FirstOrDefault();
			Combos.SlsLongCombo = LoadCombos.FirstOrDefault((string c) => c.ToUpper().Contains("DH")) ?? LoadCombos.FirstOrDefault();
			Stories.Clear();
			Stories.Add("Tất cả");
			List<string> list2 = (from x in jU79Qqowwcp
				select x.Story into s
				where !string.IsNullOrWhiteSpace(s)
				select s).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy((string s) => s, new TinhSanNaturalStringComparer()).ToList();
			foreach (string item6 in list2)
			{
				Stories.Add(item6);
			}
			SelectedStory = "Tất cả";
			string text = "";
			try
			{
				(List<EtabsBeamGeometry>, List<EtabsColumnGeometry>, List<EtabsSlabGeometry>) tuple = etabsDataReader2.lk79h6XaXSf();
				BeamGeometries = tuple.Item1;
				ColumnGeometries = tuple.Item2;
				SlabGeometries = tuple.Item3;
				(List<double>, List<string>, List<double>, List<string>) tuple2 = etabsDataReader2.bhO9hmlEqu9();
				List<double> item = tuple2.Item1;
				List<string> item2 = tuple2.Item2;
				List<double> item3 = tuple2.Item3;
				List<string> item4 = tuple2.Item4;
				GridXs = item;
				GridXNames = item2;
				GridYs = item3;
				GridYNames = item4;
				text = $"\nHình học: {tuple.Item1.Count} dầm, {tuple.Item2.Count} cột, {tuple.Item3.Count} sàn, {item.Count} lưới X, {item3.Count} lưới Y.";
			}
			catch (Exception ex)
			{
				text = "\n⚠ Lỗi import hình học: " + ex.Message;
			}
			IsEtabsConnected = true;
			etabsDataReader2.nH29hfwDcRo();
			ForceResults.Clear();
			foreach (EtabsForceResult item7 in jU79Qqowwcp)
			{
				ForceResults.Add(item7);
			}
			MessageBox.Show($"Đã tải thành công {jU79Qqowwcp.Count} mẫu dữ liệu Strip từ ETABS!\nCó {list.Count} tổ hợp và {list2.Count} tầng.{text}\nBấm Tính Thép hoặc Lọc để tiếp tục.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex2)
		{
			MessageBox.Show(ex2.Message, "Lỗi kết nối ETABS", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void kdT9QMt7H1P(object object_2)
	{
		if (IsEtabsConnected)
		{
			List<string> list = (from x in AvailableUlsCombos
				where x.IsSelected
				select x.Name).ToList();
			if (list.Count != 0)
			{
				try
				{
					List<string> VAhDBg06PeE = new List<string>(list);
					if (Combos.CalculateCrack)
					{
						if (!string.IsNullOrEmpty(Combos.SlsShortCombo))
						{
							VAhDBg06PeE.Add(Combos.SlsShortCombo);
						}
						if (!string.IsNullOrEmpty(Combos.SlsLongCombo))
						{
							VAhDBg06PeE.Add(Combos.SlsLongCombo);
						}
					}
					IEnumerable<EtabsForceResult> source = jU79Qqowwcp.Where((EtabsForceResult x) => VAhDBg06PeE.Any((string sc) =>
					{
						if (x.ComboName == null)
						{
							return false;
						}
						return x.ComboName.Trim().Equals(sc.Trim(), StringComparison.OrdinalIgnoreCase) || x.ComboName.Trim().StartsWith(sc.Trim(), StringComparison.OrdinalIgnoreCase);
					}));
					if (!string.IsNullOrEmpty(SelectedStory) && SelectedStory != "Tất cả")
					{
						source = source.Where((EtabsForceResult etabsForceResult_1) => !string.IsNullOrEmpty(etabsForceResult_1.Story) && etabsForceResult_1.Story.Equals(SelectedStory, StringComparison.OrdinalIgnoreCase));
					}
					if (qYX96b6SXup != null && qYX96b6SXup.Count > 0)
					{
						source = source.Where((EtabsForceResult etabsForceResult_1) => qYX96b6SXup.Contains(etabsForceResult_1.StripName));
					}
					List<EtabsForceResult> list2 = source.ToList();
					ForceResults.Clear();
					foreach (EtabsForceResult item in list2)
					{
						ForceResults.Add(item);
					}
					if (list2.Any())
					{
						string text = string.Join(", ", list);
						if (text.Length > 30)
						{
							text = text.Substring(0, 27) + "...";
						}
						if (object_2 as string != "FilterSelected")
						{
							MessageBox.Show($"Đã hiển thị {list2.Count} dải Strip (Combo ULS: {text}, Tầng: {SelectedStory ?? "Tất cả"})!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
						}
					}
					else
					{
						MessageBox.Show("Không tìm thấy dữ liệu nội lực Strip cho các Combo ULS đã chọn.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					}
					return;
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message, "Lỗi hiển thị dữ liệu", MessageBoxButton.OK, MessageBoxImage.Hand);
					return;
				}
			}
			MessageBox.Show("Vui lòng chọn ít nhất 1 Tổ hợp bao TTGHI để lọc.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		else
		{
			MessageBox.Show("Vui lòng Nhấp Kết nối & Tải từ ETABS trước.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void w7D9Q96FMeJ(object object_2)
	{
		if (!IsEtabsConnected)
		{
			MessageBox.Show("Vui lòng Nhấp Kết nối & Tải từ ETABS trước.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		try
		{
			EtabsDataReader etabsDataReader2 = new EtabsDataReader();
			int? targetPid = SelectedInstance?.Pid;
			if (etabsDataReader2.Connect(TargetSoftware, targetPid))
			{
				List<string> list = etabsDataReader2.US29h3RKT0v();
				etabsDataReader2.nH29hfwDcRo();
				if (list != null && list.Count != 0)
				{
					qYX96b6SXup = new HashSet<string>(list, StringComparer.OrdinalIgnoreCase);
					OnPropertyChanged("SelectedStripNames");
					kdT9QMt7H1P("FilterSelected");
					MessageBox.Show($"Đã lọc hiển thị {qYX96b6SXup.Count} dải Strip đang chọn trên ETABS. Bấm 'Tính Thép Sàn' để tính toán các Strip này.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				else if (MessageBox.Show("Không tìm thấy Strip nào đang được chọn trên ETABS.\nBạn có muốn XÓA BỘ LỌC và hiển thị toàn bộ các Strip không?", "Thông báo", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
				{
					qYX96b6SXup.Clear();
					OnPropertyChanged("SelectedStripNames");
					kdT9QMt7H1P("FilterSelected");
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi kết nối ETABS để quét chọn: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	public void kiI9QxyLlen(string string_11)
	{
		if (!string.IsNullOrEmpty(string_11))
		{
			if (!qYX96b6SXup.Contains(string_11))
			{
				qYX96b6SXup.Add(string_11);
			}
			else
			{
				qYX96b6SXup.Remove(string_11);
			}
			OnPropertyChanged("SelectedStripNames");
			kdT9QMt7H1P("FilterSelected");
		}
	}

	public void DoP9Qmo7jlm(IEnumerable<string> ienumerable_0)
	{
		if (ienumerable_0 == null || !ienumerable_0.Any())
		{
			return;
		}
		bool flag = ienumerable_0.Any((string string_11) => !qYX96b6SXup.Contains(string_11));
		foreach (string item in ienumerable_0)
		{
			if (!string.IsNullOrEmpty(item))
			{
				if (!flag)
				{
					qYX96b6SXup.Remove(item);
				}
				else
				{
					qYX96b6SXup.Add(item);
				}
			}
		}
		OnPropertyChanged("SelectedStripNames");
		kdT9QMt7H1P("FilterSelected");
	}

	private void VBf9QjyJm3H(object object_2)
	{
		qYX96b6SXup.Clear();
		OnPropertyChanged("SelectedStripNames");
		kdT9QMt7H1P("FilterSelected");
	}

	private void r4G9QNA8CvY(object object_2)
	{
		if (ForceResults.Count != 0)
		{
			try
			{
				DesignResults.Clear();
				CheckResults.Clear();
				SummaryResults.Clear();
				List<string> DARDB4Ci0RW = (from x in AvailableUlsCombos
					where x.IsSelected
					select x.Name).ToList();
				List<EtabsForceResult> list = ForceResults.Where((EtabsForceResult x) => DARDB4Ci0RW.Any((string c) => string.Equals(x.ComboName, c, StringComparison.OrdinalIgnoreCase))).ToList();
				if (list.Count != 0)
				{
					SlabStripDesigner slabStripDesigner2 = new SlabStripDesigner();
					SteelGradeChecker steelGradeChecker = new SteelGradeChecker();
					foreach (EtabsForceResult VX4DBFBKwbK in list)
					{
						SlabDesignResult slabDesignResult = slabStripDesigner2.NMZ9hadV3UV(VX4DBFBKwbK, Material, Config, bool_0: true);
						DesignResults.Add(slabDesignResult);
						SlabDesignResult slabDesignResult2 = slabStripDesigner2.NMZ9hadV3UV(VX4DBFBKwbK, Material, Config, bool_0: false);
						DesignResults.Add(slabDesignResult2);
						SlabRebarOptimizer slabRebarOptimizer2 = new SlabRebarOptimizer();
						SlabOptimizationResult slabOptimizationResult = slabRebarOptimizer2.uPw9hk5f84u(slabDesignResult, RebarConfig.TopLayer);
						SlabOptimizationResult slabOptimizationResult2 = slabRebarOptimizer2.uPw9hk5f84u(slabDesignResult2, RebarConfig.BottomLayer);
						SlabCheckResult slabCheckResult = null;
						EtabsForceResult etabsForceResult = null;
						EtabsForceResult etabsForceResult2 = null;
						if (Combos.CalculateCrack)
						{
							etabsForceResult = jU79Qqowwcp.FirstOrDefault((EtabsForceResult x) => x.StripName == VX4DBFBKwbK.StripName && x.Story == VX4DBFBKwbK.Story && Math.Abs(x.Station - VX4DBFBKwbK.Station) < 0.001 && string.Equals(x.ComboName, Combos.SlsShortCombo, StringComparison.OrdinalIgnoreCase));
							etabsForceResult2 = jU79Qqowwcp.FirstOrDefault((EtabsForceResult x) => x.StripName == VX4DBFBKwbK.StripName && x.Story == VX4DBFBKwbK.Story && Math.Abs(x.Station - VX4DBFBKwbK.Station) < 0.001 && string.Equals(x.ComboName, Combos.SlsLongCombo, StringComparison.OrdinalIgnoreCase));
							slabCheckResult = steelGradeChecker.THv9h7WHBbT(VX4DBFBKwbK, etabsForceResult, etabsForceResult2, Config, Combos, Material, slabOptimizationResult, slabOptimizationResult2);
							CheckResults.Add(slabCheckResult);
						}
						SlabSummaryRow item = new SlabSummaryRow
						{
							StoryName = VX4DBFBKwbK.Story,
							StripName = VX4DBFBKwbK.StripName,
							Direction = VX4DBFBKwbK.Direction,
							ComboName = VX4DBFBKwbK.ComboName,
							Station = VX4DBFBKwbK.Station,
							StationX = VX4DBFBKwbK.StationX,
							StationY = VX4DBFBKwbK.StationY,
							StartX = VX4DBFBKwbK.StartX,
							StartY = VX4DBFBKwbK.StartY,
							MidX = VX4DBFBKwbK.MidX,
							MidY = VX4DBFBKwbK.MidY,
							EndX = VX4DBFBKwbK.EndX,
							EndY = VX4DBFBKwbK.EndY,
							Width_b = Math.Round(VX4DBFBKwbK.StripWidth, 2),
							Thickness_hs = VX4DBFBKwbK.StripThickness,
							a_Top = ((slabDesignResult.H0 == 0.0) ? Config.CoverTop : (VX4DBFBKwbK.StripThickness - slabDesignResult.H0)),
							a_Bot = ((slabDesignResult2.H0 == 0.0) ? Config.CoverBot : (VX4DBFBKwbK.StripThickness - slabDesignResult2.H0)),
							M_Top = ((VX4DBFBKwbK.NegativeMoment >= 0.0) ? 0.0 : Math.Round(VX4DBFBKwbK.NegativeMoment, 2)),
							AsReq_Top = Math.Round(slabDesignResult.As_req, 1),
							RebarLayout_Top = slabOptimizationResult.LayoutName,
							AsProv_Top = Math.Round(slabOptimizationResult.As_prov, 1),
							Fs_Top = ((!double.IsInfinity(slabOptimizationResult.Ratio)) ? Math.Round(slabOptimizationResult.Ratio, 1).ToString("F1") : "-"),
							IsFsTopOk = (Math.Round(slabOptimizationResult.Ratio, 1) >= Config.SafetyFactorTop),
							M_Bot = ((VX4DBFBKwbK.PositiveMoment <= 0.0) ? 0.0 : Math.Round(VX4DBFBKwbK.PositiveMoment, 2)),
							AsReq_Bot = Math.Round(slabDesignResult2.As_req, 1),
							RebarLayout_Bot = slabOptimizationResult2.LayoutName,
							AsProv_Bot = Math.Round(slabOptimizationResult2.As_prov, 1),
							Fs_Bot = ((!double.IsInfinity(slabOptimizationResult2.Ratio)) ? Math.Round(slabOptimizationResult2.Ratio, 1).ToString("F1") : "-"),
							IsFsBotOk = (Math.Round(slabOptimizationResult2.Ratio, 1) >= Config.SafetyFactorBot),
							M_Short = ((etabsForceResult == null) ? 0.0 : Math.Round(Math.Max((etabsForceResult.PositiveMoment <= 0.0) ? 0.0 : etabsForceResult.PositiveMoment, (etabsForceResult.NegativeMoment >= 0.0) ? 0.0 : Math.Abs(etabsForceResult.NegativeMoment)), 2)),
							M_Long = ((etabsForceResult2 != null) ? Math.Round(Math.Max((etabsForceResult2.PositiveMoment <= 0.0) ? 0.0 : etabsForceResult2.PositiveMoment, (etabsForceResult2.NegativeMoment >= 0.0) ? 0.0 : Math.Abs(etabsForceResult2.NegativeMoment)), 2) : 0.0),
							a_crc_Short = ((slabCheckResult == null) ? "-" : Math.Round(slabCheckResult.CrackWidth, 3).ToString()),
							a_crc_Long = ((slabCheckResult != null) ? Math.Round(slabCheckResult.CrackWidthLong, 3).ToString() : "-"),
							CrackCheckStatus = ((slabCheckResult == null) ? "-" : slabCheckResult.Conclusion)
						};
						SummaryResults.Add(item);
					}
					ReportResults.Clear();
					foreach (var item3 in from x in SummaryResults
						group x by new { x.StoryName, x.StripName })
					{
						SlabSummaryRow slabSummaryRow = item3.OrderBy((SlabSummaryRow x) => x.M_Top).FirstOrDefault();
						SlabSummaryRow slabSummaryRow2 = item3.OrderByDescending((SlabSummaryRow x) => x.M_Bot).FirstOrDefault();
						item3.OrderByDescending((SlabSummaryRow x) => Math.Max(x.M_Short, x.M_Long)).FirstOrDefault();
						if (slabSummaryRow != null && slabSummaryRow2 != null)
						{
							SlabSummaryRow item2 = new SlabSummaryRow
							{
								StoryName = item3.Key.StoryName,
								StripName = item3.Key.StripName,
								Direction = slabSummaryRow.Direction,
								ComboName = slabSummaryRow.ComboName,
								Width_b = slabSummaryRow.Width_b,
								Thickness_hs = slabSummaryRow.Thickness_hs,
								a_Top = slabSummaryRow.a_Top,
								M_Top = slabSummaryRow.M_Top,
								AsReq_Top = slabSummaryRow.AsReq_Top,
								RebarLayout_Top = slabSummaryRow.RebarLayout_Top,
								AsProv_Top = slabSummaryRow.AsProv_Top,
								Fs_Top = slabSummaryRow.Fs_Top,
								IsFsTopOk = slabSummaryRow.IsFsTopOk,
								a_Bot = slabSummaryRow2.a_Bot,
								M_Bot = slabSummaryRow2.M_Bot,
								AsReq_Bot = slabSummaryRow2.AsReq_Bot,
								RebarLayout_Bot = slabSummaryRow2.RebarLayout_Bot,
								AsProv_Bot = slabSummaryRow2.AsProv_Bot,
								Fs_Bot = slabSummaryRow2.Fs_Bot,
								IsFsBotOk = slabSummaryRow2.IsFsBotOk,
								M_Short = item3.Max((SlabSummaryRow x) => x.M_Short),
								M_Long = item3.Max((SlabSummaryRow x) => x.M_Long),
								a_crc_Short = (item3.Any((SlabSummaryRow x) => x.a_crc_Short != "-") ? Math.Round(item3.Where((SlabSummaryRow x) => x.a_crc_Short != "-").Max((SlabSummaryRow x) => (!double.TryParse(x.a_crc_Short, out var result)) ? 0.0 : result), 3).ToString() : "-"),
								a_crc_Long = (item3.Any((SlabSummaryRow x) => x.a_crc_Long != "-") ? Math.Round(item3.Where((SlabSummaryRow x) => x.a_crc_Long != "-").Max((SlabSummaryRow x) => double.TryParse(x.a_crc_Long, out var result) ? result : 0.0), 3).ToString() : "-"),
								CrackCheckStatus = (item3.Any((SlabSummaryRow x) => x.CrackCheckStatus == "KHÔNG ĐẠT") ? "KHÔNG ĐẠT" : (item3.Any((SlabSummaryRow x) => x.CrackCheckStatus == "ĐẠT") ? "ĐẠT" : "-"))
							};
							ReportResults.Add(item2);
						}
					}
					try
					{
						string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT_Structural", "Configs");
						if (!Directory.Exists(text))
						{
							Directory.CreateDirectory(text);
						}
						CalcReportHtmlStyles.xaj9wzWpvZG(text, Material, Config, ReportResults);
					}
					catch
					{
					}
					MessageBox.Show($"Đã tính toán xong diện tích thép (As_req) cho {list.Count} dải Strip và Nứt!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				else
				{
					MessageBox.Show("Dữ liệu hiện tại không chứa các Tổ hợp ULS đã chọn. Vui lòng bấm Lọc Dữ Liệu hoặc kiểm tra lại file ETABS.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi trong quá trình tính toán: " + ex.Message, "Lỗi tính toán", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Không có dữ liệu nội lực để tính toán. Vui lòng lọc dữ liệu trước.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void N1d9Qcaq3oT(object object_2)
	{
		if (ReportResults != null && ReportResults.Count != 0)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Title = "Lưu bảng tính Thép Sàn (HTML) (Không đổi tên file)",
				Filter = "HTML Files|*.html",
				FileName = "ThuyetMinh_TinhSan.html"
			};
			if (saveFileDialog.ShowDialog() != true)
			{
				return;
			}
			try
			{
				string? directoryName = Path.GetDirectoryName(saveFileDialog.FileName);
				string text = Path.Combine(directoryName, "ThuyetMinh_TinhSan.html");
				CalcReportHtmlStyles.xaj9wzWpvZG(directoryName, Material, Config, ReportResults);
				if (saveFileDialog.FileName != text && File.Exists(text))
				{
					if (File.Exists(saveFileDialog.FileName))
					{
						File.Delete(saveFileDialog.FileName);
					}
					File.Move(text, saveFileDialog.FileName);
				}
				MessageBox.Show("Đã xuất file HTML thuyết minh sàn thành công:\n" + saveFileDialog.FileName, "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi xuất HTML: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Không có dữ liệu để xuất HTML.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private void Egc9QTkPPlm()
	{
		ForceResults.Add(new EtabsForceResult
		{
			StripName = "CS-X1",
			Station = 0.0,
			Direction = "X",
			NegativeMoment = -48.72,
			PositiveMoment = 22.14,
			StripWidth = 1.75,
			ComboName = "COMB-BAO"
		});
		ForceResults.Add(new EtabsForceResult
		{
			StripName = "MS-X1",
			Station = 2.5,
			Direction = "X",
			NegativeMoment = -16.24,
			PositiveMoment = 14.76,
			StripWidth = 3.5,
			ComboName = "COMB-BAO"
		});
		DesignResults.Add(new SlabDesignResult
		{
			StripData = ForceResults[0],
			Location = "Gối (-)",
			Moment = 48.72,
			H0 = 167.0,
			Alpha_m = 0.103,
			Xi = 0.109,
			Zeta = 0.946,
			As_req = 875.0,
			Rho = 0.524,
			IsOk = true,
			StatusMessage = "ĐẠT"
		});
		DesignResults.Add(new SlabDesignResult
		{
			StripData = ForceResults[0],
			Location = "Nhịp (+)",
			Moment = 22.14,
			H0 = 167.0,
			Alpha_m = 0.047,
			Xi = 0.048,
			Zeta = 0.976,
			As_req = 387.0,
			Rho = 0.232,
			IsOk = true,
			StatusMessage = "ĐẠT"
		});
		OptResults.Add(new SlabOptimizationResult
		{
			Design = DesignResults[0],
			LayoutName = "14a170",
			As_prov = 904.0
		});
		OptResults.Add(new SlabOptimizationResult
		{
			Design = DesignResults[1],
			LayoutName = "12a250",
			As_prov = 452.0
		});
		CheckResults.Add(new SlabCheckResult
		{
			StripData = ForceResults[0],
			DeflectionShort = 11.2,
			DeflectionLong = 18.7,
			DeflectionLimit = 28.0,
			SigmaS = 198.0,
			CrackWidth = 0.17,
			CrackLimit = 0.3
		});
	}

	public void ves9Q351qfF(IList ilist_0, double double_2)
	{
		if (ilist_0 == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (object item2 in ilist_0)
		{
			if (item2 is EtabsForceResult etabsForceResult)
			{
				hashSet.Add(etabsForceResult.StripName + "|" + etabsForceResult.ComboName);
			}
		}
		foreach (EtabsForceResult item3 in jU79Qqowwcp)
		{
			string item = item3.StripName + "|" + item3.ComboName;
			if (hashSet.Contains(item))
			{
				item3.StripThickness = double_2;
			}
		}
	}

	public void nIw9QZJap2K(double double_2)
	{
		foreach (EtabsForceResult item in jU79Qqowwcp)
		{
			item.StripThickness = double_2;
		}
	}

	private void a529QPnALTY(object object_2)
	{
		string text = object_2 as string;
		Dictionary<int, int> dictionary = new Dictionary<int, int>
		{
			{ 8, 100 },
			{ 10, 120 },
			{ 12, 150 },
			{ 14, 170 },
			{ 16, 200 },
			{ 18, 200 },
			{ 20, 200 },
			{ 22, 250 },
			{ 25, 250 },
			{ 28, 300 },
			{ 32, 300 }
		};
		if (!(text == "Top"))
		{
			if (!(text == "Bot"))
			{
				return;
			}
			{
				foreach (RebarDiameterInfo diamond in RebarConfig.BottomLayer.Diamonds)
				{
					if (dictionary.TryGetValue(diamond.Diameter, out var value))
					{
						diamond.Spacing = value;
					}
				}
				return;
			}
		}
		foreach (RebarDiameterInfo diamond2 in RebarConfig.TopLayer.Diamonds)
		{
			if (dictionary.TryGetValue(diamond2.Diameter, out var value2))
			{
				diamond2.Spacing = value2;
			}
		}
	}

	private void vLw9QRJVRO6(object object_2)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "HT Structural Slab (*.htslab)|*.htslab|Etabs Slab Session (*.etabsslab)|*.etabsslab",
			DefaultExt = ".htslab",
			Title = "Lưu Phiên Tính Toán Sàn ETABS"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			SlabSessionData slabSessionData = new SlabSessionData
			{
				Material = Material,
				Config = Config,
				Combos = Combos,
				RebarConfig = RebarConfig,
				StripDef = StripDef,
				AvailableUlsCombos = AvailableUlsCombos.ToList(),
				AllExtractedResults = jU79Qqowwcp.ToList(),
				BeamGeometries = BeamGeometries.ToList(),
				ColumnGeometries = ColumnGeometries.ToList(),
				SlabGeometries = SlabGeometries.ToList(),
				GridXs = GridXs.ToList(),
				GridXNames = GridXNames.ToList(),
				GridYs = GridYs.ToList(),
				GridYNames = GridYNames.ToList(),
				DesignResults = DesignResults.ToList(),
				OptResults = OptResults.ToList(),
				CheckResults = CheckResults.ToList(),
				SummaryResults = SummaryResults.ToList(),
				ReportResults = ReportResults.ToList(),
				ShowStripName = ShowStripName,
				ShowTopRebar = ShowTopRebar,
				ShowBotRebar = ShowBotRebar,
				ShowAddRebar = ShowAddRebar,
				ShowPX = ShowPX,
				ShowPY = ShowPY,
				SelectedTextColor = SelectedTextColor,
				SelectedTopTextColor = SelectedTopTextColor,
				SelectedBotTextColor = SelectedBotTextColor,
				SelectedAddTextColor = SelectedAddTextColor,
				TextHeightMm = TextHeightMm,
				SelectedPlanStory = SelectedPlanStory,
				PlanFontSize = PlanFontSize,
				TextOffsetTop = TextOffsetTop,
				TextOffsetBot = TextOffsetBot,
				ShowFsRatio = ShowFsRatio,
				ShowBeams = ShowBeams,
				ShowColumns = ShowColumns,
				ShowSlabs = ShowSlabs,
				ShowAllStations = ShowAllStations,
				ShowCrackInfo = ShowCrackInfo,
				ManualThickness = ManualThickness,
				UseManualPick = UseManualPick,
				SelectedStory = SelectedStory,
				ConnectedEtabsFile = ConnectedEtabsFile
			};
			if (saveFileDialog.FileName.EndsWith(".etabsslab", StringComparison.OrdinalIgnoreCase))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(SlabSessionData));
				using StreamWriter textWriter = new StreamWriter(saveFileDialog.FileName, append: false, Encoding.UTF8);
				xmlSerializer.Serialize(textWriter, slabSessionData);
			}
			else
			{
				SlabSessionSqliteStorage.QlP9wOc4jFb(saveFileDialog.FileName, slabSessionData);
			}
			MessageBox.Show("Lưu phiên thành công:\n" + Path.GetFileName(saveFileDialog.FileName), "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi lưu file: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void ziZ9QJPoOY4(object object_2)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "HT Structural Slab (*.htslab;*.etabsslab)|*.htslab;*.etabsslab|SQLite Slab Project (*.htslab)|*.htslab|Etabs Slab Session (*.etabsslab)|*.etabsslab",
			DefaultExt = ".htslab",
			Title = "Mở Phiên Tính Toán Sàn ETABS"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			SlabSessionData slabSessionData = null;
			if (SlabSessionSqliteStorage.NPg9w1yFcbQ(openFileDialog.FileName))
			{
				slabSessionData = SlabSessionSqliteStorage.HP99wqW404q(openFileDialog.FileName);
			}
			else
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(SlabSessionData));
				using StreamReader textReader = new StreamReader(openFileDialog.FileName, Encoding.UTF8);
				slabSessionData = (SlabSessionData)xmlSerializer.Deserialize(textReader);
			}
			if (slabSessionData != null)
			{
				Material.ConcreteGrade = slabSessionData.Material.ConcreteGrade;
				Material.SteelGradeMain = slabSessionData.Material.SteelGradeMain;
				Material.SteelGradeSub = slabSessionData.Material.SteelGradeSub;
				Material.GammaB = slabSessionData.Material.GammaB;
				Config.Cover = slabSessionData.Config.Cover;
				if (slabSessionData.Config.CoverTop != 0.0)
				{
					Config.CoverTop = slabSessionData.Config.CoverTop;
				}
				if (slabSessionData.Config.CoverBot != 0.0)
				{
					Config.CoverBot = slabSessionData.Config.CoverBot;
				}
				Config.SafetyFactorTop = slabSessionData.Config.SafetyFactorTop;
				Config.SafetyFactorBot = slabSessionData.Config.SafetyFactorBot;
				Config.CrackLimitLong = slabSessionData.Config.CrackLimitLong;
				Config.CrackLimitShort = slabSessionData.Config.CrackLimitShort;
				Config.Humidity = slabSessionData.Config.Humidity;
				Combos.CalculateCrack = slabSessionData.Combos.CalculateCrack;
				Combos.SlsLongCombo = slabSessionData.Combos.SlsLongCombo;
				Combos.SlsShortCombo = slabSessionData.Combos.SlsShortCombo;
				Combos.UlsCombo = slabSessionData.Combos.UlsCombo;
				Combos.UseCrackMoment = slabSessionData.Combos.UseCrackMoment;
				StripDef.Lx = slabSessionData.StripDef.Lx;
				StripDef.Ly = slabSessionData.StripDef.Ly;
				StripDef.NumX = slabSessionData.StripDef.NumX;
				StripDef.NumY = slabSessionData.StripDef.NumY;
				StripDef.MeshSize = slabSessionData.StripDef.MeshSize;
				StripDef.Story = slabSessionData.StripDef.Story;
				LoadCombos.Clear();
				AvailableUlsCombos.Clear();
				foreach (SlabComboSelectionItem item in slabSessionData.AvailableUlsCombos ?? new List<SlabComboSelectionItem>())
				{
					LoadCombos.Add(item.Name);
					AvailableUlsCombos.Add(item);
				}
				jU79Qqowwcp.Clear();
				ForceResults.Clear();
				foreach (EtabsForceResult item2 in slabSessionData.AllExtractedResults ?? new List<EtabsForceResult>())
				{
					jU79Qqowwcp.Add(item2);
				}
				BeamGeometries.Clear();
				BeamGeometries.AddRange(slabSessionData.BeamGeometries ?? new List<EtabsBeamGeometry>());
				ColumnGeometries.Clear();
				ColumnGeometries.AddRange(slabSessionData.ColumnGeometries ?? new List<EtabsColumnGeometry>());
				SlabGeometries.Clear();
				SlabGeometries.AddRange(slabSessionData.SlabGeometries ?? new List<EtabsSlabGeometry>());
				GridXs.Clear();
				GridXs.AddRange(slabSessionData.GridXs ?? new List<double>());
				GridXNames.Clear();
				GridXNames.AddRange(slabSessionData.GridXNames ?? new List<string>());
				GridYs.Clear();
				GridYs.AddRange(slabSessionData.GridYs ?? new List<double>());
				GridYNames.Clear();
				GridYNames.AddRange(slabSessionData.GridYNames ?? new List<string>());
				DesignResults.Clear();
				foreach (SlabDesignResult item3 in slabSessionData.DesignResults ?? new List<SlabDesignResult>())
				{
					DesignResults.Add(item3);
				}
				OptResults.Clear();
				foreach (SlabOptimizationResult item4 in slabSessionData.OptResults ?? new List<SlabOptimizationResult>())
				{
					OptResults.Add(item4);
				}
				CheckResults.Clear();
				foreach (SlabCheckResult item5 in slabSessionData.CheckResults ?? new List<SlabCheckResult>())
				{
					CheckResults.Add(item5);
				}
				SummaryResults.Clear();
				foreach (SlabSummaryRow item6 in slabSessionData.SummaryResults ?? new List<SlabSummaryRow>())
				{
					SummaryResults.Add(item6);
				}
				ReportResults.Clear();
				foreach (SlabSummaryRow item7 in slabSessionData.ReportResults ?? new List<SlabSummaryRow>())
				{
					ReportResults.Add(item7);
				}
				ShowStripName = slabSessionData.ShowStripName;
				ShowTopRebar = slabSessionData.ShowTopRebar;
				ShowBotRebar = slabSessionData.ShowBotRebar;
				ShowAddRebar = slabSessionData.ShowAddRebar;
				ShowPX = slabSessionData.ShowPX;
				ShowPY = slabSessionData.ShowPY;
				SelectedTextColor = slabSessionData.SelectedTextColor;
				SelectedTopTextColor = slabSessionData.SelectedTopTextColor;
				SelectedBotTextColor = slabSessionData.SelectedBotTextColor;
				SelectedAddTextColor = slabSessionData.SelectedAddTextColor;
				TextHeightMm = slabSessionData.TextHeightMm;
				SelectedPlanStory = slabSessionData.SelectedPlanStory;
				PlanFontSize = slabSessionData.PlanFontSize;
				TextOffsetTop = slabSessionData.TextOffsetTop;
				TextOffsetBot = slabSessionData.TextOffsetBot;
				ShowFsRatio = slabSessionData.ShowFsRatio;
				ShowBeams = slabSessionData.ShowBeams;
				ShowColumns = slabSessionData.ShowColumns;
				ShowSlabs = slabSessionData.ShowSlabs;
				ShowAllStations = slabSessionData.ShowAllStations;
				ShowCrackInfo = slabSessionData.ShowCrackInfo;
				ManualThickness = slabSessionData.ManualThickness;
				UseManualPick = slabSessionData.UseManualPick;
				Stories.Clear();
				Stories.Add("Tất cả");
				foreach (string item8 in (from x in jU79Qqowwcp
					select x.Story into s
					where !string.IsNullOrWhiteSpace(s)
					select s).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy((string s) => s, new TinhSanNaturalStringComparer()).ToList())
				{
					Stories.Add(item8);
				}
				SelectedStory = slabSessionData.SelectedStory;
				if (string.IsNullOrEmpty(SelectedStory) && Stories.Count > 0)
				{
					SelectedStory = "Tất cả";
				}
				ConnectedEtabsFile = slabSessionData.ConnectedEtabsFile;
				IsEtabsConnected = true;
				kdT9QMt7H1P(null);
				MessageBox.Show("Nạp phiên thành công:\n" + Path.GetFileName(openFileDialog.FileName), "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			throw new Exception("Không thể đọc dữ liệu từ file đã chọn.");
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi định dạng file hoặc phiên bản cũ không tương thích:\n" + ex.Message, "Lỗi Nạp Dữ Liệu", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	[CompilerGenerated]
	private bool ngS9QDNY6JM(EtabsForceResult etabsForceResult_1)
	{
		if (string.IsNullOrEmpty(etabsForceResult_1.Story))
		{
			return false;
		}
		return etabsForceResult_1.Story.Equals(SelectedStory, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool nqi9Qb1VWGY(EtabsForceResult etabsForceResult_1)
	{
		return qYX96b6SXup.Contains(etabsForceResult_1.StripName);
	}

	[CompilerGenerated]
	private bool u8b9QvCb67C(string string_11)
	{
		return !qYX96b6SXup.Contains(string_11);
	}

	internal static bool hluYwnQtRc4mgv4EnHpG()
	{
		return Bf3kkVQtPy0ErDOiQjxG == null;
	}
}
