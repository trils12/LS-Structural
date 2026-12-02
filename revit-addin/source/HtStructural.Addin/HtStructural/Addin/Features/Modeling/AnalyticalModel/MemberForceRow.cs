using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class MemberForceRow : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string KYic3zYvL8u = string.Empty;

	[CompilerGenerated]
	private string Gx0cZVyFwuk = string.Empty;

	[CompilerGenerated]
	private double kgjcZnnLA5I;

	[CompilerGenerated]
	private double w5QcZsFiX2y;

	[CompilerGenerated]
	private double A6gcZHTAuoG;

	[CompilerGenerated]
	private double NjOcZUBNbrA;

	[CompilerGenerated]
	private double ELOcZLHSMae;

	[CompilerGenerated]
	private double BiJcZC3WQQC;

	[CompilerGenerated]
	private double KnAcZiGxwcP;

	[CompilerGenerated]
	private double Ps6cZerd6Tw;

	[CompilerGenerated]
	private double ULJcZleJBnj;

	[CompilerGenerated]
	private double lUocZMq1F8Q;

	[CompilerGenerated]
	private double AyscZ9m0347;

	[CompilerGenerated]
	private double KoUcZxeT11B;

	[CompilerGenerated]
	private double P4AcZmWe06y;

	[CompilerGenerated]
	private double OdmcZjDmXQW;

	[CompilerGenerated]
	private double cVqcZNMiDlT;

	[CompilerGenerated]
	private double I8GcZcuIkN0;

	private static object NmTa6x6t0WYj6WyfMem9;

	public string ComboName
	{
		[CompilerGenerated]
		get
		{
			return KYic3zYvL8u;
		}
		[CompilerGenerated]
		set
		{
			KYic3zYvL8u = value;
		}
	}

	public string MemberType
	{
		[CompilerGenerated]
		get
		{
			return Gx0cZVyFwuk;
		}
		[CompilerGenerated]
		set
		{
			Gx0cZVyFwuk = value;
		}
	}

	public double P
	{
		[CompilerGenerated]
		get
		{
			return kgjcZnnLA5I;
		}
		[CompilerGenerated]
		set
		{
			kgjcZnnLA5I = value;
		}
	}

	public double PBot
	{
		[CompilerGenerated]
		get
		{
			return w5QcZsFiX2y;
		}
		[CompilerGenerated]
		set
		{
			w5QcZsFiX2y = value;
		}
	}

	public double PTop
	{
		[CompilerGenerated]
		get
		{
			return A6gcZHTAuoG;
		}
		[CompilerGenerated]
		set
		{
			A6gcZHTAuoG = value;
		}
	}

	public double MxTop
	{
		[CompilerGenerated]
		get
		{
			return NjOcZUBNbrA;
		}
		[CompilerGenerated]
		set
		{
			NjOcZUBNbrA = value;
		}
	}

	public double MxBot
	{
		[CompilerGenerated]
		get
		{
			return ELOcZLHSMae;
		}
		[CompilerGenerated]
		set
		{
			ELOcZLHSMae = value;
		}
	}

	public double MyTop
	{
		[CompilerGenerated]
		get
		{
			return BiJcZC3WQQC;
		}
		[CompilerGenerated]
		set
		{
			BiJcZC3WQQC = value;
		}
	}

	public double MyBot
	{
		[CompilerGenerated]
		get
		{
			return KnAcZiGxwcP;
		}
		[CompilerGenerated]
		set
		{
			KnAcZiGxwcP = value;
		}
	}

	public double V
	{
		[CompilerGenerated]
		get
		{
			return Ps6cZerd6Tw;
		}
		[CompilerGenerated]
		set
		{
			Ps6cZerd6Tw = value;
		}
	}

	public double V2
	{
		[CompilerGenerated]
		get
		{
			return ULJcZleJBnj;
		}
		[CompilerGenerated]
		set
		{
			ULJcZleJBnj = value;
		}
	}

	public double V3
	{
		[CompilerGenerated]
		get
		{
			return lUocZMq1F8Q;
		}
		[CompilerGenerated]
		set
		{
			lUocZMq1F8Q = value;
		}
	}

	public double MLeft
	{
		[CompilerGenerated]
		get
		{
			return AyscZ9m0347;
		}
		[CompilerGenerated]
		set
		{
			AyscZ9m0347 = value;
		}
	}

	public double MMid
	{
		[CompilerGenerated]
		get
		{
			return KoUcZxeT11B;
		}
		[CompilerGenerated]
		set
		{
			KoUcZxeT11B = value;
		}
	}

	public double MRight
	{
		[CompilerGenerated]
		get
		{
			return P4AcZmWe06y;
		}
		[CompilerGenerated]
		set
		{
			P4AcZmWe06y = value;
		}
	}

	public double VLeft
	{
		[CompilerGenerated]
		get
		{
			return OdmcZjDmXQW;
		}
		[CompilerGenerated]
		set
		{
			OdmcZjDmXQW = value;
		}
	}

	public double VRight
	{
		[CompilerGenerated]
		get
		{
			return cVqcZNMiDlT;
		}
		[CompilerGenerated]
		set
		{
			cVqcZNMiDlT = value;
		}
	}

	public double VMax
	{
		[CompilerGenerated]
		get
		{
			return I8GcZcuIkN0;
		}
		[CompilerGenerated]
		set
		{
			I8GcZcuIkN0 = value;
		}
	}

	public string PDisplay => $"{P:F1}";

	public string PBotDisplay => $"{PBot:F1}";

	public string PTopDisplay => $"{PTop:F1}";

	public string MxDisplay => $"{Math.Max(Math.Abs(MxBot), Math.Abs(MxTop)):F1}";

	public string MyDisplay => $"{Math.Max(Math.Abs(MyBot), Math.Abs(MyTop)):F1}";

	public string VDisplay => $"{V:F1}";

	public string V2Display => $"{V2:F1}";

	public string V3Display => $"{V3:F1}";

	public string MLeftDisplay => $"{MLeft:F1}";

	public string MMidDisplay => $"{MMid:F1}";

	public string MRightDisplay => $"{MRight:F1}";

	public string VMaxDisplay => $"{VMax:F1}";

	public event PropertyChangedEventHandler? PropertyChanged;

	internal static bool d20rIq6t2jGxOp7vMJXG()
	{
		return NmTa6x6t0WYj6WyfMem9 == null;
	}
}
