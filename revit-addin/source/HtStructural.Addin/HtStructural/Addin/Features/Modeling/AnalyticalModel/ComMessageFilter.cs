using System.Runtime.InteropServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class ComMessageFilter : IOleMessageFilter
{
	private static object mn5MFh6HuQJ1cbiSng4J;

	[DllImport("ole32.dll", EntryPoint = "CoRegisterMessageFilter")]
	private static extern int lk49AUvBpmI(IOleMessageFilter iOleMessageFilter_0, out IOleMessageFilter iOleMessageFilter_1);

	public static void XDD9ALUT0If()
	{
		lk49AUvBpmI(new ComMessageFilter(), out var _);
	}

	public static void tvB9AC3metq()
	{
		lk49AUvBpmI(null, out var _);
	}

	int IOleMessageFilter.qfthhTvHDje(int int_0, nint intptr_0, int int_1, nint intptr_1)
	{
		return 0;
	}

	int IOleMessageFilter.zwNhh3HQGLh(nint intptr_0, int int_0, int int_1)
	{
		if (int_1 != 2)
		{
			return -1;
		}
		return 99;
	}

	int IOleMessageFilter.ehEhhZCHQqX(nint intptr_0, int int_0, int int_1)
	{
		return 2;
	}

	internal static bool BuexWr6H1hVV70nlLM2E()
	{
		return mn5MFh6HuQJ1cbiSng4J == null;
	}
}
