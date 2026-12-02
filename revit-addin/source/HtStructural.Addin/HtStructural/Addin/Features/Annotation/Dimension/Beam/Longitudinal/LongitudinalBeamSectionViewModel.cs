using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Controls;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.Longitudinal;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class LongitudinalBeamSectionViewModel : ObservableObject
{
	[CompilerGenerated]
	private UIDocument XxCUSpFT9Bp;

	private BeamSectionViewCreator kQNUStwR9H6;

	public readonly LongitudinalBeamSectionHandler w2SUSz53Cdf;

	public readonly ExternalEvent mBlUWV2EdaE;

	[CompilerGenerated]
	private List<ElementId> BL8UWn2e5yW;

	[CompilerGenerated]
	private List<CachedBeamInfo> Y0jUWsEGGsH;

	[CompilerGenerated]
	private Action OXMUWHsxTyf;

	[CompilerGenerated]
	private Action InZUWU2f04N;

	[CompilerGenerated]
	private Action iNBUWLmoRHQ;

	private readonly Dictionary<string, ElementId> G5GUWCbIJE4 = new Dictionary<string, ElementId>(StringComparer.OrdinalIgnoreCase);

	private readonly List<BeamGroupItem> yXsUWiEuQpn = new List<BeamGroupItem>();

	private bool oM1UWeZAPaK = true;

	[CompilerGenerated]
	private int F9pUWlu4ILr;

	[CompilerGenerated]
	private int Q7KUWMipHrn;

	[CompilerGenerated]
	private readonly ICommand G32UW9qkGGH;

	[CompilerGenerated]
	private readonly ICommand plKUWxygTSD;

	[CompilerGenerated]
	private readonly ICommand B6aUWmIwB5A;

	[CompilerGenerated]
	private readonly ICommand U2mUWjuBAgs;

	[CompilerGenerated]
	private readonly ICommand ybTUWNxDUNF;

	[CompilerGenerated]
	private ICommand IGUUWcbDo8X;

	[CompilerGenerated]
	private ICommand rA3UWT8X8j2;

	[CompilerGenerated]
	private ICommand K6wUW3TIsYi;

	[CompilerGenerated]
	private ICommand b7BUWZO6kor;

	[CompilerGenerated]
	private ICommand NObUWPVGe9x;

	[CompilerGenerated]
	private ICommand hTpUWRuK5lc;

	[CompilerGenerated]
	private ICommand YNDUWJ1e9tS;

	private bool A0sUWDyAtAE = true;

	private string kONUWbRhIu2 = "Đang khởi tạo...";

	private StatusLevel dFUUWvrNrU3;

	private string LWrUWBHqiBC = "Chuỗi: 0 | MCD: 0 | MCN: 0";

	private bool PkNUWG3GJNr = true;

	private bool bV1UWheAHNH;

	private int lobUWw8d9Q6 = 50;

	private int odZUWQpuEpN = 25;

	[CompilerGenerated]
	private ObservableCollection<ViewFamilyType> fKrUW6YPCVm;

	private ViewFamilyType oHZUWrfBOXh;

	private ViewFamilyType rBDUWX843cX;

	private double IXrUW08C6Fe = 200.0;

	private double KC0UW2WEtFw = 200.0;

	private double YmoUWfJPdse = 200.0;

	private double LaoUWI993kD = 300.0;

	private double WVsUWy6bgAd = 200.0;

	private double yUqUWSBlawj = 200.0;

	private double g8ZUWWxAGsa = 200.0;

	private double KFNUW8dxy2V = 300.0;

	private string saUUW5RTa0W = "CHI TIẾT DẦM {Mark}";

	private string ylyUWuiRysS = "MCN DẦM {Mark}";

	private bool DgqUW17MDX4 = true;

	private bool SmyUW7ZkobP = true;

	private bool B1OUWOVnwl0;

	private int UZ1UWqy0xpO = 500;

	[CompilerGenerated]
	private ObservableCollection<string> ejnUWgFGcFp;

	private string R1wUWa0jSZl;

	private bool KBQUWKJUUKA;

	private double eCuUWEuvLn4 = 150.0;

	private bool fIpUW48antI = true;

	private bool sotUWovV4g5;

	private double SfNUWkouY9G = 2000.0;

	private bool qJKUWAsvmUY;

	[CompilerGenerated]
	private ObservableCollection<string> sn4UWF4c4CR;

	private string VAIUWYqqwOj = "Tất cả";

	[CompilerGenerated]
	private ObservableCollection<string> xGQUWdN8IlB;

	private string mKbUWpbtthE = "Tất cả";

	private string D5uUWtKmu8c = string.Empty;

	private bool a2bUWzaN3m4;

	private bool WkoU8VDgpMp;

	private bool Bi1U8n0MlO4;

	private bool dGOU8sAMJ7n;

	[CompilerGenerated]
	private ObservableCollection<ViewFamilyType> TJVU8HnGEJY;

	private ViewFamilyType pcnU8UdteMG;

	private ViewFamilyType YjsU8LPtlb1;

	[CompilerGenerated]
	private ObservableCollection<string> PD0U8C6ACWS = new ObservableCollection<string>();

	private bool xLLU8ibyMqO;

	private string KQVU8exNL8N;

	private string D51U8lVYL1P = "Default";

	[CompilerGenerated]
	private ObservableCollection<BeamGroupItem> rMGU8Mb3SGt;

	[CompilerGenerated]
	private List<BeamGroupItem> nXXU899iI7p = new List<BeamGroupItem>();

	private static object WJMyWRwhUyLos7ueJsu0;

	public UIDocument UIDoc
	{
		[CompilerGenerated]
		get
		{
			return XxCUSpFT9Bp;
		}
		[CompilerGenerated]
		private set
		{
			XxCUSpFT9Bp = value;
		}
	}

	public List<ElementId> SelectedBeamIds
	{
		[CompilerGenerated]
		get
		{
			return BL8UWn2e5yW;
		}
		[CompilerGenerated]
		private set
		{
			BL8UWn2e5yW = value;
		}
	}

	public List<CachedBeamInfo> CachedBeams
	{
		[CompilerGenerated]
		get
		{
			return Y0jUWsEGGsH;
		}
		[CompilerGenerated]
		set
		{
			Y0jUWsEGGsH = value;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return OXMUWHsxTyf;
		}
		[CompilerGenerated]
		set
		{
			OXMUWHsxTyf = value;
		}
	}

	public Action HideWindowAction
	{
		[CompilerGenerated]
		get
		{
			return InZUWU2f04N;
		}
		[CompilerGenerated]
		set
		{
			InZUWU2f04N = value;
		}
	}

	public Action ShowWindowAction
	{
		[CompilerGenerated]
		get
		{
			return iNBUWLmoRHQ;
		}
		[CompilerGenerated]
		set
		{
			iNBUWLmoRHQ = value;
		}
	}

	public int LastCreatedMcdCount
	{
		[CompilerGenerated]
		get
		{
			return F9pUWlu4ILr;
		}
		[CompilerGenerated]
		set
		{
			F9pUWlu4ILr = value;
		}
	}

	public int LastCreatedMcnCount
	{
		[CompilerGenerated]
		get
		{
			return Q7KUWMipHrn;
		}
		[CompilerGenerated]
		set
		{
			Q7KUWMipHrn = value;
		}
	}

	public ICommand CreateCommand
	{
		[CompilerGenerated]
		get
		{
			return G32UW9qkGGH;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return plKUWxygTSD;
		}
	}

	public ICommand PickBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return B6aUWmIwB5A;
		}
	}

	public ICommand ScanActiveViewCommand
	{
		[CompilerGenerated]
		get
		{
			return U2mUWjuBAgs;
		}
	}

	public ICommand ScanModelCommand
	{
		[CompilerGenerated]
		get
		{
			return ybTUWNxDUNF;
		}
	}

	public ICommand SaveSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return IGUUWcbDo8X;
		}
		[CompilerGenerated]
		private set
		{
			IGUUWcbDo8X = value;
		}
	}

	public ICommand AddConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return rA3UWT8X8j2;
		}
		[CompilerGenerated]
		private set
		{
			rA3UWT8X8j2 = value;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return K6wUW3TIsYi;
		}
		[CompilerGenerated]
		private set
		{
			K6wUW3TIsYi = value;
		}
	}

	public ICommand ImportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return b7BUWZO6kor;
		}
		[CompilerGenerated]
		private set
		{
			b7BUWZO6kor = value;
		}
	}

	public ICommand ExportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return NObUWPVGe9x;
		}
		[CompilerGenerated]
		private set
		{
			NObUWPVGe9x = value;
		}
	}

	public ICommand MoveUpCommand
	{
		[CompilerGenerated]
		get
		{
			return hTpUWRuK5lc;
		}
		[CompilerGenerated]
		private set
		{
			hTpUWRuK5lc = value;
		}
	}

	public ICommand MoveDownCommand
	{
		[CompilerGenerated]
		get
		{
			return YNDUWJ1e9tS;
		}
		[CompilerGenerated]
		private set
		{
			YNDUWJ1e9tS = value;
		}
	}

	public bool IsTabGeneral
	{
		get
		{
			return A0sUWDyAtAE;
		}
		set
		{
			if (A0sUWDyAtAE != value)
			{
				A0sUWDyAtAE = value;
				OnPropertyChanged("IsTabGeneral");
				OnPropertyChanged("IsTabCropSheet");
			}
		}
	}

	public bool IsTabCropSheet
	{
		get
		{
			return !A0sUWDyAtAE;
		}
		set
		{
			IsTabGeneral = !value;
		}
	}

	public string StatusMessage
	{
		get
		{
			return kONUWbRhIu2;
		}
		set
		{
			kONUWbRhIu2 = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public StatusLevel CurrentStatusType
	{
		get
		{
			return dFUUWvrNrU3;
		}
		set
		{
			dFUUWvrNrU3 = value;
			OnPropertyChanged("CurrentStatusType");
		}
	}

	public string SummaryStatsText
	{
		get
		{
			return LWrUWBHqiBC;
		}
		private set
		{
			LWrUWBHqiBC = value;
			OnPropertyChanged("SummaryStatsText");
		}
	}

	public bool AutoHighlightRevit
	{
		get
		{
			return PkNUWG3GJNr;
		}
		set
		{
			PkNUWG3GJNr = value;
			OnPropertyChanged("AutoHighlightRevit");
		}
	}

	public bool CloseAfterCreate
	{
		get
		{
			return bV1UWheAHNH;
		}
		set
		{
			bV1UWheAHNH = value;
			OnPropertyChanged("CloseAfterCreate");
		}
	}

	public int ScaleMCD
	{
		get
		{
			return lobUWw8d9Q6;
		}
		set
		{
			lobUWw8d9Q6 = value;
			OnPropertyChanged("ScaleMCD");
		}
	}

	public int ScaleMCN
	{
		get
		{
			return odZUWQpuEpN;
		}
		set
		{
			odZUWQpuEpN = value;
			OnPropertyChanged("ScaleMCN");
		}
	}

	public ObservableCollection<ViewFamilyType> ViewTypes
	{
		[CompilerGenerated]
		get
		{
			return fKrUW6YPCVm;
		}
		[CompilerGenerated]
		set
		{
			fKrUW6YPCVm = value;
		}
	}

	public ViewFamilyType SelectedViewTypeX
	{
		get
		{
			return oHZUWrfBOXh;
		}
		set
		{
			oHZUWrfBOXh = value;
			OnPropertyChanged("SelectedViewTypeX");
		}
	}

	public ViewFamilyType SelectedViewTypeY
	{
		get
		{
			return rBDUWX843cX;
		}
		set
		{
			rBDUWX843cX = value;
			OnPropertyChanged("SelectedViewTypeY");
		}
	}

	public double McdOffsetTop
	{
		get
		{
			return IXrUW08C6Fe;
		}
		set
		{
			IXrUW08C6Fe = value;
			OnPropertyChanged("McdOffsetTop");
		}
	}

	public double McdOffsetBottom
	{
		get
		{
			return KC0UW2WEtFw;
		}
		set
		{
			KC0UW2WEtFw = value;
			OnPropertyChanged("McdOffsetBottom");
		}
	}

	public double McdOffsetSide
	{
		get
		{
			return YmoUWfJPdse;
		}
		set
		{
			YmoUWfJPdse = value;
			OnPropertyChanged("McdOffsetSide");
		}
	}

	public double McdFarClipOffset
	{
		get
		{
			return LaoUWI993kD;
		}
		set
		{
			LaoUWI993kD = value;
			OnPropertyChanged("McdFarClipOffset");
		}
	}

	public double McnOffsetTop
	{
		get
		{
			return WVsUWy6bgAd;
		}
		set
		{
			WVsUWy6bgAd = value;
			OnPropertyChanged("McnOffsetTop");
		}
	}

	public double McnOffsetBottom
	{
		get
		{
			return yUqUWSBlawj;
		}
		set
		{
			yUqUWSBlawj = value;
			OnPropertyChanged("McnOffsetBottom");
		}
	}

	public double McnOffsetSide
	{
		get
		{
			return g8ZUWWxAGsa;
		}
		set
		{
			g8ZUWWxAGsa = value;
			OnPropertyChanged("McnOffsetSide");
		}
	}

	public double McnFarClipOffset
	{
		get
		{
			return KFNUW8dxy2V;
		}
		set
		{
			KFNUW8dxy2V = value;
			OnPropertyChanged("McnFarClipOffset");
		}
	}

	public string NamingRule
	{
		get
		{
			return saUUW5RTa0W;
		}
		set
		{
			saUUW5RTa0W = value;
			OnPropertyChanged("NamingRule");
		}
	}

	public string McnNamingRule
	{
		get
		{
			return ylyUWuiRysS;
		}
		set
		{
			ylyUWuiRysS = value;
			OnPropertyChanged("McnNamingRule");
		}
	}

	public bool DeduplicateMcnBySection
	{
		get
		{
			return DgqUW17MDX4;
		}
		set
		{
			DgqUW17MDX4 = value;
			OnPropertyChanged("DeduplicateMcnBySection");
		}
	}

	public bool GroupCoaxial
	{
		get
		{
			return SmyUW7ZkobP;
		}
		set
		{
			SmyUW7ZkobP = value;
			OnPropertyChanged("GroupCoaxial");
			IkkUSAtXqyg();
		}
	}

	public bool IgnoreHeightDifference
	{
		get
		{
			return B1OUWOVnwl0;
		}
		set
		{
			B1OUWOVnwl0 = value;
			OnPropertyChanged("IgnoreHeightDifference");
			OnPropertyChanged("IsStrictHeightDifference");
			IkkUSAtXqyg();
		}
	}

	public bool IsStrictHeightDifference
	{
		get
		{
			return !B1OUWOVnwl0;
		}
		set
		{
			IgnoreHeightDifference = !value;
		}
	}

	public int MaxHeightDifference
	{
		get
		{
			return UZ1UWqy0xpO;
		}
		set
		{
			UZ1UWqy0xpO = value;
			OnPropertyChanged("MaxHeightDifference");
			IkkUSAtXqyg();
		}
	}

	public ObservableCollection<string> SheetNames
	{
		[CompilerGenerated]
		get
		{
			return ejnUWgFGcFp;
		}
		[CompilerGenerated]
		set
		{
			ejnUWgFGcFp = value;
		}
	}

	public string SelectedSheetName
	{
		get
		{
			return R1wUWa0jSZl;
		}
		set
		{
			R1wUWa0jSZl = value;
			OnPropertyChanged("SelectedSheetName");
		}
	}

	public bool PlaceOnSheet
	{
		get
		{
			return KBQUWKJUUKA;
		}
		set
		{
			KBQUWKJUUKA = value;
			OnPropertyChanged("PlaceOnSheet");
		}
	}

	public double ViewSpacing
	{
		get
		{
			return eCuUWEuvLn4;
		}
		set
		{
			eCuUWEuvLn4 = value;
			OnPropertyChanged("ViewSpacing");
		}
	}

	public bool IsCreateLongitudinal
	{
		get
		{
			return fIpUW48antI;
		}
		set
		{
			fIpUW48antI = value;
			OnPropertyChanged("IsCreateLongitudinal");
		}
	}

	public bool IsCreateCrossSection
	{
		get
		{
			return sotUWovV4g5;
		}
		set
		{
			sotUWovV4g5 = value;
			OnPropertyChanged("IsCreateCrossSection");
		}
	}

	public double MaxSpanLength
	{
		get
		{
			return SfNUWkouY9G;
		}
		set
		{
			SfNUWkouY9G = value;
			OnPropertyChanged("MaxSpanLength");
		}
	}

	public bool UniqueMarkOnly
	{
		get
		{
			return qJKUWAsvmUY;
		}
		set
		{
			qJKUWAsvmUY = value;
			OnPropertyChanged("UniqueMarkOnly");
			miXUSFjAck5();
		}
	}

	public ObservableCollection<string> DirectionFilters
	{
		[CompilerGenerated]
		get
		{
			return sn4UWF4c4CR;
		}
		[CompilerGenerated]
		set
		{
			sn4UWF4c4CR = value;
		}
	}

	public string SelectedDirectionFilter
	{
		get
		{
			return VAIUWYqqwOj;
		}
		set
		{
			if (VAIUWYqqwOj != value)
			{
				VAIUWYqqwOj = value;
				OnPropertyChanged("SelectedDirectionFilter");
				i5oUSWxn29Z();
				miXUSFjAck5();
			}
		}
	}

	public bool IsFilterDirAll
	{
		get
		{
			return SelectedDirectionFilter == "Tất cả";
		}
		set
		{
			if (value)
			{
				SelectedDirectionFilter = "Tất cả";
			}
		}
	}

	public bool IsFilterDirX
	{
		get
		{
			return SelectedDirectionFilter == "Phương X";
		}
		set
		{
			if (value)
			{
				SelectedDirectionFilter = "Phương X";
			}
		}
	}

	public bool IsFilterDirY
	{
		get
		{
			return SelectedDirectionFilter == "Phương Y";
		}
		set
		{
			if (value)
			{
				SelectedDirectionFilter = "Phương Y";
			}
		}
	}

	public bool IsFilterDirOther
	{
		get
		{
			return SelectedDirectionFilter == "Khác";
		}
		set
		{
			if (value)
			{
				SelectedDirectionFilter = "Khác";
			}
		}
	}

	public ObservableCollection<string> LevelFilters
	{
		[CompilerGenerated]
		get
		{
			return xGQUWdN8IlB;
		}
		[CompilerGenerated]
		set
		{
			xGQUWdN8IlB = value;
		}
	}

	public string SelectedLevelFilter
	{
		get
		{
			return mKbUWpbtthE;
		}
		set
		{
			if (mKbUWpbtthE != value)
			{
				mKbUWpbtthE = value;
				OnPropertyChanged("SelectedLevelFilter");
				miXUSFjAck5();
			}
		}
	}

	public string SearchKeyword
	{
		get
		{
			return D5uUWtKmu8c;
		}
		set
		{
			if (D5uUWtKmu8c != value)
			{
				D5uUWtKmu8c = value ?? string.Empty;
				OnPropertyChanged("SearchKeyword");
				miXUSFjAck5();
			}
		}
	}

	public bool ReverseMcdX
	{
		get
		{
			return a2bUWzaN3m4;
		}
		set
		{
			a2bUWzaN3m4 = value;
			OnPropertyChanged("ReverseMcdX");
		}
	}

	public bool ReverseMcdY
	{
		get
		{
			return WkoU8VDgpMp;
		}
		set
		{
			WkoU8VDgpMp = value;
			OnPropertyChanged("ReverseMcdY");
		}
	}

	public bool ReverseMcnX
	{
		get
		{
			return Bi1U8n0MlO4;
		}
		set
		{
			Bi1U8n0MlO4 = value;
			OnPropertyChanged("ReverseMcnX");
		}
	}

	public bool ReverseMcnY
	{
		get
		{
			return dGOU8sAMJ7n;
		}
		set
		{
			dGOU8sAMJ7n = value;
			OnPropertyChanged("ReverseMcnY");
		}
	}

	public ObservableCollection<ViewFamilyType> DetailTypes
	{
		[CompilerGenerated]
		get
		{
			return TJVU8HnGEJY;
		}
		[CompilerGenerated]
		set
		{
			TJVU8HnGEJY = value;
		}
	}

	public ViewFamilyType SelectedDetailTypeX
	{
		get
		{
			return pcnU8UdteMG;
		}
		set
		{
			pcnU8UdteMG = value;
			OnPropertyChanged("SelectedDetailTypeX");
		}
	}

	public ViewFamilyType SelectedDetailTypeY
	{
		get
		{
			return YjsU8LPtlb1;
		}
		set
		{
			YjsU8LPtlb1 = value;
			OnPropertyChanged("SelectedDetailTypeY");
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return PD0U8C6ACWS;
		}
		[CompilerGenerated]
		set
		{
			PD0U8C6ACWS = value;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return KQVU8exNL8N;
		}
		set
		{
			if (!(KQVU8exNL8N != value))
			{
				return;
			}
			KQVU8exNL8N = value;
			OnPropertyChanged("SelectedConfigItem");
			if (!string.IsNullOrEmpty(value))
			{
				SelectedConfigName = value;
				if (!xLLU8ibyMqO && File.Exists(j4oUS5MK4RR(value)))
				{
					OMtUShDGoKw();
					IkkUSAtXqyg();
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return D51U8lVYL1P;
		}
		set
		{
			bool flag = D51U8lVYL1P != value;
			if (flag)
			{
				D51U8lVYL1P = value;
				OnPropertyChanged("SelectedConfigName");
			}
			if (!SavedConfigs.Contains(value))
			{
				if (KQVU8exNL8N != null)
				{
					SelectedConfigItem = null;
				}
			}
			else if (KQVU8exNL8N != value)
			{
				SelectedConfigItem = value;
			}
			if (flag && !xLLU8ibyMqO && !string.IsNullOrEmpty(value) && File.Exists(j4oUS5MK4RR(value)) && !SavedConfigs.Contains(value))
			{
				OMtUShDGoKw();
				IkkUSAtXqyg();
			}
		}
	}

	public ObservableCollection<BeamGroupItem> BeamGroups
	{
		[CompilerGenerated]
		get
		{
			return rMGU8Mb3SGt;
		}
		[CompilerGenerated]
		set
		{
			rMGU8Mb3SGt = value;
		}
	}

	public List<BeamGroupItem> SelectedRows
	{
		[CompilerGenerated]
		get
		{
			return nXXU899iI7p;
		}
		[CompilerGenerated]
		set
		{
			nXXU899iI7p = value;
		}
	}

	public LongitudinalBeamSectionViewModel(UIDocument uidocument_1, List<FamilyInstance> list_4)
	{
		try
		{
			UIDoc = uidocument_1;
			SelectedBeamIds = ((list_4 == null) ? new List<ElementId>() : list_4.Select((FamilyInstance b) => b.Id).ToList());
			kQNUStwR9H6 = new BeamSectionViewCreator();
			w2SUSz53Cdf = new LongitudinalBeamSectionHandler(this, kQNUStwR9H6);
			mBlUWV2EdaE = ExternalEvent.Create(w2SUSz53Cdf);
			ViewTypes = new ObservableCollection<ViewFamilyType>();
			DetailTypes = new ObservableCollection<ViewFamilyType>();
			SheetNames = new ObservableCollection<string>();
			BeamGroups = new ObservableCollection<BeamGroupItem>();
			rGbUSS6HiPV();
			ztKUSyIChlE();
			DirectionFilters = new ObservableCollection<string> { "Tất cả", "Phương X", "Phương Y", "Khác" };
			LevelFilters = new ObservableCollection<string> { "Tất cả" };
			podUSuhZqXA();
			OMtUShDGoKw();
			Stopwatch stopwatch = Stopwatch.StartNew();
			UrMUSGjUTNy(list_4);
			oM1UWeZAPaK = false;
			IkkUSAtXqyg();
			stopwatch.Stop();
			SeoUSBTogNm(stopwatch.ElapsedMilliseconds);
			G32UW9qkGGH = new RelayCommand(Create);
			plKUWxygTSD = new RelayCommand(Close);
			B6aUWmIwB5A = new RelayCommand(JBYUSQWboaf);
			U2mUWjuBAgs = new RelayCommand(EHBUS6FUkJj);
			ybTUWNxDUNF = new RelayCommand(WfKUSrPMg6D);
			AddConfigCommand = new RelayCommand(OYxUSOoEIfv);
			DeleteConfigCommand = new RelayCommand(YRgUSqPQ6rP);
			ImportConfigCommand = new RelayCommand(HfuUSg9mv37);
			ExportConfigCommand = new RelayCommand(Xe7USaTMstc);
			MoveUpCommand = new RelayCommand(j3FUSKLZeg0);
			MoveDownCommand = new RelayCommand(ypmUSE3O8K3);
			SaveSettingsCommand = new RelayCommand(JIWUSwGfHlT);
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("VM Error", string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
			throw;
		}
	}

	private void SeoUSBTogNm(long long_0)
	{
		int num = Enumerable.Count(yXsUWiEuQpn, (BeamGroupItem r) => r.HasMissingMark);
		if (num > 0)
		{
			StatusMessage = $"Đã nạp {CachedBeams.Count} dầm ({yXsUWiEuQpn.Count} chuỗi) trong {long_0} ms — có {num} chuỗi chưa gán Mark.";
			CurrentStatusType = StatusLevel.Warning;
		}
		else
		{
			StatusMessage = $"Đã nạp {CachedBeams.Count} dầm ({yXsUWiEuQpn.Count} chuỗi) trong {long_0} ms. Chọn dòng trên bảng để tô sáng trong Revit.";
			CurrentStatusType = StatusLevel.Success;
		}
	}

	private void UrMUSGjUTNy(IEnumerable<FamilyInstance> ienumerable_0 = null)
	{
		Document document = UIDoc.Document;
		IEnumerable<FamilyInstance> enumerable = ienumerable_0;
		if (enumerable == null)
		{
			List<FamilyInstance> list = new List<FamilyInstance>(SelectedBeamIds.Count);
			foreach (ElementId selectedBeamId in SelectedBeamIds)
			{
				if (document.GetElement(selectedBeamId) is FamilyInstance { IsValidObject: not false } familyInstance)
				{
					list.Add(familyInstance);
				}
			}
			enumerable = list;
		}
		CachedBeams = BeamSectionHelper.AoJUSleJPbm(document, enumerable);
		SortedSet<string> sortedSet = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (CachedBeamInfo cachedBeam in CachedBeams)
		{
			if (!string.IsNullOrWhiteSpace(cachedBeam.LevelName))
			{
				sortedSet.Add(cachedBeam.LevelName);
			}
		}
		string selectedLevelFilter = SelectedLevelFilter;
		LevelFilters.Clear();
		LevelFilters.Add("Tất cả");
		foreach (string item in sortedSet)
		{
			LevelFilters.Add(item);
		}
		if (string.IsNullOrEmpty(selectedLevelFilter) || !LevelFilters.Contains(selectedLevelFilter))
		{
			mKbUWpbtthE = "Tất cả";
		}
		else
		{
			mKbUWpbtthE = selectedLevelFilter;
		}
		OnPropertyChanged("SelectedLevelFilter");
	}

	private void OMtUShDGoKw()
	{
		bool flag = oM1UWeZAPaK;
		oM1UWeZAPaK = true;
		try
		{
			LongitudinalBeamSectionSettings uKEPiPDlpKg = HtPUS7cj3G1(SelectedConfigName);
			ScaleMCD = uKEPiPDlpKg.ScaleMCD;
			ScaleMCN = uKEPiPDlpKg.ScaleMCN;
			McdOffsetTop = uKEPiPDlpKg.McdOffsetTop;
			McdOffsetBottom = uKEPiPDlpKg.McdOffsetBottom;
			McdOffsetSide = uKEPiPDlpKg.McdOffsetSide;
			McdFarClipOffset = uKEPiPDlpKg.McdFarClipOffset;
			McnOffsetTop = uKEPiPDlpKg.McnOffsetTop;
			McnOffsetBottom = uKEPiPDlpKg.McnOffsetBottom;
			McnOffsetSide = uKEPiPDlpKg.McnOffsetSide;
			McnFarClipOffset = uKEPiPDlpKg.McnFarClipOffset;
			if (uKEPiPDlpKg.OffsetTop != 0.0 && uKEPiPDlpKg.McdOffsetTop == 200.0 && uKEPiPDlpKg.McnOffsetTop == 200.0)
			{
				McdOffsetTop = uKEPiPDlpKg.OffsetTop;
				McnOffsetTop = uKEPiPDlpKg.OffsetTop;
				McdOffsetBottom = uKEPiPDlpKg.OffsetBottom;
				McnOffsetBottom = uKEPiPDlpKg.OffsetBottom;
				McdOffsetSide = uKEPiPDlpKg.OffsetSide;
				McnOffsetSide = uKEPiPDlpKg.OffsetSide;
				McdFarClipOffset = uKEPiPDlpKg.FarClipOffset;
				McnFarClipOffset = uKEPiPDlpKg.FarClipOffset;
			}
			NamingRule = (string.IsNullOrWhiteSpace(uKEPiPDlpKg.NamingRule) ? "CHI TIẾT DẦM {Mark}" : uKEPiPDlpKg.NamingRule);
			McnNamingRule = ((!string.IsNullOrWhiteSpace(uKEPiPDlpKg.McnNamingRule)) ? uKEPiPDlpKg.McnNamingRule : "MCN DẦM {Mark}");
			DeduplicateMcnBySection = uKEPiPDlpKg.DeduplicateMcnBySection;
			AutoHighlightRevit = uKEPiPDlpKg.AutoHighlightRevit;
			CloseAfterCreate = uKEPiPDlpKg.CloseAfterCreate;
			GroupCoaxial = uKEPiPDlpKg.GroupCoaxial;
			PlaceOnSheet = uKEPiPDlpKg.PlaceOnSheet;
			SelectedSheetName = uKEPiPDlpKg.SelectedSheetName;
			ViewSpacing = uKEPiPDlpKg.ViewSpacing;
			IsCreateLongitudinal = uKEPiPDlpKg.IsCreateLongitudinal;
			IsCreateCrossSection = uKEPiPDlpKg.IsCreateCrossSection;
			MaxSpanLength = uKEPiPDlpKg.MaxSpanLength;
			UniqueMarkOnly = uKEPiPDlpKg.UniqueMarkOnly;
			IgnoreHeightDifference = uKEPiPDlpKg.IgnoreHeightDifference;
			MaxHeightDifference = uKEPiPDlpKg.MaxHeightDifference;
			ReverseMcdX = uKEPiPDlpKg.ReverseMcdX;
			ReverseMcdY = uKEPiPDlpKg.ReverseMcdY;
			ReverseMcnX = uKEPiPDlpKg.ReverseMcnX;
			ReverseMcnY = uKEPiPDlpKg.ReverseMcnY;
			if (!string.IsNullOrEmpty(uKEPiPDlpKg.SelectedDirectionFilter) && DirectionFilters.Contains(uKEPiPDlpKg.SelectedDirectionFilter))
			{
				VAIUWYqqwOj = uKEPiPDlpKg.SelectedDirectionFilter;
				OnPropertyChanged("SelectedDirectionFilter");
				i5oUSWxn29Z();
			}
			if (!string.IsNullOrEmpty(uKEPiPDlpKg.SelectedLevelFilter) && LevelFilters.Contains(uKEPiPDlpKg.SelectedLevelFilter))
			{
				mKbUWpbtthE = uKEPiPDlpKg.SelectedLevelFilter;
				OnPropertyChanged("SelectedLevelFilter");
			}
			if (!string.IsNullOrEmpty(uKEPiPDlpKg.SelectedViewTypeXName) && ViewTypes != null)
			{
				ViewFamilyType viewFamilyType = ViewTypes.FirstOrDefault((ViewFamilyType t) => t.Name == uKEPiPDlpKg.SelectedViewTypeXName);
				if (viewFamilyType != null)
				{
					SelectedViewTypeX = viewFamilyType;
				}
			}
			if (!string.IsNullOrEmpty(uKEPiPDlpKg.SelectedViewTypeYName) && ViewTypes != null)
			{
				ViewFamilyType viewFamilyType2 = ViewTypes.FirstOrDefault((ViewFamilyType t) => t.Name == uKEPiPDlpKg.SelectedViewTypeYName);
				if (viewFamilyType2 != null)
				{
					SelectedViewTypeY = viewFamilyType2;
				}
			}
			if (!string.IsNullOrEmpty(uKEPiPDlpKg.SelectedDetailTypeXName) && DetailTypes != null)
			{
				ViewFamilyType viewFamilyType3 = DetailTypes.FirstOrDefault((ViewFamilyType t) => t.Name == uKEPiPDlpKg.SelectedDetailTypeXName);
				if (viewFamilyType3 != null)
				{
					SelectedDetailTypeX = viewFamilyType3;
				}
			}
			if (!string.IsNullOrEmpty(uKEPiPDlpKg.SelectedDetailTypeYName) && DetailTypes != null)
			{
				ViewFamilyType viewFamilyType4 = DetailTypes.FirstOrDefault((ViewFamilyType t) => t.Name == uKEPiPDlpKg.SelectedDetailTypeYName);
				if (viewFamilyType4 != null)
				{
					SelectedDetailTypeY = viewFamilyType4;
				}
			}
		}
		finally
		{
			oM1UWeZAPaK = flag;
		}
	}

	public void JIWUSwGfHlT(object object_2)
	{
		LongitudinalBeamSectionSettings longitudinalBeamSectionSettings = new LongitudinalBeamSectionSettings
		{
			ScaleMCD = ScaleMCD,
			ScaleMCN = ScaleMCN,
			McdOffsetTop = McdOffsetTop,
			McdOffsetBottom = McdOffsetBottom,
			McdOffsetSide = McdOffsetSide,
			McdFarClipOffset = McdFarClipOffset,
			McnOffsetTop = McnOffsetTop,
			McnOffsetBottom = McnOffsetBottom,
			McnOffsetSide = McnOffsetSide,
			McnFarClipOffset = McnFarClipOffset,
			NamingRule = NamingRule,
			McnNamingRule = McnNamingRule,
			DeduplicateMcnBySection = DeduplicateMcnBySection,
			AutoHighlightRevit = AutoHighlightRevit,
			CloseAfterCreate = CloseAfterCreate,
			GroupCoaxial = GroupCoaxial,
			PlaceOnSheet = PlaceOnSheet,
			SelectedSheetName = SelectedSheetName,
			ViewSpacing = ViewSpacing,
			IsCreateLongitudinal = IsCreateLongitudinal,
			IsCreateCrossSection = IsCreateCrossSection,
			MaxSpanLength = MaxSpanLength,
			UniqueMarkOnly = UniqueMarkOnly,
			IgnoreHeightDifference = IgnoreHeightDifference,
			MaxHeightDifference = MaxHeightDifference,
			ReverseMcdX = ReverseMcdX,
			ReverseMcdY = ReverseMcdY,
			ReverseMcnX = ReverseMcnX,
			ReverseMcnY = ReverseMcnY,
			SelectedDirectionFilter = SelectedDirectionFilter,
			SelectedLevelFilter = SelectedLevelFilter
		};
		ViewFamilyType selectedViewTypeX = SelectedViewTypeX;
		object obj;
		if (selectedViewTypeX == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedViewTypeX.Name;
			if (obj != null)
			{
				goto IL_018e;
			}
		}
		obj = "";
		goto IL_018e;
		IL_01a8:
		object obj2;
		longitudinalBeamSectionSettings.SelectedViewTypeYName = (string)obj2;
		ViewFamilyType selectedDetailTypeX = SelectedDetailTypeX;
		object obj3;
		if (selectedDetailTypeX != null)
		{
			obj3 = selectedDetailTypeX.Name;
			if (obj3 != null)
			{
				goto IL_01c8;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "";
		goto IL_01c8;
		IL_01e2:
		object obj4;
		longitudinalBeamSectionSettings.SelectedDetailTypeYName = (string)obj4;
		LongitudinalBeamSectionSettings longitudinalBeamSectionSettings_ = longitudinalBeamSectionSettings;
		if (string.IsNullOrEmpty(SelectedConfigName))
		{
			SelectedConfigName = "Default";
		}
		if (VMqUS17ODVd(SelectedConfigName, longitudinalBeamSectionSettings_))
		{
			if (!SavedConfigs.Contains(SelectedConfigName))
			{
				SavedConfigs.Add(SelectedConfigName);
			}
			if (object_2 != null)
			{
				StatusMessage = "Đã lưu cấu hình \"" + SelectedConfigName + "\".";
				CurrentStatusType = StatusLevel.Success;
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_SavedConfig, SelectedConfigName));
			}
		}
		return;
		IL_01c8:
		longitudinalBeamSectionSettings.SelectedDetailTypeXName = (string)obj3;
		ViewFamilyType selectedDetailTypeY = SelectedDetailTypeY;
		if (selectedDetailTypeY == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = selectedDetailTypeY.Name;
			if (obj4 != null)
			{
				goto IL_01e2;
			}
		}
		obj4 = "";
		goto IL_01e2;
		IL_018e:
		longitudinalBeamSectionSettings.SelectedViewTypeXName = (string)obj;
		ViewFamilyType selectedViewTypeY = SelectedViewTypeY;
		if (selectedViewTypeY == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedViewTypeY.Name;
			if (obj2 != null)
			{
				goto IL_01a8;
			}
		}
		obj2 = "";
		goto IL_01a8;
	}

	private void Close(object obj)
	{
		JIWUSwGfHlT(null);
		CloseAction?.Invoke();
	}

	private void Create(object obj)
	{
		w2SUSz53Cdf.Request = RequestId.Execute;
		mBlUWV2EdaE.Raise();
	}

	private void JBYUSQWboaf(object object_2)
	{
		w2SUSz53Cdf.Request = RequestId.PickBeams;
		mBlUWV2EdaE.Raise();
	}

	private void EHBUS6FUkJj(object object_2)
	{
		w2SUSz53Cdf.Request = RequestId.ScanActiveView;
		mBlUWV2EdaE.Raise();
	}

	private void WfKUSrPMg6D(object object_2)
	{
		w2SUSz53Cdf.Request = RequestId.ScanAllBeams;
		mBlUWV2EdaE.Raise();
	}

	public void cqZUSXDWx9c(UIDocument uidocument_1)
	{
		if (uidocument_1 == null)
		{
			return;
		}
		List<FamilyInstance> list = new List<FamilyInstance>();
		bool flag = false;
		HideWindowAction?.Invoke();
		try
		{
			SelectionPromptBanner.Show("CHỌN DẦM TẠO MẶT CẮT", "Quét chọn các dầm trên màn hình Revit, sau đó nhấn Finish trên thanh Options Bar.", "Nhấn Finish để xác nhận | ESC để quay lại");
			IList<Reference> list2 = uidocument_1.Selection.PickObjects(ObjectType.Element, new StructuralBeamSelectionFilter(), "Chọn các dầm để tạo Mặt Cắt");
			if (list2 != null)
			{
				foreach (Reference item in list2)
				{
					try
					{
						if (uidocument_1.Document.GetElement(item) is FamilyInstance { IsValidObject: not false } familyInstance)
						{
							list.Add(familyInstance);
						}
					}
					catch
					{
					}
				}
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			flag = true;
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			ShowWindowAction?.Invoke();
		}
		if (flag)
		{
			StatusMessage = "Đã hủy chọn lại dầm. Giữ nguyên danh sách hiện tại.";
			CurrentStatusType = StatusLevel.Info;
			return;
		}
		if (list.Count == 0)
		{
			StatusMessage = "Không có dầm hợp lệ nào được chọn.";
			CurrentStatusType = StatusLevel.Warning;
			return;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		SelectedBeamIds = list.Select((FamilyInstance b) => b.Id).ToList();
		UrMUSGjUTNy(list);
		IkkUSAtXqyg();
		stopwatch.Stop();
		SeoUSBTogNm(stopwatch.ElapsedMilliseconds);
	}

	public void OBTUS077ZOZ(UIDocument uidocument_1, bool bool_15)
	{
		if (uidocument_1 == null)
		{
			return;
		}
		Document document = uidocument_1.Document;
		Stopwatch stopwatch = Stopwatch.StartNew();
		FilteredElementCollector filteredElementCollector = ((bool_15 && document.ActiveView != null) ? new FilteredElementCollector(document, document.ActiveView.Id) : new FilteredElementCollector(document));
		IList<Element> list = filteredElementCollector.OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilyInstance)).ToElements();
		List<FamilyInstance> list2 = new List<FamilyInstance>(list.Count);
		List<ElementId> list3 = new List<ElementId>(list.Count);
		foreach (Element item in list)
		{
			if (item is FamilyInstance { IsValidObject: not false } familyInstance)
			{
				list2.Add(familyInstance);
				list3.Add(familyInstance.Id);
			}
		}
		if (list2.Count != 0)
		{
			SelectedBeamIds = list3;
			UrMUSGjUTNy(list2);
			IkkUSAtXqyg();
			stopwatch.Stop();
			SeoUSBTogNm(stopwatch.ElapsedMilliseconds);
		}
		else
		{
			StatusMessage = (bool_15 ? "Không tìm thấy dầm nào trong View hiện hành." : "Không tìm thấy dầm nào trong toàn mô hình.");
			CurrentStatusType = StatusLevel.Warning;
		}
	}

	public void pawUS2652Uc(UIDocument uidocument_1)
	{
		if (uidocument_1 == null)
		{
			return;
		}
		if (BeamGroups != null && BeamGroups.Any((BeamGroupItem g) => g.IsCreateLongitudinal || g.IsCreateCrossSection))
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			Document document = uidocument_1.Document;
			List<ElementId> list;
			using (TransactionGroup transactionGroup = new TransactionGroup(document, "Tạo Mặt Cắt Dầm"))
			{
				transactionGroup.Start();
				list = kQNUStwR9H6.CnMUyfFP984(document, this);
				transactionGroup.Assimilate();
			}
			if (PlaceOnSheet && !string.IsNullOrEmpty(SelectedSheetName) && list != null && list.Count > 0)
			{
				w5iUSIw88VI(list);
			}
			stopwatch.Stop();
			StatusMessage = $"Hoàn tất ({stopwatch.ElapsedMilliseconds} ms): Đã tạo {LastCreatedMcdCount} MCD và {LastCreatedMcnCount} MCN.";
			CurrentStatusType = ((LastCreatedMcdCount + LastCreatedMcnCount > 0) ? StatusLevel.Success : StatusLevel.Warning);
			if (CloseAfterCreate)
			{
				Dispatcher.CurrentDispatcher.BeginInvoke((Delegate)(Action)(() =>
				{
					CloseAction?.Invoke();
				}), Array.Empty<object>());
			}
		}
		else
		{
			StatusMessage = "Chưa tích chọn chuỗi dầm nào để tạo MCD hoặc MCN.";
			CurrentStatusType = StatusLevel.Warning;
		}
	}

	public void osKUSfA3iFs(UIDocument uidocument_1)
	{
		try
		{
			if (!AutoHighlightRevit)
			{
				return;
			}
			if (SelectedRows == null || SelectedRows.Count == 0)
			{
				uidocument_1.Selection.SetElementIds(new List<ElementId>());
				return;
			}
			List<ElementId> list = new List<ElementId>();
			foreach (BeamGroupItem selectedRow in SelectedRows)
			{
				if (selectedRow.BeamIds != null)
				{
					list.AddRange(selectedRow.BeamIds);
				}
			}
			uidocument_1.Selection.SetElementIds(list);
		}
		catch
		{
		}
	}

	public void w5iUSIw88VI(List<ElementId> list_4)
	{
		try
		{
			Document document = UIDoc.Document;
			ViewSheet viewSheet = null;
			if (!string.IsNullOrEmpty(SelectedSheetName) && G5GUWCbIJE4.TryGetValue(SelectedSheetName, out var value))
			{
				viewSheet = document.GetElement(value) as ViewSheet;
			}
			if (viewSheet == null)
			{
				viewSheet = new FilteredElementCollector(document).OfClass(typeof(ViewSheet)).Cast<ViewSheet>().FirstOrDefault((ViewSheet viewSheet_0) => viewSheet_0.SheetNumber + " - " + viewSheet_0.Name == SelectedSheetName);
			}
			if (viewSheet != null)
			{
				kQNUStwR9H6.w8XUy83ZQNB(document, list_4, ViewSpacing, viewSheet);
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void ztKUSyIChlE()
	{
		try
		{
			G5GUWCbIJE4.Clear();
			List<ViewSheet> list = (from ViewSheet s in new FilteredElementCollector(UIDoc.Document).OfClass(typeof(ViewSheet))
				where s != null && !s.IsPlaceholder
				orderby s.SheetNumber
				select s).ToList();
			ObservableCollection<string> observableCollection = new ObservableCollection<string>();
			foreach (ViewSheet item in list)
			{
				string text = item.SheetNumber + " - " + item.Name;
				observableCollection.Add(text);
				if (!G5GUWCbIJE4.ContainsKey(text))
				{
					G5GUWCbIJE4[text] = item.Id;
				}
			}
			SheetNames = observableCollection;
		}
		catch (Exception)
		{
			SheetNames = new ObservableCollection<string>();
		}
	}

	private void rGbUSS6HiPV()
	{
		try
		{
			List<ViewFamilyType> source = new FilteredElementCollector(UIDoc.Document).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().ToList();
			List<ViewFamilyType> list = (from x in source
				where x.ViewFamily == ViewFamily.Section
				orderby x.Name
				select x).ToList();
			List<ViewFamilyType> list2 = (from x in source
				where x.ViewFamily == ViewFamily.Detail
				orderby x.Name
				select x).ToList();
			ViewTypes = new ObservableCollection<ViewFamilyType>(list);
			DetailTypes = new ObservableCollection<ViewFamilyType>(list2);
			SelectedViewTypeX = ViewTypes.FirstOrDefault();
			SelectedViewTypeY = ViewTypes.FirstOrDefault();
			ScaleMCD = 50;
			ScaleMCN = 25;
			SelectedDetailTypeX = DetailTypes.FirstOrDefault();
			SelectedDetailTypeY = DetailTypes.FirstOrDefault();
		}
		catch (Exception)
		{
			ViewTypes = new ObservableCollection<ViewFamilyType>();
			DetailTypes = new ObservableCollection<ViewFamilyType>();
			ScaleMCD = 50;
			ScaleMCN = 25;
		}
	}

	private void i5oUSWxn29Z()
	{
		OnPropertyChanged("IsFilterDirAll");
		OnPropertyChanged("IsFilterDirX");
		OnPropertyChanged("IsFilterDirY");
		OnPropertyChanged("IsFilterDirOther");
	}

	private string VbSUS80B4VJ()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "LongitudinalBeamSection");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	private string j4oUS5MK4RR(string string_10)
	{
		if (string.IsNullOrEmpty(string_10))
		{
			string_10 = "Default";
		}
		return Path.Combine(VbSUS80B4VJ(), string_10 + ".json");
	}

	private void podUSuhZqXA()
	{
		xLLU8ibyMqO = true;
		try
		{
			string selectedConfigName = SelectedConfigName;
			SavedConfigs.Clear();
			string path = VbSUS80B4VJ();
			if (Directory.Exists(path))
			{
				string[] files = Directory.GetFiles(path, "*.json");
				foreach (string path2 in files)
				{
					SavedConfigs.Add(Path.GetFileNameWithoutExtension(path2));
				}
			}
			if (!SavedConfigs.Contains("Default"))
			{
				SavedConfigs.Insert(0, "Default");
			}
			if (string.IsNullOrEmpty(selectedConfigName) || !SavedConfigs.Contains(selectedConfigName))
			{
				if (string.IsNullOrEmpty(SelectedConfigName))
				{
					SelectedConfigName = "Default";
				}
			}
			else
			{
				SelectedConfigName = selectedConfigName;
			}
		}
		finally
		{
			xLLU8ibyMqO = false;
		}
	}

	private bool VMqUS17ODVd(string string_10, LongitudinalBeamSectionSettings longitudinalBeamSectionSettings_0)
	{
		try
		{
			string path = j4oUS5MK4RR(string_10);
			string contents = JsonConvert.SerializeObject(longitudinalBeamSectionSettings_0, Formatting.Indented);
			File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			return true;
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
			return false;
		}
	}

	private LongitudinalBeamSectionSettings HtPUS7cj3G1(string string_10)
	{
		try
		{
			string path = j4oUS5MK4RR(string_10);
			if (File.Exists(path))
			{
				return JsonConvert.DeserializeObject<LongitudinalBeamSectionSettings>(File.ReadAllText(path, Encoding.UTF8)) ?? new LongitudinalBeamSectionSettings();
			}
		}
		catch
		{
		}
		return new LongitudinalBeamSectionSettings();
	}

	private void OYxUSOoEIfv(object object_2)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseEnterTemplateName);
			return;
		}
		if (SavedConfigs.Contains(SelectedConfigName))
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_TemplateExists, SelectedConfigName));
			return;
		}
		JIWUSwGfHlT(null);
		xLLU8ibyMqO = true;
		SelectedConfigItem = SelectedConfigName;
		xLLU8ibyMqO = false;
		StatusMessage = "Đã tạo cấu hình \"" + SelectedConfigName + "\".";
		CurrentStatusType = StatusLevel.Success;
		Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_CreatedTemplate, SelectedConfigName));
	}

	private void YRgUSqPQ6rP(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName) && !(SelectedConfigName == "Default"))
		{
			string path = j4oUS5MK4RR(SelectedConfigName);
			if (File.Exists(path) && Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Confirm, string.Format(Strings.Common_Msg_ConfirmDeleteTemplate, SelectedConfigName), TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes)
			{
				File.Delete(path);
				podUSuhZqXA();
				SelectedConfigName = "Default";
				StatusMessage = "Đã xóa cấu hình và khôi phục Default.";
				CurrentStatusType = StatusLevel.Info;
			}
		}
		else
		{
			Autodesk.Revit.UI.TaskDialog.Show("Cảnh báo", Strings.Common_Msg_CannotDeleteDefaultConfig);
		}
	}

	private void HfuUSg9mv37(object object_2)
	{
		try
		{
			using OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "JSON Files (*.json)|*.json";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
				File.Copy(openFileDialog.FileName, j4oUS5MK4RR(fileNameWithoutExtension), overwrite: true);
				podUSuhZqXA();
				SelectedConfigName = fileNameWithoutExtension;
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_ErrorImport + ex.Message);
		}
	}

	private void Xe7USaTMstc(object object_2)
	{
		try
		{
			if (string.IsNullOrEmpty(SelectedConfigName))
			{
				return;
			}
			using SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "JSON Files (*.json)|*.json";
			saveFileDialog.FileName = SelectedConfigName + ".json";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				string text = j4oUS5MK4RR(SelectedConfigName);
				if (!File.Exists(text))
				{
					JIWUSwGfHlT(null);
					text = j4oUS5MK4RR(SelectedConfigName);
				}
				if (File.Exists(text))
				{
					File.Copy(text, saveFileDialog.FileName, overwrite: true);
				}
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_ErrorExport + ex.Message);
		}
	}

	private void j3FUSKLZeg0(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigName);
			if (num > 0)
			{
				xLLU8ibyMqO = true;
				SavedConfigs.Move(num, num - 1);
				xLLU8ibyMqO = false;
			}
		}
	}

	private void ypmUSE3O8K3(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigName);
			if (num >= 0 && num < SavedConfigs.Count - 1)
			{
				xLLU8ibyMqO = true;
				SavedConfigs.Move(num, num + 1);
				xLLU8ibyMqO = false;
			}
		}
	}

	public void jPpUS4TXUSm()
	{
		if (SelectedRows == null || SelectedRows.Count == 0)
		{
			return;
		}
		BeamGroupItem beamGroupItem = SelectedRows.First();
		if (beamGroupItem.BeamIds != null && beamGroupItem.BeamIds.Count > 0)
		{
			ElementId Tk6PimaOJKL = beamGroupItem.BeamIds.First();
			CachedBeamInfo cachedBeamInfo = CachedBeams.FirstOrDefault((CachedBeamInfo b) => b.Id.bqynAg4Pog4() == Tk6PimaOJKL.bqynAg4Pog4());
			if (cachedBeamInfo != null)
			{
				McdFarClipOffset = Math.Round(cachedBeamInfo.Width * 304.8 + 25.0);
			}
		}
	}

	public void KOaUSodJxi3()
	{
		if (BeamGroups != null)
		{
			int count = BeamGroups.Count;
			int num = 0;
			int num2 = 0;
			foreach (BeamGroupItem beamGroup in BeamGroups)
			{
				if (beamGroup.IsCreateLongitudinal)
				{
					num++;
				}
				if (beamGroup.IsCreateCrossSection)
				{
					num2++;
				}
			}
			SummaryStatsText = $"Chuỗi: {count} | MCD: {num} | MCN: {num2}";
		}
		else
		{
			SummaryStatsText = "Chuỗi: 0 | MCD: 0 | MCN: 0";
		}
	}

	public void nNkUSkaGHu8()
	{
		IkkUSAtXqyg();
	}

	public void IkkUSAtXqyg()
	{
		if (oM1UWeZAPaK)
		{
			return;
		}
		if (kQNUStwR9H6 == null)
		{
			kQNUStwR9H6 = new BeamSectionViewCreator();
		}
		yXsUWiEuQpn.Clear();
		if (CachedBeams == null || CachedBeams.Count == 0)
		{
			miXUSFjAck5();
			return;
		}
		foreach (List<CachedBeamInfo> item2 in BeamSectionHelper.dWOUSmSuvPp(CachedBeams, GroupCoaxial, IgnoreHeightDifference, MaxHeightDifference))
		{
			if (item2 == null || item2.Count == 0)
			{
				continue;
			}
			CachedBeamInfo cachedBeamInfo = item2.First();
			List<string> list = (from m in (from b in item2
					select b.DoorNumber?.Trim() into m
					where !string.IsNullOrEmpty(m)
					select m).Distinct(StringComparer.OrdinalIgnoreCase)
				orderby m
				select m).ToList();
			bool flag = list.Count == 0;
			string value;
			if (string.IsNullOrWhiteSpace(cachedBeamInfo.TypeName))
			{
				value = ((!string.IsNullOrWhiteSpace(cachedBeamInfo.Name)) ? cachedBeamInfo.Name : "Dầm");
			}
			else
			{
				value = cachedBeamInfo.TypeName;
			}
			string groupName = (flag ? $"[Chưa Mark] {value} (#{cachedBeamInfo.Id.bqynAg4Pog4()})" : string.Join(", ", list));
			string effectiveMarkForNaming = (flag ? $"{value}_{cachedBeamInfo.Id.bqynAg4Pog4()}" : string.Join("-", list));
			double value2 = Math.Round(cachedBeamInfo.Width * 304.8);
			double num = double.MaxValue;
			double num2 = double.MinValue;
			double num3 = 0.0;
			List<ElementId> list2 = new List<ElementId>(item2.Count);
			foreach (CachedBeamInfo item3 in item2)
			{
				double num4 = Math.Round(item3.Height * 304.8);
				if (!(num4 >= num))
				{
					num = num4;
				}
				if (!(num4 <= num2))
				{
					num2 = num4;
				}
				num3 += item3.Length * 304.8;
				list2.Add(item3.Id);
			}
			string sectionSize = ((Math.Abs(num2 - num) >= 1.0) ? $"{value2}x{num}..{num2}" : $"{value2}x{num}");
			string directionLabel;
			if (cachedBeamInfo.Direction != BeamDirection.X)
			{
				directionLabel = ((cachedBeamInfo.Direction != BeamDirection.Y) ? "Khác" : "Y");
			}
			else
			{
				directionLabel = "X";
			}
			BeamGroupItem item = new BeamGroupItem
			{
				BeamIds = list2,
				GroupName = groupName,
				EffectiveMarkForNaming = effectiveMarkForNaming,
				HasMissingMark = flag,
				LevelName = (cachedBeamInfo.LevelName ?? "Không xác định"),
				Direction = cachedBeamInfo.Direction,
				DirectionLabel = directionLabel,
				BeamCount = item2.Count,
				SectionSize = sectionSize,
				SpanLength = Math.Round(num3),
				IsCreateLongitudinal = IsCreateLongitudinal,
				IsCreateCrossSection = (IsCreateCrossSection && num3 < MaxSpanLength),
				OnCheckStateChanged = KOaUSodJxi3
			};
			yXsUWiEuQpn.Add(item);
		}
		miXUSFjAck5();
	}

	public void miXUSFjAck5()
	{
		if (oM1UWeZAPaK)
		{
			return;
		}
		if (BeamGroups == null)
		{
			BeamGroups = new ObservableCollection<BeamGroupItem>();
		}
		string value = (D5uUWtKmu8c ?? string.Empty).Trim();
		bool flag = !string.IsNullOrEmpty(value);
		HashSet<string> hashSet = ((!UniqueMarkOnly) ? null : new HashSet<string>(StringComparer.OrdinalIgnoreCase));
		List<BeamGroupItem> list = new List<BeamGroupItem>(yXsUWiEuQpn.Count);
		foreach (BeamGroupItem item in yXsUWiEuQpn)
		{
			if ((!(SelectedDirectionFilter != "Tất cả") || ((!(SelectedDirectionFilter == "Phương X") || item.Direction == BeamDirection.X) && (!(SelectedDirectionFilter == "Phương Y") || item.Direction == BeamDirection.Y) && (!(SelectedDirectionFilter == "Khác") || item.Direction == BeamDirection.Other))) && (string.IsNullOrEmpty(SelectedLevelFilter) || !(SelectedLevelFilter != "Tất cả") || string.Equals(item.LevelName, SelectedLevelFilter, StringComparison.OrdinalIgnoreCase)) && (!flag || (item.GroupName != null && item.GroupName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0) || (item.SectionSize != null && item.SectionSize.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0) || (item.LevelName != null && item.LevelName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)) && (hashSet == null || item.HasMissingMark || hashSet.Add(item.GroupName)))
			{
				list.Add(item);
			}
		}
		BeamGroups = new ObservableCollection<BeamGroupItem>(list);
		OnPropertyChanged("BeamGroups");
		if (BeamGroups.Count > 0)
		{
			BeamGroupItem beamGroupItem = BeamGroups[0];
			if (beamGroupItem.BeamIds != null && beamGroupItem.BeamIds.Count > 0)
			{
				long mocPiNrlR9p = beamGroupItem.BeamIds[0].bqynAg4Pog4();
				CachedBeamInfo cachedBeamInfo = CachedBeams.FirstOrDefault((CachedBeamInfo b) => b.Id.bqynAg4Pog4() == mocPiNrlR9p);
				if (cachedBeamInfo != null)
				{
					McdFarClipOffset = Math.Round(cachedBeamInfo.Width * 304.8 + 25.0);
				}
			}
		}
		KOaUSodJxi3();
	}

	[CompilerGenerated]
	private void N00USYEBOOu()
	{
		CloseAction?.Invoke();
	}

	[CompilerGenerated]
	private bool lMkUSdogFpC(ViewSheet viewSheet_0)
	{
		return viewSheet_0.SheetNumber + " - " + viewSheet_0.Name == SelectedSheetName;
	}

	internal static bool x0cngGwhLd0gRB0OTree()
	{
		return WJMyWRwhUyLos7ueJsu0 == null;
	}
}
