using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;

public sealed class BeamColumnMomentPlateZoneResult : INotifyPropertyChanged
{
	private string rocxwSuEBqv = "";

	private string xkZxwW6HDVT = "";

	private double y79xw8BbejZ;

	private double p80xw5h52mf;

	private double X12xwuZ7bkp;

	private double z3bxw1M91Vs;

	private double tdyxw7uRFgw;

	private double wyHxwOsFEMt;

	private double SVnxwqFs2Wh;

	private double YhcxwgyvoT6;

	private MomentCheckState LJaxwabG9II;

	private bool rMnxwKt3Rtu;

	private static object R6rdyw6xcWO3tLWXGcDY;

	public string ZoneId
	{
		get
		{
			return rocxwSuEBqv;
		}
		set
		{
			rocxwSuEBqv = value;
			rP5xwyZW9Xx("ZoneId");
		}
	}

	public string ZoneName
	{
		get
		{
			return xkZxwW6HDVT;
		}
		set
		{
			xkZxwW6HDVT = value;
			rP5xwyZW9Xx("ZoneName");
		}
	}

	public double MomentKnm
	{
		get
		{
			return y79xw8BbejZ;
		}
		set
		{
			y79xw8BbejZ = value;
			rP5xwyZW9Xx("MomentKnm");
		}
	}

	public double SigmaMpa
	{
		get
		{
			return p80xw5h52mf;
		}
		set
		{
			p80xw5h52mf = value;
			rP5xwyZW9Xx("SigmaMpa");
		}
	}

	public double TauMpa
	{
		get
		{
			return X12xwuZ7bkp;
		}
		set
		{
			X12xwuZ7bkp = value;
			rP5xwyZW9Xx("TauMpa");
		}
	}

	public double SigmaTdMpa
	{
		get
		{
			return z3bxw1M91Vs;
		}
		set
		{
			z3bxw1M91Vs = value;
			rP5xwyZW9Xx("SigmaTdMpa");
		}
	}

	public double LimitStressMpa
	{
		get
		{
			return tdyxw7uRFgw;
		}
		set
		{
			tdyxw7uRFgw = value;
			rP5xwyZW9Xx("LimitStressMpa");
		}
	}

	public double ThicknessReqMm
	{
		get
		{
			return wyHxwOsFEMt;
		}
		set
		{
			wyHxwOsFEMt = value;
			rP5xwyZW9Xx("ThicknessReqMm");
		}
	}

	public double ThicknessProvidedMm
	{
		get
		{
			return SVnxwqFs2Wh;
		}
		set
		{
			SVnxwqFs2Wh = value;
			rP5xwyZW9Xx("ThicknessProvidedMm");
		}
	}

	public double Ratio
	{
		get
		{
			return YhcxwgyvoT6;
		}
		set
		{
			YhcxwgyvoT6 = value;
			rP5xwyZW9Xx("Ratio");
			rP5xwyZW9Xx("RatioPercentText");
		}
	}

	public string RatioPercentText => $"{Ratio * 100.0:F1}%";

	public MomentCheckState State
	{
		get
		{
			return LJaxwabG9II;
		}
		set
		{
			LJaxwabG9II = value;
			rP5xwyZW9Xx("State");
			rP5xwyZW9Xx("StateText");
		}
	}

	public string StateText
	{
		get
		{
			if (State == MomentCheckState.Pass)
			{
				return "ĐẠT";
			}
			return "KHÔNG ĐẠT";
		}
	}

	public bool IsGoverning
	{
		get
		{
			return rMnxwKt3Rtu;
		}
		set
		{
			rMnxwKt3Rtu = value;
			rP5xwyZW9Xx("IsGoverning");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void rP5xwyZW9Xx([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool a1CC946xTVVNZcljPUK5()
	{
		return R6rdyw6xcWO3tLWXGcDY == null;
	}
}
