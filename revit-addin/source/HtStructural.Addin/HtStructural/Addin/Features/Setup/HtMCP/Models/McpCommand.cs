using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Setup.HtMCP.Models;

public class McpCommand
{
	private static object o6daSWwOcmNdwtU1v8Bw;

	public string RequestId { get; set; }

	public string Action { get; set; }

	public string AgentId { get; set; }

	public string AgentLabel { get; set; }

	[JsonProperty("agent_id")]
	private string AgentIdSnakeCase
	{
		set
		{
			if (string.IsNullOrWhiteSpace(AgentId))
			{
				AgentId = value;
			}
		}
	}

	[JsonProperty("agent_label")]
	private string AgentLabelSnakeCase
	{
		set
		{
			if (string.IsNullOrWhiteSpace(AgentLabel))
			{
				AgentLabel = value;
			}
		}
	}

	[JsonProperty("Params")]
	public JObject Params { get; set; }

	[JsonProperty("Parameters")]
	private JObject Parameters
	{
		set
		{
			if (Params == null)
			{
				Params = value;
			}
		}
	}

	internal static bool ulmr21wOT3ERYfJfAld5()
	{
		return o6daSWwOcmNdwtU1v8Bw == null;
	}
}
