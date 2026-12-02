using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Beam.SimpleDamMong;
using HtStructural.Addin.Features.Setup.Management;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Parameter = Autodesk.Revit.DB.Parameter;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SimpleDamMong", Text = "Dam Mong\nDon Gian", Tooltip = "Bo tri thep chu tren/duoi, thep dai, thep hong va dai moc cho dam mong don gian tu bounding box", Panel = "Rebar", Order = 15)]
public class SimpleDamMongCommand : IExternalCommand
{
	private class DWGiNEZFmBmBB2sk1UoZ : ISelectionFilter
	{
		internal static object HbS8HSXKzOLayr40lPnk;

		public bool AllowElement(Element element_0)
		{
			if (!(element_0 is FamilyInstance { Category: { } category } familyInstance) || category.Id.bqynAg4Pog4() != -2001320L)
			{
				return false;
			}
			Parameter parameter = ((Element)familyInstance.Symbol).get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_TYPE);
			if (parameter != null)
			{
				int num = parameter.AsInteger();
				if (num != 1)
				{
				}
				return true;
			}
			return true;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return true;
		}

		internal static bool oEtjPJXEVbm987J6aDvV()
		{
			return HbS8HSXKzOLayr40lPnk == null;
		}
	}

	internal static object t1Kj2cwZaSIdSwQoPxLU;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		try
		{
			if (LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
			{
				activeUIDocument.RefreshActiveView();
				FamilyInstance familyInstance = null;
				try
				{
					SelectionPromptBanner.Show("Dam Mong Don Gian", "Hay chon 1 dam mong (Structural Framing) tren man hinh...");
					Reference reference = activeUIDocument.Selection.PickObject(ObjectType.Element, new DWGiNEZFmBmBB2sk1UoZ(), "Chon 1 dam mong");
					if (reference != null)
					{
						familyInstance = document.GetElement(reference) as FamilyInstance;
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
					SimpleDamMongViewModel dataContext = new SimpleDamMongViewModel(activeUIDocument, document, familyInstance);
					SimpleDamMongWindow simpleDamMongWindow = new SimpleDamMongWindow
					{
						DataContext = dataContext
					};
					WindowOwnerHelper.SetRevitOwner(simpleDamMongWindow, application);
					activeUIDocument.Selection.SetElementIds(new List<ElementId>());
					if (simpleDamMongWindow.ShowDialog() == true)
					{
						return Result.Succeeded;
					}
					return Result.Cancelled;
				}
				return Result.Failed;
			}
			LicenseWarningWindow licenseWarningWindow = new LicenseWarningWindow(string_1);
			WindowOwnerHelper.SetRevitOwner(licenseWarningWindow, application);
			licenseWarningWindow.ShowDialog();
			if (licenseWarningWindow.OpenLicenseManagerRequested)
			{
				new LicenseManagerCommand().Execute(externalCommandData_0, ref string_0, elementSet_0);
			}
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Error", "Da xay ra loi: " + ex2.Message);
			return Result.Failed;
		}
	}

	internal static bool M3ynXxwZKaKDNR5aNwoN()
	{
		return t1Kj2cwZaSIdSwQoPxLU == null;
	}
}
