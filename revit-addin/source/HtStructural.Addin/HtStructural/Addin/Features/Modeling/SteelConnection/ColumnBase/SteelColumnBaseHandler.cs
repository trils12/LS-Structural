using System;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.ColumnBase;

public class SteelColumnBaseHandler : IExternalEventHandler
{
	private Action<UIApplication>? OITc4QAChV;

	internal static object vAWBkJhWqQCaAt8tBBJf;

	public void NEKcEFjtnc(Action<UIApplication> action_1)
	{
		OITc4QAChV = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (OITc4QAChV != null)
			{
				OITc4QAChV(uiapplication_0);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi trong SteelColumnBaseHandler: ", ex);
		}
		finally
		{
			OITc4QAChV = null;
		}
	}

	public string GetName()
	{
		return "SteelColumnBaseHandler";
	}

	internal static bool HduGhnhWg0BAiftYXdFi()
	{
		return vAWBkJhWqQCaAt8tBBJf == null;
	}
}
