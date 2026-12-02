using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class FoundationWorkspace : INotifyPropertyChanged
{
	private string xYNNv5D3We0 = "PILE";

	private DateTime? tVTNvufDQvO;

	private int rIINv1YJAX1;

	private int je1Nv7HCYGN;

	[CompilerGenerated]
	private readonly ObservableCollection<HtColumnBaseReaction> TirNvOisd8c = new ObservableCollection<HtColumnBaseReaction>();

	[CompilerGenerated]
	private readonly List<HtColumnBaseReaction> dNONvqnfymv = new List<HtColumnBaseReaction>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtFoundationComboItem> NAmNvgJfV4s = new ObservableCollection<HtFoundationComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> x4QNva6cfPD = new ObservableCollection<string>();

	private bool twuNvKN4MBl;

	[CompilerGenerated]
	private readonly ObservableCollection<HtPileCapModel> vc3NvEW45cX = new ObservableCollection<HtPileCapModel>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtStripFootingModel> JsXNv4uYLTw = new ObservableCollection<HtStripFootingModel>();

	[CompilerGenerated]
	private readonly ObservableCollection<IsolatedFootingDesignRow> EAXNvocsbey = new ObservableCollection<IsolatedFootingDesignRow>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtSoilBay> JD1NvkdL7Fo = new ObservableCollection<HtSoilBay>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtOuterVertex> m5SNvA55oUY = new ObservableCollection<HtOuterVertex>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtTieBeamModel> DMwNvFUVylq = new ObservableCollection<HtTieBeamModel>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtPileModel> ABANvYak7fj = new ObservableCollection<HtPileModel>();

	[CompilerGenerated]
	private Action? i4pNvdjgMn4;

	private bool uPBNvp1ULrW;

	[CompilerGenerated]
	private readonly List<HtShellQuad> K91NvtCkx7w = new List<HtShellQuad>();

	private double OOQNvza3uF5 = 0.3;

	private double ivoNBV5XaSl = 0.7;

	private bool OhhNBnjjcel = true;

	private double ornNBsDJ52a = 1.2;

	private double HndNBH4JnZK = 0.3;

	private double wMENBUWQMfM = 180.0;

	private double dNrNBLM0GXB = 15000.0;

	private double hulNBCFQK4B = 20.0;

	private double vlINBiVZvAF = 0.28;

	private double EOtNBeaMSLd = 18.5;

	private double W4HNBlyqZ68 = 30.0;

	private double dP8NBMoV3C0;

	private string zSDNB9njIMv = "both";

	private bool nK1NBxTDWW9 = true;

	private bool uxeNBmDtjwX = true;

	[CompilerGenerated]
	private readonly List<(double, double, double, double)> SScNBjGlunD = new List<(double, double, double, double)>();

	[CompilerGenerated]
	private readonly List<HtVec> Fu1NBNgaWFM = new List<HtVec>();

	private bool LAxNBccTRd9 = true;

	private bool Xb3NBTv0NyB = true;

	private bool B80NB37cQo8;

	private double FEWNBZnX35U = 0.25;

	private string kxeNBPvcKTm = "Auto";

	private bool nABNBRe2Hx9 = true;

	private double kR2NBJDpyqZ = 0.1;

	private double Nv8NBDwAlJa = 1.2;

	private bool hUhNBbJjhF6 = true;

	private bool iOSNBvMJbNX = true;

	private bool cHpNBBOmvT4 = true;

	private bool H70NBGX84uu = true;

	private double M9JNBhHRnYV = 25000.0;

	private double C6PNBwAr7os = 30000.0;

	private double WK7NBQNBUwU = 400.0;

	private double sLaNB6Y5QgH = 0.3;

	private string b4vNBrxJWCT = "Round";

	private double CEqNBXvSort = 0.7;

	private double je0NB0hG4VB = 0.25;

	private double DhRNB2STLKY = 0.9;

	private double UrwNBfToYbB = 0.3;

	private double cB9NBI44X5O = 0.6;

	[CompilerGenerated]
	private readonly ObservableCollection<HtPileCapModel> aypNByNVmrG = new ObservableCollection<HtPileCapModel>();

	private HtPileCapModel? I76NBSsuZmx;

	private bool t1gNBWbmwNW;

	private HtTieBeamModel? luoNB8Cs75F;

	[CompilerGenerated]
	private readonly ObservableCollection<HtStripFootingModel> ilaNB5kNxFM = new ObservableCollection<HtStripFootingModel>();

	private HtStripFootingModel? qX3NBuDeOb7;

	private bool LaNNB11mMNn;

	private IsolatedFootingDesignRow? MnDNB7Ks8yT;

	private double UltNBOgDbsx = 0.6;

	private double R5jNBqGlPRv = 1.5;

	private double E1INBgapmY9 = 180.0;

	private string GpcNBa5fg6h = "B20";

	private string dGHNBKDZRfb = "CB300-V";

	private double DbeNBEXEUnw = 50.0;

	private double HjjNB4esuSe = 18.5;

	private double XIwNBoZWHbB = 18.0;

	private double I2ONBka3O2A = 15.0;

	private string vV5NBA0xMSm = "Chamfered";

	private bool wsCNBF4B0ij = true;

	private bool rUTNBYGM6EY;

	private string TErNBdMyKUi = "TAT CA";

	private string WLcNBpYvlQT = "UCOMBO1";

	private string gxJNBtauESk = "Piles";

	private bool fMrNBz9b4Dd;

	private string REbNGVssHNu = "Chua chay phan tich mong.";

	private bool jw1NGn58nV4 = true;

	private bool hkeNGsMDrfA = true;

	private bool R9ZNGHRnOgK = true;

	private bool nI8NGUtUOdg = true;

	private bool HSSNGLHwJ5s = true;

	private bool KwgNGCLbURW = true;

	private bool HxpNGik1jCZ = true;

	private bool D4sNGeCtaGp = true;

	private bool yWoNGlR9LP3 = true;

	private bool GsRNGMytOXT = true;

	private bool eIrNG9AitiB = true;

	private bool EkgNGxbELBQ = true;

	private bool mZmNGm4ZiGK = true;

	private bool CVrNGjPZ97u = true;

	private bool C1MNGNy3s73 = true;

	private double JgfNGcd1wsE = 1.0;

	private bool YENNGT5lJ9x;

	private bool gFING3lYldA = true;

	private double iIvNGZrX1ra = 1.0;

	private bool twHNGPLTZPM = true;

	private static object H3C1Oh64FdSOprMPHyJb;

	public string WorkspaceKind
	{
		get
		{
			return xYNNv5D3We0;
		}
		set
		{
			if (!string.Equals(xYNNv5D3We0, value, StringComparison.OrdinalIgnoreCase))
			{
				xYNNv5D3We0 = value ?? "PILE";
				Fj2NvSJcqP5("WorkspaceKind");
				Fj2NvSJcqP5("SyncStatusDisplay");
			}
		}
	}

	public DateTime? LastReactionSyncTime
	{
		get
		{
			return tVTNvufDQvO;
		}
		set
		{
			if (tVTNvufDQvO != value)
			{
				tVTNvufDQvO = value;
				Fj2NvSJcqP5("LastReactionSyncTime");
				Fj2NvSJcqP5("SyncStatusDisplay");
			}
		}
	}

	public int SyncedComboCount
	{
		get
		{
			return rIINv1YJAX1;
		}
		set
		{
			if (rIINv1YJAX1 != value)
			{
				rIINv1YJAX1 = value;
				Fj2NvSJcqP5("SyncedComboCount");
				Fj2NvSJcqP5("SyncStatusDisplay");
			}
		}
	}

	public int SyncedNodeCount
	{
		get
		{
			return je1Nv7HCYGN;
		}
		set
		{
			if (je1Nv7HCYGN != value)
			{
				je1Nv7HCYGN = value;
				Fj2NvSJcqP5("SyncedNodeCount");
				Fj2NvSJcqP5("SyncStatusDisplay");
			}
		}
	}

	public string SyncStatusDisplay
	{
		get
		{
			if (!LastReactionSyncTime.HasValue)
			{
				return "Chua dong bo phan luc tu khung 3D";
			}
			return $"Dong bo luc {LastReactionSyncTime.Value:HH:mm:ss} ({SyncedNodeCount} nut x {SyncedComboCount} to hop)";
		}
	}

	public ObservableCollection<HtColumnBaseReaction> BaseReactions
	{
		[CompilerGenerated]
		get
		{
			return TirNvOisd8c;
		}
	}

	public List<HtColumnBaseReaction> AllBaseReactions
	{
		[CompilerGenerated]
		get
		{
			return dNONvqnfymv;
		}
	}

	public ObservableCollection<HtFoundationComboItem> FoundationCombos
	{
		[CompilerGenerated]
		get
		{
			return NAmNvgJfV4s;
		}
	}

	public ObservableCollection<string> ComboFilterOptions
	{
		[CompilerGenerated]
		get
		{
			return x4QNva6cfPD;
		}
	}

	public bool IsBatchUpdatingCombos
	{
		get
		{
			return twuNvKN4MBl;
		}
		set
		{
			twuNvKN4MBl = value;
			Fj2NvSJcqP5("IsBatchUpdatingCombos");
		}
	}

	public ObservableCollection<HtPileCapModel> PileCaps
	{
		[CompilerGenerated]
		get
		{
			return vc3NvEW45cX;
		}
	}

	public ObservableCollection<HtStripFootingModel> StripFootings
	{
		[CompilerGenerated]
		get
		{
			return JsXNv4uYLTw;
		}
	}

	public ObservableCollection<IsolatedFootingDesignRow> SingleFootings
	{
		[CompilerGenerated]
		get
		{
			return EAXNvocsbey;
		}
	}

	public ObservableCollection<HtSoilBay> SoilBays
	{
		[CompilerGenerated]
		get
		{
			return JD1NvkdL7Fo;
		}
	}

	public ObservableCollection<HtOuterVertex> OuterPolygon
	{
		[CompilerGenerated]
		get
		{
			return m5SNvA55oUY;
		}
	}

	public ObservableCollection<HtTieBeamModel> TieBeams
	{
		[CompilerGenerated]
		get
		{
			return DMwNvFUVylq;
		}
	}

	public ObservableCollection<HtPileModel> AllPiles
	{
		[CompilerGenerated]
		get
		{
			return ABANvYak7fj;
		}
	}

	public List<HtShellQuad> CapMeshQuads
	{
		[CompilerGenerated]
		get
		{
			return K91NvtCkx7w;
		}
	}

	public double DefaultStripBeamWidth
	{
		get
		{
			return OOQNvza3uF5;
		}
		set
		{
			if (Math.Abs(OOQNvza3uF5 - value) > 0.0001)
			{
				OOQNvza3uF5 = value;
				Fj2NvSJcqP5("DefaultStripBeamWidth");
				Fj2NvSJcqP5("SelectedStripBeamSection");
			}
		}
	}

	public double DefaultStripBeamHeight
	{
		get
		{
			return ivoNBV5XaSl;
		}
		set
		{
			if (Math.Abs(ivoNBV5XaSl - value) > 0.0001)
			{
				ivoNBV5XaSl = value;
				Fj2NvSJcqP5("DefaultStripBeamHeight");
				Fj2NvSJcqP5("SelectedStripBeamSection");
			}
		}
	}

	public bool AutoUpdateReactionsBeforeFemSolve
	{
		get
		{
			return OhhNBnjjcel;
		}
		set
		{
			if (OhhNBnjjcel != value)
			{
				OhhNBnjjcel = value;
				Fj2NvSJcqP5("AutoUpdateReactionsBeforeFemSolve");
			}
		}
	}

	public string SelectedStripBeamSection
	{
		get
		{
			return $"{DefaultStripBeamWidth * 1000.0:F0}x{DefaultStripBeamHeight * 1000.0:F0}";
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return;
			}
			string text = value.Trim();
			char[] separator = new char[4] { 'x', 'X', '*', ' ' };
			string[] array = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length >= 2 && HtStripFootingModel.TryParseInvariant(array[0], out var result) && HtStripFootingModel.TryParseInvariant(array[1], out var result2))
			{
				if (result > 10.0)
				{
					result /= 1000.0;
				}
				if (!(result2 <= 10.0))
				{
					result2 /= 1000.0;
				}
				DefaultStripBeamWidth = result;
				DefaultStripBeamHeight = result2;
			}
		}
	}

	public double DefaultStripFlangeWidth
	{
		get
		{
			return ornNBsDJ52a;
		}
		set
		{
			if (Math.Abs(ornNBsDJ52a - value) > 0.0001)
			{
				ornNBsDJ52a = value;
				Fj2NvSJcqP5("DefaultStripFlangeWidth");
			}
		}
	}

	public double DefaultStripFlangeThickness
	{
		get
		{
			return HndNBH4JnZK;
		}
		set
		{
			if (Math.Abs(HndNBH4JnZK - value) > 0.0001)
			{
				HndNBH4JnZK = value;
				Fj2NvSJcqP5("DefaultStripFlangeThickness");
			}
		}
	}

	public double DefaultStripRtc
	{
		get
		{
			return wMENBUWQMfM;
		}
		set
		{
			if (Math.Abs(wMENBUWQMfM - value) > 0.0001)
			{
				wMENBUWQMfM = value;
				Fj2NvSJcqP5("DefaultStripRtc");
			}
		}
	}

	public double StripSoilModulusCz
	{
		get
		{
			return dNrNBLM0GXB;
		}
		set
		{
			if (Math.Abs(dNrNBLM0GXB - value) > 0.0001)
			{
				dNrNBLM0GXB = value;
				Fj2NvSJcqP5("StripSoilModulusCz");
			}
		}
	}

	public double DefaultSoilE0
	{
		get
		{
			return hulNBCFQK4B;
		}
		set
		{
			if (Math.Abs(hulNBCFQK4B - value) > 0.0001)
			{
				hulNBCFQK4B = value;
				Fj2NvSJcqP5("DefaultSoilE0");
				Fj2NvSJcqP5("DefaultSoilE0Text");
			}
		}
	}

	public double DefaultSoilNu
	{
		get
		{
			return vlINBiVZvAF;
		}
		set
		{
			if (Math.Abs(vlINBiVZvAF - value) > 0.0001)
			{
				vlINBiVZvAF = value;
				Fj2NvSJcqP5("DefaultSoilNu");
				Fj2NvSJcqP5("DefaultSoilNuText");
			}
		}
	}

	public double DefaultSoilGamma
	{
		get
		{
			return EOtNBeaMSLd;
		}
		set
		{
			if (Math.Abs(EOtNBeaMSLd - value) > 0.0001)
			{
				EOtNBeaMSLd = value;
				Fj2NvSJcqP5("DefaultSoilGamma");
				Fj2NvSJcqP5("DefaultSoilGammaText");
			}
		}
	}

	public double DefaultSoilPhi
	{
		get
		{
			return W4HNBlyqZ68;
		}
		set
		{
			if (Math.Abs(W4HNBlyqZ68 - value) > 0.0001)
			{
				W4HNBlyqZ68 = value;
				Fj2NvSJcqP5("DefaultSoilPhi");
			}
		}
	}

	public double DefaultSoilCohesion
	{
		get
		{
			return dP8NBMoV3C0;
		}
		set
		{
			if (Math.Abs(dP8NBMoV3C0 - value) > 0.0001)
			{
				dP8NBMoV3C0 = value;
				Fj2NvSJcqP5("DefaultSoilCohesion");
			}
		}
	}

	public string DefaultSoilE0Text
	{
		get
		{
			return DefaultSoilE0.ToString("F1", CultureInfo.InvariantCulture);
		}
		set
		{
			if (HtStripFootingModel.TryParseInvariant(value, out var result) && !(result <= 0.0))
			{
				DefaultSoilE0 = result;
			}
		}
	}

	public string DefaultSoilNuText
	{
		get
		{
			return DefaultSoilNu.ToString("F2", CultureInfo.InvariantCulture);
		}
		set
		{
			if (HtStripFootingModel.TryParseInvariant(value, out var result) && result >= 0.0 && !(result >= 0.5))
			{
				DefaultSoilNu = result;
			}
		}
	}

	public string DefaultSoilGammaText
	{
		get
		{
			return DefaultSoilGamma.ToString("F1", CultureInfo.InvariantCulture);
		}
		set
		{
			if (HtStripFootingModel.TryParseInvariant(value, out var result) && result > 0.0)
			{
				DefaultSoilGamma = result;
			}
		}
	}

	public string StripDirectionMode
	{
		get
		{
			return zSDNB9njIMv;
		}
		set
		{
			if (zSDNB9njIMv != value)
			{
				zSDNB9njIMv = value ?? "both";
				Fj2NvSJcqP5("StripDirectionMode");
			}
		}
	}

	public bool StripOuterWingMode
	{
		get
		{
			return nK1NBxTDWW9;
		}
		set
		{
			if (nK1NBxTDWW9 != value)
			{
				nK1NBxTDWW9 = value;
				Fj2NvSJcqP5("StripOuterWingMode");
			}
		}
	}

	public bool ShowStripMiters
	{
		get
		{
			return uxeNBmDtjwX;
		}
		set
		{
			if (uxeNBmDtjwX != value)
			{
				uxeNBmDtjwX = value;
				Fj2NvSJcqP5("ShowStripMiters");
			}
		}
	}

	public List<(double X1, double Y1, double X2, double Y2)> AllMiterLines
	{
		[CompilerGenerated]
		get
		{
			return SScNBjGlunD;
		}
	}

	public List<HtVec> ExteriorFlangeRingPolygon
	{
		[CompilerGenerated]
		get
		{
			return Fu1NBNgaWFM;
		}
	}

	public bool ShowStripHatch
	{
		get
		{
			return LAxNBccTRd9;
		}
		set
		{
			if (LAxNBccTRd9 != value)
			{
				LAxNBccTRd9 = value;
				Fj2NvSJcqP5("ShowStripHatch");
			}
		}
	}

	public bool ShowStripFlanges
	{
		get
		{
			return Xb3NBTv0NyB;
		}
		set
		{
			if (Xb3NBTv0NyB != value)
			{
				Xb3NBTv0NyB = value;
				Fj2NvSJcqP5("ShowStripFlanges");
			}
		}
	}

	public bool ShowStripBeamWebs
	{
		get
		{
			return B80NB37cQo8;
		}
		set
		{
			if (B80NB37cQo8 != value)
			{
				B80NB37cQo8 = value;
				Fj2NvSJcqP5("ShowStripBeamWebs");
			}
		}
	}

	public double MeshElementSize
	{
		get
		{
			return FEWNBZnX35U;
		}
		set
		{
			if (Math.Abs(FEWNBZnX35U - value) > 0.0001)
			{
				FEWNBZnX35U = Math.Max(0.05, Math.Min(3.0, value));
				Fj2NvSJcqP5("MeshElementSize");
			}
		}
	}

	public string MeshMethod
	{
		get
		{
			return kxeNBPvcKTm;
		}
		set
		{
			if (kxeNBPvcKTm != value)
			{
				kxeNBPvcKTm = value ?? "Auto";
				Fj2NvSJcqP5("MeshMethod");
			}
		}
	}

	public bool MeshUseEmitters
	{
		get
		{
			return nABNBRe2Hx9;
		}
		set
		{
			if (nABNBRe2Hx9 != value)
			{
				nABNBRe2Hx9 = value;
				Fj2NvSJcqP5("MeshUseEmitters");
			}
		}
	}

	public double MeshEmitterH0
	{
		get
		{
			return kR2NBJDpyqZ;
		}
		set
		{
			if (Math.Abs(kR2NBJDpyqZ - value) > 0.0001)
			{
				kR2NBJDpyqZ = Math.Max(0.02, Math.Min(1.0, value));
				Fj2NvSJcqP5("MeshEmitterH0");
			}
		}
	}

	public double MeshGrowthQ
	{
		get
		{
			return Nv8NBDwAlJa;
		}
		set
		{
			if (Math.Abs(Nv8NBDwAlJa - value) > 0.0001)
			{
				Nv8NBDwAlJa = Math.Max(1.05, Math.Min(2.0, value));
				Fj2NvSJcqP5("MeshGrowthQ");
			}
		}
	}

	public bool MeshPreferQuad
	{
		get
		{
			return hUhNBbJjhF6;
		}
		set
		{
			if (hUhNBbJjhF6 != value)
			{
				hUhNBbJjhF6 = value;
				Fj2NvSJcqP5("MeshPreferQuad");
			}
		}
	}

	public bool MeshConforming
	{
		get
		{
			return iOSNBvMJbNX;
		}
		set
		{
			if (iOSNBvMJbNX != value)
			{
				iOSNBvMJbNX = value;
				Fj2NvSJcqP5("MeshConforming");
			}
		}
	}

	public bool MeshSmoothing
	{
		get
		{
			return cHpNBBOmvT4;
		}
		set
		{
			if (cHpNBBOmvT4 != value)
			{
				cHpNBBOmvT4 = value;
				Fj2NvSJcqP5("MeshSmoothing");
			}
		}
	}

	public bool MeshOrthogonalBay
	{
		get
		{
			return H70NBGX84uu;
		}
		set
		{
			if (H70NBGX84uu != value)
			{
				H70NBGX84uu = value;
				Fj2NvSJcqP5("MeshOrthogonalBay");
			}
		}
	}

	public double DefaultPileKz
	{
		get
		{
			return M9JNBhHRnYV;
		}
		set
		{
			if (Math.Abs(M9JNBhHRnYV - value) > 0.0001)
			{
				M9JNBhHRnYV = value;
				Fj2NvSJcqP5("DefaultPileKz");
			}
		}
	}

	public double DefaultSoilCz
	{
		get
		{
			return C6PNBwAr7os;
		}
		set
		{
			if (Math.Abs(C6PNBwAr7os - value) > 0.0001)
			{
				C6PNBwAr7os = value;
				Fj2NvSJcqP5("DefaultSoilCz");
			}
		}
	}

	public double DefaultRallow
	{
		get
		{
			return WK7NBQNBUwU;
		}
		set
		{
			if (Math.Abs(WK7NBQNBUwU - value) > 0.0001)
			{
				WK7NBQNBUwU = value;
				Fj2NvSJcqP5("DefaultRallow");
			}
		}
	}

	public double DefaultPileDiameter
	{
		get
		{
			return sLaNB6Y5QgH;
		}
		set
		{
			if (Math.Abs(sLaNB6Y5QgH - value) > 0.0001)
			{
				sLaNB6Y5QgH = value;
				Fj2NvSJcqP5("DefaultPileDiameter");
			}
		}
	}

	public string DefaultPileShape
	{
		get
		{
			return b4vNBrxJWCT;
		}
		set
		{
			if (b4vNBrxJWCT != value)
			{
				b4vNBrxJWCT = value ?? "Round";
				Fj2NvSJcqP5("DefaultPileShape");
			}
		}
	}

	public double DefaultCapHeight
	{
		get
		{
			return CEqNBXvSort;
		}
		set
		{
			if (Math.Abs(CEqNBXvSort - value) > 0.0001)
			{
				CEqNBXvSort = value;
				Fj2NvSJcqP5("DefaultCapHeight");
			}
		}
	}

	public double DefaultEdgeDistanceC0
	{
		get
		{
			return je0NB0hG4VB;
		}
		set
		{
			if (Math.Abs(je0NB0hG4VB - value) > 0.0001)
			{
				je0NB0hG4VB = value;
				Fj2NvSJcqP5("DefaultEdgeDistanceC0");
			}
		}
	}

	public double DefaultPileSpacing
	{
		get
		{
			return DhRNB2STLKY;
		}
		set
		{
			if (Math.Abs(DhRNB2STLKY - value) > 0.0001)
			{
				DhRNB2STLKY = value;
				Fj2NvSJcqP5("DefaultPileSpacing");
			}
		}
	}

	public double DefaultBeamWidth
	{
		get
		{
			return UrwNBfToYbB;
		}
		set
		{
			if (Math.Abs(UrwNBfToYbB - value) > 0.0001)
			{
				UrwNBfToYbB = value;
				Fj2NvSJcqP5("DefaultBeamWidth");
			}
		}
	}

	public double DefaultBeamHeight
	{
		get
		{
			return cB9NBI44X5O;
		}
		set
		{
			if (Math.Abs(cB9NBI44X5O - value) > 0.0001)
			{
				cB9NBI44X5O = value;
				Fj2NvSJcqP5("DefaultBeamHeight");
			}
		}
	}

	public ObservableCollection<HtPileCapModel> SelectedPileCaps
	{
		[CompilerGenerated]
		get
		{
			return aypNByNVmrG;
		}
	}

	public bool HasMultipleSelectedPileCaps => SelectedPileCaps.Count > 1;

	public HtPileCapModel? SelectedPileCap
	{
		get
		{
			return I76NBSsuZmx;
		}
		set
		{
			if (I76NBSsuZmx == value)
			{
				return;
			}
			if (I76NBSsuZmx != null)
			{
				I76NBSsuZmx.PropertyChanged -= rneNvPhZYNI;
			}
			I76NBSsuZmx = value;
			if (I76NBSsuZmx != null)
			{
				I76NBSsuZmx.PropertyChanged += rneNvPhZYNI;
				if (!SelectedPileCaps.Contains(I76NBSsuZmx))
				{
					SelectedPileCaps.Add(I76NBSsuZmx);
				}
			}
			Fj2NvSJcqP5("SelectedPileCap");
			Fj2NvSJcqP5("HasSelectedPileCap");
			Fj2NvSJcqP5("HasMultipleSelectedPileCaps");
			Fj2NvSJcqP5("HasNoSelection");
		}
	}

	public bool HasSelectedPileCap => I76NBSsuZmx != null;

	public HtTieBeamModel? SelectedTieBeam
	{
		get
		{
			return luoNB8Cs75F;
		}
		set
		{
			if (luoNB8Cs75F != value)
			{
				luoNB8Cs75F = value;
				Fj2NvSJcqP5("SelectedTieBeam");
				Fj2NvSJcqP5("HasSelectedTieBeam");
				Fj2NvSJcqP5("HasNoSelection");
			}
		}
	}

	public bool HasSelectedTieBeam => luoNB8Cs75F != null;

	public ObservableCollection<HtStripFootingModel> SelectedStripFootings
	{
		[CompilerGenerated]
		get
		{
			return ilaNB5kNxFM;
		}
	}

	public bool HasMultipleSelectedStripFootings => SelectedStripFootings.Count > 1;

	public HtStripFootingModel? SelectedStripFooting
	{
		get
		{
			return qX3NBuDeOb7;
		}
		set
		{
			if (qX3NBuDeOb7 == value)
			{
				return;
			}
			if (qX3NBuDeOb7 != null)
			{
				qX3NBuDeOb7.PropertyChanged -= ldINvRZWniR;
			}
			qX3NBuDeOb7 = value;
			if (qX3NBuDeOb7 != null)
			{
				qX3NBuDeOb7.PropertyChanged += ldINvRZWniR;
				if (!SelectedStripFootings.Contains(qX3NBuDeOb7))
				{
					SelectedStripFootings.Add(qX3NBuDeOb7);
				}
			}
			Fj2NvSJcqP5("SelectedStripFooting");
			Fj2NvSJcqP5("HasSelectedStripFooting");
			Fj2NvSJcqP5("HasMultipleSelectedStripFootings");
			Fj2NvSJcqP5("HasNoSelection");
		}
	}

	public bool HasSelectedStripFooting => qX3NBuDeOb7 != null;

	public IsolatedFootingDesignRow? SelectedSingleFooting
	{
		get
		{
			return MnDNB7Ks8yT;
		}
		set
		{
			if (MnDNB7Ks8yT != value)
			{
				MnDNB7Ks8yT = value;
				Fj2NvSJcqP5("SelectedSingleFooting");
				Fj2NvSJcqP5("HasSelectedSingleFooting");
				Fj2NvSJcqP5("HasNoSelection");
			}
		}
	}

	public bool HasSelectedSingleFooting => MnDNB7Ks8yT != null;

	public double DefaultSingleFootingHeight
	{
		get
		{
			return UltNBOgDbsx;
		}
		set
		{
			if (Math.Abs(UltNBOgDbsx - value) > 0.0001)
			{
				UltNBOgDbsx = value;
				Fj2NvSJcqP5("DefaultSingleFootingHeight");
			}
		}
	}

	public double DefaultSingleFootingDepth
	{
		get
		{
			return R5jNBqGlPRv;
		}
		set
		{
			if (Math.Abs(R5jNBqGlPRv - value) > 0.0001)
			{
				R5jNBqGlPRv = value;
				Fj2NvSJcqP5("DefaultSingleFootingDepth");
			}
		}
	}

	public double DefaultSingleFootingRtc
	{
		get
		{
			return E1INBgapmY9;
		}
		set
		{
			if (Math.Abs(E1INBgapmY9 - value) > 0.0001)
			{
				E1INBgapmY9 = value;
				Fj2NvSJcqP5("DefaultSingleFootingRtc");
			}
		}
	}

	public string DefaultSingleFootingConcrete
	{
		get
		{
			return GpcNBa5fg6h;
		}
		set
		{
			if (GpcNBa5fg6h != value)
			{
				GpcNBa5fg6h = value;
				Fj2NvSJcqP5("DefaultSingleFootingConcrete");
			}
		}
	}

	public string DefaultSingleFootingSteel
	{
		get
		{
			return dGHNBKDZRfb;
		}
		set
		{
			if (dGHNBKDZRfb != value)
			{
				dGHNBKDZRfb = value;
				Fj2NvSJcqP5("DefaultSingleFootingSteel");
			}
		}
	}

	public double DefaultSingleFootingCover
	{
		get
		{
			return DbeNBEXEUnw;
		}
		set
		{
			if (Math.Abs(DbeNBEXEUnw - value) > 0.0001)
			{
				DbeNBEXEUnw = value;
				Fj2NvSJcqP5("DefaultSingleFootingCover");
			}
		}
	}

	public double DefaultSingleFootingGamma
	{
		get
		{
			return HjjNB4esuSe;
		}
		set
		{
			if (Math.Abs(HjjNB4esuSe - value) > 0.0001)
			{
				HjjNB4esuSe = value;
				Fj2NvSJcqP5("DefaultSingleFootingGamma");
			}
		}
	}

	public double DefaultSingleFootingPhi
	{
		get
		{
			return XIwNBoZWHbB;
		}
		set
		{
			if (Math.Abs(XIwNBoZWHbB - value) > 0.0001)
			{
				XIwNBoZWHbB = value;
				Fj2NvSJcqP5("DefaultSingleFootingPhi");
			}
		}
	}

	public double DefaultSingleFootingC
	{
		get
		{
			return I2ONBka3O2A;
		}
		set
		{
			if (Math.Abs(I2ONBka3O2A - value) > 0.0001)
			{
				I2ONBka3O2A = value;
				Fj2NvSJcqP5("DefaultSingleFootingC");
			}
		}
	}

	public bool HasNoSelection
	{
		get
		{
			if (I76NBSsuZmx != null || luoNB8Cs75F != null || qX3NBuDeOb7 != null || MnDNB7Ks8yT != null || SelectedPileCaps.Count != 0)
			{
				return false;
			}
			return SelectedStripFootings.Count == 0;
		}
	}

	public string DefaultCapShapeType3P
	{
		get
		{
			return vV5NBA0xMSm;
		}
		set
		{
			if (vV5NBA0xMSm != value)
			{
				vV5NBA0xMSm = value ?? "Chamfered";
				Fj2NvSJcqP5("DefaultCapShapeType3P");
			}
		}
	}

	public bool DefaultAlignWithBeamEdge
	{
		get
		{
			return wsCNBF4B0ij;
		}
		set
		{
			if (wsCNBF4B0ij != value)
			{
				wsCNBF4B0ij = value;
				Fj2NvSJcqP5("DefaultAlignWithBeamEdge");
			}
		}
	}

	public double TotalN => BaseReactions.Sum((HtColumnBaseReaction r) => r.N);

	public double TotalPileCapacity => PileCaps.Sum((HtPileCapModel c) => c.Piles.Sum((HtPileModel p) => p.Rallow));

	public string SummaryStatus => SummaryText;

	public string SelectedComboFilter
	{
		get
		{
			return TErNBdMyKUi;
		}
		set
		{
			if (!(TErNBdMyKUi != value))
			{
				return;
			}
			TErNBdMyKUi = value ?? "TAT CA";
			Fj2NvSJcqP5("SelectedComboFilter");
			e5YNvhfw7mI();
			if (string.IsNullOrEmpty(TErNBdMyKUi) || TErNBdMyKUi.Equals("TAT CA", StringComparison.OrdinalIgnoreCase))
			{
				if (IsSolved && !rUTNBYGM6EY)
				{
					LM4Nvf63GYN("BAO_ULS");
				}
			}
			else if (IsSolved && !rUTNBYGM6EY)
			{
				LM4Nvf63GYN(TErNBdMyKUi);
			}
		}
	}

	public string SelectedCombo
	{
		get
		{
			return WLcNBpYvlQT;
		}
		set
		{
			if (WLcNBpYvlQT != value)
			{
				WLcNBpYvlQT = value ?? "UCOMBO1";
				Fj2NvSJcqP5("SelectedCombo");
				dPINv25j1FH();
				if (IsSolved && !rUTNBYGM6EY)
				{
					LM4Nvf63GYN(WLcNBpYvlQT);
				}
			}
		}
	}

	public string DisplayMode
	{
		get
		{
			return gxJNBtauESk;
		}
		set
		{
			if (gxJNBtauESk != value)
			{
				gxJNBtauESk = value ?? "Piles";
				Fj2NvSJcqP5("DisplayMode");
			}
		}
	}

	public bool IsSolved
	{
		get
		{
			return fMrNBz9b4Dd;
		}
		set
		{
			fMrNBz9b4Dd = value;
			Fj2NvSJcqP5("IsSolved");
		}
	}

	public string SummaryText
	{
		get
		{
			return REbNGVssHNu;
		}
		set
		{
			REbNGVssHNu = value;
			Fj2NvSJcqP5("SummaryText");
			Fj2NvSJcqP5("SummaryStatus");
		}
	}

	public bool ShowPileCaps
	{
		get
		{
			return jw1NGn58nV4;
		}
		set
		{
			jw1NGn58nV4 = value;
			Fj2NvSJcqP5("ShowPileCaps");
		}
	}

	public bool ShowStripFootings
	{
		get
		{
			return hkeNGsMDrfA;
		}
		set
		{
			hkeNGsMDrfA = value;
			Fj2NvSJcqP5("ShowStripFootings");
		}
	}

	public bool ShowPiles
	{
		get
		{
			return R9ZNGHRnOgK;
		}
		set
		{
			R9ZNGHRnOgK = value;
			Fj2NvSJcqP5("ShowPiles");
		}
	}

	public bool ShowTieBeams
	{
		get
		{
			return nI8NGUtUOdg;
		}
		set
		{
			nI8NGUtUOdg = value;
			Fj2NvSJcqP5("ShowTieBeams");
		}
	}

	public bool ShowColumns
	{
		get
		{
			return HSSNGLHwJ5s;
		}
		set
		{
			HSSNGLHwJ5s = value;
			Fj2NvSJcqP5("ShowColumns");
		}
	}

	public bool ShowGrids
	{
		get
		{
			return KwgNGCLbURW;
		}
		set
		{
			KwgNGCLbURW = value;
			Fj2NvSJcqP5("ShowGrids");
		}
	}

	public bool ShowCapMesh
	{
		get
		{
			return HxpNGik1jCZ;
		}
		set
		{
			HxpNGik1jCZ = value;
			Fj2NvSJcqP5("ShowCapMesh");
		}
	}

	public bool ShowNames
	{
		get
		{
			return D4sNGeCtaGp;
		}
		set
		{
			D4sNGeCtaGp = value;
			Fj2NvSJcqP5("ShowNames");
		}
	}

	public bool ShowDimensions
	{
		get
		{
			return yWoNGlR9LP3;
		}
		set
		{
			yWoNGlR9LP3 = value;
			Fj2NvSJcqP5("ShowDimensions");
		}
	}

	public bool ShowBeamMoments
	{
		get
		{
			return GsRNGMytOXT;
		}
		set
		{
			GsRNGMytOXT = value;
			Fj2NvSJcqP5("ShowBeamMoments");
		}
	}

	public bool ShowBeamMomentBadges
	{
		get
		{
			return eIrNG9AitiB;
		}
		set
		{
			eIrNG9AitiB = value;
			Fj2NvSJcqP5("ShowBeamMomentBadges");
		}
	}

	public bool ShowPileForces
	{
		get
		{
			return EkgNGxbELBQ;
		}
		set
		{
			EkgNGxbELBQ = value;
			Fj2NvSJcqP5("ShowPileForces");
		}
	}

	public bool ShowCapStressContour
	{
		get
		{
			return mZmNGm4ZiGK;
		}
		set
		{
			mZmNGm4ZiGK = value;
			Fj2NvSJcqP5("ShowCapStressContour");
		}
	}

	public bool ShowCapMoments
	{
		get
		{
			return CVrNGjPZ97u;
		}
		set
		{
			CVrNGjPZ97u = value;
			Fj2NvSJcqP5("ShowCapMoments");
		}
	}

	public bool ShowColumnReactions
	{
		get
		{
			return C1MNGNy3s73;
		}
		set
		{
			C1MNGNy3s73 = value;
			Fj2NvSJcqP5("ShowColumnReactions");
		}
	}

	public double BeamMomentScale
	{
		get
		{
			return JgfNGcd1wsE;
		}
		set
		{
			JgfNGcd1wsE = value;
			Fj2NvSJcqP5("BeamMomentScale");
		}
	}

	public bool ShowBeamShears
	{
		get
		{
			return YENNGT5lJ9x;
		}
		set
		{
			YENNGT5lJ9x = value;
			Fj2NvSJcqP5("ShowBeamShears");
		}
	}

	public bool ShowBeamShearBadges
	{
		get
		{
			return gFING3lYldA;
		}
		set
		{
			gFING3lYldA = value;
			Fj2NvSJcqP5("ShowBeamShearBadges");
		}
	}

	public double BeamShearScale
	{
		get
		{
			return iIvNGZrX1ra;
		}
		set
		{
			iIvNGZrX1ra = value;
			Fj2NvSJcqP5("BeamShearScale");
		}
	}

	public bool AutoRelease1PPileCapMoments
	{
		get
		{
			return twHNGPLTZPM;
		}
		set
		{
			twHNGPLTZPM = value;
			Fj2NvSJcqP5("AutoRelease1PPileCapMoments");
		}
	}

	public event Action? RequestRedraw
	{
		[CompilerGenerated]
		add
		{
			Action action = i4pNvdjgMn4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref i4pNvdjgMn4, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = i4pNvdjgMn4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref i4pNvdjgMn4, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public FoundationWorkspace()
	{
		SingleFootings.CollectionChanged += zKfNv3oNxhw;
	}

	private void zKfNv3oNxhw(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.OldItems != null)
		{
			foreach (IsolatedFootingDesignRow oldItem in e.OldItems)
			{
				oldItem.PropertyChanged -= PSdNvZG8Y9C;
			}
		}
		if (e.NewItems == null)
		{
			return;
		}
		foreach (IsolatedFootingDesignRow newItem in e.NewItems)
		{
			newItem.PropertyChanged += PSdNvZG8Y9C;
		}
	}

	private void PSdNvZG8Y9C(object? sender, PropertyChangedEventArgs e)
	{
		if (uPBNvp1ULrW || !(sender is IsolatedFootingDesignRow taVXOENbb2lkrWCLOogJ_))
		{
			return;
		}
		switch (e.PropertyName)
		{
		case "Lx":
		case "Ly":
		case "ThicknessH":
		case "DepthDf":
		case "CoverMm":
		case "SoilCapacityRtc":
		case "ConcreteGrade":
		case "SteelGrade":
		case "SoilGamma":
		case "SoilPhi":
		case "SoilC":
			try
			{
				uPBNvp1ULrW = true;
				FoundationDesignCalculator.dgoNqXbJB6N(taVXOENbb2lkrWCLOogJ_, this);
				Fj2NvSJcqP5("SingleFootings");
				i4pNvdjgMn4?.Invoke();
				break;
			}
			catch
			{
				break;
			}
			finally
			{
				uPBNvp1ULrW = false;
			}
		}
	}

	private void rneNvPhZYNI(object? sender, PropertyChangedEventArgs e)
	{
		if (t1gNBWbmwNW || SelectedPileCaps.Count <= 1 || I76NBSsuZmx == null || e.PropertyName == null)
		{
			return;
		}
		string propertyName = e.PropertyName;
		switch (propertyName)
		{
		case "Thickness":
		case "ThicknessH":
		case "PileSpacing":
		case "PileDiameter":
		case "EdgeDistanceC0":
		case "PileKz":
		case "PileRallow":
		case "PileShape":
		case "CapShapeType":
		case "AngleDeg":
		case "BeamWidthForAlign":
		case "IsAlignWithBeamEdge":
			try
			{
				t1gNBWbmwNW = true;
				foreach (HtPileCapModel selectedPileCap in SelectedPileCaps)
				{
					if (selectedPileCap == I76NBSsuZmx)
					{
						continue;
					}
					if (propertyName != null)
					{
						switch (propertyName.Length)
						{
						case 14:
							if (propertyName == "EdgeDistanceC0")
							{
								selectedPileCap.EdgeDistanceC0 = I76NBSsuZmx.EdgeDistanceC0;
							}
							break;
						case 12:
						{
							char c = propertyName[0];
							if (c == 'C')
							{
								if (propertyName == "CapShapeType")
								{
									selectedPileCap.CapShapeType = I76NBSsuZmx.CapShapeType;
								}
							}
							else if (c == 'P' && propertyName == "PileDiameter")
							{
								selectedPileCap.PileDiameter = I76NBSsuZmx.PileDiameter;
							}
							break;
						}
						case 11:
							if (propertyName == "PileSpacing")
							{
								selectedPileCap.PileSpacing = I76NBSsuZmx.PileSpacing;
							}
							break;
						case 8:
							if (propertyName == "AngleDeg")
							{
								selectedPileCap.AngleDeg = I76NBSsuZmx.AngleDeg;
							}
							break;
						case 17:
							if (propertyName == "BeamWidthForAlign")
							{
								selectedPileCap.BeamWidthForAlign = I76NBSsuZmx.BeamWidthForAlign;
							}
							break;
						case 19:
							if (propertyName == "IsAlignWithBeamEdge")
							{
								selectedPileCap.IsAlignWithBeamEdge = I76NBSsuZmx.IsAlignWithBeamEdge;
							}
							break;
						case 10:
						{
							char c = propertyName[0];
							if (c == 'P')
							{
								if (propertyName == "PileRallow")
								{
									selectedPileCap.PileRallow = I76NBSsuZmx.PileRallow;
								}
								break;
							}
							if (c != 'T' || !(propertyName == "ThicknessH"))
							{
								break;
							}
							goto IL_01d5;
						}
						case 9:
						{
							char c = propertyName[0];
							if (c == 'P')
							{
								if (propertyName == "PileShape")
								{
									selectedPileCap.PileShape = I76NBSsuZmx.PileShape;
								}
								break;
							}
							if (c != 'T' || !(propertyName == "Thickness"))
							{
								break;
							}
							goto IL_01d5;
						}
						case 6:
							{
								if (propertyName == "PileKz")
								{
									selectedPileCap.PileKz = I76NBSsuZmx.PileKz;
								}
								break;
							}
							IL_01d5:
							selectedPileCap.Thickness = I76NBSsuZmx.Thickness;
							break;
						}
					}
					selectedPileCap.RecomputeGeometry();
					selectedPileCap.UpdateConnectedTieBeams(this);
				}
				break;
			}
			finally
			{
				t1gNBWbmwNW = false;
			}
		}
	}

	private void ldINvRZWniR(object? sender, PropertyChangedEventArgs e)
	{
		if (qX3NBuDeOb7 == null)
		{
			return;
		}
		string propertyName = e.PropertyName;
		switch (propertyName)
		{
		case "BeamWidth":
		case "BeamHeight":
		case "FlangeWidth":
		case "WingLeft":
		case "WingRight":
		case "FlangeThickness":
		case "IsCentric":
		case "BoundarySide":
			if (!LaNNB11mMNn && SelectedStripFootings.Count > 1)
			{
				try
				{
					LaNNB11mMNn = true;
					foreach (HtStripFootingModel selectedStripFooting in SelectedStripFootings)
					{
						if (selectedStripFooting != qX3NBuDeOb7)
						{
							switch (propertyName)
							{
							case "BeamWidth":
								selectedStripFooting.BeamWidth = qX3NBuDeOb7.BeamWidth;
								break;
							case "FlangeWidth":
								selectedStripFooting.FlangeWidth = qX3NBuDeOb7.FlangeWidth;
								break;
							case "BeamHeight":
								selectedStripFooting.BeamHeight = qX3NBuDeOb7.BeamHeight;
								break;
							case "FlangeThickness":
								selectedStripFooting.FlangeThickness = qX3NBuDeOb7.FlangeThickness;
								break;
							case "WingRight":
								selectedStripFooting.WingRight = qX3NBuDeOb7.WingRight;
								break;
							case "WingLeft":
								selectedStripFooting.WingLeft = qX3NBuDeOb7.WingLeft;
								break;
							}
						}
					}
				}
				finally
				{
					LaNNB11mMNn = false;
				}
			}
			qX3NBuDeOb7.SlabBoundary = FoundationDesignCalculator.F81NqHMwcef(qX3NBuDeOb7, this);
			foreach (HtStripFootingModel item in StripFootings.Where((HtStripFootingModel htStripFootingModel_1) =>
			{
				if (htStripFootingModel_1 == qX3NBuDeOb7)
				{
					return false;
				}
				return htStripFootingModel_1.StartColumnId == qX3NBuDeOb7.StartColumnId || htStripFootingModel_1.EndColumnId == qX3NBuDeOb7.StartColumnId || htStripFootingModel_1.StartColumnId == qX3NBuDeOb7.EndColumnId || htStripFootingModel_1.EndColumnId == qX3NBuDeOb7.EndColumnId;
			}).ToList())
			{
				item.SlabBoundary = FoundationDesignCalculator.F81NqHMwcef(item, this);
			}
			FoundationDesignCalculator.UdJNqV9W2Qp(this);
			break;
		}
	}

	public void P2aNvJV42BL()
	{
		foreach (IsolatedFootingDesignRow singleFooting in SingleFootings)
		{
			singleFooting.DepthDf = DefaultSingleFootingDepth;
			singleFooting.ThicknessH = DefaultSingleFootingHeight;
			singleFooting.SoilCapacityRtc = DefaultSingleFootingRtc;
			singleFooting.ConcreteGrade = DefaultSingleFootingConcrete;
			singleFooting.SteelGrade = DefaultSingleFootingSteel;
			singleFooting.CoverMm = DefaultSingleFootingCover;
			singleFooting.SoilGamma = DefaultSingleFootingGamma;
			singleFooting.SoilPhi = DefaultSingleFootingPhi;
			singleFooting.SoilC = DefaultSingleFootingC;
		}
	}

	public void znoNvDXXobd()
	{
		SelectedPileCap = null;
		SelectedPileCaps.Clear();
		SelectedTieBeam = null;
		SelectedStripFooting = null;
		SelectedStripFootings.Clear();
		SelectedSingleFooting = null;
		Fj2NvSJcqP5("HasMultipleSelectedPileCaps");
		Fj2NvSJcqP5("HasMultipleSelectedStripFootings");
		Fj2NvSJcqP5("HasNoSelection");
	}

	public void YL8Nvbakg8G()
	{
		double num = ((qX3NBuDeOb7 == null) ? DefaultStripBeamWidth : qX3NBuDeOb7.BeamWidth);
		double num2 = ((qX3NBuDeOb7 != null) ? qX3NBuDeOb7.BeamHeight : DefaultStripBeamHeight);
		double num3 = ((qX3NBuDeOb7 == null) ? DefaultStripFlangeWidth : qX3NBuDeOb7.FlangeWidth);
		double num4 = ((qX3NBuDeOb7 != null) ? qX3NBuDeOb7.FlangeThickness : DefaultStripFlangeThickness);
		double num5 = ((qX3NBuDeOb7 != null) ? qX3NBuDeOb7.SoilModulusCz : DefaultSoilCz);
		double num6 = ((qX3NBuDeOb7 == null) ? DefaultStripRtc : qX3NBuDeOb7.SoilCapacityRtc);
		double num7 = ((qX3NBuDeOb7 == null) ? DefaultSoilE0 : qX3NBuDeOb7.SoilE0);
		double num8 = ((qX3NBuDeOb7 != null) ? qX3NBuDeOb7.SoilNu : DefaultSoilNu);
		double num9 = ((qX3NBuDeOb7 == null) ? DefaultSoilGamma : qX3NBuDeOb7.SoilGamma);
		DefaultStripBeamWidth = num;
		DefaultStripBeamHeight = num2;
		DefaultStripFlangeWidth = num3;
		DefaultStripFlangeThickness = num4;
		DefaultSoilCz = num5;
		DefaultStripRtc = num6;
		DefaultSoilE0 = num7;
		DefaultSoilNu = num8;
		DefaultSoilGamma = num9;
		foreach (HtStripFootingModel stripFooting in StripFootings)
		{
			stripFooting.BeamWidth = num;
			stripFooting.BeamHeight = num2;
			stripFooting.FlangeWidth = num3;
			stripFooting.FlangeThickness = num4;
			stripFooting.SoilModulusCz = num5;
			stripFooting.SoilCapacityRtc = num6;
			stripFooting.SoilE0 = num7;
			stripFooting.SoilNu = num8;
			stripFooting.SoilGamma = num9;
			if (StripOuterWingMode || !(stripFooting.BoundarySide != "None"))
			{
				if (StripOuterWingMode)
				{
					stripFooting.IsCentric = true;
				}
			}
			else
			{
				stripFooting.IsCentric = false;
			}
		}
		foreach (HtStripFootingModel stripFooting2 in StripFootings)
		{
			stripFooting2.SlabBoundary = FoundationDesignCalculator.F81NqHMwcef(stripFooting2, this);
		}
		FoundationDesignCalculator.UdJNqV9W2Qp(this);
		Fj2NvSJcqP5("StripFootings");
	}

	public void mqXNvvcJSpa()
	{
		foreach (HtPileCapModel pileCap in PileCaps)
		{
			pileCap.Thickness = DefaultCapHeight;
			pileCap.EdgeDistanceC0 = DefaultEdgeDistanceC0;
			pileCap.PileDiameter = DefaultPileDiameter;
			pileCap.PileShape = DefaultPileShape;
			pileCap.PileSpacing = DefaultPileSpacing;
			pileCap.PileKz = DefaultPileKz;
			pileCap.PileRallow = DefaultRallow;
			pileCap.CapShapeType = DefaultCapShapeType3P;
			pileCap.IsAlignWithBeamEdge = DefaultAlignWithBeamEdge;
			pileCap.BeamWidthForAlign = DefaultBeamWidth;
			pileCap.RecomputeGeometry();
		}
		mGWNvBkRXhy();
		XdXNvGO2aal();
	}

	public void mGWNvBkRXhy()
	{
		AllPiles.Clear();
		foreach (HtPileCapModel pileCap in PileCaps)
		{
			foreach (HtPileModel pile in pileCap.Piles)
			{
				AllPiles.Add(pile);
			}
		}
		Fj2NvSJcqP5("TotalPileCapacity");
	}

	public void XdXNvGO2aal()
	{
		foreach (HtTieBeamModel EyIGxwfBPKf in TieBeams)
		{
			HtPileCapModel htPileCapModel = PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == EyIGxwfBPKf.StartCapId);
			HtPileCapModel htPileCapModel2 = PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == EyIGxwfBPKf.EndCapId);
			if (htPileCapModel != null)
			{
				EyIGxwfBPKf.X1 = htPileCapModel.ColumnCenterX;
				EyIGxwfBPKf.Y1 = htPileCapModel.ColumnCenterY;
			}
			if (htPileCapModel2 != null)
			{
				EyIGxwfBPKf.X2 = htPileCapModel2.ColumnCenterX;
				EyIGxwfBPKf.Y2 = htPileCapModel2.ColumnCenterY;
			}
		}
	}

	public void e5YNvhfw7mI()
	{
		BaseReactions.Clear();
		IEnumerable<HtColumnBaseReaction> enumerable = AllBaseReactions;
		if (!string.IsNullOrEmpty(SelectedComboFilter) && !SelectedComboFilter.Equals("TAT CA", StringComparison.OrdinalIgnoreCase))
		{
			enumerable = enumerable.Where((HtColumnBaseReaction htColumnBaseReaction_0) => htColumnBaseReaction_0.ComboName.Equals(SelectedComboFilter, StringComparison.OrdinalIgnoreCase));
		}
		foreach (HtColumnBaseReaction item in enumerable)
		{
			BaseReactions.Add(item);
		}
		Fj2NvSJcqP5("TotalN");
	}

	public void A6oNvwSixJF(bool bool_36)
	{
		IsBatchUpdatingCombos = true;
		try
		{
			foreach (HtFoundationComboItem foundationCombo in FoundationCombos)
			{
				foundationCombo.IsSelected = bool_36;
			}
		}
		finally
		{
			IsBatchUpdatingCombos = false;
		}
	}

	public void E3YNvQ4fmg5(string string_11)
	{
		IsBatchUpdatingCombos = true;
		try
		{
			foreach (HtFoundationComboItem foundationCombo in FoundationCombos)
			{
				foundationCombo.IsSelected = string.Equals(foundationCombo.Type, string_11, StringComparison.OrdinalIgnoreCase);
			}
		}
		finally
		{
			IsBatchUpdatingCombos = false;
		}
	}

	public void oeiNv6k6lKc()
	{
		IsBatchUpdatingCombos = true;
		try
		{
			foreach (HtFoundationComboItem foundationCombo in FoundationCombos)
			{
				bool flag = (foundationCombo.IsSelectedSLS = string.Equals(foundationCombo.Type, "SLS", StringComparison.OrdinalIgnoreCase) || foundationCombo.Name.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) >= 0 || foundationCombo.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || foundationCombo.Name.IndexOf("TC", StringComparison.OrdinalIgnoreCase) >= 0 || foundationCombo.Name.IndexOf("LUN", StringComparison.OrdinalIgnoreCase) >= 0);
				foundationCombo.IsSelectedULS = !flag;
				foundationCombo.IsSelected = true;
			}
		}
		finally
		{
			IsBatchUpdatingCombos = false;
		}
	}

	public void KHBNvrETHN5(bool bool_36)
	{
		IsBatchUpdatingCombos = true;
		try
		{
			foreach (HtFoundationComboItem foundationCombo in FoundationCombos)
			{
				if (string.Equals(foundationCombo.Type, "ULS", StringComparison.OrdinalIgnoreCase) || foundationCombo.Name.StartsWith("UCOMBO", StringComparison.OrdinalIgnoreCase) || foundationCombo.Name.StartsWith("BAO", StringComparison.OrdinalIgnoreCase) || (!foundationCombo.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) && foundationCombo.Name.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) < 0))
				{
					foundationCombo.IsSelectedULS = bool_36;
				}
			}
		}
		finally
		{
			IsBatchUpdatingCombos = false;
		}
	}

	public void GNWNvXuW5We(bool bool_36)
	{
		IsBatchUpdatingCombos = true;
		try
		{
			foreach (HtFoundationComboItem foundationCombo in FoundationCombos)
			{
				if (string.Equals(foundationCombo.Type, "SLS", StringComparison.OrdinalIgnoreCase) || foundationCombo.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || foundationCombo.Name.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) >= 0 || foundationCombo.Name.IndexOf("TC", StringComparison.OrdinalIgnoreCase) >= 0 || foundationCombo.Name.IndexOf("LUN", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					foundationCombo.IsSelectedSLS = bool_36;
				}
			}
		}
		finally
		{
			IsBatchUpdatingCombos = false;
		}
	}

	public void TWINv0B3XJc(bool bool_36)
	{
		foreach (HtColumnBaseReaction baseReaction in BaseReactions)
		{
			baseReaction.IsSelected = bool_36;
		}
	}

	public void dPINv25j1FH()
	{
		foreach (HtColumnBaseReaction baseReaction in BaseReactions)
		{
			if (baseReaction.ComboReactions.TryGetValue(SelectedCombo, out (double, double, double, double, double) value))
			{
				(baseReaction.N, baseReaction.Vx, baseReaction.Vy, baseReaction.Mx, baseReaction.My) = value;
			}
		}
	}

	public void LM4Nvf63GYN(string? string_11)
	{
		if (!IsSolved)
		{
			return;
		}
		rUTNBYGM6EY = true;
		try
		{
			bool flag = string.IsNullOrWhiteSpace(string_11) || string_11.Equals("BAO_ULS", StringComparison.OrdinalIgnoreCase) || string_11.Equals("Tổ hợp bao", StringComparison.OrdinalIgnoreCase) || string_11.Equals("Envelope", StringComparison.OrdinalIgnoreCase) || string_11.Equals("BAO", StringComparison.OrdinalIgnoreCase) || string_11.Equals("-", StringComparison.OrdinalIgnoreCase);
			WLcNBpYvlQT = string_11 ?? "BAO_ULS";
			Fj2NvSJcqP5("SelectedCombo");
			dPINv25j1FH();
			foreach (HtPileCapModel U0KGxSZhUSC in PileCaps)
			{
				(double, double, double, double, double) value;
				if (flag)
				{
					U0KGxSZhUSC.Mxx = U0KGxSZhUSC.MaxEnvelopeMxx;
					U0KGxSZhUSC.Myy = U0KGxSZhUSC.MaxEnvelopeMyy;
					U0KGxSZhUSC.AsX = U0KGxSZhUSC.MaxEnvelopeAsX;
					U0KGxSZhUSC.AsY = U0KGxSZhUSC.MaxEnvelopeAsY;
					U0KGxSZhUSC.SettlementMm = U0KGxSZhUSC.MaxEnvelopeSettlementMm;
					U0KGxSZhUSC.GoverningCombo = U0KGxSZhUSC.MaxGoverningCombo;
					foreach (HtPileModel pile in U0KGxSZhUSC.Piles)
					{
						pile.ActualForce = pile.MaxEnvelopeForce;
						pile.SettlementMm = pile.MaxEnvelopeSettlementMm;
						pile.GoverningCombo = pile.MaxGoverningCombo;
					}
				}
				else if (U0KGxSZhUSC.ComboResults.TryGetValue(string_11, out value))
				{
					U0KGxSZhUSC.Mxx = value.Item1;
					U0KGxSZhUSC.Myy = value.Item2;
					U0KGxSZhUSC.AsX = value.Item3;
					U0KGxSZhUSC.AsY = value.Item4;
					U0KGxSZhUSC.SettlementMm = value.Item5;
					U0KGxSZhUSC.GoverningCombo = string_11;
					foreach (HtPileModel pile2 in U0KGxSZhUSC.Piles)
					{
						if (pile2.ComboResults.TryGetValue(string_11, out (double, double) value2))
						{
							pile2.ActualForce = value2.Item1;
							pile2.SettlementMm = value2.Item2;
							pile2.GoverningCombo = string_11;
						}
					}
				}
				else
				{
					string text = U0KGxSZhUSC.ComboResults.Keys.FirstOrDefault((string k) => k.Equals(string_11, StringComparison.OrdinalIgnoreCase) || k.StartsWith(string_11 + " ", StringComparison.OrdinalIgnoreCase) || k.StartsWith(string_11 + "_", StringComparison.OrdinalIgnoreCase));
					if (text == null || !U0KGxSZhUSC.ComboResults.TryGetValue(text, out (double, double, double, double, double) value3))
					{
						double num = Math.Abs(AllBaseReactions.FirstOrDefault((HtColumnBaseReaction r) => r.ColumnId == U0KGxSZhUSC.ColumnId && r.ComboName.Equals(string_11, StringComparison.OrdinalIgnoreCase))?.N ?? 0.0);
						double num2 = (from r in AllBaseReactions
							where r.ColumnId == U0KGxSZhUSC.ColumnId
							select Math.Abs(r.N)).DefaultIfEmpty(1.0).Max();
						double num3 = ((!(num2 <= 1.0) && !(num <= 0.01)) ? Math.Max(0.05, Math.Min(1.0, num / num2)) : 0.65);
						U0KGxSZhUSC.Mxx = U0KGxSZhUSC.MaxEnvelopeMxx * num3;
						U0KGxSZhUSC.Myy = U0KGxSZhUSC.MaxEnvelopeMyy * num3;
						U0KGxSZhUSC.AsX = U0KGxSZhUSC.MaxEnvelopeAsX * num3;
						U0KGxSZhUSC.AsY = U0KGxSZhUSC.MaxEnvelopeAsY * num3;
						U0KGxSZhUSC.SettlementMm = U0KGxSZhUSC.MaxEnvelopeSettlementMm * num3;
						U0KGxSZhUSC.GoverningCombo = string_11;
						foreach (HtPileModel pile3 in U0KGxSZhUSC.Piles)
						{
							pile3.ActualForce = pile3.MaxEnvelopeForce * num3;
							pile3.SettlementMm = pile3.MaxEnvelopeSettlementMm * num3;
							pile3.GoverningCombo = string_11;
						}
					}
					else
					{
						U0KGxSZhUSC.Mxx = value3.Item1;
						U0KGxSZhUSC.Myy = value3.Item2;
						U0KGxSZhUSC.AsX = value3.Item3;
						U0KGxSZhUSC.AsY = value3.Item4;
						U0KGxSZhUSC.SettlementMm = value3.Item5;
						U0KGxSZhUSC.GoverningCombo = text;
						foreach (HtPileModel pile4 in U0KGxSZhUSC.Piles)
						{
							if (pile4.ComboResults.TryGetValue(text, out (double, double) value4))
							{
								pile4.ActualForce = value4.Item1;
								pile4.SettlementMm = value4.Item2;
								pile4.GoverningCombo = text;
							}
						}
					}
				}
				U0KGxSZhUSC.NotifyForcesUpdated();
			}
			foreach (HtTieBeamModel o6xGxuas404 in TieBeams)
			{
				if (!flag)
				{
					if (!o6xGxuas404.ComboResults.TryGetValue(string_11, out (double, double, double, double, double) value5))
					{
						string text2 = o6xGxuas404.ComboResults.Keys.FirstOrDefault((string k) => k.Equals(string_11, StringComparison.OrdinalIgnoreCase) || k.StartsWith(string_11 + " ", StringComparison.OrdinalIgnoreCase) || k.StartsWith(string_11 + "_", StringComparison.OrdinalIgnoreCase));
						if (text2 == null || !o6xGxuas404.ComboResults.TryGetValue(text2, out (double, double, double, double, double) value6))
						{
							HtPileCapModel htPileCapModel = PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == o6xGxuas404.StartCapId);
							HtPileCapModel htPileCapModel2 = PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == o6xGxuas404.EndCapId);
							int IY8GxKpnVOo = htPileCapModel?.ColumnId ?? 0;
							int z8HGxEB39l8 = htPileCapModel2?.ColumnId ?? 0;
							double num4 = Math.Abs(AllBaseReactions.FirstOrDefault((HtColumnBaseReaction r) => r.ColumnId == IY8GxKpnVOo && r.ComboName.Equals(string_11, StringComparison.OrdinalIgnoreCase))?.N ?? 0.0);
							double num5 = Math.Abs(AllBaseReactions.FirstOrDefault((HtColumnBaseReaction r) => r.ColumnId == z8HGxEB39l8 && r.ComboName.Equals(string_11, StringComparison.OrdinalIgnoreCase))?.N ?? 0.0);
							double num6 = (from r in AllBaseReactions
								where r.ColumnId == IY8GxKpnVOo
								select Math.Abs(r.N)).DefaultIfEmpty(1.0).Max();
							double num7 = (from r in AllBaseReactions
								where r.ColumnId == z8HGxEB39l8
								select Math.Abs(r.N)).DefaultIfEmpty(1.0).Max();
							double bqHGx4f2HkI = ((!(num6 + num7 <= 1.0) && !(num4 + num5 <= 0.01)) ? Math.Max(0.05, Math.Min(1.0, (num4 + num5) / (num6 + num7))) : 0.65);
							o6xGxuas404.MMax = o6xGxuas404.MaxEnvelopeMMax * bqHGx4f2HkI;
							o6xGxuas404.VMax = o6xGxuas404.MaxEnvelopeVMax * bqHGx4f2HkI;
							o6xGxuas404.MStart = o6xGxuas404.MaxEnvelopeMStart * bqHGx4f2HkI;
							o6xGxuas404.MEnd = o6xGxuas404.MaxEnvelopeMEnd * bqHGx4f2HkI;
							o6xGxuas404.MMid = o6xGxuas404.MaxEnvelopeMMid * bqHGx4f2HkI;
							o6xGxuas404.GoverningCombo = string_11;
							List<HtStationForce> list = ((o6xGxuas404.EnvelopeStations != null && o6xGxuas404.EnvelopeStations.Count > 0) ? o6xGxuas404.EnvelopeStations : o6xGxuas404.Stations);
							if (list != null && list.Count > 0)
							{
								o6xGxuas404.Stations = list.Select((HtStationForce s) => new HtStationForce
								{
									X = s.X,
									M = s.M * bqHGx4f2HkI,
									V = s.V * bqHGx4f2HkI,
									N = s.N * bqHGx4f2HkI,
									IsMeshNode = s.IsMeshNode
								}).ToList();
							}
							continue;
						}
						o6xGxuas404.MMax = value6.Item1;
						o6xGxuas404.VMax = value6.Item2;
						o6xGxuas404.MStart = value6.Item3;
						o6xGxuas404.MEnd = value6.Item4;
						o6xGxuas404.MMid = value6.Item5;
						o6xGxuas404.GoverningCombo = text2;
						if (o6xGxuas404.ComboStations.TryGetValue(text2, out var value7))
						{
							o6xGxuas404.Stations = value7.Select((HtStationForce s) => new HtStationForce
							{
								X = s.X,
								M = s.M,
								V = s.V,
								N = s.N,
								IsMeshNode = s.IsMeshNode
							}).ToList();
						}
						continue;
					}
					o6xGxuas404.MMax = value5.Item1;
					o6xGxuas404.VMax = value5.Item2;
					o6xGxuas404.MStart = value5.Item3;
					o6xGxuas404.MEnd = value5.Item4;
					o6xGxuas404.MMid = value5.Item5;
					o6xGxuas404.GoverningCombo = string_11;
					if (o6xGxuas404.ComboStations.TryGetValue(string_11, out var value8))
					{
						o6xGxuas404.Stations = value8.Select((HtStationForce s) => new HtStationForce
						{
							X = s.X,
							M = s.M,
							V = s.V,
							N = s.N,
							IsMeshNode = s.IsMeshNode
						}).ToList();
					}
					continue;
				}
				o6xGxuas404.MMax = o6xGxuas404.MaxEnvelopeMMax;
				o6xGxuas404.VMax = o6xGxuas404.MaxEnvelopeVMax;
				o6xGxuas404.MStart = o6xGxuas404.MaxEnvelopeMStart;
				o6xGxuas404.MEnd = o6xGxuas404.MaxEnvelopeMEnd;
				o6xGxuas404.MMid = o6xGxuas404.MaxEnvelopeMMid;
				o6xGxuas404.GoverningCombo = o6xGxuas404.MaxGoverningCombo;
				List<HtStationForce> value9;
				if (o6xGxuas404.EnvelopeStations != null && o6xGxuas404.EnvelopeStations.Count > 0)
				{
					o6xGxuas404.Stations = o6xGxuas404.EnvelopeStations.Select((HtStationForce s) => new HtStationForce
					{
						X = s.X,
						M = s.M,
						V = s.V,
						N = s.N,
						IsMeshNode = s.IsMeshNode
					}).ToList();
				}
				else if (o6xGxuas404.ComboStations.TryGetValue(o6xGxuas404.MaxGoverningCombo, out value9))
				{
					o6xGxuas404.Stations = value9.Select((HtStationForce s) => new HtStationForce
					{
						X = s.X,
						M = s.M,
						V = s.V,
						N = s.N,
						IsMeshNode = s.IsMeshNode
					}).ToList();
				}
			}
			foreach (HtStripFootingModel gGIGxdaH8Ye in StripFootings)
			{
				if (!flag)
				{
					if (!gGIGxdaH8Ye.ComboResults.TryGetValue(string_11, out (double, double, double, double, double, double, double, double) value10))
					{
						string text3 = gGIGxdaH8Ye.ComboResults.Keys.FirstOrDefault((string k) => k.Equals(string_11, StringComparison.OrdinalIgnoreCase) || k.StartsWith(string_11 + " ", StringComparison.OrdinalIgnoreCase) || k.StartsWith(string_11 + "_", StringComparison.OrdinalIgnoreCase));
						if (text3 == null || !gGIGxdaH8Ye.ComboResults.TryGetValue(text3, out (double, double, double, double, double, double, double, double) value11))
						{
							double num8 = Math.Abs(AllBaseReactions.FirstOrDefault((HtColumnBaseReaction r) => r.ColumnId == gGIGxdaH8Ye.StartColumnId && r.ComboName.Equals(string_11, StringComparison.OrdinalIgnoreCase))?.N ?? 0.0);
							double num9 = Math.Abs(AllBaseReactions.FirstOrDefault((HtColumnBaseReaction r) => r.ColumnId == gGIGxdaH8Ye.EndColumnId && r.ComboName.Equals(string_11, StringComparison.OrdinalIgnoreCase))?.N ?? 0.0);
							double num10 = (from r in AllBaseReactions
								where r.ColumnId == gGIGxdaH8Ye.StartColumnId
								select Math.Abs(r.N)).DefaultIfEmpty(1.0).Max();
							double num11 = (from r in AllBaseReactions
								where r.ColumnId == gGIGxdaH8Ye.EndColumnId
								select Math.Abs(r.N)).DefaultIfEmpty(1.0).Max();
							double GnUGxz6Njpg = ((!(num10 + num11 <= 1.0) && !(num8 + num9 <= 0.01)) ? Math.Max(0.05, Math.Min(1.0, (num8 + num9) / (num10 + num11))) : 0.65);
							gGIGxdaH8Ye.MMid = gGIGxdaH8Ye.MaxEnvelopeMMid * GnUGxz6Njpg;
							gGIGxdaH8Ye.MLeft = gGIGxdaH8Ye.MaxEnvelopeMLeft * GnUGxz6Njpg;
							gGIGxdaH8Ye.MRight = gGIGxdaH8Ye.MaxEnvelopeMRight * GnUGxz6Njpg;
							gGIGxdaH8Ye.VMax = gGIGxdaH8Ye.MaxEnvelopeVMax * GnUGxz6Njpg;
							gGIGxdaH8Ye.PMax = gGIGxdaH8Ye.MaxEnvelopePMax * GnUGxz6Njpg;
							gGIGxdaH8Ye.PMin = gGIGxdaH8Ye.MaxEnvelopePMin * GnUGxz6Njpg;
							gGIGxdaH8Ye.PAvg = gGIGxdaH8Ye.MaxEnvelopePAvg * GnUGxz6Njpg;
							gGIGxdaH8Ye.SettlementMm = gGIGxdaH8Ye.MaxEnvelopeSettlementMm * GnUGxz6Njpg;
							gGIGxdaH8Ye.GoverningCombo = string_11;
							List<HtStationForce> list2 = ((gGIGxdaH8Ye.EnvelopeStations != null && gGIGxdaH8Ye.EnvelopeStations.Count > 0) ? gGIGxdaH8Ye.EnvelopeStations : gGIGxdaH8Ye.Stations);
							if (list2 != null && list2.Count > 0)
							{
								gGIGxdaH8Ye.Stations = list2.Select((HtStationForce s) => new HtStationForce
								{
									X = s.X,
									M = s.M * GnUGxz6Njpg,
									V = s.V * GnUGxz6Njpg,
									N = s.N * GnUGxz6Njpg,
									IsMeshNode = s.IsMeshNode
								}).ToList();
							}
						}
						else
						{
							gGIGxdaH8Ye.MMid = value11.Item1;
							gGIGxdaH8Ye.MLeft = value11.Item2;
							gGIGxdaH8Ye.MRight = value11.Item3;
							gGIGxdaH8Ye.VMax = value11.Item4;
							gGIGxdaH8Ye.PAvg = value11.Item5;
							gGIGxdaH8Ye.PMax = value11.Item6;
							gGIGxdaH8Ye.PMin = value11.Item7;
							gGIGxdaH8Ye.SettlementMm = value11.Item8;
							gGIGxdaH8Ye.GoverningCombo = text3;
							if (gGIGxdaH8Ye.ComboStations.TryGetValue(text3, out var value12))
							{
								gGIGxdaH8Ye.Stations = value12.Select((HtStationForce s) => new HtStationForce
								{
									X = s.X,
									M = s.M,
									V = s.V,
									N = s.N,
									IsMeshNode = s.IsMeshNode
								}).ToList();
							}
						}
					}
					else
					{
						gGIGxdaH8Ye.MMid = value10.Item1;
						gGIGxdaH8Ye.MLeft = value10.Item2;
						gGIGxdaH8Ye.MRight = value10.Item3;
						gGIGxdaH8Ye.VMax = value10.Item4;
						gGIGxdaH8Ye.PAvg = value10.Item5;
						gGIGxdaH8Ye.PMax = value10.Item6;
						gGIGxdaH8Ye.PMin = value10.Item7;
						gGIGxdaH8Ye.SettlementMm = value10.Item8;
						gGIGxdaH8Ye.GoverningCombo = string_11;
						if (gGIGxdaH8Ye.ComboStations.TryGetValue(string_11, out var value13))
						{
							gGIGxdaH8Ye.Stations = value13.Select((HtStationForce s) => new HtStationForce
							{
								X = s.X,
								M = s.M,
								V = s.V,
								N = s.N,
								IsMeshNode = s.IsMeshNode
							}).ToList();
						}
					}
				}
				else
				{
					gGIGxdaH8Ye.MMid = gGIGxdaH8Ye.MaxEnvelopeMMid;
					gGIGxdaH8Ye.MLeft = gGIGxdaH8Ye.MaxEnvelopeMLeft;
					gGIGxdaH8Ye.MRight = gGIGxdaH8Ye.MaxEnvelopeMRight;
					gGIGxdaH8Ye.VMax = gGIGxdaH8Ye.MaxEnvelopeVMax;
					gGIGxdaH8Ye.PMax = gGIGxdaH8Ye.MaxEnvelopePMax;
					gGIGxdaH8Ye.PMin = gGIGxdaH8Ye.MaxEnvelopePMin;
					gGIGxdaH8Ye.PAvg = gGIGxdaH8Ye.MaxEnvelopePAvg;
					gGIGxdaH8Ye.SettlementMm = gGIGxdaH8Ye.MaxEnvelopeSettlementMm;
					gGIGxdaH8Ye.GoverningCombo = gGIGxdaH8Ye.MaxGoverningCombo;
					if (gGIGxdaH8Ye.EnvelopeStations == null || gGIGxdaH8Ye.EnvelopeStations.Count <= 0)
					{
						if (gGIGxdaH8Ye.ComboStations.TryGetValue(gGIGxdaH8Ye.MaxGoverningCombo, out var value14))
						{
							gGIGxdaH8Ye.Stations = value14.Select((HtStationForce s) => new HtStationForce
							{
								X = s.X,
								M = s.M,
								V = s.V,
								N = s.N,
								IsMeshNode = s.IsMeshNode
							}).ToList();
						}
					}
					else
					{
						gGIGxdaH8Ye.Stations = gGIGxdaH8Ye.EnvelopeStations.Select((HtStationForce s) => new HtStationForce
						{
							X = s.X,
							M = s.M,
							V = s.V,
							N = s.N,
							IsMeshNode = s.IsMeshNode
						}).ToList();
					}
				}
				gGIGxdaH8Ye.NotifyForcesUpdated();
			}
			mGWNvBkRXhy();
			LmENvIbRbrm();
		}
		finally
		{
			rUTNBYGM6EY = false;
		}
	}

	public void LmENvIbRbrm()
	{
		if (CapMeshQuads.Count == 0)
		{
			return;
		}
		foreach (HtShellQuad TAWGmsPxbAb in CapMeshQuads)
		{
			HtPileCapModel htPileCapModel = PileCaps.FirstOrDefault((HtPileCapModel c) => !(Math.Abs(c.Cx - TAWGmsPxbAb.Cx) > c.Length * 0.65) && Math.Abs(c.Cy - TAWGmsPxbAb.Cy) <= c.Width * 0.65);
			if (htPileCapModel == null)
			{
				HtStripFootingModel htStripFootingModel = StripFootings.FirstOrDefault((HtStripFootingModel htStripFootingModel2) => 5000 + htStripFootingModel2.Id == TAWGmsPxbAb.CapId);
				if (htStripFootingModel == null)
				{
					continue;
				}
				double num = htStripFootingModel.X2 - htStripFootingModel.X1;
				double num2 = htStripFootingModel.Y2 - htStripFootingModel.Y1;
				double num3 = Math.Sqrt(num * num + num2 * num2);
				if (!(num3 <= 0.01))
				{
					double num4 = num / num3;
					double num5 = num2 / num3;
					double num6 = 0.0 - num5;
					double num7 = num4;
					double s = (TAWGmsPxbAb.Cx - htStripFootingModel.X1) * num4 + (TAWGmsPxbAb.Cy - htStripFootingModel.Y1) * num5;
					double w = (TAWGmsPxbAb.Cx - htStripFootingModel.X1) * num6 + (TAWGmsPxbAb.Cy - htStripFootingModel.Y1) * num7;
					htStripFootingModel.CalculatePointForces(s, w, num3, num4, num5, num6, num7, out var mxx, out var myy, out var mxy, out var uz);
					TAWGmsPxbAb.Mxx = mxx;
					TAWGmsPxbAb.Myy = myy;
					TAWGmsPxbAb.Mxy = mxy;
					TAWGmsPxbAb.Uz = uz;
					(double, double)[] array = new (double, double)[4] { TAWGmsPxbAb.P1, TAWGmsPxbAb.P2, TAWGmsPxbAb.P3, TAWGmsPxbAb.P4 };
					for (int num8 = 0; num8 < 4; num8++)
					{
						double s2 = (array[num8].Item1 - htStripFootingModel.X1) * num4 + (array[num8].Item2 - htStripFootingModel.Y1) * num5;
						double w2 = (array[num8].Item1 - htStripFootingModel.X1) * num6 + (array[num8].Item2 - htStripFootingModel.Y1) * num7;
						htStripFootingModel.CalculatePointForces(s2, w2, num3, num4, num5, num6, num7, out var mxx2, out var myy2, out var mxy2, out var uz2);
						TAWGmsPxbAb.MxxNodes[num8] = mxx2;
						TAWGmsPxbAb.MyyNodes[num8] = myy2;
						TAWGmsPxbAb.MxyNodes[num8] = mxy2;
						TAWGmsPxbAb.UzNodes[num8] = uz2;
					}
				}
			}
			else
			{
				double num9 = Math.Max(0.5, Math.Sqrt(htPileCapModel.Length * htPileCapModel.Length + htPileCapModel.Width * htPileCapModel.Width) * 0.5);
				double num10 = ((!(Math.Max(0.5, htPileCapModel.Width) <= 0.01)) ? (htPileCapModel.Mxx / Math.Max(0.5, htPileCapModel.Width)) : 0.0);
				double num11 = ((Math.Max(0.5, htPileCapModel.Length) <= 0.01) ? 0.0 : (htPileCapModel.Myy / Math.Max(0.5, htPileCapModel.Length)));
				double num12 = Math.Abs(num10 - num11) * 0.35;
				double num13 = Math.Sqrt((TAWGmsPxbAb.Cx - htPileCapModel.ColumnCenterX) * (TAWGmsPxbAb.Cx - htPileCapModel.ColumnCenterX) + (TAWGmsPxbAb.Cy - htPileCapModel.ColumnCenterY) * (TAWGmsPxbAb.Cy - htPileCapModel.ColumnCenterY));
				double x = Math.Min(1.0, num13 / num9);
				double num14 = Math.Max(0.12, 1.45 - 1.2 * Math.Pow(x, 0.85));
				TAWGmsPxbAb.Mxx = num10 * num14;
				TAWGmsPxbAb.Myy = num11 * num14;
				TAWGmsPxbAb.Mxy = num12 * num14;
				TAWGmsPxbAb.Uz = htPileCapModel.SettlementMm * num14;
				(double, double)[] array2 = new (double, double)[4] { TAWGmsPxbAb.P1, TAWGmsPxbAb.P2, TAWGmsPxbAb.P3, TAWGmsPxbAb.P4 };
				for (int num15 = 0; num15 < 4; num15++)
				{
					double num16 = Math.Sqrt((array2[num15].Item1 - htPileCapModel.ColumnCenterX) * (array2[num15].Item1 - htPileCapModel.ColumnCenterX) + (array2[num15].Item2 - htPileCapModel.ColumnCenterY) * (array2[num15].Item2 - htPileCapModel.ColumnCenterY));
					double x2 = Math.Min(1.0, num16 / num9);
					double num17 = Math.Max(0.12, 1.45 - 1.2 * Math.Pow(x2, 0.85));
					TAWGmsPxbAb.MxxNodes[num15] = num10 * num17;
					TAWGmsPxbAb.MyyNodes[num15] = num11 * num17;
					TAWGmsPxbAb.MxyNodes[num15] = num12 * num17;
					TAWGmsPxbAb.UzNodes[num15] = htPileCapModel.SettlementMm * num17;
				}
			}
		}
	}

	public int gb9NvyPU8VV(List<ColumnReactionRow> list_4)
	{
		if (list_4 == null || list_4.Count == 0)
		{
			return 0;
		}
		List<HtColumnBaseReaction> list = AllBaseReactions.ToList();
		List<HtColumnBaseReaction> list2 = (from r in list
			group r by (r.ColumnId <= 0) ? $"XY:{Math.Round(r.X, 3)}:{Math.Round(r.Y, 3)}" : $"C:{r.ColumnId}" into g
			select g.First()).ToList();
		List<(int, string, double, double)> list3 = new List<(int, string, double, double)>();
		foreach (IsolatedFootingDesignRow singleFooting in SingleFootings)
		{
			list3.Add((singleFooting.ColumnId, singleFooting.ColumnName ?? "", singleFooting.X, singleFooting.Y));
		}
		foreach (HtPileCapModel pileCap in PileCaps)
		{
			list3.Add((pileCap.ColumnId, pileCap.ColumnName ?? "", pileCap.ColumnCenterX, pileCap.ColumnCenterY));
		}
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
		foreach (HtColumnBaseReaction item2 in list)
		{
			string key = $"{item2.ColumnId}|{item2.ComboName}";
			if (!dictionary.ContainsKey(key))
			{
				dictionary[key] = item2.IsSelected;
			}
		}
		AllBaseReactions.Clear();
		Dictionary<string, bool> dictionary2 = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
		List<string> list4 = new List<string>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (ColumnReactionRow SfEGmLt4bfS in list_4)
		{
			if (SfEGmLt4bfS == null || string.IsNullOrWhiteSpace(SfEGmLt4bfS.ComboName))
			{
				continue;
			}
			string text = SfEGmLt4bfS.ComboName.Trim();
			if (string.Equals(text, "BAO_ULS", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "BAO", StringComparison.OrdinalIgnoreCase) || text.IndexOf("ENVELOPE", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				continue;
			}
			HtColumnBaseReaction htColumnBaseReaction = null;
			if (SfEGmLt4bfS.NodeId > 0)
			{
				htColumnBaseReaction = list.FirstOrDefault((HtColumnBaseReaction r) => r.NodeId == SfEGmLt4bfS.NodeId);
			}
			if (htColumnBaseReaction == null && SfEGmLt4bfS.ColumnId > 0)
			{
				htColumnBaseReaction = list2.FirstOrDefault((HtColumnBaseReaction r) => r.ColumnId == SfEGmLt4bfS.ColumnId);
			}
			if (htColumnBaseReaction == null)
			{
				double num = 0.0225;
				foreach (HtColumnBaseReaction item3 in list2)
				{
					double num2 = item3.X - SfEGmLt4bfS.X;
					double num3 = item3.Y - SfEGmLt4bfS.Y;
					double num4 = num2 * num2 + num3 * num3;
					if (num4 <= num)
					{
						num = num4;
						htColumnBaseReaction = item3;
					}
				}
			}
			int num5 = SfEGmLt4bfS.ColumnId;
			string text2 = SfEGmLt4bfS.ColumnName ?? "";
			double num6 = SfEGmLt4bfS.Width;
			double num7 = SfEGmLt4bfS.Height;
			double rotationDeg = SfEGmLt4bfS.RotationDeg;
			if (htColumnBaseReaction == null)
			{
				double num8 = 0.0225;
				int num9 = 0;
				string text3 = "";
				foreach (var item4 in list3)
				{
					double num10 = item4.Item3 - SfEGmLt4bfS.X;
					double num11 = item4.Item4 - SfEGmLt4bfS.Y;
					double num12 = num10 * num10 + num11 * num11;
					if (num12 <= num8)
					{
						num8 = num12;
						(num9, text3, _, _) = item4;
					}
				}
				if (num9 > 0 && num5 <= 0)
				{
					num5 = num9;
				}
				if (string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
				{
					text2 = text3;
				}
			}
			else
			{
				if (num5 > 0)
				{
					if (htColumnBaseReaction.ColumnId > 0 && SfEGmLt4bfS.ColumnId != htColumnBaseReaction.ColumnId)
					{
						num5 = htColumnBaseReaction.ColumnId;
					}
				}
				else
				{
					num5 = htColumnBaseReaction.ColumnId;
				}
				if (string.IsNullOrEmpty(text2))
				{
					text2 = htColumnBaseReaction.ColumnName;
				}
				if (!(num6 > 0.0))
				{
					num6 = htColumnBaseReaction.Width;
				}
				if (!(num7 > 0.0))
				{
					num7 = htColumnBaseReaction.Height;
				}
				if (Math.Abs(rotationDeg) < 1E-06)
				{
					rotationDeg = htColumnBaseReaction.RotationDeg;
				}
			}
			if (num6 <= 0.0)
			{
				num6 = 0.22;
			}
			if (!(num7 > 0.0))
			{
				num7 = 0.35;
			}
			if (string.IsNullOrEmpty(text2))
			{
				text2 = ((num5 <= 0) ? $"N{SfEGmLt4bfS.NodeId}" : $"C{num5}");
			}
			bool isSelected = SfEGmLt4bfS.IsSelected;
			if (dictionary.TryGetValue($"{num5}|{text}", out var value))
			{
				isSelected = value;
			}
			double num13 = Math.Abs(SfEGmLt4bfS.Fz);
			double num14 = 0.0 - SfEGmLt4bfS.Fx;
			double num15 = 0.0 - SfEGmLt4bfS.Fy;
			double mx = SfEGmLt4bfS.Mx;
			double my = SfEGmLt4bfS.My;
			double mz = SfEGmLt4bfS.Mz;
			HtColumnBaseReaction htColumnBaseReaction2 = new HtColumnBaseReaction
			{
				IsSelected = isSelected,
				NodeId = SfEGmLt4bfS.NodeId,
				ColumnId = num5,
				ColumnName = text2,
				ComboName = text,
				IsServiceability = SfEGmLt4bfS.IsServiceability,
				X = SfEGmLt4bfS.X,
				Y = SfEGmLt4bfS.Y,
				Z = SfEGmLt4bfS.Z,
				Width = num6,
				Height = num7,
				RotationDeg = rotationDeg,
				N = num13,
				Vx = num14,
				Vy = num15,
				Mx = mx,
				My = my,
				Mz = mz
			};
			htColumnBaseReaction2.ComboReactions[text] = (num13, num14, num15, mx, my);
			AllBaseReactions.Add(htColumnBaseReaction2);
			if (!dictionary2.ContainsKey(text))
			{
				dictionary2[text] = SfEGmLt4bfS.IsServiceability;
				list4.Add(text);
			}
			string item = ((SfEGmLt4bfS.NodeId <= 0) ? $"XY:{Math.Round(SfEGmLt4bfS.X, 3)}:{Math.Round(SfEGmLt4bfS.Y, 3)}" : $"N:{SfEGmLt4bfS.NodeId}");
			hashSet.Add(item);
		}
		IsBatchUpdatingCombos = true;
		try
		{
			foreach (string SO5GmiZWgfc in list4)
			{
				bool flag = dictionary2[SO5GmiZWgfc];
				HtFoundationComboItem htFoundationComboItem = FoundationCombos.FirstOrDefault((HtFoundationComboItem c) => string.Equals(c.Name, SO5GmiZWgfc, StringComparison.OrdinalIgnoreCase));
				if (htFoundationComboItem != null)
				{
					htFoundationComboItem.Type = ((!flag) ? "ULS" : "SLS");
					continue;
				}
				FoundationCombos.Add(new HtFoundationComboItem
				{
					Name = SO5GmiZWgfc,
					Type = ((!flag) ? "ULS" : "SLS"),
					IsSelected = true,
					IsSelectedULS = !flag,
					IsSelectedSLS = flag
				});
			}
		}
		finally
		{
			IsBatchUpdatingCombos = false;
		}
		ComboFilterOptions.Clear();
		ComboFilterOptions.Add("TAT CA");
		foreach (string item5 in list4)
		{
			ComboFilterOptions.Add(item5);
		}
		if (string.IsNullOrEmpty(SelectedComboFilter) || (!SelectedComboFilter.Equals("TAT CA", StringComparison.OrdinalIgnoreCase) && !dictionary2.ContainsKey(SelectedComboFilter)))
		{
			SelectedComboFilter = "TAT CA";
		}
		if ((string.IsNullOrEmpty(SelectedCombo) || !dictionary2.ContainsKey(SelectedCombo)) && list4.Count > 0)
		{
			SelectedCombo = list4[0];
		}
		e5YNvhfw7mI();
		LastReactionSyncTime = DateTime.Now;
		SyncedComboCount = list4.Count;
		SyncedNodeCount = hashSet.Count;
		Fj2NvSJcqP5("AllBaseReactions");
		Fj2NvSJcqP5("BaseReactions");
		Fj2NvSJcqP5("FoundationCombos");
		Fj2NvSJcqP5("ComboFilterOptions");
		Fj2NvSJcqP5("TotalN");
		Fj2NvSJcqP5("SyncStatusDisplay");
		i4pNvdjgMn4?.Invoke();
		return hashSet.Count;
	}

	protected void Fj2NvSJcqP5([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	[CompilerGenerated]
	private bool HudNvWgfNLO(HtStripFootingModel htStripFootingModel_1)
	{
		if (htStripFootingModel_1 == qX3NBuDeOb7)
		{
			return false;
		}
		if (htStripFootingModel_1.StartColumnId == qX3NBuDeOb7.StartColumnId || htStripFootingModel_1.EndColumnId == qX3NBuDeOb7.StartColumnId || htStripFootingModel_1.StartColumnId == qX3NBuDeOb7.EndColumnId)
		{
			return true;
		}
		return htStripFootingModel_1.EndColumnId == qX3NBuDeOb7.EndColumnId;
	}

	[CompilerGenerated]
	private bool t74Nv8mYeR7(HtColumnBaseReaction htColumnBaseReaction_0)
	{
		return htColumnBaseReaction_0.ComboName.Equals(SelectedComboFilter, StringComparison.OrdinalIgnoreCase);
	}

	internal static bool G4b3by64Yms9BcNbmElN()
	{
		return H3C1Oh64FdSOprMPHyJb == null;
	}
}
