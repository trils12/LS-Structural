using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Input;
using HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Rebar.Column.Circular;
using HtStructural.Addin.Features.Rebar.Foundation.Main;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.Services;
using HtStructural.Addin.Services.DraftingExport;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Rebar.Foundation.MongBang;
using HtStructural.Addin.Unsorted;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Column.Circular.Services;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class CircularColumnDetailingViewModel : INotifyPropertyChanged
{
	public class niXAQoZm3EaHMq71necW : ISelectionFilter
	{
		private BuiltInCategory WajZmZgX37N;

		private static object nMkL3oXJfTU1HAnXNIx8;

		public niXAQoZm3EaHMq71necW(BuiltInCategory builtInCategory_1)
		{
			WajZmZgX37N = builtInCategory_1;
		}

		public bool AllowElement(Element element_0)
		{
			if (element_0?.Category == null)
			{
				return false;
			}
			return element_0.Category.Id.bqynAg4Pog4() == (int)WajZmZgX37N;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool EMaAyuXJIxmEk9EhJYAu()
		{
			return nMkL3oXJfTU1HAnXNIx8 == null;
		}
	}

	private Document YuNHrRfybhe;

	private UIDocument R8CHrJ5AvUP;

	private CircularColumnExternalHandler NhQHrDCqSVV;

	private ExternalEvent AQDHrbprCCW;

	private CircularColumnGroupModel sRLHrvnL1GT;

	private readonly List<CircularColumnGroupModel> numHrB0UgoX = new List<CircularColumnGroupModel>();

	private readonly Dictionary<string, List<CircularColumnGroupModel>> hrtHrGFsmYR = new Dictionary<string, List<CircularColumnGroupModel>>(StringComparer.Ordinal);

	[CompilerGenerated]
	private List<RebarBarType> tb8Hrhy2dNe = new List<RebarBarType>();

	[CompilerGenerated]
	private List<RebarHookType> UPOHrwq2eiK = new List<RebarHookType>();

	[CompilerGenerated]
	private List<RebarShape> dLNHrQvguvE = new List<RebarShape>();

	[CompilerGenerated]
	private ObservableCollection<string> TiRHr6Q5JQe = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<string> rH9HrrptN0L = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<string> MxYHrXp5sD2 = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<string> jEyHr0K2RnD = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<string> XdFHr2aTcBh = new ObservableCollection<string>();

	[CompilerGenerated]
	private ICommand zIKHrfcmsAv;

	[CompilerGenerated]
	private ICommand gOpHrIqNELE;

	[CompilerGenerated]
	private ICommand AV8HryW8D5w;

	[CompilerGenerated]
	private ICommand vEfHrSIIkt9;

	[CompilerGenerated]
	private ICommand htxHrW0j2r5;

	[CompilerGenerated]
	private ICommand sxlHr8GQPyJ;

	[CompilerGenerated]
	private ICommand STWHr5ZhQJp;

	[CompilerGenerated]
	private ICommand TSYHru4NZgM;

	[CompilerGenerated]
	private ICommand pJWHr1OxDff;

	[CompilerGenerated]
	private ICommand HOYHr73Xk5n;

	[CompilerGenerated]
	private ICommand D4fHrOP8U14;

	[CompilerGenerated]
	private ICommand mKUHrqjAFlS;

	private string ovjHrgllpCb = "";

	private bool BPVHrakm5LA;

	private string LAHHrKVwf1W = "Chưa chọn thư mục cấu hình";

	private string XmAHrEhIJOf = "General";

	[CompilerGenerated]
	private ObservableCollection<PreviewLineItem> AnEHr4e141A = new ObservableCollection<PreviewLineItem>();

	[CompilerGenerated]
	private ObservableCollection<PreviewTextItem> SmZHrop1uDh = new ObservableCollection<PreviewTextItem>();

	[CompilerGenerated]
	private ObservableCollection<PreviewShapeItem> gqmHrkwxS6F = new ObservableCollection<PreviewShapeItem>();

	[CompilerGenerated]
	private ObservableCollection<PreviewLineItem> F0jHrAFDjea = new ObservableCollection<PreviewLineItem>();

	[CompilerGenerated]
	private ObservableCollection<PreviewTextItem> fvgHrFcoIia = new ObservableCollection<PreviewTextItem>();

	[CompilerGenerated]
	private ObservableCollection<PreviewShapeItem> KqLHrYuERqi = new ObservableCollection<PreviewShapeItem>();

	private double TA0Hrd1rFlx;

	private double MA9HrpxeGOr;

	private bool t1RHrtN09ya;

	private double LDNHrzu1oC6;

	private double mFTHXVjCN6x;

	private bool fyLHXnoBXZS;

	private double pWlHXsbhrmb;

	private double QksHXHiG3IJ;

	private bool L7lHXUEXEAP;

	private Dictionary<int, bool[]> DKSHXLHiNTr = new Dictionary<int, bool[]>();

	[CompilerGenerated]
	private ObservableCollection<CircularColumnGroupModel> GVAHXCrQpWs = new ObservableCollection<CircularColumnGroupModel>();

	private bool AXRHXiQMVYc;

	[CompilerGenerated]
	private ObservableCollection<string> BDXHXeul8pD = new ObservableCollection<string>();

	private CircularColumnMainRebarItem MPDHXlvIB6w;

	private CircularColumnStirrupItem MP8HXMA6dUB;

	private CircularColumnLinkStirrupItem QNFHX9yTva9;

	private string k9QHXxrRrRh = "Comments";

	private string lohHXmR2WqE = "Partition";

	private string jBjHXjYYgnq = "Comments";

	private bool aiaHXNyBx2v = true;

	private int pI9HXcrfFM3;

	private List<Point> fmHHXTQiJAu = new List<Point>();

	private List<int> SifHX36iaZq = new List<int>();

	[CompilerGenerated]
	private ICommand KtFHXZDS6Yr;

	[CompilerGenerated]
	private ICommand zGEHXPoRIEs;

	[CompilerGenerated]
	private ICommand EyjHXRarjV8;

	private double a4jHXJGrLKO = 1000.0;

	private double cQ6HXDlwvw1 = 2000.0;

	private List<Rebar> QA6HXbnDrb9 = new List<Rebar>();

	private bool VPgHXvQt0RE;

	private bool LrNHXBatn3T;

	private bool NX8HXGVtgMI;

	private CircularColumnGroupModel FxDHXhVec2F;

	private readonly Dictionary<string, List<CircularColumnBbsItem>> nerHXw4Z435 = new Dictionary<string, List<CircularColumnBbsItem>>(StringComparer.Ordinal);

	[CompilerGenerated]
	private ICollectionView PwKHXQoW4vD;

	[CompilerGenerated]
	private readonly ObservableCollection<string> vWRHX64c7os = new ObservableCollection<string> { "Auto Fit", "TL 1:15", "TL 1:20", "TL 1:25", "TL 1:30", "TL 1:35", "TL 1:40", "TL 1:50", "TL 1:75", "TL 1:100" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> HTaHXrkdL6Z = new ObservableCollection<string> { "TL 1:10", "TL 1:15", "TL 1:20", "TL 1:25", "TL 1:30" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> jTYHXXuU2qT = new ObservableCollection<string> { "B20", "B25", "B30", "B35", "B40", "B45" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> EH7HX0omptY = new ObservableCollection<string> { "CB300-V", "CB400-V", "CB500-V" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> YGUHX2tm3M0 = new ObservableCollection<string> { "CB240-T", "CB300-T", "CB300-V", "CB400-V" };

	[CompilerGenerated]
	private readonly ObservableCollection<int> UaZHXfnSQXL = new ObservableCollection<int> { 5, 10, 20, 50 };

	[CompilerGenerated]
	private readonly ObservableCollection<TitleBlockOption> WeeHXIFXSqW = new ObservableCollection<TitleBlockOption>();

	[CompilerGenerated]
	private readonly ObservableCollection<MongBangViewTemplateOption> A2VHXyLXSA9 = new ObservableCollection<MongBangViewTemplateOption>();

	private string rjrHXSyh2Op = "";

	private bool QZEHXWEZTx1;

	private bool yiUHX8jtZ75;

	private bool B7pHX5dHn9V;

	private bool VtDHXukaYjJ;

	private TitleBlockOption BvOHX1vBNup;

	private MongBangViewTemplateOption G7gHX7i9H1M;

	private string KCrHXOJC2w1 = "Auto Fit";

	private string msmHXqpgfpv = "TL 1:20";

	private string DKFHXg4Jcnq = "KC-CT-";

	private string VBFHXaADKOF = "BT: 0.00 m³ | VK: 0.00 m² | Thép: 0.0 kg (0.0 kg/m³)";

	private string d6SHXKc8Qkp = "Kéo chuột trái: Pan | Cuộn: Zoom | Double-Click: Fit | Ctrl+Kéo: Dời khối | Pick Đai MCN để nối đai C / Đai kín";

	private string VuKHXEmfqV9 = "Sẵn sàng. Chỉnh thông số bên dưới hoặc xuất Drafting View / Sheet / AutoCAD.";

	[CompilerGenerated]
	private CircularColumnDrawingPage fg3HX4Wtagv;

	[CompilerGenerated]
	private Action<CircularColumnDrawingPage, bool> D6xHXoNRoKf;

	[CompilerGenerated]
	private Action iJnHXklUwUg;

	[CompilerGenerated]
	private Action iaCHXArlkTs;

	[CompilerGenerated]
	private ICommand c0uHXFPlcqu;

	[CompilerGenerated]
	private ICommand S6fHXYYibN3;

	[CompilerGenerated]
	private ICommand GyGHXd0naO0;

	[CompilerGenerated]
	private ICommand yB4HXphlAe8;

	[CompilerGenerated]
	private ICommand aTBHXtdoLQV;

	[CompilerGenerated]
	private ICommand QJyHXzdy7GA;

	[CompilerGenerated]
	private ICommand py9H0VrmGSF;

	[CompilerGenerated]
	private ICommand vs1H0nmLxxr;

	[CompilerGenerated]
	private ICommand DyfH0sy4FBU;

	[CompilerGenerated]
	private ICommand rxBH0HLFYxZ;

	[CompilerGenerated]
	private ICommand gK3H0UqMCO1;

	[CompilerGenerated]
	private ICommand u8xH0LjyNCL;

	[CompilerGenerated]
	private ICommand OBjH0COPVZK;

	[CompilerGenerated]
	private ICommand Ct8H0i86t0u;

	[CompilerGenerated]
	private ICommand yS1H0e4EK6Q;

	[CompilerGenerated]
	private ICommand hRwH0lnWmhg;

	[CompilerGenerated]
	private ICommand QCJH0MgriGY;

	[CompilerGenerated]
	private ICommand CbDH0902kqW;

	[CompilerGenerated]
	private ICommand dpYH0xvPSyc;

	private int CKkH0meY2GF;

	[CompilerGenerated]
	private ScheduleExportRequest aNXH0jnTOSY;

	[CompilerGenerated]
	private Window BsrH0NDSvWG;

	private RebarScheduleViewModel dwuH0cN6LVF;

	private static object zCY3clwjplOnmQp4QHP4;

	public List<RebarBarType> AllRebarTypes
	{
		[CompilerGenerated]
		get
		{
			return tb8Hrhy2dNe;
		}
		[CompilerGenerated]
		set
		{
			tb8Hrhy2dNe = value;
		}
	}

	public List<RebarHookType> AllHookTypes
	{
		[CompilerGenerated]
		get
		{
			return UPOHrwq2eiK;
		}
		[CompilerGenerated]
		set
		{
			UPOHrwq2eiK = value;
		}
	}

	public List<RebarShape> AllRebarShapes
	{
		[CompilerGenerated]
		get
		{
			return dLNHrQvguvE;
		}
		[CompilerGenerated]
		set
		{
			dLNHrQvguvE = value;
		}
	}

	public ObservableCollection<string> DiameterOptions
	{
		[CompilerGenerated]
		get
		{
			return TiRHr6Q5JQe;
		}
		[CompilerGenerated]
		set
		{
			TiRHr6Q5JQe = value;
		}
	}

	public ObservableCollection<string> HookOptions
	{
		[CompilerGenerated]
		get
		{
			return rH9HrrptN0L;
		}
		[CompilerGenerated]
		set
		{
			rH9HrrptN0L = value;
		}
	}

	public ObservableCollection<string> StirrupShapeOptions
	{
		[CompilerGenerated]
		get
		{
			return MxYHrXp5sD2;
		}
		[CompilerGenerated]
		set
		{
			MxYHrXp5sD2 = value;
		}
	}

	public ObservableCollection<string> CircularStirrupShapeOptions
	{
		[CompilerGenerated]
		get
		{
			return jEyHr0K2RnD;
		}
		[CompilerGenerated]
		set
		{
			jEyHr0K2RnD = value;
		}
	}

	public ObservableCollection<string> SpiralStirrupShapeOptions
	{
		[CompilerGenerated]
		get
		{
			return XdFHr2aTcBh;
		}
		[CompilerGenerated]
		set
		{
			XdFHr2aTcBh = value;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return zIKHrfcmsAv;
		}
		[CompilerGenerated]
		set
		{
			zIKHrfcmsAv = value;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return gOpHrIqNELE;
		}
		[CompilerGenerated]
		set
		{
			gOpHrIqNELE = value;
		}
	}

	public ICommand RefreshCommand
	{
		[CompilerGenerated]
		get
		{
			return AV8HryW8D5w;
		}
		[CompilerGenerated]
		set
		{
			AV8HryW8D5w = value;
		}
	}

	public ICommand SelectModeCommand
	{
		[CompilerGenerated]
		get
		{
			return vEfHrSIIkt9;
		}
		[CompilerGenerated]
		set
		{
			vEfHrSIIkt9 = value;
		}
	}

	public ICommand CopyMainRebarToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return htxHrW0j2r5;
		}
		[CompilerGenerated]
		set
		{
			htxHrW0j2r5 = value;
		}
	}

	public ICommand CopyStirrupToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return sxlHr8GQPyJ;
		}
		[CompilerGenerated]
		set
		{
			sxlHr8GQPyJ = value;
		}
	}

	public ICommand SelectBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return STWHr5ZhQJp;
		}
		[CompilerGenerated]
		set
		{
			STWHr5ZhQJp = value;
		}
	}

	public ICommand BrowseConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return TSYHru4NZgM;
		}
		[CompilerGenerated]
		set
		{
			TSYHru4NZgM = value;
		}
	}

	public ICommand SaveSelectedConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return pJWHr1OxDff;
		}
		[CompilerGenerated]
		set
		{
			pJWHr1OxDff = value;
		}
	}

	public ICommand SaveAllConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return HOYHr73Xk5n;
		}
		[CompilerGenerated]
		set
		{
			HOYHr73Xk5n = value;
		}
	}

	public ICommand DeleteSelectedConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return D4fHrOP8U14;
		}
		[CompilerGenerated]
		set
		{
			D4fHrOP8U14 = value;
		}
	}

	public ICommand DeleteAllConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return mKUHrqjAFlS;
		}
		[CompilerGenerated]
		set
		{
			mKUHrqjAFlS = value;
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return ovjHrgllpCb;
		}
		set
		{
			if (!(ovjHrgllpCb == value))
			{
				ovjHrgllpCb = value ?? "";
				BkjHQMNC223("ConfigFolderPath");
				IXJHQjV3HMG();
			}
		}
	}

	public bool IsAutoLoadConfig
	{
		get
		{
			return BPVHrakm5LA;
		}
		set
		{
			if (BPVHrakm5LA != value)
			{
				BPVHrakm5LA = value;
				BkjHQMNC223("IsAutoLoadConfig");
				IXJHQjV3HMG();
			}
		}
	}

	public string ConfigStatusMessage
	{
		get
		{
			return LAHHrKVwf1W;
		}
		set
		{
			LAHHrKVwf1W = value;
			BkjHQMNC223("ConfigStatusMessage");
		}
	}

	public string CurrentMode
	{
		get
		{
			return XmAHrEhIJOf;
		}
		set
		{
			XmAHrEhIJOf = value;
			BkjHQMNC223("CurrentMode");
			BkjHQMNC223("IsGeneralTabSelected");
			BkjHQMNC223("IsMainTabSelected");
			BkjHQMNC223("IsStirrupTabSelected");
			BkjHQMNC223("IsAssignInfoTabSelected");
			BkjHQMNC223("IsStructuralTabSelected");
		}
	}

	public bool IsGeneralTabSelected => XmAHrEhIJOf == "General";

	public bool IsMainTabSelected => XmAHrEhIJOf == "Main";

	public bool IsStirrupTabSelected => XmAHrEhIJOf == "Stirrup";

	public bool IsAssignInfoTabSelected => XmAHrEhIJOf == "AssignInfo";

	public bool IsStructuralTabSelected => XmAHrEhIJOf == "Structural";

	public CircularColumnGroupModel Model
	{
		get
		{
			return sRLHrvnL1GT;
		}
		private set
		{
			sRLHrvnL1GT = value;
			BkjHQMNC223("Model");
		}
	}

	public ObservableCollection<PreviewLineItem> CanvasLines
	{
		[CompilerGenerated]
		get
		{
			return AnEHr4e141A;
		}
		[CompilerGenerated]
		set
		{
			AnEHr4e141A = value;
		}
	}

	public ObservableCollection<PreviewTextItem> CanvasTexts
	{
		[CompilerGenerated]
		get
		{
			return SmZHrop1uDh;
		}
		[CompilerGenerated]
		set
		{
			SmZHrop1uDh = value;
		}
	}

	public ObservableCollection<PreviewShapeItem> CanvasShapes
	{
		[CompilerGenerated]
		get
		{
			return gqmHrkwxS6F;
		}
		[CompilerGenerated]
		set
		{
			gqmHrkwxS6F = value;
		}
	}

	public ObservableCollection<PreviewLineItem> SectionLines
	{
		[CompilerGenerated]
		get
		{
			return F0jHrAFDjea;
		}
		[CompilerGenerated]
		set
		{
			F0jHrAFDjea = value;
		}
	}

	public ObservableCollection<PreviewTextItem> SectionTexts
	{
		[CompilerGenerated]
		get
		{
			return fvgHrFcoIia;
		}
		[CompilerGenerated]
		set
		{
			fvgHrFcoIia = value;
		}
	}

	public ObservableCollection<PreviewShapeItem> SectionShapes
	{
		[CompilerGenerated]
		get
		{
			return KqLHrYuERqi;
		}
		[CompilerGenerated]
		set
		{
			KqLHrYuERqi = value;
		}
	}

	public double TopAnchorTextBoxX
	{
		get
		{
			return TA0Hrd1rFlx;
		}
		set
		{
			TA0Hrd1rFlx = value;
			BkjHQMNC223("TopAnchorTextBoxX");
		}
	}

	public double TopAnchorTextBoxY
	{
		get
		{
			return MA9HrpxeGOr;
		}
		set
		{
			MA9HrpxeGOr = value;
			BkjHQMNC223("TopAnchorTextBoxY");
		}
	}

	public bool IsTopAnchorTextBoxVisible
	{
		get
		{
			return t1RHrtN09ya;
		}
		set
		{
			t1RHrtN09ya = value;
			BkjHQMNC223("IsTopAnchorTextBoxVisible");
		}
	}

	public double DowelBendTextBoxX
	{
		get
		{
			return LDNHrzu1oC6;
		}
		set
		{
			LDNHrzu1oC6 = value;
			BkjHQMNC223("DowelBendTextBoxX");
		}
	}

	public double DowelBendTextBoxY
	{
		get
		{
			return mFTHXVjCN6x;
		}
		set
		{
			mFTHXVjCN6x = value;
			BkjHQMNC223("DowelBendTextBoxY");
		}
	}

	public bool IsDowelBendTextBoxVisible
	{
		get
		{
			return fyLHXnoBXZS;
		}
		set
		{
			fyLHXnoBXZS = value;
			BkjHQMNC223("IsDowelBendTextBoxVisible");
		}
	}

	public double FoundationHeightTextBoxX
	{
		get
		{
			return pWlHXsbhrmb;
		}
		set
		{
			pWlHXsbhrmb = value;
			BkjHQMNC223("FoundationHeightTextBoxX");
		}
	}

	public double FoundationHeightTextBoxY
	{
		get
		{
			return QksHXHiG3IJ;
		}
		set
		{
			QksHXHiG3IJ = value;
			BkjHQMNC223("FoundationHeightTextBoxY");
		}
	}

	public bool IsFoundationHeightTextBoxVisible
	{
		get
		{
			return L7lHXUEXEAP;
		}
		set
		{
			L7lHXUEXEAP = value;
			BkjHQMNC223("IsFoundationHeightTextBoxVisible");
		}
	}

	public ObservableCollection<CircularColumnGroupModel> ColumnModels
	{
		[CompilerGenerated]
		get
		{
			return GVAHXCrQpWs;
		}
		[CompilerGenerated]
		set
		{
			GVAHXCrQpWs = value;
		}
	}

	public CircularColumnGroupModel SelectedColumnModel
	{
		get
		{
			return sRLHrvnL1GT;
		}
		set
		{
			if (sRLHrvnL1GT != value)
			{
				if (sRLHrvnL1GT != null)
				{
					sRLHrvnL1GT.PropertyChanged -= KmsHQBplbvS;
				}
				sRLHrvnL1GT = value;
				if (sRLHrvnL1GT != null)
				{
					sRLHrvnL1GT.PropertyChanged += KmsHQBplbvS;
				}
				BkjHQMNC223("SelectedColumnModel");
				BkjHQMNC223("Model");
				if (sRLHrvnL1GT != null)
				{
					pI9HXcrfFM3 = 0;
					vsNH6NyRalU();
					pyJH6T1Stkf(bool_13: true);
				}
			}
		}
	}

	public ObservableCollection<string> AvailableRebarParameters
	{
		[CompilerGenerated]
		get
		{
			return BDXHXeul8pD;
		}
		[CompilerGenerated]
		set
		{
			BDXHXeul8pD = value;
		}
	}

	public CircularColumnMainRebarItem SelectedMainRebar
	{
		get
		{
			return MPDHXlvIB6w;
		}
		set
		{
			MPDHXlvIB6w = value;
			BkjHQMNC223("SelectedMainRebar");
			if (MPDHXlvIB6w != null)
			{
				pI9HXcrfFM3 = MPDHXlvIB6w.StoryIndex;
				DrawSection(pI9HXcrfFM3);
			}
		}
	}

	public CircularColumnStirrupItem SelectedStirrup
	{
		get
		{
			return MP8HXMA6dUB;
		}
		set
		{
			MP8HXMA6dUB = value;
			BkjHQMNC223("SelectedStirrup");
			if (MP8HXMA6dUB != null)
			{
				pI9HXcrfFM3 = MP8HXMA6dUB.StoryIndex;
				DrawSection(pI9HXcrfFM3);
			}
		}
	}

	public CircularColumnLinkStirrupItem SelectedStructuralStirrup
	{
		get
		{
			return QNFHX9yTva9;
		}
		set
		{
			QNFHX9yTva9 = value;
			BkjHQMNC223("SelectedStructuralStirrup");
			if (QNFHX9yTva9 != null)
			{
				pI9HXcrfFM3 = QNFHX9yTva9.StoryIndex;
				SifHX36iaZq.Clear();
				DrawSection(pI9HXcrfFM3);
			}
		}
	}

	public string SharedLevelParameter
	{
		get
		{
			return k9QHXxrRrRh;
		}
		set
		{
			k9QHXxrRrRh = value;
			BkjHQMNC223("SharedLevelParameter");
			foreach (CircularColumnGroupModel columnModel in ColumnModels)
			{
				columnModel.SelectedLevelParameter = value;
			}
			if (Model != null)
			{
				Model.SelectedLevelParameter = value;
			}
		}
	}

	public string SharedLayerParameter
	{
		get
		{
			return lohHXmR2WqE;
		}
		set
		{
			lohHXmR2WqE = value;
			BkjHQMNC223("SharedLayerParameter");
			foreach (CircularColumnGroupModel columnModel in ColumnModels)
			{
				columnModel.SelectedLayerParameter = value;
			}
			if (Model != null)
			{
				Model.SelectedLayerParameter = value;
			}
		}
	}

	public string SharedQuantityParameter
	{
		get
		{
			return jBjHXjYYgnq;
		}
		set
		{
			jBjHXjYYgnq = value;
			BkjHQMNC223("SharedQuantityParameter");
			foreach (CircularColumnGroupModel columnModel in ColumnModels)
			{
				columnModel.SelectedQuantityParameter = value;
			}
			if (Model != null)
			{
				Model.SelectedQuantityParameter = value;
			}
		}
	}

	public bool SharedAutoPartition
	{
		get
		{
			return aiaHXNyBx2v;
		}
		set
		{
			aiaHXNyBx2v = value;
			BkjHQMNC223("SharedAutoPartition");
			foreach (CircularColumnGroupModel columnModel in ColumnModels)
			{
				columnModel.EnableAutoPartition = value;
			}
			if (Model != null)
			{
				Model.EnableAutoPartition = value;
			}
		}
	}

	public ICommand ClearStructuralPairsCommand
	{
		[CompilerGenerated]
		get
		{
			return KtFHXZDS6Yr;
		}
		[CompilerGenerated]
		set
		{
			KtFHXZDS6Yr = value;
		}
	}

	public ICommand CopyStructuralStirrupToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return zGEHXPoRIEs;
		}
		[CompilerGenerated]
		set
		{
			zGEHXPoRIEs = value;
		}
	}

	public ICommand RemoveColumnCommand
	{
		[CompilerGenerated]
		get
		{
			return EyjHXRarjV8;
		}
		[CompilerGenerated]
		set
		{
			EyjHXRarjV8 = value;
		}
	}

	public double CanvasWidth
	{
		get
		{
			return a4jHXJGrLKO;
		}
		set
		{
			a4jHXJGrLKO = value;
			BkjHQMNC223("CanvasWidth");
		}
	}

	public double CanvasHeight
	{
		get
		{
			return cQ6HXDlwvw1;
		}
		set
		{
			cQ6HXDlwvw1 = value;
			BkjHQMNC223("CanvasHeight");
		}
	}

	public ICollectionView FilteredColumnModels
	{
		[CompilerGenerated]
		get
		{
			return PwKHXQoW4vD;
		}
		[CompilerGenerated]
		private set
		{
			PwKHXQoW4vD = value;
		}
	}

	public ObservableCollection<string> ScaleOptions
	{
		[CompilerGenerated]
		get
		{
			return vWRHX64c7os;
		}
	}

	public ObservableCollection<string> McnScaleOptions
	{
		[CompilerGenerated]
		get
		{
			return HTaHXrkdL6Z;
		}
	}

	public ObservableCollection<string> ConcreteGrades
	{
		[CompilerGenerated]
		get
		{
			return jTYHXXuU2qT;
		}
	}

	public ObservableCollection<string> MainSteelGrades
	{
		[CompilerGenerated]
		get
		{
			return EH7HX0omptY;
		}
	}

	public ObservableCollection<string> StirrupSteelGrades
	{
		[CompilerGenerated]
		get
		{
			return YGUHX2tm3M0;
		}
	}

	public ObservableCollection<int> RoundingOptions
	{
		[CompilerGenerated]
		get
		{
			return UaZHXfnSQXL;
		}
	}

	public ObservableCollection<TitleBlockOption> AvailableTitleBlocks
	{
		[CompilerGenerated]
		get
		{
			return WeeHXIFXSqW;
		}
	}

	public ObservableCollection<MongBangViewTemplateOption> AvailableDraftingViewTemplates
	{
		[CompilerGenerated]
		get
		{
			return A2VHXyLXSA9;
		}
	}

	public string SearchColumnText
	{
		get
		{
			return rjrHXSyh2Op;
		}
		set
		{
			string text = value ?? "";
			if (rjrHXSyh2Op != text)
			{
				rjrHXSyh2Op = text;
				BkjHQMNC223("SearchColumnText");
				ICollectionView filteredColumnModels = FilteredColumnModels;
				if (filteredColumnModels != null)
				{
					filteredColumnModels.Refresh();
				}
			}
		}
	}

	public string ColumnGroupCountText => $"{ColumnModels.Count} nhóm ({numHrB0UgoX.Count} cột)";

	public string WindowTitle
	{
		get
		{
			CircularColumnGroupModel model = Model;
			object obj;
			if (model == null)
			{
				obj = null;
			}
			else
			{
				obj = model.HostMark;
				if (obj != null)
				{
					goto IL_0022;
				}
			}
			obj = "C1";
			goto IL_0022;
			IL_0022:
			return "HT Structural - Bố trí thép & Bản vẽ Cột Tròn - [" + (string?)obj + "]";
		}
	}

	public bool DrawRepresentativeOnly
	{
		get
		{
			return QZEHXWEZTx1;
		}
		set
		{
			if (QZEHXWEZTx1 != value)
			{
				QZEHXWEZTx1 = value;
				BkjHQMNC223("DrawRepresentativeOnly");
				IW3H63YbKqE(bool_13: false);
			}
		}
	}

	public bool ApplyToAllGroups
	{
		get
		{
			return yiUHX8jtZ75;
		}
		set
		{
			if (yiUHX8jtZ75 != value)
			{
				yiUHX8jtZ75 = value;
				BkjHQMNC223("ApplyToAllGroups");
			}
		}
	}

	public bool IsPickStirrupMode
	{
		get
		{
			return B7pHX5dHn9V;
		}
		set
		{
			if (B7pHX5dHn9V != value)
			{
				B7pHX5dHn9V = value;
				BkjHQMNC223("IsPickStirrupMode");
				HoverHintText = (B7pHX5dHn9V ? ("Đang bật Pick " + ((!IsClosedTiePickMode) ? "Đai C" : "Đai kín") + ": Bấm lần lượt 2 chấm thép đỏ trên cùng 1 MCN (Right-Click / ESC để hủy điểm đầu)") : "Kéo chuột trái: Pan | Cuộn: Zoom | Double-Click: Fit | Ctrl+Kéo: Dời khối | Kéo tag để dời nhãn");
			}
		}
	}

	public bool IsClosedTiePickMode
	{
		get
		{
			return VtDHXukaYjJ;
		}
		set
		{
			if (VtDHXukaYjJ != value)
			{
				VtDHXukaYjJ = value;
				BkjHQMNC223("IsClosedTiePickMode");
				BkjHQMNC223("IsOpenCTiePickMode");
				if (IsPickStirrupMode)
				{
					HoverHintText = "Đang bật Pick " + ((!value) ? "Đai C" : "Đai kín") + ": Bấm lần lượt 2 chấm thép đỏ trên cùng 1 MCN";
				}
			}
		}
	}

	public bool IsOpenCTiePickMode
	{
		get
		{
			return !VtDHXukaYjJ;
		}
		set
		{
			if (value && VtDHXukaYjJ)
			{
				IsClosedTiePickMode = false;
			}
		}
	}

	public TitleBlockOption SelectedTitleBlock
	{
		get
		{
			return BvOHX1vBNup;
		}
		set
		{
			if (BvOHX1vBNup != value)
			{
				BvOHX1vBNup = value;
				BkjHQMNC223("SelectedTitleBlock");
				if (!LrNHXBatn3T)
				{
					IW3H63YbKqE(bool_13: true);
				}
			}
		}
	}

	public MongBangViewTemplateOption SelectedDraftingViewTemplate
	{
		get
		{
			return G7gHX7i9H1M;
		}
		set
		{
			if (G7gHX7i9H1M != value)
			{
				G7gHX7i9H1M = value;
				BkjHQMNC223("SelectedDraftingViewTemplate");
			}
		}
	}

	public string SelectedScale
	{
		get
		{
			return KCrHXOJC2w1;
		}
		set
		{
			if (!(KCrHXOJC2w1 != value) || string.IsNullOrEmpty(value))
			{
				return;
			}
			KCrHXOJC2w1 = value;
			BkjHQMNC223("SelectedScale");
			if (!NX8HXGVtgMI && Model != null)
			{
				Model.McdScale = lDNH68WrNmM(value);
				if (!LrNHXBatn3T)
				{
					IW3H63YbKqE(bool_13: true);
				}
			}
		}
	}

	public string SelectedMcnScale
	{
		get
		{
			return msmHXqpgfpv;
		}
		set
		{
			if (!(msmHXqpgfpv != value) || string.IsNullOrEmpty(value))
			{
				return;
			}
			msmHXqpgfpv = value;
			BkjHQMNC223("SelectedMcnScale");
			if (!NX8HXGVtgMI && Model != null)
			{
				double num = lDNH68WrNmM(value);
				Model.McnScale = ((num <= 1.0) ? 20.0 : num);
				if (!LrNHXBatn3T)
				{
					IW3H63YbKqE(bool_13: false);
				}
			}
		}
	}

	public string SheetNumberPrefix
	{
		get
		{
			return DKFHXg4Jcnq;
		}
		set
		{
			DKFHXg4Jcnq = value ?? "KC-CT-";
			BkjHQMNC223("SheetNumberPrefix");
		}
	}

	public string TakeoffSummaryText
	{
		get
		{
			return VBFHXaADKOF;
		}
		set
		{
			if (VBFHXaADKOF != value)
			{
				VBFHXaADKOF = value;
				BkjHQMNC223("TakeoffSummaryText");
			}
		}
	}

	public string HoverHintText
	{
		get
		{
			return d6SHXKc8Qkp;
		}
		set
		{
			if (d6SHXKc8Qkp != value)
			{
				d6SHXKc8Qkp = value;
				BkjHQMNC223("HoverHintText");
			}
		}
	}

	public string StatusText
	{
		get
		{
			return VuKHXEmfqV9;
		}
		set
		{
			if (VuKHXEmfqV9 != value)
			{
				VuKHXEmfqV9 = value;
				BkjHQMNC223("StatusText");
			}
		}
	}

	public bool HasScanned3DOverride
	{
		get
		{
			string text = a2yH6WZlZOH();
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			return nerHXw4Z435.ContainsKey(text);
		}
	}

	public CircularColumnDrawingPage CurrentShopPage
	{
		[CompilerGenerated]
		get
		{
			return fg3HX4Wtagv;
		}
		[CompilerGenerated]
		private set
		{
			fg3HX4Wtagv = value;
		}
	}

	public ICommand PickColumnsCommand
	{
		[CompilerGenerated]
		get
		{
			return c0uHXFPlcqu;
		}
		[CompilerGenerated]
		private set
		{
			c0uHXFPlcqu = value;
		}
	}

	public ICommand ScanViewColumnsCommand
	{
		[CompilerGenerated]
		get
		{
			return S6fHXYYibN3;
		}
		[CompilerGenerated]
		private set
		{
			S6fHXYYibN3 = value;
		}
	}

	public ICommand ZoomFitShopCommand
	{
		[CompilerGenerated]
		get
		{
			return GyGHXd0naO0;
		}
		[CompilerGenerated]
		private set
		{
			GyGHXd0naO0 = value;
		}
	}

	public ICommand Reset2DLayoutCommand
	{
		[CompilerGenerated]
		get
		{
			return yB4HXphlAe8;
		}
		[CompilerGenerated]
		private set
		{
			yB4HXphlAe8 = value;
		}
	}

	public ICommand CopyTemplateCommand
	{
		[CompilerGenerated]
		get
		{
			return aTBHXtdoLQV;
		}
		[CompilerGenerated]
		private set
		{
			aTBHXtdoLQV = value;
		}
	}

	public ICommand PasteTemplateCommand
	{
		[CompilerGenerated]
		get
		{
			return QJyHXzdy7GA;
		}
		[CompilerGenerated]
		private set
		{
			QJyHXzdy7GA = value;
		}
	}

	public ICommand SelectInRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return py9H0VrmGSF;
		}
		[CompilerGenerated]
		private set
		{
			py9H0VrmGSF = value;
		}
	}

	public ICommand TogglePickStirrupModeCommand
	{
		[CompilerGenerated]
		get
		{
			return vs1H0nmLxxr;
		}
		[CompilerGenerated]
		private set
		{
			vs1H0nmLxxr = value;
		}
	}

	public ICommand SelectOpenCTieModeCommand
	{
		[CompilerGenerated]
		get
		{
			return DyfH0sy4FBU;
		}
		[CompilerGenerated]
		private set
		{
			DyfH0sy4FBU = value;
		}
	}

	public ICommand SelectClosedTieModeCommand
	{
		[CompilerGenerated]
		get
		{
			return rxBH0HLFYxZ;
		}
		[CompilerGenerated]
		private set
		{
			rxBH0HLFYxZ = value;
		}
	}

	public ICommand ClearAllPickedStirrupsCommand
	{
		[CompilerGenerated]
		get
		{
			return gK3H0UqMCO1;
		}
		[CompilerGenerated]
		private set
		{
			gK3H0UqMCO1 = value;
		}
	}

	public ICommand Scan3DRebarScheduleCommand
	{
		[CompilerGenerated]
		get
		{
			return u8xH0LjyNCL;
		}
		[CompilerGenerated]
		private set
		{
			u8xH0LjyNCL = value;
		}
	}

	public ICommand Clear3DScanOverrideCommand
	{
		[CompilerGenerated]
		get
		{
			return OBjH0COPVZK;
		}
		[CompilerGenerated]
		private set
		{
			OBjH0COPVZK = value;
		}
	}

	public ICommand OpenScheduleManagerCommand
	{
		[CompilerGenerated]
		get
		{
			return Ct8H0i86t0u;
		}
		[CompilerGenerated]
		private set
		{
			Ct8H0i86t0u = value;
		}
	}

	public ICommand ExportExcelScheduleCommand
	{
		[CompilerGenerated]
		get
		{
			return yS1H0e4EK6Q;
		}
		[CompilerGenerated]
		private set
		{
			yS1H0e4EK6Q = value;
		}
	}

	public ICommand ExportCsvBbsCommand
	{
		[CompilerGenerated]
		get
		{
			return hRwH0lnWmhg;
		}
		[CompilerGenerated]
		private set
		{
			hRwH0lnWmhg = value;
		}
	}

	public ICommand ExportDraftingViewCommand
	{
		[CompilerGenerated]
		get
		{
			return QCJH0MgriGY;
		}
		[CompilerGenerated]
		private set
		{
			QCJH0MgriGY = value;
		}
	}

	public ICommand ExportSheetCommand
	{
		[CompilerGenerated]
		get
		{
			return CbDH0902kqW;
		}
		[CompilerGenerated]
		private set
		{
			CbDH0902kqW = value;
		}
	}

	public ICommand ExportAutoCadCommand
	{
		[CompilerGenerated]
		get
		{
			return dpYH0xvPSyc;
		}
		[CompilerGenerated]
		private set
		{
			dpYH0xvPSyc = value;
		}
	}

	public int SelectedMainTabIndex
	{
		get
		{
			return CKkH0meY2GF;
		}
		set
		{
			if (CKkH0meY2GF != value)
			{
				CKkH0meY2GF = value;
				BkjHQMNC223("SelectedMainTabIndex");
				if (CKkH0meY2GF == 4)
				{
					vWOH608h8l3(bool_13: false);
				}
			}
		}
	}

	public ScheduleExportRequest PendingScheduleExportRequest
	{
		[CompilerGenerated]
		get
		{
			return aNXH0jnTOSY;
		}
		[CompilerGenerated]
		private set
		{
			aNXH0jnTOSY = value;
		}
	}

	public Window PendingScheduleOwnerWindow
	{
		[CompilerGenerated]
		get
		{
			return BsrH0NDSvWG;
		}
		[CompilerGenerated]
		private set
		{
			BsrH0NDSvWG = value;
		}
	}

	public RebarScheduleViewModel ScheduleManagerVM
	{
		get
		{
			if (dwuH0cN6LVF == null)
			{
				dwuH0cN6LVF = new RebarScheduleViewModel("BẢNG THỐNG KÊ CỐT THÉP CỘT TRÒN", "TỔNG KHỐI LƯỢNG CỐT THÉP CỘT TRÒN", "ThongKeThepCotTron_2D.xlsx");
				dwuH0cN6LVF.RefreshFromDrawingRequested = () =>
				{
					vWOH608h8l3(bool_13: true);
				};
				dwuH0cN6LVF.OverridesChanged = (IReadOnlyList<RebarScheduleRowItem> ireadOnlyList_0) =>
				{
					ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(ConfigFolderPath, YuNHrRfybhe, "COLUMN_CIRCULAR");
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
					ShopDomainSyncService.txQsNhpcOuh(ConfigFolderPath, YuNHrRfybhe, shopDomainSyncState);
				};
				dwuH0cN6LVF.ResetOverridesRequested = () =>
				{
					ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(ConfigFolderPath, YuNHrRfybhe, "COLUMN_CIRCULAR");
					shopDomainSyncState.ScheduleOverrides?.Clear();
					ShopDomainSyncService.txQsNhpcOuh(ConfigFolderPath, YuNHrRfybhe, shopDomainSyncState);
					vWOH608h8l3(bool_13: false);
				};
				dwuH0cN6LVF.ExportRevitScheduleRequested = (Window window_1, ScheduleExportRequest scheduleExportRequest_1) =>
				{
					lNqH62yYrE3(window_1, scheduleExportRequest_1);
				};
				dwuH0cN6LVF.UpdateRevitScheduleSheetsRequested = (Window window_1) =>
				{
					ScheduleManagerVM.ExportRevitScheduleDraftingCommand?.Execute(window_1);
				};
			}
			return dwuH0cN6LVF;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public event Action<CircularColumnDrawingPage, bool> ShopPageUpdated
	{
		[CompilerGenerated]
		add
		{
			Action<CircularColumnDrawingPage, bool> action = D6xHXoNRoKf;
			Action<CircularColumnDrawingPage, bool> action2;
			do
			{
				action2 = action;
				Action<CircularColumnDrawingPage, bool> value2 = (Action<CircularColumnDrawingPage, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref D6xHXoNRoKf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<CircularColumnDrawingPage, bool> action = D6xHXoNRoKf;
			Action<CircularColumnDrawingPage, bool> action2;
			do
			{
				action2 = action;
				Action<CircularColumnDrawingPage, bool> value2 = (Action<CircularColumnDrawingPage, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref D6xHXoNRoKf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action FitShopViewRequested
	{
		[CompilerGenerated]
		add
		{
			Action action = iJnHXklUwUg;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref iJnHXklUwUg, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = iJnHXklUwUg;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref iJnHXklUwUg, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action ShopRebuildDebouncedRequested
	{
		[CompilerGenerated]
		add
		{
			Action action = iaCHXArlkTs;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref iaCHXArlkTs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = iaCHXArlkTs;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref iaCHXArlkTs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected void BkjHQMNC223([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public CircularColumnDetailingViewModel(Document document_1, List<Element> list_7)
		: this(document_1, list_7, null, null, null)
	{
	}

	public CircularColumnDetailingViewModel(Document document_1, List<Element> list_7, UIDocument uidocument_1, CircularColumnExternalHandler circularColumnExternalHandler_1, ExternalEvent externalEvent_1)
	{
		YuNHrRfybhe = document_1;
		R8CHrJ5AvUP = uidocument_1;
		NhQHrDCqSVV = circularColumnExternalHandler_1;
		AQDHrbprCCW = externalEvent_1;
		sRLHrvnL1GT = new CircularColumnGroupModel();
		FilteredColumnModels = CollectionViewSource.GetDefaultView(ColumnModels);
		FilteredColumnModels.Filter = iSwH6x9fkBY;
		pRNHQhRUsmx();
		St7H692IDn2();
		osVH6mmnuXe();
		torHQQb5LoF(list_7 ?? new List<Element>());
		UEaHQmF45yc();
		ApplyCommand = new BeamRelayCommand((object object_1) =>
		{
			IXJHQjV3HMG();
			ExecuteApply(object_1 as Window);
		});
		CloseCommand = new BeamRelayCommand((object object_1) =>
		{
			IXJHQjV3HMG();
			(object_1 as Window)?.Close();
		});
		RefreshCommand = new BeamRelayCommand((object object_1) =>
		{
			IW3H63YbKqE(bool_13: true);
		});
		SelectModeCommand = new BeamRelayCommand((object object_1) =>
		{
			if (object_1 is string currentMode)
			{
				CurrentMode = currentMode;
			}
		});
		CopyMainRebarToAllCommand = new BeamRelayCommand(z6rHQ8vqpxm);
		CopyStirrupToAllCommand = new BeamRelayCommand(VnOHQu4huE3);
		SelectBeamCommand = new BeamRelayCommand(DR7HQ5ELeaG);
		ClearStructuralPairsCommand = new BeamRelayCommand((object object_1) =>
		{
			dy5H6eJIQnr();
		});
		CopyStructuralStirrupToAllCommand = new BeamRelayCommand((object object_1) =>
		{
			TbsH6lVMIYt();
		});
		RemoveColumnCommand = new BeamRelayCommand(zAfHQ9FMXRf);
		BrowseConfigFolderCommand = new BeamRelayCommand(P5IHQx4YmYg);
		SaveSelectedConfigCommand = new BeamRelayCommand((object object_1) =>
		{
			uQNHQ35N6sc();
		});
		SaveAllConfigCommand = new BeamRelayCommand((object object_1) =>
		{
			WC4HQZigKbm();
		});
		DeleteSelectedConfigCommand = new BeamRelayCommand((object object_1) =>
		{
			UH7HQJivDSj();
		});
		DeleteAllConfigCommand = new BeamRelayCommand((object object_1) =>
		{
			WDDHQDmxNkp();
		});
		if (IsAutoLoadConfig)
		{
			f2GHQPu2Wfh();
		}
		BEnH6cSQljd();
		IW3H63YbKqE(bool_13: true);
	}

	private void zAfHQ9FMXRf(object object_1)
	{
		CircularColumnGroupModel circularColumnGroupModel = (object_1 as CircularColumnGroupModel) ?? SelectedColumnModel;
		if (circularColumnGroupModel != null && ColumnModels.Contains(circularColumnGroupModel))
		{
			ColumnModels.Remove(circularColumnGroupModel);
			if (!string.IsNullOrEmpty(circularColumnGroupModel.MasterGroupKey))
			{
				hrtHrGFsmYR.Remove(circularColumnGroupModel.MasterGroupKey);
			}
			if (SelectedColumnModel == circularColumnGroupModel || SelectedColumnModel == null)
			{
				SelectedColumnModel = ColumnModels.FirstOrDefault();
			}
			BkjHQMNC223("ColumnGroupCountText");
			ICollectionView filteredColumnModels = FilteredColumnModels;
			if (filteredColumnModels != null)
			{
				filteredColumnModels.Refresh();
			}
			IW3H63YbKqE(bool_13: true);
		}
	}

	private void P5IHQx4YmYg(object object_1)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ConfigFolderPath = folderBrowserDialog.SelectedPath;
			f2GHQPu2Wfh();
			ConfigStatusMessage = "Đã chọn và nạp thư mục cấu hình";
		}
	}

	private void UEaHQmF45yc()
	{
		CircularColumnDetailingSettings circularColumnDetailingSettings = CircularColumnConfigRepository.o9DsLjlWcfw();
		ovjHrgllpCb = circularColumnDetailingSettings.ConfigFolderPath ?? "";
		BPVHrakm5LA = circularColumnDetailingSettings.IsAutoLoadConfig;
		QZEHXWEZTx1 = circularColumnDetailingSettings.DrawRepresentativeOnly;
		BkjHQMNC223("ConfigFolderPath");
		BkjHQMNC223("IsAutoLoadConfig");
		BkjHQMNC223("DrawRepresentativeOnly");
		foreach (CircularColumnGroupModel columnModel in ColumnModels)
		{
			pSPHQc5aL84(columnModel, circularColumnDetailingSettings, bool_13: true);
			kMmHQb7EtfP(columnModel);
			knMHQvegedI(columnModel);
		}
		SharedLevelParameter = circularColumnDetailingSettings.SelectedLevelParameter ?? "Comments";
		SharedQuantityParameter = circularColumnDetailingSettings.SelectedQuantityParameter ?? "Comments";
		SharedLayerParameter = circularColumnDetailingSettings.SelectedLayerParameter ?? "Partition";
		SharedAutoPartition = circularColumnDetailingSettings.EnableAutoPartition;
		ConfigStatusMessage = ((!string.IsNullOrWhiteSpace(ConfigFolderPath)) ? "Đã nạp cài đặt chung" : "Chưa chọn thư mục cấu hình");
	}

	private void IXJHQjV3HMG()
	{
		CircularColumnGroupModel circularColumnGroupModel = Model ?? ColumnModels.FirstOrDefault();
		CircularColumnDetailingSettings circularColumnDetailingSettings = new CircularColumnDetailingSettings
		{
			ConfigFolderPath = (ovjHrgllpCb ?? ""),
			IsAutoLoadConfig = BPVHrakm5LA,
			EnableAutoPartition = SharedAutoPartition,
			SelectedLevelParameter = (SharedLevelParameter ?? "Comments"),
			SelectedQuantityParameter = (SharedQuantityParameter ?? "Comments"),
			SelectedLayerParameter = (SharedLayerParameter ?? "Partition"),
			DrawRepresentativeOnly = QZEHXWEZTx1
		};
		if (circularColumnGroupModel != null)
		{
			AuAHQNVR0Dp(circularColumnGroupModel, circularColumnDetailingSettings);
		}
		try
		{
			CircularColumnConfigRepository.FFbsLmOM50o(circularColumnDetailingSettings);
		}
		catch (Exception ex)
		{
			ConfigStatusMessage = "Lỗi lưu cài đặt chung: " + ex.Message;
		}
	}

	private static void AuAHQNVR0Dp(CircularColumnGroupModel circularColumnGroupModel_2, CircularColumnDetailingSettings circularColumnDetailingSettings_0)
	{
		circularColumnDetailingSettings_0.Cover = circularColumnGroupModel_2.Cover;
		circularColumnDetailingSettings_0.LapLengthMultiplier = circularColumnGroupModel_2.LapLengthMultiplier;
		circularColumnDetailingSettings_0.StirrupOffset = circularColumnGroupModel_2.StirrupOffset;
		circularColumnDetailingSettings_0.EnableBeamJointStirrups = circularColumnGroupModel_2.EnableBeamJointStirrups;
		circularColumnDetailingSettings_0.IncludeBeamJointStirrups = circularColumnGroupModel_2.EnableBeamJointStirrups;
		circularColumnDetailingSettings_0.SupportZoneDivisor = circularColumnGroupModel_2.SupportZoneDivisor;
		circularColumnDetailingSettings_0.StirrupZoneRounding = circularColumnGroupModel_2.StirrupZoneRounding;
		circularColumnDetailingSettings_0.FoundationHeight = circularColumnGroupModel_2.FoundationHeight;
		circularColumnDetailingSettings_0.DowelHorizontalBend = circularColumnGroupModel_2.DowelHorizontalBend;
		circularColumnDetailingSettings_0.ReverseFoundationDowelBend = circularColumnGroupModel_2.ReverseFoundationDowelBend;
		circularColumnDetailingSettings_0.SeparateFoundationDowels = circularColumnGroupModel_2.SeparateFoundationDowels;
		circularColumnDetailingSettings_0.TopAnchorLength = circularColumnGroupModel_2.TopAnchorLength;
		circularColumnDetailingSettings_0.CutRebarLapMultiplier = circularColumnGroupModel_2.CutRebarLapMultiplier;
		circularColumnDetailingSettings_0.CutRebarBendMultiplier = circularColumnGroupModel_2.CutRebarBendMultiplier;
		circularColumnDetailingSettings_0.SectionOffsetThreshold = circularColumnGroupModel_2.SectionOffsetThreshold;
		circularColumnDetailingSettings_0.EnableSoleSplicing = circularColumnGroupModel_2.EnableSoleSplicing;
		circularColumnDetailingSettings_0.SpliceGap = circularColumnGroupModel_2.SpliceGap;
		circularColumnDetailingSettings_0.UseSpliceGapAuto = circularColumnGroupModel_2.UseSpliceGapAuto;
		circularColumnDetailingSettings_0.EnableSpliceCrank = circularColumnGroupModel_2.EnableSpliceCrank;
		circularColumnDetailingSettings_0.GroupRebarPerColumn = circularColumnGroupModel_2.GroupRebarPerColumn;
		circularColumnDetailingSettings_0.SpliceCrankOffsetMultiplier = circularColumnGroupModel_2.SpliceCrankOffsetMultiplier;
		circularColumnDetailingSettings_0.SpliceCrankSlope = circularColumnGroupModel_2.SpliceCrankSlope;
		circularColumnDetailingSettings_0.SpiralBaseFinishingTurns = circularColumnGroupModel_2.SpiralBaseFinishingTurns;
		circularColumnDetailingSettings_0.SpiralTopFinishingTurns = circularColumnGroupModel_2.SpiralTopFinishingTurns;
		circularColumnDetailingSettings_0.UseSpiralStirrups = circularColumnGroupModel_2.UseSpiralStirrups;
		circularColumnDetailingSettings_0.CircularStirrupShapeName = circularColumnGroupModel_2.CircularStirrupShapeName;
		circularColumnDetailingSettings_0.SpiralStirrupShapeName = circularColumnGroupModel_2.SpiralStirrupShapeName;
		circularColumnDetailingSettings_0.ConcreteGrade = circularColumnGroupModel_2.ConcreteGrade;
		circularColumnDetailingSettings_0.MainSteelGrade = circularColumnGroupModel_2.MainSteelGrade;
		circularColumnDetailingSettings_0.StirrupSteelGrade = circularColumnGroupModel_2.StirrupSteelGrade;
		circularColumnDetailingSettings_0.McdScale = circularColumnGroupModel_2.McdScale;
		circularColumnDetailingSettings_0.McnScale = circularColumnGroupModel_2.McnScale;
		circularColumnDetailingSettings_0.ShowTitleBlock = circularColumnGroupModel_2.ShowTitleBlock;
		circularColumnDetailingSettings_0.ShowMcd = circularColumnGroupModel_2.ShowMcd;
		circularColumnDetailingSettings_0.ShowMcn = circularColumnGroupModel_2.ShowMcn;
		circularColumnDetailingSettings_0.ShowExplodedBars = circularColumnGroupModel_2.ShowExplodedBars;
		circularColumnDetailingSettings_0.ShowSchedule = circularColumnGroupModel_2.ShowSchedule;
		circularColumnDetailingSettings_0.ShowConcreteBoq = circularColumnGroupModel_2.ShowConcreteBoq;
		circularColumnDetailingSettings_0.ShowLinkArrows = circularColumnGroupModel_2.ShowLinkArrows;
		circularColumnDetailingSettings_0.MergeIdenticalStoryMcns = circularColumnGroupModel_2.MergeIdenticalStoryMcns;
		circularColumnDetailingSettings_0.RoundingStepMm = circularColumnGroupModel_2.RoundingStepMm;
	}

	private static void pSPHQc5aL84(CircularColumnGroupModel circularColumnGroupModel_2, CircularColumnDetailingSettings circularColumnDetailingSettings_0, bool bool_13 = false)
	{
		if (circularColumnGroupModel_2 == null || circularColumnDetailingSettings_0 == null)
		{
			return;
		}
		if (!bool_13 || circularColumnGroupModel_2.Cover <= 0.0)
		{
			circularColumnGroupModel_2.Cover = circularColumnDetailingSettings_0.Cover;
			foreach (CircularColumnMainRebarItem mainRebar in circularColumnGroupModel_2.MainRebarList)
			{
				mainRebar.Cover = circularColumnGroupModel_2.Cover;
			}
		}
		circularColumnGroupModel_2.LapLengthMultiplier = circularColumnDetailingSettings_0.LapLengthMultiplier;
		circularColumnGroupModel_2.StirrupOffset = circularColumnDetailingSettings_0.StirrupOffset;
		circularColumnGroupModel_2.EnableBeamJointStirrups = circularColumnDetailingSettings_0.IncludeBeamJointStirrups;
		circularColumnGroupModel_2.SupportZoneDivisor = circularColumnDetailingSettings_0.SupportZoneDivisor;
		circularColumnGroupModel_2.StirrupZoneRounding = circularColumnDetailingSettings_0.StirrupZoneRounding;
		if (!bool_13 || !(circularColumnGroupModel_2.FoundationHeight > 0.0))
		{
			if (circularColumnDetailingSettings_0.FoundationHeight > 0.0 && (Math.Abs(circularColumnDetailingSettings_0.FoundationHeight - 700.0) >= 0.001 || !(circularColumnGroupModel_2.FoundationHeight > 0.0) || Math.Abs(circularColumnGroupModel_2.FoundationHeight - 700.0) <= 0.001))
			{
				circularColumnGroupModel_2.FoundationHeight = circularColumnDetailingSettings_0.FoundationHeight;
			}
			circularColumnGroupModel_2.DowelHorizontalBend = circularColumnDetailingSettings_0.DowelHorizontalBend;
			circularColumnGroupModel_2.ReverseFoundationDowelBend = circularColumnDetailingSettings_0.ReverseFoundationDowelBend;
			circularColumnGroupModel_2.SeparateFoundationDowels = circularColumnDetailingSettings_0.SeparateFoundationDowels;
			circularColumnGroupModel_2.TopAnchorLength = circularColumnDetailingSettings_0.TopAnchorLength;
		}
		circularColumnGroupModel_2.CutRebarLapMultiplier = circularColumnDetailingSettings_0.CutRebarLapMultiplier;
		circularColumnGroupModel_2.CutRebarBendMultiplier = circularColumnDetailingSettings_0.CutRebarBendMultiplier;
		circularColumnGroupModel_2.SectionOffsetThreshold = circularColumnDetailingSettings_0.SectionOffsetThreshold;
		circularColumnGroupModel_2.EnableSoleSplicing = circularColumnDetailingSettings_0.EnableSoleSplicing;
		circularColumnGroupModel_2.SpliceGap = circularColumnDetailingSettings_0.SpliceGap;
		circularColumnGroupModel_2.UseSpliceGapAuto = circularColumnDetailingSettings_0.UseSpliceGapAuto;
		circularColumnGroupModel_2.UseSpliceGapManual = !circularColumnDetailingSettings_0.UseSpliceGapAuto;
		circularColumnGroupModel_2.EnableSpliceCrank = circularColumnDetailingSettings_0.EnableSpliceCrank;
		circularColumnGroupModel_2.GroupRebarPerColumn = circularColumnDetailingSettings_0.GroupRebarPerColumn;
		circularColumnGroupModel_2.SpliceCrankOffsetMultiplier = ((circularColumnDetailingSettings_0.SpliceCrankOffsetMultiplier <= 0.0) ? 1.0 : circularColumnDetailingSettings_0.SpliceCrankOffsetMultiplier);
		circularColumnGroupModel_2.SpliceCrankSlope = ((circularColumnDetailingSettings_0.SpliceCrankSlope <= 0.0) ? 6.0 : circularColumnDetailingSettings_0.SpliceCrankSlope);
		circularColumnGroupModel_2.SpiralBaseFinishingTurns = Math.Max(0, circularColumnDetailingSettings_0.SpiralBaseFinishingTurns);
		circularColumnGroupModel_2.SpiralTopFinishingTurns = Math.Max(0, circularColumnDetailingSettings_0.SpiralTopFinishingTurns);
		circularColumnGroupModel_2.UseSpiralStirrups = circularColumnDetailingSettings_0.UseSpiralStirrups;
		circularColumnGroupModel_2.CircularStirrupShapeName = circularColumnDetailingSettings_0.CircularStirrupShapeName ?? "";
		circularColumnGroupModel_2.SpiralStirrupShapeName = circularColumnDetailingSettings_0.SpiralStirrupShapeName ?? "";
		circularColumnGroupModel_2.EnableAutoPartition = circularColumnDetailingSettings_0.EnableAutoPartition;
		circularColumnGroupModel_2.SelectedLevelParameter = circularColumnDetailingSettings_0.SelectedLevelParameter;
		circularColumnGroupModel_2.SelectedQuantityParameter = circularColumnDetailingSettings_0.SelectedQuantityParameter;
		circularColumnGroupModel_2.SelectedLayerParameter = circularColumnDetailingSettings_0.SelectedLayerParameter;
		if (!string.IsNullOrWhiteSpace(circularColumnDetailingSettings_0.ConcreteGrade))
		{
			circularColumnGroupModel_2.ConcreteGrade = circularColumnDetailingSettings_0.ConcreteGrade;
		}
		if (!string.IsNullOrWhiteSpace(circularColumnDetailingSettings_0.MainSteelGrade))
		{
			circularColumnGroupModel_2.MainSteelGrade = circularColumnDetailingSettings_0.MainSteelGrade;
		}
		if (!string.IsNullOrWhiteSpace(circularColumnDetailingSettings_0.StirrupSteelGrade))
		{
			circularColumnGroupModel_2.StirrupSteelGrade = circularColumnDetailingSettings_0.StirrupSteelGrade;
		}
		circularColumnGroupModel_2.McdScale = circularColumnDetailingSettings_0.McdScale;
		circularColumnGroupModel_2.McnScale = ((circularColumnDetailingSettings_0.McnScale <= 1.0) ? 20.0 : circularColumnDetailingSettings_0.McnScale);
		circularColumnGroupModel_2.ShowTitleBlock = circularColumnDetailingSettings_0.ShowTitleBlock;
		circularColumnGroupModel_2.ShowMcd = circularColumnDetailingSettings_0.ShowMcd;
		circularColumnGroupModel_2.ShowMcn = circularColumnDetailingSettings_0.ShowMcn;
		circularColumnGroupModel_2.ShowExplodedBars = circularColumnDetailingSettings_0.ShowExplodedBars;
		circularColumnGroupModel_2.ShowSchedule = circularColumnDetailingSettings_0.ShowSchedule;
		circularColumnGroupModel_2.ShowConcreteBoq = circularColumnDetailingSettings_0.ShowConcreteBoq;
		circularColumnGroupModel_2.ShowLinkArrows = circularColumnDetailingSettings_0.ShowLinkArrows;
		circularColumnGroupModel_2.MergeIdenticalStoryMcns = circularColumnDetailingSettings_0.MergeIdenticalStoryMcns;
		circularColumnGroupModel_2.RoundingStepMm = ((circularColumnDetailingSettings_0.RoundingStepMm <= 0) ? 10 : circularColumnDetailingSettings_0.RoundingStepMm);
		circularColumnGroupModel_2.IoKnhfyJn4l();
	}

	private CircularColumnConfigData ehcHQT7EVRm(CircularColumnGroupModel circularColumnGroupModel_2)
	{
		CircularColumnConfigData circularColumnConfigData = new CircularColumnConfigData
		{
			HostMark = (circularColumnGroupModel_2.HostMark ?? ""),
			LastSaved = DateTime.Now,
			ConfigFolderPath = (ConfigFolderPath ?? ""),
			IsAutoLoadConfig = IsAutoLoadConfig,
			EnableAutoPartition = SharedAutoPartition,
			SelectedLevelParameter = (SharedLevelParameter ?? "Comments"),
			SelectedQuantityParameter = (SharedQuantityParameter ?? "Comments"),
			SelectedLayerParameter = (SharedLayerParameter ?? "Partition")
		};
		AuAHQNVR0Dp(circularColumnGroupModel_2, circularColumnConfigData);
		foreach (CircularColumnMainRebarItem mainRebar in circularColumnGroupModel_2.MainRebarList)
		{
			circularColumnConfigData.MainRebars.Add(new CircularMainRebarConfig
			{
				StoryIndex = mainRebar.StoryIndex,
				Diameter = mainRebar.Diameter,
				TotalQuantity = mainRebar.TotalQuantity,
				IsDowel = mainRebar.IsDowel,
				HasTopAnchor = mainRebar.HasTopAnchor,
				BeamDepth = mainRebar.BeamDepth,
				Cover = mainRebar.Cover
			});
		}
		foreach (CircularColumnStirrupItem stirrup in circularColumnGroupModel_2.StirrupList)
		{
			circularColumnConfigData.Stirrups.Add(new CircularStirrupConfig
			{
				StoryIndex = stirrup.StoryIndex,
				Diameter = stirrup.Diameter,
				Shape = stirrup.Shape,
				Hook = stirrup.Hook,
				DistributionType = stirrup.DistributionType.ToString(),
				SpacingSupport = stirrup.SpacingSupport,
				SpacingCenter = stirrup.SpacingCenter
			});
		}
		foreach (CircularColumnLinkStirrupItem vLmZmREiZ4R in circularColumnGroupModel_2.StructuralStirrupList)
		{
			circularColumnConfigData.StructuralStirrups.Add(new CircularStructuralStirrupConfig
			{
				StoryIndex = vLmZmREiZ4R.StoryIndex,
				Diameter = vLmZmREiZ4R.Diameter,
				Spacing = vLmZmREiZ4R.Spacing,
				DefinedPairs = vLmZmREiZ4R.DefinedPairs.Select(((int, int) pair) => new int[3]
				{
					pair.Item1,
					pair.Item2,
					vLmZmREiZ4R.kPenwagDFdJ(pair.Item1, pair.Item2) ? 1 : 0
				}).ToList(),
				ClosedPairKeys = ((vLmZmREiZ4R.ClosedPairKeys != null) ? new List<string>(vLmZmREiZ4R.ClosedPairKeys) : new List<string>())
			});
		}
		return circularColumnConfigData;
	}

	private void uQNHQ35N6sc()
	{
		if (SelectedColumnModel == null || string.IsNullOrWhiteSpace(ConfigFolderPath))
		{
			ConfigStatusMessage = "Hãy chọn thư mục cấu hình trước";
			return;
		}
		try
		{
			CircularColumnConfigRepository.jRosLNSP2Ve(ConfigFolderPath, ehcHQT7EVRm(SelectedColumnModel), SelectedColumnModel.Stories?.Select((CircularColumnStory s) => s.ColumnElement));
			IXJHQjV3HMG();
			ConfigStatusMessage = "Đã lưu cấu hình " + SelectedColumnModel.HostMark;
		}
		catch (Exception ex)
		{
			ConfigStatusMessage = "Lỗi lưu cấu hình: " + ex.Message;
		}
	}

	private void WC4HQZigKbm()
	{
		if (!string.IsNullOrWhiteSpace(ConfigFolderPath))
		{
			try
			{
				int num = 0;
				foreach (CircularColumnGroupModel item in from x in ColumnModels
					group x by x.HostMark ?? "" into @group
					select @group.First())
				{
					CircularColumnConfigRepository.jRosLNSP2Ve(ConfigFolderPath, ehcHQT7EVRm(item), item.Stories?.Select((CircularColumnStory s) => s.ColumnElement));
					num++;
				}
				IXJHQjV3HMG();
				ConfigStatusMessage = $"Đã lưu {num} cấu hình cột tròn";
				return;
			}
			catch (Exception ex)
			{
				ConfigStatusMessage = "Lỗi lưu cấu hình: " + ex.Message;
				return;
			}
		}
		ConfigStatusMessage = "Hãy chọn thư mục cấu hình trước";
	}

	private void f2GHQPu2Wfh()
	{
		if (!string.IsNullOrWhiteSpace(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
		{
			int num = 0;
			foreach (CircularColumnGroupModel columnModel in ColumnModels)
			{
				CircularColumnConfigData circularColumnConfigData = CircularColumnConfigRepository.A2ksLc8raZi(ConfigFolderPath, columnModel.HostMark, columnModel.Stories?.Select((CircularColumnStory s) => s.ColumnElement));
				if (circularColumnConfigData != null)
				{
					fIHHQRNdqkL(columnModel, circularColumnConfigData);
					num++;
				}
			}
			ConfigStatusMessage = ((num > 0) ? $"Đã nạp {num} cấu hình cột tròn" : "Chưa có cấu hình phù hợp Host Mark");
			UpdateCanvas();
			if (Model != null && Model.Stories.Any())
			{
				DrawSection(pI9HXcrfFM3);
			}
		}
		else
		{
			ConfigStatusMessage = "Chưa có thư mục cấu hình hợp lệ";
		}
	}

	private void fIHHQRNdqkL(CircularColumnGroupModel circularColumnGroupModel_2, CircularColumnConfigData circularColumnConfigData_0)
	{
		pSPHQc5aL84(circularColumnGroupModel_2, circularColumnConfigData_0);
		foreach (CircularMainRebarConfig RTTZmDcjvxy in circularColumnConfigData_0.MainRebars ?? new List<CircularMainRebarConfig>())
		{
			CircularColumnMainRebarItem circularColumnMainRebarItem = circularColumnGroupModel_2.MainRebarList.FirstOrDefault((CircularColumnMainRebarItem x) => x.StoryIndex == RTTZmDcjvxy.StoryIndex);
			if (circularColumnMainRebarItem != null)
			{
				circularColumnMainRebarItem.Diameter = RTTZmDcjvxy.Diameter;
				circularColumnMainRebarItem.TotalQuantity = RTTZmDcjvxy.TotalQuantity;
				circularColumnMainRebarItem.IsDowel = RTTZmDcjvxy.IsDowel;
				circularColumnMainRebarItem.HasTopAnchor = RTTZmDcjvxy.HasTopAnchor;
				circularColumnMainRebarItem.BeamDepth = RTTZmDcjvxy.BeamDepth;
				circularColumnMainRebarItem.Cover = ((RTTZmDcjvxy.Cover <= 0.0) ? circularColumnGroupModel_2.Cover : RTTZmDcjvxy.Cover);
			}
		}
		foreach (CircularStirrupConfig GngZmvsQBIi in circularColumnConfigData_0.Stirrups ?? new List<CircularStirrupConfig>())
		{
			CircularColumnStirrupItem circularColumnStirrupItem2 = circularColumnGroupModel_2.StirrupList.FirstOrDefault((CircularColumnStirrupItem x) => x.StoryIndex == GngZmvsQBIi.StoryIndex);
			if (circularColumnStirrupItem2 != null)
			{
				circularColumnStirrupItem2.Diameter = GngZmvsQBIi.Diameter;
				circularColumnStirrupItem2.Shape = GngZmvsQBIi.Shape;
				circularColumnStirrupItem2.Hook = GngZmvsQBIi.Hook;
				circularColumnStirrupItem2.SpacingSupport = GngZmvsQBIi.SpacingSupport;
				circularColumnStirrupItem2.SpacingCenter = GngZmvsQBIi.SpacingCenter;
				if (Enum.TryParse<StirrupDistributionType>(GngZmvsQBIi.DistributionType, out var result))
				{
					circularColumnStirrupItem2.DistributionType = result;
				}
			}
		}
		foreach (CircularStructuralStirrupConfig bLFZmG7BarH in circularColumnConfigData_0.StructuralStirrups ?? new List<CircularStructuralStirrupConfig>())
		{
			CircularColumnLinkStirrupItem npQclOnw7dBsywanZL98 = circularColumnGroupModel_2.StructuralStirrupList.FirstOrDefault((CircularColumnLinkStirrupItem x) => x.StoryIndex == bLFZmG7BarH.StoryIndex);
			if (npQclOnw7dBsywanZL98 != null)
			{
				npQclOnw7dBsywanZL98.Diameter = bLFZmG7BarH.Diameter;
				npQclOnw7dBsywanZL98.Spacing = bLFZmG7BarH.Spacing;
				List<int[]> source = (bLFZmG7BarH.DefinedPairs ?? new List<int[]>()).Where((int[] pair) => pair != null && pair.Length >= 2).ToList();
				HashSet<string> iSSZmw9aA9a = new HashSet<string>(bLFZmG7BarH.ClosedPairKeys ?? new List<string>(), StringComparer.Ordinal);
				npQclOnw7dBsywanZL98.FKynwkf2ujH(source.Select((int[] pair) => (pair[0], pair[1])), source.Select((int[] pair) =>
				{
					string item = $"{Math.Min(pair[0], pair[1])}-{Math.Max(pair[0], pair[1])}";
					return (pair.Length >= 3 && pair[2] == 1) || iSSZmw9aA9a.Contains(item);
				}));
			}
		}
		circularColumnGroupModel_2.IoKnhfyJn4l();
		if (string.IsNullOrWhiteSpace(circularColumnConfigData_0.CircularStirrupShapeName) && string.IsNullOrWhiteSpace(circularColumnConfigData_0.SpiralStirrupShapeName))
		{
			string TJlZm6SVj7o = circularColumnConfigData_0.Stirrups?.FirstOrDefault()?.Shape;
			RebarShape rebarShape = AllRebarShapes.FirstOrDefault((RebarShape shape) => shape.Name == TJlZm6SVj7o);
			if (rebarShape != null)
			{
				circularColumnGroupModel_2.UseSpiralStirrups = aM9HQpjdgM1(rebarShape);
			}
		}
		kMmHQb7EtfP(circularColumnGroupModel_2);
		knMHQvegedI(circularColumnGroupModel_2);
	}

	private void UH7HQJivDSj()
	{
		if (SelectedColumnModel != null && !string.IsNullOrWhiteSpace(ConfigFolderPath) && System.Windows.MessageBox.Show("Xóa cấu hình đã lưu của " + SelectedColumnModel.HostMark + "?", "HT Structural", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
		{
			bool flag = CircularColumnConfigRepository.Wx6sL3Xe3oC(ConfigFolderPath, SelectedColumnModel.HostMark, SelectedColumnModel.Stories?.Select((CircularColumnStory s) => s.ColumnElement));
			ConfigStatusMessage = (flag ? "Đã xóa cấu hình cột đang chọn" : "Không tìm thấy cấu hình để xóa");
		}
	}

	private void WDDHQDmxNkp()
	{
		if (!string.IsNullOrWhiteSpace(ConfigFolderPath) && System.Windows.MessageBox.Show("Xóa toàn bộ cấu hình cột tròn trong thư mục đã chọn?", "HT Structural", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
		{
			try
			{
				int value = CircularColumnConfigRepository.PVdsLZVaLHA(ConfigFolderPath);
				ConfigStatusMessage = $"Đã xóa {value} cấu hình cột tròn";
			}
			catch (Exception ex)
			{
				ConfigStatusMessage = "Lỗi xóa cấu hình: " + ex.Message;
			}
		}
	}

	private void kMmHQb7EtfP(CircularColumnGroupModel circularColumnGroupModel_2)
	{
		if (circularColumnGroupModel_2 == null)
		{
			return;
		}
		if (string.IsNullOrWhiteSpace(circularColumnGroupModel_2.CircularStirrupShapeName) || !CircularStirrupShapeOptions.Contains(circularColumnGroupModel_2.CircularStirrupShapeName))
		{
			circularColumnGroupModel_2.CircularStirrupShapeName = CircularStirrupShapeOptions.FirstOrDefault((string name) => name.IndexOf("M_T3", StringComparison.OrdinalIgnoreCase) >= 0) ?? CircularStirrupShapeOptions.FirstOrDefault() ?? "";
		}
		if (string.IsNullOrWhiteSpace(circularColumnGroupModel_2.SpiralStirrupShapeName) || !SpiralStirrupShapeOptions.Contains(circularColumnGroupModel_2.SpiralStirrupShapeName))
		{
			circularColumnGroupModel_2.SpiralStirrupShapeName = SpiralStirrupShapeOptions.FirstOrDefault((string name) => name.IndexOf("M_SP", StringComparison.OrdinalIgnoreCase) >= 0) ?? SpiralStirrupShapeOptions.FirstOrDefault() ?? "";
		}
	}

	private void knMHQvegedI(CircularColumnGroupModel circularColumnGroupModel_2)
	{
		if (circularColumnGroupModel_2 == null)
		{
			return;
		}
		string text = (circularColumnGroupModel_2.UseSpiralStirrups ? circularColumnGroupModel_2.SpiralStirrupShapeName : circularColumnGroupModel_2.CircularStirrupShapeName);
		if (!string.IsNullOrWhiteSpace(text))
		{
			foreach (CircularColumnStirrupItem stirrup in circularColumnGroupModel_2.StirrupList)
			{
				stirrup.Shape = text;
			}
			LogHelper.Log($"[STIRRUP-SHAPE-CIRCULAR] {circularColumnGroupModel_2.HostMark}: loai={((!circularColumnGroupModel_2.UseSpiralStirrups) ? "dai tron" : "dai xoan")}, shape='{text}', soTang={circularColumnGroupModel_2.StirrupList.Count}.");
		}
		else
		{
			LogHelper.Log("[STIRRUP-SHAPE-CIRCULAR] " + circularColumnGroupModel_2.HostMark + ": khong tim thay shape phu hop.");
		}
	}

	private void KmsHQBplbvS(object sender, PropertyChangedEventArgs e)
	{
		if (AXRHXiQMVYc)
		{
			return;
		}
		CircularColumnGroupModel circularColumnGroupModel = sender as CircularColumnGroupModel;
		if (circularColumnGroupModel != null)
		{
			AXRHXiQMVYc = true;
			try
			{
				string propertyName = e.PropertyName;
				if (propertyName != null)
				{
					switch (propertyName.Length)
					{
					case 27:
						if (propertyName == "SpliceCrankOffsetMultiplier")
						{
							goto IL_0417;
						}
						break;
					case 5:
						if (!(propertyName == "Cover"))
						{
							break;
						}
						foreach (CircularColumnMainRebarItem mainRebar in circularColumnGroupModel.MainRebarList)
						{
							mainRebar.Cover = circularColumnGroupModel.Cover;
						}
						bDyHQGDmqIg(circularColumnGroupModel);
						break;
					case 9:
						if (!(propertyName == "SpliceGap"))
						{
							break;
						}
						goto IL_0417;
					case 23:
					{
						char c = propertyName[0];
						if (c == 'E')
						{
							if (!(propertyName == "EnableBeamJointStirrups"))
							{
								break;
							}
						}
						else if (c != 'S' || !(propertyName == "SpiralTopFinishingTurns"))
						{
							break;
						}
						goto IL_0417;
					}
					case 15:
						if (propertyName == "TopAnchorLength")
						{
							goto IL_0417;
						}
						break;
					case 26:
						if (propertyName == "ReverseFoundationDowelBend")
						{
							goto IL_0417;
						}
						break;
					case 17:
					{
						char c = propertyName[0];
						if (c == 'E')
						{
							if (!(propertyName == "EnableSpliceCrank"))
							{
								break;
							}
						}
						else if (c != 'U' || !(propertyName == "UseSpiralStirrups"))
						{
							break;
						}
						goto IL_0417;
					}
					case 18:
					{
						char c = propertyName[0];
						if (c == 'E')
						{
							if (!(propertyName == "EnableSoleSplicing"))
							{
								break;
							}
						}
						else if (c != 'S')
						{
							if (c != 'U' || !(propertyName == "UseSpliceGapManual"))
							{
								break;
							}
						}
						else if (!(propertyName == "SupportZoneDivisor"))
						{
							break;
						}
						goto IL_0417;
					}
					case 19:
					{
						char c = propertyName[0];
						if ((uint)c > 71u)
						{
							if (c == 'L')
							{
								if (!(propertyName == "LapLengthMultiplier"))
								{
									break;
								}
							}
							else if (c != 'S' || !(propertyName == "StirrupZoneRounding"))
							{
								break;
							}
						}
						else if (c == 'D')
						{
							if (!(propertyName == "DowelHorizontalBend"))
							{
								break;
							}
						}
						else if (c != 'G' || !(propertyName == "GroupRebarPerColumn"))
						{
							break;
						}
						goto IL_0417;
					}
					case 22:
					{
						char c = propertyName[1];
						if (c == 'e')
						{
							if (!(propertyName == "SectionOffsetThreshold"))
							{
								break;
							}
						}
						else if (c == 'p')
						{
							if (!(propertyName == "SpiralStirrupShapeName"))
							{
								break;
							}
						}
						else if (c != 'u' || !(propertyName == "CutRebarBendMultiplier"))
						{
							break;
						}
						goto IL_0417;
					}
					case 16:
					{
						char c = propertyName[0];
						if (c != 'F')
						{
							if (c != 'S')
							{
								if (c != 'U' || !(propertyName == "UseSpliceGapAuto"))
								{
									break;
								}
							}
							else if (!(propertyName == "SpliceCrankSlope"))
							{
								break;
							}
						}
						else if (!(propertyName == "FoundationHeight"))
						{
							break;
						}
						goto IL_0417;
					}
					case 13:
						if (propertyName == "StirrupOffset")
						{
							goto IL_0417;
						}
						break;
					case 21:
						if (!(propertyName == "CutRebarLapMultiplier"))
						{
							break;
						}
						goto IL_0417;
					case 24:
					{
						char c = propertyName[1];
						if (c == 'e')
						{
							if (!(propertyName == "SeparateFoundationDowels"))
							{
								break;
							}
						}
						else if (c != 'i')
						{
							if (c != 'p' || !(propertyName == "SpiralBaseFinishingTurns"))
							{
								break;
							}
						}
						else if (!(propertyName == "CircularStirrupShapeName"))
						{
							break;
						}
						goto IL_0417;
					}
					case 6:
					case 7:
					case 8:
					case 10:
					case 11:
					case 12:
					case 14:
					case 20:
					case 25:
						break;
						IL_0417:
						bDyHQGDmqIg(circularColumnGroupModel);
						break;
					}
				}
			}
			finally
			{
				AXRHXiQMVYc = false;
			}
		}
		if (e.PropertyName == "UseSpiralStirrups" || e.PropertyName == "CircularStirrupShapeName" || e.PropertyName == "SpiralStirrupShapeName")
		{
			foreach (CircularColumnGroupModel columnModel in ColumnModels)
			{
				knMHQvegedI(columnModel);
			}
		}
		if (e.PropertyName == "Cover" || e.PropertyName == "LapLengthMultiplier" || e.PropertyName == "StirrupOffset" || e.PropertyName == "EnableBeamJointStirrups" || e.PropertyName == "FoundationHeight" || e.PropertyName == "DowelHorizontalBend" || e.PropertyName == "SupportZoneDivisor" || e.PropertyName == "TopAnchorLength" || e.PropertyName == "StirrupZoneRounding" || e.PropertyName == "SeparateFoundationDowels" || e.PropertyName == "ReverseFoundationDowelBend" || e.PropertyName == "CutRebarLapMultiplier" || e.PropertyName == "CutRebarBendMultiplier" || e.PropertyName == "SectionOffsetThreshold" || e.PropertyName == "EnableSoleSplicing" || e.PropertyName == "SpliceGap" || e.PropertyName == "UseSpliceGapAuto" || e.PropertyName == "UseSpliceGapManual" || e.PropertyName == "EnableSpliceCrank" || e.PropertyName == "SpliceCrankOffsetMultiplier" || e.PropertyName == "SpliceCrankSlope" || e.PropertyName == "SpiralBaseFinishingTurns" || e.PropertyName == "SpiralTopFinishingTurns" || e.PropertyName == "UseSpiralStirrups" || e.PropertyName == "CircularStirrupShapeName" || e.PropertyName == "SpiralStirrupShapeName" || e.PropertyName == "HostMark" || e.PropertyName == "ConcreteGrade" || e.PropertyName == "MainSteelGrade" || e.PropertyName == "StirrupSteelGrade" || e.PropertyName == "ShowTitleBlock" || e.PropertyName == "ShowMcd" || e.PropertyName == "ShowMcn" || e.PropertyName == "ShowExplodedBars" || e.PropertyName == "ShowSchedule" || e.PropertyName == "ShowConcreteBoq" || e.PropertyName == "ShowLinkArrows" || e.PropertyName == "MergeIdenticalStoryMcns" || e.PropertyName == "RoundingStepMm")
		{
			circularColumnGroupModel?.IoKnhfyJn4l();
			UpdateCanvas();
		}
	}

	private void bDyHQGDmqIg(CircularColumnGroupModel circularColumnGroupModel_2)
	{
		if (circularColumnGroupModel_2 == null || string.IsNullOrEmpty(circularColumnGroupModel_2.MasterGroupKey) || hrtHrGFsmYR == null || !hrtHrGFsmYR.TryGetValue(circularColumnGroupModel_2.MasterGroupKey, out var value) || value == null)
		{
			return;
		}
		foreach (CircularColumnGroupModel item in value)
		{
			if (item != null && item != circularColumnGroupModel_2)
			{
				circularColumnGroupModel_2.xRVnhy4ALiA(item);
			}
		}
	}

	private void pRNHQhRUsmx()
	{
		AllRebarTypes = (from RebarBarType x in new FilteredElementCollector(YuNHrRfybhe).OfClass(typeof(RebarBarType))
			orderby x.Name
			select x).ToList();
		DiameterOptions.Clear();
		foreach (RebarBarType allRebarType in AllRebarTypes)
		{
			DiameterOptions.Add(allRebarType.Name);
		}
		AllHookTypes = new FilteredElementCollector(YuNHrRfybhe).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().ToList();
		HookOptions.Clear();
		HookOptions.Add("None");
		foreach (RebarHookType allHookType in AllHookTypes)
		{
			HookOptions.Add(allHookType.Name);
		}
		AllRebarShapes = (from RebarShape x in new FilteredElementCollector(YuNHrRfybhe).OfClass(typeof(RebarShape))
			orderby x.Name
			select x).ToList();
		StirrupShapeOptions.Clear();
		List<RebarShape> list = AllRebarShapes.Where((RebarShape x) => x.Name.Contains("M_T3") || x.Name.Contains("M_SP") || x.Name.Contains("Tron") || x.Name.Contains("Circle") || x.Name.StartsWith("O") || x.Name.Contains("Ring") || x.Name.Contains("Spiral") || x.Name.Contains("Xoan")).ToList();
		foreach (RebarShape item in list)
		{
			StirrupShapeOptions.Add(item.Name);
		}
		if (StirrupShapeOptions.Count == 0)
		{
			foreach (RebarShape allRebarShape in AllRebarShapes)
			{
				StirrupShapeOptions.Add(allRebarShape.Name);
			}
		}
		CircularStirrupShapeOptions.Clear();
		SpiralStirrupShapeOptions.Clear();
		foreach (RebarShape PjSZmXpqI1K in AllRebarShapes)
		{
			if (aM9HQpjdgM1(PjSZmXpqI1K))
			{
				SpiralStirrupShapeOptions.Add(PjSZmXpqI1K.Name);
			}
			else if (list.Any((RebarShape item) => item.Id.bqynAg4Pog4() == PjSZmXpqI1K.Id.bqynAg4Pog4()))
			{
				CircularStirrupShapeOptions.Add(PjSZmXpqI1K.Name);
			}
		}
		if (CircularStirrupShapeOptions.Count == 0)
		{
			foreach (string item2 in StirrupShapeOptions.Where((string string_12) => !SpiralStirrupShapeOptions.Contains(string_12)))
			{
				CircularStirrupShapeOptions.Add(item2);
			}
		}
		AvailableRebarParameters.Clear();
		AvailableRebarParameters.Add("Comments");
		AvailableRebarParameters.Add("Mark");
		AvailableRebarParameters.Add("Partition");
		AvailableRebarParameters.Add("Image");
		try
		{
			foreach (ElementId item3 in ParameterFilterUtilities.GetFilterableParametersInCommon(YuNHrRfybhe, new List<ElementId>
			{
				new ElementId(BuiltInCategory.OST_Rebar)
			}))
			{
				if (YuNHrRfybhe.GetElement(item3) is SharedParameterElement sharedParameterElement)
				{
					AvailableRebarParameters.Add(sharedParameterElement.Name);
				}
			}
		}
		catch
		{
		}
		AvailableRebarParameters = new ObservableCollection<string>(from x in AvailableRebarParameters.Distinct()
			orderby x
			select x);
		BkjHQMNC223("AvailableRebarParameters");
		AvailableRebarParameters = new ObservableCollection<string>(from x in AvailableRebarParameters.Distinct()
			orderby x
			select x);
		BkjHQMNC223("AvailableRebarParameters");
		if (string.IsNullOrEmpty(SharedLevelParameter))
		{
			SharedLevelParameter = "Comments";
		}
		if (string.IsNullOrEmpty(SharedQuantityParameter))
		{
			SharedQuantityParameter = "Comments";
		}
		if (string.IsNullOrEmpty(SharedLayerParameter))
		{
			SharedLayerParameter = "Partition";
		}
	}

	public void LIVHQwLgtcy(List<Element> list_7)
	{
		torHQQb5LoF(list_7 ?? new List<Element>());
		UEaHQmF45yc();
		if (IsAutoLoadConfig)
		{
			f2GHQPu2Wfh();
		}
		BEnH6cSQljd();
		IW3H63YbKqE(bool_13: true);
		StatusText = ((ColumnModels.Count <= 0) ? "Chưa có cột tròn nào được chọn." : $"Đã nạp {ColumnModels.Count} nhóm cột tròn ({numHrB0UgoX.Count} cột thực tế).");
	}

	private void torHQQb5LoF(List<Element> list_7)
	{
		numHrB0UgoX.Clear();
		hrtHrGFsmYR.Clear();
		ColumnModels.Clear();
		if (list_7 == null || list_7.Count == 0)
		{
			SelectedColumnModel = new CircularColumnGroupModel();
			BkjHQMNC223("ColumnGroupCountText");
			ICollectionView filteredColumnModels = FilteredColumnModels;
			if (filteredColumnModels != null)
			{
				filteredColumnModels.Refresh();
			}
			return;
		}
		HashSet<long> hashSet = new HashSet<long>();
		try
		{
			foreach (Rebar item2 in new FilteredElementCollector(YuNHrRfybhe).OfCategory(BuiltInCategory.OST_Rebar).OfClass(typeof(Rebar)).Cast<Rebar>())
			{
				if (item2 != null && item2.IsValidObject)
				{
					ElementId hostId = item2.GetHostId();
					if (hostId != null && hostId != ElementId.InvalidElementId)
					{
						hashSet.Add(hostId.HRlnAakAwKx());
					}
				}
			}
		}
		catch
		{
		}
		List<List<Element>> list = new List<List<Element>>();
		foreach (Element item3 in list_7)
		{
			if (item3 == null || !item3.IsValidObject || !(item3.Location is LocationPoint locationPoint))
			{
				continue;
			}
			XYZ Ty9Zm2cClEx = locationPoint.Point;
			List<Element> list2 = list.FirstOrDefault((List<Element> g) =>
			{
				Element element2 = g.FirstOrDefault();
				if (element2 == null)
				{
					return false;
				}
				if (!(element2.Location is LocationPoint locationPoint2))
				{
					return false;
				}
				return !(Math.Abs(locationPoint2.Point.X - Ty9Zm2cClEx.X) >= 0.1) && Math.Abs(locationPoint2.Point.Y - Ty9Zm2cClEx.Y) < 0.1;
			});
			if (list2 == null)
			{
				list2 = new List<Element>();
				list.Add(list2);
			}
			list2.Add(item3);
		}
		list = (from g in list
			orderby (g.First().Location as LocationPoint).Point.X, (g.First().Location as LocationPoint).Point.Y
			select g).ToList();
		int num = 1;
		foreach (List<Element> item4 in list)
		{
			CircularColumnGroupModel model = new CircularColumnGroupModel();
			List<Element> list3 = item4.OrderBy((Element element_0) =>
			{
				Parameter parameter7 = element_0.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
				ElementId id = ((parameter7 == null) ? ElementId.InvalidElementId : parameter7.AsElementId());
				return (YuNHrRfybhe.GetElement(id) as Level)?.Elevation ?? 0.0;
			}).ToList();
			string text = list3.First().get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
			if (string.IsNullOrWhiteSpace(text))
			{
				text = $"C{num}";
			}
			model.HostMark = text;
			model.GroupName = $"{text} ({list3.Count} Tầng)";
			num++;
			model.SelectedLevelParameter = SharedLevelParameter;
			model.SelectedLayerParameter = SharedLayerParameter;
			model.SelectedQuantityParameter = SharedQuantityParameter;
			model.EnableAutoPartition = SharedAutoPartition;
			bool has3DRebar = false;
			int num2 = 0;
			while (num2 < list3.Count)
			{
				Element element = list3[num2];
				if (hashSet.Contains(element.Id.HRlnAakAwKx()))
				{
					has3DRebar = true;
				}
				Parameter parameter = element.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
				Parameter parameter2 = element.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM);
				Parameter parameter3 = element.get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM);
				Parameter parameter4 = element.get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM);
				Level level = ((parameter == null) ? null : (YuNHrRfybhe.GetElement(parameter.AsElementId()) as Level));
				Level level2 = ((parameter3 == null) ? null : (YuNHrRfybhe.GetElement(parameter3.AsElementId()) as Level));
				object obj2;
				if (level != null)
				{
					obj2 = level.Name;
					if (obj2 != null)
					{
						goto IL_03a9;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "T" + (num2 + 1);
				goto IL_03a9;
				IL_03a9:
				string text2 = (string)obj2;
				object obj3;
				if (level2 != null)
				{
					obj3 = level2.Name;
					if (obj3 != null)
					{
						goto IL_03bf;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = "Đỉnh T" + (num2 + 1);
				goto IL_03bf;
				IL_067f:
				CircularColumnStirrupItem circularColumnStirrupItem2;
				object obj4;
				circularColumnStirrupItem2.Diameter = (string)obj4;
				circularColumnStirrupItem2.SpacingCenter = 200.0;
				circularColumnStirrupItem2.SpacingSupport = 100.0;
				circularColumnStirrupItem2.DistributionType = StirrupDistributionType.TwoZone;
				CircularColumnStirrupItem circularColumnStirrupItem3 = circularColumnStirrupItem2;
				if (num2 > 0)
				{
					CircularColumnStirrupItem circularColumnStirrupItem4 = model.StirrupList[num2 - 1];
					circularColumnStirrupItem3.Shape = circularColumnStirrupItem4.Shape;
					circularColumnStirrupItem3.Diameter = circularColumnStirrupItem4.Diameter;
					circularColumnStirrupItem3.SpacingSupport = circularColumnStirrupItem4.SpacingSupport;
					circularColumnStirrupItem3.SpacingCenter = circularColumnStirrupItem4.SpacingCenter;
				}
				circularColumnStirrupItem3.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
				{
					if (Model == model)
					{
						model.IoKnhfyJn4l();
						UpdateCanvas();
					}
				};
				model.StirrupList.Add(circularColumnStirrupItem3);
				CircularColumnLinkStirrupItem npQclOnw7dBsywanZL98 = new CircularColumnLinkStirrupItem
				{
					StoryIndex = num2,
					StoryName = text2,
					Diameter = circularColumnStirrupItem3.Diameter,
					Spacing = 200.0
				};
				npQclOnw7dBsywanZL98.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
				{
					if (Model == model)
					{
						model.IoKnhfyJn4l();
						UpdateCanvas();
					}
				};
				model.StructuralStirrupList.Add(npQclOnw7dBsywanZL98);
				num2++;
				continue;
				IL_03bf:
				string topLevelName = (string)obj3;
				double num3 = 500.0;
				if (YuNHrRfybhe.GetElement(element.GetTypeId()) is ElementType elementType)
				{
					Parameter parameter5 = elementType.LookupParameter("Diameter") ?? elementType.LookupParameter("b") ?? elementType.LookupParameter("D") ?? elementType.LookupParameter("Đường kính");
					if (parameter5 != null)
					{
						num3 = parameter5.AsDouble() * 304.8;
					}
				}
				double num4 = 3000.0;
				double num5 = (level?.Elevation ?? 0.0) * 304.8 + (parameter2?.AsDouble() ?? 0.0) * 304.8;
				double num6 = num5 + num4;
				if (level == null || level2 == null)
				{
					Parameter parameter6 = element.get_Parameter(BuiltInParameter.INSTANCE_LENGTH_PARAM);
					if (parameter6 != null)
					{
						num4 = parameter6.AsDouble() * 304.8;
					}
					num6 = num5 + num4;
				}
				else
				{
					double num7 = level.Elevation + (parameter2?.AsDouble() ?? 0.0);
					double num8 = level2.Elevation + (parameter4?.AsDouble() ?? 0.0);
					num4 = (num8 - num7) * 304.8;
					num5 = num7 * 304.8;
					num6 = num8 * 304.8;
				}
				double num9 = vhlH6s8ZBfv(element, num4 / 304.8);
				CircularColumnStory item = new CircularColumnStory
				{
					Index = num2,
					LevelName = text2,
					TopLevelName = topLevelName,
					BaseElevationMm = num5,
					TopElevationMm = num6,
					Diameter = num3,
					Height = num4,
					BeamDepthTop = num9,
					ColumnElement = element,
					BasePoint = (element.Location as LocationPoint).Point
				};
				model.Stories.Add(item);
				CircularColumnMainRebarItem circularColumnMainRebarItem = new CircularColumnMainRebarItem
				{
					StoryIndex = num2,
					StoryName = text2,
					Diameter = (DiameterOptions.FirstOrDefault((string x) => x.Contains("20")) ?? DiameterOptions.FirstOrDefault() ?? "D20"),
					TotalQuantity = 6,
					SectionDiameter = num3,
					BeamDepth = ((num9 <= 0.0) ? 400.0 : num9),
					Cover = model.Cover
				};
				if (num2 > 0)
				{
					CircularColumnMainRebarItem circularColumnMainRebarItem2 = model.MainRebarList[num2 - 1];
					circularColumnMainRebarItem.Diameter = circularColumnMainRebarItem2.Diameter;
					circularColumnMainRebarItem.TotalQuantity = circularColumnMainRebarItem2.TotalQuantity;
					circularColumnMainRebarItem.Cover = circularColumnMainRebarItem2.Cover;
				}
				circularColumnMainRebarItem.pQvnhmgfMaV();
				circularColumnMainRebarItem.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
				{
					if (Model == model)
					{
						model.IoKnhfyJn4l();
						UpdateCanvas();
					}
				};
				model.MainRebarList.Add(circularColumnMainRebarItem);
				circularColumnStirrupItem2 = new CircularColumnStirrupItem
				{
					StoryIndex = num2,
					StoryName = text2,
					Shape = (StirrupShapeOptions.FirstOrDefault((string x) => x.Contains("M_T3")) ?? StirrupShapeOptions.FirstOrDefault())
				};
				RebarBarType? rebarBarType = AllRebarTypes.FirstOrDefault((RebarBarType t) => Math.Abs(t.XyyndMBU1Rg() * 304.8 - 8.0) < 0.5);
				if (rebarBarType != null)
				{
					obj4 = rebarBarType.Name;
					if (obj4 != null)
					{
						goto IL_067f;
					}
				}
				else
				{
					obj4 = null;
				}
				RebarBarType? rebarBarType2 = AllRebarTypes.FirstOrDefault((RebarBarType t) => Math.Abs(t.XyyndMBU1Rg() * 304.8 - 6.0) < 0.5);
				if (rebarBarType2 != null)
				{
					obj4 = rebarBarType2.Name;
					if (obj4 != null)
					{
						goto IL_067f;
					}
				}
				else
				{
					obj4 = null;
				}
				obj4 = DiameterOptions.FirstOrDefault() ?? "D8";
				goto IL_067f;
			}
			if (model.MainRebarList.Count > 0)
			{
				model.MainRebarList[0].IsDowel = true;
			}
			if (model.MainRebarList.Count > 0)
			{
				model.MainRebarList.Last().HasTopAnchor = true;
			}
			if (model.Stories.Count > 0)
			{
				Element columnElement = model.Stories[0].ColumnElement;
				double double_ = (columnElement?.get_BoundingBox((Autodesk.Revit.DB.View)null))?.Min.Z ?? model.Stories[0].BasePoint.Z;
				double num10 = dttH6HWe5CW(columnElement, double_);
				if (num10 <= 0.0)
				{
					double num11 = RsEH6UoKL5X(columnElement, double_);
					if (num11 > 0.0)
					{
						model.FoundationHeight = num11;
					}
				}
				else
				{
					model.FoundationHeight = num10;
				}
			}
			model.Has3DRebar = has3DRebar;
			model.MasterGroupKey = mciHQ6qtZf4(model);
			model.IoKnhfyJn4l();
			numHrB0UgoX.Add(model);
		}
		foreach (CircularColumnGroupModel item5 in numHrB0UgoX)
		{
			if (!hrtHrGFsmYR.TryGetValue(item5.MasterGroupKey, out var value))
			{
				value = new List<CircularColumnGroupModel>();
				hrtHrGFsmYR[item5.MasterGroupKey] = value;
			}
			value.Add(item5);
		}
		foreach (KeyValuePair<string, List<CircularColumnGroupModel>> item6 in hrtHrGFsmYR)
		{
			List<CircularColumnGroupModel> value2 = item6.Value;
			if (value2 == null || value2.Count == 0)
			{
				continue;
			}
			CircularColumnGroupModel circularColumnGroupModel = value2[0];
			circularColumnGroupModel.GroupCount = value2.Count;
			circularColumnGroupModel.Has3DRebar = value2.Any((CircularColumnGroupModel x) => x.Has3DRebar);
			circularColumnGroupModel.GroupedColumnChains = value2.Select((CircularColumnGroupModel x) => x.Stories.Select((CircularColumnStory s) => s.ColumnElement).ToList()).ToList();
			circularColumnGroupModel.IoKnhfyJn4l();
			ColumnModels.Add(circularColumnGroupModel);
		}
		BkjHQMNC223("ColumnGroupCountText");
		ICollectionView filteredColumnModels2 = FilteredColumnModels;
		if (filteredColumnModels2 != null)
		{
			filteredColumnModels2.Refresh();
		}
		if (!ColumnModels.Any())
		{
			SelectedColumnModel = new CircularColumnGroupModel();
		}
		else
		{
			SelectedColumnModel = ColumnModels[0];
		}
	}

	private static string mciHQ6qtZf4(CircularColumnGroupModel circularColumnGroupModel_2)
	{
		object obj;
		if (circularColumnGroupModel_2 == null)
		{
			obj = null;
		}
		else
		{
			obj = circularColumnGroupModel_2.HostMark;
			if (obj != null)
			{
				goto IL_000b;
			}
		}
		obj = "C1";
		goto IL_000b;
		IL_000b:
		string text = ((string)obj).Trim().ToUpperInvariant();
		if (circularColumnGroupModel_2?.Stories == null || circularColumnGroupModel_2.Stories.Count == 0)
		{
			return text + "|0|";
		}
		string value = string.Join(",", circularColumnGroupModel_2.Stories.Select((CircularColumnStory s) => $"{Math.Round(s.Diameter):0}"));
		return $"{text}|{circularColumnGroupModel_2.Stories.Count}|{value}";
	}

	private void UpdateCanvas()
	{
		sRLHrvnL1GT?.IoKnhfyJn4l();
		pyJH6T1Stkf(bool_13: false);
	}

	private void RXXHQr6bZtV()
	{
		double double_ = 420.0;
		double num = 0.0;
		foreach (CircularColumnStory story in sRLHrvnL1GT.Stories)
		{
			num += story.Height;
		}
		double val = (sRLHrvnL1GT.Stories.Any() ? sRLHrvnL1GT.Stories.Max((CircularColumnStory s) => s.Diameter) : 500.0);
		double num2 = 200.0;
		double val2 = 600.0 / Math.Max(num, 1000.0);
		double val3 = num2 / Math.Max(val, 300.0);
		double num3 = Math.Min(val2, val3);
		if (!(num3 <= 0.1))
		{
			num3 = 0.1;
		}
		if (!(num3 >= 0.02))
		{
			num3 = 0.02;
		}
		double val4 = num * num3 + 150.0;
		CanvasHeight = Math.Max(val4, 600.0);
		CanvasWidth = 760.0;
		double num4 = CanvasHeight - 100.0;
		double num5 = num4;
		foreach (CircularColumnStory story2 in sRLHrvnL1GT.Stories)
		{
			story2.DrawY = num5;
			story2.DrawHeight = story2.Height * num3;
			story2.DrawSectionY = story2.DrawY - story2.DrawHeight / 2.0;
			num5 -= story2.DrawHeight;
		}
		for (int num6 = 1; num6 < sRLHrvnL1GT.Stories.Count; num6++)
		{
			double drawSectionY = sRLHrvnL1GT.Stories[num6 - 1].DrawSectionY;
			if (!(drawSectionY - sRLHrvnL1GT.Stories[num6].DrawSectionY >= 155.0))
			{
				sRLHrvnL1GT.Stories[num6].DrawSectionY = drawSectionY - 155.0;
			}
		}
		KDRHQXQKFIm(double_, num3, num4);
		NudHQfiN4pq(double_, num3);
		JDeHQIBrJGm(double_, num3);
		DrawSection(pI9HXcrfFM3);
	}

	private void KDRHQXQKFIm(double double_8, double double_9, double double_10)
	{
		double num = double_10;
		double num2 = (sRLHrvnL1GT.Stories.Any() ? sRLHrvnL1GT.Stories.Max((CircularColumnStory s) => s.Diameter) : 500.0);
		double num3 = num2 * double_9 / 2.0;
		double num4 = 120.0 / Math.Max(num2, 1.0);
		string stroke = "#90A4AE";
		string fill = "#37474F";
		string string_ = "#4FC3F7";
		int yLhZm1PNLJP;
		for (yLhZm1PNLJP = 0; yLhZm1PNLJP < sRLHrvnL1GT.Stories.Count; yLhZm1PNLJP++)
		{
			CircularColumnStory circularColumnStory2 = sRLHrvnL1GT.Stories[yLhZm1PNLJP];
			double drawHeight = circularColumnStory2.DrawHeight;
			_ = circularColumnStory2.Diameter * double_9 / 2.0;
			double num5 = circularColumnStory2.Diameter * double_9;
			double num6 = num5 / 2.0;
			if (yLhZm1PNLJP == 0 && sRLHrvnL1GT.MainRebarList.Any((CircularColumnMainRebarItem circularColumnMainRebarItem) => circularColumnMainRebarItem.IsDowel))
			{
				double num7 = sRLHrvnL1GT.FoundationHeight * double_9;
				double num8 = num7 + 50.0 * double_9;
				double num9 = num5 + 800.0 * double_9;
				CanvasShapes.Add(new PreviewShapeItem
				{
					Points = FormattableString.Invariant($"{double_8 - num9 / 2.0},{num} {double_8 + num9 / 2.0},{num} {double_8 + num9 / 2.0},{num + num8} {double_8 - num9 / 2.0},{num + num8}"),
					Fill = "#2D2D30",
					Stroke = "#78909C",
					Thickness = 1.0
				});
				double num10 = double_8 - num9 / 2.0 - 25.0;
				MKLHQW5lWqO(CanvasLines, CanvasTexts, num10, num, num10, num + num7, "", "#4FC3F7", bool_13: true);
				FoundationHeightTextBoxX = num10;
				FoundationHeightTextBoxY = num + num7 / 2.0;
				IsFoundationHeightTextBoxVisible = true;
			}
			double num11 = double_8 - num6;
			double num12 = double_8 + num6;
			CanvasShapes.Add(new PreviewShapeItem
			{
				Points = FormattableString.Invariant($"{num11},{num} {num12},{num} {num12},{num - drawHeight} {num11},{num - drawHeight}"),
				Stroke = stroke,
				Thickness = 2.0,
				Fill = "#252526"
			});
			double num13 = sRLHrvnL1GT.MainRebarList.FirstOrDefault((CircularColumnMainRebarItem m) => m.StoryIndex == yLhZm1PNLJP)?.BeamDepth ?? circularColumnStory2.BeamDepthTop;
			if (!(num13 <= 0.0))
			{
				double num14 = num13 * double_9;
				double num15 = num5 + 600.0 * double_9;
				double num16 = double_8 - num15 / 2.0;
				double num17 = num - drawHeight;
				CanvasShapes.Add(new PreviewShapeItem
				{
					Points = FormattableString.Invariant($"{num16},{num17} {num16 + num15},{num17} {num16 + num15},{num17 + num14} {num16},{num17 + num14}"),
					Stroke = "#78909C",
					Thickness = 1.0,
					Fill = fill
				});
			}
			if (!sRLHrvnL1GT.StirrupList[yLhZm1PNLJP].IsUniform)
			{
				double num18 = ((sRLHrvnL1GT.SupportZoneDivisor <= 0.0) ? 4.0 : sRLHrvnL1GT.SupportZoneDivisor);
				double num19 = sRLHrvnL1GT.StirrupOffset * double_9;
				double num20 = (circularColumnStory2.Height - num13 - 2.0 * sRLHrvnL1GT.StirrupOffset) * double_9;
				if (!(num20 >= 0.0))
				{
					num20 = 0.0;
				}
				double num21 = num20 / num18;
				double num22 = num - drawHeight;
				double num23 = num22 + num13 * double_9;
				double num24 = num - num19 - num21;
				double num25 = num23 + num19 + num21;
				if (!(num24 <= num22) && num24 < num)
				{
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num11,
						Y1 = num24,
						X2 = num12,
						Y2 = num24,
						Stroke = "#78909C",
						Thickness = 1.0,
						StrokeDashArray = "2 2"
					});
				}
				if (num25 > num22 && num25 < num && num25 < num24)
				{
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num11,
						Y1 = num25,
						X2 = num12,
						Y2 = num25,
						Stroke = "#78909C",
						Thickness = 1.0,
						StrokeDashArray = "2 2"
					});
				}
			}
			double num26 = num - drawHeight;
			double num27 = double_8 - num3 - 135.0;
			double x = double_8 + num3 + 50.0;
			CanvasLines.Add(new PreviewLineItem
			{
				X1 = num27,
				Y1 = num26,
				X2 = x,
				Y2 = num26,
				Stroke = "Gray",
				Thickness = 1.0,
				StrokeDashArray = "5 2"
			});
			CanvasTexts.Add(new PreviewTextItem
			{
				X = num27,
				Y = num26 - 16.0,
				Text = circularColumnStory2.LevelName,
				Color = "#B0BEC5",
				FontSize = 10.0,
				FontWeight = "Bold"
			});
			double num28 = double_8 - num3 - 55.0;
			double num29 = double_8 - num3 - 90.0;
			MKLHQW5lWqO(CanvasLines, CanvasTexts, num29, num, num29, num - drawHeight, $"{circularColumnStory2.Height:F0}", string_, bool_13: true);
			double num30 = num13 * double_9;
			if (num13 > 0.0)
			{
				double num31 = num - drawHeight + num30;
				double value = circularColumnStory2.Height - num13;
				MKLHQW5lWqO(CanvasLines, CanvasTexts, num28, num31, num28, num, $"{value:F0}", string_, bool_13: true);
				MKLHQW5lWqO(CanvasLines, CanvasTexts, num28, num - drawHeight, num28, num31, $"{num13:F0}", string_, bool_13: true);
			}
			double num32 = double_8 - num3 - 225.0;
			fsHHQ09tX5l(yLhZm1PNLJP, num32, num4);
			double num33 = circularColumnStory2.Diameter * num4 / 2.0;
			double y = circularColumnStory2.DrawY - circularColumnStory2.DrawHeight / 2.0;
			CanvasLines.Add(new PreviewLineItem
			{
				X1 = num32 + num33 + 8.0,
				Y1 = circularColumnStory2.DrawSectionY,
				X2 = num11 - 5.0,
				Y2 = y,
				Stroke = "#78909C",
				Thickness = 1.0,
				StrokeDashArray = "2 2"
			});
			num -= drawHeight;
		}
	}

	private void fsHHQ09tX5l(int int_2, double double_8, double double_9)
	{
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		if (int_2 < 0 || int_2 >= sRLHrvnL1GT.Stories.Count)
		{
			return;
		}
		CircularColumnStory circularColumnStory2 = sRLHrvnL1GT.Stories[int_2];
		CircularColumnMainRebarItem circularColumnMainRebarItem = sRLHrvnL1GT.MainRebarList.ElementAtOrDefault(int_2);
		CircularColumnStirrupItem circularColumnStirrupItem2 = sRLHrvnL1GT.StirrupList.ElementAtOrDefault(int_2);
		if (circularColumnMainRebarItem == null)
		{
			return;
		}
		double drawSectionY = circularColumnStory2.DrawSectionY;
		double num = circularColumnStory2.Diameter * double_9 / 2.0;
		double num2 = ((!(circularColumnMainRebarItem.Cover <= 0.0)) ? circularColumnMainRebarItem.Cover : sRLHrvnL1GT.Cover);
		double num3 = JriHQ2ldC1B(circularColumnMainRebarItem.Diameter, 20.0);
		double num4 = ((circularColumnStirrupItem2 != null) ? JriHQ2ldC1B(circularColumnStirrupItem2.Diameter, 6.0) : 6.0);
		double num5 = Math.Max(0.0, (circularColumnStory2.Diameter / 2.0 - num2 - num4 / 2.0) * double_9);
		double num6 = Math.Max(0.0, (circularColumnStory2.Diameter / 2.0 - num2 - num4 - num3 / 2.0) * double_9);
		CanvasTexts.Add(new PreviewTextItem
		{
			X = double_8 - 38.0,
			Y = drawSectionY - num - 20.0,
			Text = ((int_2 != 0) ? ("MCN " + circularColumnStory2.LevelName) : "MCN MÓNG"),
			Color = "#B0BEC5",
			FontSize = 10.0,
			FontWeight = "Bold"
		});
		CanvasShapes.Add(new PreviewShapeItem
		{
			Points = nf7HQSv2E7I(double_8, drawSectionY, num, 48),
			Stroke = "#81C784",
			Thickness = 1.5,
			Fill = "#252526"
		});
		if (!(num5 <= 0.0))
		{
			CanvasShapes.Add(new PreviewShapeItem
			{
				Points = nf7HQSv2E7I(double_8, drawSectionY, num5, 48),
				Stroke = "#4FC3F7",
				Thickness = ((!sRLHrvnL1GT.UseSpiralStirrups) ? 1.0 : 1.5),
				Fill = "Transparent"
			});
		}
		List<Point> list = new List<Point>();
		int num7 = Math.Max(0, circularColumnMainRebarItem.TotalQuantity);
		double num8 = ((num7 <= 0) ? 0.0 : (Math.PI * 2.0 / (double)num7));
		double num9 = -Math.PI / 2.0;
		double double_10 = Math.Max(3.0, num3 * double_9 / 2.0);
		for (int i = 0; i < num7; i++)
		{
			double num10 = num9 + (double)i * num8;
			double num11 = double_8 + num6 * Math.Cos(num10);
			double num12 = drawSectionY + num6 * Math.Sin(num10);
			list.Add(new Point(num11, num12));
			CanvasShapes.Add(new PreviewShapeItem
			{
				Points = nf7HQSv2E7I(num11, num12, double_10, 12),
				Stroke = "#FF5252",
				Thickness = 1.0,
				Fill = "#FF5252"
			});
		}
		CircularColumnLinkStirrupItem npQclOnw7dBsywanZL98 = sRLHrvnL1GT.StructuralStirrupList.ElementAtOrDefault(int_2);
		if (npQclOnw7dBsywanZL98 == null)
		{
			return;
		}
		foreach (var definedPair in npQclOnw7dBsywanZL98.DefinedPairs)
		{
			if (definedPair.Item1 >= 0 && definedPair.Item2 >= 0 && definedPair.Item1 < list.Count && definedPair.Item2 < list.Count)
			{
				Point val = list[definedPair.Item1];
				Point val2 = list[definedPair.Item2];
				CanvasLines.Add(new PreviewLineItem
				{
					X1 = val.X,
					Y1 = val.Y,
					X2 = val2.X,
					Y2 = val2.Y,
					Stroke = "#FFD54F",
					Thickness = 1.0,
					StrokeDashArray = "2 2"
				});
			}
		}
	}

	private static double JriHQ2ldC1B(string string_12, double double_8)
	{
		if (string.IsNullOrWhiteSpace(string_12))
		{
			return double_8;
		}
		if (double.TryParse(string_12.Replace("D", "").Replace("d", "").Trim(), out var result))
		{
			return result;
		}
		return double_8;
	}

	private void NudHQfiN4pq(double double_8, double double_9)
	{
		string text = "#FF5252";
		string text2 = "#FFA726";
		double num = ((!sRLHrvnL1GT.Stories.Any()) ? 500.0 : sRLHrvnL1GT.Stories.Max((CircularColumnStory s) => s.Diameter)) * double_9 / 2.0;
		double num2 = double_8 + num + 70.0;
		IsTopAnchorTextBoxVisible = false;
		IsDowelBendTextBoxVisible = false;
		int lYwZmg24jU3;
		for (lYwZmg24jU3 = 0; lYwZmg24jU3 < sRLHrvnL1GT.Stories.Count; lYwZmg24jU3++)
		{
			CircularColumnStory circularColumnStory2 = sRLHrvnL1GT.Stories[lYwZmg24jU3];
			CircularColumnMainRebarItem circularColumnMainRebarItem = sRLHrvnL1GT.MainRebarList[lYwZmg24jU3];
			double drawY = circularColumnStory2.DrawY;
			double drawHeight = circularColumnStory2.DrawHeight;
			double num3 = drawY - drawHeight;
			double num4 = circularColumnMainRebarItem.Cover * double_9;
			double num5 = 8.0 * double_9;
			CircularColumnStirrupItem circularColumnStirrupItem2 = sRLHrvnL1GT.StirrupList.FirstOrDefault((CircularColumnStirrupItem s) => s.StoryIndex == lYwZmg24jU3);
			if (circularColumnStirrupItem2 != null && double.TryParse(circularColumnStirrupItem2.Diameter.Replace("D", "").Replace("d", ""), out var result))
			{
				num5 = result * double_9;
			}
			double num6 = 20.0;
			if (double.TryParse(circularColumnMainRebarItem.Diameter.Replace("D", "").Replace("d", ""), out var result2))
			{
				num6 = result2;
			}
			double num7 = num6 * double_9;
			double num8 = circularColumnStory2.Diameter / 2.0 * double_9 - num4 - num5 - num7 / 2.0;
			double num9 = 0.0;
			double num10 = num6;
			double num11 = num8;
			if (lYwZmg24jU3 < sRLHrvnL1GT.Stories.Count - 1)
			{
				CircularColumnStory circularColumnStory3 = sRLHrvnL1GT.Stories[lYwZmg24jU3 + 1];
				CircularColumnMainRebarItem circularColumnMainRebarItem2 = sRLHrvnL1GT.MainRebarList[lYwZmg24jU3 + 1];
				if (double.TryParse(circularColumnMainRebarItem2.Diameter.Replace("D", "").Replace("d", ""), out var result3))
				{
					num10 = result3;
				}
				num9 = num10 * sRLHrvnL1GT.LapLengthMultiplier * double_9;
				double num12 = circularColumnMainRebarItem2.Cover * double_9;
				double num13 = 8.0 * double_9;
				CircularColumnStirrupItem circularColumnStirrupItem3 = sRLHrvnL1GT.StirrupList.FirstOrDefault((CircularColumnStirrupItem s) => s.StoryIndex == lYwZmg24jU3 + 1);
				if (circularColumnStirrupItem3 != null && double.TryParse(circularColumnStirrupItem3.Diameter.Replace("D", "").Replace("d", ""), out var result4))
				{
					num13 = result4 * double_9;
				}
				num11 = circularColumnStory3.Diameter / 2.0 * double_9 - num12 - num13 - num10 * double_9 / 2.0;
			}
			double num14 = sRLHrvnL1GT.FoundationHeight * double_9;
			double num15 = sRLHrvnL1GT.DowelHorizontalBend * double_9;
			for (int num16 = 0; num16 < 2; num16++)
			{
				for (int num17 = 0; num17 < 2; num17++)
				{
					double num18 = 0.0;
					double num19 = 0.0;
					if (num16 == 0)
					{
						num18 = ((num17 == 0) ? (double_8 - num8) : (double_8 + num8));
						num19 = ((num17 != 0) ? (double_8 + num11) : (double_8 - num11));
					}
					else
					{
						num18 = num2 + (double)(num17 * 50);
						num19 = num18;
					}
					double num20 = 0.0;
					double num21 = 0.0;
					bool flag = lYwZmg24jU3 > 0 && Math.Abs(sRLHrvnL1GT.Stories[lYwZmg24jU3 - 1].Diameter - circularColumnStory2.Diameter) / 2.0 >= sRLHrvnL1GT.SectionOffsetThreshold;
					if (sRLHrvnL1GT.EnableSoleSplicing && num17 == 1)
					{
						double num22;
						if (flag)
						{
							num22 = 100.0;
						}
						else
						{
							num22 = (sRLHrvnL1GT.UseSpliceGapAuto ? (10.0 * num6) : sRLHrvnL1GT.SpliceGap);
						}
						num20 = (num6 * sRLHrvnL1GT.LapLengthMultiplier + num22) * double_9;
						if (lYwZmg24jU3 < sRLHrvnL1GT.Stories.Count - 1)
						{
							double num23 = (sRLHrvnL1GT.UseSpliceGapAuto ? (10.0 * num10) : sRLHrvnL1GT.SpliceGap);
							num21 = (num10 * sRLHrvnL1GT.LapLengthMultiplier + num23) * double_9;
						}
					}
					double num24 = drawY;
					if (lYwZmg24jU3 > 0 && sRLHrvnL1GT.EnableSoleSplicing && num17 == 1)
					{
						num24 = drawY - num20;
					}
					double num25 = num3;
					double num26 = num9;
					if (lYwZmg24jU3 == sRLHrvnL1GT.Stories.Count - 1)
					{
						num26 = 0.0;
					}
					string stroke = text;
					if (lYwZmg24jU3 == 0 && circularColumnMainRebarItem.IsDowel && sRLHrvnL1GT.SeparateFoundationDowels)
					{
						stroke = text2;
					}
					if (lYwZmg24jU3 != 0 || !circularColumnMainRebarItem.IsDowel)
					{
						num24 = drawY;
						if (sRLHrvnL1GT.EnableSoleSplicing && num17 == 1)
						{
							num24 = drawY - num20;
						}
						num25 = ((lYwZmg24jU3 >= sRLHrvnL1GT.Stories.Count - 1) ? num3 : (num3 - num21 - num26));
					}
					else
					{
						double num27 = sRLHrvnL1GT.LapLengthMultiplier * num6 * double_9;
						if (sRLHrvnL1GT.SeparateFoundationDowels)
						{
							double num28 = drawY + num14;
							double y = drawY - num27;
							if (sRLHrvnL1GT.EnableSoleSplicing && num17 == 1)
							{
								y = drawY - num20 - num27;
							}
							double num29 = ((num17 == 0) ? 1 : (-1));
							if (num16 == 1)
							{
								num29 = ((num17 != 0) ? 1 : (-1));
							}
							if (sRLHrvnL1GT.ReverseFoundationDowelBend)
							{
								num29 = 0.0 - num29;
							}
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num18,
								Y1 = num28,
								X2 = num18 + num15 * num29,
								Y2 = num28,
								Stroke = text2,
								Thickness = 2.0
							});
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num18,
								Y1 = num28,
								X2 = num18,
								Y2 = y,
								Stroke = text2,
								Thickness = 2.0
							});
							num24 = drawY;
							if (sRLHrvnL1GT.EnableSoleSplicing && num17 == 1)
							{
								num24 = drawY - num20;
							}
							num25 = ((lYwZmg24jU3 >= sRLHrvnL1GT.Stories.Count - 1) ? num3 : (num3 - num21 - num26));
							if (num16 == 1 && num17 == 1)
							{
								double num30 = num28 + 12.0;
								double num31 = num18;
								double num32 = num18 + num15 * num29;
								MKLHQW5lWqO(CanvasLines, CanvasTexts, num31, num30, num32, num30, "", "#4FC3F7", bool_13: false);
								DowelBendTextBoxX = (num31 + num32) / 2.0;
								DowelBendTextBoxY = num30;
								IsDowelBendTextBoxVisible = true;
							}
						}
						else
						{
							num24 = drawY + num14;
							num25 = ((lYwZmg24jU3 >= sRLHrvnL1GT.Stories.Count - 1) ? num3 : (num3 - num21 - num26));
							double num33 = ((num17 == 0) ? 1 : (-1));
							if (num16 == 1)
							{
								num33 = ((num17 != 0) ? 1 : (-1));
							}
							if (sRLHrvnL1GT.ReverseFoundationDowelBend)
							{
								num33 = 0.0 - num33;
							}
							double num34 = num24;
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num18,
								Y1 = num24,
								X2 = num18 + num15 * num33,
								Y2 = num24,
								Stroke = stroke,
								Thickness = 2.0
							});
							if (num16 == 1 && num17 == 1)
							{
								double num35 = num34 + 12.0;
								double num36 = num18;
								double num37 = num18 + num15 * num33;
								MKLHQW5lWqO(CanvasLines, CanvasTexts, num36, num35, num37, num35, "", "#4FC3F7", bool_13: false);
								DowelBendTextBoxX = (num36 + num37) / 2.0;
								DowelBendTextBoxY = num35;
								IsDowelBendTextBoxVisible = true;
							}
						}
					}
					double num38 = num24;
					CircularColumnMainRebarItem circularColumnMainRebarItem3 = ((lYwZmg24jU3 <= 0) ? null : sRLHrvnL1GT.MainRebarList.FirstOrDefault((CircularColumnMainRebarItem m) => m.StoryIndex == lYwZmg24jU3 - 1));
					if (lYwZmg24jU3 > 0 && (sRLHrvnL1GT.EnableSpliceCrank | flag))
					{
						double num39 = num6;
						if (circularColumnMainRebarItem3 != null && double.TryParse(circularColumnMainRebarItem3.Diameter.Replace("D", "").Replace("d", ""), out var result5))
						{
							num39 = result5;
						}
						double num40 = sRLHrvnL1GT.SpliceCrankOffsetMultiplier * 0.5 * (num6 + num39);
						double num41 = num40 * sRLHrvnL1GT.SpliceCrankSlope;
						double num42 = num6 * sRLHrvnL1GT.LapLengthMultiplier;
						double num43 = ((num17 != 0) ? (-1.0) : 1.0);
						if (num16 == 1)
						{
							num43 = 1.0;
						}
						double num44 = num18 + num43 * num40 * double_9;
						double num45 = num24 - num42 * double_9;
						num38 = num45 - num41 * double_9;
						if (num38 <= num25)
						{
							num38 = num24;
						}
						else
						{
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num44,
								Y1 = num24,
								X2 = num44,
								Y2 = num45,
								Stroke = stroke,
								Thickness = 2.0
							});
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num44,
								Y1 = num45,
								X2 = num18,
								Y2 = num38,
								Stroke = stroke,
								Thickness = 2.0
							});
						}
					}
					bool flag2 = false;
					bool flag3 = false;
					if (lYwZmg24jU3 < sRLHrvnL1GT.Stories.Count - 1 && Math.Abs(num8 - num11) > 2.0)
					{
						flag2 = true;
						if (Math.Abs(circularColumnStory2.Diameter - sRLHrvnL1GT.Stories[lYwZmg24jU3 + 1].Diameter) / 2.0 >= sRLHrvnL1GT.SectionOffsetThreshold)
						{
							flag3 = true;
						}
					}
					if (flag2)
					{
						double num46 = 0.0;
						if (flag3)
						{
							num46 = 0.0;
						}
						else
						{
							num46 = ((!(Math.Abs(circularColumnStory2.Diameter - sRLHrvnL1GT.Stories[lYwZmg24jU3 + 1].Diameter) / 2.0 <= 2.0)) ? (Math.Abs(num8 - num11) / double_9) : num6);
						}
						double num47 = num46 * double_9;
						double num48 = sRLHrvnL1GT.SpliceCrankSlope * num46 * double_9;
						double num49 = num3;
						double num50 = num49 + num48;
						if (!(num49 >= num25))
						{
							num49 = num25;
						}
						if (!(num50 <= num24))
						{
							num50 = num24;
						}
						if (!flag3)
						{
							double num51 = ((num17 == 0) ? 1 : (-1));
							if (num16 == 1)
							{
								num51 = 1.0;
							}
							double num52 = num18 + num47 * num51;
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num18,
								Y1 = num38,
								X2 = num18,
								Y2 = num50,
								Stroke = stroke,
								Thickness = 2.0
							});
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num18,
								Y1 = num50,
								X2 = num52,
								Y2 = num49,
								Stroke = stroke,
								Thickness = 2.0
							});
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num52,
								Y1 = num49,
								X2 = num52,
								Y2 = num25,
								Stroke = stroke,
								Thickness = 2.0
							});
						}
						else
						{
							double num53 = sRLHrvnL1GT.CutRebarBendMultiplier * num6 * double_9;
							double num54 = ((num17 == 0) ? 1 : (-1));
							if (num16 == 1)
							{
								num54 = ((num17 != 0) ? 1 : (-1));
							}
							double num55 = num3 + num4;
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num18,
								Y1 = num38,
								X2 = num18,
								Y2 = num55,
								Stroke = stroke,
								Thickness = 2.0
							});
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num18,
								Y1 = num55,
								X2 = num18 + num53 * num54,
								Y2 = num55,
								Stroke = stroke,
								Thickness = 2.0
							});
							double num56 = num10 * sRLHrvnL1GT.LapLengthMultiplier * double_9;
							double num57 = 100.0 * double_9;
							bool flag4 = sRLHrvnL1GT.EnableSoleSplicing && num17 == 1;
							double num58 = num3 + num56;
							double num59 = (flag4 ? (num3 - (2.0 * num56 + num57)) : (num3 - num56));
							double num60 = ((num16 != 0) ? num18 : num19);
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num60,
								Y1 = num58,
								X2 = num60,
								Y2 = num59,
								Stroke = "#B0BEC5",
								Thickness = 2.5
							});
							if (num16 == 1)
							{
								string text3 = (flag4 ? $"{sRLHrvnL1GT.LapLengthMultiplier:F0}d+{sRLHrvnL1GT.LapLengthMultiplier:F0}d+100+{sRLHrvnL1GT.LapLengthMultiplier:F0}d" : $"{sRLHrvnL1GT.LapLengthMultiplier:F0}d+{sRLHrvnL1GT.LapLengthMultiplier:F0}d");
								CanvasTexts.Add(new PreviewTextItem
								{
									X = num60 + 8.0,
									Y = (num58 + num59) / 2.0,
									Text = text3,
									Color = "#B0BEC5",
									FontSize = 9.0
								});
							}
						}
					}
					else
					{
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num18,
							Y1 = num38,
							X2 = num18,
							Y2 = num25,
							Stroke = stroke,
							Thickness = 2.0
						});
						if (lYwZmg24jU3 == sRLHrvnL1GT.Stories.Count - 1 && circularColumnMainRebarItem.HasTopAnchor)
						{
							double num61 = sRLHrvnL1GT.TopAnchorLength * double_9;
							double num62 = ((num17 == 0) ? 1 : (-1));
							if (num16 == 1)
							{
								num62 = ((num17 != 0) ? 1 : (-1));
							}
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num18,
								Y1 = num25,
								X2 = num18 + num61 * num62,
								Y2 = num25,
								Stroke = stroke,
								Thickness = 2.0
							});
							if (num16 == 1 && num17 == 1)
							{
								double num63 = num25 - 12.0;
								double num64 = num18;
								double num65 = num18 + num61 * num62;
								MKLHQW5lWqO(CanvasLines, CanvasTexts, num64, num63, num65, num63, "", "#4FC3F7", bool_13: false);
								TopAnchorTextBoxX = (num64 + num65) / 2.0;
								TopAnchorTextBoxY = num63;
								IsTopAnchorTextBoxVisible = true;
							}
						}
					}
					if (num16 == 1 && num26 > 0.0 && !flag3 && num17 == 1)
					{
						string string_ = "#4FC3F7";
						if (!sRLHrvnL1GT.EnableSoleSplicing)
						{
							MKLHQW5lWqO(CanvasLines, CanvasTexts, num18 + 25.0, num3, num18 + 25.0, num3 - num26, $"{num26 / double_9:F0}", string_, bool_13: true);
							continue;
						}
						MKLHQW5lWqO(CanvasLines, CanvasTexts, num18 + 25.0, num3, num18 + 25.0, num3 - num26, $"{num26 / double_9:F0}", string_, bool_13: true);
						double num66 = (sRLHrvnL1GT.UseSpliceGapAuto ? (10.0 * num6) : sRLHrvnL1GT.SpliceGap);
						double num67 = num66 * double_9;
						MKLHQW5lWqO(CanvasLines, CanvasTexts, num18 + 25.0, num3 - num26, num18 + 25.0, num3 - num26 - num67, $"{num66:F0}", string_, bool_13: true);
						MKLHQW5lWqO(CanvasLines, CanvasTexts, num18 + 25.0, num3 - num26 - num67, num18 + 25.0, num3 - 2.0 * num26 - num67, $"{num26 / double_9:F0}", string_, bool_13: true);
					}
				}
			}
		}
	}

	private void JDeHQIBrJGm(double double_8, double double_9)
	{
		double num = ((!sRLHrvnL1GT.Stories.Any()) ? 500.0 : sRLHrvnL1GT.Stories.Max((CircularColumnStory s) => s.Diameter)) * double_9 / 2.0;
		int RjaZmEuIewM;
		for (RjaZmEuIewM = 0; RjaZmEuIewM < sRLHrvnL1GT.Stories.Count; RjaZmEuIewM++)
		{
			CircularColumnStory circularColumnStory2 = sRLHrvnL1GT.Stories[RjaZmEuIewM];
			CircularColumnStirrupItem circularColumnStirrupItem2 = sRLHrvnL1GT.StirrupList[RjaZmEuIewM];
			double drawY = circularColumnStory2.DrawY;
			double num2 = circularColumnStory2.Diameter * double_9 / 2.0;
			CircularColumnMainRebarItem circularColumnMainRebarItem = sRLHrvnL1GT.MainRebarList.FirstOrDefault((CircularColumnMainRebarItem m) => m.StoryIndex == RjaZmEuIewM);
			double num3 = (circularColumnMainRebarItem?.Cover ?? sRLHrvnL1GT.Cover) * double_9;
			double num4 = 8.0 * double_9;
			if (double.TryParse(circularColumnStirrupItem2.Diameter.Replace("D", "").Replace("d", ""), out var result))
			{
				num4 = result * double_9;
			}
			double x = double_8 - num2 + num3 + num4 / 2.0;
			double x2 = double_8 + num2 - num3 - num4 / 2.0;
			double height = circularColumnStory2.Height;
			double num5 = circularColumnMainRebarItem?.BeamDepth ?? circularColumnStory2.BeamDepthTop;
			double num6 = height - num5;
			double num7 = num6 * double_9;
			double num8 = drawY - num7;
			double stirrupOffset = sRLHrvnL1GT.StirrupOffset;
			double num9 = stirrupOffset * double_9;
			double num10 = drawY - num9;
			double num11 = num8 + num9;
			if (!(num10 > num11))
			{
				continue;
			}
			List<Tuple<double, double, double, string>> list = new List<Tuple<double, double, double, string>>();
			double num12 = ((circularColumnStirrupItem2.SpacingSupport <= 0.0) ? 100.0 : circularColumnStirrupItem2.SpacingSupport);
			double num13 = ((circularColumnStirrupItem2.SpacingCenter <= 0.0) ? 200.0 : circularColumnStirrupItem2.SpacingCenter);
			double num14 = num6 - 2.0 * stirrupOffset;
			double num15 = ((sRLHrvnL1GT.SupportZoneDivisor <= 0.0) ? 4.0 : sRLHrvnL1GT.SupportZoneDivisor);
			double num16 = num14 / num15;
			if (sRLHrvnL1GT.StirrupZoneRounding > 0)
			{
				double num17 = sRLHrvnL1GT.StirrupZoneRounding;
				num16 = Math.Ceiling(num16 / num17) * num17;
			}
			num16 = Math.Min(num16, num14);
			double num18 = num16 * double_9;
			if (!circularColumnStirrupItem2.IsUniform)
			{
				if (circularColumnStirrupItem2.IsTwoZone)
				{
					double num19 = num10 - num18;
					if (num19 < num11)
					{
						num19 = num11;
					}
					if (!(num19 <= num10))
					{
						num19 = num10;
					}
					list.Add(new Tuple<double, double, double, string>(num10, num19, num12, $"@{num12:F0}"));
					list.Add(new Tuple<double, double, double, string>(num19, num11, num13, $"@{num13:F0}"));
				}
				else
				{
					double val = num10 - num18;
					double val2 = num11 + num18;
					double num20 = Math.Min(num10, Math.Max(num11, val));
					double num21 = Math.Min(num10, Math.Max(num11, val2));
					list.Add(new Tuple<double, double, double, string>(num10, num20, num12, $"@{num12:F0}"));
					list.Add(new Tuple<double, double, double, string>(num20, num21, num13, $"@{num13:F0}"));
					list.Add(new Tuple<double, double, double, string>(num21, num11, num12, $"@{num12:F0}"));
				}
			}
			else
			{
				list.Add(new Tuple<double, double, double, string>(num10, num11, num12, $"@{num12:F0}"));
			}
			foreach (Tuple<double, double, double, string> item5 in list)
			{
				double item = item5.Item1;
				double item2 = item5.Item2;
				double item3 = item5.Item3;
				string item4 = item5.Item4;
				double num22 = double_8 - num - 20.0;
				string string_ = "a" + item4.Replace("@", "");
				MKLHQW5lWqO(CanvasLines, CanvasTexts, num22, item, num22, item2, string_, "#4FC3F7", bool_13: true);
				double num23 = item3 * double_9;
				if (!(num23 >= 5.0))
				{
					num23 = 5.0;
				}
				double num24 = item;
				for (num24 -= num23; num24 > item2; num24 -= num23)
				{
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = x,
						Y1 = num24,
						X2 = x2,
						Y2 = num24,
						Stroke = "#00E5FF",
						Thickness = 1.0
					});
				}
			}
			if (sRLHrvnL1GT.EnableBeamJointStirrups && num5 > 100.0)
			{
				double num25 = circularColumnStory2.DrawY - circularColumnStory2.DrawHeight;
				double num26 = num25 + 50.0 * double_9;
				double num27 = num25 + (num5 - 50.0) * double_9;
				double num28 = Math.Max(5.0, num12 * double_9);
				MKLHQW5lWqO(CanvasLines, CanvasTexts, double_8 - num - 20.0, num26, double_8 - num - 20.0, num27, $"a{num12:F0}", "#4FC3F7", bool_13: true);
				for (double num29 = num26; num29 <= num27 + 0.1; num29 += num28)
				{
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = x,
						Y1 = num29,
						X2 = x2,
						Y2 = num29,
						Stroke = "#FFD54F",
						Thickness = 1.2
					});
				}
			}
		}
	}

	private void DrawSection(int storyIndex)
	{
		pI9HXcrfFM3 = storyIndex;
		pyJH6T1Stkf(bool_13: false);
	}

	private void NHHHQyL5qp1(int int_2)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		SectionLines.Clear();
		SectionTexts.Clear();
		SectionShapes.Clear();
		fmHHXTQiJAu.Clear();
		if (int_2 < 0 || int_2 >= sRLHrvnL1GT.Stories.Count)
		{
			return;
		}
		CircularColumnStory circularColumnStory2 = sRLHrvnL1GT.Stories[int_2];
		CircularColumnMainRebarItem circularColumnMainRebarItem = sRLHrvnL1GT.MainRebarList[int_2];
		double diameter = circularColumnStory2.Diameter;
		double num = 300.0;
		double num2 = 300.0;
		double num3 = 400.0 / Math.Max(diameter, 1.0);
		double num4 = diameter / 2.0 * num3;
		string points = nf7HQSv2E7I(num, num2, num4, 64);
		SectionShapes.Add(new PreviewShapeItem
		{
			Points = points,
			Stroke = "Green",
			Thickness = 2.0,
			Fill = "Transparent"
		});
		SectionTexts.Add(new PreviewTextItem
		{
			X = 200.0,
			Y = num2 - num4 - 30.0,
			Text = $"Mặt cắt {circularColumnStory2.LevelName} (D={diameter:F0})",
			Color = "#B0BEC5",
			FontSize = 12.0,
			FontWeight = "Bold"
		});
		double num5 = circularColumnMainRebarItem.Cover * num3;
		double num6 = num4 - num5;
		if (!(num6 <= 0.0))
		{
			string points2 = nf7HQSv2E7I(num, num2, num6, 64);
			SectionShapes.Add(new PreviewShapeItem
			{
				Points = points2,
				Stroke = "Blue",
				Thickness = 2.0,
				Fill = "Transparent"
			});
		}
		int totalQuantity = circularColumnMainRebarItem.TotalQuantity;
		if (totalQuantity <= 0)
		{
			return;
		}
		double num7 = num6 - 10.0 * num3;
		double num8 = Math.PI * 2.0 / (double)totalQuantity;
		double num9 = -Math.PI / 2.0;
		for (int i = 0; i < totalQuantity; i++)
		{
			double num10 = num9 + (double)i * num8;
			double num11 = num + num7 * Math.Cos(num10);
			double num12 = num2 + num7 * Math.Sin(num10);
			fmHHXTQiJAu.Add(new Point(num11, num12));
			bool flag = SifHX36iaZq.Contains(i);
			string points3 = nf7HQSv2E7I(num11, num12, 8.0, 12);
			SectionShapes.Add(new PreviewShapeItem
			{
				Points = points3,
				Stroke = ((!flag) ? "Red" : "Orange"),
				Fill = (flag ? "Yellow" : "Red"),
				Thickness = ((!flag) ? 1 : 2)
			});
			if (IsStructuralTabSelected)
			{
				SectionTexts.Add(new PreviewTextItem
				{
					X = num11 + 6.0,
					Y = num12 - 6.0,
					Text = i.ToString(),
					Color = "DarkGreen",
					FontSize = 9.0
				});
			}
		}
		if (!IsStructuralTabSelected || int_2 >= sRLHrvnL1GT.StructuralStirrupList.Count)
		{
			return;
		}
		foreach (var definedPair in sRLHrvnL1GT.StructuralStirrupList[int_2].DefinedPairs)
		{
			if (definedPair.Item1 < fmHHXTQiJAu.Count && definedPair.Item2 < fmHHXTQiJAu.Count)
			{
				Point val = fmHHXTQiJAu[definedPair.Item1];
				Point val2 = fmHHXTQiJAu[definedPair.Item2];
				SectionLines.Add(new PreviewLineItem
				{
					X1 = val.X,
					Y1 = val.Y,
					X2 = val2.X,
					Y2 = val2.Y,
					Stroke = "Blue",
					Thickness = 2.0,
					StrokeDashArray = "3 2"
				});
			}
		}
	}

	private string nf7HQSv2E7I(double double_8, double double_9, double double_10, int int_2)
	{
		List<string> list = new List<string>();
		double num = Math.PI * 2.0 / (double)int_2;
		for (int i = 0; i < int_2; i++)
		{
			double num2 = (double)i * num;
			double num3 = double_8 + double_10 * Math.Cos(num2);
			double num4 = double_9 + double_10 * Math.Sin(num2);
			list.Add(FormattableString.Invariant($"{num3},{num4}"));
		}
		return string.Join(" ", list);
	}

	private void MKLHQW5lWqO(ObservableCollection<PreviewLineItem> observableCollection_20, ObservableCollection<PreviewTextItem> observableCollection_21, double double_8, double double_9, double double_10, double double_11, string string_12, string string_13, bool bool_13)
	{
		observableCollection_20.Add(new PreviewLineItem
		{
			X1 = double_8,
			Y1 = double_9,
			X2 = double_10,
			Y2 = double_11,
			Stroke = string_13,
			Thickness = 1.0
		});
		double num = 3.0;
		if (!bool_13)
		{
			observableCollection_20.Add(new PreviewLineItem
			{
				X1 = double_8,
				Y1 = double_9 - num,
				X2 = double_8,
				Y2 = double_9 + num,
				Stroke = string_13,
				Thickness = 1.0
			});
			observableCollection_20.Add(new PreviewLineItem
			{
				X1 = double_10,
				Y1 = double_11 - num,
				X2 = double_10,
				Y2 = double_11 + num,
				Stroke = string_13,
				Thickness = 1.0
			});
			observableCollection_21.Add(new PreviewTextItem
			{
				X = (double_8 + double_10) / 2.0 - (double)string_12.Length * 3.0,
				Y = double_9 - 15.0,
				Text = string_12,
				Color = string_13,
				FontSize = 10.0,
				Rotation = 0.0
			});
		}
		else
		{
			observableCollection_20.Add(new PreviewLineItem
			{
				X1 = double_8 - num,
				Y1 = double_9,
				X2 = double_8 + num,
				Y2 = double_9,
				Stroke = string_13,
				Thickness = 1.0
			});
			observableCollection_20.Add(new PreviewLineItem
			{
				X1 = double_10 - num,
				Y1 = double_11,
				X2 = double_10 + num,
				Y2 = double_11,
				Stroke = string_13,
				Thickness = 1.0
			});
			observableCollection_21.Add(new PreviewTextItem
			{
				X = double_8 - 15.0,
				Y = (double_9 + double_11) / 2.0 - (double)string_12.Length * 3.0,
				Text = string_12,
				Color = string_13,
				FontSize = 10.0,
				Rotation = -90.0
			});
		}
	}

	private void z6rHQ8vqpxm(object object_1)
	{
		if (SelectedMainRebar == null)
		{
			return;
		}
		StorySelectionWindow storySelectionWindow = new StorySelectionWindow(sRLHrvnL1GT.Stories.Select((CircularColumnStory s) => s.LevelName).ToList(), SelectedMainRebar.StoryName);
		if (storySelectionWindow.ShowDialog() != true)
		{
			return;
		}
		List<string> list = (from s in storySelectionWindow.Stories
			where s.IsSelected
			select s.Name).ToList();
		foreach (CircularColumnMainRebarItem mainRebar in sRLHrvnL1GT.MainRebarList)
		{
			if (list.Contains(mainRebar.StoryName))
			{
				mainRebar.Diameter = SelectedMainRebar.Diameter;
				mainRebar.TotalQuantity = SelectedMainRebar.TotalQuantity;
				mainRebar.IsDowel = SelectedMainRebar.IsDowel;
				mainRebar.HasTopAnchor = SelectedMainRebar.HasTopAnchor;
				mainRebar.Cover = SelectedMainRebar.Cover;
			}
		}
		UpdateCanvas();
	}

	private void DR7HQ5ELeaG(object object_1)
	{
		if (NhQHrDCqSVV != null)
		{
			NhQHrDCqSVV.Vm9CrEIT1og(CircularColumnExternalAction.PickIntersectingBeams);
			return;
		}
		Window window = object_1 as Window;
		window?.Hide();
		try
		{
			IList<Reference> list = new UIDocument(YuNHrRfybhe).Selection.PickObjects(ObjectType.Element, new niXAQoZm3EaHMq71necW(BuiltInCategory.OST_StructuralFraming), "Quét chọn các dầm giao với cột");
			if (list == null || list.Count <= 0)
			{
				return;
			}
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Reference item in list)
			{
				Element element = YuNHrRfybhe.GetElement(item);
				if (element == null)
				{
					continue;
				}
				double num = 0.0;
				if (YuNHrRfybhe.GetElement(element.GetTypeId()) is ElementType elementType)
				{
					Parameter parameter = elementType.LookupParameter("h");
					if (parameter == null)
					{
						parameter = elementType.LookupParameter("Height");
					}
					if (parameter == null)
					{
						parameter = elementType.LookupParameter("Depth");
					}
					if (parameter == null)
					{
						parameter = elementType.LookupParameter("Chiều cao");
					}
					if (parameter != null)
					{
						num = parameter.AsDouble() * 304.8;
					}
				}
				if (!(num > 0.0))
				{
					continue;
				}
				double num2 = 0.0;
				ElementId levelId = element.LevelId;
				if (levelId != ElementId.InvalidElementId)
				{
					if (YuNHrRfybhe.GetElement(levelId) is Level level)
					{
						num2 = level.Elevation * 304.8;
					}
				}
				else
				{
					BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (boundingBoxXYZ != null)
					{
						num2 = boundingBoxXYZ.Min.Z * 304.8;
					}
				}
				foreach (CircularColumnStory story in sRLHrvnL1GT.Stories)
				{
					if (Math.Abs(story.BasePoint.Z * 304.8 + story.Height - num2) < 500.0 && num > story.BeamDepthTop)
					{
						story.BeamDepthTop = num;
						LogHelper.Log($"[SelectBeam] Updated Story {story.LevelName} BeamDepth={num} from Beam {element.Id}");
						StringBuilder stringBuilder2 = stringBuilder;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(16, 2, stringBuilder2);
						handler.AppendLiteral("- Tầng ");
						handler.AppendFormatted(story.LevelName);
						handler.AppendLiteral(": Hb = ");
						handler.AppendFormatted(num, "F0");
						handler.AppendLiteral("mm");
						stringBuilder2.AppendLine(ref handler);
						flag = true;
					}
				}
			}
			if (!flag)
			{
				System.Windows.MessageBox.Show("Không tìm thấy dầm nào phù hợp với cao độ các tầng của cột.\nVui lòng kiểm tra lại cao độ level.", Strings.Common_Dialog_Notice);
				return;
			}
			UpdateCanvas();
			System.Windows.MessageBox.Show($"Đã cập nhật dầm cho các tầng:\n{stringBuilder}", Strings.Common_Dialog_Completed);
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			System.Windows.MessageBox.Show(Strings.Common_Msg_ErrorSelectBeam + ex2.Message);
		}
		finally
		{
			window?.ShowDialog();
		}
	}

	private void VnOHQu4huE3(object object_1)
	{
		if (SelectedStirrup == null)
		{
			return;
		}
		StorySelectionWindow storySelectionWindow = new StorySelectionWindow(sRLHrvnL1GT.Stories.Select((CircularColumnStory s) => s.LevelName).ToList(), SelectedStirrup.StoryName);
		if (storySelectionWindow.ShowDialog() != true)
		{
			return;
		}
		List<string> list = (from s in storySelectionWindow.Stories
			where s.IsSelected
			select s.Name).ToList();
		foreach (CircularColumnStirrupItem stirrup in sRLHrvnL1GT.StirrupList)
		{
			if (list.Contains(stirrup.StoryName))
			{
				stirrup.Shape = SelectedStirrup.Shape;
				stirrup.Diameter = SelectedStirrup.Diameter;
				stirrup.Hook = SelectedStirrup.Hook;
				stirrup.SpacingSupport = SelectedStirrup.SpacingSupport;
				stirrup.SpacingCenter = SelectedStirrup.SpacingCenter;
				stirrup.IsUniform = SelectedStirrup.IsUniform;
				stirrup.IsTwoZone = SelectedStirrup.IsTwoZone;
				stirrup.IsThreeZone = SelectedStirrup.IsThreeZone;
			}
		}
		UpdateCanvas();
	}

	private void ExecuteApply(Window window)
	{
		if (NhQHrDCqSVV == null)
		{
			uXEHQ1m6cxo(YuNHrRfybhe, R8CHrJ5AvUP, window);
		}
		else
		{
			NhQHrDCqSVV.Vm9CrEIT1og(CircularColumnExternalAction.CreateRebar3D);
		}
	}

	public void uXEHQ1m6cxo(Document document_1, UIDocument uidocument_1, Window window_1 = null)
	{
		if (document_1 == null)
		{
			return;
		}
		YuNHrRfybhe = document_1;
		if (uidocument_1 != null)
		{
			R8CHrJ5AvUP = uidocument_1;
		}
		List<CircularColumnGroupModel> list;
		if (ApplyToAllGroups)
		{
			list = ColumnModels.Where((CircularColumnGroupModel x) => x != null && x.Stories != null && x.Stories.Count > 0).ToList();
		}
		else
		{
			list = ((SelectedColumnModel == null || SelectedColumnModel.Stories == null || SelectedColumnModel.Stories.Count <= 0) ? new List<CircularColumnGroupModel>() : new List<CircularColumnGroupModel> { SelectedColumnModel });
		}
		if (list.Count == 0)
		{
			StatusText = "Chưa có dữ liệu nhóm cột để vẽ thép 3D.";
			return;
		}
		using Transaction transaction = new Transaction(document_1, "HT: Ve Thep Cot Tron 3D");
		transaction.Start();
		try
		{
			QA6HXbnDrb9.Clear();
			int num = 0;
			foreach (CircularColumnGroupModel item in list)
			{
				kMmHQb7EtfP(item);
				knMHQvegedI(item);
				List<CircularColumnGroupModel> list2 = ((DrawRepresentativeOnly || string.IsNullOrEmpty(item.MasterGroupKey) || !hrtHrGFsmYR.TryGetValue(item.MasterGroupKey, out var value)) ? new List<CircularColumnGroupModel> { item } : value);
				int count = QA6HXbnDrb9.Count;
				foreach (CircularColumnGroupModel item2 in list2)
				{
					if (item2 != item)
					{
						item.xRVnhy4ALiA(item2);
						kMmHQb7EtfP(item2);
						knMHQvegedI(item2);
					}
					CreateReinforcement(item2);
					if (item2.GroupRebarPerColumn)
					{
						tEYHQg5yFjw((QA6HXbnDrb9.Count > 0) ? count : 0, item2.HostMark);
					}
					num++;
				}
				item.Has3DRebar = true;
				item.IoKnhfyJn4l();
				if (!string.IsNullOrWhiteSpace(ConfigFolderPath))
				{
					List<ElementId> ienumerable_ = (from r in QA6HXbnDrb9.Skip(count)
						where r?.IsValidObject ?? false
						select r.Id).ToList();
					CircularColumnConfigRepository.jRosLNSP2Ve(ConfigFolderPath, ehcHQT7EVRm(item), item.Stories?.Select((CircularColumnStory s) => s.ColumnElement), ienumerable_);
				}
			}
			KLgHQqmC3mx();
			transaction.Commit();
			StatusText = $"Đã tạo {QA6HXbnDrb9.Count} đối tượng thép 3D cho {num} vị trí cột tròn.";
			IW3H63YbKqE(bool_13: false);
			window_1?.Close();
		}
		catch (Exception ex)
		{
			transaction.RollBack();
			StatusText = "Lỗi vẽ thép 3D: " + ex.Message;
			System.Windows.MessageBox.Show("Lỗi khi tạo thép 3D Cột Tròn:\n" + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	public void XhDHQ7KdrU2(IList<Element> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count == 0 || Model == null)
		{
			return;
		}
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Element item in ilist_0)
		{
			if (item == null || !item.IsValidObject)
			{
				continue;
			}
			double num = 0.0;
			if (YuNHrRfybhe.GetElement(item.GetTypeId()) is ElementType elementType)
			{
				Parameter parameter = elementType.LookupParameter("h") ?? elementType.LookupParameter("Height") ?? elementType.LookupParameter("Depth") ?? elementType.LookupParameter("Chiều cao");
				if (parameter != null)
				{
					num = parameter.AsDouble() * 304.8;
				}
			}
			if (num <= 0.0)
			{
				continue;
			}
			double num2 = 0.0;
			ElementId levelId = item.LevelId;
			if (!(levelId != ElementId.InvalidElementId))
			{
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((Autodesk.Revit.DB.View)null);
				if (boundingBoxXYZ != null)
				{
					num2 = boundingBoxXYZ.Min.Z * 304.8;
				}
			}
			else if (YuNHrRfybhe.GetElement(levelId) is Level level)
			{
				num2 = level.Elevation * 304.8;
			}
			foreach (CircularColumnStory story in Model.Stories)
			{
				if (Math.Abs(story.BasePoint.Z * 304.8 + story.Height - num2) < 500.0 && num > story.BeamDepthTop)
				{
					story.BeamDepthTop = num;
					if (story.Index < Model.MainRebarList.Count)
					{
						Model.MainRebarList[story.Index].BeamDepth = num;
					}
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(16, 2, stringBuilder2);
					handler.AppendLiteral("- Tầng ");
					handler.AppendFormatted(story.LevelName);
					handler.AppendLiteral(": Hb = ");
					handler.AppendFormatted(num, "F0");
					handler.AppendLiteral("mm");
					stringBuilder2.AppendLine(ref handler);
					flag = true;
				}
			}
		}
		if (!flag)
		{
			StatusText = "Không tìm thấy dầm khớp cao độ tầng của cột đang chọn.";
			return;
		}
		Model.IoKnhfyJn4l();
		IW3H63YbKqE(bool_13: false);
		StatusText = "Đã cập nhật chiều cao dầm giao cột từ mô hình Revit.";
	}

	private void NHiHQOq0GZK(Rebar rebar_0)
	{
		if (rebar_0 == null)
		{
			return;
		}
		try
		{
			if (YuNHrRfybhe.ActiveView != null)
			{
				rebar_0.SetUnobscuredInView(YuNHrRfybhe.ActiveView, unobscured: true);
			}
			QA6HXbnDrb9.Add(rebar_0);
		}
		catch
		{
		}
	}

	private void KLgHQqmC3mx()
	{
		if (QA6HXbnDrb9.Count == 0 || YuNHrRfybhe.ActiveView == null)
		{
			return;
		}
		try
		{
			IEnumerable<IGrouping<string, Rebar>> enumerable = QA6HXbnDrb9.GroupBy((Rebar rebar_0) =>
			{
				try
				{
					ElementId typeId = rebar_0.GetTypeId();
					RebarBarType obj = YuNHrRfybhe.GetElement(typeId) as RebarBarType;
					object obj2;
					if (obj == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = obj.Name;
						if (obj2 != null)
						{
							goto IL_002f;
						}
					}
					obj2 = "Unknown";
					goto IL_002f;
					IL_002f:
					return (string)obj2;
				}
				catch
				{
					return "Unknown";
				}
			});
			Random random = new Random();
			foreach (IGrouping<string, Rebar> item in enumerable)
			{
				if (string.IsNullOrEmpty(item.Key))
				{
					continue;
				}
				Color color = new Color((byte)random.Next(50, 255), (byte)random.Next(50, 255), (byte)random.Next(50, 255));
				OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
				overrideGraphicSettings.SetProjectionLineColor(color);
				overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
				FillPatternElement fillPatternElement = new FilteredElementCollector(YuNHrRfybhe).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement x) => x.GetFillPattern().IsSolidFill);
				if (fillPatternElement != null)
				{
					overrideGraphicSettings.SetSurfaceForegroundPatternId(fillPatternElement.Id);
					overrideGraphicSettings.SetCutForegroundPatternId(fillPatternElement.Id);
					overrideGraphicSettings.SetCutForegroundPatternColor(color);
				}
				foreach (Rebar item2 in item)
				{
					YuNHrRfybhe.ActiveView.SetElementOverrides(item2.Id, overrideGraphicSettings);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("[ApplyRandomColorFilters] Error: " + ex.Message);
		}
	}

	private void CreateReinforcement(CircularColumnGroupModel model)
	{
		DKSHXLHiNTr.Clear();
		foreach (CircularColumnStory story in model.Stories)
		{
			CircularColumnMainRebarItem x4KUKpnh9RuHJnpicEPT_ = model.MainRebarList[story.Index];
			ySyHQABMP6C(model, story, x4KUKpnh9RuHJnpicEPT_);
			CircularColumnStirrupItem wx1uFfnhbyROtt4NsyGn_ = model.StirrupList[story.Index];
			EgJHQY505bC(model, story, wx1uFfnhbyROtt4NsyGn_);
			if (story.Index < model.StructuralStirrupList.Count)
			{
				CircularColumnLinkStirrupItem npQclOnw7dBsywanZL97_ = model.StructuralStirrupList[story.Index];
				eLMH6LfMbWM(model, story, npQclOnw7dBsywanZL97_);
			}
		}
	}

	private void tEYHQg5yFjw(int int_2, string string_12)
	{
		try
		{
			if (int_2 >= 0 && int_2 < QA6HXbnDrb9.Count)
			{
				List<ElementId> list = new List<ElementId>();
				for (int i = int_2; i < QA6HXbnDrb9.Count; i++)
				{
					Rebar rebar = QA6HXbnDrb9[i];
					if (rebar != null && rebar.IsValidObject)
					{
						list.Add(rebar.Id);
					}
				}
				if (list.Count == 0)
				{
					LogHelper.Log("[GROUP-CIRCULAR] " + string_12 + ": danh sach thep rong.");
					return;
				}
				YuNHrRfybhe.Regenerate();
				Group obj = YuNHrRfybhe.Create.NewGroup(list);
				if (obj != null)
				{
					string text = ((!string.IsNullOrWhiteSpace(string_12)) ? string_12.Trim() : "KhongMark");
					string text2 = "ThepCot_" + text;
					string text3 = text2;
					int num = 1;
					HashSet<string> hashSet = (from GroupType type in new FilteredElementCollector(YuNHrRfybhe).OfClass(typeof(GroupType))
						select type.Name).ToHashSet();
					while (hashSet.Contains(text3))
					{
						num++;
						text3 = $"{text2}_{num}";
					}
					obj.GroupType.Name = text3;
					LogHelper.Log($"[GROUP-CIRCULAR] {string_12}: da group {list.Count} thanh -> '{text3}'.");
				}
				else
				{
					LogHelper.Log("[GROUP-CIRCULAR] " + string_12 + ": NewGroup tra ve null.");
				}
			}
			else
			{
				LogHelper.Log("[GROUP-CIRCULAR] " + string_12 + ": khong co thep moi de group.");
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("[GROUP-CIRCULAR] " + string_12 + ": khong group duoc: " + ex.Message);
		}
	}

	private static XYZ hrIHQagcKbe(IList<Curve> ilist_0, XYZ xyz_0)
	{
		XYZ xYZ = ((xyz_0 != null && !xyz_0.IsZeroLength()) ? xyz_0.Normalize() : XYZ.BasisX);
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return xYZ;
		}
		XYZ xYZ2 = XYZ.Zero;
		double num = 0.0;
		for (int i = 0; i < ilist_0.Count - 1; i++)
		{
			XYZ xYZ3 = (ilist_0[i] as Line)?.Direction;
			if (xYZ3 == null)
			{
				continue;
			}
			for (int j = i + 1; j < ilist_0.Count; j++)
			{
				XYZ xYZ4 = (ilist_0[j] as Line)?.Direction;
				if (xYZ4 != null)
				{
					XYZ xYZ5 = xYZ3.CrossProduct(xYZ4);
					double length = xYZ5.GetLength();
					if (length > num)
					{
						num = length;
						xYZ2 = xYZ5;
					}
				}
			}
		}
		object obj2;
		if (num <= 0.0001)
		{
			Line obj = ilist_0[0] as Line;
			if ((object)obj != null)
			{
				obj2 = obj.Direction;
				if (obj2 != null)
				{
					goto IL_00e9;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = XYZ.BasisZ;
			goto IL_00e9;
		}
		return xYZ2.Normalize();
		IL_00e9:
		XYZ xYZ6 = (XYZ)obj2;
		if (!(Math.Abs(xYZ6.DotProduct(xYZ)) <= 0.99))
		{
			xYZ = ((Math.Abs(xYZ6.DotProduct(XYZ.BasisX)) >= 0.9) ? XYZ.BasisY : XYZ.BasisX);
		}
		return xYZ;
	}

	private Rebar B5XHQKJss4n(RebarBarType rebarBarType_0, Element element_0, XYZ xyz_0, IList<Curve> ilist_0, string string_12)
	{
		XYZ norm = hrIHQagcKbe(ilist_0, xyz_0);
		Rebar rebar = null;
		try
		{
			rebar = RebarApiCompat.CreateFromCurves(YuNHrRfybhe, RebarStyle.Standard, rebarBarType_0, null, null, element_0, norm, ilist_0, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
		}
		catch (Exception ex)
		{
			LogHelper.Log("[REBAR-CIRCULAR] " + string_12 + ": loi tao theo shape co san: " + ex.Message);
		}
		if (rebar != null && ilist_0 != null && ilist_0.Count >= 3)
		{
			OCYHQEMpf3J(rebar, ilist_0, string_12);
		}
		if (rebar == null)
		{
			try
			{
				rebar = RebarApiCompat.CreateFromCurves(YuNHrRfybhe, RebarStyle.Standard, rebarBarType_0, null, null, element_0, norm, ilist_0, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: false);
			}
			catch (Exception ex2)
			{
				LogHelper.Log("[REBAR-CIRCULAR] " + string_12 + ": loi tao fallback: " + ex2.Message);
			}
		}
		return rebar;
	}

	private void OCYHQEMpf3J(Rebar rebar_0, IList<Curve> ilist_0, string string_12)
	{
		try
		{
			YuNHrRfybhe.Regenerate();
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, true, true, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			if (centerlineCurves == null || centerlineCurves.Count == 0)
			{
				return;
			}
			double num = U3OHQ49biNA(centerlineCurves, ilist_0);
			if (!(num > 5.0))
			{
				return;
			}
			Line line = (from line3 in ilist_0.OfType<Line>()
				where Math.Abs(line3.Direction.Z) > 0.99
				orderby line3.Length descending
				select line3).FirstOrDefault();
			Line line2 = (from line3 in centerlineCurves.OfType<Line>()
				where Math.Abs(line3.Direction.Z) > 0.99
				orderby line3.Length descending
				select line3).FirstOrDefault();
			if (line == null || line2 == null)
			{
				LogHelper.Log("[ALIGN-CIRCULAR] " + string_12 + ": khong tim duoc doan dung chinh de hieu chinh shape.");
				return;
			}
			XYZ xYZ = (line.GetEndPoint(0) + line.GetEndPoint(1)) * 0.5;
			XYZ xYZ2 = (line2.GetEndPoint(0) + line2.GetEndPoint(1)) * 0.5;
			XYZ xYZ3 = new XYZ(xYZ.X - xYZ2.X, xYZ.Y - xYZ2.Y, 0.0);
			double num2 = rLuH6VgJTTF(xYZ3.GetLength());
			if (num2 > 0.5)
			{
				ElementTransformUtils.MoveElement(YuNHrRfybhe, rebar_0.Id, xYZ3);
				YuNHrRfybhe.Regenerate();
				IList<Curve> centerlineCurves2 = rebar_0.GetCenterlineCurves(false, true, true, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
				double value = U3OHQ49biNA(centerlineCurves2, ilist_0);
				LogHelper.Log($"[ALIGN-CIRCULAR] {string_12}: shapeDriven=true, dichXY={num2:F1}mm, lechTruoc={num:F1}mm, lechSau={value:F1}mm, " + "mocCanh=DOAN_DUNG_CHINH.");
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("[ALIGN-CIRCULAR] " + string_12 + ": loi hieu chinh shape: " + ex.Message);
		}
	}

	private double U3OHQ49biNA(IList<Curve> ilist_0, IList<Curve> ilist_1)
	{
		if (ilist_0 == null || ilist_0.Count == 0 || ilist_1 == null || ilist_1.Count == 0)
		{
			return double.PositiveInfinity;
		}
		List<XYZ> list = new List<XYZ>();
		foreach (Curve item in ilist_0)
		{
			list.Add(item.GetEndPoint(0));
			list.Add(item.GetEndPoint(1));
		}
		double num = 0.0;
		foreach (Curve item2 in ilist_1)
		{
			for (int i = 0; i <= 1; i++)
			{
				XYZ DBuZmoxKgV0 = item2.GetEndPoint(i);
				double num2 = list.Min((XYZ point) => point.DistanceTo(DBuZmoxKgV0));
				if (!(num2 <= num))
				{
					num = num2;
				}
			}
		}
		return rLuH6VgJTTF(num);
	}

	private void oVMHQon860Y(Rebar rebar_0, IList<Curve> ilist_0, string string_12)
	{
		try
		{
			if (rebar_0 != null && ilist_0 != null && ilist_0.Count != 0)
			{
				IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, true, true, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
				if (centerlineCurves != null && centerlineCurves.Count != 0)
				{
					double num = U3OHQ49biNA(centerlineCurves, ilist_0);
					string value = ((num <= 5.0) ? "KHOP" : "LECH_SHAPE");
					LogHelper.Log($"[SHAPE-CIRCULAR] {string_12}: yeuCau={ilist_0.Count}, thucTe={centerlineCurves.Count}, lechMax={num:F1}mm, ketQua={value}");
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("[SHAPE-CIRCULAR] " + string_12 + ": loi do hinh hoc: " + ex.Message);
		}
	}

	private static double TWlHQkpTiRL(double double_8)
	{
		if (!(Math.Abs(double_8) >= 1E-12))
		{
			return 0.0;
		}
		return double_8;
	}

	private void ySyHQABMP6C(CircularColumnGroupModel circularColumnGroupModel_2, CircularColumnStory circularColumnStory_0, CircularColumnMainRebarItem circularColumnMainRebarItem_1)
	{
		LogHelper.Log($"[CreateMainRebar] Start: Story={circularColumnStory_0.LevelName}, Qty={circularColumnMainRebarItem_1.TotalQuantity}, Dia={circularColumnMainRebarItem_1.Diameter}");
		if (circularColumnMainRebarItem_1.TotalQuantity != 0)
		{
			RebarBarType rebarBarType = AllRebarTypes.FirstOrDefault((RebarBarType x) => x.Name == circularColumnMainRebarItem_1.Diameter);
			if (rebarBarType == null)
			{
				LogHelper.Log("[CreateMainRebar] Aborted: BarType '" + circularColumnMainRebarItem_1.Diameter + "' not found. Available: " + string.Join(", ", AllRebarTypes.Select((RebarBarType x) => x.Name)));
				return;
			}
			XYZ basePoint = circularColumnStory_0.BasePoint;
			double num = circularColumnStory_0.Height / 304.8;
			Document document = circularColumnStory_0.ColumnElement.Document;
			Parameter parameter = circularColumnStory_0.ColumnElement.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
			Parameter parameter2 = circularColumnStory_0.ColumnElement.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM);
			Parameter parameter3 = circularColumnStory_0.ColumnElement.get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM);
			Parameter parameter4 = circularColumnStory_0.ColumnElement.get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM);
			if (parameter != null && parameter3 != null)
			{
				Level level = document.GetElement(parameter.AsElementId()) as Level;
				Level level2 = document.GetElement(parameter3.AsElementId()) as Level;
				if (level != null && level2 != null)
				{
					double num2 = level.Elevation + (parameter2?.AsDouble() ?? 0.0);
					double num3 = level2.Elevation + (parameter4?.AsDouble() ?? 0.0);
					num = num3 - num2;
					LogHelper.Log($"[CreateMainRebar] Using Parameters: Top={num3 * 304.8:F0}mm, Bot={num2 * 304.8:F0}mm, hFt={num * 304.8:F0}mm");
				}
			}
			double num4 = circularColumnStory_0.Diameter / 304.8;
			double num5 = circularColumnMainRebarItem_1.Cover / 304.8;
			double num6 = 0.033;
			CircularColumnStirrupItem wcLZjsdaElK = circularColumnGroupModel_2.StirrupList.FirstOrDefault((CircularColumnStirrupItem s) => s.StoryIndex == circularColumnStory_0.Index);
			if (wcLZjsdaElK != null)
			{
				RebarBarType rebarBarType2 = AllRebarTypes.FirstOrDefault((RebarBarType x) => x.Name == wcLZjsdaElK.Diameter);
				if (rebarBarType2 != null)
				{
					num6 = rebarBarType2.XyyndMBU1Rg();
				}
			}
			double num7 = rebarBarType.XyyndMBU1Rg();
			double num8 = num4 / 2.0 - num5 - num6 - num7 / 2.0;
			LogHelper.Log($"[CAGE-CIRCULAR] Story={circularColumnStory_0.LevelName}, mainCenter={rLuH6VgJTTF(num8):F1}mm, offsetFromFace={rLuH6VgJTTF(num5 + num6 + num7 / 2.0):F1}mm, cover={rLuH6VgJTTF(num5):F1}mm, dDai={rLuH6VgJTTF(num6):F1}mm, dChu={rLuH6VgJTTF(num7):F1}mm");
			CircularColumnStory circularColumnStory2 = circularColumnGroupModel_2.Stories.FirstOrDefault((CircularColumnStory s) => s.Index == circularColumnStory_0.Index + 1);
			bool flag = circularColumnStory2 != null;
			double num9 = num8;
			if (flag)
			{
				double num10 = circularColumnStory2.Diameter / 304.8;
				double num11 = num5;
				double num12 = num7;
				double num13 = num6;
				CircularColumnMainRebarItem zgZZjCZMsBk = circularColumnGroupModel_2.MainRebarList.FirstOrDefault((CircularColumnMainRebarItem m) => m.StoryIndex == circularColumnStory_0.Index + 1);
				if (zgZZjCZMsBk != null)
				{
					num11 = zgZZjCZMsBk.Cover / 304.8;
					RebarBarType rebarBarType3 = AllRebarTypes.FirstOrDefault((RebarBarType x) => x.Name == zgZZjCZMsBk.Diameter);
					if (rebarBarType3 != null)
					{
						num12 = rebarBarType3.XyyndMBU1Rg();
					}
				}
				CircularColumnStirrupItem qu8Zji6t07v = circularColumnGroupModel_2.StirrupList.FirstOrDefault((CircularColumnStirrupItem m) => m.StoryIndex == circularColumnStory_0.Index + 1);
				if (qu8Zji6t07v != null)
				{
					RebarBarType rebarBarType4 = AllRebarTypes.FirstOrDefault((RebarBarType x) => x.Name == qu8Zji6t07v.Diameter);
					if (rebarBarType4 != null)
					{
						num13 = rebarBarType4.XyyndMBU1Rg();
					}
				}
				num9 = num10 / 2.0 - num11 - num13 - num12 / 2.0;
			}
			int totalQuantity = circularColumnMainRebarItem_1.TotalQuantity;
			double num14 = Math.PI * 2.0 / (double)totalQuantity;
			double num15 = -Math.PI / 2.0;
			_ = XYZ.BasisZ;
			_ = ((circularColumnStory_0.BeamDepthTop <= 0.0) ? 500.0 : circularColumnStory_0.BeamDepthTop) / 304.8;
			double num16 = num7 * circularColumnGroupModel_2.LapLengthMultiplier;
			double num17 = basePoint.Z;
			if (parameter != null && document.GetElement(parameter.AsElementId()) is Level level3)
			{
				num17 = level3.Elevation;
				if (parameter2 != null)
				{
					num17 += parameter2.AsDouble();
				}
			}
			else
			{
				BoundingBoxXYZ boundingBoxXYZ = circularColumnStory_0.ColumnElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
				if (boundingBoxXYZ != null)
				{
					num17 = boundingBoxXYZ.Min.Z;
				}
			}
			LogHelper.Log($"[CreateMainRebar] ActualBaseZ={num17 * 304.8:F0}mm, CenterZ={basePoint.Z * 304.8:F0}mm");
			bool[] array = new bool[totalQuantity];
			bool[] array2 = new bool[totalQuantity];
			if (circularColumnGroupModel_2.EnableSoleSplicing)
			{
				for (int num18 = 0; num18 < totalQuantity; num18++)
				{
					if (num18 % 2 == 1)
					{
						array[num18] = true;
					}
				}
				if (!DKSHXLHiNTr.ContainsKey(circularColumnStory_0.Index))
				{
					Array.Copy(array, array2, totalQuantity);
				}
				else
				{
					bool[] array3 = DKSHXLHiNTr[circularColumnStory_0.Index];
					for (int num19 = 0; num19 < Math.Min(totalQuantity, array3.Length); num19++)
					{
						array2[num19] = array3[num19];
					}
				}
				if (flag)
				{
					CircularColumnMainRebarItem circularColumnMainRebarItem = circularColumnGroupModel_2.MainRebarList.FirstOrDefault((CircularColumnMainRebarItem m) => m.StoryIndex == circularColumnStory_0.Index + 1);
					if (circularColumnMainRebarItem != null)
					{
						int totalQuantity2 = circularColumnMainRebarItem.TotalQuantity;
						bool[] array4 = new bool[totalQuantity2];
						double num20 = Math.PI * 2.0 / (double)totalQuantity2;
						for (int num21 = 0; num21 < totalQuantity; num21++)
						{
							double num22 = num15 + (double)num21 * num14;
							int num23 = 0;
							double num24 = double.MaxValue;
							for (int num25 = 0; num25 < totalQuantity2; num25++)
							{
								double num26 = num15 + (double)num25 * num20;
								double num27 = Math.Abs(num22 - num26);
								num27 = Math.Min(num27, Math.PI * 2.0 - num27);
								if (!(num27 >= num24))
								{
									num24 = num27;
									num23 = num25;
								}
							}
							if (num23 < totalQuantity2)
							{
								array4[num23] = array[num21];
							}
						}
						DKSHXLHiNTr[circularColumnStory_0.Index + 1] = array4;
					}
				}
			}
			double num28 = (flag ? (Math.Abs(num8 - num9) * 304.8) : 0.0);
			if (flag && num28 >= circularColumnGroupModel_2.SectionOffsetThreshold)
			{
				yfGHQFkhxAn(circularColumnGroupModel_2, circularColumnStory_0, circularColumnStory2, num9, num17 + num, num28);
			}
			int num29 = 0;
			while (num29 < totalQuantity)
			{
				double num30 = num15 + (double)num29 * num14;
				double num31 = TWlHQkpTiRL(Math.Cos(num30));
				double num32 = TWlHQkpTiRL(Math.Sin(num30));
				double num33 = num8 * num31;
				double num34 = num8 * num32;
				double num35 = num9 * num31;
				double num36 = num9 * num32;
				object obj;
				if (circularColumnStory2 != null)
				{
					obj = circularColumnStory2.BasePoint;
					if (obj != null)
					{
						goto IL_052e;
					}
				}
				else
				{
					obj = null;
				}
				obj = basePoint;
				goto IL_052e;
				IL_0126:
				int num37;
				bool flag2 = (byte)num37 != 0;
				int num38;
				bool flag3 = num38 != 0 && !flag2;
				bool flag4;
				double num43;
				List<Curve> list2;
				XYZ xYZ6;
				if (num38 == 0 || flag2)
				{
					if (flag2)
					{
						try
						{
							double num39 = circularColumnGroupModel_2.FoundationHeight / 304.8;
							double num40 = circularColumnGroupModel_2.DowelHorizontalBend / 304.8;
							double num41 = num17;
							double z = num41 - num39;
							double num42 = num16;
							if ((circularColumnGroupModel_2.EnableSoleSplicing & flag4) && circularColumnStory_0.Index < circularColumnGroupModel_2.Stories.Count - 1)
							{
								num42 = 2.0 * num16 + num43;
							}
							double z2 = num41 + num42;
							XYZ xYZ = new XYZ(basePoint.X + num33, basePoint.Y + num34, z);
							XYZ endpoint = new XYZ(basePoint.X + num33, basePoint.Y + num34, z2);
							XYZ xYZ2 = new XYZ(0.0 - num31, 0.0 - num32, 0.0);
							if (circularColumnGroupModel_2.ReverseFoundationDowelBend)
							{
								xYZ2 = -xYZ2;
							}
							XYZ endpoint2 = xYZ + xYZ2 * num40;
							List<Curve> list = new List<Curve>();
							list.Add(Line.CreateBound(endpoint2, xYZ));
							list.Add(Line.CreateBound(xYZ, endpoint));
							XYZ direction = (list[0] as Line).Direction;
							XYZ direction2 = (list[1] as Line).Direction;
							XYZ xYZ3 = direction.CrossProduct(direction2);
							Rebar rebar = RebarApiCompat.CreateFromCurves(norm: xYZ3.IsZeroLength() ? new XYZ(0.0 - num32, num31, 0.0) : xYZ3.Normalize(), doc: YuNHrRfybhe, style: RebarStyle.Standard, barType: rebarBarType, startHook: null, endHook: null, host: circularColumnStory_0.ColumnElement, curves: list, startHookOrient: HTRebarHookOrientation.Right, endHookOrient: HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
							if (rebar != null)
							{
								LogHelper.Log($"[CreateMainRebar] Created SEPARATE Dowel BarId={rebar.Id}");
								CPXH6MJic1B(circularColumnGroupModel_2, rebar, circularColumnStory_0.LevelName, "MainRebar");
								NHiHQOq0GZK(rebar);
							}
						}
						catch (Exception ex)
						{
							LogHelper.Log("[CreateMainRebar] Separate dowel failed: " + ex.Message);
						}
					}
				}
				else
				{
					double num44 = circularColumnGroupModel_2.FoundationHeight / 304.8;
					double num45 = circularColumnGroupModel_2.DowelHorizontalBend / 304.8;
					double num46 = num17;
					double num47 = num46 + num;
					double z3 = num46 - num44;
					double num48 = num16;
					if ((circularColumnGroupModel_2.EnableSoleSplicing & flag4) && circularColumnStory_0.Index < circularColumnGroupModel_2.Stories.Count - 1)
					{
						num48 = 2.0 * num16 + num43;
					}
					double z4 = num47 + num48;
					XYZ xYZ4 = new XYZ(basePoint.X + num33, basePoint.Y + num34, z3);
					XYZ endpoint3 = new XYZ(basePoint.X + num33, basePoint.Y + num34, z4);
					XYZ xYZ5 = new XYZ(0.0 - num31, 0.0 - num32, 0.0);
					if (circularColumnGroupModel_2.ReverseFoundationDowelBend)
					{
						xYZ5 = -xYZ5;
					}
					XYZ endpoint4 = xYZ4 + xYZ5 * num45;
					list2.Add(Line.CreateBound(endpoint4, xYZ4));
					list2.Add(Line.CreateBound(xYZ4, endpoint3));
					XYZ direction3 = (list2[0] as Line).Direction;
					XYZ direction4 = (list2[1] as Line).Direction;
					xYZ6 = direction3.CrossProduct(direction4);
					xYZ6 = ((!xYZ6.IsZeroLength()) ? xYZ6.Normalize() : new XYZ(0.0 - num32, num31, 0.0));
				}
				XYZ xYZ8;
				XYZ xYZ7 = xYZ8;
				CircularColumnStory QZdZjM3iKAJ;
				CircularColumnMainRebarItem Cg3Zj9qrIMI = ((QZdZjM3iKAJ != null) ? circularColumnGroupModel_2.MainRebarList.FirstOrDefault((CircularColumnMainRebarItem m) => m.StoryIndex == QZdZjM3iKAJ.Index) : null);
				bool flag5 = Cg3Zj9qrIMI?.IsDowel ?? false;
				bool flag7;
				bool flag6 = circularColumnGroupModel_2.EnableSpliceCrank | flag7;
				double num53;
				XYZ xYZ10;
				if ((!flag3 && QZdZjM3iKAJ != null) & flag6)
				{
					double num49 = num7;
					if (Cg3Zj9qrIMI != null)
					{
						RebarBarType rebarBarType5 = AllRebarTypes.FirstOrDefault((RebarBarType x) => x.Name == Cg3Zj9qrIMI.Diameter);
						if (rebarBarType5 != null)
						{
							num49 = rebarBarType5.XyyndMBU1Rg();
						}
					}
					double num50 = circularColumnGroupModel_2.SpliceCrankOffsetMultiplier * 0.5 * (num7 + num49);
					double num51 = num50 * circularColumnGroupModel_2.SpliceCrankSlope;
					double num52 = num53 + num16;
					double num54 = num52 + num51;
					double num55 = num17 + num;
					double num56 = UnitUtils.ConvertToInternalUnits(10.0, UnitTypeId.Millimeters);
					if (num50 <= 1E-06 || !(num51 > num56) || !(num54 < num55 - num56))
					{
						LogHelper.Log($"[CRANK-BOTTOM-CIRCULAR] Skipped Story={circularColumnStory_0.LevelName}, bar={num29}: " + "not enough clear height or invalid crank settings.");
					}
					else
					{
						XYZ xYZ9 = new XYZ(0.0 - num31, 0.0 - num32, 0.0);
						if (flag && xYZ10.GetLength() > UnitUtils.ConvertToInternalUnits(1.0, UnitTypeId.Millimeters))
						{
							xYZ9 = xYZ10.Normalize();
						}
						XYZ xYZ11 = xYZ8 + xYZ9 * num50;
						XYZ xYZ12 = new XYZ(xYZ11.X, xYZ11.Y, num52);
						xYZ7 = new XYZ(xYZ8.X, xYZ8.Y, num54);
						list2.Add(Line.CreateBound(xYZ11, xYZ12));
						list2.Add(Line.CreateBound(xYZ12, xYZ7));
						xYZ6 = new XYZ(0.0 - num32, num31, 0.0);
						LogHelper.Log($"[CRANK-BOTTOM-CIRCULAR] Story={circularColumnStory_0.LevelName}, bar={num29}, shift={rLuH6VgJTTF(num50):F1}mm, height={rLuH6VgJTTF(num51):F0}mm, direction=({xYZ9.X:F3},{xYZ9.Y:F3}), noiVoi={(flag7 ? "THEP_CHO_CHUYEN_TIET_DIEN" : (flag5 ? "THEP_CHO_MONG" : "THEP_TANG_DUOI"))}");
					}
				}
				XYZ xYZ19;
				if (!(!flag3 & flag))
				{
					if (!flag3)
					{
						double z5 = num17 + num - num5;
						XYZ xYZ13 = new XYZ(basePoint.X + num33, basePoint.Y + num34, z5);
						list2.Add(Line.CreateBound(xYZ7, xYZ13));
						if (circularColumnMainRebarItem_1.HasTopAnchor)
						{
							double num57 = circularColumnGroupModel_2.TopAnchorLength / 304.8;
							if (!(num57 >= 0.1))
							{
								num57 = 12.0 * num7;
							}
							XYZ xYZ14 = new XYZ(0.0 - num31, 0.0 - num32, 0.0);
							XYZ endpoint5 = xYZ13 + xYZ14 * num57;
							list2.Add(Line.CreateBound(xYZ13, endpoint5));
							xYZ6 = new XYZ(0.0 - num32, num31, 0.0);
						}
					}
				}
				else
				{
					double num58 = xYZ10.GetLength() * 304.8;
					double num59 = num16;
					if ((circularColumnGroupModel_2.EnableSoleSplicing & flag4) && circularColumnStory_0.Index < circularColumnGroupModel_2.Stories.Count - 1)
					{
						num59 = 2.0 * num16 + num43;
					}
					double num60 = Math.Abs(num8 - num9) * 304.8;
					if (!(num60 < circularColumnGroupModel_2.SectionOffsetThreshold))
					{
						LogHelper.Log($"[CreateMainRebar] CUT mode: Story={circularColumnStory_0.LevelName}, bar={num29}, lechCanh={num60:F0}mm >= nguong={circularColumnGroupModel_2.SectionOffsetThreshold:F0}mm");
						double num61 = num - num5;
						XYZ xYZ15 = new XYZ(basePoint.X + num33, basePoint.Y + num34, num17 + num61);
						list2.Add(Line.CreateBound(xYZ7, xYZ15));
						double num62 = circularColumnGroupModel_2.CutRebarBendMultiplier * num7;
						XYZ xYZ16 = new XYZ(0.0 - num31, 0.0 - num32, 0.0);
						XYZ endpoint6 = xYZ15 + xYZ16 * num62;
						list2.Add(Line.CreateBound(xYZ15, endpoint6));
						XYZ direction5 = (list2[0] as Line).Direction;
						XYZ direction6 = (list2[1] as Line).Direction;
						xYZ6 = direction5.CrossProduct(direction6);
						xYZ6 = ((!xYZ6.IsZeroLength()) ? xYZ6.Normalize() : new XYZ(0.0 - num32, num31, 0.0));
					}
					else if (num58 <= 1.0)
					{
						double num63 = num17 + num;
						XYZ endpoint7 = new XYZ(basePoint.X + num33, basePoint.Y + num34, num63 + num59);
						list2.Add(Line.CreateBound(xYZ7, endpoint7));
					}
					else
					{
						LogHelper.Log($"[CreateMainRebar] CRANK mode: Story={circularColumnStory_0.LevelName}, bar={num29}, lechCanh={num60:F0}mm < nguong={circularColumnGroupModel_2.SectionOffsetThreshold:F0}mm");
						double num64 = num17 + num;
						double num65 = Math.Abs(num8 - num9) * circularColumnGroupModel_2.SpliceCrankSlope;
						double num66 = num64 - xYZ7.Z;
						if (num65 > num66 - 0.1)
						{
							num65 = num66 - 0.1;
						}
						double num67 = num64 - num65;
						if (num67 < xYZ7.Z)
						{
							num67 = xYZ7.Z;
						}
						XYZ xYZ17 = new XYZ(basePoint.X + num33, basePoint.Y + num34, num67);
						XYZ xYZ18 = new XYZ(xYZ19.X + num35, xYZ19.Y + num36, num64);
						XYZ endpoint8 = new XYZ(xYZ19.X + num35, xYZ19.Y + num36, num64 + num59);
						LogHelper.Log($"[CRANK-TOP-CIRCULAR] Story={circularColumnStory_0.LevelName}, bar={num29}, startZ={rLuH6VgJTTF(num67):F0}mm, endZ={rLuH6VgJTTF(num64):F0}mm, moc=DINH_COT_MAT_SAN, beamDepthKhongTru={circularColumnStory_0.BeamDepthTop:F0}mm");
						if (!(num67 <= xYZ7.Z + 0.01))
						{
							list2.Add(Line.CreateBound(xYZ7, xYZ17));
						}
						if (!(num67 <= num53 - 100.0))
						{
							list2.Add(Line.CreateBound(xYZ17, xYZ18));
						}
						list2.Add(Line.CreateBound(xYZ18, endpoint8));
						XYZ xYZ20 = new XYZ(xYZ18.X - xYZ17.X, xYZ18.Y - xYZ17.Y, 0.0);
						if (!xYZ20.IsZeroLength())
						{
							xYZ6 = xYZ20.CrossProduct(XYZ.BasisZ).Normalize();
						}
					}
				}
				try
				{
					if (list2.Count > 0)
					{
						LogHelper.Log($"[CreateMainRebar] Creating bar {num29}, Curves={list2.Count}, Normal=({xYZ6.X:F2},{xYZ6.Y:F2},{xYZ6.Z:F2})");
						Rebar rebar2 = B5XHQKJss4n(rebarBarType, circularColumnStory_0.ColumnElement, xYZ6, list2, $"Tang {circularColumnStory_0.Index} thanh {num29}");
						if (rebar2 != null)
						{
							LogHelper.Log($"[CreateMainRebar] Success bar {num29}, BarId={rebar2.Id}");
							oVMHQon860Y(rebar2, list2, $"Tang {circularColumnStory_0.Index} thanh {num29}");
							CPXH6MJic1B(circularColumnGroupModel_2, rebar2, circularColumnStory_0.LevelName, "MainRebar");
							NHiHQOq0GZK(rebar2);
						}
						else
						{
							LogHelper.Log($"[CreateMainRebar] Bar {num29} returned null!");
						}
					}
				}
				catch (Exception ex2)
				{
					LogHelper.Log($"[CreateMainRebar] Failed bar {num29}: {ex2.Message}");
				}
				num29++;
				continue;
				IL_052e:
				xYZ19 = (XYZ)obj;
				XYZ xYZ21 = new XYZ(basePoint.X + num33, basePoint.Y + num34, 0.0);
				xYZ10 = new XYZ(xYZ19.X + num35, xYZ19.Y + num36, 0.0) - xYZ21;
				xYZ6 = new XYZ(num31, num32, 0.0);
				list2 = new List<Curve>();
				num43 = ((!circularColumnGroupModel_2.UseSpliceGapAuto) ? (circularColumnGroupModel_2.SpliceGap / 304.8) : (10.0 * num7));
				flag4 = array[num29];
				bool flag8 = array2[num29];
				QZdZjM3iKAJ = ((circularColumnStory_0.Index <= 0) ? null : circularColumnGroupModel_2.Stories.FirstOrDefault((CircularColumnStory s) => s.Index == circularColumnStory_0.Index - 1));
				double num68 = ((QZdZjM3iKAJ == null) ? 0.0 : (Math.Abs(QZdZjM3iKAJ.Diameter - circularColumnStory_0.Diameter) / 2.0));
				double num69 = ((flag7 = QZdZjM3iKAJ != null && num68 >= circularColumnGroupModel_2.SectionOffsetThreshold) ? UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters) : num43);
				num53 = num17;
				if ((circularColumnGroupModel_2.EnableSoleSplicing & flag8) && (circularColumnStory_0.Index > 0 || circularColumnGroupModel_2.SeparateFoundationDowels))
				{
					num53 += num16 + num69;
				}
				xYZ8 = new XYZ(basePoint.X + num33, basePoint.Y + num34, num53);
				if (circularColumnStory_0.Index != 0)
				{
					num38 = 0;
				}
				else
				{
					num38 = (circularColumnMainRebarItem_1.IsDowel ? 1 : 0);
					if (num38 != 0)
					{
						num37 = (circularColumnGroupModel_2.SeparateFoundationDowels ? 1 : 0);
						goto IL_0126;
					}
				}
				num37 = 0;
				goto IL_0126;
			}
		}
		else
		{
			LogHelper.Log("[CreateMainRebar] Aborted: TotalQuantity == 0");
		}
	}

	private void yfGHQFkhxAn(CircularColumnGroupModel circularColumnGroupModel_2, CircularColumnStory circularColumnStory_0, CircularColumnStory circularColumnStory_1, double double_8, double double_9, double double_10)
	{
		CircularColumnMainRebarItem Ac4ZjNJtf6Q = circularColumnGroupModel_2.MainRebarList.FirstOrDefault((CircularColumnMainRebarItem item) => item.StoryIndex == circularColumnStory_1.Index);
		if (Ac4ZjNJtf6Q == null || Ac4ZjNJtf6Q.TotalQuantity <= 0)
		{
			LogHelper.Log($"[CUT-DOWEL-CIRCULAR] {circularColumnStory_0.LevelName}->{circularColumnStory_1.LevelName}: " + "khong co du lieu thep tang tren.");
			return;
		}
		RebarBarType rebarBarType = AllRebarTypes.FirstOrDefault((RebarBarType item) => item.Name == Ac4ZjNJtf6Q.Diameter);
		if (rebarBarType != null)
		{
			double num = rebarBarType.XyyndMBU1Rg();
			double num2 = ((circularColumnGroupModel_2.LapLengthMultiplier <= 0.0) ? 40.0 : circularColumnGroupModel_2.LapLengthMultiplier);
			double num3 = num2 * num;
			double num4 = UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters);
			double num5 = double_9 - num3;
			double num6 = -Math.PI / 2.0;
			double num7 = Math.PI * 2.0 / (double)Ac4ZjNJtf6Q.TotalQuantity;
			XYZ basePoint = circularColumnStory_1.BasePoint;
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			bool[] value = null;
			if (circularColumnGroupModel_2.EnableSoleSplicing)
			{
				DKSHXLHiNTr.TryGetValue(circularColumnStory_1.Index, out value);
			}
			for (int num11 = 0; num11 < Ac4ZjNJtf6Q.TotalQuantity; num11++)
			{
				bool num12 = value != null && num11 < value.Length && value[num11];
				bool flag = num12;
				double num13 = ((!num12) ? (double_9 + num3) : (double_9 + 2.0 * num3 + num4));
				double num14 = num6 + (double)num11 * num7;
				double num15 = TWlHQkpTiRL(Math.Cos(num14));
				double num16 = TWlHQkpTiRL(Math.Sin(num14));
				XYZ xYZ = new XYZ(basePoint.X + double_8 * num15, basePoint.Y + double_8 * num16, num5);
				XYZ endpoint = new XYZ(xYZ.X, xYZ.Y, num13);
				IList<Curve> curves = new List<Curve> { Line.CreateBound(xYZ, endpoint) };
				XYZ norm = new XYZ(0.0 - num16, num15, 0.0);
				try
				{
					Rebar rebar = RebarApiCompat.CreateFromCurves(YuNHrRfybhe, RebarStyle.Standard, rebarBarType, null, null, circularColumnStory_0.ColumnElement, norm, curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar == null)
					{
						LogHelper.Log($"[CUT-DOWEL-CIRCULAR] thanh {num11}: CreateFromCurves returned null.");
						continue;
					}
					CPXH6MJic1B(circularColumnGroupModel_2, rebar, circularColumnStory_1.LevelName, "MainRebar");
					NHiHQOq0GZK(rebar);
					num8++;
					if (flag)
					{
						num10++;
					}
					else
					{
						num9++;
					}
					LogHelper.Log($"[CUT-DOWEL-CIRCULAR] thanh={num11}, soLe={flag}, Zbot={rLuH6VgJTTF(num5):F0}mm, Ztop={rLuH6VgJTTF(num13):F0}mm, chieuDai={rLuH6VgJTTF(num13 - num5):F0}mm, congThuc={((!flag) ? $"{num2:F0}d+{num2:F0}d" : $"{num2:F0}d+{num2:F0}d+100+{num2:F0}d")}.");
				}
				catch (Exception ex)
				{
					LogHelper.Log($"[CUT-DOWEL-CIRCULAR] thanh {num11}: loi tao thep cho: {ex.Message}");
				}
			}
			LogHelper.Log($"[CUT-DOWEL-CIRCULAR] {circularColumnStory_0.LevelName}->{circularColumnStory_1.LevelName}: lechCanh={double_10:F0}mm, soLuong={num8}/{Ac4ZjNJtf6Q.TotalQuantity}, R={rLuH6VgJTTF(double_8):F1}mm, noiThuong={num9}, noiSoLe={num10}, gapSoLe=100mm.");
		}
		else
		{
			LogHelper.Log($"[CUT-DOWEL-CIRCULAR] {circularColumnStory_0.LevelName}->{circularColumnStory_1.LevelName}: khong tim thay bar type '{Ac4ZjNJtf6Q.Diameter}'.");
		}
	}

	private void EgJHQY505bC(CircularColumnGroupModel circularColumnGroupModel_2, CircularColumnStory circularColumnStory_0, CircularColumnStirrupItem circularColumnStirrupItem_1)
	{
		try
		{
			RebarBarType rebarBarType = AllRebarTypes.FirstOrDefault((RebarBarType rebarBarType2) => rebarBarType2.Name == circularColumnStirrupItem_1.Diameter);
			CircularColumnMainRebarItem circularColumnMainRebarItem;
			double queZjDNGq0V;
			XYZ basePoint;
			XYZ basisZ;
			XYZ basisX;
			XYZ basisY;
			RebarShape rebarShape;
			bool flag;
			Rebar rebar;
			IList<Curve> curves;
			RebarHookType rebarHookType;
			object obj;
			if (rebarBarType != null)
			{
				LogHelper.Log($"[CreateStirrup] Start: Story={circularColumnStory_0.LevelName}, ColDia={circularColumnStory_0.Diameter}, StirrupDia={rebarBarType.Name}");
				LogHelper.Log($"[CreateStirrup] Host Element: Id={circularColumnStory_0.ColumnElement.Id}, Category={circularColumnStory_0.ColumnElement.Category?.Name}");
				double num = circularColumnStory_0.Diameter / 304.8;
				circularColumnMainRebarItem = circularColumnGroupModel_2.MainRebarList.FirstOrDefault((CircularColumnMainRebarItem m) => m.StoryIndex == circularColumnStory_0.Index);
				double num2 = (circularColumnMainRebarItem?.Cover ?? circularColumnGroupModel_2.Cover) / 304.8;
				double num3 = rebarBarType.XyyndMBU1Rg();
				queZjDNGq0V = num / 2.0 - num2 - num3 / 2.0;
				LogHelper.Log($"[CreateStirrup] ShapeCenterRadius={queZjDNGq0V * 304.8:F1}mm, OuterCover={num2 * 304.8:F1}mm, StirrupDia={num3 * 304.8:F1}mm");
				if (queZjDNGq0V > 0.0)
				{
					basePoint = circularColumnStory_0.BasePoint;
					basisZ = XYZ.BasisZ;
					basisX = XYZ.BasisX;
					basisY = XYZ.BasisY;
					rebarShape = AllRebarShapes.FirstOrDefault((RebarShape rebarShape3) => rebarShape3.Name == circularColumnStirrupItem_1.Shape);
					flag = aM9HQpjdgM1(rebarShape);
					rebar = null;
					if (!flag)
					{
						Curve item = Arc.Create(basePoint, queZjDNGq0V, 0.0, Math.PI, basisX, basisY);
						Curve item2 = Arc.Create(basePoint, queZjDNGq0V, Math.PI, Math.PI * 2.0, basisX, basisY);
						curves = new List<Curve> { item, item2 };
						rebarHookType = AllHookTypes.FirstOrDefault((RebarHookType rebarHookType2) => rebarHookType2.Name == circularColumnStirrupItem_1.Hook);
						if (rebarHookType == null)
						{
							obj = null;
						}
						else
						{
							obj = rebarHookType.Name;
							if (obj != null)
							{
								goto IL_0318;
							}
						}
						obj = "None";
						goto IL_0318;
					}
					LogHelper.Log("[CreateStirrup] Creating selected spiral shape: " + rebarShape.Name);
					try
					{
						rebar = Rebar.CreateFromRebarShape(YuNHrRfybhe, rebarShape, rebarBarType, circularColumnStory_0.ColumnElement, basePoint, basisX, basisY);
					}
					catch (Exception ex)
					{
						LogHelper.Log("[CreateStirrup] Spiral creation failed: " + ex.Message);
					}
					goto IL_03ca;
				}
				LogHelper.Log("[CreateStirrup] Radius <= 0. Aborting.");
				return;
			}
			LogHelper.Log("[CreateStirrup] BarType '" + circularColumnStirrupItem_1.Diameter + "' not found.");
			return;
			IL_0318:
			LogHelper.Log("[CreateStirrup] Hook=" + (string?)obj);
			RebarStyle style = RebarStyle.StirrupTie;
			try
			{
				LogHelper.Log("[CreateStirrup] Attempt 1: StirrupTie + Hooks + LEFT Orientation");
				rebar = RebarApiCompat.CreateFromCurves(YuNHrRfybhe, style, rebarBarType, rebarHookType, rebarHookType, circularColumnStory_0.ColumnElement, basisZ, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			}
			catch (Exception ex2)
			{
				LogHelper.Log("[CreateStirrup] Attempt 1 Error: " + ex2.Message);
			}
			if (rebar == null)
			{
				LogHelper.Log("[CreateStirrup] Attempt 1 failed. Attempt 2: StirrupTie + Hooks + RIGHT Orientation");
				try
				{
					rebar = RebarApiCompat.CreateFromCurves(YuNHrRfybhe, style, rebarBarType, rebarHookType, rebarHookType, circularColumnStory_0.ColumnElement, basisZ, curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
				}
				catch (Exception ex3)
				{
					LogHelper.Log("[CreateStirrup] Attempt 2 Error: " + ex3.Message);
				}
			}
			if (rebar == null)
			{
				LogHelper.Log("[CreateStirrup] Curve creation failed. Attempt 3: Find Circular Shape.");
				RebarShape rebarShape2 = null;
				rebarShape2 = rebarShape;
				if (rebarShape2 == null)
				{
					rebarShape2 = AllRebarShapes.FirstOrDefault((RebarShape rebarShape3) => rebarShape3.Name.Contains("M_T3") || rebarShape3.Name.Contains("M_SP") || rebarShape3.Name.Contains("Tron") || rebarShape3.Name.Contains("Circle") || rebarShape3.Name.StartsWith("O") || rebarShape3.Name.Contains("Ring") || rebarShape3.Name.Contains("Spiral") || rebarShape3.Name.Contains("Xoan"));
				}
				if (rebarShape2 != null)
				{
					LogHelper.Log("[CreateStirrup] Found Circular Shape: " + rebarShape2.Name + ". Trying CreateFromRebarShape.");
					try
					{
						XYZ origin = new XYZ(basePoint.X, basePoint.Y, basePoint.Z);
						rebar = Rebar.CreateFromRebarShape(YuNHrRfybhe, rebarShape2, rebarBarType, circularColumnStory_0.ColumnElement, origin, basisX, basisY);
					}
					catch (Exception ex4)
					{
						LogHelper.Log("[CreateStirrup] Attempt 3 Error: " + ex4.Message);
					}
				}
				else
				{
					LogHelper.Log("[CreateStirrup] No Circular Shape found in project.");
				}
			}
			if (rebar == null)
			{
				LogHelper.Log("[CreateStirrup] Standard Fallback.");
				try
				{
					rebar = RebarApiCompat.CreateFromCurves(YuNHrRfybhe, RebarStyle.Standard, rebarBarType, null, null, circularColumnStory_0.ColumnElement, basisZ, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				}
				catch (Exception ex5)
				{
					LogHelper.Log("[CreateStirrup] Attempt 4 Error: " + ex5.Message);
				}
			}
			goto IL_03ca;
			IL_03ca:
			if (rebar == null)
			{
				LogHelper.Log("[CreateStirrup] All attempts failed.");
				return;
			}
			LogHelper.Log($"[CreateStirrup] Success. BarId={rebar.Id}");
			CPXH6MJic1B(circularColumnGroupModel_2, rebar, circularColumnStory_0.LevelName, "Stirrup");
			NHiHQOq0GZK(rebar);
			try
			{
				XYZ basePoint2 = circularColumnStory_0.BasePoint;
				IList<Curve> list = rebar.GetShapeDrivenAccessor().ComputeDrivingCurves();
				if (list.Count > 0)
				{
					BoundingBoxXYZ boundingBoxXYZ = null;
					foreach (Curve item3 in list)
					{
						item3.GetEndPoint(0);
						item3.GetEndPoint(1);
						foreach (XYZ item4 in item3.Tessellate())
						{
							if (boundingBoxXYZ != null)
							{
								double x = Math.Min(boundingBoxXYZ.Min.X, item4.X);
								double y = Math.Min(boundingBoxXYZ.Min.Y, item4.Y);
								double z = Math.Min(boundingBoxXYZ.Min.Z, item4.Z);
								double x2 = Math.Max(boundingBoxXYZ.Max.X, item4.X);
								double y2 = Math.Max(boundingBoxXYZ.Max.Y, item4.Y);
								double z2 = Math.Max(boundingBoxXYZ.Max.Z, item4.Z);
								boundingBoxXYZ.Min = new XYZ(x, y, z);
								boundingBoxXYZ.Max = new XYZ(x2, y2, z2);
							}
							else
							{
								boundingBoxXYZ = new BoundingBoxXYZ
								{
									Min = item4,
									Max = item4
								};
							}
						}
					}
					if (boundingBoxXYZ != null)
					{
						XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
						XYZ xYZ2 = new XYZ(basePoint2.X - xYZ.X, basePoint2.Y - xYZ.Y, 0.0);
						if (!xYZ2.IsZeroLength())
						{
							LogHelper.Log($"[CreateStirrup] Re-centering Rebar. Offset: {xYZ2}");
							ElementTransformUtils.MoveElement(YuNHrRfybhe, rebar.Id, xYZ2);
						}
					}
				}
			}
			catch (Exception ex6)
			{
				LogHelper.Log("[CreateStirrup] Re-centering failed: " + ex6.Message);
			}
			RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
			if (shapeDrivenAccessor == null)
			{
				return;
			}
			double num4 = circularColumnStirrupItem_1.SpacingSupport / 304.8;
			double num5 = circularColumnStirrupItem_1.SpacingCenter / 304.8;
			double num6 = circularColumnMainRebarItem?.BeamDepth ?? circularColumnStory_0.BeamDepthTop;
			double num7 = circularColumnStory_0.Height;
			BoundingBoxXYZ boundingBoxXYZ2 = circularColumnStory_0.ColumnElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ2 != null)
			{
				num7 = (boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z) * 304.8;
			}
			double num8 = num7 - num6;
			double stirrupOffset = circularColumnGroupModel_2.StirrupOffset;
			double num9 = num8 - 2.0 * stirrupOffset;
			double num10 = num9 / 304.8;
			if (num10 > 0.0)
			{
				LogHelper.Log($"[CreateStirrup] ClearHeight={num8}mm, Offset={stirrupOffset}mm, EffectiveHeight={num9}mm");
				double z3 = basePoint.Z;
				double num11 = basePoint.Z + num7 / 304.8;
				if (boundingBoxXYZ2 != null)
				{
					z3 = boundingBoxXYZ2.Min.Z;
					num11 = boundingBoxXYZ2.Max.Z;
				}
				double num12 = z3 + stirrupOffset / 304.8;
				double num13 = num11 - num6 / 304.8 - stirrupOffset / 304.8;
				LogHelper.Log($"[CreateStirrup] ActualColBase={z3 * 304.8:F0}mm, BottomZ={num12 * 304.8:F0}mm, TopZ={num13 * 304.8:F0}mm");
				double num14 = ((Element)rebar).get_BoundingBox((Autodesk.Revit.DB.View)null)?.Min.Z ?? basePoint.Z;
				LogHelper.Log($"[CreateStirrup] Stirrup Z before move: {num14 * 304.8:F0}mm");
				double num15 = num12 - num14;
				if (!(Math.Abs(num15) <= 0.001))
				{
					ElementTransformUtils.MoveElement(YuNHrRfybhe, rebar.Id, new XYZ(0.0, 0.0, num15));
					LogHelper.Log($"[CreateStirrup] Moved Z by {num15 * 304.8:F0}mm to reach bottomZ");
				}
				Action<Rebar> action = (Rebar rBar) =>
				{
					try
					{
						double value = queZjDNGq0V * 2.0;
						string[] array = new string[7] { "A", "B", "Diameter", "Bar Diameter", "R", "Radius", "D" };
						foreach (string text in array)
						{
							Parameter parameter = rBar.LookupParameter(text);
							if (parameter != null && !parameter.IsReadOnly)
							{
								if (!(text == "R") && !(text == "Radius"))
								{
									parameter.Set(value);
								}
								else
								{
									parameter.Set(queZjDNGq0V);
								}
							}
						}
					}
					catch (Exception ex10)
					{
						LogHelper.Log("[CreateStirrup] Sizing error: " + ex10.Message);
					}
				};
				action(rebar);
				if (flag)
				{
					p8YHQt9Wi0c(circularColumnGroupModel_2, circularColumnStory_0, circularColumnStirrupItem_1, rebar, shapeDrivenAccessor, num10, num4, num5, action);
				}
				else if (!circularColumnStirrupItem_1.IsUniform)
				{
					LogHelper.Log((!circularColumnStirrupItem_1.IsThreeZone) ? "[CreateStirrup] Applying 2-Zone Distribution." : "[CreateStirrup] Applying 3-Zone Distribution.");
					try
					{
						double num16 = ((circularColumnGroupModel_2.SupportZoneDivisor <= 0.0) ? 4.0 : circularColumnGroupModel_2.SupportZoneDivisor);
						double num17 = num10 / num16;
						if (circularColumnGroupModel_2.StirrupZoneRounding > 0)
						{
							double num18 = (double)circularColumnGroupModel_2.StirrupZoneRounding / 304.8;
							num17 = Math.Ceiling(num17 / num18) * num18;
						}
						double val = (circularColumnStirrupItem_1.IsThreeZone ? (num10 / 2.0) : num10);
						num17 = Math.Min(num17, val);
						double num19 = (circularColumnStirrupItem_1.IsThreeZone ? num17 : 0.0);
						double num20 = num10 - num17 - num19;
						shapeDrivenAccessor.SetLayoutAsMaximumSpacing(num4, num17, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						if (!(num20 <= 1E-06))
						{
							XYZ translation = new XYZ(0.0, 0.0, num17);
							ICollection<ElementId> collection = ElementTransformUtils.CopyElement(YuNHrRfybhe, rebar.Id, translation);
							if (collection.Count > 0 && YuNHrRfybhe.GetElement(collection.First()) is Rebar rebar2)
							{
								rebar2.SetHostId(YuNHrRfybhe, circularColumnStory_0.ColumnElement.Id);
								using (RebarShapeDrivenAccessor rebarShapeDrivenAccessor = rebar2.GetShapeDrivenAccessor())
								{
									rebarShapeDrivenAccessor.SetLayoutAsMaximumSpacing(num5, num20, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
								}
								action(rebar2);
								CPXH6MJic1B(circularColumnGroupModel_2, rebar2, circularColumnStory_0.LevelName, "Stirrup");
								NHiHQOq0GZK(rebar2);
							}
						}
						if (circularColumnStirrupItem_1.IsThreeZone && num19 > 1E-06)
						{
							XYZ translation2 = new XYZ(0.0, 0.0, num17 + num20);
							ICollection<ElementId> collection2 = ElementTransformUtils.CopyElement(YuNHrRfybhe, rebar.Id, translation2);
							if (collection2.Count > 0 && YuNHrRfybhe.GetElement(collection2.First()) is Rebar rebar3)
							{
								rebar3.SetHostId(YuNHrRfybhe, circularColumnStory_0.ColumnElement.Id);
								using (RebarShapeDrivenAccessor rebarShapeDrivenAccessor2 = rebar3.GetShapeDrivenAccessor())
								{
									rebarShapeDrivenAccessor2.SetLayoutAsMaximumSpacing(num4, num19, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
								}
								action(rebar3);
								CPXH6MJic1B(circularColumnGroupModel_2, rebar3, circularColumnStory_0.LevelName, "Stirrup");
								NHiHQOq0GZK(rebar3);
							}
						}
					}
					catch (Exception ex7)
					{
						LogHelper.Log("[CreateStirrup] Zone distribution failed: " + ex7.Message);
						LogHelper.Log("[CreateStirrup] Skipping distribution for this shape.");
					}
				}
				else
				{
					try
					{
						shapeDrivenAccessor.SetLayoutAsMaximumSpacing((num4 <= 0.0) ? num5 : num4, num10, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
					catch (Exception ex8)
					{
						LogHelper.Log("[CreateStirrup] SetLayoutAsMaximumSpacing failed (possibly spiral shape): " + ex8.Message);
						LogHelper.Log("[CreateStirrup] Skipping distribution for this shape.");
					}
				}
				if (circularColumnGroupModel_2.EnableBeamJointStirrups && num6 > 0.0)
				{
					bXOHQdjhr2c(circularColumnGroupModel_2, circularColumnStory_0, rebar, num12, num11, num6 / 304.8, num4, flag, action);
				}
			}
			else
			{
				LogHelper.Log("[CreateStirrup] Effective Height <= 0. Aborting distribution.");
			}
		}
		catch (Exception ex9)
		{
			LogHelper.dJPnYzDI6v1("[CreateStirrup] Exception", ex9);
		}
	}

	private void bXOHQdjhr2c(CircularColumnGroupModel circularColumnGroupModel_2, CircularColumnStory circularColumnStory_0, Rebar rebar_0, double double_8, double double_9, double double_10, double double_11, bool bool_13, Action<Rebar> action_3)
	{
		try
		{
			double num = UnitUtils.ConvertToInternalUnits(50.0, UnitTypeId.Millimeters);
			double num2 = double_10 - 2.0 * num;
			if (num2 > 1E-06)
			{
				double num3 = UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters);
				double num4 = ((double_11 <= 0.0) ? num3 : double_11);
				double num5 = double_9 - double_10 + num;
				double z = num5 - double_8;
				Rebar rebar = (from elementId_0 in ElementTransformUtils.CopyElement(YuNHrRfybhe, rebar_0.Id, new XYZ(0.0, 0.0, z))
					select YuNHrRfybhe.GetElement(elementId_0) as Rebar).FirstOrDefault((Rebar item) => item != null);
				if (rebar == null)
				{
					throw new System.InvalidOperationException("Khong tao duoc dai vung dam giao.");
				}
				rebar.SetHostId(YuNHrRfybhe, circularColumnStory_0.ColumnElement.Id);
				using (RebarShapeDrivenAccessor rebarShapeDrivenAccessor = rebar.GetShapeDrivenAccessor())
				{
					if (!bool_13)
					{
						rebarShapeDrivenAccessor.SetLayoutAsMaximumSpacing(num4, num2, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
					else
					{
						DFaH6nbCQqM(rebarShapeDrivenAccessor, num4, num2, circularColumnGroupModel_2.SpiralBaseFinishingTurns, circularColumnGroupModel_2.SpiralTopFinishingTurns);
					}
				}
				action_3(rebar);
				CPXH6MJic1B(circularColumnGroupModel_2, rebar, circularColumnStory_0.LevelName, "Stirrup");
				NHiHQOq0GZK(rebar);
				LogHelper.Log($"[STIRRUP-JOINT-CIRCULAR] {circularColumnStory_0.LevelName}: loai={((!bool_13) ? "dai tron" : "dai xoan")}, Hb={rLuH6VgJTTF(double_10):F0}mm, Zbot={rLuH6VgJTTF(num5):F0}mm, H={rLuH6VgJTTF(num2):F0}mm, buoc={rLuH6VgJTTF(num4):F0}mm, chuaDau=50mm.");
			}
			else
			{
				LogHelper.Log($"[STIRRUP-JOINT-CIRCULAR] {circularColumnStory_0.LevelName}: bo qua, Hb={rLuH6VgJTTF(double_10):F0}mm khong du chieu cao sau khi chua 2x50mm.");
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("[STIRRUP-JOINT-CIRCULAR] " + circularColumnStory_0?.LevelName + ": loi tao dai vung dam giao: " + ex.Message);
		}
	}

	private static bool aM9HQpjdgM1(object object_1)
	{
		if (object_1 != null)
		{
			try
			{
				using RebarShapeDefinition rebarShapeDefinition = ((RebarShape)object_1).GetRebarShapeDefinition();
				return rebarShapeDefinition is RebarShapeDefinitionByArc rebarShapeDefinitionByArc && rebarShapeDefinitionByArc.Type == RebarShapeDefinitionByArcType.Spiral;
			}
			catch (Exception ex)
			{
				LogHelper.Log("[CreateStirrup] Cannot inspect shape '" + ((Element)object_1).Name + "': " + ex.Message);
				return false;
			}
		}
		return false;
	}

	private void p8YHQt9Wi0c(CircularColumnGroupModel circularColumnGroupModel_2, CircularColumnStory circularColumnStory_0, CircularColumnStirrupItem circularColumnStirrupItem_1, Rebar rebar_0, RebarShapeDrivenAccessor rebarShapeDrivenAccessor_0, double double_8, double double_9, double double_10, Action<Rebar> action_3)
	{
		if (!(double_8 > 0.0))
		{
			return;
		}
		double num = UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters);
		double_9 = ((double_9 <= 0.0) ? num : double_9);
		double_10 = ((double_10 <= 0.0) ? double_9 : double_10);
		if (!circularColumnStirrupItem_1.IsUniform)
		{
			double num2 = ((circularColumnGroupModel_2.SupportZoneDivisor <= 0.0) ? 4.0 : circularColumnGroupModel_2.SupportZoneDivisor);
			double num3 = double_8 / num2;
			if (circularColumnGroupModel_2.StirrupZoneRounding > 0)
			{
				double num4 = UnitUtils.ConvertToInternalUnits(circularColumnGroupModel_2.StirrupZoneRounding, UnitTypeId.Millimeters);
				num3 = Math.Ceiling(num3 / num4) * num4;
			}
			double val = ((!circularColumnStirrupItem_1.IsThreeZone) ? double_8 : (double_8 / 2.0));
			num3 = Math.Min(num3, val);
			double num5 = ((!circularColumnStirrupItem_1.IsThreeZone) ? (double_8 - num3) : (double_8 - 2.0 * num3));
			DFaH6nbCQqM(rebarShapeDrivenAccessor_0, double_9, num3, circularColumnGroupModel_2.SpiralBaseFinishingTurns, circularColumnGroupModel_2.SpiralTopFinishingTurns);
			LogHelper.Log($"[CreateStirrup] Spiral bottom: H={rLuH6VgJTTF(num3):F0}mm, pitch={rLuH6VgJTTF(double_9):F0}mm");
			if (!(num5 <= 1E-06))
			{
				PHjHQzVjYDT(circularColumnGroupModel_2, circularColumnStory_0, rebar_0, num3, num5, double_10, action_3, "center");
			}
			if (circularColumnStirrupItem_1.IsThreeZone && num3 > 1E-06)
			{
				PHjHQzVjYDT(circularColumnGroupModel_2, circularColumnStory_0, rebar_0, num3 + num5, num3, double_9, action_3, "top");
			}
		}
		else
		{
			DFaH6nbCQqM(rebarShapeDrivenAccessor_0, double_9, double_8, circularColumnGroupModel_2.SpiralBaseFinishingTurns, circularColumnGroupModel_2.SpiralTopFinishingTurns);
			LogHelper.Log($"[CreateStirrup] Spiral uniform: H={rLuH6VgJTTF(double_8):F0}mm, pitch={rLuH6VgJTTF(double_9):F0}mm");
		}
	}

	private void PHjHQzVjYDT(CircularColumnGroupModel circularColumnGroupModel_2, CircularColumnStory circularColumnStory_0, Rebar rebar_0, double double_8, double double_9, double double_10, Action<Rebar> action_3, string string_12)
	{
		Rebar rebar = (from elementId_0 in ElementTransformUtils.CopyElement(YuNHrRfybhe, rebar_0.Id, new XYZ(0.0, 0.0, double_8))
			select YuNHrRfybhe.GetElement(elementId_0) as Rebar).FirstOrDefault((Rebar x) => x != null);
		if (rebar != null)
		{
			rebar.SetHostId(YuNHrRfybhe, circularColumnStory_0.ColumnElement.Id);
			using (RebarShapeDrivenAccessor rebarShapeDrivenAccessor_ = rebar.GetShapeDrivenAccessor())
			{
				DFaH6nbCQqM(rebarShapeDrivenAccessor_, double_10, double_9, circularColumnGroupModel_2.SpiralBaseFinishingTurns, circularColumnGroupModel_2.SpiralTopFinishingTurns);
			}
			action_3(rebar);
			CPXH6MJic1B(circularColumnGroupModel_2, rebar, circularColumnStory_0.LevelName, "Stirrup");
			NHiHQOq0GZK(rebar);
			LogHelper.Log($"[CreateStirrup] Spiral {string_12}: H={rLuH6VgJTTF(double_9):F0}mm, pitch={rLuH6VgJTTF(double_10):F0}mm");
			return;
		}
		throw new System.InvalidOperationException("Cannot create spiral " + string_12 + " zone.");
	}

	private static double rLuH6VgJTTF(double double_8)
	{
		return UnitUtils.ConvertFromInternalUnits(double_8, UnitTypeId.Millimeters);
	}

	private static void DFaH6nbCQqM(RebarShapeDrivenAccessor rebarShapeDrivenAccessor_0, double double_8, double double_9, int int_2, int int_3)
	{
		if (rebarShapeDrivenAccessor_0 != null)
		{
			if (double_8 > 0.0)
			{
				if (double_9 <= 0.0)
				{
					throw new System.ArgumentOutOfRangeException("heightFt");
				}
				rebarShapeDrivenAccessor_0.Pitch = double_8;
				rebarShapeDrivenAccessor_0.Height = double_9;
				rebarShapeDrivenAccessor_0.BaseFinishingTurns = Math.Max(0, int_2);
				rebarShapeDrivenAccessor_0.TopFinishingTurns = Math.Max(0, int_3);
				LogHelper.Log($"[CreateStirrup] Spiral finishing turns: base={rebarShapeDrivenAccessor_0.BaseFinishingTurns}, top={rebarShapeDrivenAccessor_0.TopFinishingTurns}");
				return;
			}
			throw new System.ArgumentOutOfRangeException("pitchFt");
		}
		throw new System.ArgumentNullException("accessor");
	}

	private double vhlH6s8ZBfv(Element element_0, double double_8)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ != null)
			{
				double l7GZjvEx88R = boundingBoxXYZ.Max.Z;
				double z = boundingBoxXYZ.Min.Z;
				double iNTZjBhNvNn = 0.49212598425196846;
				XYZ minimumPoint = new XYZ(boundingBoxXYZ.Min.X - 0.1, boundingBoxXYZ.Min.Y - 0.1, l7GZjvEx88R - iNTZjBhNvNn);
				XYZ maximumPoint = new XYZ(boundingBoxXYZ.Max.X + 0.1, boundingBoxXYZ.Max.Y + 0.1, l7GZjvEx88R + iNTZjBhNvNn);
				BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(minimumPoint, maximumPoint));
				if (new FilteredElementCollector(YuNHrRfybhe).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().WherePasses(filter)
					.Any((Element f) =>
					{
						BoundingBoxXYZ boundingBoxXYZ3 = f.get_BoundingBox((Autodesk.Revit.DB.View)null);
						return boundingBoxXYZ3 != null && Math.Abs(boundingBoxXYZ3.Max.Z - l7GZjvEx88R) <= iNTZjBhNvNn;
					}))
				{
					return 0.0;
				}
				List<Element> list = new FilteredElementCollector(YuNHrRfybhe).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming).WherePasses(filter)
					.ToList();
				double num = 0.0;
				foreach (Element item in list)
				{
					BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (boundingBoxXYZ2 == null || Math.Abs(boundingBoxXYZ2.Max.Z - l7GZjvEx88R) > iNTZjBhNvNn || boundingBoxXYZ2.Max.Z <= z + 125.0 / 762.0)
					{
						continue;
					}
					double num2 = 0.0;
					if (YuNHrRfybhe.GetElement(item.GetTypeId()) is ElementType elementType)
					{
						Parameter parameter = elementType.LookupParameter("h") ?? elementType.LookupParameter("d") ?? elementType.LookupParameter("Depth") ?? elementType.LookupParameter("Height") ?? elementType.LookupParameter("Chiều cao");
						if (parameter != null)
						{
							num2 = parameter.AsDouble() * 304.8;
						}
					}
					if (!(num2 > 0.0))
					{
						num2 = (boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z) * 304.8;
					}
					if (num2 > num)
					{
						num = num2;
					}
				}
				return num;
			}
			return 0.0;
		}
		catch
		{
			return 0.0;
		}
	}

	private double dttH6HWe5CW(Element element_0, double double_8)
	{
		try
		{
			if (element_0 != null)
			{
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
				if (boundingBoxXYZ == null)
				{
					return 0.0;
				}
				double num = 250.0 / 381.0;
				XYZ minimumPoint = new XYZ(boundingBoxXYZ.Min.X - 0.2, boundingBoxXYZ.Min.Y - 0.2, double_8 - 6.5);
				XYZ maximumPoint = new XYZ(boundingBoxXYZ.Max.X + 0.2, boundingBoxXYZ.Max.Y + 0.2, double_8 + num);
				BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(minimumPoint, maximumPoint));
				ElementMulticategoryFilter filter2 = new ElementMulticategoryFilter(new List<BuiltInCategory>
				{
					BuiltInCategory.OST_StructuralFoundation,
					BuiltInCategory.OST_Floors
				});
				List<Element> list = new FilteredElementCollector(YuNHrRfybhe).WhereElementIsNotElementType().WherePasses(filter2).WherePasses(filter)
					.ToList();
				if (list.Count != 0)
				{
					Element element = null;
					FoundationSolidDetectionResult foundationSolidDetectionResult = null;
					FoundationSolidInfo foundationSolidInfo2 = null;
					double num2 = double.MaxValue;
					foreach (Element item in list)
					{
						FoundationSolidDetectionResult foundationSolidDetectionResult2 = FoundationSolidDetector.VJNiNvlqLiZ(item);
						FoundationSolidInfo foundationSolidInfo3 = foundationSolidDetectionResult2?.Selected;
						if (foundationSolidInfo3 != null && !(foundationSolidInfo3.ThicknessMm < 200.0) && !(Math.Max(foundationSolidInfo3.LengthMm, foundationSolidInfo3.WidthMm) < foundationSolidInfo3.ThicknessMm * 0.65))
						{
							double num3 = Math.Abs(foundationSolidInfo3.MaxZ - double_8);
							if (!(num3 > num) && num3 < num2)
							{
								num2 = num3;
								element = item;
								foundationSolidDetectionResult = foundationSolidDetectionResult2;
								foundationSolidInfo2 = foundationSolidInfo3;
							}
						}
					}
					if (foundationSolidInfo2 != null && element != null)
					{
						double num4 = Math.Round(foundationSolidInfo2.ThicknessMm);
						bool flag;
						if (!(flag = foundationSolidDetectionResult.Candidates.Any((FoundationSolidInfo c) => c.Role == FoundationSolidRole.Pile)))
						{
							string text = (foundationSolidInfo2.SubcategoryName + " " + element.Name + " " + (element as FamilyInstance)?.Symbol?.FamilyName).ToUpperInvariant();
							if (text.Contains("COC") || text.Contains("CỌC") || text.Contains("PILE") || text.Contains("DAIMONG") || text.Contains("ĐÀI") || text.Contains("PC"))
							{
								flag = true;
							}
						}
						if (!flag)
						{
							XYZ minimumPoint2 = new XYZ(foundationSolidInfo2.MinX, foundationSolidInfo2.MinY, foundationSolidInfo2.MinZ - 3.0);
							XYZ maximumPoint2 = new XYZ(foundationSolidInfo2.MaxX, foundationSolidInfo2.MaxY, foundationSolidInfo2.MinZ + 0.8);
							BoundingBoxIntersectsFilter filter3 = new BoundingBoxIntersectsFilter(new Outline(minimumPoint2, maximumPoint2));
							foreach (Element item2 in new FilteredElementCollector(YuNHrRfybhe).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().WherePasses(filter3)
								.ToList())
							{
								if (item2.Id.bqynAg4Pog4() == element.Id.bqynAg4Pog4())
								{
									continue;
								}
								BoundingBoxXYZ boundingBoxXYZ2 = item2.get_BoundingBox((Autodesk.Revit.DB.View)null);
								if (boundingBoxXYZ2 != null)
								{
									double num5 = (boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z) * 304.8;
									double num6 = Math.Max(boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y - boundingBoxXYZ2.Min.Y) * 304.8;
									if (boundingBoxXYZ2.Min.Z < foundationSolidInfo2.MinZ - 625.0 / 762.0 && !(num5 <= num6 * 1.2))
									{
										flag = true;
										break;
									}
								}
							}
						}
						double num7 = ((!flag) ? 50.0 : 130.0);
						double num8 = num4 - num7;
						return (num8 <= 50.0) ? num4 : num8;
					}
					return 0.0;
				}
				return 0.0;
			}
			return 0.0;
		}
		catch
		{
			return 0.0;
		}
	}

	private double RsEH6UoKL5X(Element element_0, double double_8)
	{
		if (YuNHrRfybhe == null || element_0 == null)
		{
			return 0.0;
		}
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ == null)
			{
				return 0.0;
			}
			double num = 0.15;
			XYZ minimumPoint = new XYZ(boundingBoxXYZ.Min.X - num, boundingBoxXYZ.Min.Y - num, double_8 - 0.35);
			XYZ maximumPoint = new XYZ(boundingBoxXYZ.Max.X + num, boundingBoxXYZ.Max.Y + num, double_8 + 0.15);
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(minimumPoint, maximumPoint));
			List<Element> list = new FilteredElementCollector(YuNHrRfybhe).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming).WherePasses(filter)
				.ToList();
			double num2 = 0.0;
			foreach (Element item in list)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox((Autodesk.Revit.DB.View)null);
				if (boundingBoxXYZ2 != null && !(boundingBoxXYZ2.Max.X < boundingBoxXYZ.Min.X - 0.05) && boundingBoxXYZ2.Min.X <= boundingBoxXYZ.Max.X + 0.05 && boundingBoxXYZ2.Max.Y >= boundingBoxXYZ.Min.Y - 0.05 && boundingBoxXYZ2.Min.Y <= boundingBoxXYZ.Max.Y + 0.05 && !(boundingBoxXYZ2.Min.Z >= double_8 - 100.0 / 381.0))
				{
					double val = (boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z) * 304.8;
					double val2 = (double_8 - boundingBoxXYZ2.Min.Z) * 304.8;
					double num3 = Math.Min(val, val2);
					if (num3 > num2)
					{
						num2 = num3;
					}
				}
			}
			if (num2 >= 120.0)
			{
				double num4 = num2 - 50.0;
				return (num4 < 120.0) ? Math.Round(num2) : Math.Round(num4);
			}
			return 0.0;
		}
		catch
		{
			return 0.0;
		}
	}

	private void eLMH6LfMbWM(CircularColumnGroupModel circularColumnGroupModel_2, CircularColumnStory circularColumnStory_0, CircularColumnLinkStirrupItem circularColumnLinkStirrupItem_1)
	{
		LogHelper.Log($"[CreateStructuralStirrups] Story {circularColumnStory_0.LevelName}: PairsCount={circularColumnLinkStirrupItem_1.DefinedPairs.Count}");
		if (circularColumnLinkStirrupItem_1.DefinedPairs.Count == 0)
		{
			return;
		}
		try
		{
			RebarBarType rebarBarType = AllRebarTypes.FirstOrDefault((RebarBarType rebarBarType4) => rebarBarType4.Name == circularColumnLinkStirrupItem_1.Diameter);
			if (rebarBarType != null)
			{
				double num = rebarBarType.XyyndMBU1Rg();
				RebarHookType rebarHookType = AllHookTypes.FirstOrDefault((RebarHookType rebarHookType2) => rebarHookType2.Name.Contains("135")) ?? AllHookTypes.FirstOrDefault((RebarHookType rebarHookType2) => rebarHookType2.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
				XYZ basePoint = circularColumnStory_0.BasePoint;
				double num2 = circularColumnStory_0.Diameter / 304.8;
				CircularColumnMainRebarItem CEcZj2eGQyb = circularColumnGroupModel_2.MainRebarList.FirstOrDefault((CircularColumnMainRebarItem m) => m.StoryIndex == circularColumnStory_0.Index);
				double num3 = ((CEcZj2eGQyb != null) ? CEcZj2eGQyb.Cover : circularColumnGroupModel_2.Cover) / 304.8;
				double num4 = 0.033;
				CircularColumnStirrupItem JIpZj0V8V7E = circularColumnGroupModel_2.StirrupList.FirstOrDefault((CircularColumnStirrupItem s) => s.StoryIndex == circularColumnStory_0.Index);
				RebarBarType rebarBarType2 = ((JIpZj0V8V7E == null) ? null : AllRebarTypes.FirstOrDefault((RebarBarType rebarBarType4) => rebarBarType4.Name == JIpZj0V8V7E.Diameter));
				if (rebarBarType2 != null)
				{
					num4 = rebarBarType2.XyyndMBU1Rg();
				}
				double num5 = 0.066;
				RebarBarType rebarBarType3 = ((CEcZj2eGQyb == null) ? null : AllRebarTypes.FirstOrDefault((RebarBarType rebarBarType4) => rebarBarType4.Name == CEcZj2eGQyb.Diameter));
				if (rebarBarType3 != null)
				{
					num5 = rebarBarType3.XyyndMBU1Rg();
				}
				double num6 = num2 / 2.0 - num3 - num4 - num5 / 2.0;
				double z = basePoint.Z;
				double num7 = basePoint.Z + circularColumnStory_0.Height / 304.8;
				BoundingBoxXYZ boundingBoxXYZ = circularColumnStory_0.ColumnElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
				if (boundingBoxXYZ != null)
				{
					z = boundingBoxXYZ.Min.Z;
					num7 = boundingBoxXYZ.Max.Z;
				}
				double num8 = ((CEcZj2eGQyb != null) ? CEcZj2eGQyb.BeamDepth : circularColumnStory_0.BeamDepthTop) / 304.8;
				double num9 = circularColumnGroupModel_2.StirrupOffset / 304.8;
				double num10 = z + num9;
				double num11 = num7 - num8 - num9 - num10;
				double num12 = circularColumnLinkStirrupItem_1.Spacing / 304.8;
				int num13 = CEcZj2eGQyb?.TotalQuantity ?? 6;
				double num14 = Math.PI * 2.0 / (double)num13;
				double num15 = -Math.PI / 2.0;
				{
					foreach (var (num16, num17) in circularColumnLinkStirrupItem_1.DefinedPairs)
					{
						if (num16 >= num13 || num17 >= num13)
						{
							continue;
						}
						double num18 = num15 + (double)num16 * num14;
						double num19 = num15 + (double)num17 * num14;
						double x = num6 * Math.Cos(num18);
						double y = num6 * Math.Sin(num18);
						double x2 = num6 * Math.Cos(num19);
						double y2 = num6 * Math.Sin(num19);
						XYZ xYZ = new XYZ(x, y, 0.0);
						XYZ xYZ2 = new XYZ(x2, y2, 0.0);
						XYZ xYZ3 = xYZ2 - xYZ;
						if (xYZ3.IsZeroLength())
						{
							continue;
						}
						xYZ3 = xYZ3.Normalize();
						XYZ xYZ4 = xYZ3.CrossProduct(XYZ.BasisZ);
						double num20 = num5 / 2.0 + num / 2.0;
						XYZ xYZ5 = xYZ4 * num20;
						XYZ xYZ6 = xYZ + xYZ5;
						double num21 = num2 / 2.0 - num3;
						double num22 = 1.0;
						double num23 = 2.0 * xYZ6.DotProduct(xYZ3);
						double num24 = xYZ6.DotProduct(xYZ6) - num21 * num21;
						double num25 = num23 * num23 - 4.0 * num24;
						XYZ xYZ7;
						XYZ xYZ8;
						if (num25 < 0.0)
						{
							xYZ7 = xYZ;
							xYZ8 = xYZ2;
						}
						else
						{
							double num26 = (0.0 - num23 - Math.Sqrt(num25)) / (2.0 * num22);
							double num27 = (0.0 - num23 + Math.Sqrt(num25)) / (2.0 * num22);
							xYZ7 = xYZ6 + xYZ3 * num26;
							xYZ8 = xYZ6 + xYZ3 * num27;
						}
						bool flag = circularColumnLinkStirrupItem_1.kPenwagDFdJ(num16, num17);
						List<Curve> list = new List<Curve>();
						if (flag)
						{
							double num28 = num5 / 2.0 + num / 2.0;
							double num29 = num28;
							XYZ xYZ9 = xYZ - xYZ3 * num29 + xYZ4 * num28;
							XYZ xYZ10 = xYZ2 + xYZ3 * num29 + xYZ4 * num28;
							XYZ xYZ11 = xYZ2 + xYZ3 * num29 - xYZ4 * num28;
							XYZ xYZ12 = xYZ - xYZ3 * num29 - xYZ4 * num28;
							XYZ xYZ13 = new XYZ(basePoint.X + xYZ9.X, basePoint.Y + xYZ9.Y, num10);
							XYZ xYZ14 = new XYZ(basePoint.X + xYZ10.X, basePoint.Y + xYZ10.Y, num10);
							XYZ xYZ15 = new XYZ(basePoint.X + xYZ11.X, basePoint.Y + xYZ11.Y, num10);
							XYZ xYZ16 = new XYZ(basePoint.X + xYZ12.X, basePoint.Y + xYZ12.Y, num10);
							list.Add(Line.CreateBound(xYZ13, xYZ14));
							list.Add(Line.CreateBound(xYZ14, xYZ15));
							list.Add(Line.CreateBound(xYZ15, xYZ16));
							list.Add(Line.CreateBound(xYZ16, xYZ13));
						}
						else
						{
							XYZ endpoint = new XYZ(basePoint.X + xYZ7.X, basePoint.Y + xYZ7.Y, num10);
							XYZ endpoint2 = new XYZ(basePoint.X + xYZ8.X, basePoint.Y + xYZ8.Y, num10);
							list.Add(Line.CreateBound(endpoint, endpoint2));
						}
						XYZ basisZ = XYZ.BasisZ;
						try
						{
							Rebar rebar = RebarApiCompat.CreateFromCurves(YuNHrRfybhe, RebarStyle.StirrupTie, rebarBarType, rebarHookType, rebarHookType, circularColumnStory_0.ColumnElement, basisZ, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
							CPXH6MJic1B(circularColumnGroupModel_2, rebar, circularColumnStory_0.LevelName, "StructuralStirrup");
							if (rebar == null || !(num11 > 0.0) || !(num12 > 0.0))
							{
								continue;
							}
							BoundingBoxXYZ boundingBoxXYZ2 = ((Element)rebar).get_BoundingBox((Autodesk.Revit.DB.View)null);
							if (boundingBoxXYZ2 != null)
							{
								double z2 = boundingBoxXYZ2.Min.Z;
								double num30 = num10 - z2;
								if (!(Math.Abs(num30) <= 0.001))
								{
									ElementTransformUtils.MoveElement(YuNHrRfybhe, rebar.Id, new XYZ(0.0, 0.0, num30));
								}
							}
							NHiHQOq0GZK(rebar);
							rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(num12, num11, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
							LogHelper.Log($"[CreateStructuralStirrups] Created tie {num16}-{num17} with {(int)(num11 / num12 + 1.0)} bars");
						}
						catch (Exception ex)
						{
							LogHelper.Log($"[CreateStructuralStirrups] Tie {num16}-{num17} failed: {ex.Message}");
						}
					}
					return;
				}
			}
			LogHelper.Log("[CreateStructuralStirrups] BarType '" + circularColumnLinkStirrupItem_1.Diameter + "' not found.");
		}
		catch (Exception ex2)
		{
			LogHelper.Log("[CreateStructuralStirrups] Error: " + ex2.Message);
		}
	}

	public void UvDH6CUSbH4(Point point_0)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!IsStructuralTabSelected)
		{
			return;
		}
		double num = 10.0;
		int num2 = -1;
		for (int i = 0; i < fmHHXTQiJAu.Count; i++)
		{
			Point val = fmHHXTQiJAu[i];
			if (!(Math.Abs(val.X - point_0.X) >= num) && Math.Abs(val.Y - point_0.Y) < num)
			{
				num2 = i;
				break;
			}
		}
		if (num2 != -1)
		{
			if (!SifHX36iaZq.Contains(num2))
			{
				SifHX36iaZq.Add(num2);
			}
			else
			{
				SifHX36iaZq.Remove(num2);
			}
			if (SifHX36iaZq.Count == 2)
			{
				el1H6i8xdG4();
				SifHX36iaZq.Clear();
			}
			DrawSection(pI9HXcrfFM3);
		}
	}

	private void el1H6i8xdG4()
	{
		if (SelectedStructuralStirrup != null && SifHX36iaZq.Count == 2)
		{
			SelectedStructuralStirrup.mOEnwKA2LCk(SifHX36iaZq[0], SifHX36iaZq[1]);
			BkjHQMNC223("Model");
		}
	}

	private void dy5H6eJIQnr()
	{
		if (SelectedStructuralStirrup != null)
		{
			SelectedStructuralStirrup.IWinw4KBY92();
			DrawSection(pI9HXcrfFM3);
		}
	}

	private void TbsH6lVMIYt()
	{
		LogHelper.Log("[CopyStructuralStirrupToAll] Command Triggered.");
		if (SelectedStructuralStirrup != null)
		{
			StorySelectionWindow storySelectionWindow = new StorySelectionWindow(sRLHrvnL1GT.Stories.Select((CircularColumnStory s) => s.LevelName).ToList(), SelectedStructuralStirrup.StoryName);
			if (storySelectionWindow.ShowDialog() != true)
			{
				return;
			}
			List<string> list = (from s in storySelectionWindow.Stories
				where s.IsSelected
				select s.Name).ToList();
			LogHelper.Log($"[CopyStructuralStirrupToAll] Copying to {list.Count} stories.");
			foreach (CircularColumnLinkStirrupItem structuralStirrup in sRLHrvnL1GT.StructuralStirrupList)
			{
				if (structuralStirrup.StoryIndex != SelectedStructuralStirrup.StoryIndex && list.Contains(structuralStirrup.StoryName))
				{
					structuralStirrup.Diameter = SelectedStructuralStirrup.Diameter;
					structuralStirrup.Spacing = SelectedStructuralStirrup.Spacing;
					structuralStirrup.FKynwkf2ujH(SelectedStructuralStirrup.DefinedPairs, SelectedStructuralStirrup.DefinedPairs.Select(((int, int) valueTuple_0) => SelectedStructuralStirrup.kPenwagDFdJ(valueTuple_0.Item1, valueTuple_0.Item2)));
				}
			}
			BkjHQMNC223("Model");
			UpdateCanvas();
		}
		else
		{
			LogHelper.Log("[CopyStructuralStirrupToAll] SelectedStructuralStirrup is NULL.");
		}
	}

	private void CPXH6MJic1B(CircularColumnGroupModel circularColumnGroupModel_2, Rebar rebar_0, string string_12, string string_13)
	{
		if (rebar_0 == null)
		{
			return;
		}
		try
		{
			if (!string.IsNullOrEmpty(circularColumnGroupModel_2.SelectedLevelParameter))
			{
				Parameter parameter = rebar_0.LookupParameter(circularColumnGroupModel_2.SelectedLevelParameter);
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(string_12);
				}
			}
			if (!string.IsNullOrEmpty(circularColumnGroupModel_2.SelectedLayerParameter))
			{
				Parameter parameter2 = rebar_0.LookupParameter(circularColumnGroupModel_2.SelectedLayerParameter);
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					parameter2.Set(string_13);
				}
			}
			if (circularColumnGroupModel_2.EnableAutoPartition && !string.IsNullOrEmpty(circularColumnGroupModel_2.HostMark))
			{
				Parameter parameter3 = ((Element)rebar_0).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM);
				if (parameter3 != null && !parameter3.IsReadOnly)
				{
					parameter3.Set(circularColumnGroupModel_2.HostMark);
				}
			}
			if (string.IsNullOrEmpty(circularColumnGroupModel_2.SelectedQuantityParameter) || !(string_13 == "MainRebar"))
			{
				return;
			}
			CircularColumnMainRebarItem circularColumnMainRebarItem = circularColumnGroupModel_2.MainRebarList.FirstOrDefault((CircularColumnMainRebarItem m) => m.StoryName == string_12);
			if (circularColumnMainRebarItem == null)
			{
				return;
			}
			Parameter parameter4 = rebar_0.LookupParameter(circularColumnGroupModel_2.SelectedQuantityParameter);
			if (parameter4 == null || parameter4.IsReadOnly)
			{
				return;
			}
			if (parameter4.StorageType != StorageType.String)
			{
				if (parameter4.StorageType != StorageType.Integer)
				{
					if (parameter4.StorageType == StorageType.Double)
					{
						parameter4.Set((double)circularColumnMainRebarItem.TotalQuantity);
					}
				}
				else
				{
					parameter4.Set(circularColumnMainRebarItem.TotalQuantity);
				}
			}
			else
			{
				parameter4.Set(circularColumnMainRebarItem.TotalQuantity.ToString());
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("[AssignParameters] Error: " + ex.Message);
		}
	}

	private void St7H692IDn2()
	{
		PickColumnsCommand = new BeamRelayCommand((object object_1) =>
		{
			NhQHrDCqSVV?.Vm9CrEIT1og(CircularColumnExternalAction.PickColumns);
		});
		ScanViewColumnsCommand = new BeamRelayCommand((object object_1) =>
		{
			NhQHrDCqSVV?.Vm9CrEIT1og(CircularColumnExternalAction.ScanViewColumns);
		});
		ZoomFitShopCommand = new BeamRelayCommand((object object_1) =>
		{
			iJnHXklUwUg?.Invoke();
		});
		Reset2DLayoutCommand = new BeamRelayCommand((object object_1) =>
		{
			KSZH6GIV25w();
		});
		CopyTemplateCommand = new BeamRelayCommand((object object_1) =>
		{
			MK4H6h72LSi();
		});
		PasteTemplateCommand = new BeamRelayCommand((object object_1) =>
		{
			xs9H6weVVuK();
		}, (object object_1) => FxDHXhVec2F != null);
		SelectInRevitCommand = new BeamRelayCommand((object object_1) =>
		{
			NhQHrDCqSVV?.Vm9CrEIT1og(CircularColumnExternalAction.SelectGroupInRevit);
		});
		TogglePickStirrupModeCommand = new BeamRelayCommand((object object_1) =>
		{
			IsPickStirrupMode = !IsPickStirrupMode;
		});
		SelectOpenCTieModeCommand = new BeamRelayCommand((object object_1) =>
		{
			IsClosedTiePickMode = false;
			IsPickStirrupMode = true;
		});
		SelectClosedTieModeCommand = new BeamRelayCommand((object object_1) =>
		{
			IsClosedTiePickMode = true;
			IsPickStirrupMode = true;
		});
		ClearAllPickedStirrupsCommand = new BeamRelayCommand((object object_1) =>
		{
			j29H6Qeq5Lx();
		});
		Scan3DRebarScheduleCommand = new BeamRelayCommand((object object_1) =>
		{
			NhQHrDCqSVV?.Vm9CrEIT1og(CircularColumnExternalAction.Scan3DRebarSchedule);
		});
		Clear3DScanOverrideCommand = new BeamRelayCommand((object object_1) =>
		{
			fPJH6rM0C1T();
		});
		OpenScheduleManagerCommand = new BeamRelayCommand((object object_1) =>
		{
			sehH6fA93Ze(object_1 as Window);
		});
		ExportExcelScheduleCommand = new BeamRelayCommand((object object_1) =>
		{
			JdtH6I6Mdnv(object_1 as Window);
		});
		ExportCsvBbsCommand = new BeamRelayCommand((object object_1) =>
		{
			IsyH6yp5WhC(object_1 as Window);
		});
		ExportDraftingViewCommand = new BeamRelayCommand((object object_1) =>
		{
			NhQHrDCqSVV?.Vm9CrEIT1og(CircularColumnExternalAction.ExportRevitDrafting);
		});
		ExportSheetCommand = new BeamRelayCommand((object object_1) =>
		{
			NhQHrDCqSVV?.Vm9CrEIT1og(CircularColumnExternalAction.ExportRevitSheet);
		});
		ExportAutoCadCommand = new BeamRelayCommand((object object_1) =>
		{
			oW8H6SXQWYP(object_1 as Window);
		});
	}

	private bool iSwH6x9fkBY(object object_1)
	{
		if (object_1 is CircularColumnGroupModel circularColumnGroupModel)
		{
			if (!string.IsNullOrWhiteSpace(SearchColumnText))
			{
				string value = SearchColumnText.Trim();
				if ((circularColumnGroupModel.HostMark ?? "").IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0 || (circularColumnGroupModel.GroupHeaderTitle ?? "").IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
				return (circularColumnGroupModel.SectionAndHeightSummary ?? "").IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return true;
		}
		return false;
	}

	private void osVH6mmnuXe()
	{
		if (YuNHrRfybhe == null || YuNHrRfybhe.IsFamilyDocument)
		{
			return;
		}
		try
		{
			List<TitleBlockOption> list_ = PolylineBeam2DExternalHandler.s8IeTrxlEmC(YuNHrRfybhe);
			List<MongBangViewTemplateOption> list_2 = CircularColumnExternalHandler.pb5Crzc23FA(YuNHrRfybhe);
			gvkH6jN0pZr(list_, list_2);
		}
		catch
		{
		}
	}

	public void gvkH6jN0pZr(List<TitleBlockOption> list_7, List<MongBangViewTemplateOption> list_8)
	{
		LrNHXBatn3T = true;
		try
		{
			TitleBlockOption selectedTitleBlock = SelectedTitleBlock;
			object obj;
			if (selectedTitleBlock != null)
			{
				obj = selectedTitleBlock.TitleBlockSymbolId;
				if (obj != null)
				{
					goto IL_0025;
				}
			}
			else
			{
				obj = null;
			}
			obj = ElementId.InvalidElementId;
			goto IL_0025;
			IL_0042:
			object obj2;
			ElementId CfxZj8Lcn43 = (ElementId)obj2;
			bool flag = SelectedTitleBlock?.IsExistingSheet ?? false;
			AvailableTitleBlocks.Clear();
			if (list_7 != null)
			{
				foreach (TitleBlockOption item in list_7)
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
			ElementId SnfZj5G4aFC;
			if (!flag || !(CfxZj8Lcn43 != ElementId.InvalidElementId))
			{
				if (SnfZj5G4aFC != ElementId.InvalidElementId)
				{
					titleBlockOption2 = AvailableTitleBlocks.FirstOrDefault((TitleBlockOption x) => !x.IsExistingSheet && x.TitleBlockSymbolId == SnfZj5G4aFC);
				}
			}
			else
			{
				titleBlockOption2 = AvailableTitleBlocks.FirstOrDefault((TitleBlockOption x) => x.IsExistingSheet && x.TargetSheetId == CfxZj8Lcn43);
			}
			SelectedTitleBlock = titleBlockOption2 ?? AvailableTitleBlocks.FirstOrDefault((TitleBlockOption x) => !x.IsExistingSheet) ?? AvailableTitleBlocks[0];
			MongBangViewTemplateOption selectedDraftingViewTemplate = SelectedDraftingViewTemplate;
			object obj3;
			if (selectedDraftingViewTemplate != null)
			{
				obj3 = selectedDraftingViewTemplate.TemplateId;
				if (obj3 != null)
				{
					goto IL_00bc;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = ElementId.InvalidElementId;
			goto IL_00bc;
			IL_00bc:
			ElementId vrfZjucEk1Y = (ElementId)obj3;
			AvailableDraftingViewTemplates.Clear();
			if (list_8 != null)
			{
				foreach (MongBangViewTemplateOption item2 in list_8)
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
			MongBangViewTemplateOption mongBangViewTemplateOption2 = ((!(vrfZjucEk1Y != ElementId.InvalidElementId)) ? null : AvailableDraftingViewTemplates.FirstOrDefault((MongBangViewTemplateOption t) => t.TemplateId == vrfZjucEk1Y));
			if (mongBangViewTemplateOption2 == null)
			{
				mongBangViewTemplateOption2 = AvailableDraftingViewTemplates.FirstOrDefault((MongBangViewTemplateOption t) =>
				{
					if (!(t.TemplateId != ElementId.InvalidElementId))
					{
						return false;
					}
					return t.DisplayName.IndexOf("HT_Cad", StringComparison.OrdinalIgnoreCase) >= 0 || t.DisplayName.IndexOf("Cot", StringComparison.OrdinalIgnoreCase) >= 0;
				});
			}
			SelectedDraftingViewTemplate = mongBangViewTemplateOption2 ?? AvailableDraftingViewTemplates[0];
			return;
			IL_0025:
			SnfZj5G4aFC = (ElementId)obj;
			TitleBlockOption selectedTitleBlock2 = SelectedTitleBlock;
			if (selectedTitleBlock2 != null)
			{
				obj2 = selectedTitleBlock2.TargetSheetId;
				if (obj2 != null)
				{
					goto IL_0042;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = ElementId.InvalidElementId;
			goto IL_0042;
		}
		finally
		{
			LrNHXBatn3T = false;
		}
	}

	private void vsNH6NyRalU()
	{
		BEnH6cSQljd();
		BkjHQMNC223("WindowTitle");
		BkjHQMNC223("HasScanned3DOverride");
	}

	private void BEnH6cSQljd()
	{
		if (Model == null)
		{
			return;
		}
		NX8HXGVtgMI = true;
		try
		{
			string text = ((Model.McdScale > 1.0) ? $"TL 1:{Model.McdScale:0}" : "Auto Fit");
			if (!ScaleOptions.Contains(text))
			{
				ScaleOptions.Add(text);
			}
			SelectedScale = text;
			string text2 = $"TL 1:{((Model.McnScale <= 1.0) ? 20.0 : Model.McnScale):0}";
			if (!McnScaleOptions.Contains(text2))
			{
				McnScaleOptions.Add(text2);
			}
			SelectedMcnScale = text2;
		}
		finally
		{
			NX8HXGVtgMI = false;
		}
		BkjHQMNC223("WindowTitle");
		BkjHQMNC223("ColumnGroupCountText");
	}

	public void pyJH6T1Stkf(bool bool_13)
	{
		if (LrNHXBatn3T)
		{
			return;
		}
		if (!bool_13)
		{
			if (iaCHXArlkTs != null)
			{
				iaCHXArlkTs();
			}
			else
			{
				IW3H63YbKqE(bool_13: false);
			}
		}
		else
		{
			IW3H63YbKqE(bool_13: true);
		}
	}

	public void IW3H63YbKqE(bool bool_13)
	{
		if (LrNHXBatn3T || VPgHXvQt0RE || Model == null)
		{
			return;
		}
		VPgHXvQt0RE = true;
		try
		{
			CircularColumnDrawingPage circularColumnDrawingPage2 = (CurrentShopPage = mm3H6ZpnCir(Model));
			BkjHQMNC223("CurrentShopPage");
			BkjHQMNC223("HasScanned3DOverride");
			dRFH6P2UKb3(circularColumnDrawingPage2);
			D6xHXoNRoKf?.Invoke(circularColumnDrawingPage2, bool_13);
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi dựng bản vẽ 2D: " + ex.Message;
		}
		finally
		{
			VPgHXvQt0RE = false;
		}
	}

	private CircularColumnDrawingPage mm3H6ZpnCir(CircularColumnGroupModel circularColumnGroupModel_2)
	{
		TitleBlockOption selectedTitleBlock = SelectedTitleBlock;
		string key = ((!string.IsNullOrEmpty(circularColumnGroupModel_2.MasterGroupKey)) ? circularColumnGroupModel_2.MasterGroupKey : (circularColumnGroupModel_2.HostMark ?? ""));
		nerHXw4Z435.TryGetValue(key, out var value);
		CircularColumnDrawingOptions iI7tY6CfUkWXnMOUHgQQ_ = new CircularColumnDrawingOptions
		{
			OuterWidthMm = (selectedTitleBlock?.OuterWidthMm ?? 420.0),
			OuterHeightMm = (selectedTitleBlock?.OuterHeightMm ?? 297.0),
			TitleBlockPreviewLinesMm = selectedTitleBlock?.PreviewLinesMm,
			McdScale = circularColumnGroupModel_2.McdScale,
			McnScale = circularColumnGroupModel_2.McnScale,
			ShowTitleBlock = circularColumnGroupModel_2.ShowTitleBlock,
			ShowMcd = circularColumnGroupModel_2.ShowMcd,
			ShowMcn = circularColumnGroupModel_2.ShowMcn,
			ShowExplodedBars = circularColumnGroupModel_2.ShowExplodedBars,
			ShowSchedule = circularColumnGroupModel_2.ShowSchedule,
			ShowConcreteBoq = circularColumnGroupModel_2.ShowConcreteBoq,
			ShowLinkArrows = circularColumnGroupModel_2.ShowLinkArrows,
			MergeIdenticalStoryMcns = circularColumnGroupModel_2.MergeIdenticalStoryMcns,
			RoundingStepMm = ((circularColumnGroupModel_2.RoundingStepMm <= 0) ? 10 : circularColumnGroupModel_2.RoundingStepMm),
			GroupCount = circularColumnGroupModel_2.GroupCount,
			DrawRepresentativeOnly = DrawRepresentativeOnly,
			Scanned3DBbsItemsOverride = value
		};
		return CircularColumnDrawingBuilder.aWLCImeZCDd(circularColumnGroupModel_2, iI7tY6CfUkWXnMOUHgQQ_);
	}

	private void dRFH6P2UKb3(CircularColumnDrawingPage circularColumnDrawingPage_1)
	{
		if (circularColumnDrawingPage_1 == null)
		{
			TakeoffSummaryText = "BT: 0.00 m³ | VK: 0.00 m² | Thép: 0.0 kg (0.0 kg/m³)";
			return;
		}
		string value = (circularColumnDrawingPage_1.IsUsing3DScanSchedule ? " [3D Scan]" : "");
		TakeoffSummaryText = $"BT: {circularColumnDrawingPage_1.TotalConcreteM3:0.00} m³ | VK: {circularColumnDrawingPage_1.TotalFormworkM2:0.00} m² | Thép: {circularColumnDrawingPage_1.TotalRebarKg:0.0} kg ({circularColumnDrawingPage_1.SteelRatioKgM3:0.0} kg/m³) | MCD 1:{circularColumnDrawingPage_1.McdScale:0}{value}";
	}

	public List<CircularColumnDrawingPage> xdoH6RV7gjF()
	{
		object obj;
		if (ApplyToAllGroups)
		{
			obj = ColumnModels.Where((CircularColumnGroupModel x) => x != null && x.Stories != null && x.Stories.Count > 0).ToList();
		}
		else
		{
			obj = ((SelectedColumnModel != null && SelectedColumnModel.Stories != null && SelectedColumnModel.Stories.Count > 0) ? new List<CircularColumnGroupModel> { SelectedColumnModel } : new List<CircularColumnGroupModel>());
		}
		List<CircularColumnDrawingPage> list = new List<CircularColumnDrawingPage>(((List<CircularColumnGroupModel>)obj).Count);
		foreach (CircularColumnGroupModel item in (List<CircularColumnGroupModel>)obj)
		{
			list.Add(mm3H6ZpnCir(item));
		}
		return list;
	}

	public List<ElementId> xfWH6J9FKWO()
	{
		List<ElementId> list = new List<ElementId>();
		HashSet<long> hashSet = new HashSet<long>();
		if (Model != null)
		{
			if (string.IsNullOrEmpty(Model.MasterGroupKey) || !hrtHrGFsmYR.TryGetValue(Model.MasterGroupKey, out var value))
			{
				if (Model.Stories != null)
				{
					foreach (CircularColumnStory story in Model.Stories)
					{
						if (story?.ColumnElement != null && story.ColumnElement.IsValidObject && hashSet.Add(story.ColumnElement.Id.HRlnAakAwKx()))
						{
							list.Add(story.ColumnElement.Id);
						}
					}
				}
			}
			else
			{
				foreach (CircularColumnGroupModel item in value)
				{
					if (item?.Stories == null)
					{
						continue;
					}
					foreach (CircularColumnStory story2 in item.Stories)
					{
						if (story2?.ColumnElement != null && story2.ColumnElement.IsValidObject && hashSet.Add(story2.ColumnElement.Id.HRlnAakAwKx()))
						{
							list.Add(story2.ColumnElement.Id);
						}
					}
				}
			}
			return list;
		}
		return list;
	}

	public void g2pH6DgSOvF()
	{
		foreach (CircularColumnGroupModel columnModel in ColumnModels)
		{
			columnModel?.IoKnhfyJn4l();
		}
	}

	public void myIH6bpcMd2(int int_2, int int_3, int int_4)
	{
		if (Model?.StructuralStirrupList != null && Model.StructuralStirrupList.Count != 0)
		{
			CircularColumnLinkStirrupItem npQclOnw7dBsywanZL98 = Model.StructuralStirrupList.FirstOrDefault((CircularColumnLinkStirrupItem s) => s.StoryIndex == int_2) ?? Model.StructuralStirrupList.FirstOrDefault();
			if (npQclOnw7dBsywanZL98 != null)
			{
				npQclOnw7dBsywanZL98.jLJnwE8OJVp(int_3, int_4, IsClosedTiePickMode);
				SelectedStructuralStirrup = npQclOnw7dBsywanZL98;
				Model.IoKnhfyJn4l();
				IW3H63YbKqE(bool_13: false);
				string value = ((!IsClosedTiePickMode) ? "Đai C" : "Đai kín");
				StatusText = $"Đã cập nhật {value} ({Math.Min(int_3, int_4)}-{Math.Max(int_3, int_4)}) tại {npQclOnw7dBsywanZL98.StoryName}.";
			}
		}
	}

	public void dFZH6vDZ3Ud(string string_12, double double_8, double double_9)
	{
		if (Model != null)
		{
			switch ((string_12 ?? "").ToUpperInvariant())
			{
			case "MCN":
				Model.McnOffsetXScene += double_8;
				Model.McnOffsetYScene += double_9;
				break;
			case "BOQ":
				Model.BoqOffsetXScene += double_8;
				Model.BoqOffsetYScene += double_9;
				break;
			case "BOM":
				Model.ScheduleOffsetXScene += double_8;
				Model.ScheduleOffsetYScene += double_9;
				break;
			case "EXPLODED":
				Model.ExplodedOffsetXScene += double_8;
				Model.ExplodedOffsetYScene += double_9;
				break;
			case "MCD":
				Model.McdOffsetXScene += double_8;
				Model.McdOffsetYScene += double_9;
				break;
			}
			IW3H63YbKqE(bool_13: false);
		}
	}

	public void mUYH6BGJk43(int int_2, Point point_0)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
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
			IW3H63YbKqE(bool_13: false);
		}
	}

	private void KSZH6GIV25w()
	{
		if (Model != null)
		{
			Model.tHBnhIu8juB();
			IW3H63YbKqE(bool_13: true);
			StatusText = "Đã đặt lại bố cục bản vẽ 2D về vị trí mặc định.";
		}
	}

	private void MK4H6h72LSi()
	{
		if (Model != null)
		{
			FxDHXhVec2F = Model;
			StatusText = "Đã sao chép cấu hình cốt thép từ nhóm " + Model.HostMark + ". Chọn nhóm khác và bấm Dán mẫu.";
			CommandManager.InvalidateRequerySuggested();
		}
	}

	private void xs9H6weVVuK()
	{
		if (Model != null && FxDHXhVec2F != null)
		{
			if (Model == FxDHXhVec2F)
			{
				StatusText = "Đang chọn chính nhóm mẫu. Hãy chọn nhóm cột khác để dán.";
				return;
			}
			FxDHXhVec2F.xRVnhy4ALiA(Model);
			BEnH6cSQljd();
			IW3H63YbKqE(bool_13: false);
			StatusText = $"Đã dán cấu hình từ {FxDHXhVec2F.HostMark} sang {Model.HostMark}.";
		}
	}

	private void j29H6Qeq5Lx()
	{
		if (Model?.StructuralStirrupList == null)
		{
			return;
		}
		foreach (CircularColumnLinkStirrupItem structuralStirrup in Model.StructuralStirrupList)
		{
			structuralStirrup?.IWinw4KBY92();
		}
		Model.IoKnhfyJn4l();
		IW3H63YbKqE(bool_13: false);
		StatusText = "Đã xóa toàn bộ đai C / đai kín cấu tạo của nhóm " + Model.HostMark + ".";
	}

	public void rP2H66wbvQf(List<CircularColumnBbsItem> list_7)
	{
		string text = a2yH6WZlZOH();
		if (!string.IsNullOrEmpty(text))
		{
			if (list_7 == null || list_7.Count == 0)
			{
				StatusText = "Chưa phát hiện thanh thép 3D nào gắn trong các tầng của cột đang chọn. Hãy bấm Vẽ Thép 3D trước.";
				return;
			}
			nerHXw4Z435[text] = list_7;
			BkjHQMNC223("HasScanned3DOverride");
			IW3H63YbKqE(bool_13: false);
			StatusText = $"Đã quét {list_7.Count} loại thanh thép thực tế 3D (mọi hình dạng) vào Bảng Thống Kê.";
		}
	}

	private void fPJH6rM0C1T()
	{
		string text = a2yH6WZlZOH();
		if (!string.IsNullOrEmpty(text) && nerHXw4Z435.Remove(text))
		{
			BkjHQMNC223("HasScanned3DOverride");
			IW3H63YbKqE(bool_13: false);
			StatusText = "Đã chuyển bảng thống kê về chế độ tự động tính từ cấu hình 2D.";
		}
	}

	public void K2jH6XTJLyi()
	{
		if (dwuH0cN6LVF != null)
		{
			vWOH608h8l3(bool_13: false);
		}
	}

	public void vWOH608h8l3(bool bool_13)
	{
		try
		{
			object obj;
			if (ColumnModels != null && ColumnModels.Count > 0)
			{
				obj = ColumnModels.Where((CircularColumnGroupModel x) => x != null && x.Stories != null && x.Stories.Count > 0).ToList();
			}
			else
			{
				obj = ((SelectedColumnModel != null && SelectedColumnModel.Stories != null && SelectedColumnModel.Stories.Count > 0) ? new List<CircularColumnGroupModel> { SelectedColumnModel } : new List<CircularColumnGroupModel>());
			}
			List<CircularColumnDrawingPage> list = new List<CircularColumnDrawingPage>(((List<CircularColumnGroupModel>)obj).Count);
			foreach (CircularColumnGroupModel item in (List<CircularColumnGroupModel>)obj)
			{
				list.Add(mm3H6ZpnCir(item));
			}
			List<RebarScheduleRowItem> list2 = CircularColumnDrawingService.UWZC043Y3Tb(list, DrawRepresentativeOnly);
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(ConfigFolderPath, YuNHrRfybhe, "COLUMN_CIRCULAR");
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (RebarScheduleRowItem item2 in list2)
			{
				if (item2 != null)
				{
					string text = (string.IsNullOrWhiteSpace(item2.CompName) ? "C1" : item2.CompName.Trim());
					hashSet.Add(text);
					if (string.IsNullOrWhiteSpace(item2.OriginBarMark))
					{
						item2.OriginBarMark = item2.BarMark ?? "";
					}
					if (string.IsNullOrWhiteSpace(item2.OriginKey))
					{
						item2.OriginKey = ShopDomainSyncService.jDOsNQmQaB8(text, item2.StoryName ?? "", item2.OriginBarMark);
					}
				}
			}
			foreach (CircularColumnDrawingPage item3 in list)
			{
				CircularColumnGroupModel circularColumnGroupModel = item3?.SourceModel;
				if (circularColumnGroupModel != null)
				{
					string cBUZjqFsrqA = ShopDrawingNamingHelper.WOFsN9rLANE(circularColumnGroupModel.HostMark, "C1");
					string text2 = ((!string.IsNullOrWhiteSpace(circularColumnGroupModel.MasterGroupKey)) ? circularColumnGroupModel.MasterGroupKey.Trim() : cBUZjqFsrqA);
					hashSet.Add(text2);
					hashSet.Add(cBUZjqFsrqA);
					List<RebarScheduleRowItem> list3 = list2.Where((RebarScheduleRowItem r) => r != null && string.Equals(r.CompName?.Trim(), cBUZjqFsrqA, StringComparison.OrdinalIgnoreCase)).ToList();
					if (list3.Count > 0)
					{
						ShopDomainSyncService.mSEsN7Lfwu8(shopDomainSyncState, text2, cBUZjqFsrqA, list3[0].StoryName ?? "Cột tròn", Math.Max(1, list3[0].NumComps), list3);
					}
				}
			}
			List<RebarScheduleRowItem> list4 = ShopDomainSyncService.bxwsNOIqdXy(shopDomainSyncState, hashSet);
			if (list4.Count > 0)
			{
				list2.AddRange(list4);
			}
			ShopDomainSyncService.AG6sN0MK9ei(list2, shopDomainSyncState.ScheduleOverrides);
			foreach (RebarScheduleRowItem item4 in list2)
			{
				if (item4 != null)
				{
					item4.IsLoading = false;
				}
			}
			ShopDomainSyncService.txQsNhpcOuh(ConfigFolderPath, YuNHrRfybhe, shopDomainSyncState);
			ScheduleManagerVM.Y4gsTtxB1Hs(list2, "BẢNG THỐNG KÊ CỐT THÉP CỘT TRÒN", "TỔNG KHỐI LƯỢNG CỐT THÉP CỘT TRÒN", "ThongKeThepCotTron_2D.xlsx");
			if (bool_13 && list2.Count == 0)
			{
				StatusText = "Chưa có dữ liệu thống kê thép cột tròn.";
			}
		}
		catch (Exception ex)
		{
			if (bool_13)
			{
				StatusText = "Lỗi nạp thống kê cột tròn: " + ex.Message;
			}
		}
	}

	private void lNqH62yYrE3(Window window_1, ScheduleExportRequest scheduleExportRequest_1)
	{
		if (scheduleExportRequest_1 == null)
		{
			return;
		}
		if (scheduleExportRequest_1.Rows == null || scheduleExportRequest_1.Rows.Count == 0)
		{
			vWOH608h8l3(bool_13: false);
			scheduleExportRequest_1.Rows = ScheduleManagerVM.AllRows.ToList();
			if (scheduleExportRequest_1.CheckedComponentNames == null || scheduleExportRequest_1.CheckedComponentNames.Count == 0)
			{
				scheduleExportRequest_1.CheckedComponentNames = (from c in ScheduleManagerVM.ComponentExportItems
					where c != null && c.IsChecked && !string.IsNullOrWhiteSpace(c.CompName)
					select c.CompName).ToList();
			}
		}
		PendingScheduleExportRequest = scheduleExportRequest_1;
		PendingScheduleOwnerWindow = window_1;
		NhQHrDCqSVV?.Vm9CrEIT1og(CircularColumnExternalAction.ExportScheduleRevit);
	}

	private void sehH6fA93Ze(Window window_1)
	{
		vWOH608h8l3(bool_13: true);
		SelectedMainTabIndex = 4;
	}

	private void JdtH6I6Mdnv(Window window_1)
	{
		List<CircularColumnDrawingPage> ilist_ = xdoH6RV7gjF();
		CircularColumnDrawingService.pWPC0EXwOUu(window_1, ilist_, DrawRepresentativeOnly);
	}

	private void IsyH6yp5WhC(Window window_1)
	{
		List<CircularColumnDrawingPage> ilist_ = xdoH6RV7gjF();
		if (CircularColumnDrawingService.E6bC0o6te79(window_1, ilist_, DrawRepresentativeOnly, out var string_))
		{
			StatusText = "Đã xuất Bảng thống kê CSV: " + string_;
		}
	}

	private void oW8H6SXQWYP(Window window_1)
	{
		CircularColumnDrawingService.MtQC0KyB90T(xdoH6RV7gjF(), window_1, out var string_);
		if (!string.IsNullOrEmpty(string_))
		{
			StatusText = string_.Replace("\n", " | ");
		}
	}

	private string a2yH6WZlZOH()
	{
		if (Model != null)
		{
			string text;
			if (string.IsNullOrEmpty(Model.MasterGroupKey))
			{
				text = Model.HostMark;
				if (text == null)
				{
					return "";
				}
			}
			else
			{
				text = Model.MasterGroupKey;
			}
			return text;
		}
		return "";
	}

	private static double lDNH68WrNmM(string string_12)
	{
		if (!string.IsNullOrWhiteSpace(string_12) && string_12.IndexOf("Auto", StringComparison.OrdinalIgnoreCase) < 0)
		{
			int num = string_12.IndexOf(':');
			if (num < 0 || !double.TryParse(string_12.Substring(num + 1).Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				return 0.0;
			}
			return result;
		}
		return 0.0;
	}

	[CompilerGenerated]
	private void KMwH65i36X7(object object_1)
	{
		IXJHQjV3HMG();
		ExecuteApply(object_1 as Window);
	}

	[CompilerGenerated]
	private void mHTH6u0PXxQ(object object_1)
	{
		IXJHQjV3HMG();
		(object_1 as Window)?.Close();
	}

	[CompilerGenerated]
	private void P3mH61Myb4w(object object_1)
	{
		IW3H63YbKqE(bool_13: true);
	}

	[CompilerGenerated]
	private void mKjH67gVYQU(object object_1)
	{
		if (object_1 is string currentMode)
		{
			CurrentMode = currentMode;
		}
	}

	[CompilerGenerated]
	private void qIPH6O3qSGN(object object_1)
	{
		dy5H6eJIQnr();
	}

	[CompilerGenerated]
	private void aYAH6q1lLoo(object object_1)
	{
		TbsH6lVMIYt();
	}

	[CompilerGenerated]
	private void C1bH6grbxja(object object_1)
	{
		uQNHQ35N6sc();
	}

	[CompilerGenerated]
	private void YKpH6anokjS(object object_1)
	{
		WC4HQZigKbm();
	}

	[CompilerGenerated]
	private void m4UH6KcWEYB(object object_1)
	{
		UH7HQJivDSj();
	}

	[CompilerGenerated]
	private void f7WH6EJZh9V(object object_1)
	{
		WDDHQDmxNkp();
	}

	[CompilerGenerated]
	private bool irWH64lQvVc(string string_12)
	{
		return !SpiralStirrupShapeOptions.Contains(string_12);
	}

	[CompilerGenerated]
	private double jQNH6oXXOsH(Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
		ElementId id = ((parameter == null) ? ElementId.InvalidElementId : parameter.AsElementId());
		return (YuNHrRfybhe.GetElement(id) as Level)?.Elevation ?? 0.0;
	}

	[CompilerGenerated]
	private string EAvH6kvh3Dj(Rebar rebar_0)
	{
		try
		{
			ElementId typeId = rebar_0.GetTypeId();
			RebarBarType obj = YuNHrRfybhe.GetElement(typeId) as RebarBarType;
			object obj2;
			if (obj == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = obj.Name;
				if (obj2 != null)
				{
					goto IL_002f;
				}
			}
			obj2 = "Unknown";
			goto IL_002f;
			IL_002f:
			return (string)obj2;
		}
		catch
		{
			return "Unknown";
		}
	}

	[CompilerGenerated]
	private Rebar QPXH6AZf8HA(ElementId elementId_0)
	{
		return YuNHrRfybhe.GetElement(elementId_0) as Rebar;
	}

	[CompilerGenerated]
	private Rebar r5KH6F7jHBX(ElementId elementId_0)
	{
		return YuNHrRfybhe.GetElement(elementId_0) as Rebar;
	}

	[CompilerGenerated]
	private bool KqiH6YsVJ7u((int, int) valueTuple_0)
	{
		return SelectedStructuralStirrup.kPenwagDFdJ(valueTuple_0.Item1, valueTuple_0.Item2);
	}

	[CompilerGenerated]
	private void BChH6dbK1Nl(object object_1)
	{
		NhQHrDCqSVV?.Vm9CrEIT1og(CircularColumnExternalAction.PickColumns);
	}

	[CompilerGenerated]
	private void aRDH6pmJIOn(object object_1)
	{
		NhQHrDCqSVV?.Vm9CrEIT1og(CircularColumnExternalAction.ScanViewColumns);
	}

	[CompilerGenerated]
	private void AA4H6teT0UT(object object_1)
	{
		iJnHXklUwUg?.Invoke();
	}

	[CompilerGenerated]
	private void zdjH6z8GTVa(object object_1)
	{
		KSZH6GIV25w();
	}

	[CompilerGenerated]
	private void YbqHrVbfCkn(object object_1)
	{
		MK4H6h72LSi();
	}

	[CompilerGenerated]
	private void J76HrnPledO(object object_1)
	{
		xs9H6weVVuK();
	}

	[CompilerGenerated]
	private bool bj9Hrs07wIm(object object_1)
	{
		return FxDHXhVec2F != null;
	}

	[CompilerGenerated]
	private void KSAHrHPEamg(object object_1)
	{
		NhQHrDCqSVV?.Vm9CrEIT1og(CircularColumnExternalAction.SelectGroupInRevit);
	}

	[CompilerGenerated]
	private void aVTHrUmnEnx(object object_1)
	{
		IsPickStirrupMode = !IsPickStirrupMode;
	}

	[CompilerGenerated]
	private void wjVHrLav8wv(object object_1)
	{
		IsClosedTiePickMode = false;
		IsPickStirrupMode = true;
	}

	[CompilerGenerated]
	private void WuUHrClAQQj(object object_1)
	{
		IsClosedTiePickMode = true;
		IsPickStirrupMode = true;
	}

	[CompilerGenerated]
	private void NLFHri1a33e(object object_1)
	{
		j29H6Qeq5Lx();
	}

	[CompilerGenerated]
	private void feSHre6jiqN(object object_1)
	{
		NhQHrDCqSVV?.Vm9CrEIT1og(CircularColumnExternalAction.Scan3DRebarSchedule);
	}

	[CompilerGenerated]
	private void AtMHrlQsNa4(object object_1)
	{
		fPJH6rM0C1T();
	}

	[CompilerGenerated]
	private void XyDHrMVb8Ft(object object_1)
	{
		sehH6fA93Ze(object_1 as Window);
	}

	[CompilerGenerated]
	private void CZjHr9aI5W6(object object_1)
	{
		JdtH6I6Mdnv(object_1 as Window);
	}

	[CompilerGenerated]
	private void GXPHrxMKOQ1(object object_1)
	{
		IsyH6yp5WhC(object_1 as Window);
	}

	[CompilerGenerated]
	private void HHdHrmmjCEG(object object_1)
	{
		NhQHrDCqSVV?.Vm9CrEIT1og(CircularColumnExternalAction.ExportRevitDrafting);
	}

	[CompilerGenerated]
	private void lq3Hrjt24wa(object object_1)
	{
		NhQHrDCqSVV?.Vm9CrEIT1og(CircularColumnExternalAction.ExportRevitSheet);
	}

	[CompilerGenerated]
	private void XD6HrNcr4Cy(object object_1)
	{
		oW8H6SXQWYP(object_1 as Window);
	}

	[CompilerGenerated]
	private void hfyHrcaTBnI()
	{
		vWOH608h8l3(bool_13: true);
	}

	[CompilerGenerated]
	private void OmaHrT47Jq2(IReadOnlyList<RebarScheduleRowItem> ireadOnlyList_0)
	{
		ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(ConfigFolderPath, YuNHrRfybhe, "COLUMN_CIRCULAR");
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
		ShopDomainSyncService.txQsNhpcOuh(ConfigFolderPath, YuNHrRfybhe, shopDomainSyncState);
	}

	[CompilerGenerated]
	private void ArYHr31GErO()
	{
		ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(ConfigFolderPath, YuNHrRfybhe, "COLUMN_CIRCULAR");
		shopDomainSyncState.ScheduleOverrides?.Clear();
		ShopDomainSyncService.txQsNhpcOuh(ConfigFolderPath, YuNHrRfybhe, shopDomainSyncState);
		vWOH608h8l3(bool_13: false);
	}

	[CompilerGenerated]
	private void uvkHrZKI9Xj(Window window_1, ScheduleExportRequest scheduleExportRequest_1)
	{
		lNqH62yYrE3(window_1, scheduleExportRequest_1);
	}

	[CompilerGenerated]
	private void Ir4HrPcxGUG(Window window_1)
	{
		ScheduleManagerVM.ExportRevitScheduleDraftingCommand?.Execute(window_1);
	}

	internal static bool GAckHPwjtJnyoLhl3sX0()
	{
		return zCY3clwjplOnmQp4QHP4 == null;
	}
}
