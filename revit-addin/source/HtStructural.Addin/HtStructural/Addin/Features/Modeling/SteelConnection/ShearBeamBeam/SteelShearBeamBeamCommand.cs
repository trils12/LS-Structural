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

namespace HtStructural.Addin.Features.Modeling.SteelConnection.ShearBeamBeam;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SteelShearBeamBeam", Text = "Dầm - Dầm\n(Cắt)", Tooltip = "Tao lien ket chiu cat giua dam thep phu vao bung dam thep chinh (Fin plate, Shear End plate, bolts, welds).", Panel = "Model", Order = 23)]
public class SteelShearBeamBeamCommand : IExternalCommand
{
	private static SteelShearBeamBeamWindow? ID5UbyuEBLm;

	private static object QVk728wDoYOxskPTYe6q;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), $"HtStructural_SteelShearBeamBeam_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			LogHelper.Log("Bat dau thuc thi command SteelShearBeamBeamCommand");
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
				if (ID5UbyuEBLm != null && ID5UbyuEBLm.IsLoaded)
				{
					ID5UbyuEBLm.VhPtQHSvIA();
					return Result.Succeeded;
				}
				FamilyInstance familyInstance = null;
				try
				{
					SelectionPromptBanner.Show("Dầm - Dầm (Cắt)", "Chon dam thep chinh (Structural Framing) lam diem tua...");
					Reference reference = uIDocument.Selection.PickObject(ObjectType.Element, new ShearMainBeamSelectionFilter(), "Chon mot dam thep chinh (Structural Framing) lam diem tua.");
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
						SelectionPromptBanner.Show("Dầm - Dầm (Cắt)", "Chon dam thep phu (Structural Framing) ket noi vao dam chinh...");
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
					SteelShearBeamBeamHandler steelShearBeamBeamHandler = new SteelShearBeamBeamHandler();
					ExternalEvent gWHZz5H7Arc = ExternalEvent.Create(steelShearBeamBeamHandler);
					ID5UbyuEBLm = new SteelShearBeamBeamWindow(application, steelShearBeamBeamHandler, gWHZz5H7Arc, familyInstance, familyInstance2)
					{
						WindowStartupLocation = WindowStartupLocation.CenterScreen
					};
					WindowOwnerHelper.SetRevitOwner(ID5UbyuEBLm, application);
					ID5UbyuEBLm.Closed += (object? sender, EventArgs e) =>
					{
						ID5UbyuEBLm = null;
						gWHZz5H7Arc?.Dispose();
					};
					ID5UbyuEBLm.Show();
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
		return Result.Cancelled;
	}

	internal static bool i1fg7qwDkNy4g4nWS9yW()
	{
		return QVk728wDoYOxskPTYe6q == null;
	}
}
