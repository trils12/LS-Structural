using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class AnalysisProcessItem
{
	[CompilerGenerated]
	private int zGQ9QsFdkQP;

	[CompilerGenerated]
	private string ts59QHLI3Kd;

	internal static object uTkQ0FQtTMZ7b1i2Ft6s;

	public int Pid
	{
		[CompilerGenerated]
		get
		{
			return zGQ9QsFdkQP;
		}
		[CompilerGenerated]
		set
		{
			zGQ9QsFdkQP = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return ts59QHLI3Kd;
		}
		[CompilerGenerated]
		set
		{
			ts59QHLI3Kd = value;
		}
	}

	public string Display => $"{Title} (PID: {Pid})";

	internal static bool ddfpgsQt3Xe0qYZBVL8n()
	{
		return uTkQ0FQtTMZ7b1i2Ft6s == null;
	}
}
