using System.Reflection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class ColumnThemeColorSet
{
	internal static object AjZNrs6JrUPaXrHny8ub;

	public string CanvasBackgroundHex { get; set; }

	public string GridLineHex { get; set; }

	public string GridBubbleFillHex { get; set; }

	public string GridBubbleBorderHex { get; set; }

	public string GridBubbleTextHex { get; set; }

	public string ColumnPassFillHex { get; set; }

	public string ColumnPassStrokeHex { get; set; }

	public string ColumnFailFillHex { get; set; }

	public string ColumnFailStrokeHex { get; set; }

	public string ColumnSelectedStrokeHex { get; set; }

	public string BeamLevelStrokeHex { get; set; }

	public string StirrupStrokeHex { get; set; }

	public string MainRebarFillHex { get; set; }

	public string CornerRebarFillHex { get; set; }

	public string DimensionLineHex { get; set; }

	public string SectionConcreteStrokeHex { get; set; }

	public string LabelBoxBackgroundHex { get; set; }

	public string LabelBoxBorderHex { get; set; }

	public string LabelPrimaryTextHex { get; set; }

	public string LabelDimensionTextHex { get; set; }

	public string LabelRebarTextHex { get; set; }

	public string ChartAxesHex { get; set; }

	public string ChartGridHex { get; set; }

	public string ChartCurveDesignHex { get; set; }

	public string ChartCurveNominalHex { get; set; }

	public string ChartCurveFsThresholdHex { get; set; }

	public string ChartNeutralAxisHex { get; set; }

	public string ChartDemandPassHex { get; set; }

	public string ChartDemandFailHex { get; set; }

	public static ColumnThemeColorSet CreateDarkDefault()
	{
		return new ColumnThemeColorSet
		{
			CanvasBackgroundHex = "#14151B",
			GridLineHex = "#2A3042",
			GridBubbleFillHex = "#182032",
			GridBubbleBorderHex = "#475569",
			GridBubbleTextHex = "#E2E8F0",
			ColumnPassFillHex = "#1E352A",
			ColumnPassStrokeHex = "#34D399",
			ColumnFailFillHex = "#421D23",
			ColumnFailStrokeHex = "#F87171",
			ColumnSelectedStrokeHex = "#FBBF24",
			BeamLevelStrokeHex = "#4682B4",
			StirrupStrokeHex = "#38BDF8",
			MainRebarFillHex = "#F87171",
			CornerRebarFillHex = "#EF4444",
			DimensionLineHex = "#94A3B8",
			SectionConcreteStrokeHex = "#38BDF8",
			LabelBoxBackgroundHex = "#1B2230",
			LabelBoxBorderHex = "#3B4963",
			LabelPrimaryTextHex = "#F1F5F9",
			LabelDimensionTextHex = "#CBD5E1",
			LabelRebarTextHex = "#FBBF24",
			ChartAxesHex = "#475569",
			ChartGridHex = "#232A3B",
			ChartCurveDesignHex = "#34D399",
			ChartCurveNominalHex = "#60A5FA",
			ChartCurveFsThresholdHex = "#F59E0B",
			ChartNeutralAxisHex = "#C084FC",
			ChartDemandPassHex = "#34D399",
			ChartDemandFailHex = "#F87171"
		};
	}

	public static ColumnThemeColorSet CreateWhiteDefault()
	{
		return new ColumnThemeColorSet
		{
			CanvasBackgroundHex = "#FFFFFF",
			GridLineHex = "#CBD5E1",
			GridBubbleFillHex = "#FFFFFF",
			GridBubbleBorderHex = "#64748B",
			GridBubbleTextHex = "#0F172A",
			ColumnPassFillHex = "#DCFCE7",
			ColumnPassStrokeHex = "#15803D",
			ColumnFailFillHex = "#FEE2E2",
			ColumnFailStrokeHex = "#B91C1C",
			ColumnSelectedStrokeHex = "#D97706",
			BeamLevelStrokeHex = "#2563EB",
			StirrupStrokeHex = "#0284C7",
			MainRebarFillHex = "#B91C1C",
			CornerRebarFillHex = "#991B1B",
			DimensionLineHex = "#334155",
			SectionConcreteStrokeHex = "#1E293B",
			LabelBoxBackgroundHex = "#FFFFFF",
			LabelBoxBorderHex = "#94A3B8",
			LabelPrimaryTextHex = "#0F172A",
			LabelDimensionTextHex = "#334155",
			LabelRebarTextHex = "#B45309",
			ChartAxesHex = "#475569",
			ChartGridHex = "#E2E8F0",
			ChartCurveDesignHex = "#059669",
			ChartCurveNominalHex = "#2563EB",
			ChartCurveFsThresholdHex = "#D97706",
			ChartNeutralAxisHex = "#7C3AED",
			ChartDemandPassHex = "#059669",
			ChartDemandFailHex = "#DC2626"
		};
	}

	public ColumnThemeColorSet Clone()
	{
		return (ColumnThemeColorSet)MemberwiseClone();
	}

	public void EnsureDefaults(bool isWhite)
	{
		ColumnThemeColorSet obj = (isWhite ? CreateWhiteDefault() : CreateDarkDefault());
		PropertyInfo[] properties = typeof(ColumnThemeColorSet).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.PropertyType == typeof(string) && propertyInfo.CanRead && propertyInfo.CanWrite && string.IsNullOrWhiteSpace(propertyInfo.GetValue(this, null) as string))
			{
				propertyInfo.SetValue(this, propertyInfo.GetValue(obj, null), null);
			}
		}
	}

	internal static bool J2jThL6JX5AEpMG4ajrX()
	{
		return AjZNrs6JrUPaXrHny8ub == null;
	}
}
