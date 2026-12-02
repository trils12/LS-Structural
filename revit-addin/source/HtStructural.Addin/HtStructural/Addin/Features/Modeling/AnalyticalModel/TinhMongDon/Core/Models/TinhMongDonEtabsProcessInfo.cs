using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

public class TinhMongDonEtabsProcessInfo
{
	[CompilerGenerated]
	private int KKw9uM692A7;

	[CompilerGenerated]
	private string YDW9u9J8nRX;

	[CompilerGenerated]
	private string i1b9uxNS4Pa;

	private static object kSKj5l6VaIV99lNWnQsc;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return KKw9uM692A7;
		}
		[CompilerGenerated]
		set
		{
			KKw9uM692A7 = value;
		}
	}

	public string MainWindowTitle
	{
		[CompilerGenerated]
		get
		{
			return YDW9u9J8nRX;
		}
		[CompilerGenerated]
		set
		{
			YDW9u9J8nRX = value;
		}
	}

	public string ProcessName
	{
		[CompilerGenerated]
		get
		{
			return i1b9uxNS4Pa;
		}
		[CompilerGenerated]
		set
		{
			i1b9uxNS4Pa = value;
		}
	}

	public string DisplayName => $"ETABS PID: {Id} - {MainWindowTitle}";

	internal static bool LEDPRh6VKFtHc6W4DQps()
	{
		return kSKj5l6VaIV99lNWnQsc == null;
	}
}
