using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.Beam.ReassignLevel;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;

internal static class LevelReassigner
{
	internal class ho9TDZJGS2FSZtpBoAKl
	{
		[CompilerGenerated]
		private int S68JGW866iu;

		[CompilerGenerated]
		private int IyMJG8PkWIQ;

		[CompilerGenerated]
		private int K99JG5UeR43;

		[CompilerGenerated]
		private readonly List<string> dBvJGuBDYfH = new List<string>();

		internal static object txxTj4fHP5TZ9cQHI6wy;

		public int BeamSuccessCount
		{
			[CompilerGenerated]
			get
			{
				return S68JGW866iu;
			}
			[CompilerGenerated]
			set
			{
				S68JGW866iu = value;
			}
		}

		public int FloorSuccessCount
		{
			[CompilerGenerated]
			get
			{
				return IyMJG8PkWIQ;
			}
			[CompilerGenerated]
			set
			{
				IyMJG8PkWIQ = value;
			}
		}

		public int FailCount
		{
			[CompilerGenerated]
			get
			{
				return K99JG5UeR43;
			}
			[CompilerGenerated]
			set
			{
				K99JG5UeR43 = value;
			}
		}

		public List<string> Errors
		{
			[CompilerGenerated]
			get
			{
				return dBvJGuBDYfH;
			}
		}

		internal static bool ccFjyxfHRdQpGs0bnk3F()
		{
			return txxTj4fHP5TZ9cQHI6wy == null;
		}
	}

	internal static object tNK43oQ6G4KS5Wsn6djb;

	internal static ho9TDZJGS2FSZtpBoAKl Dxbl6MAwyKp(Document document_0, IList<ElementId> ilist_0, object object_1)
	{
		ho9TDZJGS2FSZtpBoAKl ho9TDZJGS2FSZtpBoAKl2 = new ho9TDZJGS2FSZtpBoAKl();
		using TransactionGroup transactionGroup = new TransactionGroup(document_0, "Gan lai Level");
		transactionGroup.Start();
		using (Transaction transaction = new Transaction(document_0, "Reassign Level"))
		{
			transaction.Start();
			foreach (ElementId item in ilist_0)
			{
				Element element = document_0.GetElement(item);
				if (element != null)
				{
					try
					{
						if (!(element is FamilyInstance familyInstance) || familyInstance.Category.Id.bqynAg4Pog4() != -2001320)
						{
							if (!(element is Floor element_))
							{
								ho9TDZJGS2FSZtpBoAKl2.FailCount++;
								continue;
							}
							eKyl6xk8xKB(element_, object_1);
							ho9TDZJGS2FSZtpBoAKl2.FloorSuccessCount++;
						}
						else
						{
							Fwll69RCuIJ(familyInstance, object_1);
							ho9TDZJGS2FSZtpBoAKl2.BeamSuccessCount++;
						}
					}
					catch (Exception ex)
					{
						ho9TDZJGS2FSZtpBoAKl2.FailCount++;
						ho9TDZJGS2FSZtpBoAKl2.Errors.Add($"Element {item.bqynAg4Pog4()}: {ex.Message}");
					}
				}
				else
				{
					ho9TDZJGS2FSZtpBoAKl2.FailCount++;
				}
			}
			transaction.Commit();
		}
		transactionGroup.Assimilate();
		return ho9TDZJGS2FSZtpBoAKl2;
	}

	private static void Fwll69RCuIJ(Element element_0, object object_1)
	{
		Document document = element_0.Document;
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
		if (parameter == null || parameter.IsReadOnly)
		{
			throw new InvalidOperationException("Khong the doc/set Level param cua dam");
		}
		ElementId elementId = parameter.AsElementId();
		if (!(document.GetElement(elementId) is Level level))
		{
			throw new InvalidOperationException("Khong tim thay Level hien tai cua dam");
		}
		if (!(elementId == ((Element)object_1).Id))
		{
			double elevation = level.Elevation;
			double elevation2 = ((Level)object_1).Elevation;
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END0_ELEVATION);
			Parameter parameter3 = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END1_ELEVATION);
			double num = parameter2?.AsDouble() ?? 0.0;
			double num2 = parameter3?.AsDouble() ?? 0.0;
			double num3 = elevation + num;
			double num4 = elevation + num2;
			parameter.Set(((Element)object_1).Id);
			double value = num3 - elevation2;
			double value2 = num4 - elevation2;
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				parameter2.Set(value);
			}
			if (parameter3 != null && !parameter3.IsReadOnly)
			{
				parameter3.Set(value2);
			}
		}
	}

	private static void eKyl6xk8xKB(Element element_0, object object_1)
	{
		Document document = element_0.Document;
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.LEVEL_PARAM);
		if (parameter != null && !parameter.IsReadOnly)
		{
			ElementId elementId = parameter.AsElementId();
			if (document.GetElement(elementId) is Level level)
			{
				if (!(elementId == ((Element)object_1).Id))
				{
					double elevation = level.Elevation;
					double elevation2 = ((Level)object_1).Elevation;
					Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM);
					double num = parameter2?.AsDouble() ?? 0.0;
					double num2 = elevation + num;
					parameter.Set(((Element)object_1).Id);
					double value = num2 - elevation2;
					if (parameter2 != null && !parameter2.IsReadOnly)
					{
						parameter2.Set(value);
					}
				}
				return;
			}
			throw new InvalidOperationException("Khong tim thay Level hien tai cua san");
		}
		throw new InvalidOperationException("Khong the doc/set Level param cua san");
	}

	internal static bool LNVCDWQ6hWYObnhe7FKp()
	{
		return tNK43oQ6G4KS5Wsn6djb == null;
	}
}
