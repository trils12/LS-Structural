using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Input;
using HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Services.DraftingExport;
using HtStructural.Addin.Features.Setup.Management;
using Microsoft.Win32;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Rebar.Foundation;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using Wall = Autodesk.Revit.DB.Wall;

public class MongBangDetailViewModel : MongBangObservableObject
{
	private readonly ExternalCommandData sG3Cdbtx3Z1;

	private readonly UIApplication Oj2CdvGwyjX;

	private readonly Document tnKCdBYsqED;

	private readonly MongBangExternalHandler gWeCdGkNHSf;

	private readonly ExternalEvent tI8Cdhi8rgT;

	private MongBangStripModel q1FCdwV3o8y;

	private MongBangStripModel ce2CdQGGHfO;

	private bool qRwCd6JpgJ5;

	private bool L7gCdrvTUUc;

	private bool wr0CdX9AnWM;

	private bool EhOCd09DgKy;

	private bool g1lCd2n1Txw;

	private bool T9fCdfhGREe;

	private bool pxxCdIuNShJ;

	private bool NcWCdyfZotG;

	private long RZeCdS1iycQ;

	[CompilerGenerated]
	private Action<MongBangPlanData, MongBangStripModel, IList<MongBangStripModel>, bool> HMsCdW1peg0;

	[CompilerGenerated]
	private Action<MongBangDetailSheet, bool> JmTCd8Nsthv;

	[CompilerGenerated]
	private Action QptCd5jhbSm;

	[CompilerGenerated]
	private Action LgdCdu7Od8I;

	[CompilerGenerated]
	private Action XatCd1A8K7e;

	[CompilerGenerated]
	private Action j3ACd7SyRdb;

	[CompilerGenerated]
	private Action DUACdOJESoS;

	[CompilerGenerated]
	private Action rFHCdqfG4f8;

	[CompilerGenerated]
	private Action Qa0CdgKsmSt;

	[CompilerGenerated]
	private Action q2RCdacQLhT;

	[CompilerGenerated]
	private Action nkfCdKLUKpI;

	[CompilerGenerated]
	private readonly List<string> AJ4CdEfoocM = new List<string>
	{
		"D6", "D8", "D10", "D12", "D14", "D16", "D18", "D20", "D22", "D25",
		"D28", "D32"
	};

	[CompilerGenerated]
	private readonly List<string> CqvCd49fO6i = new List<string> { "B15", "B20", "B22.5", "B25", "B30", "B35", "B40" };

	[CompilerGenerated]
	private readonly List<string> YFCCdo3gN7A = new List<string> { "CB240-T", "CB300-T", "CB300-V", "CB400-V", "CB500-V" };

	[CompilerGenerated]
	private readonly List<MongBangLabeledOption<MongBangSectionCutMode>> SbcCdk2TAq2 = new List<MongBangLabeledOption<MongBangSectionCutMode>>
	{
		new MongBangLabeledOption<MongBangSectionCutMode>
		{
			Value = MongBangSectionCutMode.SupportAndMidAutoMerge,
			Label = "Gối + Nhịp (Tự gộp)"
		},
		new MongBangLabeledOption<MongBangSectionCutMode>
		{
			Value = MongBangSectionCutMode.AllSupportsAndMidSpans,
			Label = "Tất cả Gối & Nhịp"
		},
		new MongBangLabeledOption<MongBangSectionCutMode>
		{
			Value = MongBangSectionCutMode.RepresentativeTwoCuts,
			Label = "2 MC đại diện (Gối + Nhịp)"
		}
	};

	[CompilerGenerated]
	private readonly List<string> q5KCdAEGWiE = new List<string> { "Theo Zone", "Rải đều" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> TpyCdFIixJU = new ObservableCollection<string> { "Auto Fit", "TL 1:20", "TL 1:25", "TL 1:30", "TL 1:35", "TL 1:40", "TL 1:50", "TL 1:75", "TL 1:100" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> iq5CdYOZtG5 = new ObservableCollection<string> { "Auto Fit", "TL 1:15", "TL 1:20", "TL 1:25", "TL 1:30" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> GU3Cdd5yuJh = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> T0yCdpfROSk = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> bUUCdt4QNiY = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> Rg4Cdz4TTxp = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> OuoCpVSBXYq = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<TitleBlockOption> DcKCpnMCIH1 = new ObservableCollection<TitleBlockOption>();

	[CompilerGenerated]
	private readonly ObservableCollection<MongBangViewTemplateOption> E5ECpsd6taf = new ObservableCollection<MongBangViewTemplateOption>();

	[CompilerGenerated]
	private readonly ObservableCollection<MongBangLevelItem> m4SCpHEwm6b = new ObservableCollection<MongBangLevelItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<MongBangStripModel> k6xCpUbUH2s = new ObservableCollection<MongBangStripModel>();

	[CompilerGenerated]
	private readonly ICollectionView XAMCpLmZs3G;

	[CompilerGenerated]
	private readonly ObservableCollection<MongBangStripModel> pfjCpCHWZlq = new ObservableCollection<MongBangStripModel>();

	[CompilerGenerated]
	private readonly ObservableCollection<MongBangChecklistItem> uDxCpigRhlc = new ObservableCollection<MongBangChecklistItem>();

	[CompilerGenerated]
	private ObservableCollection<int[]> RapCpe5dhXB = new ObservableCollection<int[]>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> mVACplDcZUJ = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> aqVCpM6D9WI = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<MongBangLocationColumn> TucCp93gMrR = new ObservableCollection<MongBangLocationColumn>();

	[CompilerGenerated]
	private MongBangPlanData fEoCpxQb7QX;

	[CompilerGenerated]
	private MongBangDetailSheet IAGCpmGpsO9;

	private int IAhCpjuUP1N;

	private int EkeCpNjcuXe;

	private int LHVCpc3FL0M;

	private MongBangLevelItem jcvCpTcFsPM;

	private MongBangStripModel KIdCp3vJt21;

	private MongBangPlanToolMode txDCpZ51usb;

	private bool FjuCpPDx0AU = true;

	private MongBangOsnapModes yq8CpRRIt3j = MongBangOsnapModes.All;

	private bool hUiCpJLBUgH;

	private string j0tCpDid1J9 = "Click: Chọn tuyến | Ctrl+Click: Chọn nhiều | Double-Click: Chi tiết 2D | Click cột: Bật/tắt gối | Kéo Grip: Co giãn chiều dài";

	private string U6UCpbu6k3J = "BT: 0.00 m3 | VK: 0.00 m2 | Thép: 0.0 kg (0.0 kg/m3)";

	private bool xiCCpvZRZX3;

	private bool EHPCpBIJvrR;

	private string j3WCpGq3h96 = "4D16";

	private string IiMCphdL4TK = string.Empty;

	private string JGBCpwaNoag = "4D20";

	private string T5LCpQiQKnr = string.Empty;

	private bool zEeCp6tg2gq;

	private bool J5ZCprx4IDD;

	private bool VqkCpXLF07Y;

	private bool yhmCp041p0x;

	private string GYyCp2ulwMR = "2D16";

	private string uPACpffpMSl = "2D20";

	private bool ArqCpIdcp2R;

	private bool wnwCpykHhKW;

	private string ciZCpSayKZl = string.Empty;

	private bool Q2ICpWRwlW6 = true;

	private bool gMICp8kHr9n;

	private bool CROCp5ipgea;

	private bool HS4CpuRplCF;

	private bool ABTCp1wZv3k = true;

	private string jeuCp7rUrN3 = "Tổng toàn bộ: 0 tuyến (0 móng) | BT: 0.00 m³ | VK: 0.00 m² | Thép: 0.0 kg (0.0 kg/m³)";

	private bool Ha1CpO8jULv;

	private bool vP3CpqhHg7t;

	private TitleBlockOption HlkCpg5g58W;

	private MongBangViewTemplateOption nkcCpaZKZrh;

	private string VkcCpKcrKix = "Auto Fit";

	private string b85CpErQSGH = "Auto Fit";

	private string JTXCp461j95 = "Chưa có dữ liệu tính toán 2D";

	private string lNsCpoqdVqU = "Sẵn sàng. Chọn tuyến móng trên Mặt bằng hoặc chuyển sang Chi tiết & 2D.";

	private string nu4CpkcNyio = "GeneralSettings";

	private MongBangChecklistItem JoWCpABW97m;

	private string TTCCpFG7nql;

	private string CCXCpY4IpGd;

	private string rqTCpdug2QL = Strings.Common_Msg_NoConfig;

	private MongBangSupport YZtCppqqqRU;

	[CompilerGenerated]
	private bool peFCptyrshh;

	[CompilerGenerated]
	private bool eBaCpz3i2Rh;

	[CompilerGenerated]
	private readonly ICommand W1TCtVefV3S;

	[CompilerGenerated]
	private readonly ICommand wjDCtnqLf6R;

	[CompilerGenerated]
	private readonly ICommand vZjCtsw3xys;

	[CompilerGenerated]
	private readonly ICommand PCnCtHrSub4;

	[CompilerGenerated]
	private readonly ICommand wBSCtUNvsta;

	[CompilerGenerated]
	private readonly ICommand cbmCtLCdy9a;

	[CompilerGenerated]
	private readonly ICommand NSXCtC561xZ;

	[CompilerGenerated]
	private readonly ICommand kxcCtiCLNPo;

	[CompilerGenerated]
	private readonly ICommand xjMCtesNdmT;

	[CompilerGenerated]
	private readonly ICommand VRqCtlSLVAK;

	[CompilerGenerated]
	private readonly ICommand BmGCtMnSN2P;

	[CompilerGenerated]
	private readonly ICommand YYDCt9mKcPw;

	[CompilerGenerated]
	private readonly ICommand AvDCtx53QXr;

	[CompilerGenerated]
	private readonly ICommand FduCtmHcBJN;

	[CompilerGenerated]
	private readonly ICommand pLUCtjVHXdj;

	[CompilerGenerated]
	private readonly ICommand XgZCtNNPy5b;

	[CompilerGenerated]
	private readonly ICommand KniCtcXDhGe;

	[CompilerGenerated]
	private readonly ICommand pC4CtTq7vtp;

	[CompilerGenerated]
	private readonly ICommand QEjCt3tDoio;

	[CompilerGenerated]
	private readonly ICommand inRCtZgV7aw;

	[CompilerGenerated]
	private readonly ICommand rPVCtPaJgGw;

	[CompilerGenerated]
	private readonly ICommand X4tCtRqU2sZ;

	[CompilerGenerated]
	private readonly ICommand IRICtJeYs9J;

	[CompilerGenerated]
	private readonly ICommand hiXCtDY0uBU;

	[CompilerGenerated]
	private readonly ICommand tumCtbYNilC;

	[CompilerGenerated]
	private readonly ICommand N2ECtv3kZ5Y;

	[CompilerGenerated]
	private readonly ICommand NwmCtB7poe3;

	[CompilerGenerated]
	private readonly ICommand uFZCtGsNR0M;

	[CompilerGenerated]
	private readonly ICommand UkNCth7ubwJ;

	[CompilerGenerated]
	private readonly ICommand l2HCtwrirKb;

	[CompilerGenerated]
	private readonly ICommand KioCtQCP0MR;

	[CompilerGenerated]
	private readonly ICommand xX9Ct6w1JtR;

	[CompilerGenerated]
	private readonly ICommand goqCtrQlnWh;

	[CompilerGenerated]
	private readonly ICommand Of9CtXDSjWG;

	[CompilerGenerated]
	private readonly ICommand vYUCt0eNkaf;

	[CompilerGenerated]
	private readonly ICommand mmUCt23CoM2;

	[CompilerGenerated]
	private readonly ICommand Op5Ctfpjg3C;

	[CompilerGenerated]
	private readonly ICommand rYSCtIATUi4;

	[CompilerGenerated]
	private readonly ICommand DnGCtyNFYHX;

	[CompilerGenerated]
	private readonly ICommand oOjCtSwBnnU;

	[CompilerGenerated]
	private readonly ICommand BUoCtWGyaYM;

	[CompilerGenerated]
	private readonly ICommand JBNCt8llvcv;

	[CompilerGenerated]
	private readonly ICommand oxGCt5BANMQ;

	[CompilerGenerated]
	private readonly ICommand bxgCtuZT9D9;

	[CompilerGenerated]
	private readonly ICommand M8ICt1GIIp4;

	[CompilerGenerated]
	private readonly ICommand Nb3Ct7kUFHk;

	[CompilerGenerated]
	private readonly ICommand KWGCtO4oNsy;

	[CompilerGenerated]
	private readonly ICommand RxmCtqVShk1;

	[CompilerGenerated]
	private readonly ICommand ootCtgpefFY;

	[CompilerGenerated]
	private readonly ICommand k6OCta79Ir8;

	[CompilerGenerated]
	private readonly ICommand vEhCtKNY6w8;

	[CompilerGenerated]
	private readonly ICommand bdtCtE6H7la;

	[CompilerGenerated]
	private readonly ICommand dKBCt4O60ac;

	[CompilerGenerated]
	private readonly ICommand Rk4CtoQ6gRw;

	[CompilerGenerated]
	private readonly ICommand sNFCtkldv0A;

	[CompilerGenerated]
	private readonly ICommand b16CtAj9Fvn;

	[CompilerGenerated]
	private readonly ICommand s1DCtFEOnoM;

	[CompilerGenerated]
	private readonly ICommand J43CtYK7bgE;

	[CompilerGenerated]
	private readonly ICommand sGCCtdjC71t;

	[CompilerGenerated]
	private readonly ICommand V9HCtpBPMEW;

	[CompilerGenerated]
	private readonly ICommand v1jCttF8qC3;

	[CompilerGenerated]
	private readonly ICommand OOdCtzyIR4u;

	[CompilerGenerated]
	private readonly ICommand kd9CzVFxSbe;

	[CompilerGenerated]
	private readonly ICommand Qe2CznE48I7;

	private RebarScheduleViewModel kUxCzslDnT6;

	private static object jQJC3ewp1y7vt75UJGsp;

	public MongBangStripModel Model
	{
		get
		{
			return q1FCdwV3o8y;
		}
		set
		{
			if (q1FCdwV3o8y != value)
			{
				rk6CFRDkWZo(q1FCdwV3o8y);
				q1FCdwV3o8y = value ?? new MongBangStripModel();
				RZeCdS1iycQ = q1FCdwV3o8y.PrimaryHostId;
				Qn8CFPBdnvw(q1FCdwV3o8y);
				xrHCEcTLJ7U("Model");
				LAXCF6UtsQi();
			}
		}
	}

	public List<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return AJ4CdEfoocM;
		}
	}

	public List<string> ConcreteGrades
	{
		[CompilerGenerated]
		get
		{
			return CqvCd49fO6i;
		}
	}

	public List<string> SteelGrades
	{
		[CompilerGenerated]
		get
		{
			return YFCCdo3gN7A;
		}
	}

	public List<MongBangLabeledOption<MongBangSectionCutMode>> SectionCutModeOptions
	{
		[CompilerGenerated]
		get
		{
			return SbcCdk2TAq2;
		}
	}

	public List<string> StirrupLayoutTypes
	{
		[CompilerGenerated]
		get
		{
			return q5KCdAEGWiE;
		}
	}

	public ObservableCollection<string> ScaleOptions
	{
		[CompilerGenerated]
		get
		{
			return TpyCdFIixJU;
		}
	}

	public ObservableCollection<string> McnScaleOptions
	{
		[CompilerGenerated]
		get
		{
			return iq5CdYOZtG5;
		}
	}

	public ObservableCollection<string> HookTypes
	{
		[CompilerGenerated]
		get
		{
			return GU3Cdd5yuJh;
		}
	}

	public ObservableCollection<string> StirrupHookTypes
	{
		[CompilerGenerated]
		get
		{
			return T0yCdpfROSk;
		}
	}

	public ObservableCollection<string> StandardHookTypes
	{
		[CompilerGenerated]
		get
		{
			return bUUCdt4QNiY;
		}
	}

	public ObservableCollection<string> AvailableSingleStirrupHookTypes
	{
		get
		{
			if (IsClosedStirrupType)
			{
				return StirrupHookTypes;
			}
			return StandardHookTypes;
		}
	}

	public ObservableCollection<string> TopLocationOptions
	{
		[CompilerGenerated]
		get
		{
			return Rg4Cdz4TTxp;
		}
	}

	public ObservableCollection<string> BottomLocationOptions
	{
		[CompilerGenerated]
		get
		{
			return OuoCpVSBXYq;
		}
	}

	public ObservableCollection<TitleBlockOption> AvailableTitleBlocks
	{
		[CompilerGenerated]
		get
		{
			return DcKCpnMCIH1;
		}
	}

	public ObservableCollection<MongBangViewTemplateOption> AvailableDraftingViewTemplates
	{
		[CompilerGenerated]
		get
		{
			return E5ECpsd6taf;
		}
	}

	public ObservableCollection<MongBangLevelItem> Levels
	{
		[CompilerGenerated]
		get
		{
			return m4SCpHEwm6b;
		}
	}

	public ObservableCollection<MongBangStripModel> Strips
	{
		[CompilerGenerated]
		get
		{
			return k6xCpUbUH2s;
		}
	}

	public ICollectionView FilteredStrips
	{
		[CompilerGenerated]
		get
		{
			return XAMCpLmZs3G;
		}
	}

	public ObservableCollection<MongBangStripModel> MultiSelectedStrips
	{
		[CompilerGenerated]
		get
		{
			return pfjCpCHWZlq;
		}
	}

	public ObservableCollection<MongBangChecklistItem> RebarItems
	{
		[CompilerGenerated]
		get
		{
			return uDxCpigRhlc;
		}
	}

	public ObservableCollection<int[]> SingleStirrupPairs
	{
		[CompilerGenerated]
		get
		{
			return RapCpe5dhXB;
		}
		[CompilerGenerated]
		set
		{
			RapCpe5dhXB = value;
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return mVACplDcZUJ;
		}
	}

	public ObservableCollection<string> RebarParameterList
	{
		[CompilerGenerated]
		get
		{
			return aqVCpM6D9WI;
		}
	}

	public ObservableCollection<MongBangLocationColumn> MatrixColumns
	{
		[CompilerGenerated]
		get
		{
			return TucCp93gMrR;
		}
	}

	public MongBangPlanData PlanData
	{
		[CompilerGenerated]
		get
		{
			return fEoCpxQb7QX;
		}
		[CompilerGenerated]
		private set
		{
			fEoCpxQb7QX = value;
		}
	}

	public MongBangDetailSheet CurrentShopPage
	{
		[CompilerGenerated]
		get
		{
			return IAGCpmGpsO9;
		}
		[CompilerGenerated]
		private set
		{
			IAGCpmGpsO9 = value;
		}
	}

	public int ActiveWorkspaceTabIndex
	{
		get
		{
			return IAhCpjuUP1N;
		}
		set
		{
			int num = Math.Max(0, Math.Min(2, value));
			if (IAhCpjuUP1N == num)
			{
				return;
			}
			IAhCpjuUP1N = num;
			xrHCEcTLJ7U("ActiveWorkspaceTabIndex");
			xrHCEcTLJ7U("IsPlanWorkspaceActive");
			xrHCEcTLJ7U("IsDetailWorkspaceActive");
			xrHCEcTLJ7U("IsScheduleWorkspaceActive");
			if (IAhCpjuUP1N != 0)
			{
				if (IAhCpjuUP1N != 1)
				{
					if (IAhCpjuUP1N == 2)
					{
						PlanToolMode = MongBangPlanToolMode.Select;
						eKwCFjkPrJX(bool_27: false);
					}
				}
				else
				{
					PlanToolMode = MongBangPlanToolMode.Select;
					z6mCAYomB6f(bool_27: true);
				}
			}
			else
			{
				HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			}
		}
	}

	public bool IsPlanWorkspaceActive
	{
		get
		{
			return ActiveWorkspaceTabIndex == 0;
		}
		set
		{
			if (value)
			{
				ActiveWorkspaceTabIndex = 0;
				xrHCEcTLJ7U("IsScheduleWorkspaceActive");
			}
		}
	}

	public bool IsDetailWorkspaceActive
	{
		get
		{
			return ActiveWorkspaceTabIndex == 1;
		}
		set
		{
			if (value)
			{
				ActiveWorkspaceTabIndex = 1;
				xrHCEcTLJ7U("IsScheduleWorkspaceActive");
			}
		}
	}

	public bool IsScheduleWorkspaceActive
	{
		get
		{
			return ActiveWorkspaceTabIndex == 2;
		}
		set
		{
			if (value)
			{
				ActiveWorkspaceTabIndex = 2;
				xrHCEcTLJ7U("IsPlanWorkspaceActive");
				xrHCEcTLJ7U("IsDetailWorkspaceActive");
				xrHCEcTLJ7U("IsScheduleWorkspaceActive");
				eKwCFjkPrJX(bool_27: false);
			}
		}
	}

	public int DetailSubTabIndex
	{
		get
		{
			return EkeCpNjcuXe;
		}
		set
		{
			if (EkeCpNjcuXe != value)
			{
				EkeCpNjcuXe = value;
				xrHCEcTLJ7U("DetailSubTabIndex");
			}
		}
	}

	public int SelectedTabIndex
	{
		get
		{
			return LHVCpc3FL0M;
		}
		set
		{
			if (LHVCpc3FL0M != value)
			{
				LHVCpc3FL0M = value;
				xrHCEcTLJ7U("SelectedTabIndex");
			}
		}
	}

	public MongBangLevelItem SelectedLevel
	{
		get
		{
			return jcvCpTcFsPM;
		}
		set
		{
			if (jcvCpTcFsPM != value)
			{
				jcvCpTcFsPM = value;
				xrHCEcTLJ7U("SelectedLevel");
				if (!g1lCd2n1Txw && gWeCdGkNHSf != null && tI8Cdhi8rgT != null)
				{
					F0iCAHPhJZV();
				}
			}
		}
	}

	public MongBangStripModel SelectedStrip
	{
		get
		{
			return KIdCp3vJt21;
		}
		set
		{
			if (KIdCp3vJt21 == value)
			{
				return;
			}
			KIdCp3vJt21 = value;
			xrHCEcTLJ7U("SelectedStrip");
			xrHCEcTLJ7U("HasSelectedStrip");
			xrHCEcTLJ7U("CanSplitStrip");
			xrHCEcTLJ7U("CheckedCountText");
			if (value != null)
			{
				if (MultiSelectedStrips.Count <= 1)
				{
					MultiSelectedStrips.Clear();
					MultiSelectedStrips.Add(value);
					vZsCAGJc2pJ();
				}
				Model = value;
			}
			else
			{
				MultiSelectedStrips.Clear();
				vZsCAGJc2pJ();
				Model = new MongBangStripModel();
			}
			HMsCdW1peg0?.Invoke(PlanData, KIdCp3vJt21, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1 && KIdCp3vJt21 != null)
			{
				z6mCAYomB6f(bool_27: true);
			}
		}
	}

	public MongBangPlanToolMode PlanToolMode
	{
		get
		{
			return txDCpZ51usb;
		}
		set
		{
			if (txDCpZ51usb != value)
			{
				txDCpZ51usb = value;
				xrHCEcTLJ7U("PlanToolMode");
				xrHCEcTLJ7U("IsPickLengthModeActive");
				xrHCEcTLJ7U("IsDrawStripModeActive");
				xrHCEcTLJ7U("IsExtendTrimModeActive");
				xrHCEcTLJ7U("IsRemoveSupportModeActive");
			}
		}
	}

	public bool IsPickLengthModeActive
	{
		get
		{
			return PlanToolMode == MongBangPlanToolMode.PickStripLength;
		}
		set
		{
			if (value)
			{
				if (SelectedStrip != null)
				{
					PlanToolMode = MongBangPlanToolMode.PickStripLength;
					return;
				}
				StatusText = "Hãy chọn 1 tuyến móng băng trước khi Pick chiều dài.";
				xrHCEcTLJ7U("IsPickLengthModeActive");
			}
			else if (PlanToolMode == MongBangPlanToolMode.PickStripLength)
			{
				PlanToolMode = MongBangPlanToolMode.Select;
			}
		}
	}

	public bool IsDrawStripModeActive
	{
		get
		{
			return PlanToolMode == MongBangPlanToolMode.DrawNewStrip;
		}
		set
		{
			if (value)
			{
				PlanToolMode = MongBangPlanToolMode.DrawNewStrip;
			}
			else if (PlanToolMode == MongBangPlanToolMode.DrawNewStrip)
			{
				PlanToolMode = MongBangPlanToolMode.Select;
			}
		}
	}

	public bool IsExtendTrimModeActive
	{
		get
		{
			return PlanToolMode == MongBangPlanToolMode.ExtendTrim;
		}
		set
		{
			if (!value)
			{
				if (PlanToolMode == MongBangPlanToolMode.ExtendTrim)
				{
					PlanToolMode = MongBangPlanToolMode.Select;
				}
			}
			else
			{
				PlanToolMode = MongBangPlanToolMode.ExtendTrim;
			}
		}
	}

	public bool IsRemoveSupportModeActive
	{
		get
		{
			return PlanToolMode == MongBangPlanToolMode.RemoveSupport;
		}
		set
		{
			if (!value)
			{
				if (PlanToolMode == MongBangPlanToolMode.RemoveSupport)
				{
					PlanToolMode = MongBangPlanToolMode.Select;
				}
			}
			else
			{
				PlanToolMode = MongBangPlanToolMode.RemoveSupport;
			}
		}
	}

	public bool IsOsnapEnabled
	{
		get
		{
			return FjuCpPDx0AU;
		}
		set
		{
			if (FjuCpPDx0AU != value)
			{
				FjuCpPDx0AU = value;
				xrHCEcTLJ7U("IsOsnapEnabled");
			}
		}
	}

	public MongBangOsnapModes PlanOsnapModes
	{
		get
		{
			return yq8CpRRIt3j;
		}
		set
		{
			if (yq8CpRRIt3j != value)
			{
				yq8CpRRIt3j = value;
				xrHCEcTLJ7U("PlanOsnapModes");
				xrHCEcTLJ7U("OsnapEnd");
				xrHCEcTLJ7U("OsnapMid");
				xrHCEcTLJ7U("OsnapCen");
				xrHCEcTLJ7U("OsnapInt");
				xrHCEcTLJ7U("OsnapPer");
				xrHCEcTLJ7U("OsnapNea");
			}
		}
	}

	public bool OsnapEnd
	{
		get
		{
			return (yq8CpRRIt3j & MongBangOsnapModes.Endpoint) != 0;
		}
		set
		{
			EYtCAVqriYB(MongBangOsnapModes.Endpoint, value);
		}
	}

	public bool OsnapMid
	{
		get
		{
			return (yq8CpRRIt3j & MongBangOsnapModes.Midpoint) != 0;
		}
		set
		{
			EYtCAVqriYB(MongBangOsnapModes.Midpoint, value);
		}
	}

	public bool OsnapCen
	{
		get
		{
			return (yq8CpRRIt3j & MongBangOsnapModes.Center) != 0;
		}
		set
		{
			EYtCAVqriYB(MongBangOsnapModes.Center, value);
		}
	}

	public bool OsnapInt
	{
		get
		{
			return (yq8CpRRIt3j & MongBangOsnapModes.Intersection) != 0;
		}
		set
		{
			EYtCAVqriYB(MongBangOsnapModes.Intersection, value);
		}
	}

	public bool OsnapPer
	{
		get
		{
			return (yq8CpRRIt3j & MongBangOsnapModes.Perpendicular) != 0;
		}
		set
		{
			EYtCAVqriYB(MongBangOsnapModes.Perpendicular, value);
		}
	}

	public bool OsnapNea
	{
		get
		{
			return (yq8CpRRIt3j & MongBangOsnapModes.Nearest) != 0;
		}
		set
		{
			EYtCAVqriYB(MongBangOsnapModes.Nearest, value);
		}
	}

	public bool IsOrthoEnabled
	{
		get
		{
			return hUiCpJLBUgH;
		}
		set
		{
			if (hUiCpJLBUgH != value)
			{
				hUiCpJLBUgH = value;
				xrHCEcTLJ7U("IsOrthoEnabled");
			}
		}
	}

	public string PlanCanvasHintText
	{
		get
		{
			return j0tCpDid1J9;
		}
		set
		{
			string text = value ?? string.Empty;
			if (j0tCpDid1J9 != text)
			{
				j0tCpDid1J9 = text;
				xrHCEcTLJ7U("PlanCanvasHintText");
			}
		}
	}

	public bool ShowExplodedBars
	{
		get
		{
			return Model?.ShowExplodedBars ?? false;
		}
		set
		{
			if (Model != null && Model.ShowExplodedBars != value)
			{
				Model.ShowExplodedBars = value;
				xrHCEcTLJ7U("ShowExplodedBars");
				if (ActiveWorkspaceTabIndex == 1)
				{
					z6mCAYomB6f(bool_27: true);
				}
			}
		}
	}

	public bool ShowLinkArrows
	{
		get
		{
			return Model?.ShowLinkArrows ?? true;
		}
		set
		{
			if (Model != null && Model.ShowLinkArrows != value)
			{
				Model.ShowLinkArrows = value;
				xrHCEcTLJ7U("ShowLinkArrows");
				if (ActiveWorkspaceTabIndex == 1 && CurrentShopPage != null)
				{
					JmTCd8Nsthv?.Invoke(CurrentShopPage, arg2: false);
				}
			}
		}
	}

	public string TakeoffSummaryText
	{
		get
		{
			return U6UCpbu6k3J;
		}
		set
		{
			if (U6UCpbu6k3J != value)
			{
				U6UCpbu6k3J = value;
				xrHCEcTLJ7U("TakeoffSummaryText");
			}
		}
	}

	public bool ShowDetailedExtraTables
	{
		get
		{
			return xiCCpvZRZX3;
		}
		set
		{
			if (xiCCpvZRZX3 != value)
			{
				xiCCpvZRZX3 = value;
				xrHCEcTLJ7U("ShowDetailedExtraTables");
			}
		}
	}

	public bool ShowCustomCutRow
	{
		get
		{
			return EHPCpBIJvrR;
		}
		set
		{
			if (EHPCpBIJvrR != value)
			{
				EHPCpBIJvrR = value;
				xrHCEcTLJ7U("ShowCustomCutRow");
			}
		}
	}

	public string TopContL1Text
	{
		get
		{
			return j3WCpGq3h96;
		}
		set
		{
			string text = value ?? string.Empty;
			if (j3WCpGq3h96 != text)
			{
				j3WCpGq3h96 = text;
				xrHCEcTLJ7U("TopContL1Text");
				if (!NcWCdyfZotG)
				{
					yD1CFOvOA7D(Model?.MainTop, text, bool_27: false, "TopContL1Invalid");
				}
			}
		}
	}

	public string TopContL2Text
	{
		get
		{
			return IiMCphdL4TK;
		}
		set
		{
			string text = value ?? string.Empty;
			if (IiMCphdL4TK != text)
			{
				IiMCphdL4TK = text;
				xrHCEcTLJ7U("TopContL2Text");
				if (!NcWCdyfZotG)
				{
					yD1CFOvOA7D(Model?.MainTopLayer2, text, bool_27: true, "TopContL2Invalid");
				}
			}
		}
	}

	public string BotContL1Text
	{
		get
		{
			return JGBCpwaNoag;
		}
		set
		{
			string text = value ?? string.Empty;
			if (JGBCpwaNoag != text)
			{
				JGBCpwaNoag = text;
				xrHCEcTLJ7U("BotContL1Text");
				if (!NcWCdyfZotG)
				{
					yD1CFOvOA7D(Model?.MainBottom, text, bool_27: false, "BotContL1Invalid");
				}
			}
		}
	}

	public string BotContL2Text
	{
		get
		{
			return T5LCpQiQKnr;
		}
		set
		{
			string text = value ?? string.Empty;
			if (T5LCpQiQKnr != text)
			{
				T5LCpQiQKnr = text;
				xrHCEcTLJ7U("BotContL2Text");
				if (!NcWCdyfZotG)
				{
					yD1CFOvOA7D(Model?.MainBottomLayer2, text, bool_27: true, "BotContL2Invalid");
				}
			}
		}
	}

	public bool TopContL1Invalid
	{
		get
		{
			return zEeCp6tg2gq;
		}
		set
		{
			if (zEeCp6tg2gq != value)
			{
				zEeCp6tg2gq = value;
				xrHCEcTLJ7U("TopContL1Invalid");
			}
		}
	}

	public bool TopContL2Invalid
	{
		get
		{
			return J5ZCprx4IDD;
		}
		set
		{
			if (J5ZCprx4IDD != value)
			{
				J5ZCprx4IDD = value;
				xrHCEcTLJ7U("TopContL2Invalid");
			}
		}
	}

	public bool BotContL1Invalid
	{
		get
		{
			return VqkCpXLF07Y;
		}
		set
		{
			if (VqkCpXLF07Y != value)
			{
				VqkCpXLF07Y = value;
				xrHCEcTLJ7U("BotContL1Invalid");
			}
		}
	}

	public bool BotContL2Invalid
	{
		get
		{
			return yhmCp041p0x;
		}
		set
		{
			if (yhmCp041p0x != value)
			{
				yhmCp041p0x = value;
				xrHCEcTLJ7U("BotContL2Invalid");
			}
		}
	}

	public string PresetTopSpanText
	{
		get
		{
			return GYyCp2ulwMR;
		}
		set
		{
			string text = value ?? string.Empty;
			if (GYyCp2ulwMR != text)
			{
				GYyCp2ulwMR = text;
				PresetTopSpanInvalid = false;
				xrHCEcTLJ7U("PresetTopSpanText");
			}
		}
	}

	public string PresetBotSupportText
	{
		get
		{
			return uPACpffpMSl;
		}
		set
		{
			string text = value ?? string.Empty;
			if (uPACpffpMSl != text)
			{
				uPACpffpMSl = text;
				PresetBotSupportInvalid = false;
				xrHCEcTLJ7U("PresetBotSupportText");
			}
		}
	}

	public bool PresetTopSpanInvalid
	{
		get
		{
			return ArqCpIdcp2R;
		}
		set
		{
			if (ArqCpIdcp2R != value)
			{
				ArqCpIdcp2R = value;
				xrHCEcTLJ7U("PresetTopSpanInvalid");
			}
		}
	}

	public bool PresetBotSupportInvalid
	{
		get
		{
			return wnwCpykHhKW;
		}
		set
		{
			if (wnwCpykHhKW != value)
			{
				wnwCpykHhKW = value;
				xrHCEcTLJ7U("PresetBotSupportInvalid");
			}
		}
	}

	public bool RowCheckTopSpan
	{
		get
		{
			if (Model != null && Model.IsMainTopExtraEnabled)
			{
				return MatrixColumns.Any((MongBangLocationColumn c) => c.IsSpan && c.HasTopExtra);
			}
			return false;
		}
		set
		{
			if (Model == null)
			{
				return;
			}
			if (!value)
			{
				pxxCdIuNShJ = true;
				try
				{
					Model.MainTopExtraList.Clear();
					Model.IsMainTopExtraEnabled = false;
				}
				finally
				{
					pxxCdIuNShJ = false;
				}
				eNHCFKTd76C();
				mBFCYZ94g1C();
				if (ActiveWorkspaceTabIndex == 1)
				{
					z6mCAYomB6f(bool_27: false);
				}
			}
			else
			{
				Yn4CF461CSC();
			}
			xrHCEcTLJ7U("RowCheckTopSpan");
		}
	}

	public bool RowCheckBotSupport
	{
		get
		{
			if (Model == null || !Model.IsMainBottomExtraEnabled)
			{
				return false;
			}
			return MatrixColumns.Any((MongBangLocationColumn c) => c.IsSupport && c.HasBotExtra);
		}
		set
		{
			if (Model == null)
			{
				return;
			}
			if (value)
			{
				sc1CFomuDks();
			}
			else
			{
				pxxCdIuNShJ = true;
				try
				{
					Model.MainBottomExtraList.Clear();
					Model.IsMainBottomExtraEnabled = false;
				}
				finally
				{
					pxxCdIuNShJ = false;
				}
				eNHCFKTd76C();
				mBFCYZ94g1C();
				if (ActiveWorkspaceTabIndex == 1)
				{
					z6mCAYomB6f(bool_27: false);
				}
			}
			xrHCEcTLJ7U("RowCheckBotSupport");
		}
	}

	public string SearchText
	{
		get
		{
			return ciZCpSayKZl;
		}
		set
		{
			if (ciZCpSayKZl != value)
			{
				ciZCpSayKZl = value ?? string.Empty;
				xrHCEcTLJ7U("SearchText");
				ICollectionView filteredStrips = FilteredStrips;
				if (filteredStrips != null)
				{
					filteredStrips.Refresh();
				}
			}
		}
	}

	public bool AutoMergeCollinear
	{
		get
		{
			return Q2ICpWRwlW6;
		}
		set
		{
			if (Q2ICpWRwlW6 != value)
			{
				Q2ICpWRwlW6 = value;
				xrHCEcTLJ7U("AutoMergeCollinear");
			}
		}
	}

	public bool ActiveViewOnly
	{
		get
		{
			return gMICp8kHr9n;
		}
		set
		{
			if (gMICp8kHr9n != value)
			{
				gMICp8kHr9n = value;
				xrHCEcTLJ7U("ActiveViewOnly");
			}
		}
	}

	public bool ApplyToAllStrips
	{
		get
		{
			return HS4CpuRplCF;
		}
		set
		{
			if (HS4CpuRplCF == value)
			{
				return;
			}
			HS4CpuRplCF = value;
			xrHCEcTLJ7U("ApplyToAllStrips");
			if (!CROCp5ipgea && Strips != null)
			{
				CROCp5ipgea = true;
				try
				{
					foreach (MongBangStripModel strip in Strips)
					{
						if (strip != null)
						{
							strip.IsChecked = value;
						}
					}
				}
				finally
				{
					CROCp5ipgea = false;
				}
			}
			G0iCAbAeHpU();
		}
	}

	public bool IncludeCombinedScheduleInCad
	{
		get
		{
			return ABTCp1wZv3k;
		}
		set
		{
			if (ABTCp1wZv3k != value)
			{
				ABTCp1wZv3k = value;
				xrHCEcTLJ7U("IncludeCombinedScheduleInCad");
			}
		}
	}

	public string AllStripsTakeoffSummaryText
	{
		get
		{
			return jeuCp7rUrN3;
		}
		set
		{
			if (jeuCp7rUrN3 != value)
			{
				jeuCp7rUrN3 = value;
				xrHCEcTLJ7U("AllStripsTakeoffSummaryText");
			}
		}
	}

	public bool IsPickStirrupMode
	{
		get
		{
			return Ha1CpO8jULv;
		}
		set
		{
			if (Ha1CpO8jULv != value)
			{
				Ha1CpO8jULv = value;
				if (Ha1CpO8jULv && Model != null && !Model.HasSingleLegStirrup)
				{
					Model.HasSingleLegStirrup = true;
				}
				xrHCEcTLJ7U("IsPickStirrupMode");
			}
		}
	}

	public bool IsPickTitleBlockRegionMode
	{
		get
		{
			return vP3CpqhHg7t;
		}
		set
		{
			if (vP3CpqhHg7t == value)
			{
				return;
			}
			vP3CpqhHg7t = value;
			if (vP3CpqhHg7t)
			{
				IsPickStirrupMode = false;
				if (Model != null && !Model.ShowTitleBlock)
				{
					Model.ShowTitleBlock = true;
				}
				if (ActiveWorkspaceTabIndex == 1)
				{
					z6mCAYomB6f(bool_27: true);
				}
				else
				{
					ActiveWorkspaceTabIndex = 1;
				}
				StatusText = "PICK VÙNG BỐ TRÍ: Click 2 góc chéo trên Khung tên (OSNAP tự bắt góc/cạnh | ESC để hủy).";
			}
			xrHCEcTLJ7U("IsPickTitleBlockRegionMode");
			xrHCEcTLJ7U("PickRegionButtonText");
		}
	}

	public bool HasCustomPickedTitleBlockRegion
	{
		get
		{
			if (SelectedTitleBlock == null)
			{
				return false;
			}
			return SelectedTitleBlock.HasCustomPickedRegion;
		}
	}

	public string PickRegionButtonText
	{
		get
		{
			if (!IsPickTitleBlockRegionMode)
			{
				return "Pick vùng";
			}
			return "Đang Pick";
		}
	}

	public TitleBlockOption SelectedTitleBlock
	{
		get
		{
			return HlkCpg5g58W;
		}
		set
		{
			if (HlkCpg5g58W != value)
			{
				HlkCpg5g58W = value;
				xrHCEcTLJ7U("SelectedTitleBlock");
				xrHCEcTLJ7U("HasCustomPickedTitleBlockRegion");
				if (!qRwCd6JpgJ5 && ActiveWorkspaceTabIndex == 1)
				{
					z6mCAYomB6f(bool_27: true);
				}
			}
		}
	}

	public MongBangViewTemplateOption SelectedDraftingViewTemplate
	{
		get
		{
			return nkcCpaZKZrh;
		}
		set
		{
			if (nkcCpaZKZrh != value)
			{
				nkcCpaZKZrh = value;
				xrHCEcTLJ7U("SelectedDraftingViewTemplate");
			}
		}
	}

	public string SelectedScale
	{
		get
		{
			return VkcCpKcrKix;
		}
		set
		{
			if (!(VkcCpKcrKix != value) || string.IsNullOrEmpty(value))
			{
				return;
			}
			VkcCpKcrKix = value;
			xrHCEcTLJ7U("SelectedScale");
			if (!wr0CdX9AnWM && Model != null)
			{
				Model.McdScale = KEDCFr3r8PX(value);
				if (!qRwCd6JpgJ5 && ActiveWorkspaceTabIndex == 1)
				{
					z6mCAYomB6f(bool_27: true);
				}
			}
		}
	}

	public string SelectedMcnScale
	{
		get
		{
			return b85CpErQSGH;
		}
		set
		{
			if (!(b85CpErQSGH != value) || string.IsNullOrEmpty(value))
			{
				return;
			}
			b85CpErQSGH = value;
			xrHCEcTLJ7U("SelectedMcnScale");
			if (!wr0CdX9AnWM && Model != null)
			{
				double num = KEDCFr3r8PX(value);
				Model.McnScale = ((num <= 1.0) ? 0.0 : num);
				if (!qRwCd6JpgJ5 && ActiveWorkspaceTabIndex == 1)
				{
					z6mCAYomB6f(bool_27: false);
				}
			}
		}
	}

	public string SummaryKpiText
	{
		get
		{
			return JTXCp461j95;
		}
		set
		{
			if (JTXCp461j95 != value)
			{
				JTXCp461j95 = value;
				xrHCEcTLJ7U("SummaryKpiText");
			}
		}
	}

	public string StatusText
	{
		get
		{
			return lNsCpoqdVqU;
		}
		set
		{
			if (lNsCpoqdVqU != value)
			{
				lNsCpoqdVqU = value;
				xrHCEcTLJ7U("StatusText");
			}
		}
	}

	public string WindowTitle
	{
		get
		{
			MongBangStripModel model = Model;
			object obj;
			if (model != null)
			{
				obj = model.StripMark;
				if (obj != null)
				{
					goto IL_0038;
				}
			}
			else
			{
				obj = null;
			}
			MongBangStripModel model2 = Model;
			if (model2 == null)
			{
				obj = null;
			}
			else
			{
				obj = model2.ElementName;
				if (obj != null)
				{
					goto IL_0038;
				}
			}
			obj = "MB1";
			goto IL_0038;
			IL_0038:
			return "HT Structural - Bố trí thép & Bản vẽ Móng Băng - [" + (string?)obj + "]";
		}
	}

	public string GeneralSettingsSummary
	{
		get
		{
			if (Model != null)
			{
				return $"L={Model.Length:N0}mm | BV={Model.Cover}mm";
			}
			return "Hình học & Lớp bảo vệ";
		}
	}

	public bool HasSelectedStrip => SelectedStrip != null;

	public bool CanMergeStrips => MultiSelectedStrips.Count >= 2;

	public bool CanSplitStrip
	{
		get
		{
			if (SelectedStrip?.HostElementIds == null)
			{
				return false;
			}
			return SelectedStrip.HostElementIds.Count > 1;
		}
	}

	public int CheckedStripsCount => Enumerable.Count(Strips, (MongBangStripModel s) => s?.IsChecked ?? false);

	public int TotalFoundationCount => Strips.Sum((MongBangStripModel s) => (s != null) ? Math.Max(1, s.StripCount) : 0);

	public string SidebarHeaderCountText => $"{Strips.Count} loại ({TotalFoundationCount} móng)";

	public string CheckedCountText
	{
		get
		{
			object obj;
			if (CheckedStripsCount <= 0)
			{
				MongBangStripModel selectedStrip = SelectedStrip;
				if (selectedStrip != null)
				{
					obj = selectedStrip.StripMark;
					if (obj != null)
					{
						goto IL_0027;
					}
				}
				else
				{
					obj = null;
				}
				obj = "-";
				goto IL_0027;
			}
			return $"Đã tích: {CheckedStripsCount}/{Strips.Count} tuyến";
			IL_0027:
			return "Chưa tích (đang xem: " + (string?)obj + ")";
		}
	}

	public string BatchDeployViewButtonText
	{
		get
		{
			if (CheckedStripsCount <= 0)
			{
				return "Cập nhật View";
			}
			return $"View ({CheckedStripsCount})";
		}
	}

	public string BatchDeploySheetButtonText
	{
		get
		{
			if (CheckedStripsCount > 0)
			{
				return $"Sheet ({CheckedStripsCount})";
			}
			return "Cập nhật Sheet";
		}
	}

	public string MultiSelectedCountText
	{
		get
		{
			if (CheckedStripsCount > 0)
			{
				return $"Đang tích chọn {CheckedStripsCount}/{Strips.Count} tuyến để triển khai / cập nhật";
			}
			if (MultiSelectedStrips.Count > 1)
			{
				return $"Đang chọn {MultiSelectedStrips.Count} tuyến (Ctrl+Click)";
			}
			return string.Empty;
		}
	}

	public string MainAndClosedStirrupHook
	{
		get
		{
			MongBangStripModel model = Model;
			object obj;
			if (model != null)
			{
				obj = model.MainStirrupHook;
				if (obj != null)
				{
					goto IL_001d;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_001d;
			IL_001d:
			return (string)obj;
		}
		set
		{
			if (Model != null && Model.MainStirrupHook != value)
			{
				Model.MainStirrupHook = value;
				if (Model.UseClosedStirrup)
				{
					Model.SingleStirrupHook = value;
				}
				xrHCEcTLJ7U("MainAndClosedStirrupHook");
				mBFCYZ94g1C();
			}
		}
	}

	public string GeneralCHook
	{
		get
		{
			MongBangStripModel model = Model;
			object obj;
			if (model != null)
			{
				obj = model.SideTieHook;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
		set
		{
			if (Model != null && Model.SideTieHook != value)
			{
				Model.SideTieHook = value;
				if (!Model.UseClosedStirrup)
				{
					Model.SingleStirrupHook = value;
				}
				xrHCEcTLJ7U("GeneralCHook");
				mBFCYZ94g1C();
			}
		}
	}

	public bool IsClosedStirrupType
	{
		get
		{
			return Model?.UseClosedStirrup ?? false;
		}
		set
		{
			if (Model != null && Model.UseClosedStirrup != value)
			{
				Model.UseClosedStirrup = value;
				xrHCEcTLJ7U("IsClosedStirrupType");
				xrHCEcTLJ7U("IsOpenCStirrupType");
				xrHCEcTLJ7U("AvailableSingleStirrupHookTypes");
				tjcCYHRSrGl();
				mBFCYZ94g1C();
			}
		}
	}

	public bool IsOpenCStirrupType
	{
		get
		{
			return !(Model?.UseClosedStirrup ?? false);
		}
		set
		{
			if (Model != null && Model.UseClosedStirrup == value)
			{
				Model.UseClosedStirrup = !value;
				xrHCEcTLJ7U("IsOpenCStirrupType");
				xrHCEcTLJ7U("IsClosedStirrupType");
				xrHCEcTLJ7U("AvailableSingleStirrupHookTypes");
				tjcCYHRSrGl();
				mBFCYZ94g1C();
			}
		}
	}

	public string CurrentMode
	{
		get
		{
			return nu4CpkcNyio;
		}
		set
		{
			if (nu4CpkcNyio != value)
			{
				nu4CpkcNyio = value;
				xrHCEcTLJ7U("CurrentMode");
				xrHCEcTLJ7U("IsSpreadingRebarSelected");
				xrHCEcTLJ7U("IsMainRebarSelected");
				xrHCEcTLJ7U("IsMainTopExtraSelected");
				xrHCEcTLJ7U("IsMainBottomExtraSelected");
				xrHCEcTLJ7U("IsStirrupSelected");
				xrHCEcTLJ7U("IsSideRebarSelected");
				xrHCEcTLJ7U("IsSingleLegStirrupSelected");
				xrHCEcTLJ7U("IsGeneralSettingsSelected");
			}
		}
	}

	public bool IsSpreadingRebarSelected => nu4CpkcNyio == "SpreadingRebar";

	public bool IsMainRebarSelected => nu4CpkcNyio == "MainRebar";

	public bool IsMainTopExtraSelected => nu4CpkcNyio == "MainTopExtra";

	public bool IsMainBottomExtraSelected => nu4CpkcNyio == "MainBottomExtra";

	public bool IsStirrupSelected => nu4CpkcNyio == "Stirrup";

	public bool IsSideRebarSelected => nu4CpkcNyio == "SideRebar";

	public bool IsSingleLegStirrupSelected => nu4CpkcNyio == "SingleLegStirrup";

	public bool IsGeneralSettingsSelected => nu4CpkcNyio == "GeneralSettings";

	public MongBangChecklistItem SelectedRebarItem
	{
		get
		{
			return JoWCpABW97m;
		}
		set
		{
			if (JoWCpABW97m != value)
			{
				JoWCpABW97m = value;
				xrHCEcTLJ7U("SelectedRebarItem");
				if (value != null && !string.IsNullOrEmpty(value.Key))
				{
					CurrentMode = value.Key;
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return TTCCpFG7nql;
		}
		set
		{
			if (!(TTCCpFG7nql != value))
			{
				return;
			}
			TTCCpFG7nql = value;
			xrHCEcTLJ7U("SelectedConfigName");
			if (!EhOCd09DgKy && !string.IsNullOrEmpty(value))
			{
				FwOCYcWtuwd(value);
				if (ActiveWorkspaceTabIndex == 1)
				{
					z6mCAYomB6f(bool_27: false);
				}
			}
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return CCXCpY4IpGd;
		}
		set
		{
			CCXCpY4IpGd = value;
			xrHCEcTLJ7U("ConfigFolderPath");
			fskCYM73fk4();
			MongBangConfigStorage.MongBangGlobalSettings mongBangGlobalSettings = MongBangConfigStorage.aG3inIb5ZM9();
			mongBangGlobalSettings.ConfigFolderPath = value;
			MongBangConfigStorage.IqNinfv1vvs(mongBangGlobalSettings);
		}
	}

	public string ConfigStatusMessage
	{
		get
		{
			return rqTCpdug2QL;
		}
		set
		{
			rqTCpdug2QL = value;
			xrHCEcTLJ7U("ConfigStatusMessage");
		}
	}

	public MongBangSupport SelectedSupportItem
	{
		get
		{
			return YZtCppqqqRU;
		}
		set
		{
			if (YZtCppqqqRU != value)
			{
				YZtCppqqqRU = value;
				xrHCEcTLJ7U("SelectedSupportItem");
			}
		}
	}

	public bool ShouldPickColumns
	{
		[CompilerGenerated]
		get
		{
			return peFCptyrshh;
		}
		[CompilerGenerated]
		set
		{
			peFCptyrshh = value;
		}
	}

	public bool ShouldPickAxis
	{
		[CompilerGenerated]
		get
		{
			return eBaCpz3i2Rh;
		}
		[CompilerGenerated]
		set
		{
			eBaCpz3i2Rh = value;
		}
	}

	public ICommand ScanPlanCommand
	{
		[CompilerGenerated]
		get
		{
			return W1TCtVefV3S;
		}
	}

	public ICommand ScanSelectedPlanCommand
	{
		[CompilerGenerated]
		get
		{
			return wjDCtnqLf6R;
		}
	}

	public ICommand AppendSelectedPlanCommand
	{
		[CompilerGenerated]
		get
		{
			return vZjCtsw3xys;
		}
	}

	public ICommand DeleteSelectedStripCommand
	{
		[CompilerGenerated]
		get
		{
			return PCnCtHrSub4;
		}
	}

	public ICommand ClearAllPlanCommand
	{
		[CompilerGenerated]
		get
		{
			return wBSCtUNvsta;
		}
	}

	public ICommand TogglePickLengthCommand
	{
		[CompilerGenerated]
		get
		{
			return cbmCtLCdy9a;
		}
	}

	public ICommand ToggleDrawStripCommand
	{
		[CompilerGenerated]
		get
		{
			return NSXCtC561xZ;
		}
	}

	public ICommand CancelPlanToolCommand
	{
		[CompilerGenerated]
		get
		{
			return kxcCtiCLNPo;
		}
	}

	public ICommand RemoveSupportItemCommand
	{
		[CompilerGenerated]
		get
		{
			return xjMCtesNdmT;
		}
	}

	public ICommand RemoveSelectedSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return VRqCtlSLVAK;
		}
	}

	public ICommand FilterOffCenterSupportsCommand
	{
		[CompilerGenerated]
		get
		{
			return BmGCtMnSN2P;
		}
	}

	public ICommand RestoreAutoSupportsCommand
	{
		[CompilerGenerated]
		get
		{
			return YYDCt9mKcPw;
		}
	}

	public ICommand ApplyTopSpanPresetCommand
	{
		[CompilerGenerated]
		get
		{
			return AvDCtx53QXr;
		}
	}

	public ICommand ApplyBotSupportPresetCommand
	{
		[CompilerGenerated]
		get
		{
			return FduCtmHcBJN;
		}
	}

	public ICommand FitPlanCommand
	{
		[CompilerGenerated]
		get
		{
			return pLUCtjVHXdj;
		}
	}

	public ICommand FitShopCommand
	{
		[CompilerGenerated]
		get
		{
			return XgZCtNNPy5b;
		}
	}

	public ICommand OpenDetailWorkspaceCommand
	{
		[CompilerGenerated]
		get
		{
			return KniCtcXDhGe;
		}
	}

	public ICommand SwitchWorkspaceTabCommand
	{
		[CompilerGenerated]
		get
		{
			return pC4CtTq7vtp;
		}
	}

	public ICommand AddFromRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return QEjCt3tDoio;
		}
	}

	public ICommand MergeStripsCommand
	{
		[CompilerGenerated]
		get
		{
			return inRCtZgV7aw;
		}
	}

	public ICommand SplitStripCommand
	{
		[CompilerGenerated]
		get
		{
			return rPVCtPaJgGw;
		}
	}

	public ICommand FlipStripCommand
	{
		[CompilerGenerated]
		get
		{
			return X4tCtRqU2sZ;
		}
	}

	public ICommand PickColumnsCommand
	{
		[CompilerGenerated]
		get
		{
			return IRICtJeYs9J;
		}
	}

	public ICommand SelectColumnsCommand
	{
		[CompilerGenerated]
		get
		{
			return hiXCtDY0uBU;
		}
	}

	public ICommand PickAxisCommand
	{
		[CompilerGenerated]
		get
		{
			return tumCtbYNilC;
		}
	}

	public ICommand RebuildSpansCommand
	{
		[CompilerGenerated]
		get
		{
			return N2ECtv3kZ5Y;
		}
	}

	public ICommand HighlightInRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return NwmCtB7poe3;
		}
	}

	public ICommand CopyConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return uFZCtGsNR0M;
		}
	}

	public ICommand PasteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return UkNCth7ubwJ;
		}
	}

	public ICommand GroupIdenticalStripsCommand
	{
		[CompilerGenerated]
		get
		{
			return l2HCtwrirKb;
		}
	}

	public ICommand ApplyConfigToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return KioCtQCP0MR;
		}
	}

	public ICommand CheckAllStripsCommand
	{
		[CompilerGenerated]
		get
		{
			return xX9Ct6w1JtR;
		}
	}

	public ICommand UncheckAllStripsCommand
	{
		[CompilerGenerated]
		get
		{
			return goqCtrQlnWh;
		}
	}

	public ICommand OpenScheduleWorkspaceCommand
	{
		[CompilerGenerated]
		get
		{
			return Of9CtXDSjWG;
		}
	}

	public ICommand ResetLayoutCommand
	{
		[CompilerGenerated]
		get
		{
			return vYUCt0eNkaf;
		}
	}

	public ICommand PickTitleBlockRegionCommand
	{
		[CompilerGenerated]
		get
		{
			return mmUCt23CoM2;
		}
	}

	public ICommand ResetTitleBlockRegionCommand
	{
		[CompilerGenerated]
		get
		{
			return Op5Ctfpjg3C;
		}
	}

	public ICommand RefreshDocAssetsCommand
	{
		[CompilerGenerated]
		get
		{
			return rYSCtIATUi4;
		}
	}

	public ICommand ExportBbsCsvCommand
	{
		[CompilerGenerated]
		get
		{
			return DnGCtyNFYHX;
		}
	}

	public ICommand ExportCadCommand
	{
		[CompilerGenerated]
		get
		{
			return oOjCtSwBnnU;
		}
	}

	public ICommand CreateRevitDraftingViewCommand
	{
		[CompilerGenerated]
		get
		{
			return BUoCtWGyaYM;
		}
	}

	public ICommand CreateRevitSheetCommand
	{
		[CompilerGenerated]
		get
		{
			return JBNCt8llvcv;
		}
	}

	public ICommand GenerateRebar3DCommand
	{
		[CompilerGenerated]
		get
		{
			return oxGCt5BANMQ;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return bxgCtuZT9D9;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return M8ICt1GIIp4;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return Nb3Ct7kUFHk;
		}
	}

	public ICommand SelectModeCommand
	{
		[CompilerGenerated]
		get
		{
			return KWGCtO4oNsy;
		}
	}

	public ICommand AddTopExtraCommand
	{
		[CompilerGenerated]
		get
		{
			return RxmCtqVShk1;
		}
	}

	public ICommand RemoveTopExtraCommand
	{
		[CompilerGenerated]
		get
		{
			return ootCtgpefFY;
		}
	}

	public ICommand AddBottomExtraCommand
	{
		[CompilerGenerated]
		get
		{
			return k6OCta79Ir8;
		}
	}

	public ICommand RemoveBottomExtraCommand
	{
		[CompilerGenerated]
		get
		{
			return vEhCtKNY6w8;
		}
	}

	public ICommand ResetTopExtraCommand
	{
		[CompilerGenerated]
		get
		{
			return bdtCtE6H7la;
		}
	}

	public ICommand ResetBottomExtraCommand
	{
		[CompilerGenerated]
		get
		{
			return dKBCt4O60ac;
		}
	}

	public ICommand RecalculateExtraOffsetsCommand
	{
		[CompilerGenerated]
		get
		{
			return Rk4CtoQ6gRw;
		}
	}

	public ICommand BrowseConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return sNFCtkldv0A;
		}
	}

	public ICommand SaveCurrentConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return b16CtAj9Fvn;
		}
	}

	public ICommand SaveAsConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return s1DCtFEOnoM;
		}
	}

	public ICommand DeleteCurrentConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return J43CtYK7bgE;
		}
	}

	public ICommand OpenConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return sGCCtdjC71t;
		}
	}

	public ICommand RefreshConfigsCommand
	{
		[CompilerGenerated]
		get
		{
			return V9HCtpBPMEW;
		}
	}

	public ICommand AddRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return v1jCttF8qC3;
		}
	}

	public ICommand RemoveRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return OOdCtzyIR4u;
		}
	}

	public ICommand CheckRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return kd9CzVFxSbe;
		}
	}

	public ICommand ClearSingleStirrupsCommand
	{
		[CompilerGenerated]
		get
		{
			return Qe2CznE48I7;
		}
	}

	public RebarScheduleViewModel MongBangScheduleManagerVM
	{
		get
		{
			if (kUxCzslDnT6 == null)
			{
				Y0YCF9BKEsc();
			}
			return kUxCzslDnT6;
		}
	}

	public event Action<MongBangPlanData, MongBangStripModel, IList<MongBangStripModel>, bool> PlanCanvasUpdated
	{
		[CompilerGenerated]
		add
		{
			Action<MongBangPlanData, MongBangStripModel, IList<MongBangStripModel>, bool> action = HMsCdW1peg0;
			Action<MongBangPlanData, MongBangStripModel, IList<MongBangStripModel>, bool> action2;
			do
			{
				action2 = action;
				Action<MongBangPlanData, MongBangStripModel, IList<MongBangStripModel>, bool> value2 = (Action<MongBangPlanData, MongBangStripModel, IList<MongBangStripModel>, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref HMsCdW1peg0, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<MongBangPlanData, MongBangStripModel, IList<MongBangStripModel>, bool> action = HMsCdW1peg0;
			Action<MongBangPlanData, MongBangStripModel, IList<MongBangStripModel>, bool> action2;
			do
			{
				action2 = action;
				Action<MongBangPlanData, MongBangStripModel, IList<MongBangStripModel>, bool> value2 = (Action<MongBangPlanData, MongBangStripModel, IList<MongBangStripModel>, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref HMsCdW1peg0, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<MongBangDetailSheet, bool> ShopPageUpdated
	{
		[CompilerGenerated]
		add
		{
			Action<MongBangDetailSheet, bool> action = JmTCd8Nsthv;
			Action<MongBangDetailSheet, bool> action2;
			do
			{
				action2 = action;
				Action<MongBangDetailSheet, bool> value2 = (Action<MongBangDetailSheet, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref JmTCd8Nsthv, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<MongBangDetailSheet, bool> action = JmTCd8Nsthv;
			Action<MongBangDetailSheet, bool> action2;
			do
			{
				action2 = action;
				Action<MongBangDetailSheet, bool> value2 = (Action<MongBangDetailSheet, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref JmTCd8Nsthv, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action FitPlanRequested
	{
		[CompilerGenerated]
		add
		{
			Action action = QptCd5jhbSm;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref QptCd5jhbSm, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = QptCd5jhbSm;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref QptCd5jhbSm, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action FitShopRequested
	{
		[CompilerGenerated]
		add
		{
			Action action = LgdCdu7Od8I;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref LgdCdu7Od8I, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = LgdCdu7Od8I;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref LgdCdu7Od8I, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action CloseRequested
	{
		[CompilerGenerated]
		add
		{
			Action action = XatCd1A8K7e;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref XatCd1A8K7e, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = XatCd1A8K7e;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref XatCd1A8K7e, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action ModelDataEdited
	{
		[CompilerGenerated]
		add
		{
			Action action = j3ACd7SyRdb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref j3ACd7SyRdb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = j3ACd7SyRdb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref j3ACd7SyRdb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action RequestClose
	{
		[CompilerGenerated]
		add
		{
			Action action = DUACdOJESoS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref DUACdOJESoS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = DUACdOJESoS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref DUACdOJESoS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action RequestHide
	{
		[CompilerGenerated]
		add
		{
			Action action = rFHCdqfG4f8;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref rFHCdqfG4f8, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = rFHCdqfG4f8;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref rFHCdqfG4f8, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action RequestShow
	{
		[CompilerGenerated]
		add
		{
			Action action = Qa0CdgKsmSt;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref Qa0CdgKsmSt, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = Qa0CdgKsmSt;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref Qa0CdgKsmSt, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action RequestHideWindow
	{
		[CompilerGenerated]
		add
		{
			Action action = q2RCdacQLhT;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref q2RCdacQLhT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = q2RCdacQLhT;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref q2RCdacQLhT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action RequestShowWindow
	{
		[CompilerGenerated]
		add
		{
			Action action = nkfCdKLUKpI;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref nkfCdKLUKpI, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = nkfCdKLUKpI;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref nkfCdKLUKpI, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private void EYtCAVqriYB(MongBangOsnapModes mongBangOsnapModes_1, bool bool_27)
	{
		PlanOsnapModes = ((!bool_27) ? (yq8CpRRIt3j & ~mongBangOsnapModes_1) : (yq8CpRRIt3j | mongBangOsnapModes_1));
	}

	public MongBangDetailViewModel(ExternalCommandData externalCommandData_1)
		: this(externalCommandData_1, null, null)
	{
	}

	public MongBangDetailViewModel(ExternalCommandData externalCommandData_1, MongBangExternalHandler mongBangExternalHandler_1, ExternalEvent externalEvent_1)
	{
		sG3Cdbtx3Z1 = externalCommandData_1;
		Oj2CdvGwyjX = externalCommandData_1?.Application;
		tnKCdBYsqED = Oj2CdvGwyjX?.ActiveUIDocument?.Document;
		gWeCdGkNHSf = mongBangExternalHandler_1;
		tI8Cdhi8rgT = externalEvent_1;
		XAMCpLmZs3G = CollectionViewSource.GetDefaultView(Strips);
		FilteredStrips.Filter = KMyCABE8a8q;
		q1FCdwV3o8y = new MongBangStripModel();
		Qn8CFPBdnvw(q1FCdwV3o8y);
		z24CFXXiavo();
		GioCFWavvDs();
		if (gWeCdGkNHSf != null)
		{
			gWeCdGkNHSf.PlanScanned = AlOCAcDObGQ;
			gWeCdGkNHSf.PlanElementsPicked = MEHCALxs7cr;
			gWeCdGkNHSf.FoundationPicked = EdeCASZm1UH;
			gWeCdGkNHSf.ColumnsPicked = GAKCAqZExg5;
			gWeCdGkNHSf.ManualAxisPicked = IytCAaRShCB;
			gWeCdGkNHSf.StatusUpdated = (string string_18) =>
			{
				if (!string.IsNullOrEmpty(string_18))
				{
					StatusText = string_18;
				}
			};
			gWeCdGkNHSf.Rebar3DCompleted = rtuCF3Zgtcv;
			gWeCdGkNHSf.RevitDraftingCompleted = SphCFMhT4B6;
			gWeCdGkNHSf.RevitScheduleCompleted = R3WCFc0v9II;
			gWeCdGkNHSf.DocAssetsRefreshed = KtBCFLI5suc;
		}
		Y0YCF9BKEsc();
		W1TCtVefV3S = new MongBangRelayCommand((object object_2) =>
		{
			F0iCAHPhJZV();
		});
		wjDCtnqLf6R = new MongBangRelayCommand((object object_2) =>
		{
			Rm9CAUhVlqK(bool_27: false);
		});
		vZjCtsw3xys = new MongBangRelayCommand((object object_2) =>
		{
			Rm9CAUhVlqK(bool_27: true);
		});
		PCnCtHrSub4 = new MongBangRelayCommand((object object_2) =>
		{
			EA0CACEGIOH();
		});
		wBSCtUNvsta = new MongBangRelayCommand((object object_2) =>
		{
			bf2CAioKTdn();
		});
		cbmCtLCdy9a = new MongBangRelayCommand((object object_2) =>
		{
			IsPickLengthModeActive = !IsPickLengthModeActive;
		});
		NSXCtC561xZ = new MongBangRelayCommand((object object_2) =>
		{
			IsDrawStripModeActive = !IsDrawStripModeActive;
		});
		kxcCtiCLNPo = new MongBangRelayCommand((object object_2) =>
		{
			PlanToolMode = MongBangPlanToolMode.Select;
		});
		xjMCtesNdmT = new MongBangRelayCommand((object object_2) =>
		{
			OSJCA019B4w(object_2 as MongBangSupport);
		});
		VRqCtlSLVAK = new MongBangRelayCommand((object object_2) =>
		{
			OSJCA019B4w(SelectedSupportItem);
		});
		BmGCtMnSN2P = new MongBangRelayCommand((object object_2) =>
		{
			hNxCA2DdYsg();
		});
		YYDCt9mKcPw = new MongBangRelayCommand((object object_2) =>
		{
			KpgCAfXwJUy();
		});
		AvDCtx53QXr = new MongBangRelayCommand((object object_2) =>
		{
			Yn4CF461CSC();
		});
		FduCtmHcBJN = new MongBangRelayCommand((object object_2) =>
		{
			sc1CFomuDks();
		});
		pLUCtjVHXdj = new MongBangRelayCommand((object object_2) =>
		{
			QptCd5jhbSm?.Invoke();
		});
		XgZCtNNPy5b = new MongBangRelayCommand((object object_2) =>
		{
			LgdCdu7Od8I?.Invoke();
		});
		KniCtcXDhGe = new MongBangRelayCommand((object object_2) =>
		{
			UKHCAI5BKth();
		});
		pC4CtTq7vtp = new MongBangRelayCommand((object object_2) =>
		{
			if (int.TryParse(object_2?.ToString(), out var result))
			{
				ActiveWorkspaceTabIndex = result;
				xrHCEcTLJ7U("IsScheduleWorkspaceActive");
				if (ActiveWorkspaceTabIndex == 2)
				{
					eKwCFjkPrJX(bool_27: false);
				}
			}
		});
		QEjCt3tDoio = new MongBangRelayCommand((object object_2) =>
		{
			c41CAyqClBO();
		});
		inRCtZgV7aw = new MongBangRelayCommand((object object_2) =>
		{
			o5NCAWqvgmg();
		});
		rPVCtPaJgGw = new MongBangRelayCommand((object object_2) =>
		{
			bsxCA8DmTs3();
		});
		X4tCtRqU2sZ = new MongBangRelayCommand((object object_2) =>
		{
			V3GCA5Gnbb3();
		});
		IRICtJeYs9J = new MongBangRelayCommand((object object_2) =>
		{
			qLnCAOthCve();
		});
		hiXCtDY0uBU = PickColumnsCommand;
		tumCtbYNilC = new MongBangRelayCommand((object object_2) =>
		{
			jpnCAgSP8GW();
		});
		N2ECtv3kZ5Y = new MongBangRelayCommand((object object_2) =>
		{
			bO5CAKNyufh();
		});
		NwmCtB7poe3 = new MongBangRelayCommand((object object_2) =>
		{
			AoiCAE6f4wV();
		});
		uFZCtGsNR0M = new MongBangRelayCommand((object object_2) =>
		{
			Ho4CA4aUXXI();
		});
		UkNCth7ubwJ = new MongBangRelayCommand((object object_2) =>
		{
			LtGCAoJPR9A();
		});
		l2HCtwrirKb = new MongBangRelayCommand((object object_2) =>
		{
			mo3CAkYn8b9();
		});
		KioCtQCP0MR = new MongBangRelayCommand((object object_2) =>
		{
			abCCAF465ia();
		});
		xX9Ct6w1JtR = new MongBangRelayCommand((object object_2) =>
		{
			BokCADuqmtw(bool_27: true);
		});
		goqCtrQlnWh = new MongBangRelayCommand((object object_2) =>
		{
			BokCADuqmtw(bool_27: false);
		});
		Of9CtXDSjWG = new MongBangRelayCommand((object object_2) =>
		{
			IsScheduleWorkspaceActive = true;
		});
		vYUCt0eNkaf = new MongBangRelayCommand((object object_2) =>
		{
			McHCFHVrbiV();
		});
		mmUCt23CoM2 = new MongBangRelayCommand((object object_2) =>
		{
			IsPickTitleBlockRegionMode = !IsPickTitleBlockRegionMode;
		});
		Op5Ctfpjg3C = new MongBangRelayCommand((object object_2) =>
		{
			yQZCA7DooxT();
		});
		rYSCtIATUi4 = new MongBangRelayCommand((object object_2) =>
		{
			GjOCFUPQNlH();
		});
		DnGCtyNFYHX = new MongBangRelayCommand((object object_2) =>
		{
			rfSCFiEFURQ();
		});
		oOjCtSwBnnU = new MongBangRelayCommand((object object_2) =>
		{
			Q0wCFe8aMiC();
		});
		BUoCtWGyaYM = new MongBangRelayCommand((object object_2) =>
		{
			FUlCFlYlkdW(bool_27: false);
		});
		JBNCt8llvcv = new MongBangRelayCommand((object object_2) =>
		{
			FUlCFlYlkdW(bool_27: true);
		});
		oxGCt5BANMQ = new MongBangRelayCommand((object object_2) =>
		{
			I3OCFTchM0Q();
		});
		bxgCtuZT9D9 = GenerateRebar3DCommand;
		M8ICt1GIIp4 = new MongBangRelayCommand((object object_2) =>
		{
			WXxCFZgSDjZ();
		});
		Nb3Ct7kUFHk = CloseCommand;
		KWGCtO4oNsy = new MongBangRelayCommand((object object_2) =>
		{
			string text = object_2?.ToString();
			if (!string.IsNullOrEmpty(text))
			{
				CurrentMode = text;
				if (text == "GeneralSettings")
				{
					SelectedRebarItem = null;
				}
			}
		});
		RxmCtqVShk1 = new MongBangRelayCommand((object object_2) =>
		{
			MongBangExtraRebar tdvGTmCE4s93oJLUNXU6 = new MongBangExtraRebar($"Nhịp {Model.MainTopExtraList.Count + 1}", Model.MainTop.Diameter, 2);
			dhxCFFx0orH(tdvGTmCE4s93oJLUNXU6);
			Model.MainTopExtraList.Add(tdvGTmCE4s93oJLUNXU6);
			mBFCYZ94g1C();
		});
		ootCtgpefFY = new MongBangRelayCommand((object object_2) =>
		{
			if (object_2 is MongBangExtraRebar item)
			{
				Model.MainTopExtraList.Remove(item);
				mBFCYZ94g1C();
			}
		});
		bdtCtE6H7la = new MongBangRelayCommand((object object_2) =>
		{
			if (object_2 is MongBangExtraRebar tdvGTmCE4s93oJLUNXU5_)
			{
				dhxCFFx0orH(tdvGTmCE4s93oJLUNXU5_);
			}
		});
		k6OCta79Ir8 = new MongBangRelayCommand((object object_2) =>
		{
			MongBangExtraRebar tdvGTmCE4s93oJLUNXU6 = new MongBangExtraRebar($"Trục {Model.MainBottomExtraList.Count + 1}", Model.MainBottom.Diameter, 2);
			DBwCFY5vchf(tdvGTmCE4s93oJLUNXU6);
			Model.MainBottomExtraList.Add(tdvGTmCE4s93oJLUNXU6);
			mBFCYZ94g1C();
		});
		vEhCtKNY6w8 = new MongBangRelayCommand((object object_2) =>
		{
			if (object_2 is MongBangExtraRebar item)
			{
				Model.MainBottomExtraList.Remove(item);
				mBFCYZ94g1C();
			}
		});
		dKBCt4O60ac = new MongBangRelayCommand((object object_2) =>
		{
			if (object_2 is MongBangExtraRebar tdvGTmCE4s93oJLUNXU5_)
			{
				DBwCFY5vchf(tdvGTmCE4s93oJLUNXU5_);
			}
		});
		Rk4CtoQ6gRw = new MongBangRelayCommand((object object_2) =>
		{
			WqXCFAYiBx5();
		});
		v1jCttF8qC3 = new MongBangRelayCommand(jpOCYLK7qdE);
		OOdCtzyIR4u = new MongBangRelayCommand(FtPCYCmTf7C);
		kd9CzVFxSbe = new MongBangRelayCommand((object object_2) =>
		{
			vBLCYRJ10QG();
		});
		Qe2CznE48I7 = new MongBangRelayCommand((object object_2) =>
		{
			SingleStirrupPairs.Clear();
			Model.SingleStirrupPairs.Clear();
			Model.SingleStirrupPairString = string.Empty;
			mBFCYZ94g1C();
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: false);
			}
		});
		sNFCtkldv0A = new MongBangRelayCommand(Q88CYeMbNpQ);
		b16CtAj9Fvn = new MongBangRelayCommand((object object_2) =>
		{
			i3dCYxbRs6F();
		});
		s1DCtFEOnoM = new MongBangRelayCommand((object object_2) =>
		{
			SpXCYmFwStU();
		});
		J43CtYK7bgE = new MongBangRelayCommand(LZQCY3mklIW);
		sGCCtdjC71t = new MongBangRelayCommand((object object_2) =>
		{
			X51CYj2kxon();
		});
		V9HCtpBPMEW = new MongBangRelayCommand((object object_2) =>
		{
			fskCYM73fk4();
		});
		mBFCYZ94g1C();
		ILBCF10UMOS();
		eNHCFKTd76C();
		RaJCAnq8wKO();
		uyvCYiPHGFN();
	}

	private void RaJCAnq8wKO()
	{
		RebarParameterList.Clear();
		HashSet<string> HZrRjYMrpTl = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		hbECd3ZJuLC("HT_REBAR_DIRECTION");
		hbECd3ZJuLC("Comments");
		hbECd3ZJuLC("Mark");
		hbECd3ZJuLC("Partition");
		hbECd3ZJuLC("Image");
		if (tnKCdBYsqED == null)
		{
			return;
		}
		try
		{
			DefinitionBindingMapIterator definitionBindingMapIterator = tnKCdBYsqED.ParameterBindings.ForwardIterator();
			while (definitionBindingMapIterator.MoveNext())
			{
				if (!(definitionBindingMapIterator.Current is InstanceBinding instanceBinding))
				{
					continue;
				}
				bool flag = false;
				foreach (Category category in instanceBinding.Categories)
				{
					if (category.Id.bqynAg4Pog4() == -2009000)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					hbECd3ZJuLC(definitionBindingMapIterator.Key.Name);
				}
			}
		}
		catch
		{
		}
		try
		{
			Rebar rebar = new FilteredElementCollector(tnKCdBYsqED).OfClass(typeof(Rebar)).Cast<Rebar>().FirstOrDefault();
			if (rebar == null)
			{
				return;
			}
			foreach (Parameter parameter in rebar.Parameters)
			{
				if (!parameter.IsReadOnly && (parameter.StorageType == StorageType.String || parameter.StorageType == StorageType.Integer || parameter.StorageType == StorageType.Double))
				{
					hbECd3ZJuLC(parameter.Definition.Name);
				}
			}
		}
		catch
		{
		}
		void hbECd3ZJuLC(string string_18)
		{
			if (!string.IsNullOrEmpty(string_18) && !HZrRjYMrpTl.Contains(string_18))
			{
				RebarParameterList.Add(string_18);
				HZrRjYMrpTl.Add(string_18);
			}
		}
	}

	public void ed9CAsxYLvQ(List<MongBangLevelItem> list_5, MongBangPlanData mongBangPlanData_1, List<TitleBlockOption> list_6, List<MongBangViewTemplateOption> list_7, long long_1 = 0L)
	{
		qRwCd6JpgJ5 = true;
		try
		{
			E0pCATKmqGD(list_5, 0L);
			d0UCA3QMYbY(list_6, list_7);
			Nf4CAZK6FdZ(mongBangPlanData_1);
			MongBangStripModel mongBangStripModel = null;
			if (long_1 > 0L)
			{
				mongBangStripModel = Strips.FirstOrDefault((MongBangStripModel s) => s.PrimaryHostId == long_1 || s.tuqC4DusyI6().Contains(long_1));
				if (mongBangStripModel == null && tnKCdBYsqED != null)
				{
					Element element = tnKCdBYsqED.GetElement(ElementIdCompat.pgWnAK5KghJ(long_1));
					if (element != null)
					{
						MongBangStripModel mongBangStripModel2 = MongBangRevitHelper.dtMiHT9KBSV(tnKCdBYsqED, element, PlanData?.Columns);
						if (mongBangStripModel2 != null)
						{
							FTxCAPkqOAs(mongBangStripModel2);
							Strips.Add(mongBangStripModel2);
							PlanData?.Strips?.Add(mongBangStripModel2);
							mongBangStripModel = mongBangStripModel2;
							G0iCAbAeHpU();
						}
					}
				}
			}
			if (mongBangStripModel == null)
			{
				SelectedStrip = Strips.FirstOrDefault();
				IAhCpjuUP1N = 0;
			}
			else
			{
				SelectedStrip = mongBangStripModel;
				IAhCpjuUP1N = 1;
			}
			xrHCEcTLJ7U("ActiveWorkspaceTabIndex");
			xrHCEcTLJ7U("IsPlanWorkspaceActive");
			xrHCEcTLJ7U("IsDetailWorkspaceActive");
			xrHCEcTLJ7U("IsScheduleWorkspaceActive");
			StatusText = ((Strips.Count <= 0) ? "Sẵn sàng. Bấm 'Quét Mặt Bằng Revit' hoặc '+ Kẻ Tuyến' để tạo tuyến móng băng." : $"Đã quét {Strips.Count} loại tuyến ({TotalFoundationCount} móng băng) | {(PlanData?.Columns?.Count).GetValueOrDefault()} cột/vách | {(PlanData?.Grids?.Count).GetValueOrDefault()} trục lưới.{RbCCAvZTmtM()}");
		}
		finally
		{
			qRwCd6JpgJ5 = false;
		}
		HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: true);
		if (ActiveWorkspaceTabIndex == 1 && SelectedStrip != null)
		{
			z6mCAYomB6f(bool_27: true);
		}
	}

	private void F0iCAHPhJZV()
	{
		if (gWeCdGkNHSf != null && tI8Cdhi8rgT != null)
		{
			gWeCdGkNHSf.TargetLevelIdValue = SelectedLevel?.LevelIdValue ?? 0L;
			gWeCdGkNHSf.ActiveViewOnly = ActiveViewOnly;
			gWeCdGkNHSf.AutoMergeCollinear = AutoMergeCollinear;
			gWeCdGkNHSf.Action = MongBangRevitAction.ScanPlan;
			tI8Cdhi8rgT.Raise();
		}
	}

	private void Rm9CAUhVlqK(bool bool_27)
	{
		if (gWeCdGkNHSf != null && tI8Cdhi8rgT != null)
		{
			PlanToolMode = MongBangPlanToolMode.Select;
			gWeCdGkNHSf.AppendToExistingPlan = bool_27;
			gWeCdGkNHSf.AutoMergeCollinear = AutoMergeCollinear;
			gWeCdGkNHSf.Action = MongBangRevitAction.PickPlanElements;
			tI8Cdhi8rgT.Raise();
		}
	}

	private void MEHCALxs7cr(MongBangPlanData mongBangPlanData_1, string string_18, bool bool_27)
	{
		if (mongBangPlanData_1 != null)
		{
			qRwCd6JpgJ5 = true;
			try
			{
				if (!bool_27)
				{
					Nf4CAZK6FdZ(mongBangPlanData_1);
					SelectedStrip = Strips.FirstOrDefault();
					if (SelectedStrip == null)
					{
						CurrentShopPage = null;
						xrHCEcTLJ7U("CurrentShopPage");
						fmXCAdC7qqq(null);
						eNHCFKTd76C();
					}
					StatusText = (string.IsNullOrEmpty(string_18) ? $"Đã quét {Strips.Count} loại tuyến ({TotalFoundationCount} móng băng) | {(PlanData?.Columns?.Count).GetValueOrDefault()} cột/vách | {(PlanData?.Grids?.Count).GetValueOrDefault()} trục lưới.{RbCCAvZTmtM()}" : (string_18 + RbCCAvZTmtM()));
				}
				else
				{
					if (PlanData == null)
					{
						PlanData = new MongBangPlanData();
					}
					if (PlanData.Grids == null)
					{
						PlanData.Grids = new List<MongBangPlanGrid>();
					}
					if (PlanData.Columns == null)
					{
						PlanData.Columns = new List<MongBangPlanColumn>();
					}
					if (PlanData.Strips == null)
					{
						PlanData.Strips = new List<MongBangStripModel>();
					}
					int num = 0;
					if (mongBangPlanData_1.Grids != null)
					{
						foreach (MongBangPlanGrid g in mongBangPlanData_1.Grids)
						{
							if (g != null && !PlanData.Grids.Any((MongBangPlanGrid ex) => ex != null && string.Equals(ex.Name ?? string.Empty, g.Name ?? string.Empty, StringComparison.OrdinalIgnoreCase) && Math.Abs(ex.X1Mm - g.X1Mm) <= 5.0 && Math.Abs(ex.Y1Mm - g.Y1Mm) <= 5.0 && Math.Abs(ex.X2Mm - g.X2Mm) <= 5.0 && Math.Abs(ex.Y2Mm - g.Y2Mm) <= 5.0))
							{
								PlanData.Grids.Add(g);
								num++;
							}
						}
					}
					int num2 = 0;
					if (mongBangPlanData_1.Columns != null)
					{
						foreach (MongBangPlanColumn c in mongBangPlanData_1.Columns)
						{
							if (c != null && !PlanData.Columns.Any((MongBangPlanColumn ex) =>
							{
								if (ex == null)
								{
									return false;
								}
								return (c.ElementIdValue > 0L && ex.ElementIdValue == c.ElementIdValue) || (ex.CenterXMm - c.CenterXMm) * (ex.CenterXMm - c.CenterXMm) + (ex.CenterYMm - c.CenterYMm) * (ex.CenterYMm - c.CenterYMm) <= 2500.0;
							}))
							{
								PlanData.Columns.Add(c);
								num2++;
							}
						}
					}
					List<MongBangStripModel> list = new List<MongBangStripModel>();
					int num3 = 0;
					if (mongBangPlanData_1.Strips != null)
					{
						foreach (MongBangStripModel strip in mongBangPlanData_1.Strips)
						{
							if (strip == null || I8JCAjhb9uS(strip, Strips))
							{
								continue;
							}
							string HbvRNs5oaT2 = MongBangRevitHelper.ofXiHxcmMlP(strip.StripMark);
							MongBangStripModel mongBangStripModel = ((!string.IsNullOrWhiteSpace(HbvRNs5oaT2)) ? Strips.FirstOrDefault((MongBangStripModel ex) => ex != null && string.Equals(MongBangRevitHelper.ofXiHxcmMlP(ex.StripMark), HbvRNs5oaT2, StringComparison.OrdinalIgnoreCase)) : null);
							if (mongBangStripModel != null)
							{
								if (mongBangStripModel.W6LC4bJXIyg(strip))
								{
									num3++;
								}
								continue;
							}
							strip.StripMark = o3FCAxFgB9N(strip.StripMark);
							if (strip.GroupedInstances == null || strip.GroupedInstances.Count == 0)
							{
								strip.GroupedInstances = new List<MongBangStripInstance> { MongBangStripInstance.OJgC4iQDVay(strip) };
							}
							FTxCAPkqOAs(strip);
							PlanData.Strips.Add(strip);
							Strips.Add(strip);
							list.Add(strip);
						}
					}
					if (num2 <= 0)
					{
						foreach (MongBangStripModel item in list)
						{
							MongBangRevitHelper.oKViHcYERr0(item, PlanData.Columns, PlanData.Grids);
						}
					}
					else
					{
						foreach (MongBangStripModel strip2 in Strips)
						{
							MongBangRevitHelper.oKViHcYERr0(strip2, PlanData.Columns, PlanData.Grids);
						}
					}
					mUsCANdSsa9(PlanData);
					ICollectionView filteredStrips = FilteredStrips;
					if (filteredStrips != null)
					{
						filteredStrips.Refresh();
					}
					vZsCAGJc2pJ();
					if (list.Count <= 0)
					{
						if (SelectedStrip == null && Strips.Count > 0)
						{
							SelectedStrip = Strips[0];
						}
						else if (SelectedStrip != null)
						{
							GioCFWavvDs();
						}
					}
					else
					{
						MultiSelectedStrips.Clear();
						MultiSelectedStrips.Add(list[0]);
						vZsCAGJc2pJ();
						SelectedStrip = list[0];
					}
					G0iCAbAeHpU();
					string value = ((num3 > 0) ? $", tự gộp +{num3} móng cùng tên" : string.Empty);
					StatusText = $"Đã quét thêm +{list.Count} tuyến{value}, +{num2} cột/vách (Tổng: {Strips.Count} loại / {TotalFoundationCount} móng).{RbCCAvZTmtM()}";
				}
			}
			finally
			{
				qRwCd6JpgJ5 = false;
			}
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: true);
			if (ActiveWorkspaceTabIndex == 1 && SelectedStrip != null)
			{
				z6mCAYomB6f(bool_27: true);
			}
		}
		else if (!string.IsNullOrEmpty(string_18))
		{
			StatusText = string_18;
		}
	}

	private void EA0CACEGIOH()
	{
		List<MongBangStripModel> list;
		if (MultiSelectedStrips.Count > 0)
		{
			list = MultiSelectedStrips.Where((MongBangStripModel s) => s != null).ToList();
		}
		else
		{
			list = ((SelectedStrip != null) ? new List<MongBangStripModel> { SelectedStrip } : new List<MongBangStripModel>());
		}
		if (list.Count != 0)
		{
			int num = Strips.IndexOf(list[0]);
			if (num < 0)
			{
				num = 0;
			}
			foreach (MongBangStripModel item in list)
			{
				Strips.Remove(item);
				PlanData?.Strips?.Remove(item);
			}
			if (PlanData != null)
			{
				mUsCANdSsa9(PlanData);
			}
			MongBangStripModel mongBangStripModel = ((Strips.Count > 0) ? Strips[Math.Max(0, Math.Min(Strips.Count - 1, num))] : null);
			MultiSelectedStrips.Clear();
			if (mongBangStripModel != null)
			{
				MultiSelectedStrips.Add(mongBangStripModel);
			}
			vZsCAGJc2pJ();
			qRwCd6JpgJ5 = true;
			try
			{
				SelectedStrip = mongBangStripModel;
				if (mongBangStripModel == null)
				{
					CurrentShopPage = null;
					xrHCEcTLJ7U("CurrentShopPage");
					fmXCAdC7qqq(null);
					eNHCFKTd76C();
				}
			}
			finally
			{
				qRwCd6JpgJ5 = false;
			}
			ICollectionView filteredStrips = FilteredStrips;
			if (filteredStrips != null)
			{
				filteredStrips.Refresh();
			}
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1 && SelectedStrip != null)
			{
				z6mCAYomB6f(bool_27: true);
			}
			StatusText = $"Đã xóa {list.Count} tuyến móng (Còn {Strips.Count} tuyến).";
		}
		else
		{
			StatusText = "Chưa chọn tuyến móng nào để xóa.";
		}
	}

	private void bf2CAioKTdn()
	{
		PlanToolMode = MongBangPlanToolMode.Select;
		PlanData = new MongBangPlanData();
		Strips.Clear();
		MultiSelectedStrips.Clear();
		vZsCAGJc2pJ();
		qRwCd6JpgJ5 = true;
		try
		{
			SelectedStrip = null;
			CurrentShopPage = null;
			xrHCEcTLJ7U("CurrentShopPage");
			fmXCAdC7qqq(null);
			MatrixColumns.Clear();
		}
		finally
		{
			qRwCd6JpgJ5 = false;
		}
		ICollectionView filteredStrips = FilteredStrips;
		if (filteredStrips != null)
		{
			filteredStrips.Refresh();
		}
		HMsCdW1peg0?.Invoke(PlanData, null, MultiSelectedStrips, arg4: false);
		StatusText = "Đã xóa sạch toàn bộ mặt bằng và danh sách tuyến móng.";
	}

	public void FLJCAe46lSR(Point point_0, Point point_1)
	{
		if (SelectedStrip == null)
		{
			PlanToolMode = MongBangPlanToolMode.Select;
			StatusText = "Chưa có tuyến móng được chọn để cập nhật chiều dài.";
			return;
		}
		double startWorldXMm = SelectedStrip.StartWorldXMm;
		double startWorldYMm = SelectedStrip.StartWorldYMm;
		double num = SelectedStrip.EndWorldXMm - startWorldXMm;
		double num2 = SelectedStrip.EndWorldYMm - startWorldYMm;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		double num4;
		double num5;
		if (!(num3 < 0.001))
		{
			num4 = num / num3;
			num5 = num2 / num3;
		}
		else
		{
			double num6 = point_1.X - point_0.X;
			double num7 = point_1.Y - point_0.Y;
			double num8 = Math.Sqrt(num6 * num6 + num7 * num7);
			if (!(num8 >= 50.0))
			{
				PlanToolMode = MongBangPlanToolMode.Select;
				StatusText = "Khoảng cách 2 điểm quá nhỏ (< 50 mm).";
				return;
			}
			num4 = num6 / num8;
			num5 = num7 / num8;
		}
		double val = (point_0.X - startWorldXMm) * num4 + (point_0.Y - startWorldYMm) * num5;
		double val2 = (point_1.X - startWorldXMm) * num4 + (point_1.Y - startWorldYMm) * num5;
		double num9 = Math.Min(val, val2);
		double num10 = Math.Max(val, val2);
		if (!(num10 - num9 < 50.0))
		{
			double num11 = Math.Max(300.0, Math.Round((num10 - num9) / 5.0) * 5.0);
			double num12 = startWorldXMm + num9 * num4;
			double num13 = startWorldYMm + num9 * num5;
			double value = num12 + num11 * num4;
			double value2 = num13 + num11 * num5;
			qRwCd6JpgJ5 = true;
			try
			{
				SelectedStrip.StartWorldXMm = Math.Round(num12, 1);
				SelectedStrip.StartWorldYMm = Math.Round(num13, 1);
				SelectedStrip.EndWorldXMm = Math.Round(value, 1);
				SelectedStrip.EndWorldYMm = Math.Round(value2, 1);
				SelectedStrip.Length = num11;
				SelectedStrip.EffectiveStart = 0.0;
				SelectedStrip.EffectiveEnd = num11;
				SelectedStrip.CustomSectionCutStations?.Clear();
				vpgCA9971Re(SelectedStrip);
				MongBangRevitHelper.oKViHcYERr0(SelectedStrip, PlanData?.Columns, PlanData?.Grids);
				if (SelectedStrip.Status == MongBangStripStatus.Unconfigured)
				{
					SelectedStrip.Status = MongBangStripStatus.Configured2D;
				}
				if (PlanData != null)
				{
					mUsCANdSsa9(PlanData);
				}
				GioCFWavvDs();
			}
			finally
			{
				qRwCd6JpgJ5 = false;
			}
			PlanToolMode = MongBangPlanToolMode.Select;
			xrHCEcTLJ7U("GeneralSettingsSummary");
			mBFCYZ94g1C();
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: false);
			}
			StatusText = $"Đã cập nhật chiều dài {SelectedStrip.StripMark}: L = {num11:N0} mm ({SelectedStrip.Supports.Count} gối, {SelectedStrip.Spans.Count} nhịp).";
		}
		else
		{
			PlanToolMode = MongBangPlanToolMode.Select;
			StatusText = "Khoảng cách hình chiếu 2 điểm trên trục tuyến quá nhỏ (< 50 mm).";
		}
	}

	public void NO0CAlXQ4p2(MongBangStripModel akwrFHC4PUYRcdoe76H6_3, Point point_0, Point point_1)
	{
		if (akwrFHC4PUYRcdoe76H6_3 == null)
		{
			return;
		}
		double num = point_1.X - point_0.X;
		double num2 = point_1.Y - point_0.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 50.0)
		{
			double num4 = Math.Max(300.0, Math.Round(num3 / 5.0) * 5.0);
			qRwCd6JpgJ5 = true;
			try
			{
				akwrFHC4PUYRcdoe76H6_3.StartWorldXMm = Math.Round(point_0.X, 1);
				akwrFHC4PUYRcdoe76H6_3.StartWorldYMm = Math.Round(point_0.Y, 1);
				akwrFHC4PUYRcdoe76H6_3.EndWorldXMm = Math.Round(point_1.X, 1);
				akwrFHC4PUYRcdoe76H6_3.EndWorldYMm = Math.Round(point_1.Y, 1);
				akwrFHC4PUYRcdoe76H6_3.Length = num4;
				akwrFHC4PUYRcdoe76H6_3.EffectiveStart = 0.0;
				akwrFHC4PUYRcdoe76H6_3.EffectiveEnd = num4;
				akwrFHC4PUYRcdoe76H6_3.CustomSectionCutStations?.Clear();
				vpgCA9971Re(akwrFHC4PUYRcdoe76H6_3);
				MongBangRevitHelper.oKViHcYERr0(akwrFHC4PUYRcdoe76H6_3, PlanData?.Columns, PlanData?.Grids);
				if (akwrFHC4PUYRcdoe76H6_3.Status == MongBangStripStatus.Unconfigured)
				{
					akwrFHC4PUYRcdoe76H6_3.Status = MongBangStripStatus.Configured2D;
				}
				if (PlanData != null)
				{
					mUsCANdSsa9(PlanData);
				}
				if (akwrFHC4PUYRcdoe76H6_3 == SelectedStrip || akwrFHC4PUYRcdoe76H6_3 == Model)
				{
					GioCFWavvDs();
					xrHCEcTLJ7U("GeneralSettingsSummary");
				}
			}
			finally
			{
				qRwCd6JpgJ5 = false;
			}
			mBFCYZ94g1C();
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1 && akwrFHC4PUYRcdoe76H6_3 == Model)
			{
				z6mCAYomB6f(bool_27: false);
			}
			StatusText = $"Đã Extend/Trim tuyến {akwrFHC4PUYRcdoe76H6_3.StripMark}: L = {num4:N0} mm ({akwrFHC4PUYRcdoe76H6_3.Supports.Count} gối, {akwrFHC4PUYRcdoe76H6_3.Spans.Count} nhịp).";
		}
		else
		{
			StatusText = "Chiều dài tuyến sau Extend/Trim quá nhỏ (< 50 mm).";
		}
	}

	public void tXUCAMEUOv8(Point point_0, Point point_1)
	{
		double num = point_1.X - point_0.X;
		double num2 = point_1.Y - point_0.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 50.0)
		{
			double num4 = Math.Max(300.0, Math.Round(num3 / 5.0) * 5.0);
			double num5 = num / num3;
			double num6 = num2 / num3;
			MongBangStripModel selectedStrip = SelectedStrip;
			MongBangStripModel mongBangStripModel = new MongBangStripModel
			{
				StripMark = o3FCAxFgB9N(null),
				Status = MongBangStripStatus.Configured2D
			};
			if (selectedStrip != null)
			{
				mongBangStripModel.Width = selectedStrip.Width;
				mongBangStripModel.BeamWidth = selectedStrip.BeamWidth;
				mongBangStripModel.H1 = selectedStrip.H1;
				mongBangStripModel.H2 = selectedStrip.H2;
				mongBangStripModel.H3 = selectedStrip.H3;
				mongBangStripModel.B1 = selectedStrip.B1;
				mongBangStripModel.B2 = selectedStrip.B2;
				mongBangStripModel.IsEccentric = selectedStrip.IsEccentric;
				mongBangStripModel.SlabThickness = selectedStrip.SlabThickness;
				mongBangStripModel.LevelName = selectedStrip.LevelName;
				mongBangStripModel.TopElevationMm = selectedStrip.TopElevationMm;
				mongBangStripModel.HasTopElevation = selectedStrip.HasTopElevation;
			}
			else
			{
				mongBangStripModel.Width = 1600.0;
				mongBangStripModel.BeamWidth = 500.0;
				mongBangStripModel.H1 = 250.0;
				mongBangStripModel.H2 = 200.0;
				mongBangStripModel.H3 = 150.0;
				mongBangStripModel.B1 = 800.0;
				mongBangStripModel.B2 = 800.0;
				mongBangStripModel.IsEccentric = false;
				if (SelectedLevel != null && SelectedLevel.LevelIdValue > 0L)
				{
					mongBangStripModel.TopElevationMm = Math.Round(SelectedLevel.ElevationMm, 0);
				}
			}
			mongBangStripModel.StartWorldXMm = Math.Round(point_0.X, 1);
			mongBangStripModel.StartWorldYMm = Math.Round(point_0.Y, 1);
			mongBangStripModel.EndWorldXMm = Math.Round(point_0.X + num5 * num4, 1);
			mongBangStripModel.EndWorldYMm = Math.Round(point_0.Y + num6 * num4, 1);
			mongBangStripModel.Length = num4;
			mongBangStripModel.EffectiveStart = 0.0;
			mongBangStripModel.EffectiveEnd = num4;
			vpgCA9971Re(mongBangStripModel);
			if (PlanData == null)
			{
				PlanData = new MongBangPlanData();
			}
			if (PlanData.Strips == null)
			{
				PlanData.Strips = new List<MongBangStripModel>();
			}
			MongBangRevitHelper.oKViHcYERr0(mongBangStripModel, PlanData.Columns, PlanData.Grids);
			selectedStrip?.NgCC4GWmq2R(mongBangStripModel);
			mongBangStripModel.CustomSectionCutStations?.Clear();
			mongBangStripModel.Status = MongBangStripStatus.Configured2D;
			PlanData.Strips.Add(mongBangStripModel);
			Strips.Add(mongBangStripModel);
			mUsCANdSsa9(PlanData);
			ICollectionView filteredStrips = FilteredStrips;
			if (filteredStrips != null)
			{
				filteredStrips.Refresh();
			}
			MultiSelectedStrips.Clear();
			MultiSelectedStrips.Add(mongBangStripModel);
			vZsCAGJc2pJ();
			qRwCd6JpgJ5 = true;
			try
			{
				SelectedStrip = mongBangStripModel;
				GioCFWavvDs();
			}
			finally
			{
				qRwCd6JpgJ5 = false;
			}
			PlanToolMode = MongBangPlanToolMode.Select;
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: true);
			}
			StatusText = $"Đã kẻ tuyến mới {mongBangStripModel.StripMark} (L = {num4:N0} mm, {mongBangStripModel.Supports.Count} gối, {mongBangStripModel.Spans.Count} nhịp).";
		}
		else
		{
			PlanToolMode = MongBangPlanToolMode.Select;
			StatusText = "Chiều dài tuyến kẻ quá ngắn (< 50 mm).";
		}
	}

	private static void vpgCA9971Re(MongBangStripModel akwrFHC4PUYRcdoe76H6_3)
	{
		if (akwrFHC4PUYRcdoe76H6_3 != null && akwrFHC4PUYRcdoe76H6_3.HasManualAxis)
		{
			double num = akwrFHC4PUYRcdoe76H6_3.EndWorldXMm - akwrFHC4PUYRcdoe76H6_3.StartWorldXMm;
			double num2 = akwrFHC4PUYRcdoe76H6_3.EndWorldYMm - akwrFHC4PUYRcdoe76H6_3.StartWorldYMm;
			if (Math.Sqrt(num * num + num2 * num2) > 10.0)
			{
				double z = ((akwrFHC4PUYRcdoe76H6_3.ManualAxisStart != null) ? akwrFHC4PUYRcdoe76H6_3.ManualAxisStart.Z : 0.0);
				akwrFHC4PUYRcdoe76H6_3.ManualAxisStart = new XYZ(UnitUtils.ConvertToInternalUnits(akwrFHC4PUYRcdoe76H6_3.StartWorldXMm, UnitTypeId.Millimeters), UnitUtils.ConvertToInternalUnits(akwrFHC4PUYRcdoe76H6_3.StartWorldYMm, UnitTypeId.Millimeters), z);
				akwrFHC4PUYRcdoe76H6_3.ManualAxisEnd = new XYZ(UnitUtils.ConvertToInternalUnits(akwrFHC4PUYRcdoe76H6_3.EndWorldXMm, UnitTypeId.Millimeters), UnitUtils.ConvertToInternalUnits(akwrFHC4PUYRcdoe76H6_3.EndWorldYMm, UnitTypeId.Millimeters), z);
			}
		}
	}

	private string o3FCAxFgB9N(string string_18)
	{
		string kwJRNU7uyf0 = (string_18 ?? string.Empty).Trim();
		if (!string.IsNullOrWhiteSpace(kwJRNU7uyf0) && !Strips.Any((MongBangStripModel s) => s != null && string.Equals(s.StripMark, kwJRNU7uyf0, StringComparison.OrdinalIgnoreCase)))
		{
			return kwJRNU7uyf0;
		}
		int num = 1;
		string KFdRNCyCcY8;
		while (true)
		{
			KFdRNCyCcY8 = "MB" + num.ToString(CultureInfo.InvariantCulture);
			if (Strips.Any((MongBangStripModel s) => s != null && string.Equals(s.StripMark, KFdRNCyCcY8, StringComparison.OrdinalIgnoreCase)))
			{
				num++;
				continue;
			}
			break;
		}
		return KFdRNCyCcY8;
	}

	private void J4nCAmUIaCM()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		int num = 1;
		foreach (MongBangStripModel strip in Strips)
		{
			if (strip == null)
			{
				continue;
			}
			string text = (strip.StripMark ?? string.Empty).Trim();
			if (string.IsNullOrWhiteSpace(text) || !hashSet.Add(text))
			{
				string text2;
				do
				{
					text2 = "MB" + num.ToString(CultureInfo.InvariantCulture);
					num++;
				}
				while (!hashSet.Add(text2));
				strip.StripMark = text2;
			}
			else
			{
				strip.StripMark = text;
			}
		}
	}

	private static bool I8JCAjhb9uS(MongBangStripModel akwrFHC4PUYRcdoe76H6_3, IEnumerable<MongBangStripModel> ienumerable_0)
	{
		if (akwrFHC4PUYRcdoe76H6_3 == null || ienumerable_0 == null)
		{
			return false;
		}
		List<long> list = akwrFHC4PUYRcdoe76H6_3.tuqC4DusyI6();
		foreach (MongBangStripModel item in ienumerable_0)
		{
			if (item == null)
			{
				continue;
			}
			List<long> list2 = item.tuqC4DusyI6();
			if (list.Count > 0 && list2.Count > 0)
			{
				foreach (long item2 in list)
				{
					if (item2 > 0L && list2.Contains(item2))
					{
						return true;
					}
				}
			}
			foreach (MongBangStripInstance item3 in item.EabC4JSU4Nf())
			{
				if ((Math.Abs(akwrFHC4PUYRcdoe76H6_3.StartWorldXMm - item3.StartWorldXMm) <= 100.0 && Math.Abs(akwrFHC4PUYRcdoe76H6_3.StartWorldYMm - item3.StartWorldYMm) <= 100.0 && Math.Abs(akwrFHC4PUYRcdoe76H6_3.EndWorldXMm - item3.EndWorldXMm) <= 100.0 && Math.Abs(akwrFHC4PUYRcdoe76H6_3.EndWorldYMm - item3.EndWorldYMm) <= 100.0) | (!(Math.Abs(akwrFHC4PUYRcdoe76H6_3.StartWorldXMm - item3.EndWorldXMm) > 100.0) && Math.Abs(akwrFHC4PUYRcdoe76H6_3.StartWorldYMm - item3.EndWorldYMm) <= 100.0 && Math.Abs(akwrFHC4PUYRcdoe76H6_3.EndWorldXMm - item3.StartWorldXMm) <= 100.0 && Math.Abs(akwrFHC4PUYRcdoe76H6_3.EndWorldYMm - item3.StartWorldYMm) <= 100.0))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static void mUsCANdSsa9(MongBangPlanData mongBangPlanData_1)
	{
		if (mongBangPlanData_1 == null)
		{
			return;
		}
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MinValue;
		bool flag = false;
		if (mongBangPlanData_1.Grids != null)
		{
			foreach (MongBangPlanGrid grid in mongBangPlanData_1.Grids)
			{
				if (grid != null)
				{
					num = Math.Min(num, Math.Min(grid.X1Mm, grid.X2Mm));
					num3 = Math.Max(num3, Math.Max(grid.X1Mm, grid.X2Mm));
					num2 = Math.Min(num2, Math.Min(grid.Y1Mm, grid.Y2Mm));
					num4 = Math.Max(num4, Math.Max(grid.Y1Mm, grid.Y2Mm));
					flag = true;
				}
			}
		}
		if (mongBangPlanData_1.Columns != null)
		{
			foreach (MongBangPlanColumn column in mongBangPlanData_1.Columns)
			{
				if (column != null)
				{
					double num5 = 0.5 * Math.Sqrt(column.WidthXMm * column.WidthXMm + column.DepthYMm * column.DepthYMm);
					num = Math.Min(num, column.CenterXMm - num5);
					num3 = Math.Max(num3, column.CenterXMm + num5);
					num2 = Math.Min(num2, column.CenterYMm - num5);
					num4 = Math.Max(num4, column.CenterYMm + num5);
					flag = true;
				}
			}
		}
		if (mongBangPlanData_1.Strips != null)
		{
			foreach (MongBangStripModel strip in mongBangPlanData_1.Strips)
			{
				if (strip == null)
				{
					continue;
				}
				foreach (MongBangStripInstance item in strip.EabC4JSU4Nf())
				{
					double num6 = ((item.Width <= 0.0) ? strip.Width : item.Width);
					double num7 = Math.Max(400.0, num6 * 0.6);
					num = Math.Min(num, Math.Min(item.StartWorldXMm, item.EndWorldXMm) - num7);
					num3 = Math.Max(num3, Math.Max(item.StartWorldXMm, item.EndWorldXMm) + num7);
					num2 = Math.Min(num2, Math.Min(item.StartWorldYMm, item.EndWorldYMm) - num7);
					num4 = Math.Max(num4, Math.Max(item.StartWorldYMm, item.EndWorldYMm) + num7);
					flag = true;
				}
			}
		}
		if (!flag)
		{
			mongBangPlanData_1.MinXMm = 0.0;
			mongBangPlanData_1.MinYMm = 0.0;
			mongBangPlanData_1.MaxXMm = 10000.0;
			mongBangPlanData_1.MaxYMm = 10000.0;
		}
		else
		{
			mongBangPlanData_1.MinXMm = num;
			mongBangPlanData_1.MinYMm = num2;
			mongBangPlanData_1.MaxXMm = num3;
			mongBangPlanData_1.MaxYMm = num4;
		}
	}

	private void AlOCAcDObGQ(List<MongBangLevelItem> list_5, MongBangPlanData mongBangPlanData_1, List<TitleBlockOption> list_6, List<MongBangViewTemplateOption> list_7)
	{
		long long_ = SelectedLevel?.LevelIdValue ?? 0L;
		long A1cRNe8eZGv = SelectedStrip?.PrimaryHostId ?? 0L;
		qRwCd6JpgJ5 = true;
		try
		{
			E0pCATKmqGD(list_5, long_);
			d0UCA3QMYbY(list_6, list_7);
			Nf4CAZK6FdZ(mongBangPlanData_1);
			MongBangStripModel mongBangStripModel = ((A1cRNe8eZGv <= 0L) ? null : Strips.FirstOrDefault((MongBangStripModel s) => s.PrimaryHostId == A1cRNe8eZGv || s.tuqC4DusyI6().Contains(A1cRNe8eZGv)));
			SelectedStrip = mongBangStripModel ?? Strips.FirstOrDefault();
			StatusText = $"Đã quét lại: {Strips.Count} loại tuyến ({TotalFoundationCount} móng băng, {(PlanData?.Columns?.Count).GetValueOrDefault()} cột/vách).{RbCCAvZTmtM()}";
		}
		finally
		{
			qRwCd6JpgJ5 = false;
		}
		HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: true);
		if (ActiveWorkspaceTabIndex == 1 && SelectedStrip != null)
		{
			z6mCAYomB6f(bool_27: true);
		}
	}

	private void E0pCATKmqGD(List<MongBangLevelItem> list_5, long long_1)
	{
		g1lCd2n1Txw = true;
		try
		{
			Levels.Clear();
			MongBangLevelItem mongBangLevelItem = new MongBangLevelItem
			{
				LevelIdValue = 0L,
				Name = "Tất cả tầng",
				ElevationMm = 0.0
			};
			Levels.Add(mongBangLevelItem);
			if (list_5 != null)
			{
				foreach (MongBangLevelItem item in list_5)
				{
					if (item != null)
					{
						Levels.Add(item);
					}
				}
			}
			SelectedLevel = Levels.FirstOrDefault((MongBangLevelItem l) => l.LevelIdValue == long_1) ?? mongBangLevelItem;
		}
		finally
		{
			g1lCd2n1Txw = false;
		}
	}

	private void d0UCA3QMYbY(List<TitleBlockOption> list_5, List<MongBangViewTemplateOption> list_6)
	{
		TitleBlockOption selectedTitleBlock = SelectedTitleBlock;
		object obj;
		if (selectedTitleBlock != null)
		{
			obj = selectedTitleBlock.TitleBlockSymbolId;
			if (obj != null)
			{
				goto IL_001e;
			}
		}
		else
		{
			obj = null;
		}
		obj = ElementId.InvalidElementId;
		goto IL_001e;
		IL_003b:
		object obj2;
		ElementId ghxRNjxFDEy = (ElementId)obj2;
		bool flag = SelectedTitleBlock?.IsExistingSheet ?? false;
		AvailableTitleBlocks.Clear();
		if (list_5 != null)
		{
			foreach (TitleBlockOption item in list_5)
			{
				if (item != null)
				{
					AvailableTitleBlocks.Add(item);
				}
			}
		}
		if (AvailableTitleBlocks.Count == 0)
		{
			AvailableTitleBlocks.Add(new TitleBlockOption
			{
				DisplayName = "Khung A3 chuẩn (420×297 mm)",
				OuterWidthMm = 420.0,
				OuterHeightMm = 297.0
			});
		}
		TitleBlockOption titleBlockOption2 = null;
		ElementId g0qRNN8bp8N;
		if (!flag || !(ghxRNjxFDEy != ElementId.InvalidElementId))
		{
			if (g0qRNN8bp8N != ElementId.InvalidElementId)
			{
				titleBlockOption2 = AvailableTitleBlocks.FirstOrDefault((TitleBlockOption x) => !x.IsExistingSheet && x.TitleBlockSymbolId == g0qRNN8bp8N);
			}
		}
		else
		{
			titleBlockOption2 = AvailableTitleBlocks.FirstOrDefault((TitleBlockOption x) => x.IsExistingSheet && x.TargetSheetId == ghxRNjxFDEy);
		}
		SelectedTitleBlock = titleBlockOption2 ?? AvailableTitleBlocks.FirstOrDefault((TitleBlockOption x) => !x.IsExistingSheet) ?? AvailableTitleBlocks[0];
		MongBangViewTemplateOption selectedDraftingViewTemplate = SelectedDraftingViewTemplate;
		object obj3;
		if (selectedDraftingViewTemplate != null)
		{
			obj3 = selectedDraftingViewTemplate.TemplateId;
			if (obj3 != null)
			{
				goto IL_00b5;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = ElementId.InvalidElementId;
		goto IL_00b5;
		IL_00b5:
		ElementId PumRNcaCIwG = (ElementId)obj3;
		AvailableDraftingViewTemplates.Clear();
		if (list_6 != null)
		{
			foreach (MongBangViewTemplateOption item2 in list_6)
			{
				if (item2 != null)
				{
					AvailableDraftingViewTemplates.Add(item2);
				}
			}
		}
		if (AvailableDraftingViewTemplates.Count == 0)
		{
			AvailableDraftingViewTemplates.Add(new MongBangViewTemplateOption
			{
				TemplateId = ElementId.InvalidElementId,
				DisplayName = "<Không áp dụng>"
			});
		}
		MongBangViewTemplateOption mongBangViewTemplateOption2 = null;
		if (PumRNcaCIwG != ElementId.InvalidElementId)
		{
			mongBangViewTemplateOption2 = AvailableDraftingViewTemplates.FirstOrDefault((MongBangViewTemplateOption t) => t.TemplateId == PumRNcaCIwG);
		}
		if (mongBangViewTemplateOption2 == null)
		{
			mongBangViewTemplateOption2 = AvailableDraftingViewTemplates.FirstOrDefault((MongBangViewTemplateOption t) =>
			{
				if (!(t.TemplateId != ElementId.InvalidElementId))
				{
					return false;
				}
				return t.DisplayName.IndexOf("HT_Cad", StringComparison.OrdinalIgnoreCase) >= 0 || t.DisplayName.IndexOf("Mong", StringComparison.OrdinalIgnoreCase) >= 0;
			});
		}
		SelectedDraftingViewTemplate = mongBangViewTemplateOption2 ?? AvailableDraftingViewTemplates[0];
		return;
		IL_001e:
		g0qRNN8bp8N = (ElementId)obj;
		TitleBlockOption selectedTitleBlock2 = SelectedTitleBlock;
		if (selectedTitleBlock2 != null)
		{
			obj2 = selectedTitleBlock2.TargetSheetId;
			if (obj2 != null)
			{
				goto IL_003b;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = ElementId.InvalidElementId;
		goto IL_003b;
	}

	private void Nf4CAZK6FdZ(MongBangPlanData mongBangPlanData_1)
	{
		PlanData = mongBangPlanData_1 ?? new MongBangPlanData();
		foreach (MongBangStripModel strip in Strips)
		{
			uqlCARwXeEH(strip);
		}
		Strips.Clear();
		MultiSelectedStrips.Clear();
		if (PlanData.Strips != null)
		{
			foreach (MongBangStripModel strip2 in PlanData.Strips)
			{
				if (strip2 != null)
				{
					FTxCAPkqOAs(strip2);
					Strips.Add(strip2);
				}
			}
		}
		ICollectionView filteredStrips = FilteredStrips;
		if (filteredStrips != null)
		{
			filteredStrips.Refresh();
		}
		vZsCAGJc2pJ();
		G0iCAbAeHpU();
	}

	private void FTxCAPkqOAs(MongBangStripModel akwrFHC4PUYRcdoe76H6_3)
	{
		if (akwrFHC4PUYRcdoe76H6_3 != null)
		{
			akwrFHC4PUYRcdoe76H6_3.PropertyChanged -= D1OCAJMR1fe;
			akwrFHC4PUYRcdoe76H6_3.PropertyChanged += D1OCAJMR1fe;
		}
	}

	private void uqlCARwXeEH(MongBangStripModel akwrFHC4PUYRcdoe76H6_3)
	{
		if (akwrFHC4PUYRcdoe76H6_3 != null)
		{
			akwrFHC4PUYRcdoe76H6_3.PropertyChanged -= D1OCAJMR1fe;
		}
	}

	private void D1OCAJMR1fe(object sender, PropertyChangedEventArgs e)
	{
		if (e == null)
		{
			return;
		}
		if (!(e.PropertyName == "IsChecked"))
		{
			if (e.PropertyName == "StripCount" || e.PropertyName == "StripMark")
			{
				G0iCAbAeHpU();
			}
			return;
		}
		if (!CROCp5ipgea)
		{
			CROCp5ipgea = true;
			try
			{
				bool flag = Strips.Count > 0 && Strips.All((MongBangStripModel s) => s?.IsChecked ?? false);
				if (HS4CpuRplCF != flag)
				{
					HS4CpuRplCF = flag;
					xrHCEcTLJ7U("ApplyToAllStrips");
				}
			}
			finally
			{
				CROCp5ipgea = false;
			}
		}
		G0iCAbAeHpU();
	}

	private void BokCADuqmtw(bool bool_27)
	{
		if (Strips == null || Strips.Count == 0)
		{
			return;
		}
		CROCp5ipgea = true;
		try
		{
			foreach (MongBangStripModel strip in Strips)
			{
				if (strip != null)
				{
					strip.IsChecked = bool_27;
				}
			}
			HS4CpuRplCF = bool_27;
			xrHCEcTLJ7U("ApplyToAllStrips");
		}
		finally
		{
			CROCp5ipgea = false;
		}
		G0iCAbAeHpU();
		StatusText = (bool_27 ? $"Đã tích chọn toàn bộ {Strips.Count} loại tuyến ({TotalFoundationCount} móng)." : "Đã bỏ tích chọn toàn bộ danh sách móng.");
	}

	private void G0iCAbAeHpU()
	{
		xrHCEcTLJ7U("CheckedStripsCount");
		xrHCEcTLJ7U("TotalFoundationCount");
		xrHCEcTLJ7U("SidebarHeaderCountText");
		xrHCEcTLJ7U("CheckedCountText");
		xrHCEcTLJ7U("BatchDeployViewButtonText");
		xrHCEcTLJ7U("BatchDeploySheetButtonText");
		xrHCEcTLJ7U("MultiSelectedCountText");
	}

	private string RbCCAvZTmtM()
	{
		int num = Enumerable.Count(Strips, (MongBangStripModel s) => s != null && s.StripCount > 1);
		int num2 = Enumerable.Count(Strips, (MongBangStripModel s) => s?.HasGeometryMismatchWarning ?? false);
		string text = ((num <= 0) ? string.Empty : $" Đã tự gộp {num} nhóm cùng tên.");
		string text2 = ((num2 > 0) ? $" Lưu ý: {num2} nhóm có móng lệch kích thước > 50mm." : string.Empty);
		return text + text2;
	}

	private bool KMyCABE8a8q(object object_2)
	{
		if (!(object_2 is MongBangStripModel mongBangStripModel))
		{
			return false;
		}
		if (!string.IsNullOrWhiteSpace(SearchText))
		{
			string value = SearchText.Trim();
			if ((mongBangStripModel.StripMark != null && mongBangStripModel.StripMark.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0) || (mongBangStripModel.AxisLabel != null && mongBangStripModel.AxisLabel.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0) || (mongBangStripModel.ElementName != null && mongBangStripModel.ElementName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				return true;
			}
			if (mongBangStripModel.LevelName == null)
			{
				return false;
			}
			return mongBangStripModel.LevelName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private void vZsCAGJc2pJ()
	{
		xrHCEcTLJ7U("CanMergeStrips");
		xrHCEcTLJ7U("CanSplitStrip");
		xrHCEcTLJ7U("MultiSelectedCountText");
		xrHCEcTLJ7U("CheckedStripsCount");
		xrHCEcTLJ7U("TotalFoundationCount");
		xrHCEcTLJ7U("SidebarHeaderCountText");
		xrHCEcTLJ7U("CheckedCountText");
		xrHCEcTLJ7U("BatchDeployViewButtonText");
		xrHCEcTLJ7U("BatchDeploySheetButtonText");
	}

	public void V99CAhGgyXQ(MongBangStripModel akwrFHC4PUYRcdoe76H6_3, bool bool_27)
	{
		if (akwrFHC4PUYRcdoe76H6_3 == null)
		{
			return;
		}
		if (bool_27)
		{
			if (!MultiSelectedStrips.Contains(akwrFHC4PUYRcdoe76H6_3))
			{
				MultiSelectedStrips.Add(akwrFHC4PUYRcdoe76H6_3);
			}
			else if (MultiSelectedStrips.Count > 1)
			{
				MultiSelectedStrips.Remove(akwrFHC4PUYRcdoe76H6_3);
			}
			vZsCAGJc2pJ();
			KIdCp3vJt21 = akwrFHC4PUYRcdoe76H6_3;
			xrHCEcTLJ7U("SelectedStrip");
			xrHCEcTLJ7U("HasSelectedStrip");
			xrHCEcTLJ7U("CanSplitStrip");
			Model = akwrFHC4PUYRcdoe76H6_3;
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
		}
		else
		{
			MultiSelectedStrips.Clear();
			MultiSelectedStrips.Add(akwrFHC4PUYRcdoe76H6_3);
			vZsCAGJc2pJ();
			SelectedStrip = akwrFHC4PUYRcdoe76H6_3;
		}
		StatusText = ((MultiSelectedStrips.Count > 1) ? $"Đang chọn {MultiSelectedStrips.Count} tuyến ({string.Join(", ", MultiSelectedStrips.Select((MongBangStripModel s) => s.StripMark))}). Có thể bấm 'Gộp tuyến'." : ("Đang chọn tuyến " + akwrFHC4PUYRcdoe76H6_3.DisplaySummary + "."));
	}

	public void psFCAwLdH0l(IList<MongBangStripModel> ilist_0, MongBangStripModel akwrFHC4PUYRcdoe76H6_3 = null)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return;
		}
		MultiSelectedStrips.Clear();
		foreach (MongBangStripModel item in ilist_0)
		{
			if (item != null && !MultiSelectedStrips.Contains(item))
			{
				MultiSelectedStrips.Add(item);
			}
		}
		vZsCAGJc2pJ();
		MongBangStripModel mongBangStripModel = akwrFHC4PUYRcdoe76H6_3 ?? MultiSelectedStrips.LastOrDefault();
		if (mongBangStripModel != null && KIdCp3vJt21 != mongBangStripModel)
		{
			KIdCp3vJt21 = mongBangStripModel;
			xrHCEcTLJ7U("SelectedStrip");
			xrHCEcTLJ7U("HasSelectedStrip");
			xrHCEcTLJ7U("CanSplitStrip");
			Model = mongBangStripModel;
		}
		HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
		if (ActiveWorkspaceTabIndex == 1 && SelectedStrip != null)
		{
			z6mCAYomB6f(bool_27: true);
		}
	}

	public void UpnCAQO611m(MongBangStripModel akwrFHC4PUYRcdoe76H6_3)
	{
		if (akwrFHC4PUYRcdoe76H6_3 != null)
		{
			MultiSelectedStrips.Clear();
			MultiSelectedStrips.Add(akwrFHC4PUYRcdoe76H6_3);
			vZsCAGJc2pJ();
			SelectedStrip = akwrFHC4PUYRcdoe76H6_3;
			ActiveWorkspaceTabIndex = 1;
			xrHCEcTLJ7U("IsScheduleWorkspaceActive");
		}
	}

	public void qhUCA65K7Sm(MongBangPlanColumn mongBangPlanColumn_0)
	{
		if (mongBangPlanColumn_0 != null && SelectedStrip != null)
		{
			bool flag = MongBangRevitHelper.JR5iHbw07rB(SelectedStrip, mongBangPlanColumn_0);
			GioCFWavvDs();
			xrHCEcTLJ7U("Model");
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: false);
			}
			StatusText = ((!flag) ? $"Đã gỡ gối cột '{mongBangPlanColumn_0.Name}' khỏi tuyến {SelectedStrip.StripMark}." : $"Đã thêm gối cột '{mongBangPlanColumn_0.Name}' vào tuyến {SelectedStrip.StripMark}.");
		}
	}

	public void c0ICArOiIFu(MongBangPlanColumn mongBangPlanColumn_0, bool bool_27)
	{
		if (mongBangPlanColumn_0 == null)
		{
			return;
		}
		if (bool_27)
		{
			int num = 0;
			qRwCd6JpgJ5 = true;
			try
			{
				if (PlanData?.Columns != null)
				{
					PlanData.Columns.Remove(mongBangPlanColumn_0);
					if (mongBangPlanColumn_0.ElementIdValue > 0L)
					{
						PlanData.Columns.RemoveAll((MongBangPlanColumn c) => c != null && c.ElementIdValue == mongBangPlanColumn_0.ElementIdValue);
					}
				}
				foreach (MongBangStripModel strip in Strips)
				{
					if (strip == null)
					{
						continue;
					}
					List<MongBangSupport> list = fGdCAXxpQMW(strip, mongBangPlanColumn_0);
					if (list.Count <= 0)
					{
						continue;
					}
					foreach (MongBangSupport item in list)
					{
						strip.Supports.Remove(item);
					}
					MongBangRevitHelper.ok9iHPr4isC(strip);
					num++;
				}
				if (PlanData != null)
				{
					mUsCANdSsa9(PlanData);
				}
				GioCFWavvDs();
			}
			finally
			{
				qRwCd6JpgJ5 = false;
			}
			mBFCYZ94g1C();
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1 && SelectedStrip != null)
			{
				z6mCAYomB6f(bool_27: false);
			}
			StatusText = $"Đã xóa cột '{mongBangPlanColumn_0.Name}' khỏi Mặt bằng (cập nhật {num} tuyến móng).";
		}
		else if (SelectedStrip != null)
		{
			int num2 = 0;
			qRwCd6JpgJ5 = true;
			try
			{
				if (mongBangPlanColumn_0.ElementIdValue > 0L)
				{
					if (SelectedStrip.ExcludedSupportIds == null)
					{
						SelectedStrip.ExcludedSupportIds = new HashSet<long>();
					}
					SelectedStrip.ExcludedSupportIds.Add(mongBangPlanColumn_0.ElementIdValue);
				}
				List<MongBangSupport> list2 = fGdCAXxpQMW(SelectedStrip, mongBangPlanColumn_0);
				foreach (MongBangSupport item2 in list2)
				{
					SelectedStrip.Supports.Remove(item2);
					num2++;
				}
				if (num2 > 0)
				{
					if (SelectedSupportItem != null && list2.Contains(SelectedSupportItem))
					{
						SelectedSupportItem = SelectedStrip.Supports.FirstOrDefault();
					}
					fOTCFSgcNwR();
					if (SelectedStrip.Status == MongBangStripStatus.Unconfigured)
					{
						SelectedStrip.Status = MongBangStripStatus.Configured2D;
					}
				}
			}
			finally
			{
				qRwCd6JpgJ5 = false;
			}
			mBFCYZ94g1C();
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: false);
			}
			StatusText = ((num2 > 0) ? $"Đã gỡ gối cột '{mongBangPlanColumn_0.Name}' khỏi tuyến {SelectedStrip.StripMark} (Còn {SelectedStrip.Supports.Count} gối)." : $"Đã đánh dấu loại trừ cột '{mongBangPlanColumn_0.Name}' khỏi tuyến {SelectedStrip.StripMark}.");
		}
		else
		{
			StatusText = "Hãy chọn 1 tuyến móng trước khi gỡ gối cột (hoặc giữ Shift+Click để xóa khỏi Mặt bằng).";
		}
	}

	private static List<MongBangSupport> fGdCAXxpQMW(MongBangStripModel akwrFHC4PUYRcdoe76H6_3, MongBangPlanColumn mongBangPlanColumn_0)
	{
		List<MongBangSupport> list = new List<MongBangSupport>();
		if (akwrFHC4PUYRcdoe76H6_3?.Supports == null || mongBangPlanColumn_0 == null)
		{
			return list;
		}
		foreach (MongBangSupport support in akwrFHC4PUYRcdoe76H6_3.Supports)
		{
			if (support != null)
			{
				bool num = mongBangPlanColumn_0.ElementIdValue > 0L && support.ElementIdValue == mongBangPlanColumn_0.ElementIdValue;
				bool num2 = !(Math.Abs(support.WorldX) <= 0.001) || Math.Abs(support.WorldY) > 0.001;
				double num3 = support.WorldX - mongBangPlanColumn_0.CenterXMm;
				double num4 = support.WorldY - mongBangPlanColumn_0.CenterYMm;
				if (num | (num2 && num3 * num3 + num4 * num4 <= 22500.0))
				{
					list.Add(support);
				}
			}
		}
		return list;
	}

	private void OSJCA019B4w(MongBangSupport mongBangSupport_1)
	{
		if (Model != null && mongBangSupport_1 != null)
		{
			if (Model.Supports == null || !Model.Supports.Contains(mongBangSupport_1))
			{
				return;
			}
			string value = ((!string.IsNullOrWhiteSpace(mongBangSupport_1.ElementName)) ? mongBangSupport_1.ElementName : "Gối");
			qRwCd6JpgJ5 = true;
			try
			{
				if (mongBangSupport_1.ElementIdValue > 0L)
				{
					if (Model.ExcludedSupportIds == null)
					{
						Model.ExcludedSupportIds = new HashSet<long>();
					}
					Model.ExcludedSupportIds.Add(mongBangSupport_1.ElementIdValue);
				}
				Model.Supports.Remove(mongBangSupport_1);
				if (SelectedSupportItem == mongBangSupport_1)
				{
					SelectedSupportItem = Model.Supports.FirstOrDefault();
				}
				fOTCFSgcNwR();
				if (Model.Status == MongBangStripStatus.Unconfigured)
				{
					Model.Status = MongBangStripStatus.Configured2D;
				}
			}
			finally
			{
				qRwCd6JpgJ5 = false;
			}
			mBFCYZ94g1C();
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: false);
			}
			StatusText = $"Đã xóa gối '{value}' khỏi tuyến {Model.StripMark} (Còn {Model.Supports.Count} gối, {Model.Spans.Count} nhịp).";
		}
		else
		{
			StatusText = "Hãy chọn 1 gối đỡ cần xóa trong danh sách.";
		}
	}

	private void hNxCA2DdYsg()
	{
		List<MongBangStripModel> list;
		if (MultiSelectedStrips.Count > 1)
		{
			list = MultiSelectedStrips.Where((MongBangStripModel s) => s != null).ToList();
		}
		else
		{
			list = (((SelectedStrip ?? ((Model != null && Model.Supports != null && Model.Supports.Count > 0) ? Model : null)) == null) ? new List<MongBangStripModel>() : new List<MongBangStripModel> { SelectedStrip ?? Model });
		}
		if (list.Count != 0)
		{
			int num = 0;
			qRwCd6JpgJ5 = true;
			try
			{
				foreach (MongBangStripModel item in list)
				{
					int num2 = MongBangRevitHelper.sbyiHv9r750(item, PlanData?.Columns);
					if (num2 > 0 && item.Status == MongBangStripStatus.Unconfigured)
					{
						item.Status = MongBangStripStatus.Configured2D;
					}
					num += num2;
				}
				GioCFWavvDs();
				if (SelectedSupportItem != null && Model?.Supports != null && !Model.Supports.Contains(SelectedSupportItem))
				{
					SelectedSupportItem = Model.Supports.FirstOrDefault();
				}
			}
			finally
			{
				qRwCd6JpgJ5 = false;
			}
			mBFCYZ94g1C();
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: false);
			}
			if (list.Count != 1)
			{
				StatusText = ((num > 0) ? $"Đã lọc bỏ {num} gối lệch tim trên {list.Count} tuyến móng." : $"Không có gối lệch tim nào cần lọc trên {list.Count} tuyến đã chọn.");
			}
			else
			{
				MongBangStripModel mongBangStripModel = list[0];
				StatusText = ((num <= 0) ? ("Tuyến " + mongBangStripModel.StripMark + " không có gối lệch tim cần lọc.") : $"Đã lọc bỏ {num} gối lệch tim khỏi tuyến {mongBangStripModel.StripMark} (Còn {mongBangStripModel.Supports.Count} gối).");
			}
		}
		else
		{
			StatusText = "Chưa có tuyến móng nào được chọn để lọc gối lệch tim.";
		}
	}

	private void KpgCAfXwJUy()
	{
		MongBangStripModel mongBangStripModel = SelectedStrip ?? ((Model == null || Model.Length <= 0.0) ? null : Model);
		if (mongBangStripModel != null)
		{
			qRwCd6JpgJ5 = true;
			try
			{
				MongBangRevitHelper.vRviHBWNMkx(mongBangStripModel, PlanData?.Columns, PlanData?.Grids);
				if (mongBangStripModel.Status == MongBangStripStatus.Unconfigured)
				{
					mongBangStripModel.Status = MongBangStripStatus.Configured2D;
				}
				GioCFWavvDs();
				SelectedSupportItem = mongBangStripModel.Supports?.FirstOrDefault();
			}
			finally
			{
				qRwCd6JpgJ5 = false;
			}
			mBFCYZ94g1C();
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: false);
			}
			StatusText = $"Đã khôi phục {mongBangStripModel.Supports.Count} gối tự động cho tuyến {mongBangStripModel.StripMark}.";
		}
		else
		{
			StatusText = "Chưa có tuyến móng nào được chọn để khôi phục gối.";
		}
	}

	private void UKHCAI5BKth()
	{
		if (SelectedStrip == null && Strips.Count > 0)
		{
			SelectedStrip = Strips[0];
		}
		if (SelectedStrip == null)
		{
			StatusText = "Chưa có tuyến móng nào. Hãy bấm 'Quét MB' hoặc 'Thêm Revit'.";
		}
		else
		{
			ActiveWorkspaceTabIndex = 1;
		}
	}

	private void c41CAyqClBO()
	{
		if (gWeCdGkNHSf == null || tI8Cdhi8rgT == null)
		{
			return;
		}
		MongBangExternalHandler mongBangExternalHandler2 = gWeCdGkNHSf;
		MongBangPlanData planData = PlanData;
		object obj;
		if (planData == null)
		{
			obj = null;
		}
		else
		{
			obj = planData.Columns;
			if (obj != null)
			{
				goto IL_0032;
			}
		}
		obj = new List<MongBangPlanColumn>();
		goto IL_0032;
		IL_0032:
		mongBangExternalHandler2.CachedPlanColumns = (List<MongBangPlanColumn>)obj;
		gWeCdGkNHSf.Action = MongBangRevitAction.PickFoundation;
		tI8Cdhi8rgT.Raise();
	}

	private void EdeCASZm1UH(MongBangStripModel akwrFHC4PUYRcdoe76H6_3, string string_18)
	{
		StatusText = string_18;
		if (akwrFHC4PUYRcdoe76H6_3 == null)
		{
			return;
		}
		MongBangStripModel mongBangStripModel = Strips.FirstOrDefault((MongBangStripModel s) => s.PrimaryHostId > 0L && s.PrimaryHostId == akwrFHC4PUYRcdoe76H6_3.PrimaryHostId);
		if (mongBangStripModel == null)
		{
			if (string.IsNullOrWhiteSpace(akwrFHC4PUYRcdoe76H6_3.StripMark) || Strips.Any((MongBangStripModel s) => string.Equals(s.StripMark, akwrFHC4PUYRcdoe76H6_3.StripMark, StringComparison.OrdinalIgnoreCase)))
			{
				akwrFHC4PUYRcdoe76H6_3.StripMark = $"MB{Strips.Count + 1}";
			}
			Strips.Add(akwrFHC4PUYRcdoe76H6_3);
			PlanData?.Strips?.Add(akwrFHC4PUYRcdoe76H6_3);
			MultiSelectedStrips.Clear();
			MultiSelectedStrips.Add(akwrFHC4PUYRcdoe76H6_3);
			vZsCAGJc2pJ();
			SelectedStrip = akwrFHC4PUYRcdoe76H6_3;
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: true);
		}
		else
		{
			SelectedStrip = mongBangStripModel;
		}
	}

	private void o5NCAWqvgmg()
	{
		if (MultiSelectedStrips.Count >= 2)
		{
			List<MongBangStripModel> list = MultiSelectedStrips.ToList();
			MongBangStripModel mongBangStripModel = MongBangRevitHelper.fCgiHRIM434(list, PlanData?.Columns);
			if (mongBangStripModel != null)
			{
				int num = Strips.IndexOf(list[0]);
				if (num < 0)
				{
					num = Strips.Count;
				}
				foreach (MongBangStripModel item in list)
				{
					Strips.Remove(item);
					PlanData?.Strips?.Remove(item);
				}
				num = Math.Max(0, Math.Min(Strips.Count, num));
				Strips.Insert(num, mongBangStripModel);
				if (PlanData?.Strips != null)
				{
					PlanData.Strips.Insert(Math.Min(PlanData.Strips.Count, num), mongBangStripModel);
				}
				MultiSelectedStrips.Clear();
				MultiSelectedStrips.Add(mongBangStripModel);
				vZsCAGJc2pJ();
				SelectedStrip = mongBangStripModel;
				HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
				StatusText = $"Đã gộp {list.Count} đoạn thành tuyến '{mongBangStripModel.StripMark}' (L={mongBangStripModel.Length:0} mm, {mongBangStripModel.Spans.Count} nhịp).";
			}
			else
			{
				StatusText = "Không thể gộp các tuyến đã chọn (kiểm tra phương trục và khoảng hở).";
			}
		}
		else
		{
			StatusText = "Hãy giữ Ctrl và Click chọn ít nhất 2 tuyến thẳng hàng trên Mặt bằng để gộp.";
		}
	}

	private void bsxCA8DmTs3()
	{
		MongBangStripModel selectedStrip = SelectedStrip;
		if (selectedStrip == null || selectedStrip.HostElementIds == null || selectedStrip.HostElementIds.Count <= 1)
		{
			StatusText = "Tuyến đang chọn chỉ gồm 1 cấu kiện đơn lẻ, không cần tách.";
		}
		else
		{
			if (tnKCdBYsqED == null)
			{
				return;
			}
			List<MongBangStripModel> list = MongBangRevitHelper.bePiHJHpM76(tnKCdBYsqED, selectedStrip, PlanData?.Columns);
			if (list == null || list.Count <= 1)
			{
				StatusText = "Không tách được các đoạn cấu kiện của tuyến này.";
				return;
			}
			int num = Strips.IndexOf(selectedStrip);
			if (num < 0)
			{
				num = Strips.Count;
			}
			Strips.Remove(selectedStrip);
			PlanData?.Strips?.Remove(selectedStrip);
			for (int i = 0; i < list.Count; i++)
			{
				Strips.Insert(num + i, list[i]);
				if (PlanData?.Strips != null)
				{
					PlanData.Strips.Insert(Math.Min(PlanData.Strips.Count, num + i), list[i]);
				}
			}
			MultiSelectedStrips.Clear();
			MultiSelectedStrips.Add(list[0]);
			vZsCAGJc2pJ();
			SelectedStrip = list[0];
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			StatusText = $"Đã tách thành {list.Count} đoạn móng riêng biệt.";
		}
	}

	private void V3GCA5Gnbb3()
	{
		MongBangStripModel mongBangStripModel = SelectedStrip ?? Model;
		if (mongBangStripModel != null)
		{
			qRwCd6JpgJ5 = true;
			try
			{
				MongBangRevitHelper.KdtiHD4AISS(mongBangStripModel);
				GioCFWavvDs();
				eNHCFKTd76C();
				mBFCYZ94g1C();
				xrHCEcTLJ7U("Model");
			}
			finally
			{
				qRwCd6JpgJ5 = false;
			}
			HMsCdW1peg0?.Invoke(PlanData, mongBangStripModel, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: false);
			}
			BDkCFm7tNjt();
			StatusText = $"Đã đảo chiều trục tuyến {mongBangStripModel.StripMark} (B1={mongBangStripModel.B1:0}, B2={mongBangStripModel.B2:0}, {mongBangStripModel.Supports.Count} gối).";
		}
	}

	public void J5NCAuV324B(Point point_0, Point point_1)
	{
		TitleBlockOption selectedTitleBlock = SelectedTitleBlock;
		if (selectedTitleBlock != null)
		{
			double num = ((CurrentShopPage != null && !(CurrentShopPage.FrameScale <= 1.0)) ? CurrentShopPage.FrameScale : 25.0);
			double num2 = ((selectedTitleBlock.OuterWidthMm <= 100.0) ? 420.0 : selectedTitleBlock.OuterWidthMm);
			double num3 = ((selectedTitleBlock.OuterHeightMm <= 100.0) ? 297.0 : selectedTitleBlock.OuterHeightMm);
			double num4 = Math.Max(0.0, Math.Min(num2, Math.Min(point_0.X, point_1.X) / num));
			double num5 = Math.Max(0.0, Math.Min(num2, Math.Max(point_0.X, point_1.X) / num));
			double num6 = Math.Max(0.0, Math.Min(num3, Math.Min(point_0.Y, point_1.Y) / num));
			double num7 = Math.Max(0.0, Math.Min(num3, Math.Max(point_0.Y, point_1.Y) / num));
			double num8 = num5 - num4;
			double num9 = num7 - num6;
			if (!(num8 >= 80.0) || num9 < 60.0)
			{
				StatusText = $"Vùng chọn quá nhỏ ({num8:0}×{num9:0} mm). Hãy chọn vùng tối thiểu 80×60 mm trên khung tên.";
				return;
			}
			selectedTitleBlock.PadLeftMm = Math.Round(num4, 1);
			selectedTitleBlock.PadRightMm = Math.Round(Math.Max(0.0, num2 - num5), 1);
			selectedTitleBlock.PadBottomMm = Math.Round(num6, 1);
			selectedTitleBlock.PadTopMm = Math.Round(Math.Max(0.0, num3 - num7), 1);
			selectedTitleBlock.HasCustomPickedRegion = true;
			vP3CpqhHg7t = false;
			xrHCEcTLJ7U("IsPickTitleBlockRegionMode");
			xrHCEcTLJ7U("PickRegionButtonText");
			xrHCEcTLJ7U("HasCustomPickedTitleBlockRegion");
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: true);
			}
			StatusText = $"Đã gán vùng bố trí khung tên ({num8:0}×{num9:0} mm | L={selectedTitleBlock.PadLeftMm:0}, R={selectedTitleBlock.PadRightMm:0}, T={selectedTitleBlock.PadTopMm:0}, B={selectedTitleBlock.PadBottomMm:0} mm).";
		}
		else
		{
			IsPickTitleBlockRegionMode = false;
		}
	}

	public void lSUCA1KB6c0()
	{
		if (vP3CpqhHg7t)
		{
			vP3CpqhHg7t = false;
			xrHCEcTLJ7U("IsPickTitleBlockRegionMode");
			xrHCEcTLJ7U("PickRegionButtonText");
			StatusText = "Đã hủy chọn vùng bố trí trên khung tên.";
		}
	}

	private void yQZCA7DooxT()
	{
		TitleBlockOption selectedTitleBlock = SelectedTitleBlock;
		if (selectedTitleBlock != null)
		{
			selectedTitleBlock.PadLeftMm = ((selectedTitleBlock.DefaultPadLeftMm <= 0.5) ? 22.0 : selectedTitleBlock.DefaultPadLeftMm);
			selectedTitleBlock.PadRightMm = ((selectedTitleBlock.DefaultPadRightMm <= 0.5) ? 58.0 : selectedTitleBlock.DefaultPadRightMm);
			selectedTitleBlock.PadBottomMm = ((selectedTitleBlock.DefaultPadBottomMm <= 0.5) ? 10.0 : selectedTitleBlock.DefaultPadBottomMm);
			selectedTitleBlock.PadTopMm = ((selectedTitleBlock.DefaultPadTopMm <= 0.5) ? 10.0 : selectedTitleBlock.DefaultPadTopMm);
			selectedTitleBlock.HasCustomPickedRegion = false;
			vP3CpqhHg7t = false;
			xrHCEcTLJ7U("IsPickTitleBlockRegionMode");
			xrHCEcTLJ7U("PickRegionButtonText");
			xrHCEcTLJ7U("HasCustomPickedTitleBlockRegion");
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: true);
			}
			StatusText = $"Đã khôi phục vùng bố trí mặc định của khung tên ({selectedTitleBlock.InnerWidthMm:0}×{selectedTitleBlock.InnerHeightMm:0} mm).";
		}
	}

	private void qLnCAOthCve()
	{
		if (gWeCdGkNHSf == null || tI8Cdhi8rgT == null)
		{
			ShouldPickColumns = true;
			DUACdOJESoS?.Invoke();
		}
		else if (SelectedStrip == null)
		{
			StatusText = "Hãy chọn 1 tuyến móng trước khi Pick cột.";
		}
		else
		{
			gWeCdGkNHSf.TargetStrip = SelectedStrip;
			gWeCdGkNHSf.Action = MongBangRevitAction.PickColumns;
			tI8Cdhi8rgT.Raise();
		}
	}

	private void GAKCAqZExg5(bool bool_27, string string_18)
	{
		StatusText = string_18;
		if (bool_27 && SelectedStrip != null)
		{
			GioCFWavvDs();
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: false);
			}
		}
	}

	private void jpnCAgSP8GW()
	{
		if (gWeCdGkNHSf == null || tI8Cdhi8rgT == null)
		{
			ShouldPickAxis = true;
			DUACdOJESoS?.Invoke();
			return;
		}
		MongBangExternalHandler mongBangExternalHandler2;
		object obj;
		if (SelectedStrip != null)
		{
			gWeCdGkNHSf.TargetStrip = SelectedStrip;
			mongBangExternalHandler2 = gWeCdGkNHSf;
			MongBangPlanData planData = PlanData;
			if (planData == null)
			{
				obj = null;
			}
			else
			{
				obj = planData.Columns;
				if (obj != null)
				{
					goto IL_0042;
				}
			}
			obj = new List<MongBangPlanColumn>();
			goto IL_0042;
		}
		StatusText = "Hãy chọn 1 tuyến móng trước khi Pick trục.";
		return;
		IL_0042:
		mongBangExternalHandler2.CachedPlanColumns = (List<MongBangPlanColumn>)obj;
		gWeCdGkNHSf.Action = MongBangRevitAction.PickManualAxis;
		tI8Cdhi8rgT.Raise();
	}

	private void IytCAaRShCB(bool bool_27, string string_18)
	{
		StatusText = string_18;
		if (bool_27 && SelectedStrip != null)
		{
			GioCFWavvDs();
			xrHCEcTLJ7U("GeneralSettingsSummary");
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: true);
			}
		}
	}

	private void bO5CAKNyufh()
	{
		if (Model != null)
		{
			MongBangRevitHelper.ok9iHPr4isC(Model);
			GioCFWavvDs();
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: false);
			}
			StatusText = $"Đã cập nhật lại {Model.Spans.Count} nhịp và gia cường mặc định cho {Model.StripMark}.";
		}
	}

	private void AoiCAE6f4wV()
	{
		if (gWeCdGkNHSf != null && tI8Cdhi8rgT != null)
		{
			List<MongBangStripModel> list = Strips.Where((MongBangStripModel s) => s?.IsChecked ?? false).ToList();
			List<MongBangStripModel> list2;
			if (list.Count <= 0)
			{
				if (MultiSelectedStrips.Count > 0)
				{
					list2 = MultiSelectedStrips.Where((MongBangStripModel s) => s != null).ToList();
				}
				else
				{
					list2 = ((SelectedStrip != null) ? new List<MongBangStripModel> { SelectedStrip } : new List<MongBangStripModel>());
				}
			}
			else
			{
				list2 = list;
			}
			if (list2.Count != 0)
			{
				gWeCdGkNHSf.TargetStrip = SelectedStrip ?? list2[0];
				gWeCdGkNHSf.BatchStrips = list2;
				gWeCdGkNHSf.Action = MongBangRevitAction.HighlightStripInRevit;
				tI8Cdhi8rgT.Raise();
			}
		}
	}

	private void Ho4CA4aUXXI()
	{
		if (SelectedStrip != null)
		{
			ce2CdQGGHfO = SelectedStrip;
			StatusText = "Đã copy cấu hình cốt thép & trình bày từ tuyến " + SelectedStrip.StripMark + ".";
		}
	}

	private void LtGCAoJPR9A()
	{
		if (ce2CdQGGHfO != null)
		{
			List<MongBangStripModel> list = Strips.Where((MongBangStripModel s) => s?.IsChecked ?? false).ToList();
			object obj;
			if (list.Count > 0)
			{
				obj = list;
			}
			else if (MultiSelectedStrips.Count > 0)
			{
				obj = MultiSelectedStrips.ToList();
			}
			else
			{
				obj = ((SelectedStrip != null) ? new List<MongBangStripModel> { SelectedStrip } : new List<MongBangStripModel>());
			}
			int num = 0;
			foreach (MongBangStripModel item in (List<MongBangStripModel>)obj)
			{
				if (item != null && item != ce2CdQGGHfO)
				{
					ce2CdQGGHfO.NgCC4GWmq2R(item);
					item.Status = MongBangStripStatus.Configured2D;
					num++;
				}
			}
			if (num <= 0)
			{
				StatusText = "Hãy tích chọn (hoặc chọn) các tuyến đích khác để dán cấu hình.";
				return;
			}
			LAXCF6UtsQi();
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: false);
			}
			BDkCFm7tNjt();
			StatusText = $"Đã dán cấu hình từ {ce2CdQGGHfO.StripMark} cho {num} tuyến được chọn.";
		}
		else
		{
			StatusText = "Chưa có dữ liệu Copy. Hãy chọn 1 tuyến mẫu và bấm Copy trước.";
		}
	}

	private void mo3CAkYn8b9()
	{
		if (Strips.Count <= 1)
		{
			StatusText = "Chỉ có 1 tuyến móng, không cần gộp giống.";
			return;
		}
		Dictionary<string, List<MongBangStripModel>> dictionary = new Dictionary<string, List<MongBangStripModel>>(StringComparer.OrdinalIgnoreCase);
		List<string> list = new List<string>();
		foreach (MongBangStripModel strip in Strips)
		{
			if (strip != null)
			{
				string text = MongBangRevitHelper.ofXiHxcmMlP(strip.StripMark);
				if (string.IsNullOrWhiteSpace(text))
				{
					text = "__ANON_" + Guid.NewGuid().ToString("N");
				}
				if (!dictionary.TryGetValue(text, out var value))
				{
					value = (dictionary[text] = new List<MongBangStripModel>());
					list.Add(text);
				}
				value.Add(strip);
			}
		}
		List<MongBangStripModel> list3 = new List<MongBangStripModel>();
		int num = 0;
		foreach (string item in list)
		{
			List<MongBangStripModel> list4 = dictionary[item];
			MongBangStripModel mongBangStripModel = ((SelectedStrip == null || !list4.Contains(SelectedStrip)) ? list4[0] : SelectedStrip);
			if (list4.Count > 1)
			{
				foreach (MongBangStripModel item2 in list4)
				{
					if (item2 != mongBangStripModel)
					{
						mongBangStripModel.W6LC4bJXIyg(item2);
					}
				}
				mongBangStripModel.Status = MongBangStripStatus.Configured2D;
				num++;
			}
			list3.Add(mongBangStripModel);
		}
		Dictionary<string, List<MongBangStripModel>> dictionary2 = new Dictionary<string, List<MongBangStripModel>>();
		List<string> list5 = new List<string>();
		foreach (MongBangStripModel item3 in list3)
		{
			if (item3 != null)
			{
				string text2 = yRvCAA756Z0(item3);
				if (!dictionary2.TryGetValue(text2, out var value2))
				{
					value2 = (dictionary2[text2] = new List<MongBangStripModel>());
					list5.Add(text2);
				}
				value2.Add(item3);
			}
		}
		List<MongBangStripModel> list7 = new List<MongBangStripModel>();
		int num2 = 0;
		foreach (string item4 in list5)
		{
			List<MongBangStripModel> list8 = dictionary2[item4];
			MongBangStripModel mongBangStripModel2 = ((SelectedStrip != null && list8.Contains(SelectedStrip)) ? SelectedStrip : list8[0]);
			if (list8.Count > 1)
			{
				foreach (MongBangStripModel item5 in list8)
				{
					if (item5 != mongBangStripModel2)
					{
						mongBangStripModel2.W6LC4bJXIyg(item5);
					}
				}
				mongBangStripModel2.Status = MongBangStripStatus.Configured2D;
				num2++;
			}
			list7.Add(mongBangStripModel2);
		}
		if (num != 0 || num2 != 0)
		{
			foreach (MongBangStripModel strip2 in Strips)
			{
				uqlCARwXeEH(strip2);
			}
			Strips.Clear();
			PlanData?.Strips?.Clear();
			foreach (MongBangStripModel item6 in list7)
			{
				FTxCAPkqOAs(item6);
				Strips.Add(item6);
				PlanData?.Strips?.Add(item6);
			}
			MultiSelectedStrips.Clear();
			MongBangStripModel mongBangStripModel3 = ((!list7.Contains(SelectedStrip)) ? list7.FirstOrDefault() : SelectedStrip);
			if (mongBangStripModel3 != null)
			{
				MultiSelectedStrips.Add(mongBangStripModel3);
			}
			vZsCAGJc2pJ();
			G0iCAbAeHpU();
			SelectedStrip = mongBangStripModel3;
			HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: false);
			}
			BDkCFm7tNjt();
			StatusText = $"Đã gộp {num} nhóm cùng tên + {num2} nhóm giống hình học -> còn {Strips.Count} loại tuyến ({TotalFoundationCount} móng).{RbCCAvZTmtM()}";
		}
		else
		{
			StatusText = "Không phát hiện tuyến móng nào trùng tên hoặc giống kích thước và nhịp để gộp.";
		}
	}

	private static string yRvCAA756Z0(MongBangStripModel akwrFHC4PUYRcdoe76H6_3)
	{
		string text = ((akwrFHC4PUYRcdoe76H6_3.Spans != null) ? string.Join(",", akwrFHC4PUYRcdoe76H6_3.Spans.Select((MongBangStirrupSpan sp) => Math.Round(sp.Length / 50.0) * 50.0)) : string.Empty);
		return string.Format(CultureInfo.InvariantCulture, "W{0:0}_BW{1:0}_H{2:0}_B1{3:0}_B2{4:0}_L{5:0}_S{6}_{7}", Math.Round(akwrFHC4PUYRcdoe76H6_3.Width / 10.0) * 10.0, Math.Round(akwrFHC4PUYRcdoe76H6_3.BeamWidth / 10.0) * 10.0, Math.Round(akwrFHC4PUYRcdoe76H6_3.TotalHeight / 10.0) * 10.0, Math.Round(akwrFHC4PUYRcdoe76H6_3.B1 / 10.0) * 10.0, Math.Round(akwrFHC4PUYRcdoe76H6_3.B2 / 10.0) * 10.0, Math.Round(akwrFHC4PUYRcdoe76H6_3.Length / 50.0) * 50.0, akwrFHC4PUYRcdoe76H6_3.Supports?.Count ?? 0, text);
	}

	private void abCCAF465ia()
	{
		if (Model == null || Strips.Count <= 1)
		{
			return;
		}
		int num = 0;
		foreach (MongBangStripModel strip in Strips)
		{
			if (strip != null && strip != Model)
			{
				Model.NgCC4GWmq2R(strip);
				strip.Status = MongBangStripStatus.Configured2D;
				num++;
			}
		}
		HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
		StatusText = $"Đã đồng bộ cấu hình cốt thép & trình bày từ {Model.StripMark} sang {num} tuyến còn lại.";
	}

	public void z6mCAYomB6f(bool bool_27)
	{
		if (qRwCd6JpgJ5 || L7gCdrvTUUc || Model == null)
		{
			return;
		}
		L7gCdrvTUUc = true;
		try
		{
			MongBangDetailSheet mongBangDetailSheet2 = (CurrentShopPage = bNdCAthCYAj(Model));
			xrHCEcTLJ7U("CurrentShopPage");
			fmXCAdC7qqq(mongBangDetailSheet2);
			JmTCd8Nsthv?.Invoke(mongBangDetailSheet2, bool_27);
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi dựng bản vẽ 2D: " + ex.Message;
		}
		finally
		{
			L7gCdrvTUUc = false;
		}
	}

	private void fmXCAdC7qqq(MongBangDetailSheet mongBangDetailSheet_1)
	{
		if (mongBangDetailSheet_1 == null)
		{
			SummaryKpiText = "Chưa có dữ liệu tính toán 2D";
			TakeoffSummaryText = "BT: 0.00 m3 | VK: 0.00 m2 | Thép: 0.0 kg (0.0 kg/m3)";
			return;
		}
		int value = mongBangDetailSheet_1.BbsItems?.Count ?? 0;
		SummaryKpiText = $"BT: {mongBangDetailSheet_1.TotalConcreteM3:0.00} m3 | Thép: {mongBangDetailSheet_1.TotalRebarKg:0.0} kg | HL: {mongBangDetailSheet_1.SteelRatioKgM3:0.0} kg/m3 | {value} mục | MCD 1:{mongBangDetailSheet_1.McdScale:0} / MCN 1:{mongBangDetailSheet_1.McnScale:0}";
		TakeoffSummaryText = $"BT: {mongBangDetailSheet_1.TotalConcreteM3:0.00} m3 | VK: {mongBangDetailSheet_1.TotalFormworkM2:0.00} m2 | Thép: {mongBangDetailSheet_1.TotalRebarKg:0.0} kg ({mongBangDetailSheet_1.SteelRatioKgM3:0.0} kg/m3)";
	}

	private List<MongBangDetailSheet> CPhCApGMaah(MongBangStripModel akwrFHC4PUYRcdoe76H6_3)
	{
		TitleBlockOption selectedTitleBlock = SelectedTitleBlock;
		double double_ = selectedTitleBlock?.OuterWidthMm ?? 420.0;
		double double_2 = selectedTitleBlock?.OuterHeightMm ?? 297.0;
		List<Tuple<double, double, double, double>> ilist_ = selectedTitleBlock?.PreviewLinesMm;
		double double_3 = ((selectedTitleBlock != null && !(selectedTitleBlock.PadLeftMm < 0.5)) ? selectedTitleBlock.PadLeftMm : 0.0);
		double double_4 = ((selectedTitleBlock != null && !(selectedTitleBlock.PadRightMm < 0.5)) ? selectedTitleBlock.PadRightMm : 0.0);
		double double_5 = ((selectedTitleBlock != null && !(selectedTitleBlock.PadTopMm < 0.5)) ? selectedTitleBlock.PadTopMm : 0.0);
		double double_6 = ((selectedTitleBlock != null && !(selectedTitleBlock.PadBottomMm < 0.5)) ? selectedTitleBlock.PadBottomMm : 0.0);
		return MongBangDetailBuilder.JuliLXGcGpc(akwrFHC4PUYRcdoe76H6_3, double_, double_2, ilist_, double_3, double_4, double_5, double_6);
	}

	private MongBangDetailSheet bNdCAthCYAj(MongBangStripModel akwrFHC4PUYRcdoe76H6_3)
	{
		TitleBlockOption selectedTitleBlock = SelectedTitleBlock;
		double double_ = selectedTitleBlock?.OuterWidthMm ?? 420.0;
		double double_2 = selectedTitleBlock?.OuterHeightMm ?? 297.0;
		List<Tuple<double, double, double, double>> ilist_ = selectedTitleBlock?.PreviewLinesMm;
		double double_3 = ((selectedTitleBlock != null && !(selectedTitleBlock.PadLeftMm < 0.5)) ? selectedTitleBlock.PadLeftMm : 0.0);
		double double_4 = ((selectedTitleBlock != null && !(selectedTitleBlock.PadRightMm < 0.5)) ? selectedTitleBlock.PadRightMm : 0.0);
		double double_5 = ((selectedTitleBlock == null || selectedTitleBlock.PadTopMm < 0.5) ? 0.0 : selectedTitleBlock.PadTopMm);
		double double_6 = ((selectedTitleBlock == null || selectedTitleBlock.PadBottomMm < 0.5) ? 0.0 : selectedTitleBlock.PadBottomMm);
		return MongBangDetailBuilder.MDaiL0lUBct(akwrFHC4PUYRcdoe76H6_3, double_, double_2, ilist_, double_3, double_4, double_5, double_6);
	}

	public void TuoCAzBWM9u(int int_2, double double_0)
	{
		if (Model == null || CurrentShopPage?.SectionCuts == null || CurrentShopPage.SectionCuts.Count == 0)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < CurrentShopPage.SectionCuts.Count; i++)
		{
			if (CurrentShopPage.SectionCuts[i] != null && CurrentShopPage.SectionCuts[i].CutIndex == int_2)
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			num = int_2 - 1;
		}
		if (num >= 0 && num < CurrentShopPage.SectionCuts.Count)
		{
			if (Model.CustomSectionCutStations == null)
			{
				Model.CustomSectionCutStations = new List<double>();
			}
			while (Model.CustomSectionCutStations.Count < CurrentShopPage.SectionCuts.Count)
			{
				int count = Model.CustomSectionCutStations.Count;
				Model.CustomSectionCutStations.Add(CurrentShopPage.SectionCuts[count].StationMm);
			}
			double num2 = Math.Max(0.0, Math.Min(Math.Max(100.0, Model.Length), Math.Round(double_0 / 50.0) * 50.0));
			if (!(Math.Abs(Model.CustomSectionCutStations[num] - num2) <= 1.0))
			{
				Model.CustomSectionCutStations[num] = num2;
				Model.SectionStation = num2;
				z6mCAYomB6f(bool_27: false);
			}
		}
	}

	public void a49CFVtYfLV(int int_2, Point point_0)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (Model != null && int_2 > 0)
		{
			if (Model.CustomTagOffsetsScene == null)
			{
				Model.CustomTagOffsetsScene = new Dictionary<int, Point>();
			}
			if (!Model.CustomTagOffsetsScene.TryGetValue(int_2, out var value))
			{
				value = new Point(0.0, 0.0);
			}
			Model.CustomTagOffsetsScene[int_2] = new Point(value.X + point_0.X, value.Y + point_0.Y);
			z6mCAYomB6f(bool_27: false);
		}
	}

	public void UVxCFnBSPEl(string string_18, double double_0, double double_1)
	{
		if (Model == null || string.IsNullOrEmpty(string_18))
		{
			return;
		}
		if (string.Equals(string_18, "MCD", StringComparison.OrdinalIgnoreCase))
		{
			Model.McdOffsetXScene += double_0;
			Model.McdOffsetYScene += double_1;
		}
		else if (!string.Equals(string_18, "MCN", StringComparison.OrdinalIgnoreCase))
		{
			if (string.Equals(string_18, "BOM", StringComparison.OrdinalIgnoreCase))
			{
				Model.ScheduleOffsetXScene += double_0;
				Model.ScheduleOffsetYScene += double_1;
			}
			else if (string.Equals(string_18, "EXPLODED", StringComparison.OrdinalIgnoreCase))
			{
				Model.ExplodedOffsetXScene += double_0;
				Model.ExplodedOffsetYScene += double_1;
			}
		}
		else
		{
			Model.McnRowOffsetXScene += double_0;
			Model.McnRowOffsetYScene += double_1;
		}
		z6mCAYomB6f(bool_27: false);
	}

	public void as4CFs65vyb(int int_2, int int_3)
	{
		if (Model != null)
		{
			Model.HasSingleLegStirrup = true;
			iMMCYni2t3q(int_2, int_3);
			z6mCAYomB6f(bool_27: false);
		}
	}

	private void McHCFHVrbiV()
	{
		if (Model != null)
		{
			Model.McdOffsetXScene = 0.0;
			Model.McdOffsetYScene = 0.0;
			Model.McnRowOffsetXScene = 0.0;
			Model.McnRowOffsetYScene = 0.0;
			Model.ScheduleOffsetXScene = 0.0;
			Model.ScheduleOffsetYScene = 0.0;
			Model.ExplodedOffsetXScene = 0.0;
			Model.ExplodedOffsetYScene = 0.0;
			Model.CustomTagOffsetsScene?.Clear();
			Model.CustomSectionCutStations?.Clear();
			z6mCAYomB6f(bool_27: true);
			StatusText = "Đã đặt lại vị trí các khối View, Tag và Vết cắt 1-1 cho " + Model.StripMark + ".";
		}
	}

	private void GjOCFUPQNlH()
	{
		if (gWeCdGkNHSf != null && tI8Cdhi8rgT != null)
		{
			gWeCdGkNHSf.Action = MongBangRevitAction.RefreshDocAssets;
			tI8Cdhi8rgT.Raise();
		}
	}

	private void KtBCFLI5suc(List<TitleBlockOption> list_5, List<MongBangViewTemplateOption> list_6)
	{
		qRwCd6JpgJ5 = true;
		try
		{
			d0UCA3QMYbY(list_5, list_6);
		}
		finally
		{
			qRwCd6JpgJ5 = false;
		}
		if (ActiveWorkspaceTabIndex == 1 && Model != null)
		{
			z6mCAYomB6f(bool_27: true);
		}
	}

	private List<MongBangStripModel> y8qCFCB8nCb()
	{
		if (!ApplyToAllStrips || Strips.Count <= 0)
		{
			List<MongBangStripModel> list = Strips.Where((MongBangStripModel s) => s?.IsChecked ?? false).ToList();
			if (list.Count <= 0)
			{
				if (SelectedStrip == null)
				{
					if (Model == null)
					{
						return new List<MongBangStripModel>();
					}
					return new List<MongBangStripModel> { Model };
				}
				return new List<MongBangStripModel> { SelectedStrip };
			}
			return list;
		}
		return Strips.Where((MongBangStripModel s) => s != null).ToList();
	}

	private void rfSCFiEFURQ()
	{
		try
		{
			List<MongBangStripModel> list = y8qCFCB8nCb();
			if (list.Count != 0)
			{
				Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
				{
					Title = "Xuất Bảng Thống Kê Cốt Thép Móng Băng (CSV)",
					Filter = "CSV (Excel UTF-8)|*.csv",
					FileName = ((list.Count != 1) ? "ThongKeThep_MongBang_TatCa.csv" : ("ThongKeThep_" + list[0].StripMark + ".csv"))
				};
				if (saveFileDialog.ShowDialog() == true)
				{
					List<MongBangDetailSheet> list2 = list.Select(bNdCAthCYAj).ToList();
					string value = MongBangDrawingExporter.cQCisRAXAXD(list2, saveFileDialog.FileName);
					StatusText = $"Đã xuất bảng thống kê cốt thép ({list2.Count} tuyến) -> {value}";
				}
			}
			else
			{
				StatusText = "Chưa có tuyến móng nào để xuất bảng thống kê thép.";
			}
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi xuất BBS CSV: " + ex.Message;
		}
	}

	private void Q0wCFe8aMiC()
	{
		try
		{
			List<MongBangStripModel> list = y8qCFCB8nCb();
			if (list.Count == 0)
			{
				StatusText = "Chưa có tuyến móng nào để xuất AutoCAD.";
				return;
			}
			List<MongBangDetailSheet> list2 = new List<MongBangDetailSheet>();
			List<Tuple<MongBangStripModel, MongBangDetailSheet>> list3 = new List<Tuple<MongBangStripModel, MongBangDetailSheet>>();
			foreach (MongBangStripModel item in list)
			{
				List<MongBangDetailSheet> list4 = CPhCApGMaah(item);
				if (list4.Count > 0)
				{
					list2.AddRange(list4);
					list3.Add(Tuple.Create(item, list4[0]));
				}
			}
			List<DrawingScene> ilist_ = null;
			if (IncludeCombinedScheduleInCad && list3.Count > 1)
			{
				List<RebarScheduleRowItem> list5 = new List<RebarScheduleRowItem>();
				foreach (Tuple<MongBangStripModel, MongBangDetailSheet> item2 in list3)
				{
					List<RebarScheduleRowItem> list6 = MongBangDrawingExporter.iAGinYI70KT(item2.Item1, item2.Item2);
					if (list6 != null && list6.Count > 0)
					{
						list5.AddRange(list6);
					}
				}
				if (list5.Count > 0)
				{
					double num = ((list2[0] != null) ? Math.Max(1.0, list2[0].FrameScale) : 25.0);
					double double_ = (list2[0]?.OuterWidthMm ?? 420.0) * num * 0.84;
					double double_2 = (list2[0]?.OuterHeightMm ?? 297.0) * num * 0.88;
					RebarScheduleRenderOptions yUQQUjscqjPVaXfUyni8_ = new RebarScheduleRenderOptions
					{
						IncludeDiameterSummary = true,
						IncludeBoqSummary = true,
						MergeComponentCells = true
					};
					ilist_ = RebarSchedule2DExporter.Y1hscwsaHPd(list5, yUQQUjscqjPVaXfUyni8_, num, double_, double_2, "BẢNG THỐNG KÊ TỔNG HỢP CỐT THÉP MÓNG BĂNG", "TỔNG CỘNG TOÀN BỘ MÓNG BĂNG");
				}
			}
			string string_ = ((list.Count != 1) ? $"MONG_BANG_{list.Count}_TUYEN" : list[0].StripMark);
			string statusText = MongBangDrawingExporter.X08isslebwG(list2, string_, ilist_);
			StatusText = statusText;
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi xuất AutoCAD: " + ex.Message;
		}
	}

	private void FUlCFlYlkdW(bool bool_27)
	{
		if (gWeCdGkNHSf == null || tI8Cdhi8rgT == null)
		{
			return;
		}
		List<MongBangStripModel> list = y8qCFCB8nCb();
		if (list.Count == 0)
		{
			StatusText = "Chưa có tuyến móng nào để xuất sang Revit.";
			return;
		}
		List<MongBangDetailSheet> list2 = list.SelectMany(CPhCApGMaah).ToList();
		TitleBlockOption selectedTitleBlock = SelectedTitleBlock;
		object obj;
		if (selectedTitleBlock == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedTitleBlock.TitleBlockSymbolId;
			if (obj != null)
			{
				goto IL_0028;
			}
		}
		obj = ElementId.InvalidElementId;
		goto IL_0028;
		IL_0028:
		ElementId titleBlockSymbolId = (ElementId)obj;
		ElementId preferSheetId = ((bool_27 && list2.Count == 1 && selectedTitleBlock != null && selectedTitleBlock.IsExistingSheet && selectedTitleBlock.TargetSheetId != null) ? selectedTitleBlock.TargetSheetId : ElementId.InvalidElementId);
		gWeCdGkNHSf.ConfigFolderPath = ConfigFolderPath ?? string.Empty;
		gWeCdGkNHSf.ExportPages = list2;
		MongBangExternalHandler mongBangExternalHandler2 = gWeCdGkNHSf;
		MongBangExportOptions mongBangExportOptions = new MongBangExportOptions
		{
			CreateSheet = bool_27,
			TitleBlockSymbolId = titleBlockSymbolId,
			PreferSheetId = preferSheetId
		};
		MongBangViewTemplateOption selectedDraftingViewTemplate = SelectedDraftingViewTemplate;
		object obj2;
		if (selectedDraftingViewTemplate != null)
		{
			obj2 = selectedDraftingViewTemplate.TemplateId;
			if (obj2 != null)
			{
				goto IL_00a0;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = ElementId.InvalidElementId;
		goto IL_00a0;
		IL_00a0:
		mongBangExportOptions.ViewTemplateId = (ElementId)obj2;
		mongBangExportOptions.OpenCreatedView = true;
		mongBangExportOptions.SheetNumberPrefix = "KC-MB-";
		mongBangExportOptions.ConfigFolderPath = ConfigFolderPath ?? string.Empty;
		mongBangExternalHandler2.ExportOptions = mongBangExportOptions;
		gWeCdGkNHSf.Action = MongBangRevitAction.ExportRevitDrafting;
		tI8Cdhi8rgT.Raise();
	}

	private void SphCFMhT4B6(List<DraftingSheetResult> list_5, string string_18)
	{
		StatusText = string_18;
		foreach (MongBangStripModel strip in Strips)
		{
			_ = strip;
			xrHCEcTLJ7U("SelectedStrip");
		}
		BDkCFm7tNjt();
		HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
	}

	private void Y0YCF9BKEsc()
	{
		if (kUxCzslDnT6 != null)
		{
			return;
		}
		kUxCzslDnT6 = new RebarScheduleViewModel("BẢNG THỐNG KÊ CỐT THÉP MÓNG BĂNG", "TỔNG CỘNG KHỐI LƯỢNG THÉP MÓNG BĂNG", "ThongKeThepMongBang_2D.xlsx");
		kUxCzslDnT6.RefreshFromDrawingRequested = () =>
		{
			eKwCFjkPrJX(bool_27: true);
		};
		kUxCzslDnT6.OverridesChanged = (IReadOnlyList<RebarScheduleRowItem> ireadOnlyList_0) =>
		{
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(ConfigFolderPath ?? string.Empty, tnKCdBYsqED, "MONG_BANG");
			object obj;
			if (ireadOnlyList_0 != null)
			{
				obj = (ireadOnlyList_0 as IList<RebarScheduleRowItem>) ?? ireadOnlyList_0.ToList();
			}
			else
			{
				IList<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
				obj = list;
			}
			IList<RebarScheduleRowItem> ilist_ = (IList<RebarScheduleRowItem>)obj;
			shopDomainSyncState.ScheduleOverrides = ShopDomainSyncService.PcesN29V71f(ilist_, shopDomainSyncState.ScheduleOverrides);
			ShopDomainSyncService.txQsNhpcOuh(ConfigFolderPath ?? string.Empty, tnKCdBYsqED, shopDomainSyncState);
		};
		kUxCzslDnT6.ResetOverridesRequested = () =>
		{
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(ConfigFolderPath ?? string.Empty, tnKCdBYsqED, "MONG_BANG");
			shopDomainSyncState.ScheduleOverrides?.Clear();
			ShopDomainSyncService.txQsNhpcOuh(ConfigFolderPath ?? string.Empty, tnKCdBYsqED, shopDomainSyncState);
			eKwCFjkPrJX(bool_27: false);
		};
		kUxCzslDnT6.ExportRevitScheduleRequested = (Window window_0, ScheduleExportRequest scheduleExportRequest_0) =>
		{
			X6nCFNISwTI(scheduleExportRequest_0);
		};
		kUxCzslDnT6.UpdateRevitScheduleSheetsRequested = (Window window_0) =>
		{
			MongBangScheduleManagerVM.ExportRevitScheduleDraftingCommand?.Execute(window_0);
		};
		kUxCzslDnT6.UpdateCadScheduleRequested = IPXCFxAIIXe;
	}

	private void IPXCFxAIIXe()
	{
		try
		{
			if (kUxCzslDnT6 == null)
			{
				eKwCFjkPrJX(bool_27: false);
			}
			RebarScheduleViewModel rebarScheduleViewModel = kUxCzslDnT6;
			if (rebarScheduleViewModel == null || rebarScheduleViewModel.AllRows == null || rebarScheduleViewModel.AllRows.Count == 0)
			{
				eKwCFjkPrJX(bool_27: true);
				rebarScheduleViewModel = kUxCzslDnT6;
			}
			if (rebarScheduleViewModel == null || rebarScheduleViewModel.AllRows == null || rebarScheduleViewModel.AllRows.Count == 0)
			{
				StatusText = "Chưa có dữ liệu bảng thống kê tổng hợp để xuất sang AutoCAD.";
				return;
			}
			HashSet<string> bO6RNDAuZgC = new HashSet<string>(from c in rebarScheduleViewModel.ComponentExportItems
				where c != null && c.IsChecked && !string.IsNullOrWhiteSpace(c.CompName)
				select c.CompName, StringComparer.OrdinalIgnoreCase);
			List<RebarScheduleRowItem> list = rebarScheduleViewModel.AllRows.Where((RebarScheduleRowItem r) =>
			{
				if (r == null || !r.IsSelected)
				{
					return false;
				}
				return bO6RNDAuZgC.Count == 0 || bO6RNDAuZgC.Contains(r.CompName ?? string.Empty);
			}).ToList();
			if (list.Count == 0)
			{
				StatusText = "Vui lòng tích chọn ít nhất 1 cấu kiện trong danh sách thống kê để xuất AutoCAD.";
				return;
			}
			double num = ((CurrentShopPage != null && !(CurrentShopPage.FrameScale <= 1.0)) ? CurrentShopPage.FrameScale : 35.0);
			double num2 = SelectedTitleBlock?.OuterWidthMm ?? 420.0;
			double num3 = SelectedTitleBlock?.OuterHeightMm ?? 297.0;
			double double_ = num2 * num * 0.88;
			double double_2 = num3 * num * 0.88;
			RebarScheduleRenderOptions yUQQUjscqjPVaXfUyni8_ = new RebarScheduleRenderOptions
			{
				IncludeDiameterSummary = rebarScheduleViewModel.IncludeDiameterSummary,
				IncludeBoqSummary = rebarScheduleViewModel.IncludeBoqSummary,
				MergeComponentCells = rebarScheduleViewModel.MergeComponentCells,
				IncludeHooks = rebarScheduleViewModel.IncludeHooks
			};
			string string_ = ((!string.IsNullOrWhiteSpace(rebarScheduleViewModel.SheetTitle)) ? rebarScheduleViewModel.SheetTitle.Trim() : "BẢNG THỐNG KÊ TỔNG HỢP CỐT THÉP MÓNG BĂNG");
			string statusText = MongBangDrawingExporter.R4aisHs3kd3(RebarSchedule2DExporter.Y1hscwsaHPd(list, yUQQUjscqjPVaXfUyni8_, num, double_, double_2, string_, "TỔNG CỘNG KHỐI LƯỢNG THÉP MÓNG BĂNG"), num, "TONG_HOP_TK_MONG_BANG", num2, num3);
			StatusText = statusText;
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi xuất bảng thống kê tổng hợp sang AutoCAD: " + ex.Message;
		}
	}

	public void BDkCFm7tNjt()
	{
		if (kUxCzslDnT6 != null)
		{
			eKwCFjkPrJX(bool_27: false);
		}
	}

	public void eKwCFjkPrJX(bool bool_27)
	{
		try
		{
			Y0YCF9BKEsc();
			List<MongBangStripModel> list;
			if (Strips != null && Strips.Count > 0)
			{
				list = Strips.Where((MongBangStripModel s) => s != null).ToList();
			}
			else if (SelectedStrip != null)
			{
				list = new List<MongBangStripModel> { SelectedStrip };
			}
			else
			{
				list = ((Model != null) ? new List<MongBangStripModel> { Model } : new List<MongBangStripModel>());
			}
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(ConfigFolderPath ?? string.Empty, tnKCdBYsqED, "MONG_BANG");
			List<RebarScheduleRowItem> list2 = new List<RebarScheduleRowItem>();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			int num4 = 0;
			foreach (MongBangStripModel item in list)
			{
				MongBangDetailSheet mongBangDetailSheet2 = bNdCAthCYAj(item);
				if (mongBangDetailSheet2 != null)
				{
					num += mongBangDetailSheet2.TotalConcreteM3;
					num2 += mongBangDetailSheet2.TotalFormworkM2;
					num3 += mongBangDetailSheet2.TotalRebarKg;
					num4 += Math.Max(1, item.StripCount);
					string text = ShopDrawingNamingHelper.WOFsN9rLANE(string.IsNullOrWhiteSpace(item.StripMark) ? (item.ElementName ?? "MB1") : item.StripMark, "MB1");
					string text2 = ((item.PrimaryHostId <= 0L) ? ("MARK:" + text) : $"HOST:{item.PrimaryHostId}");
					hashSet.Add(text2);
					hashSet.Add(text);
					List<RebarScheduleRowItem> list3 = MongBangDrawingExporter.iAGinYI70KT(item, mongBangDetailSheet2);
					if (list3.Count > 0)
					{
						list2.AddRange(list3);
						ShopDomainSyncService.mSEsN7Lfwu8(shopDomainSyncState, text2, text, "MÓNG BĂNG", Math.Max(1, item.StripCount), list3);
					}
				}
			}
			double value = ((num <= 1E-06) ? 0.0 : (num3 / num));
			AllStripsTakeoffSummaryText = $"Tổng toàn bộ: {list.Count} loại tuyến ({num4} móng)  |  BT: {num:0.00} m³  |  VK: {num2:0.00} m²  |  Thép: {num3:0.0} kg  |  Hàm lượng TB: {value:0.0} kg/m³";
			List<RebarScheduleRowItem> list4 = ShopDomainSyncService.bxwsNOIqdXy(shopDomainSyncState, hashSet);
			if (list4.Count > 0)
			{
				list2.AddRange(list4);
			}
			ShopDomainSyncService.AG6sN0MK9ei(list2, shopDomainSyncState.ScheduleOverrides);
			foreach (RebarScheduleRowItem item2 in list2)
			{
				if (item2 != null)
				{
					item2.IsLoading = false;
				}
			}
			ShopDomainSyncService.txQsNhpcOuh(ConfigFolderPath ?? string.Empty, tnKCdBYsqED, shopDomainSyncState);
			kUxCzslDnT6.Y4gsTtxB1Hs(list2, "BẢNG THỐNG KÊ CỐT THÉP MÓNG BĂNG", "TỔNG CỘNG KHỐI LƯỢNG THÉP MÓNG BĂNG", "ThongKeThepMongBang_2D.xlsx");
			if (bool_27 && list2.Count == 0)
			{
				StatusText = "Chưa có dữ liệu thống kê thép móng băng.";
			}
		}
		catch (Exception ex)
		{
			if (bool_27)
			{
				StatusText = "Lỗi nạp thống kê móng băng: " + ex.Message;
			}
		}
	}

	private void X6nCFNISwTI(ScheduleExportRequest scheduleExportRequest_0)
	{
		if (gWeCdGkNHSf == null || tI8Cdhi8rgT == null || scheduleExportRequest_0 == null)
		{
			return;
		}
		if (scheduleExportRequest_0.Rows == null || scheduleExportRequest_0.Rows.Count == 0)
		{
			eKwCFjkPrJX(bool_27: false);
			scheduleExportRequest_0.Rows = MongBangScheduleManagerVM.AllRows.ToList();
			if (scheduleExportRequest_0.CheckedComponentNames == null || scheduleExportRequest_0.CheckedComponentNames.Count == 0)
			{
				scheduleExportRequest_0.CheckedComponentNames = (from c in MongBangScheduleManagerVM.ComponentExportItems
					where c != null && c.IsChecked && !string.IsNullOrWhiteSpace(c.CompName)
					select c.CompName).ToList();
			}
		}
		TitleBlockOption selectedTitleBlock = SelectedTitleBlock;
		object obj;
		if (selectedTitleBlock != null)
		{
			obj = selectedTitleBlock.TitleBlockSymbolId;
			if (obj != null)
			{
				goto IL_017a;
			}
		}
		else
		{
			obj = null;
		}
		obj = ElementId.InvalidElementId;
		goto IL_017a;
		IL_00db:
		MongBangExportOptions mongBangExportOptions;
		object obj2;
		mongBangExportOptions.ViewTemplateId = (ElementId)obj2;
		mongBangExportOptions.OpenCreatedView = true;
		mongBangExportOptions.SheetNumberPrefix = "KC-TKT-MB-";
		mongBangExportOptions.ConfigFolderPath = ConfigFolderPath ?? string.Empty;
		MongBangExternalHandler mongBangExternalHandler2;
		mongBangExternalHandler2.ExportOptions = mongBangExportOptions;
		gWeCdGkNHSf.Action = MongBangRevitAction.ExportRevitSchedule;
		tI8Cdhi8rgT.Raise();
		return;
		IL_017a:
		ElementId titleBlockSymbolId = (ElementId)obj;
		ElementId preferSheetId = ((selectedTitleBlock != null && selectedTitleBlock.IsExistingSheet && selectedTitleBlock.TargetSheetId != null) ? selectedTitleBlock.TargetSheetId : ElementId.InvalidElementId);
		gWeCdGkNHSf.ConfigFolderPath = ConfigFolderPath ?? string.Empty;
		gWeCdGkNHSf.TargetStrip = SelectedStrip ?? Model;
		gWeCdGkNHSf.BatchStrips = Strips.Where((MongBangStripModel s) => s != null).ToList();
		gWeCdGkNHSf.SelectedScheduleTitleBlock = selectedTitleBlock;
		gWeCdGkNHSf.ScheduleExportRequest = scheduleExportRequest_0;
		mongBangExternalHandler2 = gWeCdGkNHSf;
		mongBangExportOptions = new MongBangExportOptions
		{
			CreateSheet = scheduleExportRequest_0.PlaceOnSheet,
			TitleBlockSymbolId = titleBlockSymbolId,
			PreferSheetId = preferSheetId
		};
		MongBangViewTemplateOption selectedDraftingViewTemplate = SelectedDraftingViewTemplate;
		if (selectedDraftingViewTemplate == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedDraftingViewTemplate.TemplateId;
			if (obj2 != null)
			{
				goto IL_00db;
			}
		}
		obj2 = ElementId.InvalidElementId;
		goto IL_00db;
	}

	private void R3WCFc0v9II(DraftingExportResult draftingExportResult_0, string string_18)
	{
		if (!string.IsNullOrEmpty(string_18))
		{
			StatusText = string_18;
		}
	}

	private void I3OCFTchM0Q()
	{
		List<MongBangStripModel> list = y8qCFCB8nCb();
		if (list.Count == 0)
		{
			StatusText = "Chưa có tuyến móng nào để vẽ thép 3D.";
			return;
		}
		i3dCYxbRs6F(bool_27: true);
		if (gWeCdGkNHSf == null || tI8Cdhi8rgT == null)
		{
			S6OCF0dgt1b(null);
			return;
		}
		List<MongBangStripModel> list2 = list.Where((MongBangStripModel t) => t != null && t.tuqC4DusyI6().Count > 0).ToList();
		if (list2.Count == 0)
		{
			StatusText = "Không tìm thấy đối tượng Host 3D Revit hợp lệ cho các tuyến đã chọn.";
			return;
		}
		gWeCdGkNHSf.TargetStrip = SelectedStrip;
		gWeCdGkNHSf.BatchStrips = list2;
		gWeCdGkNHSf.Action = MongBangRevitAction.GenerateRebar3D;
		tI8Cdhi8rgT.Raise();
	}

	private void rtuCF3Zgtcv(List<MongBangStripModel> list_5, int int_2, string string_18)
	{
		StatusText = string_18;
		HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
	}

	private void WXxCFZgSDjZ()
	{
		XatCd1A8K7e?.Invoke();
		DUACdOJESoS?.Invoke();
	}

	private void Qn8CFPBdnvw(MongBangStripModel akwrFHC4PUYRcdoe76H6_3)
	{
		if (akwrFHC4PUYRcdoe76H6_3 == null)
		{
			return;
		}
		akwrFHC4PUYRcdoe76H6_3.PropertyChanged += i1mCFbcmO5k;
		ftGCFJUt3dV(akwrFHC4PUYRcdoe76H6_3.SpreadingLow);
		ftGCFJUt3dV(akwrFHC4PUYRcdoe76H6_3.SpreadingHigh);
		ftGCFJUt3dV(akwrFHC4PUYRcdoe76H6_3.MainTop);
		ftGCFJUt3dV(akwrFHC4PUYRcdoe76H6_3.MainTopLayer2);
		ftGCFJUt3dV(akwrFHC4PUYRcdoe76H6_3.MainBottom);
		ftGCFJUt3dV(akwrFHC4PUYRcdoe76H6_3.MainBottomLayer2);
		ftGCFJUt3dV(akwrFHC4PUYRcdoe76H6_3.MainStirrup);
		ftGCFJUt3dV(akwrFHC4PUYRcdoe76H6_3.SideBar);
		ftGCFJUt3dV(akwrFHC4PUYRcdoe76H6_3.SideTie);
		ftGCFJUt3dV(akwrFHC4PUYRcdoe76H6_3.SingleLegStirrup);
		akwrFHC4PUYRcdoe76H6_3.MainTopExtraList.CollectionChanged += c2UCFhZPHFV;
		akwrFHC4PUYRcdoe76H6_3.MainBottomExtraList.CollectionChanged += c2UCFhZPHFV;
		akwrFHC4PUYRcdoe76H6_3.Spans.CollectionChanged += c2UCFhZPHFV;
		akwrFHC4PUYRcdoe76H6_3.Supports.CollectionChanged += ftkCFw3Xmsd;
		foreach (MongBangExtraRebar mainTopExtra in akwrFHC4PUYRcdoe76H6_3.MainTopExtraList)
		{
			mainTopExtra.PropertyChanged += yktCFBi2acd;
		}
		foreach (MongBangExtraRebar mainBottomExtra in akwrFHC4PUYRcdoe76H6_3.MainBottomExtraList)
		{
			mainBottomExtra.PropertyChanged += yktCFBi2acd;
		}
		foreach (MongBangStirrupSpan span in akwrFHC4PUYRcdoe76H6_3.Spans)
		{
			span.PropertyChanged += yktCFBi2acd;
		}
		foreach (MongBangSupport support in akwrFHC4PUYRcdoe76H6_3.Supports)
		{
			support.PropertyChanged += bCWCFGjsnS9;
		}
	}

	private void rk6CFRDkWZo(MongBangStripModel akwrFHC4PUYRcdoe76H6_3)
	{
		if (akwrFHC4PUYRcdoe76H6_3 == null)
		{
			return;
		}
		akwrFHC4PUYRcdoe76H6_3.PropertyChanged -= i1mCFbcmO5k;
		yjACFDwj9a9(akwrFHC4PUYRcdoe76H6_3.SpreadingLow);
		yjACFDwj9a9(akwrFHC4PUYRcdoe76H6_3.SpreadingHigh);
		yjACFDwj9a9(akwrFHC4PUYRcdoe76H6_3.MainTop);
		yjACFDwj9a9(akwrFHC4PUYRcdoe76H6_3.MainTopLayer2);
		yjACFDwj9a9(akwrFHC4PUYRcdoe76H6_3.MainBottom);
		yjACFDwj9a9(akwrFHC4PUYRcdoe76H6_3.MainBottomLayer2);
		yjACFDwj9a9(akwrFHC4PUYRcdoe76H6_3.MainStirrup);
		yjACFDwj9a9(akwrFHC4PUYRcdoe76H6_3.SideBar);
		yjACFDwj9a9(akwrFHC4PUYRcdoe76H6_3.SideTie);
		yjACFDwj9a9(akwrFHC4PUYRcdoe76H6_3.SingleLegStirrup);
		akwrFHC4PUYRcdoe76H6_3.MainTopExtraList.CollectionChanged -= c2UCFhZPHFV;
		akwrFHC4PUYRcdoe76H6_3.MainBottomExtraList.CollectionChanged -= c2UCFhZPHFV;
		akwrFHC4PUYRcdoe76H6_3.Spans.CollectionChanged -= c2UCFhZPHFV;
		akwrFHC4PUYRcdoe76H6_3.Supports.CollectionChanged -= ftkCFw3Xmsd;
		foreach (MongBangExtraRebar mainTopExtra in akwrFHC4PUYRcdoe76H6_3.MainTopExtraList)
		{
			mainTopExtra.PropertyChanged -= yktCFBi2acd;
		}
		foreach (MongBangExtraRebar mainBottomExtra in akwrFHC4PUYRcdoe76H6_3.MainBottomExtraList)
		{
			mainBottomExtra.PropertyChanged -= yktCFBi2acd;
		}
		foreach (MongBangStirrupSpan span in akwrFHC4PUYRcdoe76H6_3.Spans)
		{
			span.PropertyChanged -= yktCFBi2acd;
		}
		foreach (MongBangSupport support in akwrFHC4PUYRcdoe76H6_3.Supports)
		{
			support.PropertyChanged -= bCWCFGjsnS9;
		}
	}

	private void ftGCFJUt3dV(INotifyPropertyChanged inotifyPropertyChanged_0)
	{
		if (inotifyPropertyChanged_0 != null)
		{
			inotifyPropertyChanged_0.PropertyChanged += bdrCFv3AHuX;
		}
	}

	private void yjACFDwj9a9(INotifyPropertyChanged inotifyPropertyChanged_0)
	{
		if (inotifyPropertyChanged_0 != null)
		{
			inotifyPropertyChanged_0.PropertyChanged -= bdrCFv3AHuX;
		}
	}

	private void i1mCFbcmO5k(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Status" || e.PropertyName == "StatusLabel" || e.PropertyName == "DisplaySummary" || e.PropertyName == "SectionTitle" || e.PropertyName == "HasTopElevation")
		{
			return;
		}
		if (e.PropertyName == "Length" || e.PropertyName == "Cover" || e.PropertyName == "Width" || e.PropertyName == "Height" || e.PropertyName == "H1" || e.PropertyName == "H2" || e.PropertyName == "H3")
		{
			xrHCEcTLJ7U("GeneralSettingsSummary");
		}
		if (!qRwCd6JpgJ5 && e.PropertyName == "Length" && Model != null && Model.Length >= 300.0)
		{
			double num = Model.EndWorldXMm - Model.StartWorldXMm;
			double num2 = Model.EndWorldYMm - Model.StartWorldYMm;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			if (num3 > 10.0 && Math.Abs(num3 - Model.Length) > 1.0)
			{
				qRwCd6JpgJ5 = true;
				try
				{
					Model.EndWorldXMm = Math.Round(Model.StartWorldXMm + num / num3 * Model.Length, 1);
					Model.EndWorldYMm = Math.Round(Model.StartWorldYMm + num2 / num3 * Model.Length, 1);
					Model.EffectiveStart = 0.0;
					Model.EffectiveEnd = Model.Length;
					vpgCA9971Re(Model);
					if (PlanData != null)
					{
						mUsCANdSsa9(PlanData);
					}
				}
				finally
				{
					qRwCd6JpgJ5 = false;
				}
				HMsCdW1peg0?.Invoke(PlanData, SelectedStrip, MultiSelectedStrips, arg4: false);
			}
		}
		if (e.PropertyName == "StripMark" || e.PropertyName == "ElementName")
		{
			xrHCEcTLJ7U("WindowTitle");
		}
		if (e.PropertyName == "UseClosedStirrup")
		{
			xrHCEcTLJ7U("IsClosedStirrupType");
			xrHCEcTLJ7U("IsOpenCStirrupType");
			xrHCEcTLJ7U("AvailableSingleStirrupHookTypes");
			tjcCYHRSrGl();
		}
		if (e.PropertyName == "SectionCutMode")
		{
			Model?.CustomSectionCutStations?.Clear();
		}
		if (e.PropertyName == "ShowExplodedBars")
		{
			xrHCEcTLJ7U("ShowExplodedBars");
		}
		if (e.PropertyName == "ShowLinkArrows")
		{
			xrHCEcTLJ7U("ShowLinkArrows");
		}
		if ((e.PropertyName == "IsMainTopExtraEnabled" || e.PropertyName == "IsMainBottomExtraEnabled") && !pxxCdIuNShJ)
		{
			eNHCFKTd76C();
		}
		if (e.PropertyName == "SingleStirrupPairString")
		{
			SingleStirrupPairs.Clear();
			if (Model?.SingleStirrupPairs != null)
			{
				foreach (int[] singleStirrupPair in Model.SingleStirrupPairs)
				{
					SingleStirrupPairs.Add(singleStirrupPair);
				}
			}
			xrHCEcTLJ7U("SingleStirrupPairs");
		}
		ItOCFQiImDV();
		mBFCYZ94g1C();
		j3ACd7SyRdb?.Invoke();
	}

	private void bdrCFv3AHuX(object sender, PropertyChangedEventArgs e)
	{
		if (!NcWCdyfZotG)
		{
			ILBCF10UMOS();
		}
		ItOCFQiImDV();
		mBFCYZ94g1C();
		j3ACd7SyRdb?.Invoke();
	}

	private void yktCFBi2acd(object sender, PropertyChangedEventArgs e)
	{
		if (!pxxCdIuNShJ)
		{
			eNHCFKTd76C();
		}
		ItOCFQiImDV();
		mBFCYZ94g1C();
		j3ACd7SyRdb?.Invoke();
	}

	private void bCWCFGjsnS9(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsActive" || e.PropertyName == "Station" || e.PropertyName == "Width")
		{
			if (!pxxCdIuNShJ)
			{
				eNHCFKTd76C();
			}
			ItOCFQiImDV();
			j3ACd7SyRdb?.Invoke();
		}
	}

	private void c2UCFhZPHFV(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (INotifyPropertyChanged newItem in e.NewItems)
			{
				newItem.PropertyChanged += yktCFBi2acd;
			}
		}
		if (e.OldItems != null)
		{
			foreach (INotifyPropertyChanged oldItem in e.OldItems)
			{
				oldItem.PropertyChanged -= yktCFBi2acd;
			}
		}
		if (!pxxCdIuNShJ)
		{
			eNHCFKTd76C();
		}
		ItOCFQiImDV();
		mBFCYZ94g1C();
		j3ACd7SyRdb?.Invoke();
	}

	private void ftkCFw3Xmsd(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (INotifyPropertyChanged newItem in e.NewItems)
			{
				newItem.PropertyChanged += bCWCFGjsnS9;
			}
		}
		if (e.OldItems != null)
		{
			foreach (INotifyPropertyChanged oldItem in e.OldItems)
			{
				oldItem.PropertyChanged -= bCWCFGjsnS9;
			}
		}
		GioCFWavvDs();
		ItOCFQiImDV();
		j3ACd7SyRdb?.Invoke();
	}

	private void ItOCFQiImDV()
	{
		if (T9fCdfhGREe || qRwCd6JpgJ5 || L7gCdrvTUUc || Model == null)
		{
			return;
		}
		T9fCdfhGREe = true;
		try
		{
			if (Model.Status == MongBangStripStatus.Unconfigured)
			{
				Model.Status = MongBangStripStatus.Configured2D;
			}
		}
		finally
		{
			T9fCdfhGREe = false;
		}
	}

	private void LAXCF6UtsQi()
	{
		if (Model == null)
		{
			return;
		}
		wr0CdX9AnWM = true;
		try
		{
			string text = ((Model.McdScale > 1.0) ? $"TL 1:{Model.McdScale:0}" : "Auto Fit");
			if (!ScaleOptions.Contains(text))
			{
				ScaleOptions.Add(text);
			}
			SelectedScale = text;
			string text2 = ((Model.McnScale > 1.0) ? $"TL 1:{Model.McnScale:0}" : "Auto Fit");
			if (!McnScaleOptions.Contains(text2))
			{
				McnScaleOptions.Add(text2);
			}
			SelectedMcnScale = text2;
		}
		finally
		{
			wr0CdX9AnWM = false;
		}
		SingleStirrupPairs.Clear();
		if (Model.SingleStirrupPairs != null)
		{
			foreach (int[] singleStirrupPair in Model.SingleStirrupPairs)
			{
				SingleStirrupPairs.Add(singleStirrupPair);
			}
		}
		xrHCEcTLJ7U("SingleStirrupPairs");
		GioCFWavvDs();
		ILBCF10UMOS();
		tjcCYHRSrGl();
		mBFCYZ94g1C();
		YZtCppqqqRU = ((Model.Supports != null) ? Model.Supports.FirstOrDefault() : null);
		xrHCEcTLJ7U("SelectedSupportItem");
		xrHCEcTLJ7U("WindowTitle");
		xrHCEcTLJ7U("GeneralSettingsSummary");
		xrHCEcTLJ7U("MainAndClosedStirrupHook");
		xrHCEcTLJ7U("GeneralCHook");
		xrHCEcTLJ7U("IsClosedStirrupType");
		xrHCEcTLJ7U("IsOpenCStirrupType");
		xrHCEcTLJ7U("AvailableSingleStirrupHookTypes");
		xrHCEcTLJ7U("ShowExplodedBars");
		xrHCEcTLJ7U("ShowLinkArrows");
	}

	private static double KEDCFr3r8PX(string string_18)
	{
		if (!string.IsNullOrWhiteSpace(string_18) && string_18.IndexOf("Auto", StringComparison.OrdinalIgnoreCase) < 0)
		{
			int num = string_18.IndexOf(':');
			if (num < 0 || !double.TryParse(string_18.Substring(num + 1).Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				return 0.0;
			}
			return result;
		}
		return 0.0;
	}

	private void z24CFXXiavo()
	{
		HookTypes.Clear();
		StirrupHookTypes.Clear();
		StandardHookTypes.Clear();
		if (tnKCdBYsqED == null)
		{
			return;
		}
		foreach (RebarHookType item in (from RebarHookType h in new FilteredElementCollector(tnKCdBYsqED).OfClass(typeof(RebarHookType))
			orderby h.Name
			select h).ToList())
		{
			HookTypes.Add(item.Name);
			if (item.Style != RebarStyle.StirrupTie)
			{
				if (item.Style == RebarStyle.Standard)
				{
					StandardHookTypes.Add(item.Name);
				}
			}
			else
			{
				StirrupHookTypes.Add(item.Name);
			}
		}
		xrHCEcTLJ7U("AvailableSingleStirrupHookTypes");
		tjcCYHRSrGl();
	}

	private void S6OCF0dgt1b(object object_2)
	{
		if (tnKCdBYsqED == null)
		{
			return;
		}
		try
		{
			Element element = tnKCdBYsqED.GetElement(ElementIdCompat.pgWnAK5KghJ(RZeCdS1iycQ));
			if (element != null)
			{
				using (Transaction transaction = new Transaction(tnKCdBYsqED, "Create Mong Bang Rebar"))
				{
					transaction.Start();
					i3dCYxbRs6F(bool_27: true);
					new MongBangRebarGenerator(tnKCdBYsqED, element, Model).rO8iVYjpm1V();
					transaction.Commit();
				}
				Model.Status = MongBangStripStatus.Rebar3DCreated;
				StatusText = "Vẽ thép 3D thành công cho tuyến " + Model.StripMark + ".";
			}
		}
		catch (Exception ex)
		{
			StatusText = string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message);
		}
	}

	public void eIQCF2Mo2ok(XYZ xyz_0, XYZ xyz_1)
	{
		double num = xyz_0.DistanceTo(xyz_1);
		if (!(num > 0.001) || Model == null)
		{
			return;
		}
		Model.Length = UnitUtils.ConvertFromInternalUnits(num, UnitTypeId.Millimeters);
		Model.HasManualAxis = true;
		Model.ManualAxisStart = xyz_0;
		Model.ManualAxisEnd = xyz_1;
		Model.StartWorldXMm = UnitUtils.ConvertFromInternalUnits(xyz_0.X, UnitTypeId.Millimeters);
		Model.StartWorldYMm = UnitUtils.ConvertFromInternalUnits(xyz_0.Y, UnitTypeId.Millimeters);
		Model.EndWorldXMm = UnitUtils.ConvertFromInternalUnits(xyz_1.X, UnitTypeId.Millimeters);
		Model.EndWorldYMm = UnitUtils.ConvertFromInternalUnits(xyz_1.Y, UnitTypeId.Millimeters);
		if (tnKCdBYsqED != null && (Model.Supports.Count > 0 || RZeCdS1iycQ != 0L))
		{
			Element element = tnKCdBYsqED.GetElement(ElementIdCompat.pgWnAK5KghJ(RZeCdS1iycQ));
			if (element != null)
			{
				Line line_ = Line.CreateBound(xyz_0, xyz_1);
				Uq7CFfFPx9v(element, line_);
			}
		}
	}

	private void Uq7CFfFPx9v(Element element_0, Line line_0)
	{
		Model.Supports.Clear();
		List<Element> list = VB9CFIaO8V4(element_0);
		XYZ endPoint = line_0.GetEndPoint(0);
		XYZ xyz_ = (line_0.GetEndPoint(1) - endPoint).Normalize();
		List<MongBangSupport> list2 = new List<MongBangSupport>();
		foreach (Element item in list)
		{
			(double, double) tuple = WhhCFtjAeag(item, endPoint, xyz_);
			BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((Autodesk.Revit.DB.View)null);
			XYZ xYZ = ((boundingBoxXYZ != null) ? ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5) : XYZ.Zero);
			list2.Add(new MongBangSupport
			{
				ElementIdValue = item.Id.HRlnAakAwKx(),
				ElementName = item.Name,
				SupportKind = "Column",
				IsActive = true,
				ReferenceObject = item,
				Station = UnitUtils.ConvertFromInternalUnits(tuple.Item1, UnitTypeId.Millimeters),
				Width = UnitUtils.ConvertFromInternalUnits(tuple.Item2, UnitTypeId.Millimeters),
				Depth = 0.0,
				WorldX = UnitUtils.ConvertFromInternalUnits(xYZ.X, UnitTypeId.Millimeters),
				WorldY = UnitUtils.ConvertFromInternalUnits(xYZ.Y, UnitTypeId.Millimeters)
			});
		}
		foreach (MongBangSupport item2 in list2.OrderBy((MongBangSupport x) => x.Station))
		{
			Model.Supports.Add(item2);
		}
		fOTCFSgcNwR();
	}

	private List<Element> VB9CFIaO8V4(Element element_0)
	{
		if (tnKCdBYsqED == null || element_0 == null)
		{
			return new List<Element>();
		}
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (boundingBoxXYZ != null)
		{
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ.Min, boundingBoxXYZ.Max));
			return (from x in new FilteredElementCollector(tnKCdBYsqED).OfCategory(BuiltInCategory.OST_StructuralColumns).WherePasses(filter).ToElements()
				where x.Id != element_0.Id
				select x).ToList();
		}
		return new List<Element>();
	}

	public void x7TCFyv783d(IList<Reference> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count == 0 || tnKCdBYsqED == null)
		{
			return;
		}
		List<MongBangSupport> list = new List<MongBangSupport>();
		Element element = tnKCdBYsqED.GetElement(ElementIdCompat.pgWnAK5KghJ(RZeCdS1iycQ));
		if (element == null)
		{
			return;
		}
		Line line = Kt8CFpuoyB4(element);
		if (line == null)
		{
			return;
		}
		XYZ endPoint = line.GetEndPoint(0);
		XYZ direction = line.Direction;
		foreach (Reference item in ilist_0)
		{
			Element element2 = tnKCdBYsqED.GetElement(item);
			if (element2 != null)
			{
				(double, double) tuple = WhhCFtjAeag(element2, endPoint, direction);
				BoundingBoxXYZ boundingBoxXYZ = element2.get_BoundingBox((Autodesk.Revit.DB.View)null);
				XYZ xYZ = ((boundingBoxXYZ == null) ? XYZ.Zero : ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5));
				list.Add(new MongBangSupport
				{
					ElementIdValue = element2.Id.HRlnAakAwKx(),
					ElementName = element2.Name,
					SupportKind = ((!(element2 is Wall)) ? "Column" : "Wall"),
					IsActive = true,
					ReferenceObject = element2,
					Station = UnitUtils.ConvertFromInternalUnits(tuple.Item1, UnitTypeId.Millimeters),
					Width = UnitUtils.ConvertFromInternalUnits(tuple.Item2, UnitTypeId.Millimeters),
					Depth = 0.0,
					WorldX = UnitUtils.ConvertFromInternalUnits(xYZ.X, UnitTypeId.Millimeters),
					WorldY = UnitUtils.ConvertFromInternalUnits(xYZ.Y, UnitTypeId.Millimeters)
				});
			}
		}
		Model.Supports.Clear();
		foreach (MongBangSupport item2 in list.OrderBy((MongBangSupport x) => x.Station))
		{
			Model.Supports.Add(item2);
		}
		fOTCFSgcNwR();
		nkfCdKLUKpI?.Invoke();
	}

	private void fOTCFSgcNwR()
	{
		if (Model != null)
		{
			MongBangRevitHelper.ok9iHPr4isC(Model);
			GioCFWavvDs();
		}
	}

	private void GioCFWavvDs()
	{
		TopLocationOptions.Clear();
		BottomLocationOptions.Clear();
		if (Model != null)
		{
			if (Model.Spans != null)
			{
				foreach (MongBangStirrupSpan span in Model.Spans)
				{
					TopLocationOptions.Add($"Nhịp {span.Index}");
				}
			}
			int num = 1;
			if (Model.Supports != null)
			{
				foreach (MongBangSupport item in Model.Supports.Where((MongBangSupport x) => x?.IsActive ?? false))
				{
					_ = item;
					BottomLocationOptions.Add($"Trục {num++}");
				}
			}
			eNHCFKTd76C();
		}
		else
		{
			MatrixColumns.Clear();
			xrHCEcTLJ7U("RowCheckTopSpan");
			xrHCEcTLJ7U("RowCheckBotSupport");
		}
	}

	private static bool JiZCF8O5OgX(string string_18, out int int_2, out string string_19, out bool bool_27)
	{
		int_2 = 0;
		string_19 = string.Empty;
		bool_27 = false;
		string text = (string_18 ?? string.Empty).Trim();
		if (string.IsNullOrEmpty(text) || text == "0" || text == "-")
		{
			bool_27 = true;
			return true;
		}
		Match match = Regex.Match(text, "^\\s*(\\d+)\\s*[DdTt\\u00D8\\u00F8\\u03A6\\u03C6]?\\s*(\\d+)\\s*$");
		if (!match.Success)
		{
			return false;
		}
		if (int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			if (int.TryParse(match.Groups[2].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
			{
				if (result != 0)
				{
					if (result >= 1 && result <= 40 && result2 >= 6 && result2 <= 40)
					{
						int_2 = result;
						string_19 = "D" + result2.ToString(CultureInfo.InvariantCulture);
						return true;
					}
					return false;
				}
				bool_27 = true;
				return true;
			}
			return false;
		}
		return false;
	}

	private static string MikCF5n88bx(object object_2)
	{
		Match match = Regex.Match(((string)(object_2 ?? string.Empty)).Trim(), "(\\d+)");
		if (match.Success)
		{
			return "D" + match.Groups[1].Value;
		}
		return "D16";
	}

	private static string XQDCFuuMJaH(MongBangRebarItem mongBangRebarItem_0)
	{
		if (mongBangRebarItem_0 != null && mongBangRebarItem_0.IsEnabled && mongBangRebarItem_0.Quantity > 0 && !string.IsNullOrWhiteSpace(mongBangRebarItem_0.Diameter))
		{
			return $"{mongBangRebarItem_0.Quantity}{MikCF5n88bx(mongBangRebarItem_0.Diameter)}";
		}
		return string.Empty;
	}

	private void ILBCF10UMOS()
	{
		NcWCdyfZotG = true;
		try
		{
			j3WCpGq3h96 = XQDCFuuMJaH(Model?.MainTop);
			IiMCphdL4TK = XQDCFuuMJaH(Model?.MainTopLayer2);
			JGBCpwaNoag = XQDCFuuMJaH(Model?.MainBottom);
			T5LCpQiQKnr = XQDCFuuMJaH(Model?.MainBottomLayer2);
			zEeCp6tg2gq = false;
			J5ZCprx4IDD = false;
			VqkCpXLF07Y = false;
			yhmCp041p0x = false;
		}
		finally
		{
			NcWCdyfZotG = false;
		}
		xrHCEcTLJ7U("TopContL1Text");
		xrHCEcTLJ7U("TopContL2Text");
		xrHCEcTLJ7U("BotContL1Text");
		xrHCEcTLJ7U("BotContL2Text");
		xrHCEcTLJ7U("TopContL1Invalid");
		xrHCEcTLJ7U("TopContL2Invalid");
		xrHCEcTLJ7U("BotContL1Invalid");
		xrHCEcTLJ7U("BotContL2Invalid");
	}

	private void TfFCF7C0pNX(string string_18, bool bool_27)
	{
		switch (string_18)
		{
		case "TopContL1Invalid":
			TopContL1Invalid = bool_27;
			break;
		case "BotContL2Invalid":
			BotContL2Invalid = bool_27;
			break;
		case "TopContL2Invalid":
			TopContL2Invalid = bool_27;
			break;
		case "BotContL1Invalid":
			BotContL1Invalid = bool_27;
			break;
		}
	}

	private void yD1CFOvOA7D(MongBangRebarItem mongBangRebarItem_0, string string_18, bool bool_27, string string_19)
	{
		if (Model == null || mongBangRebarItem_0 == null)
		{
			return;
		}
		if (!JiZCF8O5OgX(string_18, out var int_, out var string_20, out var bool_28))
		{
			TfFCF7C0pNX(string_19, bool_27: true);
			return;
		}
		TfFCF7C0pNX(string_19, bool_27: false);
		NcWCdyfZotG = true;
		try
		{
			if (bool_28)
			{
				mongBangRebarItem_0.IsEnabled = false;
			}
			else
			{
				mongBangRebarItem_0.IsEnabled = true;
				mongBangRebarItem_0.Quantity = int_;
				mongBangRebarItem_0.Diameter = string_20;
			}
		}
		finally
		{
			NcWCdyfZotG = false;
		}
		ILBCF10UMOS();
		mBFCYZ94g1C();
		eNHCFKTd76C();
		if (ActiveWorkspaceTabIndex == 1)
		{
			z6mCAYomB6f(bool_27: false);
		}
	}

	private static MongBangExtraRebar GSFCFq2PrGW(ObservableCollection<MongBangExtraRebar> observableCollection_17, string string_18, int int_2)
	{
		if (observableCollection_17 == null || observableCollection_17.Count == 0)
		{
			return null;
		}
		MongBangExtraRebar tdvGTmCE4s93oJLUNXU6 = observableCollection_17.FirstOrDefault((MongBangExtraRebar x) => x != null && string.Equals((x.LocationName ?? string.Empty).Trim(), string_18, StringComparison.OrdinalIgnoreCase));
		if (tdvGTmCE4s93oJLUNXU6 == null)
		{
			if (int_2 > 0)
			{
				foreach (MongBangExtraRebar item in observableCollection_17)
				{
					if (item != null)
					{
						Match match = Regex.Match(item.LocationName ?? string.Empty, "\\d+");
						if (match.Success && int.TryParse(match.Value, out var result) && result == int_2)
						{
							return item;
						}
					}
				}
			}
			return null;
		}
		return tdvGTmCE4s93oJLUNXU6;
	}

	private static string LNmCFgWwqdi(MongBangExtraRebar mongBangExtraRebar_0)
	{
		if (mongBangExtraRebar_0 == null || !mongBangExtraRebar_0.IsValid)
		{
			return string.Empty;
		}
		if (!mongBangExtraRebar_0.LeftOffset.HasValue && !mongBangExtraRebar_0.RightOffset.HasValue)
		{
			return string.Empty;
		}
		double valueOrDefault = mongBangExtraRebar_0.LeftOffset.GetValueOrDefault();
		double valueOrDefault2 = mongBangExtraRebar_0.RightOffset.GetValueOrDefault();
		if (mongBangExtraRebar_0.LeftOffset.HasValue && mongBangExtraRebar_0.RightOffset.HasValue)
		{
			if (!(Math.Abs(valueOrDefault - valueOrDefault2) >= 1.0))
			{
				return $"{valueOrDefault:0}";
			}
			return $"{valueOrDefault:0}/{valueOrDefault2:0}";
		}
		if (!mongBangExtraRebar_0.LeftOffset.HasValue)
		{
			return $"0/{valueOrDefault2:0}";
		}
		return $"{valueOrDefault:0}/0";
	}

	private static bool nARCFalFV2V(string string_18, out double? nullable_0, out double? nullable_1, out bool bool_27)
	{
		nullable_0 = null;
		nullable_1 = null;
		bool_27 = false;
		string text = (string_18 ?? string.Empty).Trim();
		if (string.IsNullOrEmpty(text) || text == "-")
		{
			bool_27 = true;
			return true;
		}
		string[] array = text.Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 1)
		{
			if (array.Length != 2)
			{
				return false;
			}
			if (double.TryParse(array[0].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && result >= 0.0)
			{
				if (double.TryParse(array[1].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result2) && result2 >= 0.0)
				{
					nullable_0 = Math.Round(result, 0);
					nullable_1 = Math.Round(result2, 0);
					return true;
				}
				return false;
			}
			return false;
		}
		if (double.TryParse(array[0].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result3) && result3 >= 0.0)
		{
			nullable_0 = Math.Round(result3, 0);
			nullable_1 = Math.Round(result3, 0);
			return true;
		}
		return false;
	}

	public void eNHCFKTd76C()
	{
		if (pxxCdIuNShJ)
		{
			return;
		}
		MatrixColumns.Clear();
		if (Model == null || SelectedStrip == null)
		{
			xrHCEcTLJ7U("RowCheckTopSpan");
			xrHCEcTLJ7U("RowCheckBotSupport");
			return;
		}
		List<Tuple<double, int, MongBangLocationColumn>> list = new List<Tuple<double, int, MongBangLocationColumn>>();
		List<MongBangSupport> list2 = (from s in Model.Supports ?? new ObservableCollection<MongBangSupport>()
			where s?.IsActive ?? false
			orderby s.Station
			select s).ToList();
		for (int num = 0; num < list2.Count; num++)
		{
			MongBangSupport mongBangSupport = list2[num];
			int num2 = num + 1;
			string text = $"Trục {num2}";
			string subHeader = ((!string.IsNullOrWhiteSpace(mongBangSupport.ElementName)) ? mongBangSupport.ElementName.Trim() : $"{mongBangSupport.Width:0}mm");
			MongBangExtraRebar tdvGTmCE4s93oJLUNXU6 = (Model.IsMainBottomExtraEnabled ? GSFCFq2PrGW(Model.MainBottomExtraList, text, num2) : null);
			bool num3 = tdvGTmCE4s93oJLUNXU6?.IsValid ?? false;
			bool flag = num3;
			string string_ = ((!num3) ? string.Empty : $"{tdvGTmCE4s93oJLUNXU6.Quantity}{MikCF5n88bx(tdvGTmCE4s93oJLUNXU6.Diameter)}");
			string string_2 = (flag ? LNmCFgWwqdi(tdvGTmCE4s93oJLUNXU6) : string.Empty);
			MongBangLocationColumn mongBangLocationColumn = new MongBangLocationColumn(cf5CFEiK676)
			{
				HeaderTitle = $"G{num2}",
				SubHeader = subHeader,
				IsSupport = true,
				IsSpan = false,
				SupportIndex = num2,
				SpanIndex = -1,
				LocationKey = text
			};
			mongBangLocationColumn.hXRCkyHeGF8(string.Empty, bool_8: false, string_, flag, string_2);
			list.Add(Tuple.Create(mongBangSupport.Station, 0, mongBangLocationColumn));
		}
		List<MongBangStirrupSpan> list3 = (from sp in Model.Spans ?? new ObservableCollection<MongBangStirrupSpan>()
			where sp != null
			orderby sp.StartStation
			select sp).ToList();
		for (int num4 = 0; num4 < list3.Count; num4++)
		{
			MongBangStirrupSpan mongBangStirrupSpan = list3[num4];
			int num5 = ((mongBangStirrupSpan.Index <= 0) ? (num4 + 1) : mongBangStirrupSpan.Index);
			string text2 = $"Nhịp {num5}";
			MongBangExtraRebar tdvGTmCE4s93oJLUNXU7 = (Model.IsMainTopExtraEnabled ? GSFCFq2PrGW(Model.MainTopExtraList, text2, num5) : null);
			bool num6 = tdvGTmCE4s93oJLUNXU7?.IsValid ?? false;
			bool flag2 = num6;
			string string_3 = (num6 ? $"{tdvGTmCE4s93oJLUNXU7.Quantity}{MikCF5n88bx(tdvGTmCE4s93oJLUNXU7.Diameter)}" : string.Empty);
			string string_4 = ((!flag2) ? string.Empty : LNmCFgWwqdi(tdvGTmCE4s93oJLUNXU7));
			MongBangLocationColumn mongBangLocationColumn2 = new MongBangLocationColumn(cf5CFEiK676)
			{
				HeaderTitle = $"NHỊP {num5}",
				SubHeader = $"L={mongBangStirrupSpan.Length:0}",
				IsSupport = false,
				IsSpan = true,
				SupportIndex = -1,
				SpanIndex = num5,
				LocationKey = text2
			};
			mongBangLocationColumn2.hXRCkyHeGF8(string_3, flag2, string.Empty, bool_9: false, string_4);
			double item = 0.5 * (mongBangStirrupSpan.StartStation + mongBangStirrupSpan.EndStation);
			list.Add(Tuple.Create(item, 1, mongBangLocationColumn2));
		}
		list.Sort((Tuple<double, int, MongBangLocationColumn> a, Tuple<double, int, MongBangLocationColumn> b) =>
		{
			int num7 = a.Item1.CompareTo(b.Item1);
			return (num7 != 0) ? num7 : a.Item2.CompareTo(b.Item2);
		});
		foreach (Tuple<double, int, MongBangLocationColumn> item2 in list)
		{
			MatrixColumns.Add(item2.Item3);
		}
		xrHCEcTLJ7U("RowCheckTopSpan");
		xrHCEcTLJ7U("RowCheckBotSupport");
	}

	private void cf5CFEiK676(MongBangLocationColumn mongBangLocationColumn_0, string string_18)
	{
		if (mongBangLocationColumn_0 == null || Model == null)
		{
			return;
		}
		pxxCdIuNShJ = true;
		try
		{
			if (!(string_18 == "TopExtraText") || !mongBangLocationColumn_0.IsSpan)
			{
				if (!(string_18 == "BotExtraText") || !mongBangLocationColumn_0.IsSupport)
				{
					if (string_18 == "CustomOffsetText")
					{
						if (!nARCFalFV2V(mongBangLocationColumn_0.CustomOffsetText, out var nullable_, out var nullable_2, out var bool_))
						{
							mongBangLocationColumn_0.CustomOffsetInvalid = true;
							return;
						}
						MongBangExtraRebar tdvGTmCE4s93oJLUNXU6 = GSFCFq2PrGW(mongBangLocationColumn_0.IsSpan ? Model.MainTopExtraList : Model.MainBottomExtraList, int_2: (!mongBangLocationColumn_0.IsSpan) ? mongBangLocationColumn_0.SupportIndex : mongBangLocationColumn_0.SpanIndex, string_18: mongBangLocationColumn_0.LocationKey);
						if (tdvGTmCE4s93oJLUNXU6 != null)
						{
							if (bool_)
							{
								if (mongBangLocationColumn_0.IsSpan)
								{
									dhxCFFx0orH(tdvGTmCE4s93oJLUNXU6);
								}
								else
								{
									DBwCFY5vchf(tdvGTmCE4s93oJLUNXU6);
								}
							}
							else
							{
								tdvGTmCE4s93oJLUNXU6.LeftOffset = nullable_;
								tdvGTmCE4s93oJLUNXU6.RightOffset = nullable_2;
							}
							mongBangLocationColumn_0.hXRCkyHeGF8(mongBangLocationColumn_0.TopExtraText, mongBangLocationColumn_0.HasTopExtra, mongBangLocationColumn_0.BotExtraText, mongBangLocationColumn_0.HasBotExtra, LNmCFgWwqdi(tdvGTmCE4s93oJLUNXU6));
						}
						else
						{
							mongBangLocationColumn_0.hXRCkyHeGF8(mongBangLocationColumn_0.TopExtraText, mongBangLocationColumn_0.HasTopExtra, mongBangLocationColumn_0.BotExtraText, mongBangLocationColumn_0.HasBotExtra, string.Empty);
						}
					}
				}
				else
				{
					if (!JiZCF8O5OgX(mongBangLocationColumn_0.BotExtraText, out var int_, out var string_19, out var bool_2))
					{
						mongBangLocationColumn_0.BotExtraInvalid = true;
						return;
					}
					MongBangExtraRebar tdvGTmCE4s93oJLUNXU7 = GSFCFq2PrGW(Model.MainBottomExtraList, mongBangLocationColumn_0.LocationKey, mongBangLocationColumn_0.SupportIndex);
					if (!bool_2)
					{
						if (tdvGTmCE4s93oJLUNXU7 == null)
						{
							tdvGTmCE4s93oJLUNXU7 = new MongBangExtraRebar(mongBangLocationColumn_0.LocationKey, string_19, int_);
							DBwCFY5vchf(tdvGTmCE4s93oJLUNXU7);
							Model.MainBottomExtraList.Add(tdvGTmCE4s93oJLUNXU7);
						}
						else
						{
							tdvGTmCE4s93oJLUNXU7.LocationName = mongBangLocationColumn_0.LocationKey;
							tdvGTmCE4s93oJLUNXU7.Diameter = string_19;
							tdvGTmCE4s93oJLUNXU7.Quantity = int_;
						}
						Model.IsMainBottomExtraEnabled = true;
						mongBangLocationColumn_0.hXRCkyHeGF8(mongBangLocationColumn_0.TopExtraText, mongBangLocationColumn_0.HasTopExtra, $"{int_}{string_19}", bool_9: true, LNmCFgWwqdi(tdvGTmCE4s93oJLUNXU7));
					}
					else
					{
						if (tdvGTmCE4s93oJLUNXU7 != null)
						{
							Model.MainBottomExtraList.Remove(tdvGTmCE4s93oJLUNXU7);
						}
						if (Model.MainBottomExtraList.Count == 0)
						{
							Model.IsMainBottomExtraEnabled = false;
						}
						mongBangLocationColumn_0.hXRCkyHeGF8(mongBangLocationColumn_0.TopExtraText, mongBangLocationColumn_0.HasTopExtra, string.Empty, bool_9: false, string.Empty);
					}
				}
			}
			else
			{
				if (!JiZCF8O5OgX(mongBangLocationColumn_0.TopExtraText, out var int_2, out var string_20, out var bool_3))
				{
					mongBangLocationColumn_0.TopExtraInvalid = true;
					return;
				}
				MongBangExtraRebar tdvGTmCE4s93oJLUNXU8 = GSFCFq2PrGW(Model.MainTopExtraList, mongBangLocationColumn_0.LocationKey, mongBangLocationColumn_0.SpanIndex);
				if (bool_3)
				{
					if (tdvGTmCE4s93oJLUNXU8 != null)
					{
						Model.MainTopExtraList.Remove(tdvGTmCE4s93oJLUNXU8);
					}
					if (Model.MainTopExtraList.Count == 0)
					{
						Model.IsMainTopExtraEnabled = false;
					}
					mongBangLocationColumn_0.hXRCkyHeGF8(string.Empty, bool_8: false, mongBangLocationColumn_0.BotExtraText, mongBangLocationColumn_0.HasBotExtra, string.Empty);
				}
				else
				{
					if (tdvGTmCE4s93oJLUNXU8 == null)
					{
						tdvGTmCE4s93oJLUNXU8 = new MongBangExtraRebar(mongBangLocationColumn_0.LocationKey, string_20, int_2);
						dhxCFFx0orH(tdvGTmCE4s93oJLUNXU8);
						Model.MainTopExtraList.Add(tdvGTmCE4s93oJLUNXU8);
					}
					else
					{
						tdvGTmCE4s93oJLUNXU8.LocationName = mongBangLocationColumn_0.LocationKey;
						tdvGTmCE4s93oJLUNXU8.Diameter = string_20;
						tdvGTmCE4s93oJLUNXU8.Quantity = int_2;
					}
					Model.IsMainTopExtraEnabled = true;
					mongBangLocationColumn_0.hXRCkyHeGF8($"{int_2}{string_20}", bool_8: true, mongBangLocationColumn_0.BotExtraText, mongBangLocationColumn_0.HasBotExtra, LNmCFgWwqdi(tdvGTmCE4s93oJLUNXU8));
				}
			}
		}
		finally
		{
			pxxCdIuNShJ = false;
		}
		xrHCEcTLJ7U("RowCheckTopSpan");
		xrHCEcTLJ7U("RowCheckBotSupport");
		ItOCFQiImDV();
		mBFCYZ94g1C();
		if (ActiveWorkspaceTabIndex == 1)
		{
			z6mCAYomB6f(bool_27: false);
		}
	}

	private void Yn4CF461CSC()
	{
		if (Model == null)
		{
			return;
		}
		if (JiZCF8O5OgX(PresetTopSpanText, out var int_, out var string_, out var bool_))
		{
			PresetTopSpanInvalid = false;
			pxxCdIuNShJ = true;
			try
			{
				if (!bool_)
				{
					PresetTopSpanText = $"{int_}{string_}";
					Model.IsMainTopExtraEnabled = true;
					if (Model.Spans != null)
					{
						foreach (MongBangStirrupSpan span in Model.Spans)
						{
							if (span != null)
							{
								string text = $"Nhịp {span.Index}";
								MongBangExtraRebar tdvGTmCE4s93oJLUNXU6 = GSFCFq2PrGW(Model.MainTopExtraList, text, span.Index);
								if (tdvGTmCE4s93oJLUNXU6 == null)
								{
									tdvGTmCE4s93oJLUNXU6 = new MongBangExtraRebar(text, string_, int_);
									dhxCFFx0orH(tdvGTmCE4s93oJLUNXU6);
									Model.MainTopExtraList.Add(tdvGTmCE4s93oJLUNXU6);
								}
								else
								{
									tdvGTmCE4s93oJLUNXU6.LocationName = text;
									tdvGTmCE4s93oJLUNXU6.Diameter = string_;
									tdvGTmCE4s93oJLUNXU6.Quantity = int_;
								}
							}
						}
					}
				}
				else
				{
					Model.MainTopExtraList.Clear();
					Model.IsMainTopExtraEnabled = false;
				}
			}
			finally
			{
				pxxCdIuNShJ = false;
			}
			eNHCFKTd76C();
			ItOCFQiImDV();
			mBFCYZ94g1C();
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: false);
			}
		}
		else
		{
			PresetTopSpanInvalid = true;
			StatusText = "Mẫu thép gia cường nhịp không hợp lệ (ví dụ: 2D16).";
		}
	}

	private void sc1CFomuDks()
	{
		if (Model == null)
		{
			return;
		}
		if (JiZCF8O5OgX(PresetBotSupportText, out var int_, out var string_, out var bool_))
		{
			PresetBotSupportInvalid = false;
			pxxCdIuNShJ = true;
			try
			{
				if (!bool_)
				{
					PresetBotSupportText = $"{int_}{string_}";
					Model.IsMainBottomExtraEnabled = true;
					List<MongBangSupport> list = (from s in Model.Supports ?? new ObservableCollection<MongBangSupport>()
						where s?.IsActive ?? false
						orderby s.Station
						select s).ToList();
					for (int num = 0; num < list.Count; num++)
					{
						string text = $"Trục {num + 1}";
						MongBangExtraRebar tdvGTmCE4s93oJLUNXU6 = GSFCFq2PrGW(Model.MainBottomExtraList, text, num + 1);
						if (tdvGTmCE4s93oJLUNXU6 != null)
						{
							tdvGTmCE4s93oJLUNXU6.LocationName = text;
							tdvGTmCE4s93oJLUNXU6.Diameter = string_;
							tdvGTmCE4s93oJLUNXU6.Quantity = int_;
						}
						else
						{
							tdvGTmCE4s93oJLUNXU6 = new MongBangExtraRebar(text, string_, int_);
							DBwCFY5vchf(tdvGTmCE4s93oJLUNXU6);
							Model.MainBottomExtraList.Add(tdvGTmCE4s93oJLUNXU6);
						}
					}
				}
				else
				{
					Model.MainBottomExtraList.Clear();
					Model.IsMainBottomExtraEnabled = false;
				}
			}
			finally
			{
				pxxCdIuNShJ = false;
			}
			eNHCFKTd76C();
			ItOCFQiImDV();
			mBFCYZ94g1C();
			if (ActiveWorkspaceTabIndex == 1)
			{
				z6mCAYomB6f(bool_27: false);
			}
		}
		else
		{
			PresetBotSupportInvalid = true;
			StatusText = "Mẫu thép gia cường gối không hợp lệ (ví dụ: 2D20).";
		}
	}

	private double nc3CFkaaZAD(double double_0)
	{
		double num = ((Model != null && !(Model.RoundingStepMM <= 0.0)) ? Model.RoundingStepMM : 50.0);
		return Math.Round(double_0 / num) * num;
	}

	private void WqXCFAYiBx5()
	{
		if (Model == null)
		{
			return;
		}
		foreach (MongBangExtraRebar mainTopExtra in Model.MainTopExtraList)
		{
			dhxCFFx0orH(mainTopExtra);
		}
		foreach (MongBangExtraRebar mainBottomExtra in Model.MainBottomExtraList)
		{
			DBwCFY5vchf(mainBottomExtra);
		}
		eNHCFKTd76C();
		if (ActiveWorkspaceTabIndex == 1)
		{
			z6mCAYomB6f(bool_27: false);
		}
		StatusText = "Đã tính lại chiều dài vươn L/x cho " + Model.StripMark + ".";
	}

	private void dhxCFFx0orH(MongBangExtraRebar mongBangExtraRebar_0)
	{
		if (Model == null || mongBangExtraRebar_0 == null)
		{
			return;
		}
		MongBangStirrupSpan v3ERN6Wihu2 = Model.Spans.FirstOrDefault((MongBangStirrupSpan s) => s.Name == mongBangExtraRebar_0.LocationName);
		if (v3ERN6Wihu2 != null)
		{
			double num = Model.Supports.FirstOrDefault((MongBangSupport s) => Math.Abs(s.Station - v3ERN6Wihu2.StartStation) < 1.0)?.Width ?? 300.0;
			double num2 = Model.Supports.FirstOrDefault((MongBangSupport s) => Math.Abs(s.Station - v3ERN6Wihu2.EndStation) < 1.0)?.Width ?? 300.0;
			double num3 = v3ERN6Wihu2.Length - num / 2.0 - num2 / 2.0;
			double num4 = num3 - 100.0;
			if (!(num4 >= 0.0))
			{
				num4 = num3;
			}
			double num5 = ((Model.TopZoneRatio <= 0.0) ? 4.0 : Model.TopZoneRatio);
			double num6 = nc3CFkaaZAD(num4 / num5);
			if (2.0 * num6 >= num4)
			{
				num6 = num4 / 3.0;
			}
			double value = num6 + 50.0;
			mongBangExtraRebar_0.LeftOffset = value;
			mongBangExtraRebar_0.RightOffset = value;
		}
	}

	private void DBwCFY5vchf(MongBangExtraRebar mongBangExtraRebar_0)
	{
		if (Model == null || mongBangExtraRebar_0 == null)
		{
			return;
		}
		int num = -1;
		Match match = Regex.Match(mongBangExtraRebar_0.LocationName ?? string.Empty, "\\d+");
		if (match.Success)
		{
			num = int.Parse(match.Value) - 1;
		}
		List<MongBangSupport> list = Model.Supports.Where((MongBangSupport s) => s?.IsActive ?? false).ToList();
		if (num < 0 || num >= list.Count)
		{
			return;
		}
		MongBangSupport n9ARNf9EGSQ = list[num];
		MongBangStirrupSpan EdDRNI0u5LH = Model.Spans.FirstOrDefault((MongBangStirrupSpan s) => Math.Abs(s.EndStation - n9ARNf9EGSQ.Station) < 1.0);
		MongBangStirrupSpan DugRNyamiIA = Model.Spans.FirstOrDefault((MongBangStirrupSpan s) => Math.Abs(s.StartStation - n9ARNf9EGSQ.Station) < 1.0);
		double num2 = ((Model.BottomZoneRatio <= 0.0) ? 4.0 : Model.BottomZoneRatio);
		if (EdDRNI0u5LH != null)
		{
			double num3 = Model.Supports.FirstOrDefault((MongBangSupport s) => Math.Abs(s.Station - EdDRNI0u5LH.StartStation) < 1.0)?.Width ?? 300.0;
			double num4 = EdDRNI0u5LH.Length - n9ARNf9EGSQ.Width / 2.0 - num3 / 2.0;
			double num5 = num4 - 100.0;
			if (num5 < 0.0)
			{
				num5 = num4;
			}
			double num6 = nc3CFkaaZAD(num5 / num2);
			if (2.0 * num6 >= num5)
			{
				num6 = num5 / 3.0;
			}
			mongBangExtraRebar_0.LeftOffset = num6 + 50.0;
		}
		else
		{
			mongBangExtraRebar_0.LeftOffset = 0.0;
		}
		if (DugRNyamiIA != null)
		{
			double num7 = Model.Supports.FirstOrDefault((MongBangSupport s) => Math.Abs(s.Station - DugRNyamiIA.EndStation) < 1.0)?.Width ?? 300.0;
			double num8 = DugRNyamiIA.Length - n9ARNf9EGSQ.Width / 2.0 - num7 / 2.0;
			double num9 = num8 - 100.0;
			if (num9 < 0.0)
			{
				num9 = num8;
			}
			double num10 = nc3CFkaaZAD(num9 / num2);
			if (!(2.0 * num10 < num9))
			{
				num10 = num9 / 3.0;
			}
			mongBangExtraRebar_0.RightOffset = num10 + 50.0;
		}
		else
		{
			mongBangExtraRebar_0.RightOffset = 0.0;
		}
	}

	public void Qq8CFdnglJn(Element element_0)
	{
		if (element_0 == null || tnKCdBYsqED == null)
		{
			return;
		}
		MongBangStripModel mongBangStripModel = MongBangRevitHelper.dtMiHT9KBSV(tnKCdBYsqED, element_0, PlanData?.Columns);
		if (mongBangStripModel != null)
		{
			if (!Strips.Contains(mongBangStripModel))
			{
				Strips.Add(mongBangStripModel);
			}
			SelectedStrip = mongBangStripModel;
		}
	}

	private Line Kt8CFpuoyB4(Element element_0)
	{
		if (!(element_0.Location is LocationCurve { Curve: Line curve }))
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ == null)
			{
				return null;
			}
			double num = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
			double num2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
			XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
			if (num <= num2)
			{
				return Line.CreateBound(new XYZ(xYZ.X, boundingBoxXYZ.Min.Y, xYZ.Z), new XYZ(xYZ.X, boundingBoxXYZ.Max.Y, xYZ.Z));
			}
			return Line.CreateBound(new XYZ(boundingBoxXYZ.Min.X, xYZ.Y, xYZ.Z), new XYZ(boundingBoxXYZ.Max.X, xYZ.Y, xYZ.Z));
		}
		return curve;
	}

	private (double, double) WhhCFtjAeag(Element element_0, XYZ xyz_0, XYZ xyz_1)
	{
		double item = 0.9842519685039369;
		double item2 = 0.0;
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (boundingBoxXYZ != null)
		{
			item2 = ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - xyz_0).DotProduct(xyz_1);
		}
		using (Options options = new Options
		{
			DetailLevel = ViewDetailLevel.Fine,
			ComputeReferences = false
		})
		{
			GeometryElement geometryElement_ = element_0.get_Geometry(options);
			Solid solid = edUCFz3XYc0(geometryElement_);
			if (solid != null)
			{
				double num = double.MaxValue;
				double num2 = double.MinValue;
				bool flag = false;
				foreach (Edge edge in solid.Edges)
				{
					foreach (XYZ item3 in edge.Tessellate())
					{
						double num3 = (item3 - xyz_0).DotProduct(xyz_1);
						if (!(num3 >= num))
						{
							num = num3;
						}
						if (!(num3 <= num2))
						{
							num2 = num3;
						}
						flag = true;
					}
				}
				if (flag)
				{
					return ((num + num2) / 2.0, num2 - num);
				}
			}
		}
		if (boundingBoxXYZ == null)
		{
			return (item2, item);
		}
		XYZ[] array = new XYZ[8]
		{
			boundingBoxXYZ.Min,
			boundingBoxXYZ.Max,
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z)
		};
		double num4 = double.MaxValue;
		double num5 = double.MinValue;
		XYZ[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			double num6 = (array2[i] - xyz_0).DotProduct(xyz_1);
			if (!(num6 >= num4))
			{
				num4 = num6;
			}
			if (!(num6 <= num5))
			{
				num5 = num6;
			}
		}
		return ((num4 + num5) / 2.0, num5 - num4);
	}

	private Solid edUCFz3XYc0(GeometryElement geometryElement_0)
	{
		if (!(geometryElement_0 == null))
		{
			foreach (GeometryObject item in geometryElement_0)
			{
				if (item is Solid { Volume: not (<=0.0) } solid)
				{
					return solid;
				}
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (instanceGeometry == null)
				{
					continue;
				}
				foreach (GeometryObject item2 in instanceGeometry)
				{
					if (item2 is Solid { Volume: not (<=0.0) } solid2)
					{
						return solid2;
					}
				}
			}
			return null;
		}
		return null;
	}

	public void NQICYVdqpPE(int int_2, int int_3)
	{
		if (int_2 < 0 || int_3 < 0 || Model == null)
		{
			return;
		}
		int t = int_2;
		int b = int_3;
		if (t != b)
		{
			t = Math.Min(int_2, int_3);
			b = Math.Max(int_2, int_3);
		}
		if (!SingleStirrupPairs.Any((int[] p) => (p[0] == t && p[1] == b) || (t != b && p[0] == b && p[1] == t)))
		{
			SingleStirrupPairs.Add(new int[2] { t, b });
			if (!Model.SingleStirrupPairs.Any((int[] p) => p[0] == t && p[1] == b))
			{
				Model.SingleStirrupPairs.Add(new int[2] { t, b });
			}
			aVMCYUa2N8w();
			xrHCEcTLJ7U("SingleStirrupPairs");
			mBFCYZ94g1C();
		}
	}

	public void iMMCYni2t3q(int int_2, int int_3)
	{
		if (int_2 < 0 || int_3 < 0 || Model == null)
		{
			return;
		}
		int t = int_2;
		int b = int_3;
		if (t != b)
		{
			t = Math.Min(int_2, int_3);
			b = Math.Max(int_2, int_3);
		}
		int[] array = SingleStirrupPairs.FirstOrDefault((int[] p) =>
		{
			if (p[0] == t && p[1] == b)
			{
				return true;
			}
			return t != b && p[0] == b && p[1] == t;
		});
		if (array == null)
		{
			NQICYVdqpPE(t, b);
			return;
		}
		SingleStirrupPairs.Remove(array);
		int[] array2 = Model.SingleStirrupPairs.FirstOrDefault((int[] p) => (p[0] == t && p[1] == b) || (t != b && p[0] == b && p[1] == t));
		if (array2 != null)
		{
			Model.SingleStirrupPairs.Remove(array2);
		}
		aVMCYUa2N8w();
		xrHCEcTLJ7U("SingleStirrupPairs");
		mBFCYZ94g1C();
	}

	public void qdsCYsuCuOm(int int_2, int int_3)
	{
		if (Model == null)
		{
			return;
		}
		int[] array = SingleStirrupPairs.FirstOrDefault((int[] p) => p[0] == int_2 && p[1] == int_3);
		if (array != null)
		{
			SingleStirrupPairs.Remove(array);
			int[] array2 = Model.SingleStirrupPairs.FirstOrDefault((int[] p) => p[0] == int_2 && p[1] == int_3);
			if (array2 != null)
			{
				Model.SingleStirrupPairs.Remove(array2);
			}
			aVMCYUa2N8w();
			xrHCEcTLJ7U("SingleStirrupPairs");
			mBFCYZ94g1C();
		}
	}

	public void tjcCYHRSrGl()
	{
		if (Model == null)
		{
			return;
		}
		ObservableCollection<string> availableSingleStirrupHookTypes = AvailableSingleStirrupHookTypes;
		if (availableSingleStirrupHookTypes == null || availableSingleStirrupHookTypes.Count == 0)
		{
			return;
		}
		if (!IsClosedStirrupType)
		{
			if (string.IsNullOrEmpty(GeneralCHook) || !availableSingleStirrupHookTypes.Contains(GeneralCHook))
			{
				if (string.IsNullOrEmpty(Model.SingleStirrupHook) || !availableSingleStirrupHookTypes.Contains(Model.SingleStirrupHook))
				{
					string text = availableSingleStirrupHookTypes.FirstOrDefault((string x) => x.IndexOf("180", StringComparison.OrdinalIgnoreCase) >= 0) ?? availableSingleStirrupHookTypes.FirstOrDefault((string x) => x.IndexOf("Standard", StringComparison.OrdinalIgnoreCase) >= 0) ?? availableSingleStirrupHookTypes.FirstOrDefault();
					if (text != null)
					{
						Model.SingleStirrupHook = text;
					}
				}
			}
			else
			{
				Model.SingleStirrupHook = GeneralCHook;
			}
		}
		else if (string.IsNullOrEmpty(MainAndClosedStirrupHook) || !availableSingleStirrupHookTypes.Contains(MainAndClosedStirrupHook))
		{
			if (string.IsNullOrEmpty(Model.SingleStirrupHook) || !availableSingleStirrupHookTypes.Contains(Model.SingleStirrupHook))
			{
				string text2 = availableSingleStirrupHookTypes.FirstOrDefault((string x) => x.IndexOf("135", StringComparison.OrdinalIgnoreCase) >= 0) ?? availableSingleStirrupHookTypes.FirstOrDefault((string x) => x.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) >= 0 || x.IndexOf("Tie", StringComparison.OrdinalIgnoreCase) >= 0) ?? availableSingleStirrupHookTypes.FirstOrDefault();
				if (text2 != null)
				{
					Model.SingleStirrupHook = text2;
				}
			}
		}
		else
		{
			Model.SingleStirrupHook = MainAndClosedStirrupHook;
		}
	}

	private void aVMCYUa2N8w()
	{
		if (Model == null)
		{
			return;
		}
		if (Model.SingleStirrupPairs == null || Model.SingleStirrupPairs.Count == 0)
		{
			Model.SingleStirrupPairString = string.Empty;
			return;
		}
		IEnumerable<string> values = Model.SingleStirrupPairs.Select((int[] p) => (p[0] != p[1]) ? $"{p[0] + 1}-{p[1] + 1}" : (p[0] + 1).ToString());
		Model.SingleStirrupPairString = string.Join(", ", values);
	}

	private void jpOCYLK7qdE(object object_2)
	{
		string text = object_2?.ToString();
		if (!string.IsNullOrEmpty(text) || SelectedRebarItem == null)
		{
			goto IL_0020;
		}
		object tag = SelectedRebarItem.Tag;
		object obj;
		if (tag != null)
		{
			obj = tag.ToString();
			if (obj != null)
			{
				goto IL_0130;
			}
		}
		else
		{
			obj = null;
		}
		obj = SelectedRebarItem.Key;
		goto IL_0130;
		IL_0130:
		text = (string)obj;
		goto IL_0020;
		IL_0020:
		switch (text)
		{
		case "TopL2":
		case "MainTopLayer2":
			Model.MainTopLayer2.IsEnabled = true;
			CurrentMode = "MainRebar";
			break;
		case "BotL2":
		case "MainBottomLayer2":
			Model.MainBottomLayer2.IsEnabled = true;
			CurrentMode = "MainRebar";
			break;
		case "SideRebar":
			Model.HasSideConstruction = true;
			CurrentMode = "SideRebar";
			break;
		case "TopExtra":
		case "MainTopExtra":
			Model.IsMainTopExtraEnabled = true;
			AddTopExtraCommand.Execute(null);
			CurrentMode = "MainTopExtra";
			break;
		default:
			if (Model.MainTopLayer2.IsEnabled)
			{
				if (Model.MainBottomLayer2.IsEnabled)
				{
					if (!Model.HasSingleLegStirrup)
					{
						Model.HasSingleLegStirrup = true;
					}
				}
				else
				{
					Model.MainBottomLayer2.IsEnabled = true;
				}
			}
			else
			{
				Model.MainTopLayer2.IsEnabled = true;
			}
			break;
		case "BottomExtra":
		case "MainBottomExtra":
			Model.IsMainBottomExtraEnabled = true;
			AddBottomExtraCommand.Execute(null);
			CurrentMode = "MainBottomExtra";
			break;
		case "SingleLegStirrup":
		case "ClosedStirrup":
			Model.HasSingleLegStirrup = true;
			CurrentMode = "SingleLegStirrup";
			break;
		}
		mBFCYZ94g1C();
	}

	private void FtPCYCmTf7C(object object_2)
	{
		string text = object_2?.ToString();
		object obj;
		if (string.IsNullOrEmpty(text) && SelectedRebarItem != null)
		{
			object tag = SelectedRebarItem.Tag;
			if (tag != null)
			{
				obj = tag.ToString();
				if (obj != null)
				{
					goto IL_0034;
				}
			}
			else
			{
				obj = null;
			}
			obj = SelectedRebarItem.Key;
			goto IL_0034;
		}
		goto IL_0035;
		IL_0034:
		text = (string)obj;
		goto IL_0035;
		IL_0035:
		switch (text)
		{
		case "BotL2":
			Model.MainBottomLayer2.IsEnabled = false;
			break;
		case "BottomExtra":
			if (Model.MainBottomExtraList.Count > 0)
			{
				Model.MainBottomExtraList.RemoveAt(Model.MainBottomExtraList.Count - 1);
			}
			if (Model.MainBottomExtraList.Count == 0)
			{
				Model.IsMainBottomExtraEnabled = false;
			}
			break;
		case "SideRebar":
			Model.HasSideConstruction = false;
			break;
		case "SingleLegStirrup":
			Model.HasSingleLegStirrup = false;
			SingleStirrupPairs.Clear();
			Model.SingleStirrupPairs.Clear();
			Model.SingleStirrupPairString = string.Empty;
			break;
		case "TopExtra":
			if (Model.MainTopExtraList.Count > 0)
			{
				Model.MainTopExtraList.RemoveAt(Model.MainTopExtraList.Count - 1);
			}
			if (Model.MainTopExtraList.Count == 0)
			{
				Model.IsMainTopExtraEnabled = false;
			}
			break;
		case "TopL2":
			Model.MainTopLayer2.IsEnabled = false;
			break;
		}
		mBFCYZ94g1C();
	}

	private void uyvCYiPHGFN()
	{
		MongBangConfigStorage.MongBangGlobalSettings mongBangGlobalSettings = MongBangConfigStorage.aG3inIb5ZM9();
		if (!string.IsNullOrEmpty(mongBangGlobalSettings.ConfigFolderPath))
		{
			ConfigFolderPath = mongBangGlobalSettings.ConfigFolderPath;
		}
		else
		{
			ConfigFolderPath = MongBangConfigStorage.GFbin2VJefe();
		}
	}

	private void Q88CYeMbNpQ(object object_2)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		if (!string.IsNullOrEmpty(ConfigFolderPath))
		{
			folderBrowserDialog.SelectedPath = ConfigFolderPath;
		}
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ConfigFolderPath = folderBrowserDialog.SelectedPath;
		}
	}

	public void lOnCYlyMbPC(string string_18 = null)
	{
		nvLCY9LCaoX(string_18, bool_27: true);
	}

	private void fskCYM73fk4(string string_18 = null)
	{
		nvLCY9LCaoX(string_18, bool_27: false);
	}

	private void nvLCY9LCaoX(string string_18, bool bool_27)
	{
		if (!string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
		{
			List<string> list = MongBangConfigStorage.LYKin8eFocm(ConfigFolderPath);
			EhOCd09DgKy = true;
			SavedConfigs.Clear();
			foreach (string item in list)
			{
				SavedConfigs.Add(item);
			}
			string text = string_18;
			if (string.IsNullOrEmpty(text) & bool_27)
			{
				if (!string.IsNullOrEmpty(Model?.ElementName) && SavedConfigs.Contains(Model.ElementName))
				{
					text = Model.ElementName;
				}
				else if (SavedConfigs.Count > 0)
				{
					text = SavedConfigs[0];
				}
			}
			if (string.IsNullOrEmpty(text) || !SavedConfigs.Contains(text))
			{
				SelectedConfigName = null;
				EhOCd09DgKy = false;
				ConfigStatusMessage = ((SavedConfigs.Count > 0) ? $"Có {SavedConfigs.Count} mẫu .mbcfg" : "Chưa có mẫu .mbcfg");
			}
			else
			{
				SelectedConfigName = text;
				EhOCd09DgKy = false;
				if (bool_27)
				{
					FwOCYcWtuwd(text);
				}
			}
		}
		else
		{
			EhOCd09DgKy = true;
			SavedConfigs.Clear();
			SelectedConfigName = null;
			EhOCd09DgKy = false;
			ConfigStatusMessage = Strings.Common_Msg_NoConfig;
		}
	}

	public void i3dCYxbRs6F(bool bool_27 = false, string string_18 = null)
	{
		if (Model == null || string.IsNullOrEmpty(ConfigFolderPath))
		{
			return;
		}
		string text;
		if (string.IsNullOrEmpty(string_18))
		{
			text = (string.IsNullOrEmpty(SelectedConfigName) ? (Model.StripMark ?? Model.ElementName) : SelectedConfigName);
		}
		else
		{
			text = string_18;
		}
		if (!string.IsNullOrEmpty(text))
		{
			MongBangConfigStorage.MongBangConfigData object_ = new MongBangConfigStorage.MongBangConfigData
			{
				HostMark = text,
				LastSaved = DateTime.Now,
				SpreadingLow = KmjCYNMlr5k(Model.SpreadingLow),
				SpreadingLowHookLength = Model.SpreadingLowHookLength,
				SpreadingLowHasLeftHook = Model.SpreadingLowHasLeftHook,
				SpreadingLowHasRightHook = Model.SpreadingLowHasRightHook,
				SpreadingHigh = KmjCYNMlr5k(Model.SpreadingHigh),
				MainBottom = KmjCYNMlr5k(Model.MainBottom),
				MainBottomLayer2 = KmjCYNMlr5k(Model.MainBottomLayer2),
				MainBottomExtraList = Model.MainBottomExtraList.Select((MongBangExtraRebar x) => new MongBangConfigStorage.ExtraRebarConfig
				{
					LocationName = x.LocationName,
					Diameter = x.Diameter,
					Quantity = x.Quantity,
					LeftOffset = x.LeftOffset,
					RightOffset = x.RightOffset
				}).ToList(),
				IsMainBottomExtraEnabled = Model.IsMainBottomExtraEnabled,
				MainTop = KmjCYNMlr5k(Model.MainTop),
				MainTopLayer2 = KmjCYNMlr5k(Model.MainTopLayer2),
				MainTopExtraList = Model.MainTopExtraList.Select((MongBangExtraRebar x) => new MongBangConfigStorage.ExtraRebarConfig
				{
					LocationName = x.LocationName,
					Diameter = x.Diameter,
					Quantity = x.Quantity,
					LeftOffset = x.LeftOffset,
					RightOffset = x.RightOffset
				}).ToList(),
				IsMainTopExtraEnabled = Model.IsMainTopExtraEnabled,
				MainStirrup = KmjCYNMlr5k(Model.MainStirrup),
				MainStirrupHook = Model.MainStirrupHook,
				SideBar = KmjCYNMlr5k(Model.SideBar),
				SideTie = KmjCYNMlr5k(Model.SideTie),
				SideTieHook = Model.SideTieHook,
				SingleLegStirrup = KmjCYNMlr5k(Model.SingleLegStirrup),
				SingleStirrupHook = Model.SingleStirrupHook,
				HasSingleLegStirrup = Model.HasSingleLegStirrup,
				UseClosedStirrup = Model.UseClosedStirrup,
				SingleStirrupPairs = Model.SingleStirrupPairs.ToList(),
				HasSideConstruction = Model.HasSideConstruction,
				Cover = Model.Cover,
				RoundingStepMM = Model.RoundingStepMM,
				MainBottomOffsetMM = Model.MainBottomOffsetMM,
				ExtraBottomOffsetMM = Model.ExtraBottomOffsetMM,
				TopZoneRatio = Model.TopZoneRatio,
				BottomZoneRatio = Model.BottomZoneRatio,
				AnchorageTopFactor = Model.AnchorageTopFactor,
				AnchorageBottomFactor = Model.AnchorageBottomFactor,
				AnchorageTopLength = Model.AnchorageTopLength,
				AnchorageBottomLength = Model.AnchorageBottomLength,
				TagParamName = Model.TagParamName,
				TagSpreadingLow = Model.TagSpreadingLow,
				TagSpreadingHigh = Model.TagSpreadingHigh,
				TagMainBottom = Model.TagMainBottom,
				TagMainTop = Model.TagMainTop,
				TagMainStirrup = Model.TagMainStirrup,
				TagMainStirrupDense = Model.TagMainStirrupDense,
				TagMainStirrupSpan = Model.TagMainStirrupSpan,
				TagSideBar = Model.TagSideBar,
				TagSideTie = Model.TagSideTie,
				TagSingleLegStirrup = Model.TagSingleLegStirrup,
				TagSingleLegStirrupDense = Model.TagSingleLegStirrupDense,
				TagSingleLegStirrupSpan = Model.TagSingleLegStirrupSpan,
				TagClosedStirrup = Model.TagClosedStirrup,
				TagMainTopExtra = Model.TagMainTopExtra,
				TagMainBottomExtra = Model.TagMainBottomExtra,
				DirectionXText = Model.DirectionXText,
				DirectionYText = Model.DirectionYText,
				DirectionOtherText = Model.DirectionOtherText,
				SelectedDirectionParameter = Model.SelectedDirectionParameter,
				SpanConfigs = Model.Spans.Select((MongBangStirrupSpan s) => new MongBangConfigStorage.SpanConfig
				{
					Index = s.Index,
					Diameter = s.Diameter,
					LayoutType = s.LayoutType,
					Spacing = s.Spacing,
					SpacingDense = s.SpacingDense
				}).ToList()
			};
			MongBangConfigStorage.cQbinyrsMMs(ConfigFolderPath, text, object_);
			ConfigStatusMessage = (bool_27 ? $"Đã lưu tự động ({DateTime.Now:HH:mm:ss})" : $"Đã lưu mẫu '{text}' ({DateTime.Now:HH:mm:ss})");
			StatusText = ConfigStatusMessage;
			fskCYM73fk4(text);
		}
	}

	private void SpXCYmFwStU()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath))
		{
			System.Windows.MessageBox.Show("Vui lòng chọn thư mục lưu cấu hình trước.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		object obj;
		if (string.IsNullOrEmpty(SelectedConfigName))
		{
			MongBangStripModel model = Model;
			if (model != null)
			{
				obj = model.StripMark;
				if (obj != null)
				{
					goto IL_004d;
				}
			}
			else
			{
				obj = null;
			}
			MongBangStripModel model2 = Model;
			if (model2 == null)
			{
				obj = null;
			}
			else
			{
				obj = model2.ElementName;
				if (obj != null)
				{
					goto IL_004d;
				}
			}
			obj = "MB-01";
		}
		else
		{
			obj = SelectedConfigName;
		}
		goto IL_004d;
		IL_004d:
		string string_ = (string)obj;
		InputDialog inputDialog2 = new InputDialog("Lưu mẫu cấu hình", "Nhập tên mẫu cấu hình mới:", string_);
		if (inputDialog2.ShowDialog() == true)
		{
			string text = inputDialog2.ResponseText?.Trim();
			if (!string.IsNullOrEmpty(text))
			{
				i3dCYxbRs6F(bool_27: false, text);
			}
		}
	}

	private void X51CYj2kxon()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			System.Windows.MessageBox.Show("Thư mục cấu hình không tồn tại hoặc chưa được chọn.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = ConfigFolderPath,
				UseShellExecute = true,
				Verb = "open"
			});
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Không thể mở thư mục: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private MongBangConfigStorage.RebarSettingConfig KmjCYNMlr5k(MongBangRebarItem mongBangRebarItem_0)
	{
		return new MongBangConfigStorage.RebarSettingConfig
		{
			Diameter = mongBangRebarItem_0.Diameter,
			Quantity = mongBangRebarItem_0.Quantity,
			Spacing = mongBangRebarItem_0.Spacing,
			IsEnabled = mongBangRebarItem_0.IsEnabled
		};
	}

	public void FwOCYcWtuwd(string string_18)
	{
		if (Model == null || string.IsNullOrEmpty(ConfigFolderPath) || string.IsNullOrEmpty(string_18))
		{
			ConfigStatusMessage = Strings.Common_Msg_NoConfig;
			return;
		}
		MongBangConfigStorage.MongBangConfigData mongBangConfigData = MongBangConfigStorage.ObGinSHoBdZ(ConfigFolderPath, string_18);
		if (mongBangConfigData != null)
		{
			ConfigStatusMessage = $"Đã tải mẫu '{string_18}' ({mongBangConfigData.LastSaved:dd/MM HH:mm})";
			StatusText = ConfigStatusMessage;
			jttCYTPO8Ix(Model.SpreadingLow, mongBangConfigData.SpreadingLow);
			Model.SpreadingLowHookLength = mongBangConfigData.SpreadingLowHookLength;
			Model.SpreadingLowHasLeftHook = mongBangConfigData.SpreadingLowHasLeftHook;
			Model.SpreadingLowHasRightHook = mongBangConfigData.SpreadingLowHasRightHook;
			jttCYTPO8Ix(Model.SpreadingHigh, mongBangConfigData.SpreadingHigh);
			jttCYTPO8Ix(Model.MainBottom, mongBangConfigData.MainBottom);
			if (mongBangConfigData.MainBottomLayer2 != null)
			{
				jttCYTPO8Ix(Model.MainBottomLayer2, mongBangConfigData.MainBottomLayer2);
			}
			Model.IsMainBottomExtraEnabled = mongBangConfigData.IsMainBottomExtraEnabled;
			if (mongBangConfigData.MainBottomExtraList != null)
			{
				foreach (MongBangConfigStorage.ExtraRebarConfig kBuRNguZVFh in mongBangConfigData.MainBottomExtraList)
				{
					MongBangExtraRebar tdvGTmCE4s93oJLUNXU6 = Model.MainBottomExtraList.FirstOrDefault((MongBangExtraRebar x) => x.LocationName == kBuRNguZVFh.LocationName);
					if (tdvGTmCE4s93oJLUNXU6 != null)
					{
						tdvGTmCE4s93oJLUNXU6.Diameter = kBuRNguZVFh.Diameter;
						tdvGTmCE4s93oJLUNXU6.Quantity = kBuRNguZVFh.Quantity;
						if (kBuRNguZVFh.LeftOffset.HasValue)
						{
							tdvGTmCE4s93oJLUNXU6.LeftOffset = kBuRNguZVFh.LeftOffset.Value;
						}
						if (kBuRNguZVFh.RightOffset.HasValue)
						{
							tdvGTmCE4s93oJLUNXU6.RightOffset = kBuRNguZVFh.RightOffset.Value;
						}
					}
				}
			}
			jttCYTPO8Ix(Model.MainTop, mongBangConfigData.MainTop);
			if (mongBangConfigData.MainTopLayer2 != null)
			{
				jttCYTPO8Ix(Model.MainTopLayer2, mongBangConfigData.MainTopLayer2);
			}
			Model.IsMainTopExtraEnabled = mongBangConfigData.IsMainTopExtraEnabled;
			if (mongBangConfigData.MainTopExtraList != null)
			{
				foreach (MongBangConfigStorage.ExtraRebarConfig J7PRNK3NA2Q in mongBangConfigData.MainTopExtraList)
				{
					MongBangExtraRebar tdvGTmCE4s93oJLUNXU7 = Model.MainTopExtraList.FirstOrDefault((MongBangExtraRebar x) => x.LocationName == J7PRNK3NA2Q.LocationName);
					if (tdvGTmCE4s93oJLUNXU7 != null)
					{
						tdvGTmCE4s93oJLUNXU7.Diameter = J7PRNK3NA2Q.Diameter;
						tdvGTmCE4s93oJLUNXU7.Quantity = J7PRNK3NA2Q.Quantity;
						if (J7PRNK3NA2Q.LeftOffset.HasValue)
						{
							tdvGTmCE4s93oJLUNXU7.LeftOffset = J7PRNK3NA2Q.LeftOffset.Value;
						}
						if (J7PRNK3NA2Q.RightOffset.HasValue)
						{
							tdvGTmCE4s93oJLUNXU7.RightOffset = J7PRNK3NA2Q.RightOffset.Value;
						}
					}
				}
			}
			jttCYTPO8Ix(Model.MainStirrup, mongBangConfigData.MainStirrup);
			Model.MainStirrupHook = mongBangConfigData.MainStirrupHook;
			jttCYTPO8Ix(Model.SideBar, mongBangConfigData.SideBar);
			jttCYTPO8Ix(Model.SideTie, mongBangConfigData.SideTie);
			Model.SideTieHook = mongBangConfigData.SideTieHook;
			jttCYTPO8Ix(Model.SingleLegStirrup, mongBangConfigData.SingleLegStirrup);
			Model.SingleStirrupHook = mongBangConfigData.SingleStirrupHook;
			Model.HasSingleLegStirrup = mongBangConfigData.HasSingleLegStirrup;
			Model.UseClosedStirrup = mongBangConfigData.UseClosedStirrup;
			Model.SingleStirrupPairs = mongBangConfigData.SingleStirrupPairs ?? new List<int[]>();
			SingleStirrupPairs = new ObservableCollection<int[]>(Model.SingleStirrupPairs);
			aVMCYUa2N8w();
			xrHCEcTLJ7U("SingleStirrupPairs");
			Model.HasSideConstruction = mongBangConfigData.HasSideConstruction;
			if (mongBangConfigData.Cover > 0)
			{
				Model.Cover = mongBangConfigData.Cover;
			}
			if (!(mongBangConfigData.RoundingStepMM <= 0.0))
			{
				Model.RoundingStepMM = mongBangConfigData.RoundingStepMM;
			}
			if (!(mongBangConfigData.MainBottomOffsetMM <= 0.0))
			{
				Model.MainBottomOffsetMM = mongBangConfigData.MainBottomOffsetMM;
			}
			if (!(mongBangConfigData.ExtraBottomOffsetMM <= 0.0))
			{
				Model.ExtraBottomOffsetMM = mongBangConfigData.ExtraBottomOffsetMM;
			}
			Model.TopZoneRatio = mongBangConfigData.TopZoneRatio;
			Model.BottomZoneRatio = mongBangConfigData.BottomZoneRatio;
			Model.AnchorageTopFactor = mongBangConfigData.AnchorageTopFactor;
			Model.AnchorageBottomFactor = mongBangConfigData.AnchorageBottomFactor;
			Model.AnchorageTopLength = mongBangConfigData.AnchorageTopLength;
			Model.AnchorageBottomLength = mongBangConfigData.AnchorageBottomLength;
			if (!string.IsNullOrEmpty(mongBangConfigData.TagParamName))
			{
				Model.TagParamName = mongBangConfigData.TagParamName;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.TagSpreadingLow))
			{
				Model.TagSpreadingLow = mongBangConfigData.TagSpreadingLow;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.TagSpreadingHigh))
			{
				Model.TagSpreadingHigh = mongBangConfigData.TagSpreadingHigh;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.TagMainBottom))
			{
				Model.TagMainBottom = mongBangConfigData.TagMainBottom;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.TagMainTop))
			{
				Model.TagMainTop = mongBangConfigData.TagMainTop;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.TagMainStirrup))
			{
				Model.TagMainStirrup = mongBangConfigData.TagMainStirrup;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.TagMainStirrupDense))
			{
				Model.TagMainStirrupDense = mongBangConfigData.TagMainStirrupDense;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.TagMainStirrupSpan))
			{
				Model.TagMainStirrupSpan = mongBangConfigData.TagMainStirrupSpan;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.TagSideBar))
			{
				Model.TagSideBar = mongBangConfigData.TagSideBar;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.TagSideTie))
			{
				Model.TagSideTie = mongBangConfigData.TagSideTie;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.TagSingleLegStirrup))
			{
				Model.TagSingleLegStirrup = mongBangConfigData.TagSingleLegStirrup;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.TagSingleLegStirrupDense))
			{
				Model.TagSingleLegStirrupDense = mongBangConfigData.TagSingleLegStirrupDense;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.TagSingleLegStirrupSpan))
			{
				Model.TagSingleLegStirrupSpan = mongBangConfigData.TagSingleLegStirrupSpan;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.TagClosedStirrup))
			{
				Model.TagClosedStirrup = mongBangConfigData.TagClosedStirrup;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.TagMainTopExtra))
			{
				Model.TagMainTopExtra = mongBangConfigData.TagMainTopExtra;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.TagMainBottomExtra))
			{
				Model.TagMainBottomExtra = mongBangConfigData.TagMainBottomExtra;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.DirectionXText))
			{
				Model.DirectionXText = mongBangConfigData.DirectionXText;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.DirectionYText))
			{
				Model.DirectionYText = mongBangConfigData.DirectionYText;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.DirectionOtherText))
			{
				Model.DirectionOtherText = mongBangConfigData.DirectionOtherText;
			}
			if (!string.IsNullOrEmpty(mongBangConfigData.SelectedDirectionParameter))
			{
				if (!RebarParameterList.Contains(mongBangConfigData.SelectedDirectionParameter))
				{
					RebarParameterList.Add(mongBangConfigData.SelectedDirectionParameter);
				}
				Model.SelectedDirectionParameter = mongBangConfigData.SelectedDirectionParameter;
			}
			if (mongBangConfigData.SpanConfigs != null)
			{
				foreach (MongBangConfigStorage.SpanConfig YdoRN4pboRn in mongBangConfigData.SpanConfigs)
				{
					MongBangStirrupSpan mongBangStirrupSpan = Model.Spans.FirstOrDefault((MongBangStirrupSpan s) => s.Index == YdoRN4pboRn.Index);
					if (mongBangStirrupSpan != null)
					{
						mongBangStirrupSpan.Diameter = YdoRN4pboRn.Diameter;
						mongBangStirrupSpan.LayoutType = YdoRN4pboRn.LayoutType;
						mongBangStirrupSpan.Spacing = YdoRN4pboRn.Spacing;
						mongBangStirrupSpan.SpacingDense = YdoRN4pboRn.SpacingDense;
					}
				}
			}
			xrHCEcTLJ7U("MainAndClosedStirrupHook");
			xrHCEcTLJ7U("GeneralCHook");
			xrHCEcTLJ7U("IsClosedStirrupType");
			xrHCEcTLJ7U("IsOpenCStirrupType");
			ILBCF10UMOS();
			eNHCFKTd76C();
			mBFCYZ94g1C();
		}
		else
		{
			ConfigStatusMessage = "Chưa có cấu hình: " + string_18;
		}
	}

	private void jttCYTPO8Ix(MongBangRebarItem mongBangRebarItem_0, MongBangConfigStorage.RebarSettingConfig rebarSettingConfig_0)
	{
		if (mongBangRebarItem_0 != null && rebarSettingConfig_0 != null)
		{
			mongBangRebarItem_0.Diameter = rebarSettingConfig_0.Diameter;
			mongBangRebarItem_0.Quantity = rebarSettingConfig_0.Quantity;
			mongBangRebarItem_0.Spacing = rebarSettingConfig_0.Spacing;
			if (rebarSettingConfig_0.IsEnabled.HasValue)
			{
				mongBangRebarItem_0.IsEnabled = rebarSettingConfig_0.IsEnabled.Value;
			}
		}
	}

	private void LZQCY3mklIW(object object_2)
	{
		object obj;
		if (string.IsNullOrEmpty(SelectedConfigName))
		{
			MongBangStripModel model = Model;
			if (model != null)
			{
				obj = model.StripMark;
				if (obj != null)
				{
					goto IL_0033;
				}
			}
			else
			{
				obj = null;
			}
			obj = Model?.ElementName;
		}
		else
		{
			obj = SelectedConfigName;
		}
		goto IL_0033;
		IL_0033:
		string text = (string)obj;
		if (!string.IsNullOrEmpty(ConfigFolderPath) && !string.IsNullOrEmpty(text) && System.Windows.MessageBox.Show("Bạn có chắc chắn muốn xóa mẫu cấu hình '" + text + "'?", Strings.Common_Msg_ConfirmDelete, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
		{
			MongBangConfigStorage.JwtinWI8DtQ(ConfigFolderPath, text);
			ConfigStatusMessage = "Đã xóa mẫu '" + text + "'.";
			fskCYM73fk4();
		}
	}

	public void mBFCYZ94g1C()
	{
		if (Model == null)
		{
			return;
		}
		string K9ORNYfTVgT = SelectedRebarItem?.Key;
		string k6gRNFN4fQI = SelectedRebarItem?.Name;
		List<MongBangChecklistItem> list = new List<MongBangChecklistItem>
		{
			new MongBangChecklistItem
			{
				Key = "SpreadingRebar",
				Name = "Thép bản móng",
				Group = "BẢN MÓNG",
				Details = $"Dưới: {Model.SpreadingLow.Diameter}@{Model.SpreadingLow.Spacing} | Trên: {Model.SpreadingHigh.Diameter}@{Model.SpreadingHigh.Spacing}",
				IsEnabled = (Model.SpreadingLow.IsEnabled || Model.SpreadingHigh.IsEnabled),
				Tag = "Spreading"
			},
			new MongBangChecklistItem
			{
				Key = "MainRebar",
				Name = "Thép chủ trên (L1)",
				Group = "THÉP CHỦ DẦM",
				Details = $"{Model.MainTop.Quantity}{Model.MainTop.Diameter} (Lớp 1)",
				IsEnabled = Model.MainTop.IsEnabled,
				Tag = "TopL1"
			},
			new MongBangChecklistItem
			{
				Key = "MainRebar",
				Name = "Thép chủ trên (L2)",
				Group = "THÉP CHỦ DẦM",
				Details = (Model.MainTopLayer2.IsEnabled ? $"{Model.MainTopLayer2.Quantity}{Model.MainTopLayer2.Diameter} (Lớp 2)" : "(Chưa kích hoạt)"),
				IsEnabled = Model.MainTopLayer2.IsEnabled,
				Tag = "TopL2"
			},
			new MongBangChecklistItem
			{
				Key = "MainRebar",
				Name = "Thép chủ dưới (L1)",
				Group = "THÉP CHỦ DẦM",
				Details = $"{Model.MainBottom.Quantity}{Model.MainBottom.Diameter} (Lớp 1)",
				IsEnabled = Model.MainBottom.IsEnabled,
				Tag = "BotL1"
			},
			new MongBangChecklistItem
			{
				Key = "MainRebar",
				Name = "Thép chủ dưới (L2)",
				Group = "THÉP CHỦ DẦM",
				Details = (Model.MainBottomLayer2.IsEnabled ? $"{Model.MainBottomLayer2.Quantity}{Model.MainBottomLayer2.Diameter} (Lớp 2)" : "(Chưa kích hoạt)"),
				IsEnabled = Model.MainBottomLayer2.IsEnabled,
				Tag = "BotL2"
			}
		};
		string details = ((!Model.IsMainBottomExtraEnabled) ? "(Chưa kích hoạt)" : $"{Model.MainBottomExtraList.Count} vị trí ({string.Join(", ", Model.MainBottomExtraList.Select((MongBangExtraRebar x) => $"{x.Quantity}{x.Diameter}"))})");
		list.Add(new MongBangChecklistItem
		{
			Key = "MainBottomExtra",
			Name = "Gia cường gối (dưới)",
			Group = "GIA CƯỜNG DẦM",
			Details = details,
			IsEnabled = Model.IsMainBottomExtraEnabled,
			Tag = "BottomExtra"
		});
		string details2 = (Model.IsMainTopExtraEnabled ? $"{Model.MainTopExtraList.Count} vị trí ({string.Join(", ", Model.MainTopExtraList.Select((MongBangExtraRebar x) => $"{x.Quantity}{x.Diameter}"))})" : "(Chưa kích hoạt)");
		list.Add(new MongBangChecklistItem
		{
			Key = "MainTopExtra",
			Name = "Gia cường nhịp (trên)",
			Group = "GIA CƯỜNG DẦM",
			Details = details2,
			IsEnabled = Model.IsMainTopExtraEnabled,
			Tag = "TopExtra"
		});
		list.Add(new MongBangChecklistItem
		{
			Key = "Stirrup",
			Name = "Thép đai chính dầm",
			Group = "THÉP ĐAI",
			Details = $"{Model.MainStirrup.Diameter} @{Model.MainStirrup.Spacing} (Móc {Model.MainStirrupHook})",
			IsEnabled = Model.MainStirrup.IsEnabled,
			Tag = "MainStirrup"
		});
		list.Add(new MongBangChecklistItem
		{
			Key = "SideRebar",
			Name = "Thép sườn & đai hông",
			Group = "CẤU TẠO HÔNG",
			Details = (Model.HasSideConstruction ? $"2 bên {Model.SideBar.Quantity}{Model.SideBar.Diameter} | Đai C {Model.SideTie.Diameter}@{Model.SideTie.Spacing}" : "(Chưa kích hoạt)"),
			IsEnabled = Model.HasSideConstruction,
			Tag = "SideRebar"
		});
		bool flag = Model.SingleStirrupPairs != null && Model.SingleStirrupPairs.Any((int[] p) => p[0] != p[1]);
		bool flag2 = Model.SingleStirrupPairs != null && Model.SingleStirrupPairs.Any((int[] p) => p[0] == p[1]);
		string name;
		if (flag & flag2)
		{
			name = "Đai kín & C kết hợp";
		}
		else
		{
			name = (flag ? "Đai kín lồng trong" : "Đai C móc đứng 180°");
		}
		string text = (string.IsNullOrWhiteSpace(Model.SingleStirrupPairString) ? "Chưa chọn" : Model.SingleStirrupPairString);
		string details3 = (Model.HasSingleLegStirrup ? ("Nhánh [" + text + "] " + Model.SingleLegStirrup.Diameter) : "(Chưa kích hoạt)");
		list.Add(new MongBangChecklistItem
		{
			Key = "SingleLegStirrup",
			Name = name,
			Group = "ĐAI CẤU TẠO",
			Details = details3,
			IsEnabled = Model.HasSingleLegStirrup,
			Tag = "SingleLegStirrup"
		});
		RebarItems.Clear();
		foreach (MongBangChecklistItem iVVRNpjRgug in list)
		{
			iVVRNpjRgug.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				if (e.PropertyName == "IsEnabled")
				{
					lcuCYPA8rmd(iVVRNpjRgug);
				}
			};
			RebarItems.Add(iVVRNpjRgug);
		}
		if (CurrentMode == "GeneralSettings")
		{
			JoWCpABW97m = null;
			xrHCEcTLJ7U("SelectedRebarItem");
			return;
		}
		MongBangChecklistItem mongBangChecklistItem2 = RebarItems.FirstOrDefault((MongBangChecklistItem x) => x.Name == k6gRNFN4fQI) ?? RebarItems.FirstOrDefault((MongBangChecklistItem x) => x.Key == K9ORNYfTVgT) ?? RebarItems.FirstOrDefault();
		if (mongBangChecklistItem2 != null)
		{
			JoWCpABW97m = mongBangChecklistItem2;
			xrHCEcTLJ7U("SelectedRebarItem");
		}
	}

	private void lcuCYPA8rmd(MongBangChecklistItem mongBangChecklistItem_1)
	{
		if (mongBangChecklistItem_1 == null || mongBangChecklistItem_1.Tag == null || Model == null)
		{
			return;
		}
		string text = mongBangChecklistItem_1.Tag.ToString();
		bool isEnabled = mongBangChecklistItem_1.IsEnabled;
		if (text == null)
		{
			return;
		}
		switch (text.Length)
		{
		case 11:
			switch (text[0])
			{
			case 'M':
				if (text == "MainStirrup")
				{
					Model.MainStirrup.IsEnabled = isEnabled;
				}
				break;
			case 'B':
				if (text == "BottomExtra")
				{
					Model.IsMainBottomExtraEnabled = isEnabled;
				}
				break;
			}
			break;
		case 5:
			switch (text[0])
			{
			case 'T':
				if (!(text == "TopL1"))
				{
					if (text == "TopL2")
					{
						Model.MainTopLayer2.IsEnabled = isEnabled;
					}
				}
				else
				{
					Model.MainTop.IsEnabled = isEnabled;
				}
				break;
			case 'B':
				if (text == "BotL1")
				{
					Model.MainBottom.IsEnabled = isEnabled;
				}
				else if (text == "BotL2")
				{
					Model.MainBottomLayer2.IsEnabled = isEnabled;
				}
				break;
			}
			break;
		case 8:
			if (text == "TopExtra")
			{
				Model.IsMainTopExtraEnabled = isEnabled;
			}
			break;
		case 9:
			switch (text[1])
			{
			case 'p':
				if (text == "Spreading")
				{
					Model.SpreadingLow.IsEnabled = isEnabled;
					Model.SpreadingHigh.IsEnabled = isEnabled;
				}
				break;
			case 'i':
				if (text == "SideRebar")
				{
					Model.HasSideConstruction = isEnabled;
				}
				break;
			}
			break;
		case 16:
			if (text == "SingleLegStirrup")
			{
				Model.HasSingleLegStirrup = isEnabled;
			}
			break;
		}
	}

	public void vBLCYRJ10QG()
	{
		if (Model != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("=== KẾT QUẢ KIỂM TRA QUY CÁCH BỐ TRÍ CỐT THÉP ===");
			stringBuilder.AppendLine();
			double beamWidth = Model.BeamWidth;
			double num = Model.Cover;
			double result = 8.0;
			double.TryParse((Model.MainStirrup.Diameter ?? string.Empty).Replace("D", "").Replace("d", ""), out result);
			double result2 = 16.0;
			double.TryParse((Model.MainTop.Diameter ?? string.Empty).Replace("D", "").Replace("d", ""), out result2);
			int quantity = Model.MainTop.Quantity;
			double num2 = beamWidth - 2.0 * num - 2.0 * result;
			if (quantity > 1 && !(num2 <= 0.0))
			{
				double num3 = (num2 - (double)quantity * result2) / (double)(quantity - 1);
				stringBuilder.AppendLine($"• Thép chủ trên L1 ({quantity}{Model.MainTop.Diameter}): Khoảng hở s = {num3:F1} mm " + ((num3 < 30.0) ? "-> CẢNH BÁO (< 30mm)" : "-> ĐẠT (>= 30mm)"));
			}
			double result3 = 20.0;
			double.TryParse((Model.MainBottom.Diameter ?? string.Empty).Replace("D", "").Replace("d", ""), out result3);
			int quantity2 = Model.MainBottom.Quantity;
			if (quantity2 > 1 && num2 > 0.0)
			{
				double num4 = (num2 - (double)quantity2 * result3) / (double)(quantity2 - 1);
				stringBuilder.AppendLine($"• Thép chủ dưới L1 ({quantity2}{Model.MainBottom.Diameter}): Khoảng hở s = {num4:F1} mm " + ((num4 < 30.0) ? "-> CẢNH BÁO (< 30mm)" : "-> ĐẠT (>= 30mm)"));
			}
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(23, 2, stringBuilder2);
			handler.AppendLiteral("• Thép đai chính: ");
			handler.AppendFormatted(Model.MainStirrup.Diameter);
			handler.AppendLiteral(" @");
			handler.AppendFormatted(Model.MainStirrup.Spacing);
			handler.AppendLiteral(" mm");
			stringBuilder3.AppendLine(ref handler);
			if (!Model.HasSingleLegStirrup)
			{
				stringBuilder.AppendLine("• Đai cấu tạo: Chưa kích hoạt");
			}
			else
			{
				string value = (Model.UseClosedStirrup ? "Đai kín lồng trong" : "Đai C móc đứng 180°");
				string value2 = (string.IsNullOrWhiteSpace(Model.SingleStirrupPairString) ? "Chưa nhập" : Model.SingleStirrupPairString);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(29, 3, stringBuilder2);
				handler.AppendLiteral("• Đai cấu tạo: ");
				handler.AppendFormatted(value);
				handler.AppendLiteral(" (");
				handler.AppendFormatted(Model.SingleLegStirrup.Diameter);
				handler.AppendLiteral(") - Nhánh [");
				handler.AppendFormatted(value2);
				handler.AppendLiteral("]");
				stringBuilder4.AppendLine(ref handler);
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(35, 4, stringBuilder2);
			handler.AppendLiteral("• Thép bản móng: Dưới ");
			handler.AppendFormatted(Model.SpreadingLow.Diameter);
			handler.AppendLiteral("@");
			handler.AppendFormatted(Model.SpreadingLow.Spacing);
			handler.AppendLiteral("mm, Trên ");
			handler.AppendFormatted(Model.SpreadingHigh.Diameter);
			handler.AppendLiteral("@");
			handler.AppendFormatted(Model.SpreadingHigh.Spacing);
			handler.AppendLiteral("mm");
			stringBuilder5.AppendLine(ref handler);
			System.Windows.MessageBox.Show(stringBuilder.ToString(), "Kiểm Tra Cốt Thép Móng Băng", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	[CompilerGenerated]
	private void AMUCYJT0X3t(string string_18)
	{
		if (!string.IsNullOrEmpty(string_18))
		{
			StatusText = string_18;
		}
	}

	[CompilerGenerated]
	private void G63CYDw2Khm(object object_2)
	{
		F0iCAHPhJZV();
	}

	[CompilerGenerated]
	private void LcqCYbLmgLL(object object_2)
	{
		Rm9CAUhVlqK(bool_27: false);
	}

	[CompilerGenerated]
	private void SF8CYvIfdEN(object object_2)
	{
		Rm9CAUhVlqK(bool_27: true);
	}

	[CompilerGenerated]
	private void m6BCYB12CJb(object object_2)
	{
		EA0CACEGIOH();
	}

	[CompilerGenerated]
	private void RpJCYG3ukx0(object object_2)
	{
		bf2CAioKTdn();
	}

	[CompilerGenerated]
	private void LY4CYhTRaUE(object object_2)
	{
		IsPickLengthModeActive = !IsPickLengthModeActive;
	}

	[CompilerGenerated]
	private void l8QCYw6Qtx5(object object_2)
	{
		IsDrawStripModeActive = !IsDrawStripModeActive;
	}

	[CompilerGenerated]
	private void ddlCYQotFKu(object object_2)
	{
		PlanToolMode = MongBangPlanToolMode.Select;
	}

	[CompilerGenerated]
	private void HL1CY6ryHK9(object object_2)
	{
		OSJCA019B4w(object_2 as MongBangSupport);
	}

	[CompilerGenerated]
	private void iOrCYrdSIbr(object object_2)
	{
		OSJCA019B4w(SelectedSupportItem);
	}

	[CompilerGenerated]
	private void v6hCYXikfLm(object object_2)
	{
		hNxCA2DdYsg();
	}

	[CompilerGenerated]
	private void w6UCY0Hrl94(object object_2)
	{
		KpgCAfXwJUy();
	}

	[CompilerGenerated]
	private void tysCY2T54mF(object object_2)
	{
		Yn4CF461CSC();
	}

	[CompilerGenerated]
	private void KmgCYfei6Ng(object object_2)
	{
		sc1CFomuDks();
	}

	[CompilerGenerated]
	private void f0tCYIO455t(object object_2)
	{
		QptCd5jhbSm?.Invoke();
	}

	[CompilerGenerated]
	private void bNtCYy8CjXL(object object_2)
	{
		LgdCdu7Od8I?.Invoke();
	}

	[CompilerGenerated]
	private void yqhCYSqAHt9(object object_2)
	{
		UKHCAI5BKth();
	}

	[CompilerGenerated]
	private void FslCYWu1IiT(object object_2)
	{
		if (int.TryParse(object_2?.ToString(), out var result))
		{
			ActiveWorkspaceTabIndex = result;
			xrHCEcTLJ7U("IsScheduleWorkspaceActive");
			if (ActiveWorkspaceTabIndex == 2)
			{
				eKwCFjkPrJX(bool_27: false);
			}
		}
	}

	[CompilerGenerated]
	private void u0lCY8YmMqW(object object_2)
	{
		c41CAyqClBO();
	}

	[CompilerGenerated]
	private void kmZCY5GpsDd(object object_2)
	{
		o5NCAWqvgmg();
	}

	[CompilerGenerated]
	private void HTHCYubG61k(object object_2)
	{
		bsxCA8DmTs3();
	}

	[CompilerGenerated]
	private void snaCY1hB0Sd(object object_2)
	{
		V3GCA5Gnbb3();
	}

	[CompilerGenerated]
	private void im9CY7RJVfh(object object_2)
	{
		qLnCAOthCve();
	}

	[CompilerGenerated]
	private void rXUCYOZCajT(object object_2)
	{
		jpnCAgSP8GW();
	}

	[CompilerGenerated]
	private void KTtCYqISHrE(object object_2)
	{
		bO5CAKNyufh();
	}

	[CompilerGenerated]
	private void ChgCYgZjLjA(object object_2)
	{
		AoiCAE6f4wV();
	}

	[CompilerGenerated]
	private void WsrCYaRFhLY(object object_2)
	{
		Ho4CA4aUXXI();
	}

	[CompilerGenerated]
	private void D11CYKDOnMH(object object_2)
	{
		LtGCAoJPR9A();
	}

	[CompilerGenerated]
	private void JkCCYEPldAw(object object_2)
	{
		mo3CAkYn8b9();
	}

	[CompilerGenerated]
	private void QrOCY42Mw8g(object object_2)
	{
		abCCAF465ia();
	}

	[CompilerGenerated]
	private void S0FCYoE8Fnw(object object_2)
	{
		BokCADuqmtw(bool_27: true);
	}

	[CompilerGenerated]
	private void bv7CYkeDTdh(object object_2)
	{
		BokCADuqmtw(bool_27: false);
	}

	[CompilerGenerated]
	private void T9QCYA7uYaA(object object_2)
	{
		IsScheduleWorkspaceActive = true;
	}

	[CompilerGenerated]
	private void rQ4CYFf7yIw(object object_2)
	{
		McHCFHVrbiV();
	}

	[CompilerGenerated]
	private void vwyCYYxVRPW(object object_2)
	{
		IsPickTitleBlockRegionMode = !IsPickTitleBlockRegionMode;
	}

	[CompilerGenerated]
	private void cI7CYdrPwkH(object object_2)
	{
		yQZCA7DooxT();
	}

	[CompilerGenerated]
	private void dofCYpT44AM(object object_2)
	{
		GjOCFUPQNlH();
	}

	[CompilerGenerated]
	private void pNCCYtU880G(object object_2)
	{
		rfSCFiEFURQ();
	}

	[CompilerGenerated]
	private void xPOCYz21bay(object object_2)
	{
		Q0wCFe8aMiC();
	}

	[CompilerGenerated]
	private void Yo4CdVhD3Np(object object_2)
	{
		FUlCFlYlkdW(bool_27: false);
	}

	[CompilerGenerated]
	private void X7mCdnoO5oI(object object_2)
	{
		FUlCFlYlkdW(bool_27: true);
	}

	[CompilerGenerated]
	private void oNtCdsP5u9t(object object_2)
	{
		I3OCFTchM0Q();
	}

	[CompilerGenerated]
	private void NEOCdH5boeE(object object_2)
	{
		WXxCFZgSDjZ();
	}

	[CompilerGenerated]
	private void K8jCdUAXlrO(object object_2)
	{
		string text = object_2?.ToString();
		if (!string.IsNullOrEmpty(text))
		{
			CurrentMode = text;
			if (text == "GeneralSettings")
			{
				SelectedRebarItem = null;
			}
		}
	}

	[CompilerGenerated]
	private void gEmCdL30xD5(object object_2)
	{
		MongBangExtraRebar tdvGTmCE4s93oJLUNXU6 = new MongBangExtraRebar($"Nhịp {Model.MainTopExtraList.Count + 1}", Model.MainTop.Diameter, 2);
		dhxCFFx0orH(tdvGTmCE4s93oJLUNXU6);
		Model.MainTopExtraList.Add(tdvGTmCE4s93oJLUNXU6);
		mBFCYZ94g1C();
	}

	[CompilerGenerated]
	private void zhvCdCvlDxs(object object_2)
	{
		if (object_2 is MongBangExtraRebar item)
		{
			Model.MainTopExtraList.Remove(item);
			mBFCYZ94g1C();
		}
	}

	[CompilerGenerated]
	private void cB5CdiHAsgL(object object_2)
	{
		if (object_2 is MongBangExtraRebar tdvGTmCE4s93oJLUNXU5_)
		{
			dhxCFFx0orH(tdvGTmCE4s93oJLUNXU5_);
		}
	}

	[CompilerGenerated]
	private void bqKCdexnxQ3(object object_2)
	{
		MongBangExtraRebar tdvGTmCE4s93oJLUNXU6 = new MongBangExtraRebar($"Trục {Model.MainBottomExtraList.Count + 1}", Model.MainBottom.Diameter, 2);
		DBwCFY5vchf(tdvGTmCE4s93oJLUNXU6);
		Model.MainBottomExtraList.Add(tdvGTmCE4s93oJLUNXU6);
		mBFCYZ94g1C();
	}

	[CompilerGenerated]
	private void olUCdl1rH70(object object_2)
	{
		if (object_2 is MongBangExtraRebar item)
		{
			Model.MainBottomExtraList.Remove(item);
			mBFCYZ94g1C();
		}
	}

	[CompilerGenerated]
	private void jpjCdMlhInl(object object_2)
	{
		if (object_2 is MongBangExtraRebar tdvGTmCE4s93oJLUNXU5_)
		{
			DBwCFY5vchf(tdvGTmCE4s93oJLUNXU5_);
		}
	}

	[CompilerGenerated]
	private void DNeCd9XJY8K(object object_2)
	{
		WqXCFAYiBx5();
	}

	[CompilerGenerated]
	private void vwrCdxryGpK(object object_2)
	{
		vBLCYRJ10QG();
	}

	[CompilerGenerated]
	private void CPDCdmZAJQ1(object object_2)
	{
		SingleStirrupPairs.Clear();
		Model.SingleStirrupPairs.Clear();
		Model.SingleStirrupPairString = string.Empty;
		mBFCYZ94g1C();
		if (ActiveWorkspaceTabIndex == 1)
		{
			z6mCAYomB6f(bool_27: false);
		}
	}

	[CompilerGenerated]
	private void EXuCdjJ5sC9(object object_2)
	{
		i3dCYxbRs6F();
	}

	[CompilerGenerated]
	private void kHyCdN2U1JJ(object object_2)
	{
		SpXCYmFwStU();
	}

	[CompilerGenerated]
	private void GKYCdcIMPwb(object object_2)
	{
		X51CYj2kxon();
	}

	[CompilerGenerated]
	private void vyOCdTb358M(object object_2)
	{
		fskCYM73fk4();
	}

	[CompilerGenerated]
	private void zoDCdZOMPFb()
	{
		eKwCFjkPrJX(bool_27: true);
	}

	[CompilerGenerated]
	private void kSwCdPA70BX(IReadOnlyList<RebarScheduleRowItem> ireadOnlyList_0)
	{
		ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(ConfigFolderPath ?? string.Empty, tnKCdBYsqED, "MONG_BANG");
		object obj;
		if (ireadOnlyList_0 != null)
		{
			obj = (ireadOnlyList_0 as IList<RebarScheduleRowItem>) ?? ireadOnlyList_0.ToList();
		}
		else
		{
			IList<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
			obj = list;
		}
		IList<RebarScheduleRowItem> ilist_ = (IList<RebarScheduleRowItem>)obj;
		shopDomainSyncState.ScheduleOverrides = ShopDomainSyncService.PcesN29V71f(ilist_, shopDomainSyncState.ScheduleOverrides);
		ShopDomainSyncService.txQsNhpcOuh(ConfigFolderPath ?? string.Empty, tnKCdBYsqED, shopDomainSyncState);
	}

	[CompilerGenerated]
	private void Q4sCdRoodnI()
	{
		ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(ConfigFolderPath ?? string.Empty, tnKCdBYsqED, "MONG_BANG");
		shopDomainSyncState.ScheduleOverrides?.Clear();
		ShopDomainSyncService.txQsNhpcOuh(ConfigFolderPath ?? string.Empty, tnKCdBYsqED, shopDomainSyncState);
		eKwCFjkPrJX(bool_27: false);
	}

	[CompilerGenerated]
	private void KMlCdJynmWa(Window window_0, ScheduleExportRequest scheduleExportRequest_0)
	{
		X6nCFNISwTI(scheduleExportRequest_0);
	}

	[CompilerGenerated]
	private void WIcCdDKhmKX(Window window_0)
	{
		MongBangScheduleManagerVM.ExportRevitScheduleDraftingCommand?.Execute(window_0);
	}

	internal static bool vYuk5Hwp77QcXN7uX6C0()
	{
		return jQJC3ewp1y7vt75UJGsp == null;
	}
}
