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
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.MomentEndPlate;

[RibbonCommandAttribute(Name = "SteelMomentEndPlate", Text = "Mặt Bích Mô-men", Tooltip = "Tao lien ket mat bich chiu mo-men giua dam va cot thep (End plate, stiffeners, bolts, welds).", Panel = "Model", Order = 21)]
[Transaction(TransactionMode.Manual)]
public class SteelMomentEndPlateCommand : IExternalCommand
{
	private static SteelMomentEndPlateWindow? QUeUbDEo9Tl;

	internal static object tRcpe4wD2j8JZyJxV7U9;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), $"HtStructural_SteelMomentEndPlate_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			LogHelper.Log("Bat dau thuc thi command SteelMomentEndPlateCommand");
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
			if (QUeUbDEo9Tl != null && QUeUbDEo9Tl.IsLoaded)
			{
				QUeUbDEo9Tl.Activate();
				QUeUbDEo9Tl.K5pns31uWao();
				return Result.Succeeded;
			}
			FamilyInstance familyInstance = null;
			try
			{
				SelectionPromptBanner.Show("Mặt Bích Mô-men", "Chon cot thep (Structural Column) de lam cot lien ket...");
				Reference reference = uIDocument.Selection.PickObject(ObjectType.Element, new SteelColumnSelectionFilter(), "Chon mot cot thep (Structural Column) de lam cot lien ket.");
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
			if (familyInstance == null)
			{
				return Result.Cancelled;
			}
			FamilyInstance familyInstance2 = null;
			try
			{
				SelectionPromptBanner.Show("Mặt Bích Mô-men", "Chon dam thep (Structural Framing) dau vao canh cot de lien ket...");
				Reference reference2 = uIDocument.Selection.PickObject(ObjectType.Element, new MomentEndPlateBeamSelectionFilter(), "Chon mot dam thep (Structural Framing) dau vao canh cot.");
				if (reference2 != null)
				{
					familyInstance2 = uIDocument.Document.GetElement(reference2) as FamilyInstance;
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
			if (familyInstance2 != null)
			{
				SteelMomentEndPlateHandler steelMomentEndPlateHandler = new SteelMomentEndPlateHandler();
				ExternalEvent cxrZzfkqZGt = ExternalEvent.Create(steelMomentEndPlateHandler);
				QUeUbDEo9Tl = new SteelMomentEndPlateWindow(application, steelMomentEndPlateHandler, cxrZzfkqZGt, familyInstance, familyInstance2)
				{
					WindowStartupLocation = WindowStartupLocation.CenterScreen
				};
				WindowOwnerHelper.SetRevitOwner(QUeUbDEo9Tl, application);
				QUeUbDEo9Tl.Closed += (object? sender, EventArgs e) =>
				{
					QUeUbDEo9Tl = null;
					cxrZzfkqZGt?.Dispose();
				};
				QUeUbDEo9Tl.Show();
				return Result.Succeeded;
			}
			return Result.Cancelled;
		}
		catch (Exception ex4)
		{
			string_0 = ex4.Message;
			return Result.Failed;
		}
	}

	internal static bool jxEsjYwDf2VQVLtp5dih()
	{
		return tRcpe4wD2j8JZyJxV7U9 == null;
	}
}
