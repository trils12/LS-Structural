using System;
using System.Collections.Generic;
using System.Windows;
using HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.UI;

[Transaction(TransactionMode.Manual)]
public class PolylineBeam2DCommand : IExternalCommand
{
	private static object PopUcZo6hkP;

	private static object vNLSJgwTyJGy0hZ2B2ZV;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIApplication uIApplication = externalCommandData_0?.Application;
			Document document = uIApplication?.ActiveUIDocument?.Document;
			if (PopUcZo6hkP == null || !((FrameworkElement)PopUcZo6hkP).IsLoaded)
			{
				PolylineBeam2DExternalHandler polylineBeam2DExternalHandler = new PolylineBeam2DExternalHandler();
				ExternalEvent externalEvent_ = ExternalEvent.Create(polylineBeam2DExternalHandler);
				PolylineBeam2DViewModel polylineBeam2DViewModel2 = new PolylineBeam2DViewModel(polylineBeam2DExternalHandler, externalEvent_);
				if (document != null)
				{
					List<TitleBlockOption> ilist_ = PolylineBeam2DExternalHandler.s8IeTrxlEmC(document);
					polylineBeam2DViewModel2.Utde34Mr8h2(ilist_);
				}
				PolylineBeam2DWindow polylineBeam2DWindow2 = (PolylineBeam2DWindow)(polylineBeam2DExternalHandler.ParentWindow = new PolylineBeam2DWindow(polylineBeam2DViewModel2));
				WindowOwnerHelper.SetRevitOwner(polylineBeam2DWindow2, uIApplication);
				polylineBeam2DWindow2.Closed += (object? sender, EventArgs e) =>
				{
					PopUcZo6hkP = null;
				};
				PopUcZo6hkP = polylineBeam2DWindow2;
				polylineBeam2DWindow2.Show();
				return Result.Succeeded;
			}
			((Window)PopUcZo6hkP).Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool tRCBU0wTSbSBFmWrCZvA()
	{
		return vNLSJgwTyJGy0hZ2B2ZV == null;
	}
}
