using System;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.CoverPlateSplice;

public class SteelCoverPlateSpliceHandler : IExternalEventHandler
{
	private Action<UIApplication>? EkKTstcLMq;

	internal static object AauTv2hWF36bUeO73tjP;

	public void fjITn0pfoL(Action<UIApplication> action_1)
	{
		EkKTstcLMq = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (EkKTstcLMq != null)
			{
				EkKTstcLMq(uiapplication_0);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi trong SteelCoverPlateSpliceHandler: ", ex);
		}
		finally
		{
			EkKTstcLMq = null;
		}
	}

	public string GetName()
	{
		return "SteelCoverPlateSpliceHandler";
	}

	internal static bool TFFaAshWYtV4D6k4Zia0()
	{
		return AauTv2hWF36bUeO73tjP == null;
	}
}
