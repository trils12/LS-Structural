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

namespace HtStructural.Addin.Features.Modeling.SteelConnection.FrontPlateSplice;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SteelFrontPlateSplice", Text = "Mặt Bích Đối Đầu", Tooltip = "Tao lien ket mat bich doi dau giua hai dam thep (Clearance, end plates, bolts, welds).", Panel = "Model", Order = 23)]
public class SteelFrontPlateSpliceCommand : IExternalCommand
{
	private static SteelFrontPlateSpliceWindow? gkWUbQhZZdw;

	internal static object eM0kg6wD1egSFgD7seuF;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), $"HtStructural_SteelFrontPlateSplice_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			LogHelper.Log("Bat dau thuc thi command SteelFrontPlateSpliceCommand");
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
			if (uIDocument != null)
			{
				if (gkWUbQhZZdw == null || !gkWUbQhZZdw.IsLoaded)
				{
					FamilyInstance familyInstance = null;
					try
					{
						SelectionPromptBanner.Show("Mặt Bích Đối Đầu", "Chon dam thep 1 (Structural Framing) de lien ket...");
						Reference reference = uIDocument.Selection.PickObject(ObjectType.Element, new FrontPlateSpliceBeamSelectionFilter(), "Chon mot dam thep (Structural Framing) lam Dam 1.");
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
							SelectionPromptBanner.Show("Mặt Bích Đối Đầu", "Chon dam thep 2 (Structural Framing) doi dau de lien ket...");
							Reference reference2 = uIDocument.Selection.PickObject(ObjectType.Element, new FrontPlateSpliceBeamSelectionFilter(), "Chon dam thep (Structural Framing) doi dau lam Dam 2.");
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
						SteelFrontPlateSpliceHandler steelFrontPlateSpliceHandler2 = new SteelFrontPlateSpliceHandler();
						ExternalEvent FUKZzymmHT7 = ExternalEvent.Create(steelFrontPlateSpliceHandler2);
						gkWUbQhZZdw = new SteelFrontPlateSpliceWindow(application, steelFrontPlateSpliceHandler2, FUKZzymmHT7, familyInstance, familyInstance2)
						{
							WindowStartupLocation = WindowStartupLocation.CenterScreen
						};
						WindowOwnerHelper.SetRevitOwner(gkWUbQhZZdw, application);
						gkWUbQhZZdw.Closed += (object? sender, EventArgs e) =>
						{
							gkWUbQhZZdw = null;
							FUKZzymmHT7?.Dispose();
						};
						gkWUbQhZZdw.Show();
						return Result.Succeeded;
					}
					return Result.Cancelled;
				}
				gkWUbQhZZdw.Activate();
				gkWUbQhZZdw.MrQnHBJl0mM();
				return Result.Succeeded;
			}
			string_0 = Strings.Common_Msg_NoDocOpen;
			return Result.Cancelled;
		}
		catch (Exception ex4)
		{
			LogHelper.dJPnYzDI6v1("Loi thuc thi command SteelFrontPlateSpliceCommand: ", ex4);
			string_0 = ex4.Message;
			return Result.Failed;
		}
	}

	internal static bool GLL4IUwD7fPuQweIYXp5()
	{
		return eM0kg6wD1egSFgD7seuF == null;
	}
}
