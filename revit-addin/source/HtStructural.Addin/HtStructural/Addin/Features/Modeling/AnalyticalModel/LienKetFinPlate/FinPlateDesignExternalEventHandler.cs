using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

public sealed class FinPlateDesignExternalEventHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private Action<UIApplication> sISxGTV5fxs;

	internal static object X0Vw0569fvcge7G010Cl;

	public Action<UIApplication> Request
	{
		[CompilerGenerated]
		get
		{
			return sISxGTV5fxs;
		}
		[CompilerGenerated]
		set
		{
			sISxGTV5fxs = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		Action<UIApplication> request = Request;
		Request = null;
		request?.Invoke(uiapplication_0);
	}

	public string GetName()
	{
		return "FinPlateDesignExternalEventHandler";
	}

	internal static bool r7xTxK69INxQFuYesUpo()
	{
		return X0Vw0569fvcge7G010Cl == null;
	}
}
