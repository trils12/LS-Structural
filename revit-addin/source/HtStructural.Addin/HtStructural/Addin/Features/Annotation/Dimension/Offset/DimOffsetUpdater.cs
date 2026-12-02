using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;

namespace HtStructural.Addin.Features.Annotation.Dimension.Offset;

using Dimension = Autodesk.Revit.DB.Dimension;
using Parameter = Autodesk.Revit.DB.Parameter;

public class DimOffsetUpdater : IUpdater
{
	private static UpdaterId tB5NudbAUb;

	private static DimOffsetSettings IBZN1juM4D;

	private static object XtlarohWsF5sInZCnwLt;

	public static UpdaterId BU1NSHqbOS()
	{
		if (tB5NudbAUb == null)
		{
			tB5NudbAUb = new UpdaterId(new AddInId(new Guid("9c4202a4-86fd-4b95-9f8a-9d5aeb16f7a9")), new Guid("8a3f5c2d-1b4e-4f7a-9c8d-2e5f6a7b9c1d"));
		}
		return tB5NudbAUb;
	}

	public static void DXrNWQnZos(Document document_0)
	{
		try
		{
			UpdaterId id = BU1NSHqbOS();
			if (!UpdaterRegistry.IsUpdaterRegistered(id, document_0))
			{
				UpdaterRegistry.RegisterUpdater(new DimOffsetUpdater(), document_0, isOptional: true);
				ElementCategoryFilter filter = new ElementCategoryFilter(BuiltInCategory.OST_Dimensions);
				UpdaterRegistry.AddTrigger(id, filter, Element.GetChangeTypeElementAddition());
				UpdaterRegistry.AddTrigger(id, filter, Element.GetChangeTypeAny());
			}
		}
		catch (Exception)
		{
		}
	}

	public static void GpZN84AAoi(Document document_0)
	{
		try
		{
			UpdaterRegistry.UnregisterUpdater(BU1NSHqbOS(), document_0);
		}
		catch
		{
		}
	}

	public static void Ab7N5klADQ(DimOffsetSettings dimOffsetSettings_1)
	{
		IBZN1juM4D = dimOffsetSettings_1;
	}

	public void Execute(UpdaterData updaterData_0)
	{
		if (IBZN1juM4D == null)
		{
			IBZN1juM4D = DimOffsetSettings.Load();
		}
		if (!IBZN1juM4D.AutoTrackOnCreation && !IBZN1juM4D.AutoTrackOnModify)
		{
			return;
		}
		Document document = updaterData_0.GetDocument();
		if (document == null)
		{
			return;
		}
		try
		{
			if (document.ActiveView == null)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		ICollection<ElementId> addedElementIds = updaterData_0.GetAddedElementIds();
		ICollection<ElementId> modifiedElementIds = updaterData_0.GetModifiedElementIds();
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		if (IBZN1juM4D.AutoTrackOnCreation && addedElementIds != null && addedElementIds.Count > 0)
		{
			foreach (ElementId item in addedElementIds)
			{
				hashSet.Add(item);
			}
		}
		if (IBZN1juM4D.AutoTrackOnModify && modifiedElementIds != null && modifiedElementIds.Count > 0)
		{
			foreach (ElementId item2 in modifiedElementIds)
			{
				hashSet.Add(item2);
			}
		}
		if (hashSet.Count == 0)
		{
			return;
		}
		try
		{
			foreach (ElementId item3 in hashSet)
			{
				try
				{
					Element element = document.GetElement(item3);
					if (element != null && element is Dimension dimension && !(dimension is SpotDimension))
					{
						Parameter parameter = ((Element)dimension).get_Parameter(BuiltInParameter.DIM_DISPLAY_EQ);
						if ((parameter == null || parameter.AsInteger() != 2) && !(dimension.GroupId != ElementId.InvalidElementId))
						{
							new DimensionTextOffsetHelper(dimension, IBZN1juM4D.OffsetFactor * IBZN1juM4D.TextWidthFactor, IBZN1juM4D.MoveDownInsteadSide).cESsnwsaX1d();
						}
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public string GetAdditionalInformation()
	{
		return "Auto offset dimension text when dimensions are created or modified";
	}

	public ChangePriority GetChangePriority()
	{
		return ChangePriority.Annotations;
	}

	UpdaterId IUpdater.GetUpdaterId()
	{
		return BU1NSHqbOS();
	}

	public string GetUpdaterName()
	{
		return "Dim Offset Auto Updater";
	}

	internal static bool thNC4DhWHKTOSQIsgKgm()
	{
		return XtlarohWsF5sInZCnwLt == null;
	}
}
