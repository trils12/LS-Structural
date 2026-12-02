using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class BeamDesignRow : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string XGyNw8UFW5I = "DẦM KHUNG";

	[CompilerGenerated]
	private string ILvNw56Fp5a = string.Empty;

	[CompilerGenerated]
	private string o1bNwuMWKpr = string.Empty;

	[CompilerGenerated]
	private int lBDNw1A4fMe = 1;

	[CompilerGenerated]
	private string RvPNw71LyVf = string.Empty;

	[CompilerGenerated]
	private double ic2NwODv3Oc;

	[CompilerGenerated]
	private int qNpNwqPxphH;

	[CompilerGenerated]
	private int MMkNwgbr532;

	[CompilerGenerated]
	private double zi6NwaHoKUR = 220.0;

	[CompilerGenerated]
	private double cfBNwKlwPRc = 400.0;

	private bool EW9NwE2wNmg;

	[CompilerGenerated]
	private double XZMNw4H12RD;

	[CompilerGenerated]
	private double abwNwo5Teqp;

	[CompilerGenerated]
	private double OnPNwkrwFXK;

	[CompilerGenerated]
	private double nCDNwABI6cf;

	[CompilerGenerated]
	private double WiSNwF8pA6c;

	[CompilerGenerated]
	private double tO5NwYhJOC7;

	[CompilerGenerated]
	private double e1ENwdMrTni;

	public Action<BeamDesignRow, string, string>? PrXNwpAK93f;

	private string n7tNwtwQ9qJ = string.Empty;

	private string KjcNwzjiuKj = string.Empty;

	private string W4ENQVGJIH2 = string.Empty;

	private string SSeNQnH7dox = string.Empty;

	private string CWXNQsxwme1 = string.Empty;

	private string c6lNQH9Nhuo = "φ8 a100/150";

	[CompilerGenerated]
	private List<RebarLayoutOption> vtGNQUqOu96 = new List<RebarLayoutOption>();

	[CompilerGenerated]
	private List<RebarLayoutOption> RSmNQLyHPit = new List<RebarLayoutOption>();

	[CompilerGenerated]
	private List<RebarLayoutOption> K72NQCk2kFs = new List<RebarLayoutOption>();

	[CompilerGenerated]
	private static readonly List<string> MGRNQiCHYcv;

	private double ygkNQeoTS7G;

	private double yqANQlsXrGH;

	private string IPPNQMccenq = "-";

	private double jmuNQ9ZtcP8;

	private double U5bNQx9ZQ2i = 0.3;

	private string sIkNQmOCmRG = "-";

	private double nBqNQj6CsIt;

	private double TkcNQNEyyUS;

	private double Qe2NQc7cug1;

	private double gcXNQTdOWOa;

	private string WXDNQ3ULu5Y = "PASS";

	private string OiINQZ1cMs0 = "-";

	private double SoyNQP3P8oQ;

	private double sJGNQRPK5aa;

	private double z0WNQJvOhAw;

	[CompilerGenerated]
	private bool KDyNQDvsRU3 = true;

	[CompilerGenerated]
	private double XAWNQb2nka3 = 0.4;

	private string XsONQv2uLAI = "PASS";

	private string vKFNQB5jNUk = "PASS";

	private string IR3NQGhjuGs = "PASS";

	[CompilerGenerated]
	private string r1RNQhWclTH = string.Empty;

	[CompilerGenerated]
	private readonly ObservableCollection<CheckResult> EDbNQwXYSu7 = new ObservableCollection<CheckResult>();

	private string DLkNQQkTSrH = "PASS";

	internal static object RIGJ2Q6kWSH9kB7OYrwN;

	public string BeamType
	{
		[CompilerGenerated]
		get
		{
			return XGyNw8UFW5I;
		}
		[CompilerGenerated]
		set
		{
			XGyNw8UFW5I = value;
		}
	}

	public string GroupName
	{
		[CompilerGenerated]
		get
		{
			return ILvNw56Fp5a;
		}
		[CompilerGenerated]
		set
		{
			ILvNw56Fp5a = value;
		}
	}

	public string ElementName
	{
		[CompilerGenerated]
		get
		{
			return o1bNwuMWKpr;
		}
		[CompilerGenerated]
		set
		{
			o1bNwuMWKpr = value;
		}
	}

	public int Story
	{
		[CompilerGenerated]
		get
		{
			return lBDNw1A4fMe;
		}
		[CompilerGenerated]
		set
		{
			lBDNw1A4fMe = value;
		}
	}

	public string Section
	{
		[CompilerGenerated]
		get
		{
			return RvPNw71LyVf;
		}
		[CompilerGenerated]
		set
		{
			RvPNw71LyVf = value;
		}
	}

	public double Length
	{
		[CompilerGenerated]
		get
		{
			return ic2NwODv3Oc;
		}
		[CompilerGenerated]
		set
		{
			ic2NwODv3Oc = value;
		}
	}

	public int RevitId
	{
		[CompilerGenerated]
		get
		{
			return qNpNwqPxphH;
		}
		[CompilerGenerated]
		set
		{
			qNpNwqPxphH = value;
		}
	}

	public int BeamId
	{
		[CompilerGenerated]
		get
		{
			return MMkNwgbr532;
		}
		[CompilerGenerated]
		set
		{
			MMkNwgbr532 = value;
		}
	}

	public double WidthMm
	{
		[CompilerGenerated]
		get
		{
			return zi6NwaHoKUR;
		}
		[CompilerGenerated]
		set
		{
			zi6NwaHoKUR = value;
		}
	}

	public double HeightMm
	{
		[CompilerGenerated]
		get
		{
			return cfBNwKlwPRc;
		}
		[CompilerGenerated]
		set
		{
			cfBNwKlwPRc = value;
		}
	}

	public bool IsManualOverride
	{
		get
		{
			return EW9NwE2wNmg;
		}
		set
		{
			if (EW9NwE2wNmg != value)
			{
				EW9NwE2wNmg = value;
				ndvNwI83vGf("IsManualOverride");
			}
		}
	}

	public double Mleft
	{
		[CompilerGenerated]
		get
		{
			return XZMNw4H12RD;
		}
		[CompilerGenerated]
		set
		{
			XZMNw4H12RD = value;
		}
	}

	public double Mmid
	{
		[CompilerGenerated]
		get
		{
			return abwNwo5Teqp;
		}
		[CompilerGenerated]
		set
		{
			abwNwo5Teqp = value;
		}
	}

	public double Mright
	{
		[CompilerGenerated]
		get
		{
			return OnPNwkrwFXK;
		}
		[CompilerGenerated]
		set
		{
			OnPNwkrwFXK = value;
		}
	}

	public double Vmax
	{
		[CompilerGenerated]
		get
		{
			return nCDNwABI6cf;
		}
		[CompilerGenerated]
		set
		{
			nCDNwABI6cf = value;
		}
	}

	public double AsLeft
	{
		[CompilerGenerated]
		get
		{
			return WiSNwF8pA6c;
		}
		[CompilerGenerated]
		set
		{
			WiSNwF8pA6c = value;
		}
	}

	public double AsMid
	{
		[CompilerGenerated]
		get
		{
			return tO5NwYhJOC7;
		}
		[CompilerGenerated]
		set
		{
			tO5NwYhJOC7 = value;
		}
	}

	public double AsRight
	{
		[CompilerGenerated]
		get
		{
			return e1ENwdMrTni;
		}
		[CompilerGenerated]
		set
		{
			e1ENwdMrTni = value;
		}
	}

	public string RebarChosenLeft
	{
		get
		{
			return n7tNwtwQ9qJ;
		}
		set
		{
			if (n7tNwtwQ9qJ != value)
			{
				n7tNwtwQ9qJ = value;
				ndvNwI83vGf("RebarChosenLeft");
				JRsNwyDccFP();
				PrXNwpAK93f?.Invoke(this, "Left", value);
			}
		}
	}

	public string RebarChosenMid
	{
		get
		{
			return KjcNwzjiuKj;
		}
		set
		{
			if (KjcNwzjiuKj != value)
			{
				KjcNwzjiuKj = value;
				ndvNwI83vGf("RebarChosenMid");
				tgSNwS5h83Q();
				PrXNwpAK93f?.Invoke(this, "Mid", value);
			}
		}
	}

	public string RebarChosenRight
	{
		get
		{
			return W4ENQVGJIH2;
		}
		set
		{
			if (W4ENQVGJIH2 != value)
			{
				W4ENQVGJIH2 = value;
				ndvNwI83vGf("RebarChosenRight");
				JRsNwyDccFP();
				PrXNwpAK93f?.Invoke(this, "Right", value);
			}
		}
	}

	public string TopRebarDisplay
	{
		get
		{
			if (!string.IsNullOrEmpty(SSeNQnH7dox))
			{
				return SSeNQnH7dox;
			}
			return RebarChosenLeft + " | " + RebarChosenRight;
		}
		set
		{
			SSeNQnH7dox = value;
			ndvNwI83vGf("TopRebarDisplay");
		}
	}

	public string BotRebarDisplay
	{
		get
		{
			if (!string.IsNullOrEmpty(CWXNQsxwme1))
			{
				return CWXNQsxwme1;
			}
			return RebarChosenMid;
		}
		set
		{
			CWXNQsxwme1 = value;
			ndvNwI83vGf("BotRebarDisplay");
		}
	}

	public string StirrupAsw
	{
		get
		{
			return c6lNQH9Nhuo;
		}
		set
		{
			if (c6lNQH9Nhuo != value)
			{
				c6lNQH9Nhuo = value;
				ndvNwI83vGf("StirrupAsw");
				PrXNwpAK93f?.Invoke(this, "Stirrup", value);
			}
		}
	}

	public List<RebarLayoutOption> SuggestedOptionsLeft
	{
		[CompilerGenerated]
		get
		{
			return vtGNQUqOu96;
		}
		[CompilerGenerated]
		set
		{
			vtGNQUqOu96 = value;
		}
	}

	public List<RebarLayoutOption> SuggestedOptionsMid
	{
		[CompilerGenerated]
		get
		{
			return RSmNQLyHPit;
		}
		[CompilerGenerated]
		set
		{
			RSmNQLyHPit = value;
		}
	}

	public List<RebarLayoutOption> SuggestedOptionsRight
	{
		[CompilerGenerated]
		get
		{
			return K72NQCk2kFs;
		}
		[CompilerGenerated]
		set
		{
			K72NQCk2kFs = value;
		}
	}

	public static List<string> CommonStirrups
	{
		[CompilerGenerated]
		get
		{
			return MGRNQiCHYcv;
		}
	}

	public List<string> AvailableStirrups => MGRNQiCHYcv;

	public double DeflectionVal
	{
		get
		{
			return ygkNQeoTS7G;
		}
		set
		{
			if (ygkNQeoTS7G != value)
			{
				ygkNQeoTS7G = value;
				ndvNwI83vGf("DeflectionVal");
			}
		}
	}

	public double DeflectionLimit
	{
		get
		{
			return yqANQlsXrGH;
		}
		set
		{
			if (yqANQlsXrGH != value)
			{
				yqANQlsXrGH = value;
				ndvNwI83vGf("DeflectionLimit");
			}
		}
	}

	public string DeflectionDisplay
	{
		get
		{
			return IPPNQMccenq;
		}
		set
		{
			if (IPPNQMccenq != value)
			{
				IPPNQMccenq = value;
				ndvNwI83vGf("DeflectionDisplay");
			}
		}
	}

	public double CrackWidthVal
	{
		get
		{
			return jmuNQ9ZtcP8;
		}
		set
		{
			if (jmuNQ9ZtcP8 != value)
			{
				jmuNQ9ZtcP8 = value;
				ndvNwI83vGf("CrackWidthVal");
			}
		}
	}

	public double CrackLimit
	{
		get
		{
			return U5bNQx9ZQ2i;
		}
		set
		{
			if (U5bNQx9ZQ2i != value)
			{
				U5bNQx9ZQ2i = value;
				ndvNwI83vGf("CrackLimit");
			}
		}
	}

	public string CrackDisplay
	{
		get
		{
			return sIkNQmOCmRG;
		}
		set
		{
			if (sIkNQmOCmRG != value)
			{
				sIkNQmOCmRG = value;
				ndvNwI83vGf("CrackDisplay");
			}
		}
	}

	public double Qmax
	{
		get
		{
			return nBqNQj6CsIt;
		}
		set
		{
			if (nBqNQj6CsIt != value)
			{
				nBqNQj6CsIt = value;
				ndvNwI83vGf("Qmax");
			}
		}
	}

	public double Qb
	{
		get
		{
			return TkcNQNEyyUS;
		}
		set
		{
			if (TkcNQNEyyUS != value)
			{
				TkcNQNEyyUS = value;
				ndvNwI83vGf("Qb");
				ndvNwI83vGf("ShearCap");
			}
		}
	}

	public double Qsw
	{
		get
		{
			return Qe2NQc7cug1;
		}
		set
		{
			if (Qe2NQc7cug1 != value)
			{
				Qe2NQc7cug1 = value;
				ndvNwI83vGf("Qsw");
				ndvNwI83vGf("ShearCap");
			}
		}
	}

	public double ShearCap => Qb + Qsw;

	public double ShearRatio
	{
		get
		{
			return gcXNQTdOWOa;
		}
		set
		{
			if (gcXNQTdOWOa != value)
			{
				gcXNQTdOWOa = value;
				ndvNwI83vGf("ShearRatio");
			}
		}
	}

	public string ShearStatus
	{
		get
		{
			return WXDNQ3ULu5Y;
		}
		set
		{
			if (WXDNQ3ULu5Y != value)
			{
				WXDNQ3ULu5Y = value;
				ndvNwI83vGf("ShearStatus");
			}
		}
	}

	public string ShearDisplay
	{
		get
		{
			return OiINQZ1cMs0;
		}
		set
		{
			if (OiINQZ1cMs0 != value)
			{
				OiINQZ1cMs0 = value;
				ndvNwI83vGf("ShearDisplay");
			}
		}
	}

	public double AsPrimeLeft
	{
		get
		{
			return SoyNQP3P8oQ;
		}
		set
		{
			if (SoyNQP3P8oQ != value)
			{
				SoyNQP3P8oQ = value;
				ndvNwI83vGf("AsPrimeLeft");
			}
		}
	}

	public double AsPrimeMid
	{
		get
		{
			return sJGNQRPK5aa;
		}
		set
		{
			if (sJGNQRPK5aa != value)
			{
				sJGNQRPK5aa = value;
				ndvNwI83vGf("AsPrimeMid");
			}
		}
	}

	public double AsPrimeRight
	{
		get
		{
			return z0WNQJvOhAw;
		}
		set
		{
			if (z0WNQJvOhAw != value)
			{
				z0WNQJvOhAw = value;
				ndvNwI83vGf("AsPrimeRight");
			}
		}
	}

	public bool UseAhLimit
	{
		[CompilerGenerated]
		get
		{
			return KDyNQDvsRU3;
		}
		[CompilerGenerated]
		set
		{
			KDyNQDvsRU3 = value;
		}
	}

	public double AhLimit
	{
		[CompilerGenerated]
		get
		{
			return XAWNQb2nka3;
		}
		[CompilerGenerated]
		set
		{
			XAWNQb2nka3 = value;
		}
	}

	public string FlexureStatus
	{
		get
		{
			return XsONQv2uLAI;
		}
		set
		{
			if (XsONQv2uLAI != value)
			{
				XsONQv2uLAI = value;
				ndvNwI83vGf("FlexureStatus");
			}
		}
	}

	public string CrackStatus
	{
		get
		{
			return vKFNQB5jNUk;
		}
		set
		{
			if (vKFNQB5jNUk != value)
			{
				vKFNQB5jNUk = value;
				ndvNwI83vGf("CrackStatus");
			}
		}
	}

	public string DeflectionStatus
	{
		get
		{
			return IR3NQGhjuGs;
		}
		set
		{
			if (IR3NQGhjuGs != value)
			{
				IR3NQGhjuGs = value;
				ndvNwI83vGf("DeflectionStatus");
			}
		}
	}

	public string GoverningCombo
	{
		[CompilerGenerated]
		get
		{
			return r1RNQhWclTH;
		}
		[CompilerGenerated]
		set
		{
			r1RNQhWclTH = value;
		}
	}

	public ObservableCollection<CheckResult> Checklist
	{
		[CompilerGenerated]
		get
		{
			return EDbNQwXYSu7;
		}
	}

	public string Status
	{
		get
		{
			return DLkNQQkTSrH;
		}
		set
		{
			if (DLkNQQkTSrH != value)
			{
				DLkNQQkTSrH = value;
				ndvNwI83vGf("Status");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void ndvNwI83vGf([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	private void JRsNwyDccFP()
	{
		TopRebarDisplay = RebarChosenLeft + " | " + RebarChosenRight;
	}

	private void tgSNwS5h83Q()
	{
		BotRebarDisplay = RebarChosenMid;
	}

	public void VOyNwWlKMBW()
	{
		ndvNwI83vGf("RebarChosenLeft");
		ndvNwI83vGf("RebarChosenMid");
		ndvNwI83vGf("RebarChosenRight");
		ndvNwI83vGf("TopRebarDisplay");
		ndvNwI83vGf("BotRebarDisplay");
		ndvNwI83vGf("StirrupAsw");
		ndvNwI83vGf("ShearCap");
		ndvNwI83vGf("ShearRatio");
		ndvNwI83vGf("ShearStatus");
		ndvNwI83vGf("ShearDisplay");
		ndvNwI83vGf("DeflectionVal");
		ndvNwI83vGf("DeflectionLimit");
		ndvNwI83vGf("DeflectionDisplay");
		ndvNwI83vGf("DeflectionStatus");
		ndvNwI83vGf("CrackWidthVal");
		ndvNwI83vGf("CrackLimit");
		ndvNwI83vGf("CrackDisplay");
		ndvNwI83vGf("CrackStatus");
		ndvNwI83vGf("FlexureStatus");
		ndvNwI83vGf("Status");
		ndvNwI83vGf("IsManualOverride");
	}

	static BeamDesignRow()
	{
		MGRNQiCHYcv = new List<string> { "φ8 a100/150", "φ8 a100/200", "φ8 a150", "φ8 a200", "φ10 a100/150", "φ10 a100/200", "φ10 a150", "φ10 a200" };
	}

	internal static bool s8J2LH6k8iFRMqq8mu17()
	{
		return RIGJ2Q6kWSH9kB7OYrwN == null;
	}
}
