namespace HtStructural.Addin.ViewModels;

public class DimColumnSettingData
{
	private static object BjKwZxwx75lYGyFZm7dq;

	public string DimensionType { get; set; }

	public double DistanceToColumn { get; set; }

	public double DistanceBetweenRows { get; set; }

	public string Direction { get; set; }

	public bool CreateTotalDimension { get; set; }

	public bool AutoMoveSmallDimText { get; set; } = true;

	public double TextOffsetFactor { get; set; } = 0.5;

	public double TextMoveThreshold { get; set; } = 1.5;

	public bool DimColumns { get; set; } = true;

	public bool DimWalls { get; set; } = true;

	public bool? DimLeft { get; set; }

	public bool? DimRight { get; set; }

	public bool? DimTop { get; set; }

	public bool? DimBottom { get; set; }

	internal static bool bmdR7PwxO5ABYbViphX6()
	{
		return BjKwZxwx75lYGyFZm7dq == null;
	}
}
