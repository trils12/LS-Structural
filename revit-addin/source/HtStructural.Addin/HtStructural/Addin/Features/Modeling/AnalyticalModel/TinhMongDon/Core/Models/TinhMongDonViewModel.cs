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
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

public class TinhMongDonViewModel : INotifyPropertyChanged
{
	private Document KQg98ZFwBCB;

	private RevitMongDonHandler aa098PLeb3D;

	private ExternalEvent er698RGy3k3;

	private EtabsFootingConnector PiH98JSP1e9;

	[CompilerGenerated]
	private ObservableCollection<TinhMongDonEtabsProcessInfo> HrX98D3pPW1 = new ObservableCollection<TinhMongDonEtabsProcessInfo>();

	private TinhMongDonEtabsProcessInfo wMH98b4U37v;

	private bool kxK98vAJKUX;

	private string FcX98BFiAdx = "Chưa kết nối ETABS";

	private FootingConfig IA998GXTfRO = new FootingConfig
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
	private readonly ObservableCollection<string> zrJ98hOt0LF = new ObservableCollection<string>
	{
		"B15", "B20", "B22.5", "B25", "B30", "B35", "B40", "B45", "B50", "B55",
		"B60"
	};

	[CompilerGenerated]
	private readonly ObservableCollection<string> etg98w0m56V = new ObservableCollection<string> { "CB240-T", "CB300-T", "CB300-V", "CB400-V", "CB500-V" };

	private string Pks98Qb7uFd = "B20";

	private string z2a986jTv5T = "CB300-V";

	[CompilerGenerated]
	private ObservableCollection<FootingLoadComboItem> FO298rtGEFW = new ObservableCollection<FootingLoadComboItem>();

	[CompilerGenerated]
	private ObservableCollection<ForceSet> quh98XWhJbu = new ObservableCollection<ForceSet>();

	[CompilerGenerated]
	private ObservableCollection<string> kV9980RoTZP = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<FootingCoordinateRow> LEB982chhO6 = new ObservableCollection<FootingCoordinateRow>();

	private List<BatchFootingRow> GMc98fQWDXv = new List<BatchFootingRow>();

	[CompilerGenerated]
	private readonly ObservableCollection<BatchFootingRow> DB298IawwHj = new ObservableCollection<BatchFootingRow>();

	[CompilerGenerated]
	private readonly ObservableCollection<FootingSelectableItem> Nqd98yxDnXJ = new ObservableCollection<FootingSelectableItem>();

	private bool nBV98SNXFqa;

	private bool cLn98WEB0O9;

	private FootingRenderData gOl988qk1eU = new FootingRenderData();

	private FootingResult mM798590VOu;

	[CompilerGenerated]
	private List<double> F6698uHcay2 = new List<double>();

	[CompilerGenerated]
	private List<string> yik981uqxJ0 = new List<string>();

	[CompilerGenerated]
	private List<double> nf4987NnCRi = new List<double>();

	[CompilerGenerated]
	private List<string> EKt98OgxOda = new List<string>();

	private string gOl98qJHl92 = "Chưa kết nối";

	[CompilerGenerated]
	private double hL298gQrGBI;

	[CompilerGenerated]
	private double Oit98aHUpl7;

	[CompilerGenerated]
	private double nuB98KbQUMp;

	[CompilerGenerated]
	private Dictionary<string, Tuple<double, double>> VBK98EpNKeE = new Dictionary<string, Tuple<double, double>>();

	private int MPc984md3TG;

	private bool WHO98oZT6TB = true;

	private bool qhw98kNXdhO = true;

	private bool AM898AEQvJh = true;

	private bool FuQ98FJOcjk = true;

	private bool Ll298YP6lEm;

	private bool S7q98dFvDKp;

	[CompilerGenerated]
	private Action DoW98pXF9E5;

	private BatchFootingRow OTX98tHEvdW;

	[CompilerGenerated]
	private Action tV098zCHNjq;

	[CompilerGenerated]
	private Action<string> AYr95VkvvZg;

	[CompilerGenerated]
	private readonly ICommand pxg95nTAgS5;

	[CompilerGenerated]
	private readonly ICommand HwY95sKrUSJ;

	[CompilerGenerated]
	private readonly ICommand whX95HULTRC;

	[CompilerGenerated]
	private readonly ICommand fF895URi45g;

	[CompilerGenerated]
	private readonly ICommand kfq95L7RM8w;

	[CompilerGenerated]
	private readonly ICommand KMW95ClGGqT;

	[CompilerGenerated]
	private readonly ICommand BG795iAQEYb;

	[CompilerGenerated]
	private readonly ICommand eet95ee67kk;

	[CompilerGenerated]
	private readonly ICommand VrC95lQ3hSR;

	[CompilerGenerated]
	private readonly ICommand hA795MVVVcP;

	[CompilerGenerated]
	private readonly ICommand tcc959exsuP;

	private bool Xrq95xxPyiR;

	private static object A4d17R6V0UnLbmuT5F2X;

	public ObservableCollection<TinhMongDonEtabsProcessInfo> RunningInstances
	{
		[CompilerGenerated]
		get
		{
			return HrX98D3pPW1;
		}
		[CompilerGenerated]
		set
		{
			HrX98D3pPW1 = value;
		}
	}

	public TinhMongDonEtabsProcessInfo SelectedInstance
	{
		get
		{
			return wMH98b4U37v;
		}
		set
		{
			wMH98b4U37v = value;
			mTW9Wdmpsnq("SelectedInstance");
		}
	}

	public bool IsConnected
	{
		get
		{
			return kxK98vAJKUX;
		}
		set
		{
			kxK98vAJKUX = value;
			mTW9Wdmpsnq("IsConnected");
		}
	}

	public string ConnectionStatus
	{
		get
		{
			return FcX98BFiAdx;
		}
		set
		{
			FcX98BFiAdx = value;
			mTW9Wdmpsnq("ConnectionStatus");
		}
	}

	public FootingConfig Config
	{
		get
		{
			return IA998GXTfRO;
		}
		set
		{
			IA998GXTfRO = value;
			mTW9Wdmpsnq("Config");
		}
	}

	public ObservableCollection<string> ConcreteGrades
	{
		[CompilerGenerated]
		get
		{
			return zrJ98hOt0LF;
		}
	}

	public ObservableCollection<string> RebarGrades
	{
		[CompilerGenerated]
		get
		{
			return etg98w0m56V;
		}
	}

	public string SelectedConcreteGrade
	{
		get
		{
			return Pks98Qb7uFd;
		}
		set
		{
			Pks98Qb7uFd = value;
			mTW9Wdmpsnq("SelectedConcreteGrade");
			C1v9WpkA1je();
		}
	}

	public string SelectedRebarGrade
	{
		get
		{
			return z2a986jTv5T;
		}
		set
		{
			z2a986jTv5T = value;
			mTW9Wdmpsnq("SelectedRebarGrade");
			gZL9WtQNKEp();
		}
	}

	public ObservableCollection<FootingLoadComboItem> LoadCombos
	{
		[CompilerGenerated]
		get
		{
			return FO298rtGEFW;
		}
		[CompilerGenerated]
		set
		{
			FO298rtGEFW = value;
		}
	}

	public ObservableCollection<ForceSet> ForcePreviewItems
	{
		[CompilerGenerated]
		get
		{
			return quh98XWhJbu;
		}
		[CompilerGenerated]
		set
		{
			quh98XWhJbu = value;
		}
	}

	public ObservableCollection<string> RestrainedPoints
	{
		[CompilerGenerated]
		get
		{
			return kV9980RoTZP;
		}
		[CompilerGenerated]
		set
		{
			kV9980RoTZP = value;
		}
	}

	public ObservableCollection<FootingCoordinateRow> CoordinateTable
	{
		[CompilerGenerated]
		get
		{
			return LEB982chhO6;
		}
		[CompilerGenerated]
		set
		{
			LEB982chhO6 = value;
		}
	}

	public ObservableCollection<BatchFootingRow> BatchResults
	{
		[CompilerGenerated]
		get
		{
			return DB298IawwHj;
		}
	}

	public ObservableCollection<FootingSelectableItem> ResultLabels
	{
		[CompilerGenerated]
		get
		{
			return Nqd98yxDnXJ;
		}
	}

	public bool ShowWorstComboOnly
	{
		get
		{
			return nBV98SNXFqa;
		}
		set
		{
			nBV98SNXFqa = value;
			mTW9Wdmpsnq("ShowWorstComboOnly");
			jVt98lnKor5();
		}
	}

	public bool ShowFailedOnly
	{
		get
		{
			return cLn98WEB0O9;
		}
		set
		{
			cLn98WEB0O9 = value;
			mTW9Wdmpsnq("ShowFailedOnly");
			jVt98lnKor5();
		}
	}

	public FootingRenderData RenderData
	{
		get
		{
			return gOl988qk1eU;
		}
		set
		{
			gOl988qk1eU = value;
			mTW9Wdmpsnq("RenderData");
		}
	}

	public FootingResult CalculationResult
	{
		get
		{
			return mM798590VOu;
		}
		set
		{
			mM798590VOu = value;
			mTW9Wdmpsnq("CalculationResult");
		}
	}

	public List<double> GridXs
	{
		[CompilerGenerated]
		get
		{
			return F6698uHcay2;
		}
		[CompilerGenerated]
		set
		{
			F6698uHcay2 = value;
		}
	}

	public List<string> GridXNames
	{
		[CompilerGenerated]
		get
		{
			return yik981uqxJ0;
		}
		[CompilerGenerated]
		set
		{
			yik981uqxJ0 = value;
		}
	}

	public List<double> GridYs
	{
		[CompilerGenerated]
		get
		{
			return nf4987NnCRi;
		}
		[CompilerGenerated]
		set
		{
			nf4987NnCRi = value;
		}
	}

	public List<string> GridYNames
	{
		[CompilerGenerated]
		get
		{
			return EKt98OgxOda;
		}
		[CompilerGenerated]
		set
		{
			EKt98OgxOda = value;
		}
	}

	public string SelectedJointName
	{
		get
		{
			return gOl98qJHl92;
		}
		set
		{
			gOl98qJHl92 = value;
			mTW9Wdmpsnq("SelectedJointName");
		}
	}

	public double SelectedJointX
	{
		[CompilerGenerated]
		get
		{
			return hL298gQrGBI;
		}
		[CompilerGenerated]
		set
		{
			hL298gQrGBI = value;
		}
	}

	public double SelectedJointY
	{
		[CompilerGenerated]
		get
		{
			return Oit98aHUpl7;
		}
		[CompilerGenerated]
		set
		{
			Oit98aHUpl7 = value;
		}
	}

	public double SelectedJointZ
	{
		[CompilerGenerated]
		get
		{
			return nuB98KbQUMp;
		}
		[CompilerGenerated]
		set
		{
			nuB98KbQUMp = value;
		}
	}

	public Dictionary<string, Tuple<double, double>> NodeCoordinates
	{
		[CompilerGenerated]
		get
		{
			return VBK98EpNKeE;
		}
		[CompilerGenerated]
		set
		{
			VBK98EpNKeE = value;
		}
	}

	public int SelectedTabIndex
	{
		get
		{
			return MPc984md3TG;
		}
		set
		{
			MPc984md3TG = value;
			mTW9Wdmpsnq("SelectedTabIndex");
		}
	}

	public bool ShowAllFootingsOnPlan
	{
		get
		{
			return WHO98oZT6TB;
		}
		set
		{
			WHO98oZT6TB = value;
			mTW9Wdmpsnq("ShowAllFootingsOnPlan");
			OnCanvasSettingsChanged?.Invoke();
		}
	}

	public bool ShowFootingNameOnPlan
	{
		get
		{
			return qhw98kNXdhO;
		}
		set
		{
			qhw98kNXdhO = value;
			mTW9Wdmpsnq("ShowFootingNameOnPlan");
			OnCanvasSettingsChanged?.Invoke();
		}
	}

	public bool ShowFootingDimOnPlan
	{
		get
		{
			return AM898AEQvJh;
		}
		set
		{
			AM898AEQvJh = value;
			mTW9Wdmpsnq("ShowFootingDimOnPlan");
			OnCanvasSettingsChanged?.Invoke();
		}
	}

	public bool ShowFootingStatusOnPlan
	{
		get
		{
			return FuQ98FJOcjk;
		}
		set
		{
			FuQ98FJOcjk = value;
			mTW9Wdmpsnq("ShowFootingStatusOnPlan");
			OnCanvasSettingsChanged?.Invoke();
		}
	}

	public bool ShowFootingPressureOnPlan
	{
		get
		{
			return Ll298YP6lEm;
		}
		set
		{
			Ll298YP6lEm = value;
			mTW9Wdmpsnq("ShowFootingPressureOnPlan");
			OnCanvasSettingsChanged?.Invoke();
		}
	}

	public bool ShowFootingRebarOnPlan
	{
		get
		{
			return S7q98dFvDKp;
		}
		set
		{
			S7q98dFvDKp = value;
			mTW9Wdmpsnq("ShowFootingRebarOnPlan");
			OnCanvasSettingsChanged?.Invoke();
		}
	}

	public Action OnCanvasSettingsChanged
	{
		[CompilerGenerated]
		get
		{
			return DoW98pXF9E5;
		}
		[CompilerGenerated]
		set
		{
			DoW98pXF9E5 = value;
		}
	}

	public BatchFootingRow SelectedBatchRow
	{
		get
		{
			return OTX98tHEvdW;
		}
		set
		{
			OTX98tHEvdW = value;
			mTW9Wdmpsnq("SelectedBatchRow");
		}
	}

	public Action OnDataLoaded
	{
		[CompilerGenerated]
		get
		{
			return tV098zCHNjq;
		}
		[CompilerGenerated]
		set
		{
			tV098zCHNjq = value;
		}
	}

	public Action<string> OnCalculationDone
	{
		[CompilerGenerated]
		get
		{
			return AYr95VkvvZg;
		}
		[CompilerGenerated]
		set
		{
			AYr95VkvvZg = value;
		}
	}

	public ICommand ScanCommand
	{
		[CompilerGenerated]
		get
		{
			return pxg95nTAgS5;
		}
	}

	public ICommand ConnectCommand
	{
		[CompilerGenerated]
		get
		{
			return HwY95sKrUSJ;
		}
	}

	public ICommand RefreshDataCommand
	{
		[CompilerGenerated]
		get
		{
			return whX95HULTRC;
		}
	}

	public ICommand CalculateCommand
	{
		[CompilerGenerated]
		get
		{
			return fF895URi45g;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return kfq95L7RM8w;
		}
	}

	public ICommand RefreshForcePreviewCommand
	{
		[CompilerGenerated]
		get
		{
			return KMW95ClGGqT;
		}
	}

	public ICommand SelectAllPointsCommand
	{
		[CompilerGenerated]
		get
		{
			return BG795iAQEYb;
		}
	}

	public ICommand DeselectAllPointsCommand
	{
		[CompilerGenerated]
		get
		{
			return eet95ee67kk;
		}
	}

	public ICommand ViewDetailCommand
	{
		[CompilerGenerated]
		get
		{
			return VrC95lQ3hSR;
		}
	}

	public ICommand SaveSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return hA795MVVVcP;
		}
	}

	public ICommand LoadSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return tcc959exsuP;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void mTW9Wdmpsnq([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private void C1v9WpkA1je()
	{
		if (Config == null)
		{
			return;
		}
		string pks98Qb7uFd = Pks98Qb7uFd;
		if (pks98Qb7uFd != null)
		{
			int length = pks98Qb7uFd.Length;
			if (length == 3)
			{
				switch (pks98Qb7uFd[1])
				{
				case '5':
					if (pks98Qb7uFd == "B50")
					{
						Config.Rb_MPa = 27.5;
						Config.Rbt_MPa = 1.6;
					}
					else if (pks98Qb7uFd == "B55")
					{
						Config.Rb_MPa = 30.0;
						Config.Rbt_MPa = 1.7;
					}
					break;
				case '6':
					if (pks98Qb7uFd == "B60")
					{
						Config.Rb_MPa = 33.0;
						Config.Rbt_MPa = 1.8;
					}
					break;
				case '1':
					if (pks98Qb7uFd == "B15")
					{
						Config.Rb_MPa = 8.5;
						Config.Rbt_MPa = 0.75;
					}
					break;
				case '3':
					if (pks98Qb7uFd == "B30")
					{
						Config.Rb_MPa = 17.0;
						Config.Rbt_MPa = 1.15;
					}
					else if (pks98Qb7uFd == "B35")
					{
						Config.Rb_MPa = 19.5;
						Config.Rbt_MPa = 1.3;
					}
					break;
				case '4':
					if (pks98Qb7uFd == "B40")
					{
						Config.Rb_MPa = 22.0;
						Config.Rbt_MPa = 1.4;
					}
					else if (pks98Qb7uFd == "B45")
					{
						Config.Rb_MPa = 25.0;
						Config.Rbt_MPa = 1.5;
					}
					break;
				case '2':
					if (!(pks98Qb7uFd == "B20"))
					{
						if (pks98Qb7uFd == "B25")
						{
							Config.Rb_MPa = 14.5;
							Config.Rbt_MPa = 1.05;
						}
					}
					else
					{
						Config.Rb_MPa = 11.5;
						Config.Rbt_MPa = 0.9;
					}
					break;
				}
			}
			else if (length == 5 && pks98Qb7uFd == "B22.5")
			{
				Config.Rb_MPa = 13.0;
				Config.Rbt_MPa = 1.0;
			}
		}
		mTW9Wdmpsnq("Config");
	}

	private void gZL9WtQNKEp()
	{
		if (Config != null)
		{
			switch (z2a986jTv5T)
			{
			case "CB240-T":
				Config.Rs_MPa = 210.0;
				break;
			case "CB300-T":
				Config.Rs_MPa = 260.0;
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
			}
			mTW9Wdmpsnq("Config");
		}
	}

	public TinhMongDonViewModel(Document document_1, RevitMongDonHandler wyvnPM9uwN1NpxvKAo60_1, ExternalEvent externalEvent_1)
	{
		KQg98ZFwBCB = document_1;
		aa098PLeb3D = wyvnPM9uwN1NpxvKAo60_1;
		er698RGy3k3 = externalEvent_1;
		PiH98JSP1e9 = new EtabsFootingConnector();
		pxg95nTAgS5 = new FootingRelayCommand(P4J9WzBpP3r);
		HwY95sKrUSJ = new FootingRelayCommand(gJ398VRZ281, () => SelectedInstance != null);
		whX95HULTRC = new FootingRelayCommand(ITK98sgNc6w, () => IsConnected);
		fF895URi45g = new FootingRelayCommand(Calculate);
		kfq95L7RM8w = new FootingRelayCommand(hiy98xdpAmL);
		KMW95ClGGqT = new FootingRelayCommand(vha98HfBaes);
		BG795iAQEYb = new FootingRelayCommand(HLA98LLkli1);
		eet95ee67kk = new FootingRelayCommand(ckH98CYWULQ);
		VrC95lQ3hSR = new FootingRelayCommand(TTY98nfYHXd, () => SelectedBatchRow?.FullResult != null);
		hA795MVVVcP = new FootingRelayCommand(rTI98m4njUe);
		tcc959exsuP = new FootingRelayCommand(dEm98j2NZqY);
		Config.PreferredBars.Add(new SteelBar
		{
			Diameter_mm = 12,
			Spacing_mm = 150
		});
		Config.PreferredBars.Add(new SteelBar
		{
			Diameter_mm = 14,
			Spacing_mm = 150
		});
		Config.PreferredBars.Add(new SteelBar
		{
			Diameter_mm = 16,
			Spacing_mm = 150
		});
	}

	private void P4J9WzBpP3r()
	{
		RunningInstances.Clear();
		foreach (TinhMongDonEtabsProcessInfo item in PiH98JSP1e9.vtp9uN20qb3())
		{
			RunningInstances.Add(item);
		}
		if (RunningInstances.Count > 0)
		{
			SelectedInstance = RunningInstances[0];
		}
	}

	private void gJ398VRZ281()
	{
		if (SelectedInstance != null)
		{
			IsConnected = PiH98JSP1e9.eM59ucADg4n(SelectedInstance.Id);
			if (!IsConnected)
			{
				ConnectionStatus = "Kết nối thất bại";
				return;
			}
			ConnectionStatus = "Đã kết nối: " + PiH98JSP1e9.hnK9u3VTLmT();
			(GridXs, GridXNames, GridYs, GridYNames) = PiH98JSP1e9.ycQ9uJ4ivm2();
			ITK98sgNc6w();
		}
	}

	private void TTY98nfYHXd()
	{
		if (SelectedBatchRow?.FullResult != null)
		{
			CalculationResult = SelectedBatchRow.FullResult;
			SelectedTabIndex = 2;
		}
	}

	private void ITK98sgNc6w()
	{
		if (!IsConnected)
		{
			return;
		}
		RestrainedPoints.Clear();
		NodeCoordinates.Clear();
		foreach (string allRestrainedPoint in PiH98JSP1e9.GetAllRestrainedPoints())
		{
			RestrainedPoints.Add(allRestrainedPoint);
			if (PiH98JSP1e9.LyQ9uR2TO1E(allRestrainedPoint, out var double_, out var double_2, out var _))
			{
				NodeCoordinates[allRestrainedPoint] = Tuple.Create(double_, double_2);
			}
		}
		if (RestrainedPoints.Count > 0 && (string.IsNullOrEmpty(SelectedJointName) || SelectedJointName == "Chưa kết nối" || SelectedJointName == "Chưa chọn Point"))
		{
			SelectedJointName = RestrainedPoints[0];
		}
		string text = PiH98JSP1e9.O9M9uZyNEAO();
		if (!string.IsNullOrEmpty(text))
		{
			SelectedJointName = text;
		}
		if (!string.IsNullOrEmpty(SelectedJointName) && SelectedJointName != "Chưa kết nối" && SelectedJointName != "Chưa chọn Point")
		{
			if (PiH98JSP1e9.LyQ9uR2TO1E(SelectedJointName, out var double_4, out var double_5, out var double_6))
			{
				SelectedJointX = double_4;
				SelectedJointY = double_5;
				SelectedJointZ = double_6;
			}
			if (PiH98JSP1e9.llQ9uP0dUj4(SelectedJointName, out var double_7, out var double_8))
			{
				Config.bc_mm = double_7;
				Config.hc_mm = double_8;
				mTW9Wdmpsnq("Config");
			}
		}
		List<string> list = PiH98JSP1e9.Twy9ubFwqJM();
		LoadCombos.Clear();
		foreach (string item in list)
		{
			bool isULS = item.ToUpper().Contains("COMB");
			bool isSLS = item.ToUpper().Contains("COMB");
			LoadCombos.Add(new FootingLoadComboItem
			{
				Name = item,
				IsULS = isULS,
				IsSLS = isSLS
			});
		}
		vha98HfBaes();
		OnDataLoaded?.Invoke();
	}

	private void vha98HfBaes()
	{
		ForcePreviewItems.Clear();
		if (!IsConnected || RestrainedPoints.Count == 0)
		{
			return;
		}
		List<FootingLoadComboItem> list = LoadCombos.Where((FootingLoadComboItem c) => c.IsULS || c.IsSLS).ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (string restrainedPoint in RestrainedPoints)
		{
			foreach (FootingLoadComboItem item in list)
			{
				LoadCaseType loadCaseType_ = ((!item.IsULS) ? LoadCaseType.SLS : LoadCaseType.ULS);
				try
				{
					ForceSet forceSet = PiH98JSP1e9.X7d9uvytigZ(restrainedPoint, item.Name, loadCaseType_);
					if (forceSet != null)
					{
						ForcePreviewItems.Add(forceSet);
					}
				}
				catch
				{
				}
			}
		}
	}

	public void O3D98Ue75Em()
	{
		if (Config != null)
		{
			string string_ = ((!string.IsNullOrEmpty(SelectedJointName) && SelectedJointName != "Chưa chọn Point") ? SelectedJointName : "Mock-Node");
			FootingDesigner a8L8DY9u77WYZPe5FqHF_ = new FootingDesigner();
			FootingConfig config = Config;
			FootingResult footingResult = P9D989YAYnf(string_, a8L8DY9u77WYZPe5FqHF_, config);
			if (footingResult != null)
			{
				CalculationResult = footingResult;
				yFX98Me4Qnl();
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
		FootingDesigner a8L8DY9u77WYZPe5FqHF_ = new FootingDesigner();
		FootingConfig config = Config;
		FootingResult footingResult = P9D989YAYnf(string_, a8L8DY9u77WYZPe5FqHF_, config);
		if (footingResult == null)
		{
			return;
		}
		for (int i = 0; i < 50; i++)
		{
			bool flag = !(footingResult.ptb > footingResult.R_kN_m2) && footingResult.pmax <= footingResult.R_kN_m2 * 1.2 && footingResult.pmin >= 0.0;
			bool flag2 = footingResult.AllChecks.Where((CheckResult c) => c.Label.Contains("Choc thung") || c.Label.Contains("thủng")).All((CheckResult c) => c.Pass);
			bool flag3 = footingResult.AllChecks.Where((CheckResult c) => c.Label.Contains("Truot") || c.Label.Contains("Trượt")).All((CheckResult c) => c.Pass);
			bool flag4 = footingResult.AllChecks.Where((CheckResult c) => c.Label.Contains("Lat") || c.Label.Contains("Lật")).All((CheckResult c) => c.Pass);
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
			if (config.Lx_mm > 6000.0)
			{
				break;
			}
			footingResult = P9D989YAYnf(string_, a8L8DY9u77WYZPe5FqHF_, config);
		}
		CalculationResult = footingResult;
		yFX98Me4Qnl();
		P7E98iluw1r(a8L8DY9u77WYZPe5FqHF_);
		OnCalculationDone?.Invoke("");
	}

	private void HLA98LLkli1()
	{
		Xrq95xxPyiR = true;
		foreach (FootingSelectableItem resultLabel in ResultLabels)
		{
			resultLabel.IsSelected = true;
		}
		Xrq95xxPyiR = false;
		jVt98lnKor5();
	}

	private void ckH98CYWULQ()
	{
		Xrq95xxPyiR = true;
		foreach (FootingSelectableItem resultLabel in ResultLabels)
		{
			resultLabel.IsSelected = false;
		}
		Xrq95xxPyiR = false;
		jVt98lnKor5();
	}

	private void P7E98iluw1r(FootingDesigner footingDesigner_0)
	{
		GMc98fQWDXv.Clear();
		ResultLabels.Clear();
		if (Config == null || RestrainedPoints.Count == 0)
		{
			return;
		}
		int num = 1;
		foreach (string restrainedPoint in RestrainedPoints)
		{
			FootingConfig footingConfig = Config.Clone();
			if (PiH98JSP1e9.llQ9uP0dUj4(restrainedPoint, out var double_, out var double_2))
			{
				footingConfig.bc_mm = double_;
				footingConfig.hc_mm = double_2;
			}
			FootingResult footingResult = P9D989YAYnf(restrainedPoint, footingDesigner_0, footingConfig);
			if (footingResult != null)
			{
				for (int i = 0; i < 50; i++)
				{
					bool flag = !(footingResult.ptb > footingResult.R_kN_m2) && footingResult.pmax <= footingResult.R_kN_m2 * 1.2 && footingResult.pmin >= 0.0;
					bool flag2 = footingResult.AllChecks.Where((CheckResult c) => c.Label.Contains("Choc thung") || c.Label.Contains("thủng")).All((CheckResult c) => c.Pass);
					bool flag3 = footingResult.AllChecks.Where((CheckResult c) => c.Label.Contains("Truot") || c.Label.Contains("Trượt")).All((CheckResult c) => c.Pass);
					bool flag4 = footingResult.AllChecks.Where((CheckResult c) => c.Label.Contains("Lat") || c.Label.Contains("Lật")).All((CheckResult c) => c.Pass);
					if (flag & flag2 & flag3 & flag4)
					{
						break;
					}
					if (!flag || !flag3 || !flag4)
					{
						footingConfig.Lx_mm += 100.0;
						footingConfig.Ly_mm += 100.0;
					}
					else if (!flag2)
					{
						footingConfig.Hr_mm += 50.0;
					}
					if (footingConfig.Lx_mm > 6000.0)
					{
						break;
					}
					footingResult = P9D989YAYnf(restrainedPoint, footingDesigner_0, footingConfig);
				}
				FootingSelectableItem footingSelectableItem2 = new FootingSelectableItem
				{
					Name = restrainedPoint,
					IsSelected = true
				};
				footingSelectableItem2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
				{
					if (e.PropertyName == "IsSelected")
					{
						jVt98lnKor5();
					}
				};
				ResultLabels.Add(footingSelectableItem2);
			}
			if (footingResult == null)
			{
				continue;
			}
			using (List<FootingResult>.Enumerator enumerator2 = eYp98eu82LG(restrainedPoint, footingDesigner_0, footingConfig).GetEnumerator())
			{
				BatchFootingRow batchFootingRow;
				object obj2;
				FootingResult current2;
				double num2;
				List<BatchFootingRow> gMc98fQWDXv;
				for (; enumerator2.MoveNext(); batchFootingRow.ComboULS = (string)obj2, batchFootingRow.Nz_ULS = current2.UlsForce?.Nz ?? 0.0, batchFootingRow.Mx_ULS = current2.UlsForce?.Mx ?? 0.0, batchFootingRow.My_ULS = current2.UlsForce?.My ?? 0.0, batchFootingRow.Qx_ULS = current2.UlsForce?.Qx ?? 0.0, batchFootingRow.Qy_ULS = current2.UlsForce?.Qy ?? 0.0, batchFootingRow.Mx = current2.Mx_design, batchFootingRow.As_req_x = current2.As_req_x, batchFootingRow.Dia_x = current2.Chosen_x?.Diameter_mm ?? 16, batchFootingRow.Spacing_x = current2.Chosen_x?.Spacing_mm ?? 150, batchFootingRow.As_chon_x = ((current2.Chosen_x == null) ? 0.0 : (current2.Chosen_x.As_per_m / 100.0)), batchFootingRow.FS_x = ((current2.Chosen_x != null && !(current2.As_req_x <= 0.0)) ? (current2.Chosen_x.As_per_m / 100.0 / (current2.As_req_x / 100.0)) : 0.0), batchFootingRow.My = current2.My_design, batchFootingRow.As_req_y = current2.As_req_y, batchFootingRow.Dia_y = current2.Chosen_y?.Diameter_mm ?? 16, batchFootingRow.Spacing_y = current2.Chosen_y?.Spacing_mm ?? 150, batchFootingRow.As_chon_y = ((current2.Chosen_y != null) ? (current2.Chosen_y.As_per_m / 100.0) : 0.0), batchFootingRow.FS_y = ((current2.Chosen_y != null && !(current2.As_req_y <= 0.0)) ? (current2.Chosen_y.As_per_m / 100.0 / (current2.As_req_y / 100.0)) : 0.0), batchFootingRow.IsPass = current2.AllChecks.All((CheckResult c) => c.Pass), batchFootingRow.FailedNotes = string.Join("; ", from c in current2.AllChecks
					where !c.Pass
					select c.Label), batchFootingRow.CriticalScore = num2, batchFootingRow.FullResult = current2, gMc98fQWDXv.Add(batchFootingRow))
				{
					current2 = enumerator2.Current;
					bool flag5 = current2.AllChecks.All((CheckResult c) => c.Pass);
					num2 = (current2.As_req_x + current2.As_req_y) * 100.0 + current2.pmax;
					if (!flag5)
					{
						num2 += 1000000.0;
					}
					gMc98fQWDXv = GMc98fQWDXv;
					batchFootingRow = new BatchFootingRow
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
						KTraXThung = current2.AllChecks.Where((CheckResult c) => c.Label.Contains("Choc thung") || c.Label.Contains("thủng")).All((CheckResult c) => c.Pass),
						KTraTruot = current2.AllChecks.Where((CheckResult c) => c.Label.Contains("Truot") || c.Label.Contains("Trượt")).All((CheckResult c) => c.Pass),
						KTraLat = current2.AllChecks.Where((CheckResult c) => c.Label.Contains("Lat") || c.Label.Contains("Lật")).All((CheckResult c) => c.Pass)
					};
					ForceSet slsForce = current2.SlsForce;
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
							goto IL_03f1;
						}
					}
					obj = "";
					goto IL_03f1;
					IL_03f1:
					batchFootingRow.ComboSLS = (string)obj;
					ForceSet ulsForce = current2.UlsForce;
					if (ulsForce == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = ulsForce.LoadCase;
						if (obj2 != null)
						{
							continue;
						}
					}
					obj2 = "";
				}
			}
			num++;
		}
		jVt98lnKor5();
	}

	private List<FootingResult> eYp98eu82LG(string string_4, FootingDesigner footingDesigner_0, FootingConfig footingConfig_1 = null)
	{
		List<string> list = (from c in LoadCombos
			where c.IsULS
			select c.Name).ToList();
		List<string> list2 = (from c in LoadCombos
			where c.IsSLS
			select c.Name).ToList();
		List<ForceSet> list3 = new List<ForceSet>();
		List<ForceSet> list4 = new List<ForceSet>();
		foreach (string item2 in list)
		{
			ForceSet forceSet = PiH98JSP1e9.X7d9uvytigZ(string_4, item2, LoadCaseType.ULS);
			if (forceSet != null)
			{
				list3.Add(forceSet);
			}
		}
		foreach (string item3 in list2)
		{
			ForceSet forceSet2 = PiH98JSP1e9.X7d9uvytigZ(string_4, item3, LoadCaseType.SLS);
			if (forceSet2 != null)
			{
				list4.Add(forceSet2);
			}
		}
		if (list3.Count == 0)
		{
			list3.Add(new ForceSet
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
			list4.Add(new ForceSet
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
		List<FootingResult> list5 = new List<FootingResult>();
		FootingConfig cfg = footingConfig_1 ?? Config;
		foreach (ForceSet item4 in list3)
		{
			foreach (ForceSet item5 in list4)
			{
				FootingResult item = footingDesigner_0.Design(item4, item5, cfg);
				list5.Add(item);
			}
		}
		return list5;
	}

	private void jVt98lnKor5()
	{
		if (Xrq95xxPyiR)
		{
			return;
		}
		BatchResults.Clear();
		HashSet<string> RZADS7sdTPT = (from r in ResultLabels
			where r.IsSelected
			select r.Name).ToHashSet();
		IEnumerable<BatchFootingRow> enumerable = GMc98fQWDXv.Where((BatchFootingRow r) => RZADS7sdTPT.Contains(r.Point));
		if (!ShowWorstComboOnly)
		{
			{
				foreach (BatchFootingRow item in enumerable)
				{
					if (!ShowFailedOnly || !item.IsPass)
					{
						BatchResults.Add(item);
					}
				}
				return;
			}
		}
		foreach (IGrouping<string, BatchFootingRow> item2 in from r in enumerable
			group r by r.Point)
		{
			BatchFootingRow batchFootingRow = item2.OrderByDescending((BatchFootingRow r) => r.CriticalScore).First();
			if (!ShowFailedOnly || !batchFootingRow.IsPass)
			{
				BatchResults.Add(batchFootingRow);
			}
		}
	}

	private void yFX98Me4Qnl()
	{
		CoordinateTable.Clear();
		double num = Config.bc_m / 2.0;
		double num2 = Config.hc_m / 2.0;
		double num3 = Config.Lx_m / 2.0;
		double num4 = Config.Ly_m / 2.0;
		double selectedJointX = SelectedJointX;
		double selectedJointY = SelectedJointY;
		CoordinateTable.Add(new FootingCoordinateRow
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
		CoordinateTable.Add(new FootingCoordinateRow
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
		CoordinateTable.Add(new FootingCoordinateRow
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
		CoordinateTable.Add(new FootingCoordinateRow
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
		CoordinateTable.Add(new FootingCoordinateRow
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
		FootingRenderData footingRenderData = new FootingRenderData();
		footingRenderData.FndWidth = Config.Lx_mm * num6;
		footingRenderData.FndHeight = Config.Ly_mm * num6;
		footingRenderData.FndLeft = 100.0 - footingRenderData.FndWidth / 2.0;
		footingRenderData.FndTop = 100.0 - footingRenderData.FndHeight / 2.0;
		footingRenderData.ColWidth = Config.bc_mm * num6;
		footingRenderData.ColHeight = Config.hc_mm * num6;
		footingRenderData.ColLeft = 100.0 - footingRenderData.ColWidth / 2.0;
		footingRenderData.ColTop = 100.0 - footingRenderData.ColHeight / 2.0;
		footingRenderData.TextA_L = footingRenderData.FndLeft - 15.0;
		footingRenderData.TextA_T = footingRenderData.FndTop - 15.0;
		footingRenderData.TextB_L = footingRenderData.FndLeft + footingRenderData.FndWidth + 5.0;
		footingRenderData.TextB_T = footingRenderData.FndTop - 15.0;
		footingRenderData.TextC_L = footingRenderData.FndLeft + footingRenderData.FndWidth + 5.0;
		footingRenderData.TextC_T = footingRenderData.FndTop + footingRenderData.FndHeight + 5.0;
		footingRenderData.TextD_L = footingRenderData.FndLeft - 15.0;
		footingRenderData.TextD_T = footingRenderData.FndTop + footingRenderData.FndHeight + 5.0;
		RenderData = footingRenderData;
	}

	private FootingResult P9D989YAYnf(string string_4, FootingDesigner footingDesigner_0, FootingConfig footingConfig_1 = null)
	{
		List<string> list = (from c in LoadCombos
			where c.IsULS
			select c.Name).ToList();
		List<string> list2 = (from c in LoadCombos
			where c.IsSLS
			select c.Name).ToList();
		List<ForceSet> list3 = new List<ForceSet>();
		List<ForceSet> list4 = new List<ForceSet>();
		foreach (string item in list)
		{
			ForceSet forceSet = PiH98JSP1e9.X7d9uvytigZ(string_4, item, LoadCaseType.ULS);
			if (forceSet != null)
			{
				list3.Add(forceSet);
			}
		}
		foreach (string item2 in list2)
		{
			ForceSet forceSet2 = PiH98JSP1e9.X7d9uvytigZ(string_4, item2, LoadCaseType.SLS);
			if (forceSet2 != null)
			{
				list4.Add(forceSet2);
			}
		}
		if (list3.Count == 0)
		{
			list3.Add(new ForceSet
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
			list4.Add(new ForceSet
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
		FootingResult result = null;
		double num = -1.0;
		FootingConfig cfg = footingConfig_1 ?? Config;
		foreach (ForceSet item3 in list3)
		{
			foreach (ForceSet item4 in list4)
			{
				FootingResult footingResult = footingDesigner_0.Design(item3, item4, cfg);
				double num2 = (footingResult.As_req_x + footingResult.As_req_y) * 100.0 + footingResult.pmax;
				if (num2 > num)
				{
					num = num2;
					result = footingResult;
				}
			}
		}
		return result;
	}

	private void hiy98xdpAmL()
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
				string text = ((!string.IsNullOrEmpty(SelectedJointName) && SelectedJointName != "Chưa chọn Point") ? SelectedJointName : "Mock-Node");
				FootingDesigner a8L8DY9u77WYZPe5FqHF_ = new FootingDesigner();
				FootingResult footingResult = P9D989YAYnf(text, a8L8DY9u77WYZPe5FqHF_);
				if (footingResult != null)
				{
					BatchFootingRow item = new BatchFootingRow
					{
						TenMong = "M1",
						Point = text,
						FullResult = footingResult
					};
					FootingExcelExporter.iId9u2yITwu(saveFileDialog.FileName, new List<BatchFootingRow> { item });
				}
			}
			else
			{
				FootingExcelExporter.iId9u2yITwu(saveFileDialog.FileName, BatchResults.ToList());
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

	private void rTI98m4njUe()
	{
		try
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "HT Structural Single Footing (*.htsinglefooting)|*.htsinglefooting",
				DefaultExt = ".htsinglefooting",
				FileName = "TinhMongDon_Session.htsinglefooting"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				TinhMongDonProjectData grJmlA95yfRf4vAsNXuw_ = new TinhMongDonProjectData
				{
					Config = Config,
					SelectedConcreteGrade = SelectedConcreteGrade,
					SelectedRebarGrade = SelectedRebarGrade,
					LoadCombos = LoadCombos.ToList(),
					ForcePreviewItems = ForcePreviewItems.ToList(),
					RestrainedPoints = RestrainedPoints.ToList(),
					BatchResults = GMc98fQWDXv.ToList(),
					GridXs = GridXs.ToList(),
					GridXNames = GridXNames.ToList(),
					GridYs = GridYs.ToList(),
					GridYNames = GridYNames.ToList(),
					NodeCoordinates = new Dictionary<string, Tuple<double, double>>(NodeCoordinates),
					ShowWorstComboOnly = ShowWorstComboOnly,
					ShowFailedOnly = ShowFailedOnly,
					ShowAllFootingsOnPlan = ShowAllFootingsOnPlan,
					ShowFootingNameOnPlan = ShowFootingNameOnPlan,
					ShowFootingDimOnPlan = ShowFootingDimOnPlan,
					ShowFootingStatusOnPlan = ShowFootingStatusOnPlan,
					ShowFootingPressureOnPlan = ShowFootingPressureOnPlan,
					ShowFootingRebarOnPlan = ShowFootingRebarOnPlan,
					SelectedJointName = SelectedJointName
				};
				TinhMongDonSqliteStore.bQh9uUVRcZn(saveFileDialog.FileName, grJmlA95yfRf4vAsNXuw_);
				MessageBox.Show("Lưu phiên tính móng đơn thành công:\n" + Path.GetFileName(saveFileDialog.FileName), "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi lưu phiên: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void dEm98j2NZqY()
	{
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "HT Structural Single Footing (*.htsinglefooting)|*.htsinglefooting",
				DefaultExt = ".htsinglefooting",
				Title = "Mở Phiên Tính Toán Móng Đơn"
			};
			if (openFileDialog.ShowDialog() != true)
			{
				return;
			}
			TinhMongDonProjectData tinhMongDonProjectData2 = TinhMongDonSqliteStore.eOw9uL3qnY8(openFileDialog.FileName);
			if (tinhMongDonProjectData2 == null)
			{
				throw new Exception("Không thể đọc dữ liệu từ file đã chọn.");
			}
			if (tinhMongDonProjectData2.Config != null)
			{
				Config = tinhMongDonProjectData2.Config;
			}
			if (!string.IsNullOrEmpty(tinhMongDonProjectData2.SelectedConcreteGrade))
			{
				SelectedConcreteGrade = tinhMongDonProjectData2.SelectedConcreteGrade;
			}
			if (!string.IsNullOrEmpty(tinhMongDonProjectData2.SelectedRebarGrade))
			{
				SelectedRebarGrade = tinhMongDonProjectData2.SelectedRebarGrade;
			}
			LoadCombos.Clear();
			foreach (FootingLoadComboItem item in tinhMongDonProjectData2.LoadCombos ?? new List<FootingLoadComboItem>())
			{
				LoadCombos.Add(item);
			}
			ForcePreviewItems.Clear();
			foreach (ForceSet item2 in tinhMongDonProjectData2.ForcePreviewItems ?? new List<ForceSet>())
			{
				ForcePreviewItems.Add(item2);
			}
			RestrainedPoints.Clear();
			foreach (string item3 in tinhMongDonProjectData2.RestrainedPoints ?? new List<string>())
			{
				RestrainedPoints.Add(item3);
			}
			GridXs.Clear();
			if (tinhMongDonProjectData2.GridXs != null)
			{
				GridXs.AddRange(tinhMongDonProjectData2.GridXs);
			}
			GridXNames.Clear();
			if (tinhMongDonProjectData2.GridXNames != null)
			{
				GridXNames.AddRange(tinhMongDonProjectData2.GridXNames);
			}
			GridYs.Clear();
			if (tinhMongDonProjectData2.GridYs != null)
			{
				GridYs.AddRange(tinhMongDonProjectData2.GridYs);
			}
			GridYNames.Clear();
			if (tinhMongDonProjectData2.GridYNames != null)
			{
				GridYNames.AddRange(tinhMongDonProjectData2.GridYNames);
			}
			NodeCoordinates.Clear();
			if (tinhMongDonProjectData2.NodeCoordinates != null)
			{
				foreach (KeyValuePair<string, Tuple<double, double>> nodeCoordinate in tinhMongDonProjectData2.NodeCoordinates)
				{
					NodeCoordinates[nodeCoordinate.Key] = nodeCoordinate.Value;
				}
			}
			GMc98fQWDXv.Clear();
			BatchResults.Clear();
			if (tinhMongDonProjectData2.BatchResults != null)
			{
				GMc98fQWDXv.AddRange(tinhMongDonProjectData2.BatchResults);
				foreach (BatchFootingRow batchResult in tinhMongDonProjectData2.BatchResults)
				{
					BatchResults.Add(batchResult);
				}
			}
			ShowWorstComboOnly = tinhMongDonProjectData2.ShowWorstComboOnly;
			ShowFailedOnly = tinhMongDonProjectData2.ShowFailedOnly;
			ShowAllFootingsOnPlan = tinhMongDonProjectData2.ShowAllFootingsOnPlan;
			ShowFootingNameOnPlan = tinhMongDonProjectData2.ShowFootingNameOnPlan;
			ShowFootingDimOnPlan = tinhMongDonProjectData2.ShowFootingDimOnPlan;
			ShowFootingStatusOnPlan = tinhMongDonProjectData2.ShowFootingStatusOnPlan;
			ShowFootingPressureOnPlan = tinhMongDonProjectData2.ShowFootingPressureOnPlan;
			ShowFootingRebarOnPlan = tinhMongDonProjectData2.ShowFootingRebarOnPlan;
			if (!string.IsNullOrEmpty(tinhMongDonProjectData2.SelectedJointName))
			{
				SelectedJointName = tinhMongDonProjectData2.SelectedJointName;
			}
			OnCanvasSettingsChanged?.Invoke();
			OnDataLoaded?.Invoke();
			MessageBox.Show("Nạp phiên thành công:\n" + Path.GetFileName(openFileDialog.FileName), "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi nạp phiên: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	[CompilerGenerated]
	private bool ChX98NJGZ4p()
	{
		return SelectedInstance != null;
	}

	[CompilerGenerated]
	private bool uG398ccGCBE()
	{
		return IsConnected;
	}

	[CompilerGenerated]
	private bool YTo98TAoKf4()
	{
		return SelectedBatchRow?.FullResult != null;
	}

	[CompilerGenerated]
	private void sc4983fITlU(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			jVt98lnKor5();
		}
	}

	internal static bool n2obE86V2inX7MOFxcGN()
	{
		return A4d17R6V0UnLbmuT5F2X == null;
	}
}
