using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongDon;

public class MongDonFootingItem : ObservableObject
{
	private string WqbiDtt2SZ2 = "MĐ-1";

	private string XNkiDzlkTi7 = "MĐ-1 (1200x1200x500)";

	private int aa3ibVrLpyd = 8;

	[CompilerGenerated]
	private List<ElementId> IEyibni4Bm2 = new List<ElementId>();

	[CompilerGenerated]
	private List<MongDonColumnInfo> bHAibsag0ny = new List<MongDonColumnInfo>();

	private double uWtibHla2tL = 1200.0;

	private double AfZibU9EWRr = 1200.0;

	private bool JiAibLvVtDD;

	private double eTTibCSlRMi = 250.0;

	private double Uipibi028d4 = 250.0;

	private double jL6ibeFAPc6 = 220.0;

	private double t6MiblJ04tv = 220.0;

	private double AZiibMABk4D;

	private double Rxpib96X7A4;

	private double T6uibxOfllD = 50.0;

	[CompilerGenerated]
	private bool N2fibmZ1jCf;

	[CompilerGenerated]
	private double Yo6ibjGPqjW;

	[CompilerGenerated]
	private double ApNibNbMk8C;

	[CompilerGenerated]
	private double T5cibcR0GKK;

	[CompilerGenerated]
	private double QcLibTfaxtE;

	[CompilerGenerated]
	private bool ftmib3BeFua;

	[CompilerGenerated]
	private double Fa3ibZgWsXR;

	[CompilerGenerated]
	private double n6XibPehVET;

	private string BgAibRh99pq = "±0.000";

	private string mXAibJdYCpN = "-0.200";

	private string jWPibDNpor7 = "-1.000";

	private string nspibbDLaiU = "-1.500";

	private double gE9ibvfjEby = 550.0;

	private string a8ZibB5PrA3 = "GC-1";

	private string bPGibGIPoWm = "22x22";

	[CompilerGenerated]
	private string T9libhlg2ss = "";

	[CompilerGenerated]
	private string qjSibw7lLEy = "";

	[CompilerGenerated]
	private string eXDibQ7KE70 = "";

	[CompilerGenerated]
	private string wXvib6H1Tga = "";

	[CompilerGenerated]
	private bool HEKibrsx6vw;

	[CompilerGenerated]
	private bool bbqibXYlNVH;

	[CompilerGenerated]
	private double eepib0Caoqc;

	[CompilerGenerated]
	private double m79ib21c2PO;

	[CompilerGenerated]
	private double JxiibflU0Vi;

	[CompilerGenerated]
	private double QdXibIuPBj9;

	[CompilerGenerated]
	private double IaNibytniwm;

	[CompilerGenerated]
	private double LgtibSD8ylJ;

	[CompilerGenerated]
	private string v1libWsdXhc = "";

	[CompilerGenerated]
	private bool Aj8ib8ZTsyM;

	[CompilerGenerated]
	private double rDxib5Y1TOy;

	[CompilerGenerated]
	private double u40ibuIXMUY;

	[CompilerGenerated]
	private double r0Hib1VdAts;

	[CompilerGenerated]
	private double Avnib7hBb6N;

	[CompilerGenerated]
	private double OegibOWh9Lo;

	[CompilerGenerated]
	private double NPXibqmj7cP;

	[CompilerGenerated]
	private string VKSibgYxn1N = "";

	private double EXZibaEwoGu = 450.0;

	private double TyeibKGE1f9 = 900.0;

	private double Mx1ibEHfDK7 = 900.0;

	private double lvVib4rMSJD = 250.0;

	private double wLZiboy96p9 = 200.0;

	private double GAvibkYb8wc = 700.0;

	private double LoFibAVlR3y = 100.0;

	private double UqdibF4T3ri = 100.0;

	private double FIuibYFEVcd = 50.0;

	private string DiwibdCoGt7 = "A";

	private string UVyibpSN0LC = "1";

	private string hcbibto02dK = "Ø10";

	private double nuCibzkqNSl = 150.0;

	private double seQivVKlZJk = 150.0;

	private double fFLivndmXsP = 150.0;

	private double v42ivsSbXG3 = 150.0;

	private string i07ivHiLy6w = "Ø10";

	private double x5OivUa7Xhg = 150.0;

	private double FonivLO0FVF = 150.0;

	private int sHuivCuhtEP = 2;

	private int VcXivibmO8b = 2;

	private int SW2iveQSRB4 = 4;

	private string PetivlW05H4 = "Ø18";

	private double p8pivMfvxKK = 200.0;

	private bool VIaiv9MBUts = true;

	private double LJJivxRH6Uu = 40.0;

	private string px7ivmVqy6P = "Ø6";

	private double SyLivjUWMSE = 150.0;

	private static object OEYhVnQnNiWyEVo0yRXl;

	public string Mark
	{
		get
		{
			return WqbiDtt2SZ2;
		}
		set
		{
			WqbiDtt2SZ2 = value;
			OnPropertyChanged("Mark");
			OnPropertyChanged("DisplayName");
			OnPropertyChanged("PlanTitleText");
		}
	}

	public string TypeName
	{
		get
		{
			return XNkiDzlkTi7;
		}
		set
		{
			XNkiDzlkTi7 = value;
			OnPropertyChanged("TypeName");
			OnPropertyChanged("DisplayName");
		}
	}

	public int Count
	{
		get
		{
			return aa3ibVrLpyd;
		}
		set
		{
			aa3ibVrLpyd = Math.Max(1, value);
			OnPropertyChanged("Count");
			OnPropertyChanged("DisplayName");
			OnPropertyChanged("PlanTitleText");
		}
	}

	public List<ElementId> ElementIds
	{
		[CompilerGenerated]
		get
		{
			return IEyibni4Bm2;
		}
		[CompilerGenerated]
		set
		{
			IEyibni4Bm2 = value;
		}
	}

	public List<MongDonColumnInfo> Columns
	{
		[CompilerGenerated]
		get
		{
			return bHAibsag0ny;
		}
		[CompilerGenerated]
		set
		{
			bHAibsag0ny = value;
		}
	}

	public string DisplayName => $"{Mark} (SL={Count:00}) - {WidthB:F0}x{LengthL:F0}x{TotalFootingH:F0} [{EccentricityTypeLabel}]";

	public string PlanTitleText => $"CHI TIẾT MÓNG ĐƠN {Mark} (SL={Count:00})";

	public string FootingSizeSubtitle => $"({WidthB:F0} x {LengthL:F0})";

	public string EccentricityTypeLabel
	{
		get
		{
			string text = ((Columns == null || Columns.Count <= 1) ? "" : $"{Columns.Count} cột - ");
			bool flag = !(Math.Abs(ColOffsetXMm) <= 15.0) || (Columns != null && Columns.Any((MongDonColumnInfo c) => Math.Abs(c.OffsetXMm) > 15.0));
			bool flag2 = !(Math.Abs(ColOffsetYMm) <= 15.0) || (Columns != null && Columns.Any((MongDonColumnInfo c) => Math.Abs(c.OffsetYMm) > 15.0));
			if (flag & flag2)
			{
				return text + "Lệch góc";
			}
			if (!(flag | flag2))
			{
				return text + "Đúng tâm";
			}
			return text + "Lệch biên";
		}
	}

	public double WidthB
	{
		get
		{
			return uWtibHla2tL;
		}
		set
		{
			uWtibHla2tL = Math.Max(300.0, value);
			OnPropertyChanged("WidthB");
			OnPropertyChanged("DisplayName");
			OnPropertyChanged("FootingSizeSubtitle");
			OnPropertyChanged("EccentricityTypeLabel");
		}
	}

	public double LengthL
	{
		get
		{
			return AfZibU9EWRr;
		}
		set
		{
			AfZibU9EWRr = Math.Max(300.0, value);
			OnPropertyChanged("LengthL");
			OnPropertyChanged("DisplayName");
			OnPropertyChanged("FootingSizeSubtitle");
			OnPropertyChanged("EccentricityTypeLabel");
		}
	}

	public double BaseRectH1
	{
		get
		{
			return eTTibCSlRMi;
		}
		set
		{
			eTTibCSlRMi = Math.Max(100.0, value);
			ThNiDkBX9V8();
			OnPropertyChanged("BaseRectH1");
			OnPropertyChanged("TotalFootingH");
			OnPropertyChanged("DisplayName");
		}
	}

	public double ChamferH2
	{
		get
		{
			return Uipibi028d4;
		}
		set
		{
			Uipibi028d4 = Math.Max(0.0, value);
			ThNiDkBX9V8();
			OnPropertyChanged("ChamferH2");
			OnPropertyChanged("TotalFootingH");
			OnPropertyChanged("DisplayName");
		}
	}

	public double TotalFootingH => BaseRectH1 + ChamferH2;

	public double ColumnWidthBc
	{
		get
		{
			return jL6ibeFAPc6;
		}
		set
		{
			jL6ibeFAPc6 = Math.Max(100.0, value);
			OnPropertyChanged("ColumnWidthBc");
			OnPropertyChanged("EccentricityTypeLabel");
		}
	}

	public double ColumnLengthHc
	{
		get
		{
			return t6MiblJ04tv;
		}
		set
		{
			t6MiblJ04tv = Math.Max(100.0, value);
			OnPropertyChanged("ColumnLengthHc");
			OnPropertyChanged("EccentricityTypeLabel");
		}
	}

	public double ColOffsetXMm
	{
		get
		{
			return AZiibMABk4D;
		}
		set
		{
			AZiibMABk4D = Math.Round(value, 0);
			if (Columns != null && Columns.Count == 1)
			{
				Columns[0].OffsetXMm = AZiibMABk4D;
			}
			HasRealTopNeckBounds = false;
			HasRealGridOffsets = false;
			OnPropertyChanged("ColOffsetXMm");
			OnPropertyChanged("EccentricityTypeLabel");
			OnPropertyChanged("DisplayName");
		}
	}

	public double ColOffsetYMm
	{
		get
		{
			return Rxpib96X7A4;
		}
		set
		{
			Rxpib96X7A4 = Math.Round(value, 0);
			if (Columns != null && Columns.Count == 1)
			{
				Columns[0].OffsetYMm = Rxpib96X7A4;
			}
			HasRealTopNeckBounds = false;
			HasRealGridOffsets = false;
			OnPropertyChanged("ColOffsetYMm");
			OnPropertyChanged("EccentricityTypeLabel");
			OnPropertyChanged("DisplayName");
		}
	}

	public double NeckStepOffsetMm
	{
		get
		{
			return T6uibxOfllD;
		}
		set
		{
			T6uibxOfllD = Math.Max(0.0, value);
			HasRealTopNeckBounds = false;
			OnPropertyChanged("NeckStepOffsetMm");
		}
	}

	public bool HasRealTopNeckBounds
	{
		[CompilerGenerated]
		get
		{
			return N2fibmZ1jCf;
		}
		[CompilerGenerated]
		set
		{
			N2fibmZ1jCf = value;
		}
	}

	public double TopNeckMinXMm
	{
		[CompilerGenerated]
		get
		{
			return Yo6ibjGPqjW;
		}
		[CompilerGenerated]
		set
		{
			Yo6ibjGPqjW = value;
		}
	}

	public double TopNeckMaxXMm
	{
		[CompilerGenerated]
		get
		{
			return ApNibNbMk8C;
		}
		[CompilerGenerated]
		set
		{
			ApNibNbMk8C = value;
		}
	}

	public double TopNeckMinYMm
	{
		[CompilerGenerated]
		get
		{
			return T5cibcR0GKK;
		}
		[CompilerGenerated]
		set
		{
			T5cibcR0GKK = value;
		}
	}

	public double TopNeckMaxYMm
	{
		[CompilerGenerated]
		get
		{
			return QcLibTfaxtE;
		}
		[CompilerGenerated]
		set
		{
			QcLibTfaxtE = value;
		}
	}

	public bool HasRealGridOffsets
	{
		[CompilerGenerated]
		get
		{
			return ftmib3BeFua;
		}
		[CompilerGenerated]
		set
		{
			ftmib3BeFua = value;
		}
	}

	public double GridOffsetXMm
	{
		[CompilerGenerated]
		get
		{
			return Fa3ibZgWsXR;
		}
		[CompilerGenerated]
		set
		{
			Fa3ibZgWsXR = value;
		}
	}

	public double GridOffsetYMm
	{
		[CompilerGenerated]
		get
		{
			return n6XibPehVET;
		}
		[CompilerGenerated]
		set
		{
			n6XibPehVET = value;
		}
	}

	public string ElevationZeroText
	{
		get
		{
			return BgAibRh99pq;
		}
		set
		{
			string text = value ?? string.Empty;
			if (!(BgAibRh99pq == text))
			{
				BgAibRh99pq = text;
				G54iDEFxjyM();
				OnPropertyChanged("ElevationZeroText");
			}
		}
	}

	public string ElevationGroundText
	{
		get
		{
			return mXAibJdYCpN;
		}
		set
		{
			string text = value ?? string.Empty;
			if (!(mXAibJdYCpN == text))
			{
				mXAibJdYCpN = text;
				G54iDEFxjyM();
				OnPropertyChanged("ElevationGroundText");
			}
		}
	}

	public string ElevationNeckTopText
	{
		get
		{
			return jWPibDNpor7;
		}
		set
		{
			string text = value ?? string.Empty;
			if (!(jWPibDNpor7 == text))
			{
				jWPibDNpor7 = text;
				G54iDEFxjyM(bool_7: true);
				OnPropertyChanged("ElevationNeckTopText");
			}
		}
	}

	public string ElevationFootingBottomText
	{
		get
		{
			return nspibbDLaiU;
		}
		set
		{
			string text = value ?? string.Empty;
			if (!(nspibbDLaiU == text))
			{
				nspibbDLaiU = text;
				sLLiD47emto();
				OnPropertyChanged("ElevationFootingBottomText");
			}
		}
	}

	public double NeckHeightMm
	{
		get
		{
			return gE9ibvfjEby;
		}
		set
		{
			gE9ibvfjEby = Math.Max(0.0, Math.Min(4500.0, value));
			uGDiDo4UxCV();
			OnPropertyChanged("NeckHeightMm");
		}
	}

	public string GroundBeamName
	{
		get
		{
			return a8ZibB5PrA3;
		}
		set
		{
			a8ZibB5PrA3 = value ?? "GC-1";
			GroundBeamNameX = "";
			GroundBeamNameY = "";
			OnPropertyChanged("GroundBeamName");
		}
	}

	public string GroundBeamSizeText
	{
		get
		{
			return bPGibGIPoWm;
		}
		set
		{
			bPGibGIPoWm = value ?? "22x22";
			GroundBeamSizeTextX = "";
			GroundBeamSizeTextY = "";
			G54iDEFxjyM();
			OnPropertyChanged("GroundBeamSizeText");
		}
	}

	public string GroundBeamNameX
	{
		[CompilerGenerated]
		get
		{
			return T9libhlg2ss;
		}
		[CompilerGenerated]
		set
		{
			T9libhlg2ss = value;
		}
	}

	public string GroundBeamSizeTextX
	{
		[CompilerGenerated]
		get
		{
			return qjSibw7lLEy;
		}
		[CompilerGenerated]
		set
		{
			qjSibw7lLEy = value;
		}
	}

	public string GroundBeamNameY
	{
		[CompilerGenerated]
		get
		{
			return eXDibQ7KE70;
		}
		[CompilerGenerated]
		set
		{
			eXDibQ7KE70 = value;
		}
	}

	public string GroundBeamSizeTextY
	{
		[CompilerGenerated]
		get
		{
			return wXvib6H1Tga;
		}
		[CompilerGenerated]
		set
		{
			wXvib6H1Tga = value;
		}
	}

	public bool HasRealGroundBeamData
	{
		[CompilerGenerated]
		get
		{
			return HEKibrsx6vw;
		}
		[CompilerGenerated]
		set
		{
			HEKibrsx6vw = value;
		}
	}

	public bool HasBeamAlongX
	{
		[CompilerGenerated]
		get
		{
			return bbqibXYlNVH;
		}
		[CompilerGenerated]
		set
		{
			bbqibXYlNVH = value;
		}
	}

	public double BeamXWidthMm
	{
		[CompilerGenerated]
		get
		{
			return eepib0Caoqc;
		}
		[CompilerGenerated]
		set
		{
			eepib0Caoqc = value;
		}
	}

	public double BeamXHeightMm
	{
		[CompilerGenerated]
		get
		{
			return m79ib21c2PO;
		}
		[CompilerGenerated]
		set
		{
			m79ib21c2PO = value;
		}
	}

	public double BeamXBotOffsetFromFootTopMm
	{
		[CompilerGenerated]
		get
		{
			return JxiibflU0Vi;
		}
		[CompilerGenerated]
		set
		{
			JxiibflU0Vi = value;
		}
	}

	public double BeamXCenterOffsetYMm
	{
		[CompilerGenerated]
		get
		{
			return QdXibIuPBj9;
		}
		[CompilerGenerated]
		set
		{
			QdXibIuPBj9 = value;
		}
	}

	public double BeamXExtendNegMm
	{
		[CompilerGenerated]
		get
		{
			return IaNibytniwm;
		}
		[CompilerGenerated]
		set
		{
			IaNibytniwm = value;
		}
	}

	public double BeamXExtendPosMm
	{
		[CompilerGenerated]
		get
		{
			return LgtibSD8ylJ;
		}
		[CompilerGenerated]
		set
		{
			LgtibSD8ylJ = value;
		}
	}

	public string BeamXLabel
	{
		[CompilerGenerated]
		get
		{
			return v1libWsdXhc;
		}
		[CompilerGenerated]
		set
		{
			v1libWsdXhc = value;
		}
	}

	public bool HasBeamAlongY
	{
		[CompilerGenerated]
		get
		{
			return Aj8ib8ZTsyM;
		}
		[CompilerGenerated]
		set
		{
			Aj8ib8ZTsyM = value;
		}
	}

	public double BeamYWidthMm
	{
		[CompilerGenerated]
		get
		{
			return rDxib5Y1TOy;
		}
		[CompilerGenerated]
		set
		{
			rDxib5Y1TOy = value;
		}
	}

	public double BeamYHeightMm
	{
		[CompilerGenerated]
		get
		{
			return u40ibuIXMUY;
		}
		[CompilerGenerated]
		set
		{
			u40ibuIXMUY = value;
		}
	}

	public double BeamYBotOffsetFromFootTopMm
	{
		[CompilerGenerated]
		get
		{
			return r0Hib1VdAts;
		}
		[CompilerGenerated]
		set
		{
			r0Hib1VdAts = value;
		}
	}

	public double BeamYCenterOffsetXMm
	{
		[CompilerGenerated]
		get
		{
			return Avnib7hBb6N;
		}
		[CompilerGenerated]
		set
		{
			Avnib7hBb6N = value;
		}
	}

	public double BeamYExtendNegMm
	{
		[CompilerGenerated]
		get
		{
			return OegibOWh9Lo;
		}
		[CompilerGenerated]
		set
		{
			OegibOWh9Lo = value;
		}
	}

	public double BeamYExtendPosMm
	{
		[CompilerGenerated]
		get
		{
			return NPXibqmj7cP;
		}
		[CompilerGenerated]
		set
		{
			NPXibqmj7cP = value;
		}
	}

	public string BeamYLabel
	{
		[CompilerGenerated]
		get
		{
			return VKSibgYxn1N;
		}
		[CompilerGenerated]
		set
		{
			VKSibgYxn1N = value;
		}
	}

	public double ColumnSectionAACutOffsetMm
	{
		get
		{
			return EXZibaEwoGu;
		}
		set
		{
			double num = Math.Max(50.0, Math.Min(4000.0, Math.Round(value, 0)));
			if (Math.Abs(EXZibaEwoGu - num) >= 0.001)
			{
				EXZibaEwoGu = num;
				OnPropertyChanged("ColumnSectionAACutOffsetMm");
			}
		}
	}

	public double Section11FarClipMm
	{
		get
		{
			return TyeibKGE1f9;
		}
		set
		{
			double num = Math.Max(150.0, Math.Min(5000.0, Math.Round(value, 0)));
			if (Math.Abs(TyeibKGE1f9 - num) >= 0.001)
			{
				TyeibKGE1f9 = num;
				OnPropertyChanged("Section11FarClipMm");
			}
		}
	}

	public double Section22FarClipMm
	{
		get
		{
			return Mx1ibEHfDK7;
		}
		set
		{
			double num = Math.Max(150.0, Math.Min(5000.0, Math.Round(value, 0)));
			if (Math.Abs(Mx1ibEHfDK7 - num) >= 0.001)
			{
				Mx1ibEHfDK7 = num;
				OnPropertyChanged("Section22FarClipMm");
			}
		}
	}

	public double GroundBeamBelowGradeMm
	{
		get
		{
			return lvVib4rMSJD;
		}
		set
		{
			lvVib4rMSJD = Math.Max(0.0, value);
			OnPropertyChanged("GroundBeamBelowGradeMm");
		}
	}

	public double GroundBeamAboveGradeMm
	{
		get
		{
			return wLZiboy96p9;
		}
		set
		{
			wLZiboy96p9 = Math.Max(0.0, value);
			OnPropertyChanged("GroundBeamAboveGradeMm");
		}
	}

	public double ColumnStubHeightMm
	{
		get
		{
			return GAvibkYb8wc;
		}
		set
		{
			GAvibkYb8wc = Math.Max(150.0, value);
			OnPropertyChanged("ColumnStubHeightMm");
		}
	}

	public double LeanConcreteOffsetMm
	{
		get
		{
			return LoFibAVlR3y;
		}
		set
		{
			LoFibAVlR3y = Math.Max(0.0, value);
			OnPropertyChanged("LeanConcreteOffsetMm");
		}
	}

	public double LeanConcreteThickMm
	{
		get
		{
			return UqdibF4T3ri;
		}
		set
		{
			UqdibF4T3ri = Math.Max(50.0, value);
			OnPropertyChanged("LeanConcreteThickMm");
		}
	}

	public double CoverMm
	{
		get
		{
			return FIuibYFEVcd;
		}
		set
		{
			FIuibYFEVcd = Math.Max(20.0, value);
			OnPropertyChanged("CoverMm");
		}
	}

	public string GridXName
	{
		get
		{
			return DiwibdCoGt7;
		}
		set
		{
			DiwibdCoGt7 = value ?? "A";
			OnPropertyChanged("GridXName");
		}
	}

	public string GridYName
	{
		get
		{
			return UVyibpSN0LC;
		}
		set
		{
			UVyibpSN0LC = value ?? "1";
			OnPropertyChanged("GridYName");
		}
	}

	public string BottomXDia
	{
		get
		{
			return hcbibto02dK;
		}
		set
		{
			hcbibto02dK = value ?? "Ø10";
			OnPropertyChanged("BottomXDia");
			OnPropertyChanged("BottomXSpec");
		}
	}

	public double BottomXSpacing
	{
		get
		{
			return nuCibzkqNSl;
		}
		set
		{
			nuCibzkqNSl = Math.Max(50.0, value);
			OnPropertyChanged("BottomXSpacing");
			OnPropertyChanged("BottomXSpec");
		}
	}

	public double BottomXHookMm
	{
		get
		{
			return v42ivsSbXG3;
		}
		set
		{
			v42ivsSbXG3 = Math.Max(0.0, value);
			if (v42ivsSbXG3 > 1.0)
			{
				seQivVKlZJk = v42ivsSbXG3;
			}
			OnPropertyChanged("BottomXHookMm");
			OnPropertyChanged("IsHookFootingRebar");
		}
	}

	public string BottomXSpec => $"{FK5iDpuC6MX(BottomXDia)}a{BottomXSpacing:F0}";

	public string BottomYDia
	{
		get
		{
			return i07ivHiLy6w;
		}
		set
		{
			i07ivHiLy6w = value ?? "Ø10";
			OnPropertyChanged("BottomYDia");
			OnPropertyChanged("BottomYSpec");
		}
	}

	public double BottomYSpacing
	{
		get
		{
			return x5OivUa7Xhg;
		}
		set
		{
			x5OivUa7Xhg = Math.Max(50.0, value);
			OnPropertyChanged("BottomYSpacing");
			OnPropertyChanged("BottomYSpec");
		}
	}

	public double BottomYHookMm
	{
		get
		{
			return FonivLO0FVF;
		}
		set
		{
			FonivLO0FVF = Math.Max(0.0, value);
			if (FonivLO0FVF > 1.0)
			{
				fFLivndmXsP = FonivLO0FVF;
			}
			OnPropertyChanged("BottomYHookMm");
			OnPropertyChanged("IsHookFootingRebar");
		}
	}

	public bool IsHookFootingRebar
	{
		get
		{
			if (!(v42ivsSbXG3 <= 1.0))
			{
				return true;
			}
			return FonivLO0FVF > 1.0;
		}
		set
		{
			if (!value)
			{
				if (!(v42ivsSbXG3 <= 1.0))
				{
					seQivVKlZJk = v42ivsSbXG3;
				}
				if (!(FonivLO0FVF <= 1.0))
				{
					fFLivndmXsP = FonivLO0FVF;
				}
				v42ivsSbXG3 = 0.0;
				FonivLO0FVF = 0.0;
			}
			else
			{
				if (v42ivsSbXG3 <= 1.0)
				{
					v42ivsSbXG3 = ((seQivVKlZJk <= 1.0) ? 150.0 : seQivVKlZJk);
				}
				if (FonivLO0FVF <= 1.0)
				{
					FonivLO0FVF = ((fFLivndmXsP <= 1.0) ? 150.0 : fFLivndmXsP);
				}
			}
			OnPropertyChanged("BottomXHookMm");
			OnPropertyChanged("BottomYHookMm");
			OnPropertyChanged("IsHookFootingRebar");
		}
	}

	public string BottomYSpec => $"{FK5iDpuC6MX(BottomYDia)}a{BottomYSpacing:F0}";

	public int ColBarsCountB
	{
		get
		{
			return sHuivCuhtEP;
		}
		set
		{
			sHuivCuhtEP = Math.Max(2, Math.Min(12, value));
			SW2iveQSRB4 = Math.Max(4, 2 * (sHuivCuhtEP + VcXivibmO8b) - 4);
			OnPropertyChanged("ColBarsCountB");
			OnPropertyChanged("ColBarCount");
			OnPropertyChanged("ColBarSpec");
		}
	}

	public int ColBarsCountH
	{
		get
		{
			return VcXivibmO8b;
		}
		set
		{
			VcXivibmO8b = Math.Max(2, Math.Min(12, value));
			SW2iveQSRB4 = Math.Max(4, 2 * (sHuivCuhtEP + VcXivibmO8b) - 4);
			OnPropertyChanged("ColBarsCountH");
			OnPropertyChanged("ColBarCount");
			OnPropertyChanged("ColBarSpec");
		}
	}

	public int ColBarCount
	{
		get
		{
			return SW2iveQSRB4;
		}
		set
		{
			int num = (SW2iveQSRB4 = Math.Max(4, value));
			if (2 * (sHuivCuhtEP + VcXivibmO8b) - 4 != num)
			{
				int num2 = Math.Max(4, (num + 4) / 2);
				sHuivCuhtEP = Math.Max(2, (num2 + 1) / 2);
				VcXivibmO8b = Math.Max(2, num2 - sHuivCuhtEP);
				OnPropertyChanged("ColBarsCountB");
				OnPropertyChanged("ColBarsCountH");
			}
			OnPropertyChanged("ColBarCount");
			OnPropertyChanged("ColBarSpec");
		}
	}

	public string ColBarDia
	{
		get
		{
			return PetivlW05H4;
		}
		set
		{
			PetivlW05H4 = value ?? "Ø18";
			OnPropertyChanged("ColBarDia");
			OnPropertyChanged("ColBarSpec");
			OnPropertyChanged("ColBarDiameterMm");
			OnPropertyChanged("ColLapLengthMm");
		}
	}

	public double ColHookLengthMm
	{
		get
		{
			return p8pivMfvxKK;
		}
		set
		{
			p8pivMfvxKK = Math.Max(50.0, value);
			OnPropertyChanged("ColHookLengthMm");
		}
	}

	public bool IsStaggeredColStarter
	{
		get
		{
			return VIaiv9MBUts;
		}
		set
		{
			VIaiv9MBUts = value;
			OnPropertyChanged("IsStaggeredColStarter");
		}
	}

	public double ColLapFactorD
	{
		get
		{
			return LJJivxRH6Uu;
		}
		set
		{
			LJJivxRH6Uu = Math.Max(15.0, Math.Min(100.0, value));
			OnPropertyChanged("ColLapFactorD");
			OnPropertyChanged("ColLapLengthMm");
		}
	}

	public double ColBarDiameterMm => tBkiDd44TvC(ColBarDia);

	public double ColLapLengthMm => Math.Round(ColLapFactorD * ColBarDiameterMm);

	public string ColBarSpec => $"{ColBarCount}{FK5iDpuC6MX(ColBarDia)}";

	public string ColStirrupDia
	{
		get
		{
			return px7ivmVqy6P;
		}
		set
		{
			px7ivmVqy6P = value ?? "Ø6";
			OnPropertyChanged("ColStirrupDia");
			OnPropertyChanged("ColStirrupSpec");
		}
	}

	public double ColStirrupSpacing
	{
		get
		{
			return SyLivjUWMSE;
		}
		set
		{
			SyLivjUWMSE = Math.Max(50.0, value);
			OnPropertyChanged("ColStirrupSpacing");
			OnPropertyChanged("ColStirrupSpec");
		}
	}

	public string ColStirrupSpec => $"{FK5iDpuC6MX(ColStirrupDia)}a{ColStirrupSpacing:F0}";

	public List<MongDonColumnInfo> QamiD1imN7e()
	{
		if (Columns == null || Columns.Count <= 1)
		{
			return new List<MongDonColumnInfo>
			{
				new MongDonColumnInfo
				{
					ColumnId = ((Columns != null && Columns.Count == 1) ? Columns[0].ColumnId : ElementId.InvalidElementId),
					WidthBc = ColumnWidthBc,
					LengthHc = ColumnLengthHc,
					OffsetXMm = ColOffsetXMm,
					OffsetYMm = ColOffsetYMm,
					BarsCountB = ColBarsCountB,
					BarsCountH = ColBarsCountH,
					BarDia = ColBarDia,
					StirrupDia = ColStirrupDia,
					StirrupSpacing = ColStirrupSpacing
				}
			};
		}
		foreach (MongDonColumnInfo column in Columns)
		{
			column.BarsCountB = ColBarsCountB;
			column.BarsCountH = ColBarsCountH;
			column.BarDia = ColBarDia;
			column.StirrupDia = ColStirrupDia;
			column.StirrupSpacing = ColStirrupSpacing;
		}
		return (from c in Columns
			orderby c.OffsetXMm, c.OffsetYMm
			select c).ToList();
	}

	public string UVHiD7499C9(bool bool_7)
	{
		if (HasRealGroundBeamData)
		{
			if (bool_7)
			{
				if (!HasBeamAlongX)
				{
					return "";
				}
				if (!string.IsNullOrWhiteSpace(GroundBeamNameX))
				{
					return GroundBeamNameX;
				}
				return BeamXLabel ?? "";
			}
			if (HasBeamAlongY)
			{
				if (!string.IsNullOrWhiteSpace(GroundBeamNameY))
				{
					return GroundBeamNameY;
				}
				return BeamYLabel ?? "";
			}
			return "";
		}
		string text = ((!bool_7) ? GroundBeamNameY : GroundBeamNameX);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		string text2 = (bool_7 ? GroundBeamNameY : GroundBeamNameX);
		if (string.IsNullOrWhiteSpace(text2))
		{
			return GroundBeamName;
		}
		return text2;
	}

	public string Lg7iDOBuUnS(bool bool_7)
	{
		if (!HasRealGroundBeamData)
		{
			string text = ((!bool_7) ? GroundBeamSizeTextY : GroundBeamSizeTextX);
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
			string text2 = (bool_7 ? GroundBeamSizeTextY : GroundBeamSizeTextX);
			if (string.IsNullOrWhiteSpace(text2))
			{
				return GroundBeamSizeText;
			}
			return text2;
		}
		if (!bool_7)
		{
			if (HasBeamAlongY)
			{
				if (!string.IsNullOrWhiteSpace(GroundBeamSizeTextY))
				{
					return GroundBeamSizeTextY;
				}
				if (BeamYWidthMm > 1.0 && BeamYHeightMm > 1.0)
				{
					return string.Format(CultureInfo.InvariantCulture, "{0:0}x{1:0}", Math.Round(BeamYWidthMm / 10.0), Math.Round(BeamYHeightMm / 10.0));
				}
				return "";
			}
			return "";
		}
		if (HasBeamAlongX)
		{
			if (string.IsNullOrWhiteSpace(GroundBeamSizeTextX))
			{
				if (!(BeamXWidthMm > 1.0) || !(BeamXHeightMm > 1.0))
				{
					return "";
				}
				return string.Format(CultureInfo.InvariantCulture, "{0:0}x{1:0}", Math.Round(BeamXWidthMm / 10.0), Math.Round(BeamXHeightMm / 10.0));
			}
			return GroundBeamSizeTextX;
		}
		return "";
	}

	public static double xHsiDqfTlTp(double double_44, double double_45, double double_46, double double_47, double? nullable_0 = null)
	{
		double num = Math.Max(double_45, double_46);
		double num2 = Math.Min(double_45, double_46);
		double num3 = Math.Round(Math.Max(0.0, double_47) * 0.5 / 10.0) * 10.0 / 1000.0;
		double num4 = nullable_0 ?? (double_44 - num3);
		if (double_44 < num + 0.12)
		{
			if (double_44 < num + 0.04)
			{
				if (!(num4 > num + 0.05) && num4 >= num2 - 0.05)
				{
					num4 = Math.Max(double_44, num) + 0.15;
				}
			}
			else if (double_44 - num < 0.08)
			{
				num4 = Math.Max(double_44, num) + 0.15;
			}
			else
			{
				double val = num + 0.035;
				double val2 = double_44 - 0.035;
				num4 = Math.Max(val, Math.Min(val2, num4));
			}
		}
		else
		{
			double num5 = num + 0.06;
			double num6 = double_44 - 0.05;
			if (num6 >= num5)
			{
				num4 = Math.Max(num5, Math.Min(num6, num4));
			}
		}
		if (!(Math.Abs(num4 - double_44) >= 0.03) || Math.Abs(num4 - num) < 0.03 || Math.Abs(num4 - num2) < 0.03 || (num4 >= num2 - 0.03 && !(num4 > num + 0.03)))
		{
			num4 = Math.Max(double_44, num) + 0.15;
		}
		return Math.Round(num4, 3);
	}

	private void I6giDgr2iug(double double_44, double double_45, double double_46, double double_47)
	{
		if (Im7iDANR5sN(mXAibJdYCpN, out var double_48) && ((!(double_48 < Math.Min(double_45, double_46) - 0.03) && double_48 <= Math.Max(double_45, double_46) + 0.03) | (Math.Abs(double_48 - double_44) < 0.03)))
		{
			double double_49 = xHsiDqfTlTp(double_44, double_45, double_46, double_47, double_48);
			mXAibJdYCpN = dmfiDF1RgnP(double_49);
			OnPropertyChanged("ElevationGroundText");
		}
	}

	public void c9LiDacxmMo(double double_44, double double_45, double double_46, string string_19, string string_20, string string_21, string string_22)
	{
		JiAibLvVtDD = true;
		try
		{
			gE9ibvfjEby = Math.Max(0.0, Math.Min(4500.0, double_44));
			wLZiboy96p9 = Math.Max(0.0, double_45);
			lvVib4rMSJD = Math.Max(0.0, double_46);
			BgAibRh99pq = string_19 ?? string.Empty;
			mXAibJdYCpN = string_20 ?? string.Empty;
			jWPibDNpor7 = string_21 ?? string.Empty;
			nspibbDLaiU = string_22 ?? string.Empty;
			OnPropertyChanged("NeckHeightMm");
			OnPropertyChanged("GroundBeamAboveGradeMm");
			OnPropertyChanged("GroundBeamBelowGradeMm");
			OnPropertyChanged("ElevationZeroText");
			OnPropertyChanged("ElevationGroundText");
			OnPropertyChanged("ElevationNeckTopText");
			OnPropertyChanged("ElevationFootingBottomText");
		}
		finally
		{
			JiAibLvVtDD = false;
		}
	}

	private double SLliDKH0VpA()
	{
		if (!HasRealGroundBeamData || HasBeamAlongX || HasBeamAlongY)
		{
			return LRciDYLHXJm(bPGibGIPoWm, lvVib4rMSJD + wLZiboy96p9);
		}
		return 0.0;
	}

	private void G54iDEFxjyM(bool bool_7 = false)
	{
		if (JiAibLvVtDD)
		{
			return;
		}
		JiAibLvVtDD = true;
		try
		{
			double num = SLliDKH0VpA();
			bool flag = Im7iDANR5sN(BgAibRh99pq, out var double_);
			bool flag2 = Im7iDANR5sN(mXAibJdYCpN, out var double_2);
			bool flag3 = Im7iDANR5sN(jWPibDNpor7, out var double_3);
			if ((flag & flag2) && !(num <= 1.0))
			{
				double val = Math.Round((double_ - double_2) * 1000.0);
				double num2 = Math.Max(0.0, Math.Min(num, val));
				double num3 = Math.Max(0.0, num - num2);
				wLZiboy96p9 = num2;
				lvVib4rMSJD = num3;
				OnPropertyChanged("GroundBeamAboveGradeMm");
				OnPropertyChanged("GroundBeamBelowGradeMm");
			}
			if (flag & flag3)
			{
				double num4 = Math.Round((double_ - double_3) * 1000.0) - num;
				if (!(num4 < 0.0) && num4 <= 4500.0)
				{
					gE9ibvfjEby = num4;
					OnPropertyChanged("NeckHeightMm");
				}
			}
			if (bool_7 & flag3)
			{
				double num5 = double_3 - (eTTibCSlRMi + Uipibi028d4) / 1000.0;
				nspibbDLaiU = dmfiDF1RgnP(num5);
				OnPropertyChanged("ElevationFootingBottomText");
				if (flag)
				{
					I6giDgr2iug(double_, double_3, num5, num);
				}
			}
		}
		finally
		{
			JiAibLvVtDD = false;
		}
	}

	private void sLLiD47emto()
	{
		if (JiAibLvVtDD || !Im7iDANR5sN(nspibbDLaiU, out var double_))
		{
			return;
		}
		JiAibLvVtDD = true;
		try
		{
			double num = double_ + (eTTibCSlRMi + Uipibi028d4) / 1000.0;
			jWPibDNpor7 = dmfiDF1RgnP(num);
			OnPropertyChanged("ElevationNeckTopText");
			if (Im7iDANR5sN(BgAibRh99pq, out var double_2))
			{
				double num2 = SLliDKH0VpA();
				double num3 = Math.Round((double_2 - num) * 1000.0) - num2;
				if (!(num3 < 0.0) && num3 <= 4500.0)
				{
					gE9ibvfjEby = num3;
					OnPropertyChanged("NeckHeightMm");
				}
				I6giDgr2iug(double_2, num, double_, num2);
			}
		}
		finally
		{
			JiAibLvVtDD = false;
		}
	}

	private void uGDiDo4UxCV()
	{
		if (JiAibLvVtDD || !Im7iDANR5sN(BgAibRh99pq, out var double_))
		{
			return;
		}
		JiAibLvVtDD = true;
		try
		{
			double num = SLliDKH0VpA();
			double num2 = double_ - (gE9ibvfjEby + num) / 1000.0;
			double num3 = num2 - (eTTibCSlRMi + Uipibi028d4) / 1000.0;
			jWPibDNpor7 = dmfiDF1RgnP(num2);
			nspibbDLaiU = dmfiDF1RgnP(num3);
			OnPropertyChanged("ElevationNeckTopText");
			OnPropertyChanged("ElevationFootingBottomText");
			I6giDgr2iug(double_, num2, num3, num);
		}
		finally
		{
			JiAibLvVtDD = false;
		}
	}

	private void ThNiDkBX9V8()
	{
		if (JiAibLvVtDD || !Im7iDANR5sN(jWPibDNpor7, out var double_))
		{
			return;
		}
		JiAibLvVtDD = true;
		try
		{
			double num = double_ - (eTTibCSlRMi + Uipibi028d4) / 1000.0;
			nspibbDLaiU = dmfiDF1RgnP(num);
			OnPropertyChanged("ElevationFootingBottomText");
			if (Im7iDANR5sN(BgAibRh99pq, out var double_2))
			{
				double double_3 = SLliDKH0VpA();
				I6giDgr2iug(double_2, double_, num, double_3);
			}
		}
		finally
		{
			JiAibLvVtDD = false;
		}
	}

	public static bool Im7iDANR5sN(string string_19, out double double_44)
	{
		double_44 = 0.0;
		if (string.IsNullOrWhiteSpace(string_19))
		{
			return false;
		}
		return double.TryParse(string_19.Trim().Replace("±", "").Replace("+-", "")
			.Replace("-+", "")
			.Replace("m", "")
			.Replace("M", "")
			.Replace(" ", "")
			.Replace(",", "."), NumberStyles.Float, CultureInfo.InvariantCulture, out double_44);
	}

	public static string dmfiDF1RgnP(double double_44)
	{
		if (Math.Abs(double_44) >= 0.005)
		{
			return ((double_44 <= 0.0) ? "-" : "+") + Math.Abs(double_44).ToString("0.000", CultureInfo.InvariantCulture);
		}
		return "±0.000";
	}

	public static double LRciDYLHXJm(string string_19, double double_44 = 300.0)
	{
		if (!string.IsNullOrWhiteSpace(string_19))
		{
			string[] array = string_19.Split(new char[9] { 'x', 'X', '*', '×', '/', '-', '(', ')', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length >= 2 && double.TryParse(array[^1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && result > 0.0)
			{
				double num = ((!(result > 100.0)) ? (result * 10.0) : result);
				if (num >= 100.0 && num <= 2500.0)
				{
					return Math.Round(num);
				}
			}
		}
		return Math.Max(100.0, (double_44 <= 50.0) ? 300.0 : double_44);
	}

	public static double tBkiDd44TvC(string string_19, double double_44 = 16.0)
	{
		if (string.IsNullOrWhiteSpace(string_19) || !double.TryParse(new string(string_19.Where((char c) => char.IsDigit(c) || c == '.').ToArray()), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || result < 6.0 || !(result <= 50.0))
		{
			return double_44;
		}
		return result;
	}

	public static string FK5iDpuC6MX(string string_19)
	{
		if (string.IsNullOrWhiteSpace(string_19))
		{
			return "Ø10";
		}
		string text = string_19.Trim();
		if (text.StartsWith("D", StringComparison.OrdinalIgnoreCase) || text.StartsWith("Φ") || text.StartsWith("Ø") || text.StartsWith("ø"))
		{
			return "Ø" + new string(text.Skip(1).ToArray());
		}
		if (!char.IsDigit(text[0]))
		{
			return text;
		}
		return "Ø" + text;
	}

	internal static bool OIUcnaQncX2lH2vkBgH6()
	{
		return OEYhVnQnNiWyEVo0yRXl == null;
	}
}
