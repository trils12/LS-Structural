using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot.Core.Models;

public class TinhMongDonRobotEtabsProcessInfo
{
	[CompilerGenerated]
	private int lZu9f9oM90l;

	[CompilerGenerated]
	private string f659fxthdiF;

	[CompilerGenerated]
	private string yog9fmEXdjl;

	private static object Wk3tnQQzlPwHTMtOnEjo;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return lZu9f9oM90l;
		}
		[CompilerGenerated]
		set
		{
			lZu9f9oM90l = value;
		}
	}

	public string MainWindowTitle
	{
		[CompilerGenerated]
		get
		{
			return f659fxthdiF;
		}
		[CompilerGenerated]
		set
		{
			f659fxthdiF = value;
		}
	}

	public string ProcessName
	{
		[CompilerGenerated]
		get
		{
			return yog9fmEXdjl;
		}
		[CompilerGenerated]
		set
		{
			yog9fmEXdjl = value;
		}
	}

	public string DisplayName => $"ETABS PID: {Id} - {MainWindowTitle}";

	internal static bool NTE1q9QzM9cgn5yREbPw()
	{
		return Wk3tnQQzlPwHTMtOnEjo == null;
	}
}
