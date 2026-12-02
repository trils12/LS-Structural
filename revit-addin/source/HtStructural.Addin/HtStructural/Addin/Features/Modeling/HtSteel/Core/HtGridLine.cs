using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.HtSteel.Core;

public sealed class HtGridLine
{
	internal static object Jo2vCTQ5LpLNufTSTXUM;

	public string Name { get; set; } = string.Empty;

	[JsonIgnore]
	public string Label
	{
		get
		{
			return Name;
		}
		set
		{
			Name = value;
		}
	}

	public HtPoint3 Start { get; set; } = new HtPoint3();

	public HtPoint3 End { get; set; } = new HtPoint3();

	internal static bool EC4wiMQ5CEmKDOCQGPVP()
	{
		return Jo2vCTQ5LpLNufTSTXUM == null;
	}
}
