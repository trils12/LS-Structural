using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public sealed class FixedBaseRevitHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private Action<string> rk1xIA9PmFf;

	internal static object eSJhjy6jbSCs8Ah2pMjM;

	public Action<string> Report
	{
		[CompilerGenerated]
		get
		{
			return rk1xIA9PmFf;
		}
		[CompilerGenerated]
		set
		{
			rk1xIA9PmFf = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			Report?.Invoke("Sẵn sàng giao tiếp với mô hình Revit.");
		}
		catch (Exception ex)
		{
			Report?.Invoke(ex.Message);
		}
	}

	public string GetName()
	{
		return "FixedBase - giao tiep Revit";
	}

	internal static bool UwqriV6jvxSaxFbmSqXQ()
	{
		return eSJhjy6jbSCs8Ah2pMjM == null;
	}
}
