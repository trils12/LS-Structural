using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

public class EtabsTargetItem
{
	[CompilerGenerated]
	private EtabsTargetKind nvCjROcrFhn;

	[CompilerGenerated]
	private int voMjRqdZKRW;

	[CompilerGenerated]
	private string eBwjRgLuUbB;

	[CompilerGenerated]
	private string crNjRad533T;

	[CompilerGenerated]
	private string zAcjRK0T7lu;

	[CompilerGenerated]
	private string utZjREejK8m;

	private static object wMKYyY6fh8Ojxt3K5ER7;

	public EtabsTargetKind Kind
	{
		[CompilerGenerated]
		get
		{
			return nvCjROcrFhn;
		}
		[CompilerGenerated]
		set
		{
			nvCjROcrFhn = value;
		}
	}

	public int Pid
	{
		[CompilerGenerated]
		get
		{
			return voMjRqdZKRW;
		}
		[CompilerGenerated]
		set
		{
			voMjRqdZKRW = value;
		}
	}

	public string ExecutablePath
	{
		[CompilerGenerated]
		get
		{
			return eBwjRgLuUbB;
		}
		[CompilerGenerated]
		set
		{
			eBwjRgLuUbB = value;
		}
	}

	public string Version
	{
		[CompilerGenerated]
		get
		{
			return crNjRad533T;
		}
		[CompilerGenerated]
		set
		{
			crNjRad533T = value;
		}
	}

	public string ModelTitle
	{
		[CompilerGenerated]
		get
		{
			return zAcjRK0T7lu;
		}
		[CompilerGenerated]
		set
		{
			zAcjRK0T7lu = value;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return utZjREejK8m;
		}
		[CompilerGenerated]
		set
		{
			utZjREejK8m = value;
		}
	}

	public bool IsRunning => Kind == EtabsTargetKind.RunningInstance;

	public override string ToString()
	{
		return DisplayName ?? base.ToString();
	}

	internal static bool x8q5nc6fwnnjYijhssHe()
	{
		return wMKYyY6fh8Ojxt3K5ER7 == null;
	}
}
