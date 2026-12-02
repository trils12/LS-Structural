namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

public class SlabOptimizationResult
{
	internal static object YTfbryQp6hfQrRO6IZIk;

	public SlabDesignResult Design { get; set; }

	public string LayoutName { get; set; }

	public double As_prov { get; set; }

	public double Ratio
	{
		get
		{
			if (!(Design.As_req <= 0.0))
			{
				return As_prov / Design.As_req;
			}
			return double.PositiveInfinity;
		}
	}

	internal static bool UZkGJHQprmkr37JFHB9X()
	{
		return YTfbryQp6hfQrRO6IZIk == null;
	}
}
