using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

public class FootingResult
{
	internal static object XSF0pv6njZPkpRuMV07R;

	public string NodeId { get; set; }

	public string FootingId { get; set; }

	public FootingConfig Config { get; set; }

	public double R_kN_m2 { get; set; }

	public double R_12_kN_m2 => R_kN_m2 * 1.2;

	public RtcDetailResult RtcDetail { get; set; }

	public ForceSet UlsForce { get; set; }

	public ForceSet SlsForce { get; set; }

	public double SumN_SLS { get; set; }

	public double SumMx_SLS { get; set; }

	public double SumMy_SLS { get; set; }

	public double SumN_ULS { get; set; }

	public double SumMx_ULS { get; set; }

	public double SumMy_ULS { get; set; }

	public double ptb { get; set; }

	public double pmax { get; set; }

	public double pmin { get; set; }

	public double pmax_ULS { get; set; }

	public double Nct_TH1 { get; set; }

	public double Nkt_TH1 { get; set; }

	public double Nct_TH2_max { get; set; }

	public double Nkt_TH2 { get; set; }

	public Dictionary<string, double> TH2_DC { get; set; } = new Dictionary<string, double>();

	public double Hct { get; set; }

	public double Hmax { get; set; }

	public double k_sliding { get; set; }

	public double Mcl_x { get; set; }

	public double M_latt_x { get; set; }

	public double ki_x { get; set; }

	public double Mcl_y { get; set; }

	public double M_latt_y { get; set; }

	public double ki_y { get; set; }

	public double My_design { get; set; }

	public double Mx_design { get; set; }

	public double As_req_x { get; set; }

	public double As_req_y { get; set; }

	public SteelBar Chosen_x { get; set; }

	public SteelBar Chosen_y { get; set; }

	public List<SettlementLayerRow> SettlementLayers { get; set; } = new List<SettlementLayerRow>();

	public double TotalSettlement_cm => SettlementLayers.Sum((SettlementLayerRow x) => x.S_i_cm);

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

	public List<CheckResult> AllChecks { get; set; } = new List<CheckResult>();

	public bool AllPass
	{
		get
		{
			if (AllChecks == null || !AllChecks.Any())
			{
				return false;
			}
			return AllChecks.All((CheckResult c) => c.Pass);
		}
	}

	internal static bool XoHSj06nNX2xIxS4SgNh()
	{
		return XSF0pv6njZPkpRuMV07R == null;
	}
}
