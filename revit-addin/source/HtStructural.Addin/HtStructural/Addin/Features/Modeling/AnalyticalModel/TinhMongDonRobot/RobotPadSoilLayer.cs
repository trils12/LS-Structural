using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

[XmlType("RobotPadSoilLayer")]
public class RobotPadSoilLayer
{
	[CompilerGenerated]
	private int NXT9SykwupP;

	[CompilerGenerated]
	private string UAv9SSNaoOb;

	[CompilerGenerated]
	private double nte9SWk2f3K;

	[CompilerGenerated]
	private double wXi9S8dHNRV;

	[CompilerGenerated]
	private double qM09S5nOUdK;

	[CompilerGenerated]
	private double dFW9SubNMSv;

	[CompilerGenerated]
	private double psG9S1lXImp;

	[CompilerGenerated]
	private double XhR9S78hySi;

	private static object YbK6DmQzE92Qetud8PIv;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return NXT9SykwupP;
		}
		[CompilerGenerated]
		set
		{
			NXT9SykwupP = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return UAv9SSNaoOb;
		}
		[CompilerGenerated]
		set
		{
			UAv9SSNaoOb = value;
		}
	}

	public double BottomDepth_m
	{
		[CompilerGenerated]
		get
		{
			return nte9SWk2f3K;
		}
		[CompilerGenerated]
		set
		{
			nte9SWk2f3K = value;
		}
	}

	public double Gamma_T_m3
	{
		[CompilerGenerated]
		get
		{
			return wXi9S8dHNRV;
		}
		[CompilerGenerated]
		set
		{
			wXi9S8dHNRV = value;
		}
	}

	public double GammaSat_T_m3
	{
		[CompilerGenerated]
		get
		{
			return qM09S5nOUdK;
		}
		[CompilerGenerated]
		set
		{
			qM09S5nOUdK = value;
		}
	}

	public double Phi_deg
	{
		[CompilerGenerated]
		get
		{
			return dFW9SubNMSv;
		}
		[CompilerGenerated]
		set
		{
			dFW9SubNMSv = value;
		}
	}

	public double c_kG_cm2
	{
		[CompilerGenerated]
		get
		{
			return psG9S1lXImp;
		}
		[CompilerGenerated]
		set
		{
			psG9S1lXImp = value;
		}
	}

	public double E_kG_cm2
	{
		[CompilerGenerated]
		get
		{
			return XhR9S78hySi;
		}
		[CompilerGenerated]
		set
		{
			XhR9S78hySi = value;
		}
	}

	public double Gamma_kN_m3 => Gamma_T_m3 * 10.0;

	public double GammaSat_kN_m3 => GammaSat_T_m3 * 10.0;

	public double c_kN_m2 => c_kG_cm2 * 100.0;

	public double E_kN_m2 => E_kG_cm2 * 100.0;

	public RobotPadSoilLayer QVM9SIfjF60()
	{
		return (RobotPadSoilLayer)MemberwiseClone();
	}

	internal static bool uOrFPLQz4lSH4EZZNcKc()
	{
		return YbK6DmQzE92Qetud8PIv == null;
	}
}
