using System;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

public class SplitByLevelHandler : IExternalEventHandler
{
	private Action<UIApplication>? gQClDBZh6Ih;

	private readonly string XVilDGEL3J5;

	internal static object mH4xLfQhYQwVBy2ntBJq;

	public SplitByLevelHandler(string string_1)
	{
		XVilDGEL3J5 = string_1;
	}

	public void r9jlDvDL9H3(Action<UIApplication> action_1)
	{
		gQClDBZh6Ih = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		Action<UIApplication> action = gQClDBZh6Ih;
		gQClDBZh6Ih = null;
		if (action != null)
		{
			try
			{
				action(uiapplication_0);
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1(XVilDGEL3J5 + ": loi khi thuc thi action", ex);
				SplitByLevelDiagnosticLogger.BrBlDTbJ0pK("CAUGHT trong handler", ex);
			}
		}
	}

	public string GetName()
	{
		return XVilDGEL3J5;
	}

	internal static bool pwreSNQhdLp5NOoH9Kcg()
	{
		return mH4xLfQhYQwVBy2ntBJq == null;
	}
}
