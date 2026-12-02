using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public static class Section2DElementCollector
{
	internal static object ORWdQZwEtj72AdA1rYdh;

	public static List<Section2DElementItem> hg1CJwAf0kt(UIDocument uidocument_0, Section2DCategory? nullable_0, Action<bool> action_0)
	{
		if (uidocument_0 == null || uidocument_0.Document == null)
		{
			return new List<Section2DElementItem>();
		}
		Document JWcRUgfyvUB = uidocument_0.Document;
		try
		{
			action_0?.Invoke(obj: false);
			string text = ((!nullable_0.HasValue) ? "DẦM, CỘT, VÁCH, MÓNG" : xZ7CJEdm8Mf(nullable_0.Value));
			SelectionPromptBanner.Show("CHỌN CẤU KIỆN " + text + " TRONG MÔ HÌNH 3D / MẶT BẰNG", "Quét chọn một hoặc nhiều cấu kiện để trích xuất hình học tiết diện và triển khai mặt cắt 2D", "Nhấn Finish trên thanh Options (hoặc ESC) để hoàn tất");
			IList<Reference> list = null;
			try
			{
				list = uidocument_0.Selection.PickObjects(ObjectType.Element, new Section2DElementSelectionFilter(nullable_0), "Chọn cấu kiện " + text + " để triển khai mặt cắt 2D");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return new List<Section2DElementItem>();
			}
			if (list == null || list.Count == 0)
			{
				return new List<Section2DElementItem>();
			}
			List<Element> list_ = (from r in list
				select JWcRUgfyvUB.GetElement(r) into e
				where e?.IsValidObject ?? false
				select e).ToList();
			return w13CJfV4LlL(JWcRUgfyvUB, list_);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			action_0?.Invoke(obj: true);
		}
	}

	public static List<Section2DElementItem> k0aCJQo9OYF(UIDocument uidocument_0, bool bool_0)
	{
		if (uidocument_0 == null || uidocument_0.Document == null)
		{
			return new List<Section2DElementItem>();
		}
		Document document = uidocument_0.Document;
		ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new List<BuiltInCategory>
		{
			BuiltInCategory.OST_StructuralFraming,
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_Walls,
			BuiltInCategory.OST_StructuralFoundation
		});
		FilteredElementCollector filteredElementCollector = ((bool_0 && document.ActiveView != null && !(document.ActiveView is ViewDrafting) && !(document.ActiveView is ViewSheet)) ? new FilteredElementCollector(document, document.ActiveView.Id) : new FilteredElementCollector(document));
		List<Element> list = filteredElementCollector.WherePasses(filter).WhereElementIsNotElementType().Where(ytYCJrYRcGe)
			.ToList();
		if ((list.Count == 0) & bool_0)
		{
			list = new FilteredElementCollector(document).WherePasses(filter).WhereElementIsNotElementType().Where(ytYCJrYRcGe)
				.ToList();
		}
		return w13CJfV4LlL(document, list);
	}

	internal static bool iPaCJ6ChkR9(Element element_0)
	{
		if (element_0 == null || element_0.Category == null)
		{
			return false;
		}
		string text;
		string text2;
		object obj;
		if (element_0.Category.Id.bqynAg4Pog4() == -2001300L)
		{
			if (element_0 is Floor)
			{
				return false;
			}
			text = (element_0.Name ?? "").ToLowerInvariant();
			text2 = "";
			if (element_0.Document != null && element_0.Document.GetElement(element_0.GetTypeId()) is ElementType elementType)
			{
				text2 = (elementType.FamilyName + " " + elementType.Name).ToLowerInvariant();
			}
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter != null)
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_0173;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_0173;
		}
		return false;
		IL_0173:
		string text3 = ((string)obj).Trim();
		string text4 = text + " " + text2 + " " + text3.ToLowerInvariant();
		if (text4.Contains("cọc") || text4.Contains("coc") || text4.Contains("pile") || text4.Contains("lót") || text4.Contains("lot"))
		{
			return false;
		}
		if (!Regex.IsMatch(text3, "^P\\d+", RegexOptions.IgnoreCase))
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				double val = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
				double val2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
				if (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z > Math.Max(val, val2) * 1.15)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private static bool ytYCJrYRcGe(Element element_0)
	{
		if (element_0 == null || element_0.Category == null)
		{
			return false;
		}
		long num = element_0.Category.Id.bqynAg4Pog4();
		if (num != -2001300L)
		{
			if (num != -2000011L || !(element_0 is Wall { WallType: not null } wall) || wall.WallType.Kind == WallKind.Basic)
			{
				return true;
			}
			return false;
		}
		return iPaCJ6ChkR9(element_0);
	}

	private static void jUNCJXOKwt5(Element element_0, Section2DElementItem section2DElementItem_0)
	{
		if (element_0 == null || section2DElementItem_0 == null)
		{
			return;
		}
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_FRAME_CUT_LENGTH);
			if (parameter == null || !parameter.HasValue)
			{
				return;
			}
			double num = UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
			if (num >= 100.0)
			{
				double num2 = ((!(element_0.Location is LocationCurve locationCurve) || !(locationCurve.Curve != null)) ? section2DElementItem_0.LengthMm : O1GCJKbHTHa(UnitUtils.ConvertFromInternalUnits(locationCurve.Curve.Length, UnitTypeId.Millimeters))) - num;
				if (!(num2 < 100.0) && num2 <= 2000.0)
				{
					double supportRightMm = (section2DElementItem_0.SupportLeftMm = Math.Round(num2 / 5.0) * 5.0);
					section2DElementItem_0.SupportRightMm = supportRightMm;
				}
			}
		}
		catch
		{
		}
	}

	private static double UR2CJ0Gvlw4(Document document_0, Element element_0)
	{
		if (element_0 != null)
		{
			string[] array = new string[9] { "b", "B", "Width", "Breadth", "bf", "BeRong", "Rong", "Bề rộng", "b Bề rộng" };
			Element element = document_0?.GetElement(element_0.GetTypeId());
			Element[] array2 = new Element[2] { element_0, element };
			foreach (Element element2 in array2)
			{
				if (element2 == null)
				{
					continue;
				}
				string[] array3 = array;
				foreach (string name in array3)
				{
					Parameter parameter = element2.LookupParameter(name);
					if (parameter != null && parameter.StorageType == StorageType.Double && parameter.HasValue)
					{
						double num = parameter.AsDouble();
						if (num >= 0.25 && num <= 6.0)
						{
							return num;
						}
					}
				}
			}
			if (element_0.Location is LocationCurve { Curve: Line curve })
			{
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					XYZ direction = curve.Direction;
					XYZ xYZ = new XYZ(0.0 - direction.Y, direction.X, 0.0);
					if (!(xYZ.GetLength() <= 0.0001))
					{
						xYZ = xYZ.Normalize();
						XYZ[] array4 = new XYZ[4]
						{
							new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, 0.0),
							new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, 0.0),
							new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, 0.0),
							new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, 0.0)
						};
						double num2 = double.MaxValue;
						double num3 = double.MinValue;
						XYZ[] array5 = array4;
						for (int i = 0; i < array5.Length; i++)
						{
							double num4 = array5[i].DotProduct(xYZ);
							if (num4 < num2)
							{
								num2 = num4;
							}
							if (num4 > num3)
							{
								num3 = num4;
							}
						}
						double num5 = num3 - num2;
						if (num5 >= 0.25 && num5 <= 5.0)
						{
							return Math.Max(0.25, Math.Min(5.0, num5));
						}
					}
				}
			}
			return 0.0;
		}
		return 0.0;
	}

	private static double Hu7CJ2Stexy(Document document_0, Element element_0, List<Element> list_0)
	{
		if (element_0 != null)
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (!(element_0.Location is LocationCurve locationCurve) || locationCurve.Curve == null)
			{
				if (boundingBoxXYZ == null)
				{
					return 0.0;
				}
				double val = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X) * 304.8;
				double val2 = (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) * 304.8;
				return O1GCJKbHTHa(Math.Max(val, val2));
			}
			if (locationCurve.Curve is Line line)
			{
				XYZ N1QRUFM1RhN = line.GetEndPoint(0);
				XYZ endPoint = line.GetEndPoint(1);
				double num = N1QRUFM1RhN.DistanceTo(endPoint);
				if (num >= 0.1)
				{
					XYZ xYZ = (endPoint - N1QRUFM1RhN) / num;
					XYZ xYZ2 = new XYZ(xYZ.X, xYZ.Y, 0.0);
					if (xYZ2.GetLength() >= 0.0001)
					{
						double v30RUdZhwhq = Math.Max(0.1, xYZ2.GetLength());
						XYZ pKbRUYy1X29 = xYZ2.Normalize();
						Func<XYZ, double> k7PRUzbbsha = (XYZ pt) => ((pt.X - N1QRUFM1RhN.X) * pKbRUYy1X29.X + (pt.Y - N1QRUFM1RhN.Y) * pKbRUYy1X29.Y) / v30RUdZhwhq;
						double qD4RLVmPnqL = 0.0;
						double yw7RLnaNBcm = num;
						double IKgRLsOYHqG = boundingBoxXYZ?.Min.Z ?? (Math.Min(N1QRUFM1RhN.Z, endPoint.Z) - 1.5);
						double HsyRLHlm02a = boundingBoxXYZ?.Max.Z ?? (Math.Max(N1QRUFM1RhN.Z, endPoint.Z) + 0.5);
						long Qy4RUpBKaQA = element_0.Id.bqynAg4Pog4();
						if (document_0 != null)
						{
							double uLZRLLD79xL = 0.45;
							double ImZRLC5s2Yh = IKgRLsOYHqG - 1.0;
							double nAoRLiRnxVV = HsyRLHlm02a + 1.0;
							Action<XYZ, double, bool> action = (XYZ ptEnd, double curveProjFt, bool isStart) =>
							{
								try
								{
									HashSet<long> hashSet = new HashSet<long> { Qy4RUpBKaQA };
									List<Element> list = new List<Element>();
									using (Outline outline = new Outline(new XYZ(ptEnd.X - uLZRLLD79xL, ptEnd.Y - uLZRLLD79xL, ImZRLC5s2Yh), new XYZ(ptEnd.X + uLZRLLD79xL, ptEnd.Y + uLZRLLD79xL, nAoRLiRnxVV)))
									{
										using BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(outline);
										using ElementMulticategoryFilter filter2 = new ElementMulticategoryFilter(new List<BuiltInCategory>
										{
											BuiltInCategory.OST_StructuralColumns,
											BuiltInCategory.OST_Columns,
											BuiltInCategory.OST_StructuralFraming,
											BuiltInCategory.OST_Walls
										});
										foreach (Element item in new FilteredElementCollector(document_0).WherePasses(filter2).WherePasses(filter).WhereElementIsNotElementType()
											.ToElements())
										{
											if (item != null && hashSet.Add(item.Id.bqynAg4Pog4()))
											{
												list.Add(item);
											}
										}
									}
									if (list_0 != null)
									{
										foreach (Element item2 in list_0)
										{
											if (item2 != null && hashSet.Add(item2.Id.bqynAg4Pog4()))
											{
												BoundingBoxXYZ boundingBoxXYZ2 = item2.get_BoundingBox((View)null);
												if (boundingBoxXYZ2 != null && boundingBoxXYZ2.Max.X >= ptEnd.X - uLZRLLD79xL && boundingBoxXYZ2.Min.X <= ptEnd.X + uLZRLLD79xL && boundingBoxXYZ2.Max.Y >= ptEnd.Y - uLZRLLD79xL && boundingBoxXYZ2.Min.Y <= ptEnd.Y + uLZRLLD79xL && boundingBoxXYZ2.Max.Z >= ImZRLC5s2Yh && boundingBoxXYZ2.Min.Z <= nAoRLiRnxVV)
												{
													list.Add(item2);
												}
											}
										}
									}
									foreach (Element item3 in list)
									{
										if (item3?.Category != null)
										{
											long num2 = item3.Category.Id.bqynAg4Pog4();
											if (num2 == -2001330L || num2 == -2000100L)
											{
												BoundingBoxXYZ boundingBoxXYZ3 = item3.get_BoundingBox((View)null);
												if (boundingBoxXYZ3 != null && !(boundingBoxXYZ3.Max.X - boundingBoxXYZ3.Min.X > 8.5) && boundingBoxXYZ3.Max.Y - boundingBoxXYZ3.Min.Y <= 8.5)
												{
													XYZ[] array = new XYZ[4]
													{
														new XYZ(boundingBoxXYZ3.Min.X, boundingBoxXYZ3.Min.Y, 0.0),
														new XYZ(boundingBoxXYZ3.Max.X, boundingBoxXYZ3.Min.Y, 0.0),
														new XYZ(boundingBoxXYZ3.Max.X, boundingBoxXYZ3.Max.Y, 0.0),
														new XYZ(boundingBoxXYZ3.Min.X, boundingBoxXYZ3.Max.Y, 0.0)
													};
													double num3 = double.MaxValue;
													double num4 = double.MinValue;
													XYZ[] array2 = array;
													foreach (XYZ arg in array2)
													{
														double num5 = k7PRUzbbsha(arg);
														if (!(num5 >= num3))
														{
															num3 = num5;
														}
														if (!(num5 <= num4))
														{
															num4 = num5;
														}
													}
													if (curveProjFt >= num3 - 0.2 && curveProjFt <= num4 + 0.2)
													{
														if (!isStart)
														{
															yw7RLnaNBcm = Math.Max(yw7RLnaNBcm, num4);
														}
														else
														{
															qD4RLVmPnqL = Math.Min(qD4RLVmPnqL, num3);
														}
													}
												}
											}
											else if (item3.Location is LocationCurve { Curve: Line curve })
											{
												if (num2 == -2001320L)
												{
													BoundingBoxXYZ boundingBoxXYZ4 = item3.get_BoundingBox((View)null);
													if (boundingBoxXYZ4 != null && (boundingBoxXYZ4.Max.Z < IKgRLsOYHqG - 0.15 || boundingBoxXYZ4.Min.Z > HsyRLHlm02a + 0.15))
													{
														continue;
													}
												}
												XYZ endPoint2 = curve.GetEndPoint(0);
												XYZ endPoint3 = curve.GetEndPoint(1);
												XYZ xYZ3 = new XYZ(endPoint3.X - endPoint2.X, endPoint3.Y - endPoint2.Y, 0.0);
												double length = xYZ3.GetLength();
												if (!(length < 0.2))
												{
													XYZ xYZ4 = xYZ3 / length;
													double num6 = pKbRUYy1X29.X * xYZ4.Y - pKbRUYy1X29.Y * xYZ4.X;
													if (!(Math.Abs(pKbRUYy1X29.X * xYZ4.X + pKbRUYy1X29.Y * xYZ4.Y) >= 0.35) && !(Math.Abs(num6) < 0.9))
													{
														double num7 = endPoint2.X - N1QRUFM1RhN.X;
														double num8 = endPoint2.Y - N1QRUFM1RhN.Y;
														double num9 = (num7 * xYZ4.Y - num8 * xYZ4.X) / num6;
														double num10 = (num7 * pKbRUYy1X29.Y - num8 * pKbRUYy1X29.X) / num6;
														if (!(num10 < -0.65) && !(num10 > length + 0.65))
														{
															double num11 = ((item3 is Wall wall) ? wall.Width : ((!(item3 is FamilyInstance element_1)) ? 0.0 : UR2CJ0Gvlw4(document_0, element_1)));
															if (!(num11 <= 0.1) && !(num11 > 5.0))
															{
																double num12 = num9 / v30RUdZhwhq;
																double num13 = 0.5 * num11 / Math.Abs(num6) / v30RUdZhwhq;
																if (Math.Abs(curveProjFt - num12) <= num13 + 0.2)
																{
																	if (!isStart)
																	{
																		yw7RLnaNBcm = Math.Max(yw7RLnaNBcm, num12 + num13);
																	}
																	else
																	{
																		qD4RLVmPnqL = Math.Min(qD4RLVmPnqL, num12 - num13);
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
								catch
								{
								}
							};
							action(N1QRUFM1RhN, 0.0, arg3: true);
							action(endPoint, num, arg3: false);
						}
						return O1GCJKbHTHa((yw7RLnaNBcm - qD4RLVmPnqL) * 304.8);
					}
					return O1GCJKbHTHa(UnitUtils.ConvertFromInternalUnits(num, UnitTypeId.Millimeters));
				}
				return O1GCJKbHTHa(UnitUtils.ConvertFromInternalUnits(num, UnitTypeId.Millimeters));
			}
			return O1GCJKbHTHa(UnitUtils.ConvertFromInternalUnits(locationCurve.Curve.Length, UnitTypeId.Millimeters));
		}
		return 0.0;
	}

	public static List<Section2DElementItem> w13CJfV4LlL(Document document_0, List<Element> list_0)
	{
		List<Section2DElementItem> list = new List<Section2DElementItem>();
		if (document_0 == null || list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		List<Level> list_1 = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		List<Grid> list_2 = new FilteredElementCollector(document_0).OfClass(typeof(Grid)).Cast<Grid>().ToList();
		List<Floor> list_3 = new FilteredElementCollector(document_0).OfClass(typeof(Floor)).Cast<Floor>().ToList();
		List<Element> list_4 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToList();
		List<Element> list_5 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToList()
			.Where(HLQCJWOQljK)
			.ToList();
		List<(Element, Section2DCategory, FoundationSubType, int, double, double, string, string, string, double, double, double, double, double, double, double, double, double, string)> list2 = new List<(Element, Section2DCategory, FoundationSubType, int, double, double, string, string, string, double, double, double, double, double, double, double, double, double, string)>();
		foreach (Element item in list_0)
		{
			if (item != null && item.Category != null)
			{
				Section2DCategory? section2DCategory = eOPCJSiGTQg(item);
				if (section2DCategory.HasValue && (section2DCategory.Value != Section2DCategory.Foundation || iPaCJ6ChkR9(item)))
				{
					xUbCJ8frtbE(document_0, item, section2DCategory.Value, list_1, list_2, list_3, list_4, list_5, out var foundationSubType_, out var int_, out var double_, out var double_2, out var string_, out var string_2, out var string_3, out var double_3, out var double_4, out var double_5, out var double_6, out var double_7, out var double_8, out var double_9, out var double_10, out var double_11, out var string_4);
					list2.Add((item, section2DCategory.Value, foundationSubType_, int_, double_, double_2, string_, string_2, string_3, double_3, double_4, double_5, double_6, double_7, double_8, double_9, double_10, double_11, string_4));
				}
			}
		}
		foreach (IGrouping<string, (Element, Section2DCategory, FoundationSubType, int, double, double, string, string, string, double, double, double, double, double, double, double, double, double, string)> item2 in list2.GroupBy(((Element Elem, Section2DCategory Cat, FoundationSubType FoundSub, int PileCount, double PileDia, double PileSpacing, string Mark, string LevelName, string TypeName, double W, double H, double L, double SlabL, double SlabR, double BaseH1, double ChamferH2, double ColW, double ColD, string GridName) x) => $"{(int)x.Cat}|{(int)x.FoundSub}|{x.Mark.ToUpperInvariant()}|{x.W:F0}x{x.H:F0}x{x.L:F0}|{x.LevelName}").OrderBy((IGrouping<string, (Element Elem, Section2DCategory Cat, FoundationSubType FoundSub, int PileCount, double PileDia, double PileSpacing, string Mark, string LevelName, string TypeName, double W, double H, double L, double SlabL, double SlabR, double BaseH1, double ChamferH2, double ColW, double ColD, string GridName)> g) => g.First().Cat).ThenBy((IGrouping<string, (Element Elem, Section2DCategory Cat, FoundationSubType FoundSub, int PileCount, double PileDia, double PileSpacing, string Mark, string LevelName, string TypeName, double W, double H, double L, double SlabL, double SlabR, double BaseH1, double ChamferH2, double ColW, double ColD, string GridName)> g) => g.First().LevelName)
			.ThenBy((IGrouping<string, (Element Elem, Section2DCategory Cat, FoundationSubType FoundSub, int PileCount, double PileDia, double PileSpacing, string Mark, string LevelName, string TypeName, double W, double H, double L, double SlabL, double SlabR, double BaseH1, double ChamferH2, double ColW, double ColD, string GridName)> g) => g.First().Mark)
			.ToList())
		{
			(Element, Section2DCategory, FoundationSubType, int, double, double, string, string, string, double, double, double, double, double, double, double, double, double, string) tuple = item2.First();
			Section2DRebarSpec section2DRebarSpec = cYJCJytMNQn(tuple.Item2, tuple.Item10, tuple.Item11, tuple.Item12);
			if (tuple.Item2 == Section2DCategory.Foundation)
			{
				if (tuple.Item3 != FoundationSubType.PileCapFooting)
				{
					if (tuple.Item3 == FoundationSubType.StripFooting)
					{
						section2DRebarSpec.FoundStripBeamWidthMm = Math.Max(250.0, tuple.Item17);
						section2DRebarSpec.FoundStripBeamHeightMm = Math.Max(500.0, tuple.Item11 + 200.0);
					}
				}
				else
				{
					section2DRebarSpec.FoundPileCount = Math.Max(1, tuple.Item4);
					section2DRebarSpec.FoundPileDiaMm = Math.Max(200.0, tuple.Item5);
					section2DRebarSpec.FoundPileSpacingMm = Math.Max(500.0, tuple.Item6);
				}
			}
			Section2DElementItem section2DElementItem = new Section2DElementItem
			{
				IsSelected = true,
				Category = tuple.Item2,
				FoundationSubType = tuple.Item3,
				Mark = tuple.Item7,
				LevelName = tuple.Item8,
				TypeName = tuple.Item9,
				WidthMm = tuple.Item10,
				HeightMm = tuple.Item11,
				LengthMm = tuple.Item12,
				SlabLeftThickMm = tuple.Item13,
				SlabRightThickMm = tuple.Item14,
				BaseHeightH1Mm = tuple.Item15,
				ChamferHeightH2Mm = tuple.Item16,
				ColWidthMm = tuple.Item17,
				ColDepthMm = tuple.Item18,
				GridAxisName = tuple.Item19,
				ElementIds = item2.Select(((Element Elem, Section2DCategory Cat, FoundationSubType FoundSub, int PileCount, double PileDia, double PileSpacing, string Mark, string LevelName, string TypeName, double W, double H, double L, double SlabL, double SlabR, double BaseH1, double ChamferH2, double ColW, double ColD, string GridName) x) => x.Elem.Id).ToList(),
				RebarSpec = section2DRebarSpec
			};
			if (tuple.Item2 == Section2DCategory.Beam)
			{
				jUNCJXOKwt5(tuple.Item1, section2DElementItem);
			}
			lhZCJujpZYE(document_0, tuple.Item1, section2DElementItem);
			Section2DElementStateStorage.WSoCbuNsfBl(document_0, tuple.Item1, section2DElementItem);
			list.Add(section2DElementItem);
		}
		List<Section2DElementItem> source = eFjCJIt49WE();
		foreach (Section2DCategory axVRL9uJB21 in Enum.GetValues(typeof(Section2DCategory)))
		{
			if (list.Any((Section2DElementItem x) => x.Category == axVRL9uJB21))
			{
				continue;
			}
			foreach (Section2DElementItem item3 in source.Where((Section2DElementItem d) => d.Category == axVRL9uJB21))
			{
				Section2DElementStateStorage.WSoCbuNsfBl(document_0, null, item3);
				list.Add(item3);
			}
		}
		return list;
	}

	public static List<Section2DElementItem> eFjCJIt49WE()
	{
		List<Section2DElementItem> list = new List<Section2DElementItem>
		{
			new Section2DElementItem
			{
				Category = Section2DCategory.Beam,
				Mark = "D1",
				LevelName = "Tầng 2",
				TypeName = "Dầm 300x600",
				WidthMm = 300.0,
				HeightMm = 600.0,
				LengthMm = 6000.0,
				SlabLeftThickMm = 120.0,
				SlabRightThickMm = 120.0,
				GridAxisName = "B",
				RebarSpec = cYJCJytMNQn(Section2DCategory.Beam, 300.0, 600.0, 6000.0)
			},
			new Section2DElementItem
			{
				Category = Section2DCategory.Beam,
				Mark = "D2",
				LevelName = "Tầng 2",
				TypeName = "Dầm 220x450",
				WidthMm = 220.0,
				HeightMm = 450.0,
				LengthMm = 4800.0,
				SlabLeftThickMm = 100.0,
				SlabRightThickMm = 0.0,
				GridAxisName = "A",
				RebarSpec = cYJCJytMNQn(Section2DCategory.Beam, 220.0, 450.0, 4800.0)
			},
			new Section2DElementItem
			{
				Category = Section2DCategory.Column,
				Mark = "C1",
				LevelName = "Tầng 1",
				TypeName = "Cột 400x600",
				WidthMm = 400.0,
				HeightMm = 600.0,
				LengthMm = 3600.0,
				GridAxisName = "B-2",
				RebarSpec = cYJCJytMNQn(Section2DCategory.Column, 400.0, 600.0, 3600.0)
			},
			new Section2DElementItem
			{
				Category = Section2DCategory.Column,
				Mark = "C2",
				LevelName = "Tầng 1",
				TypeName = "Cột 300x300",
				WidthMm = 300.0,
				HeightMm = 300.0,
				LengthMm = 3600.0,
				GridAxisName = "A-1",
				RebarSpec = cYJCJytMNQn(Section2DCategory.Column, 300.0, 300.0, 3600.0)
			},
			new Section2DElementItem
			{
				Category = Section2DCategory.Wall,
				Mark = "V1",
				LevelName = "Tầng 1",
				TypeName = "Vách cứng 250x2000",
				WidthMm = 250.0,
				HeightMm = 3600.0,
				LengthMm = 2000.0,
				GridAxisName = "C",
				RebarSpec = cYJCJytMNQn(Section2DCategory.Wall, 250.0, 3600.0, 2000.0)
			},
			new Section2DElementItem
			{
				Category = Section2DCategory.Foundation,
				FoundationSubType = FoundationSubType.IsolatedFooting,
				Mark = "MĐ-1",
				LevelName = "Móng",
				TypeName = "Móng đơn 1600x1800x600",
				WidthMm = 1600.0,
				LengthMm = 1800.0,
				HeightMm = 600.0,
				BaseHeightH1Mm = 300.0,
				ChamferHeightH2Mm = 300.0,
				ColWidthMm = 300.0,
				ColDepthMm = 400.0,
				GridAxisName = "1",
				RebarSpec = cYJCJytMNQn(Section2DCategory.Foundation, 1600.0, 600.0, 1800.0)
			}
		};
		Section2DRebarSpec section2DRebarSpec = cYJCJytMNQn(Section2DCategory.Foundation, 1500.0, 500.0, 4800.0);
		section2DRebarSpec.FoundStripBeamWidthMm = 350.0;
		section2DRebarSpec.FoundStripBeamHeightMm = 700.0;
		section2DRebarSpec.FoundStripTopCount = 4;
		section2DRebarSpec.FoundStripTopDia = 20;
		section2DRebarSpec.FoundStripBotCount = 4;
		section2DRebarSpec.FoundStripBotDia = 20;
		section2DRebarSpec.FoundStripStirrupDia = 8;
		section2DRebarSpec.FoundStripStirrupSpacing = 150;
		list.Add(new Section2DElementItem
		{
			Category = Section2DCategory.Foundation,
			FoundationSubType = FoundationSubType.StripFooting,
			Mark = "MB-1",
			LevelName = "Móng",
			TypeName = "Móng băng 1500x4800 (Dầm 350x700)",
			WidthMm = 1500.0,
			LengthMm = 4800.0,
			HeightMm = 500.0,
			BaseHeightH1Mm = 250.0,
			ChamferHeightH2Mm = 250.0,
			ColWidthMm = 350.0,
			ColDepthMm = 400.0,
			GridAxisName = "B",
			RebarSpec = section2DRebarSpec
		});
		Section2DRebarSpec section2DRebarSpec2 = cYJCJytMNQn(Section2DCategory.Foundation, 1800.0, 800.0, 1800.0);
		section2DRebarSpec2.FoundPileCount = 4;
		section2DRebarSpec2.FoundPileDiaMm = 350.0;
		section2DRebarSpec2.FoundPileSpacingMm = 1050.0;
		section2DRebarSpec2.FoundPileEmbedMm = 100.0;
		section2DRebarSpec2.FoundPileAnchorDia = 18;
		list.Add(new Section2DElementItem
		{
			Category = Section2DCategory.Foundation,
			FoundationSubType = FoundationSubType.PileCapFooting,
			Mark = "ĐC-1",
			LevelName = "Móng",
			TypeName = "Đài cọc 4 cọc D350 (1800x1800x800)",
			WidthMm = 1800.0,
			LengthMm = 1800.0,
			HeightMm = 800.0,
			BaseHeightH1Mm = 800.0,
			ChamferHeightH2Mm = 0.0,
			ColWidthMm = 400.0,
			ColDepthMm = 400.0,
			GridAxisName = "2",
			RebarSpec = section2DRebarSpec2
		});
		return list;
	}

	public static Section2DRebarSpec cYJCJytMNQn(Section2DCategory section2DCategory_0, double double_0, double double_1, double double_2)
	{
		Section2DRebarSpec section2DRebarSpec = new Section2DRebarSpec();
		switch (section2DCategory_0)
		{
		case Section2DCategory.Foundation:
			section2DRebarSpec.CoverMm = 50.0;
			section2DRebarSpec.FoundBotXDia = 14;
			section2DRebarSpec.FoundBotXSpacing = 150;
			section2DRebarSpec.FoundBotYDia = 14;
			section2DRebarSpec.FoundBotYSpacing = 150;
			section2DRebarSpec.FoundHasTopMesh = double_1 >= 800.0;
			section2DRebarSpec.FoundTopXDia = 12;
			section2DRebarSpec.FoundTopXSpacing = 200;
			section2DRebarSpec.FoundHookHeightMm = Math.Max(150.0, Math.Round((double_1 - 100.0) * 0.5 / 10.0) * 10.0);
			section2DRebarSpec.FoundColStarterCount = 6;
			section2DRebarSpec.FoundColStarterDia = 18;
			section2DRebarSpec.FoundColTieDia = 8;
			section2DRebarSpec.FoundColTieSpacing = 150;
			section2DRebarSpec.FoundLeanConcreteThickMm = 100.0;
			break;
		case Section2DCategory.Column:
		{
			section2DRebarSpec.CoverMm = 35.0;
			Section2DRebarSpec section2DRebarSpec3 = section2DRebarSpec;
			int colBarsX;
			if (double_0 < 500.0)
			{
				colBarsX = ((double_0 < 300.0) ? 2 : 3);
			}
			else
			{
				colBarsX = 4;
			}
			section2DRebarSpec3.ColBarsX = colBarsX;
			Section2DRebarSpec section2DRebarSpec4 = section2DRebarSpec;
			int colBarsY;
			if (double_1 < 550.0)
			{
				colBarsY = ((double_1 < 300.0) ? 2 : 3);
			}
			else
			{
				colBarsY = 4;
			}
			section2DRebarSpec4.ColBarsY = colBarsY;
			section2DRebarSpec.ColCornerDia = ((Math.Max(double_0, double_1) < 500.0) ? 20 : 22);
			section2DRebarSpec.ColSideDia = section2DRebarSpec.ColCornerDia;
			section2DRebarSpec.ColTieDia = 8;
			section2DRebarSpec.ColTieSpacing = 150;
			section2DRebarSpec.ColTiePattern = ((section2DRebarSpec.ColBarsX >= 3 && section2DRebarSpec.ColBarsY >= 3) ? ColumnTiePattern.BoxWithDiamond : ColumnTiePattern.SingleBox);
			break;
		}
		case Section2DCategory.Wall:
			section2DRebarSpec.CoverMm = 30.0;
			section2DRebarSpec.WallBoundaryLengthMm = Math.Max(300.0, Math.Min(600.0, Math.Round(double_2 * 0.2 / 50.0) * 50.0));
			section2DRebarSpec.WallBoundaryPairs = 3;
			section2DRebarSpec.WallBoundaryDia = 18;
			section2DRebarSpec.WallBoundaryTieDia = 8;
			section2DRebarSpec.WallBoundaryTieSpacing = 150;
			section2DRebarSpec.WallWebVertDia = 12;
			section2DRebarSpec.WallWebVertSpacing = 200;
			section2DRebarSpec.WallWebHorizDia = 10;
			section2DRebarSpec.WallWebHorizSpacing = 200;
			section2DRebarSpec.WallCTieDia = 8;
			section2DRebarSpec.WallCTieSpacing = 400;
			break;
		case Section2DCategory.Beam:
		{
			section2DRebarSpec.CoverMm = 30.0;
			Section2DRebarSpec section2DRebarSpec2 = section2DRebarSpec;
			int beamTopMainCount;
			if (double_0 < 350.0)
			{
				beamTopMainCount = ((double_0 < 250.0) ? 2 : 3);
			}
			else
			{
				beamTopMainCount = 4;
			}
			section2DRebarSpec2.BeamTopMainCount = beamTopMainCount;
			section2DRebarSpec.BeamTopMainDia = ((double_1 < 550.0) ? 18 : 20);
			section2DRebarSpec.BeamTopAddLeftCount = ((double_0 < 250.0) ? 1 : 2);
			section2DRebarSpec.BeamTopAddRightCount = ((double_0 < 250.0) ? 1 : 2);
			section2DRebarSpec.BeamTopAddDia = section2DRebarSpec.BeamTopMainDia;
			section2DRebarSpec.BeamBotMainCount = section2DRebarSpec.BeamTopMainCount;
			section2DRebarSpec.BeamBotMainDia = section2DRebarSpec.BeamTopMainDia;
			section2DRebarSpec.BeamBotAddMidCount = ((double_0 < 250.0) ? 1 : 2);
			section2DRebarSpec.BeamBotAddDia = section2DRebarSpec.BeamBotMainDia;
			section2DRebarSpec.BeamSideBarPairs = ((double_1 < 700.0) ? ((double_1 >= 500.0) ? 1 : 0) : 2);
			section2DRebarSpec.BeamSideBarDia = 12;
			section2DRebarSpec.BeamStirrupDia = ((double_1 < 500.0) ? 6 : 8);
			section2DRebarSpec.BeamStirrupSupportSpacing = 100;
			section2DRebarSpec.BeamStirrupMidSpacing = 200;
			section2DRebarSpec.BeamStirrupLegs = ((double_0 < 400.0) ? 2 : 4);
			break;
		}
		}
		return section2DRebarSpec;
	}

	private static Section2DCategory? eOPCJSiGTQg(Element element_0)
	{
		if (element_0?.Category != null)
		{
			long num = element_0.Category.Id.bqynAg4Pog4();
			if (num != -2001320L)
			{
				if (num != -2001330L)
				{
					if (num != -2000011L)
					{
						if (num != -2001300L || element_0 is Floor)
						{
							return null;
						}
						return Section2DCategory.Foundation;
					}
					return Section2DCategory.Wall;
				}
				return Section2DCategory.Column;
			}
			return Section2DCategory.Beam;
		}
		return null;
	}

	internal static bool HLQCJWOQljK(Element element_0)
	{
		if (element_0 == null || element_0.Category == null)
		{
			return false;
		}
		string text;
		string text2;
		object obj;
		if (element_0.Category.Id.bqynAg4Pog4() == -2001300L)
		{
			if (element_0 is Floor)
			{
				return false;
			}
			text = (element_0.Name ?? "").ToLowerInvariant();
			text2 = "";
			if (element_0.Document != null && element_0.Document.GetElement(element_0.GetTypeId()) is ElementType elementType)
			{
				text2 = (elementType.FamilyName + " " + elementType.Name).ToLowerInvariant();
			}
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter == null)
			{
				obj = null;
			}
			else
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_00ba;
				}
			}
			obj = "";
			goto IL_00ba;
		}
		return false;
		IL_00ba:
		string text3 = ((string)obj).Trim();
		string text4 = text + " " + text2 + " " + text3.ToLowerInvariant();
		if (text4.Contains("lót") || text4.Contains("lot"))
		{
			return false;
		}
		if (!text4.Contains("cọc") && !text4.Contains("coc") && !text4.Contains("pile") && !Regex.IsMatch(text3, "^P\\d+", RegexOptions.IgnoreCase))
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				double val = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
				double val2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
				if (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z > Math.Max(val, val2) * 1.15)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private static void xUbCJ8frtbE(Document document_0, Element element_0, Section2DCategory section2DCategory_0, List<Level> list_0, List<Grid> list_1, List<Floor> list_2, List<Element> list_3, List<Element> list_4, out FoundationSubType foundationSubType_0, out int int_0, out double double_0, out double double_1, out string string_0, out string string_1, out string string_2, out double double_2, out double double_3, out double double_4, out double double_5, out double double_6, out double double_7, out double double_8, out double double_9, out double double_10, out string string_3)
	{
		Element element = document_0.GetElement(element_0.GetTypeId());
		object obj;
		if (element != null)
		{
			obj = element.Name;
			if (obj != null)
			{
				goto IL_0027;
			}
		}
		else
		{
			obj = null;
		}
		obj = element_0.Name ?? "";
		goto IL_0027;
		IL_0027:
		string_2 = (string)obj;
		foundationSubType_0 = FoundationSubType.IsolatedFooting;
		int_0 = 4;
		double_0 = 350.0;
		double_1 = 1050.0;
		string_0 = DJgCJ1JQRJc(element_0, element, section2DCategory_0);
		string_1 = NaHCJ7Q9LbC(document_0, element_0, list_0);
		double_2 = 300.0;
		double_3 = 600.0;
		double_4 = 4000.0;
		double_5 = 0.0;
		double_6 = 0.0;
		double_7 = 300.0;
		double_8 = 200.0;
		double_9 = 300.0;
		double_10 = 400.0;
		string_3 = "1";
		BoundingBoxXYZ EpjRUKOebmH = element_0.get_BoundingBox((View)null);
		XYZ xyz_ = ((EpjRUKOebmH == null) ? XYZ.Zero : ((EpjRUKOebmH.Min + EpjRUKOebmH.Max) * 0.5));
		string_3 = YPPCJO0O3Nt(xyz_, list_1);
		switch (section2DCategory_0)
		{
		case Section2DCategory.Foundation:
		{
			double? num2 = c6TCJgcGy02(element, "Width", "B", "b", "Rộng", "Bề rộng") ?? c6TCJgcGy02(element_0, "Width", "B", "b", "Rộng", "Bề rộng");
			double? num3 = c6TCJgcGy02(element, "Length", "L", "l", "Dài", "Chiều dài") ?? c6TCJgcGy02(element_0, "Length", "L", "l", "Dài", "Chiều dài");
			double? num4 = c6TCJgcGy02(element, "Foundation Thickness", "Thickness", "H", "h", "Cao", "Chiều cao") ?? c6TCJgcGy02(element_0, "Foundation Thickness", "Thickness", "H", "h", "Cao", "Chiều cao");
			if (EpjRUKOebmH != null)
			{
				if (!num2.HasValue)
				{
					num2 = (EpjRUKOebmH.Max.X - EpjRUKOebmH.Min.X) * 304.8;
				}
				if (!num3.HasValue)
				{
					num3 = (EpjRUKOebmH.Max.Y - EpjRUKOebmH.Min.Y) * 304.8;
				}
				if (!num4.HasValue)
				{
					num4 = (EpjRUKOebmH.Max.Z - EpjRUKOebmH.Min.Z) * 304.8;
				}
			}
			double_2 = O1GCJKbHTHa(Math.Max(500.0, num2 ?? 1500.0));
			double_4 = O1GCJKbHTHa(Math.Max(500.0, num3 ?? 1500.0));
			double_3 = O1GCJKbHTHa(Math.Max(250.0, num4 ?? 500.0));
			double? num5 = c6TCJgcGy02(element_0, "h1", "H1", "Chiều cao đế") ?? c6TCJgcGy02(element, "h1", "H1", "Chiều cao đế");
			if (!c6TCJgcGy02(element_0, "h2", "H2", "Chiều cao vát").HasValue)
			{
				c6TCJgcGy02(element, "h2", "H2", "Chiều cao vát");
			}
			if (!num5.HasValue || !(num5.Value >= 100.0))
			{
				double_7 = O1GCJKbHTHa(double_3 * 0.55);
				double_8 = Math.Max(0.0, double_3 - double_7);
			}
			else
			{
				double_7 = O1GCJKbHTHa(num5.Value);
				double_8 = Math.Max(0.0, double_3 - double_7);
			}
			if (EpjRUKOebmH != null && list_3 != null)
			{
				Element element2 = list_3.FirstOrDefault((Element c) =>
				{
					BoundingBoxXYZ boundingBoxXYZ4 = c.get_BoundingBox((View)null);
					return boundingBoxXYZ4 != null && !(boundingBoxXYZ4.Max.X < EpjRUKOebmH.Min.X - 0.2) && boundingBoxXYZ4.Min.X <= EpjRUKOebmH.Max.X + 0.2 && boundingBoxXYZ4.Max.Y >= EpjRUKOebmH.Min.Y - 0.2 && boundingBoxXYZ4.Min.Y <= EpjRUKOebmH.Max.Y + 0.2 && boundingBoxXYZ4.Min.Z <= EpjRUKOebmH.Max.Z + 3.0 && boundingBoxXYZ4.Max.Z >= EpjRUKOebmH.Min.Z - 0.5;
				});
				if (element2 != null)
				{
					Element element3 = document_0.GetElement(element2.GetTypeId());
					BoundingBoxXYZ boundingBoxXYZ = element2.get_BoundingBox((View)null);
					double_9 = O1GCJKbHTHa(c6TCJgcGy02(element3, "b", "B", "Width") ?? ((boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X) * 304.8));
					double_10 = O1GCJKbHTHa(c6TCJgcGy02(element3, "h", "H", "Depth") ?? ((boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) * 304.8));
				}
			}
			string text = (string_2 + " " + element_0.Name + " " + string_0).ToLowerInvariant();
			List<BoundingBoxXYZ> list = new List<BoundingBoxXYZ>();
			if (EpjRUKOebmH != null && list_4 != null && list_4.Count > 0)
			{
				foreach (Element item in list_4)
				{
					BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 != null)
					{
						XYZ xYZ = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) * 0.5;
						if (xYZ.X >= EpjRUKOebmH.Min.X - 0.5 && xYZ.X <= EpjRUKOebmH.Max.X + 0.5 && xYZ.Y >= EpjRUKOebmH.Min.Y - 0.5 && xYZ.Y <= EpjRUKOebmH.Max.Y + 0.5 && boundingBoxXYZ2.Min.Z < EpjRUKOebmH.Max.Z)
						{
							list.Add(boundingBoxXYZ2);
						}
					}
				}
			}
			double num6 = Math.Max(double_2, double_4) / Math.Max(1.0, Math.Min(double_2, double_4));
			if (list.Count > 0 || text.Contains("đài") || text.Contains("dai") || text.Contains("đc") || text.Contains("dc"))
			{
				foundationSubType_0 = FoundationSubType.PileCapFooting;
				double_7 = double_3;
				double_8 = 0.0;
				if (list.Count <= 0)
				{
					break;
				}
				int_0 = list.Count;
				BoundingBoxXYZ boundingBoxXYZ3 = list[0];
				double_0 = O1GCJKbHTHa(Math.Max(200.0, Math.Min(boundingBoxXYZ3.Max.X - boundingBoxXYZ3.Min.X, boundingBoxXYZ3.Max.Y - boundingBoxXYZ3.Min.Y) * 304.8));
				if (list.Count < 2)
				{
					break;
				}
				XYZ xYZ2 = (list[0].Min + list[0].Max) * 0.5;
				double num7 = double.MaxValue;
				for (int num8 = 1; num8 < list.Count; num8++)
				{
					XYZ xYZ3 = (list[num8].Min + list[num8].Max) * 0.5;
					double num9 = Math.Sqrt(Math.Pow((xYZ3.X - xYZ2.X) * 304.8, 2.0) + Math.Pow((xYZ3.Y - xYZ2.Y) * 304.8, 2.0));
					if (!(num9 <= 300.0) && num9 < num7)
					{
						num7 = num9;
					}
				}
				if (num7 < double.MaxValue)
				{
					double_1 = O1GCJKbHTHa(num7);
				}
			}
			else if (!(element_0 is WallFoundation) && !(num6 >= 2.15) && !text.Contains("băng") && !text.Contains("bang") && !text.Contains("strip") && !text.StartsWith("mb"))
			{
				foundationSubType_0 = FoundationSubType.IsolatedFooting;
			}
			else
			{
				foundationSubType_0 = FoundationSubType.StripFooting;
				if (double_2 > double_4)
				{
					double num10 = double_2;
					double_2 = double_4;
					double_4 = num10;
				}
			}
			break;
		}
		case Section2DCategory.Beam:
		{
			double? num13 = c6TCJgcGy02(element, "b", "B", "Width", "bf", "BeRong", "Bề rộng", "Rộng") ?? c6TCJgcGy02(element_0, "b", "B", "Width", "bf", "BeRong", "Bề rộng", "Rộng");
			double? num14 = c6TCJgcGy02(element, "h", "H", "Depth", "d", "ChieuCao", "Chiều cao", "Cao") ?? c6TCJgcGy02(element_0, "h", "H", "Depth", "d", "ChieuCao", "Chiều cao", "Cao");
			if ((!num13.HasValue || !num14.HasValue) && QbOCJqEHUyE(string_2 + " " + element_0.Name, out var double_13, out var double_14))
			{
				if (!num13.HasValue)
				{
					num13 = double_13;
				}
				if (!num14.HasValue)
				{
					num14 = double_14;
				}
			}
			double_2 = O1GCJKbHTHa(num13 ?? 300.0);
			double_3 = O1GCJKbHTHa(num14 ?? 600.0);
			double_4 = Hu7CJ2Stexy(document_0, element_0, list_3);
			if (!(double_4 > 10.0) && EpjRUKOebmH != null)
			{
				double val3 = (EpjRUKOebmH.Max.X - EpjRUKOebmH.Min.X) * 304.8;
				double val4 = (EpjRUKOebmH.Max.Y - EpjRUKOebmH.Min.Y) * 304.8;
				double_4 = O1GCJKbHTHa(Math.Max(val3, val4));
			}
			sXlCJ5VnNvZ(element_0, EpjRUKOebmH, list_2, out double_5, out double_6);
			break;
		}
		case Section2DCategory.Column:
		{
			double? num11 = c6TCJgcGy02(element, "b", "B", "Width", "bf", "BeRong", "Bề rộng", "Rộng") ?? c6TCJgcGy02(element_0, "b", "B", "Width", "bf", "BeRong", "Bề rộng", "Rộng");
			double? num12 = c6TCJgcGy02(element, "h", "H", "Depth", "d", "ChieuSau", "Chiều sâu", "Chiều cao", "Dài") ?? c6TCJgcGy02(element_0, "h", "H", "Depth", "d", "ChieuSau", "Chiều sâu", "Chiều cao", "Dài");
			if ((!num11.HasValue || !num12.HasValue) && QbOCJqEHUyE(string_2 + " " + element_0.Name, out var double_11, out var double_12))
			{
				if (!num11.HasValue)
				{
					num11 = double_11;
				}
				if (!num12.HasValue)
				{
					num12 = double_12;
				}
			}
			if (EpjRUKOebmH != null)
			{
				if (!num11.HasValue)
				{
					num11 = (EpjRUKOebmH.Max.X - EpjRUKOebmH.Min.X) * 304.8;
				}
				if (!num12.HasValue)
				{
					num12 = (EpjRUKOebmH.Max.Y - EpjRUKOebmH.Min.Y) * 304.8;
				}
				double_4 = O1GCJKbHTHa((EpjRUKOebmH.Max.Z - EpjRUKOebmH.Min.Z) * 304.8);
			}
			double_2 = O1GCJKbHTHa(num11 ?? 300.0);
			double_3 = O1GCJKbHTHa(num12 ?? 400.0);
			break;
		}
		case Section2DCategory.Wall:
		{
			double num = 250.0;
			num = ((element_0 is Wall { WallType: not null } wall) ? UnitUtils.ConvertFromInternalUnits(wall.WallType.Width, UnitTypeId.Millimeters) : (c6TCJgcGy02(element, "Width", "Thickness", "Bề dày", "b") ?? 250.0));
			double val = 2000.0;
			if (!(element_0.Location is LocationCurve locationCurve) || !(locationCurve.Curve != null))
			{
				if (EpjRUKOebmH != null)
				{
					val = Math.Max((EpjRUKOebmH.Max.X - EpjRUKOebmH.Min.X) * 304.8, (EpjRUKOebmH.Max.Y - EpjRUKOebmH.Min.Y) * 304.8);
				}
			}
			else
			{
				val = UnitUtils.ConvertFromInternalUnits(locationCurve.Curve.Length, UnitTypeId.Millimeters);
			}
			double val2 = ((EpjRUKOebmH == null) ? 3500.0 : ((EpjRUKOebmH.Max.Z - EpjRUKOebmH.Min.Z) * 304.8));
			double_2 = O1GCJKbHTHa(Math.Max(100.0, num));
			double_4 = O1GCJKbHTHa(Math.Max(400.0, val));
			double_3 = O1GCJKbHTHa(Math.Max(500.0, val2));
			break;
		}
		}
	}

	private static void sXlCJ5VnNvZ(Element element_0, BoundingBoxXYZ boundingBoxXYZ_0, List<Floor> list_0, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		if (boundingBoxXYZ_0 == null || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		XYZ xYZ = XYZ.BasisX;
		if (element_0.Location is LocationCurve locationCurve && locationCurve.Curve != null)
		{
			XYZ xYZ2 = locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0);
			if (xYZ2.GetLength() > 0.0001)
			{
				xYZ = xYZ2.Normalize();
			}
		}
		XYZ source = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0).Normalize();
		XYZ xYZ3 = (boundingBoxXYZ_0.Min + boundingBoxXYZ_0.Max) * 0.5;
		double num = 0.0;
		double num2 = 0.0;
		foreach (Floor item in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null || Math.Abs(boundingBoxXYZ.Max.Z - boundingBoxXYZ_0.Max.Z) > 0.35 || boundingBoxXYZ.Max.X < boundingBoxXYZ_0.Min.X - 0.5 || boundingBoxXYZ.Min.X > boundingBoxXYZ_0.Max.X + 0.5 || boundingBoxXYZ.Max.Y < boundingBoxXYZ_0.Min.Y - 0.5 || !(boundingBoxXYZ.Min.Y <= boundingBoxXYZ_0.Max.Y + 0.5))
			{
				continue;
			}
			double num3 = O1GCJKbHTHa((boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8);
			if (!(num3 >= 60.0) || num3 > 400.0)
			{
				num3 = 120.0;
			}
			XYZ[] array = new XYZ[4]
			{
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, xYZ3.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, xYZ3.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, xYZ3.Z),
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, xYZ3.Z)
			};
			double num4 = double.MinValue;
			double num5 = double.MinValue;
			XYZ[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				double num6 = (array2[i] - xYZ3).DotProduct(source);
				if (!(num6 <= num4))
				{
					num4 = num6;
				}
				if (!(0.0 - num6 <= num5))
				{
					num5 = 0.0 - num6;
				}
			}
			if (!(num4 <= 1.0))
			{
				num = Math.Max(num, num3);
			}
			if (num5 > 1.0)
			{
				num2 = Math.Max(num2, num3);
			}
		}
		if (!(num <= 0.0) || !(num2 <= 0.0))
		{
			double_0 = num;
			double_1 = num2;
		}
	}

	private static void lhZCJujpZYE(Document document_0, Element element_0, Section2DElementItem section2DElementItem_0)
	{
		try
		{
			List<Rebar> list = (from Rebar r in new FilteredElementCollector(document_0).OfClass(typeof(Rebar))
				where r.GetHostId() == element_0.Id
				select r).ToList();
			if (list.Count == 0)
			{
				return;
			}
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>();
			foreach (Rebar item in list)
			{
				if (document_0.GetElement(item.GetTypeId()) is RebarBarType rebarBarType)
				{
					int num = (int)Math.Round(UnitUtils.ConvertFromInternalUnits(rebarBarType.BarModelDiameter, UnitTypeId.Millimeters));
					if (num > 10)
					{
						list2.Add(num);
					}
					else
					{
						list3.Add(num);
					}
				}
			}
			if (list2.Count <= 0)
			{
				return;
			}
			int num2 = list2.OrderByDescending((int x) => x).First();
			switch (section2DElementItem_0.Category)
			{
			case Section2DCategory.Foundation:
				section2DElementItem_0.RebarSpec.FoundBotXDia = num2;
				section2DElementItem_0.RebarSpec.FoundBotYDia = num2;
				break;
			case Section2DCategory.Wall:
				section2DElementItem_0.RebarSpec.WallBoundaryDia = num2;
				break;
			case Section2DCategory.Column:
				section2DElementItem_0.RebarSpec.ColCornerDia = num2;
				section2DElementItem_0.RebarSpec.ColSideDia = num2;
				if (list3.Count > 0)
				{
					section2DElementItem_0.RebarSpec.ColTieDia = list3.First();
				}
				break;
			case Section2DCategory.Beam:
				section2DElementItem_0.RebarSpec.BeamTopMainDia = num2;
				section2DElementItem_0.RebarSpec.BeamBotMainDia = num2;
				if (list3.Count > 0)
				{
					section2DElementItem_0.RebarSpec.BeamStirrupDia = list3.First();
				}
				break;
			}
		}
		catch
		{
		}
	}

	private static string DJgCJ1JQRJc(Element element_0, Element element_1, Section2DCategory section2DCategory_0)
	{
		string text = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString()?.Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			text = tRuCJatlebm(element_0, "Tên cấu kiện", "Tên dầm", "Tên cột", "Tên vách", "Tên móng", "Ký hiệu", "Mark");
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = element_1?.get_Parameter(BuiltInParameter.WINDOW_TYPE_ID)?.AsString()?.Trim();
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = element_1?.Name?.Trim();
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			return Regex.Replace(text, "\\.\\d+$", "").Trim();
		}
		return section2DCategory_0 switch
		{
			Section2DCategory.Beam => "D1", 
			Section2DCategory.Column => "C1", 
			Section2DCategory.Wall => "V1", 
			Section2DCategory.Foundation => "MĐ-1", 
			_ => "CK-1", 
		};
	}

	private static string NaHCJ7Q9LbC(Document document_0, Element element_0, List<Level> list_0)
	{
		ElementId elementId = element_0.LevelId;
		if (elementId == null || elementId == ElementId.InvalidElementId)
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM) ?? element_0.get_Parameter(BuiltInParameter.FAMILY_LEVEL_PARAM) ?? element_0.get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT) ?? element_0.get_Parameter(BuiltInParameter.SCHEDULE_LEVEL_PARAM);
			if (parameter != null)
			{
				elementId = parameter.AsElementId();
			}
		}
		if (!(elementId != null) || !(elementId != ElementId.InvalidElementId) || !(document_0.GetElement(elementId) is Level level))
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null && list_0 != null && list_0.Count > 0)
			{
				double mYdRUkwMpHs = (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) * 0.5;
				Level level2 = list_0.OrderBy((Level l) => Math.Abs(l.Elevation - mYdRUkwMpHs)).FirstOrDefault();
				if (level2 != null)
				{
					return level2.Name;
				}
			}
			return "Tầng 1";
		}
		return level.Name;
	}

	private static string YPPCJO0O3Nt(XYZ xyz_0, List<Grid> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return "1";
		}
		Grid grid = null;
		double num = double.MaxValue;
		foreach (Grid item in list_0)
		{
			if (item?.Curve == null)
			{
				continue;
			}
			try
			{
				XYZ endPoint = item.Curve.GetEndPoint(0);
				item.Curve.GetEndPoint(1);
				XYZ point = new XYZ(xyz_0.X, xyz_0.Y, endPoint.Z);
				IntersectionResult intersectionResult = item.Curve.Project(point);
				if (intersectionResult != null && intersectionResult.Distance < num)
				{
					num = intersectionResult.Distance;
					grid = item;
				}
			}
			catch
			{
			}
		}
		if (grid == null || string.IsNullOrWhiteSpace(grid.Name))
		{
			return "1";
		}
		return grid.Name;
	}

	private static bool QbOCJqEHUyE(string string_0, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return false;
		}
		Match match = Regex.Match(string_0, "(\\d{2,4})\\s*[xX×*]\\s*(\\d{2,4})");
		if (!match.Success)
		{
			return false;
		}
		if (double.TryParse(match.Groups[1].Value, out double_0) && double.TryParse(match.Groups[2].Value, out double_1))
		{
			if (!(double_0 >= 90.0) && double_1 < 90.0)
			{
				double_0 *= 10.0;
				double_1 *= 10.0;
			}
			if (double_0 < 100.0)
			{
				return false;
			}
			return double_1 >= 100.0;
		}
		return false;
	}

	private static double? c6TCJgcGy02(Element element_0, params string[] names)
	{
		if (element_0 == null || names == null)
		{
			return null;
		}
		foreach (string name in names)
		{
			Parameter parameter = element_0.LookupParameter(name);
			if (parameter != null && parameter.StorageType == StorageType.Double)
			{
				double num = UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
				if (num > 10.0)
				{
					return num;
				}
			}
		}
		return null;
	}

	private static string tRuCJatlebm(Element element_0, params string[] names)
	{
		if (element_0 != null && names != null)
		{
			int num = 0;
			string text;
			while (true)
			{
				if (num >= names.Length)
				{
					return null;
				}
				string name = names[num];
				Parameter parameter = element_0.LookupParameter(name);
				if (parameter != null && parameter.StorageType == StorageType.String)
				{
					text = parameter.AsString()?.Trim();
					if (!string.IsNullOrWhiteSpace(text))
					{
						break;
					}
				}
				num++;
			}
			return text;
		}
		return null;
	}

	private static double O1GCJKbHTHa(double double_0)
	{
		return Math.Round(double_0 / 5.0) * 5.0;
	}

	private static string xZ7CJEdm8Mf(Section2DCategory section2DCategory_0)
	{
		return section2DCategory_0 switch
		{
			Section2DCategory.Foundation => "MÓNG", 
			Section2DCategory.Beam => "DẦM", 
			Section2DCategory.Column => "CỘT", 
			Section2DCategory.Wall => "VÁCH", 
			_ => "KẾT CẤU", 
		};
	}

	internal static bool tlwxFPwEzWWcwywjH5wH()
	{
		return ORWdQZwEtj72AdA1rYdh == null;
	}
}
