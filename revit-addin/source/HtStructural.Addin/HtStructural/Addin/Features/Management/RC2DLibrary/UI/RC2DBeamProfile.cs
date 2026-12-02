using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

public sealed class RC2DBeamProfile
{
	[CompilerGenerated]
	private string cWBLIVRFl7F = "";

	[CompilerGenerated]
	private string rMdLIngjgt7 = "";

	[CompilerGenerated]
	private List<RC2DComponent> cOhLIsoAMdJ = new List<RC2DComponent>();

	private static object zb1adXw5QPYrEOPiAW9o;

	[JsonProperty("profile_id")]
	public string Id
	{
		[CompilerGenerated]
		get
		{
			return cWBLIVRFl7F;
		}
		[CompilerGenerated]
		set
		{
			cWBLIVRFl7F = value;
		}
	}

	[JsonProperty("host_category")]
	public string HostCategory
	{
		[CompilerGenerated]
		get
		{
			return rMdLIngjgt7;
		}
		[CompilerGenerated]
		set
		{
			rMdLIngjgt7 = value;
		}
	}

	[JsonProperty("components")]
	public List<RC2DComponent> Components
	{
		[CompilerGenerated]
		get
		{
			return cOhLIsoAMdJ;
		}
		[CompilerGenerated]
		set
		{
			cOhLIsoAMdJ = value;
		}
	}

	internal static bool mTNihow56abDiqvHM9Oe()
	{
		return zb1adXw5QPYrEOPiAW9o == null;
	}
}
