namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

public class SoilLayer
{
	internal static object yxKLkY6nwWUrbEx9a6ho;

	public int Id { get; set; }

	public string Name { get; set; }

	public double BottomDepth_m { get; set; }

	public double Gamma_T_m3 { get; set; }

	public double GammaSat_T_m3 { get; set; }

	public double Phi_deg { get; set; }

	public double c_kG_cm2 { get; set; }

	public double E_kG_cm2 { get; set; }

	public double Gamma_kN_m3 => Gamma_T_m3 * 10.0;

	public double GammaSat_kN_m3 => GammaSat_T_m3 * 10.0;

	public double c_kN_m2 => c_kG_cm2 * 100.0;

	public double E_kN_m2 => E_kG_cm2 * 100.0;

	public SoilLayer Clone()
	{
		return (SoilLayer)MemberwiseClone();
	}

	internal static bool ohGXHa6nQ20y20pswvci()
	{
		return yxKLkY6nwWUrbEx9a6ho == null;
	}
}
