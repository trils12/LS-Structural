using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Column.Circular.Services;

public class CircularColumnGroupModel : ObservableObject
{
	[CompilerGenerated]
	private List<CircularColumnStory> GwGnhSo547s = new List<CircularColumnStory>();

	[CompilerGenerated]
	private string L6mnhWyHqET = "C1";

	[CompilerGenerated]
	private string DcWnh8wYOBI;

	private double qOLnh5tf9YG = 25.0;

	[CompilerGenerated]
	private ObservableCollection<CircularColumnMainRebarItem> c6Enhu9cnly = new ObservableCollection<CircularColumnMainRebarItem>();

	[CompilerGenerated]
	private ObservableCollection<CircularColumnStirrupItem> Oxvnh1Aatsg = new ObservableCollection<CircularColumnStirrupItem>();

	[CompilerGenerated]
	private ObservableCollection<CircularColumnLinkStirrupItem> dRqnh7OAvTN = new ObservableCollection<CircularColumnLinkStirrupItem>();

	private double AFBnhODbuOj = 40.0;

	private double Xf9nhqPeQ5L = 50.0;

	private bool SEbnhg0QBm1;

	private double eC3nhapTAhf = 4.0;

	private double AKRnhKIodP6 = 700.0;

	private bool pConhEeIrdU;

	private double Jpsnh48hAGo = 300.0;

	private bool PmDnhoTgAtu;

	private double lJrnhkFDqoG = 300.0;

	private int lHBnhAtRhPp = 50;

	private double fhbnhFCVrnH = 30.0;

	private double MDrnhYccYZl = 12.0;

	private double S7dnhdYdQm6 = 51.0;

	private bool vP8nhpXdMZR;

	private bool MMinht9kJZE;

	private double l3HnhzuApMs = 1.0;

	private double fnZnwVT3feX = 6.0;

	private int SeLnwnOUUSe = 1;

	private int ycUnwsQlJrY = 1;

	private bool Vq2nwHtEoxw;

	private string U3gnwUBOehU = "";

	private string XX6nwLnFUsH = "";

	private bool rKDnwCnFIfG;

	private double b1xnwicUsCf = 1000.0;

	private bool I4WnwedAmBj = true;

	private bool YtSnwldBKCL;

	private bool hUmnwMmo7j3 = true;

	private string XPSnw9bYjNy;

	private string ARZnwxDZF8r;

	private string kw6nwm796c4;

	[CompilerGenerated]
	private string SnLnwjo2nnW = "";

	[CompilerGenerated]
	private List<string> AVAnwN7GiOm = new List<string>();

	[CompilerGenerated]
	private List<List<Element>> JScnwcNS4jV = new List<List<Element>>();

	private int VkdnwTrTMbl = 1;

	private bool ENtnw31Q3et;

	private bool NLmnwZCiUR1;

	private string lpCnwPDolDc = "B25";

	private string KhvnwRq5FGM = "CB400-V";

	private string j6fnwJlAdNm = "CB300-T";

	private double T7WnwDZAxGc;

	private double yS7nwbkY0RH = 20.0;

	private bool jZXnwvHE7K8 = true;

	private bool N8InwB656gu = true;

	private bool A9knwGCt9pQ = true;

	private bool c4inwhpa5jC = true;

	private bool dwInwwYREfa;

	private bool xKdnwQnuQZD = true;

	private bool caCnw6y8Zrm = true;

	private bool OMynwrl002H;

	private int DLxnwXNU7hu = 10;

	[CompilerGenerated]
	private double bMknw0QSvUK;

	[CompilerGenerated]
	private double fOenw2j3JI0;

	[CompilerGenerated]
	private double MCfnwftNnIn;

	[CompilerGenerated]
	private double uu5nwIKtj3b;

	[CompilerGenerated]
	private double IH7nwyYBLxl;

	[CompilerGenerated]
	private double kbAnwSknPtu;

	[CompilerGenerated]
	private double CUgnwWLTQ36;

	[CompilerGenerated]
	private double qDGnw8t7t1l;

	[CompilerGenerated]
	private double NaKnw5KEvOT;

	[CompilerGenerated]
	private double oL6nwuSidtB;

	[CompilerGenerated]
	private Dictionary<int, Point> uaanw1CnZ5e = new Dictionary<int, Point>();

	private static object z7M919hAwQCZrlEYdt1g;

	public List<CircularColumnStory> Stories
	{
		[CompilerGenerated]
		get
		{
			return GwGnhSo547s;
		}
		[CompilerGenerated]
		set
		{
			GwGnhSo547s = value;
		}
	}

	public string GroupName
	{
		[CompilerGenerated]
		get
		{
			return L6mnhWyHqET;
		}
		[CompilerGenerated]
		set
		{
			L6mnhWyHqET = value;
		}
	}

	public string HostMark
	{
		[CompilerGenerated]
		get
		{
			return DcWnh8wYOBI;
		}
		[CompilerGenerated]
		set
		{
			DcWnh8wYOBI = value;
		}
	}

	public double Cover
	{
		get
		{
			return qOLnh5tf9YG;
		}
		set
		{
			qOLnh5tf9YG = value;
			OnPropertyChanged("Cover");
		}
	}

	public ObservableCollection<CircularColumnMainRebarItem> MainRebarList
	{
		[CompilerGenerated]
		get
		{
			return c6Enhu9cnly;
		}
		[CompilerGenerated]
		set
		{
			c6Enhu9cnly = value;
		}
	}

	public ObservableCollection<CircularColumnStirrupItem> StirrupList
	{
		[CompilerGenerated]
		get
		{
			return Oxvnh1Aatsg;
		}
		[CompilerGenerated]
		set
		{
			Oxvnh1Aatsg = value;
		}
	}

	public ObservableCollection<CircularColumnLinkStirrupItem> StructuralStirrupList
	{
		[CompilerGenerated]
		get
		{
			return dRqnh7OAvTN;
		}
		[CompilerGenerated]
		set
		{
			dRqnh7OAvTN = value;
		}
	}

	public double LapLengthMultiplier
	{
		get
		{
			return AFBnhODbuOj;
		}
		set
		{
			AFBnhODbuOj = value;
			OnPropertyChanged("LapLengthMultiplier");
		}
	}

	public double StirrupOffset
	{
		get
		{
			return Xf9nhqPeQ5L;
		}
		set
		{
			Xf9nhqPeQ5L = value;
			OnPropertyChanged("StirrupOffset");
		}
	}

	public bool EnableBeamJointStirrups
	{
		get
		{
			return SEbnhg0QBm1;
		}
		set
		{
			SEbnhg0QBm1 = value;
			OnPropertyChanged("EnableBeamJointStirrups");
		}
	}

	public double SupportZoneDivisor
	{
		get
		{
			return eC3nhapTAhf;
		}
		set
		{
			eC3nhapTAhf = value;
			OnPropertyChanged("SupportZoneDivisor");
		}
	}

	public double FoundationHeight
	{
		get
		{
			return AKRnhKIodP6;
		}
		set
		{
			AKRnhKIodP6 = value;
			OnPropertyChanged("FoundationHeight");
		}
	}

	public bool SeparateFoundationDowels
	{
		get
		{
			return pConhEeIrdU;
		}
		set
		{
			pConhEeIrdU = value;
			OnPropertyChanged("SeparateFoundationDowels");
		}
	}

	public double DowelHorizontalBend
	{
		get
		{
			return Jpsnh48hAGo;
		}
		set
		{
			Jpsnh48hAGo = value;
			OnPropertyChanged("DowelHorizontalBend");
		}
	}

	public bool ReverseFoundationDowelBend
	{
		get
		{
			return PmDnhoTgAtu;
		}
		set
		{
			PmDnhoTgAtu = value;
			OnPropertyChanged("ReverseFoundationDowelBend");
		}
	}

	public double TopAnchorLength
	{
		get
		{
			return lJrnhkFDqoG;
		}
		set
		{
			lJrnhkFDqoG = value;
			OnPropertyChanged("TopAnchorLength");
		}
	}

	public int StirrupZoneRounding
	{
		get
		{
			return lHBnhAtRhPp;
		}
		set
		{
			lHBnhAtRhPp = value;
			OnPropertyChanged("StirrupZoneRounding");
		}
	}

	public double CutRebarLapMultiplier
	{
		get
		{
			return fhbnhFCVrnH;
		}
		set
		{
			fhbnhFCVrnH = value;
			OnPropertyChanged("CutRebarLapMultiplier");
		}
	}

	public double CutRebarBendMultiplier
	{
		get
		{
			return MDrnhYccYZl;
		}
		set
		{
			MDrnhYccYZl = value;
			OnPropertyChanged("CutRebarBendMultiplier");
		}
	}

	public double SectionOffsetThreshold
	{
		get
		{
			return S7dnhdYdQm6;
		}
		set
		{
			S7dnhdYdQm6 = value;
			OnPropertyChanged("SectionOffsetThreshold");
		}
	}

	public bool EnableSpliceCrank
	{
		get
		{
			return vP8nhpXdMZR;
		}
		set
		{
			vP8nhpXdMZR = value;
			OnPropertyChanged("EnableSpliceCrank");
		}
	}

	public bool GroupRebarPerColumn
	{
		get
		{
			return MMinht9kJZE;
		}
		set
		{
			MMinht9kJZE = value;
			OnPropertyChanged("GroupRebarPerColumn");
		}
	}

	public double SpliceCrankOffsetMultiplier
	{
		get
		{
			return l3HnhzuApMs;
		}
		set
		{
			l3HnhzuApMs = value;
			OnPropertyChanged("SpliceCrankOffsetMultiplier");
		}
	}

	public double SpliceCrankSlope
	{
		get
		{
			return fnZnwVT3feX;
		}
		set
		{
			fnZnwVT3feX = value;
			OnPropertyChanged("SpliceCrankSlope");
		}
	}

	public int SpiralBaseFinishingTurns
	{
		get
		{
			return SeLnwnOUUSe;
		}
		set
		{
			SeLnwnOUUSe = value;
			OnPropertyChanged("SpiralBaseFinishingTurns");
		}
	}

	public int SpiralTopFinishingTurns
	{
		get
		{
			return ycUnwsQlJrY;
		}
		set
		{
			ycUnwsQlJrY = value;
			OnPropertyChanged("SpiralTopFinishingTurns");
		}
	}

	public bool UseSpiralStirrups
	{
		get
		{
			return Vq2nwHtEoxw;
		}
		set
		{
			if (Vq2nwHtEoxw != value)
			{
				Vq2nwHtEoxw = value;
				OnPropertyChanged("UseSpiralStirrups");
				OnPropertyChanged("IsCircularStirrupMode");
				OnPropertyChanged("RebarBriefSummary");
			}
		}
	}

	public bool IsCircularStirrupMode
	{
		get
		{
			return !Vq2nwHtEoxw;
		}
		set
		{
			if (value && Vq2nwHtEoxw)
			{
				UseSpiralStirrups = false;
			}
		}
	}

	public string CircularStirrupShapeName
	{
		get
		{
			return U3gnwUBOehU;
		}
		set
		{
			U3gnwUBOehU = value;
			OnPropertyChanged("CircularStirrupShapeName");
		}
	}

	public string SpiralStirrupShapeName
	{
		get
		{
			return XX6nwLnFUsH;
		}
		set
		{
			XX6nwLnFUsH = value;
			OnPropertyChanged("SpiralStirrupShapeName");
		}
	}

	public bool EnableSoleSplicing
	{
		get
		{
			return rKDnwCnFIfG;
		}
		set
		{
			rKDnwCnFIfG = value;
			OnPropertyChanged("EnableSoleSplicing");
		}
	}

	public double SpliceGap
	{
		get
		{
			return b1xnwicUsCf;
		}
		set
		{
			b1xnwicUsCf = value;
			OnPropertyChanged("SpliceGap");
		}
	}

	public bool UseSpliceGapAuto
	{
		get
		{
			return I4WnwedAmBj;
		}
		set
		{
			I4WnwedAmBj = value;
			OnPropertyChanged("UseSpliceGapAuto");
			if (value)
			{
				UseSpliceGapManual = false;
			}
		}
	}

	public bool UseSpliceGapManual
	{
		get
		{
			return YtSnwldBKCL;
		}
		set
		{
			YtSnwldBKCL = value;
			OnPropertyChanged("UseSpliceGapManual");
			if (value)
			{
				UseSpliceGapAuto = false;
			}
		}
	}

	public bool EnableAutoPartition
	{
		get
		{
			return hUmnwMmo7j3;
		}
		set
		{
			hUmnwMmo7j3 = value;
			OnPropertyChanged("EnableAutoPartition");
		}
	}

	public string SelectedLevelParameter
	{
		get
		{
			return XPSnw9bYjNy;
		}
		set
		{
			XPSnw9bYjNy = value;
			OnPropertyChanged("SelectedLevelParameter");
		}
	}

	public string SelectedQuantityParameter
	{
		get
		{
			return ARZnwxDZF8r;
		}
		set
		{
			ARZnwxDZF8r = value;
			OnPropertyChanged("SelectedQuantityParameter");
		}
	}

	public string SelectedLayerParameter
	{
		get
		{
			return kw6nwm796c4;
		}
		set
		{
			kw6nwm796c4 = value;
			OnPropertyChanged("SelectedLayerParameter");
		}
	}

	public string MasterGroupKey
	{
		[CompilerGenerated]
		get
		{
			return SnLnwjo2nnW;
		}
		[CompilerGenerated]
		set
		{
			SnLnwjo2nnW = value;
		}
	}

	public List<string> GroupHostMarks
	{
		[CompilerGenerated]
		get
		{
			return AVAnwN7GiOm;
		}
		[CompilerGenerated]
		set
		{
			AVAnwN7GiOm = value;
		}
	}

	public List<List<Element>> GroupedColumnChains
	{
		[CompilerGenerated]
		get
		{
			return JScnwcNS4jV;
		}
		[CompilerGenerated]
		set
		{
			JScnwcNS4jV = value;
		}
	}

	public int GroupCount
	{
		get
		{
			return VkdnwTrTMbl;
		}
		set
		{
			if (VkdnwTrTMbl != value)
			{
				VkdnwTrTMbl = Math.Max(1, value);
				OnPropertyChanged("GroupCount");
				OnPropertyChanged("GroupHeaderTitle");
			}
		}
	}

	public bool Has3DRebar
	{
		get
		{
			return ENtnw31Q3et;
		}
		set
		{
			if (ENtnw31Q3et != value)
			{
				ENtnw31Q3et = value;
				OnPropertyChanged("Has3DRebar");
				OnPropertyChanged("StatusBadgeText");
				OnPropertyChanged("HasStatusBadge");
			}
		}
	}

	public bool HasExported2D
	{
		get
		{
			return NLmnwZCiUR1;
		}
		set
		{
			if (NLmnwZCiUR1 != value)
			{
				NLmnwZCiUR1 = value;
				OnPropertyChanged("HasExported2D");
				OnPropertyChanged("StatusBadgeText");
				OnPropertyChanged("HasStatusBadge");
			}
		}
	}

	public string GroupHeaderTitle
	{
		get
		{
			string text;
			if (string.IsNullOrWhiteSpace(HostMark))
			{
				text = ((!string.IsNullOrWhiteSpace(GroupName)) ? GroupName : "C1");
			}
			else
			{
				text = HostMark;
			}
			if (GroupCount <= 1)
			{
				return text;
			}
			return $"{text} (x{GroupCount})";
		}
	}

	public string SectionAndHeightSummary
	{
		get
		{
			if (Stories == null || Stories.Count == 0)
			{
				return "Chưa có dữ liệu tầng";
			}
			double diameter = Stories[0].Diameter;
			double diameter2 = Stories[Stories.Count - 1].Diameter;
			string value = ((Math.Abs(diameter - diameter2) <= 1.0) ? $"D{diameter:0}" : $"D{diameter:0}->{diameter2:0}");
			double value2 = Stories.Sum((CircularColumnStory s) => s.Height) / 1000.0;
			return $"{value} | H={value2:0.0}m | {Stories.Count} tầng";
		}
	}

	public string RebarBriefSummary
	{
		get
		{
			CircularColumnMainRebarItem circularColumnMainRebarItem = ((MainRebarList == null) ? null : MainRebarList.FirstOrDefault());
			CircularColumnStirrupItem circularColumnStirrupItem2 = ((StirrupList == null) ? null : StirrupList.FirstOrDefault());
			string text = ((circularColumnMainRebarItem == null) ? "-" : $"{circularColumnMainRebarItem.TotalQuantity}{circularColumnMainRebarItem.Diameter}");
			string text2;
			if (circularColumnStirrupItem2 == null)
			{
				text2 = "-";
			}
			else
			{
				text2 = ((!UseSpiralStirrups) ? $"{circularColumnStirrupItem2.Diameter}a{circularColumnStirrupItem2.SpacingSupport:0}/{circularColumnStirrupItem2.SpacingCenter:0}" : $"{circularColumnStirrupItem2.Diameter}a{circularColumnStirrupItem2.SpacingSupport:0}(Xoắn)");
			}
			return "Thép: " + text + " | Đai " + text2;
		}
	}

	public string StatusBadgeText
	{
		get
		{
			if (!Has3DRebar)
			{
				if (HasExported2D)
				{
					return "2D OK";
				}
				return "";
			}
			return "3D OK";
		}
	}

	public bool HasStatusBadge => !string.IsNullOrEmpty(StatusBadgeText);

	public string ConcreteGrade
	{
		get
		{
			return lpCnwPDolDc;
		}
		set
		{
			if (lpCnwPDolDc != value)
			{
				lpCnwPDolDc = value;
				OnPropertyChanged("ConcreteGrade");
			}
		}
	}

	public string MainSteelGrade
	{
		get
		{
			return KhvnwRq5FGM;
		}
		set
		{
			if (KhvnwRq5FGM != value)
			{
				KhvnwRq5FGM = value;
				OnPropertyChanged("MainSteelGrade");
			}
		}
	}

	public string StirrupSteelGrade
	{
		get
		{
			return j6fnwJlAdNm;
		}
		set
		{
			if (j6fnwJlAdNm != value)
			{
				j6fnwJlAdNm = value;
				OnPropertyChanged("StirrupSteelGrade");
			}
		}
	}

	public double McdScale
	{
		get
		{
			return T7WnwDZAxGc;
		}
		set
		{
			if (Math.Abs(T7WnwDZAxGc - value) > 0.01)
			{
				T7WnwDZAxGc = value;
				OnPropertyChanged("McdScale");
			}
		}
	}

	public double McnScale
	{
		get
		{
			return yS7nwbkY0RH;
		}
		set
		{
			if (Math.Abs(yS7nwbkY0RH - value) > 0.01)
			{
				yS7nwbkY0RH = value;
				OnPropertyChanged("McnScale");
			}
		}
	}

	public bool ShowTitleBlock
	{
		get
		{
			return jZXnwvHE7K8;
		}
		set
		{
			if (jZXnwvHE7K8 != value)
			{
				jZXnwvHE7K8 = value;
				OnPropertyChanged("ShowTitleBlock");
			}
		}
	}

	public bool ShowMcd
	{
		get
		{
			return N8InwB656gu;
		}
		set
		{
			if (N8InwB656gu != value)
			{
				N8InwB656gu = value;
				OnPropertyChanged("ShowMcd");
			}
		}
	}

	public bool ShowMcn
	{
		get
		{
			return A9knwGCt9pQ;
		}
		set
		{
			if (A9knwGCt9pQ != value)
			{
				A9knwGCt9pQ = value;
				OnPropertyChanged("ShowMcn");
			}
		}
	}

	public bool ShowExplodedBars
	{
		get
		{
			return c4inwhpa5jC;
		}
		set
		{
			if (c4inwhpa5jC != value)
			{
				c4inwhpa5jC = value;
				OnPropertyChanged("ShowExplodedBars");
			}
		}
	}

	public bool ShowSchedule
	{
		get
		{
			return dwInwwYREfa;
		}
		set
		{
			if (dwInwwYREfa != value)
			{
				dwInwwYREfa = value;
				OnPropertyChanged("ShowSchedule");
			}
		}
	}

	public bool ShowConcreteBoq
	{
		get
		{
			return xKdnwQnuQZD;
		}
		set
		{
			if (xKdnwQnuQZD != value)
			{
				xKdnwQnuQZD = value;
				OnPropertyChanged("ShowConcreteBoq");
			}
		}
	}

	public bool ShowLinkArrows
	{
		get
		{
			return caCnw6y8Zrm;
		}
		set
		{
			if (caCnw6y8Zrm != value)
			{
				caCnw6y8Zrm = value;
				OnPropertyChanged("ShowLinkArrows");
			}
		}
	}

	public bool MergeIdenticalStoryMcns
	{
		get
		{
			return OMynwrl002H;
		}
		set
		{
			if (OMynwrl002H != value)
			{
				OMynwrl002H = value;
				OnPropertyChanged("MergeIdenticalStoryMcns");
			}
		}
	}

	public int RoundingStepMm
	{
		get
		{
			return DLxnwXNU7hu;
		}
		set
		{
			if (DLxnwXNU7hu != value)
			{
				DLxnwXNU7hu = Math.Max(1, value);
				OnPropertyChanged("RoundingStepMm");
			}
		}
	}

	public double McdOffsetXScene
	{
		[CompilerGenerated]
		get
		{
			return bMknw0QSvUK;
		}
		[CompilerGenerated]
		set
		{
			bMknw0QSvUK = value;
		}
	}

	public double McdOffsetYScene
	{
		[CompilerGenerated]
		get
		{
			return fOenw2j3JI0;
		}
		[CompilerGenerated]
		set
		{
			fOenw2j3JI0 = value;
		}
	}

	public double ExplodedOffsetXScene
	{
		[CompilerGenerated]
		get
		{
			return MCfnwftNnIn;
		}
		[CompilerGenerated]
		set
		{
			MCfnwftNnIn = value;
		}
	}

	public double ExplodedOffsetYScene
	{
		[CompilerGenerated]
		get
		{
			return uu5nwIKtj3b;
		}
		[CompilerGenerated]
		set
		{
			uu5nwIKtj3b = value;
		}
	}

	public double McnOffsetXScene
	{
		[CompilerGenerated]
		get
		{
			return IH7nwyYBLxl;
		}
		[CompilerGenerated]
		set
		{
			IH7nwyYBLxl = value;
		}
	}

	public double McnOffsetYScene
	{
		[CompilerGenerated]
		get
		{
			return kbAnwSknPtu;
		}
		[CompilerGenerated]
		set
		{
			kbAnwSknPtu = value;
		}
	}

	public double ScheduleOffsetXScene
	{
		[CompilerGenerated]
		get
		{
			return CUgnwWLTQ36;
		}
		[CompilerGenerated]
		set
		{
			CUgnwWLTQ36 = value;
		}
	}

	public double ScheduleOffsetYScene
	{
		[CompilerGenerated]
		get
		{
			return qDGnw8t7t1l;
		}
		[CompilerGenerated]
		set
		{
			qDGnw8t7t1l = value;
		}
	}

	public double BoqOffsetXScene
	{
		[CompilerGenerated]
		get
		{
			return NaKnw5KEvOT;
		}
		[CompilerGenerated]
		set
		{
			NaKnw5KEvOT = value;
		}
	}

	public double BoqOffsetYScene
	{
		[CompilerGenerated]
		get
		{
			return oL6nwuSidtB;
		}
		[CompilerGenerated]
		set
		{
			oL6nwuSidtB = value;
		}
	}

	public Dictionary<int, Point> CustomTagOffsetsScene
	{
		[CompilerGenerated]
		get
		{
			return uaanw1CnZ5e;
		}
		[CompilerGenerated]
		set
		{
			uaanw1CnZ5e = value;
		}
	}

	public void IoKnhfyJn4l()
	{
		OnPropertyChanged("GroupHeaderTitle");
		OnPropertyChanged("SectionAndHeightSummary");
		OnPropertyChanged("RebarBriefSummary");
		OnPropertyChanged("StatusBadgeText");
		OnPropertyChanged("HasStatusBadge");
	}

	public void tHBnhIu8juB()
	{
		McdOffsetXScene = 0.0;
		McdOffsetYScene = 0.0;
		ExplodedOffsetXScene = 0.0;
		ExplodedOffsetYScene = 0.0;
		McnOffsetXScene = 0.0;
		McnOffsetYScene = 0.0;
		ScheduleOffsetXScene = 0.0;
		ScheduleOffsetYScene = 0.0;
		BoqOffsetXScene = 0.0;
		BoqOffsetYScene = 0.0;
		CustomTagOffsetsScene?.Clear();
	}

	public void xRVnhy4ALiA(CircularColumnGroupModel circularColumnGroupModel_0)
	{
		if (circularColumnGroupModel_0 == null || this == circularColumnGroupModel_0)
		{
			return;
		}
		circularColumnGroupModel_0.Cover = Cover;
		circularColumnGroupModel_0.LapLengthMultiplier = LapLengthMultiplier;
		circularColumnGroupModel_0.StirrupOffset = StirrupOffset;
		circularColumnGroupModel_0.EnableBeamJointStirrups = EnableBeamJointStirrups;
		circularColumnGroupModel_0.SupportZoneDivisor = SupportZoneDivisor;
		circularColumnGroupModel_0.FoundationHeight = FoundationHeight;
		circularColumnGroupModel_0.SeparateFoundationDowels = SeparateFoundationDowels;
		circularColumnGroupModel_0.DowelHorizontalBend = DowelHorizontalBend;
		circularColumnGroupModel_0.ReverseFoundationDowelBend = ReverseFoundationDowelBend;
		circularColumnGroupModel_0.TopAnchorLength = TopAnchorLength;
		circularColumnGroupModel_0.StirrupZoneRounding = StirrupZoneRounding;
		circularColumnGroupModel_0.CutRebarLapMultiplier = CutRebarLapMultiplier;
		circularColumnGroupModel_0.CutRebarBendMultiplier = CutRebarBendMultiplier;
		circularColumnGroupModel_0.SectionOffsetThreshold = SectionOffsetThreshold;
		circularColumnGroupModel_0.EnableSpliceCrank = EnableSpliceCrank;
		circularColumnGroupModel_0.GroupRebarPerColumn = GroupRebarPerColumn;
		circularColumnGroupModel_0.SpliceCrankOffsetMultiplier = SpliceCrankOffsetMultiplier;
		circularColumnGroupModel_0.SpliceCrankSlope = SpliceCrankSlope;
		circularColumnGroupModel_0.SpiralBaseFinishingTurns = SpiralBaseFinishingTurns;
		circularColumnGroupModel_0.SpiralTopFinishingTurns = SpiralTopFinishingTurns;
		circularColumnGroupModel_0.UseSpiralStirrups = UseSpiralStirrups;
		circularColumnGroupModel_0.CircularStirrupShapeName = CircularStirrupShapeName;
		circularColumnGroupModel_0.SpiralStirrupShapeName = SpiralStirrupShapeName;
		circularColumnGroupModel_0.EnableSoleSplicing = EnableSoleSplicing;
		circularColumnGroupModel_0.SpliceGap = SpliceGap;
		circularColumnGroupModel_0.UseSpliceGapAuto = UseSpliceGapAuto;
		circularColumnGroupModel_0.UseSpliceGapManual = UseSpliceGapManual;
		circularColumnGroupModel_0.EnableAutoPartition = EnableAutoPartition;
		circularColumnGroupModel_0.SelectedLevelParameter = SelectedLevelParameter;
		circularColumnGroupModel_0.SelectedQuantityParameter = SelectedQuantityParameter;
		circularColumnGroupModel_0.SelectedLayerParameter = SelectedLayerParameter;
		circularColumnGroupModel_0.ConcreteGrade = ConcreteGrade;
		circularColumnGroupModel_0.MainSteelGrade = MainSteelGrade;
		circularColumnGroupModel_0.StirrupSteelGrade = StirrupSteelGrade;
		circularColumnGroupModel_0.McdScale = McdScale;
		circularColumnGroupModel_0.McnScale = McnScale;
		circularColumnGroupModel_0.ShowTitleBlock = ShowTitleBlock;
		circularColumnGroupModel_0.ShowMcd = ShowMcd;
		circularColumnGroupModel_0.ShowMcn = ShowMcn;
		circularColumnGroupModel_0.ShowExplodedBars = ShowExplodedBars;
		circularColumnGroupModel_0.ShowSchedule = ShowSchedule;
		circularColumnGroupModel_0.ShowConcreteBoq = ShowConcreteBoq;
		circularColumnGroupModel_0.ShowLinkArrows = ShowLinkArrows;
		circularColumnGroupModel_0.MergeIdenticalStoryMcns = MergeIdenticalStoryMcns;
		circularColumnGroupModel_0.RoundingStepMm = RoundingStepMm;
		for (int i = 0; i < circularColumnGroupModel_0.MainRebarList.Count && i < MainRebarList.Count; i++)
		{
			CircularColumnMainRebarItem circularColumnMainRebarItem = MainRebarList[i];
			CircularColumnMainRebarItem circularColumnMainRebarItem2 = circularColumnGroupModel_0.MainRebarList[i];
			circularColumnMainRebarItem2.Diameter = circularColumnMainRebarItem.Diameter;
			circularColumnMainRebarItem2.TotalQuantity = circularColumnMainRebarItem.TotalQuantity;
			circularColumnMainRebarItem2.IsDowel = circularColumnMainRebarItem.IsDowel;
			circularColumnMainRebarItem2.HasTopAnchor = circularColumnMainRebarItem.HasTopAnchor;
			circularColumnMainRebarItem2.Cover = circularColumnMainRebarItem.Cover;
		}
		for (int j = 0; j < circularColumnGroupModel_0.StirrupList.Count && j < StirrupList.Count; j++)
		{
			CircularColumnStirrupItem circularColumnStirrupItem2 = StirrupList[j];
			CircularColumnStirrupItem circularColumnStirrupItem3 = circularColumnGroupModel_0.StirrupList[j];
			circularColumnStirrupItem3.Diameter = circularColumnStirrupItem2.Diameter;
			circularColumnStirrupItem3.Shape = circularColumnStirrupItem2.Shape;
			circularColumnStirrupItem3.Hook = circularColumnStirrupItem2.Hook;
			circularColumnStirrupItem3.DistributionType = circularColumnStirrupItem2.DistributionType;
			circularColumnStirrupItem3.SpacingSupport = circularColumnStirrupItem2.SpacingSupport;
			circularColumnStirrupItem3.SpacingCenter = circularColumnStirrupItem2.SpacingCenter;
		}
		for (int k = 0; k < circularColumnGroupModel_0.StructuralStirrupList.Count && k < StructuralStirrupList.Count; k++)
		{
			CircularColumnLinkStirrupItem VcBTzii4iE3 = StructuralStirrupList[k];
			CircularColumnLinkStirrupItem npQclOnw7dBsywanZL98 = circularColumnGroupModel_0.StructuralStirrupList[k];
			npQclOnw7dBsywanZL98.Diameter = VcBTzii4iE3.Diameter;
			npQclOnw7dBsywanZL98.Spacing = VcBTzii4iE3.Spacing;
			npQclOnw7dBsywanZL98.FKynwkf2ujH(VcBTzii4iE3.DefinedPairs, VcBTzii4iE3.DefinedPairs.Select(((int, int) p) => VcBTzii4iE3.kPenwagDFdJ(p.Item1, p.Item2)));
		}
		circularColumnGroupModel_0.IoKnhfyJn4l();
	}

	internal static bool wI7EfQhAQeYbPPB7Xumf()
	{
		return z7M919hAwQCZrlEYdt1g == null;
	}
}
