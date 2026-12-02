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
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

public class ExportEtabsViewModel : ObservableObject
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass266_0
	{
		public Dictionary<string, List<string>> B0VBcbyPsZ9;

		public HashSet<string> SJABcvKUMDX;

		internal static _003C_003Ec__DisplayClass266_0 TomfAdIR6IOiFxM22ZXn;

		internal void lxRBcJ3qQHS(string matName, string label)
		{
			if (!string.IsNullOrEmpty(matName))
			{
				if (!B0VBcbyPsZ9.TryGetValue(matName, out var value))
				{
					value = new List<string>();
					B0VBcbyPsZ9[matName] = value;
				}
				if (!value.Contains(label))
				{
					value.Add(label);
				}
			}
		}

		internal bool aRxBcD30p9H(string n)
		{
			return !SJABcvKUMDX.Contains(n);
		}

		internal static bool VwUR31IRrf4GkxRLvCOY()
		{
			return TomfAdIR6IOiFxM22ZXn == null;
		}
	}

	private UIDocument Pr0jb9aQVsL;

	private Document n0njbx7BjcW;

	private ExportEtabsHandler axTjbm0r3W7;

	private ExternalEvent H7FjbjsWRgB;

	private ObservableCollection<EtabsTargetItem> CFtjbNyPis6 = new ObservableCollection<EtabsTargetItem>();

	private EtabsTargetItem LvYjbc4P0Sv;

	private string agvjbT0hlyS = "Chưa chọn";

	private string BWvjb3pRPdh = "";

	private string tR0jbZsb73e = "OAPI: Sẵn sàng";

	private bool av7jbPXQL4M;

	private string Yw8jbR4fck4;

	private bool pSNjbJcAlZL;

	private bool gBmjbDF2mIc;

	private double h5yjbb3QSZ9;

	private double NsljbvxtHTU;

	private double wyYjbBKwue7;

	private double ukcjbGZJdI5;

	private double k2yjbhEZ16T;

	private double rLljbwiueKT;

	private double gQZjbQOiKBA;

	private double Fpwjb6lFYfb;

	private double gLpjbrXD8AF;

	private double NbUjbXMSQJo;

	private string Xnajb0W3kxV = "";

	private string Auvjb2v9foU = "ΔX = 0.000m, ΔY = 0.000m, ΔZ = 0.000m";

	private string UWUjbfR8yMC = "Gốc mặc định (0, 0, 0)";

	private bool KMcjbIvBgYk;

	private ObservableCollection<MaterialMappingItem> fE6jbyUIWAc = new ObservableCollection<MaterialMappingItem>();

	private List<string> WbKjbSXUEDj = new List<string>();

	private List<string> WhkjbWx3Y7V = new List<string>();

	private bool TyEjb8SCwdE;

	private EtabsExportData jspjb5jOyVW;

	private bool w6Rjbu8oPac;

	private int f6xjb18pJfM;

	private int cqJjb7O74QG;

	private int vuTjbO53q2t;

	private int Gxfjbqy8Uvp;

	private int lMyjbgLSLHr;

	private int Vq2jbar58mc;

	private int e5OjbKldTqc;

	private int vMUjbEMgBqW;

	private int KQsjb4fLS2Q;

	private int W8fjboeCO8f;

	private string x4SjbkpkJqH;

	private ObservableCollection<string> PS2jbAUqAnM = new ObservableCollection<string>();

	private string CbSjbFXXb5c;

	private StatusType uGVjbYZ2lyS;

	private bool fwqjbdxPodD;

	[CompilerGenerated]
	private readonly ICommand aFBjbpfviTR;

	[CompilerGenerated]
	private readonly ICommand ONKjbttHiQh;

	[CompilerGenerated]
	private readonly ICommand tpUjbzl7h05;

	[CompilerGenerated]
	private readonly ICommand HSLjvV36Ush;

	[CompilerGenerated]
	private readonly ICommand EjWjvnvucQF;

	[CompilerGenerated]
	private readonly ICommand zlVjvscQJrP;

	[CompilerGenerated]
	private readonly ICommand zrSjvHL0qtw;

	[CompilerGenerated]
	private readonly ICommand YSYjvUpHYB8;

	[CompilerGenerated]
	private readonly ICommand KWmjvLYlEyr;

	[CompilerGenerated]
	private readonly ICommand HeLjvCN9Coe;

	[CompilerGenerated]
	private readonly ICommand ahGjviIT50l;

	[CompilerGenerated]
	private readonly ICommand WhCjvePN3iM;

	[CompilerGenerated]
	private readonly ICommand lk7jvlkavce;

	[CompilerGenerated]
	private readonly ICommand AkijvMCeFgW;

	[CompilerGenerated]
	private Action srnjv95eJKb;

	[CompilerGenerated]
	private Action lvTjvxMEjGe;

	[CompilerGenerated]
	private Action IQajvmyp7Km;

	internal static object p1ifel6IBdup2kLiFmUh;

	public ObservableCollection<EtabsTargetItem> TargetList
	{
		get
		{
			return CFtjbNyPis6;
		}
		set
		{
			CFtjbNyPis6 = value;
			OnPropertyChanged("TargetList");
		}
	}

	public EtabsTargetItem SelectedTarget
	{
		get
		{
			return LvYjbc4P0Sv;
		}
		set
		{
			if (LvYjbc4P0Sv != value)
			{
				LvYjbc4P0Sv = value;
				OnPropertyChanged("SelectedTarget");
				ysQjDEEmv2D();
			}
		}
	}

	public string TargetModeText
	{
		get
		{
			return agvjbT0hlyS;
		}
		set
		{
			agvjbT0hlyS = value;
			OnPropertyChanged("TargetModeText");
		}
	}

	public string TargetFileText
	{
		get
		{
			return BWvjb3pRPdh;
		}
		set
		{
			BWvjb3pRPdh = value;
			OnPropertyChanged("TargetFileText");
		}
	}

	public string OapiStatusText
	{
		get
		{
			return tR0jbZsb73e;
		}
		set
		{
			tR0jbZsb73e = value;
			OnPropertyChanged("OapiStatusText");
		}
	}

	public bool IsTargetConnected
	{
		get
		{
			return av7jbPXQL4M;
		}
		set
		{
			av7jbPXQL4M = value;
			OnPropertyChanged("IsTargetConnected");
		}
	}

	public string LogFileName => Path.GetFileName(EtabsModelExporter.bsUjJzR3kfO());

	public string LogFilePath => EtabsModelExporter.bsUjJzR3kfO();

	public string EtabsPath
	{
		get
		{
			return Yw8jbR4fck4;
		}
		set
		{
			Yw8jbR4fck4 = value;
			OnPropertyChanged("EtabsPath");
		}
	}

	public bool IsAppendMode
	{
		get
		{
			return pSNjbJcAlZL;
		}
		set
		{
			if (pSNjbJcAlZL != value)
			{
				pSNjbJcAlZL = value;
				OnPropertyChanged("IsAppendMode");
				OnPropertyChanged("IsNewModelMode");
				gUEjD8elt05();
			}
		}
	}

	public bool IsNewModelMode
	{
		get
		{
			return !pSNjbJcAlZL;
		}
		set
		{
			if (pSNjbJcAlZL == value)
			{
				pSNjbJcAlZL = !value;
				OnPropertyChanged("IsNewModelMode");
				OnPropertyChanged("IsAppendMode");
				gUEjD8elt05();
			}
		}
	}

	public bool IsSelectionScope
	{
		get
		{
			return gBmjbDF2mIc;
		}
		set
		{
			if (gBmjbDF2mIc != value)
			{
				gBmjbDF2mIc = value;
				OnPropertyChanged("IsSelectionScope");
				OnPropertyChanged("IsAllScope");
			}
		}
	}

	public bool IsAllScope
	{
		get
		{
			return !gBmjbDF2mIc;
		}
		set
		{
			if (gBmjbDF2mIc == value)
			{
				gBmjbDF2mIc = !value;
				OnPropertyChanged("IsAllScope");
				OnPropertyChanged("IsSelectionScope");
			}
		}
	}

	public double RevitOriginX
	{
		get
		{
			return ukcjbGZJdI5;
		}
		set
		{
			ukcjbGZJdI5 = value;
			OnPropertyChanged("RevitOriginX");
			pkCjDWwJrlD();
		}
	}

	public double RevitOriginY
	{
		get
		{
			return k2yjbhEZ16T;
		}
		set
		{
			k2yjbhEZ16T = value;
			OnPropertyChanged("RevitOriginY");
			pkCjDWwJrlD();
		}
	}

	public double RevitOriginZ
	{
		get
		{
			return rLljbwiueKT;
		}
		set
		{
			rLljbwiueKT = value;
			OnPropertyChanged("RevitOriginZ");
			pkCjDWwJrlD();
		}
	}

	public double EtabsTargetX
	{
		get
		{
			return gQZjbQOiKBA;
		}
		set
		{
			gQZjbQOiKBA = value;
			OnPropertyChanged("EtabsTargetX");
			pkCjDWwJrlD();
		}
	}

	public double EtabsTargetY
	{
		get
		{
			return Fpwjb6lFYfb;
		}
		set
		{
			Fpwjb6lFYfb = value;
			OnPropertyChanged("EtabsTargetY");
			pkCjDWwJrlD();
		}
	}

	public double EtabsTargetZ
	{
		get
		{
			return gLpjbrXD8AF;
		}
		set
		{
			gLpjbrXD8AF = value;
			OnPropertyChanged("EtabsTargetZ");
			pkCjDWwJrlD();
		}
	}

	public double RotationAngle
	{
		get
		{
			return NbUjbXMSQJo;
		}
		set
		{
			NbUjbXMSQJo = value;
			OnPropertyChanged("RotationAngle");
		}
	}

	public string SelectedPointName
	{
		get
		{
			return Xnajb0W3kxV;
		}
		set
		{
			Xnajb0W3kxV = value;
			OnPropertyChanged("SelectedPointName");
		}
	}

	public string DeltaDisplay
	{
		get
		{
			return Auvjb2v9foU;
		}
		set
		{
			Auvjb2v9foU = value;
			OnPropertyChanged("DeltaDisplay");
		}
	}

	public string OriginDisplay
	{
		get
		{
			return UWUjbfR8yMC;
		}
		set
		{
			UWUjbfR8yMC = value;
			OnPropertyChanged("OriginDisplay");
		}
	}

	public bool HasCustomOrigin
	{
		get
		{
			return KMcjbIvBgYk;
		}
		set
		{
			KMcjbIvBgYk = value;
			OnPropertyChanged("HasCustomOrigin");
		}
	}

	public ObservableCollection<MaterialMappingItem> MaterialMappings
	{
		get
		{
			return fE6jbyUIWAc;
		}
		set
		{
			fE6jbyUIWAc = value;
			OnPropertyChanged("MaterialMappings");
		}
	}

	public List<string> EtabsMaterialNames
	{
		get
		{
			return WbKjbSXUEDj;
		}
		set
		{
			WbKjbSXUEDj = value;
			OnPropertyChanged("EtabsMaterialNames");
		}
	}

	public List<string> RevitMaterialNames
	{
		get
		{
			return WhkjbWx3Y7V;
		}
		set
		{
			WhkjbWx3Y7V = value;
			OnPropertyChanged("RevitMaterialNames");
		}
	}

	public bool HasEtabsMaterials
	{
		get
		{
			return TyEjb8SCwdE;
		}
		set
		{
			TyEjb8SCwdE = value;
			OnPropertyChanged("HasEtabsMaterials");
		}
	}

	public EtabsExportData ExportData
	{
		get
		{
			return jspjb5jOyVW;
		}
		set
		{
			jspjb5jOyVW = value;
			OnPropertyChanged("ExportData");
			RcUjbldBge9();
		}
	}

	public bool IsDataCollected
	{
		get
		{
			return w6Rjbu8oPac;
		}
		set
		{
			w6Rjbu8oPac = value;
			OnPropertyChanged("IsDataCollected");
		}
	}

	public int GridCount
	{
		get
		{
			return f6xjb18pJfM;
		}
		set
		{
			f6xjb18pJfM = value;
			OnPropertyChanged("GridCount");
		}
	}

	public int StoryCount
	{
		get
		{
			return cqJjb7O74QG;
		}
		set
		{
			cqJjb7O74QG = value;
			OnPropertyChanged("StoryCount");
		}
	}

	public int MaterialCount
	{
		get
		{
			return vuTjbO53q2t;
		}
		set
		{
			vuTjbO53q2t = value;
			OnPropertyChanged("MaterialCount");
		}
	}

	public int FrameSectionCount
	{
		get
		{
			return Gxfjbqy8Uvp;
		}
		set
		{
			Gxfjbqy8Uvp = value;
			OnPropertyChanged("FrameSectionCount");
		}
	}

	public int AreaSectionCount
	{
		get
		{
			return lMyjbgLSLHr;
		}
		set
		{
			lMyjbgLSLHr = value;
			OnPropertyChanged("AreaSectionCount");
		}
	}

	public int FrameCount
	{
		get
		{
			return Vq2jbar58mc;
		}
		set
		{
			Vq2jbar58mc = value;
			OnPropertyChanged("FrameCount");
		}
	}

	public int AreaCount
	{
		get
		{
			return e5OjbKldTqc;
		}
		set
		{
			e5OjbKldTqc = value;
			OnPropertyChanged("AreaCount");
		}
	}

	public int LoadCaseCount
	{
		get
		{
			return vMUjbEMgBqW;
		}
		set
		{
			vMUjbEMgBqW = value;
			OnPropertyChanged("LoadCaseCount");
		}
	}

	public int LoadComboCount
	{
		get
		{
			return KQsjb4fLS2Q;
		}
		set
		{
			KQsjb4fLS2Q = value;
			OnPropertyChanged("LoadComboCount");
		}
	}

	public int LoadAssignCount
	{
		get
		{
			return W8fjboeCO8f;
		}
		set
		{
			W8fjboeCO8f = value;
			OnPropertyChanged("LoadAssignCount");
		}
	}

	public string SelectedSelfWeightCaseName
	{
		get
		{
			return x4SjbkpkJqH;
		}
		set
		{
			if (x4SjbkpkJqH != value)
			{
				x4SjbkpkJqH = value;
				OnPropertyChanged("SelectedSelfWeightCaseName");
				FXPjD5Fouqr();
			}
		}
	}

	public ObservableCollection<string> AvailableLoadCaseNames
	{
		get
		{
			return PS2jbAUqAnM;
		}
		set
		{
			PS2jbAUqAnM = value;
			OnPropertyChanged("AvailableLoadCaseNames");
		}
	}

	public string StatusText
	{
		get
		{
			return CbSjbFXXb5c;
		}
		set
		{
			CbSjbFXXb5c = value;
			OnPropertyChanged("StatusText");
		}
	}

	public StatusType CurrentStatusType
	{
		get
		{
			return uGVjbYZ2lyS;
		}
		set
		{
			uGVjbYZ2lyS = value;
			OnPropertyChanged("CurrentStatusType");
		}
	}

	public bool IsProcessing
	{
		get
		{
			return fwqjbdxPodD;
		}
		set
		{
			fwqjbdxPodD = value;
			OnPropertyChanged("IsProcessing");
		}
	}

	public ICommand CollectDataCommand
	{
		[CompilerGenerated]
		get
		{
			return aFBjbpfviTR;
		}
	}

	public ICommand ExportCommand
	{
		[CompilerGenerated]
		get
		{
			return ONKjbttHiQh;
		}
	}

	public ICommand BrowseEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return tpUjbzl7h05;
		}
	}

	public ICommand RescanTargetsCommand
	{
		[CompilerGenerated]
		get
		{
			return HSLjvV36Ush;
		}
	}

	public ICommand OpenLogFileCommand
	{
		[CompilerGenerated]
		get
		{
			return EjWjvnvucQF;
		}
	}

	public ICommand CopyLogCommand
	{
		[CompilerGenerated]
		get
		{
			return zlVjvscQJrP;
		}
	}

	public ICommand PickOriginCommand
	{
		[CompilerGenerated]
		get
		{
			return zrSjvHL0qtw;
		}
	}

	public ICommand PickAnalyticalNodeCommand
	{
		[CompilerGenerated]
		get
		{
			return YSYjvUpHYB8;
		}
	}

	public ICommand PickPlanPointCommand
	{
		[CompilerGenerated]
		get
		{
			return KWmjvLYlEyr;
		}
	}

	public ICommand ResetOriginCommand
	{
		[CompilerGenerated]
		get
		{
			return HeLjvCN9Coe;
		}
	}

	public ICommand CopyXGridsCommand
	{
		[CompilerGenerated]
		get
		{
			return ahGjviIT50l;
		}
	}

	public ICommand CopyYGridsCommand
	{
		[CompilerGenerated]
		get
		{
			return WhCjvePN3iM;
		}
	}

	public ICommand LoadEtabsMaterialsCommand
	{
		[CompilerGenerated]
		get
		{
			return lk7jvlkavce;
		}
	}

	public ICommand GetEtabsJointCommand
	{
		[CompilerGenerated]
		get
		{
			return AkijvMCeFgW;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return srnjv95eJKb;
		}
		[CompilerGenerated]
		set
		{
			srnjv95eJKb = value;
		}
	}

	public Action HideAction
	{
		[CompilerGenerated]
		get
		{
			return lvTjvxMEjGe;
		}
		[CompilerGenerated]
		set
		{
			lvTjvxMEjGe = value;
		}
	}

	public Action ShowWindowAction
	{
		[CompilerGenerated]
		get
		{
			return IQajvmyp7Km;
		}
		[CompilerGenerated]
		set
		{
			IQajvmyp7Km = value;
		}
	}

	public ExportEtabsViewModel(UIDocument uidocument_1)
	{
		Pr0jb9aQVsL = uidocument_1 ?? throw new System.ArgumentNullException("uiDoc");
		n0njbx7BjcW = uidocument_1.Document;
		axTjbm0r3W7 = new ExportEtabsHandler(this);
		H7FjbjsWRgB = ExternalEvent.Create(axTjbm0r3W7);
		Yw8jbR4fck4 = Path.Combine("C:\\Program Files\\Computers and Structures\\ETABS 22", "ETABS.exe");
		WbKjbSXUEDj = new List<string>
		{
			"(Không map)", "B20", "B22.5", "B25", "B30", "CB240-T", "CB300-T", "CB300-V", "CB400-V", "CB500-V",
			"CB600-V"
		};
		TyEjb8SCwdE = true;
		aFBjbpfviTR = new RelayCommand(GDvjD12Stg8);
		ONKjbttHiQh = new RelayCommand(kbojDqyM3tk, wBWjDOuhggr);
		tpUjbzl7h05 = new RelayCommand(QJ3jDoBgdTW);
		HSLjvV36Ush = new RelayCommand(mrTjD4d2JFi);
		EjWjvnvucQF = new RelayCommand(uqFjDkkFvhN);
		zlVjvscQJrP = new RelayCommand(AIbjDAIWgHZ);
		zrSjvHL0qtw = new RelayCommand(QjUjDFDVR3o);
		YSYjvUpHYB8 = new RelayCommand(QjUjDFDVR3o);
		KWmjvLYlEyr = new RelayCommand(Aq1jDYKpJvR);
		HeLjvCN9Coe = new RelayCommand(BlyjDzVY7It);
		ahGjviIT50l = new RelayCommand(kMAjbnUVsRt);
		WhCjvePN3iM = new RelayCommand(Ke6jbsuuInO);
		lk7jvlkavce = new RelayCommand(KH8jbUqoIJ2);
		AkijvMCeFgW = new RelayCommand(aNLjbVYx8SB);
		N0MjDaY71To();
		CbSjbFXXb5c = "Nhấn \"Thu thập\" để đọc dữ liệu từ mô hình";
		uGVjbYZ2lyS = StatusType.Info;
		w6Rjbu8oPac = false;
		UWUjbfR8yMC = "Gốc mặc định (0, 0, 0)";
	}

	private void pkCjDWwJrlD()
	{
		double value = Math.Round(EtabsTargetX - RevitOriginX, 4);
		double value2 = Math.Round(EtabsTargetY - RevitOriginY, 4);
		double value3 = Math.Round(EtabsTargetZ - RevitOriginZ, 4);
		DeltaDisplay = $"ΔX = {value:0.000}m, ΔY = {value2:0.000}m, ΔZ = {value3:0.000}m";
	}

	private void gUEjD8elt05()
	{
		if (IsAppendMode && SelectedTarget != null && !SelectedTarget.IsRunning)
		{
			EtabsTargetItem etabsTargetItem2 = TargetList.FirstOrDefault((EtabsTargetItem t) => t.IsRunning);
			if (etabsTargetItem2 != null)
			{
				SelectedTarget = etabsTargetItem2;
			}
		}
	}

	private void FXPjD5Fouqr()
	{
		if (ExportData?.LoadCases == null)
		{
			return;
		}
		foreach (EtabsLoadCaseInfo loadCase in ExportData.LoadCases)
		{
			if (string.Equals(loadCase.Name, x4SjbkpkJqH, StringComparison.OrdinalIgnoreCase))
			{
				loadCase.SelfWeightMultiplier = 1.0;
			}
			else
			{
				loadCase.SelfWeightMultiplier = 0.0;
			}
		}
	}

	public void DGqjDuZmeib(string string_9, StatusType statusType_1 = StatusType.Info)
	{
		CurrentStatusType = statusType_1;
		StatusText = statusType_1 switch
		{
			StatusType.Success => "✅", 
			StatusType.Error => "❌", 
			StatusType.Warning => "⚠", 
			_ => "ℹ", 
		} + " " + string_9;
	}

	private void GDvjD12Stg8(object object_2)
	{
		IsProcessing = true;
		DGqjDuZmeib("Đang thu thập dữ liệu từ mô hình...");
		axTjbm0r3W7.Request = ExportEtabsRequestId.CollectData;
		H7FjbjsWRgB.Raise();
	}

	public void eQZjD7arh9y(UIDocument uidocument_1)
	{
		try
		{
			Pr0jb9aQVsL = uidocument_1;
			n0njbx7BjcW = uidocument_1.Document;
			EtabsCollector etabsCollector = new EtabsCollector(n0njbx7BjcW);
			bool bool_ = HasCustomOrigin || IsAppendMode || !(Math.Abs(RotationAngle) <= 0.001) || Math.Abs(EtabsTargetX) > 0.001 || Math.Abs(EtabsTargetY) > 0.001 || Math.Abs(EtabsTargetZ) > 0.001;
			double double_ = (HasCustomOrigin ? wyYjbBKwue7 : ProjectElevationHelper.Oq0nth7DVaj(n0njbx7BjcW));
			etabsCollector.S9cjRF0uW8l(h5yjbb3QSZ9, NsljbvxtHTU, double_, EtabsTargetX, EtabsTargetY, EtabsTargetZ, RotationAngle, bool_);
			ICollection<ElementId> collection = null;
			if (IsSelectionScope)
			{
				collection = Pr0jb9aQVsL.Selection.GetElementIds();
				if (collection == null || collection.Count == 0)
				{
					DGqjDuZmeib("Chưa chọn đối tượng nào trong Revit! Đang thu thập toàn bộ mô hình.", StatusType.Warning);
					collection = null;
				}
			}
			ExportData = etabsCollector.hBAjRpcMReJ(collection);
			AvailableLoadCaseNames.Clear();
			object obj;
			if (ExportData?.LoadCases != null)
			{
				foreach (EtabsLoadCaseInfo loadCase in ExportData.LoadCases)
				{
					AvailableLoadCaseNames.Add(loadCase.Name);
				}
				EtabsLoadCaseInfo etabsLoadCaseInfo = ExportData.LoadCases.FirstOrDefault((EtabsLoadCaseInfo c) => c.SelfWeightMultiplier > 0.01);
				if (etabsLoadCaseInfo != null)
				{
					x4SjbkpkJqH = etabsLoadCaseInfo.Name;
					goto IL_012e;
				}
				EtabsLoadCaseInfo etabsLoadCaseInfo2 = ExportData.LoadCases.FirstOrDefault((EtabsLoadCaseInfo c) => c.LoadType == "Dead");
				if (etabsLoadCaseInfo2 == null)
				{
					obj = null;
				}
				else
				{
					obj = etabsLoadCaseInfo2.Name;
					if (obj != null)
					{
						goto IL_023f;
					}
				}
				obj = ExportData.LoadCases.FirstOrDefault()?.Name;
				goto IL_023f;
			}
			goto IL_0283;
			IL_012e:
			OnPropertyChanged("SelectedSelfWeightCaseName");
			goto IL_0283;
			IL_0283:
			RevitMaterialNames = etabsCollector.XHejJCHW5uO();
			IsDataCollected = true;
			A0kjbL38aQs();
			xw4jbiuDT6k();
			DGqjDuZmeib($"Thu thập xong: {FrameCount} Frames, {AreaCount} Areas, {MaterialCount} VL, {GridCount} Lưới, {StoryCount} Tầng, {LoadAssignCount} Tải", StatusType.Success);
			return;
			IL_023f:
			x4SjbkpkJqH = (string)obj;
			if (!string.IsNullOrEmpty(x4SjbkpkJqH))
			{
				FXPjD5Fouqr();
			}
			goto IL_012e;
		}
		catch (Exception ex)
		{
			DGqjDuZmeib("Lỗi thu thập: " + ex.Message, StatusType.Error);
		}
		finally
		{
			IsProcessing = false;
		}
	}

	private bool wBWjDOuhggr(object object_2)
	{
		if (IsDataCollected)
		{
			return ExportData != null;
		}
		return false;
	}

	private void kbojDqyM3tk(object object_2)
	{
		if (SelectedTarget != null)
		{
			if (!IsAppendMode || SelectedTarget.IsRunning)
			{
				if (SelectedTarget.IsRunning || File.Exists(EtabsPath))
				{
					List<MaterialMappingItem> list = MaterialMappings.Where((MaterialMappingItem m) => m.IsMissingInRevit && (string.IsNullOrEmpty(m.EtabsMaterialName) || m.EtabsMaterialName == "(Không map)")).ToList();
					if (list.Count > 0)
					{
						string text = string.Join("\n", list.Select((MaterialMappingItem m) => "  • " + m.RevitMaterialName + "  →  " + m.UsedBySections));
						if (MessageBox.Show("Các tiết diện sau CHƯA ĐƯỢC GÁN VẬT LIỆU trong Revit và cũng chưa được map sang vật liệu ETABS:\n\n" + text + "\n\nNếu tiếp tục, ETABS sẽ không tạo được các tiết diện này. Phần tử sẽ nhận tiết diện \"None\" và TẢI TRỌNG GÁN LÊN CHÚNG SẼ BỊ MẤT.\n\nKhuyến nghị: gán Structural Material trong Revit, hoặc chọn vật liệu ETABS ở tab \"Vật liệu\".\n\nVẫn tiếp tục xuất?", "Thiếu vật liệu cho tiết diện", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
						{
							return;
						}
					}
					string text2 = ((!IsAppendMode) ? "XUẤT MÔ HÌNH sang ETABS" : "GHÉP NỐI vào ETABS đang mở");
					string value = (SelectedTarget.IsRunning ? $"gắn vào ETABS đang mở (PID {SelectedTarget.Pid})" : ("khởi động ETABS mới (" + SelectedTarget.Version + ")"));
					string value2 = ((!IsAppendMode) ? "" : $"\n• Vị trí ghép: Mốc ETABS (X={EtabsTargetX:0.000}, Y={EtabsTargetY:0.000}, Z={EtabsTargetZ:0.000}) - Góc xoay: {RotationAngle}°");
					if (MessageBox.Show($"{text2} [{value}]:\n\n• {FrameCount} Frames, {AreaCount} Areas\n• {MaterialCount} VL, {FrameSectionCount} TD Frame, {AreaSectionCount} TD Area\n• {GridCount} lưới, {StoryCount} tầng\n• {LoadCaseCount} TH tải, {LoadComboCount} TH tải{value2}\n\n" + "Tiếp tục?", text2, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
					{
						IsProcessing = true;
						DGqjDuZmeib("Đang kết nối ETABS và xuất mô hình...");
						axTjbm0r3W7.Request = ExportEtabsRequestId.Export;
						H7FjbjsWRgB.Raise();
					}
				}
				else
				{
					DGqjDuZmeib("Không tìm thấy ETABS tại: " + EtabsPath, StatusType.Error);
				}
			}
			else
			{
				DGqjDuZmeib("Chế độ ghép nối yêu cầu một phiên bản ETABS đang mở!", StatusType.Error);
				MessageBox.Show("Chế độ ghép nối (Append Mode) yêu cầu phải có một phiên bản ETABS đang mở.\n\nVui lòng mở file ETABS hoặc chọn một tiến trình ETABS đang chạy trong danh sách.", "Yêu cầu ETABS đang mở", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		else
		{
			DGqjDuZmeib("Vui lòng chọn mục tiêu ETABS cần xuất!", StatusType.Error);
		}
	}

	public void ifLjDg37DZC(UIDocument uidocument_1)
	{
		try
		{
			Pr0jb9aQVsL = uidocument_1;
			n0njbx7BjcW = uidocument_1.Document;
			Dictionary<string, string> dictionary = saIjbeBjEUI();
			if (dictionary.Count > 0)
			{
				foreach (EtabsMaterialInfo material in ExportData.Materials)
				{
					if (dictionary.TryGetValue(material.Name, out var value))
					{
						material.Name = value;
					}
				}
				foreach (EtabsSectionInfo frameSection in ExportData.FrameSections)
				{
					if (dictionary.TryGetValue(frameSection.MaterialName, out var value2))
					{
						frameSection.MaterialName = value2;
					}
				}
				foreach (EtabsAreaSectionInfo areaSection in ExportData.AreaSections)
				{
					if (dictionary.TryGetValue(areaSection.MaterialName, out var value3))
					{
						areaSection.MaterialName = value3;
					}
				}
			}
			int int_ = ((SelectedTarget != null && SelectedTarget.IsRunning) ? SelectedTarget.Pid : 0);
			EtabsModelExporter etabsModelExporter = new EtabsModelExporter(EtabsPath, int_);
			EtabsExportResult etabsExportResult = etabsModelExporter.Export(ExportData, IsAppendMode);
			if (etabsExportResult.Success)
			{
				string text = $"{etabsExportResult.FrameCount} Frames, {etabsExportResult.AreaCount} Areas, {etabsExportResult.MaterialCount} VL, {etabsExportResult.GridCount} Lưới, {etabsExportResult.StoryCount} Tầng, {etabsExportResult.LoadAssignCount} Tải";
				if (etabsExportResult.Warnings.Count <= 0)
				{
					DGqjDuZmeib("Xuất thành công: " + text, StatusType.Success);
				}
				else
				{
					DGqjDuZmeib($"Xuất xong ({text}) — {etabsExportResult.Warnings.Count} cảnh báo", StatusType.Warning);
				}
				List<string> list = etabsExportResult.Warnings.Where((string w) => w.IndexOf("khong co trong model", StringComparison.OrdinalIgnoreCase) >= 0).ToList();
				if (list.Count > 0)
				{
					MessageBox.Show("Sơ đồ tính sàn chưa được gán vật liệu, nên ETABS không tạo được tiết diện sàn.\nHậu quả: các tấm sàn nhận tiết diện \"None\" và TẢI SÀN KHÔNG ĐƯỢC GÁN.\n\nCách khắc phục: trong Revit, chọn sơ đồ tính sàn (Analytical Panel) và gán Structural Material, sau đó xuất lại.\n\nChi tiết:\n  • " + string.Join("\n  • ", list), "Thiếu vật liệu cho sàn", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				if (!IsAppendMode)
				{
					SaveFileDialog saveFileDialog = new SaveFileDialog
					{
						Title = "Lưu file ETABS",
						Filter = "ETABS Database (*.edb)|*.edb",
						FileName = Path.GetFileNameWithoutExtension(n0njbx7BjcW.Title) + "_ETABS.edb",
						InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
					};
					if (saveFileDialog.ShowDialog() == true)
					{
						if (!etabsModelExporter.hNnjDVry4BQ(saveFileDialog.FileName))
						{
							DGqjDuZmeib("Lưu file thất bại!", StatusType.Error);
						}
						else
						{
							DGqjDuZmeib("Đã lưu: " + Path.GetFileName(saveFileDialog.FileName), StatusType.Success);
						}
					}
				}
				else
				{
					DGqjDuZmeib($"Đã ghép thành công vào ETABS đang mở: {etabsExportResult.FrameCount} Frames, {etabsExportResult.AreaCount} Areas!", StatusType.Success);
				}
			}
			else
			{
				string text2 = string.Join("; ", etabsExportResult.Errors.Take(3));
				DGqjDuZmeib("Xuất thất bại: " + text2, StatusType.Error);
			}
		}
		catch (Exception ex)
		{
			DGqjDuZmeib("Lỗi export: " + ex.Message, StatusType.Error);
		}
		finally
		{
			IsProcessing = false;
		}
	}

	public void N0MjDaY71To()
	{
		ObservableCollection<EtabsTargetItem> observableCollection = new ObservableCollection<EtabsTargetItem>();
		try
		{
			Process[] processesByName = Process.GetProcessesByName("ETABS");
			foreach (Process process in processesByName)
			{
				try
				{
					int id = process.Id;
					string mainWindowTitle = process.MainWindowTitle;
					string executablePath = "";
					try
					{
						ProcessModule? mainModule = process.MainModule;
						object obj;
						if (mainModule != null)
						{
							obj = mainModule.FileName;
							if (obj != null)
							{
								goto IL_0053;
							}
						}
						else
						{
							obj = null;
						}
						obj = "";
						goto IL_0053;
						IL_0053:
						executablePath = (string)obj;
					}
					catch
					{
					}
					string text = "";
					string text2 = "ETABS";
					if (!string.IsNullOrWhiteSpace(mainWindowTitle))
					{
						int num = mainWindowTitle.IndexOf('[');
						int num2 = mainWindowTitle.LastIndexOf(']');
						if (num >= 0 && num2 > num)
						{
							text = mainWindowTitle.Substring(num + 1, num2 - num - 1).Trim();
						}
						if (!mainWindowTitle.Contains("22"))
						{
							if (!mainWindowTitle.Contains("21"))
							{
								if (mainWindowTitle.Contains("20"))
								{
									text2 = "v20";
								}
								else if (mainWindowTitle.Contains("19"))
								{
									text2 = "v19";
								}
								else if (mainWindowTitle.Contains("18"))
								{
									text2 = "v18";
								}
								else if (mainWindowTitle.Contains("17"))
								{
									text2 = "v17";
								}
							}
							else
							{
								text2 = "v21";
							}
						}
						else
						{
							text2 = "v22";
						}
					}
					if (string.IsNullOrEmpty(text))
					{
						text = "(Mô hình đang mở)";
					}
					string fileName = Path.GetFileName(text);
					observableCollection.Add(new EtabsTargetItem
					{
						Kind = EtabsTargetKind.RunningInstance,
						Pid = id,
						ExecutablePath = executablePath,
						Version = text2,
						ModelTitle = fileName,
						DisplayName = $"\ud83d\udfe2 ETABS {text2} (PID {id}) - {fileName}"
					});
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		var array = new[]
		{
			new
			{
				Ver = "v22",
				Path = "C:\\Program Files\\Computers and Structures\\ETABS 22\\ETABS.exe"
			},
			new
			{
				Ver = "v21",
				Path = "C:\\Program Files\\Computers and Structures\\ETABS 21\\ETABS.exe"
			},
			new
			{
				Ver = "v20",
				Path = "C:\\Program Files\\Computers and Structures\\ETABS 20\\ETABS.exe"
			},
			new
			{
				Ver = "v19",
				Path = "C:\\Program Files\\Computers and Structures\\ETABS 19\\ETABS.exe"
			},
			new
			{
				Ver = "v18",
				Path = "C:\\Program Files\\Computers and Structures\\ETABS 18\\ETABS.exe"
			},
			new
			{
				Ver = "v17",
				Path = "C:\\Program Files\\Computers and Structures\\ETABS 17\\ETABS.exe"
			},
			new
			{
				Ver = "v22 (D:)",
				Path = "D:\\Program Files\\Computers and Structures\\ETABS 22\\ETABS.exe"
			},
			new
			{
				Ver = "v21 (D:)",
				Path = "D:\\Program Files\\Computers and Structures\\ETABS 21\\ETABS.exe"
			}
		};
		foreach (var eU6BcTolNdA in array)
		{
			if (File.Exists(eU6BcTolNdA.Path) && !observableCollection.Any((EtabsTargetItem x) => string.Equals(x.ExecutablePath, eU6BcTolNdA.Path, StringComparison.OrdinalIgnoreCase) && !x.IsRunning))
			{
				observableCollection.Add(new EtabsTargetItem
				{
					Kind = EtabsTargetKind.InstalledVersion,
					Pid = 0,
					ExecutablePath = eU6BcTolNdA.Path,
					Version = eU6BcTolNdA.Ver,
					ModelTitle = "(Mô hình trống mới)",
					DisplayName = "\ud83c\udfe2 Khởi động ETABS " + eU6BcTolNdA.Ver + " (Chưa mở)"
				});
			}
		}
		observableCollection.Add(new EtabsTargetItem
		{
			Kind = EtabsTargetKind.BrowseCustom,
			Pid = 0,
			ExecutablePath = "",
			Version = "Tùy chỉnh",
			ModelTitle = "",
			DisplayName = "\ud83d\udcc1 Duyệt tìm ETABS.exe khác..."
		});
		TargetList = observableCollection;
		hDxjDKT9wSx();
		EtabsTargetItem etabsTargetItem2 = observableCollection.FirstOrDefault((EtabsTargetItem x) => x.IsRunning);
		if (etabsTargetItem2 != null)
		{
			SelectedTarget = etabsTargetItem2;
			return;
		}
		EtabsTargetItem etabsTargetItem3 = observableCollection.FirstOrDefault((EtabsTargetItem x) => x.Kind == EtabsTargetKind.InstalledVersion);
		if (etabsTargetItem3 == null)
		{
			SelectedTarget = observableCollection.LastOrDefault();
		}
		else
		{
			SelectedTarget = etabsTargetItem3;
		}
	}

	private void hDxjDKT9wSx()
	{
		try
		{
			using RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey("CSI.ETABS.API.ETABSObject");
			if (registryKey != null)
			{
				OapiStatusText = "OAPI: Sẵn sàng";
			}
			else
			{
				OapiStatusText = "OAPI: Chưa đăng ký (cần chạy RegisterETABS.exe)";
			}
		}
		catch
		{
			OapiStatusText = "OAPI: Sẵn sàng";
		}
	}

	private void ysQjDEEmv2D()
	{
		if (LvYjbc4P0Sv != null)
		{
			if (LvYjbc4P0Sv.Kind != EtabsTargetKind.BrowseCustom)
			{
				if (LvYjbc4P0Sv.IsRunning)
				{
					TargetModeText = $"Gắn vào ETABS đang mở (PID: {LvYjbc4P0Sv.Pid})";
					TargetFileText = ((!string.IsNullOrEmpty(LvYjbc4P0Sv.ModelTitle)) ? LvYjbc4P0Sv.ModelTitle : "(Mô hình đang mở)");
					IsTargetConnected = true;
					if (!string.IsNullOrEmpty(LvYjbc4P0Sv.ExecutablePath))
					{
						EtabsPath = LvYjbc4P0Sv.ExecutablePath;
					}
				}
				else
				{
					TargetModeText = "Khởi động ETABS mới (" + LvYjbc4P0Sv.Version + ")";
					TargetFileText = "(Mô hình trống mới)";
					IsTargetConnected = false;
					if (!string.IsNullOrEmpty(LvYjbc4P0Sv.ExecutablePath))
					{
						EtabsPath = LvYjbc4P0Sv.ExecutablePath;
					}
				}
			}
			else
			{
				QJ3jDoBgdTW(null);
			}
		}
		else
		{
			TargetModeText = "Chưa chọn";
			TargetFileText = "";
			IsTargetConnected = false;
		}
	}

	private void mrTjD4d2JFi(object object_2)
	{
		N0MjDaY71To();
		DGqjDuZmeib($"Đã quét lại mục tiêu ETABS: tìm thấy {TargetList.Count - 1} tùy chọn");
	}

	private void QJ3jDoBgdTW(object object_2)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = "Chọn ETABS.exe",
			Filter = "ETABS|ETABS.exe|Tất cả|*.*",
			InitialDirectory = ((!Directory.Exists("C:\\Program Files\\Computers and Structures\\ETABS 22")) ? "C:\\Program Files" : "C:\\Program Files\\Computers and Structures\\ETABS 22")
		};
		if (openFileDialog.ShowDialog() == true)
		{
			EtabsPath = openFileDialog.FileName;
			string fileName = Path.GetFileName(Path.GetDirectoryName(EtabsPath));
			EtabsTargetItem etabsTargetItem2 = new EtabsTargetItem
			{
				Kind = EtabsTargetKind.InstalledVersion,
				Pid = 0,
				ExecutablePath = EtabsPath,
				Version = fileName,
				ModelTitle = "(Mô hình trống mới)",
				DisplayName = "\ud83c\udfe2 Khởi động ETABS (" + fileName + ")"
			};
			int num = TargetList.IndexOf(TargetList.FirstOrDefault((EtabsTargetItem x) => x.Kind == EtabsTargetKind.BrowseCustom));
			if (num >= 0)
			{
				TargetList.Insert(num, etabsTargetItem2);
			}
			else
			{
				TargetList.Add(etabsTargetItem2);
			}
			SelectedTarget = etabsTargetItem2;
			return;
		}
		EtabsTargetItem selectedTarget = SelectedTarget;
		if (selectedTarget != null && selectedTarget.Kind == EtabsTargetKind.BrowseCustom)
		{
			SelectedTarget = TargetList.FirstOrDefault((EtabsTargetItem x) => x.Kind != EtabsTargetKind.BrowseCustom);
		}
	}

	private void uqFjDkkFvhN(object object_2)
	{
		try
		{
			string logFilePath = LogFilePath;
			if (File.Exists(logFilePath))
			{
				Process.Start(new ProcessStartInfo
				{
					FileName = logFilePath,
					UseShellExecute = true
				});
			}
			else
			{
				MessageBox.Show("Chưa có file log tại:\n" + logFilePath + "\n\nFile log sẽ tự động được ghi khi bạn chạy lệnh \"Xuất sang ETABS\".", "Thông tin Log", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			DGqjDuZmeib("Không thể mở file log: " + ex.Message, StatusType.Error);
		}
	}

	private void AIbjDAIWgHZ(object object_2)
	{
		try
		{
			string logFilePath = LogFilePath;
			if (File.Exists(logFilePath))
			{
				Clipboard.SetText(File.ReadAllText(logFilePath));
				DGqjDuZmeib("Đã copy toàn bộ nội dung file log vào Clipboard!", StatusType.Success);
			}
			else
			{
				Clipboard.SetText(logFilePath);
				DGqjDuZmeib("Đã copy đường dẫn log: " + logFilePath);
			}
		}
		catch (Exception ex)
		{
			DGqjDuZmeib("Lỗi copy log: " + ex.Message, StatusType.Error);
		}
	}

	private void QjUjDFDVR3o(object object_2)
	{
		HideAction?.Invoke();
		axTjbm0r3W7.Request = ExportEtabsRequestId.PickAnalyticalNode;
		H7FjbjsWRgB.Raise();
	}

	private void Aq1jDYKpJvR(object object_2)
	{
		HideAction?.Invoke();
		axTjbm0r3W7.Request = ExportEtabsRequestId.PickPlanPoint;
		H7FjbjsWRgB.Raise();
	}

	public void w5mjDdPdiBR(UIDocument uidocument_1)
	{
		try
		{
			Pr0jb9aQVsL = uidocument_1;
			n0njbx7BjcW = uidocument_1.Document;
			Reference reference = Pr0jb9aQVsL.Selection.PickObject(ObjectType.PointOnElement, "Click chọn một Node sơ đồ tính (hoặc điểm trên Dầm, Cột, Sàn 3D)");
			if (reference == null)
			{
				return;
			}
			XYZ globalPoint = reference.GlobalPoint;
			Element element = n0njbx7BjcW.GetElement(reference.ElementId);
			XYZ xYZ = globalPoint;
			string value = "Điểm 3D";
			if (!(element is AnalyticalMember analyticalMember))
			{
				if (!(element is AnalyticalPanel analyticalPanel))
				{
					if (!(element is FamilyInstance familyInstance))
					{
						if (element != null)
						{
							value = element.Name ?? "Đối tượng";
						}
					}
					else if (familyInstance.Location is LocationCurve locationCurve)
					{
						XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
						XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
						xYZ = ((globalPoint.DistanceTo(endPoint) > globalPoint.DistanceTo(endPoint2)) ? endPoint2 : endPoint);
						value = "Đầu mút '" + familyInstance.Name + "'";
					}
					else if (familyInstance.Location is LocationPoint locationPoint)
					{
						xYZ = new XYZ(locationPoint.Point.X, locationPoint.Point.Y, globalPoint.Z);
						value = "Cột '" + familyInstance.Name + "'";
					}
				}
				else
				{
					CurveLoop outerContour = analyticalPanel.GetOuterContour();
					XYZ xYZ2 = null;
					double num = double.MaxValue;
					if (outerContour != null)
					{
						foreach (Curve item in outerContour)
						{
							XYZ endPoint3 = item.GetEndPoint(0);
							double num2 = globalPoint.DistanceTo(endPoint3);
							if (num2 < num)
							{
								num = num2;
								xYZ2 = endPoint3;
							}
						}
					}
					if (xYZ2 != null && num < 3.28)
					{
						xYZ = xYZ2;
						value = "Đỉnh góc Panel '" + analyticalPanel.Name + "'";
					}
					else
					{
						value = "Panel '" + analyticalPanel.Name + "'";
					}
				}
			}
			else
			{
				Curve curve = analyticalMember.GetCurve();
				if (curve != null)
				{
					XYZ endPoint4 = curve.GetEndPoint(0);
					XYZ endPoint5 = curve.GetEndPoint(1);
					double num3 = globalPoint.DistanceTo(endPoint4);
					double num4 = globalPoint.DistanceTo(endPoint5);
					if (num3 <= num4)
					{
						xYZ = endPoint4;
						value = "Node 1 '" + analyticalMember.Name + "'";
					}
					else
					{
						xYZ = endPoint5;
						value = "Node 2 '" + analyticalMember.Name + "'";
					}
				}
			}
			h5yjbb3QSZ9 = xYZ.X;
			NsljbvxtHTU = xYZ.Y;
			wyYjbBKwue7 = xYZ.Z;
			HasCustomOrigin = true;
			RevitOriginX = Math.Round(xYZ.X * 0.3048, 3);
			RevitOriginY = Math.Round(xYZ.Y * 0.3048, 3);
			double revitOriginZ = RevitOriginZ;
			RevitOriginZ = Math.Round(ProjectElevationHelper.UHantQrCqfI(n0njbx7BjcW, xYZ.Z), 3);
			if (!(Math.Abs(EtabsTargetZ) >= 0.001) || Math.Abs(EtabsTargetZ - revitOriginZ) < 0.001)
			{
				EtabsTargetZ = RevitOriginZ;
			}
			OriginDisplay = $"X={RevitOriginX:0.000}m, Y={RevitOriginY:0.000}m, Z={RevitOriginZ:0.000}m ({value})";
			pkCjDWwJrlD();
			if (IsDataCollected)
			{
				IsDataCollected = false;
				DGqjDuZmeib("Mốc tọa độ đã thay đổi. Nhấn Thu thập lại.", StatusType.Warning);
				return;
			}
			DGqjDuZmeib($"Đã chọn mốc 3D ({value}): X={RevitOriginX:0.000}m, Y={RevitOriginY:0.000}m, Z={RevitOriginZ:0.000}m", StatusType.Success);
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			DGqjDuZmeib("Lỗi chọn mốc 3D: " + ex2.Message, StatusType.Error);
		}
		finally
		{
			ShowWindowAction?.Invoke();
		}
	}

	public void PYjjDpxfy7x(UIDocument uidocument_1)
	{
		try
		{
			Pr0jb9aQVsL = uidocument_1;
			n0njbx7BjcW = uidocument_1.Document;
			object obj;
			if (n0njbx7BjcW.ActiveView is ViewPlan viewPlan)
			{
				XYZ xYZ = Pr0jb9aQVsL.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections, "Chọn điểm mốc trên mặt bằng (giao trục lưới, góc cột/dầm...)");
				double double_ = ((viewPlan.GenLevel == null) ? xYZ.Z : ProjectElevationHelper.CU0ntw6GlkH(viewPlan.GenLevel));
				h5yjbb3QSZ9 = xYZ.X;
				NsljbvxtHTU = xYZ.Y;
				wyYjbBKwue7 = double_;
				HasCustomOrigin = true;
				RevitOriginX = Math.Round(xYZ.X * 0.3048, 3);
				RevitOriginY = Math.Round(xYZ.Y * 0.3048, 3);
				double revitOriginZ = RevitOriginZ;
				RevitOriginZ = Math.Round(ProjectElevationHelper.UHantQrCqfI(n0njbx7BjcW, double_), 3);
				if (!(Math.Abs(EtabsTargetZ) >= 0.001) || Math.Abs(EtabsTargetZ - revitOriginZ) < 0.001)
				{
					EtabsTargetZ = RevitOriginZ;
				}
				Level genLevel = viewPlan.GenLevel;
				if (genLevel == null)
				{
					obj = null;
				}
				else
				{
					obj = genLevel.Name;
					if (obj != null)
					{
						goto IL_0116;
					}
				}
				obj = viewPlan.Name;
				goto IL_0116;
			}
			DGqjDuZmeib("Vui lòng mở một Mặt bằng để dùng chế độ Pick điểm mặt bằng!", StatusType.Warning);
			MessageBox.Show("Chế độ 'Pick Điểm mặt bằng' yêu cầu bạn đang mở một Mặt bằng (Floor Plan hoặc Structural Plan).\n\nNếu bạn muốn chọn điểm trên View 3D, xin vui lòng dùng nút 'Pick Node Sơ đồ tính (3D)'.", "Cần mở Mặt bằng", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
			IL_0116:
			string value = (string)obj;
			OriginDisplay = $"X={RevitOriginX:0.000}m, Y={RevitOriginY:0.000}m, Z={RevitOriginZ:0.000}m ({value})";
			pkCjDWwJrlD();
			if (IsDataCollected)
			{
				IsDataCollected = false;
				DGqjDuZmeib("Mốc tọa độ đã thay đổi. Nhấn Thu thập lại.", StatusType.Warning);
				return;
			}
			DGqjDuZmeib($"Đã chọn mốc mặt bằng ({value}): X={RevitOriginX:0.000}m, Y={RevitOriginY:0.000}m, Z={RevitOriginZ:0.000}m", StatusType.Success);
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			DGqjDuZmeib("Lỗi chọn điểm mặt bằng: " + ex2.Message, StatusType.Error);
		}
		finally
		{
			ShowWindowAction?.Invoke();
		}
	}

	public void HG5jDtx6ItB(UIDocument uidocument_1)
	{
		w5mjDdPdiBR(uidocument_1);
	}

	private void BlyjDzVY7It(object object_2)
	{
		h5yjbb3QSZ9 = 0.0;
		NsljbvxtHTU = 0.0;
		wyYjbBKwue7 = 0.0;
		RevitOriginX = 0.0;
		RevitOriginY = 0.0;
		RevitOriginZ = 0.0;
		EtabsTargetX = 0.0;
		EtabsTargetY = 0.0;
		EtabsTargetZ = 0.0;
		RotationAngle = 0.0;
		SelectedPointName = "";
		HasCustomOrigin = false;
		OriginDisplay = "Gốc mặc định (0, 0, 0)";
		pkCjDWwJrlD();
		if (IsDataCollected)
		{
			IsDataCollected = false;
			DGqjDuZmeib("Mốc tọa độ đã reset. Nhấn Thu thập lại.", StatusType.Warning);
		}
	}

	private void aNLjbVYx8SB(object object_2)
	{
		try
		{
			int int_ = ((SelectedTarget != null && SelectedTarget.IsRunning) ? SelectedTarget.Pid : 0);
			if (!new EtabsModelExporter(EtabsPath, int_).SRYjDURT7b0(out var double_, out var double_2, out var double_3, out var string_, out var string_2))
			{
				DGqjDuZmeib("Không lấy được mốc ETABS: " + string_2, StatusType.Error);
				MessageBox.Show("Không thể đọc tọa độ Joint từ ETABS:\n\n" + string_2 + "\n\nHãy đảm bảo bạn đã mở ETABS và CHỌN 1 ĐIỂM (Joint/Point) trên màn hình ETABS trước khi bấm nút này.", "Thông báo ETABS", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			EtabsTargetX = double_;
			EtabsTargetY = double_2;
			EtabsTargetZ = double_3;
			SelectedPointName = string_;
			pkCjDWwJrlD();
			DGqjDuZmeib($"Đã lấy mốc từ ETABS: {string_} (X={double_:0.000}m, Y={double_2:0.000}m, Z={double_3:0.000}m)", StatusType.Success);
		}
		catch (Exception ex)
		{
			DGqjDuZmeib("Lỗi kết nối ETABS: " + ex.Message, StatusType.Error);
		}
	}

	private void kMAjbnUVsRt(object object_2)
	{
		U13jbH5CBRt("X");
	}

	private void Ke6jbsuuInO(object object_2)
	{
		U13jbH5CBRt("Y");
	}

	private void U13jbH5CBRt(string string_9)
	{
		if (ExportData?.Grids == null || ExportData.Grids.Count == 0)
		{
			DGqjDuZmeib("Chưa có dữ liệu lưới. Nhấn Thu thập trước.", StatusType.Warning);
			return;
		}
		List<EtabsGridInfo> list = (from g in ExportData.Grids
			where g.Direction == string_9
			orderby g.Coordinate
			select g).ToList();
		if (list.Count != 0)
		{
			string newValue = ".";
			try
			{
				newValue = (Registry.GetValue("HKEY_CURRENT_USER\\Control Panel\\International", "sDecimal", ".") as string) ?? ".";
			}
			catch
			{
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (EtabsGridInfo item in list)
			{
				string value = ((!(string_9 == "X")) ? "Start" : "End");
				string value2 = item.Coordinate.ToString("F4", CultureInfo.InvariantCulture).Replace(".", newValue);
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 3, stringBuilder2);
				handler.AppendFormatted(item.Name);
				handler.AppendLiteral("\t");
				handler.AppendFormatted(value2);
				handler.AppendLiteral("\tYes\t");
				handler.AppendFormatted(value);
				stringBuilder2.AppendLine(ref handler);
			}
			Clipboard.SetText(stringBuilder.ToString().TrimEnd());
			StatusText = $"Đã copy {list.Count} lưới {string_9} vào clipboard!";
		}
		else
		{
			DGqjDuZmeib("Không có lưới hướng " + string_9 + ".", StatusType.Warning);
		}
	}

	private void KH8jbUqoIJ2(object object_2)
	{
		try
		{
			IsProcessing = true;
			DGqjDuZmeib("Đang tìm ETABS đang chạy...");
			EtabsModelExporter etabsModelExporter = new EtabsModelExporter(EtabsPath);
			List<string> list = null;
			string text = "";
			list = etabsModelExporter.qopjDn3Xur6();
			if (list == null || list.Count <= 0)
			{
				DGqjDuZmeib("Không tìm thấy ETABS đang chạy. Chọn file template...");
				OpenFileDialog openFileDialog = new OpenFileDialog
				{
					Title = "Chọn file ETABS Template",
					Filter = "ETABS Database (*.edb)|*.edb",
					InitialDirectory = (Path.GetDirectoryName(EtabsPath) ?? "")
				};
				if (openFileDialog.ShowDialog() != true)
				{
					IsProcessing = false;
					DGqjDuZmeib("Đã hủy.");
					return;
				}
				DGqjDuZmeib("Đang đọc VL từ template...");
				list = etabsModelExporter.I4VjDLwHZQQ(openFileDialog.FileName);
				text = Path.GetFileName(openFileDialog.FileName);
			}
			else
			{
				text = "ETABS đang mở";
			}
			if (list == null || list.Count == 0)
			{
				DGqjDuZmeib("Không tìm thấy vật liệu!", StatusType.Warning);
				IsProcessing = false;
				return;
			}
			List<string> list2 = new List<string>
			{
				"(Không map)", "B20", "B22.5", "B25", "B30", "CB240-T", "CB300-T", "CB300-V", "CB400-V", "CB500-V",
				"CB600-V"
			};
			HashSet<string> hashSet = new HashSet<string>(list2, StringComparer.OrdinalIgnoreCase);
			foreach (string item in list)
			{
				if (!hashSet.Contains(item))
				{
					list2.Add(item);
				}
			}
			EtabsMaterialNames = list2;
			HasEtabsMaterials = true;
			xw4jbiuDT6k();
			DGqjDuZmeib($"Đã đọc {list.Count} VL từ {text}.", StatusType.Success);
			IsProcessing = false;
		}
		catch (Exception ex)
		{
			DGqjDuZmeib("Lỗi: " + ex.Message, StatusType.Error);
			IsProcessing = false;
		}
	}

	private void A0kjbL38aQs()
	{
		if (ExportData == null)
		{
			return;
		}
		if (ExportData.FrameSections != null)
		{
			foreach (EtabsSectionInfo frameSection in ExportData.FrameSections)
			{
				frameSection.PropertyChanged -= (object sender, PropertyChangedEventArgs e) =>
				{
					if (!(e.PropertyName != "MaterialName"))
					{
						string string_ = ((sender is EtabsAreaSectionInfo etabsAreaSectionInfo) ? etabsAreaSectionInfo.MaterialName : ((!(sender is EtabsSectionInfo etabsSectionInfo)) ? null : etabsSectionInfo.MaterialName));
						cHTjbCUn71H(string_);
						xw4jbiuDT6k();
						RcUjbldBge9();
					}
				};
				frameSection.PropertyChanged += (object sender, PropertyChangedEventArgs e) =>
				{
					if (!(e.PropertyName != "MaterialName"))
					{
						string string_ = ((sender is EtabsAreaSectionInfo etabsAreaSectionInfo) ? etabsAreaSectionInfo.MaterialName : ((!(sender is EtabsSectionInfo etabsSectionInfo)) ? null : etabsSectionInfo.MaterialName));
						cHTjbCUn71H(string_);
						xw4jbiuDT6k();
						RcUjbldBge9();
					}
				};
			}
		}
		if (ExportData.AreaSections == null)
		{
			return;
		}
		foreach (EtabsAreaSectionInfo areaSection in ExportData.AreaSections)
		{
			areaSection.PropertyChanged -= (object sender, PropertyChangedEventArgs e) =>
			{
				if (!(e.PropertyName != "MaterialName"))
				{
					string string_ = ((sender is EtabsAreaSectionInfo etabsAreaSectionInfo) ? etabsAreaSectionInfo.MaterialName : ((!(sender is EtabsSectionInfo etabsSectionInfo)) ? null : etabsSectionInfo.MaterialName));
					cHTjbCUn71H(string_);
					xw4jbiuDT6k();
					RcUjbldBge9();
				}
			};
			areaSection.PropertyChanged += (object sender, PropertyChangedEventArgs e) =>
			{
				if (!(e.PropertyName != "MaterialName"))
				{
					string string_ = ((sender is EtabsAreaSectionInfo etabsAreaSectionInfo) ? etabsAreaSectionInfo.MaterialName : ((!(sender is EtabsSectionInfo etabsSectionInfo)) ? null : etabsSectionInfo.MaterialName));
					cHTjbCUn71H(string_);
					xw4jbiuDT6k();
					RcUjbldBge9();
				}
			};
		}
	}

	private void cHTjbCUn71H(string string_9)
	{
		if (string.IsNullOrEmpty(string_9) || n0njbx7BjcW == null || ExportData?.Materials == null || ExportData.Materials.Any((EtabsMaterialInfo m) => string.Equals(m.Name, string_9, StringComparison.OrdinalIgnoreCase)))
		{
			return;
		}
		try
		{
			EtabsMaterialInfo etabsMaterialInfo = new EtabsCollector(n0njbx7BjcW).bT4jJiSXauk(string_9);
			if (etabsMaterialInfo != null)
			{
				ExportData.Materials.Add(etabsMaterialInfo);
			}
		}
		catch
		{
		}
	}

	private void xw4jbiuDT6k()
	{
		_003C_003Ec__DisplayClass266_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass266_0();
		MaterialMappings.Clear();
		if (ExportData?.Materials == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals7.B0VBcbyPsZ9 = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
		if (ExportData.FrameSections != null)
		{
			foreach (EtabsSectionInfo frameSection in ExportData.FrameSections)
			{
				CS_0024_003C_003E8__locals7.lxRBcJ3qQHS(frameSection.MaterialName, "Frame: " + frameSection.Name);
			}
		}
		if (ExportData.AreaSections != null)
		{
			foreach (EtabsAreaSectionInfo areaSection in ExportData.AreaSections)
			{
				CS_0024_003C_003E8__locals7.lxRBcJ3qQHS(areaSection.MaterialName, ((areaSection.ShellType == "Wall") ? "Vách" : "Sàn") + ": " + areaSection.Name);
			}
		}
		CS_0024_003C_003E8__locals7.SJABcvKUMDX = new HashSet<string>(from m in ExportData.Materials
			where !string.IsNullOrEmpty(m.Name)
			select m.Name, StringComparer.OrdinalIgnoreCase);
		foreach (var kOBBchWnREK in ExportData.Materials.Select((EtabsMaterialInfo m) => new
		{
			Name = m.Name,
			Type = m.Type,
			Missing = false
		}).Concat(from n in CS_0024_003C_003E8__locals7.B0VBcbyPsZ9.Keys
			where !CS_0024_003C_003E8__locals7.SJABcvKUMDX.Contains(n)
			select new
			{
				Name = n,
				Type = "Concrete",
				Missing = true
			}).ToList())
		{
			MaterialMappingItem materialMappingItem = new MaterialMappingItem
			{
				RevitMaterialName = kOBBchWnREK.Name,
				RevitMaterialType = kOBBchWnREK.Type,
				IsMissingInRevit = kOBBchWnREK.Missing,
				UsedBySections = (CS_0024_003C_003E8__locals7.B0VBcbyPsZ9.TryGetValue(kOBBchWnREK.Name, out var value) ? string.Join(" | ", value) : "(không tiết diện nào dùng)"),
				EtabsMaterialName = "(Không map)"
			};
			if (EtabsMaterialNames != null)
			{
				string text = EtabsMaterialNames.FirstOrDefault((string e) => string.Equals(e, kOBBchWnREK.Name, StringComparison.OrdinalIgnoreCase));
				if (text == null)
				{
					string text2 = kOBBchWnREK.Name.ToUpper();
					if (text2.Contains("B20") || text2.Contains("M250"))
					{
						string text3 = EtabsMaterialNames.FirstOrDefault((string e) => e.Equals("B20", StringComparison.OrdinalIgnoreCase));
						if (text3 != null)
						{
							materialMappingItem.EtabsMaterialName = text3;
						}
					}
					else if (!text2.Contains("B22.5") && !text2.Contains("B22,5") && !text2.Contains("M300"))
					{
						if (text2.Contains("B25") || text2.Contains("M350"))
						{
							string text4 = EtabsMaterialNames.FirstOrDefault((string e) => e.Equals("B25", StringComparison.OrdinalIgnoreCase));
							if (text4 != null)
							{
								materialMappingItem.EtabsMaterialName = text4;
							}
						}
						else if (!text2.Contains("B30") && !text2.Contains("M400"))
						{
							string text5 = EtabsMaterialNames.FirstOrDefault((string e) =>
							{
								if (!(e != "(Không map)"))
								{
									return false;
								}
								return e.IndexOf(kOBBchWnREK.Name, StringComparison.OrdinalIgnoreCase) >= 0 || kOBBchWnREK.Name.IndexOf(e, StringComparison.OrdinalIgnoreCase) >= 0;
							});
							if (text5 != null)
							{
								materialMappingItem.EtabsMaterialName = text5;
							}
						}
						else
						{
							string text6 = EtabsMaterialNames.FirstOrDefault((string e) => e.Equals("B30", StringComparison.OrdinalIgnoreCase));
							if (text6 != null)
							{
								materialMappingItem.EtabsMaterialName = text6;
							}
						}
					}
					else
					{
						string text7 = EtabsMaterialNames.FirstOrDefault((string e) => e.Equals("B22.5", StringComparison.OrdinalIgnoreCase));
						if (text7 != null)
						{
							materialMappingItem.EtabsMaterialName = text7;
						}
					}
				}
				else
				{
					materialMappingItem.EtabsMaterialName = text;
				}
			}
			MaterialMappings.Add(materialMappingItem);
		}
	}

	public Dictionary<string, string> saIjbeBjEUI()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if (MaterialMappings != null)
		{
			foreach (MaterialMappingItem materialMapping in MaterialMappings)
			{
				if (!string.IsNullOrEmpty(materialMapping.EtabsMaterialName) && materialMapping.EtabsMaterialName != "(Không map)" && !string.IsNullOrEmpty(materialMapping.RevitMaterialName))
				{
					dictionary[materialMapping.RevitMaterialName] = materialMapping.EtabsMaterialName;
				}
			}
			return dictionary;
		}
		return dictionary;
	}

	private void RcUjbldBge9()
	{
		if (ExportData == null)
		{
			MaterialCount = 0;
			StoryCount = 0;
			GridCount = 0;
			AreaSectionCount = 0;
			FrameSectionCount = 0;
			AreaCount = 0;
			FrameCount = 0;
			LoadAssignCount = 0;
			LoadComboCount = 0;
			LoadCaseCount = 0;
		}
		else
		{
			GridCount = ExportData.Grids?.Count ?? 0;
			StoryCount = ExportData.Stories?.Count ?? 0;
			MaterialCount = ExportData.Materials?.Count ?? 0;
			FrameSectionCount = ExportData.FrameSections?.Count ?? 0;
			AreaSectionCount = ExportData.AreaSections?.Count ?? 0;
			FrameCount = ExportData.Frames?.Count ?? 0;
			AreaCount = ExportData.Areas?.Count ?? 0;
			LoadCaseCount = ExportData.LoadCases?.Count ?? 0;
			LoadComboCount = ExportData.LoadCombos?.Count ?? 0;
			LoadAssignCount = ExportData.LoadAssignments?.Count ?? 0;
		}
	}

	[CompilerGenerated]
	private void h2xjbMsG1OA(object sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName != "MaterialName"))
		{
			string string_;
			if (sender is EtabsAreaSectionInfo etabsAreaSectionInfo)
			{
				string_ = etabsAreaSectionInfo.MaterialName;
			}
			else
			{
				string_ = ((!(sender is EtabsSectionInfo etabsSectionInfo)) ? null : etabsSectionInfo.MaterialName);
			}
			cHTjbCUn71H(string_);
			xw4jbiuDT6k();
			RcUjbldBge9();
		}
	}

	internal static bool TQW9T56IGUvw1inOIsaP()
	{
		return p1ifel6IBdup2kLiFmUh == null;
	}
}
