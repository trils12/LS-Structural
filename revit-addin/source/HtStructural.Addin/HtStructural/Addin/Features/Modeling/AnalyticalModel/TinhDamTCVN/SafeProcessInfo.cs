using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class SafeProcessInfo
{
	[CompilerGenerated]
	private int GRPjWiikRdA;

	[CompilerGenerated]
	private string A9WjWeWt1ui;

	internal static object iAWUav65OgfiNLqpEqQT;

	public int Pid
	{
		[CompilerGenerated]
		get
		{
			return GRPjWiikRdA;
		}
		[CompilerGenerated]
		set
		{
			GRPjWiikRdA = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return A9WjWeWt1ui;
		}
		[CompilerGenerated]
		set
		{
			A9WjWeWt1ui = value;
		}
	}

	public string Display => $"{Title} (PID: {Pid})";

	internal static bool CjsgCC65qZhhi81kyIK4()
	{
		return iAWUav65OgfiNLqpEqQT == null;
	}
}
