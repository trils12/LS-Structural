using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

public class FloorRebarViewModel : ObservableObject
{
	private readonly UIDocument mTqidOloiqr;

	private readonly object aFEidqZw1OX;

	private readonly FloorRebarDrawingHandler QhlidgqtRsM;

	private readonly ExternalEvent pp8idaZYbUd;

	private FloorRebarSettings aEnidKCT7l4;

	[CompilerGenerated]
	private readonly ObservableCollection<string> aUKidEFXHX8 = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> S4Aid4JQ0Lx = new ObservableCollection<string>();

	private int YgaidoTgLKW;

	private int zgBidk2E2C3;

	private string ftLidAbInG3;

	private double hFWidFnP64W;

	private bool v49idYQGtN8;

	private bool JPIidd6noA0;

	private string JgTidpo4wVA;

	private double vTcidtpC81d;

	private double oltidzqVkrn;

	private double LUfipVNSSCH;

	private double VbAipnXWsmw;

	private double QNqipsOYw2t;

	private double E1aipHesbu4;

	private bool N5FipU7i0KT;

	private double ECVipLxaPcO;

	private bool xHWipC9q3Io;

	private bool PlRipiHtTsx;

	private string xyVipeE98ul;

	private string P07ipl8ICya;

	[CompilerGenerated]
	private double BjyipMNb77N = 1.0;

	[CompilerGenerated]
	private double QXlip9PdJHh;

	[CompilerGenerated]
	private double kdGipxDuRST;

	[CompilerGenerated]
	private double VLVipmhYrmu = 1.0;

	private double JOiipjuVpo2;

	private double I7yipNUPhvg;

	private bool GVZipc9yXwl;

	private bool OsaipT1CalO;

	private double HI8ip3QTySp;

	private bool nexipZ6rIOc;

	private double KfpipP2YtRI;

	private bool O6ripRb9yfe;

	private bool CCvipJW0oMG = true;

	private bool ttnipDQhvOK = true;

	private double HuQipbdwRBy = 25.0;

	private double jMNipvCYB6u = 25.0;

	private double dIPipBWSQbK = 200.0;

	private double NHFipG52Bws = 200.0;

	private double pZXiphi1kE1;

	private double HiZipw7fbpA;

	private bool McsipQuOHOs;

	private bool u5Rip6T1dOZ;

	private double y6DipryQM1u;

	private bool BJeipXurF5R;

	private double TgUip0xZbbJ;

	private int jODip2UhydX;

	[CompilerGenerated]
	private readonly ObservableCollection<string> qBZipfGSg5m;

	private string eB2ipIxYqw7;

	private ObservableCollection<FamilySymbol> C68ipyGyQYv;

	private ObservableCollection<FamilySymbol> BA5ipScepcK;

	private FamilySymbol Vn1ipW4CNfE;

	private FamilySymbol OYrip8dp0B4;

	private FamilySymbol QE2ip5xWxiX;

	private FamilySymbol XUKipuffFO2;

	private FamilySymbol TCiip1Y1JEA;

	private FamilySymbol LZhip7Au32A;

	private FamilySymbol JlgipOJquQA;

	private FamilySymbol FP8ipqIfOO5;

	private FamilySymbol REuipgxvFMt;

	private bool l2fipa1Hhja;

	[CompilerGenerated]
	private readonly ICommand uN0ipKMUNpQ;

	[CompilerGenerated]
	private readonly ICommand nPxipEPloXp;

	[CompilerGenerated]
	private readonly ICommand YFYip45hDVU;

	[CompilerGenerated]
	private readonly ICommand yE2ipoTrp14;

	[CompilerGenerated]
	private readonly ICommand NKlipky2EJn;

	[CompilerGenerated]
	private readonly ICommand yO1ipAcBOea;

	[CompilerGenerated]
	private readonly ICommand vTiipFFJtiV;

	[CompilerGenerated]
	private readonly ICommand EIEipYDLckl;

	[CompilerGenerated]
	private readonly ICommand SVFipd3S5wr;

	[CompilerGenerated]
	private readonly ICommand Le1ippB2GdI;

	[CompilerGenerated]
	private readonly ICommand jwaiptlJ8sN;

	[CompilerGenerated]
	private readonly ICommand BSWipzX9hVr;

	private static object GGGbMvQi5BN0I8Gg58WE;

	public FloorRebarWindow Window => (FloorRebarWindow)aFEidqZw1OX;

	public ObservableCollection<string> RebarOptions
	{
		[CompilerGenerated]
		get
		{
			return aUKidEFXHX8;
		}
	}

	public ObservableCollection<string> LayerPositionOptions
	{
		[CompilerGenerated]
		get
		{
			return S4Aid4JQ0Lx;
		}
	}

	public int SelectedHostModeIndex
	{
		get
		{
			return YgaidoTgLKW;
		}
		set
		{
			int num = Math.Max(0, Math.Min(2, value));
			if (YgaidoTgLKW != num || RebarOptions.Count <= 0)
			{
				YgaidoTgLKW = num;
				AtvidfT2mdh();
				OnPropertyChanged("SelectedHostModeIndex");
				OnPropertyChanged("HostMode");
				OnPropertyChanged("IsHorizontalSlabMode");
				OnPropertyChanged("IsWallMode");
				OnPropertyChanged("IsSlopedSlabMode");
				OnPropertyChanged("CanUseVaryingConstraints");
				OnPropertyChanged("DrawButtonText");
				OnPropertyChanged("HostInstruction");
				OnPropertyChanged("BottomDetailsHeader");
				OnPropertyChanged("TopDetailsHeader");
				OnPropertyChanged("LayerPositionLabel");
			}
		}
	}

	public FloorRebarHostMode HostMode => (FloorRebarHostMode)YgaidoTgLKW;

	public bool IsHorizontalSlabMode => HostMode == FloorRebarHostMode.HorizontalSlab;

	public bool IsWallMode => HostMode == FloorRebarHostMode.VerticalWall;

	public bool IsSlopedSlabMode => HostMode == FloorRebarHostMode.SlopedSlab;

	public string DrawButtonText
	{
		get
		{
			if (IsWallMode)
			{
				return "Vẽ Thép Vách (Pick 4 Điểm)";
			}
			if (!IsSlopedSlabMode)
			{
				return "Vẽ Thép Sàn (Pick 4 Điểm)";
			}
			return "Vẽ Thép Sàn Nghiêng (Pick 4 Điểm)";
		}
	}

	public string HostInstruction
	{
		get
		{
			if (IsWallMode)
			{
				return "Chọn vách thẳng, sau đó pick 4 điểm trên mặt đứng hoặc mặt cắt.";
			}
			if (IsSlopedSlabMode)
			{
				return "Chọn Floor có mặt trên phẳng và nghiêng; điểm pick sẽ được chiếu lên mặt sàn.";
			}
			return "Giữ nguyên quy trình vẽ thép sàn ngang hiện tại.";
		}
	}

	public string BottomDetailsHeader
	{
		get
		{
			if (!IsWallMode)
			{
				return "CHI TIẾT LỚP DƯỚI";
			}
			return "CHI TIẾT MẶT 1";
		}
	}

	public string TopDetailsHeader
	{
		get
		{
			if (!IsWallMode)
			{
				return "CHI TIẾT LỚP TRÊN / THÉP MŨ";
			}
			return "CHI TIẾT MẶT 2";
		}
	}

	public string LayerPositionLabel
	{
		get
		{
			if (IsWallMode)
			{
				return "Mặt sát mép:";
			}
			return "Vị trí lớp:";
		}
	}

	public int SelectedOptionUiIndex
	{
		get
		{
			if (IsWallMode && SelectedOptionIndex == 3)
			{
				return 2;
			}
			return SelectedOptionIndex;
		}
		set
		{
			if (value >= 0)
			{
				SelectedOptionIndex = ((IsWallMode && value == 2) ? 3 : value);
			}
		}
	}

	public int SelectedOptionIndex
	{
		get
		{
			return zgBidk2E2C3;
		}
		set
		{
			int num = Math.Max(0, Math.Min(3, value));
			if (IsWallMode && num == 2)
			{
				num = 0;
			}
			zgBidk2E2C3 = num;
			OnPropertyChanged("SelectedOptionIndex");
			OnPropertyChanged("IsHatBarSelected");
			OnPropertyChanged("IsBottomSettingsVisible");
			OnPropertyChanged("IsTopSettingsVisible");
			OnPropertyChanged("CanUseVaryingConstraints");
			OnPropertyChanged("SelectedOptionUiIndex");
			En4id7s5mn9();
		}
	}

	public bool IsHatBarSelected => zgBidk2E2C3 == 2;

	public bool IsBottomSettingsVisible
	{
		get
		{
			if (zgBidk2E2C3 == 0)
			{
				return true;
			}
			return zgBidk2E2C3 == 3;
		}
	}

	public bool IsTopSettingsVisible
	{
		get
		{
			if (zgBidk2E2C3 == 1 || zgBidk2E2C3 == 2)
			{
				return true;
			}
			return zgBidk2E2C3 == 3;
		}
	}

	public bool CanUseVaryingConstraints
	{
		get
		{
			if (IsHorizontalSlabMode)
			{
				return !IsHatBarSelected;
			}
			return false;
		}
	}

	public string MainDiameter
	{
		get
		{
			return ftLidAbInG3;
		}
		set
		{
			ftLidAbInG3 = value;
			OnPropertyChanged("MainDiameter");
		}
	}

	public double MainSpacing
	{
		get
		{
			return hFWidFnP64W;
		}
		set
		{
			hFWidFnP64W = value;
			OnPropertyChanged("MainSpacing");
		}
	}

	public bool UseVaryingConstraints
	{
		get
		{
			return v49idYQGtN8;
		}
		set
		{
			v49idYQGtN8 = value;
			OnPropertyChanged("UseVaryingConstraints");
		}
	}

	public bool DrawDistributionBar
	{
		get
		{
			return JPIidd6noA0;
		}
		set
		{
			JPIidd6noA0 = value;
			OnPropertyChanged("DrawDistributionBar");
		}
	}

	public string DistDiameter
	{
		get
		{
			return JgTidpo4wVA;
		}
		set
		{
			JgTidpo4wVA = value;
			OnPropertyChanged("DistDiameter");
		}
	}

	public double DistSpacing
	{
		get
		{
			return vTcidtpC81d;
		}
		set
		{
			vTcidtpC81d = value;
			OnPropertyChanged("DistSpacing");
		}
	}

	public double Cover
	{
		get
		{
			return oltidzqVkrn;
		}
		set
		{
			oltidzqVkrn = value;
			OnPropertyChanged("Cover");
		}
	}

	public double RoundingIncrement
	{
		get
		{
			return LUfipVNSSCH;
		}
		set
		{
			LUfipVNSSCH = value;
			OnPropertyChanged("RoundingIncrement");
		}
	}

	public double TagDistance2Layer
	{
		get
		{
			return VbAipnXWsmw;
		}
		set
		{
			VbAipnXWsmw = value;
			OnPropertyChanged("TagDistance2Layer");
		}
	}

	public double TagOffsetX
	{
		get
		{
			return QNqipsOYw2t;
		}
		set
		{
			QNqipsOYw2t = value;
			OnPropertyChanged("TagOffsetX");
		}
	}

	public double TagOffsetY
	{
		get
		{
			return E1aipHesbu4;
		}
		set
		{
			E1aipHesbu4 = value;
			OnPropertyChanged("TagOffsetY");
		}
	}

	public bool IsAutoDimL4Zones
	{
		get
		{
			return N5FipU7i0KT;
		}
		set
		{
			N5FipU7i0KT = value;
			OnPropertyChanged("IsAutoDimL4Zones");
		}
	}

	public double DraftDimOffset
	{
		get
		{
			return ECVipLxaPcO;
		}
		set
		{
			ECVipLxaPcO = value;
			OnPropertyChanged("DraftDimOffset");
		}
	}

	public bool IsSlantedMode
	{
		get
		{
			return xHWipC9q3Io;
		}
		set
		{
			xHWipC9q3Io = value;
			OnPropertyChanged("IsSlantedMode");
		}
	}

	public bool Is3PointDraftLine
	{
		get
		{
			return PlRipiHtTsx;
		}
		set
		{
			PlRipiHtTsx = value;
			OnPropertyChanged("Is3PointDraftLine");
		}
	}

	public string SlantedAxisXDisplay
	{
		get
		{
			return xyVipeE98ul;
		}
		set
		{
			xyVipeE98ul = value;
			OnPropertyChanged("SlantedAxisXDisplay");
		}
	}

	public string SlantedAxisYDisplay
	{
		get
		{
			return P07ipl8ICya;
		}
		set
		{
			P07ipl8ICya = value;
			OnPropertyChanged("SlantedAxisYDisplay");
		}
	}

	public double SlantedAxisX_X
	{
		[CompilerGenerated]
		get
		{
			return BjyipMNb77N;
		}
		[CompilerGenerated]
		set
		{
			BjyipMNb77N = value;
		}
	}

	public double SlantedAxisX_Y
	{
		[CompilerGenerated]
		get
		{
			return QXlip9PdJHh;
		}
		[CompilerGenerated]
		set
		{
			QXlip9PdJHh = value;
		}
	}

	public double SlantedAxisY_X
	{
		[CompilerGenerated]
		get
		{
			return kdGipxDuRST;
		}
		[CompilerGenerated]
		set
		{
			kdGipxDuRST = value;
		}
	}

	public double SlantedAxisY_Y
	{
		[CompilerGenerated]
		get
		{
			return VLVipmhYrmu;
		}
		[CompilerGenerated]
		set
		{
			VLVipmhYrmu = value;
		}
	}

	public double CoverEnd1Bottom
	{
		get
		{
			return JOiipjuVpo2;
		}
		set
		{
			JOiipjuVpo2 = value;
			OnPropertyChanged("CoverEnd1Bottom");
		}
	}

	public double CoverEnd2Bottom
	{
		get
		{
			return I7yipNUPhvg;
		}
		set
		{
			I7yipNUPhvg = value;
			OnPropertyChanged("CoverEnd2Bottom");
		}
	}

	public bool IsHook180Bottom
	{
		get
		{
			return GVZipc9yXwl;
		}
		set
		{
			GVZipc9yXwl = value;
			OnPropertyChanged("IsHook180Bottom");
		}
	}

	public bool IsCreateHook1Bottom
	{
		get
		{
			return OsaipT1CalO;
		}
		set
		{
			OsaipT1CalO = value;
			OnPropertyChanged("IsCreateHook1Bottom");
		}
	}

	public double HookLength1Bottom
	{
		get
		{
			return HI8ip3QTySp;
		}
		set
		{
			HI8ip3QTySp = value;
			OnPropertyChanged("HookLength1Bottom");
		}
	}

	public bool IsCreateHook2Bottom
	{
		get
		{
			return nexipZ6rIOc;
		}
		set
		{
			nexipZ6rIOc = value;
			OnPropertyChanged("IsCreateHook2Bottom");
		}
	}

	public double HookLength2Bottom
	{
		get
		{
			return KfpipP2YtRI;
		}
		set
		{
			KfpipP2YtRI = value;
			OnPropertyChanged("HookLength2Bottom");
		}
	}

	public bool IsSlabAnchorTop
	{
		get
		{
			return O6ripRb9yfe;
		}
		set
		{
			if (O6ripRb9yfe != value)
			{
				O6ripRb9yfe = value;
				OnPropertyChanged("IsSlabAnchorTop");
				if (!O6ripRb9yfe)
				{
					IsCreateHook1Top = CCvipJW0oMG;
					IsCreateHook2Top = ttnipDQhvOK;
					CoverEnd1Top = HuQipbdwRBy;
					CoverEnd2Top = jMNipvCYB6u;
					HookLength1Top = dIPipBWSQbK;
					HookLength2Top = NHFipG52Bws;
					return;
				}
				CCvipJW0oMG = IsCreateHook1Top;
				ttnipDQhvOK = IsCreateHook2Top;
				HuQipbdwRBy = CoverEnd1Top;
				jMNipvCYB6u = CoverEnd2Top;
				dIPipBWSQbK = HookLength1Top;
				NHFipG52Bws = HookLength2Top;
				IsCreateHook1Top = true;
				IsCreateHook2Top = true;
				CoverEnd1Top = 0.0;
				CoverEnd2Top = 0.0;
				double hookLength2Top = (HookLength1Top = Math.Min(HookLength1Top, HookLength2Top));
				HookLength2Top = hookLength2Top;
			}
		}
	}

	public double CoverEnd1Top
	{
		get
		{
			return pZXiphi1kE1;
		}
		set
		{
			pZXiphi1kE1 = value;
			OnPropertyChanged("CoverEnd1Top");
		}
	}

	public double CoverEnd2Top
	{
		get
		{
			return HiZipw7fbpA;
		}
		set
		{
			HiZipw7fbpA = value;
			OnPropertyChanged("CoverEnd2Top");
		}
	}

	public bool IsHook180Top
	{
		get
		{
			return McsipQuOHOs;
		}
		set
		{
			McsipQuOHOs = value;
			OnPropertyChanged("IsHook180Top");
		}
	}

	public bool IsCreateHook1Top
	{
		get
		{
			return u5Rip6T1dOZ;
		}
		set
		{
			u5Rip6T1dOZ = value;
			OnPropertyChanged("IsCreateHook1Top");
		}
	}

	public double HookLength1Top
	{
		get
		{
			return y6DipryQM1u;
		}
		set
		{
			y6DipryQM1u = value;
			OnPropertyChanged("HookLength1Top");
		}
	}

	public bool IsCreateHook2Top
	{
		get
		{
			return BJeipXurF5R;
		}
		set
		{
			BJeipXurF5R = value;
			OnPropertyChanged("IsCreateHook2Top");
		}
	}

	public double HookLength2Top
	{
		get
		{
			return TgUip0xZbbJ;
		}
		set
		{
			TgUip0xZbbJ = value;
			OnPropertyChanged("HookLength2Top");
		}
	}

	public int LayerIndex
	{
		get
		{
			return jODip2UhydX;
		}
		set
		{
			jODip2UhydX = value;
			OnPropertyChanged("LayerIndex");
		}
	}

	public ObservableCollection<string> AvailableLineStyles
	{
		[CompilerGenerated]
		get
		{
			return qBZipfGSg5m;
		}
	}

	public string SelectedLineStyle
	{
		get
		{
			return eB2ipIxYqw7;
		}
		set
		{
			eB2ipIxYqw7 = value;
			OnPropertyChanged("SelectedLineStyle");
		}
	}

	public ObservableCollection<FamilySymbol> SlabRebarTagTypes
	{
		get
		{
			return C68ipyGyQYv;
		}
		set
		{
			C68ipyGyQYv = value;
			OnPropertyChanged("SlabRebarTagTypes");
		}
	}

	public ObservableCollection<FamilySymbol> DetailItemTypes
	{
		get
		{
			return BA5ipScepcK;
		}
		set
		{
			BA5ipScepcK = value;
			OnPropertyChanged("DetailItemTypes");
		}
	}

	public FamilySymbol SelectedSlabTagType
	{
		get
		{
			return Vn1ipW4CNfE;
		}
		set
		{
			Vn1ipW4CNfE = value;
			OnPropertyChanged("SelectedSlabTagType");
		}
	}

	public FamilySymbol SelectedSlabBottomFamily
	{
		get
		{
			return OYrip8dp0B4;
		}
		set
		{
			OYrip8dp0B4 = value;
			OnPropertyChanged("SelectedSlabBottomFamily");
		}
	}

	public FamilySymbol SelectedSlabTopFamily
	{
		get
		{
			return QE2ip5xWxiX;
		}
		set
		{
			QE2ip5xWxiX = value;
			OnPropertyChanged("SelectedSlabTopFamily");
		}
	}

	public FamilySymbol SelectedSlabHatFamily
	{
		get
		{
			return XUKipuffFO2;
		}
		set
		{
			XUKipuffFO2 = value;
			OnPropertyChanged("SelectedSlabHatFamily");
		}
	}

	public FamilySymbol SelectedSlab2LayerFamily
	{
		get
		{
			return TCiip1Y1JEA;
		}
		set
		{
			TCiip1Y1JEA = value;
			OnPropertyChanged("SelectedSlab2LayerFamily");
		}
	}

	public FamilySymbol SelectedWallFamily
	{
		get
		{
			return LZhip7Au32A;
		}
		set
		{
			LZhip7Au32A = value;
			OnPropertyChanged("SelectedWallFamily");
		}
	}

	public FamilySymbol SelectedWall2FaceFamily
	{
		get
		{
			return JlgipOJquQA;
		}
		set
		{
			JlgipOJquQA = value;
			OnPropertyChanged("SelectedWall2FaceFamily");
		}
	}

	public FamilySymbol SelectedSlopedSlabFamily
	{
		get
		{
			return FP8ipqIfOO5;
		}
		set
		{
			FP8ipqIfOO5 = value;
			OnPropertyChanged("SelectedSlopedSlabFamily");
		}
	}

	public FamilySymbol SelectedSlopedSlab2LayerFamily
	{
		get
		{
			return REuipgxvFMt;
		}
		set
		{
			REuipgxvFMt = value;
			OnPropertyChanged("SelectedSlopedSlab2LayerFamily");
		}
	}

	public bool IsAutoTag
	{
		get
		{
			return l2fipa1Hhja;
		}
		set
		{
			l2fipa1Hhja = value;
			OnPropertyChanged("IsAutoTag");
		}
	}

	public ICommand DrawL4ZonesCommand
	{
		[CompilerGenerated]
		get
		{
			return uN0ipKMUNpQ;
		}
	}

	public ICommand AutoDimL4ZonesCommand
	{
		[CompilerGenerated]
		get
		{
			return nPxipEPloXp;
		}
	}

	public ICommand DrawRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return YFYip45hDVU;
		}
	}

	public ICommand SwapHooksTopCommand
	{
		[CompilerGenerated]
		get
		{
			return yE2ipoTrp14;
		}
	}

	public ICommand SwapHooksBottomCommand
	{
		[CompilerGenerated]
		get
		{
			return NKlipky2EJn;
		}
	}

	public ICommand SetSlantedAxisXCommand
	{
		[CompilerGenerated]
		get
		{
			return yO1ipAcBOea;
		}
	}

	public ICommand SetSlantedAxisYCommand
	{
		[CompilerGenerated]
		get
		{
			return vTiipFFJtiV;
		}
	}

	public ICommand AutoCrankRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return EIEipYDLckl;
		}
	}

	public ICommand SaveTagSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return SVFipd3S5wr;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return Le1ippB2GdI;
		}
	}

	public ICommand LoadFamily2DCommand
	{
		[CompilerGenerated]
		get
		{
			return jwaiptlJ8sN;
		}
	}

	public ICommand OpenConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return BSWipzX9hVr;
		}
	}

	public FloorRebarViewModel(UIDocument uidocument_0, FloorRebarWindow floorRebarWindow_0)
	{
		mTqidOloiqr = uidocument_0;
		aFEidqZw1OX = floorRebarWindow_0;
		aEnidKCT7l4 = FloorRebarSettings.Load();
		FloorRebarCreator.NSKeVH1Wcx0(uidocument_0.Document, bool_0: false);
		qBZipfGSg5m = new ObservableCollection<string>();
		Category category = Category.GetCategory(mTqidOloiqr.Document, BuiltInCategory.OST_Lines);
		if (category != null)
		{
			foreach (string item in (from Category c in category.SubCategories
				select c.Name into n
				orderby n
				select n).ToList())
			{
				AvailableLineStyles.Add(item);
			}
		}
		BMbidIyeFO1();
		QhlidgqtRsM = new FloorRebarDrawingHandler(mTqidOloiqr, this);
		pp8idaZYbUd = ExternalEvent.Create(QhlidgqtRsM);
		IsAutoDimL4Zones = aEnidKCT7l4.IsAutoDimL4Zones;
		uN0ipKMUNpQ = new RelayCommand(t3bidvQpfLf);
		nPxipEPloXp = new RelayCommand(XOFidB9fSf5);
		YFYip45hDVU = new RelayCommand(kT4idGqtibE);
		yE2ipoTrp14 = new RelayCommand(bq5idhmUisI);
		NKlipky2EJn = new RelayCommand(Aaxidwgd1s3);
		yO1ipAcBOea = new RelayCommand(B3aidJ8CR7B);
		vTiipFFJtiV = new RelayCommand(W7qidDtpM6B);
		EIEipYDLckl = new RelayCommand(PyvidbQDxLC);
		SVFipd3S5wr = new RelayCommand(UCsidQDCOhG);
		Le1ippB2GdI = new RelayCommand(Mvnid6K3sdZ);
		jwaiptlJ8sN = new RelayCommand(ANmidrEj3hF);
		BSWipzX9hVr = new RelayCommand(HJHidXxwsU5);
	}

	private void B3aidJ8CR7B(object object_3)
	{
		N7yid0i1b87(FloorRebarActionType.SetSlantedAxisX, bool_15: true);
	}

	private void W7qidDtpM6B(object object_3)
	{
		N7yid0i1b87(FloorRebarActionType.SetSlantedAxisY, bool_15: true);
	}

	private void PyvidbQDxLC(object object_3)
	{
		N7yid0i1b87(FloorRebarActionType.AutoCrank, bool_15: true);
	}

	private void t3bidvQpfLf(object object_3)
	{
		N7yid0i1b87(FloorRebarActionType.DrawL4Zones, bool_15: true);
	}

	private void XOFidB9fSf5(object object_3)
	{
		N7yid0i1b87(FloorRebarActionType.AutoDimL4Zones, bool_15: true);
	}

	private void kT4idGqtibE(object object_3)
	{
		N7yid0i1b87(FloorRebarActionType.DrawRebar, bool_15: true);
	}

	private void bq5idhmUisI(object object_3)
	{
		bool isCreateHook1Top = IsCreateHook1Top;
		double hookLength1Top = HookLength1Top;
		double coverEnd1Top = CoverEnd1Top;
		IsCreateHook1Top = IsCreateHook2Top;
		HookLength1Top = HookLength2Top;
		CoverEnd1Top = CoverEnd2Top;
		IsCreateHook2Top = isCreateHook1Top;
		HookLength2Top = hookLength1Top;
		CoverEnd2Top = coverEnd1Top;
	}

	private void Aaxidwgd1s3(object object_3)
	{
		bool isCreateHook1Bottom = IsCreateHook1Bottom;
		double hookLength1Bottom = HookLength1Bottom;
		double coverEnd1Bottom = CoverEnd1Bottom;
		IsCreateHook1Bottom = IsCreateHook2Bottom;
		HookLength1Bottom = HookLength2Bottom;
		CoverEnd1Bottom = CoverEnd2Bottom;
		IsCreateHook2Bottom = isCreateHook1Bottom;
		HookLength2Bottom = hookLength1Bottom;
		CoverEnd2Bottom = coverEnd1Bottom;
	}

	private void UCsidQDCOhG(object object_3)
	{
		tPPid14DmaR(SelectedOptionIndex);
		aEnidKCT7l4.Save();
		string text = "Loại Thép";
		switch (SelectedOptionIndex)
		{
		case 3:
			text = "Thép 2 Lớp";
			break;
		case 1:
			text = "Thép Lớp Trên";
			break;
		case 2:
			text = "Thép Mũ";
			break;
		case 0:
			text = "Thép Lớp Dưới";
			break;
		}
		TaskDialog.Show("Thành công", "Đã lưu vị trí dịch Tag cho " + text + ".");
	}

	private void Mvnid6K3sdZ(object object_3)
	{
		TBIidu5mkTl();
		((Window)aFEidqZw1OX).Close();
	}

	private void ANmidrEj3hF(object object_3)
	{
		N7yid0i1b87(FloorRebarActionType.LoadFamily2D, bool_15: false);
	}

	private void HJHidXxwsU5(object object_3)
	{
		FloorRebarConfigWindow floorRebarConfigWindow2 = new FloorRebarConfigWindow(this);
		floorRebarConfigWindow2.Owner = (Window)aFEidqZw1OX;
		floorRebarConfigWindow2.ShowDialog();
	}

	private void N7yid0i1b87(FloorRebarActionType floorRebarActionType_0, bool bool_15)
	{
		TBIidu5mkTl();
		QhlidgqtRsM.CurrentAction = floorRebarActionType_0;
		if (bool_15 && ((UIElement)aFEidqZw1OX).IsVisible)
		{
			((Window)aFEidqZw1OX).Hide();
		}
		if (pp8idaZYbUd.Raise() != ExternalEventRequest.Accepted)
		{
			gZXid2qJq0v();
			TaskDialog.Show("HT Structural", "Revit đang bận nên chưa nhận yêu cầu. Vui lòng thử lại.");
		}
	}

	internal void gZXid2qJq0v()
	{
		if (aFEidqZw1OX != null)
		{
			if (!((UIElement)aFEidqZw1OX).IsVisible)
			{
				((Window)aFEidqZw1OX).Show();
			}
			if (((Window)aFEidqZw1OX).WindowState == WindowState.Minimized)
			{
				((Window)aFEidqZw1OX).WindowState = WindowState.Normal;
			}
			((Window)aFEidqZw1OX).Activate();
		}
	}

	private void AtvidfT2mdh()
	{
		int selectedOptionIndex = SelectedOptionIndex;
		RebarOptions.Clear();
		LayerPositionOptions.Clear();
		if (!IsWallMode)
		{
			if (IsSlopedSlabMode)
			{
				RebarOptions.Add("Thép Lớp Dưới");
				RebarOptions.Add("Thép Lớp Trên");
				RebarOptions.Add("Thép Mũ");
				RebarOptions.Add("Thép 2 Lớp (Trên & Dưới)");
				LayerPositionOptions.Add("Phương dốc sát mặt (Lớp Ngoài)");
				LayerPositionOptions.Add("Phương ngang dốc sát mặt (Lớp Ngoài)");
			}
			else
			{
				RebarOptions.Add("Thép Lớp Dưới");
				RebarOptions.Add("Thép Lớp Trên");
				RebarOptions.Add("Thép Mũ");
				RebarOptions.Add("Thép 2 Lớp (Trên & Dưới)");
				LayerPositionOptions.Add("Phương X sát mép (Lớp Ngoài)");
				LayerPositionOptions.Add("Phương Y sát mép (Lớp Ngoài)");
			}
		}
		else
		{
			RebarOptions.Add("Thép Mặt 1");
			RebarOptions.Add("Thép Mặt 2");
			RebarOptions.Add("Thép 2 Mặt");
			LayerPositionOptions.Add("Phương ngang sát mặt (Lớp Ngoài)");
			LayerPositionOptions.Add("Phương đứng sát mặt (Lớp Ngoài)");
			if (selectedOptionIndex == 2)
			{
				SelectedOptionIndex = 0;
			}
		}
		OnPropertyChanged("RebarOptions");
		OnPropertyChanged("LayerPositionOptions");
		OnPropertyChanged("SelectedOptionUiIndex");
	}

	private void BMbidIyeFO1()
	{
		SelectedHostModeIndex = aEnidKCT7l4.SelectedHostModeIndex;
		SelectedOptionIndex = aEnidKCT7l4.SelectedOptionIndex;
		MainDiameter = aEnidKCT7l4.MainDiameter;
		MainSpacing = aEnidKCT7l4.MainSpacing;
		UseVaryingConstraints = aEnidKCT7l4.UseVaryingConstraints;
		DrawDistributionBar = aEnidKCT7l4.DrawDistributionBar;
		DistDiameter = aEnidKCT7l4.DistDiameter;
		DistSpacing = aEnidKCT7l4.DistSpacing;
		Cover = aEnidKCT7l4.Cover;
		CoverEnd1Bottom = aEnidKCT7l4.CoverEnd1Bottom;
		CoverEnd2Bottom = aEnidKCT7l4.CoverEnd2Bottom;
		IsHook180Bottom = aEnidKCT7l4.IsHook180Bottom;
		IsCreateHook1Bottom = aEnidKCT7l4.IsCreateHook1Bottom;
		HookLength1Bottom = aEnidKCT7l4.HookLength1Bottom;
		IsCreateHook2Bottom = aEnidKCT7l4.IsCreateHook2Bottom;
		HookLength2Bottom = aEnidKCT7l4.HookLength2Bottom;
		CoverEnd1Top = aEnidKCT7l4.CoverEnd1Top;
		CoverEnd2Top = aEnidKCT7l4.CoverEnd2Top;
		IsHook180Top = aEnidKCT7l4.IsHook180Top;
		IsCreateHook1Top = aEnidKCT7l4.IsCreateHook1Top;
		HookLength1Top = aEnidKCT7l4.HookLength1Top;
		IsCreateHook2Top = aEnidKCT7l4.IsCreateHook2Top;
		HookLength2Top = aEnidKCT7l4.HookLength2Top;
		CCvipJW0oMG = aEnidKCT7l4.BakIsCreateHook1Top;
		ttnipDQhvOK = aEnidKCT7l4.BakIsCreateHook2Top;
		HuQipbdwRBy = aEnidKCT7l4.BakCoverEnd1Top;
		jMNipvCYB6u = aEnidKCT7l4.BakCoverEnd2Top;
		dIPipBWSQbK = aEnidKCT7l4.BakHookLength1Top;
		NHFipG52Bws = aEnidKCT7l4.BakHookLength2Top;
		O6ripRb9yfe = aEnidKCT7l4.IsSlabAnchorTop;
		OnPropertyChanged("IsSlabAnchorTop");
		LayerIndex = aEnidKCT7l4.LayerIndex;
		RoundingIncrement = aEnidKCT7l4.RoundingIncrement;
		En4id7s5mn9();
		SelectedLineStyle = aEnidKCT7l4.SelectedLineStyle;
		IsAutoDimL4Zones = aEnidKCT7l4.IsAutoDimL4Zones;
		DraftDimOffset = aEnidKCT7l4.DraftDimOffset;
		IsSlantedMode = aEnidKCT7l4.IsSlantedMode;
		Is3PointDraftLine = aEnidKCT7l4.Is3PointDraftLine;
		SlantedAxisX_X = aEnidKCT7l4.SlantedAxisX_X;
		SlantedAxisX_Y = aEnidKCT7l4.SlantedAxisX_Y;
		SlantedAxisY_X = aEnidKCT7l4.SlantedAxisY_X;
		SlantedAxisY_Y = aEnidKCT7l4.SlantedAxisY_Y;
		mSbid5wyYSn();
		List<FamilySymbol> list = (from FamilySymbol x in new FilteredElementCollector(mTqidOloiqr.Document).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags)
			orderby x.Name
			select x).ToList();
		SlabRebarTagTypes = new ObservableCollection<FamilySymbol>(list);
		List<FamilySymbol> list2 = (from FamilySymbol x in new FilteredElementCollector(mTqidOloiqr.Document).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
			orderby x.Name
			select x).ToList();
		DetailItemTypes = new ObservableCollection<FamilySymbol>(list2);
		IsAutoTag = aEnidKCT7l4.IsAutoTag;
		SelectedSlabTagType = krgidWOc1PO(aEnidKCT7l4.SlabRebarTagTypeName);
		SelectedSlabBottomFamily = VrJidSei30i(aEnidKCT7l4.SlabBottomFamilyName, "LopDuoi");
		SelectedSlabTopFamily = VrJidSei30i(aEnidKCT7l4.SlabTopFamilyName, "LopTren");
		SelectedSlabHatFamily = VrJidSei30i(aEnidKCT7l4.SlabHatFamilyName, "LopTren");
		SelectedSlab2LayerFamily = VrJidSei30i(aEnidKCT7l4.Slab2LayerFamilyName, "2Lop");
		SelectedWallFamily = F11idyNTx1M(aEnidKCT7l4.WallFamilyName, SelectedSlabTopFamily);
		SelectedWall2FaceFamily = F11idyNTx1M(aEnidKCT7l4.Wall2FaceFamilyName, SelectedSlab2LayerFamily);
		SelectedSlopedSlabFamily = F11idyNTx1M(aEnidKCT7l4.SlopedSlabFamilyName, SelectedSlabTopFamily);
		SelectedSlopedSlab2LayerFamily = F11idyNTx1M(aEnidKCT7l4.SlopedSlab2LayerFamilyName, SelectedSlab2LayerFamily);
	}

	private FamilySymbol F11idyNTx1M(string string_5, FamilySymbol familySymbol_9)
	{
		if (!string.IsNullOrWhiteSpace(string_5))
		{
			FamilySymbol familySymbol = DetailItemTypes.FirstOrDefault((FamilySymbol x) => x.Name == string_5 || x.Family?.Name == string_5);
			if (familySymbol != null)
			{
				return familySymbol;
			}
		}
		return familySymbol_9 ?? DetailItemTypes.FirstOrDefault();
	}

	private FamilySymbol VrJidSei30i(string string_5, string string_6)
	{
		if (!string.IsNullOrEmpty(string_5) && !string_5.StartsWith("@") && !string_5.Contains("ChiaThepSan"))
		{
			FamilySymbol familySymbol = DetailItemTypes.FirstOrDefault((FamilySymbol x) => x.Name == string_5 || x.Family?.Name == string_5);
			if (familySymbol != null)
			{
				return familySymbol;
			}
		}
		FamilySymbol familySymbol2 = DetailItemTypes.FirstOrDefault((FamilySymbol x) =>
		{
			if (x.Name.Contains(string_6))
			{
				return true;
			}
			return x.Family?.Name != null && x.Family.Name.Contains(string_6);
		});
		if (familySymbol2 != null)
		{
			return familySymbol2;
		}
		familySymbol2 = DetailItemTypes.FirstOrDefault((FamilySymbol x) =>
		{
			if (x.Name.Contains("HT_ThepSan"))
			{
				return true;
			}
			return x.Family?.Name != null && x.Family.Name.Contains("HT_ThepSan");
		});
		if (familySymbol2 == null)
		{
			return DetailItemTypes.FirstOrDefault();
		}
		return familySymbol2;
	}

	private FamilySymbol krgidWOc1PO(string string_5)
	{
		if (!string.IsNullOrEmpty(string_5) && !string_5.StartsWith("@"))
		{
			FamilySymbol familySymbol = SlabRebarTagTypes.FirstOrDefault((FamilySymbol x) =>
			{
				if (!(x.Name == string_5))
				{
					return false;
				}
				return string.IsNullOrWhiteSpace(aEnidKCT7l4.SlabRebarTagFamilyName) || x.FamilyName == aEnidKCT7l4.SlabRebarTagFamilyName;
			});
			if (familySymbol != null)
			{
				return familySymbol;
			}
		}
		FamilySymbol familySymbol2 = SlabRebarTagTypes.FirstOrDefault((FamilySymbol x) => x.Name.Contains("ThepSan"));
		if (familySymbol2 == null)
		{
			familySymbol2 = SlabRebarTagTypes.FirstOrDefault((FamilySymbol x) => x.Name.Contains("RebarTag"));
			if (familySymbol2 == null)
			{
				return SlabRebarTagTypes.FirstOrDefault();
			}
			return familySymbol2;
		}
		return familySymbol2;
	}

	public void umHid8MEHh0()
	{
		List<FamilySymbol> list = (from FamilySymbol x in new FilteredElementCollector(mTqidOloiqr.Document).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags)
			orderby x.Name
			select x).ToList();
		SlabRebarTagTypes = new ObservableCollection<FamilySymbol>(list);
		List<FamilySymbol> list2 = (from FamilySymbol x in new FilteredElementCollector(mTqidOloiqr.Document).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
			orderby x.Name
			select x).ToList();
		DetailItemTypes = new ObservableCollection<FamilySymbol>(list2);
		SelectedSlabTagType = krgidWOc1PO(aEnidKCT7l4.SlabRebarTagTypeName);
		SelectedSlabBottomFamily = VrJidSei30i(aEnidKCT7l4.SlabBottomFamilyName, "LopDuoi");
		SelectedSlabTopFamily = VrJidSei30i(aEnidKCT7l4.SlabTopFamilyName, "LopTren");
		SelectedSlabHatFamily = VrJidSei30i(aEnidKCT7l4.SlabHatFamilyName, "LopTren");
		SelectedSlab2LayerFamily = VrJidSei30i(aEnidKCT7l4.Slab2LayerFamilyName, "2Lop");
		SelectedWallFamily = F11idyNTx1M(aEnidKCT7l4.WallFamilyName, SelectedSlabTopFamily);
		SelectedWall2FaceFamily = F11idyNTx1M(aEnidKCT7l4.Wall2FaceFamilyName, SelectedSlab2LayerFamily);
		SelectedSlopedSlabFamily = F11idyNTx1M(aEnidKCT7l4.SlopedSlabFamilyName, SelectedSlabTopFamily);
		SelectedSlopedSlab2LayerFamily = F11idyNTx1M(aEnidKCT7l4.SlopedSlab2LayerFamilyName, SelectedSlab2LayerFamily);
	}

	private void mSbid5wyYSn()
	{
		double num = Math.Round(Math.Atan2(SlantedAxisX_Y, SlantedAxisX_X) * 180.0 / Math.PI, 1);
		if (!(num >= 0.0))
		{
			num += 360.0;
		}
		SlantedAxisXDisplay = $"X Xiên ({num}°)";
		double num2 = Math.Round(Math.Atan2(SlantedAxisY_Y, SlantedAxisY_X) * 180.0 / Math.PI, 1);
		if (num2 < 0.0)
		{
			num2 += 360.0;
		}
		SlantedAxisYDisplay = $"Y Xiên ({num2}°)";
	}

	private void TBIidu5mkTl()
	{
		aEnidKCT7l4.SelectedHostModeIndex = SelectedHostModeIndex;
		aEnidKCT7l4.SelectedOptionIndex = SelectedOptionIndex;
		aEnidKCT7l4.MainDiameter = MainDiameter;
		aEnidKCT7l4.MainSpacing = MainSpacing;
		aEnidKCT7l4.UseVaryingConstraints = UseVaryingConstraints;
		aEnidKCT7l4.DrawDistributionBar = DrawDistributionBar;
		aEnidKCT7l4.DistDiameter = DistDiameter;
		aEnidKCT7l4.DistSpacing = DistSpacing;
		aEnidKCT7l4.Cover = Cover;
		aEnidKCT7l4.CoverEnd1Bottom = CoverEnd1Bottom;
		aEnidKCT7l4.CoverEnd2Bottom = CoverEnd2Bottom;
		aEnidKCT7l4.IsHook180Bottom = IsHook180Bottom;
		aEnidKCT7l4.IsCreateHook1Bottom = IsCreateHook1Bottom;
		aEnidKCT7l4.HookLength1Bottom = HookLength1Bottom;
		aEnidKCT7l4.IsCreateHook2Bottom = IsCreateHook2Bottom;
		aEnidKCT7l4.HookLength2Bottom = HookLength2Bottom;
		aEnidKCT7l4.CoverEnd1Top = CoverEnd1Top;
		aEnidKCT7l4.CoverEnd2Top = CoverEnd2Top;
		aEnidKCT7l4.IsHook180Top = IsHook180Top;
		aEnidKCT7l4.IsCreateHook1Top = IsCreateHook1Top;
		aEnidKCT7l4.HookLength1Top = HookLength1Top;
		aEnidKCT7l4.IsCreateHook2Top = IsCreateHook2Top;
		aEnidKCT7l4.HookLength2Top = HookLength2Top;
		aEnidKCT7l4.IsSlabAnchorTop = IsSlabAnchorTop;
		aEnidKCT7l4.BakIsCreateHook1Top = CCvipJW0oMG;
		aEnidKCT7l4.BakIsCreateHook2Top = ttnipDQhvOK;
		aEnidKCT7l4.BakCoverEnd1Top = HuQipbdwRBy;
		aEnidKCT7l4.BakCoverEnd2Top = jMNipvCYB6u;
		aEnidKCT7l4.BakHookLength1Top = dIPipBWSQbK;
		aEnidKCT7l4.BakHookLength2Top = NHFipG52Bws;
		aEnidKCT7l4.LayerIndex = LayerIndex;
		aEnidKCT7l4.RoundingIncrement = RoundingIncrement;
		tPPid14DmaR(SelectedOptionIndex);
		aEnidKCT7l4.SelectedLineStyle = SelectedLineStyle;
		aEnidKCT7l4.IsAutoDimL4Zones = IsAutoDimL4Zones;
		aEnidKCT7l4.DraftDimOffset = DraftDimOffset;
		aEnidKCT7l4.IsSlantedMode = IsSlantedMode;
		aEnidKCT7l4.Is3PointDraftLine = Is3PointDraftLine;
		aEnidKCT7l4.SlantedAxisX_X = SlantedAxisX_X;
		aEnidKCT7l4.SlantedAxisX_Y = SlantedAxisX_Y;
		aEnidKCT7l4.SlantedAxisY_X = SlantedAxisY_X;
		aEnidKCT7l4.SlantedAxisY_Y = SlantedAxisY_Y;
		aEnidKCT7l4.IsAutoTag = IsAutoTag;
		FloorRebarSettings floorRebarSettings = aEnidKCT7l4;
		FamilySymbol selectedSlabTagType = SelectedSlabTagType;
		object obj;
		if (selectedSlabTagType != null)
		{
			obj = selectedSlabTagType.Name;
			if (obj != null)
			{
				goto IL_02f3;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_02f3;
		IL_03fd:
		FloorRebarSettings floorRebarSettings2;
		object obj2;
		floorRebarSettings2.SlopedSlabFamilyName = (string)obj2;
		FloorRebarSettings floorRebarSettings3 = aEnidKCT7l4;
		FamilySymbol selectedSlopedSlab2LayerFamily = SelectedSlopedSlab2LayerFamily;
		object obj3;
		if (selectedSlopedSlab2LayerFamily != null)
		{
			obj3 = selectedSlopedSlab2LayerFamily.Name;
			if (obj3 != null)
			{
				goto IL_049a;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "";
		goto IL_049a;
		IL_0331:
		FloorRebarSettings floorRebarSettings4;
		object obj4;
		floorRebarSettings4.SlabBottomFamilyName = (string)obj4;
		FloorRebarSettings floorRebarSettings5 = aEnidKCT7l4;
		FamilySymbol selectedSlabTopFamily = SelectedSlabTopFamily;
		object obj5;
		if (selectedSlabTopFamily == null)
		{
			obj5 = null;
		}
		else
		{
			obj5 = selectedSlabTopFamily.Name;
			if (obj5 != null)
			{
				goto IL_0350;
			}
		}
		obj5 = "";
		goto IL_0350;
		IL_03d8:
		FloorRebarSettings floorRebarSettings6;
		object obj6;
		floorRebarSettings6.Wall2FaceFamilyName = (string)obj6;
		floorRebarSettings2 = aEnidKCT7l4;
		FamilySymbol selectedSlopedSlabFamily = SelectedSlopedSlabFamily;
		if (selectedSlopedSlabFamily != null)
		{
			obj2 = selectedSlopedSlabFamily.Name;
			if (obj2 != null)
			{
				goto IL_03fd;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_03fd;
		IL_02f3:
		floorRebarSettings.SlabRebarTagTypeName = (string)obj;
		FloorRebarSettings floorRebarSettings7 = aEnidKCT7l4;
		FamilySymbol selectedSlabTagType2 = SelectedSlabTagType;
		object obj7;
		if (selectedSlabTagType2 == null)
		{
			obj7 = null;
		}
		else
		{
			obj7 = selectedSlabTagType2.FamilyName;
			if (obj7 != null)
			{
				goto IL_0312;
			}
		}
		obj7 = "";
		goto IL_0312;
		IL_0350:
		floorRebarSettings5.SlabTopFamilyName = (string)obj5;
		FloorRebarSettings floorRebarSettings8 = aEnidKCT7l4;
		FamilySymbol selectedSlabHatFamily = SelectedSlabHatFamily;
		object obj8;
		if (selectedSlabHatFamily != null)
		{
			obj8 = selectedSlabHatFamily.Name;
			if (obj8 != null)
			{
				goto IL_0375;
			}
		}
		else
		{
			obj8 = null;
		}
		obj8 = "";
		goto IL_0375;
		IL_0375:
		floorRebarSettings8.SlabHatFamilyName = (string)obj8;
		FloorRebarSettings floorRebarSettings9 = aEnidKCT7l4;
		FamilySymbol selectedSlab2LayerFamily = SelectedSlab2LayerFamily;
		object obj9;
		if (selectedSlab2LayerFamily == null)
		{
			obj9 = null;
		}
		else
		{
			obj9 = selectedSlab2LayerFamily.Name;
			if (obj9 != null)
			{
				goto IL_0394;
			}
		}
		obj9 = "";
		goto IL_0394;
		IL_03b9:
		FloorRebarSettings floorRebarSettings10;
		object obj10;
		floorRebarSettings10.WallFamilyName = (string)obj10;
		floorRebarSettings6 = aEnidKCT7l4;
		FamilySymbol selectedWall2FaceFamily = SelectedWall2FaceFamily;
		if (selectedWall2FaceFamily == null)
		{
			obj6 = null;
		}
		else
		{
			obj6 = selectedWall2FaceFamily.Name;
			if (obj6 != null)
			{
				goto IL_03d8;
			}
		}
		obj6 = "";
		goto IL_03d8;
		IL_0312:
		floorRebarSettings7.SlabRebarTagFamilyName = (string)obj7;
		floorRebarSettings4 = aEnidKCT7l4;
		FamilySymbol selectedSlabBottomFamily = SelectedSlabBottomFamily;
		if (selectedSlabBottomFamily == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = selectedSlabBottomFamily.Name;
			if (obj4 != null)
			{
				goto IL_0331;
			}
		}
		obj4 = "";
		goto IL_0331;
		IL_049a:
		floorRebarSettings3.SlopedSlab2LayerFamilyName = (string)obj3;
		aEnidKCT7l4.Save();
		return;
		IL_0394:
		floorRebarSettings9.Slab2LayerFamilyName = (string)obj9;
		floorRebarSettings10 = aEnidKCT7l4;
		FamilySymbol selectedWallFamily = SelectedWallFamily;
		if (selectedWallFamily != null)
		{
			obj10 = selectedWallFamily.Name;
			if (obj10 != null)
			{
				goto IL_03b9;
			}
		}
		else
		{
			obj10 = null;
		}
		obj10 = "";
		goto IL_03b9;
	}

	private void tPPid14DmaR(int int_3)
	{
		switch (int_3)
		{
		case 3:
			aEnidKCT7l4.TagDistance2Layer_3 = TagDistance2Layer;
			aEnidKCT7l4.TagOffsetX_3 = TagOffsetX;
			aEnidKCT7l4.TagOffsetY_3 = TagOffsetY;
			break;
		case 0:
			aEnidKCT7l4.TagDistance2Layer_0 = TagDistance2Layer;
			aEnidKCT7l4.TagOffsetX_0 = TagOffsetX;
			aEnidKCT7l4.TagOffsetY_0 = TagOffsetY;
			break;
		case 2:
			aEnidKCT7l4.TagDistance2Layer_2 = TagDistance2Layer;
			aEnidKCT7l4.TagOffsetX_2 = TagOffsetX;
			aEnidKCT7l4.TagOffsetY_2 = TagOffsetY;
			break;
		case 1:
			aEnidKCT7l4.TagDistance2Layer_1 = TagDistance2Layer;
			aEnidKCT7l4.TagOffsetX_1 = TagOffsetX;
			aEnidKCT7l4.TagOffsetY_1 = TagOffsetY;
			break;
		}
		aEnidKCT7l4.TagDistance2Layer = TagDistance2Layer;
		aEnidKCT7l4.TagOffsetX = TagOffsetX;
		aEnidKCT7l4.TagOffsetY = TagOffsetY;
	}

	private void En4id7s5mn9()
	{
		if (aEnidKCT7l4 != null)
		{
			switch (SelectedOptionIndex)
			{
			case 3:
				TagDistance2Layer = aEnidKCT7l4.TagDistance2Layer_3 ?? aEnidKCT7l4.TagDistance2Layer;
				TagOffsetX = aEnidKCT7l4.TagOffsetX_3 ?? aEnidKCT7l4.TagOffsetX;
				TagOffsetY = aEnidKCT7l4.TagOffsetY_3 ?? aEnidKCT7l4.TagOffsetY;
				break;
			case 0:
				TagDistance2Layer = aEnidKCT7l4.TagDistance2Layer_0 ?? aEnidKCT7l4.TagDistance2Layer;
				TagOffsetX = aEnidKCT7l4.TagOffsetX_0 ?? aEnidKCT7l4.TagOffsetX;
				TagOffsetY = aEnidKCT7l4.TagOffsetY_0 ?? aEnidKCT7l4.TagOffsetY;
				break;
			case 1:
				TagDistance2Layer = aEnidKCT7l4.TagDistance2Layer_1 ?? aEnidKCT7l4.TagDistance2Layer;
				TagOffsetX = aEnidKCT7l4.TagOffsetX_1 ?? aEnidKCT7l4.TagOffsetX;
				TagOffsetY = aEnidKCT7l4.TagOffsetY_1 ?? aEnidKCT7l4.TagOffsetY;
				break;
			case 2:
				TagDistance2Layer = aEnidKCT7l4.TagDistance2Layer_2 ?? aEnidKCT7l4.TagDistance2Layer;
				TagOffsetX = aEnidKCT7l4.TagOffsetX_2 ?? aEnidKCT7l4.TagOffsetX;
				TagOffsetY = aEnidKCT7l4.TagOffsetY_2 ?? aEnidKCT7l4.TagOffsetY;
				break;
			}
		}
	}

	internal static bool L3MBWvQiuBt84Qi9rY87()
	{
		return GGGbMvQi5BN0I8Gg58WE == null;
	}
}
