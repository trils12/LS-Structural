using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

public sealed class BeamSplicePlateZoneResult : INotifyPropertyChanged
{
	private string KBvxRmIkBnP = "";

	private string Bt0xRj9xw2U = "";

	private double NqtxRNWERHE;

	private double I1ixRcg4OSp;

	private double DnwxRTYHQIy;

	private double sT4xR3fUgo7;

	private double q16xRZn8394;

	private double oKqxRPK4rrM;

	private double LbixRR64qSh;

	private double G7SxRJRNxXW;

	private BeamSpliceCheckState vXDxRDSXXMu;

	private bool hdXxRbKuQtT;

	private static object EcUZvv6luUrtFT6hvyU3;

	public string ZoneId
	{
		get
		{
			return KBvxRmIkBnP;
		}
		set
		{
			KBvxRmIkBnP = value;
			ztUxRxYUEeP("ZoneId");
		}
	}

	public string ZoneName
	{
		get
		{
			return Bt0xRj9xw2U;
		}
		set
		{
			Bt0xRj9xw2U = value;
			ztUxRxYUEeP("ZoneName");
		}
	}

	public double MomentKnm
	{
		get
		{
			return NqtxRNWERHE;
		}
		set
		{
			NqtxRNWERHE = value;
			ztUxRxYUEeP("MomentKnm");
		}
	}

	public double SigmaMpa
	{
		get
		{
			return I1ixRcg4OSp;
		}
		set
		{
			I1ixRcg4OSp = value;
			ztUxRxYUEeP("SigmaMpa");
		}
	}

	public double TauMpa
	{
		get
		{
			return DnwxRTYHQIy;
		}
		set
		{
			DnwxRTYHQIy = value;
			ztUxRxYUEeP("TauMpa");
		}
	}

	public double SigmaTdMpa
	{
		get
		{
			return sT4xR3fUgo7;
		}
		set
		{
			sT4xR3fUgo7 = value;
			ztUxRxYUEeP("SigmaTdMpa");
		}
	}

	public double LimitStressMpa
	{
		get
		{
			return q16xRZn8394;
		}
		set
		{
			q16xRZn8394 = value;
			ztUxRxYUEeP("LimitStressMpa");
		}
	}

	public double ThicknessReqMm
	{
		get
		{
			return oKqxRPK4rrM;
		}
		set
		{
			oKqxRPK4rrM = value;
			ztUxRxYUEeP("ThicknessReqMm");
		}
	}

	public double ThicknessProvidedMm
	{
		get
		{
			return LbixRR64qSh;
		}
		set
		{
			LbixRR64qSh = value;
			ztUxRxYUEeP("ThicknessProvidedMm");
		}
	}

	public double Ratio
	{
		get
		{
			return G7SxRJRNxXW;
		}
		set
		{
			G7SxRJRNxXW = value;
			ztUxRxYUEeP("Ratio");
		}
	}

	public string RatioText => $"{G7SxRJRNxXW:F3}";

	public BeamSpliceCheckState State
	{
		get
		{
			return vXDxRDSXXMu;
		}
		set
		{
			vXDxRDSXXMu = value;
			ztUxRxYUEeP("State");
		}
	}

	public string StateText
	{
		get
		{
			if (vXDxRDSXXMu != BeamSpliceCheckState.Pass)
			{
				return "FAIL";
			}
			return "PASS";
		}
	}

	public bool IsGoverning
	{
		get
		{
			return hdXxRbKuQtT;
		}
		set
		{
			hdXxRbKuQtT = value;
			ztUxRxYUEeP("IsGoverning");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void ztUxRxYUEeP([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool Q1pIpD6l1NT7VwRxnlwG()
	{
		return EcUZvv6luUrtFT6hvyU3 == null;
	}
}
