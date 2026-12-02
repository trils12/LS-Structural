using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Estimation.VanKhuOn;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class FormworkCalculator
{
	internal static object vrAVJ8wHVcmpJRuICs0v;

	public static string huksselWwsQ(Element element_0)
	{
		if (element_0 != null)
		{
			try
			{
				Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (parameter != null && parameter.HasValue)
				{
					string text = parameter.AsString();
					if (!string.IsNullOrWhiteSpace(text))
					{
						return text.Trim();
					}
				}
				Parameter parameter2 = element_0.LookupParameter("Mark");
				if (parameter2 != null && parameter2.HasValue)
				{
					string text2 = parameter2.AsString();
					if (!string.IsNullOrWhiteSpace(text2))
					{
						return text2.Trim();
					}
				}
			}
			catch
			{
			}
			return string.Empty;
		}
		return string.Empty;
	}

	public static string SDQssl5wfuX(Element element_0)
	{
		if (element_0 == null)
		{
			return "Unknown";
		}
		string name = element_0.Name;
		string text = huksselWwsQ(element_0);
		if (string.IsNullOrWhiteSpace(text))
		{
			return name;
		}
		return text + " (" + name + ")";
	}

	public static string eW5ssMHr5Lr(BuiltInCategory builtInCategory_0, string string_0)
	{
		switch (builtInCategory_0)
		{
		case BuiltInCategory.OST_StructuralColumns:
			return "Cột";
		case BuiltInCategory.OST_Walls:
			return "Vách";
		case BuiltInCategory.OST_GenericModel:
			return "Generic Model";
		case BuiltInCategory.OST_Stairs:
			return "Cầu Thang";
		case BuiltInCategory.OST_StructuralFoundation:
			return "Móng";
		case BuiltInCategory.OST_StructuralFraming:
			return "Dầm";
		case BuiltInCategory.OST_Floors:
			return "Sàn";
		default:
			if (!string.IsNullOrWhiteSpace(string_0))
			{
				return string_0;
			}
			return "Khác";
		}
	}

	public static Solid cJxss9LYomW(Element element_0)
	{
		if (element_0 == null)
		{
			return null;
		}
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement = null;
		try
		{
			geometryElement = element_0.get_Geometry(options);
		}
		catch
		{
			return null;
		}
		if (!(geometryElement == null))
		{
			List<Solid> list = new List<Solid>();
			TB2ssxJAqVn(geometryElement, list);
			return list.OrderByDescending((Solid s) => s.Volume).FirstOrDefault();
		}
		return null;
	}

	private static void TB2ssxJAqVn(IEnumerable ienumerable_0, List<Solid> list_0)
	{
		if (ienumerable_0 == null)
		{
			return;
		}
		foreach (GeometryObject item in ienumerable_0)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						TB2ssxJAqVn(instanceGeometry, list_0);
					}
				}
			}
			else
			{
				list_0.Add(solid);
			}
		}
	}

	private static Solid mYAssmFMcyv(object object_1, object object_2)
	{
		if ((GeometryObject)object_1 == null)
		{
			return null;
		}
		if (!((GeometryObject)object_2 == null))
		{
			try
			{
				LogHelper.Trace("[SafeDifference] truoc ExecuteBooleanOperation (truc tiep)");
				Solid result = BooleanOperationsUtils.ExecuteBooleanOperation((Solid)object_1, (Solid)object_2, BooleanOperationsType.Difference);
				LogHelper.Trace("[SafeDifference] sau ExecuteBooleanOperation (truc tiep) - OK");
				return result;
			}
			catch (Exception ex)
			{
				LogHelper.Trace("[SafeDifference] ExecuteBooleanOperation (truc tiep) that bai: " + ex.Message + " - thu phuong an epsilon");
			}
			XYZ[] array = new XYZ[6]
			{
				new XYZ(0.0, 0.0, 0.01),
				new XYZ(0.0, 0.0, -0.01),
				new XYZ(0.01, 0.0, 0.0),
				new XYZ(-0.01, 0.0, 0.0),
				new XYZ(0.0, 0.01, 0.0),
				new XYZ(0.0, -0.01, 0.0)
			};
			foreach (XYZ xYZ in array)
			{
				try
				{
					Transform transform = Transform.CreateTranslation(xYZ);
					LogHelper.Trace($"[SafeDifference] truoc CreateTransformed epsilon dir=({xYZ.X},{xYZ.Y},{xYZ.Z})");
					using Solid solid = SolidUtils.CreateTransformed((Solid)object_2, transform);
					LogHelper.Trace($"[SafeDifference] truoc ExecuteBooleanOperation epsilon dir=({xYZ.X},{xYZ.Y},{xYZ.Z})");
					Solid result2 = BooleanOperationsUtils.ExecuteBooleanOperation((Solid)object_1, solid, BooleanOperationsType.Difference);
					LogHelper.Trace($"[SafeDifference] sau ExecuteBooleanOperation epsilon dir=({xYZ.X},{xYZ.Y},{xYZ.Z}) - OK");
					return result2;
				}
				catch (Exception ex2)
				{
					LogHelper.Trace($"[SafeDifference] epsilon dir=({xYZ.X},{xYZ.Y},{xYZ.Z}) that bai: {ex2.Message}");
				}
			}
			return (Solid)object_1;
		}
		return (Solid)object_1;
	}

	public static FormworkResult i4jssjO6SQM(Document document_0, Element element_0, double double_0, int int_0 = 3)
	{
		BuiltInCategory builtInCategory_ = BuiltInCategory.INVALID;
		if (element_0.Category != null)
		{
			builtInCategory_ = (BuiltInCategory)element_0.Category.Id.bqynAg4Pog4();
		}
		FormworkResult formworkResult = new FormworkResult
		{
			ElementId = element_0.Id,
			ElementIdString = element_0.Id.bqynAg4Pog4().ToString(),
			Name = SDQssl5wfuX(element_0),
			HostMark = huksselWwsQ(element_0)
		};
		Category category = element_0.Category;
		object obj;
		if (category != null)
		{
			obj = category.Name;
			if (obj != null)
			{
				goto IL_0070;
			}
		}
		else
		{
			obj = null;
		}
		obj = "Unknown";
		goto IL_0070;
		IL_0070:
		formworkResult.CategoryName = (string)obj;
		formworkResult.CategoryNameVi = eW5ssMHr5Lr(builtInCategory_, element_0.Category?.Name);
		FormworkResult formworkResult2 = formworkResult;
		LogHelper.Trace($"[CalculateFormwork] BAT DAU Id={element_0.Id} Name={formworkResult2.Name} Category={formworkResult2.CategoryName} ({formworkResult2.CategoryNameVi})");
		LogHelper.Trace($"[CalculateFormwork] Id={element_0.Id} truoc GetSolid(originalSolid)");
		Solid solid = cJxss9LYomW(element_0);
		LogHelper.Trace($"[CalculateFormwork] Id={element_0.Id} sau GetSolid(originalSolid) Volume={solid?.Volume}");
		if (!(solid == null) && solid.Volume > 0.0)
		{
			List<Solid> list = new List<Solid>();
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
				ICollection<ElementId> collection = null;
				if (boundingBoxXYZ != null)
				{
					double num = double_0 / 304.8;
					if (!(num > 0.0))
					{
						num = 0.001;
					}
					BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ.Min - new XYZ(num, num, num), boundingBoxXYZ.Max + new XYZ(num, num, num)));
					ElementMulticategoryFilter filter2 = new ElementMulticategoryFilter(new List<BuiltInCategory>
					{
						BuiltInCategory.OST_StructuralColumns,
						BuiltInCategory.OST_StructuralFraming,
						BuiltInCategory.OST_Floors,
						BuiltInCategory.OST_Walls,
						BuiltInCategory.OST_StructuralFoundation,
						BuiltInCategory.OST_Stairs,
						BuiltInCategory.OST_GenericModel
					});
					collection = new FilteredElementCollector(document_0).WherePasses(filter2).WherePasses(filter).Excluding(new List<ElementId> { element_0.Id })
						.ToElementIds();
				}
				LogHelper.Trace($"[CalculateFormwork] Id={element_0.Id} so neighbor tim thay = {collection?.Count ?? 0}");
				if (collection != null && collection.Count > 0)
				{
					foreach (ElementId item in collection)
					{
						Element element = document_0.GetElement(item);
						if (element == null)
						{
							continue;
						}
						LogHelper.Trace($"[CalculateFormwork] Id={element_0.Id} truoc GetSolid(neighbor Id={item})");
						Solid solid2 = cJxss9LYomW(element);
						LogHelper.Trace($"[CalculateFormwork] Id={element_0.Id} sau GetSolid(neighbor Id={item}) Volume={solid2?.Volume}");
						if (solid2 != null && solid2.Volume > 0.0)
						{
							LogHelper.Trace($"[CalculateFormwork] Id={element_0.Id} truoc CreateTransformed(neighbor Id={item})");
							Solid solid3 = SolidUtils.CreateTransformed(solid2, Transform.Identity);
							LogHelper.Trace($"[CalculateFormwork] Id={element_0.Id} sau CreateTransformed(neighbor Id={item})");
							if (solid3 != null && solid3.Volume > 0.0)
							{
								list.Add(solid3);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1($"[CalculateFormwork] Id={element_0.Id} Loi khi tim neighbor", ex);
			}
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			try
			{
				double double_1 = 0.02;
				LogHelper.Trace($"[CalculateFormwork] Id={element_0.Id} truoc FilterAndClassifyFaces");
				QO0ssTCnREp(solid, builtInCategory_, formworkResult2, list, double_1, int_0, list2, list3);
				LogHelper.Trace($"[CalculateFormwork] Id={element_0.Id} sau FilterAndClassifyFaces BottomArea={formworkResult2.BottomArea} SideArea={formworkResult2.SideArea}");
			}
			catch (Exception ex2)
			{
				LogHelper.dJPnYzDI6v1($"[CalculateFormwork] Id={element_0.Id} Loi trong FilterAndClassifyFaces", ex2);
				throw;
			}
			finally
			{
				foreach (Solid item2 in list)
				{
					item2?.Dispose();
				}
			}
			lCZssZT5bUe(formworkResult2, list2, list3);
			LogHelper.Trace($"[CalculateFormwork] KET THUC Id={element_0.Id} Total={formworkResult2.TotalArea}");
			return formworkResult2;
		}
		formworkResult2.Description = "Khong lay duoc hinh hoc (Solid rong)";
		return formworkResult2;
	}

	private static bool NU8ssNYGdXp(Face face_0, List<Solid> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return false;
		}
		BoundingBoxUV boundingBox = face_0.GetBoundingBox();
		UV uV = (boundingBox.Min + boundingBox.Max) * 0.5;
		XYZ xYZ = face_0.Evaluate(uV);
		XYZ xYZ2 = face_0.ComputeNormal(uV).Normalize();
		XYZ xyz_ = xYZ + xYZ2 * 0.02;
		foreach (Solid item in list_0)
		{
			if (KXQsscFxuy6(item, xyz_))
			{
				return true;
			}
		}
		return false;
	}

	private static bool KXQsscFxuy6(Solid solid_0, XYZ xyz_0)
	{
		try
		{
			double extrusionDist = 0.01;
			double num = 0.005;
			XYZ xYZ = new XYZ(xyz_0.X - num, xyz_0.Y - num, xyz_0.Z - num);
			XYZ xYZ2 = new XYZ(xyz_0.X + num, xyz_0.Y - num, xyz_0.Z - num);
			XYZ xYZ3 = new XYZ(xyz_0.X + num, xyz_0.Y + num, xyz_0.Z - num);
			XYZ xYZ4 = new XYZ(xyz_0.X - num, xyz_0.Y + num, xyz_0.Z - num);
			CurveLoop item = CurveLoop.Create(new List<Curve>
			{
				Line.CreateBound(xYZ, xYZ2),
				Line.CreateBound(xYZ2, xYZ3),
				Line.CreateBound(xYZ3, xYZ4),
				Line.CreateBound(xYZ4, xYZ)
			});
			List<CurveLoop> profileLoops = new List<CurveLoop> { item };
			LogHelper.Trace("[IsPointInsideSolid] truoc CreateExtrusionGeometry(tinyBox)");
			Solid solid = GeometryCreationUtilities.CreateExtrusionGeometry(profileLoops, XYZ.BasisZ, extrusionDist);
			if (solid == null)
			{
				return false;
			}
			LogHelper.Trace("[IsPointInsideSolid] truoc ExecuteBooleanOperation(Intersect)");
			Solid solid2 = BooleanOperationsUtils.ExecuteBooleanOperation(solid_0, solid, BooleanOperationsType.Intersect);
			LogHelper.Trace("[IsPointInsideSolid] sau ExecuteBooleanOperation(Intersect) - OK");
			bool result = solid2 != null && solid2.Volume > 0.0;
			solid.Dispose();
			solid2?.Dispose();
			return result;
		}
		catch (Exception ex)
		{
			LogHelper.Trace("[IsPointInsideSolid] Loi: " + ex.Message);
			return false;
		}
	}

	private static void QO0ssTCnREp(Solid solid_0, BuiltInCategory builtInCategory_0, FormworkResult formworkResult_0, List<Solid> list_0, double double_0, int int_0, List<string> list_1, List<string> list_2)
	{
		int num = 1;
		int num2 = 1;
		int num3 = 0;
		foreach (Face face in solid_0.Faces)
		{
			num3++;
			LogHelper.Trace($"[FilterAndClassifyFaces] Face #{num3} (Type={face.GetType().Name}) bat dau xu ly");
			XYZ xYZ = BvEss3OXsbl(face);
			bool flag = false;
			bool flag2 = false;
			if (builtInCategory_0 > BuiltInCategory.OST_StructuralFoundation)
			{
				if (builtInCategory_0 == BuiltInCategory.OST_Stairs)
				{
					if (xYZ.Z >= -0.1)
					{
						if (Math.Abs(xYZ.Z) < 0.5)
						{
							flag2 = true;
						}
					}
					else
					{
						flag = true;
					}
				}
				else
				{
					if (builtInCategory_0 != BuiltInCategory.OST_Floors)
					{
						if (builtInCategory_0 == BuiltInCategory.OST_Walls)
						{
							goto IL_01e6;
						}
						goto IL_024d;
					}
					if (xYZ.Z >= -0.1)
					{
						if (Math.Abs(xYZ.Z) < 0.5)
						{
							flag2 = true;
						}
					}
					else
					{
						flag = true;
					}
				}
				goto IL_01cc;
			}
			if (builtInCategory_0 != BuiltInCategory.OST_StructuralColumns)
			{
				if (builtInCategory_0 == BuiltInCategory.OST_StructuralFraming)
				{
					if (xYZ.Z >= -0.1)
					{
						if (Math.Abs(xYZ.Z) < 0.5)
						{
							flag2 = true;
						}
					}
					else
					{
						flag = true;
					}
					goto IL_01cc;
				}
				if (builtInCategory_0 != BuiltInCategory.OST_StructuralFoundation)
				{
					goto IL_024d;
				}
			}
			goto IL_01e6;
			IL_01cc:
			if (!flag && !flag2)
			{
				continue;
			}
			Solid solid = null;
			IList<CurveLoop> list = null;
			try
			{
				list = face.GetEdgesAsCurveLoops();
			}
			catch
			{
			}
			if (list != null && list.Count > 0 && face is PlanarFace)
			{
				try
				{
					LogHelper.Trace($"[FilterAndClassifyFaces] Face #{num3} truoc CreateExtrusionGeometry(faceSolid)");
					solid = GeometryCreationUtilities.CreateExtrusionGeometry(list, xYZ, double_0);
					LogHelper.Trace($"[FilterAndClassifyFaces] Face #{num3} sau CreateExtrusionGeometry(faceSolid) Volume={solid?.Volume}");
					if (solid != null && solid.Volume > 0.0)
					{
						int num4 = 0;
						foreach (Solid item in list_0)
						{
							num4++;
							try
							{
								Transform transform = Transform.CreateTranslation(-xYZ * 0.01);
								LogHelper.Trace($"[FilterAndClassifyFaces] Face #{num3} Neighbor #{num4} truoc CreateTransformed(movedNeighbor)");
								using (Solid object_ = SolidUtils.CreateTransformed(item, transform))
								{
									LogHelper.Trace($"[FilterAndClassifyFaces] Face #{num3} Neighbor #{num4} truoc SafeDifference");
									Solid solid2 = mYAssmFMcyv(solid, object_);
									LogHelper.Trace($"[FilterAndClassifyFaces] Face #{num3} Neighbor #{num4} sau SafeDifference Volume={solid2?.Volume}");
									if (solid != solid2)
									{
										solid.Dispose();
									}
									solid = solid2;
								}
								if (solid == null || !(solid.Volume > 1E-06))
								{
									break;
								}
								continue;
							}
							catch (Exception ex)
							{
								LogHelper.Trace($"[FilterAndClassifyFaces] Face #{num3} Neighbor #{num4} Loi: {ex.Message}");
								continue;
							}
						}
						if (!(solid != null) || !(solid.Volume > 1E-06))
						{
							continue;
						}
						double num5 = solid.Volume / double_0;
						if (!flag)
						{
							formworkResult_0.SideArea += num5 * 0.09290304;
							try
							{
								formworkResult_0.SideGeometries.Add(SolidUtils.Clone(solid));
							}
							catch (Exception ex2)
							{
								LogHelper.Trace("[FilterAndClassifyFaces] Loi CloneSolid(Side): " + ex2.Message);
							}
							list_2.Add($"Mat_Thanh_{num2++}({Math.Round(face.Area * 0.09290304, int_0)} m2)");
						}
						else
						{
							formworkResult_0.BottomArea += num5 * 0.09290304;
							try
							{
								formworkResult_0.BottomGeometries.Add(SolidUtils.Clone(solid));
							}
							catch (Exception ex3)
							{
								LogHelper.Trace("[FilterAndClassifyFaces] Loi CloneSolid(Bottom): " + ex3.Message);
							}
							list_1.Add($"Mat_Day_{num++}({Math.Round(face.Area * 0.09290304, int_0)} m2)");
						}
						solid.Dispose();
						solid = null;
						continue;
					}
				}
				catch
				{
				}
			}
			LogHelper.Trace($"[FilterAndClassifyFaces] Face #{num3} vao nhanh FALLBACK (khong phai PlanarFace hoac loi extrusion) - truoc IsFaceTouchingAnySolid");
			bool flag3 = NU8ssNYGdXp(face, list_0);
			LogHelper.Trace($"[FilterAndClassifyFaces] Face #{num3} sau IsFaceTouchingAnySolid = {flag3}");
			if (!flag3)
			{
				double num6 = face.Area * 0.09290304;
				if (!flag)
				{
					formworkResult_0.SideArea += num6;
					list_2.Add($"Mat_Thanh_{num2++}({Math.Round(num6, int_0)} m2)");
					if (!(solid != null))
					{
						try
						{
							LogHelper.Trace($"[FilterAndClassifyFaces] Face #{num3} FALLBACK truoc Triangulate(Side,face goc)");
							Mesh mesh = face.Triangulate();
							if (mesh != null)
							{
								formworkResult_0.SideGeometries.Add(mesh);
							}
						}
						catch (Exception ex4)
						{
							LogHelper.Trace($"[FilterAndClassifyFaces] Face #{num3} FALLBACK Triangulate(Side,face goc) loi: {ex4.Message}");
						}
					}
					else
					{
						try
						{
							formworkResult_0.SideGeometries.Add(SolidUtils.Clone(solid));
						}
						catch (Exception ex5)
						{
							LogHelper.Trace("[FilterAndClassifyFaces] FALLBACK Loi CloneSolid(Side): " + ex5.Message);
						}
						solid.Dispose();
						solid = null;
					}
				}
				else
				{
					formworkResult_0.BottomArea += num6;
					list_1.Add($"Mat_Day_{num++}({Math.Round(num6, int_0)} m2)");
					if (!(solid != null))
					{
						try
						{
							LogHelper.Trace($"[FilterAndClassifyFaces] Face #{num3} FALLBACK truoc Triangulate(Bottom,face goc)");
							Mesh mesh2 = face.Triangulate();
							if (mesh2 != null)
							{
								formworkResult_0.BottomGeometries.Add(mesh2);
							}
						}
						catch (Exception ex6)
						{
							LogHelper.Trace($"[FilterAndClassifyFaces] Face #{num3} FALLBACK Triangulate(Bottom,face goc) loi: {ex6.Message}");
						}
					}
					else
					{
						try
						{
							formworkResult_0.BottomGeometries.Add(SolidUtils.Clone(solid));
						}
						catch (Exception ex7)
						{
							LogHelper.Trace("[FilterAndClassifyFaces] FALLBACK Loi CloneSolid(Bottom): " + ex7.Message);
						}
						solid.Dispose();
						solid = null;
					}
				}
			}
			LogHelper.Trace($"[FilterAndClassifyFaces] Face #{num3} xu ly xong");
			continue;
			IL_01e6:
			if (Math.Abs(xYZ.Z) < 0.5)
			{
				flag2 = true;
			}
			goto IL_01cc;
			IL_024d:
			if (xYZ.Z >= -0.5)
			{
				if (Math.Abs(xYZ.Z) < 0.5)
				{
					flag2 = true;
				}
			}
			else
			{
				flag = true;
			}
			goto IL_01cc;
		}
		formworkResult_0.BottomArea = Math.Round(formworkResult_0.BottomArea, int_0);
		formworkResult_0.SideArea = Math.Round(formworkResult_0.SideArea, int_0);
	}

	private static XYZ BvEss3OXsbl(Face face_0)
	{
		BoundingBoxUV boundingBox = face_0.GetBoundingBox();
		UV point = (boundingBox.Min + boundingBox.Max) * 0.5;
		return face_0.ComputeNormal(point).Normalize();
	}

	private static void lCZssZT5bUe(FormworkResult formworkResult_0, List<string> list_0, List<string> list_1)
	{
		List<string> list = new List<string>();
		if (list_0.Count > 0)
		{
			list.Add("Day: " + string.Join(" + ", list_0) + $" = {formworkResult_0.BottomArea} m2");
		}
		if (list_1.Count > 0)
		{
			list.Add("Thanh/Ben: " + string.Join(" + ", list_1) + $" = {formworkResult_0.SideArea} m2");
		}
		if (list.Count != 0)
		{
			formworkResult_0.Description = string.Join("; ", list) + $". Tong = {formworkResult_0.TotalArea} m2";
		}
		else
		{
			formworkResult_0.Description = "Khong co be mat nao phu hop de lap van khuon";
		}
	}

	private static XYZ hVYssPnrF0D(Element element_0, object object_1)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				return (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
			}
		}
		catch
		{
		}
		if ((GeometryObject)object_1 != null)
		{
			try
			{
				double num = 0.0;
				double num2 = 0.0;
				double num3 = 0.0;
				int num4 = 0;
				foreach (Edge edge in ((Solid)object_1).Edges)
				{
					XYZ endPoint = edge.AsCurve().GetEndPoint(0);
					num += endPoint.X;
					num2 += endPoint.Y;
					num3 += endPoint.Z;
					num4++;
				}
				if (num4 > 0)
				{
					return new XYZ(num / (double)num4, num2 / (double)num4, num3 / (double)num4);
				}
			}
			catch
			{
			}
		}
		return XYZ.Zero;
	}

	internal static bool PHFfu1wHnqxZbRmKM13G()
	{
		return vrAVJ8wHVcmpJRuICs0v == null;
	}
}
