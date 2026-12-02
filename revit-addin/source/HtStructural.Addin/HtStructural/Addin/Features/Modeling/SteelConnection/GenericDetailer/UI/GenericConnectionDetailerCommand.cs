#define TRACE
using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.UI;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "GenericConnectionDetailer", Text = "Chi Tiết LK 3D", Tooltip = "Ve chi tiet lien ket thep 2D (ban ma, bu long, suon, han) va dung mo hinh 3D tong quat.", Panel = "Steel", Order = 30)]
public class GenericConnectionDetailerCommand : IExternalCommand
{
	private static GenericConnectionWindow? wYCTLjiixR6;

	private static object oJuayjrlCeXb6LOZTQoi;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), $"HtStructural_GenericConnection_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			LogHelper.Log("Bat dau thuc thi GenericConnectionDetailerCommand");
		}
		catch (Exception ex)
		{
			Trace.WriteLine("Khong the khoi tao LogHelper: " + ex.Message);
		}
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIApplication application = externalCommandData_0.Application;
			if (application?.ActiveUIDocument == null)
			{
				string_0 = Strings.Common_Msg_NoDocOpen;
				return Result.Cancelled;
			}
			if (wYCTLjiixR6 == null || !wYCTLjiixR6.IsLoaded)
			{
				GcDraftingExportHandler gcDraftingExportHandler2 = new GcDraftingExportHandler();
				ExternalEvent PeEhmkQqOeK = ExternalEvent.Create(gcDraftingExportHandler2);
				GcRevitIntegrationHandler gcRevitIntegrationHandler = new GcRevitIntegrationHandler();
				ExternalEvent yJkhmAqSAb5 = ExternalEvent.Create(gcRevitIntegrationHandler);
				wYCTLjiixR6 = new GenericConnectionWindow(gcDraftingExportHandler2, PeEhmkQqOeK, gcRevitIntegrationHandler, yJkhmAqSAb5)
				{
					WindowStartupLocation = WindowStartupLocation.CenterScreen
				};
				wYCTLjiixR6.iu2TjhM7uEh(application.ActiveUIDocument.Document);
				WindowOwnerHelper.SetRevitOwner(wYCTLjiixR6, application);
				wYCTLjiixR6.Closed += (object? sender, EventArgs e) =>
				{
					wYCTLjiixR6 = null;
					PeEhmkQqOeK.Dispose();
					yJkhmAqSAb5.Dispose();
				};
				wYCTLjiixR6.Show();
				return Result.Succeeded;
			}
			wYCTLjiixR6.iu2TjhM7uEh(application.ActiveUIDocument.Document);
			wYCTLjiixR6.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			LogHelper.Log("Loi GenericConnectionDetailerCommand: " + ex2);
			return Result.Failed;
		}
	}

	internal static bool J2wmZ3rlijETlxLukZMU()
	{
		return oJuayjrlCeXb6LOZTQoi == null;
	}
}
