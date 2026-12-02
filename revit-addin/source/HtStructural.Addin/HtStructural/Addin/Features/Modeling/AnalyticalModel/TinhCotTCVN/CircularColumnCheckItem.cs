using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class CircularColumnCheckItem : INotifyPropertyChanged
{
	private int ckWmLJxPghO;

	private double KGImLDxwv4f;

	[CompilerGenerated]
	private string RPnmLbllgwj;

	[CompilerGenerated]
	private string npImLvxF1yr;

	[CompilerGenerated]
	private string cnfmLB6dPdv;

	[CompilerGenerated]
	private string H6YmLGJ07Ke;

	[CompilerGenerated]
	private double tUXmLh7YFlf;

	[CompilerGenerated]
	private double OiDmLwtyY6S;

	[CompilerGenerated]
	private double XfvmLQbLCYc;

	[CompilerGenerated]
	private double jBImL6VWj9u;

	[CompilerGenerated]
	private string WESmLruMybR;

	[CompilerGenerated]
	private string oJ2mLXinpDs;

	[CompilerGenerated]
	private double bOSmL0r96lG;

	[CompilerGenerated]
	private double EXdmL2KhA5C;

	[CompilerGenerated]
	private double C8UmLfA4fye;

	[CompilerGenerated]
	private double ji9mLIVWHL9;

	[CompilerGenerated]
	private double SlimLyfjawT;

	[CompilerGenerated]
	private double L7UmLS4jrdp;

	[CompilerGenerated]
	private double SglmLWLhf1p;

	[CompilerGenerated]
	private double o2imL8ipTJt;

	[CompilerGenerated]
	private double z40mL5yfQRE;

	[CompilerGenerated]
	private double IrBmLuw7wHo;

	[CompilerGenerated]
	private double pf9mL1V9Wm8;

	[CompilerGenerated]
	private double K0NmL7glRXK;

	[CompilerGenerated]
	private double xjcmLOtAGJG;

	[CompilerGenerated]
	private double iMVmLqZRIee;

	[CompilerGenerated]
	private double CS5mLg3m10n;

	[CompilerGenerated]
	private double XutmLarr2WQ;

	[CompilerGenerated]
	private double rQpmLKOqeCK;

	[CompilerGenerated]
	private double xSBmLE4cDIk;

	[CompilerGenerated]
	private double rNYmL4vrUma;

	[CompilerGenerated]
	private double yKPmLoQ1gjh;

	[CompilerGenerated]
	private double Xj6mLkNGv50;

	[CompilerGenerated]
	private double ts0mLAGQMEd;

	[CompilerGenerated]
	private double cuemLFtWPAb;

	[CompilerGenerated]
	private double U7tmLYtNVGP;

	[CompilerGenerated]
	private double PgXmLdjnoKA;

	[CompilerGenerated]
	private double aM4mLpg0VHJ;

	[CompilerGenerated]
	private double OrMmLt3VYA2;

	[CompilerGenerated]
	private double Wy7mLzGuSaK;

	[CompilerGenerated]
	private double g40mCVBNG3N;

	[CompilerGenerated]
	private double z8UmCnawboc;

	[CompilerGenerated]
	private double xFFmCsEpVFp;

	[CompilerGenerated]
	private double SICmCHkU4He;

	[CompilerGenerated]
	private double AMgmCU2fx9g;

	private static object wMnaMV6RJ2s3AxQlMNFg;

	public string Story
	{
		[CompilerGenerated]
		get
		{
			return RPnmLbllgwj;
		}
		[CompilerGenerated]
		set
		{
			RPnmLbllgwj = value;
		}
	}

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return npImLvxF1yr;
		}
		[CompilerGenerated]
		set
		{
			npImLvxF1yr = value;
		}
	}

	public string UniqueName
	{
		[CompilerGenerated]
		get
		{
			return cnfmLB6dPdv;
		}
		[CompilerGenerated]
		set
		{
			cnfmLB6dPdv = value;
		}
	}

	public string SectionDisplay
	{
		[CompilerGenerated]
		get
		{
			return H6YmLGJ07Ke;
		}
		[CompilerGenerated]
		set
		{
			H6YmLGJ07Ke = value;
		}
	}

	public double HeightDisplay
	{
		[CompilerGenerated]
		get
		{
			return tUXmLh7YFlf;
		}
		[CompilerGenerated]
		set
		{
			tUXmLh7YFlf = value;
		}
	}

	public double X
	{
		[CompilerGenerated]
		get
		{
			return OiDmLwtyY6S;
		}
		[CompilerGenerated]
		set
		{
			OiDmLwtyY6S = value;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return XfvmLQbLCYc;
		}
		[CompilerGenerated]
		set
		{
			XfvmLQbLCYc = value;
		}
	}

	public double ZBase
	{
		[CompilerGenerated]
		get
		{
			return jBImL6VWj9u;
		}
		[CompilerGenerated]
		set
		{
			jBImL6VWj9u = value;
		}
	}

	public string RebarDisplay
	{
		[CompilerGenerated]
		get
		{
			return WESmLruMybR;
		}
		[CompilerGenerated]
		set
		{
			WESmLruMybR = value;
		}
	}

	public string LabelSortValue
	{
		get
		{
			string source = Label ?? "";
			string s = new string(source.Where(char.IsDigit).ToArray());
			string value = new string(source.TakeWhile((char c) => !char.IsDigit(c)).ToArray());
			int result = 0;
			int.TryParse(s, out result);
			double value2 = ZBase + 10000.0;
			return $"{value}_{result:D5}_{value2:00000.000}";
		}
	}

	public int BarCount
	{
		get
		{
			return ckWmLJxPghO;
		}
		set
		{
			ckWmLJxPghO = value;
			PO7mLR5WvNd("BarCount");
			Q2cmLPxp4VG();
		}
	}

	public double BarDiameter
	{
		get
		{
			return KGImLDxwv4f;
		}
		set
		{
			KGImLDxwv4f = value;
			PO7mLR5WvNd("BarDiameter");
			Q2cmLPxp4VG();
		}
	}

	public double AsProvided => Math.Round((double)BarCount * Math.PI * Math.Pow(BarDiameter, 2.0) / 400.0, 1);

	public string Combo
	{
		[CompilerGenerated]
		get
		{
			return oJ2mLXinpDs;
		}
		[CompilerGenerated]
		set
		{
			oJ2mLXinpDs = value;
		}
	}

	public double Station
	{
		[CompilerGenerated]
		get
		{
			return bOSmL0r96lG;
		}
		[CompilerGenerated]
		set
		{
			bOSmL0r96lG = value;
		}
	}

	public double Nz
	{
		[CompilerGenerated]
		get
		{
			return EXdmL2KhA5C;
		}
		[CompilerGenerated]
		set
		{
			EXdmL2KhA5C = value;
		}
	}

	public double Mx_orig
	{
		[CompilerGenerated]
		get
		{
			return C8UmLfA4fye;
		}
		[CompilerGenerated]
		set
		{
			C8UmLfA4fye = value;
		}
	}

	public double My_orig
	{
		[CompilerGenerated]
		get
		{
			return ji9mLIVWHL9;
		}
		[CompilerGenerated]
		set
		{
			ji9mLIVWHL9 = value;
		}
	}

	public double M_total
	{
		[CompilerGenerated]
		get
		{
			return SlimLyfjawT;
		}
		[CompilerGenerated]
		set
		{
			SlimLyfjawT = value;
		}
	}

	public double E1y
	{
		[CompilerGenerated]
		get
		{
			return L7UmLS4jrdp;
		}
		[CompilerGenerated]
		set
		{
			L7UmLS4jrdp = value;
		}
	}

	public double E1x
	{
		[CompilerGenerated]
		get
		{
			return SglmLWLhf1p;
		}
		[CompilerGenerated]
		set
		{
			SglmLWLhf1p = value;
		}
	}

	public double Eay
	{
		[CompilerGenerated]
		get
		{
			return o2imL8ipTJt;
		}
		[CompilerGenerated]
		set
		{
			o2imL8ipTJt = value;
		}
	}

	public double Eax
	{
		[CompilerGenerated]
		get
		{
			return z40mL5yfQRE;
		}
		[CompilerGenerated]
		set
		{
			z40mL5yfQRE = value;
		}
	}

	public double E0y
	{
		[CompilerGenerated]
		get
		{
			return IrBmLuw7wHo;
		}
		[CompilerGenerated]
		set
		{
			IrBmLuw7wHo = value;
		}
	}

	public double E0x
	{
		[CompilerGenerated]
		get
		{
			return pf9mL1V9Wm8;
		}
		[CompilerGenerated]
		set
		{
			pf9mL1V9Wm8 = value;
		}
	}

	public double LambdaX
	{
		[CompilerGenerated]
		get
		{
			return K0NmL7glRXK;
		}
		[CompilerGenerated]
		set
		{
			K0NmL7glRXK = value;
		}
	}

	public double LambdaY
	{
		[CompilerGenerated]
		get
		{
			return xjcmLOtAGJG;
		}
		[CompilerGenerated]
		set
		{
			xjcmLOtAGJG = value;
		}
	}

	public double I_radius
	{
		[CompilerGenerated]
		get
		{
			return iMVmLqZRIee;
		}
		[CompilerGenerated]
		set
		{
			iMVmLqZRIee = value;
		}
	}

	public double L0
	{
		[CompilerGenerated]
		get
		{
			return CS5mLg3m10n;
		}
		[CompilerGenerated]
		set
		{
			CS5mLg3m10n = value;
		}
	}

	public double Kby
	{
		[CompilerGenerated]
		get
		{
			return XutmLarr2WQ;
		}
		[CompilerGenerated]
		set
		{
			XutmLarr2WQ = value;
		}
	}

	public double Kbx
	{
		[CompilerGenerated]
		get
		{
			return rQpmLKOqeCK;
		}
		[CompilerGenerated]
		set
		{
			rQpmLKOqeCK = value;
		}
	}

	public double RatioML
	{
		[CompilerGenerated]
		get
		{
			return xSBmLE4cDIk;
		}
		[CompilerGenerated]
		set
		{
			xSBmLE4cDIk = value;
		}
	}

	public double Ib
	{
		[CompilerGenerated]
		get
		{
			return rNYmL4vrUma;
		}
		[CompilerGenerated]
		set
		{
			rNYmL4vrUma = value;
		}
	}

	public double Is
	{
		[CompilerGenerated]
		get
		{
			return yKPmLoQ1gjh;
		}
		[CompilerGenerated]
		set
		{
			yKPmLoQ1gjh = value;
		}
	}

	public double D_stiffness_X
	{
		[CompilerGenerated]
		get
		{
			return Xj6mLkNGv50;
		}
		[CompilerGenerated]
		set
		{
			Xj6mLkNGv50 = value;
		}
	}

	public double D_stiffness_Y
	{
		[CompilerGenerated]
		get
		{
			return ts0mLAGQMEd;
		}
		[CompilerGenerated]
		set
		{
			ts0mLAGQMEd = value;
		}
	}

	public double NcrX
	{
		[CompilerGenerated]
		get
		{
			return cuemLFtWPAb;
		}
		[CompilerGenerated]
		set
		{
			cuemLFtWPAb = value;
		}
	}

	public double NcrY
	{
		[CompilerGenerated]
		get
		{
			return U7tmLYtNVGP;
		}
		[CompilerGenerated]
		set
		{
			U7tmLYtNVGP = value;
		}
	}

	public double EtaY
	{
		[CompilerGenerated]
		get
		{
			return PgXmLdjnoKA;
		}
		[CompilerGenerated]
		set
		{
			PgXmLdjnoKA = value;
		}
	}

	public double EtaX
	{
		[CompilerGenerated]
		get
		{
			return aM4mLpg0VHJ;
		}
		[CompilerGenerated]
		set
		{
			aM4mLpg0VHJ = value;
		}
	}

	public double Mx_star
	{
		[CompilerGenerated]
		get
		{
			return OrMmLt3VYA2;
		}
		[CompilerGenerated]
		set
		{
			OrMmLt3VYA2 = value;
		}
	}

	public double My_star
	{
		[CompilerGenerated]
		get
		{
			return Wy7mLzGuSaK;
		}
		[CompilerGenerated]
		set
		{
			Wy7mLzGuSaK = value;
		}
	}

	public double Mxy_star
	{
		[CompilerGenerated]
		get
		{
			return g40mCVBNG3N;
		}
		[CompilerGenerated]
		set
		{
			g40mCVBNG3N = value;
		}
	}

	public double FS
	{
		[CompilerGenerated]
		get
		{
			return z8UmCnawboc;
		}
		[CompilerGenerated]
		set
		{
			z8UmCnawboc = value;
		}
	}

	public bool IsPass => FS >= 1.0;

	public double SteelRatio
	{
		[CompilerGenerated]
		get
		{
			return xFFmCsEpVFp;
		}
		[CompilerGenerated]
		set
		{
			xFFmCsEpVFp = value;
		}
	}

	public double MaxSteelRatioLimit
	{
		[CompilerGenerated]
		get
		{
			return SICmCHkU4He;
		}
		[CompilerGenerated]
		set
		{
			SICmCHkU4He = value;
		}
	}

	public bool IsOverSteelRatio => SteelRatio > MaxSteelRatioLimit;

	public double MinSteelRatioLimit
	{
		[CompilerGenerated]
		get
		{
			return AMgmCU2fx9g;
		}
		[CompilerGenerated]
		set
		{
			AMgmCU2fx9g = value;
		}
	}

	public bool IsUnderSteelRatio
	{
		get
		{
			if (MinSteelRatioLimit <= 0.0)
			{
				return false;
			}
			return SteelRatio < MinSteelRatioLimit - 1E-09;
		}
	}

	public bool IsWarning
	{
		get
		{
			if (!IsPass || IsOverSteelRatio)
			{
				return true;
			}
			return IsUnderSteelRatio;
		}
	}

	public string NoteText
	{
		get
		{
			if (!IsOverSteelRatio || IsPass)
			{
				if (IsOverSteelRatio)
				{
					return "Tang tiet dien!";
				}
				if (!IsPass)
				{
					return "FS < 1";
				}
				if (IsUnderSteelRatio)
				{
					return $"μ < μmin={MinSteelRatioLimit:F2}%";
				}
				return "";
			}
			return "Tang TD, FS<1";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void Q2cmLPxp4VG()
	{
		if (ckWmLJxPghO > 0 && KGImLDxwv4f > 0.0)
		{
			RebarDisplay = $"{ckWmLJxPghO}d{KGImLDxwv4f:F0}";
			PO7mLR5WvNd("RebarDisplay");
			PO7mLR5WvNd("AsProvided");
		}
	}

	protected void PO7mLR5WvNd([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool McMFYv6RDK3KvGWLf0hn()
	{
		return wMnaMV6RJ2s3AxQlMNFg == null;
	}
}
