using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoMcnDam;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam;

public class AutoMcnDamHandler : IExternalEventHandler
{
	private readonly AutoMcnDamViewModel Wg6UKdRBIlD;

	private readonly AutoMcnDamService MHVUKpQBBQt;

	[CompilerGenerated]
	private RequestId KOvUKtxepeA;

	internal static object RW8IpBwQCmifT6mIQjX4;

	public RequestId Request
	{
		[CompilerGenerated]
		get
		{
			return KOvUKtxepeA;
		}
		[CompilerGenerated]
		set
		{
			KOvUKtxepeA = value;
		}
	}

	public AutoMcnDamHandler(AutoMcnDamViewModel autoMcnDamViewModel_1, AutoMcnDamService ve59r4UKzfCi2iB0W6i7_1)
	{
		Wg6UKdRBIlD = autoMcnDamViewModel_1;
		MHVUKpQBBQt = ve59r4UKzfCi2iB0W6i7_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (Request == RequestId.Execute)
			{
				Wg6UKdRBIlD.mIdUEEffMP4(uiapplication_0.ActiveUIDocument);
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Error", "External Event Error: " + ex.Message);
		}
	}

	public string GetName()
	{
		return "AutoMcnDamHandler";
	}

	internal static bool THckr3wQiYpThDiXrVKv()
	{
		return RW8IpBwQCmifT6mIQjX4 == null;
	}
}
