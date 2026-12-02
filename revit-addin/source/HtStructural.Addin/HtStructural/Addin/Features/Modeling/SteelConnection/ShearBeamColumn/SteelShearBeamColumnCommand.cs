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
using HtStructural.Addin.Features.Modeling.SteelConnection.ShearBeamBeam;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.ShearBeamColumn;

[RibbonCommandAttribute(Name = "SteelShearBeamColumn", Text = "Dầm - Cột\n(Cắt)", Tooltip = "Tao lien ket chiu cat giua dam thep vao canh/bung cot thep (Fin plate, Shear End plate, bolts, welds).", Panel = "Model", Order = 22)]
[Transaction(TransactionMode.Manual)]
public class SteelShearBeamColumnCommand : IExternalCommand
{
	private static SteelShearBeamColumnWindow? paaUburenNr;

	internal static object VMACRUwDpNpVT3uu4GFy;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), $"HtStructural_SteelShearBeamColumn_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			LogHelper.Log("Bat dau thuc thi command SteelShearBeamColumnCommand");
		}
		catch (Exception ex)
		{
			Trace.WriteLine("Khong the khoi tao LogHelper: " + ex.Message);
		}
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIApplication application = externalCommandData_0.Application;
				UIDocument uIDocument = application?.ActiveUIDocument;
				if (uIDocument != null)
				{
					if (paaUburenNr != null && paaUburenNr.IsLoaded)
					{
						paaUburenNr.nZfnnP60xLC();
						return Result.Succeeded;
					}
					FamilyInstance familyInstance = null;
					try
					{
						SelectionPromptBanner.Show("Dầm - Cột (Cắt)", "Chon cot thep (Structural Column) lam diem tua...");
						Reference reference = uIDocument.Selection.PickObject(ObjectType.Element, new ShearSupportColumnSelectionFilter(), "Chon mot cot thep (Structural Column) lam diem tua.");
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
						SelectionPromptBanner.Show("Dầm - Cột (Cắt)", "Chon dam thep phu (Structural Framing) ket noi vao cot...");
						Reference reference2 = uIDocument.Selection.PickObject(ObjectType.Element, new ShearSecondaryBeamSelectionFilter(familyInstance.Id), "Chon mot dam thep phu (Structural Framing) ket noi vao.");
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
					SteelShearBeamColumnHandler steelShearBeamColumnHandler2 = new SteelShearBeamColumnHandler();
					ExternalEvent gfjZz12sed1 = ExternalEvent.Create(steelShearBeamColumnHandler2);
					paaUburenNr = new SteelShearBeamColumnWindow(application, steelShearBeamColumnHandler2, gfjZz12sed1, familyInstance, familyInstance2)
					{
						WindowStartupLocation = WindowStartupLocation.CenterScreen
					};
					WindowOwnerHelper.SetRevitOwner(paaUburenNr, application);
					paaUburenNr.Closed += (object? sender, EventArgs e) =>
					{
						paaUburenNr = null;
						gfjZz12sed1?.Dispose();
					};
					paaUburenNr.Show();
					return Result.Succeeded;
				}
				string_0 = Strings.Common_Msg_NoDocOpen;
				return Result.Cancelled;
			}
			catch (Exception ex4)
			{
				string_0 = ex4.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool v74CNuwDt6pucWbe56IP()
	{
		return VMACRUwDpNpVT3uu4GFy == null;
	}
}
