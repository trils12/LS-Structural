namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

public class SettlementLayerRow
{
	private static object Jb3APP6nBw5S44Dsajvj;

	public int LayerId { get; set; }

	public double z_m { get; set; }

	public double TwoZ_B { get; set; }

	public double K0 { get; set; }

	public double SigmaBt_kN_m2 { get; set; }

	public double SigmaGl_kN_m2 { get; set; }

	public double S_i_cm { get; set; }

	public double E_i_kN_m2 { get; set; }

	public double Hi_m { get; set; }

	public double Gamma_i_kN_m3 { get; set; }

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

	internal static bool bpO9Iy6nGxddqhDLSq1p()
	{
		return Jb3APP6nBw5S44Dsajvj == null;
	}
}
