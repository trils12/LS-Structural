using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public class SteelWebStiffenerHandler : IExternalEventHandler
{
	private Action<UIApplication>? fZDTjLf60Y;

	internal static object BkarRqh8HTf1velGPsUF;

	public void kvhTmhyDBp(Action<UIApplication> action_1)
	{
		fZDTjLf60Y = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (fZDTjLf60Y != null)
			{
				fZDTjLf60Y(uiapplication_0);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi trong SteelWebStiffenerHandler: ", ex);
		}
		finally
		{
			fZDTjLf60Y = null;
		}
	}

	public string GetName()
	{
		return "SteelWebStiffenerHandler";
	}

	internal static bool em13wrh8UjPFNr86A2ji()
	{
		return BkarRqh8HTf1velGPsUF == null;
	}
}
