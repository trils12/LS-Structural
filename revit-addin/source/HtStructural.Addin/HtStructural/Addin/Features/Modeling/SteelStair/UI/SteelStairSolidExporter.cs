using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.SolidModel;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

public sealed class SteelStairSolidExporter
{
	private readonly Document P90eYyp7BS5;

	private ElementId AOheYSAr24h = ElementId.InvalidElementId;

	private static object K4httdQRsVvHMRmRnhI5;

	public SteelStairSolidExporter(Document document_1)
	{
		P90eYyp7BS5 = document_1 ?? throw new ArgumentNullException("document");
	}

	public static string INeeYZH0kdS(string string_0)
	{
		string text = string_0 ?? string.Empty;
		return "SS-" + ((text.Length <= 6) ? text : text.Substring(0, 6)) + " ";
	}

	public StairSolidExportResult Export(SteelStairDesign design, StairSolidModel model, double originX, double originY, double rotation)
	{
		if (design == null)
		{
			throw new ArgumentNullException("design");
		}
		if (model == null)
		{
			throw new ArgumentNullException("model");
		}
		StairSolidExportResult stairSolidExportResult = new StairSolidExportResult();
		stairSolidExportResult.Deleted = nMleYITC1XY(design.DesignId);
		AOheYSAr24h = tyZeYfK8FD3();
		double z = ((design.Levels.Count != 0) ? (design.Levels.Min((SteelStairLevel l) => l.ElevationMm) * 0.0032808398950131233) : 0.0);
		XYZ wq5JPcBu9Rd = new XYZ(Math.Cos(rotation), Math.Sin(rotation), 0.0);
		XYZ FKDJPTNp5PN = new XYZ(0.0 - Math.Sin(rotation), Math.Cos(rotation), 0.0);
		XYZ GK1JPNeteYn = new XYZ(originX, originY, z);
		DirectShapeLibrary directShapeLibrary = DirectShapeLibrary.GetDirectShapeLibrary(P90eYyp7BS5);
		string string_ = INeeYZH0kdS(design.DesignId);
		Dictionary<string, DirectShapeType> dictionary = new Dictionary<string, DirectShapeType>(StringComparer.Ordinal);
		List<ElementId> list = new List<ElementId>();
		foreach (IGrouping<string, StairPart> item in from p in model.Parts
			where p.Solids.Any((PartSolid s) => s.Faces.Count > 0)
			group p by (!string.IsNullOrEmpty(p.Mark)) ? p.Mark : ("#" + p.Id))
		{
			StairPart stairPart2 = item.First();
			ElementId elementId = gkJeYvMbAWG(stairPart2.Role);
			List<V3> list2 = eDjeY0NANLx(stairPart2);
			string text = null;
			DirectShapeType directShapeType = null;
			try
			{
				directShapeType = DOreYBQSZoE(string_, stairPart2, elementId);
				if (directShapeType != null)
				{
					dictionary[item.Key] = directShapeType;
					stairSolidExportResult.TypeCount++;
				}
			}
			catch (Exception ex)
			{
				stairSolidExportResult.Errors.Add(stairPart2.Mark + ": " + ex.Message);
			}
			foreach (StairPart item2 in item)
			{
				try
				{
					DirectShape directShape = DirectShape.CreateElement(P90eYyp7BS5, elementId);
					directShape.ApplicationId = "HtStructural.SteelStair";
					directShape.ApplicationDataId = design.DesignId + ":" + item2.Id;
					if (item2 == stairPart2 || list2.Count <= 0 || text == null || !ORheY2kcp97(list2, eDjeY0NANLx(item2), out var v3_))
					{
						IList<GeometryObject> list3 = MR7eYQrvhWt(item2, (V3 p) => GK1JPNeteYn + wq5JPcBu9Rd * (p.X * 0.0032808398950131233) + FKDJPTNp5PN * (p.Y * 0.0032808398950131233) + XYZ.BasisZ * (p.Z * 0.0032808398950131233), out var bool_);
						if (bool_)
						{
							stairSolidExportResult.MeshFallback++;
							if (stairSolidExportResult.MeshParts.Count < 10)
							{
								stairSolidExportResult.MeshParts.Add(item2.Mark + " " + item2.Spec + " (" + item2.Role.ToString() + ")");
							}
						}
						if (list3.Count == 0)
						{
							throw new InvalidOperationException("không dựng được hình");
						}
						directShape.SetShape(list3);
						if (item2 == stairPart2)
						{
							text = design.DesignId + ":" + item.Key;
							try
							{
								directShapeLibrary.AddDefinition(text, list3);
							}
							catch
							{
								text = null;
							}
						}
					}
					else
					{
						XYZ vector = wq5JPcBu9Rd * (v3_.X * 0.0032808398950131233) + FKDJPTNp5PN * (v3_.Y * 0.0032808398950131233) + XYZ.BasisZ * (v3_.Z * 0.0032808398950131233);
						directShape.SetShape(DirectShape.CreateGeometryInstance(P90eYyp7BS5, text, Transform.CreateTranslation(vector)));
						stairSolidExportResult.Reused++;
					}
					if (directShapeType != null)
					{
						directShape.SetTypeId(directShapeType.Id);
					}
					XujeYhLaLSt(directShape, design.DesignId, item2);
					list.Add(directShape.Id);
					stairSolidExportResult.Created++;
				}
				catch (Exception ex2)
				{
					stairSolidExportResult.Failed++;
					if (stairSolidExportResult.Errors.Count < 10)
					{
						stairSolidExportResult.Errors.Add((item2.Mark ?? item2.Id) + ": " + ex2.Message);
					}
				}
			}
		}
		KVweYPLSsM9(design, list, stairSolidExportResult, GK1JPNeteYn, wq5JPcBu9Rd);
		return stairSolidExportResult;
	}

	private void KVweYPLSsM9(SteelStairDesign steelStairDesign_0, List<ElementId> list_0, StairSolidExportResult qmxPZjeFzgJP11Tu7oU9_0, XYZ xyz_0, XYZ xyz_1)
	{
		if (list_0.Count < 2)
		{
			return;
		}
		try
		{
			List<ElementId> list = new List<ElementId>(list_0);
			try
			{
				SketchPlane sketchPlane = SketchPlane.Create(P90eYyp7BS5, Plane.CreateByNormalAndOrigin(XYZ.BasisZ, xyz_0));
				ModelCurve modelCurve = P90eYyp7BS5.Create.NewModelCurve(Line.CreateBound(xyz_0, xyz_0 + xyz_1 * 3.2808398950131235), sketchPlane);
				GraphicsStyle graphicsStyle = IqeeYR6xS8H();
				if (graphicsStyle != null)
				{
					modelCurve.LineStyle = graphicsStyle;
				}
				list.Add(modelCurve.Id);
			}
			catch (Exception ex)
			{
				qmxPZjeFzgJP11Tu7oU9_0.Errors.Add("Không tạo được nét đánh dấu vị trí: " + ex.Message);
			}
			Group obj = P90eYyp7BS5.Create.NewGroup(list);
			string text = (((steelStairDesign_0.DesignId ?? string.Empty).Length <= 6) ? steelStairDesign_0.DesignId : steelStairDesign_0.DesignId.Substring(0, 6));
			string text2 = hdbeYGPNeGG("HT Cầu thang thép - " + (steelStairDesign_0.Name ?? "Cầu thang") + " (" + text + ")");
			string text3 = text2;
			HashSet<string> hashSet = new HashSet<string>(from t in new FilteredElementCollector(P90eYyp7BS5).OfClass(typeof(GroupType))
				select t.Name, StringComparer.OrdinalIgnoreCase);
			int num = 2;
			while (hashSet.Contains(text3))
			{
				text3 = text2 + " " + num;
				num++;
			}
			try
			{
				obj.GroupType.Name = text3;
			}
			catch
			{
				text3 = obj.GroupType.Name;
			}
			F0jeYw9Ob3u(obj, BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS, "HT_STEEL_STAIR|" + steelStairDesign_0.DesignId + "|Group|");
			qmxPZjeFzgJP11Tu7oU9_0.GroupName = text3;
		}
		catch (Exception ex2)
		{
			qmxPZjeFzgJP11Tu7oU9_0.Errors.Add("Không gom được Group: " + ex2.Message);
		}
	}

	private GraphicsStyle IqeeYR6xS8H()
	{
		Category category = P90eYyp7BS5.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
		if (category != null)
		{
			foreach (Category subCategory in category.SubCategories)
			{
				if (subCategory.Id.HRlnAakAwKx() == -2000064L)
				{
					return subCategory.GetGraphicsStyle(GraphicsStyleType.Projection);
				}
			}
			return null;
		}
		return null;
	}

	private Line JNOeYJHVjKv(Group group_0)
	{
		foreach (ElementId memberId in group_0.GetMemberIds())
		{
			if (P90eYyp7BS5.GetElement(memberId) is ModelCurve { GeometryCurve: Line geometryCurve })
			{
				return geometryCurve;
			}
		}
		return null;
	}

	private IEnumerable<Group> hg7eYDJDBbv(string string_0)
	{
		string vqtJPlhfApw = "HT_STEEL_STAIR|" + string_0 + "|Group|";
		return new FilteredElementCollector(P90eYyp7BS5).OfClass(typeof(Group)).Cast<Group>().Where((Group g) =>
		{
			Parameter parameter = ((Element)g).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			object obj;
			if (parameter != null)
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_0026;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_0026;
			IL_0026:
			return ((string)obj).StartsWith(vqtJPlhfApw, StringComparison.Ordinal);
		});
	}

	public StairMoveResult RYleYbi9128(string string_0, double double_0, double double_1, double double_2)
	{
		Group obj = hg7eYDJDBbv(string_0).FirstOrDefault();
		Line line = ((obj != null) ? JNOeYJHVjKv(obj) : null);
		if (!(line == null))
		{
			XYZ endPoint = line.GetEndPoint(0);
			XYZ endPoint2 = line.GetEndPoint(1);
			double num = Math.IEEERemainder(Math.Atan2(endPoint2.Y - endPoint.Y, endPoint2.X - endPoint.X) - double_2, Math.PI * 2.0);
			double num2 = endPoint.X - double_0;
			double num3 = endPoint.Y - double_1;
			double num4 = Math.Sqrt(num2 * num2 + num3 * num3) / 0.0032808398950131233;
			if (num4 >= 0.5 || !(Math.Abs(num) < 1E-06))
			{
				return new StairMoveResult
				{
					OriginXInternal = endPoint.X,
					OriginYInternal = endPoint.Y,
					RotationRad = double_2 + num,
					MovedMm = num4,
					RotatedDeg = num * 180.0 / Math.PI
				};
			}
			return null;
		}
		return null;
	}

	private ElementId gkJeYvMbAWG(StairPartRole stairPartRole_0)
	{
		BuiltInCategory categoryId;
		switch (stairPartRole_0)
		{
		case StairPartRole.BasePlate:
		case StairPartRole.CapPlate:
		case StairPartRole.EndPlate:
		case StairPartRole.FinPlate:
		case StairPartRole.StringerBasePlate:
		case StairPartRole.PostBasePlate:
		case StairPartRole.BentCleat:
		case StairPartRole.BentSeat:
		case StairPartRole.BraceGusset:
		case StairPartRole.SplicePlate:
		case StairPartRole.EmbedPlate:
		case StairPartRole.SlabSeat:
			categoryId = BuiltInCategory.OST_StructConnectionPlates;
			break;
		case StairPartRole.EdgeBeam:
		case StairPartRole.OuterBeam:
		case StairPartRole.InnerBeam:
		case StairPartRole.MidBeam:
		case StairPartRole.Stringer:
		case StairPartRole.Brace:
			categoryId = BuiltInCategory.OST_StructuralFraming;
			break;
		default:
			categoryId = BuiltInCategory.OST_GenericModel;
			break;
		case StairPartRole.Bolt:
		case StairPartRole.AnchorBolt:
		case StairPartRole.ChemAnchor:
			categoryId = BuiltInCategory.OST_StructConnectionBolts;
			break;
		case StairPartRole.Column:
			categoryId = BuiltInCategory.OST_StructuralColumns;
			break;
		}
		ElementId elementId = new ElementId(categoryId);
		try
		{
			if (DirectShape.IsValidCategoryId(elementId, P90eYyp7BS5))
			{
				return elementId;
			}
		}
		catch
		{
		}
		return new ElementId(BuiltInCategory.OST_GenericModel);
	}

	private DirectShapeType DOreYBQSZoE(string string_0, StairPart stairPart_0, ElementId elementId_1)
	{
		string string_1 = string_0 + (string.IsNullOrEmpty(stairPart_0.Mark) ? stairPart_0.Id : stairPart_0.Mark) + ((!string.IsNullOrEmpty(stairPart_0.Spec)) ? (" - " + stairPart_0.Spec) : string.Empty);
		string_1 = hdbeYGPNeGG(string_1);
		DirectShapeType directShapeType = DirectShapeType.Create(P90eYyp7BS5, string_1, elementId_1);
		F0jeYw9Ob3u(directShapeType, BuiltInParameter.ALL_MODEL_DESCRIPTION, stairPart_0.Name);
		F0jeYw9Ob3u(directShapeType, BuiltInParameter.ALL_MODEL_TYPE_COMMENTS, stairPart_0.Spec + "; " + stairPart_0.MassKg.ToString("0.0", CultureInfo.InvariantCulture) + " kg/chi tiết");
		F0jeYw9Ob3u(directShapeType, BuiltInParameter.WINDOW_TYPE_ID, stairPart_0.Mark);
		return directShapeType;
	}

	private static string hdbeYGPNeGG(string string_0)
	{
		char[] array = new char[13]
		{
			'{', '}', '[', ']', '|', ';', '<', '>', '?', '`',
			'~', ':', '\\'
		};
		foreach (char oldChar in array)
		{
			string_0 = string_0.Replace(oldChar, '_');
		}
		if (string_0.Length > 120)
		{
			return string_0.Substring(0, 120);
		}
		return string_0;
	}

	private static void XujeYhLaLSt(Element element_0, string string_0, StairPart stairPart_0)
	{
		string string_1 = $"{"HT_STEEL_STAIR|"}{string_0}|{stairPart_0.Role}|S{stairPart_0.StoryIndex}|F{stairPart_0.FlightIndex}";
		F0jeYw9Ob3u(element_0, BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS, string_1);
		F0jeYw9Ob3u(element_0, BuiltInParameter.DOOR_NUMBER, stairPart_0.Mark);
	}

	private static void F0jeYw9Ob3u(Element element_0, BuiltInParameter builtInParameter_0, string string_0)
	{
		Parameter parameter = element_0?.get_Parameter(builtInParameter_0);
		if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.String)
		{
			parameter.Set(string_0 ?? string.Empty);
		}
	}

	private IList<GeometryObject> MR7eYQrvhWt(StairPart stairPart_0, Func<V3, XYZ> func_0, out bool bool_0)
	{
		bool_0 = false;
		List<GeometryObject> list = new List<GeometryObject>();
		foreach (PartSolid solid in stairPart_0.Solids)
		{
			if (solid.Faces.Count == 0)
			{
				continue;
			}
			IList<GeometryObject> list2 = null;
			double[] array = new double[4] { 1.0, 0.85, 1.5, 2.0 };
			foreach (double double_ in array)
			{
				list2 = O11eY6IYSr7(solid, double_, func_0);
				if (list2 != null)
				{
					break;
				}
			}
			if (list2 == null)
			{
				list2 = HVeeYrmx99y(solid, func_0, out var _);
				bool_0 = true;
			}
			if (list2 != null)
			{
				list.AddRange(list2);
			}
		}
		return list;
	}

	private IList<GeometryObject> O11eY6IYSr7(PartSolid partSolid_0, double double_0, Func<V3, XYZ> func_0)
	{
		try
		{
			TessellatedShapeBuilder tessellatedShapeBuilder = new TessellatedShapeBuilder();
			tessellatedShapeBuilder.OpenConnectedFaceSet(isSolid: true);
			int unmerged;
			foreach (SolidFaceMerger.lqenSnJNLLBDw6VWfrCa item in SolidFaceMerger.Merge(partSolid_0, double_0, out unmerged))
			{
				List<IList<XYZ>> list = new List<IList<XYZ>>();
				foreach (List<V3> loop in item.Loops)
				{
					List<XYZ> list2 = SgyeYX27oTS(loop, func_0);
					if (list2.Count >= 3)
					{
						list.Add(list2);
					}
				}
				if (list.Count > 0)
				{
					tessellatedShapeBuilder.AddFace(new TessellatedFace(list, AOheYSAr24h));
				}
			}
			tessellatedShapeBuilder.CloseConnectedFaceSet();
			tessellatedShapeBuilder.Target = TessellatedShapeBuilderTarget.Solid;
			tessellatedShapeBuilder.Fallback = TessellatedShapeBuilderFallback.Abort;
			tessellatedShapeBuilder.Build();
			TessellatedShapeBuilderResult buildResult = tessellatedShapeBuilder.GetBuildResult();
			if (buildResult.Outcome == TessellatedShapeBuilderOutcome.Solid)
			{
				IList<GeometryObject> geometricalObjects = buildResult.GetGeometricalObjects();
				return (geometricalObjects.Count <= 0) ? null : geometricalObjects;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private IList<GeometryObject> HVeeYrmx99y(PartSolid partSolid_0, Func<V3, XYZ> func_0, out bool bool_0)
	{
		TessellatedShapeBuilder tessellatedShapeBuilder = new TessellatedShapeBuilder();
		tessellatedShapeBuilder.OpenConnectedFaceSet(isSolid: true);
		foreach (SolidFace face in partSolid_0.Faces)
		{
			List<XYZ> list = SgyeYX27oTS(face.Vertices, func_0);
			if (list.Count >= 3)
			{
				tessellatedShapeBuilder.AddFace(new TessellatedFace(list, AOheYSAr24h));
			}
		}
		tessellatedShapeBuilder.CloseConnectedFaceSet();
		tessellatedShapeBuilder.Target = TessellatedShapeBuilderTarget.AnyGeometry;
		tessellatedShapeBuilder.Fallback = TessellatedShapeBuilderFallback.Mesh;
		tessellatedShapeBuilder.Build();
		TessellatedShapeBuilderResult buildResult = tessellatedShapeBuilder.GetBuildResult();
		bool_0 = buildResult.Outcome != TessellatedShapeBuilderOutcome.Solid;
		return buildResult.GetGeometricalObjects();
	}

	private static List<XYZ> SgyeYX27oTS(IList<V3> ilist_0, Func<V3, XYZ> func_0)
	{
		List<XYZ> list = new List<XYZ>(ilist_0.Count);
		foreach (V3 item in ilist_0)
		{
			XYZ xYZ = func_0(item);
			if (list.Count == 0 || !list[list.Count - 1].IsAlmostEqualTo(xYZ))
			{
				list.Add(xYZ);
			}
		}
		if (list.Count > 1 && list[0].IsAlmostEqualTo(list[list.Count - 1]))
		{
			list.RemoveAt(list.Count - 1);
		}
		return list;
	}

	private static List<V3> eDjeY0NANLx(StairPart stairPart_0)
	{
		List<V3> list = new List<V3>();
		foreach (PartSolid solid in stairPart_0.Solids)
		{
			foreach (SolidFace face in solid.Faces)
			{
				list.AddRange(face.Vertices);
			}
		}
		return list;
	}

	private static bool ORheY2kcp97(List<V3> list_0, List<V3> list_1, out V3 v3_0)
	{
		v3_0 = new V3(0.0, 0.0, 0.0);
		if (list_0.Count == 0 || list_0.Count != list_1.Count)
		{
			return false;
		}
		v3_0 = list_1[0] - list_0[0];
		for (int i = 0; i < list_0.Count; i++)
		{
			V3 v = list_1[i] - list_0[i] - v3_0;
			if (!(Math.Abs(v.X) <= 0.5) || Math.Abs(v.Y) > 0.5 || !(Math.Abs(v.Z) <= 0.5))
			{
				return false;
			}
		}
		return true;
	}

	private ElementId tyZeYfK8FD3()
	{
		Material? material = new FilteredElementCollector(P90eYyp7BS5).OfClass(typeof(Material)).Cast<Material>().FirstOrDefault((Material m) => (m.Name ?? string.Empty).IndexOf("steel", StringComparison.OrdinalIgnoreCase) >= 0 || (m.Name ?? string.Empty).IndexOf("thép", StringComparison.OrdinalIgnoreCase) >= 0 || (m.Name ?? string.Empty).IndexOf("thep", StringComparison.OrdinalIgnoreCase) >= 0);
		object obj;
		if (material == null)
		{
			obj = null;
		}
		else
		{
			obj = material.Id;
			if (obj != null)
			{
				goto IL_0058;
			}
		}
		obj = ElementId.InvalidElementId;
		goto IL_0058;
		IL_0058:
		return (ElementId)obj;
	}

	internal int nMleYITC1XY(string string_0)
	{
		string value = "HT_STEEL_STAIR|" + string_0 + "|";
		int num = 0;
		List<Group> list = hg7eYDJDBbv(string_0).ToList();
		List<ElementId> source = (from g in list
			select g.GetTypeId() into t
			where t != ElementId.InvalidElementId
			select t).Distinct().ToList();
		if (list.Count > 0)
		{
			try
			{
				num += P90eYyp7BS5.Delete(list.Select((Group g) => g.Id).ToList()).Count;
			}
			catch
			{
			}
			List<ElementId> list2 = source.Where((ElementId t) => P90eYyp7BS5.GetElement(t) != null).ToList();
			if (list2.Count > 0)
			{
				try
				{
					num += P90eYyp7BS5.Delete(list2).Count;
				}
				catch
				{
				}
			}
		}
		List<ElementId> list3 = new List<ElementId>();
		foreach (DirectShape item in new FilteredElementCollector(P90eYyp7BS5).OfClass(typeof(DirectShape)).Cast<DirectShape>())
		{
			Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			object obj3;
			if (parameter != null)
			{
				obj3 = parameter.AsString();
				if (obj3 != null)
				{
					goto IL_00bc;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = string.Empty;
			goto IL_00bc;
			IL_00bc:
			if (((string)obj3).StartsWith(value, StringComparison.Ordinal) || (item.ApplicationDataId ?? string.Empty).StartsWith(string_0 + ":", StringComparison.Ordinal))
			{
				list3.Add(item.Id);
			}
		}
		if (list3.Count > 0)
		{
			num += P90eYyp7BS5.Delete(list3).Count;
		}
		string vEoJPmFqqJh = INeeYZH0kdS(string_0);
		List<ElementId> list4 = (from DirectShapeType t in new FilteredElementCollector(P90eYyp7BS5).OfClass(typeof(DirectShapeType))
			where (t.Name ?? string.Empty).StartsWith(vEoJPmFqqJh, StringComparison.Ordinal)
			select t.Id).ToList();
		if (list4.Count > 0)
		{
			try
			{
				num += P90eYyp7BS5.Delete(list4).Count;
			}
			catch
			{
			}
		}
		return num;
	}

	internal static bool AUCoyAQRHJ3NCOh5Vjnr()
	{
		return K4httdQRsVvHMRmRnhI5 == null;
	}
}
