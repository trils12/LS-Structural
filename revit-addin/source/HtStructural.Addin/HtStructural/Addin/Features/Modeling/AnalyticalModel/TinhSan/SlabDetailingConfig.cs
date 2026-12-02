namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

public class SlabDetailingConfig
{
	private double _coverTop = 20.0;

	private double _coverBot = 20.0;

	internal static object ewZixbQpZBGYadRkivG6;

	public double Cover
	{
		get
		{
			return _coverTop;
		}
		set
		{
			_coverTop = value;
			_coverBot = value;
		}
	}

	public double CoverTop
	{
		get
		{
			return _coverTop;
		}
		set
		{
			_coverTop = value;
		}
	}

	public double CoverBot
	{
		get
		{
			return _coverBot;
		}
		set
		{
			_coverBot = value;
		}
	}

	public double SafetyFactorTop { get; set; } = 1.1;

	public double SafetyFactorBot { get; set; } = 1.1;

	public double CrackLimitLong { get; set; } = 0.3;

	public double CrackLimitShort { get; set; } = 0.4;

	public string Humidity { get; set; } = ">75";

	public SlabRebarLayer TopLayer { get; set; } = new SlabRebarLayer();

	public SlabRebarLayer BotLayer { get; set; } = new SlabRebarLayer();

	internal static bool OLsdmPQpP3PfRw3JGVdl()
	{
		return ewZixbQpZBGYadRkivG6 == null;
	}
}
