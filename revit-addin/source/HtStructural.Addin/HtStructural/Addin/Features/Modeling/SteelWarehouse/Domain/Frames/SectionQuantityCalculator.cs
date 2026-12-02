using System;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class SectionQuantityCalculator
{
	private static object GIjLEAQOQg5PsYOCoQRf;

	public static SectionQuantity Calculate(object section, double centerlineLengthMm, bool includeEndFaces)
	{
		if (section == null)
		{
			throw new ArgumentNullException("section");
		}
		GeometryTolerance.eLxM5zHxem3(centerlineLengthMm, "centerlineLengthMm");
		if (centerlineLengthMm > 0.001)
		{
			double num = ((SectionDefinition)section).cMVhhNGB6QN(0.0);
			double num2 = ((SectionDefinition)section).cMVhhNGB6QN(1.0);
			double num3 = (num + num2) * 0.5 * centerlineLengthMm;
			double double_ = num3 / 1000000000.0 * ((SectionDefinition)section).DensityKgPerCubicMeter;
			double num4 = MqOM82jXacN((WeldedSectionDefinition)section, ((WeldedSectionDefinition)section).Start);
			double num5 = MqOM82jXacN((WeldedSectionDefinition)section, ((WeldedSectionDefinition)section).End);
			double num6 = (num4 + num5) * 0.5 * centerlineLengthMm;
			if (includeEndFaces)
			{
				num6 += num + num2;
			}
			return new SectionQuantity(centerlineLengthMm, num3, double_, num6 / 1000000.0);
		}
		throw new ArgumentOutOfRangeException("centerlineLengthMm");
	}

	private static double MqOM82jXacN(WeldedSectionDefinition weldedSectionDefinition_0, SectionEndDimensions sectionEndDimensions_0)
	{
		double num = sectionEndDimensions_0.DepthMm - weldedSectionDefinition_0.TopFlangeThicknessMm - weldedSectionDefinition_0.BottomFlangeThicknessMm;
		return 2.0 * sectionEndDimensions_0.TopFlangeWidthMm + 2.0 * sectionEndDimensions_0.BottomFlangeWidthMm - 2.0 * weldedSectionDefinition_0.WebThicknessMm + 2.0 * num + 2.0 * weldedSectionDefinition_0.TopFlangeThicknessMm + 2.0 * weldedSectionDefinition_0.BottomFlangeThicknessMm;
	}

	internal static bool j79k27QO6mIZr6qPRcow()
	{
		return GIjLEAQOQg5PsYOCoQRf == null;
	}
}
