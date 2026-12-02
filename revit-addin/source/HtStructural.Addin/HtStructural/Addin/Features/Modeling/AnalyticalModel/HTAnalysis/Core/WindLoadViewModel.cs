using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class WindLoadViewModel : INotifyPropertyChanged
{
	private readonly WindLoadCalculator NY3NJI0m4fT = new WindLoadCalculator();

	private int Ly1NJylBdpM = 1;

	private int PttNJS9NMOJ = 1;

	private bool XxDNJW8bNLm;

	private int TKqNJ8LabMm = 1;

	private int mJSNJ5Q3UEo;

	private double YnqNJuTonPu = 1.5;

	private double o33NJ1l1G2i;

	private int jjnNJ7svreS = 2;

	private double avONJOPGk7Q;

	private double N96NJqK6I49;

	private WindProvince phlNJgw72kF;

	private WindLocationInfo gUANJaUC8L5;

	private double bVWNJKLOpFj;

	private double dUYNJE1A2hq;

	private double epNNJ4UO5Bt;

	private double QiwNJoMn3YR;

	private double JL9NJkaTx9N;

	private double BCSNJADWJtE;

	private double Vl0NJFZnRgr = 0.5;

	private double owpNJYuYKQF = 0.5;

	private double JCTNJd8VcfM;

	private string KyvNJpscepB = "Chưa kết nối";

	private string dRfNJtqC7B6 = "";

	private WindTurbulenceParameters QOGNJzVPrYt;

	private WindTurbulenceParameters PG1NDVgneUf;

	private AerodynamicCoefficientResult dhpNDn8kBsA;

	private AerodynamicCoefficientResult JYANDsqrxu8;

	private string SeQNDHHerrg = "W_X";

	private string s1wNDUmjPHP = "W_Y";

	private double Y2XNDLmJ2vo = 1.0;

	private double OvdNDCUmt6C = 1.0;

	private string zMJNDihS8Fw;

	private string QKgNDeWRWBt;

	private string pgvNDlr5Fav;

	private string ex2NDMgmbTQ;

	private string wdPND9XayxA;

	private string numNDxKYBR8;

	private string eS5NDmUv2Vq;

	private string L9ENDjisn8G;

	private WindStoryItem pF6NDNchXI0;

	[CompilerGenerated]
	private ObservableCollection<WindStoryItem> maVNDcPZnUE = new ObservableCollection<WindStoryItem>();

	[CompilerGenerated]
	private ObservableCollection<ModalModeItem> hwpNDTuYZ7M = new ObservableCollection<ModalModeItem>();

	[CompilerGenerated]
	private ObservableCollection<WindStoryLoadResult> UOZND3sayy7 = new ObservableCollection<WindStoryLoadResult>();

	[CompilerGenerated]
	private ObservableCollection<WindStoryLoadResult> WR8NDZMxbCT = new ObservableCollection<WindStoryLoadResult>();

	[CompilerGenerated]
	private ObservableCollection<string> WnrNDPAGtJ8 = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<string> feqNDROAb5h = new ObservableCollection<string>();

	private List<(string, string, double, double)> RFsNDJDO19I = new List<(string, string, double, double)>();

	private static readonly double[] jDiNDDy0U5V;

	private static readonly double[] jWCNDbMQTY8;

	private static readonly double[] reiNDvdLefH;

	private double lWMNDBV7nXM;

	private double ccuNDGlegc9;

	private double bF4NDhY78Mr;

	private double J0YNDwFaJkm;

	private string CfENDQytwle = "ETABS";

	private string gQMND6jZBHQ = "1";

	private string L2mNDrC6vhg = "1";

	[CompilerGenerated]
	private readonly ICommand bdpNDXa0x7a;

	[CompilerGenerated]
	private readonly ICommand N9cND02naFM;

	[CompilerGenerated]
	private readonly ICommand kUvND22KiuL;

	[CompilerGenerated]
	private readonly ICommand yDqNDfWQFU7;

	[CompilerGenerated]
	private readonly ICommand y4xNDIMxG65;

	[CompilerGenerated]
	private readonly ICommand KJUNDy2GshN;

	[CompilerGenerated]
	private readonly ICommand bX2NDSXcLIv;

	[CompilerGenerated]
	private readonly ICommand Uw8NDW83SiU;

	[CompilerGenerated]
	private readonly ICommand kCpND8ovP57;

	[CompilerGenerated]
	private readonly ICommand oFSND5ge0NP;

	[CompilerGenerated]
	private readonly ICommand GP2NDukKkfB;

	[CompilerGenerated]
	private readonly ICommand aOLND1syW7t;

	[CompilerGenerated]
	private readonly ICommand os6ND7gTSA6;

	[CompilerGenerated]
	private readonly ICommand BWrNDOxPXca;

	[CompilerGenerated]
	private readonly ICommand vBXNDqqUYob;

	internal static object YHsRUy64exesi5g6LkM9;

	public WindStoryItem SelectedStory
	{
		get
		{
			return pF6NDNchXI0;
		}
		set
		{
			pF6NDNchXI0 = value;
			Gd6NJXbcbgI("SelectedStory");
		}
	}

	public ObservableCollection<WindStoryItem> Stories
	{
		[CompilerGenerated]
		get
		{
			return maVNDcPZnUE;
		}
		[CompilerGenerated]
		set
		{
			maVNDcPZnUE = value;
		}
	}

	public ObservableCollection<ModalModeItem> ModalModes
	{
		[CompilerGenerated]
		get
		{
			return hwpNDTuYZ7M;
		}
		[CompilerGenerated]
		set
		{
			hwpNDTuYZ7M = value;
		}
	}

	public ObservableCollection<WindStoryLoadResult> ResultsX
	{
		[CompilerGenerated]
		get
		{
			return UOZND3sayy7;
		}
		[CompilerGenerated]
		set
		{
			UOZND3sayy7 = value;
		}
	}

	public ObservableCollection<WindStoryLoadResult> ResultsY
	{
		[CompilerGenerated]
		get
		{
			return WR8NDZMxbCT;
		}
		[CompilerGenerated]
		set
		{
			WR8NDZMxbCT = value;
		}
	}

	public ObservableCollection<string> WindPatterns
	{
		[CompilerGenerated]
		get
		{
			return WnrNDPAGtJ8;
		}
		[CompilerGenerated]
		set
		{
			WnrNDPAGtJ8 = value;
		}
	}

	public ObservableCollection<string> EtabsGroups
	{
		[CompilerGenerated]
		get
		{
			return feqNDROAb5h;
		}
		[CompilerGenerated]
		set
		{
			feqNDROAb5h = value;
		}
	}

	public WindPressureZone[] WindZones => WindTerrainCalculator.WindZones;

	public WindTerrainCategory[] Terrains => WindTerrainCalculator.Terrains;

	public string[] GammaNOptions => new string[3] { "0.87 — CC1", "1.00 — CC2", "1.15 — CC3" };

	public string[] PsiTOptions => new string[2] { "1.0 — Gió chủ đạo", "0.9 — Gió thứ 2" };

	public string[] BetaOptions => new string[3] { "0.01 — Thép", "0.015 — Liên hợp thép-BT", "0.02 — BT và BTCT" };

	public List<WindProvince> QcvnProvinces => WindZoneDatabase.Provinces;

	public WindProvince SelectedProvince
	{
		get
		{
			return phlNJgw72kF;
		}
		set
		{
			phlNJgw72kF = value;
			Gd6NJXbcbgI("SelectedProvince");
			Gd6NJXbcbgI("QcvnLocations");
			if (value == null || value.Locations.Count <= 0)
			{
				SelectedLocation = null;
			}
			else
			{
				SelectedLocation = value.Locations[0];
			}
		}
	}

	public List<WindLocationInfo> QcvnLocations
	{
		get
		{
			WindProvince windProvince = phlNJgw72kF;
			object obj;
			if (windProvince != null)
			{
				obj = windProvince.Locations;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<WindLocationInfo>();
			goto IL_001b;
			IL_001b:
			return (List<WindLocationInfo>)obj;
		}
	}

	public WindLocationInfo SelectedLocation
	{
		get
		{
			return gUANJaUC8L5;
		}
		set
		{
			gUANJaUC8L5 = value;
			Gd6NJXbcbgI("SelectedLocation");
			if (value != null && value.V3s50 > 0)
			{
				V3s50 = value.V3s50;
				int ly1NJylBdpM = 1;
				switch (value.Zone)
				{
				case "IV":
					ly1NJylBdpM = 3;
					break;
				case "III":
					ly1NJylBdpM = 2;
					break;
				case "I":
					ly1NJylBdpM = 0;
					break;
				case "V":
					ly1NJylBdpM = 4;
					break;
				case "II":
					ly1NJylBdpM = 1;
					break;
				}
				Ly1NJylBdpM = ly1NJylBdpM;
				Gd6NJXbcbgI("SelectedWindZoneIndex");
			}
		}
	}

	public int SelectedWindZoneIndex
	{
		get
		{
			return Ly1NJylBdpM;
		}
		set
		{
			Ly1NJylBdpM = value;
			Gd6NJXbcbgI("SelectedWindZoneIndex");
		}
	}

	public int SelectedTerrainIndex
	{
		get
		{
			return PttNJS9NMOJ;
		}
		set
		{
			PttNJS9NMOJ = value;
			Gd6NJXbcbgI("SelectedTerrainIndex");
		}
	}

	public bool UseF16
	{
		get
		{
			return XxDNJW8bNLm;
		}
		set
		{
			XxDNJW8bNLm = value;
			Gd6NJXbcbgI("UseF16");
			Gd6NJXbcbgI("UseF4");
		}
	}

	public bool UseF4
	{
		get
		{
			return !XxDNJW8bNLm;
		}
		set
		{
			XxDNJW8bNLm = !value;
			Gd6NJXbcbgI("UseF16");
			Gd6NJXbcbgI("UseF4");
		}
	}

	public int SelectedGammaNIndex
	{
		get
		{
			return TKqNJ8LabMm;
		}
		set
		{
			TKqNJ8LabMm = value;
			Gd6NJXbcbgI("SelectedGammaNIndex");
		}
	}

	public int SelectedPsiTIndex
	{
		get
		{
			return mJSNJ5Q3UEo;
		}
		set
		{
			mJSNJ5Q3UEo = value;
			Gd6NJXbcbgI("SelectedPsiTIndex");
		}
	}

	public double W0
	{
		get
		{
			return bVWNJKLOpFj;
		}
		set
		{
			bVWNJKLOpFj = value;
			Gd6NJXbcbgI("W0");
		}
	}

	public double W3s10
	{
		get
		{
			return dUYNJE1A2hq;
		}
		set
		{
			dUYNJE1A2hq = value;
			Gd6NJXbcbgI("W3s10");
		}
	}

	public double CX
	{
		get
		{
			return epNNJ4UO5Bt;
		}
		set
		{
			epNNJ4UO5Bt = value;
			Gd6NJXbcbgI("CX");
		}
	}

	public double CY
	{
		get
		{
			return QiwNJoMn3YR;
		}
		set
		{
			QiwNJoMn3YR = value;
			Gd6NJXbcbgI("CY");
		}
	}

	public double GfX
	{
		get
		{
			return JL9NJkaTx9N;
		}
		set
		{
			JL9NJkaTx9N = value;
			Gd6NJXbcbgI("GfX");
		}
	}

	public double GfY
	{
		get
		{
			return BCSNJADWJtE;
		}
		set
		{
			BCSNJADWJtE = value;
			Gd6NJXbcbgI("GfY");
		}
	}

	public double GammaNValue => jDiNDDy0U5V[SelectedGammaNIndex];

	public double PsiTValue => jWCNDbMQTY8[SelectedPsiTIndex];

	public double T1XDisplay
	{
		get
		{
			return Vl0NJFZnRgr;
		}
		set
		{
			Vl0NJFZnRgr = value;
			Gd6NJXbcbgI("T1XDisplay");
		}
	}

	public double T1YDisplay
	{
		get
		{
			return owpNJYuYKQF;
		}
		set
		{
			owpNJYuYKQF = value;
			Gd6NJXbcbgI("T1YDisplay");
		}
	}

	public double BuildingH
	{
		get
		{
			return JCTNJd8VcfM;
		}
		set
		{
			JCTNJd8VcfM = value;
			Gd6NJXbcbgI("BuildingH");
		}
	}

	public double HeightParapet
	{
		get
		{
			return YnqNJuTonPu;
		}
		set
		{
			YnqNJuTonPu = value;
			Gd6NJXbcbgI("HeightParapet");
		}
	}

	public double V3s50
	{
		get
		{
			return o33NJ1l1G2i;
		}
		set
		{
			o33NJ1l1G2i = value;
			Gd6NJXbcbgI("V3s50");
		}
	}

	public double GroundToFoundation
	{
		get
		{
			return avONJOPGk7Q;
		}
		set
		{
			avONJOPGk7Q = value;
			Gd6NJXbcbgI("GroundToFoundation");
		}
	}

	public double GroundToZ0
	{
		get
		{
			return N96NJqK6I49;
		}
		set
		{
			N96NJqK6I49 = value;
			Gd6NJXbcbgI("GroundToZ0");
		}
	}

	public int SelectedBetaIndex
	{
		get
		{
			return jjnNJ7svreS;
		}
		set
		{
			jjnNJ7svreS = value;
			Gd6NJXbcbgI("SelectedBetaIndex");
		}
	}

	public WindTurbulenceParameters GfDetailX
	{
		get
		{
			return QOGNJzVPrYt;
		}
		set
		{
			QOGNJzVPrYt = value;
			Gd6NJXbcbgI("GfDetailX");
		}
	}

	public WindTurbulenceParameters GfDetailY
	{
		get
		{
			return PG1NDVgneUf;
		}
		set
		{
			PG1NDVgneUf = value;
			Gd6NJXbcbgI("GfDetailY");
		}
	}

	public AerodynamicCoefficientResult AeroDetailX
	{
		get
		{
			return dhpNDn8kBsA;
		}
		set
		{
			dhpNDn8kBsA = value;
			Gd6NJXbcbgI("AeroDetailX");
		}
	}

	public AerodynamicCoefficientResult AeroDetailY
	{
		get
		{
			return JYANDsqrxu8;
		}
		set
		{
			JYANDsqrxu8 = value;
			Gd6NJXbcbgI("AeroDetailY");
		}
	}

	public double TotalFkX
	{
		get
		{
			return lWMNDBV7nXM;
		}
		set
		{
			lWMNDBV7nXM = value;
			Gd6NJXbcbgI("TotalFkX");
		}
	}

	public double TotalFttX
	{
		get
		{
			return ccuNDGlegc9;
		}
		set
		{
			ccuNDGlegc9 = value;
			Gd6NJXbcbgI("TotalFttX");
		}
	}

	public double TotalFkY
	{
		get
		{
			return bF4NDhY78Mr;
		}
		set
		{
			bF4NDhY78Mr = value;
			Gd6NJXbcbgI("TotalFkY");
		}
	}

	public double TotalFttY
	{
		get
		{
			return J0YNDwFaJkm;
		}
		set
		{
			J0YNDwFaJkm = value;
			Gd6NJXbcbgI("TotalFttY");
		}
	}

	public string SelectedSoftware
	{
		get
		{
			return CfENDQytwle;
		}
		set
		{
			CfENDQytwle = value;
			Gd6NJXbcbgI("SelectedSoftware");
			Gd6NJXbcbgI("ActionTextX");
			Gd6NJXbcbgI("ActionTextY");
		}
	}

	public string ActionTextX
	{
		get
		{
			if (CfENDQytwle == null || !CfENDQytwle.Contains("Robot"))
			{
				if (CfENDQytwle == null || (!CfENDQytwle.Contains("FEM") && !CfENDQytwle.Contains("HT-Analysis")))
				{
					return "Copy Wx (7 cột)";
				}
				return "Gán FEM Wx";
			}
			return "Gán Tâm Wx";
		}
	}

	public string ActionTextY
	{
		get
		{
			if (CfENDQytwle == null || !CfENDQytwle.Contains("Robot"))
			{
				if (CfENDQytwle != null && (CfENDQytwle.Contains("FEM") || CfENDQytwle.Contains("HT-Analysis")))
				{
					return "Gán FEM Wy";
				}
				return "Copy Wy (7 cột)";
			}
			return "Gán Tâm Wy";
		}
	}

	public string[] SoftwareOptions => new string[3] { "ETABS", "Robot Structural Analysis", "Mô hình FEM (HT-Analysis)" };

	public string EtabsStatus
	{
		get
		{
			return KyvNJpscepB;
		}
		set
		{
			KyvNJpscepB = value;
			Gd6NJXbcbgI("EtabsStatus");
			Gd6NJXbcbgI("IsEtabsConnected");
		}
	}

	public string EtabsModelName
	{
		get
		{
			return dRfNJtqC7B6;
		}
		set
		{
			dRfNJtqC7B6 = value;
			Gd6NJXbcbgI("EtabsModelName");
		}
	}

	public bool IsEtabsConnected => EtabsStatus.Contains("Đã kết nối");

	public string SelectedWindPatternX
	{
		get
		{
			return SeQNDHHerrg;
		}
		set
		{
			SeQNDHHerrg = value;
			Gd6NJXbcbgI("SelectedWindPatternX");
		}
	}

	public string SelectedWindPatternY
	{
		get
		{
			return s1wNDUmjPHP;
		}
		set
		{
			s1wNDUmjPHP = value;
			Gd6NJXbcbgI("SelectedWindPatternY");
		}
	}

	public string ReductionFactorX
	{
		get
		{
			return gQMND6jZBHQ;
		}
		set
		{
			gQMND6jZBHQ = value;
			Gd6NJXbcbgI("ReductionFactorX");
		}
	}

	public string ReductionFactorY
	{
		get
		{
			return L2mNDrC6vhg;
		}
		set
		{
			L2mNDrC6vhg = value;
			Gd6NJXbcbgI("ReductionFactorY");
		}
	}

	public double ReductionFactorXValue => l1ENJjPaumu(ReductionFactorX);

	public double ReductionFactorYValue => l1ENJjPaumu(ReductionFactorY);

	public string BeamGroupXWindward
	{
		get
		{
			return zMJNDihS8Fw;
		}
		set
		{
			zMJNDihS8Fw = value;
			Gd6NJXbcbgI("BeamGroupXWindward");
		}
	}

	public string BeamGroupXLeeward
	{
		get
		{
			return QKgNDeWRWBt;
		}
		set
		{
			QKgNDeWRWBt = value;
			Gd6NJXbcbgI("BeamGroupXLeeward");
		}
	}

	public string BeamGroupYWindward
	{
		get
		{
			return pgvNDlr5Fav;
		}
		set
		{
			pgvNDlr5Fav = value;
			Gd6NJXbcbgI("BeamGroupYWindward");
		}
	}

	public string BeamGroupYLeeward
	{
		get
		{
			return ex2NDMgmbTQ;
		}
		set
		{
			ex2NDMgmbTQ = value;
			Gd6NJXbcbgI("BeamGroupYLeeward");
		}
	}

	public string PatternWxPlus
	{
		get
		{
			return wdPND9XayxA;
		}
		set
		{
			wdPND9XayxA = value;
			Gd6NJXbcbgI("PatternWxPlus");
		}
	}

	public string PatternWxMinus
	{
		get
		{
			return numNDxKYBR8;
		}
		set
		{
			numNDxKYBR8 = value;
			Gd6NJXbcbgI("PatternWxMinus");
		}
	}

	public string PatternWyPlus
	{
		get
		{
			return eS5NDmUv2Vq;
		}
		set
		{
			eS5NDmUv2Vq = value;
			Gd6NJXbcbgI("PatternWyPlus");
		}
	}

	public string PatternWyMinus
	{
		get
		{
			return L9ENDjisn8G;
		}
		set
		{
			L9ENDjisn8G = value;
			Gd6NJXbcbgI("PatternWyMinus");
		}
	}

	public ICommand ReadFromEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return bdpNDXa0x7a;
		}
	}

	public ICommand AddStoryCommand
	{
		[CompilerGenerated]
		get
		{
			return N9cND02naFM;
		}
	}

	public ICommand DeleteStoryCommand
	{
		[CompilerGenerated]
		get
		{
			return kUvND22KiuL;
		}
	}

	public ICommand ClearStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return yDqNDfWQFU7;
		}
	}

	public ICommand PasteStoriesFromClipboardCommand
	{
		[CompilerGenerated]
		get
		{
			return y4xNDIMxG65;
		}
	}

	public ICommand CopyStoryTemplateCommand
	{
		[CompilerGenerated]
		get
		{
			return KJUNDy2GshN;
		}
	}

	public ICommand RecalculateElevationCommand
	{
		[CompilerGenerated]
		get
		{
			return bX2NDSXcLIv;
		}
	}

	public ICommand CalculateCommand
	{
		[CompilerGenerated]
		get
		{
			return Uw8NDW83SiU;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return kCpND8ovP57;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return oFSND5ge0NP;
		}
	}

	public ICommand AssignToEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return GP2NDukKkfB;
		}
	}

	public ICommand CopyFkXCommand
	{
		[CompilerGenerated]
		get
		{
			return aOLND1syW7t;
		}
	}

	public ICommand CopyFkYCommand
	{
		[CompilerGenerated]
		get
		{
			return os6ND7gTSA6;
		}
	}

	public ICommand AssignBeamWindCommand
	{
		[CompilerGenerated]
		get
		{
			return BWrNDOxPXca;
		}
	}

	public ICommand ClearBeamWindCommand
	{
		[CompilerGenerated]
		get
		{
			return vBXNDqqUYob;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private IAnalysisConnector ngINJmDukhP()
	{
		if (CfENDQytwle == null || !CfENDQytwle.Contains("Robot"))
		{
			if (CfENDQytwle == null || (!CfENDQytwle.Contains("FEM") && !CfENDQytwle.Contains("HT-Analysis")))
			{
				return new EtabsAnalysisConnector();
			}
			return new HtFemAnalysisConnector();
		}
		return new RobotAnalysisConnector();
	}

	private double l1ENJjPaumu(string string_15)
	{
		if (!string.IsNullOrWhiteSpace(string_15))
		{
			if (double.TryParse(string_15.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			return 1.0;
		}
		return 1.0;
	}

	public WindLoadViewModel()
	{
		bdpNDXa0x7a = new WindLoadRelayCommand(jSZNJNEcD7L);
		N9cND02naFM = new WindLoadRelayCommand(WNPNJcTYPHw);
		kUvND22KiuL = new WindLoadRelayCommand(tDlNJTQcEyZ);
		yDqNDfWQFU7 = new WindLoadRelayCommand(vfKNJ31RcXn);
		y4xNDIMxG65 = new WindLoadRelayCommand(ih4NJZqqnVx);
		KJUNDy2GshN = new WindLoadRelayCommand(TsnNJJSQQGJ);
		bX2NDSXcLIv = new WindLoadRelayCommand(jPsNJDxJyfM);
		Uw8NDW83SiU = new WindLoadRelayCommand(SwMNJBUfS4V);
		kCpND8ovP57 = new WindLoadRelayCommand(qmWNJhQKJLH);
		oFSND5ge0NP = new WindLoadRelayCommand(qwgNJr7BkKO);
		GP2NDukKkfB = new WindLoadRelayCommand(zWyNJwqPs6v);
		aOLND1syW7t = new WindLoadRelayCommand((object object_1) =>
		{
			D2wNJG1cSno("X");
		});
		os6ND7gTSA6 = new WindLoadRelayCommand((object object_1) =>
		{
			D2wNJG1cSno("Y");
		});
		BWrNDOxPXca = new WindLoadRelayCommand(ClnNJQ3gd8y);
		vBXNDqqUYob = new WindLoadRelayCommand(UXANJ644PHe);
	}

	private void jSZNJNEcD7L(object object_1)
	{
		try
		{
			IAnalysisConnector iAnalysisConnector2 = ngINJmDukhP();
			EtabsModelName = iAnalysisConnector2.CrthhRp9b5u();
			EtabsStatus = "Đã kết nối — " + EtabsModelName;
			List<WindStoryItem> list = iAnalysisConnector2.TOyhhJZZlB8();
			Stories.Clear();
			RFsNDJDO19I = iAnalysisConnector2.IN5hhGSLrEm();
			foreach (WindStoryItem Cf3GxC5AETl in list)
			{
				var (num, num2) = iAnalysisConnector2.L25hhBy9eu3(Cf3GxC5AETl.StoryName);
				Cf3GxC5AETl.Bx = ((num <= 0.0) ? 0.0 : num);
				Cf3GxC5AETl.By = ((num2 <= 0.0) ? 0.0 : num2);
				(string, string, double, double) tuple2 = RFsNDJDO19I.FirstOrDefault(((string Story, string Diaphragm, double CenterX, double CenterY) d) => string.Equals(d.Story, Cf3GxC5AETl.StoryName, StringComparison.OrdinalIgnoreCase));
				if (!string.IsNullOrEmpty(tuple2.Item1))
				{
					Cf3GxC5AETl.CenterX = tuple2.Item3;
					Cf3GxC5AETl.CenterY = tuple2.Item4;
				}
				double num3 = Cf3GxC5AETl.Elevation - GroundToZ0;
				Cf3GxC5AETl.IsIncluded = num3 > 0.01;
				Stories.Add(Cf3GxC5AETl);
			}
			if (list.Count == 0)
			{
				MessageBox.Show("Đã kết nối phần mềm kết cấu thành công nhưng không tìm thấy danh sách tầng tự động.\n\nBạn có thể sử dụng các nút 'Thêm tầng' hoặc 'Dán Excel' để nhập thủ công bảng tầng.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			List<ModalModeItem> list2 = iAnalysisConnector2.ELrhhbZ2d4B();
			ModalModes.Clear();
			foreach (ModalModeItem item in list2)
			{
				ModalModes.Add(item);
			}
			List<(string, int)> list3 = iAnalysisConnector2.I1Rhhho3W6F();
			WindPatterns.Clear();
			foreach (var item2 in list3)
			{
				WindPatterns.Add(item2.Item1);
			}
			if (WindPatterns.Count > 0)
			{
				SelectedWindPatternX = WindPatterns.FirstOrDefault((string p) =>
				{
					if (p.Equals("Wx", StringComparison.OrdinalIgnoreCase) || p.Equals("W_X", StringComparison.OrdinalIgnoreCase) || p.Equals("WX", StringComparison.OrdinalIgnoreCase) || p.Equals("GioX", StringComparison.OrdinalIgnoreCase) || p.Equals("Gio_X", StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
					return p.ToLower().Contains("wind") && p.ToLower().Contains("x");
				}) ?? WindPatterns.FirstOrDefault();
				SelectedWindPatternY = WindPatterns.FirstOrDefault((string p) =>
				{
					if (p.Equals("Wy", StringComparison.OrdinalIgnoreCase) || p.Equals("W_Y", StringComparison.OrdinalIgnoreCase) || p.Equals("WY", StringComparison.OrdinalIgnoreCase) || p.Equals("GioY", StringComparison.OrdinalIgnoreCase) || p.Equals("Gio_Y", StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
					return p.ToLower().Contains("wind") && p.ToLower().Contains("y");
				}) ?? WindPatterns.Skip(1).FirstOrDefault() ?? WindPatterns.FirstOrDefault();
			}
			List<string> list4 = iAnalysisConnector2.MGFhwjNjj8e();
			EtabsGroups.Clear();
			foreach (string item3 in list4)
			{
				EtabsGroups.Add(item3);
			}
			if (WindPatterns.Count > 0)
			{
				PatternWxPlus = WindPatterns.FirstOrDefault((string p) => p.Equals("Wx+", StringComparison.OrdinalIgnoreCase) || p.Equals("W+x", StringComparison.OrdinalIgnoreCase) || p.Equals("Wx", StringComparison.OrdinalIgnoreCase)) ?? WindPatterns.FirstOrDefault();
				PatternWxMinus = WindPatterns.FirstOrDefault((string p) => p.Equals("Wx-", StringComparison.OrdinalIgnoreCase) || p.Equals("W-x", StringComparison.OrdinalIgnoreCase)) ?? WindPatterns.Skip(1).FirstOrDefault() ?? WindPatterns.FirstOrDefault();
				PatternWyPlus = WindPatterns.FirstOrDefault((string p) => p.Equals("Wy+", StringComparison.OrdinalIgnoreCase) || p.Equals("W+y", StringComparison.OrdinalIgnoreCase) || p.Equals("Wy", StringComparison.OrdinalIgnoreCase)) ?? WindPatterns.Skip(2).FirstOrDefault() ?? WindPatterns.FirstOrDefault();
				PatternWyMinus = WindPatterns.FirstOrDefault((string p) => p.Equals("Wy-", StringComparison.OrdinalIgnoreCase) || p.Equals("W-y", StringComparison.OrdinalIgnoreCase)) ?? WindPatterns.Skip(3).FirstOrDefault() ?? WindPatterns.FirstOrDefault();
			}
			iAnalysisConnector2.Close();
		}
		catch (Exception ex)
		{
			EtabsStatus = "Lỗi kết nối";
			MessageBox.Show("Không thể đọc dữ liệu từ phần mềm kết cấu:\n" + ex.Message, "Lỗi kết nối", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void WNPNJcTYPHw(object object_1)
	{
		try
		{
			int value = Stories.Count + 1;
			string storyName = $"Story{value}";
			double num = 0.0;
			double num2 = 3.3;
			double bx = 0.0;
			double num3 = 0.0;
			if (Stories.Count > 0)
			{
				WindStoryItem windStoryItem2 = Stories[Stories.Count - 1];
				num = windStoryItem2.Elevation;
				num2 = ((!(windStoryItem2.StoryHeight <= 0.0)) ? windStoryItem2.StoryHeight : 3.3);
				bx = windStoryItem2.Bx;
				num3 = windStoryItem2.By;
				if (!string.IsNullOrEmpty(windStoryItem2.StoryName))
				{
					int result2;
					if (windStoryItem2.StoryName.StartsWith("Story", StringComparison.OrdinalIgnoreCase))
					{
						if (int.TryParse(windStoryItem2.StoryName.Substring(5), out var result))
						{
							storyName = $"Story{result + 1}";
						}
					}
					else if ((windStoryItem2.StoryName.StartsWith("Tầng ", StringComparison.OrdinalIgnoreCase) || windStoryItem2.StoryName.StartsWith("Tang ", StringComparison.OrdinalIgnoreCase)) && int.TryParse(windStoryItem2.StoryName.Substring(5), out result2))
					{
						storyName = $"Tầng {result2 + 1}";
					}
				}
			}
			WindStoryItem windStoryItem3 = new WindStoryItem
			{
				StoryName = storyName,
				Elevation = Math.Round(num + num2, 3),
				StoryHeight = Math.Round(num2, 3),
				Bx = bx,
				By = num3,
				CenterX = 0.0,
				CenterY = 0.0,
				IsIncluded = true
			};
			Stories.Add(windStoryItem3);
			SelectedStory = windStoryItem3;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi thêm tầng: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void tDlNJTQcEyZ(object object_1)
	{
		try
		{
			if (Stories.Count == 0)
			{
				return;
			}
			if (object_1 is IList { Count: >0 } list)
			{
				foreach (WindStoryItem item in list.Cast<WindStoryItem>().ToList())
				{
					Stories.Remove(item);
				}
				SelectedStory = Stories.LastOrDefault();
			}
			else if (SelectedStory != null && Stories.Contains(SelectedStory))
			{
				Stories.Remove(SelectedStory);
				SelectedStory = Stories.LastOrDefault();
			}
			else
			{
				Stories.RemoveAt(Stories.Count - 1);
				SelectedStory = Stories.LastOrDefault();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi xóa tầng: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void vfKNJ31RcXn(object object_1)
	{
		if (Stories.Count != 0 && MessageBox.Show("Bạn có chắc chắn muốn xóa toàn bộ danh sách tầng không?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Stories.Clear();
			SelectedStory = null;
		}
	}

	private void ih4NJZqqnVx(object object_1)
	{
		try
		{
			if (!Clipboard.ContainsText())
			{
				MessageBox.Show("Clipboard không chứa văn bản. Vui lòng copy bảng từ Excel trước.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			string text = Clipboard.GetText();
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			string[] array = text.Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 0)
			{
				return;
			}
			List<WindStoryItem> list = new List<WindStoryItem>();
			double num = 0.0;
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i].Trim();
				if (string.IsNullOrEmpty(text2))
				{
					continue;
				}
				char separator = '\t';
				if (!text2.Contains('\t'))
				{
					if (text2.Contains(';'))
					{
						separator = ';';
					}
					else if (text2.Contains(','))
					{
						separator = ',';
					}
				}
				string[] array2 = (from p in text2.Split(separator)
					select p.Trim()).ToArray();
				if (array2.Length == 0 || (i == 0 && uDVNJPv7VCf(array2)))
				{
					continue;
				}
				string text3 = ((array2.Length == 0) ? $"Story{list.Count + 1}" : array2[0]);
				if (string.IsNullOrWhiteSpace(text3))
				{
					text3 = $"Story{list.Count + 1}";
				}
				double num2 = 0.0;
				double num3 = 0.0;
				double bx = 0.0;
				double num4 = 0.0;
				double centerX = 0.0;
				double centerY = 0.0;
				if (array2.Length < 7)
				{
					if (array2.Length != 6)
					{
						if (array2.Length != 5)
						{
							if (array2.Length != 4)
							{
								if (array2.Length != 3)
								{
									if (array2.Length == 2)
									{
										num3 = Q5ZNJROOYOe(array2[1]);
									}
								}
								else
								{
									num2 = Q5ZNJROOYOe(array2[1]);
									num3 = Q5ZNJROOYOe(array2[2]);
								}
							}
							else
							{
								num3 = Q5ZNJROOYOe(array2[1]);
								bx = Q5ZNJROOYOe(array2[2]);
								num4 = Q5ZNJROOYOe(array2[3]);
							}
						}
						else
						{
							num2 = Q5ZNJROOYOe(array2[1]);
							num3 = Q5ZNJROOYOe(array2[2]);
							bx = Q5ZNJROOYOe(array2[3]);
							num4 = Q5ZNJROOYOe(array2[4]);
						}
					}
					else
					{
						num2 = Q5ZNJROOYOe(array2[1]);
						num3 = Q5ZNJROOYOe(array2[2]);
						bx = Q5ZNJROOYOe(array2[3]);
						num4 = Q5ZNJROOYOe(array2[4]);
						centerX = Q5ZNJROOYOe(array2[5]);
					}
				}
				else
				{
					num2 = Q5ZNJROOYOe(array2[1]);
					num3 = Q5ZNJROOYOe(array2[2]);
					bx = Q5ZNJROOYOe(array2[3]);
					num4 = Q5ZNJROOYOe(array2[4]);
					centerX = Q5ZNJROOYOe(array2[5]);
					centerY = Q5ZNJROOYOe(array2[6]);
				}
				if (Math.Abs(num2) >= 0.0001 || !(num3 > 0.0))
				{
					num = num2;
				}
				else
				{
					num += num3;
					num2 = num;
				}
				list.Add(new WindStoryItem
				{
					StoryName = text3,
					Elevation = Math.Round(num2, 3),
					StoryHeight = Math.Round(num3, 3),
					Bx = bx,
					By = num4,
					CenterX = centerX,
					CenterY = centerY,
					IsIncluded = true
				});
			}
			if (list.Count != 0)
			{
				if (Stories.Count > 0)
				{
					MessageBoxResult messageBoxResult = MessageBox.Show($"Đã tìm thấy {list.Count} tầng trong Clipboard.\n" + "Bạn có muốn XÓA BẢNG CŨ và thay thế bằng dữ liệu mới không?\n\n- Chọn 'Yes' để thay thế toàn bộ bảng.\n- Chọn 'No' để dán nối tiếp vào cuối bảng.\n- Chọn 'Cancel' để hủy bỏ.", "Xác nhận dán", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
					if (messageBoxResult == MessageBoxResult.Cancel)
					{
						return;
					}
					if (messageBoxResult == MessageBoxResult.Yes)
					{
						Stories.Clear();
					}
				}
				foreach (WindStoryItem item in list)
				{
					Stories.Add(item);
				}
				MessageBox.Show($"Đã nạp thành công {list.Count} tầng từ Clipboard!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show("Không nhận diện được dòng dữ liệu hợp lệ nào từ Clipboard.", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi dán dữ liệu: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private static bool uDVNJPv7VCf(object object_1)
	{
		if (object_1 == null || ((Array)object_1).Length == 0)
		{
			return false;
		}
		string text = ((string)((object[])object_1)[0]).ToLowerInvariant();
		if (!text.Contains("tầng") && !text.Contains("tang") && !text.Contains("story") && !text.Contains("name") && !text.Contains("ten"))
		{
			if (((Array)object_1).Length > 1)
			{
				string text2 = ((string)((object[])object_1)[1]).ToLowerInvariant();
				if (text2.Contains("z") || text2.Contains("h") || text2.Contains("cao độ") || text2.Contains("elev"))
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private static double Q5ZNJROOYOe(string string_15)
	{
		if (!string.IsNullOrWhiteSpace(string_15))
		{
			string_15 = string_15.Trim().Replace("m", "").Replace("M", "")
				.Trim();
			if (double.TryParse(string_15.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			if (double.TryParse(string_15, out result))
			{
				return result;
			}
			return 0.0;
		}
		return 0.0;
	}

	private void TsnNJJSQQGJ(object object_1)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Tầng\tz (m)\th (m)\tBx (m)\tBy (m)\tX (m)\tY (m)");
			stringBuilder.AppendLine("Story1\t3.60\t3.60\t15.00\t20.00\t7.50\t10.00");
			stringBuilder.AppendLine("Story2\t6.90\t3.30\t15.00\t20.00\t7.50\t10.00");
			stringBuilder.AppendLine("Story3\t10.20\t3.30\t15.00\t20.00\t7.50\t10.00");
			stringBuilder.AppendLine("Story4\t13.50\t3.30\t15.00\t20.00\t7.50\t10.00");
			Clipboard.SetText(stringBuilder.ToString());
			MessageBox.Show("Đã copy mẫu bảng tầng (7 cột) vào Clipboard!\n\nBạn có thể mở Excel nhấn Ctrl+V để dán ra, chỉnh sửa số liệu rồi copy dán ngược lại tool bằng nút 'Dán Excel'.", "Đã copy mẫu", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi copy mẫu: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void jPsNJDxJyfM(object object_1)
	{
		try
		{
			if (Stories.Count != 0)
			{
				double num = 0.0;
				for (int i = 0; i < Stories.Count; i++)
				{
					double storyHeight = Stories[i].StoryHeight;
					num += storyHeight;
					Stories[i].Elevation = Math.Round(num, 3);
				}
				MessageBox.Show("Đã tính lại cao độ z tích lũy cho toàn bộ các tầng dựa trên chiều cao h!", "Hoàn thành", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi tính lại cao độ: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private double dTbNJbIVOed()
	{
		ModalModeItem modalModeItem2 = ModalModes.FirstOrDefault((ModalModeItem m) => m.IsSelectedX);
		if (modalModeItem2 != null)
		{
			return modalModeItem2.Period;
		}
		if (T1XDisplay > 0.0)
		{
			return T1XDisplay;
		}
		return 0.5;
	}

	private double z81NJvyqmGH()
	{
		ModalModeItem modalModeItem2 = ModalModes.FirstOrDefault((ModalModeItem m) => m.IsSelectedY);
		if (modalModeItem2 == null)
		{
			if (T1YDisplay <= 0.0)
			{
				return 0.5;
			}
			return T1YDisplay;
		}
		return modalModeItem2.Period;
	}

	private void SwMNJBUfS4V(object object_1)
	{
		try
		{
			if (Stories.Count == 0)
			{
				MessageBox.Show("Chưa có dữ liệu tầng. Vui lòng đọc từ ETABS hoặc nhập thủ công.", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else if (!Stories.Any((WindStoryItem s) => !(s.Bx > 0.0) || s.By <= 0.0))
			{
				WindPressureZone eRSxH9NPZ4RrclHMwmk10 = WindZones[SelectedWindZoneIndex];
				WindTerrainCategory o7EEo1NPBFkXo1Q96UWE_ = Terrains[SelectedTerrainIndex];
				double double_ = jDiNDDy0U5V[SelectedGammaNIndex];
				double double_2 = jWCNDbMQTY8[SelectedPsiTIndex];
				double num = dTbNJbIVOed();
				double num2 = z81NJvyqmGH();
				double double_3 = reiNDvdLefH[SelectedBetaIndex];
				double heightParapet = HeightParapet;
				double v3s = V3s50;
				T1XDisplay = num;
				T1YDisplay = num2;
				W0 = eRSxH9NPZ4RrclHMwmk10.W0;
				W3s10 = NY3NJI0m4fT.MTJNZd9Aaim(eRSxH9NPZ4RrclHMwmk10.W0);
				List<WindStoryItem> list = Stories.Where((WindStoryItem s) => s.IsIncluded).ToList();
				if (list.Count != 0)
				{
					double kYdGxeErWQZ = GroundToZ0;
					List<WindStoryItem> list2 = list.Select((WindStoryItem s) => new WindStoryItem
					{
						StoryName = s.StoryName,
						Elevation = Math.Round(s.Elevation - kYdGxeErWQZ, 3),
						StoryHeight = s.StoryHeight,
						Bx = s.Bx,
						By = s.By,
						IsIncluded = true
					}).ToList();
					double buildingH = ((list2.Count <= 0) ? 0.0 : list2[list2.Count - 1].Elevation);
					BuildingH = buildingH;
					(WindDirectionResult, WindDirectionResult, WindTurbulenceParameters, WindTurbulenceParameters, AerodynamicCoefficientResult, AerodynamicCoefficientResult) tuple = NY3NJI0m4fT.qsfNPCuZURj(eRSxH9NPZ4RrclHMwmk10, o7EEo1NPBFkXo1Q96UWE_, list2, UseF16, bool_1: false, num, num2, double_, double_2, v3s, double_3, heightParapet);
					WindDirectionResult item = tuple.Item1;
					WindDirectionResult item2 = tuple.Item2;
					WindTurbulenceParameters item3 = tuple.Item3;
					WindTurbulenceParameters item4 = tuple.Item4;
					AerodynamicCoefficientResult item5 = tuple.Item5;
					AerodynamicCoefficientResult item6 = tuple.Item6;
					CX = item.C;
					CY = item2.C;
					GfX = item.Gf;
					GfY = item2.Gf;
					GfDetailX = item3;
					GfDetailY = item4;
					AeroDetailX = item5;
					AeroDetailY = item6;
					ResultsX.Clear();
					foreach (WindStoryLoadResult item7 in item.FloorResults.OrderByDescending((WindStoryLoadResult f) => f.Z))
					{
						ResultsX.Add(item7);
					}
					TotalFkX = item.TotalFk;
					TotalFttX = item.TotalFtt;
					ResultsY.Clear();
					foreach (WindStoryLoadResult item8 in item2.FloorResults.OrderByDescending((WindStoryLoadResult f) => f.Z))
					{
						ResultsY.Add(item8);
					}
					TotalFkY = item2.TotalFk;
					TotalFttY = item2.TotalFtt;
					try
					{
						string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT_Structural", "Configs");
						if (!Directory.Exists(text))
						{
							Directory.CreateDirectory(text);
						}
						WindLoadHtmlReportWriter.JxQNPNb3Q3d(text, this);
						return;
					}
					catch
					{
						return;
					}
				}
				MessageBox.Show("Không có tầng nào được đánh dấu tính gió (✓).\nVui lòng tick chọn các tầng cần tính.", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else
			{
				MessageBox.Show("Một số tầng chưa có kích thước đón gió (Bx hoặc By = 0).\nVui lòng nhập giá trị cho tất cả các tầng.", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi tính toán:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void D2wNJG1cSno(string string_15)
	{
		try
		{
			ObservableCollection<WindStoryLoadResult> observableCollection = ((!(string_15 == "X")) ? ResultsY : ResultsX);
			if (observableCollection == null || observableCollection.Count == 0)
			{
				MessageBox.Show("Chưa có kết quả phương " + string_15 + ".\nVui lòng nhấn 'Tính Toán' trước.", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			if (SelectedSoftware == null || (!SelectedSoftware.Contains("Robot") && !SelectedSoftware.Contains("FEM") && !SelectedSoftware.Contains("HT-Analysis")))
			{
				List<WindStoryLoadResult> list = observableCollection.OrderByDescending((WindStoryLoadResult r) => r.Z).ToList();
				StringBuilder stringBuilder = new StringBuilder();
				double zoNGxMDen3p = ((string_15 == "X") ? ReductionFactorXValue : ReductionFactorYValue);
				foreach (WindStoryLoadResult EYbGxjihcSt in list)
				{
					(string, string, double, double) tuple = RFsNDJDO19I.FirstOrDefault(((string Story, string Diaphragm, double CenterX, double CenterY) d) => string.Equals(d.Story, EYbGxjihcSt.StoryName, StringComparison.OrdinalIgnoreCase));
					string text = ((!string.IsNullOrEmpty(tuple.Item1) && !string.IsNullOrEmpty(tuple.Item2)) ? tuple.Item2 : "D1");
					double num = ((!string.IsNullOrEmpty(tuple.Item1)) ? tuple.Item3 : 0.0);
					double num2 = (string.IsNullOrEmpty(tuple.Item1) ? 0.0 : tuple.Item4);
					double num3 = ((!(string_15 == "X")) ? 0.0 : (EYbGxjihcSt.Fk * zoNGxMDen3p));
					double num4 = ((!(string_15 == "Y")) ? 0.0 : (EYbGxjihcSt.Fk * zoNGxMDen3p));
					stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0}\t{1}\t{2:F2}\t{3:F2}\t0\t{4:F3}\t{5:F3}", EYbGxjihcSt.StoryName, text, num3, num4, num, num2));
				}
				Clipboard.SetText(stringBuilder.ToString().TrimEnd('\r', '\n'));
				double value = list.Sum((WindStoryLoadResult r) => r.Fk * zoNGxMDen3p);
				string text2 = "";
				int num5 = Math.Min(list.Count, 4);
				for (int num6 = 0; num6 < num5; num6++)
				{
					double value2 = list[num6].Fk * zoNGxMDen3p;
					text2 += $"  {list[num6].StoryName}: {value2:F2} kN\n";
				}
				if (list.Count > 4)
				{
					text2 += $"  ... ({list.Count - 4} tầng nữa)\n";
				}
				MessageBox.Show($"Đã copy bảng tải gió 7 cột phương {string_15} ({list.Count} tầng, Top-to-Bottom) vào Clipboard!\n(Hệ số giảm tải: {zoNGxMDen3p:F2} | Tổng Fk = {value:F2} kN)\n\n" + text2 + "\nHướng dẫn dán vào ETABS:\n1. Vào ETABS > Define > Load Patterns > Chọn pattern gió > Modify Lateral Load...\n2. Click vào ô đầu tiên (ô Story của dòng trên cùng)\n3. Nhấn Ctrl+V để dán toàn bộ bảng 7 cột.", "Copy thành công ✓", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			string text3 = ((!(string_15 == "X")) ? PatternWyPlus : PatternWxPlus);
			if (string.IsNullOrEmpty(text3))
			{
				text3 = ((!(string_15 == "X")) ? "W_Y" : "W_X");
			}
			IAnalysisConnector iAnalysisConnector2 = ngINJmDukhP();
			List<(string, string, double, double, double, double)> list2 = new List<(string, string, double, double, double, double)>();
			foreach (WindStoryLoadResult mAMGxxRIgdu in observableCollection)
			{
				(string, string, double, double) tuple2 = RFsNDJDO19I.FirstOrDefault(((string Story, string Diaphragm, double CenterX, double CenterY) d) => string.Equals(d.Story, mAMGxxRIgdu.StoryName, StringComparison.OrdinalIgnoreCase));
				string item = ((string.IsNullOrEmpty(tuple2.Item1) || string.IsNullOrEmpty(tuple2.Item2)) ? "D1" : tuple2.Item2);
				double item2 = ((!string.IsNullOrEmpty(tuple2.Item1)) ? tuple2.Item3 : 0.0);
				double item3 = ((!string.IsNullOrEmpty(tuple2.Item1)) ? tuple2.Item4 : 0.0);
				double item4 = ((!(string_15 == "X")) ? 0.0 : (mAMGxxRIgdu.Fk * ReductionFactorXValue));
				double item5 = ((!(string_15 == "Y")) ? 0.0 : (mAMGxxRIgdu.Fk * ReductionFactorYValue));
				list2.Add((mAMGxxRIgdu.StoryName, item, item4, item5, item2, item3));
			}
			if (list2.Count <= 0)
			{
				MessageBox.Show("Không tìm thấy tâm tầng hợp lệ nào để gán.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else
			{
				var (flag, text4) = iAnalysisConnector2.IeXhwN2sgqc(text3, list2);
				if (!flag)
				{
					MessageBox.Show("Lỗi gán tải:\n" + text4, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				}
				else
				{
					MessageBox.Show("Cập nhật tải gió phương " + string_15 + " vào mô hình thành công!\n\n" + text4, "Hoàn thành", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
			}
			iAnalysisConnector2.Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi copy: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void qmWNJhQKJLH(object object_1)
	{
		try
		{
			if (ResultsX.Count != 0 || ResultsY.Count != 0)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "Excel Workbook (*.xlsx)|*.xlsx|Excel 97-2003 Workbook (*.xls)|*.xls",
					FileName = $"HT_TinhGio_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
					Title = "Lưu Thuyết minh tính toán tải gió TCVN 2737:2023"
				};
				if (saveFileDialog.ShowDialog() == true)
				{
					WindLoadExcelExporter.Export(saveFileDialog.FileName, this);
					MessageBox.Show("Đã xuất file Excel thành công!", "Hoàn thành", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
			}
			else
			{
				MessageBox.Show("Chưa có kết quả tính toán.\nVui lòng nhấn 'Tính Toán' trước khi chép ra Excel.", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void zWyNJwqPs6v(object object_1)
	{
		try
		{
			if (ResultsX.Count == 0 && ResultsY.Count == 0)
			{
				MessageBox.Show("Chưa có kết quả tính toán.\nVui lòng nhấn 'Tính Toán' trước.", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			bool flag = !string.IsNullOrWhiteSpace(SelectedWindPatternX) && ResultsX.Count > 0;
			bool flag2 = !string.IsNullOrWhiteSpace(SelectedWindPatternY) && ResultsY.Count > 0;
			if (flag || flag2)
			{
				IAnalysisConnector iAnalysisConnector2 = ngINJmDukhP();
				if (!iAnalysisConnector2.VtLhhQ1sZwT())
				{
					MessageBox.Show("Không thể chuyển đơn vị ETABS về kN.m.\nVui lòng chuyển thủ công trong ETABS trước khi gán tải.", "Lỗi đơn vị", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					iAnalysisConnector2.Close();
					return;
				}
				if (RFsNDJDO19I == null || RFsNDJDO19I.Count == 0)
				{
					RFsNDJDO19I = iAnalysisConnector2.IN5hhGSLrEm();
				}
				List<(string, string, double, double, double, double)> list = new List<(string, string, double, double, double, double)>();
				if (flag)
				{
					foreach (WindStoryLoadResult QitGxclNTw7 in ResultsX)
					{
						(string, string, double, double) tuple = RFsNDJDO19I.FirstOrDefault(((string Story, string Diaphragm, double CenterX, double CenterY) d) => string.Equals(d.Story, QitGxclNTw7.StoryName, StringComparison.OrdinalIgnoreCase));
						string item = ((!string.IsNullOrEmpty(tuple.Item1) && !string.IsNullOrEmpty(tuple.Item2)) ? tuple.Item2 : "D1");
						double item2 = ((!string.IsNullOrEmpty(tuple.Item1)) ? tuple.Item3 : 0.0);
						double item3 = ((!string.IsNullOrEmpty(tuple.Item1)) ? tuple.Item4 : 0.0);
						list.Add((QitGxclNTw7.StoryName, item, QitGxclNTw7.Fk * ReductionFactorXValue, 0.0, item2, item3));
					}
				}
				List<(string, string, double, double, double, double)> list2 = new List<(string, string, double, double, double, double)>();
				if (flag2)
				{
					foreach (WindStoryLoadResult dGKGx3bgqqJ in ResultsY)
					{
						(string, string, double, double) tuple2 = RFsNDJDO19I.FirstOrDefault(((string Story, string Diaphragm, double CenterX, double CenterY) d) => string.Equals(d.Story, dGKGx3bgqqJ.StoryName, StringComparison.OrdinalIgnoreCase));
						string item4 = ((string.IsNullOrEmpty(tuple2.Item1) || string.IsNullOrEmpty(tuple2.Item2)) ? "D1" : tuple2.Item2);
						double item5 = (string.IsNullOrEmpty(tuple2.Item1) ? 0.0 : tuple2.Item3);
						double item6 = ((!string.IsNullOrEmpty(tuple2.Item1)) ? tuple2.Item4 : 0.0);
						list2.Add((dGKGx3bgqqJ.StoryName, item4, 0.0, dGKGx3bgqqJ.Fk * ReductionFactorYValue, item5, item6));
					}
				}
				var (flag3, text) = iAnalysisConnector2.omQhwcMivli(flag ? SelectedWindPatternX : null, list, flag2 ? SelectedWindPatternY : null, list2);
				iAnalysisConnector2.Close();
				if (flag3)
				{
					MessageBox.Show(text, "Hoàn thành", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				else
				{
					MessageBox.Show("Không gán được tải gió vào mô hình.\n\n" + text, "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
			}
			else
			{
				MessageBox.Show("Chưa chọn Load Pattern cho phương X hoặc Y, hoặc chưa có kết quả tính toán.", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi gán tải gió vào ETABS:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void ClnNJQ3gd8y(object object_1)
	{
		try
		{
			if (ResultsX.Count != 0 || ResultsY.Count != 0)
			{
				if (string.IsNullOrEmpty(BeamGroupXWindward) && string.IsNullOrEmpty(BeamGroupXLeeward) && string.IsNullOrEmpty(BeamGroupYWindward) && string.IsNullOrEmpty(BeamGroupYLeeward))
				{
					MessageBox.Show("Chưa chọn Group dầm biên nào.\nVui lòng tạo Group trong ETABS, rồi Đọc ETABS lại để chọn.", "Thiếu Group", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					return;
				}
				IAnalysisConnector iAnalysisConnector2 = ngINJmDukhP();
				List<string> list = new List<string>();
				int num = 0;
				if (ResultsX.Count > 0)
				{
					if (!string.IsNullOrEmpty(PatternWxPlus))
					{
						if (!string.IsNullOrEmpty(BeamGroupXWindward))
						{
							Dictionary<string, double> dictionary_ = OG8NJfDZSHF(ResultsX, (WindStoryLoadResult r) => r.WBeamWindward, 1.0, ReductionFactorXValue);
							(int, int, List<string>) tuple = iAnalysisConnector2.coAhwTvbZDu(BeamGroupXWindward, PatternWxPlus, 4, dictionary_);
							int item = tuple.Item1;
							int item2 = tuple.Item2;
							List<string> item3 = tuple.Item3;
							num += item;
							list.Add($"+X Don gio [{PatternWxPlus}]: {item}/{item2} dam");
							if (item3.Count > 0)
							{
								list.AddRange(item3);
							}
						}
						if (!string.IsNullOrEmpty(BeamGroupXLeeward))
						{
							Dictionary<string, double> dictionary_2 = OG8NJfDZSHF(ResultsX, (WindStoryLoadResult r) => r.WBeamLeeward, 1.0, ReductionFactorXValue);
							(int, int, List<string>) tuple2 = iAnalysisConnector2.coAhwTvbZDu(BeamGroupXLeeward, PatternWxPlus, 4, dictionary_2);
							int item4 = tuple2.Item1;
							int item5 = tuple2.Item2;
							List<string> item6 = tuple2.Item3;
							num += item4;
							list.Add($"+X Hut gio [{PatternWxPlus}]: {item4}/{item5} dam");
							if (item6.Count > 0)
							{
								list.AddRange(item6);
							}
						}
					}
					if (!string.IsNullOrEmpty(PatternWxMinus))
					{
						if (!string.IsNullOrEmpty(BeamGroupXLeeward))
						{
							Dictionary<string, double> dictionary_3 = OG8NJfDZSHF(ResultsX, (WindStoryLoadResult r) => r.WBeamWindward, -1.0, ReductionFactorXValue);
							(int, int, List<string>) tuple3 = iAnalysisConnector2.coAhwTvbZDu(BeamGroupXLeeward, PatternWxMinus, 4, dictionary_3);
							int item7 = tuple3.Item1;
							int item8 = tuple3.Item2;
							List<string> item9 = tuple3.Item3;
							num += item7;
							list.Add($"-X Don gio [{PatternWxMinus}]: {item7}/{item8} dam");
							if (item9.Count > 0)
							{
								list.AddRange(item9);
							}
						}
						if (!string.IsNullOrEmpty(BeamGroupXWindward))
						{
							Dictionary<string, double> dictionary_4 = OG8NJfDZSHF(ResultsX, (WindStoryLoadResult r) => r.WBeamLeeward, -1.0, ReductionFactorXValue);
							(int, int, List<string>) tuple4 = iAnalysisConnector2.coAhwTvbZDu(BeamGroupXWindward, PatternWxMinus, 4, dictionary_4);
							int item10 = tuple4.Item1;
							int item11 = tuple4.Item2;
							List<string> item12 = tuple4.Item3;
							num += item10;
							list.Add($"-X Hut gio [{PatternWxMinus}]: {item10}/{item11} dam");
							if (item12.Count > 0)
							{
								list.AddRange(item12);
							}
						}
					}
				}
				if (ResultsY.Count > 0)
				{
					if (!string.IsNullOrEmpty(PatternWyPlus))
					{
						if (!string.IsNullOrEmpty(BeamGroupYWindward))
						{
							Dictionary<string, double> dictionary_5 = OG8NJfDZSHF(ResultsY, (WindStoryLoadResult r) => r.WBeamWindward, 1.0, ReductionFactorYValue);
							(int, int, List<string>) tuple5 = iAnalysisConnector2.coAhwTvbZDu(BeamGroupYWindward, PatternWyPlus, 5, dictionary_5);
							int item13 = tuple5.Item1;
							int item14 = tuple5.Item2;
							List<string> item15 = tuple5.Item3;
							num += item13;
							list.Add($"+Y Don gio [{PatternWyPlus}]: {item13}/{item14} dam");
							if (item15.Count > 0)
							{
								list.AddRange(item15);
							}
						}
						if (!string.IsNullOrEmpty(BeamGroupYLeeward))
						{
							Dictionary<string, double> dictionary_6 = OG8NJfDZSHF(ResultsY, (WindStoryLoadResult r) => r.WBeamLeeward, 1.0, ReductionFactorYValue);
							(int, int, List<string>) tuple6 = iAnalysisConnector2.coAhwTvbZDu(BeamGroupYLeeward, PatternWyPlus, 5, dictionary_6);
							int item16 = tuple6.Item1;
							int item17 = tuple6.Item2;
							List<string> item18 = tuple6.Item3;
							num += item16;
							list.Add($"+Y Hut gio [{PatternWyPlus}]: {item16}/{item17} dam");
							if (item18.Count > 0)
							{
								list.AddRange(item18);
							}
						}
					}
					if (!string.IsNullOrEmpty(PatternWyMinus))
					{
						if (!string.IsNullOrEmpty(BeamGroupYLeeward))
						{
							Dictionary<string, double> dictionary_7 = OG8NJfDZSHF(ResultsY, (WindStoryLoadResult r) => r.WBeamWindward, -1.0, ReductionFactorYValue);
							(int, int, List<string>) tuple7 = iAnalysisConnector2.coAhwTvbZDu(BeamGroupYLeeward, PatternWyMinus, 5, dictionary_7);
							int item19 = tuple7.Item1;
							int item20 = tuple7.Item2;
							List<string> item21 = tuple7.Item3;
							num += item19;
							list.Add($"-Y Don gio [{PatternWyMinus}]: {item19}/{item20} dam");
							if (item21.Count > 0)
							{
								list.AddRange(item21);
							}
						}
						if (!string.IsNullOrEmpty(BeamGroupYWindward))
						{
							Dictionary<string, double> dictionary_8 = OG8NJfDZSHF(ResultsY, (WindStoryLoadResult r) => r.WBeamLeeward, -1.0, ReductionFactorYValue);
							(int, int, List<string>) tuple8 = iAnalysisConnector2.coAhwTvbZDu(BeamGroupYWindward, PatternWyMinus, 5, dictionary_8);
							int item22 = tuple8.Item1;
							int item23 = tuple8.Item2;
							List<string> item24 = tuple8.Item3;
							num += item22;
							list.Add($"-Y Hut gio [{PatternWyMinus}]: {item22}/{item23} dam");
							if (item24.Count > 0)
							{
								list.AddRange(item24);
							}
						}
					}
				}
				iAnalysisConnector2.Close();
				string text = string.Join("\n", list);
				if (num <= 0)
				{
					MessageBox.Show("Không gán được tải dầm biên nào.\n\n" + text + "\n\nKiểm tra: Group có dầm? Load Pattern tồn tại? Story khớp?", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				else
				{
					MessageBox.Show("Gán tải dầm biên thành công!\n\n" + text, "Hoàn thành", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
			}
			else
			{
				MessageBox.Show("Chưa có kết quả tính toán.\nVui lòng nhấn 'Tính Toán' trước.", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi gán tải dầm biên:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void UXANJ644PHe(object object_1)
	{
		try
		{
			if (MessageBox.Show("Bạn có chắc muốn xóa tải gió trên dầm biên?\n\nSẽ xóa tải phân bố trên tất cả Group đã chọn\ntheo 4 Load Pattern (Wx+, Wx-, Wy+, Wy-).", "Xác nhận xóa tải", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
			{
				return;
			}
			IAnalysisConnector iAnalysisConnector2 = ngINJmDukhP();
			List<string> list = new List<string>();
			int num = 0;
			List<(string, string)> list2 = new List<(string, string)>();
			string[] array = new string[4] { BeamGroupXWindward, BeamGroupXLeeward, BeamGroupYWindward, BeamGroupYLeeward };
			string[] array2 = new string[4] { PatternWxPlus, PatternWxMinus, PatternWyPlus, PatternWyMinus };
			string[] array3 = array;
			foreach (string g in array3)
			{
				if (string.IsNullOrEmpty(g))
				{
					continue;
				}
				string[] array4 = array2;
				foreach (string p in array4)
				{
					if (!string.IsNullOrEmpty(p) && !list2.Any(((string Group, string Pattern) x) => x.Group == g && x.Pattern == p))
					{
						list2.Add((g, p));
					}
				}
			}
			if (list2.Count != 0)
			{
				foreach (var item5 in list2)
				{
					string item = item5.Item1;
					string item2 = item5.Item2;
					(int, int, string) tuple = iAnalysisConnector2.hQlhw3L57pw(item, item2);
					int item3 = tuple.Item1;
					int item4 = tuple.Item2;
					num += item3;
					if (item3 > 0)
					{
						list.Add($"  {item} — {item2}: xóa {item3}/{item4} dầm");
					}
				}
				iAnalysisConnector2.Close();
				if (num <= 0)
				{
					MessageBox.Show("Không có tải nào cần xóa.\n(Có thể đã xóa trước đó hoặc chưa gán tải)", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
					return;
				}
				MessageBox.Show($"Đã xóa tải trên {num} dầm!\n\n" + string.Join("\n", list), "Xóa thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show("Chưa chọn Group hoặc Load Pattern nào.", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				iAnalysisConnector2.Close();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi xóa tải:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void qwgNJr7BkKO(object object_1 = null)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "HTML Document (*.html)|*.html",
			Title = "Lưu thuyết minh HTML Tải Gió (Không đổi tên file)",
			FileName = "ThuyetMinh_WindLoad.html"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT_Structural", "Configs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			WindLoadHtmlReportWriter.JxQNPNb3Q3d(text, this);
			string text2 = Path.Combine(text, "ThuyetMinh_WindLoad.html");
			if (File.Exists(text2))
			{
				File.Copy(text2, saveFileDialog.FileName, overwrite: true);
				MessageBox.Show("Xuất file HTML thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi xuất HTML: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	protected void Gd6NJXbcbgI(string string_15)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_15));
	}

	static WindLoadViewModel()
	{
		jDiNDDy0U5V = new double[3] { 0.87, 1.0, 1.15 };
		jWCNDbMQTY8 = new double[2] { 1.0, 0.9 };
		reiNDvdLefH = new double[3] { 0.01, 0.015, 0.02 };
	}

	[CompilerGenerated]
	private void uWGNJ0Y3VeF(object object_1)
	{
		D2wNJG1cSno("X");
	}

	[CompilerGenerated]
	private void W1pNJ2ZA4BV(object object_1)
	{
		D2wNJG1cSno("Y");
	}

	[CompilerGenerated]
	internal static Dictionary<string, double> OG8NJfDZSHF(ObservableCollection<WindStoryLoadResult> observableCollection_6, Func<WindStoryLoadResult, double> func_0, double double_22, double double_23)
	{
		Dictionary<string, double> dictionary = new Dictionary<string, double>();
		foreach (WindStoryLoadResult item in observableCollection_6)
		{
			dictionary[item.StoryName] = func_0(item) * double_22 * double_23;
		}
		return dictionary;
	}

	internal static bool N4CUpL64l64X9e17BIXf()
	{
		return YHsRUy64exesi5g6LkM9 == null;
	}
}
