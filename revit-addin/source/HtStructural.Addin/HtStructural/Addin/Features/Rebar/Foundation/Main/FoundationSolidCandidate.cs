using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.Main;

public class FoundationSolidCandidate
{
	[CompilerGenerated]
	private int hsDixFD7KHL;

	[CompilerGenerated]
	private string RVLixYbuCZ8 = "";

	[CompilerGenerated]
	private string M2Aixd9K1vI = "";

	[CompilerGenerated]
	private FoundationSolidRole TFKixpc6Oxm = FoundationSolidRole.Other;

	[CompilerGenerated]
	private double Uphixt587IP;

	[CompilerGenerated]
	private double J76ixzoVSHD;

	[CompilerGenerated]
	private double N5timVCgPQQ;

	[CompilerGenerated]
	private double ccbimn6Qnbl;

	[CompilerGenerated]
	private double fNrimsWaPfC;

	[CompilerGenerated]
	private double GThimHfd7uv;

	[CompilerGenerated]
	private double LgIimUS5SKv;

	[CompilerGenerated]
	private List<(double, double)> kHsimLfqAL6 = new List<(double, double)>();

	[CompilerGenerated]
	private List<List<(double, double)>> nivimC7eHiw = new List<List<(double, double)>>();

	[CompilerGenerated]
	private bool GofimisNO8g;

	[CompilerGenerated]
	private double S2Uimeh1AQM;

	[CompilerGenerated]
	private double STHimlOHqcA;

	[CompilerGenerated]
	private double Do9imMJQYJH;

	[CompilerGenerated]
	private List<(double, double)> Mplim9D9dRN = new List<(double, double)>();

	[CompilerGenerated]
	private List<List<(double, double)>> iLZimxpGSL4 = new List<List<(double, double)>>();

	[CompilerGenerated]
	private bool i0IimmtORaM;

	[CompilerGenerated]
	private double yJrimjuGErO = 1300.0;

	[CompilerGenerated]
	private double BLBimNBGurA = 1500.0;

	[CompilerGenerated]
	private double sE0imcSY9OU = 1500.0;

	[CompilerGenerated]
	private double bBfimTm0VcQ = 700.0;

	[CompilerGenerated]
	private double KScim31kvQb = 700.0;

	[CompilerGenerated]
	private double SbximZ67ymY = 5600.0;

	[CompilerGenerated]
	private double LLFimP7OQTe = 1500.0;

	[CompilerGenerated]
	private double Q16imRg8Nic = 1500.0;

	[CompilerGenerated]
	private double lcDimJX8tSO = 700.0;

	[CompilerGenerated]
	private double PaJimDcHGkY = 700.0;

	[CompilerGenerated]
	private double Ji9imbUOPhC = 5600.0;

	private static object t4HC3FwzmHAE0RyRDDF1;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return hsDixFD7KHL;
		}
		[CompilerGenerated]
		set
		{
			hsDixFD7KHL = value;
		}
	}

	public string SubcategoryName
	{
		[CompilerGenerated]
		get
		{
			return RVLixYbuCZ8;
		}
		[CompilerGenerated]
		set
		{
			RVLixYbuCZ8 = value;
		}
	}

	public string MaterialName
	{
		[CompilerGenerated]
		get
		{
			return M2Aixd9K1vI;
		}
		[CompilerGenerated]
		set
		{
			M2Aixd9K1vI = value;
		}
	}

	public FoundationSolidRole Role
	{
		[CompilerGenerated]
		get
		{
			return TFKixpc6Oxm;
		}
		[CompilerGenerated]
		set
		{
			TFKixpc6Oxm = value;
		}
	}

	public double MinX
	{
		[CompilerGenerated]
		get
		{
			return Uphixt587IP;
		}
		[CompilerGenerated]
		set
		{
			Uphixt587IP = value;
		}
	}

	public double MinY
	{
		[CompilerGenerated]
		get
		{
			return J76ixzoVSHD;
		}
		[CompilerGenerated]
		set
		{
			J76ixzoVSHD = value;
		}
	}

	public double MinZ
	{
		[CompilerGenerated]
		get
		{
			return N5timVCgPQQ;
		}
		[CompilerGenerated]
		set
		{
			N5timVCgPQQ = value;
		}
	}

	public double MaxX
	{
		[CompilerGenerated]
		get
		{
			return ccbimn6Qnbl;
		}
		[CompilerGenerated]
		set
		{
			ccbimn6Qnbl = value;
		}
	}

	public double MaxY
	{
		[CompilerGenerated]
		get
		{
			return fNrimsWaPfC;
		}
		[CompilerGenerated]
		set
		{
			fNrimsWaPfC = value;
		}
	}

	public double MaxZ
	{
		[CompilerGenerated]
		get
		{
			return GThimHfd7uv;
		}
		[CompilerGenerated]
		set
		{
			GThimHfd7uv = value;
		}
	}

	public double VolumeFt3
	{
		[CompilerGenerated]
		get
		{
			return LgIimUS5SKv;
		}
		[CompilerGenerated]
		set
		{
			LgIimUS5SKv = value;
		}
	}

	public double VolumeM3 => VolumeFt3 * 0.0283168466;

	public List<(double X, double Y)> Outline
	{
		[CompilerGenerated]
		get
		{
			return kHsimLfqAL6;
		}
		[CompilerGenerated]
		set
		{
			kHsimLfqAL6 = value;
		}
	}

	public List<List<(double X, double Y)>> Holes
	{
		[CompilerGenerated]
		get
		{
			return nivimC7eHiw;
		}
		[CompilerGenerated]
		set
		{
			nivimC7eHiw = value;
		}
	}

	public bool HasVoidPit
	{
		[CompilerGenerated]
		get
		{
			return GofimisNO8g;
		}
		[CompilerGenerated]
		set
		{
			GofimisNO8g = value;
		}
	}

	public double PitElevationZ
	{
		[CompilerGenerated]
		get
		{
			return S2Uimeh1AQM;
		}
		[CompilerGenerated]
		set
		{
			S2Uimeh1AQM = value;
		}
	}

	public double PitThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return STHimlOHqcA;
		}
		[CompilerGenerated]
		set
		{
			STHimlOHqcA = value;
		}
	}

	public double PitStepDepthMm
	{
		[CompilerGenerated]
		get
		{
			return Do9imMJQYJH;
		}
		[CompilerGenerated]
		set
		{
			Do9imMJQYJH = value;
		}
	}

	public List<(double X, double Y)> PitOutline
	{
		[CompilerGenerated]
		get
		{
			return Mplim9D9dRN;
		}
		[CompilerGenerated]
		set
		{
			Mplim9D9dRN = value;
		}
	}

	public List<List<(double X, double Y)>> PitHoles
	{
		[CompilerGenerated]
		get
		{
			return iLZimxpGSL4;
		}
		[CompilerGenerated]
		set
		{
			iLZimxpGSL4 = value;
		}
	}

	public bool HasSlopedChamfer
	{
		[CompilerGenerated]
		get
		{
			return i0IimmtORaM;
		}
		[CompilerGenerated]
		set
		{
			i0IimmtORaM = value;
		}
	}

	public double WingThickness
	{
		[CompilerGenerated]
		get
		{
			return yJrimjuGErO;
		}
		[CompilerGenerated]
		set
		{
			yJrimjuGErO = value;
		}
	}

	public double WingLeftLengthX
	{
		[CompilerGenerated]
		get
		{
			return BLBimNBGurA;
		}
		[CompilerGenerated]
		set
		{
			BLBimNBGurA = value;
		}
	}

	public double WingRightLengthX
	{
		[CompilerGenerated]
		get
		{
			return sE0imcSY9OU;
		}
		[CompilerGenerated]
		set
		{
			sE0imcSY9OU = value;
		}
	}

	public double ChamferRunLeftX
	{
		[CompilerGenerated]
		get
		{
			return bBfimTm0VcQ;
		}
		[CompilerGenerated]
		set
		{
			bBfimTm0VcQ = value;
		}
	}

	public double ChamferRunRightX
	{
		[CompilerGenerated]
		get
		{
			return KScim31kvQb;
		}
		[CompilerGenerated]
		set
		{
			KScim31kvQb = value;
		}
	}

	public double DeepBottomLengthX
	{
		[CompilerGenerated]
		get
		{
			return SbximZ67ymY;
		}
		[CompilerGenerated]
		set
		{
			SbximZ67ymY = value;
		}
	}

	public double WingBottomLengthY
	{
		[CompilerGenerated]
		get
		{
			return LLFimP7OQTe;
		}
		[CompilerGenerated]
		set
		{
			LLFimP7OQTe = value;
		}
	}

	public double WingTopLengthY
	{
		[CompilerGenerated]
		get
		{
			return Q16imRg8Nic;
		}
		[CompilerGenerated]
		set
		{
			Q16imRg8Nic = value;
		}
	}

	public double ChamferRunBottomY
	{
		[CompilerGenerated]
		get
		{
			return lcDimJX8tSO;
		}
		[CompilerGenerated]
		set
		{
			lcDimJX8tSO = value;
		}
	}

	public double ChamferRunTopY
	{
		[CompilerGenerated]
		get
		{
			return PaJimDcHGkY;
		}
		[CompilerGenerated]
		set
		{
			PaJimDcHGkY = value;
		}
	}

	public double DeepBottomLengthY
	{
		[CompilerGenerated]
		get
		{
			return Ji9imbUOPhC;
		}
		[CompilerGenerated]
		set
		{
			Ji9imbUOPhC = value;
		}
	}

	public double LengthMm => (MaxX - MinX).swCnd3aqcXu();

	public double WidthMm => (MaxY - MinY).swCnd3aqcXu();

	public double ThicknessMm => (MaxZ - MinZ).swCnd3aqcXu();

	internal static bool H7gSjpwzjjy7vgoOox6i()
	{
		return t4HC3FwzmHAE0RyRDDF1 == null;
	}
}
