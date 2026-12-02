using System.Diagnostics;
using HtStructural.Addin.UI.Controls;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public static class SelectionPromptBanner
{
	private static InteractiveGuideWindow S1O9v5L2mB;

	internal static object Csv3HNhy7LqOKmSk6oG6;

	public static void Show(string title, string instruction, string hint = "Nhan ESC de hoan tat")
	{
		nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
		kgo9bEPQU1();
		S1O9v5L2mB = new InteractiveGuideWindow(mainWindowHandle, title, instruction, hint);
		S1O9v5L2mB.Show();
	}

	public static void kgo9bEPQU1()
	{
		if (S1O9v5L2mB != null)
		{
			try
			{
				S1O9v5L2mB.Close();
			}
			catch
			{
			}
			S1O9v5L2mB = null;
		}
	}

	internal static bool NU4wLwhyOK4ZQ3F5U2u0()
	{
		return Csv3HNhy7LqOKmSk6oG6 == null;
	}
}
