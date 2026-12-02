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

namespace HtStructural.Addin.Features.Modeling.SteelConnection.CoverPlateSplice;

[RibbonCommandAttribute(Name = "SteelCoverPlateSplice", Text = "Nối Bản Kẹp", Tooltip = "Thiết kế liên kết nối dầm, nối cột bằng 4 bản kẹp (2 cánh + 2 bụng) và bu lông cường độ cao (Cover Plate Splice).", Panel = "Model", Order = 24)]
[Transaction(TransactionMode.Manual)]
public class SteelCoverPlateSpliceCommand : IExternalCommand
{
	private static SteelCoverPlateSpliceWindow? CLBUb2MPKA8;

	internal static object nsGDThwDKUAijd8LW0wI;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), $"HtStructural_SteelCoverPlateSplice_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			LogHelper.Log("Bat dau thuc thi command SteelCoverPlateSpliceCommand");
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
				if (uIDocument == null)
				{
					string_0 = Strings.Common_Msg_NoDocOpen;
					return Result.Cancelled;
				}
				if (CLBUb2MPKA8 == null || !CLBUb2MPKA8.IsLoaded)
				{
					FamilyInstance familyInstance = null;
					try
					{
						SelectionPromptBanner.Show("Nối Dầm / Cột (Bản Kẹp)", "Chon cau kien thep 1 (Dam / Cot thep) de lien ket...");
						Reference reference = uIDocument.Selection.PickObject(ObjectType.Element, new CoverPlateSpliceMemberSelectionFilter(), "Chon cau kien thep 1 (Structural Framing / Column).");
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
						SelectionPromptBanner.Show("Nối Dầm / Cột (Bản Kẹp)", "Chon cau kien thep 2 (Dam / Cot thep) doi dau de lien ket...");
						Reference reference2 = uIDocument.Selection.PickObject(ObjectType.Element, new CoverPlateSpliceMemberSelectionFilter(), "Chon cau kien thep doi dau lam Cau kien 2.");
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
						SteelCoverPlateSpliceHandler steelCoverPlateSpliceHandler = new SteelCoverPlateSpliceHandler();
						ExternalEvent ee5ZzW7FhdF = ExternalEvent.Create(steelCoverPlateSpliceHandler);
						CLBUb2MPKA8 = new SteelCoverPlateSpliceWindow(application, steelCoverPlateSpliceHandler, ee5ZzW7FhdF, familyInstance, familyInstance2)
						{
							WindowStartupLocation = WindowStartupLocation.CenterScreen
						};
						WindowOwnerHelper.SetRevitOwner(CLBUb2MPKA8, application);
						CLBUb2MPKA8.Closed += (object? sender, EventArgs e) =>
						{
							CLBUb2MPKA8 = null;
							ee5ZzW7FhdF?.Dispose();
						};
						CLBUb2MPKA8.Show();
						return Result.Succeeded;
					}
					return Result.Cancelled;
				}
				CLBUb2MPKA8.Activate();
				CLBUb2MPKA8.zEcdX7q945();
				return Result.Succeeded;
			}
			catch (Exception ex4)
			{
				LogHelper.dJPnYzDI6v1("Loi thuc thi command SteelCoverPlateSpliceCommand: ", ex4);
				string_0 = ex4.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool peUev3wDERZ0VjPDQns4()
	{
		return nsGDThwDKUAijd8LW0wI == null;
	}
}
