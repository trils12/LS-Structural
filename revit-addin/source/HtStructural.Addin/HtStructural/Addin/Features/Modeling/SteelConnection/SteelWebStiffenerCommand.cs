#define TRACE
using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.SteelConnection.WebStiffener;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

[RibbonCommandAttribute(Name = "SteelWebStiffener", Text = "Sườn Gia Cường\nDầm / Cột", Tooltip = "Tạo các tấm sườn gia cường bản bụng dầm hoặc cột thép với đa dạng chế độ rải khoảng cách.", Panel = "Steel", Order = 24)]
[Transaction(TransactionMode.Manual)]
public class SteelWebStiffenerCommand : IExternalCommand
{
	private static SteelWebStiffenerWindow? RI8UbAP35fv;

	private static object iqRbwjwbxNy1EGrkpFIV;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), $"HtStructural_SteelWebStiffener_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			LogHelper.Log("Bat dau thuc thi command SteelWebStiffenerCommand");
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
			UIDocument uIDocument = application?.ActiveUIDocument;
			if (uIDocument == null)
			{
				string_0 = Strings.Common_Msg_NoDocOpen;
				return Result.Cancelled;
			}
			if (RI8UbAP35fv != null && RI8UbAP35fv.IsLoaded)
			{
				RI8UbAP35fv.Activate();
				RI8UbAP35fv.uVGnC5vPgWC();
				return Result.Succeeded;
			}
			FamilyInstance familyInstance = null;
			try
			{
				SelectionPromptBanner.Show("Sườn Gia Cường", "Chọn Cột hoặc Dầm thép (Structural Column / Framing)...");
				Reference reference = uIDocument.Selection.PickObject(ObjectType.Element, new WebStiffenerMemberSelectionFilter(), "Chọn một Cột hoặc Dầm thép để tạo sườn gia cường.");
				if (reference != null)
				{
					familyInstance = uIDocument.Document.GetElement(reference) as FamilyInstance;
				}
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (familyInstance != null)
			{
				SteelWebStiffenerHandler steelWebStiffenerHandler2 = new SteelWebStiffenerHandler();
				ExternalEvent jr6Zzg2dWLv = ExternalEvent.Create(steelWebStiffenerHandler2);
				RI8UbAP35fv = new SteelWebStiffenerWindow(application, steelWebStiffenerHandler2, jr6Zzg2dWLv, familyInstance)
				{
					WindowStartupLocation = WindowStartupLocation.CenterScreen
				};
				WindowOwnerHelper.SetRevitOwner(RI8UbAP35fv, application);
				RI8UbAP35fv.Closed += (object? sender, EventArgs e) =>
				{
					RI8UbAP35fv = null;
					jr6Zzg2dWLv?.Dispose();
				};
				RI8UbAP35fv.Show();
				return Result.Succeeded;
			}
			return Result.Cancelled;
		}
		catch (Exception ex3)
		{
			string_0 = ex3.Message;
			return Result.Failed;
		}
	}

	internal static bool Xlo7SvwbmjXx1IdSU6Ht()
	{
		return iqRbwjwbxNy1EGrkpFIV == null;
	}
}
