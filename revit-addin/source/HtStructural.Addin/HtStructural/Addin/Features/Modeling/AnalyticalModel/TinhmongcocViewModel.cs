using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using System.Xml.Serialization;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongCocRobot;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;
using Microsoft.Win32;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class TinhmongcocViewModel : MongCocBindableBase
{
	private PileFoundationEtabsReader V0v9pHFw5Fd;

	private Dictionary<string, List<EtabsColumnReaction>> CPw9pUKmLa3 = new Dictionary<string, List<EtabsColumnReaction>>();

	[CompilerGenerated]
	private readonly ICommand go89pLXKKJg;

	[CompilerGenerated]
	private readonly ICommand YQg9pCLrFEt;

	[CompilerGenerated]
	private readonly List<string> BYB9picBXqO = new List<string>
	{
		"B15", "B20", "B22.5", "B25", "B30", "B35", "B40", "B45", "B50", "B55",
		"B60"
	};

	[CompilerGenerated]
	private readonly List<string> DwA9pefeicE = new List<string> { "CB300-V", "CB400-V", "CB500-V" };

	[CompilerGenerated]
	private readonly List<string> pfQ9plyo7iE = new List<string>
	{
		"Vuông 200×200", "Vuông 250×250", "Vuông 300×300", "Vuông 350×350", "Vuông 400×400", "Vuông 450×450", "Tròn D400", "Tròn D600", "Tròn D800", "Tròn D1000",
		"Tròn D1200"
	};

	private object h7o9pMtwwZU;

	[CompilerGenerated]
	private readonly Array th69p9OLRYu = Enum.GetValues(typeof(PileType));

	[CompilerGenerated]
	private readonly Array tYw9pxwaNSF = Enum.GetValues(typeof(SoilType));

	[CompilerGenerated]
	private readonly Array rs79pm7CBXl = Enum.GetValues(typeof(ImportanceClass));

	[CompilerGenerated]
	private readonly Array X109pjAhdNd = Enum.GetValues(typeof(CapacityCalculationMethod));

	[CompilerGenerated]
	private static readonly List<string> fwE9pNIySHd;

	[CompilerGenerated]
	private readonly ObservableCollection<WindComboFilterItem> hjp9pcV01iA = new ObservableCollection<WindComboFilterItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> sVh9pTMKIYd = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<FilterItem> H7s9p3hxUDM = new ObservableCollection<FilterItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<WindComboFilterItem> VJf9pZJsuUF = new ObservableCollection<WindComboFilterItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<WindComboFilterItem> CRY9pPnSfwM = new ObservableCollection<WindComboFilterItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<WindComboFilterItem> r1M9pRvxf0T = new ObservableCollection<WindComboFilterItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> NaV9pJFFJ0T = new ObservableCollection<string>();

	private object Y2h9pDaQiti;

	[CompilerGenerated]
	private readonly ObservableCollection<string> pIH9pblP68B = new ObservableCollection<string>();

	private object hDy9pvm1LAC;

	[CompilerGenerated]
	private readonly ObservableCollection<string> CoZ9pBl64nR = new ObservableCollection<string>();

	private object HuP9pGojw7U;

	private object Xjk9phatQa4;

	[CompilerGenerated]
	private readonly ICommand KLw9pwqfL3n;

	[CompilerGenerated]
	private readonly ObservableCollection<string> Bqn9pQUKqY5 = new ObservableCollection<string>();

	private readonly Dictionary<string, double> d7h9p610Zam = new Dictionary<string, double>();

	private object j6q9prQA07c;

	private object GT49pXx4rp1;

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationCheckResult> D3S9p0St2qi = new ObservableCollection<FoundationCheckResult>();

	private object nrv9p2VcAvQ;

	private bool a0b9pfpGDR7;

	[CompilerGenerated]
	private readonly ObservableCollection<PileReactionResult> bIr9pIHohMx = new ObservableCollection<PileReactionResult>();

	[CompilerGenerated]
	private readonly ICommand zfI9pyZAkeP;

	[CompilerGenerated]
	private readonly ICommand P9t9pSZjSfu;

	[CompilerGenerated]
	private readonly ICommand kc39pWTWFid;

	[CompilerGenerated]
	private readonly ICommand cTW9p84TRGn;

	[CompilerGenerated]
	private readonly ICommand cih9p5iDhB5;

	[CompilerGenerated]
	private readonly ICommand fnO9puSZOdL;

	[CompilerGenerated]
	private readonly ICommand CWa9p1UivvW;

	[CompilerGenerated]
	private readonly ICommand QjK9p7jsmXY;

	[CompilerGenerated]
	private readonly ICommand kT09pO7wI0p;

	[CompilerGenerated]
	private readonly ICommand HCH9pqL5kZQ;

	[CompilerGenerated]
	private readonly PileInfo Blk9pgrr7q6;

	[CompilerGenerated]
	private readonly DesignParameters dKt9pac21OH;

	[CompilerGenerated]
	private readonly PileBearingCapacity SBD9pKk4IXn;

	[CompilerGenerated]
	private readonly ObservableCollection<SoilLayer> pa19pErl4O1;

	[CompilerGenerated]
	private readonly ObservableCollection<SptDataPoint> oa19p4PGkNI;

	[CompilerGenerated]
	private readonly ObservableCollection<PileSegmentResult> fG29poP04Lm;

	private string bV29pkDtxSx = "HK1";

	private double Of29pAgMQFE;

	[CompilerGenerated]
	private readonly ICommand HdQ9pFSDOtf;

	private bool mTC9pYi8oWY;

	private CsiApiConnector dew9pdSwlge = new CsiApiConnector();

	private bool W5U9ppccAvo;

	[CompilerGenerated]
	private readonly ObservableCollection<CsiProcessInfo> oCD9ptyUlHv = new ObservableCollection<CsiProcessInfo>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> oCT9pziV62A = new ObservableCollection<string>();

	private readonly Dictionary<string, double> KLc9tVLNMrJ = new Dictionary<string, double>();

	private object YQC9tnGQrNM;

	[CompilerGenerated]
	private readonly ObservableCollection<WindComboFilterItem> EIC9tsDUGd6 = new ObservableCollection<WindComboFilterItem>();

	private object EXW9tHBm2ao;

	[CompilerGenerated]
	private readonly ICommand n4w9tUYiQ0a;

	[CompilerGenerated]
	private readonly ICommand FJI9tLyDQ1O;

	[CompilerGenerated]
	private readonly ICommand iNe9tCHMGrF;

	private string GHg9tig1pOZ = "Sẵn sàng";

	[CompilerGenerated]
	private readonly ObservableCollection<EtabsColumnReaction> p1H9teI8Mmr;

	[CompilerGenerated]
	private readonly ObservableCollection<EtabsColumnReaction> Dtc9tl6IxhR;

	[CompilerGenerated]
	private readonly ICommand jQJ9tMD2jB4;

	[CompilerGenerated]
	private readonly ICommand mqW9t9c3018;

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationCheckResult> Sqh9txQL9OJ;

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationBeamItem> CL19tm9SE00 = new ObservableCollection<FoundationBeamItem>();

	private double WCB9tjQeh2B = 300.0;

	private double kbV9tNONc7A = 500.0;

	private string eSo9tcs2vsJ = "300x500";

	[CompilerGenerated]
	private readonly ObservableCollection<string> JLe9tT1yaCO = new ObservableCollection<string>();

	private object HIx9t35SfRn;

	private double dVR9tZ9hA8c = 35.0;

	private double bJM9tPgHSVj = 70.0;

	private double CdO9tRQ73Ts = 1.1;

	private double XKC9tJxh8Ya = 1.1;

	private string hTN9tDyTCal = "CB400-V";

	private string KE19tbMRebs = "CB240-T";

	private double msj9tvAoCDr = 45.0;

	private object gfy9tBtyXom;

	private object h6Q9tGXDljG;

	private object XSO9thnkTdo;

	[CompilerGenerated]
	private readonly ObservableCollection<SlabDesignResult> Pfv9twPIJMr = new ObservableCollection<SlabDesignResult>();

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationBeamDesignRow> IGW9tQcb8Sg = new ObservableCollection<FoundationBeamDesignRow>();

	private object kQ69t63UbYB;

	private object SGr9trDbtc0;

	[CompilerGenerated]
	private ICommand uvR9tXHEYWK;

	[CompilerGenerated]
	private ICommand lJu9t04xiQr;

	private bool OUw9t2eCne5 = true;

	private bool HSR9tfFEhnG = true;

	private bool zXK9tIqtj0x = true;

	private bool bi89ty5Dpq1 = true;

	private bool Myj9tSjSB39 = true;

	private bool Jyt9tWwU6fA;

	private bool grE9t8gbF0h = true;

	private object uTB9t5GoeJb;

	private bool sMP9tub4e90 = true;

	private bool qG69t10H4WY;

	private bool MVv9t7Y2AjG;

	private bool K1S9tO5bZ2C;

	private bool Vpl9tqGZ78B = true;

	private bool gDY9tgEtIwf;

	private bool xTr9taDWnia;

	private bool WwC9tKmruT7;

	private bool yPq9tE9nn9y;

	private bool y1S9t4XAwxD;

	private bool W319toK7LH8;

	private bool hiw9tkQ5Zmp;

	[CompilerGenerated]
	private readonly ICommand Hr29tAif3SR;

	[CompilerGenerated]
	private readonly ICommand cCf9tFF9Mow;

	[CompilerGenerated]
	private readonly ICommand MP29tYl9kw6;

	[CompilerGenerated]
	private readonly ICommand iIU9td7uxRy;

	[CompilerGenerated]
	private readonly ICommand RoO9tpTJNJl;

	[CompilerGenerated]
	private readonly ICommand QX99ttQZgTS;

	[CompilerGenerated]
	private readonly ICommand hvN9tzeAb1x;

	[CompilerGenerated]
	private readonly ICommand FPj9zVfd0Oy;

	[CompilerGenerated]
	private readonly ICommand a759znrI0wq;

	[CompilerGenerated]
	private readonly ICommand GEY9zsL7nVu;

	[CompilerGenerated]
	private readonly ICommand MoH9zHlpCXV;

	[CompilerGenerated]
	private readonly ICommand vhO9zUoDdS2;

	[CompilerGenerated]
	private readonly ICommand tcZ9zLFV8qM;

	[CompilerGenerated]
	private readonly ICommand MJb9zCSSU22;

	[CompilerGenerated]
	private readonly ICommand JCG9zimFGss;

	[CompilerGenerated]
	private List<dynamic> ghb9zecMSFF = new List<object>();

	[CompilerGenerated]
	private List<dynamic> RD69zlONCS2 = new List<object>();

	[CompilerGenerated]
	private List<dynamic> vIq9zMuql9U = new List<object>();

	[CompilerGenerated]
	private List<dynamic> ln59z9VJYwj = new List<object>();

	[CompilerGenerated]
	private List<dynamic> mOx9zxCAmWE = new List<object>();

	[CompilerGenerated]
	private readonly ObservableCollection<PileFootingPointResult> z5r9zmUBmyk = new ObservableCollection<PileFootingPointResult>();

	private double y2G9zjdkFP4 = 1.0;

	private double T1k9zNiqZjd = 100.0;

	private double sbo9zcbRclj;

	internal static object II5m5w6LVXeJemSehrPM;

	public ICommand SaveSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return go89pLXKKJg;
		}
	}

	public ICommand LoadSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return YQg9pCLrFEt;
		}
	}

	public List<string> ConcreteGrades
	{
		[CompilerGenerated]
		get
		{
			return BYB9picBXqO;
		}
	}

	public List<string> RebarGrades
	{
		[CompilerGenerated]
		get
		{
			return DwA9pefeicE;
		}
	}

	public List<string> PileSections
	{
		[CompilerGenerated]
		get
		{
			return pfQ9plyo7iE;
		}
	}

	public string SelectedPileSection
	{
		get
		{
			return (string)h7o9pMtwwZU;
		}
		set
		{
			if (LWC9A8iJWmY(ref Unsafe.As<object, string>(ref h7o9pMtwwZU), value, "SelectedPileSection"))
			{
				kYX9Yvg3mLI(value);
			}
		}
	}

	public Array PileTypes
	{
		[CompilerGenerated]
		get
		{
			return th69p9OLRYu;
		}
	}

	public Array SoilTypes
	{
		[CompilerGenerated]
		get
		{
			return tYw9pxwaNSF;
		}
	}

	public Array ImportanceClasses
	{
		[CompilerGenerated]
		get
		{
			return rs79pm7CBXl;
		}
	}

	public Array CalcMethods
	{
		[CompilerGenerated]
		get
		{
			return X109pjAhdNd;
		}
	}

	public static List<string> SoilTypeValues
	{
		[CompilerGenerated]
		get
		{
			return fwE9pNIySHd;
		}
	}

	public ObservableCollection<WindComboFilterItem> ComboFilters
	{
		[CompilerGenerated]
		get
		{
			return hjp9pcV01iA;
		}
	}

	public ObservableCollection<string> AllComboNames
	{
		[CompilerGenerated]
		get
		{
			return sVh9pTMKIYd;
		}
	}

	public ObservableCollection<FilterItem> StoryFilters
	{
		[CompilerGenerated]
		get
		{
			return H7s9p3hxUDM;
		}
	}

	public ObservableCollection<WindComboFilterItem> BeamUlsComboFilters
	{
		[CompilerGenerated]
		get
		{
			return VJf9pZJsuUF;
		}
	}

	public ObservableCollection<WindComboFilterItem> BeamSlsComboFilters
	{
		[CompilerGenerated]
		get
		{
			return CRY9pPnSfwM;
		}
	}

	public ObservableCollection<WindComboFilterItem> BeamSlsLongComboFilters
	{
		[CompilerGenerated]
		get
		{
			return r1M9pRvxf0T;
		}
	}

	public ObservableCollection<string> EtabsSpringProperties
	{
		[CompilerGenerated]
		get
		{
			return NaV9pJFFJ0T;
		}
	}

	public string SelectedSpringProperty
	{
		get
		{
			return (string)Y2h9pDaQiti;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref Y2h9pDaQiti), value, "SelectedSpringProperty");
		}
	}

	public ObservableCollection<string> EtabsSlabSections
	{
		[CompilerGenerated]
		get
		{
			return pIH9pblP68B;
		}
	}

	public string SelectedSlabSection
	{
		get
		{
			return (string)hDy9pvm1LAC;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref hDy9pvm1LAC), value, "SelectedSlabSection");
		}
	}

	public ObservableCollection<string> EtabsConcreteMatNames
	{
		[CompilerGenerated]
		get
		{
			return CoZ9pBl64nR;
		}
	}

	public string SelectedConcreteMat
	{
		get
		{
			return (string)HuP9pGojw7U;
		}
		set
		{
			if (LWC9A8iJWmY(ref Unsafe.As<object, string>(ref HuP9pGojw7U), value, "SelectedConcreteMat"))
			{
				SelectedBeamMat = value;
			}
		}
	}

	public string SelectedBeamMat
	{
		get
		{
			return (string)Xjk9phatQa4;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref Xjk9phatQa4), value, "SelectedBeamMat");
		}
	}

	public ICommand CreateSlabSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return KLw9pwqfL3n;
		}
	}

	public ObservableCollection<string> EtabsStoryItems
	{
		[CompilerGenerated]
		get
		{
			return Bqn9pQUKqY5;
		}
	}

	public string SelectedModelStory
	{
		get
		{
			return (string)j6q9prQA07c;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref j6q9prQA07c), value, "SelectedModelStory");
		}
	}

	public string SelectedCheckStory
	{
		get
		{
			return (string)GT49pXx4rp1;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref GT49pXx4rp1), value, "SelectedCheckStory");
		}
	}

	public ObservableCollection<FoundationCheckResult> ModelFoundations
	{
		[CompilerGenerated]
		get
		{
			return D3S9p0St2qi;
		}
	}

	public FoundationCheckResult SelectedCheckResult
	{
		get
		{
			return (FoundationCheckResult)nrv9p2VcAvQ;
		}
		set
		{
			if (nrv9p2VcAvQ != null)
			{
				((MongCocBindableBase)nrv9p2VcAvQ).PropertyChanged -= t9c9YBFXZwo;
			}
			if (LWC9A8iJWmY(ref Unsafe.As<object, FoundationCheckResult>(ref nrv9p2VcAvQ), value, "SelectedCheckResult"))
			{
				EY79YQfFr4o();
				if (nrv9p2VcAvQ != null)
				{
					((MongCocBindableBase)nrv9p2VcAvQ).PropertyChanged += t9c9YBFXZwo;
				}
			}
		}
	}

	public ObservableCollection<PileReactionResult> SelectedPileHeadForces
	{
		[CompilerGenerated]
		get
		{
			return bIr9pIHohMx;
		}
	}

	public ICommand AddSoilLayerCommand
	{
		[CompilerGenerated]
		get
		{
			return zfI9pyZAkeP;
		}
	}

	public ICommand RemoveSoilLayerCommand
	{
		[CompilerGenerated]
		get
		{
			return P9t9pSZjSfu;
		}
	}

	public ICommand CalculateSptCommand
	{
		[CompilerGenerated]
		get
		{
			return kc39pWTWFid;
		}
	}

	public ICommand AddSptPointCommand
	{
		[CompilerGenerated]
		get
		{
			return cTW9p84TRGn;
		}
	}

	public ICommand RemoveSptPointCommand
	{
		[CompilerGenerated]
		get
		{
			return cih9p5iDhB5;
		}
	}

	public ICommand ImportSptExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return fnO9puSZOdL;
		}
	}

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return CWa9p1UivvW;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return QjK9p7jsmXY;
		}
	}

	public ICommand SelectAllStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return kT09pO7wI0p;
		}
	}

	public ICommand DeselectAllStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return HCH9pqL5kZQ;
		}
	}

	public PileInfo Pile
	{
		[CompilerGenerated]
		get
		{
			return Blk9pgrr7q6;
		}
	}

	public DesignParameters DesignParams
	{
		[CompilerGenerated]
		get
		{
			return dKt9pac21OH;
		}
	}

	public PileBearingCapacity BearingCapacity
	{
		[CompilerGenerated]
		get
		{
			return SBD9pKk4IXn;
		}
	}

	public ObservableCollection<SoilLayer> SoilLayers
	{
		[CompilerGenerated]
		get
		{
			return pa19pErl4O1;
		}
	}

	public ObservableCollection<SptDataPoint> SptDataPoints
	{
		[CompilerGenerated]
		get
		{
			return oa19p4PGkNI;
		}
	}

	public ObservableCollection<PileSegmentResult> SegmentResults
	{
		[CompilerGenerated]
		get
		{
			return fG29poP04Lm;
		}
	}

	public string BoreholeId
	{
		get
		{
			return bV29pkDtxSx;
		}
		set
		{
			LWC9A8iJWmY(ref bV29pkDtxSx, value, "BoreholeId");
		}
	}

	public double CustomRk
	{
		get
		{
			return Of29pAgMQFE;
		}
		set
		{
			LWC9A8iJWmY(ref Of29pAgMQFE, value, "CustomRk");
			if (DesignParams.CalcMethod == CapacityCalculationMethod.NhapTay)
			{
				BUb9YW5vRjL();
			}
		}
	}

	public ICommand CalculateCapacityCommand
	{
		[CompilerGenerated]
		get
		{
			return HdQ9pFSDOtf;
		}
	}

	public bool IsEtabsConnected
	{
		get
		{
			return mTC9pYi8oWY;
		}
		set
		{
			LWC9A8iJWmY(ref mTC9pYi8oWY, value, "IsEtabsConnected");
		}
	}

	public bool IsExportConnected
	{
		get
		{
			return W5U9ppccAvo;
		}
		set
		{
			LWC9A8iJWmY(ref W5U9ppccAvo, value, "IsExportConnected");
		}
	}

	public ObservableCollection<CsiProcessInfo> ExportInstances
	{
		[CompilerGenerated]
		get
		{
			return oCD9ptyUlHv;
		}
	}

	public ObservableCollection<string> ExportStoryItems
	{
		[CompilerGenerated]
		get
		{
			return oCT9pziV62A;
		}
	}

	public string SelectedExportStory
	{
		get
		{
			return (string)YQC9tnGQrNM;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref YQC9tnGQrNM), value, "SelectedExportStory");
		}
	}

	public ObservableCollection<WindComboFilterItem> SafeComboFilters
	{
		[CompilerGenerated]
		get
		{
			return EIC9tsDUGd6;
		}
	}

	public CsiProcessInfo SelectedExportInstance
	{
		get
		{
			return (CsiProcessInfo)EXW9tHBm2ao;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, CsiProcessInfo>(ref EXW9tHBm2ao), value, "SelectedExportInstance");
		}
	}

	public ICommand ScanExportInstancesCommand
	{
		[CompilerGenerated]
		get
		{
			return n4w9tUYiQ0a;
		}
	}

	public ICommand ConnectExportTargetCommand
	{
		[CompilerGenerated]
		get
		{
			return FJI9tLyDQ1O;
		}
	}

	public ICommand DisconnectExportCommand
	{
		[CompilerGenerated]
		get
		{
			return iNe9tCHMGrF;
		}
	}

	public string StatusMessage
	{
		get
		{
			return GHg9tig1pOZ;
		}
		set
		{
			LWC9A8iJWmY(ref GHg9tig1pOZ, value, "StatusMessage");
		}
	}

	public ObservableCollection<EtabsColumnReaction> EtabsReactions
	{
		[CompilerGenerated]
		get
		{
			return p1H9teI8Mmr;
		}
	}

	public ObservableCollection<EtabsColumnReaction> FilteredReactions
	{
		[CompilerGenerated]
		get
		{
			return Dtc9tl6IxhR;
		}
	}

	public ICommand ConnectEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return jQJ9tMD2jB4;
		}
	}

	public ICommand ReadForcesCommand
	{
		[CompilerGenerated]
		get
		{
			return mqW9t9c3018;
		}
	}

	public ObservableCollection<FoundationCheckResult> CheckResults
	{
		[CompilerGenerated]
		get
		{
			return Sqh9txQL9OJ;
		}
	}

	public ObservableCollection<FoundationBeamItem> GradeBeams
	{
		[CompilerGenerated]
		get
		{
			return CL19tm9SE00;
		}
	}

	public double BeamWidth
	{
		get
		{
			return WCB9tjQeh2B;
		}
		set
		{
			LWC9A8iJWmY(ref WCB9tjQeh2B, value, "BeamWidth");
			GKu9YgybM4K();
		}
	}

	public double BeamHeight
	{
		get
		{
			return kbV9tNONc7A;
		}
		set
		{
			LWC9A8iJWmY(ref kbV9tNONc7A, value, "BeamHeight");
			GKu9YgybM4K();
		}
	}

	public string BeamSectionDisplay
	{
		get
		{
			return eSo9tcs2vsJ;
		}
		set
		{
			LWC9A8iJWmY(ref eSo9tcs2vsJ, value, "BeamSectionDisplay");
		}
	}

	public ObservableCollection<string> EtabsFrameSections
	{
		[CompilerGenerated]
		get
		{
			return JLe9tT1yaCO;
		}
	}

	public string SelectedFrameSection
	{
		get
		{
			return (string)HIx9t35SfRn;
		}
		set
		{
			if (LWC9A8iJWmY(ref Unsafe.As<object, string>(ref HIx9t35SfRn), value, "SelectedFrameSection"))
			{
				HTj9YqHLwsq(value);
			}
		}
	}

	public double CapCoverTop
	{
		get
		{
			return dVR9tZ9hA8c;
		}
		set
		{
			LWC9A8iJWmY(ref dVR9tZ9hA8c, value, "CapCoverTop");
		}
	}

	public double CapCoverBot
	{
		get
		{
			return bJM9tPgHSVj;
		}
		set
		{
			LWC9A8iJWmY(ref bJM9tPgHSVj, value, "CapCoverBot");
		}
	}

	public double CapSafetyFactorTop
	{
		get
		{
			return CdO9tRQ73Ts;
		}
		set
		{
			LWC9A8iJWmY(ref CdO9tRQ73Ts, value, "CapSafetyFactorTop");
		}
	}

	public double CapSafetyFactorBot
	{
		get
		{
			return XKC9tJxh8Ya;
		}
		set
		{
			LWC9A8iJWmY(ref XKC9tJxh8Ya, value, "CapSafetyFactorBot");
		}
	}

	public string SelectedBeamLongRebarGrade
	{
		get
		{
			return hTN9tDyTCal;
		}
		set
		{
			LWC9A8iJWmY(ref hTN9tDyTCal, value, "SelectedBeamLongRebarGrade");
		}
	}

	public string SelectedBeamStirrupRebarGrade
	{
		get
		{
			return KE19tbMRebs;
		}
		set
		{
			LWC9A8iJWmY(ref KE19tbMRebs, value, "SelectedBeamStirrupRebarGrade");
		}
	}

	public double GradeBeamCover
	{
		get
		{
			return msj9tvAoCDr;
		}
		set
		{
			LWC9A8iJWmY(ref msj9tvAoCDr, value, "GradeBeamCover");
		}
	}

	public string SelectedBeamUlsCombo
	{
		get
		{
			return (string)gfy9tBtyXom;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref gfy9tBtyXom), value, "SelectedBeamUlsCombo");
		}
	}

	public string SelectedBeamSlsCombo
	{
		get
		{
			return (string)h6Q9tGXDljG;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref h6Q9tGXDljG), value, "SelectedBeamSlsCombo");
		}
	}

	public string SelectedBeamSlsLongCombo
	{
		get
		{
			return (string)XSO9thnkTdo;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref XSO9thnkTdo), value, "SelectedBeamSlsLongCombo");
		}
	}

	public ObservableCollection<SlabDesignResult> CapStripDesignResults
	{
		[CompilerGenerated]
		get
		{
			return Pfv9twPIJMr;
		}
	}

	public ObservableCollection<FoundationBeamDesignRow> GradeBeamDesignResults
	{
		[CompilerGenerated]
		get
		{
			return IGW9tQcb8Sg;
		}
	}

	public FoundationBeamDesignRow SelectedGradeBeamResult
	{
		get
		{
			return (FoundationBeamDesignRow)kQ69t63UbYB;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, FoundationBeamDesignRow>(ref kQ69t63UbYB), value, "SelectedGradeBeamResult");
		}
	}

	public SlabDesignResult SelectedCapStripResult
	{
		get
		{
			return (SlabDesignResult)SGr9trDbtc0;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, SlabDesignResult>(ref SGr9trDbtc0), value, "SelectedCapStripResult");
		}
	}

	public ICommand ImportCapStripsCommand
	{
		[CompilerGenerated]
		get
		{
			return uvR9tXHEYWK;
		}
		[CompilerGenerated]
		set
		{
			uvR9tXHEYWK = value;
		}
	}

	public ICommand CalculateGradeBeamSteelCommand
	{
		[CompilerGenerated]
		get
		{
			return lJu9t04xiQr;
		}
		[CompilerGenerated]
		set
		{
			lJu9t04xiQr = value;
		}
	}

	public bool IsPlacingMode
	{
		get
		{
			return OUw9t2eCne5;
		}
		set
		{
			OUw9t2eCne5 = value;
			OnPropertyChanged("IsPlacingMode");
		}
	}

	public bool ShowGrid
	{
		get
		{
			return HSR9tfFEhnG;
		}
		set
		{
			HSR9tfFEhnG = value;
			OnPropertyChanged("ShowGrid");
		}
	}

	public bool ShowColumns
	{
		get
		{
			return zXK9tIqtj0x;
		}
		set
		{
			zXK9tIqtj0x = value;
			OnPropertyChanged("ShowColumns");
		}
	}

	public bool ShowBeams
	{
		get
		{
			return bi89ty5Dpq1;
		}
		set
		{
			bi89ty5Dpq1 = value;
			OnPropertyChanged("ShowBeams");
		}
	}

	public bool ShowSlabs
	{
		get
		{
			return Myj9tSjSB39;
		}
		set
		{
			Myj9tSjSB39 = value;
			OnPropertyChanged("ShowSlabs");
		}
	}

	public bool IsGroupSelectionMode
	{
		get
		{
			return Jyt9tWwU6fA;
		}
		set
		{
			Jyt9tWwU6fA = value;
			OnPropertyChanged("IsGroupSelectionMode");
		}
	}

	public bool ShowCheckText
	{
		get
		{
			return grE9t8gbF0h;
		}
		set
		{
			grE9t8gbF0h = value;
			OnPropertyChanged("ShowCheckText");
		}
	}

	public PileFootingPointResult SelectedPileCheckResult
	{
		get
		{
			return (PileFootingPointResult)uTB9t5GoeJb;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, PileFootingPointResult>(ref uTB9t5GoeJb), value, "SelectedPileCheckResult");
		}
	}

	public bool ShowFoundationMark
	{
		get
		{
			return sMP9tub4e90;
		}
		set
		{
			sMP9tub4e90 = value;
			OnPropertyChanged("ShowFoundationMark");
		}
	}

	public bool ShowFoundationSize
	{
		get
		{
			return qG69t10H4WY;
		}
		set
		{
			qG69t10H4WY = value;
			OnPropertyChanged("ShowFoundationSize");
		}
	}

	public bool ShowPunchingStatus
	{
		get
		{
			return MVv9t7Y2AjG;
		}
		set
		{
			MVv9t7Y2AjG = value;
			OnPropertyChanged("ShowPunchingStatus");
		}
	}

	public bool ShowFs
	{
		get
		{
			return K1S9tO5bZ2C;
		}
		set
		{
			K1S9tO5bZ2C = value;
			OnPropertyChanged("ShowFs");
		}
	}

	public bool ShowBeamMark
	{
		get
		{
			return Vpl9tqGZ78B;
		}
		set
		{
			Vpl9tqGZ78B = value;
			OnPropertyChanged("ShowBeamMark");
		}
	}

	public bool ShowBeamSize
	{
		get
		{
			return gDY9tgEtIwf;
		}
		set
		{
			gDY9tgEtIwf = value;
			OnPropertyChanged("ShowBeamSize");
		}
	}

	public bool ShowCapRebar
	{
		get
		{
			return xTr9taDWnia;
		}
		set
		{
			xTr9taDWnia = value;
			OnPropertyChanged("ShowCapRebar");
		}
	}

	public bool ShowBeamRebar
	{
		get
		{
			return WwC9tKmruT7;
		}
		set
		{
			WwC9tKmruT7 = value;
			OnPropertyChanged("ShowBeamRebar");
		}
	}

	public bool ShowCapRebarTop
	{
		get
		{
			return yPq9tE9nn9y;
		}
		set
		{
			yPq9tE9nn9y = value;
			OnPropertyChanged("ShowCapRebarTop");
		}
	}

	public bool ShowCapRebarBot
	{
		get
		{
			return y1S9t4XAwxD;
		}
		set
		{
			y1S9t4XAwxD = value;
			OnPropertyChanged("ShowCapRebarBot");
		}
	}

	public bool ShowBeamRebarLong
	{
		get
		{
			return W319toK7LH8;
		}
		set
		{
			W319toK7LH8 = value;
			OnPropertyChanged("ShowBeamRebarLong");
		}
	}

	public bool ShowBeamRebarStir
	{
		get
		{
			return hiw9tkQ5Zmp;
		}
		set
		{
			hiw9tkQ5Zmp = value;
			OnPropertyChanged("ShowBeamRebarStir");
		}
	}

	public ICommand CalculateFoundationCommand
	{
		[CompilerGenerated]
		get
		{
			return Hr29tAif3SR;
		}
	}

	public ICommand ApplyToEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return cCf9tFF9Mow;
		}
	}

	public ICommand ExportAutoCADCommand
	{
		[CompilerGenerated]
		get
		{
			return MP29tYl9kw6;
		}
	}

	public ICommand ImportAutoCADCommand
	{
		[CompilerGenerated]
		get
		{
			return iIU9td7uxRy;
		}
	}

	public ICommand DeleteBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return RoO9tpTJNJl;
		}
	}

	public ICommand CreateBeamSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return QX99ttQZgTS;
		}
	}

	public ICommand AutoLayoutBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return hvN9tzeAb1x;
		}
	}

	public ICommand ReadPileReactionsCommand
	{
		[CompilerGenerated]
		get
		{
			return FPj9zVfd0Oy;
		}
	}

	public ICommand ReadEtabsPlanAndReactionsCommand
	{
		[CompilerGenerated]
		get
		{
			return a759znrI0wq;
		}
	}

	public ICommand ReadSafePlanAndReactionsCommand
	{
		[CompilerGenerated]
		get
		{
			return GEY9zsL7nVu;
		}
	}

	public ICommand UpdateSelectedBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return MoH9zHlpCXV;
		}
	}

	public ICommand ClearAllBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return vhO9zUoDdS2;
		}
	}

	public ICommand ClearAutoCADDataCommand
	{
		[CompilerGenerated]
		get
		{
			return tcZ9zLFV8qM;
		}
	}

	public ICommand GroupFoundationsCommand
	{
		[CompilerGenerated]
		get
		{
			return MJb9zCSSU22;
		}
	}

	public ICommand UngroupFoundationsCommand
	{
		[CompilerGenerated]
		get
		{
			return JCG9zimFGss;
		}
	}

	public List<dynamic> GridLinesX
	{
		[CompilerGenerated]
		get
		{
			return ghb9zecMSFF;
		}
		[CompilerGenerated]
		set
		{
			ghb9zecMSFF = value;
		}
	}

	public List<dynamic> GridLinesY
	{
		[CompilerGenerated]
		get
		{
			return RD69zlONCS2;
		}
		[CompilerGenerated]
		set
		{
			RD69zlONCS2 = value;
		}
	}

	public List<dynamic> EtabsColumns
	{
		[CompilerGenerated]
		get
		{
			return vIq9zMuql9U;
		}
		[CompilerGenerated]
		set
		{
			vIq9zMuql9U = value;
		}
	}

	public List<dynamic> EtabsBeams
	{
		[CompilerGenerated]
		get
		{
			return ln59z9VJYwj;
		}
		[CompilerGenerated]
		set
		{
			ln59z9VJYwj = value;
		}
	}

	public List<dynamic> EtabsSlabs
	{
		[CompilerGenerated]
		get
		{
			return mOx9zxCAmWE;
		}
		[CompilerGenerated]
		set
		{
			mOx9zxCAmWE = value;
		}
	}

	public ObservableCollection<PileFootingPointResult> PileCheckResults
	{
		[CompilerGenerated]
		get
		{
			return z5r9zmUBmyk;
		}
	}

	public double CheckGammaN
	{
		get
		{
			return y2G9zjdkFP4;
		}
		set
		{
			LWC9A8iJWmY(ref y2G9zjdkFP4, value, "CheckGammaN");
		}
	}

	public double CheckQr
	{
		get
		{
			return T1k9zNiqZjd;
		}
		set
		{
			LWC9A8iJWmY(ref T1k9zNiqZjd, value, "CheckQr");
		}
	}

	public double CheckWPile
	{
		get
		{
			return sbo9zcbRclj;
		}
		set
		{
			LWC9A8iJWmY(ref sbo9zcbRclj, value, "CheckWPile");
		}
	}

	private void FWg9YJyMsMp()
	{
		V0v9pHFw5Fd = new PileFoundationEtabsReader();
	}

	public TinhmongcocViewModel()
	{
		try
		{
			FWg9YJyMsMp();
		}
		catch
		{
			V0v9pHFw5Fd = null;
		}
		Blk9pgrr7q6 = new PileInfo();
		Pile.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			BearingCapacity.Pvl = PileDesignCalculator.DZj9AP4pmOa(Pile);
		};
		dKt9pac21OH = new DesignParameters
		{
			GammaK = 1.5
		};
		SBD9pKk4IXn = new PileBearingCapacity();
		pa19pErl4O1 = new ObservableCollection<SoilLayer>
		{
			new SoilLayer
			{
				Name = "Lớp 1",
				Type = "Sét pha",
				Thickness = 1.5,
				IL = 0.5,
				SPT = 3.0,
				Cu = 25.0,
				IsCohesive = true
			},
			new SoilLayer
			{
				Name = "Lớp 2",
				Type = "Sét pha",
				Thickness = 5.5,
				IL = 0.5,
				SPT = 4.0,
				Cu = 25.0,
				IsCohesive = true
			},
			new SoilLayer
			{
				Name = "Lớp 3",
				Type = "Cát mịn",
				Thickness = 3.5,
				IL = 0.0,
				SPT = 6.0,
				Cu = 0.0,
				IsCohesive = false
			},
			new SoilLayer
			{
				Name = "Lớp 4",
				Type = "Cát mịn",
				Thickness = 1.7,
				IL = 0.0,
				SPT = 10.0,
				Cu = 0.0,
				IsCohesive = false
			},
			new SoilLayer
			{
				Name = "Lớp 5",
				Type = "Cát vừa",
				Thickness = 14.8,
				IL = 0.0,
				SPT = 14.0,
				Cu = 0.0,
				IsCohesive = false
			},
			new SoilLayer
			{
				Name = "Lớp 6",
				Type = "Cát thô",
				Thickness = 11.2,
				IL = 0.0,
				SPT = 25.0,
				Cu = 0.0,
				IsCohesive = false
			},
			new SoilLayer
			{
				Name = "Lớp 7",
				Type = "Cát thô",
				Thickness = 11.8,
				IL = 0.0,
				SPT = 50.0,
				Cu = 0.0,
				IsCohesive = false
			}
		};
		oa19p4PGkNI = new ObservableCollection<SptDataPoint>
		{
			new SptDataPoint
			{
				Depth = 0.0,
				SptValue = 0.0
			},
			new SptDataPoint
			{
				Depth = 1.0,
				SptValue = 4.0
			},
			new SptDataPoint
			{
				Depth = 2.0,
				SptValue = 3.0
			},
			new SptDataPoint
			{
				Depth = 3.0,
				SptValue = 3.0
			},
			new SptDataPoint
			{
				Depth = 4.0,
				SptValue = 5.0
			},
			new SptDataPoint
			{
				Depth = 5.5,
				SptValue = 6.0
			},
			new SptDataPoint
			{
				Depth = 10.0,
				SptValue = 8.0
			},
			new SptDataPoint
			{
				Depth = 12.0,
				SptValue = 12.0
			},
			new SptDataPoint
			{
				Depth = 14.0,
				SptValue = 13.0
			},
			new SptDataPoint
			{
				Depth = 15.0,
				SptValue = 13.0
			},
			new SptDataPoint
			{
				Depth = 16.0,
				SptValue = 13.0
			},
			new SptDataPoint
			{
				Depth = 18.0,
				SptValue = 14.0
			},
			new SptDataPoint
			{
				Depth = 20.0,
				SptValue = 12.0
			},
			new SptDataPoint
			{
				Depth = 25.0,
				SptValue = 15.0
			},
			new SptDataPoint
			{
				Depth = 28.0,
				SptValue = 15.0
			},
			new SptDataPoint
			{
				Depth = 30.0,
				SptValue = 17.0
			},
			new SptDataPoint
			{
				Depth = 31.0,
				SptValue = 20.0
			},
			new SptDataPoint
			{
				Depth = 32.0,
				SptValue = 25.0
			},
			new SptDataPoint
			{
				Depth = 33.0,
				SptValue = 20.0
			},
			new SptDataPoint
			{
				Depth = 35.0,
				SptValue = 27.0
			},
			new SptDataPoint
			{
				Depth = 40.0,
				SptValue = 30.0
			},
			new SptDataPoint
			{
				Depth = 41.0,
				SptValue = 24.0
			},
			new SptDataPoint
			{
				Depth = 42.0,
				SptValue = 32.0
			},
			new SptDataPoint
			{
				Depth = 45.0,
				SptValue = 50.0
			},
			new SptDataPoint
			{
				Depth = 46.0,
				SptValue = 50.0
			},
			new SptDataPoint
			{
				Depth = 48.0,
				SptValue = 50.0
			},
			new SptDataPoint
			{
				Depth = 49.0,
				SptValue = 50.0
			},
			new SptDataPoint
			{
				Depth = 50.0,
				SptValue = 50.0
			}
		};
		fG29poP04Lm = new ObservableCollection<PileSegmentResult>();
		p1H9teI8Mmr = new ObservableCollection<EtabsColumnReaction>();
		Dtc9tl6IxhR = new ObservableCollection<EtabsColumnReaction>();
		Sqh9txQL9OJ = new ObservableCollection<FoundationCheckResult>();
		BUb9YW5vRjL();
		jQJ9tMD2jB4 = new TinhmongcocRelayCommand((object object_19) =>
		{
			YWZ9Y88xKn7();
		});
		mqW9t9c3018 = new TinhmongcocRelayCommand((object object_19) =>
		{
			LXo9Y7U1Eve();
		}, (object object_19) => IsEtabsConnected);
		HdQ9pFSDOtf = new TinhmongcocRelayCommand((object object_19) =>
		{
			BUb9YW5vRjL();
		});
		Hr29tAif3SR = new TinhmongcocRelayCommand((object object_19) =>
		{
			jAF9YdijSkS();
		}, (object object_19) => FilteredReactions.Any());
		cCf9tFF9Mow = new TinhmongcocRelayCommand((object object_19) =>
		{
			wZf9YzhGHbA();
		}, (object object_19) => CheckResults.Any((FoundationCheckResult r) => r.IsPass));
		MP29tYl9kw6 = new TinhmongcocRelayCommand((object object_19) =>
		{
			P0h9dVrXj8T();
		}, (object object_19) => ModelFoundations.Count > 0);
		iIU9td7uxRy = new TinhmongcocRelayCommand((object object_19) =>
		{
			YSB9dnw84g1();
		});
		RoO9tpTJNJl = new TinhmongcocRelayCommand((object object_19) =>
		{
			tsj9YoXFhqb(object_19 as FoundationBeamItem);
		});
		zfI9pyZAkeP = new TinhmongcocRelayCommand((object object_19) =>
		{
			Kgn9YXs2ByD();
		});
		P9t9pSZjSfu = new TinhmongcocRelayCommand((object object_19) =>
		{
			L949Y0ygEm8();
		}, (object object_19) => SoilLayers.Count > 0);
		kc39pWTWFid = new TinhmongcocRelayCommand((object object_19) =>
		{
			DesignParams.CalcMethod = CapacityCalculationMethod.SPT;
			BUb9YW5vRjL();
		});
		cTW9p84TRGn = new TinhmongcocRelayCommand((object object_19) =>
		{
			yU69Y2kuq21();
		});
		cih9p5iDhB5 = new TinhmongcocRelayCommand((object object_19) =>
		{
			kyi9Yf5tpPo();
		}, (object object_19) => SptDataPoints.Count > 0);
		fnO9puSZOdL = new TinhmongcocRelayCommand((object object_19) =>
		{
			PVR9YIJyPvG();
		});
		CWa9p1UivvW = new TinhmongcocRelayCommand((object object_19) =>
		{
			iYW9Y63pBfr(ComboFilters, bool_22: true);
		});
		QjK9p7jsmXY = new TinhmongcocRelayCommand((object object_19) =>
		{
			iYW9Y63pBfr(ComboFilters, bool_22: false);
		});
		kT09pO7wI0p = new TinhmongcocRelayCommand((object object_19) =>
		{
			iYW9Y63pBfr(StoryFilters, bool_22: true);
		});
		HCH9pqL5kZQ = new TinhmongcocRelayCommand((object object_19) =>
		{
			iYW9Y63pBfr(StoryFilters, bool_22: false);
		});
		KLw9pwqfL3n = new TinhmongcocRelayCommand((object object_19) =>
		{
			mQu9YpprpYU();
		}, (object object_19) => IsEtabsConnected);
		QX99ttQZgTS = new TinhmongcocRelayCommand((object object_19) =>
		{
			j2H9YtNBC2F();
		}, (object object_19) => IsEtabsConnected);
		hvN9tzeAb1x = new TinhmongcocRelayCommand((object object_19) =>
		{
			gKg9YkqgrFy(null);
		});
		FPj9zVfd0Oy = new TinhmongcocRelayCommand((object object_19) =>
		{
			jgP9Ya3hnMk();
		});
		a759znrI0wq = new TinhmongcocRelayCommand((object object_19) =>
		{
			NhY9YKKnMf6();
		});
		GEY9zsL7nVu = new TinhmongcocRelayCommand((object object_19) =>
		{
			gmW9YEq1072();
		});
		MoH9zHlpCXV = new TinhmongcocRelayCommand(loJ9dLq0GJb);
		vhO9zUoDdS2 = new TinhmongcocRelayCommand((object object_19) =>
		{
			Go69dCkXUE5();
		});
		tcZ9zLFV8qM = new TinhmongcocRelayCommand((object object_19) =>
		{
			Fys9diNpcEH();
		});
		MJb9zCSSU22 = new TinhmongcocRelayCommand((object object_19) =>
		{
			lan9YFx82TL();
		});
		JCG9zimFGss = new TinhmongcocRelayCommand((object object_19) =>
		{
			gDp9YYJ2Ysy();
		});
		n4w9tUYiQ0a = new TinhmongcocRelayCommand((object object_19) =>
		{
			a0v9Y5v7php();
		});
		FJI9tLyDQ1O = new TinhmongcocRelayCommand((object object_19) =>
		{
			WtJ9YuUwEL8();
		});
		iNe9tCHMGrF = new TinhmongcocRelayCommand((object object_19) =>
		{
			gW79Y1huYCN();
		});
		go89pLXKKJg = new TinhmongcocRelayCommand((object object_19) =>
		{
			xcg9YDfHdGD();
		});
		YQg9pCLrFEt = new TinhmongcocRelayCommand((object object_19) =>
		{
			YJl9Ybw0Bba();
		});
		ImportCapStripsCommand = new TinhmongcocRelayCommand((object object_19) =>
		{
			m149dlayNEJ();
		});
		CalculateGradeBeamSteelCommand = new TinhmongcocRelayCommand((object object_19) =>
		{
			rhX9djxepDX();
		});
		SelectedConcreteMat = "B25";
		SelectedBeamMat = "B25";
	}

	private void xcg9YDfHdGD()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = "Lưu phiên làm việc Móng Cọc",
			Filter = "HT Structural Pile Foundation (*.htpile)|*.htpile|ETABS Pile Session (*.etabspile)|*.etabspile",
			DefaultExt = ".htpile"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			PileSessionData iSAuGO9FfmR9ujnAgRp2 = new PileSessionData
			{
				Pile = Pile,
				DesignParams = DesignParams,
				BearingCapacity = BearingCapacity,
				SoilLayers = SoilLayers.ToList(),
				SptDataPoints = SptDataPoints.ToList(),
				BoreholeId = BoreholeId,
				CustomRk = CustomRk,
				SelectedPileSection = SelectedPileSection,
				ComboFilters = ComboFilters.ToList(),
				StoryFilters = StoryFilters.ToList(),
				AllowedRebarDiameters = ((DesignParams.AllowedRebarDiameters != null) ? DesignParams.AllowedRebarDiameters.ToList() : new List<FilterItem>()),
				EtabsReactions = EtabsReactions.ToList(),
				FilteredReactions = FilteredReactions.ToList(),
				SegmentResults = SegmentResults.ToList(),
				ModelFoundations = ModelFoundations.ToList(),
				SelectedSpringProperty = SelectedSpringProperty,
				SelectedSlabSection = SelectedSlabSection,
				SelectedConcreteMat = SelectedConcreteMat,
				SelectedBeamMat = SelectedBeamMat,
				SelectedModelStory = SelectedModelStory,
				SelectedCheckStory = SelectedCheckStory,
				BeamUlsComboFilters = BeamUlsComboFilters.ToList(),
				BeamSlsComboFilters = BeamSlsComboFilters.ToList(),
				BeamSlsLongComboFilters = BeamSlsLongComboFilters.ToList(),
				IsEtabsConnected = IsEtabsConnected,
				GridLinesX = ((GridLinesX == null) ? new List<AutoCadGridLineDto>() : GridLinesX.Cast<AutoCadGridLineDto>().ToList()),
				GridLinesY = ((GridLinesY == null) ? new List<AutoCadGridLineDto>() : GridLinesY.Cast<AutoCadGridLineDto>().ToList())
			};
			if (saveFileDialog.FileName.EndsWith(".etabspile", StringComparison.OrdinalIgnoreCase))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(PileSessionData));
				using StreamWriter textWriter = new StreamWriter(saveFileDialog.FileName, append: false, Encoding.UTF8);
				xmlSerializer.Serialize(textWriter, iSAuGO9FfmR9ujnAgRp2);
			}
			else
			{
				DesignSettingsDatabase.Oaa9YeJUjul(saveFileDialog.FileName, iSAuGO9FfmR9ujnAgRp2);
			}
			StatusMessage = "Đã lưu phiên làm việc: " + Path.GetFileName(saveFileDialog.FileName);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi lưu file: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void YJl9Ybw0Bba()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = "Mở phiên làm việc Móng Cọc",
			Filter = "HT Structural Pile Foundation (*.htpile;*.etabspile)|*.htpile;*.etabspile|SQLite Pile Project (*.htpile)|*.htpile|ETABS Pile Session (*.etabspile)|*.etabspile",
			DefaultExt = ".htpile"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			PileSessionData iSAuGO9FfmR9ujnAgRp2 = null;
			if (!DesignSettingsDatabase.OYS9YChnLCK(openFileDialog.FileName))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(PileSessionData));
				using StreamReader textReader = new StreamReader(openFileDialog.FileName, Encoding.UTF8);
				iSAuGO9FfmR9ujnAgRp2 = (PileSessionData)xmlSerializer.Deserialize(textReader);
			}
			else
			{
				iSAuGO9FfmR9ujnAgRp2 = DesignSettingsDatabase.d109Yld8Cy5(openFileDialog.FileName);
			}
			if (iSAuGO9FfmR9ujnAgRp2 == null)
			{
				throw new Exception("Không thể đọc dữ liệu từ file đã chọn.");
			}
			if (iSAuGO9FfmR9ujnAgRp2.Pile != null)
			{
				Pile.Type = iSAuGO9FfmR9ujnAgRp2.Pile.Type;
				Pile.Shape = iSAuGO9FfmR9ujnAgRp2.Pile.Shape;
				Pile.Diameter = iSAuGO9FfmR9ujnAgRp2.Pile.Diameter;
				Pile.Length = iSAuGO9FfmR9ujnAgRp2.Pile.Length;
				Pile.TopElevation = iSAuGO9FfmR9ujnAgRp2.Pile.TopElevation;
				Pile.TipElevation = iSAuGO9FfmR9ujnAgRp2.Pile.TipElevation;
				Pile.EtaFactor = iSAuGO9FfmR9ujnAgRp2.Pile.EtaFactor;
				Pile.ConcreteGrade = iSAuGO9FfmR9ujnAgRp2.Pile.ConcreteGrade;
				Pile.RebarGrade = iSAuGO9FfmR9ujnAgRp2.Pile.RebarGrade;
				Pile.RebarCount = iSAuGO9FfmR9ujnAgRp2.Pile.RebarCount;
				Pile.RebarDiameter = iSAuGO9FfmR9ujnAgRp2.Pile.RebarDiameter;
			}
			if (iSAuGO9FfmR9ujnAgRp2.DesignParams != null)
			{
				DesignParams.ImpClass = iSAuGO9FfmR9ujnAgRp2.DesignParams.ImpClass;
				DesignParams.GammaK = iSAuGO9FfmR9ujnAgRp2.DesignParams.GammaK;
				DesignParams.GammaConcrete = iSAuGO9FfmR9ujnAgRp2.DesignParams.GammaConcrete;
				DesignParams.GammaSoil = iSAuGO9FfmR9ujnAgRp2.DesignParams.GammaSoil;
				DesignParams.DepthFoundation = iSAuGO9FfmR9ujnAgRp2.DesignParams.DepthFoundation;
				DesignParams.PileCapHeight = iSAuGO9FfmR9ujnAgRp2.DesignParams.PileCapHeight;
				DesignParams.CapConcreteGrade = iSAuGO9FfmR9ujnAgRp2.DesignParams.CapConcreteGrade;
				DesignParams.CapRebarGrade = iSAuGO9FfmR9ujnAgRp2.DesignParams.CapRebarGrade;
				DesignParams.MomentFactor = iSAuGO9FfmR9ujnAgRp2.DesignParams.MomentFactor;
				DesignParams.CalcMethod = iSAuGO9FfmR9ujnAgRp2.DesignParams.CalcMethod;
				DesignParams.SpacingA = iSAuGO9FfmR9ujnAgRp2.DesignParams.SpacingA;
				DesignParams.EdgeMarginC = iSAuGO9FfmR9ujnAgRp2.DesignParams.EdgeMarginC;
				DesignParams.GammaTb = iSAuGO9FfmR9ujnAgRp2.DesignParams.GammaTb;
				if (iSAuGO9FfmR9ujnAgRp2.AllowedRebarDiameters != null)
				{
					DesignParams.AllowedRebarDiameters.Clear();
					foreach (FilterItem allowedRebarDiameter in iSAuGO9FfmR9ujnAgRp2.AllowedRebarDiameters)
					{
						DesignParams.AllowedRebarDiameters.Add(allowedRebarDiameter);
					}
				}
			}
			if (iSAuGO9FfmR9ujnAgRp2.BearingCapacity != null)
			{
				BearingCapacity.Qb = iSAuGO9FfmR9ujnAgRp2.BearingCapacity.Qb;
				BearingCapacity.QbForce = iSAuGO9FfmR9ujnAgRp2.BearingCapacity.QbForce;
				BearingCapacity.QfForce = iSAuGO9FfmR9ujnAgRp2.BearingCapacity.QfForce;
				BearingCapacity.Rk = iSAuGO9FfmR9ujnAgRp2.BearingCapacity.Rk;
				BearingCapacity.Rd = iSAuGO9FfmR9ujnAgRp2.BearingCapacity.Rd;
				BearingCapacity.Pvl = iSAuGO9FfmR9ujnAgRp2.BearingCapacity.Pvl;
			}
			BoreholeId = iSAuGO9FfmR9ujnAgRp2.BoreholeId;
			CustomRk = iSAuGO9FfmR9ujnAgRp2.CustomRk;
			SelectedPileSection = iSAuGO9FfmR9ujnAgRp2.SelectedPileSection;
			SoilLayers.Clear();
			if (iSAuGO9FfmR9ujnAgRp2.SoilLayers != null)
			{
				foreach (SoilLayer soilLayer in iSAuGO9FfmR9ujnAgRp2.SoilLayers)
				{
					SoilLayers.Add(soilLayer);
				}
			}
			SptDataPoints.Clear();
			if (iSAuGO9FfmR9ujnAgRp2.SptDataPoints != null)
			{
				foreach (SptDataPoint sptDataPoint in iSAuGO9FfmR9ujnAgRp2.SptDataPoints)
				{
					SptDataPoints.Add(sptDataPoint);
				}
			}
			ComboFilters.Clear();
			if (iSAuGO9FfmR9ujnAgRp2.ComboFilters != null)
			{
				foreach (WindComboFilterItem comboFilter in iSAuGO9FfmR9ujnAgRp2.ComboFilters)
				{
					ComboFilters.Add(comboFilter);
				}
			}
			StoryFilters.Clear();
			if (iSAuGO9FfmR9ujnAgRp2.StoryFilters != null)
			{
				foreach (FilterItem storyFilter in iSAuGO9FfmR9ujnAgRp2.StoryFilters)
				{
					StoryFilters.Add(storyFilter);
				}
			}
			EtabsReactions.Clear();
			if (iSAuGO9FfmR9ujnAgRp2.EtabsReactions != null)
			{
				foreach (EtabsColumnReaction etabsReaction in iSAuGO9FfmR9ujnAgRp2.EtabsReactions)
				{
					EtabsReactions.Add(etabsReaction);
				}
			}
			FilteredReactions.Clear();
			if (iSAuGO9FfmR9ujnAgRp2.FilteredReactions != null)
			{
				foreach (EtabsColumnReaction filteredReaction in iSAuGO9FfmR9ujnAgRp2.FilteredReactions)
				{
					FilteredReactions.Add(filteredReaction);
				}
			}
			SegmentResults.Clear();
			if (iSAuGO9FfmR9ujnAgRp2.SegmentResults != null)
			{
				foreach (PileSegmentResult segmentResult in iSAuGO9FfmR9ujnAgRp2.SegmentResults)
				{
					SegmentResults.Add(segmentResult);
				}
			}
			ModelFoundations.Clear();
			if (iSAuGO9FfmR9ujnAgRp2.ModelFoundations != null)
			{
				foreach (FoundationCheckResult modelFoundation in iSAuGO9FfmR9ujnAgRp2.ModelFoundations)
				{
					modelFoundation.BuildAvailableLayouts(modelFoundation.PileCount, modelFoundation.SelectedLayoutId);
					ModelFoundations.Add(modelFoundation);
				}
			}
			SelectedSpringProperty = iSAuGO9FfmR9ujnAgRp2.SelectedSpringProperty;
			SelectedSlabSection = iSAuGO9FfmR9ujnAgRp2.SelectedSlabSection;
			SelectedConcreteMat = iSAuGO9FfmR9ujnAgRp2.SelectedConcreteMat;
			SelectedBeamMat = iSAuGO9FfmR9ujnAgRp2.SelectedBeamMat;
			SelectedModelStory = iSAuGO9FfmR9ujnAgRp2.SelectedModelStory;
			SelectedCheckStory = iSAuGO9FfmR9ujnAgRp2.SelectedCheckStory;
			IsEtabsConnected = iSAuGO9FfmR9ujnAgRp2.IsEtabsConnected;
			BeamUlsComboFilters.Clear();
			if (iSAuGO9FfmR9ujnAgRp2.BeamUlsComboFilters == null || iSAuGO9FfmR9ujnAgRp2.BeamUlsComboFilters.Count <= 0)
			{
				foreach (string allComboName in AllComboNames)
				{
					BeamUlsComboFilters.Add(new WindComboFilterItem
					{
						Name = allComboName,
						IsChecked = false
					});
				}
			}
			else
			{
				foreach (WindComboFilterItem beamUlsComboFilter in iSAuGO9FfmR9ujnAgRp2.BeamUlsComboFilters)
				{
					BeamUlsComboFilters.Add(beamUlsComboFilter);
				}
			}
			BeamSlsComboFilters.Clear();
			if (iSAuGO9FfmR9ujnAgRp2.BeamSlsComboFilters == null || iSAuGO9FfmR9ujnAgRp2.BeamSlsComboFilters.Count <= 0)
			{
				foreach (string allComboName2 in AllComboNames)
				{
					BeamSlsComboFilters.Add(new WindComboFilterItem
					{
						Name = allComboName2,
						IsChecked = false
					});
				}
			}
			else
			{
				foreach (WindComboFilterItem beamSlsComboFilter in iSAuGO9FfmR9ujnAgRp2.BeamSlsComboFilters)
				{
					BeamSlsComboFilters.Add(beamSlsComboFilter);
				}
			}
			BeamSlsLongComboFilters.Clear();
			if (iSAuGO9FfmR9ujnAgRp2.BeamSlsLongComboFilters == null || iSAuGO9FfmR9ujnAgRp2.BeamSlsLongComboFilters.Count <= 0)
			{
				foreach (string allComboName3 in AllComboNames)
				{
					BeamSlsLongComboFilters.Add(new WindComboFilterItem
					{
						Name = allComboName3,
						IsChecked = false
					});
				}
			}
			else
			{
				foreach (WindComboFilterItem beamSlsLongComboFilter in iSAuGO9FfmR9ujnAgRp2.BeamSlsLongComboFilters)
				{
					BeamSlsLongComboFilters.Add(beamSlsLongComboFilter);
				}
			}
			if (iSAuGO9FfmR9ujnAgRp2.GridLinesX == null)
			{
				GridLinesX = new List<object>();
			}
			else
			{
				GridLinesX = iSAuGO9FfmR9ujnAgRp2.GridLinesX.Cast<object>().ToList();
			}
			if (iSAuGO9FfmR9ujnAgRp2.GridLinesY != null)
			{
				GridLinesY = iSAuGO9FfmR9ujnAgRp2.GridLinesY.Cast<object>().ToList();
			}
			else
			{
				GridLinesY = new List<object>();
			}
			StatusMessage = "Đã nạp phiên làm việc: " + Path.GetFileName(openFileDialog.FileName);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void kYX9Yvg3mLI(string string_5)
	{
		if (!string.IsNullOrEmpty(string_5))
		{
			Match match = Regex.Match(string_5, "\\d+");
			if (match.Success && double.TryParse(match.Value, out var result))
			{
				Pile.Diameter = result;
				Pile.Shape = ((string_5.IndexOf("Tròn", StringComparison.OrdinalIgnoreCase) < 0) ? PileShape.Vuong : PileShape.Tron);
				DesignParams.SpacingA = 3.0 * result;
				BUb9YW5vRjL();
			}
		}
	}

	private void t9c9YBFXZwo(object sender, PropertyChangedEventArgs e)
	{
		if (a0b9pfpGDR7 || nrv9p2VcAvQ == null)
		{
			return;
		}
		if (!(e.PropertyName == "SelectedLayoutId") && !(e.PropertyName == "UserRotation") && !(e.PropertyName == "IsMirrored"))
		{
			if (e.PropertyName == "SelectedEdgeIndex" || e.PropertyName == "SelectedPositionIndex")
			{
				eRP9YGVWt0d();
			}
			else if (e.PropertyName == "IsOffsetMode")
			{
				OnPropertyChanged("SelectedCheckResult");
			}
		}
		else
		{
			pr09Yhk3jcj();
		}
	}

	private void eRP9YGVWt0d()
	{
		if (nrv9p2VcAvQ != null && ((FoundationCheckResult)nrv9p2VcAvQ).FoundationLayout?.SlabProfile != null)
		{
			List<(double, double)> slabProfile = ((FoundationCheckResult)nrv9p2VcAvQ).FoundationLayout.SlabProfile;
			if (slabProfile.Count >= 3)
			{
				(double, double) tuple = PileGroupGeometryHelper.pJMmoosj4AV(((FoundationCheckResult)nrv9p2VcAvQ).SelectedEdgeIndex switch
				{
					3 => "Right", 
					2 => "Left", 
					1 => "Top", 
					0 => "Bottom", 
					_ => "Bottom", 
				}, ((FoundationCheckResult)nrv9p2VcAvQ).SelectedPositionIndex switch
				{
					2 => "Right", 
					1 => "Middle", 
					0 => "Left", 
					_ => "Middle", 
				}, slabProfile);
				((FoundationCheckResult)nrv9p2VcAvQ).UserOffsetX = tuple.Item1;
				((FoundationCheckResult)nrv9p2VcAvQ).UserOffsetY = tuple.Item2;
				OnPropertyChanged("SelectedCheckResult");
			}
		}
	}

	private void pr09Yhk3jcj()
	{
		if (nrv9p2VcAvQ == null)
		{
			return;
		}
		a0b9pfpGDR7 = true;
		try
		{
			if (((FoundationCheckResult)nrv9p2VcAvQ).SubColumns == null || ((FoundationCheckResult)nrv9p2VcAvQ).SubColumns.Count == 0)
			{
				EtabsColumnReaction etabsColumnReaction = EtabsReactions.FirstOrDefault((EtabsColumnReaction etabsColumnReaction_0) => etabsColumnReaction_0.UniqueName == ((FoundationCheckResult)nrv9p2VcAvQ).EtabsUniqueName && etabsColumnReaction_0.Combo == ((FoundationCheckResult)nrv9p2VcAvQ).Combo);
				if (etabsColumnReaction == null)
				{
					return;
				}
				((FoundationCheckResult)nrv9p2VcAvQ).SubColumns = new ObservableCollection<EtabsColumnReaction> { etabsColumnReaction };
				((FoundationCheckResult)nrv9p2VcAvQ).ColGroupWidth = etabsColumnReaction.ColWidth;
				((FoundationCheckResult)nrv9p2VcAvQ).ColGroupHeight = etabsColumnReaction.ColHeight;
			}
			int pileCount = ((FoundationCheckResult)nrv9p2VcAvQ).PileCount;
			int selectedLayoutId = ((FoundationCheckResult)nrv9p2VcAvQ).SelectedLayoutId;
			FoundationCheckResult foundationCheckResult = PileDesignCalculator.xxm9ARA9M9v((FoundationCheckResult)nrv9p2VcAvQ, Pile, BearingCapacity, DesignParams, selectedLayoutId, pileCount, ((FoundationCheckResult)nrv9p2VcAvQ).UserRotation, ((FoundationCheckResult)nrv9p2VcAvQ).IsMirrored, oed9YA2okTb(((FoundationCheckResult)nrv9p2VcAvQ).Combo));
			((FoundationCheckResult)nrv9p2VcAvQ).Ld = foundationCheckResult.Ld;
			((FoundationCheckResult)nrv9p2VcAvQ).Bd = foundationCheckResult.Bd;
			((FoundationCheckResult)nrv9p2VcAvQ).SlabArea = foundationCheckResult.SlabArea;
			((FoundationCheckResult)nrv9p2VcAvQ).FoundationLayout = foundationCheckResult.FoundationLayout;
			((FoundationCheckResult)nrv9p2VcAvQ).NdMax = foundationCheckResult.NdMax;
			((FoundationCheckResult)nrv9p2VcAvQ).NdMin = foundationCheckResult.NdMin;
			((FoundationCheckResult)nrv9p2VcAvQ).Efficiency = foundationCheckResult.Efficiency;
			((FoundationCheckResult)nrv9p2VcAvQ).IsPass = foundationCheckResult.IsPass;
			((FoundationCheckResult)nrv9p2VcAvQ).Details = foundationCheckResult.Details;
			((FoundationCheckResult)nrv9p2VcAvQ).MomentX = foundationCheckResult.MomentX;
			((FoundationCheckResult)nrv9p2VcAvQ).MomentY = foundationCheckResult.MomentY;
			((FoundationCheckResult)nrv9p2VcAvQ).AsX = foundationCheckResult.AsX;
			((FoundationCheckResult)nrv9p2VcAvQ).AsY = foundationCheckResult.AsY;
			((FoundationCheckResult)nrv9p2VcAvQ).RebarX = foundationCheckResult.RebarX;
			((FoundationCheckResult)nrv9p2VcAvQ).RebarY = foundationCheckResult.RebarY;
			((FoundationCheckResult)nrv9p2VcAvQ).PunchingStatus = foundationCheckResult.PunchingStatus;
			((FoundationCheckResult)nrv9p2VcAvQ).Fs = foundationCheckResult.Fs;
			((FoundationCheckResult)nrv9p2VcAvQ).PileCount = ((foundationCheckResult.PileCount <= 0) ? pileCount : foundationCheckResult.PileCount);
			((FoundationCheckResult)nrv9p2VcAvQ).Pux = foundationCheckResult.Pux;
			((FoundationCheckResult)nrv9p2VcAvQ).Qbtx = foundationCheckResult.Qbtx;
			((FoundationCheckResult)nrv9p2VcAvQ).Puy = foundationCheckResult.Puy;
			((FoundationCheckResult)nrv9p2VcAvQ).Qbty = foundationCheckResult.Qbty;
			((FoundationCheckResult)nrv9p2VcAvQ).BeamShearStatus = foundationCheckResult.BeamShearStatus;
			((FoundationCheckResult)nrv9p2VcAvQ).AsTopX = foundationCheckResult.AsTopX;
			((FoundationCheckResult)nrv9p2VcAvQ).AsTopY = foundationCheckResult.AsTopY;
			((FoundationCheckResult)nrv9p2VcAvQ).RebarTopX = foundationCheckResult.RebarTopX;
			((FoundationCheckResult)nrv9p2VcAvQ).RebarTopY = foundationCheckResult.RebarTopY;
			((FoundationCheckResult)nrv9p2VcAvQ).CapVolume = foundationCheckResult.CapVolume;
			((FoundationCheckResult)nrv9p2VcAvQ).TotalSteelWeight = foundationCheckResult.TotalSteelWeight;
			((FoundationCheckResult)nrv9p2VcAvQ).SteelRatioKgM3 = foundationCheckResult.SteelRatioKgM3;
			((FoundationCheckResult)nrv9p2VcAvQ).Hmin = foundationCheckResult.Hmin;
			((FoundationCheckResult)nrv9p2VcAvQ).IsHminPass = foundationCheckResult.IsHminPass;
			if (((FoundationCheckResult)nrv9p2VcAvQ).IsOffsetMode)
			{
				eRP9YGVWt0d();
			}
			EY79YQfFr4o();
			OnPropertyChanged("SelectedCheckResult");
		}
		finally
		{
			a0b9pfpGDR7 = false;
		}
	}

	public void bym9YwG2we7(IEnumerable<FoundationCheckResult> ienumerable_0, double double_11)
	{
		int num = 0;
		foreach (FoundationCheckResult vrbDFf5GpxI in ienumerable_0)
		{
			if (vrbDFf5GpxI == null)
			{
				continue;
			}
			vrbDFf5GpxI.UserRotation = double_11;
			vrbDFf5GpxI.FoundationRotation = double_11 * Math.PI / 180.0;
			if (vrbDFf5GpxI.SubColumns == null || vrbDFf5GpxI.SubColumns.Count == 0)
			{
				EtabsColumnReaction etabsColumnReaction = EtabsReactions.FirstOrDefault((EtabsColumnReaction r) => r.UniqueName == vrbDFf5GpxI.EtabsUniqueName && r.Combo == vrbDFf5GpxI.Combo);
				if (etabsColumnReaction == null)
				{
					continue;
				}
				vrbDFf5GpxI.SubColumns = new ObservableCollection<EtabsColumnReaction> { etabsColumnReaction };
				vrbDFf5GpxI.ColGroupWidth = etabsColumnReaction.ColWidth;
				vrbDFf5GpxI.ColGroupHeight = etabsColumnReaction.ColHeight;
			}
			FoundationCheckResult foundationCheckResult = PileDesignCalculator.xxm9ARA9M9v(vrbDFf5GpxI, Pile, BearingCapacity, DesignParams, vrbDFf5GpxI.SelectedLayoutId, vrbDFf5GpxI.PileCount, double_11, vrbDFf5GpxI.IsMirrored, oed9YA2okTb(vrbDFf5GpxI.Combo));
			vrbDFf5GpxI.FoundationLayout = foundationCheckResult.FoundationLayout;
			vrbDFf5GpxI.Ld = foundationCheckResult.Ld;
			vrbDFf5GpxI.Bd = foundationCheckResult.Bd;
			vrbDFf5GpxI.SlabArea = foundationCheckResult.SlabArea;
			vrbDFf5GpxI.NdMax = foundationCheckResult.NdMax;
			vrbDFf5GpxI.NdMin = foundationCheckResult.NdMin;
			vrbDFf5GpxI.Efficiency = foundationCheckResult.Efficiency;
			vrbDFf5GpxI.IsPass = foundationCheckResult.IsPass;
			vrbDFf5GpxI.Details = foundationCheckResult.Details;
			if (vrbDFf5GpxI.IsOffsetMode && vrbDFf5GpxI.FoundationLayout?.SlabProfile != null)
			{
				string[] array = new string[4] { "Bottom", "Top", "Left", "Right" };
				string[] array2 = new string[3] { "Left", "Middle", "Right" };
				string string_ = ((vrbDFf5GpxI.SelectedEdgeIndex >= 0 && vrbDFf5GpxI.SelectedEdgeIndex < array.Length) ? array[vrbDFf5GpxI.SelectedEdgeIndex] : "Bottom");
				string string_2 = ((vrbDFf5GpxI.SelectedPositionIndex >= 0 && vrbDFf5GpxI.SelectedPositionIndex < array2.Length) ? array2[vrbDFf5GpxI.SelectedPositionIndex] : "Middle");
				(double, double) tuple = PileGroupGeometryHelper.pJMmoosj4AV(string_, string_2, vrbDFf5GpxI.FoundationLayout.SlabProfile);
				vrbDFf5GpxI.UserOffsetX = tuple.Item1;
				vrbDFf5GpxI.UserOffsetY = tuple.Item2;
			}
			num++;
		}
		if (num > 0)
		{
			OnPropertyChanged("SelectedCheckResult");
			StatusMessage = $"Da ap dung goc xoay {double_11:F0} cho {num} mong.";
		}
	}

	private void EY79YQfFr4o()
	{
		SelectedPileHeadForces.Clear();
		if (((FoundationCheckResult)nrv9p2VcAvQ)?.FoundationLayout?.PileCoordinates == null)
		{
			return;
		}
		List<(double, double)> pileCoordinates = ((FoundationCheckResult)nrv9p2VcAvQ).FoundationLayout.PileCoordinates;
		int count = pileCoordinates.Count;
		if (count == 0)
		{
			return;
		}
		double num = ((!(BearingCapacity.Rd <= 0.0)) ? BearingCapacity.Rd : 1.0);
		EtabsColumnReaction etabsColumnReaction = EtabsReactions.FirstOrDefault((EtabsColumnReaction etabsColumnReaction_0) => etabsColumnReaction_0.UniqueName == ((FoundationCheckResult)nrv9p2VcAvQ).EtabsUniqueName && etabsColumnReaction_0.Combo == ((FoundationCheckResult)nrv9p2VcAvQ).Combo);
		if (etabsColumnReaction == null)
		{
			int num2 = 1;
			{
				foreach (var item in pileCoordinates)
				{
					SelectedPileHeadForces.Add(new PileReactionResult
					{
						PileName = $"C{num2}",
						Xi = item.Item1,
						Yi = item.Item2,
						Nd = ((FoundationCheckResult)nrv9p2VcAvQ).NdMax,
						PercentRd = ((FoundationCheckResult)nrv9p2VcAvQ).NdMax / num * 100.0
					});
					num2++;
				}
				return;
			}
		}
		double num3 = Math.Abs(etabsColumnReaction.P);
		double num4 = ((((FoundationCheckResult)nrv9p2VcAvQ).SlabArea <= 0.0) ? 1.0 : ((FoundationCheckResult)nrv9p2VcAvQ).SlabArea);
		double num5 = DesignParams.GammaConcrete * num4 * DesignParams.PileCapHeight;
		double num6 = DesignParams.GammaSoil * num4 * (DesignParams.DepthFoundation - DesignParams.PileCapHeight);
		double num7 = num3 + num5 + num6;
		double num8 = Math.Abs(etabsColumnReaction.M2) + Math.Abs(etabsColumnReaction.V3) * DesignParams.PileCapHeight;
		double num9 = Math.Abs(etabsColumnReaction.M3) + Math.Abs(etabsColumnReaction.V2) * DesignParams.PileCapHeight;
		double num10 = 0.0;
		double num11 = 0.0;
		foreach (var item2 in pileCoordinates)
		{
			num10 += item2.Item1 * item2.Item1;
			num11 += item2.Item2 * item2.Item2;
		}
		int num12 = 1;
		foreach (var item3 in pileCoordinates)
		{
			double num13 = num7 / (double)count + ((num11 <= 0.0) ? 0.0 : (num8 * item3.Item2 / num11)) + ((num10 <= 0.0) ? 0.0 : (num9 * item3.Item1 / num10));
			SelectedPileHeadForces.Add(new PileReactionResult
			{
				PileName = $"C{num12}",
				Xi = Math.Round(item3.Item1, 2),
				Yi = Math.Round(item3.Item2, 2),
				Nd = Math.Round(num13, 1),
				PercentRd = Math.Round(num13 / num * 100.0, 1)
			});
			num12++;
		}
	}

	private void iYW9Y63pBfr(IEnumerable<FilterItem> ienumerable_0, bool bool_22)
	{
		foreach (FilterItem item in ienumerable_0)
		{
			item.IsChecked = bool_22;
		}
		llB9YryZ5gy();
	}

	private void llB9YryZ5gy()
	{
		HashSet<string> hashSet = new HashSet<string>(from f in ComboFilters
			where f.IsChecked
			select f.Name);
		HashSet<string> hashSet2 = new HashSet<string>(from f in StoryFilters
			where f.IsChecked
			select f.Name);
		FilteredReactions.Clear();
		foreach (EtabsColumnReaction etabsReaction in EtabsReactions)
		{
			if (hashSet.Contains(etabsReaction.Combo) && hashSet2.Contains(etabsReaction.Story))
			{
				FilteredReactions.Add(etabsReaction);
			}
		}
	}

	private void Kgn9YXs2ByD()
	{
		int value = SoilLayers.Count + 1;
		SoilLayers.Add(new SoilLayer
		{
			Name = $"Lớp {value}",
			Type = "Sét pha",
			Thickness = 3.0,
			SPT = 10.0,
			IL = 0.5,
			Cu = 20.0,
			IsCohesive = true
		});
	}

	private void L949Y0ygEm8()
	{
		if (SoilLayers.Count > 0)
		{
			SoilLayers.RemoveAt(SoilLayers.Count - 1);
		}
	}

	private void yU69Y2kuq21()
	{
		double depth = ((SptDataPoints.Count <= 0) ? 0.0 : (SptDataPoints.Last().Depth + 1.0));
		SptDataPoints.Add(new SptDataPoint
		{
			Depth = depth,
			SptValue = 0.0
		});
	}

	private void kyi9Yf5tpPo()
	{
		if (SptDataPoints.Count > 0)
		{
			SptDataPoints.RemoveAt(SptDataPoints.Count - 1);
		}
	}

	private void PVR9YIJyPvG()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = "Import dữ liệu SPT",
			Filter = "Excel Files (*.xlsx;*.xls)|*.xlsx;*.xls|CSV Files (*.csv;*.txt)|*.csv;*.txt|All Files (*.*)|*.*",
			DefaultExt = ".xlsx"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		string fileName = openFileDialog.FileName;
		List<SptDataPoint> list = new List<SptDataPoint>();
		try
		{
			string text = Path.GetExtension(fileName).ToLower();
			list = ((!(text == ".csv") && !(text == ".txt")) ? HB49YSiBbW5(fileName) : EAP9YyZJ474(fileName));
			if (list.Count == 0)
			{
				MessageBox.Show("Không tìm thấy dữ liệu SPT hợp lệ.\nFile cần có 2 cột: Cao độ (m) và N-SPT.", "Import SPT", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			SptDataPoints.Clear();
			foreach (SptDataPoint item in list.OrderBy((SptDataPoint p) => p.Depth))
			{
				SptDataPoints.Add(item);
			}
			StatusMessage = $"Đã import {list.Count} điểm SPT từ {Path.GetFileName(fileName)}";
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi đọc file: " + ex.Message, "Import SPT", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private List<SptDataPoint> EAP9YyZJ474(string string_5)
	{
		List<SptDataPoint> list = new List<SptDataPoint>();
		string[] array = File.ReadAllLines(string_5, Encoding.UTF8);
		foreach (string text in array)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				string[] array2 = text.Split(new char[3] { '\t', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length >= 2 && double.TryParse(array2[0].Trim(), out var result) && double.TryParse(array2[1].Trim(), out var result2))
				{
					list.Add(new SptDataPoint
					{
						Depth = result,
						SptValue = result2
					});
				}
			}
		}
		return list;
	}

	private List<SptDataPoint> HB49YSiBbW5(string string_5)
	{
		List<SptDataPoint> list = new List<SptDataPoint>();
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val.DisplayAlerts = false;
				val2 = val.Workbooks.Open(string_5, ReadOnly: true);
				dynamic val3 = val2.Sheets[1];
				dynamic val4 = val3.UsedRange;
				int num = val4.Rows.Count;
				_ = (int)val4.Columns.Count;
				int num2 = 1;
				try
				{
					if (val4.Cells[1, 1].Value2 is string)
					{
						num2 = 2;
					}
				}
				catch
				{
					num2 = 2;
				}
				for (int i = num2; i <= num; i++)
				{
					try
					{
						dynamic val5 = val4.Cells[i, 1].Value2;
						dynamic val6 = val4.Cells[i, 2].Value2;
						dynamic val7 = val5 == null;
						if (!(val7 ? true : false) && !((val7 | (val6 == null)) ? true : false))
						{
							double depth = Convert.ToDouble(val5);
							double sptValue = Convert.ToDouble(val6);
							list.Add(new SptDataPoint
							{
								Depth = depth,
								SptValue = sptValue
							});
						}
					}
					catch
					{
					}
				}
				return list;
			}
			return EAP9YyZJ474(string_5);
		}
		finally
		{
			try
			{
				if (val2 != null)
				{
					val2.Close(false);
					Marshal.ReleaseComObject(val2);
				}
				if (val != null)
				{
					val.Quit();
					Marshal.ReleaseComObject(val);
				}
			}
			catch
			{
			}
		}
	}

	private void BUb9YW5vRjL()
	{
		PileBearingCapacity pileBearingCapacity = null;
		SegmentResults.Clear();
		if (DesignParams.CalcMethod != CapacityCalculationMethod.SPT)
		{
			pileBearingCapacity = ((DesignParams.CalcMethod == CapacityCalculationMethod.CoLyDat) ? PileDesignCalculator.UVl9Aj77tEq(Pile, SoilLayers.ToList()) : new PileBearingCapacity
			{
				Rk = CustomRk,
				Qb = 0.0,
				QbForce = 0.0,
				QfForce = 0.0
			});
		}
		else
		{
			List<PileSegmentResult> list = PileDesignCalculator.HBb9ADcF1Gu(Pile, SoilLayers.ToList(), SptDataPoints.ToList(), out var pileBearingCapacity_);
			pileBearingCapacity = pileBearingCapacity_;
			foreach (PileSegmentResult item in list)
			{
				SegmentResults.Add(item);
			}
		}
		BearingCapacity.Rk = pileBearingCapacity.Rk;
		BearingCapacity.Rd = pileBearingCapacity.Rk / DesignParams.GammaK;
		BearingCapacity.Pvl = PileDesignCalculator.DZj9AP4pmOa(Pile);
		BearingCapacity.QbForce = pileBearingCapacity.QbForce;
		BearingCapacity.QfForce = pileBearingCapacity.QfForce;
	}

	private void YWZ9Y88xKn7()
	{
		StatusMessage = "Đang kết nối đến ETABS...";
		try
		{
			if (V0v9pHFw5Fd == null)
			{
				try
				{
					FWg9YJyMsMp();
				}
				catch (Exception ex)
				{
					StatusMessage = "Không thể khởi tạo API kết nối ETABS: " + ex.Message;
					IsEtabsConnected = false;
					return;
				}
			}
			if (V0v9pHFw5Fd != null)
			{
				V0v9pHFw5Fd.CC59k9UPXrB();
				IsEtabsConnected = V0v9pHFw5Fd.IsConnected;
			}
			else
			{
				IsEtabsConnected = false;
			}
			if (IsEtabsConnected)
			{
				List<string> list = V0v9pHFw5Fd.GLd9kmgjNyi();
				ComboFilters.Clear();
				AllComboNames.Clear();
				BeamUlsComboFilters.Clear();
				BeamSlsComboFilters.Clear();
				BeamSlsLongComboFilters.Clear();
				foreach (string item3 in list)
				{
					AllComboNames.Add(item3);
					double windMultiplier = ((item3.IndexOf("GIO", StringComparison.OrdinalIgnoreCase) < 0 && item3.IndexOf("WIND", StringComparison.OrdinalIgnoreCase) < 0) ? 1.0 : 1.2);
					ComboFilters.Add(new WindComboFilterItem
					{
						Name = item3,
						IsChecked = false,
						WindMultiplier = windMultiplier
					});
					bool isChecked = (item3.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0 || item3.IndexOf("COMBO", StringComparison.OrdinalIgnoreCase) >= 0 || item3.IndexOf("TH", StringComparison.OrdinalIgnoreCase) >= 0 || item3.IndexOf("U", StringComparison.OrdinalIgnoreCase) >= 0) && item3.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) < 0 && item3.IndexOf("TC", StringComparison.OrdinalIgnoreCase) < 0 && item3.IndexOf("TT", StringComparison.OrdinalIgnoreCase) < 0;
					bool isChecked2 = (item3.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) >= 0 || item3.IndexOf("TC", StringComparison.OrdinalIgnoreCase) >= 0 || item3.IndexOf("TT", StringComparison.OrdinalIgnoreCase) >= 0) && item3.IndexOf("TTDH", StringComparison.OrdinalIgnoreCase) < 0 && item3.IndexOf("LONG", StringComparison.OrdinalIgnoreCase) < 0 && item3.IndexOf("DAI", StringComparison.OrdinalIgnoreCase) < 0 && item3.IndexOf("DH", StringComparison.OrdinalIgnoreCase) < 0;
					bool isChecked3 = item3.IndexOf("TTDH", StringComparison.OrdinalIgnoreCase) >= 0 || item3.IndexOf("LONG", StringComparison.OrdinalIgnoreCase) >= 0 || item3.IndexOf("DAI", StringComparison.OrdinalIgnoreCase) >= 0 || item3.IndexOf("DH", StringComparison.OrdinalIgnoreCase) >= 0;
					BeamUlsComboFilters.Add(new WindComboFilterItem
					{
						Name = item3,
						IsChecked = isChecked
					});
					BeamSlsComboFilters.Add(new WindComboFilterItem
					{
						Name = item3,
						IsChecked = isChecked2
					});
					BeamSlsLongComboFilters.Add(new WindComboFilterItem
					{
						Name = item3,
						IsChecked = isChecked3
					});
				}
				List<string> list2 = V0v9pHFw5Fd.mGg9kj7P9OA();
				StoryFilters.Clear();
				if (list2 != null && list2.Count > 0)
				{
					foreach (string item4 in list2)
					{
						StoryFilters.Add(new FilterItem
						{
							Name = item4,
							IsChecked = true
						});
					}
				}
				EtabsSpringProperties.Clear();
				foreach (string item5 in V0v9pHFw5Fd.D7W9kQIAM2n())
				{
					EtabsSpringProperties.Add(item5);
				}
				if (EtabsSpringProperties.Count > 0)
				{
					SelectedSpringProperty = EtabsSpringProperties[0];
				}
				EtabsSlabSections.Clear();
				foreach (string item6 in V0v9pHFw5Fd.joS9kbcLbd8())
				{
					EtabsSlabSections.Add(item6);
				}
				if (EtabsSlabSections.Count > 0)
				{
					SelectedSlabSection = EtabsSlabSections[0];
				}
				EtabsConcreteMatNames.Clear();
				foreach (string item7 in V0v9pHFw5Fd.IJP9kvWhhIu())
				{
					EtabsConcreteMatNames.Add(item7);
				}
				if (string.IsNullOrEmpty(SelectedConcreteMat))
				{
					SelectedConcreteMat = "B25";
				}
				if (string.IsNullOrEmpty(SelectedBeamMat))
				{
					SelectedBeamMat = "B25";
				}
				EtabsFrameSections.Clear();
				foreach (string item8 in V0v9pHFw5Fd.S459k01Mu2e())
				{
					EtabsFrameSections.Add(item8);
				}
				if (EtabsFrameSections.Count > 0)
				{
					SelectedFrameSection = EtabsFrameSections[0];
				}
				EtabsStoryItems.Clear();
				d7h9p610Zam.Clear();
				foreach (var item9 in V0v9pHFw5Fd.Vie9kNfjqEa())
				{
					string item = item9.Item1;
					double item2 = item9.Item2;
					string text = $"{item} (Z={item2:F1}m)";
					EtabsStoryItems.Add(text);
					d7h9p610Zam[text] = item2;
				}
				if (EtabsStoryItems.Count > 0)
				{
					SelectedModelStory = EtabsStoryItems[0];
				}
				if (list.Count > 0)
				{
					SelectedBeamUlsCombo = list.FirstOrDefault((string c) => c.ToUpper().Contains("ULS") || c.ToUpper().Contains("BAO") || c.ToUpper().Contains("COMB")) ?? list[0];
					SelectedBeamSlsCombo = list.FirstOrDefault((string c) => c.ToUpper().Contains("SLS") && !c.ToUpper().Contains("LONG") && !c.ToUpper().Contains("DH"));
					SelectedBeamSlsLongCombo = list.FirstOrDefault((string c) => c.ToUpper().Contains("LONG") || c.ToUpper().Contains("SLS2") || c.ToUpper().Contains("DH"));
				}
				StatusMessage = $"Đã kết nối. {list.Count} tổ hợp, {StoryFilters.Count} tầng, {EtabsSpringProperties.Count} spring, {EtabsSlabSections.Count} tiết diện đài. Hãy tick chọn combo rồi bấm Đọc Nội Lực.";
			}
			else
			{
				StatusMessage = "ETABS không chạy hoặc không truy cập được COM API.";
			}
		}
		catch (Exception ex2)
		{
			IsEtabsConnected = false;
			StatusMessage = "Lỗi kết nối ETABS: " + ex2.Message;
		}
	}

	private void a0v9Y5v7php()
	{
		ExportInstances.Clear();
		List<CsiProcessInfo> list = CsiApiConnector.E3s9ogCjemj();
		foreach (CsiProcessInfo item in list)
		{
			ExportInstances.Add(item);
		}
		if (ExportInstances.Count > 0)
		{
			SelectedExportInstance = ExportInstances[0];
		}
		StatusMessage = $"Tìm thấy {list.Count} tiến trình đích (SAFE/ETABS) đang chạy.";
	}

	private void WtJ9YuUwEL8()
	{
		if (SelectedExportInstance == null)
		{
			StatusMessage = "Vui lòng Scan và chọn một tiến trình (ETABS hoặc SAFE) đích để xuất.";
			return;
		}
		StatusMessage = $"Đang kết nối đến {SelectedExportInstance.TargetType}...";
		if (dew9pdSwlge.i1s9oaihkBY(SelectedExportInstance.TargetType, SelectedExportInstance.Pid, out var string_))
		{
			IsExportConnected = true;
			ExportStoryItems.Clear();
			KLc9tVLNMrJ.Clear();
			foreach (var (text, value) in dew9pdSwlge.B6g9oYVxvsj())
			{
				ExportStoryItems.Add(text);
				KLc9tVLNMrJ[text] = value;
			}
			if (ExportStoryItems.Count > 0)
			{
				SelectedExportStory = ExportStoryItems[0];
			}
			EtabsConcreteMatNames.Clear();
			foreach (string item in dew9pdSwlge.Vd29kHbda1L())
			{
				EtabsConcreteMatNames.Add(item);
			}
			if (string.IsNullOrEmpty(SelectedConcreteMat))
			{
				SelectedConcreteMat = "B25";
			}
			if (string.IsNullOrEmpty(SelectedBeamMat))
			{
				SelectedBeamMat = "B25";
			}
			SafeComboFilters.Clear();
			BeamUlsComboFilters.Clear();
			BeamSlsComboFilters.Clear();
			BeamSlsLongComboFilters.Clear();
			foreach (string item2 in dew9pdSwlge.y5H9kUlnFWg())
			{
				SafeComboFilters.Add(new WindComboFilterItem
				{
					Name = item2,
					IsChecked = false
				});
				if (!AllComboNames.Contains(item2))
				{
					AllComboNames.Add(item2);
				}
				bool isChecked = (item2.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0 || item2.IndexOf("COMBO", StringComparison.OrdinalIgnoreCase) >= 0 || item2.IndexOf("TH", StringComparison.OrdinalIgnoreCase) >= 0 || item2.IndexOf("U", StringComparison.OrdinalIgnoreCase) >= 0) && item2.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) < 0 && item2.IndexOf("TC", StringComparison.OrdinalIgnoreCase) < 0 && item2.IndexOf("TT", StringComparison.OrdinalIgnoreCase) < 0;
				bool isChecked2 = (item2.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) >= 0 || item2.IndexOf("TC", StringComparison.OrdinalIgnoreCase) >= 0 || item2.IndexOf("TT", StringComparison.OrdinalIgnoreCase) >= 0) && item2.IndexOf("TTDH", StringComparison.OrdinalIgnoreCase) < 0 && item2.IndexOf("LONG", StringComparison.OrdinalIgnoreCase) < 0 && item2.IndexOf("DAI", StringComparison.OrdinalIgnoreCase) < 0 && item2.IndexOf("DH", StringComparison.OrdinalIgnoreCase) < 0;
				bool isChecked3 = item2.IndexOf("TTDH", StringComparison.OrdinalIgnoreCase) >= 0 || item2.IndexOf("LONG", StringComparison.OrdinalIgnoreCase) >= 0 || item2.IndexOf("DAI", StringComparison.OrdinalIgnoreCase) >= 0 || item2.IndexOf("DH", StringComparison.OrdinalIgnoreCase) >= 0;
				BeamUlsComboFilters.Add(new WindComboFilterItem
				{
					Name = item2,
					IsChecked = isChecked
				});
				BeamSlsComboFilters.Add(new WindComboFilterItem
				{
					Name = item2,
					IsChecked = isChecked2
				});
				BeamSlsLongComboFilters.Add(new WindComboFilterItem
				{
					Name = item2,
					IsChecked = isChecked3
				});
			}
			if (AllComboNames.Count > 0)
			{
				if (string.IsNullOrEmpty(SelectedBeamUlsCombo))
				{
					SelectedBeamUlsCombo = AllComboNames[0];
				}
				if (string.IsNullOrEmpty(SelectedBeamSlsCombo))
				{
					SelectedBeamSlsCombo = AllComboNames[0];
				}
				if (string.IsNullOrEmpty(SelectedBeamSlsLongCombo))
				{
					SelectedBeamSlsLongCombo = AllComboNames[0];
				}
			}
			StatusMessage = $"Đã kết nối {SelectedExportInstance.TargetType} ({SelectedExportInstance.Pid}) — {ExportStoryItems.Count} tầng, {SafeComboFilters.Count} combo.";
		}
		else
		{
			IsExportConnected = false;
			StatusMessage = $"Lỗi kết nối {SelectedExportInstance.TargetType}: " + string_;
		}
	}

	private void gW79Y1huYCN()
	{
		dew9pdSwlge?.Dispose();
		dew9pdSwlge = new CsiApiConnector();
		IsExportConnected = false;
		StatusMessage = "Đã ngắt kết nối Export Target.";
	}

	private void LXo9Y7U1Eve()
	{
		if (!IsEtabsConnected)
		{
			return;
		}
		List<string> list = (from f in ComboFilters
			where f.IsChecked
			select f.Name).ToList();
		if (list.Count != 0)
		{
			StatusMessage = "Đang đọc nội lực từ ETABS...";
			List<string> list2 = V0v9pHFw5Fd.UMb9kcLlbKE();
			List<string> list3 = V0v9pHFw5Fd.dr79kT1nmkC();
			List<string> list4 = V0v9pHFw5Fd.nPC9k11ycYQ();
			bool bool_;
			if (bool_ = list2.Count > 0 || list3.Count > 0 || list4.Count > 0)
			{
				if (list4.Count > 0)
				{
					List<string> collection = V0v9pHFw5Fd.zZC9k7BMYCs(list4);
					list3.AddRange(collection);
					list3 = list3.Distinct().ToList();
				}
				StatusMessage = $"Doc noi luc tu ETABS cho cac doi tuong duoc chon: {list2.Count} cot, {list4.Count} vach ({list3.Count} nut phan luc)...";
			}
			else
			{
				list2 = V0v9pHFw5Fd.zBe9kIXKPJa();
				list3 = V0v9pHFw5Fd.zIi9kylrKjk();
				if (list2.Count == 0 && list3.Count == 0)
				{
					StatusMessage = "Hãy chọn các cột hoặc vách trong ETABS trước khi bấm đọc nội lực.";
					return;
				}
				StatusMessage = $"Tự động lấy {list2.Count} cột chân đế và {list3.Count} điểm chân vách từ ETABS...";
			}
			V0v9pHFw5Fd.yM89k51EYg2(out List<object> gridX, out List<object> gridY);
			GridLinesX = gridX;
			GridLinesY = gridY;
			List<EtabsColumnReaction> list5 = V0v9pHFw5Fd.x6j9kPBwWiL(list2, list);
			List<EtabsColumnReaction> list6 = V0v9pHFw5Fd.yCv9kJgMPJ7(list3, list);
			List<EtabsColumnReaction> collection2 = kcN9YODLNEx(list6, list5, bool_, list4);
			list5.AddRange(list6);
			list5.AddRange(collection2);
			EtabsReactions.Clear();
			FilteredReactions.Clear();
			foreach (EtabsColumnReaction item in list5)
			{
				EtabsReactions.Add(item);
				FilteredReactions.Add(item);
			}
			List<string> list7 = list5.Select((EtabsColumnReaction r) => r.Story).Distinct().ToList();
			StoryFilters.Clear();
			foreach (string item2 in list7)
			{
				StoryFilters.Add(new FilterItem
				{
					Name = item2,
					IsChecked = true
				});
			}
			StatusMessage = $"Đã tải {list5.Count} bản ghi cho {list2.Count} cột, {list3.Count} điểm × {list.Count} tổ hợp.";
		}
		else
		{
			StatusMessage = "Hãy tick chọn ít nhất 1 tổ hợp trước khi đọc nội lực.";
		}
	}

	private List<EtabsColumnReaction> kcN9YODLNEx(List<EtabsColumnReaction> list_9, List<EtabsColumnReaction> list_10, bool bool_22, List<string> list_11)
	{
		List<EtabsColumnReaction> list = new List<EtabsColumnReaction>();
		if (list_9 == null || list_9.Count == 0)
		{
			return list;
		}
		CPw9pUKmLa3.Clear();
		List<(double, double)> list2 = new List<(double, double)>();
		if (list_10 != null && list_10.Count > 0)
		{
			list2 = (from c in list_10
				group c by c.UniqueName into g
				select g.First() into c
				select (X: c.X, Y: c.Y)).ToList();
		}
		List<PileFoundationEtabsReader.dJ9hoeDFNRnbFPPutFTu> list3 = V0v9pHFw5Fd.mnN9kRhEHqB();
		if (bool_22)
		{
			list3 = list3.Where((PileFoundationEtabsReader.dJ9hoeDFNRnbFPPutFTu w) =>
			{
				if (list_11.Contains(w.AreaName, StringComparer.OrdinalIgnoreCase) || list_11.Contains("W_" + w.AreaName, StringComparer.OrdinalIgnoreCase))
				{
					return true;
				}
				return w.AreaName.StartsWith("W_") && list_11.Contains(w.AreaName.Substring(2), StringComparer.OrdinalIgnoreCase);
			}).ToList();
		}
		List<EtabsColumnReaction> list4 = new List<EtabsColumnReaction>(list_9);
		foreach (PileFoundationEtabsReader.dJ9hoeDFNRnbFPPutFTu item2 in list3)
		{
			double num = item2.X2 - item2.X1;
			double num2 = item2.Y2 - item2.Y1;
			double num3 = num * num + num2 * num2;
			double num4 = Math.Sqrt(num3);
			bool flag = false;
			if (num4 <= 10.0)
			{
				foreach (var item3 in list2)
				{
					if (num3 >= 0.0001)
					{
						double val = ((item3.Item1 - item2.X1) * num + (item3.Item2 - item2.Y1) * num2) / num3;
						double num5 = Math.Max(0.0, Math.Min(1.0, val));
						double num6 = item2.X1 + num5 * num;
						double num7 = item2.Y1 + num5 * num2;
						if (!(Math.Pow(item3.Item1 - num6, 2.0) + Math.Pow(item3.Item2 - num7, 2.0) >= 0.09))
						{
							flag = true;
							break;
						}
					}
					else if (Math.Pow(item3.Item1 - item2.X1, 2.0) + Math.Pow(item3.Item2 - item2.Y1, 2.0) < 0.09)
					{
						flag = true;
						break;
					}
				}
			}
			else
			{
				flag = true;
			}
			List<EtabsColumnReaction> list5 = new List<EtabsColumnReaction>();
			for (int num8 = list4.Count - 1; num8 >= 0; num8--)
			{
				EtabsColumnReaction etabsColumnReaction = list4[num8];
				bool flag2 = false;
				if (num3 >= 0.0001)
				{
					double num9 = ((etabsColumnReaction.X - item2.X1) * num + (etabsColumnReaction.Y - item2.Y1) * num2) / num3;
					if (num9 >= -0.05 && num9 <= 1.05)
					{
						double num10 = item2.X1 + num9 * num;
						double num11 = item2.Y1 + num9 * num2;
						if (Math.Pow(etabsColumnReaction.X - num10, 2.0) + Math.Pow(etabsColumnReaction.Y - num11, 2.0) < 0.010000000000000002)
						{
							flag2 = true;
						}
					}
				}
				else if (Math.Pow(etabsColumnReaction.X - item2.X1, 2.0) + Math.Pow(etabsColumnReaction.Y - item2.Y1, 2.0) < 0.0025000000000000005)
				{
					flag2 = true;
				}
				if (flag2)
				{
					list5.Add(etabsColumnReaction);
					list4.RemoveAt(num8);
				}
			}
			if (flag || list5.Count <= 0)
			{
				continue;
			}
			string text = item2.AreaName;
			if (!text.StartsWith("W"))
			{
				text = "W_" + text;
			}
			CPw9pUKmLa3[text] = list5;
			IEnumerable<IGrouping<string, EtabsColumnReaction>> enumerable = from p in list5
				group p by p.Combo;
			double colWidth = Math.Max(300.0, Math.Sqrt(num3) * 1000.0);
			double colHeight = ((item2.Thickness <= 0.0) ? 300.0 : item2.Thickness);
			double num12 = (item2.X1 + item2.X2) / 2.0;
			double num13 = (item2.Y1 + item2.Y2) / 2.0;
			double angle = Math.Atan2(num2, num) * 180.0 / Math.PI;
			foreach (IGrouping<string, EtabsColumnReaction> item4 in enumerable)
			{
				string key = item4.Key;
				List<EtabsColumnReaction> list6 = item4.ToList();
				double num14 = 0.0;
				double num15 = 0.0;
				double num16 = 0.0;
				double num17 = 0.0;
				double num18 = 0.0;
				foreach (EtabsColumnReaction item5 in list6)
				{
					num14 += item5.P;
					num15 += item5.V2;
					num16 += item5.V3;
					num17 += item5.M2 - item5.P * (item5.Y - num13);
					num18 += item5.M3 + item5.P * (item5.X - num12);
				}
				EtabsColumnReaction item = new EtabsColumnReaction
				{
					Story = list6[0].Story,
					Label = text,
					UniqueName = text,
					Combo = key,
					P = Math.Round(num14, 2),
					V2 = Math.Round(num15, 2),
					V3 = Math.Round(num16, 2),
					M2 = Math.Round(num17, 3),
					M3 = Math.Round(num18, 3),
					X = num12,
					Y = num13,
					Z = list6[0].Z,
					ColWidth = colWidth,
					ColHeight = colHeight,
					Angle = angle,
					IsSelected = true
				};
				list.Add(item);
			}
		}
		list_9.Clear();
		list_9.AddRange(list4);
		return list;
	}

	private void HTj9YqHLwsq(string string_5)
	{
		if (!string.IsNullOrEmpty(string_5))
		{
			Match match = Regex.Match(string_5, "(\\d{3,4})[xX*](\\d{3,4})");
			if (match.Success && double.TryParse(match.Groups[1].Value, out var result) && double.TryParse(match.Groups[2].Value, out var result2))
			{
				BeamWidth = result;
				BeamHeight = result2;
			}
		}
	}

	private void GKu9YgybM4K()
	{
		BeamSectionDisplay = $"{BeamWidth:F0}x{BeamHeight:F0}";
	}

	private void jgP9Ya3hnMk()
	{
		if (V0v9pHFw5Fd != null && V0v9pHFw5Fd.IsConnected)
		{
			List<string> list = V0v9pHFw5Fd.dr79kT1nmkC();
			if (list.Count != 0)
			{
				List<string> list2 = (from c in ComboFilters
					where c.IsChecked
					select c.Name).ToList();
				if (list2.Count != 0)
				{
					List<PileFootingPointResult> list3 = V0v9pHFw5Fd.zBW9k8ZJl7e(list, list2);
					PileCheckResults.Clear();
					double rd = BearingCapacity.Rd;
					foreach (PileFootingPointResult item in list3)
					{
						double num = item.NdMax + CheckWPile;
						double num2 = item.NdMin + CheckWPile;
						double num3 = oed9YA2okTb(item.NdMaxCombo);
						double num4 = rd * num3;
						item.RatioNen = ((!(num4 <= 0.0) && !(CheckGammaN <= 0.0)) ? (num / (num4 / CheckGammaN)) : 0.0);
						item.StatusNen = ((item.RatioNen > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
						item.StatusNho = ((num2 < 0.0) ? "BỊ NHỔ" : "KHÔNG BỊ NHỔ");
						item.StatusHieuSuat = ((!(rd <= 0.0) && !(item.RatioNen < 0.7)) ? $"TỐT ({item.RatioNen * 100.0:F0}%)" : $"LÃNG PHÍ ({item.RatioNen * 100.0:F0}%)");
						item.RatioCat = ((CheckQr <= 0.0) ? 0.0 : (item.QMax / CheckQr));
						item.StatusCat = ((item.RatioCat > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
						item.DrawingText = $"{item.PointName}\n{num:F1} kN\n{item.StatusNen}";
						StringBuilder stringBuilder = new StringBuilder();
						StringBuilder stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder3 = stringBuilder2;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
						handler.AppendLiteral("--- KIỂM TRA PHẢN LỰC CỌC TẠI ");
						handler.AppendFormatted(item.PointName);
						handler.AppendLiteral(" ---");
						stringBuilder3.AppendLine(ref handler);
						stringBuilder.AppendLine("1. THÔNG SỐ CỌC & DATA NỘI LỰC:");
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder4 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
						handler.AppendLiteral("   + Lực ngang giới hạn: Qr = ");
						handler.AppendFormatted(CheckQr, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder4.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder5 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(44, 1, stringBuilder2);
						handler.AppendLiteral("   + Trọng lượng cọc cộng thêm: W_pile = ");
						handler.AppendFormatted(CheckWPile, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder5.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder6 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
						handler.AppendLiteral("   + Sức chịu tải thiết kế: Rd = ");
						handler.AppendFormatted(BearingCapacity.Rd, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder6.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder7 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder2);
						handler.AppendLiteral("   + Hệ số tầm quan trọng: γn = ");
						handler.AppendFormatted(CheckGammaN, "F2");
						stringBuilder7.AppendLine(ref handler);
						stringBuilder.AppendLine();
						stringBuilder.AppendLine("2. NÉN (TẢI MAX):");
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder8 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
						handler.AppendLiteral("   + Lực nén lớn nhất từ ETABS (Combo ");
						handler.AppendFormatted(item.NdMaxCombo);
						handler.AppendLiteral("): P_max = ");
						handler.AppendFormatted(item.NdMax, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder8.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder9 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(53, 3, stringBuilder2);
						handler.AppendLiteral("   + Tổng lực nén: N_max = P_max + W_pile = ");
						handler.AppendFormatted(item.NdMax, "F1");
						handler.AppendLiteral(" + ");
						handler.AppendFormatted(CheckWPile, "F1");
						handler.AppendLiteral(" = ");
						handler.AppendFormatted(num, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder9.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder10 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(55, 2, stringBuilder2);
						handler.AppendLiteral("   + Khả năng chịu tải có xét gió: R_wind = Rd * ");
						handler.AppendFormatted(oed9YA2okTb(item.NdMaxCombo), "F1");
						handler.AppendLiteral(" = ");
						handler.AppendFormatted(rd * oed9YA2okTb(item.NdMaxCombo), "F1");
						handler.AppendLiteral(" kN");
						stringBuilder10.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder11 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
						handler.AppendLiteral("   + Sức khang nén cho phép: [R] = R_wind / γn = ");
						handler.AppendFormatted(rd * oed9YA2okTb(item.NdMaxCombo) / CheckGammaN, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder11.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder12 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(31, 3, stringBuilder2);
						handler.AppendLiteral("   + Tỷ số N_max / [R] = ");
						handler.AppendFormatted(num, "F1");
						handler.AppendLiteral(" / ");
						handler.AppendFormatted((!(rd * oed9YA2okTb(item.NdMaxCombo) <= 0.0) && !(CheckGammaN <= 0.0)) ? (rd * oed9YA2okTb(item.NdMaxCombo) / CheckGammaN) : 1.0, "F1");
						handler.AppendLiteral(" = ");
						handler.AppendFormatted(item.RatioNen, "F2");
						stringBuilder12.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder13 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(30, 2, stringBuilder2);
						handler.AppendLiteral("   => Kết luận: ");
						handler.AppendFormatted(item.StatusNen);
						handler.AppendLiteral(" | Hiệu suất: ");
						handler.AppendFormatted(item.StatusHieuSuat);
						stringBuilder13.AppendLine(ref handler);
						stringBuilder.AppendLine();
						stringBuilder.AppendLine("3. NHỔ (TẢI MIN):");
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder14 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(61, 2, stringBuilder2);
						handler.AppendLiteral("   + Lực nén min từ ETABS (Combo ");
						handler.AppendFormatted(item.NdMinCombo);
						handler.AppendLiteral("): P_min = ");
						handler.AppendFormatted(item.NdMin, "F1");
						handler.AppendLiteral(" kN (Âm = Bị nhổ)");
						stringBuilder14.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder15 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(51, 1, stringBuilder2);
						handler.AppendLiteral("   + Tổng lực nén min: N_min = P_min + W_pile = ");
						handler.AppendFormatted(num2, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder15.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder16 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
						handler.AppendLiteral("   => Kết luận: ");
						handler.AppendFormatted(item.StatusNho);
						stringBuilder16.AppendLine(ref handler);
						stringBuilder.AppendLine();
						stringBuilder.AppendLine("4. CẮT (LỰC NGANG MAX):");
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder17 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(45, 2, stringBuilder2);
						handler.AppendLiteral("   + Lực ngang lớn nhất (Combo ");
						handler.AppendFormatted(item.QMaxCombo);
						handler.AppendLiteral("): Q_max = ");
						handler.AppendFormatted(item.QMax, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder17.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder18 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
						handler.AppendLiteral("   + Tỷ số Q_max / Qr = ");
						handler.AppendFormatted(item.RatioCat, "F2");
						stringBuilder18.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder19 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
						handler.AppendLiteral("   => Kết luận: ");
						handler.AppendFormatted(item.StatusCat);
						stringBuilder19.AppendLine(ref handler);
						item.Details = stringBuilder.ToString();
						PileCheckResults.Add(item);
					}
					StatusMessage = $"Đã đọc và kiểm tra {PileCheckResults.Count} phản lực cọc.";
					OnPropertyChanged("PileCheckResults");
				}
				else
				{
					StatusMessage = "Vui lòng chọn Tải Trọng (Combos) bên tab 'Tải Trọng Từ ETABS' trước.";
				}
			}
			else
			{
				StatusMessage = "Vui lòng quét chọn các Điểm (Point) cọc trên ETABS để lấy nội lực.";
			}
		}
		else
		{
			StatusMessage = "Chưa kết nối ETABS.";
		}
	}

	private void NhY9YKKnMf6()
	{
		if (!V0v9pHFw5Fd.IsConnected)
		{
			StatusMessage = "Vui lòng Kết Nối ETABS trước.";
			return;
		}
		List<string> list = (from c in ComboFilters
			where c.IsChecked
			select c.Name).ToList();
		if (list.Count != 0)
		{
			StatusMessage = "Đang đọc hình học + phản lực từ ETABS...";
			V0v9pHFw5Fd.yM89k51EYg2(out List<object> gridX, out List<object> gridY);
			GridLinesX = gridX;
			GridLinesY = gridY;
			string text = ((!string.IsNullOrEmpty(SelectedModelStory)) ? SelectedModelStory : "Base");
			int num = text.IndexOf('(');
			if (num > 0)
			{
				text = text.Substring(0, num).Trim();
			}
			V0v9pHFw5Fd.SGK9kurcgFB(text, out List<object> columns, out List<object> beams, out List<object> slabs);
			EtabsColumns = columns;
			EtabsBeams = beams;
			EtabsSlabs = slabs;
			qGc9dUw4tN2(beams);
			List<string> list_ = V0v9pHFw5Fd.rh69kfNf8gs();
			List<PileFootingPointResult> list2 = V0v9pHFw5Fd.zBW9k8ZJl7e(list_, list);
			PileCheckResults.Clear();
			double rd = BearingCapacity.Rd;
			int num2 = 0;
			foreach (PileFootingPointResult item in list2)
			{
				if (Math.Abs(item.NdMax) >= 0.1 || !(Math.Abs(item.NdMin) < 0.1) || !(Math.Abs(item.QMax) < 0.1))
				{
					double num3 = item.NdMax + CheckWPile;
					double num4 = item.NdMin + CheckWPile;
					double num5 = oed9YA2okTb(item.NdMaxCombo);
					double num6 = rd * num5;
					item.RatioNen = ((!(num6 <= 0.0) && !(CheckGammaN <= 0.0)) ? (num3 / (num6 / CheckGammaN)) : 0.0);
					item.StatusNen = ((item.RatioNen > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
					item.StatusNho = ((num4 < 0.0) ? "BỊ NHỔ" : "KHÔNG BỊ NHỔ");
					item.StatusHieuSuat = ((!(rd <= 0.0) && !(item.RatioNen < 0.7)) ? $"TỐT ({item.RatioNen * 100.0:F0}%)" : $"LÃNG PHÍ ({item.RatioNen * 100.0:F0}%)");
					item.RatioCat = ((CheckQr <= 0.0) ? 0.0 : (item.QMax / CheckQr));
					item.StatusCat = ((item.RatioCat > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
					item.DrawingText = $"{item.PointName}\n{num3:F0} kN ({item.RatioNen * 100.0:F0}%)";
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
					handler.AppendLiteral("--- KIỂM TRA PHẢN LỰC CỌC TẠI ");
					handler.AppendFormatted(item.PointName);
					handler.AppendLiteral(" ---");
					stringBuilder3.AppendLine(ref handler);
					stringBuilder.AppendLine("1. THÔNG SỐ CỌC & DATA NỘI LỰC:");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
					handler.AppendLiteral("   + Lực ngang giới hạn: Qr = ");
					handler.AppendFormatted(CheckQr, "F1");
					handler.AppendLiteral(" kN");
					stringBuilder4.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(44, 1, stringBuilder2);
					handler.AppendLiteral("   + Trọng lượng cọc cộng thêm: W_pile = ");
					handler.AppendFormatted(CheckWPile, "F1");
					handler.AppendLiteral(" kN");
					stringBuilder5.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
					handler.AppendLiteral("   + Sức chịu tải thiết kế: Rd = ");
					handler.AppendFormatted(BearingCapacity.Rd, "F1");
					handler.AppendLiteral(" kN");
					stringBuilder6.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder7 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder2);
					handler.AppendLiteral("   + Hệ số tầm quan trọng: γn = ");
					handler.AppendFormatted(CheckGammaN, "F2");
					stringBuilder7.AppendLine(ref handler);
					stringBuilder.AppendLine();
					stringBuilder.AppendLine("2. NÉN (TẢI MAX):");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder8 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
					handler.AppendLiteral("   + Lực nén lớn nhất từ ETABS (Combo ");
					handler.AppendFormatted(item.NdMaxCombo);
					handler.AppendLiteral("): P_max = ");
					handler.AppendFormatted(item.NdMax, "F1");
					handler.AppendLiteral(" kN");
					stringBuilder8.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder9 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(53, 3, stringBuilder2);
					handler.AppendLiteral("   + Tổng lực nén: N_max = P_max + W_pile = ");
					handler.AppendFormatted(item.NdMax, "F1");
					handler.AppendLiteral(" + ");
					handler.AppendFormatted(CheckWPile, "F1");
					handler.AppendLiteral(" = ");
					handler.AppendFormatted(num3, "F1");
					handler.AppendLiteral(" kN");
					stringBuilder9.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder10 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(55, 2, stringBuilder2);
					handler.AppendLiteral("   + Khả năng chịu tải có xét gió: R_wind = Rd * ");
					handler.AppendFormatted(oed9YA2okTb(item.NdMaxCombo), "F1");
					handler.AppendLiteral(" = ");
					handler.AppendFormatted(rd * oed9YA2okTb(item.NdMaxCombo), "F1");
					handler.AppendLiteral(" kN");
					stringBuilder10.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder11 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
					handler.AppendLiteral("   + Sức khang nén cho phép: [R] = R_wind / γn = ");
					handler.AppendFormatted(rd * oed9YA2okTb(item.NdMaxCombo) / CheckGammaN, "F1");
					handler.AppendLiteral(" kN");
					stringBuilder11.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder12 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(31, 3, stringBuilder2);
					handler.AppendLiteral("   + Tỷ số N_max / [R] = ");
					handler.AppendFormatted(num3, "F1");
					handler.AppendLiteral(" / ");
					handler.AppendFormatted((!(rd * oed9YA2okTb(item.NdMaxCombo) <= 0.0) && !(CheckGammaN <= 0.0)) ? (rd * oed9YA2okTb(item.NdMaxCombo) / CheckGammaN) : 1.0, "F1");
					handler.AppendLiteral(" = ");
					handler.AppendFormatted(item.RatioNen, "F2");
					stringBuilder12.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder13 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(30, 2, stringBuilder2);
					handler.AppendLiteral("   => Kết luận: ");
					handler.AppendFormatted(item.StatusNen);
					handler.AppendLiteral(" | Hiệu suất: ");
					handler.AppendFormatted(item.StatusHieuSuat);
					stringBuilder13.AppendLine(ref handler);
					stringBuilder.AppendLine();
					stringBuilder.AppendLine("3. NHỔ (TẢI MIN):");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder14 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(61, 2, stringBuilder2);
					handler.AppendLiteral("   + Lực nén min từ ETABS (Combo ");
					handler.AppendFormatted(item.NdMinCombo);
					handler.AppendLiteral("): P_min = ");
					handler.AppendFormatted(item.NdMin, "F1");
					handler.AppendLiteral(" kN (Âm = Bị nhổ)");
					stringBuilder14.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder15 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(51, 1, stringBuilder2);
					handler.AppendLiteral("   + Tổng lực nén min: N_min = P_min + W_pile = ");
					handler.AppendFormatted(num4, "F1");
					handler.AppendLiteral(" kN");
					stringBuilder15.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder16 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
					handler.AppendLiteral("   => Kết luận: ");
					handler.AppendFormatted(item.StatusNho);
					stringBuilder16.AppendLine(ref handler);
					stringBuilder.AppendLine();
					stringBuilder.AppendLine("4. CẮT (LỰC NGANG MAX):");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder17 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(45, 2, stringBuilder2);
					handler.AppendLiteral("   + Lực ngang lớn nhất (Combo ");
					handler.AppendFormatted(item.QMaxCombo);
					handler.AppendLiteral("): Q_max = ");
					handler.AppendFormatted(item.QMax, "F1");
					handler.AppendLiteral(" kN");
					stringBuilder17.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder18 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
					handler.AppendLiteral("   + Tỷ số Q_max / Qr = ");
					handler.AppendFormatted(item.RatioCat, "F2");
					stringBuilder18.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder19 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
					handler.AppendLiteral("   => Kết luận: ");
					handler.AppendFormatted(item.StatusCat);
					stringBuilder19.AppendLine(ref handler);
					item.Details = stringBuilder.ToString();
					PileCheckResults.Add(item);
					num2++;
				}
			}
			StatusMessage = $"Đã đọc và cập nhật {num2} cọc từ ETABS.";
			OnPropertyChanged("PileCheckResults");
			SelectedCheckStory = text;
			OnPropertyChanged("RefreshEtabsCanvas");
		}
		else
		{
			StatusMessage = "Vui lòng Tick chọn ít nhất 1 Tải Trọng (Combos) bên trên.";
		}
	}

	private void gmW9YEq1072()
	{
		if (!IsExportConnected || dew9pdSwlge == null || dew9pdSwlge.Model == null)
		{
			StatusMessage = "Chưa kết nối SAFE/ETABS đích (Luồng 2). Vui lòng kết nối trước.";
			return;
		}
		List<string> list = (from c in SafeComboFilters
			where c.IsChecked
			select c.Name).ToList();
		if (list.Count != 0)
		{
			StatusMessage = "Đang đọc hình học + phản lực từ SAFE...";
			dew9pdSwlge.lE49knyFTZx(out List<object> gridX, out List<object> gridY);
			if (gridX.Count > 0 || gridY.Count > 0)
			{
				GridLinesX = gridX;
				GridLinesY = gridY;
			}
			dew9pdSwlge.wl99ks3sgWO(out List<object> slabs, out List<object> beams);
			EtabsSlabs = slabs;
			EtabsBeams = beams;
			qGc9dUw4tN2(beams);
			EtabsColumns = new List<object>();
			List<string> list2 = dew9pdSwlge.Ort9kLYb4ms();
			if (list2.Count == 0)
			{
				StatusMessage = "Không tìm thấy Point Spring nào trong SAFE. Hãy xuất model trước.";
				return;
			}
			List<PileFootingPointResult> list3 = dew9pdSwlge.vJR9kCXnkis(list2, list);
			PileCheckResults.Clear();
			double rd = BearingCapacity.Rd;
			int num = 0;
			foreach (PileFootingPointResult item in list3)
			{
				if (Math.Abs(item.NdMax) >= 0.1 || !(Math.Abs(item.NdMin) < 0.1) || !(Math.Abs(item.QMax) < 0.1))
				{
					double num2 = item.NdMax + CheckWPile;
					double num3 = item.NdMin + CheckWPile;
					double num4 = oed9YA2okTb(item.NdMaxCombo);
					double num5 = rd * num4;
					item.RatioNen = ((!(num5 <= 0.0) && !(CheckGammaN <= 0.0)) ? (num2 / (num5 / CheckGammaN)) : 0.0);
					item.StatusNen = ((item.RatioNen > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
					item.StatusNho = ((num3 < 0.0) ? "BỊ NHỔ" : "KHÔNG BỊ NHỔ");
					item.StatusHieuSuat = ((!(rd <= 0.0) && !(item.RatioNen < 0.7)) ? $"TỐT ({item.RatioNen * 100.0:F0}%)" : $"LÃNG PHÍ ({item.RatioNen * 100.0:F0}%)");
					item.RatioCat = ((CheckQr <= 0.0) ? 0.0 : (item.QMax / CheckQr));
					item.StatusCat = ((item.RatioCat > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
					item.DrawingText = $"{item.PointName}\n{num2:F0} kN ({item.RatioNen * 100.0:F0}%)";
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
					handler.AppendLiteral("--- KIỂM TRA PHẢN LỰC CỌC (SAFE) TẠI ");
					handler.AppendFormatted(item.PointName);
					handler.AppendLiteral(" ---");
					stringBuilder3.AppendLine(ref handler);
					stringBuilder.AppendLine("1. THÔNG SỐ:");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(47, 4, stringBuilder2);
					handler.AppendLiteral("   + Qr = ");
					handler.AppendFormatted(CheckQr, "F1");
					handler.AppendLiteral(" kN | W_pile = ");
					handler.AppendFormatted(CheckWPile, "F1");
					handler.AppendLiteral(" kN | Rd = ");
					handler.AppendFormatted(rd, "F1");
					handler.AppendLiteral(" kN | γn = ");
					handler.AppendFormatted(CheckGammaN, "F2");
					stringBuilder4.AppendLine(ref handler);
					stringBuilder.AppendLine();
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(68, 6, stringBuilder2);
					handler.AppendLiteral("2. NÉN: P_max = ");
					handler.AppendFormatted(item.NdMax, "F1");
					handler.AppendLiteral(" kN (Combo ");
					handler.AppendFormatted(item.NdMaxCombo);
					handler.AppendLiteral(") → N_max = ");
					handler.AppendFormatted(num2, "F1");
					handler.AppendLiteral(" kN → [R] = ");
					handler.AppendFormatted(num5 / CheckGammaN, "F1");
					handler.AppendLiteral(" kN → Tỷ số = ");
					handler.AppendFormatted(item.RatioNen, "F2");
					handler.AppendLiteral(" → ");
					handler.AppendFormatted(item.StatusNen);
					stringBuilder5.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(45, 4, stringBuilder2);
					handler.AppendLiteral("3. NHỔ: P_min = ");
					handler.AppendFormatted(item.NdMin, "F1");
					handler.AppendLiteral(" kN (Combo ");
					handler.AppendFormatted(item.NdMinCombo);
					handler.AppendLiteral(") → N_min = ");
					handler.AppendFormatted(num3, "F1");
					handler.AppendLiteral(" kN → ");
					handler.AppendFormatted(item.StatusNho);
					stringBuilder6.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder7 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(41, 4, stringBuilder2);
					handler.AppendLiteral("4. CẮT: Q_max = ");
					handler.AppendFormatted(item.QMax, "F1");
					handler.AppendLiteral(" kN (Combo ");
					handler.AppendFormatted(item.QMaxCombo);
					handler.AppendLiteral(") → Q/Qr = ");
					handler.AppendFormatted(item.RatioCat, "F2");
					handler.AppendLiteral(" → ");
					handler.AppendFormatted(item.StatusCat);
					stringBuilder7.AppendLine(ref handler);
					item.Details = stringBuilder.ToString();
					PileCheckResults.Add(item);
					num++;
				}
			}
			StatusMessage = $"[SAFE] Đã đọc {num}/{list2.Count} cọc có phản lực.";
			OnPropertyChanged("PileCheckResults");
			OnPropertyChanged("RefreshEtabsCanvas");
		}
		else
		{
			StatusMessage = "Vui lòng tick chọn ít nhất 1 Combo trong danh sách SAFE bên dưới.";
		}
	}

	public void UEL9Y44QBuc(string string_5)
	{
		if (V0v9pHFw5Fd != null && V0v9pHFw5Fd.IsConnected && !string.IsNullOrEmpty(string_5))
		{
			string text = string_5;
			int num = string_5.IndexOf('(');
			if (num > 0)
			{
				text = string_5.Substring(0, num).Trim();
			}
			V0v9pHFw5Fd.SGK9kurcgFB(text, out List<object> columns, out List<object> beams, out List<object> slabs);
			EtabsColumns = columns;
			EtabsBeams = beams;
			EtabsSlabs = slabs;
			qGc9dUw4tN2(beams);
			StatusMessage = $"Da tai hinh hoc tang {text}: {columns.Count} cot, {beams.Count} dam, {slabs.Count} san.";
			OnPropertyChanged("RefreshEtabsCanvas");
		}
	}

	private void tsj9YoXFhqb(FoundationBeamItem foundationBeamItem_0)
	{
		if (foundationBeamItem_0 != null && GradeBeams.Contains(foundationBeamItem_0))
		{
			GradeBeams.Remove(foundationBeamItem_0);
			StatusMessage = "Da xoa dam noi " + foundationBeamItem_0.StartNodeLabel + " - " + foundationBeamItem_0.EndNodeLabel;
		}
	}

	private void gKg9YkqgrFy(object object_19)
	{
		if (ModelFoundations.Count >= 2)
		{
			GradeBeams.Clear();
			List<FoundationCheckResult> list = ModelFoundations.ToList();
			double R5FDFS3kj1Y = 0.2;
			if (!ShowBeams)
			{
				ShowBeams = true;
			}
			foreach (FoundationCheckResult tNQDF5EBCOL in list)
			{
				FoundationCheckResult foundationCheckResult = (from f2 in list
					where !(f2.Y <= tNQDF5EBCOL.Y + R5FDFS3kj1Y) && Math.Abs(f2.X - tNQDF5EBCOL.X) <= R5FDFS3kj1Y
					orderby f2.Y
					select f2).FirstOrDefault();
				if (foundationCheckResult != null)
				{
					GradeBeams.Add(new FoundationBeamItem
					{
						Id = $"DM{GradeBeams.Count + 1}",
						StartNodeLabel = tNQDF5EBCOL.Label,
						EndNodeLabel = foundationCheckResult.Label,
						StartX = tNQDF5EBCOL.X,
						StartY = tNQDF5EBCOL.Y,
						EndX = foundationCheckResult.X,
						EndY = foundationCheckResult.Y,
						SectionName = BeamSectionDisplay
					});
				}
				FoundationCheckResult foundationCheckResult2 = (from f2 in list
					where !(f2.X <= tNQDF5EBCOL.X + R5FDFS3kj1Y) && Math.Abs(f2.Y - tNQDF5EBCOL.Y) <= R5FDFS3kj1Y
					orderby f2.X
					select f2).FirstOrDefault();
				if (foundationCheckResult2 != null)
				{
					GradeBeams.Add(new FoundationBeamItem
					{
						Id = $"DM{GradeBeams.Count + 1}",
						StartNodeLabel = tNQDF5EBCOL.Label,
						EndNodeLabel = foundationCheckResult2.Label,
						StartX = tNQDF5EBCOL.X,
						StartY = tNQDF5EBCOL.Y,
						EndX = foundationCheckResult2.X,
						EndY = foundationCheckResult2.Y,
						SectionName = BeamSectionDisplay
					});
				}
			}
			StatusMessage = $"Đã tự động tạo {GradeBeams.Count} dầm móng.";
		}
		else
		{
			StatusMessage = "Cần ít nhất 2 móng để tự động nối dầm.";
		}
	}

	private double oed9YA2okTb(string string_5)
	{
		return ComboFilters.FirstOrDefault((WindComboFilterItem c) => string.Equals(c.Name, string_5, StringComparison.OrdinalIgnoreCase))?.WindMultiplier ?? 1.0;
	}

	private void lan9YFx82TL()
	{
		List<FoundationCheckResult> list = ModelFoundations.Where((FoundationCheckResult f) => f.IsSelected).ToList();
		if (list.Count >= 2)
		{
			List<EtabsColumnReaction> list2 = new List<EtabsColumnReaction>();
			foreach (FoundationCheckResult qCxDFgWiP0H in list)
			{
				if (qCxDFgWiP0H.EtabsUniqueName != null && qCxDFgWiP0H.EtabsUniqueName.StartsWith("W") && (qCxDFgWiP0H.EtabsLabel == null || !qCxDFgWiP0H.EtabsLabel.StartsWith("MG")))
				{
					EtabsColumnReaction etabsColumnReaction = EtabsReactions.FirstOrDefault((EtabsColumnReaction r) => r.UniqueName == qCxDFgWiP0H.EtabsUniqueName && r.Combo == qCxDFgWiP0H.Combo);
					if (etabsColumnReaction != null)
					{
						list2.Add(etabsColumnReaction);
						continue;
					}
					list2.Add(new EtabsColumnReaction
					{
						Story = qCxDFgWiP0H.Combo,
						Label = qCxDFgWiP0H.Label,
						UniqueName = qCxDFgWiP0H.EtabsUniqueName,
						Combo = qCxDFgWiP0H.Combo,
						X = qCxDFgWiP0H.X,
						Y = qCxDFgWiP0H.Y,
						Z = qCxDFgWiP0H.Z,
						ColWidth = qCxDFgWiP0H.ColWidth,
						ColHeight = qCxDFgWiP0H.ColHeight,
						Angle = qCxDFgWiP0H.UserRotation
					});
				}
				else if (qCxDFgWiP0H.SubColumns != null && qCxDFgWiP0H.SubColumns.Count > 0)
				{
					list2.AddRange(qCxDFgWiP0H.SubColumns);
				}
				else
				{
					EtabsColumnReaction etabsColumnReaction2 = FilteredReactions.FirstOrDefault((EtabsColumnReaction c) => c.Label == qCxDFgWiP0H.Label);
					if (etabsColumnReaction2 != null)
					{
						list2.Add(etabsColumnReaction2);
					}
				}
			}
			if (list2.Count >= 2)
			{
				EtabsColumnReaction etabsColumnReaction3 = list2[0];
				string text = "MG_" + string.Join("_", list2.Select((EtabsColumnReaction c) => c.Label));
				if (text.Length > 25)
				{
					text = "MG_" + etabsColumnReaction3.Label + "_Group";
				}
				foreach (FoundationCheckResult item in list)
				{
					CheckResults.Remove(item);
					ModelFoundations.Remove(item);
				}
				double num = list2.Min((EtabsColumnReaction c) => c.X - c.ColWidth / 2000.0);
				double num2 = list2.Max((EtabsColumnReaction c) => c.X + c.ColWidth / 2000.0);
				double num3 = list2.Min((EtabsColumnReaction c) => c.Y - c.ColHeight / 2000.0);
				double num4 = list2.Max((EtabsColumnReaction c) => c.Y + c.ColHeight / 2000.0);
				FoundationCheckResult foundationCheckResult = new FoundationCheckResult
				{
					Label = text,
					EtabsUniqueName = etabsColumnReaction3.UniqueName,
					EtabsLabel = text,
					Combo = etabsColumnReaction3.Combo,
					SubColumns = new ObservableCollection<EtabsColumnReaction>(list2),
					ColGroupWidth = (num2 - num) * 1000.0,
					ColGroupHeight = (num4 - num3) * 1000.0,
					X = num + (num2 - num) / 2.0,
					Y = num3 + (num4 - num3) / 2.0,
					Z = etabsColumnReaction3.Z
				};
				FoundationCheckResult foundationCheckResult2 = PileDesignCalculator.xxm9ARA9M9v(foundationCheckResult, Pile, BearingCapacity, DesignParams, 0, 0, 0.0, bool_0: false, oed9YA2okTb(etabsColumnReaction3.Combo));
				foundationCheckResult2.Label = text;
				foundationCheckResult2.X = foundationCheckResult.X;
				foundationCheckResult2.Y = foundationCheckResult.Y;
				foundationCheckResult2.Z = foundationCheckResult.Z;
				foundationCheckResult2.ColWidth = etabsColumnReaction3.ColWidth;
				foundationCheckResult2.ColHeight = etabsColumnReaction3.ColHeight;
				foundationCheckResult2.ColGroupWidth = foundationCheckResult.ColGroupWidth;
				foundationCheckResult2.ColGroupHeight = foundationCheckResult.ColGroupHeight;
				foundationCheckResult2.IsSelected = true;
				CheckResults.Add(foundationCheckResult2);
				ModelFoundations.Add(foundationCheckResult2);
				SelectedCheckResult = foundationCheckResult2;
				StatusMessage = $"Đã gộp {list2.Count} cột thành móng {text}.";
				if (CheckResults.Count <= 0)
				{
					return;
				}
				List<FoundationCheckResult> list3 = CheckResults.ToList();
				CheckResults.Clear();
				{
					foreach (FoundationCheckResult item2 in list3)
					{
						CheckResults.Add(item2);
					}
					return;
				}
			}
			StatusMessage = "Lỗi dữ liệu thành phần cột để gộp móng.";
		}
		else
		{
			StatusMessage = "Vui lòng chọn ít nhất 2 móng trên mặt bằng (giữ Ctrl) để gộp.";
		}
	}

	private void gDp9YYJ2Ysy()
	{
		FoundationCheckResult foundationCheckResult = ModelFoundations.FirstOrDefault((FoundationCheckResult f) => f.IsSelected && f.IsGrouped);
		if (foundationCheckResult == null)
		{
			StatusMessage = "Vui lòng chọn một móng gộp trên mặt bằng để rã (Ungroup).";
			return;
		}
		CheckResults.Remove(foundationCheckResult);
		ModelFoundations.Remove(foundationCheckResult);
		foreach (EtabsColumnReaction subColumn in foundationCheckResult.SubColumns)
		{
			FoundationCheckResult foundationCheckResult2 = PileDesignCalculator.xxm9ARA9M9v(new FoundationCheckResult
			{
				Label = subColumn.Label,
				EtabsUniqueName = subColumn.UniqueName,
				EtabsLabel = subColumn.Label,
				Combo = subColumn.Combo,
				SubColumns = new ObservableCollection<EtabsColumnReaction> { subColumn },
				ColGroupWidth = subColumn.ColWidth,
				ColGroupHeight = subColumn.ColHeight,
				X = subColumn.X,
				Y = subColumn.Y,
				Z = subColumn.Z
			}, Pile, BearingCapacity, DesignParams, 0, 0, subColumn.Angle, bool_0: false, oed9YA2okTb(subColumn.Combo));
			foundationCheckResult2.Label = subColumn.Label;
			foundationCheckResult2.X = subColumn.X;
			foundationCheckResult2.Y = subColumn.Y;
			foundationCheckResult2.Z = subColumn.Z;
			foundationCheckResult2.ColWidth = subColumn.ColWidth;
			foundationCheckResult2.ColHeight = subColumn.ColHeight;
			foundationCheckResult2.ColGroupWidth = subColumn.ColWidth;
			foundationCheckResult2.ColGroupHeight = subColumn.ColHeight;
			foundationCheckResult2.UserRotation = subColumn.Angle;
			foundationCheckResult2.FoundationRotation = subColumn.Angle * Math.PI / 180.0;
			CheckResults.Add(foundationCheckResult2);
			ModelFoundations.Add(foundationCheckResult2);
		}
		StatusMessage = $"Đã rã móng gộp {foundationCheckResult.Label} thành {foundationCheckResult.SubColumns.Count} móng đơn.";
		if (CheckResults.Count <= 0)
		{
			return;
		}
		List<FoundationCheckResult> list = CheckResults.ToList();
		CheckResults.Clear();
		foreach (FoundationCheckResult item in list)
		{
			CheckResults.Add(item);
		}
	}

	private void jAF9YdijSkS()
	{
		if (FilteredReactions.Count != 0)
		{
			BUb9YW5vRjL();
			if (BearingCapacity.Rd > 0.0)
			{
				CheckResults.Clear();
				StatusMessage = "Đang tính toán bố trí cọc...";
				List<string> list = (from r in FilteredReactions
					where r.IsSelected
					select r.Label).Distinct().ToList();
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				for (int num = 0; num < list.Count; num++)
				{
					dictionary[list[num]] = $"M{num + 1}";
				}
				foreach (EtabsColumnReaction qdODFKqlHNF in FilteredReactions.Where((EtabsColumnReaction r) => r.IsSelected))
				{
					FoundationCheckResult foundationCheckResult = new FoundationCheckResult
					{
						Label = qdODFKqlHNF.UniqueName,
						EtabsUniqueName = qdODFKqlHNF.UniqueName,
						EtabsLabel = qdODFKqlHNF.Label,
						Combo = qdODFKqlHNF.Combo,
						SubColumns = new ObservableCollection<EtabsColumnReaction> { qdODFKqlHNF },
						ColGroupWidth = qdODFKqlHNF.ColWidth,
						ColGroupHeight = qdODFKqlHNF.ColHeight
					};
					if (CPw9pUKmLa3.TryGetValue(qdODFKqlHNF.UniqueName, out var value))
					{
						List<EtabsColumnReaction> list2 = value.Where((EtabsColumnReaction p) => p.Combo == qdODFKqlHNF.Combo).ToList();
						if (list2.Count > 0)
						{
							foundationCheckResult.SubColumns = new ObservableCollection<EtabsColumnReaction>(list2);
							foundationCheckResult.ColGroupWidth = qdODFKqlHNF.ColWidth;
							foundationCheckResult.ColGroupHeight = qdODFKqlHNF.ColHeight;
						}
					}
					FoundationCheckResult foundationCheckResult2 = PileDesignCalculator.xxm9ARA9M9v(foundationCheckResult, Pile, BearingCapacity, DesignParams, 0, 0, qdODFKqlHNF.Angle, bool_0: false, oed9YA2okTb(qdODFKqlHNF.Combo));
					if (dictionary.TryGetValue(qdODFKqlHNF.Label, out var value2))
					{
						foundationCheckResult2.Label = value2;
					}
					foundationCheckResult2.X = qdODFKqlHNF.X;
					foundationCheckResult2.Y = qdODFKqlHNF.Y;
					foundationCheckResult2.Z = qdODFKqlHNF.Z;
					foundationCheckResult2.ColWidth = qdODFKqlHNF.ColWidth;
					foundationCheckResult2.ColHeight = qdODFKqlHNF.ColHeight;
					foundationCheckResult2.ColGroupWidth = foundationCheckResult.ColGroupWidth;
					foundationCheckResult2.ColGroupHeight = foundationCheckResult.ColGroupHeight;
					foundationCheckResult2.UserRotation = qdODFKqlHNF.Angle;
					foundationCheckResult2.FoundationRotation = qdODFKqlHNF.Angle * Math.PI / 180.0;
					CheckResults.Add(foundationCheckResult2);
				}
				ModelFoundations.Clear();
				foreach (FoundationCheckResult item in from r in CheckResults
					where r.IsPass
					group r by r.Label into g
					select g.OrderByDescending((FoundationCheckResult r) => r.PileCount).First())
				{
					ModelFoundations.Add(item);
				}
				StatusMessage = $"Tính xong {CheckResults.Count} kết quả → {ModelFoundations.Count} móng sẽ model.";
			}
			else
			{
				StatusMessage = "Lỗi sức chịu tải! Rd đang bằng 0.";
			}
		}
		else
		{
			StatusMessage = "Chưa có nội lực để tính toán!";
		}
	}

	private void mQu9YpprpYU()
	{
		if (IsEtabsConnected)
		{
			if (!string.IsNullOrEmpty(SelectedConcreteMat))
			{
				double pileCapHeight = DesignParams.PileCapHeight;
				string string_ = $"F{pileCapHeight * 1000.0:F0}_{SelectedConcreteMat}";
				V0v9pHFw5Fd.RNY9kDdNLOT();
				string text = V0v9pHFw5Fd.Lgn9kBS0eaP(string_, pileCapHeight, SelectedConcreteMat);
				if (string.IsNullOrEmpty(text))
				{
					StatusMessage = "Không thể tạo tiết diện đài. Kiểm tra vật liệu và kết nối ETABS.";
					return;
				}
				if (!EtabsSlabSections.Contains(text))
				{
					EtabsSlabSections.Add(text);
				}
				SelectedSlabSection = text;
				StatusMessage = $"Đã tạo tiết diện đài: {text} (h = {pileCapHeight * 1000.0:F0} mm, BT: {SelectedConcreteMat})";
			}
			else
			{
				StatusMessage = "Chưa chọn vật liệu bê tông đài cọc!";
			}
		}
		else
		{
			StatusMessage = "Mất kết nối ETABS.";
		}
	}

	private void j2H9YtNBC2F()
	{
		if (!IsEtabsConnected)
		{
			StatusMessage = "Mất kết nối ETABS.";
			return;
		}
		if (string.IsNullOrEmpty(SelectedBeamMat))
		{
			StatusMessage = "Chưa chọn vật liệu bê tông dầm móng!";
			return;
		}
		double beamWidth = BeamWidth;
		double beamHeight = BeamHeight;
		string string_ = $"GM_{beamWidth:F0}x{beamHeight:F0}_{SelectedBeamMat}";
		V0v9pHFw5Fd.RNY9kDdNLOT();
		string text = V0v9pHFw5Fd.CK29k2PyrYg(string_, beamHeight / 1000.0, beamWidth / 1000.0, SelectedBeamMat);
		if (!string.IsNullOrEmpty(text))
		{
			if (!EtabsFrameSections.Contains(text))
			{
				EtabsFrameSections.Add(text);
			}
			SelectedFrameSection = text;
			StatusMessage = $"Đã tạo tiết diện dầm: {text} (b={beamWidth:F0}, h={beamHeight:F0}, BT: {SelectedBeamMat})";
		}
		else
		{
			StatusMessage = "Không thể tạo tiết diện dầm. Kiểm tra vật liệu và kết nối ETABS.";
		}
	}

	private void wZf9YzhGHbA()
	{
		if (IsExportConnected && dew9pdSwlge != null && dew9pdSwlge.Model != null)
		{
			if (Pile != null && Pile.AssumedSettlement > 0.0)
			{
				if (string.IsNullOrEmpty(SelectedExportStory) || !KLc9tVLNMrJ.ContainsKey(SelectedExportStory))
				{
					StatusMessage = "Chưa chọn tầng đích (SAFE/ETABS) để xuất móng!";
				}
				else if (ModelFoundations.Count != 0)
				{
					double num = KLc9tVLNMrJ[SelectedExportStory];
					StatusMessage = "Đang đồng bộ tiết diện (Vật liệu, Đài, Dầm, Lò xo) sang Target...";
					dew9pdSwlge.P6h9oEZdLH8();
					dew9pdSwlge.wPr9opiw3MW(SelectedConcreteMat);
					dew9pdSwlge.wPr9opiw3MW(SelectedBeamMat);
					dew9pdSwlge.Php9o4E5rhr(SelectedSlabSection, DesignParams.PileCapHeight, SelectedConcreteMat);
					dew9pdSwlge.FSI9ozVbc0O(SelectedFrameSection, BeamHeight / 1000.0, BeamWidth / 1000.0, SelectedBeamMat);
					double num2 = Math.Min(BearingCapacity.Rd, BearingCapacity.Pvl);
					if (!(num2 > 0.0))
					{
						num2 = BearingCapacity.Rk;
					}
					if (!(num2 > 0.0))
					{
						num2 = 500.0;
					}
					double num3 = Pile.AssumedSettlement / 100.0;
					double num4 = num2 / num3;
					string string_ = $"Cz_{Math.Round(num4)}";
					double[] double_ = new double[6] { 1000.0, 1000.0, num4, 0.0, 0.0, 0.0 };
					dew9pdSwlge.lYc9kV8fO1R(string_, 1, double_);
					StatusMessage = $"Đang tạo {ModelFoundations.Count} đài cọc sang Destination Target...";
					int num5 = 0;
					int num6 = 0;
					int num7 = 0;
					foreach (FoundationCheckResult modelFoundation in ModelFoundations)
					{
						if (modelFoundation.FoundationLayout == null)
						{
							continue;
						}
						double x = modelFoundation.X;
						double y = modelFoundation.Y;
						double num8 = x + modelFoundation.UserOffsetX;
						double num9 = y + modelFoundation.UserOffsetY;
						string value = ((modelFoundation.FoundationLayout.SlabProfile != null && modelFoundation.FoundationLayout.SlabProfile.Count >= 3) ? dew9pdSwlge.cdF9ooClZOe(num8, num9, num, modelFoundation.FoundationLayout.SlabProfile, SelectedSlabSection ?? string.Empty) : dew9pdSwlge.SoH9oACKG0r(num8 + modelFoundation.FoundationOffsetX, num9 + modelFoundation.FoundationOffsetY, num, modelFoundation.Ld, modelFoundation.Bd, SelectedSlabSection ?? string.Empty));
						if (!string.IsNullOrEmpty(value))
						{
							num6++;
						}
						foreach (var pileCoordinate in modelFoundation.FoundationLayout.PileCoordinates)
						{
							if (!string.IsNullOrEmpty(dew9pdSwlge.B9x9ok1uL75(num8 + pileCoordinate.X, num9 + pileCoordinate.Y, num, string_)))
							{
								num7++;
							}
						}
						num5++;
					}
					if (num5 <= 0)
					{
						return;
					}
					int num10 = 0;
					string string_2 = ((!string.IsNullOrEmpty(SelectedFrameSection)) ? SelectedFrameSection : "");
					foreach (FoundationBeamItem gradeBeam in GradeBeams)
					{
						if (!string.IsNullOrEmpty(dew9pdSwlge.Knj9oFYNRpD(gradeBeam.StartX, gradeBeam.StartY, gradeBeam.EndX, gradeBeam.EndY, num, string_2)))
						{
							num10++;
						}
					}
					dew9pdSwlge.RunAnalysis();
					dew9pdSwlge.RefreshView();
					string value2 = ((!string.IsNullOrEmpty(SelectedSlabSection)) ? ("TDĐài: " + SelectedSlabSection) : "chưa gán tiết diện đài");
					string value3 = ((num10 <= 0) ? "" : $" | {num10} dầm móng");
					StatusMessage = $"Xuất xong: {num6}/{num5} đài | {num7} cọc lò xo | {value2}{value3}.";
				}
				else
				{
					StatusMessage = "Không có móng nào để xuất. Hãy tính toán trước.";
				}
			}
			else
			{
				StatusMessage = "Độ lún giả thiết S phải lớn hơn 0!";
			}
		}
		else
		{
			StatusMessage = "Chưa kết nối phần mềm đích (SAFE hoặc ETABS phụ) ở Luồng 2.";
		}
	}

	private void P0h9dVrXj8T()
	{
		AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD: Bat dau phuong thuc...");
		if (ModelFoundations.Count == 0)
		{
			AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD: Khong co ModelFoundations de xuat.");
			MessageBox.Show("Chưa có dữ liệu móng để xuất.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		Dispatcher bS8DFpmYqtm = Dispatcher.CurrentDispatcher;
		string FUJDFdwwkpG = null;
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = "Lưu bản vẽ AutoCAD",
			Filter = "AutoCAD Drawing (*.dwg)|*.dwg",
			DefaultExt = ".dwg",
			FileName = ((!string.IsNullOrEmpty(SelectedModelStory)) ? ("MatBangMongCoc_" + SelectedModelStory + ".dwg") : "MatBangMongCoc.dwg")
		};
		if (saveFileDialog.ShowDialog() == true)
		{
			FUJDFdwwkpG = saveFileDialog.FileName;
		}
		if (!string.IsNullOrEmpty(FUJDFdwwkpG))
		{
			AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD: Duong dan save = " + FUJDFdwwkpG);
			double mbQDFYWsSnT = 300.0;
			if (Pile == null || Pile.Diameter <= 0.0)
			{
				if (!string.IsNullOrEmpty(SelectedPileSection))
				{
					Match match = Regex.Match(SelectedPileSection, "\\d+");
					if (match.Success && double.TryParse(match.Value, out var result))
					{
						mbQDFYWsSnT = result;
					}
				}
			}
			else
			{
				mbQDFYWsSnT = Pile.Diameter;
			}
			AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD: SelectedPileSection = " + SelectedPileSection + ", pileDiameter = " + mbQDFYWsSnT);
			List<FoundationColumnItem> Bx3DFkI4o7j = new List<FoundationColumnItem>();
			foreach (FoundationCheckResult modelFoundation in ModelFoundations)
			{
				bool flag = modelFoundation.EtabsUniqueName != null && modelFoundation.EtabsUniqueName.StartsWith("W") && (modelFoundation.EtabsLabel == null || !modelFoundation.EtabsLabel.StartsWith("MG"));
				if (modelFoundation.SubColumns == null || modelFoundation.SubColumns.Count <= 0 || flag)
				{
					Bx3DFkI4o7j.Add(new FoundationColumnItem
					{
						Name = modelFoundation.Label,
						X = modelFoundation.X,
						Y = modelFoundation.Y,
						Width = modelFoundation.ColWidth / 1000.0,
						Height = modelFoundation.ColHeight / 1000.0,
						Angle = modelFoundation.UserRotation
					});
					continue;
				}
				foreach (EtabsColumnReaction subColumn in modelFoundation.SubColumns)
				{
					Bx3DFkI4o7j.Add(new FoundationColumnItem
					{
						Name = subColumn.Label,
						X = subColumn.X,
						Y = subColumn.Y,
						Width = ((subColumn.ColWidth <= 0.0) ? 300.0 : subColumn.ColWidth) / 1000.0,
						Height = ((subColumn.ColHeight <= 0.0) ? 300.0 : subColumn.ColHeight) / 1000.0,
						Angle = subColumn.Angle
					});
				}
			}
			List<FoundationBeamLine> RX3DFAjEhPo = GradeBeams.Select((FoundationBeamItem b) => new FoundationBeamLine
			{
				X1 = b.StartX,
				Y1 = b.StartY,
				X2 = b.EndX,
				Y2 = b.EndY
			}).ToList();
			List<FoundationCheckResult> iZoDFFZED1K = ModelFoundations.ToList();
			List<AutoCadGridLineDto> c6UDF45C2Ky = new List<AutoCadGridLineDto>();
			if (GridLinesX != null)
			{
				foreach (dynamic item in GridLinesX)
				{
					try
					{
						c6UDF45C2Ky.Add(new AutoCadGridLineDto
						{
							Name = (string)item.Name,
							Value = (double)item.Value
						});
					}
					catch
					{
					}
				}
			}
			List<AutoCadGridLineDto> u8jDFoqucyw = new List<AutoCadGridLineDto>();
			if (GridLinesY != null)
			{
				foreach (dynamic item2 in GridLinesY)
				{
					try
					{
						u8jDFoqucyw.Add(new AutoCadGridLineDto
						{
							Name = (string)item2.Name,
							Value = (double)item2.Value
						});
					}
					catch
					{
					}
				}
			}
			StatusMessage = "Đang kết nối AutoCAD...";
			Thread thread = new Thread(() =>
			{
				string text = null;
				try
				{
					ComMessageFilter.XDD9ALUT0If();
					using AutoCadFoundationExporter autoCadFoundationExporter2 = new AutoCadFoundationExporter();
					if (!autoCadFoundationExporter2.Connect())
					{
						AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD: Connect that bai.");
						text = "Không thể kết nối AutoCAD. Hãy mở AutoCAD trước.";
						return;
					}
					autoCadFoundationExporter2.eZX9oUfsugw();
					autoCadFoundationExporter2.k4S9oCmB9w6(c6UDF45C2Ky, u8jDFoqucyw, Bx3DFkI4o7j, RX3DFAjEhPo, iZoDFFZED1K, mbQDFYWsSnT);
					autoCadFoundationExporter2.SaveAs(FUJDFdwwkpG);
					AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD: Xuat AutoCAD hoan toan thanh cong.");
					text = "Đã xuất mặt bằng sang AutoCAD thành công.";
				}
				catch (Exception ex)
				{
					AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD: Loi xay ra", ex);
					text = "Lỗi xuất AutoCAD: " + ex.Message;
				}
				finally
				{
					ComMessageFilter.tvB9AC3metq();
				}
				string LI4DYVC6HNR = text;
				try
				{
					bS8DFpmYqtm.BeginInvoke((Delegate)(Action)(() =>
					{
						try
						{
							StatusMessage = LI4DYVC6HNR;
						}
						catch (Exception exception_2)
						{
							AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD: Loi cap nhat StatusMessage", exception_2);
						}
					}), Array.Empty<object>());
				}
				catch (Exception exception_)
				{
					AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD: Loi BeginInvoke", exception_);
				}
			});
			thread.SetApartmentState(ApartmentState.STA);
			thread.Start();
		}
		else
		{
			AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD: Huy lua chon save file.");
			StatusMessage = "Đã hủy xuất AutoCAD.";
		}
	}

	private void YSB9dnw84g1()
	{
		StatusMessage = "Đang đọc dữ liệu từ AutoCAD...";
		Dispatcher RjdDYHregRh = Dispatcher.CurrentDispatcher;
		Thread thread = new Thread(() =>
		{
			List<PileCapLayout> list = null;
			List<FoundationBeamSegment> list2 = null;
			string text = null;
			try
			{
				ComMessageFilter.XDD9ALUT0If();
				using AutoCadPileCapReader autoCadPileCapReader2 = new AutoCadPileCapReader();
				if (!autoCadPileCapReader2.Connect())
				{
					text = "Không thể kết nối AutoCAD. Hãy mở AutoCAD có chứa mặt bằng.";
					return;
				}
				list = autoCadPileCapReader2.gOr9o2Uw2Tc();
				list2 = autoCadPileCapReader2.QbK9ofKIkUm();
			}
			catch (Exception ex)
			{
				text = "Lỗi nhập AutoCAD: " + ex.Message;
			}
			finally
			{
				ComMessageFilter.tvB9AC3metq();
			}
			List<PileCapLayout> u49DYiljEH5 = list;
			List<FoundationBeamSegment> b = list2;
			string dtPDYCZp3CD = text;
			try
			{
				RjdDYHregRh.Invoke((Action)(() =>
				{
					try
					{
						if (dtPDYCZp3CD != null)
						{
							StatusMessage = dtPDYCZp3CD;
						}
						else if (u49DYiljEH5 != null && (u49DYiljEH5.Count != 0 || b.Count != 0))
						{
							abQ9dsXN0Mm(u49DYiljEH5);
							DFh9dH5eVSs(b);
							StatusMessage = $"Đã nhập AutoCAD: {u49DYiljEH5.Count} móng, {b.Count} dầm.";
							OnPropertyChanged("ModelFoundations");
							OnPropertyChanged("GradeBeams");
						}
						else
						{
							StatusMessage = "Không tìm thấy dữ liệu đài cọc (HT-PILECAP) hoặc dầm móng (HT-BEAM) trong AutoCAD.";
						}
					}
					catch (Exception ex2)
					{
						StatusMessage = "Lỗi cập nhật dữ liệu: " + ex2.Message;
					}
				}));
			}
			catch (Exception exception_)
			{
				AutoCadFoundationExporter.tD99oHNvHvj("ImportAutoCAD: Loi Dispatcher.Invoke", exception_);
			}
		});
		thread.SetApartmentState(ApartmentState.STA);
		thread.IsBackground = true;
		thread.Start();
	}

	private void abQ9dsXN0Mm(List<PileCapLayout> list_9)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		foreach (PileCapLayout XayDYMVFWSc in list_9)
		{
			FoundationCheckResult foundationCheckResult = ModelFoundations.FirstOrDefault((FoundationCheckResult m) => m.Label == XayDYMVFWSc.Label);
			if (foundationCheckResult == null)
			{
				continue;
			}
			double num = XayDYMVFWSc.X / 1000.0;
			double num2 = XayDYMVFWSc.Y / 1000.0;
			List<(double, double)> list = new List<(double, double)>();
			foreach (Point pile in XayDYMVFWSc.Piles)
			{
				Point current = pile;
				double num3 = current.X / 1000.0;
				double num4 = current.Y / 1000.0;
				list.Add((num3 - foundationCheckResult.X, num4 - foundationCheckResult.Y));
			}
			List<(double, double)> list2 = new List<(double, double)>();
			foreach (Point boundaryPoint in XayDYMVFWSc.BoundaryPoints)
			{
				Point current2 = boundaryPoint;
				double num5 = current2.X / 1000.0;
				double num6 = current2.Y / 1000.0;
				list2.Add((num5 - foundationCheckResult.X, num6 - foundationCheckResult.Y));
			}
			if (foundationCheckResult.FoundationLayout != null)
			{
				foundationCheckResult.FoundationLayout.PileCoordinates = list;
				foundationCheckResult.FoundationLayout.SlabProfile = list2;
				foundationCheckResult.PileCount = list.Count;
			}
			foundationCheckResult.FoundationOffsetX = num - foundationCheckResult.X;
			foundationCheckResult.FoundationOffsetY = num2 - foundationCheckResult.Y;
			foundationCheckResult.UserOffsetX = 0.0;
			foundationCheckResult.UserOffsetY = 0.0;
			foundationCheckResult.FoundationRotation = 0.0;
		}
	}

	private void DFh9dH5eVSs(List<FoundationBeamSegment> list_9)
	{
		GradeBeams.Clear();
		int num = 1;
		foreach (FoundationBeamSegment item in list_9)
		{
			string sectionName = (string.IsNullOrEmpty(item.SectionName) ? $"{BeamWidth}x{BeamHeight}" : item.SectionName);
			GradeBeams.Add(new FoundationBeamItem
			{
				Id = $"B{num++}",
				StartX = item.StartX / 1000.0,
				StartY = item.StartY / 1000.0,
				EndX = item.EndX / 1000.0,
				EndY = item.EndY / 1000.0,
				SectionName = sectionName
			});
		}
	}

	private void qGc9dUw4tN2(List<dynamic> bms)
	{
		if (bms == null)
		{
			return;
		}
		GradeBeams.Clear();
		int num = 1;
		foreach (dynamic bm in bms)
		{
			double num2 = bm.Width * 1000.0;
			double num3 = bm.Depth * 1000.0;
			string sectionName = ((!(num2 <= 0.0) && !(num3 <= 0.0)) ? $"{num2:F0}x{num3:F0}" : $"{BeamWidth}x{BeamHeight}");
			GradeBeams.Add(new FoundationBeamItem
			{
				Id = ((!((!string.IsNullOrEmpty(bm.Name)) ? true : false)) ? $"B{num++}" : bm.Name),
				StartX = bm.StartX,
				StartY = bm.StartY,
				EndX = bm.EndX,
				EndY = bm.EndY,
				SectionName = sectionName
			});
		}
		OnPropertyChanged("GradeBeams");
		OnPropertyChanged("GradeBeamsUpdated");
	}

	private void loJ9dLq0GJb(object object_19)
	{
		int num = 0;
		if (object_19 is DataGrid dataGrid)
		{
			foreach (FoundationBeamItem item in dataGrid.SelectedItems.Cast<FoundationBeamItem>().ToList())
			{
				item.SectionName = $"{BeamWidth}x{BeamHeight}";
				num++;
			}
		}
		else
		{
			foreach (FoundationBeamItem item2 in GradeBeams.Where((FoundationBeamItem x) => x.IsSelected))
			{
				item2.SectionName = $"{BeamWidth}x{BeamHeight}";
				num++;
			}
		}
		if (num <= 0)
		{
			MessageBox.Show("Vui lòng chọn dầm trên danh sách để cập nhật.\n(Cách chọn: Click đè và kéo thả chuột trên các dòng)", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		StatusMessage = $"Đã cập nhật tiết diện cho {num} dầm móng thành {BeamWidth}x{BeamHeight}.";
		OnPropertyChanged("GradeBeams");
		CollectionViewSource.GetDefaultView(GradeBeams).Refresh();
		OnPropertyChanged("GradeBeamsUpdated");
	}

	private void Go69dCkXUE5()
	{
		if (MessageBox.Show("Bạn có chắc chắn muốn xóa tất cả dầm đang có trên màn hình?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			GradeBeams.Clear();
			StatusMessage = "Đã xóa toàn bộ dầm móng trên mặt bằng.";
			OnPropertyChanged("GradeBeamsUpdated");
		}
	}

	private void Fys9diNpcEH()
	{
		if (MessageBox.Show("Bạn có chắc chắn muốn xóa toàn bộ dữ liệu dầm móng đã nhập từ AutoCAD và khôi phục lại vị trí gốc Đài Móng từ ETABS không?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		GradeBeams.Clear();
		foreach (FoundationCheckResult PoNDYxGw9ht in ModelFoundations)
		{
			if (PoNDYxGw9ht.FoundationOffsetX == 0.0 && PoNDYxGw9ht.FoundationOffsetY == 0.0 && PoNDYxGw9ht.RotationZ == 0.0 && PoNDYxGw9ht.UserOffsetX == 0.0 && PoNDYxGw9ht.UserOffsetY == 0.0)
			{
				continue;
			}
			PoNDYxGw9ht.FoundationOffsetX = 0.0;
			PoNDYxGw9ht.FoundationOffsetY = 0.0;
			PoNDYxGw9ht.UserOffsetX = 0.0;
			PoNDYxGw9ht.UserOffsetY = 0.0;
			PoNDYxGw9ht.RotationZ = 0.0;
			if (PoNDYxGw9ht.SubColumns == null || PoNDYxGw9ht.SubColumns.Count == 0)
			{
				EtabsColumnReaction etabsColumnReaction = FilteredReactions.FirstOrDefault((EtabsColumnReaction r) => r.Label == PoNDYxGw9ht.EtabsLabel);
				if (etabsColumnReaction != null)
				{
					PoNDYxGw9ht.SubColumns = new ObservableCollection<EtabsColumnReaction> { etabsColumnReaction };
					PoNDYxGw9ht.ColGroupWidth = etabsColumnReaction.ColWidth;
					PoNDYxGw9ht.ColGroupHeight = etabsColumnReaction.ColHeight;
				}
			}
			if (PoNDYxGw9ht.SubColumns != null && PoNDYxGw9ht.SubColumns.Count > 0)
			{
				FoundationCheckResult foundationCheckResult = PileDesignCalculator.xxm9ARA9M9v(PoNDYxGw9ht, Pile, BearingCapacity, DesignParams, PoNDYxGw9ht.SelectedLayoutId, PoNDYxGw9ht.PileCount, PoNDYxGw9ht.UserRotation, PoNDYxGw9ht.IsMirrored, oed9YA2okTb(PoNDYxGw9ht.Combo));
				PoNDYxGw9ht.FoundationLayout = foundationCheckResult.FoundationLayout;
			}
		}
		StatusMessage = "Đã xóa dữ liệu AutoCAD và khôi phục mốc ETABS gốc.";
		OnPropertyChanged("ModelFoundations");
		OnPropertyChanged("GradeBeams");
	}

	public void iy09deFYl9a(string string_5, string string_6)
	{
		if (PileCheckResults == null || PileCheckResults.Count == 0)
		{
			StatusMessage = "Không có kết quả kiểm tra nào để xuất báo cáo.";
			return;
		}
		StatusMessage = "Đang xuất báo cáo ra Excel...";
		Task.Run(() =>
		{
			dynamic val = null;
			dynamic val2 = null;
			try
			{
				Type typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
				if (!(typeFromProgID == null))
				{
					val = Activator.CreateInstance(typeFromProgID);
					val.Visible = false;
					val.DisplayAlerts = false;
					val2 = val.Workbooks.Add();
					dynamic val3 = val2.ActiveSheet;
					val3.Name = "ThuyetMinh";
					dynamic val4 = val3.Pictures();
					dynamic val5 = val4.Insert(string_6);
					val5.Left = val3.Cells[2, 2].Left;
					val5.Top = val3.Cells[2, 2].Top;
					if (val5.Width > 700)
					{
						double num = 700.0 / val5.Width;
						val5.Width = 700;
						val5.Height *= num;
					}
					double num2 = val5.Top + val5.Height;
					int i;
					for (i = 3; val3.Cells[i, 2].Top < num2 + 20.0; i++)
					{
					}
					string[] array = new string[13]
					{
						"STT", "Tên Cọc", "Tổ Hợp N.max", "N.max (kN)", "Tổ Hợp N.min", "N.min (kN)", "Tổ Hợp Q.max", "Q.max (kN)", "HS Nén", "TT Nén",
						"HS Cắt", "TT Cắt", "TT Nhổ"
					};
					for (int j = 0; j < array.Length; j++)
					{
						val3.Cells[i, j + 2].Value2 = array[j];
						val3.Cells[i, j + 2].Font.Bold = true;
						val3.Cells[i, j + 2].Interior.Color = ColorTranslator.ToOle(Color.FromArgb(200, 220, 240));
						val3.Cells[i, j + 2].Borders.LineStyle = 1;
					}
					int count = PileCheckResults.Count;
					int num3 = array.Length;
					object[,] array2 = new object[count, num3];
					for (int k = 0; k < count; k++)
					{
						PileFootingPointResult pileFootingPointResult = PileCheckResults[k];
						array2[k, 0] = k + 1;
						array2[k, 1] = pileFootingPointResult.PointName;
						array2[k, 2] = pileFootingPointResult.NdMaxCombo;
						array2[k, 3] = Math.Round(pileFootingPointResult.NdMax, 1);
						array2[k, 4] = pileFootingPointResult.NdMinCombo;
						array2[k, 5] = Math.Round(pileFootingPointResult.NdMin, 1);
						array2[k, 6] = pileFootingPointResult.QMaxCombo;
						array2[k, 7] = Math.Round(pileFootingPointResult.QMax, 1);
						array2[k, 8] = (pileFootingPointResult.RatioNen * 100.0).ToString("F1") + "%";
						array2[k, 9] = pileFootingPointResult.StatusNen;
						array2[k, 10] = (pileFootingPointResult.RatioCat * 100.0).ToString("F1") + "%";
						array2[k, 11] = pileFootingPointResult.StatusCat;
						array2[k, 12] = ((!(pileFootingPointResult.StatusNho == "BỊ NHỔ")) ? "" : "BỊ NHỔ");
					}
					dynamic val6 = val3.Range[val3.Cells[i + 1, 2], val3.Cells[i + count, num3 + 1]];
					val6.Value2 = array2;
					val6.Borders.LineStyle = 1;
					val3.Columns.AutoFit();
					int num4 = (string_5.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ? 51 : 56);
					val2.SaveAs(string_5, num4);
					((DispatcherObject)Application.Current).Dispatcher.Invoke<string>((Func<string>)(() => StatusMessage = "Xuất báo cáo thành công: " + string_5));
				}
				else
				{
					((DispatcherObject)Application.Current).Dispatcher.Invoke<string>((Func<string>)(() => StatusMessage = "Không tìm thấy Microsoft Excel trên máy này."));
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				((DispatcherObject)Application.Current).Dispatcher.Invoke<string>((Func<string>)(() => StatusMessage = "Lỗi xuất báo cáo: " + ex3.Message));
			}
			finally
			{
				try
				{
					if (val2 != null)
					{
						val2.Close(false);
						Marshal.FinalReleaseComObject(val2);
					}
					if (val != null)
					{
						val.Quit();
						Marshal.FinalReleaseComObject(val);
					}
				}
				catch
				{
				}
				finally
				{
					GC.Collect();
					GC.WaitForPendingFinalizers();
				}
				try
				{
					if (File.Exists(string_6))
					{
						File.Delete(string_6);
					}
				}
				catch
				{
				}
			}
		});
	}

	private void m149dlayNEJ()
	{
		cSapModel cSapModel2 = null;
		if (!IsExportConnected || dew9pdSwlge == null || dew9pdSwlge.Model == null)
		{
			if (!V0v9pHFw5Fd.IsConnected)
			{
				StatusMessage = "Chua ket noi bat ky model ETABS/SAFE nao! Vui long bam Ket noi.";
				return;
			}
			cSapModel2 = V0v9pHFw5Fd.SapModel;
			StatusMessage = "Dang dong bo Strip tu model ETABS goc (Luong 1)...";
		}
		else
		{
			cSapModel2 = dew9pdSwlge.Model;
			StatusMessage = "Dang dong bo Strip tu model SAFE/ETABS dang ket noi (Luong 2)...";
		}
		try
		{
			EtabsDataReader etabsDataReader2 = new EtabsDataReader();
			etabsDataReader2.IfL9hlmCh7P(cSapModel2);
			List<EtabsForceResult> list = etabsDataReader2.DWw9hZptrDl();
			if (list == null || list.Count == 0)
			{
				StatusMessage = "Khong tim thay dai Strip nao trong model!";
				return;
			}
			string O5RDYbcbNwU = "";
			if (!IsExportConnected || dew9pdSwlge == null || dew9pdSwlge.Model == null)
			{
				O5RDYbcbNwU = SelectedModelStory;
			}
			else
			{
				O5RDYbcbNwU = SelectedExportStory;
			}
			if (!string.IsNullOrEmpty(O5RDYbcbNwU))
			{
				int num = O5RDYbcbNwU.IndexOf('(');
				if (num > 0)
				{
					O5RDYbcbNwU = O5RDYbcbNwU.Substring(0, num).Trim();
				}
				goto IL_0069;
			}
			EtabsForceResult? etabsForceResult = list.FirstOrDefault();
			object obj;
			if (etabsForceResult == null)
			{
				obj = null;
			}
			else
			{
				obj = etabsForceResult.Story;
				if (obj != null)
				{
					goto IL_0267;
				}
			}
			obj = "";
			goto IL_0267;
			IL_0267:
			O5RDYbcbNwU = (string)obj;
			goto IL_0069;
			IL_0069:
			List<EtabsForceResult> list2 = ((IsExportConnected && dew9pdSwlge != null && dew9pdSwlge.Model != null) ? list : list.Where((EtabsForceResult s) => string.Equals(s.Story, O5RDYbcbNwU, StringComparison.OrdinalIgnoreCase)).ToList());
			if (list2.Count != 0)
			{
				SelectedCapStripResult = null;
				CapStripDesignResults.Clear();
				foreach (EtabsForceResult item3 in list2)
				{
					SlabDesignResult item = vs39dMHjIrq(item3, DesignParams.CapConcreteGrade, DesignParams.CapRebarGrade, CapCoverTop, CapCoverBot, bool_22: true);
					CapStripDesignResults.Add(item);
					SlabDesignResult item2 = vs39dMHjIrq(item3, DesignParams.CapConcreteGrade, DesignParams.CapRebarGrade, CapCoverTop, CapCoverBot, bool_22: false);
					CapStripDesignResults.Add(item2);
				}
				StatusMessage = $"Da dong bo va tinh toan thep cho {list2.Count} dai Strip tai tang {O5RDYbcbNwU}.";
			}
			else
			{
				StatusMessage = "Khong co Strip nao o tang " + O5RDYbcbNwU + "!";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi dong bo Strip: " + ex.Message;
		}
	}

	private SlabDesignResult vs39dMHjIrq(EtabsForceResult etabsForceResult_0, string string_5, string string_6, double double_11, double double_12, bool bool_22)
	{
		double value = 0.0;
		if (!bool_22 || etabsForceResult_0.NegativeMoment >= 0.0)
		{
			if (!bool_22 && !(etabsForceResult_0.PositiveMoment <= 0.0))
			{
				value = etabsForceResult_0.PositiveMoment;
			}
		}
		else
		{
			value = Math.Abs(etabsForceResult_0.NegativeMoment);
		}
		SlabDesignResult slabDesignResult = new SlabDesignResult
		{
			StripData = etabsForceResult_0,
			Location = ((!bool_22) ? "Lớp Dưới (Nhịp +)" : "Lớp Trên (Gối -)"),
			Moment = Math.Round(value, 2)
		};
		double num = ((etabsForceResult_0.StripWidth <= 0.001) ? 1.0 : etabsForceResult_0.StripWidth);
		double num2 = num * 1000.0;
		double num3 = (bool_22 ? double_11 : double_12);
		double value2 = 16.0;
		double num4 = etabsForceResult_0.StripThickness - num3 - 8.0;
		slabDesignResult.H0 = Math.Round(num4, 1);
		var (num5, value3, _) = fR99dxSR8DG(string_5);
		var (num6, _, _, num7) = pIH9dmqgVy4(string_6);
		if (slabDesignResult.Moment <= 0.0)
		{
			slabDesignResult.IsOk = true;
			slabDesignResult.StatusMessage = "ĐẠT";
			slabDesignResult.As_req = 0.0;
			slabDesignResult.Rho = 0.0;
		}
		else
		{
			double num8 = num5 * 0.9;
			double num9 = ((!bool_22) ? CapSafetyFactorBot : CapSafetyFactorTop);
			double num10 = slabDesignResult.Moment * num9;
			double num11 = num10 * 1000000.0 / (num8 * num2 * num4 * num4);
			slabDesignResult.Alpha_m = Math.Round(num11, 3);
			double num12 = num7 * (1.0 - 0.5 * num7);
			if (!(num11 <= num12))
			{
				slabDesignResult.IsOk = false;
				slabDesignResult.StatusMessage = "αm > αR (Tăng h đài)";
			}
			else
			{
				double num13 = 1.0 - Math.Sqrt(1.0 - 2.0 * num11);
				slabDesignResult.Xi = Math.Round(num13, 3);
				double num14 = 1.0 - 0.5 * num13;
				slabDesignResult.Zeta = Math.Round(num14, 3);
				double num15 = num10 * 1000000.0 / (num6 * num14 * num4) / num;
				slabDesignResult.As_req = Math.Round(num15, 0);
				slabDesignResult.Rho = Math.Round(num15 / (1000.0 * num4) * 100.0, 3);
				slabDesignResult.IsOk = true;
				slabDesignResult.StatusMessage = "ĐẠT";
			}
		}
		(slabDesignResult.RebarLayout, slabDesignResult.AsProv) = TFB9d9qAUjh(slabDesignResult.As_req);
		if (!(slabDesignResult.Moment <= 0.0) && slabDesignResult.AsProv > 0.0)
		{
			try
			{
				ConcreteGrade concreteGrade = Ga19dcPTfC6(string_5);
				RebarGrade longitudinalRebarGrade = qBw9dTVSnkV(string_6);
				double num16 = slabDesignResult.Moment * ((!bool_22) ? CapSafetyFactorBot : CapSafetyFactorTop) / 1.15;
				double momentServiceL = num16 * 0.75;
				CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(new BeamDesignInput
				{
					Width = 1000.0,
					Height = etabsForceResult_0.StripThickness,
					Cover = num3,
					ConcreteGrade = concreteGrade,
					LongitudinalRebarGrade = longitudinalRebarGrade,
					MomentM = slabDesignResult.Moment * (bool_22 ? CapSafetyFactorTop : CapSafetyFactorBot),
					MomentServiceS = num16,
					MomentServiceL = momentServiceL,
					CrackLimitShort = 0.4,
					CrackLimitLong = 0.3,
					SpanLength = ((etabsForceResult_0.Length <= 0.01) ? 2000.0 : (etabsForceResult_0.Length * 1000.0)),
					BoundaryCondition = BeamBoundaryCondition.SimpleSupport,
					LongitudinalBarDiameter = 16.0
				}, slabDesignResult.AsProv, 0.0, num3, num3);
				slabDesignResult.CrackWidth = Math.Round(Math.Max(crackCheckResult.AcrcLong, crackCheckResult.AcrcShort), 3);
				slabDesignResult.IsPassCrack = crackCheckResult.IsPass;
				if (!slabDesignResult.IsPassCrack)
				{
					slabDesignResult.IsOk = false;
					slabDesignResult.StatusMessage = $"Nứt: {slabDesignResult.CrackWidth:F3}mm > 0.3mm (Tăng thép/h đài)";
				}
			}
			catch
			{
				slabDesignResult.CrackWidth = 0.0;
				slabDesignResult.IsPassCrack = true;
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(64, 1, stringBuilder2);
		handler.AppendLiteral("====== DIEN GIAI CHI TIET THIET KE THEP DAI COC (STRIP): ");
		handler.AppendFormatted(etabsForceResult_0.StripName);
		handler.AppendLiteral(" ======");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(17, 1, stringBuilder2);
		handler.AppendLiteral("Vi tri kiem tra: ");
		handler.AppendFormatted(slabDesignResult.Location);
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(17, 1, stringBuilder2);
		handler.AppendLiteral("Huong dai Strip: ");
		handler.AppendFormatted(etabsForceResult_0.Direction);
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(25, 1, stringBuilder2);
		handler.AppendLiteral("Chieu dai thuc te: L = ");
		handler.AppendFormatted(etabsForceResult_0.Length, "F2");
		handler.AppendLiteral(" m");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(48, 2, stringBuilder2);
		handler.AppendLiteral("Kich thuoc tiet dien tinh toan: b = ");
		handler.AppendFormatted(num2, "F0");
		handler.AppendLiteral(" mm, h = ");
		handler.AppendFormatted(etabsForceResult_0.StripThickness, "F0");
		handler.AppendLiteral(" mm");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(27, 1, stringBuilder2);
		handler.AppendLiteral("Lop be tong bao ve: a = ");
		handler.AppendFormatted(num3, "F0");
		handler.AppendLiteral(" mm");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(86, 2, stringBuilder2);
		handler.AppendLiteral("Gia thiet duong kinh cot thep doc d = ");
		handler.AppendFormatted(value2, "F0");
		handler.AppendLiteral(" mm -> Chieu cao lam viec h0 = h - a - d/2 = ");
		handler.AppendFormatted(num4, "F1");
		handler.AppendLiteral(" mm");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(42, 3, stringBuilder2);
		handler.AppendLiteral("Vat lieu: Be tong ");
		handler.AppendFormatted(string_5);
		handler.AppendLiteral(" (Rb = ");
		handler.AppendFormatted(num5, "F1");
		handler.AppendLiteral(" MPa, Rbt = ");
		handler.AppendFormatted(value3, "F2");
		handler.AppendLiteral(" MPa)");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(22, 2, stringBuilder2);
		handler.AppendLiteral("Cot thep: ");
		handler.AppendFormatted(string_6);
		handler.AppendLiteral(" (Rs = ");
		handler.AppendFormatted(num6, "F0");
		handler.AppendLiteral(" MPa)");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- 1. TINH TOAN THEP DOC THEO DIEU KIEN UON (ULS) ---");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(54, 1, stringBuilder2);
		handler.AppendLiteral("  - Moment uon tieu chuan tu ETABS/SAFE: M_tc = ");
		handler.AppendFormatted(slabDesignResult.Moment, "F2");
		handler.AppendLiteral(" kNm/m");
		stringBuilder12.AppendLine(ref handler);
		double num17 = (bool_22 ? CapSafetyFactorTop : CapSafetyFactorBot);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
		handler.AppendLiteral("  - He so tang tai: gamma_f = ");
		handler.AppendFormatted(num17, "F2");
		stringBuilder13.AppendLine(ref handler);
		double num18 = slabDesignResult.Moment * num17;
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(56, 1, stringBuilder2);
		handler.AppendLiteral("  - Moment uon tinh toan: M_ed = M_tc * gamma_f = ");
		handler.AppendFormatted(num18, "F2");
		handler.AppendLiteral(" kNm/m");
		stringBuilder14.AppendLine(ref handler);
		if (slabDesignResult.Moment <= 0.0)
		{
			stringBuilder.AppendLine("  - Moment M = 0 -> Bo tri thep cau tao.");
			stringBuilder.AppendLine("  - Dien tich thep yeu cau As_req = 0 mm2/m");
		}
		else
		{
			double num19 = num5 * 0.9;
			double num20 = num18 * 1000000.0 / (num19 * num2 * num4 * num4);
			double num21 = num7 * (1.0 - 0.5 * num7);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder15 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(51, 1, stringBuilder2);
			handler.AppendLiteral("  - He so alpha_m = M_ed / (0.9 * Rb * b * h0^2) = ");
			handler.AppendFormatted(num20, "F4");
			stringBuilder15.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder16 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(37, 2, stringBuilder2);
			handler.AppendLiteral("  - Gioi han alpha_R = ");
			handler.AppendFormatted(num21, "F4");
			handler.AppendLiteral(" (voi xi_R = ");
			handler.AppendFormatted(num7, "F3");
			handler.AppendLiteral(")");
			stringBuilder16.AppendLine(ref handler);
			if (!(num20 <= num21))
			{
				stringBuilder.AppendLine("  - alpha_m > alpha_R -> KHONG THOA MAN! Kich thuoc be tong vung nen khong du. Can tang chieu cao h dai.");
			}
			else
			{
				double num22 = 1.0 - Math.Sqrt(1.0 - 2.0 * num20);
				double num23 = 1.0 - 0.5 * num22;
				double num24 = num18 * 1000000.0 / (num6 * num23 * num4);
				double value4 = num24 / (num2 * num4) * 100.0;
				stringBuilder.AppendLine("  - alpha_m <= alpha_R -> Thoa man dieu kien be tong vung nen.");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder17 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(47, 2, stringBuilder2);
				handler.AppendLiteral("  - He so nen xi = ");
				handler.AppendFormatted(num22, "F4");
				handler.AppendLiteral(", he so canh tay don zeta = ");
				handler.AppendFormatted(num23, "F4");
				stringBuilder17.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder18 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder2);
				handler.AppendLiteral("  - Dien tich thep yeu cau As_req = ");
				handler.AppendFormatted(num24, "F0");
				handler.AppendLiteral(" mm2/m");
				stringBuilder18.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder19 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
				handler.AppendLiteral("  - Ham luong thep yeu cau rho_req = ");
				handler.AppendFormatted(value4, "F3");
				handler.AppendLiteral(" %");
				stringBuilder19.AppendLine(ref handler);
			}
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- 2. BO TRI COT THEP ---");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder20 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
		handler.AppendLiteral("  - Duong kinh va khoang cach chon: ");
		handler.AppendFormatted(slabDesignResult.RebarLayout);
		stringBuilder20.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder21 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder2);
		handler.AppendLiteral("  - Dien tich thep bo tri As_prov = ");
		handler.AppendFormatted(slabDesignResult.AsProv, "F0");
		handler.AppendLiteral(" mm2/m");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- 3. KIEM TRA DIEU KIEN NUT (SLS) ---");
		if (slabDesignResult.Moment <= 0.0 || !(slabDesignResult.AsProv > 0.0))
		{
			stringBuilder.AppendLine("  - Khong co moment hoac khong can tinh nut -> THOA MAN");
		}
		else
		{
			double value5 = slabDesignResult.Moment * num17 / 1.15;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder22 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(50, 1, stringBuilder2);
			handler.AppendLiteral("  - Moment tieu chuan tinh nut SLS: M_ser = ");
			handler.AppendFormatted(value5, "F2");
			handler.AppendLiteral(" kNm/m");
			stringBuilder22.AppendLine(ref handler);
			stringBuilder.AppendLine("  - Gioi han be rong vet nut theo TCVN 5574-2018: [acrc] = 0.3 mm (dai han)");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder23 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
			handler.AppendLiteral("  - Be rong vet nut tinh toan: acrc = ");
			handler.AppendFormatted(slabDesignResult.CrackWidth, "F3");
			handler.AppendLiteral(" mm");
			stringBuilder23.AppendLine(ref handler);
			if (!slabDesignResult.IsPassCrack)
			{
				stringBuilder.AppendLine("  - acrc > [acrc] -> KHONG THOA MAN DIEU KIEN NUT! Can tang dien tich thep hoac chieu cao h dai.");
			}
			else
			{
				stringBuilder.AppendLine("  - acrc <= [acrc] -> THOA MAN DIEU KIEN NUT");
			}
		}
		stringBuilder.AppendLine();
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder24 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder2);
		handler.AppendLiteral("=> KET LUAN CHUNG: ");
		handler.AppendFormatted(slabDesignResult.StatusMessage);
		stringBuilder24.AppendLine(ref handler);
		slabDesignResult.Details = stringBuilder.ToString();
		return slabDesignResult;
	}

	private (string, double) TFB9d9qAUjh(double double_11)
	{
		if (double_11 > 0.0)
		{
			List<int> list = (from d in DesignParams.AllowedRebarDiameters.Where((FilterItem x) => x.IsChecked).Select((FilterItem x) =>
				{
					Match match = Regex.Match(x.Name, "\\d+");
					int result;
					return (match.Success && int.TryParse(match.Value, out result)) ? result : 0;
				})
				where d > 0
				orderby d
				select d).ToList();
			if (list.Count == 0)
			{
				list = new List<int> { 12, 14, 16 };
			}
			List<int> list2 = new List<int> { 200, 150, 120, 100 };
			List<(string, double, int, int)> list3 = new List<(string, double, int, int)>();
			foreach (int item2 in list)
			{
				foreach (int item3 in list2)
				{
					double item = 1000.0 / (double)item3 * (Math.PI * (double)item2 * (double)item2 / 4.0);
					list3.Add(($"d{item2}a{item3}", item, item2, item3));
				}
			}
			List<(string, double, int, int)> list4 = list3.Where(((string Name, double As, int diameter, int spacing) c) => c.As >= double_11).OrderBy(((string Name, double As, int diameter, int spacing) c) => c.As).ThenByDescending(((string Name, double As, int diameter, int spacing) c) => c.spacing)
				.ToList();
			if (list4.Count <= 0)
			{
				(string, double, int, int) tuple = list3.OrderByDescending(((string Name, double As, int diameter, int spacing) c) => c.As).FirstOrDefault();
				return (tuple.Item1, Math.Round(tuple.Item2, 0));
			}
			return (list4[0].Item1, Math.Round(list4[0].Item2, 0));
		}
		List<int> list5 = (from d in DesignParams.AllowedRebarDiameters.Where((FilterItem x) => x.IsChecked).Select((FilterItem x) =>
			{
				Match match = Regex.Match(x.Name, "\\d+");
				int result;
				return (match.Success && int.TryParse(match.Value, out result)) ? result : 0;
			})
			where d > 0
			orderby d
			select d).ToList();
		int num = ((list5.Count <= 0) ? 10 : list5[0]);
		double value = 5.0 * (Math.PI * (double)num * (double)num / 4.0);
		return ($"d{num}a200", Math.Round(value, 0));
	}

	private (double, double, double) fR99dxSR8DG(string string_5)
	{
		if (string_5 != null)
		{
			int length = string_5.Length;
			if (length == 3)
			{
				switch (string_5[1])
				{
				case '6':
					if (string_5 == "B60")
					{
						return (33.0, 1.8, 40000.0);
					}
					break;
				case '1':
					if (string_5 == "B15")
					{
						return (8.5, 0.75, 24000.0);
					}
					break;
				case '2':
					if (string_5 == "B20")
					{
						return (11.5, 0.9, 27500.0);
					}
					if (string_5 == "B25")
					{
						return (14.5, 1.05, 30000.0);
					}
					break;
				case '3':
					if (string_5 == "B30")
					{
						return (17.0, 1.15, 32500.0);
					}
					if (string_5 == "B35")
					{
						return (19.5, 1.3, 34500.0);
					}
					break;
				case '4':
					if (string_5 == "B40")
					{
						return (22.0, 1.4, 36000.0);
					}
					if (string_5 == "B45")
					{
						return (25.0, 1.5, 37500.0);
					}
					break;
				case '5':
					if (string_5 == "B50")
					{
						return (27.5, 1.6, 39000.0);
					}
					if (string_5 == "B55")
					{
						return (30.0, 1.7, 39500.0);
					}
					break;
				}
			}
			else if (length == 5)
			{
				char c = string_5[3];
				if (c == '.')
				{
					if (string_5 == "B22.5")
					{
						return (13.0, 1.0, 28500.0);
					}
				}
				else if (c == '_' && string_5 == "B22_5")
				{
					return (13.0, 1.0, 28500.0);
				}
			}
		}
		return (14.5, 1.05, 30000.0);
	}

	private (double, double, double, double) pIH9dmqgVy4(string string_5)
	{
		return string_5 switch
		{
			"CB240-T" => (210.0, 210.0, 200000.0, 0.615), 
			"CB300-V" => (280.0, 280.0, 200000.0, 0.571), 
			"CB400-V" => (350.0, 350.0, 200000.0, 0.533), 
			"CB500-V" => (435.0, 400.0, 200000.0, 0.493), 
			_ => (350.0, 350.0, 200000.0, 0.533), 
		};
	}

	private void rhX9djxepDX()
	{
		cSapModel cSapModel2 = null;
		if (!IsExportConnected || dew9pdSwlge == null || dew9pdSwlge.Model == null)
		{
			if (!V0v9pHFw5Fd.IsConnected)
			{
				StatusMessage = "Chua ket noi bat ky model ETABS/SAFE nao! Vui long ket noi.";
				return;
			}
			cSapModel2 = V0v9pHFw5Fd.SapModel;
			StatusMessage = "Dang dong bo va tinh toan thep dam mong tu ETABS goc (Luong 1)...";
		}
		else
		{
			cSapModel2 = dew9pdSwlge.Model;
			StatusMessage = "Dang dong bo va tinh toan thep dam mong tu SAFE/ETABS (Luong 2)...";
		}
		if (GradeBeams == null || GradeBeams.Count == 0)
		{
			StatusMessage = "Chua co dam mong! Vui long sang tab 'Mat Bang Ket Cau' de bam 'Tu Dong Noi Dam' hoac tu ve truoc.";
			return;
		}
		try
		{
			EtabsConnection etabsConnection = new EtabsConnection(cSapModel2);
			string text = "";
			text = ((!IsExportConnected || dew9pdSwlge == null || dew9pdSwlge.Model == null) ? SelectedModelStory : SelectedExportStory);
			if (string.IsNullOrEmpty(text))
			{
				text = EtabsStoryItems.FirstOrDefault() ?? "Base";
			}
			int num = text.IndexOf('(');
			if (num > 0)
			{
				text = text.Substring(0, num).Trim();
			}
			cSapModel sapModel = etabsConnection.SapModel;
			int NumberNames = 0;
			string[] MyName = null;
			if (sapModel.FrameObj.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null || NumberNames == 0)
			{
				StatusMessage = "Khong lay duoc danh sach Frame tu ETABS o tang " + text + "!";
				return;
			}
			List<(FoundationBeamItem, string, bool)> list = new List<(FoundationBeamItem, string, bool)>();
			string[] array = MyName;
			foreach (string text2 in array)
			{
				string Label = "";
				string Story = "";
				if (sapModel.FrameObj.GetLabelFromName(text2, ref Label, ref Story) != 0 || ((!IsExportConnected || dew9pdSwlge == null || dew9pdSwlge.Model == null) && !string.Equals(Story, text, StringComparison.OrdinalIgnoreCase)))
				{
					continue;
				}
				string Point = "";
				string Point2 = "";
				if (sapModel.FrameObj.GetPoints(text2, ref Point, ref Point2) != 0)
				{
					continue;
				}
				double X = 0.0;
				double Y = 0.0;
				double Z = 0.0;
				double X2 = 0.0;
				double Y2 = 0.0;
				double Z2 = 0.0;
				sapModel.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
				sapModel.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
				foreach (FoundationBeamItem gradeBeam in GradeBeams)
				{
					double num2 = Math.Sqrt(Math.Pow(gradeBeam.StartX - X, 2.0) + Math.Pow(gradeBeam.StartY - Y, 2.0));
					double num3 = Math.Sqrt(Math.Pow(gradeBeam.EndX - X2, 2.0) + Math.Pow(gradeBeam.EndY - Y2, 2.0));
					double num4 = Math.Sqrt(Math.Pow(gradeBeam.StartX - X2, 2.0) + Math.Pow(gradeBeam.StartY - Y2, 2.0));
					double num5 = Math.Sqrt(Math.Pow(gradeBeam.EndX - X, 2.0) + Math.Pow(gradeBeam.EndY - Y, 2.0));
					if (num2 >= 0.25 || !(num3 < 0.25))
					{
						if (num4 < 0.25 && !(num5 >= 0.25))
						{
							list.Add((gradeBeam, text2, true));
							break;
						}
						continue;
					}
					list.Add((gradeBeam, text2, false));
					break;
				}
			}
			if (list.Count != 0)
			{
				GradeBeamDesignResults.Clear();
				BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
				ConcreteGrade concreteGrade = Ga19dcPTfC6(SelectedBeamMat);
				RebarGrade longitudinalRebarGrade = qBw9dTVSnkV(SelectedBeamLongRebarGrade);
				RebarGrade rebarGrade = qBw9dTVSnkV(SelectedBeamStirrupRebarGrade);
				BeamRebarConfig beamRebarConfig2 = config;
				beamRebarConfig2.StirrupRsw = rebarGrade switch
				{
					RebarGrade.CB500V => 300, 
					RebarGrade.CB240T => 170, 
					RebarGrade.CB300T => 210, 
					RebarGrade.CB400V => 280, 
					RebarGrade.CB300V => 210, 
					_ => 170, 
				};
				int num6 = 0;
				foreach (var item5 in list)
				{
					FoundationBeamItem item = item5.Item1;
					string item2 = item5.Item2;
					bool item3 = item5.Item3;
					double num7 = BeamWidth;
					double num8 = BeamHeight;
					string[] array2 = item.SectionName.Split('x');
					if (array2.Length == 2 && double.TryParse(array2[0], out var result) && double.TryParse(array2[1], out var result2))
					{
						num7 = result;
						num8 = result2;
					}
					EtabsBeamForceItem etabsBeamForceItem = null;
					List<string> list2 = (from c in BeamUlsComboFilters
						where c.IsChecked
						select c.Name).ToList();
					if (list2.Count > 0)
					{
						etabsBeamForceItem = o1B9d3afNCN(etabsConnection, item2, list2);
					}
					EtabsBeamForceItem etabsBeamForceItem2 = null;
					List<string> list3 = (from c in BeamSlsComboFilters
						where c.IsChecked
						select c.Name).ToList();
					if (list3.Count > 0)
					{
						etabsBeamForceItem2 = o1B9d3afNCN(etabsConnection, item2, list3);
					}
					EtabsBeamForceItem etabsBeamForceItem3 = null;
					List<string> list4 = (from c in BeamSlsLongComboFilters
						where c.IsChecked
						select c.Name).ToList();
					if (list4.Count > 0)
					{
						etabsBeamForceItem3 = o1B9d3afNCN(etabsConnection, item2, list4);
					}
					double num9 = Math.Sqrt(Math.Pow(item.EndX - item.StartX, 2.0) + Math.Pow(item.EndY - item.StartY, 2.0)) * 1000.0;
					if (etabsBeamForceItem == null)
					{
						continue;
					}
					BeamSpanDesignInput beamSpanDesignInput = new BeamSpanDesignInput
					{
						SpanIndex = 1,
						SpanLength = num9,
						Width = num7,
						Height = num8,
						Cover = GradeBeamCover,
						ConcreteGrade = concreteGrade,
						LongitudinalRebarGrade = longitudinalRebarGrade,
						StirrupRebarGrade = rebarGrade,
						CrackLimitShort = 0.4,
						CrackLimitLong = 0.3
					};
					if (!item3)
					{
						beamSpanDesignInput.M_supLeft = Math.Max(etabsBeamForceItem.M3_Start_Top, etabsBeamForceItem.M3_Start_Bot);
						beamSpanDesignInput.M_span = Math.Max(etabsBeamForceItem.M3_Mid_Top, etabsBeamForceItem.M3_Mid_Bot);
						beamSpanDesignInput.M_supRight = Math.Max(etabsBeamForceItem.M3_End_Top, etabsBeamForceItem.M3_End_Bot);
						beamSpanDesignInput.Q_left = etabsBeamForceItem.V2_Start;
						beamSpanDesignInput.Q_right = etabsBeamForceItem.V2_End;
						if (etabsBeamForceItem2 != null)
						{
							beamSpanDesignInput.M_ser_supLeft = Math.Max(etabsBeamForceItem2.M3_Start_Top, etabsBeamForceItem2.M3_Start_Bot);
							beamSpanDesignInput.M_ser_span = Math.Max(etabsBeamForceItem2.M3_Mid_Top, etabsBeamForceItem2.M3_Mid_Bot);
							beamSpanDesignInput.M_ser_supRight = Math.Max(etabsBeamForceItem2.M3_End_Top, etabsBeamForceItem2.M3_End_Bot);
						}
						if (etabsBeamForceItem3 != null)
						{
							beamSpanDesignInput.M_dh_supLeft = Math.Max(etabsBeamForceItem3.M3_Start_Top, etabsBeamForceItem3.M3_Start_Bot);
							beamSpanDesignInput.M_dh_span = Math.Max(etabsBeamForceItem3.M3_Mid_Top, etabsBeamForceItem3.M3_Mid_Bot);
							beamSpanDesignInput.M_dh_supRight = Math.Max(etabsBeamForceItem3.M3_End_Top, etabsBeamForceItem3.M3_End_Bot);
						}
					}
					else
					{
						beamSpanDesignInput.M_supLeft = Math.Max(etabsBeamForceItem.M3_End_Top, etabsBeamForceItem.M3_End_Bot);
						beamSpanDesignInput.M_span = Math.Max(etabsBeamForceItem.M3_Mid_Top, etabsBeamForceItem.M3_Mid_Bot);
						beamSpanDesignInput.M_supRight = Math.Max(etabsBeamForceItem.M3_Start_Top, etabsBeamForceItem.M3_Start_Bot);
						beamSpanDesignInput.Q_left = etabsBeamForceItem.V2_End;
						beamSpanDesignInput.Q_right = etabsBeamForceItem.V2_Start;
						if (etabsBeamForceItem2 != null)
						{
							beamSpanDesignInput.M_ser_supLeft = Math.Max(etabsBeamForceItem2.M3_End_Top, etabsBeamForceItem2.M3_End_Bot);
							beamSpanDesignInput.M_ser_span = Math.Max(etabsBeamForceItem2.M3_Mid_Top, etabsBeamForceItem2.M3_Mid_Bot);
							beamSpanDesignInput.M_ser_supRight = Math.Max(etabsBeamForceItem2.M3_Start_Top, etabsBeamForceItem2.M3_Start_Bot);
						}
						if (etabsBeamForceItem3 != null)
						{
							beamSpanDesignInput.M_dh_supLeft = Math.Max(etabsBeamForceItem3.M3_End_Top, etabsBeamForceItem3.M3_End_Bot);
							beamSpanDesignInput.M_dh_span = Math.Max(etabsBeamForceItem3.M3_Mid_Top, etabsBeamForceItem3.M3_Mid_Bot);
							beamSpanDesignInput.M_dh_supRight = Math.Max(etabsBeamForceItem3.M3_Start_Top, etabsBeamForceItem3.M3_Start_Bot);
						}
					}
					MultiSpanDesignResult multiSpanDesignResult = MultiSpanBeamDesigner.Design(new List<BeamSpanDesignInput> { beamSpanDesignInput }, config);
					if (multiSpanDesignResult.SpanResults.Count > 0)
					{
						SpanRebarResult spanRebarResult = multiSpanDesignResult.SpanResults[0];
						double num10 = 0.0;
						double num11 = 0.0;
						try
						{
							CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(new BeamDesignInput
							{
								Width = num7,
								Height = num8,
								Cover = GradeBeamCover,
								ConcreteGrade = concreteGrade,
								LongitudinalRebarGrade = longitudinalRebarGrade,
								StirrupRebarGrade = rebarGrade,
								MomentM = beamSpanDesignInput.M_supLeft,
								MomentServiceS = beamSpanDesignInput.M_ser_supLeft,
								MomentServiceL = beamSpanDesignInput.M_dh_supLeft,
								CrackLimitShort = 0.4,
								CrackLimitLong = 0.3,
								SpanLength = num9,
								BoundaryCondition = BeamBoundaryCondition.ContinuousBeam,
								LongitudinalBarDiameter = 18.0
							}, spanRebarResult.AsTop_Left_Provided, 0.0, GradeBeamCover, GradeBeamCover);
							num11 = Math.Max(num11, Math.Max(crackCheckResult.AcrcLong, crackCheckResult.AcrcShort));
							CrackCheckResult crackCheckResult2 = BeamCrackCalculator.Calculate(new BeamDesignInput
							{
								Width = num7,
								Height = num8,
								Cover = GradeBeamCover,
								ConcreteGrade = concreteGrade,
								LongitudinalRebarGrade = longitudinalRebarGrade,
								StirrupRebarGrade = rebarGrade,
								MomentM = beamSpanDesignInput.M_span,
								MomentServiceS = beamSpanDesignInput.M_ser_span,
								MomentServiceL = beamSpanDesignInput.M_dh_span,
								CrackLimitShort = 0.4,
								CrackLimitLong = 0.3,
								SpanLength = num9,
								BoundaryCondition = BeamBoundaryCondition.ContinuousBeam,
								LongitudinalBarDiameter = 18.0
							}, spanRebarResult.AsBottom_Provided, 0.0, GradeBeamCover, GradeBeamCover);
							num10 = Math.Max(num10, Math.Max(crackCheckResult2.AcrcLong, crackCheckResult2.AcrcShort));
							CrackCheckResult crackCheckResult3 = BeamCrackCalculator.Calculate(new BeamDesignInput
							{
								Width = num7,
								Height = num8,
								Cover = GradeBeamCover,
								ConcreteGrade = concreteGrade,
								LongitudinalRebarGrade = longitudinalRebarGrade,
								StirrupRebarGrade = rebarGrade,
								MomentM = beamSpanDesignInput.M_supRight,
								MomentServiceS = beamSpanDesignInput.M_ser_supRight,
								MomentServiceL = beamSpanDesignInput.M_dh_supRight,
								CrackLimitShort = 0.4,
								CrackLimitLong = 0.3,
								SpanLength = num9,
								BoundaryCondition = BeamBoundaryCondition.ContinuousBeam,
								LongitudinalBarDiameter = 18.0
							}, spanRebarResult.AsTop_Right_Provided, 0.0, GradeBeamCover, GradeBeamCover);
							num11 = Math.Max(num11, Math.Max(crackCheckResult3.AcrcLong, crackCheckResult3.AcrcShort));
						}
						catch
						{
						}
						FoundationBeamDesignRow item4 = new FoundationBeamDesignRow
						{
							Id = item.Id,
							StartNodeLabel = item.StartNodeLabel,
							EndNodeLabel = item.EndNodeLabel,
							SectionName = $"{num7:F0}x{num8:F0}",
							Length = Math.Round(num9 / 1000.0, 2),
							AsTopLeftReq = Math.Round(spanRebarResult.Section_SupLeft.As_yc, 2),
							AsTopLeftProv = Math.Round(spanRebarResult.AsTop_Left_Provided, 2),
							TopLeftRebar = ((spanRebarResult.Top_Left == "OverLimit") ? $"OverLimit ({Math.Round(spanRebarResult.Section_SupLeft.As_yc, 2)} cm²)" : $"{spanRebarResult.Top_Left} ({Math.Round(spanRebarResult.Section_SupLeft.As_yc, 2)}/{Math.Round(spanRebarResult.AsTop_Left_Provided, 2)} cm²)"),
							AsBottomReq = Math.Round(spanRebarResult.Section_Span.As_yc, 2),
							AsBottomProv = Math.Round(spanRebarResult.AsBottom_Provided, 2),
							BottomRebar = ((spanRebarResult.Bottom_CS == "OverLimit") ? $"OverLimit ({Math.Round(spanRebarResult.Section_Span.As_yc, 2)} cm²)" : ((!string.IsNullOrEmpty(spanRebarResult.Bottom_AddSpan)) ? $"{spanRebarResult.Bottom_CS} + {spanRebarResult.Bottom_AddSpan} ({Math.Round(spanRebarResult.Section_Span.As_yc, 2)}/{Math.Round(spanRebarResult.AsBottom_Provided, 2)} cm²)" : $"{spanRebarResult.Bottom_CS} ({Math.Round(spanRebarResult.Section_Span.As_yc, 2)}/{Math.Round(spanRebarResult.AsBottom_Provided, 2)} cm²)")),
							AsTopRightReq = Math.Round(spanRebarResult.Section_SupRight.As_yc, 2),
							AsTopRightProv = Math.Round(spanRebarResult.AsTop_Right_Provided, 2),
							TopRightRebar = ((!(spanRebarResult.Top_Right == "OverLimit")) ? $"{spanRebarResult.Top_Right} ({Math.Round(spanRebarResult.Section_SupRight.As_yc, 2)}/{Math.Round(spanRebarResult.AsTop_Right_Provided, 2)} cm²)" : $"OverLimit ({Math.Round(spanRebarResult.Section_SupRight.As_yc, 2)} cm²)"),
							StirrupSupportRebar = spanRebarResult.Stirrup_Support,
							StirrupMidRebar = spanRebarResult.Stirrup_Mid,
							CrackWidthTop = Math.Round(num10, 3),
							CrackWidthBot = Math.Round(num11, 3),
							StatusText = (spanRebarResult.IsAllPass ? "ĐẠT ✓" : "FAIL ✗"),
							Details = YVK9dNAU1aN(item, beamSpanDesignInput, spanRebarResult)
						};
						GradeBeamDesignResults.Add(item4);
						num6++;
					}
				}
				StatusMessage = $"Da tinh toan thep cho {num6} dam mong tai tang {text}.";
			}
			else
			{
				StatusMessage = "Khong tim thay dam nao trong ETABS trung toa do! Hay chac chan ban da bam 'Tu Dong Noi Dam' hoac tu ve truoc.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi tinh thep dam mong: " + ex.Message;
		}
	}

	private string YVK9dNAU1aN(FoundationBeamItem foundationBeamItem_0, BeamSpanDesignInput beamSpanDesignInput_0, SpanRebarResult spanRebarResult_0)
	{
		StringBuilder stringBuilder2;
		StringBuilder stringBuilder = (stringBuilder2 = new StringBuilder());
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(59, 3, stringBuilder2);
		handler.AppendLiteral("====== DIEN GIAI CHI TIET THIET KE DAM MONG: ");
		handler.AppendFormatted(foundationBeamItem_0.Id);
		handler.AppendLiteral(" (");
		handler.AppendFormatted(foundationBeamItem_0.StartNodeLabel);
		handler.AppendLiteral(" -> ");
		handler.AppendFormatted(foundationBeamItem_0.EndNodeLabel);
		handler.AppendLiteral(") ======");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(38, 2, stringBuilder2);
		handler.AppendLiteral("Kich thuoc tiet dien: b = ");
		handler.AppendFormatted(beamSpanDesignInput_0.Width);
		handler.AppendLiteral(" mm, h = ");
		handler.AppendFormatted(beamSpanDesignInput_0.Height);
		handler.AppendLiteral(" mm");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(49, 2, stringBuilder2);
		handler.AppendLiteral("Lop bao ve a = ");
		handler.AppendFormatted(beamSpanDesignInput_0.Cover);
		handler.AppendLiteral(" mm -> Chieu cao lam viec h0 = ");
		handler.AppendFormatted(beamSpanDesignInput_0.Height - beamSpanDesignInput_0.Cover);
		handler.AppendLiteral(" mm");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(44, 3, stringBuilder2);
		handler.AppendLiteral("Vat lieu: Be tong ");
		handler.AppendFormatted(beamSpanDesignInput_0.ConcreteGrade);
		handler.AppendLiteral(", Cot thep doc ");
		handler.AppendFormatted(beamSpanDesignInput_0.LongitudinalRebarGrade);
		handler.AppendLiteral(", Thep dai ");
		handler.AppendFormatted(beamSpanDesignInput_0.StirrupRebarGrade);
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder2);
		handler.AppendLiteral("Chieu dai nhip L = ");
		handler.AppendFormatted(beamSpanDesignInput_0.SpanLength, "F0");
		handler.AppendLiteral(" mm");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- 1. TINH TOAN COT THEP DOC ---");
		stringBuilder.AppendLine("* GOI TRAI (Start):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder2);
		handler.AppendLiteral("  - Moment uon tinh toan M_ult = ");
		handler.AppendFormatted(beamSpanDesignInput_0.M_supLeft, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(70, 3, stringBuilder2);
		handler.AppendLiteral("  - As yeu cau (Flexure+Crack+Min) As_yc = ");
		handler.AppendFormatted(spanRebarResult_0.Section_SupLeft.As_yc, "F2");
		handler.AppendLiteral(" cm2 (Uon: ");
		handler.AppendFormatted(spanRebarResult_0.Section_SupLeft.As_flex, "F2");
		handler.AppendLiteral(" cm2, Nut: ");
		handler.AppendFormatted(spanRebarResult_0.Section_SupLeft.As_crack, "F2");
		handler.AppendLiteral(" cm2)");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder.AppendLine($"  - Rebar bo tri: {spanRebarResult_0.Top_Left} (As_prov = {spanRebarResult_0.AsTop_Left_Provided:F2} cm2) -> " + (spanRebarResult_0.FlexPass_SupLeft ? "DAT" : "KHONG DAT"));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("* GIUA NHIP (Span):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder2);
		handler.AppendLiteral("  - Moment uon tinh toan M_ult = ");
		handler.AppendFormatted(beamSpanDesignInput_0.M_span, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(50, 3, stringBuilder2);
		handler.AppendLiteral("  - As yeu cau As_yc = ");
		handler.AppendFormatted(spanRebarResult_0.Section_Span.As_yc, "F2");
		handler.AppendLiteral(" cm2 (Uon: ");
		handler.AppendFormatted(spanRebarResult_0.Section_Span.As_flex, "F2");
		handler.AppendLiteral(" cm2, Nut: ");
		handler.AppendFormatted(spanRebarResult_0.Section_Span.As_crack, "F2");
		handler.AppendLiteral(" cm2)");
		stringBuilder11.AppendLine(ref handler);
		string value = (string.IsNullOrEmpty(spanRebarResult_0.Bottom_AddSpan) ? spanRebarResult_0.Bottom_CS : (spanRebarResult_0.Bottom_CS + " + " + spanRebarResult_0.Bottom_AddSpan));
		stringBuilder.AppendLine($"  - Rebar bo tri: {value} (As_prov = {spanRebarResult_0.AsBottom_Provided:F2} cm2) -> " + (spanRebarResult_0.FlexPass_Span ? "DAT" : "KHONG DAT"));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("* GOI PHAI (End):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder2);
		handler.AppendLiteral("  - Moment uon tinh toan M_ult = ");
		handler.AppendFormatted(beamSpanDesignInput_0.M_supRight, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(50, 3, stringBuilder2);
		handler.AppendLiteral("  - As yeu cau As_yc = ");
		handler.AppendFormatted(spanRebarResult_0.Section_SupRight.As_yc, "F2");
		handler.AppendLiteral(" cm2 (Uon: ");
		handler.AppendFormatted(spanRebarResult_0.Section_SupRight.As_flex, "F2");
		handler.AppendLiteral(" cm2, Nut: ");
		handler.AppendFormatted(spanRebarResult_0.Section_SupRight.As_crack, "F2");
		handler.AppendLiteral(" cm2)");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder.AppendLine($"  - Rebar bo tri: {spanRebarResult_0.Top_Right} (As_prov = {spanRebarResult_0.AsTop_Right_Provided:F2} cm2) -> " + (spanRebarResult_0.FlexPass_SupRight ? "DAT" : "KHONG DAT"));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- 2. TINH TOAN THEP DAI (CAT) ---");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
		handler.AppendLiteral("  - Luc cat lon nhat tai goi: Q_max = ");
		handler.AppendFormatted(Math.Max(beamSpanDesignInput_0.Q_left, beamSpanDesignInput_0.Q_right), "F2");
		handler.AppendLiteral(" kN");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("  - Thep dai vung goi: ");
		handler.AppendFormatted(spanRebarResult_0.Stirrup_Support);
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
		handler.AppendLiteral("  - Thep dai vung nhip: ");
		handler.AppendFormatted(spanRebarResult_0.Stirrup_Mid);
		stringBuilder16.AppendLine(ref handler);
		stringBuilder.AppendLine("  - Kiem tra dieu kien cat: " + ((!spanRebarResult_0.ShearPass_Left || !spanRebarResult_0.ShearPass_Right) ? "KHONG DAT" : "DAT"));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- 3. KIEM TRA KHA NANG THI CONG ---");
		stringBuilder.AppendLine("  - Tieu chi khoang ho cot thep: " + spanRebarResult_0.ConstructabilityNote);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("=> KET LUAN CHUNG: " + (spanRebarResult_0.IsAllPass ? "DAT YEU CAU THIET KE" : "KHONG DAT"));
		return stringBuilder.ToString();
	}

	private ConcreteGrade Ga19dcPTfC6(string string_5)
	{
		if (!string.IsNullOrEmpty(string_5))
		{
			string text = string_5.ToUpper().Replace(".", "_").Replace(" ", "");
			if (text.Contains("B15"))
			{
				return ConcreteGrade.B15;
			}
			if (!text.Contains("B20"))
			{
				if (!text.Contains("B22_5") && !text.Contains("B225"))
				{
					if (!text.Contains("B25"))
					{
						if (!text.Contains("B30"))
						{
							if (text.Contains("B35"))
							{
								return ConcreteGrade.B35;
							}
							if (text.Contains("B40"))
							{
								return ConcreteGrade.B40;
							}
							if (text.Contains("B45"))
							{
								return ConcreteGrade.B45;
							}
							if (text.Contains("B50"))
							{
								return ConcreteGrade.B50;
							}
							return ConcreteGrade.B25;
						}
						return ConcreteGrade.B30;
					}
					return ConcreteGrade.B25;
				}
				return ConcreteGrade.B22_5;
			}
			return ConcreteGrade.B20;
		}
		return ConcreteGrade.B25;
	}

	private RebarGrade qBw9dTVSnkV(string string_5)
	{
		if (!string.IsNullOrEmpty(string_5))
		{
			string text = string_5.ToUpper().Replace("-", "").Replace(" ", "");
			if (!text.Contains("CB240"))
			{
				if (!text.Contains("CB300T"))
				{
					if (text.Contains("CB300V") || text.Contains("CB300"))
					{
						return RebarGrade.CB300V;
					}
					if (!text.Contains("CB400"))
					{
						if (!text.Contains("CB500"))
						{
							return RebarGrade.CB400V;
						}
						return RebarGrade.CB500V;
					}
					return RebarGrade.CB400V;
				}
				return RebarGrade.CB300T;
			}
			return RebarGrade.CB240T;
		}
		return RebarGrade.CB400V;
	}

	private EtabsBeamForceItem o1B9d3afNCN(EtabsConnection etabsConnection_0, string string_5, List<string> list_9)
	{
		if (list_9 == null || list_9.Count == 0)
		{
			return null;
		}
		EtabsBeamForceItem etabsBeamForceItem = null;
		foreach (string item in list_9)
		{
			try
			{
				EtabsBeamForceItem etabsBeamForceItem2 = etabsConnection_0.YvHj0KwEfN8(string_5, item);
				if (etabsBeamForceItem2 == null)
				{
					continue;
				}
				if (etabsBeamForceItem != null)
				{
					etabsBeamForceItem.M3_Start_Top = Math.Max(etabsBeamForceItem.M3_Start_Top, etabsBeamForceItem2.M3_Start_Top);
					etabsBeamForceItem.M3_Start_Bot = Math.Max(etabsBeamForceItem.M3_Start_Bot, etabsBeamForceItem2.M3_Start_Bot);
					etabsBeamForceItem.M3_Mid_Top = Math.Max(etabsBeamForceItem.M3_Mid_Top, etabsBeamForceItem2.M3_Mid_Top);
					etabsBeamForceItem.M3_Mid_Bot = Math.Max(etabsBeamForceItem.M3_Mid_Bot, etabsBeamForceItem2.M3_Mid_Bot);
					etabsBeamForceItem.M3_End_Top = Math.Max(etabsBeamForceItem.M3_End_Top, etabsBeamForceItem2.M3_End_Top);
					etabsBeamForceItem.M3_End_Bot = Math.Max(etabsBeamForceItem.M3_End_Bot, etabsBeamForceItem2.M3_End_Bot);
					etabsBeamForceItem.V2_Start = Math.Max(etabsBeamForceItem.V2_Start, etabsBeamForceItem2.V2_Start);
					etabsBeamForceItem.V2_Mid = Math.Max(etabsBeamForceItem.V2_Mid, etabsBeamForceItem2.V2_Mid);
					etabsBeamForceItem.V2_End = Math.Max(etabsBeamForceItem.V2_End, etabsBeamForceItem2.V2_End);
					if (etabsBeamForceItem.M3_7Points == null || etabsBeamForceItem2.M3_7Points == null || etabsBeamForceItem.M3_7Points.Length != 7 || etabsBeamForceItem2.M3_7Points.Length != 7)
					{
						continue;
					}
					for (int i = 0; i < 7; i++)
					{
						double value = etabsBeamForceItem.M3_7Points[i];
						double num = etabsBeamForceItem2.M3_7Points[i];
						if (!(Math.Abs(num) <= Math.Abs(value)))
						{
							etabsBeamForceItem.M3_7Points[i] = num;
						}
					}
					continue;
				}
				etabsBeamForceItem = new EtabsBeamForceItem(etabsBeamForceItem2.BeamElement, "Envelope")
				{
					M3_Start_Top = etabsBeamForceItem2.M3_Start_Top,
					M3_Start_Bot = etabsBeamForceItem2.M3_Start_Bot,
					M3_Mid_Top = etabsBeamForceItem2.M3_Mid_Top,
					M3_Mid_Bot = etabsBeamForceItem2.M3_Mid_Bot,
					M3_End_Top = etabsBeamForceItem2.M3_End_Top,
					M3_End_Bot = etabsBeamForceItem2.M3_End_Bot,
					V2_Start = etabsBeamForceItem2.V2_Start,
					V2_Mid = etabsBeamForceItem2.V2_Mid,
					V2_End = etabsBeamForceItem2.V2_End,
					M3_7Points = ((etabsBeamForceItem2.M3_7Points == null) ? null : ((double[])etabsBeamForceItem2.M3_7Points.Clone()))
				};
			}
			catch
			{
			}
		}
		return etabsBeamForceItem;
	}

	static TinhmongcocViewModel()
	{
		fwE9pNIySHd = new List<string> { "Đất sỏi sạn", "Cát thô", "Cát vừa", "Cát mịn", "Cát bụi", "Cát pha", "Sét pha", "Sét" };
	}

	[CompilerGenerated]
	private void HcZ9dZVHHNH(object? sender, PropertyChangedEventArgs e)
	{
		BearingCapacity.Pvl = PileDesignCalculator.DZj9AP4pmOa(Pile);
	}

	[CompilerGenerated]
	private void XfY9dPr9Idn(object object_19)
	{
		YWZ9Y88xKn7();
	}

	[CompilerGenerated]
	private void bqc9dRQuIdH(object object_19)
	{
		LXo9Y7U1Eve();
	}

	[CompilerGenerated]
	private bool GIE9dJwCOGe(object object_19)
	{
		return IsEtabsConnected;
	}

	[CompilerGenerated]
	private void lmY9dDmZ64X(object object_19)
	{
		BUb9YW5vRjL();
	}

	[CompilerGenerated]
	private void EGV9dbBv5i6(object object_19)
	{
		jAF9YdijSkS();
	}

	[CompilerGenerated]
	private bool AdT9dvnen9S(object object_19)
	{
		return FilteredReactions.Any();
	}

	[CompilerGenerated]
	private void pkK9dB3hnph(object object_19)
	{
		wZf9YzhGHbA();
	}

	[CompilerGenerated]
	private bool iyh9dGsgajp(object object_19)
	{
		return CheckResults.Any((FoundationCheckResult r) => r.IsPass);
	}

	[CompilerGenerated]
	private void Ud89dhnRo8f(object object_19)
	{
		P0h9dVrXj8T();
	}

	[CompilerGenerated]
	private bool Q6n9dwI14H5(object object_19)
	{
		return ModelFoundations.Count > 0;
	}

	[CompilerGenerated]
	private void y5i9dQqmvIY(object object_19)
	{
		YSB9dnw84g1();
	}

	[CompilerGenerated]
	private void MAu9d6HDRE0(object object_19)
	{
		tsj9YoXFhqb(object_19 as FoundationBeamItem);
	}

	[CompilerGenerated]
	private void Crs9dr4ndNm(object object_19)
	{
		Kgn9YXs2ByD();
	}

	[CompilerGenerated]
	private void vDG9dXsQB41(object object_19)
	{
		L949Y0ygEm8();
	}

	[CompilerGenerated]
	private bool Iac9d0IYNLn(object object_19)
	{
		return SoilLayers.Count > 0;
	}

	[CompilerGenerated]
	private void SG49d2333ud(object object_19)
	{
		DesignParams.CalcMethod = CapacityCalculationMethod.SPT;
		BUb9YW5vRjL();
	}

	[CompilerGenerated]
	private void gpr9dfIKA0I(object object_19)
	{
		yU69Y2kuq21();
	}

	[CompilerGenerated]
	private void nie9dIXPmCh(object object_19)
	{
		kyi9Yf5tpPo();
	}

	[CompilerGenerated]
	private bool FO59dylSEy8(object object_19)
	{
		return SptDataPoints.Count > 0;
	}

	[CompilerGenerated]
	private void sWv9dSNrJgB(object object_19)
	{
		PVR9YIJyPvG();
	}

	[CompilerGenerated]
	private void cpi9dWYBgdC(object object_19)
	{
		iYW9Y63pBfr(ComboFilters, bool_22: true);
	}

	[CompilerGenerated]
	private void NQN9d8OnN5M(object object_19)
	{
		iYW9Y63pBfr(ComboFilters, bool_22: false);
	}

	[CompilerGenerated]
	private void vPI9d51Z4lF(object object_19)
	{
		iYW9Y63pBfr(StoryFilters, bool_22: true);
	}

	[CompilerGenerated]
	private void eiI9dueYuod(object object_19)
	{
		iYW9Y63pBfr(StoryFilters, bool_22: false);
	}

	[CompilerGenerated]
	private void TXF9d1SCXhG(object object_19)
	{
		mQu9YpprpYU();
	}

	[CompilerGenerated]
	private bool ia39d7bRQMk(object object_19)
	{
		return IsEtabsConnected;
	}

	[CompilerGenerated]
	private void UsO9dOKpUrr(object object_19)
	{
		j2H9YtNBC2F();
	}

	[CompilerGenerated]
	private bool X2J9dq8HwWv(object object_19)
	{
		return IsEtabsConnected;
	}

	[CompilerGenerated]
	private void hhi9dg3tgSE(object object_19)
	{
		gKg9YkqgrFy(null);
	}

	[CompilerGenerated]
	private void SOV9daA2QyN(object object_19)
	{
		jgP9Ya3hnMk();
	}

	[CompilerGenerated]
	private void beT9dK8Nno0(object object_19)
	{
		NhY9YKKnMf6();
	}

	[CompilerGenerated]
	private void luv9dENQlfX(object object_19)
	{
		gmW9YEq1072();
	}

	[CompilerGenerated]
	private void Khr9d4NR2P9(object object_19)
	{
		Go69dCkXUE5();
	}

	[CompilerGenerated]
	private void e3J9doDHV2G(object object_19)
	{
		Fys9diNpcEH();
	}

	[CompilerGenerated]
	private void GXj9dkh0EI6(object object_19)
	{
		lan9YFx82TL();
	}

	[CompilerGenerated]
	private void E3R9dAN3p0N(object object_19)
	{
		gDp9YYJ2Ysy();
	}

	[CompilerGenerated]
	private void g699dF7a9Iy(object object_19)
	{
		a0v9Y5v7php();
	}

	[CompilerGenerated]
	private void anH9dYc1Dpj(object object_19)
	{
		WtJ9YuUwEL8();
	}

	[CompilerGenerated]
	private void psw9ddCinih(object object_19)
	{
		gW79Y1huYCN();
	}

	[CompilerGenerated]
	private void ylq9dpGMoks(object object_19)
	{
		xcg9YDfHdGD();
	}

	[CompilerGenerated]
	private void dZL9dtGPjyy(object object_19)
	{
		YJl9Ybw0Bba();
	}

	[CompilerGenerated]
	private void lx89dz9dd59(object object_19)
	{
		m149dlayNEJ();
	}

	[CompilerGenerated]
	private void AFJ9pVWPlVc(object object_19)
	{
		rhX9djxepDX();
	}

	[CompilerGenerated]
	private bool kED9pn1c6oJ(EtabsColumnReaction etabsColumnReaction_0)
	{
		if (!(etabsColumnReaction_0.UniqueName == ((FoundationCheckResult)nrv9p2VcAvQ).EtabsUniqueName))
		{
			return false;
		}
		return etabsColumnReaction_0.Combo == ((FoundationCheckResult)nrv9p2VcAvQ).Combo;
	}

	[CompilerGenerated]
	private bool zrA9psk6JX7(EtabsColumnReaction etabsColumnReaction_0)
	{
		if (etabsColumnReaction_0.UniqueName == ((FoundationCheckResult)nrv9p2VcAvQ).EtabsUniqueName)
		{
			return etabsColumnReaction_0.Combo == ((FoundationCheckResult)nrv9p2VcAvQ).Combo;
		}
		return false;
	}

	internal static bool ogQQn96LngG0LMCe8MDC()
	{
		return II5m5w6LVXeJemSehrPM == null;
	}
}
