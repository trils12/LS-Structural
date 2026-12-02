using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

using Parameter = Autodesk.Revit.DB.Parameter;

public class AnalyticalWallLoadViewModel : ObservableObject, IDisposable
{
	private AnalyticalWallLoadConfig JHn9JaAZKIP;

	private object r7o9JKqkSQf;

	private object Mdv9JEccIWA;

	private object bjb9J4e0NYk;

	private object yRM9Jon6N3Y;

	private object PEl9JkwB82h;

	private object pRt9JAmbsSv;

	private object MoI9JFlxdQG;

	private double IOr9JYDLkfm;

	private bool TIg9Jd97tXt;

	private double WtX9JprguVA = 0.8;

	[CompilerGenerated]
	private ObservableCollection<AnalyticalWallLoadConfig> W1D9JtsovsZ;

	[CompilerGenerated]
	private ObservableCollection<WallLoadTargetBeamItem> KY69JzEUuip;

	[CompilerGenerated]
	private ObservableCollection<WallLoadAltWallLoadLevelItem> fk09DVg71aa;

	[CompilerGenerated]
	private ObservableCollection<RevitLinkInstance> RLs9DnYpAN2;

	[CompilerGenerated]
	private ObservableCollection<WallTypeLoadConfig> Iyp9DsOkjst;

	[CompilerGenerated]
	private ObservableCollection<WallOnBeamItem> EJg9DHf2KTn;

	private RevitLinkInstance LcZ9DUI4Lbp;

	[CompilerGenerated]
	private ObservableCollection<CadLinkItem> rHh9DLnmT2b;

	private CadLinkItem VwN9DCPmyVd;

	private bool OGo9DiAEdyo;

	private double KlM9DeWcNIE = 200.0;

	private double X6S9DlTGff9 = 300.0;

	private double ejF9DMulePD = 500.0;

	private string Aqx9D9JbBtb;

	private double Qr89DxnySxA = 2800.0;

	private double DH19Dmj3Ym7 = 300.0;

	private bool EhX9DjMwZDs = true;

	private double oVI9DNrO3SN = -200.0;

	[CompilerGenerated]
	private readonly ICommand elm9DckOvQx;

	[CompilerGenerated]
	private readonly ICommand xcF9DTSSF9Y;

	[CompilerGenerated]
	private readonly ICommand xoT9D3seyp0;

	[CompilerGenerated]
	private readonly ICommand qf59DZw8Ath;

	[CompilerGenerated]
	private readonly ICommand Rug9DPrr5nr;

	[CompilerGenerated]
	private readonly ICommand wyP9DRwlMZG;

	[CompilerGenerated]
	private readonly ICommand HmE9DJDgZHm;

	[CompilerGenerated]
	private readonly ICommand Qc59DDvcubV;

	[CompilerGenerated]
	private readonly ICommand X919DbTFy0p;

	[CompilerGenerated]
	private readonly ICommand mxC9DvTFAfs;

	[CompilerGenerated]
	private readonly ICommand oLm9DBt9Ejl;

	[CompilerGenerated]
	private readonly ICommand zbp9DGu5FKD;

	[CompilerGenerated]
	private readonly ICommand Imy9DhjcpUv;

	[CompilerGenerated]
	private readonly ICommand REO9DwjFMID;

	[CompilerGenerated]
	private readonly ICommand Bhq9DQaxbbZ;

	[CompilerGenerated]
	private readonly ICommand PEQ9D6ydAJ2;

	private readonly AnalyticalWallLoadHandler GAd9DrL6Eds;

	private readonly ExternalEvent vJC9DXYCN6T;

	private readonly UIApplication yck9D0q5iwq;

	private UIDocument jpy9D2PSHrg;

	private Document yri9Df36R6u;

	private bool Qy69DIx2y8c;

	private WallLoadTargetBeamItem D4g9DyydwR3;

	[CompilerGenerated]
	private ObservableCollection<LoadCase> O7i9DSaU53n;

	[CompilerGenerated]
	private ObservableCollection<string> oj19DWhs48u = new ObservableCollection<string>();

	private string XFF9D8X3RnY;

	private LoadCase Qms9D5npsd4;

	private bool Iiw9DuX8x81;

	private double PsE9D1NMPHl = 0.8;

	[CompilerGenerated]
	private readonly ICommand wTi9D7qOZNw;

	private static object mBkX1nQdVUIG9jhNtd6g;

	public ObservableCollection<AnalyticalWallLoadConfig> Configs
	{
		[CompilerGenerated]
		get
		{
			return W1D9JtsovsZ;
		}
		[CompilerGenerated]
		set
		{
			W1D9JtsovsZ = value;
		}
	}

	public ObservableCollection<WallLoadTargetBeamItem> TargetItems
	{
		[CompilerGenerated]
		get
		{
			return KY69JzEUuip;
		}
		[CompilerGenerated]
		set
		{
			KY69JzEUuip = value;
		}
	}

	public ObservableCollection<WallLoadAltWallLoadLevelItem> LevelItems
	{
		[CompilerGenerated]
		get
		{
			return fk09DVg71aa;
		}
		[CompilerGenerated]
		set
		{
			fk09DVg71aa = value;
		}
	}

	public ObservableCollection<RevitLinkInstance> AvailableLinks
	{
		[CompilerGenerated]
		get
		{
			return RLs9DnYpAN2;
		}
		[CompilerGenerated]
		set
		{
			RLs9DnYpAN2 = value;
		}
	}

	public ObservableCollection<WallTypeLoadConfig> WallTypeConfigs
	{
		[CompilerGenerated]
		get
		{
			return Iyp9DsOkjst;
		}
		[CompilerGenerated]
		set
		{
			Iyp9DsOkjst = value;
		}
	}

	public ObservableCollection<WallOnBeamItem> WallOnBeamItems
	{
		[CompilerGenerated]
		get
		{
			return EJg9DHf2KTn;
		}
		[CompilerGenerated]
		set
		{
			EJg9DHf2KTn = value;
		}
	}

	public RevitLinkInstance SelectedLink
	{
		get
		{
			return LcZ9DUI4Lbp;
		}
		set
		{
			LcZ9DUI4Lbp = value;
			OnPropertyChanged("SelectedLink");
		}
	}

	public ObservableCollection<CadLinkItem> AvailableCadLinks
	{
		[CompilerGenerated]
		get
		{
			return rHh9DLnmT2b;
		}
		[CompilerGenerated]
		set
		{
			rHh9DLnmT2b = value;
		}
	}

	public CadLinkItem SelectedCadLink
	{
		get
		{
			return VwN9DCPmyVd;
		}
		set
		{
			VwN9DCPmyVd = value;
			OnPropertyChanged("SelectedCadLink");
		}
	}

	public bool IsSingleCenterlineMode
	{
		get
		{
			return OGo9DiAEdyo;
		}
		set
		{
			OGo9DiAEdyo = value;
			OnPropertyChanged("IsSingleCenterlineMode");
		}
	}

	public double SingleCenterlineThicknessMm
	{
		get
		{
			return KlM9DeWcNIE;
		}
		set
		{
			KlM9DeWcNIE = value;
			OnPropertyChanged("SingleCenterlineThicknessMm");
		}
	}

	public double RemapDistanceThreshold
	{
		get
		{
			return X6S9DlTGff9;
		}
		set
		{
			X6S9DlTGff9 = value;
			OnPropertyChanged("RemapDistanceThreshold");
		}
	}

	public double MaxExtensionDistance
	{
		get
		{
			return ejF9DMulePD;
		}
		set
		{
			ejF9DMulePD = value;
			OnPropertyChanged("MaxExtensionDistance");
		}
	}

	public string LinkScanStatus
	{
		get
		{
			return Aqx9D9JbBtb;
		}
		set
		{
			Aqx9D9JbBtb = value;
			OnPropertyChanged("LinkScanStatus");
		}
	}

	public double ManualWallHeight
	{
		get
		{
			return Qr89DxnySxA;
		}
		set
		{
			Qr89DxnySxA = value;
			OnPropertyChanged("ManualWallHeight");
			rAL9JiLOqU1();
		}
	}

	public double ManualBeamHeight
	{
		get
		{
			return DH19Dmj3Ym7;
		}
		set
		{
			DH19Dmj3Ym7 = value;
			OnPropertyChanged("ManualBeamHeight");
			EIW9JH2h1Eq();
			rAL9JiLOqU1();
		}
	}

	public AnalyticalWallLoadConfig SelectedConfig
	{
		get
		{
			return JHn9JaAZKIP;
		}
		set
		{
			if (JHn9JaAZKIP != value)
			{
				JHn9JaAZKIP = value;
				OnPropertyChanged("SelectedConfig");
				if (value != null)
				{
					CurrentAreaLoad = value.GetAreaLoadTC();
					EIW9JH2h1Eq();
					rAL9JiLOqU1();
				}
			}
		}
	}

	public double CurrentAreaLoad
	{
		get
		{
			return IOr9JYDLkfm;
		}
		set
		{
			IOr9JYDLkfm = value;
			OnPropertyChanged("CurrentAreaLoad");
		}
	}

	public bool IsHeSoCuaEnabled
	{
		get
		{
			return TIg9Jd97tXt;
		}
		set
		{
			TIg9Jd97tXt = value;
			OnPropertyChanged("IsHeSoCuaEnabled");
			EIW9JH2h1Eq();
			rAL9JiLOqU1();
		}
	}

	public double HeSoCuaValue
	{
		get
		{
			return WtX9JprguVA;
		}
		set
		{
			WtX9JprguVA = value;
			OnPropertyChanged("HeSoCuaValue");
			if (IsHeSoCuaEnabled)
			{
				EIW9JH2h1Eq();
				rAL9JiLOqU1();
			}
		}
	}

	public double DoorCoefficient
	{
		get
		{
			if (IsHeSoCuaEnabled)
			{
				return HeSoCuaValue;
			}
			return 1.0;
		}
	}

	public bool IsSkipBaseLoad
	{
		get
		{
			return EhX9DjMwZDs;
		}
		set
		{
			EhX9DjMwZDs = value;
			OnPropertyChanged("IsSkipBaseLoad");
		}
	}

	public double SkipBaseElevationMm
	{
		get
		{
			return oVI9DNrO3SN;
		}
		set
		{
			oVI9DNrO3SN = value;
			OnPropertyChanged("SkipBaseElevationMm");
		}
	}

	public ICommand PickCommand
	{
		[CompilerGenerated]
		get
		{
			return elm9DckOvQx;
		}
	}

	public ICommand LoadFromEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return xcF9DTSSF9Y;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return xoT9D3seyp0;
		}
	}

	public ICommand AssignToEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return qf59DZw8Ath;
		}
	}

	public ICommand OpenConfigManagerCommand
	{
		[CompilerGenerated]
		get
		{
			return Rug9DPrr5nr;
		}
	}

	public ICommand CheckAllLevelsCommand
	{
		[CompilerGenerated]
		get
		{
			return wyP9DRwlMZG;
		}
	}

	public ICommand UncheckAllLevelsCommand
	{
		[CompilerGenerated]
		get
		{
			return HmE9DJDgZHm;
		}
	}

	public ICommand RefreshEtabsLoadPatternsCommand
	{
		[CompilerGenerated]
		get
		{
			return Qc59DDvcubV;
		}
	}

	public ICommand LoadLevelsFromEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return X919DbTFy0p;
		}
	}

	public ICommand ScanWallsFromLinkCommand
	{
		[CompilerGenerated]
		get
		{
			return mxC9DvTFAfs;
		}
	}

	public ICommand CreateNoneAndRemapCommand
	{
		[CompilerGenerated]
		get
		{
			return oLm9DBt9Ejl;
		}
	}

	public ICommand ExportToExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return zbp9DGu5FKD;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return Imy9DhjcpUv;
		}
	}

	public ICommand Bake2DCommand
	{
		[CompilerGenerated]
		get
		{
			return REO9DwjFMID;
		}
	}

	public ICommand ReadFrom2DCommand
	{
		[CompilerGenerated]
		get
		{
			return Bhq9DQaxbbZ;
		}
	}

	public ICommand DeleteRevitLoadsCommand
	{
		[CompilerGenerated]
		get
		{
			return PEQ9D6ydAJ2;
		}
	}

	public WallLoadTargetBeamItem SelectedTargetItem
	{
		get
		{
			return D4g9DyydwR3;
		}
		set
		{
			D4g9DyydwR3 = value;
			OnPropertyChanged("SelectedTargetItem");
			if (value != null && !string.IsNullOrEmpty(value.SystemName) && value.TenTang == "ETABS Data")
			{
				try
				{
					new EtabsModelExporter("").fMGjDvgGlLo(value.SystemName);
				}
				catch
				{
				}
			}
		}
	}

	public ObservableCollection<LoadCase> LoadCases
	{
		[CompilerGenerated]
		get
		{
			return O7i9DSaU53n;
		}
		[CompilerGenerated]
		set
		{
			O7i9DSaU53n = value;
		}
	}

	public ObservableCollection<string> EtabsLoadPatterns
	{
		[CompilerGenerated]
		get
		{
			return oj19DWhs48u;
		}
		[CompilerGenerated]
		set
		{
			oj19DWhs48u = value;
		}
	}

	public string SelectedEtabsLoadPattern
	{
		get
		{
			return XFF9D8X3RnY;
		}
		set
		{
			XFF9D8X3RnY = value;
			OnPropertyChanged("SelectedEtabsLoadPattern");
		}
	}

	public LoadCase SelectedRevitLoadCase
	{
		get
		{
			return Qms9D5npsd4;
		}
		set
		{
			Qms9D5npsd4 = value;
			OnPropertyChanged("SelectedRevitLoadCase");
		}
	}

	public bool IsLevelFromEtabs
	{
		get
		{
			return Iiw9DuX8x81;
		}
		set
		{
			Iiw9DuX8x81 = value;
			OnPropertyChanged("IsLevelFromEtabs");
			OnPropertyChanged("LevelSourceButtonText");
		}
	}

	public string LevelSourceButtonText
	{
		get
		{
			if (!IsLevelFromEtabs)
			{
				return "\ud83d\udce5 Tầng (ETABS)";
			}
			return "\ud83d\udce5 Tầng (Revit)";
		}
	}

	public double GlobalDoorCoefficient
	{
		get
		{
			return PsE9D1NMPHl;
		}
		set
		{
			PsE9D1NMPHl = value;
			OnPropertyChanged("GlobalDoorCoefficient");
			foreach (WallOnBeamItem wallOnBeamItem in WallOnBeamItems)
			{
				if (wallOnBeamItem.OpeningsBBox == null || wallOnBeamItem.OpeningsBBox.Count <= 0)
				{
					wallOnBeamItem.DoorCoefficient = 1.0;
					wallOnBeamItem.LineLoad = wallOnBeamItem.BaseLineLoad;
				}
				else
				{
					wallOnBeamItem.DoorCoefficient = value;
					wallOnBeamItem.LineLoad = Math.Round(wallOnBeamItem.BaseLineLoad * value, 2);
				}
			}
		}
	}

	public ICommand ScanWallsFromCadCommand
	{
		[CompilerGenerated]
		get
		{
			return wTi9D7qOZNw;
		}
	}

	public AnalyticalWallLoadViewModel(AnalyticalWallLoadHandler analyticalWallLoadHandler_1, ExternalEvent externalEvent_1, UIDocument uidocument_1)
	{
		GAd9DrL6Eds = analyticalWallLoadHandler_1;
		vJC9DXYCN6T = externalEvent_1;
		jpy9D2PSHrg = uidocument_1;
		yri9Df36R6u = uidocument_1.Document;
		yck9D0q5iwq = uidocument_1.Application;
		yck9D0q5iwq.ViewActivated += VXZ9J3vL7xT;
		ON79RzJyTNi();
		TargetItems = new ObservableCollection<WallLoadTargetBeamItem>();
		WallTypeConfigs = new ObservableCollection<WallTypeLoadConfig>();
		WallOnBeamItems = new ObservableCollection<WallOnBeamItem>();
		AvailableLinks = new ObservableCollection<RevitLinkInstance>();
		AvailableCadLinks = new ObservableCollection<CadLinkItem>();
		VRm9JV0upwv();
		Cx59JLDi3dB();
		jcQ9JPAGkSu();
		elm9DckOvQx = new RelayCommand(B9q9JlurZkS);
		xcF9DTSSF9Y = new RelayCommand(BL49J9t7Bpk);
		xoT9D3seyp0 = new RelayCommand(vpO9JM8xIKT, (object object_9) => TargetItems.Count > 0 && SelectedRevitLoadCase != null);
		Qc59DDvcubV = new RelayCommand(x5U9JxO4HZ2);
		qf59DZw8Ath = new RelayCommand(Xig9JmjN3QA, (object object_9) => !string.IsNullOrEmpty(SelectedEtabsLoadPattern) && CurrentAreaLoad > 0.0);
		Rug9DPrr5nr = new RelayCommand(BLo9Jeka6Lf);
		wyP9DRwlMZG = new RelayCommand((object object_9) =>
		{
			vaU9JnqRNQQ(bool_5: true);
		});
		HmE9DJDgZHm = new RelayCommand((object object_9) =>
		{
			vaU9JnqRNQQ(bool_5: false);
		});
		X919DbTFy0p = new RelayCommand(ejU9Jsyw3Gm);
		mxC9DvTFAfs = new RelayCommand(Lqe9JRXvylW, (object object_9) => SelectedLink != null);
		wTi9D7qOZNw = new RelayCommand(wPr9JJWNo2l, (object object_9) => SelectedCadLink != null);
		oLm9DBt9Ejl = new RelayCommand(FOj9JDiqW3Z, (object object_9) => WallOnBeamItems.Count > 0 && SelectedRevitLoadCase != null);
		zbp9DGu5FKD = new RelayCommand(EQV9J2PkHPH, (object object_9) => Configs != null && Configs.Count > 0);
		Imy9DhjcpUv = new RelayCommand(vRS9Jf1qqpD, (object object_9) => Configs != null && Configs.Count > 0);
		REO9DwjFMID = new RelayCommand(yKx9JQx1T53, (object object_9) => WallOnBeamItems.Count > 0);
		Bhq9DQaxbbZ = new RelayCommand(G2h9J6dG78D);
		PEQ9D6ydAJ2 = new RelayCommand(tkb9JbhQZNg, (object object_9) => SelectedRevitLoadCase != null);
		if (Configs.Any())
		{
			SelectedConfig = Configs.First();
		}
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT_Structural", "Configs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			WallLoadHtmlReportWriter.B9o9R5354CU(text, this);
		}
		catch
		{
		}
	}

	private void ON79RzJyTNi()
	{
		List<AnalyticalWallLoadConfig> list = (from c in AnalyticalWallLoadConfig.LoadAllConfigs()
			orderby c.TenCauTao
			select c).ToList();
		if (Configs != null)
		{
			Configs.Clear();
			{
				foreach (AnalyticalWallLoadConfig item in list)
				{
					Configs.Add(item);
				}
				return;
			}
		}
		Configs = new ObservableCollection<AnalyticalWallLoadConfig>(list);
	}

	private void VRm9JV0upwv()
	{
		LevelItems = new ObservableCollection<WallLoadAltWallLoadLevelItem>();
		List<Level> list = (from Level l in new FilteredElementCollector(yri9Df36R6u).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		Level level = yri9Df36R6u.ActiveView?.GenLevel;
		for (int num = 0; num < list.Count; num++)
		{
			double value = 3300.0;
			if (num < list.Count - 1)
			{
				value = UnitUtils.ConvertFromInternalUnits(list[num + 1].Elevation - list[num].Elevation, UnitTypeId.Millimeters);
			}
			bool isChecked = false;
			if (level != null && list[num].Id == level.Id)
			{
				isChecked = true;
			}
			LevelItems.Add(new WallLoadAltWallLoadLevelItem
			{
				IsChecked = isChecked,
				LevelName = list[num].Name,
				Elevation = Math.Round(UnitUtils.ConvertFromInternalUnits(list[num].Elevation, UnitTypeId.Meters), 2),
				StoryHeight = Math.Round(value, 0),
				LevelId = list[num].Id
			});
		}
	}

	private void vaU9JnqRNQQ(bool bool_5)
	{
		foreach (WallLoadAltWallLoadLevelItem levelItem in LevelItems)
		{
			levelItem.IsChecked = bool_5;
		}
		rAL9JiLOqU1();
	}

	private void ejU9Jsyw3Gm(object object_9 = null)
	{
		if (!IsLevelFromEtabs)
		{
			try
			{
				List<EtabsModelExporter.A7YQUxBcL5hE4kEh7dlL> list = new EtabsModelExporter("").g9njDHjk5Wg();
				if (list != null)
				{
					if (list.Count != 0)
					{
						LevelItems.Clear();
						Level level = yri9Df36R6u.ActiveView?.GenLevel;
						foreach (EtabsModelExporter.A7YQUxBcL5hE4kEh7dlL item in list)
						{
							bool isChecked = false;
							if (level != null && IXn9JcUjt68(item.Name, level.Name))
							{
								isChecked = true;
							}
							LevelItems.Add(new WallLoadAltWallLoadLevelItem
							{
								IsChecked = isChecked,
								LevelName = item.Name,
								Elevation = Math.Round(item.Elevation, 2),
								StoryHeight = Math.Round(item.Height * 1000.0, 0),
								LevelId = ElementId.InvalidElementId
							});
						}
						IsLevelFromEtabs = true;
						EIW9JH2h1Eq();
						rAL9JiLOqU1();
					}
					else
					{
						TaskDialog.Show("Thông báo", "Mô hình ETABS không có Story nào.");
					}
				}
				else
				{
					TaskDialog.Show("Thông báo", "Không tìm thấy ETABS đang chạy. Hãy mở ETABS trước.");
				}
				return;
			}
			catch (Exception ex)
			{
				TaskDialog.Show("Lỗi", "Không thể đọc Story từ ETABS:\n" + ex.Message);
				return;
			}
		}
		LevelItems.Clear();
		List<Level> list2 = (from Level l in new FilteredElementCollector(yri9Df36R6u).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		Level level2 = yri9Df36R6u.ActiveView?.GenLevel;
		for (int num = 0; num < list2.Count; num++)
		{
			double value = 3300.0;
			if (num < list2.Count - 1)
			{
				value = UnitUtils.ConvertFromInternalUnits(list2[num + 1].Elevation - list2[num].Elevation, UnitTypeId.Millimeters);
			}
			bool isChecked2 = false;
			if (level2 != null && list2[num].Id == level2.Id)
			{
				isChecked2 = true;
			}
			LevelItems.Add(new WallLoadAltWallLoadLevelItem
			{
				IsChecked = isChecked2,
				LevelName = list2[num].Name,
				Elevation = Math.Round(UnitUtils.ConvertFromInternalUnits(list2[num].Elevation, UnitTypeId.Meters), 2),
				StoryHeight = Math.Round(value, 0),
				LevelId = list2[num].Id
			});
		}
		IsLevelFromEtabs = false;
		EIW9JH2h1Eq();
		rAL9JiLOqU1();
	}

	private void EIW9JH2h1Eq()
	{
		if (LevelItems == null)
		{
			return;
		}
		foreach (WallLoadAltWallLoadLevelItem levelItem in LevelItems)
		{
			double num = levelItem.StoryHeight - ManualBeamHeight;
			if (!(num >= 0.0))
			{
				num = 0.0;
			}
			levelItem.WallHeight = Math.Round(num, 0);
			double num2 = ((SelectedConfig == null) ? CurrentAreaLoad : SelectedConfig.GetAreaLoadTC());
			levelItem.CalculatedLoad = Math.Round(num2 * (num / 1000.0) * DoorCoefficient, 2);
		}
	}

	public double PIj9JUQ4aoq(string string_2 = null)
	{
		List<WallLoadAltWallLoadLevelItem> list = LevelItems.Where((WallLoadAltWallLoadLevelItem l) => l.IsChecked).ToList();
		if (list.Count != 0)
		{
			if (!string.IsNullOrEmpty(string_2))
			{
				WallLoadAltWallLoadLevelItem wallLoadAltWallLoadLevelItem2 = list.FirstOrDefault((WallLoadAltWallLoadLevelItem l) => l.LevelName == string_2);
				if (wallLoadAltWallLoadLevelItem2 != null)
				{
					return wallLoadAltWallLoadLevelItem2.StoryHeight;
				}
			}
			return list.First().StoryHeight;
		}
		return ManualWallHeight;
	}

	private void Cx59JLDi3dB()
	{
		List<LoadCase> list = (from LoadCase c in new FilteredElementCollector(yri9Df36R6u).OfClass(typeof(LoadCase))
			orderby c.Name
			select c).ToList();
		LoadCases = new ObservableCollection<LoadCase>(list);
		if (LoadCases.Any())
		{
			SelectedRevitLoadCase = LoadCases.First();
		}
	}

	private double g8W9JC6J2I4(string string_2)
	{
		if (string.IsNullOrWhiteSpace(string_2))
		{
			return 0.0;
		}
		double.TryParse(string_2.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result);
		return result;
	}

	private void rAL9JiLOqU1()
	{
		if (Qy69DIx2y8c || TargetItems == null)
		{
			return;
		}
		bool flag = LevelItems != null && LevelItems.Any((WallLoadAltWallLoadLevelItem l) => l.IsChecked);
		foreach (WallLoadTargetBeamItem targetItem in TargetItems)
		{
			targetItem.ChieuCaoDam = ManualBeamHeight;
			if (!flag)
			{
				targetItem.ChieuCaoTuong = ManualWallHeight;
			}
			else
			{
				double num = PIj9JUQ4aoq(targetItem.TenTang) - ManualBeamHeight;
				if (num < 0.0)
				{
					num = 0.0;
				}
				targetItem.ChieuCaoTuong = Math.Round(num, 0);
			}
			double num2 = ((SelectedConfig != null) ? SelectedConfig.GetAreaLoadTC() : CurrentAreaLoad);
			targetItem.TieuChuanLoad = Math.Round(num2 * (targetItem.ChieuCaoTuong / 1000.0) * DoorCoefficient, 2);
		}
	}

	private void BLo9Jeka6Lf(object object_9 = null)
	{
		try
		{
			string LqPDNJo5uh4 = SelectedConfig?.TenCauTao;
			WallLoadConfigWindow wallLoadConfigWindow = new WallLoadConfigWindow();
			Window window = null;
			if (Application.Current != null)
			{
				foreach (Window window2 in Application.Current.Windows)
				{
					if (window2 is AnalyticalWallLoadWindow)
					{
						window = window2;
						break;
					}
				}
			}
			if (window != null)
			{
				wallLoadConfigWindow.Owner = window;
			}
			else
			{
				new WindowInteropHelper(wallLoadConfigWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
			}
			if (wallLoadConfigWindow.ShowDialog() != true)
			{
				return;
			}
			ON79RzJyTNi();
			if (Configs.Any())
			{
				AnalyticalWallLoadConfig analyticalWallLoadConfig = Configs.FirstOrDefault((AnalyticalWallLoadConfig c) => c.TenCauTao == LqPDNJo5uh4);
				SelectedConfig = analyticalWallLoadConfig ?? Configs.FirstOrDefault();
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi mo cua so", ex.ToString());
		}
	}

	private void B9q9JlurZkS(object object_9 = null)
	{
		GAd9DrL6Eds.Request = AnalyticalWallLoadRequestId.PickObjects;
		vJC9DXYCN6T.Raise();
	}

	private void vpO9JM8xIKT(object object_9 = null)
	{
		GAd9DrL6Eds.Request = AnalyticalWallLoadRequestId.ApplyLoads;
		vJC9DXYCN6T.Raise();
	}

	private void BL49J9t7Bpk(object object_9 = null)
	{
		try
		{
			List<EtabsModelExporter.licZQ1BNdIEm44rF55kJ> list = new EtabsModelExporter("").BBGjDBjT5xQ(out var string_);
			if (string.IsNullOrEmpty(string_))
			{
				if (list != null && list.Count != 0)
				{
					TargetItems.Clear();
					{
						foreach (EtabsModelExporter.licZQ1BNdIEm44rF55kJ item in list)
						{
							double num = ((SelectedConfig != null) ? SelectedConfig.GetAreaLoadTC() : CurrentAreaLoad);
							TargetItems.Add(new WallLoadTargetBeamItem
							{
								BeamId = ElementId.InvalidElementId,
								SystemName = item.Name,
								TenTang = "ETABS Data",
								CaoDo = item.Elevation,
								ChieuCaoDam = item.Height * 1000.0,
								WallHeight = ManualWallHeight,
								Length = 0.0,
								TieuChuanLoad = Math.Round(num * (ManualWallHeight / 1000.0) * DoorCoefficient, 2),
								AreaLoadStr = num.ToString("F2")
							});
						}
						return;
					}
				}
				TaskDialog.Show("Thông báo", "Không tìm thấy Dầm nào đang được chọn trong ETABS.");
			}
			else
			{
				TaskDialog.Show("Lỗi ETABS", string_);
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi", "Đã có lỗi xảy ra:\n" + ex.Message);
		}
	}

	private void x5U9JxO4HZ2(object object_9 = null)
	{
		try
		{
			List<string> list = new EtabsModelExporter("").VaxjDsKbUOg();
			if (list != null)
			{
				EtabsLoadPatterns.Clear();
				foreach (string item in list)
				{
					EtabsLoadPatterns.Add(item);
				}
				if (EtabsLoadPatterns.Any())
				{
					SelectedEtabsLoadPattern = EtabsLoadPatterns.First();
				}
			}
			else
			{
				TaskDialog.Show("Thông báo", "Không tìm thấy ETABS đang chạy. Hãy mở ETABS trước.");
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi", "Không thể đọc Load Pattern từ ETABS:\n" + ex.Message);
		}
	}

	private void Xig9JmjN3QA(object object_9 = null)
	{
		if (string.IsNullOrEmpty(SelectedEtabsLoadPattern) || CurrentAreaLoad <= 0.0)
		{
			return;
		}
		if (TargetItems == null || TargetItems.Count == 0)
		{
			TaskDialog.Show("Cảnh báo", "Vui lòng 'Load Dầm (Etabs)' trước khi gán tải.");
			return;
		}
		List<string> list = (from x in TargetItems
			where x.BeamId == ElementId.InvalidElementId && x.TenTang == "ETABS Data"
			select x.SystemName).ToList();
		if (list.Count != 0)
		{
			double num = Math.Round(((SelectedConfig != null) ? SelectedConfig.GetAreaLoadTC() : CurrentAreaLoad) * (ManualWallHeight / 1000.0) * DoorCoefficient, 3);
			if (new EtabsModelExporter("").HtUjDhyM1Sd(list, SelectedEtabsLoadPattern, num, out var string_))
			{
				TaskDialog.Show("Thành công", $"Đã gán tải tường ({SelectedEtabsLoadPattern}: {num} kN/m) sang {list.Count} Dầm ETABS.");
			}
			else
			{
				TaskDialog.Show("Lỗi ETABS", "Không thể gán tải:\n" + string_);
			}
		}
		else
		{
			TaskDialog.Show("Cảnh báo", "Không có cấu kiện ETABS nào trong bảng (Cột System Name). Hãy chọn Dầm ở Etabs và bấm nút 'Load Dầm (Etabs)'.");
		}
	}

	public void Ewb9JjR00Hm(UIDocument uidocument_1)
	{
		jpy9D2PSHrg = uidocument_1;
		yri9Df36R6u = uidocument_1.Document;
		WallLoadBeamPicker.bmc9RqAkwHy(uidocument_1.Application, this);
	}

	public void vVr9JN7SM39(UIDocument uidocument_1)
	{
		jpy9D2PSHrg = uidocument_1;
		yri9Df36R6u = uidocument_1.Document;
		WallLoadBeamPicker.g109ROiAN3k(uidocument_1.Application, this);
	}

	private bool IXn9JcUjt68(string string_2, string string_3)
	{
		if (string.IsNullOrEmpty(string_2) || string.IsNullOrEmpty(string_3))
		{
			return false;
		}
		string text = Wam9JTJLyXI(string_2.ToLower().Replace(" ", ""));
		string text2 = Wam9JTJLyXI(string_3.ToLower().Replace(" ", ""));
		return text == text2;
	}

	private string Wam9JTJLyXI(string string_2)
	{
		if (string.IsNullOrEmpty(string_2))
		{
			return "";
		}
		string[] array = new string[15]
		{
			"aAeEoOuUiIdDyY", "áàạảãâấầậẩẫăắằặẳẵ", "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ", "éèẹẻẽêếềệểễ", "ÉÈẸẺẼÊẾỀỆỂỄ", "óòọỏõôốồộổỗơớờợởỡ", "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ", "úùụủũưứừựửữ", "ÚÙỤỦŨƯỨỪỰỬỮ", "íìịỉĩ",
			"ÍÌỊỈĨ", "đ", "Đ", "ýỳỵỷỹ", "ÝỲỴỶỸ"
		};
		for (int i = 1; i < array.Length; i++)
		{
			for (int j = 0; j < array[i].Length; j++)
			{
				string_2 = string_2.Replace(array[i][j], array[0][i - 1]);
			}
		}
		return string_2;
	}

	private void VXZ9J3vL7xT(object sender, ViewActivatedEventArgs e)
	{
		try
		{
			if (e.Document != null && e.CurrentActiveView != null && yri9Df36R6u != null && e.Document.Equals(yri9Df36R6u))
			{
				bAL9JZfIqpJ(e.CurrentActiveView);
			}
		}
		catch
		{
		}
	}

	private void bAL9JZfIqpJ(View view_0)
	{
		if (LevelItems == null || yri9Df36R6u == null || view_0 == null || !view_0.IsValidObject)
		{
			return;
		}
		Level level = null;
		try
		{
			level = view_0.GenLevel;
		}
		catch
		{
			return;
		}
		foreach (WallLoadAltWallLoadLevelItem levelItem in LevelItems)
		{
			bool flag = false;
			if (level != null && level.IsValidObject)
			{
				flag = ((!IsLevelFromEtabs) ? (levelItem.LevelId == level.Id) : IXn9JcUjt68(levelItem.LevelName, level.Name));
			}
			if (levelItem.IsChecked != flag)
			{
				levelItem.IsChecked = flag;
			}
		}
		EIW9JH2h1Eq();
		rAL9JiLOqU1();
	}

	private void jcQ9JPAGkSu()
	{
		AvailableLinks.Clear();
		foreach (RevitLinkInstance item in new FilteredElementCollector(yri9Df36R6u).OfClass(typeof(RevitLinkInstance)).Cast<RevitLinkInstance>().ToList())
		{
			AvailableLinks.Add(item);
		}
		if (AvailableLinks.Any())
		{
			SelectedLink = AvailableLinks[0];
		}
		AvailableCadLinks.Clear();
		foreach (ImportInstance item2 in new FilteredElementCollector(yri9Df36R6u).OfClass(typeof(ImportInstance)).Cast<ImportInstance>().ToList())
		{
			CadLinkItem cadLinkItem = new CadLinkItem(item2);
			if (cadLinkItem.DisplayName.IndexOf("location", StringComparison.OrdinalIgnoreCase) < 0 && !cadLinkItem.DisplayName.Contains("<Not Shared>"))
			{
				AvailableCadLinks.Add(cadLinkItem);
			}
		}
		if (AvailableCadLinks.Any())
		{
			SelectedCadLink = AvailableCadLinks[0];
		}
	}

	private void Lqe9JRXvylW(object object_9 = null)
	{
		GAd9DrL6Eds.Request = AnalyticalWallLoadRequestId.ScanWallsFromLink;
		vJC9DXYCN6T.Raise();
	}

	private void wPr9JJWNo2l(object object_9 = null)
	{
		GAd9DrL6Eds.Request = AnalyticalWallLoadRequestId.ScanWallsFromCad;
		vJC9DXYCN6T.Raise();
	}

	private void FOj9JDiqW3Z(object object_9 = null)
	{
		GAd9DrL6Eds.Request = AnalyticalWallLoadRequestId.CreateNoneAndRemap;
		vJC9DXYCN6T.Raise();
	}

	private void tkb9JbhQZNg(object object_9 = null)
	{
		GAd9DrL6Eds.Request = AnalyticalWallLoadRequestId.DeleteLoads;
		vJC9DXYCN6T.Raise();
	}

	public void whu9JvWxDyK(UIDocument uidocument_1)
	{
		jpy9D2PSHrg = uidocument_1;
		yri9Df36R6u = uidocument_1.Document;
		if (SelectedCadLink == null)
		{
			TaskDialog.Show("Thông báo", "Vui lòng chọn Link CAD trước.");
			return;
		}
		List<ElementId> list = new List<ElementId>();
		if (SelectedCadLink.Instance.LevelId != ElementId.InvalidElementId)
		{
			list.Add(SelectedCadLink.Instance.LevelId);
		}
		else if (yri9Df36R6u.ActiveView.GenLevel != null)
		{
			list.Add(yri9Df36R6u.ActiveView.GenLevel.Id);
		}
		if (list.Count != 0)
		{
			try
			{
				CadWallScanner cadWallScanner = new CadWallScanner(yri9Df36R6u);
				ImportInstance instance = SelectedCadLink.Instance;
				string string_ = SelectedCadLink.SelectedLayer?.Name;
				CadLayerItem? selectedDoorLayer = SelectedCadLink.SelectedDoorLayer;
				string targetDoorLayer = ((selectedDoorLayer != null && selectedDoorLayer.Name?.StartsWith("<") == true) ? null : SelectedCadLink.SelectedDoorLayer?.Name);
				CadLayerItem? selectedWindowLayer = SelectedCadLink.SelectedWindowLayer;
				List<WallOnBeamItem> list2 = cadWallScanner.YZ19bZOQTVl(instance, list, string_, targetDoorLayer, (selectedWindowLayer != null && selectedWindowLayer.Name?.StartsWith("<") == true) ? null : SelectedCadLink.SelectedWindowLayer?.Name, null, IsSingleCenterlineMode, SingleCenterlineThicknessMm, ManualBeamHeight, GlobalDoorCoefficient, CurrentAreaLoad);
				WallOnBeamItems.Clear();
				WallTypeConfigs.Clear();
				foreach (WallOnBeamItem item in list2)
				{
					double num = PIj9JUQ4aoq(item.LevelName) - ManualBeamHeight;
					if (!(num >= 0.0))
					{
						num = 0.0;
					}
					item.WallHeight = Math.Round(num, 0);
					double t = item.Thickness;
					AnalyticalWallLoadConfig analyticalWallLoadConfig = null;
					if (Configs != null && Configs.Count > 0)
					{
						AnalyticalWallLoadConfig analyticalWallLoadConfig2 = Configs.OrderBy((AnalyticalWallLoadConfig c) => Math.Abs(c.DayGachMem - t)).FirstOrDefault();
						if (analyticalWallLoadConfig2 != null && Math.Abs(analyticalWallLoadConfig2.DayGachMem - t) <= 25.0)
						{
							analyticalWallLoadConfig = analyticalWallLoadConfig2;
						}
					}
					if (analyticalWallLoadConfig != null)
					{
						item.WallTypeName = $"Tường {analyticalWallLoadConfig.TenCauTao} (C:{t}mm)";
						double num2 = analyticalWallLoadConfig.DayGachMem / 1000.0 * analyticalWallLoadConfig.TrongLuongRiengGach;
						double num3 = analyticalWallLoadConfig.DayVuaTrat / 1000.0 * analyticalWallLoadConfig.TrongLuongRiengVua;
						item.AreaLoad = Math.Round(num2 + num3, 2);
					}
					else
					{
						item.WallTypeName = $"Tường CAD lạ (C:{t}mm)";
						double areaLoad = ((SelectedConfig == null) ? CurrentAreaLoad : SelectedConfig.GetAreaLoadTC());
						item.AreaLoad = areaLoad;
					}
					item.BaseLineLoad = Math.Round(item.AreaLoad * (item.WallHeight / 1000.0), 2);
					item.LineLoad = Math.Round(item.BaseLineLoad * item.DoorCoefficient, 2);
					WallOnBeamItems.Add(item);
				}
				foreach (var item2 in (from x in WallOnBeamItems
					group x by new { x.WallTypeName, x.Thickness, x.AreaLoad }).ToList())
				{
					string matchedConfigName = ((!item2.Key.WallTypeName.StartsWith("Tường CAD lạ")) ? item2.Key.WallTypeName.Replace($" (C:{item2.Key.Thickness}mm)", "").Replace("Tường ", "") : "");
					WallTypeLoadConfig iCLZ2Z9vBhPGQpeMINk7 = new WallTypeLoadConfig
					{
						WallTypeName = item2.Key.WallTypeName,
						Thickness = item2.Key.Thickness,
						DefaultHeight = item2.Average((WallOnBeamItem x) => x.WallHeight),
						Count = item2.Count(),
						MatchedConfigName = matchedConfigName,
						MappedAreaLoad = item2.Key.AreaLoad
					};
					iCLZ2Z9vBhPGQpeMINk7.PropertyChanged -= tD59JGVqqXr;
					iCLZ2Z9vBhPGQpeMINk7.PropertyChanged += tD59JGVqqXr;
					WallTypeConfigs.Add(iCLZ2Z9vBhPGQpeMINk7);
				}
				LinkScanStatus = $"Đã quét và tìm thấy {list2.Count} vị trí tác dụng tải từ bản vẽ CAD.";
				return;
			}
			catch (Exception ex)
			{
				TaskDialog.Show("Lỗi quét tường từ CAD", ex.Message);
				LinkScanStatus = "Lỗi quét: " + ex.Message;
				return;
			}
		}
		TaskDialog.Show("Thông báo", "File CAD không thuộc Level nào và View hiện tại không có Level. Không thể phân tích.");
	}

	public void QqE9JBRaxmB(UIDocument uidocument_1)
	{
		jpy9D2PSHrg = uidocument_1;
		yri9Df36R6u = uidocument_1.Document;
		List<ElementId> list_ = (from l in LevelItems
			where l.IsChecked && l.LevelId != ElementId.InvalidElementId
			select l.LevelId).ToList();
		if (SelectedLink == null)
		{
			TaskDialog.Show("Thông báo", "Vui lòng chọn Link Revit trước.");
			return;
		}
		try
		{
			WallLoadFromLinkService wallLoadFromLinkService2 = new WallLoadFromLinkService(yri9Df36R6u);
			List<WallTypeLoadConfig> list = wallLoadFromLinkService2.DIR9bIqh9mj(SelectedLink, list_);
			if (list.Count == 0)
			{
				TaskDialog.Show("Thông báo", "Không tìm thấy tường nào trong Link ở các tầng đã chọn.");
				LinkScanStatus = "Không tìm thấy tường.";
				return;
			}
			WallLoadFromLinkService.WqJ9bqmjw2x(list, Configs);
			WallTypeConfigs.Clear();
			foreach (WallTypeLoadConfig item in list)
			{
				item.PropertyChanged -= tD59JGVqqXr;
				item.PropertyChanged += tD59JGVqqXr;
				WallTypeConfigs.Add(item);
			}
			List<WallOnBeamItem> list2 = wallLoadFromLinkService2.sg79bygtW0A(SelectedLink, list_, list, IsSkipBaseLoad, SkipBaseElevationMm, ManualBeamHeight, GlobalDoorCoefficient);
			WallOnBeamItems.Clear();
			foreach (WallOnBeamItem item2 in list2)
			{
				WallOnBeamItems.Add(item2);
			}
			int value = list.Sum((WallTypeLoadConfig w) => w.Count);
			int value2 = Enumerable.Count(list, (WallTypeLoadConfig w) => w.MappedAreaLoad > 0.0);
			LinkScanStatus = $"Đã quét {value} tường từ Link.\nMatch được {value2}/{list.Count} cấu tạo.\nTìm thấy {list2.Count} vị trí tác dụng tải.";
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi quét tường", ex.Message);
			LinkScanStatus = "Lỗi: " + ex.Message;
		}
	}

	private void tD59JGVqqXr(object sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName == "MappedAreaLoad"))
		{
			return;
		}
		WallTypeLoadConfig fHXDNvwi1iF = sender as WallTypeLoadConfig;
		if (fHXDNvwi1iF == null)
		{
			return;
		}
		foreach (WallOnBeamItem item in WallOnBeamItems.Where((WallOnBeamItem i) => i.WallTypeName == fHXDNvwi1iF.WallTypeName))
		{
			item.AreaLoad = fHXDNvwi1iF.MappedAreaLoad;
			item.BaseLineLoad = Math.Round(fHXDNvwi1iF.MappedAreaLoad * (item.WallHeight / 1000.0), 2);
			item.LineLoad = Math.Round(item.BaseLineLoad * item.DoorCoefficient, 2);
		}
	}

	public void TeN9JhseS6Z(UIDocument uidocument_1)
	{
		jpy9D2PSHrg = uidocument_1;
		yri9Df36R6u = uidocument_1.Document;
		if (WallOnBeamItems.Count != 0)
		{
			if (SelectedRevitLoadCase != null)
			{
				try
				{
					WallLoadFromLinkService wallLoadFromLinkService2 = new WallLoadFromLinkService(yri9Df36R6u);
					List<WallOnBeamItem> list = WallOnBeamItems.ToList();
					wallLoadFromLinkService2.H389bSqtkgB(list, RemapDistanceThreshold, MaxExtensionDistance, SelectedRevitLoadCase.Id, out var int_, out var int_2);
					WallOnBeamItems.Clear();
					foreach (WallOnBeamItem item in list)
					{
						WallOnBeamItems.Add(item);
					}
					int value = int_ + int_2;
					TaskDialog.Show("Hoàn thành", $"Đã xử lý {value} tải tường:\n• {int_2} tải gắn trực tiếp vào dầm thực (≤{RemapDistanceThreshold}mm)\n• {int_} tải phải tạo dầm None (>{RemapDistanceThreshold}mm)");
					LinkScanStatus = $"Hoàn thành: {int_2} gán dầm thực, {int_} tạo dầm None.";
					return;
				}
				catch (Exception ex)
				{
					TaskDialog.Show("Lỗi tạo tải", ex.Message);
					LinkScanStatus = "Lỗi: " + ex.Message;
					return;
				}
			}
			TaskDialog.Show("Thông báo", "Vui lòng chọn Load Case (Revit) trước.");
		}
		else
		{
			TaskDialog.Show("Thông báo", "Chưa có dữ liệu tường. Vui lòng quét tường từ Link trước.");
		}
	}

	public void PuI9Jw4iFOR(UIDocument uidocument_1)
	{
		jpy9D2PSHrg = uidocument_1;
		yri9Df36R6u = uidocument_1.Document;
		if (SelectedRevitLoadCase != null)
		{
			if (TaskDialog.Show("Xác nhận", "Bạn có chắc chắn muốn xóa toàn bộ tải trọng tường của Load Case '" + SelectedRevitLoadCase.Name + "' và tất cả các dầm ảo (None Beam) tương ứng trong mô hình không?", TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.No)
			{
				return;
			}
			try
			{
				using Transaction transaction = new Transaction(yri9Df36R6u, "Xóa tải tường Revit");
				transaction.Start();
				List<ElementId> list = (from ll in new FilteredElementCollector(yri9Df36R6u).OfClass(typeof(LineLoad)).Cast<LineLoad>().Where((LineLoad lineLoad_0) =>
					{
						Parameter parameter = ((Element)lineLoad_0).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
						return parameter != null && parameter.AsElementId() == SelectedRevitLoadCase.Id;
					})
					select ll.Id).ToList();
				int count = list.Count;
				if (list.Count > 0)
				{
					yri9Df36R6u.Delete(list);
				}
				List<ElementId> list2 = (from am in new FilteredElementCollector(yri9Df36R6u).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>().Where((AnalyticalMember am) =>
					{
						Parameter parameter = ((Element)am).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
						return parameter != null && parameter.AsString() == "HT_NoneBeam";
					})
					select am.Id).ToList();
				int count2 = list2.Count;
				if (list2.Count > 0)
				{
					yri9Df36R6u.Delete(list2);
				}
				transaction.Commit();
				TaskDialog.Show("Thành công", $"Đã xóa sạch:\n• {count} tải trọng tường\n• {count2} dầm ảo (None Beam)");
				return;
			}
			catch (Exception ex)
			{
				TaskDialog.Show("Lỗi xóa tải", ex.Message);
				return;
			}
		}
		TaskDialog.Show("Thông báo", "Vui lòng chọn Load Case (Revit) trước khi xóa.");
	}

	private void yKx9JQx1T53(object object_9 = null)
	{
		GAd9DrL6Eds.Request = AnalyticalWallLoadRequestId.Bake2D;
		vJC9DXYCN6T.Raise();
	}

	private void G2h9J6dG78D(object object_9 = null)
	{
		GAd9DrL6Eds.Request = AnalyticalWallLoadRequestId.ReadFrom2D;
		vJC9DXYCN6T.Raise();
	}

	public void dgu9Jr0vx0B(UIDocument uidocument_1)
	{
		jpy9D2PSHrg = uidocument_1;
		yri9Df36R6u = uidocument_1.Document;
		if (WallOnBeamItems.Count == 0)
		{
			TaskDialog.Show("Thong bao", "Chua co du lieu tuong. Hay quet tuong tu CAD/Link truoc.");
			return;
		}
		View activeView = yri9Df36R6u.ActiveView;
		if (activeView.ViewType == ViewType.FloorPlan || activeView.ViewType == ViewType.CeilingPlan || activeView.ViewType == ViewType.EngineeringPlan)
		{
			try
			{
				using (TransactionGroup transactionGroup = new TransactionGroup(yri9Df36R6u, "HT - Nhap 2D Tai Tuong"))
				{
					transactionGroup.Start();
					ElementId qBUDNhNUrLR = YF29J03pMKs(yri9Df36R6u);
					using (Transaction transaction = new Transaction(yri9Df36R6u, "Xoa Nhap 2D cu"))
					{
						transaction.Start();
						List<ElementId> list = (from dl in new FilteredElementCollector(yri9Df36R6u, activeView.Id).OfClass(typeof(CurveElement)).OfType<DetailLine>()
							where dl.LineStyle != null && dl.LineStyle.Id == qBUDNhNUrLR
							select dl.Id).ToList();
						if (list.Count > 0)
						{
							yri9Df36R6u.Delete(new List<ElementId>(list));
						}
						transaction.Commit();
					}
					using (Transaction transaction2 = new Transaction(yri9Df36R6u, "Ve Nhap 2D"))
					{
						transaction2.Start();
						GraphicsStyle graphicsStyle = yri9Df36R6u.GetElement(qBUDNhNUrLR) as GraphicsStyle;
						double QJ1DNQMmFGo = ((activeView.GenLevel != null) ? activeView.GenLevel.Elevation : 0.0);
						WallLoadFromLinkService wallLoadFromLinkService2 = new WallLoadFromLinkService(yri9Df36R6u);
						List<AnalyticalMember> list_ = wallLoadFromLinkService2.V5u9bWd7jDL(QJ1DNQMmFGo);
						List<Line> list_2 = (from i in WallOnBeamItems
							where i.StartPoint != null && i.EndPoint != null && i.StartPoint.DistanceTo(i.EndPoint) > 0.01
							select Line.CreateBound(new XYZ(i.StartPoint.X, i.StartPoint.Y, QJ1DNQMmFGo), new XYZ(i.EndPoint.X, i.EndPoint.Y, QJ1DNQMmFGo))).ToList();
						double double_ = UnitUtils.ConvertToInternalUnits(MaxExtensionDistance, UnitTypeId.Millimeters);
						foreach (WallOnBeamItem wallOnBeamItem in WallOnBeamItems)
						{
							if (wallOnBeamItem.StartPoint != null && wallOnBeamItem.EndPoint != null && !(wallOnBeamItem.StartPoint.DistanceTo(wallOnBeamItem.EndPoint) < 0.01))
							{
								double z = QJ1DNQMmFGo;
								XYZ xYZ = new XYZ(wallOnBeamItem.StartPoint.X, wallOnBeamItem.StartPoint.Y, z);
								XYZ xYZ2 = new XYZ(wallOnBeamItem.EndPoint.X, wallOnBeamItem.EndPoint.Y, z);
								XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
								XYZ xYZ4 = wallLoadFromLinkService2.mZL9b8VrMbY(xYZ, xYZ3 * -1.0, list_, list_2, double_);
								XYZ xYZ5 = wallLoadFromLinkService2.mZL9b8VrMbY(xYZ2, xYZ3, list_, list_2, double_);
								if (xYZ4 != null)
								{
									xYZ = xYZ4;
								}
								if (xYZ5 != null)
								{
									xYZ2 = xYZ5;
								}
								if (!(xYZ.DistanceTo(xYZ2) < 0.01) && yri9Df36R6u.Create.NewDetailCurve(activeView, Line.CreateBound(xYZ, xYZ2)) is DetailLine detailLine)
								{
									if (graphicsStyle != null)
									{
										detailLine.LineStyle = graphicsStyle;
									}
									((Element)detailLine).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set($"{"HT_T="}{Math.Round(wallOnBeamItem.Thickness, 0)}");
								}
							}
						}
						transaction2.Commit();
					}
					transactionGroup.Assimilate();
				}
				LinkScanStatus = $"Da nhap {WallOnBeamItems.Count} duong tim tuong len View: {activeView.Name}";
				return;
			}
			catch (Exception ex)
			{
				TaskDialog.Show("Loi Nhap 2D", ex.Message);
				return;
			}
		}
		TaskDialog.Show("Thong bao", "Vui long chuyen sang Plan View truoc khi Nhap 2D.");
	}

	public void SWh9JXw27vg(UIDocument uidocument_1)
	{
		jpy9D2PSHrg = uidocument_1;
		yri9Df36R6u = uidocument_1.Document;
		View activeView = yri9Df36R6u.ActiveView;
		if (activeView.ViewType == ViewType.FloorPlan || activeView.ViewType == ViewType.CeilingPlan || activeView.ViewType == ViewType.EngineeringPlan)
		{
			if (SelectedRevitLoadCase != null)
			{
				try
				{
					GraphicsStyle a3YDNrHhAAB = new FilteredElementCollector(yri9Df36R6u).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle gs) => gs.Name == "HT_WallCenterline" && gs.GraphicsStyleType == GraphicsStyleType.Projection);
					if (a3YDNrHhAAB == null)
					{
						TaskDialog.Show("Thong bao", "Khong tim thay LineStyle 'HT_WallCenterline'. Hay Nhap 2D truoc.");
						return;
					}
					List<DetailLine> list = (from dl in new FilteredElementCollector(yri9Df36R6u, activeView.Id).OfClass(typeof(CurveElement)).OfType<DetailLine>()
						where dl.LineStyle != null && dl.LineStyle.Id == a3YDNrHhAAB.Id
						select dl).ToList();
					if (list.Count == 0)
					{
						TaskDialog.Show("Thong bao", "Khong tim thay duong tim tuong nao (HT_WallCenterline) tren View hien tai.");
						return;
					}
					Level genLevel = activeView.GenLevel;
					object obj;
					if (genLevel == null)
					{
						obj = null;
					}
					else
					{
						obj = genLevel.Name;
						if (obj != null)
						{
							goto IL_00c1;
						}
					}
					obj = "";
					goto IL_00c1;
					IL_00c1:
					string text = (string)obj;
					double num = activeView.GenLevel?.Elevation ?? 0.0;
					List<WallOnBeamItem> list2 = new List<WallOnBeamItem>();
					foreach (DetailLine item2 in list)
					{
						if (item2.GeometryCurve is Line line)
						{
							XYZ endPoint = line.GetEndPoint(0);
							XYZ endPoint2 = line.GetEndPoint(1);
							double num2 = Math.Round(UnitUtils.ConvertFromInternalUnits(endPoint.DistanceTo(endPoint2), UnitTypeId.Millimeters), 0);
							if (!(num2 < 50.0))
							{
								double S23DN0Kh7nT = SingleCenterlineThicknessMm;
								Parameter parameter = ((Element)item2).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
								if (parameter != null && !string.IsNullOrWhiteSpace(parameter.AsString()))
								{
									string text2 = parameter.AsString();
									if (text2.StartsWith("HT_T=") && double.TryParse(text2.Substring("HT_T=".Length).Trim(), out var result) && result > 0.0)
									{
										S23DN0Kh7nT = result;
									}
								}
								AnalyticalWallLoadConfig analyticalWallLoadConfig = null;
								if (Configs != null && Configs.Count > 0)
								{
									AnalyticalWallLoadConfig analyticalWallLoadConfig2 = Configs.OrderBy((AnalyticalWallLoadConfig c) => Math.Abs(c.DayGachMem - S23DN0Kh7nT)).FirstOrDefault();
									if (analyticalWallLoadConfig2 != null && Math.Abs(analyticalWallLoadConfig2.DayGachMem - S23DN0Kh7nT) <= 25.0)
									{
										analyticalWallLoadConfig = analyticalWallLoadConfig2;
									}
								}
								double num3;
								if (analyticalWallLoadConfig != null)
								{
									num3 = Math.Round(analyticalWallLoadConfig.DayGachMem / 1000.0 * analyticalWallLoadConfig.TrongLuongRiengGach + analyticalWallLoadConfig.DayVuaTrat / 1000.0 * analyticalWallLoadConfig.TrongLuongRiengVua, 2);
								}
								else
								{
									num3 = ((SelectedConfig == null) ? CurrentAreaLoad : SelectedConfig.GetAreaLoadTC());
								}
								double num4 = PIj9JUQ4aoq(text) - ManualBeamHeight;
								if (!(num4 >= 0.0))
								{
									num4 = 0.0;
								}
								double num5 = Math.Round(num3 * (num4 / 1000.0), 2);
								double globalDoorCoefficient = GlobalDoorCoefficient;
								WallOnBeamItem item = new WallOnBeamItem
								{
									WallIdInLink = ElementId.InvalidElementId,
									LevelName = text,
									LevelElevationFeet = num,
									WallTypeName = ((analyticalWallLoadConfig == null) ? $"Tuong 2D (C:{S23DN0Kh7nT}mm)" : $"Tuong {analyticalWallLoadConfig.TenCauTao} (C:{S23DN0Kh7nT}mm)"),
									WallLength = num2,
									WallHeight = Math.Round(num4, 0),
									Thickness = S23DN0Kh7nT,
									StartPoint = new XYZ(endPoint.X, endPoint.Y, num),
									EndPoint = new XYZ(endPoint2.X, endPoint2.Y, num),
									AreaLoad = num3,
									BaseLineLoad = num5,
									DoorCoefficient = globalDoorCoefficient,
									LineLoad = Math.Round(num5 * globalDoorCoefficient, 2),
									IsRemapped = false,
									RealBeamName = "(Chua quet)",
									DistanceToRealBeam = 0.0
								};
								list2.Add(item);
							}
						}
					}
					if (list2.Count == 0)
					{
						TaskDialog.Show("Thong bao", "Khong trich xuat duoc du lieu tu cac duong tim 2D.");
					}
					else
					{
						WallOnBeamItems.Clear();
						foreach (WallOnBeamItem item3 in list2)
						{
							WallOnBeamItems.Add(item3);
						}
						WallLoadFromLinkService wallLoadFromLinkService2 = new WallLoadFromLinkService(yri9Df36R6u);
						List<WallOnBeamItem> list3 = WallOnBeamItems.ToList();
						wallLoadFromLinkService2.H389bSqtkgB(list3, RemapDistanceThreshold, MaxExtensionDistance, SelectedRevitLoadCase.Id, out var int_, out var int_2);
						WallOnBeamItems.Clear();
						foreach (WallOnBeamItem item4 in list3)
						{
							WallOnBeamItems.Add(item4);
						}
						LinkScanStatus = $"Doc 2D + Gan tai: {int_2} dam thuc, {int_} dam None.";
						TaskDialog.Show("Hoan thanh", $"Da xu ly {list2.Count} doan tuong tu ban ve 2D:\n• {int_2} tai gan dam thuc (≤{RemapDistanceThreshold}mm)\n• {int_} tai tao dam None");
					}
					return;
				}
				catch (Exception ex)
				{
					TaskDialog.Show("Loi Doc 2D", ex.Message);
					LinkScanStatus = "Loi Doc 2D: " + ex.Message;
					return;
				}
			}
			TaskDialog.Show("Thong bao", "Vui long chon Load Case truoc.");
		}
		else
		{
			TaskDialog.Show("Thong bao", "Vui long chuyen sang Plan View de Doc 2D.");
		}
	}

	private ElementId YF29J03pMKs(Document document_1)
	{
		GraphicsStyle graphicsStyle = new FilteredElementCollector(document_1).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle gs) => gs.Name == "HT_WallCenterline" && gs.GraphicsStyleType == GraphicsStyleType.Projection);
		object obj;
		if (graphicsStyle == null)
		{
			Categories categories = document_1.Settings.Categories;
			Category parentCategory = categories.get_Item(BuiltInCategory.OST_Lines);
			using (Transaction transaction = new Transaction(document_1, "Tao LineStyle HT_WallCenterline"))
			{
				transaction.Start();
				Category category = categories.NewSubcategory(parentCategory, "HT_WallCenterline");
				category.LineColor = new Color(byte.MaxValue, 0, byte.MaxValue);
				category.SetLineWeight(3, GraphicsStyleType.Projection);
				transaction.Commit();
			}
			GraphicsStyle? graphicsStyle2 = new FilteredElementCollector(document_1).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle g) => g.Name == "HT_WallCenterline" && g.GraphicsStyleType == GraphicsStyleType.Projection);
			if (graphicsStyle2 == null)
			{
				obj = null;
			}
			else
			{
				obj = graphicsStyle2.Id;
				if (obj != null)
				{
					goto IL_00e4;
				}
			}
			obj = ElementId.InvalidElementId;
			goto IL_00e4;
		}
		return graphicsStyle.Id;
		IL_00e4:
		return (ElementId)obj;
	}

	private void EQV9J2PkHPH(object object_9 = null)
	{
		if (Configs != null && Configs.Count != 0)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Excel Files|*.xlsx",
				Title = "Xuất thuyết minh tải trọng tường",
				FileName = $"TaiTrongTuong_{DateTime.Now:yyyyMMdd}.xlsx"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				try
				{
					WallLoadExcelExporter.Export(saveFileDialog.FileName, Configs.ToList(), LevelItems?.ToList());
					TaskDialog.Show("Thành công", $"Đã xuất {Configs.Count} loại tường ra Excel thành công!");
				}
				catch (Exception ex)
				{
					TaskDialog.Show("Lỗi", "Không thể xuất Excel:\n" + ex.Message);
				}
			}
		}
		else
		{
			TaskDialog.Show("Thông báo", "Chưa có cấu tạo tường nào để xuất.");
		}
	}

	private void vRS9Jf1qqpD(object object_9 = null)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "HTML Document (*.html)|*.html",
			Title = "Lưu thuyết minh Tải Tường HTML (Không đổi tên file)",
			FileName = "ThuyetMinh_WallLoad.html"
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
			WallLoadHtmlReportWriter.B9o9R5354CU(text, this);
			string text2 = Path.Combine(text, "ThuyetMinh_WallLoad.html");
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

	public void Dispose()
	{
	}

	[CompilerGenerated]
	private bool utD9JIHRVvZ(object object_9)
	{
		if (TargetItems.Count > 0)
		{
			return SelectedRevitLoadCase != null;
		}
		return false;
	}

	[CompilerGenerated]
	private bool dW49JytZQkv(object object_9)
	{
		if (!string.IsNullOrEmpty(SelectedEtabsLoadPattern))
		{
			return CurrentAreaLoad > 0.0;
		}
		return false;
	}

	[CompilerGenerated]
	private void zII9JSNe4JV(object object_9)
	{
		vaU9JnqRNQQ(bool_5: true);
	}

	[CompilerGenerated]
	private void IbW9JWe9YmZ(object object_9)
	{
		vaU9JnqRNQQ(bool_5: false);
	}

	[CompilerGenerated]
	private bool Wjc9J86q9NC(object object_9)
	{
		return SelectedLink != null;
	}

	[CompilerGenerated]
	private bool w3g9J5YJoYD(object object_9)
	{
		return SelectedCadLink != null;
	}

	[CompilerGenerated]
	private bool fvt9Ju01tZh(object object_9)
	{
		if (WallOnBeamItems.Count > 0)
		{
			return SelectedRevitLoadCase != null;
		}
		return false;
	}

	[CompilerGenerated]
	private bool BFA9J1o951m(object object_9)
	{
		if (Configs != null)
		{
			return Configs.Count > 0;
		}
		return false;
	}

	[CompilerGenerated]
	private bool tIc9J7r6fji(object object_9)
	{
		if (Configs == null)
		{
			return false;
		}
		return Configs.Count > 0;
	}

	[CompilerGenerated]
	private bool kyn9JOvHyCN(object object_9)
	{
		return WallOnBeamItems.Count > 0;
	}

	[CompilerGenerated]
	private bool JYj9JqCT1UT(object object_9)
	{
		return SelectedRevitLoadCase != null;
	}

	[CompilerGenerated]
	private bool IHu9JgJlVYA(LineLoad lineLoad_0)
	{
		Parameter parameter = ((Element)lineLoad_0).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
		if (parameter == null)
		{
			return false;
		}
		return parameter.AsElementId() == SelectedRevitLoadCase.Id;
	}

	internal static bool k1EpAEQdnl0bg17brvSC()
	{
		return mBkX1nQdVUIG9jhNtd6g == null;
	}
}
