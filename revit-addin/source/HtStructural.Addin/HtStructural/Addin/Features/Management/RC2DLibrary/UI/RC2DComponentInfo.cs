using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

public sealed class RC2DComponentInfo
{
	[CompilerGenerated]
	private string aKTLfO1LKIC = "";

	[CompilerGenerated]
	private string Gh3Lfq6P8Hs = "";

	[CompilerGenerated]
	private string ENsLfgRpMrl = "";

	[CompilerGenerated]
	private string rkkLfa6O90A = "";

	[CompilerGenerated]
	private bool E1lLfKXs72y;

	[CompilerGenerated]
	private List<string> BDHLfE916BD = new List<string>();

	private static object u24iC1w5bkbXK2CjPeF2;

	[JsonProperty("code")]
	public string Code
	{
		[CompilerGenerated]
		get
		{
			return aKTLfO1LKIC;
		}
		[CompilerGenerated]
		set
		{
			aKTLfO1LKIC = value;
		}
	}

	[JsonProperty("family_name")]
	public string FamilyName
	{
		[CompilerGenerated]
		get
		{
			return Gh3Lfq6P8Hs;
		}
		[CompilerGenerated]
		set
		{
			Gh3Lfq6P8Hs = value;
		}
	}

	[JsonProperty("group")]
	public string Group
	{
		[CompilerGenerated]
		get
		{
			return ENsLfgRpMrl;
		}
		[CompilerGenerated]
		set
		{
			ENsLfgRpMrl = value;
		}
	}

	[JsonProperty("category")]
	public string Category
	{
		[CompilerGenerated]
		get
		{
			return rkkLfa6O90A;
		}
		[CompilerGenerated]
		set
		{
			rkkLfa6O90A = value;
		}
	}

	[JsonProperty("shared_nested")]
	public bool Shared
	{
		[CompilerGenerated]
		get
		{
			return E1lLfKXs72y;
		}
		[CompilerGenerated]
		set
		{
			E1lLfKXs72y = value;
		}
	}

	[JsonProperty("parameters")]
	public List<string> Parameters
	{
		[CompilerGenerated]
		get
		{
			return BDHLfE916BD;
		}
		[CompilerGenerated]
		set
		{
			BDHLfE916BD = value;
		}
	}

	public bool Supported => RC2DSupportedComponents.Contains(Code);

	public bool Standalone => Code == "SEC_RECT";

	public string SupportText
	{
		get
		{
			if (Group == "ASSEMBLY")
			{
				return "Ghép sau";
			}
			if (Standalone)
			{
				return "Family riêng";
			}
			if (!Supported)
			{
				return "Chưa hỗ trợ";
			}
			return "Chưa kiểm chứng";
		}
	}

	internal static bool ebUH4nw5vIR2fKFxmBob()
	{
		return u24iC1w5bkbXK2CjPeF2 == null;
	}
}
