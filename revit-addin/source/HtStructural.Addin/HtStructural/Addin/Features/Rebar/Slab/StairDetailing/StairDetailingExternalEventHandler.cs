using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

public class StairDetailingExternalEventHandler : IExternalEventHandler
{
	private Action<UIApplication> AL2iApfXmuB;

	private readonly object JjZiAtQxvZp = new object();

	[CompilerGenerated]
	private ExternalEvent oTeiAzT8MfC;

	internal static object YArOUjQC1tJ7bjvSMtIG;

	public ExternalEvent ExternalEvent
	{
		[CompilerGenerated]
		get
		{
			return oTeiAzT8MfC;
		}
		[CompilerGenerated]
		set
		{
			oTeiAzT8MfC = value;
		}
	}

	public void qYgiAdsCPFA(Action<UIApplication> action_1)
	{
		lock (JjZiAtQxvZp)
		{
			AL2iApfXmuB = action_1;
		}
		ExternalEvent.Raise();
	}

	public void Execute(UIApplication uiapplication_0)
	{
		Action<UIApplication> aL2iApfXmuB;
		lock (JjZiAtQxvZp)
		{
			aL2iApfXmuB = AL2iApfXmuB;
			AL2iApfXmuB = null;
		}
		if (aL2iApfXmuB != null)
		{
			try
			{
				aL2iApfXmuB(uiapplication_0);
			}
			catch (Exception ex)
			{
				TaskDialog.Show("HT Error", ex.Message);
			}
		}
	}

	public string GetName()
	{
		return "StairDetailingExternalEventHandler";
	}

	internal static bool bQrI9PQC7UNIwFWPKiAq()
	{
		return YArOUjQC1tJ7bjvSMtIG == null;
	}
}
