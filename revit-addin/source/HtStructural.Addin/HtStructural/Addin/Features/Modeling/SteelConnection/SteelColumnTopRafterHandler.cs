using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public class SteelColumnTopRafterHandler : IExternalEventHandler
{
	private Action<UIApplication>? GnvT3gQyoX;

	private static object Ax94qDh8C9G76Mcy5is9;

	public void EhFTTrUoOm(Action<UIApplication> action_1)
	{
		GnvT3gQyoX = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (GnvT3gQyoX != null)
			{
				GnvT3gQyoX(uiapplication_0);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi trong SteelColumnTopRafterHandler: ", ex);
		}
		finally
		{
			GnvT3gQyoX = null;
		}
	}

	public string GetName()
	{
		return "SteelColumnTopRafterHandler";
	}

	internal static bool gWZ1b7h8ilxPyZ4xX4l2()
	{
		return Ax94qDh8C9G76Mcy5is9 == null;
	}
}
