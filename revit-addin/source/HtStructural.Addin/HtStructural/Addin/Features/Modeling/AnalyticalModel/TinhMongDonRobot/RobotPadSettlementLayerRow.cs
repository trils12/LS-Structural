using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

[XmlType("RobotPadSettlementLayerRow")]
public class RobotPadSettlementLayerRow
{
	[CompilerGenerated]
	private int Jh59SvM3c1w;

	[CompilerGenerated]
	private double iAG9SBSK2iK;

	[CompilerGenerated]
	private double qNZ9SGafXue;

	[CompilerGenerated]
	private double lJT9ShcPMga;

	[CompilerGenerated]
	private double OTn9SwoMSrN;

	[CompilerGenerated]
	private double jJn9SQdOEMG;

	[CompilerGenerated]
	private double iSm9S6Hs42r;

	[CompilerGenerated]
	private double nZB9SrAAAcd;

	[CompilerGenerated]
	private double KfL9SXc0gv7;

	[CompilerGenerated]
	private double C2i9S0rQA1o;

	internal static object BYSoLOQzgpd2WGIbdgo8;

	public int LayerId
	{
		[CompilerGenerated]
		get
		{
			return Jh59SvM3c1w;
		}
		[CompilerGenerated]
		set
		{
			Jh59SvM3c1w = value;
		}
	}

	public double z_m
	{
		[CompilerGenerated]
		get
		{
			return iAG9SBSK2iK;
		}
		[CompilerGenerated]
		set
		{
			iAG9SBSK2iK = value;
		}
	}

	public double TwoZ_B
	{
		[CompilerGenerated]
		get
		{
			return qNZ9SGafXue;
		}
		[CompilerGenerated]
		set
		{
			qNZ9SGafXue = value;
		}
	}

	public double K0
	{
		[CompilerGenerated]
		get
		{
			return lJT9ShcPMga;
		}
		[CompilerGenerated]
		set
		{
			lJT9ShcPMga = value;
		}
	}

	public double SigmaBt_kN_m2
	{
		[CompilerGenerated]
		get
		{
			return OTn9SwoMSrN;
		}
		[CompilerGenerated]
		set
		{
			OTn9SwoMSrN = value;
		}
	}

	public double SigmaGl_kN_m2
	{
		[CompilerGenerated]
		get
		{
			return jJn9SQdOEMG;
		}
		[CompilerGenerated]
		set
		{
			jJn9SQdOEMG = value;
		}
	}

	public double S_i_cm
	{
		[CompilerGenerated]
		get
		{
			return iSm9S6Hs42r;
		}
		[CompilerGenerated]
		set
		{
			iSm9S6Hs42r = value;
		}
	}

	public double E_i_kN_m2
	{
		[CompilerGenerated]
		get
		{
			return nZB9SrAAAcd;
		}
		[CompilerGenerated]
		set
		{
			nZB9SrAAAcd = value;
		}
	}

	public double Hi_m
	{
		[CompilerGenerated]
		get
		{
			return KfL9SXc0gv7;
		}
		[CompilerGenerated]
		set
		{
			KfL9SXc0gv7 = value;
		}
	}

	public double Gamma_i_kN_m3
	{
		[CompilerGenerated]
		get
		{
			return C2i9S0rQA1o;
		}
		[CompilerGenerated]
		set
		{
			C2i9S0rQA1o = value;
		}
	}

	public double Limit02SigmaBt => 0.2 * SigmaBt_kN_m2;

	public string StatusText
	{
		get
		{
			if (!(SigmaGl_kN_m2 <= 0.2 * SigmaBt_kN_m2))
			{
				return "Còn lún";
			}
			return "Dừng lún";
		}
	}

	public bool IsActiveLimit => SigmaGl_kN_m2 > 0.2 * SigmaBt_kN_m2;

	internal static bool cpxakDQzadXfreDd2b8F()
	{
		return BYSoLOQzgpd2WGIbdgo8 == null;
	}
}
