using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public static class MaterialPropertyTables
{
	private static Dictionary<ConcreteGrade, ConcreteProperties>? U5yjItouDci;

	private static Dictionary<RebarGrade, RebarProperties>? UXqjIzViChn;

	private static object zPZUbL68tTWWoLYtFrZI;

	private static Dictionary<ConcreteGrade, ConcreteProperties> asajI4q6ckm()
	{
		if (U5yjItouDci == null)
		{
			U5yjItouDci = new Dictionary<ConcreteGrade, ConcreteProperties>
			{
				{
					ConcreteGrade.B15,
					new ConcreteProperties
					{
						Rb = 8.5,
						Rbt = 0.75,
						RbtSer = 1.1,
						Eb = 24000.0,
						PhiCreep = 3.4,
						Rbn = 11.0,
						GammaB2 = 0.9
					}
				},
				{
					ConcreteGrade.B20,
					new ConcreteProperties
					{
						Rb = 11.5,
						Rbt = 0.9,
						RbtSer = 1.35,
						Eb = 27500.0,
						PhiCreep = 2.8,
						Rbn = 15.0,
						GammaB2 = 0.9
					}
				},
				{
					ConcreteGrade.B22_5,
					new ConcreteProperties
					{
						Rb = 13.0,
						Rbt = 0.975,
						RbtSer = 1.45,
						Eb = 28500.0,
						PhiCreep = 2.6,
						Rbn = 16.5,
						GammaB2 = 0.9
					}
				},
				{
					ConcreteGrade.B25,
					new ConcreteProperties
					{
						Rb = 14.5,
						Rbt = 1.05,
						RbtSer = 1.55,
						Eb = 30000.0,
						PhiCreep = 2.8,
						Rbn = 18.5,
						GammaB2 = 0.9
					}
				},
				{
					ConcreteGrade.B30,
					new ConcreteProperties
					{
						Rb = 17.0,
						Rbt = 1.15,
						RbtSer = 1.75,
						Eb = 32500.0,
						PhiCreep = 2.6,
						Rbn = 22.0,
						GammaB2 = 0.9
					}
				},
				{
					ConcreteGrade.B35,
					new ConcreteProperties
					{
						Rb = 19.5,
						Rbt = 1.3,
						RbtSer = 1.95,
						Eb = 34500.0,
						PhiCreep = 2.5,
						Rbn = 25.5,
						GammaB2 = 0.9
					}
				},
				{
					ConcreteGrade.B40,
					new ConcreteProperties
					{
						Rb = 22.0,
						Rbt = 1.4,
						RbtSer = 2.1,
						Eb = 36000.0,
						PhiCreep = 2.3,
						Rbn = 29.0,
						GammaB2 = 0.9
					}
				},
				{
					ConcreteGrade.B45,
					new ConcreteProperties
					{
						Rb = 25.0,
						Rbt = 1.5,
						RbtSer = 2.25,
						Eb = 37500.0,
						PhiCreep = 2.2,
						Rbn = 32.0,
						GammaB2 = 0.85
					}
				},
				{
					ConcreteGrade.B50,
					new ConcreteProperties
					{
						Rb = 27.5,
						Rbt = 1.6,
						RbtSer = 2.45,
						Eb = 39000.0,
						PhiCreep = 2.0,
						Rbn = 36.0,
						GammaB2 = 0.85
					}
				},
				{
					ConcreteGrade.B55,
					new ConcreteProperties
					{
						Rb = 30.0,
						Rbt = 1.7,
						RbtSer = 2.6,
						Eb = 39500.0,
						PhiCreep = 1.9,
						Rbn = 39.5,
						GammaB2 = 0.85
					}
				},
				{
					ConcreteGrade.B60,
					new ConcreteProperties
					{
						Rb = 33.0,
						Rbt = 1.8,
						RbtSer = 2.75,
						Eb = 40000.0,
						PhiCreep = 1.8,
						Rbn = 43.0,
						GammaB2 = 0.85
					}
				}
			};
			return U5yjItouDci;
		}
		return U5yjItouDci;
	}

	private static Dictionary<RebarGrade, RebarProperties> xb0jIo0A8kN()
	{
		if (UXqjIzViChn == null)
		{
			UXqjIzViChn = new Dictionary<RebarGrade, RebarProperties>
			{
				{
					RebarGrade.CB240T,
					new RebarProperties
					{
						Rs = 210.0,
						Rsc = 210.0,
						Rsw = 170.0,
						Es = 200000.0,
						XiR = 0.615
					}
				},
				{
					RebarGrade.CB300T,
					new RebarProperties
					{
						Rs = 260.0,
						Rsc = 260.0,
						Rsw = 210.0,
						Es = 200000.0,
						XiR = 0.583
					}
				},
				{
					RebarGrade.CB300V,
					new RebarProperties
					{
						Rs = 260.0,
						Rsc = 260.0,
						Rsw = 210.0,
						Es = 200000.0,
						XiR = 0.583
					}
				},
				{
					RebarGrade.CB400V,
					new RebarProperties
					{
						Rs = 350.0,
						Rsc = 350.0,
						Rsw = 280.0,
						Es = 200000.0,
						XiR = 0.533
					}
				},
				{
					RebarGrade.CB500V,
					new RebarProperties
					{
						Rs = 435.0,
						Rsc = 400.0,
						Rsw = 300.0,
						Es = 200000.0,
						XiR = 0.493
					}
				}
			};
			return UXqjIzViChn;
		}
		return UXqjIzViChn;
	}

	public static ConcreteProperties GetConcrete(ConcreteGrade grade)
	{
		ConcreteProperties concreteProperties = asajI4q6ckm()[grade];
		double num = LicenseGuard.jK3nYGp4aqf();
		if (num != 1.0)
		{
			return new ConcreteProperties
			{
				Rb = concreteProperties.Rb * num,
				Rbn = concreteProperties.Rbn * num,
				Rbt = concreteProperties.Rbt * num,
				RbtSer = concreteProperties.RbtSer * num,
				Eb = concreteProperties.Eb,
				PhiCreep = concreteProperties.PhiCreep,
				GammaB2 = concreteProperties.GammaB2
			};
		}
		return concreteProperties;
	}

	public static RebarProperties yBfjIkkTI0I(RebarGrade rebarGrade_0)
	{
		RebarProperties b05F6bjIu0jYBC0XB7u3 = xb0jIo0A8kN()[rebarGrade_0];
		double num = LicenseGuard.jK3nYGp4aqf();
		if (num != 1.0)
		{
			return new RebarProperties
			{
				Rs = b05F6bjIu0jYBC0XB7u3.Rs * num,
				Rsc = b05F6bjIu0jYBC0XB7u3.Rsc * num,
				Rsw = b05F6bjIu0jYBC0XB7u3.Rsw * num,
				Es = b05F6bjIu0jYBC0XB7u3.Es,
				XiR = b05F6bjIu0jYBC0XB7u3.XiR
			};
		}
		return b05F6bjIu0jYBC0XB7u3;
	}

	public static double EwWjIAkehgE(ConcreteGrade concreteGrade_0)
	{
		return 0.85 * GetConcrete(concreteGrade_0).Eb;
	}

	public static double nxsjIFTDXco(ConcreteGrade concreteGrade_0)
	{
		ConcreteProperties concrete = GetConcrete(concreteGrade_0);
		return concrete.Eb / (1.0 + concrete.PhiCreep);
	}

	public static double uBYjIYi7kRQ(RebarGrade rebarGrade_0)
	{
		double xiR = yBfjIkkTI0I(rebarGrade_0).XiR;
		return xiR * (1.0 - 0.5 * xiR);
	}

	public static double iiujIddLFO3(double double_0)
	{
		if (double_0 > 6000.0)
		{
			if (double_0 > 7500.0)
			{
				return double_0 / 300.0;
			}
			return double_0 / 250.0;
		}
		return double_0 / 200.0;
	}

	public static double nh8jIptiMR1(BeamBoundaryCondition beamBoundaryCondition_0)
	{
		return beamBoundaryCondition_0 switch
		{
			BeamBoundaryCondition.ContinuousBeam => 1.0 / 12.0, 
			BeamBoundaryCondition.SimpleSupport => 5.0 / 48.0, 
			BeamBoundaryCondition.FixedBothEnds => 0.0625, 
			BeamBoundaryCondition.CantileverUniform => 0.125, 
			_ => 5.0 / 48.0, 
		};
	}

	internal static bool iMvlA368zMNB2P63iheb()
	{
		return zPZUbL68tTWWoLYtFrZI == null;
	}
}
