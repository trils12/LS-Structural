using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal class SteelGradeChecker
{
	internal static object efDoplQpMcPhcmjwEPpV;

	public SlabCheckResult THv9h7WHBbT(EtabsForceResult etabsForceResult_0, EtabsForceResult etabsForceResult_1, EtabsForceResult etabsForceResult_2, SlabDetailingConfig slabDetailingConfig_0, SlabComboConfig slabComboConfig_0, SlabMaterial slabMaterial_0, SlabOptimizationResult slabOptimizationResult_0, SlabOptimizationResult slabOptimizationResult_1)
	{
		SlabCheckResult slabCheckResult = new SlabCheckResult
		{
			StripData = etabsForceResult_0,
			CrackLimit = slabDetailingConfig_0.CrackLimitShort,
			CrackLimitLong = slabDetailingConfig_0.CrackLimitLong,
			DeflectionLimit = -1.0
		};
		slabCheckResult.DeflectionShort = -1.0;
		slabCheckResult.DeflectionLong = -1.0;
		if (slabComboConfig_0.CalculateCrack)
		{
			Enum.TryParse<ConcreteGrade>(slabMaterial_0.ConcreteGrade, out var result);
			string text = slabMaterial_0.SteelGradeMain.Replace("-", "");
			if (text == "CB240T")
			{
				text = "CB240T";
			}
			Enum.TryParse<RebarGrade>(text, out var result2);
			double num = ((slabOptimizationResult_0.Design.H0 == 0.0) ? slabDetailingConfig_0.CoverTop : (etabsForceResult_0.StripThickness - slabOptimizationResult_0.Design.H0));
			BeamDesignInput beamDesignInput = new BeamDesignInput
			{
				Width = etabsForceResult_0.StripWidth * 1000.0,
				Height = etabsForceResult_0.StripThickness,
				Cover = num,
				ConcreteGrade = result,
				LongitudinalRebarGrade = result2,
				LongitudinalBarDiameter = tQg9hOAGi0C(slabOptimizationResult_0.LayoutName),
				MomentServiceS = ((etabsForceResult_1 != null && !(etabsForceResult_1.NegativeMoment >= 0.0)) ? Math.Abs(etabsForceResult_1.NegativeMoment) : 0.0),
				MomentServiceL = ((etabsForceResult_2 == null || etabsForceResult_2.NegativeMoment >= 0.0) ? 0.0 : Math.Abs(etabsForceResult_2.NegativeMoment))
			};
			double asProvided = slabOptimizationResult_0.As_prov * (beamDesignInput.Width / 1000.0) / 100.0;
			CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(beamDesignInput, asProvided, 0.0, num, num);
			double num2 = ((slabOptimizationResult_1.Design.H0 == 0.0) ? slabDetailingConfig_0.CoverBot : (etabsForceResult_0.StripThickness - slabOptimizationResult_1.Design.H0));
			BeamDesignInput beamDesignInput2 = new BeamDesignInput
			{
				Width = etabsForceResult_0.StripWidth * 1000.0,
				Height = etabsForceResult_0.StripThickness,
				Cover = num2,
				ConcreteGrade = result,
				LongitudinalRebarGrade = result2,
				LongitudinalBarDiameter = tQg9hOAGi0C(slabOptimizationResult_1.LayoutName),
				MomentServiceS = ((etabsForceResult_1 == null || etabsForceResult_1.PositiveMoment <= 0.0) ? 0.0 : etabsForceResult_1.PositiveMoment),
				MomentServiceL = ((etabsForceResult_2 != null && !(etabsForceResult_2.PositiveMoment <= 0.0)) ? etabsForceResult_2.PositiveMoment : 0.0)
			};
			double asProvided2 = slabOptimizationResult_1.As_prov * (beamDesignInput2.Width / 1000.0) / 100.0;
			CrackCheckResult crackCheckResult2 = BeamCrackCalculator.Calculate(beamDesignInput2, asProvided2, 0.0, num2, num2);
			double acrcShort = crackCheckResult.AcrcShort;
			double acrcLong = crackCheckResult.AcrcLong;
			double acrcShort2 = crackCheckResult2.AcrcShort;
			double acrcLong2 = crackCheckResult2.AcrcLong;
			double num3 = Math.Max(acrcShort, acrcShort2);
			double num4 = Math.Max(acrcLong, acrcLong2);
			slabCheckResult.CrackWidth = num3;
			slabCheckResult.CrackWidthLong = num4;
			slabCheckResult.SigmaS = Math.Max(crackCheckResult.SigmaS, crackCheckResult2.SigmaS);
			if (!((num3 <= slabDetailingConfig_0.CrackLimitShort) & (num4 <= slabDetailingConfig_0.CrackLimitLong)))
			{
				slabCheckResult.Conclusion = "KHÔNG ĐẠT";
			}
			else
			{
				slabCheckResult.Conclusion = "ĐẠT";
			}
			return slabCheckResult;
		}
		slabCheckResult.CrackWidth = 0.0;
		slabCheckResult.SigmaS = 0.0;
		slabCheckResult.Conclusion = "-";
		return slabCheckResult;
	}

	[CompilerGenerated]
	internal static double tQg9hOAGi0C(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return 10.0;
		}
		string[] array = string_0.Split('a', 'A');
		if (array.Length != 0 && double.TryParse(array[0], out var result))
		{
			return result;
		}
		return 10.0;
	}

	internal static bool JiYN68Qp9q2k3jlP1HuS()
	{
		return efDoplQpMcPhcmjwEPpV == null;
	}
}
