using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;

public sealed class BeamColumnMomentDesignExternalEventHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private Action<UIApplication> LNGxrXMK4aO;

	internal static object InDNQE6xARdtMQtJLpMK;

	public Action<UIApplication> ExecuteAction
	{
		[CompilerGenerated]
		get
		{
			return LNGxrXMK4aO;
		}
		[CompilerGenerated]
		set
		{
			LNGxrXMK4aO = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			ExecuteAction?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi thực thi", ex.Message);
		}
	}

	public string GetName()
	{
		return "BeamColumnMomentDesignExternalEventHandler";
	}

	internal static bool oO1DKk6xFDE9mqrbiiAh()
	{
		return InDNQE6xARdtMQtJLpMK == null;
	}
}
