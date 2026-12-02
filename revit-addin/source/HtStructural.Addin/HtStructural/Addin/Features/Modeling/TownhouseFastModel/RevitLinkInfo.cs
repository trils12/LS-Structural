using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class RevitLinkInfo
{
	[CompilerGenerated]
	private readonly long y5BltO7PmfN;

	[CompilerGenerated]
	private readonly string PZeltqEo0Qw;

	[CompilerGenerated]
	private readonly string K3TltggXK0E;

	[CompilerGenerated]
	private readonly int w2vltav6CiP;

	[CompilerGenerated]
	private readonly int YYGltKIPwCV;

	[CompilerGenerated]
	private readonly int MQultE5oN1d;

	internal static object XpFS9WQI7AU20IYEdREa;

	public long InstanceId
	{
		[CompilerGenerated]
		get
		{
			return y5BltO7PmfN;
		}
	}

	public string InstanceName
	{
		[CompilerGenerated]
		get
		{
			return PZeltqEo0Qw;
		}
	}

	public string DocumentTitle
	{
		[CompilerGenerated]
		get
		{
			return K3TltggXK0E;
		}
	}

	public int GridCount
	{
		[CompilerGenerated]
		get
		{
			return w2vltav6CiP;
		}
	}

	public int LevelCount
	{
		[CompilerGenerated]
		get
		{
			return YYGltKIPwCV;
		}
	}

	public int WallCount
	{
		[CompilerGenerated]
		get
		{
			return MQultE5oN1d;
		}
	}

	public string DisplayName
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(DocumentTitle))
			{
				return DocumentTitle + " (" + InstanceName + ")";
			}
			return InstanceName;
		}
	}

	public string SummaryText => $"Trục: {GridCount} · Tầng: {LevelCount} · Tường: {WallCount}";

	public RevitLinkInfo(long long_1, string string_2, string string_3, int int_3, int int_4, int int_5)
	{
		y5BltO7PmfN = long_1;
		PZeltqEo0Qw = string_2;
		K3TltggXK0E = string_3;
		w2vltav6CiP = int_3;
		YYGltKIPwCV = int_4;
		MQultE5oN1d = int_5;
	}

	internal static bool bTsjnpQIOAX3HrmKaSrS()
	{
		return XpFS9WQI7AU20IYEdREa == null;
	}
}
