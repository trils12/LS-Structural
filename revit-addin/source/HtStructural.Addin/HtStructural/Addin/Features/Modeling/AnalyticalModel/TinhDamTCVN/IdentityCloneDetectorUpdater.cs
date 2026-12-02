using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public sealed class IdentityCloneDetectorUpdater : IUpdater
{
	private static readonly Guid IHGsPueZ3hH;

	private readonly UpdaterId NpmsP1qLb7A;

	private static object tqbJNOweLRiCyXpuLNvH;

	public IdentityCloneDetectorUpdater(AddInId addInId_0)
	{
		NpmsP1qLb7A = new UpdaterId(addInId_0, IHGsPueZ3hH);
	}

	public void Execute(UpdaterData updaterData_0)
	{
		if (updaterData_0 == null)
		{
			return;
		}
		Document document = updaterData_0.GetDocument();
		if (document == null)
		{
			return;
		}
		ICollection<ElementId> addedElementIds = updaterData_0.GetAddedElementIds();
		if (addedElementIds == null || addedElementIds.Count == 0)
		{
			return;
		}
		Guid z5KsRpTGm4Q = HtSchemaGuids.z5KsRpTGm4Q;
		foreach (ElementId item in addedElementIds)
		{
			if (item == null || item == ElementId.InvalidElementId)
			{
				continue;
			}
			Element element = document.GetElement(item);
			if (element == null || element is ElementType)
			{
				continue;
			}
			try
			{
				ICollection<Guid> entitySchemaGuids = element.GetEntitySchemaGuids();
				if (entitySchemaGuids != null && entitySchemaGuids.Contains(z5KsRpTGm4Q))
				{
					ElementIdentityHelper.HADsPyraZpy(element, "CloneDetector");
				}
			}
			catch
			{
			}
		}
	}

	public UpdaterId GetUpdaterId()
	{
		return NpmsP1qLb7A;
	}

	public ChangePriority GetChangePriority()
	{
		return ChangePriority.Structure;
	}

	public string GetUpdaterName()
	{
		return "HT Structural Identity Clone Detector";
	}

	public string GetAdditionalInformation()
	{
		return "Detects cloned elements with HT identity and assigns fresh GUIDs.";
	}

	public static void WVqsP8cd4Up(UIControlledApplication uicontrolledApplication_0)
	{
		if (uicontrolledApplication_0 == null)
		{
			return;
		}
		try
		{
			UpdaterId id = new UpdaterId(uicontrolledApplication_0.ActiveAddInId, IHGsPueZ3hH);
			if (!UpdaterRegistry.IsUpdaterRegistered(id))
			{
				UpdaterRegistry.RegisterUpdater(new IdentityCloneDetectorUpdater(uicontrolledApplication_0.ActiveAddInId), isOptional: true);
				ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new List<BuiltInCategory>
				{
					BuiltInCategory.OST_StructuralFraming,
					BuiltInCategory.OST_StructuralColumns,
					BuiltInCategory.OST_Floors,
					BuiltInCategory.OST_Walls,
					BuiltInCategory.OST_StructuralFoundation,
					BuiltInCategory.OST_Rebar,
					BuiltInCategory.OST_GenericModel
				});
				UpdaterRegistry.AddTrigger(id, filter, Element.GetChangeTypeElementAddition());
			}
		}
		catch
		{
		}
	}

	public static void mxNsP5uwdAx(UIControlledApplication uicontrolledApplication_0)
	{
		if (uicontrolledApplication_0 == null)
		{
			return;
		}
		try
		{
			UpdaterId id = new UpdaterId(uicontrolledApplication_0.ActiveAddInId, IHGsPueZ3hH);
			if (UpdaterRegistry.IsUpdaterRegistered(id))
			{
				UpdaterRegistry.UnregisterUpdater(id);
			}
		}
		catch
		{
		}
	}

	static IdentityCloneDetectorUpdater()
	{
		IHGsPueZ3hH = new Guid("8F145AC8-42A9-4E68-9A7B-D1C0F83491E2");
	}

	internal static bool BbcyW8weCNH4IC6hOFyc()
	{
		return tqbJNOweLRiCyXpuLNvH == null;
	}
}
