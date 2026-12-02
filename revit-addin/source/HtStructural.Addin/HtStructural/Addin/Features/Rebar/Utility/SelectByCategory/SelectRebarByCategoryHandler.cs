using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Utility.SelectByCategory;

public class SelectRebarByCategoryHandler : IExternalEventHandler
{
	private Action<UIApplication>? dcRW1cCtJ3;

	private static object pfkQqlh7ZIQnOIPUDQYD;

	public void FrBWuOh2hK(Action<UIApplication> action_1)
	{
		dcRW1cCtJ3 = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			dcRW1cCtJ3?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi thuc thi", ex.Message);
		}
		finally
		{
			dcRW1cCtJ3 = null;
		}
	}

	public string GetName()
	{
		return "SelectRebarByCategoryHandler";
	}

	internal static bool IWEluHh7Py8VTECdBRAl()
	{
		return pfkQqlh7ZIQnOIPUDQYD == null;
	}
}
