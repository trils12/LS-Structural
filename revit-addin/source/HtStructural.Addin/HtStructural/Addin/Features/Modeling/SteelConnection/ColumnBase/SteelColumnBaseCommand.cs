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

namespace HtStructural.Addin.Features.Modeling.SteelConnection.ColumnBase;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SteelColumnBase", Text = "Chân Cột Thép", Tooltip = "Tao lien ket chan cot thep tuy chinh (Ban ma, Bu long, Duong han).", Panel = "Model", Order = 20)]
public class SteelColumnBaseCommand : IExternalCommand
{
	private static SteelColumnBaseWindow? fjWUb32oPRa;

	internal static object OAK6UKwDwfgQWE23r4Mv;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), $"HtStructural_SteelColumnBase_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			LogHelper.Log("Bat dau thuc thi command SteelColumnBaseCommand");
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
			if (fjWUb32oPRa == null || !fjWUb32oPRa.IsLoaded)
			{
				FamilyInstance familyInstance = null;
				try
				{
					SelectionPromptBanner.Show("Chân Cột Thép", "Chon cot thep de thiet lap lien ket chan cot...");
					Reference reference = uIDocument.Selection.PickObject(ObjectType.Element, new SteelColumnBaseSelectionFilter(), "Chon mot cot thep (Structural Column) de tao lien ket chan cot.");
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
				SteelColumnBaseHandler steelColumnBaseHandler = new SteelColumnBaseHandler();
				ExternalEvent f2yZz0KUaWM = ExternalEvent.Create(steelColumnBaseHandler);
				fjWUb32oPRa = new SteelColumnBaseWindow(application, steelColumnBaseHandler, f2yZz0KUaWM, familyInstance)
				{
					WindowStartupLocation = WindowStartupLocation.CenterScreen
				};
				WindowOwnerHelper.SetRevitOwner(fjWUb32oPRa, application);
				fjWUb32oPRa.Closed += (object? sender, EventArgs e) =>
				{
					fjWUb32oPRa = null;
					f2yZz0KUaWM?.Dispose();
				};
				fjWUb32oPRa.Show();
				return Result.Succeeded;
			}
			fjWUb32oPRa.Activate();
			fjWUb32oPRa.snDYVGUUvV();
			return Result.Succeeded;
		}
		catch (Exception ex3)
		{
			string_0 = ex3.Message;
			return Result.Failed;
		}
	}

	internal static bool RZ1Xc0wDQA9b24HiahxT()
	{
		return OAK6UKwDwfgQWE23r4Mv == null;
	}
}
