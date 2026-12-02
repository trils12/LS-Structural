using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;

public class ModelEtabsRevitBuilderHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private StructuralModel3D X2GmOgWDuJE;

	[CompilerGenerated]
	private string SoZmOabOKQ1;

	[CompilerGenerated]
	private string LN3mOKgVimi;

	[CompilerGenerated]
	private string DPimOEB8a3U;

	internal static object vMLbjw6hBTMiO6S9C3o6;

	public StructuralModel3D ModelToBuild
	{
		[CompilerGenerated]
		get
		{
			return X2GmOgWDuJE;
		}
		[CompilerGenerated]
		set
		{
			X2GmOgWDuJE = value;
		}
	}

	public string SelectedColumnFamily
	{
		[CompilerGenerated]
		get
		{
			return SoZmOabOKQ1;
		}
		[CompilerGenerated]
		set
		{
			SoZmOabOKQ1 = value;
		}
	}

	public string SelectedBeamFamily
	{
		[CompilerGenerated]
		get
		{
			return LN3mOKgVimi;
		}
		[CompilerGenerated]
		set
		{
			LN3mOKgVimi = value;
		}
	}

	public string SelectedFloorType
	{
		[CompilerGenerated]
		get
		{
			return DPimOEB8a3U;
		}
		[CompilerGenerated]
		set
		{
			DPimOEB8a3U = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (ModelToBuild == null)
		{
			return;
		}
		Document document = uiapplication_0.ActiveUIDocument?.Document;
		if (document == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		try
		{
			using (Transaction transaction = new Transaction(document, "Sinh Mo Hinh ModelEtabs trong Revit"))
			{
				transaction.Start();
				ICollection<ElementId> collection = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElementIds();
				if (collection.Count > 0)
				{
					try
					{
						document.Delete(collection);
					}
					catch
					{
					}
				}
				ICollection<ElementId> collection2 = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElementIds();
				if (collection2.Count > 0)
				{
					try
					{
						document.Delete(collection2);
					}
					catch
					{
					}
				}
				ICollection<ElementId> collection3 = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().ToElementIds();
				if (collection3.Count > 0)
				{
					try
					{
						document.Delete(collection3);
					}
					catch
					{
					}
				}
				ICollection<ElementId> collection4 = new FilteredElementCollector(document).OfClass(typeof(Grid)).WhereElementIsNotElementType().ToElementIds();
				if (collection4.Count > 0)
				{
					try
					{
						document.Delete(collection4);
					}
					catch
					{
					}
				}
				List<Level> source = new FilteredElementCollector(document).OfClass(typeof(Level)).Cast<Level>().ToList();
				Dictionary<string, Level> dictionary = new Dictionary<string, Level>(StringComparer.OrdinalIgnoreCase);
				if (ModelToBuild.Stories != null && ModelToBuild.Stories.Count > 0)
				{
					foreach (StoryLevelData story in ModelToBuild.Stories)
					{
						double elevation = story.Elevation / 0.3048;
						Level level = Level.Create(document, elevation);
						try
						{
							level.Name = story.Name;
						}
						catch
						{
						}
						dictionary[story.Name] = level;
						num2++;
					}
					List<ElementId> list = source.Select((Level l) => l.Id).ToList();
					if (list.Count > 0)
					{
						try
						{
							document.Delete(list);
						}
						catch
						{
						}
					}
				}
				Level level2 = dictionary.Values.FirstOrDefault();
				double num7 = ((ModelToBuild.XGrids != null && ModelToBuild.XGrids.Count > 0) ? (ModelToBuild.XGrids.Min((GridAxisData g) => g.Position) - 2.0) : (-2.0));
				double num8 = ((ModelToBuild.XGrids == null || ModelToBuild.XGrids.Count <= 0) ? 20.0 : (ModelToBuild.XGrids.Max((GridAxisData g) => g.Position) + 2.0));
				double num9 = ((ModelToBuild.YGrids == null || ModelToBuild.YGrids.Count <= 0) ? (-2.0) : (ModelToBuild.YGrids.Min((GridAxisData g) => g.Position) - 2.0));
				double num10 = ((ModelToBuild.YGrids == null || ModelToBuild.YGrids.Count <= 0) ? 20.0 : (ModelToBuild.YGrids.Max((GridAxisData g) => g.Position) + 2.0));
				if (ModelToBuild.XGrids != null)
				{
					foreach (GridAxisData xGrid in ModelToBuild.XGrids)
					{
						Line line = Line.CreateBound(new XYZ(xGrid.Position / 0.3048, num9 / 0.3048, 0.0), new XYZ(xGrid.Position / 0.3048, num10 / 0.3048, 0.0));
						try
						{
							Grid.Create(document, line).Name = xGrid.Name;
							num++;
						}
						catch
						{
						}
					}
				}
				if (ModelToBuild.YGrids != null)
				{
					foreach (GridAxisData yGrid in ModelToBuild.YGrids)
					{
						Line line2 = Line.CreateBound(new XYZ(num7 / 0.3048, yGrid.Position / 0.3048, 0.0), new XYZ(num8 / 0.3048, yGrid.Position / 0.3048, 0.0));
						try
						{
							Grid.Create(document, line2).Name = yGrid.Name;
							num++;
						}
						catch
						{
						}
					}
				}
				new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_StructuralColumns).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>()
					.ToList();
				if (ModelToBuild.Columns != null && ModelToBuild.Columns.Count > 0)
				{
					foreach (ColumnMember3D column in ModelToBuild.Columns)
					{
						Level level3 = PMhmOqFqoEf(document, dictionary, column.BottomPoint.Z) ?? level2;
						Level level4 = PMhmOqFqoEf(document, dictionary, column.TopPoint.Z);
						if (level4 == null || level4.Id == level3.Id)
						{
							List<Level> list2 = dictionary.Values.OrderBy((Level l) => l.Elevation).ToList();
							int num11 = list2.IndexOf(level3);
							if (num11 >= 0 && num11 < list2.Count - 1)
							{
								level4 = list2[num11 + 1];
							}
						}
						XYZ xYZ = new XYZ(column.BottomPoint.X / 0.3048, column.BottomPoint.Y / 0.3048, level3.Elevation);
						FamilySymbol familySymbol = R4rmO5Sibfj(document, SelectedColumnFamily, column.B, column.H);
						if (familySymbol == null)
						{
							continue;
						}
						try
						{
							FamilyInstance familyInstance = document.Create.NewFamilyInstance(xYZ, familySymbol, level3, StructuralType.Column);
							if (familyInstance == null)
							{
								continue;
							}
							if (level4 != null && level4.Id != level3.Id)
							{
								Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM);
								if (parameter != null && !parameter.IsReadOnly)
								{
									parameter.Set(level4.Id);
								}
								Parameter parameter2 = ((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM);
								if (parameter2 != null && !parameter2.IsReadOnly)
								{
									parameter2.Set(0.0);
								}
								Parameter parameter3 = ((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM);
								if (parameter3 != null && !parameter3.IsReadOnly)
								{
									parameter3.Set(0.0);
								}
							}
							if (!(Math.Abs(column.Rotation) <= 0.01))
							{
								Line axis = Line.CreateBound(xYZ, xYZ + XYZ.BasisZ);
								ElementTransformUtils.RotateElement(document, familyInstance.Id, axis, column.Rotation * Math.PI / 180.0);
							}
							num3++;
						}
						catch
						{
						}
					}
				}
				if (ModelToBuild.Beams != null && ModelToBuild.Beams.Count > 0)
				{
					foreach (BeamMember3D beam in ModelToBuild.Beams)
					{
						Level value = null;
						if (!string.IsNullOrEmpty(beam.StoryName))
						{
							dictionary.TryGetValue(beam.StoryName, out value);
						}
						if (value == null)
						{
							value = PMhmOqFqoEf(document, dictionary, beam.StartPoint.Z) ?? level2;
						}
						XYZ xYZ2 = new XYZ(beam.StartPoint.X / 0.3048, beam.StartPoint.Y / 0.3048, value.Elevation);
						XYZ xYZ3 = new XYZ(beam.EndPoint.X / 0.3048, beam.EndPoint.Y / 0.3048, value.Elevation);
						if (!(xYZ2.DistanceTo(xYZ3) > 0.05))
						{
							continue;
						}
						FamilySymbol familySymbol2 = F0YmOuiZXkv(document, SelectedBeamFamily, beam.B, beam.H);
						if (familySymbol2 != null)
						{
							try
							{
								Line curve = Line.CreateBound(xYZ2, xYZ3);
								document.Create.NewFamilyInstance(curve, familySymbol2, value, StructuralType.Beam);
								num4++;
							}
							catch
							{
							}
						}
					}
				}
				if (ModelToBuild.Slabs != null && ModelToBuild.Slabs.Count > 0)
				{
					foreach (SlabPanel3D slab in ModelToBuild.Slabs)
					{
						if (slab.BoundaryPoints == null || slab.BoundaryPoints.Count < 3)
						{
							continue;
						}
						Level value2 = null;
						if (!string.IsNullOrEmpty(slab.StoryName))
						{
							dictionary.TryGetValue(slab.StoryName, out value2);
						}
						if (value2 == null)
						{
							value2 = PMhmOqFqoEf(document, dictionary, slab.BoundaryPoints[0].Z) ?? level2;
						}
						FloorType floorType = qhlmO1A9pYI(document, SelectedFloorType, slab.Thickness);
						if (floorType == null)
						{
							continue;
						}
						CurveLoop curveLoop = new CurveLoop();
						bool flag = true;
						for (int num12 = 0; num12 < slab.BoundaryPoints.Count; num12++)
						{
							Point3DData point3DData = slab.BoundaryPoints[num12];
							Point3DData point3DData2 = slab.BoundaryPoints[(num12 + 1) % slab.BoundaryPoints.Count];
							XYZ xYZ4 = new XYZ(point3DData.X / 0.3048, point3DData.Y / 0.3048, value2.Elevation);
							XYZ xYZ5 = new XYZ(point3DData2.X / 0.3048, point3DData2.Y / 0.3048, value2.Elevation);
							if (xYZ4.DistanceTo(xYZ5) <= 0.01)
							{
								flag = false;
								break;
							}
							curveLoop.Append(Line.CreateBound(xYZ4, xYZ5));
						}
						if (flag && !curveLoop.IsOpen())
						{
							try
							{
								Floor.Create(document, new List<CurveLoop> { curveLoop }, floorType.Id, value2.Id);
								num5++;
							}
							catch
							{
							}
						}
					}
				}
				num6 = 0;
				if (ModelToBuild.Openings != null && ModelToBuild.Openings.Count > 0)
				{
					List<Floor> list3 = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().Cast<Floor>()
						.ToList();
					foreach (OpeningPanel3D opening in ModelToBuild.Openings)
					{
						if (opening.BoundaryPoints == null || opening.BoundaryPoints.Count < 3)
						{
							continue;
						}
						Level zkbvEbuJKZR = null;
						if (!string.IsNullOrEmpty(opening.StoryName))
						{
							dictionary.TryGetValue(opening.StoryName, out zkbvEbuJKZR);
						}
						if (zkbvEbuJKZR == null)
						{
							zkbvEbuJKZR = PMhmOqFqoEf(document, dictionary, opening.BoundaryPoints[0].Z) ?? level2;
						}
						Floor floor = list3.FirstOrDefault((Floor f) => f.LevelId == zkbvEbuJKZR.Id);
						if (floor == null && list3.Count > 0)
						{
							floor = list3.First();
						}
						if (floor == null)
						{
							continue;
						}
						CurveArray curveArray = new CurveArray();
						bool flag2 = true;
						for (int num13 = 0; num13 < opening.BoundaryPoints.Count; num13++)
						{
							Point3DData point3DData3 = opening.BoundaryPoints[num13];
							Point3DData point3DData4 = opening.BoundaryPoints[(num13 + 1) % opening.BoundaryPoints.Count];
							XYZ xYZ6 = new XYZ(point3DData3.X / 0.3048, point3DData3.Y / 0.3048, zkbvEbuJKZR.Elevation);
							XYZ xYZ7 = new XYZ(point3DData4.X / 0.3048, point3DData4.Y / 0.3048, zkbvEbuJKZR.Elevation);
							if (xYZ6.DistanceTo(xYZ7) <= 0.01)
							{
								flag2 = false;
								break;
							}
							curveArray.Append(Line.CreateBound(xYZ6, xYZ7));
						}
						if (flag2)
						{
							try
							{
								document.Create.NewOpening(floor, curveArray, bPerpendicularFace: true);
								num6++;
							}
							catch
							{
							}
						}
					}
				}
				transaction.Commit();
			}
			TaskDialog.Show("Sinh Mô Hình Revit", $"Đã xóa mô hình cũ và dựng lại thành công!\n• {num2} Tầng Cao Độ mới\n• {num} Lưới Trục mới\n• {num3} Cột Bê Tông cốt thép mới\n• {num4} Dầm Bê Tông cốt thép mới\n• {num5} Sàn Bê Tông mới\n• {num6} Lỗ Mở Sàn mới");
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi Sinh Mô Hình Revit", ex.Message);
		}
	}

	private FamilySymbol R4rmO5Sibfj(Document document_0, string string_3, double double_0, double double_1)
	{
		List<FamilySymbol> list = (from FamilySymbol s in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).OfClass(typeof(FamilySymbol))
			where string.Equals(s.FamilyName, string_3, StringComparison.OrdinalIgnoreCase)
			select s).ToList();
		if (list.Count == 0)
		{
			list = (from FamilySymbol s in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).OfClass(typeof(FamilySymbol))
				where s.FamilyName.IndexOf("concrete", StringComparison.OrdinalIgnoreCase) >= 0 || s.FamilyName.IndexOf("rectangular", StringComparison.OrdinalIgnoreCase) >= 0
				select s).ToList();
		}
		if (list.Count == 0)
		{
			return null;
		}
		foreach (FamilySymbol item in list)
		{
			double num = sXlmO7hdiXP(item, "b", "Width");
			double num2 = sXlmO7hdiXP(item, "h", "Height");
			if (Math.Abs(num - double_0) < 2.0 && !(Math.Abs(num2 - double_1) >= 2.0))
			{
				return item;
			}
		}
		FamilySymbol familySymbol = list.First();
		string name = $"C{double_0}x{double_1}";
		if (familySymbol.Duplicate(name) is FamilySymbol familySymbol2)
		{
			If5mOOdqggj(familySymbol2, double_0, "b", "Width");
			If5mOOdqggj(familySymbol2, double_1, "h", "Height");
			if (!familySymbol2.IsActive)
			{
				familySymbol2.Activate();
			}
			return familySymbol2;
		}
		return familySymbol;
	}

	private FamilySymbol F0YmOuiZXkv(Document document_0, string string_3, double double_0, double double_1)
	{
		List<FamilySymbol> list = (from FamilySymbol s in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilySymbol))
			where string.Equals(s.FamilyName, string_3, StringComparison.OrdinalIgnoreCase)
			select s).ToList();
		if (list.Count == 0)
		{
			list = (from FamilySymbol s in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilySymbol))
				where s.FamilyName.IndexOf("concrete", StringComparison.OrdinalIgnoreCase) >= 0 || s.FamilyName.IndexOf("rectangular", StringComparison.OrdinalIgnoreCase) >= 0
				select s).ToList();
		}
		if (list.Count == 0)
		{
			return null;
		}
		foreach (FamilySymbol item in list)
		{
			double num = sXlmO7hdiXP(item, "b", "Width");
			double num2 = sXlmO7hdiXP(item, "h", "Height");
			if (Math.Abs(num - double_0) < 2.0 && !(Math.Abs(num2 - double_1) >= 2.0))
			{
				return item;
			}
		}
		FamilySymbol familySymbol = list.First();
		string name = $"D{double_0}x{double_1}";
		if (!(familySymbol.Duplicate(name) is FamilySymbol familySymbol2))
		{
			return familySymbol;
		}
		If5mOOdqggj(familySymbol2, double_0, "b", "Width");
		If5mOOdqggj(familySymbol2, double_1, "h", "Height");
		if (!familySymbol2.IsActive)
		{
			familySymbol2.Activate();
		}
		return familySymbol2;
	}

	private FloorType qhlmO1A9pYI(Document document_0, string string_3, double double_0)
	{
		List<FloorType> list = new FilteredElementCollector(document_0).OfClass(typeof(FloorType)).Cast<FloorType>().ToList();
		FloorType floorType = list.FirstOrDefault((FloorType t) => string.Equals(t.Name, string_3, StringComparison.OrdinalIgnoreCase));
		if (floorType != null)
		{
			return floorType;
		}
		foreach (FloorType item in list)
		{
			CompoundStructure compoundStructure = item.GetCompoundStructure();
			if (compoundStructure != null && !(Math.Abs(compoundStructure.GetWidth() * 304.8 - double_0) >= 5.0))
			{
				return item;
			}
		}
		return list.FirstOrDefault() ?? list.First();
	}

	private double sXlmO7hdiXP(FamilySymbol familySymbol_0, params string[] paramNames)
	{
		foreach (string name in paramNames)
		{
			Parameter parameter = familySymbol_0.LookupParameter(name);
			if (parameter != null)
			{
				return parameter.AsDouble() * 304.8;
			}
		}
		return 0.0;
	}

	private void If5mOOdqggj(FamilySymbol familySymbol_0, double double_0, params string[] paramNames)
	{
		foreach (string name in paramNames)
		{
			Parameter parameter = familySymbol_0.LookupParameter(name);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(double_0 / 304.8);
				break;
			}
		}
	}

	private Level PMhmOqFqoEf(Document document_0, Dictionary<string, Level> dictionary_0, double double_0)
	{
		double PAQvEr4oL6B = double_0 / 0.3048;
		foreach (Level value in dictionary_0.Values)
		{
			if (!(Math.Abs(value.Elevation - PAQvEr4oL6B) >= 0.1))
			{
				return value;
			}
		}
		return new FilteredElementCollector(document_0).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault((Level l) => Math.Abs(l.Elevation - PAQvEr4oL6B) < 0.1);
	}

	public string GetName()
	{
		return "ModelEtabsHandler_RevitBuilder";
	}

	internal static bool WbELQi6hGxb06F4IBKiT()
	{
		return vMLbjw6hBTMiO6S9C3o6 == null;
	}
}
