using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public class RobotProcessInfo
{
	[CompilerGenerated]
	private int n7vlNrDA8wW;

	[CompilerGenerated]
	private string rrUlNX3krp3;

	internal static object Mwv1UjQBJfoDH7Qto76A;

	public int Pid
	{
		[CompilerGenerated]
		get
		{
			return n7vlNrDA8wW;
		}
		[CompilerGenerated]
		set
		{
			n7vlNrDA8wW = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return rrUlNX3krp3;
		}
		[CompilerGenerated]
		set
		{
			rrUlNX3krp3 = value;
		}
	}

	public string Display
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(Title))
			{
				return $"{Title} (PID: {Pid})";
			}
			return $"Robot Structural (PID: {Pid})";
		}
	}

	internal static bool RP8OoOQBDUF5gXYD1fqA()
	{
		return Mwv1UjQBJfoDH7Qto76A == null;
	}
}
