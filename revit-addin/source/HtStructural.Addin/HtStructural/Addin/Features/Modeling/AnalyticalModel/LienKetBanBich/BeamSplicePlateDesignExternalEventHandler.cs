using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

public sealed class BeamSplicePlateDesignExternalEventHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private Action<UIApplication> gxoxJqusPqy;

	internal static object vjCgQm6M9JlFg2SGamUf;

	public Action<UIApplication> ActionToRun
	{
		[CompilerGenerated]
		get
		{
			return gxoxJqusPqy;
		}
		[CompilerGenerated]
		set
		{
			gxoxJqusPqy = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			ActionToRun?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi thực thi", ex.Message);
		}
	}

	public string GetName()
	{
		return "BeamSplicePlateDesignExternalEventHandler";
	}

	internal static bool S4LubY6MxhDuCANU4toe()
	{
		return vjCgQm6M9JlFg2SGamUf == null;
	}
}
