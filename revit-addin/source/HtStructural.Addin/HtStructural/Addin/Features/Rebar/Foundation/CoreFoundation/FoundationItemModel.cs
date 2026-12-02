using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Foundation.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationItemModel : ObservableObject
{
	[CompilerGenerated]
	private FoundationType o2in23xFx4s;

	[CompilerGenerated]
	private Element EhCn2Z5Aflx;

	private string Ylhn2PM2IEN;

	private double mcMn2RcoxZf;

	private double C5ln2Johg6F;

	private double FMmn2DedMgZ;

	[CompilerGenerated]
	private double Uv3n2bj9ip4 = 50.0;

	[CompilerGenerated]
	private double Kn4n2vJQxQa = 100.0;

	[CompilerGenerated]
	private double ylDn2BrPZuc = 50.0;

	[CompilerGenerated]
	private List<FoundationRebarSetting> kDkn2GXlqnN = new List<FoundationRebarSetting>();

	[CompilerGenerated]
	private List<FoundationRebarSetting> gnnn2hsI5d2 = new List<FoundationRebarSetting>();

	[CompilerGenerated]
	private List<FoundationReinforceZone> b1sn2wffJF1 = new List<FoundationReinforceZone>();

	[CompilerGenerated]
	private List<FoundationRebarSetting> M88n2Qa8Djm = new List<FoundationRebarSetting>();

	[CompilerGenerated]
	private List<FoundationRebarSetting> Xxin26bGWZF = new List<FoundationRebarSetting>();

	[CompilerGenerated]
	private List<FoundationChairSetting> EDsn2rJnV7C = new List<FoundationChairSetting>();

	[CompilerGenerated]
	private List<FoundationMeshLayerSetting> z29n2Xj0SkP = new List<FoundationMeshLayerSetting>();

	[CompilerGenerated]
	private bool SOcn206udWb;

	private bool vbvn22gaPfH;

	private bool RXvn2fwMCrF;

	[CompilerGenerated]
	private XYZ tG5n2IpUxxr;

	[CompilerGenerated]
	private XYZ y30n2yRKQCY;

	[CompilerGenerated]
	private XYZ Fc7n2ShVBuh = XYZ.BasisX;

	[CompilerGenerated]
	private XYZ K9vn2WfJNZ2 = XYZ.BasisY;

	[CompilerGenerated]
	private bool cZin28XSFPC;

	[CompilerGenerated]
	private int BApn25kQgGG = -1;

	[CompilerGenerated]
	private bool S1nn2uHoMFG;

	[CompilerGenerated]
	private List<FoundationSolidInfo> IsHn21jvBTX = new List<FoundationSolidInfo>();

	[CompilerGenerated]
	private int XEbn27veRSt = -1;

	[CompilerGenerated]
	private List<FoundationSolidInfo> dlGn2Ol5jqg = new List<FoundationSolidInfo>();

	[CompilerGenerated]
	private int lX2n2qh2tQi = -1;

	[CompilerGenerated]
	private XYZ WT9n2g8cOSN;

	[CompilerGenerated]
	private XYZ Gi4n2aDv9lc;

	[CompilerGenerated]
	private List<(double, double)> l8In2KYr972 = new List<(double, double)>();

	private string V68n2EZnPQs;

	[CompilerGenerated]
	private double V8Un24JtCHC;

	[CompilerGenerated]
	private double es0n2onohmQ;

	[CompilerGenerated]
	private double KqSn2kG7WCU = 800.0;

	[CompilerGenerated]
	private double hn2n2A00AZL = 800.0;

	[CompilerGenerated]
	private int CWFn2FQYewE = 1;

	[CompilerGenerated]
	private int AUcn2YA8SqK = -1;

	[CompilerGenerated]
	private bool PZTn2dEorpU = true;

	[CompilerGenerated]
	private bool jR1n2prAaNm = true;

	[CompilerGenerated]
	private double maYn2tNxX85 = 100.0;

	[CompilerGenerated]
	private double Qpmn2zhaNtY = -0.85;

	[CompilerGenerated]
	private double AldnfVTRIyJ;

	[CompilerGenerated]
	private string eLonfni70PA = "D18";

	[CompilerGenerated]
	private int wIjnfsJguhJ = 3;

	[CompilerGenerated]
	private int qBenfHGB0Be = 2;

	[CompilerGenerated]
	private string xntnfUQ0jrm = "D8";

	[CompilerGenerated]
	private double PM0nfL2Mb4n = 200.0;

	[CompilerGenerated]
	private List<FoundationPileInfo> J3wnfCAXE8b = new List<FoundationPileInfo>();

	[CompilerGenerated]
	private List<FoundationColumnNeck> AJ4nfiRKDoj = new List<FoundationColumnNeck>();

	[CompilerGenerated]
	private List<FoundationBeamCrossing> CKFnfeamCHA = new List<FoundationBeamCrossing>();

	[CompilerGenerated]
	private List<FoundationGridLine> aOxnflrpmSK = new List<FoundationGridLine>();

	[CompilerGenerated]
	private FoundationStepRegion NfxnfMmey5h;

	private string n8Ynf9XBI0p;

	private string YeTnfxm10a6;

	private string Rttnfm3HJRT;

	private string CsEnfjAPj4e;

	private string wOhnfNccGw0;

	private string YaInfcDltGA;

	private string u7RnfTZtEtc;

	private string KMnnf33O2JD;

	[CompilerGenerated]
	private bool ov7nfZR54n6;

	[CompilerGenerated]
	private List<(double, double)> UGlnfPBr0Cm = new List<(double, double)>();

	[CompilerGenerated]
	private List<List<(double, double)>> JUNnfRphPbW = new List<List<(double, double)>>();

	[CompilerGenerated]
	private FoundationItemModel oRTnfJgVxjk;

	[CompilerGenerated]
	private List<(double, double)> b0UnfD0lHbw = new List<(double, double)>();

	[CompilerGenerated]
	private List<List<(double, double)>> MqxnfbySklS = new List<List<(double, double)>>();

	[CompilerGenerated]
	private bool zeQnfvlAhPX;

	[CompilerGenerated]
	private double BjDnfBWtQIp = 1300.0;

	[CompilerGenerated]
	private double CR9nfG2v6N4 = 1500.0;

	[CompilerGenerated]
	private double u9WnfhsB54B = 1500.0;

	[CompilerGenerated]
	private double lJAnfwBFXvy = 700.0;

	[CompilerGenerated]
	private double usenfQdC1sn = 700.0;

	[CompilerGenerated]
	private double kfenf6WJtaV = 5600.0;

	[CompilerGenerated]
	private double ouVnfr9YGWx = 1500.0;

	[CompilerGenerated]
	private double S8unfXR4q4D = 1500.0;

	[CompilerGenerated]
	private double okbnf0cWrbK = 700.0;

	[CompilerGenerated]
	private double RWunf26bFVc = 700.0;

	[CompilerGenerated]
	private double BOTnffyXdNn = 5600.0;

	internal static object e6scMbhFg6jybCmBs7uU;

	public FoundationType Type
	{
		[CompilerGenerated]
		get
		{
			return o2in23xFx4s;
		}
		[CompilerGenerated]
		set
		{
			o2in23xFx4s = value;
		}
	}

	public bool IsMongCoc => Type == FoundationType.MongCoc;

	public Element FoundationElement
	{
		[CompilerGenerated]
		get
		{
			return EhCn2Z5Aflx;
		}
		[CompilerGenerated]
		set
		{
			EhCn2Z5Aflx = value;
		}
	}

	public ElementId ElementId
	{
		get
		{
			Element foundationElement = FoundationElement;
			object obj;
			if (foundationElement != null)
			{
				obj = foundationElement.Id;
				if (obj != null)
				{
					goto IL_001d;
				}
			}
			else
			{
				obj = null;
			}
			obj = ElementId.InvalidElementId;
			goto IL_001d;
			IL_001d:
			return (ElementId)obj;
		}
	}

	public string Mark
	{
		get
		{
			return Ylhn2PM2IEN;
		}
		set
		{
			Ylhn2PM2IEN = value;
			OnPropertyChanged("Mark");
		}
	}

	public double Length
	{
		get
		{
			return mcMn2RcoxZf;
		}
		set
		{
			mcMn2RcoxZf = value;
			OnPropertyChanged("Length");
		}
	}

	public double Width
	{
		get
		{
			return C5ln2Johg6F;
		}
		set
		{
			C5ln2Johg6F = value;
			OnPropertyChanged("Width");
		}
	}

	public double Thickness
	{
		get
		{
			return FMmn2DedMgZ;
		}
		set
		{
			FMmn2DedMgZ = value;
			OnPropertyChanged("Thickness");
		}
	}

	public double CoverTop
	{
		[CompilerGenerated]
		get
		{
			return Uv3n2bj9ip4;
		}
		[CompilerGenerated]
		set
		{
			Uv3n2bj9ip4 = value;
		}
	}

	public double CoverBottom
	{
		[CompilerGenerated]
		get
		{
			return Kn4n2vJQxQa;
		}
		[CompilerGenerated]
		set
		{
			Kn4n2vJQxQa = value;
		}
	}

	public double CoverSide
	{
		[CompilerGenerated]
		get
		{
			return ylDn2BrPZuc;
		}
		[CompilerGenerated]
		set
		{
			ylDn2BrPZuc = value;
		}
	}

	public List<FoundationRebarSetting> TopRebarSettings
	{
		[CompilerGenerated]
		get
		{
			return kDkn2GXlqnN;
		}
		[CompilerGenerated]
		set
		{
			kDkn2GXlqnN = value;
		}
	}

	public List<FoundationRebarSetting> BottomRebarSettings
	{
		[CompilerGenerated]
		get
		{
			return gnnn2hsI5d2;
		}
		[CompilerGenerated]
		set
		{
			gnnn2hsI5d2 = value;
		}
	}

	public List<FoundationReinforceZone> BottomReinforceSettings
	{
		[CompilerGenerated]
		get
		{
			return b1sn2wffJF1;
		}
		[CompilerGenerated]
		set
		{
			b1sn2wffJF1 = value;
		}
	}

	public List<FoundationRebarSetting> SideVerticalRebarSettings
	{
		[CompilerGenerated]
		get
		{
			return M88n2Qa8Djm;
		}
		[CompilerGenerated]
		set
		{
			M88n2Qa8Djm = value;
		}
	}

	public List<FoundationRebarSetting> SideHorizontalRebarSettings
	{
		[CompilerGenerated]
		get
		{
			return Xxin26bGWZF;
		}
		[CompilerGenerated]
		set
		{
			Xxin26bGWZF = value;
		}
	}

	public List<FoundationChairSetting> ConstructionRebarSettings
	{
		[CompilerGenerated]
		get
		{
			return EDsn2rJnV7C;
		}
		[CompilerGenerated]
		set
		{
			EDsn2rJnV7C = value;
		}
	}

	public List<FoundationMeshLayerSetting> OtherConstructionRebarSettings
	{
		[CompilerGenerated]
		get
		{
			return z29n2Xj0SkP;
		}
		[CompilerGenerated]
		set
		{
			z29n2Xj0SkP = value;
		}
	}

	public bool HasSettings
	{
		[CompilerGenerated]
		get
		{
			return SOcn206udWb;
		}
		[CompilerGenerated]
		set
		{
			SOcn206udWb = value;
		}
	}

	public bool IsTopSwap
	{
		get
		{
			return vbvn22gaPfH;
		}
		set
		{
			vbvn22gaPfH = value;
			OnPropertyChanged("IsTopSwap");
		}
	}

	public bool IsBottomSwap
	{
		get
		{
			return RXvn2fwMCrF;
		}
		set
		{
			RXvn2fwMCrF = value;
			OnPropertyChanged("IsBottomSwap");
		}
	}

	public XYZ BasePoint
	{
		[CompilerGenerated]
		get
		{
			return tG5n2IpUxxr;
		}
		[CompilerGenerated]
		set
		{
			tG5n2IpUxxr = value;
		}
	}

	public XYZ TopPoint
	{
		[CompilerGenerated]
		get
		{
			return y30n2yRKQCY;
		}
		[CompilerGenerated]
		set
		{
			y30n2yRKQCY = value;
		}
	}

	public XYZ DirectionX
	{
		[CompilerGenerated]
		get
		{
			return Fc7n2ShVBuh;
		}
		[CompilerGenerated]
		set
		{
			Fc7n2ShVBuh = value;
		}
	}

	public XYZ DirectionY
	{
		[CompilerGenerated]
		get
		{
			return K9vn2WfJNZ2;
		}
		[CompilerGenerated]
		set
		{
			K9vn2WfJNZ2 = value;
		}
	}

	public bool HasCustomDirection
	{
		[CompilerGenerated]
		get
		{
			return cZin28XSFPC;
		}
		[CompilerGenerated]
		set
		{
			cZin28XSFPC = value;
		}
	}

	public int SelectedEdgeIndex
	{
		[CompilerGenerated]
		get
		{
			return BApn25kQgGG;
		}
		[CompilerGenerated]
		set
		{
			BApn25kQgGG = value;
		}
	}

	public bool IsPerpendicular
	{
		[CompilerGenerated]
		get
		{
			return S1nn2uHoMFG;
		}
		[CompilerGenerated]
		set
		{
			S1nn2uHoMFG = value;
		}
	}

	public List<FoundationSolidInfo> SolidCandidates
	{
		[CompilerGenerated]
		get
		{
			return IsHn21jvBTX;
		}
		[CompilerGenerated]
		set
		{
			IsHn21jvBTX = value;
		}
	}

	public int SelectedSolidIndex
	{
		[CompilerGenerated]
		get
		{
			return XEbn27veRSt;
		}
		[CompilerGenerated]
		set
		{
			XEbn27veRSt = value;
		}
	}

	public List<FoundationSolidInfo> CoreSolidCandidates
	{
		[CompilerGenerated]
		get
		{
			return dlGn2Ol5jqg;
		}
		[CompilerGenerated]
		set
		{
			dlGn2Ol5jqg = value;
		}
	}

	public int SelectedCoreSolidIndex
	{
		[CompilerGenerated]
		get
		{
			return lX2n2qh2tQi;
		}
		[CompilerGenerated]
		set
		{
			lX2n2qh2tQi = value;
		}
	}

	public XYZ CoreBasePoint
	{
		[CompilerGenerated]
		get
		{
			return WT9n2g8cOSN;
		}
		[CompilerGenerated]
		set
		{
			WT9n2g8cOSN = value;
		}
	}

	public XYZ CoreTopPoint
	{
		[CompilerGenerated]
		get
		{
			return Gi4n2aDv9lc;
		}
		[CompilerGenerated]
		set
		{
			Gi4n2aDv9lc = value;
		}
	}

	public List<(double X, double Y)> CoreBoundaryVertices
	{
		[CompilerGenerated]
		get
		{
			return l8In2KYr972;
		}
		[CompilerGenerated]
		set
		{
			l8In2KYr972 = value;
		}
	}

	public string CoreDetectionInfo
	{
		get
		{
			return V68n2EZnPQs;
		}
		set
		{
			V68n2EZnPQs = value;
			OnPropertyChanged("CoreDetectionInfo");
		}
	}

	public bool HasCoreUpstand
	{
		get
		{
			if (CoreBoundaryVertices == null || CoreBoundaryVertices.Count < 3 || CoreBasePoint == null || CoreTopPoint == null)
			{
				return false;
			}
			return CoreTopPoint.Z > TopPoint.Z + 1E-06;
		}
	}

	public double CoreTopElevationMm
	{
		get
		{
			if (CoreTopPoint == null || BasePoint == null)
			{
				return 0.0;
			}
			return (CoreTopPoint.Z - BasePoint.Z).swCnd3aqcXu();
		}
	}

	public double CoreRiseHeightMm
	{
		get
		{
			if (CoreTopPoint == null || TopPoint == null)
			{
				return 0.0;
			}
			return Math.Max(0.0, (CoreTopPoint.Z - TopPoint.Z).swCnd3aqcXu());
		}
	}

	public double SectionCutU
	{
		[CompilerGenerated]
		get
		{
			return V8Un24JtCHC;
		}
		[CompilerGenerated]
		set
		{
			V8Un24JtCHC = value;
		}
	}

	public double SectionCutV
	{
		[CompilerGenerated]
		get
		{
			return es0n2onohmQ;
		}
		[CompilerGenerated]
		set
		{
			es0n2onohmQ = value;
		}
	}

	public double SectionFarClipX
	{
		[CompilerGenerated]
		get
		{
			return KqSn2kG7WCU;
		}
		[CompilerGenerated]
		set
		{
			KqSn2kG7WCU = value;
		}
	}

	public double SectionFarClipY
	{
		[CompilerGenerated]
		get
		{
			return hn2n2A00AZL;
		}
		[CompilerGenerated]
		set
		{
			hn2n2A00AZL = value;
		}
	}

	public int SectionLookSignX
	{
		[CompilerGenerated]
		get
		{
			return CWFn2FQYewE;
		}
		[CompilerGenerated]
		set
		{
			CWFn2FQYewE = value;
		}
	}

	public int SectionLookSignY
	{
		[CompilerGenerated]
		get
		{
			return AUcn2YA8SqK;
		}
		[CompilerGenerated]
		set
		{
			AUcn2YA8SqK = value;
		}
	}

	public bool ShowSectionCutX
	{
		[CompilerGenerated]
		get
		{
			return PZTn2dEorpU;
		}
		[CompilerGenerated]
		set
		{
			PZTn2dEorpU = value;
		}
	}

	public bool ShowSectionCutY
	{
		[CompilerGenerated]
		get
		{
			return jR1n2prAaNm;
		}
		[CompilerGenerated]
		set
		{
			jR1n2prAaNm = value;
		}
	}

	public double LeanConcreteThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return maYn2tNxX85;
		}
		[CompilerGenerated]
		set
		{
			maYn2tNxX85 = value;
		}
	}

	public double TopElevationMeters
	{
		[CompilerGenerated]
		get
		{
			return Qpmn2zhaNtY;
		}
		[CompilerGenerated]
		set
		{
			Qpmn2zhaNtY = value;
		}
	}

	public double GroundElevationMeters
	{
		[CompilerGenerated]
		get
		{
			return AldnfVTRIyJ;
		}
		[CompilerGenerated]
		set
		{
			AldnfVTRIyJ = value;
		}
	}

	public string ColumnDowelDiameter
	{
		[CompilerGenerated]
		get
		{
			return eLonfni70PA;
		}
		[CompilerGenerated]
		set
		{
			eLonfni70PA = value;
		}
	}

	public int ColumnDowelCountX
	{
		[CompilerGenerated]
		get
		{
			return wIjnfsJguhJ;
		}
		[CompilerGenerated]
		set
		{
			wIjnfsJguhJ = value;
		}
	}

	public int ColumnDowelCountY
	{
		[CompilerGenerated]
		get
		{
			return qBenfHGB0Be;
		}
		[CompilerGenerated]
		set
		{
			qBenfHGB0Be = value;
		}
	}

	public string ColumnStirrupDiameter
	{
		[CompilerGenerated]
		get
		{
			return xntnfUQ0jrm;
		}
		[CompilerGenerated]
		set
		{
			xntnfUQ0jrm = value;
		}
	}

	public double ColumnStirrupSpacing
	{
		[CompilerGenerated]
		get
		{
			return PM0nfL2Mb4n;
		}
		[CompilerGenerated]
		set
		{
			PM0nfL2Mb4n = value;
		}
	}

	public List<FoundationPileInfo> DetectedPiles
	{
		[CompilerGenerated]
		get
		{
			return J3wnfCAXE8b;
		}
		[CompilerGenerated]
		set
		{
			J3wnfCAXE8b = value;
		}
	}

	public List<FoundationColumnNeck> DetectedColumns
	{
		[CompilerGenerated]
		get
		{
			return AJ4nfiRKDoj;
		}
		[CompilerGenerated]
		set
		{
			AJ4nfiRKDoj = value;
		}
	}

	public List<FoundationBeamCrossing> DetectedBeams
	{
		[CompilerGenerated]
		get
		{
			return CKFnfeamCHA;
		}
		[CompilerGenerated]
		set
		{
			CKFnfeamCHA = value;
		}
	}

	public List<FoundationGridLine> DetectedGrids
	{
		[CompilerGenerated]
		get
		{
			return aOxnflrpmSK;
		}
		[CompilerGenerated]
		set
		{
			aOxnflrpmSK = value;
		}
	}

	public FoundationStepRegion DetectedLeanConcrete
	{
		[CompilerGenerated]
		get
		{
			return NfxnfMmey5h;
		}
		[CompilerGenerated]
		set
		{
			NfxnfMmey5h = value;
		}
	}

	public string DetectionInfo
	{
		get
		{
			return n8Ynf9XBI0p;
		}
		set
		{
			n8Ynf9XBI0p = value;
			OnPropertyChanged("DetectionInfo");
		}
	}

	public string TopRebarInfo
	{
		get
		{
			return YeTnfxm10a6;
		}
		set
		{
			YeTnfxm10a6 = value;
			OnPropertyChanged("TopRebarInfo");
		}
	}

	public string BottomRebarInfo
	{
		get
		{
			return Rttnfm3HJRT;
		}
		set
		{
			Rttnfm3HJRT = value;
			OnPropertyChanged("BottomRebarInfo");
		}
	}

	public string ReinforceInfo
	{
		get
		{
			return CsEnfjAPj4e;
		}
		set
		{
			CsEnfjAPj4e = value;
			OnPropertyChanged("ReinforceInfo");
		}
	}

	public string SideVerticalInfo
	{
		get
		{
			return wOhnfNccGw0;
		}
		set
		{
			wOhnfNccGw0 = value;
			OnPropertyChanged("SideVerticalInfo");
		}
	}

	public string SideHorizontalInfo
	{
		get
		{
			return YaInfcDltGA;
		}
		set
		{
			YaInfcDltGA = value;
			OnPropertyChanged("SideHorizontalInfo");
		}
	}

	public string ConstructionInfo
	{
		get
		{
			return u7RnfTZtEtc;
		}
		set
		{
			u7RnfTZtEtc = value;
			OnPropertyChanged("ConstructionInfo");
		}
	}

	public string OtherConstructionInfo
	{
		get
		{
			return KMnnf33O2JD;
		}
		set
		{
			KMnnf33O2JD = value;
			OnPropertyChanged("OtherConstructionInfo");
		}
	}

	public bool SectionCutsInitialized
	{
		[CompilerGenerated]
		get
		{
			return ov7nfZR54n6;
		}
		[CompilerGenerated]
		set
		{
			ov7nfZR54n6 = value;
		}
	}

	public List<(double X, double Y)> BoundaryVertices
	{
		[CompilerGenerated]
		get
		{
			return UGlnfPBr0Cm;
		}
		[CompilerGenerated]
		set
		{
			UGlnfPBr0Cm = value;
		}
	}

	public List<List<(double X, double Y)>> BoundaryHoles
	{
		[CompilerGenerated]
		get
		{
			return JUNnfRphPbW;
		}
		[CompilerGenerated]
		set
		{
			JUNnfRphPbW = value;
		}
	}

	public FoundationItemModel CompositeInnerFoundation
	{
		[CompilerGenerated]
		get
		{
			return oRTnfJgVxjk;
		}
		[CompilerGenerated]
		set
		{
			oRTnfJgVxjk = value;
		}
	}

	public Element CoreFoundationElement => CompositeInnerFoundation?.FoundationElement;

	public List<(double X, double Y)> CompositeInnerBoundaryVertices
	{
		[CompilerGenerated]
		get
		{
			return b0UnfD0lHbw;
		}
		[CompilerGenerated]
		set
		{
			b0UnfD0lHbw = value;
		}
	}

	public List<List<(double X, double Y)>> CompositeInnerBoundaryHoles
	{
		[CompilerGenerated]
		get
		{
			return MqxnfbySklS;
		}
		[CompilerGenerated]
		set
		{
			MqxnfbySklS = value;
		}
	}

	public bool HasCompositeCoreStep
	{
		get
		{
			if (CompositeInnerFoundation == null)
			{
				return false;
			}
			return CompositeInnerBoundaryVertices.Count >= 3;
		}
	}

	public bool HasCoreStep
	{
		get
		{
			if (HasCoreUpstand)
			{
				return true;
			}
			return HasCompositeCoreStep;
		}
	}

	public bool HasSlopedChamferBottom
	{
		[CompilerGenerated]
		get
		{
			return zeQnfvlAhPX;
		}
		[CompilerGenerated]
		set
		{
			zeQnfvlAhPX = value;
		}
	}

	public double WingThickness
	{
		[CompilerGenerated]
		get
		{
			return BjDnfBWtQIp;
		}
		[CompilerGenerated]
		set
		{
			BjDnfBWtQIp = value;
		}
	}

	public double WingLeftLengthX
	{
		[CompilerGenerated]
		get
		{
			return CR9nfG2v6N4;
		}
		[CompilerGenerated]
		set
		{
			CR9nfG2v6N4 = value;
		}
	}

	public double WingRightLengthX
	{
		[CompilerGenerated]
		get
		{
			return u9WnfhsB54B;
		}
		[CompilerGenerated]
		set
		{
			u9WnfhsB54B = value;
		}
	}

	public double ChamferRunLeftX
	{
		[CompilerGenerated]
		get
		{
			return lJAnfwBFXvy;
		}
		[CompilerGenerated]
		set
		{
			lJAnfwBFXvy = value;
		}
	}

	public double ChamferRunRightX
	{
		[CompilerGenerated]
		get
		{
			return usenfQdC1sn;
		}
		[CompilerGenerated]
		set
		{
			usenfQdC1sn = value;
		}
	}

	public double DeepBottomLengthX
	{
		[CompilerGenerated]
		get
		{
			return kfenf6WJtaV;
		}
		[CompilerGenerated]
		set
		{
			kfenf6WJtaV = value;
		}
	}

	public double WingBottomLengthY
	{
		[CompilerGenerated]
		get
		{
			return ouVnfr9YGWx;
		}
		[CompilerGenerated]
		set
		{
			ouVnfr9YGWx = value;
		}
	}

	public double WingTopLengthY
	{
		[CompilerGenerated]
		get
		{
			return S8unfXR4q4D;
		}
		[CompilerGenerated]
		set
		{
			S8unfXR4q4D = value;
		}
	}

	public double ChamferRunBottomY
	{
		[CompilerGenerated]
		get
		{
			return okbnf0cWrbK;
		}
		[CompilerGenerated]
		set
		{
			okbnf0cWrbK = value;
		}
	}

	public double ChamferRunTopY
	{
		[CompilerGenerated]
		get
		{
			return RWunf26bFVc;
		}
		[CompilerGenerated]
		set
		{
			RWunf26bFVc = value;
		}
	}

	public double DeepBottomLengthY
	{
		[CompilerGenerated]
		get
		{
			return BOTnffyXdNn;
		}
		[CompilerGenerated]
		set
		{
			BOTnffyXdNn = value;
		}
	}

	public string DisplayName => $"{Mark} ({Length:F0}x{Width:F0}x{Thickness:F0})";

	public void bTPn2xl2cEV(int int_6)
	{
		if (BoundaryVertices == null || BoundaryVertices.Count < 2 || int_6 < 0)
		{
			return;
		}
		if (!HasCustomDirection || SelectedEdgeIndex != int_6)
		{
			IsPerpendicular = false;
		}
		else
		{
			IsPerpendicular = !IsPerpendicular;
		}
		int index = (int_6 + 1) % BoundaryVertices.Count;
		(double, double) tuple = BoundaryVertices[int_6];
		(double X, double Y) tuple2 = BoundaryVertices[index];
		double num = tuple2.X - tuple.Item1;
		double num2 = tuple2.Y - tuple.Item2;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (!(num3 >= 1.0))
		{
			return;
		}
		double num4 = num / num3;
		double num5 = num2 / num3;
		if (!(num4 >= -0.0001) || (Math.Abs(num4) <= 0.0001 && num5 < -0.0001))
		{
			num4 = 0.0 - num4;
			num5 = 0.0 - num5;
		}
		if (!IsPerpendicular)
		{
			DirectionX = new XYZ(num4, num5, 0.0);
			DirectionY = new XYZ(0.0 - num5, num4, 0.0);
		}
		else
		{
			double num6 = 0.0 - num5;
			double num7 = num4;
			if (!(num6 >= -0.0001) || (Math.Abs(num6) <= 0.0001 && num7 < -0.0001))
			{
				num6 = 0.0 - num6;
				num7 = 0.0 - num7;
			}
			DirectionX = new XYZ(num6, num7, 0.0);
			DirectionY = new XYZ(0.0 - num7, num6, 0.0);
		}
		HasCustomDirection = true;
		SelectedEdgeIndex = int_6;
	}

	public void Khjn2mK0Qob()
	{
		DirectionX = XYZ.BasisX;
		DirectionY = XYZ.BasisY;
		HasCustomDirection = false;
		SelectedEdgeIndex = -1;
	}

	public List<FoundationColumnNeck> pFan2jjsKRU(bool bool_8)
	{
		if (DetectedColumns == null || DetectedColumns.Count == 0)
		{
			return new List<FoundationColumnNeck>();
		}
		return ((!bool_8) ? DetectedColumns.Where((FoundationColumnNeck c) => c != null) : DetectedColumns.Where((FoundationColumnNeck c) => c != null && !c.IsWall)).OrderBy((FoundationColumnNeck c) => c.IsWall ? 1 : 0).ToList();
	}

	public void KZkn2NolGNf(bool bool_8 = false)
	{
		FoundationColumnNeck foundationColumnNeck2 = pFan2jjsKRU(bool_8).FirstOrDefault();
		if (foundationColumnNeck2 != null)
		{
			ColumnDowelDiameter = $"D{foundationColumnNeck2.MainBarDiaMm:F0}";
			ColumnDowelCountX = foundationColumnNeck2.BarsAlongX;
			ColumnDowelCountY = foundationColumnNeck2.BarsAlongY;
			ColumnStirrupDiameter = $"D{foundationColumnNeck2.StirrupDiaMm:F0}";
			ColumnStirrupSpacing = foundationColumnNeck2.StirrupSpacingMm;
		}
	}

	public void nrin2cslol9(bool bool_8 = false)
	{
		double num = ((Length <= 100.0) ? 1000.0 : Length);
		double num2 = ((Width <= 100.0) ? 1000.0 : Width);
		List<FoundationColumnNeck> list = pFan2jjsKRU(bool_8);
		if (CoreBoundaryVertices == null || CoreBoundaryVertices.Count < 3)
		{
			if (list.Count <= 0)
			{
				if (BoundaryVertices == null || BoundaryVertices.Count < 3)
				{
					SectionCutU = Math.Round(num * 0.5, 0);
					SectionCutV = Math.Round(num2 * 0.5, 0);
				}
				else
				{
					double num3 = BoundaryVertices.Min(((double X, double Y) p) => p.X);
					double num4 = BoundaryVertices.Max(((double X, double Y) p) => p.X);
					double num5 = BoundaryVertices.Min(((double X, double Y) p) => p.Y);
					double num6 = BoundaryVertices.Max(((double X, double Y) p) => p.Y);
					SectionCutU = Math.Max(50.0, Math.Min(num - 50.0, Math.Round((num3 + num4) * 0.5, 0)));
					SectionCutV = Math.Max(50.0, Math.Min(num2 - 50.0, Math.Round((num5 + num6) * 0.5, 0)));
				}
			}
			else
			{
				FoundationColumnNeck foundationColumnNeck2 = list[0];
				SectionCutU = Math.Max(50.0, Math.Min(num - 50.0, Math.Round(foundationColumnNeck2.CenterXMm, 0)));
				SectionCutV = Math.Max(50.0, Math.Min(num2 - 50.0, Math.Round(foundationColumnNeck2.CenterYMm, 0)));
			}
		}
		else
		{
			double value = CoreBoundaryVertices.Average(((double X, double Y) p) => p.X);
			double value2 = CoreBoundaryVertices.Average(((double X, double Y) p) => p.Y);
			SectionCutU = Math.Max(50.0, Math.Min(num - 50.0, Math.Round(value, 0)));
			SectionCutV = Math.Max(50.0, Math.Min(num2 - 50.0, Math.Round(value2, 0)));
		}
		SectionFarClipX = Math.Max(300.0, Math.Round(num2 * 0.55, 0));
		SectionFarClipY = Math.Max(300.0, Math.Round(num * 0.55, 0));
		SectionLookSignX = 1;
		SectionLookSignY = -1;
		SectionCutsInitialized = true;
	}

	public void Bp0n2TKL1pN()
	{
		if (BoundaryVertices == null || BoundaryVertices.Count < 3)
		{
			return;
		}
		int int_ = 0;
		double num = 0.0;
		for (int i = 0; i < BoundaryVertices.Count; i++)
		{
			int index = (i + 1) % BoundaryVertices.Count;
			(double, double) tuple = BoundaryVertices[i];
			(double X, double Y) tuple2 = BoundaryVertices[index];
			double num2 = tuple2.X - tuple.Item1;
			double num3 = tuple2.Y - tuple.Item2;
			double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
			if (!(num4 <= num))
			{
				num = num4;
				int_ = i;
			}
		}
		bTPn2xl2cEV(int_);
	}

	internal static bool hVKQxFhFaxn9OFmLFMKt()
	{
		return e6scMbhFg6jybCmBs7uU == null;
	}
}
