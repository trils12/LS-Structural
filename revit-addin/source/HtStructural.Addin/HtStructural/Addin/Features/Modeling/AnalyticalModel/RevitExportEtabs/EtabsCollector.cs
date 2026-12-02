#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

using Parameter = Autodesk.Revit.DB.Parameter;

public class EtabsCollector
{
	private readonly Document GIijJBMIjdQ;

	private AnalyticalToPhysicalAssociationManager umhjJGxxbVy;

	private double GOrjJh2Ei17;

	private double qdajJwwyT9I;

	private double HaOjJQ30S8C;

	private double YcZjJ62h8ny;

	private double awwjJrf4ZWk;

	private double od0jJXuWhkQ;

	private double b34jJ0fCKuu;

	private bool fK6jJ2YqBLO;

	private double xYKjJfllt2F;

	internal static object eyilkP6f6cjwrNTpxmBI;

	public EtabsCollector(Document document_1)
	{
		GIijJBMIjdQ = document_1 ?? throw new ArgumentNullException("doc");
		xYKjJfllt2F = S1KjRkS2ZMK();
	}

	private double S1KjRkS2ZMK()
	{
		double num = ProjectElevationHelper.Oq0nth7DVaj(GIijJBMIjdQ);
		Trace.WriteLine($"[ComputeZOffset] Project Base Point Position.Z = {num:F4} ft ({num * 0.3048:F4} m)");
		return num;
	}

	public void MPAjRA4o8GI(double double_8, double double_9)
	{
		GOrjJh2Ei17 = double_8;
		qdajJwwyT9I = double_9;
		HaOjJQ30S8C = 0.0;
		fK6jJ2YqBLO = false;
	}

	public void S9cjRF0uW8l(double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, double double_14 = 0.0, bool bool_1 = false)
	{
		GOrjJh2Ei17 = double_8;
		qdajJwwyT9I = double_9;
		HaOjJQ30S8C = double_10;
		YcZjJ62h8ny = double_11;
		awwjJrf4ZWk = double_12;
		od0jJXuWhkQ = double_13;
		b34jJ0fCKuu = double_14;
		fK6jJ2YqBLO = bool_1;
	}

	public void Kv3jRYRFSs5(double double_8, double double_9, double double_10, out double double_11, out double double_12, out double double_13)
	{
		if (fK6jJ2YqBLO)
		{
			double num = (double_8 - GOrjJh2Ei17) * 0.3048;
			double num2 = (double_9 - qdajJwwyT9I) * 0.3048;
			double num3 = (double_10 - HaOjJQ30S8C) * 0.3048;
			if (!(Math.Abs(b34jJ0fCKuu) <= 0.001))
			{
				double num4 = b34jJ0fCKuu * Math.PI / 180.0;
				double num5 = Math.Cos(num4);
				double num6 = Math.Sin(num4);
				double num7 = num * num5 - num2 * num6;
				double num8 = num * num6 + num2 * num5;
				num = num7;
				num2 = num8;
			}
			double_11 = Math.Round(num + YcZjJ62h8ny, 4);
			double_12 = Math.Round(num2 + awwjJrf4ZWk, 4);
			double_13 = Math.Round(num3 + od0jJXuWhkQ, 4);
		}
		else
		{
			double_11 = Math.Round((double_8 - GOrjJh2Ei17) * 0.3048, 4);
			double_12 = Math.Round((double_9 - qdajJwwyT9I) * 0.3048, 4);
			double_13 = Math.Round((double_10 - xYKjJfllt2F) * 0.3048, 4);
		}
	}

	public double iyfjRd7tIc3(double double_8)
	{
		Kv3jRYRFSs5(GOrjJh2Ei17, qdajJwwyT9I, double_8, out var _, out var _, out var double_11);
		return double_11;
	}

	public EtabsExportData hBAjRpcMReJ(ICollection<ElementId> icollection_0 = null)
	{
		xYKjJfllt2F = S1KjRkS2ZMK();
		EtabsExportData etabsExportData = new EtabsExportData();
		umhjJGxxbVy = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(GIijJBMIjdQ);
		etabsExportData.Grids = p5ojRtbxGGe();
		etabsExportData.Stories = uNWjRzQe7Ih();
		etabsExportData.Frames = OnbjJV0iiQ3(icollection_0);
		etabsExportData.Areas = PfJjJnmEVdQ(icollection_0);
		etabsExportData.FrameSections = rJgjJsBD3SX(etabsExportData.Frames);
		etabsExportData.AreaSections = nVSjJHoqpAN(etabsExportData.Areas);
		HashSet<string> hashSet = new HashSet<string>();
		foreach (EtabsSectionInfo frameSection in etabsExportData.FrameSections)
		{
			if (!string.IsNullOrEmpty(frameSection.MaterialName))
			{
				hashSet.Add(frameSection.MaterialName);
			}
		}
		foreach (EtabsAreaSectionInfo areaSection in etabsExportData.AreaSections)
		{
			if (!string.IsNullOrEmpty(areaSection.MaterialName))
			{
				hashSet.Add(areaSection.MaterialName);
			}
		}
		etabsExportData.Materials = CsYjJUURysW(hashSet);
		etabsExportData.LoadCases = PbbjJleWJJ5();
		etabsExportData.LoadCombos = E5ljJM6LZcu();
		etabsExportData.LoadAssignments = UILjJRM1EZ6(etabsExportData, icollection_0);
		return etabsExportData;
	}

	private List<EtabsGridInfo> p5ojRtbxGGe()
	{
		List<EtabsGridInfo> list = new List<EtabsGridInfo>();
		foreach (Grid item in (from Grid g in new FilteredElementCollector(GIijJBMIjdQ).OfClass(typeof(Grid))
			where g.Curve is Line
			orderby g.Name
			select g).ToList())
		{
			Line line = item.Curve as Line;
			if (!(line == null))
			{
				XYZ direction = line.Direction;
				string direction2;
				double value;
				if (Math.Abs(direction.X) >= Math.Abs(direction.Y))
				{
					direction2 = "Y";
					value = (line.GetEndPoint(0).Y - qdajJwwyT9I) * 0.3048;
				}
				else
				{
					direction2 = "X";
					value = (line.GetEndPoint(0).X - GOrjJh2Ei17) * 0.3048;
				}
				list.Add(new EtabsGridInfo
				{
					Name = item.Name,
					Direction = direction2,
					Coordinate = Math.Round(value, 4)
				});
			}
		}
		return list;
	}

	private List<EtabsStoryInfo> uNWjRzQe7Ih()
	{
		List<EtabsStoryInfo> list = new List<EtabsStoryInfo>();
		List<Level> list2 = (from Level l in new FilteredElementCollector(GIijJBMIjdQ).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		for (int num = 0; num < list2.Count; num++)
		{
			Level level = list2[num];
			double num2 = ProjectElevationHelper.CU0ntw6GlkH(level);
			double value = iyfjRd7tIc3(num2);
			double value2 = 0.0;
			Trace.WriteLine($"[CollectStories] {level.Name}: Elevation={level.Elevation * 0.3048:F4}m, ProjectElevation={num2 * 0.3048:F4}m, PBP.Z={xYKjJfllt2F * 0.3048:F4}m -> ETABS={value:F4}m");
			if (num > 0)
			{
				value2 = (level.Elevation - list2[num - 1].Elevation) * 0.3048;
			}
			list.Add(new EtabsStoryInfo
			{
				Name = level.Name,
				Elevation = Math.Round(value, 4),
				Height = Math.Round(value2, 4),
				IsBase = (num == 0)
			});
		}
		return list;
	}

	private List<EtabsFrameInfo> OnbjJV0iiQ3(ICollection<ElementId> icollection_0 = null)
	{
		List<EtabsFrameInfo> list = new List<EtabsFrameInfo>();
		int num = 1;
		foreach (AnalyticalMember item in new FilteredElementCollector(GIijJBMIjdQ).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>().ToList())
		{
			try
			{
				if (icollection_0 == null || icollection_0.Count <= 0)
				{
					goto IL_0046;
				}
				bool flag;
				if (!(flag = icollection_0.Contains(item.Id)))
				{
					Element element = nfrjJ9XTZOP(item.Id);
					if (element == null || !icollection_0.Contains(element.Id))
					{
						Curve curve = item.GetCurve();
						if (curve != null)
						{
							XYZ xyz_ = curve.Evaluate(0.5, normalized: true);
							Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.ANALYTICAL_ELEMENT_STRUCTURAL_ROLE);
							BuiltInCategory builtInCategory_ = ((parameter == null || parameter.AsInteger() != 1) ? BuiltInCategory.OST_StructuralFraming : BuiltInCategory.OST_StructuralColumns);
							element = raxjJ3bBc86(xyz_, builtInCategory_);
							if (element != null && icollection_0.Contains(element.Id))
							{
								flag = true;
							}
						}
					}
					else
					{
						flag = true;
					}
				}
				if (flag)
				{
					goto IL_0046;
				}
				continue;
				IL_0046:
				Curve curve2 = item.GetCurve();
				if (curve2 == null)
				{
					continue;
				}
				string text = "Beam";
				Parameter parameter2 = ((Element)item).get_Parameter(BuiltInParameter.ANALYTICAL_ELEMENT_STRUCTURAL_ROLE);
				if (parameter2 != null && parameter2.AsInteger() == 1)
				{
					text = "Column";
				}
				string text2 = "Default";
				int revitId = KFwjJcfje6t(item.Id);
				foreach (Parameter parameter3 in item.Parameters)
				{
					if (parameter3.Definition.Name == "Section Type" && parameter3.StorageType == StorageType.ElementId)
					{
						ElementId elementId = parameter3.AsElementId();
						if (elementId != ElementId.InvalidElementId && GIijJBMIjdQ.GetElement(elementId) is FamilySymbol familySymbol)
						{
							text2 = familySymbol.Name;
						}
						break;
					}
				}
				if (text2 == "Default")
				{
					Element element2 = nfrjJ9XTZOP(item.Id);
					if (element2 == null)
					{
						XYZ xyz_2 = curve2.Evaluate(0.5, normalized: true);
						BuiltInCategory builtInCategory_2 = ((!(text == "Column")) ? BuiltInCategory.OST_StructuralFraming : BuiltInCategory.OST_StructuralColumns);
						element2 = raxjJ3bBc86(xyz_2, builtInCategory_2);
					}
					if (element2 != null)
					{
						ElementId typeId = element2.GetTypeId();
						if (typeId != ElementId.InvalidElementId && GIijJBMIjdQ.GetElement(typeId) is FamilySymbol familySymbol2)
						{
							text2 = familySymbol2.Name;
						}
					}
				}
				if (!(text2 == "Default"))
				{
					string text3 = ((!(text == "Column")) ? "D" : "C");
					if (!text2.StartsWith(text3))
					{
						text2 = text3 + text2;
					}
				}
				else
				{
					text2 = "None";
				}
				double num2 = 0.0;
				try
				{
					double crossSectionRotation = item.CrossSectionRotation;
					if (Math.Abs(crossSectionRotation) > 0.001)
					{
						num2 = Math.Round(crossSectionRotation * 180.0 / Math.PI, 2);
					}
				}
				catch
				{
				}
				double num3 = num2;
				if (fK6jJ2YqBLO && Math.Abs(b34jJ0fCKuu) > 0.001)
				{
					for (num3 = Math.Round(num2 + b34jJ0fCKuu, 2); num3 > 180.0; num3 -= 360.0)
					{
					}
					for (; num3 <= -180.0; num3 += 360.0)
					{
					}
				}
				if (!(curve2 is Line))
				{
					IList<XYZ> list2 = curve2.Tessellate();
					if (list2 != null && list2.Count >= 2)
					{
						for (int i = 0; i < list2.Count - 1; i++)
						{
							XYZ xYZ = list2[i];
							XYZ xYZ2 = list2[i + 1];
							Kv3jRYRFSs5(xYZ.X, xYZ.Y, xYZ.Z, out var double_, out var double_2, out var double_3);
							Kv3jRYRFSs5(xYZ2.X, xYZ2.Y, xYZ2.Z, out var double_4, out var double_5, out var double_6);
							XbOjJZImbkK(ref double_, ref double_2, ref double_3, ref double_4, ref double_5, ref double_6);
							list.Add(new EtabsFrameInfo
							{
								Name = $"F{num++}",
								FrameType = text,
								SectionName = text2,
								X1 = double_,
								Y1 = double_2,
								Z1 = double_3,
								X2 = double_4,
								Y2 = double_5,
								Z2 = double_6,
								RevitId = revitId,
								Rotation = num3
							});
						}
					}
				}
				else
				{
					XYZ endPoint = curve2.GetEndPoint(0);
					XYZ endPoint2 = curve2.GetEndPoint(1);
					Kv3jRYRFSs5(endPoint.X, endPoint.Y, endPoint.Z, out var double_7, out var double_8, out var double_9);
					Kv3jRYRFSs5(endPoint2.X, endPoint2.Y, endPoint2.Z, out var double_10, out var double_11, out var double_12);
					XbOjJZImbkK(ref double_7, ref double_8, ref double_9, ref double_10, ref double_11, ref double_12);
					list.Add(new EtabsFrameInfo
					{
						Name = $"F{num++}",
						FrameType = text,
						SectionName = text2,
						X1 = double_7,
						Y1 = double_8,
						Z1 = double_9,
						X2 = double_10,
						Y2 = double_11,
						Z2 = double_12,
						RevitId = revitId,
						Rotation = num3
					});
				}
			}
			catch (Exception ex)
			{
				Trace.WriteLine($"[EtabsCollector] Frame {item.Id}: {ex.Message}");
			}
		}
		return list;
	}

	private List<EtabsAreaInfo> PfJjJnmEVdQ(ICollection<ElementId> icollection_0 = null)
	{
		List<EtabsAreaInfo> list = new List<EtabsAreaInfo>();
		int num = 1;
		foreach (AnalyticalPanel item in new FilteredElementCollector(GIijJBMIjdQ).OfClass(typeof(AnalyticalPanel)).Cast<AnalyticalPanel>().ToList())
		{
			try
			{
				if (icollection_0 == null || icollection_0.Count <= 0)
				{
					goto IL_0046;
				}
				bool flag;
				if (!(flag = icollection_0.Contains(item.Id)))
				{
					Element element = nfrjJ9XTZOP(item.Id);
					if (element == null || !icollection_0.Contains(element.Id))
					{
						CurveLoop outerContour = item.GetOuterContour();
						if (outerContour != null)
						{
							double num2 = 0.0;
							double num3 = 0.0;
							double num4 = 0.0;
							int num5 = 0;
							foreach (Curve item2 in outerContour)
							{
								XYZ endPoint = item2.GetEndPoint(0);
								num2 += endPoint.X;
								num3 += endPoint.Y;
								num4 += endPoint.Z;
								num5++;
							}
							if (num5 > 0)
							{
								XYZ xyz_ = new XYZ(num2 / (double)num5, num3 / (double)num5, num4 / (double)num5);
								element = raxjJ3bBc86(xyz_, BuiltInCategory.OST_Floors) ?? raxjJ3bBc86(xyz_, BuiltInCategory.OST_Walls) ?? raxjJ3bBc86(xyz_, BuiltInCategory.OST_StructuralFoundation);
								if (element != null && icollection_0.Contains(element.Id))
								{
									flag = true;
								}
							}
						}
					}
					else
					{
						flag = true;
					}
				}
				if (flag)
				{
					goto IL_0046;
				}
				continue;
				IL_0046:
				CurveLoop outerContour2 = item.GetOuterContour();
				if (outerContour2 == null)
				{
					continue;
				}
				List<XYZ> list2 = new List<XYZ>();
				foreach (Curve item3 in outerContour2)
				{
					if (!(item3 is Line))
					{
						IList<XYZ> list3 = item3.Tessellate();
						if (list3 == null || list3.Count <= 0)
						{
							list2.Add(item3.GetEndPoint(0));
							continue;
						}
						for (int i = 0; i < list3.Count - 1; i++)
						{
							list2.Add(list3[i]);
						}
					}
					else
					{
						list2.Add(item3.GetEndPoint(0));
					}
				}
				if (list2.Count < 3)
				{
					continue;
				}
				string text = "Floor";
				string text2 = "Default";
				int revitId = KFwjJcfje6t(item.Id);
				Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.ANALYTICAL_ELEMENT_STRUCTURAL_ROLE);
				if (parameter != null)
				{
					int num6 = parameter.AsInteger();
					if (num6 == 2)
					{
						text = "Wall";
					}
					else
					{
						text = ((num6 == 3) ? "Foundation" : "Floor");
					}
				}
				double num7 = 0.0;
				double num8 = 0.0;
				try
				{
					num8 = item.Thickness;
				}
				catch
				{
				}
				if (!(num8 > 0.0))
				{
					Parameter parameter2 = ((Element)item).get_Parameter(BuiltInParameter.ANALYTICAL_PANEL_THICKNESS);
					if (parameter2 == null || !parameter2.HasValue)
					{
						foreach (Parameter parameter3 in item.Parameters)
						{
							if ((parameter3.Definition.Name == "Thickness" || parameter3.Definition.Name == "Độ dày" || parameter3.Definition.Name == "Chiều dày") && parameter3.HasValue)
							{
								double num9 = parameter3.AsDouble();
								num8 = ((!(num9 >= 10.0)) ? num9 : (num9 / 304.8));
								break;
							}
						}
					}
					else
					{
						num8 = parameter2.AsDouble();
					}
				}
				if (!(num8 <= 0.0))
				{
					num7 = Math.Round(num8 * 304.8, 0);
				}
				string analyticalMaterialName = kUUjJjfJf2b(item);
				if (num7 <= 0.0)
				{
					text2 = item.Name;
					if (string.IsNullOrEmpty(text2) || text2 == "Analytical Panel" || text2 == "Bảng Phân tích")
					{
						text2 = "Default";
					}
				}
				else
				{
					string value = "S";
					if (!(text == "Wall"))
					{
						if (text == "Foundation")
						{
							value = "F";
						}
					}
					else
					{
						value = "W";
					}
					text2 = $"{value}-{num7:0}";
				}
				Element element2 = nfrjJ9XTZOP(item.Id);
				if (element2 == null && list2.Count > 0)
				{
					double num10 = 0.0;
					double num11 = 0.0;
					double num12 = 0.0;
					foreach (XYZ item4 in list2)
					{
						num10 += item4.X;
						num11 += item4.Y;
						num12 += item4.Z;
					}
					XYZ xyz_2 = new XYZ(num10 / (double)list2.Count, num11 / (double)list2.Count, num12 / (double)list2.Count);
					element2 = raxjJ3bBc86(xyz_2, BuiltInCategory.OST_Floors);
					if (element2 == null)
					{
						element2 = raxjJ3bBc86(xyz_2, BuiltInCategory.OST_Walls);
					}
					if (element2 == null)
					{
						element2 = raxjJ3bBc86(xyz_2, BuiltInCategory.OST_StructuralFoundation);
					}
				}
				if (element2 != null)
				{
					ElementId elementId = element2.Category?.Id;
					if (elementId != null)
					{
						BuiltInCategory builtInCategory = (BuiltInCategory)KFwjJcfje6t(elementId);
						if (builtInCategory != BuiltInCategory.OST_Walls)
						{
							if (builtInCategory == BuiltInCategory.OST_StructuralFoundation)
							{
								text = "Foundation";
							}
						}
						else
						{
							text = "Wall";
						}
					}
					ElementId typeId = element2.GetTypeId();
					if (typeId != ElementId.InvalidElementId)
					{
						Element element3 = GIijJBMIjdQ.GetElement(typeId);
						if (element3 != null)
						{
							text2 = element3.Name;
						}
					}
				}
				int count = list2.Count;
				double[] array = new double[count];
				double[] array2 = new double[count];
				double[] array3 = new double[count];
				for (int j = 0; j < count; j++)
				{
					Kv3jRYRFSs5(list2[j].X, list2[j].Y, list2[j].Z, out var double_, out var double_2, out var double_3);
					array[j] = double_;
					array2[j] = double_2;
					array3[j] = double_3;
				}
				list.Add(new EtabsAreaInfo
				{
					Name = $"A{num++}",
					AreaType = text,
					SectionName = text2,
					NumPoints = count,
					X = array,
					Y = array2,
					Z = array3,
					RevitId = revitId,
					AnalyticalThicknessFt = num8,
					AnalyticalMaterialName = analyticalMaterialName
				});
			}
			catch (Exception ex)
			{
				Trace.WriteLine($"[EtabsCollector] Area {item.Id}: {ex.Message}");
			}
		}
		return list;
	}

	private List<EtabsSectionInfo> rJgjJsBD3SX(List<EtabsFrameInfo> list_0)
	{
		List<EtabsSectionInfo> list = new List<EtabsSectionInfo>();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (string lYKBN7GGOUB in (from f in list_0
			select f.SectionName into n
			where !string.IsNullOrEmpty(n) && !string.Equals(n, "Default", StringComparison.OrdinalIgnoreCase) && !string.Equals(n, "None", StringComparison.OrdinalIgnoreCase)
			select n).Distinct().ToList())
		{
			if (hashSet.Contains(lYKBN7GGOUB))
			{
				continue;
			}
			hashSet.Add(lYKBN7GGOUB);
			EtabsFrameInfo etabsFrameInfo = list_0.FirstOrDefault((EtabsFrameInfo f) => f.SectionName == lYKBN7GGOUB);
			if (etabsFrameInfo == null)
			{
				continue;
			}
			FamilySymbol familySymbol = null;
			string materialName = "C30";
			Element element = jk6jJxw4gwT(etabsFrameInfo.RevitId);
			if (element != null)
			{
				if (!(element is AnalyticalMember analyticalMember))
				{
					ElementId typeId = element.GetTypeId();
					if (typeId != ElementId.InvalidElementId)
					{
						familySymbol = GIijJBMIjdQ.GetElement(typeId) as FamilySymbol;
					}
					materialName = kUUjJjfJf2b(element);
				}
				else
				{
					foreach (Parameter parameter4 in analyticalMember.Parameters)
					{
						if (parameter4.Definition.Name == "Section Type" && parameter4.StorageType == StorageType.ElementId)
						{
							ElementId elementId = parameter4.AsElementId();
							if (elementId != ElementId.InvalidElementId)
							{
								familySymbol = GIijJBMIjdQ.GetElement(elementId) as FamilySymbol;
							}
							break;
						}
					}
					materialName = kUUjJjfJf2b(analyticalMember);
				}
			}
			double double_ = 0.0;
			double double_2 = 0.0;
			double double_3 = 0.0;
			string text = "Rectangular";
			if (familySymbol != null)
			{
				double num = B18jJmS7xVe(familySymbol, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
				double num2 = B18jJmS7xVe(familySymbol, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
				double num3 = B18jJmS7xVe(familySymbol, BuiltInParameter.STRUCTURAL_SECTION_COMMON_DIAMETER);
				if (!(num > 0.0))
				{
					num = B18jJmS7xVe(familySymbol, BuiltInParameter.FAMILY_WIDTH_PARAM);
				}
				if (!(num2 > 0.0))
				{
					num2 = B18jJmS7xVe(familySymbol, BuiltInParameter.FAMILY_HEIGHT_PARAM);
				}
				if (!(num > 0.0))
				{
					Parameter parameter2 = familySymbol.LookupParameter("b");
					if (parameter2 != null && parameter2.HasValue)
					{
						num = parameter2.AsDouble();
					}
				}
				if (!(num2 > 0.0))
				{
					Parameter parameter3 = familySymbol.LookupParameter("h");
					if (parameter3 != null && parameter3.HasValue)
					{
						num2 = parameter3.AsDouble();
					}
				}
				double_ = Math.Round(num * 304.8, 0);
				double_2 = Math.Round(num2 * 304.8, 0);
				double_3 = Math.Round(num3 * 304.8, 0);
			}
			if (double_ <= 0.0 && double_2 <= 0.0 && double_3 <= 0.0)
			{
				PA0jJNBnlZT(lYKBN7GGOUB, out double_, out double_2, out double_3);
			}
			string text2 = lYKBN7GGOUB;
			if (!(double_3 > 0.0))
			{
				if (double_ <= 0.0 || !(double_2 > 0.0))
				{
					text = "General";
					text2 = lYKBN7GGOUB;
				}
				else
				{
					text = "Rectangular";
					text2 = $"{double_:0}x{double_2:0}";
				}
			}
			else
			{
				text = "Circular";
				text2 = $"D{double_3:0}";
			}
			list.Add(new EtabsSectionInfo
			{
				Name = lYKBN7GGOUB,
				ShapeType = text,
				MaterialName = materialName,
				Width = Math.Round(double_ / 1000.0, 4),
				Height = Math.Round(double_2 / 1000.0, 4),
				Diameter = Math.Round(double_3 / 1000.0, 4),
				DimensionDisplay = text2
			});
		}
		return list;
	}

	private List<EtabsAreaSectionInfo> nVSjJHoqpAN(List<EtabsAreaInfo> list_0)
	{
		List<EtabsAreaSectionInfo> list = new List<EtabsAreaSectionInfo>();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (var f7vBNqco6Px in (from a in list_0
			where !string.IsNullOrEmpty(a.SectionName) && !string.Equals(a.SectionName, "Default", StringComparison.OrdinalIgnoreCase) && !string.Equals(a.SectionName, "None", StringComparison.OrdinalIgnoreCase)
			select new { a.SectionName, a.AreaType }).Distinct().ToList())
		{
			if (hashSet.Contains(f7vBNqco6Px.SectionName))
			{
				continue;
			}
			hashSet.Add(f7vBNqco6Px.SectionName);
			EtabsAreaInfo etabsAreaInfo = list_0.FirstOrDefault((EtabsAreaInfo a) => a.SectionName == f7vBNqco6Px.SectionName);
			if (etabsAreaInfo == null)
			{
				continue;
			}
			double num = 0.0;
			string materialName = "C30";
			if (!(etabsAreaInfo.AnalyticalThicknessFt <= 0.0))
			{
				num = etabsAreaInfo.AnalyticalThicknessFt;
				if (!string.IsNullOrEmpty(etabsAreaInfo.AnalyticalMaterialName))
				{
					materialName = etabsAreaInfo.AnalyticalMaterialName;
				}
			}
			Element element = jk6jJxw4gwT(etabsAreaInfo.RevitId);
			if (num <= 0.0 && element != null)
			{
				if (!(element is AnalyticalPanel analyticalPanel))
				{
					materialName = kUUjJjfJf2b(element);
					ElementId typeId = element.GetTypeId();
					if (typeId != ElementId.InvalidElementId)
					{
						Element element2 = GIijJBMIjdQ.GetElement(typeId);
						if (element2 != null)
						{
							num = B18jJmS7xVe(element2, BuiltInParameter.FLOOR_ATTR_DEFAULT_THICKNESS_PARAM);
							if (!(num > 0.0))
							{
								num = B18jJmS7xVe(element2, BuiltInParameter.WALL_ATTR_WIDTH_PARAM);
							}
							if (num <= 0.0)
							{
								num = B18jJmS7xVe(element2, BuiltInParameter.FAMILY_THICKNESS_PARAM);
							}
						}
					}
				}
				else
				{
					materialName = kUUjJjfJf2b(analyticalPanel);
					num = analyticalPanel.Thickness;
					if (num <= 0.0)
					{
						Parameter parameter = ((Element)analyticalPanel).get_Parameter(BuiltInParameter.ANALYTICAL_PANEL_THICKNESS);
						if (parameter != null && parameter.HasValue)
						{
							num = parameter.AsDouble();
						}
					}
				}
			}
			if (num <= 0.0)
			{
				Match match = Regex.Match(f7vBNqco6Px.SectionName, "(?:S|W|F)-(\\d+)");
				if (match.Success && double.TryParse(match.Groups[1].Value, out var result))
				{
					num = result / 304.8;
				}
			}
			string areaType = f7vBNqco6Px.AreaType;
			string shellType;
			if (areaType == "Wall")
			{
				shellType = "Wall";
			}
			else
			{
				shellType = ((!(areaType == "Foundation")) ? "Shell-Thin" : "Shell-Thick");
			}
			list.Add(new EtabsAreaSectionInfo
			{
				Name = f7vBNqco6Px.SectionName,
				ShellType = shellType,
				MaterialName = materialName,
				Thickness = Math.Round(num * 0.3048, 4)
			});
		}
		return list;
	}

	private List<EtabsMaterialInfo> CsYjJUURysW(HashSet<string> hashSet_0)
	{
		List<EtabsMaterialInfo> list = new List<EtabsMaterialInfo>();
		if (hashSet_0 == null || hashSet_0.Count == 0)
		{
			list.Add(ldnjJeWfSFM());
			return list;
		}
		foreach (Material item in (from Material m in new FilteredElementCollector(GIijJBMIjdQ).OfClass(typeof(Material))
			where hashSet_0.Contains(m.Name) && m.StructuralAssetId != ElementId.InvalidElementId
			select m).ToList())
		{
			EtabsMaterialInfo etabsMaterialInfo = XyMjJLTGDdt(item);
			if (etabsMaterialInfo != null)
			{
				list.Add(etabsMaterialInfo);
			}
		}
		if (list.Count == 0)
		{
			list.Add(ldnjJeWfSFM());
		}
		return list;
	}

	public EtabsMaterialInfo XyMjJLTGDdt(Material material_0)
	{
		if (material_0 != null && !(material_0.StructuralAssetId == ElementId.InvalidElementId))
		{
			if (!(GIijJBMIjdQ.GetElement(material_0.StructuralAssetId) is PropertySetElement propertySetElement))
			{
				return null;
			}
			StructuralAsset structuralAsset = propertySetElement.GetStructuralAsset();
			if (structuralAsset == null)
			{
				return null;
			}
			string text = "Other";
			double value = 0.0;
			double value2 = 0.0;
			StructuralAssetClass structuralAssetClass = structuralAsset.StructuralAssetClass;
			if (structuralAssetClass == StructuralAssetClass.Metal)
			{
				text = "Steel";
				value2 = structuralAsset.MinimumYieldStress / 1000000.0;
			}
			else if (structuralAssetClass != StructuralAssetClass.Concrete)
			{
				text = "Other";
			}
			else
			{
				text = "Concrete";
				value = structuralAsset.ConcreteCompression / 1000000.0;
			}
			double value3 = structuralAsset.YoungModulus.X / 1000.0;
			double x = structuralAsset.PoissonRatio.X;
			double value4 = structuralAsset.Density * 9.81 / 1000.0;
			return new EtabsMaterialInfo
			{
				Name = material_0.Name,
				Type = text,
				E = Math.Round(value3, 1),
				Poisson = Math.Round(x, 4),
				UnitWeight = Math.Round(value4, 2),
				Fc = Math.Round(value, 1),
				Fy = Math.Round(value2, 1)
			};
		}
		return null;
	}

	public List<string> XHejJCHW5uO()
	{
		try
		{
			return (from n in (from Material m in new FilteredElementCollector(GIijJBMIjdQ).OfClass(typeof(Material))
					where m.StructuralAssetId != ElementId.InvalidElementId
					select m.Name).Distinct()
				orderby n
				select n).ToList();
		}
		catch
		{
			return new List<string>();
		}
	}

	public EtabsMaterialInfo bT4jJiSXauk(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			Material material_ = new FilteredElementCollector(GIijJBMIjdQ).OfClass(typeof(Material)).Cast<Material>().FirstOrDefault((Material m) => string.Equals(m.Name, string_0, StringComparison.OrdinalIgnoreCase));
			return XyMjJLTGDdt(material_);
		}
		return null;
	}

	private EtabsMaterialInfo ldnjJeWfSFM()
	{
		return new EtabsMaterialInfo
		{
			Name = "C30",
			Type = "Concrete",
			E = 32500000.0,
			Poisson = 0.2,
			UnitWeight = 25.0,
			Fc = 30.0
		};
	}

	private List<EtabsLoadCaseInfo> PbbjJleWJJ5()
	{
		List<EtabsLoadCaseInfo> list = new List<EtabsLoadCaseInfo>();
		using (List<LoadCase>.Enumerator enumerator = new FilteredElementCollector(GIijJBMIjdQ).OfClass(typeof(LoadCase)).Cast<LoadCase>().ToList()
			.GetEnumerator())
		{
			LoadCase current;
			string loadType;
			for (; enumerator.MoveNext(); list.Add(new EtabsLoadCaseInfo
			{
				Name = current.Name,
				LoadType = loadType,
				SelfWeightMultiplier = 0.0
			}))
			{
				current = enumerator.Current;
				loadType = "Other";
				if (!(GIijJBMIjdQ.GetElement(current.NatureId) is LoadNature { Name: var name }))
				{
					continue;
				}
				object obj;
				if (name != null)
				{
					obj = name.ToUpper();
					if (obj != null)
					{
						goto IL_00ab;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_00ab;
				IL_00ab:
				string text = (string)obj;
				if (text.Contains("DEAD") || text.Contains("TINH"))
				{
					loadType = "Dead";
				}
				else if (text.Contains("LIVE") || text.Contains("HOAT"))
				{
					loadType = "Live";
				}
				else if (text.Contains("WIND") || text.Contains("GIO"))
				{
					loadType = "Wind";
				}
				else if (text.Contains("SEISMIC") || text.Contains("QUAKE") || text.Contains("DONG DAT"))
				{
					loadType = "Seismic";
				}
				else if (text.Contains("SNOW") || text.Contains("TUYET"))
				{
					loadType = "Snow";
				}
			}
		}
		EtabsLoadCaseInfo etabsLoadCaseInfo = list.FirstOrDefault((EtabsLoadCaseInfo c) => string.Equals(c.Name, "SW", StringComparison.OrdinalIgnoreCase) || string.Equals(c.Name, "TLBT", StringComparison.OrdinalIgnoreCase) || string.Equals(c.Name, "SELF", StringComparison.OrdinalIgnoreCase));
		if (etabsLoadCaseInfo == null)
		{
			etabsLoadCaseInfo = list.FirstOrDefault((EtabsLoadCaseInfo c) =>
			{
				string text2 = c.Name.ToUpper();
				return text2.Contains("SW") || text2.Contains("TLBT") || text2.Contains("SELF") || text2.Contains("BAN THAN");
			});
		}
		if (etabsLoadCaseInfo == null)
		{
			etabsLoadCaseInfo = list.FirstOrDefault((EtabsLoadCaseInfo c) => string.Equals(c.Name, "DEAD", StringComparison.OrdinalIgnoreCase));
		}
		if (etabsLoadCaseInfo == null)
		{
			etabsLoadCaseInfo = list.FirstOrDefault((EtabsLoadCaseInfo c) => c.LoadType == "Dead");
		}
		if (etabsLoadCaseInfo != null)
		{
			etabsLoadCaseInfo.SelfWeightMultiplier = 1.0;
		}
		return list;
	}

	private List<EtabsLoadComboInfo> E5ljJM6LZcu()
	{
		List<EtabsLoadComboInfo> list = new List<EtabsLoadComboInfo>();
		foreach (LoadCombination item in new FilteredElementCollector(GIijJBMIjdQ).OfClass(typeof(LoadCombination)).Cast<LoadCombination>().ToList())
		{
			if (item == null)
			{
				continue;
			}
			EtabsLoadComboInfo etabsLoadComboInfo = new EtabsLoadComboInfo
			{
				Name = (item.Name ?? $"Combo_{item.Id}"),
				ComboType = "LinearAdd"
			};
			try
			{
				IList<LoadComponent> components = item.GetComponents();
				if (components != null)
				{
					List<string> list2 = new List<string>();
					foreach (LoadComponent item2 in components)
					{
						if (item2 == null)
						{
							continue;
						}
						string text = "";
						double factor = item2.Factor;
						try
						{
							Element element = GIijJBMIjdQ.GetElement(item2.LoadCaseOrCombinationId);
							if (element != null)
							{
								text = element.Name ?? "";
							}
						}
						catch
						{
						}
						if (!string.IsNullOrEmpty(text))
						{
							etabsLoadComboInfo.Components.Add(new EtabsComboComponent
							{
								CaseName = text,
								ScaleFactor = factor
							});
							list2.Add($"{factor:0.##}*{text}");
						}
					}
					etabsLoadComboInfo.ComponentsDisplay = string.Join(" + ", list2);
				}
			}
			catch (Exception ex)
			{
				Trace.WriteLine("[EtabsCollector] Combo " + item.Name + ": " + ex.Message);
				etabsLoadComboInfo.ComponentsDisplay = "(khong doc duoc)";
			}
			list.Add(etabsLoadComboInfo);
		}
		return list;
	}

	private Element nfrjJ9XTZOP(ElementId elementId_0)
	{
		try
		{
			if (umhjJGxxbVy == null)
			{
				return null;
			}
			if (!umhjJGxxbVy.HasAssociation(elementId_0))
			{
				return null;
			}
			ISet<ElementId> associatedElementIds = umhjJGxxbVy.GetAssociatedElementIds(elementId_0);
			if (associatedElementIds == null || associatedElementIds.Count == 0)
			{
				return null;
			}
			return GIijJBMIjdQ.GetElement(associatedElementIds.First());
		}
		catch
		{
			return null;
		}
	}

	private Element jk6jJxw4gwT(int int_0)
	{
		try
		{
			ElementId id = new ElementId(int_0);
			return GIijJBMIjdQ.GetElement(id);
		}
		catch
		{
			return null;
		}
	}

	private double B18jJmS7xVe(Element element_0, BuiltInParameter builtInParameter_0)
	{
		try
		{
			Parameter parameter = element_0.get_Parameter(builtInParameter_0);
			if (parameter != null && parameter.HasValue)
			{
				return parameter.AsDouble();
			}
		}
		catch
		{
		}
		return 0.0;
	}

	private string kUUjJjfJf2b(Element element_0)
	{
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
			if (parameter != null && parameter.HasValue)
			{
				ElementId elementId = parameter.AsElementId();
				if (elementId != ElementId.InvalidElementId)
				{
					Element element = GIijJBMIjdQ.GetElement(elementId);
					if (element != null)
					{
						return element.Name;
					}
				}
			}
			ElementId typeId = element_0.GetTypeId();
			if (typeId != ElementId.InvalidElementId)
			{
				Element element2 = GIijJBMIjdQ.GetElement(typeId);
				if (element2 != null)
				{
					Parameter parameter2 = element2.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
					if (parameter2 != null && parameter2.HasValue)
					{
						ElementId elementId2 = parameter2.AsElementId();
						if (elementId2 != ElementId.InvalidElementId)
						{
							Element element3 = GIijJBMIjdQ.GetElement(elementId2);
							if (element3 != null)
							{
								return element3.Name;
							}
						}
					}
				}
			}
		}
		catch
		{
		}
		return "C30";
	}

	private void PA0jJNBnlZT(string string_0, out double double_8, out double double_9, out double double_10)
	{
		double_8 = 0.0;
		double_9 = 0.0;
		double_10 = 0.0;
		if (string.IsNullOrEmpty(string_0))
		{
			return;
		}
		Match match = Regex.Match(string_0, "[Dd][\\-]?(\\d+)");
		if (!match.Success || string_0.Contains("x") || string_0.Contains("X") || !double.TryParse(match.Groups[1].Value, out var result))
		{
			Match match2 = Regex.Match(string_0, "(\\d+)\\s*[xX]\\s*(\\d+)");
			if (match2.Success && double.TryParse(match2.Groups[1].Value, out var result2) && double.TryParse(match2.Groups[2].Value, out var result3))
			{
				double_8 = result2;
				double_9 = result3;
			}
		}
		else
		{
			double_10 = result;
		}
	}

	private int KFwjJcfje6t(ElementId elementId_0)
	{
		return (int)elementId_0.Value;
	}

	private ElementId WgojJTKpxo4(int int_0)
	{
		return new ElementId(int_0);
	}

	private Element raxjJ3bBc86(XYZ xyz_0, BuiltInCategory builtInCategory_0)
	{
		try
		{
			double num = 0.5;
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(new XYZ(xyz_0.X - num, xyz_0.Y - num, xyz_0.Z - num), new XYZ(xyz_0.X + num, xyz_0.Y + num, xyz_0.Z + num)));
			IList<Element> list = new FilteredElementCollector(GIijJBMIjdQ).OfCategory(builtInCategory_0).WhereElementIsNotElementType().WherePasses(filter)
				.ToElements();
			if (list.Count > 0)
			{
				return list[0];
			}
		}
		catch
		{
		}
		return null;
	}

	private void XbOjJZImbkK(ref double double_8, ref double double_9, ref double double_10, ref double double_11, ref double double_12, ref double double_13)
	{
		double num = 0.001;
		bool flag = false;
		if (Math.Abs(double_10 - double_13) <= num)
		{
			if (Math.Abs(double_8 - double_11) <= num)
			{
				if (!(Math.Abs(double_9 - double_12) <= num) && double_9 > double_12)
				{
					flag = true;
				}
			}
			else if (double_8 > double_11)
			{
				flag = true;
			}
		}
		else if (double_10 > double_13)
		{
			flag = true;
		}
		if (flag)
		{
			double num2 = double_8;
			double num3 = double_9;
			double num4 = double_10;
			double_8 = double_11;
			double_9 = double_12;
			double_10 = double_13;
			double_11 = num2;
			double_12 = num3;
			double_13 = num4;
		}
	}

	private List<EtabsFrameInfo> OHtjJPykfFH(List<EtabsFrameInfo> list_0, XYZ xyz_0, XYZ xyz_1, double double_8)
	{
		List<EtabsFrameInfo> list = new List<EtabsFrameInfo>();
		Kv3jRYRFSs5(xyz_0.X, xyz_0.Y, xyz_0.Z, out var double_9, out var double_10, out var double_11);
		Kv3jRYRFSs5(xyz_1.X, xyz_1.Y, xyz_1.Z, out var double_12, out var double_13, out var double_14);
		double num = double_12 - double_9;
		double num2 = double_13 - double_10;
		double num3 = double_14 - double_11;
		if (Math.Sqrt(num * num + num2 * num2 + num3 * num3) >= 0.01)
		{
			foreach (EtabsFrameInfo item in list_0)
			{
				if (!(item.SectionName == "None"))
				{
					double x = item.X1;
					double y = item.Y1;
					double z = item.Z1;
					double x2 = item.X2;
					double y2 = item.Y2;
					double z2 = item.Z2;
					double num4 = x2 - x;
					double num5 = y2 - y;
					double num6 = z2 - z;
					double num7 = Math.Sqrt(num4 * num4 + num5 * num5 + num6 * num6);
					if (!(num7 < 0.01))
					{
						double num8 = (double_10 - y) * num6 - (double_11 - z) * num5;
						double num9 = (double_11 - z) * num4 - (double_9 - x) * num6;
						double num10 = (double_9 - x) * num5 - (double_10 - y) * num4;
						double num11 = Math.Sqrt(num8 * num8 + num9 * num9 + num10 * num10) / num7;
						double num12 = (double_13 - y) * num6 - (double_14 - z) * num5;
						double num13 = (double_14 - z) * num4 - (double_12 - x) * num6;
						double num14 = (double_12 - x) * num5 - (double_13 - y) * num4;
						double num15 = Math.Sqrt(num12 * num12 + num13 * num13 + num14 * num14) / num7;
						if (num11 <= double_8 && num15 <= double_8)
						{
							double val = ((double_9 - x) * num4 + (double_10 - y) * num5 + (double_11 - z) * num6) / (num7 * num7);
							double val2 = ((double_12 - x) * num4 + (double_13 - y) * num5 + (double_14 - z) * num6) / (num7 * num7);
							double num16 = Math.Min(val, val2);
							if (Math.Max(val, val2) > 0.001 && num16 < 0.999)
							{
								list.Add(item);
							}
						}
					}
				}
			}
			return list;
		}
		return list;
	}

	private List<EtabsLoadAssignment> UILjJRM1EZ6(EtabsExportData etabsExportData_0, ICollection<ElementId> icollection_0 = null)
	{
		List<EtabsLoadAssignment> list = new List<EtabsLoadAssignment>();
		Dictionary<int, List<(string, string)>> dictionary = new Dictionary<int, List<(string, string)>>();
		foreach (EtabsFrameInfo frame in etabsExportData_0.Frames)
		{
			if (!dictionary.ContainsKey(frame.RevitId))
			{
				dictionary[frame.RevitId] = new List<(string, string)>();
			}
			dictionary[frame.RevitId].Add((frame.Name, "Frame"));
		}
		foreach (EtabsAreaInfo area in etabsExportData_0.Areas)
		{
			if (!dictionary.ContainsKey(area.RevitId))
			{
				dictionary[area.RevitId] = new List<(string, string)>();
			}
			dictionary[area.RevitId].Add((area.Name, "Area"));
		}
		bool flag = icollection_0 != null && icollection_0.Count > 0;
		HashSet<int> hashSet = new HashSet<int>();
		if (flag)
		{
			foreach (ElementId item3 in icollection_0)
			{
				hashSet.Add(KFwjJcfje6t(item3));
			}
		}
		HashSet<int> hashSet2 = new HashSet<int>(dictionary.Keys);
		Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
		foreach (LoadCase item4 in new FilteredElementCollector(GIijJBMIjdQ).OfClass(typeof(LoadCase)).Cast<LoadCase>().ToList())
		{
			dictionary2[KFwjJcfje6t(item4.Id)] = item4.Name;
		}
		try
		{
			foreach (PointLoad item5 in new FilteredElementCollector(GIijJBMIjdQ).OfClass(typeof(PointLoad)).Cast<PointLoad>().ToList())
			{
				int item = KFwjJcfje6t(item5.Id);
				int num = KFwjJcfje6t(item5.HostElementId);
				if (flag)
				{
					bool flag2 = hashSet.Contains(item);
					bool flag3 = num > 0 && (hashSet.Contains(num) || hashSet2.Contains(num));
					if (!flag2 && !flag3)
					{
						continue;
					}
				}
				List<(string, string, int)> list2 = I7YjJJ4wDCw(num, dictionary);
				if (list2 == null || list2.Count == 0)
				{
					continue;
				}
				int key = KFwjJcfje6t(item5.LoadCaseId);
				if (!dictionary2.TryGetValue(key, out var value))
				{
					continue;
				}
				XYZ forceVector = item5.ForceVector;
				if (forceVector == null)
				{
					continue;
				}
				foreach (var item6 in list2)
				{
					RHdjJDcOFZU(list, item6.Item1, item6.Item2, value, "Point", forceVector, UnitTypeId.Kilonewtons, KFwjJcfje6t(item5.Id), item6.Item3);
				}
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[LoadCollect] PointLoad error: " + ex.Message);
		}
		try
		{
			foreach (LineLoad item7 in new FilteredElementCollector(GIijJBMIjdQ).OfClass(typeof(LineLoad)).Cast<LineLoad>().ToList())
			{
				int num2 = KFwjJcfje6t(item7.Id);
				int num3 = KFwjJcfje6t(item7.HostElementId);
				XYZ xYZ = null;
				XYZ xYZ2 = null;
				try
				{
					xYZ = item7.StartPoint;
					xYZ2 = item7.EndPoint;
				}
				catch
				{
				}
				bool flag4 = flag && hashSet.Contains(num2);
				bool flag5 = num3 > 0 && ((flag && hashSet.Contains(num3)) || hashSet2.Contains(num3));
				List<(string, string, int)> list3 = I7YjJJ4wDCw(num3, dictionary);
				bool flag6 = false;
				if (list3 == null || list3.Count == 0)
				{
					flag6 = true;
				}
				else
				{
					foreach (var item8 in list3)
					{
						if (item8.Item2 == "Area")
						{
							flag6 = true;
							break;
						}
					}
				}
				string text;
				object obj2;
				if (!flag6 || xYZ == null || xYZ2 == null || !(xYZ.DistanceTo(xYZ2) > 0.1))
				{
					if (flag && !flag4 && !flag5)
					{
						continue;
					}
				}
				else
				{
					List<EtabsFrameInfo> list4 = OHtjJPykfFH(etabsExportData_0.Frames, xYZ, xYZ2, 0.05);
					if (list4.Count <= 0)
					{
						if (flag && !flag4)
						{
							continue;
						}
						text = etabsExportData_0.FrameSections.FirstOrDefault((EtabsSectionInfo s) => s.ShapeType == "Rectangular")?.Name;
						if (!string.IsNullOrEmpty(text))
						{
							goto IL_07d6;
						}
						EtabsSectionInfo? etabsSectionInfo = etabsExportData_0.FrameSections.FirstOrDefault();
						if (etabsSectionInfo != null)
						{
							obj2 = etabsSectionInfo.Name;
							if (obj2 != null)
							{
								goto IL_0971;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = "Default";
						goto IL_0971;
					}
					list3 = new List<(string, string, int)>();
					foreach (EtabsFrameInfo item9 in list4)
					{
						list3.Add((item9.Name, "Frame", item9.RevitId));
					}
				}
				goto IL_03c1;
				IL_0971:
				text = (string)obj2;
				goto IL_07d6;
				IL_03c1:
				if (list3 == null || list3.Count == 0)
				{
					continue;
				}
				int key2 = KFwjJcfje6t(item7.LoadCaseId);
				if (!dictionary2.TryGetValue(key2, out var value2))
				{
					continue;
				}
				XYZ forceVector2 = item7.ForceVector1;
				XYZ xYZ3 = ((!item7.IsUniform) ? item7.ForceVector2 : forceVector2);
				foreach (var HogBNoGkOWy in list3)
				{
					double num4 = 0.0;
					double num5 = 1.0;
					XYZ xyz_ = forceVector2;
					XYZ xyz_2 = xYZ3;
					if (xYZ != null && xYZ2 != null)
					{
						EtabsFrameInfo etabsFrameInfo = etabsExportData_0.Frames.FirstOrDefault((EtabsFrameInfo f) => f.Name == HogBNoGkOWy.Item1);
						if (etabsFrameInfo != null && etabsFrameInfo.SectionName != "None")
						{
							Kv3jRYRFSs5(xYZ.X, xYZ.Y, xYZ.Z, out var double_, out var double_2, out var double_3);
							Kv3jRYRFSs5(xYZ2.X, xYZ2.Y, xYZ2.Z, out var double_4, out var double_5, out var double_6);
							double x = etabsFrameInfo.X1;
							double y = etabsFrameInfo.Y1;
							double z = etabsFrameInfo.Z1;
							double x2 = etabsFrameInfo.X2;
							double y2 = etabsFrameInfo.Y2;
							double z2 = etabsFrameInfo.Z2;
							double num6 = x2 - x;
							double num7 = y2 - y;
							double num8 = z2 - z;
							double num9 = Math.Sqrt(num6 * num6 + num7 * num7 + num8 * num8);
							if (num9 > 0.001)
							{
								double num10 = num6 / num9;
								double num11 = num7 / num9;
								double num12 = num8 / num9;
								double num13 = ((double_ - x) * num10 + (double_2 - y) * num11 + (double_3 - z) * num12) / num9;
								double num14 = ((double_4 - x) * num10 + (double_5 - y) * num11 + (double_6 - z) * num12) / num9;
								double val = Math.Min(num13, num14);
								double val2 = Math.Max(num13, num14);
								double num15 = Math.Max(0.0, val);
								double num16 = Math.Min(1.0, val2);
								if (!(num16 > num15 + 0.001))
								{
									continue;
								}
								num4 = num15;
								num5 = num16;
								if (Math.Abs(num14 - num13) <= 1E-06 || item7.IsUniform)
								{
									xyz_ = forceVector2;
									xyz_2 = xYZ3;
								}
								else
								{
									double num17 = (num4 - num13) / (num14 - num13);
									double num18 = (num5 - num13) / (num14 - num13);
									xyz_ = forceVector2 + (xYZ3 - forceVector2) * num17;
									xyz_2 = forceVector2 + (xYZ3 - forceVector2) * num18;
								}
							}
						}
					}
					bJpjJbEY7s9(list, HogBNoGkOWy.Item1, HogBNoGkOWy.Item2, value2, xyz_, xyz_2, UnitTypeId.KilonewtonsPerMeter, KFwjJcfje6t(item7.Id), HogBNoGkOWy.Item3, num4, num5);
				}
				continue;
				IL_07d6:
				string text2 = $"Path_{num2}";
				Kv3jRYRFSs5(xYZ.X, xYZ.Y, xYZ.Z, out var double_7, out var double_8, out var double_9);
				Kv3jRYRFSs5(xYZ2.X, xYZ2.Y, xYZ2.Z, out var double_10, out var double_11, out var double_12);
				etabsExportData_0.Frames.Add(new EtabsFrameInfo
				{
					Name = text2,
					FrameType = "Beam",
					SectionName = text,
					X1 = double_7,
					Y1 = double_8,
					Z1 = double_9,
					X2 = double_10,
					Y2 = double_11,
					Z2 = double_12,
					RevitId = num2,
					Rotation = 0.0
				});
				list3 = new List<(string, string, int)> { (text2, "Frame", num2) };
				goto IL_03c1;
			}
		}
		catch (Exception ex2)
		{
			Trace.WriteLine("[LoadCollect] LineLoad error: " + ex2.Message);
		}
		try
		{
			foreach (AreaLoad item10 in new FilteredElementCollector(GIijJBMIjdQ).OfClass(typeof(AreaLoad)).Cast<AreaLoad>().ToList())
			{
				int item2 = KFwjJcfje6t(item10.Id);
				int num19 = KFwjJcfje6t(item10.HostElementId);
				if (flag)
				{
					bool flag7 = hashSet.Contains(item2);
					bool flag8 = num19 > 0 && (hashSet.Contains(num19) || hashSet2.Contains(num19));
					if (!flag7 && !flag8)
					{
						continue;
					}
				}
				List<(string, string, int)> list5 = I7YjJJ4wDCw(num19, dictionary);
				if (list5 == null || list5.Count == 0)
				{
					continue;
				}
				int key3 = KFwjJcfje6t(item10.LoadCaseId);
				if (!dictionary2.TryGetValue(key3, out var value3))
				{
					continue;
				}
				XYZ forceVector3 = item10.ForceVector1;
				if (forceVector3 == null)
				{
					continue;
				}
				foreach (var item11 in list5)
				{
					lUqjJvfuMFR(list, item11.Item1, item11.Item2, value3, forceVector3, UnitTypeId.KilonewtonsPerSquareMeter, KFwjJcfje6t(item10.Id), item11.Item3);
				}
			}
		}
		catch (Exception ex3)
		{
			Trace.WriteLine("[LoadCollect] AreaLoad error: " + ex3.Message);
		}
		return list;
	}

	private List<(string, string, int)> I7YjJJ4wDCw(int int_0, Dictionary<int, List<(string, string)>> dictionary_0)
	{
		if (int_0 > 0)
		{
			if (!dictionary_0.TryGetValue(int_0, out var value))
			{
				try
				{
					if (GIijJBMIjdQ.GetElement(WgojJTKpxo4(int_0)) == null)
					{
						return null;
					}
					AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(GIijJBMIjdQ);
					if (analyticalToPhysicalAssociationManager != null && analyticalToPhysicalAssociationManager.HasAssociation(WgojJTKpxo4(int_0)))
					{
						ElementId associatedElementId = analyticalToPhysicalAssociationManager.GetAssociatedElementId(WgojJTKpxo4(int_0));
						if (associatedElementId != ElementId.InvalidElementId)
						{
							int z33BNYFLeBT = KFwjJcfje6t(associatedElementId);
							if (dictionary_0.TryGetValue(z33BNYFLeBT, out var value2))
							{
								return value2.Select(((string Name, string Type) x) => (x.Name, x.Type, z33BNYFLeBT)).ToList();
							}
						}
					}
				}
				catch
				{
				}
				return null;
			}
			return value.Select(((string Name, string Type) x) => (x.Name, x.Type, int_0)).ToList();
		}
		return null;
	}

	private void RHdjJDcOFZU(List<EtabsLoadAssignment> list_0, string string_0, string string_1, string string_2, string string_3, XYZ xyz_0, ForgeTypeId forgeTypeId_0, int int_0, int int_1)
	{
		double num = UnitUtils.ConvertFromInternalUnits(xyz_0.X, forgeTypeId_0);
		double num2 = UnitUtils.ConvertFromInternalUnits(xyz_0.Y, forgeTypeId_0);
		double num3 = UnitUtils.ConvertFromInternalUnits(xyz_0.Z, forgeTypeId_0);
		if (!(Math.Abs(num) <= 1E-10))
		{
			list_0.Add(new EtabsLoadAssignment
			{
				ElementName = string_0,
				ElementType = string_1,
				LoadPattern = string_2,
				LoadType = string_3,
				Direction = 4,
				PointValue = num,
				RevitLoadId = int_0,
				HostRevitId = int_1
			});
		}
		if (!(Math.Abs(num2) <= 1E-10))
		{
			list_0.Add(new EtabsLoadAssignment
			{
				ElementName = string_0,
				ElementType = string_1,
				LoadPattern = string_2,
				LoadType = string_3,
				Direction = 5,
				PointValue = num2,
				RevitLoadId = int_0,
				HostRevitId = int_1
			});
		}
		if (Math.Abs(num3) > 1E-10)
		{
			list_0.Add(new EtabsLoadAssignment
			{
				ElementName = string_0,
				ElementType = string_1,
				LoadPattern = string_2,
				LoadType = string_3,
				Direction = 6,
				PointValue = num3,
				RevitLoadId = int_0,
				HostRevitId = int_1
			});
		}
	}

	private void bJpjJbEY7s9(List<EtabsLoadAssignment> list_0, string string_0, string string_1, string string_2, XYZ xyz_0, XYZ xyz_1, ForgeTypeId forgeTypeId_0, int int_0, int int_1, double double_8 = 0.0, double double_9 = 1.0)
	{
		double num = UnitUtils.ConvertFromInternalUnits(xyz_0.X, forgeTypeId_0);
		double num2 = UnitUtils.ConvertFromInternalUnits(xyz_0.Y, forgeTypeId_0);
		double num3 = UnitUtils.ConvertFromInternalUnits(xyz_0.Z, forgeTypeId_0);
		double num4 = UnitUtils.ConvertFromInternalUnits(xyz_1.X, forgeTypeId_0);
		double num5 = UnitUtils.ConvertFromInternalUnits(xyz_1.Y, forgeTypeId_0);
		double num6 = UnitUtils.ConvertFromInternalUnits(xyz_1.Z, forgeTypeId_0);
		if (!(Math.Abs(num) <= 1E-10) || Math.Abs(num4) > 1E-10)
		{
			list_0.Add(new EtabsLoadAssignment
			{
				ElementName = string_0,
				ElementType = string_1,
				LoadPattern = string_2,
				LoadType = "Distributed",
				Direction = 4,
				Val1 = num,
				Val2 = num4,
				Dist1 = double_8,
				Dist2 = double_9,
				RevitLoadId = int_0,
				HostRevitId = int_1
			});
		}
		if (!(Math.Abs(num2) <= 1E-10) || Math.Abs(num5) > 1E-10)
		{
			list_0.Add(new EtabsLoadAssignment
			{
				ElementName = string_0,
				ElementType = string_1,
				LoadPattern = string_2,
				LoadType = "Distributed",
				Direction = 5,
				Val1 = num2,
				Val2 = num5,
				Dist1 = double_8,
				Dist2 = double_9,
				RevitLoadId = int_0,
				HostRevitId = int_1
			});
		}
		if (!(Math.Abs(num3) <= 1E-10) || !(Math.Abs(num6) <= 1E-10))
		{
			list_0.Add(new EtabsLoadAssignment
			{
				ElementName = string_0,
				ElementType = string_1,
				LoadPattern = string_2,
				LoadType = "Distributed",
				Direction = 6,
				Val1 = num3,
				Val2 = num6,
				Dist1 = double_8,
				Dist2 = double_9,
				RevitLoadId = int_0,
				HostRevitId = int_1
			});
		}
	}

	private void lUqjJvfuMFR(List<EtabsLoadAssignment> list_0, string string_0, string string_1, string string_2, XYZ xyz_0, ForgeTypeId forgeTypeId_0, int int_0, int int_1)
	{
		double num = UnitUtils.ConvertFromInternalUnits(xyz_0.X, forgeTypeId_0);
		double num2 = UnitUtils.ConvertFromInternalUnits(xyz_0.Y, forgeTypeId_0);
		double num3 = UnitUtils.ConvertFromInternalUnits(xyz_0.Z, forgeTypeId_0);
		if (!(Math.Abs(num) <= 1E-10))
		{
			list_0.Add(new EtabsLoadAssignment
			{
				ElementName = string_0,
				ElementType = string_1,
				LoadPattern = string_2,
				LoadType = "Uniform",
				Direction = 4,
				UniformValue = num,
				RevitLoadId = int_0,
				HostRevitId = int_1
			});
		}
		if (!(Math.Abs(num2) <= 1E-10))
		{
			list_0.Add(new EtabsLoadAssignment
			{
				ElementName = string_0,
				ElementType = string_1,
				LoadPattern = string_2,
				LoadType = "Uniform",
				Direction = 5,
				UniformValue = num2,
				RevitLoadId = int_0,
				HostRevitId = int_1
			});
		}
		if (Math.Abs(num3) > 1E-10)
		{
			list_0.Add(new EtabsLoadAssignment
			{
				ElementName = string_0,
				ElementType = string_1,
				LoadPattern = string_2,
				LoadType = "Uniform",
				Direction = 6,
				UniformValue = num3,
				RevitLoadId = int_0,
				HostRevitId = int_1
			});
		}
	}

	internal static bool MoFbcl6fr1mffcTqdeVS()
	{
		return eyilkP6f6cjwrNTpxmBI == null;
	}
}
