using System;
using System.Collections.Generic;
using System.IO;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Column.SectionDetail;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Text = "Mặt Cắt Cột", Tooltip = "Tạo mặt cắt dọc và ngang cho cột", Panel = "Detail", Order = 10)]
public class ColumnSectionDetailCommand : IExternalCommand
{
	private static readonly string LogPath;

	private static object LiBDCLwoKhUIVskB5H8P;

	private static void Log(string msg)
	{
		try
		{
			File.AppendAllText(LogPath, $"[{DateTime.Now:HH:mm:ss.fff}] {msg}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		Log("=== START EXECUTE ===");
		Log("Revit Version: " + externalCommandData_0.Application.Application.VersionNumber);
		Log($".NET Runtime: {Environment.Version}");
		try
		{
			return fbKCGiIJLKJ(activeUIDocument);
		}
		catch (Exception ex)
		{
			Log($"EXECUTE EXCEPTION: {ex}");
			string value = ((ex.InnerException != null) ? ("\n\nInner: " + ex.InnerException.GetType().FullName + "\n" + ex.InnerException.Message) : "");
			TaskDialog.Show("LỖI EXECUTE", $"Type: {ex.GetType().FullName}\nMsg: {ex.Message}{value}\n\nLog: {LogPath}");
			return Result.Failed;
		}
	}

	private Result fbKCGiIJLKJ(UIDocument uidocument_0)
	{
		Document document = uidocument_0.Document;
		string text = "START";
		try
		{
			text = "1-Selection";
			Log("Step: " + text);
			ICollection<ElementId> elementIds = uidocument_0.Selection.GetElementIds();
			List<FamilyInstance> list = new List<FamilyInstance>();
			if (elementIds.Count > 0)
			{
				foreach (ElementId item2 in elementIds)
				{
					if (document.GetElement(item2) is FamilyInstance { Category: not null } familyInstance && (familyInstance.Category.Id.bqynAg4Pog4() == -2001330 || familyInstance.Category.Id.bqynAg4Pog4() == -2000100))
					{
						list.Add(familyInstance);
					}
				}
			}
			Log($"Selected columns from pre-selection: {list.Count}");
			if (list.Count == 0)
			{
				try
				{
					foreach (Reference item3 in uidocument_0.Selection.PickObjects(ObjectType.Element, new ColumnSectionSelectionFilter(), "Chọn các cột cần tạo chi tiết"))
					{
						if (document.GetElement(item3) is FamilyInstance item)
						{
							list.Add(item);
						}
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					Log("User cancelled selection");
					return Result.Cancelled;
				}
			}
			Log($"Total columns: {list.Count}");
			if (list.Count == 0)
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseSelectColumn);
				return Result.Cancelled;
			}
			text = "2-Settings";
			Log("Step: " + text);
			ColumnSectionDetailSettings columnSectionDetailSettings_ = new ColumnSectionDetailSettings();
			text = "3-Service";
			Log("Step: " + text);
			ColumnSectionDetailCreator rIeGj1CGeeN414bYGaB7 = new ColumnSectionDetailCreator(uidocument_0, columnSectionDetailSettings_);
			text = "4-GroupChains";
			Log("Step: " + text);
			List<List<FamilyInstance>> list2 = rIeGj1CGeeN414bYGaB7.VSVCGmQ9iq1(list);
			Log($"Chains count: {list2.Count}");
			text = "5-ViewModel";
			Log("Step: " + text);
			ColumnSectionDetailViewModel columnSectionDetailViewModel = new ColumnSectionDetailViewModel(uidocument_0);
			text = "6-SetChains";
			Log("Step: " + text);
			columnSectionDetailViewModel.CdHCG2LZYUE(list2);
			text = "7-Window";
			Log("Step: " + text);
			ColumnSectionDetailWindow columnSectionDetailWindow = new ColumnSectionDetailWindow(columnSectionDetailViewModel);
			text = "8-ShowDialog";
			Log("Step: " + text);
			columnSectionDetailWindow.ShowDialog();
			Log("=== END SUCCESS ===");
			return Result.Succeeded;
		}
		catch (Exception ex2)
		{
			Log($"EXCEPTION at step [{text}]: {ex2}");
			string value = ((ex2.InnerException != null) ? ("\n\nInner: " + ex2.InnerException.GetType().FullName + "\n" + ex2.InnerException.Message) : "");
			TaskDialog.Show("LỖI TẠI BƯỚC: " + text, $"Type: {ex2.GetType().FullName}\nMsg: {ex2.Message}{value}\n\nLog: {LogPath}");
			return Result.Failed;
		}
	}

	static ColumnSectionDetailCommand()
	{
		LogPath = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), "ColumnSectionDetail_Debug.log");
	}

	internal static bool mjE6nDwoExri41G9AotL()
	{
		return LiBDCLwoKhUIVskB5H8P == null;
	}
}
