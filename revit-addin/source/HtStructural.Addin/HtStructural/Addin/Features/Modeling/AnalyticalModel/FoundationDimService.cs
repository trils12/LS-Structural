using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.ViewModels;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;

public class FoundationDimService
{
	private enum DimSide
	{
		Top,
		Bottom,
		Left,
		Right
	}

	private readonly UIDocument iGLZxnZe5K;

	private readonly Document qWFZmQo8Qd;

	private readonly object zP3ZjY9gUu;

	private readonly FoundationDimViewModel GawZNVJrOE;

	private List<Grid> xcUZc8UipQ;

	private readonly List<ElementId> LWtZTapYmc = new List<ElementId>();

	private readonly Dictionary<FoundationDimKind, HashSet<string>> s2LZ3wnFIS;

	private readonly Dictionary<FoundationDimKind, HashSet<string>> AdRZZA1yD0;

	private FoundationDimKind lfkZPRRjwd = FoundationDimKind.PileCap;

	internal static object Cdd8HFh8XM2B7o12VaNa;

	public FoundationDimService(UIDocument uidocument_1, FoundationDimViewModel foundationDimViewModel_1)
	{
		iGLZxnZe5K = uidocument_1;
		qWFZmQo8Qd = uidocument_1.Document;
		zP3ZjY9gUu = qWFZmQo8Qd.ActiveView;
		GawZNVJrOE = foundationDimViewModel_1;
		Dictionary<FoundationDimKind, HashSet<string>> dictionary = new Dictionary<FoundationDimKind, HashSet<string>>();
		object obj;
		if (foundationDimViewModel_1 == null)
		{
			obj = null;
		}
		else
		{
			obj = foundationDimViewModel_1.VLDHlNjtuH6(FoundationDimKind.Isolated);
			if (obj != null)
			{
				goto IL_0058;
			}
		}
		obj = new HashSet<string>();
		goto IL_0058;
		IL_006c:
		object obj2;
		dictionary[FoundationDimKind.PileCap] = (HashSet<string>)obj2;
		s2LZ3wnFIS = dictionary;
		Dictionary<FoundationDimKind, HashSet<string>> dictionary2 = new Dictionary<FoundationDimKind, HashSet<string>>();
		object obj3;
		if (foundationDimViewModel_1 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = foundationDimViewModel_1.wv2HlcDqPAy(FoundationDimKind.Isolated);
			if (obj3 != null)
			{
				goto IL_0088;
			}
		}
		obj3 = new HashSet<string>();
		goto IL_0088;
		IL_0099:
		object obj4;
		dictionary2[FoundationDimKind.PileCap] = (HashSet<string>)obj4;
		AdRZZA1yD0 = dictionary2;
		xcUZc8UipQ = (from Grid g in new FilteredElementCollector(qWFZmQo8Qd, ((Element)zP3ZjY9gUu).Id).OfClass(typeof(Grid))
			where !g.IsCurved
			select g).ToList();
		return;
		IL_0088:
		dictionary2[FoundationDimKind.Isolated] = (HashSet<string>)obj3;
		if (foundationDimViewModel_1 == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = foundationDimViewModel_1.wv2HlcDqPAy(FoundationDimKind.PileCap);
			if (obj4 != null)
			{
				goto IL_0099;
			}
		}
		obj4 = new HashSet<string>();
		goto IL_0099;
		IL_0058:
		dictionary[FoundationDimKind.Isolated] = (HashSet<string>)obj;
		if (foundationDimViewModel_1 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = foundationDimViewModel_1.VLDHlNjtuH6(FoundationDimKind.PileCap);
			if (obj2 != null)
			{
				goto IL_006c;
			}
		}
		obj2 = new HashSet<string>();
		goto IL_006c;
	}

	public int x3V3FJUQei(List<Element> list_2)
	{
		if (list_2 == null || list_2.Count == 0)
		{
			return 0;
		}
		if (GawZNVJrOE.SelectedDimensionType != null)
		{
			if (xcUZc8UipQ.Count != 0)
			{
				LWtZTapYmc.Clear();
				using (Transaction transaction = new Transaction(qWFZmQo8Qd, Strings.Common_Msg_DimFoundationGrid))
				{
					transaction.Start();
					try
					{
						foreach (Element item in list_2)
						{
							lfkZPRRjwd = GawZNVJrOE.pH9Hl6QRGa5(item);
							d0l3pEDDeU(item);
						}
						qWFZmQo8Qd.Regenerate();
						foreach (ElementId item2 in LWtZTapYmc)
						{
							if (qWFZmQo8Qd.GetElement(item2) is Dimension dimension_ && !sGV3YZhVVs(dimension_))
							{
								xp43dYtGoA($"INVALID dim={item2}, view={((Element)zP3ZjY9gUu).Id}");
								qWFZmQo8Qd.Delete(item2);
							}
						}
						if (transaction.Commit() != TransactionStatus.Committed)
						{
							return 0;
						}
					}
					catch (Exception ex)
					{
						if (transaction.GetStatus() == TransactionStatus.Started)
						{
							transaction.RollBack();
						}
						TaskDialog.Show(Strings.Common_Dialog_Error, ex.Message);
						return 0;
					}
				}
				iGLZxnZe5K.RefreshActiveView();
				int num = Enumerable.Count(LWtZTapYmc, (ElementId elementId_0) => sGV3YZhVVs(qWFZmQo8Qd.GetElement(elementId_0) as Dimension));
				xp43dYtGoA($"COMMITTED view={((Element)zP3ZjY9gUu).Id}, candidates={LWtZTapYmc.Count}, verified={num}");
				return num;
			}
			TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_NoGridInView);
			return 0;
		}
		TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_SelectDimTypeReq);
		return 0;
	}

	private bool sGV3YZhVVs(Dimension dimension_0)
	{
		if (dimension_0 == null || !dimension_0.IsValidObject)
		{
			return false;
		}
		try
		{
			if (!dimension_0.AreReferencesAvailable || dimension_0.OwnerViewId != ((Element)zP3ZjY9gUu).Id || dimension_0.IsHidden((View)zP3ZjY9gUu) || ((Element)dimension_0).get_BoundingBox((View)zP3ZjY9gUu) == null)
			{
				return false;
			}
			if (dimension_0.Segments.Size != 0)
			{
				foreach (DimensionSegment segment in dimension_0.Segments)
				{
					if (!segment.Value.HasValue || !(Math.Abs(segment.Value.Value) > 1.0.UkxndTOb2wG()))
					{
						return false;
					}
				}
				return true;
			}
			return dimension_0.Value.HasValue && Math.Abs(dimension_0.Value.Value) > 1.0.UkxndTOb2wG();
		}
		catch (Exception ex)
		{
			xp43dYtGoA($"VERIFY dim={dimension_0.Id}: {ex.Message}");
			return false;
		}
	}

	private static void xp43dYtGoA(string string_0)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "FoundationDim_Debug.log"), $"{DateTime.Now:O} {string_0}{Environment.NewLine}");
		}
		catch (System.IO.IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
	}

	private int d0l3pEDDeU(Element element_0)
	{
		if (element_0 == null)
		{
			return 0;
		}
		XYZ xYZ = rwIZMc3wBY(element_0);
		if (xYZ != null)
		{
			if (((View)zP3ZjY9gUu).yLJndcTeV0Z() == null)
			{
				return 0;
			}
			int num = 0;
			double double_ = GawZNVJrOE.OffsetToFoundation.UkxndTOb2wG();
			DimensionType selectedDimensionType = GawZNVJrOE.SelectedDimensionType;
			(Grid, Grid) tuple = rTTZeIcoUW(xYZ);
			Grid item = tuple.Item1;
			Grid item2 = tuple.Item2;
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)zP3ZjY9gUu);
			if (boundingBoxXYZ == null)
			{
				return 0;
			}
			if (!POp3tTVblX(element_0, out var xyz_, out var xyz_2))
			{
				if (GawZNVJrOE.DimTop && item != null)
				{
					num += QUdZsbcqJZ(element_0, item, boundingBoxXYZ, DimSide.Top, double_, selectedDimensionType);
				}
				if (GawZNVJrOE.DimBottom && item != null)
				{
					num += QUdZsbcqJZ(element_0, item, boundingBoxXYZ, DimSide.Bottom, double_, selectedDimensionType);
				}
				if (GawZNVJrOE.DimLeft && item2 != null)
				{
					num += QUdZsbcqJZ(element_0, item2, boundingBoxXYZ, DimSide.Left, double_, selectedDimensionType);
				}
				if (GawZNVJrOE.DimRight && item2 != null)
				{
					num += QUdZsbcqJZ(element_0, item2, boundingBoxXYZ, DimSide.Right, double_, selectedDimensionType);
				}
				return num;
			}
			if (GawZNVJrOE.DimTop)
			{
				num += NAbZnIWCYU(element_0, xyz_, xyz_2, 1, DimSide.Top, double_, selectedDimensionType);
			}
			if (GawZNVJrOE.DimBottom)
			{
				num += NAbZnIWCYU(element_0, xyz_, xyz_2, -1, DimSide.Bottom, double_, selectedDimensionType);
			}
			if (GawZNVJrOE.DimLeft)
			{
				num += NAbZnIWCYU(element_0, xyz_2, xyz_, -1, DimSide.Left, double_, selectedDimensionType);
			}
			if (GawZNVJrOE.DimRight)
			{
				num += NAbZnIWCYU(element_0, xyz_2, xyz_, 1, DimSide.Right, double_, selectedDimensionType);
			}
			return num;
		}
		return 0;
	}

	private bool POp3tTVblX(Element element_0, out XYZ xyz_0, out XYZ xyz_1)
	{
		xyz_0 = null;
		xyz_1 = null;
		if (!(element_0 is FamilyInstance familyInstance))
		{
			return false;
		}
		try
		{
			XYZ rightDirection = ((View)zP3ZjY9gUu).RightDirection;
			XYZ upDirection = ((View)zP3ZjY9gUu).UpDirection;
			XYZ handOrientation = familyInstance.HandOrientation;
			if (handOrientation == null)
			{
				return false;
			}
			double num = handOrientation.DotProduct(rightDirection);
			double num2 = handOrientation.DotProduct(upDirection);
			if (!(Math.Abs(num) < 1E-09) || Math.Abs(num2) >= 1E-09)
			{
				double num3 = Math.Atan2(num2, num) * 180.0 / Math.PI;
				double num4 = (num3 % 90.0 + 90.0) % 90.0;
				if (Math.Min(num4, 90.0 - num4) >= 0.5)
				{
					xyz_0 = (rightDirection.Multiply(num) + upDirection.Multiply(num2)).Normalize();
					xyz_1 = ((View)zP3ZjY9gUu).ViewDirection.CrossProduct(xyz_0).Normalize();
					xp43dYtGoA($"ROTATED foundation={element_0.Id}, angle={num3:F2}deg");
					return true;
				}
				return false;
			}
			return false;
		}
		catch (Exception ex)
		{
			xp43dYtGoA($"ROTATION CHECK failed foundation={element_0.Id}: {ex.Message}");
			return false;
		}
	}

	private bool CQp3zgK93w(Element element_0, XYZ xyz_0, out double double_0, out double double_1)
	{
		double double_2 = double.MaxValue;
		double double_3 = double.MinValue;
		using (Options options = new Options
		{
			ComputeReferences = false,
			View = (View)zP3ZjY9gUu,
			IncludeNonVisibleObjects = false
		})
		{
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				tRZZVFPXsA(geometryElement, xyz_0, ref double_2, ref double_3);
			}
		}
		double_0 = double_2;
		double_1 = double_3;
		return double_3 > double_2;
	}

	private static void tRZZVFPXsA(GeometryElement geometryElement_0, XYZ xyz_0, ref double double_0, ref double double_1)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is GeometryInstance geometryInstance))
			{
				if (item is Solid solid && !solid.Faces.IsEmpty)
				{
					foreach (Edge edge in solid.Edges)
					{
						Curve curve = edge.AsCurve();
						if (curve == null)
						{
							continue;
						}
						for (int i = 0; i < 2; i++)
						{
							double num = curve.GetEndPoint(i).DotProduct(xyz_0);
							if (!(num >= double_0))
							{
								double_0 = num;
							}
							if (!(num <= double_1))
							{
								double_1 = num;
							}
						}
					}
				}
				else
				{
					if (!(item is Curve curve2))
					{
						continue;
					}
					for (int j = 0; j < 2; j++)
					{
						double num2 = curve2.GetEndPoint(j).DotProduct(xyz_0);
						if (num2 < double_0)
						{
							double_0 = num2;
						}
						if (num2 > double_1)
						{
							double_1 = num2;
						}
					}
				}
			}
			else
			{
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (instanceGeometry != null)
				{
					tRZZVFPXsA(instanceGeometry, xyz_0, ref double_0, ref double_1);
				}
			}
		}
	}

	private int NAbZnIWCYU(Element element_0, XYZ xyz_0, XYZ xyz_1, int int_0, DimSide dimSide_0, double double_0, DimensionType dimensionType_0)
	{
		try
		{
			SimplePlane simplePlane2 = ((View)zP3ZjY9gUu).yLJndcTeV0Z();
			if (simplePlane2 == null)
			{
				return 0;
			}
			List<(Reference, double)> list = xhQZHXl5Hp(element_0, dimSide_0, xyz_0, XYZ.Zero, simplePlane2, double.NaN);
			if (list == null || list.Count < 2)
			{
				return 0;
			}
			if (!CQp3zgK93w(element_0, xyz_1, out var double_1, out var double_2))
			{
				return 0;
			}
			if (CQp3zgK93w(element_0, xyz_0, out var double_3, out var double_4))
			{
				double z = ((((View)zP3ZjY9gUu).GenLevel != null) ? ((View)zP3ZjY9gUu).GenLevel.Elevation : ((View)zP3ZjY9gUu).Origin.Z);
				double value = ((int_0 <= 0) ? (double_1 - double_0) : (double_2 + double_0));
				double value2 = (double_3 + double_4) / 2.0;
				XYZ xYZ = xyz_0.Multiply(value2) + xyz_1.Multiply(value);
				xYZ = new XYZ(xYZ.X, xYZ.Y, z);
				Line line = xYZ.JgmndNl868s(xyz_0);
				if (!(line == null))
				{
					ReferenceArray referenceArray = new ReferenceArray();
					foreach (var item in list.OrderBy(((Reference reference, double position) x) => x.position))
					{
						referenceArray.Append(item.Item1);
					}
					int num = 0;
					Dimension dimension = qWFZmQo8Qd.Create.NewDimension((View)zP3ZjY9gUu, line, referenceArray, dimensionType_0);
					if (dimension != null)
					{
						LWtZTapYmc.Add(dimension.Id);
						num++;
					}
					if (GawZNVJrOE.CreateOverallDimension && lfkZPRRjwd == FoundationDimKind.PileCap && list.Count >= 3)
					{
						List<(Reference, double)> source = list.OrderBy(((Reference reference, double position) x) => x.position).ToList();
						ReferenceArray referenceArray2 = new ReferenceArray();
						referenceArray2.Append(source.First().Item1);
						referenceArray2.Append(source.Last().Item1);
						double num2 = hOIZl6ibKf(dimensionType_0, (View)zP3ZjY9gUu);
						Line line2 = (xYZ + xyz_1.Multiply((double)int_0 * num2)).JgmndNl868s(xyz_0);
						if (line2 != null)
						{
							Dimension dimension2 = qWFZmQo8Qd.Create.NewDimension((View)zP3ZjY9gUu, line2, referenceArray2, dimensionType_0);
							if (dimension2 != null)
							{
								LWtZTapYmc.Add(dimension2.Id);
								num++;
							}
						}
					}
					return num;
				}
				return 0;
			}
			return 0;
		}
		catch (RegenerationFailedException)
		{
			throw;
		}
		catch (Exception value3)
		{
			xp43dYtGoA($"FAILED rotated foundation={element_0.Id}, side={dimSide_0}: {value3}");
			return 0;
		}
	}

	private int QUdZsbcqJZ(Element element_0, Grid grid_0, BoundingBoxXYZ boundingBoxXYZ_0, DimSide dimSide_0, double double_0, DimensionType dimensionType_0)
	{
		try
		{
			SimplePlane simplePlane2 = ((View)zP3ZjY9gUu).yLJndcTeV0Z();
			if (simplePlane2 != null)
			{
				XYZ xYZ = boundingBoxXYZ_0.Min.eHpndf32whA(simplePlane2);
				XYZ xYZ2 = boundingBoxXYZ_0.Max.eHpndf32whA(simplePlane2);
				if (xYZ == null || xYZ2 == null)
				{
					return 0;
				}
				double x = (xYZ.X + xYZ2.X) / 2.0;
				double y = (xYZ.Y + xYZ2.Y) / 2.0;
				double num = 0.0;
				num = ((((View)zP3ZjY9gUu).GenLevel == null) ? ((View)zP3ZjY9gUu).Origin.Z : ((View)zP3ZjY9gUu).GenLevel.Elevation);
				XYZ xYZ3;
				XYZ xYZ4;
				Line line;
				switch (dimSide_0)
				{
				case DimSide.Right:
					xYZ3 = new XYZ(xYZ2.X + double_0, y, num);
					xYZ4 = ((View)zP3ZjY9gUu).UpDirection;
					goto IL_0a01;
				case DimSide.Top:
					xYZ3 = new XYZ(x, xYZ2.Y + double_0, num);
					xYZ4 = ((View)zP3ZjY9gUu).RightDirection;
					goto IL_0a01;
				case DimSide.Left:
					xYZ3 = new XYZ(xYZ.X - double_0, y, num);
					xYZ4 = ((View)zP3ZjY9gUu).UpDirection;
					goto IL_0a01;
				case DimSide.Bottom:
					xYZ3 = new XYZ(x, xYZ.Y - double_0, num);
					xYZ4 = ((View)zP3ZjY9gUu).RightDirection;
					goto IL_0a01;
				default:
					{
						return 0;
					}
					IL_0a01:
					line = xYZ3.JgmndNl868s(xYZ4);
					if (!(line == null))
					{
						XYZ xyz_ = new XYZ(x, y, num);
						XYZ source = xYZ4.Normalize();
						double num2 = grid_0.Curve.Evaluate(0.5, normalized: true).eHpndf32whA(simplePlane2)?.DotProduct(source) ?? 0.0;
						List<(Reference, double)> list = xhQZHXl5Hp(element_0, dimSide_0, xYZ4, xyz_, simplePlane2, num2);
						if (list == null || list.Count == 0)
						{
							return 0;
						}
						Reference reference = new Reference(grid_0);
						ReferenceArray referenceArray = new ReferenceArray();
						referenceArray.Append(reference);
						foreach (var item5 in list)
						{
							referenceArray.Append(item5.Item1);
						}
						if (referenceArray.Size >= 2)
						{
							if (GawZNVJrOE.CreateOverallDimension && list.Count >= 2)
							{
								try
								{
									double num3 = num2;
									double num4 = num2;
									Reference item = reference;
									Reference item2 = reference;
									foreach (var item6 in list)
									{
										double item3 = item6.Item2;
										if (!(item3 >= num3))
										{
											num3 = item3;
											(item, _) = item6;
										}
										if (item3 > num4)
										{
											num4 = item3;
											(item2, _) = item6;
										}
									}
									if (num4 - num3 > 0.001)
									{
										ReferenceArray referenceArray2 = new ReferenceArray();
										referenceArray2.Append(item);
										referenceArray2.Append(item2);
										double num5 = hOIZl6ibKf(dimensionType_0, (View)zP3ZjY9gUu);
										XYZ xyz_2 = xYZ3;
										switch (dimSide_0)
										{
										case DimSide.Top:
											xyz_2 += new XYZ(0.0, num5, 0.0);
											break;
										case DimSide.Right:
											xyz_2 += new XYZ(num5, 0.0, 0.0);
											break;
										case DimSide.Bottom:
											xyz_2 -= new XYZ(0.0, num5, 0.0);
											break;
										case DimSide.Left:
											xyz_2 -= new XYZ(num5, 0.0, 0.0);
											break;
										}
										Line line2 = xyz_2.JgmndNl868s(xYZ4);
										if (line2 != null)
										{
											Dimension dimension = qWFZmQo8Qd.Create.NewDimension((View)zP3ZjY9gUu, line2, referenceArray2, dimensionType_0);
											if (dimension != null)
											{
												LWtZTapYmc.Add(dimension.Id);
											}
										}
									}
								}
								catch (Exception ex)
								{
									File.AppendAllText(Path.Combine(Path.GetTempPath(), "FoundationDim_Overall.log"), "Failed to create Overall Dim: " + ex.Message + "\n");
								}
							}
							try
							{
								string path = Path.Combine(Path.GetTempPath(), "FoundationDim_Segment.log");
								List<string> list2 = new List<string>();
								list2.Add($"=== Creating Dim for foundation {element_0.Id}, Side: {dimSide_0}, Time: {DateTime.Now} ===");
								list2.Add($"Initial refArray.Size: {referenceArray.Size}");
								Dimension dimension2 = qWFZmQo8Qd.Create.NewDimension((View)zP3ZjY9gUu, line, referenceArray, dimensionType_0);
								if (dimension2 == null)
								{
									list2.Add("Dimension was null");
									File.AppendAllLines(path, list2);
									return 0;
								}
								LWtZTapYmc.Add(dimension2.Id);
								qWFZmQo8Qd.Regenerate();
								list2.Add($"Dimension created: {dimension2.Id}");
								list2.Add($"Segments count: {dimension2.Segments.Size}");
								int num6 = 10;
								int num7 = 0;
								while (true)
								{
									if (num7 < num6)
									{
										int num8 = -1;
										int num9 = 0;
										if (dimension2.Segments.Size <= 0)
										{
											double value = (dimension2.Value.HasValue ? (dimension2.Value.Value * 304.8) : (-1.0));
											list2.Add($"Iteration {num7}: Single segment dim, value: {value:F2} mm");
											if (dimension2.Value.HasValue && !(Math.Abs(dimension2.Value.Value) >= 1.0.UkxndTOb2wG()))
											{
												list2.Add("  -> Single segment with value 0, keeping as is");
												goto IL_0327;
											}
										}
										else
										{
											list2.Add($"Iteration {num7}: Checking {dimension2.Segments.Size} segments...");
											foreach (DimensionSegment segment in dimension2.Segments)
											{
												double value2 = (segment.Value.HasValue ? (segment.Value.Value * 304.8) : (-1.0));
												list2.Add($"  Segment[{num9}] value: {value2:F2} mm");
												if (!segment.Value.HasValue || Math.Abs(segment.Value.Value) >= 1.0.UkxndTOb2wG())
												{
													num9++;
													continue;
												}
												num8 = num9;
												list2.Add($"  -> Found zero segment at index {num9}");
												break;
											}
										}
										if (num8 >= 0)
										{
											int num10 = num8 + 1;
											list2.Add($"Will remove reference at index {num10}");
											List<Reference> list3 = new List<Reference>();
											foreach (Reference reference2 in dimension2.References)
											{
												list3.Add(reference2);
											}
											list2.Add($"Current refs count: {list3.Count}");
											if (list3.Count > 2)
											{
												list2.Add($"Deleting old dimension {dimension2.Id}...");
												qWFZmQo8Qd.Delete(dimension2.Id);
												ReferenceArray referenceArray3 = new ReferenceArray();
												for (int i = 0; i < list3.Count; i++)
												{
													if (i != num10)
													{
														referenceArray3.Append(list3[i]);
													}
												}
												list2.Add($"New refArray size: {referenceArray3.Size}");
												if (referenceArray3.Size < 2)
												{
													break;
												}
												dimension2 = qWFZmQo8Qd.Create.NewDimension((View)zP3ZjY9gUu, line, referenceArray3, dimensionType_0);
												if (dimension2 != null)
												{
													LWtZTapYmc.Add(dimension2.Id);
													qWFZmQo8Qd.Regenerate();
													list2.Add($"New dimension created: {dimension2.Id}, segments: {dimension2.Segments.Size}");
													num7++;
													continue;
												}
												list2.Add("Failed to create new dimension, returning 0");
												File.AppendAllLines(path, list2);
												return 0;
											}
											list2.Add("Only 2 refs left, keeping dimension as is");
										}
										else
										{
											list2.Add("No zero segment found, exiting loop");
										}
									}
									goto IL_0327;
									IL_0327:
									list2.Add($"Final dimension: {dimension2.Id}");
									File.AppendAllLines(path, list2);
									return 1;
								}
								list2.Add("Not enough refs, returning 0");
								File.AppendAllLines(path, list2);
								return 0;
							}
							catch (RegenerationFailedException)
							{
								throw;
							}
							catch (Exception ex3)
							{
								File.AppendAllText(Path.Combine(Path.GetTempPath(), "FoundationDim_Segment.log"), $"ERROR: {ex3.Message}\n{ex3.StackTrace}\n");
								return 0;
							}
						}
						return 0;
					}
					return 0;
				}
			}
			return 0;
		}
		catch (RegenerationFailedException)
		{
			throw;
		}
		catch (Exception value3)
		{
			xp43dYtGoA($"FAILED foundation={element_0.Id}, side={dimSide_0}: {value3}");
			return 0;
		}
	}

	private List<(Reference, double)> xhQZHXl5Hp(Element element_0, DimSide dimSide_0, XYZ xyz_0, XYZ xyz_1, SimplePlane simplePlane_0, double double_0)
	{
		List<(Reference, double)> list = new List<(Reference, double)>();
		List<string> list2 = new List<string>();
		list2.Add($"=== Foundation={element_0.Id}, Side={dimSide_0}, View={((Element)zP3ZjY9gUu).Id}, Time={DateTime.Now:O} ===");
		try
		{
			if (simplePlane_0 != null)
			{
				XYZ xyz_2 = xyz_0.Normalize();
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)zP3ZjY9gUu);
				if (boundingBoxXYZ != null)
				{
					XYZ xyz_3 = new XYZ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0, (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0, 0.0);
					List<(Reference, double, XYZ, string, XYZ, XYZ)> list3 = new List<(Reference, double, XYZ, string, XYZ, XYZ)>();
					Options options = new Options
					{
						ComputeReferences = true,
						View = (View)zP3ZjY9gUu,
						IncludeNonVisibleObjects = false
					};
					GeometryElement geometryElement = element_0.get_Geometry(options);
					bool bool_ = element_0 is Floor;
					if (geometryElement != null)
					{
						URtZUOMvLm(geometryElement, null, xyz_2, simplePlane_0, list3, dimSide_0, xyz_3, list2, bool_);
					}
					if (list3.Count != 0)
					{
						List<(Reference, double, XYZ, string, XYZ, XYZ)> list4 = list3.OrderBy(((Reference reference, double position, XYZ point, string type, XYZ pStart, XYZ pEnd) r) => r.position).ToList();
						List<(Reference, double, XYZ, string, XYZ, XYZ)> list5 = new List<(Reference, double, XYZ, string, XYZ, XYZ)>();
						double h4XTBX2dEeK = 1.0.UkxndTOb2wG();
						double num = 5.0.UkxndTOb2wG();
						if (lfkZPRRjwd == FoundationDimKind.Isolated && list4.Count > 2)
						{
							double DnqTB2DshFs = list4.First().Item2;
							double cxMTBf6TJg9 = list4.Last().Item2;
							list4 = list4.Where(((Reference reference, double position, XYZ point, string type, XYZ pStart, XYZ pEnd) r) => !(Math.Abs(r.position - DnqTB2DshFs) >= h4XTBX2dEeK) || Math.Abs(r.position - cxMTBf6TJg9) < h4XTBX2dEeK).ToList();
							list2.Add($"[ISOLATED] Giu canh bao ngoai: {DnqTB2DshFs * 304.8:F1}mm .. {cxMTBf6TJg9 * 304.8:F1}mm");
						}
						foreach (var AvMTBSH9ZRU in list4)
						{
							bool flag = list5.Any(((Reference reference, double position, XYZ point, string type, XYZ pStart, XYZ pEnd) x) => Math.Abs(x.position - AvMTBSH9ZRU.Item2) < h4XTBX2dEeK);
							bool flag2 = Math.Abs(AvMTBSH9ZRU.Item2 - double_0) < num;
							if (!flag && !flag2)
							{
								list5.Add(AvMTBSH9ZRU);
							}
						}
						foreach (var item in list5)
						{
							if (item.Item1 != null)
							{
								list.Add((item.Item1, item.Item2));
								list2.Add($"Added direct Reference: {item.Item4} at {item.Item2 * 304.8:F1}mm");
							}
						}
						return list;
					}
					return list;
				}
				return list;
			}
			return list;
		}
		catch (Exception ex)
		{
			list2.Add("ERROR: " + ex.Message + "\n" + ex.StackTrace);
			return list;
		}
		finally
		{
			xp43dYtGoA(string.Join(Environment.NewLine, list2));
		}
	}

	private void URtZUOMvLm(GeometryElement geometryElement_0, Transform transform_0, XYZ xyz_0, SimplePlane simplePlane_0, List<(Reference, double, XYZ, string, XYZ, XYZ)> list_2, DimSide dimSide_0, XYZ xyz_1, List<string> list_3, bool bool_0)
	{
		if (geometryElement_0 == null)
		{
			return;
		}
		foreach (GeometryObject item3 in geometryElement_0)
		{
			if (!(item3 is GeometryInstance geometryInstance))
			{
				if (!(item3 is Solid solid))
				{
					if (!(item3 is Curve curve))
					{
						continue;
					}
					string text = Ii0ZLQ4dQy(curve.GraphicsStyleId);
					if (DR4ZCrCKrm(text))
					{
						Curve curve2 = curve;
						if (transform_0 != null && !transform_0.IsIdentity)
						{
							curve2 = curve.CreateTransformed(transform_0);
						}
						XYZ endPoint = curve2.GetEndPoint(0);
						XYZ endPoint2 = curve2.GetEndPoint(1);
						XYZ xYZ = endPoint.eHpndf32whA(simplePlane_0);
						XYZ xYZ2 = endPoint2.eHpndf32whA(simplePlane_0);
						if (xYZ == null || xYZ2 == null || xYZ.IsAlmostEqualTo(xYZ2))
						{
							continue;
						}
						XYZ xYZ3 = (xYZ + xYZ2) / 2.0;
						if (!(Math.Abs((xYZ2 - xYZ).Normalize().DotProduct(xyz_0)) > 0.1))
						{
							double item = xYZ3.DotProduct(xyz_0);
							if (curve.Reference != null)
							{
								list_2.Add((curve.Reference, item, xYZ3, "SymbolicCurve", xYZ, xYZ2));
							}
						}
					}
					else
					{
						list_3.Add("  [SKIP-CURVE] Subcategory '" + text + "' không được chọn");
					}
				}
				else
				{
					if (!(solid.Volume > 0.0) && solid.Faces.IsEmpty)
					{
						continue;
					}
					string text2 = Ii0ZLQ4dQy(solid.GraphicsStyleId);
					if (DR4ZCrCKrm(text2))
					{
						list_3.Add("  [SOLID] Subcategory '" + text2 + "'");
						foreach (Edge edge in solid.Edges)
						{
							try
							{
								Curve curve3 = edge.AsCurve();
								if (curve3 == null)
								{
									continue;
								}
								XYZ xYZ4 = curve3.GetEndPoint(0);
								XYZ xYZ5 = curve3.GetEndPoint(1);
								if (transform_0 != null && !transform_0.IsIdentity)
								{
									xYZ4 = transform_0.OfPoint(xYZ4);
									xYZ5 = transform_0.OfPoint(xYZ5);
								}
								XYZ xYZ6 = xYZ4.eHpndf32whA(simplePlane_0);
								XYZ xYZ7 = xYZ5.eHpndf32whA(simplePlane_0);
								if (xYZ6 == null || xYZ7 == null || xYZ6.IsAlmostEqualTo(xYZ7))
								{
									continue;
								}
								XYZ xYZ8 = (xYZ6 + xYZ7) / 2.0;
								if (Math.Abs((xYZ7 - xYZ6).Normalize().DotProduct(xyz_0)) <= 0.1)
								{
									double item2 = xYZ8.DotProduct(xyz_0);
									if (edge.Reference != null)
									{
										list_2.Add((edge.Reference, item2, xYZ8, "SolidEdge", xYZ6, xYZ7));
									}
								}
							}
							catch
							{
							}
						}
					}
					else
					{
						list_3.Add("  [SKIP-SOLID] Subcategory '" + text2 + "' không được chọn");
					}
				}
			}
			else
			{
				GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
				Transform transform_1 = ((transform_0 != null) ? transform_0.Multiply(geometryInstance.Transform) : geometryInstance.Transform);
				URtZUOMvLm(symbolGeometry, transform_1, xyz_0, simplePlane_0, list_2, dimSide_0, xyz_1, list_3, bool_0);
			}
		}
	}

	private string Ii0ZLQ4dQy(ElementId elementId_0)
	{
		if (elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return "<Không gán Subcategory>";
		}
		Category category = (qWFZmQo8Qd.GetElement(elementId_0) as GraphicsStyle)?.GraphicsStyleCategory;
		if (category != null && !string.IsNullOrEmpty(category.Name))
		{
			return category.Name;
		}
		return "<Không gán Subcategory>";
	}

	private bool DR4ZCrCKrm(string string_0)
	{
		s2LZ3wnFIS.TryGetValue(lfkZPRRjwd, out var value);
		AdRZZA1yD0.TryGetValue(lfkZPRRjwd, out var value2);
		if (value == null || value.Count == 0)
		{
			return true;
		}
		if (value2 == null || value2.Contains(string_0))
		{
			return value.Contains(string_0);
		}
		return true;
	}

	private void wwFZiAYQAg(Solid solid_0, Transform transform_0, XYZ xyz_0, SimplePlane simplePlane_0, List<(Reference, double, XYZ, string, XYZ, XYZ)> list_2, DimSide dimSide_0, XYZ xyz_1, List<string> list_3)
	{
		PlanarFace planarFace = null;
		double num = double.MinValue;
		foreach (Face face in solid_0.Faces)
		{
			if (face is PlanarFace planarFace2 && ((transform_0 == null) ? planarFace2.FaceNormal : transform_0.OfVector(planarFace2.FaceNormal)).Z > 0.9)
			{
				XYZ xYZ = planarFace2.Evaluate(planarFace2.GetBoundingBox().Min);
				XYZ xYZ2 = ((transform_0 == null) ? xYZ : transform_0.OfPoint(xYZ));
				if (xYZ2.Z > num)
				{
					num = xYZ2.Z;
					planarFace = planarFace2;
				}
			}
		}
		if (planarFace == null)
		{
			return;
		}
		list_3.Add($"Found Top Face with {planarFace.EdgeLoops.Size} edge loops");
		foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
		{
			foreach (Edge item in edgeLoop)
			{
				try
				{
					if (item.Reference == null)
					{
						continue;
					}
					Curve curve = item.AsCurve();
					if (curve == null)
					{
						continue;
					}
					XYZ xYZ3 = curve.GetEndPoint(0);
					XYZ xYZ4 = curve.GetEndPoint(1);
					if (transform_0 != null && !transform_0.IsIdentity)
					{
						xYZ3 = transform_0.OfPoint(xYZ3);
						xYZ4 = transform_0.OfPoint(xYZ4);
					}
					XYZ xYZ5 = xYZ3.eHpndf32whA(simplePlane_0);
					XYZ xYZ6 = xYZ4.eHpndf32whA(simplePlane_0);
					if (xYZ5 == null || xYZ6 == null)
					{
						continue;
					}
					XYZ xYZ7 = xYZ6 - xYZ5;
					if (xYZ7.GetLength() >= 0.001)
					{
						xYZ7 = xYZ7.Normalize();
						XYZ xYZ8 = (xYZ5 + xYZ6) / 2.0;
						double num2 = xYZ8.DotProduct(xyz_0);
						if (item.Reference != null)
						{
							list_2.Add((item.Reference, num2, xYZ8, "TopFaceEdge", xYZ5, xYZ6));
						}
						list_3.Add($"  [TOP-EDGE] Pos: {num2 * 304.8:F1} mm");
					}
				}
				catch
				{
				}
			}
		}
	}

	private (Grid, Grid) rTTZeIcoUW(XYZ xyz_0)
	{
		Grid item = null;
		Grid item2 = null;
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		SimplePlane simplePlane2 = ((View)zP3ZjY9gUu).yLJndcTeV0Z();
		if (simplePlane2 != null)
		{
			XYZ xYZ = xyz_0.eHpndf32whA(simplePlane2);
			if (xYZ != null)
			{
				foreach (Grid item3 in xcUZc8UipQ)
				{
					IList<Curve> curvesInView = item3.GetCurvesInView(DatumExtentType.ViewSpecific, (View)zP3ZjY9gUu);
					if (curvesInView == null || curvesInView.Count == 0)
					{
						continue;
					}
					Curve curve = curvesInView.OrderByDescending((Curve c) => c.ApproximateLength).FirstOrDefault();
					if (curve == null)
					{
						continue;
					}
					XYZ xYZ2 = curve.Direction();
					double num3 = curve.Distance(xYZ);
					if (Math.Abs(xYZ2.Y) <= 0.9)
					{
						if (Math.Abs(xYZ2.X) > 0.9 && num3 < num2)
						{
							num2 = num3;
							item2 = item3;
						}
					}
					else if (num3 < num)
					{
						num = num3;
						item = item3;
					}
				}
				return (item, item2);
			}
			return (null, null);
		}
		return (null, null);
	}

	private double hOIZl6ibKf(DimensionType dimensionType_0, View view_0)
	{
		int num = ((view_0 != null && view_0.Scale > 0) ? view_0.Scale : 50);
		double num2 = 6.0.UkxndTOb2wG();
		if (dimensionType_0 != null)
		{
			try
			{
				Parameter parameter = ((Element)dimensionType_0).get_Parameter(BuiltInParameter.DIM_STYLE_DIM_LINE_SNAP_DIST);
				if (parameter != null && parameter.HasValue)
				{
					double num3 = parameter.AsDouble();
					if (num3 > 0.0001)
					{
						return num3 * (double)num;
					}
				}
			}
			catch
			{
			}
		}
		return num2 * (double)num;
	}

	private XYZ rwIZMc3wBY(Element element_0)
	{
		if (element_0 is FamilyInstance familyInstance)
		{
			if (familyInstance.Location is LocationPoint locationPoint)
			{
				return locationPoint.Point;
			}
		}
		else if (element_0 is Floor { Location: LocationPoint location })
		{
			return location.Point;
		}
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return null;
		}
		return (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
	}

	[CompilerGenerated]
	private bool vwfZ911HGg(ElementId elementId_0)
	{
		return sGV3YZhVVs(qWFZmQo8Qd.GetElement(elementId_0) as Dimension);
	}

	internal static bool rVRLJfh80jykvagitIEs()
	{
		return Cdd8HFh8XM2B7o12VaNa == null;
	}
}
