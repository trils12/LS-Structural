using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarNumber;

public class RebarNumberEventHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private Action<UIApplication> krVeLlE2vSe;

	private static object jY4aRqQMlBcnSqqIjYHB;

	public Action<UIApplication> ActionToRun
	{
		[CompilerGenerated]
		get
		{
			return krVeLlE2vSe;
		}
		[CompilerGenerated]
		set
		{
			krVeLlE2vSe = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		ActionToRun?.Invoke(uiapplication_0);
	}

	public string GetName()
	{
		return "RebarNumberEvent";
	}

	internal static bool cevReUQMMe1D1WcSHABI()
	{
		return jY4aRqQMlBcnSqqIjYHB == null;
	}
}
