using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CadLinkInfo
{
	[CompilerGenerated]
	private readonly long PQoltkFJlb5;

	[CompilerGenerated]
	private readonly string mmJltARRsdi;

	[CompilerGenerated]
	private readonly bool KamltFIxNi0;

	[CompilerGenerated]
	private readonly int lknltYirIFu;

	[CompilerGenerated]
	private readonly string VfdltdepsAD;

	internal static object YEG53UQIgUI6ebr6WDEU;

	public long InstanceId
	{
		[CompilerGenerated]
		get
		{
			return PQoltkFJlb5;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return mmJltARRsdi;
		}
	}

	public bool IsLinked
	{
		[CompilerGenerated]
		get
		{
			return KamltFIxNi0;
		}
	}

	public int LayerCount
	{
		[CompilerGenerated]
		get
		{
			return lknltYirIFu;
		}
	}

	public string ViewName
	{
		[CompilerGenerated]
		get
		{
			return VfdltdepsAD;
		}
	}

	public string DisplayName
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(ViewName) && !(ViewName == "Toàn bộ"))
			{
				if (IsLinked)
				{
					return "[Link CAD] " + Name + " · " + ViewName;
				}
				return "[Import CAD] " + Name + " · " + ViewName;
			}
			if (!IsLinked)
			{
				return "[Import CAD] " + Name;
			}
			return "[Link CAD] " + Name;
		}
	}

	public string SummaryText => $"{(IsLinked ? "CAD Link" : "CAD Import")} · {LayerCount} Layers";

	public CadLinkInfo(long long_1, string string_1, bool bool_1, int int_1, string string_2)
	{
		PQoltkFJlb5 = long_1;
		mmJltARRsdi = string_1;
		KamltFIxNi0 = bool_1;
		lknltYirIFu = int_1;
		VfdltdepsAD = string_2;
	}

	internal static bool SDUNfJQIaLlTyk7wC25G()
	{
		return YEG53UQIgUI6ebr6WDEU == null;
	}
}
