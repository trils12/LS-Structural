using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

public class FootingConfig
{
	private static object mLdw6Z6nerN3j8932GHc;

	public double Lx_mm { get; set; }

	public double Ly_mm { get; set; }

	public double Hr_mm { get; set; }

	public double Df_mm { get; set; }

	public double bc_mm { get; set; }

	public double hc_mm { get; set; }

	public double Cover_mm { get; set; }

	public double ex_mm { get; set; }

	public double ey_mm { get; set; }

	public double Rb_MPa { get; set; }

	public double Rbt_MPa { get; set; }

	public double Rs_MPa { get; set; }

	public double GammaII { get; set; }

	public double GammaII_top { get; set; }

	public double GammaTB { get; set; }

	public double cII { get; set; }

	public double PhiII_deg { get; set; }

	public double m1 { get; set; }

	public double m2 { get; set; }

	public double ktc { get; set; }

	public double Zwt_mm { get; set; }

	public double ho_basement_mm { get; set; }

	public bool UseAssumedRtc { get; set; }

	public double AssumedRtc_kN_m2 { get; set; } = 150.0;

	public List<SteelBar> PreferredBars { get; set; } = new List<SteelBar>();

	public ObservableCollection<SoilLayer> SoilProfile { get; set; } = new ObservableCollection<SoilLayer>();

	public double S_limit_cm { get; set; } = 8.0;

	public double ho_m
	{
		get
		{
			return (Hr_mm - Cover_mm) / 1000.0;
		}
		set
		{
		}
	}

	public double Hr_m
	{
		get
		{
			return Hr_mm / 1000.0;
		}
		set
		{
			Hr_mm = value * 1000.0;
		}
	}

	public double ex_m
	{
		get
		{
			return ex_mm / 1000.0;
		}
		set
		{
			ex_mm = value * 1000.0;
		}
	}

	public double ey_m
	{
		get
		{
			return ey_mm / 1000.0;
		}
		set
		{
			ey_mm = value * 1000.0;
		}
	}

	public double Lx_m
	{
		get
		{
			return Lx_mm / 1000.0;
		}
		set
		{
			Lx_mm = value * 1000.0;
		}
	}

	public double Ly_m
	{
		get
		{
			return Ly_mm / 1000.0;
		}
		set
		{
			Ly_mm = value * 1000.0;
		}
	}

	public double Af_m2 => Lx_m * Ly_m;

	public double Wx_m3 => Lx_m * Lx_m * Ly_m / 6.0;

	public double Wy_m3 => Lx_m * Ly_m * Ly_m / 6.0;

	public double Df_m
	{
		get
		{
			return Df_mm / 1000.0;
		}
		set
		{
			Df_mm = value * 1000.0;
		}
	}

	public double bc_m
	{
		get
		{
			return bc_mm / 1000.0;
		}
		set
		{
			bc_mm = value * 1000.0;
		}
	}

	public double hc_m
	{
		get
		{
			return hc_mm / 1000.0;
		}
		set
		{
			hc_mm = value * 1000.0;
		}
	}

	public double Zwt_m
	{
		get
		{
			return Zwt_mm / 1000.0;
		}
		set
		{
			Zwt_mm = value * 1000.0;
		}
	}

	public double ho_basement_m
	{
		get
		{
			return ho_basement_mm / 1000.0;
		}
		set
		{
			ho_basement_mm = value * 1000.0;
		}
	}

	public FootingConfig()
	{
		SoilProfile.Add(new SoilLayer
		{
			Id = 1,
			Name = "Lớp 1",
			BottomDepth_m = 2.0,
			Gamma_T_m3 = 1.8,
			GammaSat_T_m3 = 1.806,
			Phi_deg = 10.0,
			c_kG_cm2 = 0.18,
			E_kG_cm2 = 86.5
		});
		SoilProfile.Add(new SoilLayer
		{
			Id = 2,
			Name = "Lớp 2",
			BottomDepth_m = 4.0,
			Gamma_T_m3 = 1.8,
			GammaSat_T_m3 = 1.806,
			Phi_deg = 10.0,
			c_kG_cm2 = 0.18,
			E_kG_cm2 = 86.5
		});
		SoilProfile.Add(new SoilLayer
		{
			Id = 3,
			Name = "Lớp 3",
			BottomDepth_m = 6.0,
			Gamma_T_m3 = 1.8,
			GammaSat_T_m3 = 1.806,
			Phi_deg = 10.0,
			c_kG_cm2 = 0.18,
			E_kG_cm2 = 86.5
		});
	}

	public FootingConfig Clone()
	{
		FootingConfig footingConfig = (FootingConfig)MemberwiseClone();
		footingConfig.PreferredBars = new List<SteelBar>(PreferredBars);
		footingConfig.SoilProfile = new ObservableCollection<SoilLayer>(SoilProfile.Select((SoilLayer s) => s.Clone()));
		return footingConfig;
	}

	internal static bool GEx7x16nlnSh3AeS0bQO()
	{
		return mLdw6Z6nerN3j8932GHc == null;
	}
}
