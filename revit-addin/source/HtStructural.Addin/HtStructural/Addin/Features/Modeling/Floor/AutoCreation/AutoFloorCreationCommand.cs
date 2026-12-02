using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.Floor.AutoCreation;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;

[Transaction(TransactionMode.Manual)]
public class AutoFloorCreationCommand : IExternalCommand
{
	private static object zmeOIJwZcaDBv0Ma5ee7;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		try
		{
			List<Element> list_ = new FilteredElementCollector(document, document.ActiveView.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToList();
			List<CurveLoop> list = null;
			FloorType floorType = null;
			Level level = null;
			double num = 0.0;
			while (true)
			{
				AutoFloorCreationWindow autoFloorCreationWindow2 = new AutoFloorCreationWindow(document, list_);
				if (autoFloorCreationWindow2.ShowDialog() == true)
				{
					if (!autoFloorCreationWindow2.IsSelectRegion)
					{
						floorType = autoFloorCreationWindow2.SelectedFloorType;
						level = autoFloorCreationWindow2.SelectedLevel;
						num = autoFloorCreationWindow2.OffsetValue;
						list = autoFloorCreationWindow2.FinalLoops;
						if (list == null || list.Count == 0)
						{
							break;
						}
						int num2 = 0;
						using (Transaction transaction = new Transaction(document, Strings.Common_Msg_AutoCreateFloor))
						{
							transaction.Start();
							foreach (CurveLoop item in list)
							{
								try
								{
									List<CurveLoop> profile = new List<CurveLoop> { item };
									Floor floor = Floor.Create(document, profile, floorType.Id, level.Id);
									Parameter parameter = ((Element)floor).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM);
									if (parameter != null && !parameter.IsReadOnly)
									{
										parameter.Set(num);
									}
									Parameter parameter2 = ((Element)floor).get_Parameter(BuiltInParameter.FLOOR_PARAM_IS_STRUCTURAL);
									if (parameter2 != null && !parameter2.IsReadOnly)
									{
										parameter2.Set(1);
									}
									num2++;
								}
								catch (Exception)
								{
								}
							}
							transaction.Commit();
						}
						TaskDialog.Show(Strings.Common_Dialog_Completed, string.Format(Strings.Common_Msg_CreatedFloors, num2));
						return Result.Succeeded;
					}
					try
					{
						SelectionPromptBanner.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_SelectAreaForBeamCol);
						list_ = activeUIDocument.Selection.PickElementsByRectangle(new FramingSelectionFilter(), Strings.Common_Msg_SelectAreaForBeamCol).ToList();
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
					}
					finally
					{
						SelectionPromptBanner.kgo9bEPQU1();
					}
					continue;
				}
				return Result.Cancelled;
			}
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoClosedBoundary);
			return Result.Failed;
		}
		catch (Exception ex3)
		{
			string_0 = ex3.Message;
			return Result.Failed;
		}
	}

	internal static bool c0DhwewZTtdNiw2VYSsO()
	{
		return zmeOIJwZcaDBv0Ma5ee7 == null;
	}
}
