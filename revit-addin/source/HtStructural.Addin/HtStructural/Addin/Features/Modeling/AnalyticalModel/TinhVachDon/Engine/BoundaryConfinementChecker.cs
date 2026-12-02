using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public static class BoundaryConfinementChecker
{
	internal static object cSchKd6gn98wSoTB5ace;

	public static BoundaryConfinementResult Check(double wallLengthLw, double wallThicknessT, double neutralAxisDepthC, double maxConcreteStressMpa, double concreteRbMpa, double minLongitudinalBarDia, double maxLongitudinalBarDia, double providedBoundaryLength, double providedStirrupSpacing, double providedStirrupDia)
	{
		BoundaryConfinementResult boundaryConfinementResult2 = new BoundaryConfinementResult
		{
			NeutralAxisDepthC = neutralAxisDepthC,
			CriticalC = 0.15 * wallLengthLw,
			MaxConcreteStress = maxConcreteStressMpa,
			StressThreshold = 0.15 * concreteRbMpa,
			ProvidedBoundaryLength = providedBoundaryLength,
			ProvidedStirrupSpacing = providedStirrupSpacing,
			ProvidedStirrupDia = providedStirrupDia
		};
		bool flag = neutralAxisDepthC > boundaryConfinementResult2.CriticalC + 1E-06;
		bool flag2 = maxConcreteStressMpa > boundaryConfinementResult2.StressThreshold + 1E-06;
		boundaryConfinementResult2.IsConfinementRequired = flag | flag2;
		if (boundaryConfinementResult2.IsConfinementRequired)
		{
			double val = Math.Max(0.0, neutralAxisDepthC - 0.1 * wallLengthLw);
			double val2 = 0.15 * wallLengthLw;
			double val3 = 1.5 * wallThicknessT;
			boundaryConfinementResult2.RequiredBoundaryLength = Math.Max(val, Math.Max(val2, val3));
			double num = ((minLongitudinalBarDia <= 0.0) ? 16.0 : minLongitudinalBarDia);
			double num2 = ((maxLongitudinalBarDia <= 0.0) ? num : maxLongitudinalBarDia);
			boundaryConfinementResult2.MaxStirrupSpacing = Math.Min(8.0 * num, Math.Min(wallThicknessT / 2.0, 150.0));
			boundaryConfinementResult2.MinStirrupDia = Math.Max(8.0, 0.25 * num2);
			boundaryConfinementResult2.MaxCrosstieSpacing = Math.Min(2.0 * wallThicknessT, 400.0);
			boundaryConfinementResult2.MinCrosstieDensity = 4.0;
			boundaryConfinementResult2.MinCrosstieDia = 8.0;
			string value;
			if (flag & flag2)
			{
				value = "c > 0.15Lw va sigma_c > 0.15Rb";
			}
			else
			{
				value = ((!flag) ? "sigma_c > 0.15Rb" : "c > 0.15Lw");
			}
			boundaryConfinementResult2.Note = (boundaryConfinementResult2.Passed ? $"Bat buoc vung bien dac biet ({value}) -> Dat cau tao (lb >= {boundaryConfinementResult2.RequiredBoundaryLength:F0}mm, dai bo s <= {boundaryConfinementResult2.MaxStirrupSpacing:F0}mm)." : $"Bat buoc vung bien dac biet ({value}) -> Chua dat: lb_req = {boundaryConfinementResult2.RequiredBoundaryLength:F0}mm, sw_max = {boundaryConfinementResult2.MaxStirrupSpacing:F0}mm.");
			return boundaryConfinementResult2;
		}
		boundaryConfinementResult2.Note = "Khong bat buoc cau tao vung bien dac biet (c <= 0.15Lw va sigma_c <= 0.15Rb).";
		return boundaryConfinementResult2;
	}

	internal static bool wHGxEB6gsr9ATsRolqKO()
	{
		return cSchKd6gn98wSoTB5ace == null;
	}
}
