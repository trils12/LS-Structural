using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarImage;

public class RebarImageEventHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private Action<UIApplication> zuaeVB1IDbQ;

	internal static object hwJ2SXQeh09pfEyNWOKL;

	public Action<UIApplication> ActionToRun
	{
		[CompilerGenerated]
		get
		{
			return zuaeVB1IDbQ;
		}
		[CompilerGenerated]
		set
		{
			zuaeVB1IDbQ = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		ActionToRun?.Invoke(uiapplication_0);
	}

	public string GetName()
	{
		return "RebarImageEvent";
	}

	internal static bool fNGTotQewa4JxiCLeeqd()
	{
		return hwJ2SXQeh09pfEyNWOKL == null;
	}
}
