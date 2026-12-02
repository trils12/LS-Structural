using System;
using System.Windows;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationSlabDetailingHandler : IExternalEventHandler
{
	private Action<UIApplication> UuiH7lLFmPH;

	internal static object vMiRedwNXCHxl1jrybgR;

	public void pYdH7eG91JX(Action<UIApplication> action_1)
	{
		UuiH7lLFmPH = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			UuiH7lLFmPH?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			UuiH7lLFmPH = null;
		}
	}

	public string GetName()
	{
		return "FoundationSlabDetailingHandler";
	}

	internal static bool LGdcZKwN0DuHoGsZCXVo()
	{
		return vMiRedwNXCHxl1jrybgR == null;
	}
}
