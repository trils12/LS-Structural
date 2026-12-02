using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.DB.Structure.StructuralSections;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

using Parameter = Autodesk.Revit.DB.Parameter;

public class RevitFemModelReader
{
	private static double lIdN4yrldY1;

	internal static object Olr2tq6pldZKFQI1ehQx;

	private static Dictionary<int, int> lGbN4RG7Kl1(List<AnalyticalMember> list_0, List<string> list_1)
	{
		List<VirtualBeamBuilder.zhd7liGblMDnc8ECOgGq> list = new List<VirtualBeamBuilder.zhd7liGblMDnc8ECOgGq>();
		foreach (AnalyticalMember item in list_0)
		{
			try
			{
				if (item.StructuralRole == AnalyticalStructuralRole.StructuralRoleColumn)
				{
					continue;
				}
				Curve curve = item.GetCurve();
				if (!(curve is Line))
				{
					continue;
				}
				Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
				object obj;
				if (parameter != null)
				{
					obj = parameter.AsString();
					if (obj != null)
					{
						goto IL_0051;
					}
				}
				else
				{
					obj = null;
				}
				obj = string.Empty;
				goto IL_0051;
				IL_0051:
				bool bool_ = string.Equals(((string)obj).Trim(), "HT_NoneBeam", StringComparison.OrdinalIgnoreCase);
				list.Add(new VirtualBeamBuilder.zhd7liGblMDnc8ECOgGq(item.Id.bqynAg4Pog4(), bool_, Position(curve.GetEndPoint(0)), Position(curve.GetEndPoint(1))));
			}
			catch
			{
			}
		}
		VirtualBeamBuilder.Result result = VirtualBeamBuilder.Fu2N7s30YPV(list);
		list_1.AddRange(result.Notes);
		return result.Redirect;
	}

	private static string UvuN4JZlqUJ(string string_0, int int_0, HtVec htVec_0, HtVec htVec_1, HtVec htVec_2)
	{
		string text = f25N4rYv1d8(htVec_0);
		string text2 = f25N4rYv1d8(htVec_1);
		if (string.CompareOrdinal(text, text2) > 0)
		{
			string text3 = text;
			text = text2;
			text2 = text3;
		}
		return $"{string_0}|{int_0}|{text}|{text2}|{Math.Round(htVec_2.X, 2)};{Math.Round(htVec_2.Y, 2)};{Math.Round(htVec_2.Z, 2)}";
	}

	private static HtVec Position(XYZ p)
	{
		return new HtVec(t4fN4DjKn4k(p.X), t4fN4DjKn4k(p.Y), t4fN4DjKn4k(p.Z) - lIdN4yrldY1);
	}

	private static HtVec Direction(XYZ p)
	{
		return new HtVec(p.X, p.Y, p.Z);
	}

	private static double t4fN4DjKn4k(double double_1)
	{
		return UnitUtils.ConvertFromInternalUnits(double_1, UnitTypeId.Meters);
	}

	private static HtVec hnCN4bbGdIN(XYZ xyz_0, ForgeTypeId forgeTypeId_0)
	{
		return new HtVec(UnitUtils.ConvertFromInternalUnits(xyz_0.X, forgeTypeId_0), UnitUtils.ConvertFromInternalUnits(xyz_0.Y, forgeTypeId_0), UnitUtils.ConvertFromInternalUnits(xyz_0.Z, forgeTypeId_0));
	}

	private static List<HtVec> PrnN4vS7VIK(CurveLoop curveLoop_0)
	{
		List<HtVec> list = new List<HtVec>();
		foreach (Curve item in curveLoop_0)
		{
			if (!(item is Line))
			{
				IList<XYZ> list2 = item.Tessellate();
				if (list2 == null || list2.Count <= 1)
				{
					list.Add(Position(item.GetEndPoint(0)));
					continue;
				}
				for (int i = 0; i < list2.Count - 1; i++)
				{
					list.Add(Position(list2[i]));
				}
			}
			else
			{
				list.Add(Position(item.GetEndPoint(0)));
			}
		}
		if (list.Count < 3)
		{
			throw new InvalidOperationException("Biên mặt có ít hơn 3 đỉnh.");
		}
		return list;
	}

	private static (double, double, double) tdoN4ByxbIU(Document document_0, ElementId elementId_0, object object_1)
	{
		double item = 30000000.0;
		double item2 = 0.2;
		double num = 25.0;
		if (elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return (item, item2, num);
		}
		if (document_0.GetElement(elementId_0) is Material material)
		{
			string text = material.Name.ToUpperInvariant();
			if (!text.Contains("B15"))
			{
				if (text.Contains("B20") || text.Contains("M250"))
				{
					item = 27500000.0;
				}
				else if (text.Contains("B22.5") || text.Contains("B22,5") || text.Contains("M300"))
				{
					item = 28500000.0;
				}
				else if (text.Contains("B25") || text.Contains("M350"))
				{
					item = 30000000.0;
				}
				else if (text.Contains("B30") || text.Contains("M400"))
				{
					item = 32500000.0;
				}
				else if (text.Contains("B35") || text.Contains("M450"))
				{
					item = 34500000.0;
				}
				else if (text.Contains("B40") || text.Contains("M500"))
				{
					item = 36000000.0;
				}
			}
			else
			{
				item = 24000000.0;
			}
			if (material.StructuralAssetId != ElementId.InvalidElementId && document_0.GetElement(material.StructuralAssetId) is PropertySetElement propertySetElement)
			{
				try
				{
					using StructuralAsset structuralAsset = propertySetElement.GetStructuralAsset();
					if (structuralAsset != null && structuralAsset.Behavior == StructuralBehavior.Isotropic)
					{
						double num2 = UnitUtils.ConvertFromInternalUnits(structuralAsset.YoungModulus.X, UnitTypeId.KilonewtonsPerSquareMeter);
						double x = structuralAsset.PoissonRatio.X;
						double num3 = UnitUtils.ConvertFromInternalUnits(structuralAsset.Density, UnitTypeId.KilogramsPerCubicMeter) * 9.80665 / 1000.0;
						if (num2 > 0.0 && x > -1.0 && x < 0.5 && num3 >= 0.0)
						{
							return (num2, x, (num3 <= 0.0) ? num : num3);
						}
					}
				}
				catch
				{
				}
			}
			return (item, item2, num);
		}
		return (item, item2, num);
	}

	private static XYZ Global(Document doc, LoadBase load, XYZ value)
	{
		if (load.OrientTo == LoadOrientTo.Project)
		{
			return value;
		}
		if (load.OrientTo != LoadOrientTo.HostLocalCoordinateSystem)
		{
			if (load.OrientTo != LoadOrientTo.WorkPlane || !(doc.GetElement(load.WorkPlaneId) is SketchPlane sketchPlane))
			{
				return value;
			}
			using Plane plane = sketchPlane.GetPlane();
			return plane.XVec * value.X + plane.YVec * value.Y + plane.Normal * value.Z;
		}
		Element element = doc.GetElement(load.HostElementId);
		if (!(element is AnalyticalElement analyticalElement))
		{
			if (element is Instance instance)
			{
				return instance.GetTotalTransform().OfVector(value);
			}
			return value;
		}
		return analyticalElement.GetTransform().OfVector(value);
	}

	private static double VakN4GavnJ0(HtVec htVec_0, HtVec htVec_1, HtVec htVec_2)
	{
		HtVec htVec = htVec_2 - htVec_1;
		HtVec htVec2 = htVec_0 - htVec_1;
		double num = htVec.Dot(htVec);
		if (num >= 1E-08)
		{
			double val = htVec2.Dot(htVec) / num;
			val = Math.Max(0.0, Math.Min(1.0, val));
			HtVec htVec3 = htVec_1 + htVec * val;
			return (htVec_0 - htVec3).Length;
		}
		return (htVec_0 - htVec_1).Length;
	}

	private static double D6JN4h4UNko(Element element_0, params string[] names)
	{
		if (element_0 == null)
		{
			return 0.0;
		}
		int num = 0;
		double num2;
		while (true)
		{
			if (num < names.Length)
			{
				string name = names[num];
				Parameter parameter = element_0.LookupParameter(name);
				if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
				{
					num2 = t4fN4DjKn4k(parameter.AsDouble());
					if (num2 > 0.0)
					{
						break;
					}
				}
				num++;
				continue;
			}
			return 0.0;
		}
		return num2;
	}

	private static double wwXN4wQtADY(Element element_0, params BuiltInParameter[] bips)
	{
		if (element_0 == null)
		{
			return 0.0;
		}
		int num = 0;
		double num2;
		while (true)
		{
			if (num < bips.Length)
			{
				BuiltInParameter parameterId = bips[num];
				Parameter parameter = element_0.get_Parameter(parameterId);
				if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
				{
					num2 = t4fN4DjKn4k(parameter.AsDouble());
					if (num2 > 0.0)
					{
						break;
					}
				}
				num++;
				continue;
			}
			return 0.0;
		}
		return num2;
	}

	public bool rrLN4Qq8uRp(UIDocument uidocument_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, out string string_0)
	{
		string_0 = "";
		try
		{
			Document document = uidocument_0.Document;
			FemSolverModel femSolverModel2 = new FemSolverModel();
			List<HtBeam> list = new List<HtBeam>();
			List<HtColumn> list2 = new List<HtColumn>();
			List<HtSlab> list3 = new List<HtSlab>();
			lIdN4yrldY1 = 0.0;
			try
			{
				BasePoint projectBasePoint = BasePoint.GetProjectBasePoint(document);
				if (projectBasePoint != null)
				{
					lIdN4yrldY1 = t4fN4DjKn4k(projectBasePoint.Position.Z);
				}
			}
			catch
			{
			}
			List<Level> list4 = (from Level l in new FilteredElementCollector(document).OfClass(typeof(Level))
				orderby l.Elevation
				select l).ToList();
			if (!(Math.Abs(lIdN4yrldY1) >= 1E-06) && list4.Count > 0)
			{
				lIdN4yrldY1 = t4fN4DjKn4k(list4[0].ProjectElevation - list4[0].Elevation);
			}
			List<HtLevel> pGRGfQk0TwU = list4.Select((Level l, int i) => new HtLevel
			{
				Id = i,
				RevitId = l.Id.bqynAg4Pog4(),
				Name = l.Name,
				Elevation = t4fN4DjKn4k(l.Elevation),
				DisplayElevation = t4fN4DjKn4k(l.Elevation),
				StoryIndex = i
			}).ToList();
			List<HtGridLine> HuTGf6tiDEc = new List<HtGridLine>();
			foreach (Grid item7 in new FilteredElementCollector(document).OfClass(typeof(Grid)))
			{
				if (item7.Curve is Line line)
				{
					HtVec htVec = Position(line.GetEndPoint(0));
					HtVec htVec2 = Position(line.GetEndPoint(1));
					HuTGf6tiDEc.Add(new HtGridLine
					{
						Id = item7.Id.bqynAg4Pog4(),
						Name = item7.Name,
						X1 = htVec.X,
						X2 = htVec2.X,
						Y1 = htVec.Y,
						Y2 = htVec2.Y,
						Direction = ((Math.Abs(htVec2.X - htVec.X) < Math.Abs(htVec2.Y - htVec.Y)) ? "Y" : "X")
					});
				}
			}
			List<string> list5 = new List<string>();
			AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(document);
			foreach (AnalyticalPanel iHjGfFBtCi4 in new FilteredElementCollector(document).OfClass(typeof(AnalyticalPanel)))
			{
				try
				{
					if (iHjGfFBtCi4.AnalyzeAs != AnalyzeAs.NotForAnalysis)
					{
						if (iHjGfFBtCi4.AnalyzeAs == AnalyzeAs.SlabOneWay)
						{
							femSolverModel2.Warnings.Add($"Tấm {iHjGfFBtCi4.Id.bqynAg4Pog4()}: Sàn một phương được quy đổi sang phần tử vỏ 2 phương.");
						}
					}
					else
					{
						femSolverModel2.Warnings.Add($"Tấm {iHjGfFBtCi4.Id.bqynAg4Pog4()}: Tham số Analyze As là Not For Analysis; tự động đưa vào mô hình tính FEM.");
					}
					(double, double, double) tuple = tdoN4ByxbIU(document, iHjGfFBtCi4.MaterialId, $"Tấm {iHjGfFBtCi4.Id.bqynAg4Pog4()}");
					using CurveLoop curveLoop_ = iHjGfFBtCi4.GetOuterContour();
					double num = t4fN4DjKn4k(iHjGfFBtCi4.Thickness);
					if (!(num > 0.0))
					{
						num = 0.1;
					}
					FemPanel femPanel2 = new FemPanel
					{
						Id = iHjGfFBtCi4.Id.bqynAg4Pog4(),
						Name = iHjGfFBtCi4.Name,
						Uq3NS2pXvGq = PrnN4vS7VIK(curveLoop_),
						Thickness = num,
						E = tuple.Item1,
						Nu = tuple.Item2,
						B0yNSI3XRve = tuple.Item3
					};
					foreach (ElementId analyticalOpeningsId in iHjGfFBtCi4.GetAnalyticalOpeningsIds())
					{
						if (document.GetElement(analyticalOpeningsId) is AnalyticalOpening analyticalOpening)
						{
							using CurveLoop curveLoop_2 = analyticalOpening.GetOuterContour();
							femPanel2.Ux9NSfne4ph.Add(PrnN4vS7VIK(curveLoop_2));
						}
					}
					femPanel2.Story = ((!(iHjGfFBtCi4.LevelId != ElementId.InvalidElementId)) ? null : pGRGfQk0TwU.FirstOrDefault((HtLevel l) => l.RevitId == iHjGfFBtCi4.LevelId.bqynAg4Pog4()))?.StoryIndex ?? q8YN4XxHwpx(femPanel2.Uq3NS2pXvGq.Average((HtVec v) => v.Z));
					femSolverModel2.Panels.Add(femPanel2);
					list3.Add(new HtSlab
					{
						Id = femPanel2.Id,
						RevitId = femPanel2.Id,
						Name = femPanel2.Name,
						Bay = femPanel2.Id,
						Story = femPanel2.Story,
						Thickness = femPanel2.Thickness,
						E = femPanel2.E,
						Boundary = femPanel2.Uq3NS2pXvGq,
						Holes = femPanel2.Ux9NSfne4ph,
						X1 = femPanel2.Uq3NS2pXvGq.Min((HtVec v) => v.X),
						X2 = femPanel2.Uq3NS2pXvGq.Max((HtVec v) => v.X),
						Y1 = femPanel2.Uq3NS2pXvGq.Min((HtVec v) => v.Y),
						Y2 = femPanel2.Uq3NS2pXvGq.Max((HtVec v) => v.Y)
					});
				}
				catch (Exception ex)
				{
					list5.Add($"Tấm {iHjGfFBtCi4.Id.bqynAg4Pog4()}: {ex.Message}");
				}
			}
			List<AnalyticalMember> list6 = new FilteredElementCollector(document).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>().ToList();
			string[] names = new string[10] { "b", "Width", "B", "w", "Width/Diameter", "Bề rộng", "Rộng", "Chiều rộng", "b dầm", "b cột" };
			string[] names2 = new string[9] { "h", "Height", "H", "d", "Chiều cao", "Cao", "h dầm", "h cột", "Depth" };
			string[] names3 = new string[6] { "Diameter", "d", "D", "r", "Radius", "Đường kính" };
			ElementId elementId = ElementId.InvalidElementId;
			foreach (AnalyticalMember item8 in list6)
			{
				if (item8.StructuralRole != AnalyticalStructuralRole.StructuralRoleBeam)
				{
					continue;
				}
				if (!(item8.MaterialId != ElementId.InvalidElementId))
				{
					if (analyticalToPhysicalAssociationManager == null)
					{
						continue;
					}
					ISet<ElementId> associatedElementIds = analyticalToPhysicalAssociationManager.GetAssociatedElementIds(item8.Id);
					if (associatedElementIds != null && associatedElementIds.Count > 0 && document.GetElement(associatedElementIds.First()) is FamilyInstance familyInstance)
					{
						Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
						if (parameter != null && parameter.HasValue && parameter.AsElementId() != ElementId.InvalidElementId)
						{
							elementId = parameter.AsElementId();
							break;
						}
					}
					continue;
				}
				elementId = item8.MaterialId;
				break;
			}
			if (elementId == ElementId.InvalidElementId)
			{
				FamilyInstance familyInstance2 = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>()
					.FirstOrDefault();
				if (familyInstance2 != null)
				{
					Parameter parameter2 = ((Element)familyInstance2).get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
					if (parameter2 != null && parameter2.HasValue)
					{
						elementId = parameter2.AsElementId();
					}
				}
			}
			Dictionary<int, int> dictionary = lGbN4RG7Kl1(list6, femSolverModel2.Warnings);
			foreach (AnalyticalMember uxUGImyVutP in list6)
			{
				try
				{
					if (dictionary.ContainsKey(uxUGImyVutP.Id.bqynAg4Pog4()))
					{
						continue;
					}
					if (uxUGImyVutP.AnalyzeAs == AnalyzeAs.NotForAnalysis)
					{
						femSolverModel2.Warnings.Add($"Thanh {uxUGImyVutP.Id.bqynAg4Pog4()}: Tham số Analyze As là Not For Analysis; tự động đưa vào mô hình tính FEM.");
					}
					Curve curve = uxUGImyVutP.GetCurve();
					List<(HtVec, HtVec)> list7 = new List<(HtVec, HtVec)>();
					if (!(curve is Line line2))
					{
						IList<XYZ> list8 = curve.Tessellate();
						if (list8 == null || list8.Count < 2)
						{
							list7.Add((Position(curve.GetEndPoint(0)), Position(curve.GetEndPoint(1))));
						}
						else
						{
							for (int num2 = 0; num2 < list8.Count - 1; num2++)
							{
								HtVec htVec3 = Position(list8[num2]);
								HtVec htVec4 = Position(list8[num2 + 1]);
								if (!((htVec4 - htVec3).Length < 0.002))
								{
									list7.Add((htVec3, htVec4));
								}
							}
						}
					}
					else
					{
						list7.Add((Position(line2.GetEndPoint(0)), Position(line2.GetEndPoint(1))));
					}
					if (list7.Count == 0)
					{
						throw new InvalidOperationException("Thanh có chiều dài bằng 0.");
					}
					HtVec TMpGITFjCHN = list7[0].Item1;
					HtVec item = list7.Last().Item2;
					double length = (item - TMpGITFjCHN).Length;
					double num3 = ((length <= 0.0001) ? 0.0 : (Math.Abs(item.Z - TMpGITFjCHN.Z) / length));
					bool flag = uxUGImyVutP.StructuralRole == AnalyticalStructuralRole.StructuralRoleBeam || num3 < 0.5;
					bool flag2 = uxUGImyVutP.StructuralRole == AnalyticalStructuralRole.StructuralRoleColumn || (num3 > 0.8 && !flag);
					double num4 = 0.0;
					double num5 = 0.0;
					FamilySymbol familySymbol = ((uxUGImyVutP.SectionTypeId != ElementId.InvalidElementId) ? (document.GetElement(uxUGImyVutP.SectionTypeId) as FamilySymbol) : null);
					FamilyInstance e0yGI3untUV = null;
					if (analyticalToPhysicalAssociationManager != null)
					{
						ISet<ElementId> associatedElementIds2 = analyticalToPhysicalAssociationManager.GetAssociatedElementIds(uxUGImyVutP.Id);
						if (associatedElementIds2 != null && associatedElementIds2.Count > 0 && document.GetElement(associatedElementIds2.First()) is FamilyInstance familyInstance3)
						{
							bool flag3 = familyInstance3.Category != null && familyInstance3.Category.Id.bqynAg4Pog4() == -2001330;
							if (!(flag & flag3))
							{
								e0yGI3untUV = familyInstance3;
								if (familySymbol == null)
								{
									familySymbol = e0yGI3untUV.Symbol;
								}
							}
						}
					}
					if (e0yGI3untUV == null)
					{
						double num6 = 0.45;
						BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(new XYZ(Math.Min(curve.GetEndPoint(0).X, curve.GetEndPoint(1).X) - 0.6, Math.Min(curve.GetEndPoint(0).Y, curve.GetEndPoint(1).Y) - 0.6, Math.Min(curve.GetEndPoint(0).Z, curve.GetEndPoint(1).Z) - 0.6), new XYZ(Math.Max(curve.GetEndPoint(0).X, curve.GetEndPoint(1).X) + 0.6, Math.Max(curve.GetEndPoint(0).Y, curve.GetEndPoint(1).Y) + 0.6, Math.Max(curve.GetEndPoint(0).Z, curve.GetEndPoint(1).Z) + 0.6)));
						IEnumerable<FamilyInstance> source = new FilteredElementCollector(document).OfClass(typeof(FamilyInstance)).WherePasses(filter).Cast<FamilyInstance>();
						List<FamilyInstance> list9;
						if (flag)
						{
							list9 = source.Where((FamilyInstance fi) => fi.Category != null && fi.Category.Id.bqynAg4Pog4() == -2001320).ToList();
						}
						else
						{
							list9 = (flag2 ? source.Where((FamilyInstance fi) => fi.Category != null && fi.Category.Id.bqynAg4Pog4() == -2001330).ToList() : source.Where((FamilyInstance fi) =>
							{
								if (fi.Category == null)
								{
									return false;
								}
								return fi.Category.Id.bqynAg4Pog4() == -2001320 || fi.Category.Id.bqynAg4Pog4() == -2001330;
							}).ToList());
						}
						FamilyInstance familyInstance4 = null;
						double num7 = double.MaxValue;
						foreach (FamilyInstance item9 in list9)
						{
							if (!(item9.Location is LocationCurve locationCurve) || !(locationCurve.Curve != null))
							{
								if (flag || !(item9.Location is LocationPoint locationPoint))
								{
									continue;
								}
								HtVec htVec5 = Position(locationPoint.Point);
								double num8 = Math.Sqrt((htVec5.X - TMpGITFjCHN.X) * (htVec5.X - TMpGITFjCHN.X) + (htVec5.Y - TMpGITFjCHN.Y) * (htVec5.Y - TMpGITFjCHN.Y));
								double num9 = Math.Sqrt((htVec5.X - item.X) * (htVec5.X - item.X) + (htVec5.Y - item.Y) * (htVec5.Y - item.Y));
								if (num8 < num6 && num9 < num6)
								{
									double num10 = (num8 + num9) * 0.5;
									if (num10 < num7)
									{
										num7 = num10;
										familyInstance4 = item9;
									}
								}
								continue;
							}
							HtVec htVec6 = Position(locationCurve.Curve.GetEndPoint(0));
							HtVec htVec7 = Position(locationCurve.Curve.GetEndPoint(1));
							HtVec htVec8 = (item - TMpGITFjCHN).Unit();
							HtVec b = (htVec7 - htVec6).Unit();
							if (Math.Abs(htVec8.Dot(b)) > 0.8)
							{
								double num11 = VakN4GavnJ0((TMpGITFjCHN + item) * 0.5, htVec6, htVec7);
								if (num11 < num6 && num11 < num7)
								{
									num7 = num11;
									familyInstance4 = item9;
								}
							}
						}
						if (familyInstance4 != null)
						{
							e0yGI3untUV = familyInstance4;
							if (familySymbol == null)
							{
								familySymbol = familyInstance4.Symbol;
							}
						}
					}
					ElementId elementId2 = uxUGImyVutP.MaterialId;
					if (elementId2 == ElementId.InvalidElementId && e0yGI3untUV != null)
					{
						Parameter parameter3 = ((Element)e0yGI3untUV).get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
						if (parameter3 != null && parameter3.HasValue)
						{
							elementId2 = parameter3.AsElementId();
						}
					}
					if (elementId2 == ElementId.InvalidElementId && elementId != ElementId.InvalidElementId)
					{
						elementId2 = elementId;
					}
					(double, double, double) tuple2 = tdoN4ByxbIU(document, elementId2, $"Thanh_{uxUGImyVutP.Id.bqynAg4Pog4()}");
					double num12 = 0.0;
					if (familySymbol != null)
					{
						num12 = D6JN4h4UNko(familySymbol, names3);
						if (num12 <= 0.0)
						{
							num4 = D6JN4h4UNko(familySymbol, names);
							if (num4 <= 0.0)
							{
								num4 = wwXN4wQtADY(familySymbol, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, BuiltInParameter.FAMILY_WIDTH_PARAM);
							}
							num5 = D6JN4h4UNko(familySymbol, names2);
							if (num5 <= 0.0)
							{
								num5 = wwXN4wQtADY(familySymbol, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, BuiltInParameter.FAMILY_HEIGHT_PARAM);
							}
						}
					}
					if (e0yGI3untUV != null && num12 <= 0.0 && (num4 <= 0.0 || num5 <= 0.0))
					{
						double num13 = D6JN4h4UNko(e0yGI3untUV, names3);
						if (!(num13 <= 0.0))
						{
							num12 = num13;
						}
						if (num4 <= 0.0)
						{
							num4 = D6JN4h4UNko(e0yGI3untUV, names);
							if (num4 <= 0.0)
							{
								num4 = wwXN4wQtADY(e0yGI3untUV, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, BuiltInParameter.FAMILY_WIDTH_PARAM);
							}
						}
						if (num5 <= 0.0)
						{
							num5 = D6JN4h4UNko(e0yGI3untUV, names2);
							if (num5 <= 0.0)
							{
								num5 = wwXN4wQtADY(e0yGI3untUV, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, BuiltInParameter.FAMILY_HEIGHT_PARAM);
							}
						}
					}
					if (familySymbol != null && (!(num4 > 0.0) || num5 <= 0.0) && !(num12 > 0.0))
					{
						try
						{
							using StructuralSection structuralSection = familySymbol.GetStructuralSection();
							if (structuralSection != null && structuralSection.SectionArea > 0.0 && !(structuralSection.MomentOfInertiaStrongAxis <= 0.0))
							{
								double num14 = t4fN4DjKn4k(1.0);
								double num15 = structuralSection.SectionArea * num14 * num14;
								double num16 = structuralSection.MomentOfInertiaStrongAxis * Math.Pow(num14, 4.0);
								num5 = Math.Sqrt(12.0 * num16 / num15);
								num4 = num15 / num5;
							}
						}
						catch
						{
						}
					}
					if (familySymbol != null && (!(num4 > 0.0) || num5 <= 0.0) && num12 <= 0.0)
					{
						Match match = Regex.Match(familySymbol.Name, "(\\d+)\\s*[xX*×]\\s*(\\d+)");
						if (match.Success && double.TryParse(match.Groups[1].Value, out var result) && double.TryParse(match.Groups[2].Value, out var result2) && result > 0.0 && result2 > 0.0)
						{
							num4 = result / 1000.0;
							num5 = result2 / 1000.0;
						}
					}
					bool flag4 = false;
					flag4 = !flag && (flag2 || (e0yGI3untUV?.Category != null && e0yGI3untUV.Category.Id.bqynAg4Pog4() == -2001330) || num3 > 0.6);
					string text = string.Empty;
					if (!(num12 > 0.0) && (num4 <= 0.0 || num5 <= 0.0))
					{
						if (!flag4)
						{
							double num17 = femSolverModel2.Panels.FirstOrDefault((FemPanel femPanel3) => Math.Abs(femPanel3.Uq3NS2pXvGq.Average((HtVec pt) => pt.Z) - TMpGITFjCHN.Z) < 0.25)?.Thickness ?? 0.1;
							if (!(num17 > 0.0))
							{
								num17 = 0.1;
							}
							num4 = 0.1;
							num5 = num17;
							text = $"GT-100x{Math.Round(num5 * 1000.0)}";
							femSolverModel2.Warnings.Add($"Thanh {uxUGImyVutP.Id.bqynAg4Pog4()}: Tự động gán giằng tường {text}.");
						}
						else
						{
							num4 = 0.3;
							num5 = 0.3;
							femSolverModel2.Warnings.Add($"Cột {uxUGImyVutP.Id.bqynAg4Pog4()}: Chưa đọc được tham số b x h trong Family; tạm gán {Math.Round(300.0)}x{Math.Round(300.0)}mm.");
						}
					}
					for (int num18 = 0; num18 < list7.Count; num18++)
					{
						(HtVec, HtVec) tuple3 = list7[num18];
						HtVec item2 = tuple3.Item1;
						HtVec item3 = tuple3.Item2;
						HtVec htVec9 = item3 - item2;
						int num19 = ((list7.Count != 1) ? (uxUGImyVutP.Id.bqynAg4Pog4() * 100 + num18 + 1) : uxUGImyVutP.Id.bqynAg4Pog4());
						HtVec htVec10 = htVec9.Unit();
						HtVec htVec11 = Direction(uxUGImyVutP.GetTransform().BasisZ);
						HtVec htVec12 = htVec11 - htVec10 * htVec11.Dot(htVec10);
						if (!(htVec12.Length >= 0.0001))
						{
							HtVec htVec13 = ((!(Math.Abs(htVec10.Z) >= 0.9)) ? new HtVec(0.0, 0.0, 1.0) : new HtVec(0.0, 1.0));
							htVec12 = htVec13 - htVec10 * htVec13.Dot(htVec10);
						}
						htVec12 = htVec12.Unit();
						double num20 = 0.0;
						double rotationDeg = 0.0;
						if (!flag4)
						{
							if (Math.Abs(uxUGImyVutP.CrossSectionRotation) > 1E-05)
							{
								double crossSectionRotation = uxUGImyVutP.CrossSectionRotation;
								HtVec htVec14 = htVec10;
								HtVec htVec15 = htVec12;
								htVec12 = (htVec15 * Math.Cos(crossSectionRotation) + htVec14.Cross(htVec15) * Math.Sin(crossSectionRotation) + htVec14 * htVec14.Dot(htVec15) * (1.0 - Math.Cos(crossSectionRotation))).Unit();
							}
						}
						else
						{
							double num21 = ((e0yGI3untUV?.Location is LocationPoint locationPoint2) ? locationPoint2.Rotation : 0.0);
							double crossSectionRotation2 = uxUGImyVutP.CrossSectionRotation;
							if (Math.Abs(crossSectionRotation2) <= 0.0001)
							{
								num20 = num21;
							}
							else
							{
								num20 = ((Math.Abs(num21) > 0.0001 && (Math.Abs(Math.Abs(crossSectionRotation2 + num21) - Math.PI) < 0.05 || Math.Abs(crossSectionRotation2 - num21) < 0.05)) ? num21 : crossSectionRotation2);
							}
							rotationDeg = num20 * 180.0 / Math.PI;
							htVec12 = new HtVec(Math.Cos(num20), Math.Sin(num20));
						}
						FemMember femMember = new FemMember
						{
							Id = num19,
							p8INSwraEM3 = femSolverModel2.AddNode(item2),
							End = femSolverModel2.AddNode(item3),
							By4NS6TFQK1 = htVec12
						};
						if (!(num12 > 0.0))
						{
							femMember.Section = (flag4 ? FemSectionProperties.nAxNSZMl7dp(num4, num5, tuple2.Item1, tuple2.Item2, tuple2.Item3) : FemSectionProperties.Rectangle(num4, num5, tuple2.Item1, tuple2.Item2, tuple2.Item3));
						}
						else
						{
							double num22 = num12 / 2.0;
							double num23 = Math.PI * num22 * num22;
							double num24 = Math.PI * Math.Pow(num12, 4.0) / 64.0;
							double w6vNSD2bTo = Math.PI * Math.Pow(num12, 4.0) / 32.0;
							femMember.Section = new FemSectionProperties
							{
								E = tuple2.Item1,
								Nu = tuple2.Item2,
								J8oNSb60Vdb = tuple2.Item3,
								A = num23,
								wMcNSRbV6Mc = num24,
								VAmNSJx4uZF = num24,
								w6vNSD2bTo0 = w6vNSD2bTo,
								g3vNSvF7f4u = 0.9 * num23,
								nlHNSBTvD6L = 0.9 * num23
							};
						}
						femMember.Name = ((list7.Count != 1) ? $"Thanh_{uxUGImyVutP.Id.bqynAg4Pog4()}_{num18 + 1}" : $"Thanh_{num19}");
						femMember.Section.Validate(femMember.Name);
						femMember.DFFNSQLGvUO = false;
						foreach (ReleaseConditions releaseCondition in uxUGImyVutP.GetReleaseConditions())
						{
							Array.Copy(new bool[6] { releaseCondition.Fx, releaseCondition.Fz, releaseCondition.Fy, releaseCondition.Mx, releaseCondition.Mz, releaseCondition.My }, 0, femMember.cElNSr6x3uh, (!releaseCondition.Start) ? 6 : 0, 6);
						}
						int story = ((uxUGImyVutP.LevelId != ElementId.InvalidElementId) ? pGRGfQk0TwU.FirstOrDefault((HtLevel l) => l.RevitId == uxUGImyVutP.LevelId.bqynAg4Pog4()) : ((e0yGI3untUV == null || !(e0yGI3untUV.LevelId != ElementId.InvalidElementId)) ? null : pGRGfQk0TwU.FirstOrDefault((HtLevel l) => l.RevitId == e0yGI3untUV.LevelId.bqynAg4Pog4())))?.StoryIndex ?? q8YN4XxHwpx(Math.Max(item2.Z, item3.Z));
						int physicalId = ((e0yGI3untUV != null) ? e0yGI3untUV.Id.bqynAg4Pog4() : 0);
						string physicalUniqueId = ((e0yGI3untUV != null) ? e0yGI3untUV.UniqueId : string.Empty);
						FamilyInstance familyInstance5 = e0yGI3untUV;
						object obj3;
						if (familyInstance5 != null)
						{
							Parameter parameter4 = ((Element)familyInstance5).get_Parameter(BuiltInParameter.DOOR_NUMBER);
							if (parameter4 != null)
							{
								obj3 = parameter4.AsString();
								if (obj3 != null)
								{
									goto IL_0e0c;
								}
							}
							else
							{
								obj3 = null;
							}
						}
						else
						{
							obj3 = null;
						}
						obj3 = string.Empty;
						goto IL_0e0c;
						IL_0e0c:
						string physicalMark = (string)obj3;
						if (!flag4)
						{
							string text2 = ((Math.Abs(htVec9.X) < Math.Abs(htVec9.Y)) ? "Y" : "X");
							string text3 = ((text2 == "X") ? PRwN42fdPLx((item2.Y + item3.Y) / 2.0) : WsmN40XFaZR((item2.X + item3.X) / 2.0));
							if (string.IsNullOrEmpty(text3))
							{
								text3 = text2;
							}
							string sectionName;
							if (string.IsNullOrEmpty(text))
							{
								sectionName = ((familySymbol == null) ? $"{Math.Round(num4 * 1000.0)}x{Math.Round(num5 * 1000.0)}" : familySymbol.Name);
							}
							else
							{
								sectionName = text;
							}
							list.Add(femMember.Beam = new HtBeam
							{
								Id = num19,
								RevitId = uxUGImyVutP.Id.bqynAg4Pog4(),
								PhysicalId = physicalId,
								PhysicalUniqueId = physicalUniqueId,
								PhysicalMark = physicalMark,
								Name = "",
								N1 = WfVN4fclDw4(femMember.p8INSwraEM3, item2),
								N2 = WfVN4fclDw4(femMember.End, item3),
								Story = story,
								Dir = text2,
								AxisName = text3,
								L = htVec9.Length,
								Width = num4,
								Height = num5,
								E = femMember.Section.E,
								IsNullSection = false,
								SectionName = sectionName,
								LocalY = femMember.By4NS6TFQK1
							});
						}
						else
						{
							int int_ = ((!(item2.Z > item3.Z)) ? femMember.p8INSwraEM3 : femMember.End);
							int int_2 = ((item2.Z > item3.Z) ? femMember.p8INSwraEM3 : femMember.End);
							string sectionName2;
							if (familySymbol == null)
							{
								sectionName2 = (string.IsNullOrEmpty(text) ? $"{Math.Round(num4 * 1000.0)}x{Math.Round(num5 * 1000.0)}" : text);
							}
							else
							{
								sectionName2 = familySymbol.Name;
							}
							list2.Add(femMember.Column = new HtColumn
							{
								Id = num19,
								RevitId = uxUGImyVutP.Id.bqynAg4Pog4(),
								PhysicalId = physicalId,
								PhysicalUniqueId = physicalUniqueId,
								PhysicalMark = physicalMark,
								Name = "",
								NBot = WfVN4fclDw4(int_, (item2.Z > item3.Z) ? item3 : item2),
								NTop = WfVN4fclDw4(int_2, (item2.Z > item3.Z) ? item2 : item3),
								Story = story,
								L = htVec9.Length,
								Width = num4,
								Height = num5,
								B = num4 * 1000.0,
								H = num5 * 1000.0,
								E = femMember.Section.E,
								RotationDeg = rotationDeg,
								SectionName = sectionName2
							});
						}
						femSolverModel2.Members.Add(femMember);
					}
				}
				catch (Exception ex2)
				{
					list5.Add($"Thanh {uxUGImyVutP.Id.bqynAg4Pog4()}: {ex2.Message}");
				}
			}
			List<List<HtColumn>> list10 = new List<List<HtColumn>>();
			foreach (HtColumn item10 in list2)
			{
				if (item10.NBot != null && item10.NTop != null)
				{
					double M6NGIRSH9an = (item10.NBot.X + item10.NTop.X) / 2.0;
					double UxZGIJn5fJW = (item10.NBot.Y + item10.NTop.Y) / 2.0;
					List<HtColumn> list11 = list10.FirstOrDefault((List<HtColumn> g) =>
					{
						HtColumn htColumn2 = g[0];
						double num52 = (htColumn2.NBot.X + htColumn2.NTop.X) / 2.0;
						double num53 = (htColumn2.NBot.Y + htColumn2.NTop.Y) / 2.0;
						return Math.Sqrt((M6NGIRSH9an - num52) * (M6NGIRSH9an - num52) + (UxZGIJn5fJW - num53) * (UxZGIJn5fJW - num53)) < 0.15;
					});
					if (list11 == null)
					{
						list10.Add(new List<HtColumn> { item10 });
					}
					else
					{
						list11.Add(item10);
					}
				}
			}
			list10.Sort((List<HtColumn> g1, List<HtColumn> g2) =>
			{
				HtColumn htColumn2 = g1[0];
				HtColumn htColumn3 = g2[0];
				double num52 = (htColumn2.NBot.X + htColumn2.NTop.X) / 2.0;
				double num53 = (htColumn2.NBot.Y + htColumn2.NTop.Y) / 2.0;
				double value4 = (htColumn3.NBot.X + htColumn3.NTop.X) / 2.0;
				double num54 = (htColumn3.NBot.Y + htColumn3.NTop.Y) / 2.0;
				return (Math.Abs(num53 - num54) <= 0.1) ? num52.CompareTo(value4) : num53.CompareTo(num54);
			});
			int num25 = 1;
			foreach (List<HtColumn> item11 in list10)
			{
				string name = $"C{num25++}";
				foreach (HtColumn c in item11)
				{
					c.Name = name;
					FemMember femMember2 = femSolverModel2.Members.FirstOrDefault((FemMember x) => x.Column == c);
					if (femMember2 != null)
					{
						femMember2.Name = name;
					}
				}
			}
			List<HtBeam> list12 = list.Where((HtBeam htBeam2) => string.IsNullOrEmpty(htBeam2.SectionName) || !htBeam2.SectionName.StartsWith("GT", StringComparison.OrdinalIgnoreCase)).ToList();
			List<HtBeam> list13 = list.Where((HtBeam htBeam2) => !string.IsNullOrEmpty(htBeam2.SectionName) && htBeam2.SectionName.StartsWith("GT", StringComparison.OrdinalIgnoreCase)).ToList();
			list12.Sort((HtBeam htBeam_0, HtBeam htBeam_1) =>
			{
				if (htBeam_0.Story != htBeam_1.Story)
				{
					return htBeam_0.Story.CompareTo(htBeam_1.Story);
				}
				bool flag7 = htBeam_0.Dir == "X";
				bool flag8 = htBeam_1.Dir == "X";
				if (flag7 != flag8)
				{
					if (flag7)
					{
						return -1;
					}
					return 1;
				}
				double num52 = (htBeam_0.N1.Y + htBeam_0.N2.Y) / 2.0;
				double num53 = (htBeam_1.N1.Y + htBeam_1.N2.Y) / 2.0;
				double num54 = (htBeam_0.N1.X + htBeam_0.N2.X) / 2.0;
				double num55 = (htBeam_1.N1.X + htBeam_1.N2.X) / 2.0;
				if (flag7)
				{
					if (Math.Abs(num52 - num53) <= 0.1)
					{
						return Math.Min(htBeam_0.N1.X, htBeam_0.N2.X).CompareTo(Math.Min(htBeam_1.N1.X, htBeam_1.N2.X));
					}
					return num52.CompareTo(num53);
				}
				return (!(Math.Abs(num54 - num55) > 0.1)) ? Math.Min(htBeam_0.N1.Y, htBeam_0.N2.Y).CompareTo(Math.Min(htBeam_1.N1.Y, htBeam_1.N2.Y)) : num54.CompareTo(num55);
			});
			int num26 = 1;
			foreach (HtBeam b2 in list12)
			{
				b2.Name = $"B{num26++}";
				FemMember femMember3 = femSolverModel2.Members.FirstOrDefault((FemMember x) => x.Beam == b2);
				if (femMember3 != null)
				{
					femMember3.Name = b2.Name;
				}
			}
			list13.Sort((HtBeam htBeam_0, HtBeam htBeam_1) =>
			{
				if (htBeam_0.Story != htBeam_1.Story)
				{
					return htBeam_0.Story.CompareTo(htBeam_1.Story);
				}
				bool flag7 = htBeam_0.Dir == "X";
				bool flag8 = htBeam_1.Dir == "X";
				if (flag7 != flag8)
				{
					if (flag7)
					{
						return -1;
					}
					return 1;
				}
				double num52 = (htBeam_0.N1.Y + htBeam_0.N2.Y) / 2.0;
				double num53 = (htBeam_1.N1.Y + htBeam_1.N2.Y) / 2.0;
				double num54 = (htBeam_0.N1.X + htBeam_0.N2.X) / 2.0;
				double num55 = (htBeam_1.N1.X + htBeam_1.N2.X) / 2.0;
				if (flag7)
				{
					if (Math.Abs(num52 - num53) <= 0.1)
					{
						return Math.Min(htBeam_0.N1.X, htBeam_0.N2.X).CompareTo(Math.Min(htBeam_1.N1.X, htBeam_1.N2.X));
					}
					return num52.CompareTo(num53);
				}
				return (!(Math.Abs(num54 - num55) > 0.1)) ? Math.Min(htBeam_0.N1.Y, htBeam_0.N2.Y).CompareTo(Math.Min(htBeam_1.N1.Y, htBeam_1.N2.Y)) : num54.CompareTo(num55);
			});
			int num27 = 1;
			foreach (HtBeam b3 in list13)
			{
				b3.Name = $"GT{num27++}";
				FemMember femMember4 = femSolverModel2.Members.FirstOrDefault((FemMember x) => x.Beam == b3);
				if (femMember4 != null)
				{
					femMember4.Name = b3.Name;
				}
			}
			List<HtRevitLoadCase> list14 = new List<HtRevitLoadCase>();
			using (IEnumerator<Element> enumerator = new FilteredElementCollector(document).OfClass(typeof(LoadCase)).GetEnumerator())
			{
				string text4;
				object obj5;
				LoadCase loadCase;
				for (; enumerator.MoveNext(); text4 = (string)obj5, list14.Add(new HtRevitLoadCase
				{
					Id = loadCase.Id.bqynAg4Pog4(),
					Name = loadCase.Name,
					Nature = (string.IsNullOrEmpty(text4) ? "Dead" : text4),
					SelfWeightMultiplier = 0.0,
					IsSelfWeight = false
				}))
				{
					loadCase = (LoadCase)enumerator.Current;
					LoadNature obj4 = document.GetElement(loadCase.NatureId) as LoadNature;
					if (obj4 != null)
					{
						obj5 = obj4.Name;
						if (obj5 != null)
						{
							continue;
						}
					}
					else
					{
						obj5 = null;
					}
					obj5 = "";
				}
			}
			if (list14.Count > 0)
			{
				HtRevitLoadCase? obj6 = list14.FirstOrDefault((HtRevitLoadCase htRevitLoadCase3) => string.Equals(htRevitLoadCase3.Name, "SW", StringComparison.OrdinalIgnoreCase)) ?? list14.FirstOrDefault((HtRevitLoadCase htRevitLoadCase3) => string.Equals(htRevitLoadCase3.Name, "TLBT", StringComparison.OrdinalIgnoreCase)) ?? list14.FirstOrDefault((HtRevitLoadCase htRevitLoadCase3) => string.Equals(htRevitLoadCase3.Name, "DEAD", StringComparison.OrdinalIgnoreCase)) ?? list14.FirstOrDefault((HtRevitLoadCase htRevitLoadCase3) => htRevitLoadCase3.Name.ToUpperInvariant().Contains("DEAD") || htRevitLoadCase3.Name.ToUpperInvariant().Contains("TLBT")) ?? list14.FirstOrDefault((HtRevitLoadCase htRevitLoadCase3) => htRevitLoadCase3.Nature.ToUpperInvariant().Contains("DEAD")) ?? list14[0];
				obj6.IsSelfWeight = true;
				obj6.SelfWeightMultiplier = 1.0;
				foreach (HtRevitLoadCase item12 in list14)
				{
					femSolverModel2.QBWNWRMVfiI[item12.Name] = (item12.IsSelfWeight ? 1.0 : 0.0);
				}
			}
			foreach (LoadCombination item13 in new FilteredElementCollector(document).OfClass(typeof(LoadCombination)))
			{
				HtRevitLoadCombination htRevitLoadCombination = new HtRevitLoadCombination
				{
					Id = item13.Id.bqynAg4Pog4(),
					Name = item13.Name,
					Type = item13.Type.ToString()
				};
				try
				{
					foreach (LoadComponent component in item13.GetComponents())
					{
						Element element = document.GetElement(component.LoadCaseOrCombinationId);
						if (element != null && !string.IsNullOrEmpty(element.Name))
						{
							htRevitLoadCombination.Components[element.Name] = (htRevitLoadCombination.Components.TryGetValue(element.Name, out var value) ? value : 0.0) + component.Factor;
						}
					}
				}
				catch
				{
				}
				femSolverModel2.Combinations[htRevitLoadCombination.Name] = htRevitLoadCombination;
			}
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			foreach (LineLoad item14 in new FilteredElementCollector(document).OfClass(typeof(LineLoad)))
			{
				try
				{
					HtVec htVec16 = Position(item14.StartPoint);
					HtVec htVec17 = Position(item14.EndPoint);
					XYZ xYZ = Global(document, item14, item14.ForceVector1);
					XYZ xyz_ = (item14.IsUniform ? xYZ : Global(document, item14, item14.ForceVector2));
					HtVec htVec18 = hnCN4bbGdIN(xYZ, UnitTypeId.KilonewtonsPerMeter);
					HtVec gGQNSghhbA = hnCN4bbGdIN(xyz_, UnitTypeId.KilonewtonsPerMeter);
					HtVec htVec19 = hnCN4bbGdIN(Global(document, item14, item14.MomentVector1), UnitTypeId.KilonewtonMetersPerMeter);
					HtVec fVBNSa2htGn = (item14.IsUniform ? htVec19 : hnCN4bbGdIN(Global(document, item14, item14.MomentVector2), UnitTypeId.KilonewtonMetersPerMeter));
					if (item14.IsProjected && item14.OrientTo == LoadOrientTo.Project)
					{
						double num28 = Math.Sqrt(Math.Pow(htVec17.X - htVec16.X, 2.0) + Math.Pow(htVec17.Y - htVec16.Y, 2.0)) / Math.Max(1E-06, (htVec17 - htVec16).Length);
						htVec18 *= num28;
						gGQNSghhbA *= num28;
					}
					int OWyGfI2TPSi = item14.HostElementId.bqynAg4Pog4();
					bool flag5;
					if (flag5 = dictionary.TryGetValue(OWyGfI2TPSi, out var value2))
					{
						OWyGfI2TPSi = value2;
					}
					FemMember femMember5 = femSolverModel2.Members.FirstOrDefault((FemMember v) => v.Id == OWyGfI2TPSi);
					if (femMember5 == null && analyticalToPhysicalAssociationManager != null && item14.HostElementId != ElementId.InvalidElementId)
					{
						ISet<ElementId> associatedElementIds3 = analyticalToPhysicalAssociationManager.GetAssociatedElementIds(item14.HostElementId);
						if (associatedElementIds3 != null && associatedElementIds3.Count > 0)
						{
							foreach (ElementId rluGfWptrZh in associatedElementIds3)
							{
								femMember5 = femSolverModel2.Members.FirstOrDefault((FemMember v) => v.Id == rluGfWptrZh.bqynAg4Pog4());
								if (femMember5 != null)
								{
									OWyGfI2TPSi = femMember5.Id;
									break;
								}
							}
						}
					}
					if (femMember5 == null)
					{
						double num29 = 0.15;
						foreach (FemMember member in femSolverModel2.Members)
						{
							HtVec p = femSolverModel2.Nodes[member.p8INSwraEM3].P;
							HtVec p2 = femSolverModel2.Nodes[member.End].P;
							double num30 = VakN4GavnJ0(htVec16, p, p2);
							double num31 = VakN4GavnJ0(htVec17, p, p2);
							if (num30 < num29 && !(num31 >= num29))
							{
								femMember5 = member;
								OWyGfI2TPSi = member.Id;
								break;
							}
						}
					}
					if (femMember5 != null)
					{
						HtVec p3 = femSolverModel2.Nodes[femMember5.p8INSwraEM3].P;
						HtVec htVec20 = femSolverModel2.Nodes[femMember5.End].P - p3;
						double num32 = htVec20.Dot(htVec20);
						if (num32 > 1E-06)
						{
							double val = Math.Max(0.0, Math.Min(1.0, (htVec16 - p3).Dot(htVec20) / num32));
							double val2 = Math.Max(0.0, Math.Min(1.0, (htVec17 - p3).Dot(htVec20) / num32));
							double num33 = Math.Min(val, val2);
							double num34 = Math.Max(val, val2);
							htVec16 = p3 + htVec20 * num33;
							htVec17 = p3 + htVec20 * num34;
						}
					}
					Element element2 = document.GetElement(item14.LoadCaseId);
					object obj8;
					if (element2 != null)
					{
						obj8 = element2.Name;
						if (obj8 != null)
						{
							goto IL_2b75;
						}
					}
					else
					{
						obj8 = null;
					}
					obj8 = item14.LoadCaseName ?? "Dead";
					goto IL_2b75;
					IL_2b75:
					string Kb4GfyFKfYT = (string)obj8;
					if (!flag5 || hashSet.Add(UvuN4JZlqUJ(Kb4GfyFKfYT, OWyGfI2TPSi, htVec16, htVec17, htVec18)))
					{
						femSolverModel2.Loads.Add(new FemFrameLoad
						{
							Case = Kb4GfyFKfYT,
							PqZNSOVyZdB = OWyGfI2TPSi,
							JndNSqJn3ot = htVec16,
							End = htVec17,
							Force = htVec18,
							GGQNSghhbA2 = gGQNSghhbA,
							Moment = htVec19,
							FVBNSa2htGn = fVBNSa2htGn
						});
						if (femMember5 != null && femMember5.Beam != null)
						{
							double num35 = Math.Round(htVec18.Length, 3);
							femMember5.Beam.CaseLineLoads[Kb4GfyFKfYT] = num35;
							string text5 = Kb4GfyFKfYT.ToUpperInvariant();
							if (text5.Contains("WALL") || text5.Contains("TTG") || text5.Contains("TUONG"))
							{
								femMember5.Beam.QWall = num35;
								femMember5.Beam.QTotal = femMember5.Beam.QSelfWeight + femMember5.Beam.QWall + femMember5.Beam.QSlab;
							}
						}
						HtRevitLoadCase htRevitLoadCase = list14.FirstOrDefault((HtRevitLoadCase htRevitLoadCase3) => htRevitLoadCase3.Name.Equals(Kb4GfyFKfYT, StringComparison.OrdinalIgnoreCase));
						if (htRevitLoadCase != null)
						{
							htRevitLoadCase.LineLoadsCount++;
						}
					}
					else
					{
						femSolverModel2.Warnings.Add($"Tải đường {item14.Id.bqynAg4Pog4()} ({Kb4GfyFKfYT}) trùng tải trên dầm ảo khác: chỉ tính 1 lần.");
					}
				}
				catch (Exception ex3)
				{
					list5.Add($"Tải đường {item14.Id.bqynAg4Pog4()}: {ex3.Message}");
				}
			}
			using (IEnumerator<Element> enumerator = new FilteredElementCollector(document).OfClass(typeof(PointLoad)).GetEnumerator())
			{
				string text6;
				object obj9;
				PointLoad pointLoad;
				for (; enumerator.MoveNext(); text6 = (string)obj9, femSolverModel2.Loads.Add(new FemFrameLoad
				{
					Case = text6,
					PqZNSOVyZdB = pointLoad.HostElementId.bqynAg4Pog4(),
					lNJNSK8uVjR = true,
					JndNSqJn3ot = Position(pointLoad.Point),
					Force = hnCN4bbGdIN(Global(document, pointLoad, pointLoad.ForceVector), UnitTypeId.Kilonewtons),
					Moment = hnCN4bbGdIN(Global(document, pointLoad, pointLoad.MomentVector), UnitTypeId.KilonewtonMeters)
				}))
				{
					pointLoad = (PointLoad)enumerator.Current;
					Element element3 = document.GetElement(pointLoad.LoadCaseId);
					if (element3 != null)
					{
						obj9 = element3.Name;
						if (obj9 != null)
						{
							continue;
						}
					}
					else
					{
						obj9 = null;
					}
					obj9 = pointLoad.LoadCaseName ?? "Dead";
				}
			}
			foreach (AreaLoad item15 in new FilteredElementCollector(document).OfClass(typeof(AreaLoad)))
			{
				try
				{
					List<List<HtVec>> list15 = item15.GetLoops().Select(PrnN4vS7VIK).ToList();
					int SfuGfug5bxh = item15.HostElementId.bqynAg4Pog4();
					List<FemPanel> list16 = femSolverModel2.Panels.Where((FemPanel femPanel3) => femPanel3.Id == SfuGfug5bxh).ToList();
					if (list16.Count == 0 && analyticalToPhysicalAssociationManager != null && item15.HostElementId != ElementId.InvalidElementId)
					{
						ISet<ElementId> WFhGfOEAkAL = analyticalToPhysicalAssociationManager.GetAssociatedElementIds(item15.HostElementId);
						if (WFhGfOEAkAL != null && WFhGfOEAkAL.Count > 0)
						{
							list16 = femSolverModel2.Panels.Where((FemPanel femPanel3) => WFhGfOEAkAL.Any((ElementId aid) => aid.bqynAg4Pog4() == femPanel3.Id)).ToList();
						}
					}
					if (list16.Count == 0 && list15.Count > 0 && list15[0].Count > 0)
					{
						double PskGfapByHI = list15[0].Average((HtVec pt) => pt.Z);
						list16 = femSolverModel2.Panels.Where((FemPanel femPanel3) => Math.Abs(femPanel3.Uq3NS2pXvGq.Average((HtVec pt) => pt.Z) - PskGfapByHI) < 0.25).ToList();
					}
					if (list16.Count == 0)
					{
						continue;
					}
					Element element4 = document.GetElement(item15.LoadCaseId);
					object obj10;
					if (element4 != null)
					{
						obj10 = element4.Name;
						if (obj10 != null)
						{
							goto IL_32e0;
						}
					}
					else
					{
						obj10 = null;
					}
					obj10 = item15.LoadCaseName ?? "Dead";
					goto IL_32e0;
					IL_32e0:
					string u7yGf1li06L = (string)obj10;
					HtVec htVec21 = hnCN4bbGdIN(Global(document, item15, item15.ForceVector1), UnitTypeId.KilonewtonsPerSquareMeter);
					foreach (FemPanel p4 in list16)
					{
						double num36 = ((!item15.IsProjected || item15.OrientTo != LoadOrientTo.Project) ? 1.0 : Math.Abs(FemShellMeshBuilder.Plane((string)(object)p4)[2].Z));
						List<HtVec> dvKNSk3UHtR = ((list15.Count > 0 && list15[0].Count >= 3) ? list15[0] : p4.Uq3NS2pXvGq);
						FemPanelLoad femPanelLoad = new FemPanelLoad
						{
							PanelId = p4.Id,
							Case = u7yGf1li06L,
							DvKNSk3UHtR = dvKNSk3UHtR,
							Force = htVec21 * num36
						};
						femPanelLoad.jqrNSAuhW2D.AddRange(list15.Skip(1));
						femSolverModel2.matNWcob2df.Add(femPanelLoad);
						HtSlab htSlab = list3.FirstOrDefault((HtSlab sl) => sl.Id == p4.Id);
						if (htSlab != null)
						{
							double num37 = Math.Round(femPanelLoad.Force.Length, 3);
							htSlab.CaseLoads[u7yGf1li06L] = num37;
							string text7 = u7yGf1li06L.ToUpperInvariant();
							if (text7.Contains("LIVE") || text7.Contains("HT") || text7.Contains("HOAT"))
							{
								htSlab.QLive = num37;
							}
							else if (text7.Contains("DEAD") || text7.Contains("SDL") || text7.Contains("TTS") || text7.Contains("TINH"))
							{
								htSlab.QDead = num37;
							}
						}
					}
					HtRevitLoadCase htRevitLoadCase2 = list14.FirstOrDefault((HtRevitLoadCase htRevitLoadCase3) => htRevitLoadCase3.Name.Equals(u7yGf1li06L, StringComparison.OrdinalIgnoreCase));
					if (htRevitLoadCase2 != null)
					{
						htRevitLoadCase2.AreaLoadsCount++;
					}
				}
				catch (Exception ex4)
				{
					list5.Add($"Tải diện {item15.Id.bqynAg4Pog4()}: {ex4.Message}");
				}
			}
			foreach (BoundaryConditions item16 in new FilteredElementCollector(document).OfClass(typeof(BoundaryConditions)))
			{
				try
				{
					LwSN46xwYcA(item16, (List<FemSupport>)(object)femSolverModel2);
				}
				catch (Exception ex5)
				{
					list5.Add($"Gối {item16.Id.bqynAg4Pog4()}: {ex5.Message}");
				}
			}
			if (list5.Count > 0)
			{
				femSolverModel2.Warnings.Add($"Có {list5.Count} cảnh báo cấu kiện/tải trọng đã được bỏ qua hoặc gán mặc định.");
			}
			if (femSolverModel2.Members.Count != 0 || femSolverModel2.Panels.Count != 0)
			{
				if (femSolverModel2.Supports.Count != 0 || list2.Count <= 0)
				{
					if (femSolverModel2.Supports.Count == 0)
					{
						femSolverModel2.Warnings.Add("Chưa có điều kiện biên. Cần gán gối trước khi chạy.");
					}
				}
				else
				{
					double num38 = (from htColumn2 in list2
						where htColumn2.NBot != null
						select htColumn2.NBot.Z).DefaultIfEmpty(0.0).Min();
					HashSet<string> hashSet2 = new HashSet<string>();
					foreach (HtColumn item17 in list2)
					{
						HtNode nBot = item17.NBot;
						if (nBot != null && Math.Abs(nBot.Z - num38) < 0.5)
						{
							string item4 = $"{nBot.X:F3}_{nBot.Y:F3}_{nBot.Z:F3}";
							if (hashSet2.Add(item4))
							{
								FemSupport femSupport2 = new FemSupport();
								femSupport2.Kind = 0;
								femSupport2.Fixed = new bool[6] { true, true, true, true, true, true };
								femSupport2.ifENWVQWcgL = new HtVec[3]
								{
									new HtVec(1.0, 0.0),
									new HtVec(0.0, 1.0),
									new HtVec(0.0, 0.0, 1.0)
								};
								FemSupport femSupport3 = femSupport2;
								femSupport3.S16NStV6GDI.Add(new HtVec(nBot.X, nBot.Y, nBot.Z));
								femSolverModel2.Supports.Add(femSupport3);
							}
						}
					}
					femSolverModel2.Warnings.Add($"Da tu dong gan {femSolverModel2.Supports.Count} goi ngam tai chan cot (cao do Z = {num38:F2}m) tuong tu ETABS.");
				}
				if (femSolverModel2.QBWNWRMVfiI.Values.All((double v) => v == 0.0))
				{
					femSolverModel2.Warnings.Add("Tự trọng đang bằng 0: đặt hệ số trong mục Tải FEM nếu mô hình ETABS có self-weight.");
				}
				yju4XAN5B8vaWQyoLta7_0.IsBenchmarkModel = false;
				yju4XAN5B8vaWQyoLta7_0.FemModel = femSolverModel2;
				yju4XAN5B8vaWQyoLta7_0.Nodes.Clear();
				for (int num39 = 0; num39 < femSolverModel2.Nodes.Count; num39++)
				{
					HtVec p5 = femSolverModel2.Nodes[num39].P;
					yju4XAN5B8vaWQyoLta7_0.Nodes.Add(new HtNode(num39, p5.X, p5.Y, p5.Z, q8YN4XxHwpx(p5.Z), 0.0, 0.0));
				}
				foreach (HtColumn item18 in list2)
				{
					if (item18.NBot != null && item18.NBot.Id >= 0 && item18.NBot.Id < yju4XAN5B8vaWQyoLta7_0.Nodes.Count)
					{
						item18.NBot = yju4XAN5B8vaWQyoLta7_0.Nodes[item18.NBot.Id];
					}
					if (item18.NTop != null && item18.NTop.Id >= 0 && item18.NTop.Id < yju4XAN5B8vaWQyoLta7_0.Nodes.Count)
					{
						item18.NTop = yju4XAN5B8vaWQyoLta7_0.Nodes[item18.NTop.Id];
					}
				}
				foreach (HtBeam item19 in list)
				{
					if (item19.N1 != null && item19.N1.Id >= 0 && item19.N1.Id < yju4XAN5B8vaWQyoLta7_0.Nodes.Count)
					{
						item19.N1 = yju4XAN5B8vaWQyoLta7_0.Nodes[item19.N1.Id];
					}
					if (item19.N2 != null && item19.N2.Id >= 0 && item19.N2.Id < yju4XAN5B8vaWQyoLta7_0.Nodes.Count)
					{
						item19.N2 = yju4XAN5B8vaWQyoLta7_0.Nodes[item19.N2.Id];
					}
				}
				yju4XAN5B8vaWQyoLta7_0.Beams.Clear();
				yju4XAN5B8vaWQyoLta7_0.Beams.AddRange(list);
				yju4XAN5B8vaWQyoLta7_0.Columns.Clear();
				yju4XAN5B8vaWQyoLta7_0.Columns.AddRange(list2);
				yju4XAN5B8vaWQyoLta7_0.Slabs.Clear();
				yju4XAN5B8vaWQyoLta7_0.Slabs.AddRange(list3);
				yju4XAN5B8vaWQyoLta7_0.ShellMesh.Clear();
				yju4XAN5B8vaWQyoLta7_0.Levels.Clear();
				yju4XAN5B8vaWQyoLta7_0.Levels.AddRange(pGRGfQk0TwU);
				yju4XAN5B8vaWQyoLta7_0.Grids.Clear();
				yju4XAN5B8vaWQyoLta7_0.Grids.AddRange(HuTGf6tiDEc);
				yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Clear();
				yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.AddRange(list14);
				yju4XAN5B8vaWQyoLta7_0.RevitCombinations.Clear();
				yju4XAN5B8vaWQyoLta7_0.RevitCombinations.AddRange(femSolverModel2.Combinations.Values);
				List<HtPhysicalBeamDto> list17 = new List<HtPhysicalBeamDto>();
				List<HtPhysicalColumnDto> list18 = new List<HtPhysicalColumnDto>();
				try
				{
					foreach (FamilyInstance item20 in new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>()
						.ToList())
					{
						if (!(item20.Location is LocationCurve { Curve: Line curve2 }))
						{
							continue;
						}
						HtVec htVec22 = Position(curve2.GetEndPoint(0));
						HtVec htVec23 = Position(curve2.GetEndPoint(1));
						double num40 = RevitDesignDataPusher.eBwN7rewNPM(item20) / 1000.0;
						double num41 = RevitDesignDataPusher.ehWN7Xgx4Ty(item20) / 1000.0;
						Parameter parameter5 = ((Element)item20).get_Parameter(BuiltInParameter.DOOR_NUMBER);
						object obj11;
						if (parameter5 == null)
						{
							obj11 = null;
						}
						else
						{
							obj11 = parameter5.AsString();
							if (obj11 != null)
							{
								goto IL_458e;
							}
						}
						obj11 = item20.Name;
						goto IL_458e;
						IL_45a7:
						object obj12;
						string sectionName3 = (string)obj12;
						int WZ6Gf4US8G0 = q8YN4XxHwpx(Math.Max(htVec22.Z, htVec23.Z));
						string text8 = "";
						try
						{
							ElementId wGFGfkjAKc6 = ((Element)item20).get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM)?.AsElementId();
							if (wGFGfkjAKc6 == null || wGFGfkjAKc6 == ElementId.InvalidElementId)
							{
								wGFGfkjAKc6 = item20.LevelId;
							}
							if (wGFGfkjAKc6 != null && wGFGfkjAKc6 != ElementId.InvalidElementId)
							{
								HtLevel htLevel = pGRGfQk0TwU.FirstOrDefault((HtLevel l) => l.RevitId == wGFGfkjAKc6.bqynAg4Pog4());
								if (htLevel == null)
								{
									Element element5 = document.GetElement(wGFGfkjAKc6);
									Level zBkGfd0PtYH = element5 as Level;
									if (zBkGfd0PtYH != null)
									{
										text8 = zBkGfd0PtYH.Name;
										HtLevel htLevel2 = pGRGfQk0TwU.FirstOrDefault((HtLevel l) => string.Equals(l.Name, zBkGfd0PtYH.Name, StringComparison.OrdinalIgnoreCase));
										if (htLevel2 != null)
										{
											WZ6Gf4US8G0 = htLevel2.StoryIndex;
										}
									}
								}
								else
								{
									WZ6Gf4US8G0 = htLevel.StoryIndex;
									text8 = htLevel.Name;
								}
							}
						}
						catch
						{
						}
						if (!string.IsNullOrEmpty(text8))
						{
							goto IL_4728;
						}
						HtLevel? htLevel3 = pGRGfQk0TwU.FirstOrDefault((HtLevel l) => l.StoryIndex == WZ6Gf4US8G0);
						object obj14;
						if (htLevel3 == null)
						{
							obj14 = null;
						}
						else
						{
							obj14 = htLevel3.Name;
							if (obj14 != null)
							{
								goto IL_489b;
							}
						}
						obj14 = "";
						goto IL_489b;
						IL_489b:
						text8 = (string)obj14;
						goto IL_4728;
						IL_458e:
						string mark = (string)obj11;
						FamilySymbol symbol = item20.Symbol;
						if (symbol == null)
						{
							obj12 = null;
						}
						else
						{
							obj12 = symbol.Name;
							if (obj12 != null)
							{
								goto IL_45a7;
							}
						}
						obj12 = "";
						goto IL_45a7;
						IL_4728:
						RevitDesignDataPusher.RimN70tYMGc(item20, curve2, num40, out var xyz_2, out var xyz_3, out var double_);
						list17.Add(new HtPhysicalBeamDto
						{
							Id = item20.Id.bqynAg4Pog4(),
							Mark = mark,
							SectionName = sectionName3,
							X1 = xyz_2.X * 0.3048,
							Y1 = xyz_2.Y * 0.3048,
							X2 = xyz_3.X * 0.3048,
							Y2 = xyz_3.Y * 0.3048,
							LocX1 = htVec22.X,
							LocY1 = htVec22.Y,
							LocX2 = htVec23.X,
							LocY2 = htVec23.Y,
							YOffset = double_ * 0.3048,
							Width = ((num40 <= 0.0) ? 0.22 : num40),
							Height = ((num41 <= 0.0) ? 0.4 : num41),
							Story = WZ6Gf4US8G0,
							LevelName = text8
						});
					}
					using List<FamilyInstance>.Enumerator enumerator4 = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_StructuralColumns).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>()
						.ToList()
						.GetEnumerator();
					string levelName;
					object obj17;
					FamilyInstance current13;
					string mark2;
					string sectionName4;
					HtVec htVec24;
					double num42;
					double num43;
					double rotationDeg2;
					int pmPGfzkFCmM;
					int EBxGftZilaI;
					for (; enumerator4.MoveNext(); levelName = (string)obj17, list18.Add(new HtPhysicalColumnDto
					{
						Id = current13.Id.bqynAg4Pog4(),
						Mark = mark2,
						SectionName = sectionName4,
						X = htVec24.X,
						Y = htVec24.Y,
						Width = num42,
						Height = num43,
						RotationDeg = rotationDeg2,
						Story = pmPGfzkFCmM,
						TopStory = EBxGftZilaI,
						LevelName = levelName
					}))
					{
						current13 = enumerator4.Current;
						XYZ p6 = XYZ.Zero;
						if (!(current13.Location is LocationPoint locationPoint3))
						{
							if (current13.Location is LocationCurve locationCurve3)
							{
								p6 = (locationCurve3.Curve.GetEndPoint(0) + locationCurve3.Curve.GetEndPoint(1)) * 0.5;
							}
						}
						else
						{
							p6 = locationPoint3.Point;
						}
						htVec24 = Position(p6);
						num42 = D6JN4h4UNko(current13.Symbol, names);
						if (num42 <= 0.0)
						{
							num42 = 0.22;
						}
						num43 = D6JN4h4UNko(current13.Symbol, names2);
						if (!(num43 > 0.0))
						{
							num43 = 0.22;
						}
						rotationDeg2 = 0.0;
						if (current13.Location is LocationPoint locationPoint4)
						{
							rotationDeg2 = locationPoint4.Rotation * 180.0 / Math.PI;
						}
						Parameter parameter6 = ((Element)current13).get_Parameter(BuiltInParameter.DOOR_NUMBER);
						object obj15;
						if (parameter6 == null)
						{
							obj15 = null;
						}
						else
						{
							obj15 = parameter6.AsString();
							if (obj15 != null)
							{
								goto IL_4a05;
							}
						}
						obj15 = current13.Name;
						goto IL_4a05;
						IL_4a05:
						mark2 = (string)obj15;
						FamilySymbol symbol2 = current13.Symbol;
						object obj16;
						if (symbol2 != null)
						{
							obj16 = symbol2.Name;
							if (obj16 != null)
							{
								goto IL_4a26;
							}
						}
						else
						{
							obj16 = null;
						}
						obj16 = "";
						goto IL_4a26;
						IL_4a26:
						sectionName4 = (string)obj16;
						BoundingBoxXYZ boundingBoxXYZ = ((Element)current13).get_BoundingBox((View)null);
						double double_2 = ((boundingBoxXYZ == null) ? htVec24.Z : (t4fN4DjKn4k(boundingBoxXYZ.Min.Z) - lIdN4yrldY1));
						double double_3 = ((boundingBoxXYZ == null) ? htVec24.Z : (t4fN4DjKn4k(boundingBoxXYZ.Max.Z) - lIdN4yrldY1));
						pmPGfzkFCmM = q8YN4XxHwpx(double_2);
						EBxGftZilaI = q8YN4XxHwpx(double_3);
						HtLevel? htLevel4 = pGRGfQk0TwU.FirstOrDefault((HtLevel l) => l.StoryIndex == EBxGftZilaI || l.StoryIndex == pmPGfzkFCmM);
						if (htLevel4 == null)
						{
							obj17 = null;
						}
						else
						{
							obj17 = htLevel4.Name;
							if (obj17 != null)
							{
								continue;
							}
						}
						obj17 = "";
					}
				}
				catch
				{
				}
				yju4XAN5B8vaWQyoLta7_0.PhysicalBeams.Clear();
				yju4XAN5B8vaWQyoLta7_0.PhysicalBeams.AddRange(list17);
				yju4XAN5B8vaWQyoLta7_0.PhysicalColumns.Clear();
				yju4XAN5B8vaWQyoLta7_0.PhysicalColumns.AddRange(list18);
				bool flag6 = false;
				if (list2.Count == 0 && list18.Count > 0)
				{
					foreach (HtPhysicalColumnDto aohGIsEmiXh in list18)
					{
						double num44 = pGRGfQk0TwU.FirstOrDefault((HtLevel l) => l.StoryIndex == aohGIsEmiXh.Story)?.Elevation ?? ((double)aohGIsEmiXh.Story * 3.42);
						double num45 = pGRGfQk0TwU.FirstOrDefault((HtLevel l) => l.StoryIndex == aohGIsEmiXh.TopStory)?.Elevation ?? ((double)(aohGIsEmiXh.Story + 1) * 3.42);
						if (!(num45 > num44))
						{
							num45 = num44 + 3.42;
						}
						HtVec p7 = new HtVec(aohGIsEmiXh.X, aohGIsEmiXh.Y, num44);
						HtVec p8 = new HtVec(aohGIsEmiXh.X, aohGIsEmiXh.Y, num45);
						int num46 = femSolverModel2.AddNode(p7);
						int num47 = femSolverModel2.AddNode(p8);
						int story2 = ((aohGIsEmiXh.TopStory <= 0) ? (aohGIsEmiXh.Story + 1) : aohGIsEmiXh.TopStory);
						HtColumn htColumn = new HtColumn
						{
							Id = aohGIsEmiXh.Id,
							RevitId = aohGIsEmiXh.Id,
							PhysicalId = aohGIsEmiXh.Id,
							PhysicalMark = aohGIsEmiXh.Mark,
							Name = (string.IsNullOrEmpty(aohGIsEmiXh.Mark) ? $"C_{aohGIsEmiXh.Id}" : aohGIsEmiXh.Mark),
							Story = story2,
							L = Math.Max(0.5, num45 - num44),
							Width = ((aohGIsEmiXh.Width <= 0.0) ? 0.22 : aohGIsEmiXh.Width),
							Height = ((aohGIsEmiXh.Height <= 0.0) ? 0.35 : aohGIsEmiXh.Height),
							RotationDeg = aohGIsEmiXh.RotationDeg,
							E = 27500000.0,
							NBot = new HtNode(num46, p7.X, p7.Y, p7.Z, aohGIsEmiXh.Story, 0.0, 0.0),
							NTop = new HtNode(num47, p8.X, p8.Y, p8.Z, story2, 0.0, 0.0)
						};
						list2.Add(htColumn);
						FemMember item5 = new FemMember
						{
							Id = aohGIsEmiXh.Id,
							Name = $"Cot_{aohGIsEmiXh.Id}",
							Column = htColumn,
							p8INSwraEM3 = num46,
							End = num47,
							By4NS6TFQK1 = new HtVec(1.0, 0.0),
							Section = FemSectionProperties.Rectangle(htColumn.Width, htColumn.Height, htColumn.E, 0.2, 25.0)
						};
						femSolverModel2.Members.Add(item5);
					}
					flag6 = true;
				}
				if (list.Count == 0 && list17.Count > 0)
				{
					foreach (HtPhysicalBeamDto VpNGIUILAQL in list17)
					{
						double z = pGRGfQk0TwU.FirstOrDefault((HtLevel l) => l.StoryIndex == VpNGIUILAQL.Story)?.Elevation ?? ((double)VpNGIUILAQL.Story * 3.42);
						HtVec htVec25 = new HtVec(VpNGIUILAQL.LocX1, VpNGIUILAQL.LocY1, z);
						HtVec htVec26 = new HtVec(VpNGIUILAQL.LocX2, VpNGIUILAQL.LocY2, z);
						double length2 = (htVec26 - htVec25).Length;
						if (!(length2 < 0.1))
						{
							int num48 = femSolverModel2.AddNode(htVec25);
							int num49 = femSolverModel2.AddNode(htVec26);
							string text9 = ((Math.Abs(htVec26.X - htVec25.X) < Math.Abs(htVec26.Y - htVec25.Y)) ? "Y" : "X");
							string axisName = ((text9 == "X") ? PRwN42fdPLx((htVec25.Y + htVec26.Y) / 2.0) : WsmN40XFaZR((htVec25.X + htVec26.X) / 2.0));
							HtBeam htBeam = new HtBeam
							{
								Id = VpNGIUILAQL.Id,
								RevitId = VpNGIUILAQL.Id,
								PhysicalId = VpNGIUILAQL.Id,
								PhysicalMark = VpNGIUILAQL.Mark,
								Name = (string.IsNullOrEmpty(VpNGIUILAQL.Mark) ? $"B_{VpNGIUILAQL.Id}" : VpNGIUILAQL.Mark),
								Story = VpNGIUILAQL.Story,
								Dir = text9,
								AxisName = axisName,
								L = length2,
								Width = ((VpNGIUILAQL.Width <= 0.0) ? 0.22 : VpNGIUILAQL.Width),
								Height = ((VpNGIUILAQL.Height <= 0.0) ? 0.4 : VpNGIUILAQL.Height),
								E = 27500000.0,
								N1 = new HtNode(num48, htVec25.X, htVec25.Y, htVec25.Z, VpNGIUILAQL.Story, 0.0, 0.0),
								N2 = new HtNode(num49, htVec26.X, htVec26.Y, htVec26.Z, VpNGIUILAQL.Story, 0.0, 0.0)
							};
							list.Add(htBeam);
							FemMember item6 = new FemMember
							{
								Id = VpNGIUILAQL.Id,
								Name = $"Dam_{VpNGIUILAQL.Id}",
								Beam = htBeam,
								p8INSwraEM3 = num48,
								End = num49,
								By4NS6TFQK1 = new HtVec(0.0, 0.0, 1.0),
								Section = FemSectionProperties.Rectangle(htBeam.Width, htBeam.Height, htBeam.E, 0.2, 25.0)
							};
							femSolverModel2.Members.Add(item6);
						}
					}
					flag6 = true;
				}
				if (flag6)
				{
					yju4XAN5B8vaWQyoLta7_0.Nodes.Clear();
					for (int num50 = 0; num50 < femSolverModel2.Nodes.Count; num50++)
					{
						HtVec p9 = femSolverModel2.Nodes[num50].P;
						yju4XAN5B8vaWQyoLta7_0.Nodes.Add(new HtNode(num50, p9.X, p9.Y, p9.Z, q8YN4XxHwpx(p9.Z), 0.0, 0.0));
					}
					yju4XAN5B8vaWQyoLta7_0.Beams.Clear();
					yju4XAN5B8vaWQyoLta7_0.Beams.AddRange(list);
					yju4XAN5B8vaWQyoLta7_0.Columns.Clear();
					yju4XAN5B8vaWQyoLta7_0.Columns.AddRange(list2);
				}
				foreach (HtColumn c2 in list2)
				{
					HtNode GCgGIekFgSt = c2.NBot ?? c2.NTop;
					if (GCgGIekFgSt == null)
					{
						continue;
					}
					HtPhysicalColumnDto htPhysicalColumnDto = ((c2.PhysicalId <= 0) ? list18.FirstOrDefault((HtPhysicalColumnDto pc) => Math.Sqrt((pc.X - GCgGIekFgSt.X) * (pc.X - GCgGIekFgSt.X) + (pc.Y - GCgGIekFgSt.Y) * (pc.Y - GCgGIekFgSt.Y)) < 0.35) : list18.FirstOrDefault((HtPhysicalColumnDto pc) => pc.Id == c2.PhysicalId));
					if (htPhysicalColumnDto == null)
					{
						continue;
					}
					if (c2.PhysicalId == 0)
					{
						c2.PhysicalId = htPhysicalColumnDto.Id;
						c2.PhysicalMark = htPhysicalColumnDto.Mark;
					}
					if ((!(Math.Abs(c2.RotationDeg) >= 0.0001) || Math.Abs(Math.Abs(c2.RotationDeg) - 180.0) < 1.0) && Math.Abs(htPhysicalColumnDto.RotationDeg) > 0.0001)
					{
						c2.RotationDeg = htPhysicalColumnDto.RotationDeg;
						FemMember femMember6 = femSolverModel2.Members.FirstOrDefault((FemMember mb) => mb.Column == c2);
						if (femMember6 != null)
						{
							double num51 = c2.RotationDeg * Math.PI / 180.0;
							femMember6.By4NS6TFQK1 = new HtVec(Math.Cos(num51), Math.Sin(num51));
							femMember6.Section = FemSectionProperties.nAxNSZMl7dp(c2.Width, c2.Height, femMember6.Section?.E ?? 30000000000.0, femMember6.Section?.Nu ?? 0.2, femMember6.Section?.J8oNSb60Vdb ?? 25000.0);
						}
					}
				}
				string value3 = (flag6 ? " (Tự động chuyển từ cấu kiện vật lý sang sơ đồ tính FEM)" : "");
				string_0 = $"Đã đọc {list.Count} thanh/dầm, {list2.Count} cột, {list3.Count} tấm, {list17.Count} dầm vật lý{value3}. " + string.Join(" ", femSolverModel2.Warnings);
				return true;
			}
			throw new InvalidOperationException("Không đọc được AnalyticalMember hoặc AnalyticalPanel hợp lệ nào trong mô hình Revit.");
			string PRwN42fdPLx(double num52, double num53 = 0.6)
			{
				HtGridLine htGridLine = (from v in HuTGf6tiDEc
					where v.Direction == "X"
					orderby Math.Abs((v.Y1 + v.Y2) / 2.0 - num52)
					select v).FirstOrDefault();
				if (htGridLine == null || Math.Abs((htGridLine.Y1 + htGridLine.Y2) / 2.0 - num52) > num53)
				{
					return "";
				}
				return htGridLine.Name;
			}
			HtNode WfVN4fclDw4(int id, HtVec htVec_0)
			{
				return new HtNode(id, htVec_0.X, htVec_0.Y, htVec_0.Z, q8YN4XxHwpx(htVec_0.Z), 0.0, 0.0);
			}
			string WsmN40XFaZR(double num52, double num53 = 0.6)
			{
				HtGridLine htGridLine = (from v in HuTGf6tiDEc
					where v.Direction == "Y"
					orderby Math.Abs((v.X1 + v.X2) / 2.0 - num52)
					select v).FirstOrDefault();
				if (htGridLine == null || !(Math.Abs((htGridLine.X1 + htGridLine.X2) / 2.0 - num52) <= num53))
				{
					return "";
				}
				return htGridLine.Name;
			}
			int q8YN4XxHwpx(double num52)
			{
				if (pGRGfQk0TwU.Count == 0)
				{
					return 0;
				}
				return pGRGfQk0TwU.OrderBy((HtLevel l) => Math.Abs(l.Elevation - num52)).First().StoryIndex;
			}
		}
		catch (Exception ex6)
		{
			string_0 = ex6.Message;
			yju4XAN5B8vaWQyoLta7_0.FemModel = null;
			HtFemAnalysisRunner.Clear(yju4XAN5B8vaWQyoLta7_0);
			return false;
		}
	}

	private static void LwSN46xwYcA(object object_1, List<FemSupport> list_0)
	{
		BoundaryConditionsType boundaryConditionsType = ((BoundaryConditions)object_1).GetBoundaryConditionsType();
		FemSupport femSupport2 = new FemSupport();
		if (boundaryConditionsType == BoundaryConditionsType.Point)
		{
			femSupport2.Kind = 0;
			femSupport2.S16NStV6GDI.Add(Position(((BoundaryConditions)object_1).Point));
		}
		else if (boundaryConditionsType != BoundaryConditionsType.Line)
		{
			femSupport2.Kind = 2;
			IList<CurveLoop> loops = ((BoundaryConditions)object_1).GetLoops();
			if (loops.Count != 1)
			{
				throw new InvalidOperationException("Gối diện có nhiều vòng biên chưa hỗ trợ.");
			}
			femSupport2.S16NStV6GDI = PrnN4vS7VIK(loops[0]);
		}
		else
		{
			femSupport2.Kind = 1;
			using Curve curve = ((BoundaryConditions)object_1).GetCurve();
			if (!(curve is Line))
			{
				throw new InvalidOperationException("Gối đường cong chưa hỗ trợ.");
			}
			femSupport2.S16NStV6GDI.Add(Position(curve.GetEndPoint(0)));
			femSupport2.S16NStV6GDI.Add(Position(curve.GetEndPoint(1)));
		}
		using (Transform transform = ((BoundaryConditions)object_1).GetDegreesOfFreedomCoordinateSystem())
		{
			femSupport2.ifENWVQWcgL = new HtVec[3]
			{
				Direction(transform.BasisX),
				Direction(transform.BasisY),
				Direction(transform.BasisZ)
			};
		}
		BuiltInParameter[] array = new BuiltInParameter[6]
		{
			BuiltInParameter.BOUNDARY_DIRECTION_X,
			BuiltInParameter.BOUNDARY_DIRECTION_Y,
			BuiltInParameter.BOUNDARY_DIRECTION_Z,
			BuiltInParameter.BOUNDARY_DIRECTION_ROT_X,
			BuiltInParameter.BOUNDARY_DIRECTION_ROT_Y,
			BuiltInParameter.BOUNDARY_DIRECTION_ROT_Z
		};
		BuiltInParameter[] array2 = new BuiltInParameter[6]
		{
			BuiltInParameter.BOUNDARY_RESTRAINT_X,
			BuiltInParameter.BOUNDARY_RESTRAINT_Y,
			BuiltInParameter.BOUNDARY_RESTRAINT_Z,
			BuiltInParameter.BOUNDARY_RESTRAINT_ROT_X,
			BuiltInParameter.BOUNDARY_RESTRAINT_ROT_Y,
			BuiltInParameter.BOUNDARY_RESTRAINT_ROT_Z
		};
		if (femSupport2.Kind == 1)
		{
			array2 = new BuiltInParameter[6]
			{
				BuiltInParameter.BOUNDARY_LINEAR_RESTRAINT_X,
				BuiltInParameter.BOUNDARY_LINEAR_RESTRAINT_Y,
				BuiltInParameter.BOUNDARY_LINEAR_RESTRAINT_Z,
				BuiltInParameter.BOUNDARY_LINEAR_RESTRAINT_ROT_X,
				BuiltInParameter.BOUNDARY_RESTRAINT_ROT_Y,
				BuiltInParameter.BOUNDARY_RESTRAINT_ROT_Z
			};
		}
		if (femSupport2.Kind == 2)
		{
			array2 = new BuiltInParameter[6]
			{
				BuiltInParameter.BOUNDARY_AREA_RESTRAINT_X,
				BuiltInParameter.BOUNDARY_AREA_RESTRAINT_Y,
				BuiltInParameter.BOUNDARY_AREA_RESTRAINT_Z,
				BuiltInParameter.BOUNDARY_RESTRAINT_ROT_X,
				BuiltInParameter.BOUNDARY_RESTRAINT_ROT_Y,
				BuiltInParameter.BOUNDARY_RESTRAINT_ROT_Z
			};
		}
		for (int i = 0; i < 6; i++)
		{
			Parameter parameter = ((Element)object_1).get_Parameter(array[i]);
			if (parameter != null)
			{
				switch ((TranslationRotationValue)parameter.AsInteger())
				{
				case TranslationRotationValue.Release:
					break;
				case TranslationRotationValue.Fixed:
					femSupport2.Fixed[i] = true;
					break;
				default:
					throw new InvalidOperationException("Loại ràng buộc không được hỗ trợ.");
				case TranslationRotationValue.Spring:
				{
					Parameter parameter2 = ((Element)object_1).get_Parameter(array2[i]) ?? throw new InvalidOperationException("Không đọc được độ cứng lò xo.");
					double num = ((i < 3) ? 0.001 : (Math.Pow(t4fN4DjKn4k(1.0), 2.0) / 1000.0));
					femSupport2.JaTNSzI5tB3[i] = parameter2.AsDouble() * num / Math.Pow(t4fN4DjKn4k(1.0), femSupport2.Kind);
					if (femSupport2.JaTNSzI5tB3[i] < 0.0)
					{
						throw new InvalidOperationException("Lò xo có độ cứng âm.");
					}
					break;
				}
				}
			}
			else if (i < 3)
			{
				throw new InvalidOperationException("Không đọc được ràng buộc tịnh tiến.");
			}
		}
		((FemSolverModel)(object)list_0).Supports.Add(femSupport2);
	}

	[CompilerGenerated]
	internal static string f25N4rYv1d8(HtVec htVec_0)
	{
		return $"{Math.Round(htVec_0.X, 3)};{Math.Round(htVec_0.Y, 3)};{Math.Round(htVec_0.Z, 3)}";
	}

	[CompilerGenerated]
	internal static int l4mN4IcmIMj(HtBeam htBeam_0, HtBeam htBeam_1)
	{
		if (htBeam_0.Story == htBeam_1.Story)
		{
			bool flag = htBeam_0.Dir == "X";
			bool flag2 = htBeam_1.Dir == "X";
			if (flag == flag2)
			{
				double num = (htBeam_0.N1.Y + htBeam_0.N2.Y) / 2.0;
				double num2 = (htBeam_1.N1.Y + htBeam_1.N2.Y) / 2.0;
				double num3 = (htBeam_0.N1.X + htBeam_0.N2.X) / 2.0;
				double num4 = (htBeam_1.N1.X + htBeam_1.N2.X) / 2.0;
				if (flag)
				{
					if (Math.Abs(num - num2) <= 0.1)
					{
						return Math.Min(htBeam_0.N1.X, htBeam_0.N2.X).CompareTo(Math.Min(htBeam_1.N1.X, htBeam_1.N2.X));
					}
					return num.CompareTo(num2);
				}
				if (!(Math.Abs(num3 - num4) > 0.1))
				{
					return Math.Min(htBeam_0.N1.Y, htBeam_0.N2.Y).CompareTo(Math.Min(htBeam_1.N1.Y, htBeam_1.N2.Y));
				}
				return num3.CompareTo(num4);
			}
			if (flag)
			{
				return -1;
			}
			return 1;
		}
		return htBeam_0.Story.CompareTo(htBeam_1.Story);
	}

	internal static bool r8c63m6pMuLq3tI4Aif2()
	{
		return Olr2tq6pldZKFQI1ehQx == null;
	}
}
