#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Unsorted;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.CreateAnalyticalModel;

using Parameter = Autodesk.Revit.DB.Parameter;

using Floor = Autodesk.Revit.DB.Floor;
using Wall = Autodesk.Revit.DB.Wall;

public class AnalyticalModelCreationService
{
	internal sealed class EdQx45vYx6IWgOnbuqxl
	{
		internal CurveLoop qEivYmaK760;

		internal List<CurveLoop> cVbvYjtOLUb = new List<CurveLoop>();

		internal static object Qhg8mQImooMKVT0RpAnQ;

		internal static bool ISM7kAImkWG0DdNiellW()
		{
			return Qhg8mQImooMKVT0RpAnQ == null;
		}
	}

	private readonly Document Cx3jswktK6Z;

	private AnalyticalCreationOptions fGgjsQmPY25;

	private readonly List<double> q60js67XRE9 = new List<double>();

	private static object Dc5EDU6rQebEJQBpAmR2;

	public AnalyticalModelCreationService(Document document_1)
	{
		Cx3jswktK6Z = document_1 ?? throw new ArgumentNullException("doc");
	}

	public AnalyticalCreationResult AxCjnZfSyXZ(AnalyticalCreationOptions analyticalCreationOptions_1)
	{
		fGgjsQmPY25 = analyticalCreationOptions_1;
		AnalyticalCreationResult analyticalCreationResult2 = new AnalyticalCreationResult();
		try
		{
			File.WriteAllText("f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\diagnostic_log_service.txt", "Service Execution Started\n");
		}
		catch
		{
		}
		using TransactionGroup transactionGroup = new TransactionGroup(Cx3jswktK6Z, "Chuyen So Do Tinh");
		transactionGroup.Start();
		try
		{
			List<Element> list = zoHjnRm3VyN(analyticalCreationOptions_1);
			q60js67XRE9.Clear();
			AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(Cx3jswktK6Z);
			List<Curve> list2 = new List<Curve>();
			List<XYZ> list_ = FZwjnalCkV7(list2);
			List<Element> list3 = new List<Element>();
			List<Element> list4 = new List<Element>();
			List<Element> list5 = new List<Element>();
			List<Element> list6 = new List<Element>();
			List<Element> list7 = new List<Element>();
			List<Element> list8 = new List<Element>();
			foreach (Element item in list)
			{
				ElementId elementId = item.Category?.Id;
				if (elementId == null)
				{
					continue;
				}
				if (!(elementId == new ElementId(BuiltInCategory.OST_StructuralColumns)))
				{
					if (elementId == new ElementId(BuiltInCategory.OST_StructuralFraming))
					{
						list4.Add(item);
					}
					else if (!(elementId == new ElementId(BuiltInCategory.OST_Floors)))
					{
						if (elementId == new ElementId(BuiltInCategory.OST_Walls))
						{
							list6.Add(item);
						}
						else if (elementId == new ElementId(BuiltInCategory.OST_StructuralFoundation))
						{
							if (!gAOjsTgNAXr(item))
							{
								list7.Add(item);
							}
							else
							{
								list8.Add(item);
							}
						}
					}
					else
					{
						list5.Add(item);
					}
				}
				else
				{
					list3.Add(item);
				}
			}
			List<(XYZ, double, double)> list9 = new List<(XYZ, double, double)>();
			List<Curve> list10 = new List<Curve>();
			List<List<XYZ>> list11 = new List<List<XYZ>>();
			using (Transaction transaction = new Transaction(Cx3jswktK6Z, "Tao Analytical Model"))
			{
				transaction.Start();
				foreach (Element item2 in list3)
				{
					try
					{
						BWDjnomaasZ(item2, list_, list2, analyticalToPhysicalAssociationManager, analyticalCreationOptions_1, analyticalCreationResult2, list9);
					}
					catch (Exception ex)
					{
						analyticalCreationResult2.Errors.Add($"[{item2.Id}] Column: {ex.Message}");
					}
				}
				List<(Element, XYZ, XYZ, bool, bool)> list12 = new List<(Element, XYZ, XYZ, bool, bool)>();
				foreach (Element item3 in list4)
				{
					try
					{
						if (!(item3.Location is LocationCurve locationCurve) || locationCurve.Curve is Line)
						{
							sfrjnAHRXOl(item3, list9, list2, list6, analyticalToPhysicalAssociationManager, analyticalCreationOptions_1, analyticalCreationResult2, list12);
						}
						else
						{
							GIDjnpOMKLE(item3, locationCurve.Curve, analyticalToPhysicalAssociationManager, analyticalCreationOptions_1, analyticalCreationResult2, list10, list11);
						}
					}
					catch (Exception ex2)
					{
						analyticalCreationResult2.Errors.Add($"[{item3.Id}] Beam collect: {ex2.Message}");
					}
				}
				if (analyticalCreationOptions_1.ProcessBeamIntersections)
				{
					FHnjnFnNlTu(list12, list2, list6, list10, analyticalCreationOptions_1);
				}
				foreach (var item4 in list12)
				{
					try
					{
						lokjndh6poQ(item4.Item1, item4.Item2, item4.Item3, analyticalToPhysicalAssociationManager, analyticalCreationOptions_1, analyticalCreationResult2, list10);
					}
					catch (Exception ex3)
					{
						analyticalCreationResult2.Errors.Add($"[{item4.Item1.Id}] Beam create: {ex3.Message}");
					}
				}
				foreach (Element item5 in list5)
				{
					try
					{
						a0vjntifE3I(item5, list10, list9, list11, analyticalToPhysicalAssociationManager, analyticalCreationOptions_1, analyticalCreationResult2);
					}
					catch (Exception ex4)
					{
						analyticalCreationResult2.Errors.Add($"[{item5.Id}] Floor: {ex4.Message}");
					}
				}
				foreach (Element item6 in list6)
				{
					try
					{
						oRFjsNgjlko(item6, list2, list9, list10, analyticalToPhysicalAssociationManager, analyticalCreationOptions_1, analyticalCreationResult2);
					}
					catch (Exception ex5)
					{
						analyticalCreationResult2.Errors.Add($"[{item6.Id}] Wall: {ex5.Message}");
					}
				}
				List<(Element, ElementId, CurveLoop)> list13 = new List<(Element, ElementId, CurveLoop)>();
				foreach (Element item7 in list7)
				{
					try
					{
						iHvjnBnLARd(item7, analyticalToPhysicalAssociationManager, analyticalCreationOptions_1, analyticalCreationResult2);
						if (!analyticalToPhysicalAssociationManager.HasAssociation(item7.Id))
						{
							continue;
						}
						foreach (ElementId associatedElementId in analyticalToPhysicalAssociationManager.GetAssociatedElementIds(item7.Id))
						{
							if (Cx3jswktK6Z.GetElement(associatedElementId) is AnalyticalPanel analyticalPanel)
							{
								CurveLoop outerContour = analyticalPanel.GetOuterContour();
								if (outerContour != null)
								{
									list13.Add((item7, analyticalPanel.Id, outerContour));
								}
							}
						}
					}
					catch (Exception ex6)
					{
						analyticalCreationResult2.Errors.Add($"[{item7.Id}] Foundation: {ex6.Message}");
					}
				}
				if (analyticalCreationOptions_1.DeleteExisting)
				{
					foreach (ElementId item8 in new FilteredElementCollector(Cx3jswktK6Z).OfClass(typeof(BoundaryConditions)).WhereElementIsNotElementType().ToElementIds())
					{
						if (item8 != ElementId.InvalidElementId)
						{
							try
							{
								Cx3jswktK6Z.Delete(item8);
							}
							catch
							{
							}
						}
					}
				}
				foreach (Element item9 in list8)
				{
					try
					{
						XYZ xYZ = y3NjsZ1bwwc(item9);
						if (xYZ == null)
						{
							continue;
						}
						ElementId elementId2 = fGqjsPko319(xYZ, list13);
						if (elementId2 == ElementId.InvalidElementId)
						{
							analyticalCreationResult2.Errors.Add($"Coc [{item9.Id}] khong nam duoi mong nao nen khong the tao Point Boundary Condition.");
							continue;
						}
						double z_TranslationSpringModulus = 762000.0;
						BoundaryConditions boundaryConditions = null;
						if (Cx3jswktK6Z.GetElement(elementId2) is AnalyticalPanel analyticalPanel2)
						{
							Reference reference = null;
							XYZ xYZ2 = null;
							CurveLoop outerContour2 = analyticalPanel2.GetOuterContour();
							if (outerContour2 != null)
							{
								foreach (Curve item10 in outerContour2)
								{
									try
									{
										AnalyticalModelSelector selector = new AnalyticalModelSelector(item10, AnalyticalCurveSelector.StartPoint);
										reference = analyticalPanel2.GetReference(selector);
										if (reference != null)
										{
											xYZ2 = item10.GetEndPoint(0);
											break;
										}
									}
									catch
									{
									}
								}
							}
							if (reference != null)
							{
								boundaryConditions = Cx3jswktK6Z.Create.NewPointBoundaryConditions(reference, TranslationRotationValue.Release, 0.0, TranslationRotationValue.Release, 0.0, TranslationRotationValue.Spring, z_TranslationSpringModulus, TranslationRotationValue.Release, 0.0, TranslationRotationValue.Release, 0.0, TranslationRotationValue.Release, 0.0);
								if (boundaryConditions != null && xYZ2 != null)
								{
									XYZ xYZ3 = xYZ - xYZ2;
									if (!(xYZ3.GetLength() <= 0.001))
									{
										ElementTransformUtils.MoveElement(Cx3jswktK6Z, boundaryConditions.Id, xYZ3);
									}
								}
							}
						}
						if (boundaryConditions == null)
						{
							continue;
						}
						analyticalCreationResult2.CreatedCount++;
						if (analyticalCreationOptions_1.AssociatePhysical)
						{
							try
							{
								analyticalToPhysicalAssociationManager.AddAssociation(boundaryConditions.Id, item9.Id);
							}
							catch
							{
							}
						}
					}
					catch (Exception ex7)
					{
						analyticalCreationResult2.Errors.Add($"[{item9.Id}] Pile boundary condition error: {ex7.Message}");
					}
				}
				transaction.Commit();
			}
			transactionGroup.Assimilate();
			return analyticalCreationResult2;
		}
		catch (Exception ex8)
		{
			transactionGroup.RollBack();
			throw new InvalidOperationException("Loi khi chuyen doi: " + ex8.Message, ex8);
		}
	}

	private bool zqmjnPRpdEm(Element element_0, AnalyticalCreationOptions analyticalCreationOptions_1)
	{
		if (analyticalCreationOptions_1.AllowedTypeIds == null || analyticalCreationOptions_1.AllowedTypeIds.Count == 0)
		{
			return true;
		}
		ElementId typeId = element_0.GetTypeId();
		if (typeId == ElementId.InvalidElementId)
		{
			return true;
		}
		return analyticalCreationOptions_1.AllowedTypeIds.Contains(typeId);
	}

	internal List<Element> zoHjnRm3VyN(AnalyticalCreationOptions analyticalCreationOptions_1)
	{
		List<Element> list = new List<Element>();
		if (analyticalCreationOptions_1.ScopeMode != ScopeMode.PickOnModel || analyticalCreationOptions_1.PickedElementIds == null)
		{
			if (analyticalCreationOptions_1.IncludeColumns)
			{
				IEnumerable<Element> source = JPCjnJ47604(BuiltInCategory.OST_StructuralColumns, analyticalCreationOptions_1);
				list.AddRange(source.Where((Element e) => zqmjnPRpdEm(e, analyticalCreationOptions_1)));
			}
			if (analyticalCreationOptions_1.IncludeBeams)
			{
				if (analyticalCreationOptions_1.ScopeMode != ScopeMode.ByLevel || analyticalCreationOptions_1.SelectedLevelIds == null)
				{
					IEnumerable<Element> source2 = JPCjnJ47604(BuiltInCategory.OST_StructuralFraming, analyticalCreationOptions_1);
					list.AddRange(source2.Where((Element e) => zqmjnPRpdEm(e, analyticalCreationOptions_1)));
				}
				else
				{
					IEnumerable<Element> source3 = pUbjnbToLHk(analyticalCreationOptions_1);
					list.AddRange(source3.Where((Element e) => zqmjnPRpdEm(e, analyticalCreationOptions_1)));
				}
			}
			if (analyticalCreationOptions_1.IncludeWalls)
			{
				IEnumerable<Element> source4 = ieNjnDkfWI3(analyticalCreationOptions_1);
				list.AddRange(source4.Where((Element e) => zqmjnPRpdEm(e, analyticalCreationOptions_1)));
			}
			if (analyticalCreationOptions_1.IncludeFloors)
			{
				IEnumerable<Element> source5 = JPCjnJ47604(BuiltInCategory.OST_Floors, analyticalCreationOptions_1);
				list.AddRange(source5.Where((Element e) => zqmjnPRpdEm(e, analyticalCreationOptions_1)));
			}
			if (analyticalCreationOptions_1.IncludeFoundations || analyticalCreationOptions_1.IncludePiles)
			{
				foreach (Element item in (from e in JPCjnJ47604(BuiltInCategory.OST_StructuralFoundation, analyticalCreationOptions_1)
					where zqmjnPRpdEm(e, analyticalCreationOptions_1)
					select e).ToList())
				{
					if (x1gjs3CoHmK(item))
					{
						continue;
					}
					if (!gAOjsTgNAXr(item))
					{
						if (analyticalCreationOptions_1.IncludeFoundations)
						{
							list.Add(item);
						}
					}
					else if (analyticalCreationOptions_1.IncludePiles)
					{
						list.Add(item);
					}
				}
			}
			return list;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("=== CollectPhysicalElements Debug ===");
			foreach (ElementId pickedElementId in analyticalCreationOptions_1.PickedElementIds)
			{
				Element element = Cx3jswktK6Z.GetElement(pickedElementId);
				if (element != null)
				{
					bool value = eyyjnv8dbS5(element, analyticalCreationOptions_1);
					bool value2 = zqmjnPRpdEm(element, analyticalCreationOptions_1);
					bool value3 = x1gjs3CoHmK(element);
					if (element.Category?.Id.bqynAg4Pog4() == -2000032L)
					{
						StringBuilder stringBuilder2 = stringBuilder;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(64, 5, stringBuilder2);
						handler.AppendLiteral("- Floor: ");
						handler.AppendFormatted(pickedElementId);
						handler.AppendLiteral(", Name: ");
						handler.AppendFormatted(element.Name);
						handler.AppendLiteral(", IsTargetCategory: ");
						handler.AppendFormatted(value);
						handler.AppendLiteral(", IsAllowedType: ");
						handler.AppendFormatted(value2);
						handler.AppendLiteral(", IsLean: ");
						handler.AppendFormatted(value3);
						stringBuilder2.AppendLine(ref handler);
					}
				}
			}
			File.WriteAllText("f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\diagnostic_collect_log.txt", stringBuilder.ToString());
		}
		catch
		{
		}
		foreach (ElementId pickedElementId2 in analyticalCreationOptions_1.PickedElementIds)
		{
			Element element2 = Cx3jswktK6Z.GetElement(pickedElementId2);
			if (element2 != null && eyyjnv8dbS5(element2, analyticalCreationOptions_1) && zqmjnPRpdEm(element2, analyticalCreationOptions_1) && !x1gjs3CoHmK(element2))
			{
				if (!gAOjsTgNAXr(element2))
				{
					list.Add(element2);
				}
				else if (analyticalCreationOptions_1.IncludePiles)
				{
					list.Add(element2);
				}
			}
		}
		return list;
	}

	private IEnumerable<Element> JPCjnJ47604(BuiltInCategory builtInCategory_0, AnalyticalCreationOptions analyticalCreationOptions_1)
	{
		FilteredElementCollector filteredElementCollector = new FilteredElementCollector(Cx3jswktK6Z).OfCategory(builtInCategory_0).WhereElementIsNotElementType();
		if (analyticalCreationOptions_1.ScopeMode == ScopeMode.ByLevel && analyticalCreationOptions_1.SelectedLevelIds != null)
		{
			HashSet<ElementId> L1fvY0GDONL = new HashSet<ElementId>(analyticalCreationOptions_1.SelectedLevelIds);
			if (builtInCategory_0 == BuiltInCategory.OST_Floors || builtInCategory_0 == BuiltInCategory.OST_StructuralFoundation)
			{
				return from e in filteredElementCollector.ToElements()
					where e.LevelId != ElementId.InvalidElementId && L1fvY0GDONL.Contains(e.LevelId)
					select e;
			}
			LogicalOrFilter filter = new LogicalOrFilter(((IEnumerable<ElementId>)analyticalCreationOptions_1.SelectedLevelIds).Select((Func<ElementId, ElementFilter>)((ElementId id) => new ElementLevelFilter(id))).ToList());
			filteredElementCollector = filteredElementCollector.WherePasses(filter);
		}
		return filteredElementCollector.ToElements();
	}

	private IEnumerable<Element> ieNjnDkfWI3(AnalyticalCreationOptions analyticalCreationOptions_1)
	{
		FilteredElementCollector filteredElementCollector = new FilteredElementCollector(Cx3jswktK6Z).OfCategory(BuiltInCategory.OST_Walls).OfClass(typeof(Wall)).WhereElementIsNotElementType();
		if (analyticalCreationOptions_1.ScopeMode == ScopeMode.ByLevel && analyticalCreationOptions_1.SelectedLevelIds != null)
		{
			LogicalOrFilter filter = new LogicalOrFilter(((IEnumerable<ElementId>)analyticalCreationOptions_1.SelectedLevelIds).Select((Func<ElementId, ElementFilter>)((ElementId id) => new ElementLevelFilter(id))).ToList());
			filteredElementCollector = filteredElementCollector.WherePasses(filter);
		}
		return from e in filteredElementCollector.ToElements()
			where e is Wall wall && wall.StructuralUsage != StructuralWallUsage.NonBearing
			select e;
	}

	private IEnumerable<Element> pUbjnbToLHk(AnalyticalCreationOptions analyticalCreationOptions_1)
	{
		IList<Element> source = new FilteredElementCollector(Cx3jswktK6Z).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements();
		HashSet<ElementId> w4gvYfsIawi = new HashSet<ElementId>(analyticalCreationOptions_1.SelectedLevelIds);
		return source.Where((Element beam) =>
		{
			Parameter parameter = beam.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
			if (parameter != null)
			{
				ElementId item = parameter.AsElementId();
				if (w4gvYfsIawi.Contains(item))
				{
					return true;
				}
			}
			Parameter parameter2 = beam.get_Parameter(BuiltInParameter.INSTANCE_SCHEDULE_ONLY_LEVEL_PARAM);
			if (parameter2 != null)
			{
				ElementId item2 = parameter2.AsElementId();
				if (w4gvYfsIawi.Contains(item2))
				{
					return true;
				}
			}
			return false;
		});
	}

	private bool eyyjnv8dbS5(Element element_0, AnalyticalCreationOptions analyticalCreationOptions_1)
	{
		if (element_0.Category == null)
		{
			return false;
		}
		ElementId id = element_0.Category.Id;
		if (analyticalCreationOptions_1.IncludeColumns && id == new ElementId(BuiltInCategory.OST_StructuralColumns))
		{
			return true;
		}
		if (!analyticalCreationOptions_1.IncludeBeams || !(id == new ElementId(BuiltInCategory.OST_StructuralFraming)))
		{
			if (!analyticalCreationOptions_1.IncludeWalls || !(id == new ElementId(BuiltInCategory.OST_Walls)))
			{
				if (!analyticalCreationOptions_1.IncludeFloors || !(id == new ElementId(BuiltInCategory.OST_Floors)))
				{
					if ((analyticalCreationOptions_1.IncludeFoundations || analyticalCreationOptions_1.IncludePiles) && id == new ElementId(BuiltInCategory.OST_StructuralFoundation))
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return true;
		}
		return true;
	}

	private void iHvjnBnLARd(Element element_0, AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0, AnalyticalCreationOptions analyticalCreationOptions_1, AnalyticalCreationResult analyticalCreationResult_0)
	{
		ElementId id = element_0.Id;
		bool flag = analyticalToPhysicalAssociationManager_0.HasAssociation(id);
		if ((analyticalCreationOptions_1.OnlyMissing && !analyticalCreationOptions_1.DeleteExisting) & flag)
		{
			analyticalCreationResult_0.SkippedCount++;
			return;
		}
		if (analyticalCreationOptions_1.DeleteExisting & flag)
		{
			foreach (ElementId associatedElementId in analyticalToPhysicalAssociationManager_0.GetAssociatedElementIds(id))
			{
				if (associatedElementId != ElementId.InvalidElementId)
				{
					Cx3jswktK6Z.Delete(associatedElementId);
				}
			}
		}
		ElementId elementId = ElementId.InvalidElementId;
		string text = null;
		try
		{
			elementId = sIQjnG2G7hZ(element_0);
		}
		catch (Exception ex)
		{
			text = ex.Message;
			Trace.WriteLine($"[AnalyticalModelService] Create failed [{element_0.Id}]: {ex.Message}");
		}
		object obj;
		if (elementId == null || elementId == ElementId.InvalidElementId)
		{
			Category category = element_0.Category;
			if (category == null)
			{
				obj = null;
			}
			else
			{
				obj = category.Name;
				if (obj != null)
				{
					goto IL_00d4;
				}
			}
			obj = "";
			goto IL_00d4;
		}
		if (element_0.LevelId != ElementId.InvalidElementId)
		{
			Element element = Cx3jswktK6Z.GetElement(elementId);
			rYDjscwxJ4Q(element, element_0.LevelId);
		}
		try
		{
			JH5jnWgUpnc(element_0, elementId, analyticalCreationOptions_1);
		}
		catch (Exception ex2)
		{
			Trace.WriteLine($"[AnalyticalModelService] AssignSection failed [{element_0.Id}]: {ex2.Message}");
		}
		if (analyticalCreationOptions_1.AssociatePhysical)
		{
			try
			{
				analyticalToPhysicalAssociationManager_0.AddAssociation(elementId, id);
			}
			catch (Exception ex3)
			{
				Trace.WriteLine($"[AnalyticalModelService] AddAssociation failed [{element_0.Id}]: {ex3.Message}");
			}
		}
		analyticalCreationResult_0.CreatedCount++;
		return;
		IL_00d4:
		string value = (string)obj;
		string value2 = text ?? "AnalyticalMember/Panel.Create tra ve null";
		analyticalCreationResult_0.Errors.Add($"[{element_0.Id}] {value} - {element_0.Name}: {value2}");
		analyticalCreationResult_0.SkippedCount++;
	}

	private ElementId sIQjnG2G7hZ(Element element_0)
	{
		ElementId elementId = element_0.Category?.Id;
		if (elementId == null)
		{
			return ElementId.InvalidElementId;
		}
		if (!(elementId == new ElementId(BuiltInCategory.OST_StructuralColumns)))
		{
			if (elementId == new ElementId(BuiltInCategory.OST_StructuralFraming))
			{
				return oKQjnQ8O9XX(element_0);
			}
			if (!(elementId == new ElementId(BuiltInCategory.OST_Walls)))
			{
				if (!(elementId == new ElementId(BuiltInCategory.OST_Floors)))
				{
					if (!(elementId == new ElementId(BuiltInCategory.OST_StructuralFoundation)))
					{
						return ElementId.InvalidElementId;
					}
					return fyMjn2l2oob(element_0);
				}
				return JsNjn0vUG1Y(element_0 as Floor);
			}
			return RXLjnX43h4Y(element_0 as Wall);
		}
		return uwVjnh13um1(element_0);
	}

	private ElementId uwVjnh13um1(Element element_0)
	{
		List<Curve> list = new List<Curve>();
		if (!(element_0.Location is LocationCurve locationCurve))
		{
			if (element_0.Location is LocationPoint locationPoint)
			{
				list = kbajnkMyIED(element_0, locationPoint, locationPoint.Point);
			}
		}
		else
		{
			list.Add(locationCurve.Curve);
		}
		if (list != null && list.Count != 0)
		{
			ElementId elementId = ElementId.InvalidElementId;
			AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(Cx3jswktK6Z);
			{
				foreach (Curve item in list)
				{
					AnalyticalMember analyticalMember = AnalyticalMember.Create(Cx3jswktK6Z, item);
					if (analyticalMember != null)
					{
						elementId = analyticalMember.Id;
						if (element_0.LevelId != ElementId.InvalidElementId)
						{
							rYDjscwxJ4Q(analyticalMember, element_0.LevelId);
						}
						try
						{
							analyticalToPhysicalAssociationManager.AddAssociation(elementId, element_0.Id);
						}
						catch
						{
						}
					}
				}
				return elementId;
			}
		}
		return ElementId.InvalidElementId;
	}

	private Curve uibjnwNmuGu(Curve curve_0, AnalyticalCreationOptions analyticalCreationOptions_1)
	{
		if (!(curve_0 == null) && analyticalCreationOptions_1 != null && analyticalCreationOptions_1.BeamLevelTolerance > 0.0)
		{
			List<Level> list = new FilteredElementCollector(Cx3jswktK6Z).OfClass(typeof(Level)).Cast<Level>().ToList();
			if (list.Count == 0)
			{
				return curve_0;
			}
			XYZ xYZ = curve_0.GetEndPoint(0);
			XYZ xYZ2 = curve_0.GetEndPoint(1);
			double z = xYZ.Z;
			double num = double.MaxValue;
			double num2 = z;
			foreach (Level item in list)
			{
				double num3 = Math.Abs(item.ProjectElevation - z);
				if (num3 < num)
				{
					num = num3;
					num2 = item.ProjectElevation;
				}
			}
			double z2 = xYZ2.Z;
			double num4 = double.MaxValue;
			double num5 = z2;
			foreach (Level item2 in list)
			{
				double num6 = Math.Abs(item2.ProjectElevation - z2);
				if (num6 < num4)
				{
					num4 = num6;
					num5 = item2.ProjectElevation;
				}
			}
			bool flag = false;
			bool flag2 = false;
			if (num <= analyticalCreationOptions_1.BeamLevelTolerance)
			{
				xYZ = new XYZ(xYZ.X, xYZ.Y, num2);
				flag = true;
			}
			if (!(num4 > analyticalCreationOptions_1.BeamLevelTolerance))
			{
				xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, num5);
				flag2 = true;
			}
			try
			{
				string text = $"- [SnapBeamCurveToLevel] Curve startZ: {z * 304.8:F1}mm, endZ: {z2 * 304.8:F1}mm, Tolerance: {analyticalCreationOptions_1.BeamLevelTolerance * 304.8:F1}mm\n";
				text += $"  Start nearest Level: {num2 * 304.8:F1}mm, Dist: {num * 304.8:F1}mm, Snapped: {flag}\n";
				text += $"  End nearest Level: {num5 * 304.8:F1}mm, Dist: {num4 * 304.8:F1}mm, Snapped: {flag2}\n";
				File.AppendAllText("f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\diagnostic_log_service.txt", text);
			}
			catch
			{
			}
			if (!(curve_0 is Line))
			{
				if (flag)
				{
					double num7 = num2 - z;
					if (!(Math.Abs(num7) <= 0.0001))
					{
						Transform transform = Transform.CreateTranslation(new XYZ(0.0, 0.0, num7));
						return curve_0.CreateTransformed(transform);
					}
				}
			}
			else if (flag | flag2)
			{
				return Line.CreateBound(xYZ, xYZ2);
			}
			return curve_0;
		}
		return curve_0;
	}

	private ElementId oKQjnQ8O9XX(Element element_0)
	{
		if (element_0.Location is LocationCurve { Curve: var curve })
		{
			Curve curve2 = uibjnwNmuGu(curve, fGgjsQmPY25);
			if (curve2 is Line)
			{
				try
				{
					AnalyticalMember analyticalMember = AnalyticalMember.Create(Cx3jswktK6Z, curve2);
					if (analyticalMember != null)
					{
						if (element_0.LevelId != ElementId.InvalidElementId)
						{
							rYDjscwxJ4Q(analyticalMember, element_0.LevelId);
						}
						return analyticalMember.Id;
					}
				}
				catch
				{
				}
				return i28jnrFl4HS(element_0, curve2);
			}
			return usxjn6uPXD1(element_0, curve2);
		}
		return ElementId.InvalidElementId;
	}

	private ElementId usxjn6uPXD1(Element element_0, Curve curve_0)
	{
		int num = fGgjsQmPY25?.CurvedBeamSegments ?? 8;
		if (num < 2)
		{
			num = 2;
		}
		if (num > 50)
		{
			num = 50;
		}
		ElementId elementId = ElementId.InvalidElementId;
		List<XYZ> list = new List<XYZ>();
		for (int i = 0; i <= num; i++)
		{
			double parameter = (double)i / (double)num;
			list.Add(curve_0.Evaluate(parameter, normalized: true));
		}
		for (int j = 0; j < list.Count - 1; j++)
		{
			try
			{
				Line curve = Line.CreateBound(list[j], list[j + 1]);
				AnalyticalMember analyticalMember = AnalyticalMember.Create(Cx3jswktK6Z, curve);
				if (analyticalMember != null)
				{
					if (element_0.LevelId != ElementId.InvalidElementId)
					{
						rYDjscwxJ4Q(analyticalMember, element_0.LevelId);
					}
					if (elementId == ElementId.InvalidElementId)
					{
						elementId = analyticalMember.Id;
					}
				}
			}
			catch (Exception ex)
			{
				Trace.WriteLine($"[CurvedBeam] Segment {j} failed: {ex.Message}");
			}
		}
		return elementId;
	}

	private ElementId i28jnrFl4HS(Element element_0, Curve curve_0)
	{
		XYZ endPoint = curve_0.GetEndPoint(0);
		XYZ endPoint2 = curve_0.GetEndPoint(1);
		IList<Element> list = new FilteredElementCollector(Cx3jswktK6Z).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements();
		List<double> list2 = new List<double>();
		double num = 1.0;
		double z = endPoint.Z;
		foreach (Element item2 in list)
		{
			XYZ xYZ = null;
			if (item2.Location is LocationPoint locationPoint)
			{
				xYZ = locationPoint.Point;
			}
			else if (item2.Location is LocationCurve locationCurve)
			{
				xYZ = locationCurve.Curve.Evaluate(0.5, normalized: true);
			}
			if (xYZ == null)
			{
				continue;
			}
			double num2 = xYZ.Z;
			double num3 = num2;
			Parameter parameter = item2.get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM);
			Parameter parameter2 = item2.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
			if (parameter != null && parameter2 != null)
			{
				Level level = Cx3jswktK6Z.GetElement(parameter.AsElementId()) as Level;
				Level level2 = Cx3jswktK6Z.GetElement(parameter2.AsElementId()) as Level;
				double num4 = LA5jnSDMMnL(item2, BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM);
				double num5 = LA5jnSDMMnL(item2, BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM);
				if (level2 != null)
				{
					num2 = level2.ProjectElevation + num5;
				}
				if (level != null)
				{
					num3 = level.ProjectElevation + num4;
				}
			}
			double num6 = 1.0;
			if (z < num2 - num6 || z > num3 + num6)
			{
				continue;
			}
			try
			{
				IntersectionResult intersectionResult = curve_0.Project(xYZ);
				if (intersectionResult == null)
				{
					continue;
				}
				double parameter3 = intersectionResult.Parameter;
				if (Math.Sqrt(Math.Pow(intersectionResult.XYZPoint.X - xYZ.X, 2.0) + Math.Pow(intersectionResult.XYZPoint.Y - xYZ.Y, 2.0)) < num)
				{
					double num7 = curve_0.ComputeNormalizedParameter(parameter3);
					if (num7 > 0.01 && !(num7 >= 0.99))
					{
						list2.Add(parameter3);
					}
				}
			}
			catch
			{
			}
		}
		if (list2.Count != 0)
		{
			list2.Sort();
			List<Curve> list3 = new List<Curve>();
			double endParameter = curve_0.GetEndParameter(0);
			double endParameter2 = curve_0.GetEndParameter(1);
			List<double> list4 = new List<double> { endParameter };
			list4.AddRange(list2);
			list4.Add(endParameter2);
			for (int i = 0; i < list4.Count - 1; i++)
			{
				try
				{
					XYZ xYZ2 = curve_0.Evaluate(list4[i], normalized: false);
					XYZ xYZ3 = curve_0.Evaluate(list4[i + 1], normalized: false);
					if (xYZ2.DistanceTo(xYZ3) >= 0.1)
					{
						Line item = Line.CreateBound(xYZ2, xYZ3);
						list3.Add(item);
					}
				}
				catch
				{
				}
			}
			ElementId elementId = ElementId.InvalidElementId;
			{
				foreach (Curve item3 in list3)
				{
					try
					{
						AnalyticalMember analyticalMember = AnalyticalMember.Create(Cx3jswktK6Z, item3);
						if (analyticalMember != null)
						{
							if (element_0.LevelId != ElementId.InvalidElementId)
							{
								rYDjscwxJ4Q(analyticalMember, element_0.LevelId);
							}
							if (elementId == ElementId.InvalidElementId)
							{
								elementId = analyticalMember.Id;
							}
						}
					}
					catch
					{
					}
				}
				return elementId;
			}
		}
		try
		{
			object obj4;
			if (curve_0 is Line)
			{
				AnalyticalMember analyticalMember2 = AnalyticalMember.Create(Cx3jswktK6Z, curve_0);
				if (analyticalMember2 != null && element_0.LevelId != ElementId.InvalidElementId)
				{
					rYDjscwxJ4Q(analyticalMember2, element_0.LevelId);
				}
				if (analyticalMember2 == null)
				{
					obj4 = null;
				}
				else
				{
					obj4 = analyticalMember2.Id;
					if (obj4 != null)
					{
						goto IL_0341;
					}
				}
				obj4 = ElementId.InvalidElementId;
				goto IL_0341;
			}
			Line curve = Line.CreateBound(endPoint, endPoint2);
			AnalyticalMember analyticalMember3 = AnalyticalMember.Create(Cx3jswktK6Z, curve);
			if (analyticalMember3 != null && element_0.LevelId != ElementId.InvalidElementId)
			{
				rYDjscwxJ4Q(analyticalMember3, element_0.LevelId);
			}
			object obj5;
			if (analyticalMember3 != null)
			{
				obj5 = analyticalMember3.Id;
				if (obj5 != null)
				{
					goto IL_03d4;
				}
			}
			else
			{
				obj5 = null;
			}
			obj5 = ElementId.InvalidElementId;
			goto IL_03d4;
			IL_03d4:
			return (ElementId)obj5;
			IL_0341:
			return (ElementId)obj4;
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException($"Khong the tao Analytical cho dam {element_0.Id}: {ex.Message}", ex);
		}
	}

	private ElementId RXLjnX43h4Y(Wall wall_0)
	{
		object obj;
		if (wall_0 != null)
		{
			if (wall_0.Location is LocationCurve { Curve: var curve })
			{
				double num = ((Element)wall_0).get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM)?.AsDouble() ?? 0.0;
				if (num > 0.0)
				{
					XYZ endPoint = curve.GetEndPoint(0);
					XYZ endPoint2 = curve.GetEndPoint(1);
					double num2 = ((Element)wall_0).get_Parameter(BuiltInParameter.WALL_BASE_OFFSET)?.AsDouble() ?? 0.0;
					Parameter parameter = ((Element)wall_0).get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
					double num3 = 0.0;
					if (parameter != null && Cx3jswktK6Z.GetElement(parameter.AsElementId()) is Level level)
					{
						num3 = level.ProjectElevation;
					}
					double num4 = num3 + num2;
					double z = num4 + num;
					XYZ xYZ = new XYZ(endPoint.X, endPoint.Y, num4);
					XYZ xYZ2 = new XYZ(endPoint2.X, endPoint2.Y, num4);
					XYZ xYZ3 = new XYZ(endPoint2.X, endPoint2.Y, z);
					XYZ xYZ4 = new XYZ(endPoint.X, endPoint.Y, z);
					CurveLoop curveLoop = new CurveLoop();
					curveLoop.Append(Line.CreateBound(xYZ, xYZ2));
					curveLoop.Append(Line.CreateBound(xYZ2, xYZ3));
					curveLoop.Append(Line.CreateBound(xYZ3, xYZ4));
					curveLoop.Append(Line.CreateBound(xYZ4, xYZ));
					AnalyticalPanel analyticalPanel = AnalyticalPanel.Create(Cx3jswktK6Z, curveLoop);
					if (analyticalPanel != null)
					{
						obj = analyticalPanel.Id;
						if (obj != null)
						{
							goto IL_0170;
						}
					}
					else
					{
						obj = null;
					}
					obj = ElementId.InvalidElementId;
					goto IL_0170;
				}
				return ElementId.InvalidElementId;
			}
			return ElementId.InvalidElementId;
		}
		return ElementId.InvalidElementId;
		IL_0170:
		return (ElementId)obj;
	}

	private ElementId JsNjn0vUG1Y(Floor floor_0)
	{
		if (floor_0 == null)
		{
			return ElementId.InvalidElementId;
		}
		CurveLoop curveLoop = ptJjsjHheCh(floor_0);
		object obj;
		if (curveLoop != null)
		{
			AnalyticalPanel analyticalPanel = AnalyticalPanel.Create(Cx3jswktK6Z, curveLoop);
			if (analyticalPanel != null && floor_0.LevelId != ElementId.InvalidElementId)
			{
				rYDjscwxJ4Q(analyticalPanel, floor_0.LevelId);
			}
			if (analyticalPanel != null)
			{
				obj = analyticalPanel.Id;
				if (obj != null)
				{
					goto IL_0044;
				}
			}
			else
			{
				obj = null;
			}
			obj = ElementId.InvalidElementId;
			goto IL_0044;
		}
		return ElementId.InvalidElementId;
		IL_0044:
		return (ElementId)obj;
	}

	private ElementId fyMjn2l2oob(Element element_0)
	{
		object obj;
		if (element_0 != null)
		{
			CurveLoop curveLoop = null;
			curveLoop = ((element_0 is Floor element_1) ? ptJjsjHheCh(element_1) : iPtjnf1yCbE(element_0));
			if (curveLoop != null)
			{
				AnalyticalPanel analyticalPanel = AnalyticalPanel.Create(Cx3jswktK6Z, curveLoop);
				if (analyticalPanel != null && element_0.LevelId != ElementId.InvalidElementId)
				{
					rYDjscwxJ4Q(analyticalPanel, element_0.LevelId);
				}
				if (analyticalPanel != null)
				{
					obj = analyticalPanel.Id;
					if (obj != null)
					{
						goto IL_0055;
					}
				}
				else
				{
					obj = null;
				}
				obj = ElementId.InvalidElementId;
				goto IL_0055;
			}
			return ElementId.InvalidElementId;
		}
		return ElementId.InvalidElementId;
		IL_0055:
		return (ElementId)obj;
	}

	private CurveLoop iPtjnf1yCbE(Element element_0)
	{
		using Options options = new Options();
		options.ComputeReferences = false;
		options.DetailLevel = ViewDetailLevel.Coarse;
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (geometryElement == null)
		{
			return null;
		}
		Face face = null;
		double num = 0.0;
		foreach (GeometryObject item in geometryElement)
		{
			Solid solid = item as Solid;
			if (!(solid == null) || !(item is GeometryInstance geometryInstance))
			{
				if (solid != null && solid.Volume > 0.0)
				{
					Face face2 = oURjnIxJsuU(solid);
					if (face2 != null && face2.Area > num)
					{
						face = face2;
						num = face2.Area;
					}
				}
				continue;
			}
			GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
			if (instanceGeometry == null)
			{
				continue;
			}
			foreach (GeometryObject item2 in instanceGeometry)
			{
				if (item2 is Solid { Volume: >0.0 } solid2)
				{
					Face face3 = oURjnIxJsuU(solid2);
					if (face3 != null && face3.Area > num)
					{
						face = face3;
						num = face3.Area;
					}
				}
			}
		}
		if (face == null)
		{
			return null;
		}
		EdgeArrayArray edgeLoops = face.EdgeLoops;
		if (edgeLoops != null && edgeLoops.Size != 0)
		{
			EdgeArray edgeArray = edgeLoops.get_Item(0);
			CurveLoop curveLoop = new CurveLoop();
			foreach (Edge item3 in edgeArray)
			{
				curveLoop.Append(item3.AsCurve());
			}
			return curveLoop;
		}
		return null;
	}

	private Face oURjnIxJsuU(Solid solid_0)
	{
		Face result = null;
		double num = double.MinValue;
		foreach (Face face in solid_0.Faces)
		{
			if (face is PlanarFace planarFace && planarFace.FaceNormal.Z > 0.7)
			{
				double num2 = dPqjnyRqpyb(planarFace);
				if (num2 > num)
				{
					num = num2;
					result = planarFace;
				}
			}
		}
		return result;
	}

	private double dPqjnyRqpyb(PlanarFace planarFace_0)
	{
		if (planarFace_0.GetBoundingBox() != null)
		{
			return planarFace_0.Origin.Z;
		}
		return 0.0;
	}

	private double LA5jnSDMMnL(Element element_0, BuiltInParameter builtInParameter_0)
	{
		Parameter parameter = element_0.get_Parameter(builtInParameter_0);
		if (parameter == null || !parameter.HasValue)
		{
			return 0.0;
		}
		return parameter.AsDouble();
	}

	private void JH5jnWgUpnc(Element element_0, ElementId elementId_0, AnalyticalCreationOptions analyticalCreationOptions_1)
	{
		Element element = Cx3jswktK6Z.GetElement(elementId_0);
		if (element == null)
		{
			return;
		}
		TmKjn8mGTcb(element_0, element, analyticalCreationOptions_1.OverrideMaterialId);
		if (!(element is AnalyticalMember analyticalMember_))
		{
			if (element is AnalyticalPanel analyticalPanel_)
			{
				vVTjn1p8Dtk(element_0, analyticalPanel_);
				HqGjn7jKsiw(element_0, analyticalPanel_);
			}
		}
		else
		{
			L6mjn5Val0K(element_0, analyticalMember_);
			mRAjnuMu6jN(element_0, analyticalMember_);
		}
	}

	private void TmKjn8mGTcb(Element element_0, Element element_1, ElementId elementId_0)
	{
		ElementId elementId = ElementId.InvalidElementId;
		if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId)
		{
			elementId = elementId_0;
		}
		else
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
			if (parameter != null && parameter.HasValue)
			{
				elementId = parameter.AsElementId();
			}
		}
		if (elementId != ElementId.InvalidElementId)
		{
			Parameter parameter2 = element_1.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				parameter2.Set(elementId);
			}
		}
	}

	private void L6mjn5Val0K(Element element_0, AnalyticalMember analyticalMember_0)
	{
		ElementId typeId = element_0.GetTypeId();
		if (typeId != ElementId.InvalidElementId)
		{
			try
			{
				analyticalMember_0.SectionTypeId = typeId;
			}
			catch (Exception ex)
			{
				Trace.WriteLine($"[AnalyticalModelService] SectionTypeId failed [{typeId}]: {ex.Message}");
			}
		}
		try
		{
			double num = 0.0;
			if (element_0.Location is LocationPoint locationPoint)
			{
				num = locationPoint.Rotation;
			}
			else
			{
				Parameter parameter = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_BEND_DIR_ANGLE);
				if (parameter != null && parameter.HasValue)
				{
					num = parameter.AsDouble();
				}
			}
			if (Math.Abs(num) > 0.001)
			{
				analyticalMember_0.CrossSectionRotation = num;
			}
		}
		catch (Exception ex2)
		{
			Trace.WriteLine($"[AnalyticalModelService] Tinh toan Goc Xoay that bai [{element_0.Id}]: {ex2.Message}");
		}
	}

	private void mRAjnuMu6jN(Element element_0, AnalyticalMember analyticalMember_0)
	{
		try
		{
			ElementId elementId = element_0.Category?.Id;
			if (elementId == null)
			{
				return;
			}
			if (elementId == new ElementId(BuiltInCategory.OST_StructuralColumns))
			{
				analyticalMember_0.StructuralRole = AnalyticalStructuralRole.StructuralRoleColumn;
			}
			else if (elementId == new ElementId(BuiltInCategory.OST_StructuralFraming))
			{
				if (element_0.get_Parameter(BuiltInParameter.INSTANCE_STRUCT_USAGE_PARAM) == null)
				{
					analyticalMember_0.StructuralRole = AnalyticalStructuralRole.StructuralRoleBeam;
				}
				else
				{
					analyticalMember_0.StructuralRole = AnalyticalStructuralRole.StructuralRoleBeam;
				}
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine($"[AnalyticalModelService] SetStructuralRole failed [{element_0.Id}]: {ex.Message}");
		}
	}

	private void vVTjn1p8Dtk(Element element_0, AnalyticalPanel analyticalPanel_0)
	{
		double num = 0.0;
		if (!(element_0 is Floor))
		{
			if (!(element_0 is Wall wall))
			{
				num = LA5jnSDMMnL(element_0, BuiltInParameter.FLOOR_ATTR_THICKNESS_PARAM);
				if (!(num > 0.0))
				{
					ElementId typeId = element_0.GetTypeId();
					Element element = Cx3jswktK6Z.GetElement(typeId);
					if (element != null)
					{
						num = LA5jnSDMMnL(element, BuiltInParameter.FLOOR_ATTR_DEFAULT_THICKNESS_PARAM);
						if (num <= 0.0)
						{
							num = LA5jnSDMMnL(element, BuiltInParameter.STRUCTURAL_FOUNDATION_THICKNESS);
						}
					}
				}
			}
			else
			{
				num = wall.Width;
			}
		}
		else
		{
			num = LA5jnSDMMnL(element_0, BuiltInParameter.FLOOR_ATTR_THICKNESS_PARAM);
			if (num <= 0.0)
			{
				ElementId typeId2 = element_0.GetTypeId();
				Element element2 = Cx3jswktK6Z.GetElement(typeId2);
				if (element2 != null)
				{
					num = LA5jnSDMMnL(element2, BuiltInParameter.FLOOR_ATTR_DEFAULT_THICKNESS_PARAM);
				}
			}
		}
		if (num > 0.0)
		{
			try
			{
				analyticalPanel_0.Thickness = num;
			}
			catch (Exception ex)
			{
				Trace.WriteLine($"[AnalyticalModelService] Panel.Thickness failed [{element_0.Id}]: {ex.Message}");
				ouHjngLbqNn(analyticalPanel_0, BuiltInParameter.ANALYTICAL_PANEL_THICKNESS, num);
			}
		}
	}

	private void HqGjn7jKsiw(Element element_0, AnalyticalPanel analyticalPanel_0)
	{
		try
		{
			ElementId elementId = element_0.Category?.Id;
			if (elementId == null)
			{
				return;
			}
			if (elementId == new ElementId(BuiltInCategory.OST_Floors))
			{
				analyticalPanel_0.StructuralRole = AnalyticalStructuralRole.StructuralRoleFloor;
			}
			else if (!(elementId == new ElementId(BuiltInCategory.OST_Walls)))
			{
				if (elementId == new ElementId(BuiltInCategory.OST_StructuralFoundation))
				{
					analyticalPanel_0.StructuralRole = AnalyticalStructuralRole.StructuralRoleFloor;
				}
			}
			else
			{
				analyticalPanel_0.StructuralRole = AnalyticalStructuralRole.StructuralRoleWall;
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine($"[AnalyticalModelService] SetPanelRole failed [{element_0.Id}]: {ex.Message}");
		}
	}

	private double fjojnOo9xFW(Element element_0, BuiltInParameter[] builtInParameter_0)
	{
		int num = 0;
		double num2;
		while (true)
		{
			if (num < builtInParameter_0.Length)
			{
				BuiltInParameter builtInParameter_1 = builtInParameter_0[num];
				num2 = LA5jnSDMMnL(element_0, builtInParameter_1);
				if (!(num2 <= 0.0))
				{
					break;
				}
				num++;
				continue;
			}
			return 0.0;
		}
		return num2;
	}

	private double k5KjnqYfsJW(Element element_0, string[] string_0)
	{
		foreach (string name in string_0)
		{
			Parameter parameter = element_0.LookupParameter(name);
			if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
			{
				double num = parameter.AsDouble();
				if (num > 0.0)
				{
					return num;
				}
			}
		}
		return 0.0;
	}

	private void ouHjngLbqNn(Element element_0, BuiltInParameter builtInParameter_0, double double_0)
	{
		try
		{
			Parameter parameter = element_0.get_Parameter(builtInParameter_0);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(double_0);
			}
		}
		catch
		{
		}
	}

	private List<XYZ> FZwjnalCkV7(List<Curve> list_1)
	{
		List<XYZ> list = new List<XYZ>();
		List<Grid> list2 = new FilteredElementCollector(Cx3jswktK6Z).OfClass(typeof(Grid)).Cast<Grid>().ToList();
		foreach (Grid item in list2)
		{
			if (item.Curve != null)
			{
				list_1.Add(item.Curve);
				try
				{
					XYZ endPoint = item.Curve.GetEndPoint(0);
					XYZ endPoint2 = item.Curve.GetEndPoint(1);
					File.AppendAllText("f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\diagnostic_log_service.txt", $"[SmartSnap] Grid {item.Name}: A=({endPoint.X * 304.8:F1},{endPoint.Y * 304.8:F1},{endPoint.Z * 304.8:F1})mm B=({endPoint2.X * 304.8:F1},{endPoint2.Y * 304.8:F1},{endPoint2.Z * 304.8:F1})mm\n", Encoding.UTF8);
				}
				catch
				{
				}
			}
		}
		for (int i = 0; i < list2.Count; i++)
		{
			Curve curve = list2[i].Curve;
			for (int j = i + 1; j < list2.Count; j++)
			{
				Curve curve2 = list2[j].Curve;
				List<XYZ> list3 = curve.nHrnp71Eh1Q(curve2);
				if (list3.Count > 0)
				{
					list.AddRange(list3);
				}
			}
		}
		Trace.WriteLine($"[SmartSnap] Found {list.Count} grid intersections from {list2.Count} grids");
		return list;
	}

	private XYZ U1hjnKByLBs(XYZ xyz_0, List<XYZ> list_1, double double_0)
	{
		XYZ result = null;
		double num = double.MaxValue;
		foreach (XYZ item in list_1)
		{
			double value = xyz_0.X - item.X;
			double num2 = Math.Max(val2: Math.Abs(xyz_0.Y - item.Y), val1: Math.Abs(value));
			if (num2 < num && num2 <= double_0)
			{
				num = num2;
				result = item;
			}
		}
		return result;
	}

	private XYZ o77jnEuZAc3(XYZ xyz_0, List<Curve> list_1, double double_0)
	{
		IEnumerable<double[]> ienumerable_ = list_1.OfType<Line>().Select((Line line) =>
		{
			XYZ endPoint = line.GetEndPoint(0);
			XYZ endPoint2 = line.GetEndPoint(1);
			return new double[4] { endPoint.X, endPoint.Y, endPoint2.X, endPoint2.Y };
		});
		Tuple<double, double> tuple = GridSnapHelper.SLUjl3AfZrJ(xyz_0.X, xyz_0.Y, ienumerable_, double_0);
		if (tuple == null)
		{
			XYZ result = null;
			double num = double.MaxValue;
			{
				foreach (Curve item in list_1)
				{
					try
					{
						IntersectionResult intersectionResult = item.Project(xyz_0);
						if (intersectionResult != null)
						{
							XYZ xYZPoint = intersectionResult.XYZPoint;
							double num2 = xyz_0.X - xYZPoint.X;
							double num3 = xyz_0.Y - xYZPoint.Y;
							double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
							if (!(num4 >= num) && num4 <= double_0 && num4 > 0.001)
							{
								num = num4;
								result = xYZPoint;
							}
						}
					}
					catch
					{
					}
				}
				return result;
			}
		}
		return new XYZ(tuple.Item1, tuple.Item2, xyz_0.Z);
	}

	private void aMJjn4AwNot(ElementId elementId_0, string string_0, XYZ xyz_0, XYZ xyz_1, double double_0)
	{
		try
		{
			if (xyz_0 == null || xyz_1 == null)
			{
				File.AppendAllText("f:\\\\00_HtCode\\\\HtStructural\\\\src\\\\HtStructural.Addin\\\\diagnostic_log_service.txt", $"[SmartSnap] Column {elementId_0.bqynAg4Pog4()} {string_0}: skipped before grid matrix; tolAxis={double_0 * 304.8:F0}mm\n");
				return;
			}
			double value = (xyz_1.X - xyz_0.X) * 304.8;
			double value2 = (xyz_1.Y - xyz_0.Y) * 304.8;
			File.AppendAllText("f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\diagnostic_log_service.txt", $"[SmartSnap] Column {elementId_0.bqynAg4Pog4()} {string_0}: original=({xyz_0.X * 304.8:F0},{xyz_0.Y * 304.8:F0})mm final=({xyz_1.X * 304.8:F0},{xyz_1.Y * 304.8:F0})mm delta=({value:F0},{value2:F0})mm tolAxis={double_0 * 304.8:F0}mm\n");
		}
		catch
		{
		}
	}

	private ElementId BWDjnomaasZ(Element element_0, List<XYZ> list_1, List<Curve> list_2, AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0, AnalyticalCreationOptions analyticalCreationOptions_1, AnalyticalCreationResult analyticalCreationResult_0, List<(XYZ, double, double)> list_3)
	{
		ElementId id = element_0.Id;
		bool flag = analyticalToPhysicalAssociationManager_0.HasAssociation(id);
		if (!((analyticalCreationOptions_1.OnlyMissing && !analyticalCreationOptions_1.DeleteExisting) & flag))
		{
			if (analyticalCreationOptions_1.DeleteExisting & flag)
			{
				foreach (ElementId associatedElementId in analyticalToPhysicalAssociationManager_0.GetAssociatedElementIds(id))
				{
					if (associatedElementId != ElementId.InvalidElementId)
					{
						Cx3jswktK6Z.Delete(associatedElementId);
					}
				}
			}
			XYZ xYZ = null;
			if (!(element_0.Location is LocationPoint locationPoint))
			{
				if (element_0.Location is LocationCurve locationCurve)
				{
					xYZ = locationCurve.Curve.GetEndPoint(0);
				}
			}
			else
			{
				xYZ = locationPoint.Point;
			}
			if (xYZ != null)
			{
				Trace.WriteLine($"[SmartSnap] Column [{id}] original=({xYZ.X:F3},{xYZ.Y:F3}) tolAxis={analyticalCreationOptions_1.ColumnGridTolerance:F3}ft");
				aMJjn4AwNot(id, "original", xYZ, xYZ, analyticalCreationOptions_1.ColumnGridTolerance);
				XYZ xYZ2 = U1hjnKByLBs(xYZ, list_1, analyticalCreationOptions_1.ColumnGridTolerance);
				XYZ xYZ4;
				if (xYZ2 == null)
				{
					XYZ xYZ3 = o77jnEuZAc3(xYZ, list_2, analyticalCreationOptions_1.ColumnGridTolerance);
					if (xYZ3 == null)
					{
						xYZ4 = xYZ;
						Trace.WriteLine($"[SmartSnap] Column [{id}] - kept original ({xYZ.X:F3},{xYZ.Y:F3}); no grid within axis tolerance {analyticalCreationOptions_1.ColumnGridTolerance:F3}ft");
					}
					else
					{
						xYZ4 = new XYZ(xYZ3.X, xYZ3.Y, xYZ.Z);
						Trace.WriteLine($"[SmartSnap] Column [{id}] - no intersection, snap to grid line at ({xYZ4.X:F3}, {xYZ4.Y:F3}); original=({xYZ.X:F3},{xYZ.Y:F3})");
					}
				}
				else
				{
					xYZ4 = new XYZ(xYZ2.X, xYZ2.Y, xYZ.Z);
				}
				if (xYZ4.DistanceTo(xYZ) <= 0.001)
				{
					aMJjn4AwNot(id, "kept", xYZ, xYZ4, analyticalCreationOptions_1.ColumnGridTolerance);
				}
				else
				{
					Trace.WriteLine($"[SmartSnap] Column [{id}] MOVED dx={(xYZ4.X - xYZ.X) * 304.8:F0}mm dy={(xYZ4.Y - xYZ.Y) * 304.8:F0}mm");
					aMJjn4AwNot(id, "moved", xYZ, xYZ4, analyticalCreationOptions_1.ColumnGridTolerance);
				}
				ElementId result = ElementId.InvalidElementId;
				List<Curve> list = kbajnkMyIED(element_0, (!(element_0.Location is LocationPoint locationPoint2)) ? null : locationPoint2, xYZ4);
				if (list == null || list.Count == 0)
				{
					analyticalCreationResult_0.SkippedCount++;
					return ElementId.InvalidElementId;
				}
				double num = list.First().GetEndPoint(0).Z;
				double num2 = list.Last().GetEndPoint(1).Z;
				if (!(num <= num2))
				{
					double num3 = num;
					num = num2;
					num2 = num3;
				}
				list_3.Add((xYZ4, num, num2));
				List<Level> list2 = new FilteredElementCollector(Cx3jswktK6Z).OfClass(typeof(Level)).Cast<Level>().ToList();
				{
					foreach (Curve item in list)
					{
						AnalyticalMember analyticalMember = AnalyticalMember.Create(Cx3jswktK6Z, item);
						if (analyticalMember == null)
						{
							continue;
						}
						ElementId id2 = analyticalMember.Id;
						ElementId elementId_ = element_0.LevelId;
						if (list2.Count > 0)
						{
							double M2vvYcRoZSp = Math.Min(item.GetEndPoint(0).Z, item.GetEndPoint(1).Z);
							Level level = list2.OrderBy((Level l) => Math.Abs(l.ProjectElevation - M2vvYcRoZSp)).FirstOrDefault();
							if (level != null)
							{
								elementId_ = level.Id;
							}
						}
						rYDjscwxJ4Q(analyticalMember, elementId_);
						result = id2;
						try
						{
							JH5jnWgUpnc(element_0, id2, analyticalCreationOptions_1);
						}
						catch
						{
						}
						if (analyticalCreationOptions_1.AssociatePhysical)
						{
							try
							{
								analyticalToPhysicalAssociationManager_0.AddAssociation(id2, id);
							}
							catch
							{
							}
						}
						analyticalCreationResult_0.CreatedCount++;
					}
					return result;
				}
			}
			analyticalCreationResult_0.SkippedCount++;
			return ElementId.InvalidElementId;
		}
		aMJjn4AwNot(id, "skipped-existing", null, null, analyticalCreationOptions_1.ColumnGridTolerance);
		analyticalCreationResult_0.SkippedCount++;
		return ElementId.InvalidElementId;
	}

	private List<Curve> kbajnkMyIED(Element element_0, LocationPoint locationPoint_0, XYZ xyz_0)
	{
		List<Curve> list = new List<Curve>();
		if (!(element_0.Location is LocationCurve locationCurve) || locationPoint_0 != null)
		{
			double num = LA5jnSDMMnL(element_0, BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM);
			double num2 = LA5jnSDMMnL(element_0, BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM);
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM);
			double num3 = 0.0;
			double num4 = 0.0;
			if (parameter != null && Cx3jswktK6Z.GetElement(parameter.AsElementId()) is Level level)
			{
				num3 = level.ProjectElevation + num;
			}
			if (parameter2 != null && Cx3jswktK6Z.GetElement(parameter2.AsElementId()) is Level level2)
			{
				num4 = level2.ProjectElevation + num2;
			}
			if (!(Math.Abs(num4 - num3) >= 0.001))
			{
				num4 = num3 + 10.0;
			}
			double num5 = Math.Min(num3, num4);
			double num6 = Math.Max(num3, num4);
			List<Level> list2 = (from Level l in new FilteredElementCollector(Cx3jswktK6Z).OfClass(typeof(Level))
				orderby l.ProjectElevation
				select l).ToList();
			if (list2.Count > 0 && fGgjsQmPY25 != null && fGgjsQmPY25.ColumnLevelTolerance > 0.0)
			{
				double columnLevelTolerance = fGgjsQmPY25.ColumnLevelTolerance;
				double num7 = double.MaxValue;
				double num8 = num5;
				foreach (Level item in list2)
				{
					double num9 = Math.Abs(item.ProjectElevation - num5);
					if (num9 < num7)
					{
						num7 = num9;
						num8 = item.ProjectElevation;
					}
				}
				if (!(num7 > columnLevelTolerance))
				{
					num5 = num8;
				}
				double num10 = double.MaxValue;
				double num11 = num6;
				foreach (Level item2 in list2)
				{
					double num12 = Math.Abs(item2.ProjectElevation - num6);
					if (num12 < num10)
					{
						num10 = num12;
						num11 = item2.ProjectElevation;
					}
				}
				if (!(num10 > columnLevelTolerance))
				{
					num6 = num11;
				}
				if (num6 <= num5 + 0.01)
				{
					num6 = num5 + 1.0;
				}
			}
			double MD8vYTdtvVv = 2.6246719160104988;
			List<double> list3 = new List<double>();
			list3.Add(num5);
			foreach (Level item3 in list2.OrderBy((Level l) => l.ProjectElevation))
			{
				double SV8vYZmPryt = item3.ProjectElevation;
				if (SV8vYZmPryt >= num5 + MD8vYTdtvVv && SV8vYZmPryt <= num6 - MD8vYTdtvVv && !list3.Any((double existing) => Math.Abs(existing - SV8vYZmPryt) < MD8vYTdtvVv))
				{
					list3.Add(SV8vYZmPryt);
				}
			}
			list3.Add(num6);
			for (int num13 = 0; num13 < list3.Count - 1; num13++)
			{
				double num14 = list3[num13];
				double num15 = list3[num13 + 1];
				if (!(Math.Abs(num15 - num14) <= 0.01))
				{
					XYZ endpoint = new XYZ(xyz_0.X, xyz_0.Y, num14);
					XYZ endpoint2 = new XYZ(xyz_0.X, xyz_0.Y, num15);
					list.Add(Line.CreateBound(endpoint, endpoint2));
				}
			}
			if (num3 <= num4)
			{
				return list;
			}
			list.Reverse();
			List<Curve> list4 = new List<Curve>();
			{
				foreach (Curve item4 in list)
				{
					list4.Add(Line.CreateBound(item4.GetEndPoint(1), item4.GetEndPoint(0)));
				}
				return list4;
			}
		}
		list.Add(locationCurve.Curve);
		return list;
	}

	private void sfrjnAHRXOl(Element element_0, List<(XYZ, double, double)> list_1, List<Curve> list_2, List<Element> list_3, AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0, AnalyticalCreationOptions analyticalCreationOptions_1, AnalyticalCreationResult analyticalCreationResult_0, List<(Element, XYZ, XYZ, bool, bool)> list_4)
	{
		ElementId id = element_0.Id;
		bool flag = analyticalToPhysicalAssociationManager_0.HasAssociation(id);
		if (!((analyticalCreationOptions_1.OnlyMissing && !analyticalCreationOptions_1.DeleteExisting) & flag))
		{
			if (analyticalCreationOptions_1.DeleteExisting & flag)
			{
				foreach (ElementId associatedElementId in analyticalToPhysicalAssociationManager_0.GetAssociatedElementIds(id))
				{
					if (associatedElementId != ElementId.InvalidElementId)
					{
						Cx3jswktK6Z.Delete(associatedElementId);
					}
				}
			}
			if (element_0.Location is LocationCurve { Curve: var curve })
			{
				Curve curve2 = uibjnwNmuGu(curve, analyticalCreationOptions_1);
				XYZ kQHvYJJ9jDK = curve2.GetEndPoint(0);
				XYZ endPoint = curve2.GetEndPoint(1);
				List<XYZ> list = new List<XYZ>();
				XYZ xYZ = new XYZ(kQHvYJJ9jDK.X, kQHvYJJ9jDK.Y, 0.0);
				XYZ xYZ2 = new XYZ(endPoint.X, endPoint.Y, 0.0) - xYZ;
				double length = xYZ2.GetLength();
				if (!(length <= 0.01))
				{
					XYZ xYZ3 = xYZ2.Normalize();
					double beamColumnTolerance = analyticalCreationOptions_1.BeamColumnTolerance;
					double z = kQHvYJJ9jDK.Z;
					foreach (var item4 in list_1)
					{
						XYZ item = item4.Item1;
						double item2 = item4.Item2;
						double item3 = item4.Item3;
						double num = 1.0;
						if (z < item2 - num || z > item3 + num)
						{
							continue;
						}
						XYZ xYZ4 = new XYZ(item.X, item.Y, 0.0);
						double num2 = (xYZ4 - xYZ).DotProduct(xYZ3);
						if (num2 > beamColumnTolerance && num2 < length - beamColumnTolerance)
						{
							XYZ xYZ5 = xYZ + xYZ3 * num2;
							if (xYZ4.DistanceTo(xYZ5) <= beamColumnTolerance)
							{
								double num3 = num2 / length;
								double z2 = kQHvYJJ9jDK.Z + num3 * (endPoint.Z - kQHvYJJ9jDK.Z);
								list.Add(new XYZ(xYZ5.X, xYZ5.Y, z2));
							}
						}
					}
				}
				list = list.OrderBy((XYZ p) => kQHvYJJ9jDK.DistanceTo(p)).ToList();
				List<XYZ> list2 = new List<XYZ> { kQHvYJJ9jDK };
				list2.AddRange(list);
				list2.Add(endPoint);
				for (int num4 = 0; num4 < list2.Count - 1; num4++)
				{
					XYZ xYZ6 = list2[num4];
					XYZ xYZ7 = list2[num4 + 1];
					List<XYZ> list_5 = list_1.Select(((XYZ Point, double BaseZ, double TopZ) c) => c.Point).ToList();
					XYZ xYZ8 = U1hjnKByLBs(xYZ6, list_5, analyticalCreationOptions_1.BeamColumnTolerance);
					XYZ xYZ9 = U1hjnKByLBs(xYZ7, list_5, analyticalCreationOptions_1.BeamColumnTolerance);
					XYZ xYZ10 = ((xYZ8 == null) ? xYZ6 : new XYZ(xYZ8.X, xYZ8.Y, xYZ6.Z));
					XYZ xYZ11 = ((xYZ9 == null) ? xYZ7 : new XYZ(xYZ9.X, xYZ9.Y, xYZ7.Z));
					if (xYZ8 == null || xYZ9 != null)
					{
						if (xYZ8 != null || xYZ9 == null)
						{
							if (xYZ8 == null && xYZ9 == null)
							{
								XYZ xYZ12 = new XYZ(xYZ11.X - xYZ10.X, xYZ11.Y - xYZ10.Y, 0.0).Normalize();
								XYZ xYZ13 = (xYZ10 + xYZ11) / 2.0;
								double num5 = analyticalCreationOptions_1.BeamGridTolerance;
								bool flag2 = false;
								XYZ xYZ14 = XYZ.Zero;
								XYZ xYZ15 = XYZ.Zero;
								foreach (Curve item5 in list_2)
								{
									Line line = item5 as Line;
									if (line == null)
									{
										continue;
									}
									XYZ endPoint2 = line.GetEndPoint(0);
									XYZ endPoint3 = line.GetEndPoint(1);
									XYZ xYZ16 = new XYZ(endPoint3.X - endPoint2.X, endPoint3.Y - endPoint2.Y, 0.0).Normalize();
									if (!(Math.Abs(xYZ12.DotProduct(xYZ16)) < 0.95))
									{
										XYZ source = new XYZ(0.0 - xYZ16.Y, xYZ16.X, 0.0).Normalize();
										double value = (endPoint2 - xYZ13).DotProduct(source);
										if (Math.Abs(value) <= num5)
										{
											num5 = Math.Abs(value);
											xYZ14 = endPoint2;
											xYZ15 = xYZ16;
											flag2 = true;
										}
									}
								}
								foreach (Element item6 in list_3)
								{
									if (!(item6.Location is LocationCurve locationCurve2))
									{
										continue;
									}
									Line line2 = locationCurve2.Curve as Line;
									if (line2 == null)
									{
										continue;
									}
									double num6 = item6.get_Parameter(BuiltInParameter.WALL_BASE_OFFSET)?.AsDouble() ?? 0.0;
									Parameter parameter = item6.get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
									if (parameter != null && Cx3jswktK6Z.GetElement(parameter.AsElementId()) is Level level)
									{
										num6 += level.ProjectElevation;
									}
									double num7 = item6.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM)?.AsDouble() ?? 0.0;
									double num8 = num6 + num7;
									if (xYZ13.Z < num6 - 3.0 || xYZ13.Z > num8 + 3.0)
									{
										continue;
									}
									XYZ endPoint4 = line2.GetEndPoint(0);
									XYZ endPoint5 = line2.GetEndPoint(1);
									XYZ xYZ17 = new XYZ(endPoint5.X - endPoint4.X, endPoint5.Y - endPoint4.Y, 0.0).Normalize();
									if (!(Math.Abs(xYZ12.DotProduct(xYZ17)) < 0.95))
									{
										XYZ source2 = new XYZ(0.0 - xYZ17.Y, xYZ17.X, 0.0).Normalize();
										double value2 = (endPoint4 - xYZ13).DotProduct(source2);
										if (Math.Abs(value2) <= num5)
										{
											num5 = Math.Abs(value2);
											xYZ14 = endPoint4;
											xYZ15 = xYZ17;
											flag2 = true;
										}
									}
								}
								if (flag2)
								{
									XYZ xYZ18 = new XYZ(0.0 - xYZ15.Y, xYZ15.X, 0.0).Normalize();
									double num9 = (xYZ14 - xYZ13).DotProduct(xYZ18);
									XYZ xYZ19 = xYZ18 * num9;
									xYZ10 = QqpjsiSBJ93(new XYZ(xYZ10.X + xYZ19.X, xYZ10.Y + xYZ19.Y, xYZ10.Z));
									xYZ11 = QqpjsiSBJ93(new XYZ(xYZ11.X + xYZ19.X, xYZ11.Y + xYZ19.Y, xYZ11.Z));
								}
							}
						}
						else
						{
							XYZ xYZ20 = new XYZ(xYZ11.X - xYZ7.X, xYZ11.Y - xYZ7.Y, 0.0);
							xYZ10 = QqpjsiSBJ93(new XYZ(xYZ10.X + xYZ20.X, xYZ10.Y + xYZ20.Y, xYZ10.Z));
						}
					}
					else
					{
						XYZ xYZ21 = new XYZ(xYZ10.X - xYZ6.X, xYZ10.Y - xYZ6.Y, 0.0);
						xYZ11 = QqpjsiSBJ93(new XYZ(xYZ11.X + xYZ21.X, xYZ11.Y + xYZ21.Y, xYZ11.Z));
					}
					if (xYZ10.DistanceTo(xYZ11) > 0.01)
					{
						list_4.Add((element_0, xYZ10, xYZ11, xYZ8 != null, xYZ9 != null));
					}
				}
			}
			else
			{
				analyticalCreationResult_0.SkippedCount++;
			}
		}
		else
		{
			analyticalCreationResult_0.SkippedCount++;
		}
	}

	private void FHnjnFnNlTu(List<(Element, XYZ, XYZ, bool, bool)> list_1, List<Curve> list_2, List<Element> list_3, List<Curve> list_4, AnalyticalCreationOptions analyticalCreationOptions_1)
	{
		if (list_1.Count == 0)
		{
			return;
		}
		for (int i = 0; i < list_1.Count; i++)
		{
			(Element, XYZ, XYZ, bool, bool) tuple = list_1[i];
			Element item = tuple.Item1;
			XYZ item2 = tuple.Item2;
			XYZ item3 = tuple.Item3;
			bool item4 = tuple.Item4;
			bool item5 = tuple.Item5;
			XYZ xYZ = new XYZ(item3.X - item2.X, item3.Y - item2.Y, 0.0);
			if (!(xYZ.GetLength() >= 0.01))
			{
				continue;
			}
			XYZ xyz_ = xYZ.Normalize();
			XYZ xYZ2 = null;
			XYZ xYZ3 = null;
			if (!item4)
			{
				xYZ2 = O22jnYHKAcD(item2, xyz_, i, list_1, list_2, list_3, list_4, analyticalCreationOptions_1, bool_0: true);
			}
			if (!item5)
			{
				xYZ3 = O22jnYHKAcD(item3, xyz_, i, list_1, list_2, list_3, list_4, analyticalCreationOptions_1, bool_0: false);
			}
			if (xYZ2 != null || xYZ3 != null)
			{
				XYZ xYZ4 = xYZ2 ?? item2;
				XYZ xYZ5 = xYZ3 ?? item3;
				if (xYZ4.DistanceTo(xYZ5) > 0.01)
				{
					list_1[i] = (item, xYZ4, xYZ5, item4, item5);
					Trace.WriteLine($"[SmartSnap] Beam [{item.Id}] - TrimExtend applied");
				}
			}
		}
	}

	private XYZ O22jnYHKAcD(XYZ xyz_0, XYZ xyz_1, int int_0, List<(Element, XYZ, XYZ, bool, bool)> list_1, List<Curve> list_2, List<Element> list_3, List<Curve> list_4, AnalyticalCreationOptions analyticalCreationOptions_1, bool bool_0)
	{
		XYZ result = null;
		double num = double.MaxValue;
		for (int i = 0; i < list_1.Count; i++)
		{
			if (i == int_0)
			{
				continue;
			}
			(Element, XYZ, XYZ, bool, bool) tuple = list_1[i];
			XYZ item = tuple.Item2;
			XYZ item2 = tuple.Item3;
			double num2 = ((!analyticalCreationOptions_1.PreserveElevation) ? 1.0 : 0.0032808398950131233);
			if (Math.Abs(xyz_0.Z - item.Z) > num2 || Math.Abs(xyz_0.Z - item2.Z) > num2)
			{
				continue;
			}
			XYZ xYZ = new XYZ(item2.X - item.X, item2.Y - item.Y, 0.0);
			double length = xYZ.GetLength();
			if (length < 0.01)
			{
				continue;
			}
			XYZ xYZ2 = xYZ.Normalize();
			if (Math.Abs(xyz_1.DotProduct(xYZ2)) > 0.3)
			{
				continue;
			}
			XYZ xYZ3 = z2WjsUI2xWO(new XYZ(xyz_0.X, xyz_0.Y, 0.0), xyz_1, new XYZ(item.X, item.Y, 0.0), xYZ2);
			if (xYZ3 == null)
			{
				continue;
			}
			double num3 = new XYZ(xYZ3.X - item.X, xYZ3.Y - item.Y, 0.0).DotProduct(xYZ2);
			double num4 = 4.921259842519685;
			if (!(num3 < -4.921259842519685) && !(num3 > length + num4))
			{
				double num5 = Math.Sqrt(Math.Pow(xYZ3.X - xyz_0.X, 2.0) + Math.Pow(xYZ3.Y - xyz_0.Y, 2.0));
				double num6 = ((!(new XYZ(xYZ3.X - xyz_0.X, xYZ3.Y - xyz_0.Y, 0.0).DotProduct(xyz_1) * (double)((!bool_0) ? 1 : (-1)) > 0.0)) ? analyticalCreationOptions_1.BeamTrimTolerance : analyticalCreationOptions_1.BeamExtendTolerance);
				if (num5 < num && num5 <= num6)
				{
					num = num5;
					result = new XYZ(xYZ3.X, xYZ3.Y, xyz_0.Z);
				}
			}
		}
		foreach (Curve item3 in list_2)
		{
			Line line = item3 as Line;
			if (line == null)
			{
				continue;
			}
			XYZ endPoint = line.GetEndPoint(0);
			XYZ endPoint2 = line.GetEndPoint(1);
			XYZ xYZ4 = new XYZ(endPoint2.X - endPoint.X, endPoint2.Y - endPoint.Y, 0.0).Normalize();
			if (Math.Abs(xyz_1.DotProduct(xYZ4)) > 0.3)
			{
				continue;
			}
			XYZ xYZ5 = z2WjsUI2xWO(new XYZ(xyz_0.X, xyz_0.Y, 0.0), xyz_1, new XYZ(endPoint.X, endPoint.Y, 0.0), xYZ4);
			if (xYZ5 != null)
			{
				double num7 = Math.Sqrt(Math.Pow(xYZ5.X - xyz_0.X, 2.0) + Math.Pow(xYZ5.Y - xyz_0.Y, 2.0));
				double num8 = ((!(new XYZ(xYZ5.X - xyz_0.X, xYZ5.Y - xyz_0.Y, 0.0).DotProduct(xyz_1) * (double)((!bool_0) ? 1 : (-1)) > 0.0)) ? analyticalCreationOptions_1.BeamTrimTolerance : analyticalCreationOptions_1.BeamExtendTolerance);
				if (num7 < num && num7 <= num8)
				{
					num = num7;
					result = new XYZ(xYZ5.X, xYZ5.Y, xyz_0.Z);
				}
			}
		}
		foreach (Element item4 in list_3)
		{
			if (!(item4.Location is LocationCurve locationCurve))
			{
				continue;
			}
			Line line2 = locationCurve.Curve as Line;
			if (line2 == null)
			{
				continue;
			}
			double num9 = item4.get_Parameter(BuiltInParameter.WALL_BASE_OFFSET)?.AsDouble() ?? 0.0;
			Parameter parameter = item4.get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
			if (parameter != null && Cx3jswktK6Z.GetElement(parameter.AsElementId()) is Level level)
			{
				num9 += level.ProjectElevation;
			}
			double num10 = item4.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM)?.AsDouble() ?? 0.0;
			double num11 = num9 + num10;
			if (xyz_0.Z < num9 - 3.0 || xyz_0.Z > num11 + 3.0)
			{
				continue;
			}
			XYZ endPoint3 = line2.GetEndPoint(0);
			XYZ endPoint4 = line2.GetEndPoint(1);
			XYZ xYZ6 = new XYZ(endPoint4.X - endPoint3.X, endPoint4.Y - endPoint3.Y, 0.0).Normalize();
			if (Math.Abs(xyz_1.DotProduct(xYZ6)) > 0.3)
			{
				continue;
			}
			XYZ xYZ7 = z2WjsUI2xWO(new XYZ(xyz_0.X, xyz_0.Y, 0.0), xyz_1, new XYZ(endPoint3.X, endPoint3.Y, 0.0), xYZ6);
			if (xYZ7 == null)
			{
				continue;
			}
			XYZ xYZ8 = new XYZ(xYZ7.X - endPoint3.X, xYZ7.Y - endPoint3.Y, 0.0);
			double length2 = (endPoint4 - endPoint3).GetLength();
			double num12 = xYZ8.DotProduct(xYZ6);
			double num13 = 4.921259842519685;
			if (!(num12 < -4.921259842519685) && !(num12 > length2 + num13))
			{
				double num14 = Math.Sqrt(Math.Pow(xYZ7.X - xyz_0.X, 2.0) + Math.Pow(xYZ7.Y - xyz_0.Y, 2.0));
				double num15 = ((!(new XYZ(xYZ7.X - xyz_0.X, xYZ7.Y - xyz_0.Y, 0.0).DotProduct(xyz_1) * (double)((!bool_0) ? 1 : (-1)) > 0.0)) ? analyticalCreationOptions_1.BeamTrimTolerance : analyticalCreationOptions_1.BeamExtendTolerance);
				if (num14 < num && num14 <= num15)
				{
					num = num14;
					result = new XYZ(xYZ7.X, xYZ7.Y, xyz_0.Z);
				}
			}
		}
		if (list_4 != null)
		{
			double num16 = analyticalCreationOptions_1.BeamExtendTolerance * 2.0;
			foreach (Curve item5 in list_4)
			{
				if (item5 is Line)
				{
					continue;
				}
				double z = (item5.GetEndPoint(0).Z + item5.GetEndPoint(1).Z) / 2.0;
				XYZ endpoint = new XYZ(xyz_0.X - xyz_1.X * num16, xyz_0.Y - xyz_1.Y * num16, z);
				XYZ endpoint2 = new XYZ(xyz_0.X + xyz_1.X * num16, xyz_0.Y + xyz_1.Y * num16, z);
				List<XYZ> list = Line.CreateBound(endpoint, endpoint2).nHrnp71Eh1Q(item5);
				if (list.Count > 0)
				{
					XYZ xYZ9 = list[0];
					double num17 = Math.Sqrt(Math.Pow(xYZ9.X - xyz_0.X, 2.0) + Math.Pow(xYZ9.Y - xyz_0.Y, 2.0));
					double num18 = ((!(new XYZ(xYZ9.X - xyz_0.X, xYZ9.Y - xyz_0.Y, 0.0).DotProduct(xyz_1) * (double)((!bool_0) ? 1 : (-1)) > 0.0)) ? analyticalCreationOptions_1.BeamTrimTolerance : analyticalCreationOptions_1.BeamExtendTolerance);
					if (num17 < num && num17 <= num18)
					{
						num = num17;
						result = new XYZ(xYZ9.X, xYZ9.Y, xyz_0.Z);
					}
				}
			}
		}
		return result;
	}

	private void lokjndh6poQ(Element element_0, XYZ xyz_0, XYZ xyz_1, AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0, AnalyticalCreationOptions analyticalCreationOptions_1, AnalyticalCreationResult analyticalCreationResult_0, List<Curve> list_1)
	{
		Line line = Line.CreateBound(xyz_0, xyz_1);
		AnalyticalMember analyticalMember = AnalyticalMember.Create(Cx3jswktK6Z, line);
		if (analyticalMember != null)
		{
			rYDjscwxJ4Q(analyticalMember, element_0.LevelId);
			ElementId id = analyticalMember.Id;
			list_1.Add(line);
			try
			{
				JH5jnWgUpnc(element_0, id, analyticalCreationOptions_1);
			}
			catch
			{
			}
			if (analyticalCreationOptions_1.AssociatePhysical)
			{
				try
				{
					analyticalToPhysicalAssociationManager_0.AddAssociation(id, element_0.Id);
				}
				catch
				{
				}
			}
			analyticalCreationResult_0.CreatedCount++;
		}
		else
		{
			analyticalCreationResult_0.SkippedCount++;
		}
	}

	private void GIDjnpOMKLE(Element element_0, Curve curve_0, AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0, AnalyticalCreationOptions analyticalCreationOptions_1, AnalyticalCreationResult analyticalCreationResult_0, List<Curve> list_1, List<List<XYZ>> list_2)
	{
		ElementId id = element_0.Id;
		bool flag = analyticalToPhysicalAssociationManager_0.HasAssociation(id);
		if (!((analyticalCreationOptions_1.OnlyMissing && !analyticalCreationOptions_1.DeleteExisting) & flag))
		{
			if (analyticalCreationOptions_1.DeleteExisting & flag)
			{
				foreach (ElementId associatedElementId in analyticalToPhysicalAssociationManager_0.GetAssociatedElementIds(id))
				{
					if (associatedElementId != ElementId.InvalidElementId)
					{
						Cx3jswktK6Z.Delete(associatedElementId);
					}
				}
			}
			curve_0 = uibjnwNmuGu(curve_0, analyticalCreationOptions_1);
			int num = fGgjsQmPY25?.CurvedBeamSegments ?? 8;
			if (num < 2)
			{
				num = 2;
			}
			if (num > 50)
			{
				num = 50;
			}
			List<XYZ> list = new List<XYZ>();
			for (int i = 0; i <= num; i++)
			{
				double parameter = (double)i / (double)num;
				list.Add(curve_0.Evaluate(parameter, normalized: true));
			}
			ElementId elementId = ElementId.InvalidElementId;
			int num2 = 0;
			for (int j = 0; j < list.Count - 1; j++)
			{
				try
				{
					Line line = Line.CreateBound(list[j], list[j + 1]);
					AnalyticalMember analyticalMember = AnalyticalMember.Create(Cx3jswktK6Z, line);
					if (analyticalMember == null)
					{
						continue;
					}
					rYDjscwxJ4Q(analyticalMember, element_0.LevelId);
					list_1.Add(line);
					try
					{
						JH5jnWgUpnc(element_0, analyticalMember.Id, analyticalCreationOptions_1);
					}
					catch
					{
					}
					if (elementId == ElementId.InvalidElementId)
					{
						elementId = analyticalMember.Id;
						if (analyticalCreationOptions_1.AssociatePhysical)
						{
							try
							{
								analyticalToPhysicalAssociationManager_0.AddAssociation(analyticalMember.Id, element_0.Id);
							}
							catch
							{
							}
						}
					}
					num2++;
				}
				catch (Exception ex)
				{
					Trace.WriteLine($"[CurvedBeam] Segment {j}/{num} failed for beam [{element_0.Id}]: {ex.Message}");
				}
			}
			if (num2 <= 0)
			{
				analyticalCreationResult_0.SkippedCount++;
				return;
			}
			analyticalCreationResult_0.CreatedCount += num2;
			list_2.Add(list);
		}
		else
		{
			analyticalCreationResult_0.SkippedCount++;
		}
	}

	private void a0vjntifE3I(Element element_0, List<Curve> list_1, List<(XYZ, double, double)> list_2, List<List<XYZ>> list_3, AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0, AnalyticalCreationOptions analyticalCreationOptions_1, AnalyticalCreationResult analyticalCreationResult_0)
	{
		if (lCMjsGQKBq0(element_0, list_1, list_2, list_3, analyticalToPhysicalAssociationManager_0, analyticalCreationOptions_1, analyticalCreationResult_0))
		{
			return;
		}
		List<CurveLoop> list = z9YjsmaHeuh(element_0);
		if (list == null || list.Count == 0)
		{
			analyticalCreationResult_0.SkippedCount++;
			return;
		}
		List<EdQx45vYx6IWgOnbuqxl> list2 = PBejsBkJVtr(list);
		if (list2.Count != 0)
		{
			if (!analyticalCreationOptions_1.OnlyMissing || analyticalCreationOptions_1.DeleteExisting || !analyticalToPhysicalAssociationManager_0.HasAssociation(element_0.Id))
			{
				hpUjsnXwkwO(element_0, "split", $"found {list2.Count} outer contours; creating one analytical panel per contour");
				for (int i = 0; i < list2.Count; i++)
				{
					EdQx45vYx6IWgOnbuqxl edQx45vYx6IWgOnbuqxl = list2[i];
					AnalyticalCreationOptions analyticalCreationOptions_2 = analyticalCreationOptions_1;
					if (i > 0)
					{
						analyticalCreationOptions_2 = QAfjnzaRyrL(analyticalCreationOptions_1, bool_0: false, bool_1: false);
					}
					AnalyticalPanel analyticalPanel = W1djsVsXufK(element_0, list_1, list_2, list_3, analyticalToPhysicalAssociationManager_0, analyticalCreationOptions_2, analyticalCreationResult_0, edQx45vYx6IWgOnbuqxl.qEivYmaK760);
					if (analyticalPanel != null && edQx45vYx6IWgOnbuqxl.cVbvYjtOLUb.Count > 0)
					{
						SXyjshU1ort(element_0, analyticalPanel, edQx45vYx6IWgOnbuqxl.cVbvYjtOLUb, analyticalCreationResult_0);
					}
				}
			}
			else
			{
				analyticalCreationResult_0.SkippedCount++;
			}
		}
		else
		{
			analyticalCreationResult_0.SkippedCount++;
		}
	}

	private AnalyticalCreationOptions QAfjnzaRyrL(AnalyticalCreationOptions analyticalCreationOptions_1, bool bool_0, bool bool_1)
	{
		return new AnalyticalCreationOptions
		{
			IncludeColumns = analyticalCreationOptions_1.IncludeColumns,
			IncludeWalls = analyticalCreationOptions_1.IncludeWalls,
			IncludeBeams = analyticalCreationOptions_1.IncludeBeams,
			IncludeFloors = analyticalCreationOptions_1.IncludeFloors,
			IncludeFoundations = analyticalCreationOptions_1.IncludeFoundations,
			IncludePiles = analyticalCreationOptions_1.IncludePiles,
			ScopeMode = analyticalCreationOptions_1.ScopeMode,
			PickedElementIds = analyticalCreationOptions_1.PickedElementIds,
			SelectedLevelIds = analyticalCreationOptions_1.SelectedLevelIds,
			DeleteExisting = bool_0,
			AssociatePhysical = analyticalCreationOptions_1.AssociatePhysical,
			PreserveElevation = analyticalCreationOptions_1.PreserveElevation,
			OnlyMissing = bool_1,
			ColumnGridTolerance = analyticalCreationOptions_1.ColumnGridTolerance,
			BeamColumnTolerance = analyticalCreationOptions_1.BeamColumnTolerance,
			FloorBeamTolerance = analyticalCreationOptions_1.FloorBeamTolerance,
			FloorLevelTolerance = analyticalCreationOptions_1.FloorLevelTolerance,
			ColumnLevelTolerance = analyticalCreationOptions_1.ColumnLevelTolerance,
			BeamLevelTolerance = analyticalCreationOptions_1.BeamLevelTolerance,
			BeamGridTolerance = analyticalCreationOptions_1.BeamGridTolerance,
			BeamBeamTolerance = analyticalCreationOptions_1.BeamBeamTolerance,
			FloorGridTolerance = analyticalCreationOptions_1.FloorGridTolerance,
			FloorFloorTolerance = analyticalCreationOptions_1.FloorFloorTolerance,
			FoundationGridTolerance = analyticalCreationOptions_1.FoundationGridTolerance,
			FoundationLevelTolerance = analyticalCreationOptions_1.FoundationLevelTolerance,
			WallGridTolerance = analyticalCreationOptions_1.WallGridTolerance,
			WallLevelTolerance = analyticalCreationOptions_1.WallLevelTolerance,
			ProcessBeamIntersections = analyticalCreationOptions_1.ProcessBeamIntersections,
			BeamExtendTolerance = analyticalCreationOptions_1.BeamExtendTolerance,
			BeamTrimTolerance = analyticalCreationOptions_1.BeamTrimTolerance,
			CurvedBeamSegments = analyticalCreationOptions_1.CurvedBeamSegments,
			AllowedTypeIds = analyticalCreationOptions_1.AllowedTypeIds,
			OverrideMaterialId = analyticalCreationOptions_1.OverrideMaterialId
		};
	}

	private AnalyticalPanel W1djsVsXufK(Element element_0, List<Curve> list_1, List<(XYZ, double, double)> list_2, List<List<XYZ>> list_3, AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0, AnalyticalCreationOptions analyticalCreationOptions_1, AnalyticalCreationResult analyticalCreationResult_0, CurveLoop curveLoop_0)
	{
		ElementId id = element_0.Id;
		bool flag = analyticalToPhysicalAssociationManager_0.HasAssociation(id);
		if (!((analyticalCreationOptions_1.OnlyMissing && !analyticalCreationOptions_1.DeleteExisting) & flag))
		{
			if (analyticalCreationOptions_1.DeleteExisting & flag)
			{
				ElementId associatedElementId = analyticalToPhysicalAssociationManager_0.GetAssociatedElementId(id);
				if (associatedElementId != ElementId.InvalidElementId)
				{
					Cx3jswktK6Z.Delete(associatedElementId);
				}
			}
			CurveLoop curveLoop = curveLoop_0 ?? ptJjsjHheCh(element_0);
			if (curveLoop == null || curveLoop.NumberOfCurves() < 3)
			{
				analyticalCreationResult_0.SkippedCount++;
				return null;
			}
			List<Curve> list = new List<Curve>();
			foreach (Curve item in curveLoop)
			{
				list.Add(item);
			}
			double koUvYbdtqkk = list[0].GetEndPoint(0).Z;
			List<Level> list2 = new FilteredElementCollector(Cx3jswktK6Z).OfClass(typeof(Level)).Cast<Level>().ToList();
			if (list2.Count > 0 && analyticalCreationOptions_1.FloorLevelTolerance > 0.0)
			{
				double num = double.MaxValue;
				double num2 = koUvYbdtqkk;
				foreach (Level item2 in list2)
				{
					double num3 = Math.Abs(item2.ProjectElevation - koUvYbdtqkk);
					if (num3 < num)
					{
						num = num3;
						num2 = item2.ProjectElevation;
					}
				}
				if (num <= analyticalCreationOptions_1.FloorLevelTolerance)
				{
					double num4 = koUvYbdtqkk;
					koUvYbdtqkk = num2;
					try
					{
						File.AppendAllText("f:\\\\00_HtCode\\\\HtStructural\\\\src\\\\HtStructural.Addin\\\\diagnostic_log_service.txt", $"  Floor [{id}] level matrix: z {num4 * 304.8:F0} -> {koUvYbdtqkk * 304.8:F0}mm, delta={(koUvYbdtqkk - num4) * 304.8:F0}mm, tol={analyticalCreationOptions_1.FloorLevelTolerance * 304.8:F0}mm\\n");
					}
					catch
					{
					}
				}
			}
			CurveLoop curveLoop2 = new CurveLoop();
			try
			{
				double z = list[0].GetEndPoint(0).Z;
				Transform transform = Transform.CreateTranslation(new XYZ(0.0, 0.0, koUvYbdtqkk - z));
				foreach (Curve item3 in curveLoop)
				{
					curveLoop2.Append(item3.CreateTransformed(transform));
				}
			}
			catch (Exception ex)
			{
				Trace.WriteLine($"[SmartSnap] Floor [{id}] - original loop translation invalid: {ex.Message}");
				curveLoop2 = curveLoop;
			}
			List<Curve> list3 = new List<Curve>();
			foreach (Curve item4 in curveLoop2)
			{
				list3.Add(item4);
			}
			list3 = gcJjsL0mb4u(list3, list_3, koUvYbdtqkk);
			int count = list3.Count;
			XYZ[] array = new XYZ[count];
			bool[] array2 = new bool[count];
			for (int i = 0; i < count; i++)
			{
				Curve curve = list3[i];
				if (curve is Line)
				{
					array2[i] = false;
					XYZ xYZ = new XYZ(curve.GetEndPoint(0).X, curve.GetEndPoint(0).Y, koUvYbdtqkk);
					XYZ xYZ2 = new XYZ(curve.GetEndPoint(1).X, curve.GetEndPoint(1).Y, koUvYbdtqkk);
					XYZ xYZ3 = new XYZ(xYZ2.X - xYZ.X, xYZ2.Y - xYZ.Y, 0.0);
					if (xYZ3.GetLength() >= 0.001)
					{
						XYZ xYZ4 = xYZ3.Normalize();
						XYZ xYZ5 = new XYZ(0.0 - xYZ4.Y, xYZ4.X, 0.0);
						XYZ xYZ6 = new XYZ((xYZ.X + xYZ2.X) / 2.0, (xYZ.Y + xYZ2.Y) / 2.0, koUvYbdtqkk);
						double num5 = analyticalCreationOptions_1.FloorBeamTolerance;
						double num6 = 0.0;
						bool flag2 = false;
						foreach (Curve item5 in list_1)
						{
							XYZ endPoint = item5.GetEndPoint(0);
							XYZ endPoint2 = item5.GetEndPoint(1);
							double num7 = (endPoint.Z + endPoint2.Z) / 2.0;
							double num8 = ((!analyticalCreationOptions_1.PreserveElevation) ? 5.0 : Math.Max(analyticalCreationOptions_1.FloorLevelTolerance, 0.0032808398950131233));
							if (Math.Abs(num7 - koUvYbdtqkk) > num8)
							{
								continue;
							}
							XYZ xYZ7 = new XYZ(endPoint2.X - endPoint.X, endPoint2.Y - endPoint.Y, 0.0);
							if (xYZ7.GetLength() < 0.001)
							{
								continue;
							}
							XYZ source = xYZ7.Normalize();
							if (Math.Abs(xYZ4.DotProduct(source)) < 0.98)
							{
								continue;
							}
							double num9 = (new XYZ((endPoint.X + endPoint2.X) / 2.0, (endPoint.Y + endPoint2.Y) / 2.0, koUvYbdtqkk) - xYZ6).DotProduct(xYZ5);
							double num10 = Math.Abs(num9);
							if (!(num10 < 0.001) && !(num10 > analyticalCreationOptions_1.FloorBeamTolerance))
							{
								double val = xYZ.DotProduct(xYZ4);
								double val2 = xYZ2.DotProduct(xYZ4);
								double val3 = new XYZ(endPoint.X, endPoint.Y, 0.0).DotProduct(xYZ4);
								double val4 = new XYZ(endPoint2.X, endPoint2.Y, 0.0).DotProduct(xYZ4);
								double num11 = xYZ6.DotProduct(xYZ4);
								double val5 = Math.Min(val, val2);
								double val6 = Math.Max(val, val2);
								double num12 = Math.Min(val3, val4);
								double num13 = Math.Max(val3, val4);
								if (!(Math.Min(val6, num13 + 2.0) - Math.Max(val5, num12 - 2.0) <= 0.0) && !(num11 < num12 - 1.0) && !(num11 > num13 + 1.0) && num10 < num5)
								{
									num5 = num10;
									num6 = num9;
									flag2 = true;
								}
							}
						}
						if (!flag2)
						{
							array[i] = XYZ.Zero;
							continue;
						}
						array[i] = xYZ5 * num6;
						try
						{
							File.AppendAllText("f:\\\\00_HtCode\\\\HtStructural\\\\src\\\\HtStructural.Addin\\\\diagnostic_log_service.txt", $"  Floor [{id}] beam edge snap: edge={i}, delta={num6 * 304.8:F0}mm, tol={analyticalCreationOptions_1.FloorBeamTolerance * 304.8:F0}mm\\n");
						}
						catch
						{
						}
					}
					else
					{
						array[i] = XYZ.Zero;
					}
				}
				else
				{
					array2[i] = true;
					array[i] = XYZ.Zero;
				}
			}
			List<XYZ> list4 = new List<XYZ>();
			for (int j = 0; j < count; j++)
			{
				int num14 = (j - 1 + count) % count;
				int num15 = j;
				bool flag3 = array2[num14];
				bool flag4 = array2[num15];
				XYZ endPoint3 = list3[num15].GetEndPoint(0);
				if (!(flag3 | flag4))
				{
					XYZ xYZ8 = list3[num14].GetEndPoint(0) + array[num14];
					XYZ xYZ9 = list3[num14].GetEndPoint(1) + array[num14];
					XYZ xYZ10 = (xYZ9 - xYZ8).Normalize();
					XYZ xYZ11 = list3[num15].GetEndPoint(0) + array[num15];
					XYZ xYZ12 = (list3[num15].GetEndPoint(1) + array[num15] - xYZ11).Normalize();
					if (Math.Abs(xYZ10.DotProduct(xYZ12)) <= 0.95)
					{
						XYZ xYZ13 = z2WjsUI2xWO(xYZ8, xYZ10, xYZ11, xYZ12);
						if (xYZ13 == null || !(xYZ13.DistanceTo(xYZ9) < 16.4))
						{
							list4.Add(QqpjsiSBJ93(new XYZ((xYZ9.X + xYZ11.X) / 2.0, (xYZ9.Y + xYZ11.Y) / 2.0, koUvYbdtqkk)));
						}
						else
						{
							list4.Add(QqpjsiSBJ93(xYZ13));
						}
					}
					else
					{
						list4.Add(QqpjsiSBJ93(new XYZ((xYZ9.X + xYZ11.X) / 2.0, (xYZ9.Y + xYZ11.Y) / 2.0, koUvYbdtqkk)));
					}
				}
				else
				{
					list4.Add(new XYZ(endPoint3.X, endPoint3.Y, koUvYbdtqkk));
				}
			}
			CurveLoop curveLoop3 = null;
			try
			{
				List<Curve> list5 = new List<Curve>();
				for (int k = 0; k < count; k++)
				{
					if (!array2[k])
					{
						XYZ xYZ14 = list4[k];
						XYZ xYZ15 = list4[(k + 1) % count];
						if (!(xYZ14.DistanceTo(xYZ15) <= 0.01))
						{
							list5.Add(Line.CreateBound(xYZ14, xYZ15));
						}
					}
					else
					{
						list5.Add(list3[k].Clone());
					}
				}
				List<Curve> list6 = BMUjsldgjgY(list5);
				if (list6.Count >= 3)
				{
					curveLoop3 = CurveLoop.Create(list6);
				}
			}
			catch (Exception ex2)
			{
				Trace.WriteLine($"[SmartSnap] Floor [{id}] - snapped loop invalid: {ex2.Message}");
			}
			if (curveLoop3 == null || (analyticalCreationOptions_1.PreserveElevation && list.Any((Curve c) => !(Math.Abs(c.GetEndPoint(0).Z - koUvYbdtqkk) <= 0.0032808398950131233) || Math.Abs(c.GetEndPoint(1).Z - koUvYbdtqkk) > 0.0032808398950131233)))
			{
				curveLoop3 = curveLoop2;
			}
			try
			{
				AnalyticalPanel analyticalPanel = t5ujssYVSMq(element_0, curveLoop3, curveLoop2, analyticalCreationResult_0, curveLoop_0 == null);
				try
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 2);
					defaultInterpolatedStringHandler.AppendLiteral("  AnalyticalPanel created: ");
					defaultInterpolatedStringHandler.AppendFormatted(analyticalPanel != null);
					defaultInterpolatedStringHandler.AppendLiteral(", Id: ");
					object obj3;
					if (analyticalPanel != null)
					{
						obj3 = analyticalPanel.Id;
						if (obj3 != null)
						{
							goto IL_0bd9;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = ElementId.InvalidElementId;
					goto IL_0bd9;
					IL_0bd9:
					defaultInterpolatedStringHandler.AppendFormatted((ElementId)obj3);
					defaultInterpolatedStringHandler.AppendLiteral("\n");
					string contents = defaultInterpolatedStringHandler.ToStringAndClear();
					File.AppendAllText("f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\diagnostic_log_service.txt", contents);
				}
				catch
				{
				}
				if (analyticalPanel == null)
				{
					analyticalCreationResult_0.SkippedCount++;
					analyticalCreationResult_0.Errors.Add($"[{id}] Sàn {element_0.Name}: không tạo được AnalyticalPanel; xem diagnostic_log_service.txt.");
					return null;
				}
				rYDjscwxJ4Q(analyticalPanel, element_0.LevelId);
				try
				{
					JH5jnWgUpnc(element_0, analyticalPanel.Id, analyticalCreationOptions_1);
				}
				catch
				{
				}
				if (analyticalCreationOptions_1.AssociatePhysical)
				{
					try
					{
						analyticalToPhysicalAssociationManager_0.AddAssociation(analyticalPanel.Id, id);
					}
					catch
					{
					}
				}
				analyticalCreationResult_0.CreatedCount++;
				return analyticalPanel;
			}
			catch (Exception ex3)
			{
				Trace.WriteLine($"[SmartSnap] Floor create failed [{id}]: {ex3.Message}");
				analyticalCreationResult_0.SkippedCount++;
				analyticalCreationResult_0.Errors.Add($"[{id}] Sàn {element_0.Name}: {ex3.Message}");
				hpUjsnXwkwO(element_0, "failed", ex3.ToString());
				return null;
			}
		}
		analyticalCreationResult_0.SkippedCount++;
		return null;
	}

	private void hpUjsnXwkwO(Element element_0, string string_0, string string_1)
	{
		try
		{
			File.AppendAllText("f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\diagnostic_log_service.txt", $"  Floor [{element_0.Id}] {string_0}: {string_1}\n");
		}
		catch
		{
		}
	}

	private AnalyticalPanel t5ujssYVSMq(Element element_0, CurveLoop curveLoop_0, CurveLoop curveLoop_1, AnalyticalCreationResult analyticalCreationResult_0, bool bool_0 = true)
	{
		int num = ((!bool_0) ? 3 : 4);
		for (int i = 0; i < num; i++)
		{
			try
			{
				CurveLoop curveLoop = null;
				if (i != 0)
				{
					if (i != 1)
					{
						if (i != 2)
						{
							if (i != 3)
							{
								goto IL_0035;
							}
							if (curveLoop_1.HasPlane() && !(Math.Abs(curveLoop_1.GetPlane().Normal.Z) < 0.999999))
							{
								curveLoop = ptJjsjHheCh(element_0, bool_0: false);
								if (curveLoop != null && curveLoop.HasPlane() && Math.Abs(curveLoop.GetPlane().Normal.Z) >= 0.999999)
								{
									double z = curveLoop_1.First().GetEndPoint(0).Z - curveLoop.First().GetEndPoint(0).Z;
									curveLoop = CurveLoop.CreateViaTransform(curveLoop, Transform.CreateTranslation(new XYZ(0.0, 0.0, z)));
									goto IL_0035;
								}
							}
							break;
						}
						curveLoop = Y41jsHiObT8(curveLoop_1);
						goto IL_0035;
					}
					curveLoop = curveLoop_1;
					goto IL_0035;
				}
				curveLoop = curveLoop_0;
				goto IL_0035;
				IL_0035:
				if (curveLoop == null)
				{
					continue;
				}
				using SubTransaction subTransaction = new SubTransaction(Cx3jswktK6Z);
				subTransaction.Start();
				try
				{
					AnalyticalPanel analyticalPanel = AnalyticalPanel.Create(Cx3jswktK6Z, curveLoop);
					if (analyticalPanel != null)
					{
						Cx3jswktK6Z.Regenerate();
						if (subTransaction.Commit() == TransactionStatus.Committed)
						{
							hpUjsnXwkwO(element_0, "created", "attempt=" + i + ", edges=" + curveLoop.NumberOfCurves());
							if (i != 1)
							{
								if (i >= 2)
								{
									analyticalCreationResult_0.Warnings.Add("[" + element_0.Id?.ToString() + "] San " + element_0.Name + ": da dung bien du phong (attempt " + i + "); kiem tra lai bien san.");
								}
							}
							else
							{
								analyticalCreationResult_0.Warnings.Add("[" + element_0.Id?.ToString() + "] San " + element_0.Name + ": bien snap dam khong hop le, da tu dong dung bien goc vat ly (Attempt 1).");
							}
							return analyticalPanel;
						}
						throw new InvalidOperationException("Panel trial did not commit");
					}
					throw new InvalidOperationException("AnalyticalPanel.Create returned null");
				}
				catch
				{
					if (subTransaction.GetStatus() == TransactionStatus.Started)
					{
						subTransaction.RollBack();
					}
					throw;
				}
			}
			catch (Exception ex)
			{
				hpUjsnXwkwO(element_0, "attempt=" + i, ex.ToString());
				continue;
			}
		}
		return null;
	}

	private CurveLoop Y41jsHiObT8(CurveLoop curveLoop_0)
	{
		if (curveLoop_0 != null)
		{
			try
			{
				List<Curve> list = new List<Curve>();
				foreach (Curve item in curveLoop_0)
				{
					if (item != null)
					{
						list.Add(item.Clone());
					}
				}
				if (list.Count >= 3)
				{
					List<Curve> list2 = BMUjsldgjgY(list);
					if (list2 == null || list2.Count < 3)
					{
						return null;
					}
					double num = 5.0 / 762.0;
					bool flag = false;
					foreach (Curve item2 in list2)
					{
						if (!(item2.Length >= num))
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						List<Curve> list3 = new List<Curve>();
						for (int i = 0; i < list2.Count; i++)
						{
							Curve curve = list2[i];
							if (curve.Length < num && list3.Count > 0 && list3[list3.Count - 1] is Line line)
							{
								XYZ endPoint = line.GetEndPoint(0);
								XYZ endPoint2 = curve.GetEndPoint(1);
								if (endPoint.DistanceTo(endPoint2) > num)
								{
									list3[list3.Count - 1] = Line.CreateBound(endPoint, endPoint2);
									continue;
								}
							}
							list3.Add(curve);
						}
						if (list3.Count >= 3)
						{
							Curve curve2 = list3[0];
							Curve curve3 = list3[list3.Count - 1];
							if (curve3.Length < num && curve2 is Line line2)
							{
								XYZ endPoint3 = curve3.GetEndPoint(0);
								XYZ endPoint4 = line2.GetEndPoint(1);
								if (endPoint3.DistanceTo(endPoint4) > num)
								{
									list3[0] = Line.CreateBound(endPoint3, endPoint4);
									list3.RemoveAt(list3.Count - 1);
								}
							}
						}
						list2 = list3;
					}
					List<Curve> list4 = new List<Curve>();
					for (int j = 0; j < list2.Count; j++)
					{
						Curve curve4 = list2[j];
						Curve curve5 = list2[(j + 1) % list2.Count];
						XYZ endPoint5 = curve4.GetEndPoint(1);
						XYZ endPoint6 = curve5.GetEndPoint(0);
						double num2 = endPoint5.DistanceTo(endPoint6);
						if (!(num2 <= 1E-06) && num2 < 0.05 && curve4 is Line line3)
						{
							curve4 = Line.CreateBound(line3.GetEndPoint(0), endPoint6);
						}
						list4.Add(curve4);
					}
					list2 = BMUjsldgjgY(list4);
					if (list2.Count < 3)
					{
						return null;
					}
					return CurveLoop.Create(list2);
				}
				return null;
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	private XYZ z2WjsUI2xWO(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double num = xyz_1.X * xyz_3.Y - xyz_1.Y * xyz_3.X;
		if (Math.Abs(num) >= 1E-10)
		{
			double num2 = xyz_2.X - xyz_0.X;
			double num3 = xyz_2.Y - xyz_0.Y;
			double num4 = (num2 * xyz_3.Y - num3 * xyz_3.X) / num;
			return new XYZ(xyz_0.X + num4 * xyz_1.X, xyz_0.Y + num4 * xyz_1.Y, xyz_0.Z);
		}
		return null;
	}

	private List<Curve> gcJjsL0mb4u(List<Curve> list_1, List<List<XYZ>> list_2, double double_0)
	{
		double num = 3.0;
		List<Curve> list = new List<Curve>();
		foreach (Curve item in list_1)
		{
			if (!(item is Line))
			{
				XYZ endPoint = item.GetEndPoint(0);
				XYZ endPoint2 = item.GetEndPoint(1);
				List<XYZ> list2 = null;
				double num2 = double.MaxValue;
				bool flag = false;
				foreach (List<XYZ> item2 in list_2)
				{
					if (item2 != null && item2.Count >= 2)
					{
						XYZ xyz_ = item2[0];
						XYZ xyz_2 = item2[item2.Count - 1];
						double num3 = WXMjsCRoFpu(endPoint, xyz_);
						double num4 = WXMjsCRoFpu(endPoint2, xyz_2);
						double num5 = num3 + num4;
						double num6 = WXMjsCRoFpu(endPoint, xyz_2);
						double num7 = WXMjsCRoFpu(endPoint2, xyz_);
						double num8 = num6 + num7;
						double num9 = Math.Min(num5, num8);
						if (num9 < num2 && num9 < num * 2.0)
						{
							num2 = num9;
							list2 = item2;
							flag = num8 < num5;
						}
					}
				}
				if (list2 == null)
				{
					int num10 = fGgjsQmPY25?.CurvedBeamSegments ?? 8;
					if (num10 < 2)
					{
						num10 = 2;
					}
					List<XYZ> list3 = new List<XYZ>();
					for (int i = 0; i <= num10; i++)
					{
						double parameter = (double)i / (double)num10;
						XYZ xYZ = item.Evaluate(parameter, normalized: true);
						list3.Add(new XYZ(xYZ.X, xYZ.Y, double_0));
					}
					for (int j = 0; j < list3.Count - 1; j++)
					{
						if (!(list3[j].DistanceTo(list3[j + 1]) <= 0.001))
						{
							list.Add(Line.CreateBound(list3[j], list3[j + 1]));
						}
					}
					continue;
				}
				List<XYZ> list4 = new List<XYZ>();
				if (!flag)
				{
					foreach (XYZ item3 in list2)
					{
						list4.Add(new XYZ(item3.X, item3.Y, double_0));
					}
				}
				else
				{
					for (int num11 = list2.Count - 1; num11 >= 0; num11--)
					{
						list4.Add(new XYZ(list2[num11].X, list2[num11].Y, double_0));
					}
				}
				for (int k = 0; k < list4.Count - 1; k++)
				{
					if (!(list4[k].DistanceTo(list4[k + 1]) <= 0.001))
					{
						list.Add(Line.CreateBound(list4[k], list4[k + 1]));
					}
				}
			}
			else
			{
				list.Add(item);
			}
		}
		return list;
	}

	private double WXMjsCRoFpu(XYZ xyz_0, XYZ xyz_1)
	{
		double num = xyz_0.X - xyz_1.X;
		double num2 = xyz_0.Y - xyz_1.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	private XYZ QqpjsiSBJ93(XYZ xyz_0)
	{
		return new XYZ(Math.Round(xyz_0.X, 5), Math.Round(xyz_0.Y, 5), Math.Round(xyz_0.Z, 5));
	}

	private List<(XYZ, XYZ)> mCIjsecMySn(List<Curve> list_1)
	{
		if (list_1 == null || list_1.Count == 0)
		{
			return new List<(XYZ, XYZ)>();
		}
		List<(XYZ, XYZ)> list = new List<(XYZ, XYZ)>();
		foreach (Curve item in list_1)
		{
			list.Add((item.GetEndPoint(0), item.GetEndPoint(1)));
		}
		if (list.Count >= 2)
		{
			List<(XYZ, XYZ)> list2 = new List<(XYZ, XYZ)>();
			XYZ xYZ = list[0].Item1;
			XYZ xYZ2 = list[0].Item2;
			for (int i = 1; i < list.Count; i++)
			{
				(XYZ, XYZ) tuple = list[i];
				XYZ xYZ3 = new XYZ(xYZ2.X - xYZ.X, xYZ2.Y - xYZ.Y, 0.0);
				XYZ xYZ4 = new XYZ(tuple.Item2.X - tuple.Item1.X, tuple.Item2.Y - tuple.Item1.Y, 0.0);
				double length = xYZ3.GetLength();
				double length2 = xYZ4.GetLength();
				bool flag = false;
				if (length > 0.001 && length2 > 0.001)
				{
					flag = Math.Abs(xYZ3.Normalize().DotProduct(xYZ4.Normalize())) > 0.999;
				}
				if (!flag)
				{
					list2.Add((xYZ, xYZ2));
					(xYZ, xYZ2) = tuple;
				}
				else
				{
					xYZ2 = tuple.Item2;
				}
			}
			list2.Add((xYZ, xYZ2));
			if (list2.Count >= 2)
			{
				(XYZ, XYZ) tuple3 = list2[0];
				(XYZ, XYZ) tuple4 = list2[list2.Count - 1];
				XYZ xYZ5 = new XYZ(tuple3.Item2.X - tuple3.Item1.X, tuple3.Item2.Y - tuple3.Item1.Y, 0.0);
				XYZ xYZ6 = new XYZ(tuple4.Item2.X - tuple4.Item1.X, tuple4.Item2.Y - tuple4.Item1.Y, 0.0);
				double length3 = xYZ5.GetLength();
				double length4 = xYZ6.GetLength();
				if (length3 > 0.001 && length4 > 0.001 && Math.Abs(xYZ5.Normalize().DotProduct(xYZ6.Normalize())) > 0.999)
				{
					(XYZ, XYZ) value = (tuple4.Item1, tuple3.Item2);
					list2.RemoveAt(list2.Count - 1);
					list2[0] = value;
				}
			}
			return list2;
		}
		return list;
	}

	private List<Curve> BMUjsldgjgY(List<Curve> list_1)
	{
		if (list_1 == null || list_1.Count == 0)
		{
			return new List<Curve>();
		}
		List<Curve> list = new List<Curve>();
		Line line = null;
		foreach (Curve item in list_1)
		{
			if (!(item is Line line2))
			{
				if (line != null)
				{
					list.Add(line);
					line = null;
				}
				list.Add(item);
			}
			else if (!(line == null))
			{
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				XYZ endPoint3 = line2.GetEndPoint(0);
				XYZ endPoint4 = line2.GetEndPoint(1);
				XYZ xYZ = (endPoint2 - endPoint).Normalize();
				XYZ source = (endPoint4 - endPoint3).Normalize();
				if (Math.Abs(xYZ.DotProduct(source)) <= 0.999 || !(endPoint2.DistanceTo(endPoint3) < 0.1))
				{
					list.Add(line);
					line = line2;
				}
				else if (endPoint.DistanceTo(endPoint4) > 0.01)
				{
					line = Line.CreateBound(endPoint, endPoint4);
				}
			}
			else
			{
				line = line2;
			}
		}
		if (line != null)
		{
			list.Add(line);
		}
		if (list.Count >= 2 && list[0] is Line line3 && list[list.Count - 1] is Line line4)
		{
			XYZ endPoint5 = line3.GetEndPoint(0);
			XYZ endPoint6 = line3.GetEndPoint(1);
			XYZ endPoint7 = line4.GetEndPoint(0);
			XYZ endPoint8 = line4.GetEndPoint(1);
			XYZ xYZ2 = (endPoint6 - endPoint5).Normalize();
			XYZ source2 = (endPoint8 - endPoint7).Normalize();
			if (Math.Abs(xYZ2.DotProduct(source2)) > 0.999 && endPoint8.DistanceTo(endPoint5) < 0.1 && endPoint7.DistanceTo(endPoint6) > 0.01)
			{
				Line value = Line.CreateBound(endPoint7, endPoint6);
				list.RemoveAt(list.Count - 1);
				list[0] = value;
			}
		}
		return list;
	}

	private static List<Curve> g43jsMKwEZ1(IList<Curve> ilist_0, double double_0 = 0.005)
	{
		if (ilist_0 == null || ilist_0.Count < 3)
		{
			return null;
		}
		List<Curve> list = new List<Curve>(ilist_0);
		List<Curve> list2 = new List<Curve>();
		Curve curve = list[0];
		list2.Add(curve);
		list.RemoveAt(0);
		while (list.Count > 0)
		{
			XYZ endPoint = curve.GetEndPoint(1);
			int num = -1;
			bool flag = false;
			double num2 = double.MaxValue;
			for (int i = 0; i < list.Count; i++)
			{
				Curve curve2 = list[i];
				double num3 = curve2.GetEndPoint(0).DistanceTo(endPoint);
				double num4 = curve2.GetEndPoint(1).DistanceTo(endPoint);
				if (!(num3 >= num2))
				{
					num2 = num3;
					num = i;
					flag = false;
				}
				if (!(num4 >= num2))
				{
					num2 = num4;
					num = i;
					flag = true;
				}
			}
			if (num < 0 || !(num2 <= double_0))
			{
				return null;
			}
			Curve curve3 = list[num];
			list.RemoveAt(num);
			if (flag)
			{
				curve3 = curve3.CreateReversed();
			}
			list2.Add(curve3);
			curve = curve3;
		}
		if (list2.Last().GetEndPoint(1).DistanceTo(list2.First().GetEndPoint(0)) > double_0)
		{
			return null;
		}
		return list2;
	}

	private static CurveLoop Eavjs9neNe8(IList<Curve> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count < 3)
		{
			return null;
		}
		try
		{
			CurveLoop curveLoop = CurveLoop.Create(ilist_0.ToList());
			if (curveLoop != null && !curveLoop.IsOpen())
			{
				return curveLoop;
			}
		}
		catch
		{
		}
		try
		{
			List<Curve> list = g43jsMKwEZ1(ilist_0);
			if (list != null && list.Count >= 3)
			{
				CurveLoop curveLoop2 = CurveLoop.Create(list);
				if (curveLoop2 != null && !curveLoop2.IsOpen())
				{
					return curveLoop2;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private List<CurveLoop> ejojsxkAjVw(Element element_0)
	{
		List<CurveLoop> list = new List<CurveLoop>();
		try
		{
			ElementId elementId = null;
			elementId = ((element_0 is Floor floor) ? floor.SketchId : (element_0.GetType().GetProperty("SketchId")?.GetValue(element_0) as ElementId));
			if (elementId != null && elementId != ElementId.InvalidElementId && Cx3jswktK6Z.GetElement(elementId) is Sketch sketch)
			{
				double num = 0.0;
				if (element_0.LevelId != ElementId.InvalidElementId && Cx3jswktK6Z.GetElement(element_0.LevelId) is Level level)
				{
					num = level.ProjectElevation;
				}
				Parameter parameter = element_0.get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM);
				if (parameter != null && parameter.HasValue)
				{
					num += parameter.AsDouble();
				}
				CurveArrArray profile = sketch.Profile;
				if (profile != null && profile.Size > 0)
				{
					for (int i = 0; i < profile.Size; i++)
					{
						CurveArray curveArray = profile.get_Item(i);
						if (curveArray == null || curveArray.Size < 3)
						{
							continue;
						}
						List<Curve> list2 = new List<Curve>();
						foreach (Curve item in curveArray)
						{
							if (!(item == null) && !(item.Length < 0.001))
							{
								double z = num - item.GetEndPoint(0).Z;
								list2.Add(item.CreateTransformed(Transform.CreateTranslation(new XYZ(0.0, 0.0, z))));
							}
						}
						if (list2.Count >= 3)
						{
							CurveLoop curveLoop = Eavjs9neNe8(list2);
							if (curveLoop != null && !curveLoop.IsOpen() && curveLoop.NumberOfCurves() >= 3)
							{
								list.Add(curveLoop);
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			hpUjsnXwkwO(element_0, "sketch-extract-failed", ex.Message);
		}
		return list;
	}

	private List<CurveLoop> z9YjsmaHeuh(Element element_0)
	{
		List<CurveLoop> list = ejojsxkAjVw(element_0);
		if (list == null || list.Count <= 0)
		{
			List<CurveLoop> list2 = new List<CurveLoop>();
			try
			{
				if (element_0 is HostObject hostObject)
				{
					foreach (Reference topFace in HostObjectUtils.GetTopFaces(hostObject))
					{
						if (!(element_0.GetGeometryObjectFromReference(topFace) is PlanarFace planarFace))
						{
							continue;
						}
						foreach (CurveLoop edgesAsCurveLoop in planarFace.GetEdgesAsCurveLoops())
						{
							if (!edgesAsCurveLoop.IsOpen() && edgesAsCurveLoop.NumberOfCurves() >= 3)
							{
								list2.Add(edgesAsCurveLoop);
							}
						}
					}
				}
			}
			catch
			{
			}
			if (list2.Count <= 0)
			{
				CurveLoop curveLoop = ptJjsjHheCh(element_0);
				if (curveLoop != null)
				{
					list2.Add(curveLoop);
				}
				return list2;
			}
			return list2;
		}
		return list;
	}

	private CurveLoop ptJjsjHheCh(Element element_0, bool bool_0 = true)
	{
		try
		{
			List<CurveLoop> list = ejojsxkAjVw(element_0);
			if (list != null && list.Count > 0)
			{
				CurveLoop curveLoop = list.OrderByDescending((CurveLoop l) => Math.Abs(gZujsbpRrNt(l))).FirstOrDefault();
				if (curveLoop != null)
				{
					return curveLoop;
				}
			}
			if (bool_0 && element_0 is HostObject hostObject)
			{
				IList<Reference> topFaces = HostObjectUtils.GetTopFaces(hostObject);
				if (topFaces.Count == 1 && element_0.GetGeometryObjectFromReference(topFaces[0]) is PlanarFace planarFace)
				{
					CurveLoop curveLoop2 = (from loop in planarFace.GetEdgesAsCurveLoops()
						where !loop.IsOpen()
						orderby loop.GetExactLength() descending
						select loop).FirstOrDefault();
					if (curveLoop2 != null)
					{
						return curveLoop2;
					}
				}
			}
			if (!bool_0)
			{
				return null;
			}
			if (element_0 is HostObject hostObject2)
			{
				IList<Reference> topFaces2 = HostObjectUtils.GetTopFaces(hostObject2);
				if (topFaces2 != null && topFaces2.Count > 0)
				{
					PlanarFace planarFace2 = element_0.GetGeometryObjectFromReference(topFaces2[0]) as PlanarFace;
					if (planarFace2 != null)
					{
						IList<CurveLoop> edgesAsCurveLoops = planarFace2.GetEdgesAsCurveLoops();
						if (edgesAsCurveLoops != null && edgesAsCurveLoops.Count > 0)
						{
							CurveLoop result = edgesAsCurveLoops[0];
							double num = 0.0;
							foreach (CurveLoop item in edgesAsCurveLoops)
							{
								double num2 = 0.0;
								foreach (Curve item2 in item)
								{
									num2 += item2.Length;
								}
								if (num2 > num && !item.IsOpen())
								{
									num = num2;
									result = item;
								}
							}
							return result;
						}
					}
				}
			}
			Options options = new Options
			{
				ComputeReferences = false,
				DetailLevel = ViewDetailLevel.Coarse
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement == null)
			{
				return null;
			}
			PlanarFace planarFace3 = null;
			double num3 = 0.0;
			foreach (GeometryObject item3 in geometryElement)
			{
				Solid solid = null;
				if (!(item3 is Solid { Volume: not (<=0.0) } solid2))
				{
					if (item3 is GeometryInstance geometryInstance)
					{
						GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
						if (symbolGeometry != null)
						{
							foreach (GeometryObject item4 in symbolGeometry)
							{
								if (item4 is Solid { Volume: not (<=0.0) } solid3)
								{
									solid = solid3;
									break;
								}
							}
						}
					}
				}
				else
				{
					solid = solid2;
				}
				if (solid == null)
				{
					continue;
				}
				foreach (Face face in solid.Faces)
				{
					if (face is PlanarFace planarFace4 && planarFace4.FaceNormal.Z > 0.95)
					{
						double area = planarFace4.Area;
						if (area > num3)
						{
							num3 = area;
							planarFace3 = planarFace4;
						}
					}
				}
			}
			if (planarFace3 != null)
			{
				IList<CurveLoop> edgesAsCurveLoops2 = planarFace3.GetEdgesAsCurveLoops();
				if (edgesAsCurveLoops2 != null && edgesAsCurveLoops2.Count > 0)
				{
					CurveLoop result2 = edgesAsCurveLoops2[0];
					double num4 = 0.0;
					foreach (CurveLoop item5 in edgesAsCurveLoops2)
					{
						double num5 = 0.0;
						foreach (Curve item6 in item5)
						{
							num5 += item6.Length;
						}
						if (num5 > num4 && !item5.IsOpen())
						{
							num4 = num5;
							result2 = item5;
						}
					}
					return result2;
				}
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine($"[SmartSnap] GetFloorBoundary failed [{element_0.Id}]: {ex.Message}");
		}
		return null;
	}

	private void oRFjsNgjlko(Element element_0, List<Curve> list_1, List<(XYZ, double, double)> list_2, List<Curve> list_3, AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0, AnalyticalCreationOptions analyticalCreationOptions_1, AnalyticalCreationResult analyticalCreationResult_0)
	{
		if (element_0 is Wall wall)
		{
			ElementId id = element_0.Id;
			bool flag = analyticalToPhysicalAssociationManager_0.HasAssociation(id);
			if (!((analyticalCreationOptions_1.OnlyMissing && !analyticalCreationOptions_1.DeleteExisting) & flag))
			{
				if (analyticalCreationOptions_1.DeleteExisting & flag)
				{
					foreach (ElementId associatedElementId in analyticalToPhysicalAssociationManager_0.GetAssociatedElementIds(id))
					{
						if (associatedElementId != ElementId.InvalidElementId)
						{
							Cx3jswktK6Z.Delete(associatedElementId);
						}
					}
				}
				if (wall.Location is LocationCurve locationCurve)
				{
					Line line = locationCurve.Curve as Line;
					double num = ((Element)wall).get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM)?.AsDouble() ?? 0.0;
					if (!(num > 0.0) || line == null)
					{
						analyticalCreationResult_0.SkippedCount++;
						return;
					}
					XYZ endPoint = line.GetEndPoint(0);
					XYZ endPoint2 = line.GetEndPoint(1);
					XYZ xYZ = new XYZ(endPoint2.X - endPoint.X, endPoint2.Y - endPoint.Y, 0.0);
					if (xYZ.GetLength() >= 0.01)
					{
						XYZ xYZ2 = xYZ.Normalize();
						XYZ xYZ3 = new XYZ(0.0 - xYZ2.Y, xYZ2.X, 0.0).Normalize();
						XYZ xYZ4 = (endPoint + endPoint2) / 2.0;
						double num2 = analyticalCreationOptions_1.WallGridTolerance;
						double num3 = 0.0;
						bool flag2 = false;
						foreach (Curve item in list_1)
						{
							Line line2 = item as Line;
							if (line2 == null)
							{
								continue;
							}
							XYZ endPoint3 = line2.GetEndPoint(0);
							XYZ endPoint4 = line2.GetEndPoint(1);
							XYZ xYZ5 = new XYZ(endPoint4.X - endPoint3.X, endPoint4.Y - endPoint3.Y, 0.0);
							if (xYZ5.GetLength() < 0.001)
							{
								continue;
							}
							XYZ source = xYZ5.Normalize();
							if (!(Math.Abs(xYZ2.DotProduct(source)) < 0.99))
							{
								double num4 = (endPoint3 - xYZ4).DotProduct(xYZ3);
								double num5 = Math.Abs(num4);
								if (num5 <= num2)
								{
									num2 = num5;
									num3 = num4;
									flag2 = true;
								}
							}
						}
						XYZ xYZ6 = endPoint;
						XYZ xYZ7 = endPoint2;
						if (flag2)
						{
							XYZ xYZ8 = xYZ3 * num3;
							xYZ6 = QqpjsiSBJ93(new XYZ(xYZ6.X + xYZ8.X, xYZ6.Y + xYZ8.Y, xYZ6.Z));
							xYZ7 = QqpjsiSBJ93(new XYZ(xYZ7.X + xYZ8.X, xYZ7.Y + xYZ8.Y, xYZ7.Z));
						}
						double num6 = ((Element)wall).get_Parameter(BuiltInParameter.WALL_BASE_OFFSET)?.AsDouble() ?? 0.0;
						Parameter parameter = ((Element)wall).get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
						double num7 = 0.0;
						if (parameter != null && Cx3jswktK6Z.GetElement(parameter.AsElementId()) is Level level)
						{
							num7 = level.ProjectElevation;
						}
						double num8 = num7 + num6;
						double num9 = num8 + num;
						double num10 = analyticalCreationOptions_1.WallGridTolerance;
						foreach (var item2 in list_2)
						{
							if (!(num8 > item2.Item3) && !(num9 < item2.Item2))
							{
								XYZ xYZ9 = new XYZ(item2.Item1.X, item2.Item1.Y, xYZ6.Z);
								double num11 = xYZ6.DistanceTo(xYZ9);
								if (num11 < num10)
								{
									num10 = num11;
									double num12 = (xYZ9 - xYZ6).DotProduct(xYZ2);
									xYZ6 += xYZ2 * num12;
								}
							}
						}
						double num13 = analyticalCreationOptions_1.WallGridTolerance;
						foreach (var item3 in list_2)
						{
							if (!(num8 > item3.Item3) && !(num9 < item3.Item2))
							{
								XYZ xYZ10 = new XYZ(item3.Item1.X, item3.Item1.Y, xYZ7.Z);
								double num14 = xYZ7.DistanceTo(xYZ10);
								if (num14 < num13)
								{
									num13 = num14;
									double num15 = (xYZ10 - xYZ7).DotProduct(xYZ2);
									xYZ7 += xYZ2 * num15;
								}
							}
						}
						xYZ6 = QqpjsiSBJ93(xYZ6);
						xYZ7 = QqpjsiSBJ93(xYZ7);
						double num16 = ((!analyticalCreationOptions_1.PreserveElevation) ? analyticalCreationOptions_1.WallLevelTolerance : 0.0);
						double num17 = ((!analyticalCreationOptions_1.PreserveElevation) ? analyticalCreationOptions_1.WallLevelTolerance : 0.0);
						foreach (Curve item4 in list_3)
						{
							Line line3 = item4 as Line;
							if (line3 == null)
							{
								continue;
							}
							XYZ endPoint5 = line3.GetEndPoint(0);
							XYZ endPoint6 = line3.GetEndPoint(1);
							XYZ source2 = new XYZ(endPoint6.X - endPoint5.X, endPoint6.Y - endPoint5.Y, 0.0).Normalize();
							if (!(Math.Abs(xYZ2.DotProduct(source2)) < 0.996))
							{
								double num18 = Math.Abs(endPoint5.Z - num8);
								if (!(num18 >= num16))
								{
									num16 = num18;
									num8 = endPoint5.Z;
								}
								double num19 = Math.Abs(endPoint5.Z - num9);
								if (num19 < num17)
								{
									num17 = num19;
									num9 = endPoint5.Z;
								}
							}
						}
						XYZ xYZ11 = new XYZ(xYZ6.X, xYZ6.Y, num8);
						XYZ xYZ12 = new XYZ(xYZ7.X, xYZ7.Y, num8);
						XYZ xYZ13 = new XYZ(xYZ7.X, xYZ7.Y, num9);
						XYZ xYZ14 = new XYZ(xYZ6.X, xYZ6.Y, num9);
						CurveLoop curveLoop = new CurveLoop();
						curveLoop.Append(Line.CreateBound(xYZ11, xYZ12));
						curveLoop.Append(Line.CreateBound(xYZ12, xYZ13));
						curveLoop.Append(Line.CreateBound(xYZ13, xYZ14));
						curveLoop.Append(Line.CreateBound(xYZ14, xYZ11));
						ElementId elementId = ElementId.InvalidElementId;
						try
						{
							AnalyticalPanel analyticalPanel = AnalyticalPanel.Create(Cx3jswktK6Z, curveLoop);
							if (analyticalPanel != null)
							{
								elementId = analyticalPanel.Id;
								rYDjscwxJ4Q(analyticalPanel, element_0.LevelId);
							}
						}
						catch (Exception ex)
						{
							Trace.WriteLine($"[SmartSnap] Wall create failed [{id}]: {ex.Message}");
						}
						if (!(elementId == ElementId.InvalidElementId))
						{
							try
							{
								JH5jnWgUpnc(element_0, elementId, analyticalCreationOptions_1);
							}
							catch
							{
							}
							if (analyticalCreationOptions_1.AssociatePhysical)
							{
								try
								{
									analyticalToPhysicalAssociationManager_0.AddAssociation(elementId, id);
								}
								catch
								{
								}
							}
							analyticalCreationResult_0.CreatedCount++;
						}
						else
						{
							analyticalCreationResult_0.SkippedCount++;
						}
					}
					else
					{
						analyticalCreationResult_0.SkippedCount++;
					}
				}
				else
				{
					analyticalCreationResult_0.SkippedCount++;
				}
			}
			else
			{
				analyticalCreationResult_0.SkippedCount++;
			}
		}
		else
		{
			analyticalCreationResult_0.SkippedCount++;
		}
	}

	private void rYDjscwxJ4Q(Element element_0, ElementId elementId_0)
	{
		if (element_0 == null || elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return;
		}
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.LEVEL_PARAM);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(elementId_0);
				return;
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[SmartSnap] Set LEVEL_PARAM failed: " + ex.Message);
		}
		try
		{
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.FAMILY_LEVEL_PARAM);
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				parameter2.Set(elementId_0);
				return;
			}
		}
		catch (Exception ex2)
		{
			Trace.WriteLine("[SmartSnap] Set FAMILY_LEVEL_PARAM failed: " + ex2.Message);
		}
		try
		{
			Parameter parameter3 = element_0.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
			if (parameter3 != null && !parameter3.IsReadOnly)
			{
				parameter3.Set(elementId_0);
			}
		}
		catch (Exception ex3)
		{
			Trace.WriteLine("[SmartSnap] Set FAMILY_BASE_LEVEL_PARAM failed: " + ex3.Message);
		}
	}

	private bool gAOjsTgNAXr(Element element_0)
	{
		string name;
		object obj;
		if (element_0 != null)
		{
			name = element_0.Name;
			Element element = Cx3jswktK6Z.GetElement(element_0.GetTypeId());
			if (element == null)
			{
				obj = null;
			}
			else
			{
				obj = element.Name;
				if (obj != null)
				{
					goto IL_0026;
				}
			}
			obj = "";
			goto IL_0026;
		}
		return false;
		IL_0026:
		string text = (string)obj;
		if (name.IndexOf("Cọc", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Coc", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Pile", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Cọc", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Coc", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return text.IndexOf("Pile", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private bool x1gjs3CoHmK(Element element_0)
	{
		string name;
		object obj;
		if (element_0 != null)
		{
			name = element_0.Name;
			Element element = Cx3jswktK6Z.GetElement(element_0.GetTypeId());
			if (element == null)
			{
				obj = null;
			}
			else
			{
				obj = element.Name;
				if (obj != null)
				{
					goto IL_002c;
				}
			}
			obj = "";
			goto IL_002c;
		}
		return false;
		IL_002c:
		string text = (string)obj;
		if (name.IndexOf("Lót", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Lot", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Lean", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("BTL", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Lót", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Lot", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Lean", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("BTL", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		if (element_0.Category?.Id.bqynAg4Pog4() == -2001300L)
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null && boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z < 0.49212598425196846)
			{
				return true;
			}
		}
		return false;
	}

	private XYZ y3NjsZ1bwwc(Element element_0)
	{
		if (element_0 == null)
		{
			return null;
		}
		XYZ xYZ = null;
		double num = double.MinValue;
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			num = boundingBoxXYZ.Max.Z;
			xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
		}
		if (!(element_0.Location is LocationPoint locationPoint))
		{
			if (!(element_0.Location is LocationCurve locationCurve))
			{
				if (xYZ == null || num == double.MinValue)
				{
					return null;
				}
				return new XYZ(xYZ.X, xYZ.Y, num);
			}
			XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
			XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
			if (!(endPoint.Z <= endPoint2.Z))
			{
				return endPoint;
			}
			return endPoint2;
		}
		return new XYZ(locationPoint.Point.X, locationPoint.Point.Y, (num == double.MinValue) ? locationPoint.Point.Z : num);
	}

	private ElementId fGqjsPko319(XYZ xyz_0, List<(Element, ElementId, CurveLoop)> list_1)
	{
		foreach (var item in list_1)
		{
			if (item.Item3 != null && liRjsRL4W7b(xyz_0, item.Item3))
			{
				return item.Item2;
			}
		}
		ElementId result = ElementId.InvalidElementId;
		double num = double.MaxValue;
		foreach (var item2 in list_1)
		{
			if (item2.Item3 != null)
			{
				double num2 = HvYjsJVtNb6(xyz_0, item2.Item3);
				if (num2 < num)
				{
					num = num2;
					result = item2.Item2;
				}
			}
		}
		if (num >= 5.0)
		{
			return ElementId.InvalidElementId;
		}
		return result;
	}

	private bool liRjsRL4W7b(XYZ xyz_0, CurveLoop curveLoop_0)
	{
		if (curveLoop_0 != null)
		{
			int num = 0;
			double x = xyz_0.X;
			double y = xyz_0.Y;
			foreach (Curve item in curveLoop_0)
			{
				XYZ endPoint = item.GetEndPoint(0);
				XYZ endPoint2 = item.GetEndPoint(1);
				double x2 = endPoint.X;
				double y2 = endPoint.Y;
				double x3 = endPoint2.X;
				double y3 = endPoint2.Y;
				if (y2 > y != y3 > y && x < (x3 - x2) * (y - y2) / (y3 - y2) + x2)
				{
					num++;
				}
			}
			return num % 2 != 0;
		}
		return false;
	}

	private double HvYjsJVtNb6(XYZ xyz_0, CurveLoop curveLoop_0)
	{
		double num = double.MaxValue;
		foreach (Curve item in curveLoop_0)
		{
			XYZ endPoint = item.GetEndPoint(0);
			XYZ endPoint2 = item.GetEndPoint(1);
			double num2 = PlvjsDhfjJr(xyz_0, endPoint, endPoint2);
			if (num2 < num)
			{
				num = num2;
			}
		}
		return num;
	}

	private double PlvjsDhfjJr(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		double num = xyz_2.X - xyz_1.X;
		double num2 = xyz_2.Y - xyz_1.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			double val = ((xyz_0.X - xyz_1.X) * num + (xyz_0.Y - xyz_1.Y) * num2) / num3;
			val = Math.Max(0.0, Math.Min(1.0, val));
			double num4 = xyz_1.X + val * num;
			double num5 = xyz_1.Y + val * num2;
			return Math.Sqrt(Math.Pow(xyz_0.X - num4, 2.0) + Math.Pow(xyz_0.Y - num5, 2.0));
		}
		return Math.Sqrt(Math.Pow(xyz_0.X - xyz_1.X, 2.0) + Math.Pow(xyz_0.Y - xyz_1.Y, 2.0));
	}

	private static double gZujsbpRrNt(CurveLoop curveLoop_0)
	{
		if (curveLoop_0 == null)
		{
			return 0.0;
		}
		List<XYZ> list = new List<XYZ>();
		foreach (Curve item in curveLoop_0)
		{
			if (!(item is Line))
			{
				IList<XYZ> list2 = item.Tessellate();
				for (int i = 0; i < list2.Count - 1; i++)
				{
					list.Add(list2[i]);
				}
			}
			else
			{
				list.Add(item.GetEndPoint(0));
			}
		}
		int count = list.Count;
		if (count >= 3)
		{
			double num = 0.0;
			for (int j = 0; j < count; j++)
			{
				int index = (j + 1) % count;
				num += list[j].X * list[index].Y - list[index].X * list[j].Y;
			}
			return num * 0.5;
		}
		return 0.0;
	}

	private static bool wnNjsvgIp6A(XYZ xyz_0, CurveLoop curveLoop_0)
	{
		if (curveLoop_0 == null)
		{
			return false;
		}
		List<XYZ> list = new List<XYZ>();
		foreach (Curve item in curveLoop_0)
		{
			if (!(item is Line))
			{
				IList<XYZ> list2 = item.Tessellate();
				for (int i = 0; i < list2.Count - 1; i++)
				{
					list.Add(list2[i]);
				}
			}
			else
			{
				list.Add(item.GetEndPoint(0));
			}
		}
		int count = list.Count;
		if (count < 3)
		{
			return false;
		}
		bool flag = false;
		int num = 0;
		int index = count - 1;
		while (num < count)
		{
			XYZ xYZ = list[num];
			XYZ xYZ2 = list[index];
			double num2 = xYZ2.Y - xYZ.Y;
			if (Math.Abs(num2) < 1E-12)
			{
				num2 = ((num2 >= 0.0) ? 1E-12 : (-1E-12));
			}
			if (xYZ.Y > xyz_0.Y != xYZ2.Y > xyz_0.Y && xyz_0.X < (xYZ2.X - xYZ.X) * (xyz_0.Y - xYZ.Y) / num2 + xYZ.X)
			{
				flag = !flag;
			}
			index = num++;
		}
		return flag;
	}

	private static List<EdQx45vYx6IWgOnbuqxl> PBejsBkJVtr(IList<CurveLoop> ilist_0)
	{
		List<EdQx45vYx6IWgOnbuqxl> list = new List<EdQx45vYx6IWgOnbuqxl>();
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return list;
		}
		List<CurveLoop> list2 = ilist_0.Where((CurveLoop l) => l != null && !l.IsOpen() && l.NumberOfCurves() >= 3).ToList();
		if (list2.Count != 0)
		{
			if (list2.Count != 1)
			{
				{
					foreach (CurveLoop item in list2.OrderByDescending((CurveLoop l) => Math.Abs(gZujsbpRrNt(l))).ToList())
					{
						EdQx45vYx6IWgOnbuqxl edQx45vYx6IWgOnbuqxl = null;
						List<XYZ> list3 = new List<XYZ>();
						foreach (Curve item2 in item)
						{
							list3.Add(item2.GetEndPoint(0));
							list3.Add(item2.Evaluate(0.5, normalized: true));
						}
						foreach (EdQx45vYx6IWgOnbuqxl item3 in list)
						{
							int num = 0;
							foreach (XYZ item4 in list3)
							{
								if (wnNjsvgIp6A(item4, item3.qEivYmaK760))
								{
									num++;
								}
							}
							if (num > list3.Count / 2)
							{
								edQx45vYx6IWgOnbuqxl = item3;
								break;
							}
						}
						if (edQx45vYx6IWgOnbuqxl == null)
						{
							list.Add(new EdQx45vYx6IWgOnbuqxl
							{
								qEivYmaK760 = item
							});
						}
						else
						{
							edQx45vYx6IWgOnbuqxl.cVbvYjtOLUb.Add(item);
						}
					}
					return list;
				}
			}
			list.Add(new EdQx45vYx6IWgOnbuqxl
			{
				qEivYmaK760 = list2[0]
			});
			return list;
		}
		return list;
	}

	private bool lCMjsGQKBq0(Element element_0, List<Curve> list_1, List<(XYZ, double, double)> list_2, List<List<XYZ>> list_3, AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0, AnalyticalCreationOptions analyticalCreationOptions_1, AnalyticalCreationResult analyticalCreationResult_0)
	{
		if (!analyticalCreationOptions_1.OnlyMissing || analyticalCreationOptions_1.DeleteExisting || !analyticalToPhysicalAssociationManager_0.HasAssociation(element_0.Id))
		{
			List<CurveLoop> list = new List<CurveLoop>();
			try
			{
				List<CurveLoop> list2 = z9YjsmaHeuh(element_0);
				if (list2 != null && list2.Count > 0)
				{
					foreach (CurveLoop item in list2)
					{
						if (item != null && !item.IsOpen() && item.NumberOfCurves() >= 3)
						{
							list.Add(item);
						}
					}
				}
				if (list.Count == 0 && element_0 is HostObject hostObject)
				{
					foreach (Reference topFace in HostObjectUtils.GetTopFaces(hostObject))
					{
						if (!(element_0.GetGeometryObjectFromReference(topFace) is PlanarFace planarFace))
						{
							continue;
						}
						IList<CurveLoop> edgesAsCurveLoops = planarFace.GetEdgesAsCurveLoops();
						if (edgesAsCurveLoops == null)
						{
							continue;
						}
						foreach (CurveLoop item2 in edgesAsCurveLoops)
						{
							if (item2 != null && !item2.IsOpen() && item2.NumberOfCurves() >= 3)
							{
								list.Add(item2);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				hpUjsnXwkwO(element_0, "extract-loops-failed", ex.Message);
				return false;
			}
			if (list.Count != 0)
			{
				List<EdQx45vYx6IWgOnbuqxl> list3 = PBejsBkJVtr(list);
				if (list3.Count != 0)
				{
					if (!list3.All((EdQx45vYx6IWgOnbuqxl g) => g.cVbvYjtOLUb.Count == 0))
					{
						hpUjsnXwkwO(element_0, "holes-detected", $"found {list3.Count} islands, total holes={list3.Sum((EdQx45vYx6IWgOnbuqxl g) => g.cVbvYjtOLUb.Count)}");
						int num = 0;
						for (int num2 = 0; num2 < list3.Count; num2++)
						{
							EdQx45vYx6IWgOnbuqxl edQx45vYx6IWgOnbuqxl = list3[num2];
							AnalyticalCreationOptions analyticalCreationOptions_2 = analyticalCreationOptions_1;
							if (num2 > 0)
							{
								analyticalCreationOptions_2 = QAfjnzaRyrL(analyticalCreationOptions_1, bool_0: false, bool_1: false);
							}
							AnalyticalPanel analyticalPanel = W1djsVsXufK(element_0, list_1, list_2, list_3, analyticalToPhysicalAssociationManager_0, analyticalCreationOptions_2, analyticalCreationResult_0, edQx45vYx6IWgOnbuqxl.qEivYmaK760);
							if (analyticalPanel != null)
							{
								num++;
								if (edQx45vYx6IWgOnbuqxl.cVbvYjtOLUb.Count > 0)
								{
									SXyjshU1ort(element_0, analyticalPanel, edQx45vYx6IWgOnbuqxl.cVbvYjtOLUb, analyticalCreationResult_0);
								}
							}
						}
						return num > 0;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		analyticalCreationResult_0.SkippedCount++;
		return true;
	}

	private void SXyjshU1ort(Element element_0, AnalyticalPanel analyticalPanel_0, List<CurveLoop> list_1, AnalyticalCreationResult analyticalCreationResult_0)
	{
		if (analyticalPanel_0 == null || list_1 == null || list_1.Count == 0)
		{
			return;
		}
		CurveLoop outerContour = analyticalPanel_0.GetOuterContour();
		if (outerContour == null || outerContour.NumberOfCurves() == 0)
		{
			return;
		}
		double z = outerContour.First().GetEndPoint(0).Z;
		int num = 0;
		foreach (CurveLoop item in list_1)
		{
			if (item == null || item.IsOpen() || item.NumberOfCurves() < 3)
			{
				continue;
			}
			double z2 = item.First().GetEndPoint(0).Z;
			Transform transform = Transform.CreateTranslation(new XYZ(0.0, 0.0, z - z2));
			CurveLoop curveLoop = null;
			try
			{
				curveLoop = CurveLoop.CreateViaTransform(item, transform);
			}
			catch
			{
				curveLoop = item;
			}
			List<CurveLoop> list = new List<CurveLoop> { curveLoop };
			try
			{
				List<Curve> list2 = new List<Curve>();
				foreach (Curve item2 in curveLoop)
				{
					list2.Add(item2.CreateReversed());
				}
				list2.Reverse();
				list.Add(CurveLoop.Create(list2));
			}
			catch
			{
			}
			try
			{
				CurveLoop curveLoop2 = Y41jsHiObT8(curveLoop);
				if (curveLoop2 != null)
				{
					list.Add(curveLoop2);
				}
			}
			catch
			{
			}
			bool flag = false;
			foreach (CurveLoop item3 in list)
			{
				if (item3 == null)
				{
					continue;
				}
				using (SubTransaction subTransaction = new SubTransaction(Cx3jswktK6Z))
				{
					subTransaction.Start();
					try
					{
						if (AnalyticalOpening.Create(Cx3jswktK6Z, item3, analyticalPanel_0.Id) == null)
						{
							goto IL_0181;
						}
						Cx3jswktK6Z.Regenerate();
						if (subTransaction.Commit() != TransactionStatus.Committed)
						{
							goto IL_0181;
						}
						flag = true;
						num++;
						goto end_IL_016c;
						IL_0181:
						if (subTransaction.GetStatus() == TransactionStatus.Started)
						{
							subTransaction.RollBack();
						}
						continue;
						end_IL_016c:;
					}
					catch
					{
						if (subTransaction.GetStatus() == TransactionStatus.Started)
						{
							subTransaction.RollBack();
						}
						continue;
					}
				}
				break;
			}
			if (!flag)
			{
				hpUjsnXwkwO(element_0, "opening-skipped", $"Could not create analytical opening for hole with {item.NumberOfCurves()} edges");
				analyticalCreationResult_0.Warnings.Add($"[{element_0.Id}] Sàn {element_0.Name}: không tạo được 1 lỗ mở do hình học không tương thích.");
			}
		}
		hpUjsnXwkwO(element_0, "openings-summary", $"Created {num}/{list_1.Count} openings on Panel {analyticalPanel_0.Id}");
	}

	internal static bool MyBEmX6r6cyQ8ZTVX83w()
	{
		return Dc5EDU6rQebEJQBpAmR2 == null;
	}
}
