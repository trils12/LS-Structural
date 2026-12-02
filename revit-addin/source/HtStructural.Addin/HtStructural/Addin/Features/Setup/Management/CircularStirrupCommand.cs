using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Circular.Services;
using HtStructural.Addin.Features.Rebar.Column.Circular;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Setup.Management;

[Transaction(TransactionMode.Manual)]
public class CircularStirrupCommand : IExternalCommand
{
	private static object rs6UPUDALYQ;

	private static object B3GdenwP9Bl7NxirHgA2;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		UIApplication application = externalCommandData_0.Application;
		Document document = activeUIDocument?.Document;
		if (activeUIDocument == null || document == null)
		{
			string_0 = "Khong tim thay tai lieu Revit dang mo.";
			return Result.Failed;
		}
		try
		{
			if (!LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
			{
				LicenseWarningWindow licenseWarningWindow = new LicenseWarningWindow(string_1);
				WindowOwnerHelper.SetRevitOwner(licenseWarningWindow, application);
				licenseWarningWindow.ShowDialog();
				if (licenseWarningWindow.OpenLicenseManagerRequested)
				{
					new LicenseManagerCommand().Execute(externalCommandData_0, ref string_0, elementSet_0);
				}
				return Result.Cancelled;
			}
			if (rs6UPUDALYQ != null && ((FrameworkElement)rs6UPUDALYQ).IsLoaded)
			{
				try
				{
					if (((Window)rs6UPUDALYQ).WindowState == WindowState.Minimized)
					{
						((Window)rs6UPUDALYQ).WindowState = WindowState.Normal;
					}
					((Window)rs6UPUDALYQ).Show();
					((Window)rs6UPUDALYQ).Activate();
					return Result.Succeeded;
				}
				catch
				{
					rs6UPUDALYQ = null;
				}
			}
			activeUIDocument.RefreshActiveView();
			List<Element> list = new List<Element>();
			ICollection<ElementId> elementIds = activeUIDocument.Selection.GetElementIds();
			if (elementIds.Count > 0)
			{
				foreach (ElementId item in elementIds)
				{
					Element element = document.GetElement(item);
					if (element?.Category != null && element.Category.Id.bqynAg4Pog4() == -2001330)
					{
						list.Add(element);
					}
				}
			}
			if (list.Count == 0)
			{
				try
				{
					SelectionPromptBanner.Show("CHỌN CỘT TRÒN KẾT CẤU", "Quét chọn các Cột Tròn cần bố trí thép & xuất bản vẽ 2D (Finish để tiếp tục, ESC để mở cửa sổ quét sau)", "Finish = Mở công cụ | ESC = Bỏ qua chọn trước");
					foreach (Reference item2 in activeUIDocument.Selection.PickObjects(ObjectType.Element, new ManagementStructuralColumnSelectionFilter(), "Chọn các Cột Tròn kết cấu"))
					{
						Element element2 = document.GetElement(item2);
						if (element2 != null)
						{
							list.Add(element2);
						}
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
			}
			if (list.Count == 0 && document.ActiveView != null)
			{
				list = OgOUPHfAoP8(document, document.ActiveView.Id);
			}
			LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), $"CircularStirrupDebug_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			LogHelper.Log("CircularColumnDetailingCommand initialized (Modeless CAD/BIM).");
			CircularColumnExternalHandler circularColumnExternalHandler = new CircularColumnExternalHandler();
			ExternalEvent externalEvent_ = ExternalEvent.Create(circularColumnExternalHandler);
			circularColumnExternalHandler.WOKCrKincL0(externalEvent_);
			CircularColumnDetailingViewModel circularColumnDetailingViewModel2 = new CircularColumnDetailingViewModel(document, list, activeUIDocument, circularColumnExternalHandler, externalEvent_);
			CircularColumnDetailingWindow circularColumnDetailingWindow2 = new CircularColumnDetailingWindow(circularColumnDetailingViewModel2);
			circularColumnExternalHandler.ViewModel = circularColumnDetailingViewModel2;
			circularColumnExternalHandler.OwnerWindow = circularColumnDetailingWindow2;
			WindowOwnerHelper.SetRevitOwner(circularColumnDetailingWindow2, application);
			circularColumnDetailingWindow2.Closed += (object? sender, EventArgs e) =>
			{
				rs6UPUDALYQ = null;
			};
			rs6UPUDALYQ = circularColumnDetailingWindow2;
			circularColumnDetailingWindow2.Show();
			return Result.Succeeded;
		}
		catch (Exception ex2)
		{
			SelectionPromptBanner.kgo9bEPQU1();
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	private static List<Element> OgOUPHfAoP8(Document document_0, ElementId elementId_0)
	{
		List<Element> list = new List<Element>();
		try
		{
			foreach (Element item in new FilteredElementCollector(document_0, elementId_0).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements())
			{
				if (document_0.GetElement(item.GetTypeId()) is FamilySymbol familySymbol)
				{
					string text = (familySymbol.FamilyName + " " + familySymbol.Name).ToLowerInvariant();
					bool flag = familySymbol.LookupParameter("Diameter") != null || familySymbol.LookupParameter("Đường kính") != null || familySymbol.LookupParameter("D") != null;
					bool flag2 = familySymbol.LookupParameter("b") != null && familySymbol.LookupParameter("h") != null;
					if (text.Contains("tron") || text.Contains("tròn") || text.Contains("round") || text.Contains("circ") || (flag && !flag2))
					{
						list.Add(item);
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	internal static bool w2XHP5wPxmmcMuJRstWZ()
	{
		return B3GdenwP9Bl7NxirHgA2 == null;
	}
}
