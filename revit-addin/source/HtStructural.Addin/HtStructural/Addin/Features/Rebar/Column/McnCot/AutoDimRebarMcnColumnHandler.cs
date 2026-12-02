using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Column.McnCot;

public class AutoDimRebarMcnColumnHandler : IExternalEventHandler
{
	private readonly AutoDimRebarMcnColumnViewModel NunChwRir59;

	[CompilerGenerated]
	private McnColumnRequestId HqcChQN0sgg;

	private static object srYMuiwkNHB2IvuiJP7Q;

	public McnColumnRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return HqcChQN0sgg;
		}
		[CompilerGenerated]
		set
		{
			HqcChQN0sgg = value;
		}
	}

	public AutoDimRebarMcnColumnHandler(AutoDimRebarMcnColumnViewModel autoDimRebarMcnColumnViewModel_1)
	{
		NunChwRir59 = autoDimRebarMcnColumnViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (Request == McnColumnRequestId.Execute)
			{
				NunChwRir59.kw2CwWBfRXj(uiapplication_0.ActiveUIDocument);
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Error", ex.Message);
		}
		finally
		{
			Request = McnColumnRequestId.None;
		}
	}

	public string GetName()
	{
		return "AutoDimRebarMcnColumnHandler";
	}

	internal static bool FZSSsEwkcDVktwANTAX0()
	{
		return srYMuiwkNHB2IvuiJP7Q == null;
	}
}
