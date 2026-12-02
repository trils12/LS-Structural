using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalFloorLoad;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalModelManager;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

public class AnalyticalModelManagerViewModel : ObservableObject
{
	private UIDocument IqB9NyeCCGm;

	private Document ssn9NSopYN4;

	private readonly Stack<ElementId> oGv9NWTAfMW = new Stack<ElementId>();

	private readonly AnalyticalModelManagerHandler aXZ9N8bEZkD;

	private readonly ExternalEvent lT79N5dji9R;

	[CompilerGenerated]
	private Action Q3h9NuZ5mjH;

	private List<AnalyticalStoryData> q199N1BqErr = new List<AnalyticalStoryData>();

	private List<AnalyticalGridData> Ysv9N7nioes = new List<AnalyticalGridData>();

	private List<AnalyticalFrameData> aLl9NOJT2MT = new List<AnalyticalFrameData>();

	private List<AnalyticalAreaData> WNs9NqWE25l = new List<AnalyticalAreaData>();

	private List<AnalyticalLoadData> p9M9NgTPvPN = new List<AnalyticalLoadData>();

	private List<LoadCaseDefinition> NYd9NasJlxd = new List<LoadCaseDefinition>();

	private List<LoadComboSummary> QQq9NKWZbfC = new List<LoadComboSummary>();

	private List<SectionOption> FB19NEUwvWN = new List<SectionOption>();

	private List<SectionOption> ihB9N4DMe3I = new List<SectionOption>();

	private List<SectionOption> DXR9NoZJy7q = new List<SectionOption>();

	private List<SectionOption> H2x9NkZu2On = new List<SectionOption>();

	[CompilerGenerated]
	private EventHandler dX49NAANu07;

	[CompilerGenerated]
	private EventHandler Rvj9NFotHV4;

	[CompilerGenerated]
	private EventHandler Ax09NYmPwBu;

	[CompilerGenerated]
	private EventHandler Cs79NdNp4t4;

	[CompilerGenerated]
	private EventHandler vBo9Np5XMmT;

	[CompilerGenerated]
	private EventHandler Dms9Nt9jfqQ;

	[CompilerGenerated]
	private readonly ICommand jWO9NzLPbEj;

	[CompilerGenerated]
	private readonly ICommand z9F9cVXB8oB;

	[CompilerGenerated]
	private readonly ICommand Yph9cnuy5c3;

	[CompilerGenerated]
	private readonly ICommand LAm9csbFSo3;

	[CompilerGenerated]
	private readonly ICommand RIs9cHbVGbA;

	[CompilerGenerated]
	private readonly ICommand nLC9cUyPy3c;

	[CompilerGenerated]
	private readonly ICommand Gfk9cLD7qAf;

	[CompilerGenerated]
	private readonly ICommand sSG9cCdPmXX;

	[CompilerGenerated]
	private readonly ICommand zHW9ciGHIt9;

	[CompilerGenerated]
	private readonly ICommand qUn9ceou20E;

	[CompilerGenerated]
	private readonly ICommand aLL9clauplG;

	[CompilerGenerated]
	private readonly ICommand QCE9cMccyfI;

	[CompilerGenerated]
	private readonly ICommand bIa9c9vw6n6;

	[CompilerGenerated]
	private readonly ICommand tRR9cxGytgn;

	[CompilerGenerated]
	private readonly ICommand uEg9cmLnUkn;

	[CompilerGenerated]
	private readonly ICommand ufG9cjmP3V6;

	[CompilerGenerated]
	private readonly ICommand Djx9cNb5Ji6;

	[CompilerGenerated]
	private readonly ICommand Rtx9ccSR9Ux;

	[CompilerGenerated]
	private readonly ICommand yTr9cT6K0Yi;

	[CompilerGenerated]
	private readonly ICommand nq99c35VmBy;

	[CompilerGenerated]
	private readonly ICommand tNu9cZiHr30;

	[CompilerGenerated]
	private readonly ICommand yc29cPes8BG;

	[CompilerGenerated]
	private readonly ICommand zdJ9cRGNyk0;

	[CompilerGenerated]
	private readonly ICommand xPO9cJu4LK6;

	[CompilerGenerated]
	private readonly ICommand ujc9cDCZGHE;

	[CompilerGenerated]
	private readonly ICommand kKi9cb6efqu;

	[CompilerGenerated]
	private readonly ICommand EgU9cvCBnsn;

	[CompilerGenerated]
	private readonly ICommand eci9cBOiWBE;

	[CompilerGenerated]
	private readonly ICommand vj49cG8rLOG;

	[CompilerGenerated]
	private readonly ICommand Gdi9chWoXup;

	[CompilerGenerated]
	private readonly ICommand mZS9cwDwtSp;

	[CompilerGenerated]
	private readonly ICommand AOY9cQSt2V9;

	[CompilerGenerated]
	private readonly ICommand lvP9c6eN3c8;

	[CompilerGenerated]
	private readonly ICommand dr99crbGTZW;

	[CompilerGenerated]
	private readonly ICommand GWF9cXqjtSg;

	private int p4v9c0cV1ej;

	private bool grw9c2xwhjx = true;

	private bool gru9cfpFmfk = true;

	private string Clr9cIBfYjQ = "Tất cả Load Case";

	private bool Jnf9cyY3P6o;

	private ObservableCollection<string> ziB9cS448KB = new ObservableCollection<string> { "Tất cả Load Case" };

	[CompilerGenerated]
	private List<int> EPP9cWKRVnh = new List<int>();

	[CompilerGenerated]
	private Action wmw9c8cp5AJ;

	[CompilerGenerated]
	private Action SUU9c5PvJsg;

	[CompilerGenerated]
	private EventHandler Cac9cudClWM;

	private int w6y9c1ool4B;

	private ObservableCollection<string> Kox9c7nl4Wh = new ObservableCollection<string>();

	private string kLb9cOqyYw8;

	private ObservableCollection<AnalyticalStoryData> ptb9cqJLRQ8 = new ObservableCollection<AnalyticalStoryData>();

	private AnalyticalStoryData UAh9cgWn4g6;

	private bool DCK9caVkY9P;

	private bool Ac29cKDqpBF = true;

	private bool mef9cEAf1E7;

	private bool EFn9c4brych;

	private bool stB9coBaeqx;

	private bool RQB9ckNHoY2;

	private bool aRP9cAn7PQs;

	private bool eqx9cFZ8a0G;

	private double cBB9cYwGPVt = 8.5;

	private double x4Z9cdRAGJD = 3.0;

	private double nhO9cpk2fmg = 1.0;

	private double p5O9ctwof3W = 4.5;

	private ObservableCollection<string> vFI9czkNg1y = new ObservableCollection<string>();

	private string tj69TVq2tnL = "Tất cả Case";

	private string aio9Tnro84u = "kN, m";

	private bool atd9Tsybi2u;

	private bool IPu9TH0VjgI;

	private bool vit9TUKhC3M;

	private bool A3O9TLMBcNt;

	private bool XSu9TCKyCEa;

	private bool yyB9TiJZowM = true;

	private bool ccS9TewQASS;

	private bool wiC9Tl9NklK = true;

	private double VCt9TMV4QhN;

	private bool CRr9T9EeJU2 = true;

	private bool bea9TxG03GR = true;

	private bool XdL9TmDUygo = true;

	private bool jbS9TjhiI9L = true;

	private string yJM9TNDlGw8;

	private bool eql9TcbjiEA;

	private ObservableCollection<AnalyticalGridData> sOW9TThW4jq = new ObservableCollection<AnalyticalGridData>();

	private ObservableCollection<AnalyticalFrameData> AnF9T3ajg1J = new ObservableCollection<AnalyticalFrameData>();

	private ObservableCollection<AnalyticalFrameData> CgK9TZhywv3 = new ObservableCollection<AnalyticalFrameData>();

	private ObservableCollection<AnalyticalAreaData> VNN9TPqWQug = new ObservableCollection<AnalyticalAreaData>();

	private ObservableCollection<AnalyticalAreaData> S3u9TRm5V2m = new ObservableCollection<AnalyticalAreaData>();

	[CompilerGenerated]
	private ObservableCollection<RevitLinkInstance> kW19TJvNNTt = new ObservableCollection<RevitLinkInstance>();

	[CompilerGenerated]
	private ObservableCollection<WallTypeLoadConfig> znn9TD6DGc6 = new ObservableCollection<WallTypeLoadConfig>();

	private WallTypeLoadConfig qlO9TbXdVUS;

	private double aSM9TvDBsVP = 10.0;

	private string fov9TBq3M2d = "10";

	[CompilerGenerated]
	private ObservableCollection<AnalyticalLoadData> aBV9TGdnmpp = new ObservableCollection<AnalyticalLoadData>();

	private List<WallOnBeamItem> QPX9Th9R3oF = new List<WallOnBeamItem>();

	[CompilerGenerated]
	private ObservableCollection<CadLinkItem> wEd9TwqeT6w = new ObservableCollection<CadLinkItem>();

	private CadLinkItem dmm9TQ30sLJ;

	private bool ew99T6SgEPs;

	private double VEk9TrIR2EE = 200.0;

	private RevitLinkInstance WNb9TXkEv1d;

	private double D589T0LIhgN = 500.0;

	private double YbJ9T2cZwtN = 300.0;

	private double TPQ9TfeSnfQ = 0.8;

	private bool ejc9TI05box = true;

	private double KpF9TydwOQR = -200.0;

	private string g959TS7bpxJ = "Current";

	private string C3I9TWuI5x4 = "Chưa quét tải tường link.";

	private ObservableCollection<AnalyticalLoadData> y1m9T8JW5Eo = new ObservableCollection<AnalyticalLoadData>();

	private ObservableCollection<LoadCaseDefinition> fqG9T56A875 = new ObservableCollection<LoadCaseDefinition>();

	private ObservableCollection<LoadComboSummary> jGX9TuxKdX3 = new ObservableCollection<LoadComboSummary>();

	private ObservableCollection<AnalyticalModelError> tXU9T1fcOi4 = new ObservableCollection<AnalyticalModelError>();

	private List<object> Vuc9T7X2O0w = new List<object>();

	private object LyC9TOsH9bg;

	private AnalyticalLoadData q4y9Tq6hAZv;

	[CompilerGenerated]
	private readonly List<AnalyticalLoadData> PWF9TgnCKs5 = new List<AnalyticalLoadData>();

	private readonly Stack<List<AnalyticalLoadData>> ip19Tal6K6C = new Stack<List<AnalyticalLoadData>>();

	private string jVw9TK1Z4Tx;

	private string XdZ9TE8r92C;

	private string CGR9T4PvceU;

	private string Jr39ToxvJUK;

	private SectionOption nlD9Tkq3XoE;

	private string Lt19TAG64Qg;

	private string FwS9TFsl6a5;

	private bool PeW9TYQxM4l = true;

	private bool Gey9TdCppX6;

	private string e5b9Tp0Hia9 = "0";

	private string oT69Tto4ddS = "3";

	private ObservableCollection<AnalyticalWallLoadConfig> iAD9TzBgoWf;

	private AnalyticalWallLoadConfig VSN93V5oOR6;

	private double hBN93ncbpnf = 3300.0;

	private double t0H93sT2EbZ = 400.0;

	private double s3T93Ht3SO4 = 1.0;

	private ObservableCollection<DeadLoadConfig> HxT93Ujtm95;

	private DeadLoadConfig sjM93LTwxsG;

	private string nlm93CRbjld = "TinhTaiTT";

	private LoadCaseDefinition fSk93im7fBf;

	private LoadCaseDefinition Vx793e1W6Q1;

	private string HOt93lVy8Ow = "TT";

	private ObservableCollection<SectionOption> cKt93MWmFpq = new ObservableCollection<SectionOption>();

	private bool bYQ939Bb6rR;

	private bool qEw93xFcqyM;

	private LoadCaseDefinition eGd93m8ZlsC;

	private AnalyticalModelError rrC93jUcqeV;

	private int GHv93NPhRKS = -1;

	public int Yxd93cDmdXC = -1;

	public double X5i93TGQNoQ;

	public double OfQ933Y1nVa;

	public double d0c93ZMbigi;

	public double lTu93PQAhOE;

	public double RRo93R8PgbZ;

	public double MwA93Jfdujn;

	[CompilerGenerated]
	private XYZ SqG93DeAKXT;

	[CompilerGenerated]
	private XYZ Ajw93bx4vdP;

	[CompilerGenerated]
	private int jGK93vkFOX2;

	[CompilerGenerated]
	private int j9T93BjN1Pb;

	[CompilerGenerated]
	private List<XYZ> cHN93G8tS1k = new List<XYZ>();

	[CompilerGenerated]
	private double vJi93hHVAUK;

	[CompilerGenerated]
	private int wME93wAXk2n;

	[CompilerGenerated]
	private int AeK93QgGEDT = -1;

	[CompilerGenerated]
	private double YJv93646eqq;

	[CompilerGenerated]
	private double fs693rBMgQF;

	[CompilerGenerated]
	private XYZ nck93XnFlVB;

	[CompilerGenerated]
	private XYZ WCZ930rxgvW;

	[CompilerGenerated]
	private double GQe932RMrU3;

	private int qm393fddNo0;

	private static object o89i8eQYPZLedWPbVx0s;

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return Q3h9NuZ5mjH;
		}
		[CompilerGenerated]
		set
		{
			Q3h9NuZ5mjH = value;
		}
	}

	public List<SectionOption> AvailableBeamSections => FB19NEUwvWN;

	public List<SectionOption> AvailableColumnSections => ihB9N4DMe3I;

	public List<SectionOption> AvailableSlabSections => DXR9NoZJy7q;

	public List<SectionOption> AvailableWallSections => H2x9NkZu2On;

	public List<AnalyticalStoryData> AllStories => q199N1BqErr;

	public List<AnalyticalGridData> AllGrids => Ysv9N7nioes;

	public List<AnalyticalFrameData> AllFrames => aLl9NOJT2MT;

	public List<AnalyticalAreaData> AllAreas => WNs9NqWE25l;

	public List<AnalyticalLoadData> AllLoads => p9M9NgTPvPN;

	public ICommand RefreshCommand
	{
		[CompilerGenerated]
		get
		{
			return jWO9NzLPbEj;
		}
	}

	public ICommand RunDiagnosticsCommand
	{
		[CompilerGenerated]
		get
		{
			return z9F9cVXB8oB;
		}
	}

	public ICommand ZoomToElementCommand
	{
		[CompilerGenerated]
		get
		{
			return Yph9cnuy5c3;
		}
	}

	public ICommand FixSelectedErrorCommand
	{
		[CompilerGenerated]
		get
		{
			return LAm9csbFSo3;
		}
	}

	public ICommand FixAllErrorsCommand
	{
		[CompilerGenerated]
		get
		{
			return RIs9cHbVGbA;
		}
	}

	public ICommand SelectElementInRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return nLC9cUyPy3c;
		}
	}

	public ICommand MoveUpStoryCommand
	{
		[CompilerGenerated]
		get
		{
			return Gfk9cLD7qAf;
		}
	}

	public ICommand MoveDownStoryCommand
	{
		[CompilerGenerated]
		get
		{
			return sSG9cCdPmXX;
		}
	}

	public ICommand Show3DViewCommand
	{
		[CompilerGenerated]
		get
		{
			return zHW9ciGHIt9;
		}
	}

	public ICommand Show3DCanvasCommand
	{
		[CompilerGenerated]
		get
		{
			return qUn9ceou20E;
		}
	}

	public ICommand UpdateSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return aLL9clauplG;
		}
	}

	public ICommand UpdateLoadValueCommand
	{
		[CompilerGenerated]
		get
		{
			return QCE9cMccyfI;
		}
	}

	public ICommand CreateLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return bIa9c9vw6n6;
		}
	}

	public ICommand CreateQuickFloorLoadsCommand
	{
		[CompilerGenerated]
		get
		{
			return tRR9cxGytgn;
		}
	}

	public ICommand OpenQuickWallConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return uEg9cmLnUkn;
		}
	}

	public ICommand OpenQuickFloorConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return ufG9cjmP3V6;
		}
	}

	public ICommand DeleteLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return Djx9cNb5Ji6;
		}
	}

	public ICommand SimulateWallLoadsCommand
	{
		[CompilerGenerated]
		get
		{
			return Rtx9ccSR9Ux;
		}
	}

	public ICommand SimulateWallLoadsFromCadCommand
	{
		[CompilerGenerated]
		get
		{
			return yTr9cT6K0Yi;
		}
	}

	public ICommand ClearSimulatedLoadsCommand
	{
		[CompilerGenerated]
		get
		{
			return nq99c35VmBy;
		}
	}

	public ICommand ApplySimulatedLoadsCommand
	{
		[CompilerGenerated]
		get
		{
			return tNu9cZiHr30;
		}
	}

	public ICommand ApplyLoadsToBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return yc29cPes8BG;
		}
	}

	public ICommand ApplyLoadsToSlabEdgeCommand
	{
		[CompilerGenerated]
		get
		{
			return zdJ9cRGNyk0;
		}
	}

	public ICommand PickBeamAddLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return xPO9cJu4LK6;
		}
	}

	public ICommand PickSlabEdgeAddLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return ujc9cDCZGHE;
		}
	}

	public ICommand ConvertSimulatedLoadsToVirtualBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return kKi9cb6efqu;
		}
	}

	public ICommand StartDrawVirtualBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return EgU9cvCBnsn;
		}
	}

	public ICommand AlignSimulatedLoadToBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return eci9cBOiWBE;
		}
	}

	public ICommand AlignSimulatedLoadToSlabEdgeCommand
	{
		[CompilerGenerated]
		get
		{
			return vj49cG8rLOG;
		}
	}

	public ICommand ExtendTrimSimulatedLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return Gdi9chWoXup;
		}
	}

	public ICommand BatchChangeWallTypeCommand
	{
		[CompilerGenerated]
		get
		{
			return mZS9cwDwtSp;
		}
	}

	public ICommand MergeSelectedBeamLoadsCommand
	{
		[CompilerGenerated]
		get
		{
			return AOY9cQSt2V9;
		}
	}

	public ICommand MergeFloorBeamLoadsCommand
	{
		[CompilerGenerated]
		get
		{
			return lvP9c6eN3c8;
		}
	}

	public ICommand DeleteLoadsByRevitSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return dr99crbGTZW;
		}
	}

	public ICommand DeleteLoadsByCanvasSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return GWF9cXqjtSg;
		}
	}

	public int SelectedBatchWallTypeIndex
	{
		get
		{
			return p4v9c0cV1ej;
		}
		set
		{
			p4v9c0cV1ej = value;
			OnPropertyChanged("SelectedBatchWallTypeIndex");
			OnPropertyChanged("BatchWallTypePreview");
		}
	}

	public bool DeleteWallLoadsFilter
	{
		get
		{
			return grw9c2xwhjx;
		}
		set
		{
			grw9c2xwhjx = value;
			OnPropertyChanged("DeleteWallLoadsFilter");
		}
	}

	public bool DeleteFloorLoadsFilter
	{
		get
		{
			return gru9cfpFmfk;
		}
		set
		{
			gru9cfpFmfk = value;
			OnPropertyChanged("DeleteFloorLoadsFilter");
		}
	}

	public string SelectedDeleteLoadCaseFilter
	{
		get
		{
			return Clr9cIBfYjQ;
		}
		set
		{
			Clr9cIBfYjQ = value;
			OnPropertyChanged("SelectedDeleteLoadCaseFilter");
		}
	}

	public bool DeleteVirtualNoneBeamsFilter
	{
		get
		{
			return Jnf9cyY3P6o;
		}
		set
		{
			Jnf9cyY3P6o = value;
			OnPropertyChanged("DeleteVirtualNoneBeamsFilter");
		}
	}

	public ObservableCollection<string> DeleteLoadCaseOptions
	{
		get
		{
			return ziB9cS448KB;
		}
		set
		{
			ziB9cS448KB = value;
			OnPropertyChanged("DeleteLoadCaseOptions");
		}
	}

	public List<int> CanvasLoadsToDelete
	{
		[CompilerGenerated]
		get
		{
			return EPP9cWKRVnh;
		}
		[CompilerGenerated]
		set
		{
			EPP9cWKRVnh = value;
		}
	}

	public Action HideAction
	{
		[CompilerGenerated]
		get
		{
			return wmw9c8cp5AJ;
		}
		[CompilerGenerated]
		set
		{
			wmw9c8cp5AJ = value;
		}
	}

	public Action ShowAction
	{
		[CompilerGenerated]
		get
		{
			return SUU9c5PvJsg;
		}
		[CompilerGenerated]
		set
		{
			SUU9c5PvJsg = value;
		}
	}

	public int SelectedViewModeIndex
	{
		get
		{
			return w6y9c1ool4B;
		}
		set
		{
			if (w6y9c1ool4B != value)
			{
				w6y9c1ool4B = value;
				OnPropertyChanged("SelectedViewModeIndex");
				OnPropertyChanged("IsPlanViewVisible");
				OnPropertyChanged("IsElevationViewVisible");
				OnPropertyChanged("Is3DViewVisible");
				Uey9mJymtfU();
			}
		}
	}

	public bool IsPlanViewVisible => w6y9c1ool4B == 0;

	public bool IsElevationViewVisible => w6y9c1ool4B == 1;

	public bool Is3DViewVisible => w6y9c1ool4B == 2;

	public ObservableCollection<string> ElevationGridNames
	{
		get
		{
			return Kox9c7nl4Wh;
		}
		set
		{
			Kox9c7nl4Wh = value;
			OnPropertyChanged("ElevationGridNames");
		}
	}

	public string SelectedElevationGridName
	{
		get
		{
			return kLb9cOqyYw8;
		}
		set
		{
			if (kLb9cOqyYw8 != value)
			{
				kLb9cOqyYw8 = value;
				OnPropertyChanged("SelectedElevationGridName");
				Uey9mJymtfU();
			}
		}
	}

	public ObservableCollection<AnalyticalStoryData> Stories
	{
		get
		{
			return ptb9cqJLRQ8;
		}
		set
		{
			ptb9cqJLRQ8 = value;
			OnPropertyChanged("Stories");
		}
	}

	public AnalyticalStoryData SelectedStory
	{
		get
		{
			return UAh9cgWn4g6;
		}
		set
		{
			if (UAh9cgWn4g6 != value)
			{
				UAh9cgWn4g6 = value;
				OnPropertyChanged("SelectedStory");
				ip19j393l97();
				Uey9mJymtfU();
				if (UAh9cgWn4g6 != null && UAh9cgWn4g6.Height > 0.0)
				{
					QuickWallHeight = Math.Round(UAh9cgWn4g6.Height * 1000.0, 0);
				}
				SDN9mD0GEjR();
			}
		}
	}

	public bool ShowGrids
	{
		get
		{
			return DCK9caVkY9P;
		}
		set
		{
			DCK9caVkY9P = value;
			OnPropertyChanged("ShowGrids");
			Uey9mJymtfU();
		}
	}

	public bool ShowNodes
	{
		get
		{
			return Ac29cKDqpBF;
		}
		set
		{
			Ac29cKDqpBF = value;
			OnPropertyChanged("ShowNodes");
			Uey9mJymtfU();
		}
	}

	public bool ShowColumns
	{
		get
		{
			return mef9cEAf1E7;
		}
		set
		{
			mef9cEAf1E7 = value;
			OnPropertyChanged("ShowColumns");
			Uey9mJymtfU();
		}
	}

	public bool ShowBeams
	{
		get
		{
			return EFn9c4brych;
		}
		set
		{
			EFn9c4brych = value;
			OnPropertyChanged("ShowBeams");
			Uey9mJymtfU();
		}
	}

	public bool ShowWalls
	{
		get
		{
			return stB9coBaeqx;
		}
		set
		{
			stB9coBaeqx = value;
			OnPropertyChanged("ShowWalls");
			Uey9mJymtfU();
		}
	}

	public bool ShowSlabs
	{
		get
		{
			return RQB9ckNHoY2;
		}
		set
		{
			RQB9ckNHoY2 = value;
			OnPropertyChanged("ShowSlabs");
			Uey9mJymtfU();
		}
	}

	public bool ShowLineLoads
	{
		get
		{
			return aRP9cAn7PQs;
		}
		set
		{
			aRP9cAn7PQs = value;
			OnPropertyChanged("ShowLineLoads");
			OnPropertyChanged("ShowLoads");
			OnPropertyChanged("ShowAnyLoad");
			ip19j393l97();
			Uey9mJymtfU();
		}
	}

	public bool ShowAreaLoads
	{
		get
		{
			return eqx9cFZ8a0G;
		}
		set
		{
			eqx9cFZ8a0G = value;
			OnPropertyChanged("ShowAreaLoads");
			OnPropertyChanged("ShowLoads");
			OnPropertyChanged("ShowAnyLoad");
			ip19j393l97();
			Uey9mJymtfU();
		}
	}

	public bool ShowLoads
	{
		get
		{
			if (ShowLineLoads)
			{
				return true;
			}
			return ShowAreaLoads;
		}
	}

	public bool ShowAnyLoad
	{
		get
		{
			if (!ShowLineLoads)
			{
				return ShowAreaLoads;
			}
			return true;
		}
	}

	public double LabelFontSize
	{
		get
		{
			return cBB9cYwGPVt;
		}
		set
		{
			if (Math.Abs(cBB9cYwGPVt - value) > 0.01)
			{
				cBB9cYwGPVt = value;
				OnPropertyChanged("LabelFontSize");
				Uey9mJymtfU();
			}
		}
	}

	public double LoadScale
	{
		get
		{
			return x4Z9cdRAGJD;
		}
		set
		{
			if (Math.Abs(x4Z9cdRAGJD - value) > 0.01)
			{
				x4Z9cdRAGJD = value;
				OnPropertyChanged("LoadScale");
				Uey9mJymtfU();
			}
		}
	}

	public double LineThickness
	{
		get
		{
			return nhO9cpk2fmg;
		}
		set
		{
			if (Math.Abs(nhO9cpk2fmg - value) > 0.01)
			{
				nhO9cpk2fmg = Math.Max(0.2, Math.Min(5.0, value));
				OnPropertyChanged("LineThickness");
				Uey9mJymtfU();
			}
		}
	}

	public double NodeSize
	{
		get
		{
			return p5O9ctwof3W;
		}
		set
		{
			if (Math.Abs(p5O9ctwof3W - value) > 0.01)
			{
				p5O9ctwof3W = Math.Max(1.0, Math.Min(15.0, value));
				OnPropertyChanged("NodeSize");
				Uey9mJymtfU();
			}
		}
	}

	public ObservableCollection<string> LoadCaseNames
	{
		get
		{
			return vFI9czkNg1y;
		}
		set
		{
			vFI9czkNg1y = value;
			OnPropertyChanged("LoadCaseNames");
		}
	}

	public string SelectedLoadCaseName
	{
		get
		{
			return tj69TVq2tnL;
		}
		set
		{
			if (tj69TVq2tnL != value)
			{
				tj69TVq2tnL = value;
				OnPropertyChanged("SelectedLoadCaseName");
				ip19j393l97();
				Uey9mJymtfU();
			}
		}
	}

	public string SelectedUnit
	{
		get
		{
			return aio9Tnro84u;
		}
		set
		{
			if (aio9Tnro84u != value)
			{
				aio9Tnro84u = value;
				OnPropertyChanged("SelectedUnit");
				dfO9jjQSpvn();
				ip19j393l97();
				Uey9mJymtfU();
			}
		}
	}

	public List<string> UnitOptions => new List<string> { "kN, m", "Tấn, m", "kg, m" };

	public bool ShowErrors
	{
		get
		{
			return atd9Tsybi2u;
		}
		set
		{
			atd9Tsybi2u = value;
			OnPropertyChanged("ShowErrors");
			Uey9mJymtfU();
		}
	}

	public bool ShowColumnSectionNames
	{
		get
		{
			return IPu9TH0VjgI;
		}
		set
		{
			IPu9TH0VjgI = value;
			OnPropertyChanged("ShowColumnSectionNames");
			Uey9mJymtfU();
		}
	}

	public bool ShowWallSectionNames
	{
		get
		{
			return vit9TUKhC3M;
		}
		set
		{
			vit9TUKhC3M = value;
			OnPropertyChanged("ShowWallSectionNames");
			Uey9mJymtfU();
		}
	}

	public bool ShowBeamSectionNames
	{
		get
		{
			return A3O9TLMBcNt;
		}
		set
		{
			A3O9TLMBcNt = value;
			OnPropertyChanged("ShowBeamSectionNames");
			Uey9mJymtfU();
		}
	}

	public bool ShowSlabSectionNames
	{
		get
		{
			return XSu9TCKyCEa;
		}
		set
		{
			XSu9TCKyCEa = value;
			OnPropertyChanged("ShowSlabSectionNames");
			Uey9mJymtfU();
		}
	}

	public bool ShowLoadValues
	{
		get
		{
			return yyB9TiJZowM;
		}
		set
		{
			if (yyB9TiJZowM != value)
			{
				yyB9TiJZowM = value;
				if (value && ccS9TewQASS)
				{
					ccS9TewQASS = false;
					OnPropertyChanged("ShowWallThickness");
				}
				OnPropertyChanged("ShowLoadValues");
				Uey9mJymtfU();
			}
		}
	}

	public bool ShowWallThickness
	{
		get
		{
			return ccS9TewQASS;
		}
		set
		{
			if (ccS9TewQASS != value)
			{
				ccS9TewQASS = value;
				if (value && yyB9TiJZowM)
				{
					yyB9TiJZowM = false;
					OnPropertyChanged("ShowLoadValues");
				}
				OnPropertyChanged("ShowWallThickness");
				Uey9mJymtfU();
			}
		}
	}

	public bool ShowLoadDiagram
	{
		get
		{
			return wiC9Tl9NklK;
		}
		set
		{
			if (wiC9Tl9NklK != value)
			{
				wiC9Tl9NklK = value;
				OnPropertyChanged("ShowLoadDiagram");
				Uey9mJymtfU();
			}
		}
	}

	public double ToleranceMm
	{
		get
		{
			return VCt9TMV4QhN;
		}
		set
		{
			VCt9TMV4QhN = value;
			OnPropertyChanged("ToleranceMm");
		}
	}

	public bool IsCheckDuplicateEnabled
	{
		get
		{
			return CRr9T9EeJU2;
		}
		set
		{
			CRr9T9EeJU2 = value;
			OnPropertyChanged("IsCheckDuplicateEnabled");
		}
	}

	public bool IsCheckNodeDisconnectionEnabled
	{
		get
		{
			return bea9TxG03GR;
		}
		set
		{
			bea9TxG03GR = value;
			OnPropertyChanged("IsCheckNodeDisconnectionEnabled");
		}
	}

	public bool IsCheckSlabCornerDeviationEnabled
	{
		get
		{
			return XdL9TmDUygo;
		}
		set
		{
			XdL9TmDUygo = value;
			OnPropertyChanged("IsCheckSlabCornerDeviationEnabled");
		}
	}

	public bool IsCheckOrthogonalDeviationEnabled
	{
		get
		{
			return jbS9TjhiI9L;
		}
		set
		{
			jbS9TjhiI9L = value;
			OnPropertyChanged("IsCheckOrthogonalDeviationEnabled");
		}
	}

	public string StatusText
	{
		get
		{
			return yJM9TNDlGw8;
		}
		set
		{
			yJM9TNDlGw8 = value;
			OnPropertyChanged("StatusText");
		}
	}

	public bool UpdatePhysicalModel
	{
		get
		{
			return eql9TcbjiEA;
		}
		set
		{
			eql9TcbjiEA = value;
			OnPropertyChanged("UpdatePhysicalModel");
		}
	}

	public ObservableCollection<AnalyticalGridData> Grids
	{
		get
		{
			return sOW9TThW4jq;
		}
		set
		{
			sOW9TThW4jq = value;
			OnPropertyChanged("Grids");
		}
	}

	public ObservableCollection<AnalyticalFrameData> Columns
	{
		get
		{
			return AnF9T3ajg1J;
		}
		set
		{
			AnF9T3ajg1J = value;
			OnPropertyChanged("Columns");
		}
	}

	public ObservableCollection<AnalyticalFrameData> Beams
	{
		get
		{
			return CgK9TZhywv3;
		}
		set
		{
			CgK9TZhywv3 = value;
			OnPropertyChanged("Beams");
		}
	}

	public ObservableCollection<AnalyticalAreaData> Slabs
	{
		get
		{
			return VNN9TPqWQug;
		}
		set
		{
			VNN9TPqWQug = value;
			OnPropertyChanged("Slabs");
		}
	}

	public ObservableCollection<AnalyticalAreaData> Walls
	{
		get
		{
			return S3u9TRm5V2m;
		}
		set
		{
			S3u9TRm5V2m = value;
			OnPropertyChanged("Walls");
		}
	}

	public ObservableCollection<RevitLinkInstance> AvailableLinks
	{
		[CompilerGenerated]
		get
		{
			return kW19TJvNNTt;
		}
		[CompilerGenerated]
		set
		{
			kW19TJvNNTt = value;
		}
	}

	public ObservableCollection<WallTypeLoadConfig> WallTypeConfigs
	{
		[CompilerGenerated]
		get
		{
			return znn9TD6DGc6;
		}
		[CompilerGenerated]
		set
		{
			znn9TD6DGc6 = value;
		}
	}

	public WallTypeLoadConfig SelectedWallTypeConfig
	{
		get
		{
			return qlO9TbXdVUS;
		}
		set
		{
			if (qlO9TbXdVUS == value)
			{
				return;
			}
			qlO9TbXdVUS = value;
			OnPropertyChanged("SelectedWallTypeConfig");
			if (value != null)
			{
				bool flag = eFI9jF28Rnw(value.WallTypeName);
				int num;
				if (value.Thickness < 150.0)
				{
					num = ((!flag) ? 2 : 3);
				}
				else
				{
					num = (flag ? 1 : 0);
				}
				if (!(value.Thickness <= 0.0) && p4v9c0cV1ej != num)
				{
					p4v9c0cV1ej = num;
					OnPropertyChanged("SelectedBatchWallTypeIndex");
				}
				if (value.MappedAreaLoad > 0.0)
				{
					double num2 = ((!flag) ? 1.0 : wQ09jYSy3Oo());
					double num3 = Math.Round(value.MappedAreaLoad * (value.DefaultHeight / 1000.0) * num2, 2);
					if (!(num3 <= 0.0))
					{
						ManualSimulatedLoadValue = num3;
					}
				}
			}
			OnPropertyChanged("BatchWallTypePreview");
		}
	}

	public double ManualSimulatedLoadValue
	{
		get
		{
			return aSM9TvDBsVP;
		}
		set
		{
			if (Math.Abs(aSM9TvDBsVP - value) > 0.001)
			{
				aSM9TvDBsVP = value;
				fov9TBq3M2d = value.ToString("0.##", CultureInfo.InvariantCulture);
				OnPropertyChanged("ManualSimulatedLoadValue");
				OnPropertyChanged("ManualSimulatedLoadText");
			}
		}
	}

	public string ManualSimulatedLoadText
	{
		get
		{
			return fov9TBq3M2d;
		}
		set
		{
			if (!(fov9TBq3M2d != value))
			{
				return;
			}
			fov9TBq3M2d = value;
			OnPropertyChanged("ManualSimulatedLoadText");
			object obj;
			if (value != null)
			{
				obj = value.Trim().Replace(',', '.');
				if (obj != null)
				{
					goto IL_003c;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_003c;
			IL_003c:
			if (double.TryParse((string?)obj, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				aSM9TvDBsVP = result;
				OnPropertyChanged("ManualSimulatedLoadValue");
			}
		}
	}

	public ObservableCollection<AnalyticalLoadData> SimulatedLoads
	{
		[CompilerGenerated]
		get
		{
			return aBV9TGdnmpp;
		}
		[CompilerGenerated]
		set
		{
			aBV9TGdnmpp = value;
		}
	}

	public ObservableCollection<CadLinkItem> AvailableCadLinks
	{
		[CompilerGenerated]
		get
		{
			return wEd9TwqeT6w;
		}
		[CompilerGenerated]
		set
		{
			wEd9TwqeT6w = value;
		}
	}

	public CadLinkItem SelectedCadLink
	{
		get
		{
			return dmm9TQ30sLJ;
		}
		set
		{
			dmm9TQ30sLJ = value;
			OnPropertyChanged("SelectedCadLink");
		}
	}

	public bool IsSingleCenterlineMode
	{
		get
		{
			return ew99T6SgEPs;
		}
		set
		{
			ew99T6SgEPs = value;
			OnPropertyChanged("IsSingleCenterlineMode");
		}
	}

	public double SingleCenterlineThicknessMm
	{
		get
		{
			return VEk9TrIR2EE;
		}
		set
		{
			VEk9TrIR2EE = value;
			OnPropertyChanged("SingleCenterlineThicknessMm");
		}
	}

	public RevitLinkInstance SelectedLink
	{
		get
		{
			return WNb9TXkEv1d;
		}
		set
		{
			WNb9TXkEv1d = value;
			OnPropertyChanged("SelectedLink");
		}
	}

	public double MaxExtensionDistance
	{
		get
		{
			return D589T0LIhgN;
		}
		set
		{
			D589T0LIhgN = value;
			OnPropertyChanged("MaxExtensionDistance");
		}
	}

	public double RemapDistanceThreshold
	{
		get
		{
			return YbJ9T2cZwtN;
		}
		set
		{
			YbJ9T2cZwtN = value;
			OnPropertyChanged("RemapDistanceThreshold");
		}
	}

	public double GlobalDoorCoefficient
	{
		get
		{
			return TPQ9TfeSnfQ;
		}
		set
		{
			TPQ9TfeSnfQ = value;
			OnPropertyChanged("GlobalDoorCoefficient");
			foreach (WallOnBeamItem wN9DnkZOZAD in QPX9Th9R3oF)
			{
				bool flag = (wN9DnkZOZAD.OpeningsBBox != null && wN9DnkZOZAD.OpeningsBBox.Count > 0) || eFI9jF28Rnw(wN9DnkZOZAD.WallTypeName);
				wN9DnkZOZAD.DoorCoefficient = ((!flag) ? 1.0 : value);
				WallTypeLoadConfig iCLZ2Z9vBhPGQpeMINk7 = WallTypeConfigs?.FirstOrDefault((WallTypeLoadConfig w) => w.WallTypeName == wN9DnkZOZAD.WallTypeName);
				wN9DnkZOZAD.LineLoad = ((iCLZ2Z9vBhPGQpeMINk7 != null && !iCLZ2Z9vBhPGQpeMINk7.IsChecked) ? 0.0 : Math.Round(wN9DnkZOZAD.BaseLineLoad * wN9DnkZOZAD.DoorCoefficient, 2));
			}
			PrV9jKxrklj();
			OnPropertyChanged("BatchWallTypePreview");
		}
	}

	public bool IsSkipBaseLoad
	{
		get
		{
			return ejc9TI05box;
		}
		set
		{
			ejc9TI05box = value;
			OnPropertyChanged("IsSkipBaseLoad");
		}
	}

	public double SkipBaseElevationMm
	{
		get
		{
			return KpF9TydwOQR;
		}
		set
		{
			KpF9TydwOQR = value;
			OnPropertyChanged("SkipBaseElevationMm");
		}
	}

	public string ScanRangeOption
	{
		get
		{
			return g959TS7bpxJ;
		}
		set
		{
			g959TS7bpxJ = value;
			OnPropertyChanged("ScanRangeOption");
		}
	}

	public string LinkScanStatus
	{
		get
		{
			return C3I9TWuI5x4;
		}
		set
		{
			C3I9TWuI5x4 = value;
			OnPropertyChanged("LinkScanStatus");
		}
	}

	public ObservableCollection<AnalyticalLoadData> Loads
	{
		get
		{
			return y1m9T8JW5Eo;
		}
		set
		{
			y1m9T8JW5Eo = value;
			OnPropertyChanged("Loads");
		}
	}

	public ObservableCollection<LoadCaseDefinition> LoadCases
	{
		get
		{
			return fqG9T56A875;
		}
		set
		{
			fqG9T56A875 = value;
			OnPropertyChanged("LoadCases");
		}
	}

	public ObservableCollection<LoadComboSummary> LoadCombos
	{
		get
		{
			return jGX9TuxKdX3;
		}
		set
		{
			jGX9TuxKdX3 = value;
			OnPropertyChanged("LoadCombos");
		}
	}

	public ObservableCollection<AnalyticalModelError> ModelErrors
	{
		get
		{
			return tXU9T1fcOi4;
		}
		set
		{
			tXU9T1fcOi4 = value;
			OnPropertyChanged("ModelErrors");
		}
	}

	public List<object> SelectedElementsList
	{
		get
		{
			return Vuc9T7X2O0w;
		}
		set
		{
			Vuc9T7X2O0w = value ?? new List<object>();
			OnPropertyChanged("SelectedElementsList");
			object obj = Vuc9T7X2O0w.LastOrDefault();
			if (LyC9TOsH9bg != obj)
			{
				LyC9TOsH9bg = obj;
				OnPropertyChanged("SelectedElement");
				if (obj != null)
				{
					q4y9Tq6hAZv = null;
					OnPropertyChanged("SelectedLoad");
				}
			}
			Uey9mJymtfU();
			piq9mXZ8iiK();
		}
	}

	public object SelectedElement
	{
		get
		{
			return LyC9TOsH9bg;
		}
		set
		{
			if (LyC9TOsH9bg == value)
			{
				return;
			}
			LyC9TOsH9bg = value;
			OnPropertyChanged("SelectedElement");
			if (value != null)
			{
				q4y9Tq6hAZv = null;
				OnPropertyChanged("SelectedLoad");
				if (Vuc9T7X2O0w.Count != 1 || Vuc9T7X2O0w[0] != value)
				{
					Vuc9T7X2O0w.Clear();
					Vuc9T7X2O0w.Add(value);
					OnPropertyChanged("SelectedElementsList");
				}
			}
			else
			{
				Vuc9T7X2O0w.Clear();
				OnPropertyChanged("SelectedElementsList");
			}
			Uey9mJymtfU();
			if (value is AnalyticalElementData analyticalElementData2)
			{
				GHv93NPhRKS = analyticalElementData2.RevitId;
				FLT9m2cXlgm(AnalyticalManagerRequestId.SelectElements);
			}
			piq9mXZ8iiK();
		}
	}

	public AnalyticalLoadData SelectedLoad
	{
		get
		{
			return q4y9Tq6hAZv;
		}
		set
		{
			if (q4y9Tq6hAZv != value)
			{
				q4y9Tq6hAZv = value;
				OnPropertyChanged("SelectedLoad");
				if (value != null)
				{
					LyC9TOsH9bg = null;
					OnPropertyChanged("SelectedElement");
					Uey9mJymtfU();
				}
				piq9mXZ8iiK();
			}
		}
	}

	public List<AnalyticalLoadData> SelectedLoadsList
	{
		[CompilerGenerated]
		get
		{
			return PWF9TgnCKs5;
		}
	}

	public string PropRevitId
	{
		get
		{
			return jVw9TK1Z4Tx;
		}
		set
		{
			jVw9TK1Z4Tx = value;
			OnPropertyChanged("PropRevitId");
		}
	}

	public string PropElementType
	{
		get
		{
			return XdZ9TE8r92C;
		}
		set
		{
			XdZ9TE8r92C = value;
			OnPropertyChanged("PropElementType");
		}
	}

	public string PropLevel
	{
		get
		{
			return CGR9T4PvceU;
		}
		set
		{
			CGR9T4PvceU = value;
			OnPropertyChanged("PropLevel");
		}
	}

	public string PropCurrentSection
	{
		get
		{
			return Jr39ToxvJUK;
		}
		set
		{
			Jr39ToxvJUK = value;
			OnPropertyChanged("PropCurrentSection");
		}
	}

	public SectionOption PropSelectedNewSection
	{
		get
		{
			return nlD9Tkq3XoE;
		}
		set
		{
			nlD9Tkq3XoE = value;
			OnPropertyChanged("PropSelectedNewSection");
		}
	}

	public string PropLoadValue1
	{
		get
		{
			return Lt19TAG64Qg;
		}
		set
		{
			Lt19TAG64Qg = value;
			OnPropertyChanged("PropLoadValue1");
			Uey9mJymtfU();
		}
	}

	public string PropLoadValue2
	{
		get
		{
			return FwS9TFsl6a5;
		}
		set
		{
			FwS9TFsl6a5 = value;
			OnPropertyChanged("PropLoadValue2");
			Uey9mJymtfU();
		}
	}

	public bool IsRevit2024OrNewer
	{
		get
		{
			return PeW9TYQxM4l;
		}
		set
		{
			PeW9TYQxM4l = value;
			OnPropertyChanged("IsRevit2024OrNewer");
		}
	}

	public bool IsPartialLoad
	{
		get
		{
			return Gey9TdCppX6;
		}
		set
		{
			if (!value || PeW9TYQxM4l)
			{
				Gey9TdCppX6 = value;
				OnPropertyChanged("IsPartialLoad");
				Uey9mJymtfU();
			}
		}
	}

	public string NewLoadStartOffset
	{
		get
		{
			return e5b9Tp0Hia9;
		}
		set
		{
			e5b9Tp0Hia9 = value;
			OnPropertyChanged("NewLoadStartOffset");
			Uey9mJymtfU();
		}
	}

	public string NewLoadLength
	{
		get
		{
			return oT69Tto4ddS;
		}
		set
		{
			oT69Tto4ddS = value;
			OnPropertyChanged("NewLoadLength");
			Uey9mJymtfU();
		}
	}

	public ObservableCollection<AnalyticalWallLoadConfig> QuickWallConfigs
	{
		get
		{
			return iAD9TzBgoWf;
		}
		set
		{
			iAD9TzBgoWf = value;
			OnPropertyChanged("QuickWallConfigs");
		}
	}

	public AnalyticalWallLoadConfig SelectedQuickWallConfig
	{
		get
		{
			return VSN93V5oOR6;
		}
		set
		{
			VSN93V5oOR6 = value;
			OnPropertyChanged("SelectedQuickWallConfig");
			CkB9mhTqcZY();
		}
	}

	public double QuickWallHeight
	{
		get
		{
			return hBN93ncbpnf;
		}
		set
		{
			hBN93ncbpnf = value;
			OnPropertyChanged("QuickWallHeight");
			OnPropertyChanged("QuickWallEffectiveHeight");
			OnPropertyChanged("BatchWallTypePreview");
			CkB9mhTqcZY();
		}
	}

	public double QuickWallBeamSubHeight
	{
		get
		{
			return t0H93sT2EbZ;
		}
		set
		{
			t0H93sT2EbZ = value;
			OnPropertyChanged("QuickWallBeamSubHeight");
			OnPropertyChanged("QuickWallEffectiveHeight");
			OnPropertyChanged("BatchWallTypePreview");
			CkB9mhTqcZY();
		}
	}

	public double QuickWallEffectiveHeight => Math.Max(0.0, QuickWallHeight - QuickWallBeamSubHeight);

	public double QuickDoorCoef
	{
		get
		{
			return s3T93Ht3SO4;
		}
		set
		{
			s3T93Ht3SO4 = value;
			OnPropertyChanged("QuickDoorCoef");
			CkB9mhTqcZY();
		}
	}

	public double CalculatedWallLoadValue
	{
		get
		{
			if (SelectedQuickWallConfig == null)
			{
				return 0.0;
			}
			double areaLoadTC = SelectedQuickWallConfig.GetAreaLoadTC();
			double num = (QuickWallHeight - QuickWallBeamSubHeight) / 1000.0;
			if (num < 0.0)
			{
				num = 0.0;
			}
			return Math.Round(areaLoadTC * num * QuickDoorCoef, 2);
		}
	}

	public ObservableCollection<DeadLoadConfig> QuickFloorConfigs
	{
		get
		{
			return HxT93Ujtm95;
		}
		set
		{
			HxT93Ujtm95 = value;
			OnPropertyChanged("QuickFloorConfigs");
		}
	}

	public DeadLoadConfig SelectedQuickFloorConfig
	{
		get
		{
			return sjM93LTwxsG;
		}
		set
		{
			if (sjM93LTwxsG != value)
			{
				sjM93LTwxsG = value;
				OnPropertyChanged("SelectedQuickFloorConfig");
				OnPropertyChanged("QuickFloorDeadLoadValue");
				OnPropertyChanged("QuickFloorLiveLoadValue");
				Xbb9mwlgBCM();
			}
		}
	}

	public string QuickFloorLoadComponent
	{
		get
		{
			return nlm93CRbjld;
		}
		set
		{
			if (nlm93CRbjld != value)
			{
				nlm93CRbjld = value;
				OnPropertyChanged("QuickFloorLoadComponent");
				string text = ((!nlm93CRbjld.EndsWith("TT")) ? "TC" : "TT");
				if (HOt93lVy8Ow != text)
				{
					HOt93lVy8Ow = text;
					OnPropertyChanged("QuickFloorValueType");
				}
				OnPropertyChanged("QuickFloorDeadLoadValue");
				OnPropertyChanged("QuickFloorLiveLoadValue");
				Xbb9mwlgBCM();
			}
		}
	}

	public LoadCaseDefinition SelectedQuickFloorDeadLoadCase
	{
		get
		{
			return fSk93im7fBf;
		}
		set
		{
			fSk93im7fBf = value;
			OnPropertyChanged("SelectedQuickFloorDeadLoadCase");
		}
	}

	public LoadCaseDefinition SelectedQuickFloorLiveLoadCase
	{
		get
		{
			return Vx793e1W6Q1;
		}
		set
		{
			Vx793e1W6Q1 = value;
			OnPropertyChanged("SelectedQuickFloorLiveLoadCase");
		}
	}

	public string QuickFloorValueType
	{
		get
		{
			return HOt93lVy8Ow;
		}
		set
		{
			if (HOt93lVy8Ow != value)
			{
				HOt93lVy8Ow = value;
				OnPropertyChanged("QuickFloorValueType");
				string text = ((!(HOt93lVy8Ow == "TT")) ? "TC" : "TT");
				string text2 = nlm93CRbjld.Substring(0, nlm93CRbjld.Length - 2) + text;
				if (nlm93CRbjld != text2)
				{
					nlm93CRbjld = text2;
					OnPropertyChanged("QuickFloorLoadComponent");
				}
				OnPropertyChanged("QuickFloorDeadLoadValue");
				OnPropertyChanged("QuickFloorLiveLoadValue");
				Xbb9mwlgBCM();
			}
		}
	}

	public double QuickFloorDeadLoadValue
	{
		get
		{
			if (SelectedQuickFloorConfig != null)
			{
				return Math.Round((!(QuickFloorValueType == "TT")) ? SelectedQuickFloorConfig.TongTinhTaiTC : SelectedQuickFloorConfig.TongTinhTaiTT, 3);
			}
			return 0.0;
		}
	}

	public double QuickFloorLiveLoadValue
	{
		get
		{
			if (SelectedQuickFloorConfig != null)
			{
				return Math.Round((QuickFloorValueType == "TT") ? SelectedQuickFloorConfig.TongHoatTaiTT : SelectedQuickFloorConfig.TongHoatTaiTC, 3);
			}
			return 0.0;
		}
	}

	public ObservableCollection<SectionOption> PropAvailableSections
	{
		get
		{
			return cKt93MWmFpq;
		}
		set
		{
			cKt93MWmFpq = value;
			OnPropertyChanged("PropAvailableSections");
		}
	}

	public bool IsBeamOrSlabSelected
	{
		get
		{
			return bYQ939Bb6rR;
		}
		set
		{
			bYQ939Bb6rR = value;
			OnPropertyChanged("IsBeamOrSlabSelected");
		}
	}

	public bool IsSlabSelected
	{
		get
		{
			return qEw93xFcqyM;
		}
		set
		{
			qEw93xFcqyM = value;
			OnPropertyChanged("IsSlabSelected");
		}
	}

	public LoadCaseDefinition SelectedNewLoadCase
	{
		get
		{
			return eGd93m8ZlsC;
		}
		set
		{
			eGd93m8ZlsC = value;
			OnPropertyChanged("SelectedNewLoadCase");
		}
	}

	public bool IsPropElementSelected => SelectedElementsList.Count > 0;

	public bool IsPropLoadSelected => SelectedLoad != null;

	public bool IsPropNoneSelected
	{
		get
		{
			if (SelectedElementsList.Count == 0)
			{
				return SelectedLoad == null;
			}
			return false;
		}
	}

	public AnalyticalModelError SelectedError
	{
		get
		{
			return rrC93jUcqeV;
		}
		set
		{
			if (rrC93jUcqeV != value)
			{
				rrC93jUcqeV = value;
				OnPropertyChanged("SelectedError");
				Uey9mJymtfU();
				if (value != null && value.RelatedRevitIds.Count > 0)
				{
					GHv93NPhRKS = value.RelatedRevitIds.First();
					FLT9m2cXlgm(AnalyticalManagerRequestId.SelectElements);
				}
			}
		}
	}

	public XYZ DrawBeamStartPt
	{
		[CompilerGenerated]
		get
		{
			return SqG93DeAKXT;
		}
		[CompilerGenerated]
		set
		{
			SqG93DeAKXT = value;
		}
	}

	public XYZ DrawBeamEndPt
	{
		[CompilerGenerated]
		get
		{
			return Ajw93bx4vdP;
		}
		[CompilerGenerated]
		set
		{
			Ajw93bx4vdP = value;
		}
	}

	public int DrawBeamSectionId
	{
		[CompilerGenerated]
		get
		{
			return jGK93vkFOX2;
		}
		[CompilerGenerated]
		set
		{
			jGK93vkFOX2 = value;
		}
	}

	public int DrawBeamMaterialId
	{
		[CompilerGenerated]
		get
		{
			return j9T93BjN1Pb;
		}
		[CompilerGenerated]
		set
		{
			j9T93BjN1Pb = value;
		}
	}

	public List<XYZ> DrawPanelPoints
	{
		[CompilerGenerated]
		get
		{
			return cHN93G8tS1k;
		}
		[CompilerGenerated]
		set
		{
			cHN93G8tS1k = value;
		}
	}

	public double DrawPanelThickness
	{
		[CompilerGenerated]
		get
		{
			return vJi93hHVAUK;
		}
		[CompilerGenerated]
		set
		{
			vJi93hHVAUK = value;
		}
	}

	public int DrawPanelMaterialId
	{
		[CompilerGenerated]
		get
		{
			return wME93wAXk2n;
		}
		[CompilerGenerated]
		set
		{
			wME93wAXk2n = value;
		}
	}

	public int ShiftBeamRevitId
	{
		[CompilerGenerated]
		get
		{
			return AeK93QgGEDT;
		}
		[CompilerGenerated]
		set
		{
			AeK93QgGEDT = value;
		}
	}

	public double ShiftBeamDx
	{
		[CompilerGenerated]
		get
		{
			return YJv93646eqq;
		}
		[CompilerGenerated]
		set
		{
			YJv93646eqq = value;
		}
	}

	public double ShiftBeamDy
	{
		[CompilerGenerated]
		get
		{
			return fs693rBMgQF;
		}
		[CompilerGenerated]
		set
		{
			fs693rBMgQF = value;
		}
	}

	public XYZ DrawVirtualBeamStartPt
	{
		[CompilerGenerated]
		get
		{
			return nck93XnFlVB;
		}
		[CompilerGenerated]
		set
		{
			nck93XnFlVB = value;
		}
	}

	public XYZ DrawVirtualBeamEndPt
	{
		[CompilerGenerated]
		get
		{
			return WCZ930rxgvW;
		}
		[CompilerGenerated]
		set
		{
			WCZ930rxgvW = value;
		}
	}

	public double DrawVirtualBeamLoadValue
	{
		[CompilerGenerated]
		get
		{
			return GQe932RMrU3;
		}
		[CompilerGenerated]
		set
		{
			GQe932RMrU3 = value;
		}
	}

	public string BatchWallTypePreview
	{
		get
		{
			try
			{
				int selectedBatchWallTypeIndex = SelectedBatchWallTypeIndex;
				double num = VhM9NiYYeuP();
				double num2 = wQ09jYSy3Oo();
				if (selectedBatchWallTypeIndex == 4)
				{
					return $"Giữ độ dày từng đoạn, tải lấy theo bảng × hệ số cửa {num2:0.##}";
				}
				if (selectedBatchWallTypeIndex != 5)
				{
					if (selectedBatchWallTypeIndex != 6)
					{
						bool flag = selectedBatchWallTypeIndex == 1 || selectedBatchWallTypeIndex == 3;
						double double_ = ((selectedBatchWallTypeIndex > 1) ? 100 : 200);
						WallTypeLoadConfig iCLZ2Z9vBhPGQpeMINk7 = Oe59jzHF7Th(double_, flag) ?? Oe59jzHF7Th(double_, !flag);
						double num3 = GVC9NnY0PwB(double_, flag);
						double num4 = ((!flag) ? 1.0 : num2);
						double value = Math.Round(num3 * num * num4, 2);
						string value2;
						if (iCLZ2Z9vBhPGQpeMINk7 != null)
						{
							value2 = $"theo bảng: {((!string.IsNullOrEmpty(iCLZ2Z9vBhPGQpeMINk7.MatchedConfigName)) ? iCLZ2Z9vBhPGQpeMINk7.MatchedConfigName : iCLZ2Z9vBhPGQpeMINk7.WallTypeName)} ({iCLZ2Z9vBhPGQpeMINk7.Thickness:0}mm)";
						}
						else
						{
							AnalyticalWallLoadConfig analyticalWallLoadConfig = Kkv9jpwKvyJ(double_, bool_30: true);
							value2 = ((analyticalWallLoadConfig == null) ? "mặc định" : ("theo cấu tạo: " + analyticalWallLoadConfig.TenCauTao));
						}
						string value3 = (flag ? $" × {num4:0.##}" : "");
						return $"= {num3:0.00} kN/m² × {num:0.00} m{value3} = {value:0.00} kN/m  ({value2})";
					}
					return "Lan can kính: cấu tạo kính × 1.1 m (mặc định 0.8 kN/m)";
				}
				return "Tường ban công: cấu tạo ban công/lan can × cao 1.1 m";
			}
			catch
			{
				return "";
			}
		}
	}

	public event EventHandler DrawRequested
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = dX49NAANu07;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref dX49NAANu07, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = dX49NAANu07;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref dX49NAANu07, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler RequestPickBeamForAlign
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = Rvj9NFotHV4;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Rvj9NFotHV4, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = Rvj9NFotHV4;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Rvj9NFotHV4, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler RequestPickSlabEdgeForAlign
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = Ax09NYmPwBu;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Ax09NYmPwBu, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = Ax09NYmPwBu;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Ax09NYmPwBu, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler RequestDrawVirtualBeam
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = Cs79NdNp4t4;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Cs79NdNp4t4, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = Cs79NdNp4t4;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Cs79NdNp4t4, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler RequestPickBeamAddLoad
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = vBo9Np5XMmT;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref vBo9Np5XMmT, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = vBo9Np5XMmT;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref vBo9Np5XMmT, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler RequestPickSlabEdgeAddLoad
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = Dms9Nt9jfqQ;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Dms9Nt9jfqQ, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = Dms9Nt9jfqQ;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Dms9Nt9jfqQ, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler RequestCanvasSelectMode
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = Cac9cudClWM;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Cac9cudClWM, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = Cac9cudClWM;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Cac9cudClWM, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public AnalyticalModelManagerViewModel(UIDocument uidocument_1)
	{
		IqB9NyeCCGm = uidocument_1 ?? throw new System.ArgumentNullException("uiDoc");
		ssn9NSopYN4 = uidocument_1.Document;
		if (int.TryParse(ssn9NSopYN4.Application.VersionNumber, out var result))
		{
			PeW9TYQxM4l = result >= 2024;
		}
		aXZ9N8bEZkD = new AnalyticalModelManagerHandler(this);
		lT79N5dji9R = ExternalEvent.Create(aXZ9N8bEZkD);
		jWO9NzLPbEj = new RelayCommand(KY99mfgPTIx);
		z9F9cVXB8oB = new RelayCommand(Ysk9mIDELeI);
		Yph9cnuy5c3 = new RelayCommand(lR89my0bCEw);
		LAm9csbFSo3 = new RelayCommand(HdH9mS5gETT);
		RIs9cHbVGbA = new RelayCommand(vxf9mWUAYS8);
		nLC9cUyPy3c = new RelayCommand(zNm9m8Z7wLK);
		Gfk9cLD7qAf = new RelayCommand(Brl9m55NPDW);
		sSG9cCdPmXX = new RelayCommand(Awl9muETYBK);
		zHW9ciGHIt9 = new RelayCommand(fZG9m1uOFL8);
		qUn9ceou20E = new RelayCommand(tBr9m7yhgJQ);
		aLL9clauplG = new RelayCommand(RWa9mOilkIB);
		QCE9cMccyfI = new RelayCommand(joU9mqP0Wrh);
		bIa9c9vw6n6 = new RelayCommand(n2S9mE6Oddy);
		tRR9cxGytgn = new RelayCommand(Vu89m442CTS);
		uEg9cmLnUkn = new RelayCommand(Jxk9m69AkBN);
		ufG9cjmP3V6 = new RelayCommand(LsA9mrhQSQP);
		Djx9cNb5Ji6 = new RelayCommand(vna9mgkkYvN);
		Rtx9ccSR9Ux = new RelayCommand(Sa29jGxL5Ub);
		yTr9cT6K0Yi = new RelayCommand(puK9jhlSnRY);
		nq99c35VmBy = new RelayCommand(Gbj9jfvTkeX);
		tNu9cZiHr30 = new RelayCommand(W839jIgqcgp);
		xPO9cJu4LK6 = new RelayCommand(nru9jyxabMM);
		ujc9cDCZGHE = new RelayCommand(uSJ9jSYjrkK);
		yc29cPes8BG = PickBeamAddLoadCommand;
		zdJ9cRGNyk0 = PickSlabEdgeAddLoadCommand;
		kKi9cb6efqu = new RelayCommand(k7h9jW27jyW);
		EgU9cvCBnsn = new RelayCommand(BT69j8iTugG);
		eci9cBOiWBE = new RelayCommand(jhB9j7D5VMZ);
		vj49cG8rLOG = new RelayCommand(ytc9jqdqAML);
		Gdi9chWoXup = new RelayCommand(Vrf9jaOomaY);
		mZS9cwDwtSp = new RelayCommand(Lxh9NecMKwG);
		AOY9cQSt2V9 = new RelayCommand(NyP9Nldtu7m);
		lvP9c6eN3c8 = new RelayCommand(Orv9NMaFrtQ);
		dr99crbGTZW = new RelayCommand(CQG9ma5u7Jd);
		GWF9cXqjtSg = new RelayCommand(VTJ9mK0Yw93);
		w6y9c1ool4B = 0;
		DCK9caVkY9P = true;
		mef9cEAf1E7 = true;
		EFn9c4brych = true;
		stB9coBaeqx = true;
		RQB9ckNHoY2 = true;
		aRP9cAn7PQs = false;
		eqx9cFZ8a0G = false;
		wiC9Tl9NklK = true;
		atd9Tsybi2u = true;
		IPu9TH0VjgI = false;
		vit9TUKhC3M = false;
		A3O9TLMBcNt = false;
		XSu9TCKyCEa = false;
		yyB9TiJZowM = true;
		ccS9TewQASS = false;
		VCt9TMV4QhN = 100.0;
		yJM9TNDlGw8 = "Sẵn sàng. Nhấn 'Tải Lại' để bắt đầu đọc dữ liệu.";
		try
		{
			List<AnalyticalWallLoadConfig> list = AnalyticalWallLoadConfig.LoadAllConfigs();
			iAD9TzBgoWf = new ObservableCollection<AnalyticalWallLoadConfig>(list);
			if (iAD9TzBgoWf.Any())
			{
				VSN93V5oOR6 = iAD9TzBgoWf.First();
			}
		}
		catch
		{
		}
		try
		{
			List<DeadLoadConfig> list2 = DeadLoadConfig.cHojNRlnJLg();
			HxT93Ujtm95 = new ObservableCollection<DeadLoadConfig>(list2);
			if (HxT93Ujtm95.Any())
			{
				sjM93LTwxsG = HxT93Ujtm95.First();
			}
		}
		catch
		{
		}
		KY99mfgPTIx(null);
	}

	private void Uey9mJymtfU()
	{
		dX49NAANu07?.Invoke(this, EventArgs.Empty);
	}

	private void SDN9mD0GEjR()
	{
		if (Beams != null && Beams.Count > 0)
		{
			List<AnalyticalFrameData> list = Beams.Where((AnalyticalFrameData b) => b.Height > 0.05).ToList();
			if (list.Count > 0)
			{
				double num = (from b in list
					group b by Math.Round(b.Height * 1000.0, 0) into g
					orderby g.Count() descending
					select g.Key).FirstOrDefault();
				if (num > 50.0)
				{
					QuickWallBeamSubHeight = num;
					return;
				}
			}
		}
		if (!(QuickWallBeamSubHeight > 0.0))
		{
			QuickWallBeamSubHeight = 400.0;
		}
	}

	public void F1i9mbLnX52(AnalyticalLoadData analyticalLoadData_1, bool bool_30)
	{
		if (analyticalLoadData_1 == null)
		{
			return;
		}
		if (!bool_30)
		{
			SelectedLoadsList.Clear();
			SelectedLoadsList.Add(analyticalLoadData_1);
			SelectedLoad = analyticalLoadData_1;
		}
		else
		{
			AnalyticalLoadData analyticalLoadData = SelectedLoadsList.FirstOrDefault((AnalyticalLoadData l) => l.RevitLoadId == analyticalLoadData_1.RevitLoadId);
			if (analyticalLoadData == null)
			{
				SelectedLoadsList.Add(analyticalLoadData_1);
			}
			else
			{
				SelectedLoadsList.Remove(analyticalLoadData);
			}
			SelectedLoad = SelectedLoadsList.LastOrDefault();
		}
		OnPropertyChanged("SelectedLoadsList");
		OnPropertyChanged("IsPropLoadSelected");
	}

	public void FnA9mvFUjOF()
	{
		SelectedLoadsList.Clear();
		SelectedLoad = null;
		OnPropertyChanged("SelectedLoadsList");
		OnPropertyChanged("IsPropLoadSelected");
	}

	public bool EeO9mB6W9uq(AnalyticalLoadData analyticalLoadData_1)
	{
		if (analyticalLoadData_1 == null)
		{
			return false;
		}
		return SelectedLoadsList.Any((AnalyticalLoadData l) => l.RevitLoadId == analyticalLoadData_1.RevitLoadId);
	}

	public void qEa9mGhiXIm()
	{
		List<AnalyticalLoadData> item = SimulatedLoads.Select((AnalyticalLoadData l) => l.dL89xrarasb()).ToList();
		ip19Tal6K6C.Push(item);
		if (ip19Tal6K6C.Count > 50)
		{
			List<AnalyticalLoadData>[] array = ip19Tal6K6C.ToArray();
			ip19Tal6K6C.Clear();
			for (int num = array.Length - 50; num < array.Length; num++)
			{
				ip19Tal6K6C.Push(array[num]);
			}
		}
	}

	private void CkB9mhTqcZY()
	{
		if (SelectedQuickWallConfig != null)
		{
			double areaLoadTC = SelectedQuickWallConfig.GetAreaLoadTC();
			double num = (QuickWallHeight - QuickWallBeamSubHeight) / 1000.0;
			if (num < 0.0)
			{
				num = 0.0;
			}
			double value = areaLoadTC * num * QuickDoorCoef;
			value = Math.Round(value, 3);
			PropLoadValue1 = value.ToString();
			PropLoadValue2 = value.ToString();
			OnPropertyChanged("CalculatedWallLoadValue");
		}
	}

	private void Xbb9mwlgBCM()
	{
		if (SelectedQuickFloorConfig != null)
		{
			double value = 0.0;
			switch (QuickFloorLoadComponent)
			{
			case "TinhTaiTT":
				value = SelectedQuickFloorConfig.TongTinhTaiTT;
				break;
			case "TongTaiTC":
				value = SelectedQuickFloorConfig.TongTaiTC;
				break;
			case "HoatTaiTT":
				value = SelectedQuickFloorConfig.TongHoatTaiTT;
				break;
			case "TongTaiTT":
				value = SelectedQuickFloorConfig.TongTaiTT;
				break;
			case "TinhTaiTC":
				value = SelectedQuickFloorConfig.TongTinhTaiTC;
				break;
			case "HoatTaiTC":
				value = SelectedQuickFloorConfig.TongHoatTaiTC;
				break;
			}
			PropLoadValue1 = Math.Round(value, 3).ToString();
		}
	}

	public void VX29mQfYr3Z(UIDocument uidocument_1)
	{
		if (SelectedElementsList.Count == 0 || SelectedQuickFloorConfig == null)
		{
			return;
		}
		if (SelectedQuickFloorDeadLoadCase != null || SelectedQuickFloorLiveLoadCase != null)
		{
			ssn9NSopYN4 = uidocument_1.Document;
			try
			{
				double num = 1.0;
				if (!(SelectedUnit == "Tấn, m"))
				{
					if (SelectedUnit == "kg, m")
					{
						num = 100.0;
					}
				}
				else
				{
					num = 0.1;
				}
				double num2 = 0.0;
				double num3 = 0.0;
				if (!(QuickFloorValueType == "TT"))
				{
					num2 = SelectedQuickFloorConfig.TongTinhTaiTC;
					num3 = SelectedQuickFloorConfig.TongHoatTaiTC;
				}
				else
				{
					num2 = SelectedQuickFloorConfig.TongTinhTaiTT;
					num3 = SelectedQuickFloorConfig.TongHoatTaiTT;
				}
				num2 /= num;
				num3 /= num;
				LoadCase HHQDnYCqUXA = ((SelectedQuickFloorDeadLoadCase != null) ? new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LoadCase)).Cast<LoadCase>().FirstOrDefault((LoadCase loadCase_0) => loadCase_0.Name == SelectedQuickFloorDeadLoadCase.Name) : null);
				LoadCase HJCDndwVfhk = ((SelectedQuickFloorLiveLoadCase == null) ? null : new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LoadCase)).Cast<LoadCase>().FirstOrDefault((LoadCase loadCase_0) => loadCase_0.Name == SelectedQuickFloorLiveLoadCase.Name));
				AreaLoadType areaLoadType = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(AreaLoadType)).Cast<AreaLoadType>().FirstOrDefault();
				if (areaLoadType == null)
				{
					cGi9m01KI9V("Khong tim thay loai tai trong AreaLoadType trong model Revit. Vui long kiem tra lai.", "Error");
					return;
				}
				using TransactionGroup transactionGroup = new TransactionGroup(ssn9NSopYN4, "HT: Gan ca Tinh tai & Hoat tai san");
				transactionGroup.Start();
				int num4 = 0;
				foreach (object selectedElements in SelectedElementsList)
				{
					if (!(selectedElements is AnalyticalAreaData { AreaType: "Slab" } analyticalAreaData2))
					{
						continue;
					}
					ElementId bs1Dnz7i3DZ = new ElementId(analyticalAreaData2.RevitId);
					Element element = ssn9NSopYN4.GetElement(bs1Dnz7i3DZ);
					if (element == null || !(element is AnalyticalPanel))
					{
						continue;
					}
					using Transaction transaction = new Transaction(ssn9NSopYN4, "HT: Gan tai san kep");
					transaction.Start();
					if (HHQDnYCqUXA != null)
					{
						foreach (AreaLoad item in (from AreaLoad al in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(AreaLoad))
							where al.HostElementId == bs1Dnz7i3DZ && al.LoadCaseId == HHQDnYCqUXA.Id
							select al).ToList())
						{
							try
							{
								ssn9NSopYN4.Delete(item.Id);
							}
							catch
							{
							}
						}
						if (Math.Abs(num2) > 0.0001)
						{
							double num5 = num2 * num * 1000.0 / 3.280839895;
							XYZ forceVector = new XYZ(0.0, 0.0, 0.0 - num5);
							AreaLoad areaLoad = AreaLoad.Create(ssn9NSopYN4, bs1Dnz7i3DZ, forceVector, areaLoadType);
							if (areaLoad != null)
							{
								Parameter parameter = ((Element)areaLoad).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
								if (parameter != null && !parameter.IsReadOnly)
								{
									parameter.Set(HHQDnYCqUXA.Id);
								}
								oGv9NWTAfMW.Push(areaLoad.Id);
							}
						}
					}
					if (HJCDndwVfhk != null)
					{
						foreach (AreaLoad item2 in (from AreaLoad al in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(AreaLoad))
							where al.HostElementId == bs1Dnz7i3DZ && al.LoadCaseId == HJCDndwVfhk.Id
							select al).ToList())
						{
							try
							{
								ssn9NSopYN4.Delete(item2.Id);
							}
							catch
							{
							}
						}
						if (Math.Abs(num3) > 0.0001)
						{
							double num6 = num3 * num * 1000.0 / 3.280839895;
							XYZ forceVector2 = new XYZ(0.0, 0.0, 0.0 - num6);
							AreaLoad areaLoad2 = AreaLoad.Create(ssn9NSopYN4, bs1Dnz7i3DZ, forceVector2, areaLoadType);
							if (areaLoad2 != null)
							{
								Parameter parameter2 = ((Element)areaLoad2).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
								if (parameter2 != null && !parameter2.IsReadOnly)
								{
									parameter2.Set(HJCDndwVfhk.Id);
								}
								oGv9NWTAfMW.Push(areaLoad2.Id);
							}
						}
					}
					transaction.Commit();
					num4++;
				}
				transactionGroup.Assimilate();
				BuH9moggZjw(uidocument_1);
				cGi9m01KI9V($"Da gan ca Tinh tai & Hoat tai cho {num4} san.", "Success");
				return;
			}
			catch (Exception ex)
			{
				cGi9m01KI9V("Loi gan tai san kep: " + ex.Message, "Error");
				return;
			}
		}
		cGi9m01KI9V("Vui long chon it nhat mot Load Case cho Tinh tai hoac Hoat tai.", "Error");
	}

	private void Jxk9m69AkBN(object object_3)
	{
		try
		{
			string aajDss10j2A = SelectedQuickWallConfig?.TenCauTao;
			WallLoadConfigWindow wallLoadConfigWindow = new WallLoadConfigWindow();
			new WindowInteropHelper(wallLoadConfigWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
			if (wallLoadConfigWindow.ShowDialog() != true)
			{
				return;
			}
			List<AnalyticalWallLoadConfig> list = AnalyticalWallLoadConfig.LoadAllConfigs();
			QuickWallConfigs = new ObservableCollection<AnalyticalWallLoadConfig>(list);
			if (QuickWallConfigs.Any())
			{
				AnalyticalWallLoadConfig analyticalWallLoadConfig = QuickWallConfigs.FirstOrDefault((AnalyticalWallLoadConfig c) => c.TenCauTao == aajDss10j2A);
				SelectedQuickWallConfig = analyticalWallLoadConfig ?? QuickWallConfigs.FirstOrDefault();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi mo bang cau hinh tuong: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void LsA9mrhQSQP(object object_3)
	{
		try
		{
			string c1nDsUmQh8y = SelectedQuickFloorConfig?.TenCauTao;
			FloorLoadConfigWindow floorLoadConfigWindow = new FloorLoadConfigWindow();
			new WindowInteropHelper(floorLoadConfigWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
			if (floorLoadConfigWindow.ShowDialog() != true)
			{
				return;
			}
			List<DeadLoadConfig> list = DeadLoadConfig.cHojNRlnJLg();
			QuickFloorConfigs = new ObservableCollection<DeadLoadConfig>(list);
			if (QuickFloorConfigs.Any())
			{
				DeadLoadConfig deadLoadConfig2 = QuickFloorConfigs.FirstOrDefault((DeadLoadConfig c) => c.TenCauTao == c1nDsUmQh8y);
				SelectedQuickFloorConfig = deadLoadConfig2 ?? QuickFloorConfigs.FirstOrDefault();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi mo bang cau hinh san: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void piq9mXZ8iiK()
	{
		OnPropertyChanged("IsPropElementSelected");
		OnPropertyChanged("IsPropLoadSelected");
		OnPropertyChanged("IsPropNoneSelected");
		if (SelectedElementsList.Count == 0)
		{
			if (SelectedLoad != null)
			{
				PropRevitId = SelectedLoad.RevitLoadId.ToString();
				PropElementType = ((!(SelectedLoad.LoadType == "Line")) ? "Tải sàn (Area)" : "Tải tường (Line)");
				PropLevel = "Gán lên Host ID: " + SelectedLoad.ElementId;
				PropCurrentSection = SelectedLoad.LoadPattern;
				PropLoadValue1 = Math.Round(Math.Abs(SelectedLoad.Value1), 4).ToString();
				PropLoadValue2 = Math.Round(Math.Abs(SelectedLoad.Value2), 4).ToString();
				PropAvailableSections.Clear();
				PropSelectedNewSection = null;
				IsBeamOrSlabSelected = false;
				IsSlabSelected = false;
			}
			else
			{
				IsBeamOrSlabSelected = false;
				IsSlabSelected = false;
			}
			return;
		}
		if (SelectedElementsList.Count == 1)
		{
			object obj = SelectedElementsList[0];
			AnalyticalFrameData frame = obj as AnalyticalFrameData;
			if (frame != null)
			{
				PropRevitId = frame.RevitId.ToString();
				PropElementType = ((!(frame.FrameType == "Column")) ? "Dầm kết cấu" : "Cột kết cấu");
				PropLevel = frame.LevelName;
				PropCurrentSection = frame.SectionName;
				PropLoadValue1 = "0";
				PropLoadValue2 = "0";
				PropAvailableSections.Clear();
				foreach (SectionOption item in (frame.FrameType == "Column") ? AvailableColumnSections : AvailableBeamSections)
				{
					PropAvailableSections.Add(item);
				}
				PropSelectedNewSection = PropAvailableSections.FirstOrDefault((SectionOption s) => s.Name == frame.SectionName);
				IsBeamOrSlabSelected = frame.FrameType == "Beam";
				IsSlabSelected = false;
				if (SelectedNewLoadCase == null && LoadCases.Count > 0)
				{
					SelectedNewLoadCase = LoadCases[0];
				}
				return;
			}
			AnalyticalAreaData hlADsiuBisW = obj as AnalyticalAreaData;
			if (hlADsiuBisW == null)
			{
				return;
			}
			PropRevitId = hlADsiuBisW.RevitId.ToString();
			PropElementType = ((!(hlADsiuBisW.AreaType == "Wall")) ? "Sàn kết cấu" : "Vách kết cấu");
			PropLevel = hlADsiuBisW.LevelName;
			PropCurrentSection = hlADsiuBisW.SectionName;
			PropLoadValue1 = "0";
			PropLoadValue2 = "0";
			PropAvailableSections.Clear();
			foreach (SectionOption item2 in (!(hlADsiuBisW.AreaType == "Wall")) ? AvailableSlabSections : AvailableWallSections)
			{
				PropAvailableSections.Add(item2);
			}
			PropSelectedNewSection = PropAvailableSections.FirstOrDefault((SectionOption s) => s.Name == hlADsiuBisW.SectionName);
			IsBeamOrSlabSelected = hlADsiuBisW.AreaType == "Slab";
			IsSlabSelected = hlADsiuBisW.AreaType == "Slab";
			if (SelectedNewLoadCase == null && LoadCases.Count > 0)
			{
				SelectedNewLoadCase = LoadCases[0];
			}
			return;
		}
		PropRevitId = "Nhiều đối tượng (" + SelectedElementsList.Count + ")";
		PropLevel = "Hỗn hợp";
		PropLoadValue1 = "0";
		PropLoadValue2 = "0";
		bool flag = SelectedElementsList.All((object e) => e is AnalyticalFrameData analyticalFrameData2 && analyticalFrameData2.FrameType == "Beam");
		bool flag2 = SelectedElementsList.All((object e) => e is AnalyticalFrameData analyticalFrameData2 && analyticalFrameData2.FrameType == "Column");
		bool flag3 = SelectedElementsList.All((object e) => e is AnalyticalAreaData analyticalAreaData2 && analyticalAreaData2.AreaType == "Slab");
		bool flag4 = SelectedElementsList.All((object e) => e is AnalyticalAreaData analyticalAreaData2 && analyticalAreaData2.AreaType == "Wall");
		if (flag)
		{
			PropElementType = "Nhiều Dầm kết cấu";
			IsBeamOrSlabSelected = true;
			IsSlabSelected = false;
			PropAvailableSections.Clear();
			foreach (SectionOption availableBeamSection in AvailableBeamSections)
			{
				PropAvailableSections.Add(availableBeamSection);
			}
			AnalyticalFrameData KqhDsMH2TlS = (AnalyticalFrameData)SelectedElementsList[0];
			if (!SelectedElementsList.Cast<AnalyticalFrameData>().All((AnalyticalFrameData f) => f.SectionName == KqhDsMH2TlS.SectionName))
			{
				PropCurrentSection = "Hỗn hợp";
				PropSelectedNewSection = null;
			}
			else
			{
				PropCurrentSection = KqhDsMH2TlS.SectionName;
				PropSelectedNewSection = PropAvailableSections.FirstOrDefault((SectionOption s) => s.Name == KqhDsMH2TlS.SectionName);
			}
		}
		else if (flag2)
		{
			PropElementType = "Nhiều Cột kết cấu";
			IsBeamOrSlabSelected = false;
			IsSlabSelected = false;
			PropAvailableSections.Clear();
			foreach (SectionOption availableColumnSection in AvailableColumnSections)
			{
				PropAvailableSections.Add(availableColumnSection);
			}
			AnalyticalFrameData snNDsmG66fk = (AnalyticalFrameData)SelectedElementsList[0];
			if (SelectedElementsList.Cast<AnalyticalFrameData>().All((AnalyticalFrameData f) => f.SectionName == snNDsmG66fk.SectionName))
			{
				PropCurrentSection = snNDsmG66fk.SectionName;
				PropSelectedNewSection = PropAvailableSections.FirstOrDefault((SectionOption s) => s.Name == snNDsmG66fk.SectionName);
			}
			else
			{
				PropCurrentSection = "Hỗn hợp";
				PropSelectedNewSection = null;
			}
		}
		else if (flag3)
		{
			PropElementType = "Nhiều Sàn kết cấu";
			IsBeamOrSlabSelected = true;
			IsSlabSelected = true;
			PropAvailableSections.Clear();
			foreach (SectionOption availableSlabSection in AvailableSlabSections)
			{
				PropAvailableSections.Add(availableSlabSection);
			}
			AnalyticalAreaData L7nDscgsSj7 = (AnalyticalAreaData)SelectedElementsList[0];
			if (SelectedElementsList.Cast<AnalyticalAreaData>().All((AnalyticalAreaData a) => a.SectionName == L7nDscgsSj7.SectionName))
			{
				PropCurrentSection = L7nDscgsSj7.SectionName;
				PropSelectedNewSection = PropAvailableSections.FirstOrDefault((SectionOption s) => s.Name == L7nDscgsSj7.SectionName);
			}
			else
			{
				PropCurrentSection = "Hỗn hợp";
				PropSelectedNewSection = null;
			}
		}
		else if (flag4)
		{
			PropElementType = "Nhiều Vách kết cấu";
			IsBeamOrSlabSelected = false;
			IsSlabSelected = false;
			PropAvailableSections.Clear();
			foreach (SectionOption availableWallSection in AvailableWallSections)
			{
				PropAvailableSections.Add(availableWallSection);
			}
			AnalyticalAreaData gBWDsZ2PIVq = (AnalyticalAreaData)SelectedElementsList[0];
			if (!SelectedElementsList.Cast<AnalyticalAreaData>().All((AnalyticalAreaData a) => a.SectionName == gBWDsZ2PIVq.SectionName))
			{
				PropCurrentSection = "Hỗn hợp";
				PropSelectedNewSection = null;
			}
			else
			{
				PropCurrentSection = gBWDsZ2PIVq.SectionName;
				PropSelectedNewSection = PropAvailableSections.FirstOrDefault((SectionOption s) => s.Name == gBWDsZ2PIVq.SectionName);
			}
		}
		else
		{
			bool isBeamOrSlabSelected = SelectedElementsList.All((object e) =>
			{
				if (e is AnalyticalFrameData { FrameType: "Beam" })
				{
					return true;
				}
				return e is AnalyticalAreaData analyticalAreaData2 && analyticalAreaData2.AreaType == "Slab";
			});
			PropElementType = "Hỗn hợp (" + SelectedElementsList.Count + ")";
			IsBeamOrSlabSelected = isBeamOrSlabSelected;
			IsSlabSelected = false;
			PropCurrentSection = "Hỗn hợp";
			PropAvailableSections.Clear();
			PropSelectedNewSection = null;
		}
		if (SelectedNewLoadCase == null && LoadCases.Count > 0)
		{
			SelectedNewLoadCase = LoadCases[0];
		}
	}

	public void cGi9m01KI9V(string string_18, string string_19 = "Info")
	{
		StatusText = string_18;
	}

	public void FLT9m2cXlgm(AnalyticalManagerRequestId analyticalManagerRequestId_0)
	{
		aXZ9N8bEZkD.Request = analyticalManagerRequestId_0;
		lT79N5dji9R.Raise();
	}

	private void KY99mfgPTIx(object object_3)
	{
		cGi9m01KI9V("Đang tải dữ liệu từ Revit...");
		FLT9m2cXlgm(AnalyticalManagerRequestId.CollectData);
	}

	private void Ysk9mIDELeI(object object_3)
	{
		cGi9m01KI9V("Đang chạy kiểm tra lỗi mô hình...");
		sqX9jZTOM13();
	}

	private void lR89my0bCEw(object object_3)
	{
		if (!(SelectedElement is AnalyticalElementData analyticalElementData2))
		{
			if (SelectedError != null && SelectedError.RelatedRevitIds.Count > 0)
			{
				GHv93NPhRKS = SelectedError.RelatedRevitIds.First();
				FLT9m2cXlgm(AnalyticalManagerRequestId.ZoomToElement);
			}
		}
		else
		{
			GHv93NPhRKS = analyticalElementData2.RevitId;
			FLT9m2cXlgm(AnalyticalManagerRequestId.ZoomToElement);
		}
	}

	private void HdH9mS5gETT(object object_3)
	{
		if (SelectedError == null)
		{
			MessageBox.Show("Vui lòng chọn một lỗi trong bảng danh sách để sửa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		cGi9m01KI9V("Đang sửa lỗi đã chọn...");
		FLT9m2cXlgm(AnalyticalManagerRequestId.FixSelectedError);
	}

	private void vxf9mWUAYS8(object object_3)
	{
		if (ModelErrors.Count != 0)
		{
			if (MessageBox.Show($"Bạn có chắc chắn muốn tự động sửa {ModelErrors.Count} lỗi hiện tại không?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				cGi9m01KI9V("Đang sửa toàn bộ lỗi...");
				FLT9m2cXlgm(AnalyticalManagerRequestId.FixAllErrors);
			}
		}
		else
		{
			MessageBox.Show("Không có lỗi nào cần sửa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void zNm9m8Z7wLK(object object_3)
	{
		if (SelectedElement is AnalyticalElementData analyticalElementData2)
		{
			GHv93NPhRKS = analyticalElementData2.RevitId;
			FLT9m2cXlgm(AnalyticalManagerRequestId.SelectElements);
		}
	}

	private void Brl9m55NPDW(object object_3)
	{
		if (Stories != null && Stories.Count != 0 && SelectedStory != null)
		{
			int num = Stories.IndexOf(SelectedStory);
			if (num > 0)
			{
				SelectedStory = Stories[num - 1];
			}
		}
	}

	private void Awl9muETYBK(object object_3)
	{
		if (Stories != null && Stories.Count != 0 && SelectedStory != null)
		{
			int num = Stories.IndexOf(SelectedStory);
			if (num < Stories.Count - 1)
			{
				SelectedStory = Stories[num + 1];
			}
		}
	}

	private void fZG9m1uOFL8(object object_3)
	{
		cGi9m01KI9V("Đang mở View 3D kiểm tra sơ đồ tính...");
		FLT9m2cXlgm(AnalyticalManagerRequestId.Show3DView);
	}

	private void tBr9m7yhgJQ(object object_3)
	{
		SelectedViewModeIndex = 2;
	}

	private void RWa9mOilkIB(object object_3)
	{
		if (SelectedElement != null && PropSelectedNewSection != null)
		{
			cGi9m01KI9V("Đang cập nhật tiết diện...");
			FLT9m2cXlgm(AnalyticalManagerRequestId.UpdateSection);
		}
	}

	private void joU9mqP0Wrh(object object_3)
	{
		if (SelectedLoad != null)
		{
			if (!SelectedLoad.IsSimulated)
			{
				cGi9m01KI9V("Đang cập nhật trị số tải trọng...");
				FLT9m2cXlgm(AnalyticalManagerRequestId.UpdateLoadValue);
				return;
			}
			SelectedLoad.Value1 = DB99mtsJya4(PropLoadValue1);
			SelectedLoad.Value2 = DB99mtsJya4(PropLoadValue2);
			dfO9jjQSpvn();
			Uey9mJymtfU();
			cGi9m01KI9V("Đã cập nhật trị số tải giả lập.", "Success");
		}
	}

	private void vna9mgkkYvN(object object_3)
	{
		List<AnalyticalLoadData> list = SelectedLoadsList.Where((AnalyticalLoadData l) => l.IsSimulated).ToList();
		if (list.Count > 0)
		{
			qEa9mGhiXIm();
			foreach (AnalyticalLoadData item in list)
			{
				SimulatedLoads.Remove(item);
			}
			FnA9mvFUjOF();
			Uey9mJymtfU();
			cGi9m01KI9V($"Đã xóa {list.Count} tải giả lập khỏi bộ nhớ.", "Success");
		}
		else if (SelectedLoad != null)
		{
			if (!SelectedLoad.IsSimulated)
			{
				cGi9m01KI9V("Đang xóa tải trọng...");
				FLT9m2cXlgm(AnalyticalManagerRequestId.DeleteLoad);
				return;
			}
			qEa9mGhiXIm();
			SimulatedLoads.Remove(SelectedLoad);
			FnA9mvFUjOF();
			Uey9mJymtfU();
			cGi9m01KI9V("Đã xóa tải giả lập khỏi bộ nhớ.", "Success");
		}
	}

	private void CQG9ma5u7Jd(object object_3)
	{
		CanvasLoadsToDelete.Clear();
		FLT9m2cXlgm(AnalyticalManagerRequestId.DeleteLoadsBySelection);
	}

	private void VTJ9mK0Yw93(object object_3)
	{
		Cac9cudClWM?.Invoke(this, EventArgs.Empty);
	}

	private void n2S9mE6Oddy(object object_3)
	{
		if (SelectedElement != null && SelectedNewLoadCase != null)
		{
			cGi9m01KI9V("Đang gán tải trọng mới...");
			FLT9m2cXlgm(AnalyticalManagerRequestId.CreateNewLoad);
		}
	}

	private void Vu89m442CTS(object object_3)
	{
		if (SelectedElement != null && SelectedQuickFloorConfig != null)
		{
			cGi9m01KI9V("Đang gán cả Tĩnh tải & Hoạt tải sàn...");
			FLT9m2cXlgm(AnalyticalManagerRequestId.CreateQuickFloorLoads);
		}
	}

	public void BuH9moggZjw(UIDocument uidocument_1)
	{
		IqB9NyeCCGm = uidocument_1;
		ssn9NSopYN4 = uidocument_1.Document;
		int VrcDswbcswY = ((SelectedLoad != null) ? SelectedLoad.RevitLoadId : (-1));
		List<int> list = ((SelectedElementsList != null) ? (from id in SelectedElementsList.Select((object e) =>
			{
				if (e is AnalyticalFrameData analyticalFrameData2)
				{
					return analyticalFrameData2.RevitId;
				}
				return (!(e is AnalyticalAreaData analyticalAreaData2)) ? (-1) : analyticalAreaData2.RevitId;
			})
			where id != -1
			select id).ToList() : new List<int>());
		q199N1BqErr = NOB9jLpxQHx();
		Ysv9N7nioes = hV99jCQ7QJ4();
		AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(ssn9NSopYN4);
		aLl9NOJT2MT = U0S9jibl0Qt(analyticalToPhysicalAssociationManager);
		WNs9NqWE25l = KKy9je6YlJg(analyticalToPhysicalAssociationManager);
		NYd9NasJlxd = CrH9jlqRWce();
		QQq9NKWZbfC = bu69jM5SvaU();
		p9M9NgTPvPN = SHU9jxdrO9y(analyticalToPhysicalAssociationManager);
		try
		{
			List<FamilySymbol> list2 = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_StructuralFraming).Cast<FamilySymbol>()
				.ToList();
			List<FamilySymbol> list3 = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_StructuralColumns).Cast<FamilySymbol>()
				.ToList();
			List<FloorType> list4 = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(FloorType)).Cast<FloorType>().ToList();
			List<WallType> list5 = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(WallType)).Cast<WallType>().ToList();
			FB19NEUwvWN.Clear();
			foreach (FamilySymbol item in list2)
			{
				FB19NEUwvWN.Add(new SectionOption
				{
					Id = qGd9jTYlu5A(item.Id),
					Name = item.Name
				});
			}
			ihB9N4DMe3I.Clear();
			foreach (FamilySymbol item2 in list3)
			{
				ihB9N4DMe3I.Add(new SectionOption
				{
					Id = qGd9jTYlu5A(item2.Id),
					Name = item2.Name
				});
			}
			DXR9NoZJy7q.Clear();
			foreach (FloorType item3 in list4)
			{
				DXR9NoZJy7q.Add(new SectionOption
				{
					Id = qGd9jTYlu5A(item3.Id),
					Name = item3.Name
				});
			}
			H2x9NkZu2On.Clear();
			foreach (WallType item4 in list5)
			{
				H2x9NkZu2On.Add(new SectionOption
				{
					Id = qGd9jTYlu5A(item4.Id),
					Name = item4.Name
				});
			}
		}
		catch
		{
		}
		string YwCDsvWSpcP = SelectedStory?.Name;
		string selectedLoadCaseName = SelectedLoadCaseName;
		string selectedElevationGridName = SelectedElevationGridName;
		string CghDsBvQtln = SelectedNewLoadCase?.Name;
		string ou5DsG2i9dl = SelectedQuickFloorDeadLoadCase?.Name;
		string S0IDshfsfLO = SelectedQuickFloorLiveLoadCase?.Name;
		Stories.Clear();
		foreach (AnalyticalStoryData item5 in q199N1BqErr)
		{
			Stories.Add(item5);
		}
		AnalyticalStoryData analyticalStoryData = null;
		if (!string.IsNullOrEmpty(YwCDsvWSpcP))
		{
			analyticalStoryData = Stories.FirstOrDefault((AnalyticalStoryData s) => s.Name == YwCDsvWSpcP);
		}
		if (analyticalStoryData == null && ssn9NSopYN4.ActiveView != null && ssn9NSopYN4.ActiveView.GenLevel != null)
		{
			string gQHDs6UKtpx = ssn9NSopYN4.ActiveView.GenLevel.Name;
			analyticalStoryData = Stories.FirstOrDefault((AnalyticalStoryData s) => s.Name == gQHDs6UKtpx);
		}
		if (analyticalStoryData == null)
		{
			analyticalStoryData = q199N1BqErr.OrderBy((AnalyticalStoryData s) => s.Elevation).FirstOrDefault((AnalyticalStoryData s) => !s.IsBase);
			if (analyticalStoryData == null)
			{
				analyticalStoryData = q199N1BqErr.FirstOrDefault();
			}
		}
		SelectedStory = analyticalStoryData;
		LoadCases.Clear();
		foreach (LoadCaseDefinition item6 in NYd9NasJlxd)
		{
			LoadCases.Add(item6);
		}
		if (!string.IsNullOrEmpty(CghDsBvQtln))
		{
			SelectedNewLoadCase = LoadCases.FirstOrDefault((LoadCaseDefinition lc) => lc.Name == CghDsBvQtln);
		}
		if (SelectedNewLoadCase == null && LoadCases.Count > 0)
		{
			SelectedNewLoadCase = LoadCases[0];
		}
		if (!string.IsNullOrEmpty(ou5DsG2i9dl))
		{
			SelectedQuickFloorDeadLoadCase = LoadCases.FirstOrDefault((LoadCaseDefinition lc) => lc.Name == ou5DsG2i9dl);
		}
		if (SelectedQuickFloorDeadLoadCase == null && LoadCases.Count > 0)
		{
			SelectedQuickFloorDeadLoadCase = LoadCases.FirstOrDefault((LoadCaseDefinition lc) => lc.Name.Contains("Tĩnh") || lc.Name.ToLower().Contains("dead") || lc.Name.ToLower().Contains("dl")) ?? LoadCases.FirstOrDefault();
		}
		if (!string.IsNullOrEmpty(S0IDshfsfLO))
		{
			SelectedQuickFloorLiveLoadCase = LoadCases.FirstOrDefault((LoadCaseDefinition lc) => lc.Name == S0IDshfsfLO);
		}
		if (SelectedQuickFloorLiveLoadCase == null && LoadCases.Count > 0)
		{
			SelectedQuickFloorLiveLoadCase = LoadCases.FirstOrDefault((LoadCaseDefinition lc) => lc.Name.Contains("Hoạt") || lc.Name.ToLower().Contains("live") || lc.Name.ToLower().Contains("ll")) ?? LoadCases.FirstOrDefault();
		}
		DeleteLoadCaseOptions.Clear();
		DeleteLoadCaseOptions.Add("Tất cả Load Case");
		foreach (LoadCaseDefinition item7 in NYd9NasJlxd)
		{
			if (!DeleteLoadCaseOptions.Contains(item7.Name))
			{
				DeleteLoadCaseOptions.Add(item7.Name);
			}
		}
		if (string.IsNullOrEmpty(SelectedDeleteLoadCaseFilter) || !DeleteLoadCaseOptions.Contains(SelectedDeleteLoadCaseFilter))
		{
			SelectedDeleteLoadCaseFilter = "Tất cả Load Case";
		}
		LoadCombos.Clear();
		foreach (LoadComboSummary item8 in QQq9NKWZbfC)
		{
			LoadCombos.Add(item8);
		}
		ElevationGridNames.Clear();
		foreach (string item9 in (from name in Ysv9N7nioes.Select((AnalyticalGridData g) => g.Name).Distinct()
			orderby name
			select name).ToList())
		{
			ElevationGridNames.Add(item9);
		}
		if (string.IsNullOrEmpty(selectedElevationGridName) || !ElevationGridNames.Contains(selectedElevationGridName))
		{
			if (ElevationGridNames.Count > 0)
			{
				SelectedElevationGridName = ElevationGridNames[0];
			}
		}
		else
		{
			SelectedElevationGridName = selectedElevationGridName;
		}
		ModelErrors.Clear();
		List<string> list6 = (from name in NYd9NasJlxd.Select((LoadCaseDefinition lc) => lc.Name).Distinct()
			orderby name
			select name).ToList();
		LoadCaseNames.Clear();
		LoadCaseNames.Add("Tất cả Case");
		foreach (string item10 in list6)
		{
			LoadCaseNames.Add(item10);
		}
		if (string.IsNullOrEmpty(selectedLoadCaseName) || !LoadCaseNames.Contains(selectedLoadCaseName))
		{
			SelectedLoadCaseName = "Tất cả Case";
		}
		else
		{
			SelectedLoadCaseName = selectedLoadCaseName;
		}
		dfO9jjQSpvn();
		try
		{
			AvailableLinks.Clear();
			foreach (RevitLinkInstance item11 in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(RevitLinkInstance)).Cast<RevitLinkInstance>().ToList())
			{
				AvailableLinks.Add(item11);
			}
			if (AvailableLinks.Any() && SelectedLink == null)
			{
				SelectedLink = AvailableLinks[0];
			}
			AvailableCadLinks.Clear();
			foreach (ImportInstance item12 in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(ImportInstance)).Cast<ImportInstance>().ToList())
			{
				CadLinkItem cadLinkItem = new CadLinkItem(item12);
				if (cadLinkItem.DisplayName.IndexOf("location", StringComparison.OrdinalIgnoreCase) < 0 && !cadLinkItem.DisplayName.Contains("<Not Shared>"))
				{
					AvailableCadLinks.Add(cadLinkItem);
				}
			}
			if (AvailableCadLinks.Any() && SelectedCadLink == null)
			{
				SelectedCadLink = AvailableCadLinks[0];
			}
		}
		catch
		{
		}
		cGi9m01KI9V($"Đã tải xong: {Stories.Count} Tầng, {aLl9NOJT2MT.Count} Thanh, {WNs9NqWE25l.Count} Tấm, {p9M9NgTPvPN.Count} Tải trọng gán.", "Success");
		sqX9jZTOM13();
		if (VrcDswbcswY != -1)
		{
			AnalyticalLoadData analyticalLoadData = Loads.FirstOrDefault((AnalyticalLoadData l) => l.RevitLoadId == VrcDswbcswY);
			if (analyticalLoadData != null)
			{
				SelectedLoad = analyticalLoadData;
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		List<object> list7 = new List<object>();
		foreach (int PVLDsf9204s in list)
		{
			object obj3 = Beams.FirstOrDefault((AnalyticalFrameData b) => b.RevitId == PVLDsf9204s) ?? Columns.FirstOrDefault((AnalyticalFrameData c) => c.RevitId == PVLDsf9204s);
			if (obj3 == null)
			{
				object obj4 = Slabs.FirstOrDefault((AnalyticalAreaData s) => s.RevitId == PVLDsf9204s) ?? Walls.FirstOrDefault((AnalyticalAreaData w) => w.RevitId == PVLDsf9204s);
				if (obj4 != null)
				{
					list7.Add(obj4);
				}
			}
			else
			{
				list7.Add(obj3);
			}
		}
		if (list7.Count > 0)
		{
			SelectedElementsList = list7;
		}
	}

	public void PVm9mk7L9LL(UIDocument uidocument_1)
	{
		if (GHv93NPhRKS == -1)
		{
			return;
		}
		try
		{
			ElementId item = new ElementId(GHv93NPhRKS);
			uidocument_1.Selection.SetElementIds(new List<ElementId> { item });
		}
		catch (Exception ex)
		{
			cGi9m01KI9V("Không thể chọn cấu kiện: " + ex.Message, "Warning");
		}
	}

	public void Y7n9mAwvFMU(UIDocument uidocument_1)
	{
		if (GHv93NPhRKS == -1)
		{
			return;
		}
		try
		{
			ElementId elementId = new ElementId(GHv93NPhRKS);
			Element element = ssn9NSopYN4.GetElement(elementId);
			if (element != null)
			{
				uidocument_1.ShowElements(element);
				uidocument_1.Selection.SetElementIds(new List<ElementId> { elementId });
			}
		}
		catch (Exception ex)
		{
			cGi9m01KI9V("Không thể Zoom đến cấu kiện: " + ex.Message, "Warning");
		}
	}

	public void RUt9mF8yo85(UIDocument uidocument_1)
	{
		if (SelectedError == null)
		{
			return;
		}
		using Transaction transaction = new Transaction(ssn9NSopYN4, "Sửa lỗi mô hình sơ đồ tính");
		transaction.Start();
		if (qsD9jPW84LQ(SelectedError))
		{
			transaction.Commit();
			BuH9moggZjw(uidocument_1);
			cGi9m01KI9V("Đã sửa thành công lỗi được chọn.", "Success");
		}
		else
		{
			transaction.RollBack();
			cGi9m01KI9V("Không thể tự động sửa lỗi này. Vui lòng tự sửa trong Revit.", "Error");
		}
	}

	public void K8v9mYreqwP(UIDocument uidocument_1)
	{
		int num = 0;
		using Transaction transaction = new Transaction(ssn9NSopYN4, "Tự động sửa toàn bộ lỗi sơ đồ tính");
		transaction.Start();
		foreach (AnalyticalModelError modelError in ModelErrors)
		{
			if (qsD9jPW84LQ(modelError))
			{
				num++;
			}
		}
		if (num <= 0)
		{
			transaction.RollBack();
			cGi9m01KI9V("Không có lỗi nào sửa được tự động.", "Warning");
			return;
		}
		transaction.Commit();
		BuH9moggZjw(uidocument_1);
		cGi9m01KI9V($"Đã tự động sửa thành công {num} lỗi.", "Success");
	}

	public void ReB9mdV04v5(UIDocument uidocument_1)
	{
		try
		{
			string vluDsyyCP6q = "HtStructural_Analytical3D";
			View3D view3D = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(View3D)).Cast<View3D>().FirstOrDefault((View3D v) => v.Name.Equals(vluDsyyCP6q, StringComparison.OrdinalIgnoreCase));
			using Transaction transaction = new Transaction(ssn9NSopYN4, "Tao View 3D So do tinh");
			transaction.Start();
			if (view3D == null)
			{
				ViewFamilyType viewFamilyType = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType vft) => vft.ViewFamily == ViewFamily.ThreeDimensional);
				if (viewFamilyType != null)
				{
					view3D = View3D.CreateIsometric(ssn9NSopYN4, viewFamilyType.Id);
					view3D.Name = vluDsyyCP6q;
				}
			}
			if (view3D == null)
			{
				transaction.RollBack();
				cGi9m01KI9V("Khong the tao View 3D.", "Error");
				return;
			}
			try
			{
				PropertyInfo property = view3D.GetType().GetProperty("AreAnalyticalModelCategoriesVisible");
				if (property != null)
				{
					property.SetValue(view3D, true);
				}
			}
			catch
			{
			}
			BuiltInCategory[] array = new BuiltInCategory[6]
			{
				BuiltInCategory.OST_AnalyticalMember,
				BuiltInCategory.OST_AnalyticalPanel,
				BuiltInCategory.OST_BoundaryConditions,
				BuiltInCategory.OST_LineLoads,
				BuiltInCategory.OST_AreaLoads,
				BuiltInCategory.OST_PointLoads
			};
			foreach (BuiltInCategory categoryId in array)
			{
				try
				{
					Category category = ssn9NSopYN4.Settings.Categories.get_Item(categoryId);
					if (category != null && view3D.CanCategoryBeHidden(category.Id))
					{
						view3D.SetCategoryHidden(category.Id, hide: false);
					}
				}
				catch
				{
				}
			}
			transaction.Commit();
			uidocument_1.ActiveView = view3D;
			cGi9m01KI9V("Da kich hoat View 3D so do tinh.", "Success");
		}
		catch (Exception ex)
		{
			cGi9m01KI9V("Loi hien thi 3D: " + ex.Message, "Error");
		}
	}

	public void lCy9mpAgZ2c(UIDocument uidocument_1)
	{
		if (SelectedElementsList.Count == 0 || PropSelectedNewSection == null)
		{
			return;
		}
		try
		{
			ElementId elementId = new ElementId(PropSelectedNewSection.Id);
			if (!(ssn9NSopYN4.GetElement(elementId) is ElementType elementType))
			{
				cGi9m01KI9V("Tiet dien moi khong hop le.", "Error");
				return;
			}
			using TransactionGroup transactionGroup = new TransactionGroup(ssn9NSopYN4, "HT: Doi tiet dien hang loat");
			transactionGroup.Start();
			int num = 0;
			AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(ssn9NSopYN4);
			foreach (object selectedElements in SelectedElementsList)
			{
				if (!(selectedElements is AnalyticalFrameData analyticalFrameData2))
				{
					if (!(selectedElements is AnalyticalAreaData analyticalAreaData2))
					{
						continue;
					}
					using (Transaction transaction = new Transaction(ssn9NSopYN4, "HT: Doi tiet dien san/vach"))
					{
						transaction.Start();
						ElementId elementId_ = new ElementId(analyticalAreaData2.RevitId);
						bool flag = false;
						Element element = O3x9jcxmiHE(analyticalToPhysicalAssociationManager, elementId_);
						if (element != null)
						{
							element.ChangeTypeId(elementId);
							flag = true;
						}
						if (!flag)
						{
							transaction.RollBack();
							continue;
						}
						transaction.Commit();
						num++;
					}
					continue;
				}
				using Transaction transaction2 = new Transaction(ssn9NSopYN4, "HT: Doi tiet dien cau kien");
				transaction2.Start();
				ElementId elementId2 = new ElementId(analyticalFrameData2.RevitId);
				if (elementType is FamilySymbol { IsActive: false } familySymbol)
				{
					familySymbol.Activate();
				}
				bool flag2 = false;
				if (UpdatePhysicalModel && O3x9jcxmiHE(analyticalToPhysicalAssociationManager, elementId2) is FamilyInstance familyInstance && elementType is FamilySymbol symbol)
				{
					familyInstance.Symbol = symbol;
					flag2 = true;
				}
				Element element2 = ssn9NSopYN4.GetElement(elementId2);
				if (element2 != null)
				{
					foreach (Parameter parameter in element2.Parameters)
					{
						if (parameter.Definition.Name == "Section Type" && parameter.StorageType == StorageType.ElementId)
						{
							parameter.Set(elementId);
							flag2 = true;
							break;
						}
					}
				}
				if (flag2)
				{
					transaction2.Commit();
					num++;
				}
				else
				{
					transaction2.RollBack();
				}
			}
			if (num <= 0)
			{
				transactionGroup.RollBack();
				cGi9m01KI9V("Khong co cau kien nao duoc cap nhat tiet dien.", "Warning");
				return;
			}
			transactionGroup.Assimilate();
			BuH9moggZjw(uidocument_1);
			cGi9m01KI9V($"Da doi tiet dien cho {num} cau kien sang {elementType.Name}.", "Success");
		}
		catch (Exception ex)
		{
			cGi9m01KI9V("Loi doi tiet dien: " + ex.Message, "Error");
		}
	}

	private double DB99mtsJya4(string string_18)
	{
		if (!string.IsNullOrWhiteSpace(string_18))
		{
			if (double.TryParse(string_18.Replace(',', '.').Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			if (!double.TryParse(string_18.Replace('.', ',').Trim(), out result))
			{
				return 0.0;
			}
			return result;
		}
		return 0.0;
	}

	public void AeQ9mz2WGZn(UIDocument uidocument_1)
	{
		if (SelectedElementsList.Count == 0 || SelectedNewLoadCase == null)
		{
			return;
		}
		try
		{
			double num = 1.0;
			if (SelectedUnit == "Tấn, m")
			{
				num = 0.1;
			}
			else if (SelectedUnit == "kg, m")
			{
				num = 100.0;
			}
			double num2 = DB99mtsJya4(PropLoadValue1) / num;
			double num3 = DB99mtsJya4(PropLoadValue2) / num;
			LoadCase GQpDsWbpP8F = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LoadCase)).Cast<LoadCase>().FirstOrDefault((LoadCase loadCase_0) => loadCase_0.Name == SelectedNewLoadCase.Name);
			if (GQpDsWbpP8F == null)
			{
				cGi9m01KI9V("Khong tim thay Load Case tuong ung trong Revit.", "Error");
				return;
			}
			LineLoadType lineLoadType = null;
			AreaLoadType areaLoadType = null;
			double num4 = PRn9jU1LVNg();
			using TransactionGroup transactionGroup = new TransactionGroup(ssn9NSopYN4, "HT: Gan tai trong hang loat");
			transactionGroup.Start();
			int num5 = 0;
			foreach (object selectedElements in SelectedElementsList)
			{
				int num6 = -1;
				string text = "";
				if (!(selectedElements is AnalyticalFrameData { FrameType: "Beam" } analyticalFrameData2))
				{
					if (selectedElements is AnalyticalAreaData { AreaType: "Slab" } analyticalAreaData2)
					{
						num6 = analyticalAreaData2.RevitId;
						text = "Slab";
					}
				}
				else
				{
					num6 = analyticalFrameData2.RevitId;
					text = "Beam";
				}
				if (num6 == -1)
				{
					continue;
				}
				ElementId nuyDsuy4quT = new ElementId(num6);
				Element element = ssn9NSopYN4.GetElement(nuyDsuy4quT);
				if (element == null)
				{
					continue;
				}
				using Transaction transaction = new Transaction(ssn9NSopYN4, "HT: Gan tai trong don le");
				transaction.Start();
				bool flag = false;
				if (!(text == "Beam") || !(element is AnalyticalMember))
				{
					if (text == "Slab" && element is AnalyticalPanel)
					{
						foreach (AreaLoad item in (from AreaLoad al in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(AreaLoad))
							where al.HostElementId == nuyDsuy4quT && al.LoadCaseId == GQpDsWbpP8F.Id
							select al).ToList())
						{
							try
							{
								ssn9NSopYN4.Delete(item.Id);
							}
							catch
							{
							}
						}
						if (Math.Abs(num2) <= 0.0001)
						{
							flag = true;
						}
						else
						{
							if (areaLoadType == null)
							{
								areaLoadType = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(AreaLoadType)).Cast<AreaLoadType>().FirstOrDefault();
							}
							if (areaLoadType == null)
							{
								cGi9m01KI9V("Khong tim thay loai tai trong AreaLoadType trong model Revit. Vui long kiem tra lai.", "Error");
							}
							else
							{
								double num7 = num2 * 1000.0 / 3.280839895;
								XYZ forceVector = new XYZ(0.0, 0.0, 0.0 - num7);
								AreaLoad areaLoad = AreaLoad.Create(ssn9NSopYN4, nuyDsuy4quT, forceVector, areaLoadType);
								if (areaLoad != null)
								{
									Parameter parameter = ((Element)areaLoad).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
									if (parameter != null && !parameter.IsReadOnly)
									{
										parameter.Set(GQpDsWbpP8F.Id);
									}
									flag = true;
									oGv9NWTAfMW.Push(areaLoad.Id);
								}
							}
						}
					}
				}
				else
				{
					List<LineLoad> list = (from LineLoad ll in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LineLoad))
						where ll.LoadCaseId == GQpDsWbpP8F.Id
						select ll).ToList();
					List<LineLoad> list2 = new List<LineLoad>();
					foreach (LineLoad item2 in list)
					{
						if (item2.HostElementId == nuyDsuy4quT)
						{
							list2.Add(item2);
						}
						else
						{
							if (!(item2.HostElementId == ElementId.InvalidElementId) || !(selectedElements is AnalyticalFrameData analyticalFrameData3))
							{
								continue;
							}
							Curve curve = item2.GetCurve();
							if (curve != null && curve is Line line)
							{
								XYZ endPoint = line.GetEndPoint(0);
								XYZ endPoint2 = line.GetEndPoint(1);
								XYZ xyz_ = new XYZ(analyticalFrameData3.X1 / 0.3048, analyticalFrameData3.Y1 / 0.3048, analyticalFrameData3.Z1 / 0.3048 + num4);
								XYZ xyz_2 = new XYZ(analyticalFrameData3.X2 / 0.3048, analyticalFrameData3.Y2 / 0.3048, analyticalFrameData3.Z2 / 0.3048 + num4);
								double num8 = koO9j9LVWaG(endPoint, xyz_, xyz_2);
								double num9 = koO9j9LVWaG(endPoint2, xyz_, xyz_2);
								if (num8 < 0.05 && num9 < 0.05)
								{
									list2.Add(item2);
								}
							}
						}
					}
					foreach (LineLoad item3 in list2)
					{
						try
						{
							ssn9NSopYN4.Delete(item3.Id);
						}
						catch
						{
						}
					}
					if (!(Math.Abs(num2) <= 0.0001) || !(Math.Abs(num3) <= 0.0001))
					{
						if (lineLoadType == null)
						{
							lineLoadType = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LineLoadType)).Cast<LineLoadType>().FirstOrDefault();
						}
						if (lineLoadType != null)
						{
							double num10 = num2 * 1000.0;
							double num11 = num3 * 1000.0;
							XYZ forceVector2 = new XYZ(0.0, 0.0, 0.0 - num10);
							XYZ forceVector3 = new XYZ(0.0, 0.0, 0.0 - num11);
							LineLoad lineLoad = null;
							if (!IsPartialLoad || !(selectedElements is AnalyticalFrameData analyticalFrameData4))
							{
								lineLoad = LineLoad.Create(ssn9NSopYN4, nuyDsuy4quT, forceVector2, new XYZ(0.0, 0.0, 0.0), lineLoadType);
							}
							else
							{
								XYZ xYZ = new XYZ(analyticalFrameData4.X1 / 0.3048, analyticalFrameData4.Y1 / 0.3048, analyticalFrameData4.Z1 / 0.3048 + num4);
								XYZ xYZ2 = new XYZ(analyticalFrameData4.X2 / 0.3048, analyticalFrameData4.Y2 / 0.3048, analyticalFrameData4.Z2 / 0.3048 + num4) - xYZ;
								double length = xYZ2.GetLength();
								double num12 = DB99mtsJya4(NewLoadStartOffset) / 0.3048;
								double num13 = DB99mtsJya4(NewLoadLength) / 0.3048;
								if (num12 < 0.0)
								{
									num12 = 0.0;
								}
								if (!(num13 > 0.0))
								{
									num13 = 1.6404199475065615;
								}
								double num14 = Math.Max(0.0, Math.Min(1.0, num12 / length));
								double num15 = Math.Max(0.0, Math.Min(1.0, (num12 + num13) / length));
								XYZ xYZ3 = xYZ + num14 * xYZ2;
								XYZ xYZ4 = xYZ + num15 * xYZ2;
								if (xYZ3.DistanceTo(xYZ4) > 0.001)
								{
									lineLoad = LineLoad.Create(ssn9NSopYN4, nuyDsuy4quT, Line.CreateBound(xYZ3, xYZ4), forceVector2, new XYZ(0.0, 0.0, 0.0), lineLoadType);
								}
							}
							if (lineLoad != null)
							{
								if (Math.Abs(num10 - num11) > 0.001)
								{
									lineLoad.ForceVector2 = forceVector3;
								}
								Parameter parameter2 = ((Element)lineLoad).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
								if (parameter2 != null && !parameter2.IsReadOnly)
								{
									parameter2.Set(GQpDsWbpP8F.Id);
								}
								flag = true;
								oGv9NWTAfMW.Push(lineLoad.Id);
							}
						}
						else
						{
							cGi9m01KI9V("Khong tim thay loai tai trong LineLoadType trong model Revit.", "Error");
						}
					}
					else
					{
						flag = true;
					}
				}
				if (!flag)
				{
					transaction.RollBack();
					continue;
				}
				transaction.Commit();
				num5++;
			}
			if (num5 <= 0)
			{
				transactionGroup.RollBack();
				cGi9m01KI9V("Khong the tao tai trong cho cac doi tuong nay.", "Warning");
				return;
			}
			transactionGroup.Assimilate();
			BuH9moggZjw(uidocument_1);
			cGi9m01KI9V($"Da gan tai trong cho {num5} cau kien.", "Success");
		}
		catch (Exception ex)
		{
			cGi9m01KI9V("Loi gan tai trong: " + ex.Message, "Error");
		}
	}

	public void jyY9jVL1sak(UIDocument uidocument_1)
	{
		if (SelectedLoad == null)
		{
			return;
		}
		ssn9NSopYN4 = uidocument_1.Document;
		try
		{
			using Transaction transaction = new Transaction(ssn9NSopYN4, "HT: Cap nhat tri so tai trong");
			transaction.Start();
			ElementId id = new ElementId(SelectedLoad.RevitLoadId);
			Element element = ssn9NSopYN4.GetElement(id);
			if (element != null)
			{
				double num = 1.0;
				if (!(SelectedUnit == "Tấn, m"))
				{
					if (SelectedUnit == "kg, m")
					{
						num = 100.0;
					}
				}
				else
				{
					num = 0.1;
				}
				double num2 = DB99mtsJya4(PropLoadValue1) / num;
				double num3 = DB99mtsJya4(PropLoadValue2) / num;
				double value = num2 * 1000.0;
				double value2 = num3 * 1000.0;
				bool flag = false;
				if (element is LineLoad lineLoad)
				{
					double num4 = -1.0;
					if (lineLoad.ForceVector1 == null || !(Math.Abs(lineLoad.ForceVector1.Z) > 0.001))
					{
						if (lineLoad.ForceVector2 != null && !(Math.Abs(lineLoad.ForceVector2.Z) <= 0.001))
						{
							num4 = ((!(lineLoad.ForceVector2.Z <= 0.0)) ? 1.0 : (-1.0));
						}
					}
					else
					{
						num4 = ((lineLoad.ForceVector1.Z <= 0.0) ? (-1.0) : 1.0);
					}
					Parameter parameter = ((Element)lineLoad).get_Parameter(BuiltInParameter.LOAD_LINEAR_FORCE_FZ1);
					Parameter parameter2 = ((Element)lineLoad).get_Parameter(BuiltInParameter.LOAD_LINEAR_FORCE_FZ2);
					if (parameter == null || parameter.IsReadOnly || parameter2 == null || parameter2.IsReadOnly)
					{
						lineLoad.ForceVector1 = new XYZ(0.0, 0.0, Math.Abs(value) * num4);
						lineLoad.ForceVector2 = new XYZ(0.0, 0.0, Math.Abs(value2) * num4);
						flag = true;
					}
					else
					{
						parameter.Set(Math.Abs(value) * num4);
						parameter2.Set(Math.Abs(value2) * num4);
						flag = true;
					}
				}
				else if (element is AreaLoad areaLoad)
				{
					double num5 = 1.0;
					if (areaLoad.ForceVector1 != null)
					{
						num5 = ((areaLoad.ForceVector1.Z < 0.0) ? (-1.0) : 1.0);
					}
					double num6 = num2 * 1000.0 / 3.280839895 * num5;
					Parameter parameter3 = ((Element)areaLoad).get_Parameter(BuiltInParameter.LOAD_AREA_FORCE_FZ1) ?? ((Element)areaLoad).get_Parameter(BuiltInParameter.LOAD_FORCE_FZ);
					if (parameter3 != null && !parameter3.IsReadOnly)
					{
						parameter3.Set(num6);
						flag = true;
					}
					else
					{
						areaLoad.ForceVector1 = new XYZ(0.0, 0.0, num6);
						flag = true;
					}
				}
				if (flag)
				{
					int revitLoadId = SelectedLoad.RevitLoadId;
					transaction.Commit();
					BuH9moggZjw(uidocument_1);
					cGi9m01KI9V($"Da cap nhat tri so tai trong {revitLoadId}.", "Success");
				}
				else
				{
					transaction.RollBack();
					cGi9m01KI9V("Khong the cap nhat tri so tai trong cho doi tuong nay.", "Warning");
				}
			}
			else
			{
				cGi9m01KI9V("Khong tim thay doi tuong tai trong trong Revit.", "Error");
				transaction.RollBack();
			}
		}
		catch (Exception ex)
		{
			cGi9m01KI9V("Loi cap nhat tai trong: " + ex.Message, "Error");
		}
	}

	public void lIx9jnhBnIy(UIDocument uidocument_1)
	{
		if (SelectedLoad == null)
		{
			return;
		}
		ssn9NSopYN4 = uidocument_1.Document;
		try
		{
			using Transaction transaction = new Transaction(ssn9NSopYN4, "HT: Xoa tai trong");
			transaction.Start();
			ElementId elementId = new ElementId(SelectedLoad.RevitLoadId);
			if (ssn9NSopYN4.GetElement(elementId) != null)
			{
				ssn9NSopYN4.Delete(elementId);
				transaction.Commit();
				SelectedLoad = null;
				BuH9moggZjw(uidocument_1);
				cGi9m01KI9V("Da xoa tai trong thanh cong.", "Success");
			}
			else
			{
				transaction.RollBack();
				cGi9m01KI9V("Khong tim thay tai trong can xoa.", "Warning");
			}
		}
		catch (Exception ex)
		{
			cGi9m01KI9V("Loi xoa tai trong: " + ex.Message, "Error");
		}
	}

	public void RWY9jscTA2n(UIDocument uidocument_1)
	{
		ssn9NSopYN4 = uidocument_1.Document;
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		HashSet<ElementId> hashSet2 = new HashSet<ElementId>();
		try
		{
			if (CanvasLoadsToDelete == null || CanvasLoadsToDelete.Count <= 0)
			{
				Application current = Application.Current;
				if (current != null)
				{
					Dispatcher dispatcher = ((DispatcherObject)current).Dispatcher;
					if (dispatcher != null)
					{
						dispatcher.Invoke((Action)(() =>
						{
							HideAction?.Invoke();
						}));
					}
				}
				SelectionPromptBanner.Show("QUET CHON XOA TAI MAT BANG", "Keo chuot quet chon vung Dam, San hoac Tai trong can xoa...", "Nhan ESC de hoan tat hoac huy");
				IList<Element> list = null;
				try
				{
					AnalyticalElementSelectionFilter selectionFilter = new AnalyticalElementSelectionFilter();
					list = uidocument_1.Selection.PickElementsByRectangle(selectionFilter, "Quet chon vung cau kien hoac tai trong can xoa");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					cGi9m01KI9V("Da huy thao tac quet chon xoa tai.", "Warning");
					return;
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
					Application current2 = Application.Current;
					if (current2 != null)
					{
						Dispatcher dispatcher2 = ((DispatcherObject)current2).Dispatcher;
						if (dispatcher2 != null)
						{
							dispatcher2.Invoke((Action)(() =>
							{
								ShowAction?.Invoke();
							}));
						}
					}
				}
				if (list == null || list.Count == 0)
				{
					cGi9m01KI9V("Khong co doi tuong nao duoc chon.", "Warning");
					return;
				}
				HashSet<ElementId> hashSet3 = new HashSet<ElementId>(list.Select((Element e) => e.Id));
				string text = SelectedDeleteLoadCaseFilter ?? "Tất cả Load Case";
				bool flag = text == "Tất cả Load Case";
				if (DeleteWallLoadsFilter)
				{
					foreach (LineLoad item in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LineLoad)).Cast<LineLoad>().ToList())
					{
						if (flag)
						{
							goto IL_0169;
						}
						Element element = ssn9NSopYN4.GetElement(item.LoadCaseId);
						object obj;
						if (element == null)
						{
							obj = null;
						}
						else
						{
							obj = element.Name;
							if (obj != null)
							{
								goto IL_01dc;
							}
						}
						obj = "";
						goto IL_01dc;
						IL_01dc:
						if (!string.Equals((string?)obj, text, StringComparison.OrdinalIgnoreCase))
						{
							continue;
						}
						goto IL_0169;
						IL_0169:
						if (!hashSet3.Contains(item.Id))
						{
							if (item.HostElementId != ElementId.InvalidElementId && hashSet3.Contains(item.HostElementId))
							{
								hashSet.Add(item.Id);
							}
							else
							{
								if (!(item.GetCurve() is Line line))
								{
									continue;
								}
								XYZ endPoint = line.GetEndPoint(0);
								XYZ endPoint2 = line.GetEndPoint(1);
								foreach (Element item2 in list)
								{
									if (item2 is FamilyInstance { Category: not null } familyInstance && familyInstance.Category.Id.bqynAg4Pog4() == -2001320L && familyInstance.Location is LocationCurve { Curve: Line curve })
									{
										XYZ endPoint3 = curve.GetEndPoint(0);
										XYZ endPoint4 = curve.GetEndPoint(1);
										if (koO9j9LVWaG(endPoint, endPoint3, endPoint4) < 0.05 && !(koO9j9LVWaG(endPoint2, endPoint3, endPoint4) >= 0.05))
										{
											hashSet.Add(item.Id);
											break;
										}
									}
								}
							}
						}
						else
						{
							hashSet.Add(item.Id);
						}
					}
				}
				if (DeleteFloorLoadsFilter)
				{
					foreach (AreaLoad item3 in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(AreaLoad)).Cast<AreaLoad>().ToList())
					{
						object obj2;
						if (!flag)
						{
							Element element2 = ssn9NSopYN4.GetElement(item3.LoadCaseId);
							if (element2 != null)
							{
								obj2 = element2.Name;
								if (obj2 != null)
								{
									goto IL_0654;
								}
							}
							else
							{
								obj2 = null;
							}
							obj2 = "";
							goto IL_0654;
						}
						goto IL_065e;
						IL_0654:
						if (!string.Equals((string?)obj2, text, StringComparison.OrdinalIgnoreCase))
						{
							continue;
						}
						goto IL_065e;
						IL_065e:
						if (!hashSet3.Contains(item3.Id))
						{
							if (item3.HostElementId != ElementId.InvalidElementId && hashSet3.Contains(item3.HostElementId))
							{
								hashSet.Add(item3.Id);
							}
						}
						else
						{
							hashSet.Add(item3.Id);
						}
					}
				}
				if (DeleteVirtualNoneBeamsFilter)
				{
					foreach (Element item4 in list)
					{
						if (!(item4 is FamilyInstance { Category: not null } familyInstance2) || familyInstance2.Category.Id.bqynAg4Pog4() != -2001320L)
						{
							continue;
						}
						FamilySymbol symbol = familyInstance2.Symbol;
						object obj3;
						if (symbol == null)
						{
							obj3 = null;
						}
						else
						{
							string name = symbol.Name;
							if (name == null)
							{
								obj3 = null;
							}
							else
							{
								obj3 = name.ToLower();
								if (obj3 != null)
								{
									goto IL_039a;
								}
							}
						}
						obj3 = "";
						goto IL_039a;
						IL_03b9:
						object obj4;
						string text2 = (string)obj4;
						string text3;
						if (text3.Contains("none") || text2.Contains("none") || text3.Contains("ao") || text3.Contains("ảo"))
						{
							hashSet2.Add(familyInstance2.Id);
						}
						continue;
						IL_039a:
						text3 = (string)obj3;
						FamilySymbol symbol2 = familyInstance2.Symbol;
						if (symbol2 != null)
						{
							string familyName = symbol2.FamilyName;
							if (familyName != null)
							{
								obj4 = familyName.ToLower();
								if (obj4 != null)
								{
									goto IL_03b9;
								}
							}
							else
							{
								obj4 = null;
							}
						}
						else
						{
							obj4 = null;
						}
						obj4 = "";
						goto IL_03b9;
					}
				}
			}
			else
			{
				foreach (int item5 in CanvasLoadsToDelete)
				{
					hashSet.Add(new ElementId(item5));
				}
				CanvasLoadsToDelete.Clear();
			}
			if (hashSet.Count == 0 && hashSet2.Count == 0)
			{
				cGi9m01KI9V("Khong tim thay tai trong nao phu hop voi bo loc trong vung quet.", "Warning");
				return;
			}
			using Transaction transaction = new Transaction(ssn9NSopYN4, "HT: Xoa tai trong theo vung quet");
			transaction.Start();
			int num = 0;
			foreach (ElementId item6 in hashSet)
			{
				try
				{
					ssn9NSopYN4.Delete(item6);
					num++;
				}
				catch
				{
				}
			}
			int num2 = 0;
			foreach (ElementId item7 in hashSet2)
			{
				try
				{
					ssn9NSopYN4.Delete(item7);
					num2++;
				}
				catch
				{
				}
			}
			transaction.Commit();
			BuH9moggZjw(uidocument_1);
			string text4 = $"Da xoa thanh cong {num} tai trong";
			if (num2 > 0)
			{
				text4 += $" va {num2} dam ao None";
			}
			text4 += " theo vung quet.";
			cGi9m01KI9V(text4, "Success");
		}
		catch (Exception ex2)
		{
			cGi9m01KI9V("Loi xoa tai trong: " + ex2.Message, "Error");
		}
	}

	public void DL69jHT14HD(UIDocument uidocument_1)
	{
		if (Yxd93cDmdXC == -1)
		{
			return;
		}
		ssn9NSopYN4 = uidocument_1.Document;
		try
		{
			using Transaction transaction = new Transaction(ssn9NSopYN4, "HT: Cap nhat hinh hoc tai trong");
			transaction.Start();
			ElementId id = new ElementId(Yxd93cDmdXC);
			if (ssn9NSopYN4.GetElement(id) is LineLoad lineLoad)
			{
				double num = PRn9jU1LVNg();
				XYZ xYZ = new XYZ(X5i93TGQNoQ / 0.3048, OfQ933Y1nVa / 0.3048, d0c93ZMbigi / 0.3048 + num);
				XYZ xYZ2 = new XYZ(lTu93PQAhOE / 0.3048, RRo93R8PgbZ / 0.3048, MwA93Jfdujn / 0.3048 + num);
				if (xYZ.DistanceTo(xYZ2) > 0.001)
				{
					Line line = Line.CreateBound(xYZ, xYZ2);
					bool flag = false;
					try
					{
						MethodInfo method = typeof(LineLoad).GetMethod("SetCurve", new Type[1] { typeof(Curve) });
						if (method != null)
						{
							method.Invoke(lineLoad, new object[1] { line });
							flag = true;
						}
						else if (lineLoad.Location is LocationCurve locationCurve)
						{
							locationCurve.Curve = line;
							flag = true;
						}
					}
					catch (Exception)
					{
						flag = false;
					}
					if (flag)
					{
						transaction.Commit();
						BuH9moggZjw(uidocument_1);
						cGi9m01KI9V($"Da cap nhat vi tri tai trong {Yxd93cDmdXC}.", "Success");
						return;
					}
					ElementId hostElementId = lineLoad.HostElementId;
					ElementId loadCaseId = lineLoad.LoadCaseId;
					XYZ forceVector = lineLoad.ForceVector1 ?? new XYZ(0.0, 0.0, 0.0);
					XYZ forceVector2 = lineLoad.ForceVector2;
					ElementId typeId = lineLoad.GetTypeId();
					LineLoadType lineLoadType = ssn9NSopYN4.GetElement(typeId) as LineLoadType;
					if (hostElementId != ElementId.InvalidElementId && lineLoadType != null)
					{
						LineLoad lineLoad2 = LineLoad.Create(ssn9NSopYN4, hostElementId, line, forceVector, new XYZ(0.0, 0.0, 0.0), lineLoadType);
						if (lineLoad2 != null)
						{
							if (forceVector2 != null)
							{
								try
								{
									lineLoad2.ForceVector2 = forceVector2;
								}
								catch
								{
								}
							}
							Parameter parameter = ((Element)lineLoad2).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
							if (parameter != null && !parameter.IsReadOnly)
							{
								parameter.Set(loadCaseId);
							}
							ssn9NSopYN4.Delete(lineLoad.Id);
							if (SelectedLoad != null && SelectedLoad.RevitLoadId == Yxd93cDmdXC)
							{
								SelectedLoad.RevitLoadId = qGd9jTYlu5A(lineLoad2.Id);
							}
							transaction.Commit();
							BuH9moggZjw(uidocument_1);
							cGi9m01KI9V("Da cap nhat vi tri tai trong (chuyen tu Uniform sang Segment).", "Success");
							return;
						}
					}
				}
			}
			transaction.RollBack();
		}
		catch (Exception ex2)
		{
			cGi9m01KI9V("Loi cap nhat vi tri tai trong: " + ex2.Message, "Error");
		}
	}

	private double PRn9jU1LVNg()
	{
		return ProjectElevationHelper.Oq0nth7DVaj(ssn9NSopYN4);
	}

	private List<AnalyticalStoryData> NOB9jLpxQHx()
	{
		List<AnalyticalStoryData> list = new List<AnalyticalStoryData>();
		List<Level> list2 = (from Level l in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		double num = ((list2.Count <= 0) ? 0.0 : list2[0].Elevation);
		double num2 = num;
		list.Add(new AnalyticalStoryData
		{
			Name = "Base",
			Elevation = Math.Round(num * 0.3048, 4),
			DisplayElevation = Math.Round(num2 * 0.3048, 4),
			Height = 0.0,
			IsBase = true
		});
		for (int num3 = 0; num3 < list2.Count; num3++)
		{
			double num4 = 0.0;
			if (num3 < list2.Count - 1)
			{
				num4 = (list2[num3 + 1].Elevation - list2[num3].Elevation) * 0.3048;
			}
			else
			{
				num4 = ((num3 > 0) ? ((list2[num3].Elevation - list2[num3 - 1].Elevation) * 0.3048) : 3.3);
			}
			list.Add(new AnalyticalStoryData
			{
				Name = list2[num3].Name,
				Elevation = Math.Round(list2[num3].Elevation * 0.3048, 4),
				DisplayElevation = Math.Round(list2[num3].Elevation * 0.3048, 4),
				Height = Math.Round(num4, 4),
				IsBase = false
			});
		}
		return list.OrderByDescending((AnalyticalStoryData s) => s.Elevation).ToList();
	}

	private List<AnalyticalGridData> hV99jCQ7QJ4()
	{
		List<AnalyticalGridData> list = new List<AnalyticalGridData>();
		foreach (Grid item in (from Grid g in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(Grid))
			where g.Curve is Line
			select g).ToList())
		{
			Line line = item.Curve as Line;
			if (!(line == null))
			{
				XYZ direction = line.Direction;
				string direction2;
				double value;
				if (Math.Abs(direction.X) >= Math.Abs(direction.Y))
				{
					direction2 = "Y";
					value = line.GetEndPoint(0).Y * 0.3048;
				}
				else
				{
					direction2 = "X";
					value = line.GetEndPoint(0).X * 0.3048;
				}
				list.Add(new AnalyticalGridData
				{
					Name = item.Name,
					Direction = direction2,
					Coordinate = Math.Round(value, 4)
				});
			}
		}
		return list.OrderBy((AnalyticalGridData g) => g.Coordinate).ToList();
	}

	private List<AnalyticalFrameData> U0S9jibl0Qt(AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0)
	{
		List<AnalyticalFrameData> list = new List<AnalyticalFrameData>();
		double num = PRn9jU1LVNg();
		foreach (AnalyticalMember item in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>().ToList())
		{
			try
			{
				Curve curve = item.GetCurve();
				if (curve == null)
				{
					continue;
				}
				string frameType = "Beam";
				if (item.StructuralRole == AnalyticalStructuralRole.StructuralRoleColumn)
				{
					frameType = "Column";
				}
				string text = "Default";
				string materialName = "Concrete";
				if (item.SectionTypeId != ElementId.InvalidElementId && ssn9NSopYN4.GetElement(item.SectionTypeId) is FamilySymbol familySymbol)
				{
					text = familySymbol.Name;
				}
				Element element = O3x9jcxmiHE(analyticalToPhysicalAssociationManager_0, item.Id);
				if (element != null && text == "Default")
				{
					ElementId typeId = element.GetTypeId();
					if (typeId != ElementId.InvalidElementId && ssn9NSopYN4.GetElement(typeId) is FamilySymbol familySymbol2)
					{
						text = familySymbol2.Name;
					}
				}
				ElementId elementId = ElementId.InvalidElementId;
				Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
				if (parameter != null && parameter.HasValue)
				{
					elementId = parameter.AsElementId();
				}
				if (elementId == ElementId.InvalidElementId && element != null)
				{
					Parameter parameter2 = element.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
					if (parameter2 != null && parameter2.HasValue)
					{
						elementId = parameter2.AsElementId();
					}
				}
				if (elementId != ElementId.InvalidElementId && ssn9NSopYN4.GetElement(elementId) is Material material)
				{
					materialName = material.Name;
				}
				double double_ = 0.22;
				double double_2 = 0.4;
				string string_ = "Rectangle";
				FamilySymbol familySymbol3 = null;
				if (item.SectionTypeId != ElementId.InvalidElementId)
				{
					familySymbol3 = ssn9NSopYN4.GetElement(item.SectionTypeId) as FamilySymbol;
				}
				if (familySymbol3 == null && element != null)
				{
					ElementId typeId2 = element.GetTypeId();
					if (typeId2 != ElementId.InvalidElementId)
					{
						familySymbol3 = ssn9NSopYN4.GetElement(typeId2) as FamilySymbol;
					}
				}
				DJN9jmXOKw4(familySymbol3, text, out double_, out double_2, out string_);
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ endPoint2 = curve.GetEndPoint(1);
				double value = item.CrossSectionRotation * 180.0 / Math.PI;
				string levelName = "None";
				object obj;
				if (!(item.LevelId != ElementId.InvalidElementId))
				{
					if (element == null || !(element.LevelId != ElementId.InvalidElementId))
					{
						goto IL_018d;
					}
					Element element2 = ssn9NSopYN4.GetElement(element.LevelId);
					if (element2 != null)
					{
						obj = element2.Name;
						if (obj != null)
						{
							goto IL_04a6;
						}
					}
					else
					{
						obj = null;
					}
					obj = "None";
					goto IL_04a6;
				}
				Element element3 = ssn9NSopYN4.GetElement(item.LevelId);
				object obj2;
				if (element3 != null)
				{
					obj2 = element3.Name;
					if (obj2 != null)
					{
						goto IL_0461;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "None";
				goto IL_0461;
				IL_018d:
				double levelElevation = ((endPoint.Z + endPoint2.Z) / 2.0 - num) * 0.3048;
				list.Add(new AnalyticalFrameData
				{
					RevitId = qGd9jTYlu5A(item.Id),
					Name = item.Name,
					FrameType = frameType,
					SectionName = text,
					MaterialName = materialName,
					LevelName = levelName,
					LevelElevation = levelElevation,
					X1 = Math.Round(endPoint.X * 0.3048, 4),
					Y1 = Math.Round(endPoint.Y * 0.3048, 4),
					Z1 = Math.Round((endPoint.Z - num) * 0.3048, 4),
					X2 = Math.Round(endPoint2.X * 0.3048, 4),
					Y2 = Math.Round(endPoint2.Y * 0.3048, 4),
					Z2 = Math.Round((endPoint2.Z - num) * 0.3048, 4),
					Rotation = Math.Round(value, 1),
					Width = double_,
					Height = double_2,
					SectionShape = string_
				});
				continue;
				IL_04a6:
				levelName = (string)obj;
				goto IL_018d;
				IL_0461:
				levelName = (string)obj2;
				goto IL_018d;
			}
			catch
			{
			}
		}
		return list;
	}

	private List<AnalyticalAreaData> KKy9je6YlJg(AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0)
	{
		List<AnalyticalAreaData> list = new List<AnalyticalAreaData>();
		double Dp2DsOrQX9q = PRn9jU1LVNg();
		foreach (AnalyticalPanel item in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(AnalyticalPanel)).Cast<AnalyticalPanel>().ToList())
		{
			try
			{
				CurveLoop outerContour = item.GetOuterContour();
				if (outerContour == null)
				{
					continue;
				}
				List<XYZ> list2 = new List<XYZ>();
				foreach (Curve item2 in outerContour)
				{
					if (!(item2 is Line))
					{
						IList<XYZ> list3 = item2.Tessellate();
						if (list3 == null || list3.Count <= 0)
						{
							list2.Add(item2.GetEndPoint(0));
							continue;
						}
						for (int i = 0; i < list3.Count - 1; i++)
						{
							list2.Add(list3[i]);
						}
					}
					else
					{
						list2.Add(item2.GetEndPoint(0));
					}
				}
				if (list2.Count < 3)
				{
					continue;
				}
				string text = "Floor";
				Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.ANALYTICAL_ELEMENT_STRUCTURAL_ROLE);
				if (parameter != null)
				{
					int num = parameter.AsInteger();
					if (num != 2)
					{
						if (num == 3)
						{
							text = "Foundation";
						}
					}
					else
					{
						text = "Wall";
					}
				}
				string sectionName = "Default";
				string materialName = "Concrete";
				Element element = O3x9jcxmiHE(analyticalToPhysicalAssociationManager_0, item.Id);
				if (element != null)
				{
					ElementId typeId = element.GetTypeId();
					if (typeId != ElementId.InvalidElementId && ssn9NSopYN4.GetElement(typeId) is ElementType elementType)
					{
						sectionName = elementType.Name;
					}
					ElementId elementId = ElementId.InvalidElementId;
					Parameter parameter2 = element.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
					if (parameter2 != null && parameter2.HasValue)
					{
						elementId = parameter2.AsElementId();
					}
					if (elementId != ElementId.InvalidElementId && ssn9NSopYN4.GetElement(elementId) is Material material)
					{
						materialName = material.Name;
					}
				}
				string levelName = "None";
				object obj;
				if (!(item.LevelId != ElementId.InvalidElementId))
				{
					if (element == null || !(element.LevelId != ElementId.InvalidElementId))
					{
						goto IL_0175;
					}
					Element element2 = ssn9NSopYN4.GetElement(element.LevelId);
					if (element2 != null)
					{
						obj = element2.Name;
						if (obj != null)
						{
							goto IL_037b;
						}
					}
					else
					{
						obj = null;
					}
					obj = "None";
					goto IL_037b;
				}
				Element element3 = ssn9NSopYN4.GetElement(item.LevelId);
				object obj2;
				if (element3 != null)
				{
					obj2 = element3.Name;
					if (obj2 != null)
					{
						goto IL_0336;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "None";
				goto IL_0336;
				IL_0336:
				levelName = (string)obj2;
				goto IL_0175;
				IL_037b:
				levelName = (string)obj;
				goto IL_0175;
				IL_0175:
				double levelElevation = (list2.Average((XYZ v) => v.Z) - Dp2DsOrQX9q) * 0.3048;
				List<XYZ> points = list2.Select((XYZ v) => new XYZ(Math.Round(v.X * 0.3048, 4), Math.Round(v.Y * 0.3048, 4), Math.Round((v.Z - Dp2DsOrQX9q) * 0.3048, 4))).ToList();
				list.Add(new AnalyticalAreaData
				{
					RevitId = qGd9jTYlu5A(item.Id),
					Name = item.Name,
					AreaType = ((!(text == "Wall")) ? "Slab" : "Wall"),
					SectionName = sectionName,
					MaterialName = materialName,
					LevelName = levelName,
					LevelElevation = levelElevation,
					Points = points,
					Thickness = item.Thickness * 0.3048
				});
			}
			catch
			{
			}
		}
		return list;
	}

	private List<LoadCaseDefinition> CrH9jlqRWce()
	{
		List<LoadCaseDefinition> list = new List<LoadCaseDefinition>();
		using List<LoadCase>.Enumerator enumerator = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LoadCase)).Cast<LoadCase>().ToList()
			.GetEnumerator();
		LoadCase current;
		string loadType;
		double selfWeightMultiplier;
		for (; enumerator.MoveNext(); list.Add(new LoadCaseDefinition
		{
			Name = current.Name,
			LoadType = loadType,
			SelfWeightMultiplier = selfWeightMultiplier
		}))
		{
			current = enumerator.Current;
			loadType = "Other";
			selfWeightMultiplier = 0.0;
			if (!(ssn9NSopYN4.GetElement(current.NatureId) is LoadNature { Name: var name }))
			{
				continue;
			}
			object obj;
			if (name != null)
			{
				obj = name.ToUpper();
				if (obj != null)
				{
					goto IL_00ad;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_00ad;
			IL_00ad:
			string text = (string)obj;
			if (text.Contains("DEAD") || text.Contains("TINH"))
			{
				loadType = "Dead";
				selfWeightMultiplier = 1.0;
			}
			else if (text.Contains("LIVE") || text.Contains("HOAT"))
			{
				loadType = "Live";
			}
			else if (text.Contains("WIND") || text.Contains("GIO"))
			{
				loadType = "Wind";
			}
			else if (text.Contains("SEISMIC") || text.Contains("QUAKE") || text.Contains("DONG DAT"))
			{
				loadType = "Seismic";
			}
		}
		return list;
	}

	private List<LoadComboSummary> bu69jM5SvaU()
	{
		List<LoadComboSummary> list = new List<LoadComboSummary>();
		foreach (LoadCombination item in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LoadCombination)).Cast<LoadCombination>().ToList())
		{
			IList<LoadComponent> components = item.GetComponents();
			string componentsDisplay = string.Join(" + ", components.Select((LoadComponent loadComponent_0) => $"{loadComponent_0.Factor}*{ssn9NSopYN4.GetElement(loadComponent_0.LoadCaseOrCombinationId)?.Name}"));
			list.Add(new LoadComboSummary
			{
				Name = item.Name,
				ComboType = item.Type.ToString(),
				ComponentsDisplay = componentsDisplay
			});
		}
		return list;
	}

	private double koO9j9LVWaG(XYZ xyz_4, XYZ xyz_5, XYZ xyz_6)
	{
		XYZ xYZ = xyz_6 - xyz_5;
		XYZ xYZ2 = xyz_4 - xyz_5;
		double num = xYZ.DotProduct(xYZ);
		if (num >= 0.0001)
		{
			double val = xYZ2.DotProduct(xYZ) / num;
			val = Math.Max(0.0, Math.Min(1.0, val));
			XYZ source = xyz_5 + val * xYZ;
			return xyz_4.DistanceTo(source);
		}
		return xyz_4.DistanceTo(xyz_5);
	}

	private List<AnalyticalLoadData> SHU9jxdrO9y(AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0)
	{
		List<AnalyticalLoadData> list = new List<AnalyticalLoadData>();
		double num = PRn9jU1LVNg();
		foreach (LineLoad item in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LineLoad)).Cast<LineLoad>().ToList())
		{
			try
			{
				ElementId hostElementId = item.HostElementId;
				Curve curve = item.GetCurve();
				if (curve == null || !(curve is Line))
				{
					continue;
				}
				Line obj = curve as Line;
				XYZ endPoint = obj.GetEndPoint(0);
				XYZ endPoint2 = obj.GetEndPoint(1);
				endPoint = new XYZ(endPoint.X, endPoint.Y, endPoint.Z - num);
				endPoint2 = new XYZ(endPoint2.X, endPoint2.Y, endPoint2.Z - num);
				Element element = ssn9NSopYN4.GetElement(item.LoadCaseId);
				object obj2;
				if (element != null)
				{
					obj2 = element.Name;
					if (obj2 != null)
					{
						goto IL_00e3;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "Dead";
				goto IL_00e3;
				IL_0172:
				AnalyticalFrameData analyticalFrameData2;
				string loadPattern;
				double value;
				double value2;
				XYZ xYZ;
				XYZ xYZ2;
				double num2;
				double num3;
				bool isPartial;
				list.Add(new AnalyticalLoadData
				{
					RevitLoadId = qGd9jTYlu5A(item.Id),
					ElementId = (analyticalFrameData2?.RevitId ?? qGd9jTYlu5A(hostElementId)),
					ElementType = "Beam",
					LoadPattern = loadPattern,
					LoadType = "Line",
					Direction = "Global Z",
					Value1 = value,
					Value2 = value2,
					StartX = xYZ.X * 0.3048,
					StartY = xYZ.Y * 0.3048,
					StartZ = xYZ.Z * 0.3048,
					EndX = xYZ2.X * 0.3048,
					EndY = xYZ2.Y * 0.3048,
					EndZ = xYZ2.Z * 0.3048,
					StartOffset = Math.Round(num2, 3),
					LoadLength = Math.Round(num3, 3),
					IsPartial = isPartial
				});
				continue;
				IL_00e3:
				loadPattern = (string)obj2;
				value = item.ForceVector1.Z / 1000.0;
				value2 = item.ForceVector2.Z / 1000.0;
				analyticalFrameData2 = null;
				double num4 = 0.05;
				if (hostElementId != ElementId.InvalidElementId)
				{
					int KI1Dsak4Mar = qGd9jTYlu5A(hostElementId);
					if (analyticalToPhysicalAssociationManager_0 != null && analyticalToPhysicalAssociationManager_0.HasAssociation(hostElementId))
					{
						ISet<ElementId> associatedElementIds = analyticalToPhysicalAssociationManager_0.GetAssociatedElementIds(hostElementId);
						if (associatedElementIds != null && associatedElementIds.Count > 0)
						{
							foreach (ElementId uhNDs4WnsaJ in associatedElementIds)
							{
								AnalyticalFrameData analyticalFrameData3 = aLl9NOJT2MT.FirstOrDefault((AnalyticalFrameData f) => f.RevitId == qGd9jTYlu5A(uhNDs4WnsaJ) && f.FrameType == "Beam");
								if (analyticalFrameData3 != null)
								{
									XYZ xyz_ = new XYZ(analyticalFrameData3.X1 / 0.3048, analyticalFrameData3.Y1 / 0.3048, analyticalFrameData3.Z1 / 0.3048);
									XYZ xyz_2 = new XYZ(analyticalFrameData3.X2 / 0.3048, analyticalFrameData3.Y2 / 0.3048, analyticalFrameData3.Z2 / 0.3048);
									double num5 = koO9j9LVWaG(endPoint, xyz_, xyz_2);
									double num6 = koO9j9LVWaG(endPoint2, xyz_, xyz_2);
									if (num5 < num4 && !(num6 >= num4))
									{
										analyticalFrameData2 = analyticalFrameData3;
										break;
									}
								}
							}
							if (analyticalFrameData2 == null)
							{
								ElementId fciDsA0M3Ak = associatedElementIds.FirstOrDefault();
								if (fciDsA0M3Ak != null)
								{
									analyticalFrameData2 = aLl9NOJT2MT.FirstOrDefault((AnalyticalFrameData f) => f.RevitId == qGd9jTYlu5A(fciDsA0M3Ak) && f.FrameType == "Beam");
								}
							}
						}
					}
					if (analyticalFrameData2 == null)
					{
						analyticalFrameData2 = aLl9NOJT2MT.FirstOrDefault((AnalyticalFrameData f) => f.RevitId == KI1Dsak4Mar && f.FrameType == "Beam");
					}
				}
				if (analyticalFrameData2 == null)
				{
					foreach (AnalyticalFrameData item2 in aLl9NOJT2MT)
					{
						if (!(item2.FrameType != "Beam"))
						{
							XYZ xyz_3 = new XYZ(item2.X1 / 0.3048, item2.Y1 / 0.3048, item2.Z1 / 0.3048);
							XYZ xyz_4 = new XYZ(item2.X2 / 0.3048, item2.Y2 / 0.3048, item2.Z2 / 0.3048);
							double num7 = koO9j9LVWaG(endPoint, xyz_3, xyz_4);
							double num8 = koO9j9LVWaG(endPoint2, xyz_3, xyz_4);
							if (num7 < num4 && !(num8 >= num4))
							{
								analyticalFrameData2 = item2;
								break;
							}
						}
					}
				}
				num2 = 0.0;
				num3 = 0.0;
				isPartial = false;
				xYZ = endPoint;
				xYZ2 = endPoint2;
				if (analyticalFrameData2 == null)
				{
					if (!(hostElementId == ElementId.InvalidElementId))
					{
						goto IL_0172;
					}
					continue;
				}
				XYZ xYZ3 = new XYZ(analyticalFrameData2.X1 / 0.3048, analyticalFrameData2.Y1 / 0.3048, analyticalFrameData2.Z1 / 0.3048);
				XYZ xYZ4 = new XYZ(analyticalFrameData2.X2 / 0.3048, analyticalFrameData2.Y2 / 0.3048, analyticalFrameData2.Z2 / 0.3048) - xYZ3;
				double length = xYZ4.GetLength();
				if (length > 0.001)
				{
					double val = (endPoint - xYZ3).DotProduct(xYZ4) / (length * length);
					double val2 = (endPoint2 - xYZ3).DotProduct(xYZ4) / (length * length);
					double num9 = Math.Max(0.0, Math.Min(1.0, Math.Min(val, val2)));
					double num10 = Math.Max(0.0, Math.Min(1.0, Math.Max(val, val2)));
					num2 = num9 * length * 0.3048;
					num3 = (num10 - num9) * length * 0.3048;
					double length2 = analyticalFrameData2.Length;
					if (!(num2 <= 0.05) || Math.Abs(num3 - length2) > 0.05)
					{
						isPartial = true;
					}
					xYZ = xYZ3 + num9 * xYZ4;
					xYZ2 = xYZ3 + num10 * xYZ4;
				}
				goto IL_0172;
			}
			catch
			{
			}
		}
		foreach (AreaLoad item3 in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(AreaLoad)).Cast<AreaLoad>().ToList())
		{
			try
			{
				ElementId hostElementId2 = item3.HostElementId;
				if (hostElementId2 == ElementId.InvalidElementId)
				{
					continue;
				}
				Element element2 = ssn9NSopYN4.GetElement(item3.LoadCaseId);
				object obj4;
				if (element2 != null)
				{
					obj4 = element2.Name;
					if (obj4 != null)
					{
						goto IL_078a;
					}
				}
				else
				{
					obj4 = null;
				}
				obj4 = "Dead";
				goto IL_078a;
				IL_078a:
				string loadPattern2 = (string)obj4;
				double value3 = item3.ForceVector1.Z * 3.280839895 / 1000.0;
				list.Add(new AnalyticalLoadData
				{
					RevitLoadId = qGd9jTYlu5A(item3.Id),
					ElementId = qGd9jTYlu5A(hostElementId2),
					ElementType = "Slab",
					LoadPattern = loadPattern2,
					LoadType = "Area",
					Direction = "Global Z",
					Value1 = value3,
					Value2 = 0.0
				});
			}
			catch
			{
			}
		}
		return list;
	}

	private void DJN9jmXOKw4(FamilySymbol familySymbol_0, string string_18, out double double_24, out double double_25, out string string_19)
	{
		double_24 = 0.4;
		double_25 = 0.4;
		string_19 = "Rectangle";
		if (familySymbol_0 != null)
		{
			bool flag = false;
			string text = familySymbol_0.FamilyName.ToLower();
			string text2 = familySymbol_0.Name.ToLower();
			if (text.Contains("tron") || text.Contains("tròn") || text.Contains("circular") || text.Contains("round") || text.Contains("circle") || text.Contains("ellipse"))
			{
				flag = true;
			}
			else if (text2.Contains("tron") || text2.Contains("tròn") || text2.Contains("circular") || text2.Contains("round") || text2.Contains("circle"))
			{
				flag = true;
			}
			else if (Regex.IsMatch(familySymbol_0.Name, "^(D|d|Ø|ø|O|o)\\d+"))
			{
				flag = true;
			}
			string[] array;
			if (flag)
			{
				string_19 = "Circle";
				double num = 0.0;
				array = new string[18]
				{
					"Diameter", "d", "D", "r", "Radius", "Đường kính", "b", "Width", "B", "w",
					"Width/Diameter", "Bề rộng", "Rộng", "h", "Height", "H", "Chiều cao", "Cao"
				};
				foreach (string name in array)
				{
					Parameter parameter = familySymbol_0.LookupParameter(name);
					if (parameter != null && parameter.HasValue)
					{
						double num2 = parameter.AsDouble() * 0.3048;
						if (num2 > 0.0)
						{
							num = num2;
							break;
						}
					}
				}
				if (!(num > 0.0))
				{
					Parameter parameter2 = ((Element)familySymbol_0).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
					if (parameter2 != null && parameter2.HasValue)
					{
						num = parameter2.AsDouble() * 0.3048;
					}
				}
				if (!(num > 0.0))
				{
					Match match = Regex.Match(familySymbol_0.Name, "\\d+");
					if (match.Success && double.TryParse(match.Value, out var result))
					{
						if (result < 100.0)
						{
							result *= 10.0;
						}
						num = result / 1000.0;
					}
				}
				if (num > 0.0)
				{
					double_24 = num;
					double_25 = num;
					return;
				}
			}
			string[] array2 = new string[7] { "b", "Width", "B", "w", "Width/Diameter", "Bề rộng", "Rộng" };
			string[] array3 = new string[6] { "h", "Height", "H", "d", "Chiều cao", "Cao" };
			array = new string[6] { "Diameter", "d", "D", "r", "Radius", "Đường kính" };
			foreach (string name2 in array)
			{
				Parameter parameter3 = familySymbol_0.LookupParameter(name2);
				if (parameter3 != null && parameter3.HasValue)
				{
					double num3 = parameter3.AsDouble() * 0.3048;
					if (num3 > 0.0)
					{
						double_24 = num3;
						double_25 = num3;
						string_19 = "Circle";
						return;
					}
				}
			}
			double num4 = 0.0;
			double num5 = 0.0;
			array = array2;
			foreach (string name3 in array)
			{
				Parameter parameter4 = familySymbol_0.LookupParameter(name3);
				if (parameter4 != null && parameter4.HasValue)
				{
					num4 = parameter4.AsDouble() * 0.3048;
					break;
				}
			}
			array = array3;
			foreach (string name4 in array)
			{
				Parameter parameter5 = familySymbol_0.LookupParameter(name4);
				if (parameter5 != null && parameter5.HasValue)
				{
					num5 = parameter5.AsDouble() * 0.3048;
					break;
				}
			}
			if (!(num4 <= 0.0) && num5 > 0.0)
			{
				double_24 = num4;
				double_25 = num5;
				string_19 = "Rectangle";
				return;
			}
			Parameter parameter6 = ((Element)familySymbol_0).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
			Parameter parameter7 = ((Element)familySymbol_0).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
			if (parameter6 != null && parameter6.HasValue && parameter7 != null && parameter7.HasValue)
			{
				double_24 = parameter6.AsDouble() * 0.3048;
				double_25 = parameter7.AsDouble() * 0.3048;
				string_19 = "Rectangle";
				return;
			}
			if (!(num4 <= 0.0))
			{
				double_24 = num4;
			}
			if (!(num5 <= 0.0))
			{
				double_25 = num5;
			}
			if (!(double_24 <= 0.0) && double_25 > 0.0)
			{
				if (double_24 == double_25 && familySymbol_0.Name.ToLower().Contains(" tròn"))
				{
					string_19 = "Circle";
				}
				else
				{
					string_19 = "Rectangle";
				}
				return;
			}
		}
		if (string.IsNullOrEmpty(string_18))
		{
			return;
		}
		Match match2 = Regex.Match(string_18, "(\\d+)\\s*[xX*/\\u00D7]\\s*(\\d+)");
		if (!match2.Success || !double.TryParse(match2.Groups[1].Value, out var result2) || !double.TryParse(match2.Groups[2].Value, out var result3))
		{
			Match match3 = Regex.Match(string_18, "(?i)\\b(d|c|circle|circular)\\s*(\\d+)");
			if (match3.Success && double.TryParse(match3.Groups[2].Value, out var result4))
			{
				if (!(result4 >= 100.0))
				{
					result4 *= 10.0;
				}
				double_24 = result4 / 1000.0;
				double_25 = result4 / 1000.0;
				string_19 = "Circle";
			}
		}
		else
		{
			if (result2 < 100.0)
			{
				result2 *= 10.0;
			}
			if (!(result3 >= 100.0))
			{
				result3 *= 10.0;
			}
			double_24 = result2 / 1000.0;
			double_25 = result3 / 1000.0;
			string_19 = "Rectangle";
		}
	}

	public void dfO9jjQSpvn()
	{
		double num = 1.0;
		if (SelectedUnit == "Tấn, m")
		{
			num = 0.1;
		}
		else if (SelectedUnit == "kg, m")
		{
			num = 100.0;
		}
		foreach (AnalyticalLoadData item in p9M9NgTPvPN)
		{
			double value = Math.Abs(item.Value1) * num;
			double value2 = Math.Abs(item.Value2) * num;
			if (item.LoadType == "Line")
			{
				item.DisplayValueString = ((item.Value2 != 0.0 && !(Math.Abs(item.Value1 - item.Value2) < 0.001)) ? $"{Math.Round(value, 2)} -> {Math.Round(value2, 2)}" : $"{Math.Round(value, 2)}");
			}
			else
			{
				item.DisplayValueString = $"{Math.Round(value, 2)}";
			}
		}
		foreach (AnalyticalLoadData simulatedLoad in SimulatedLoads)
		{
			double value3 = Math.Abs(simulatedLoad.Value1) * num;
			double value4 = Math.Abs(simulatedLoad.Value2) * num;
			if (simulatedLoad.LoadType == "Line")
			{
				simulatedLoad.DisplayValueString = ((simulatedLoad.Value2 != 0.0 && !(Math.Abs(simulatedLoad.Value1 - simulatedLoad.Value2) < 0.001)) ? $"{Math.Round(value3, 2)} -> {Math.Round(value4, 2)}" : $"{Math.Round(value3, 2)}");
			}
			else
			{
				simulatedLoad.DisplayValueString = $"{Math.Round(value3, 2)}";
			}
		}
	}

	private ElementId yOs9jNum6yA(AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0, ElementId elementId_0)
	{
		try
		{
			if (analyticalToPhysicalAssociationManager_0 == null || !analyticalToPhysicalAssociationManager_0.HasAssociation(elementId_0))
			{
				return ElementId.InvalidElementId;
			}
			ISet<ElementId> associatedElementIds = analyticalToPhysicalAssociationManager_0.GetAssociatedElementIds(elementId_0);
			if (associatedElementIds != null && associatedElementIds.Count > 0)
			{
				return associatedElementIds.First();
			}
		}
		catch
		{
		}
		return ElementId.InvalidElementId;
	}

	private Element O3x9jcxmiHE(AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0, ElementId elementId_0)
	{
		try
		{
			if (analyticalToPhysicalAssociationManager_0 == null || !analyticalToPhysicalAssociationManager_0.HasAssociation(elementId_0))
			{
				return null;
			}
			ISet<ElementId> associatedElementIds = analyticalToPhysicalAssociationManager_0.GetAssociatedElementIds(elementId_0);
			if (associatedElementIds == null || associatedElementIds.Count == 0)
			{
				return null;
			}
			return ssn9NSopYN4.GetElement(associatedElementIds.First());
		}
		catch
		{
			return null;
		}
	}

	private int qGd9jTYlu5A(ElementId elementId_0)
	{
		if (elementId_0 == null)
		{
			return -1;
		}
		return (int)elementId_0.Value;
	}

	private void ip19j393l97()
	{
		Grids.Clear();
		Columns.Clear();
		Beams.Clear();
		Slabs.Clear();
		Walls.Clear();
		Loads.Clear();
		if (SelectedStory == null)
		{
			return;
		}
		double elevation = SelectedStory.Elevation;
		foreach (AnalyticalGridData ysv9N7nio in Ysv9N7nioes)
		{
			Grids.Add(ysv9N7nio);
		}
		foreach (AnalyticalFrameData item in aLl9NOJT2MT)
		{
			if (item.FrameType == "Column")
			{
				double num = Math.Min(item.Z1, item.Z2);
				double num2 = Math.Max(item.Z1, item.Z2);
				bool flag = Math.Abs(num2 - elevation) < 0.3;
				bool flag2 = !(num >= elevation - 0.1) && num2 > elevation + 0.1;
				bool flag3 = false;
				if (!flag && !flag2)
				{
					List<AnalyticalFrameData> list = aLl9NOJT2MT.Where((AnalyticalFrameData fr) => fr.FrameType == "Column").ToList();
					if (list.Count > 0)
					{
						double num3 = list.Min((AnalyticalFrameData fr) => Math.Min(fr.Z1, fr.Z2));
						if (Math.Abs(num - elevation) < 0.3 && Math.Abs(elevation - num3) < 0.3)
						{
							flag3 = true;
						}
					}
				}
				if (flag | flag2 | flag3)
				{
					Columns.Add(item);
				}
			}
			else
			{
				double num4 = (item.Z1 + item.Z2) / 2.0;
				if ((!string.IsNullOrEmpty(item.LevelName) && item.LevelName != "None" && item.LevelName == SelectedStory.Name) | (Math.Abs(num4 - elevation) < 0.5))
				{
					Beams.Add(item);
				}
			}
		}
		foreach (AnalyticalAreaData item2 in WNs9NqWE25l)
		{
			if (!(item2.AreaType == "Wall"))
			{
				double num5 = item2.Points.Average((XYZ p) => p.Z);
				if ((!string.IsNullOrEmpty(item2.LevelName) && item2.LevelName != "None" && item2.LevelName == SelectedStory.Name) | (Math.Abs(num5 - elevation) < 0.5))
				{
					Slabs.Add(item2);
				}
				continue;
			}
			double num6 = item2.Points.Min((XYZ p) => p.Z);
			double num7 = item2.Points.Max((XYZ p) => p.Z);
			if (num6 <= elevation + 0.3 && num7 >= elevation - 0.3)
			{
				Walls.Add(item2);
			}
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (AnalyticalFrameData beam in Beams)
		{
			hashSet.Add(beam.RevitId);
		}
		foreach (AnalyticalAreaData slab in Slabs)
		{
			hashSet.Add(slab.RevitId);
		}
		foreach (AnalyticalLoadData item3 in p9M9NgTPvPN)
		{
			if (hashSet.Contains(item3.ElementId) && (!(item3.LoadType == "Line") || ShowLineLoads) && (!(item3.LoadType == "Area") || ShowAreaLoads) && (!(SelectedLoadCaseName != "Tất cả Case") || !(item3.LoadPattern != SelectedLoadCaseName)))
			{
				Loads.Add(item3);
			}
		}
	}

	private void sqX9jZTOM13()
	{
		ModelErrors.Clear();
		List<AnalyticalModelError> list = new List<AnalyticalModelError>();
		double num = ToleranceMm * 0.001;
		if (IsCheckDuplicateEnabled)
		{
			foreach (IGrouping<string, AnalyticalFrameData> item in (from f in aLl9NOJT2MT
				group f by f.FrameType).ToList())
			{
				List<AnalyticalFrameData> list2 = item.ToList();
				for (int num2 = 0; num2 < list2.Count; num2++)
				{
					AnalyticalFrameData analyticalFrameData2 = list2[num2];
					XYZ xYZ = new XYZ(analyticalFrameData2.X1, analyticalFrameData2.Y1, analyticalFrameData2.Z1);
					XYZ xYZ2 = new XYZ(analyticalFrameData2.X2, analyticalFrameData2.Y2, analyticalFrameData2.Z2);
					for (int num3 = num2 + 1; num3 < list2.Count; num3++)
					{
						AnalyticalFrameData analyticalFrameData3 = list2[num3];
						XYZ source = new XYZ(analyticalFrameData3.X1, analyticalFrameData3.Y1, analyticalFrameData3.Z1);
						XYZ source2 = new XYZ(analyticalFrameData3.X2, analyticalFrameData3.Y2, analyticalFrameData3.Z2);
						if ((!(xYZ.DistanceTo(source) >= 0.01) && !(xYZ2.DistanceTo(source2) >= 0.01)) || (!(xYZ.DistanceTo(source2) >= 0.01) && xYZ2.DistanceTo(source) < 0.01))
						{
							list.Add(new AnalyticalModelError
							{
								ErrorType = ((analyticalFrameData2.FrameType == "Column") ? AnalyticalErrorType.DuplicateColumn : AnalyticalErrorType.DuplicateBeam),
								Description = ((!(analyticalFrameData2.FrameType == "Column")) ? $"Dầm trùng nhau: ID {analyticalFrameData2.RevitId} và ID {analyticalFrameData3.RevitId}" : $"Cột trùng nhau: ID {analyticalFrameData2.RevitId} và ID {analyticalFrameData3.RevitId}"),
								RelatedRevitIds = new List<int> { analyticalFrameData2.RevitId, analyticalFrameData3.RevitId },
								DeviationMm = 0.0,
								ErrorX = analyticalFrameData2.X1,
								ErrorY = analyticalFrameData2.Y1,
								ErrorZ = analyticalFrameData2.Z1
							});
						}
					}
				}
			}
		}
		if (IsCheckDuplicateEnabled)
		{
			for (int num4 = 0; num4 < WNs9NqWE25l.Count; num4++)
			{
				AnalyticalAreaData analyticalAreaData2 = WNs9NqWE25l[num4];
				if (analyticalAreaData2.AreaType != "Slab")
				{
					continue;
				}
				for (int num5 = num4 + 1; num5 < WNs9NqWE25l.Count; num5++)
				{
					AnalyticalAreaData analyticalAreaData3 = WNs9NqWE25l[num5];
					if (analyticalAreaData3.AreaType != "Slab" || analyticalAreaData2.Points.Count != analyticalAreaData3.Points.Count)
					{
						continue;
					}
					bool flag = true;
					foreach (XYZ OQjDsdJpuCB in analyticalAreaData2.Points)
					{
						if (!analyticalAreaData3.Points.Any((XYZ u) => u.DistanceTo(OQjDsdJpuCB) < 0.01))
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						list.Add(new AnalyticalModelError
						{
							ErrorType = AnalyticalErrorType.DuplicateSlab,
							Description = $"Sàn trùng nhau: ID {analyticalAreaData2.RevitId} và ID {analyticalAreaData3.RevitId}",
							RelatedRevitIds = new List<int> { analyticalAreaData2.RevitId, analyticalAreaData3.RevitId },
							DeviationMm = 0.0,
							ErrorX = analyticalAreaData2.Points[0].X,
							ErrorY = analyticalAreaData2.Points[0].Y,
							ErrorZ = analyticalAreaData2.Points[0].Z
						});
					}
				}
			}
		}
		if (IsCheckNodeDisconnectionEnabled)
		{
			foreach (AnalyticalFrameData AwtDsp7QvAD in aLl9NOJT2MT)
			{
				XYZ[] array = new XYZ[2]
				{
					new XYZ(AwtDsp7QvAD.X1, AwtDsp7QvAD.Y1, AwtDsp7QvAD.Z1),
					new XYZ(AwtDsp7QvAD.X2, AwtDsp7QvAD.Y2, AwtDsp7QvAD.Z2)
				};
				for (int num6 = 0; num6 < 2; num6++)
				{
					XYZ kCODHVCErqc = array[num6];
					bool flag2 = false;
					double num7 = double.MaxValue;
					AnalyticalFrameData Ex1Dsz2hE8B = null;
					foreach (AnalyticalFrameData item2 in aLl9NOJT2MT)
					{
						if (item2.RevitId != AwtDsp7QvAD.RevitId)
						{
							XYZ xyz_ = new XYZ(item2.X1, item2.Y1, item2.Z1);
							XYZ xyz_2 = new XYZ(item2.X2, item2.Y2, item2.Z2);
							double num8 = koO9j9LVWaG(kCODHVCErqc, xyz_, xyz_2);
							if (!(num8 >= 0.001))
							{
								flag2 = true;
								break;
							}
							if (num8 < num7)
							{
								num7 = num8;
								Ex1Dsz2hE8B = item2;
							}
						}
					}
					if (!flag2 && num7 <= num && Ex1Dsz2hE8B != null && !list.Any((AnalyticalModelError e) => e.ErrorType == AnalyticalErrorType.NodeDisconnection && e.RelatedRevitIds.Contains(AwtDsp7QvAD.RevitId) && e.RelatedRevitIds.Contains(Ex1Dsz2hE8B.RevitId) && new XYZ(e.ErrorX, e.ErrorY, e.ErrorZ).DistanceTo(kCODHVCErqc) < 0.05))
					{
						list.Add(new AnalyticalModelError
						{
							ErrorType = AnalyticalErrorType.NodeDisconnection,
							Description = $"Lệch nút {Math.Round(num7 * 1000.0, 1)}mm giữa {AwtDsp7QvAD.FrameType} ID {AwtDsp7QvAD.RevitId} và {Ex1Dsz2hE8B.FrameType} ID {Ex1Dsz2hE8B.RevitId}",
							RelatedRevitIds = new List<int> { AwtDsp7QvAD.RevitId, Ex1Dsz2hE8B.RevitId },
							DeviationMm = Math.Round(num7 * 1000.0, 1),
							ErrorX = kCODHVCErqc.X,
							ErrorY = kCODHVCErqc.Y,
							ErrorZ = kCODHVCErqc.Z
						});
					}
				}
			}
		}
		if (IsCheckSlabCornerDeviationEnabled)
		{
			foreach (AnalyticalAreaData slab in WNs9NqWE25l)
			{
				if (slab.AreaType != "Slab")
				{
					continue;
				}
				foreach (XYZ afGDHHIZ8Go in slab.Points)
				{
					bool flag3 = false;
					double num9 = double.MaxValue;
					AnalyticalFrameData vqrDHUnwanW = null;
					foreach (AnalyticalFrameData item3 in aLl9NOJT2MT)
					{
						XYZ xyz_3 = new XYZ(item3.X1, item3.Y1, item3.Z1);
						XYZ xyz_4 = new XYZ(item3.X2, item3.Y2, item3.Z2);
						double num10 = koO9j9LVWaG(afGDHHIZ8Go, xyz_3, xyz_4);
						if (num10 >= 0.001)
						{
							if (num10 < num9)
							{
								num9 = num10;
								vqrDHUnwanW = item3;
							}
							continue;
						}
						flag3 = true;
						break;
					}
					if (!flag3 && num9 <= num && vqrDHUnwanW != null && !list.Any((AnalyticalModelError e) => e.ErrorType == AnalyticalErrorType.SlabCornerDeviation && e.RelatedRevitIds.Contains(slab.RevitId) && e.RelatedRevitIds.Contains(vqrDHUnwanW.RevitId) && new XYZ(e.ErrorX, e.ErrorY, e.ErrorZ).DistanceTo(afGDHHIZ8Go) < 0.05))
					{
						list.Add(new AnalyticalModelError
						{
							ErrorType = AnalyticalErrorType.SlabCornerDeviation,
							Description = $"Lệch góc Sàn {Math.Round(num9 * 1000.0, 1)}mm: Sàn ID {slab.RevitId} và {vqrDHUnwanW.FrameType} ID {vqrDHUnwanW.RevitId}",
							RelatedRevitIds = new List<int> { slab.RevitId, vqrDHUnwanW.RevitId },
							DeviationMm = Math.Round(num9 * 1000.0, 1),
							ErrorX = afGDHHIZ8Go.X,
							ErrorY = afGDHHIZ8Go.Y,
							ErrorZ = afGDHHIZ8Go.Z
						});
					}
				}
			}
		}
		if (IsCheckOrthogonalDeviationEnabled)
		{
			foreach (AnalyticalFrameData item4 in aLl9NOJT2MT)
			{
				if (item4.FrameType != "Beam")
				{
					continue;
				}
				double num11 = item4.X2 - item4.X1;
				double num12 = item4.Y2 - item4.Y1;
				double num13 = Math.Sqrt(num11 * num11 + num12 * num12);
				if (num13 < 0.1)
				{
					continue;
				}
				double num14 = Math.Abs(num11 / num13);
				bool flag4 = false;
				double num15 = 0.0;
				if (num14 <= 0.99 || !(num14 < 0.99999))
				{
					if (num14 > 1E-05 && num14 < 0.05)
					{
						flag4 = true;
						num15 = Math.Round(Math.Asin(num14) * 180.0 / Math.PI, 2);
					}
				}
				else
				{
					flag4 = true;
					num15 = Math.Round(Math.Acos(num14) * 180.0 / Math.PI, 2);
				}
				if (flag4 && num15 > 0.05)
				{
					list.Add(new AnalyticalModelError
					{
						ErrorType = AnalyticalErrorType.NodeDisconnection,
						Description = $"Dầm lệch phương vuông góc {num15}°: Dầm ID {item4.RevitId}",
						RelatedRevitIds = new List<int> { item4.RevitId },
						DeviationMm = 0.0,
						ErrorX = (item4.X1 + item4.X2) / 2.0,
						ErrorY = (item4.Y1 + item4.Y2) / 2.0,
						ErrorZ = (item4.Z1 + item4.Z2) / 2.0
					});
				}
			}
		}
		foreach (AnalyticalModelError item5 in list)
		{
			ModelErrors.Add(item5);
		}
		if (ModelErrors.Count <= 0)
		{
			cGi9m01KI9V("Kiểm tra hoàn tất: Không phát hiện lỗi mô hình.", "Success");
		}
		else
		{
			cGi9m01KI9V($"Kiểm tra hoàn tất: Phát hiện {ModelErrors.Count} lỗi mô hình.", "Warning");
		}
		Uey9mJymtfU();
	}

	private bool qsD9jPW84LQ(AnalyticalModelError analyticalModelError_1)
	{
		try
		{
			if (analyticalModelError_1.RelatedRevitIds.Count >= 2)
			{
				ElementId id = new ElementId(analyticalModelError_1.RelatedRevitIds[0]);
				ElementId elementId = new ElementId(analyticalModelError_1.RelatedRevitIds[1]);
				Element element = ssn9NSopYN4.GetElement(id);
				Element element2 = ssn9NSopYN4.GetElement(elementId);
				if (element == null || element2 == null)
				{
					return false;
				}
				if (analyticalModelError_1.ErrorType == AnalyticalErrorType.DuplicateBeam || analyticalModelError_1.ErrorType == AnalyticalErrorType.DuplicateColumn || analyticalModelError_1.ErrorType == AnalyticalErrorType.DuplicateSlab)
				{
					ssn9NSopYN4.Delete(elementId);
					return true;
				}
				if (analyticalModelError_1.ErrorType != AnalyticalErrorType.NodeDisconnection)
				{
					if (analyticalModelError_1.ErrorType == AnalyticalErrorType.SlabCornerDeviation && element is AnalyticalPanel)
					{
						return false;
					}
					return false;
				}
				AnalyticalMember analyticalMember = element as AnalyticalMember;
				AnalyticalMember analyticalMember2 = element2 as AnalyticalMember;
				if (analyticalMember != null && analyticalMember2 != null)
				{
					Line line = analyticalMember.GetCurve() as Line;
					Line line2 = analyticalMember2.GetCurve() as Line;
					if (line == null || line2 == null)
					{
						return false;
					}
					XYZ endPoint = line.GetEndPoint(0);
					XYZ endPoint2 = line.GetEndPoint(1);
					XYZ endPoint3 = line2.GetEndPoint(0);
					XYZ endPoint4 = line2.GetEndPoint(1);
					double num = endPoint.DistanceTo(endPoint3);
					double num2 = endPoint.DistanceTo(endPoint4);
					double num3 = endPoint2.DistanceTo(endPoint3);
					double num4 = endPoint2.DistanceTo(endPoint4);
					double num5 = Math.Min(Math.Min(num, num2), Math.Min(num3, num4));
					double num6 = ToleranceMm * 0.001;
					if (num5 <= num6)
					{
						XYZ zero = XYZ.Zero;
						((Element)analyticalMember).get_Parameter(BuiltInParameter.ANALYTICAL_ELEMENT_STRUCTURAL_ROLE)?.AsInteger();
						Parameter parameter = ((Element)analyticalMember2).get_Parameter(BuiltInParameter.ANALYTICAL_ELEMENT_STRUCTURAL_ROLE);
						bool flag = parameter != null && parameter.AsInteger() == 1;
						if (num5 != num)
						{
							if (num5 != num2)
							{
								if (num5 != num3)
								{
									if (num5 == num4)
									{
										zero = (flag ? endPoint4 : endPoint2);
										analyticalMember.SetCurve(Line.CreateBound(endPoint, zero));
										analyticalMember2.SetCurve(Line.CreateBound(endPoint3, zero));
									}
								}
								else
								{
									zero = (flag ? endPoint3 : endPoint2);
									analyticalMember.SetCurve(Line.CreateBound(endPoint, zero));
									analyticalMember2.SetCurve(Line.CreateBound(zero, endPoint4));
								}
							}
							else
							{
								zero = ((!flag) ? endPoint : endPoint4);
								analyticalMember.SetCurve(Line.CreateBound(zero, endPoint2));
								analyticalMember2.SetCurve(Line.CreateBound(endPoint3, zero));
							}
						}
						else
						{
							zero = ((!flag) ? endPoint : endPoint3);
							analyticalMember.SetCurve(Line.CreateBound(zero, endPoint2));
							analyticalMember2.SetCurve(Line.CreateBound(zero, endPoint4));
						}
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private void hLD9jRhIjXi(Element element_0, ElementId elementId_0)
	{
		if (element_0 == null || elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return;
		}
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.LEVEL_PARAM);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(elementId_0);
				return;
			}
		}
		catch
		{
		}
		try
		{
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.FAMILY_LEVEL_PARAM);
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				parameter2.Set(elementId_0);
				return;
			}
		}
		catch
		{
		}
		try
		{
			Parameter parameter3 = element_0.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
			if (parameter3 != null && !parameter3.IsReadOnly)
			{
				parameter3.Set(elementId_0);
			}
		}
		catch
		{
		}
	}

	public void iPw9jJIyS0i(UIDocument uidocument_1)
	{
		if (DrawBeamStartPt == null || DrawBeamEndPt == null)
		{
			return;
		}
		try
		{
			using (Transaction transaction = new Transaction(ssn9NSopYN4, "HT: Ve dam moi"))
			{
				transaction.Start();
				double num = PRn9jU1LVNg();
				XYZ xYZ = new XYZ(DrawBeamStartPt.X / 0.3048, DrawBeamStartPt.Y / 0.3048, DrawBeamStartPt.Z / 0.3048 + num);
				XYZ xYZ2 = new XYZ(DrawBeamEndPt.X / 0.3048, DrawBeamEndPt.Y / 0.3048, DrawBeamEndPt.Z / 0.3048 + num);
				if (xYZ.DistanceTo(xYZ2) >= 0.01)
				{
					Curve curve = Line.CreateBound(xYZ, xYZ2);
					AnalyticalMember analyticalMember = AnalyticalMember.Create(ssn9NSopYN4, curve);
					if (analyticalMember != null)
					{
						oGv9NWTAfMW.Push(analyticalMember.Id);
						analyticalMember.StructuralRole = AnalyticalStructuralRole.StructuralRoleBeam;
						if (SelectedStory != null)
						{
							Level level = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault((Level level_0) => level_0.Name == SelectedStory.Name);
							if (level != null)
							{
								hLD9jRhIjXi(analyticalMember, level.Id);
							}
						}
						ElementId elementId = new ElementId(DrawBeamSectionId);
						if (elementId != ElementId.InvalidElementId)
						{
							try
							{
								analyticalMember.SectionTypeId = elementId;
							}
							catch
							{
							}
						}
						ElementId elementId2 = new ElementId(DrawBeamMaterialId);
						if (elementId2 != ElementId.InvalidElementId)
						{
							((Element)analyticalMember).get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM)?.Set(elementId2);
						}
					}
				}
				transaction.Commit();
			}
			BuH9moggZjw(uidocument_1);
			cGi9m01KI9V("Da ve dam moi thanh cong.", "Success");
		}
		catch (Exception ex)
		{
			cGi9m01KI9V("Loi khi ve dam: " + ex.Message, "Error");
		}
	}

	public void fHU9jDDZI4S(UIDocument uidocument_1)
	{
		if (DrawPanelPoints == null || DrawPanelPoints.Count < 3)
		{
			return;
		}
		try
		{
			using (Transaction transaction = new Transaction(ssn9NSopYN4, "HT: Ve san moi"))
			{
				transaction.Start();
				double num = PRn9jU1LVNg();
				CurveLoop curveLoop = new CurveLoop();
				for (int i = 0; i < DrawPanelPoints.Count; i++)
				{
					XYZ xYZ = new XYZ(DrawPanelPoints[i].X / 0.3048, DrawPanelPoints[i].Y / 0.3048, DrawPanelPoints[i].Z / 0.3048 + num);
					XYZ xYZ2 = new XYZ(DrawPanelPoints[(i + 1) % DrawPanelPoints.Count].X / 0.3048, DrawPanelPoints[(i + 1) % DrawPanelPoints.Count].Y / 0.3048, DrawPanelPoints[(i + 1) % DrawPanelPoints.Count].Z / 0.3048 + num);
					if (!(xYZ.DistanceTo(xYZ2) <= 0.001))
					{
						curveLoop.Append(Line.CreateBound(xYZ, xYZ2));
					}
				}
				if (!curveLoop.IsOpen())
				{
					AnalyticalPanel analyticalPanel = AnalyticalPanel.Create(ssn9NSopYN4, curveLoop);
					if (analyticalPanel != null)
					{
						oGv9NWTAfMW.Push(analyticalPanel.Id);
						analyticalPanel.StructuralRole = AnalyticalStructuralRole.StructuralRoleFloor;
						try
						{
							analyticalPanel.Thickness = DrawPanelThickness / 0.3048;
						}
						catch
						{
						}
						if (SelectedStory != null)
						{
							Level level = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault((Level level_0) => level_0.Name == SelectedStory.Name);
							if (level != null)
							{
								hLD9jRhIjXi(analyticalPanel, level.Id);
							}
						}
						ElementId elementId = new ElementId(DrawPanelMaterialId);
						if (elementId != ElementId.InvalidElementId)
						{
							((Element)analyticalPanel).get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM)?.Set(elementId);
						}
					}
				}
				transaction.Commit();
			}
			BuH9moggZjw(uidocument_1);
			cGi9m01KI9V("Da ve san moi thanh cong.", "Success");
		}
		catch (Exception ex)
		{
			cGi9m01KI9V("Loi khi ve san: " + ex.Message, "Error");
		}
	}

	public void zwN9jbA5eHK(UIDocument uidocument_1)
	{
		if (oGv9NWTAfMW.Count != 0)
		{
			try
			{
				using (Transaction transaction = new Transaction(ssn9NSopYN4, "HT: Undo ve dam/san"))
				{
					transaction.Start();
					ElementId elementId = oGv9NWTAfMW.Pop();
					if (ssn9NSopYN4.GetElement(elementId) != null)
					{
						ssn9NSopYN4.Delete(elementId);
						transaction.Commit();
						cGi9m01KI9V("Da Undo: Xoa cau kien vua tao.", "Success");
					}
					else
					{
						transaction.RollBack();
						cGi9m01KI9V("Cau kien vua tao khong con ton tai de Undo.", "Warning");
					}
				}
				BuH9moggZjw(uidocument_1);
				Uey9mJymtfU();
				return;
			}
			catch (Exception ex)
			{
				cGi9m01KI9V("Loi khi Undo: " + ex.Message, "Error");
				return;
			}
		}
		cGi9m01KI9V("Khong co thao tac nao de Undo.", "Warning");
	}

	public void Pe69jvUNq7s()
	{
		if (ip19Tal6K6C.Count > 0)
		{
			List<AnalyticalLoadData> list = ip19Tal6K6C.Pop();
			SimulatedLoads.Clear();
			foreach (AnalyticalLoadData item in list)
			{
				SimulatedLoads.Add(item);
			}
			FnA9mvFUjOF();
			Uey9mJymtfU();
			cGi9m01KI9V("Đã Undo thao tác giả lập tải.", "Success");
		}
		else
		{
			FLT9m2cXlgm(AnalyticalManagerRequestId.UndoLastAction);
		}
	}

	public void VGR9jBqUauS(UIDocument uidocument_1)
	{
		if (ShiftBeamRevitId == -1)
		{
			return;
		}
		try
		{
			using (Transaction transaction = new Transaction(ssn9NSopYN4, "HT: Dich chuyen dam"))
			{
				transaction.Start();
				ElementId id = new ElementId(ShiftBeamRevitId);
				if (ssn9NSopYN4.GetElement(id) is AnalyticalMember analyticalMember && analyticalMember.GetCurve() is Line line)
				{
					XYZ source = new XYZ(ShiftBeamDx / 0.3048, ShiftBeamDy / 0.3048, 0.0);
					XYZ endpoint = line.GetEndPoint(0).Add(source);
					XYZ endpoint2 = line.GetEndPoint(1).Add(source);
					Curve curve = Line.CreateBound(endpoint, endpoint2);
					analyticalMember.SetCurve(curve);
				}
				transaction.Commit();
			}
			BuH9moggZjw(uidocument_1);
			cGi9m01KI9V("Da dich chuyen dam thanh cong.", "Success");
		}
		catch (Exception ex)
		{
			cGi9m01KI9V("Loi khi dich chuyen dam: " + ex.Message, "Error");
		}
	}

	private void Sa29jGxL5Ub(object object_3)
	{
		if (SelectedLink == null)
		{
			MessageBox.Show("Vui long chon Link Revit truoc khi quet.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		cGi9m01KI9V("Dang quet va chay gia lap tai tuong...");
		try
		{
			List<ElementId> list = new List<ElementId>();
			if (!(ScanRangeOption == "Current"))
			{
				List<ElementId> collection = (from Level l in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(Level))
					select l.Id).ToList();
				list.AddRange(collection);
			}
			else
			{
				Level level = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault((Level level_0) => level_0.Name == SelectedStory.Name);
				if (level == null)
				{
					MessageBox.Show("Khong tim thay Level tuong ung voi Story '" + SelectedStory.Name + "' trong mo hinh.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					return;
				}
				list.Add(level.Id);
			}
			if (list.Count != 0)
			{
				WallLoadFromLinkService wallLoadFromLinkService2 = new WallLoadFromLinkService(ssn9NSopYN4);
				List<WallTypeLoadConfig> list2 = wallLoadFromLinkService2.DIR9bIqh9mj(SelectedLink, list);
				if (list2.Count == 0)
				{
					cGi9m01KI9V("Khong tim thay tuong nao trong Link o cac tang da chon.", "Warning");
					return;
				}
				WallLoadFromLinkService.WqJ9bqmjw2x(list2, QuickWallConfigs);
				WallTypeConfigs.Clear();
				foreach (WallTypeLoadConfig item in list2)
				{
					item.PropertyChanged -= OGn9j223XZe;
					item.PropertyChanged += OGn9j223XZe;
					WallTypeConfigs.Add(item);
				}
				List<WallOnBeamItem> list3 = (QPX9Th9R3oF = wallLoadFromLinkService2.sg79bygtW0A(SelectedLink, list, list2, IsSkipBaseLoad, SkipBaseElevationMm, QuickWallBeamSubHeight, GlobalDoorCoefficient));
				try
				{
					using StreamWriter streamWriter = new StreamWriter("f:\\00_HtCode\\wall_scan_log.txt", append: false, Encoding.UTF8);
					streamWriter.WriteLine("=== WALL SCAN LOG ===");
					streamWriter.WriteLine($"Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
					streamWriter.WriteLine($"Total analyzed items returned by service: {list3.Count}");
					streamWriter.WriteLine($"IsSkipBaseLoad: {IsSkipBaseLoad}, SkipBaseElevationMm: {SkipBaseElevationMm}");
					streamWriter.WriteLine($"QuickWallBeamSubHeight: {QuickWallBeamSubHeight}, GlobalDoorCoefficient: {GlobalDoorCoefficient}");
					streamWriter.WriteLine("\n--- DETAILED ANALYZED ITEMS ---");
					foreach (WallOnBeamItem item2 in list3)
					{
						streamWriter.WriteLine($"- WallId: {item2.WallIdInLink.bqynAg4Pog4()}, Type: {item2.WallTypeName}, Level: {item2.LevelName}, LevelElev: {item2.LevelElevationFeet * 304.8}mm, Length: {item2.WallLength}mm, Height: {item2.WallHeight}mm, LineLoad: {item2.LineLoad}kN/m, AreaLoad: {item2.AreaLoad}kN/m2");
						streamWriter.WriteLine($"  StartPt: ({item2.StartPoint.X * 304.8:F0}, {item2.StartPoint.Y * 304.8:F0}, {item2.StartPoint.Z * 304.8:F0}) mm");
						streamWriter.WriteLine($"  EndPt:   ({item2.EndPoint.X * 304.8:F0}, {item2.EndPoint.Y * 304.8:F0}, {item2.EndPoint.Z * 304.8:F0}) mm");
						streamWriter.WriteLine($"  OpeningsCount: {item2.OpeningsBBox.Count}, DoorCoeff: {item2.DoorCoefficient}");
						double num = item2.LevelElevationFeet * 0.3048;
						XYZ xYZ = new XYZ(item2.StartPoint.X * 0.3048, item2.StartPoint.Y * 0.3048, num);
						XYZ xYZ2 = new XYZ(item2.EndPoint.X * 0.3048, item2.EndPoint.Y * 0.3048, num);
						XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
						AnalyticalFrameData analyticalFrameData2 = null;
						double num2 = double.MaxValue;
						foreach (AnalyticalFrameData item3 in aLl9NOJT2MT.Where((AnalyticalFrameData f) => f.FrameType == "Beam"))
						{
							double num3 = (item3.Z1 + item3.Z2) / 2.0;
							if (Math.Abs(num3 - num) > 0.4)
							{
								continue;
							}
							XYZ xYZ4 = new XYZ(item3.X1, item3.Y1, num3);
							XYZ xYZ5 = new XYZ(item3.X2, item3.Y2, num3);
							XYZ source = (xYZ5 - xYZ4).Normalize();
							if (!(Math.Abs(xYZ3.DotProduct(source)) < 0.7))
							{
								XYZ xyz_ = (xYZ + xYZ2) * 0.5;
								double num4 = koO9j9LVWaG(xyz_, xYZ4, xYZ5);
								if (num4 < num2)
								{
									num2 = num4;
									analyticalFrameData2 = item3;
								}
							}
						}
						if (analyticalFrameData2 == null)
						{
							streamWriter.WriteLine("  -> No Closest Beam Found!");
							continue;
						}
						streamWriter.WriteLine($"  -> Closest Beam ID: {analyticalFrameData2.RevitId}, Dist: {num2 * 1000.0:F0}mm, Geom: ({analyticalFrameData2.X1 * 1000.0:F0}, {analyticalFrameData2.Y1 * 1000.0:F0}) -> ({analyticalFrameData2.X2 * 1000.0:F0}, {analyticalFrameData2.Y2 * 1000.0:F0})");
					}
					Document linkDocument = SelectedLink.GetLinkDocument();
					if (linkDocument != null)
					{
						List<Wall> list4 = new FilteredElementCollector(linkDocument).OfCategory(BuiltInCategory.OST_Walls).OfClass(typeof(Wall)).WhereElementIsNotElementType()
							.Cast<Wall>()
							.ToList();
						streamWriter.WriteLine("ScanRangeOption: " + ScanRangeOption);
						streamWriter.WriteLine($"\n--- ALL BASIC WALLS IN LINK DOCUMENT (Total: {list4.Count}) ---");
						foreach (Wall item4 in list4)
						{
							if (item4.WallType.Kind == WallKind.Basic)
							{
								Parameter parameter = ((Element)item4).get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
								Level level2 = ((parameter == null) ? null : (linkDocument.GetElement(parameter.AsElementId()) as Level));
								double num5 = ((Element)item4).get_Parameter(BuiltInParameter.WALL_BASE_OFFSET)?.AsDouble() ?? 0.0;
								double num6 = (level2?.Elevation ?? 0.0) + num5 + SelectedLink.GetTotalTransform().Origin.Z;
								double value = UnitUtils.ConvertFromInternalUnits(item4.WallType.Width, UnitTypeId.Millimeters);
								string value2 = ((item4.Location is LocationCurve locationCurve) ? $"({locationCurve.Curve.GetEndPoint(0).X * 304.8:F0}, {locationCurve.Curve.GetEndPoint(0).Y * 304.8:F0}) -> ({locationCurve.Curve.GetEndPoint(1).X * 304.8:F0}, {locationCurve.Curve.GetEndPoint(1).Y * 304.8:F0})" : "No LocationCurve");
								streamWriter.WriteLine($"- ID: {item4.Id.bqynAg4Pog4()}, Type: {item4.WallType.Name}, BaseLevel: {level2?.Name}, BaseOffset: {num5 * 304.8:F0}mm, ElevHost: {num6 * 304.8:F0}mm, Thick: {value:F0}mm, Geom: {value2}");
							}
						}
					}
				}
				catch (Exception)
				{
				}
				PrV9jKxrklj();
				int value3 = list2.Sum((WallTypeLoadConfig w) => w.Count);
				int value4 = Enumerable.Count(list2, (WallTypeLoadConfig w) => w.MappedAreaLoad > 0.0);
				LinkScanStatus = $"Quet thanh cong {value3} tuong tu Link.\nKhop {value4}/{list2.Count} cau tao.\nTao {SimulatedLoads.Count} tai gia lap.";
				cGi9m01KI9V("Chay gia lap tai tuong hoan tat.", "Success");
			}
			else
			{
				cGi9m01KI9V("Khong tim thay tang nao de quet.", "Warning");
			}
		}
		catch (Exception ex2)
		{
			cGi9m01KI9V("Loi gia lap: " + ex2.Message, "Error");
			MessageBox.Show("Loi chay gia lap: " + ex2.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void puK9jhlSnRY(object object_3)
	{
		if (SelectedCadLink != null)
		{
			cGi9m01KI9V("Dang quet va chay gia lap tai tuong tu CAD...");
			try
			{
				List<ElementId> list = new List<ElementId>();
				if (SelectedStory != null)
				{
					Level level = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault((Level level_0) => level_0.Name == SelectedStory.Name);
					if (level != null)
					{
						list.Add(level.Id);
					}
				}
				if (list.Count == 0)
				{
					if (SelectedCadLink.Instance.LevelId != ElementId.InvalidElementId)
					{
						list.Add(SelectedCadLink.Instance.LevelId);
					}
					else if (ssn9NSopYN4.ActiveView.GenLevel != null)
					{
						list.Add(ssn9NSopYN4.ActiveView.GenLevel.Id);
					}
				}
				if (list.Count == 0)
				{
					MessageBox.Show("File CAD khong thuoc Level nao va View hien tai khong co Level. Khong the phan tich.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					return;
				}
				string text = SelectedCadLink.SelectedLayer?.Name;
				string text2 = SelectedCadLink.SelectedDoorLayer?.Name;
				if (text2 != null && (text2.StartsWith("<") || string.Equals(text2, text, StringComparison.OrdinalIgnoreCase)))
				{
					text2 = null;
				}
				string text3 = SelectedCadLink.SelectedWindowLayer?.Name;
				if (text3 != null && (text3.StartsWith("<") || string.Equals(text3, text, StringComparison.OrdinalIgnoreCase)))
				{
					text3 = null;
				}
				string text4 = SelectedCadLink.SelectedColumnLayer?.Name;
				if (text4 != null && (text4.StartsWith("<") || string.Equals(text4, text, StringComparison.OrdinalIgnoreCase)))
				{
					text4 = null;
				}
				List<WallOnBeamItem> collection = new CadWallScanner(ssn9NSopYN4).YZ19bZOQTVl(SelectedCadLink.Instance, list, text, text2, text3, text4, IsSingleCenterlineMode, SingleCenterlineThicknessMm, QuickWallBeamSubHeight, GlobalDoorCoefficient, 0.0);
				AnalyticalStoryData selectedStory = SelectedStory;
				object obj;
				if (selectedStory != null)
				{
					obj = selectedStory.Name;
					if (obj != null)
					{
						goto IL_014b;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_014b;
				IL_014b:
				string XdBDHiyg1aO = (string)obj;
				if (!string.IsNullOrEmpty(XdBDHiyg1aO))
				{
					QPX9Th9R3oF.RemoveAll((WallOnBeamItem w) => w.LevelName == XdBDHiyg1aO);
				}
				QPX9Th9R3oF.AddRange(collection);
				Dictionary<string, WallTypeLoadConfig> dictionary = new Dictionary<string, WallTypeLoadConfig>();
				foreach (WallTypeLoadConfig wallTypeConfig in WallTypeConfigs)
				{
					wallTypeConfig.PropertyChanged -= OGn9j223XZe;
					if (!string.IsNullOrEmpty(wallTypeConfig.WallTypeName) && !dictionary.ContainsKey(wallTypeConfig.WallTypeName))
					{
						dictionary[wallTypeConfig.WallTypeName] = wallTypeConfig;
					}
				}
				WallTypeConfigs.Clear();
				double num = wQ09jYSy3Oo();
				foreach (WallOnBeamItem item in QPX9Th9R3oF)
				{
					double num2 = ((item.LevelName == XdBDHiyg1aO && !(QuickWallHeight <= 0.0)) ? QuickWallHeight : hMn9jwLjPJC(item.LevelName)) - QuickWallBeamSubHeight;
					if (!(num2 >= 0.0))
					{
						num2 = 0.0;
					}
					item.WallHeight = Math.Round(num2, 0);
					double thickness = item.Thickness;
					bool flag = (item.WallTypeName ?? "").StartsWith("CAD Cua") || eFI9jF28Rnw(item.WallTypeName);
					AnalyticalWallLoadConfig analyticalWallLoadConfig = Kkv9jpwKvyJ(thickness, bool_30: true);
					item.WallTypeName = t0V9jtAgwLs(analyticalWallLoadConfig, thickness, flag);
					item.DoorCoefficient = (flag ? num : 1.0);
					if (!dictionary.TryGetValue(item.WallTypeName, out var value) || !(value.MappedAreaLoad > 0.0))
					{
						double num3 = (analyticalWallLoadConfig ?? Kkv9jpwKvyJ(thickness, bool_30: false))?.GetAreaLoadTC() ?? 0.0;
						item.AreaLoad = ((num3 <= 0.0) ? PQN9jdocUNI(thickness) : num3);
					}
					else
					{
						item.AreaLoad = value.MappedAreaLoad;
					}
					item.BaseLineLoad = Math.Round(item.AreaLoad * (item.WallHeight / 1000.0), 2);
					item.LineLoad = Math.Round(item.BaseLineLoad * item.DoorCoefficient, 2);
				}
				foreach (IGrouping<string, WallOnBeamItem> item2 in (from x in QPX9Th9R3oF
					group x by x.WallTypeName ?? "").ToList())
				{
					WallOnBeamItem wallOnBeamItem = item2.First();
					dictionary.TryGetValue(item2.Key, out var value2);
					object obj2;
					if (value2 == null || string.IsNullOrEmpty(value2.MatchedConfigName))
					{
						AnalyticalWallLoadConfig analyticalWallLoadConfig2 = Kkv9jpwKvyJ(wallOnBeamItem.Thickness, bool_30: false);
						if (analyticalWallLoadConfig2 == null)
						{
							obj2 = null;
						}
						else
						{
							obj2 = analyticalWallLoadConfig2.TenCauTao;
							if (obj2 != null)
							{
								goto IL_0487;
							}
						}
						obj2 = "";
					}
					else
					{
						obj2 = value2.MatchedConfigName;
					}
					goto IL_0487;
					IL_0487:
					string matchedConfigName = (string)obj2;
					WallTypeLoadConfig iCLZ2Z9vBhPGQpeMINk7 = new WallTypeLoadConfig
					{
						WallTypeName = item2.Key,
						Thickness = wallOnBeamItem.Thickness,
						DefaultHeight = Math.Round(item2.Average((WallOnBeamItem x) => x.WallHeight), 0),
						Count = item2.Count(),
						MatchedConfigName = matchedConfigName,
						MappedAreaLoad = wallOnBeamItem.AreaLoad,
						IsChecked = (value2?.IsChecked ?? true)
					};
					if (!iCLZ2Z9vBhPGQpeMINk7.IsChecked)
					{
						foreach (WallOnBeamItem item3 in item2)
						{
							item3.LineLoad = 0.0;
						}
					}
					iCLZ2Z9vBhPGQpeMINk7.PropertyChanged -= OGn9j223XZe;
					iCLZ2Z9vBhPGQpeMINk7.PropertyChanged += OGn9j223XZe;
					WallTypeConfigs.Add(iCLZ2Z9vBhPGQpeMINk7);
				}
				OnPropertyChanged("BatchWallTypePreview");
				PrV9jKxrklj();
				int value3 = WallTypeConfigs.Sum((WallTypeLoadConfig w) => w.Count);
				int value4 = Enumerable.Count(WallTypeConfigs, (WallTypeLoadConfig w) => w.MappedAreaLoad > 0.0);
				LinkScanStatus = $"Quet thanh cong {value3} tuong tu CAD Link.\nKhop {value4}/{WallTypeConfigs.Count} cau tao.\nTao {SimulatedLoads.Count} tai gia lap.";
				cGi9m01KI9V("Chay gia lap tai tuong tu CAD hoan tat.", "Success");
				return;
			}
			catch (Exception ex)
			{
				cGi9m01KI9V("Loi gia lap CAD: " + ex.Message, "Error");
				MessageBox.Show("Loi chay gia lap CAD: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Vui long chon Link CAD truoc.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	public double hMn9jwLjPJC(string string_18)
	{
		if (!string.IsNullOrEmpty(string_18))
		{
			List<Level> list = (from Level l in new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(Level))
				orderby l.Elevation
				select l).ToList();
			Level rj5DHxeiF67 = list.FirstOrDefault((Level l) => l.Name == string_18);
			if (rj5DHxeiF67 != null)
			{
				int num = list.FindIndex((Level l) => l.Id == rj5DHxeiF67.Id);
				if (num >= 0 && num < list.Count - 1)
				{
					return UnitUtils.ConvertFromInternalUnits(list[num + 1].Elevation - rj5DHxeiF67.Elevation, UnitTypeId.Millimeters);
				}
				if (num > 0)
				{
					return UnitUtils.ConvertFromInternalUnits(rj5DHxeiF67.Elevation - list[num - 1].Elevation, UnitTypeId.Millimeters);
				}
			}
			AnalyticalStoryData analyticalStoryData = Stories.FirstOrDefault((AnalyticalStoryData s) => s.Name == string_18);
			if (analyticalStoryData == null || !(analyticalStoryData.Height > 0.0))
			{
				return 3300.0;
			}
			return analyticalStoryData.Height * 1000.0;
		}
		return 3300.0;
	}

	public bool lOY9jQbltyd(AnalyticalMember analyticalMember_0)
	{
		if (analyticalMember_0 != null)
		{
			Parameter parameter = ((Element)analyticalMember_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (parameter == null || !parameter.HasValue || !(parameter.AsString() == "HT_NoneBeam"))
			{
				ElementId typeId = analyticalMember_0.GetTypeId();
				if (typeId != ElementId.InvalidElementId)
				{
					Element element = analyticalMember_0.Document.GetElement(typeId);
					if (element != null && element.Name.IndexOf("None", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
				}
				if (analyticalMember_0.Name.IndexOf("None", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public bool yD49j6gokg0(AnalyticalFrameData analyticalFrameData_0)
	{
		if (analyticalFrameData_0 == null)
		{
			return false;
		}
		try
		{
			ElementId id = new ElementId(analyticalFrameData_0.RevitId);
			if (ssn9NSopYN4.GetElement(id) is AnalyticalMember analyticalMember_ && lOY9jQbltyd(analyticalMember_))
			{
				return true;
			}
		}
		catch
		{
		}
		if (analyticalFrameData_0.Name == null || analyticalFrameData_0.Name.IndexOf("None", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (analyticalFrameData_0.SectionName == null || analyticalFrameData_0.SectionName.IndexOf("None", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return false;
			}
			return true;
		}
		return true;
	}

	private bool UFn9jrimfAI(XYZ xyz_4, List<XYZ> list_16)
	{
		if (list_16 == null || list_16.Count < 3)
		{
			return false;
		}
		bool flag = false;
		int count = list_16.Count;
		for (int i = 0; i < count; i++)
		{
			XYZ xYZ = list_16[i];
			XYZ xYZ2 = list_16[(i + 1) % count];
			if (xYZ.Y > xyz_4.Y != xYZ2.Y > xyz_4.Y && xyz_4.X < (xYZ2.X - xYZ.X) * (xyz_4.Y - xYZ.Y) / (xYZ2.Y - xYZ.Y) + xYZ.X)
			{
				flag = !flag;
			}
		}
		return flag;
	}

	private double cLm9jXn4OsG(XYZ xyz_4, XYZ xyz_5, XYZ xyz_6)
	{
		double num = (xyz_6.X - xyz_5.X) * (xyz_6.X - xyz_5.X) + (xyz_6.Y - xyz_5.Y) * (xyz_6.Y - xyz_5.Y);
		if (num >= 1E-06)
		{
			double val = ((xyz_4.X - xyz_5.X) * (xyz_6.X - xyz_5.X) + (xyz_4.Y - xyz_5.Y) * (xyz_6.Y - xyz_5.Y)) / num;
			val = Math.Max(0.0, Math.Min(1.0, val));
			double num2 = xyz_5.X + val * (xyz_6.X - xyz_5.X);
			double num3 = xyz_5.Y + val * (xyz_6.Y - xyz_5.Y);
			return Math.Sqrt((xyz_4.X - num2) * (xyz_4.X - num2) + (xyz_4.Y - num3) * (xyz_4.Y - num3));
		}
		return Math.Sqrt((xyz_4.X - xyz_5.X) * (xyz_4.X - xyz_5.X) + (xyz_4.Y - xyz_5.Y) * (xyz_4.Y - xyz_5.Y));
	}

	private bool Ogl9j0BZjjt(XYZ xyz_4, XYZ xyz_5, double double_24)
	{
		XYZ xYZ = (xyz_4 + xyz_5) * 0.5;
		foreach (AnalyticalAreaData item in WNs9NqWE25l.Where((AnalyticalAreaData a) => a.AreaType == "Slab"))
		{
			if (Math.Abs(item.LevelElevation - double_24) > 0.3 || item.Points == null || item.Points.Count < 3)
			{
				continue;
			}
			double num = item.Points.Min((XYZ p) => p.X) - 0.2;
			double num2 = item.Points.Max((XYZ p) => p.X) + 0.2;
			double num3 = item.Points.Min((XYZ p) => p.Y) - 0.2;
			double num4 = item.Points.Max((XYZ p) => p.Y) + 0.2;
			if (!(xYZ.X >= num) || !(xYZ.X <= num2) || !(xYZ.Y >= num3) || xYZ.Y > num4)
			{
				continue;
			}
			if (UFn9jrimfAI(xYZ, item.Points))
			{
				return true;
			}
			for (int num5 = 0; num5 < item.Points.Count; num5++)
			{
				XYZ xyz_6 = item.Points[num5];
				XYZ xyz_7 = item.Points[(num5 + 1) % item.Points.Count];
				if (cLm9jXn4OsG(xYZ, xyz_6, xyz_7) < 0.25)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OGn9j223XZe(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "MatchedConfigName")
		{
			WallTypeLoadConfig PedDHjYcwXf = sender as WallTypeLoadConfig;
			if (PedDHjYcwXf != null && QuickWallConfigs != null)
			{
				AnalyticalWallLoadConfig analyticalWallLoadConfig = QuickWallConfigs.FirstOrDefault((AnalyticalWallLoadConfig c) => c.TenCauTao == PedDHjYcwXf.MatchedConfigName);
				if (analyticalWallLoadConfig != null)
				{
					PedDHjYcwXf.MappedAreaLoad = analyticalWallLoadConfig.GetAreaLoadTC();
				}
			}
			OnPropertyChanged("BatchWallTypePreview");
		}
		if (e.PropertyName == "MappedAreaLoad")
		{
			WallTypeLoadConfig POYDHcOfkSj = sender as WallTypeLoadConfig;
			if (POYDHcOfkSj != null)
			{
				List<WallOnBeamItem> list = QPX9Th9R3oF.Where((WallOnBeamItem i) => i.WallTypeName == POYDHcOfkSj.WallTypeName).ToList();
				bool flag = POYDHcOfkSj.IsChecked && list.Any((WallOnBeamItem i) => i.LineLoad <= 0.0);
				foreach (WallOnBeamItem item in list)
				{
					hMC9NsMqNio(item, POYDHcOfkSj.MappedAreaLoad, POYDHcOfkSj.IsChecked);
				}
				if (list.Any((WallOnBeamItem i) => i.LineLoad <= 0.0))
				{
					flag = true;
				}
				if (flag)
				{
					PrV9jKxrklj();
				}
				else
				{
					aRM9NUy2Ase(list);
					dVB9NLfWyvo(POYDHcOfkSj);
					dfO9jjQSpvn();
					Uey9mJymtfU();
				}
				OnPropertyChanged("BatchWallTypePreview");
				int value = WallTypeConfigs.Sum((WallTypeLoadConfig w) => w.Count);
				int value2 = Enumerable.Count(WallTypeConfigs, (WallTypeLoadConfig w) => !(w.MappedAreaLoad <= 0.0) && w.IsChecked);
				LinkScanStatus = $"Quet thanh cong {value} tuong tu Link.\nKhop {value2}/{WallTypeConfigs.Count} cau tao.\nTao {SimulatedLoads.Count} tai gia lap.";
			}
		}
		if (!(e.PropertyName == "IsChecked"))
		{
			return;
		}
		WallTypeLoadConfig fkRDH3r6uAg = sender as WallTypeLoadConfig;
		if (fkRDH3r6uAg == null)
		{
			return;
		}
		foreach (WallOnBeamItem item2 in QPX9Th9R3oF.Where((WallOnBeamItem i) => i.WallTypeName == fkRDH3r6uAg.WallTypeName))
		{
			if (!fkRDH3r6uAg.IsChecked)
			{
				item2.LineLoad = 0.0;
				continue;
			}
			item2.BaseLineLoad = Math.Round(fkRDH3r6uAg.MappedAreaLoad * (item2.WallHeight / 1000.0), 2);
			item2.LineLoad = Math.Round(item2.BaseLineLoad * item2.DoorCoefficient, 2);
		}
		PrV9jKxrklj();
		int value3 = WallTypeConfigs.Sum((WallTypeLoadConfig w) => w.Count);
		int value4 = Enumerable.Count(WallTypeConfigs, (WallTypeLoadConfig w) => !(w.MappedAreaLoad <= 0.0) && w.IsChecked);
		LinkScanStatus = $"Quet thanh cong {value3} tuong tu Link.\nKhop {value4}/{WallTypeConfigs.Count} cau tao.\nTao {SimulatedLoads.Count} tai gia lap.";
	}

	private void Gbj9jfvTkeX(object object_3)
	{
		List<AnalyticalLoadData> list = SelectedLoadsList.Where((AnalyticalLoadData l) => l.IsSimulated).ToList();
		if (list.Count <= 0)
		{
			if (SimulatedLoads.Count > 0)
			{
				qEa9mGhiXIm();
				SimulatedLoads.Clear();
				QPX9Th9R3oF.Clear();
				FnA9mvFUjOF();
				LinkScanStatus = "Da xoa sach tai gia lap.";
				Uey9mJymtfU();
				cGi9m01KI9V("Đã xóa toàn bộ tải trọng giả lập.", "Success");
			}
			return;
		}
		qEa9mGhiXIm();
		foreach (AnalyticalLoadData item in list)
		{
			SimulatedLoads.Remove(item);
		}
		FnA9mvFUjOF();
		Uey9mJymtfU();
		cGi9m01KI9V($"Đã xóa {list.Count} tải giả lập được chọn.", "Success");
	}

	private void W839jIgqcgp(object object_3)
	{
		if (SimulatedLoads.Count != 0)
		{
			if (SelectedNewLoadCase != null)
			{
				cGi9m01KI9V("Dang gan tai gia lap vao mo hinh...");
				FLT9m2cXlgm(AnalyticalManagerRequestId.ApplySimulatedLoads);
			}
			else
			{
				MessageBox.Show("Vui long chon Load Case ket cau de gan.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		else
		{
			MessageBox.Show("Chua co tai trong gia lap nao. Vui long bam Quet & Chay Gia Lap truoc.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void nru9jyxabMM(object object_3)
	{
		vBo9Np5XMmT?.Invoke(this, EventArgs.Empty);
		cGi9m01KI9V("Click chon Dam tren Canvas de them tai gia lap (Nhan ESC de dung)...");
	}

	private void uSJ9jSYjrkK(object object_3)
	{
		Dms9Nt9jfqQ?.Invoke(this, EventArgs.Empty);
		cGi9m01KI9V("Click chon Canh san tren Canvas de them tai gia lap (Nhan ESC de dung)...");
	}

	private void k7h9jW27jyW(object object_3)
	{
		List<AnalyticalLoadData> list = SimulatedLoads.Where((AnalyticalLoadData l) =>
		{
			if (!(l.ElementType != "Beam"))
			{
				return false;
			}
			return l.Value1 != 0.0 || l.Value2 != 0.0;
		}).ToList();
		if (list.Count == 0)
		{
			MessageBox.Show("Khong co tai trong gia lap nao tren San can tao dam ao.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		qEa9mGhiXIm();
		int num = 0;
		foreach (AnalyticalLoadData item3 in list)
		{
			double num2 = (item3.StartZ + item3.EndZ) / 2.0;
			XYZ xYZ = new XYZ(item3.StartX, item3.StartY, num2);
			XYZ xYZ2 = new XYZ(item3.EndX, item3.EndY, num2);
			double num3 = xYZ.DistanceTo(xYZ2);
			if (num3 < 0.05)
			{
				continue;
			}
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			List<double> list2 = new List<double>();
			foreach (AnalyticalFrameData item4 in aLl9NOJT2MT.Where((AnalyticalFrameData f) => f.FrameType == "Beam"))
			{
				double num4 = (item4.Z1 + item4.Z2) / 2.0;
				if (Math.Abs(num4 - num2) > 0.6)
				{
					continue;
				}
				XYZ xYZ4 = new XYZ(item4.X1, item4.Y1, num4);
				XYZ xYZ5 = (new XYZ(item4.X2, item4.Y2, num4) - xYZ4).Normalize();
				double num5 = xYZ3.X * xYZ5.Y - xYZ3.Y * xYZ5.X;
				if (Math.Abs(num5) > 0.01)
				{
					double num6 = xYZ4.X - xYZ.X;
					double num7 = xYZ4.Y - xYZ.Y;
					double item = (num6 * xYZ5.Y - num7 * xYZ5.X) / num5;
					double num8 = (num6 * xYZ3.Y - num7 * xYZ3.X) / num5;
					if (num8 >= -0.3 && num8 <= item4.Length + 0.3)
					{
						list2.Add(item);
					}
				}
			}
			double num9 = 0.0;
			double num10 = 2.0;
			foreach (double item5 in list2)
			{
				double num11 = Math.Abs(item5);
				if (num11 < num10)
				{
					num10 = num11;
					num9 = item5;
				}
			}
			double num12 = num3;
			double num13 = 2.0;
			foreach (double item6 in list2)
			{
				double num14 = Math.Abs(item6 - num3);
				if (num14 < num13)
				{
					num13 = num14;
					num12 = item6;
				}
			}
			XYZ xYZ6 = xYZ + xYZ3 * num9;
			XYZ xYZ7 = xYZ + xYZ3 * num12;
			if (!(xYZ6.DistanceTo(xYZ7) >= 0.05))
			{
				xYZ6 = xYZ;
				xYZ7 = xYZ2;
			}
			qm393fddNo0++;
			int num15 = -2000 - qm393fddNo0;
			double loadLength = Math.Round(xYZ6.DistanceTo(xYZ7), 3);
			AnalyticalFrameData item2 = new AnalyticalFrameData
			{
				RevitId = num15,
				FrameType = "Beam",
				SectionName = "HT_NoneBeam",
				Name = "HT_NoneBeam",
				X1 = xYZ6.X,
				Y1 = xYZ6.Y,
				Z1 = xYZ6.Z,
				X2 = xYZ7.X,
				Y2 = xYZ7.Y,
				Z2 = xYZ7.Z,
				MaterialName = "None",
				LevelElevation = xYZ6.Z
			};
			aLl9NOJT2MT.Add(item2);
			Beams.Add(item2);
			item3.ElementId = num15;
			item3.ElementType = "Beam";
			item3.StartX = xYZ6.X;
			item3.StartY = xYZ6.Y;
			item3.StartZ = xYZ6.Z;
			item3.EndX = xYZ7.X;
			item3.EndY = xYZ7.Y;
			item3.EndZ = xYZ7.Z;
			item3.StartOffset = 0.0;
			item3.LoadLength = loadLength;
			num++;
		}
		if (num > 0)
		{
			dfO9jjQSpvn();
			Uey9mJymtfU();
			cGi9m01KI9V($"Da chuyen doi {num} tai tren san thanh dam ao HT_NoneBeam tren Canvas. Nhan 'Gan Len Mo Hinh' de ghi vao Revit.", "Success");
		}
	}

	private void BT69j8iTugG(object object_3)
	{
		Cs79NdNp4t4?.Invoke(this, EventArgs.Empty);
		cGi9m01KI9V("Click diem 1 va diem 2 de ve dam ao va them tai gia lap tren Canvas (Nhan ESC de huy)...");
	}

	public bool kBB9j5y7IIw(AnalyticalFrameData analyticalFrameData_0, double double_24)
	{
		if (analyticalFrameData_0 == null)
		{
			return false;
		}
		qEa9mGhiXIm();
		AnalyticalLoadData analyticalLoadData = new AnalyticalLoadData
		{
			RevitLoadId = -1000 - SimulatedLoads.Count - 1,
			ElementId = analyticalFrameData_0.RevitId,
			ElementType = "Beam"
		};
		LoadCaseDefinition selectedNewLoadCase = SelectedNewLoadCase;
		object obj;
		if (selectedNewLoadCase != null)
		{
			obj = selectedNewLoadCase.Name;
			if (obj != null)
			{
				goto IL_005e;
			}
		}
		else
		{
			obj = null;
		}
		obj = "TTG";
		goto IL_005e;
		IL_005e:
		analyticalLoadData.LoadPattern = (string)obj;
		analyticalLoadData.LoadType = "Line";
		analyticalLoadData.Direction = "Global Z";
		analyticalLoadData.Value1 = double_24;
		analyticalLoadData.Value2 = double_24;
		analyticalLoadData.StartX = analyticalFrameData_0.X1;
		analyticalLoadData.StartY = analyticalFrameData_0.Y1;
		analyticalLoadData.StartZ = analyticalFrameData_0.Z1;
		analyticalLoadData.EndX = analyticalFrameData_0.X2;
		analyticalLoadData.EndY = analyticalFrameData_0.Y2;
		analyticalLoadData.EndZ = analyticalFrameData_0.Z2;
		analyticalLoadData.StartOffset = 0.0;
		analyticalLoadData.LoadLength = analyticalFrameData_0.Length;
		analyticalLoadData.IsPartial = false;
		analyticalLoadData.IsSimulated = true;
		AnalyticalLoadData item = analyticalLoadData;
		SimulatedLoads.Add(item);
		dfO9jjQSpvn();
		Uey9mJymtfU();
		cGi9m01KI9V($"Da them tai gia lap {double_24:F2} kN/m len dam {analyticalFrameData_0.Name}.", "Success");
		return true;
	}

	public bool deB9juJ0t2G(XYZ xyz_4, XYZ xyz_5, double double_24, double double_25)
	{
		if (xyz_4 == null || xyz_5 == null || xyz_4.DistanceTo(xyz_5) < 0.05)
		{
			return false;
		}
		qEa9mGhiXIm();
		double loadLength = Math.Round(xyz_4.DistanceTo(xyz_5), 3);
		AnalyticalLoadData analyticalLoadData = new AnalyticalLoadData
		{
			RevitLoadId = -1000 - SimulatedLoads.Count - 1,
			ElementId = 0,
			ElementType = "Free"
		};
		LoadCaseDefinition selectedNewLoadCase = SelectedNewLoadCase;
		object obj;
		if (selectedNewLoadCase == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedNewLoadCase.Name;
			if (obj != null)
			{
				goto IL_007e;
			}
		}
		obj = "TTG";
		goto IL_007e;
		IL_007e:
		analyticalLoadData.LoadPattern = (string)obj;
		analyticalLoadData.LoadType = "Line";
		analyticalLoadData.Direction = "Global Z";
		analyticalLoadData.Value1 = double_25;
		analyticalLoadData.Value2 = double_25;
		analyticalLoadData.StartX = xyz_4.X;
		analyticalLoadData.StartY = xyz_4.Y;
		analyticalLoadData.StartZ = double_24;
		analyticalLoadData.EndX = xyz_5.X;
		analyticalLoadData.EndY = xyz_5.Y;
		analyticalLoadData.EndZ = double_24;
		analyticalLoadData.StartOffset = 0.0;
		analyticalLoadData.LoadLength = loadLength;
		analyticalLoadData.IsPartial = false;
		analyticalLoadData.IsSimulated = true;
		AnalyticalLoadData item = analyticalLoadData;
		SimulatedLoads.Add(item);
		dfO9jjQSpvn();
		Uey9mJymtfU();
		cGi9m01KI9V($"Da them tai gia lap {double_25:F2} kN/m len canh san.", "Success");
		return true;
	}

	public bool rnG9j17LoLh(XYZ xyz_4, XYZ xyz_5, double double_24)
	{
		double loadLength;
		AnalyticalLoadData analyticalLoadData;
		object obj;
		if (xyz_4 != null && xyz_5 != null && xyz_4.DistanceTo(xyz_5) >= 0.05)
		{
			qEa9mGhiXIm();
			qm393fddNo0++;
			int num = -2000 - qm393fddNo0;
			loadLength = Math.Round(xyz_4.DistanceTo(xyz_5), 3);
			AnalyticalFrameData item = new AnalyticalFrameData
			{
				RevitId = num,
				FrameType = "Beam",
				SectionName = "HT_NoneBeam",
				Name = "HT_NoneBeam",
				X1 = xyz_4.X,
				Y1 = xyz_4.Y,
				Z1 = xyz_4.Z,
				X2 = xyz_5.X,
				Y2 = xyz_5.Y,
				Z2 = xyz_5.Z,
				MaterialName = "None",
				LevelElevation = xyz_4.Z
			};
			aLl9NOJT2MT.Add(item);
			Beams.Add(item);
			analyticalLoadData = new AnalyticalLoadData
			{
				RevitLoadId = -1000 - SimulatedLoads.Count - 1,
				ElementId = num,
				ElementType = "Beam"
			};
			LoadCaseDefinition selectedNewLoadCase = SelectedNewLoadCase;
			if (selectedNewLoadCase == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedNewLoadCase.Name;
				if (obj != null)
				{
					goto IL_0140;
				}
			}
			obj = "TTG";
			goto IL_0140;
		}
		return false;
		IL_0140:
		analyticalLoadData.LoadPattern = (string)obj;
		analyticalLoadData.LoadType = "Line";
		analyticalLoadData.Direction = "Global Z";
		analyticalLoadData.Value1 = double_24;
		analyticalLoadData.Value2 = double_24;
		analyticalLoadData.StartX = xyz_4.X;
		analyticalLoadData.StartY = xyz_4.Y;
		analyticalLoadData.StartZ = xyz_4.Z;
		analyticalLoadData.EndX = xyz_5.X;
		analyticalLoadData.EndY = xyz_5.Y;
		analyticalLoadData.EndZ = xyz_5.Z;
		analyticalLoadData.StartOffset = 0.0;
		analyticalLoadData.LoadLength = loadLength;
		analyticalLoadData.IsPartial = false;
		analyticalLoadData.IsSimulated = true;
		AnalyticalLoadData item2 = analyticalLoadData;
		SimulatedLoads.Add(item2);
		dfO9jjQSpvn();
		Uey9mJymtfU();
		cGi9m01KI9V($"Da tao dam ao HT_NoneBeam va them tai gia lap {double_24:F2} kN/m tren Canvas.", "Success");
		return true;
	}

	private void jhB9j7D5VMZ(object object_3)
	{
		List<AnalyticalLoadData> list = SelectedLoadsList.Where((AnalyticalLoadData l) => l.IsSimulated).ToList();
		if (list.Count == 0 && SelectedLoad != null && SelectedLoad.IsSimulated)
		{
			list.Add(SelectedLoad);
		}
		if (list.Count != 0)
		{
			Rvj9NFotHV4?.Invoke(this, EventArgs.Empty);
			cGi9m01KI9V("Click chon Dam dich tren Canvas (hoac nhan ESC de huy)...");
		}
		else
		{
			MessageBox.Show("Vui long chon it nhat mot tai trong gia lap (duong mau vang/tim) tren canvas de can chinh vao dam.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	public bool cSR9jOc9yLv(AnalyticalFrameData analyticalFrameData_0)
	{
		if (analyticalFrameData_0 == null)
		{
			return false;
		}
		List<AnalyticalLoadData> PBlDHPUuMKI = SelectedLoadsList.Where((AnalyticalLoadData l) => l.IsSimulated).ToList();
		if (PBlDHPUuMKI.Count == 0 && SelectedLoad != null && SelectedLoad.IsSimulated)
		{
			PBlDHPUuMKI.Add(SelectedLoad);
		}
		if (PBlDHPUuMKI.Count != 0)
		{
			qEa9mGhiXIm();
			double z = (analyticalFrameData_0.Z1 + analyticalFrameData_0.Z2) / 2.0;
			XYZ xYZ = new XYZ(analyticalFrameData_0.X1, analyticalFrameData_0.Y1, z);
			XYZ xYZ2 = new XYZ(analyticalFrameData_0.X2, analyticalFrameData_0.Y2, z);
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			if (xYZ.DistanceTo(xYZ2) >= 0.01)
			{
				List<AnalyticalFrameData> list = new List<AnalyticalFrameData>();
				int num = 0;
				foreach (AnalyticalLoadData load in PBlDHPUuMKI)
				{
					double z2 = (load.StartZ + load.EndZ) / 2.0;
					XYZ xYZ4 = new XYZ(load.StartX, load.StartY, z2);
					XYZ xYZ5 = new XYZ(load.EndX, load.EndY, z2);
					double num2 = ((load.LoadLength <= 0.05) ? xYZ4.DistanceTo(xYZ5) : load.LoadLength);
					if (num2 < 0.05)
					{
						continue;
					}
					double num3 = ((xYZ4 + xYZ5) * 0.5 - xYZ).DotProduct(xYZ3);
					double num4 = num3 - num2 * 0.5;
					double num5 = num3 + num2 * 0.5;
					XYZ xYZ6 = xYZ + xYZ3 * num4;
					XYZ xYZ7 = xYZ + xYZ3 * num5;
					if (load.ElementType == "Beam" && load.ElementId != analyticalFrameData_0.RevitId)
					{
						AnalyticalFrameData analyticalFrameData2 = aLl9NOJT2MT.FirstOrDefault((AnalyticalFrameData f) => f.RevitId == load.ElementId);
						if (analyticalFrameData2 != null && yD49j6gokg0(analyticalFrameData2) && !list.Contains(analyticalFrameData2))
						{
							list.Add(analyticalFrameData2);
						}
					}
					load.ElementId = analyticalFrameData_0.RevitId;
					load.ElementType = "Beam";
					load.StartX = xYZ6.X;
					load.StartY = xYZ6.Y;
					load.StartZ = xYZ6.Z;
					load.EndX = xYZ7.X;
					load.EndY = xYZ7.Y;
					load.EndZ = xYZ7.Z;
					load.StartOffset = Math.Round(num4, 3);
					load.LoadLength = Math.Round(num2, 3);
					load.IsPartial = true;
					num++;
				}
				foreach (AnalyticalFrameData nrGDHDHDT2S in list)
				{
					if (!SimulatedLoads.Any((AnalyticalLoadData l) => !PBlDHPUuMKI.Contains(l) && l.ElementId == nrGDHDHDT2S.RevitId))
					{
						aLl9NOJT2MT.Remove(nrGDHDHDT2S);
						Beams.Remove(nrGDHDHDT2S);
					}
				}
				if (num <= 0)
				{
					return false;
				}
				dfO9jjQSpvn();
				Uey9mJymtfU();
				cGi9m01KI9V($"Da can chinh {num} tai vao dam {analyticalFrameData_0.Name} (chieu dai {PBlDHPUuMKI[0].LoadLength:F2}m duoc bao toan).", "Success");
				return true;
			}
			return false;
		}
		return false;
	}

	private void ytc9jqdqAML(object object_3)
	{
		List<AnalyticalLoadData> list = SelectedLoadsList.Where((AnalyticalLoadData l) => l.IsSimulated).ToList();
		if (list.Count == 0 && SelectedLoad != null && SelectedLoad.IsSimulated)
		{
			list.Add(SelectedLoad);
		}
		if (list.Count == 0)
		{
			MessageBox.Show("Vui long chon it nhat mot tai trong gia lap (duong mau vang/tim) tren canvas de can chinh theo canh san.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		Ax09NYmPwBu?.Invoke(this, EventArgs.Empty);
		cGi9m01KI9V("Click chon Canh san dich tren Canvas (hoac nhan ESC de huy)...");
	}

	public bool HYn9jgrCVi7(XYZ xyz_4, XYZ xyz_5, double double_24)
	{
		if (xyz_4 == null || xyz_5 == null)
		{
			return false;
		}
		List<AnalyticalLoadData> list = SelectedLoadsList.Where((AnalyticalLoadData l) => l.IsSimulated).ToList();
		if (list.Count == 0 && SelectedLoad != null && SelectedLoad.IsSimulated)
		{
			list.Add(SelectedLoad);
		}
		if (list.Count == 0)
		{
			return false;
		}
		qEa9mGhiXIm();
		XYZ xYZ = new XYZ(xyz_4.X, xyz_4.Y, double_24);
		XYZ xYZ2 = new XYZ(xyz_5.X, xyz_5.Y, double_24);
		XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
		if (xYZ.DistanceTo(xYZ2) >= 0.01)
		{
			int num = 0;
			foreach (AnalyticalLoadData load in list)
			{
				double z = (load.StartZ + load.EndZ) / 2.0;
				XYZ xYZ4 = new XYZ(load.StartX, load.StartY, z);
				XYZ xYZ5 = new XYZ(load.EndX, load.EndY, z);
				double num2 = ((load.LoadLength <= 0.05) ? xYZ4.DistanceTo(xYZ5) : load.LoadLength);
				if (num2 < 0.05)
				{
					continue;
				}
				double num3 = ((xYZ4 + xYZ5) * 0.5 - xYZ).DotProduct(xYZ3);
				double num4 = num3 - num2 * 0.5;
				double num5 = num3 + num2 * 0.5;
				XYZ xYZ6 = new XYZ(xYZ.X + xYZ3.X * num4, xYZ.Y + xYZ3.Y * num4, double_24);
				XYZ xYZ7 = new XYZ(xYZ.X + xYZ3.X * num5, xYZ.Y + xYZ3.Y * num5, double_24);
				if (!(load.ElementType == "Beam"))
				{
					load.StartOffset = 0.0;
					load.LoadLength = Math.Round(num2, 3);
				}
				else
				{
					AnalyticalFrameData analyticalFrameData2 = aLl9NOJT2MT.FirstOrDefault((AnalyticalFrameData f) => f.RevitId == load.ElementId);
					if (analyticalFrameData2 == null || !yD49j6gokg0(analyticalFrameData2))
					{
						load.ElementId = 0;
						load.ElementType = "Free";
						load.StartOffset = 0.0;
						load.LoadLength = Math.Round(num2, 3);
					}
					else
					{
						analyticalFrameData2.X1 = xYZ6.X;
						analyticalFrameData2.Y1 = xYZ6.Y;
						analyticalFrameData2.Z1 = xYZ6.Z;
						analyticalFrameData2.X2 = xYZ7.X;
						analyticalFrameData2.Y2 = xYZ7.Y;
						analyticalFrameData2.Z2 = xYZ7.Z;
						load.StartOffset = 0.0;
						load.LoadLength = Math.Round(num2, 3);
					}
				}
				load.StartX = xYZ6.X;
				load.StartY = xYZ6.Y;
				load.StartZ = xYZ6.Z;
				load.EndX = xYZ7.X;
				load.EndY = xYZ7.Y;
				load.EndZ = xYZ7.Z;
				load.IsPartial = true;
				num++;
			}
			if (num <= 0)
			{
				return false;
			}
			dfO9jjQSpvn();
			Uey9mJymtfU();
			cGi9m01KI9V($"Da can chinh {num} tai theo canh san (chieu dai duoc bao toan, dam ao duoc bao ve).", "Success");
			return true;
		}
		return false;
	}

	private void Vrf9jaOomaY(object object_3)
	{
		List<AnalyticalLoadData> list = SelectedLoadsList.Where((AnalyticalLoadData l) => l.IsSimulated).ToList();
		if (list.Count == 0 && SelectedLoad != null && SelectedLoad.IsSimulated)
		{
			list.Add(SelectedLoad);
		}
		if (list.Count != 0)
		{
			qEa9mGhiXIm();
			int num = 0;
			foreach (AnalyticalLoadData load in list)
			{
				double num2 = (load.StartZ + load.EndZ) / 2.0;
				XYZ xYZ = new XYZ(load.StartX, load.StartY, num2);
				XYZ xYZ2 = new XYZ(load.EndX, load.EndY, num2);
				double num3 = xYZ.DistanceTo(xYZ2);
				if (num3 < 0.01)
				{
					continue;
				}
				XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
				List<double> list2 = new List<double>();
				foreach (AnalyticalFrameData item3 in aLl9NOJT2MT.Where((AnalyticalFrameData f) => f.FrameType == "Beam"))
				{
					double num4 = (item3.Z1 + item3.Z2) / 2.0;
					if (Math.Abs(num4 - num2) > 0.6)
					{
						continue;
					}
					XYZ xYZ4 = new XYZ(item3.X1, item3.Y1, num4);
					XYZ xYZ5 = (new XYZ(item3.X2, item3.Y2, num4) - xYZ4).Normalize();
					double num5 = xYZ3.X * xYZ5.Y - xYZ3.Y * xYZ5.X;
					if (Math.Abs(num5) > 0.01)
					{
						double num6 = xYZ4.X - xYZ.X;
						double num7 = xYZ4.Y - xYZ.Y;
						double item = (num6 * xYZ5.Y - num7 * xYZ5.X) / num5;
						double num8 = (num6 * xYZ3.Y - num7 * xYZ3.X) / num5;
						if (num8 >= -0.2 && num8 <= item3.Length + 0.2)
						{
							list2.Add(item);
						}
					}
				}
				foreach (AnalyticalLoadData simulatedLoad in SimulatedLoads)
				{
					if (simulatedLoad == load)
					{
						continue;
					}
					double num9 = (simulatedLoad.StartZ + simulatedLoad.EndZ) / 2.0;
					if (Math.Abs(num9 - num2) > 0.6)
					{
						continue;
					}
					XYZ xYZ6 = new XYZ(simulatedLoad.StartX, simulatedLoad.StartY, num9);
					XYZ xYZ7 = new XYZ(simulatedLoad.EndX, simulatedLoad.EndY, num9);
					XYZ xYZ8 = (xYZ7 - xYZ6).Normalize();
					double num10 = xYZ6.DistanceTo(xYZ7);
					double num11 = xYZ3.X * xYZ8.Y - xYZ3.Y * xYZ8.X;
					if (Math.Abs(num11) > 0.01)
					{
						double num12 = xYZ6.X - xYZ.X;
						double num13 = xYZ6.Y - xYZ.Y;
						double item2 = (num12 * xYZ8.Y - num13 * xYZ8.X) / num11;
						double num14 = (num12 * xYZ3.Y - num13 * xYZ3.X) / num11;
						if (num14 >= -0.5 && num14 <= num10 + 0.5)
						{
							list2.Add(item2);
						}
					}
				}
				if (list2.Count == 0)
				{
					continue;
				}
				double num15 = 0.0;
				double num16 = 3.0;
				foreach (double item4 in list2)
				{
					double num17 = Math.Abs(item4);
					if (num17 < num16)
					{
						num16 = num17;
						num15 = item4;
					}
				}
				double num18 = num3;
				double num19 = 3.0;
				foreach (double item5 in list2)
				{
					double num20 = Math.Abs(item5 - num3);
					if (num20 < num19)
					{
						num19 = num20;
						num18 = item5;
					}
				}
				if (!(Math.Abs(num18 - num15) > 0.05))
				{
					continue;
				}
				XYZ xYZ9 = xYZ + xYZ3 * num15;
				XYZ xYZ10 = xYZ + xYZ3 * num18;
				load.StartX = xYZ9.X;
				load.StartY = xYZ9.Y;
				load.EndX = xYZ10.X;
				load.EndY = xYZ10.Y;
				load.LoadLength = Math.Round(xYZ9.DistanceTo(xYZ10), 3);
				if (load.ElementType == "Beam")
				{
					new ElementId(load.ElementId);
					AnalyticalFrameData analyticalFrameData2 = aLl9NOJT2MT.FirstOrDefault((AnalyticalFrameData f) => f.RevitId == load.ElementId);
					if (analyticalFrameData2 != null)
					{
						if (yD49j6gokg0(analyticalFrameData2))
						{
							analyticalFrameData2.X1 = xYZ9.X;
							analyticalFrameData2.Y1 = xYZ9.Y;
							analyticalFrameData2.X2 = xYZ10.X;
							analyticalFrameData2.Y2 = xYZ10.Y;
							load.StartOffset = 0.0;
							load.LoadLength = Math.Round(xYZ9.DistanceTo(xYZ10), 3);
						}
						else
						{
							double z = (analyticalFrameData2.Z1 + analyticalFrameData2.Z2) / 2.0;
							XYZ xYZ11 = new XYZ(analyticalFrameData2.X1, analyticalFrameData2.Y1, z);
							XYZ source = (new XYZ(analyticalFrameData2.X2, analyticalFrameData2.Y2, z) - xYZ11).Normalize();
							double val = (xYZ9 - xYZ11).DotProduct(source);
							double val2 = (xYZ10 - xYZ11).DotProduct(source);
							double num21 = Math.Max(0.0, Math.Min(analyticalFrameData2.Length, Math.Min(val, val2)));
							double num22 = Math.Max(0.0, Math.Min(analyticalFrameData2.Length, Math.Max(val, val2)));
							load.StartOffset = Math.Round(num21, 3);
							load.LoadLength = Math.Round(num22 - num21, 3);
						}
					}
				}
				num++;
			}
			if (num <= 0)
			{
				MessageBox.Show("Không thể Extend/Trim các tải đã chọn (hoặc chiều dài sau khi trim quá ngắn).", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			Uey9mJymtfU();
			cGi9m01KI9V($"Đã extend/trim thành công {num} tải trọng.", "Success");
		}
		else
		{
			MessageBox.Show("Vui lòng chọn một hoặc nhiều tải trọng giả lập (đường màu vàng/tím) trên canvas.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void PrV9jKxrklj()
	{
		SimulatedLoads.Clear();
		double num = RemapDistanceThreshold * 0.001;
		double num2 = MaxExtensionDistance * 0.001;
		for (int i = 0; i < QPX9Th9R3oF.Count; i++)
		{
			WallOnBeamItem wallOnBeamItem = QPX9Th9R3oF[i];
			if (!(wallOnBeamItem.LineLoad > 0.0) || wallOnBeamItem.StartPoint == null || wallOnBeamItem.EndPoint == null)
			{
				continue;
			}
			double num3 = wallOnBeamItem.LevelElevationFeet * 0.3048;
			XYZ xYZ = new XYZ(wallOnBeamItem.StartPoint.X * 0.3048, wallOnBeamItem.StartPoint.Y * 0.3048, num3);
			XYZ xYZ2 = new XYZ(wallOnBeamItem.EndPoint.X * 0.3048, wallOnBeamItem.EndPoint.Y * 0.3048, num3);
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			bool flag = false;
			foreach (AnalyticalFrameData item in aLl9NOJT2MT.Where((AnalyticalFrameData f) => f.FrameType == "Beam"))
			{
				double num4 = (item.Z1 + item.Z2) / 2.0;
				if (Math.Abs(num4 - num3) > 0.4)
				{
					continue;
				}
				XYZ xYZ4 = new XYZ(item.X1, item.Y1, num4);
				XYZ xYZ5 = new XYZ(item.X2, item.Y2, num4);
				XYZ xYZ6 = (xYZ5 - xYZ4).Normalize();
				if (Math.Abs(xYZ3.DotProduct(xYZ6)) < 0.7)
				{
					continue;
				}
				XYZ xYZ7 = xYZ4 - xYZ;
				if ((xYZ7 - xYZ3 * xYZ7.DotProduct(xYZ3)).GetLength() > num)
				{
					continue;
				}
				double val = (xYZ - xYZ4).DotProduct(xYZ6);
				double val2 = (xYZ2 - xYZ4).DotProduct(xYZ6);
				double num5 = Math.Min(val, val2);
				double num6 = Math.Max(val, val2);
				double num7 = xYZ4.DistanceTo(xYZ5);
				if (num5 > 0.0 && num5 <= num2 + 0.05)
				{
					num5 = 0.0;
				}
				if (num6 < num7 && num7 - num6 <= num2 + 0.05)
				{
					num6 = num7;
				}
				double val3 = Math.Max(0.0 - num2, num5);
				double val4 = Math.Min(num7 + num2, num6);
				double num8 = Math.Max(0.0, val3);
				double num9 = Math.Min(num7, val4);
				if (!(num9 - num8 > 0.05))
				{
					continue;
				}
				XYZ xYZ8 = xYZ4 + xYZ6 * num8;
				XYZ xYZ9 = xYZ4 + xYZ6 * num9;
				ObservableCollection<AnalyticalLoadData> simulatedLoads = SimulatedLoads;
				AnalyticalLoadData analyticalLoadData = new AnalyticalLoadData
				{
					RevitLoadId = -1000 - SimulatedLoads.Count,
					ElementId = item.RevitId,
					ElementType = "Beam"
				};
				LoadCaseDefinition selectedNewLoadCase = SelectedNewLoadCase;
				object obj;
				if (selectedNewLoadCase != null)
				{
					obj = selectedNewLoadCase.Name;
					if (obj != null)
					{
						goto IL_043c;
					}
				}
				else
				{
					obj = null;
				}
				obj = "Dead";
				goto IL_043c;
				IL_043c:
				analyticalLoadData.LoadPattern = (string)obj;
				analyticalLoadData.LoadType = "Line";
				analyticalLoadData.Direction = "Global Z";
				analyticalLoadData.Value1 = wallOnBeamItem.LineLoad;
				analyticalLoadData.Value2 = wallOnBeamItem.LineLoad;
				analyticalLoadData.StartX = xYZ8.X;
				analyticalLoadData.StartY = xYZ8.Y;
				analyticalLoadData.StartZ = xYZ8.Z;
				analyticalLoadData.EndX = xYZ9.X;
				analyticalLoadData.EndY = xYZ9.Y;
				analyticalLoadData.EndZ = xYZ9.Z;
				analyticalLoadData.StartOffset = Math.Round(num8, 3);
				analyticalLoadData.LoadLength = Math.Round(num9 - num8, 3);
				analyticalLoadData.IsPartial = true;
				analyticalLoadData.IsSimulated = true;
				analyticalLoadData.WallUniqueId = wallOnBeamItem.UniqueId;
				analyticalLoadData.WallThickness = wallOnBeamItem.Thickness;
				simulatedLoads.Add(analyticalLoadData);
				flag = true;
			}
			if (flag || !Ogl9j0BZjjt(xYZ, xYZ2, num3))
			{
				continue;
			}
			ObservableCollection<AnalyticalLoadData> simulatedLoads2 = SimulatedLoads;
			AnalyticalLoadData analyticalLoadData2 = new AnalyticalLoadData
			{
				RevitLoadId = -1000 - SimulatedLoads.Count,
				ElementId = 0,
				ElementType = "Free"
			};
			LoadCaseDefinition selectedNewLoadCase2 = SelectedNewLoadCase;
			object obj2;
			if (selectedNewLoadCase2 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = selectedNewLoadCase2.Name;
				if (obj2 != null)
				{
					goto IL_00c1;
				}
			}
			obj2 = "Dead";
			goto IL_00c1;
			IL_00c1:
			analyticalLoadData2.LoadPattern = (string)obj2;
			analyticalLoadData2.LoadType = "Line";
			analyticalLoadData2.Direction = "Global Z";
			analyticalLoadData2.Value1 = wallOnBeamItem.LineLoad;
			analyticalLoadData2.Value2 = wallOnBeamItem.LineLoad;
			analyticalLoadData2.StartX = xYZ.X;
			analyticalLoadData2.StartY = xYZ.Y;
			analyticalLoadData2.StartZ = xYZ.Z;
			analyticalLoadData2.EndX = xYZ2.X;
			analyticalLoadData2.EndY = xYZ2.Y;
			analyticalLoadData2.EndZ = xYZ2.Z;
			analyticalLoadData2.StartOffset = 0.0;
			analyticalLoadData2.LoadLength = xYZ.DistanceTo(xYZ2);
			analyticalLoadData2.IsPartial = false;
			analyticalLoadData2.IsSimulated = true;
			analyticalLoadData2.WallUniqueId = wallOnBeamItem.UniqueId;
			analyticalLoadData2.WallThickness = wallOnBeamItem.Thickness;
			simulatedLoads2.Add(analyticalLoadData2);
		}
		PP79joyVVgF();
		iJb9jA1VabC();
		dfO9jjQSpvn();
		Uey9mJymtfU();
	}

	private static List<Tuple<double, double>> yNC9jEf3VC4(List<Tuple<double, double>> list_16, List<Tuple<double, double>> list_17)
	{
		if (list_16 == null || list_16.Count == 0)
		{
			return new List<Tuple<double, double>>();
		}
		if (list_17 == null || list_17.Count == 0)
		{
			return list_16;
		}
		List<Tuple<double, double>> list = new List<Tuple<double, double>>(list_16);
		foreach (Tuple<double, double> item3 in list_17)
		{
			double num = Math.Min(item3.Item1, item3.Item2);
			double num2 = Math.Max(item3.Item1, item3.Item2);
			if (num2 <= num + 0.005)
			{
				continue;
			}
			List<Tuple<double, double>> list2 = new List<Tuple<double, double>>();
			foreach (Tuple<double, double> item4 in list)
			{
				double item = item4.Item1;
				double item2 = item4.Item2;
				double num3 = Math.Max(item, num);
				double num4 = Math.Min(item2, num2);
				if (num4 <= num3 + 0.005)
				{
					list2.Add(item4);
					continue;
				}
				if (!(num3 <= item + 0.005))
				{
					list2.Add(Tuple.Create(item, num3));
				}
				if (item2 > num4 + 0.005)
				{
					list2.Add(Tuple.Create(num4, item2));
				}
			}
			list = list2;
		}
		return list;
	}

	private static void YFw9j4fQxnK(AnalyticalLoadData analyticalLoadData_1, AnalyticalFrameData analyticalFrameData_0)
	{
		if (analyticalLoadData_1 != null && analyticalFrameData_0 != null && analyticalFrameData_0.Length > 0.001)
		{
			double num = Math.Max(0.0, Math.Min(1.0, analyticalLoadData_1.StartOffset / analyticalFrameData_0.Length));
			double num2 = Math.Max(0.0, Math.Min(1.0, (analyticalLoadData_1.StartOffset + analyticalLoadData_1.LoadLength) / analyticalFrameData_0.Length));
			analyticalLoadData_1.StartX = analyticalFrameData_0.X1 + num * (analyticalFrameData_0.X2 - analyticalFrameData_0.X1);
			analyticalLoadData_1.StartY = analyticalFrameData_0.Y1 + num * (analyticalFrameData_0.Y2 - analyticalFrameData_0.Y1);
			analyticalLoadData_1.StartZ = analyticalFrameData_0.Z1 + num * (analyticalFrameData_0.Z2 - analyticalFrameData_0.Z1);
			analyticalLoadData_1.EndX = analyticalFrameData_0.X1 + num2 * (analyticalFrameData_0.X2 - analyticalFrameData_0.X1);
			analyticalLoadData_1.EndY = analyticalFrameData_0.Y1 + num2 * (analyticalFrameData_0.Y2 - analyticalFrameData_0.Y1);
			analyticalLoadData_1.EndZ = analyticalFrameData_0.Z1 + num2 * (analyticalFrameData_0.Z2 - analyticalFrameData_0.Z1);
		}
	}

	private void PP79joyVVgF()
	{
		List<IGrouping<int, AnalyticalLoadData>> list = (from l in SimulatedLoads
			where l.ElementType == "Beam" && l.ElementId != 0
			group l by l.ElementId).ToList();
		List<AnalyticalLoadData> list2 = new List<AnalyticalLoadData>();
		List<AnalyticalLoadData> list3 = new List<AnalyticalLoadData>();
		foreach (IGrouping<int, AnalyticalLoadData> fQODHhtb9wA in list)
		{
			AnalyticalFrameData analyticalFrameData2 = aLl9NOJT2MT.FirstOrDefault((AnalyticalFrameData f) => f.RevitId == fQODHhtb9wA.Key);
			if (analyticalFrameData2 == null)
			{
				continue;
			}
			List<AnalyticalLoadData> list4 = new List<AnalyticalLoadData>();
			List<AnalyticalLoadData> list5 = new List<AnalyticalLoadData>();
			foreach (AnalyticalLoadData load in fQODHhtb9wA)
			{
				WallOnBeamItem wallOnBeamItem = QPX9Th9R3oF.FirstOrDefault((WallOnBeamItem w) => w.UniqueId == load.WallUniqueId);
				if (wallOnBeamItem == null || wallOnBeamItem.WallTypeName == null || !wallOnBeamItem.WallTypeName.StartsWith("CAD Cua", StringComparison.OrdinalIgnoreCase))
				{
					list4.Add(load);
				}
				else
				{
					list5.Add(load);
				}
			}
			List<AnalyticalLoadData> list6 = list4.OrderByDescending((AnalyticalLoadData l) => Math.Max(l.Value1, l.Value2)).ToList();
			List<Tuple<double, double>> list7 = new List<Tuple<double, double>>();
			foreach (AnalyticalLoadData item3 in list6)
			{
				double startOffset = item3.StartOffset;
				double item = item3.StartOffset + item3.LoadLength;
				List<Tuple<double, double>> list8 = (from p in yNC9jEf3VC4(new List<Tuple<double, double>> { Tuple.Create(startOffset, item) }, list7)
					where p.Item2 - p.Item1 >= 0.1
					select p).ToList();
				if (list8.Count != 0)
				{
					Tuple<double, double> tuple = list8[0];
					item3.StartOffset = Math.Round(tuple.Item1, 3);
					item3.LoadLength = Math.Round(tuple.Item2 - tuple.Item1, 3);
					YFw9j4fQxnK(item3, analyticalFrameData2);
					list7.Add(Tuple.Create(item3.StartOffset, item3.StartOffset + item3.LoadLength));
					for (int num = 1; num < list8.Count; num++)
					{
						Tuple<double, double> tuple2 = list8[num];
						AnalyticalLoadData analyticalLoadData = item3.dL89xrarasb();
						analyticalLoadData.RevitLoadId = -1000 - SimulatedLoads.Count - list3.Count;
						analyticalLoadData.StartOffset = Math.Round(tuple2.Item1, 3);
						analyticalLoadData.LoadLength = Math.Round(tuple2.Item2 - tuple2.Item1, 3);
						YFw9j4fQxnK(analyticalLoadData, analyticalFrameData2);
						list3.Add(analyticalLoadData);
						list7.Add(Tuple.Create(analyticalLoadData.StartOffset, analyticalLoadData.StartOffset + analyticalLoadData.LoadLength));
					}
				}
				else
				{
					list2.Add(item3);
				}
			}
			List<Tuple<double, double>> list9 = new List<Tuple<double, double>>();
			if (list7.Count > 0)
			{
				List<Tuple<double, double>> list10 = list7.OrderBy((Tuple<double, double> x) => x.Item1).ToList();
				Tuple<double, double> tuple3 = list10[0];
				for (int num2 = 1; num2 < list10.Count; num2++)
				{
					Tuple<double, double> tuple4 = list10[num2];
					if (!(tuple4.Item1 <= tuple3.Item2 + 0.005))
					{
						list9.Add(tuple3);
						tuple3 = tuple4;
					}
					else
					{
						tuple3 = Tuple.Create(tuple3.Item1, Math.Max(tuple3.Item2, tuple4.Item2));
					}
				}
				list9.Add(tuple3);
			}
			List<Tuple<double, double>> list11 = new List<Tuple<double, double>>();
			foreach (AnalyticalLoadData item4 in list5)
			{
				double startOffset2 = item4.StartOffset;
				double item2 = item4.StartOffset + item4.LoadLength;
				List<Tuple<double, double>> list12 = (from p in yNC9jEf3VC4(yNC9jEf3VC4(new List<Tuple<double, double>> { Tuple.Create(startOffset2, item2) }, list9), list11)
					where p.Item2 - p.Item1 >= 0.1
					select p).ToList();
				if (list12.Count != 0)
				{
					Tuple<double, double> tuple5 = list12[0];
					item4.StartOffset = Math.Round(tuple5.Item1, 3);
					item4.LoadLength = Math.Round(tuple5.Item2 - tuple5.Item1, 3);
					YFw9j4fQxnK(item4, analyticalFrameData2);
					list11.Add(Tuple.Create(item4.StartOffset, item4.StartOffset + item4.LoadLength));
					for (int num3 = 1; num3 < list12.Count; num3++)
					{
						Tuple<double, double> tuple6 = list12[num3];
						AnalyticalLoadData analyticalLoadData2 = item4.dL89xrarasb();
						analyticalLoadData2.RevitLoadId = -1000 - SimulatedLoads.Count - list3.Count;
						analyticalLoadData2.StartOffset = Math.Round(tuple6.Item1, 3);
						analyticalLoadData2.LoadLength = Math.Round(tuple6.Item2 - tuple6.Item1, 3);
						YFw9j4fQxnK(analyticalLoadData2, analyticalFrameData2);
						list3.Add(analyticalLoadData2);
						list11.Add(Tuple.Create(analyticalLoadData2.StartOffset, analyticalLoadData2.StartOffset + analyticalLoadData2.LoadLength));
					}
				}
				else
				{
					list2.Add(item4);
				}
			}
		}
		foreach (AnalyticalLoadData item5 in list2)
		{
			SimulatedLoads.Remove(item5);
		}
		foreach (AnalyticalLoadData item6 in list3)
		{
			SimulatedLoads.Add(item6);
		}
		JP49jkClAkI();
	}

	private void JP49jkClAkI()
	{
		List<AnalyticalLoadData> list = SimulatedLoads.Where((AnalyticalLoadData l) => l.ElementType == "Free").ToList();
		if (list.Count < 2)
		{
			return;
		}
		List<AnalyticalLoadData> list2 = new List<AnalyticalLoadData>();
		List<AnalyticalLoadData> list3 = new List<AnalyticalLoadData>();
		List<AnalyticalLoadData> list4 = new List<AnalyticalLoadData>();
		List<AnalyticalLoadData> list5 = new List<AnalyticalLoadData>();
		foreach (AnalyticalLoadData cvuDH6rhc80 in list)
		{
			WallOnBeamItem wallOnBeamItem = QPX9Th9R3oF.FirstOrDefault((WallOnBeamItem w) => w.UniqueId == cvuDH6rhc80.WallUniqueId);
			if (wallOnBeamItem != null && wallOnBeamItem.WallTypeName != null && wallOnBeamItem.WallTypeName.StartsWith("CAD Cua", StringComparison.OrdinalIgnoreCase))
			{
				list5.Add(cvuDH6rhc80);
			}
			else
			{
				list4.Add(cvuDH6rhc80);
			}
		}
		if (list5.Count == 0 || list4.Count == 0)
		{
			return;
		}
		foreach (AnalyticalLoadData item in list5)
		{
			XYZ xYZ = new XYZ(item.StartX, item.StartY, item.StartZ);
			XYZ xYZ2 = new XYZ(item.EndX, item.EndY, item.EndZ);
			double num = xYZ.DistanceTo(xYZ2);
			if (!(num >= 0.1))
			{
				continue;
			}
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			List<Tuple<double, double>> list6 = new List<Tuple<double, double>>();
			foreach (AnalyticalLoadData item2 in list4)
			{
				if (list2.Contains(item2) || Math.Abs(item2.StartZ - item.StartZ) > 0.3)
				{
					continue;
				}
				XYZ xYZ4 = new XYZ(item2.StartX, item2.StartY, item2.StartZ);
				XYZ xYZ5 = new XYZ(item2.EndX, item2.EndY, item2.EndZ);
				if (xYZ4.DistanceTo(xYZ5) < 0.1)
				{
					continue;
				}
				XYZ source = (xYZ5 - xYZ4).Normalize();
				if (Math.Abs(xYZ3.DotProduct(source)) < 0.98)
				{
					continue;
				}
				XYZ xYZ6 = xYZ4 - xYZ;
				if (!((xYZ6 - xYZ3 * xYZ6.DotProduct(xYZ3)).GetLength() > 0.15))
				{
					double val = (xYZ4 - xYZ).DotProduct(xYZ3);
					double val2 = (xYZ5 - xYZ).DotProduct(xYZ3);
					double val3 = Math.Min(val, val2);
					double val4 = Math.Max(val, val2);
					double num2 = Math.Max(0.0, val3);
					double num3 = Math.Min(num, val4);
					if (num3 > num2 + 0.01)
					{
						list6.Add(Tuple.Create(num2, num3));
					}
				}
			}
			if (list6.Count == 0)
			{
				continue;
			}
			List<Tuple<double, double>> list7 = (from p in yNC9jEf3VC4(new List<Tuple<double, double>> { Tuple.Create(0.0, num) }, list6)
				where p.Item2 - p.Item1 >= 0.1
				select p).ToList();
			if (list7.Count != 0)
			{
				Tuple<double, double> tuple = list7[0];
				XYZ xYZ7 = xYZ + xYZ3 * tuple.Item1;
				XYZ xYZ8 = xYZ + xYZ3 * tuple.Item2;
				item.StartX = xYZ7.X;
				item.StartY = xYZ7.Y;
				item.StartZ = xYZ7.Z;
				item.EndX = xYZ8.X;
				item.EndY = xYZ8.Y;
				item.EndZ = xYZ8.Z;
				item.LoadLength = Math.Round(tuple.Item2 - tuple.Item1, 3);
				for (int num4 = 1; num4 < list7.Count; num4++)
				{
					Tuple<double, double> tuple2 = list7[num4];
					AnalyticalLoadData analyticalLoadData = item.dL89xrarasb();
					analyticalLoadData.RevitLoadId = -1000 - SimulatedLoads.Count - list3.Count;
					XYZ xYZ9 = xYZ + xYZ3 * tuple2.Item1;
					XYZ xYZ10 = xYZ + xYZ3 * tuple2.Item2;
					analyticalLoadData.StartX = xYZ9.X;
					analyticalLoadData.StartY = xYZ9.Y;
					analyticalLoadData.StartZ = xYZ9.Z;
					analyticalLoadData.EndX = xYZ10.X;
					analyticalLoadData.EndY = xYZ10.Y;
					analyticalLoadData.EndZ = xYZ10.Z;
					analyticalLoadData.LoadLength = Math.Round(tuple2.Item2 - tuple2.Item1, 3);
					list3.Add(analyticalLoadData);
				}
			}
			else
			{
				list2.Add(item);
			}
		}
		foreach (AnalyticalLoadData item3 in list2)
		{
			SimulatedLoads.Remove(item3);
		}
		foreach (AnalyticalLoadData item4 in list3)
		{
			SimulatedLoads.Add(item4);
		}
	}

	private void iJb9jA1VabC()
	{
		double num = 0.2;
		foreach (IGrouping<int, AnalyticalLoadData> WctDHXdUrI3 in (from l in SimulatedLoads
			where l.ElementType == "Beam" && l.ElementId != 0
			group l by l.ElementId).ToList())
		{
			AnalyticalFrameData analyticalFrameData2 = aLl9NOJT2MT.FirstOrDefault((AnalyticalFrameData f) => f.RevitId == WctDHXdUrI3.Key);
			if (analyticalFrameData2 == null || analyticalFrameData2.Length <= 0.05)
			{
				continue;
			}
			List<AnalyticalLoadData> list = WctDHXdUrI3.OrderBy((AnalyticalLoadData l) => l.StartOffset).ToList();
			if (list.Count == 0)
			{
				continue;
			}
			AnalyticalLoadData analyticalLoadData = list[0];
			if (!(analyticalLoadData.StartOffset <= 0.005) && analyticalLoadData.StartOffset <= num)
			{
				double startOffset = analyticalLoadData.StartOffset;
				analyticalLoadData.StartOffset = 0.0;
				analyticalLoadData.LoadLength = Math.Round(analyticalLoadData.LoadLength + startOffset, 3);
				YFw9j4fQxnK(analyticalLoadData, analyticalFrameData2);
			}
			for (int num2 = 0; num2 < list.Count - 1; num2++)
			{
				AnalyticalLoadData analyticalLoadData2 = list[num2];
				AnalyticalLoadData analyticalLoadData3 = list[num2 + 1];
				double num3 = analyticalLoadData2.StartOffset + analyticalLoadData2.LoadLength;
				double num4 = analyticalLoadData3.StartOffset - num3;
				if (!(num4 <= 0.005) && num4 <= num)
				{
					double num5 = Math.Round((num3 + analyticalLoadData3.StartOffset) / 2.0, 3);
					analyticalLoadData2.LoadLength = Math.Round(num5 - analyticalLoadData2.StartOffset, 3);
					YFw9j4fQxnK(analyticalLoadData2, analyticalFrameData2);
					double num6 = analyticalLoadData3.StartOffset + analyticalLoadData3.LoadLength;
					analyticalLoadData3.StartOffset = num5;
					analyticalLoadData3.LoadLength = Math.Round(num6 - num5, 3);
					YFw9j4fQxnK(analyticalLoadData3, analyticalFrameData2);
				}
			}
			AnalyticalLoadData analyticalLoadData4 = list[list.Count - 1];
			double num7 = analyticalLoadData4.StartOffset + analyticalLoadData4.LoadLength;
			double num8 = analyticalFrameData2.Length - num7;
			if (num8 > 0.005 && num8 <= num)
			{
				analyticalLoadData4.LoadLength = Math.Round(analyticalFrameData2.Length - analyticalLoadData4.StartOffset, 3);
				YFw9j4fQxnK(analyticalLoadData4, analyticalFrameData2);
			}
		}
		List<AnalyticalLoadData> list2 = SimulatedLoads.Where((AnalyticalLoadData l) => l.ElementType == "Free").ToList();
		if (list2.Count < 2)
		{
			return;
		}
		for (int num9 = 0; num9 < list2.Count; num9++)
		{
			AnalyticalLoadData analyticalLoadData5 = list2[num9];
			XYZ xYZ = new XYZ(analyticalLoadData5.StartX, analyticalLoadData5.StartY, analyticalLoadData5.StartZ);
			XYZ xYZ2 = new XYZ(analyticalLoadData5.EndX, analyticalLoadData5.EndY, analyticalLoadData5.EndZ);
			if (!(xYZ.DistanceTo(xYZ2) >= 0.1))
			{
				continue;
			}
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			for (int num10 = num9 + 1; num10 < list2.Count; num10++)
			{
				AnalyticalLoadData analyticalLoadData6 = list2[num10];
				if (!(Math.Abs(analyticalLoadData5.StartZ - analyticalLoadData6.StartZ) <= 0.3))
				{
					continue;
				}
				XYZ xYZ4 = new XYZ(analyticalLoadData6.StartX, analyticalLoadData6.StartY, analyticalLoadData6.StartZ);
				XYZ xYZ5 = new XYZ(analyticalLoadData6.EndX, analyticalLoadData6.EndY, analyticalLoadData6.EndZ);
				if (xYZ4.DistanceTo(xYZ5) < 0.1)
				{
					continue;
				}
				XYZ source = (xYZ5 - xYZ4).Normalize();
				if (!(Math.Abs(xYZ3.DotProduct(source)) < 0.98))
				{
					double num11 = xYZ2.DistanceTo(xYZ4);
					if (num11 > 0.005 && num11 <= num)
					{
						XYZ xYZ6 = (xYZ2 + xYZ4) * 0.5;
						analyticalLoadData5.EndX = xYZ6.X;
						analyticalLoadData5.EndY = xYZ6.Y;
						analyticalLoadData5.EndZ = xYZ6.Z;
						analyticalLoadData5.LoadLength = Math.Round(xYZ.DistanceTo(xYZ6), 3);
						analyticalLoadData6.StartX = xYZ6.X;
						analyticalLoadData6.StartY = xYZ6.Y;
						analyticalLoadData6.StartZ = xYZ6.Z;
						analyticalLoadData6.LoadLength = Math.Round(xYZ6.DistanceTo(xYZ5), 3);
					}
				}
			}
		}
	}

	private static bool eFI9jF28Rnw(string string_18)
	{
		if (string.IsNullOrEmpty(string_18))
		{
			return false;
		}
		return string_18.StartsWith("Tuong co cua", StringComparison.OrdinalIgnoreCase);
	}

	private double wQ09jYSy3Oo()
	{
		if (GlobalDoorCoefficient <= 0.0 || GlobalDoorCoefficient > 1.0)
		{
			return 0.8;
		}
		return GlobalDoorCoefficient;
	}

	private static double PQN9jdocUNI(double double_24)
	{
		return Math.Round(double_24 / 1000.0 * 18.0 + 0.54, 2);
	}

	private AnalyticalWallLoadConfig Kkv9jpwKvyJ(double double_24, bool bool_30)
	{
		if (QuickWallConfigs != null && QuickWallConfigs.Count != 0)
		{
			List<AnalyticalWallLoadConfig> list = QuickWallConfigs.Where((AnalyticalWallLoadConfig c) => c != null && c.LoaiCauTao != "LanCan" && c.LoaiCauTao != "VachKinh" && c.DayGachMem > 0.0).ToList();
			if (list.Count != 0)
			{
				AnalyticalWallLoadConfig analyticalWallLoadConfig = list.OrderBy((AnalyticalWallLoadConfig c) => Math.Abs(c.DayGachMem - double_24)).First();
				if (!bool_30 || Math.Abs(analyticalWallLoadConfig.DayGachMem - double_24) <= 25.0)
				{
					return analyticalWallLoadConfig;
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private static string t0V9jtAgwLs(AnalyticalWallLoadConfig analyticalWallLoadConfig_1, double double_24, bool bool_30)
	{
		if (bool_30)
		{
			if (analyticalWallLoadConfig_1 != null)
			{
				return $"Tuong co cua {analyticalWallLoadConfig_1.TenCauTao} (C:{double_24}mm)";
			}
			return $"Tuong co cua (C:{double_24}mm)";
		}
		if (analyticalWallLoadConfig_1 == null)
		{
			return $"Tuong CAD la (C:{double_24}mm)";
		}
		return $"Tuong {analyticalWallLoadConfig_1.TenCauTao} (C:{double_24}mm)";
	}

	private WallTypeLoadConfig Oe59jzHF7Th(double double_24, bool bool_30)
	{
		if (WallTypeConfigs == null || WallTypeConfigs.Count == 0)
		{
			return null;
		}
		return (from w in WallTypeConfigs
			where w != null && w.MappedAreaLoad > 0.0 && eFI9jF28Rnw(w.WallTypeName) == bool_30 && Math.Abs(w.Thickness - double_24) <= 25.0
			orderby Math.Abs(w.Thickness - double_24), w.Count descending
			select w).FirstOrDefault();
	}

	private double kfE9NVH6GeC(double double_24)
	{
		return GVC9NnY0PwB(double_24, bool_30: false);
	}

	private double GVC9NnY0PwB(double double_24, bool bool_30)
	{
		WallTypeLoadConfig iCLZ2Z9vBhPGQpeMINk7 = Oe59jzHF7Th(double_24, bool_30) ?? Oe59jzHF7Th(double_24, !bool_30);
		if (iCLZ2Z9vBhPGQpeMINk7 != null)
		{
			return iCLZ2Z9vBhPGQpeMINk7.MappedAreaLoad;
		}
		AnalyticalWallLoadConfig analyticalWallLoadConfig = Kkv9jpwKvyJ(double_24, bool_30: true);
		if (analyticalWallLoadConfig != null)
		{
			double areaLoadTC = analyticalWallLoadConfig.GetAreaLoadTC();
			if (!(areaLoadTC <= 0.0))
			{
				return areaLoadTC;
			}
		}
		return PQN9jdocUNI(double_24);
	}

	private static void hMC9NsMqNio(WallOnBeamItem wallOnBeamItem_0, double double_24, bool bool_30)
	{
		wallOnBeamItem_0.AreaLoad = double_24;
		wallOnBeamItem_0.BaseLineLoad = Math.Round(double_24 * (wallOnBeamItem_0.WallHeight / 1000.0), 2);
		wallOnBeamItem_0.LineLoad = ((!bool_30) ? 0.0 : Math.Round(wallOnBeamItem_0.BaseLineLoad * wallOnBeamItem_0.DoorCoefficient, 2));
	}

	private WallOnBeamItem ACu9NHHFh8J(AnalyticalLoadData analyticalLoadData_1)
	{
		if (analyticalLoadData_1 == null || string.IsNullOrEmpty(analyticalLoadData_1.WallUniqueId) || QPX9Th9R3oF == null)
		{
			return null;
		}
		return QPX9Th9R3oF.FirstOrDefault((WallOnBeamItem w) => w.UniqueId == analyticalLoadData_1.WallUniqueId);
	}

	private void aRM9NUy2Ase(IEnumerable<WallOnBeamItem> ienumerable_0)
	{
		Dictionary<string, WallOnBeamItem> dictionary = new Dictionary<string, WallOnBeamItem>();
		foreach (WallOnBeamItem item in ienumerable_0)
		{
			if (item != null && !string.IsNullOrEmpty(item.UniqueId) && !dictionary.ContainsKey(item.UniqueId))
			{
				dictionary[item.UniqueId] = item;
			}
		}
		if (dictionary.Count == 0)
		{
			return;
		}
		foreach (AnalyticalLoadData simulatedLoad in SimulatedLoads)
		{
			if (simulatedLoad.WallUniqueId != null && dictionary.TryGetValue(simulatedLoad.WallUniqueId, out var value))
			{
				simulatedLoad.Value1 = value.LineLoad;
				simulatedLoad.Value2 = value.LineLoad;
				simulatedLoad.WallThickness = value.Thickness;
			}
		}
	}

	private void dVB9NLfWyvo(WallTypeLoadConfig wallTypeLoadConfig_1)
	{
		if (wallTypeLoadConfig_1 == null || SimulatedLoads == null)
		{
			return;
		}
		double num = VhM9NiYYeuP();
		double num2 = wQ09jYSy3Oo();
		foreach (AnalyticalLoadData simulatedLoad in SimulatedLoads)
		{
			string text = simulatedLoad.WallUniqueId ?? "";
			bool flag = text.StartsWith("CUSTOM_WALL_", StringComparison.OrdinalIgnoreCase);
			bool flag2 = text.StartsWith("CAD Cua_", StringComparison.OrdinalIgnoreCase);
			if (flag || flag2)
			{
				double double_ = dXh9Nmsinh5(simulatedLoad);
				WallTypeLoadConfig iCLZ2Z9vBhPGQpeMINk7 = Oe59jzHF7Th(double_, flag2) ?? Oe59jzHF7Th(double_, !flag2);
				if (iCLZ2Z9vBhPGQpeMINk7 == wallTypeLoadConfig_1)
				{
					double value = (simulatedLoad.Value1 = Math.Round(iCLZ2Z9vBhPGQpeMINk7.MappedAreaLoad * num * ((!flag2) ? 1.0 : num2), 2));
					simulatedLoad.Value2 = value;
				}
			}
		}
	}

	private void RHV9NCiVptG(WallOnBeamItem wallOnBeamItem_0, double double_24, bool bool_30)
	{
		string tSWDHOEZ0An = wallOnBeamItem_0.WallTypeName;
		WallTypeLoadConfig iCLZ2Z9vBhPGQpeMINk7 = (from w in WallTypeConfigs
			where w != null && eFI9jF28Rnw(w.WallTypeName) == bool_30 && Math.Abs(w.Thickness - double_24) <= 25.0
			orderby Math.Abs(w.Thickness - double_24), w.Count descending
			select w).FirstOrDefault();
		double num;
		WallTypeLoadConfig iCLZ2Z9vBhPGQpeMINk8;
		object obj;
		if (iCLZ2Z9vBhPGQpeMINk7 == null)
		{
			AnalyticalWallLoadConfig analyticalWallLoadConfig = Kkv9jpwKvyJ(double_24, bool_30: true);
			AnalyticalWallLoadConfig analyticalWallLoadConfig2 = analyticalWallLoadConfig ?? Kkv9jpwKvyJ(double_24, bool_30: false);
			string WLXDHgV8TpL = t0V9jtAgwLs(analyticalWallLoadConfig, double_24, bool_30);
			iCLZ2Z9vBhPGQpeMINk7 = WallTypeConfigs.FirstOrDefault((WallTypeLoadConfig w) => w.WallTypeName == WLXDHgV8TpL);
			if (iCLZ2Z9vBhPGQpeMINk7 == null)
			{
				num = analyticalWallLoadConfig2?.GetAreaLoadTC() ?? 0.0;
				iCLZ2Z9vBhPGQpeMINk8 = new WallTypeLoadConfig
				{
					WallTypeName = WLXDHgV8TpL,
					Thickness = double_24,
					DefaultHeight = wallOnBeamItem_0.WallHeight,
					Count = 0
				};
				if (analyticalWallLoadConfig2 != null)
				{
					obj = analyticalWallLoadConfig2.TenCauTao;
					if (obj != null)
					{
						goto IL_01d0;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_01d0;
			}
		}
		goto IL_00c4;
		IL_01d0:
		iCLZ2Z9vBhPGQpeMINk8.MatchedConfigName = (string)obj;
		iCLZ2Z9vBhPGQpeMINk8.MappedAreaLoad = ((num <= 0.0) ? PQN9jdocUNI(double_24) : num);
		iCLZ2Z9vBhPGQpeMINk7 = iCLZ2Z9vBhPGQpeMINk8;
		iCLZ2Z9vBhPGQpeMINk7.PropertyChanged += OGn9j223XZe;
		WallTypeConfigs.Add(iCLZ2Z9vBhPGQpeMINk7);
		goto IL_00c4;
		IL_00c4:
		if (iCLZ2Z9vBhPGQpeMINk7.WallTypeName != tSWDHOEZ0An)
		{
			WallTypeLoadConfig iCLZ2Z9vBhPGQpeMINk9 = WallTypeConfigs.FirstOrDefault((WallTypeLoadConfig w) => w.WallTypeName == tSWDHOEZ0An);
			if (iCLZ2Z9vBhPGQpeMINk9 != null)
			{
				iCLZ2Z9vBhPGQpeMINk9.Count = Math.Max(0, iCLZ2Z9vBhPGQpeMINk9.Count - 1);
				if (iCLZ2Z9vBhPGQpeMINk9.Count == 0)
				{
					iCLZ2Z9vBhPGQpeMINk9.PropertyChanged -= OGn9j223XZe;
					if (qlO9TbXdVUS == iCLZ2Z9vBhPGQpeMINk9)
					{
						qlO9TbXdVUS = null;
						OnPropertyChanged("SelectedWallTypeConfig");
					}
					WallTypeConfigs.Remove(iCLZ2Z9vBhPGQpeMINk9);
				}
			}
			iCLZ2Z9vBhPGQpeMINk7.Count++;
		}
		wallOnBeamItem_0.WallTypeName = iCLZ2Z9vBhPGQpeMINk7.WallTypeName;
		wallOnBeamItem_0.Thickness = iCLZ2Z9vBhPGQpeMINk7.Thickness;
		wallOnBeamItem_0.DoorCoefficient = (bool_30 ? wQ09jYSy3Oo() : 1.0);
		hMC9NsMqNio(wallOnBeamItem_0, iCLZ2Z9vBhPGQpeMINk7.MappedAreaLoad, iCLZ2Z9vBhPGQpeMINk7.IsChecked);
	}

	private double VhM9NiYYeuP()
	{
		if (QuickWallEffectiveHeight <= 0.0)
		{
			if (QuickWallHeight <= 0.0)
			{
				return 2.8;
			}
			return Math.Max(0.5, (QuickWallHeight - QuickWallBeamSubHeight) / 1000.0);
		}
		return QuickWallEffectiveHeight / 1000.0;
	}

	private void Lxh9NecMKwG(object object_3)
	{
		int num = SelectedBatchWallTypeIndex;
		int result;
		if (object_3 is int num2)
		{
			num = num2;
		}
		else if (object_3 is string s && int.TryParse(s, out result))
		{
			num = result;
		}
		List<AnalyticalLoadData> list = ((SelectedLoadsList.Count <= 0) ? SimulatedLoads.Where((AnalyticalLoadData l) => l.IsSelected).ToList() : SelectedLoadsList.ToList());
		if (list.Count == 0 && SelectedElementsList != null && SelectedElementsList.Count > 0)
		{
			HashSet<int> OxoDHKeI7H2 = new HashSet<int>(from f in SelectedElementsList.OfType<AnalyticalFrameData>()
				where f.FrameType == "Beam"
				select f.RevitId);
			if (OxoDHKeI7H2.Count > 0)
			{
				list = SimulatedLoads.Where((AnalyticalLoadData l) => l.ElementType == "Beam" && OxoDHKeI7H2.Contains(l.ElementId)).ToList();
			}
		}
		if (list.Count != 0)
		{
			double num3 = VhM9NiYYeuP();
			double num4 = wQ09jYSy3Oo();
			HashSet<WallOnBeamItem> hashSet = new HashSet<WallOnBeamItem>();
			int num5 = 0;
			foreach (AnalyticalLoadData item in list)
			{
				if (num < 0 || num > 4)
				{
					switch (num)
					{
					case 5:
					{
						double num7 = kfE9NVH6GeC(100.0);
						double num8 = 1.1;
						AnalyticalWallLoadConfig analyticalWallLoadConfig2 = QuickWallConfigs?.FirstOrDefault((AnalyticalWallLoadConfig c) => c.TenCauTao != null && (c.TenCauTao.IndexOf("ban cong", StringComparison.OrdinalIgnoreCase) >= 0 || c.TenCauTao.IndexOf("lan can", StringComparison.OrdinalIgnoreCase) >= 0));
						if (analyticalWallLoadConfig2 != null)
						{
							double areaLoadTC2 = analyticalWallLoadConfig2.GetAreaLoadTC();
							if (!(areaLoadTC2 <= 0.0))
							{
								num7 = areaLoadTC2;
							}
						}
						double num9 = Math.Round(num7 * num8, 2);
						if (!(num9 > 0.0))
						{
							num9 = 2.4;
						}
						item.Value1 = num9;
						item.Value2 = num9;
						item.WallUniqueId = "CUSTOM_BALCONY";
						item.WallThickness = 100.0;
						break;
					}
					case 6:
					{
						double num6 = 0.8;
						AnalyticalWallLoadConfig analyticalWallLoadConfig = QuickWallConfigs?.FirstOrDefault((AnalyticalWallLoadConfig c) => c.TenCauTao != null && c.TenCauTao.IndexOf("kinh", StringComparison.OrdinalIgnoreCase) >= 0);
						if (analyticalWallLoadConfig != null)
						{
							double areaLoadTC = analyticalWallLoadConfig.GetAreaLoadTC();
							if (!(areaLoadTC <= 0.0))
							{
								num6 = Math.Round(areaLoadTC * 1.1, 2);
							}
						}
						item.Value1 = num6;
						item.Value2 = num6;
						item.WallUniqueId = "CUSTOM_RAILING";
						item.WallThickness = 0.0;
						break;
					}
					}
				}
				else
				{
					bool flag = num == 1 || num == 3 || num == 4;
					double num10;
					if (num > 1)
					{
						if (num > 3)
						{
							WallOnBeamItem wallOnBeamItem = ACu9NHHFh8J(item);
							if (wallOnBeamItem != null && !(wallOnBeamItem.Thickness <= 0.0))
							{
								num10 = wallOnBeamItem.Thickness;
							}
							else
							{
								num10 = ((item.WallThickness <= 0.0) ? ((double)((!(item.Value1 <= 6.0)) ? 200 : 100)) : item.WallThickness);
							}
						}
						else
						{
							num10 = 100.0;
						}
					}
					else
					{
						num10 = 200.0;
					}
					WallOnBeamItem wallOnBeamItem2 = ACu9NHHFh8J(item);
					if (wallOnBeamItem2 == null)
					{
						double value = (item.Value1 = Math.Round(GVC9NnY0PwB(num10, flag) * num3 * ((!flag) ? 1.0 : num4), 2));
						item.Value2 = value;
						item.WallThickness = num10;
						item.WallUniqueId = ((!flag) ? $"CUSTOM_WALL_{(int)Math.Round(num10)}" : $"CAD Cua_{(int)Math.Round(num10)}");
					}
					else
					{
						RHV9NCiVptG(wallOnBeamItem2, num10, flag);
						hashSet.Add(wallOnBeamItem2);
					}
				}
				num5++;
			}
			if (hashSet.Count > 0)
			{
				aRM9NUy2Ase(hashSet);
			}
			dfO9jjQSpvn();
			Uey9mJymtfU();
			OnPropertyChanged("BatchWallTypePreview");
			cGi9m01KI9V($"Đã đổi loại tường cho {num5} đoạn tải (đồng bộ với bảng cấu hình tải tường).", "Success");
		}
		else
		{
			cGi9m01KI9V("Chưa chọn tải nào trên mặt bằng để đổi loại tường.", "Warning");
			MessageBox.Show("Vui lòng quét chọn hoặc click chọn ít nhất 1 đoạn tải (hoặc dầm có tải) trên mặt bằng để đổi loại tường.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void NyP9Nldtu7m(object object_3)
	{
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		if (SelectedElementsList != null)
		{
			foreach (object selectedElements in SelectedElementsList)
			{
				if (selectedElements is AnalyticalFrameData { FrameType: "Beam", RevitId: not 0 } analyticalFrameData2)
				{
					hashSet.Add(analyticalFrameData2.RevitId);
				}
			}
		}
		foreach (AnalyticalLoadData item in (SelectedLoadsList.Count > 0) ? SelectedLoadsList.ToList() : SimulatedLoads.Where((AnalyticalLoadData l) => l.IsSelected).ToList())
		{
			if (item.ElementType == "Beam" && item.ElementId != 0)
			{
				hashSet.Add(item.ElementId);
				hashSet2.Add(item.RevitLoadId);
			}
		}
		if (hashSet.Count == 0)
		{
			cGi9m01KI9V("Chưa chọn dầm hoặc đoạn tải trên dầm để gộp tải.", "Warning");
			MessageBox.Show("Vui lòng chọn ít nhất 1 dầm (hoặc đoạn tải tường trên dầm) trên mặt bằng để gộp tải theo chiều dày tường lớn nhất.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		HashSet<int> hashSet_ = (((SelectedElementsList == null || !SelectedElementsList.Any((object e) => e is AnalyticalFrameData analyticalFrameData3 && analyticalFrameData3.FrameType == "Beam")) && hashSet2.Count > 0) ? hashSet2 : null);
		Ln89Njkj96J(hashSet, bool_30: false, hashSet_);
	}

	private void Orv9NMaFrtQ(object object_3)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (Beams == null || Beams.Count <= 0)
		{
			if (SelectedStory != null)
			{
				double elevation = SelectedStory.Elevation;
				foreach (AnalyticalLoadData simulatedLoad in SimulatedLoads)
				{
					if (simulatedLoad.ElementType == "Beam" && simulatedLoad.ElementId != 0 && Math.Abs((simulatedLoad.StartZ + simulatedLoad.EndZ) / 2.0 - elevation) <= 0.5)
					{
						hashSet.Add(simulatedLoad.ElementId);
					}
				}
			}
		}
		else
		{
			foreach (AnalyticalFrameData beam in Beams)
			{
				if (beam.RevitId != 0)
				{
					hashSet.Add(beam.RevitId);
				}
			}
		}
		if (hashSet.Count != 0)
		{
			Ln89Njkj96J(hashSet, bool_30: true);
		}
		else
		{
			cGi9m01KI9V("Không tìm thấy dầm nào trên mặt bằng hiện tại để gộp tải.", "Warning");
		}
	}

	private List<Tuple<double, double>> pf39N902wDR(AnalyticalFrameData analyticalFrameData_0)
	{
		List<Tuple<double, double>> list = new List<Tuple<double, double>>();
		if (analyticalFrameData_0 == null || !(analyticalFrameData_0.Length > 0.01))
		{
			return list;
		}
		double length = analyticalFrameData_0.Length;
		double f7fDHkpSDmr = (analyticalFrameData_0.Z1 + analyticalFrameData_0.Z2) / 2.0;
		XYZ xYZ = new XYZ(analyticalFrameData_0.X1, analyticalFrameData_0.Y1, 0.0);
		XYZ xYZ2 = new XYZ(analyticalFrameData_0.X2, analyticalFrameData_0.Y2, 0.0);
		double num = xYZ.DistanceTo(xYZ2);
		if (num > 0.01)
		{
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			List<double> list2 = new List<double> { 0.0, length };
			double num2 = 0.25;
			foreach (AnalyticalFrameData item3 in (Columns != null && Columns.Count > 0) ? Columns.ToList() : aLl9NOJT2MT.Where((AnalyticalFrameData f) => f.FrameType == "Column" && Math.Abs(f.LevelElevation - f7fDHkpSDmr) <= 2.5).ToList())
			{
				XYZ xYZ4 = new XYZ(item3.X1, item3.Y1, 0.0);
				double num3 = (xYZ4 - xYZ).DotProduct(xYZ3);
				if (!(num3 <= num2) && !(num3 >= num - num2))
				{
					XYZ source = xYZ + xYZ3 * num3;
					if (xYZ4.DistanceTo(source) <= 0.35)
					{
						double item = num3 * (length / num);
						list2.Add(item);
					}
				}
			}
			foreach (AnalyticalFrameData item4 in (Beams != null && Beams.Count > 0) ? Beams.Where((AnalyticalFrameData b) => b.RevitId != analyticalFrameData_0.RevitId).ToList() : aLl9NOJT2MT.Where((AnalyticalFrameData f) => f.FrameType == "Beam" && f.RevitId != analyticalFrameData_0.RevitId && Math.Abs((f.Z1 + f.Z2) * 0.5 - f7fDHkpSDmr) <= 0.5).ToList())
			{
				if (yD49j6gokg0(item4))
				{
					continue;
				}
				XYZ xYZ5 = new XYZ(item4.X1, item4.Y1, 0.0);
				XYZ xYZ6 = new XYZ(item4.X2, item4.Y2, 0.0);
				double num4 = xYZ5.DistanceTo(xYZ6);
				if (num4 <= 0.05)
				{
					continue;
				}
				XYZ xYZ7 = (xYZ6 - xYZ5).Normalize();
				double num5 = xYZ3.X * xYZ7.Y - xYZ3.Y * xYZ7.X;
				if (Math.Abs(num5) <= 0.15)
				{
					XYZ xYZ8 = xYZ5 - xYZ;
					if ((xYZ8 - xYZ3 * xYZ8.DotProduct(xYZ3)).GetLength() <= 0.2)
					{
						double num6 = xYZ8.DotProduct(xYZ3);
						double num7 = (xYZ6 - xYZ).DotProduct(xYZ3);
						if (!(num6 <= num2) && num6 < num - num2)
						{
							list2.Add(num6 * (length / num));
						}
						if (num7 > num2 && num7 < num - num2)
						{
							list2.Add(num7 * (length / num));
						}
					}
				}
				else
				{
					double num8 = xYZ5.X - xYZ.X;
					double num9 = xYZ5.Y - xYZ.Y;
					double num10 = (num8 * xYZ7.Y - num9 * xYZ7.X) / num5;
					double num11 = (num8 * xYZ3.Y - num9 * xYZ3.X) / num5;
					if (num10 > num2 && num10 < num - num2 && num11 >= -0.25 && num11 <= num4 + 0.25)
					{
						double item2 = num10 * (length / num);
						list2.Add(item2);
					}
				}
			}
			list2.Sort();
			List<double> list3 = new List<double> { 0.0 };
			foreach (double item5 in list2)
			{
				double num12 = Math.Max(0.0, Math.Min(length, item5));
				if (num12 - list3[list3.Count - 1] > 0.3)
				{
					list3.Add(num12);
				}
			}
			if (length - list3[list3.Count - 1] > 0.3 || list3.Count <= 1)
			{
				if (!(list3[list3.Count - 1] >= length))
				{
					list3.Add(length);
				}
			}
			else
			{
				list3[list3.Count - 1] = length;
			}
			for (int num13 = 0; num13 < list3.Count - 1; num13++)
			{
				list.Add(Tuple.Create(list3[num13], list3[num13 + 1]));
			}
			return list;
		}
		list.Add(Tuple.Create(0.0, length));
		return list;
	}

	private static void oTV9Nx8kZss(AnalyticalLoadData analyticalLoadData_1, AnalyticalFrameData analyticalFrameData_0, out double double_24, out double double_25)
	{
		double length = analyticalFrameData_0.Length;
		if (length > 0.001)
		{
			if (!(Math.Abs(analyticalLoadData_1.StartX) <= 0.0001) || Math.Abs(analyticalLoadData_1.StartY) > 0.0001 || Math.Abs(analyticalLoadData_1.EndX) > 0.0001 || Math.Abs(analyticalLoadData_1.EndY) > 0.0001)
			{
				XYZ xYZ = new XYZ(analyticalFrameData_0.X1, analyticalFrameData_0.Y1, 0.0);
				XYZ xYZ2 = new XYZ(analyticalFrameData_0.X2, analyticalFrameData_0.Y2, 0.0);
				double num = xYZ.DistanceTo(xYZ2);
				if (num > 0.001)
				{
					XYZ source = (xYZ2 - xYZ).Normalize();
					double val = (new XYZ(analyticalLoadData_1.StartX, analyticalLoadData_1.StartY, 0.0) - xYZ).DotProduct(source) * (length / num);
					double val2 = (new XYZ(analyticalLoadData_1.EndX, analyticalLoadData_1.EndY, 0.0) - xYZ).DotProduct(source) * (length / num);
					double_24 = Math.Max(0.0, Math.Min(length, Math.Min(val, val2)));
					double_25 = Math.Max(0.0, Math.Min(length, Math.Max(val, val2)));
					return;
				}
			}
			if (analyticalLoadData_1.LoadLength <= 0.001)
			{
				double_24 = 0.0;
				double_25 = length;
			}
			else
			{
				double_24 = Math.Max(0.0, Math.Min(length, analyticalLoadData_1.StartOffset));
				double_25 = Math.Max(0.0, Math.Min(length, analyticalLoadData_1.StartOffset + analyticalLoadData_1.LoadLength));
			}
		}
		else
		{
			double_24 = 0.0;
			double_25 = 0.0;
		}
	}

	private static double dXh9Nmsinh5(AnalyticalLoadData analyticalLoadData_1)
	{
		double num = analyticalLoadData_1.WallThickness;
		if (num <= 0.0)
		{
			string text = analyticalLoadData_1.WallUniqueId ?? "";
			double num2 = Math.Max(Math.Abs(analyticalLoadData_1.Value1), Math.Abs(analyticalLoadData_1.Value2));
			if (text.IndexOf("200", StringComparison.OrdinalIgnoreCase) >= 0 || !(num2 < 7.0))
			{
				num = 200.0;
			}
			else
			{
				num = ((text.IndexOf("100", StringComparison.OrdinalIgnoreCase) < 0 && num2 < 3.5) ? 100.0 : 100.0);
			}
		}
		return num;
	}

	private void Ln89Njkj96J(HashSet<int> hashSet_0, bool bool_30, HashSet<int> hashSet_1 = null)
	{
		if (SimulatedLoads == null || SimulatedLoads.Count == 0)
		{
			cGi9m01KI9V("Chưa có tải trọng giả lập nào để gộp.", "Warning");
			return;
		}
		qEa9mGhiXIm();
		double num = VhM9NiYYeuP();
		int num2 = 0;
		int num3 = 0;
		HashSet<AnalyticalLoadData> hweDHFxdS9Q = new HashSet<AnalyticalLoadData>();
		List<AnalyticalLoadData> list = new List<AnalyticalLoadData>();
		foreach (int lXLDUVmxxgc in hashSet_0)
		{
			AnalyticalFrameData analyticalFrameData2 = Beams.FirstOrDefault((AnalyticalFrameData b) => b.RevitId == lXLDUVmxxgc) ?? aLl9NOJT2MT.FirstOrDefault((AnalyticalFrameData f) => f.RevitId == lXLDUVmxxgc && f.FrameType == "Beam");
			if (analyticalFrameData2 == null || analyticalFrameData2.Length <= 0.01)
			{
				continue;
			}
			List<AnalyticalLoadData> list2 = SimulatedLoads.Where((AnalyticalLoadData l) => l.ElementType == "Beam" && l.ElementId == lXLDUVmxxgc && !hweDHFxdS9Q.Contains(l)).ToList();
			if (list2.Count == 0)
			{
				continue;
			}
			List<Tuple<double, double>> list3 = pf39N902wDR(analyticalFrameData2);
			if (list3.Count == 0)
			{
				continue;
			}
			List<Tuple<AnalyticalLoadData, double, double>> list4 = new List<Tuple<AnalyticalLoadData, double, double>>();
			foreach (AnalyticalLoadData item2 in list2)
			{
				oTV9Nx8kZss(item2, analyticalFrameData2, out var double_, out var double_2);
				if (double_2 - double_ <= 0.01)
				{
					hweDHFxdS9Q.Add(item2);
				}
				else
				{
					list4.Add(Tuple.Create(item2, double_, double_2));
				}
			}
			foreach (AnalyticalLoadData item3 in list2)
			{
				hweDHFxdS9Q.Add(item3);
				SelectedLoadsList.Remove(item3);
			}
			foreach (Tuple<double, double> item4 in list3)
			{
				double PFRDUHnJyuZ = item4.Item1;
				double n35DUULaRO0 = item4.Item2;
				double num4 = n35DUULaRO0 - PFRDUHnJyuZ;
				if (num4 <= 0.05)
				{
					continue;
				}
				List<Tuple<AnalyticalLoadData, double, double>> list5 = new List<Tuple<AnalyticalLoadData, double, double>>();
				foreach (Tuple<AnalyticalLoadData, double, double> item5 in list4)
				{
					double num5 = Math.Max(PFRDUHnJyuZ, item5.Item2);
					double num6 = Math.Min(n35DUULaRO0, item5.Item3);
					if (num6 - num5 >= 0.03)
					{
						list5.Add(Tuple.Create(item5.Item1, num5, num6));
					}
				}
				if (list5.Count == 0)
				{
					continue;
				}
				if (hashSet_1 == null || list5.Any((Tuple<AnalyticalLoadData, double, double> p) => hashSet_1.Contains(p.Item1.RevitLoadId)))
				{
					double TyMDULDU19a = Math.Min(0.3, num4 * 0.25);
					List<Tuple<AnalyticalLoadData, double, double>> list6 = list5.Where((Tuple<AnalyticalLoadData, double, double> p) =>
					{
						double num13 = p.Item3 - p.Item2;
						return (!((p.Item2 - PFRDUHnJyuZ <= 0.05) | (n35DUULaRO0 - p.Item3 <= 0.05)) || !(num13 <= TyMDULDU19a)) ? true : false;
					}).ToList();
					if (list6.Count != 0)
					{
						double num7 = 0.0;
						double num8 = 0.0;
						AnalyticalLoadData analyticalLoadData = list6[0].Item1;
						foreach (Tuple<AnalyticalLoadData, double, double> item6 in list6)
						{
							AnalyticalLoadData item = item6.Item1;
							double num9 = Math.Max(Math.Abs(item.Value1), Math.Abs(item.Value2));
							double num10 = dXh9Nmsinh5(item);
							if (!(num10 <= num7 + 0.1) || (Math.Abs(num10 - num7) <= 0.1 && num9 > num8))
							{
								num7 = num10;
								num8 = num9;
								analyticalLoadData = item;
							}
						}
						double val = Math.Round(kfE9NVH6GeC(num7) * num, 2);
						double num11 = Math.Max(num8, val);
						AnalyticalLoadData analyticalLoadData2 = analyticalLoadData.dL89xrarasb();
						analyticalLoadData2.RevitLoadId = -1000 - SimulatedLoads.Count - list.Count - 1;
						analyticalLoadData2.ElementId = analyticalFrameData2.RevitId;
						analyticalLoadData2.ElementType = "Beam";
						analyticalLoadData2.StartOffset = Math.Round(PFRDUHnJyuZ, 3);
						analyticalLoadData2.LoadLength = Math.Round(num4, 3);
						analyticalLoadData2.IsPartial = !(PFRDUHnJyuZ <= 0.005) || Math.Abs(num4 - analyticalFrameData2.Length) > 0.01;
						analyticalLoadData2.WallThickness = num7;
						analyticalLoadData2.Value1 = num11;
						analyticalLoadData2.Value2 = num11;
						analyticalLoadData2.WallUniqueId = $"CUSTOM_WALL_{(int)Math.Round(num7)}";
						YFw9j4fQxnK(analyticalLoadData2, analyticalFrameData2);
						list.Add(analyticalLoadData2);
						num2++;
						if (list5.Count > 1)
						{
							num3 += list5.Count - 1;
						}
					}
					else
					{
						num3 += list5.Count;
					}
					continue;
				}
				foreach (Tuple<AnalyticalLoadData, double, double> item7 in list5)
				{
					AnalyticalLoadData analyticalLoadData3 = item7.Item1.dL89xrarasb();
					analyticalLoadData3.RevitLoadId = -1000 - SimulatedLoads.Count - list.Count - 1;
					analyticalLoadData3.StartOffset = Math.Round(item7.Item2, 3);
					analyticalLoadData3.LoadLength = Math.Round(item7.Item3 - item7.Item2, 3);
					analyticalLoadData3.IsPartial = !(analyticalLoadData3.StartOffset <= 0.005) || Math.Abs(analyticalLoadData3.LoadLength - analyticalFrameData2.Length) > 0.01;
					YFw9j4fQxnK(analyticalLoadData3, analyticalFrameData2);
					list.Add(analyticalLoadData3);
				}
			}
		}
		foreach (AnalyticalLoadData item8 in hweDHFxdS9Q)
		{
			SimulatedLoads.Remove(item8);
		}
		foreach (AnalyticalLoadData item9 in list)
		{
			SimulatedLoads.Add(item9);
		}
		int num12 = mgQ9NNpJaFS((!bool_30) ? hashSet_0 : null);
		num3 += num12;
		dfO9jjQSpvn();
		Uey9mJymtfU();
		if (num2 > 0 || num12 > 0)
		{
			string value = ((!bool_30) ? $"{num2} đoạn dầm" : "toàn mặt bằng");
			cGi9m01KI9V($"Đã gộp tải tường theo bề dày lớn nhất cho {value} (loại bỏ {num3} đoạn lẻ/trùng).", "Success");
		}
		else
		{
			cGi9m01KI9V("Các đoạn dầm được chọn không có tải tường giả lập hợp lệ để gộp.", "Warning");
		}
	}

	private int mgQ9NNpJaFS(HashSet<int> hashSet_0)
	{
		if (SimulatedLoads == null || SimulatedLoads.Count < 2)
		{
			return 0;
		}
		double G8UDUeS1675 = SelectedStory?.Elevation ?? 0.0;
		List<AnalyticalLoadData> list = (from l in SimulatedLoads.Where((AnalyticalLoadData l) =>
			{
				if (!(l.ElementType == "Beam") && !(l.ElementType == "Free"))
				{
					return false;
				}
				return hashSet_0 == null || Math.Abs((l.StartZ + l.EndZ) * 0.5 - G8UDUeS1675) <= 0.6;
			})
			orderby (l.ElementType == "Beam") ? 1 : 0 descending, dXh9Nmsinh5(l) descending, Math.Max(Math.Abs(l.Value1), Math.Abs(l.Value2)) descending, l.LoadLength descending
			select l).ToList();
		HashSet<AnalyticalLoadData> hashSet = new HashSet<AnalyticalLoadData>();
		List<AnalyticalLoadData> list2 = new List<AnalyticalLoadData>();
		int num = 0;
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			AnalyticalLoadData analyticalLoadData = list[num2];
			if (hashSet.Contains(analyticalLoadData))
			{
				continue;
			}
			XYZ xYZ = new XYZ(analyticalLoadData.StartX, analyticalLoadData.StartY, 0.0);
			XYZ xYZ2 = new XYZ(analyticalLoadData.EndX, analyticalLoadData.EndY, 0.0);
			if (xYZ.DistanceTo(xYZ2) <= 0.05)
			{
				continue;
			}
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			double num3 = (analyticalLoadData.StartZ + analyticalLoadData.EndZ) * 0.5;
			for (int num4 = num2 + 1; num4 < list.Count; num4++)
			{
				AnalyticalLoadData I6HDU9f9b8n = list[num4];
				if (hashSet.Contains(I6HDU9f9b8n) || (hashSet_0 != null && !hashSet_0.Contains(analyticalLoadData.ElementId) && !hashSet_0.Contains(I6HDU9f9b8n.ElementId)))
				{
					continue;
				}
				double num5 = (I6HDU9f9b8n.StartZ + I6HDU9f9b8n.EndZ) * 0.5;
				if (Math.Abs(num3 - num5) > 0.5)
				{
					continue;
				}
				XYZ xYZ4 = new XYZ(I6HDU9f9b8n.StartX, I6HDU9f9b8n.StartY, 0.0);
				XYZ xYZ5 = new XYZ(I6HDU9f9b8n.EndX, I6HDU9f9b8n.EndY, 0.0);
				double num6 = xYZ4.DistanceTo(xYZ5);
				if (num6 <= 0.05)
				{
					continue;
				}
				XYZ xYZ6 = (xYZ5 - xYZ4).Normalize();
				if (Math.Abs(xYZ3.DotProduct(xYZ6)) < 0.98)
				{
					continue;
				}
				XYZ xYZ7 = xYZ4 - xYZ;
				if ((xYZ7 - xYZ3 * xYZ7.DotProduct(xYZ3)).GetLength() > 0.2)
				{
					continue;
				}
				double val = (xYZ - xYZ4).DotProduct(xYZ6);
				double val2 = (xYZ2 - xYZ4).DotProduct(xYZ6);
				double val3 = Math.Min(val, val2);
				double val4 = Math.Max(val, val2);
				double num7 = Math.Max(0.0, val3);
				double num8 = Math.Min(num6, val4);
				if (!(num8 - num7 > 0.05))
				{
					continue;
				}
				List<Tuple<double, double>> list3 = (from p in yNC9jEf3VC4(new List<Tuple<double, double>> { Tuple.Create(0.0, num6) }, new List<Tuple<double, double>> { Tuple.Create(num7, num8) })
					where p.Item2 - p.Item1 >= 0.25
					select p).ToList();
				if (list3.Count != 0)
				{
					AnalyticalFrameData analyticalFrameData2 = Beams.FirstOrDefault((AnalyticalFrameData b) => b.RevitId == I6HDU9f9b8n.ElementId) ?? aLl9NOJT2MT.FirstOrDefault((AnalyticalFrameData f) => f.RevitId == I6HDU9f9b8n.ElementId && f.FrameType == "Beam");
					Tuple<double, double> tuple = list3[0];
					XYZ xYZ8 = xYZ4 + xYZ6 * tuple.Item1;
					XYZ xYZ9 = xYZ4 + xYZ6 * tuple.Item2;
					I6HDU9f9b8n.StartX = xYZ8.X;
					I6HDU9f9b8n.StartY = xYZ8.Y;
					I6HDU9f9b8n.EndX = xYZ9.X;
					I6HDU9f9b8n.EndY = xYZ9.Y;
					I6HDU9f9b8n.LoadLength = Math.Round(tuple.Item2 - tuple.Item1, 3);
					I6HDU9f9b8n.IsPartial = true;
					if (analyticalFrameData2 != null)
					{
						oTV9Nx8kZss(I6HDU9f9b8n, analyticalFrameData2, out var double_, out var double_2);
						I6HDU9f9b8n.StartOffset = Math.Round(double_, 3);
						I6HDU9f9b8n.LoadLength = Math.Round(double_2 - double_, 3);
						YFw9j4fQxnK(I6HDU9f9b8n, analyticalFrameData2);
					}
					for (int num9 = 1; num9 < list3.Count; num9++)
					{
						Tuple<double, double> tuple2 = list3[num9];
						AnalyticalLoadData analyticalLoadData2 = I6HDU9f9b8n.dL89xrarasb();
						analyticalLoadData2.RevitLoadId = -1000 - SimulatedLoads.Count - list2.Count - 1;
						XYZ xYZ10 = xYZ4 + xYZ6 * tuple2.Item1;
						XYZ xYZ11 = xYZ4 + xYZ6 * tuple2.Item2;
						analyticalLoadData2.StartX = xYZ10.X;
						analyticalLoadData2.StartY = xYZ10.Y;
						analyticalLoadData2.EndX = xYZ11.X;
						analyticalLoadData2.EndY = xYZ11.Y;
						analyticalLoadData2.LoadLength = Math.Round(tuple2.Item2 - tuple2.Item1, 3);
						analyticalLoadData2.IsPartial = true;
						if (analyticalFrameData2 != null)
						{
							oTV9Nx8kZss(analyticalLoadData2, analyticalFrameData2, out var double_3, out var double_4);
							analyticalLoadData2.StartOffset = Math.Round(double_3, 3);
							analyticalLoadData2.LoadLength = Math.Round(double_4 - double_3, 3);
							YFw9j4fQxnK(analyticalLoadData2, analyticalFrameData2);
						}
						list2.Add(analyticalLoadData2);
					}
					num++;
				}
				else
				{
					hashSet.Add(I6HDU9f9b8n);
					SelectedLoadsList.Remove(I6HDU9f9b8n);
					num++;
				}
			}
		}
		foreach (AnalyticalLoadData item in hashSet)
		{
			SimulatedLoads.Remove(item);
		}
		foreach (AnalyticalLoadData item2 in list2)
		{
			SimulatedLoads.Add(item2);
		}
		return num;
	}

	public void YZk9NccdPql(UIDocument uidocument_1)
	{
		if (SimulatedLoads.Count == 0 || SelectedNewLoadCase == null)
		{
			return;
		}
		ssn9NSopYN4 = uidocument_1.Document;
		try
		{
			LoadCase loadCase = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LoadCase)).Cast<LoadCase>().FirstOrDefault((LoadCase loadCase_0) => loadCase_0.Name == SelectedNewLoadCase.Name);
			if (loadCase != null)
			{
				LineLoadType lineLoadType = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LineLoadType)).Cast<LineLoadType>().FirstOrDefault();
				if (lineLoadType == null)
				{
					lineLoadType = new FilteredElementCollector(ssn9NSopYN4).WhereElementIsElementType().OfCategory(BuiltInCategory.OST_LineLoads).Cast<LineLoadType>()
						.FirstOrDefault();
				}
				if (lineLoadType == null)
				{
					LineLoad lineLoad = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LineLoad)).Cast<LineLoad>().FirstOrDefault();
					if (lineLoad != null)
					{
						lineLoadType = ssn9NSopYN4.GetElement(lineLoad.GetTypeId()) as LineLoadType;
					}
				}
				if (lineLoadType == null)
				{
					foreach (Element item in new FilteredElementCollector(ssn9NSopYN4).WhereElementIsElementType().ToList())
					{
						if (!item.GetType().Name.Contains("LineLoad"))
						{
							Category category = item.Category;
							if (category == null || category.BuiltInCategory != BuiltInCategory.OST_LineLoads)
							{
								continue;
							}
						}
						lineLoadType = item as LineLoadType;
						if (lineLoadType == null)
						{
							continue;
						}
						break;
					}
				}
				if (lineLoadType != null)
				{
					new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>().ToList();
					List<AnalyticalPanel> list_ = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(AnalyticalPanel)).Cast<AnalyticalPanel>().ToList();
					int num = 0;
					double num2 = PRn9jU1LVNg();
					using TransactionGroup transactionGroup = new TransactionGroup(ssn9NSopYN4, "HT: Gan tai tuong gia lap");
					transactionGroup.Start();
					foreach (AnalyticalLoadData simulatedLoad in SimulatedLoads)
					{
						if (simulatedLoad.Value1 == 0.0 && simulatedLoad.Value2 == 0.0)
						{
							continue;
						}
						using Transaction transaction = new Transaction(ssn9NSopYN4, "HT: Tao tai tuong");
						transaction.Start();
						FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
						failureHandlingOptions.SetFailuresPreprocessor(new SuppressWarningsPreprocessor());
						transaction.SetFailureHandlingOptions(failureHandlingOptions);
						double num3 = simulatedLoad.Value1 * 1000.0;
						double num4 = simulatedLoad.Value2 * 1000.0;
						XYZ forceVector = new XYZ(0.0, 0.0, 0.0 - num3);
						XYZ forceVector2 = new XYZ(0.0, 0.0, 0.0 - num4);
						LineLoad lineLoad2 = null;
						if (simulatedLoad.ElementType == "Beam")
						{
							if (simulatedLoad.ElementId >= 0)
							{
								ElementId elementId = new ElementId(simulatedLoad.ElementId);
								if (ssn9NSopYN4.GetElement(elementId) is AnalyticalMember analyticalMember)
								{
									XYZ xYZ = new XYZ(simulatedLoad.StartX / 0.3048, simulatedLoad.StartY / 0.3048, simulatedLoad.StartZ / 0.3048 + num2);
									XYZ xYZ2 = new XYZ(simulatedLoad.EndX / 0.3048, simulatedLoad.EndY / 0.3048, simulatedLoad.EndZ / 0.3048 + num2);
									if (xYZ.DistanceTo(xYZ2) > 0.01)
									{
										if (lOY9jQbltyd(analyticalMember))
										{
											analyticalMember.SetCurve(Line.CreateBound(xYZ, xYZ2));
										}
										else if (analyticalMember.GetCurve() is Line line)
										{
											XYZ endPoint = line.GetEndPoint(0);
											XYZ xYZ3 = (line.GetEndPoint(1) - endPoint).Normalize();
											double length = line.Length;
											double num5 = Math.Max(0.0, Math.Min(length, (xYZ - endPoint).DotProduct(xYZ3)));
											double num6 = Math.Max(0.0, Math.Min(length, (xYZ2 - endPoint).DotProduct(xYZ3)));
											if (Math.Abs(num6 - num5) > 0.01)
											{
												xYZ = endPoint + xYZ3 * num5;
												xYZ2 = endPoint + xYZ3 * num6;
											}
										}
										lineLoad2 = LineLoad.Create(ssn9NSopYN4, elementId, Line.CreateBound(xYZ, xYZ2), forceVector, new XYZ(0.0, 0.0, 0.0), lineLoadType);
									}
								}
							}
							else
							{
								XYZ xYZ4 = new XYZ(simulatedLoad.StartX / 0.3048, simulatedLoad.StartY / 0.3048, simulatedLoad.StartZ / 0.3048 + num2);
								XYZ xYZ5 = new XYZ(simulatedLoad.EndX / 0.3048, simulatedLoad.EndY / 0.3048, simulatedLoad.EndZ / 0.3048 + num2);
								if (xYZ4.DistanceTo(xYZ5) > 0.01)
								{
									Line line_ = Line.CreateBound(xYZ4, xYZ5);
									AnalyticalMember analyticalMember2 = AnalyticalMemberHelper.tFS9vnTU3rX(ssn9NSopYN4, ref line_, out var bool_);
									if (analyticalMember2 != null)
									{
										if (!bool_)
										{
											analyticalMember2.StructuralRole = AnalyticalStructuralRole.StructuralRoleBeam;
											((Element)analyticalMember2).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_NoneBeam");
											if (SelectedStory != null)
											{
												Level level = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault((Level level_0) => level_0.Name == SelectedStory.Name);
												if (level != null)
												{
													hLD9jRhIjXi(analyticalMember2, level.Id);
												}
											}
											oGv9NWTAfMW.Push(analyticalMember2.Id);
										}
										lineLoad2 = LineLoad.Create(ssn9NSopYN4, analyticalMember2.Id, line_, forceVector, new XYZ(0.0, 0.0, 0.0), lineLoadType);
									}
								}
							}
						}
						else
						{
							XYZ xYZ6 = new XYZ(simulatedLoad.StartX / 0.3048, simulatedLoad.StartY / 0.3048, simulatedLoad.StartZ / 0.3048 + num2);
							XYZ xYZ7 = new XYZ(simulatedLoad.EndX / 0.3048, simulatedLoad.EndY / 0.3048, simulatedLoad.EndZ / 0.3048 + num2);
							XYZ xyz_ = (xYZ6 + xYZ7) * 0.5;
							if (xYZ6.DistanceTo(xYZ7) > 0.01)
							{
								Line line2 = Line.CreateBound(xYZ6, xYZ7);
								AnalyticalPanel analyticalPanel = new WallLoadFromLinkService(ssn9NSopYN4).mLQ9baCXrtR(xyz_, line2, list_, out var line_2);
								if (analyticalPanel != null)
								{
									AnalyticalMember analyticalMember3 = AnalyticalMemberHelper.tFS9vnTU3rX(ssn9NSopYN4, ref line_2, out var bool_2);
									if (analyticalMember3 != null)
									{
										if (!bool_2)
										{
											analyticalMember3.StructuralRole = AnalyticalStructuralRole.StructuralRoleBeam;
											((Element)analyticalMember3).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_NoneBeam");
											if (analyticalPanel.LevelId != ElementId.InvalidElementId)
											{
												hLD9jRhIjXi(analyticalMember3, analyticalPanel.LevelId);
											}
										}
										lineLoad2 = LineLoad.Create(ssn9NSopYN4, analyticalMember3.Id, line_2, forceVector, new XYZ(0.0, 0.0, 0.0), lineLoadType);
										if (!bool_2)
										{
											oGv9NWTAfMW.Push(analyticalMember3.Id);
										}
									}
								}
								else
								{
									lineLoad2 = LineLoad.Create(ssn9NSopYN4, ElementId.InvalidElementId, line2, forceVector, new XYZ(0.0, 0.0, 0.0), lineLoadType);
								}
							}
						}
						if (lineLoad2 != null)
						{
							if (!(Math.Abs(num3 - num4) <= 0.001))
							{
								lineLoad2.ForceVector2 = forceVector2;
							}
							Parameter parameter = ((Element)lineLoad2).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
							if (parameter != null && !parameter.IsReadOnly)
							{
								parameter.Set(loadCase.Id);
							}
							transaction.Commit();
							oGv9NWTAfMW.Push(lineLoad2.Id);
							num++;
						}
						else
						{
							transaction.RollBack();
						}
					}
					if (num <= 0)
					{
						transactionGroup.RollBack();
						cGi9m01KI9V("Khong gan duoc tai nao.", "Warning");
						return;
					}
					transactionGroup.Assimilate();
					SimulatedLoads.Clear();
					QPX9Th9R3oF.Clear();
					BuH9moggZjw(uidocument_1);
					cGi9m01KI9V($"Da gan thanh cong {num} tai trong tu gia lap vao Revit.", "Success");
					MessageBox.Show($"Da gan thanh cong {num} tai trong tuong tu gia lap vao mo hinh Revit.", "Hoan tat", MessageBoxButton.OK, MessageBoxImage.Asterisk);
					return;
				}
				cGi9m01KI9V("Khong tim thay LineLoadType trong model Revit. Vui long tao/load it nhat 1 LineLoad trong Revit truoc.", "Error");
			}
			else
			{
				cGi9m01KI9V("Khong tim thay Load Case tuong ung trong Revit.", "Error");
			}
		}
		catch (Exception ex)
		{
			cGi9m01KI9V("Loi khi gan tai: " + ex.Message, "Error");
		}
	}

	public void zEe9NTchapl(UIDocument uidocument_1)
	{
		if (DrawVirtualBeamStartPt == null || DrawVirtualBeamEndPt == null)
		{
			return;
		}
		double num = DrawVirtualBeamStartPt.DistanceTo(DrawVirtualBeamEndPt);
		if (num < 0.05)
		{
			cGi9m01KI9V("Chieu dai dam ao qua ngan (< 50mm).", "Warning");
			return;
		}
		ssn9NSopYN4 = uidocument_1.Document;
		try
		{
			double num2 = PRn9jU1LVNg();
			XYZ xYZ = new XYZ(DrawVirtualBeamStartPt.X / 0.3048, DrawVirtualBeamStartPt.Y / 0.3048, DrawVirtualBeamStartPt.Z / 0.3048 + num2);
			XYZ xYZ2 = new XYZ(DrawVirtualBeamEndPt.X / 0.3048, DrawVirtualBeamEndPt.Y / 0.3048, DrawVirtualBeamEndPt.Z / 0.3048 + num2);
			XYZ xyz_ = (xYZ + xYZ2) * 0.5;
			List<AnalyticalPanel> list_ = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(AnalyticalPanel)).Cast<AnalyticalPanel>().ToList();
			Line line = Line.CreateBound(xYZ, xYZ2);
			AnalyticalPanel analyticalPanel = new WallLoadFromLinkService(ssn9NSopYN4).mLQ9baCXrtR(xyz_, line, list_, out var line_);
			LineLoadType lineLoadType = new FilteredElementCollector(ssn9NSopYN4).WhereElementIsElementType().OfCategory(BuiltInCategory.OST_LineLoads).Cast<LineLoadType>()
				.FirstOrDefault();
			if (lineLoadType == null)
			{
				LineLoad lineLoad = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LineLoad)).Cast<LineLoad>().FirstOrDefault();
				if (lineLoad != null)
				{
					lineLoadType = ssn9NSopYN4.GetElement(lineLoad.GetTypeId()) as LineLoadType;
				}
			}
			LoadCase loadCase = ((SelectedNewLoadCase != null) ? new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LoadCase)).Cast<LoadCase>().FirstOrDefault((LoadCase loadCase_0) => loadCase_0.Name == SelectedNewLoadCase.Name) : new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LoadCase)).Cast<LoadCase>().FirstOrDefault());
			double num3;
			if (DrawVirtualBeamLoadValue <= 0.0)
			{
				num3 = ((!(CalculatedWallLoadValue > 0.0)) ? 4.0 : CalculatedWallLoadValue);
			}
			else
			{
				num3 = DrawVirtualBeamLoadValue;
			}
			double num4 = num3 * 1000.0;
			XYZ forceVector = new XYZ(0.0, 0.0, 0.0 - num4);
			using Transaction transaction = new Transaction(ssn9NSopYN4, "HT: Tao dam ao va gan tai");
			transaction.Start();
			FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
			failureHandlingOptions.SetFailuresPreprocessor(new SuppressWarningsPreprocessor());
			transaction.SetFailureHandlingOptions(failureHandlingOptions);
			Line line_2 = line_ ?? line;
			AnalyticalMember analyticalMember = AnalyticalMemberHelper.tFS9vnTU3rX(ssn9NSopYN4, ref line_2, out var bool_);
			if (analyticalMember != null)
			{
				if (!bool_)
				{
					analyticalMember.StructuralRole = AnalyticalStructuralRole.StructuralRoleBeam;
					((Element)analyticalMember).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_NoneBeam");
					if (analyticalPanel == null || !(analyticalPanel.LevelId != ElementId.InvalidElementId))
					{
						if (SelectedStory != null)
						{
							Level level = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault((Level level_0) => level_0.Name == SelectedStory.Name);
							if (level != null)
							{
								hLD9jRhIjXi(analyticalMember, level.Id);
							}
						}
					}
					else
					{
						hLD9jRhIjXi(analyticalMember, analyticalPanel.LevelId);
					}
					oGv9NWTAfMW.Push(analyticalMember.Id);
				}
				if (lineLoadType != null)
				{
					LineLoad lineLoad2 = LineLoad.Create(ssn9NSopYN4, analyticalMember.Id, line_2, forceVector, new XYZ(0.0, 0.0, 0.0), lineLoadType);
					if (lineLoad2 != null)
					{
						if (loadCase != null)
						{
							Parameter parameter = ((Element)lineLoad2).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
							if (parameter != null && !parameter.IsReadOnly)
							{
								parameter.Set(loadCase.Id);
							}
						}
						oGv9NWTAfMW.Push(lineLoad2.Id);
					}
				}
				transaction.Commit();
				cGi9m01KI9V($"Da tao dam ao HT_NoneBeam dai {num:F2}m va gan tai {num3:F2} kN/m.", "Success");
				BuH9moggZjw(uidocument_1);
			}
			else
			{
				transaction.RollBack();
				cGi9m01KI9V("Khong the tao AnalyticalMember cho dam ao.", "Error");
			}
		}
		catch (Exception ex)
		{
			cGi9m01KI9V("Loi khi tao dam ao: " + ex.Message, "Error");
		}
	}

	public void GjS9N3qLmIq(UIDocument uidocument_1)
	{
		ssn9NSopYN4 = uidocument_1.Document;
		List<AnalyticalLoadData> list = SimulatedLoads.Where((AnalyticalLoadData l) => l.ElementType == "Beam" && (l.Value1 != 0.0 || l.Value2 != 0.0)).ToList();
		if (list.Count == 0)
		{
			cGi9m01KI9V("Khong co tai trong gia lap nao tren Dam.", "Warning");
			return;
		}
		try
		{
			LineLoadType lineLoadType = new FilteredElementCollector(ssn9NSopYN4).WhereElementIsElementType().OfCategory(BuiltInCategory.OST_LineLoads).Cast<LineLoadType>()
				.FirstOrDefault();
			if (lineLoadType == null)
			{
				LineLoad lineLoad = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LineLoad)).Cast<LineLoad>().FirstOrDefault();
				if (lineLoad != null)
				{
					lineLoadType = ssn9NSopYN4.GetElement(lineLoad.GetTypeId()) as LineLoadType;
				}
			}
			if (lineLoadType == null)
			{
				cGi9m01KI9V("Khong tim thay LineLoadType trong model Revit.", "Error");
				return;
			}
			LoadCase loadCase = ((SelectedNewLoadCase == null) ? new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LoadCase)).Cast<LoadCase>().FirstOrDefault() : new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LoadCase)).Cast<LoadCase>().FirstOrDefault((LoadCase loadCase_0) => loadCase_0.Name == SelectedNewLoadCase.Name));
			int num = 0;
			List<AnalyticalLoadData> list2 = new List<AnalyticalLoadData>();
			double num2 = PRn9jU1LVNg();
			using TransactionGroup transactionGroup = new TransactionGroup(ssn9NSopYN4, "HT: Gan tai gia lap vao Dam");
			transactionGroup.Start();
			foreach (AnalyticalLoadData item in list)
			{
				using Transaction transaction = new Transaction(ssn9NSopYN4, "HT: Gan tai dam");
				transaction.Start();
				FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
				failureHandlingOptions.SetFailuresPreprocessor(new SuppressWarningsPreprocessor());
				transaction.SetFailureHandlingOptions(failureHandlingOptions);
				ElementId elementId = new ElementId(item.ElementId);
				if (ssn9NSopYN4.GetElement(elementId) is AnalyticalMember analyticalMember)
				{
					XYZ xYZ = new XYZ(item.StartX / 0.3048, item.StartY / 0.3048, item.StartZ / 0.3048 + num2);
					XYZ xYZ2 = new XYZ(item.EndX / 0.3048, item.EndY / 0.3048, item.EndZ / 0.3048 + num2);
					if (xYZ.DistanceTo(xYZ2) <= 0.01)
					{
						transaction.RollBack();
						continue;
					}
					if (!lOY9jQbltyd(analyticalMember))
					{
						if (analyticalMember.GetCurve() is Line line)
						{
							XYZ endPoint = line.GetEndPoint(0);
							XYZ xYZ3 = (line.GetEndPoint(1) - endPoint).Normalize();
							double length = line.Length;
							double num3 = Math.Max(0.0, Math.Min(length, (xYZ - endPoint).DotProduct(xYZ3)));
							double num4 = Math.Max(0.0, Math.Min(length, (xYZ2 - endPoint).DotProduct(xYZ3)));
							if (Math.Abs(num4 - num3) > 0.01)
							{
								xYZ = endPoint + xYZ3 * num3;
								xYZ2 = endPoint + xYZ3 * num4;
							}
						}
					}
					else
					{
						analyticalMember.SetCurve(Line.CreateBound(xYZ, xYZ2));
					}
					double num5 = item.Value1 * 1000.0;
					double num6 = item.Value2 * 1000.0;
					XYZ forceVector = new XYZ(0.0, 0.0, 0.0 - num5);
					XYZ forceVector2 = new XYZ(0.0, 0.0, 0.0 - num6);
					LineLoad lineLoad2 = LineLoad.Create(ssn9NSopYN4, elementId, Line.CreateBound(xYZ, xYZ2), forceVector, new XYZ(0.0, 0.0, 0.0), lineLoadType);
					if (lineLoad2 != null)
					{
						if (!(Math.Abs(num5 - num6) <= 0.001))
						{
							lineLoad2.ForceVector2 = forceVector2;
						}
						if (loadCase != null)
						{
							Parameter parameter = ((Element)lineLoad2).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
							if (parameter != null && !parameter.IsReadOnly)
							{
								parameter.Set(loadCase.Id);
							}
						}
						transaction.Commit();
						oGv9NWTAfMW.Push(lineLoad2.Id);
						num++;
						list2.Add(item);
					}
					else
					{
						transaction.RollBack();
					}
				}
				else
				{
					transaction.RollBack();
				}
			}
			if (num <= 0)
			{
				transactionGroup.RollBack();
				cGi9m01KI9V("Khong gan duoc tai nao vao dam.", "Warning");
				return;
			}
			transactionGroup.Assimilate();
			foreach (AnalyticalLoadData item2 in list2)
			{
				SimulatedLoads.Remove(item2);
			}
			BuH9moggZjw(uidocument_1);
			cGi9m01KI9V($"Da gan thanh cong {num} tai trong vao Dam.", "Success");
			MessageBox.Show($"Da gan thanh cong {num} tai trong tuong vao cac Dam tuong ung trong Revit.", "Hoan tat", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			cGi9m01KI9V("Loi khi gan tai vao dam: " + ex.Message, "Error");
		}
	}

	public void NDT9NZd1FQE(UIDocument uidocument_1)
	{
		ssn9NSopYN4 = uidocument_1.Document;
		if (SimulatedLoads.Where((AnalyticalLoadData l) =>
		{
			if (!(l.ElementType != "Beam"))
			{
				return false;
			}
			return l.Value1 != 0.0 || l.Value2 != 0.0;
		}).ToList().Count != 0)
		{
			M1q9NPl08av(uidocument_1);
		}
		else
		{
			cGi9m01KI9V("Khong co tai trong gia lap nao tren Canh san.", "Warning");
		}
	}

	public void M1q9NPl08av(UIDocument uidocument_1)
	{
		ssn9NSopYN4 = uidocument_1.Document;
		List<AnalyticalLoadData> list = SimulatedLoads.Where((AnalyticalLoadData l) =>
		{
			if (!(l.ElementType != "Beam"))
			{
				return false;
			}
			return l.Value1 != 0.0 || l.Value2 != 0.0;
		}).ToList();
		if (list.Count != 0)
		{
			try
			{
				LineLoadType lineLoadType = new FilteredElementCollector(ssn9NSopYN4).WhereElementIsElementType().OfCategory(BuiltInCategory.OST_LineLoads).Cast<LineLoadType>()
					.FirstOrDefault();
				if (lineLoadType == null)
				{
					LineLoad lineLoad = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LineLoad)).Cast<LineLoad>().FirstOrDefault();
					if (lineLoad != null)
					{
						lineLoadType = ssn9NSopYN4.GetElement(lineLoad.GetTypeId()) as LineLoadType;
					}
				}
				if (lineLoadType == null)
				{
					cGi9m01KI9V("Khong tim thay LineLoadType trong model Revit.", "Error");
					return;
				}
				List<AnalyticalPanel> list_ = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(AnalyticalPanel)).Cast<AnalyticalPanel>().ToList();
				LoadCase loadCase = ((SelectedNewLoadCase == null) ? new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LoadCase)).Cast<LoadCase>().FirstOrDefault() : new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(LoadCase)).Cast<LoadCase>().FirstOrDefault((LoadCase loadCase_0) => loadCase_0.Name == SelectedNewLoadCase.Name));
				WallLoadFromLinkService wallLoadFromLinkService2 = new WallLoadFromLinkService(ssn9NSopYN4);
				int num = 0;
				List<AnalyticalLoadData> list2 = new List<AnalyticalLoadData>();
				double num2 = PRn9jU1LVNg();
				using TransactionGroup transactionGroup = new TransactionGroup(ssn9NSopYN4, "HT: Chuyen doi tai san sang dam ao");
				transactionGroup.Start();
				foreach (AnalyticalLoadData item2 in list)
				{
					double num3 = (item2.StartZ + item2.EndZ) / 2.0;
					XYZ xYZ = new XYZ(item2.StartX, item2.StartY, num3);
					XYZ xYZ2 = new XYZ(item2.EndX, item2.EndY, num3);
					double num4 = xYZ.DistanceTo(xYZ2);
					if (!(num4 < 0.05))
					{
						XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
						List<double> list3 = new List<double>();
						foreach (AnalyticalFrameData item3 in aLl9NOJT2MT.Where((AnalyticalFrameData f) => f.FrameType == "Beam"))
						{
							double num5 = (item3.Z1 + item3.Z2) / 2.0;
							if (!(Math.Abs(num5 - num3) > 0.6))
							{
								XYZ xYZ4 = new XYZ(item3.X1, item3.Y1, num5);
								XYZ xYZ5 = (new XYZ(item3.X2, item3.Y2, num5) - xYZ4).Normalize();
								double num6 = xYZ3.X * xYZ5.Y - xYZ3.Y * xYZ5.X;
								if (Math.Abs(num6) > 0.01)
								{
									double num7 = xYZ4.X - xYZ.X;
									double num8 = xYZ4.Y - xYZ.Y;
									double item = (num7 * xYZ5.Y - num8 * xYZ5.X) / num6;
									double num9 = (num7 * xYZ3.Y - num8 * xYZ3.X) / num6;
									if (num9 >= -0.3 && num9 <= item3.Length + 0.3)
									{
										list3.Add(item);
									}
								}
							}
						}
						double num10 = 0.0;
						double num11 = 2.0;
						foreach (double item4 in list3)
						{
							double num12 = Math.Abs(item4);
							if (num12 < num11)
							{
								num11 = num12;
								num10 = item4;
							}
						}
						double num13 = num4;
						double num14 = 2.0;
						foreach (double item5 in list3)
						{
							double num15 = Math.Abs(item5 - num4);
							if (num15 < num14)
							{
								num14 = num15;
								num13 = item5;
							}
						}
						XYZ xYZ6 = xYZ + xYZ3 * num10;
						XYZ xYZ7 = xYZ + xYZ3 * num13;
						if (!(xYZ6.DistanceTo(xYZ7) >= 0.05))
						{
							xYZ6 = xYZ;
							xYZ7 = xYZ2;
						}
						XYZ xYZ8 = new XYZ(xYZ6.X / 0.3048, xYZ6.Y / 0.3048, xYZ6.Z / 0.3048 + num2);
						XYZ xYZ9 = new XYZ(xYZ7.X / 0.3048, xYZ7.Y / 0.3048, xYZ7.Z / 0.3048 + num2);
						XYZ xyz_ = (xYZ8 + xYZ9) * 0.5;
						Line line = Line.CreateBound(xYZ8, xYZ9);
						AnalyticalPanel analyticalPanel = wallLoadFromLinkService2.mLQ9baCXrtR(xyz_, line, list_, out var line_);
						using Transaction transaction = new Transaction(ssn9NSopYN4, "HT: Tao dam ao HT_NoneBeam");
						transaction.Start();
						FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
						failureHandlingOptions.SetFailuresPreprocessor(new SuppressWarningsPreprocessor());
						transaction.SetFailureHandlingOptions(failureHandlingOptions);
						Line line_2 = line_ ?? line;
						AnalyticalMember analyticalMember = AnalyticalMemberHelper.tFS9vnTU3rX(ssn9NSopYN4, ref line_2, out var bool_);
						if (analyticalMember == null)
						{
							transaction.RollBack();
						}
						else
						{
							if (!bool_)
							{
								analyticalMember.StructuralRole = AnalyticalStructuralRole.StructuralRoleBeam;
								((Element)analyticalMember).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_NoneBeam");
								if (analyticalPanel == null || !(analyticalPanel.LevelId != ElementId.InvalidElementId))
								{
									if (SelectedStory != null)
									{
										Level level = new FilteredElementCollector(ssn9NSopYN4).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault((Level level_0) => level_0.Name == SelectedStory.Name);
										if (level != null)
										{
											hLD9jRhIjXi(analyticalMember, level.Id);
										}
									}
								}
								else
								{
									hLD9jRhIjXi(analyticalMember, analyticalPanel.LevelId);
								}
								oGv9NWTAfMW.Push(analyticalMember.Id);
							}
							double num16 = item2.Value1 * 1000.0;
							double num17 = item2.Value2 * 1000.0;
							XYZ forceVector = new XYZ(0.0, 0.0, 0.0 - num16);
							XYZ forceVector2 = new XYZ(0.0, 0.0, 0.0 - num17);
							LineLoad lineLoad2 = LineLoad.Create(ssn9NSopYN4, analyticalMember.Id, line_2, forceVector, new XYZ(0.0, 0.0, 0.0), lineLoadType);
							if (lineLoad2 != null)
							{
								if (!(Math.Abs(num16 - num17) <= 0.001))
								{
									lineLoad2.ForceVector2 = forceVector2;
								}
								if (loadCase != null)
								{
									Parameter parameter = ((Element)lineLoad2).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
									if (parameter != null && !parameter.IsReadOnly)
									{
										parameter.Set(loadCase.Id);
									}
								}
								oGv9NWTAfMW.Push(lineLoad2.Id);
								transaction.Commit();
								num++;
								list2.Add(item2);
							}
							else
							{
								transaction.RollBack();
							}
						}
					}
				}
				if (num <= 0)
				{
					transactionGroup.RollBack();
					cGi9m01KI9V("Khong chuyen doi duoc tai nao sang dam ao.", "Warning");
				}
				else
				{
					transactionGroup.Assimilate();
					foreach (AnalyticalLoadData item6 in list2)
					{
						SimulatedLoads.Remove(item6);
					}
					BuH9moggZjw(uidocument_1);
					cGi9m01KI9V($"Da tao thanh cong {num} dam ao HT_NoneBeam va gan tai len Revit.", "Success");
					MessageBox.Show($"Da chuyen doi va gan thanh cong {num} tai tren san thanh dam ao HT_NoneBeam trong Revit.", "Hoan tat", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				return;
			}
			catch (Exception ex)
			{
				cGi9m01KI9V("Loi khi chuyen doi tai sang dam ao: " + ex.Message, "Error");
				return;
			}
		}
		cGi9m01KI9V("Khong co tai trong gia lap nao tren San can tao dam ao.", "Warning");
	}

	[CompilerGenerated]
	private bool Sqt9NRLBTwA(LoadCase loadCase_0)
	{
		return loadCase_0.Name == SelectedQuickFloorDeadLoadCase.Name;
	}

	[CompilerGenerated]
	private bool gv49NJX4gC9(LoadCase loadCase_0)
	{
		return loadCase_0.Name == SelectedQuickFloorLiveLoadCase.Name;
	}

	[CompilerGenerated]
	private bool l7t9NDyGEoS(LoadCase loadCase_0)
	{
		return loadCase_0.Name == SelectedNewLoadCase.Name;
	}

	[CompilerGenerated]
	private void nx39NbbwOAj()
	{
		HideAction?.Invoke();
	}

	[CompilerGenerated]
	private void CEx9NvYhLHi()
	{
		ShowAction?.Invoke();
	}

	[CompilerGenerated]
	private string Gs19NBQhbAp(LoadComponent loadComponent_0)
	{
		return $"{loadComponent_0.Factor}*{ssn9NSopYN4.GetElement(loadComponent_0.LoadCaseOrCombinationId)?.Name}";
	}

	[CompilerGenerated]
	private bool hXQ9NGKesgP(Level level_0)
	{
		return level_0.Name == SelectedStory.Name;
	}

	[CompilerGenerated]
	private bool UYT9NhMttpU(Level level_0)
	{
		return level_0.Name == SelectedStory.Name;
	}

	[CompilerGenerated]
	private bool o6N9NwZsac6(Level level_0)
	{
		return level_0.Name == SelectedStory.Name;
	}

	[CompilerGenerated]
	private bool NTv9NQIBUuB(Level level_0)
	{
		return level_0.Name == SelectedStory.Name;
	}

	[CompilerGenerated]
	private bool z0d9N6JD6l9(LoadCase loadCase_0)
	{
		return loadCase_0.Name == SelectedNewLoadCase.Name;
	}

	[CompilerGenerated]
	private bool v5G9Nr8YhxO(Level level_0)
	{
		return level_0.Name == SelectedStory.Name;
	}

	[CompilerGenerated]
	private bool Xl09NXg7pPo(LoadCase loadCase_0)
	{
		return loadCase_0.Name == SelectedNewLoadCase.Name;
	}

	[CompilerGenerated]
	private bool hBJ9N0ooXLJ(Level level_0)
	{
		return level_0.Name == SelectedStory.Name;
	}

	[CompilerGenerated]
	private bool jyd9N2Vb36W(LoadCase loadCase_0)
	{
		return loadCase_0.Name == SelectedNewLoadCase.Name;
	}

	[CompilerGenerated]
	private bool wGB9NfOPJ1E(LoadCase loadCase_0)
	{
		return loadCase_0.Name == SelectedNewLoadCase.Name;
	}

	[CompilerGenerated]
	private bool ltR9NImiemk(Level level_0)
	{
		return level_0.Name == SelectedStory.Name;
	}

	internal static bool DVRPHgQYR3hemdavc64t()
	{
		return o89i8eQYPZLedWPbVx0s == null;
	}
}
