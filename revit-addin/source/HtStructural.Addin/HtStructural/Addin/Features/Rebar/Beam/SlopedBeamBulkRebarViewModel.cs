using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Models;
using HtStructural.Addin.Services;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Beam;

public class SlopedBeamBulkRebarViewModel : ObservableObject
{
	[CompilerGenerated]
	private readonly ObservableCollection<string> oyTejCsaJdy;

	[CompilerGenerated]
	private readonly ObservableCollection<RebarHookType> zyhejiVBQc1;

	[CompilerGenerated]
	private readonly ObservableCollection<object> EJNejeYqnOT;

	private bool CV9ejln4cPI = true;

	private bool w9WejMX8gVV = true;

	private string g1pej9ej3p5;

	private int AXPejxOIk9A = 2;

	private bool nyXejmclUFD;

	private string zLDejjWUhJe;

	private int SjHejNSSJAQ = 2;

	private bool WyEejcJD2jB;

	private string GC1ejTgA82F;

	private int EY8ej33tKul = 2;

	private bool s6BejZeHT2D = true;

	private bool jXiejP4nSfS = true;

	private string LW0ejRcUYC9;

	private int w1JejJC6hkR = 2;

	private bool sfSejDshswG;

	private string nheejbSYSOg;

	private int MNNejvc1okU = 2;

	private bool gy7ejBdpByu;

	private string NWIejGtqAON;

	private int nGuejh69Dg8 = 2;

	private bool jZmejwTJWWs = true;

	private bool pn5ejQSilxm = true;

	private string qWlej66vQDP;

	private int I2Oejr6A7Mu = 2;

	private bool UqOejX3VodJ;

	private string pOfej0Un8On;

	private int SXqej2AUwwF = 2;

	private bool bbeejfLp0xt = true;

	private bool xY5ejINdn5J = true;

	private string JRyejy27QYw;

	private int Uc6ejSsnHpa = 2;

	private bool Hl0ejWEvbPR;

	private string YpNej8uormn;

	private int hkRej5FeNqq = 2;

	private bool r5gejuI5goE = true;

	private double yiAej1n47GX = 2000.0;

	private bool Cc6ej7PjafS = true;

	private string mAjejOgB0EJ;

	private RebarHookType PrXejqdvk8H;

	private StirrupDistributionType lcLejgt98Hi = StirrupDistributionType.Files3Zone;

	private double JPvejaBPBm2 = 100.0;

	private double PndejKx4QLb = 200.0;

	private bool piTejEOyx79 = true;

	private double NULej4nqS8y = 2000.0;

	private double Awfejo1PK5q = 150.0;

	private string X4nejkjxtaZ = "";

	private RebarHookType LXTejASD9jB;

	private bool CNeejFglv21;

	private double fXVejYoH2vG = 40.0;

	private double Vmoejdg4duk = 40.0;

	private double T7pejpugeVP = 50.0;

	private double RBsejtvrYMa = 4.0;

	private double S7vejzxLQys = 6.0;

	[CompilerGenerated]
	private readonly ObservableCollection<SlopedBeamGroup> fsheNVyq9uv = new ObservableCollection<SlopedBeamGroup>();

	[CompilerGenerated]
	private readonly ObservableCollection<SlopedBeamLevelGroupItem> wCVeNnfkAob = new ObservableCollection<SlopedBeamLevelGroupItem>();

	private bool vfReNsGgjcn = true;

	private bool joPeNH8VltS = true;

	private bool Rv0eNUlRWEk = true;

	private bool MoFeNLvL2TI = true;

	private bool GL9eNCy3lYC;

	private double ugYeNi9FbX6 = 100.0;

	private bool kwteNeOv7qb;

	private double h69eNlSfU6G = 100.0;

	private bool FQaeNMq2eht;

	private double pwaeN913xbP = 1000.0;

	private double ceyeNxU0CFt = 5000.0;

	private bool s8TeNmXIBc4;

	private bool Y8ZeNjIX0jv;

	private bool lDceNNaVBKf;

	private string bvmeNcm58wu = "";

	[CompilerGenerated]
	private readonly ICommand Ci4eNTWaiWb;

	[CompilerGenerated]
	private readonly ICommand YuReN3YInB6;

	[CompilerGenerated]
	private readonly ICommand j6GeNZFkh1B;

	[CompilerGenerated]
	private readonly ICommand ClxeNP5Eir2;

	[CompilerGenerated]
	private readonly ICommand nGveNRnnp2Z;

	[CompilerGenerated]
	private Action<SlopedBeamBulkRebarViewModel> Mj3eNJwitQQ;

	[CompilerGenerated]
	private bool DG0eND9wriY;

	[CompilerGenerated]
	private readonly ICommand WL6eNbR9fTD;

	[CompilerGenerated]
	private readonly ICommand AhAeNvYdMbA;

	private string oY5eNBtjNnh;

	[CompilerGenerated]
	private readonly ObservableCollection<string> LWBeNGZtSws = new ObservableCollection<string>();

	private string r8DeNhxl2AU;

	private string sNYeNwLUxjW;

	private bool T5HeNQu7oiY;

	[CompilerGenerated]
	private readonly ICommand efReN6u2shy;

	[CompilerGenerated]
	private readonly ICommand q48eNr3wAsH;

	[CompilerGenerated]
	private readonly ICommand cTceNXyeiZU;

	private static object X1h7xeQxeOVb58prS6Jb;

	public ObservableCollection<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return oyTejCsaJdy;
		}
	}

	public ObservableCollection<RebarHookType> StirrupHookTypes
	{
		[CompilerGenerated]
		get
		{
			return zyhejiVBQc1;
		}
	}

	public ObservableCollection<object> StirrupDistributionTypes
	{
		[CompilerGenerated]
		get
		{
			return EJNejeYqnOT;
		}
	}

	public bool ApplyTopMain
	{
		get
		{
			return CV9ejln4cPI;
		}
		set
		{
			CV9ejln4cPI = value;
			OnPropertyChanged("ApplyTopMain");
		}
	}

	public bool IsTopMainL1
	{
		get
		{
			return w9WejMX8gVV;
		}
		set
		{
			w9WejMX8gVV = value;
			OnPropertyChanged("IsTopMainL1");
		}
	}

	public string TopMainL1Diameter
	{
		get
		{
			return g1pej9ej3p5;
		}
		set
		{
			g1pej9ej3p5 = value;
			OnPropertyChanged("TopMainL1Diameter");
		}
	}

	public int TopMainL1Quantity
	{
		get
		{
			return AXPejxOIk9A;
		}
		set
		{
			AXPejxOIk9A = value;
			OnPropertyChanged("TopMainL1Quantity");
		}
	}

	public bool IsTopMainL2
	{
		get
		{
			return nyXejmclUFD;
		}
		set
		{
			nyXejmclUFD = value;
			OnPropertyChanged("IsTopMainL2");
		}
	}

	public string TopMainL2Diameter
	{
		get
		{
			return zLDejjWUhJe;
		}
		set
		{
			zLDejjWUhJe = value;
			OnPropertyChanged("TopMainL2Diameter");
		}
	}

	public int TopMainL2Quantity
	{
		get
		{
			return SjHejNSSJAQ;
		}
		set
		{
			SjHejNSSJAQ = value;
			OnPropertyChanged("TopMainL2Quantity");
		}
	}

	public bool IsTopMainL3
	{
		get
		{
			return WyEejcJD2jB;
		}
		set
		{
			WyEejcJD2jB = value;
			OnPropertyChanged("IsTopMainL3");
		}
	}

	public string TopMainL3Diameter
	{
		get
		{
			return GC1ejTgA82F;
		}
		set
		{
			GC1ejTgA82F = value;
			OnPropertyChanged("TopMainL3Diameter");
		}
	}

	public int TopMainL3Quantity
	{
		get
		{
			return EY8ej33tKul;
		}
		set
		{
			EY8ej33tKul = value;
			OnPropertyChanged("TopMainL3Quantity");
		}
	}

	public bool ApplyBottomMain
	{
		get
		{
			return s6BejZeHT2D;
		}
		set
		{
			s6BejZeHT2D = value;
			OnPropertyChanged("ApplyBottomMain");
		}
	}

	public bool IsBottomMainL1
	{
		get
		{
			return jXiejP4nSfS;
		}
		set
		{
			jXiejP4nSfS = value;
			OnPropertyChanged("IsBottomMainL1");
		}
	}

	public string BottomMainL1Diameter
	{
		get
		{
			return LW0ejRcUYC9;
		}
		set
		{
			LW0ejRcUYC9 = value;
			OnPropertyChanged("BottomMainL1Diameter");
		}
	}

	public int BottomMainL1Quantity
	{
		get
		{
			return w1JejJC6hkR;
		}
		set
		{
			w1JejJC6hkR = value;
			OnPropertyChanged("BottomMainL1Quantity");
		}
	}

	public bool IsBottomMainL2
	{
		get
		{
			return sfSejDshswG;
		}
		set
		{
			sfSejDshswG = value;
			OnPropertyChanged("IsBottomMainL2");
		}
	}

	public string BottomMainL2Diameter
	{
		get
		{
			return nheejbSYSOg;
		}
		set
		{
			nheejbSYSOg = value;
			OnPropertyChanged("BottomMainL2Diameter");
		}
	}

	public int BottomMainL2Quantity
	{
		get
		{
			return MNNejvc1okU;
		}
		set
		{
			MNNejvc1okU = value;
			OnPropertyChanged("BottomMainL2Quantity");
		}
	}

	public bool IsBottomMainL3
	{
		get
		{
			return gy7ejBdpByu;
		}
		set
		{
			gy7ejBdpByu = value;
			OnPropertyChanged("IsBottomMainL3");
		}
	}

	public string BottomMainL3Diameter
	{
		get
		{
			return NWIejGtqAON;
		}
		set
		{
			NWIejGtqAON = value;
			OnPropertyChanged("BottomMainL3Diameter");
		}
	}

	public int BottomMainL3Quantity
	{
		get
		{
			return nGuejh69Dg8;
		}
		set
		{
			nGuejh69Dg8 = value;
			OnPropertyChanged("BottomMainL3Quantity");
		}
	}

	public bool ApplyTopAdd
	{
		get
		{
			return jZmejwTJWWs;
		}
		set
		{
			jZmejwTJWWs = value;
			OnPropertyChanged("ApplyTopAdd");
		}
	}

	public bool IsTopAddL1
	{
		get
		{
			return pn5ejQSilxm;
		}
		set
		{
			pn5ejQSilxm = value;
			OnPropertyChanged("IsTopAddL1");
		}
	}

	public string TopAddL1Diameter
	{
		get
		{
			return qWlej66vQDP;
		}
		set
		{
			qWlej66vQDP = value;
			OnPropertyChanged("TopAddL1Diameter");
		}
	}

	public int TopAddL1Quantity
	{
		get
		{
			return I2Oejr6A7Mu;
		}
		set
		{
			I2Oejr6A7Mu = value;
			OnPropertyChanged("TopAddL1Quantity");
		}
	}

	public bool IsTopAddL2
	{
		get
		{
			return UqOejX3VodJ;
		}
		set
		{
			UqOejX3VodJ = value;
			OnPropertyChanged("IsTopAddL2");
		}
	}

	public string TopAddL2Diameter
	{
		get
		{
			return pOfej0Un8On;
		}
		set
		{
			pOfej0Un8On = value;
			OnPropertyChanged("TopAddL2Diameter");
		}
	}

	public int TopAddL2Quantity
	{
		get
		{
			return SXqej2AUwwF;
		}
		set
		{
			SXqej2AUwwF = value;
			OnPropertyChanged("TopAddL2Quantity");
		}
	}

	public bool ApplyBottomAdd
	{
		get
		{
			return bbeejfLp0xt;
		}
		set
		{
			bbeejfLp0xt = value;
			OnPropertyChanged("ApplyBottomAdd");
		}
	}

	public bool IsBottomAddL1
	{
		get
		{
			return xY5ejINdn5J;
		}
		set
		{
			xY5ejINdn5J = value;
			OnPropertyChanged("IsBottomAddL1");
		}
	}

	public string BottomAddL1Diameter
	{
		get
		{
			return JRyejy27QYw;
		}
		set
		{
			JRyejy27QYw = value;
			OnPropertyChanged("BottomAddL1Diameter");
		}
	}

	public int BottomAddL1Quantity
	{
		get
		{
			return Uc6ejSsnHpa;
		}
		set
		{
			Uc6ejSsnHpa = value;
			OnPropertyChanged("BottomAddL1Quantity");
		}
	}

	public bool IsBottomAddL2
	{
		get
		{
			return Hl0ejWEvbPR;
		}
		set
		{
			Hl0ejWEvbPR = value;
			OnPropertyChanged("IsBottomAddL2");
		}
	}

	public string BottomAddL2Diameter
	{
		get
		{
			return YpNej8uormn;
		}
		set
		{
			YpNej8uormn = value;
			OnPropertyChanged("BottomAddL2Diameter");
		}
	}

	public int BottomAddL2Quantity
	{
		get
		{
			return hkRej5FeNqq;
		}
		set
		{
			hkRej5FeNqq = value;
			OnPropertyChanged("BottomAddL2Quantity");
		}
	}

	public bool IsLimitAddRebar
	{
		get
		{
			return r5gejuI5goE;
		}
		set
		{
			r5gejuI5goE = value;
			OnPropertyChanged("IsLimitAddRebar");
		}
	}

	public double AddRebarLimit
	{
		get
		{
			return yiAej1n47GX;
		}
		set
		{
			yiAej1n47GX = value;
			OnPropertyChanged("AddRebarLimit");
		}
	}

	public bool ApplyStirrup
	{
		get
		{
			return Cc6ej7PjafS;
		}
		set
		{
			Cc6ej7PjafS = value;
			OnPropertyChanged("ApplyStirrup");
		}
	}

	public string StirrupDiameter
	{
		get
		{
			return mAjejOgB0EJ;
		}
		set
		{
			mAjejOgB0EJ = value;
			OnPropertyChanged("StirrupDiameter");
		}
	}

	public RebarHookType StirrupHook
	{
		get
		{
			return PrXejqdvk8H;
		}
		set
		{
			PrXejqdvk8H = value;
			OnPropertyChanged("StirrupHook");
		}
	}

	public StirrupDistributionType StirrupDistribution
	{
		get
		{
			return lcLejgt98Hi;
		}
		set
		{
			lcLejgt98Hi = value;
			OnPropertyChanged("StirrupDistribution");
		}
	}

	public double StirrupSpacingSupport
	{
		get
		{
			return JPvejaBPBm2;
		}
		set
		{
			JPvejaBPBm2 = value;
			OnPropertyChanged("StirrupSpacingSupport");
		}
	}

	public double StirrupSpacingCenter
	{
		get
		{
			return PndejKx4QLb;
		}
		set
		{
			PndejKx4QLb = value;
			OnPropertyChanged("StirrupSpacingCenter");
		}
	}

	public bool IsSmartStirrup
	{
		get
		{
			return piTejEOyx79;
		}
		set
		{
			piTejEOyx79 = value;
			OnPropertyChanged("IsSmartStirrup");
		}
	}

	public double SmartStirrupLimit
	{
		get
		{
			return NULej4nqS8y;
		}
		set
		{
			NULej4nqS8y = value;
			OnPropertyChanged("SmartStirrupLimit");
		}
	}

	public double SmartStirrupSpacing
	{
		get
		{
			return Awfejo1PK5q;
		}
		set
		{
			Awfejo1PK5q = value;
			OnPropertyChanged("SmartStirrupSpacing");
		}
	}

	public string VerticalStirrupIndices
	{
		get
		{
			return X4nejkjxtaZ;
		}
		set
		{
			X4nejkjxtaZ = value;
			OnPropertyChanged("VerticalStirrupIndices");
		}
	}

	public RebarHookType StructuralStirrupHook
	{
		get
		{
			return LXTejASD9jB;
		}
		set
		{
			LXTejASD9jB = value;
			OnPropertyChanged("StructuralStirrupHook");
		}
	}

	public bool AnchorAtBeamHeight
	{
		get
		{
			return CNeejFglv21;
		}
		set
		{
			CNeejFglv21 = value;
			OnPropertyChanged("AnchorAtBeamHeight");
		}
	}

	public double TopAnchorMultiplier
	{
		get
		{
			return fXVejYoH2vG;
		}
		set
		{
			fXVejYoH2vG = value;
			OnPropertyChanged("TopAnchorMultiplier");
		}
	}

	public double BottomAnchorMultiplier
	{
		get
		{
			return Vmoejdg4duk;
		}
		set
		{
			Vmoejdg4duk = value;
			OnPropertyChanged("BottomAnchorMultiplier");
		}
	}

	public double ConcreteCover
	{
		get
		{
			return T7pejpugeVP;
		}
		set
		{
			T7pejpugeVP = value;
			OnPropertyChanged("ConcreteCover");
		}
	}

	public double SupportReinforcementDivisor
	{
		get
		{
			return RBsejtvrYMa;
		}
		set
		{
			RBsejtvrYMa = value;
			OnPropertyChanged("SupportReinforcementDivisor");
		}
	}

	public double MidspanReinforcementDivisor
	{
		get
		{
			return S7vejzxLQys;
		}
		set
		{
			S7vejzxLQys = value;
			OnPropertyChanged("MidspanReinforcementDivisor");
		}
	}

	public ObservableCollection<SlopedBeamGroup> BeamGroups
	{
		[CompilerGenerated]
		get
		{
			return fsheNVyq9uv;
		}
	}

	public ObservableCollection<SlopedBeamLevelGroupItem> LevelGroups
	{
		[CompilerGenerated]
		get
		{
			return wCVeNnfkAob;
		}
	}

	public bool Filter1Span2Col
	{
		get
		{
			return vfReNsGgjcn;
		}
		set
		{
			vfReNsGgjcn = value;
			OnPropertyChanged("Filter1Span2Col");
			pwkem1bUv10();
		}
	}

	public bool Filter1Span2Beam
	{
		get
		{
			return joPeNH8VltS;
		}
		set
		{
			joPeNH8VltS = value;
			OnPropertyChanged("Filter1Span2Beam");
			pwkem1bUv10();
		}
	}

	public bool FilterMultiBeamOnly
	{
		get
		{
			return Rv0eNUlRWEk;
		}
		set
		{
			Rv0eNUlRWEk = value;
			OnPropertyChanged("FilterMultiBeamOnly");
			pwkem1bUv10();
		}
	}

	public bool FilterMultiMixed
	{
		get
		{
			return MoFeNLvL2TI;
		}
		set
		{
			MoFeNLvL2TI = value;
			OnPropertyChanged("FilterMultiMixed");
			pwkem1bUv10();
		}
	}

	public bool FilterWidthMinEnabled
	{
		get
		{
			return GL9eNCy3lYC;
		}
		set
		{
			GL9eNCy3lYC = value;
			OnPropertyChanged("FilterWidthMinEnabled");
			pwkem1bUv10();
		}
	}

	public double FilterWidthMin
	{
		get
		{
			return ugYeNi9FbX6;
		}
		set
		{
			ugYeNi9FbX6 = value;
			OnPropertyChanged("FilterWidthMin");
			pwkem1bUv10();
		}
	}

	public bool FilterWidthMaxEnabled
	{
		get
		{
			return kwteNeOv7qb;
		}
		set
		{
			kwteNeOv7qb = value;
			OnPropertyChanged("FilterWidthMaxEnabled");
			pwkem1bUv10();
		}
	}

	public double FilterWidthMax
	{
		get
		{
			return h69eNlSfU6G;
		}
		set
		{
			h69eNlSfU6G = value;
			OnPropertyChanged("FilterWidthMax");
			pwkem1bUv10();
		}
	}

	public bool FilterLengthRangeEnabled
	{
		get
		{
			return FQaeNMq2eht;
		}
		set
		{
			FQaeNMq2eht = value;
			OnPropertyChanged("FilterLengthRangeEnabled");
			pwkem1bUv10();
		}
	}

	public double FilterLengthMin
	{
		get
		{
			return pwaeN913xbP;
		}
		set
		{
			pwaeN913xbP = value;
			OnPropertyChanged("FilterLengthMin");
			pwkem1bUv10();
		}
	}

	public double FilterLengthMax
	{
		get
		{
			return ceyeNxU0CFt;
		}
		set
		{
			ceyeNxU0CFt = value;
			OnPropertyChanged("FilterLengthMax");
			pwkem1bUv10();
		}
	}

	public bool FilterAlreadyConfigured
	{
		get
		{
			return s8TeNmXIBc4;
		}
		set
		{
			s8TeNmXIBc4 = value;
			OnPropertyChanged("FilterAlreadyConfigured");
			pwkem1bUv10();
		}
	}

	public bool FilterNotConfigured
	{
		get
		{
			return Y8ZeNjIX0jv;
		}
		set
		{
			Y8ZeNjIX0jv = value;
			OnPropertyChanged("FilterNotConfigured");
			pwkem1bUv10();
		}
	}

	public string BeamCountText
	{
		get
		{
			return bvmeNcm58wu;
		}
		set
		{
			bvmeNcm58wu = value;
			OnPropertyChanged("BeamCountText");
		}
	}

	public ICommand SelectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return Ci4eNTWaiWb;
		}
	}

	public ICommand UnselectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return YuReN3YInB6;
		}
	}

	public ICommand BrowseConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return j6GeNZFkh1B;
		}
	}

	public ICommand ImportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return ClxeNP5Eir2;
		}
	}

	public ICommand ExportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return nGveNRnnp2Z;
		}
	}

	public Action<SlopedBeamBulkRebarViewModel> OnApply
	{
		[CompilerGenerated]
		get
		{
			return Mj3eNJwitQQ;
		}
		[CompilerGenerated]
		set
		{
			Mj3eNJwitQQ = value;
		}
	}

	public bool IsConfirmed
	{
		[CompilerGenerated]
		get
		{
			return DG0eND9wriY;
		}
		[CompilerGenerated]
		private set
		{
			DG0eND9wriY = value;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return WL6eNbR9fTD;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return AhAeNvYdMbA;
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return oY5eNBtjNnh;
		}
		set
		{
			oY5eNBtjNnh = value;
			OnPropertyChanged("ConfigFolderPath");
			flcemOTI2Zk();
			aONem4pRaAP();
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return LWBeNGZtSws;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return r8DeNhxl2AU;
		}
		set
		{
			if (!(r8DeNhxl2AU != value))
			{
				return;
			}
			r8DeNhxl2AU = value;
			OnPropertyChanged("SelectedConfigItem");
			if (string.IsNullOrEmpty(value))
			{
				return;
			}
			SelectedConfigName = value;
			if (!T5HeNQu7oiY && !string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
			{
				string text = Path.Combine(ConfigFolderPath, value + ".quickcfg");
				if (File.Exists(text))
				{
					N7Lemo0cktM(text);
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return sNYeNwLUxjW;
		}
		set
		{
			if (sNYeNwLUxjW != value)
			{
				sNYeNwLUxjW = value;
				OnPropertyChanged("SelectedConfigName");
			}
		}
	}

	public ICommand AddConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return efReN6u2shy;
		}
	}

	public ICommand SaveConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return q48eNr3wAsH;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return cTceNXyeiZU;
		}
	}

	public void pwkem1bUv10()
	{
		lDceNNaVBKf = true;
		try
		{
			LevelGroups.Clear();
			foreach (IGrouping<string, SlopedBeamGroup> item in from g in BeamGroups.Where((SlopedBeamGroup slopedBeamGroup_0) =>
				{
					if (FilterWidthMinEnabled && !(slopedBeamGroup_0.Width >= FilterWidthMin))
					{
						return false;
					}
					if (FilterWidthMaxEnabled && slopedBeamGroup_0.Width > FilterWidthMax)
					{
						return false;
					}
					if (FilterLengthRangeEnabled && (slopedBeamGroup_0.Spans.Sum((SlopedBeamSpan s) => s.ActualLength) <= FilterLengthMin || slopedBeamGroup_0.Spans.Sum((SlopedBeamSpan s) => s.ActualLength) >= FilterLengthMax))
					{
						return false;
					}
					bool flag = slopedBeamGroup_0.RebarSets != null && slopedBeamGroup_0.RebarSets.Count > 0;
					if (FilterAlreadyConfigured & flag)
					{
						return false;
					}
					return (!FilterNotConfigured || flag) ? true : false;
				}).ToList()
				group g by g.LevelName ?? "Unknown" into g
				orderby g.Key
				select g)
			{
				SlopedBeamLevelGroupItem slopedBeamLevelGroupItem2 = new SlopedBeamLevelGroupItem
				{
					LevelName = item.Key
				};
				foreach (SlopedBeamGroup item2 in item)
				{
					slopedBeamLevelGroupItem2.Groups.Add(new SlopedBeamGroupItem
					{
						Model = item2
					});
				}
				LevelGroups.Add(slopedBeamLevelGroupItem2);
			}
			he6em7rULln();
		}
		finally
		{
			lDceNNaVBKf = false;
		}
	}

	public void he6em7rULln()
	{
		int num = 0;
		int num2 = 0;
		foreach (SlopedBeamLevelGroupItem levelGroup in LevelGroups)
		{
			foreach (SlopedBeamGroupItem group in levelGroup.Groups)
			{
				num++;
				if (group.IsSelected)
				{
					num2++;
				}
			}
		}
		BeamCountText = $"Da chon {num2} / {num} dam";
	}

	public SlopedBeamBulkRebarViewModel(ObservableCollection<string> observableCollection_5, ObservableCollection<RebarHookType> observableCollection_6, ObservableCollection<object> observableCollection_7, ObservableCollection<SlopedBeamGroup> observableCollection_8)
	{
		oyTejCsaJdy = observableCollection_5;
		zyhejiVBQc1 = observableCollection_6;
		EJNejeYqnOT = observableCollection_7;
		foreach (SlopedBeamGroup item in observableCollection_8)
		{
			BeamGroups.Add(item);
		}
		TopMainL1Diameter = observableCollection_5.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_5.FirstOrDefault();
		TopMainL2Diameter = observableCollection_5.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_5.FirstOrDefault();
		TopMainL3Diameter = observableCollection_5.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_5.FirstOrDefault();
		BottomMainL1Diameter = observableCollection_5.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_5.FirstOrDefault();
		BottomMainL2Diameter = observableCollection_5.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_5.FirstOrDefault();
		BottomMainL3Diameter = observableCollection_5.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_5.FirstOrDefault();
		TopAddL1Diameter = observableCollection_5.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_5.FirstOrDefault();
		BottomAddL1Diameter = observableCollection_5.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_5.FirstOrDefault();
		TopAddL2Diameter = observableCollection_5.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_5.FirstOrDefault();
		BottomAddL2Diameter = observableCollection_5.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_5.FirstOrDefault();
		StirrupDiameter = observableCollection_5.FirstOrDefault((string d) => d.Contains("8") || d.Contains("6")) ?? observableCollection_5.FirstOrDefault();
		Ci4eNTWaiWb = new BeamRelayCommand((object object_2) =>
		{
			foreach (SlopedBeamLevelGroupItem levelGroup in LevelGroups)
			{
				levelGroup.IsSelected = true;
			}
			he6em7rULln();
		});
		YuReN3YInB6 = new BeamRelayCommand((object object_2) =>
		{
			foreach (SlopedBeamLevelGroupItem levelGroup2 in LevelGroups)
			{
				levelGroup2.IsSelected = false;
			}
			he6em7rULln();
		});
		WL6eNbR9fTD = new BeamRelayCommand((object object_2) =>
		{
			IsConfirmed = true;
			x3xemKtnu7w();
			OnApply?.Invoke(this);
		});
		AhAeNvYdMbA = new BeamRelayCommand((object object_2) =>
		{
			IsConfirmed = false;
			(object_2 as Window)?.Close();
		});
		j6GeNZFkh1B = new BeamRelayCommand((object object_2) =>
		{
			zIcemkcFlxt();
		});
		ClxeNP5Eir2 = new BeamRelayCommand((object object_2) =>
		{
			vrlemAxRpYJ();
		});
		nGveNRnnp2Z = new BeamRelayCommand((object object_2) =>
		{
			cMPemFZbPLw();
		});
		efReN6u2shy = new BeamRelayCommand((object object_2) =>
		{
			xkCemqbJgm8();
		});
		q48eNr3wAsH = new BeamRelayCommand((object object_2) =>
		{
			YkmemgLPN6m();
		});
		cTceNXyeiZU = new BeamRelayCommand((object object_2) =>
		{
			Cvwema2pGsw();
		});
		pwkem1bUv10();
	}

	public void flcemOTI2Zk()
	{
		T5HeNQu7oiY = true;
		try
		{
			string selectedConfigName = SelectedConfigName;
			SavedConfigs.Clear();
			if (!string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
			{
				string[] files = Directory.GetFiles(ConfigFolderPath, "*.quickcfg");
				foreach (string path in files)
				{
					SavedConfigs.Add(Path.GetFileNameWithoutExtension(path));
				}
			}
			if (!SavedConfigs.Contains(selectedConfigName))
			{
				if (SavedConfigs.Count > 0)
				{
					SelectedConfigName = SavedConfigs[0];
				}
			}
			else
			{
				SelectedConfigName = selectedConfigName;
			}
		}
		catch
		{
		}
		finally
		{
			T5HeNQu7oiY = false;
		}
	}

	private void xkCemqbJgm8()
	{
		if (!string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
		{
			if (!string.IsNullOrWhiteSpace(SelectedConfigName))
			{
				try
				{
					string string_ = Path.Combine(ConfigFolderPath, SelectedConfigName + ".quickcfg");
					GiSemE7uS7I(string_);
					flcemOTI2Zk();
					SelectedConfigItem = SelectedConfigName;
					System.Windows.MessageBox.Show("Da them cau hinh '" + SelectedConfigName + "' thanh cong.", "Thong bao");
					return;
				}
				catch (Exception ex)
				{
					System.Windows.MessageBox.Show("Loi: " + ex.Message);
					return;
				}
			}
			System.Windows.MessageBox.Show("Vui long nhap ten template.", "Thong bao");
		}
		else
		{
			System.Windows.MessageBox.Show("Vui long chon thu muc cau hinh hop le truoc.", "Thong bao");
		}
	}

	private void YkmemgLPN6m()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			System.Windows.MessageBox.Show("Vui long chon thu muc cau hinh hop le truoc.", "Thong bao");
			return;
		}
		string text = SelectedConfigItem;
		if (string.IsNullOrEmpty(text))
		{
			text = SelectedConfigName;
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			try
			{
				string string_ = Path.Combine(ConfigFolderPath, text + ".quickcfg");
				GiSemE7uS7I(string_);
				flcemOTI2Zk();
				SelectedConfigItem = text;
				System.Windows.MessageBox.Show("Da cap nhat cau hinh '" + text + "' thanh cong.", "Thong bao");
				return;
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show("Loi: " + ex.Message);
				return;
			}
		}
		System.Windows.MessageBox.Show("Vui long chon hoac nhap ten template can cap nhat.", "Thong bao");
	}

	private void Cvwema2pGsw()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath) || string.IsNullOrEmpty(SelectedConfigItem) || System.Windows.MessageBox.Show("Ban co chac muon xoa cau hinh '" + SelectedConfigItem + "'?", "Xac nhan", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			string path = Path.Combine(ConfigFolderPath, SelectedConfigItem + ".quickcfg");
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			flcemOTI2Zk();
			SelectedConfigItem = SavedConfigs.FirstOrDefault();
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Loi: " + ex.Message);
		}
	}

	public void x3xemKtnu7w()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			return;
		}
		try
		{
			string string_ = Path.Combine(ConfigFolderPath, "SlopedBeamQuickLayoutSettings.json");
			GiSemE7uS7I(string_);
		}
		catch
		{
		}
	}

	public void GiSemE7uS7I(string string_16)
	{
		try
		{
			if (File.Exists(string_16))
			{
				File.Delete(string_16);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				["ApplyTopMain"] = ApplyTopMain,
				["IsTopMainL1"] = IsTopMainL1,
				["TopMainL1Diameter"] = TopMainL1Diameter ?? "",
				["TopMainL1Quantity"] = TopMainL1Quantity,
				["IsTopMainL2"] = IsTopMainL2,
				["TopMainL2Diameter"] = TopMainL2Diameter ?? "",
				["TopMainL2Quantity"] = TopMainL2Quantity,
				["IsTopMainL3"] = IsTopMainL3,
				["TopMainL3Diameter"] = TopMainL3Diameter ?? "",
				["TopMainL3Quantity"] = TopMainL3Quantity,
				["ApplyBottomMain"] = ApplyBottomMain,
				["IsBottomMainL1"] = IsBottomMainL1,
				["BottomMainL1Diameter"] = BottomMainL1Diameter ?? "",
				["BottomMainL1Quantity"] = BottomMainL1Quantity,
				["IsBottomMainL2"] = IsBottomMainL2,
				["BottomMainL2Diameter"] = BottomMainL2Diameter ?? "",
				["BottomMainL2Quantity"] = BottomMainL2Quantity,
				["IsBottomMainL3"] = IsBottomMainL3,
				["BottomMainL3Diameter"] = BottomMainL3Diameter ?? "",
				["BottomMainL3Quantity"] = BottomMainL3Quantity,
				["ApplyTopAdd"] = ApplyTopAdd,
				["IsTopAddL1"] = IsTopAddL1,
				["TopAddL1Diameter"] = TopAddL1Diameter ?? "",
				["TopAddL1Quantity"] = TopAddL1Quantity,
				["IsTopAddL2"] = IsTopAddL2,
				["TopAddL2Diameter"] = TopAddL2Diameter ?? "",
				["TopAddL2Quantity"] = TopAddL2Quantity,
				["ApplyBottomAdd"] = ApplyBottomAdd,
				["IsBottomAddL1"] = IsBottomAddL1,
				["BottomAddL1Diameter"] = BottomAddL1Diameter ?? "",
				["BottomAddL1Quantity"] = BottomAddL1Quantity,
				["IsBottomAddL2"] = IsBottomAddL2,
				["BottomAddL2Diameter"] = BottomAddL2Diameter ?? "",
				["BottomAddL2Quantity"] = BottomAddL2Quantity,
				["IsLimitAddRebar"] = IsLimitAddRebar,
				["AddRebarLimit"] = AddRebarLimit,
				["ApplyStirrup"] = ApplyStirrup,
				["StirrupDiameter"] = StirrupDiameter ?? ""
			};
			RebarHookType stirrupHook = StirrupHook;
			object obj;
			if (stirrupHook == null)
			{
				obj = null;
			}
			else
			{
				obj = stirrupHook.Name;
				if (obj != null)
				{
					goto IL_03b9;
				}
			}
			obj = "";
			goto IL_03b9;
			IL_04cc:
			object obj2;
			dictionary["StructuralStirrupHook"] = obj2;
			dictionary["AnchorAtBeamHeight"] = AnchorAtBeamHeight;
			dictionary["TopAnchorMultiplier"] = TopAnchorMultiplier;
			dictionary["BottomAnchorMultiplier"] = BottomAnchorMultiplier;
			dictionary["ConcreteCover"] = ConcreteCover;
			dictionary["SupportReinforcementDivisor"] = SupportReinforcementDivisor;
			dictionary["MidspanReinforcementDivisor"] = MidspanReinforcementDivisor;
			dictionary["LastSaved"] = DateTime.Now.ToString("o");
			string contents = JsonSerializerHelper.McUnYeWLV6q(dictionary);
			File.WriteAllText(string_16, contents);
			return;
			IL_03b9:
			dictionary["StirrupHook"] = obj;
			dictionary["StirrupSpacingSupport"] = StirrupSpacingSupport;
			dictionary["StirrupSpacingCenter"] = StirrupSpacingCenter;
			dictionary["StirrupDistribution"] = StirrupDistribution.ToString();
			dictionary["IsSmartStirrup"] = IsSmartStirrup;
			dictionary["SmartStirrupLimit"] = SmartStirrupLimit;
			dictionary["SmartStirrupSpacing"] = SmartStirrupSpacing;
			dictionary["VerticalStirrupIndices"] = VerticalStirrupIndices ?? "";
			RebarHookType structuralStirrupHook = StructuralStirrupHook;
			if (structuralStirrupHook == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = structuralStirrupHook.Name;
				if (obj2 != null)
				{
					goto IL_04cc;
				}
			}
			obj2 = "";
			goto IL_04cc;
		}
		catch
		{
		}
	}

	public void aONem4pRaAP()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			return;
		}
		try
		{
			string string_ = Path.Combine(ConfigFolderPath, "SlopedBeamQuickLayoutSettings.json");
			N7Lemo0cktM(string_);
		}
		catch
		{
		}
	}

	public void N7Lemo0cktM(string string_16)
	{
		if (!File.Exists(string_16))
		{
			return;
		}
		try
		{
			Dictionary<string, JsonElement> dictionary = JsonSerializerHelper.CwHnY9x7SMF(File.ReadAllText(string_16));
			if (dictionary == null)
			{
				return;
			}
			if (dictionary.ContainsKey("ApplyTopMain"))
			{
				ApplyTopMain = dictionary["ApplyTopMain"].ToString() == "True";
			}
			if (dictionary.ContainsKey("IsTopMainL1"))
			{
				IsTopMainL1 = dictionary["IsTopMainL1"].ToString() == "True";
			}
			if (dictionary.ContainsKey("TopMainL1Diameter"))
			{
				string text = dictionary["TopMainL1Diameter"].ToString();
				if (BarDiameters.Contains(text))
				{
					TopMainL1Diameter = text;
				}
			}
			if (dictionary.ContainsKey("TopMainL1Quantity"))
			{
				int.TryParse(dictionary["TopMainL1Quantity"].ToString(), out AXPejxOIk9A);
			}
			if (dictionary.ContainsKey("IsTopMainL2"))
			{
				IsTopMainL2 = dictionary["IsTopMainL2"].ToString() == "True";
			}
			if (dictionary.ContainsKey("TopMainL2Diameter"))
			{
				string text2 = dictionary["TopMainL2Diameter"].ToString();
				if (BarDiameters.Contains(text2))
				{
					TopMainL2Diameter = text2;
				}
			}
			if (dictionary.ContainsKey("TopMainL2Quantity"))
			{
				int.TryParse(dictionary["TopMainL2Quantity"].ToString(), out SjHejNSSJAQ);
			}
			if (dictionary.ContainsKey("IsTopMainL3"))
			{
				IsTopMainL3 = dictionary["IsTopMainL3"].ToString() == "True";
			}
			if (dictionary.ContainsKey("TopMainL3Diameter"))
			{
				string text3 = dictionary["TopMainL3Diameter"].ToString();
				if (BarDiameters.Contains(text3))
				{
					TopMainL3Diameter = text3;
				}
			}
			if (dictionary.ContainsKey("TopMainL3Quantity"))
			{
				int.TryParse(dictionary["TopMainL3Quantity"].ToString(), out EY8ej33tKul);
			}
			if (dictionary.ContainsKey("ApplyBottomMain"))
			{
				ApplyBottomMain = dictionary["ApplyBottomMain"].ToString() == "True";
			}
			if (dictionary.ContainsKey("IsBottomMainL1"))
			{
				IsBottomMainL1 = dictionary["IsBottomMainL1"].ToString() == "True";
			}
			if (dictionary.ContainsKey("BottomMainL1Diameter"))
			{
				string text4 = dictionary["BottomMainL1Diameter"].ToString();
				if (BarDiameters.Contains(text4))
				{
					BottomMainL1Diameter = text4;
				}
			}
			if (dictionary.ContainsKey("BottomMainL1Quantity"))
			{
				int.TryParse(dictionary["BottomMainL1Quantity"].ToString(), out w1JejJC6hkR);
			}
			if (dictionary.ContainsKey("IsBottomMainL2"))
			{
				IsBottomMainL2 = dictionary["IsBottomMainL2"].ToString() == "True";
			}
			if (dictionary.ContainsKey("BottomMainL2Diameter"))
			{
				string text5 = dictionary["BottomMainL2Diameter"].ToString();
				if (BarDiameters.Contains(text5))
				{
					BottomMainL2Diameter = text5;
				}
			}
			if (dictionary.ContainsKey("BottomMainL2Quantity"))
			{
				int.TryParse(dictionary["BottomMainL2Quantity"].ToString(), out MNNejvc1okU);
			}
			if (dictionary.ContainsKey("IsBottomMainL3"))
			{
				IsBottomMainL3 = dictionary["IsBottomMainL3"].ToString() == "True";
			}
			if (dictionary.ContainsKey("BottomMainL3Diameter"))
			{
				string text6 = dictionary["BottomMainL3Diameter"].ToString();
				if (BarDiameters.Contains(text6))
				{
					BottomMainL3Diameter = text6;
				}
			}
			if (dictionary.ContainsKey("BottomMainL3Quantity"))
			{
				int.TryParse(dictionary["BottomMainL3Quantity"].ToString(), out nGuejh69Dg8);
			}
			if (dictionary.ContainsKey("ApplyTopAdd"))
			{
				ApplyTopAdd = dictionary["ApplyTopAdd"].ToString() == "True";
			}
			if (dictionary.ContainsKey("IsTopAddL1"))
			{
				IsTopAddL1 = dictionary["IsTopAddL1"].ToString() == "True";
			}
			if (dictionary.ContainsKey("TopAddL1Diameter"))
			{
				string text7 = dictionary["TopAddL1Diameter"].ToString();
				if (BarDiameters.Contains(text7))
				{
					TopAddL1Diameter = text7;
				}
			}
			if (dictionary.ContainsKey("TopAddL1Quantity"))
			{
				int.TryParse(dictionary["TopAddL1Quantity"].ToString(), out I2Oejr6A7Mu);
			}
			if (dictionary.ContainsKey("IsTopAddL2"))
			{
				IsTopAddL2 = dictionary["IsTopAddL2"].ToString() == "True";
			}
			if (dictionary.ContainsKey("TopAddL2Diameter"))
			{
				string text8 = dictionary["TopAddL2Diameter"].ToString();
				if (BarDiameters.Contains(text8))
				{
					TopAddL2Diameter = text8;
				}
			}
			if (dictionary.ContainsKey("TopAddL2Quantity"))
			{
				int.TryParse(dictionary["TopAddL2Quantity"].ToString(), out SXqej2AUwwF);
			}
			if (dictionary.ContainsKey("ApplyBottomAdd"))
			{
				ApplyBottomAdd = dictionary["ApplyBottomAdd"].ToString() == "True";
			}
			if (dictionary.ContainsKey("IsBottomAddL1"))
			{
				IsBottomAddL1 = dictionary["IsBottomAddL1"].ToString() == "True";
			}
			if (dictionary.ContainsKey("BottomAddL1Diameter"))
			{
				string text9 = dictionary["BottomAddL1Diameter"].ToString();
				if (BarDiameters.Contains(text9))
				{
					BottomAddL1Diameter = text9;
				}
			}
			if (dictionary.ContainsKey("BottomAddL1Quantity"))
			{
				int.TryParse(dictionary["BottomAddL1Quantity"].ToString(), out Uc6ejSsnHpa);
			}
			if (dictionary.ContainsKey("IsBottomAddL2"))
			{
				IsBottomAddL2 = dictionary["IsBottomAddL2"].ToString() == "True";
			}
			if (dictionary.ContainsKey("BottomAddL2Diameter"))
			{
				string text10 = dictionary["BottomAddL2Diameter"].ToString();
				if (BarDiameters.Contains(text10))
				{
					BottomAddL2Diameter = text10;
				}
			}
			if (dictionary.ContainsKey("BottomAddL2Quantity"))
			{
				int.TryParse(dictionary["BottomAddL2Quantity"].ToString(), out hkRej5FeNqq);
			}
			if (dictionary.ContainsKey("IsLimitAddRebar"))
			{
				IsLimitAddRebar = dictionary["IsLimitAddRebar"].ToString() == "True";
			}
			if (dictionary.ContainsKey("AddRebarLimit"))
			{
				double.TryParse(dictionary["AddRebarLimit"].ToString(), out yiAej1n47GX);
			}
			if (dictionary.ContainsKey("ApplyStirrup"))
			{
				ApplyStirrup = dictionary["ApplyStirrup"].ToString() == "True";
			}
			if (dictionary.ContainsKey("StirrupDiameter"))
			{
				string text11 = dictionary["StirrupDiameter"].ToString();
				if (BarDiameters.Contains(text11))
				{
					StirrupDiameter = text11;
				}
			}
			if (dictionary.ContainsKey("StirrupHook"))
			{
				string h = dictionary["StirrupHook"].ToString();
				RebarHookType rebarHookType = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name == h);
				if (rebarHookType != null)
				{
					StirrupHook = rebarHookType;
				}
			}
			if (dictionary.ContainsKey("StirrupSpacingSupport"))
			{
				double.TryParse(dictionary["StirrupSpacingSupport"].ToString(), out JPvejaBPBm2);
			}
			if (dictionary.ContainsKey("StirrupSpacingCenter"))
			{
				double.TryParse(dictionary["StirrupSpacingCenter"].ToString(), out PndejKx4QLb);
			}
			if (dictionary.ContainsKey("StirrupDistribution"))
			{
				Enum.TryParse<StirrupDistributionType>(dictionary["StirrupDistribution"].ToString(), out lcLejgt98Hi);
			}
			if (dictionary.ContainsKey("IsSmartStirrup"))
			{
				IsSmartStirrup = dictionary["IsSmartStirrup"].ToString() == "True";
			}
			if (dictionary.ContainsKey("VerticalStirrupIndices"))
			{
				VerticalStirrupIndices = dictionary["VerticalStirrupIndices"].ToString();
			}
			if (dictionary.ContainsKey("StructuralStirrupHook"))
			{
				string EZbJVN0m59V = dictionary["StructuralStirrupHook"].ToString();
				RebarHookType rebarHookType2 = StirrupHookTypes.FirstOrDefault((RebarHookType rebarHookType3) => rebarHookType3.Name == EZbJVN0m59V);
				if (rebarHookType2 != null)
				{
					StructuralStirrupHook = rebarHookType2;
				}
			}
			if (dictionary.ContainsKey("SmartStirrupLimit"))
			{
				double.TryParse(dictionary["SmartStirrupLimit"].ToString(), out NULej4nqS8y);
			}
			if (dictionary.ContainsKey("SmartStirrupSpacing"))
			{
				double.TryParse(dictionary["SmartStirrupSpacing"].ToString(), out Awfejo1PK5q);
			}
			if (dictionary.ContainsKey("AnchorAtBeamHeight"))
			{
				AnchorAtBeamHeight = dictionary["AnchorAtBeamHeight"].ToString() == "True";
			}
			if (dictionary.ContainsKey("TopAnchorMultiplier"))
			{
				double.TryParse(dictionary["TopAnchorMultiplier"].ToString(), out fXVejYoH2vG);
			}
			if (dictionary.ContainsKey("BottomAnchorMultiplier"))
			{
				double.TryParse(dictionary["BottomAnchorMultiplier"].ToString(), out Vmoejdg4duk);
			}
			if (dictionary.ContainsKey("ConcreteCover"))
			{
				double.TryParse(dictionary["ConcreteCover"].ToString(), out T7pejpugeVP);
			}
			if (dictionary.ContainsKey("SupportReinforcementDivisor"))
			{
				double.TryParse(dictionary["SupportReinforcementDivisor"].ToString(), out RBsejtvrYMa);
			}
			if (dictionary.ContainsKey("MidspanReinforcementDivisor"))
			{
				double.TryParse(dictionary["MidspanReinforcementDivisor"].ToString(), out S7vejzxLQys);
			}
			OnPropertyChanged("TopMainL1Quantity");
			OnPropertyChanged("TopMainL2Quantity");
			OnPropertyChanged("TopMainL3Quantity");
			OnPropertyChanged("BottomMainL1Quantity");
			OnPropertyChanged("BottomMainL2Quantity");
			OnPropertyChanged("BottomMainL3Quantity");
			OnPropertyChanged("TopAddL1Quantity");
			OnPropertyChanged("TopAddL2Quantity");
			OnPropertyChanged("BottomAddL1Quantity");
			OnPropertyChanged("BottomAddL2Quantity");
			OnPropertyChanged("AddRebarLimit");
			OnPropertyChanged("StirrupSpacingSupport");
			OnPropertyChanged("StirrupSpacingCenter");
			OnPropertyChanged("StirrupDistribution");
			OnPropertyChanged("SmartStirrupLimit");
			OnPropertyChanged("SmartStirrupSpacing");
			OnPropertyChanged("AnchorAtBeamHeight");
			OnPropertyChanged("TopAnchorMultiplier");
			OnPropertyChanged("BottomAnchorMultiplier");
			OnPropertyChanged("ConcreteCover");
			OnPropertyChanged("SupportReinforcementDivisor");
			OnPropertyChanged("MidspanReinforcementDivisor");
		}
		catch
		{
		}
	}

	private void zIcemkcFlxt()
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		if (Directory.Exists(ConfigFolderPath))
		{
			folderBrowserDialog.SelectedPath = ConfigFolderPath;
		}
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ConfigFolderPath = folderBrowserDialog.SelectedPath;
			try
			{
				BeamDetailingSettings beamDetailingSettings = BeamConfigRepository.xnynzv35fun();
				beamDetailingSettings.QuickLayoutConfigFolderPath = folderBrowserDialog.SelectedPath;
				BeamConfigRepository.c3enzbkihmH(beamDetailingSettings);
			}
			catch
			{
			}
			try
			{
				BeamDetailingSettings beamDetailingSettings2 = BeamConfigStorage.jFEsHpmlxjc();
				beamDetailingSettings2.QuickLayoutConfigFolderPath = folderBrowserDialog.SelectedPath;
				BeamConfigStorage.Yv9sHdac8VG(beamDetailingSettings2);
				return;
			}
			catch
			{
				return;
			}
		}
	}

	private void vrlemAxRpYJ()
	{
		try
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
			{
				Title = "Chọn file cấu hình bố trí dầm xiên",
				Filter = "Cấu hình dầm (*.quickcfg)|*.quickcfg|JSON Files (*.json)|*.json|All Files (*.*)|*.*",
				DefaultExt = ".quickcfg"
			};
			if (Directory.Exists(ConfigFolderPath))
			{
				openFileDialog.InitialDirectory = ConfigFolderPath;
			}
			if (openFileDialog.ShowDialog() == true)
			{
				N7Lemo0cktM(openFileDialog.FileName);
			}
		}
		catch
		{
		}
	}

	private void cMPemFZbPLw()
	{
		try
		{
			Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
			{
				Title = "Lưu file cấu hình bố trí dầm xiên",
				Filter = "Cấu hình dầm (*.quickcfg)|*.quickcfg|JSON Files (*.json)|*.json|All Files (*.*)|*.*",
				DefaultExt = ".quickcfg",
				FileName = "SlopedBeamQuickLayout"
			};
			if (Directory.Exists(ConfigFolderPath))
			{
				saveFileDialog.InitialDirectory = ConfigFolderPath;
			}
			if (saveFileDialog.ShowDialog() == true)
			{
				GiSemE7uS7I(saveFileDialog.FileName);
			}
		}
		catch
		{
		}
	}

	[CompilerGenerated]
	private bool qGgemYsSwGe(SlopedBeamGroup slopedBeamGroup_0)
	{
		if (!FilterWidthMinEnabled || slopedBeamGroup_0.Width >= FilterWidthMin)
		{
			if (!FilterWidthMaxEnabled || !(slopedBeamGroup_0.Width > FilterWidthMax))
			{
				if (!FilterLengthRangeEnabled || (!(slopedBeamGroup_0.Spans.Sum((SlopedBeamSpan s) => s.ActualLength) <= FilterLengthMin) && !(slopedBeamGroup_0.Spans.Sum((SlopedBeamSpan s) => s.ActualLength) >= FilterLengthMax)))
				{
					bool flag = slopedBeamGroup_0.RebarSets != null && slopedBeamGroup_0.RebarSets.Count > 0;
					if (FilterAlreadyConfigured & flag)
					{
						return false;
					}
					if (FilterNotConfigured && !flag)
					{
						return false;
					}
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	[CompilerGenerated]
	private void VHtemdYBekq(object object_2)
	{
		foreach (SlopedBeamLevelGroupItem levelGroup in LevelGroups)
		{
			levelGroup.IsSelected = true;
		}
		he6em7rULln();
	}

	[CompilerGenerated]
	private void EZRempVdkFv(object object_2)
	{
		foreach (SlopedBeamLevelGroupItem levelGroup in LevelGroups)
		{
			levelGroup.IsSelected = false;
		}
		he6em7rULln();
	}

	[CompilerGenerated]
	private void OaqemtYgkGU(object object_2)
	{
		IsConfirmed = true;
		x3xemKtnu7w();
		OnApply?.Invoke(this);
	}

	[CompilerGenerated]
	private void QZOemzIXJT4(object object_2)
	{
		IsConfirmed = false;
		(object_2 as Window)?.Close();
	}

	[CompilerGenerated]
	private void kdgejVN1tm5(object object_2)
	{
		zIcemkcFlxt();
	}

	[CompilerGenerated]
	private void bUfejn4FWtC(object object_2)
	{
		vrlemAxRpYJ();
	}

	[CompilerGenerated]
	private void A4CejsBVSWR(object object_2)
	{
		cMPemFZbPLw();
	}

	[CompilerGenerated]
	private void LWxejHLokI2(object object_2)
	{
		xkCemqbJgm8();
	}

	[CompilerGenerated]
	private void TE6ejUxijMM(object object_2)
	{
		YkmemgLPN6m();
	}

	[CompilerGenerated]
	private void CGvejLqpURU(object object_2)
	{
		Cvwema2pGsw();
	}

	internal static bool xooGYLQxlipXIdZsHhaZ()
	{
		return X1h7xeQxeOVb58prS6Jb == null;
	}
}
