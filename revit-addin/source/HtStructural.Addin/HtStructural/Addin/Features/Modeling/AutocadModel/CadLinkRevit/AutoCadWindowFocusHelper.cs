using System;
using System.Runtime.InteropServices;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadLinkRevit;

public static class AutoCadWindowFocusHelper
{
	private static object Q8ogCUrnaXRjeUfQadAs;

	[DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool w2fc01MM3Bt(nint intptr_0);

	[DllImport("user32.dll", EntryPoint = "ShowWindow")]
	private static extern bool Y02c07Yp1Bl(nint intptr_0, int int_0);

	public static void FocusAutoCAD(dynamic acadApp)
	{
		try
		{
			if (acadApp != null)
			{
				nint num = (nint)(long)acadApp.HWND;
				if (num != IntPtr.Zero)
				{
					Y02c07Yp1Bl(num, 9);
					w2fc01MM3Bt(num);
				}
			}
		}
		catch
		{
		}
	}

	internal static bool C0dZemrnKkoIIFLmLPkR()
	{
		return Q8ogCUrnaXRjeUfQadAs == null;
	}
}
