using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.ViewSheet.View.FloorFilterLegend;

public class FloorFilterLegendHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private Action<UIApplication> lrQKof00C5;

	private static object tuJuTYhqxNTs7qt4FTe9;

	public Action<UIApplication> Action
	{
		[CompilerGenerated]
		get
		{
			return lrQKof00C5;
		}
		[CompilerGenerated]
		set
		{
			lrQKof00C5 = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			Action?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi", "Đã xảy ra lỗi: " + ex.Message);
		}
	}

	public string GetName()
	{
		return "FloorFilterLegendHandler";
	}

	internal static bool eYQo4dhqmYrjmL182tjF()
	{
		return tuJuTYhqxNTs7qt4FTe9 == null;
	}
}
