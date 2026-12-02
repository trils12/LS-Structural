using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDam;

public class AutoDimRebarHandler : IExternalEventHandler
{
	private readonly AutoDimRebarViewModel EFXU4KyOKLf;

	private readonly AutoDimRebarService oOxU4EoJriN;

	[CompilerGenerated]
	private RequestId f3NU44dXupK;

	private static object tIt0ChwQbOuUpan3AukP;

	public RequestId Request
	{
		[CompilerGenerated]
		get
		{
			return f3NU44dXupK;
		}
		[CompilerGenerated]
		set
		{
			f3NU44dXupK = value;
		}
	}

	public AutoDimRebarHandler(AutoDimRebarViewModel autoDimRebarViewModel_1, AutoDimRebarService autoDimRebarService_1)
	{
		EFXU4KyOKLf = autoDimRebarViewModel_1;
		oOxU4EoJriN = autoDimRebarService_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (Request == RequestId.Execute)
			{
				EFXU4KyOKLf.NIEUo1CoF8l(uiapplication_0.ActiveUIDocument);
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Error", "External Event Error: " + ex.Message);
		}
	}

	public string GetName()
	{
		return "AutoDimRebarHandler";
	}

	internal static bool nGhwEHwQvZ7eI81xStCa()
	{
		return tIt0ChwQbOuUpan3AukP == null;
	}
}
