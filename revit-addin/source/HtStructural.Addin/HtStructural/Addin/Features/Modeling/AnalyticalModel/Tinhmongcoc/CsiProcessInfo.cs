using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

public class CsiProcessInfo
{
	[CompilerGenerated]
	private CsiSoftwareTarget VZT9ouZvSrG;

	[CompilerGenerated]
	private int ca19o1UoH1l;

	[CompilerGenerated]
	private string LcM9o7RJ0HQ;

	private static object zw4q0e6H6D2A5iixcQ4t;

	public CsiSoftwareTarget TargetType
	{
		[CompilerGenerated]
		get
		{
			return VZT9ouZvSrG;
		}
		[CompilerGenerated]
		set
		{
			VZT9ouZvSrG = value;
		}
	}

	public int Pid
	{
		[CompilerGenerated]
		get
		{
			return ca19o1UoH1l;
		}
		[CompilerGenerated]
		set
		{
			ca19o1UoH1l = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return LcM9o7RJ0HQ;
		}
		[CompilerGenerated]
		set
		{
			LcM9o7RJ0HQ = value;
		}
	}

	public string Display => $"[{TargetType}] {Title} (PID: {Pid})";

	internal static bool gQtmC66Hr9G2P5vOusAn()
	{
		return zw4q0e6H6D2A5iixcQ4t == null;
	}
}
