using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Management.Downgrade;

public class RevitDowngradeHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private Action BSWLNBFM3pD;

	private static object AFHmYtwIijJmO3WjJbgZ;

	public Action Action
	{
		[CompilerGenerated]
		get
		{
			return BSWLNBFM3pD;
		}
		[CompilerGenerated]
		set
		{
			BSWLNBFM3pD = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		Action?.Invoke();
	}

	public string GetName()
	{
		return "RevitDowngradeEvent";
	}

	internal static bool sQLulhwIe81ZGwpk3w9J()
	{
		return AFHmYtwIijJmO3WjJbgZ == null;
	}
}
