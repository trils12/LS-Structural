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
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Models.V2;
using HtStructural.Addin.Services;
using HtStructural.Addin.Services.V2;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Foundation;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

public class BeamQuickLayoutViewModelV2 : ObservableObject
{
	[CompilerGenerated]
	private readonly ObservableCollection<string> ASoUjaLpNnJ;

	[CompilerGenerated]
	private readonly ObservableCollection<RebarHookType> X5MUjKZcAQH;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamDetailingViewModelV2.PvepsZZaFIeYnmLQ0xGP> BLUUjEHnCVF;

	private bool BYFUj4q7bpq = true;

	private string SmGUjoJY0fs;

	private int yE0UjkVnqUX = 4;

	private bool wpTUjA0pYqp;

	private string mk7UjF965bg;

	private int gxuUjYSy2ub = 4;

	private bool HWZUjdTmHEX;

	private string QHaUjpQBw4A;

	private int X26UjtKhKHF = 4;

	private bool d4BUjzCDfhd = true;

	private string js1UNVCrwbP;

	private int nbMUNnw1vuL = 4;

	private bool sNMUNsacADE;

	private string zALUNHoc9BB;

	private int JxcUNU1cQ2E = 4;

	private bool wFEUNLbBTtI;

	private string sRQUNCAPSSE;

	private int ItyUNicqmGY = 4;

	private bool v5aUNeTU7pN = true;

	private string GQxUNlooimr;

	private int nWGUNMY973I = 2;

	private bool NYqUN9ZjdTS;

	private string lY5UNxdCjQk;

	private int iOyUNmTEce5 = 2;

	private bool QPdUNjSGrcX = true;

	private string IvRUNNKERTG;

	private int zdHUNcgtpVn = 2;

	private bool pj5UNTT8CFI;

	private string I3RUN3DeG1P;

	private int mFlUNZG2idw = 2;

	private bool DxHUNPTlW0T = true;

	private double EP3UNRTK8NI = 2000.0;

	private bool OGxUNJqdur8 = true;

	private bool bF9UNDnv2pi = true;

	private bool S3ZUNbCIWiC = true;

	private bool QByUNvy7BG9 = true;

	private bool M0lUNBnJlHp = true;

	private bool BgoUNGccA3h;

	private double lpNUNhZWsc4 = 40.0;

	private double MdMUNwh34Z0 = 40.0;

	private double cXgUNQp8Ji0 = 50.0;

	private double inhUN60lgYy = 4.0;

	private double fbEUNrBLm1o = 6.0;

	private string nmrUNXyoIyo;

	private RebarHookType mdoUN0dr49D;

	private StirrupDistributionType JFuUN2g2vGj = StirrupDistributionType.Files3Zone;

	private double AQrUNfYn4lP = 100.0;

	private double c17UNI2JOVA = 200.0;

	private bool ANqUNyl8qVO = true;

	private double Bd6UNS5FLJp = 2000.0;

	private double fIaUNWv5Lkw = 150.0;

	private string ylXUN8hsCHA = "";

	private RebarHookType e6sUN5H3TDS;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamQuickLayoutGroupItemV2> nAUUNuKKYJM = new ObservableCollection<BeamQuickLayoutGroupItemV2>();

	[CompilerGenerated]
	private readonly ObservableCollection<BeamQuickLayoutLevelItemV2> hQLUN1GKeRA = new ObservableCollection<BeamQuickLayoutLevelItemV2>();

	private bool kgBUN7mJdSR = true;

	private bool ee8UNOQSJFp = true;

	private bool J2iUNq0FTKP = true;

	private bool M0CUNgTRGSD = true;

	private bool QQmUNani9Qe;

	private double uJUUNKTX6by = 100.0;

	private bool O36UNEUYpOy;

	private double mX9UN4n3LKL = 100.0;

	private bool eFIUNoQYn75;

	private double TSuUNkuScq7 = 1000.0;

	private double MqTUNA7h3NP = 5000.0;

	private bool pb4UNFDCtEa;

	private bool o3PUNYoA7kj;

	private bool F7WUNdU9j6c;

	private string blOUNplY2sw = "";

	[CompilerGenerated]
	private readonly ICommand d6OUNtypfte;

	[CompilerGenerated]
	private readonly ICommand OIiUNzxNlLd;

	[CompilerGenerated]
	private readonly ICommand CvjUcVuLyCG;

	[CompilerGenerated]
	private readonly ICommand f4VUcnXI5nF;

	[CompilerGenerated]
	private readonly ICommand MNiUcsYEPjv;

	[CompilerGenerated]
	private Action PtfUcHmJ6ol;

	[CompilerGenerated]
	private Action<BeamQuickLayoutViewModelV2> oRnUcUH4oQg;

	private object ygDUcLJAh0Y;

	[CompilerGenerated]
	private bool XxRUcCYFktQ;

	[CompilerGenerated]
	private readonly ICommand N8kUciWunCr;

	[CompilerGenerated]
	private readonly ICommand YJyUcenD7Qm;

	private string hvoUclAj4t6;

	[CompilerGenerated]
	private readonly ObservableCollection<string> xVWUcMX1JWp = new ObservableCollection<string>();

	private string aR1Uc95QEK7;

	private string svXUcxjOyEs;

	private bool j74UcmyVWVd;

	[CompilerGenerated]
	private readonly ICommand DRcUcjcSrC6;

	[CompilerGenerated]
	private readonly ICommand va9UcNpY68W;

	[CompilerGenerated]
	private readonly ICommand R81Ucccrku5;

	internal static object iF57nnwT2NKupoiM8Ctf;

	public ObservableCollection<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return ASoUjaLpNnJ;
		}
	}

	public ObservableCollection<RebarHookType> StirrupHookTypes
	{
		[CompilerGenerated]
		get
		{
			return X5MUjKZcAQH;
		}
	}

	public ObservableCollection<BeamDetailingViewModelV2.PvepsZZaFIeYnmLQ0xGP> StirrupDistributionTypes
	{
		[CompilerGenerated]
		get
		{
			return BLUUjEHnCVF;
		}
	}

	public bool IsTopMainL1
	{
		get
		{
			return BYFUj4q7bpq;
		}
		set
		{
			BYFUj4q7bpq = value;
			OnPropertyChanged("IsTopMainL1");
		}
	}

	public string TopMainL1Diameter
	{
		get
		{
			return SmGUjoJY0fs;
		}
		set
		{
			SmGUjoJY0fs = value;
			OnPropertyChanged("TopMainL1Diameter");
			OnPropertyChanged("TopMainDiameter");
		}
	}

	public int TopMainL1Quantity
	{
		get
		{
			return yE0UjkVnqUX;
		}
		set
		{
			yE0UjkVnqUX = value;
			OnPropertyChanged("TopMainL1Quantity");
			OnPropertyChanged("TopMainQuantity");
		}
	}

	public bool IsTopMainL2
	{
		get
		{
			return wpTUjA0pYqp;
		}
		set
		{
			wpTUjA0pYqp = value;
			OnPropertyChanged("IsTopMainL2");
		}
	}

	public string TopMainL2Diameter
	{
		get
		{
			return mk7UjF965bg;
		}
		set
		{
			mk7UjF965bg = value;
			OnPropertyChanged("TopMainL2Diameter");
		}
	}

	public int TopMainL2Quantity
	{
		get
		{
			return gxuUjYSy2ub;
		}
		set
		{
			gxuUjYSy2ub = value;
			OnPropertyChanged("TopMainL2Quantity");
		}
	}

	public bool IsTopMainL3
	{
		get
		{
			return HWZUjdTmHEX;
		}
		set
		{
			HWZUjdTmHEX = value;
			OnPropertyChanged("IsTopMainL3");
		}
	}

	public string TopMainL3Diameter
	{
		get
		{
			return QHaUjpQBw4A;
		}
		set
		{
			QHaUjpQBw4A = value;
			OnPropertyChanged("TopMainL3Diameter");
		}
	}

	public int TopMainL3Quantity
	{
		get
		{
			return X26UjtKhKHF;
		}
		set
		{
			X26UjtKhKHF = value;
			OnPropertyChanged("TopMainL3Quantity");
		}
	}

	public string TopMainDiameter => TopMainL1Diameter;

	public int TopMainQuantity => TopMainL1Quantity;

	public bool IsBottomMainL1
	{
		get
		{
			return d4BUjzCDfhd;
		}
		set
		{
			d4BUjzCDfhd = value;
			OnPropertyChanged("IsBottomMainL1");
		}
	}

	public string BottomMainL1Diameter
	{
		get
		{
			return js1UNVCrwbP;
		}
		set
		{
			js1UNVCrwbP = value;
			OnPropertyChanged("BottomMainL1Diameter");
			OnPropertyChanged("BottomMainDiameter");
		}
	}

	public int BottomMainL1Quantity
	{
		get
		{
			return nbMUNnw1vuL;
		}
		set
		{
			nbMUNnw1vuL = value;
			OnPropertyChanged("BottomMainL1Quantity");
			OnPropertyChanged("BottomMainQuantity");
		}
	}

	public bool IsBottomMainL2
	{
		get
		{
			return sNMUNsacADE;
		}
		set
		{
			sNMUNsacADE = value;
			OnPropertyChanged("IsBottomMainL2");
		}
	}

	public string BottomMainL2Diameter
	{
		get
		{
			return zALUNHoc9BB;
		}
		set
		{
			zALUNHoc9BB = value;
			OnPropertyChanged("BottomMainL2Diameter");
		}
	}

	public int BottomMainL2Quantity
	{
		get
		{
			return JxcUNU1cQ2E;
		}
		set
		{
			JxcUNU1cQ2E = value;
			OnPropertyChanged("BottomMainL2Quantity");
		}
	}

	public bool IsBottomMainL3
	{
		get
		{
			return wFEUNLbBTtI;
		}
		set
		{
			wFEUNLbBTtI = value;
			OnPropertyChanged("IsBottomMainL3");
		}
	}

	public string BottomMainL3Diameter
	{
		get
		{
			return sRQUNCAPSSE;
		}
		set
		{
			sRQUNCAPSSE = value;
			OnPropertyChanged("BottomMainL3Diameter");
		}
	}

	public int BottomMainL3Quantity
	{
		get
		{
			return ItyUNicqmGY;
		}
		set
		{
			ItyUNicqmGY = value;
			OnPropertyChanged("BottomMainL3Quantity");
		}
	}

	public string BottomMainDiameter => BottomMainL1Diameter;

	public int BottomMainQuantity => BottomMainL1Quantity;

	public bool IsTopAddL1
	{
		get
		{
			return v5aUNeTU7pN;
		}
		set
		{
			v5aUNeTU7pN = value;
			OnPropertyChanged("IsTopAddL1");
		}
	}

	public string TopAddL1Diameter
	{
		get
		{
			return GQxUNlooimr;
		}
		set
		{
			GQxUNlooimr = value;
			OnPropertyChanged("TopAddL1Diameter");
		}
	}

	public int TopAddL1Quantity
	{
		get
		{
			return nWGUNMY973I;
		}
		set
		{
			nWGUNMY973I = value;
			OnPropertyChanged("TopAddL1Quantity");
		}
	}

	public bool IsTopAddL2
	{
		get
		{
			return NYqUN9ZjdTS;
		}
		set
		{
			NYqUN9ZjdTS = value;
			OnPropertyChanged("IsTopAddL2");
		}
	}

	public string TopAddL2Diameter
	{
		get
		{
			return lY5UNxdCjQk;
		}
		set
		{
			lY5UNxdCjQk = value;
			OnPropertyChanged("TopAddL2Diameter");
		}
	}

	public int TopAddL2Quantity
	{
		get
		{
			return iOyUNmTEce5;
		}
		set
		{
			iOyUNmTEce5 = value;
			OnPropertyChanged("TopAddL2Quantity");
		}
	}

	public bool IsBottomAddL1
	{
		get
		{
			return QPdUNjSGrcX;
		}
		set
		{
			QPdUNjSGrcX = value;
			OnPropertyChanged("IsBottomAddL1");
		}
	}

	public string BottomAddL1Diameter
	{
		get
		{
			return IvRUNNKERTG;
		}
		set
		{
			IvRUNNKERTG = value;
			OnPropertyChanged("BottomAddL1Diameter");
		}
	}

	public int BottomAddL1Quantity
	{
		get
		{
			return zdHUNcgtpVn;
		}
		set
		{
			zdHUNcgtpVn = value;
			OnPropertyChanged("BottomAddL1Quantity");
		}
	}

	public bool IsBottomAddL2
	{
		get
		{
			return pj5UNTT8CFI;
		}
		set
		{
			pj5UNTT8CFI = value;
			OnPropertyChanged("IsBottomAddL2");
		}
	}

	public string BottomAddL2Diameter
	{
		get
		{
			return I3RUN3DeG1P;
		}
		set
		{
			I3RUN3DeG1P = value;
			OnPropertyChanged("BottomAddL2Diameter");
		}
	}

	public int BottomAddL2Quantity
	{
		get
		{
			return mFlUNZG2idw;
		}
		set
		{
			mFlUNZG2idw = value;
			OnPropertyChanged("BottomAddL2Quantity");
		}
	}

	public bool IsLimitAddRebar
	{
		get
		{
			return DxHUNPTlW0T;
		}
		set
		{
			DxHUNPTlW0T = value;
			OnPropertyChanged("IsLimitAddRebar");
		}
	}

	public double AddRebarLimit
	{
		get
		{
			return EP3UNRTK8NI;
		}
		set
		{
			EP3UNRTK8NI = value;
			OnPropertyChanged("AddRebarLimit");
		}
	}

	public bool ApplyTopMain
	{
		get
		{
			return OGxUNJqdur8;
		}
		set
		{
			OGxUNJqdur8 = value;
			OnPropertyChanged("ApplyTopMain");
		}
	}

	public bool ApplyBottomMain
	{
		get
		{
			return bF9UNDnv2pi;
		}
		set
		{
			bF9UNDnv2pi = value;
			OnPropertyChanged("ApplyBottomMain");
		}
	}

	public bool ApplyTopAdd
	{
		get
		{
			return S3ZUNbCIWiC;
		}
		set
		{
			S3ZUNbCIWiC = value;
			OnPropertyChanged("ApplyTopAdd");
		}
	}

	public bool ApplyBottomAdd
	{
		get
		{
			return QByUNvy7BG9;
		}
		set
		{
			QByUNvy7BG9 = value;
			OnPropertyChanged("ApplyBottomAdd");
		}
	}

	public bool ApplyStirrup
	{
		get
		{
			return M0lUNBnJlHp;
		}
		set
		{
			M0lUNBnJlHp = value;
			OnPropertyChanged("ApplyStirrup");
		}
	}

	public bool AnchorAtBeamHeight
	{
		get
		{
			return BgoUNGccA3h;
		}
		set
		{
			BgoUNGccA3h = value;
			OnPropertyChanged("AnchorAtBeamHeight");
		}
	}

	public double TopAnchorMultiplier
	{
		get
		{
			return lpNUNhZWsc4;
		}
		set
		{
			lpNUNhZWsc4 = value;
			OnPropertyChanged("TopAnchorMultiplier");
		}
	}

	public double BottomAnchorMultiplier
	{
		get
		{
			return MdMUNwh34Z0;
		}
		set
		{
			MdMUNwh34Z0 = value;
			OnPropertyChanged("BottomAnchorMultiplier");
		}
	}

	public double ConcreteCover
	{
		get
		{
			return cXgUNQp8Ji0;
		}
		set
		{
			cXgUNQp8Ji0 = value;
			OnPropertyChanged("ConcreteCover");
		}
	}

	public double SupportReinforcementDivisor
	{
		get
		{
			return inhUN60lgYy;
		}
		set
		{
			inhUN60lgYy = value;
			OnPropertyChanged("SupportReinforcementDivisor");
		}
	}

	public double MidspanReinforcementDivisor
	{
		get
		{
			return fbEUNrBLm1o;
		}
		set
		{
			fbEUNrBLm1o = value;
			OnPropertyChanged("MidspanReinforcementDivisor");
		}
	}

	public string StirrupDiameter
	{
		get
		{
			return nmrUNXyoIyo;
		}
		set
		{
			nmrUNXyoIyo = value;
			OnPropertyChanged("StirrupDiameter");
		}
	}

	public RebarHookType StirrupHook
	{
		get
		{
			return mdoUN0dr49D;
		}
		set
		{
			mdoUN0dr49D = value;
			OnPropertyChanged("StirrupHook");
		}
	}

	public StirrupDistributionType StirrupDistribution
	{
		get
		{
			return JFuUN2g2vGj;
		}
		set
		{
			JFuUN2g2vGj = value;
			OnPropertyChanged("StirrupDistribution");
		}
	}

	public double StirrupSpacingSupport
	{
		get
		{
			return AQrUNfYn4lP;
		}
		set
		{
			AQrUNfYn4lP = value;
			OnPropertyChanged("StirrupSpacingSupport");
		}
	}

	public double StirrupSpacingCenter
	{
		get
		{
			return c17UNI2JOVA;
		}
		set
		{
			c17UNI2JOVA = value;
			OnPropertyChanged("StirrupSpacingCenter");
		}
	}

	public bool IsSmartStirrup
	{
		get
		{
			return ANqUNyl8qVO;
		}
		set
		{
			ANqUNyl8qVO = value;
			OnPropertyChanged("IsSmartStirrup");
		}
	}

	public double SmartStirrupLimit
	{
		get
		{
			return Bd6UNS5FLJp;
		}
		set
		{
			Bd6UNS5FLJp = value;
			OnPropertyChanged("SmartStirrupLimit");
		}
	}

	public double SmartStirrupSpacing
	{
		get
		{
			return fIaUNWv5Lkw;
		}
		set
		{
			fIaUNWv5Lkw = value;
			OnPropertyChanged("SmartStirrupSpacing");
		}
	}

	public string VerticalStirrupIndices
	{
		get
		{
			return ylXUN8hsCHA;
		}
		set
		{
			ylXUN8hsCHA = value;
			OnPropertyChanged("VerticalStirrupIndices");
		}
	}

	public RebarHookType StructuralStirrupHook
	{
		get
		{
			return e6sUN5H3TDS;
		}
		set
		{
			e6sUN5H3TDS = value;
			OnPropertyChanged("StructuralStirrupHook");
		}
	}

	public ObservableCollection<BeamQuickLayoutGroupItemV2> BeamGroups
	{
		[CompilerGenerated]
		get
		{
			return nAUUNuKKYJM;
		}
	}

	public ObservableCollection<BeamQuickLayoutLevelItemV2> LevelGroups
	{
		[CompilerGenerated]
		get
		{
			return hQLUN1GKeRA;
		}
	}

	public bool Filter1Span2Col
	{
		get
		{
			return kgBUN7mJdSR;
		}
		set
		{
			kgBUN7mJdSR = value;
			OnPropertyChanged("Filter1Span2Col");
			rIfUjDFMvIB();
		}
	}

	public bool Filter1Span2Beam
	{
		get
		{
			return ee8UNOQSJFp;
		}
		set
		{
			ee8UNOQSJFp = value;
			OnPropertyChanged("Filter1Span2Beam");
			rIfUjDFMvIB();
		}
	}

	public bool FilterMultiBeamOnly
	{
		get
		{
			return J2iUNq0FTKP;
		}
		set
		{
			J2iUNq0FTKP = value;
			OnPropertyChanged("FilterMultiBeamOnly");
			rIfUjDFMvIB();
		}
	}

	public bool FilterMultiMixed
	{
		get
		{
			return M0CUNgTRGSD;
		}
		set
		{
			M0CUNgTRGSD = value;
			OnPropertyChanged("FilterMultiMixed");
			rIfUjDFMvIB();
		}
	}

	public bool FilterWidthMinEnabled
	{
		get
		{
			return QQmUNani9Qe;
		}
		set
		{
			QQmUNani9Qe = value;
			OnPropertyChanged("FilterWidthMinEnabled");
			rIfUjDFMvIB();
		}
	}

	public double FilterWidthMin
	{
		get
		{
			return uJUUNKTX6by;
		}
		set
		{
			uJUUNKTX6by = value;
			OnPropertyChanged("FilterWidthMin");
			rIfUjDFMvIB();
		}
	}

	public bool FilterWidthMaxEnabled
	{
		get
		{
			return O36UNEUYpOy;
		}
		set
		{
			O36UNEUYpOy = value;
			OnPropertyChanged("FilterWidthMaxEnabled");
			rIfUjDFMvIB();
		}
	}

	public double FilterWidthMax
	{
		get
		{
			return mX9UN4n3LKL;
		}
		set
		{
			mX9UN4n3LKL = value;
			OnPropertyChanged("FilterWidthMax");
			rIfUjDFMvIB();
		}
	}

	public bool FilterLengthRangeEnabled
	{
		get
		{
			return eFIUNoQYn75;
		}
		set
		{
			eFIUNoQYn75 = value;
			OnPropertyChanged("FilterLengthRangeEnabled");
			rIfUjDFMvIB();
		}
	}

	public double FilterLengthMin
	{
		get
		{
			return TSuUNkuScq7;
		}
		set
		{
			TSuUNkuScq7 = value;
			OnPropertyChanged("FilterLengthMin");
			rIfUjDFMvIB();
		}
	}

	public double FilterLengthMax
	{
		get
		{
			return MqTUNA7h3NP;
		}
		set
		{
			MqTUNA7h3NP = value;
			OnPropertyChanged("FilterLengthMax");
			rIfUjDFMvIB();
		}
	}

	public bool FilterAlreadyConfigured
	{
		get
		{
			return pb4UNFDCtEa;
		}
		set
		{
			pb4UNFDCtEa = value;
			OnPropertyChanged("FilterAlreadyConfigured");
			rIfUjDFMvIB();
		}
	}

	public bool FilterNotConfigured
	{
		get
		{
			return o3PUNYoA7kj;
		}
		set
		{
			o3PUNYoA7kj = value;
			OnPropertyChanged("FilterNotConfigured");
			rIfUjDFMvIB();
		}
	}

	public string BeamCountText
	{
		get
		{
			return blOUNplY2sw;
		}
		set
		{
			blOUNplY2sw = value;
			OnPropertyChanged("BeamCountText");
		}
	}

	public ICommand SelectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return d6OUNtypfte;
		}
	}

	public ICommand UnselectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return OIiUNzxNlLd;
		}
	}

	public ICommand BrowseConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return CvjUcVuLyCG;
		}
	}

	public ICommand ImportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return f4VUcnXI5nF;
		}
	}

	public ICommand ExportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return MNiUcsYEPjv;
		}
	}

	public Action OnSelectionChanged
	{
		[CompilerGenerated]
		get
		{
			return PtfUcHmJ6ol;
		}
		[CompilerGenerated]
		set
		{
			PtfUcHmJ6ol = value;
		}
	}

	public Action<BeamQuickLayoutViewModelV2> OnApply
	{
		[CompilerGenerated]
		get
		{
			return oRnUcUH4oQg;
		}
		[CompilerGenerated]
		set
		{
			oRnUcUH4oQg = value;
		}
	}

	public object ActiveSelectedItem
	{
		get
		{
			return ygDUcLJAh0Y;
		}
		set
		{
			ygDUcLJAh0Y = value;
			if (!F7WUNdU9j6c)
			{
				OnSelectionChanged?.Invoke();
			}
		}
	}

	public bool IsConfirmed
	{
		[CompilerGenerated]
		get
		{
			return XxRUcCYFktQ;
		}
		[CompilerGenerated]
		private set
		{
			XxRUcCYFktQ = value;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return N8kUciWunCr;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return YJyUcenD7Qm;
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return hvoUclAj4t6;
		}
		set
		{
			hvoUclAj4t6 = value;
			OnPropertyChanged("ConfigFolderPath");
			eLqUjvueZxO();
			cF1Uj6AcaXX();
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return xVWUcMX1JWp;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return aR1Uc95QEK7;
		}
		set
		{
			if (!(aR1Uc95QEK7 != value))
			{
				return;
			}
			aR1Uc95QEK7 = value;
			OnPropertyChanged("SelectedConfigItem");
			if (string.IsNullOrEmpty(value))
			{
				return;
			}
			SelectedConfigName = value;
			if (!j74UcmyVWVd && !string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
			{
				string text = Path.Combine(ConfigFolderPath, value + ".quickcfg");
				if (File.Exists(text))
				{
					rTcUjr77Yyh(text, bool_30: false);
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return svXUcxjOyEs;
		}
		set
		{
			if (svXUcxjOyEs != value)
			{
				svXUcxjOyEs = value;
				OnPropertyChanged("SelectedConfigName");
			}
		}
	}

	public ICommand AddConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return DRcUcjcSrC6;
		}
	}

	public ICommand SaveConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return va9UcNpY68W;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return R81Ucccrku5;
		}
	}

	public void rIfUjDFMvIB()
	{
		F7WUNdU9j6c = true;
		try
		{
			LevelGroups.Clear();
			foreach (IGrouping<string, BeamQuickLayoutGroupItemV2> item in from g in BeamGroups.Where((BeamQuickLayoutGroupItemV2 beamQuickLayoutGroupItemV2_0) =>
				{
					if (beamQuickLayoutGroupItemV2_0.FilterCategory == "1S2C" && !Filter1Span2Col)
					{
						return false;
					}
					if (beamQuickLayoutGroupItemV2_0.FilterCategory == "1S2B" && !Filter1Span2Beam)
					{
						return false;
					}
					if (beamQuickLayoutGroupItemV2_0.FilterCategory == "MSB" && !FilterMultiBeamOnly)
					{
						return false;
					}
					if (beamQuickLayoutGroupItemV2_0.FilterCategory == "MSM" && !FilterMultiMixed)
					{
						return false;
					}
					if (FilterWidthMinEnabled && beamQuickLayoutGroupItemV2_0.Width < FilterWidthMin)
					{
						return false;
					}
					if (FilterWidthMaxEnabled && beamQuickLayoutGroupItemV2_0.Width > FilterWidthMax)
					{
						return false;
					}
					if (FilterLengthRangeEnabled && (beamQuickLayoutGroupItemV2_0.TotalLength <= FilterLengthMin || beamQuickLayoutGroupItemV2_0.TotalLength >= FilterLengthMax))
					{
						return false;
					}
					if (FilterAlreadyConfigured && beamQuickLayoutGroupItemV2_0.HasRebarConfig)
					{
						return false;
					}
					return (!FilterNotConfigured || beamQuickLayoutGroupItemV2_0.HasRebarConfig) ? true : false;
				}).ToList()
				group g by g.LevelName ?? "Unknown" into g
				orderby g.Key
				select g)
			{
				BeamQuickLayoutLevelItemV2 beamQuickLayoutLevelItemV2 = new BeamQuickLayoutLevelItemV2
				{
					LevelName = item.Key
				};
				beamQuickLayoutLevelItemV2.SelectionChangedCallback = () =>
				{
					TwNUjbj4vIN();
					OnSelectionChanged?.Invoke();
				};
				BeamNaturalStringComparer comparer = new BeamNaturalStringComparer();
				foreach (BeamQuickLayoutGroupItemV2 item2 in item.OrderBy((BeamQuickLayoutGroupItemV2 x) => x.Name, comparer))
				{
					item2.SelectionChangedCallback = () =>
					{
						TwNUjbj4vIN();
						OnSelectionChanged?.Invoke();
					};
					beamQuickLayoutLevelItemV2.Groups.Add(item2);
				}
				LevelGroups.Add(beamQuickLayoutLevelItemV2);
			}
			TwNUjbj4vIN();
		}
		finally
		{
			F7WUNdU9j6c = false;
		}
	}

	public void TwNUjbj4vIN()
	{
		int num = 0;
		int num2 = 0;
		foreach (BeamQuickLayoutLevelItemV2 levelGroup in LevelGroups)
		{
			foreach (BeamQuickLayoutGroupItemV2 group in levelGroup.Groups)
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

	public BeamQuickLayoutViewModelV2(ObservableCollection<string> observableCollection_6, ObservableCollection<RebarHookType> observableCollection_7, ObservableCollection<BeamDetailingViewModelV2.PvepsZZaFIeYnmLQ0xGP> observableCollection_8)
	{
		ASoUjaLpNnJ = observableCollection_6;
		X5MUjKZcAQH = observableCollection_7;
		BLUUjEHnCVF = observableCollection_8;
		TopMainL1Diameter = observableCollection_6.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_6.FirstOrDefault();
		TopMainL2Diameter = observableCollection_6.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_6.FirstOrDefault();
		TopMainL3Diameter = observableCollection_6.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_6.FirstOrDefault();
		BottomMainL1Diameter = observableCollection_6.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_6.FirstOrDefault();
		BottomMainL2Diameter = observableCollection_6.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_6.FirstOrDefault();
		BottomMainL3Diameter = observableCollection_6.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_6.FirstOrDefault();
		TopAddL1Diameter = observableCollection_6.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_6.FirstOrDefault();
		BottomAddL1Diameter = observableCollection_6.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_6.FirstOrDefault();
		TopAddL2Diameter = observableCollection_6.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_6.FirstOrDefault();
		BottomAddL2Diameter = observableCollection_6.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_6.FirstOrDefault();
		StirrupDiameter = observableCollection_6.FirstOrDefault((string d) => d.Contains("8") || d.Contains("6")) ?? observableCollection_6.FirstOrDefault();
		d6OUNtypfte = new BeamRelayCommand((object object_3) =>
		{
			foreach (BeamQuickLayoutLevelItemV2 levelGroup in LevelGroups)
			{
				Action selectionChangedCallback = levelGroup.SelectionChangedCallback;
				levelGroup.SelectionChangedCallback = null;
				foreach (BeamQuickLayoutGroupItemV2 group in levelGroup.Groups)
				{
					if (group.IsVisible)
					{
						group.IsSelected = true;
					}
				}
				levelGroup.IsSelected = true;
				levelGroup.SelectionChangedCallback = selectionChangedCallback;
			}
			TwNUjbj4vIN();
			OnSelectionChanged?.Invoke();
		});
		OIiUNzxNlLd = new BeamRelayCommand((object object_3) =>
		{
			foreach (BeamQuickLayoutLevelItemV2 levelGroup2 in LevelGroups)
			{
				Action selectionChangedCallback = levelGroup2.SelectionChangedCallback;
				levelGroup2.SelectionChangedCallback = null;
				foreach (BeamQuickLayoutGroupItemV2 group2 in levelGroup2.Groups)
				{
					if (group2.IsVisible)
					{
						group2.IsSelected = false;
					}
				}
				levelGroup2.IsSelected = false;
				levelGroup2.SelectionChangedCallback = selectionChangedCallback;
			}
			TwNUjbj4vIN();
			OnSelectionChanged?.Invoke();
		});
		N8kUciWunCr = new BeamRelayCommand((object object_3) =>
		{
			IsConfirmed = true;
			i1WUjwhWdLi();
			OnApply?.Invoke(this);
		});
		YJyUcenD7Qm = new BeamRelayCommand((object object_3) =>
		{
			IsConfirmed = false;
			(object_3 as Window)?.Close();
		});
		CvjUcVuLyCG = new BeamRelayCommand((object object_3) =>
		{
			zaTUjXFnBmX();
		});
		f4VUcnXI5nF = new BeamRelayCommand((object object_3) =>
		{
			YE1Uj0cyyWC();
		});
		MNiUcsYEPjv = new BeamRelayCommand((object object_3) =>
		{
			icVUj2NtIsT();
		});
		DRcUcjcSrC6 = new BeamRelayCommand((object object_3) =>
		{
			gNAUjBjAbxQ();
		});
		va9UcNpY68W = new BeamRelayCommand((object object_3) =>
		{
			PYrUjGT1poy();
		});
		R81Ucccrku5 = new BeamRelayCommand((object object_3) =>
		{
			drvUjh3LvFc();
		});
	}

	public void eLqUjvueZxO()
	{
		j74UcmyVWVd = true;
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
			j74UcmyVWVd = false;
		}
	}

	private void gNAUjBjAbxQ()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			System.Windows.MessageBox.Show("Vui long chon thu muc cau hinh hop le truoc.", "Thong bao");
			return;
		}
		if (!string.IsNullOrWhiteSpace(SelectedConfigName))
		{
			try
			{
				string string_ = Path.Combine(ConfigFolderPath, SelectedConfigName + ".quickcfg");
				JigUjQohS9c(string_, bool_30: false);
				eLqUjvueZxO();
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

	private void PYrUjGT1poy()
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
				JigUjQohS9c(string_, bool_30: false);
				eLqUjvueZxO();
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

	private void drvUjh3LvFc()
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
			eLqUjvueZxO();
			SelectedConfigItem = SavedConfigs.FirstOrDefault();
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Loi: " + ex.Message);
		}
	}

	public void i1WUjwhWdLi()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			return;
		}
		try
		{
			string string_ = Path.Combine(ConfigFolderPath, "BeamQuickLayoutSettings.json");
			JigUjQohS9c(string_, bool_30: true);
		}
		catch
		{
		}
	}

	public void JigUjQohS9c(string string_16, bool bool_30)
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
			if (stirrupHook != null)
			{
				obj = stirrupHook.Name;
				if (obj != null)
				{
					goto IL_03b3;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_03b3;
			IL_047e:
			object obj2;
			dictionary["StructuralStirrupHook"] = obj2;
			dictionary["AnchorAtBeamHeight"] = AnchorAtBeamHeight;
			dictionary["TopAnchorMultiplier"] = TopAnchorMultiplier;
			dictionary["BottomAnchorMultiplier"] = BottomAnchorMultiplier;
			dictionary["ConcreteCover"] = ConcreteCover;
			dictionary["SupportReinforcementDivisor"] = SupportReinforcementDivisor;
			dictionary["MidspanReinforcementDivisor"] = MidspanReinforcementDivisor;
			Dictionary<string, object> dictionary2 = dictionary;
			if (bool_30)
			{
				dictionary2["Filter1Span2Col"] = Filter1Span2Col;
				dictionary2["Filter1Span2Beam"] = Filter1Span2Beam;
				dictionary2["FilterMultiBeamOnly"] = FilterMultiBeamOnly;
				dictionary2["FilterMultiMixed"] = FilterMultiMixed;
				dictionary2["FilterWidthMinEnabled"] = FilterWidthMinEnabled;
				dictionary2["FilterWidthMin"] = FilterWidthMin;
				dictionary2["FilterWidthMaxEnabled"] = FilterWidthMaxEnabled;
				dictionary2["FilterWidthMax"] = FilterWidthMax;
				dictionary2["FilterAlreadyConfigured"] = FilterAlreadyConfigured;
				dictionary2["FilterNotConfigured"] = FilterNotConfigured;
				dictionary2["FilterLengthRangeEnabled"] = FilterLengthRangeEnabled;
				dictionary2["FilterLengthMin"] = FilterLengthMin;
				dictionary2["FilterLengthMax"] = FilterLengthMax;
			}
			dictionary2["LastSaved"] = DateTime.Now.ToString("o");
			string contents = JsonSerializerHelper.McUnYeWLV6q(dictionary2);
			File.WriteAllText(string_16, contents);
			return;
			IL_03b3:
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
					goto IL_047e;
				}
			}
			obj2 = "";
			goto IL_047e;
		}
		catch
		{
		}
	}

	public void cF1Uj6AcaXX()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			return;
		}
		try
		{
			string string_ = Path.Combine(ConfigFolderPath, "BeamQuickLayoutSettings.json");
			rTcUjr77Yyh(string_, bool_30: true);
		}
		catch
		{
		}
	}

	public void rTcUjr77Yyh(string string_16, bool bool_30)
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
				int.TryParse(dictionary["TopMainL1Quantity"].ToString(), out yE0UjkVnqUX);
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
				int.TryParse(dictionary["TopMainL2Quantity"].ToString(), out gxuUjYSy2ub);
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
				int.TryParse(dictionary["TopMainL3Quantity"].ToString(), out X26UjtKhKHF);
			}
			if (!dictionary.ContainsKey("IsTopMainL1") && dictionary.ContainsKey("TopMainDiameter"))
			{
				string text4 = dictionary["TopMainDiameter"].ToString();
				if (BarDiameters.Contains(text4))
				{
					TopMainL1Diameter = text4;
				}
				if (dictionary.ContainsKey("TopMainQuantity"))
				{
					int.TryParse(dictionary["TopMainQuantity"].ToString(), out yE0UjkVnqUX);
				}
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
				string text5 = dictionary["BottomMainL1Diameter"].ToString();
				if (BarDiameters.Contains(text5))
				{
					BottomMainL1Diameter = text5;
				}
			}
			if (dictionary.ContainsKey("BottomMainL1Quantity"))
			{
				int.TryParse(dictionary["BottomMainL1Quantity"].ToString(), out nbMUNnw1vuL);
			}
			if (dictionary.ContainsKey("IsBottomMainL2"))
			{
				IsBottomMainL2 = dictionary["IsBottomMainL2"].ToString() == "True";
			}
			if (dictionary.ContainsKey("BottomMainL2Diameter"))
			{
				string text6 = dictionary["BottomMainL2Diameter"].ToString();
				if (BarDiameters.Contains(text6))
				{
					BottomMainL2Diameter = text6;
				}
			}
			if (dictionary.ContainsKey("BottomMainL2Quantity"))
			{
				int.TryParse(dictionary["BottomMainL2Quantity"].ToString(), out JxcUNU1cQ2E);
			}
			if (dictionary.ContainsKey("IsBottomMainL3"))
			{
				IsBottomMainL3 = dictionary["IsBottomMainL3"].ToString() == "True";
			}
			if (dictionary.ContainsKey("BottomMainL3Diameter"))
			{
				string text7 = dictionary["BottomMainL3Diameter"].ToString();
				if (BarDiameters.Contains(text7))
				{
					BottomMainL3Diameter = text7;
				}
			}
			if (dictionary.ContainsKey("BottomMainL3Quantity"))
			{
				int.TryParse(dictionary["BottomMainL3Quantity"].ToString(), out ItyUNicqmGY);
			}
			if (!dictionary.ContainsKey("IsBottomMainL1") && dictionary.ContainsKey("BottomMainDiameter"))
			{
				string text8 = dictionary["BottomMainDiameter"].ToString();
				if (BarDiameters.Contains(text8))
				{
					BottomMainL1Diameter = text8;
				}
				if (dictionary.ContainsKey("BottomMainQuantity"))
				{
					int.TryParse(dictionary["BottomMainQuantity"].ToString(), out nbMUNnw1vuL);
				}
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
				string text9 = dictionary["TopAddL1Diameter"].ToString();
				if (BarDiameters.Contains(text9))
				{
					TopAddL1Diameter = text9;
				}
			}
			if (dictionary.ContainsKey("TopAddL1Quantity"))
			{
				int.TryParse(dictionary["TopAddL1Quantity"].ToString(), out nWGUNMY973I);
			}
			if (dictionary.ContainsKey("IsTopAddL2"))
			{
				IsTopAddL2 = dictionary["IsTopAddL2"].ToString() == "True";
			}
			if (dictionary.ContainsKey("TopAddL2Diameter"))
			{
				string text10 = dictionary["TopAddL2Diameter"].ToString();
				if (BarDiameters.Contains(text10))
				{
					TopAddL2Diameter = text10;
				}
			}
			if (dictionary.ContainsKey("TopAddL2Quantity"))
			{
				int.TryParse(dictionary["TopAddL2Quantity"].ToString(), out iOyUNmTEce5);
			}
			if (string.IsNullOrEmpty(TopAddL1Diameter) && dictionary.ContainsKey("TopAddDiameter"))
			{
				string text11 = dictionary["TopAddDiameter"].ToString();
				if (BarDiameters.Contains(text11))
				{
					TopAddL1Diameter = text11;
				}
				if (dictionary.ContainsKey("TopAddQuantity"))
				{
					int.TryParse(dictionary["TopAddQuantity"].ToString(), out nWGUNMY973I);
				}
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
				string text12 = dictionary["BottomAddL1Diameter"].ToString();
				if (BarDiameters.Contains(text12))
				{
					BottomAddL1Diameter = text12;
				}
			}
			if (dictionary.ContainsKey("BottomAddL1Quantity"))
			{
				int.TryParse(dictionary["BottomAddL1Quantity"].ToString(), out zdHUNcgtpVn);
			}
			if (dictionary.ContainsKey("IsBottomAddL2"))
			{
				IsBottomAddL2 = dictionary["IsBottomAddL2"].ToString() == "True";
			}
			if (dictionary.ContainsKey("BottomAddL2Diameter"))
			{
				string text13 = dictionary["BottomAddL2Diameter"].ToString();
				if (BarDiameters.Contains(text13))
				{
					BottomAddL2Diameter = text13;
				}
			}
			if (dictionary.ContainsKey("BottomAddL2Quantity"))
			{
				int.TryParse(dictionary["BottomAddL2Quantity"].ToString(), out mFlUNZG2idw);
			}
			if (string.IsNullOrEmpty(BottomAddL1Diameter) && dictionary.ContainsKey("BottomAddDiameter"))
			{
				string text14 = dictionary["BottomAddDiameter"].ToString();
				if (BarDiameters.Contains(text14))
				{
					BottomAddL1Diameter = text14;
				}
				if (dictionary.ContainsKey("BottomAddQuantity"))
				{
					int.TryParse(dictionary["BottomAddQuantity"].ToString(), out zdHUNcgtpVn);
				}
			}
			if (dictionary.ContainsKey("IsLimitAddRebar"))
			{
				IsLimitAddRebar = dictionary["IsLimitAddRebar"].ToString() == "True";
			}
			if (dictionary.ContainsKey("AddRebarLimit"))
			{
				double.TryParse(dictionary["AddRebarLimit"].ToString(), out EP3UNRTK8NI);
			}
			if (dictionary.ContainsKey("ApplyStirrup"))
			{
				ApplyStirrup = dictionary["ApplyStirrup"].ToString() == "True";
			}
			if (dictionary.ContainsKey("StirrupDiameter"))
			{
				string text15 = dictionary["StirrupDiameter"].ToString();
				if (BarDiameters.Contains(text15))
				{
					StirrupDiameter = text15;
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
				double.TryParse(dictionary["StirrupSpacingSupport"].ToString(), out AQrUNfYn4lP);
			}
			if (dictionary.ContainsKey("StirrupSpacingCenter"))
			{
				double.TryParse(dictionary["StirrupSpacingCenter"].ToString(), out c17UNI2JOVA);
			}
			if (dictionary.ContainsKey("StirrupDistribution"))
			{
				Enum.TryParse<StirrupDistributionType>(dictionary["StirrupDistribution"].ToString(), out JFuUN2g2vGj);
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
				string sZqZketgEWN = dictionary["StructuralStirrupHook"].ToString();
				RebarHookType rebarHookType2 = StirrupHookTypes.FirstOrDefault((RebarHookType rebarHookType3) => rebarHookType3.Name == sZqZketgEWN);
				if (rebarHookType2 != null)
				{
					StructuralStirrupHook = rebarHookType2;
				}
			}
			if (dictionary.ContainsKey("SmartStirrupLimit"))
			{
				double.TryParse(dictionary["SmartStirrupLimit"].ToString(), out Bd6UNS5FLJp);
			}
			if (dictionary.ContainsKey("SmartStirrupSpacing"))
			{
				double.TryParse(dictionary["SmartStirrupSpacing"].ToString(), out fIaUNWv5Lkw);
			}
			if (dictionary.ContainsKey("AnchorAtBeamHeight"))
			{
				AnchorAtBeamHeight = dictionary["AnchorAtBeamHeight"].ToString() == "True";
			}
			if (dictionary.ContainsKey("TopAnchorMultiplier"))
			{
				double.TryParse(dictionary["TopAnchorMultiplier"].ToString(), out lpNUNhZWsc4);
			}
			if (dictionary.ContainsKey("BottomAnchorMultiplier"))
			{
				double.TryParse(dictionary["BottomAnchorMultiplier"].ToString(), out MdMUNwh34Z0);
			}
			if (dictionary.ContainsKey("ConcreteCover"))
			{
				double.TryParse(dictionary["ConcreteCover"].ToString(), out cXgUNQp8Ji0);
			}
			if (dictionary.ContainsKey("SupportReinforcementDivisor"))
			{
				double.TryParse(dictionary["SupportReinforcementDivisor"].ToString(), out inhUN60lgYy);
			}
			if (dictionary.ContainsKey("MidspanReinforcementDivisor"))
			{
				double.TryParse(dictionary["MidspanReinforcementDivisor"].ToString(), out fbEUNrBLm1o);
			}
			if (bool_30)
			{
				if (dictionary.ContainsKey("Filter1Span2Col"))
				{
					Filter1Span2Col = dictionary["Filter1Span2Col"].ToString() == "True";
				}
				if (dictionary.ContainsKey("Filter1Span2Beam"))
				{
					Filter1Span2Beam = dictionary["Filter1Span2Beam"].ToString() == "True";
				}
				if (dictionary.ContainsKey("FilterMultiBeamOnly"))
				{
					FilterMultiBeamOnly = dictionary["FilterMultiBeamOnly"].ToString() == "True";
				}
				if (dictionary.ContainsKey("FilterMultiMixed"))
				{
					FilterMultiMixed = dictionary["FilterMultiMixed"].ToString() == "True";
				}
				if (dictionary.ContainsKey("FilterWidthMinEnabled"))
				{
					FilterWidthMinEnabled = dictionary["FilterWidthMinEnabled"].ToString() == "True";
				}
				if (dictionary.ContainsKey("FilterWidthMin"))
				{
					double.TryParse(dictionary["FilterWidthMin"].ToString(), out uJUUNKTX6by);
				}
				if (dictionary.ContainsKey("FilterWidthMaxEnabled"))
				{
					FilterWidthMaxEnabled = dictionary["FilterWidthMaxEnabled"].ToString() == "True";
				}
				if (dictionary.ContainsKey("FilterWidthMax"))
				{
					double.TryParse(dictionary["FilterWidthMax"].ToString(), out mX9UN4n3LKL);
				}
				if (dictionary.ContainsKey("FilterAlreadyConfigured"))
				{
					FilterAlreadyConfigured = dictionary["FilterAlreadyConfigured"].ToString() == "True";
				}
				if (dictionary.ContainsKey("FilterNotConfigured"))
				{
					FilterNotConfigured = dictionary["FilterNotConfigured"].ToString() == "True";
				}
				if (dictionary.ContainsKey("FilterLengthRangeEnabled"))
				{
					FilterLengthRangeEnabled = dictionary["FilterLengthRangeEnabled"].ToString() == "True";
				}
				if (dictionary.ContainsKey("FilterLengthMin"))
				{
					double.TryParse(dictionary["FilterLengthMin"].ToString(), out TSuUNkuScq7);
				}
				if (dictionary.ContainsKey("FilterLengthMax"))
				{
					double.TryParse(dictionary["FilterLengthMax"].ToString(), out MqTUNA7h3NP);
				}
			}
			OnPropertyChanged("TopMainL1Quantity");
			OnPropertyChanged("TopMainL2Quantity");
			OnPropertyChanged("TopMainL3Quantity");
			OnPropertyChanged("BottomMainL1Quantity");
			OnPropertyChanged("BottomMainL2Quantity");
			OnPropertyChanged("BottomMainL3Quantity");
			if (bool_30)
			{
				OnPropertyChanged("FilterWidthMinEnabled");
				OnPropertyChanged("FilterWidthMin");
				OnPropertyChanged("FilterWidthMaxEnabled");
				OnPropertyChanged("FilterWidthMax");
			}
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
			rIfUjDFMvIB();
		}
		catch
		{
		}
	}

	private void zaTUjXFnBmX()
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
				HtStructural.Addin.Services.V2.BeamDetailingSettings beamDetailingSettings = BeamDetailingSettingsStorage.xrasxCF7ngf();
				beamDetailingSettings.QuickLayoutConfigFolderPath = folderBrowserDialog.SelectedPath;
				BeamDetailingSettingsStorage.U7DsxLKKFxN(beamDetailingSettings);
			}
			catch
			{
			}
			try
			{
				HtStructural.Addin.Services.BeamDetailingSettings beamDetailingSettings2 = BeamConfigStorage.jFEsHpmlxjc();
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

	private void YE1Uj0cyyWC()
	{
		try
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
			{
				Title = "Chọn file cấu hình bố trí dầm",
				Filter = "Cấu hình dầm (*.quickcfg)|*.quickcfg|JSON Files (*.json)|*.json|All Files (*.*)|*.*",
				DefaultExt = ".quickcfg"
			};
			if (Directory.Exists(ConfigFolderPath))
			{
				openFileDialog.InitialDirectory = ConfigFolderPath;
			}
			if (openFileDialog.ShowDialog() == true)
			{
				rTcUjr77Yyh(openFileDialog.FileName, bool_30: false);
			}
		}
		catch
		{
		}
	}

	private void icVUj2NtIsT()
	{
		try
		{
			Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
			{
				Title = "Lưu file cấu hình bố trí dầm",
				Filter = "Cấu hình dầm (*.quickcfg)|*.quickcfg|JSON Files (*.json)|*.json|All Files (*.*)|*.*",
				DefaultExt = ".quickcfg",
				FileName = "BeamQuickLayout"
			};
			if (Directory.Exists(ConfigFolderPath))
			{
				saveFileDialog.InitialDirectory = ConfigFolderPath;
			}
			if (saveFileDialog.ShowDialog() == true)
			{
				JigUjQohS9c(saveFileDialog.FileName, bool_30: false);
			}
		}
		catch
		{
		}
	}

	[CompilerGenerated]
	private bool vfmUjfE1iex(BeamQuickLayoutGroupItemV2 beamQuickLayoutGroupItemV2_0)
	{
		if (beamQuickLayoutGroupItemV2_0.FilterCategory == "1S2C" && !Filter1Span2Col)
		{
			return false;
		}
		if (beamQuickLayoutGroupItemV2_0.FilterCategory == "1S2B" && !Filter1Span2Beam)
		{
			return false;
		}
		if (beamQuickLayoutGroupItemV2_0.FilterCategory == "MSB" && !FilterMultiBeamOnly)
		{
			return false;
		}
		if (!(beamQuickLayoutGroupItemV2_0.FilterCategory == "MSM") || FilterMultiMixed)
		{
			if (!FilterWidthMinEnabled || !(beamQuickLayoutGroupItemV2_0.Width < FilterWidthMin))
			{
				if (!FilterWidthMaxEnabled || !(beamQuickLayoutGroupItemV2_0.Width > FilterWidthMax))
				{
					if (!FilterLengthRangeEnabled || (!(beamQuickLayoutGroupItemV2_0.TotalLength <= FilterLengthMin) && !(beamQuickLayoutGroupItemV2_0.TotalLength >= FilterLengthMax)))
					{
						if (!FilterAlreadyConfigured || !beamQuickLayoutGroupItemV2_0.HasRebarConfig)
						{
							if (!FilterNotConfigured || beamQuickLayoutGroupItemV2_0.HasRebarConfig)
							{
								return true;
							}
							return false;
						}
						return false;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	[CompilerGenerated]
	private void YZWUjIAv6Ln()
	{
		TwNUjbj4vIN();
		OnSelectionChanged?.Invoke();
	}

	[CompilerGenerated]
	private void s0oUjyYqBgT()
	{
		TwNUjbj4vIN();
		OnSelectionChanged?.Invoke();
	}

	[CompilerGenerated]
	private void g4SUjSXfw21(object object_3)
	{
		foreach (BeamQuickLayoutLevelItemV2 levelGroup in LevelGroups)
		{
			Action selectionChangedCallback = levelGroup.SelectionChangedCallback;
			levelGroup.SelectionChangedCallback = null;
			foreach (BeamQuickLayoutGroupItemV2 group in levelGroup.Groups)
			{
				if (group.IsVisible)
				{
					group.IsSelected = true;
				}
			}
			levelGroup.IsSelected = true;
			levelGroup.SelectionChangedCallback = selectionChangedCallback;
		}
		TwNUjbj4vIN();
		OnSelectionChanged?.Invoke();
	}

	[CompilerGenerated]
	private void dsvUjW97fWY(object object_3)
	{
		foreach (BeamQuickLayoutLevelItemV2 levelGroup in LevelGroups)
		{
			Action selectionChangedCallback = levelGroup.SelectionChangedCallback;
			levelGroup.SelectionChangedCallback = null;
			foreach (BeamQuickLayoutGroupItemV2 group in levelGroup.Groups)
			{
				if (group.IsVisible)
				{
					group.IsSelected = false;
				}
			}
			levelGroup.IsSelected = false;
			levelGroup.SelectionChangedCallback = selectionChangedCallback;
		}
		TwNUjbj4vIN();
		OnSelectionChanged?.Invoke();
	}

	[CompilerGenerated]
	private void hOPUj8Hjmme(object object_3)
	{
		IsConfirmed = true;
		i1WUjwhWdLi();
		OnApply?.Invoke(this);
	}

	[CompilerGenerated]
	private void bpfUj5eV7FB(object object_3)
	{
		IsConfirmed = false;
		(object_3 as Window)?.Close();
	}

	[CompilerGenerated]
	private void HsGUjui24ph(object object_3)
	{
		zaTUjXFnBmX();
	}

	[CompilerGenerated]
	private void UqTUj1MBIRj(object object_3)
	{
		YE1Uj0cyyWC();
	}

	[CompilerGenerated]
	private void nNZUj7sH2yT(object object_3)
	{
		icVUj2NtIsT();
	}

	[CompilerGenerated]
	private void clPUjOJCO6h(object object_3)
	{
		gNAUjBjAbxQ();
	}

	[CompilerGenerated]
	private void m4LUjqis83e(object object_3)
	{
		PYrUjGT1poy();
	}

	[CompilerGenerated]
	private void gnYUjgfDgCH(object object_3)
	{
		drvUjh3LvFc();
	}

	internal static bool cvu3DKwTf3fP9Bb2S4Kt()
	{
		return iF57nnwT2NKupoiM8Ctf == null;
	}
}
