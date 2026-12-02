using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Detailing.QuickRebarSchedule;

public class QuickRebarScheduleUpdater : IUpdater
{
	private sealed class ppYri9RH1cPal4Gwe4bW : IDisposable
	{
		private readonly UpdaterId NJpRH7rZfSV;

		private bool diARHOtcktB;

		internal static object DRN9JW0oGVXWTIQ5NklQ;

		public ppYri9RH1cPal4Gwe4bW(UpdaterId updaterId_1, bool bool_1)
		{
			NJpRH7rZfSV = updaterId_1;
			diARHOtcktB = bool_1;
		}

		public void Dispose()
		{
			if (!diARHOtcktB)
			{
				return;
			}
			diARHOtcktB = false;
			try
			{
				if (UpdaterRegistry.IsUpdaterRegistered(NJpRH7rZfSV) && !UpdaterRegistry.IsUpdaterEnabled(NJpRH7rZfSV))
				{
					UpdaterRegistry.EnableUpdater(NJpRH7rZfSV);
				}
			}
			catch
			{
			}
		}

		internal static bool lRKmHm0ohGggP6CwUnVv()
		{
			return DRN9JW0oGVXWTIQ5NklQ == null;
		}
	}

	private static UpdaterId JOTCTK5LDUx;

	private double beiCTErsvD6;

	private double GjFCT4irTkM;

	private double sFECToDy0ie;

	private bool kk9CTkbkCnv;

	private static readonly Guid wQ8CTAfJFwV;

	internal static object MLsOlXwExm7ywqKLDhDo;

	public QuickRebarScheduleUpdater(AddInId addInId_0, double double_3, double double_4, double double_5, bool bool_1)
	{
		JOTCTK5LDUx = new UpdaterId(addInId_0, wQ8CTAfJFwV);
		beiCTErsvD6 = double_3;
		GjFCT4irTkM = double_4;
		sFECToDy0ie = double_5;
		kk9CTkbkCnv = bool_1;
	}

	public void Execute(UpdaterData updaterData_0)
	{
		Document document = updaterData_0.GetDocument();
		ICollection<ElementId> addedElementIds = updaterData_0.GetAddedElementIds();
		ICollection<ElementId> modifiedElementIds = updaterData_0.GetModifiedElementIds();
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		if (addedElementIds != null)
		{
			foreach (ElementId item in addedElementIds)
			{
				hashSet.Add(item);
			}
		}
		if (modifiedElementIds != null)
		{
			foreach (ElementId item2 in modifiedElementIds)
			{
				hashSet.Add(item2);
			}
		}
		foreach (ElementId item3 in hashSet)
		{
			Element element = document.GetElement(item3);
			if (RebarScheduleParameterCalculator.d5jCTXCQ8fo(element))
			{
				RebarScheduleParameterCalculator.rFLCTffVvmo(element, beiCTErsvD6, GjFCT4irTkM, sFECToDy0ie, kk9CTkbkCnv);
			}
		}
	}

	public static IDisposable hg1CTqvsJP2(AddInId addInId_0)
	{
		UpdaterId updaterId = new UpdaterId(addInId_0, wQ8CTAfJFwV);
		bool bool_ = false;
		try
		{
			if (UpdaterRegistry.IsUpdaterRegistered(updaterId) && UpdaterRegistry.IsUpdaterEnabled(updaterId))
			{
				UpdaterRegistry.DisableUpdater(updaterId);
				bool_ = true;
			}
		}
		catch
		{
		}
		return new ppYri9RH1cPal4Gwe4bW(updaterId, bool_);
	}

	public string GetAdditionalInformation()
	{
		return "Updates Rebar Schedule parameters automatically";
	}

	public ChangePriority GetChangePriority()
	{
		return ChangePriority.Rebar;
	}

	public UpdaterId GetUpdaterId()
	{
		return JOTCTK5LDUx;
	}

	public string GetUpdaterName()
	{
		return "HT Quick Rebar Schedule Updater";
	}

	public static void qteCTgr8Qud(AddInId addInId_0, double double_3, double double_4, double double_5, bool bool_1)
	{
		QuickRebarScheduleUpdater quickRebarScheduleUpdater = new QuickRebarScheduleUpdater(addInId_0, double_3, double_4, double_5, bool_1);
		if (UpdaterRegistry.IsUpdaterRegistered(quickRebarScheduleUpdater.GetUpdaterId()))
		{
			try
			{
				UpdaterRegistry.UnregisterUpdater(quickRebarScheduleUpdater.GetUpdaterId());
			}
			catch
			{
			}
		}
		UpdaterRegistry.RegisterUpdater(quickRebarScheduleUpdater, isOptional: true);
		ElementCategoryFilter filter = new ElementCategoryFilter(BuiltInCategory.OST_Rebar);
		UpdaterRegistry.AddTrigger(quickRebarScheduleUpdater.GetUpdaterId(), filter, Element.GetChangeTypeElementAddition());
		UpdaterRegistry.AddTrigger(quickRebarScheduleUpdater.GetUpdaterId(), filter, Element.GetChangeTypeGeometry());
		UpdaterRegistry.AddTrigger(quickRebarScheduleUpdater.GetUpdaterId(), filter, Element.GetChangeTypeAny());
	}

	public static void jb0CTaHiXph(AddInId addInId_0)
	{
		try
		{
			UpdaterId id = new UpdaterId(addInId_0, wQ8CTAfJFwV);
			if (UpdaterRegistry.IsUpdaterRegistered(id))
			{
				UpdaterRegistry.UnregisterUpdater(id);
			}
		}
		catch
		{
		}
	}

	static QuickRebarScheduleUpdater()
	{
		wQ8CTAfJFwV = new Guid("A3B5C7D9-1234-4A8E-9C7B-6F2A5B8E9D00");
	}

	internal static bool VbsfslwEm9uNaAvDtmmj()
	{
		return MLsOlXwExm7ywqKLDhDo == null;
	}
}
