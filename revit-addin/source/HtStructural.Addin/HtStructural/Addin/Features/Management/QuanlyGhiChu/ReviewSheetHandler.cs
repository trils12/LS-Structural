using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Management.QuanlyGhiChu;

internal sealed class ReviewSheetHandler : IExternalEventHandler
{
	private Action<UIApplication> FTiL3ZKuWNV;

	private static object QXJowhwI46GQl0nAIemH;

	public void aD2L33KOOX9(Action<UIApplication> action_1)
	{
		FTiL3ZKuWNV = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		FTiL3ZKuWNV?.Invoke(uiapplication_0);
	}

	public string GetName()
	{
		return "HtStructural Review Sheet External Event";
	}

	internal static bool JjRLBwwIoABejSvsYV7l()
	{
		return QXJowhwI46GQl0nAIemH == null;
	}
}
