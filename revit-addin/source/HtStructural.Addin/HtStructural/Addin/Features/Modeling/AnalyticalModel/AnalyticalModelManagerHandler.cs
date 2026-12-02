using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalModelManager;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class AnalyticalModelManagerHandler : IExternalEventHandler
{
	private readonly AnalyticalModelManagerViewModel LCa9m3TGgXm;

	[CompilerGenerated]
	private AnalyticalManagerRequestId Vxw9mZFWn12;

	internal static object TDi0vrQYTeqQAOmuEJZt;

	public AnalyticalManagerRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return Vxw9mZFWn12;
		}
		[CompilerGenerated]
		set
		{
			Vxw9mZFWn12 = value;
		}
	}

	public AnalyticalModelManagerHandler(AnalyticalModelManagerViewModel analyticalModelManagerViewModel_1)
	{
		LCa9m3TGgXm = analyticalModelManagerViewModel_1 ?? throw new ArgumentNullException("vm");
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				switch (Request)
				{
				case AnalyticalManagerRequestId.ConvertSimulatedLoadsToVirtualBeams:
					LCa9m3TGgXm.M1q9NPl08av(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.DeleteLoadsBySelection:
					LCa9m3TGgXm.RWY9jscTA2n(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.UpdateLoadValue:
					LCa9m3TGgXm.jyY9jVL1sak(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.CreateBeam:
					LCa9m3TGgXm.iPw9jJIyS0i(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.UndoLastAction:
					LCa9m3TGgXm.zwN9jbA5eHK(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.ApplySimulatedLoads:
					LCa9m3TGgXm.YZk9NccdPql(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.DeleteLoad:
					LCa9m3TGgXm.lIx9jnhBnIy(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.CreateVirtualBeam:
					LCa9m3TGgXm.zEe9NTchapl(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.ApplyLoadsToBeam:
					LCa9m3TGgXm.GjS9N3qLmIq(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.CreateSlab:
					LCa9m3TGgXm.fHU9jDDZI4S(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.FixSelectedError:
					LCa9m3TGgXm.RUt9mF8yo85(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.SelectElements:
					LCa9m3TGgXm.PVm9mk7L9LL(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.CreateQuickFloorLoads:
					LCa9m3TGgXm.VX29mQfYr3Z(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.CreateNewLoad:
					LCa9m3TGgXm.AeQ9mz2WGZn(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.ApplyLoadsToSlabEdge:
					LCa9m3TGgXm.NDT9NZd1FQE(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.ZoomToElement:
					LCa9m3TGgXm.Y7n9mAwvFMU(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.Show3DView:
					LCa9m3TGgXm.ReB9mdV04v5(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.UpdateLoadGeometry:
					LCa9m3TGgXm.DL69jHT14HD(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.CollectData:
					LCa9m3TGgXm.BuH9moggZjw(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.FixAllErrors:
					LCa9m3TGgXm.K8v9mYreqwP(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.UpdateSection:
					LCa9m3TGgXm.lCy9mpAgZ2c(activeUIDocument);
					break;
				case AnalyticalManagerRequestId.UpdateBeamGeometry:
					LCa9m3TGgXm.VGR9jBqUauS(activeUIDocument);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			LCa9m3TGgXm.cGi9m01KI9V("Loi: " + ex.Message, "Error");
		}
		finally
		{
			Request = AnalyticalManagerRequestId.None;
		}
	}

	public string GetName()
	{
		return "AnalyticalModelManagerHandler";
	}

	internal static bool G9d1bYQY3qf4Cni8hdNt()
	{
		return TDi0vrQYTeqQAOmuEJZt == null;
	}
}
