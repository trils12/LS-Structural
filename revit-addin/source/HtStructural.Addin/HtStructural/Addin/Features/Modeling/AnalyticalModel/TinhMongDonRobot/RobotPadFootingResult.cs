using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

[XmlType("RobotPadFootingResult")]
public class RobotPadFootingResult
{
	[CompilerGenerated]
	private string K0S9ymKswY6;

	[CompilerGenerated]
	private string GmQ9yj7U8rE;

	[CompilerGenerated]
	private RobotPadFootingConfig RnY9yNWCYZq;

	[CompilerGenerated]
	private double ARg9ycYKcin;

	[CompilerGenerated]
	private RobotPadRtcDetailResult Lbg9yTPM8CS;

	[CompilerGenerated]
	private RobotPadForceSet u889y3obvXR;

	[CompilerGenerated]
	private RobotPadForceSet d3T9yZva6Zw;

	[CompilerGenerated]
	private double UDS9yPORANB;

	[CompilerGenerated]
	private double O2C9yRDM4pJ;

	[CompilerGenerated]
	private double q6y9yJQM1mG;

	[CompilerGenerated]
	private double ReM9yDmRAUj;

	[CompilerGenerated]
	private double jyg9ybrwjPf;

	[CompilerGenerated]
	private double LnJ9yvOkZp6;

	[CompilerGenerated]
	private double fnN9yBkI1rA;

	[CompilerGenerated]
	private double yuU9yGx64ea;

	[CompilerGenerated]
	private double MkS9yhSfvhf;

	[CompilerGenerated]
	private double CHo9ywCe2Ti;

	[CompilerGenerated]
	private double OOx9yQ6M2P9;

	[CompilerGenerated]
	private double U1o9y6m4GYq;

	[CompilerGenerated]
	private double sVC9yrCH0S1;

	[CompilerGenerated]
	private double kUX9yXsudQ1;

	[CompilerGenerated]
	private Dictionary<string, double> TpV9y0n81pE = new Dictionary<string, double>();

	[CompilerGenerated]
	private double SLp9y2PnNK0;

	[CompilerGenerated]
	private double lBd9yfE96uD;

	[CompilerGenerated]
	private double OGI9yIBIYW4;

	[CompilerGenerated]
	private double rgQ9yykYsDK;

	[CompilerGenerated]
	private double hn69ySfBw6H;

	[CompilerGenerated]
	private double cvC9yWZExWk;

	[CompilerGenerated]
	private double SSD9y8C4GKd;

	[CompilerGenerated]
	private double jZh9y5vbm5k;

	[CompilerGenerated]
	private double ds19yuoZN4o;

	[CompilerGenerated]
	private double bus9y1bhQKi;

	[CompilerGenerated]
	private double xCS9y7x3B5v;

	[CompilerGenerated]
	private double tFk9yOo4Kbr;

	[CompilerGenerated]
	private double anM9yqSL1l8;

	[CompilerGenerated]
	private RobotPadSteelBar Kd59ygIMfMe;

	[CompilerGenerated]
	private RobotPadSteelBar PSf9yaFsRvL;

	[CompilerGenerated]
	private List<RobotPadSettlementLayerRow> Y9I9yKB5YnF = new List<RobotPadSettlementLayerRow>();

	[CompilerGenerated]
	private List<RobotPadCheckResult> W639yE8fFv1 = new List<RobotPadCheckResult>();

	private static object oBt5I6QzfXGcn2xFIEb6;

	public string NodeId
	{
		[CompilerGenerated]
		get
		{
			return K0S9ymKswY6;
		}
		[CompilerGenerated]
		set
		{
			K0S9ymKswY6 = value;
		}
	}

	public string FootingId
	{
		[CompilerGenerated]
		get
		{
			return GmQ9yj7U8rE;
		}
		[CompilerGenerated]
		set
		{
			GmQ9yj7U8rE = value;
		}
	}

	public RobotPadFootingConfig Config
	{
		[CompilerGenerated]
		get
		{
			return RnY9yNWCYZq;
		}
		[CompilerGenerated]
		set
		{
			RnY9yNWCYZq = value;
		}
	}

	public double R_kN_m2
	{
		[CompilerGenerated]
		get
		{
			return ARg9ycYKcin;
		}
		[CompilerGenerated]
		set
		{
			ARg9ycYKcin = value;
		}
	}

	public double R_12_kN_m2 => R_kN_m2 * 1.2;

	public RobotPadRtcDetailResult RtcDetail
	{
		[CompilerGenerated]
		get
		{
			return Lbg9yTPM8CS;
		}
		[CompilerGenerated]
		set
		{
			Lbg9yTPM8CS = value;
		}
	}

	public RobotPadForceSet UlsForce
	{
		[CompilerGenerated]
		get
		{
			return u889y3obvXR;
		}
		[CompilerGenerated]
		set
		{
			u889y3obvXR = value;
		}
	}

	public RobotPadForceSet SlsForce
	{
		[CompilerGenerated]
		get
		{
			return d3T9yZva6Zw;
		}
		[CompilerGenerated]
		set
		{
			d3T9yZva6Zw = value;
		}
	}

	public double SumN_SLS
	{
		[CompilerGenerated]
		get
		{
			return UDS9yPORANB;
		}
		[CompilerGenerated]
		set
		{
			UDS9yPORANB = value;
		}
	}

	public double SumMx_SLS
	{
		[CompilerGenerated]
		get
		{
			return O2C9yRDM4pJ;
		}
		[CompilerGenerated]
		set
		{
			O2C9yRDM4pJ = value;
		}
	}

	public double SumMy_SLS
	{
		[CompilerGenerated]
		get
		{
			return q6y9yJQM1mG;
		}
		[CompilerGenerated]
		set
		{
			q6y9yJQM1mG = value;
		}
	}

	public double SumN_ULS
	{
		[CompilerGenerated]
		get
		{
			return ReM9yDmRAUj;
		}
		[CompilerGenerated]
		set
		{
			ReM9yDmRAUj = value;
		}
	}

	public double SumMx_ULS
	{
		[CompilerGenerated]
		get
		{
			return jyg9ybrwjPf;
		}
		[CompilerGenerated]
		set
		{
			jyg9ybrwjPf = value;
		}
	}

	public double SumMy_ULS
	{
		[CompilerGenerated]
		get
		{
			return LnJ9yvOkZp6;
		}
		[CompilerGenerated]
		set
		{
			LnJ9yvOkZp6 = value;
		}
	}

	public double ptb
	{
		[CompilerGenerated]
		get
		{
			return fnN9yBkI1rA;
		}
		[CompilerGenerated]
		set
		{
			fnN9yBkI1rA = value;
		}
	}

	public double pmax
	{
		[CompilerGenerated]
		get
		{
			return yuU9yGx64ea;
		}
		[CompilerGenerated]
		set
		{
			yuU9yGx64ea = value;
		}
	}

	public double pmin
	{
		[CompilerGenerated]
		get
		{
			return MkS9yhSfvhf;
		}
		[CompilerGenerated]
		set
		{
			MkS9yhSfvhf = value;
		}
	}

	public double pmax_ULS
	{
		[CompilerGenerated]
		get
		{
			return CHo9ywCe2Ti;
		}
		[CompilerGenerated]
		set
		{
			CHo9ywCe2Ti = value;
		}
	}

	public double Nct_TH1
	{
		[CompilerGenerated]
		get
		{
			return OOx9yQ6M2P9;
		}
		[CompilerGenerated]
		set
		{
			OOx9yQ6M2P9 = value;
		}
	}

	public double Nkt_TH1
	{
		[CompilerGenerated]
		get
		{
			return U1o9y6m4GYq;
		}
		[CompilerGenerated]
		set
		{
			U1o9y6m4GYq = value;
		}
	}

	public double Nct_TH2_max
	{
		[CompilerGenerated]
		get
		{
			return sVC9yrCH0S1;
		}
		[CompilerGenerated]
		set
		{
			sVC9yrCH0S1 = value;
		}
	}

	public double Nkt_TH2
	{
		[CompilerGenerated]
		get
		{
			return kUX9yXsudQ1;
		}
		[CompilerGenerated]
		set
		{
			kUX9yXsudQ1 = value;
		}
	}

	[XmlIgnore]
	public Dictionary<string, double> TH2_DC
	{
		[CompilerGenerated]
		get
		{
			return TpV9y0n81pE;
		}
		[CompilerGenerated]
		set
		{
			TpV9y0n81pE = value;
		}
	}

	public double Hct
	{
		[CompilerGenerated]
		get
		{
			return SLp9y2PnNK0;
		}
		[CompilerGenerated]
		set
		{
			SLp9y2PnNK0 = value;
		}
	}

	public double Hmax
	{
		[CompilerGenerated]
		get
		{
			return lBd9yfE96uD;
		}
		[CompilerGenerated]
		set
		{
			lBd9yfE96uD = value;
		}
	}

	public double k_sliding
	{
		[CompilerGenerated]
		get
		{
			return OGI9yIBIYW4;
		}
		[CompilerGenerated]
		set
		{
			OGI9yIBIYW4 = value;
		}
	}

	public double Mcl_x
	{
		[CompilerGenerated]
		get
		{
			return rgQ9yykYsDK;
		}
		[CompilerGenerated]
		set
		{
			rgQ9yykYsDK = value;
		}
	}

	public double M_latt_x
	{
		[CompilerGenerated]
		get
		{
			return hn69ySfBw6H;
		}
		[CompilerGenerated]
		set
		{
			hn69ySfBw6H = value;
		}
	}

	public double ki_x
	{
		[CompilerGenerated]
		get
		{
			return cvC9yWZExWk;
		}
		[CompilerGenerated]
		set
		{
			cvC9yWZExWk = value;
		}
	}

	public double Mcl_y
	{
		[CompilerGenerated]
		get
		{
			return SSD9y8C4GKd;
		}
		[CompilerGenerated]
		set
		{
			SSD9y8C4GKd = value;
		}
	}

	public double M_latt_y
	{
		[CompilerGenerated]
		get
		{
			return jZh9y5vbm5k;
		}
		[CompilerGenerated]
		set
		{
			jZh9y5vbm5k = value;
		}
	}

	public double ki_y
	{
		[CompilerGenerated]
		get
		{
			return ds19yuoZN4o;
		}
		[CompilerGenerated]
		set
		{
			ds19yuoZN4o = value;
		}
	}

	public double My_design
	{
		[CompilerGenerated]
		get
		{
			return bus9y1bhQKi;
		}
		[CompilerGenerated]
		set
		{
			bus9y1bhQKi = value;
		}
	}

	public double Mx_design
	{
		[CompilerGenerated]
		get
		{
			return xCS9y7x3B5v;
		}
		[CompilerGenerated]
		set
		{
			xCS9y7x3B5v = value;
		}
	}

	public double As_req_x
	{
		[CompilerGenerated]
		get
		{
			return tFk9yOo4Kbr;
		}
		[CompilerGenerated]
		set
		{
			tFk9yOo4Kbr = value;
		}
	}

	public double As_req_y
	{
		[CompilerGenerated]
		get
		{
			return anM9yqSL1l8;
		}
		[CompilerGenerated]
		set
		{
			anM9yqSL1l8 = value;
		}
	}

	public RobotPadSteelBar Chosen_x
	{
		[CompilerGenerated]
		get
		{
			return Kd59ygIMfMe;
		}
		[CompilerGenerated]
		set
		{
			Kd59ygIMfMe = value;
		}
	}

	public RobotPadSteelBar Chosen_y
	{
		[CompilerGenerated]
		get
		{
			return PSf9yaFsRvL;
		}
		[CompilerGenerated]
		set
		{
			PSf9yaFsRvL = value;
		}
	}

	public List<RobotPadSettlementLayerRow> SettlementLayers
	{
		[CompilerGenerated]
		get
		{
			return Y9I9yKB5YnF;
		}
		[CompilerGenerated]
		set
		{
			Y9I9yKB5YnF = value;
		}
	}

	public double TotalSettlement_cm => SettlementLayers.Sum((RobotPadSettlementLayerRow x) => x.S_i_cm);

	public double L_B_ratio
	{
		get
		{
			if (!(Math.Min(Config?.Lx_m ?? 1.0, Config?.Ly_m ?? 1.0) <= 0.0))
			{
				return Math.Max(Config?.Lx_m ?? 1.0, Config?.Ly_m ?? 1.0) / Math.Min(Config?.Lx_m ?? 1.0, Config?.Ly_m ?? 1.0);
			}
			return 1.0;
		}
	}

	public List<RobotPadCheckResult> AllChecks
	{
		[CompilerGenerated]
		get
		{
			return W639yE8fFv1;
		}
		[CompilerGenerated]
		set
		{
			W639yE8fFv1 = value;
		}
	}

	public bool AllPass
	{
		get
		{
			if (AllChecks != null && AllChecks.Any())
			{
				return AllChecks.All((RobotPadCheckResult c) => c.Pass);
			}
			return false;
		}
	}

	internal static bool o8YgOcQzIgJ6v0783YLs()
	{
		return oBt5I6QzfXGcn2xFIEb6 == null;
	}
}
