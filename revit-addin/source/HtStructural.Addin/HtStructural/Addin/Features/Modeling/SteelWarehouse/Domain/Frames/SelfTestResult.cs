using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class SelfTestResult
{
	[CompilerGenerated]
	private readonly string YR0MSnWXWQD;

	[CompilerGenerated]
	private readonly bool m8pMSs4bBSh;

	[CompilerGenerated]
	private readonly string? WiBMSHBXepp;

	internal static object acQT97Q79vRvAArBgwx1;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return YR0MSnWXWQD;
		}
	}

	public bool Passed
	{
		[CompilerGenerated]
		get
		{
			return m8pMSs4bBSh;
		}
	}

	public string? Error
	{
		[CompilerGenerated]
		get
		{
			return WiBMSHBXepp;
		}
	}

	public SelfTestResult(string string_1, bool bool_1, string? error)
	{
		YR0MSnWXWQD = string_1;
		m8pMSs4bBSh = bool_1;
		WiBMSHBXepp = error;
	}

	internal static bool fggUu4Q7xysr3upP9fsG()
	{
		return acQT97Q79vRvAArBgwx1 == null;
	}
}
