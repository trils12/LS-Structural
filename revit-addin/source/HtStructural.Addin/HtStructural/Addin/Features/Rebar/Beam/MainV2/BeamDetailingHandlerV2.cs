using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

public class BeamDetailingHandlerV2 : IExternalEventHandler
{
	private BeamDetailingViewModelV2 tj1TBrrblq;

	[CompilerGenerated]
	private Action JOVTG0GDFy;

	internal static object h3J452h8xrUkhfMtgutv;

	public Action CustomAction
	{
		[CompilerGenerated]
		get
		{
			return JOVTG0GDFy;
		}
		[CompilerGenerated]
		set
		{
			JOVTG0GDFy = value;
		}
	}

	public void afnTvUZx16(BeamDetailingViewModelV2 beamDetailingViewModelV2_1)
	{
		tj1TBrrblq = beamDetailingViewModelV2_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (tj1TBrrblq == null)
		{
			return;
		}
		try
		{
			tj1TBrrblq.jPxUeyIJj2V(uiapplication_0.ActiveUIDocument);
			if (!(tj1TBrrblq.PendingAction == "CreateReinforcement"))
			{
				if (CustomAction != null)
				{
					CustomAction();
					CustomAction = null;
				}
			}
			else
			{
				tj1TBrrblq.CreateReinforcement();
			}
			tj1TBrrblq.PendingAction = string.Empty;
		}
		catch (Exception ex)
		{
			LogHelper.Log("BeamDetailingHandler Error: " + ex.Message);
			TaskDialog.Show("Error", "Lỗi khi thực thi lệnh: " + ex.Message);
		}
	}

	public string GetName()
	{
		return "Beam Detailing External Event Handler";
	}

	internal static bool WKBoUPh8mENsnLo4yEdn()
	{
		return h3J452h8xrUkhfMtgutv == null;
	}
}
