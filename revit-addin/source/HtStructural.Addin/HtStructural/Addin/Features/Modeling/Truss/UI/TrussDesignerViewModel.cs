using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using HtStructural.Addin.Features.Modeling.Truss.Models;
using HtStructural.Addin.Features.Modeling.Truss.ViewModels;
using HtStructural.Addin.Features.Setup.Management;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public class TrussDesignerViewModel : INotifyPropertyChanged
{
	private readonly TrussTemplateGeometryBuilder rkJli6v3JdC = new TrussTemplateGeometryBuilder();

	[CompilerGenerated]
	private Action B1clircUOXe;

	[CompilerGenerated]
	private readonly ObservableCollection<TrussPreset> f3PliXq4FXm = new ObservableCollection<TrussPreset>();

	private TrussPreset OY0li0AnJyJ;

	private double QEHli2M9Kqc = 3.0;

	private double zCblifx7B4t = 9.5;

	private bool bwEliICN20M = true;

	private readonly GussetPlateCalculator ypFliySNElo = new GussetPlateCalculator();

	[CompilerGenerated]
	private Action duTliSAf17c;

	private TrussNodeData MGBliW6ddua;

	private GussetJointConfig Pocli8aCbBo = new GussetJointConfig();

	private bool MkVli5A25Wq = true;

	private double mowliueDlTN = 10.0;

	private double ToWli1KQsUr = 40.0;

	private double jWpli7HXt9d = 20.0;

	private double qIkliOcOO7n = 150.0;

	private string DcGliqUZh0n = "Đa giác tự động (Convex Polygon)";

	private GussetChordAttachment xdIligWW6g8;

	private double uDFliaXbOPd = 15.0;

	private double VQgliKH8o4L = 15.0;

	[CompilerGenerated]
	private readonly Dictionary<int, GussetJointConfig> p5wliEsms20 = new Dictionary<int, GussetJointConfig>();

	private TrussTemplateType Aeeli4VcTdA;

	private double c13liofBpTe = 18000.0;

	private double y1MlikXeVQg = 1500.0;

	private double lr9liApVeRY = 2800.0;

	private double VZjliFs8cwr = 1500.0;

	private int r0sliYNkrWn = 8;

	private double P2YlidFU6QC;

	private double jswlipX2ksu;

	private double a8dlitnjRCl;

	private double v28lizme9TL;

	private bool UoSleV701Tx;

	private bool VbClenVHh3a;

	private double ntPlesR1f9J;

	[CompilerGenerated]
	private readonly ObservableCollection<SteelProfile> XSuleHh0BMA = new ObservableCollection<SteelProfile>();

	[CompilerGenerated]
	private ICollectionView AGpleUMtNB7;

	private string re0leLk8MLw = "Tất Cả";

	private SteelProfile wOpleC24PSL;

	private SteelProfile vPTleiwGyIZ;

	private SteelProfile ku0leea77mQ;

	private SteelProfile jjilelCUeyk;

	[CompilerGenerated]
	private readonly ObservableCollection<TrussNodeData> oOLleMUoIhK = new ObservableCollection<TrussNodeData>();

	[CompilerGenerated]
	private readonly ObservableCollection<TrussMemberData> hsHle9sGgSh = new ObservableCollection<TrussMemberData>();

	[CompilerGenerated]
	private readonly ObservableCollection<TrussProfileSummaryItem> WLmlexJf6c9 = new ObservableCollection<TrussProfileSummaryItem>();

	private double lR3lemWGsL0;

	private double uWdlejZKNPD;

	private string acHleN7jfIw = "HỘP 100x100x3.2";

	private bool j6elecOJDrI;

	private bool aWKleTyE9gj = true;

	private string YIGle3pGpcP = "BOX_RECT";

	[CompilerGenerated]
	private double rS2leZWNuUF;

	[CompilerGenerated]
	private double bcAlePyD68l;

	[CompilerGenerated]
	private double s9OleRfsbio;

	[CompilerGenerated]
	private double TSLleJEL1L3;

	private bool TcmleDM2OVr;

	[CompilerGenerated]
	private Action zsPlebc4Y1C;

	private double OyvlevxFWxe = 100.0;

	private double ahMleB35cg1 = 100.0;

	private double YpOleGUFVZB = 3.2;

	private double l4OleheWfAW = 3.2;

	private double Ud0lewBrwRH = 8.0;

	[CompilerGenerated]
	private readonly ICommand r35leQ4XQyv;

	[CompilerGenerated]
	private readonly ICommand BG6le6jrm4N;

	[CompilerGenerated]
	private readonly ICommand ujvlerxSZcd;

	private TrussWebPattern VkbleXdEisx;

	private bool gElle0mNaYN = true;

	[CompilerGenerated]
	private readonly ObservableCollection<CustomWebLink> lA5le2Uj1ew = new ObservableCollection<CustomWebLink>();

	private string WNclefKhFMU = string.Empty;

	private bool pNIleI6nLb4;

	[CompilerGenerated]
	private Action? d59leyVVMeh;

	[CompilerGenerated]
	private Action? hUWleS5Qn9t;

	[CompilerGenerated]
	private readonly Dictionary<int, ConnectionModel> xmAleWEshr3 = new Dictionary<int, ConnectionModel>();

	private TrussShopDrawingData? jbXle87au7d;

	private bool JlIle58wIO3;

	private bool hdgleupt2Hp = true;

	[CompilerGenerated]
	private readonly ObservableCollection<TrussSheetPreviewItem> PcFle1cexAw = new ObservableCollection<TrussSheetPreviewItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<TrussDrawingViewItem> CJfle7eID6n = new ObservableCollection<TrussDrawingViewItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<TrussDrawingViewItem> AE4leO24o2l = new ObservableCollection<TrussDrawingViewItem>();

	private TrussSheetPreviewItem? M9jleqYxuDP;

	private TrussDrawingViewItem? dmwleg2WDTP;

	private TrussDrawingViewItem? PfKleamtmSk;

	private bool wqYleKcBh3W = true;

	private bool vbgleEuYDEW = true;

	private bool lVnle4K0voT = true;

	private bool EDPleogbvXP;

	private int VEOlekQDWxr;

	private bool PRBleAm1OJl = true;

	private bool dLBleFQ2bjI = true;

	private bool e4TleYCweec = true;

	private bool BRaledM4vLE = true;

	private bool hDplepYdCGV = true;

	private bool xcVletQRbgJ = true;

	private List<DrawingSheetPage> pellezyOV11 = new List<DrawingSheetPage>();

	private int UkOllVX4xmR;

	private string bGbllnSAeGN = "Sẵn sàng xem trước bản vẽ 2D / 3D.";

	[CompilerGenerated]
	private readonly TrussLoadModel tf1llsRfasK = new TrussLoadModel();

	[CompilerGenerated]
	private Action vunllHoudBn;

	private bool y8FllUBB85u;

	[CompilerGenerated]
	private readonly ObservableCollection<string> vZXllLMqbPI = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> PN7llCWF1Yq = new ObservableCollection<string>();

	private TrussLoadPattern usLllipah7G;

	[CompilerGenerated]
	private readonly ObservableCollection<TrussNodalLoad> RXpllecOcQu = new ObservableCollection<TrussNodalLoad>();

	[CompilerGenerated]
	private readonly ObservableCollection<TrussMemberLoad> wxollllS4rA = new ObservableCollection<TrussMemberLoad>();

	private double gcbllMcYnJC;

	private double EAsll91FOPI = -10.0;

	private double T0kllxmqKNU;

	private double pKPllmJSsDT = 0.6;

	private double EuelljaqmBd = 6.0;

	private double n8dllNWbwvy = 2.0;

	private TrussSupportType XXnllcMI8AJ = TrussSupportType.Pinned;

	[CompilerGenerated]
	private readonly bool[] RDCllTG52Rc = new bool[6] { true, true, true, true, false, true };

	private string yqnll3dCiwi = string.Empty;

	[CompilerGenerated]
	private ICommand v0OllZ8d4oU;

	[CompilerGenerated]
	private ICommand JShllPNVGP4;

	[CompilerGenerated]
	private ICommand TFIllRaMKIi;

	[CompilerGenerated]
	private ICommand HxhllJBOouR;

	[CompilerGenerated]
	private ICommand pnJllD2aGUv;

	[CompilerGenerated]
	private ICommand SG6llbGxxj7;

	[CompilerGenerated]
	private ICommand fK7llv68Imk;

	[CompilerGenerated]
	private ICommand hogllBSnqpC;

	[CompilerGenerated]
	private ICommand NRxllGuFYLr;

	[CompilerGenerated]
	private ICommand kfallhI8eDk;

	[CompilerGenerated]
	private ICommand zIOllwVlqcx;

	[CompilerGenerated]
	private ICommand Cm6llQ2ZCrb;

	[CompilerGenerated]
	private ICommand Miull6pT47w;

	[CompilerGenerated]
	private ICommand L7fllrroYrF;

	[CompilerGenerated]
	private ICommand voellXP7scj;

	[CompilerGenerated]
	private ICommand a3nll0Ka4ax;

	[CompilerGenerated]
	private ICommand TDsll2uMY8y;

	[CompilerGenerated]
	private ICommand Ag9llfTVawA;

	[CompilerGenerated]
	private ICommand neZllInMKr9;

	[CompilerGenerated]
	private ICommand tcSllyKC7bw;

	[CompilerGenerated]
	private ICommand rHNllSS8KWu;

	[CompilerGenerated]
	private ICommand pEillWffqGj;

	[CompilerGenerated]
	private ICommand CMLll8wMVnX;

	[CompilerGenerated]
	private ICommand dq8ll576rQY;

	[CompilerGenerated]
	private ICommand noplluS8f75;

	[CompilerGenerated]
	private ICommand fCqll1Y8Qph;

	[CompilerGenerated]
	private ICommand PPrll75DDSe;

	private TrussLoadCombo QDXllOB4SOd;

	private readonly TrussWindLoadInput FpRllqe2EP8 = new TrussWindLoadInput();

	private string AcpllgwAeVn = string.Empty;

	private readonly TrussShopDrawingOptions V5QllaT5Dok = new TrussShopDrawingOptions();

	[CompilerGenerated]
	private readonly ObservableCollection<double> g5LllKkZF5y = new ObservableCollection<double>
	{
		20.0, 25.0, 30.0, 40.0, 50.0, 60.0, 75.0, 100.0, 125.0, 150.0,
		200.0
	};

	[CompilerGenerated]
	private readonly ObservableCollection<double> iSallE55kMj = new ObservableCollection<double> { 5.0, 8.0, 10.0, 12.0, 15.0, 20.0, 25.0 };

	[CompilerGenerated]
	private readonly ObservableCollection<int> ynbll4Knqul = new ObservableCollection<int> { 1, 2, 4 };

	[CompilerGenerated]
	private readonly ObservableCollection<double> XZIlloe0dfH = new ObservableCollection<double> { 1.5, 1.8, 2.0, 2.2, 2.5, 3.0 };

	private bool DBQllkZyg5M = true;

	[CompilerGenerated]
	private readonly ObservableCollection<TrussEtabsProcessInfo> TivllA587Nh = new ObservableCollection<TrussEtabsProcessInfo>();

	private TrussEtabsProcessInfo FEIllFR5B22;

	[CompilerGenerated]
	private readonly ObservableCollection<string> jCsllYlmA1i = new ObservableCollection<string> { "CCT34", "CCT38", "SS400", "A36", "Q345" };

	private bool nSYlldjZKUk = true;

	private bool O3PllpZ0NtI;

	private string h6nllthjma3;

	private string Bl0llz0OEqD = string.Empty;

	private bool mIvlMVuqU0v;

	private bool WeilMnkAkcW;

	[CompilerGenerated]
	private ICommand aa8lMsnFcwj;

	private bool MG7lMHc2ls2 = true;

	[CompilerGenerated]
	private readonly ObservableCollection<RobotProcessInfo> ULGlMUNQwC1 = new ObservableCollection<RobotProcessInfo>();

	private RobotProcessInfo UbglMLZt24t;

	private bool WpLlMCrh36g = true;

	private bool PK8lMicwRuG;

	private string KVslMe2W7Rv;

	private string XyslMlxcHHs = string.Empty;

	private bool xE1lMM1IsKc;

	private bool HrNlM93GPfW;

	private static object EM2LRCQvVaHACvhFmwpZ;

	public ObservableCollection<TrussPreset> Presets
	{
		[CompilerGenerated]
		get
		{
			return f3PliXq4FXm;
		}
	}

	public TrussPreset SelectedPreset
	{
		get
		{
			return OY0li0AnJyJ;
		}
		set
		{
			OY0li0AnJyJ = value;
			u8BlLk8omE9("SelectedPreset");
			if (value != null)
			{
				EeWlLuD6TWj(value);
			}
		}
	}

	public double LabelOffset
	{
		get
		{
			return QEHli2M9Kqc;
		}
		set
		{
			QEHli2M9Kqc = value;
			u8BlLk8omE9("LabelOffset");
			B1clircUOXe?.Invoke();
		}
	}

	public double LabelFontSize
	{
		get
		{
			return zCblifx7B4t;
		}
		set
		{
			zCblifx7B4t = value;
			u8BlLk8omE9("LabelFontSize");
			B1clircUOXe?.Invoke();
		}
	}

	public bool ShowRealProfiles
	{
		get
		{
			return bwEliICN20M;
		}
		set
		{
			bwEliICN20M = value;
			u8BlLk8omE9("ShowRealProfiles");
			B1clircUOXe?.Invoke();
		}
	}

	public TrussNodeData SelectedGussetNode
	{
		get
		{
			return MGBliW6ddua;
		}
		set
		{
			MGBliW6ddua = value;
			u8BlLk8omE9("SelectedGussetNode");
			VjclL6duPod();
		}
	}

	public GussetJointConfig CurrentGussetJoint
	{
		get
		{
			return Pocli8aCbBo;
		}
		set
		{
			Pocli8aCbBo = value;
			u8BlLk8omE9("CurrentGussetJoint");
		}
	}

	public bool CreateGussetPlates
	{
		get
		{
			return MkVli5A25Wq;
		}
		set
		{
			MkVli5A25Wq = value;
			u8BlLk8omE9("CreateGussetPlates");
			B1clircUOXe?.Invoke();
			duTliSAf17c?.Invoke();
		}
	}

	public double GussetPlateThickness
	{
		get
		{
			return mowliueDlTN;
		}
		set
		{
			mowliueDlTN = value;
			u8BlLk8omE9("GussetPlateThickness");
			GussetJointsCache.Clear();
			VjclL6duPod();
		}
	}

	public double GussetMemberClearanceGap
	{
		get
		{
			return ToWli1KQsUr;
		}
		set
		{
			ToWli1KQsUr = value;
			u8BlLk8omE9("GussetMemberClearanceGap");
			GussetJointsCache.Clear();
			VjclL6duPod();
		}
	}

	public double GussetEdgeClearanceGap
	{
		get
		{
			return jWpli7HXt9d;
		}
		set
		{
			jWpli7HXt9d = value;
			u8BlLk8omE9("GussetEdgeClearanceGap");
			GussetJointsCache.Clear();
			VjclL6duPod();
		}
	}

	public double GussetLapLength
	{
		get
		{
			return qIkliOcOO7n;
		}
		set
		{
			qIkliOcOO7n = value;
			u8BlLk8omE9("GussetLapLength");
			GussetJointsCache.Clear();
			VjclL6duPod();
		}
	}

	public string GussetLayoutMode
	{
		get
		{
			return DcGliqUZh0n;
		}
		set
		{
			DcGliqUZh0n = value;
			u8BlLk8omE9("GussetLayoutMode");
			GussetJointsCache.Clear();
			VjclL6duPod();
		}
	}

	public GussetChordAttachment GussetChordAttachment
	{
		get
		{
			return xdIligWW6g8;
		}
		set
		{
			xdIligWW6g8 = value;
			u8BlLk8omE9("GussetChordAttachment");
			u8BlLk8omE9("GussetChordAttachmentDescription");
			GussetJointsCache.Clear();
			VjclL6duPod();
		}
	}

	public string GussetChordAttachmentDescription => GussetPlateCalculator.NGGlMb7o5bT(xdIligWW6g8);

	public double GussetEdgeProtrusionTop
	{
		get
		{
			return uDFliaXbOPd;
		}
		set
		{
			uDFliaXbOPd = Math.Max(0.0, value);
			u8BlLk8omE9("GussetEdgeProtrusionTop");
			GussetJointsCache.Clear();
			VjclL6duPod();
		}
	}

	public double GussetEdgeProtrusionBottom
	{
		get
		{
			return VQgliKH8o4L;
		}
		set
		{
			VQgliKH8o4L = Math.Max(0.0, value);
			u8BlLk8omE9("GussetEdgeProtrusionBottom");
			GussetJointsCache.Clear();
			VjclL6duPod();
		}
	}

	public Dictionary<int, GussetJointConfig> GussetJointsCache
	{
		[CompilerGenerated]
		get
		{
			return p5wliEsms20;
		}
	}

	public TrussTemplateType SelectedTemplate
	{
		get
		{
			return Aeeli4VcTdA;
		}
		set
		{
			Aeeli4VcTdA = value;
			u8BlLk8omE9("SelectedTemplate");
			GussetJointsCache.Clear();
			pTPlLKXnWEV();
		}
	}

	public double SpanL
	{
		get
		{
			return c13liofBpTe;
		}
		set
		{
			c13liofBpTe = value;
			u8BlLk8omE9("SpanL");
			pTPlLKXnWEV();
		}
	}

	public double HeightLeft
	{
		get
		{
			return y1MlikXeVQg;
		}
		set
		{
			y1MlikXeVQg = value;
			u8BlLk8omE9("HeightLeft");
			pTPlLKXnWEV();
		}
	}

	public double HeightCenter
	{
		get
		{
			return lr9liApVeRY;
		}
		set
		{
			lr9liApVeRY = value;
			u8BlLk8omE9("HeightCenter");
			pTPlLKXnWEV();
		}
	}

	public double HeightRight
	{
		get
		{
			return VZjliFs8cwr;
		}
		set
		{
			VZjliFs8cwr = value;
			u8BlLk8omE9("HeightRight");
			pTPlLKXnWEV();
		}
	}

	public int BayCount
	{
		get
		{
			return r0sliYNkrWn;
		}
		set
		{
			r0sliYNkrWn = Math.Max(2, value);
			u8BlLk8omE9("BayCount");
			GussetJointsCache.Clear();
			pTPlLKXnWEV();
		}
	}

	public double OverhangLeft
	{
		get
		{
			return P2YlidFU6QC;
		}
		set
		{
			P2YlidFU6QC = value;
			u8BlLk8omE9("OverhangLeft");
			pTPlLKXnWEV();
		}
	}

	public double OverhangRight
	{
		get
		{
			return jswlipX2ksu;
		}
		set
		{
			jswlipX2ksu = value;
			u8BlLk8omE9("OverhangRight");
			pTPlLKXnWEV();
		}
	}

	public double TopOverhangLeft
	{
		get
		{
			return a8dlitnjRCl;
		}
		set
		{
			a8dlitnjRCl = value;
			u8BlLk8omE9("TopOverhangLeft");
			pTPlLKXnWEV();
		}
	}

	public double TopOverhangRight
	{
		get
		{
			return v28lizme9TL;
		}
		set
		{
			v28lizme9TL = value;
			u8BlLk8omE9("TopOverhangRight");
			pTPlLKXnWEV();
		}
	}

	public bool ContinuousTopChord
	{
		get
		{
			return UoSleV701Tx;
		}
		set
		{
			UoSleV701Tx = value;
			u8BlLk8omE9("ContinuousTopChord");
			pTPlLKXnWEV();
		}
	}

	public bool ContinuousBottomChord
	{
		get
		{
			return VbClenVHh3a;
		}
		set
		{
			VbClenVHh3a = value;
			u8BlLk8omE9("ContinuousBottomChord");
			pTPlLKXnWEV();
		}
	}

	public double MemberExtensionMm
	{
		get
		{
			return ntPlesR1f9J;
		}
		set
		{
			ntPlesR1f9J = value;
			u8BlLk8omE9("MemberExtensionMm");
			pTPlLKXnWEV();
		}
	}

	public ObservableCollection<SteelProfile> AvailableProfiles
	{
		[CompilerGenerated]
		get
		{
			return XSuleHh0BMA;
		}
	}

	public ICollectionView FilteredProfiles
	{
		[CompilerGenerated]
		get
		{
			return AGpleUMtNB7;
		}
		[CompilerGenerated]
		private set
		{
			AGpleUMtNB7 = value;
		}
	}

	public string ActiveProfileCategory
	{
		get
		{
			return re0leLk8MLw;
		}
		set
		{
			re0leLk8MLw = value;
			u8BlLk8omE9("ActiveProfileCategory");
			ICollectionView filteredProfiles = FilteredProfiles;
			if (filteredProfiles != null)
			{
				filteredProfiles.Refresh();
			}
		}
	}

	public SteelProfile TopChordProfile
	{
		get
		{
			return wOpleC24PSL;
		}
		set
		{
			wOpleC24PSL = value;
			u8BlLk8omE9("TopChordProfile");
			xwMlLEGW450();
			if (value != null)
			{
				string text = J83lL25JqZQ(value.Category);
				if (ActiveProfileCategory != text)
				{
					ActiveProfileCategory = text;
				}
			}
		}
	}

	public SteelProfile BottomChordProfile
	{
		get
		{
			return vPTleiwGyIZ;
		}
		set
		{
			vPTleiwGyIZ = value;
			u8BlLk8omE9("BottomChordProfile");
			xwMlLEGW450();
		}
	}

	public SteelProfile VerticalWebProfile
	{
		get
		{
			return ku0leea77mQ;
		}
		set
		{
			ku0leea77mQ = value;
			u8BlLk8omE9("VerticalWebProfile");
			xwMlLEGW450();
		}
	}

	public SteelProfile DiagonalWebProfile
	{
		get
		{
			return jjilelCUeyk;
		}
		set
		{
			jjilelCUeyk = value;
			u8BlLk8omE9("DiagonalWebProfile");
			xwMlLEGW450();
		}
	}

	public ObservableCollection<TrussNodeData> Nodes
	{
		[CompilerGenerated]
		get
		{
			return oOLleMUoIhK;
		}
	}

	public ObservableCollection<TrussMemberData> Members
	{
		[CompilerGenerated]
		get
		{
			return hsHle9sGgSh;
		}
	}

	public ObservableCollection<TrussProfileSummaryItem> ProfileSummaries
	{
		[CompilerGenerated]
		get
		{
			return WLmlexJf6c9;
		}
	}

	public double TotalLengthM
	{
		get
		{
			return lR3lemWGsL0;
		}
		private set
		{
			lR3lemWGsL0 = value;
			u8BlLk8omE9("TotalLengthM");
		}
	}

	public double TotalWeightKg
	{
		get
		{
			return uWdlejZKNPD;
		}
		private set
		{
			uWdlejZKNPD = value;
			u8BlLk8omE9("TotalWeightKg");
		}
	}

	public string CustomName
	{
		get
		{
			return acHleN7jfIw;
		}
		set
		{
			if (!(acHleN7jfIw == value))
			{
				acHleN7jfIw = value;
				u8BlLk8omE9("CustomName");
				if (!j6elecOJDrI && AutoNameEnabled)
				{
					aWKleTyE9gj = false;
					u8BlLk8omE9("AutoNameEnabled");
				}
			}
		}
	}

	public bool AutoNameEnabled
	{
		get
		{
			return aWKleTyE9gj;
		}
		set
		{
			aWKleTyE9gj = value;
			u8BlLk8omE9("AutoNameEnabled");
			if (value)
			{
				pUrlLflxxmH();
			}
		}
	}

	public string CustomCategory
	{
		get
		{
			return YIGle3pGpcP;
		}
		set
		{
			YIGle3pGpcP = value;
			u8BlLk8omE9("CustomCategory");
			u8BlLk8omE9("HeightLabel");
			u8BlLk8omE9("WidthLabel");
			u8BlLk8omE9("WebLabel");
			u8BlLk8omE9("FlangeLabel");
			u8BlLk8omE9("IsWidthEnabled");
			u8BlLk8omE9("IsFlangeEnabled");
			u8BlLk8omE9("IsGapVisible");
			u8BlLk8omE9("ProfileFamilyHint");
			pUrlLflxxmH();
			zsPlebc4Y1C?.Invoke();
		}
	}

	public double PlacementXFt
	{
		[CompilerGenerated]
		get
		{
			return rS2leZWNuUF;
		}
		[CompilerGenerated]
		private set
		{
			rS2leZWNuUF = value;
		}
	}

	public double PlacementYFt
	{
		[CompilerGenerated]
		get
		{
			return bcAlePyD68l;
		}
		[CompilerGenerated]
		private set
		{
			bcAlePyD68l = value;
		}
	}

	public double PlacementZFt
	{
		[CompilerGenerated]
		get
		{
			return s9OleRfsbio;
		}
		[CompilerGenerated]
		private set
		{
			s9OleRfsbio = value;
		}
	}

	public double PlacementRotationRad
	{
		[CompilerGenerated]
		get
		{
			return TSLleJEL1L3;
		}
		[CompilerGenerated]
		private set
		{
			TSLleJEL1L3 = value;
		}
	}

	public bool HasPickedPlacement
	{
		get
		{
			return TcmleDM2OVr;
		}
		private set
		{
			TcmleDM2OVr = value;
			u8BlLk8omE9("HasPickedPlacement");
			u8BlLk8omE9("PlacementSummary");
		}
	}

	public string PlacementSummary
	{
		get
		{
			if (HasPickedPlacement)
			{
				return $"Điểm đặt: X={PlacementXFt * 304.8:F0}  Y={PlacementYFt * 304.8:F0}  Z={PlacementZFt * 304.8:F0} mm  |  Góc quay: {PlacementRotationRad * 180.0 / Math.PI:F2}°";
			}
			return "Chưa chọn điểm đặt - dàn sẽ đặt tại gốc toạ độ dự án (0,0).";
		}
	}

	public string HeightLabel
	{
		get
		{
			if (CustomCategory == "PIPE_ROUND")
			{
				return "Đường Kính Ngoài D (mm):";
			}
			return "Chiều Cao h (mm):";
		}
	}

	public string WidthLabel => CustomCategory switch
	{
		"LL_DOUBLE_ANGLE" => "Chiều Rộng Cánh b (mm):", 
		"PIPE_ROUND" => "(không dùng cho ống tròn)", 
		"C_CHANNEL" => "Chiều Rộng Cánh b (mm):", 
		"L_ANGLE" => "Chiều Rộng Cánh b (mm):", 
		_ => "Chiều Rộng b (mm):", 
	};

	public string WebLabel => CustomCategory switch
	{
		"BOX_RECT" => "Độ Dày Thành t (mm):", 
		"LL_DOUBLE_ANGLE" => "Độ Dày Cánh t (mm):", 
		"PIPE_ROUND" => "Độ Dày Thành t (mm):", 
		"L_ANGLE" => "Độ Dày Cánh t (mm):", 
		_ => "Độ Dày Bụng tw (mm):", 
	};

	public string FlangeLabel
	{
		get
		{
			if (!IsFlangeEnabled)
			{
				return "(không dùng cho dạng này)";
			}
			return "Độ Dày Cánh tf (mm):";
		}
	}

	public bool IsWidthEnabled => CustomCategory != "PIPE_ROUND";

	public bool IsFlangeEnabled
	{
		get
		{
			if (CustomCategory == "C_CHANNEL" || CustomCategory == "H_BEAM")
			{
				return true;
			}
			return CustomCategory == "I_BEAM";
		}
	}

	public bool IsGapVisible => CustomCategory == "LL_DOUBLE_ANGLE";

	public string ProfileFamilyHint
	{
		get
		{
			string customCategory = CustomCategory;
			if (customCategory != null)
			{
				switch (customCategory.Length)
				{
				case 7:
					if (customCategory == "L_ANGLE")
					{
						return "Family Revit: M_L-Angle / RSA-Rectangular Steel Angle";
					}
					break;
				case 8:
					if (customCategory == "BOX_RECT")
					{
						if (Math.Abs(CustomWidth - CustomHeight) >= 1.0)
						{
							return "Family Revit: RHS-Rectangular Hollow Section (hộp chữ nhật)";
						}
						return "Family Revit: SHS-Square Hollow Section (hộp vuông)";
					}
					break;
				case 15:
					if (customCategory == "LL_DOUBLE_ANGLE")
					{
						return "Family Revit: M_LL-Double Angle (thép góc ghép đôi)";
					}
					break;
				case 9:
					if (customCategory == "C_CHANNEL")
					{
						return "Family Revit: M_C-Channel / PFC-Parallel Flange Channel";
					}
					break;
				case 6:
				{
					char c = customCategory[0];
					if (c != 'H')
					{
						if (c == 'I' && customCategory == "I_BEAM")
						{
							return "Family Revit: UB-Universal Beam / M_W-Wide Flange";
						}
					}
					else if (customCategory == "H_BEAM")
					{
						return "Family Revit: UC-Universal Column / M_W-Wide Flange";
					}
					break;
				}
				case 10:
					if (customCategory == "PIPE_ROUND")
					{
						return "Family Revit: M_HSS-Round Structural Tubing / M_Pipe";
					}
					break;
				}
			}
			return string.Empty;
		}
	}

	public double CustomHeight
	{
		get
		{
			return OyvlevxFWxe;
		}
		set
		{
			OyvlevxFWxe = value;
			u8BlLk8omE9("CustomHeight");
			DKplLSkrfPP();
		}
	}

	public double CustomWidth
	{
		get
		{
			return ahMleB35cg1;
		}
		set
		{
			ahMleB35cg1 = value;
			u8BlLk8omE9("CustomWidth");
			DKplLSkrfPP();
		}
	}

	public double CustomWebThickness
	{
		get
		{
			return YpOleGUFVZB;
		}
		set
		{
			YpOleGUFVZB = value;
			u8BlLk8omE9("CustomWebThickness");
			DKplLSkrfPP();
		}
	}

	public double CustomFlangeThickness
	{
		get
		{
			return l4OleheWfAW;
		}
		set
		{
			l4OleheWfAW = value;
			u8BlLk8omE9("CustomFlangeThickness");
			DKplLSkrfPP();
		}
	}

	public double CustomGap
	{
		get
		{
			return Ud0lewBrwRH;
		}
		set
		{
			Ud0lewBrwRH = value;
			u8BlLk8omE9("CustomGap");
			DKplLSkrfPP();
		}
	}

	public ICommand RecalculateCommand
	{
		[CompilerGenerated]
		get
		{
			return r35leQ4XQyv;
		}
	}

	public ICommand AddCustomProfileCommand
	{
		[CompilerGenerated]
		get
		{
			return BG6le6jrm4N;
		}
	}

	public ICommand SaveConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return ujvlerxSZcd;
		}
	}

	private string ConfigPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Config", "TrussDesignerConfig.json");

	public TrussWebPattern WebPattern
	{
		get
		{
			return VkbleXdEisx;
		}
		set
		{
			VkbleXdEisx = value;
			u8BlLk8omE9("WebPattern");
			u8BlLk8omE9("WebPatternHint");
			GussetJointsCache.Clear();
			pTPlLKXnWEV();
		}
	}

	public string WebPatternHint => VkbleXdEisx switch
	{
		TrussWebPattern.VerticalsOnly => "Chỉ sinh thanh đứng. Tự bổ sung từng thanh chéo bằng chức năng pick cục bộ bên dưới.", 
		TrussWebPattern.TowardSupport => "Thanh chéo dốc về phía gối: chéo CHỊU KÉO, thanh đứng chịu nén. Phổ biến nhất cho dàn mái nhà xưởng.", 
		TrussWebPattern.TowardApex => "Thanh chéo dốc về phía đỉnh: chéo CHỊU NÉN, thanh đứng chịu kéo. Chéo dài chịu nén nên tốn thép hơn.", 
		TrussWebPattern.Zigzag => "Thanh chéo zigzag đổi chiều liên tục (Warren). Thường bỏ thanh đứng để giảm số nút.", 
		TrussWebPattern.CrossBracing => "Mỗi khoang có đủ 2 thanh chéo (giằng chữ X). Dùng khi tải đổi chiều, có gió hút.", 
		_ => "Theo đúng quy luật mặc định của mẫu dàn đang chọn.", 
	};

	public bool IncludeVerticalWebs
	{
		get
		{
			return gElle0mNaYN;
		}
		set
		{
			gElle0mNaYN = value;
			u8BlLk8omE9("IncludeVerticalWebs");
			GussetJointsCache.Clear();
			pTPlLKXnWEV();
		}
	}

	public ObservableCollection<CustomWebLink> CustomWebLinks
	{
		[CompilerGenerated]
		get
		{
			return lA5le2Uj1ew;
		}
	}

	public string SaveStatusMessage
	{
		get
		{
			return WNclefKhFMU;
		}
		private set
		{
			WNclefKhFMU = value;
			u8BlLk8omE9("SaveStatusMessage");
		}
	}

	public bool SaveStatusIsError
	{
		get
		{
			return pNIleI6nLb4;
		}
		private set
		{
			pNIleI6nLb4 = value;
			u8BlLk8omE9("SaveStatusIsError");
		}
	}

	public Dictionary<int, ConnectionModel> NodeConnectionModelsCache
	{
		[CompilerGenerated]
		get
		{
			return xmAleWEshr3;
		}
	}

	public bool IsSheetBrowserVisible
	{
		get
		{
			return hdgleupt2Hp;
		}
		set
		{
			if (hdgleupt2Hp != value)
			{
				hdgleupt2Hp = value;
				u8BlLk8omE9("IsSheetBrowserVisible");
			}
		}
	}

	public ObservableCollection<TrussSheetPreviewItem> SheetBrowserItems
	{
		[CompilerGenerated]
		get
		{
			return PcFle1cexAw;
		}
	}

	public ObservableCollection<TrussDrawingViewItem> CurrentSheetViewItems
	{
		[CompilerGenerated]
		get
		{
			return CJfle7eID6n;
		}
	}

	public ObservableCollection<TrussDrawingViewItem> AvailableViewItems
	{
		[CompilerGenerated]
		get
		{
			return AE4leO24o2l;
		}
	}

	public TrussSheetPreviewItem? SelectedSheetBrowserItem
	{
		get
		{
			return M9jleqYxuDP;
		}
		set
		{
			if (M9jleqYxuDP != value)
			{
				M9jleqYxuDP = value;
				u8BlLk8omE9("SelectedSheetBrowserItem");
				if (!JlIle58wIO3 && value != null && value.SheetIndex != UkOllVX4xmR)
				{
					ShopPageIndex = value.SheetIndex;
					hUWleS5Qn9t?.Invoke();
				}
			}
		}
	}

	public TrussDrawingViewItem? SelectedCurrentSheetViewItem
	{
		get
		{
			return dmwleg2WDTP;
		}
		set
		{
			if (dmwleg2WDTP != value)
			{
				dmwleg2WDTP = value;
				u8BlLk8omE9("SelectedCurrentSheetViewItem");
			}
		}
	}

	public TrussDrawingViewItem? SelectedAvailableViewItem
	{
		get
		{
			return PfKleamtmSk;
		}
		set
		{
			if (PfKleamtmSk != value)
			{
				PfKleamtmSk = value;
				u8BlLk8omE9("SelectedAvailableViewItem");
			}
		}
	}

	public bool Is3DFullFrameMode
	{
		get
		{
			return wqYleKcBh3W;
		}
		set
		{
			if (wqYleKcBh3W != value)
			{
				wqYleKcBh3W = value;
				u8BlLk8omE9("Is3DFullFrameMode");
				u8BlLk8omE9("Is3DNodeDetailMode");
				d59leyVVMeh?.Invoke();
			}
		}
	}

	public bool Is3DNodeDetailMode
	{
		get
		{
			return !wqYleKcBh3W;
		}
		set
		{
			Is3DFullFrameMode = !value;
		}
	}

	public bool Show3DGussetPlates
	{
		get
		{
			return vbgleEuYDEW;
		}
		set
		{
			if (vbgleEuYDEW != value)
			{
				vbgleEuYDEW = value;
				u8BlLk8omE9("Show3DGussetPlates");
				d59leyVVMeh?.Invoke();
			}
		}
	}

	public bool Show3DWelds
	{
		get
		{
			return lVnle4K0voT;
		}
		set
		{
			if (lVnle4K0voT != value)
			{
				lVnle4K0voT = value;
				u8BlLk8omE9("Show3DWelds");
				d59leyVVMeh?.Invoke();
			}
		}
	}

	public bool IsGussetPanel3DMode
	{
		get
		{
			return EDPleogbvXP;
		}
		set
		{
			if (EDPleogbvXP != value)
			{
				EDPleogbvXP = value;
				u8BlLk8omE9("IsGussetPanel3DMode");
				u8BlLk8omE9("IsGussetPanel2DMode");
				duTliSAf17c?.Invoke();
				d59leyVVMeh?.Invoke();
			}
		}
	}

	public bool IsGussetPanel2DMode
	{
		get
		{
			return !EDPleogbvXP;
		}
		set
		{
			IsGussetPanel3DMode = !value;
		}
	}

	public int ShopPreviewScope
	{
		get
		{
			return VEOlekQDWxr;
		}
		set
		{
			if (VEOlekQDWxr != value)
			{
				VEOlekQDWxr = value;
				UkOllVX4xmR = 0;
				u8BlLk8omE9("ShopPreviewScope");
				u8BlLk8omE9("IsShopFullTrussScope");
				u8BlLk8omE9("IsShopSingleNodeScope");
				u8BlLk8omE9("IsShopElevationOnlyScope");
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public bool IsShopFullTrussScope
	{
		get
		{
			return VEOlekQDWxr == 0;
		}
		set
		{
			if (value)
			{
				ShopPreviewScope = 0;
			}
		}
	}

	public bool IsShopSingleNodeScope
	{
		get
		{
			return VEOlekQDWxr == 1;
		}
		set
		{
			if (value)
			{
				ShopPreviewScope = 1;
			}
		}
	}

	public bool IsShopElevationOnlyScope
	{
		get
		{
			return VEOlekQDWxr == 2;
		}
		set
		{
			if (value)
			{
				ShopPreviewScope = 2;
			}
		}
	}

	public bool ShowNodeSideSection
	{
		get
		{
			return PRBleAm1OJl;
		}
		set
		{
			if (PRBleAm1OJl != value)
			{
				PRBleAm1OJl = value;
				u8BlLk8omE9("ShowNodeSideSection");
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public bool ShowNodeIso3D
	{
		get
		{
			return dLBleFQ2bjI;
		}
		set
		{
			if (dLBleFQ2bjI != value)
			{
				dLBleFQ2bjI = value;
				u8BlLk8omE9("ShowNodeIso3D");
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public bool ShowPlateSinglePart
	{
		get
		{
			return e4TleYCweec;
		}
		set
		{
			if (e4TleYCweec != value)
			{
				e4TleYCweec = value;
				u8BlLk8omE9("ShowPlateSinglePart");
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public bool ShowNodeBomTable
	{
		get
		{
			return BRaledM4vLE;
		}
		set
		{
			if (BRaledM4vLE != value)
			{
				BRaledM4vLE = value;
				u8BlLk8omE9("ShowNodeBomTable");
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public bool ShowNodeWeldSymbols
	{
		get
		{
			return hDplepYdCGV;
		}
		set
		{
			if (hDplepYdCGV != value)
			{
				hDplepYdCGV = value;
				u8BlLk8omE9("ShowNodeWeldSymbols");
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public bool ShowNodeHiddenLines
	{
		get
		{
			return xcVletQRbgJ;
		}
		set
		{
			if (xcVletQRbgJ != value)
			{
				xcVletQRbgJ = value;
				u8BlLk8omE9("ShowNodeHiddenLines");
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public List<DrawingSheetPage> ShopPreviewPages
	{
		get
		{
			return pellezyOV11;
		}
		set
		{
			pellezyOV11 = value ?? new List<DrawingSheetPage>();
			u8BlLk8omE9("ShopPreviewPages");
			u8BlLk8omE9("ShopPageLabel");
			u8BlLk8omE9("CurrentShopPage");
		}
	}

	public int ShopPageIndex
	{
		get
		{
			return UkOllVX4xmR;
		}
		set
		{
			int val = Math.Max(0, pellezyOV11.Count - 1);
			int num = Math.Max(0, Math.Min(value, val));
			if (UkOllVX4xmR != num)
			{
				UkOllVX4xmR = num;
				u8BlLk8omE9("ShopPageIndex");
				u8BlLk8omE9("ShopPageLabel");
				u8BlLk8omE9("CurrentShopPage");
				phAlCUVPjna();
			}
		}
	}

	public DrawingSheetPage? CurrentShopPage
	{
		get
		{
			if (pellezyOV11 == null || UkOllVX4xmR < 0 || UkOllVX4xmR >= pellezyOV11.Count)
			{
				return null;
			}
			return pellezyOV11[UkOllVX4xmR];
		}
	}

	public string ShopPageLabel
	{
		get
		{
			if (pellezyOV11 != null && pellezyOV11.Count > 0)
			{
				return $"Tờ {UkOllVX4xmR + 1}/{pellezyOV11.Count}";
			}
			return "Tờ 0/0";
		}
	}

	public string ShopStatusText
	{
		get
		{
			return bGbllnSAeGN;
		}
		set
		{
			bGbllnSAeGN = value;
			u8BlLk8omE9("ShopStatusText");
		}
	}

	public TrussLoadModel Analysis
	{
		[CompilerGenerated]
		get
		{
			return tf1llsRfasK;
		}
	}

	private string AnalysisConfigPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Config", "TrussAnalysisConfig.json");

	public ObservableCollection<string> SelectedNodeKeys
	{
		[CompilerGenerated]
		get
		{
			return vZXllLMqbPI;
		}
	}

	public ObservableCollection<string> SelectedMemberKeys
	{
		[CompilerGenerated]
		get
		{
			return PN7llCWF1Yq;
		}
	}

	public string SelectionSummary
	{
		get
		{
			if (SelectedNodeKeys.Count != 0 || SelectedMemberKeys.Count != 0)
			{
				List<string> list = new List<string>();
				if (SelectedNodeKeys.Count > 0)
				{
					List<string> list2 = SelectedNodeKeys.Take(10).ToList();
					string text = string.Join(", ", list2);
					if (SelectedNodeKeys.Count > list2.Count)
					{
						text += ", …";
					}
					list.Add($"Đang chọn {SelectedNodeKeys.Count} nút: {text}");
				}
				if (SelectedMemberKeys.Count > 0)
				{
					list.Add($"{SelectedMemberKeys.Count} thanh");
				}
				return string.Join("  |  ", list);
			}
			return "Chưa chọn nút nào — bấm vào nút trên sơ đồ, Ctrl+bấm để chọn thêm, kéo chuột phải để quét vùng.";
		}
	}

	public TrussLoadPattern ActivePattern
	{
		get
		{
			return usLllipah7G;
		}
		set
		{
			usLllipah7G = value;
			u8BlLk8omE9("ActivePattern");
			u8BlLk8omE9("ActivePatternKind");
			u8BlLk8omE9("ActivePatternSelfWeight");
			lVblCbOHccv();
			vunllHoudBn?.Invoke();
		}
	}

	public ObservableCollection<TrussNodalLoad> ActiveNodalLoads
	{
		[CompilerGenerated]
		get
		{
			return RXpllecOcQu;
		}
	}

	public ObservableCollection<TrussMemberLoad> ActiveMemberLoads
	{
		[CompilerGenerated]
		get
		{
			return wxollllS4rA;
		}
	}

	public double InputFx
	{
		get
		{
			return gcbllMcYnJC;
		}
		set
		{
			gcbllMcYnJC = value;
			u8BlLk8omE9("InputFx");
		}
	}

	public double InputFz
	{
		get
		{
			return EAsll91FOPI;
		}
		set
		{
			EAsll91FOPI = value;
			u8BlLk8omE9("InputFz");
		}
	}

	public double InputMy
	{
		get
		{
			return T0kllxmqKNU;
		}
		set
		{
			T0kllxmqKNU = value;
			u8BlLk8omE9("InputMy");
		}
	}

	public double InputQRoofKNm2
	{
		get
		{
			return pKPllmJSsDT;
		}
		set
		{
			pKPllmJSsDT = value;
			u8BlLk8omE9("InputQRoofKNm2");
		}
	}

	public double InputTrussSpacingM
	{
		get
		{
			return EuelljaqmBd;
		}
		set
		{
			EuelljaqmBd = value;
			u8BlLk8omE9("InputTrussSpacingM");
		}
	}

	public double InputMemberUdl
	{
		get
		{
			return n8dllNWbwvy;
		}
		set
		{
			n8dllNWbwvy = value;
			u8BlLk8omE9("InputMemberUdl");
		}
	}

	public TrussSupportType InputSupportType
	{
		get
		{
			return XXnllcMI8AJ;
		}
		set
		{
			XXnllcMI8AJ = value;
			u8BlLk8omE9("InputSupportType");
			u8BlLk8omE9("IsCustomSupport");
		}
	}

	public bool IsCustomSupport => XXnllcMI8AJ == TrussSupportType.Custom;

	public bool[] InputCustomDof
	{
		[CompilerGenerated]
		get
		{
			return RDCllTG52Rc;
		}
	}

	public bool InputDofUX
	{
		get
		{
			return InputCustomDof[0];
		}
		set
		{
			InputCustomDof[0] = value;
			u8BlLk8omE9("InputDofUX");
		}
	}

	public bool InputDofUY
	{
		get
		{
			return InputCustomDof[1];
		}
		set
		{
			InputCustomDof[1] = value;
			u8BlLk8omE9("InputDofUY");
		}
	}

	public bool InputDofUZ
	{
		get
		{
			return InputCustomDof[2];
		}
		set
		{
			InputCustomDof[2] = value;
			u8BlLk8omE9("InputDofUZ");
		}
	}

	public bool InputDofRX
	{
		get
		{
			return InputCustomDof[3];
		}
		set
		{
			InputCustomDof[3] = value;
			u8BlLk8omE9("InputDofRX");
		}
	}

	public bool InputDofRY
	{
		get
		{
			return InputCustomDof[4];
		}
		set
		{
			InputCustomDof[4] = value;
			u8BlLk8omE9("InputDofRY");
		}
	}

	public bool InputDofRZ
	{
		get
		{
			return InputCustomDof[5];
		}
		set
		{
			InputCustomDof[5] = value;
			u8BlLk8omE9("InputDofRZ");
		}
	}

	public bool IncludeSelfWeight
	{
		get
		{
			return Analysis.IncludeSelfWeight;
		}
		set
		{
			Analysis.IncludeSelfWeight = value;
			u8BlLk8omE9("IncludeSelfWeight");
			vunllHoudBn?.Invoke();
		}
	}

	public bool ApplyPlanarRestraint
	{
		get
		{
			return Analysis.ApplyPlanarRestraint;
		}
		set
		{
			Analysis.ApplyPlanarRestraint = value;
			u8BlLk8omE9("ApplyPlanarRestraint");
		}
	}

	public bool ReleaseWebEnds
	{
		get
		{
			return Analysis.ReleaseWebEnds;
		}
		set
		{
			Analysis.ReleaseWebEnds = value;
			u8BlLk8omE9("ReleaseWebEnds");
			vunllHoudBn?.Invoke();
		}
	}

	public bool ReleaseChordEnds
	{
		get
		{
			return Analysis.ReleaseChordEnds;
		}
		set
		{
			Analysis.ReleaseChordEnds = value;
			u8BlLk8omE9("ReleaseChordEnds");
			vunllHoudBn?.Invoke();
		}
	}

	public string AnalysisStatus
	{
		get
		{
			return yqnll3dCiwi;
		}
		set
		{
			yqnll3dCiwi = value;
			u8BlLk8omE9("AnalysisStatus");
		}
	}

	public bool HasOrphans => Analysis.OrphanCount > 0;

	public string OrphanSummary
	{
		get
		{
			int orphanCount = Analysis.OrphanCount;
			if (orphanCount != 0)
			{
				return $"{orphanCount} tải trọng / gối tựa mất nút gán — chúng bị bỏ qua khi xuất ETABS.";
			}
			return string.Empty;
		}
	}

	public ICommand AssignNodalLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return v0OllZ8d4oU;
		}
		[CompilerGenerated]
		private set
		{
			v0OllZ8d4oU = value;
		}
	}

	public ICommand ClearNodalLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return JShllPNVGP4;
		}
		[CompilerGenerated]
		private set
		{
			JShllPNVGP4 = value;
		}
	}

	public ICommand DistributeRoofLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return TFIllRaMKIi;
		}
		[CompilerGenerated]
		private set
		{
			TFIllRaMKIi = value;
		}
	}

	public ICommand AssignMemberLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return HxhllJBOouR;
		}
		[CompilerGenerated]
		private set
		{
			HxhllJBOouR = value;
		}
	}

	public ICommand AssignSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return pnJllD2aGUv;
		}
		[CompilerGenerated]
		private set
		{
			pnJllD2aGUv = value;
		}
	}

	public ICommand RemoveSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return SG6llbGxxj7;
		}
		[CompilerGenerated]
		private set
		{
			SG6llbGxxj7 = value;
		}
	}

	public ICommand SelectTopChordNodesCommand
	{
		[CompilerGenerated]
		get
		{
			return fK7llv68Imk;
		}
		[CompilerGenerated]
		private set
		{
			fK7llv68Imk = value;
		}
	}

	public ICommand SelectBottomChordNodesCommand
	{
		[CompilerGenerated]
		get
		{
			return hogllBSnqpC;
		}
		[CompilerGenerated]
		private set
		{
			hogllBSnqpC = value;
		}
	}

	public ICommand SelectSupportNodesCommand
	{
		[CompilerGenerated]
		get
		{
			return NRxllGuFYLr;
		}
		[CompilerGenerated]
		private set
		{
			NRxllGuFYLr = value;
		}
	}

	public ICommand SelectAllNodesCommand
	{
		[CompilerGenerated]
		get
		{
			return kfallhI8eDk;
		}
		[CompilerGenerated]
		private set
		{
			kfallhI8eDk = value;
		}
	}

	public ICommand ClearNodeSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return zIOllwVlqcx;
		}
		[CompilerGenerated]
		private set
		{
			zIOllwVlqcx = value;
		}
	}

	public ICommand AddPatternCommand
	{
		[CompilerGenerated]
		get
		{
			return Cm6llQ2ZCrb;
		}
		[CompilerGenerated]
		private set
		{
			Cm6llQ2ZCrb = value;
		}
	}

	public ICommand RemovePatternCommand
	{
		[CompilerGenerated]
		get
		{
			return Miull6pT47w;
		}
		[CompilerGenerated]
		private set
		{
			Miull6pT47w = value;
		}
	}

	public ICommand RenamePatternCommand
	{
		[CompilerGenerated]
		get
		{
			return L7fllrroYrF;
		}
		[CompilerGenerated]
		private set
		{
			L7fllrroYrF = value;
		}
	}

	public ICommand AddComboCommand
	{
		[CompilerGenerated]
		get
		{
			return voellXP7scj;
		}
		[CompilerGenerated]
		private set
		{
			voellXP7scj = value;
		}
	}

	public ICommand RemoveComboCommand
	{
		[CompilerGenerated]
		get
		{
			return a3nll0Ka4ax;
		}
		[CompilerGenerated]
		private set
		{
			a3nll0Ka4ax = value;
		}
	}

	public ICommand RenameComboCommand
	{
		[CompilerGenerated]
		get
		{
			return TDsll2uMY8y;
		}
		[CompilerGenerated]
		private set
		{
			TDsll2uMY8y = value;
		}
	}

	public ICommand AddComboTermCommand
	{
		[CompilerGenerated]
		get
		{
			return Ag9llfTVawA;
		}
		[CompilerGenerated]
		private set
		{
			Ag9llfTVawA = value;
		}
	}

	public ICommand DeleteComboTermCommand
	{
		[CompilerGenerated]
		get
		{
			return neZllInMKr9;
		}
		[CompilerGenerated]
		private set
		{
			neZllInMKr9 = value;
		}
	}

	public ICommand ResetCombosTcvnCommand
	{
		[CompilerGenerated]
		get
		{
			return tcSllyKC7bw;
		}
		[CompilerGenerated]
		private set
		{
			tcSllyKC7bw = value;
		}
	}

	public ICommand ComputeWindCommand
	{
		[CompilerGenerated]
		get
		{
			return rHNllSS8KWu;
		}
		[CompilerGenerated]
		private set
		{
			rHNllSS8KWu = value;
		}
	}

	public ICommand ApplyWindCommand
	{
		[CompilerGenerated]
		get
		{
			return pEillWffqGj;
		}
		[CompilerGenerated]
		private set
		{
			pEillWffqGj = value;
		}
	}

	public ICommand RemoveOrphansCommand
	{
		[CompilerGenerated]
		get
		{
			return CMLll8wMVnX;
		}
		[CompilerGenerated]
		private set
		{
			CMLll8wMVnX = value;
		}
	}

	public ICommand SaveAnalysisCommand
	{
		[CompilerGenerated]
		get
		{
			return dq8ll576rQY;
		}
		[CompilerGenerated]
		private set
		{
			dq8ll576rQY = value;
		}
	}

	public ICommand RefreshEtabsInstancesCommand
	{
		[CompilerGenerated]
		get
		{
			return noplluS8f75;
		}
		[CompilerGenerated]
		private set
		{
			noplluS8f75 = value;
		}
	}

	public ICommand DeleteNodalLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return fCqll1Y8Qph;
		}
		[CompilerGenerated]
		private set
		{
			fCqll1Y8Qph = value;
		}
	}

	public ICommand DeleteMemberLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return PPrll75DDSe;
		}
		[CompilerGenerated]
		private set
		{
			PPrll75DDSe = value;
		}
	}

	public TrussLoadPatternKind ActivePatternKind
	{
		get
		{
			return usLllipah7G?.Kind ?? TrussLoadPatternKind.Other;
		}
		set
		{
			if (usLllipah7G != null)
			{
				usLllipah7G.Kind = value;
				u8BlLk8omE9("ActivePatternKind");
			}
		}
	}

	public double ActivePatternSelfWeight
	{
		get
		{
			return usLllipah7G?.SelfWeightMultiplier ?? 0.0;
		}
		set
		{
			if (usLllipah7G != null)
			{
				usLllipah7G.SelfWeightMultiplier = value;
				u8BlLk8omE9("ActivePatternSelfWeight");
			}
		}
	}

	public IEnumerable<TrussLoadPatternKind> PatternKinds => (TrussLoadPatternKind[])Enum.GetValues(typeof(TrussLoadPatternKind));

	public TrussLoadCombo SelectedCombo
	{
		get
		{
			return QDXllOB4SOd;
		}
		set
		{
			QDXllOB4SOd = value;
			u8BlLk8omE9("SelectedCombo");
			u8BlLk8omE9("SelectedComboTerms");
			u8BlLk8omE9("SelectedComboIsEnvelope");
		}
	}

	public IEnumerable<TrussLoadComboTerm> SelectedComboTerms => QDXllOB4SOd?.Terms;

	public bool SelectedComboIsEnvelope
	{
		get
		{
			if (QDXllOB4SOd != null)
			{
				return QDXllOB4SOd.EtabsType == 1;
			}
			return false;
		}
		set
		{
			if (QDXllOB4SOd != null)
			{
				QDXllOB4SOd.EtabsType = (value ? 1 : 0);
				u8BlLk8omE9("SelectedComboIsEnvelope");
			}
		}
	}

	public IEnumerable<string> ComboTermSources => Analysis.Patterns.Select((TrussLoadPattern p) => p.Name).Concat(from c in Analysis.Combos
		where c != QDXllOB4SOd
		select c.Name).ToList();

	public IEnumerable<string> WindZones => TrussWindLoadCalculator.WindZones;

	public IEnumerable<string> TerrainTypes => TrussWindLoadCalculator.TerrainTypes;

	public string WindZone
	{
		get
		{
			return FpRllqe2EP8.WindZone;
		}
		set
		{
			FpRllqe2EP8.WindZone = value;
			u8BlLk8omE9("WindZone");
		}
	}

	public string WindTerrain
	{
		get
		{
			return FpRllqe2EP8.TerrainType;
		}
		set
		{
			FpRllqe2EP8.TerrainType = value;
			u8BlLk8omE9("WindTerrain");
		}
	}

	public double WindBaseElevationM
	{
		get
		{
			return FpRllqe2EP8.BaseElevationM;
		}
		set
		{
			FpRllqe2EP8.BaseElevationM = value;
			u8BlLk8omE9("WindBaseElevationM");
		}
	}

	public double WindSpacingM
	{
		get
		{
			return FpRllqe2EP8.SpacingM;
		}
		set
		{
			FpRllqe2EP8.SpacingM = value;
			u8BlLk8omE9("WindSpacingM");
		}
	}

	public double WindCe1
	{
		get
		{
			return FpRllqe2EP8.Ce1Windward;
		}
		set
		{
			FpRllqe2EP8.Ce1Windward = value;
			u8BlLk8omE9("WindCe1");
		}
	}

	public double WindCe2
	{
		get
		{
			return FpRllqe2EP8.Ce2Leeward;
		}
		set
		{
			FpRllqe2EP8.Ce2Leeward = value;
			u8BlLk8omE9("WindCe2");
		}
	}

	public bool WindBlowingPositiveX
	{
		get
		{
			return FpRllqe2EP8.BlowingPositiveX;
		}
		set
		{
			FpRllqe2EP8.BlowingPositiveX = value;
			u8BlLk8omE9("WindBlowingPositiveX");
		}
	}

	public string WindPreview
	{
		get
		{
			return AcpllgwAeVn;
		}
		private set
		{
			AcpllgwAeVn = value;
			u8BlLk8omE9("WindPreview");
		}
	}

	public Dictionary<string, Point> ElevationBlockOffsets => V5QllaT5Dok.ElevationBlockOffsets;

	public List<TrussSheetLayout> CustomSheetPlans => V5QllaT5Dok.CustomSheets;

	public ObservableCollection<double> ElevationScales
	{
		[CompilerGenerated]
		get
		{
			return g5LllKkZF5y;
		}
	}

	public ObservableCollection<double> DetailScales
	{
		[CompilerGenerated]
		get
		{
			return iSallE55kMj;
		}
	}

	public ObservableCollection<int> NodesPerSheetOptions
	{
		[CompilerGenerated]
		get
		{
			return ynbll4Knqul;
		}
	}

	public ObservableCollection<double> ShopTextHeights
	{
		[CompilerGenerated]
		get
		{
			return XZIlloe0dfH;
		}
	}

	public double ShopElevationScale
	{
		get
		{
			return V5QllaT5Dok.ElevationScale;
		}
		set
		{
			if (Math.Abs(V5QllaT5Dok.ElevationScale - value) >= 0.0001)
			{
				V5QllaT5Dok.ElevationScale = value;
				u8BlLk8omE9("ShopElevationScale");
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public double ShopGussetScale
	{
		get
		{
			return V5QllaT5Dok.GussetDetailScale;
		}
		set
		{
			if (Math.Abs(V5QllaT5Dok.GussetDetailScale - value) >= 0.0001)
			{
				V5QllaT5Dok.GussetDetailScale = value;
				u8BlLk8omE9("ShopGussetScale");
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public double ShopIso3DScale
	{
		get
		{
			return V5QllaT5Dok.Iso3DScale;
		}
		set
		{
			if (Math.Abs(V5QllaT5Dok.Iso3DScale - value) >= 0.0001)
			{
				V5QllaT5Dok.Iso3DScale = Math.Max(0.0, value);
				u8BlLk8omE9("ShopIso3DScale");
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public int ShopNodesPerSheet
	{
		get
		{
			return V5QllaT5Dok.NodesPerSheet;
		}
		set
		{
			int num = ((value <= 1) ? 1 : ((value >= 3) ? 4 : 2));
			if (V5QllaT5Dok.NodesPerSheet != num)
			{
				V5QllaT5Dok.NodesPerSheet = num;
				V5QllaT5Dok.CustomSheets.Clear();
				u8BlLk8omE9("ShopNodesPerSheet");
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public bool ShopMergeChordRuns
	{
		get
		{
			return V5QllaT5Dok.MergeCollinearChordRuns;
		}
		set
		{
			V5QllaT5Dok.MergeCollinearChordRuns = value;
			u8BlLk8omE9("ShopMergeChordRuns");
			NodeConnectionModelsCache.Clear();
			hUWleS5Qn9t?.Invoke();
		}
	}

	public bool ShopGroupByEndAngle
	{
		get
		{
			return V5QllaT5Dok.GroupByEndAngle;
		}
		set
		{
			V5QllaT5Dok.GroupByEndAngle = value;
			u8BlLk8omE9("ShopGroupByEndAngle");
			NodeConnectionModelsCache.Clear();
			hUWleS5Qn9t?.Invoke();
		}
	}

	public bool ShopMergeIdenticalJoints
	{
		get
		{
			return V5QllaT5Dok.MergeIdenticalJoints;
		}
		set
		{
			V5QllaT5Dok.MergeIdenticalJoints = value;
			u8BlLk8omE9("ShopMergeIdenticalJoints");
			hUWleS5Qn9t?.Invoke();
		}
	}

	public int ShopMemberLabelMode
	{
		get
		{
			return V5QllaT5Dok.MemberLabelMode;
		}
		set
		{
			if (V5QllaT5Dok.MemberLabelMode != value)
			{
				V5QllaT5Dok.MemberLabelMode = value;
				u8BlLk8omE9("ShopMemberLabelMode");
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public int ShopNodeLabelMode
	{
		get
		{
			return V5QllaT5Dok.NodeLabelMode;
		}
		set
		{
			if (V5QllaT5Dok.NodeLabelMode != value)
			{
				V5QllaT5Dok.NodeLabelMode = value;
				u8BlLk8omE9("ShopNodeLabelMode");
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public double ShopTextHeightMm
	{
		get
		{
			return V5QllaT5Dok.TextHeightMm;
		}
		set
		{
			double num = Math.Max(1.2, Math.Min(4.0, value));
			if (Math.Abs(V5QllaT5Dok.TextHeightMm - num) >= 0.0001)
			{
				V5QllaT5Dok.TextHeightMm = num;
				u8BlLk8omE9("ShopTextHeightMm");
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public bool ShowElevationIso3D
	{
		get
		{
			return V5QllaT5Dok.ShowElevationIso3D;
		}
		set
		{
			if (V5QllaT5Dok.ShowElevationIso3D != value)
			{
				V5QllaT5Dok.ShowElevationIso3D = value;
				u8BlLk8omE9("ShowElevationIso3D");
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public bool ShopCreateSheet
	{
		get
		{
			return V5QllaT5Dok.CreateSheet;
		}
		set
		{
			V5QllaT5Dok.CreateSheet = value;
			u8BlLk8omE9("ShopCreateSheet");
		}
	}

	public string ShopSheetPrefix
	{
		get
		{
			return V5QllaT5Dok.SheetNumberPrefix;
		}
		set
		{
			V5QllaT5Dok.SheetNumberPrefix = value;
			u8BlLk8omE9("ShopSheetPrefix");
		}
	}

	public bool EtabsCreateNew
	{
		get
		{
			return DBQllkZyg5M;
		}
		set
		{
			DBQllkZyg5M = value;
			u8BlLk8omE9("EtabsCreateNew");
			u8BlLk8omE9("EtabsAttachToOpen");
		}
	}

	public bool EtabsAttachToOpen
	{
		get
		{
			return !DBQllkZyg5M;
		}
		set
		{
			EtabsCreateNew = !value;
		}
	}

	public ObservableCollection<TrussEtabsProcessInfo> RunningEtabs
	{
		[CompilerGenerated]
		get
		{
			return TivllA587Nh;
		}
	}

	public TrussEtabsProcessInfo SelectedEtabsInstance
	{
		get
		{
			return FEIllFR5B22;
		}
		set
		{
			FEIllFR5B22 = value;
			u8BlLk8omE9("SelectedEtabsInstance");
		}
	}

	public ObservableCollection<string> MaterialGrades
	{
		[CompilerGenerated]
		get
		{
			return jCsllYlmA1i;
		}
	}

	public string EtabsMaterialGrade
	{
		get
		{
			return Analysis.MaterialGrade;
		}
		set
		{
			Analysis.MaterialGrade = value;
			u8BlLk8omE9("EtabsMaterialGrade");
		}
	}

	public bool EtabsCreateCombos
	{
		get
		{
			return nSYlldjZKUk;
		}
		set
		{
			nSYlldjZKUk = value;
			u8BlLk8omE9("EtabsCreateCombos");
		}
	}

	public bool EtabsUsePickedPlacement
	{
		get
		{
			return O3PllpZ0NtI;
		}
		set
		{
			O3PllpZ0NtI = value;
			u8BlLk8omE9("EtabsUsePickedPlacement");
		}
	}

	public string EtabsGroupName
	{
		get
		{
			if (string.IsNullOrWhiteSpace(h6nllthjma3))
			{
				return $"TRUSS_{SpanL / 1000.0:F0}M";
			}
			return h6nllthjma3;
		}
		set
		{
			h6nllthjma3 = value;
			u8BlLk8omE9("EtabsGroupName");
		}
	}

	public string EtabsExportStatus
	{
		get
		{
			return Bl0llz0OEqD;
		}
		set
		{
			Bl0llz0OEqD = value;
			u8BlLk8omE9("EtabsExportStatus");
		}
	}

	public bool EtabsExportIsError
	{
		get
		{
			return mIvlMVuqU0v;
		}
		set
		{
			mIvlMVuqU0v = value;
			u8BlLk8omE9("EtabsExportIsError");
		}
	}

	public bool EtabsExportBusy
	{
		get
		{
			return WeilMnkAkcW;
		}
		set
		{
			WeilMnkAkcW = value;
			u8BlLk8omE9("EtabsExportBusy");
			u8BlLk8omE9("EtabsExportEnabled");
		}
	}

	public bool EtabsExportEnabled => !WeilMnkAkcW;

	public ICommand RefreshRobotInstancesCommand
	{
		[CompilerGenerated]
		get
		{
			return aa8lMsnFcwj;
		}
		[CompilerGenerated]
		private set
		{
			aa8lMsnFcwj = value;
		}
	}

	public bool RobotCreateNew
	{
		get
		{
			return MG7lMHc2ls2;
		}
		set
		{
			MG7lMHc2ls2 = value;
			u8BlLk8omE9("RobotCreateNew");
			u8BlLk8omE9("RobotAttachToOpen");
		}
	}

	public bool RobotAttachToOpen
	{
		get
		{
			return !MG7lMHc2ls2;
		}
		set
		{
			RobotCreateNew = !value;
		}
	}

	public ObservableCollection<RobotProcessInfo> RunningRobots
	{
		[CompilerGenerated]
		get
		{
			return ULGlMUNQwC1;
		}
	}

	public RobotProcessInfo SelectedRobotInstance
	{
		get
		{
			return UbglMLZt24t;
		}
		set
		{
			UbglMLZt24t = value;
			u8BlLk8omE9("SelectedRobotInstance");
		}
	}

	public string RobotMaterialGrade
	{
		get
		{
			return Analysis.MaterialGrade;
		}
		set
		{
			Analysis.MaterialGrade = value;
			u8BlLk8omE9("RobotMaterialGrade");
		}
	}

	public bool RobotCreateCombos
	{
		get
		{
			return WpLlMCrh36g;
		}
		set
		{
			WpLlMCrh36g = value;
			u8BlLk8omE9("RobotCreateCombos");
		}
	}

	public bool RobotUsePickedPlacement
	{
		get
		{
			return PK8lMicwRuG;
		}
		set
		{
			PK8lMicwRuG = value;
			u8BlLk8omE9("RobotUsePickedPlacement");
		}
	}

	public string RobotGroupName
	{
		get
		{
			if (string.IsNullOrWhiteSpace(KVslMe2W7Rv))
			{
				return $"TRUSS_{SpanL / 1000.0:F0}M";
			}
			return KVslMe2W7Rv;
		}
		set
		{
			KVslMe2W7Rv = value;
			u8BlLk8omE9("RobotGroupName");
		}
	}

	public string RobotExportStatus
	{
		get
		{
			return XyslMlxcHHs;
		}
		set
		{
			XyslMlxcHHs = value;
			u8BlLk8omE9("RobotExportStatus");
		}
	}

	public bool RobotExportIsError
	{
		get
		{
			return xE1lMM1IsKc;
		}
		set
		{
			xE1lMM1IsKc = value;
			u8BlLk8omE9("RobotExportIsError");
		}
	}

	public bool RobotExportBusy
	{
		get
		{
			return HrNlM93GPfW;
		}
		set
		{
			HrNlM93GPfW = value;
			u8BlLk8omE9("RobotExportBusy");
			u8BlLk8omE9("RobotExportEnabled");
		}
	}

	public bool RobotExportEnabled => !HrNlM93GPfW;

	public event Action RequestRedrawCanvas
	{
		[CompilerGenerated]
		add
		{
			Action action = B1clircUOXe;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref B1clircUOXe, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = B1clircUOXe;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref B1clircUOXe, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action RequestRedrawGussetCanvas
	{
		[CompilerGenerated]
		add
		{
			Action action = duTliSAf17c;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref duTliSAf17c, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = duTliSAf17c;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref duTliSAf17c, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action RequestRedrawProfileSketch
	{
		[CompilerGenerated]
		add
		{
			Action action = zsPlebc4Y1C;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref zsPlebc4Y1C, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = zsPlebc4Y1C;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref zsPlebc4Y1C, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public event Action? RequestRedraw3DViewport
	{
		[CompilerGenerated]
		add
		{
			Action action = d59leyVVMeh;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref d59leyVVMeh, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = d59leyVVMeh;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref d59leyVVMeh, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? RequestRedrawShop2DPreview
	{
		[CompilerGenerated]
		add
		{
			Action action = hUWleS5Qn9t;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref hUWleS5Qn9t, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = hUWleS5Qn9t;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref hUWleS5Qn9t, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action RequestRedrawAnalysisCanvas
	{
		[CompilerGenerated]
		add
		{
			Action action = vunllHoudBn;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref vunllHoudBn, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = vunllHoudBn;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref vunllHoudBn, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void VjclL6duPod()
	{
		if (Nodes != null && Nodes.Count != 0)
		{
			TrussNodeData trussNodeData = SelectedGussetNode ?? Nodes.FirstOrDefault();
			if (trussNodeData != null)
			{
				GussetJointConfig cxqapSl3fEgs2y81ec5k_ = new GussetJointConfig
				{
					NodeId = trussNodeData.Id,
					PlateThickness = GussetPlateThickness,
					MemberClearanceGap = GussetMemberClearanceGap,
					EdgeClearanceGap = GussetEdgeClearanceGap,
					DefaultLapLength = GussetLapLength,
					LayoutMode = GussetLayoutMode,
					ChordAttachment = GussetChordAttachment,
					EdgeProtrusionTopChord = GussetEdgeProtrusionTop,
					EdgeProtrusionBottomChord = GussetEdgeProtrusionBottom
				};
				GussetJointConfig gussetJointConfig = ypFliySNElo.Aj8lM34q14O(trussNodeData, Members.ToList(), Nodes.ToList(), cxqapSl3fEgs2y81ec5k_);
				GussetJointsCache[trussNodeData.Id] = gussetJointConfig;
				CurrentGussetJoint = gussetJointConfig;
				NodeConnectionModelsCache.Remove(trussNodeData.Id);
				duTliSAf17c?.Invoke();
				B1clircUOXe?.Invoke();
				d59leyVVMeh?.Invoke();
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public void qnElLrGQ7fp(int int_3)
	{
		GussetJointsCache.Remove(int_3);
		NodeConnectionModelsCache.Remove(int_3);
		VjclL6duPod();
	}

	public void iZOlLX2K2Yy()
	{
		GussetJointsCache.Clear();
		NodeConnectionModelsCache.Clear();
		VjclL6duPod();
	}

	public string O10lL0Jcsi5()
	{
		GussetJointsCache.Clear();
		if (Nodes == null || Nodes.Count == 0)
		{
			return "Chưa có nút dàn để tính bản mã.";
		}
		List<TrussMemberData> list_ = Members.ToList();
		List<TrussNodeData> list = Nodes.ToList();
		int num = 0;
		int num2 = 0;
		foreach (TrussNodeData item in list)
		{
			GussetJointConfig cxqapSl3fEgs2y81ec5k_ = new GussetJointConfig
			{
				NodeId = item.Id,
				PlateThickness = GussetPlateThickness,
				MemberClearanceGap = GussetMemberClearanceGap,
				EdgeClearanceGap = GussetEdgeClearanceGap,
				DefaultLapLength = GussetLapLength,
				LayoutMode = GussetLayoutMode,
				ChordAttachment = GussetChordAttachment,
				EdgeProtrusionTopChord = GussetEdgeProtrusionTop,
				EdgeProtrusionBottomChord = GussetEdgeProtrusionBottom
			};
			GussetJointConfig gussetJointConfig = ypFliySNElo.Aj8lM34q14O(item, list_, list, cxqapSl3fEgs2y81ec5k_);
			GussetJointsCache[item.Id] = gussetJointConfig;
			if (gussetJointConfig.PolygonPoints == null || gussetJointConfig.PolygonPoints.Count < 3)
			{
				num2++;
			}
			else
			{
				num++;
			}
		}
		if (MGBliW6ddua == null || !Nodes.Any((TrussNodeData trussNodeData_1) => trussNodeData_1.Id == MGBliW6ddua.Id))
		{
			MGBliW6ddua = Nodes.FirstOrDefault();
			u8BlLk8omE9("SelectedGussetNode");
		}
		if (MGBliW6ddua != null && GussetJointsCache.TryGetValue(MGBliW6ddua.Id, out var value))
		{
			CurrentGussetJoint = value;
		}
		NodeConnectionModelsCache.Clear();
		duTliSAf17c?.Invoke();
		B1clircUOXe?.Invoke();
		d59leyVVMeh?.Invoke();
		hUWleS5Qn9t?.Invoke();
		double value2 = GussetJointsCache.Values.Sum((GussetJointConfig j) => j.CalculatedPlateWeightKg);
		return $"Đã tính lại {num} bản mã ({value2:F1} kg)" + ((num2 <= 0) ? "." : $", bỏ qua {num2} nút không cần bản mã.");
	}

	public string J83lL25JqZQ(string string_11)
	{
		if (string_11 != null)
		{
			switch (string_11.Length)
			{
			case 9:
				if (!(string_11 == "C_CHANNEL"))
				{
					break;
				}
				goto IL_0018;
			case 15:
				if (!(string_11 == "LL_DOUBLE_ANGLE"))
				{
					break;
				}
				goto IL_002f;
			case 10:
				if (string_11 == "PIPE_ROUND")
				{
					return "ỐNG";
				}
				break;
			case 7:
				if (!(string_11 == "L_ANGLE"))
				{
					break;
				}
				goto IL_002f;
			case 8:
				if (string_11 == "BOX_RECT")
				{
					return "HỘP";
				}
				break;
			case 6:
				{
					char c = string_11[0];
					if (c == 'H')
					{
						if (!(string_11 == "H_BEAM"))
						{
							break;
						}
					}
					else if (c != 'I' || !(string_11 == "I_BEAM"))
					{
						break;
					}
					goto IL_0018;
				}
				IL_0018:
				return "I / H / C";
				IL_002f:
				return "L / 2L";
			}
		}
		return "Tất Cả";
	}

	private void pUrlLflxxmH()
	{
		CultureInfo VheJJI7RFjR;
		if (aWKleTyE9gj)
		{
			VheJJI7RFjR = CultureInfo.InvariantCulture;
			double customHeight = CustomHeight;
			double customWidth = CustomWidth;
			double customWebThickness = CustomWebThickness;
			double customFlangeThickness = CustomFlangeThickness;
			string customName = CustomCategory switch
			{
				"PIPE_ROUND" => "ỐNG D" + MQJlCAiDMpw(customHeight) + "x" + MQJlCAiDMpw(customWebThickness), 
				"I_BEAM" => $"I{MQJlCAiDMpw(customHeight)}x{MQJlCAiDMpw(customWidth)}x{MQJlCAiDMpw(customWebThickness)}x{MQJlCAiDMpw(customFlangeThickness)}", 
				"LL_DOUBLE_ANGLE" => (!(CustomGap <= 0.0)) ? $"2L{MQJlCAiDMpw(customHeight)}x{MQJlCAiDMpw(customWidth)}x{MQJlCAiDMpw(customWebThickness)}-h{MQJlCAiDMpw(CustomGap)}" : $"2L{MQJlCAiDMpw(customHeight)}x{MQJlCAiDMpw(customWidth)}x{MQJlCAiDMpw(customWebThickness)}", 
				"L_ANGLE" => $"L{MQJlCAiDMpw(customHeight)}x{MQJlCAiDMpw(customWidth)}x{MQJlCAiDMpw(customWebThickness)}", 
				"C_CHANNEL" => $"C{MQJlCAiDMpw(customHeight)}x{MQJlCAiDMpw(customWidth)}x{MQJlCAiDMpw(customWebThickness)}x{MQJlCAiDMpw(customFlangeThickness)}", 
				"H_BEAM" => $"H{MQJlCAiDMpw(customHeight)}x{MQJlCAiDMpw(customWidth)}x{MQJlCAiDMpw(customWebThickness)}x{MQJlCAiDMpw(customFlangeThickness)}", 
				_ => $"HỘP {MQJlCAiDMpw(customWidth)}x{MQJlCAiDMpw(customHeight)}x{MQJlCAiDMpw(customWebThickness)}", 
			};
			j6elecOJDrI = true;
			CustomName = customName;
			j6elecOJDrI = false;
		}
		string MQJlCAiDMpw(double double_33)
		{
			return double_33.ToString("0.##", VheJJI7RFjR);
		}
	}

	public void Px9lLIQUUvE(double double_33, double double_34, double double_35, double double_36, double double_37)
	{
		PlacementXFt = double_33;
		PlacementYFt = double_34;
		PlacementZFt = double_35;
		PlacementRotationRad = double_36;
		HasPickedPlacement = true;
		if (double_37 >= 1000.0)
		{
			c13liofBpTe = Math.Round(double_37);
			u8BlLk8omE9("SpanL");
		}
		pTPlLKXnWEV();
	}

	public void keKlLyZjLYK()
	{
		double placementZFt = 0.0;
		PlacementRotationRad = 0.0;
		double placementYFt = 0.0;
		PlacementZFt = placementZFt;
		double placementXFt = 0.0;
		PlacementYFt = placementYFt;
		PlacementXFt = placementXFt;
		HasPickedPlacement = false;
	}

	private void DKplLSkrfPP()
	{
		u8BlLk8omE9("ProfileFamilyHint");
		pUrlLflxxmH();
		zsPlebc4Y1C?.Invoke();
	}

	public TrussDesignerViewModel()
	{
		r35leQ4XQyv = new TrussRelayCommand((object object_1) =>
		{
			pTPlLKXnWEV();
		});
		BG6le6jrm4N = new TrussRelayCommand((object object_1) =>
		{
			hlZlLo5b0MS();
		});
		ujvlerxSZcd = new TrussRelayCommand((object object_1) =>
		{
			FaRlLWJos1p();
		});
		HBFlL5fAnF2();
		RmYlL8HQ2qn();
		wIslC97b6T8();
		TkTlL1Xx9bB();
		pTPlLKXnWEV();
	}

	private void FaRlLWJos1p()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(ConfigPath);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonConvert.SerializeObject(new TrussConfigDto
			{
				TopChordProfileName = wOpleC24PSL?.Name,
				BottomChordProfileName = vPTleiwGyIZ?.Name,
				VerticalWebProfileName = ku0leea77mQ?.Name,
				DiagonalWebProfileName = jjilelCUeyk?.Name,
				ActiveProfileCategory = re0leLk8MLw,
				SelectedTemplate = Aeeli4VcTdA.ToString(),
				SpanL = c13liofBpTe,
				HeightCenter = lr9liApVeRY,
				HeightLeft = y1MlikXeVQg,
				HeightRight = VZjliFs8cwr,
				BayCount = r0sliYNkrWn,
				OverhangLeft = P2YlidFU6QC,
				OverhangRight = jswlipX2ksu,
				MemberExtensionMm = ntPlesR1f9J,
				WebPattern = VkbleXdEisx.ToString(),
				IncludeVerticalWebs = gElle0mNaYN,
				CreateGussetPlates = MkVli5A25Wq,
				GussetPlateThickness = mowliueDlTN,
				GussetMemberClearanceGap = ToWli1KQsUr,
				GussetEdgeClearanceGap = jWpli7HXt9d,
				GussetLapLength = qIkliOcOO7n,
				GussetLayoutMode = DcGliqUZh0n,
				GussetChordAttachment = xdIligWW6g8.ToString(),
				GussetEdgeProtrusionTop = uDFliaXbOPd,
				GussetEdgeProtrusionBottom = VQgliKH8o4L
			}, Formatting.Indented);
			File.WriteAllText(ConfigPath, contents);
			SaveStatusMessage = "Đã lưu cấu hình mặc định thành công!";
			SaveStatusIsError = false;
		}
		catch (Exception ex)
		{
			SaveStatusMessage = "Lỗi lưu cấu hình: " + ex.Message;
			SaveStatusIsError = true;
		}
	}

	private void RmYlL8HQ2qn()
	{
		try
		{
			if (!File.Exists(ConfigPath))
			{
				return;
			}
			TrussConfigDto trussConfigDto = JsonConvert.DeserializeObject<TrussConfigDto>(File.ReadAllText(ConfigPath));
			if (trussConfigDto != null)
			{
				if (!string.IsNullOrEmpty(trussConfigDto.TopChordProfileName))
				{
					wOpleC24PSL = new SteelProfile
					{
						Name = trussConfigDto.TopChordProfileName
					};
				}
				if (!string.IsNullOrEmpty(trussConfigDto.BottomChordProfileName))
				{
					vPTleiwGyIZ = new SteelProfile
					{
						Name = trussConfigDto.BottomChordProfileName
					};
				}
				if (!string.IsNullOrEmpty(trussConfigDto.VerticalWebProfileName))
				{
					ku0leea77mQ = new SteelProfile
					{
						Name = trussConfigDto.VerticalWebProfileName
					};
				}
				if (!string.IsNullOrEmpty(trussConfigDto.DiagonalWebProfileName))
				{
					jjilelCUeyk = new SteelProfile
					{
						Name = trussConfigDto.DiagonalWebProfileName
					};
				}
				if (!string.IsNullOrEmpty(trussConfigDto.ActiveProfileCategory))
				{
					re0leLk8MLw = trussConfigDto.ActiveProfileCategory;
				}
				if (Enum.TryParse<TrussTemplateType>(trussConfigDto.SelectedTemplate, out var result))
				{
					Aeeli4VcTdA = result;
				}
				if (!(trussConfigDto.SpanL <= 0.0))
				{
					c13liofBpTe = trussConfigDto.SpanL;
				}
				if (!(trussConfigDto.HeightCenter <= 0.0))
				{
					lr9liApVeRY = trussConfigDto.HeightCenter;
				}
				if (!(trussConfigDto.HeightLeft <= 0.0))
				{
					y1MlikXeVQg = trussConfigDto.HeightLeft;
				}
				if (!(trussConfigDto.HeightRight <= 0.0))
				{
					VZjliFs8cwr = trussConfigDto.HeightRight;
				}
				if (trussConfigDto.BayCount > 0)
				{
					r0sliYNkrWn = trussConfigDto.BayCount;
				}
				P2YlidFU6QC = trussConfigDto.OverhangLeft;
				jswlipX2ksu = trussConfigDto.OverhangRight;
				ntPlesR1f9J = trussConfigDto.MemberExtensionMm;
				if (Enum.TryParse<TrussWebPattern>(trussConfigDto.WebPattern, out var result2))
				{
					VkbleXdEisx = result2;
				}
				gElle0mNaYN = trussConfigDto.IncludeVerticalWebs;
				MkVli5A25Wq = trussConfigDto.CreateGussetPlates;
				if (!(trussConfigDto.GussetPlateThickness <= 0.0))
				{
					mowliueDlTN = trussConfigDto.GussetPlateThickness;
				}
				if (!(trussConfigDto.GussetMemberClearanceGap <= 0.0))
				{
					ToWli1KQsUr = trussConfigDto.GussetMemberClearanceGap;
				}
				if (!(trussConfigDto.GussetEdgeClearanceGap <= 0.0))
				{
					jWpli7HXt9d = trussConfigDto.GussetEdgeClearanceGap;
				}
				if (!(trussConfigDto.GussetLapLength <= 0.0))
				{
					qIkliOcOO7n = trussConfigDto.GussetLapLength;
				}
				if (!string.IsNullOrEmpty(trussConfigDto.GussetLayoutMode))
				{
					DcGliqUZh0n = trussConfigDto.GussetLayoutMode;
				}
				if (Enum.TryParse<GussetChordAttachment>(trussConfigDto.GussetChordAttachment, out var result3))
				{
					xdIligWW6g8 = result3;
				}
				uDFliaXbOPd = trussConfigDto.GussetEdgeProtrusionTop;
				VQgliKH8o4L = trussConfigDto.GussetEdgeProtrusionBottom;
			}
		}
		catch
		{
		}
	}

	private void HBFlL5fAnF2()
	{
		Presets.Clear();
		Presets.Add(new TrussPreset
		{
			Name = "Khung Nhà Xưởng Tiêu Chuẩn 18m",
			Template = TrussTemplateType.TriangularPratt,
			SpanL = 18000.0,
			HeightCenter = 2800.0,
			HeightLeft = 1500.0,
			HeightRight = 1500.0,
			BayCount = 8,
			OverhangLeft = 0.0,
			OverhangRight = 0.0,
			MemberExtensionMm = 0.0
		});
		Presets.Add(new TrussPreset
		{
			Name = "Khung Nhà Xưởng Vượt Nhịp 24m",
			Template = TrussTemplateType.TriangularPratt,
			SpanL = 24000.0,
			HeightCenter = 3600.0,
			HeightLeft = 1500.0,
			HeightRight = 1500.0,
			BayCount = 12,
			OverhangLeft = 500.0,
			OverhangRight = 500.0,
			MemberExtensionMm = 0.0
		});
		Presets.Add(new TrussPreset
		{
			Name = "Dàn Mái Dốc Canopy 1 Mái 8m",
			Template = TrussTemplateType.MonoPitchPratt,
			SpanL = 8000.0,
			HeightCenter = 1600.0,
			HeightLeft = 800.0,
			HeightRight = 1600.0,
			BayCount = 6,
			OverhangLeft = 0.0,
			OverhangRight = 300.0,
			MemberExtensionMm = 0.0
		});
		Presets.Add(new TrussPreset
		{
			Name = "Dầm Dàn Cánh Song Song 12m",
			Template = TrussTemplateType.ParallelChords,
			SpanL = 12000.0,
			HeightCenter = 1200.0,
			HeightLeft = 1200.0,
			HeightRight = 1200.0,
			BayCount = 8,
			OverhangLeft = 0.0,
			OverhangRight = 0.0,
			MemberExtensionMm = 0.0
		});
		Presets.Add(new TrussPreset
		{
			Name = "Dàn Mái Vòm Cong Parabol 20m",
			Template = TrussTemplateType.BowstringParabol,
			SpanL = 20000.0,
			HeightCenter = 3200.0,
			HeightLeft = 500.0,
			HeightRight = 500.0,
			BayCount = 10,
			OverhangLeft = 0.0,
			OverhangRight = 0.0,
			MemberExtensionMm = 0.0
		});
		OY0li0AnJyJ = Presets.FirstOrDefault();
	}

	private void EeWlLuD6TWj(TrussPreset trussPreset_1)
	{
		Aeeli4VcTdA = trussPreset_1.Template;
		c13liofBpTe = trussPreset_1.SpanL;
		lr9liApVeRY = trussPreset_1.HeightCenter;
		y1MlikXeVQg = trussPreset_1.HeightLeft;
		VZjliFs8cwr = trussPreset_1.HeightRight;
		r0sliYNkrWn = trussPreset_1.BayCount;
		P2YlidFU6QC = trussPreset_1.OverhangLeft;
		jswlipX2ksu = trussPreset_1.OverhangRight;
		ntPlesR1f9J = trussPreset_1.MemberExtensionMm;
		u8BlLk8omE9("SelectedTemplate");
		u8BlLk8omE9("SpanL");
		u8BlLk8omE9("HeightCenter");
		u8BlLk8omE9("HeightLeft");
		u8BlLk8omE9("HeightRight");
		u8BlLk8omE9("BayCount");
		u8BlLk8omE9("OverhangLeft");
		u8BlLk8omE9("OverhangRight");
		u8BlLk8omE9("MemberExtensionMm");
		pTPlLKXnWEV();
	}

	private void TkTlL1Xx9bB()
	{
		string string_ = wOpleC24PSL?.Name;
		string string_2 = vPTleiwGyIZ?.Name;
		string string_3 = ku0leea77mQ?.Name;
		string string_4 = jjilelCUeyk?.Name;
		AvailableProfiles.Clear();
		foreach (SteelProfile item in SteelProfileDatabase.Instance.zqBlMa6GcYO())
		{
			AvailableProfiles.Add(item);
		}
		if (FilteredProfiles == null)
		{
			FilteredProfiles = CollectionViewSource.GetDefaultView(AvailableProfiles);
			FilteredProfiles.Filter = (object object_1) =>
			{
				if (!(object_1 is SteelProfile steelProfile))
				{
					return false;
				}
				return re0leLk8MLw == "Tất Cả" || J83lL25JqZQ(steelProfile.Category) == re0leLk8MLw;
			};
			u8BlLk8omE9("FilteredProfiles");
		}
		wOpleC24PSL = OsmlCtDNjob(string_, "HỘP 100x100", "H150");
		vPTleiwGyIZ = OsmlCtDNjob(string_2, "HỘP 100x100", "H150");
		ku0leea77mQ = OsmlCtDNjob(string_3, "HỘP 50x100", "L60");
		jjilelCUeyk = OsmlCtDNjob(string_4, "HỘP 50x100", "L75");
		u8BlLk8omE9("TopChordProfile");
		u8BlLk8omE9("BottomChordProfile");
		u8BlLk8omE9("VerticalWebProfile");
		u8BlLk8omE9("DiagonalWebProfile");
	}

	public string TN6lL765PXJ(int int_3, int int_4)
	{
		if (int_3 != int_4)
		{
			TrussNodeData trussNodeData = Nodes.FirstOrDefault((TrussNodeData n) => n.Id == int_3);
			TrussNodeData trussNodeData2 = Nodes.FirstOrDefault((TrussNodeData n) => n.Id == int_4);
			if (trussNodeData != null && trussNodeData2 != null)
			{
				CustomWebLink AfyJJgJyUe8 = new CustomWebLink
				{
					NodeAId = int_3,
					NodeBId = int_4
				};
				if (CustomWebLinks.Any((CustomWebLink x) => x.Key == AfyJJgJyUe8.Key))
				{
					return $"Thanh J{int_3}-J{int_4} đã có trong danh sách.";
				}
				if (Members.Any((TrussMemberData m) =>
				{
					if (m.StartNodeId == int_3 && m.EndNodeId == int_4)
					{
						return true;
					}
					return m.StartNodeId == int_4 && m.EndNodeId == int_3;
				}))
				{
					return $"Đã có sẵn thanh nối J{int_3}-J{int_4} trong sơ đồ.";
				}
				bool flag = Math.Abs(trussNodeData.X - trussNodeData2.X) < 1.0;
				AfyJJgJyUe8.Type = ((!flag) ? TrussMemberType.DiagonalWeb : TrussMemberType.VerticalWeb);
				double num = Math.Sqrt((trussNodeData2.X - trussNodeData.X) * (trussNodeData2.X - trussNodeData.X) + (trussNodeData2.Y - trussNodeData.Y) * (trussNodeData2.Y - trussNodeData.Y));
				AfyJJgJyUe8.DisplayText = $"J{int_3} - J{int_4}  ({((!flag) ? "Chéo" : "Đứng")}, {num / 1000.0:F2} m)";
				CustomWebLinks.Add(AfyJJgJyUe8);
				GussetJointsCache.Clear();
				pTPlLKXnWEV();
				return "Đã thêm thanh " + AfyJJgJyUe8.DisplayText;
			}
			return "Không tìm thấy nút đã chọn.";
		}
		return "Phải chọn 2 nút khác nhau.";
	}

	public string oKIlLOmAwGW(int int_3, TrussMemberType trussMemberType_0, double double_33, double double_34)
	{
		if (Nodes.FirstOrDefault((TrussNodeData n) => n.Id == int_3) != null)
		{
			if (Nodes.Count != 0)
			{
				double num = Nodes.Min((TrussNodeData n) => n.X);
				double num2 = Nodes.Max((TrussNodeData n) => n.X);
				double num3 = Nodes.Min((TrussNodeData n) => n.Y);
				double num4 = Nodes.Max((TrussNodeData n) => n.Y);
				double num5 = Math.Max(1.0, num2 - num);
				double num6 = Math.Max(1.0, num4 - num3);
				CustomWebLink H30JJ4KPh88 = new CustomWebLink
				{
					Kind = CustomWebLinkKind.NodeToMemberPerpendicular,
					NodeAId = int_3,
					TargetMemberType = trussMemberType_0,
					TargetHintXRatio = (double_33 - num) / num5,
					TargetHintYRatio = (double_34 - num3) / num6
				};
				if (!CustomWebLinks.Any((CustomWebLink x) => x.Key == H30JJ4KPh88.Key))
				{
					int count = Members.Count;
					CustomWebLinks.Add(H30JJ4KPh88);
					GussetJointsCache.Clear();
					pTPlLKXnWEV();
					if (Members.Count > count)
					{
						H30JJ4KPh88.Type = TrussMemberType.DiagonalWeb;
						TrussNodeData trussNodeData = Nodes.LastOrDefault();
						H30JJ4KPh88.DisplayText = ((trussNodeData != null) ? $"J{int_3} ⟂ {Fp0lLqh6Hjb(trussMemberType_0)} → chân J{trussNodeData.Id} ({trussNodeData.X:F0}, {trussNodeData.Y:F0})" : $"J{int_3} ⟂ {Fp0lLqh6Hjb(trussMemberType_0)} (chống vuông góc)");
						u8BlLk8omE9("CustomWebLinks");
						return $"Đã thêm thanh chống vuông góc từ J{int_3} xuống {Fp0lLqh6Hjb(trussMemberType_0)}.";
					}
					CustomWebLinks.Remove(H30JJ4KPh88);
					GussetJointsCache.Clear();
					pTPlLKXnWEV();
					return $"Không hạ được vuông góc từ J{int_3} xuống {Fp0lLqh6Hjb(trussMemberType_0)} " + "(chân đường vuông góc rơi ra ngoài đoạn thanh).";
				}
				return $"Nút J{int_3} đã có thanh chống vuông góc tới đúng đoạn thanh này.";
			}
			return "Chưa có sơ đồ dàn.";
		}
		return "Không tìm thấy nút đã chọn.";
	}

	private static string Fp0lLqh6Hjb(TrussMemberType trussMemberType_0)
	{
		return trussMemberType_0 switch
		{
			TrussMemberType.VerticalWeb => "thanh đứng", 
			TrussMemberType.TopChord => "cánh trên", 
			TrussMemberType.BottomChord => "cánh dưới", 
			_ => "thanh chéo", 
		};
	}

	public void N9elLgQlSmY(CustomWebLink customWebLink_0)
	{
		if (customWebLink_0 != null && CustomWebLinks.Remove(customWebLink_0))
		{
			GussetJointsCache.Clear();
			pTPlLKXnWEV();
		}
	}

	public void LvIlLapZqvm()
	{
		if (CustomWebLinks.Count != 0)
		{
			CustomWebLinks.Clear();
			GussetJointsCache.Clear();
			pTPlLKXnWEV();
		}
	}

	public void pTPlLKXnWEV()
	{
		TrussProfileSet i6GpkAlZGwDYGvQniXFE_ = new TrussProfileSet
		{
			TopChordProfile = wOpleC24PSL,
			BottomChordProfile = vPTleiwGyIZ,
			VerticalWebProfile = ku0leea77mQ,
			DiagonalWebProfile = jjilelCUeyk
		};
		rkJli6v3JdC.Hq3lMdrOFhL(SelectedTemplate, SpanL, HeightLeft, HeightCenter, HeightRight, BayCount, OverhangLeft, OverhangRight, i6GpkAlZGwDYGvQniXFE_, MemberExtensionMm, TopOverhangLeft, TopOverhangRight, ContinuousTopChord, ContinuousBottomChord, WebPattern, IncludeVerticalWebs, CustomWebLinks);
		Nodes.Clear();
		foreach (TrussNodeData node in rkJli6v3JdC.Nodes)
		{
			Nodes.Add(node);
		}
		Members.Clear();
		foreach (TrussMemberData member in rkJli6v3JdC.Members)
		{
			Members.Add(member);
		}
		XnxlL4iOQQi();
		if (MGBliW6ddua == null || !Nodes.Any((TrussNodeData trussNodeData_1) => trussNodeData_1.Id == MGBliW6ddua.Id))
		{
			MGBliW6ddua = Nodes.FirstOrDefault();
			u8BlLk8omE9("SelectedGussetNode");
		}
		VjclL6duPod();
		LutlCjPgGdF();
		B1clircUOXe?.Invoke();
		vunllHoudBn?.Invoke();
	}

	private void xwMlLEGW450()
	{
		foreach (TrussMemberData member in Members)
		{
			switch (member.Type)
			{
			case TrussMemberType.DiagonalWeb:
				member.Profile = jjilelCUeyk;
				break;
			case TrussMemberType.BottomChord:
				member.Profile = vPTleiwGyIZ;
				break;
			case TrussMemberType.TopChord:
				member.Profile = wOpleC24PSL;
				break;
			case TrussMemberType.VerticalWeb:
				member.Profile = ku0leea77mQ;
				break;
			}
		}
		XnxlL4iOQQi();
		GussetJointsCache.Clear();
		VjclL6duPod();
		B1clircUOXe?.Invoke();
	}

	private void XnxlL4iOQQi()
	{
		ProfileSummaries.Clear();
		double num = 0.0;
		double num2 = 0.0;
		IEnumerable<IGrouping<string, TrussMemberData>> enumerable = Members.GroupBy((TrussMemberData m) =>
		{
			SteelProfile profile = m.Profile;
			object obj;
			if (profile != null)
			{
				obj = profile.Name;
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Unassigned";
			goto IL_001c;
			IL_001c:
			return (string)obj;
		});
		int num3 = 1;
		foreach (IGrouping<string, TrussMemberData> item in enumerable)
		{
			double num4 = item.Sum((TrussMemberData m) => m.LengthM);
			double num5 = item.Sum((TrussMemberData m) => m.WeightKg);
			num += num4;
			num2 += num5;
			ProfileSummaries.Add(new TrussProfileSummaryItem
			{
				Code = $"S{num3++:D2}",
				ProfileName = item.Key,
				MemberCount = item.Count(),
				TotalLengthM = num4,
				TotalWeightKg = num5
			});
		}
		TotalLengthM = num;
		TotalWeightKg = num2;
	}

	private void hlZlLo5b0MS()
	{
		if (string.IsNullOrWhiteSpace(CustomName))
		{
			return;
		}
		SteelProfile x0AJJkkf4nm = new SteelProfile
		{
			Name = CustomName.Trim(),
			Category = CustomCategory,
			Standard = "Custom / Market",
			Height = CustomHeight,
			Width = CustomWidth,
			WebThickness = CustomWebThickness,
			FlangeThickness = CustomFlangeThickness,
			Gap = ((!IsGapVisible) ? 0.0 : CustomGap)
		};
		if (!SteelProfileDatabase.Instance.hm4lMEJJqLg(x0AJJkkf4nm, out var string_))
		{
			SaveStatusMessage = "Không lưu được: " + string_;
			SaveStatusIsError = true;
			return;
		}
		TkTlL1Xx9bB();
		SteelProfile steelProfile = AvailableProfiles.FirstOrDefault((SteelProfile p) => p.Name == x0AJJkkf4nm.Name);
		if (steelProfile != null)
		{
			TopChordProfile = steelProfile;
		}
		SaveStatusMessage = $"Đã lưu '{x0AJJkkf4nm.Name}' vào SQLite ({x0AJJkkf4nm.WeightKgM:F2} kg/m). Tổng {AvailableProfiles.Count} tiết diện.";
		SaveStatusIsError = false;
	}

	private void u8BlLk8omE9([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	public void bNWlLA4IDhw(int? nullable_0 = null)
	{
		if (!nullable_0.HasValue)
		{
			NodeConnectionModelsCache.Clear();
		}
		else
		{
			NodeConnectionModelsCache.Remove(nullable_0.Value);
		}
		d59leyVVMeh?.Invoke();
		hUWleS5Qn9t?.Invoke();
	}

	public TrussShopDrawingPayload lXClLF7xvIj()
	{
		Dictionary<int, GussetJointConfig> dictionary = new Dictionary<int, GussetJointConfig>();
		foreach (KeyValuePair<int, GussetJointConfig> item in GussetJointsCache)
		{
			if (item.Value != null)
			{
				dictionary[item.Key] = item.Value;
			}
		}
		return new TrussShopDrawingPayload
		{
			Nodes = Nodes.ToList(),
			Members = Members.ToList(),
			TrussName = EtabsGroupName,
			GussetPlateThickness = GussetPlateThickness,
			GussetMemberClearanceGap = GussetMemberClearanceGap,
			GussetEdgeClearanceGap = GussetEdgeClearanceGap,
			GussetLapLength = GussetLapLength,
			GussetLayoutMode = GussetLayoutMode,
			GussetChordAttachment = GussetChordAttachment,
			GussetEdgeProtrusionTop = GussetEdgeProtrusionTop,
			GussetEdgeProtrusionBottom = GussetEdgeProtrusionBottom,
			MemberExtensionMm = MemberExtensionMm,
			JointsCache = dictionary,
			Options = rs9lCqx0xM0()
		};
	}

	public ConnectionModel W0clLYJ9Lsn(TrussNodeData? targetNode = null)
	{
		TrussNodeData trussNodeData = targetNode ?? SelectedGussetNode ?? Nodes.FirstOrDefault();
		if (trussNodeData != null)
		{
			int num = (int)Math.Max(1.0, Math.Round(ShopGussetScale));
			if (!NodeConnectionModelsCache.TryGetValue(trussNodeData.Id, out var value) || value == null)
			{
				if (!GussetJointsCache.TryGetValue(trussNodeData.Id, out var value2) || value2 == null)
				{
					GussetJointConfig cxqapSl3fEgs2y81ec5k_ = new GussetJointConfig
					{
						NodeId = trussNodeData.Id,
						PlateThickness = GussetPlateThickness,
						MemberClearanceGap = GussetMemberClearanceGap,
						EdgeClearanceGap = GussetEdgeClearanceGap,
						DefaultLapLength = GussetLapLength,
						LayoutMode = GussetLayoutMode,
						ChordAttachment = GussetChordAttachment,
						EdgeProtrusionTopChord = GussetEdgeProtrusionTop,
						EdgeProtrusionBottomChord = GussetEdgeProtrusionBottom
					};
					value2 = ypFliySNElo.Aj8lM34q14O(trussNodeData, Members.ToList(), Nodes.ToList(), cxqapSl3fEgs2y81ec5k_);
					GussetJointsCache[trussNodeData.Id] = value2;
				}
				List<TrussMemberBody> ireadOnlyList_ = TrussMemberBodyBuilder.mw8lxOcwSut(Members.ToList(), Nodes.ToList(), GussetMemberClearanceGap, MemberExtensionMm);
				Dictionary<int, TrussMemberData> ireadOnlyDictionary_ = Members.ToDictionary((TrussMemberData m) => m.Id);
				TrussMarkHelper.FqxlxkAxXgN(ireadOnlyList_, ireadOnlyDictionary_, Members.ToList(), Nodes.ToList(), rs9lCqx0xM0(), out var dictionary_);
				ConnectionModel connectionModel = GussetConnectionModelBuilder.x3klm1iOg90(trussNodeData, Members.ToList(), Nodes.ToList(), value2, dictionary_, $"BM{trussNodeData.Id}", num, ShowNodeSideSection, ShowNodeIso3D, ShowNodeBomTable, ShowNodeWeldSymbols, ShowNodeHiddenLines);
				connectionModel.Sheet.IncludePlateDetails = ShowPlateSinglePart;
				NodeConnectionModelsCache[trussNodeData.Id] = connectionModel;
				return connectionModel;
			}
			TrussDrawingLayoutBuilder.i81l3s1VpqQ(value, trussNodeData.Id, num, ShowNodeSideSection, ShowNodeIso3D, ShowPlateSinglePart, ShowNodeBomTable, ShowNodeWeldSymbols, ShowNodeHiddenLines);
			return value;
		}
		return new ConnectionModel
		{
			Name = "NÚT DÀN"
		};
	}

	public List<PartSolid> AJalLdOjX3C(bool bool_32 = false)
	{
		if (Nodes == null || Nodes.Count == 0 || Members == null || Members.Count == 0)
		{
			return new List<PartSolid>();
		}
		List<BoltGripInfo> list_;
		if (bool_32 || Is3DNodeDetailMode)
		{
			return GussetConnectionModelBuilder.iIBlmOitrRg(W0clLYJ9Lsn(SelectedGussetNode), out list_, Show3DGussetPlates, Show3DWelds);
		}
		GussetJointConfig cxqapSl3fEgs2y81ec5k_ = new GussetJointConfig
		{
			PlateThickness = GussetPlateThickness,
			MemberClearanceGap = GussetMemberClearanceGap,
			EdgeClearanceGap = GussetEdgeClearanceGap,
			DefaultLapLength = GussetLapLength,
			LayoutMode = GussetLayoutMode,
			ChordAttachment = GussetChordAttachment,
			EdgeProtrusionTopChord = GussetEdgeProtrusionTop,
			EdgeProtrusionBottomChord = GussetEdgeProtrusionBottom
		};
		return GussetConnectionModelBuilder.t08lmgckND4(Nodes, Members, GussetJointsCache, GussetMemberClearanceGap, MemberExtensionMm, cxqapSl3fEgs2y81ec5k_, Show3DGussetPlates && CreateGussetPlates, Show3DWelds);
	}

	public List<DrawingSheetPage> jG0lLpWhVjC(bool bool_32 = false)
	{
		if (Nodes == null || Nodes.Count == 0 || Members == null || Members.Count == 0)
		{
			ShopPreviewPages = new List<DrawingSheetPage>();
			ShopPageIndex = 0;
			ShopStatusText = "Chưa có hình học dàn để tạo bản vẽ.";
			return ShopPreviewPages;
		}
		List<DrawingSheetPage> list;
		if (!IsShopSingleNodeScope)
		{
			if (!IsShopElevationOnlyScope)
			{
				list = TrussDrawingLayoutBuilder.bAJl3CDywDi(lXClLF7xvIj(), NodeConnectionModelsCache, ShowNodeSideSection, ShowNodeIso3D, ShowPlateSinglePart, ShowNodeBomTable, ShowNodeWeldSymbols, ShowNodeHiddenLines, out var bupqPllR7GWQwEVJVp0l_);
				jbXle87au7d = bupqPllR7GWQwEVJVp0l_;
				ShopStatusText = $"Hồ sơ Toàn Dàn ({list.Count} tờ A3 — {ShopNodesPerSheet} nút/tờ | TL Khung 1:{ShopElevationScale:0}, TL Nút 1:{ShopGussetScale:0}) | {bupqPllR7GWQwEVJVp0l_.Marks.Count} mã thanh ({bupqPllR7GWQwEVJVp0l_.TotalSteelWeightKg:F1} kg) + {bupqPllR7GWQwEVJVp0l_.Joints.Count} nút bản mã ({bupqPllR7GWQwEVJVp0l_.TotalPlateWeightKg:F1} kg).";
			}
			else
			{
				list = TrussDrawingLayoutBuilder.tPDl3U8TifN(lXClLF7xvIj(), ShowNodeBomTable, out var trussShopDrawingData_2);
				jbXle87au7d = trussShopDrawingData_2;
				ShopStatusText = $"Mặt đứng Tổng thể Khung dàn (TL 1:{ShopElevationScale:0}): {trussShopDrawingData_2.Marks.Count} mã thanh ({trussShopDrawingData_2.TotalSteelWeightKg:F1} kg) + {trussShopDrawingData_2.Joints.Count} nút bản mã ({trussShopDrawingData_2.TotalPlateWeightKg:F1} kg).";
			}
		}
		else
		{
			TrussNodeData trussNodeData = SelectedGussetNode ?? Nodes.FirstOrDefault();
			list = TrussDrawingLayoutBuilder.Gm6l3H41MwT(W0clLYJ9Lsn(trussNodeData));
			ShopStatusText = $"Chi tiết Nút J{trussNodeData?.Id ?? 1}: {list.Count} tờ A3 (TL 1:{ShopGussetScale:0}). Kéo thả để tinh chỉnh Dim/Tag/Khung nhìn.";
		}
		pellezyOV11 = list;
		if (bool_32 || UkOllVX4xmR >= pellezyOV11.Count)
		{
			UkOllVX4xmR = 0;
		}
		GxDlCHY6Euq();
		u8BlLk8omE9("ShopPreviewPages");
		u8BlLk8omE9("ShopPageIndex");
		u8BlLk8omE9("ShopPageLabel");
		u8BlLk8omE9("CurrentShopPage");
		return pellezyOV11;
	}

	private List<TrussSheetLayout> ViwlLtRTyrC()
	{
		if (CustomSheetPlans.Count <= 0)
		{
			TrussShopDrawingPayload fs6voqlJSgY9LUIY8uph_ = lXClLF7xvIj();
			return TrussDrawingLayoutBuilder.ukPl3Lfhd5k(jbXle87au7d = jbXle87au7d ?? new TrussShopDrawingDataBuilder().UjDlmVJkEva(fs6voqlJSgY9LUIY8uph_), fs6voqlJSgY9LUIY8uph_, ShowNodeBomTable);
		}
		return CustomSheetPlans;
	}

	public void XpvlLzcBeD0()
	{
		if (CustomSheetPlans.Count > 0)
		{
			return;
		}
		List<TrussSheetLayout> list = ViwlLtRTyrC();
		CustomSheetPlans.Clear();
		foreach (TrussSheetLayout item in list)
		{
			CustomSheetPlans.Add(new TrussSheetLayout
			{
				Title = item.Title,
				ViewKeys = new List<string>(item.ViewKeys)
			});
		}
	}

	private string OJKlCV0d3mH(string string_11, Dictionary<int, GussetJointDetail> dictionary_2)
	{
		if (!string.IsNullOrWhiteSpace(string_11))
		{
			if (!string.Equals(string_11, "ELEV_MAIN", StringComparison.OrdinalIgnoreCase))
			{
				if (!string.Equals(string_11, "ELEV_ISO3D", StringComparison.OrdinalIgnoreCase))
				{
					if (!string.Equals(string_11, "ELEV_BOM_MEMBERS", StringComparison.OrdinalIgnoreCase))
					{
						if (string.Equals(string_11, "ELEV_BOM_PLATES", StringComparison.OrdinalIgnoreCase) || string.Equals(string_11, "ELEV_BOM", StringComparison.OrdinalIgnoreCase))
						{
							return "Bảng TK Vật tư Liên kết (Bản mã + Hàn)";
						}
						if (!string_11.StartsWith("NODE:", StringComparison.OrdinalIgnoreCase) || !int.TryParse(string_11.Substring("NODE:".Length), out var result))
						{
							return string_11;
						}
						if (dictionary_2.TryGetValue(result, out var value))
						{
							string value2 = ((value.MirrorOfKeys != null && value.MirrorOfKeys.Count > 0) ? (" (ĐX: " + string.Join(",", value.MirrorOfKeys) + ")") : string.Empty);
							return $"Chi tiết Nút J{result} - {value.PlateMark}{value2} (1:{ShopGussetScale:0})";
						}
						return $"Chi tiết Nút J{result} (1:{ShopGussetScale:0})";
					}
					return "Bảng TK Cấu kiện Thanh dàn";
				}
				return "Phối cảnh 3D Trục đo Khung";
			}
			return $"Mặt đứng Khung dàn (TL 1:{ShopElevationScale:0})";
		}
		return "(Trống)";
	}

	private string oSZlCn8Ps8y(string string_11)
	{
		if (!string.Equals(string_11, "ELEV_MAIN", StringComparison.OrdinalIgnoreCase))
		{
			if (string.Equals(string_11, "ELEV_ISO3D", StringComparison.OrdinalIgnoreCase))
			{
				return "3D Khung";
			}
			if (!string.Equals(string_11, "ELEV_BOM_MEMBERS", StringComparison.OrdinalIgnoreCase))
			{
				if (string.Equals(string_11, "ELEV_BOM_PLATES", StringComparison.OrdinalIgnoreCase) || string.Equals(string_11, "ELEV_BOM", StringComparison.OrdinalIgnoreCase))
				{
					return "TK Liên kết";
				}
				if (string_11 != null && string_11.StartsWith("NODE:", StringComparison.OrdinalIgnoreCase))
				{
					return "J" + string_11.Substring("NODE:".Length);
				}
				return string_11 ?? string.Empty;
			}
			return "TK Thanh";
		}
		return "MĐ Khung";
	}

	private void yNnlCsTN8ks(string string_11)
	{
		if (string.IsNullOrWhiteSpace(string_11))
		{
			return;
		}
		if (!string.Equals(string_11, "ELEV_MAIN", StringComparison.OrdinalIgnoreCase))
		{
			if (string.Equals(string_11, "ELEV_ISO3D", StringComparison.OrdinalIgnoreCase))
			{
				ElevationBlockOffsets.Remove("__ISO3D__");
			}
			else if (!string.Equals(string_11, "ELEV_BOM_MEMBERS", StringComparison.OrdinalIgnoreCase))
			{
				if (!string.Equals(string_11, "ELEV_BOM_PLATES", StringComparison.OrdinalIgnoreCase) && !string.Equals(string_11, "ELEV_BOM", StringComparison.OrdinalIgnoreCase))
				{
					if (string_11.StartsWith("NODE:", StringComparison.OrdinalIgnoreCase) && int.TryParse(string_11.Substring("NODE:".Length), out var result) && NodeConnectionModelsCache != null && NodeConnectionModelsCache.TryGetValue(result, out var value) && value?.Sheet?.BlockOffsets != null)
					{
						value.Sheet.BlockOffsets.Clear();
					}
				}
				else
				{
					ElevationBlockOffsets.Remove("__BOM_PLATES__");
					ElevationBlockOffsets.Remove("__BOM__");
				}
			}
			else
			{
				ElevationBlockOffsets.Remove("__BOM_MEMBERS__");
			}
		}
		else
		{
			ElevationBlockOffsets.Remove("__ELEV__");
		}
	}

	public void GxDlCHY6Euq()
	{
		List<TrussSheetLayout> list = ViwlLtRTyrC();
		Dictionary<int, GussetJointDetail> dictionary = new Dictionary<int, GussetJointDetail>();
		if (jbXle87au7d?.AllJoints != null)
		{
			foreach (GussetJointDetail allJoint in jbXle87au7d.AllJoints)
			{
				dictionary[allJoint.NodeId] = allJoint;
			}
		}
		if (jbXle87au7d?.Joints != null)
		{
			foreach (GussetJointDetail joint in jbXle87au7d.Joints)
			{
				dictionary[joint.NodeId] = joint;
			}
		}
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		SheetBrowserItems.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			TrussSheetLayout zcqH3NlJbD8h8C91q418 = list[i];
			List<string> list2 = zcqH3NlJbD8h8C91q418.ViewKeys.Select(oSZlCn8Ps8y).ToList();
			string value = ((list2.Count > 0) ? string.Join(", ", list2) : "Trống");
			SheetBrowserItems.Add(new TrussSheetPreviewItem
			{
				SheetIndex = i,
				DisplayName = $"Tờ {i + 1}: {value}",
				ViewCount = zcqH3NlJbD8h8C91q418.ViewKeys.Count
			});
			foreach (string viewKey in zcqH3NlJbD8h8C91q418.ViewKeys)
			{
				if (!dictionary2.ContainsKey(viewKey))
				{
					dictionary2[viewKey] = i + 1;
				}
			}
		}
		TrussDrawingViewItem? pfKleamtmSk = PfKleamtmSk;
		object obj;
		if (pfKleamtmSk != null)
		{
			obj = pfKleamtmSk.ViewKey;
			if (obj != null)
			{
				goto IL_034f;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_034f;
		IL_034f:
		string zvHJJFKPjdB = (string)obj;
		AvailableViewItems.Clear();
		List<(string, string)> list3 = new List<(string, string)>
		{
			("ELEV_MAIN", "Khung dàn"),
			("ELEV_ISO3D", "3D Khung"),
			("ELEV_BOM_MEMBERS", "Thống kê"),
			("ELEV_BOM_PLATES", "Thống kê")
		};
		foreach (TrussNodeData item in Nodes.OrderBy((TrussNodeData x) => x.Id))
		{
			list3.Add(($"NODE:{item.Id}", "Chi tiết Nút"));
		}
		foreach (var item2 in list3)
		{
			string text = ((!dictionary2.TryGetValue(item2.Item1, out var value2)) ? "[Chưa đặt] " : $"[Tờ {value2}] ");
			AvailableViewItems.Add(new TrussDrawingViewItem
			{
				ViewKey = item2.Item1,
				DisplayName = text + OJKlCV0d3mH(item2.Item1, dictionary),
				Category = item2.Item2
			});
		}
		PfKleamtmSk = AvailableViewItems.FirstOrDefault((TrussDrawingViewItem x) => x.ViewKey == zvHJJFKPjdB) ?? AvailableViewItems.FirstOrDefault((TrussDrawingViewItem x) => x.ViewKey.StartsWith("NODE:", StringComparison.OrdinalIgnoreCase)) ?? AvailableViewItems.FirstOrDefault();
		u8BlLk8omE9("SelectedAvailableViewItem");
		phAlCUVPjna();
	}

	private void phAlCUVPjna()
	{
		List<TrussSheetLayout> list = ViwlLtRTyrC();
		Dictionary<int, GussetJointDetail> dictionary = new Dictionary<int, GussetJointDetail>();
		if (jbXle87au7d?.AllJoints != null)
		{
			foreach (GussetJointDetail allJoint in jbXle87au7d.AllJoints)
			{
				dictionary[allJoint.NodeId] = allJoint;
			}
		}
		if (jbXle87au7d?.Joints != null)
		{
			foreach (GussetJointDetail joint in jbXle87au7d.Joints)
			{
				dictionary[joint.NodeId] = joint;
			}
		}
		JlIle58wIO3 = true;
		M9jleqYxuDP = SheetBrowserItems.FirstOrDefault((TrussSheetPreviewItem s) => s.SheetIndex == UkOllVX4xmR);
		u8BlLk8omE9("SelectedSheetBrowserItem");
		JlIle58wIO3 = false;
		TrussDrawingViewItem? trussDrawingViewItem2 = dmwleg2WDTP;
		object obj;
		if (trussDrawingViewItem2 != null)
		{
			obj = trussDrawingViewItem2.ViewKey;
			if (obj != null)
			{
				goto IL_00d7;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_00d7;
		IL_00d7:
		string CinJJtD5R5g = (string)obj;
		CurrentSheetViewItems.Clear();
		if (UkOllVX4xmR >= 0 && UkOllVX4xmR < list.Count)
		{
			foreach (string viewKey in list[UkOllVX4xmR].ViewKeys)
			{
				CurrentSheetViewItems.Add(new TrussDrawingViewItem
				{
					ViewKey = viewKey,
					DisplayName = OJKlCV0d3mH(viewKey, dictionary),
					Category = (viewKey.StartsWith("NODE:", StringComparison.OrdinalIgnoreCase) ? "Chi tiết Nút" : "Khung dàn")
				});
			}
		}
		dmwleg2WDTP = CurrentSheetViewItems.FirstOrDefault((TrussDrawingViewItem x) => x.ViewKey == CinJJtD5R5g) ?? CurrentSheetViewItems.FirstOrDefault();
		u8BlLk8omE9("SelectedCurrentSheetViewItem");
	}

	public void fcelCLFA4Mu()
	{
		TrussDrawingViewItem NbcJDVqq498 = SelectedAvailableViewItem;
		if (NbcJDVqq498 != null && !string.IsNullOrWhiteSpace(NbcJDVqq498.ViewKey))
		{
			if (!IsShopFullTrussScope)
			{
				VEOlekQDWxr = 0;
			}
			XpvlLzcBeD0();
			if (CustomSheetPlans.Count == 0)
			{
				CustomSheetPlans.Add(new TrussSheetLayout
				{
					Title = "Tờ 1"
				});
			}
			int num = Math.Max(0, Math.Min(UkOllVX4xmR, CustomSheetPlans.Count - 1));
			TrussSheetLayout zcqH3NlJbD8h8C91q418 = CustomSheetPlans[num];
			if (zcqH3NlJbD8h8C91q418.ViewKeys.Any((string k) => string.Equals(k, NbcJDVqq498.ViewKey, StringComparison.OrdinalIgnoreCase)))
			{
				ShopStatusText = $"View [{NbcJDVqq498.DisplayName}] đã có sẵn trên Tờ {num + 1}.";
			}
			else
			{
				yNnlCsTN8ks(NbcJDVqq498.ViewKey);
				zcqH3NlJbD8h8C91q418.ViewKeys.Add(NbcJDVqq498.ViewKey);
				ShopStatusText = $"Đã thêm [{NbcJDVqq498.DisplayName}] vào Tờ {num + 1} (tự động căn chỗ trống không đè View).";
				hUWleS5Qn9t?.Invoke();
			}
		}
	}

	public void b0llCC1Lunl()
	{
		TrussDrawingViewItem rMKJDspbb0E = SelectedCurrentSheetViewItem;
		if (rMKJDspbb0E == null || string.IsNullOrWhiteSpace(rMKJDspbb0E.ViewKey))
		{
			return;
		}
		if (!IsShopFullTrussScope)
		{
			VEOlekQDWxr = 0;
		}
		XpvlLzcBeD0();
		int num = Math.Max(0, Math.Min(UkOllVX4xmR, CustomSheetPlans.Count - 1));
		if (num < CustomSheetPlans.Count)
		{
			CustomSheetPlans[num].ViewKeys.RemoveAll((string k) => string.Equals(k, rMKJDspbb0E.ViewKey, StringComparison.OrdinalIgnoreCase));
			ShopStatusText = $"Đã gỡ [{rMKJDspbb0E.DisplayName}] khỏi Tờ {num + 1}.";
			hUWleS5Qn9t?.Invoke();
		}
	}

	public void tZNlCiydURR(int int_3)
	{
		TrussDrawingViewItem selectedCurrentSheetViewItem = SelectedCurrentSheetViewItem;
		if (selectedCurrentSheetViewItem == null || string.IsNullOrWhiteSpace(selectedCurrentSheetViewItem.ViewKey))
		{
			return;
		}
		if (!IsShopFullTrussScope)
		{
			VEOlekQDWxr = 0;
		}
		XpvlLzcBeD0();
		int num = Math.Max(0, Math.Min(UkOllVX4xmR, CustomSheetPlans.Count - 1));
		int num2 = num + int_3;
		if (num2 < 0)
		{
			ShopStatusText = "Đang ở Tờ đầu tiên, không thể chuyển về tờ trước.";
			return;
		}
		while (num2 >= CustomSheetPlans.Count)
		{
			CustomSheetPlans.Add(new TrussSheetLayout
			{
				Title = $"Tờ {CustomSheetPlans.Count + 1} — Tùy chọn"
			});
		}
		string HydJDL3D4YT = selectedCurrentSheetViewItem.ViewKey;
		yNnlCsTN8ks(HydJDL3D4YT);
		CustomSheetPlans[num].ViewKeys.RemoveAll((string k) => string.Equals(k, HydJDL3D4YT, StringComparison.OrdinalIgnoreCase));
		if (!CustomSheetPlans[num2].ViewKeys.Any((string k) => string.Equals(k, HydJDL3D4YT, StringComparison.OrdinalIgnoreCase)))
		{
			CustomSheetPlans[num2].ViewKeys.Add(HydJDL3D4YT);
		}
		UkOllVX4xmR = num2;
		ShopStatusText = $"Đã chuyển [{selectedCurrentSheetViewItem.DisplayName}] từ Tờ {num + 1} sang Tờ {num2 + 1}.";
		hUWleS5Qn9t?.Invoke();
	}

	public void A6flCe9Tqal()
	{
		if (!IsShopFullTrussScope)
		{
			VEOlekQDWxr = 0;
		}
		XpvlLzcBeD0();
		CustomSheetPlans.Add(new TrussSheetLayout
		{
			Title = $"Tờ {CustomSheetPlans.Count + 1} — Tùy chọn"
		});
		UkOllVX4xmR = CustomSheetPlans.Count - 1;
		ShopStatusText = $"Đã tạo thêm Tờ {UkOllVX4xmR + 1} (trống). Chọn View ở danh sách dưới và bấm '+ Thêm vào Tờ'.";
		hUWleS5Qn9t?.Invoke();
	}

	public void mvilClyV1L4()
	{
		XpvlLzcBeD0();
		if (CustomSheetPlans.Count > 1)
		{
			int value = UkOllVX4xmR + 1;
			int index = Math.Max(0, Math.Min(UkOllVX4xmR, CustomSheetPlans.Count - 1));
			CustomSheetPlans.RemoveAt(index);
			UkOllVX4xmR = Math.Max(0, Math.Min(UkOllVX4xmR, CustomSheetPlans.Count - 1));
			ShopStatusText = $"Đã xóa Tờ {value}. Còn lại {CustomSheetPlans.Count} tờ A3.";
			hUWleS5Qn9t?.Invoke();
		}
		else
		{
			ShopStatusText = "Cần giữ lại tối thiểu 1 tờ bản vẽ trong hồ sơ.";
		}
	}

	public void mxflCM6D48u()
	{
		CustomSheetPlans.Clear();
		ElevationBlockOffsets.Clear();
		bNWlLA4IDhw();
		ShopStatusText = $"Đã khôi phục bố cục các tờ mặc định ({ShopNodesPerSheet} nút/tờ) và đặt lại toàn bộ vị trí khung nhìn.";
	}

	private void wIslC97b6T8()
	{
		AssignNodalLoadCommand = new TrussRelayCommand((object object_1) =>
		{
			uLNlCv7E2yy();
		});
		ClearNodalLoadCommand = new TrussRelayCommand((object object_1) =>
		{
			MiJlCBWk5vG();
		});
		DistributeRoofLoadCommand = new TrussRelayCommand((object object_1) =>
		{
			ppNlCwsP5Ak();
		});
		AssignMemberLoadCommand = new TrussRelayCommand((object object_1) =>
		{
			KrOlCQ4yOZf();
		});
		AssignSupportCommand = new TrussRelayCommand((object object_1) =>
		{
			RywlC65we7g();
		});
		RemoveSupportCommand = new TrussRelayCommand((object object_1) =>
		{
			rpGlCrP6W0y();
		});
		SelectTopChordNodesCommand = new TrussRelayCommand((object object_1) =>
		{
			Hu1lCPFhOBA(TrussNodeRole.TopChord, TrussNodeRole.TopOverhang);
		});
		SelectBottomChordNodesCommand = new TrussRelayCommand((object object_1) =>
		{
			Hu1lCPFhOBA(TrussNodeRole.BottomChord, TrussNodeRole.BottomOverhang);
		});
		SelectSupportNodesCommand = new TrussRelayCommand((object object_1) =>
		{
			zywlCRWEg3v();
		});
		SelectAllNodesCommand = new TrussRelayCommand((object object_1) =>
		{
			zrclCJD9lD8();
		});
		ClearNodeSelectionCommand = new TrussRelayCommand((object object_1) =>
		{
			aH8lCDsNtgB();
		});
		AddPatternCommand = new TrussRelayCommand((object object_1) =>
		{
			CBmlCX4gqcJ();
		});
		RemovePatternCommand = new TrussRelayCommand((object object_1) =>
		{
			CRUlCIahqjK();
		});
		RenamePatternCommand = new TrussRelayCommand((object object_1) =>
		{
			rr2lC0L32sG();
		});
		AddComboCommand = new TrussRelayCommand((object object_1) =>
		{
			jLvlCSGqPIf();
		});
		RemoveComboCommand = new TrussRelayCommand((object object_1) =>
		{
			mPDlCWSbbbb();
		});
		RenameComboCommand = new TrussRelayCommand((object object_1) =>
		{
			mMmlC8PWQgy();
		});
		AddComboTermCommand = new TrussRelayCommand((object object_1) =>
		{
			WbrlC5kwT2R();
		});
		DeleteComboTermCommand = new TrussRelayCommand((object object_1) =>
		{
			PHElCutUipF(object_1 as TrussLoadComboTerm);
		});
		ResetCombosTcvnCommand = new TrussRelayCommand((object object_1) =>
		{
			CxelC19X8fy();
		});
		ComputeWindCommand = new TrussRelayCommand((object object_1) =>
		{
			dCTlC7qp3lk();
		});
		ApplyWindCommand = new TrussRelayCommand((object object_1) =>
		{
			xjelCO6tcNx();
		});
		RemoveOrphansCommand = new TrussRelayCommand((object object_1) =>
		{
			XNplCymMoN0();
		});
		SaveAnalysisCommand = new TrussRelayCommand((object object_1) =>
		{
			DOslCmu1oYv(bool_32: true);
		});
		RefreshEtabsInstancesCommand = new TrussRelayCommand((object object_1) =>
		{
			jkYlCgEprOp();
		});
		RefreshRobotInstancesCommand = new TrussRelayCommand((object object_1) =>
		{
			zWflC44JKyR();
		});
		DeleteNodalLoadCommand = new TrussRelayCommand((object object_1) =>
		{
			ha1lCGSlNDw(object_1 as TrussNodalLoad);
		});
		DeleteMemberLoadCommand = new TrussRelayCommand((object object_1) =>
		{
			j3HlChYFU9S(object_1 as TrussMemberLoad);
		});
		ECFlCxHmqwC();
		if (Analysis.Patterns.Count == 0)
		{
			Analysis.T9qlZab7cZa();
		}
		usLllipah7G = Analysis.Patterns.FirstOrDefault();
		QDXllOB4SOd = Analysis.Combos.FirstOrDefault();
		y8FllUBB85u = true;
	}

	private void ECFlCxHmqwC()
	{
		try
		{
			if (!File.Exists(AnalysisConfigPath))
			{
				return;
			}
			TrussAnalysisDto trussAnalysisDto = JsonConvert.DeserializeObject<TrussAnalysisDto>(File.ReadAllText(AnalysisConfigPath));
			if (trussAnalysisDto == null || trussAnalysisDto.Version != 1)
			{
				return;
			}
			Analysis.Patterns.Clear();
			foreach (TrussLoadPattern pattern in trussAnalysisDto.Patterns)
			{
				Analysis.Patterns.Add(pattern);
			}
			Analysis.Combos.Clear();
			foreach (TrussLoadCombo combo in trussAnalysisDto.Combos)
			{
				Analysis.Combos.Add(combo);
			}
			Analysis.NodalLoads.Clear();
			foreach (TrussNodalLoad nodalLoad in trussAnalysisDto.NodalLoads)
			{
				Analysis.NodalLoads.Add(nodalLoad);
			}
			Analysis.MemberLoads.Clear();
			foreach (TrussMemberLoad memberLoad in trussAnalysisDto.MemberLoads)
			{
				Analysis.MemberLoads.Add(memberLoad);
			}
			Analysis.Supports.Clear();
			foreach (TrussSupport support in trussAnalysisDto.Supports)
			{
				Analysis.Supports.Add(support);
			}
			Analysis.IncludeSelfWeight = trussAnalysisDto.IncludeSelfWeight;
			Analysis.ApplyPlanarRestraint = trussAnalysisDto.ApplyPlanarRestraint;
			Analysis.ReleaseWebEnds = trussAnalysisDto.ReleaseWebEnds;
			Analysis.ReleaseChordEnds = trussAnalysisDto.ReleaseChordEnds;
			if (!string.IsNullOrEmpty(trussAnalysisDto.MaterialGrade))
			{
				Analysis.MaterialGrade = trussAnalysisDto.MaterialGrade;
			}
		}
		catch
		{
		}
	}

	public void DOslCmu1oYv(bool bool_32 = false)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(AnalysisConfigPath);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			TrussAnalysisDto value = new TrussAnalysisDto
			{
				Version = 1,
				Patterns = Analysis.Patterns.ToList(),
				Combos = Analysis.Combos.ToList(),
				NodalLoads = Analysis.NodalLoads.ToList(),
				MemberLoads = Analysis.MemberLoads.ToList(),
				Supports = Analysis.Supports.ToList(),
				IncludeSelfWeight = Analysis.IncludeSelfWeight,
				ApplyPlanarRestraint = Analysis.ApplyPlanarRestraint,
				ReleaseWebEnds = Analysis.ReleaseWebEnds,
				ReleaseChordEnds = Analysis.ReleaseChordEnds,
				MaterialGrade = Analysis.MaterialGrade
			};
			File.WriteAllText(AnalysisConfigPath, JsonConvert.SerializeObject(value, Formatting.Indented));
			if (bool_32)
			{
				AnalysisStatus = "Đã lưu sơ đồ tính.";
			}
		}
		catch (Exception ex)
		{
			if (bool_32)
			{
				AnalysisStatus = "Lỗi lưu sơ đồ tính: " + ex.Message;
			}
		}
	}

	internal void LutlCjPgGdF()
	{
		if (!y8FllUBB85u)
		{
			return;
		}
		Analysis.aRGlZKX94un(Nodes.ToList());
		Analysis.BlClZE6lwsI(Nodes.ToList(), Members.ToList());
		HashSet<string> jalJDlKpFTv = new HashSet<string>(from n in Nodes
			where n.Key != null
			select n.Key, StringComparer.Ordinal);
		foreach (string item in SelectedNodeKeys.Where((string k) => !jalJDlKpFTv.Contains(k)).ToList())
		{
			SelectedNodeKeys.Remove(item);
		}
		Dictionary<int, TrussNodeData> TKMJDMlUyGe = Nodes.ToDictionary((TrussNodeData n) => n.Id);
		HashSet<string> oS9JD9J8mPP = new HashSet<string>(from m in Members
			select TrussMemberKeyHelper.vlLlZOC6tlF(m, TKMJDMlUyGe) into k
			where k != null
			select k, StringComparer.Ordinal);
		foreach (string item2 in SelectedMemberKeys.Where((string k) => !oS9JD9J8mPP.Contains(k)).ToList())
		{
			SelectedMemberKeys.Remove(item2);
		}
		YeZlCNQXCUs();
		u8BlLk8omE9("OrphanSummary");
		u8BlLk8omE9("HasOrphans");
		lVblCbOHccv();
	}

	private void YeZlCNQXCUs()
	{
		u8BlLk8omE9("SelectionSummary");
		vunllHoudBn?.Invoke();
	}

	public bool IsNodeSelected(string key)
	{
		if (key != null)
		{
			return SelectedNodeKeys.Contains(key);
		}
		return false;
	}

	public bool jAClCcZDkwF(string string_11)
	{
		if (string_11 == null)
		{
			return false;
		}
		return SelectedMemberKeys.Contains(string_11);
	}

	public void vBGlCT3Qx4I(string string_11, bool bool_32)
	{
		if (string.IsNullOrEmpty(string_11))
		{
			return;
		}
		if (bool_32)
		{
			if (!SelectedNodeKeys.Remove(string_11))
			{
				SelectedNodeKeys.Add(string_11);
			}
		}
		else
		{
			bool num = SelectedNodeKeys.Count == 1 && SelectedNodeKeys[0] == string_11;
			SelectedNodeKeys.Clear();
			SelectedMemberKeys.Clear();
			if (!num)
			{
				SelectedNodeKeys.Add(string_11);
			}
		}
		YeZlCNQXCUs();
	}

	public void rwYlC3kYcXJ(string string_11, bool bool_32)
	{
		if (string.IsNullOrEmpty(string_11))
		{
			return;
		}
		if (bool_32)
		{
			if (!SelectedMemberKeys.Remove(string_11))
			{
				SelectedMemberKeys.Add(string_11);
			}
		}
		else
		{
			bool num = SelectedMemberKeys.Count == 1 && SelectedMemberKeys[0] == string_11;
			SelectedNodeKeys.Clear();
			SelectedMemberKeys.Clear();
			if (!num)
			{
				SelectedMemberKeys.Add(string_11);
			}
		}
		YeZlCNQXCUs();
	}

	public void KealCZdatOF(double double_33, double double_34, double double_35, double double_36, bool bool_32)
	{
		if (!bool_32)
		{
			SelectedNodeKeys.Clear();
			SelectedMemberKeys.Clear();
		}
		foreach (TrussNodeData node in Nodes)
		{
			if (!string.IsNullOrEmpty(node.Key) && !(node.X < double_33) && !(node.X > double_34) && !(node.Y < double_35) && !(node.Y > double_36) && !SelectedNodeKeys.Contains(node.Key))
			{
				SelectedNodeKeys.Add(node.Key);
			}
		}
		YeZlCNQXCUs();
	}

	public void Hu1lCPFhOBA(params TrussNodeRole[] roles)
	{
		SelectedNodeKeys.Clear();
		SelectedMemberKeys.Clear();
		foreach (TrussNodeData item in from n in Nodes
			where n.Key != null && Enumerable.Contains(roles, n.Role)
			orderby n.X
			select n)
		{
			SelectedNodeKeys.Add(item.Key);
		}
		YeZlCNQXCUs();
	}

	public void zywlCRWEg3v()
	{
		SelectedNodeKeys.Clear();
		SelectedMemberKeys.Clear();
		HashSet<string> ujFJD3IdPgC = new HashSet<string>(from s in Analysis.Supports
			where !s.IsOrphan && s.Type != TrussSupportType.None
			select s.NodeKey, StringComparer.Ordinal);
		foreach (TrussNodeData item in from n in Nodes.Where((TrussNodeData n) =>
			{
				if (n.Key == null)
				{
					return false;
				}
				return ujFJD3IdPgC.Contains(n.Key) || n.IsSupport;
			})
			orderby n.X
			select n)
		{
			if (!SelectedNodeKeys.Contains(item.Key))
			{
				SelectedNodeKeys.Add(item.Key);
			}
		}
		YeZlCNQXCUs();
	}

	public void zrclCJD9lD8()
	{
		SelectedNodeKeys.Clear();
		SelectedMemberKeys.Clear();
		foreach (TrussNodeData item in from n in Nodes
			where n.Key != null
			orderby n.X
			select n)
		{
			SelectedNodeKeys.Add(item.Key);
		}
		YeZlCNQXCUs();
	}

	public void aH8lCDsNtgB()
	{
		SelectedNodeKeys.Clear();
		SelectedMemberKeys.Clear();
		YeZlCNQXCUs();
	}

	private void lVblCbOHccv()
	{
		string d5yJDJQyYKj = usLllipah7G?.Name;
		ActiveNodalLoads.Clear();
		foreach (TrussNodalLoad item in from l in Analysis.NodalLoads
			where l.PatternName == d5yJDJQyYKj
			orderby l.NodeKey
			select l)
		{
			ActiveNodalLoads.Add(item);
		}
		ActiveMemberLoads.Clear();
		foreach (TrussMemberLoad item2 in from l in Analysis.MemberLoads
			where l.PatternName == d5yJDJQyYKj
			orderby l.MemberKey
			select l)
		{
			ActiveMemberLoads.Add(item2);
		}
		u8BlLk8omE9("OrphanSummary");
		u8BlLk8omE9("HasOrphans");
	}

	private void uLNlCv7E2yy()
	{
		if (usLllipah7G != null)
		{
			if (SelectedNodeKeys.Count == 0)
			{
				AnalysisStatus = "Chưa chọn nút nào.";
				return;
			}
			int num = 0;
			foreach (string JcyJDBT48yD in SelectedNodeKeys.ToList())
			{
				TrussNodeData trussNodeData = Nodes.FirstOrDefault((TrussNodeData x) => x.Key == JcyJDBT48yD);
				if (trussNodeData != null)
				{
					TrussNodalLoad trussNodalLoad = Analysis.wYAlZ4oACbp(trussNodeData, usLllipah7G.Name);
					if (trussNodalLoad != null)
					{
						trussNodalLoad.Fx = InputFx;
						trussNodalLoad.Fz = InputFz;
						trussNodalLoad.My = InputMy;
						num++;
					}
				}
			}
			lVblCbOHccv();
			vunllHoudBn?.Invoke();
			AnalysisStatus = $"Đã gán tải cho {num} nút trong '{usLllipah7G.Name}'.";
		}
		else
		{
			AnalysisStatus = "Chưa chọn trường hợp tải.";
		}
	}

	private void MiJlCBWk5vG()
	{
		if (usLllipah7G == null)
		{
			return;
		}
		HashSet<string> KwCJDw5IPrv = new HashSet<string>(SelectedNodeKeys, StringComparer.Ordinal);
		List<TrussNodalLoad> list = Analysis.NodalLoads.Where((TrussNodalLoad l) => l.PatternName == usLllipah7G.Name && KwCJDw5IPrv.Contains(l.NodeKey)).ToList();
		foreach (TrussNodalLoad item in list)
		{
			Analysis.NodalLoads.Remove(item);
		}
		lVblCbOHccv();
		vunllHoudBn?.Invoke();
		AnalysisStatus = $"Đã xoá tải tại {list.Count} nút.";
	}

	private void ha1lCGSlNDw(TrussNodalLoad trussNodalLoad_0)
	{
		if (trussNodalLoad_0 != null)
		{
			Analysis.NodalLoads.Remove(trussNodalLoad_0);
			lVblCbOHccv();
			vunllHoudBn?.Invoke();
		}
	}

	private void j3HlChYFU9S(TrussMemberLoad trussMemberLoad_0)
	{
		if (trussMemberLoad_0 != null)
		{
			Analysis.MemberLoads.Remove(trussMemberLoad_0);
			lVblCbOHccv();
			vunllHoudBn?.Invoke();
		}
	}

	private void ppNlCwsP5Ak()
	{
		if (usLllipah7G != null)
		{
			List<TrussNodeData> list = (from n in Nodes.Where((TrussNodeData n) =>
				{
					if (n.Key == null)
					{
						return false;
					}
					return n.Role == TrussNodeRole.TopChord || n.Role == TrussNodeRole.TopOverhang;
				})
				orderby n.X
				select n).ToList();
			if (list.Count >= 2)
			{
				double inputQRoofKNm = InputQRoofKNm2;
				double inputTrussSpacingM = InputTrussSpacingM;
				if (!(inputQRoofKNm > 0.0) || inputTrussSpacingM <= 0.0)
				{
					AnalysisStatus = "q và bước dàn phải > 0.";
					return;
				}
				int num = 0;
				for (int num2 = 0; num2 < list.Count; num2++)
				{
					double num3 = ((num2 != 0) ? ((list[num2].X - list[num2 - 1].X) / 2.0) : 0.0);
					double num4 = ((num2 != list.Count - 1) ? ((list[num2 + 1].X - list[num2].X) / 2.0) : 0.0);
					double num5 = (num3 + num4) / 1000.0;
					if (num5 > 1E-06)
					{
						TrussNodalLoad trussNodalLoad = Analysis.wYAlZ4oACbp(list[num2], usLllipah7G.Name);
						if (trussNodalLoad != null)
						{
							trussNodalLoad.Fz = (0.0 - inputQRoofKNm) * num5 * inputTrussSpacingM;
							trussNodalLoad.Fx = 0.0;
							trussNodalLoad.My = 0.0;
							num++;
						}
					}
				}
				lVblCbOHccv();
				vunllHoudBn?.Invoke();
				AnalysisStatus = $"Đã rải tải mái q={inputQRoofKNm:F2} kN/m², B={inputTrussSpacingM:F2} m lên {num} nút cánh trên.";
			}
			else
			{
				AnalysisStatus = "Không đủ nút cánh trên.";
			}
		}
		else
		{
			AnalysisStatus = "Chưa chọn trường hợp tải.";
		}
	}

	private void KrOlCQ4yOZf()
	{
		if (usLllipah7G != null)
		{
			if (SelectedMemberKeys.Count != 0)
			{
				Dictionary<int, TrussNodeData> dictionary = Nodes.ToDictionary((TrussNodeData x) => x.Id);
				int num = 0;
				foreach (TrussMemberData member in Members)
				{
					string text = TrussMemberKeyHelper.vlLlZOC6tlF(member, dictionary);
					if (text != null && SelectedMemberKeys.Contains(text) && dictionary.TryGetValue(member.StartNodeId, out var value) && dictionary.TryGetValue(member.EndNodeId, out var value2))
					{
						TrussMemberLoad trussMemberLoad = Analysis.dPblZoI1gBr(text, usLllipah7G.Name, (value.X + value2.X) / 2.0, (value.Y + value2.Y) / 2.0, member.Id);
						if (trussMemberLoad != null)
						{
							trussMemberLoad.W1 = Math.Abs(InputMemberUdl);
							trussMemberLoad.W2 = Math.Abs(InputMemberUdl);
							trussMemberLoad.Dir = TrussMemberLoadDir.Gravity;
							num++;
						}
					}
				}
				lVblCbOHccv();
				vunllHoudBn?.Invoke();
				AnalysisStatus = $"Đã gán tải phân bố {InputMemberUdl:F2} kN/m cho {num} thanh.";
			}
			else
			{
				AnalysisStatus = "Chưa chọn thanh nào (bấm vào thanh trên sơ đồ).";
			}
		}
		else
		{
			AnalysisStatus = "Chưa chọn trường hợp tải.";
		}
	}

	private void RywlC65we7g()
	{
		if (SelectedNodeKeys.Count != 0)
		{
			int num = 0;
			foreach (string PYOJD6weUgf in SelectedNodeKeys.ToList())
			{
				TrussNodeData trussNodeData = Nodes.FirstOrDefault((TrussNodeData x) => x.Key == PYOJD6weUgf);
				if (trussNodeData == null)
				{
					continue;
				}
				TrussSupport trussSupport = Analysis.V6PlZkkGtwa(trussNodeData);
				if (trussSupport != null)
				{
					trussSupport.Type = InputSupportType;
					if (InputSupportType == TrussSupportType.Custom)
					{
						trussSupport.CustomDof = (bool[])InputCustomDof.Clone();
					}
					num++;
				}
			}
			u8BlLk8omE9("Analysis");
			vunllHoudBn?.Invoke();
			AnalysisStatus = $"Đã gán '{InputSupportType}' cho {num} nút.";
		}
		else
		{
			AnalysisStatus = "Chưa chọn nút nào.";
		}
	}

	private void rpGlCrP6W0y()
	{
		HashSet<string> FwFJDXwWKtO = new HashSet<string>(SelectedNodeKeys, StringComparer.Ordinal);
		List<TrussSupport> list = Analysis.Supports.Where((TrussSupport s) => FwFJDXwWKtO.Contains(s.NodeKey)).ToList();
		foreach (TrussSupport item in list)
		{
			Analysis.Supports.Remove(item);
		}
		vunllHoudBn?.Invoke();
		AnalysisStatus = $"Đã xoá {list.Count} gối tựa.";
	}

	private void CBmlCX4gqcJ()
	{
		string x5FJDf2YHF0 = "TH_MOI";
		int num = 1;
		while (Analysis.Patterns.Any((TrussLoadPattern p) => p.Name == x5FJDf2YHF0))
		{
			x5FJDf2YHF0 = "TH_MOI" + ++num;
		}
		string UBjJDIHqWl1 = lPclC20jcua("Thêm trường hợp tải", "Tên trường hợp tải (sẽ thành Load Pattern trong ETABS):", x5FJDf2YHF0);
		if (!string.IsNullOrWhiteSpace(UBjJDIHqWl1))
		{
			UBjJDIHqWl1 = UBjJDIHqWl1.Trim();
			if (Analysis.Patterns.Any((TrussLoadPattern p) => string.Equals(p.Name, UBjJDIHqWl1, StringComparison.OrdinalIgnoreCase)))
			{
				AnalysisStatus = "Đã có trường hợp tải tên '" + UBjJDIHqWl1 + "'.";
				return;
			}
			TrussLoadPattern trussLoadPattern = new TrussLoadPattern
			{
				Name = UBjJDIHqWl1,
				Kind = TrussLoadPatternKind.Other,
				DisplayColorHex = "#26C6DA"
			};
			Analysis.Patterns.Add(trussLoadPattern);
			ActivePattern = trussLoadPattern;
			AnalysisStatus = "Đã thêm trường hợp tải '" + UBjJDIHqWl1 + "'.";
		}
	}

	private void rr2lC0L32sG()
	{
		if (usLllipah7G == null)
		{
			return;
		}
		string GJiJD5fWlaJ = lPclC20jcua("Đổi tên trường hợp tải", "Tên mới:", usLllipah7G.Name);
		if (string.IsNullOrWhiteSpace(GJiJD5fWlaJ))
		{
			return;
		}
		GJiJD5fWlaJ = GJiJD5fWlaJ.Trim();
		if (string.Equals(GJiJD5fWlaJ, usLllipah7G.Name, StringComparison.Ordinal))
		{
			return;
		}
		if (!Analysis.Patterns.Any((TrussLoadPattern p) => string.Equals(p.Name, GJiJD5fWlaJ, StringComparison.OrdinalIgnoreCase)))
		{
			string MdHJDuT933G = usLllipah7G.Name;
			foreach (TrussNodalLoad item in Analysis.NodalLoads.Where((TrussNodalLoad l) => l.PatternName == MdHJDuT933G))
			{
				item.PatternName = GJiJD5fWlaJ;
			}
			foreach (TrussMemberLoad item2 in Analysis.MemberLoads.Where((TrussMemberLoad l) => l.PatternName == MdHJDuT933G))
			{
				item2.PatternName = GJiJD5fWlaJ;
			}
			foreach (TrussLoadCombo combo in Analysis.Combos)
			{
				foreach (TrussLoadComboTerm item3 in combo.Terms.Where((TrussLoadComboTerm t) => t.PatternName == MdHJDuT933G))
				{
					item3.PatternName = GJiJD5fWlaJ;
				}
			}
			usLllipah7G.Name = GJiJD5fWlaJ;
			kuNlCfwiKtr();
			AnalysisStatus = $"Đã đổi '{MdHJDuT933G}' → '{GJiJD5fWlaJ}' (cập nhật cả tải và tổ hợp).";
		}
		else
		{
			AnalysisStatus = "Đã có trường hợp tải tên '" + GJiJD5fWlaJ + "'.";
		}
	}

	private static string lPclC20jcua(string string_11, string string_12, string string_13)
	{
		try
		{
			InputDialog inputDialog2 = new InputDialog(string_11, string_12, string_13);
			return (inputDialog2.ShowDialog() != true) ? null : inputDialog2.ResponseText;
		}
		catch
		{
			return null;
		}
	}

	private void kuNlCfwiKtr()
	{
		u8BlLk8omE9("ActivePattern");
		u8BlLk8omE9("ActivePatternKind");
		u8BlLk8omE9("ActivePatternSelfWeight");
		TrussLoadPattern trussLoadPattern = usLllipah7G;
		List<TrussLoadPattern> list = Analysis.Patterns.ToList();
		Analysis.Patterns.Clear();
		foreach (TrussLoadPattern item in list)
		{
			Analysis.Patterns.Add(item);
		}
		usLllipah7G = trussLoadPattern;
		u8BlLk8omE9("ActivePattern");
		lVblCbOHccv();
		vunllHoudBn?.Invoke();
	}

	private void CRUlCIahqjK()
	{
		if (usLllipah7G == null)
		{
			return;
		}
		if (!usLllipah7G.IsBuiltIn)
		{
			foreach (TrussNodalLoad item in Analysis.NodalLoads.Where((TrussNodalLoad trussNodalLoad_0) => trussNodalLoad_0.PatternName == usLllipah7G.Name).ToList())
			{
				Analysis.NodalLoads.Remove(item);
			}
			foreach (TrussMemberLoad item2 in Analysis.MemberLoads.Where((TrussMemberLoad trussMemberLoad_0) => trussMemberLoad_0.PatternName == usLllipah7G.Name).ToList())
			{
				Analysis.MemberLoads.Remove(item2);
			}
			Analysis.Patterns.Remove(usLllipah7G);
			ActivePattern = Analysis.Patterns.FirstOrDefault();
		}
		else
		{
			AnalysisStatus = "Không xoá được trường hợp tải mặc định.";
		}
	}

	private void XNplCymMoN0()
	{
		int value = Analysis.S8VlZAjgc5r();
		lVblCbOHccv();
		vunllHoudBn?.Invoke();
		AnalysisStatus = $"Đã xoá {value} bản ghi mất nút gán.";
	}

	private void jLvlCSGqPIf()
	{
		string RZgJDaN2X0G;
		for (RZgJDaN2X0G = "TH" + (Analysis.Combos.Count + 1); Analysis.Combos.Any((TrussLoadCombo c) => c.Name == RZgJDaN2X0G); RZgJDaN2X0G += "b")
		{
		}
		string O5mJDK6csq9 = lPclC20jcua("Thêm tổ hợp", "Tên tổ hợp:", RZgJDaN2X0G);
		if (!string.IsNullOrWhiteSpace(O5mJDK6csq9))
		{
			O5mJDK6csq9 = O5mJDK6csq9.Trim();
			if (Analysis.Combos.Any((TrussLoadCombo c) => string.Equals(c.Name, O5mJDK6csq9, StringComparison.OrdinalIgnoreCase)))
			{
				AnalysisStatus = "Đã có tổ hợp tên '" + O5mJDK6csq9 + "'.";
				return;
			}
			TrussLoadCombo trussLoadCombo = new TrussLoadCombo
			{
				Name = O5mJDK6csq9,
				EtabsType = 0
			};
			Analysis.Combos.Add(trussLoadCombo);
			SelectedCombo = trussLoadCombo;
			AnalysisStatus = "Đã thêm tổ hợp '" + O5mJDK6csq9 + "'. Bấm '+ Thành phần' để thêm hệ số.";
		}
	}

	private void mPDlCWSbbbb()
	{
		if (QDXllOB4SOd == null)
		{
			return;
		}
		string OQHJDkXsMg5 = QDXllOB4SOd.Name;
		foreach (TrussLoadCombo item in Analysis.Combos.Where((TrussLoadCombo c) => c != QDXllOB4SOd))
		{
			foreach (TrussLoadComboTerm item2 in item.Terms.Where((TrussLoadComboTerm t) => t.PatternName == OQHJDkXsMg5).ToList())
			{
				item.Terms.Remove(item2);
			}
		}
		Analysis.Combos.Remove(QDXllOB4SOd);
		SelectedCombo = Analysis.Combos.FirstOrDefault();
		AnalysisStatus = "Đã xoá tổ hợp '" + OQHJDkXsMg5 + "'.";
	}

	private void mMmlC8PWQgy()
	{
		if (QDXllOB4SOd == null)
		{
			return;
		}
		string text = lPclC20jcua("Đổi tên tổ hợp", "Tên mới:", QDXllOB4SOd.Name);
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		text = text.Trim();
		string s1IJDd0E7vs = QDXllOB4SOd.Name;
		foreach (TrussLoadCombo combo in Analysis.Combos)
		{
			foreach (TrussLoadComboTerm item in combo.Terms.Where((TrussLoadComboTerm t) => t.PatternName == s1IJDd0E7vs))
			{
				item.PatternName = text;
			}
		}
		QDXllOB4SOd.Name = text;
		TrussLoadCombo qDXllOB4SOd = QDXllOB4SOd;
		List<TrussLoadCombo> list = Analysis.Combos.ToList();
		Analysis.Combos.Clear();
		foreach (TrussLoadCombo item2 in list)
		{
			Analysis.Combos.Add(item2);
		}
		SelectedCombo = qDXllOB4SOd;
		AnalysisStatus = $"Đã đổi tên tổ hợp '{s1IJDd0E7vs}' → '{text}'.";
	}

	private void WbrlC5kwT2R()
	{
		if (QDXllOB4SOd == null)
		{
			AnalysisStatus = "Chưa chọn tổ hợp.";
			return;
		}
		TrussLoadPattern trussLoadPattern = usLllipah7G;
		object obj;
		if (trussLoadPattern == null)
		{
			obj = null;
		}
		else
		{
			obj = trussLoadPattern.Name;
			if (obj != null)
			{
				goto IL_0071;
			}
		}
		obj = Analysis.Patterns.FirstOrDefault()?.Name;
		goto IL_0071;
		IL_0071:
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			QDXllOB4SOd.Terms.Add(new TrussLoadComboTerm
			{
				PatternName = text,
				Factor = 1.0
			});
			u8BlLk8omE9("SelectedComboTerms");
		}
	}

	private void PHElCutUipF(TrussLoadComboTerm trussLoadComboTerm_0)
	{
		if (QDXllOB4SOd != null && trussLoadComboTerm_0 != null)
		{
			QDXllOB4SOd.Terms.Remove(trussLoadComboTerm_0);
			u8BlLk8omE9("SelectedComboTerms");
		}
	}

	private void CxelC19X8fy()
	{
		List<TrussLoadPattern> list = Analysis.Patterns.ToList();
		List<TrussNodalLoad> list2 = Analysis.NodalLoads.ToList();
		List<TrussMemberLoad> list3 = Analysis.MemberLoads.ToList();
		Analysis.T9qlZab7cZa();
		Analysis.Patterns.Clear();
		foreach (TrussLoadPattern item in list)
		{
			Analysis.Patterns.Add(item);
		}
		Analysis.NodalLoads.Clear();
		foreach (TrussNodalLoad item2 in list2)
		{
			Analysis.NodalLoads.Add(item2);
		}
		Analysis.MemberLoads.Clear();
		foreach (TrussMemberLoad item3 in list3)
		{
			Analysis.MemberLoads.Add(item3);
		}
		usLllipah7G = Analysis.Patterns.FirstOrDefault();
		SelectedCombo = Analysis.Combos.FirstOrDefault();
		kuNlCfwiKtr();
		AnalysisStatus = "Đã nạp lại bộ tổ hợp mặc định TCVN 2737.";
	}

	private void dCTlC7qp3lk()
	{
		FpRllqe2EP8.SpacingM = ((InputTrussSpacingM <= 0.0) ? FpRllqe2EP8.SpacingM : InputTrussSpacingM);
		TrussWindLoadResult trussWindLoadResult2 = TrussWindLoadCalculator.p2Ylx5mFkYc(Nodes.ToList(), FpRllqe2EP8);
		WindPreview = trussWindLoadResult2.Summary ?? string.Empty;
	}

	private void xjelCO6tcNx()
	{
		if (usLllipah7G != null)
		{
			if (usLllipah7G.Kind == TrussLoadPatternKind.Wind)
			{
				FpRllqe2EP8.SpacingM = ((InputTrussSpacingM <= 0.0) ? FpRllqe2EP8.SpacingM : InputTrussSpacingM);
				TrussWindLoadResult trussWindLoadResult2 = TrussWindLoadCalculator.p2Ylx5mFkYc(Nodes.ToList(), FpRllqe2EP8);
				WindPreview = trussWindLoadResult2.Summary ?? string.Empty;
				if (trussWindLoadResult2.Nodes.Count != 0)
				{
					int num = 0;
					foreach (WindNodalLoad wfwJDzX1gK3 in trussWindLoadResult2.Nodes)
					{
						TrussNodeData trussNodeData = Nodes.FirstOrDefault((TrussNodeData x) => x.Key == wfwJDzX1gK3.NodeKey);
						if (trussNodeData != null)
						{
							TrussNodalLoad trussNodalLoad = Analysis.wYAlZ4oACbp(trussNodeData, usLllipah7G.Name);
							if (trussNodalLoad != null)
							{
								trussNodalLoad.Fx = wfwJDzX1gK3.Fx;
								trussNodalLoad.Fz = wfwJDzX1gK3.Fz;
								trussNodalLoad.My = 0.0;
								num++;
							}
						}
					}
					lVblCbOHccv();
					vunllHoudBn?.Invoke();
					AnalysisStatus = $"Đã gán tải gió lên {num} nút cánh trên trong '{usLllipah7G.Name}'.";
				}
				else
				{
					AnalysisStatus = "Không quy được tải gió.";
				}
			}
			else
			{
				AnalysisStatus = "'" + usLllipah7G.Name + "' không phải loại Wind — đổi loại ở trên rồi gán lại.";
			}
		}
		else
		{
			AnalysisStatus = "Chưa chọn trường hợp tải.";
		}
	}

	public TrussShopDrawingOptions rs9lCqx0xM0()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, Point> dictionary = new Dictionary<string, Point>(StringComparer.Ordinal);
		if (V5QllaT5Dok.ElevationBlockOffsets != null)
		{
			foreach (KeyValuePair<string, Point> elevationBlockOffset in V5QllaT5Dok.ElevationBlockOffsets)
			{
				dictionary[elevationBlockOffset.Key] = elevationBlockOffset.Value;
			}
		}
		List<TrussSheetLayout> list = new List<TrussSheetLayout>();
		if (V5QllaT5Dok.CustomSheets != null)
		{
			foreach (TrussSheetLayout customSheet in V5QllaT5Dok.CustomSheets)
			{
				if (customSheet != null)
				{
					list.Add(new TrussSheetLayout
					{
						Title = (customSheet.Title ?? string.Empty),
						ViewKeys = ((customSheet.ViewKeys != null) ? new List<string>(customSheet.ViewKeys) : new List<string>())
					});
				}
			}
		}
		return new TrussShopDrawingOptions
		{
			ElevationScale = V5QllaT5Dok.ElevationScale,
			GussetDetailScale = V5QllaT5Dok.GussetDetailScale,
			Iso3DScale = V5QllaT5Dok.Iso3DScale,
			NodesPerSheet = V5QllaT5Dok.NodesPerSheet,
			LengthToleranceMm = V5QllaT5Dok.LengthToleranceMm,
			AngleToleranceDeg = V5QllaT5Dok.AngleToleranceDeg,
			GroupByEndAngle = V5QllaT5Dok.GroupByEndAngle,
			MergeCollinearChordRuns = V5QllaT5Dok.MergeCollinearChordRuns,
			MergeIdenticalJoints = V5QllaT5Dok.MergeIdenticalJoints,
			CreateSheet = V5QllaT5Dok.CreateSheet,
			SheetNumberPrefix = V5QllaT5Dok.SheetNumberPrefix,
			MemberLabelMode = V5QllaT5Dok.MemberLabelMode,
			NodeLabelMode = V5QllaT5Dok.NodeLabelMode,
			TextHeightMm = V5QllaT5Dok.TextHeightMm,
			ShowElevationIso3D = V5QllaT5Dok.ShowElevationIso3D,
			ElevationBlockOffsets = dictionary,
			CustomSheets = list
		};
	}

	public void jkYlCgEprOp()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		RunningEtabs.Clear();
		foreach (TrussEtabsProcessInfo item in EtabsConnector.b7Yj9vas9Kh())
		{
			RunningEtabs.Add(item);
		}
		SelectedEtabsInstance = RunningEtabs.FirstOrDefault();
		if (RunningEtabs.Count == 0)
		{
			EtabsExportStatus = "Không tìm thấy ETABS nào đang chạy.";
		}
	}

	public TrussAnalysisPayload p5llCKClLZq()
	{
		return new TrussAnalysisPayload
		{
			Nodes = Nodes.ToList(),
			Members = Members.ToList(),
			Analysis = Analysis,
			TrussName = EtabsGroupName,
			HasPickedPlacement = HasPickedPlacement,
			PlacementXFt = PlacementXFt,
			PlacementYFt = PlacementYFt,
			PlacementZFt = PlacementZFt,
			PlacementRotationRad = PlacementRotationRad
		};
	}

	public bool ugilCE711Dh(out string string_11)
	{
		string_11 = null;
		if (Nodes.Count == 0 || Members.Count == 0)
		{
			string_11 = "Chưa có hình học dàn.";
			return false;
		}
		HashSet<string> R7gJbntNL8W = new HashSet<string>(from n in Nodes
			where n.Key != null
			select n.Key, StringComparer.Ordinal);
		List<TrussSupport> list = Analysis.Supports.Where((TrussSupport s) => !s.IsOrphan && s.Type != TrussSupportType.None && R7gJbntNL8W.Contains(s.NodeKey)).ToList();
		if (list.Count < 2)
		{
			string_11 = "Cần ít nhất 2 gối tựa. Vào mục 'Điều kiện biên' để gán.";
			return false;
		}
		int num = Enumerable.Count(list, (TrussSupport s) => s.ToEtabsRestraint()[0]);
		int num2 = Enumerable.Count(list, (TrussSupport s) => s.ToEtabsRestraint()[2]);
		if (num < 1)
		{
			string_11 = "Không gối nào chặn UX — dàn sẽ trượt tự do theo phương khẩu độ.\nCần ít nhất 1 gối khớp cố định (Pinned) hoặc ngàm.";
			return false;
		}
		if (num2 >= 2)
		{
			if (Analysis.NodalLoads.Any((TrussNodalLoad l) => !l.IsOrphan && l.HasValue) || Analysis.MemberLoads.Any((TrussMemberLoad l) => !l.IsOrphan && l.HasValue) || Analysis.IncludeSelfWeight)
			{
				for (int num3 = 0; num3 < Nodes.Count; num3++)
				{
					for (int num4 = num3 + 1; num4 < Nodes.Count; num4++)
					{
						if (!(Math.Abs(Nodes[num3].X - Nodes[num4].X) >= 5.0) && Math.Abs(Nodes[num3].Y - Nodes[num4].Y) < 5.0)
						{
							string_11 = $"Nút {Nodes[num3].Key} và {Nodes[num4].Key} cách nhau < 5 mm — ETABS sẽ gộp làm một nút.\n" + "Giảm 'Kéo dài thanh' hoặc sửa hình học trước khi xuất.";
							return false;
						}
					}
				}
				return true;
			}
			string_11 = "Chưa có tải trọng nào và trọng lượng bản thân đang tắt.";
			return false;
		}
		string_11 = "Cần ít nhất 2 gối chặn UZ để đỡ dàn theo phương đứng.";
		return false;
	}

	public void zWflC44JKyR()
	{
		RunningRobots.Clear();
		foreach (RobotProcessInfo item in RobotTrussExporter.j4mlcnmbD2K())
		{
			RunningRobots.Add(item);
		}
		SelectedRobotInstance = RunningRobots.FirstOrDefault();
		if (RunningRobots.Count == 0)
		{
			RobotExportStatus = "Không tìm thấy Robot Structural nào đang chạy.";
		}
	}

	public TrussAnalysisPayload gytlCo2O5fQ()
	{
		return new TrussAnalysisPayload
		{
			Nodes = Nodes.ToList(),
			Members = Members.ToList(),
			Analysis = Analysis,
			TrussName = RobotGroupName,
			HasPickedPlacement = HasPickedPlacement,
			PlacementXFt = PlacementXFt,
			PlacementYFt = PlacementYFt,
			PlacementZFt = PlacementZFt,
			PlacementRotationRad = PlacementRotationRad
		};
	}

	[CompilerGenerated]
	private bool FbFlCkvwFaq(TrussNodeData trussNodeData_1)
	{
		return trussNodeData_1.Id == MGBliW6ddua.Id;
	}

	[CompilerGenerated]
	private void leOlCFSSdBn(object object_1)
	{
		pTPlLKXnWEV();
	}

	[CompilerGenerated]
	private void WgKlCYWn7Aw(object object_1)
	{
		hlZlLo5b0MS();
	}

	[CompilerGenerated]
	private void HD4lCdtAtUB(object object_1)
	{
		FaRlLWJos1p();
	}

	[CompilerGenerated]
	private bool pm7lCp8Len7(object object_1)
	{
		if (!(object_1 is SteelProfile steelProfile))
		{
			return false;
		}
		if (re0leLk8MLw == "Tất Cả")
		{
			return true;
		}
		return J83lL25JqZQ(steelProfile.Category) == re0leLk8MLw;
	}

	[CompilerGenerated]
	private SteelProfile OsmlCtDNjob(string string_11, params string[] fallbackKeys)
	{
		if (!string.IsNullOrEmpty(string_11))
		{
			SteelProfile steelProfile = AvailableProfiles.FirstOrDefault((SteelProfile p) => string.Equals(p.Name, string_11, StringComparison.OrdinalIgnoreCase));
			if (steelProfile != null)
			{
				return steelProfile;
			}
		}
		int num = 0;
		SteelProfile steelProfile2;
		while (true)
		{
			if (num < fallbackKeys.Length)
			{
				string yLQJJ8go51w = fallbackKeys[num];
				steelProfile2 = AvailableProfiles.FirstOrDefault((SteelProfile p) => p.Name.IndexOf(yLQJJ8go51w, StringComparison.OrdinalIgnoreCase) >= 0);
				if (steelProfile2 != null)
				{
					break;
				}
				num++;
				continue;
			}
			return AvailableProfiles.FirstOrDefault();
		}
		return steelProfile2;
	}

	[CompilerGenerated]
	private bool DjXlCzpK18T(TrussNodeData trussNodeData_1)
	{
		return trussNodeData_1.Id == MGBliW6ddua.Id;
	}

	[CompilerGenerated]
	private void RfHliVMKXwV(object object_1)
	{
		uLNlCv7E2yy();
	}

	[CompilerGenerated]
	private void v2slinyDcDC(object object_1)
	{
		MiJlCBWk5vG();
	}

	[CompilerGenerated]
	private void wKclisUbwbW(object object_1)
	{
		ppNlCwsP5Ak();
	}

	[CompilerGenerated]
	private void tXFliH7OxHN(object object_1)
	{
		KrOlCQ4yOZf();
	}

	[CompilerGenerated]
	private void jPrliUtmPGF(object object_1)
	{
		RywlC65we7g();
	}

	[CompilerGenerated]
	private void v0OliLwxhFQ(object object_1)
	{
		rpGlCrP6W0y();
	}

	[CompilerGenerated]
	private void Ir3liCqNq65(object object_1)
	{
		Hu1lCPFhOBA(TrussNodeRole.TopChord, TrussNodeRole.TopOverhang);
	}

	[CompilerGenerated]
	private void C3PliidppJD(object object_1)
	{
		Hu1lCPFhOBA(TrussNodeRole.BottomChord, TrussNodeRole.BottomOverhang);
	}

	[CompilerGenerated]
	private void nMElie4Q4Ch(object object_1)
	{
		zywlCRWEg3v();
	}

	[CompilerGenerated]
	private void FZPlilmGCLA(object object_1)
	{
		zrclCJD9lD8();
	}

	[CompilerGenerated]
	private void xualiMHUQ94(object object_1)
	{
		aH8lCDsNtgB();
	}

	[CompilerGenerated]
	private void LwIli96SWZ6(object object_1)
	{
		CBmlCX4gqcJ();
	}

	[CompilerGenerated]
	private void kdZlixXZMsE(object object_1)
	{
		CRUlCIahqjK();
	}

	[CompilerGenerated]
	private void jUulimxv5UC(object object_1)
	{
		rr2lC0L32sG();
	}

	[CompilerGenerated]
	private void Jq4lijIH5TL(object object_1)
	{
		jLvlCSGqPIf();
	}

	[CompilerGenerated]
	private void iTAliNw64n3(object object_1)
	{
		mPDlCWSbbbb();
	}

	[CompilerGenerated]
	private void OeClicN4XZf(object object_1)
	{
		mMmlC8PWQgy();
	}

	[CompilerGenerated]
	private void PBsliTa0sef(object object_1)
	{
		WbrlC5kwT2R();
	}

	[CompilerGenerated]
	private void Pdeli3DfhGK(object object_1)
	{
		PHElCutUipF(object_1 as TrussLoadComboTerm);
	}

	[CompilerGenerated]
	private void Sk6liZmEi5F(object object_1)
	{
		CxelC19X8fy();
	}

	[CompilerGenerated]
	private void UmUliP0eoGx(object object_1)
	{
		dCTlC7qp3lk();
	}

	[CompilerGenerated]
	private void LRSliRMBBOu(object object_1)
	{
		xjelCO6tcNx();
	}

	[CompilerGenerated]
	private void YXxliJ92xfj(object object_1)
	{
		XNplCymMoN0();
	}

	[CompilerGenerated]
	private void I08liDil7X4(object object_1)
	{
		DOslCmu1oYv(bool_32: true);
	}

	[CompilerGenerated]
	private void GPXlibUHAFp(object object_1)
	{
		jkYlCgEprOp();
	}

	[CompilerGenerated]
	private void W5KlivqlLMW(object object_1)
	{
		zWflC44JKyR();
	}

	[CompilerGenerated]
	private void mRPliBE4IkC(object object_1)
	{
		ha1lCGSlNDw(object_1 as TrussNodalLoad);
	}

	[CompilerGenerated]
	private void zYVliGNcpP2(object object_1)
	{
		j3HlChYFU9S(object_1 as TrussMemberLoad);
	}

	[CompilerGenerated]
	private bool EZblih4Ymiu(TrussNodalLoad trussNodalLoad_0)
	{
		return trussNodalLoad_0.PatternName == usLllipah7G.Name;
	}

	[CompilerGenerated]
	private bool Wfbliwljack(TrussMemberLoad trussMemberLoad_0)
	{
		return trussMemberLoad_0.PatternName == usLllipah7G.Name;
	}

	[CompilerGenerated]
	private bool iOUliQEDHj0(TrussLoadCombo trussLoadCombo_1)
	{
		return trussLoadCombo_1 != QDXllOB4SOd;
	}

	internal static bool yZmk4oQvnGHeNlEIVWJT()
	{
		return EM2LRCQvVaHACvhFmwpZ == null;
	}
}
