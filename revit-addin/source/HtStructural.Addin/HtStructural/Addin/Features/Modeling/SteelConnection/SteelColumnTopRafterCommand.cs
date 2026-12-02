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
using HtStructural.Addin.Features.Modeling.SteelConnection.BeamOverColumn;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.SteelConnection.ColumnTopRafter;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SteelColumnTopRafter", Text = "Nút Cột - Kèo", Tooltip = "Tao lien ket nut dinh cot thep va keo mai (End plate, cap plate, stiffeners, bolts, welds).", Panel = "Steel", Order = 7)]
public class SteelColumnTopRafterCommand : IExternalCommand
{
	private static SteelColumnTopRafterWindow? j4oUbtRgOuo;

	private static SteelColumnTopRafterHandler? yHyUbzRTLrS;

	private static ExternalEvent? VIkUvV41XM7;

	private static object wDKqrIwb3KCgC2XQPe3d;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), $"HtStructural_SteelColumnTopRafter_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			LogHelper.Log("Bat dau thuc thi command SteelColumnTopRafterCommand");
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
			if (j4oUbtRgOuo == null || !j4oUbtRgOuo.IsLoaded)
			{
				FamilyInstance familyInstance = null;
				try
				{
					SelectionPromptBanner.Show("Nút Đỉnh Cột - Kèo", "Chọn cột thép (Structural Column) để làm cột liên kết...");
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
				if (familyInstance == null)
				{
					return Result.Cancelled;
				}
				FamilyInstance familyInstance2 = null;
				try
				{
					SelectionPromptBanner.Show("Nút Đỉnh Cột - Kèo", "Chọn dầm/kèo thép (Structural Framing) nối vào đỉnh cột...");
					Reference reference2 = uIDocument.Selection.PickObject(ObjectType.Element, new BeamOverColumnStructuralFramingSelectionFilter(), "Chon mot dam/keo thep (Structural Framing).");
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
					yHyUbzRTLrS = new SteelColumnTopRafterHandler();
					VIkUvV41XM7 = ExternalEvent.Create(yHyUbzRTLrS);
					j4oUbtRgOuo = new SteelColumnTopRafterWindow(application, VIkUvV41XM7, yHyUbzRTLrS)
					{
						WindowStartupLocation = WindowStartupLocation.CenterScreen
					};
					WindowOwnerHelper.SetRevitOwner(j4oUbtRgOuo, application);
					j4oUbtRgOuo.Closed += (object? sender, EventArgs e) =>
					{
						j4oUbtRgOuo = null;
						VIkUvV41XM7?.Dispose();
					};
					j4oUbtRgOuo.QlMnirn18tW(familyInstance, familyInstance2);
					j4oUbtRgOuo.Show();
					return Result.Succeeded;
				}
				return Result.Cancelled;
			}
			j4oUbtRgOuo.Activate();
			j4oUbtRgOuo.RwOnecjPD44();
			return Result.Succeeded;
		}
		catch (Exception ex4)
		{
			LogHelper.dJPnYzDI6v1("Loi khi mo SteelColumnTopRafterCommand: ", ex4);
			string_0 = ex4.Message;
			return Result.Failed;
		}
	}

	internal static bool eQnS8CwbZ6fbqytZM3i4()
	{
		return wDKqrIwb3KCgC2XQPe3d == null;
	}
}
