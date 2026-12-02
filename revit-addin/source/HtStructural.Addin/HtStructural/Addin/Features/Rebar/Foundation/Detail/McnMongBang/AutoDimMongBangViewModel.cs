using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;
using HtStructural.Addin.Features.Rebar.Foundation;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongBang;

public class AutoDimMongBangViewModel : ObservableObject
{
	private readonly AutoDimMongBangService LhtiXmMhGB6;

	private UIDocument yJUiXjoZdAZ;

	private Document b34iXNqpVfv;

	private AutoDimMongBangHandler u1eiXc2rurd;

	private ExternalEvent UcIiXTRg5yf;

	[CompilerGenerated]
	private Action RoEiX3hc8bK;

	[CompilerGenerated]
	private readonly ObservableCollection<MongBangPreviewSection> CSFiXZrAsHm = new ObservableCollection<MongBangPreviewSection>();

	private MongBangPreviewSection NK2iXPSElAh;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<DimensionType>> i0ciXRX4d8A;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> PJFiXJwNyAK;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<MultiReferenceAnnotationType>> s1liXDIcEOH;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<SpotDimensionType>> LqriXbXi6vu;

	private ElementDisplayItem<DimensionType> wgriXv5oX0D;

	private ElementDisplayItem<FamilySymbol> NPYiXB0Q4Sl;

	private ElementDisplayItem<FamilySymbol> F07iXGT7StP;

	private int h10iXhQ6WvX;

	private int wcUiXwyvR3t;

	private int nvxiXQJO8vZ;

	private int qy6iX6GfsLT;

	private ElementDisplayItem<FamilySymbol> zUmiXruf8jZ;

	private ElementDisplayItem<FamilySymbol> wNdiXX5UD5r;

	private ElementDisplayItem<FamilySymbol> yyRiX0kb2mv;

	private ElementDisplayItem<FamilySymbol> Q9NiX2HAIb3;

	private ElementDisplayItem<MultiReferenceAnnotationType> NmfiXfag27Y;

	private ElementDisplayItem<MultiReferenceAnnotationType> FpCiXIhM8IM;

	private string QYviXyFk7m6 = "Sẵn sàng thực hiện tác vụ";

	private string rFLiXSRO9ck = "Info";

	private ElementDisplayItem<MultiReferenceAnnotationType> uRhiXW8gSrF;

	private ElementDisplayItem<SpotDimensionType> iJjiX8l03uO;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<ElementType>> NVjiX5BMGbb;

	private ElementDisplayItem<ElementType> hUDiXuOvOfj;

	private ElementDisplayItem<FamilySymbol> NkviX1BqRVm;

	private bool OMFiX7YKxiF = true;

	private bool EOuiXOQRsRI = true;

	private bool uFliXqNcWqT = true;

	private bool mWCiXgjqsqI = true;

	private bool JhEiXaWRMQv = true;

	private bool GxpiXKj4sah = true;

	private bool bx8iXE0XPHa = true;

	private bool k5oiX4vcwoe;

	private double upliXoR23HP = 200.0;

	private double pO4iXkVaLDr = 100.0;

	private double mTBiXARRXfY = 5.0;

	private double dT1iXFpmbL8 = 120.0;

	private double p2ZiXYOL4tF = 300.0;

	private double EtgiXdnuQOF = 5.0;

	private double yasiXpuyuXt = 1.0;

	private double nLeiXt3FTuf = 10.0;

	private double LPuiXzwdNry = 2.0;

	private double vnQi0VVq302 = 5.0;

	private int W1Di0nImGQn = 25;

	private double VXDi0sG6eax = 150.0;

	private double sINi0HaTnV8 = 150.0;

	private double kwvi0UWlevA = 20.0;

	private double zS0i0LE2UQQ = 150.0;

	private double vEci0CotiLv = 150.0;

	private double uBqi0ibfrrK = -260.0;

	private double v4Ti0eWgT2Y = 25.0;

	private double j3di0l49nl6 = 25.0;

	private double UwTi0MgWuL6 = 150.0;

	private double eL1i09GjETZ = -200.0;

	private double KTqi0xaRoOX = 300.0;

	private double I7ki0mdFpXQ = -300.0;

	private double bhfi0juob0F = -300.0;

	private double KJpi0NRORfi = 25.0;

	private double A4ui0cPFwI2 = 300.0;

	private double P4ki0Tam2gO = 50.0;

	private double h0ni03xofka = 50.0;

	private double ht2i0ZiZjWx = -50.0;

	private double XBHi0PywROX;

	private double Ut5i0RIOyPS = 100.0;

	private double eEii0JKlA1U = 150.0;

	[CompilerGenerated]
	private ObservableCollection<string> NCQi0D04rxm = new ObservableCollection<string>();

	private string sEDi0b3gGio;

	private string j7di0vPFKwF = "MB";

	private string i5Mi0BotvYt;

	[CompilerGenerated]
	private readonly ICommand KdVi0GtakQ9;

	[CompilerGenerated]
	private readonly ICommand WSui0hgjmbc;

	[CompilerGenerated]
	private readonly ICommand ze4i0wnMBBE;

	[CompilerGenerated]
	private readonly ICommand vVWi0QVd9ML;

	[CompilerGenerated]
	private readonly ICommand fVpi06a6wQf;

	[CompilerGenerated]
	private readonly ICommand T1pi0rFBbBx;

	[CompilerGenerated]
	private readonly ICommand psbi0XK8cgx;

	[CompilerGenerated]
	private readonly ICommand yp5i00CCXmS;

	[CompilerGenerated]
	private readonly ICommand qqXi02KR4rg;

	[CompilerGenerated]
	private readonly ICommand wjmi0f7WB9B;

	[CompilerGenerated]
	private readonly ICommand Tqmi0IAhjTO;

	[CompilerGenerated]
	private Action q1li0yoTwlJ;

	internal static object x4xbRLQs65CfFpIPqsqa;

	public ObservableCollection<MongBangPreviewSection> PreviewSections
	{
		[CompilerGenerated]
		get
		{
			return CSFiXZrAsHm;
		}
	}

	public MongBangPreviewSection SelectedPreviewSection
	{
		get
		{
			return NK2iXPSElAh;
		}
		set
		{
			NK2iXPSElAh = value;
			OnPropertyChanged("SelectedPreviewSection");
			Mugir5YO41U();
		}
	}

	public ObservableCollection<ElementDisplayItem<DimensionType>> DimensionTypes
	{
		[CompilerGenerated]
		get
		{
			return i0ciXRX4d8A;
		}
		[CompilerGenerated]
		set
		{
			i0ciXRX4d8A = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> TagTypes
	{
		[CompilerGenerated]
		get
		{
			return PJFiXJwNyAK;
		}
		[CompilerGenerated]
		set
		{
			PJFiXJwNyAK = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<MultiReferenceAnnotationType>> MultiRebarTagTypes
	{
		[CompilerGenerated]
		get
		{
			return s1liXDIcEOH;
		}
		[CompilerGenerated]
		set
		{
			s1liXDIcEOH = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<SpotDimensionType>> SpotElevationTypes
	{
		[CompilerGenerated]
		get
		{
			return LqriXbXi6vu;
		}
		[CompilerGenerated]
		set
		{
			LqriXbXi6vu = value;
		}
	}

	public ElementDisplayItem<DimensionType> SelectedDimensionType
	{
		get
		{
			return wgriXv5oX0D;
		}
		set
		{
			wgriXv5oX0D = value;
			OnPropertyChanged("SelectedDimensionType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedTagType
	{
		get
		{
			return NPYiXB0Q4Sl;
		}
		set
		{
			NPYiXB0Q4Sl = value;
			OnPropertyChanged("SelectedTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedTagTypeLeft
	{
		get
		{
			return F07iXGT7StP;
		}
		set
		{
			F07iXGT7StP = value;
			OnPropertyChanged("SelectedTagTypeLeft");
		}
	}

	public int MainSideTagPlacementOption
	{
		get
		{
			return h10iXhQ6WvX;
		}
		set
		{
			h10iXhQ6WvX = value;
			wcUiXwyvR3t = value;
			nvxiXQJO8vZ = value;
			OnPropertyChanged("MainSideTagPlacementOption");
			OnPropertyChanged("MainTagPlacementOption");
			OnPropertyChanged("SideTagPlacementOption");
			Mugir5YO41U();
		}
	}

	public int MainTagPlacementOption
	{
		get
		{
			return wcUiXwyvR3t;
		}
		set
		{
			wcUiXwyvR3t = value;
			h10iXhQ6WvX = value;
			OnPropertyChanged("MainTagPlacementOption");
			OnPropertyChanged("MainSideTagPlacementOption");
			Mugir5YO41U();
		}
	}

	public int SideTagPlacementOption
	{
		get
		{
			return nvxiXQJO8vZ;
		}
		set
		{
			nvxiXQJO8vZ = value;
			h10iXhQ6WvX = value;
			OnPropertyChanged("SideTagPlacementOption");
			OnPropertyChanged("MainSideTagPlacementOption");
			Mugir5YO41U();
		}
	}

	public int StirrupTagPlacementOption
	{
		get
		{
			return qy6iX6GfsLT;
		}
		set
		{
			qy6iX6GfsLT = value;
			OnPropertyChanged("StirrupTagPlacementOption");
			Mugir5YO41U();
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedStirrupTagTypeLeft
	{
		get
		{
			return zUmiXruf8jZ;
		}
		set
		{
			zUmiXruf8jZ = value;
			OnPropertyChanged("SelectedStirrupTagTypeLeft");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedStirrupTagTypeRight
	{
		get
		{
			return wNdiXX5UD5r;
		}
		set
		{
			wNdiXX5UD5r = value;
			OnPropertyChanged("SelectedStirrupTagTypeRight");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedSlabTagTypeLeft
	{
		get
		{
			return yyRiX0kb2mv;
		}
		set
		{
			yyRiX0kb2mv = value;
			OnPropertyChanged("SelectedSlabTagTypeLeft");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedSlabTagTypeRight
	{
		get
		{
			return Q9NiX2HAIb3;
		}
		set
		{
			Q9NiX2HAIb3 = value;
			OnPropertyChanged("SelectedSlabTagTypeRight");
		}
	}

	public ElementDisplayItem<MultiReferenceAnnotationType> SelectedMraTagTypeRight
	{
		get
		{
			return NmfiXfag27Y;
		}
		set
		{
			NmfiXfag27Y = value;
			OnPropertyChanged("SelectedMraTagTypeRight");
		}
	}

	public ElementDisplayItem<MultiReferenceAnnotationType> SelectedMraTagTypeLeft
	{
		get
		{
			return FpCiXIhM8IM;
		}
		set
		{
			FpCiXIhM8IM = value;
			OnPropertyChanged("SelectedMraTagTypeLeft");
		}
	}

	public string StatusText
	{
		get
		{
			return QYviXyFk7m6;
		}
		set
		{
			QYviXyFk7m6 = value;
			OnPropertyChanged("StatusText");
		}
	}

	public string StatusType
	{
		get
		{
			return rFLiXSRO9ck;
		}
		set
		{
			rFLiXSRO9ck = value;
			OnPropertyChanged("StatusType");
		}
	}

	public ElementDisplayItem<MultiReferenceAnnotationType> SelectedMraTagType
	{
		get
		{
			return uRhiXW8gSrF ?? NmfiXfag27Y;
		}
		set
		{
			uRhiXW8gSrF = value;
			NmfiXfag27Y = value;
			OnPropertyChanged("SelectedMraTagType");
			OnPropertyChanged("SelectedMraTagTypeRight");
		}
	}

	public ElementDisplayItem<SpotDimensionType> SelectedSpotElevationType
	{
		get
		{
			return iJjiX8l03uO;
		}
		set
		{
			iJjiX8l03uO = value;
			OnPropertyChanged("SelectedSpotElevationType");
		}
	}

	public ObservableCollection<ElementDisplayItem<ElementType>> ViewportTypes
	{
		[CompilerGenerated]
		get
		{
			return NVjiX5BMGbb;
		}
		[CompilerGenerated]
		set
		{
			NVjiX5BMGbb = value;
		}
	}

	public ElementDisplayItem<ElementType> SelectedViewportType
	{
		get
		{
			return hUDiXuOvOfj;
		}
		set
		{
			hUDiXuOvOfj = value;
			OnPropertyChanged("SelectedViewportType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedSingleRebarTagType
	{
		get
		{
			return NkviX1BqRVm;
		}
		set
		{
			NkviX1BqRVm = value;
			OnPropertyChanged("SelectedSingleRebarTagType");
		}
	}

	public bool IsCreateDim
	{
		get
		{
			return OMFiX7YKxiF;
		}
		set
		{
			OMFiX7YKxiF = value;
			OnPropertyChanged("IsCreateDim");
			Mugir5YO41U();
		}
	}

	public bool IsCreateMainTag
	{
		get
		{
			return EOuiXOQRsRI;
		}
		set
		{
			EOuiXOQRsRI = value;
			OnPropertyChanged("IsCreateMainTag");
			Mugir5YO41U();
		}
	}

	public bool IsCreateStirrupTag
	{
		get
		{
			return uFliXqNcWqT;
		}
		set
		{
			uFliXqNcWqT = value;
			OnPropertyChanged("IsCreateStirrupTag");
			Mugir5YO41U();
		}
	}

	public bool IsCreateSideTag
	{
		get
		{
			return mWCiXgjqsqI;
		}
		set
		{
			mWCiXgjqsqI = value;
			OnPropertyChanged("IsCreateSideTag");
			Mugir5YO41U();
		}
	}

	public bool IsCreateSlabTag
	{
		get
		{
			return JhEiXaWRMQv;
		}
		set
		{
			JhEiXaWRMQv = value;
			OnPropertyChanged("IsCreateSlabTag");
			Mugir5YO41U();
		}
	}

	public bool IsCreateMraTag
	{
		get
		{
			return GxpiXKj4sah;
		}
		set
		{
			GxpiXKj4sah = value;
			OnPropertyChanged("IsCreateMraTag");
			Mugir5YO41U();
		}
	}

	public bool IsCreateSpotElevation
	{
		get
		{
			return bx8iXE0XPHa;
		}
		set
		{
			bx8iXE0XPHa = value;
			OnPropertyChanged("IsCreateSpotElevation");
			Mugir5YO41U();
		}
	}

	public bool IsDeleteExisting
	{
		get
		{
			return k5oiX4vcwoe;
		}
		set
		{
			k5oiX4vcwoe = value;
			OnPropertyChanged("IsDeleteExisting");
		}
	}

	public double DimOffsetXMM
	{
		get
		{
			return upliXoR23HP;
		}
		set
		{
			upliXoR23HP = value;
			OnPropertyChanged("DimOffsetXMM");
			Mugir5YO41U();
		}
	}

	public double DimOffsetYMM
	{
		get
		{
			return pO4iXkVaLDr;
		}
		set
		{
			pO4iXkVaLDr = value;
			OnPropertyChanged("DimOffsetYMM");
			Mugir5YO41U();
		}
	}

	public double OuterTagSpacingMM
	{
		get
		{
			return mTBiXARRXfY;
		}
		set
		{
			mTBiXARRXfY = value;
			OnPropertyChanged("OuterTagSpacingMM");
			Mugir5YO41U();
		}
	}

	public double OuterTagGapMM
	{
		get
		{
			return dT1iXFpmbL8;
		}
		set
		{
			dT1iXFpmbL8 = value;
			OnPropertyChanged("OuterTagGapMM");
			Mugir5YO41U();
		}
	}

	public double TagOffsetMM
	{
		get
		{
			return p2ZiXYOL4tF;
		}
		set
		{
			p2ZiXYOL4tF = value;
			OnPropertyChanged("TagOffsetMM");
			Mugir5YO41U();
		}
	}

	public double TagHeightMM
	{
		get
		{
			return EtgiXdnuQOF;
		}
		set
		{
			EtgiXdnuQOF = value;
			OnPropertyChanged("TagHeightMM");
			Mugir5YO41U();
		}
	}

	public double TagPaddingMM
	{
		get
		{
			return yasiXpuyuXt;
		}
		set
		{
			yasiXpuyuXt = value;
			OnPropertyChanged("TagPaddingMM");
			Mugir5YO41U();
		}
	}

	public double MaxDeviationMM
	{
		get
		{
			return nLeiXt3FTuf;
		}
		set
		{
			nLeiXt3FTuf = value;
			OnPropertyChanged("MaxDeviationMM");
			Mugir5YO41U();
		}
	}

	public double RebarOffsetFactor
	{
		get
		{
			return LPuiXzwdNry;
		}
		set
		{
			LPuiXzwdNry = value;
			OnPropertyChanged("RebarOffsetFactor");
			Mugir5YO41U();
		}
	}

	public double DimTagOffsetMM
	{
		get
		{
			return vnQi0VVq302;
		}
		set
		{
			vnQi0VVq302 = value;
			OnPropertyChanged("DimTagOffsetMM");
			Mugir5YO41U();
		}
	}

	public int ViewScale
	{
		get
		{
			return W1Di0nImGQn;
		}
		set
		{
			W1Di0nImGQn = value;
			OnPropertyChanged("ViewScale");
			Mugir5YO41U();
		}
	}

	public double TagOffsetXMM
	{
		get
		{
			return VXDi0sG6eax;
		}
		set
		{
			VXDi0sG6eax = value;
			OnPropertyChanged("TagOffsetXMM");
			Mugir5YO41U();
		}
	}

	public double TagVerticalOffsetYMM
	{
		get
		{
			return sINi0HaTnV8;
		}
		set
		{
			sINi0HaTnV8 = value;
			OnPropertyChanged("TagVerticalOffsetYMM");
			Mugir5YO41U();
		}
	}

	public double TagSideOffsetYMM
	{
		get
		{
			return kwvi0UWlevA;
		}
		set
		{
			kwvi0UWlevA = value;
			OnPropertyChanged("TagSideOffsetYMM");
			Mugir5YO41U();
		}
	}

	public double TagTopParallelOffsetYMM
	{
		get
		{
			return zS0i0LE2UQQ;
		}
		set
		{
			zS0i0LE2UQQ = value;
			OnPropertyChanged("TagTopParallelOffsetYMM");
			Mugir5YO41U();
		}
	}

	public double TagTopDotOffsetYMM
	{
		get
		{
			return vEci0CotiLv;
		}
		set
		{
			vEci0CotiLv = value;
			OnPropertyChanged("TagTopDotOffsetYMM");
			Mugir5YO41U();
		}
	}

	public double TagBotParallelOffsetYMM
	{
		get
		{
			return uBqi0ibfrrK;
		}
		set
		{
			uBqi0ibfrrK = value;
			OnPropertyChanged("TagBotParallelOffsetYMM");
			Mugir5YO41U();
		}
	}

	public double TagTopExtraOffsetYMM
	{
		get
		{
			return v4Ti0eWgT2Y;
		}
		set
		{
			v4Ti0eWgT2Y = value;
			OnPropertyChanged("TagTopExtraOffsetYMM");
			Mugir5YO41U();
		}
	}

	public double TagBotExtraOffsetYMM
	{
		get
		{
			return j3di0l49nl6;
		}
		set
		{
			j3di0l49nl6 = value;
			OnPropertyChanged("TagBotExtraOffsetYMM");
			Mugir5YO41U();
		}
	}

	public double TagBotDotOffsetYMM
	{
		get
		{
			return UwTi0MgWuL6;
		}
		set
		{
			UwTi0MgWuL6 = value;
			OnPropertyChanged("TagBotDotOffsetYMM");
			Mugir5YO41U();
		}
	}

	public double TagSlabOffsetXMM
	{
		get
		{
			return eL1i09GjETZ;
		}
		set
		{
			eL1i09GjETZ = value;
			OnPropertyChanged("TagSlabOffsetXMM");
			Mugir5YO41U();
		}
	}

	public double TagSlabShoulderLengthMM
	{
		get
		{
			return KTqi0xaRoOX;
		}
		set
		{
			KTqi0xaRoOX = value;
			OnPropertyChanged("TagSlabShoulderLengthMM");
			Mugir5YO41U();
		}
	}

	public double TagSlabOffsetYMM
	{
		get
		{
			return I7ki0mdFpXQ;
		}
		set
		{
			I7ki0mdFpXQ = value;
			OnPropertyChanged("TagSlabOffsetYMM");
			Mugir5YO41U();
		}
	}

	public double TagSlabDotOffsetYMM
	{
		get
		{
			return bhfi0juob0F;
		}
		set
		{
			bhfi0juob0F = value;
			OnPropertyChanged("TagSlabDotOffsetYMM");
			Mugir5YO41U();
		}
	}

	public double TagSlabLeaderGapMM
	{
		get
		{
			return KJpi0NRORfi;
		}
		set
		{
			KJpi0NRORfi = value;
			OnPropertyChanged("TagSlabLeaderGapMM");
			Mugir5YO41U();
		}
	}

	public double StirrupTagOffsetMM
	{
		get
		{
			return A4ui0cPFwI2;
		}
		set
		{
			A4ui0cPFwI2 = value;
			OnPropertyChanged("StirrupTagOffsetMM");
			Mugir5YO41U();
		}
	}

	public double StirrupMainOffsetYMM
	{
		get
		{
			return P4ki0Tam2gO;
		}
		set
		{
			P4ki0Tam2gO = value;
			OnPropertyChanged("StirrupMainOffsetYMM");
			Mugir5YO41U();
		}
	}

	public double StirrupVerticalOffsetYMM
	{
		get
		{
			return h0ni03xofka;
		}
		set
		{
			h0ni03xofka = value;
			OnPropertyChanged("StirrupVerticalOffsetYMM");
			Mugir5YO41U();
		}
	}

	public double StirrupSideOffsetYMM
	{
		get
		{
			return ht2i0ZiZjWx;
		}
		set
		{
			ht2i0ZiZjWx = value;
			OnPropertyChanged("StirrupSideOffsetYMM");
			Mugir5YO41U();
		}
	}

	public double StirrupHookOffsetYMM
	{
		get
		{
			return XBHi0PywROX;
		}
		set
		{
			XBHi0PywROX = value;
			OnPropertyChanged("StirrupHookOffsetYMM");
			Mugir5YO41U();
		}
	}

	public double MraOffsetYMM
	{
		get
		{
			return Ut5i0RIOyPS;
		}
		set
		{
			Ut5i0RIOyPS = value;
			OnPropertyChanged("MraOffsetYMM");
			Mugir5YO41U();
		}
	}

	public double SpotElevationOffsetXMM
	{
		get
		{
			return eEii0JKlA1U;
		}
		set
		{
			eEii0JKlA1U = value;
			OnPropertyChanged("SpotElevationOffsetXMM");
			Mugir5YO41U();
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return NCQi0D04rxm;
		}
		[CompilerGenerated]
		set
		{
			NCQi0D04rxm = value;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return sEDi0b3gGio;
		}
		set
		{
			if (sEDi0b3gGio != value)
			{
				sEDi0b3gGio = value;
				OnPropertyChanged("SelectedConfigItem");
				if (!string.IsNullOrEmpty(value))
				{
					j7di0vPFKwF = value;
					OnPropertyChanged("SelectedConfigName");
					loMirFRfnNF(value);
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return j7di0vPFKwF;
		}
		set
		{
			if (j7di0vPFKwF != value)
			{
				j7di0vPFKwF = value;
				OnPropertyChanged("SelectedConfigName");
				if (SavedConfigs.Contains(value) && sEDi0b3gGio != value)
				{
					sEDi0b3gGio = value;
					OnPropertyChanged("SelectedConfigItem");
				}
			}
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return i5Mi0BotvYt;
		}
		set
		{
			i5Mi0BotvYt = value;
			OnPropertyChanged("ConfigFolderPath");
		}
	}

	public ICommand ExecuteCommand
	{
		[CompilerGenerated]
		get
		{
			return KdVi0GtakQ9;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return WSui0hgjmbc;
		}
	}

	public ICommand SaveSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return ze4i0wnMBBE;
		}
	}

	public ICommand BrowseConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return vVWi0QVd9ML;
		}
	}

	public ICommand RefreshPreviewCommand
	{
		[CompilerGenerated]
		get
		{
			return fVpi06a6wQf;
		}
	}

	public ICommand AddConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return T1pi0rFBbBx;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return psbi0XK8cgx;
		}
	}

	public ICommand ImportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return yp5i00CCXmS;
		}
	}

	public ICommand ExportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return qqXi02KR4rg;
		}
	}

	public ICommand MoveUpCommand
	{
		[CompilerGenerated]
		get
		{
			return wjmi0f7WB9B;
		}
	}

	public ICommand MoveDownCommand
	{
		[CompilerGenerated]
		get
		{
			return Tqmi0IAhjTO;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return q1li0yoTwlJ;
		}
		[CompilerGenerated]
		set
		{
			q1li0yoTwlJ = value;
		}
	}

	public event Action PreviewInvalidated
	{
		[CompilerGenerated]
		add
		{
			Action action = RoEiX3hc8bK;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref RoEiX3hc8bK, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = RoEiX3hc8bK;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref RoEiX3hc8bK, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void Mugir5YO41U()
	{
		RoEiX3hc8bK?.Invoke();
	}

	public AutoDimMongBangViewModel(Document document_1)
	{
		b34iXNqpVfv = document_1;
		LhtiXmMhGB6 = new AutoDimMongBangService();
		or3iruQsSju();
		JrairOxRw8x();
		eVyiraOyp7a();
		ze4i0wnMBBE = new RelayCommand(n1BirASVsxk);
		vVWi0QVd9ML = new RelayCommand(bgWirkjpiDa);
		fVpi06a6wQf = new RelayCommand(xqriXnLFIHl);
		T1pi0rFBbBx = new RelayCommand(k5iirYkApXA);
		psbi0XK8cgx = new RelayCommand(AEgirdxaFvr);
		yp5i00CCXmS = new RelayCommand(DrIirpc8VEK);
		qqXi02KR4rg = new RelayCommand(bD1irtGTOLx);
		wjmi0f7WB9B = new RelayCommand(uTcirziWwXi);
		Tqmi0IAhjTO = new RelayCommand(cckiXVGryY3);
		CK1iXs3JMjA();
	}

	public AutoDimMongBangViewModel(UIDocument uidocument_1)
	{
		yJUiXjoZdAZ = uidocument_1;
		b34iXNqpVfv = uidocument_1.Document;
		LhtiXmMhGB6 = new AutoDimMongBangService();
		or3iruQsSju();
		JrairOxRw8x();
		eVyiraOyp7a();
		KdVi0GtakQ9 = new RelayCommand(ML5iXLXuw5N);
		WSui0hgjmbc = new RelayCommand(Close);
		ze4i0wnMBBE = new RelayCommand(n1BirASVsxk);
		vVWi0QVd9ML = new RelayCommand(bgWirkjpiDa);
		fVpi06a6wQf = new RelayCommand(xqriXnLFIHl);
		T1pi0rFBbBx = new RelayCommand(k5iirYkApXA);
		psbi0XK8cgx = new RelayCommand(AEgirdxaFvr);
		yp5i00CCXmS = new RelayCommand(DrIirpc8VEK);
		qqXi02KR4rg = new RelayCommand(bD1irtGTOLx);
		wjmi0f7WB9B = new RelayCommand(uTcirziWwXi);
		Tqmi0IAhjTO = new RelayCommand(cckiXVGryY3);
		u1eiXc2rurd = new AutoDimMongBangHandler(this, LhtiXmMhGB6);
		UcIiXTRg5yf = ExternalEvent.Create(u1eiXc2rurd);
		ARAiXUxcSU5(uidocument_1);
	}

	private void or3iruQsSju()
	{
		List<DimensionType> source = (from DimensionType x in new FilteredElementCollector(b34iXNqpVfv).OfClass(typeof(DimensionType))
			where x.StyleType == DimensionStyleType.Linear
			orderby x.Name
			select x).ToList();
		DimensionTypes = new ObservableCollection<ElementDisplayItem<DimensionType>>(source.Select((DimensionType t) => new ElementDisplayItem<DimensionType>(t.Name, t)));
		SelectedDimensionType = DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> x) => x.DisplayName == "BS - Linear 2.0mm F-0.8 Arial") ?? DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> x) => x.DisplayName.Contains("BS - Linear 2.0mm")) ?? DimensionTypes.FirstOrDefault();
		List<FamilySymbol> source2 = (from FamilySymbol x in new FilteredElementCollector(b34iXNqpVfv).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags)
			orderby x.Name
			select x).ToList();
		TagTypes = new ObservableCollection<ElementDisplayItem<FamilySymbol>>(source2.Select((FamilySymbol t) => new ElementDisplayItem<FamilySymbol>(t.Name, t)));
		SelectedTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == "A3_P_RT_SL&DK_BOT") ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_P_RT_SL&DK_BOT")) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("SL&DK") || x.DisplayName.Contains("Chu") || x.DisplayName.Contains("chủ")) ?? TagTypes.FirstOrDefault();
		SelectedTagTypeLeft = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == "A3_T_RT_SL&DK_BOT") ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_T_RT_SL&DK_BOT")) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("SL&DK") && x.DisplayName.Contains("_T_")) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("_T_")) ?? SelectedTagType;
		SelectedSingleRebarTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == "A3_P_RT_SL&DK_BOT") ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_P_RT_SL&DK_BOT")) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("@BSA3-RT_BOT")) ?? TagTypes.FirstOrDefault();
		SelectedStirrupTagTypeRight = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == "A3_P_RT_DK&KC_BOT") ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_P_RT_DK&KC_BOT")) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("DK&KC") || x.DisplayName.Contains("_P_") || x.DisplayName.Contains("Đai")) ?? TagTypes.FirstOrDefault();
		SelectedStirrupTagTypeLeft = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == "A3_T_RT_DK&KC_BOT") ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_T_RT_DK&KC_BOT")) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("DK&KC") || x.DisplayName.Contains("_T_") || x.DisplayName.Contains("Đai")) ?? TagTypes.FirstOrDefault();
		SelectedSlabTagTypeLeft = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == "A3_T_RT_DK&KC_BOT") ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_T_RT_DK&KC_BOT")) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) =>
		{
			if (!x.DisplayName.Contains("DK&KC"))
			{
				return false;
			}
			return x.DisplayName.Contains("_T_") || x.DisplayName.Contains("-T") || x.DisplayName.Contains("Left");
		}) ?? SelectedStirrupTagTypeLeft ?? TagTypes.FirstOrDefault();
		SelectedSlabTagTypeRight = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == "A3_P_RT_DK&KC_BOT") ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_P_RT_DK&KC_BOT")) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) =>
		{
			if (!x.DisplayName.Contains("DK&KC"))
			{
				return false;
			}
			return x.DisplayName.Contains("_P_") || x.DisplayName.Contains("-P") || x.DisplayName.Contains("Right");
		}) ?? SelectedStirrupTagTypeRight ?? TagTypes.Skip(1).FirstOrDefault() ?? TagTypes.FirstOrDefault();
		List<MultiReferenceAnnotationType> source3 = (from MultiReferenceAnnotationType x in new FilteredElementCollector(b34iXNqpVfv).OfClass(typeof(MultiReferenceAnnotationType))
			orderby x.Name
			select x).ToList();
		MultiRebarTagTypes = new ObservableCollection<ElementDisplayItem<MultiReferenceAnnotationType>>(source3.Select((MultiReferenceAnnotationType t) => new ElementDisplayItem<MultiReferenceAnnotationType>(t.Name, t)));
		SelectedMraTagTypeRight = MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName == "HT-A3_SL & DK (MCN)-P") ?? MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName.Contains("HT-A3_SL & DK (MCN)-P")) ?? MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName.EndsWith("-P") || x.DisplayName.Contains("-P") || x.DisplayName.Contains("_P_") || x.DisplayName.Contains("_P")) ?? MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName.Contains("BS-A2_SL") || x.DisplayName.Contains("BS-A3_SL")) ?? MultiRebarTagTypes.FirstOrDefault();
		SelectedMraTagTypeLeft = MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName == "HT-A3_SL & DK (MCN)-T") ?? MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName.Contains("HT-A3_SL & DK (MCN)-T")) ?? MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName.EndsWith("-T") || x.DisplayName.Contains("-T") || x.DisplayName.Contains("_T_") || x.DisplayName.Contains("_T")) ?? MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> elementDisplayItem_13) =>
		{
			if (elementDisplayItem_13 == SelectedMraTagTypeRight)
			{
				return false;
			}
			return elementDisplayItem_13.DisplayName.Contains("T") || elementDisplayItem_13.DisplayName.Contains("Left");
		}) ?? SelectedMraTagTypeRight;
		SelectedMraTagType = SelectedMraTagTypeRight;
		List<SpotDimensionType> source4 = (from SpotDimensionType x in new FilteredElementCollector(b34iXNqpVfv).OfClass(typeof(SpotDimensionType))
			orderby x.Name
			select x).ToList();
		SpotElevationTypes = new ObservableCollection<ElementDisplayItem<SpotDimensionType>>(source4.Select((SpotDimensionType t) => new ElementDisplayItem<SpotDimensionType>(t.Name, t)));
		SelectedSpotElevationType = SpotElevationTypes.FirstOrDefault((ElementDisplayItem<SpotDimensionType> x) => x.DisplayName == "BS-2-Cao độ mặt đứng") ?? SpotElevationTypes.FirstOrDefault((ElementDisplayItem<SpotDimensionType> x) => x.DisplayName.Contains("BS-2-Cao độ mặt đứng") || x.DisplayName.Contains("BS-2")) ?? SpotElevationTypes.FirstOrDefault();
		List<ElementType> source5 = (from ElementType x in from x in new FilteredElementCollector(b34iXNqpVfv).OfClass(typeof(ElementType))
				where x.get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString() == "Viewport"
				select x
			orderby x.Name
			select x).ToList();
		ViewportTypes = new ObservableCollection<ElementDisplayItem<ElementType>>(source5.Select((ElementType vp) => new ElementDisplayItem<ElementType>(vp.Name, vp)));
		SelectedViewportType = ViewportTypes.FirstOrDefault((ElementDisplayItem<ElementType> x) => x.DisplayName == "BS - Tên view MC") ?? ViewportTypes.FirstOrDefault((ElementDisplayItem<ElementType> x) => x.DisplayName.Contains("BS - Tên view MC") || x.DisplayName.Contains("Tên view MC")) ?? ViewportTypes.FirstOrDefault();
	}

	private string QhJir10KP4m()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "AutoDimMongBang", "global.json");
	}

	private string WlOir7dew55()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "AutoDimMongBang");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			return text;
		}
		return ConfigFolderPath;
	}

	private void JrairOxRw8x()
	{
		try
		{
			string path = QhJir10KP4m();
			if (File.Exists(path))
			{
				GlobalConfigMongBang globalConfigMongBang = JsonSerializerHelper.cGBnYC0I6N9<GlobalConfigMongBang>(File.ReadAllText(path));
				if (globalConfigMongBang != null && !string.IsNullOrEmpty(globalConfigMongBang.ConfigFolderPath) && Directory.Exists(globalConfigMongBang.ConfigFolderPath))
				{
					ConfigFolderPath = globalConfigMongBang.ConfigFolderPath;
					return;
				}
			}
		}
		catch
		{
		}
		ConfigFolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "AutoDimMongBang");
	}

	private void OZXirq8D52m()
	{
		try
		{
			GlobalConfigMongBang gparam_ = new GlobalConfigMongBang
			{
				ConfigFolderPath = ConfigFolderPath
			};
			File.WriteAllText(QhJir10KP4m(), JsonSerializerHelper.McUnYeWLV6q(gparam_));
		}
		catch
		{
		}
	}

	private void UreirgP2uRG()
	{
		SavedConfigs.Clear();
		string path = WlOir7dew55();
		if (Directory.Exists(path))
		{
			string[] files = Directory.GetFiles(path, "*.json");
			for (int i = 0; i < files.Length; i++)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(files[i]);
				if (!fileNameWithoutExtension.Equals("global", StringComparison.OrdinalIgnoreCase) && !fileNameWithoutExtension.Equals("machine", StringComparison.OrdinalIgnoreCase))
				{
					SavedConfigs.Add(fileNameWithoutExtension);
				}
			}
		}
		if (!SavedConfigs.Contains("Default"))
		{
			SavedConfigs.Insert(0, "Default");
		}
		if (!SavedConfigs.Contains("MB"))
		{
			SavedConfigs.Add("MB");
		}
		if (!SavedConfigs.Contains("MBLT"))
		{
			SavedConfigs.Add("MBLT");
		}
		List<string> list = new List<string>();
		if (SavedConfigs.Contains("Default"))
		{
			list.Add("Default");
		}
		if (SavedConfigs.Contains("MB"))
		{
			list.Add("MB");
		}
		if (SavedConfigs.Contains("MBLT"))
		{
			list.Add("MBLT");
		}
		foreach (string savedConfig in SavedConfigs)
		{
			if (!list.Contains(savedConfig))
			{
				list.Add(savedConfig);
			}
		}
		SavedConfigs.Clear();
		foreach (string item in list)
		{
			SavedConfigs.Add(item);
		}
		if (string.IsNullOrEmpty(SelectedConfigName))
		{
			SelectedConfigName = "MB";
		}
	}

	private void eVyiraOyp7a()
	{
		GYairKXwiRL();
		UreirgP2uRG();
		string text;
		if (SavedConfigs.Contains("MB"))
		{
			text = "MB";
		}
		else
		{
			text = (SavedConfigs.Contains("Default") ? "Default" : SavedConfigs.FirstOrDefault());
		}
		if (!string.IsNullOrEmpty(text))
		{
			SelectedConfigName = text;
			SelectedConfigItem = text;
			loMirFRfnNF(text);
		}
	}

	private void GYairKXwiRL()
	{
		try
		{
			string text = WlOir7dew55();
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string path = Path.Combine(text, "MB.json");
			if (!File.Exists(path))
			{
				ConfigDataMongBang gparam_ = XpqirEEY0GL();
				File.WriteAllText(path, JsonSerializerHelper.McUnYeWLV6q(gparam_));
			}
			string path2 = Path.Combine(text, "Default.json");
			if (!File.Exists(path2))
			{
				ConfigDataMongBang gparam_2 = z6hir4yfe88();
				File.WriteAllText(path2, JsonSerializerHelper.McUnYeWLV6q(gparam_2));
			}
			string path3 = Path.Combine(text, "MBLT.json");
			if (!File.Exists(path3))
			{
				ConfigDataMongBang gparam_3 = A6CiroUM5dp();
				File.WriteAllText(path3, JsonSerializerHelper.McUnYeWLV6q(gparam_3));
			}
		}
		catch
		{
		}
	}

	private ConfigDataMongBang XpqirEEY0GL()
	{
		return new ConfigDataMongBang
		{
			IsCreateDim = true,
			IsCreateMainTag = true,
			IsCreateStirrupTag = true,
			IsCreateSideTag = true,
			IsCreateSlabTag = true,
			IsCreateMraTag = true,
			IsCreateSpotElevation = true,
			DimOffsetXMM = 200.0,
			DimOffsetYMM = 100.0,
			TagOffsetMM = 300.0,
			TagHeightMM = 5.0,
			TagPaddingMM = 1.0,
			MaxDeviationMM = 10.0,
			RebarOffsetFactor = 2.0,
			DimTagOffsetMM = 5.0,
			ViewScale = 25,
			StirrupTagOffsetMM = 300.0,
			StirrupMainOffsetYMM = 50.0,
			StirrupVerticalOffsetYMM = 50.0,
			StirrupSideOffsetYMM = -50.0,
			StirrupHookOffsetYMM = 0.0,
			MraOffsetYMM = 100.0,
			TagTopParallelOffsetYMM = 150.0,
			TagBotParallelOffsetYMM = -260.0,
			TagSlabOffsetXMM = -200.0,
			TagSlabOffsetYMM = -300.0,
			TagSlabDotOffsetYMM = -300.0,
			TagSlabShoulderLengthMM = 300.0,
			TagSlabLeaderGapMM = 25.0,
			TagSideOffsetYMM = 20.0,
			TagTopExtraOffsetYMM = 25.0,
			TagBotExtraOffsetYMM = 25.0,
			SpotElevationOffsetXMM = 150.0,
			OuterTagSpacingMM = 5.0,
			OuterTagGapMM = 120.0,
			MainTagTypeName = "A3_P_RT_SL&DK_BOT",
			MainTagTypeNameLeft = "A3_T_RT_SL&DK_BOT",
			MainTagPlacementOption = 0,
			SideTagPlacementOption = 0,
			SingleRebarTagTypeName = "A3_P_RT_SL&DK_BOT",
			ViewportTypeName = "BS - Tên view MC",
			MainSideTagPlacementOption = 0,
			StirrupTagPlacementOption = 0,
			DimTypeName = "BS - Linear 2.0mm F-0.8 Arial",
			StirrupTagTypeNameLeft = "A3_T_RT_DK&KC_BOT",
			StirrupTagTypeNameRight = "A3_P_RT_DK&KC_BOT",
			SlabTagTypeNameLeft = "A3_T_RT_DK&KC_BOT",
			SlabTagTypeNameRight = "A3_P_RT_DK&KC_BOT",
			MraTagTypeName = "HT-A3_SL & DK (MCN)-P",
			MraTagTypeNameRight = "HT-A3_SL & DK (MCN)-P",
			MraTagTypeNameLeft = "HT-A3_SL & DK (MCN)-T",
			SpotElevationTypeName = "BS-2-Cao độ mặt đứng"
		};
	}

	private ConfigDataMongBang z6hir4yfe88()
	{
		return XpqirEEY0GL();
	}

	private ConfigDataMongBang A6CiroUM5dp()
	{
		return new ConfigDataMongBang
		{
			IsCreateDim = true,
			IsCreateMainTag = true,
			IsCreateStirrupTag = true,
			IsCreateSideTag = true,
			IsCreateSlabTag = true,
			IsCreateMraTag = true,
			IsCreateSpotElevation = true,
			DimOffsetXMM = 400.0,
			DimOffsetYMM = 280.0,
			TagOffsetMM = 220.0,
			TagHeightMM = 5.0,
			TagPaddingMM = 1.0,
			MaxDeviationMM = 10.0,
			RebarOffsetFactor = 2.0,
			DimTagOffsetMM = 5.0,
			ViewScale = 25,
			StirrupTagOffsetMM = 220.0,
			StirrupMainOffsetYMM = 100.0,
			StirrupVerticalOffsetYMM = 50.0,
			StirrupSideOffsetYMM = -50.0,
			StirrupHookOffsetYMM = 0.0,
			MraOffsetYMM = 100.0,
			TagTopParallelOffsetYMM = 150.0,
			TagBotParallelOffsetYMM = -250.0,
			TagSlabOffsetXMM = -200.0,
			TagSlabOffsetYMM = -250.0,
			TagSlabDotOffsetYMM = -250.0,
			TagSlabShoulderLengthMM = 50.0,
			TagSlabLeaderGapMM = 50.0,
			TagSideOffsetYMM = 20.0,
			TagTopExtraOffsetYMM = 20.0,
			TagBotExtraOffsetYMM = 20.0,
			SpotElevationOffsetXMM = 150.0,
			OuterTagSpacingMM = 5.0,
			OuterTagGapMM = 120.0,
			MainTagTypeName = "A3_P_RT_SL&DK_BOT",
			MainTagTypeNameLeft = "A3_T_RT_SL&DK_BOT",
			MainTagPlacementOption = 0,
			SideTagPlacementOption = 0,
			SingleRebarTagTypeName = "A3_P_RT_SL&DK_BOT",
			ViewportTypeName = "BS - Tên view MC",
			MainSideTagPlacementOption = 0,
			StirrupTagPlacementOption = 0,
			DimTypeName = "BS - Linear 2.0mm F-0.8 Arial",
			StirrupTagTypeNameLeft = "A3_T_RT_DK&KC_BOT",
			StirrupTagTypeNameRight = "A3_P_RT_DK&KC_BOT",
			SlabTagTypeNameLeft = "A3_T_RT_DK&KC_BOT",
			SlabTagTypeNameRight = "A3_P_RT_DK&KC_BOT",
			MraTagTypeName = "HT-A3_SL & DK (MCN)-P",
			MraTagTypeNameRight = "HT-A3_SL & DK (MCN)-P",
			MraTagTypeNameLeft = "HT-A3_SL & DK (MCN)-T",
			SpotElevationTypeName = "BS-2-Cao độ mặt đứng"
		};
	}

	private void bgWirkjpiDa(object object_2)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.SelectedPath = ConfigFolderPath;
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ConfigFolderPath = folderBrowserDialog.SelectedPath;
			OZXirq8D52m();
			UreirgP2uRG();
		}
	}

	private void n1BirASVsxk(object object_2)
	{
		try
		{
			ConfigDataMongBang configDataMongBang = new ConfigDataMongBang
			{
				IsCreateDim = IsCreateDim,
				IsCreateMainTag = IsCreateMainTag,
				IsCreateStirrupTag = IsCreateStirrupTag,
				IsCreateSideTag = IsCreateSideTag,
				IsCreateSlabTag = IsCreateSlabTag,
				IsCreateMraTag = IsCreateMraTag,
				IsCreateSpotElevation = IsCreateSpotElevation,
				DimOffsetXMM = DimOffsetXMM,
				DimOffsetYMM = DimOffsetYMM,
				TagOffsetMM = TagOffsetMM,
				TagHeightMM = TagHeightMM,
				TagPaddingMM = TagPaddingMM,
				MaxDeviationMM = MaxDeviationMM,
				RebarOffsetFactor = RebarOffsetFactor,
				DimTagOffsetMM = DimTagOffsetMM,
				ViewScale = ViewScale,
				StirrupTagOffsetMM = StirrupTagOffsetMM,
				StirrupMainOffsetYMM = StirrupMainOffsetYMM,
				StirrupVerticalOffsetYMM = StirrupVerticalOffsetYMM,
				StirrupSideOffsetYMM = StirrupSideOffsetYMM,
				StirrupHookOffsetYMM = StirrupHookOffsetYMM,
				MraOffsetYMM = MraOffsetYMM,
				TagTopParallelOffsetYMM = TagTopParallelOffsetYMM,
				TagBotParallelOffsetYMM = TagBotParallelOffsetYMM,
				TagSlabOffsetXMM = TagSlabOffsetXMM,
				TagSlabOffsetYMM = TagSlabOffsetYMM,
				TagSlabDotOffsetYMM = TagSlabDotOffsetYMM,
				TagSlabShoulderLengthMM = TagSlabShoulderLengthMM,
				TagSlabLeaderGapMM = TagSlabLeaderGapMM,
				TagSideOffsetYMM = TagSideOffsetYMM,
				TagTopExtraOffsetYMM = TagTopExtraOffsetYMM,
				TagBotExtraOffsetYMM = TagBotExtraOffsetYMM,
				SpotElevationOffsetXMM = SpotElevationOffsetXMM,
				OuterTagSpacingMM = OuterTagSpacingMM,
				OuterTagGapMM = OuterTagGapMM,
				MainSideTagPlacementOption = MainSideTagPlacementOption,
				StirrupTagPlacementOption = StirrupTagPlacementOption,
				MainTagTypeName = SelectedTagType?.DisplayName,
				MainTagTypeNameLeft = SelectedTagTypeLeft?.DisplayName,
				MainTagPlacementOption = MainSideTagPlacementOption,
				SideTagPlacementOption = MainSideTagPlacementOption,
				SingleRebarTagTypeName = SelectedSingleRebarTagType?.DisplayName,
				DimTypeName = SelectedDimensionType?.DisplayName
			};
			ElementDisplayItem<MultiReferenceAnnotationType> selectedMraTagTypeRight = SelectedMraTagTypeRight;
			object obj;
			if (selectedMraTagTypeRight != null)
			{
				obj = selectedMraTagTypeRight.DisplayName;
				if (obj != null)
				{
					goto IL_0252;
				}
			}
			else
			{
				obj = null;
			}
			obj = SelectedMraTagType?.DisplayName;
			goto IL_0252;
			IL_0252:
			configDataMongBang.MraTagTypeName = (string)obj;
			configDataMongBang.MraTagTypeNameRight = SelectedMraTagTypeRight?.DisplayName;
			configDataMongBang.MraTagTypeNameLeft = SelectedMraTagTypeLeft?.DisplayName;
			configDataMongBang.SpotElevationTypeName = SelectedSpotElevationType?.DisplayName;
			configDataMongBang.ViewportTypeName = SelectedViewportType?.DisplayName;
			configDataMongBang.StirrupTagTypeNameLeft = SelectedStirrupTagTypeLeft?.DisplayName;
			configDataMongBang.StirrupTagTypeNameRight = SelectedStirrupTagTypeRight?.DisplayName;
			configDataMongBang.SlabTagTypeNameLeft = SelectedSlabTagTypeLeft?.DisplayName;
			configDataMongBang.SlabTagTypeNameRight = SelectedSlabTagTypeRight?.DisplayName;
			ConfigDataMongBang gparam_ = configDataMongBang;
			string text = WlOir7dew55();
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.WriteAllText(Path.Combine(text, SelectedConfigName + ".json"), JsonSerializerHelper.McUnYeWLV6q(gparam_));
			if (object_2 != null)
			{
				Autodesk.Revit.UI.TaskDialog.Show("Thanh cong", "Da luu cau hinh: " + SelectedConfigName);
			}
			if (!SavedConfigs.Contains(SelectedConfigName))
			{
				SavedConfigs.Add(SelectedConfigName);
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Loi", "Loi khi luu cau hinh: " + ex.Message);
		}
	}

	private void loMirFRfnNF(object object_2)
	{
		try
		{
			object obj;
			if (object_2 == null)
			{
				obj = null;
			}
			else
			{
				obj = object_2.ToString();
				if (obj != null)
				{
					goto IL_000c;
				}
			}
			obj = "Default";
			goto IL_000c;
			IL_000c:
			string text = (string)obj;
			string path = Path.Combine(WlOir7dew55(), text + ".json");
			if (!File.Exists(path))
			{
				return;
			}
			ConfigDataMongBang xt3RI399SGe = JsonSerializerHelper.cGBnYC0I6N9<ConfigDataMongBang>(File.ReadAllText(path));
			if (xt3RI399SGe == null)
			{
				return;
			}
			IsCreateDim = xt3RI399SGe.IsCreateDim;
			IsCreateMainTag = xt3RI399SGe.IsCreateMainTag;
			IsCreateStirrupTag = xt3RI399SGe.IsCreateStirrupTag;
			IsCreateSideTag = xt3RI399SGe.IsCreateSideTag;
			IsCreateSlabTag = xt3RI399SGe.IsCreateSlabTag;
			IsCreateMraTag = xt3RI399SGe.IsCreateMraTag;
			IsCreateSpotElevation = xt3RI399SGe.IsCreateSpotElevation;
			DimOffsetXMM = xt3RI399SGe.DimOffsetXMM;
			DimOffsetYMM = xt3RI399SGe.DimOffsetYMM;
			TagOffsetMM = xt3RI399SGe.TagOffsetMM;
			if (xt3RI399SGe.TagHeightMM > 0.0)
			{
				TagHeightMM = xt3RI399SGe.TagHeightMM;
			}
			if (xt3RI399SGe.TagPaddingMM > 0.0)
			{
				TagPaddingMM = xt3RI399SGe.TagPaddingMM;
			}
			if (!(xt3RI399SGe.MaxDeviationMM <= 0.0))
			{
				MaxDeviationMM = xt3RI399SGe.MaxDeviationMM;
			}
			if (!(xt3RI399SGe.RebarOffsetFactor <= 0.0))
			{
				RebarOffsetFactor = xt3RI399SGe.RebarOffsetFactor;
			}
			if (!(xt3RI399SGe.DimTagOffsetMM <= 0.0))
			{
				DimTagOffsetMM = xt3RI399SGe.DimTagOffsetMM;
			}
			if (xt3RI399SGe.ViewScale > 0)
			{
				ViewScale = xt3RI399SGe.ViewScale;
			}
			if (xt3RI399SGe.OuterTagSpacingMM.HasValue && xt3RI399SGe.OuterTagSpacingMM.Value > 0.0)
			{
				OuterTagSpacingMM = xt3RI399SGe.OuterTagSpacingMM.Value;
			}
			if (xt3RI399SGe.OuterTagGapMM.HasValue && xt3RI399SGe.OuterTagGapMM.Value > 0.0)
			{
				OuterTagGapMM = xt3RI399SGe.OuterTagGapMM.Value;
			}
			StirrupTagOffsetMM = xt3RI399SGe.StirrupTagOffsetMM;
			StirrupMainOffsetYMM = xt3RI399SGe.StirrupMainOffsetYMM;
			if (xt3RI399SGe.StirrupVerticalOffsetYMM != 0.0)
			{
				StirrupVerticalOffsetYMM = xt3RI399SGe.StirrupVerticalOffsetYMM;
			}
			StirrupSideOffsetYMM = xt3RI399SGe.StirrupSideOffsetYMM;
			StirrupHookOffsetYMM = xt3RI399SGe.StirrupHookOffsetYMM;
			MraOffsetYMM = xt3RI399SGe.MraOffsetYMM;
			TagTopParallelOffsetYMM = xt3RI399SGe.TagTopParallelOffsetYMM;
			TagBotParallelOffsetYMM = xt3RI399SGe.TagBotParallelOffsetYMM;
			TagSlabOffsetXMM = xt3RI399SGe.TagSlabOffsetXMM;
			TagSlabOffsetYMM = xt3RI399SGe.TagSlabOffsetYMM;
			TagSlabDotOffsetYMM = xt3RI399SGe.TagSlabDotOffsetYMM;
			TagSlabShoulderLengthMM = xt3RI399SGe.TagSlabShoulderLengthMM;
			TagSlabLeaderGapMM = xt3RI399SGe.TagSlabLeaderGapMM;
			TagSideOffsetYMM = ((xt3RI399SGe.TagSideOffsetYMM <= 0.0) ? 20.0 : xt3RI399SGe.TagSideOffsetYMM);
			TagTopExtraOffsetYMM = xt3RI399SGe.TagTopExtraOffsetYMM;
			TagBotExtraOffsetYMM = xt3RI399SGe.TagBotExtraOffsetYMM;
			SpotElevationOffsetXMM = xt3RI399SGe.SpotElevationOffsetXMM;
			if (!string.IsNullOrEmpty(xt3RI399SGe.DimTypeName))
			{
				SelectedDimensionType = DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> x) => x.DisplayName == xt3RI399SGe.DimTypeName) ?? SelectedDimensionType;
			}
			if (!string.IsNullOrEmpty(xt3RI399SGe.MraTagTypeNameRight))
			{
				SelectedMraTagTypeRight = MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName == xt3RI399SGe.MraTagTypeNameRight) ?? SelectedMraTagTypeRight;
			}
			else if (!string.IsNullOrEmpty(xt3RI399SGe.MraTagTypeName))
			{
				SelectedMraTagTypeRight = MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName == xt3RI399SGe.MraTagTypeName) ?? SelectedMraTagTypeRight;
			}
			if (!string.IsNullOrEmpty(xt3RI399SGe.MraTagTypeNameLeft))
			{
				SelectedMraTagTypeLeft = MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName == xt3RI399SGe.MraTagTypeNameLeft) ?? SelectedMraTagTypeLeft;
			}
			if (SelectedMraTagTypeRight != null && (SelectedMraTagTypeRight.DisplayName.EndsWith("-T") || SelectedMraTagTypeRight.DisplayName.Contains("-T") || SelectedMraTagTypeRight.DisplayName.Contains("_T_")))
			{
				string BWTRIhTUO0t = SelectedMraTagTypeRight.DisplayName.Replace("-T", "-P").Replace("_T_", "_P_");
				ElementDisplayItem<MultiReferenceAnnotationType> elementDisplayItem2 = MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName == BWTRIhTUO0t || x.DisplayName.Contains("-P") || x.DisplayName.Contains("_P_"));
				if (elementDisplayItem2 != null)
				{
					SelectedMraTagTypeRight = elementDisplayItem2;
				}
			}
			if (SelectedMraTagTypeLeft != null && (SelectedMraTagTypeLeft.DisplayName.EndsWith("-P") || SelectedMraTagTypeLeft.DisplayName.Contains("-P") || SelectedMraTagTypeLeft.DisplayName.Contains("_P_")))
			{
				string LKjRIQkfTls = SelectedMraTagTypeLeft.DisplayName.Replace("-P", "-T").Replace("_P_", "_T_");
				ElementDisplayItem<MultiReferenceAnnotationType> elementDisplayItem3 = MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName == LKjRIQkfTls || x.DisplayName.Contains("-T") || x.DisplayName.Contains("_T_"));
				if (elementDisplayItem3 != null)
				{
					SelectedMraTagTypeLeft = elementDisplayItem3;
				}
			}
			SelectedMraTagType = SelectedMraTagTypeRight;
			if (!string.IsNullOrEmpty(xt3RI399SGe.SpotElevationTypeName))
			{
				SelectedSpotElevationType = SpotElevationTypes.FirstOrDefault((ElementDisplayItem<SpotDimensionType> x) => x.DisplayName == xt3RI399SGe.SpotElevationTypeName) ?? SelectedSpotElevationType;
			}
			if (!string.IsNullOrEmpty(xt3RI399SGe.ViewportTypeName))
			{
				SelectedViewportType = ViewportTypes.FirstOrDefault((ElementDisplayItem<ElementType> x) => x.DisplayName == xt3RI399SGe.ViewportTypeName) ?? SelectedViewportType;
			}
			string pMbRIDQckDS = (string.IsNullOrEmpty(xt3RI399SGe.MainTagTypeName) ? xt3RI399SGe.TagTypeName : xt3RI399SGe.MainTagTypeName);
			if (!string.IsNullOrEmpty(pMbRIDQckDS))
			{
				SelectedTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == pMbRIDQckDS) ?? SelectedTagType;
			}
			string aPYRIbvtyEw = xt3RI399SGe.MainTagTypeNameLeft;
			if (string.IsNullOrEmpty(aPYRIbvtyEw))
			{
				SelectedTagTypeLeft = SelectedTagTypeLeft ?? SelectedTagType;
			}
			else
			{
				SelectedTagTypeLeft = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == aPYRIbvtyEw) ?? SelectedTagTypeLeft;
			}
			if (xt3RI399SGe.MainSideTagPlacementOption == 0)
			{
				if (xt3RI399SGe.MainTagPlacementOption == 0)
				{
					MainSideTagPlacementOption = 0;
				}
				else
				{
					MainSideTagPlacementOption = xt3RI399SGe.MainTagPlacementOption;
				}
			}
			else
			{
				MainSideTagPlacementOption = xt3RI399SGe.MainSideTagPlacementOption;
			}
			StirrupTagPlacementOption = xt3RI399SGe.StirrupTagPlacementOption;
			if (!string.IsNullOrEmpty(xt3RI399SGe.SingleRebarTagTypeName))
			{
				SelectedSingleRebarTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == xt3RI399SGe.SingleRebarTagTypeName) ?? SelectedSingleRebarTagType;
			}
			string G8iRIv6xGoL = (string.IsNullOrEmpty(xt3RI399SGe.StirrupTagTypeNameLeft) ? xt3RI399SGe.StirrupTagTypeName : xt3RI399SGe.StirrupTagTypeNameLeft);
			if (!string.IsNullOrEmpty(G8iRIv6xGoL))
			{
				SelectedStirrupTagTypeLeft = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == G8iRIv6xGoL) ?? SelectedStirrupTagTypeLeft;
			}
			string eqNRIBwn1Yv = (string.IsNullOrEmpty(xt3RI399SGe.StirrupTagTypeNameRight) ? xt3RI399SGe.StirrupTagTypeName : xt3RI399SGe.StirrupTagTypeNameRight);
			if (!string.IsNullOrEmpty(eqNRIBwn1Yv))
			{
				SelectedStirrupTagTypeRight = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == eqNRIBwn1Yv) ?? SelectedStirrupTagTypeRight;
			}
			if (SelectedStirrupTagTypeLeft != null && (SelectedStirrupTagTypeLeft.DisplayName.Contains("_P_") || SelectedStirrupTagTypeLeft.DisplayName.Contains("-P")))
			{
				string Pd7RIrTsNTR = SelectedStirrupTagTypeLeft.DisplayName.Replace("_P_", "_T_").Replace("-P", "-T");
				ElementDisplayItem<FamilySymbol> elementDisplayItem4 = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == Pd7RIrTsNTR || x.DisplayName.Contains("_T_") || x.DisplayName.Contains("-T"));
				if (elementDisplayItem4 != null)
				{
					SelectedStirrupTagTypeLeft = elementDisplayItem4;
				}
			}
			if (SelectedStirrupTagTypeRight != null && (SelectedStirrupTagTypeRight.DisplayName.Contains("_T_") || SelectedStirrupTagTypeRight.DisplayName.Contains("-T")))
			{
				string KRGRI0Z8obZ = SelectedStirrupTagTypeRight.DisplayName.Replace("_T_", "_P_").Replace("-T", "-P");
				ElementDisplayItem<FamilySymbol> elementDisplayItem5 = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == KRGRI0Z8obZ || x.DisplayName.Contains("_P_") || x.DisplayName.Contains("-P"));
				if (elementDisplayItem5 != null)
				{
					SelectedStirrupTagTypeRight = elementDisplayItem5;
				}
			}
			if (!string.IsNullOrEmpty(xt3RI399SGe.SlabTagTypeNameLeft))
			{
				SelectedSlabTagTypeLeft = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == xt3RI399SGe.SlabTagTypeNameLeft) ?? SelectedSlabTagTypeLeft;
			}
			if (!string.IsNullOrEmpty(xt3RI399SGe.SlabTagTypeNameRight))
			{
				SelectedSlabTagTypeRight = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == xt3RI399SGe.SlabTagTypeNameRight) ?? SelectedSlabTagTypeRight;
			}
		}
		catch
		{
		}
	}

	private void k5iirYkApXA(object object_2)
	{
		if (!string.IsNullOrWhiteSpace(SelectedConfigName))
		{
			n1BirASVsxk(null);
			if (!SavedConfigs.Contains(SelectedConfigName))
			{
				SavedConfigs.Add(SelectedConfigName);
			}
			SelectedConfigItem = SelectedConfigName;
		}
	}

	private void AEgirdxaFvr(object object_2)
	{
		if (!string.IsNullOrWhiteSpace(SelectedConfigName) && !(SelectedConfigName == "Default"))
		{
			string path = Path.Combine(WlOir7dew55(), SelectedConfigName + ".json");
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			SavedConfigs.Remove(SelectedConfigName);
			SelectedConfigName = "Default";
			SelectedConfigItem = "Default";
		}
	}

	private void DrIirpc8VEK(object object_2)
	{
		try
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
			{
				Filter = "JSON Files (*.json)|*.json",
				Title = "Import Configuration"
			};
			if (openFileDialog.ShowDialog() == true)
			{
				string fileName = openFileDialog.FileName;
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
				string text = WlOir7dew55();
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				string destFileName = Path.Combine(text, fileNameWithoutExtension + ".json");
				File.Copy(fileName, destFileName, overwrite: true);
				UreirgP2uRG();
				j7di0vPFKwF = fileNameWithoutExtension;
				sEDi0b3gGio = fileNameWithoutExtension;
				OnPropertyChanged("SelectedConfigName");
				OnPropertyChanged("SelectedConfigItem");
				loMirFRfnNF(fileNameWithoutExtension);
				Autodesk.Revit.UI.TaskDialog.Show("Thanh cong", "Da nhap cau hinh: " + fileNameWithoutExtension);
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Loi", "Loi khi nhap cau hinh: " + ex.Message);
		}
	}

	private void bD1irtGTOLx(object object_2)
	{
		try
		{
			if (!string.IsNullOrEmpty(SelectedConfigName))
			{
				n1BirASVsxk(null);
				Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
				{
					Filter = "JSON Files (*.json)|*.json",
					Title = "Export Configuration",
					FileName = SelectedConfigName + ".json"
				};
				if (saveFileDialog.ShowDialog() == true)
				{
					string text = Path.Combine(WlOir7dew55(), SelectedConfigName + ".json");
					if (File.Exists(text))
					{
						File.Copy(text, saveFileDialog.FileName, overwrite: true);
						Autodesk.Revit.UI.TaskDialog.Show("Thanh cong", "Da xuat cau hinh: " + SelectedConfigName);
					}
				}
			}
			else
			{
				Autodesk.Revit.UI.TaskDialog.Show("Thong bao", "Vui long chon cau hinh de xuat.");
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Loi", "Loi khi xuat cau hinh: " + ex.Message);
		}
	}

	private void uTcirziWwXi(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigItem))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigItem);
			if (num > 0)
			{
				string selectedConfigItem = SelectedConfigItem;
				SavedConfigs.Move(num, num - 1);
				SelectedConfigItem = selectedConfigItem;
			}
		}
	}

	private void cckiXVGryY3(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigItem))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigItem);
			if (num >= 0 && num < SavedConfigs.Count - 1)
			{
				string selectedConfigItem = SelectedConfigItem;
				SavedConfigs.Move(num, num + 1);
				SelectedConfigItem = selectedConfigItem;
			}
		}
	}

	private void xqriXnLFIHl(object object_2)
	{
		if (u1eiXc2rurd == null || UcIiXTRg5yf == null)
		{
			if (yJUiXjoZdAZ != null)
			{
				ARAiXUxcSU5(yJUiXjoZdAZ);
			}
		}
		else
		{
			u1eiXc2rurd.Request = MongBangRequestId.ScanPreview;
			UcIiXTRg5yf.Raise();
		}
	}

	private void CK1iXs3JMjA()
	{
		PreviewSections.Clear();
		PreviewSections.Add(AutoDimMongBangService.CkNi6Bk7eo5());
		PreviewSections.Add(AutoDimMongBangService.CkNi6Bk7eo5(bool_0: true));
		SelectedPreviewSection = PreviewSections.FirstOrDefault();
	}

	private Element RjRiXHArhfc(Document document_1, ViewSection viewSection_0, ICollection<ElementId> icollection_0)
	{
		if (document_1 == null || viewSection_0 == null)
		{
			return null;
		}
		Element element = null;
		if (icollection_0 != null && icollection_0.Count > 0)
		{
			List<Element> source = (from id in icollection_0
				select document_1.GetElement(id) into e
				where e != null && !(e is Viewport) && !e.IsHidden(viewSection_0)
				select e).ToList();
			element = source.FirstOrDefault((Element e) => e.Category != null && e.Category.Id.bqynAg4Pog4() == -2001300) ?? source.FirstOrDefault((Element e) => e.Category != null && e.Category.Id.bqynAg4Pog4() == -2001320) ?? source.FirstOrDefault((Element e) => e is Floor);
		}
		if (element == null)
		{
			List<Element> list = (from e in new FilteredElementCollector(document_1, viewSection_0.Id).WherePasses(new LogicalOrFilter(new ElementCategoryFilter(BuiltInCategory.OST_StructuralFoundation), new ElementCategoryFilter(BuiltInCategory.OST_StructuralFraming))).WherePasses(new ElementClassFilter(typeof(FamilyInstance)))
				where !e.IsHidden(viewSection_0)
				select e).ToList();
			if (!list.Any())
			{
				list = (from e in new FilteredElementCollector(document_1, viewSection_0.Id).OfCategory(BuiltInCategory.OST_Floors).OfClass(typeof(Floor))
					where !e.IsHidden(viewSection_0)
					select e).ToList();
			}
			if (list.Any())
			{
				List<Element> list2 = list.Where((Element e) => e.Category != null && e.Category.Id.bqynAg4Pog4() == -2001300).ToList();
				List<Element> source2 = ((!list2.Any()) ? list : list2);
				XYZ UAlRI55mTS5 = viewSection_0.Origin;
				element = source2.OrderBy((Element e) =>
				{
					BoundingBoxXYZ boundingBoxXYZ = e.get_BoundingBox((Autodesk.Revit.DB.View)viewSection_0);
					return (boundingBoxXYZ == null) ? double.MaxValue : ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - UAlRI55mTS5).GetLength();
				}).FirstOrDefault();
			}
		}
		return element;
	}

	public void ARAiXUxcSU5(UIDocument uidocument_1)
	{
		try
		{
			if (uidocument_1 == null || uidocument_1.Document == null)
			{
				CK1iXs3JMjA();
				return;
			}
			yJUiXjoZdAZ = uidocument_1;
			b34iXNqpVfv = uidocument_1.Document;
			List<MongBangPreviewSection> list = new List<MongBangPreviewSection>();
			ICollection<ElementId> elementIds = yJUiXjoZdAZ.Selection.GetElementIds();
			Autodesk.Revit.DB.View activeView = b34iXNqpVfv.ActiveView;
			bool flag = activeView is ViewSection && (activeView.ViewType == ViewType.Section || activeView.ViewType == ViewType.Detail || activeView.ViewType == ViewType.Elevation);
			if (elementIds != null && elementIds.Count > 0)
			{
				foreach (Viewport item in elementIds.Select((ElementId elementId_0) => b34iXNqpVfv.GetElement(elementId_0)).OfType<Viewport>().ToList())
				{
					if (!(b34iXNqpVfv.GetElement(item.ViewId) is ViewSection viewSection) || (viewSection.ViewType != ViewType.Section && viewSection.ViewType != ViewType.Detail && viewSection.ViewType != ViewType.Elevation))
					{
						continue;
					}
					Element element = RjRiXHArhfc(b34iXNqpVfv, viewSection, null);
					if (element != null)
					{
						MongBangPreviewSection mongBangPreviewSection = LhtiXmMhGB6.KAgi6vHC4C9(b34iXNqpVfv, viewSection, element);
						if (mongBangPreviewSection != null)
						{
							list.Add(mongBangPreviewSection);
						}
					}
				}
			}
			if (flag)
			{
				ViewSection RaQRI7AO5pF = activeView as ViewSection;
				if (RaQRI7AO5pF != null && !list.Any((MongBangPreviewSection x) => x.ViewIdInt == RaQRI7AO5pF.Id.bqynAg4Pog4()))
				{
					Element element2 = RjRiXHArhfc(b34iXNqpVfv, RaQRI7AO5pF, elementIds);
					if (element2 != null)
					{
						MongBangPreviewSection mongBangPreviewSection2 = LhtiXmMhGB6.KAgi6vHC4C9(b34iXNqpVfv, RaQRI7AO5pF, element2);
						if (mongBangPreviewSection2 != null)
						{
							list.Add(mongBangPreviewSection2);
						}
					}
				}
			}
			PreviewSections.Clear();
			foreach (MongBangPreviewSection item2 in list)
			{
				PreviewSections.Add(item2);
			}
			PreviewSections.Add(AutoDimMongBangService.CkNi6Bk7eo5());
			PreviewSections.Add(AutoDimMongBangService.CkNi6Bk7eo5(bool_0: true));
			SelectedPreviewSection = PreviewSections.FirstOrDefault();
			if (list.Count > 0)
			{
				StatusType = "Info";
				StatusText = $"Đã nhận diện {list.Count} mặt cắt móng băng thực tế từ Revit.";
			}
		}
		catch (Exception ex)
		{
			if (PreviewSections.Count == 0)
			{
				CK1iXs3JMjA();
			}
			AutoDimMongBangService.Log("[ScanPreviewInternal] " + ex.Message);
		}
	}

	private void ML5iXLXuw5N(object object_2)
	{
		n1BirASVsxk(null);
		u1eiXc2rurd.Request = MongBangRequestId.Execute;
		UcIiXTRg5yf.Raise();
	}

	public void vXfiXCVLWQX(UIDocument uidocument_1)
	{
		try
		{
			yJUiXjoZdAZ = uidocument_1;
			b34iXNqpVfv = uidocument_1.Document;
			Autodesk.Revit.DB.View activeView = b34iXNqpVfv.ActiveView;
			bool flag = activeView is ViewSection && (activeView.ViewType == ViewType.Section || activeView.ViewType == ViewType.Detail || activeView.ViewType == ViewType.Elevation);
			ICollection<ElementId> collection = yJUiXjoZdAZ.Selection.GetElementIds();
			if ((collection.Count == 0) & flag)
			{
				collection = new FilteredElementCollector(b34iXNqpVfv, activeView.Id).WherePasses(new LogicalOrFilter(new ElementCategoryFilter(BuiltInCategory.OST_StructuralFoundation), new ElementCategoryFilter(BuiltInCategory.OST_StructuralFraming))).WherePasses(new ElementClassFilter(typeof(FamilyInstance))).ToElementIds();
				if (collection.Count == 0)
				{
					collection = new FilteredElementCollector(b34iXNqpVfv, activeView.Id).OfCategory(BuiltInCategory.OST_Floors).OfClass(typeof(Floor)).ToElementIds();
				}
			}
			if (collection.Count != 0)
			{
				List<Viewport> list = collection.Select((ElementId elementId_0) => b34iXNqpVfv.GetElement(elementId_0)).OfType<Viewport>().ToList();
				List<ViewSection> list2 = new List<ViewSection>();
				foreach (Viewport item2 in list)
				{
					if (b34iXNqpVfv.GetElement(item2.ViewId) is ViewSection viewSection && (viewSection.ViewType == ViewType.Section || viewSection.ViewType == ViewType.Detail || viewSection.ViewType == ViewType.Elevation))
					{
						list2.Add(viewSection);
					}
				}
				if (flag && activeView is ViewSection item)
				{
					list2.Add(item);
				}
				LhtiXmMhGB6.zmBi6UmSTEN();
				using Transaction transaction = new Transaction(b34iXNqpVfv, "Auto Dim Foundation Section");
				FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
				failureHandlingOptions.SetFailuresPreprocessor(new AutoDimMongBangFailuresPreprocessor());
				transaction.SetFailureHandlingOptions(failureHandlingOptions);
				transaction.Start();
				if (list2.Count > 0)
				{
					foreach (ViewSection item3 in list2.Distinct())
					{
						BsPiXeH6EZ1(b34iXNqpVfv, item3);
					}
				}
				foreach (Viewport item4 in list)
				{
					ViewSection zJJRI4YX0nf = b34iXNqpVfv.GetElement(item4.ViewId) as ViewSection;
					if (zJJRI4YX0nf == null || (zJJRI4YX0nf.ViewType != ViewType.Section && zJJRI4YX0nf.ViewType != ViewType.Detail && zJJRI4YX0nf.ViewType != ViewType.Elevation))
					{
						continue;
					}
					List<Element> list3 = (from e in new FilteredElementCollector(b34iXNqpVfv, zJJRI4YX0nf.Id).WherePasses(new LogicalOrFilter(new ElementCategoryFilter(BuiltInCategory.OST_StructuralFoundation), new ElementCategoryFilter(BuiltInCategory.OST_StructuralFraming))).WherePasses(new ElementClassFilter(typeof(FamilyInstance)))
						where !e.IsHidden(zJJRI4YX0nf)
						select e).ToList();
					if (!list3.Any())
					{
						list3 = (from e in new FilteredElementCollector(b34iXNqpVfv, zJJRI4YX0nf.Id).OfCategory(BuiltInCategory.OST_Floors).OfClass(typeof(Floor))
							where !e.IsHidden(zJJRI4YX0nf)
							select e).ToList();
					}
					if (list3.Any())
					{
						List<Element> list4 = list3.Where((Element e) => e.Category != null && e.Category.Id.bqynAg4Pog4() == -2001300).ToList();
						List<Element> source = (list4.Any() ? list4 : list3);
						XYZ lBvRIk2WOpq = zJJRI4YX0nf.Origin;
						Element element = source.OrderBy((Element e) =>
						{
							BoundingBoxXYZ boundingBoxXYZ = e.get_BoundingBox((Autodesk.Revit.DB.View)zJJRI4YX0nf);
							return (boundingBoxXYZ != null) ? ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - lBvRIk2WOpq).GetLength() : double.MaxValue;
						}).FirstOrDefault();
						if (element != null)
						{
							MPAiXijA0Pw(b34iXNqpVfv, zJJRI4YX0nf, element);
						}
					}
				}
				if (flag)
				{
					ViewSection teIRIa65tVT = activeView as ViewSection;
					if (teIRIa65tVT != null)
					{
						Element element2 = null;
						List<Element> source2 = (from elementId_0 in collection
							select b34iXNqpVfv.GetElement(elementId_0) into e
							where e != null && !(e is Viewport) && !e.IsHidden(teIRIa65tVT)
							select e).ToList();
						element2 = source2.FirstOrDefault((Element e) => e.Category != null && e.Category.Id.bqynAg4Pog4() == -2001300) ?? source2.FirstOrDefault((Element e) => e.Category != null && e.Category.Id.bqynAg4Pog4() == -2001320) ?? source2.FirstOrDefault((Element e) => e is Floor);
						if (element2 == null)
						{
							List<Element> list5 = (from e in new FilteredElementCollector(b34iXNqpVfv, teIRIa65tVT.Id).WherePasses(new LogicalOrFilter(new ElementCategoryFilter(BuiltInCategory.OST_StructuralFoundation), new ElementCategoryFilter(BuiltInCategory.OST_StructuralFraming))).WherePasses(new ElementClassFilter(typeof(FamilyInstance)))
								where !e.IsHidden(teIRIa65tVT)
								select e).ToList();
							if (!list5.Any())
							{
								list5 = (from e in new FilteredElementCollector(b34iXNqpVfv, teIRIa65tVT.Id).OfCategory(BuiltInCategory.OST_Floors).OfClass(typeof(Floor))
									where !e.IsHidden(teIRIa65tVT)
									select e).ToList();
							}
							if (list5.Any())
							{
								List<Element> list6 = list5.Where((Element e) => e.Category != null && e.Category.Id.bqynAg4Pog4() == -2001300).ToList();
								List<Element> source3 = (list6.Any() ? list6 : list5);
								XYZ Cn8RIYh4SQM = teIRIa65tVT.Origin;
								element2 = source3.OrderBy((Element e) =>
								{
									BoundingBoxXYZ boundingBoxXYZ = e.get_BoundingBox((Autodesk.Revit.DB.View)teIRIa65tVT);
									return (boundingBoxXYZ == null) ? double.MaxValue : ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - Cn8RIYh4SQM).GetLength();
								}).FirstOrDefault();
							}
						}
						if (element2 != null)
						{
							MPAiXijA0Pw(b34iXNqpVfv, teIRIa65tVT, element2);
						}
					}
				}
				if (transaction.Commit() == TransactionStatus.Committed)
				{
					int num = LhtiXmMhGB6.LJui6LnD3V2(b34iXNqpVfv);
					StatusType = ((num <= 0) ? "Success" : "Warning");
					StatusText = ((num > 0) ? $"Có {num} tag/MRA cần kiểm tra. Xem AutoDimMongBang.log trong thư mục Logs của HtStructural." : $"Hoàn tất tạo Dim & Tag MCN móng ({DateTime.Now:HH:mm:ss})");
				}
				else
				{
					StatusType = "Warning";
					StatusText = "Chưa lưu được Dim & Tag MCN móng. Kiểm tra cảnh báo Revit.";
				}
				return;
			}
			Autodesk.Revit.UI.TaskDialog.Show("Thông báo", "Vui lòng mở View Mặt cắt móng, hoặc Chọn Viewports trên Sheet, hoặc Chọn móng trước khi chạy Tool!");
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Lỗi", "Lỗi khi chạy: " + ex.Message);
		}
	}

	public void MPAiXijA0Pw(Document document_1, ViewSection viewSection_0, Element element_0)
	{
		if (IsCreateDim && SelectedDimensionType != null)
		{
			LhtiXmMhGB6.NksiQFJGOht(document_1, viewSection_0, element_0, SelectedDimensionType.Element, DimOffsetXMM / 304.8, DimOffsetYMM / 304.8, null);
		}
		if (IsCreateSpotElevation && SelectedSpotElevationType != null)
		{
			LhtiXmMhGB6.bcpiQdDI1WY(document_1, viewSection_0, element_0, SelectedSpotElevationType.Element, SpotElevationOffsetXMM / 304.8);
		}
		AutoDimMongBangTagSettings autoDimMongBangTagSettings2 = new AutoDimMongBangTagSettings
		{
			IsCreateMainTag = IsCreateMainTag,
			IsCreateStirrupTag = IsCreateStirrupTag,
			IsCreateSideTag = IsCreateSideTag,
			IsCreateSlabTag = IsCreateSlabTag
		};
		ElementDisplayItem<FamilySymbol> selectedTagTypeLeft = SelectedTagTypeLeft;
		object obj;
		if (selectedTagTypeLeft == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedTagTypeLeft.Element;
			if (obj != null)
			{
				goto IL_007d;
			}
		}
		ElementDisplayItem<FamilySymbol> selectedTagType = SelectedTagType;
		if (selectedTagType == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedTagType.Element;
			if (obj != null)
			{
				goto IL_007d;
			}
		}
		obj = TagTypes.FirstOrDefault()?.Element;
		goto IL_007d;
		IL_04af:
		object obj2;
		autoDimMongBangTagSettings2.MraTagTypeLeft = (MultiReferenceAnnotationType)obj2;
		autoDimMongBangTagSettings2.TagOffsetX = TagOffsetMM / 304.8;
		autoDimMongBangTagSettings2.OuterTagSpacingMM = OuterTagSpacingMM;
		autoDimMongBangTagSettings2.OuterTagGapMM = OuterTagGapMM;
		autoDimMongBangTagSettings2.TagHeightMM = TagHeightMM;
		autoDimMongBangTagSettings2.TagPaddingMM = TagPaddingMM;
		autoDimMongBangTagSettings2.MaxDeviationMM = MaxDeviationMM;
		autoDimMongBangTagSettings2.RebarOffsetFactor = RebarOffsetFactor;
		autoDimMongBangTagSettings2.DimTagOffsetMM = DimTagOffsetMM;
		autoDimMongBangTagSettings2.TagVerticalOffsetY = TagVerticalOffsetYMM / 304.8;
		autoDimMongBangTagSettings2.TagSideOffsetY = TagSideOffsetYMM / 304.8;
		autoDimMongBangTagSettings2.TagTopParallelOffsetY = TagTopParallelOffsetYMM / 304.8;
		autoDimMongBangTagSettings2.TagTopDotOffsetY = TagTopDotOffsetYMM / 304.8;
		autoDimMongBangTagSettings2.TagTopExtraOffsetY = TagTopExtraOffsetYMM / 304.8;
		autoDimMongBangTagSettings2.TagBotParallelOffsetY = TagBotParallelOffsetYMM / 304.8;
		autoDimMongBangTagSettings2.TagBotDotOffsetY = TagBotDotOffsetYMM / 304.8;
		autoDimMongBangTagSettings2.TagBotExtraOffsetY = TagBotExtraOffsetYMM / 304.8;
		autoDimMongBangTagSettings2.TagSlabOffsetX = TagSlabOffsetXMM / 304.8;
		autoDimMongBangTagSettings2.TagSlabOffsetY = TagSlabOffsetYMM / 304.8;
		autoDimMongBangTagSettings2.TagSlabDotOffsetY = TagSlabDotOffsetYMM / 304.8;
		autoDimMongBangTagSettings2.TagSlabShoulderLengthMM = TagSlabShoulderLengthMM;
		autoDimMongBangTagSettings2.TagSlabLeaderGapMM = TagSlabLeaderGapMM;
		autoDimMongBangTagSettings2.StirrupTagOffsetX = StirrupTagOffsetMM / 304.8;
		autoDimMongBangTagSettings2.StirrupMainOffsetY = StirrupMainOffsetYMM / 304.8;
		autoDimMongBangTagSettings2.StirrupVerticalOffsetY = StirrupVerticalOffsetYMM / 304.8;
		autoDimMongBangTagSettings2.StirrupSideOffsetY = StirrupSideOffsetYMM / 304.8;
		autoDimMongBangTagSettings2.StirrupHookOffsetY = StirrupHookOffsetYMM / 304.8;
		autoDimMongBangTagSettings2.MraOffsetY = MraOffsetYMM / 304.8;
		AutoDimMongBangTagSettings djXCDpiQCUtoudN5baFo_ = autoDimMongBangTagSettings2;
		LhtiXmMhGB6.fuuiQpCtVHf(document_1, viewSection_0, element_0, djXCDpiQCUtoudN5baFo_);
		return;
		IL_01da:
		object obj3;
		autoDimMongBangTagSettings2.SlabTagTypeRight = (Element)obj3;
		autoDimMongBangTagSettings2.SingleRebarTagType = SelectedSingleRebarTagType?.Element;
		ElementDisplayItem<MultiReferenceAnnotationType> selectedMraTagTypeRight = SelectedMraTagTypeRight;
		object obj4;
		if (selectedMraTagTypeRight == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = selectedMraTagTypeRight.Element;
			if (obj4 != null)
			{
				goto IL_0220;
			}
		}
		ElementDisplayItem<MultiReferenceAnnotationType> selectedMraTagTypeLeft = SelectedMraTagTypeLeft;
		if (selectedMraTagTypeLeft == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = selectedMraTagTypeLeft.Element;
			if (obj4 != null)
			{
				goto IL_0220;
			}
		}
		obj4 = SelectedMraTagType?.Element;
		goto IL_0220;
		IL_00ae:
		object obj5;
		autoDimMongBangTagSettings2.TagTypeRight = (Element)obj5;
		autoDimMongBangTagSettings2.MainTagPlacementOption = MainSideTagPlacementOption;
		autoDimMongBangTagSettings2.SideTagPlacementOption = MainSideTagPlacementOption;
		autoDimMongBangTagSettings2.MainSideTagPlacementOption = MainSideTagPlacementOption;
		autoDimMongBangTagSettings2.StirrupTagPlacementOption = StirrupTagPlacementOption;
		ElementDisplayItem<FamilySymbol> selectedStirrupTagTypeLeft = SelectedStirrupTagTypeLeft;
		object obj6;
		if (selectedStirrupTagTypeLeft == null)
		{
			obj6 = null;
		}
		else
		{
			obj6 = selectedStirrupTagTypeLeft.Element;
			if (obj6 != null)
			{
				goto IL_0118;
			}
		}
		ElementDisplayItem<FamilySymbol> selectedTagType2 = SelectedTagType;
		if (selectedTagType2 == null)
		{
			obj6 = null;
		}
		else
		{
			obj6 = selectedTagType2.Element;
			if (obj6 != null)
			{
				goto IL_0118;
			}
		}
		obj6 = TagTypes.FirstOrDefault()?.Element;
		goto IL_0118;
		IL_0255:
		object obj7;
		autoDimMongBangTagSettings2.MraTagTypeRight = (MultiReferenceAnnotationType)obj7;
		ElementDisplayItem<MultiReferenceAnnotationType> selectedMraTagTypeLeft2 = SelectedMraTagTypeLeft;
		if (selectedMraTagTypeLeft2 != null)
		{
			obj2 = selectedMraTagTypeLeft2.Element;
			if (obj2 != null)
			{
				goto IL_04af;
			}
		}
		else
		{
			obj2 = null;
		}
		ElementDisplayItem<MultiReferenceAnnotationType> selectedMraTagTypeRight2 = SelectedMraTagTypeRight;
		if (selectedMraTagTypeRight2 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedMraTagTypeRight2.Element;
			if (obj2 != null)
			{
				goto IL_04af;
			}
		}
		obj2 = SelectedMraTagType?.Element;
		goto IL_04af;
		IL_007d:
		autoDimMongBangTagSettings2.TagTypeLeft = (Element)obj;
		ElementDisplayItem<FamilySymbol> selectedTagType3 = SelectedTagType;
		if (selectedTagType3 != null)
		{
			obj5 = selectedTagType3.Element;
			if (obj5 != null)
			{
				goto IL_00ae;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = TagTypes.FirstOrDefault()?.Element;
		goto IL_00ae;
		IL_0118:
		autoDimMongBangTagSettings2.StirrupTagTypeLeft = (Element)obj6;
		ElementDisplayItem<FamilySymbol> selectedStirrupTagTypeRight = SelectedStirrupTagTypeRight;
		object obj8;
		if (selectedStirrupTagTypeRight == null)
		{
			obj8 = null;
		}
		else
		{
			obj8 = selectedStirrupTagTypeRight.Element;
			if (obj8 != null)
			{
				goto IL_0159;
			}
		}
		ElementDisplayItem<FamilySymbol> selectedStirrupTagTypeLeft2 = SelectedStirrupTagTypeLeft;
		if (selectedStirrupTagTypeLeft2 != null)
		{
			obj8 = selectedStirrupTagTypeLeft2.Element;
			if (obj8 != null)
			{
				goto IL_0159;
			}
		}
		else
		{
			obj8 = null;
		}
		ElementDisplayItem<FamilySymbol> selectedTagType4 = SelectedTagType;
		if (selectedTagType4 != null)
		{
			obj8 = selectedTagType4.Element;
			if (obj8 != null)
			{
				goto IL_0159;
			}
		}
		else
		{
			obj8 = null;
		}
		obj8 = TagTypes.FirstOrDefault()?.Element;
		goto IL_0159;
		IL_0220:
		autoDimMongBangTagSettings2.MraTagType = (MultiReferenceAnnotationType)obj4;
		ElementDisplayItem<MultiReferenceAnnotationType> selectedMraTagTypeRight3 = SelectedMraTagTypeRight;
		if (selectedMraTagTypeRight3 == null)
		{
			obj7 = null;
		}
		else
		{
			obj7 = selectedMraTagTypeRight3.Element;
			if (obj7 != null)
			{
				goto IL_0255;
			}
		}
		ElementDisplayItem<MultiReferenceAnnotationType> selectedMraTagTypeLeft3 = SelectedMraTagTypeLeft;
		if (selectedMraTagTypeLeft3 == null)
		{
			obj7 = null;
		}
		else
		{
			obj7 = selectedMraTagTypeLeft3.Element;
			if (obj7 != null)
			{
				goto IL_0255;
			}
		}
		obj7 = SelectedMraTagType?.Element;
		goto IL_0255;
		IL_0159:
		autoDimMongBangTagSettings2.StirrupTagTypeRight = (Element)obj8;
		ElementDisplayItem<FamilySymbol> selectedSlabTagTypeLeft = SelectedSlabTagTypeLeft;
		object obj9;
		if (selectedSlabTagTypeLeft == null)
		{
			obj9 = null;
		}
		else
		{
			obj9 = selectedSlabTagTypeLeft.Element;
			if (obj9 != null)
			{
				goto IL_01ae;
			}
		}
		ElementDisplayItem<FamilySymbol> selectedTagTypeLeft2 = SelectedTagTypeLeft;
		if (selectedTagTypeLeft2 == null)
		{
			obj9 = null;
		}
		else
		{
			obj9 = selectedTagTypeLeft2.Element;
			if (obj9 != null)
			{
				goto IL_01ae;
			}
		}
		ElementDisplayItem<FamilySymbol> selectedStirrupTagTypeLeft3 = SelectedStirrupTagTypeLeft;
		if (selectedStirrupTagTypeLeft3 == null)
		{
			obj9 = null;
		}
		else
		{
			obj9 = selectedStirrupTagTypeLeft3.Element;
			if (obj9 != null)
			{
				goto IL_01ae;
			}
		}
		ElementDisplayItem<FamilySymbol> selectedTagType5 = SelectedTagType;
		if (selectedTagType5 == null)
		{
			obj9 = null;
		}
		else
		{
			obj9 = selectedTagType5.Element;
			if (obj9 != null)
			{
				goto IL_01ae;
			}
		}
		obj9 = TagTypes.FirstOrDefault()?.Element;
		goto IL_01ae;
		IL_01ae:
		autoDimMongBangTagSettings2.SlabTagTypeLeft = (Element)obj9;
		ElementDisplayItem<FamilySymbol> selectedSlabTagTypeRight = SelectedSlabTagTypeRight;
		if (selectedSlabTagTypeRight == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = selectedSlabTagTypeRight.Element;
			if (obj3 != null)
			{
				goto IL_01da;
			}
		}
		ElementDisplayItem<FamilySymbol> selectedTagType6 = SelectedTagType;
		if (selectedTagType6 != null)
		{
			obj3 = selectedTagType6.Element;
			if (obj3 != null)
			{
				goto IL_01da;
			}
		}
		else
		{
			obj3 = null;
		}
		ElementDisplayItem<FamilySymbol> selectedStirrupTagTypeRight2 = SelectedStirrupTagTypeRight;
		if (selectedStirrupTagTypeRight2 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = selectedStirrupTagTypeRight2.Element;
			if (obj3 != null)
			{
				goto IL_01da;
			}
		}
		obj3 = TagTypes.FirstOrDefault()?.Element;
		goto IL_01da;
	}

	private void BsPiXeH6EZ1(Document document_1, Autodesk.Revit.DB.View view_0)
	{
		try
		{
			List<ElementId> list = new List<ElementId>();
			ICollection<ElementId> collection = new FilteredElementCollector(document_1, view_0.Id).OfCategory(BuiltInCategory.OST_MultiReferenceAnnotations).WhereElementIsNotElementType().ToElementIds();
			list.AddRange(collection);
			ICollection<ElementId> collection2 = new FilteredElementCollector(document_1, view_0.Id).OfCategory(BuiltInCategory.OST_Dimensions).WhereElementIsNotElementType().ToElementIds();
			list.AddRange(collection2);
			IEnumerable<ElementId> collection3 = from c in new FilteredElementCollector(document_1, view_0.Id).OfClass(typeof(CurveElement))
				where c is DetailCurve
				select c.Id;
			list.AddRange(collection3);
			ICollection<ElementId> collection4 = new FilteredElementCollector(document_1, view_0.Id).OfCategory(BuiltInCategory.OST_RebarTags).WhereElementIsNotElementType().ToElementIds();
			list.AddRange(collection4);
			ICollection<ElementId> collection5 = new FilteredElementCollector(document_1, view_0.Id).OfCategory(BuiltInCategory.OST_SpotElevations).WhereElementIsNotElementType().ToElementIds();
			list.AddRange(collection5);
			List<ElementId> list2 = list.Distinct().ToList();
			if (list2.Count > 0)
			{
				try
				{
					document_1.Delete(list2);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	private void Close(object obj)
	{
		CloseAction?.Invoke();
	}

	[CompilerGenerated]
	private bool dsxiXlsLBf5(ElementDisplayItem<MultiReferenceAnnotationType> elementDisplayItem_13)
	{
		if (elementDisplayItem_13 == SelectedMraTagTypeRight)
		{
			return false;
		}
		if (elementDisplayItem_13.DisplayName.Contains("T"))
		{
			return true;
		}
		return elementDisplayItem_13.DisplayName.Contains("Left");
	}

	[CompilerGenerated]
	private Element mwoiXMMouKb(ElementId elementId_0)
	{
		return b34iXNqpVfv.GetElement(elementId_0);
	}

	[CompilerGenerated]
	private Element HNwiX9fb81v(ElementId elementId_0)
	{
		return b34iXNqpVfv.GetElement(elementId_0);
	}

	[CompilerGenerated]
	private Element N7OiXxqFvZV(ElementId elementId_0)
	{
		return b34iXNqpVfv.GetElement(elementId_0);
	}

	internal static bool PkunIZQsroXAq0epunBU()
	{
		return x4xbRLQs65CfFpIPqsqa == null;
	}
}
