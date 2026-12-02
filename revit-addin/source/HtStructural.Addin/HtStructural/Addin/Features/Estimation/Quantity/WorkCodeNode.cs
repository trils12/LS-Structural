using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public class WorkCodeNode
{
	[CompilerGenerated]
	private int? OZpnNf4LXNq;

	[CompilerGenerated]
	private string YOYnNIDATBa = string.Empty;

	[CompilerGenerated]
	private string jFhnNyTqqNR = string.Empty;

	private static object H1pEXthKbP6LpwadugBs;

	public int? WorkCodeId
	{
		[CompilerGenerated]
		get
		{
			return OZpnNf4LXNq;
		}
		[CompilerGenerated]
		set
		{
			OZpnNf4LXNq = value;
		}
	}

	public string Code
	{
		[CompilerGenerated]
		get
		{
			return YOYnNIDATBa;
		}
		[CompilerGenerated]
		set
		{
			YOYnNIDATBa = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return jFhnNyTqqNR;
		}
		[CompilerGenerated]
		set
		{
			jFhnNyTqqNR = value;
		}
	}

	public string DisplayName
	{
		get
		{
			if (string.IsNullOrEmpty(Code))
			{
				return Name;
			}
			return Code + " - " + Name;
		}
	}

	internal static bool BvEsVHhKvUpgWct6iA3N()
	{
		return H1pEXthKbP6LpwadugBs == null;
	}
}
