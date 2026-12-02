using System;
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

namespace HtStructural.Addin.Features.Modeling.SteelConnection.BeamOverColumn;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SteelBeamOverColumn", Text = "Dầm Gác Cột", Tooltip = "Tao lien ket dam/keo thep chay lien tuc qua dinh cot hoac goi tua khop (Cap plate, fin plate, bolts).", Panel = "Steel", Order = 8)]
public class SteelBeamOverColumnCommand : IExternalCommand
{
	private static SteelBeamOverColumnWindow? XXrUvH4G7aF;

	private static SteelBeamOverColumnHandler? DEMUvUYTcgU;

	private static ExternalEvent? YkfUvLU88CW;

	internal static object RZvQcgwbRu7vLEjJ5bNq;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), $"HtStructural_SteelBeamOverColumn_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			LogHelper.Log("Bat dau thuc thi command SteelBeamOverColumnCommand");
		}
		catch
		{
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
			if (XXrUvH4G7aF == null || !XXrUvH4G7aF.IsLoaded)
			{
				FamilyInstance familyInstance = null;
				try
				{
					SelectionPromptBanner.Show("Dầm Gác Đỉnh Cột", "Chọn cột thép (Structural Column)...");
					Reference reference = uIDocument.Selection.PickObject(ObjectType.Element, new SteelColumnSelectionFilter(), "Chon mot cot thep (Structural Column).");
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
					FamilyInstance familyInstance2 = null;
					try
					{
						SelectionPromptBanner.Show("Dầm Gác Đỉnh Cột", "Chọn dầm/kèo thép (Structural Framing) gác qua đỉnh cột...");
						Reference reference2 = uIDocument.Selection.PickObject(ObjectType.Element, new BeamOverColumnStructuralFramingSelectionFilter(), "Chon dam/keo thep (Structural Framing).");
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
					if (familyInstance2 == null)
					{
						return Result.Cancelled;
					}
					DEMUvUYTcgU = new SteelBeamOverColumnHandler();
					YkfUvLU88CW = ExternalEvent.Create(DEMUvUYTcgU);
					XXrUvH4G7aF = new SteelBeamOverColumnWindow(application, YkfUvLU88CW, DEMUvUYTcgU)
					{
						WindowStartupLocation = WindowStartupLocation.CenterScreen
					};
					WindowOwnerHelper.SetRevitOwner(XXrUvH4G7aF, application);
					XXrUvH4G7aF.Closed += (object? sender, EventArgs e) =>
					{
						XXrUvH4G7aF = null;
						YkfUvLU88CW?.Dispose();
					};
					XXrUvH4G7aF.ymrnetfUu3V(familyInstance, familyInstance2);
					XXrUvH4G7aF.Show();
					return Result.Succeeded;
				}
				return Result.Cancelled;
			}
			XXrUvH4G7aF.Activate();
			XXrUvH4G7aF.Ke0nlksuYMp();
			return Result.Succeeded;
		}
		catch (Exception ex3)
		{
			LogHelper.dJPnYzDI6v1("Loi khi mo SteelBeamOverColumnCommand: ", ex3);
			string_0 = ex3.Message;
			return Result.Failed;
		}
	}

	internal static bool euF3GUwbJ1WlycQhkqGh()
	{
		return RZvQcgwbRu7vLEjJ5bNq == null;
	}
}
